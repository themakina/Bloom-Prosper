using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Lieferverträge mit Machbarkeitsprüfung, erste Stufe (BP-066.06).
static class DealTests  // ↳ Definiert die Klasse DealTests
{  // ↳ Beginn von DealTests
    static void Check(bool ok,string text){if(!ok)throw new Exception("Liefervertrag · "+text);}  // ↳ Definiert die Aktion Check
    static void Good(Result r)=>Check(r.Ok,r.Message);  // ↳ Good liefert Check(r.Ok,r.Message)
    static void Reject(Valley v){  // ↳ Definiert die Aktion Reject
        try{ValleyStore.Encode(v);Check(false,"Manipulierter Vertrag angenommen");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
    }  // ↳ Ende von Reject
    // Ware in Chargen, wie sie eine Ernte liefert.
    static void Supply(Valley v,string k,int n,int q){  // ↳ Definiert die Aktion Supply
        Check(v.F.Free(true)>=n,"Testlager");  // ↳ Prüft „Testlager“
        int most=Planting.For(Valley.Content.Goods[k],1).Yield+Valley.YieldRoom(k);  // ↳ Initialisiert most mit Planting.For(Valley.Content.Goods[k],1)…
        for(;n>0;n-=most){  // ↳ Wiederholt den Schritt, solange n>0
            v.F.Bag[k][q]+=Math.Min(most,n);  // ↳ Ergänzt v.F.Bag[k][q] um Math.Min(most,n)
            v.S.Lots.Add(new(v.F.Next++,k,q,Math.Min(most,n),v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Ergänzt new(v.F.Next++,k,q,Math.Min(most… in v.S.Lots
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Supply
    // Nights until the evening of the given day has been closed.
    static void Until(ref Valley v,int day){  // ↳ Definiert die Aktion Until
        while(v.F.Day<day){Good(v.Finish());v=Reload(v);}  // ↳ Wiederholt den Block, solange v.F.Day<day
    }  // ↳ Ende von Until
    static decimal Booked(Valley v,string account,bool income)=>  // ↳ Booked liefert (income?v.F.Reports[^1].Log.Income:v.F…
        (income?v.F.Reports[^1].Log.Income:v.F.Reports[^1].Log.Expense).GetValueOrDefault(account);  // ↳ Ruft GetValueOrDefault mit account auf

    static void OutletWork(Valley v,Result action){  // ↳ Führt ausschließlich die ausdrücklich beauftragten Arbeiten im Prüfhof aus.
        Good(action);for(int i=0;i<8000&&v.Busy;i++)v.Advance(.1/Valley.ClockRate);  // ↳ Wartet in Spielminuten auf die Fertigstellung.
        Check(!v.Busy,"Arbeit am Planbeet beendet");  // ↳ Die Absatzvorschau selbst erhält keine Spielzeit.
    }  // ↳ Ende der Vorbereitung einer Testaktion.
    static SeedOutlet ReadOutlet(Valley v){  // ↳ Vergleicht vor und nach jeder Auskunft den vollständigen Spielstand.
        var before=ValleyStore.Encode(v);var plan=v.Diary.Sowing!;  // ↳ Schließt auch Warteschlangen, Zeit, Kasse und Waren ein.
        var view=v.SowingOutlet(plan)??throw new InvalidOperationException("Gültiger Saatplan ohne Absatzvorschau");  // ↳ Verlangt das konkrete, noch verfügbare Beet.
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Absatzvorschau verändert den Hof");  // ↳ Bereits eine ungewollte Vormerkung wäre ein Fehler.
        return view;  // ↳ Für jede Gegenprobe erneut aufrufen.
    }  // ↳ Ende der lesenden Gegenprobe.
    static void OutletFrost(Valley v){  // ↳ Nutzt eine unabhängige Kopie des echten Frostabends aus dem zweiten Frühling.
        OutletWork(v,v.Order("hoe",new(0,0)));Good(v.RememberSowing(v.F.Tiles.Single().Id,"tomato",0));  // ↳ Das Beet ist noch leer und der Standort bereits bekannt.
        Good(v.SignDeal(v.DealQuote("tomato",new(4,2),true,quantity:1)));  // ↳ Ein passendes Stück reicht für den ersten Abholabend nach der Reife.
        var cold=ReadOutlet(v);var safe=Reload(v);Good(safe.SetFrostRule(0));var mild=ReadOutlet(safe);  // ↳ Hält Wetter und Standort beim Regelwechsel konstant.
        Check(cold.Frost&&!mild.Frost&&cold.Grade==0&&mild.Grade==1&&cold.Units==mild.Units,"Froststufe eins senkt nur die erwartete Güte");  // ↳ Keine erfundene Ertragsminderung bei bloßer Gütewirkung.
        Check(cold.Allocated==0&&cold.Unsecured==cold.Units&&cold.Reason.Contains("Güte zu niedrig")&&  // ↳ Frostgefährdete Ware der Güte B deckt keine Zusage für A.
            mild.Allocated==mild.Units&&mild.Unsecured==0&&mild.Pickups.First(x=>x.Day>=mild.Earliest).Planned==1,"Frost ändert den belegten Abholplan");  // ↳ Die erste reife Ware kann bei passender Güte eingeplant werden.
        Good(safe.SetFrostRule(3));var severe=ReadOutlet(safe);  // ↳ Dieselbe Nacht kann bei strengerer Regel auch Menge kosten.
        Check(severe.Frost&&severe.Units==Math.Max(1,mild.Units-1)&&severe.Grade==cold.Grade,"Mengenwirkung der Froststufe drei");  // ↳ Der Entwurf muss sofort auf die aktuelle Regel reagieren.
        var loaded=ReadOutlet(Reload(v));Check(loaded.Frost&&loaded.Grade==cold.Grade,"Frostgefahr bleibt nach Laden sichtbar");  // ↳ Es werden keine Vorschauzahlen im Hof gespeichert.
        Check(loaded.Pickups.SequenceEqual(cold.Pickups)&&loaded.Reason==cold.Reason,"Frostbegründung und alle Abende nach Laden");  // ↳ Auch die Einzelansicht muss zur geringeren Güte passen.
        Console.WriteLine("OK SAATFROST · vier Abende, Güte A eingeplant, B vollständig offen, Ursache und Fristen nach Laden");  // ↳ Verbindet die geänderte Frostprognose mit einem echten Mindestgütevertrag.
    }  // ↳ Ende der Gegenprobe für den Wetterwechsel.
    static void OutletRemainder(Valley empty,int small){  // ↳ Vergleicht dieselben zwei geplanten Erbsen unter beiden Vertragsbedingungen.
        foreach(bool partial in new[]{false,true}){  // ↳ Wechselt ausschließlich die Freigabe für die Teilmenge.
            var farm=Reload(empty);Good(farm.RememberSowing(small,"pea",0));  // ↳ Merkt vier Quadratmeter ohne eine zweite Aussaat vor.
            Good(farm.SignDeal(farm.DealQuote("pea",new(3,1),partial)));  // ↳ Der erste Termin liegt vor der Reife, zwei weitere liegen in der Frischezeit.
            var plan=ReadOutlet(farm);var rows=plan.Pickups;  // ↳ Prüft die Bytefolge vor und nach der Berechnung.
            Check(plan is {Units:2,Stock:0,Growing:0,Required:18,Pickups.Count:3}&&plan.Earliest==farm.F.Day+4&&  // ↳ Isoliert den Plan von Lagerware und anderen Beeten.
                rows.All(r=>r.Required==6&&r.Partial==partial)&&rows[0] is {PlanReady:0,Planned:0,Missing:6},"Erste Abholung vor der Reife");  // ↳ Vor der Ernte tragen die zwei Stück nichts bei.
            var ripe=rows[1];var next=rows[2];  // ↳ Vergleicht das erste passende Angebot und die verbleibende Ware.
            Check(ripe.Day==plan.Earliest&&ripe is {Stock:0,Growing:0,PlanReady:2,Missing:4}&&ripe.Planned==(partial?2:0),  // ↳ Zwei passende Stücke zählen auch bei verweigerter Teilabholung zur Deckung.
                $"Planmenge am Reifetag · erwartet 2, angezeigt {ripe.PlanReady}, zur Abholung {ripe.Planned}, fehlen {ripe.Missing}");  // ↳ Macht fehlende Stücke bei unverändertem Bedarf sichtbar.
            Check(next.Day==ripe.Day+1&&next.Day<=plan.Until&&next.PlanReady==(partial?0:2)&&next.Planned==0&&  // ↳ Nur nicht abgeholte Stücke bleiben für den Folgeabend erhalten.
                next.Missing==(partial?6:4)&&plan.Allocated==(partial?2:0)&&plan.Unsecured==(partial?0:2),"Restmenge einmalig zugeordnet");  // ↳ Die Summe zählt die beiden Stücke höchstens einmal.
            var loaded=ReadOutlet(Reload(farm));  // ↳ Rekonstruiert die Vorschau aus der gespeicherten Vereinbarung.
            Check(rows.SequenceEqual(loaded.Pickups)&&(loaded with{Pickups=rows})==plan,"Gleiche Abholvorschau nach Laden");  // ↳ Prüft alle Einzelwerte und Gesamtsummen.
        }  // ↳ Ende der beiden Freigaben.
        var two=Reload(empty);Good(two.RememberSowing(small,"pea",0));  // ↳ Zwei Erbsen und zwei voneinander getrennte Einzeltermine in der Frischezeit.
        string buyer=Valley.DealBuyer("pea")!;  // ↳ Verwendet den tatsächlichen Abnehmer der Kultur.
        Good(two.SignDeal(two.DealQuote("pea",new(1,7){Start=4},quantity:1,buyer:buyer)));  // ↳ Ein Stück am Reifetag.
        Good(two.SignDeal(two.DealQuote("pea",new(1,7){Start=5},true,quantity:2,buyer:buyer)));  // ↳ Am Folgetag kann nur das zweite Stück angeboten werden.
        var shared=ReadOutlet(Reload(two));  // ↳ Kein bereits zugeteiltes Stück steht nach dem Laden nochmals zur Verfügung.
        Check(shared is {Allocated:2,Unsecured:0,Required:3}&&shared.Pickups.Select(p=>p.Planned).SequenceEqual([1,1]),"Zwei Erbsen über zwei Verträge nur einmal verplanen");  // ↳ Die offene Menge gehört genau dem zweiten Termin.
        var gated=Reload(empty);Good(gated.RememberSowing(small,"pea",0));  // ↳ Dieselben zwei Erbsen brauchen bei einer Mindestzahl von drei weitere Ware.
        Good(gated.SignDeal(gated.DealQuote("pea",new(3,1){PartialFrom=3},true)));  // ↳ Alle drei Termine verwenden dieselbe Schwelle.
        var loose=ReadOutlet(Reload(gated));  // ↳ Die Schwelle muss den gespeicherten Saatplan erreichen.
        Check(loose.Unsecured==2&&loose.Allocated==0&&loose.Pickups.Skip(1).All(p=>p is {PartialFrom:3,PlanReady:2,Planned:0}),"Unterhalb der Teilgrenze bleiben beide Erbsen frei");  // ↳ Kein doppelter Verbrauch an aufeinanderfolgenden Abenden.
        Console.WriteLine("OK ABHOLPLAN · sechs nötig, zwei passend, null oder zwei zur Abholung, vier fehlen, Rest am Folgeabend und nach Laden");  // ↳ Meldet nur die Vorschau, keine tatsächliche Buchung.
    }  // ↳ Ende der Gegenprobe für Teilmengen.
    static void SeedMarket(Valley v){  // ↳ Ein eigener Zweig des Erbsenplans verfolgt dieselben Stücke vom Haus bis in Kühlung und Dorf.
        const string k="pea";var initial=ReadOutlet(v);  // ↳ ReadOutlet prüft bei jedem Aufruf den vollständigen Speicherstand auf Nebenwirkungen.
        Check(initial is {Unsecured:6,Market:{Home:0,Cold:0,Local:0,Requested:0,Warn:false}}&&initial.Market.Unit==v.Game.Price(k,1),"Erster Marktpreis ohne gesicherte Abnahme");  // ↳ Die erste Ernte ist weder Vorrat noch heutiger Verkauf.
        Good(v.Build("shed",new(-6,4)));int cold=v.At(new(-6,4))!.Id;Good(v.Install(cold));  // ↳ Nutzt einen echten Kühlort außerhalb der beiden Teilflächen.
        Supply(v,k,1,0);Supply(v,k,2,1);Supply(v,"carrot",1,1);  // ↳ Ein anderes Erzeugnis und eine geringere Güte trennen Kulturfilter und Lagerzählung.
        Check(ReadOutlet(v).Market is {Home:3,Cold:0,Warn:true},"Alle freien Erbsen im Haus, keine Möhre");  // ↳ Die Warnung berücksichtigt auch Ware anderer Güte derselben Kultur.
        int lot=v.S.Lots.Single(l=>l.K==k&&l.Q==0).Id;Good(v.Send(v.PlanFreight(new(0,cold,1,Lot:lot))));  // ↳ Nur die einzelne Erbse geringerer Güte geht zur Kühlzelle.
        Check(ReadOutlet(v).Market is {Home:2,Cold:0,Local:0},"Transport zählt an keinem Lagerort");  // ↳ Eine Reservierung reicht aus, auch vor dem Beladen.
        for(int i=0;i<6000&&v.Busy;i++)v.Advance(.05);  // ↳ Wartet auf das tatsächliche Abladen vor der getrennten Marktfahrt.
        Check(!v.Busy&&ReadOutlet(v).Market is {Home:2,Cold:1,Local:0},"Kühlware genau einmal");  // ↳ Die Umlagerung erzeugt keinen Umsatz.
        var offer=v.Offer(v.Market.Id,k,1,2)??throw new InvalidOperationException("Kein Marktweg für zwei Erbsen");  // ↳ Vergleicht den Tageswert mit einem wirklich nutzbaren Marktangebot.
        decimal cash=v.F.Money;Check(offer.Units==2&&offer.Price==initial.Market.Unit+v.Game.Price(k,1,1),"Zweites Stück zum Folgekurs");  // ↳ Der Einzelpreis ist keine Zusage über die gesamte Erntemenge.
        OutletWork(v,v.Ship(offer));var sold=ReadOutlet(v);  // ↳ Nur dieser Schritt verkauft etwas, die Vorschau selbst bleibt unverbindlich.
        Check(v.F.Money==cash+offer.Price&&sold is {Unsecured:6,Market:{Home:0,Cold:1,Local:2,Warn:true}}&&  // ↳ Zwei Stück im Dorf und eines in der Kühlung ergeben die drei ursprünglichen Erbsen.
            sold.Market.Unit==v.Game.Price(k,1)&&sold.Market.Unit<initial.Market.Unit,"Nach Verkauf neuer Tagespreis und sechs offene Erbsen");  // ↳ Eine heutige Lieferung verringert nicht die ungesicherte künftige Ernte.
        Check(ReadOutlet(Reload(v)).Market==sold.Market,"Marktansicht nach Laden");  // ↳ Stellt den Stand ohne erneute Lieferung oder Zahlung wieder her.
        Console.WriteLine($"OK SAATMARKT · drei Erbsen, eine gekühlt, zwei im Dorf, sechs offen · Stückpreis {Euro.Show(initial.Market.Unit)} auf {Euro.Show(sold.Market.Unit)} · Kaufanfrage, Reservierung und Laden");  // ↳ Die Gegenprobe zur Anfrage läuft im selben Durchgang vor dem Erbsenplan.
    }  // ↳ Der unveränderte Ausgangshof bleibt für die Vertragsprüfungen erhalten.
    static void SeedOutlets(){  // ↳ Verbindet eine reale Teilfläche und eine echte Unterschrift ohne zusätzliche Absatzregel.
        const string k="pea";var v=Valley.Create(263);v.F.Money=520;v.F.Seeds[k]+=8;  // ↳ Genug Saat auch für die Gegenprobe mit engem Abstand.
        OutletWork(v,v.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon,raised:true));  // ↳ Legt ein zusammenhängendes Beet an.
        OutletWork(v,v.SplitBed(v.F.Tiles.Single().Id,false,3));  // ↳ Zwölf Quadratmeter links und vier rechts.
        int site=v.At(new(0,0))!.Id;var right=v.At(new(3,0))!;  // ↳ Der rechte Teil trägt bereits eine andere, echte Aussaat derselben Kultur.
        OutletRemainder(v,right.Id);  // ↳ Prüft die kleine Fläche in Kopien vor dem bisherigen Anbau der beiden Seiten.
        OutletWork(v,v.Order("sow",right.At,k));Good(v.RememberSowing(site,k,0));  // ↳ Die linke Seite bleibt ein unverbindlicher Entwurf.
        var terms=v.DealQuote(k,new(2,1));var open=ReadOutlet(v);  // ↳ Eine Anfrage ohne Unterschrift ist keine gesicherte Nachfrage.
        Check(terms.Units==6&&open is {Units:6,Grade:1,Allocated:0,Unsecured:6,Pickups.Count:0}&&open.Earliest==v.F.Day+4&&open.Until==v.F.Day+6,"Erbsenmenge und Frische ohne Vertrag");  // ↳ Zwei Erntedurchgänge sind keine gleichzeitige Ernte.
        SeedMarket(Reload(v));  // ↳ Der echte Verkauf in der Kopie darf die Vertragsrechnung des Ausgangshofs nicht beeinflussen.
        Good(v.SignDeal(terms));var sold=ReadOutlet(v);  // ↳ Zwei Abende mit sechs Stück, davon liegt der erste vor der Reife.
        Check(sold is {Units:6,Stock:0,Growing:2,Required:12,Allocated:4,Unsecured:2,Pickups.Count:2}&&  // ↳ Die zwei schon wachsenden Stücke ersetzen zwei geplante.
            sold.Pickups[0] is {Growing:0,Planned:0,Missing:6}&&sold.Pickups[1] is {Growing:2,Planned:4,Missing:0},"Sechs erwartet, vier gebraucht, zwei ohne Abnahme");  // ↳ Kein doppeltes Zählen der frühen Unterdeckung.
        var loaded=ReadOutlet(Reload(v));  // ↳ Stellt alle Zahlen aus dem gespeicherten Hof neu her.
        Check(loaded.Pickups.SequenceEqual(sold.Pickups)&&(loaded with{Pickups=sold.Pickups})==sold,"Abende und Erntemengen nach Laden");  // ↳ Vergleicht auch die Texte und den Lagerraum.
        var close=Reload(v);Good(close.RememberSowing(site,k,1));var low=ReadOutlet(close);  // ↳ Ändert nur den Pflanzabstand und damit auch die erwartete Güte.
        Check(low.Grade==0&&low.Allocated==0&&low.Unsecured==low.Units&&close.SowingOutlet(v.Diary.Sowing!)==null,"Mindestgüte und überholter Plan");  // ↳ Keine Freigabe mit einem alten Entwurf.
        var other=Reload(v);Good(other.Order("uproot",right.At));var reserved=ReadOutlet(Reload(other));  // ↳ Eine vorgemerkte Rodung bindet die bereits wachsende Kultur.
        Check(reserved is {Growing:0,Allocated:6,Unsecured:0},"Veränderte Bindung vor der Ernte");  // ↳ Nun werden alle sechs geplanten Erbsen benötigt.
        var lower=Reload(other);Supply(lower,k,1,0);var bound=ReadOutlet(lower);  // ↳ Eine Erbse unter der Mindestgüte ist verkäuflich, aber kein Ersatz für den Vertrag.
        Check(bound is {Stock:0,Unsecured:0,Market:{Home:1,Warn:false}},"Alle sechs zugeordnet, eine freie Erbse anderer Güte");  // ↳ Ohne offene Planmenge gibt es trotz Vorrat keine Überschusswarnung.
        lower.Cancel();Check(ReadOutlet(lower) is {Unsecured:2,Market:{Home:1,Warn:true}},"Nach Rodungsabbruch erneute Warnung");  // ↳ Nur die Anrechnung der Nachbarkultur ändert sich.
        other.Cancel();Check(ReadOutlet(other).Allocated==4,"Auftragsabbruch gibt die Beeternte frei");  // ↳ Die Vorschau hält keine alte Reservierung fest.
        Supply(v,k,2,1);var shortLife=ReadOutlet(v);  // ↳ Diese Ware ist heute frei, hält aber nicht bis zum ersten Abend.
        Check(shortLife.Stock==2&&shortLife.Storage==sold.Storage-2&&shortLife.Allocated==4&&shortLife.Pickups.All(p=>p.Stock==0),"Freies Lager und vor dem Termin abgelaufene Ware");  // ↳ Lagerplatz und Eignung für einen Vertrag sind verschiedene Größen.
        Good(v.CommitReview(v.PlanReview(v.S.Lots.Single().Id,2)));var held=ReadOutlet(Reload(v));  // ↳ Sperrt den vollständigen Posten und lädt den Spielstand neu.
        Check(held.Stock==0&&held.Storage==shortLife.Storage&&held.Allocated==4,"Gesperrte Ware belegt Platz ohne Zusage");  // ↳ Die Sperre schafft keinen neuen Lagerraum.
        Good(v.Order("sow",v.By(site)!.At,k));Check(v.SowingOutlet(v.Diary.Sowing!)==null,"Bereits beauftragte Aussaat erhält keinen zusätzlichen Planertrag");  // ↳ Eine spätere erneute Freigabe ist kein zweites Beet.
        var cross=BreedingTests.HintFarm();Good(cross.SignDeal(cross.DealQuote(k,new(1,7),grade:0)));  // ↳ Drei echte reife Erbsenbeete, davon eine bestäubte Mutter.
        Good(cross.Finish());OutletWork(cross,cross.Order("hoe",new(0,3)));  // ↳ Die beiden freien Ernten halten jetzt bis zur Abholung.
        Good(cross.RememberSowing(cross.At(new(0,3))!.Id,k,0));var breeding=ReadOutlet(Reload(cross));  // ↳ Der Zuchtzweck muss auch nach dem Laden erhalten bleiben.
        Check(breeding.Growing==4&&breeding.Pickups.Single() is {Growing:4,Missing:2,Planned:0}&&breeding.Allocated==0,"Zwei Erbsen der Kreuzung nicht zur Abholung zählen");  // ↳ Die neue Saat ist für diesen Abend zu spät.
        Console.WriteLine("OK SAATABSATZ · sechs Erbsen, vier für die Abholung, zwei offen · Fristen, Frost, Güte, Sperre, Rodung, Zucht, Laden und unveränderte Spielstände");  // ↳ Meldet ausschließlich den vollständig durchlaufenen Vergleich.
    }  // ↳ Ende der Kernprobe für den Saatplan.
    static void Deadlines(){  // ↳ BP-066.06 prüft die vier Termine unabhängig von der tatsächlich ausgeführten Abendabrechnung.
        const string k="tomato";  // ↳ Für Tomaten gibt es ein reguläres Angebot und eine kurze Haltbarkeit.
        var v=Valley.Create(263);  // ↳ Hält den Prüfhof von den anschließenden Vertragsabschlüssen getrennt.
        var terms=v.DealQuote(k);  // ↳ Entnimmt der Vorschau nur den realen ersten Termin und die Wochenmenge.
        var before=ValleyStore.Encode(v);  // ↳ Die Prognose darf weder Kosten noch Reservierungen auslösen.
        DealWeek[] Plan(params Valley.DealSupply[] lots)=>Valley.DealSchedule(4,10,1,lots,DealCycle.Standard);  // ↳ Prüft vier feste Zehnerlieferungen an den Tagen 4, 11, 18 und 25.
        var expiry=Plan(new(1,3,1,2),new(1,4,1,13),new(5,10,1,4,true),new(1,3,0,9));  // ↳ Zwei Stück zu früh, drei am ersten Abend übrig, vier aus der nächsten Ernte und neun ungeeignete.
        Check(expiry.Select(w=>w.Expiring).SequenceEqual([2,7,0,0])&&expiry[0].Balance==3&&expiry[1].Balance==-10,"Verfall nur beim nächsten Abholtermin und ohne zweiten Abzug");  // ↳ Der letzte haltbare Tag reicht für die Lieferung aus.
        var again=Plan(new(4,4,1,10,true,false,0,0),new(1,11,2,10));  // ↳ Ohne Frost liegt die Ersatzcharge noch am zweiten Abend im Haus.
        Check(again[0].NightRisk==0&&again[1] is {NightRisk:10,FrostRisk:10,WarnWater:false}&&again[2].NightRisk==0,"Ersatz für Woche eins fehlt erst in Woche zwei");  // ↳ Der Vergleich nutzt Ersatzware nicht zweimal.
        var dual=Plan(new(4,4,1,4,true,true,0,0),new(1,4,1,7))[0];  // ↳ Dieselben vier Stück können zu spät reifen oder ihre Güte verlieren.
        Check(dual is {WaterRisk:3,FrostRisk:3,NightRisk:3,WarnWater:true,WarnFrost:true},"Wasser und Frost am selben Beet nur einmal anzeigen");  // ↳ Sieben Stück aus dem Lager verringern beide Risiken.
        var separate=Plan(new(4,4,1,4,true,true),new(3,4,1,4,true,false,0,0),new(1,4,1,6))[0];  // ↳ Beide Ernten können einander ersetzen, bis beide ausfallen.
        Check(separate is {WaterRisk:0,FrostRisk:0,NightRisk:4,WarnWater:true,WarnFrost:true},"Erst die gemeinsame Wirkung ergibt vier gefährdete Stücke");  // ↳ Der gleiche Überschuss darf nicht beide Einflüsse zugleich ausgleichen.
        var smaller=Plan(new(4,5,2,10,true,false,2,1),new(1,4,1,1))[0];  // ↳ Trotz Güteverlust bleibt die Charge noch nutzbar.
        Check(smaller is {NightRisk:1,FrostRisk:1,WarnWater:false}&&smaller.Balance==1,"Eine von zwei fehlenden Einheiten ersetzt das Lager");  // ↳ Ein Mengenrisiko ist kein vollständiger Güteausfall.
        var dry=Plan(new(1,4,1,7),new(4,8,1,5,true,true),new(11,14,1,10,true,true),new(10,14,1,10,true,true));  // ↳ Überschuss und eine Nacht Spielraum schützen Teile der Ernte.
        Check(dry[0].WaterRisk==3&&dry[0].Balance==2&&dry[1].WaterRisk==0,"Nur unersetzbare Ernte am Stichtag braucht heute Wasser");  // ↳ Die optimistische Menge bleibt von der bedingten Warnung getrennt.
        Check(Plan(new(1,11,1,10),new(11,15,1,4,true,true))[1].WaterRisk==4,"Verbrauchter Vorrat schützt keine zweite Woche");  // ↳ Bereits zugeteilte Ware kann die zweite Ernte nicht ersetzen.
        var late=Plan(new(1,4,1,10),new(25,29,1,30,true));  // ↳ Die erste Lieferung hält genau bis zur Abholung, die übrigen Stücke reifen erst am letzten Abend.
        Check(late.Select(w=>w.Day).SequenceEqual([4,11,18,25])&&late.Select(w=>w.Stock+w.Growing).SequenceEqual([10,10,10,40])&&  // ↳ Eine bereits verwendete Charge zählt einmal in der kumulierten Menge.
            late.Select(w=>w.Balance).SequenceEqual([0,-10,-20,0])&&(terms with{Weeks=late}).FirstGap is {Week:2,Day:11},"Erste Lücke in Woche 2 trotz gedeckter Gesamtsumme");  // ↳ Eine späte Ernte heilt die verpassten Fristen nicht rückwirkend.
        Check(late.Select(w=>w.Evening.Missing).SequenceEqual([0,10,10,0])&&late.Select(w=>w.Evening.ExpectedPickup).SequenceEqual([10,0,0,10]),  // ↳ Woche drei fehlen zehn Stück, obwohl der Rückstand bereits zwanzig beträgt.
            "Keine Nachforderung aus dem Gesamtplan und nur zehn Stück am letzten Abend");  // ↳ Dreißig frische Stücke machen frühere Ausfälle nicht rückgängig.
        var full=Plan(new(1,25,2,10),new(1,4,1,10),new(11,11,1,10,true),new(18,18,1,10,true));  // ↳ Die beste lange haltbare Charge muss für den letzten Abend übrig bleiben.
        Check(full.All(w=>w.Balance>=0)&&full[^1] is {Stock:20,Growing:20,Balance:0}&&(terms with{Weeks=full}).FirstGap==null,"Volle Deckung aus Lager und rechtzeitiger Ernte");  // ↳ Falsche Reihenfolge oder doppelte Entnahme verändert die Deckung.
        var weak=Plan(new(1,25,0,40),new(1,3,2,10),new(5,9,1,10,true),new(26,30,1,40,true));  // ↳ Mindergüte, Verderb vor Abholung, Verderb zwischen Fristen und Ernte nach Vertragsende.
        Check(weak.All(w=>w.Stock==0&&w.Growing==0),"Güte und Haltbarkeit für jeden einzelnen Abholabend");  // ↳ Keine dieser Quellen darf eine Frist abdecken.
        var split=Plan(new Valley.DealSupply(1,11,1,25));  // ↳ Eine große Charge reicht für zwei Abholungen, nur der Rest verdirbt.
        Check(split.Select(w=>w.Stock).SequenceEqual([25,25,20,20]),"Nur der ungenutzte Rest verfällt");  // ↳ Die zwanzig zugeteilten Stücke bleiben auch später im kumulierten Vergleich erhalten.
        Check(before.SequenceEqual(ValleyStore.Encode(v))&&v.Deal==null,"Prognose ohne automatische Strafe oder Vertrag");  // ↳ Eine fehlende Prognosemenge ist keine Zahlungsanweisung.
        var pantry=Valley.Create(263);  // ↳ Vergleicht zwei reguläre Angebote mit jeweils der gesamten Vertragsmenge im Haus.
        Stock(pantry,"jam",pantry.DealQuote("jam").Need);  // ↳ Konfitüre hält ohne Kühlung über alle vier Abholabende.
        Stock(pantry,k,terms.Need);  // ↳ Die gleich große Tomatenlieferung ist vor dem zweiten Termin verdorben.
        pantry=Reload(pantry);  // ↳ Verwendet nur Chargen, die auch die Speicherprüfung akzeptiert.
        Check(pantry.DealQuote("jam") is {Outlook:"Realistisch",FirstGap:null}&&pantry.DealQuote(k) is {Outlook:not "Realistisch",FirstGap.Week:2},"Volles Lager genügt nur bei passender Haltbarkeit");  // ↳ Eine hohe Gesamtmenge darf einen späteren Ausfall nicht verdecken.
        Supply(v,k,terms.Units,1);  // ↳ Befüllt das Haus mit genau einer Lieferung.
        var offer=v.Offer(v.Market.Id,k,1,1)??throw new Exception("Testverkauf fehlt");  // ↳ Nutzt eine echte Verkaufstour als konkurrierenden Anspruch.
        Good(v.Ship(offer));  // ↳ Bindet ein Stück aus der ersten Charge.
        v=Reload(v);  // ↳ Prüft die Reservierung auch nach einem Spielstandswechsel.
        before=ValleyStore.Encode(v);  // ↳ Schließt Änderungen an Waren, Kasse und Aufgaben durch die Neuprüfung aus.
        var reserved=v.DealQuote(k);  // ↳ Bewertet den tatsächlichen Hof einschließlich des laufenden Verkaufs.
        Check(reserved.FirstGap is {Week:1,Balance:-1}&&reserved.Stock==terms.Units-1&&before.SequenceEqual(ValleyStore.Encode(v)),"Verkauf und Vertrag teilen kein Stück");  // ↳ Vergleicht die Restmenge mit dem unabhängigen Anfangsbestand.
        v.Cancel();  // ↳ Gibt die Ware vor dem Abtransport wieder frei.
        Check(v.DealQuote(k).FirstGap is {Week:2},"Nach Abbruch reicht das Lager genau für Woche eins");  // ↳ Verlangt die Freigabe und schließt Doppelzählung in Woche zwei aus.
        before=ValleyStore.Encode(v);  // ↳ Nach dem Abbruch reicht das Lager bereits für die erste Frist.
        Check(!v.SignDeal(reserved).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Veraltete Fristvorschau nach Freigabe der Ware");  // ↳ Geänderte Deckung verlangt vor dem Vertrag eine neue Bestätigung.
        v.Advance(200/Valley.ClockRate);  // ↳ Ermöglicht einen geplanten Imbiss derselben Güte.
        Good(v.Refresh("snack"));  // ↳ Bindet die Güte nach den Regeln für Eigenverbrauch.
        Check(v.DealQuote(k).Stock==0,"Für Verpflegung gebundene Güte fehlt im Angebot");  // ↳ Die Vorschau darf den gleichen Bestand nicht noch einmal zusagen.
        v=Valley.Create(263);  // ↳ Ein weiteres Angebot verwendet ein echtes Tomatenbeet ohne Lagerbestand.
        v.F.Seeds[k]++;  // ↳ Stellt eine Saatportion für den kontrollierten Vergleich bereit.
        void Work(Result order){  // ↳ Begrenzt die Wartezeit für beide Aufträge auf je eine Spielstunde.
            Good(order);  // ↳ Bricht bei einem abgelehnten Auftrag mit der Begründung aus dem Spiel ab.
            for(int minute=0;minute<60&&v.Busy;minute++)v.Advance(1/Valley.ClockRate);  // ↳ Prüft die Fertigstellung nach jeder Spielminute.
            Check(!v.Busy,"Auftrag für das Vertragsbeet dauert länger als eine Stunde");  // ↳ Verhindert eine endlose Wartezeit bei einem festhängenden Auftrag.
        }  // ↳ Ende der Warteprobe.
        Work(v.Order("hoe",new(0,0)));  // ↳ Legt über den Spielbefehl ein Beet an.
        Work(v.Order("sow",new(0,0),k));  // ↳ Sät die Vertragsware mit den tatsächlichen Kulturwerten.
        var bed=v.F.Tiles.Single();  // ↳ Vergleicht dasselbe Beet mit einem Tag Unterschied bei der Reife.
        bed.Age=bed.Definition.Days-Valley.DealLead-1;  // ↳ Die früheste Ernte liegt einen Tag nach der ersten Frist.
        Check(v.DealQuote(k).Weeks[0].Growing==0,"Reife nach der Frist zählt nicht vorzeitig");  // ↳ Schließt die vorgezogene Anrechnung aus.
        bed.Age++;  // ↳ Lässt die Ernte genau am ersten Abholtag reifen.
        bed.Water=false;bed.Soil.SetMoisture(0);v.F.Forecast="rain";  // ↳ Der Regen am Morgen kommt erst nach der heutigen Wachstumsprüfung.
        var early=v.DealQuote(k).Weeks[0];  // ↳ Prüft die Trennung von erwarteter Reife und sicher eingelagerten Stücken.
        var fresh=v.DealQuote(k);  // ↳ Nimmt die Prognose mit dem reifenden Beet als Vergleich.
        Good(v.SignDeal(fresh));  // ↳ Verwendet die reguläre Annahme ohne Vorwegnahme der Ernte.
        Check(v.RemainingDealWeeks()[0]==early,"Laufender Vertrag trennt Beet und Lager wie das Angebot");  // ↳ Prüft die Erntespalte auch nach der Zusage.
        Check(early.Stock==0&&early.Growing>0&&early.Growing==v.Game.HarvestUnits(bed),"Pünktliche Ernte bleibt eine Schätzung");  // ↳ Die Reifeschätzung verändert den Hausbestand nicht.
        Check(early.WaterRisk==Math.Min(fresh.Units,early.Growing),"Trockenes Beet mit Reife am Lieferabend");  // ↳ Die Vorschau warnt nur für die benötigte Menge.
        Good(v.Finish());  // ↳ Lässt die Nacht ohne manuelles Gießen verstreichen.
        Check(v.RipeDay(bed)==fresh.First+1&&v.RemainingDealWeeks()[0].Growing==0,"Morgenregen ersetzt keine Wachstumsnacht");  // ↳ Der reale Nachtwechsel bestätigt die Terminverschiebung.
    }  // ↳ Ende der vier Wochenproben.

    static void Evenings(){  // ↳ Zwei echte Abholabende trennen die Fehlmenge von der späteren vollständigen Lieferung.
        const string k="tomato";var v=Valley.Create(263);v.F.Money=400;  // ↳ Die Kasse kann die erste Strafe vollständig begleichen.
        var q=v.DealQuote(k,new(2,1));Good(v.SignDeal(q));Until(ref v,q.First);  // ↳ Zwei aufeinanderfolgende Abende mit demselben Stückpreis.
        void Work(Result r){  // ↳ Die zweite Abholung erfordert die tatsächliche Ernte und den Heimweg.
            Good(r);for(int i=0;i<2000&&v.Busy;i++)v.Advance(.05);  // ↳ Den Auftrag im laufenden Spiel ausführen.
            Check(!v.Busy,"Arbeit am zweiten Abholabend");  // ↳ Bei unerreichbarem Weg darf die Probe nicht still weiterlaufen.
        }  // ↳ Ende des einzelnen Auftrags.
        v.F.Seeds[k]++;Work(v.Order("hoe",new(0,0)));Work(v.Order("sow",new(0,0),k));  // ↳ Die zusätzliche Ernte wächst auf einem echten Beet.
        var bed=v.F.Tiles.Single();bed.Age=bed.Definition.Days-1;bed.Soil.Moisture=100;  // ↳ Eine feuchte Nacht bis zur Reife.
        Supply(v,k,4,1);var saved=ValleyStore.Encode(v);v=ValleyStore.Decode(saved);  // ↳ Die vier freien Tomaten reichen allein für keinen Termin.
        var rows=v.RemainingDealWeeks();  // ↳ Die Vorschau liest beide Fristen aus demselben Hof.
        Check(rows is [{Balance:-2,Evening:{Stock:4,Growing:0,Required:6,Missing:2,ExpectedPickup:0}},  // ↳ Am ersten Abend bleibt der gesamte Bestand im Haus.
            {Balance:-6,Evening:{Stock:4,Growing:2,Required:6,Missing:0,ExpectedPickup:6}}]&&saved.SequenceEqual(ValleyStore.Encode(v)),  // ↳ Der Gesamtplan bleibt negativ, obwohl die zweite Abholung gelingt.
            "Abendprognose trennt den zweiten Termin vom früheren Ausfall und bucht nichts");  // ↳ Die Abholung folgt erst am jeweiligen Abend.
        Good(v.Finish());v=Reload(v);  // ↳ Nach dem echten Ausfall mit dem Restbestand weiterspielen.
        Check(v.Deal is {Missed:1,Done:0}&&v.DealStock(k,1)==4&&Booked(v,"Vertragsstrafe",false)==q.Penalty&&Booked(v,"Lieferungen",true)==0&&  // ↳ Die Fehlmenge kostet einmal die vereinbarte Strafe.
            v.RemainingDealWeeks().Single().Evening==rows[1].Evening,"Unberührte Restware nach versäumter Lieferung");  // ↳ Nach dem Laden bleibt die zweite Prognose erhalten.
        Work(v.Order("harvest",new(0,0)));  // ↳ Zwei Tomaten werden zu freiem Hausbestand.
        Check(v.RemainingDealWeeks().Single().Evening==new DealEvening(6,0,6),"Ernte genau einmal im Lager");  // ↳ Keine doppelte Anrechnung auf Beet und Lager.
        Good(v.Finish());  // ↳ Tatsächliche Lieferung aller sechs Stück am zweiten Abend.
        Check(v.Deal==null&&v.DealStock(k,1)==0&&Booked(v,"Lieferungen",true)==q.Price&&Booked(v,"Vertragsstrafe",false)==0&&  // ↳ Die zweite Rate zählt als erfüllt.
            Booked(v,"Vertragsbonus",true)==0,"Gedeckter Abend trotz negativer Gesamtabweichung ohne Bonus");  // ↳ Am fehlenden ersten Termin ändert sich nichts.
        Console.WriteLine("OK ABHOLABENDE · vier Tomaten bleiben im Haus · zwei reifen nach · sechs abgeholt trotz Saldo −6 · eine Strafe, kein Bonus");  // ↳ Belegt Liefermenge und Ausfall getrennt.
    }  // ↳ Ende der Probe für zwei aufeinanderfolgende Abende.

    static void SaleCoverage(){  // ↳ Prüft die ausgewählte Ladung gegen die wirkliche Abholung nach dem Verkauf.
        const string k="tomato";var v=Valley.Create(263);  // ↳ Zwei ältere Stücke halten nicht bis zur zweiten Lieferung.
        int gap=Valley.ShelfLife(k)-Valley.DealLead;  // ↳ Die zweite Abholung folgt am Tag nach dem Verfall der ersten Charge.
        Supply(v,k,v.DealQuote(k).Units+2,1);var q=v.DealQuote(k,new(3,gap));Good(v.SignDeal(q));  // ↳ Der erste Termin verbraucht genau die erste Vertragsmenge.
        Until(ref v,q.First+gap-1);  // ↳ Einen Tag vor der zweiten Frist neue Ware hinzufügen.
        int old=v.DealStock(k,1);Check(old==2,"Heute noch zwei ältere Stücke");  // ↳ Beide dürfen heute noch verkauft werden.
        Supply(v,k,q.Units,1);Supply(v,k,1,2);Supply(v,k,1,0);  // ↳ Ein Stück über Soll und ein für den Vertrag ungeeignetes Stück.
        int n=q.Units+1;  // ↳ Für morgen geeignete Menge.
        var saved=ValleyStore.Encode(v);v=ValleyStore.Decode(saved);  // ↳ Die Anzeige muss ohne neuen Auftrag auch nach dem Laden stimmen.
        Check(v.DealSale(k,0,1)==(n,n,0)&&v.DealSale("radish",1,3)==(n,n,0),"Mindergüte und andere Ware");  // ↳ Keine falsche Warnung für fremde Ware.
        Check(v.DealSale(k,1,old+2)==(n,n-2,old+1)&&v.RemainingDealWeeks()[0].Evening.Stock==n&&  // ↳ Vergleicht Vorrat und reduzierte Fahrt mit dem Vertragsplan.
            saved.SequenceEqual(ValleyStore.Encode(v)),"Vorschau mindert den Vorrat nicht");  // ↳ Keine stille Reservierung.
        var offer=v.Offer(v.Market.Id,k,1,old+1)!;Good(v.Ship(offer));  // ↳ Verschickt genau den ohne zusätzliche Lücke zulässigen Teil.
        Check(v.DealSale(k,1,1)==(q.Units,q.Units-1,0),"Unterwegs nicht erneut mitzählen");  // ↳ Die Reservierung wirkt vor der Übergabe.
        for(int i=0;i<1000&&v.Busy;i++)v.Advance(1/Valley.ClockRate);  // ↳ Verkauft die ausgewählten Stücke wirklich.
        Until(ref v,q.First+gap+1);  // ↳ Lässt die zweite Lieferung abbuchen.
        Check(v.Deal is {Done:2,Missed:0}&&Booked(v,"Lieferungen",true)==q.Price,"Zweite Lieferung trotz Verkauf bezahlt");  // ↳ Belegt die Deckung auf dem Tageskonto.
        Console.WriteLine("OK VERTRAGSVORRAT · Güte und Haltbarkeit, Verkaufsvorschau, freie Restmenge nach Versand und zweite Abholung");  // ↳ Meldet den durchgespielten Weg.
    }  // ↳ Ende der Probe zum nächsten Abholabend.
    static void Expiry(){  // ↳ Vergleicht die Restmenge im Plan mit dem tatsächlichen Verderb nach der Abholung.
        const string k="tomato";var v=Valley.Create(263);  // ↳ Eine Tomatencharge hält bis kurz nach dem ersten Liefertermin.
        int units=v.DealQuote(k).Units;Supply(v,k,units+2,1);  // ↳ Die erste Lieferung lässt zwei Stück übrig.
        var q=v.DealQuote(k);int last=v.S.Lots.First(l=>l.K==k).Until;  // ↳ Liest den echten letzten haltbaren Tag.
        Check(q.Weeks.Select(w=>w.Expiring).SequenceEqual([0,2,0,0]),"Zwei Tomaten erreichen die zweite Woche nicht");  // ↳ Das Angebot enthält keine verfrühte Abschreibung.
        Good(v.SignDeal(q));Until(ref v,last);  // ↳ Schließt den ersten Abholabend und lädt den Restbestand neu.
        Check(v.Deal is {Done:1}&&v.DealStock(k,1)==2&&v.RemainingDealWeeks()[0].Expiring==2,"Am letzten Tag noch im Haus, vor Woche zwei fällig");  // ↳ Der gelieferte Teil bleibt ausgebucht.
        int spoiled=v.S.Spoiled;Good(v.Finish());  // ↳ Ohne weitere Abgänge verfällt die verbleibende Ware.
        Check(v.S.Spoiled==spoiled+2&&v.DealStock(k,1)==0&&v.RemainingDealWeeks().All(w=>w.Expiring==0),"Zwei Stück verdorben, keine alte Warnung");  // ↳ Bereits verdorbene Ware taucht in keiner weiteren Woche auf.
    }  // ↳ Ende der Probe zum tatsächlichen Verfall.

    static void Remaining(){  // ↳ BP-066.06 prüft das offene Soll nach einer erfolgreichen und einer verpassten Lieferung.
        const string k="jam";  // ↳ Die lange Haltbarkeit erlaubt die Verteilung eines Vorrats auf mehrere Wochen.
        var v=Valley.Create(263);  // ↳ Verwendet einen eigenen Hof ohne frühere Verpflichtungen.
        v.F.Money=200;  // ↳ Deckt die Strafe für den bewusst ausgelassenen zweiten Termin.
        var q=v.DealQuote(k);  // ↳ Übernimmt die tatsächlich angebotene Wochenmenge und den ersten Abholtag.
        Check(v.RemainingDealWeeks().Count==0,"Kein laufender Vertrag vor der Zusage");  // ↳ Angebote erzeugen keine offenen Verpflichtungen.
        Stock(v,k,q.Units);  // ↳ Ein einziger Wochenvorrat reicht trotz langer Haltbarkeit nicht für zwei Abholungen.
        q=v.DealQuote(k);  // ↳ Prüft die aktualisierte Deckung vor der verbindlichen Annahme.
        Good(v.SignDeal(q));  // ↳ Schließt den Vertrag mit dem angezeigten Vorrat.
        Check(v.RemainingDealWeeks().SequenceEqual(q.Weeks)&&q.FirstGap?.Week==2,"Gleiche Fristen vor und nach Zusage");  // ↳ Erkennt eine abweichende Zuordnung beim Abschluss.
        Until(ref v,q.First+1);  // ↳ Liefert die gesamte vorhandene Menge am ersten Abend.
        var open=v.RemainingDealWeeks();  // ↳ Berechnet die restlichen Abholungen aus dem geladenen Hof.
        Check(open.Count==3&&open[0]==new DealWeek(2,q.First+Valley.DealEvery,0,0,q.Units,new(0,0,q.Units))&&open[^1].Balance==-3*q.Units,"Gelieferte Menge und erledigtes Soll ausgebucht");  // ↳ Die zweite Vertragswoche beginnt wieder mit genau einer Wochenforderung.
        Until(ref v,q.First+Valley.DealEvery+1);  // ↳ Schließt die zweite Woche ohne Vorrat ab.
        Stock(v,k,q.Units);  // ↳ Stellt nur für die dritte Woche Ware bereit.
        var snapshot=ValleyStore.Encode(v);  // ↳ Merkt den Hof mit je einer erfolgreichen und einer ausgefallenen Lieferung.
        open=v.RemainingDealWeeks();  // ↳ Ein verpasster Termin darf das künftige Soll nicht erhöhen.
        Check(open.Count==2&&open[0]==new DealWeek(3,q.First+2*Valley.DealEvery,q.Units,0,q.Units,new(q.Units,0,q.Units))&&  // ↳ Prüft die absolute Wochennummer und den offenen Einzelbedarf.
            open[1]==new DealWeek(4,q.Last,q.Units,0,2*q.Units,new(0,0,q.Units)),"Nur Woche vier offen ohne Deckung");  // ↳ Die dritte Lieferung zählt trotz verbleibender Haltbarkeit nicht doppelt.
        Check(snapshot.SequenceEqual(ValleyStore.Encode(v))&&ValleyStore.Decode(snapshot).RemainingDealWeeks().SequenceEqual(open),"Wochenanzeige ohne Buchung und nach Laden identisch");  // ↳ Vergleicht alle gespeicherten Werte und sämtliche Prognosefelder.
        Until(ref v,q.Last);  // ↳ Verbraucht den zweiten Vorrat und erreicht den letzten Abholtag.
        Check(v.RemainingDealWeeks().Single()==new DealWeek(4,q.Last,0,0,q.Units,new(0,0,q.Units)),"Letzte Woche bis zum Abholabend sichtbar");  // ↳ Der heutige Termin gehört bis zur tatsächlichen Abholung in die Liste.
        Good(v.Finish());  // ↳ Schließt den letzten Abend regulär ab.
        Check(v.RemainingDealWeeks().Count==0,"Nach Vertragsende keine alten Fristen");  // ↳ Eine beendete Vereinbarung hinterlässt keine Vorschau.
    }  // ↳ Ende der Probe zur laufenden Vertragsübersicht.

    static void FrostNight(){  // ↳ Ein echter Abholplan im zweiten Frühling mit und ohne Kälteeinfluss.
        const string k="tomato";var v=Valley.Create(263);  // ↳ Im ersten Frühling bleibt der Hof geschützt.
        Good(v.SetChainRules(0,0,1));  // ↳ Isoliert die Frostregel von Trockenperioden und Dauerregen.
        for(int i=1;i<=56;i++){v.F.Forecast=i==56?"sun":i%3==0?"rain":"cloud";Good(v.Finish());}  // ↳ Erreicht den zweiten Frühling über echte Nachtwechsel.
        v.F.Money=400;v.F.Seeds[k]++;  // ↳ Die Vertragsprobe verfügt über Saat und Betriebsmittel.
        OutletFrost(Reload(v));  // ↳ Prüft die noch ungesäte Fläche auf demselben Frostabend, ohne den Vertragshof zu verändern.
        void Work(Result r){  // ↳ Führt die Aufträge auf dem Hof aus.
            Good(r);for(int i=0;i<2000&&v.Busy;i++)v.Advance(.05);  // ↳ Begrenzt die Wartezeit.
            Check(!v.Busy,"Arbeit am Frostbeet");  // ↳ Erst nach Erledigung die Wirkung prüfen.
        }  // ↳ Ende der Auftragshilfe.
        Work(v.Order("hoe",new(0,0)));Work(v.Order("sow",new(0,0),k));  // ↳ Legt ein Freilandbeet für die heutige Nacht an.
        var bed=v.F.Tiles.Single();bed.Age=bed.Definition.Days-Valley.DealLead;  // ↳ Früheste Ernte am ersten Vertragsabend.
        if(!v.Game.Wet(bed))Work(v.Order("water",new(0,0)));  // ↳ Trennt den Güteverlust von einer Trockenpause.
        Check(v.FrostThreat(bed)&&v.Game.Grade(bed)==1,$"Frostgefahr vor dem ersten Abend · {v.FrostTonight} · Beet {v.BedNight(bed)} · Güte {v.Game.Grade(bed)}");  // ↳ Die nächste Froststufe unterschreitet die Vertragsgüte.
        var offer=v.DealQuote(k);int need=Math.Min(offer.Units,v.Game.HarvestUnits(bed));  // ↳ Der übrige Bedarf liegt bereits im Haus.
        Supply(v,k,offer.Units-need,1);var before=ValleyStore.Encode(v);offer=v.DealQuote(k);  // ↳ Vergleicht die Prognose mit dem unveränderten Stand.
        Check(offer.Weeks[0] is {WarnFrost:true,WarnWater:false,Balance:>=0} first&&first.NightRisk==need&&offer.Weeks.Skip(1).All(w=>w.NightRisk==0)&&  // ↳ Nur die erste Lieferung hängt von dieser Ernte ab.
            before.SequenceEqual(ValleyStore.Encode(v)),"Frostvergleich nur für die von der heutigen Nacht betroffene Lieferung");  // ↳ Der Vergleich ändert weder Wetter noch Ernte.
        Good(v.SignDeal(offer));var live=Reload(v);  // ↳ Derselbe Vergleich gilt nach Zusage und Laden.
        Check(live.RemainingDealWeeks()[0].NightRisk==need,"Frostwarnung nach Laden");  // ↳ Die Prognose ist kein zusätzliches Speicherfeld.
        var reserve=Reload(live);Supply(reserve,k,need,2);  // ↳ Bessere freie Güte ersetzt die gefährdete Ernte.
        Check(reserve.RemainingDealWeeks().All(w=>w.NightRisk==0),"Ersatzware schützt den Termin");  // ↳ Keine pauschale Warnung für das ganze Jahr.
        var covered=Reload(live);var sheltered=covered.F.Tiles.Single();  // ↳ Verwendet dieselbe Kultur und dieselbe Nacht mit Vlies.
        bool protects=covered.FleeceSaves(sheltered);Good(covered.LayFleece(1));  // ↳ Auch mit Vlies kann eine besonders kalte Nacht schaden.
        Check(covered.RemainingDealWeeks()[0].NightRisk==(protects?0:need),"Nur wirksames Vlies hebt die Warnung auf");  // ↳ Die Vertragsvorschau muss die vorhandene Schutzwirkung berücksichtigen.
        Good(covered.Finish());Check((covered.RemainingDealWeeks()[0].Balance>=0)==protects,"Reale Nacht unter Vlies wie vorhergesagt");  // ↳ Vergleicht Schutz und verbleibende Restgefahr mit der echten Pflanzenentwicklung.
        v=Reload(live);v.F.Items["compost"]++;Work(v.Order("feed",new(0,0)));  // ↳ Höhere Güte kann eine Stufe Verlust auffangen.
        Check(v.Game.Grade(v.F.Tiles.Single())==2&&v.RemainingDealWeeks()[0].NightRisk==0,"Vertragsgüte bleibt nach Düngung trotz Frost ausreichend");  // ↳ Eine bloße Frostwarnung am Hof ist keine Mengengefahr.
        Good(v.SetFrostRule(3));  // ↳ Die starke Regel kostet nun ein Stück trotz ausreichender Güte.
        int loss=Math.Max(0,need-v.Game.HarvestUnits(v.F.Tiles.Single())+1);  // ↳ Der vorhandene Überschuss kann den Verlust noch auffangen.
        Check(v.RemainingDealWeeks()[0].NightRisk==loss,"Nur der tatsächliche Mengenunterschied gefährdet die Frist");  // ↳ Prüft die Stückzahl unabhängig von der Gütegrenze.
        var safe=Reload(live);Good(safe.SetFrostRule(0));  // ↳ Vergleichshof ohne Frostwirkung.
        Check(safe.RemainingDealWeeks()[0].NightRisk==0,"Ohne wirksame Frostregel kein Zusatzverlust");  // ↳ Die Regel ist abschaltbar.
        Good(live.Finish());Good(safe.Finish());  // ↳ Lässt die angekündigte Nacht in beiden Höfen tatsächlich verstreichen.
        Check(live.RemainingDealWeeks()[0].Balance==-need&&safe.RemainingDealWeeks()[0].Balance>=0&&live.RemainingDealWeeks()[0].NightRisk==0,"Einmaliger Güteausfall nach der Frostnacht");  // ↳ Der jetzt verbuchte Schaden ist kein weiteres künftiges Risiko.
    }  // ↳ Ende der Frostprobe.

    static void PartialHarvestTime(){  // ↳ Ein zu kleiner Bestand lässt bei Teilabholung noch eine bezahlte Ernte zu.
        const string k="tomato";  // ↳ Sechs Stück je Abholung, am Beet wachsen zwei.
        foreach(bool partial in new[]{false,true}){  // ↳ Auf zwei gleichen Höfen unterscheidet sich nur die Abholregel.
            var v=Valley.Create(263);v.F.Money=200;  // ↳ Die Kasse kann den vollen Fehlbetrag tragen.
            var q=v.DealQuote(k,new(2,1),partial);Good(v.SignDeal(q));Until(ref v,q.First);  // ↳ Erst der Abholtag braucht eine Wegschätzung.
            v.F.Seeds[k]++;  // ↳ Eine Aussaat am freien Hausbeet.
            void Work(Result r){  // ↳ Die Figur arbeitet den Auftrag wirklich ab.
                Good(r);for(int i=0;i<2000&&v.Busy;i++)v.Advance(.05);  // ↳ Der Tageswechsel bleibt außerhalb des Arbeitswegs.
                Check(!v.Busy,"Auftrag für die Teilernte beendet");  // ↳ Keine ungeprüfte Restarbeit.
            }  // ↳ Ende des Arbeitswegs.
            Work(v.Order("hoe",new(0,0)));Work(v.Order("sow",new(0,0),k));  // ↳ Echtes Beet und passende Kultur.
            var bed=v.F.Tiles.Single();bed.Age=bed.Definition.Days;  // ↳ Das Beet ist am Abholtag erntereif.
            Supply(v,k,1,1);var state=ValleyStore.Encode(v);  // ↳ Ein Stück liegt frei im Haus.
            Check(v.RemainingDealWeeks()[0].Evening is {Stock:1,Growing:2,Missing:3},"Drei Stück fehlen auch nach der Ernte");  // ↳ Der Fehltermin ist nicht mehr vollständig zu decken.
            if(!partial){Check(v.TodayDealTrip()==null,"Vollregel braucht keine nutzlose Teilfahrt");continue;}  // ↳ Kein Erlös aus einer Teilmenge bei Vollregel.
            var trip=v.TodayDealTrip();  // ↳ Zeitbedarf vor dem Vergleich erfassen.
            var later=ValleyStore.Decode(state);later.F.Minutes=1439.95;  // ↳ Kurz vor Mitternacht reicht die Zeit nicht.
            Check(later.TodayDealTrip() is {Tight:true,Needed:2,MissingAfter:3},"Teilernte kurz vor Mitternacht gefährdet");  // ↳ Ein bezahlter Teil bleibt möglich, die Zeit reicht hier nicht.
            var occupied=ValleyStore.Decode(state);Good(occupied.Order("walk",occupied.Home.Door));  // ↳ Eine andere Tätigkeit blockiert den geschätzten Weg.
            Check(occupied.TodayDealTrip() is {Minutes:null,MissingAfter:3},"Keine minutengenaue Aussage bei anderer Arbeit");  // ↳ Fehlmenge und Arbeitszeit bleiben getrennt.
            var other=ValleyStore.Decode(state);Good(other.Order("uproot",new(0,0)));  // ↳ Ein zur Räumung vorgesehenes Beet trägt nichts zur Teilernte bei.
            Check(other.TodayDealTrip()==null&&state.SequenceEqual(ValleyStore.Encode(v)),"Gebundene Ware ausgeschlossen, Vorschau ohne Buchung");  // ↳ Die Vorschau verändert den Hof nicht.
            Good(later.Finish());later=Reload(later);  // ↳ Ohne rechtzeitige Ernte geht nur ein Stück an den Abnehmer.
            Check(later.Deal!.Pickups is [{Units:1}]&&Booked(later,"Vertragsstrafe",false)==q.Penalty,"Ein Stück ohne Ernterunde");  // ↳ Tatsächliche Teilbuchung.
            double start=v.F.Minutes;Work(v.Order("harvest",new(0,0)));  // ↳ Der andere Hof bringt zwei zusätzliche Stücke ins Haus.
            double elapsed=v.F.Minutes-start;  // ↳ Reale Dauer einschließlich Entladung.
            Check(v.TodayDealTrip()==null,"Kein weiterer Weg nach der Entladung");  // ↳ Die Strafe bleibt möglich, eine nächste Runde nicht.
            Good(v.Finish());v=Reload(v);  // ↳ Drei Stück trotz verbleibender Fehlmenge.
            Check(v.Deal!.Pickups is [{Units:3}]&&v.F.Money-later.F.Money==2*q.Price/q.Units&&Booked(v,"Vertragsstrafe",false)==q.Penalty,"Teilernte erhöht Erlös bei gleicher einmaliger Strafe");  // ↳ Beide Abholungen unterscheiden sich nur im Erlös.
            Check(trip is {Needed:2,Minutes:>0,Tight:false,MissingAfter:3}&&Math.Abs(trip.Minutes.Value-elapsed)<.22,"Fehlende Wegschätzung für zwei zusätzlich verkaufbare Stücke");  // ↳ Auch eine unvollständige Menge hat einen echten Arbeitsweg.
        }  // ↳ Beide Abholregeln.
        Console.WriteLine("OK TEILERNTE · ein Stück im Haus, zwei zusätzlich abholbar, drei fehlen · Ernte und Rückweg, Zeitnot, Räumung, gleiche Strafe");  // ↳ Vergleich vor und nach der tatsächlichen Übergabe.
    }  // ↳ Ende der Teilernteprobe.

    static void HarvestTime(){  // ↳ Prüft die heutige Ernte bis zum tatsächlichen Eintreffen im Haus.
        const string k="tomato";var v=Valley.Create(263);  // ↳ Der erste Termin bleibt drei Tage entfernt.
        var q=v.DealQuote(k);Good(v.SignDeal(q));  // ↳ Erst ein unterschriebener Vertrag verlangt die Ernte.
        Check(v.TodayDealTrip()==null,"Kein erfundener Arbeitsweg für spätere Termine");  // ↳ Der Standort an einem späteren Tag ist unbekannt.
        Until(ref v,q.First);v.F.Seeds[k]++;  // ↳ Bereitet die eine fehlende Tomate am Abholtag vor.
        void Work(Result r){  // ↳ Führt Gartenschritte mit der echten Hofuhr aus.
            Good(r);for(int i=0;i<2000&&v.Busy;i++)v.Advance(.05);  // ↳ Begrenzt die Wartezeit bei einem fehlerhaften Weg.
            Check(!v.Busy,"Arbeit am Vertragsbeet blockiert");  // ↳ Erst nach vollständig ausgeführter Arbeit weiterprüfen.
        }  // ↳ Ende der Auftragshilfe.
        Work(v.Order("hoe",new(0,0)));Work(v.Order("sow",new(0,0),k));  // ↳ Erzeugt ein Beet mit realem Weg zum Haus.
        var bed=v.F.Tiles.Single();bed.Age=bed.Definition.Days;  // ↳ Nur die Reife wird für die Uhrzeitprobe vorgegeben.
        Supply(v,k,q.Units-1,1);var before=ValleyStore.Encode(v);  // ↳ Genau ein Stück fehlt im Haus.
        var removal=ValleyStore.Decode(before);  // ↳ Dasselbe Beet zuerst zur Räumung vormerken und erst danach über den Auftrag entscheiden.
        Good(removal.Order("uproot",new(0,0)));removal=Reload(removal);  // ↳ Die geplante Entfernung bleibt beim Laden wirksam.
        var reserved=ValleyStore.Encode(removal);  // ↳ Laufender Vertrag und weiterer Angebotsvergleich lesen dieselben Daten.
        Check(removal.RemainingDealWeeks()[0] is {Growing:0,Balance:-1}&&removal.TodayDealTrip()==null&&  // ↳ Ohne die Frischernte fehlt heute genau ein Stück.
            removal.DealGrowing(k,q.Grade,q.First)==0&&removal.DealQuote(k,new(2,1)).Growing==0&&  // ↳ Auch dicht aufeinanderfolgende Termine dürfen die geräumte Kultur nicht nutzen.
            removal.HarvestCalendar().Single().StorageUnits==0&&reserved.SequenceEqual(ValleyStore.Encode(removal)),"Beeträumung bindet die Vertragskultur schon vor der Ausführung");  // ↳ Dieselbe Abgrenzung gilt beim Platzbedarf, ohne selbst Ware zu bewegen.
        var substitute=ValleyStore.Decode(reserved);Supply(substitute,k,1,2);  // ↳ Ein Stück besserer Güte kann die ausgefallene Ernte ersetzen.
        Check(substitute.RemainingDealWeeks()[0] is {Growing:0,Balance:0},"Nur das Lager ersetzt die eingeplante Rodung");  // ↳ Der Ersatz darf nicht zusätzlich zum ursprünglichen Beet zählen.
        removal.Cancel();  // ↳ Erst mit dem Abbruch steht die Frischernte wieder zur Verfügung.
        Check(removal.RemainingDealWeeks().SequenceEqual(v.RemainingDealWeeks())&&removal.TodayDealTrip()!=null,"Abbruch gibt die erwartete Ernte wieder frei");  // ↳ Reife und Weg bleiben unverändert.
        removal=ValleyStore.Decode(reserved);  // ↳ Die zweite Entscheidung lässt den ursprünglichen Auftrag laufen.
        for(int i=0;i<2000&&removal.Busy;i++)removal.Advance(.05);  // ↳ Tatsächlich mit der Wurzel entfernen.
        Check(!removal.Busy&&removal.F.Tiles.Single().Crop==""&&removal.RemainingDealWeeks()[0].Balance==-1,"Räumung hinterlässt die vorhergesagte Fehlmenge");  // ↳ Es entsteht keine Frischware aus der entfernten Pflanze.
        Good(removal.Finish());Check(removal.Deal is {Missed:1},"Erst die Abholung verbucht den Ausfall");  // ↳ Die Vorschau selbst entscheidet keine Vertragsstrafe.
        Console.WriteLine("OK VERTRAGSBEET · Räumung, Laden, Abbruch, Ersatzware und echter Fehltermin bei einem fehlenden Stück");  // ↳ Kennzeichnet alle Entscheidungen für dasselbe erntereife Beet.
        var trip=v.TodayDealTrip();  // ↳ Berechnet eine persönliche Runde ab dem heutigen Standort.
        Check(trip is {Needed:1,Tight:false,Minutes:>0}&&before.SequenceEqual(ValleyStore.Encode(v)),"Ernte und Heimweg ohne Buchung");  // ↳ Keine reservierte Ware und kein tatsächlicher Auftrag.
        double start=v.F.Minutes;Good(v.Order("harvest",new(0,0)));  // ↳ Startet den zuvor nur vorgeschlagenen Weg.
        Check(v.TodayDealTrip()==trip&&GardenRun.Begin(v) is {} plan&&plan.Minutes==trip!.Minutes&&plan.Stops.Single().Unloaded>0,"Zeit wie im vollständigen Arbeitsplan");  // ↳ Das Entladen gehört zum Vorschlag.
        for(int i=0;i<2000&&v.InHand==0&&v.Busy;i++)v.Advance(.05);  // ↳ Hält unmittelbar nach der Ernte vor dem Rückweg an.
        Check(v.InHand>0&&v.TodayDealTrip() is {Minutes:>0} returning&&returning.Minutes<trip!.Minutes,"Im Korb bleibt nur der Rückweg offen");  // ↳ Gepflückte Ware ist noch kein freier Hausbestand.
        for(int i=0;i<2000&&v.Busy;i++)v.Advance(.05);  // ↳ Legt den verbleibenden Weg wirklich zurück.
        Check(!v.Busy&&v.TodayDealTrip()==null&&Math.Abs(v.F.Minutes-start-trip!.Minutes!.Value)<.22,"Nach Ablieferung entfällt der Hinweis innerhalb der Zeittoleranz");  // ↳ Gleiche Toleranz wie bei einem Halt in der Gartenroute.
        Good(v.Finish());Check(v.Deal is {Done:1}&&v.TodayDealTrip()==null,"Echte Abholung nach Rückkehr");  // ↳ Die Folgefrist hat noch keinen Zeitvergleich.
        v=ValleyStore.Decode(before);Good(v.Order("walk",v.Home.Door));  // ↳ Ein anderer Auftrag lässt die Erntezeit offen.
        Check(v.TodayDealTrip() is {Minutes:null,Tight:false,Reason.Length:>0},"Bei belegter Arbeit keine erfundene Dauer");  // ↳ Keine Zeitsperre aus einer Schätzung ableiten.
        v=ValleyStore.Decode(before);v.F.Minutes=1439.95;  // ↳ Eine echte Zeitscheibe bleibt vor dem Tageswechsel.
        Check(v.TodayDealTrip() is {Tight:true},"Offene Ernte kurz vor der Abholung");  // ↳ Die persönliche Runde reicht nicht mehr aus.
        var extra=ValleyStore.Decode(ValleyStore.Encode(v));Supply(extra,k,1,1);  // ↳ Passende Ware ersetzt die letzte Ernte.
        Check(extra.TodayDealTrip()==null,"Zusätzlicher Vorrat hebt die Zeitwarnung auf");  // ↳ Kein unnötiger Arbeitsweg bei ausreichender Hausware.
        Good(v.Order("harvest",new(0,0)));v.Advance(.05);  // ↳ Die Warnung verhindert keinen Auftrag und erzwingt keine Vertragsstrafe.
        Check(v.Deal is {Missed:1}&&v.TodayDealTrip()==null,"Tatsächlicher Ausfall am Abend und kein alter Zeithinweis in der Folgewoche");  // ↳ Die Abholung beurteilt den realen Bestand.
    }  // ↳ Ende der Zeitprobe.

    static void EveningPrice(){  // ↳ Prüft den zugesagten Preis bei gleichzeitiger Vertragsabholung derselben Ware.
        const string k="tomato";  // ↳ Tomaten halten vom Abend bis zur Ankunft am Folgetag.
        var start=Valley.Create(263);start.F.Money=500;  // ↳ Ein gemeinsamer Ausgangshof für beide Wege und beide Personen.
        Good(start.Build("stand",new(0,5)));  // ↳ Eröffnet den persönlichen Verkauf neben dem Dorfmarkt.
        int stand=start.S.Sites.Single(s=>s.Kind=="stand").Id;  // ↳ Alle persönlichen Gebote beziehen sich auf dieselbe Theke.
        var terms=start.DealQuote(k);Good(start.SignDeal(terms));Until(ref start,terms.First);  // ↳ Plant die erste echte Vertragsabholung.
        Supply(start,k,1,1);int id=start.S.Lots.Single(l=>l.K==k).Id;  // ↳ Das zuerst eingelagerte Einzelstück geht an den wartenden Käufer.
        Supply(start,k,terms.Units,1);start.F.Minutes=1439.95;  // ↳ Genau die Vertragsmenge bleibt nach dieser Zusage frei.
        Check(start.F.Options.Market&&start.F.Market[k].Supply<14,"Wirksamer Mengenabschlag am Abend");  // ↳ Ein Festpreis würde die Reihenfolge der Buchungen verdecken.
        List<string> failures=[];  // ↳ Vergleicht alle vier Zusagen auch im fehlerhaften Ausgangsstand.
        foreach(bool helper in new[]{false,true})foreach(bool direct in new[]{false,true}){  // ↳ Prüft Spielperson und Mira an Markt und Hofstand.
            var v=Reload(start);if(helper)Good(v.Hire());  // ↳ Bucht die Schicht genau für die beiden Transporte durch Mira.
            Agent Seller()=>helper?v.Helper:v.Player;  // ↳ Verweist nach jedem Laden auf die Person im aktuellen Hof.
            string path=(helper?"Mira":"Spielperson")+(direct?" am Hofstand":" am Markt");  // ↳ Ordnet jede Abweichung ihrem konkreten Weg zu.
            var market=v.Offer(v.Market.Id,k,1,1,helper)??throw new Exception(path+" · Marktangebot fehlt");  // ↳ Erfasst die unabhängige Preisgrundlage vor Vertragsabholung.
            var sale=direct?v.CompareStand(stand,k,1,1,helper,0).Deals.Values.First():market;  // ↳ Nutzt beim Haushalt dessen vollständiges Einzelgebot.
            Good(v.Ship(sale));v=Reload(v);  // ↳ Sichert die erteilte Zusage noch vor Mitternacht.
            Check(Seller().Dispatch!.Single()==id&&v.DealStock(k,1)==terms.Units,path+" · Reservierung und Rest");  // ↳ Trennt beide Entnahmen derselben Güte.
            v.Advance(.1/Valley.ClockRate);  // ↳ Der Auftrag läuft über den wirklichen Tagesabschluss.
            var job=Seller().Jobs.Single(j=>j.Tool=="sell");  // ↳ Liest die verbindliche Grundlage vor einer möglichen Ladeablehnung.
            var meeting=v.S.People[sale.Buyer].Jobs.First();  // ↳ Auch der empfangende Haushalt muss die alte Grundlage behalten.
            if(job.Agreed!=market.Price||meeting.Agreed!=market.Price){  // ↳ Vergleicht den Tagespreis unabhängig vom persönlichen Aufschlag.
                failures.Add($"{path} · zugesagt {sale.Price} · Basis {market.Price} · nach Abholung {job.Agreed} / {meeting.Agreed}");  // ↳ Belegt die Abweichung beider Auftragsseiten.
                continue;  // ↳ Prüft ohne weitere Buchungen den nächsten Ausgangshof.
            }  // ↳ Ende der Preisgegenprobe.
            v=Reload(v);  // ↳ Erfordert einen gültigen Auftrag auch nach Ende der Schicht.
            Check(v.F.Day==terms.First+1&&v.Deal is {Done:1,Missed:0}&&Booked(v,"Lieferungen",true)==terms.Price&&  // ↳ Der Vertrag wurde am alten Tag einmal bezahlt.
                Seller().Dispatch!.Single()==id&&v.FindLot(id)?.N==1&&v.FreeForSale(k,1)==0&&v.Ledger.Sales==terms.Units,  // ↳ Das reservierte Stück bleibt unterwegs und unverkäuflich.
                path+" · Hausabholung und laufende Lieferung");  // ↳ Trennt Lagerabgang und Tageswechsel.
            decimal cash=v.F.Money,wallet=v.S.People[sale.Buyer].Wallet;  // ↳ Misst nach regulärem Tageslohn und vor Zahlung der zweiten Lieferung.
            for(int i=0;i<4000&&v.Busy;i++)v.Advance(.05);  // ↳ Wartet auf die echte Übergabe am vereinbarten Ort.
            v=Reload(v);var receipt=v.Ledger.Receipts.First();  // ↳ Prüft den gebuchten Beleg auch nach erneutem Laden.
            Check(!v.Busy&&Seller().Dispatch==null&&v.FindLot(id)==null&&v.Ledger.Sales==terms.Units+1&&  // ↳ Das letzte Stück ist genau einmal ausgebucht.
                receipt.Day==v.F.Day&&receipt.Place==sale.Stall&&receipt.Staff==Seller().Id&&receipt.Buyer==sale.Buyer&&  // ↳ Käufer, Lieferperson und Ziel stammen aus derselben Zusage.
                receipt.Goods.Single().Lot==id&&receipt.Value==sale.Price&&v.Ledger.Turnover==terms.Price+sale.Price&&  // ↳ Der Warenbeleg stimmt mit der Summe beider Erlöse überein.
                v.F.Money==cash+sale.Price&&v.S.People[sale.Buyer].Wallet==wallet-sale.Price,path+" · beide Kassen und Lieferbeleg");  // ↳ Verlangt den vollen zugesagten Betrag auf beiden Seiten.
        }  // ↳ Ende der vier Wege.
        Check(failures.Count==0,string.Join(" | ",failures));  // ↳ Keine der beiden Preisgrundlagen darf nachträglich sinken.
        Console.WriteLine("OK ABENDPREIS · Markt und persönliches Haushaltsgebot mit Spielperson und Mira, gleichzeitige Hausabholung, Laden, Ware und beide Kassen");  // ↳ Meldet nur vollständig abgerechnete Fälle.
    }  // ↳ Ende der Gegenprobe zu Preiszusagen über Nacht.

    static void MidnightPickup(){  // ↳ BP-066.06 prüft die tatsächliche Abholung bei einem laufenden Imbiss am Tageswechsel.
        const string k="tomato";  // ↳ Tomaten eignen sich für den Eigenverbrauch und den Liefervertrag.
        var v=Valley.Create(263);  // ↳ Verwendet einen eigenen Hof für die konkurrierenden Aufträge.
        v.F.Money=200;  // ↳ Die Kasse kann die volle Strafe einer fehlenden Lieferung tragen.
        var terms=v.DealQuote(k);  // ↳ Bezieht den Abholtag und alle Beträge aus dem unveränderten Angebot.
        Good(v.SignDeal(terms));  // ↳ Schließt den Vertrag vor der Beschaffung der Ware.
        Until(ref v,terms.First);  // ↳ Geht zum ersten fälligen Abend.
        Supply(v,k,1,1);  // ↳ Dieses einzelne Stück der niedrigsten zulässigen Güte wird für den Imbiss gebraucht.
        Supply(v,k,terms.Units-1,2);  // ↳ Ohne den Imbiss wäre die Wochenmenge gerade vollständig.
        v.Advance(200/Valley.ClockRate);  // ↳ Lässt ausreichend Hunger für einen Imbiss entstehen.
        v.F.Minutes=1439.95;  // ↳ Startet den Auftrag kurz vor dem echten Tageswechsel.
        Good(v.Refresh("snack"));  // ↳ Plant den Eigenverbrauch ein, ohne das Stück bereits zu entnehmen.
        Check(v.IngredientHeld(k,1)&&v.DealQuote(k).Stock==terms.Units-1,"Imbiss belegt das letzte Stück der Wochenmenge");  // ↳ Verlangt die Sperre bereits vor der Abholung.
        var saved=ValleyStore.Encode(v);  // ↳ Alle drei Varianten starten mit derselben Vormerkung.
        foreach(var mode in new[]{"fehlt","Ersatz","Abbruch"}){  // ↳ Vergleicht fehlende Ware, höhere freie Güte und rechtzeitige Freigabe.
            v=ValleyStore.Decode(saved);  // ↳ Eine reservierte Portion bleibt auch nach dem Laden geschützt.
            if(mode=="Ersatz")Supply(v,k,1,2);  // ↳ Erlaubt eine volle Lieferung ausschließlich aus besserer Güte.
            if(mode=="Abbruch")v.Cancel();  // ↳ Gibt die Portion vor dem vereinbarten Abholabend wieder frei.
            bool missed=mode=="fehlt",snack=mode!="Abbruch";  // ↳ Nur die erste Variante unterschreitet die Wochenmenge.
            Check(v.RemainingDealWeeks()[0].Balance==(missed?-1:0),"Offene Woche schützt den Imbiss · "+mode);  // ↳ Vergleicht die angezeigte Deckung mit der nachfolgenden Abholung.
            int free=v.DealStock(k,1);  // ↳ Merkt den im laufenden Vertrag angezeigten Hausvorrat vor der Abholung.
            v.Advance(.05/Valley.ClockRate);  // ↳ Löst die reguläre Abholung vor der Prüfung fortlaufender Aufträge aus.
            v=Reload(v);  // ↳ Prüft die dauerhafte Entnahme oder Freigabe der Ware.
            Check(v.Deal is {} d&&d.Done==(missed?0:1)&&d.Missed==(missed?1:0)&&d.Next==terms.First+Valley.DealEvery&&  // ↳ Nur eine vollständige Lieferung zählt als Erfolg.
                Booked(v,"Lieferungen",true)==(missed?0:terms.Price)&&Booked(v,"Vertragsstrafe",false)==(missed?terms.Penalty:0),"Abholung und Buchung bei Imbiss · "+mode);  // ↳ Kontrolliert Erlös und Strafe am tatsächlichen Termin.
            Check(free==terms.Units-(missed?1:0)&&v.AvailableStock(k,1)==(snack?1:0)&&v.AvailableStock(k,2)==(missed?terms.Units-1:0)&&  // ↳ Eine ausgelassene Lieferung entnimmt auch keine Teilmenge.
                v.IngredientHeld(k,1)==snack,"Freier Vertragsbestand und Eigenverbrauch nach Abholung · "+mode);  // ↳ Der Imbiss bleibt bis zur Ausführung als Auftrag bestehen.
            v.Advance(60/Valley.ClockRate);  // ↳ Lässt die Person den Imbiss nach dem Tageswechsel abschließen.
            Check(!v.Busy&&v.AvailableStock(k,1)==0&&v.Stock==(missed?terms.Units-1:0),"Keine doppelte Entnahme beim Essen · "+mode);  // ↳ Verlangt die genau einmalige Nutzung aller verfügbaren Stücke.
        }  // ↳ Ende der drei Varianten.
    }  // ↳ Ende der Abholprobe.

    static void MinimumGrade(){  // ↳ Nur die Untergrenze wechselt, Termine und Preisregel bleiben gleich.
        const string k="jam";var cycle=new DealCycle(3,1);  // ↳ Die Ware hält auch bis zum dritten Abend.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Die Kasse kann die volle Strafe tragen.
        int n=v.DealQuote(k).Units;  // ↳ Der Betrieb bestimmt die Menge je Abend.
        foreach(int g in new[]{0,1,2})Stock(v,k,n,g);  // ↳ Eine volle Abholung je Güte.
        var before=ValleyStore.Encode(v);  // ↳ Ausgangspunkt für alle Varianten.
        var a=v.DealQuote(k,cycle);  // ↳ Der Standard bleibt A.
        Check(a.Grade==1&&a.FirstGap?.Week==3,"Güte A reicht für zwei Abende");  // ↳ B bleibt dabei außen vor.
        foreach(int grade in new[]{0,1,2}){  // ↳ B deckt alle drei Abende, Premium nur den ersten.
            var farm=ValleyStore.Decode(before);var q=farm.DealQuote(k,cycle,grade:grade);  // ↳ Unabhängige Zusagen ab identischem Bestand.
            var buyer=Valley.Content.Buyers[q.Buyer];  // ↳ Derselbe Abnehmer bietet alle drei Güten an.
            decimal market=Euro.Round(q.Rate!.Basis*(grade==0?.8m:grade==1?1m:1.35m));  // ↳ Prüft die bestehenden Faktoren unabhängig.
            decimal unit=Euro.Round(market*(100+buyer.Premium)/100);  // ↳ Im neuen Hof gibt es keinen Beziehungsaufschlag.
            Check(q.Ok&&q.Grade==grade&&q.Buyer==a.Buyer&&q.Rate is {} rate&&rate.MarketUnit==market&&rate.Unit==unit&&  // ↳ Die Anzeige beschreibt denselben Preis wie der Kern.
                q.Price==unit*n&&farm.DealQuoteParts(k,cycle,grade).Sum(x=>x.Amount)==q.Price,"Stückpreis und Mindestgüte");  // ↳ Bis zum einzelnen Cent vergleichen.
            Check(q.Stock==(3-grade)*n&&q.FirstGap?.Week==(grade==0?(int?)null:4-grade)&&  // ↳ Der nominelle Gesamtbestand reicht, die Güten unterscheiden sich.
                q.Weeks.Take(3-grade).All(w=>w.Evening.ExpectedPickup==n)&&before.SequenceEqual(ValleyStore.Encode(farm)),"Früheste Lücke je Güte");  // ↳ Keine Buchung im Angebot.
            Good(farm.SignDeal(q));farm=Reload(farm);  // ↳ Auch B mit dem Zahlenwert null muss erhalten bleiben.
            Check(farm.Deal?.Grade==grade&&farm.Deal.Rate==q.Rate&&farm.RemainingDealWeeks().SequenceEqual(q.Weeks),"Festpreis und Güte nach Laden");  // ↳ Laufender und angebotener Plan stimmen überein.
            if(grade!=0)Check(farm.Overview().Single(x=>x.Key=="freight").Value.Contains($"Termin {4-grade}, Tag {q.First+3-grade}"),"Erste Lücke in der Übersicht");  // ↳ Auch die Sprungstelle zeigt den richtigen Abend.
            Until(ref farm,q.First);  // ↳ Jeder Tageswechsel führt über den Speicherweg.
            for(int i=0;i<cycle.Count;i++){  // ↳ Die tatsächliche Abholung verbraucht zuerst die niedrigste erlaubte Güte.
                var cash=farm.F.Money;bool full=i+grade<=2;  // ↳ Erst wenn diese und höhere Güten fehlen, fällt die Strafe an.
                Good(farm.Finish());farm=Reload(farm);  // ↳ Belege nach jedem Abend erneut prüfen.
                decimal due=full?q.Price+(i==2?q.Bonus:0):-q.Penalty;  // ↳ B erhält trotz besserer Stücke nur den vereinbarten Preis.
                Check(farm.F.Money==cash+due&&Enumerable.Range(0,3).All(g=>farm.AvailableStock(k,g)==(g<grade||g>grade+i?n:0)),"Güte, Kasse und Bonus am Abend");  // ↳ Minderware bleibt im Haus.
            }  // ↳ Alle drei Abende.
        }  // ↳ Alle zulässigen Güten.
        foreach(int bad in new[]{-1,3,int.MaxValue})Check(!v.DealQuote(k,cycle,grade:bad).Ok&&!v.SignDeal(a with{Grade=bad}).Ok,"Ungültige Mindestgüte");  // ↳ Auch vor einem Indexzugriff abweisen.
        Check(!v.SignDeal(a with{Grade=0}).Ok&&!v.SignDeal(a with{Rate=a.Rate! with{Grade=2}}).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Widersprüchliche Güte vor Zusage");  // ↳ Keine Nebenwirkung bei widersprüchlichem Entwurf.
        var partial=v.DealQuote(k,new(2,1),true,2);Good(v.SignDeal(partial));Until(ref v,partial.First);  // ↳ Der erste volle Abend bindet den gesamten Premiumvorrat.
        Good(v.Finish());v=Reload(v);Stock(v,k,n-1,2);  // ↳ Noch reichlich B und A, aber ein Premiumstück fehlt.
        Good(v.Finish());Check(Booked(v,"Lieferungen",true)==(n-1)*partial.Price/n&&Booked(v,"Vertragsstrafe",false)==partial.Penalty&&  // ↳ Nur bezogene Stücke zählen.
            v.DealStock(k,0)==2*n&&Booked(v,"Vertragsbonus",true)==0,"Teilmenge ohne Auffüllen mit Mindergüte");  // ↳ Fehltermin trotz ausreichender Gesamtmenge.
        Console.WriteLine("OK MINDESTGÜTE · B, A und Premium · erste Lücke, Preisbeleg, echte Abholung und Teilmenge nach Laden");  // ↳ Marker für die Vertragsprobe.
    }  // ↳ Ende der Güteprüfung.

    static void Quantities(){  // ↳ Prüft kleinere Vereinbarungen bis zur tatsächlichen Zahlung und zur letzten Fehlmenge.
        const string k="radish";var v=Valley.Create(263);var cycle=new DealCycle(2,1);  // ↳ Beide Abende liegen innerhalb der Haltbarkeit.
        Supply(v,k,5,1);var before=ValleyStore.Encode(v);var full=v.DealQuote(k,cycle);  // ↳ Drei Stück heute und zwei morgen lassen sich aus fünf Stück entnehmen.
        Check(full.Units==8&&full.Rate is {Quantity:null}&&v.DealQuote(k,cycle,quantity:8).Rate==full.Rate,"Volle Menge mit ursprünglichem Beleg");  // ↳ Eine Rückwahl muss dasselbe Angebot liefern.
        foreach(int n in new[]{int.MinValue,0,9,int.MaxValue})Check(!v.DealQuote(k,cycle,quantity:n).Ok,"Unzulässige Abholmenge "+n);  // ↳ Keine stillschweigende Rundung auf eine andere Zusage.
        for(int n=1;n<=8;n++){  // ↳ Jeder angebotene Wert wirkt sich auf den ganzen Plan aus.
            var q=v.DealQuote(k,cycle,quantity:n);  // ↳ Der Stückpreis folgt weiter allein den vereinbarten Bedingungen.
            Check(q.Ok&&q.Need==2*n&&q.Price==n*full.Rate!.Unit&&q.Penalty==Euro.Round(q.Price*.25m)&&q.Bonus==Euro.Round(q.Price*.2m)&&  // ↳ Bonus und Strafe werden auf die kleinere Basis neu gerundet.
                v.DealQuoteParts(k,cycle,quantity:n).Sum(x=>x.Amount)==q.Price&&q.FirstGap?.Week==(n<=2?(int?)null:n<=5?2:1),"Menge, Preis und erste Lücke "+n);  // ↳ Der fünfte Rest darf nicht in zwei Abenden zählen.
        }  // ↳ Ende der unverbindlichen Angebote.
        Check(!v.SignDeal(full with{Units=3}).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Alte Preiszusage mit anderer Stückzahl");  // ↳ Auch ein plausibler Wert verlangt ein neues Angebot.
        foreach(bool partial in new[]{false,true}){  // ↳ Die kleinere Zusage und die Teilabholung bleiben zwei getrennte Entscheidungen.
            var farm=ValleyStore.Decode(before);var q=farm.DealQuote(k,cycle,partial,quantity:3);  // ↳ Drei Stück werden je Abend fest zugesagt.
            Good(farm.SignDeal(q));farm=Reload(farm);Until(ref farm,q.First);  // ↳ Die Menge muss alle Tageswechsel überstehen.
            Good(farm.Finish());farm=Reload(farm);  // ↳ Die erste Abholung wird vollständig bezahlt.
            Check(farm.Deal is {Units:3,Done:1,Rate:{Quantity:3}}&&farm.DealStock(k,1)==2&&Booked(farm,"Lieferungen",true)==q.Price,"Drei bezahlt, zwei übrig");  // ↳ Zählt Bestand und Kassenbeleg unabhängig.
            Good(farm.Finish());  // ↳ Nur die ausdrücklich erlaubte Teilmenge darf mitgenommen werden.
            Check(farm.Deal==null&&farm.DealStock(k,1)==(partial?0:2)&&Booked(farm,"Lieferungen",true)==(partial?2*q.Rate!.Unit:0)&&  // ↳ Im Vollmodus bleibt die unterdeckte Menge im Haus.
                Booked(farm,"Vertragsstrafe",false)==q.Penalty&&Booked(farm,"Vertragsbonus",true)==0,"Fehltermin bei kleiner Zusage");  // ↳ Keine doppelte Strafe und kein Bonus bei Fehllieferung.
        }  // ↳ Ende der Abrechnungsvarianten.
        Console.WriteLine("OK ABHOLMENGE · 1 bis 8 je Abend, erste Lücke, Preisaufschlüsselung, zwei Abende mit und ohne Teilmenge nach Laden");  // ↳ Nur nach vollständiger Kassenprüfung ausgeben.
    }  // ↳ Ende der Mengenprobe.
    static void PickupBudgetChecks(){  // ↳ Fünf Kürbisse dürfen im Finanzvergleich nicht für acht Zahlungen stehen.
        const string k="pumpkin";var v=Valley.Create(263);v.F.Money=200;Supply(v,k,5,1);  // ↳ Beide Betriebe schöpfen aus dem gleichen Hausvorrat.
        var mill=v.DealQuote(k,new(2,2){Start=2,Stake=40},true,quantity:2,buyer:"mill");Good(v.SignDeal(mill));  // ↳ Am letzten Abend nimmt die Mühle auch ein Stück mit.
        var inn=v.DealQuote(k,new(2,2){Start=1},quantity:2,buyer:"inn");Good(v.SignDeal(inn,true));  // ↳ Das Gasthaus erwartet an beiden Abenden vollständige Mengen.
        var saved=ValleyStore.Encode(v);var week=v.ForecastPickups();var free=v.Forecast();  // ↳ Der alternative Verlauf ersetzt keinen Wert im unveränderten Standardplan.
        Check(week.Select(r=>r.Deadline.Day).SequenceEqual(new[]{2,3,4,5})&&week.Select(r=>r.Units).SequenceEqual(new[]{2,2,0,1})&&  // ↳ Die zweite Vollmenge fehlt, das Reststück bleibt bis zur Mühle.
            week.Select(r=>r.Sales).SequenceEqual(new[]{inn.Price,mill.Price,0,mill.Price/2})&&week.All(r=>r.Bonus==0)&&  // ↳ Kein Bonus bei jeweils einem unvollständigen Abend.
            week.Select(r=>r.FeeLimit).SequenceEqual(new[]{0m,0m,inn.Penalty,mill.Penalty}),"Einzelne Mengen, Erlöse und Risiken je Abend");  // ↳ Keine Strafe aus dem kumulierten Saldo.
        Check(free.High==200+free.Stock&&free.Low==200&&saved.SequenceEqual(ValleyStore.Encode(v)),"Kein zusätzlicher Lagerverkauf und keine vorgezogene Strafe");  // ↳ Der Vergleich bleibt ohne Zahlungswirkung.
        var safe=Reload(v);Supply(safe,k,3,1);var paid=safe.ForecastPickups();  // ↳ Drei weitere Stücke sichern beide Schlussboni.
        Check(paid[2].Bonus==inn.Bonus&&paid[3].Bonus==mill.Bonus&&paid.All(r=>r.FeeLimit==0),"Beide Boni nur bei voller Prognose");  // ↳ Auch bei anderer Strafstufe gilt der vereinbarte Betrag.
        Good(safe.CancelDeal(safe.QuoteDealExit(safe.Deal!)!));safe=Reload(safe);  // ↳ Der aufgegebene Abend und sein möglicher Bonus verschwinden.
        Check(safe.ForecastPickups().Select(r=>r.Deadline.Day).SequenceEqual(new[]{2,3,5})&&safe.ForecastPickups().Sum(r=>r.Bonus)==mill.Bonus,"Kündigung betrifft nur den ausgewählten Betrieb");  // ↳ Der Nachbarvertrag bleibt abrechenbar.
        Until(ref v,2);foreach(var plan in week){  // ↳ Tatsächliche Kasse und Ausgabe über vier Abende mit ausreichender Deckung vergleichen.
            decimal money=v.F.Money;Good(v.Finish());v=Reload(v);  // ↳ Nach jeder Buchung das Ereignis auf dem geladenen Stand prüfen.
            Check(v.F.Money==money+plan.Sales-plan.FeeLimit&&Booked(v,"Lieferungen",true)==plan.Sales&&Booked(v,"Vertragsstrafe",false)==plan.FeeLimit,"Vertragsvergleich stimmt mit dem Abend überein");  // ↳ Der Hof konnte jede vereinbarte Strafe vollständig tragen.
        }  // ↳ Ende der vier Zahlungsabende.
        Console.WriteLine("OK ABHOLBUDGET · fünf Kürbisse über vier Abende, Beträge und Strafen nach Laden, getrennte Schlussboni, Kündigung und keine Doppelzählung im Marktwert");  // ↳ Erst nach der letzten realen Zahlung ausgeben.
    }  // ↳ Ende der Budgetprobe.
    static void RiskShares(){  // ↳ Beide Geldbeträge bleiben auch bei erneuter Vertragsprüfung an dieselbe Stufe gebunden.
        const string k="radish";var seed=Valley.Create(263);seed.F.Money=200;  // ↳ Acht Radieschen ergeben an diesem Morgen 121,20 Euro.
        var cycle=new DealCycle(2,1){Start=1};var raw=ValleyStore.Encode(seed);  // ↳ Die beiden Abende erlauben einen getrennten Vergleich nach der ersten Zahlung.
        foreach(int bad in new[]{int.MinValue,-20,0,1,19,21,99,100,120,int.MaxValue}){  // ↳ Auch die Vorgabe wird nur durch das fehlende Zusatzfeld gespeichert.
            var invalid=cycle with{Stake=bad};Check(!invalid.Valid&&!seed.DealQuote(k,invalid).Ok,"Kein unzulässiges Verhältnis");  // ↳ Keine Berechnung mit ungültigem Anteil.
        }  // ↳ Ende der ausgeschlossenen Eingaben.
        foreach(var (strength,fee,bonus) in new[]{(20,6.06m,4.85m),(40,12.12m,9.70m),(60,18.18m,14.54m),(80,24.24m,19.39m),(100,30.30m,24.24m)}){  // ↳ Die Centwerte sind unabhängig vom produktiven Rechenweg vorgegeben.
            var schedule=cycle with{Stake=strength==100?null:strength};var q=seed.DealQuote(k,schedule);  // ↳ Für jede Stufe gilt derselbe Markt und dieselbe Menge.
            Check(q.Price==121.20m&&q.Bonus==bonus&&q.Penalty==fee&&raw.SequenceEqual(ValleyStore.Encode(seed)),"Vorschau der vereinbarten Beträge");  // ↳ Kein versteckter Aufpreis oder Vorschuss.
            foreach(bool full in new[]{false,true}){  // ↳ Der gleiche Vertrag kann in voller Erfüllung oder mit einem einzigen Fehltermin enden.
                var v=Reload(seed);Good(v.SignDeal(q));Good(v.Finish());Supply(v,k,8,1);Good(v.Finish());v=Reload(v);  // ↳ Erster Abend mit voller Lieferung.
                Check(v.Deal!.Schedule.Strength==strength&&v.F.Money==321.20m,"Vereinbarung nach Laden ohne vorzeitigen Bonus");  // ↳ Die Wahl bleibt über den Zahlungszeitpunkt hinaus bestehen.
                if(full)Supply(v,k,8,1);Good(v.Finish());v=Reload(v);  // ↳ Den zweiten Abend wie im echten Spiel abrechnen.
                Check(v.Deal==null&&v.F.Money==321.20m+(full?121.20m+bonus:-fee)&&Booked(v,"Vertragsbonus",true)==(full?bonus:0)&&Booked(v,"Vertragsstrafe",false)==(full?0:fee),"Entweder Bonus oder Strafe auf den Cent");  // ↳ Keine doppelte Buchung beim Laden.
            }  // ↳ Ende der beiden Zahlungspfade.
        }  // ↳ Ende der vereinbarten Stufen.
        var standard=seed.DealQuote(k);Good(seed.SignDeal(standard));var legacy=ValleyStore.Encode(seed);  // ↳ Unveränderter Standard ohne zusätzliche Terminangaben.
        Check(standard.Rate!.Cycle==null&&ValleyStore.Encode(ValleyStore.Decode(legacy)).SequenceEqual(legacy),"Bisheriger Beleg ohne neuen Risikoanteil");  // ↳ Kein stiller Wechsel bei alten Höfen.
        Console.WriteLine("OK ABHOLANTEIL · fünf gekoppelte Stufen von 6,06 bis 30,30 Euro Strafe und 4,85 bis 24,24 Euro Bonus, je zwei Abende und alte Preisbindung");  // ↳ Tatsächlich gebuchte Beträge für beide Enden protokollieren.
    }  // ↳ Ende der Stufenprüfung.
    static void FullCalendar(){  // ↳ Zwei Verträge belegen alle 112 Abende im gesicherten Rechnungszeitraum.
        var v=Valley.Create(263);v.F.Money=200;const string k="pumpkin";var first=new DealCycle(56,2){Start=1,Spot=true};  // ↳ Das Gasthaus holt an den geraden Tagen ab.
        var daily=new DealCycle(112,1){Start=1};var all=v.DealQuote(k,daily);  // ↳ Ein Einzelvertrag ist ebenfalls bis zum letzten nachprüfbaren Abend möglich.
        Check(all.Ok&&all.Weeks.Count==112&&all.Last==113&&all.Rate!.BoundUntil==113&&!v.DealQuote(k,daily with{Start=2}).Ok,"112 volle Abende und ein Tag zu viel");  // ↳ Keine Zusage nach Ende der belegbaren Preisgeschichte.
        var inn=v.DealQuote(k,first,true,quantity:1,buyer:"inn");Good(v.SignDeal(inn));  // ↳ Die Stückmenge bleibt unabhängig vom Abstand.
        var mill=v.DealQuote(k,new(56,2){Start=2},quantity:1,buyer:"mill");Good(v.SignDeal(mill));  // ↳ An jedem anderen Abend empfängt die Mühle die Ware.
        Check(!v.DealQuote(k,new(1,7){Start=28},quantity:1,buyer:"mill").Ok,"Auch später belegte Abende gesperrt");  // ↳ Der lange Kalender darf keine doppelte Übergabe anbieten.
        Good(v.Finish());v=Reload(v);decimal cash=v.F.Money;int bytes=0;  // ↳ Der Abschlusstag selbst bleibt ohne Lieferung.
        for(int day=2;day<=113;day++){  // ↳ Die letzte Zahlung prüft die älteste noch gespeicherte Preisgrundlage.
            var d=v.Deal!;Check(d.Next==day&&d.Buyer==(day%2==0?"inn":"mill"),"Abwechselnder Käufer am Tag "+day);  // ↳ Nach Laden dieselbe Zuordnung erhalten.
            Supply(v,k,1,1);cash+=v.PickupPrice(d)+(day>=112?d.Bonus:0);Good(v.Finish());  // ↳ Erst an den beiden letzten Abenden fällt je ein Bonus an.
            Check(v.Stock==0&&v.F.Money==cash,"Eine Ware und eine Zahlung am Tag "+day);  // ↳ Die Einnahmen dürfen weder nachgeholt noch doppelt gebucht werden.
            if(day is 65 or 111 or 112 or 113){  // ↳ Kurzen Warenbelegspeicher und äußerste Tagesberichtsgrenze überqueren.
                var image=ValleyStore.Encode(v);bytes=Math.Max(bytes,image.Length);v=ValleyStore.Decode(image);  // ↳ Nach Abschluss eines Käufers den anderen selbständig weiter beliefern.
                Check(ValleyStore.Encode(v).SequenceEqual(image)&&v.F.Money==cash,"Unveränderter Hof nach langem Lieferplan");  // ↳ Kein erneutes Einziehen von Geld, Ware oder Bonus.
            }  // ↳ Ende der gespeicherten Zwischenstände.
        }  // ↳ Ende des vollen Abholkalenders.
        Check(v.Deal==null&&v.F.Reports.Count==112,"Beide langen Verträge geschlossen");  // ↳ Der ursprüngliche Unterschriftstag fällt erst jetzt aus dem Berichtsbestand.
        Console.WriteLine($"OK ABHOLJAHR · 112 Abende, zweimal 56 Abholungen im Wechsel, zwei Schlussboni, höchstens {bytes} Byte in vier Zwischenständen");  // ↳ Messwert statt pauschaler Größenannahme.
    }  // ↳ Ende des Kalendervergleichs.
    static void MarketNights(){  // ↳ Die Tageszahlung unabhängig vom Angebotspreis mit echten Marktbewegungen vergleichen.
        const string k="pumpkin";  // ↳ Kürbisse lassen sich am selben Abend in jeder Güte frisch bereitstellen.
        foreach(int grade in new[]{0,1,2})foreach(bool partial in new[]{false,true}){  // ↳ Alle Klassen mit vollem und mit anteiligem Absatz.
            var v=Valley.Create(263);v.F.Money=200;v.F.Options.Market=true;  // ↳ Ohne Eingriff in den täglichen Nachfrageverlauf.
            var cycle=new DealCycle(3,1){Start=1,Spot=true};var q=v.DealQuote(k,cycle,partial,grade,3,"mill");  // ↳ Der angezeigte Kurs ist zunächst ein Vergleichswert.
            Check(!v.SignDeal(q with{Schedule=cycle with{Spot=false}}).Ok,"Keine heimliche Umstellung auf Festpreis");Good(v.SignDeal(q));  // ↳ Ein Wechsel der Preisregel braucht eine neue Zustimmung.
            Good(v.Finish());v=Reload(v);decimal sum=v.F.Money;  // ↳ Vor dem ersten Termin besteht noch kein Abholbeleg.
            for(int i=0;i<3;i++){  // ↳ Für jeden Abend erst die wirkliche Preisgrundlage lesen, dann abrechnen und prüfen.
                int units=partial&&i==1?2:3;Supply(v,k,units,2);var deal=v.Deal!;  // ↳ Premium erfüllt die vereinbarte Mindestgüte, bezahlt wird weiterhin nur diese.
                decimal unit=ValleyDirector.RewardFor(v.Game.Price(k,grade),1,Valley.Content.Buyers["mill"],q.Rate!.Relations);  // ↳ Vergleich ohne den Abrechnungspfad des Vertrags.
                Check(deal.Price==q.Price&&v.PickupPrice(deal)==3*unit,"Unveränderte Bezugsgröße und aktueller Stückpreis");  // ↳ Vertragsstrafe und Bonus behalten ihren unterschriebenen Wert.
                Good(v.Finish());sum+=units*unit-(units==3?0:q.Penalty)+(i==2&&!partial?q.Bonus:0);v=Reload(v);  // ↳ Eine einzige Fehlmenge kostet den Bonus.
                Check(v.F.Money==sum&&Booked(v,"Lieferungen",true)==units*unit&&v.Stock==0,"Erst Stückpreis, dann tatsächliche Menge");  // ↳ Kein Vorschuss und keine Restzahlung.
                Check(v.F.Reports[^1].Log.Events.Any(e=>e.StartsWith("Abholkurs ·")&&e.Contains($"{units} × {Euro.Show(unit)} = {Euro.Show(units*unit)}")),"Abholbeleg im letzten Tagesbericht");  // ↳ Auch der beendete Vertrag bleibt zur Kontrolle im Kassenrückblick.
                if(i==2){Check(v.Deal==null,"Folge beendet");break;}  // ↳ Nach dem letzten Abend bleibt das Kassenbuch.
                var saved=v.Deal!;var slip=saved.Pickups![i];var spot=slip.Spot!;  // ↳ Frühere Belege bleiben unverändert, auch wenn die nächste Notierung abweicht.
                Check(spot.Unit==unit&&slip.Paid==unit*units&&slip.Units==units&&saved.Price==q.Price,"Fester Vergleich und tatsächliche Zahlung getrennt");  // ↳ Die Tageswerte müssen nach dem Laden vollständig verfügbar sein.
                if(i==1)Check(saved.Pickups[0].Spot!.Unit!=unit,"Tatsächlich verschiedene Abholpreise");  // ↳ Verhindert eine wirkungslose Gegenprobe bei konstantem Kurs.
                string Text(SupplyDeal contract)=>System.Text.Json.JsonSerializer.Serialize(contract,Data.Json);  // ↳ Die äußere Sicherung nach jeder gezielten Manipulation neu schreiben.
                var raw=ValleyStore.Encode(v);var wrong=Reload(v).Deal!;  // ↳ Nur der falsche Einzelbeleg unterscheidet die Kopien.
                foreach(var edit in new[]{slip with{Spot=null},slip with{Spot=spot with{Basis=spot.Basis+.01m}},slip with{Spot=spot with{Unit=unit+.01m}},slip with{Paid=slip.Paid+.01m}}){  // ↳ Fehlende Grundlage, veränderter Kurs und Zahlung getrennt untersuchen.
                    wrong.Pickups=saved.Pickups.SetItem(i,edit);  // ↳ Die versiegelte Originalwelt bleibt unangetastet.
                    try{ValleyStore.Decode(MigrationTests.Edit(raw,Text(saved),Text(wrong),"BPTAL02\n"));Check(false,"Falscher Tagespreis geladen");}  // ↳ Erst der fachliche Abgleich muss die Änderung erkennen.
                    catch(InvalidDataException e)when(e.Message.Contains("(Liefervertrag)")){}  // ↳ Keine sonstige Ladeablehnung als Erfolg zählen.
                }  // ↳ Ende der vier Manipulationsarten.
            }  // ↳ Ende der drei Zahlungen.
        }  // ↳ Ende aller Güte- und Mengenvarianten.
        var fixedList=Valley.Create(263);fixedList.F.Options.Market=false;  // ↳ Bei ausgeschaltetem Markt darf auch die variable Wahl keine Knappheit einrechnen.
        var order=fixedList.DealQuote(k,new(2,1){Start=1,Spot=true},quantity:1);Good(fixedList.SignDeal(order));Good(fixedList.Finish());  // ↳ Bereits morgen gilt der Listenpreis.
        Supply(fixedList,k,1,1);Good(fixedList.Finish());fixedList=Reload(fixedList);  // ↳ Die Liste muss auch nach einem Tageswechsel als solche erkennbar sein.
        Check(fixedList.Deal!.Pickups![0].Spot is {Market:false,Demand:1,Supply:0,Gap:0}&&Booked(fixedList,"Lieferungen",true)==order.Price,"Listenpreis bei ausgeschaltetem Markt");  // ↳ Kein heimlicher Aufschlag.
        Console.WriteLine("OK ABHOLKURS · drei Güten, täglich neu bewertete Voll- und Teilmengen, Strafe und Bonus bei Abschluss fest, neue Kurse und Zahlungen nach Laden geprüft");  // ↳ Erst nach allen unabhängigen Vergleichen melden.
    }  // ↳ Ende der Kursprüfung.
    static void EndAfterNext(){  // ↳ Die nächste Zusage gilt auch nach einer bewussten Kündigung weiter.
        const string k="pumpkin";var farm=Valley.Create(263);farm.F.Money=200;  // ↳ Zwei Abnehmer teilen sich diesen Vorrat.
        var q=farm.DealQuote(k,new(4,2){Start=1},true,quantity:2,buyer:"inn");Good(farm.SignDeal(q));  // ↳ Abende zwei, vier, sechs und acht.
        var other=farm.DealQuote(k,new(1,7){Start=2},quantity:1,buyer:"mill");Good(farm.SignDeal(other));  // ↳ Die fremde Abholung an Tag drei bleibt erhalten.
        var stale=farm.QuoteDealExit(farm.Deal!)!;var snapshot=ValleyStore.Encode(farm);  // ↳ Die Vorschau löst weder Kündigung noch Zahlung aus.
        Check(stale is {OriginalEnd:8,Notice:{LastDay:2,Released:3},Advance:0,Refund:0}&&stale.ReleasedValue==3*q.Price&&stale.LostBonus==q.Bonus&&  // ↳ Kein Vorschuss ist zurückzuzahlen.
            !farm.CancelDeal(stale with{ReleasedValue=0}).Ok&&snapshot.SequenceEqual(ValleyStore.Encode(farm)),"Keine Wirkung eines geänderten Entwurfs");  // ↳ Auch vermeintlich günstigere Folgen verlangen eine neue Gegenüberstellung.
        Good(farm.Finish());Check(!farm.CancelDeal(stale).Ok&&farm.Deal!.Notice==null,"Kein Antrag vom Vortag");  // ↳ Der Abholtag wird separat nochmals geprüft.
        foreach(int n in new[]{1,2}){  // ↳ Einmal hat der Hof schon eine Strafe gezahlt, einmal alle bisherigen Stücke geliefert.
            var v=Reload(farm);Supply(v,k,n,1);Good(v.Finish());v=Reload(v);  // ↳ Auf Tag drei ist die Mühle zuerst dran.
            var inn=v.Contracts.Last();var mill=v.Deal!;var offer=v.QuoteDealExit(inn)!;decimal cash=v.F.Money;  // ↳ Den späteren Vertrag ausdrücklich auswählen.
            Check(v.QuoteDealExit(mill)==null&&offer.LostBonus==(n==1?0:q.Bonus)&&offer.Notice is {LastDay:4,Released:2},"Nur der noch erreichbare Bonus entfällt");  // ↳ Die frühere Strafe ist unabhängig.
            Supply(v,k,3,1);Good(v.CancelDeal(offer));  // ↳ Zwei Stück bleiben für das Gasthaus und eines für die Mühle.
            Check(!v.CancelDeal(offer).Ok&&v.Deal==mill&&v.F.Money==cash&&v.Stock==3&&v.RemainingDealWeeks(inn).Single().Day==4,"Keine Rückzahlung und kein Eingriff in den anderen Vertrag");  // ↳ Doppelklick bleibt folgenlos.
            v=Reload(v);inn=v.Contracts.Last();  // ↳ Kündigungsbeleg und frühere Zahlungen müssen gemeinsam laden.
            Check(inn.Notice==offer.Notice&&inn.Pickups![0].Units==n&&inn.Pickups[0].Fee==(n==1?q.Penalty:0)&&  // ↳ Auch eine frühere Teilabnahme bleibt nachvollziehbar.
                v.DealQuote(k,new(1,7),quantity:1,buyer:"mill").Ok,"Der entfallene Abend sechs wird frei");  // ↳ Neue Zusagen dürfen wieder auf frei gewordene Abende zugreifen.
            var bad=Reload(v);var edited=bad.Contracts.Last();edited.Notice=edited.Notice! with{LastDay=6};Reject(bad);  // ↳ Kein Verschieben des letzten Abends im laufenden Vertrag.
            string Text(SupplyDeal d)=>System.Text.Json.JsonSerializer.Serialize(d,Data.Json);  // ↳ Gezielter Austausch ausschließlich der Kündigungsfrist im vollständigen Stand.
            try{ValleyStore.Decode(MigrationTests.Edit(ValleyStore.Encode(v),Text(inn),Text(edited),"BPTAL02\n"));Check(false,"Verschobene Restpflicht geladen");}  // ↳ Auch nach der Sicherung gilt derselbe letzte Termin.
            catch(InvalidDataException e)when(e.Message.Contains("(Liefervertrag)")){}  // ↳ Nur die fachlich richtige Ablehnung gilt.
            Good(v.Finish());v=Reload(v);Check(v.Stock==2&&v.Deal!.Buyer=="inn"&&v.F.Money==cash+other.Price+other.Bonus,"Andere Vereinbarung voll erfüllt");  // ↳ Der Einzelbonus der Mühle bleibt unberührt.
            Good(v.Finish());v=Reload(v);Check(v.Deal==null&&v.Stock==0&&v.F.Money==cash+other.Price+other.Bonus+q.Price&&Booked(v,"Vertragsbonus",true)==0,"Verbindliche letzte Lieferung ohne Restbonus");  // ↳ Selbst nach zwei vollen Zahlungen gibt es keinen Bonus für die aufgegebene Folge.
            var last=v.RecallContracts("inn").Single(m=>m.Day==4);  // ↳ Auch mit mehreren Vertragspartnern nur die letzte tatsächlich fällige Lieferung merken.
            Check(last.Units==2&&last.Paid==q.Price&&last.Bonus==0&&v.RecallContracts("mill").Single().Bonus==other.Bonus,"Kündigung erhält den Beleg des anderen Käufers");  // ↳ Keine Verwechslung der beiden Bonusregeln.
            decimal final=v.F.Money;Until(ref v,9);Check(v.F.Money==final,"Keine Reststrafe für entfallene Termine");
            Check(!v.RecallContracts("inn").Any(m=>m.Day>4),"Kein Eintrag für entfallene Abholungen");  // ↳ Spätere Abende ändern weder Beleg noch Bilanz.  // ↳ Beide entfallenen Abende bleiben ohne Buchung.
        }  // ↳ Ende der Vergleiche mit und ohne bisherige Strafe.
        Good(farm.CancelDeal(farm.QuoteDealExit(farm.Deal!)!));Good(farm.Finish());  // ↳ Zusätzlich ohne Vorrat am letzten verbindlichen Abend prüfen.
        Check(farm.Deal!.Buyer=="mill"&&Booked(farm,"Vertragsstrafe",false)==q.Penalty,"Letzter Fehlabend trotz Kündigung");  // ↳ Eine Kündigung ersetzt keine fällige Zahlung.
        Console.WriteLine("OK VERTRAGSENDE · nächster Abend bleibt, keine Vorschüsse oder Erstattung, frühere Teilzahlung und Strafe, zweite Zusage, Laden und zwei entfallene Abende");  // ↳ Protokolliert die tatsächlichen Zahlungen.
    }  // ↳ Ende der Kündigungsprobe.
    static void ColdWaitChecks(){  // ↳ Dieselbe Kühlcharge erreicht erst nach drei Nächten die nötige Haltbarkeit.
        const string k="radish";var v=Valley.Create(263);v.F.Money=600;  // ↳ Regulärer kurzer Verfall innerhalb einer Woche.
        Good(v.Build("shed",new(4,3)));int site=v.At(new(4,3))!.Id;Good(v.Install(site));Supply(v,k,1,1);  // ↳ Eigenes Lager und eine echte Charge.
        Good(v.Send(v.PlanFreight(new(0,site,1))));for(int i=0;i<5000&&v.Busy;i++)v.Advance(.1);  // ↳ Nur eingelagerte Ware gewinnt Kühltage.
        var lot=v.S.Lots.Single(l=>l.Store==site);int day=lot.Until+1;  // ↳ Bei sofortiger Fahrt fehlt ein Tag.
        int lead=day-v.F.Day;var terms=v.DealQuote(k,new(1,7){Start=lead==Valley.DealLead?null:lead},quantity:1);  // ↳ Die einzige Abholung liegt hinter der heutigen Haltbarkeit.
        var raw=ValleyStore.Encode(v);var first=v.ColdForPickup(lot.Id,day,null,terms);decimal cost=v.CoolingPlan().Single().Cost;  // ↳ Ohne künftige Käufe und bei gleichem Wetter vergleichen.
        Check(first is {After.ExpectedPickup:0,Wait.Nights:3}&&first.Wait.Value.Ready==v.F.Day+3&&first.Wait.Value.Until==day&&  // ↳ Eine erst geplante Kühlung zählt nicht in die Heimfahrt von heute.
            first.Wait.Value.RoomCost==cost*3&&first.Wait.Value.Heat==v.HeatCoolingShare&&raw.SequenceEqual(ValleyStore.Encode(v)),"Drei Kühlnächte vor Zusage");  // ↳ Der Vergleich benötigt weder Geld noch Material.
        var limited=Reload(v);Good(limited.ConfigureCold(site,1,0));  // ↳ Strombedarf ohne verfügbares Tageslimit.
        Check(limited.ColdForPickup(lot.Id,day,null,terms)?.Wait is {Ready:0,Reason:"Limit überschritten",RoomCost:0},"Kein Gewinn beim Tageslimit");  // ↳ Ein nicht bezahlbarer Lauf rettet die Ware nicht.
        var worn=Reload(v);Good(worn.SetUpkeepRule(true));worn.S.Upkeep!.Wear[site]=99;  // ↳ Eine Nacht vor dem sicheren Ausfall.
        var wait=worn.ColdForPickup(lot.Id,day,null,terms)?.Wait;var week=worn.Forecast();  // ↳ Betrieb und Liefervergleich müssen dieselbe Nacht zählen.
        Check(wait is {Ready:0,Reason:"Ausgefallen"}&&wait.Value.RoomCost==cost&&wait.Value.Stopped==v.F.Day+1&&week.Cooling==cost&&  // ↳ Nur die erste Nacht läuft noch.
            week.Days.Single(x=>x.Expiring==1).Day==lot.Until,"Keine Kühlung jenseits des Ausfalls");  // ↳ Auch die Betriebsübersicht nimmt keinen zusätzlichen Kühltag an.
        Until(ref worn,day);Check(worn.FindLot(lot.Id)==null&&worn.S.Spoiled==1&&worn.Cold(site)!.Paid==cost,"Echter Verderb und nur eine bezahlte Nacht");  // ↳ Die negative Gegenprobe verwendet dieselbe Ware.
        Good(v.SignDeal(terms,true));for(int n=1;n<=3;n++){  // ↳ Der vorgesehene Heimweg bleibt bis zur tatsächlichen Abfahrt frei.
            var quote=v.CoolingPlan().Single();Good(v.Finish());v=Reload(v);  // ↳ Echte Nächte samt Wetterwechsel, nach jeder Nacht erneut laden.
            var check=v.ColdForPickup(lot.Id,day,v.Deal,null);  // ↳ Dieselbe Charge nach bereits gutgeschriebenen Dritteltagen.
            Check(v.F.Reports[^1].Log.Expense.GetValueOrDefault("Kühlstrom")==quote.Cost&&v.RemainingDealWeeks().Single().Evening.Stock==0&&  // ↳ Auch vollständig gekühlte Ware bleibt außerhalb des Hauslagers.
                (n<3?check?.Wait?.Nights==3-n:check is {Wait:null,After.ExpectedPickup:1}),"Kühlgutschrift nach Laden "+n);  // ↳ Die noch erforderlichen Nächte zählen herunter.
        }  // ↳ Ende der echten Kühlnächte.
        Good(v.Send(v.PlanFreight(new(site,0,1,Lot:lot.Id))));for(int i=0;i<5000&&v.Busy;i++)v.Advance(.1);  // ↳ Erst jetzt die Heimfahrt buchen.
        Until(ref v,day);Check(v.DealStock(k,1)==1,"Am letzten haltbaren Abend im Haus");  // ↳ Die Abholung erfolgt noch vor dem Verderb.
        decimal cash=v.F.Money;Good(v.Finish());v=Reload(v);Check(v.F.Money==cash+terms.Price+terms.Bonus&&v.Deal==null&&v.S.Spoiled==0,"Abholung tatsächlich bezahlt");  // ↳ Die Prognose darf keinen Ertrag vorwegnehmen.
        Console.WriteLine("OK KÜHLFRIST · drei Nächte, Limit, Ausfall nach erster Nacht, Verderb oder bezahlte Abholung nach Heimfahrt und Laden");  // ↳ Nachweis der beiden unabhängigen Wege.
    }  // ↳ Ende der Kühlprobe.
    static void ColdTransitChecks(){  // ↳ Den schon bestätigten Ladeschein bis zum tatsächlichen Entladen verfolgen.
        const string k="pumpkin";var farm=Valley.Create(263);farm.F.Money=600;  // ↳ Die zwei Käufer verlangen dieselbe haltbare Ware.
        Good(farm.Build("shed",new(4,3)));int site=farm.At(new(4,3))!.Id;Good(farm.Install(site));  // ↳ Ein echtes Kühlhaus mit erreichbarem Eingang.
        Supply(farm,k,1,1);Supply(farm,k,1,1);Supply(farm,k,1,0);  // ↳ Drei Chargen mit zwei passenden und einer geringeren Güte.
        Good(farm.Send(farm.PlanFreight(new(0,site,3))));  // ↳ Erst die vollständige Runde zum Schuppen ausführen.
        void Arrive(Valley v){for(int i=0;i<6000&&v.Busy;i++)v.Advance(.05);Check(v.Trip==null&&!v.Busy,"Ziel erreicht");}  // ↳ Keine direkte Bestandsänderung durch die Probe.
        Arrive(farm);var lots=farm.S.Lots.Where(l=>l.Store==site).ToArray();int id=lots.First(l=>l.Q==1).Id;  // ↳ Der Auftrag enthält auch die minderwertige Charge.
        Good(farm.SignDeal(farm.DealQuote(k,new(1,7){Start=1},quantity:1,buyer:"inn"),true));  // ↳ Das Gasthaus kommt zuerst.
        Good(farm.SignDeal(farm.DealQuote(k,new(1,7){Start=2},true,quantity:2,buyer:"mill"),true));  // ↳ Ein Stück in der Mühle reicht für eine Teilabholung.
        Valley.ColdPickup View(Valley world,int charge)=>world.ColdForPickup(charge,3,world.Contracts.Last(),null)!;  // ↳ Der ausgewählte Abend ist auch nach dem Laden die zweite Zusage.
        foreach(bool staff in new[]{false,true}){  // ↳ Auch ein fremder Fahrer muss mit seiner tatsächlichen Dauer erscheinen.
            var v=Reload(farm);if(staff)Good(v.Hire());  // ↳ Mira fährt nur mit gebuchter Schicht.
            var plan=v.PlanFreight(new(site,0,3,staff));Good(v.Send(plan));var before=ValleyStore.Encode(v);  // ↳ Eine Fahrt über alle drei Chargen.
            var start=View(v,id);Check(start is {After:null,Trip:null,Free:0,Inbound:{Chosen:1,Product:3,Loaded:false,Arrival.Stock:1,Arrival.ExpectedPickup:1}}&&  // ↳ Die erste Abholung verbraucht eines der zwei passenden Stücke.
                start.Inbound.Staff==staff&&Math.Abs(start.Inbound.Minutes!.Value-plan.Minutes)<1e-7&&lots.All(l=>View(v,l.Id).Inbound==start.Inbound)&&  // ↳ Gleicher Vergleich unabhängig von der im Ladeschein angeklickten Zeile.
                v.DealStock(k,1)==0&&before.SequenceEqual(ValleyStore.Encode(v)),"Nur gebundene Ladung und richtiger Fahrer");  // ↳ Ohne vorzeitige Einlagerung.
            var stopped=Reload(v);stopped.Cancel(staff);Check(stopped.Trip==null&&View(stopped,id).Inbound==null&&View(stopped,id).Free==1,"Vor dem Laden freigegeben");  // ↳ Ein Abbruch am Anfang löst die Reservierung.
            var late=Reload(v);late.F.Minutes=1439.95;  // ↳ Das verbleibende Zeitfenster reicht nicht einmal zum Entladen.
            Check(View(late,id) is {Inbound.Arrival:null} blocked&&blocked.Reason.Contains("Mitternacht"),"Keine sichere Ankunft bei zu später Fahrt");  // ↳ Keine Vorwegnahme eines Folgetags.
            for(int i=0;i<6000&&v.Trip is {Loaded:false};i++)v.Advance(.05);  // ↳ Auf die echte Beladung am Schuppen warten.
            v.Advance(.25);var progress=View(v,id).Inbound!;v=Reload(v);  // ↳ Die begonnene Bewegung wird aus dem Speicher fortgesetzt.
            Check(progress is {Loaded:true,Minutes:>0}&&progress.Minutes<plan.Minutes&&View(v,id).Inbound==progress&&v.DealStock(k,1)==0,"Restweg nach Laden");  // ↳ Kein doppelter Umschlag nach dem Laden.
            var back=Reload(v);back.Cancel(staff);back=Reload(back);Check(View(back,id) is {Inbound:{Returning:true,Arrival:null},Trip:null},"Rückweg bringt keine Hausware");  // ↳ Die Reservierung bleibt bis zur Rückgabe erhalten.
            Arrive(back);Check(View(back,id) is {Inbound:null,Free:1}&&back.DealStock(k,1)==0,"Charge wieder im Schuppen");  // ↳ Erst jetzt ist die Lieferung erneut wählbar.
            double now=v.F.Minutes;Arrive(v);var evening=v.RemainingDealWeeks(v.Contracts.Last()).Single().Evening;  // ↳ Den tatsächlichen Lagerzugang mit beiden Zusagen vergleichen.
            Check(Math.Abs(v.F.Minutes-now-progress.Minutes!.Value)<.16&&evening==progress.Arrival&&v.DealStock(k,1)==2&&View(v,id)==null,"Beide Chargen nur einmal eingelagert");  // ↳ Einschließlich der letzten Zeitscheibe am Haus.
        }  // ↳ Ende beider Fahrten.
        Console.WriteLine("OK HEIMLADUNG · zwei Käufer, drei Chargen, zwei Fahrer, Beladen, Restzeit, Abbruch vor und nach dem Laden, tatsächliche Ankunft");  // ↳ Nachweis des unveränderten Hausbestands während des Transports.
    }  // ↳ Ende der laufenden Heimfahrt.
    static void ColdPickupChecks(){  // ↳ Die Kühlzelle liefert erst nach dem Entladen am Haus.
        const string k="pumpkin";var v=Valley.Create(263);v.F.Money=600;  // ↳ Kürbis hat zwei geeignete Vertragspartner.
        Good(v.Build("shed",new(4,3)));int cold=v.At(new(4,3))!.Id;Good(v.Install(cold));Supply(v,k,1,1);  // ↳ Ein Stück Güte A als eigene Charge.
        Good(v.Send(v.PlanFreight(new(0,cold,1))));  // ↳ Die Kühlware stammt aus einer abgeschlossenen Fahrt.
        void Arrive(){for(int i=0;i<5000&&v.Busy;i++)v.Advance(.1);Check(!v.Busy,"Umlagerung angekommen");v=Reload(v);}  // ↳ Jede Ankunft muss auch nach Laden gelten.
        Arrive();int id=v.S.Lots.Single(l=>l.K==k&&l.Store==cold).Id;  // ↳ Die Kennung aus dem tatsächlichen Bestand übernehmen.
        var expires=v.DealQuote(k,new(2,28){Start=28},true,quantity:2,buyer:"mill");  // ↳ Bis zum zweiten Abend reicht der heutige Kühlgewinn nicht.
        Check(v.ColdForPickup(id,expires.Last,null,expires) is {After.Stock:0},"Kühlware ohne weitere Verlängerung verfallen");  // ↳ Keine künftigen Kühltage voraussetzen.
        var gap=Reload(v);Supply(gap,k,1,1);Good(gap.SignDeal(gap.DealQuote(k,new(1,7){Start=1},quantity:2,buyer:"inn"),true));  // ↳ Die erste Abholung braucht beide Stücke oder nimmt keines.
        var next=gap.DealQuote(k,new(1,7){Start=2},quantity:1,buyer:"mill");  // ↳ Ohne Fahrt bleibt das einzelne Stück für die zweite Zusage frei.
        Check(next.Weeks.Single().Evening.Stock==1&&gap.ColdForPickup(id,3,null,next) is {After.Stock:0,WorseDay:3},"Erste volle Abholung verdrängt spätere Menge");  // ↳ Mehr Ware ist nicht für jeden Abend günstiger.
        Supply(v,k,2,1);  // ↳ Zwei weitere Stücke liegen bereits am Haus.
        var first=v.DealQuote(k,new(1,7){Start=1},quantity:2,buyer:"inn");Good(v.SignDeal(first,true));  // ↳ Zwei Stück braucht der frühere Abholer.
        var second=v.DealQuote(k,new(1,7){Start=2},true,quantity:2,buyer:"mill");var saved=ValleyStore.Encode(v);  // ↳ Der Folgetermin lässt ein Stück als Teilmenge zu.
        var plan=v.ColdForPickup(id,3,null,second);  // ↳ Eine Heimfahrt muss beiden Käufern genügen.
        Check(second.Weeks.Single().Evening.Stock==0&&plan is {Free:1,Capacity:6,Trip.Count:1,After.Stock:1,After.ExpectedPickup:1,WorseDay:0},"Haus und Kühlstück für zwei Abende");  // ↳ Nur der Rest nach der ersten Abholung ist noch frei.
        var premium=v.DealQuote(k,second.Schedule,true,2,2,"mill");  // ↳ Güte A reicht nicht für Premium.
        Check(v.ColdForPickup(id,3,null,premium) is {After:null,Trip:null}&&v.ColdForPickup(id,3,null,second,true) is {After:null,Trip:null},"Güte und nicht gebuchte Aushilfe");  // ↳ Keine Verfügbarkeit erfinden.
        var late=Reload(v);late.F.Minutes=1439.95;  // ↳ Vor Mitternacht fehlt der Heimweg.
        Check(late.ColdForPickup(id,3,null,second) is {After:null,Trip.CanStart:true}&&saved.SequenceEqual(ValleyStore.Encode(v)),"Fahrzeit und unveränderte Vorschau");  // ↳ Die allgemeine Tour bleibt möglich.
        Good(v.SignDeal(second,true));v=Reload(v);var active=v.Contracts.Last();  // ↳ Erst der Nutzer bestätigt die zweite Zusage.
        var live=v.ColdForPickup(id,3,active,null);Check(live?.After==plan!.After,"Vorschau nach Vertragsabschluss und Laden");  // ↳ Beide Verträge gelten weiterhin.
        Good(v.Send(live!.Trip!));Check(v.ColdForPickup(id,3,active,null) is {Free:0,After:null},"Keine doppelte Fahrt");  // ↳ Reservierte Ware ist nicht erneut verfügbar.
        Arrive();Check(v.RemainingDealWeeks(v.Contracts.Last()).Single().Evening==plan.After,"Angekommene Teilmenge entspricht der Vorschau");  // ↳ Tatsächliche Umlagerung statt fingierter Hausbuchung.
        Console.WriteLine("OK ABHOLKÜHLUNG · echte Heimfahrt, Güte, Aushilfe, Zeitfenster und Rest für die zweite Zusage nach Laden");  // ↳ Eigener Nachweis des Kernwegs.
    }  // ↳ Ende des Vergleichs.
    static void ParallelPickups(){  // ↳ Zwei Betriebe verlangen dieselbe Ware an abwechselnden Abenden.
        const string k="pumpkin";var v=Valley.Create(263);v.F.Money=200;Supply(v,k,5,1);  // ↳ Fünf Kürbisse decken zwei volle und eine halbe Abholung.
        var mill=v.DealQuote(k,new(2,2){Start=2},true,quantity:2,buyer:"mill");  // ↳ Die später fällige Mühle unterschreibt zuerst.
        Check(mill.Ok&&mill.First==3&&mill.Last==5&&mill.FirstGap==null&&!v.DealQuote(k,mill.Schedule,buyer:"cafe").Ok,"Nur passende Abnehmer");  // ↳ Ein anderer Betrieb ohne Interesse darf nicht zugreifen.
        Good(v.SignDeal(mill));var raw=ValleyStore.Encode(v);  // ↳ Die erste Unterschrift darf durch die zweite nicht ersetzt werden.
        var conflict=v.DealQuote(k,new(2,2){Start=2},quantity:2,buyer:"inn");  // ↳ Der einzige Hausabholbeleg des Abends ist bereits vergeben.
        Check(!conflict.Ok&&conflict.Block.Contains("Tag 3")&&!v.SignDeal(conflict,true).Ok,"Bereits besetzter Übergabeabend");  // ↳ Auch eine Risikobestätigung übergeht keine belegte Rampe.
        var inn=v.DealQuote(k,new(2,2){Start=1},quantity:2,buyer:"inn");  // ↳ Ein früherer Abend darf die spätere Ware nur nach einem ausdrücklichen Hinweis binden.
        Check(inn.Ok&&inn.Price!=mill.Price&&inn.DisplacedDay==5&&inn.DisplacedUnits==1&&!v.SignDeal(inn).Ok&&raw.SequenceEqual(ValleyStore.Encode(v)),"Frühere Zusage gefährdet die Mühle");  // ↳ Der erste Fehlabend der Mühle bleibt bis zur Bestätigung unverändert.
        Good(v.SignDeal(inn,true));v=Reload(v);  // ↳ Die echte Freigabe bindet beide Abnehmer und beide Preisbelege.
        var both=v.Contracts.ToArray();var rows=both.SelectMany(d=>v.RemainingDealWeeks(d)).OrderBy(r=>r.Day).ToArray();  // ↳ Gemeinsamer Zeitstrahl aus den getrennten Vertragstabellen.
        Check(both.Length==2&&both[0].Buyer=="inn"&&both[1].Buyer=="mill"&&rows.Select(r=>r.Evening.Stock).SequenceEqual([5,3,1,1])&&  // ↳ Bei fehlender Vollmenge bleibt ein Stück für den anderen Abnehmer.
            rows.Select(r=>r.Evening.ExpectedPickup).SequenceEqual([2,2,0,1])&&v.DealPriority().Risk?.Day==4,"Keine Mehrfachnutzung nach Laden");  // ↳ Fünf Stück werden höchstens einmal verbraucht.
        var surplus=Reload(v);Supply(surplus,k,4,1);  // ↳ Neun Stück stehen vier Lieferungen zu je zwei gegenüber.
        var offer=surplus.Offer(surplus.Market.Id,k,1,2)!;var risk=surplus.TradeDealRisk(offer);  // ↳ Zwei Stück aus dem Haus lassen die Mühle am letzten Termin zu kurz kommen.
        Check(surplus.SaleLoss(offer) is {Contract.Buyer:"mill",Day:5,Additional:1,Missing:1,PreviousPickup:2,ExpectedPickup:1}&&  // ↳ Die volle Ladung verkleinert nur die letzte Teilabholung.
            surplus.SaleLoss(surplus.Offer(surplus.Market.Id,k,1,1)!)==null,"Freigabe nur bei wirklichem Abholverlust");  // ↳ Eine geringere Ladung braucht keine Zusatzbestätigung.
        Check(offer.Units==2&&risk.Warning.Contains("Tag 5")&&risk.Reduced==1&&surplus.TradeDealRisk(surplus.Offer(surplus.Market.Id,k,1,1)!).Warning=="","Nur ein freies Stück neben den vier Zusagen");  // ↳ Der Markt darf die gleiche Ware nicht zweimal als frei bewerten.
        string Text(SupplyDeal d)=>System.Text.Json.JsonSerializer.Serialize(d,Data.Json);  // ↳ Bearbeitet nur den zweiten Preisbeleg im gespeicherten Hof.
        var image=ValleyStore.Encode(v);var later=Reload(v).Contracts.Last();string original=Text(later);  // ↳ Die Zusatzliste enthält die Mühle.
        later.Next=2;later.Cycle=later.Schedule with{Start=1};later.Rate=later.Rate! with{Cycle=later.Cycle};  // ↳ Beide Verträge wären einzeln plausibel, teilen aber dieselben Abende.
        try{ValleyStore.Decode(MigrationTests.Edit(image,original,Text(later),"BPTAL02\n"));Check(false,"Doppelt belegter Hausabend geladen");}  // ↳ Die kombinierte Ladeprüfung muss das trotz zweier passender Einzelbelege ablehnen.
        catch(InvalidDataException e)when(e.Message.Contains("(Liefervertrag)")){}  // ↳ Nur der erwartete Widerspruch am Vertragskalender gilt.
        var duplicate=Reload(v);duplicate.S.FurtherDeals!.Add(duplicate.Deal!);Reject(duplicate);  // ↳ Keine zusätzlichen Termine durch mehrfache Referenzen beim Speichern.
        var changed=Reload(v);changed.S.FurtherDeals![0].Price+=.01m;Reject(changed);Check(!changed.Finish().Ok,"Geänderte zweite Zusage");  // ↳ Auch eine spätere Abholung ist vor Tagesabschluss geschützt.
        Good(v.Finish());v=Reload(v);decimal money=v.F.Money;  // ↳ Noch keine Bewegung vor dem ersten Abholtag.
        foreach(var (buyer,taken,price,fee) in new[]{("inn",2,inn.Price,0m),("mill",2,mill.Price,0m),("inn",0,0m,inn.Penalty),("mill",1,mill.Price/2,mill.Penalty)}){  // ↳ Vergleich mit unabhängig erwarteten Tageswerten.
            Check(v.Deal is {} due&&due.Next==v.F.Day&&due.Buyer==buyer,"Richtiger nächster Abnehmer");  // ↳ Nicht die Reihenfolge der Unterschriften entscheidet.
            int stock=v.Stock;Good(v.Finish());v=Reload(v);money+=price-fee;  // ↳ Nach jedem Wechsel auf dem gespeicherten Hof weiterspielen.
            Check(v.Stock==stock-taken&&v.F.Money==money&&Booked(v,"Lieferungen",true)==price&&Booked(v,"Vertragsstrafe",false)==fee&&Booked(v,"Vertragsbonus",true)==0,"Abrechnung "+buyer);  // ↳ Weder doppelter Ertrag noch zweite Strafe.
        }  // ↳ Ende der vier Übergaben.
        Check(v.Deal==null&&v.S.FurtherDeals==null&&v.Stock==0,"Beide Zusagen beendet");  // ↳ Kein leerer Zusatzbestand im Speicherformat.
        Console.WriteLine("OK PARALLELABHOLUNG · Gasthaus und Mühle, fünf Kürbisse, Abholungen 2, 2, 0, 1, belegter Abend, bestätigte Lücke, getrennte Preise und Strafen nach Laden");  // ↳ Eindeutiger Nachweis beider Preiswege.
    }  // ↳ Ende der parallelen Abholprüfung.
    static void WideDates(){  // ↳ Vergleicht jede angebotene Kombination und spielt die Grenzen über echte Abholungen.
        const string k="tomato";var farm=Valley.Create(263);farm.F.Money=200;  // ↳ Die Höfe beginnen bei demselben Markt und Geldstand.
        var original=ValleyStore.Encode(farm);var standard=farm.DealQuote(k);int count=0;  // ↳ Nur der Termin ändert sich zwischen den Angeboten.
        for(int lead=1;lead<=28;lead++)for(int events=1;events<=4;events++)for(int gap=1;gap<=28;gap++){  // ↳ Prüft auch beliebige ungerade Abstände zwischen den Wochen.
            if(events==1&&gap!=7)continue;  // ↳ Ein einzelner Abend hat kein wählbares Intervall.
            var cycle=new DealCycle(events,gap){Start=lead==3?null:lead};var plan=farm.DealQuote(k,cycle);  // ↳ Drei Tage bleiben die eindeutige historische Vorgabe.
            Check(plan.Ok&&plan.First==1+lead&&plan.Last==1+lead+(events-1)*gap&&plan.Price==standard.Price&&plan.Weeks.Count==events&&  // ↳ Der gleiche Festpreis gilt vom morgigen Abend bis zum längsten Angebot.
                plan.Weeks.Select((w,i)=>w.Day==1+lead+i*gap).All(x=>x),"Unstimmige Terminreihe "+cycle);count++;  // ↳ Jeder Zwischentermin ist wichtig, auch bei gedeckter Gesamtsumme.
        }  // ↳ Ende des Angebotsvergleichs.
        Check(count==2380&&original.SequenceEqual(ValleyStore.Encode(farm)),"Alle Terminvarianten ohne Buchung");  // ↳ 28 erste Abende mit je einem Einzeltermin und 84 mehrteiligen Folgen.
        foreach(int days in new[]{1,8,15,28}){  // ↳ Untergrenze, beide Seiten der zweiten Woche und äußerster Abholtag.
            var v=ValleyStore.Decode(original);var cycle=new DealCycle(4,days){Start=days,PartialFrom=2};  // ↳ Auch die neu vereinbarte Teilgrenze muss bis zum letzten Tag erhalten bleiben.
            var q=v.DealQuote(k,cycle,true,quantity:3);Good(v.SignDeal(q));  // ↳ Drei Tomaten je Termin zu einem heute vereinbarten Stückpreis.
            for(int i=1;i<=4;i++){  // ↳ Bis zur letzten Abholung darf es weder einen verfrühten Bonus noch eine Fehlbuchung geben.
                int due=1+i*days;while(v.F.Day<due)Good(v.Finish());  // ↳ Verwendet den echten Tageswechsel einschließlich aller Jahreszeiten.
                v=Reload(v);Check(v.Deal is {} d&&d.Schedule==cycle&&d.Next==due&&d.Done==i-1&&d.Missed==0&&v.F.Money==200+(i-1)*q.Price,"Frist vor Abholung "+due);  // ↳ Am längsten Termin liegt die Zusage genau 112 Tage zurück.
                Supply(v,k,3,1);Good(v.Finish());v=Reload(v);  // ↳ Frische Ware kommt erst am fälligen Tag und wird nur einmal abgeholt.
                Check(v.DealStock(k,1)==0&&Booked(v,"Lieferungen",true)==q.Price&&Booked(v,"Vertragsbonus",true)==(i==4?q.Bonus:0)&&  // ↳ Der Markt der neuen Jahreszeit darf die Rate nicht verändern.
                    v.F.Money==200+i*q.Price+(i==4?q.Bonus:0),"Festpreis bis zur letzten Abholung "+due);  // ↳ Beide Buchungen fließen auf den Cent in die Hofkasse.
            }  // ↳ Ende der echten Abholungen.
            Check(v.Deal==null,"Vertrag nach vier Abholungen beendet");  // ↳ Ein abgeschlossenes Angebot läuft auch nach Laden nicht weiter.
        }  // ↳ Ende des Fristenvergleichs.
        Console.WriteLine("OK LANGFRIST · 2.380 Terminfolgen, Vorlauf und Abstand 1, 8, 15 und 28 Tage, vier Festpreiszahlungen und ein Bonus bis Tag 113 nach Laden");  // ↳ Meldet nur die belegten Zahlungsfolgen.
    }  // ↳ Ende der Prüfung über den längsten Belegzeitraum.
    static void FirstDates(){  // ↳ Ergänzt die 22 bisherigen Folgen mit drei Tagen Vorlauf um alle späteren Anfänge.
        const string k="tomato";var v=Valley.Create(263);v.F.Money=200;  // ↳ Derselbe Markt und dieselbe Kaufkraft für alle Angebote.
        var before=ValleyStore.Encode(v);var standard=v.DealQuote(k);int plans=0;  // ↳ Die Wahl allein darf noch keine Zusage anlegen.
        var reset=new DealCycle(4,7){Start=6} with{Start=null};  // ↳ Nach der Rückwahl gilt die ursprüngliche Folge ohne Zusatzfeld.
        Check(Valley.DealLead==3&&Valley.DealMaxLead==28&&Valley.DealMaxGap==28&&reset==DealCycle.Standard&&reset.Lead==3&&  // ↳ Die frühere Voreinstellung bleibt an Tag vier des neuen Hofs fällig.
            standard.First==4&&standard.Rate is {Cycle:null}&&v.DealQuote(k,reset).Weeks.SequenceEqual(standard.Weeks),"Drei Tage Vorlauf nach Rückwahl");  // ↳ Auch der Festpreisbeleg bleibt im alten Format.
        Check(System.Text.Json.JsonSerializer.SerializeToElement(new DealCycle(2,1),Data.Json).EnumerateObject().Count()==2,"Alte Folge ohne Zusatzfelder");  // ↳ Nur Anzahl und Intervall werden bei der bisherigen Wahl gespeichert.
        for(int lead=4;lead<=7;lead++)for(int count=1;count<=4;count++)for(int gap=count==1?7:1;gap<=7;gap++){  // ↳ Eine Einzelabholung behält den festen Wochenabstand.
            var cycle=new DealCycle(count,gap){Start=lead};var q=v.DealQuote(k,cycle);plans++;  // ↳ Die spätere Abholung verschiebt alle Fälligkeiten gemeinsam.
            Check(q.Ok&&q.Schedule==cycle&&q.Schedule.Lead==lead&&q.Rate?.Cycle==cycle&&q.First==v.F.Day+lead&&q.Last==q.First+(count-1)*gap&&  // ↳ Auch vier wöchentliche Termine müssen den späteren Start behalten.
                q.Weeks.Count==count&&q.Weeks.Select((w,i)=>w.Day==q.First+i*gap&&w.Week==i+1).All(ok=>ok),$"Ersttermin und Folge · {cycle}");  // ↳ Kein ausgelassener oder doppelt angesetzter Tag.
            Check(q.Price==standard.Price&&q.Units==standard.Units&&q.Penalty==standard.Penalty&&q.Bonus==Euro.Round(q.Price*count*.1m)&&  // ↳ Der Vorlauf ändert weder die Konditionen noch den Bonusanteil.
                v.DealQuoteParts(k,cycle).Sum(part=>part.Amount)==q.Price,$"Aufschlüsselung beim späteren Beginn · {cycle}");  // ↳ Der ausgewiesene Stückpreis erklärt den wirklichen Abholbetrag.
        }  // ↳ Ende der 88 zusätzlichen Wahlmöglichkeiten.
        Check(plans==88&&before.SequenceEqual(ValleyStore.Encode(v)),"Terminauswahl ohne Buchung");  // ↳ Die Angebotsprüfung bleibt unverbindlich.
        int n=standard.Units;Supply(v,k,n+1,1);  // ↳ Die erste Abholung lässt eine Tomate am letzten haltbaren Abend übrig.
        var first=v.DealQuote(k,new DealCycle(2,1){Start=4},true);var late=v.DealQuote(k,new DealCycle(2,1){Start=5},true);  // ↳ Vergleicht dieselben Früchte mit einem Tag Unterschied.
        Check(v.S.Lots.First(l=>l.K==k).Until==first.First&&first.Weeks[0].Evening.ExpectedPickup==n&&first.Weeks[1].Expiring==1&&  // ↳ Am Verfallstag ist die Abholung noch möglich.
            late.First==first.First+1&&late.Weeks[0].Expiring==n+1&&late.Weeks[0].Evening.ExpectedPickup==0,"Verfall zwischen den wählbaren Erstterminen");  // ↳ Am Abend danach ist keine Tomate mehr verfügbar.
        Good(v.SignDeal(first));Until(ref v,first.First);int spoiled=v.S.Spoiled;  // ↳ Bis zum Morgen des ersten Termins bleibt die vollständige Menge im Haus.
        Check(v.DealStock(k,1)==n+1&&v.Deal is {Done:0,Missed:0}&&v.F.Money==200,"Keine Frühabholung vor Verfall");  // ↳ Die alte Frist ist schon vorbei.
        Good(v.Finish());v=Reload(v);  // ↳ Nur der nach der Abholung verbliebene Rest verdirbt.
        Check(v.Deal is {Done:1,Next:var due}&&due==first.Last&&v.DealStock(k,1)==0&&v.S.Spoiled==spoiled+1&&Booked(v,"Lieferungen",true)==first.Price,"Abholung vor Verderb");  // ↳ Der zweite Termin bleibt nach dem Laden offen.
        Supply(v,k,n-1,1);decimal cash=v.F.Money,part=first.Price/n*(n-1);  // ↳ Genau eine Tomate fehlt zur zweiten Lieferung.
        Good(v.Finish());v=Reload(v);  // ↳ Das Teilangebot wurde bereits mit dem neuen Beginn bestätigt.
        Check(v.Deal==null&&v.DealStock(k,1)==0&&Booked(v,"Lieferungen",true)==part&&Booked(v,"Vertragsstrafe",false)==first.Penalty&&  // ↳ Nur die wirklich gelieferte Menge wird bezahlt.
            Booked(v,"Vertragsbonus",true)==0&&v.F.Money==cash+part-first.Penalty,"Teilabholung nach verschobenem Beginn");  // ↳ Teilzahlung und Strafe schließen den Bonus aus.
        const string jar="jam";var farm=Valley.Create(263);int season=farm.F.Season;  // ↳ Haltbare Konfitüre liegt schon bei Vertragsabschluss bereit.
        var monthly=new DealCycle(4,7){Start=7};Stock(farm,jar,farm.DealQuote(jar,monthly).Need);  // ↳ Eine einzige Lagerfüllung deckt alle vier Wochen.
        var terms=farm.DealQuote(jar,monthly);Good(farm.SignDeal(terms));farm=Reload(farm);  // ↳ Der längste Vorlauf muss auch bei der üblichen Wochenfolge gespeichert bleiben.
        Check(terms.First==8&&terms.Last==29&&terms.FirstGap==null&&terms.Bonus>0,"Vier gedeckte Wochen ab Tag acht");  // ↳ Der vierte Abend liegt 28 Tage nach der Unterschrift.
        decimal opening=farm.F.Money;  // ↳ Ein vollständig bezahlter Vertrag braucht keine zusätzlichen Einnahmen.
        for(int i=0;i<4;i++){  // ↳ Prüft jede Abholung nach einem echten Wochenwechsel.
            int day=8+i*7;Until(ref farm,day);  // ↳ Jeder Tageswechsel enthält einen Speicherdurchlauf.
            Check(farm.Deal is {} deal&&deal.Schedule==monthly&&deal.Next==day&&deal.Done==i&&deal.Missed==0&&  // ↳ Die vorherige Standardfrist löst keine vorzeitige Abholung aus.
                farm.DealStock(jar,1)==(4-i)*terms.Units&&farm.F.Money==opening+i*terms.Price,"Offene Lieferung am Morgen von Tag "+day);  // ↳ Ware und Zahlungen sind vor dem Abholabend unverändert.
            Good(farm.Finish());farm=Reload(farm);  // ↳ Der ausgehandelte Preis gilt auch nach dem Saisonwechsel.
            Check(Booked(farm,"Lieferungen",true)==terms.Price&&Booked(farm,"Vertragsbonus",true)==(i==3?terms.Bonus:0)&&  // ↳ Der Bonus gehört ausschließlich zum letzten vollständigen Termin.
                Booked(farm,"Vertragsstrafe",false)==0&&farm.DealStock(jar,1)==(3-i)*terms.Units,"Fällige Wochenmenge an Tag "+day);  // ↳ Keine Doppelentnahme nach dem Laden.
        }  // ↳ Ende der vier Abholungen.
        Good(farm.Finish());farm=Reload(farm);  // ↳ Prüft auch den ersten Abend nach dem Vertragsende.
        Check(farm.F.Season!=season&&farm.Deal==null&&farm.F.Money==opening+4*terms.Price+terms.Bonus&&  // ↳ Der ursprünglich vereinbarte Festpreis ist vollständig eingegangen.
            Booked(farm,"Lieferungen",true)==0&&Booked(farm,"Vertragsbonus",true)==0,"Keine Wiederholung der Abschlusszahlung");  // ↳ Kein weiterer Bonus ohne neuen Vertrag.
        Console.WriteLine("OK ERSTTERMIN · drei bis sieben Tage Vorlauf, 88 weitere Folgen, Verfall, Teilabholung, Tage 8, 15, 22 und 29, ein Bonus nach Laden");  // ↳ Bestätigt die zusätzlichen Termine und die tatsächlichen Abende.
    }  // ↳ Ende der Prüfung zum Vertragsbeginn.

    static void Cycles(){  // ↳ BP-066.10 · Prüft alle möglichen Anfangsfolgen sowie tatsächliche Abholungen.
        const string k="tomato";var v=Valley.Create(263);  // ↳ Die Standardfolge dient als unveränderte Preisreferenz.
        var ordinary=v.DealQuote(k);var before=ValleyStore.Encode(v);int plans=0;  // ↳ Selbst 22 Entwürfe dürfen keine Arbeit oder Buchung erzeugen.
        for(int count=1;count<=4;count++)for(int every=count==1?7:1;every<=7;every++){  // ↳ Bei einem einzigen Termin entfällt die Abstandswahl.
            var cycle=new DealCycle(count,every);var q=v.DealQuote(k,cycle);plans++;  // ↳ Erstellt jeden Entwurf am gleichen Markt.
            Check(q.Ok&&q.Schedule==cycle&&q.First==v.F.Day+3&&q.Last==q.First+(count-1)*every&&q.Need==count*q.Units&&  // ↳ Die Bindungsdauer reicht exakt bis zum letzten Abholabend.
                q.Units==ordinary.Units&&q.Price==ordinary.Price&&q.Penalty==ordinary.Penalty&&q.Bonus==Euro.Round(q.Price*count*.1m),"Preis und Bonus je Folge");  // ↳ Der Stückpreis bleibt unabhängig vom Abstand.
            Check(v.DealQuoteParts(k,cycle).Sum(part=>part.Amount)==q.Price,"Aufschlüsselung je Abholung");  // ↳ Der Einzelpreis gilt unabhängig von Zahl und Abstand der Abholungen.
            Check(q.Weeks.Count==count&&q.Weeks.Select((w,i)=>w.Week==i+1&&w.Day==q.First+i*every&&w.Required==(i+1)*q.Units).All(x=>x),"Jeder Termin genau einmal");  // ↳ Alle Fristen und kumulierten Sollmengen stimmen.
            var sample=ValleyStore.Decode(before);Good(sample.SignDeal(q));  // ↳ Die gleiche Zusage darf auf dem identischen geladenen Stand erfolgen.
            Check(Reload(sample).Deal?.Schedule==cycle&&sample.RemainingDealWeeks().SequenceEqual(q.Weeks),"Laufende Folge nach Laden");  // ↳ Vergleicht die Vorschau mit dem unterschriebenen Plan.
        }  // ↳ Ende der vollen Auswahl.
        Check(plans==22&&before.SequenceEqual(ValleyStore.Encode(v)),"Auswahl verändert nichts");  // ↳ Auch wiederholte Vorschauen sind rein lesend.
        foreach(var invalid in new DealCycle[]{new(0,7),new(5,28),new(113,1),new(1,2),new(2,0),new(4,29),new(int.MaxValue,int.MinValue)})  // ↳ Unzulässige Eingaben werden nie zur Berechnung von Fristen benutzt.
            Check(!v.DealQuote(k,invalid).Ok&&!v.SignDeal(ordinary with{Schedule=invalid}).Ok,"Ungültige Folge abweisen");  // ↳ Die erneute Bestätigung prüft dieselben Grenzen.
        var stale=v.DealQuote(k,new(3,2));  // ↳ Zwei Vorschauen mit gleichem Preis und verschiedener Fälligkeit.
        Check(!v.SignDeal(stale with{Schedule=new(3,1)}).Ok&&!v.SignDeal(stale with{Need=1}).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Geänderte Termine ohne Buchung abgewiesen");  // ↳ Preisgleichheit reicht nicht für eine Zusage.
        foreach(var cycle in new DealCycle[]{new(1,7),new(4,1),new(3,2)}){  // ↳ Einmalig, täglich und mit einem freien Tag zwischen Lieferungen.
            v=ValleyStore.Decode(before);var q=v.DealQuote(k,cycle);Good(v.SignDeal(q));  // ↳ Startet alle Durchgänge zum selben Stückpreis.
            bool miss=cycle.Count==3;  // ↳ Der mittlere Termin des dritten Durchgangs bleibt ohne Ware.
            for(int i=0;i<cycle.Count;i++){  // ↳ Jeder Abend wird über das wirkliche Tagesbuch abgerechnet.
                int day=q.First+i*cycle.Every;Until(ref v,day);  // ↳ Überspringt keinen Abholabend und lädt an jedem Morgen neu.
                Check(v.Deal?.Next==day&&v.RemainingDealWeeks().Count==cycle.Count-i&&v.RemainingDealWeeks()[0].Required==q.Units,"Nächster Termin und offene Raten");  // ↳ Geschlossene Raten zählen nicht erneut.
                bool paid=!miss||i!=1,last=i==cycle.Count-1;  // ↳ Ein Ausfall ändert die verbleibenden Fristen nicht.
                if(paid)Supply(v,k,q.Units,1);  // ↳ Die Lieferung ist erst am tatsächlichen Abend abgesichert.
                var cash=v.F.Money;v=Reload(v);  // ↳ Auch unmittelbar vor dem Abholabend sind Preis und Bestand gebunden.
                if(last)v.Advance((1440-v.F.Minutes+.1)/Valley.ClockRate);else Good(v.Finish());  // ↳ Vergleicht freiwilligen Tagesabschluss und natürliches Mitternachtssignal.
                decimal bonus=last&&!miss?q.Bonus:0,fee=paid?0:Math.Min(q.Penalty,cash);  // ↳ Nur durchgehend vollständige Lieferung verdient den Abschlussbonus.
                Check(Booked(v,"Lieferungen",true)==(paid?q.Price:0)&&Booked(v,"Vertragsstrafe",false)==fee&&Booked(v,"Vertragsbonus",true)==bonus&&  // ↳ Jede Buchung steht am vorhergesagten Tag.
                    v.F.Money==cash+(paid?q.Price:0)+bonus-fee&&v.DealStock(k,1)==0,"Tatsächliche Geld- und Warenwirkung der Folge");  // ↳ Weder Bonus noch Preis werden doppelt gutgeschrieben.
                v=Reload(v);  // ↳ Prüft die Belege bei jedem vereinbarten Abstand.
                if(!last)Check(v.Deal is {} d&&d.Pickups?.Count==i+1&&d.Pickups[i].Day==day&&d.Next==day+cycle.Every,"Beleg und Folgetermin nach Laden");  // ↳ Ein fehlender Tag ist keine stille Vertragsverlängerung.
            }  // ↳ Ende der einzelnen Abholungen.
            Check(v.Deal==null&&v.RemainingDealWeeks().Count==0,"Vertrag endet am letzten Termin");  // ↳ Nach Einzelabholung und Abschluss bleibt kein leerer Restvertrag.
        }  // ↳ Ende der Abrechnungsproben.
        v=ValleyStore.Decode(before);  // ↳ Zwei Einzelverträge müssen zwei echte Vorläufe und getrennte Abholungen erfordern.
        for(int order=0;order<2;order++){  // ↳ Nach dem ersten Bonus gibt es keine weitere Ware.
            var q=v.DealQuote(k,new(1,7));var opening=v.F.Money;  // ↳ Das Folgeangebot verwendet den dann aktuellen Markt.
            Check(q.First==4+order*4&&q.First==q.Last,"Vorlauf auch bei erneutem Einzelvertrag");  // ↳ Auch die erneute Zusage startet erst am dritten Abend nach Abschluss.
            Good(v.SignDeal(q));v=Reload(v);  // ↳ Speichert den neuen Vertrag getrennt vom bereits abgerechneten.
            Check(!v.SignDeal(q).Ok&&!v.DealQuote(k,new(2,1)).Ok,"Keine zweite Zusage neben dem Einzelvertrag");  // ↳ Der vorhandene Abholanspruch bleibt exklusiv.
            Until(ref v,q.First);Check(v.F.Money==opening,"Kein Vorschuss bei Einzelabholung");  // ↳ Für das Annehmen allein gibt es weder Geld noch Bonus.
            if(order==0)Supply(v,k,q.Units,1);  // ↳ Nur die erste Lieferung gelingt.
            Good(v.Finish());v=Reload(v);  // ↳ Beendet jeweils genau einen Einzelvertrag.
            Check(v.Deal==null&&v.F.Money==opening+(order==0?q.Price+q.Bonus:-q.Penalty)&&!v.SignDeal(q).Ok,"Ein Bonus nur mit eigener Lieferung, keine erneute Einlösung");  // ↳ Wiederholtes Abschließen ersetzt weder Ware noch Vorlauf.
        }  // ↳ Ende des Wiederholungsversuchs.
        var shortPlan=Valley.DealSchedule(4,10,1,[new(1,4,1,13),new(5,5,1,7,true,true),new(6,7,1,10,true,false,0,0)],new(3,1));  // ↳ Verfall und Wetter müssen dem kurzen Abstand folgen.
        Check(shortPlan[1] is {Day:5,Expiring:3,WaterRisk:7}&&shortPlan[2] is {Day:6,FrostRisk:10},"Wasser, Verfall und Frost am täglichen Abholtermin");  // ↳ Bei kurzem Abstand zählt die Nacht weiter nur einmal.
        Console.WriteLine("OK VERTRAGSFOLGEN · 22 Varianten · eine Abholung mit Bonus, vier tägliche Abholungen, drei alle zwei Tage mit Ausfall · Laden, Fristen, echte Kasse");  // ↳ Kennzeichnet die gesonderte Abnahme der Terminwahl.
    }  // ↳ Ende der Variantenprobe.

    static void PickupProof(){  // ↳ Den tatsächlichen Leser mit einzeln geänderten Vertragsfeldern prüfen.
        const string k="radish";  // ↳ Vier Lieferungen mit überschaubarer Stückzahl.
        var v=Valley.Create(263);  // ↳ Jede Variante beginnt mit derselben Unterschrift.
        var q=v.DealQuote(k);  // ↳ Alle Beträge aus dem normalen Angebot beziehen.
        Good(v.SignDeal(q));  // ↳ Die erste Abholung liegt noch in der Zukunft.
        static byte[] Changed(Valley farm,Action<SupplyDeal> change){  // ↳ Nur eine Kopie des Vertrages ändern und alle echten Tagesbücher erhalten.
            string Text(SupplyDeal d)=>System.Text.Json.JsonSerializer.Serialize(d,Data.Json);  // ↳ Das bestehende Speicherformat verwenden.
            var raw=ValleyStore.Encode(farm);  // ↳ Erst vom gültigen Hof ausgehen.
            var copy=ValleyStore.Decode(raw).Deal!;  // ↳ Unabhängige Belegliste und Zähler laden.
            change(copy);  // ↳ Den jeweiligen Widerspruch erzeugen.
            return MigrationTests.Edit(raw,Text(farm.Deal!),Text(copy),"BPTAL02\n");  // ↳ Die fachliche Ladeprüfung erreichen.
        }  // ↳ Ende der Kopie.
        static void Deny(Valley farm,Action<SupplyDeal> change,string why){  // ↳ Nur der erwartete Vertragsfehler belegt die Gegenprobe.
            var bytes=Changed(farm,change);  // ↳ Vor dem Versuch die Änderung überprüfen lassen.
            try{ValleyStore.Decode(bytes);}  // ↳ Der echte Ladevorgang muss den Widerspruch erkennen.
            catch(InvalidDataException e)when(e.Message.Contains("(Liefervertrag)")){return;}  // ↳ Andere Lesefehler dürfen die Probe nicht bestehen.
            throw new Exception("Abholung trotz Widerspruch · "+why);  // ↳ Die genaue Lücke benennen.
        }  // ↳ Ende der Leseprobe.
        Deny(v,d=>d.Rate=d.Rate! with{Quantity=d.Units},"Zweites Format für die volle Vertragsmenge");  // ↳ Alte Höfe bleiben eindeutig.
        var small=Valley.Create(263);Good(small.SignDeal(small.DealQuote(k,DealCycle.Standard,quantity:3)));  // ↳ Auch bei der bisherigen Terminfolge darf die Menge abweichen.
        Deny(small,d=>d.Rate=null,"Kleinere Menge ohne Preisbeleg");  // ↳ Die alte Ausnahme gilt nur für die ursprüngliche Vertragsmenge.
        Deny(small,d=>d.Rate=d.Rate! with{Quantity=4},"Abweichende Stückzahl im Beleg");  // ↳ Der Preis allein ersetzt nicht die Übereinstimmung mit dem Auftrag.
        Deny(small,d=>d.Rate=d.Rate! with{Market=null},"Mengenwahl mit altem Preisbeleg");  // ↳ Keine neuen Konditionen im Zwischenformat.
        Deny(small,d=>d.Units=2,"Abweichende Stückzahl im Vertrag");  // ↳ Kontrolliert die Gegenseite derselben Vereinbarung.
        static void DenyHouse(Valley farm,Func<DeliveryEntry,DeliveryEntry> change,string reason,bool duplicate=false){  // ↳ Verändert nur das Warenbuch einer unabhängig geladenen Kopie.
            var copy=Reload(farm);var rows=copy.Ledger.Receipts;  // ↳ Der bestätigte Vertrag und das Tagesbuch bleiben unverändert.
            int index=rows.FindIndex(r=>r.Place==copy.Home.Id&&r.Purpose=="Anfrage");  // ↳ Eine parallele Marktanfrage zählt nicht als Hausabholung.
            Check(index>=0,"Hausbeleg für Gegenprobe fehlt");  // ↳ Verlangt eine tatsächlich ausgeführte Abholung.
            var altered=change(rows[index]);  // ↳ Der einzelne Eintrag bleibt ein formal gültiger Warenbeleg.
            if(duplicate)rows.Insert(index,altered);else rows[index]=altered;  // ↳ Prüft auch das doppelte Ansetzen einer einzigen Hausabholung.
            Check(Valley.ValidLedger(copy.S),"Ungültiger Warenbeleg außerhalb der Vertragsprüfung · "+reason);  // ↳ Isoliert den Widerspruch zum Vertrag von allgemeinen Formatfehlern.
            try{SnapshotRules.Validate(copy.S,loading:true);}  // ↳ Prüft den geänderten Hof mit den Regeln des Ladens.
            catch(InvalidDataException e)when(e.Message.Contains("(Liefervertrag)")){return;}  // ↳ Andere Fehler dürfen die Gegenprobe nicht erfüllen.
            throw new Exception("Widersprüchlicher Hausbeleg angenommen · "+reason);  // ↳ Nennt die ungeschützte Zuordnung.
        }  // ↳ Ende der Gegenprobe mit unverändertem Abholbeleg.
        static void Reprice(SupplyDeal d,decimal basis){  // ↳ Alle abhängigen Felder zusammen mit einer falschen Preisgrundlage ändern.
            var rate=d.Rate!;  // ↳ Den tatsächlichen Käufer und den gebundenen Aufschlag beibehalten.
            decimal unit=ValleyDirector.RewardFor(Euro.Round(basis),1,Valley.Content.Buyers[d.Buyer],rate.Relations);  // ↳ Die normale Vertragsgüte und die gemeinsame Stückrechnung verwenden.
            d.Rate=rate with{Basis=basis,Unit=unit};d.Price=unit*d.Units;  // ↳ Auch der ausgerechnete Betrag soll zum falschen Ansatz passen.
            d.Penalty=Euro.Round(d.Price*Valley.DealPenaltyShare);d.Bonus=Euro.Round(d.Price*d.Schedule.Count*Valley.DealBonusShare);  // ↳ Keine Ablehnung wegen veralteter Folgepreise.
        }  // ↳ Ende der gemeinsamen Preisänderung.
        var premium=Valley.Create(263);Good(premium.SignDeal(premium.DealQuote(k,DealCycle.Standard,grade:2)));  // ↳ Premium mit derselben Terminfolge wie ein Altvertrag.
        Deny(premium,d=>d.Grade=1,"Mindestgüte nur am Vertrag verändert");  // ↳ Der Beleg bleibt verbindlich.
        Deny(premium,d=>d.Rate=d.Rate! with{Grade=0},"Güte nur im Preisbeleg geändert");  // ↳ Auch ein einzelner Belegfehler reicht.
        Deny(premium,d=>{d.Grade=0;d.Rate=d.Rate! with{Grade=0};},"Beide Güten geändert, Stückpreis unverändert");  // ↳ Preis gegen den Marktansatz nachrechnen.
        Deny(premium,d=>d.Rate=null,"Premium als Altvertrag ausgegeben");  // ↳ Die Wahl ist nur mit Preisbeleg zulässig.
        Deny(premium,d=>d.Rate=d.Rate! with{Market=null},"Premium ohne Marktgrundlage");  // ↳ Kein Rückfall auf einen unvollständigen Beleg.
        var altered=Reload(premium);altered.Deal!.Grade=1;Reject(altered);Check(!altered.Finish().Ok,"Geänderte Güte im laufenden Spiel");  // ↳ Keine Abholung bei veränderter Zusage.
        var chosen=Valley.Create(263);var partial=chosen.DealQuote(k,new(2,1),true);Good(chosen.SignDeal(partial));  // ↳ Eine freiwillige Teilklausel bindet auch die Bestätigung.
        Deny(chosen,d=>d.AllowPartial=false,"Teilmenge nur am Vertrag entfernt");  // ↳ Der Preisbeleg muss dieselbe Regel enthalten.
        Deny(chosen,d=>d.Rate=d.Rate! with{AllowPartial=false},"Teilmenge nur im Preisbeleg entfernt");  // ↳ Der Gegenfall gilt ebenfalls.
        Deny(v,d=>d.AllowPartial=true,"Altvertrag nachträglich erweitert");  // ↳ Unveränderte Verträge behalten die Vollregel.
        var live=Reload(chosen);live.Deal!.AllowPartial=false;Reject(live);Check(!live.Finish().Ok,"Laufende Wahl geändert");  // ↳ Auch vor dem Speichern ist der Vertrag unveränderlich.
        Until(ref chosen,partial.First);Supply(chosen,k,3,1);chosen.F.Money=1.23m;Good(chosen.Finish());chosen=Reload(chosen);  // ↳ Drei abgerechnete Stücke mit durch die Kasse begrenzter Strafe.
        var piece=chosen.Deal!.Pickups!.Single();  // ↳ Je Änderung wird der echte Leser mit einem einzeln verfälschten Stand geprüft.
        void Alter(DealPickup slip,string why)=>Deny(chosen,d=>d.Pickups=d.Pickups!.SetItem(0,slip),why);  // ↳ Die unveränderte Referenz bleibt für alle Versuche gleich.
        Alter(piece with{Before=null},"Fehlende Teilgrundlage");  // ↳ Ohne den Ausgangsbestand ist die Menge unbelegt.
        Alter(piece with{Units=2,Paid=partial.Price/partial.Units*2},"Verkleinerte Teilmenge und Zahlung");  // ↳ Eine passende Multiplikation allein beweist die Menge nicht.
        Alter(piece with{Paid=piece.Paid+.01m},"Falscher Teilerlös");  // ↳ Auch ein Cent muss auffallen.
        Alter(piece with{Fee=0},"Gelöschte Teilstrafe");  // ↳ Der Tagesbericht verlangt genau diese Strafe.
        Alter(piece with{Before=piece.Before!.Value with{Cash=0}},"Falsche Kasse vor Übergabe");  // ↳ Keine Änderung der Deckelung durch den neuen Erlös.
        Alter(piece with{Before=piece.Before!.Value with{Offered=4}},"Falscher freier Bestand");  // ↳ Bereits verwendete Stücke nicht erneut als frei melden.
        Alter(piece with{Units=0,Paid=0,Before=piece.Before!.Value with{Offered=0}},"Gelöschter Verkauf trotz Tagesumsatz");  // ↳ Der Tagesumsatz muss den Beleg unabhängig bestätigen.
        var prior=piece.Before!.Value;  // ↳ Verwendet die ursprüngliche Kasse und die bis zur Abholung gebuchten Verkäufe.
        decimal agreed=partial.Price/partial.Units;  // ↳ Ein Stück zum vereinbarten Preis wechselt rechnerisch den Verkaufsweg.
        var house=chosen.Ledger.Receipts.Single(r=>r.Day==piece.Day&&r.Place==chosen.Home.Id&&r.Purpose=="Anfrage");  // ↳ Der Warenbeleg bleibt beim Ändern des Vertrags unangetastet.
        Check(piece.Units==3&&prior.Offered==3&&house.Goods.Sum(g=>g.N)==3&&house.Value==piece.Paid&&piece.Paid==3*agreed,"Hausbeleg über drei Stück");  // ↳ Belegt den Ausgangsfall unabhängig vom Tagesumsatz.
        var shifted=prior with{Offered=2,Sold=prior.Sold+1,Income=prior.Income+agreed};  // ↳ Verlegt das dritte Stück samt Erlös in die angeblich früheren Verkäufe.
        var smaller=piece with{Units=2,Paid=piece.Paid-agreed,Before=shifted};  // ↳ Lässt Tag, Kasse und Vertragsstrafe unverändert.
        var daily=chosen.F.Reports[^1].Log;  // ↳ Vergleicht die geänderten Angaben mit dem echten Abschluss.
        Check(shifted.Sold+smaller.Units==daily.Sales.GetValueOrDefault(k)&&shifted.Income+smaller.Paid==daily.Income.GetValueOrDefault("Lieferungen")&&  // ↳ Stückzahl und Erlös stimmen weiterhin mit dem Tagesbuch überein.
            smaller.Paid==2*agreed&&smaller.Fee==Math.Min(partial.Penalty,shifted.Cash)&&smaller.Fee==daily.Expense.GetValueOrDefault("Vertragsstrafe"),"Gleiche Tagesbilanz und Teilstrafe");  // ↳ Auch Preis und begrenzte Strafe bleiben plausibel.
        Alter(smaller,"Zwei statt drei Stück trotz ausgeglichener Tageswerte und erhaltenem Hausbeleg");  // ↳ Verlangt die Ablehnung beim echten Laden wegen des Vertragswiderspruchs.
        Console.WriteLine("OK TEILBELEG · drei Stück am Haus · zwei im Vertrag trotz gleicher Tagesmenge, Einnahmen und Strafe abgewiesen");  // ↳ Meldet den Erfolg erst nach der gezielten Ablehnung.
        string EntryText(DeliveryEntry entry)=>System.Text.Json.JsonSerializer.Serialize(entry,Data.Json);  // ↳ Verwendet das Speicherformat des Warenbuchs.
        var intact=ValleyStore.Encode(chosen);  // ↳ Beide Gegenproben beginnen am selben unveränderten Hof.
        foreach(decimal offset in new[]{-.01m,.01m}){  // ↳ Verschiebt ausschließlich den Hausbetrag um einen Cent in beide Richtungen.
            var changed=MigrationTests.Edit(intact,EntryText(house),EntryText(house with{Value=house.Value+offset}),"BPTAL02\n");  // ↳ Der Vertrag und seine Tagesabrechnung bleiben gültig.
            try{ValleyStore.Decode(changed);}  // ↳ Lädt den Hof mit widersprüchlichem Einzelbeleg über den regulären Speicherweg.
            catch(InvalidDataException e)when(e.Message.Contains("(Liefervertrag)")){continue;}  // ↳ Nur der erwartete Belegwiderspruch besteht die Probe.
            throw new Exception("Abweichender Warenwert der Hausabholung zugelassen");  // ↳ Ein fehlerhafter Betrag darf die Zuordnung nicht aufheben.
        }  // ↳ Ende des Vergleichs beider Centabweichungen.
        Check(intact.SequenceEqual(ValleyStore.Encode(ValleyStore.Decode(intact))),"Unveränderter Teilbeleg nach beiden Gegenproben");  // ↳ Der korrekte Hof lässt sich unverändert fortsetzen.
        Console.WriteLine("OK HAUSWERT · drei Stück, Hausquittung um je einen Cent zu hoch oder zu niedrig abgewiesen, gültiger Hof unverändert geladen");  // ↳ Bestätigt erst nach erfolgreichem Laden des Kontrollstands.
        DenyHouse(chosen,r=>r with{Goods=[r.Goods[0] with{N=partial.Units+1}]},"Über dem Soll trotz gleichem Erlös");  // ↳ Eine unzulässige Menge darf den Preisvergleich nicht abschalten.
        DenyHouse(chosen,r=>r with{Buyer=r.Buyer==2?3:2},"Anderer Abnehmer");  // ↳ Auch ein anderer gültiger Haushalt widerspricht der Zusage.
        DenyHouse(chosen,r=>r with{Staff=1},"Mira statt Abholung am Haus");  // ↳ Die Abholung des Betriebs ist keine Fahrt der Aushilfe.
        DenyHouse(chosen,r=>r with{Goods=r.Goods.Select(g=>g with{K="tomato"}).ToArray()},"Andere Ware");  // ↳ Belässt Menge und Wert beim Austausch der Radieschen unverändert.
        DenyHouse(chosen,r=>r with{Goods=r.Goods.Select(g=>g with{Q=0}).ToArray()},"Unter Mindestgüte");  // ↳ Prüft jede gelieferte Güte gegen die unterschriebene Untergrenze.
        DenyHouse(chosen,r=>r,"Doppelte Abholung",duplicate:true);  // ↳ Der einzige laufende Vertrag hat höchstens einen Abruf pro Tag.
        Deny(chosen,d=>{d.AllowPartial=false;d.Rate=d.Rate! with{AllowPartial=false};},"Beide Klauseln nach Teilübergabe entfernt");  // ↳ Mit Teilbeleg ist der Wechsel in den Altmodus unzulässig.
        Deny(chosen,d=>{d.Done=1;d.Missed=0;},"Teillieferung als voller Erfolg");  // ↳ Auch ein bezahlter Teil verwirkt den Bonus.
        var shortTerm=Valley.Create(263);Good(shortTerm.SignDeal(shortTerm.DealQuote(k,new(3,2))));  // ↳ Belegt einen vom bisherigen Standard abweichenden Vertrag.
        Deny(shortTerm,d=>d.Cycle=new(3,1),"Abstand ohne passenden Preisbeleg");  // ↳ Die erste Fälligkeit allein erkennt diesen Tausch nicht.
        Deny(shortTerm,d=>d.Rate=d.Rate! with{Cycle=null},"Terminfolge im Beleg entfernt");  // ↳ Die Zusage im Preisbeleg muss vollständig bleiben.
        Deny(shortTerm,d=>d.Rate=null,"Sonderfolge ohne Beleg");  // ↳ Altverträge erlauben ausschließlich den bisherigen Standard.
        Deny(shortTerm,d=>{d.Cycle=new(3,8);d.Rate=d.Rate! with{Cycle=d.Cycle};},"Überlanger Abstand in beiden Feldern");  // ↳ Auch gemeinsam geänderte Felder brauchen einen zulässigen Wert.
        Deny(shortTerm,d=>{d.Cycle=new(4,2);d.Rate=d.Rate! with{Cycle=d.Cycle};},"Längere Folge mit unverändertem Bonus");  // ↳ Der gebundene Gesamtwert ist Teil des Belegs.
        shortTerm.Deal!.Cycle=new(3,1);Reject(shortTerm);Check(!shortTerm.Finish().Ok,"Geänderter Abstand vor Tagesabschluss");  // ↳ Auch im laufenden Spiel ist Umplanung nach Unterschrift unzulässig.
        Deny(v,d=>Reprice(d,Valley.Content.Goods[k].Base),"Grundpreis statt Saisonpreis");  // ↳ Der Markt war bei der Unterschrift eingeschaltet.
        var flat=Valley.Create(263);flat.F.Options.Market=false;  // ↳ Bei deaktiviertem Markt ist genau dieser Grundpreis zulässig.
        Good(flat.SignDeal(flat.DealQuote(k)));flat.F.Options.Market=true;  // ↳ Eine spätere Änderung darf den Preis nicht neu bestimmen.
        Check(Reload(flat).Deal!.Rate is {Market:false,Gap:0},"Grundpreis bei später aktiviertem Markt");  // ↳ Erhalten bleibt der Schalter des Abschlusstages.
        Deny(flat,d=>Reprice(d,v.Deal!.Rate!.Basis),"Saisonpreis ohne Markt");  // ↳ Der heutige Markt kann den damaligen Grundpreis nicht verdrängen.
        var rain=Valley.Create(263);rain.F.Forecast="rain";Good(rain.Finish());  // ↳ Den Regentag ohne regionalen Engpass erreichen.
        Good(rain.SignDeal(rain.DealQuote("lettuce")));  // ↳ Salat hatte früher einen eigenen Regenaufschlag.
        Check(Reload(rain).Deal!.Rate is {Market:true,Gap:0},"Regen ohne Knappheit");  // ↳ Ohne Engpass ist keine zusätzliche Marktprämie belegt.
        Deny(rain,d=>Reprice(d,d.Rate!.Basis*1.12m),"Regenprämie im Neuvertrag");  // ↳ Ein erfundener Engpass darf den früheren Aufschlag nicht verdecken.
        var wet=Valley.Create(263);Good(wet.SetChainRules(0,2,0));  // ↳ Bei Dauerregen kann eine tatsächliche Knappheit entstehen.
        for(int i=0;i<5;i++){wet.F.Forecast="rain";Good(wet.Finish());}  // ↳ Die Versorgungslücke über den regulären Tageswechsel erreichen.
        int gap=wet.Scarcity("lettuce");Good(wet.SignDeal(wet.DealQuote("lettuce")));  // ↳ Den Markt bei Vertragsabschluss festhalten.
        Check(gap>0&&Reload(wet).Deal!.Rate!.Gap==gap,"Echte Knappheit im Vertrag");  // ↳ Die zulässige Prämie für einen realen Engpass bleibt erhalten.
        Deny(wet,d=>d.Rate=d.Rate! with{Gap=0},"Knappheitsbeleg gelöscht");  // ↳ Der Kurs darf bei gleicher Nachfrage nicht einfach ohne seine Grundlage weiterlaufen.
        var legacy=ValleyStore.Decode(Changed(v,d=>d.Rate=null));  // ↳ Frühere Verträge haben weder Preisbeleg noch Wochenbelege.
        var priced=ValleyStore.Decode(Changed(v,d=>d.Rate=d.Rate! with{Market=null}));  // ↳ Auch das Zwischenformat mit Preisbeleg ohne Wochenbelege prüfen.
        foreach(var farm in new[]{v,legacy,priced}){  // ↳ Derselbe Termin gilt auch für beide früheren Festzusagen.
            Deny(farm,d=>{d.Done=3;d.Next+=3*Valley.DealEvery;},"Drei Wochen vor dem ersten Termin");  // ↳ Ein einziger echter Abend reicht nicht zum Bonus.
            var current=Reload(farm);  // ↳ Alle Versuche unabhängig voneinander fortsetzen.
            Until(ref current,q.First);  // ↳ Der heutige Termin bleibt bis zum Abend offen.
            var paid=Reload(current);  // ↳ Derselbe Abend mit vorrätiger Ware muss für beide Vertragsarten buchbar sein.
            Supply(paid,k,q.Units,1);Good(paid.Finish());paid=Reload(paid);  // ↳ Die fällige Menge im Haus bereitstellen und tatsächlich abholen lassen.
            Check(paid.Deal is {Done:1,Missed:0}&&Booked(paid,"Lieferungen",true)==q.Price,"Bezahlte erste Woche");  // ↳ Altverträge brauchen keinen nachträglichen Beleg.
            if(paid.Deal!.Rate?.Market!=null){  // ↳ Bei neuen Abschlüssen müssen Einzelmengen und Gutschriften unverändert bleiben.
                DenyHouse(paid,r=>r with{Goods=[r.Goods[0] with{N=q.Units-1}]},"Verkürzte Vollabholung");  // ↳ Ohne Teilklausel muss die Quittung alle zugesagten Stücke ausweisen.
                var receipt=paid.Deal.Pickups!.Single();  // ↳ Den echten Beleg der ersten Lieferung verwenden.
                Deny(paid,d=>d.Pickups=d.Pickups!.SetItem(0,receipt with{Units=q.Units-1}),"Teillieferung");  // ↳ Die letzte fehlende Einheit darf nicht zählen.
                Deny(paid,d=>d.Pickups=d.Pickups!.SetItem(0,receipt with{Paid=q.Price+.01m}),"Zahlung um einen Cent verändert");  // ↳ Der gebuchte Betrag bleibt centgenau gebunden.
                Deny(paid,d=>{d.Done=0;d.Missed=1;d.Pickups=d.Pickups!.SetItem(0,receipt with{Units=0,Paid=0});},  // ↳ Lässt Termin, Tagesbuch und Hausbeleg der bezahlten Lieferung unverändert.
                    "Bezahlte Vollabholung als Fehltermin");  // ↳ Das gespeicherte Gegenkonto schützt den späteren Bonus.
            }  // ↳ Ende der bezahlten Variante.
            current.F.Money=1.23m;  // ↳ Die erste Strafe ist durch die tatsächlich verfügbare Kasse begrenzt.
            Good(current.Finish());current=Reload(current);  // ↳ Der fehlende Vorrat führt zur ersten verpassten Lieferung.
            Check(current.Deal is {Done:0,Missed:1}&&Booked(current,"Vertragsstrafe",false)==1.23m,"Teilstrafe");  // ↳ Die Teilstrafe ist trotzdem ein Ausfall.
            Deny(current,d=>d.LimitedDays=System.Collections.Immutable.ImmutableList.Create(q.First),"Bezahlte Strafe als Buchungsgrenze");  // ↳ Ein wirklich bestraftes Versäumnis kann nicht als technischer Ausfall gelten.
            Deny(current,d=>{d.Done=1;d.Missed=0;},"Ausfall als Erfolg");  // ↳ Der nächste Termin bleibt beim Tausch unverändert.
            if(current.Deal!.Rate?.Market==null){Check(current.Deal.Pickups==null,"Keine erfundenen Altbelege");continue;}  // ↳ Für Altverträge liefern nur die Tagesbücher Grenzen.
            var slip=new DealPickup(q.First,0,0,1.23m);  // ↳ Der erste echte Beleg muss der Teilstrafe entsprechen.
            Check(current.Deal.Pickups is [var one]&&one==slip,"Abholbeleg bei knapper Kasse");  // ↳ Kein Stück und keine Auszahlung beim Ausfall.
            Deny(current,d=>d.Pickups=null,"Fehlender Beleg");  // ↳ Ohne den fälligen Beleg darf der Neuvertrag nicht fortgesetzt werden.
            Deny(current,d=>d.Pickups=d.Pickups!.Add(slip),"Doppelter Beleg");  // ↳ Dieselbe Woche bleibt einmalig.
            Deny(current,d=>d.Pickups=d.Pickups!.SetItem(0,slip with{Day=q.First+1}),"Abholtag");  // ↳ Ein verschobener Tag zählt nicht.
            Deny(current,d=>d.Pickups=d.Pickups!.SetItem(0,slip with{Fee=0}),"Teilstrafe fehlt");  // ↳ Die bezahlte Strafe steht unabhängig im Tagesbuch.
            Deny(current,d=>{d.Done=1;d.Missed=0;d.Pickups=d.Pickups!.SetItem(0,new(q.First,q.Units,q.Price,0));},"Erfundene Abholung samt Beleg");  // ↳ Der richtige Vertragspreis beweist keine Lieferung.
            current.Deal.Pickups=null;Reject(current);  // ↳ Auch im laufenden Spiel bleibt der Abholbeleg fest.
            Check(!current.Finish().Ok,"Tagesabschluss ohne Beleg");  // ↳ Der Austausch wird vor einer weiteren Abrechnung gestoppt.
        }  // ↳ Ende des Vergleichs mit dem Altvertrag.
        Console.WriteLine("OK HAUSZUORDNUNG · Vollmenge und Teilmenge, Abnehmer, Transport, Ware, Mindestgüte und doppelte Abholung geprüft, Altverträge geladen");  // ↳ Bestätigt die Vertragsprüfung nach den Gegenproben und dem Altstandvergleich.
    }  // ↳ Ende der Abholgegenproben.

    static void MarketAndPickup(){  // ↳ Trennt am selben Tag eine Kaufanfrage und den Vertrag mit demselben Betrieb.
        const string k="radish";  // ↳ Die Mühle nimmt beide Lieferungen an.
        var v=Valley.Create(263);  // ↳ Das erste Angebot entsteht erst, wenn Ware vorliegt.
        var q=v.DealQuote(k);Good(v.SignDeal(q));  // ↳ Bindet den Vertragspreis vor der zusätzlichen Anfrage.
        Until(ref v,q.First-1);Supply(v,k,1,q.Grade);  // ↳ Bietet am Vorabend genau ein Stück an.
        Good(v.Finish());v=Reload(v);  // ↳ Am ersten Vertragstag ist die Kaufanfrage offen.
        var order=v.F.World.Open!;  // ↳ Verwendet das tatsächlich ausgeloste Angebot.
        Check(order!=null&&order.Buyer==q.Buyer&&order.K==k&&order.N==1,"Kaufanfrage am Vertragstag");  // ↳ Hält Käufer, Ware und Termin gleich.
        decimal extra=order!.Reward;  // ↳ Trennt die beiden vereinbarten Preise.
        var probe=Reload(v);OutletWork(probe,probe.Order("hoe",new(0,0)));int site=probe.F.Tiles.Single().Id;  // ↳ Erprobt den Tageswunsch auf einer Kopie mit eigenem freien Saatbeet.
        Good(probe.RememberSowing(site,"pea",0));Check(ReadOutlet(probe).Market.Requested==0,"Radieschenanfrage nicht bei Erbsen");  // ↳ Die offene Nachfrage gilt nur für die passende Kultur.
        Good(probe.RememberSowing(site,k,0));var shown=ReadOutlet(probe).Market;  // ↳ Jetzt muss genau die Anfrage des laufenden Vertragstags erscheinen.
        Check(shown.Requested==1&&shown.RequestGrade==order!.Grade&&shown.Until==order.Until&&shown.Reward==extra,"Menge, Güte, Termin und Gesamtpreis der Marktanfrage");  // ↳ Preis und Termin dürfen nicht aus der separaten Hausabholung stammen.
        Good(probe.Ship(probe.RequestQuote()!));  // ↳ Der Weg zur Mühle bindet die Ware und den Wunsch noch vor der Übergabe.
        Check(ReadOutlet(Reload(probe)).Market is {Home:0,Local:0,Requested:0,Reward:0},"Anfrage auf dem Weg nicht doppelt anbieten");  // ↳ Nach Laden ist die Reservierung weder freie Ware noch ein bezahlter Haushaltseinkauf.
        Good(v.Ship(v.RequestQuote()!));  // ↳ Liefert das einzelne Stück am Markt.
        for(int i=0;i<1200&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.1);  // ↳ Wartet auf den tatsächlichen Verkauf.
        Check(v.F.World.Deliveries==1&&v.DealStock(k,q.Grade)==0,"Nur die Marktanfrage bezahlt");  // ↳ Für den Vertrag ist noch kein Stück vorhanden.
        var missed=Reload(v);  // ↳ Ohne neue Ware bleibt ausschließlich die Marktzahlung.
        Good(missed.Finish());missed=Reload(missed);  // ↳ Der Marktbeleg darf keinen Vertragserfolg erzwingen.
        Check(missed.Deal is {Done:0,Missed:1}&&Booked(missed,"Lieferungen",true)==extra,"Marktbeleg ersetzt keine Abholung");  // ↳ Keine falsche Zuordnung beim Laden.
        Supply(v,k,q.Units,q.Grade);Good(v.Finish());v=Reload(v);  // ↳ Die zweite Fassung liefert die ganze Vertragsmenge am Haus.
        var both=v.Ledger.Receipts.Where(r=>r.Day==q.First&&r.Purpose=="Anfrage").ToArray();  // ↳ Die Belege tragen denselben Buchungszweck.
        Check(both.Length==2&&both.Any(r=>r.Place==v.Market.Id&&r.Value==extra)&&both.Any(r=>r.Place==v.Home.Id&&r.Value==q.Price)&&  // ↳ Die Orte unterscheiden Kaufanfrage und Abholung.
            v.Deal is {Done:1,Missed:0}&&Booked(v,"Lieferungen",true)==extra+q.Price,"Beide Zahlungen genau einmal");  // ↳ Der Vertrag zählt nur den Hausbeleg.
        v.Ledger.Receipts.Clear();  // ↳ Bildet einen Spielstand ohne erhaltene Einzelbelege nach.
        Check(Reload(v).Deal is {Done:1,Missed:0},"Abholung ohne gespeicherten Hausbeleg");  // ↳ Fehlende Historie darf einen gültigen Hof nicht sperren.
        Console.WriteLine("OK HAUSBELEG · bezahlte Abholung geschützt · Kaufanfrage am selben Tag getrennt · Laden ohne Einzelbelege");  // ↳ Kennzeichnet die Gegenprobe nach der Prüfung des Nullbelegs.
    }  // ↳ Ende des Abgleichs beider Zahlungen.
    static void MinimumPickup(){  // ↳ Prüft die frei gewählte Teilgrenze gegen Entnahme, Tagesbuch und gespeicherten Vertrag.
        const string k="tomato";var v=Valley.Create(263);v.F.Money=200;  // ↳ Die Kasse reicht für zwei volle Ausfallstrafen.
        var cycle=new DealCycle(3,1){PartialFrom=4};var q=v.DealQuote(k,cycle,true);  // ↳ Sechs Stück vereinbaren, vier dürfen als Teilmenge mit.
        Check(q is {Ok:true,Units:6}&&v.DealQuoteParts(k,cycle).Sum(r=>r.Amount)==q.Price,"Teilgrenze ohne Preisänderung");  // ↳ Die Preisrechnung für die volle Zusage bleibt unverändert.
        foreach(int n in new[]{-1,0,1,6,7})Check(!v.DealQuote(k,cycle with{PartialFrom=n},true).Ok,"Ungültige Teilgrenze "+n);  // ↳ Ein Stück gilt bereits ohne eigene Mindestwahl.
        Check(!v.DealQuote(k,cycle).Ok&&!v.DealQuote(k,cycle,true,quantity:4).Ok&&!v.SignDeal(q with{Schedule=cycle with{PartialFrom=3}}).Ok,"Teilgrenze außerhalb der Zusage");  // ↳ Weder die Vollregel noch ein alter Preisbeleg dürfen die Wahl übernehmen.
        Good(v.SignDeal(q));Until(ref v,q.First);Supply(v,k,3,1);  // ↳ Erst am tatsächlichen Abholabend drei frische Tomaten bereitstellen.
        var rows=v.RemainingDealWeeks();  // ↳ Die drei Stück reichen nicht für die Mindestabholung.
        Check(rows[0].Evening.ExpectedPickup==0&&rows[1].Evening.Stock==3,"Drei Tomaten bleiben frei");  // ↳ Ohne Entnahme darf am Folgetag nicht das Lager fehlen.
        decimal cash=v.F.Money;Good(v.Finish());v=Reload(v);  // ↳ Erster Fehlabend ohne Entnahme, mit vereinbarter Ausfallstrafe.
        Check(v.DealStock(k,1)==3&&v.F.Money==cash-q.Penalty&&v.Deal!.Pickups![0] is {Units:0,Paid:0,Before.Offered:3},"Keine Abholung unter vier Stück");  // ↳ Der Beleg erhält auch die damals verfügbare Menge.
        var bad=Reload(v);bad.Deal!.Cycle=cycle with{PartialFrom=3};bad.Deal.Rate=bad.Deal.Rate! with{Cycle=bad.Deal.Cycle};Reject(bad);  // ↳ Selbst eine beidseitig gesenkte Schwelle widerspricht dem bisherigen Beleg.
        Supply(v,k,1,2);Check(v.RemainingDealWeeks()[0].Evening.ExpectedPickup==4,"Abholung genau an der Grenze");  // ↳ Eine weitere Tomate in besserer Güte genügt.
        Good(v.Finish());v=Reload(v);decimal paid=4*q.Price/q.Units;  // ↳ Zweite tatsächliche Abholung nach dem Laden.
        Check(v.DealStock(k,1)==0&&v.F.Money==cash-2*q.Penalty+paid&&v.Deal!.Pickups![1].Units==4&&Booked(v,"Lieferungen",true)==paid,"Vier statt sechs bezahlt und einmal bestraft");  // ↳ Der erste Rest wird genau einmal abgerechnet.
        Supply(v,k,6,1);Good(v.Finish());Check(v.Deal==null&&Booked(v,"Vertragsbonus",true)==0&&Booked(v,"Lieferungen",true)==q.Price,"Letzte Abholung ohne Nachholung und Bonus");  // ↳ Die abschließende Vollmenge heilt frühere Lücken nicht.
        Console.WriteLine("OK TEILGRENZE · drei bleiben, vier bezahlt, sechs vollständig, zwei Strafen, kein Bonus, Preis und Belege nach Laden");  // ↳ Der Marker folgt erst nach der letzten Zahlung.
    }  // ↳ Ende des Vergleichs der Mindestmenge.
    static void PartialPickups(){  // ↳ Jeden möglichen Fehlbestand mit derselben echten Unterschrift durchspielen.
        const string k="tomato";var farm=Valley.Create(263);  // ↳ Sechs Stück je Termin, gültig auch bei geändertem Tagespreis.
        var q=farm.DealQuote(k,new(2,1),true);decimal unit=q.Price/q.Units;  // ↳ Die Vertragswahl ändert den Stückpreis nicht.
        Check(q.AllowPartial&&q.Price==farm.DealQuote(k,q.Schedule).Price&&q.Weeks.All(w=>w.Evening.AllowPartial),"Freiwillige Wahl vor Abschluss");  // ↳ Auch bei noch leerem Haus muss die gewählte Regel im Angebot stehen.
        Check(!farm.SignDeal(q with{AllowPartial=false}).Ok&&farm.Deal==null,"Geänderte Abholregel bei alter Vorschau");  // ↳ Das Angebot kann nur unverändert angenommen werden.
        Good(farm.SignDeal(q));farm=Reload(farm);Until(ref farm,q.First);  // ↳ Die Wahl bleibt auch beim Tageswechsel erhalten.
        var shared=Valley.DealSchedule(4,6,1,[new(1,5,1,4),new(5,5,1,2,true)],q.Schedule,allowPartial:true);  // ↳ Vier heute, zwei morgen, kein doppelter Griff in das Lager.
        Check(shared is [{Balance:-2,Evening:{Missing:2,ExpectedPickup:4}},{Balance:-6,Evening:{Stock:0,Growing:2,Missing:4,ExpectedPickup:2}}],  // ↳ Bei gleicher Gesamtabweichung gibt es nun zwei unvollständige Abholungen.
            "Der erste Abend verbraucht alle vier Tomaten");  // ↳ Die zweite Teillieferung kann allein aus der Ernte kommen.
        for(int n=0;n<=q.Units;n++){  // ↳ Vom leeren Haus über jedes Teilstück bis zur vollständigen Menge.
            var v=Reload(farm);v.F.Money=n==1?0:n==2?1.23m:400m;  // ↳ Leere, knappe und ausreichende Kasse vor der Zahlung.
            Supply(v,k,1,0);Supply(v,k,n/2,1);Supply(v,k,n-n/2,2);  // ↳ Niedrige Güte bleibt unberührt, die beiden besseren Güten dürfen sich ergänzen.
            decimal cash=v.F.Money,paid=unit*n,fee=n==q.Units?0:Math.Min(q.Penalty,cash);  // ↳ Der neue Erlös vergrößert den Strafbetrag nicht.
            var before=ValleyStore.Encode(v);var row=v.RemainingDealWeeks()[0].Evening;  // ↳ Die unverbindliche Anzeige besitzt keine Buchungswirkung.
            Check(row.ExpectedPickup==n&&row.Missing==q.Units-n&&before.SequenceEqual(ValleyStore.Encode(v)),"Mengen vor Übergabe "+n);  // ↳ Genau die fehlenden Stücke markieren.
            Good(v.Finish());v=Reload(v);  // ↳ Den echten Beleg vor dem nächsten Abholabend wieder einlesen.
            Check(v.Deal is {AllowPartial:true,Next:var day,Pickups:[var slip]}&&day==q.Last&&slip.Units==n&&slip.Paid==paid&&slip.Fee==fee&&  // ↳ Jede fällige Menge ergibt einen eigenen Beleg.
                v.Deal.Done==(n==q.Units?1:0)&&v.Deal.Missed==1-v.Deal.Done&&v.Deal.Blocked==0&&v.DealStock(k,1)==0&&v.AvailableStock(k,0)==1,  // ↳ Teilmengen sind weder Vollerfolge noch technische Sperren.
                "Abholbeleg und freie Güte "+n);  // ↳ Die schwächere Qualität darf den Vertrag nicht erfüllen.
            Check(v.F.Money==cash+paid-fee&&Booked(v,"Lieferungen",true)==paid&&Booked(v,"Vertragsstrafe",false)==fee&&  // ↳ Zahlung und Strafe erscheinen getrennt im Tagesbuch.
                v.F.Reports[^1].Log.Sales.GetValueOrDefault(k)==n&&v.F.Stats["sold"]==n&&v.F.Stats["revenue"]==paid,"Genau eine Teilbuchung "+n);  // ↳ Keine automatische Strafe aus dem Gesamtplan.
            if(n>0)Check(v.Ledger.Receipts.Single(r=>r.Purpose=="Anfrage") is {} receipt&&receipt.Value==paid&&receipt.Goods.Sum(g=>g.N)==n,  // ↳ Die tatsächlich übergebenen Chargen tragen den Verkauf.
                "Warenbeleg einschließlich gemischter Güte "+n);  // ↳ Kein fiktiver Beleg über die Sollmenge.
            Supply(v,k,q.Units,1);Good(v.Finish());  // ↳ Am zweiten Abend reicht genau die normale Menge.
            Check(v.Deal==null&&Booked(v,"Lieferungen",true)==q.Price&&Booked(v,"Vertragsstrafe",false)==0&&  // ↳ Der Folgetermin fordert keine alten Fehlmengen nach.
                Booked(v,"Vertragsbonus",true)==(n==q.Units?q.Bonus:0),"Bonus nur bei zwei vollständig erfüllten Abenden "+n);  // ↳ Der Vertrag endet ohne zusätzliche Nachlieferung.
        }  // ↳ Ende der vollständigen Stückreihe.
        var limit=Reload(farm);Supply(limit,k,3,1);limit.F.Money=999_999_999m;  // ↳ Drei verkäufliche Stücke würden die Buchungsgrenze überschreiten.
        Good(limit.Finish());limit=Reload(limit);  // ↳ Eine technische Sperre ist nach Laden weiter eindeutig.
        Check(limit.Deal is {Blocked:1,Shortfalls:0,Pickups:[{Paid:0,Fee:0,Units:0}]}&&limit.DealStock(k,1)==3&&limit.F.Money==999_999_999m,  // ↳ Den Verkauf nicht durch die spätere Strafe passend rechnen.
            "Gesperrte Teilmenge bleibt ohne Strafe vollständig im Haus");  // ↳ Eine neutrale Sperre kostet weder Ware noch Geld.
        limit.F.Money=200;Good(limit.Finish());  // ↳ Die verbliebenen Stücke dürfen am nächsten Abend genau einmal bezahlt werden.
        Check(limit.Deal==null&&Booked(limit,"Lieferungen",true)==3*unit&&Booked(limit,"Vertragsstrafe",false)==q.Penalty&&  // ↳ Der letzte Termin wird unabhängig von der Sperre behandelt.
            Booked(limit,"Vertragsbonus",true)==0&&limit.DealStock(k,1)==0,"Letzte Teilmenge nach Sperre");  // ↳ Kein doppelter Abholversuch für den gesperrten Abend.
        Console.WriteLine("OK TEILABHOLUNG · null bis sechs Tomaten · zwei Güten, frühere Kasse, einmal Strafe, kein Nachholen · Buchungsgrenze und Laden");  // ↳ Kennzeichnet die vollständige Reihe aller Fehlmengen.
    }  // ↳ Ende der Teilabholungen.

    static void LimitedPickup(DealCycle cycle){  // ↳ Prüft Kassen-, Verkaufs- und Einnahmengrenzen an der ersten und letzten Abholung.
        const decimal cap=1_000_000_000m;  // ↳ Die öffentliche Buchungsgrenze als unabhängigen Vergleichswert verwenden.
        var farm=Valley.Create(263);  // ↳ Der Vertrag wird regulär geschlossen und zunächst vollständig beliefert.
        var q=farm.DealQuote("radish",cycle);Good(farm.SignDeal(q));  // ↳ Acht Radieschen zum Festpreis je Abholung.
        while(farm.Deal is {} contract){  // ↳ Die drei wirksamen Abholungen bis zum Bonus nicht vorwegnehmen.
            Until(ref farm,contract.Next);  // ↳ Das bisherige Geschäft bis zum nächsten Fälligkeitstag weiterspielen.
            Supply(farm,q.K,q.Units,1);  // ↳ Die Ware ist tatsächlich vollständig, frei und lange genug haltbar.
            bool last=contract.Next==q.Last;  // ↳ Der Bonus ist nur bei der letzten Abholung fällig.
            if(contract.Done==0||last){  // ↳ Der Einzeltermin ist zugleich der letzte Termin.
                foreach(var test in new[]{"Kasse","Umsatz","Stück","Einnahmen","Bonus","Grenze"}){  // ↳ Dieselbe Abholung jeweils an einer anderen Grenze anbieten.
                    var v=Reload(farm);  // ↳ Der Vergleichshof bleibt von den einzelnen Grenzwerten unberührt.
                    switch(test){  // ↳ Ausschließlich den jeweiligen Zähler ändern.
                        case "Kasse":v.F.Money=cap-1;break;  // ↳ Schon die Lieferung passt nicht mehr in die Kasse.
                        case "Umsatz":v.F.Stats["revenue"]=cap-q.Price+.01m;break;  // ↳ Ein Cent Umsatz zu viel.
                        case "Stück":v.F.Stats["sold"]=cap-q.Units+1;break;  // ↳ Ein Stück über der Verkaufsgrenze.
                        case "Einnahmen":v.F.Record["gain"]=cap-q.Price+.01m;break;  // ↳ Erst der Tagesabschluss würde den Gesamtwert überziehen.
                        case "Bonus":v.F.Money=cap-q.Price-q.Bonus+.01m;break;  // ↳ Nur der letzte Cent des Bonus hätte keinen Platz.
                        case "Grenze":v.F.Money=cap-q.Price-q.Bonus;break;  // ↳ Genau auf der Grenze bleibt der gesamte Betrag zulässig.
                    }  // ↳ Ende der Ausgangswerte.
                    v.F.Minutes=1439.95;v=Reload(v);  // ↳ Die Ausgangslage selbst muss sich gültig speichern und laden lassen.
                    var stock=v.S.Lots.Select(l=>(l.Id,l.K,l.Q,l.N)).ToArray();  // ↳ Auch die Identität und Güte der Ware bewahren.
                    decimal cash=v.F.Money,sold=v.F.Stats["sold"],sales=v.F.Stats["revenue"];  // ↳ Die tatsächlichen Veränderungen mit den Ausgangskonten vergleichen.
                    v.Advance(.1/Valley.ClockRate);v=Reload(v);  // ↳ Die Mitternacht muss in einem Schritt erreichbar und anschließend speicherbar sein.
                    bool paid=test=="Grenze"||test=="Bonus"&&!last;  // ↳ Ein später möglicher Bonus ist kein Hindernis für die erste Zahlung.
                    decimal price=paid?q.Price:0,bonus=paid&&last?q.Bonus:0;  // ↳ Niemals nur einen Teil des fälligen Gesamtbetrags zahlen.
                    Check(v.F.Day==contract.Next+1&&v.F.Money==cash+price+bonus&&Booked(v,"Lieferungen",true)==price&&  // ↳ Genau ein Tag und die genehmigte Zahlung.
                        Booked(v,"Vertragsbonus",true)==bonus&&Booked(v,"Vertragsstrafe",false)==0,"Grenzbetrag "+test);  // ↳ Vollständige Ware darf keine Strafe auslösen.
                    Check(v.F.Stats["sold"]==sold+(paid?q.Units:0)&&v.F.Stats["revenue"]==sales+price&&  // ↳ Nur tatsächliche Verkäufe verändern die Statistik.
                        (paid?v.DealStock(q.K,1)==0:stock.SequenceEqual(v.S.Lots.Select(l=>(l.Id,l.K,l.Q,l.N)))),"Grenzbestand "+test);  // ↳ Bei Ablehnung bleibt jede Charge unangetastet.
                    Check(v.F.Reports[^1].Log.Events.Any(e=>e.Contains("Buchungsgrenze"))==!paid,"Abholgrund "+test);  // ↳ Eine volle Kasse darf nicht als Fehlmenge erscheinen.
                    if(last)Check(v.Deal==null,"Letzter Termin "+test);  // ↳ Kein erneuter Versuch nach dem letzten Vertragsabend.
                    else if(!paid){  // ↳ Nach dem ersten Termin geht die Vertragsreihe zum vereinbarten Preis weiter.
                        Check(v.Deal is {Done:0,Missed:1,Blocked:1,Shortfalls:0} d&&d.Price==q.Price&&d.Next==q.First+cycle.Every&&  // ↳ Der versäumte Termin wird getrennt von einer Fehlmenge geführt.
                            d.Pickups is [{Units:0,Paid:0,Fee:0}]&&d.LimitedDays is [var day]&&day==q.First,"Gesperrter Termin "+test);  // ↳ Der Abholbeleg bestätigt die wirkungslose Buchung.
                        if(test=="Kasse"&&cycle==DealCycle.Standard){  // ↳ Der nächste Termin kann unabhängig davon wirklich an einer Fehlmenge scheitern.
                            var next=Reload(v);next.F.Money=500;  // ↳ Die Zahlungsgrenze ist jetzt aufgehoben.
                            Until(ref next,next.Deal!.Next);  // ↳ Die nicht abgeholten Radieschen verderben gemäß ihrer normalen Haltbarkeit.
                            Check(next.DealStock(q.K,1)==0,"Fehlmenge in der Folgewoche");  // ↳ Am zweiten Abend ist der Grund ein anderer.
                            Good(next.Finish());next=Reload(next);  // ↳ Diesmal muss die vereinbarte Strafe gelten.
                            Check(next.Deal is {Missed:2,Blocked:1,Shortfalls:1}&&Booked(next,"Vertragsstrafe",false)==q.Penalty,"Strafe nur bei Fehlmenge");  // ↳ Den ersten Termin nicht erneut abrechnen.
                        }  // ↳ Ende der gemischten Folge.
                        if(test=="Kasse"&&cycle==new DealCycle(2,1)){  // ↳ Bei täglicher Abholung ist die unverbrauchte Ware noch haltbar.
                            var next=Reload(v);next.F.Money=500;  // ↳ Nach Wiederherstellung des Spielraums darf der zweite Termin stattfinden.
                            Check(next.DealStock(q.K,1)==q.Units&&next.F.Day==q.Last,"Gesperrte Ware am Folgetag vorhanden");  // ↳ Die erste Sperre hat keine Ware entfernt.
                            Good(next.Finish());next=Reload(next);  // ↳ Lässt die Ware am vereinbarten zweiten Tag abholen.
                            Check(next.Deal==null&&next.F.Money==500+q.Price&&next.DealStock(q.K,1)==0&&  // ↳ Der Preis fällt genau einmal an.
                                Booked(next,"Vertragsbonus",true)==0&&Booked(next,"Vertragsstrafe",false)==0,"Tägliche Abholung nach Sperre ohne Bonus oder Strafe");  // ↳ Der fehlende erste Abschluss bleibt für den Bonus maßgeblich.
                        }  // ↳ Ende der täglichen Folge nach einer Sperre.
                        v.Deal!.LimitedDays=null;Reject(v);  // ↳ Auch der Grund darf während einer laufenden Partie nicht ausgetauscht werden.
                    }  // ↳ Ende der laufenden Verträge.
                }  // ↳ Ende der Grenzwerte.
            }  // ↳ Ende der beiden Vergleichsabende.
            Good(farm.Finish());  // ↳ Unabhängig von den Grenzfällen die Ware am ursprünglichen Hof wirklich ausliefern.
        }  // ↳ Ende des Vierwochenvertrags.
        if(cycle==DealCycle.Standard)Console.WriteLine("OK ABHOLGRENZE · 30 Fälle mit acht Radieschen für Einzelabholung, zwei tägliche und vier wöchentliche Termine · kein Warenabgang und keine Strafe bei Buchungsgrenze · Bonus und Preis gemeinsam bis zum letzten Cent · Mitternacht und Laden");  // ↳ Den Grenztest getrennt vom allgemeinen Vertragsablauf belegen.
    }  // ↳ Ende der Zahlungsgrenzen.

    static void ShiftedCash(){  // ↳ Trennt die Warnfrist vom Zeitpunkt der tatsächlichen Belastung.
        var v=Valley.Create(263);  // ↳ Beginnt am ersten Tag mit 32 Euro.
        Good(v.SetMoneyRules(new(CreditRisk.Normal,true,true)));  // ↳ Die erste Rate wird am achten Abend fällig.
        Good(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,24m,2)));  // ↳ Nach Auszahlung bleiben 56 Euro bis zum vereinbarten Termin.
        var q=v.DealQuote("radish",new DealCycle(2,1){Start=6});  // ↳ Zwei Lieferungen hintereinander beginnen erst am siebten Tag.
        Good(v.SignDeal(q));Good(v.AddRule("deal",2));  // ↳ Warnt ab dem fünften Morgen, wenn geeignete Ware fehlt.
        string rule=v.FarmRules.Single().Id;  // ↳ Andere Hinweise dürfen den Zähler nicht beeinflussen.
        for(int day=1;day<=7;day++){  // ↳ Schließt den früheren Standardtermin an Tag vier ein.
            Until(ref v,day);v.CheckRules();v=Reload(v);v.CheckRules();  // ↳ Eine zweite Prüfung nach dem Laden darf keine Meldung verdoppeln.
            Check(v.RuleLog.Count(e=>e.Rule==rule&&e.Day==day)==(day<5?0:1),"Warnfrist am Tag "+day);  // ↳ Nur die beiden Vortage und der Abholtag zählen.
            Check(v.F.Money==56m&&v.Deal is {Next:7,Missed:0}&&v.Forecast().MissedPickup==(day<7?0:30.30m),  // ↳ Die Warnung am Morgen bleibt von der Zahlung am Abend getrennt.
                "Verschobene Abholung belastet die Kasse am falschen Tag "+day);  // ↳ Nennt den ersten abweichenden Kalendertag.
        }
        Good(v.Finish());v=Reload(v);  // ↳ Schließt den ersten Fehltermin ab und liest die verbleibende Zusage.
        Check(v.F.Money==25.70m&&Booked(v,"Vertragsstrafe",false)==30.30m&&v.Deal is {Next:8,Missed:1}&&  // ↳ Die bezahlte Strafe erscheint genau einmal.
            v.Forecast() is {MissedPickup:25.70m,Fixed:12.24m,Low:-12.24m},"Restkasse vor der Rate");  // ↳ Am zweiten Abend reicht der Rest nur für einen Teil der Strafe.
        Good(v.Finish());v=Reload(v);  // ↳ Lässt die Zahlung durch die normalen Fachregeln laufen.
        Check(v.Deal==null&&v.F.Money==0&&Booked(v,"Vertragsstrafe",false)==25.70m&&v.Bank.Loan?.Principal==24m,  // ↳ Eine offene Rate darf die Tilgung nicht erhöhen.
            "Zweite Fehlmenge nach späterem Vertragsbeginn");  // ↳ Auch mit späterem Beginn endet der Vertrag nach dem letzten Abend.
        Console.WriteLine("OK VERTRAGSFRIST · Warnung ab Tag 5, erste Strafe am Abend 7, Restkasse vor Rate an Tag 8 nach Laden");  // ↳ Belegt das Zusammenspiel aus Betriebsregel, Vertrag und Kasse.
    }

    static void MissedBeforeRepayment(){  // ↳ Prüft die reale Reihenfolge von Vertragsausfall und Kreditrate am selben Abend.
        var v=Valley.Create(263);  // ↳ Nimmt die ursprüngliche Hofkasse ohne Geldzuschuss.
        Good(v.SetMoneyRules(new(CreditRisk.Normal,true,true)));  // ↳ Aktiviert die gewöhnliche Verzinsung mit Sanierung.
        Good(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,24m,2)));  // ↳ Die erste Rate wird am achten Tag fällig.
        var offer=v.DealQuote("radish",new(2,4));Good(v.SignDeal(offer));  // ↳ Der zweite Abholtermin fällt auf den Ratentag.
        Until(ref v,7);  // ↳ Lässt die erste Abholung mangels Ware verstreichen.
        Check(v.Forecast().MissedPickup==0,"Kein vorzeitiger Abzug für morgen");  // ↳ Ein Plansaldo stellt keine heutige Vertragsstrafe dar.
        Until(ref v,8);  // ↳ Lädt den Hof am tatsächlichen Abholtag neu.
        var original=ValleyStore.Encode(v);var forecast=v.Forecast();  // ↳ Hält den Zustand vor der reinen Anzeigeprobe fest.
        Check(v.F.Money==25.70m&&offer.Penalty==30.30m&&forecast is {MissedPickup:25.70m,MissedAfterSale:25.70m,Fixed:12.24m,Low:-12.24m,High:-12.24m},"Strafe bis zur Kasse vor der Rate");  // ↳ Trennt den bedingten Strafabzug von der festen Rate.
        Check(forecast.Short?.Day==8&&v.Overview().Single(l=>l.Key=="cash") is {Level:3} warning&&warning.Cause.Contains("Lieferausfall")&&v.ExplainForecast(forecast).First().Contains("25,70 €"),"Ursache der Deckungslücke");  // ↳ Dieselbe Warnung erreicht Übersicht und Prognose.
        Check(original.SequenceEqual(ValleyStore.Encode(v)),"Vorschau bucht nichts");  // ↳ Die tatsächliche Strafe bleibt dem Tagesabschluss vorbehalten.
        var safe=ValleyStore.Decode(original);Supply(safe,offer.K,offer.Units,0);  // ↳ Unterhalb der vereinbarten Güte bleibt die Lücke bestehen.
        Check(safe.Forecast().MissedPickup==25.70m,"Unzureichende Güte schützt die Rate nicht");  // ↳ Nur geeignete Ware kann den Ausfall verhindern.
        Supply(safe,offer.K,offer.Units,2);  // ↳ Ergänzt genügend freie Ware höherer Güte.
        Check(safe.Forecast().MissedPickup==0&&safe.Forecast().MissedAfterSale==offer.Penalty&&safe.Forecast().Short==null,"Freier Ersatzbestand hebt die Warnung auf");  // ↳ Der ältere Fehltermin erzeugt keine neue Strafe.
        Good(safe.Finish());Check(Booked(safe,"Vertragsstrafe",false)==0&&safe.Bank.Loan?.Principal==12,"Lieferung und Rate gedeckt");  // ↳ Kontrolliert die echte Zahlung im gedeckten Fall.
        Good(v.Finish());Check(v.F.Money==0&&v.Bank.Loan is {Principal:24,Due:8}&&Booked(v,"Vertragsstrafe",false)==25.70m,"Ohne Ersatzware bleibt die Rate offen");  // ↳ Die Kasse kann ohne Überziehung nur die Strafe tragen.
        var part=Valley.Create(263);Good(part.SignDeal(part.DealQuote("radish",new(1,7),true)));  // ↳ Vergleicht eine vereinbarte Teilabholung.
        Until(ref part,4);Supply(part,"radish",3,1);  // ↳ Drei Radieschen ergeben mehr als die Strafe des unvollständigen Termins.
        var estimate=part.Forecast();decimal price=part.Deal!.Rate!.Unit*3;  // ↳ Die Untergrenze verspricht keinen noch offenen Erlös.
        Check(estimate.MissedPickup==30.30m&&estimate.MissedAfterSale==30.30m&&estimate.Low==part.F.Money-30.30m&&estimate.High==estimate.Low+estimate.Stock,"Strafe auch bei Teilübergabe und Abverkauf");  // ↳ Nur der Marktwert geht in die Verkaufsvariante ein.
        Good(part.Finish());Check(Booked(part,"Vertragsstrafe",false)==estimate.MissedPickup&&Booked(part,"Lieferungen",true)==price&&part.F.Money==estimate.Low+price,"Teilabholung bezahlt erst nach tatsächlicher Übergabe");  // ↳ Rechnet die beiden Buchungen unabhängig gegen.
        Console.WriteLine("OK VERTRAGSKASSE · 25,70 € Ausfallrisiko vor 12,24 € Rate · Tag 8 nach Laden · Entwarnung durch Ersatzware");  // ↳ Kennzeichnet die Gegenprobe beider Tagesabschlüsse.
    }  // ↳ Ende von MissedBeforeRepayment

    static void RecallParallel(){  // ↳ Zwei laufende Aufträge derselben Ware mit verschiedenen Partnern.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Dieselben Voraussetzungen wie im Abholvergleich.
        var inn=v.DealQuote("pumpkin",new(2,2){Start=1},quantity:2,buyer:"inn");Good(v.SignDeal(inn));  // ↳ Die erste Lieferung ist schon am Folgetag fällig.
        var mill=v.DealQuote("pumpkin",new(2,2){Start=2},quantity:2,buyer:"mill");Good(v.SignDeal(mill));  // ↳ Die Mühle wechselt sich mit dem Gasthaus ab.
        Good(v.Finish());  // ↳ Noch keine Abholung am Tag der Unterschrift.
        foreach(var order in new[]{inn,mill}){  // ↳ Je ein bezahlter Termin beider Käufer.
            Supply(v,order.K,2,1);Good(v.Finish());v=Reload(v);  // ↳ Die verkleinerte Vollmenge zählt als erfüllt.
            var entry=v.RecallContracts(order.Buyer,"erfüllt").Single();  // ↳ Die Suche darf keinen Teilmengenhinweis liefern.
            Check(entry.Required==2&&entry.Units==2&&entry.Day==order.First&&entry.Paid==order.Price,"Voller kleiner Vertrag beim richtigen Abnehmer");  // ↳ Ursprüngliche Menge und Frist am echten Beleg prüfen.
        }  // ↳ Beide Verträge laufen noch.
        var bad=Reload(v);bad.S.Intelligence!.Contracts![0]=bad.S.Intelligence.Contracts[0] with{Quantity=1};Reject(bad);  // ↳ Eine kleinere Sollmenge als die Übergabe ist ungültig.
        v.S.Intelligence!.Contracts=null;v=Reload(v);  // ↳ Ein Hof enthält nur die ursprünglichen Einzelbelege der beiden laufenden Verträge.
        Check(v.RecallContracts(inn.Buyer).Single().Day==inn.First&&v.RecallContracts(mill.Buyer).Single().Day==mill.First,"Übernahme beider laufenden Verträge");  // ↳ Keine Übernahme nur des nächsten Auftrags.
        Good(v.ForgetContracts(inn.Buyer));v=Reload(v);  // ↳ Einzelnen Käufer trotz noch offener Termine vergessen.
        Check(v.RecallContracts(inn.Buyer).Count==0&&v.RecallContracts(mill.Buyer).Single().Paid==mill.Price,"Andere Abholung bleibt erhalten");  // ↳ Der noch laufende Vertrag ersetzt keinen gelöschten Nachweis.
        Console.WriteLine("OK PARALLELRÜCKBLICK · zwei verkleinerte Vollmengen, verschiedene Käufer und Preise, zwei Altbelege, getrenntes Vergessen");  // ↳ Die Suchergebnisse und Mengen neben der Zahlungsprobe abnehmen.
    }  // ↳ Diese Gegenprobe ergänzt den bestehenden Zehnjahresvergleich.
    static void RecallDecade(){  // ↳ Zehn vollständige Jahre mit laufenden Verträgen und einem frühen Hofverkauf.
        var(v,ask)=IntelligenceTests.Context();v.Game.SetLength(7);v.F.Money=500;  // ↳ Kurze Jahreszeiten mit echtem Tagesabschluss.
        var ticket=v.Brain.Prepare(ask)!;OutletWork(v,v.Brain.Commit(ticket,ticket.Selected));  // ↳ Ein Apfel wechselt nach Zahlung den Besitzer.
        var sale=v.Experience(ask.Actor)!.Recent.Single();  // ↳ Das ursprüngliche Gebot als unabhängiger Vergleich.
        for(int i=0;i<15;i++)Good(v.Brain.Decline(v.Brain.Prepare(ask)!));  // ↳ Die frühe Übergabe aus den jüngsten zwölf Gesprächen drängen.
        var q=v.DealQuote("radish",new(2,1),true);Good(v.SignDeal(q));  // ↳ Die Mühle erhält zuerst eine Teilmenge.
        Until(ref v,q.First);Supply(v,q.K,3,1);Good(v.Finish());v=Reload(v);  // ↳ Den laufenden Vertrag mit echtem Abholbeleg laden.
        var first=v.RecallContracts(q.Buyer,"Wann gab es zu wenig Radieschen?").Single();  // ↳ Eine Frage nach Fehlmengen schließt Teilmengen ein.
        Check(first.Paid==Booked(v,"Lieferungen",true)&&first.Fee==Booked(v,"Vertragsstrafe",false)&&v.Deal!.Pickups!.Count==1,"Früher Vertragsbeleg");  // ↳ Vor der Verdichtung mit Tagesbuch und aktivem Vertrag vergleichen.
        Good(v.Finish());  // ↳ Eine zweite fällige Abholung fällt aus.
        for(int year=1;year<=10;year++){  // ↳ Jedes Jahr einen weiteren Vertrag mit einem anderen Betrieb durchspielen.
            var next=v.DealQuote("tomato",new(2,1));Good(v.SignDeal(next));  // ↳ Verbindliche Folge von zwei Abholungen.
            while(v.F.Day<next.First)Good(v.Finish());  // ↳ Bis zum ersten Termin ohne Kalendersprung spielen.
            Supply(v,next.K,next.Units,1);Good(v.Finish());v=Reload(v);  // ↳ Wirklich bezahlt und noch eine Abholung offen.
            var current=v.RecallContracts(next.Buyer,"Wann wurden Tomaten bezahlt?").First();  // ↳ Nur abgewickelte Termine werden gefunden.
            Check(v.Deal!.Pickups!.Count==1&&current.Signed==next.First-Valley.DealLead&&current.Times==year&&current.Paid==Booked(v,"Lieferungen",true),"Aktiver Jahresvertrag "+year);  // ↳ Keine Bonuszahlung oder offene Zusage mitzählen.
            Supply(v,next.K,next.Units,1);Good(v.Finish());  // ↳ Erst die vollständige Serie verdient den Abschlussbonus.
            while(v.F.Year==year)Good(v.Finish());v=Reload(v);  // ↳ Den echten Jahreswechsel und die Speicherung durchlaufen.
            Check(v.RecallContracts(next.Buyer,"Bonus").Single().Times==year&&v.RecallContracts(next.Buyer,"Radieschen").Count==0,"Getrennte Betriebe "+year);  // ↳ Der alte Hofbeleg darf nicht zum zweiten Käufer wandern.
        }  // ↳ Ein Jahrzehnt ohne zusätzlichen Gesprächsverkauf.
        var before=ValleyStore.Encode(v);  // ↳ Die Suche darf weder Zahlungen noch die Welt ändern.
        Check(v.F.Year==11&&v.Experience(ask.Actor)!.Recent.All(e=>e.Outcome==ConversationEnd.Declined)&&v.RecallTalks(ask.Actor,"Wann habe ich Äpfel verkauft?").Single()==sale&&  // ↳ Ein verdrängter Verkauf bleibt privat auffindbar.
            v.RecallTalks(ask.Actor,"Welche Äpfel wurden bezahlt?").Single()==sale&&v.RecallTalks(ask.Actor,"Was wurde nicht bezahlt?").Count==12&&  // ↳ Eine abgesagte Lieferung bleibt ohne Einnahme.
            v.RecallTalks(ask.Actor==2?3:2,"Äpfel").Count==0&&v.RecallContracts(q.Buyer,"Radieschen teilweise bezahlt").Single()==first&&  // ↳ Kein Übergang zwischen Personen und Vertragsbetrieben.
            v.RecallContracts(q.Buyer,"Wofür habe ich eine Strafe bezahlt?").Count==2&&v.RecallContracts(q.Buyer,"Was wurde nicht abgeholt?").Single().Units==0&&  // ↳ Ausfall und Teilzahlung unterscheiden.
            before.SequenceEqual(ValleyStore.Encode(v)),"Rückblick über zehn Jahre ohne Buchung");  // ↳ Keine Frage im Speicherstand.
        var inn=Valley.DealBuyer("tomato")!;  // ↳ Zweiter Abnehmer mit vollständig bedienten Verträgen.
        Check(v.RecallContracts(inn,"Vollständig gelieferte Tomaten").Count==2&&v.RecallContracts(inn,"Ohne Bonus").Single().Bonus==0&&  // ↳ Die letzte Vollmenge bleibt auch mit Bonus ein erfüllter Termin.
            v.RecallContracts(inn,"Gasthaus mit Prämie ohne Strafe").Single().Times==10&&v.RecallContracts(inn,"Tomatensoße").Count==0,"Bonus, Vollmenge und ähnlich bezeichnete Ware");  // ↳ Keine Verwechslung zwischen frischer und verarbeiteter Tomate.
        Check(v.RecallContracts(q.Buyer,"Wann hat die Mühle nicht vollständig geliefert?").Count==2&&v.RecallContracts(q.Buyer,"Bezahlt mit Strafe").Single()==first&&  // ↳ Mangel mit und ohne Einnahme.
            v.RecallContracts(q.Buyer,"Welche Radieschen waren ohne Zahlung?").Single().Units==0&&v.RecallContracts(q.Buyer,$"Tag {first.Day} ohne Bonus").Single()==first,"Teilzahlung, Ausfall und konkreter Tag");  // ↳ Ausschlüsse auf den vorliegenden Termin beziehen.
        foreach(string question in new[]{"ohne Strafe","nicht abgeholt und bezahlt","Gasthaus Radieschen","Bonus ohne Bonus","Strafe oder Bonus","ohne","gekündigt"})  // ↳ Keine Verwechslungen oder ungesicherten Deutungen.
            Check(v.RecallContracts(q.Buyer,question).Count==0,"Kein unzutreffender Vertragsbeleg");  // ↳ Bei unklarer Frage keine scheinbar passende Antwort.
        Check(v.RecallTalks(ask.Actor,"Äpfel nicht abgelehnt").Single()==sale&&v.RecallTalks(ask.Actor,"Äpfel ohne Erlös").Count==12&&  // ↳ Die frühe Zahlung als einzigen positiven Treffer behalten.
            v.RecallTalks(ask.Actor,"nicht mehr als vorher").Count==0&&v.RecallTalks(ask.Actor,"ohne Bonus").Count==0&&v.RecallTalks(ask.Actor,"gestern").Count==0&&  // ↳ Ohne Ausgangsgebot keine behauptete Preisentwicklung.
            v.RecallTalks(ask.Actor,"Äpfel mit Zahlung am Tag 1").Single()==sale&&v.RecallTalks(ask.Actor,"abgebrochen").Count==0,"Gesprächsausgang und Zeitpunkt statt bloßer Wortähnlichkeit");  // ↳ Eine Absage ist kein abgebrochener Lieferweg.
        Check(v.S.Intelligence!.Contracts!.Count==4&&v.Experience(ask.Actor)!.Earlier!.Count==1&&before.SequenceEqual(ValleyStore.Encode(v)),"Konstante Belegzahl und unveränderte Hofdaten");  // ↳ Zehn Jahre mit wiederholt gleichem Ausgang erzeugen keine zusätzlichen Belege.
        var bad=Reload(v);bad.Experience(ask.Actor)!.Earlier!.Add(sale);Reject(bad);  // ↳ Doppelte alte Belege ablehnen.
        Good(v.ConfigureMind("memory",new(Assistance.Off)));v=Reload(v);  // ↳ Auch die Langzeitsuche erfordert eine Freigabe.
        Check(v.RecallTalks(ask.Actor,"bezahlt").Count==0&&v.RecallContracts(q.Buyer).Count==0,"Lesesperre nach zehn Jahren");  // ↳ Keine Suche durch die Sperre.
        Good(v.ConfigureMind("memory",new()));Good(v.ForgetTalks(ask.Actor));v=Reload(v);  // ↳ Nur einen Haushalt einschließlich Archiv vergessen.
        Check(v.RecallTalks(ask.Actor,"bezahlt").Count==0&&v.RecallContracts(q.Buyer,"Teilabholung").Single()==first,"Vergessen nur im gewählten Haushalt");  // ↳ Das andere Gedächtnis bleibt erhalten.
        Good(v.ForgetContracts(q.Buyer));v=Reload(v);  // ↳ Nach dem Haushalt nur den Betrieb mit Fehlmengen löschen.
        Check(v.RecallTalks(ask.Actor,"nicht abgelehnt").Count==0&&v.RecallContracts(q.Buyer,"ohne Bonus").Count==0&&  // ↳ Kein Archivtreffer aus absichtlich entfernten Daten.
            v.RecallContracts(inn,"vollständig und ohne Strafe").Count==2,"Getrenntes Vergessen nach einem Jahrzehnt");  // ↳ Der zweite Betrieb behält beide vollständigen Zustände.
        Console.WriteLine("OK BELEGFRAGEN · zehn Jahre, Teilzahlung und Ausfall, Vollmenge mit und ohne Bonus, verneinte Fragen, Tag, Verwechslung und getrenntes Vergessen");  // ↳ Keine eingegebenen Fragen protokollieren.
        Console.WriteLine("OK ZEHNJAHRESRÜCKBLICK · zwölf jüngste Gespräche, älterer Apfelverkauf, zwei Käufer, zehn geladene laufende Folgeaufträge, Ausfall und Bonus getrennt");  // ↳ Ausschließlich sachliche Prüfaussage.
    }  // ↳ Gemeinsame Abnahme von Haushalten und Betrieben.
    static void ContractRecall(){  // ↳ Liefert echte Belege aus dem Tagesabschluss statt vorbereiteter Erinnerungen.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Genügend Geld für eine tatsächliche Vertragsstrafe.
        var q=v.DealQuote("radish",new(3,1),true);Good(v.SignDeal(q));  // ↳ Zwei Teilmengen und ein Ausfall im selben Vertrag.
        Until(ref v,q.First);Supply(v,q.K,3,1);Good(v.Finish());v=Reload(v);  // ↳ Die erste Zahlung erfolgt für drei Stück.
        var note=v.RecallContracts(q.Buyer,"Radieschen Fehlmenge").Single();  // ↳ Fehlmenge findet auch teilweise erfüllte Lieferungen.
        Check(note.Paid==Booked(v,"Lieferungen",true)&&note.Fee==Booked(v,"Vertragsstrafe",false)&&note.Units==3&&note.Times==1,"Erinnerung an die Teilzahlung");  // ↳ Nur den verbuchten Betrag ausweisen.
        var old=Reload(v);old.S.Intelligence!.Contracts=null;old=Reload(old);  // ↳ Einen früheren Hof mit laufendem Vertrag und Einzelbeleg nachstellen.
        var untouched=ValleyStore.Encode(old);  // ↳ Ein bloßer Rückblick schreibt nichts.
        Check(old.RecallContracts(q.Buyer).Single()==note&&untouched.SequenceEqual(ValleyStore.Encode(old)),"Beleg aus altem Hof");  // ↳ Keine fiktive Vertragsgeschichte aus Kalendersummen bilden.
        var disabled=Reload(old);disabled.S.Intelligence!.Policies["memory"]=new(Assistance.Off);disabled=Reload(disabled);  // ↳ Ein früherer Hof hatte die Erinnerung bereits ausgeschaltet.
        Good(disabled.ConfigureMind("memory",new()));Check(disabled.RecallContracts(q.Buyer).Count==0,"Kein Nachlesen bei früherer Sperre");  // ↳ Beim Einschalten keine alten Einzelbelege in das Gedächtnis kopieren.
        Good(old.ForgetContracts(q.Buyer));old=Reload(old);  // ↳ Ein vorhandener Originalbeleg darf das Vergessen nicht aufheben.
        Check(old.Deal!.Pickups!.Count==1&&old.RecallContracts(q.Buyer).Count==0,"Vertrag bleibt nach Vergessen erhalten");  // ↳ Nur das Gedächtnis wurde bereinigt.
        Good(old.ConfigureMind("memory",new(Assistance.Off)));Good(old.Finish());old=Reload(old);  // ↳ Auch bei deaktivierter Erinnerung läuft der Vertrag weiter.
        Good(old.ConfigureMind("memory",new()));Check(old.RecallContracts(q.Buyer).Count==0&&old.Deal!.Pickups!.Count==2,"Keine nachträgliche Aufzeichnung");  // ↳ Kein Wiederaufleben der alten Belege.
        Supply(v,q.K,2,1);Good(v.Finish());Good(v.Finish());v=Reload(v);  // ↳ Eine weitere Teilzahlung und anschließend ein fehlender Bestand.
        Check(v.Deal==null&&v.RecallContracts(q.Buyer,"teilweise").Single() is {Times:2,Units:2}&&v.RecallContracts(q.Buyer,"Strafe").Count==2,"Verdichtung nach Ausgang");  // ↳ Der letzte Teilbetrag ersetzt die frühere Anzeige.
        Check(v.RecallContracts(q.Buyer,"geliefert").Count==0,"Ausfall ist keine vollständige Lieferung");  // ↳ Eine ausgefallene Lieferung darf keine Treffer für vollständige Erfüllung liefern.
        var next=v.DealQuote("tomato",new(1,7));Good(v.SignDeal(next));Until(ref v,next.First);  // ↳ Ein anderer Betrieb bestellt eine andere Ware.
        Supply(v,next.K,next.Units,1);Good(v.Finish());v=Reload(v);  // ↳ Hier ist der einmalige Abschlussbonus möglich.
        var full=v.RecallContracts(next.Buyer,"erfüllt").Single();  // ↳ Die Suche erkennt auch erfüllte Abholungen mit Bonus.
        Check(full.Bonus==next.Bonus&&full.Paid==next.Price&&next.Buyer!=q.Buyer&&v.RecallContracts(q.Buyer,"Tomate").Count==0,"Keine fremde Ware");  // ↳ Kein Vermischen der Käufer oder Zahlungen.
        var tampered=Reload(v);var notes=tampered.S.Intelligence!.Contracts!;notes.Add(notes[0]);Reject(tampered);  // ↳ Ein verdoppelter Beleg ist kein weiterer Verkauf.
        tampered=Reload(v);tampered.S.Intelligence!.Contracts![0]=full with{Buyer=q.Buyer};Reject(tampered);  // ↳ Kein fremder Vertragspartner für diese Ware.
        Good(v.ForgetContracts(q.Buyer));v=Reload(v);  // ↳ Den ersten Betrieb einzeln löschen.
        Check(v.RecallContracts(next.Buyer).Single()==full&&v.RecallContracts(q.Buyer).Count==0&&!v.ForgetContracts(q.Buyer).Ok,"Betriebe getrennt löschen");  // ↳ Alle anderen Belege bleiben erhalten.
        Console.WriteLine("OK VERTRAGSGEDÄCHTNIS · Zwei Betriebe, Teilmenge, Ausfall, Bonus, Altbeleg, Suchbegriffe, Lesesperre, Vergessen und Laden");  // ↳ Ausschließlich anonymisierte Prüfergebnisse ausgeben.
    }  // ↳ Abschluss der Gegenprobe für Abholungen.
    public static void Run(){  // ↳ Definiert die Aktion Run
        ContractRecall();  // ↳ Nur abgeschlossene Termine als Betriebserinnerung auswerten.
        RecallParallel();  // ↳ Kleinere Mengen und abwechselnde Verträge derselben Ware getrennt erinnern.
        RecallDecade();  // ↳ Die getrennte Suche nach zehn vollständigen Jahren prüfen.
        ShiftedCash();  // ↳ Prüft die Zahlungsfolge bei selbst gewähltem Vorlauf.
        MissedBeforeRepayment();  // ↳ Prüft gleichzeitig fällige Lieferung und Rate.
        MinimumGrade();  // ↳ Prüft die Gütewahl vor dem Standardablauf.
        Quantities();  // ↳ Prüft die vereinbarte Stückzahl vor den unterschiedlichen Vorlaufzeiten.
        PickupBudgetChecks();  // ↳ Der Finanzvergleich prüft dieselben Übergaben wie die Warenplanung.
        RiskShares();  // ↳ Sämtliche Stufen mit tatsächlicher Zahlung prüfen.
        FullCalendar();  // ↳ Die vollständige belegbare Laufzeit ohne überlappende Abende prüfen.
        MarketNights();  // ↳ Variable Erlöse getrennt vom unveränderten Festpreis prüfen.
        EndAfterNext();  // ↳ Die Kündigung beendet nur die gewählte Zusage nach dem nächsten Abend.
        ColdTransitChecks();  // ↳ Die gebundene Heimladung bleibt bis zum Abladen eine separate Aussicht.
        ColdWaitChecks();  // ↳ Kühldauer und Abholtermin im selben Verlauf vergleichen.
        ColdPickupChecks();  // ↳ Verfolgt eine echte Heimfahrt vor der Bindung und nach der Zusage.
        ParallelPickups();  // ↳ Prüft konkurrierende Ware einschließlich der tatsächlichen Geldbewegung.
        WideDates();  // ↳ Längste und kürzeste Folgen vor den historischen Standardproben prüfen.
        FirstDates();  // ↳ Vergleicht die zusätzlichen Ersttermine mit den bisherigen Folgen.
        Cycles();  // ↳ Prüft die echte Auswahl und Auszahlung vor dem Belegvergleich.
        LimitedPickup(new(1,7));LimitedPickup(new(2,1));  // ↳ Prüft die letzte Bonuszahlung auch bei einer oder zwei Abholungen.
        LimitedPickup(DealCycle.Standard);  // ↳ Vollständige Abholungen an den Buchungsgrenzen prüfen.
        MinimumPickup();  // ↳ Prüft die Mindestwahl vor der bisherigen Teilregel.
        PartialPickups();  // ↳ Freiwillige Teilabholung und alte Vollregel getrennt prüfen.
        PickupProof();  // ↳ Die Belege getrennt von der fachlichen Vierwochenprobe prüfen.
        MarketAndPickup();  // ↳ Unterscheidet Anfrage und Abholung auch bei identischer Ware und identischem Käufer.
        SaleCoverage();  // ↳ Vergleicht den Handelsvorrat mit dem nächsten Vertragsabend.
        Expiry();  // ↳ Prüft die Haltbarkeit vor der nächsten Abholung.
        FrostNight();  // ↳ Prüft die heutige Frostgefahr gegen einen Hof ohne Frostwirkung.
        Evenings();  // ↳ Die Abrechnung eines Abends folgt seinem eigenen Soll.
        PartialHarvestTime();  // ↳ Gegenprobe bei nicht vollständig deckbarer Menge.
        HarvestTime();  // ↳ Prüft Hinweg, Arbeit und Rücktransport am Abholtag.
        EveningPrice();  // ↳ Prüft Zusagen vor der abendlichen Vertragsabholung.
        MidnightPickup();  // ↳ Vergleicht den freien Bestand mit der tatsächlich ausgelieferten Güte am Tageswechsel.
        Remaining();  // ↳ Verfolgt offene Wochen vom Abschluss bis zum letzten Abholabend.
        Deadlines();  // ↳ Prüft die unverbindliche Vorschau vor den echten Zahlungen und Abholungen.
        SeedOutlets();  // ↳ Vergleicht die Erstaussaat mit den tatsächlich unterschriebenen Abholterminen.
        const string k="tomato";  // ↳ Initialisiert k mit "tomato"
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Initialisiert v mit Valley.Create(263)
        Check(!v.DealQuote("nichts").Ok&&v.DealQuote("nichts").Block=="Unbekannte Ware.","unbekannte Ware");  // ↳ Prüft „unbekannte Ware“
        var q=v.DealQuote(k);  // ↳ Initialisiert q mit v.DealQuote(k)
        var buyer=Valley.Content.Buyers[q.Buyer];  // ↳ Initialisiert buyer mit Valley.Content.Buyers[q.Buyer]
        Check(q.Ok&&q.Units==buyer.Limit*2&&q.Grade==1&&q.First==v.F.Day+Valley.DealLead&&q.Need==4*q.Units&&  // ↳ Prüft „Angebot ohne Ware“
            q.Price==Euro.Round(v.Game.Price(k,q.Grade)*(100+buyer.Premium)/100)*q.Units&&q.Penalty==Euro.Round(q.Price/4)&&  // ↳ Prüft den vereinbarten Stückpreis und die daraus folgende Strafe unabhängig vom Angebot.
            q.Bonus==Euro.Round(q.Price*.4m)&&q.Stock==0&&q.Growing==0&&q.Outlook=="Unrealistisch","Angebot ohne Ware");  // ↳ Verknüpft die Teilausdrücke mit ==
        Supply(v,k,q.Units,1);  // ↳ Ruft Supply auf
        Check(v.DealQuote(k) is {Stock:var s1,Outlook:"Unrealistisch"}&&s1==q.Units,"eine Woche im Lager reicht nicht");  // ↳ Prüft „eine Woche im Lager reicht nicht“
        Supply(v,k,q.Units,2);  // ↳ Ruft Supply auf
        Check(v.DealQuote(k) is {Stock:var s2,Outlook:"Knapp"}&&s2==2*q.Units,"die Hälfte im Lager ist knapp");  // ↳ Prüft „die Hälfte im Lager ist knapp“
        v=Valley.Create(263);v.F.Money=200;  // ↳ Setzt v auf Valley.Create(263)
        q=v.DealQuote(k);  // ↳ Setzt q auf v.DealQuote(k)
        Good(v.SignDeal(q));  // ↳ Ruft Good mit v.SignDeal(q) auf
        Check(v.Deal is {Done:0,Missed:0} d0&&d0.Next==q.First&&d0.Price==q.Price&&!v.DealQuote(k).Ok&&!v.SignDeal(q).Ok&&  // ↳ Prüft „Vertrag geschlossen“
            v.F.World.Memory[^1].Contains("Liefervertrag"),"Vertrag geschlossen");  // ↳ Sucht "Liefervertrag" in v.F.World.Memory[^1]
        int orders=v.F.World.Deliveries;  // ↳ Initialisiert orders mit v.F.World.Deliveries

        // Erste Woche: zwei Stück normaler Güte und der Rest in bester Güte. Abgeholt wird die niedrigste passende Güte zuerst.
        Until(ref v,q.First);  // ↳ Ruft Until auf
        Supply(v,k,2,1);Supply(v,k,q.Units,2);Supply(v,k,3,0);  // ↳ Ruft Supply auf
        Good(v.Finish());v=Reload(v);  // ↳ Ruft Good mit v.Finish() auf
        Check(Booked(v,"Lieferungen",true)==q.Price&&v.AvailableStock(k,1)==0&&v.AvailableStock(k,2)==2&&v.AvailableStock(k,0)==3&&  // ↳ Prüft „erste Lieferung abgeholt“
            v.Deal is {Done:1,Missed:0} d1&&d1.Next==q.First+7&&v.F.World.Deliveries==orders,  // ↳ Ergänzt die Argumente von Check
            "erste Lieferung abgeholt");  // ↳ Übergibt "erste Lieferung abgeholt"

        // Zweite Woche: nur Ware unter der Mindestgüte. Die Strafe wird gebucht.
        Until(ref v,q.First+7);  // ↳ Ruft Until auf
        foreach(var lot in v.S.Lots.Where(l=>l.K==k).ToArray()){v.F.Bag[k][lot.Q]-=lot.N;v.S.Lots.Remove(lot);}  // ↳ Verarbeitet jedes lot aus v.S.Lots.Where(l=>l.K==k).ToArray()
        Supply(v,k,q.Units,0);  // ↳ Ruft Supply auf
        Good(v.Finish());v=Reload(v);  // ↳ Ruft Good mit v.Finish() auf
        Check(Booked(v,"Vertragsstrafe",false)==q.Penalty&&Booked(v,"Lieferungen",true)==0&&v.AvailableStock(k,0)==q.Units&&  // ↳ Prüft „fehlende Lieferung kostet die Strafe“
            v.Deal is {Done:1,Missed:1},"fehlende Lieferung kostet die Strafe");  // ↳ Ergänzt die Argumente von Check

        // Speichern, Laden und gefälschte Stände.
        var saved=Reload(v);  // ↳ Initialisiert saved mit Reload(v)
        Check(saved.Deal is {Done:1,Missed:1} ds&&ds.Next==q.First+14&&ds.K==k&&ds.Price==q.Price,"Speichern und Laden");  // ↳ Prüft „Speichern und Laden“
        var forged=Reload(v);forged.S.Deal!.Units++;Reject(forged);  // ↳ Initialisiert forged mit Reload(v)
        forged=Reload(v);forged.S.Deal!.Next++;Reject(forged);  // ↳ Setzt forged auf Reload(v)
        forged=Reload(v);forged.S.Deal!.Done=3;Reject(forged);  // ↳ Setzt forged auf Reload(v)
        forged=Reload(v);forged.S.Deal!.Penalty=0;Reject(forged);  // ↳ Setzt forged auf Reload(v)
        forged=Reload(v);forged.S.Deal!.Buyer="niemand";Reject(forged);  // ↳ Setzt forged auf Reload(v)

        // Dritte und vierte Woche werden geliefert. Mit einer fehlenden Lieferung gibt es keinen Bonus.
        for(int week=2;week<4;week++){  // ↳ Wiederholt den Schritt, solange week<4
            Until(ref v,q.First+7*week);  // ↳ Ruft Until auf
            Supply(v,k,q.Units,1);  // ↳ Ruft Supply auf
            Good(v.Finish());v=Reload(v);  // ↳ Ruft Good mit v.Finish() auf
            Check(Booked(v,"Lieferungen",true)==q.Price,"Lieferung "+(week+1));  // ↳ Prüft Booked(v,"Lieferungen",true)==q…
        }  // ↳ Ende von Zählschleife
        Check(v.Deal==null&&Booked(v,"Vertragsbonus",true)==0&&v.F.World.Memory[^1].Contains("beendet, 1 von 4 Lieferungen fehlte."),"Vertrag ohne Bonus beendet · "+v.F.World.Memory[^1]);  // ↳ Prüft das Vertragsende ohne Bonus, das Verb steht bei einer fehlenden Lieferung in der Einzahl (BP-105.06).

        // Ein neuer Vertrag, ganz erfüllt, bringt mit der letzten Lieferung den Bonus.
        var again=v.DealQuote(k);  // ↳ Initialisiert again mit v.DealQuote(k)
        Good(v.SignDeal(again));  // ↳ Ruft Good mit v.SignDeal(again) auf
        for(int week=0;week<4;week++){  // ↳ Wiederholt den Schritt, solange week<4
            Until(ref v,again.First+7*week);  // ↳ Ruft Until auf
            Supply(v,k,again.Units,1);  // ↳ Ruft Supply auf
            if(week==3)v.Advance((1440-v.F.Minutes+.1)/Valley.ClockRate);  // ↳ Den letzten Termin über die laufende Uhr statt über den Tagesabschluss abrechnen.
            else Good(v.Finish());  // ↳ Die ersten drei Abende bleiben manuelle Abschlüsse.
            v=Reload(v);  // ↳ Die gespeicherten Abholungen bis zum Bonus weiterverwenden.
            if(week<3)Check(v.Deal!.Pickups is {} slips&&slips.Count==week+1&&slips[week]==new DealPickup(v.F.Day-1,again.Units,again.Price,0),"Bezahlte Woche "+(week+1));  // ↳ Nur die abgerechneten Wochen bleiben bis zur vierten Abholung erhalten.
        }  // ↳ Ende von Zählschleife
        Check(v.Deal==null&&Booked(v,"Vertragsbonus",true)==again.Bonus&&Booked(v,"Lieferungen",true)==again.Price&&  // ↳ Prüft „Bonus nach vier Lieferungen“
            v.F.World.Memory[^1].Contains("erfüllt"),"Bonus nach vier Lieferungen");  // ↳ Sucht "erfüllt" in v.F.World.Memory[^1]
        Console.WriteLine("OK ABHOLBELEGE · Markt bei Abschluss, Regentag und belegter Engpass · kein Vorgriff und kein vertauschter Ausfall bei beiden Altformaten und bei Neuabschluss · 1,23 € Teilstrafe · drei Wochenbelege · vierte Abholung mit und ohne Bonus");  // ↳ Erst nach den beiden vollständigen Vertragsverläufen bestätigen.
        Console.WriteLine($"OK LIEFERVERTRAG · {again.Units} × Tomate je Woche für {Euro.Show(q.Price)} · Machbarkeit aus Lager und Beeten · Wasserbedarf am Stichtag trotz Morgenregen · zwei Reststücke vor Woche zwei verdorben · Ernte und Rückweg vor Mitternacht · Frostnacht, Ersatzware und Wasser ohne Doppelzählung · Fristen 0, −10, −20, 0 · erste Lücke Woche 2 · überholte Deckung ohne Buchung abgewiesen · Güte, Verderb und konkurrierende Reservierungen · Mitternacht mit Imbiss, Ersatz und Abbruch · "+  // ↳ Bestätigt die Fristenprobe und den Schutz des Eigenverbrauchs am Abholabend.
            $"Abholung in niedrigster passender Güte · Strafe {Euro.Show(q.Penalty)} bei fehlender Lieferung · Bonus nach vier Lieferungen · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            "Speichern, Laden und fünf gefälschte Stände · Restplan nach Lieferung und Ausfall nur für Woche 3 und 4");  // ↳ Bestätigt die offenen Fristen auch nach dem Laden.
    }  // ↳ Ende von Run
}  // ↳ Ende von DealTests
