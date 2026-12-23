using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Betriebsrechnung. Every figure of the statements is traced back to a real booking
// or to a real movement of goods. Injected money must show up as an unbooked change.
public static class EnterpriseTests  // ↳ Definiert die Klasse EnterpriseTests
{  // ↳ Beginn von EnterpriseTests
    static void Check(bool ok,string detail){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Betriebsrechnung · "+detail);  // ↳ Bricht mit new InvalidOperationException… ab, falls !ok
    }  // ↳ Ende von Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Do liefert Check(r.Ok,r.Message)
    static void Wait(Valley v){  // ↳ Definiert die Aktion Wait
        for(int i=0;i<9000&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<9000&&(v.Busy||v.Player.Next!=null||v…
        Check(!v.Busy&&v.Player.Next==null&&v.Helper.Next==null,"Arbeit hängt · "+v.Message);  // ↳ Prüft !v.Busy&&v.Player.Next==null&&v…
    }  // ↳ Ende von Wait
    static void Work(Valley v,Result r){Do(r);Wait(v);}  // ↳ Definiert die Aktion Work
    static string Print(Valley v)=>System.Text.Json.JsonSerializer.Serialize(new object[]{  // ↳ Print liefert System.Text.Json.JsonSerializer.Serialize…
        v.ProductResults(),v.ProductResults(7),v.Earnings(1),v.Earnings(Valley.BookWindow+1),v.Balance(),  // ↳ Ruft v.ProductResults auf
        v.AssetRegister(),v.SaleNotes(),v.GrowingCosts(),v.SupplyCosts(),  // ↳ Ruft v.AssetRegister auf
        v.Forecast(),v.ForecastHistory,v.ForecastChecks(),v.WeekChecks()},Data.Json);  // ↳ Ruft v.Forecast auf
    static Valley Reload(Valley v){  // ↳ Definiert Reload mit Rückgabetyp Valley
        byte[] raw=ValleyStore.Encode(v);  // ↳ Initialisiert raw mit ValleyStore.Encode(v)
        Check(raw.SequenceEqual(ValleyStore.Encode(v)),"Lesen der Rechnung verändert den Spielstand");  // ↳ Prüft „Lesen der Rechnung verändert den Spielstand“
        var w=ValleyStore.Decode(raw);  // ↳ Initialisiert w mit ValleyStore.Decode(raw)
        Check(raw.SequenceEqual(ValleyStore.Encode(w)),"Speicherprobe");  // ↳ Prüft „Speicherprobe“
        Check(Print(v)==Print(w),"Rechnung nach dem Laden");  // ↳ Prüft „Rechnung nach dem Laden“
        return w;  // ↳ Liefert w
    }  // ↳ Ende von Reload
    static void Reject(Valley v,Action<Valley> damage,string what){  // ↳ Definiert die Aktion Reject
        var w=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert w mit ValleyStore.Decode(ValleyStore.Encode(v))
        damage(w);  // ↳ Ruft damage mit w auf
        try{ValleyStore.Encode(w);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new InvalidOperationException("Betriebsrechnung · beschädigtes Buch angenommen · "+what);  // ↳ Bricht mit new InvalidOperationException… ab
    }  // ↳ Ende von Reject

    // Identities that hold between two tasks of every farm. `paidIn` is money a test placed
    // in the till without a booking. An honest farm never has such a difference.
    public static void Audit(Valley v,decimal paidIn=0){  // ↳ Definiert die Aktion Audit
        Check(Valley.ValidCostBook(v.S),"Form des Betriebsbuchs");  // ↳ Prüft „Form des Betriebsbuchs“
        var b=v.Balance();  // ↳ Initialisiert b mit v.Balance()
        Check(b.Unexplained==paidIn,$"Tag {v.F.Day} · nicht gebuchte Änderung {b.Unexplained} statt {paidIn}");  // ↳ Prüft b.Unexplained==paidIn
        Check(b.Equity==b.Opening+b.Earned+b.Unexplained&&b.Total==b.Cash+b.Supplies+b.Growing+b.Goods+b.Assets,"Bilanzgleichung");  // ↳ Prüft „Bilanzgleichung“
        Check(b.Supplies>=0&&b.Growing>=0&&b.Goods>=0&&b.Fixed.All(x=>x.Amount>=0),"negativer Bestandswert");  // ↳ Prüft „negativer Bestandswert“
        if(!v.Busy){  // ↳ Führt den Zweig aus, wenn !v.Busy
            var origins=v.S.Lots.Select(l=>l.Origin).ToHashSet();  // ↳ Initialisiert origins mit v.S.Lots.Select(l=>l.Origin).ToHashSet()
            Check(v.Books.Lots.Keys.All(origins.Contains),"Herstellkosten ohne Ware im Lager");  // ↳ Prüft „Herstellkosten ohne Ware im Lager“
        }  // ↳ Ende von Bedingung !v.Busy
        foreach(int days in new[]{1,7,Valley.BookWindow+1}){  // ↳ Verarbeitet jedes days aus new[]{1,7,Valley.BookWindow+1}
            var e=v.Earnings(days);  // ↳ Initialisiert e mit v.Earnings(days)
            Check(e.CashChange==e.Result+e.Depreciation+e.Disposal-e.Invested-e.StockChange+e.Funding,$"Kassenbrücke über {days} Tage");  // ↳ Prüft e.CashChange==e.Result+e…
            Check(e.IdleLabour>=0&&e.Losses>=0&&e.Wage>=0&&e.Depreciation>=0&&e.Disposal>=0,"negative Zeile im Ergebnis");  // ↳ Prüft „negative Zeile im Ergebnis“
        }  // ↳ Ende von Schleife über new[]{1,7,Valley.BookWindow…
        if(v.BooksSince!=1)return;  // ↳ Beendet den Aufruf, falls v.BooksSince!=1
        var all=v.ProductResults();  // ↳ Initialisiert all mit v.ProductResults()
        Check(all.Sum(r=>r.Revenue)==v.F.Stats["revenue"]&&all.Sum(r=>r.Sold)==v.F.Stats["sold"],"Erlöse und Stückzahlen gegen die Hofstatistik");  // ↳ Prüft „Erlöse und Stückzahlen gegen die Hofstatistik“
        Check(all.Sum(r=>r.Lost)<=v.S.Spoiled,"Verderb gegen die Lagerstatistik");  // ↳ Prüft „Verderb gegen die Lagerstatistik“
    }  // ↳ Ende von Audit

    static void Sow(Valley v,Cell p,string crop="radish"){  // ↳ Definiert die Aktion Sow
        if(v.At(p)==null)Work(v,v.Order("hoe",p));  // ↳ Ruft Work auf, falls v.At(p)==null
        Work(v,v.Order("sow",p,crop));  // ↳ Ruft Work auf
        if(!v.Game.Wet(v.F.Find(v.At(p)!.Id)!))Work(v,v.Order("water",p));  // ↳ Ruft Work auf, falls !v.Game.Wet(v.F.Find(v.At(p)!.Id)!)
    }  // ↳ Ende von Sow
    static void Ripen(ref Valley v,Cell p,decimal paidIn){  // ↳ Definiert die Aktion Ripen
        for(int night=0;night<9&&!v.F.Find(v.At(p)!.Id)!.Ready;night++){  // ↳ Wiederholt den Schritt, solange night<9&&!v.F.Find(v.At(p)!.Id)!.Ready
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            Audit(v,paidIn);  // ↳ Ruft Audit auf
            var bed=v.F.Find(v.At(p)!.Id)!;  // ↳ Initialisiert bed mit v.F.Find(v.At(p)!.Id)!
            if(!bed.Ready&&!v.Game.Wet(bed))Work(v,v.Order("water",p));  // ↳ Ruft Work auf, falls !bed.Ready&&!v.Game.Wet(bed)
        }  // ↳ Ende von Zählschleife
        Check(v.F.Find(v.At(p)!.Id)!.Ready,"Beet wird nicht reif");  // ↳ Prüft „Beet wird nicht reif“
    }  // ↳ Ende von Ripen
    static Lot Reap(Valley v,Cell p){  // ↳ Definiert Reap mit Rückgabetyp Lot
        int next=v.F.Next;  // ↳ Initialisiert next mit v.F.Next
        Work(v,v.Order("harvest",p));  // ↳ Ruft Work auf
        return v.S.Lots.Single(l=>l.Id>=next);  // ↳ Liefert den eindeutigen Treffer aus v.S.Lots
    }  // ↳ Ende von Reap
    static decimal Sell(Valley v,Lot lot,int stall=0,bool staff=false){  // ↳ Definiert Sell mit Rückgabetyp decimal
        var t=v.Offer(stall==0?v.Market.Id:stall,lot.K,lot.Q,lot.N,staff);  // ↳ Initialisiert t mit v.Offer(stall==0?v.Market.Id:stall,lot.K…
        Check(t!=null&&t.Units==lot.N,"kein Angebot für "+lot.K);  // ↳ Prüft t!=null&&t.Units==lot.N
        Work(v,v.Ship(t!));  // ↳ Ruft Work auf
        return t!.Price;  // ↳ Liefert t!.Price
    }  // ↳ Ende von Sell

    // The first sale of a new farm, exactly as a new player reaches it.
    static void FirstRadish(){  // ↳ Definiert die Aktion FirstRadish
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var goods=Valley.Content.Goods;  // ↳ Initialisiert goods mit Valley.Content.Goods
        decimal seeds=4*goods["radish"].Seed+2*goods["carrot"].Seed;  // ↳ Initialisiert seeds mit 4*goods["radish"].Seed+2*goods["carrot"]…
        var open=v.Balance();  // ↳ Initialisiert open mit v.Balance()
        Check(open is {Cash:32,Growing:0,Goods:0,Debt:0,Unexplained:0,Earned:0,Since:1}&&open.Supplies==seeds&&  // ↳ Prüft „Eröffnungsbilanz“
            open.Opening==32+seeds&&open.Fixed.Length==0&&v.ProductResults().Count==0,"Eröffnungsbilanz");  // ↳ Verknüpft die Teilausdrücke mit ==
        Audit(v);  // ↳ Ruft Audit mit v auf
        Cell p=new(0,0);  // ↳ Initialisiert p mit eine neue Instanz mit (0,0)
        int held=v.F.Seeds["radish"];  // ↳ Initialisiert held mit v.F.Seeds["radish"]
        Sow(v,p);  // ↳ Ruft Sow auf
        decimal seed=goods["radish"].Seed*(held-v.F.Seeds["radish"]);  // ↳ Initialisiert seed mit goods["radish"].Seed*(held-v.F.Seeds…
        var sown=v.Balance();  // ↳ Initialisiert sown mit v.Balance()
        Check(seed>0&&sown.Supplies==seeds-seed&&sown.Growing==seed&&sown.Earned==0&&  // ↳ Prüft „Saatgut liegt auf dem Beet“
            v.GrowingCosts().Single()==new AmountLine(goods["radish"].Name,seed),"Saatgut liegt auf dem Beet");  // ↳ Verknüpft die Teilausdrücke mit ==
        Ripen(ref v,p,0);  // ↳ Ruft Ripen auf
        var lot=Reap(v,p);  // ↳ Initialisiert lot mit Reap(v,p)
        var reaped=v.Balance();  // ↳ Initialisiert reaped mit v.Balance()
        Check(v.CostOf(lot)==seed&&reaped.Growing==0&&reaped.Goods==seed&&v.GrowingCosts().Count==0&&  // ↳ Prüft „Ernte trägt die Saatkosten“
            v.ProductResultOf("radish") is {Sold:0,Stored:>0} stored&&stored.StoredCost==seed,"Ernte trägt die Saatkosten");  // ↳ Ruft v.ProductResultOf mit "radish" auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Audit(v);  // ↳ Ruft Audit mit v auf
        lot=v.S.Lots.Single();  // ↳ Setzt lot auf den eindeutigen Treffer aus v.S.Lots
        decimal price=Sell(v,lot);  // ↳ Initialisiert price mit Sell(v,lot)
        var r=v.ProductResultOf("radish",1)!;  // ↳ Initialisiert r mit v.ProductResultOf("radish",1)!
        Check(r.Sold==lot.N&&r.Revenue==price&&r.Cost==seed&&r.Costs.Single()==new AmountLine(Valley.SeedPart,seed)&&  // ↳ Prüft „Deckungsbeitrag des ersten Radieschens“
            r.Wage==0&&r.Margin==price-seed&&r.Margin>0&&r.Stored==0&&r.StoredCost==0,"Deckungsbeitrag des ersten Radieschens");  // ↳ Verknüpft die Teilausdrücke mit ==
        var note=v.SaleNotes("radish").Single();  // ↳ Initialisiert note mit den eindeutigen Treffer aus v.SaleNotes("radish")
        Check(note.Via=="Markt"&&note.Units==lot.N&&note.Value==price&&note.Cost==seed&&note.Day==v.F.Day,"Verkaufsbeleg");  // ↳ Prüft „Verkaufsbeleg“
        string why=string.Join(" ",v.ExplainProduct("radish",1));  // ↳ Initialisiert why mit string.Join(" ",v.ExplainProduct("radish"…
        Check(why.Contains("Saatgut")&&why.Contains("bringt Gewinn")&&why.Contains(Euro.Show(price)),"Erklärung des Gewinns");  // ↳ Prüft „Erklärung des Gewinns“
        var day=v.Earnings(1);  // ↳ Initialisiert day mit v.Earnings(1)
        Check(day.Revenue==price&&day.Goods==seed&&day.Contribution==price-seed&&day.Result==price-seed&&  // ↳ Prüft „Ergebnis des Verkaufstags“
            day.CashChange==price&&day.StockChange==-seed&&day.Running.Length==0,"Ergebnis des Verkaufstags");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(day.FarmSquareMetres==576&&day.ResultPerSquareMetre==(price-seed)/576m,"Verkaufsergebnis je Quadratmeter des ganzen Hofs");  // ↳ Rechnet aus Verkauf und verbrauchter Saat nach, unabhängig von Beetgröße und Kassenänderung.
        var end=v.Balance();  // ↳ Initialisiert end mit v.Balance()
        Check(end.Cash==32+price&&end.Goods==0&&end.Earned==price-seed&&end.Equity==open.Equity+price-seed,"Bilanz nach dem Verkauf");  // ↳ Prüft „Bilanz nach dem Verkauf“
        Audit(v);  // ↳ Ruft Audit mit v auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Audit(v);  // ↳ Ruft Audit mit v auf
        Check(v.Balance().Earned==price-seed&&v.ProductResultOf("radish")!.Margin==price-seed&&  // ↳ Prüft „Abschluss der Nacht“
            v.ProductResultOf("radish",1) is null or {Sold:0},"Abschluss der Nacht");  // ↳ Ruft v.ProductResultOf auf
        Console.WriteLine($"OK KOSTENRECHNUNG ERSTER VERKAUF · Saatgut {Euro.Show(seed)} wandert vom Vorrat über das Beet in die Ernte · Erlös {Euro.Show(price)} · Deckungsbeitrag {Euro.Show(price-seed)} · Bilanz geht auf · Speichern und Laden");  // ↳ Gibt $"OK KOSTENRECHNUNG ERSTER… aus
    }  // ↳ Ende von FirstRadish

    // Purchases are supplies until they are used. Free seed dilutes the average.
    static void Supplies(){  // ↳ Definiert die Aktion Supplies
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=200;  // ↳ Setzt v.F.Money auf 200
        const decimal paidIn=168;  // ↳ Initialisiert paidIn mit 168
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        var goods=Valley.Content.Goods;  // ↳ Initialisiert goods mit Valley.Content.Goods
        decimal start=v.Balance().Supplies,list=goods["radish"].Seed,ten=v.Game.PurchasePrice("radish",10);  // ↳ Legt start, list, ten vom Typ decimal an
        Check(ten<10*list,"Mengenrabatt");  // ↳ Prüft „Mengenrabatt“
        Do(v.Buy("radish",10));  // ↳ Ruft Do mit v.Buy("radish",10) auf
        var bought=v.Earnings(1);  // ↳ Initialisiert bought mit v.Earnings(1)
        Check(v.Balance().Supplies==start+ten&&bought.Running.Length==0&&bought.Result==0&&bought.StockChange==ten&&bought.CashChange==-ten,  // ↳ Prüft „Saatkauf ist Vorrat, kein Aufwand“
            "Saatkauf ist Vorrat, kein Aufwand");  // ↳ Übergibt "Saatkauf ist Vorrat, kein Aufwand"
        Do(v.Game.Gift());  // ↳ Ruft Do mit v.Game.Gift() auf
        Check(v.Balance().Supplies==start+ten&&v.F.Seeds["radish"]==16,"geschenktes Saatgut kostet nichts");  // ↳ Prüft „geschenktes Saatgut kostet nichts“
        decimal pool=4*list+ten;  // ↳ Initialisiert pool mit 4*list+ten
        Cell p=new(0,0),second=new(-2,0);  // ↳ Legt p, second vom Typ Cell an
        Sow(v,p);  // ↳ Ruft Sow auf
        int used=16-v.F.Seeds["radish"];  // ↳ Initialisiert used mit 16-v.F.Seeds["radish"]
        decimal first=Euro.Round(pool*used/16);  // ↳ Initialisiert first mit den gerundeten Wert aus (pool*used/16)
        Check(v.Balance().Growing==first&&first<list*used,"gleitender Durchschnitt mit Rabatt und Geschenk");  // ↳ Prüft „gleitender Durchschnitt mit Rabatt und Geschenk“
        // Fachmarkt: paid at the till, at home only after the walk.
        var q=v.QuoteBasket([new("pea",1),new("compost",1)]);  // ↳ Initialisiert q mit v.QuoteBasket([new("pea",1),new("compost"…
        decimal before=v.Balance().Supplies;  // ↳ Initialisiert before mit v.Balance().Supplies
        Do(v.Checkout(q));  // ↳ Ruft Do mit v.Checkout(q) auf
        Check(v.Balance().Supplies==before+q.Cost&&v.Earnings(1).Running.Length==0,"bezahlte Ware auf dem Weg zählt zum Vorrat");  // ↳ Prüft „bezahlte Ware auf dem Weg zählt zum Vorrat“
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Work(v,v.CollectGoods());  // ↳ Ruft Work auf
        Check(v.PendingPurchase==null&&v.Balance().Supplies==before+q.Cost,"Lieferung ändert den Wert nicht");  // ↳ Prüft „Lieferung ändert den Wert nicht“
        decimal pea=q.Lines.Single(l=>l.Key=="pea").Price,compost=q.Lines.Single(l=>l.Key=="compost").Price;  // ↳ Legt pea, compost vom Typ decimal an
        Sow(v,second,"pea");  // ↳ Ruft Sow auf
        Work(v,v.Order("feed",second));  // ↳ Ruft Work auf
        var costs=v.Books.Centres[v.At(second)!.Id];  // ↳ Initialisiert costs mit v.Books.Centres[v.At(second)!.Id]
        Check(costs.K=="pea"&&costs.Parts[Valley.SeedPart]==pea&&costs.Parts[Valley.FeedPart]==compost&&  // ↳ Prüft „Fachmarktware auf dem Beet“
            v.Balance().Supplies==before&&v.Balance().Growing==first+pea+compost,"Fachmarktware auf dem Beet");  // ↳ Verknüpft die Teilausdrücke mit ==
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        // One radish is eaten, not sold.
        Ripen(ref v,p,paidIn);  // ↳ Ruft Ripen auf
        var lot=Reap(v,p);  // ↳ Initialisiert lot mit Reap(v,p)
        v.S.Body=v.S.Body with{Hunger=60};  // ↳ Setzt v.S.Body auf eine Kopie von v.S.Body mit angepassten Werten
        Work(v,v.Refresh("snack"));  // ↳ Ruft Work auf
        var eaten=v.ProductResultOf("radish")!;  // ↳ Initialisiert eaten mit v.ProductResultOf("radish")!
        Check(eaten.SpoilagePercent==null,"Eigenverbrauch allein ergibt keine Verderbsquote");  // ↳ Eine Entnahme für den Hof gehört nicht zum Nenner.
        Check(v.S.Lots.Sum(l=>l.N)==lot.N-1&&eaten.Own==1&&eaten.OwnCost==Euro.Round(first/lot.N)&&eaten.Sold==0&&  // ↳ Prüft „Eigenverbrauch“
            v.ExplainProduct("radish").Any(x=>x.Contains("Selbst verbraucht")),"Eigenverbrauch");  // ↳ Ruft Any mit x=>x.Contains("Selbst… auf
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Console.WriteLine($"OK KOSTENRECHNUNG VORRAT · 10 Saatportionen {Euro.Show(ten)} statt {Euro.Show(10*list)} · Geschenk verdünnt auf {Euro.Show(first)} je Aussaat · Fachmarkt {Euro.Show(q.Cost)} erst Vorrat, dann Beet · Eigenverbrauch {Euro.Show(eaten.OwnCost)}");  // ↳ Gibt $"OK KOSTENRECHNUNG VORRAT · 10… aus
    }  // ↳ Ende von Supplies

    static void EarlierCooling(Valley original,int site){  // ↳ Vor der sofortigen Ausbuchung blieben abgebaute Anlagen bis zum Tagesabschluss im Buch.
        var v=Reload(original);  // ↳ Den Hof mit zwei Solardächern vor dem ersten Speicherkauf abzweigen.
        Do(v.Finish());Do(v.Finish());  // ↳ Das alte Gerät hat bereits einen Tag Abschreibung.
        var previous=v.AssetRegister().Where(a=>a.Site==site&&a.Kind=="technik").ToArray();  // ↳ Den Restwert von Zelle und Dach unabhängig von der nächsten Zahlung sichern.
        Check(previous.Length==2&&previous.All(a=>a.Worn>0),"Alte Kühltechnik mit Abschreibung");  // ↳ Der Neupreis wäre als Abgang falsch.
        v.S.Flow!.Rooms.Remove(site);v=Reload(v);  // ↳ Früheren Rückbau vor dem Tagesabschluss nachstellen, die alten Anlagenkarten sind noch da.
        var poor=Reload(v);poor.F.Money=Valley.Cooler.Price-.01m;  // ↳ Ein abgelehnter Wiedereinbau darf die alten Karten noch nicht verändern.
        var before=ValleyStore.Encode(poor);  // ↳ Kasse und Buch gemeinsam vergleichen.
        Check(!poor.Install(site).Ok&&before.SequenceEqual(ValleyStore.Encode(poor)),"Vorzeitige Ausbuchung bei fehlendem Cent");  // ↳ Erst die erfolgreiche Montage löst den Abgang aus.
        decimal cash=v.F.Money,rest=previous.Sum(a=>a.Worth);  // ↳ Für den alten Restwert gibt es keine Erstattung.
        Do(v.Install(site));v=Reload(v);  // ↳ Am gleichen Tag nur die Zelle ersetzen.
        Check(v.F.Money==cash-Valley.Cooler.Price&&v.Earnings(1).Disposal==rest&&  // ↳ Die Kasse trägt nur den neuen Kaufpreis.
            v.AssetRegister().Single(a=>a.Site==site&&a.Kind=="technik") is {Name:"Kühlzelle",Worn:0} fresh&&fresh.Cost==Valley.Cooler.Price,"Alter Rückbau vor Neueinbau");  // ↳ Das alte Dach darf nicht wieder erscheinen.
        Do(v.Finish());v=Reload(v);  // ↳ Der reguläre Abschluss darf den alten Einbau nicht noch einmal entfernen.
        Check(v.Earnings(2).Disposal==rest&&v.Cold(site) is {Racks:1,Solar:false,Battery:null},"Abgang im Altstand genau einmal");  // ↳ Nur die neue Zelle bleibt am bisherigen Ort.
    }  // ↳ Ende der Übernahme eines früheren Rückbaus.

    static void BatteryCards(Valley v,int first,int second){  // ↳ Jeder physische Speicher hat auch nach dem Laden genau eine eigene Karte.
        int index=v.Books.Assets.FindIndex(a=>a.Name=="Batteriespeicher"&&a.Site==first);  // ↳ Die erste Buchung gehört zu einem bestimmten Schuppen.
        var card=v.Books.Assets[index];  // ↳ Die zweite Anlage bleibt bei allen Gegenproben eingebaut.
        Reject(v,w=>w.Cold(first)!.Battery=null,"Anlage ohne Speicher");  // ↳ Die Karte allein genügt nicht.
        Reject(v,w=>w.Books.Assets.RemoveAt(index),"Speicher ohne Karte");  // ↳ Keine stille Neubewertung eines unvollständigen Buchs.
        Reject(v,w=>w.Books.Assets.Add(card),"Doppelte Speicherkarte");  // ↳ Die Zahl der Buchungen muss stimmen.
        Reject(v,w=>w.Books.Assets[index]=card with{Site=second},"Zwei Speicher am selben Ort");  // ↳ Gleiche Gesamtzahl bei falscher Verteilung.
        Reject(v,w=>w.Books.Assets[index]=card with{Kind="bau"},"Speicher als Gebäude");  // ↳ Die Anlage gehört zur Kühltechnik.
        Reject(v,w=>w.Books.Assets[index]=card with{Cost=0},"Speicher ohne Anschaffungswert");  // ↳ Der Restwert darf null sein, der Anschaffungspreis nicht.
        Reject(v,w=>w.Books.Assets[index]=card with{Cost=card.Cost+.001m},"Speicher mit Bruchteil eines Cents");  // ↳ Gebuchte Beträge sind ganze Cent.
        Reject(v,w=>w.Books.Assets[index]=card with{Day=w.F.Day+1},"Speicher mit künftigem Kaufdatum");  // ↳ Nur Sammelposten erhalten einen späteren Stichtag.
        Reject(v,w=>w.Books.Assets[index]=card with{Life=card.Life-1},"Unzulässige Speicherdauer");  // ↳ Keine frei verkürzte Abschreibung.
        var earlier=Reload(v);earlier.Game.SetLength(7);  // ↳ Eine spätere Kalenderänderung verkürzt eine frühere Abschreibung nicht.
        earlier.Books.Assets[index]=card with{Cost=card.Cost-.01m};  // ↳ Einen abweichenden historischen Kaufwert unabhängig vom heutigen Katalog prüfen.
        earlier=Reload(earlier);  // ↳ Ein bestehendes Betriebsbuch darf keine neuen Listenpreise erhalten.
        Check(earlier.Books.Assets[index]==(card with{Cost=card.Cost-.01m}),"Früherer Kaufwert oder Nutzungsdauer überschrieben");  // ↳ Der gespeicherte Wert bleibt erhalten.
        earlier.F.Day=card.Day+card.Life+1;earlier.Books.Closed=earlier.F.Day-1;  // ↳ Für die reine Buchprüfung den Stichtag auf das Ende der Nutzungsdauer setzen.
        Check(Valley.ValidCostBook(earlier.S)&&earlier.AssetRegister().Single(a=>a.Site==first&&a.Name=="Batteriespeicher").Worth==0,"Vollständig abgeschriebener Speicher");  // ↳ Das Gerät bleibt auch ohne Restwert zugeordnet.
        Console.WriteLine("OK AKKUABGLEICH · früherer Rückbau, zwei Standorte, fehlende und doppelte Karten, Kaufwerte und vollständige Abschreibung");  // ↳ Die reine Stichtagsprobe ist kein mehrjähriger Spiellauf.
    }  // ↳ Ende der gegenseitigen Prüfung von Speicher und Anlagenkarte.

    public static void BatteryAssets(){  // ↳ Dieselbe Anschaffung in Betriebsrechnung und Preisschutz prüfen.
        const decimal price=39.50m,paidIn=900m;  // ↳ Den erwarteten Preis unabhängig von den Inhaltsdaten festhalten.
        var v=Valley.Create(263);v.F.Money+=paidIn;  // ↳ Das zusätzliche Prüfgeld bleibt als ungeklärter Betrag sichtbar.
        int life=8*4*v.F.Options.Length;  // ↳ Acht Spieljahre gelten für die Kühltechnik.
        int Shed(Cell at){  // ↳ Die beiden Schuppen führen getrennte Anlagenkarten.
            Do(v.Build("shed",at));int id=v.At(at)!.Id;  // ↳ Erst den eigenen Lagerort schaffen.
            Do(v.Install(id));return id;  // ↳ Pro Standort zunächst eine Kühlzelle ohne Dach einbauen.
        }  // ↳ Ende der Standortvorbereitung.
        int first=Shed(new(4,3)),second=Shed(new(-6,4));  // ↳ Die zweite Kühlzelle darf beim Abbau der ersten nicht verschwinden.
        var bare=ValleyStore.Encode(v);  // ↳ Ohne Solardach gibt es keine Zahlung und keine Anlage.
        Check(!v.InstallBattery(first).Ok&&bare.SequenceEqual(ValleyStore.Encode(v)),"Einbau ohne Solardach");  // ↳ Auch die Entscheidung gegen den Einbau ist buchungsfrei.
        Do(v.Install(first,true));Do(v.Install(second,true));  // ↳ Beide Dächer sind echte separate Anschaffungen.
        EarlierCooling(v,first);  // ↳ Den alten Abbauzustand ohne Batterie unabhängig vom Neukauf prüfen.
        var tight=Reload(v);tight.F.Money=price-.01m;  // ↳ Die Preisgrenze auf einer getrennten Kopie prüfen.
        var shortfall=ValleyStore.Encode(tight);  // ↳ Kein Ausbau für einen Cent zu wenig.
        Check(!tight.InstallBattery(first).Ok&&shortfall.SequenceEqual(ValleyStore.Encode(tight)),"Teilzahlung für Speicher");  // ↳ Keine Teilbuchung bei zu knapper Kasse.
        tight.F.Money=price;Do(tight.InstallBattery(first));  // ↳ Der genaue Preis muss ausreichen.
        Check(tight.F.Money==0&&tight.Cold(first)!.Battery!=null,"Genauer Speicherpreis");  // ↳ Auf dem Schuppen ist ein Speicher vorhanden.
        decimal cash=v.F.Money,construction=v.F.Log.Expense["Hofausbau"],invested=v.Earnings(1).Invested;  // ↳ Vorherige Bauausgaben nicht der Batterie zurechnen.
        Do(v.InstallBattery(first));  // ↳ Genau ein Speicher am ersten Standort.
        Check(v.Cold(first)!.Battery!=null&&v.Cold(second)!.Battery==null&&v.F.Money==cash-price&&  // ↳ Die zweite Zelle bleibt unverändert.
            v.F.Log.Expense["Hofausbau"]==construction+price&&v.Earnings(1) is {Result:0,Running.Length:0} today&&today.Invested==invested+price,"Speicherkauf als Investition");  // ↳ Der Kauf mindert die Kasse, ohne laufenden Aufwand zu verursachen.
        var once=ValleyStore.Encode(v);  // ↳ Der zweite Klick am selben Dach darf keine Wirkung haben.
        Check(!v.InstallBattery(first).Ok&&once.SequenceEqual(ValleyStore.Encode(v)),"Doppelter Kauf am selben Schuppen");  // ↳ Weder Kasse noch Anlage noch Ladestand ändern sich.
        Do(v.InstallBattery(second));v=Reload(v);Audit(v,paidIn);  // ↳ Ein zweites Dach erlaubt einen eigenen Speicher.
        BatteryCards(v,first,second);  // ↳ Die beiden Einbauorte getrennt mit ihren Anlagenkarten abgleichen.
        var cards=v.AssetRegister().Where(a=>a.Name=="Batteriespeicher").ToArray();  // ↳ Die Karten nicht mit den Solardächern zusammenfassen.
        Check(cards.Length==2&&cards.All(a=>a.Kind=="technik"&&a.Cost==price&&a.Life==life&&a.Worn==0&&a.Day==1)&&  // ↳ Jede Karte beginnt mit dem eigenen Kaufpreis.
            cards.Select(a=>a.Site).Order().SequenceEqual(new[]{first,second}.Order())&&v.F.Money==cash-2*price,"Zwei getrennte Speicheranlagen");  // ↳ Der Standort bleibt nach dem Laden erhalten.
        Do(v.Finish());Do(v.Finish());v=Reload(v);Audit(v,paidIn);  // ↳ Erst der auf den Kauf folgende Tag zählt für die Abschreibung.
        decimal wear=decimal.Round(price/life,2,MidpointRounding.AwayFromZero);  // ↳ Einen Tag separat auf ganze Cent runden.
        Check(v.AssetRegister().Count(a=>a.Name=="Batteriespeicher"&&a.Worn==wear&&a.Worth==price-wear)==2,"Erste Abschreibung der Speicher");  // ↳ Für beide Anlagen gilt dieselbe Nutzungsdauer.
        var adopted=Reload(v);adopted.S.Books=null;  // ↳ Den Eröffnungsbestand ohne vorhandenes Betriebsbuch getrennt prüfen.
        adopted=ValleyStore.Decode(ValleyStore.Encode(adopted));Audit(adopted);  // ↳ Bestehende Geräte übernehmen, ohne sie erneut zu bezahlen.
        Check(adopted.F.Money==v.F.Money&&adopted.Earnings(1).Invested==0&&new[]{first,second}.All(id=>  // ↳ Keine erneute Investition am Übernahmetag.
            adopted.AssetRegister().Single(a=>a.Site==id&&a.Name=="Batteriespeicher") is {Kind:"technik",Worn:0} asset&&asset.Cost==price&&asset.Day==adopted.F.Day),"Speicher im Anfangsbestand");  // ↳ Ohne Anschaffungsdatum gelten die Regeln der übrigen Kühltechnik.
        var list=v.AssetRegister();cash=v.F.Money;  // ↳ Den bisherigen Restwert unmittelbar vor dem Abbau sichern.
        decimal rest=list.Where(a=>a.Site==first&&a.Kind=="technik").Sum(a=>a.Worth);  // ↳ Kühlzelle, Dach und Speicher gehören zum ersten Standort.
        Do(v.StripCold(first));v=Reload(v);Audit(v,paidIn);  // ↳ Ausbuchung ohne Erstattung noch vor dem Tageswechsel.
        Check(v.F.Money==cash&&v.Earnings(1).Disposal==rest&&v.AssetRegister().SequenceEqual(list.Where(a=>a.Site!=first||a.Kind!="technik")),"Nur abgebaute Technik ausbuchen");  // ↳ Gebäude und zweiter Standort bleiben vollständig erhalten.
        Do(v.Install(first));Do(v.Finish());v=Reload(v);Audit(v,paidIn);  // ↳ Ein Neueinbau am selben Tag darf keine entfernte Technik wiederbeleben.
        Check(v.Earnings(2).Disposal==rest&&v.AssetRegister().Single(a=>a.Site==first&&a.Kind=="technik").Cost==Valley.Cooler.Price&&  // ↳ Kein doppelter Abgang beim Tagesabschluss.
            v.AssetRegister().Single(a=>a.Name=="Batteriespeicher").Site==second,"Neue Zelle ohne altes Dach und ohne alten Speicher");  // ↳ Nur der zweite Speicher bleibt bestehen.
        Console.WriteLine("OK AKKUANLAGE · 39,50 € je Speicher, zwei Schuppen, Preisgrenze, Kauf und Anfangsbestand, Abschreibung, Abbau und Neueinbau mit Laden");  // ↳ Die Betriebsprobe getrennt von Stromverbrauch und Netzausfall ausweisen.
    }  // ↳ Ende der Speicherbilanz.

    // Buildings and equipment are assets. They wear day by day and leave the books when removed.
    static Valley Assets(){  // ↳ Definiert Assets mit Rückgabetyp Valley
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=900;  // ↳ Setzt v.F.Money auf 900
        const decimal paidIn=868;  // ↳ Initialisiert paidIn mit 868
        int year=4*v.F.Options.Length;  // ↳ Initialisiert year mit 4*v.F.Options.Length
        decimal stand=Spec.All["stand"].Price,shed=Spec.All["shed"].Price,lamp=Spec.All["lamp"].Price;  // ↳ Legt stand, shed, lamp vom Typ decimal an
        Do(v.Build("stand",new(7,7)));  // ↳ Ruft Do auf
        int id=v.At(new(7,7))!.Id;  // ↳ Initialisiert id mit v.At(new(7,7))!.Id
        var built=v.Earnings(1);  // ↳ Initialisiert built mit v.Earnings(1)
        Check(built.Invested==stand&&built.Running.Length==0&&built.Result==0&&built.CashChange==-stand,"Bau ist Anlage, kein Aufwand");  // ↳ Prüft „Bau ist Anlage, kein Aufwand“
        Check(v.AssetRegister().Single() is {Kind:"bau",Worn:0,Day:1} card&&card.Cost==stand&&card.Life==10*year&&  // ↳ Prüft „Anlagenkarte“
            card.Site==id&&card.Name==Spec.All["stand"].Name&&card.Left==card.Life,"Anlagenkarte");  // ↳ Verknüpft die Teilausdrücke mit ==
        Do(v.Upgrade());  // ↳ Ruft Do mit v.Upgrade() auf
        Do(v.Build("shed",new(4,3)));  // ↳ Ruft Do auf
        int room=v.At(new(4,3))!.Id;  // ↳ Initialisiert room mit v.At(new(4,3))!.Id
        Do(v.Install(room));  // ↳ Ruft Do mit v.Install(room) auf
        for(int i=0;i<3;i++)Do(v.Build("lamp",new(i-6,5)));  // ↳ Wiederholt den Schritt, solange i<3
        var parcel=v.S.Land.Where(x=>x.Owner==-1).First(v.Adjacent);  // ↳ Initialisiert parcel mit v.S.Land.Where(x=>x.Owner==-1).First(v…
        decimal land=parcel.Price;  // ↳ Initialisiert land mit parcel.Price
        Do(v.BuyLand(parcel.Key));  // ↳ Ruft Do mit v.BuyLand(parcel.Key) auf
        // A line taken back on the same day leaves no trace.
        string state=Print(v);  // ↳ Initialisiert state mit Print(v)
        Do(v.BuildLine("path",[new(-1,0),new(0,0),new(1,0)]));  // ↳ Ruft Do auf
        Check(Print(v)!=state&&v.CanUndoLine,"Streckenbau");  // ↳ Prüft „Streckenbau“
        Do(v.UndoLine());  // ↳ Ruft Do mit v.UndoLine() auf
        Check(Print(v)==state,"Rücknahme der Strecke");  // ↳ Prüft „Rücknahme der Strecke“
        var cards=v.AssetRegister();  // ↳ Initialisiert cards mit v.AssetRegister()
        decimal cost=stand+Valley.BasketCost+shed+Valley.Cooler.Price+3*lamp+land;  // ↳ Initialisiert cost mit stand+Valley.BasketCost+shed+Valley.Cooler…
        Check(cards.Sum(a=>a.Cost)==cost&&cards.Count==6&&v.Earnings(1) is {Result:0,Running.Length:0} e&&e.Invested==cost&&  // ↳ Prüft „Anlagenverzeichnis“
            cards.Single(a=>a.Kind=="land") is {Life:0,Left:0}&&cards.Single(a=>a.Kind=="wege") is {Day:7,Site:0} ways&&ways.Cost==3*lamp&&  // ↳ Ruft cards.Single mit a=>a.Kind=="land" auf
            cards.Single(a=>a.Kind=="technik").Site==room&&cards.Single(a=>a.Kind=="geraet").Name=="Erntekorb","Anlagenverzeichnis");  // ↳ Verknüpft die Teilausdrücke mit ==
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        decimal worn=0;  // ↳ Initialisiert worn mit 0
        for(int night=1;night<=9;night++){  // ↳ Wiederholt den Schritt, solange night<=9
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            Audit(v,paidIn);  // ↳ Ruft Audit auf
            worn+=v.Earnings(2).Depreciation-v.Earnings(1).Depreciation;  // ↳ Ergänzt worn um v.Earnings(2).Depreciation-v…
            Check(v.AssetRegister().Sum(a=>a.Worn)==worn,"Summe der Tagesabschreibungen");  // ↳ Prüft „Summe der Tagesabschreibungen“
        }  // ↳ Ende von Zählschleife
        var old=v.AssetRegister();  // ↳ Initialisiert old mit v.AssetRegister()
        Check(old.Single(a=>a.Kind=="land").Worn==0&&old.Single(a=>a.Kind=="wege").Worn==Euro.Round(3*lamp*2/(6*year))&&  // ↳ Prüft „lineare Abschreibung, Sammelposten erst ab der Folgewoche“
            old.Single(a=>a.Site==id).Worn==Euro.Round(stand*8/(10*year))&&worn>0,"lineare Abschreibung, Sammelposten erst ab der Folgewoche");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.Earnings(10).Depreciation==worn&&v.Balance().Earned==-worn,"Abschreibung mindert das Ergebnis, nicht die Kasse");  // ↳ Prüft „Abschreibung mindert das Ergebnis, nicht die Kasse“
        // Dismantling writes off what is left.
        decimal rest=old.Single(a=>a.Site==id).Worth,cash=v.F.Money;  // ↳ Legt rest, cash vom Typ decimal an
        Do(v.Dismantle(id));  // ↳ Ruft Do mit v.Dismantle(id) auf
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        Check(v.F.Money==cash&&v.AssetRegister().All(a=>a.Site!=id)&&v.Earnings(2).Disposal==rest,"Restwert beim Abbau");  // ↳ Prüft „Restwert beim Abbau“
        Console.WriteLine($"OK KOSTENRECHNUNG ANLAGEN · {cards.Count} Anlagen für {Euro.Show(cost)} sind kein Aufwand · {Euro.Show(worn)} Abschreibung in 9 Tagen · Grund ohne Verschleiß · Strecke zurückgenommen · Abbau bucht {Euro.Show(rest)} Restwert aus");  // ↳ Gibt $"OK KOSTENRECHNUNG ANLAGEN ·… aus
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Assets

    // A farm saved before the books existed receives an opening balance.
    static void Adoption(Valley v){  // ↳ Definiert die Aktion Adoption
        // The old farm has already bought seed on the day it is loaded. The books begin with that morning.
        decimal seed=Valley.Content.Goods["radish"].Seed;  // ↳ Initialisiert seed mit Valley.Content.Goods["radish"].Seed
        Do(v.Buy("radish"));  // ↳ Ruft Do mit v.Buy("radish") auf
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        int day=v.F.Day,year=4*v.F.Options.Length;  // ↳ Legt day, year vom Typ int an
        v.S.Books=null;  // ↳ Setzt v.S.Books auf null
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        var b=v.Balance();  // ↳ Initialisiert b mit v.Balance()
        var cards=v.AssetRegister();  // ↳ Initialisiert cards mit v.AssetRegister()
        Check(b is {Unexplained:0,Growing:0,Goods:0}&&b.Since==day&&b.Cash==cash&&b.Earned==-seed&&b.Opening==b.Equity+seed&&  // ↳ Prüft „Eröffnungsbilanz eines älteren Hofs am Morgen des Ladetags“
            v.Earnings(1) is {Revenue:0} morning&&morning.Result==-seed&&morning.Running.Single()==new AmountLine("Saatgut",seed)&&  // ↳ Ruft v.Earnings mit 1 auf
            v.ProductResults().Count==0,"Eröffnungsbilanz eines älteren Hofs am Morgen des Ladetags");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(cards.Single(a=>a.Kind=="bau") is {Day:1} shed&&shed.Cost==Spec.All["shed"].Price&&  // ↳ Prüft „übernommene Anlagen“
            shed.Worn==Euro.Round(shed.Cost*(day-2)/(10*year))&&cards.Any(a=>a.Kind=="technik"&&a.Cost==Valley.Cooler.Price)&&  // ↳ Verknüpft die Teilausdrücke mit ==
            cards.Any(a=>a is {Kind:"geraet",Name:"Erntekorb"})&&cards.Single(a=>a.Kind=="land").Cost>0&&  // ↳ Ruft cards.Any auf
            cards.Single(a=>a.Kind=="wege").Cost==3*Spec.All["lamp"].Price,"übernommene Anlagen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Audit(v);  // ↳ Ruft Audit mit v auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Audit(v);  // ↳ Ruft Audit mit v auf
        Check(v.Balance().Earned<0&&v.BooksSince==day,"Abschreibung läuft nach der Übernahme weiter");  // ↳ Prüft „Abschreibung läuft nach der Übernahme weiter“
        Reject(v,w=>w.S.Books!.Opening+=.001m,"Bruchteil");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Closed=w.F.Day,"Abschluss in der Zukunft");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Assets.Add(new(1,"zauber","Trank",5,10)),"unbekannte Anlage");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Assets.Add(new(1,"bau","Scheune",-5,10)),"negativer Wert");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Inputs["gold"]=5,"unbekannter Vorrat");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Lots[w.F.Next+5]=new(){K="radish"},"Kosten für künftige Ware");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Days.Add(new(){Day=w.F.Day+1}),"Tag in der Zukunft");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Totals["radish"]=new(){Sold=-1},"negative Stückzahl");  // ↳ Ruft Reject auf
        // A changed total is accepted as data, and the balance sheet shows the difference.
        var forged=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert forged mit ValleyStore.Decode(ValleyStore.Encode(v))
        forged.S.Books!.Earned+=5;  // ↳ Ergänzt forged.S.Books!.Earned um 5
        Check(ValleyStore.Decode(ValleyStore.Encode(forged)).Balance().Unexplained==-5,"geänderte Summe bleibt sichtbar");  // ↳ Prüft „geänderte Summe bleibt sichtbar“
        Console.WriteLine($"OK KOSTENRECHNUNG ÜBERNAHME · älterer Spielstand erhält an Tag {day} eine Eröffnungsbilanz mit {cards.Count} Anlagen zum Zeitwert · 8 beschädigte Bücher abgelehnt · geänderte Summe steht als ungeklärt in der Bilanz");  // ↳ Gibt $"OK KOSTENRECHNUNG ÜBERNAHME ·… aus
    }  // ↳ Ende von Adoption

    // Mira's shift belongs to what she sold. A shift without a sale stays unassigned.
    static void Labour(){  // ↳ Definiert die Aktion Labour
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=300;  // ↳ Setzt v.F.Money auf 300
        const decimal paidIn=268,shift=Valley.ShiftCost;  // ↳ Legt paidIn, shift vom Typ decimal an
        Do(v.Build("stand",new(7,7)));  // ↳ Ruft Do auf
        int stand=v.At(new(7,7))!.Id;  // ↳ Initialisiert stand mit v.At(new(7,7))!.Id
        Cell p=new(0,0);  // ↳ Initialisiert p mit eine neue Instanz mit (0,0)
        Sow(v,p);  // ↳ Ruft Sow auf
        Ripen(ref v,p,paidIn);  // ↳ Ruft Ripen auf
        var lot=Reap(v,p);  // ↳ Initialisiert lot mit Reap(v,p)
        decimal seed=v.CostOf(lot);  // ↳ Initialisiert seed mit v.CostOf(lot)
        Do(v.Hire());  // ↳ Ruft Do mit v.Hire() auf
        decimal price=Sell(v,lot,stand,true);  // ↳ Initialisiert price mit Sell(v,lot,stand,true)
        var r=v.ProductResultOf("radish",1)!;  // ↳ Initialisiert r mit v.ProductResultOf("radish",1)!
        Check(r.Wage==shift&&r.Revenue==price&&r.Cost==seed&&r.Margin==price-seed-shift&&r.Margin<0,"Schichtlohn am offenen Tag");  // ↳ Prüft „Schichtlohn am offenen Tag“
        string why=string.Join(" ",v.ExplainProduct("radish",1));  // ↳ Initialisiert why mit string.Join(" ",v.ExplainProduct("radish"…
        Check(why.Contains("bringt Verlust")&&why.Contains("Verkaufslohn")&&why.Contains("Größter Posten ist der Verkaufslohn"),"Erklärung des Verlusts");  // ↳ Prüft „Erklärung des Verlusts“
        var open=v.Earnings(1);  // ↳ Initialisiert open mit v.Earnings(1)
        Check(open.Wage==shift&&open.IdleLabour==0&&open.Contribution==r.Margin&&v.SaleNotes().First().Via=="Hofstand","Lohn im Ergebnis des Tages");  // ↳ Prüft „Lohn im Ergebnis des Tages“
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        Check(v.ProductResultOf("radish",2)!.Wage==shift&&v.Earnings(2) is {IdleLabour:0} closed&&closed.Wage==shift,"Schichtlohn nach der Nacht");  // ↳ Prüft „Schichtlohn nach der Nacht“
        Do(v.Hire());  // ↳ Ruft Do mit v.Hire() auf
        Check(v.Earnings(1) is {Wage:0} idle&&idle.IdleLabour==shift,"Schicht ohne Verkauf");  // ↳ Prüft „Schicht ohne Verkauf“
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Console.WriteLine($"OK KOSTENRECHNUNG LOHN · Miras Schicht {Euro.Show(shift)} auf ihr Radieschen: Deckungsbeitrag {Euro.Show(r.Margin,true)} · Schicht ohne Verkauf bleibt Lohn ohne Zuordnung");  // ↳ Gibt $"OK KOSTENRECHNUNG LOHN · Miras… aus
    }  // ↳ Ende von Labour

    static void Until(Valley v,Func<bool> done,string what){  // ↳ Definiert die Aktion Until
        for(int i=0;i<60000&&!done();i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<60000&&!done()
        Check(done(),what);  // ↳ Prüft done()
    }  // ↳ Ende von Until
    // An employee is paid once when the shift begins. Every finished task carries the wage of its
    // minutes to the bed and from there into the harvest. Minutes without a task stay unassigned.
    static void Staff(){  // ↳ Definiert die Aktion Staff
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=100;  // ↳ Setzt v.F.Money auf 100
        const decimal paidIn=68;  // ↳ Initialisiert paidIn mit 68
        Cell[] beds=[new(0,0),new(2,0),new(4,0)];  // ↳ Initialisiert beds mit [new(0,0),new(2,0),new(4,0)]
        foreach(var p in beds){Work(v,v.Order("hoe",p));Work(v,v.Order("sow",p,"radish"));}  // ↳ Verarbeitet jedes p aus beds
        foreach(var t in v.F.Tiles)t.Soil.Moisture=10;  // ↳ Verarbeitet jedes t aus v.F.Tiles
        decimal seed=v.Balance().Growing;  // ↳ Initialisiert seed mit v.Balance().Growing
        Do(v.Engage("enno",Contract.Aushilfe));  // ↳ Ruft Do auf
        Do(v.BookShift("enno",v.F.Day,300,120));  // ↳ Ruft Do auf
        Check(v.Earnings(1) is {IdleLabour:0,Wage:0}&&v.Balance().Growing==seed,"Buchung einer Schicht kostet noch nichts");  // ↳ Prüft „Buchung einer Schicht kostet noch nichts“
        Until(v,()=>v.Employee("enno")!.OnDuty,"Schichtbeginn");  // ↳ Ruft Until auf
        decimal wage=v.F.Log.Expense["Löhne"];  // ↳ Initialisiert wage mit v.F.Log.Expense["Löhne"]
        Check(wage==Valley.ShiftWage(v.Employee("enno")!.Rate,120)&&v.Earnings(1).IdleLabour==wage&&v.Balance().Growing==seed,"Lohn beim Schichtbeginn ohne Zuordnung");  // ↳ Prüft „Lohn beim Schichtbeginn ohne Zuordnung“
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        Until(v,()=>v.Employee("enno")!.Body.Work>0,"erste Arbeit");  // ↳ Ruft Until auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Until(v,()=>!v.Employee("enno")!.OnDuty,"Schichtende");  // ↳ Ruft Until auf
        decimal care=v.Books.Centres.Values.Sum(c=>c.Parts.GetValueOrDefault(Valley.LabourPart));  // ↳ Initialisiert care mit die Summe für v.Books.Centres.Values
        Check(v.F.Tiles.All(t=>v.Game.Wet(t))&&care>0&&care<wage&&v.Books.Centres.Count==3&&  // ↳ Prüft „Gießlohn liegt auf den Beeten“
            v.Books.Centres.Values.All(c=>c.Parts.GetValueOrDefault(Valley.LabourPart)>0)&&v.Balance().Growing==seed+care&&  // ↳ Ruft All auf
            v.Earnings(1) is {Wage:0} first&&first.IdleLabour==wage-care&&v.F.Log.Expense["Löhne"]==wage,"Gießlohn liegt auf den Beeten");  // ↳ Ruft v.Earnings mit 1 auf
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        for(int night=0;night<9&&!v.F.Tiles.All(t=>t.Ready);night++){  // ↳ Wiederholt den Schritt, solange night<9&&!v.F.Tiles.All(t=>t.Ready)
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            Audit(v,paidIn);  // ↳ Ruft Audit auf
            foreach(var t in v.F.Tiles.Where(t=>!t.Ready&&!v.Game.Wet(t)).ToArray())Work(v,v.Order("water",v.By(t.Id)!.At));  // ↳ Verarbeitet jedes t aus v.F.Tiles.Where(t=>!t.Ready&&!v.Game.Wet(t…
        }  // ↳ Ende von Zählschleife
        Check(v.F.Tiles.All(t=>t.Ready)&&v.Balance().Growing==seed+care,"Beete reif");  // ↳ Prüft „Beete reif“
        Do(v.BookShift("enno",v.F.Day,300,120));  // ↳ Ruft Do auf
        Until(v,()=>v.LoadUnits(v.Employee("enno")!)>0,"Ernte in der Kiste");  // ↳ Ruft Until auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Until(v,()=>!v.Employee("enno")!.OnDuty,"zweites Schichtende");  // ↳ Ruft Until auf
        decimal second=v.F.Log.Expense["Löhne"];  // ↳ Initialisiert second mit v.F.Log.Expense["Löhne"]
        var lots=v.S.Lots.Where(l=>l.K=="radish").ToArray();  // ↳ Initialisiert lots mit ein Array aus v.S.Lots.Where(l=>l.K=="radish")
        decimal made=lots.Sum(l=>v.CostOf(l)),reaping=made-seed-care;  // ↳ Legt made, reaping vom Typ decimal an
        var stored=v.Balance();  // ↳ Initialisiert stored mit v.Balance()
        Check(lots.Length==3&&v.F.Tiles.All(t=>t.Crop=="")&&stored.Growing==0&&stored.Goods==made&&reaping>0&&reaping<second&&  // ↳ Prüft „Ernte trägt Saat, Gießlohn und Erntelohn“
            lots.All(l=>v.CostOf(l)>seed/3)&&v.Earnings(1) is {Wage:0} day&&day.IdleLabour==second-reaping,"Ernte trägt Saat, Gießlohn und Erntelohn");  // ↳ Ruft lots.All mit l=>v.CostOf(l)>seed/3 auf
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        // A bonus is wage without a task. It never joins the cost of a product.
        Do(v.PayBonus("enno"));  // ↳ Ruft Do mit v.PayBonus("enno") auf
        Check(v.Earnings(1).IdleLabour==second-reaping+Valley.BonusAmount&&v.Balance().Goods==made,"Prämie bleibt Lohn ohne Zuordnung");  // ↳ Prüft „Prämie bleibt Lohn ohne Zuordnung“
        decimal price=0;  // ↳ Initialisiert price mit 0
        foreach(var lot in lots)price+=Sell(v,lot);  // ↳ Verarbeitet jedes lot aus lots
        var r=v.ProductResultOf("radish",1)!;  // ↳ Initialisiert r mit v.ProductResultOf("radish",1)!
        decimal labour=r.Costs.Single(c=>c.Name==Valley.LabourPart).Amount;  // ↳ Initialisiert labour mit r.Costs.Single(c=>c.Name==Valley…
        Check(labour==care+reaping&&r.Cost==made&&r.Wage==0&&r.Revenue==price&&r.Margin==price-made&&v.Balance().Goods==0,"Lohn der Angestellten im Wareneinsatz");  // ↳ Prüft „Lohn der Angestellten im Wareneinsatz“
        var all=v.Earnings(Valley.BookWindow+1);  // ↳ Initialisiert all mit v.Earnings(Valley.BookWindow+1)
        Check(all.Wage==0&&all.IdleLabour==wage+second+Valley.BonusAmount-labour&&all.CostOfSales.Single(c=>c.Name==Valley.LabourPart).Amount==labour&&  // ↳ Prüft „jeder Lohn genau einmal im Ergebnis“
            all.Result==price-made-all.IdleLabour,"jeder Lohn genau einmal im Ergebnis");  // ↳ Verknüpft die Teilausdrücke mit ==
        // A course is a cost of the period.
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        Do(v.StartCourse("enno","harvest"));  // ↳ Ruft Do auf
        decimal fee=Valley.CourseFee(Valley.Level(v.Employee("enno")!,"harvest")+1);  // ↳ Initialisiert fee mit Valley.CourseFee(Valley.Level(v.Employee…
        Check(v.Earnings(1).Running.Single()==new AmountLine("Fortbildung",fee)&&v.Earnings(1).IdleLabour==0,"Fortbildung als laufende Kosten");  // ↳ Prüft „Fortbildung als laufende Kosten“
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Console.WriteLine($"OK KOSTENRECHNUNG ANGESTELLTE · Enno Brandt: zwei Schichten {Euro.Show(wage+second)} einmal gebucht · Gießlohn {Euro.Show(care)} auf drei Beeten · Erntelohn {Euro.Show(reaping)} in der Ware · {Euro.Show(labour)} Lohn im Wareneinsatz · Deckungsbeitrag {Euro.Show(r.Margin,true)} · Leerlauf und Prämie {Euro.Show(all.IdleLabour)} ohne Zuordnung · Fortbildung {Euro.Show(fee)} als laufende Kosten");  // ↳ Gibt $"OK KOSTENRECHNUNG ANGESTELLTE… aus
    }  // ↳ Ende von Staff

    // Ten days with a full-time gardener and a helper on call while the owner sells, sows and feeds.
    // The books balance after every stretch of the day, with and without loading in between.
    static void StaffDays(){  // ↳ Definiert die Aktion StaffDays
        static (string Books,string Facts) Play(bool load){  // ↳ Definiert die lokale Funktion Play
            var random=new Random(182971);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
            var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
            v.F.Money=900;  // ↳ Setzt v.F.Money auf 900
            const decimal paidIn=868;  // ↳ Initialisiert paidIn mit 868
            Do(v.Buy("radish",12));  // ↳ Ruft Do mit v.Buy("radish",12) auf
            Do(v.Buy("compost",4));  // ↳ Ruft Do mit v.Buy("compost",4) auf
            Cell[] beds=[new(0,0),new(2,0),new(4,0),new(6,0),new(8,0),new(10,0)];  // ↳ Initialisiert beds mit [new(0,0),new(2,0),new(4,0),new(6,0),new(8…
            foreach(var p in beds){Work(v,v.Order("hoe",p));Work(v,v.Order("sow",p,"radish"));}  // ↳ Verarbeitet jedes p aus beds
            Do(v.Engage("frieda",Contract.Vollzeit));  // ↳ Ruft Do auf
            Do(v.Engage("enno",Contract.Aushilfe));  // ↳ Ruft Do auf
            int loads=0;  // ↳ Initialisiert loads mit 0
            for(int day=0;day<10;day++){  // ↳ Wiederholt den Schritt, solange day<10
                foreach(var t in v.F.Tiles){  // ↳ Verarbeitet jedes t aus v.F.Tiles
                    // Rain keeps every bed wet. A dry bed under rain is no state a saved farm can hold.
                    if(random.Next(2)==0&&v.F.Weather!="rain")t.Soil.Moisture=10;  // ↳ Setzt t.Soil.Moisture auf 10, falls random.Next(2)==0&&v.F.Weather!="rain"
                    if(t.Crop!=""&&!t.Ready&&random.Next(4)==0)t.Weed=true;  // ↳ Setzt t.Weed auf true, falls t.Crop!=""&&!t.Ready&&random.Next(4)==0
                }  // ↳ Ende von Schleife über v.F.Tiles
                if(day%2==0)v.BookShift("enno",v.F.Day,300+5*random.Next(30),120+30*random.Next(5));  // ↳ Ruft v.BookShift auf, falls day%2==0
                while(v.F.Minutes<1020){  // ↳ Wiederholt den Block, solange v.F.Minutes<1020
                    double until=v.F.Minutes+20+random.Next(40);  // ↳ Initialisiert until mit v.F.Minutes+20+random.Next(40)
                    for(int i=0;i<4000&&v.F.Minutes<until;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<4000&&v.F.Minutes<until
                    Audit(v,paidIn);  // ↳ Ruft Audit auf
                    var tile=v.F.Tiles[random.Next(v.F.Tiles.Count)];  // ↳ Initialisiert tile mit v.F.Tiles[random.Next(v.F.Tiles.Count)]
                    var at=v.By(tile.Id)!.At;  // ↳ Initialisiert at mit v.By(tile.Id)!.At
                    switch(random.Next(6)){  // ↳ Wählt den Fall für random.Next(6)
                        case 0:  // ↳ Behandelt den Wert 0
                            if(tile.Crop==""&&v.F.Seeds["radish"]==0&&v.F.Money>=10)v.Buy("radish",2);  // ↳ Ruft v.Buy auf, falls tile.Crop==""&&v.F.Seeds["radish"]==0&&v…
                            v.Order("sow",at,"radish");break;  // ↳ Fordert die Aktion „sow“ an
                        case 1:v.Order("feed",at);break;  // ↳ Behandelt den Wert 1
                        case 2:v.Order("harvest",at);break;  // ↳ Behandelt den Wert 2
                        case 3:  // ↳ Behandelt den Wert 3
                            if(v.Busy||v.S.Lots.FirstOrDefault(l=>l.K=="radish"&&v.Employee("frieda")!.Load?.Contains(l.Id)!=true&&  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls v.Busy||v.S.Lots.FirstOrDefault(l=>l.K=…
                                v.Employee("enno")!.Load?.Contains(l.Id)!=true) is not {} lot)break;  // ↳ Verknüpft die Teilausdrücke mit !=
                            if(v.Offer(v.Market.Id,lot.K,lot.Q,lot.N,false) is {} offer&&offer.Units==lot.N)v.Ship(offer);  // ↳ Ruft v.Ship mit offer auf, falls v.Offer(v.Market.Id,lot.K,lot.Q,lot.N…
                            break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                        case 4:v.Cancel();break;  // ↳ Behandelt den Wert 4
                    }  // ↳ Ende von Fallunterscheidung für random.Next(6)
                    bool save=random.Next(3)==0;  // ↳ Initialisiert save mit random.Next(3)==0
                    if(save&&load){v=Reload(v);loads++;}  // ↳ Führt den Zweig aus, wenn save&&load
                }  // ↳ Ende von while-Schleife
                v.Cancel();  // ↳ Ruft v.Cancel auf
                Wait(v);  // ↳ Ruft Wait mit v auf
                Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
                if(load)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls load
                Audit(v,paidIn);  // ↳ Ruft Audit auf
            }  // ↳ Ende von Zählschleife
            var all=v.Earnings(Valley.BookWindow+1);  // ↳ Initialisiert all mit v.Earnings(Valley.BookWindow+1)
            var radish=v.ProductResultOf("radish")!;  // ↳ Initialisiert radish mit v.ProductResultOf("radish")!
            decimal wages=v.Payroll.Sum(p=>p.Amount);  // ↳ Initialisiert wages mit die Summe für v.Payroll
            decimal inGoods=radish.Costs.Where(c=>c.Name==Valley.LabourPart).Sum(c=>c.Amount);  // ↳ Initialisiert inGoods mit die Summe für radish.Costs.Where(c=>c.Name==Valley…
            decimal bound=v.Books.Centres.Values.Concat(v.Books.Lots.Values).Sum(c=>c.Parts.GetValueOrDefault(Valley.LabourPart));  // ↳ Initialisiert bound mit die Summe für v.Books.Centres.Values.Concat(v.Books.Lots…
            Check(v.StaffTotals.Shifts>=10&&v.StaffTotals.Tasks>=30&&radish.Sold>=6&&radish.Sold==v.F.Stats["sold"]&&radish.Revenue==v.F.Stats["revenue"]&&  // ↳ Prüft v.StaffTotals.Shifts>=10&&v…
                inGoods>0&&bound>0&&all.Wage==0&&all.IdleLabour>0&&wages==inGoods+bound+all.IdleLabour&&radish.Lost==0&&  // ↳ Verknüpft die Teilausdrücke mit >
                radish.Costs.Any(c=>c.Name==Valley.FeedPart)&&all.CashChange==v.F.Money-900,  // ↳ Ruft radish.Costs.Any auf
                $"Zehn Tage · {v.StaffTotals.Shifts} Schichten · {v.StaffTotals.Tasks} Arbeiten · {radish.Sold} verkauft · Löhne {wages} · in der Ware {inGoods} · gebunden {bound} · Leerlauf {all.IdleLabour}");  // ↳ Übergibt $"Zehn Tage · {v.StaffTotals.Shifts}…
            return (System.Text.Json.JsonSerializer.Serialize(v.S.Books,Data.Json)+Print(v),  // ↳ Liefert (System.Text.Json.JsonSerializer.Serialize…
                $"{v.StaffTotals.Shifts} Schichten · {v.StaffTotals.Tasks} Arbeiten · Löhne {Euro.Show(wages)} genau einmal · davon {Euro.Show(inGoods)} in verkaufter Ware, "+  // ↳ Übergibt $"{v.StaffTotals.Shifts} Schichten · {v…
                $"{Euro.Show(bound)} auf Beet und im Lager, {Euro.Show(all.IdleLabour)} ohne Zuordnung · {radish.Sold} Radieschen für {Euro.Show(radish.Revenue)} · "+  // ↳ Vervollständigt den Rückgabewert von Play
                $"Deckungsbeitrag {Euro.Show(radish.Margin,true)} · Ergebnis {Euro.Show(all.Result,true)}"+(load?$" · {loads} Zwischenstände":""));  // ↳ Vervollständigt den Rückgabewert von Play
        }  // ↳ Ende von Play
        var straight=Play(false);var loaded=Play(true);  // ↳ Initialisiert straight mit Play(false)
        Check(straight.Books==loaded.Books,"Zwischenladen verändert das Betriebsbuch mit Angestellten");  // ↳ Prüft „Zwischenladen verändert das Betriebsbuch mit Angestellten“
        Console.WriteLine("OK KOSTENRECHNUNG ZEHN TAGE · "+loaded.Facts+" · Bilanz nach jedem Abschnitt ohne Differenz · Buch mit und ohne Laden gleich");  // ↳ Gibt "OK KOSTENRECHNUNG ZEHN TAGE · "… aus
    }  // ↳ Ende von StaffDays

    // Fees and cooling power follow the goods. Spoilage shows what the lost piece had cost.
    static void Storage(){  // ↳ Definiert die Aktion Storage
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=600;  // ↳ Setzt v.F.Money auf 600
        const decimal paidIn=568;  // ↳ Initialisiert paidIn mit 568
        var lake=v.S.Sites.Single(b=>b.Kind=="lake");  // ↳ Initialisiert lake mit den eindeutigen Treffer aus v.S.Sites
        Do(v.Build("shed",new(4,3)));  // ↳ Ruft Do auf
        int room=v.At(new(4,3))!.Id;  // ↳ Initialisiert room mit v.At(new(4,3))!.Id
        Do(v.Install(room));  // ↳ Ruft Do mit v.Install(room) auf
        Do(v.ConfigureCold(room,2,200));  // ↳ Ruft Do auf
        Do(v.BuyRod());  // ↳ Ruft Do mit v.BuyRod() auf
        Work(v,v.Fish(v.PreviewFishing(lake.Id,"fish_catch","carp")));  // ↳ Ruft Work auf
        Work(v,v.Fish(v.PreviewFishing(lake.Id,"fish_catch","tench")));  // ↳ Ruft Work auf
        var carp=v.S.Lots.Single(l=>l.K=="carp");  // ↳ Initialisiert carp mit den eindeutigen Treffer aus v.S.Lots
        var tench=v.S.Lots.Single(l=>l.K=="tench");  // ↳ Initialisiert tench mit den eindeutigen Treffer aus v.S.Lots
        decimal ticket=Fishery.Bait+Fishery.Permit;  // ↳ Initialisiert ticket mit Fishery.Bait+Fishery.Permit
        Check(v.CostOf(carp)==ticket&&v.CostOf(tench)==Fishery.Bait&&v.Balance().Goods==ticket+Fishery.Bait&&  // ↳ Prüft „Tageskarte und Köder liegen auf dem Fang“
            v.Earnings(1).Running.All(x=>x.Name!="Angeln"),"Tageskarte und Köder liegen auf dem Fang");  // ↳ Ruft All mit x=>x.Name!="Angeln" auf
        var move=v.PlanFreight(new(0,room,1,Lot:carp.Id));  // ↳ Initialisiert move mit v.PlanFreight(new(0,room,1,Lot:carp.Id))
        Check(move.CanStart,move.Reason);  // ↳ Prüft move.CanStart
        Work(v,v.Send(move));  // ↳ Ruft Work auf
        Check(v.CostOf(v.S.Lots.Single(l=>l.K=="carp"))==ticket&&v.SaleNotes().Count==0,"Umlagerung ist kein Verkauf");  // ↳ Prüft „Umlagerung ist kein Verkauf“
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        for(int night=0;night<2;night++){  // ↳ Wiederholt den Schritt, solange night<2
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            Audit(v,paidIn);  // ↳ Ruft Audit auf
        }  // ↳ Ende von Zählschleife
        carp=v.S.Lots.Single();  // ↳ Setzt carp auf den eindeutigen Treffer aus v.S.Lots
        var lost=v.ProductResultOf("tench")!;  // ↳ Initialisiert lost mit v.ProductResultOf("tench")!
        Check(carp.K=="carp"&&lost is {Lost:1,Sold:0,Stored:0}&&lost.Loss==Fishery.Bait&&  // ↳ Prüft „Verderb im Hoflager“
            v.ExplainProduct("tench").Any(x=>x.Contains("Verdorben")),"Verderb im Hoflager");  // ↳ Ruft Any auf
        decimal chill=v.CostOf(carp)-ticket;  // ↳ Initialisiert chill mit v.CostOf(carp)-ticket
        var days=v.Earnings(3);  // ↳ Initialisiert days mit v.Earnings(3)
        Check(chill>0&&days.Running.All(x=>x.Name!="Kühlstrom")&&days.Losses==Fishery.Bait,"Kühlstrom liegt auf der gekühlten Ware");  // ↳ Prüft „Kühlstrom liegt auf der gekühlten Ware“
        var round=v.PlanFreight(new(room,-1,1));  // ↳ Initialisiert round mit v.PlanFreight(new(room,-1,1))
        Check(round.CanStart,round.Reason);  // ↳ Prüft round.CanStart
        Work(v,v.Send(round));  // ↳ Ruft Work auf
        var sold=v.ProductResultOf("carp",1)!;  // ↳ Initialisiert sold mit v.ProductResultOf("carp",1)!
        Check(sold.Sold==1&&sold.Revenue==round.Value&&sold.Cost==ticket+chill&&  // ↳ Prüft „Verkauf aus dem Kühllager“
            sold.Costs.Contains(new AmountLine(Valley.FeePart,ticket))&&sold.Costs.Contains(new AmountLine(Valley.CoolingPart,chill))&&  // ↳ Sucht new AmountLine(Valley.FeePart… in sold.Costs
            v.SaleNotes("carp").Single() is {Via:"Dorfrunde"} note&&note.Cost==ticket+chill,"Verkauf aus dem Kühllager");  // ↳ Ruft Single auf
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Console.WriteLine($"OK KOSTENRECHNUNG LAGER · Karpfen trägt Tageskarte {Euro.Show(ticket)} und Kühlstrom {Euro.Show(chill)} · ungekühlte Schleie verdirbt mit {Euro.Show(Fishery.Bait)} · Umlagerung ohne Beleg · Dorfrunde {Euro.Show(round.Value)}");  // ↳ Gibt $"OK KOSTENRECHNUNG LAGER ·… aus
    }  // ↳ Ende von Storage

    // The kitchen folds ingredients, cooking cost and the jar into the product.
    static void Kitchen(){  // ↳ Definiert die Aktion Kitchen
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=600;  // ↳ Setzt v.F.Money auf 600
        const decimal paidIn=568;  // ↳ Initialisiert paidIn mit 568
        var lake=v.S.Sites.Single(b=>b.Kind=="lake");  // ↳ Initialisiert lake mit den eindeutigen Treffer aus v.S.Sites
        var goods=Valley.Content.Goods;  // ↳ Initialisiert goods mit Valley.Content.Goods
        Do(v.Build("kitchen",new(4,1)));  // ↳ Ruft Do auf
        int k=v.S.Workshops.Single().Id;  // ↳ Initialisiert k mit v.S.Workshops.Single().Id
        Do(v.BuyRod());  // ↳ Ruft Do mit v.BuyRod() auf
        Work(v,v.Fish(v.PreviewFishing(lake.Id,"fish_catch","carp")));  // ↳ Ruft Work auf
        var carp=v.S.Lots.Single();  // ↳ Initialisiert carp mit den eindeutigen Treffer aus v.S.Lots
        decimal ticket=Fishery.Bait+Fishery.Permit,fuel=goods["broth"].Cost;  // ↳ Legt ticket, fuel vom Typ decimal an
        Work(v,v.Prepare(k,"broth",carp.Q));  // ↳ Ruft Work auf
        Check(v.S.Lots.Count==0&&v.Balance() is {Goods:0} cooking&&cooking.Growing==ticket+fuel&&  // ↳ Prüft „Fang und Herd liegen auf dem Kochgang“
            v.GrowingCosts().Single()==new AmountLine(goods["broth"].Name,ticket+fuel)&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.Earnings(1).Running.All(x=>x.Name!="Verarbeitung"),"Fang und Herd liegen auf dem Kochgang");  // ↳ Ruft All auf
        // A recipe with a container. Two are bought, one is used.
        string preserve=goods.First(x=>Valley.Content.Recipe(x.Key)&&x.Value.RequiresContainer).Key;  // ↳ Initialisiert preserve mit goods.First(x=>Valley.Content.Recipe(x.Key…
        string pack=Valley.Library.Recipes[preserve].Pack;  // ↳ Initialisiert pack mit Valley.Library.Recipes[preserve].Pack
        decimal jars=Valley.PackQuote(pack,2);  // ↳ Initialisiert jars mit Valley.PackQuote(pack,2)
        Do(v.BuyPacks(pack,2));  // ↳ Ruft Do mit v.BuyPacks(pack,2) auf
        Check(v.Books.Inputs[pack]==jars&&v.Earnings(1).Running.All(x=>x.Name!="Gebinde"),"Gebinde sind Vorrat");  // ↳ Prüft „Gebinde sind Vorrat“
        var jam=goods[preserve];  // ↳ Initialisiert jam mit goods[preserve]
        for(int i=0;i<jam.Count;i++){  // ↳ Wiederholt den Schritt, solange i<jam.Count
            v.F.House[jam.Input][1]++;  // ↳ Erhöht v.F.House[jam.Input][1] um eins
            v.S.Lots.Add(new(v.F.Next++,jam.Input,1,1,v.F.Day,v.F.Day+Valley.ShelfLife(jam.Input)-1));  // ↳ Ergänzt new(v.F.Next++,jam.Input,1,1,v.F… in v.S.Lots
        }  // ↳ Ende von Zählschleife
        Work(v,v.Prepare(k,preserve,1));  // ↳ Ruft Work auf
        int pot=v.F.Kitchen.Single(b=>b.K==preserve).Id;  // ↳ Initialisiert pot mit v.F.Kitchen.Single(b=>b.K==preserve).Id
        decimal jar=Euro.Round(jars/2);  // ↳ Initialisiert jar mit den gerundeten Wert aus (jars/2)
        Check(v.Books.Centres[pot].Parts.Count==2&&v.Books.Centres[pot].Parts[Valley.ProcessPart]==jam.Cost&&  // ↳ Prüft „zugekaufte Zutat ohne Kosten, Herd und Glas mit Kosten“
            v.Books.Centres[pot].Parts[Valley.PackPart]==jar&&v.Books.Inputs[pack]==jars-jar,"zugekaufte Zutat ohne Kosten, Herd und Glas mit Kosten");  // ↳ Verknüpft die Teilausdrücke mit ==
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        Work(v,v.FetchJar(k,v.F.Kitchen.Single(b=>b.K=="broth").Id));  // ↳ Ruft Work auf
        var glass=v.S.Lots.Single();  // ↳ Initialisiert glass mit den eindeutigen Treffer aus v.S.Lots
        Check(glass.K=="broth"&&v.CostOf(glass)==ticket+fuel&&v.GrowingCosts().Count==1,"Glas trägt Zutaten und Verarbeitung");  // ↳ Prüft „Glas trägt Zutaten und Verarbeitung“
        decimal price=Sell(v,glass);  // ↳ Initialisiert price mit Sell(v,glass)
        var r=v.ProductResultOf("broth",1)!;  // ↳ Initialisiert r mit v.ProductResultOf("broth",1)!
        Check(r.Costs.Length==2&&r.Costs.Contains(new AmountLine(Valley.InputPart,ticket))&&  // ↳ Prüft „Deckungsbeitrag des Karpfenfonds“
            r.Costs.Contains(new AmountLine(Valley.ProcessPart,fuel))&&r.Margin==price-ticket-fuel&&  // ↳ Sucht new AmountLine(Valley… in r.Costs
            v.ProductResultOf("carp") is null or {Sold:0,Loss:0},"Deckungsbeitrag des Karpfenfonds");  // ↳ Ruft v.ProductResultOf mit "carp" auf
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Console.WriteLine($"OK KOSTENRECHNUNG KÜCHE · Karpfenfond: Zutaten {Euro.Show(ticket)} + Verarbeitung {Euro.Show(fuel)} · Erlös {Euro.Show(price)} · Deckungsbeitrag {Euro.Show(r.Margin,true)} · {jam.Name} bindet Herd {Euro.Show(jam.Cost)} und Gebinde {Euro.Show(jar)}");  // ↳ Gibt $"OK KOSTENRECHNUNG KÜCHE ·… aus
    }  // ↳ Ende von Kitchen

    // Feed becomes the cost of the egg. The hen is an asset, the coop a building.
    static void Eggs(){  // ↳ Definiert die Aktion Eggs
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=400;  // ↳ Setzt v.F.Money auf 400
        const decimal paidIn=368;  // ↳ Initialisiert paidIn mit 368
        Do(v.Build("coop",new(4,1)));  // ↳ Ruft Do auf
        int coop=v.S.Flocks.Single().Id;  // ↳ Initialisiert coop mit v.S.Flocks.Single().Id
        Work(v,v.Poultry(coop,"hen"));  // ↳ Ruft Work auf
        decimal wheat=v.Game.Cost("wheat"),start=v.Balance().Supplies;  // ↳ Legt wheat, start vom Typ decimal an
        Do(v.Game.Buy("wheat"));  // ↳ Ruft Do mit v.Game.Buy("wheat") auf
        Check(v.Balance().Supplies==start+wheat&&v.Earnings(1).Running.Length==0,"Futterkauf ist Vorrat");  // ↳ Prüft „Futterkauf ist Vorrat“
        Work(v,v.Poultry(coop,"feed"));  // ↳ Ruft Work auf
        Work(v,v.Poultry(coop,"water"));  // ↳ Ruft Work auf
        Check(v.Balance().Supplies==start&&v.GrowingCosts().Single()==new AmountLine(Valley.Content.Goods["egg"].Name,wheat),"Futter liegt auf dem Stall");  // ↳ Prüft „Futter liegt auf dem Stall“
        var cards=v.AssetRegister();  // ↳ Initialisiert cards mit v.AssetRegister()
        Check(cards.Count==2&&cards.Single(a=>a.Kind=="tier").Cost==Flock.HenPrice&&  // ↳ Prüft „Stall und Huhn sind Anlagen“
            cards.Single(a=>a.Kind=="bau") is {} house&&house.Cost==Spec.All["coop"].Price&&house.Site==coop,"Stall und Huhn sind Anlagen");  // ↳ Ruft cards.Single mit a=>a.Kind=="bau" auf
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        Work(v,v.Poultry(coop,"collect"));  // ↳ Ruft Work auf
        var egg=v.S.Lots.Single();  // ↳ Initialisiert egg mit den eindeutigen Treffer aus v.S.Lots
        Check(egg.K=="egg"&&v.CostOf(egg)==wheat&&v.GrowingCosts().Count==0,"Ei trägt das Futter");  // ↳ Prüft „Ei trägt das Futter“
        decimal price=Sell(v,egg);  // ↳ Initialisiert price mit Sell(v,egg)
        var r=v.ProductResultOf("egg",1)!;  // ↳ Initialisiert r mit v.ProductResultOf("egg",1)!
        Check(r.Costs.Single()==new AmountLine(Valley.FodderPart,wheat)&&r.Margin==price-wheat,"Deckungsbeitrag des Eis");  // ↳ Prüft „Deckungsbeitrag des Eis“
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Console.WriteLine($"OK KOSTENRECHNUNG STALL · Futter {Euro.Show(wheat)} wird zum Ei · Erlös {Euro.Show(price)} · Deckungsbeitrag {Euro.Show(r.Margin,true)} · Huhn {Euro.Show(Flock.HenPrice)} und Stall {Euro.Show(Spec.All["coop"].Price)} als Anlage");  // ↳ Gibt $"OK KOSTENRECHNUNG STALL ·… aus
    }  // ↳ Ende von Eggs

    // Verkauft aus einer Charge so viel am Dorfmarkt, wie ein Haushalt auf einmal bezahlt, höchstens sechs Stück.
    static Trade SellSome(Valley v,Lot lot){  // ↳ Für Waren in größeren Chargen wie Honig und Käse.
        for(int n=Math.Min(lot.N,6);n>0;n--)  // ↳ Von der größten Portion abwärts.
            if(v.Offer(v.Market.Id,lot.K,lot.Q,n) is {} t){Work(v,v.Ship(t));return t;}  // ↳ Erstes bezahlbares Angebot mit Weg.
        throw new InvalidOperationException("Betriebsrechnung · kein Käufer für "+lot.K);  // ↳ Ohne Käufer keine Probe.
    }  // ↳ Ende von SellSome

    // Paket 10 · Imkerei (BP-052.01): Das Winterfutter liegt auf dem Stand, bis der nächste Honig es trägt. Gläser gehören
    // zur Charge ihrer Ernte, Dochte zu den Kerzen ihres Gangs. Ein abgegebenes Volk lässt sein Futter als Verlust des Honigs
    // zurück. Bis dahin waren Futter, Gläser und Dochte laufender Aufwand des Tages, der Honig stand ohne Kosten im Buch.
    static void Honey(){  // ↳ Ein Volk vom Kauf bis zur Abgabe.
        var v=Valley.Create(263);decimal paidIn=1000-v.F.Money;v.F.Money=1000;  // ↳ Geld für Stand, Volk, Futter, Gläser und Dochte, eingelegt ohne Buchung.
        int id=0;  // ↳ Nummer des Bienenstands.
        foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Feste Suchordnung wie die Imkereiprobe.
            if(v.Build("hive",c).Ok){id=v.At(c)!.Id;break;}  // ↳ Der erste Platz, den der Bau annimmt.
        Check(id>0,"Platz für den Bienenstand");  // ↳ Ohne Stand keine Probe.
        Work(v,v.Beekeeping(id,"bee_buy"));Work(v,v.Beekeeping(id,"bee_feed"));Do(v.BuyBarrow());  // ↳ Volk einsetzen, eine Gabe Zuckerlösung und die Schubkarre für eine volle Ernte.
        decimal feed=Apiary.FeedPrice;string honey=Valley.Content.Goods["honig"].Name;  // ↳ Preis einer Gabe und Name im Buch.
        Check(v.GrowingCosts().SingleOrDefault()==new AmountLine(honey,feed)&&v.Earnings(1).Running.All(x=>x.Name!="Bienenfutter"),"Futter liegt auf dem Stand");  // ↳ Bestand statt Tagesaufwand.
        Audit(v,paidIn);v=Reload(v);  // ↳ Buch und Kassenbrücke auch nach dem Laden.
        Do(v.Finish());  // ↳ Eine Nacht mit gefüttertem Volk.
        Check(v.GrowingCosts().SingleOrDefault()==new AmountLine(honey,feed),"Futter bleibt über Nacht auf dem Volk");  // ↳ Ein lebendes Volk hält seine Kostenstelle.
        var h=v.Colony(id)!;h.Bees=30000;h.Stores=Apiary.StoreTarget;h.Honey=Apiary.SuperLimit;v.S.Apiary!.Wax=6*Apiary.PlateGrams;  // ↳ Voller Honigraum und Wachsrest für Platten, ein gültiger Spielstand wie in der Kerzenprobe.
        var plan=v.PreviewBees(id,"bee_harvest");  // ↳ Gläser und Platten der Ernte.
        Work(v,v.Beekeeping(id,"bee_harvest"));  // ↳ Ernte mit Heimweg.
        var jars=v.S.Lots.Single(l=>l.K=="honig");var wax=v.S.Lots.Single(l=>l.K=="wachs");  // ↳ Honig und Wachsplatten dieser Ernte.
        Check(plan.Ok&&plan.Units>6&&plan.Cost>0&&v.CostOf(jars)==feed+plan.Cost&&v.CostOf(wax)==0&&v.GrowingCosts().Count==0,$"Honig trägt Futter und Gläser · {v.CostOf(jars)} statt {feed+plan.Cost}");  // ↳ Wachs bleibt Nebenerzeugnis ohne Kosten.
        Check(v.Earnings(1).Running.All(x=>x.Name is not ("Bienenfutter" or "Imkereibedarf")),"Kein Tagesaufwand der Imkerei");  // ↳ Futter und Gläser stehen im Bestand.
        var cast=v.PreviewBees(id,"bee_candle");  // ↳ Dochte des ersten Kerzengangs.
        Work(v,v.Beekeeping(id,"bee_candle"));  // ↳ Kerzen ziehen mit Heimweg.
        var candles=v.S.Lots.Single(l=>l.K=="kerze");  // ↳ Die neue Kerzencharge.
        Check(cast.Ok&&cast.Cost>0&&v.CostOf(candles)==cast.Cost&&v.Earnings(1).Running.All(x=>x.Name!="Imkereibedarf"),"Kerzen tragen ihre Dochte");  // ↳ Das Wachs kostet nichts.
        Audit(v,paidIn);v=Reload(v);  // ↳ Neue Chargen mit Kosten gültig gespeichert.
        jars=v.S.Lots.Single(l=>l.K=="honig");decimal all=v.CostOf(jars);  // ↳ Herstellkosten der ganzen Ernte.
        var sale=SellSome(v,jars);  // ↳ Ein Teil der Gläser am Dorfmarkt.
        var r=v.ProductResultOf("honig",1)!;decimal left=v.S.Lots.Where(l=>l.K=="honig").Sum(v.CostOf);  // ↳ Verkauf und Rest im Lager.
        Check(r.Sold==sale.Units&&r.Revenue==sale.Price&&r.Cost+left==all&&r.Costs.Select(x=>x.Name).Order(StringComparer.Ordinal).SequenceEqual(new[]{Valley.FodderPart,Valley.PackPart}.Order(StringComparer.Ordinal))&&  // ↳ Futter und Gebinde anteilig im Wareneinsatz.
            r.Margin==sale.Price-r.Cost,$"Deckungsbeitrag des Honigs · {r.Cost} + {left} statt {all}");  // ↳ Erlös minus Wareneinsatz.
        Do(v.Finish());h=v.Colony(id)!;h.Stores=Apiary.StartStores;h.Honey=0;  // ↳ Am nächsten Tag mit knappem Vorrat und leerem Honigraum, ein gültiger Spielstand.
        Work(v,v.Beekeeping(id,"bee_feed"));  // ↳ Eine zweite Gabe vor der Abgabe.
        decimal lost=v.ProductResultOf("honig",1)?.Loss??0;  // ↳ Verlust des Honigs vor der Abgabe.
        Work(v,v.Beekeeping(id,"bee_give"));  // ↳ Das Volk geht an den Imkerverein.
        Check(v.ProductResultOf("honig",1)!.Loss==lost+feed&&v.GrowingCosts().Count==0&&!v.Books.Centres.ContainsKey(id),"Abgabe lässt das Futter als Verlust zurück");  // ↳ Sofort, ein neues Volk beginnt ohne fremde Kosten.
        Work(v,v.Beekeeping(id,"bee_buy"));  // ↳ Neues Volk am selben Tag.
        Check(!v.Books.Centres.ContainsKey(id),"Neues Volk ohne fremde Kosten");  // ↳ Keine Kosten des alten Volks.
        Audit(v,paidIn);v=Reload(v);  // ↳ Buch nach Verkauf, Abgabe und Neukauf gültig.
        Console.WriteLine($"OK KOSTENRECHNUNG BIENENSTAND · Futter {Euro.Show(feed)} und {plan.Units} Gläser {Euro.Show(plan.Cost)} im Honig · {plan.Plates} Wachsplatten ohne Kosten · Dochte {Euro.Show(cast.Cost)} in {cast.Units} Kerzen · {sale.Units} von {plan.Units} Gläsern verkauft für {Euro.Show(sale.Price)}, Deckungsbeitrag {Euro.Show(r.Margin,true)} · Abgabe mit Futter als Verlust");  // ↳ Ergebniszeile.
    }  // ↳ Ende von Honey

    // Paket 10 · Weidetiere (BP-052.02, BP-054.01): Gekauftes Heu ist Vorrat, bis eine Gruppe es frisst. Dann liegt es nach
    // Futterbedarf auf den Tieren und geht mit der Schur in die Wolle und mit dem Melken in die Milch. Garn, Käse und Joghurt
    // übernehmen den Anteil ihrer Wolle oder Milch, Käse und Joghurt dazu Lab und Salz oder Kultur und Gläser. Ein abgegebenes
    // Tier lässt sein Heu als Verlust zurück. Bis dahin war Heu laufender Aufwand und Wolle wie Milch standen ohne Kosten im Buch.
    static void Herd(){  // ↳ Ein voll belegter Offenstall vom Heukauf bis zum verkauften Käse.
        var v=Valley.Create(783);decimal paidIn=2000-v.F.Money;v.F.Money=2000;  // ↳ Geld für Stall, Tiere und Heu, eingelegt ohne Buchung.
        foreach(var c in new Cell[]{new(-8,6),new(-8,-7),new(6,7),new(7,-7),new(-6,8),new(5,8)})if(v.Build(Pasture.Kind,c).Ok)break;  // ↳ Dieselben Plätze wie die Weidetierprobe.
        int id=v.S.Sites.Single(b=>b.Kind==Pasture.Kind).Id;  // ↳ Der Offenstall.
        foreach(string kind in new[]{"schaf","schaf","ziege","ziege"})Work(v,v.Herding(id,"pas_buy",kind));  // ↳ Volle Belegung wie in der Weideprobe.
        Work(v,v.Herding(id,"pas_hay","",0,4));decimal bales=4*Pasture.BalePrice;  // ↳ Vier Ballen auf den Heuboden.
        Check(v.SupplyCosts().SingleOrDefault(x=>x.Name=="Heu")?.Amount==bales&&v.GrowingCosts().Count==0&&v.Earnings(1).Running.All(x=>x.Name!="Heu"),"Heu ist Vorrat");  // ↳ Wie Hühnerfutter nach dem Kauf.
        Audit(v,paidIn);  // ↳ Bilanz mit Heu im Vorrat.
        void Tend(){  // ↳ Tränke füllen, pflegen und ausmisten wie ein aufmerksamer Spieler.
            var herd=v.HerdAt(id)!;  // ↳ Tiergruppe des Stalls.
            for(int i=0;i<3&&herd.Missing>0&&v.PreviewHerding(id,"pas_water").Problem=="";i++)Work(v,v.Herding(id,"pas_water"));  // ↳ Bis zu drei Kannen.
            if(!herd.Cared)Work(v,v.Herding(id,"pas_care"));  // ↳ Einmal am Tag pflegen.
            if(herd.Dung>=Pasture.MuckMin&&v.PreviewHerding(id,"pas_muck").Problem=="")Work(v,v.Herding(id,"pas_muck"));  // ↳ Saubere Einstreu.
            Do(v.Finish());  // ↳ Die Nacht versorgt die Tiere.
        }  // ↳ Ende von Tend
        decimal value=0,growing=0;int before=0,fed=0,nights=0;  // ↳ Vorrat, Kostenstellen und gekauftes Heu vor der letzten Nacht.
        while(v.HerdAt(id)!.Animals.Any(a=>!v.Books.Centres.ContainsKey(a.Id))){  // ↳ Erst die Weide, dann frisst die Gruppe Heu, bis jedes Tier einen Anteil trägt.
            Check(v.S.Pasture!.Purchased>0&&++nights<60,"Jedes Tier trägt Heu, bevor der Vorrat endet");  // ↳ Ohne Kostenstelle je Tier liefe die Schleife bis zum Hungertod der Gruppe, zugleich Schutz vor einer Endlosschleife.
            value=v.Books.Inputs.GetValueOrDefault(Pasture.HayKey);before=v.S.Pasture!.Purchased;growing=v.Balance().Growing;  // ↳ Stand vor der Nacht.
            Tend();fed=v.HerdAt(id)!.Fed;  // ↳ Heu dieser Nacht in Gramm.
        }  // ↳ Ende der Nächte.
        var animals=v.HerdAt(id)!.Animals;decimal eaten=value-v.Books.Inputs.GetValueOrDefault(Pasture.HayKey),hay=bales-v.Books.Inputs.GetValueOrDefault(Pasture.HayKey);  // ↳ Buchwert des Heus der letzten Nacht und aller Nächte.
        Check(fed>0&&eaten==Euro.Round(value*fed/before)&&v.Balance().Growing-growing==eaten,$"Gefressenes Heu wandert auf die Tiere · {eaten} bei {fed} von {before} g");  // ↳ Anteil nach Gramm, nichts geht verloren.
        Check(animals.All(a=>v.Books.Centres.GetValueOrDefault(a.Id)?.K==a.Profile.Product)&&animals.Sum(a=>v.Books.Centres.GetValueOrDefault(a.Id)?.Value??0)==hay&&v.Balance().Growing==hay,"Kostenstelle je Tier");  // ↳ Schafe zur Wolle, Ziegen zur Milch.
        Audit(v,paidIn);v=Reload(v);  // ↳ Kostenstellen der Tiere gültig gespeichert.
        for(int i=0;i<3;i++)Tend();  // ↳ Drei weitere Heunächte.
        var goat=v.HerdAt(id)!.Animals.First(a=>a.Kind=="ziege");decimal gone=v.Books.Centres.GetValueOrDefault(goat.Id)?.Value??0;  // ↳ Heu auf der Ziege, die abgegeben wird.
        Work(v,v.Herding(id,"pas_give",goat.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)));Tend();  // ↳ Abgabe an einen Nachbarhof, die Nacht schließt das Buch.
        Check(gone>0&&!v.Books.Centres.ContainsKey(goat.Id)&&v.ProductResultOf("milch",2)?.Loss==gone,$"Abgabe lässt das Heu als Verlust der Milch zurück · {gone}");  // ↳ Wie ein abgeräumtes Beet in der Nacht.
        while(v.HerdAt(id)!.Animals.All(a=>a.Kind!="schaf"||a.Wool<Pasture.ShearMin)||v.HerdAt(id)!.Animals.Any(a=>a.Kind=="ziege"&&a.Udder<3*Pasture.MilkUnit))Tend();  // ↳ Bis ein Vlies voll ist und drei Liter im Euter stehen.
        animals=v.HerdAt(id)!.Animals;  // ↳ Die drei übrigen Tiere.
        var centres=animals.ToDictionary(a=>a.Id,a=>v.Books.Centres.GetValueOrDefault(a.Id)?.Value??0);var yields=animals.ToDictionary(a=>a.Id,a=>a.Wool+a.Udder);  // ↳ Kosten, Vlies und Euter je Tier.
        Work(v,v.Herding(id,"pas_shear"));Work(v,v.Herding(id,"pas_milk"));  // ↳ Schur und Melken am selben Tag.
        var wool=v.S.Lots.Single(l=>l.K=="wolle");var milk=v.S.Lots.Single(l=>l.K=="milch");  // ↳ Die neuen Chargen.
        decimal shorn=animals.Where(a=>a.Kind=="schaf"&&yields[a.Id]>a.Wool).Sum(a=>centres[a.Id]),milked=animals.Where(a=>a.Kind=="ziege"&&yields[a.Id]>a.Udder).Sum(a=>centres[a.Id]);  // ↳ Kosten der geschorenen Schafe und der gemolkenen Ziege.
        Check(shorn>0&&milked>0&&v.CostOf(wool)==shorn&&v.CostOf(milk)==milked,$"Heu in Wolle und Milch · {v.CostOf(wool)} und {v.CostOf(milk)} statt {shorn} und {milked}");  // ↳ Jedes Tier gibt seine Kostenstelle ab.
        Check(animals.All(a=>yields[a.Id]>a.Wool+a.Udder!=v.Books.Centres.ContainsKey(a.Id)),"Nur abgebende Tiere leeren ihre Kostenstelle");  // ↳ Ein Schaf mit halbem Vlies behält sein Heu.
        decimal woolCost=v.CostOf(wool),milkCost=v.CostOf(milk);int litres=milk.N;  // ↳ Ausgangswerte der Verarbeitung.
        Check(litres>=3,"Drei Liter Milch für Käse und Joghurt");  // ↳ Zwei Liter Käse, ein Liter Joghurt.
        Work(v,v.Herding(v.Home.Id,"pas_spin","",wool.Q,1));  // ↳ Eine Portion Wolle zu Garn.
        var yarn=v.S.Lots.Single(l=>l.K=="garn");  // ↳ Das Garn.
        Check(v.CostOf(yarn)==Euro.Round(woolCost/wool.N)&&v.S.Lots.Where(l=>l.K=="wolle").Sum(v.CostOf)==woolCost-v.CostOf(yarn),"Garn übernimmt seine Wolle");  // ↳ Anteil einer Portion.
        Work(v,v.Herding(v.Home.Id,"pas_cheese","",milk.Q,1));  // ↳ Ein Frischkäse aus zwei Litern.
        var cheese=v.S.Lots.Single(l=>l.K=="kaese");decimal curd=Euro.Round(milkCost*Pasture.MilkPerCheese/litres);  // ↳ Käse und sein Milchanteil.
        Check(v.CostOf(cheese)==curd+Pasture.CheeseCost,$"Käse trägt Milch, Lab und Salz · {v.CostOf(cheese)} statt {curd+Pasture.CheeseCost}");  // ↳ Wie Zutaten und Verarbeitung am Herd.
        Work(v,v.Herding(v.Home.Id,"pas_yogurt","",milk.Q,1));  // ↳ Ein Liter zu zwei Gläsern Joghurt.
        decimal cup=Euro.Round((milkCost-curd)/(litres-Pasture.MilkPerCheese));  // ↳ Ein Liter der übrigen Milch.
        Check(v.S.Lots.Where(l=>l.K=="joghurt").Sum(v.CostOf)==cup+Pasture.JarsPerLitre*Pasture.YogurtCost&&v.Earnings(1).Running.All(x=>x.Name is not ("Heu" or "Verarbeitung")),"Joghurt trägt Milch, Kultur und Gläser");  // ↳ Kein Tagesaufwand mehr.
        Audit(v,paidIn);v=Reload(v);  // ↳ Verarbeitete Chargen gültig gespeichert.
        cheese=v.S.Lots.Single(l=>l.K=="kaese");decimal made=v.CostOf(cheese);var sale=SellSome(v,cheese);  // ↳ Den Käse verkaufen.
        var r=v.ProductResultOf("kaese",1)!;  // ↳ Produktzeile des Käses.
        Check(r.Costs.Single(x=>x.Name==Valley.InputPart).Amount==curd&&r.Costs.Single(x=>x.Name==Valley.ProcessPart).Amount==Pasture.CheeseCost&&r.Cost==made&&r.Margin==sale.Price-made,"Deckungsbeitrag des Käses");  // ↳ Milch als Zutat, Lab und Salz als Verarbeitung.
        Audit(v,paidIn);v=Reload(v);  // ↳ Buch nach dem Verkauf gültig.
        Console.WriteLine($"OK KOSTENRECHNUNG OFFENSTALL · {Euro.Show(bales)} Heu im Vorrat · nach {nights} Nächten erstes Heu für {Euro.Show(hay)} auf allen vier Tieren · Abgabe einer Ziege mit {Euro.Show(gone)} Heu als Verlust der Milch · Wolle {Euro.Show(woolCost)}, Milch {Euro.Show(milkCost)} · Garn, Käse {Euro.Show(made)} und Joghurt mit Zutat und Verarbeitung · Käse verkauft für {Euro.Show(sale.Price)}, Deckungsbeitrag {Euro.Show(r.Margin,true)}");  // ↳ Ergebniszeile.
    }  // ↳ Ende von Herd

    // From purchase to balance sheet on an honest farm with 32 €: seed with discount, compost from the
    // garden centre, a loan, three beds, Mira's shift, one night in store and the sale by hand.
    static void Cycle(){  // ↳ Definiert die Aktion Cycle
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var goods=Valley.Content.Goods;  // ↳ Initialisiert goods mit Valley.Content.Goods
        Do(v.SetMoneyRules(new(CreditRisk.Normal,true,false)));  // ↳ Ruft Do auf
        Do(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,20,2)));  // ↳ Ruft Do auf
        var funded=v.Balance();  // ↳ Initialisiert funded mit v.Balance()
        Check(funded is {Debt:20,Cash:52,Unexplained:0,Earned:0}&&v.Earnings(1) is {Funding:20,Result:0,CashChange:20},"Kredit ist Geld und Schuld, kein Ertrag");  // ↳ Prüft „Kredit ist Geld und Schuld, kein Ertrag“
        var empty=funded with{Cash=0,Supplies=0,Debt=0,Opening=0};  // ↳ Stellt eine Bilanz ohne Vermögen oder Schulden gegenüber.
        var deficit=empty with{Cash=8,Debt=10,Earned=-2};  // ↳ Auch bei echter Unterdeckung bleibt die Bezugsgröße positiv.
        Check(empty.EquityPercent==null&&deficit.EquityPercent==-25&&  // ↳ Keine Division durch null und keine Begrenzung auf positive Quoten.
            funded.Total==82&&funded.Equity==62&&funded.EquityPercent==6200m/82m&&  // ↳ Die reguläre Kreditaufnahme verändert die Finanzierungsanteile.
            Reload(v).Balance().EquityPercent==funded.EquityPercent,"Eigenkapitalquote nach Auszahlung und Laden");  // ↳ Der Spielstand benötigt kein zusätzliches Feld.
        Console.WriteLine("OK EIGENKAPITALQUOTE · 62 € von 82 € nach Kredit und Laden · Unterdeckung −25 % · ohne Vermögen nicht berechenbar");  // ↳ Bestätigt die drei Rechenfälle.
        decimal five=v.Game.PurchasePrice("radish",5);  // ↳ Initialisiert five mit v.Game.PurchasePrice("radish",5)
        Do(v.Buy("radish",5));  // ↳ Ruft Do mit v.Buy("radish",5) auf
        var q=v.QuoteBasket([new("compost",1)]);  // ↳ Initialisiert q mit v.QuoteBasket([new("compost",1)])
        Do(v.Checkout(q));  // ↳ Ruft Do mit v.Checkout(q) auf
        Work(v,v.CollectGoods());  // ↳ Ruft Work auf
        Audit(v);  // ↳ Ruft Audit mit v auf
        Cell[] beds=[new(0,0),new(-2,0),new(-4,0)];  // ↳ Initialisiert beds mit [new(0,0),new(-2,0),new(-4,0)]
        foreach(var p in beds)Sow(v,p);  // ↳ Verarbeitet jedes p aus beds
        Work(v,v.Order("feed",beds[0]));  // ↳ Ruft Work auf
        decimal growing=v.Balance().Growing;  // ↳ Initialisiert growing mit v.Balance().Growing
        Check(growing>q.Cost&&v.Balance().Earned==0&&v.Earnings(1) is {Running.Length:0,Result:0},"Einkauf und Anbau sind noch kein Aufwand");  // ↳ Prüft „Einkauf und Anbau sind noch kein Aufwand“
        Audit(v);  // ↳ Ruft Audit mit v auf
        Ripen(ref v,beds[0],0);  // ↳ Ruft Ripen auf
        foreach(var p in beds.Skip(1))Check(v.F.Find(v.At(p)!.Id)!.Ready,"Nachbarbeet");  // ↳ Verarbeitet jedes p aus beds.Skip(1)
        var lots=beds.Select(p=>Reap(v,p)).ToArray();  // ↳ Initialisiert lots mit ein Array aus beds.Select(p=>Reap(v,p))
        Check(v.Balance() is {Growing:0} reaped&&reaped.Goods==growing&&lots.Sum(v.CostOf)==growing&&  // ↳ Prüft „gedüngtes Beet trägt den Kompost“
            v.CostOf(lots[0])>v.CostOf(lots[1]),"gedüngtes Beet trägt den Kompost");  // ↳ Verknüpft die Teilausdrücke mit >
        // Mira carries one radish to the market. Her shift makes this piece a loss.
        Do(v.Hire());  // ↳ Ruft Do mit v.Hire() auf
        decimal hired=Sell(v,lots[1],0,true);  // ↳ Initialisiert hired mit Sell(v,lots[1],0,true)
        var first=v.ProductResultOf("radish",1)!;  // ↳ Initialisiert first mit v.ProductResultOf("radish",1)!
        Check(first.Margin==hired-v.SaleNotes().First().Cost-Valley.ShiftCost&&first.Margin<0&&first.Stored==lots[0].N+lots[2].N,"Verkauf mit Schichtlohn");  // ↳ Prüft „Verkauf mit Schichtlohn“
        var waste=Reload(v);  // ↳ Lässt die übrigen Chargen in einem unabhängigen Spielstand verderben.
        int expiry=waste.S.Lots.Max(l=>l.Until);  // ↳ Wartet bis zur letzten Haltbarkeitsgrenze.
        while(waste.F.Day<=expiry)Do(waste.Finish());  // ↳ Verwendet die regulären Verlustbelege des Nachtabschlusses.
        waste=Reload(waste);  // ↳ Prüft die gebuchten Mengen nach dem Laden.
        var before=ValleyStore.Encode(waste);  // ↳ Hält den Spielstand vor der Auswertung fest.
        var mixed=waste.ProductResultOf("radish",28)!;  // ↳ Der längere Zeitraum enthält Verkauf und Verderb.
        Check(first.SpoilagePercent==0&&mixed is {Sold:1,Lost:2,SoldOrSpoiled:3,SpoilagePercent:66.7m}&&  // ↳ Prüft den gerundeten Anteil aus tatsächlich abgegangenen Stücken.
            waste.ProductResultOf("radish",1)?.SpoilagePercent==100&&before.SequenceEqual(ValleyStore.Encode(waste)),"Verderbsquote je Zeitraum ohne Buchung");  // ↳ Heute entfällt der frühere Verkauf.
        Console.WriteLine("OK VERDERBSQUOTE · 1 verkauft und 2 verdorben · 66,7 % im Zeitraum, 100 % am letzten Tag · Laden ohne Zusatzbuchung");  // ↳ Belegt die Gegenprobe mit zwei Zeiträumen.
        string loss=string.Join(" ",v.ExplainProduct("radish",1));  // ↳ Initialisiert loss mit string.Join(" ",v.ExplainProduct("radish"…
        Check(loss.Contains("bringt Verlust")&&loss.Contains("Im Lager"),"Erklärung mit Lagerbestand");  // ↳ Prüft „Erklärung mit Lagerbestand“
        Audit(v);  // ↳ Ruft Audit mit v auf
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Audit(v);  // ↳ Ruft Audit mit v auf
        // The stored radishes are sold by hand on the next day.
        decimal own=0,cost=0;  // ↳ Legt own, cost vom Typ decimal an
        foreach(var lot in v.S.Lots.OrderBy(l=>l.Id).ToArray()){  // ↳ Verarbeitet jedes lot aus v.S.Lots.OrderBy(l=>l.Id).ToArray()
            cost+=v.CostOf(lot);  // ↳ Ergänzt cost um v.CostOf(lot)
            own+=Sell(v,lot);  // ↳ Ergänzt own um Sell(v,lot)
        }  // ↳ Ende von Schleife über v.S.Lots.OrderBy(l=>l.Id)…
        var second=v.ProductResultOf("radish",1)!;  // ↳ Initialisiert second mit v.ProductResultOf("radish",1)!
        CompareSales(v,waste,first,second,mixed);  // ↳ Beide Wege stammen von derselben Radieschenernte vor dem Verkauf des Restes.
        Check(second.Margin==own-cost&&second.Margin>0&&second.Wage==0&&second.Stored==0,"Verkauf von Hand nach einer Nacht im Lager");  // ↳ Prüft „Verkauf von Hand nach einer Nacht im Lager“
        Check(string.Join(" ",v.ExplainProduct("radish",1)).Contains("bringt Gewinn"),"Erklärung des Gewinns");  // ↳ Prüft „Erklärung des Gewinns“
        var total=v.ProductResultOf("radish")!;  // ↳ Initialisiert total mit v.ProductResultOf("radish")!
        var run=v.Earnings(Valley.BookWindow+1);  // ↳ Initialisiert run mit v.Earnings(Valley.BookWindow+1)
        Check(total.Revenue==hired+own&&total.Cost==growing&&total.Wage==Valley.ShiftCost&&total.Margin==hired+own-growing-Valley.ShiftCost&&  // ↳ Prüft „Ergebnis seit Eröffnung“
            run.Revenue==total.Revenue&&run.Goods==growing&&run.Wage==Valley.ShiftCost&&run.IdleLabour==0&&run.Contribution==total.Margin&&  // ↳ Verknüpft die Teilausdrücke mit ==
            run.Result==total.Margin&&run.Funding==20,"Ergebnis seit Eröffnung");  // ↳ Verknüpft die Teilausdrücke mit ==
        var b=v.Balance();  // ↳ Initialisiert b mit v.Balance()
        Check(b.Debt==20&&b.Goods==0&&b.Growing==0&&b.Earned==total.Margin&&b.Cash==32+20-five-q.Cost-Valley.ShiftCost+hired+own&&  // ↳ Prüft „Bilanz“
            b.Equity==32+funded.Supplies+total.Margin&&b.Unexplained==0,"Bilanz");  // ↳ Verknüpft die Teilausdrücke mit ==
        Audit(v);  // ↳ Ruft Audit mit v auf
        // The first instalment is due on day 8. Interest is a cost, repayment is not.
        while(v.F.Day<9){  // ↳ Wiederholt den Block, solange v.F.Day<9
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            Audit(v);  // ↳ Ruft Audit mit v auf
        }  // ↳ Ende von while-Schleife
        var paid=v.Earnings(Valley.BookWindow+1);  // ↳ Initialisiert paid mit v.Earnings(Valley.BookWindow+1)
        Check(v.Balance().Debt==10&&paid.Funding==10&&paid.Interest>0&&paid.Result==total.Margin-paid.Interest&&  // ↳ Prüft „Rate und Zins“
            v.Balance().Earned==paid.Result,"Rate und Zins");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine($"OK KOSTENRECHNUNG KREISLAUF · 32,00 € und 20,00 € Kredit · Saat mit Rabatt {Euro.Show(five)} und Fachmarkt {Euro.Show(q.Cost)} · 3 Beete · Miras Radieschen {Euro.Show(first.Margin,true)}, eigene Verkäufe {Euro.Show(second.Margin,true)} · Ergebnis {Euro.Show(paid.Result,true)} · Zins {Euro.Show(paid.Interest)} · Bilanz ohne Differenz an {v.F.Day} Tagen");  // ↳ Gibt $"OK KOSTENRECHNUNG KREISLAUF ·… aus
    }  // ↳ Ende von Cycle

    // A farm that was saved and loaded on the way keeps exactly the same books as one that kept running,
    // although supplies and cost centres disappear and return in between.
    static void Twin(){  // ↳ Definiert die Aktion Twin
        string Play(bool load){  // ↳ Definiert die lokale Funktion Play
            var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
            void Load(){if(load)v=ValleyStore.Decode(ValleyStore.Encode(v));}  // ↳ Definiert die lokale Funktion Load
            Cell[] beds=[new(0,0),new(-2,0),new(-4,0),new(-6,0)];  // ↳ Initialisiert beds mit [new(0,0),new(-2,0),new(-4,0),new(-6,0)]
            foreach(var p in beds)Sow(v,p);  // ↳ Verarbeitet jedes p aus beds
            Check(v.F.Seeds["radish"]==0&&!v.Books.Inputs.ContainsKey("radish"),"Saatvorrat aufgebraucht");  // ↳ Prüft „Saatvorrat aufgebraucht“
            Load();  // ↳ Ruft Load auf
            Do(v.Buy("compost"));  // ↳ Ruft Do mit v.Buy("compost") auf
            Do(v.Buy("radish"));  // ↳ Ruft Do mit v.Buy("radish") auf
            for(int night=0;night<9&&!v.F.Find(v.At(beds[0])!.Id)!.Ready;night++){  // ↳ Wiederholt den Schritt, solange night<9&&!v.F.Find(v.At(beds[0])!.Id)!…
                Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
                foreach(var p in beds)  // ↳ Verarbeitet jedes p aus beds
                    if(v.F.Find(v.At(p)!.Id) is {Ready:false} bed&&!v.Game.Wet(bed))Work(v,v.Order("water",p));  // ↳ Ruft Work auf, falls v.F.Find(v.At(p)!.Id) is {Ready:false}…
            }  // ↳ Ende von Zählschleife
            var lot=Reap(v,beds[0]);  // ↳ Initialisiert lot mit Reap(v,beds[0])
            Check(!v.Books.Centres.ContainsKey(v.At(beds[0])!.Id),"Kostenstelle des Beets geleert");  // ↳ Prüft „Kostenstelle des Beets geleert“
            Load();  // ↳ Ruft Load auf
            Sow(v,beds[0]);  // ↳ Ruft Sow auf
            Work(v,v.Order("feed",beds[0]));  // ↳ Ruft Work auf
            Sell(v,lot);  // ↳ Ruft Sell auf
            Load();  // ↳ Ruft Load auf
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
            Audit(v);  // ↳ Ruft Audit mit v auf
            return System.Text.Json.JsonSerializer.Serialize(v.S.Books,Data.Json)+Print(v);  // ↳ Liefert System.Text.Json.JsonSerializer.Serialize…
        }  // ↳ Ende von Play
        string straight=Play(false),loaded=Play(true);  // ↳ Legt straight, loaded vom Typ string an
        Check(straight==loaded,"Zwischenladen verändert das Betriebsbuch");  // ↳ Prüft „Zwischenladen verändert das Betriebsbuch“
        Console.WriteLine("OK KOSTENRECHNUNG ZWILLING · Hof mit drei Ladevorgängen führt Zeichen für Zeichen dasselbe Betriebsbuch wie der durchgespielte Hof · Vorrat und Kostenstelle verschwinden und kehren zurück");  // ↳ Gibt "OK KOSTENRECHNUNG ZWILLING ·… aus
    }  // ↳ Ende von Twin

    // Befund der Codeprüfung vom 20.12.: „Kultur entfernen“ ließ die Kostenstelle bis zur Nacht stehen. Eine Neusaat am
    // selben Tag übernahm dann Saat, Kompost und Lohn der gerodeten Kultur in ihre eigenen Herstellkosten.
    static void Uproot(){
        var v=Valley.Create(263);  // ↳ Hof ohne Zahlung außerhalb der Buchungen, damit die Bilanzprüfung ohne Ausgleich gilt.
        var at=new Cell(0,0);  // ↳ Ein einzelnes Beet genügt für den Kostenweg.
        Sow(v,at);  // ↳ Hacken, Radieschen säen und gießen wie in den übrigen Kostenproben.
        int bed=v.At(at)!.Id;  // ↳ Die Kostenstelle trägt die Nummer des Beets.
        decimal grown=v.Books.Centres[bed].Value,loss=v.Books.Totals.GetValueOrDefault("radish")?.Loss??0;  // ↳ Kosten der ersten Aussaat und bisheriger Verlust der Radieschen.
        Check(grown>0&&v.Books.Centres[bed].K=="radish","Kostenstelle der Radieschen vor dem Roden");  // ↳ Die Saat liegt in der Kostenstelle des Beets.
        Work(v,v.Order("uproot",at));  // ↳ Kultur mit Wurzeln entfernen, ohne Ernte und ohne Saat.
        Check(v.F.Find(bed)!.Crop==""&&!v.Books.Centres.ContainsKey(bed)&&v.Books.Totals["radish"].Loss==loss+grown,"Gerodete Kultur sofort als Verlust gebucht");  // ↳ Wie die Nacht, nur ohne Warten.
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Ein Spielstand zwischen Roden und Neusaat ändert nichts am Ergebnis.
        Work(v,v.Order("sow",at,"radish"));  // ↳ Neusaat am selben Tag auf demselben Beet.
        Check(v.F.Day==1&&v.Books.Centres[bed].Value==grown&&v.Books.Centres[bed].K=="radish","Neusaat trägt nur ihre eigene Saat");  // ↳ Ohne Korrektur stünde hier die doppelte Saat.
        Audit(v);  // ↳ Bilanz, Kassenbrücke und Erlöse bleiben in sich stimmig.
        Console.WriteLine("OK KOSTENSTELLE NACH RODEN · Saat der gerodeten Kultur sofort als Verlust · Neusaat am selben Tag nur mit eigener Saat · nach dem Laden gleich");  // ↳ Meldet die Probe im vollen Kernlauf.
    }

    static void WaterBeds(Valley v){  // ↳ Definiert die Aktion WaterBeds
        foreach(var t in v.F.Tiles.Where(t=>t.Crop!=""&&!t.Ready&&!v.Game.Wet(t)).ToArray())Work(v,v.Order("water",v.By(t.Id)!.At));  // ↳ Verarbeitet jedes t aus v.F.Tiles.Where(t=>t.Crop!=""&&!t…
    }  // ↳ Ende von WaterBeds
    // Independent valuation: the beds of one crop sold piece by piece into today's market.
    static decimal BedWorth(Valley v,string crop){  // ↳ Definiert BedWorth mit Rückgabetyp decimal
        decimal value=0;int seen=0;  // ↳ Initialisiert value mit 0
        foreach(var g in v.F.Tiles.Where(t=>t.Crop==crop).GroupBy(v.Game.Grade).OrderBy(g=>g.Key)){  // ↳ Verarbeitet jedes g aus v.F.Tiles.Where(t=>t.Crop==crop).GroupBy(v…
            int n=g.Sum(v.Game.HarvestUnits);  // ↳ Initialisiert n mit die Summe für g
            for(int i=0;i<n;i++)value+=v.Game.Price(crop,g.Key,seen+i);  // ↳ Wiederholt den Schritt, solange i<n
            seen+=n;  // ↳ Ergänzt seen um n
        }  // ↳ Ende von Schleife über v.F.Tiles.Where(t=>t.Crop=…
        return value;  // ↳ Liefert value
    }  // ↳ Ende von BedWorth
    static Valley Night(Valley v,decimal paidIn=0){  // ↳ Definiert Night mit Rückgabetyp Valley
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Audit(v,paidIn);  // ↳ Ruft Audit auf
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Night
    // The forecast only reads. On a day on which nothing else happens the till closes exactly with
    // its lower bound. A sale lifts the evening into the range, an unplanned purchase pushes it below.
    static void Forecasts(){  // ↳ Definiert die Aktion Forecasts
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var goods=Valley.Content.Goods;  // ↳ Initialisiert goods mit Valley.Content.Goods
        byte[] raw=ValleyStore.Encode(v);  // ↳ Initialisiert raw mit ValleyStore.Encode(v)
        var empty=v.Forecast();  // ↳ Initialisiert empty mit v.Forecast()
        Check(empty is {Day:1,Cash:32,StockUnits:0,Stock:0,Fixed:0,Units:0,Low:32,High:32,Short:null,Result:0,Recovery:false}&&  // ↳ Prüft „Prognose des leeren Hofs“
            empty.Days.Select(d=>d.Day).SequenceEqual(Enumerable.Range(1,Valley.ForecastDays))&&  // ↳ Ruft SequenceEqual auf
            v.ForecastHistory.Count==0&&v.ForecastChecks().Count==0&&v.WeekChecks().Count==0,"Prognose des leeren Hofs");  // ↳ Verknüpft die Teilausdrücke mit ==
        string first=string.Join(" ",v.ExplainForecast(empty));  // ↳ Initialisiert first mit string.Join(" ",v.ExplainForecast(empty))
        Check(first.Contains("keine festen Zahlungen")&&first.Contains("wird kein Beet reif")&&first.Contains(Euro.Show(32))&&  // ↳ Prüft „Sätze zum leeren Hof“
            first.Contains("bucht und reserviert nichts"),"Sätze zum leeren Hof");  // ↳ Sucht "bucht und reserviert nichts" in first
        Check(raw.SequenceEqual(ValleyStore.Encode(v)),"Prognose verändert den Spielstand");  // ↳ Prüft „Prognose verändert den Spielstand“

        // Three beds: earliest harvest, value at today's market price, cost so far.
        Cell[] beds=[new(0,0),new(2,0),new(4,0)];  // ↳ Initialisiert beds mit [new(0,0),new(2,0),new(4,0)]
        foreach(var p in beds)Sow(v,p);  // ↳ Verarbeitet jedes p aus beds
        var tiles=beds.Select(p=>v.F.Find(v.At(p)!.Id)!).ToArray();  // ↳ Initialisiert tiles mit ein Array aus beds.Select(p=>v.F.Find(v.At(p)!.Id)!)
        int ripe=v.F.Day+goods["radish"].Days,units=tiles.Sum(v.Game.HarvestUnits);  // ↳ Legt ripe, units vom Typ int an
        decimal value=BedWorth(v,"radish");  // ↳ Initialisiert value mit BedWorth(v,"radish")
        var sown=v.Forecast();  // ↳ Initialisiert sown mit v.Forecast()
        var harvest=sown.Days.Single(d=>d.Beds>0);  // ↳ Initialisiert harvest mit den eindeutigen Treffer aus sown.Days
        decimal seed=v.Balance().Growing;  // ↳ Initialisiert seed mit v.Balance().Growing
        Check(harvest.Day==ripe&&harvest.Beds==3&&harvest.Units==units&&harvest.Harvest==value&&harvest.HarvestCost==seed&&seed>0&&  // ↳ Prüft „Ernte der drei Beete zum Marktwert mit Sättigung“
            tiles.All(t=>v.RipeDay(t)==ripe)&&sown.Low==32&&sown.High==32+value&&sown.Result==value-seed&&  // ↳ Ruft tiles.All mit t=>v.RipeDay(t)==ripe auf
            sown.Days.TakeWhile(d=>d.Day<ripe).All(d=>d.High==32)&&value<units*v.Game.Price("radish",tiles.Max(v.Game.Grade)),"Ernte der drei Beete zum Marktwert mit Sättigung");  // ↳ Ruft All mit d=>d.High==32 auf
        Check(string.Join(" ",v.ExplainForecast(sown)).Contains($"frühestens 3 Beete reif werden: {units} Stück"),"Satz zur Ernte");  // ↳ Prüft „Satz zur Ernte“

        // A loan: the instalment appears on its due day, principal and interest apart.
        Do(v.SetMoneyRules(new(CreditRisk.Normal,true,false)));  // ↳ Ruft Do auf
        Do(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,20,2)));  // ↳ Ruft Do auf
        var due=v.Bank.Loan!.Next;  // ↳ Initialisiert due mit v.Bank.Loan!.Next
        var week=v.Forecast();  // ↳ Initialisiert week mit v.Forecast()
        var longer=v.Forecast(15);  // ↳ Initialisiert longer mit v.Forecast(15)
        Check(due is {Day:8,Principal:10,Interest:.2m}&&week.Cash==52&&week.Fixed==0&&week.Low==52&&  // ↳ Prüft „Raten am Fälligkeitstag“
            longer.Days.Single(d=>d.Day==8) is {Instalment:10,Interest:.2m}&&longer.Days.Single(d=>d.Day==15) is {Instalment:10,Interest:.1m}&&  // ↳ Ruft longer.Days.Single mit d=>d.Day==8 auf
            longer.Instalments==20&&longer.Interest==.3m&&longer.Low==52-20.3m&&longer.Days.Count(d=>d.Fixed>0)==2,"Raten am Fälligkeitstag");  // ↳ Verknüpft die Teilausdrücke mit ==

        // A booked shift is due until it begins. Paying it moves the cash, not the lower bound.
        Do(v.Engage("enno",Contract.Aushilfe));  // ↳ Ruft Do auf
        Do(v.BookShift("enno",v.F.Day,300,120));  // ↳ Ruft Do auf
        decimal wage=Valley.ShiftWage(v.Employee("enno")!.Rate,120);  // ↳ Initialisiert wage mit Valley.ShiftWage(v.Employee("enno")!.Rate…
        var booked=v.Forecast();  // ↳ Initialisiert booked mit v.Forecast()
        Check(wage>0&&booked.Days[0].Wages==wage&&booked.Wages==wage&&booked.Days[0].Low==52-wage&&booked.Low==52-wage,"gebuchte Schicht");  // ↳ Prüft „gebuchte Schicht“
        Until(v,()=>v.Employee("enno")!.OnDuty,"Schichtbeginn");  // ↳ Ruft Until auf
        var begun=v.Forecast();  // ↳ Initialisiert begun mit v.Forecast()
        Check(begun.Cash==52-wage&&begun.Wages==0&&begun.Days[0].Low==booked.Days[0].Low&&begun.Low==booked.Low,"bezahlte Schicht verschiebt die Untergrenze nicht");  // ↳ Prüft „bezahlte Schicht verschiebt die Untergrenze nicht“
        Do(v.BookShift("enno",v.F.Day+1,480,180));  // ↳ Ruft Do auf
        decimal second=Valley.ShiftWage(v.Employee("enno")!.Rate,180);  // ↳ Initialisiert second mit Valley.ShiftWage(v.Employee("enno")!.Rate…
        Check(v.Forecast().Days[1].Wages==second&&v.Forecast().Days[0].Wages==0,"Schicht für morgen");  // ↳ Prüft „Schicht für morgen“
        Audit(v);  // ↳ Ruft Audit mit v auf

        // Night: the note of the new day and of the new week.
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        v=Night(v);  // ↳ Setzt v auf Night(v)
        var note=v.ForecastHistory.Single();  // ↳ Initialisiert note mit den eindeutigen Treffer aus v.ForecastHistory
        value=BedWorth(v,"radish");  // ↳ Setzt value auf BedWorth(v,"radish")
        Check(note==new ForecastNote(2,cash-second,cash-second,second,cash-second-due.Total,cash-second-due.Total+value)&&  // ↳ Prüft „erste Notiz in der Nacht“
            v.ForecastChecks().Count==0,"erste Notiz in der Nacht");  // ↳ Verknüpft die Teilausdrücke mit ==
        WaterBeds(v);  // ↳ Ruft WaterBeds mit v auf
        Until(v,()=>v.Employee("enno")!.OnDuty,"zweite Schicht");  // ↳ Ruft Until auf
        v=Night(v);  // ↳ Setzt v auf Night(v)
        var quiet=v.ForecastChecks().Single();  // ↳ Initialisiert quiet mit den eindeutigen Treffer aus v.ForecastChecks()
        string calm=v.ExplainCheck(quiet);  // ↳ Initialisiert calm mit v.ExplainCheck(quiet)
        Check(quiet is {Day:2,Verdict:0,Income:0,Other:0,Borrowed:0}&&quiet.Planned==second&&quiet.Paid==second&&quiet.Actual==quiet.Low&&  // ↳ Prüft „ruhiger Tag schließt mit der Untergrenze“
            quiet.Actual==v.F.Money&&calm.Contains("in der erwarteten Spanne")&&calm.Contains("wie geplant"),"ruhiger Tag schließt mit der Untergrenze");  // ↳ Verknüpft die Teilausdrücke mit ==

        // An unplanned purchase pushes the evening below the range and is named.
        decimal bought=v.Game.PurchasePrice("radish",5);  // ↳ Initialisiert bought mit v.Game.PurchasePrice("radish",5)
        Do(v.Buy("radish",5));  // ↳ Ruft Do mit v.Buy("radish",5) auf
        v=Night(v);  // ↳ Setzt v auf Night(v)
        var spent=v.ForecastChecks()[^1];  // ↳ Initialisiert spent mit v.ForecastChecks()[^1]
        string why=v.ExplainCheck(spent);  // ↳ Initialisiert why mit v.ExplainCheck(spent)
        Check(spent is {Day:3,Verdict:-1,Income:0,Paid:0,Planned:0}&&spent.Other==bought&&spent.Actual==spent.Low-bought&&  // ↳ Prüft „ungeplanter Einkauf“
            spent.Extras.Single()==new AmountLine("Saatgut",bought)&&why.Contains("unter der erwarteten Spanne")&&why.Contains("Saatgut "+Euro.Show(bought)),"ungeplanter Einkauf");  // ↳ Verknüpft die Teilausdrücke mit ==

        // Harvest and sale: the note of the morning already holds the ripe beds at today's price.
        var morning=v.ForecastHistory[^1];  // ↳ Initialisiert morning mit v.ForecastHistory[^1]
        value=BedWorth(v,"radish");  // ↳ Setzt value auf BedWorth(v,"radish")
        Check(v.F.Tiles.Count(t=>t.Ready)==3&&morning.Day==v.F.Day&&morning.Fixed==0&&morning.Low==v.F.Money&&morning.High==v.F.Money+value,"reife Beete am Morgen");  // ↳ Prüft „reife Beete am Morgen“
        var lots=beds.Select(p=>Reap(v,p)).ToArray();  // ↳ Initialisiert lots mit ein Array aus beds.Select(p=>Reap(v,p))
        var store=v.Forecast();  // ↳ Initialisiert store mit v.Forecast()
        Check(store.StockUnits==lots.Sum(l=>l.N)&&store.StockCost==lots.Sum(v.CostOf)&&store.Units==0&&store.Stock==value&&  // ↳ Prüft „Ernte liegt als Ware im Lager“
            store.Days[0].High==morning.High&&store.High==morning.WeekHigh,"Ernte liegt als Ware im Lager");  // ↳ Verknüpft die Teilausdrücke mit ==
        decimal price=0;  // ↳ Initialisiert price mit 0
        foreach(var lot in lots)price+=Sell(v,lot);  // ↳ Verarbeitet jedes lot aus lots
        v=Night(v);  // ↳ Setzt v auf Night(v)
        var sold=v.ForecastChecks()[^1];  // ↳ Initialisiert sold mit v.ForecastChecks()[^1]
        string gain=v.ExplainCheck(sold);  // ↳ Initialisiert gain mit v.ExplainCheck(sold)
        Check(sold is {Day:4,Verdict:0,Paid:0,Other:0}&&price==value&&sold.Income==price&&sold.Actual==sold.High&&sold.Actual==sold.Low+price&&  // ↳ Prüft „Verkauf zum Marktpreis trifft die Obergrenze“
            gain.Contains("in der erwarteten Spanne")&&gain.Contains("Einnahmen "+Euro.Show(price)),"Verkauf zum Marktpreis trifft die Obergrenze");  // ↳ Sucht "in der erwarteten Spanne" in gain

        // The instalment is paid on its day as forecast. The first note also looked a week ahead.
        while(v.F.Day<8){  // ↳ Wiederholt den Block, solange v.F.Day<8
            v=Night(v);  // ↳ Setzt v auf Night(v)
            var idle=v.ForecastChecks()[^1];  // ↳ Initialisiert idle mit v.ForecastChecks()[^1]
            Check(idle is {Verdict:0,Planned:0,Paid:0,Income:0,Other:0}&&idle.Actual==idle.Low&&idle.Actual==idle.High,"Tag ohne Bewegung");  // ↳ Prüft „Tag ohne Bewegung“
        }  // ↳ Ende von while-Schleife
        Check(v.ForecastHistory[^1] is {Day:8} eighth&&eighth.Fixed==due.Total&&eighth.Low==v.F.Money-due.Total,"Rate in der Notiz des Fälligkeitstags");  // ↳ Prüft „Rate in der Notiz des Fälligkeitstags“
        v=Night(v);  // ↳ Setzt v auf Night(v)
        var paid=v.ForecastChecks()[^1];  // ↳ Initialisiert paid mit v.ForecastChecks()[^1]
        var ahead=v.WeekChecks().Single();  // ↳ Initialisiert ahead mit den eindeutigen Treffer aus v.WeekChecks()
        Check(paid is {Day:8,Verdict:0,Income:0,Other:0}&&paid.Planned==due.Total&&paid.Paid==due.Total&&paid.Actual==paid.Low&&  // ↳ Prüft „Rate wie vorhergesagt bezahlt“
            v.Bank.Loan is {Due:15,Weeks:1,Principal:10}&&v.ExplainCheck(paid).Contains("wie geplant "+Euro.Show(due.Total)),"Rate wie vorhergesagt bezahlt");  // ↳ Ergänzt die Argumente von Check
        Check(ahead is {From:2,Day:8,Verdict:0}&&ahead.Low==note.WeekLow&&ahead.High==note.WeekHigh&&ahead.Actual==v.F.Reports[^1].Money&&  // ↳ Prüft „Wochenprognose der ersten Nacht gegen den achten Abend“
            ahead.Actual==ahead.Low+price-bought,"Wochenprognose der ersten Nacht gegen den achten Abend");  // ↳ Verknüpft die Teilausdrücke mit ==

        // Fourteen notes are kept. Damaged notes are refused.
        while(v.F.Day<20)v=Night(v);  // ↳ Wiederholt den Block, solange v.F.Day<20
        var kept=v.ForecastHistory;  // ↳ Initialisiert kept mit v.ForecastHistory
        Check(kept.Count==Valley.ForecastNotes&&kept.Select(n=>n.Day).SequenceEqual(Enumerable.Range(7,14))&&v.ForecastChecks().Count==13&&  // ↳ Prüft „vierzehn Notizen“
            v.WeekChecks().Count==7&&v.Bank.Loan==null,"vierzehn Notizen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Reject(v,w=>w.S.Books!.Outlooks!.Add(new(21,0,0,0,0,0)),"Notiz für einen künftigen Tag");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Outlooks!.Insert(0,new(6,0,0,0,0,0)),"fünfzehn Notizen");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Outlooks![3]=w.S.Books.Outlooks[2],"doppelter Tag");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Outlooks![5]=w.S.Books.Outlooks[5] with{Low=.001m},"Bruchteil eines Cents");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Outlooks![5]=w.S.Books.Outlooks[5] with{Fixed=-1},"negative feste Zahlung");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Outlooks!.Clear(),"leere Liste");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Books!.Outlooks![0]=null!,"fehlende Notiz");  // ↳ Ruft Reject auf
        Audit(v);  // ↳ Ruft Audit mit v auf
        Console.WriteLine($"OK KOSTENRECHNUNG PROGNOSE · 3 Beete frühestens an Tag {ripe} mit {Euro.Show(price)} Marktwert, Verkauf trifft die Obergrenze auf den Cent · Schicht {Euro.Show(second)} und Rate {Euro.Show(due.Total)} wie vorhergesagt gebucht · ruhiger Tag schließt mit der Untergrenze · ungeplanter Einkauf {Euro.Show(bought)} benannt · Wochenprognose trifft · 14 Notizen, 7 beschädigte abgelehnt · Lesen ändert den Spielstand nicht");  // ↳ Gibt $"OK KOSTENRECHNUNG PROGNOSE · 3… aus
    }  // ↳ Ende von Forecasts
    // Where the forecast meets a limit: cooling and shelf life, a shift the till cannot pay, a recovery plan.
    static void ForecastLimits(){  // ↳ Definiert die Aktion ForecastLimits
        // Cooling: tonight's electricity is a fixed payment, the cooled fish outlives its label.
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=600;  // ↳ Setzt v.F.Money auf 600
        decimal paidIn=568;  // ↳ Initialisiert paidIn mit 568
        var lake=v.S.Sites.Single(b=>b.Kind=="lake");  // ↳ Initialisiert lake mit den eindeutigen Treffer aus v.S.Sites
        Do(v.Build("shed",new(4,3)));  // ↳ Ruft Do auf
        int room=v.At(new(4,3))!.Id;  // ↳ Initialisiert room mit v.At(new(4,3))!.Id
        Do(v.Install(room));  // ↳ Ruft Do mit v.Install(room) auf
        Do(v.ConfigureCold(room,2,200));  // ↳ Ruft Do auf
        Do(v.BuyRod());  // ↳ Ruft Do mit v.BuyRod() auf
        Work(v,v.Fish(v.PreviewFishing(lake.Id,"fish_catch","carp")));  // ↳ Ruft Work auf
        Work(v,v.Fish(v.PreviewFishing(lake.Id,"fish_catch","tench")));  // ↳ Ruft Work auf
        var move=v.PlanFreight(new(0,room,1,Lot:v.S.Lots.Single(l=>l.K=="carp").Id));  // ↳ Initialisiert move mit v.PlanFreight(new(0,room,1,Lot:v.S.Lots…
        Check(move.CanStart,move.Reason);  // ↳ Prüft move.CanStart
        Work(v,v.Send(move));  // ↳ Ruft Work auf
        var tench=v.S.Lots.Single(l=>l.K=="tench");  // ↳ Initialisiert tench mit den eindeutigen Treffer aus v.S.Lots
        var carp=v.S.Lots.Single(l=>l.K=="carp");  // ↳ Initialisiert carp mit den eindeutigen Treffer aus v.S.Lots
        var cold=v.Forecast(4);  // ↳ Initialisiert cold mit v.Forecast(4)
        decimal power=v.CoolingPlan().Single().Cost;  // ↳ Initialisiert power mit v.CoolingPlan().Single().Cost
        Check(power>0&&cold.Days.Select(d=>d.Cooling).SequenceEqual([power,power,power,0])&&cold.Days[0].Low==v.F.Money-power&&cold.StockUnits==2&&  // ↳ Der Karpfen erreicht nach drei Nächten seine höchste Kühldauer, die vierte Nacht kostet keinen Kühlstrom (BP-071.08).
            cold.StockCost==v.CostOf(carp)+v.CostOf(tench)&&cold.Days.Select(d=>d.Expiring).SequenceEqual([0,1,0,1])&&  // ↳ Verknüpft die Teilausdrücke mit ==
            string.Join(" ",v.ExplainForecast(cold)).Contains("läuft bei 2 Stück im Lager die Haltbarkeit ab"),"Kühlstrom und Haltbarkeit über vier Nächte");  // ↳ Sucht "läuft bei 2 Stück im Lager die… in string.Join(" ",v…
        decimal chilled=0;  // ↳ Initialisiert chilled mit 0
        for(int night=1;night<=4;night++){  // ↳ Wiederholt den Schritt, solange night<=4
            var today=v.Forecast(1).Days[0];  // ↳ Initialisiert today mit v.Forecast(1).Days[0]
            int lost=v.S.Spoiled;  // ↳ Initialisiert lost mit v.S.Spoiled
            v=Night(v,paidIn);  // ↳ Setzt v auf Night(v,paidIn)
            var log=v.F.Reports[^1];  // ↳ Initialisiert log mit v.F.Reports[^1]
            chilled+=log.Log.Expense.GetValueOrDefault("Kühlstrom");  // ↳ Ergänzt chilled um log.Log.Expense…
            Check(log.Money==today.Low&&log.Log.Expense.GetValueOrDefault("Kühlstrom")==today.Cooling&&v.S.Spoiled-lost==today.Expiring,$"Nacht {night} wie vorhergesagt");  // ↳ Prüft log.Money==today.Low&&log.Log…
        }  // ↳ Ende von Zählschleife
        Check(v.S.Lots.Count==0&&v.S.Spoiled==2&&chilled==3*power&&chilled==cold.Days.Sum(d=>d.Cooling)&&v.ForecastChecks().All(c=>c.Paid==c.Planned&&c.Actual==c.Low),"beide Fische verdorben wie vorhergesagt · Kühlstrom wie am ersten Morgen für vier Nächte vorhergesagt");  // ↳ Die Vorhersage über vier Nächte trifft den gezahlten Kühlstrom auf den Cent.

        // A shift the till cannot pay: the forecast names the evening, the roster then really skips the shift.
        var s=Valley.Create(263);  // ↳ Initialisiert s mit Valley.Create(263)
        Do(s.Engage("tomke",Contract.Teilzeit));  // ↳ Ruft Do auf
        decimal shift=Valley.ShiftWage(s.Employee("tomke")!.Rate,Valley.ShiftMinutes(Contract.Teilzeit));  // ↳ Initialisiert shift mit Valley.ShiftWage(s.Employee("tomke")!.Rate…
        var plan=s.Forecast();  // ↳ Initialisiert plan mit s.Forecast()
        // Day 1 is a Monday and the day of hiring. The roster names Wednesday and Friday within the week.
        Check(plan.Days.Where(d=>d.Wages>0).Select(d=>d.Day).SequenceEqual([3,5])&&plan.Wages==2*shift&&plan.Short==null&&plan.Low==32-2*shift,"Dienstplan der Woche");  // ↳ Prüft „Dienstplan der Woche“
        decimal seeds=s.Game.PurchasePrice("radish",5);  // ↳ Initialisiert seeds mit s.Game.PurchasePrice("radish",5)
        Do(s.Buy("radish",5));  // ↳ Ruft Do mit s.Buy("radish",5) auf
        var tight=s.Forecast();  // ↳ Initialisiert tight mit s.Forecast()
        Check(tight.Short is {Day:3} gap&&gap.Low==32-seeds-shift&&gap.Low<0&&  // ↳ Prüft „Engpass am Mittwoch“
            string.Join(" ",s.ExplainForecast(tight)).Contains($"Am Abend von Tag 3 fehlen {Euro.Show(-gap.Low)}"),"Engpass am Mittwoch");  // ↳ Sucht $"Am Abend von Tag 3 fehlen… in string.Join(" ",s…
        s=Night(s);s=Night(s);  // ↳ Setzt s auf Night(s)
        Check(s.ForecastHistory[^1] is {Day:3} wednesday&&wednesday.Fixed==shift&&wednesday.Low==32-seeds-shift,"Notiz mit Engpass");  // ↳ Prüft „Notiz mit Engpass“
        Until(s,()=>s.Employee("tomke")!.Seen==3,"Schichtbeginn ohne Deckung");  // ↳ Ruft Until auf
        s=Night(s);  // ↳ Setzt s auf Night(s)
        var missed=s.ForecastChecks()[^1];  // ↳ Initialisiert missed mit s.ForecastChecks()[^1]
        Check(missed is {Day:3,Paid:0,Verdict:1}&&missed.Planned==shift&&missed.Actual==32-seeds&&  // ↳ Prüft „ausgefallene Schicht im Vergleich“
            s.ExplainCheck(missed).Contains($"Feste Zahlungen {Euro.Show(0)} statt geplanter {Euro.Show(shift)}"),"ausgefallene Schicht im Vergleich");  // ↳ Sucht $"Feste Zahlungen {Euro.Show(0)}… in s.ExplainCheck(missed)

        // Recovery: the bank takes half of the cash above the protected amount, interest first.
        var r=Valley.Create(263);  // ↳ Initialisiert r mit Valley.Create(263)
        Do(r.SetMoneyRules(new(CreditRisk.Normal,true,true)));  // ↳ Ruft Do auf
        Do(r.AcceptFinance(r.FinancePlan(CreditAction.Borrow,25,2)));  // ↳ Ruft Do auf
        r.F.Money=1;  // ↳ Setzt r.F.Money auf 1
        while(r.F.Day<16)r=Night(r,-56);  // ↳ Wiederholt den Block, solange r.F.Day<16
        Check(r.Bank.Loan is {Crisis:15,Carry:.25m,Principal:25}&&r.Forecast() is {Recovery:true,Fixed:0,Low:1},"Sanierung ohne Geld");  // ↳ Prüft „Sanierung ohne Geld“
        r.F.Money=40;  // ↳ Setzt r.F.Money auf 40
        var rescue=r.Forecast(3);  // ↳ Initialisiert rescue mit r.Forecast(3)
        Check(rescue.Recovery&&rescue.Days[0] is {Instalment:15.75m,Interest:.25m,Low:24}&&rescue.Days[1] is {Instalment:8,Interest:0,Low:16}&&  // ↳ Prüft „Sanierungsraten aus der halben Kasse“
            rescue.Days[2] is {Instalment:1.25m,Interest:0,Low:14.75m}&&rescue.Instalments==25&&  // ↳ Ergänzt die Argumente von Check
            string.Join(" ",r.ExplainForecast(rescue)).Contains("Sanierung"),"Sanierungsraten aus der halben Kasse");  // ↳ Sucht "Sanierung" in string.Join(" ",r…
        foreach(var day in rescue.Days){  // ↳ Verarbeitet jedes day aus rescue.Days
            r=Night(r,-17);  // ↳ Setzt r auf Night(r,-17)
            Check(r.F.Reports[^1].Money==day.Low&&r.F.Reports[^1].Log.Repaid==day.Instalment,$"Sanierungsrate an Tag {day.Day}");  // ↳ Prüft r.F.Reports[^1].Money==day…
        }  // ↳ Ende von Schleife über rescue.Days
        Check(r.Bank.Loan==null&&r.F.Money==14.75m,"Sanierung abgeschlossen wie vorhergesagt");  // ↳ Prüft „Sanierung abgeschlossen wie vorhergesagt“
        Console.WriteLine($"OK KOSTENRECHNUNG ENGPASS · Kühlstrom {Euro.Show(power)} in drei Nächten, in der vierten keiner, weil der Karpfen seine höchste Kühldauer erreicht hat · Verderb an Tag 2 und Tag 4 wie vorhergesagt · Schicht {Euro.Show(shift)} bei {Euro.Show(32-seeds)} Kasse: Engpass an Tag 3 angekündigt, Schicht fällt aus · Sanierung tilgt 25,25 € in drei Abenden auf den Cent");  // ↳ Nennt den Kühlstrom der drei bezahlten Nächte und die freie vierte Nacht (BP-071.08).
    }  // ↳ Ende von ForecastLimits
    // Kassenprognose mit Lohn und Kühlung am selben Tag. Die Schicht zahlt ihren Lohn morgens beim Antritt,
    // die Kühlzelle erst am Abend aus dem Rest. Reicht der Rest nicht, sagt die Prognose den Ausfall voraus.
    static void CoolingAfterWages(){  // ↳ Codeprüfung vom 20.12.: Die Prognose nahm für die Kühlung den Kassenstand vom Vorabend.
        var v=Valley.Create(263);  // ↳ Derselbe Prüfhof wie bei Kühlstrom und Dienstplan der Prognose.
        v.F.Money=600;  // ↳ Genug für Schuppen, Kühlgerät und Angel.
        var lake=v.S.Sites.Single(b=>b.Kind=="lake");  // ↳ Der Teich liefert einen frischen Karpfen.
        Do(v.Build("shed",new(4,3)));  // ↳ Schuppen mit Kühlzelle wie in ForecastLimits.
        int room=v.At(new(4,3))!.Id;  // ↳ Kennung der Kühlzelle.
        Do(v.Install(room));Do(v.ConfigureCold(room,2,200));Do(v.BuyRod());  // ↳ Starke Kühlung mit Stromlimit von 2 €.
        Work(v,v.Fish(v.PreviewFishing(lake.Id,"fish_catch","carp")));  // ↳ Ein Karpfen, der ohne Kühlung am zweiten Abend verdirbt.
        var move=v.PlanFreight(new(0,room,1,Lot:v.S.Lots.Single(l=>l.K=="carp").Id));  // ↳ Den Fang in die Kühlzelle tragen.
        Check(move.CanStart,move.Reason);Work(v,v.Send(move));  // ↳ Der Karpfen liegt jetzt gekühlt.
        Do(v.Engage("tomke",Contract.Teilzeit));  // ↳ Teilzeit ab Montag, Schichten am Mittwoch und Freitag (Tag 3 und 5).
        decimal power=v.CoolingPlan().Single().Cost,shift=Valley.ShiftWage(v.Employee("tomke")!.Rate,Valley.ShiftMinutes(Contract.Teilzeit));  // ↳ Kühlstrom je Nacht und Lohn einer Schicht.
        var skip=Reload(v);skip.F.Money=power*2+shift-.01m;  // ↳ Zweiter Hof: Am Mittwoch fehlt ein Cent für den Lohn, die Schicht fällt aus und das Geld bleibt für die Kühlung.
        v.F.Money=power*2+shift+power-.01m;  // ↳ Nach zwei Kühlnächten deckt die Kasse am Mittwoch den Lohn, danach fehlt ein Cent für den Kühlstrom.
        var plan=v.Forecast(4);  // ↳ Montag bis Donnerstag.
        Check(plan.Days[2] is {Day:3} wednesday&&wednesday.Wages==shift&&wednesday.Cooling==power&&plan.Short is {Day:3,Low:-.01m},"Lohn und Kühlstrom am Mittwoch");  // ↳ Der Finanzierungsbedarf bleibt in der Tagesliste sichtbar.
        Check(plan.CoolingShortDay==3&&plan.Days.Select(d=>d.Expiring).SequenceEqual([0,0,1,0]),$"Kühlausfall nach dem Lohn: Tag {plan.CoolingShortDay}, Verderb {string.Join(",",plan.Days.Select(d=>d.Expiring))}");  // ↳ Ohne die dritte Kühlnacht verdirbt der Karpfen am Mittwochabend.
        Check(string.Join(" ",v.ExplainForecast(plan)).Contains("An Tag 3 fällt Kühlung aus."),"Erklärung nennt den Kühlausfall");  // ↳ Statt nur einer möglicherweise ausfallenden Schicht.
        Do(v.Finish());v=Reload(v);Do(v.Finish());v=Reload(v);  // ↳ Montag und Dienstag mit laufender Kühlung.
        Check(v.F.Day==3&&v.F.Money==shift+power-.01m&&v.S.Spoiled==0,"Kasse am Mittwochmorgen");  // ↳ Zwei Nächte Kühlstrom, wie vorhergesagt.
        var morning=v.Forecast(1);  // ↳ Vor Schichtbeginn steht der Lohn noch aus.
        Check(morning.Days[0].Wages==shift&&morning.CoolingShortDay==3&&morning.Days[0].Expiring==1,$"Heute fällt die Kühlung nach dem Lohn aus: Tag {morning.CoolingShortDay}, Verderb {morning.Days[0].Expiring}");  // ↳ Auch für den laufenden Tag zählt der noch ausstehende Lohn.
        Until(v,()=>v.Employee("tomke")!.Seen==3,"Schichtbeginn am Mittwoch");  // ↳ Die Schicht beginnt und zahlt ihren Lohn.
        Check(v.F.Money==power-.01m&&v.CoolingPlan().Single() is {Enabled:false,Reason:"Kasse reicht nicht"},"Lohn bezahlt, Kühlung gesperrt");  // ↳ Genau ein Cent fehlt.
        Do(v.Finish());v=Reload(v);  // ↳ Der Mittwochabend ohne Kühlung.
        Check(v.S.Spoiled==1&&v.F.Reports[^1].Log.Expense.GetValueOrDefault("Kühlstrom")==0&&v.F.Money==power-.01m,"Karpfen verdorben, kein Kühlstrom");  // ↳ Die Buchung bestätigt die Prognose.
        var spared=skip.Forecast(4);  // ↳ Die Schicht ohne Deckung fällt aus, ihr Lohn bleibt in der Kasse.
        Check(spared.Short is {Day:3}&&spared.CoolingShortDay==0&&spared.Days.Select(d=>d.Expiring).SequenceEqual([0,0,0,1]),$"Ausgefallene Schicht lässt die Kühlung laufen: Tag {spared.CoolingShortDay}");  // ↳ Der Engpass bleibt sichtbar, ein Kühlausfall folgt daraus nicht.
        for(int night=1;night<=3;night++){  // ↳ Drei echte Nächte, die Schicht am Mittwoch beginnt ohne Lohn.
            if(night==3)Until(skip,()=>skip.Employee("tomke")!.Seen==3,"Schichtbeginn ohne Deckung");  // ↳ Die Schicht wird angetreten und mangels Geld abgesagt.
            Do(skip.Finish());skip=Reload(skip);  // ↳ Tagesabschluss mit Kühlung.
            Check(skip.F.Reports[^1].Log.Expense.GetValueOrDefault("Kühlstrom")==power&&spared.Days[night-1].Cooling==power,$"Kühlstrom in Nacht {night} trotz ausgefallener Schicht");  // ↳ Jede Nacht kühlt wie vorhergesagt.
        }  // ↳ Ende der drei Nächte.
        Do(skip.Finish());skip=Reload(skip);  // ↳ Am vierten Abend ist die Höchstdauer der Kühlung erreicht.
        Check(skip.F.Money==shift-.01m-power&&skip.S.Spoiled==1,"Schicht ausgefallen, Kühlung bezahlt, Verderb erst am Donnerstag");  // ↳ Der Karpfen hält mit Kühlung bis zum vierten Abend wie vorhergesagt.
        Console.WriteLine($"OK KÜHLUNG NACH LOHN · Schicht {Euro.Show(shift)} am Mittwochmorgen, danach fehlt 1 Cent für {Euro.Show(power)} Kühlstrom · Prognose nennt Kühlausfall und Verderb an Tag 3, auch am Morgen vor Schichtbeginn, wie am Abend gebucht · ohne Geld für den Lohn fällt die Schicht aus und die Kühlung läuft weiter");  // ↳ Belegt beide Fälle der Codeprüfung und den Ausfall der Schicht.
    }  // ↳ Ende von CoolingAfterWages
    // Zähltexte im Betrieb (BP-105.06): Bei genau einem Stück steht die Einzahl, auch in Meldungen der Arbeit.
    static void CountTexts(){  // ↳ Fertig-Liste P2: Einzahl und Mehrzahl in Arbeitsplan, Handel und Betriebsfenstern.
        var v=Valley.Create(263);  // ↳ Frischer Prüfhof.
        var p=new Cell(0,0);Work(v,v.Order("hoe",p));  // ↳ Ein Standardbeet von 4 m².
        v.F.Seeds["radish"]=0;  // ↳ Ohne Radieschensaat im Regal.
        var sow=v.Order("sow",p,"radish");  // ↳ Die Aussaat scheitert an der fehlenden Portion.
        Check(!sow.Ok&&sow.Message=="Zu wenig Saatgut. Für 4 m² brauchst du 1 Portion, 0 frei.","Einzahl bei fehlender Saat · "+sow.Message);  // ↳ Vorher „1 Portionen“.
        v.F.Seeds["radish"]=1;Work(v,v.Order("sow",p,"radish"));  // ↳ Mit einer Portion gelingt dieselbe Aussaat.
        Check(v.F.Tiles.Single(t=>t.Id==v.At(p)!.Id).Crop=="radish"&&v.F.Seeds["radish"]==0,"Aussaat mit genau einer Portion");  // ↳ Die Meldung nannte die tatsächlich nötige Menge.
        Console.WriteLine("OK ZÄHLTEXTE IM BETRIEB · Aussaat ohne Saat nennt „1 Portion“ für 4 m² Radieschen, mit genau einer Portion gelingt sie");  // ↳ Eigene Zeile für das Register.
    }  // ↳ Ende von CountTexts
    // Zähltexte am Hof (BP-105.06): Mit genau einem Stück stehen Glas, Wachsplatte, Kerze, Fisch, Beet, Ladung, Linie,
    // Hofsorte, Lagerplatz, Frucht, Apfel und Saatportion in der Einzahl, ein Verb im selben Satz ebenso. Jeder Satz
    // entsteht im laufenden Spiel und wird wörtlich gelesen. Bis zum 23.12. stand dort etwa „1 Wachsplatten geschmolzen“.
    static void FarmCounts(){  // ↳ Einzahl in Meldungen, Weltmenü, Rat, Bloom Intelligence und Möglichkeiten am Hof.
        Check(Measures.Count(1,"Glas","Gläser")=="1 Glas"&&Measures.Count(0,"Glas","Gläser")=="0 Gläser"&&Measures.Count(1200,"Glas","Gläser")=="1.200 Gläser","Gemeinsamer Zähltext");  // ↳ Einzahl nur bei genau eins, große Zahlen mit Tausenderpunkt.
        // 1 · Ein Beet in Kultur: Beetprognose, Pflegerunde, Sprechstunde und Erntehinweis. Das Gespräch im Dorf prüft die Freundschaftsprobe.
        var v=Valley.Create(263);var p=new Cell(0,0);  // ↳ Frischer Prüfhof ohne Beet.
        Work(v,v.Order("hoe",p));v.F.Seeds["radish"]=1;Work(v,v.Order("sow",p,"radish"));  // ↳ Genau ein Beet mit Radieschen.
        var bed=v.F.Tiles.Single(t=>t.Crop!="");bed.Soil.SetMoisture(0);  // ↳ Trocken, damit Pflegerunde und Sprechstunde es nennen.
        string outlook=v.Brain.Prepare(new(SiteOutlook.Key,0))!.State.Condition;  // ↳ Lage der Beetprognose.
        string round=v.Brain.Prepare(new("botany.route",0))!.State.Options.Single(o=>o.Id=="all").Label;  // ↳ Ganze Runde der Pflegeplanung.
        string triage=v.Brain.Prepare(new(PlantTriage.Key,0))!.State.Condition;  // ↳ Lage der Sprechstunde.
        Check(outlook.Contains(" · 1 Beet · ",StringComparison.Ordinal)&&  // ↳ Vorher „1 Beete“.
            round.StartsWith("Runde · 1 Beet · ",StringComparison.Ordinal)&&triage.StartsWith("1 Beet mit Befund · ",StringComparison.Ordinal),  // ↳ Vorher „Runde · 1 Beete“ und „1 Beete mit Befund“.
            $"Ein Beet · {outlook} · {round} · {triage}");  // ↳ Nennt alle drei Sätze im Fehlerfall.
        v.F.Items["compost"]=1;string compost=v.Possibilities().Single(x=>x.Key=="feed").Detail;v.F.Items["compost"]=0;  // ↳ Möglichkeiten am Hof mit genau einer Portion Kompost, danach wieder ohne.
        Check(compost=="Vorrat am Hof · 1 Portion.","Eine Portion Kompost · "+compost);  // ↳ Vorher „1 Portionen.“
        for(int i=0;i<16&&!bed.Ready;i++){if(!v.Game.Wet(bed))Work(v,v.Order("water",p));Do(v.Finish());v.FlushNotes();}  // ↳ Bis zur Reife mit Wasser in jeder Nacht.
        v.F.House["carrot"][0]+=v.Capacity-v.Stock-1;  // ↳ Im Lager bleibt genau ein Platz frei.
        string pick=v.ConsultBed(bed.Id)!.FollowUp!.Description;  // ↳ Erntehinweis des Pflanzenrats.
        Check(bed.Ready&&pick.Contains(" · 1 Lagerplatz frei. ",StringComparison.Ordinal),"Ein freier Lagerplatz · "+pick);  // ↳ Vorher „1 Lagerplätze frei“.
        // 2 · Eine Ladung aus dem Fachmarkt.
        var shop=Valley.Create(263);Do(shop.Checkout(shop.QuoteBasket([new("pea",1)])));  // ↳ Eine Saatportion wartet auf die Abholung.
        string haul=shop.Counsel().Single(x=>x.Topic=="pickup").Effect;  // ↳ Rat zur Abholung.
        Check(haul.StartsWith("Geplant ist 1 Ladung über ",StringComparison.Ordinal),"Eine Ladung · "+haul);  // ↳ Vorher „Geplant sind 1 Ladungen“.
        // 3 · Ein Glas, eine Wachsplatte und eine Kerze am Bienenstand.
        var bees=Valley.Create(263);bees.F.Money=1000;int hive=ApiaryTests.Stand(bees);  // ↳ Stand wie in der Imkereiprobe.
        Work(bees,bees.Beekeeping(hive,"bee_buy"));var colony=bees.Colony(hive)!;  // ↳ Ein Volk zieht ein.
        colony.Bees=30000;colony.Stores=Apiary.StoreTarget;colony.Honey=Apiary.SuperLimit;bees.S.Apiary!.Wax=Apiary.PlateGrams;  // ↳ Voller Honigraum und Wachsrest für genau eine Platte.
        bees.F.House["carrot"][0]+=bees.Capacity-bees.Stock-2;  // ↳ Zwei freie Plätze für ein Glas und eine Platte.
        string honey=bees.ActionsAt(hive).Single(a=>a.Key=="bee_harvest").Effect;  // ↳ Weltmenü vor der Ernte.
        Work(bees,bees.Beekeeping(hive,"bee_harvest"));string jar=bees.S.Journal.First(j=>j.Contains("Blütenhonig",StringComparison.Ordinal));  // ↳ Rückmeldung der Ernte im Tagebuch.
        string wick=bees.ActionsAt(hive).Single(a=>a.Key=="bee_candle").Effect;  // ↳ Weltmenü vor dem Kerzenziehen, im Lager ist kein Platz mehr frei.
        Work(bees,bees.Beekeeping(hive,"bee_candle"));string candle=bees.S.Journal.First(j=>j.Contains("Stabkerze",StringComparison.Ordinal));  // ↳ Rückmeldung des Gangs.
        Check(honey.StartsWith("+1 Glas · +1 Wachsplatte · Güte ",StringComparison.Ordinal)&&jar.Contains("  ·  1 Glas Blütenhonig und 1 × Bienenwachs   ·   Güte ",StringComparison.Ordinal)&&  // ↳ Vorher „+1 Gläser · +1 Wachsplatten“ und „1 Gläser Blütenhonig“.
            wick=="+1 Kerze · −1 Wachsplatte"&&candle.Contains("  ·  1 × Stabkerze gezogen   ·   1 Wachsplatte geschmolzen   ·   −",StringComparison.Ordinal),  // ↳ Vorher „+1 Kerzen · −1 Wachsplatten“ und „1 Wachsplatten geschmolzen“.
            $"Bienenstand · {honey} · {jar} · {wick} · {candle}");  // ↳ Nennt alle vier Sätze im Fehlerfall.
        // 4 · Ein Fisch geht an die Teichwirtschaft.
        var pond=Valley.Create(77);pond.F.Money=400;Do(pond.Build("pond",new(1,2)));int water=pond.At(new(1,2))!.Id;  // ↳ Teich wie in der Teichprobe.
        Work(pond,pond.Fish(pond.PreviewFishing(water,"fish_stock","carp",1)));  // ↳ Genau ein Karpfen.
        Work(pond,pond.Fish(pond.PreviewFishing(water,"fish_give","carp",1)));  // ↳ Der ganze Besatz geht ohne Erlös.
        string given=pond.S.Journal.First(j=>j.Contains("Teichwirtschaft",StringComparison.Ordinal));  // ↳ Rückmeldung im Tagebuch.
        Check(given.EndsWith("  ·  1 Fisch unentgeltlich an die Teichwirtschaft abgegeben.",StringComparison.Ordinal),"Ein Fisch · "+given);  // ↳ Vorher „1 Fische“.
        // 5 · Eine Linie, eine Hofsorte und eine freie Saatportion für das Gasthaus.
        var show=ShowTests.Farm(19);var own=ShowTests.Bred(show,"pea",2);Do(show.NameLine(own.Id,"Talperle"));  // ↳ Eigene Erbse mit Namen wie in der Schauprobe.
        string book=show.Possibilities().Single(x=>x.Key=="breeding").Detail;  // ↳ Möglichkeiten am Hof zum Zuchtbuch.
        Do(show.Finish());Do(show.Finish());int lot=ShowTests.Supply(show,"pea",0,2);  // ↳ Am Schautag liegt eine Erbse dieser Linie im Lager.
        show.S.Lots[^1]=show.S.Lots[^1] with{Line=own.Id};Do(show.EnterShow("frucht",lot));  // ↳ Die Schau lädt ins Gasthaus ein.
        Work(show,show.Order("hoe",new Cell(0,0)));string inn=show.PreviewInn(own.Id)!.Advice;  // ↳ Mit leerem Beet nennt der Brief die freie Saat.
        Check(book.StartsWith("1 Linie im Zuchtbuch, 1 Saatposten mit Vorrat, 1 Hofsorte.",StringComparison.Ordinal)&&  // ↳ Vorher „1 Linien“ und „1 Hofsorten“.
            inn=="Für diese Linie ist 1 Saatportion frei. Prüfe Beet und Saatbedarf.",$"Zuchtbuch · {book} · {inn}");  // ↳ Vorher „sind 1 Saatportionen frei“.
        // 6 · Eine Frucht nach starkem Blütenfrost, die eine Woche später fällt.
        var trees=WindfallTests.Plant();var orchard=trees.V;var apple=orchard.Fruit(trees.Early)!;  // ↳ Discovery mit Bestäuber am Morgen nach dem ersten Fallen.
        (orchard.S.Frost??=new()).Rule=3;apple.Frost=2;  // ↳ Strenge Frostregel und zwei Frostnächte auf den Blüten, vier der fünf Früchte fehlen.
        for(int i=0;i<30&&apple.Fruit==0;i++){apple.Moisture=4;Do(orchard.Finish());}  // ↳ Bis zum nächsten Ansatz, der Baum bleibt feucht.
        string ripe=orchard.F.Reports[^1].Log.Events.Single(e=>e.Contains("weniger nach Blütenfrost",StringComparison.Ordinal));  // ↳ Meldung des Ansatzes.
        for(int i=0;i<10&&apple.Fruit>0;i++){apple.Moisture=4;Do(orchard.Finish());}  // ↳ Niemand pflückt, nach einer Woche fällt der Apfel.
        bool fallen=orchard.F.Reports[^1].Log.Events.Contains("1 Apfel ist vom Baum gefallen und liegt darunter.");  // ↳ Meldung des Fallens.
        Check(ripe=="Apfelernte bereit   ·   1 Frucht   ·   4 weniger nach Blütenfrost"&&fallen,  // ↳ Vorher „1 Früchte“ und „1 Äpfel sind vom Baum gefallen und liegen darunter“.
            $"Eine Frucht · {ripe} · "+string.Join(" / ",orchard.F.Reports[^1].Log.Events));  // ↳ Nennt den Tagesbericht im Fehlerfall.
        Console.WriteLine("OK ZÄHLTEXTE AM HOF · ein Beet in Beetprognose, Pflegerunde und Sprechstunde, 1 Lagerplatz frei, Geplant ist 1 Ladung, "+  // ↳ Eigene Zeile für das Register.
            "+1 Glas · +1 Wachsplatte, 1 Glas Blütenhonig, +1 Kerze · −1 Wachsplatte, 1 Wachsplatte geschmolzen, 1 Fisch abgegeben, "+  // ↳ Imkerei und Teich.
            "1 Linie im Zuchtbuch und 1 Hofsorte, Für diese Linie ist 1 Saatportion frei, 1 Frucht nach Blütenfrost und 1 Apfel gefallen, Vorrat am Hof · 1 Portion Kompost");  // ↳ Zuchtbuch, Gasthaus, Obstbaum und Kompost.
    }  // ↳ Ende von FarmCounts
    // Ernteversicherung. A night's premium is exactly what the forecast announced. The harvest of an insured
    // bed shows its drought damage, valued at the base price against the same bed without its dry nights.
    static void SplitHarvest(){  // ↳ Prüft die vollständige Ernterunde mit und ohne Stopp zwischen mehreren Körben.
        foreach(bool dry in new[]{false,true}){  // ↳ Nutzt denselben Hof einmal mit genügend Wasser und einmal mit drei trockenen Nächten.
            var farm=Valley.Create(1);Do(farm.SetDryRule(3));Do(farm.TakeCover());  // ↳ Schließt die Police vor der ersten Aussaat ab.
            Work(farm,farm.PrepareBeds([new(0,0),new(8,0),new(8,4),new(0,4)],PlotStyle.Polygon));  // ↳ Legt 32 m² Freiland für acht Portionen an.
            var site=farm.S.Sites.Single(x=>x.Kind=="bed");  // ↳ Alle Körbe stammen aus demselben Beet.
            Work(farm,farm.Buy("radish",8-farm.F.Seeds["radish"]));  // ↳ Kauft den fehlenden Teil der Saat mit der Hofkasse.
            Work(farm,farm.Order("sow",site.At,"radish"));  // ↳ Sät die gesamte Fläche in einem Arbeitsgang.
            var tile=farm.F.Find(site.Id)!;  // ↳ Beobachtet den tatsächlichen Reifezustand ohne Eingriff ins Wetter.
            for(int i=0;i<16&&!tile.Ready;i++){  // ↳ Wartet höchstens sechzehn Nächte auf die Reife.
                if((!dry||farm.History(tile)!.Thirst>=3)&&!farm.Game.Wet(tile))Work(farm,farm.Order("water",site.At));  // ↳ Beendet den Wassermangel nach drei Stressnächten.
                Do(farm.Finish());farm.FlushNotes();  // ↳ Lässt Wetter, Wachstum und Versicherung regulär abrechnen.
            }  // ↳ Ende der Kultur bis zur Reife
            int units=dry?7:8;  // ↳ Ein Stück geht bei Trockenheit verloren.
            var claim=farm.ClaimFor(tile);  // ↳ Merkt den vollständigen Anspruch vor dem ersten Gang.
            Check(tile.Ready&&farm.Game.HarvestUnits(tile)==units&&farm.Balance().Growing==32,"Ertrag und Saatwert vor der ersten Ladung");  // ↳ Acht Portionen zu je vier Euro liegen im Beet.
            Check(dry?claim is {Units:7,Lost:1,From:1,To:0,Damage:26.4m,Paid:18.48m}:claim==null,"Ein Stück Verlust und sieben Güteabzüge oder unbeschädigte Ernte");  // ↳ 70 Prozent von 11 € plus siebenmal 2,20 €.
            foreach(int route in new[]{0,1,2}){  // ↳ Vergleicht Durchlauf, Laden unterwegs und Abbruch mit späterem Neustart.
                var v=Reload(farm);decimal cash=v.F.Money;  // ↳ Jede Variante beginnt mit derselben erntereifen Fläche.
                Do(v.Order("harvest",site.At));  // ↳ Beauftragt die Ernte im Spiel.
                for(int i=0;i<8000&&v.Busy&&v.Stock==0;i++)v.Advance(.05);  // ↳ Hält unmittelbar nach der ersten Ladung an.
                var rest=v.F.Find(site.Id)!;  // ↳ Der Rest steht noch im Freiland.
                Check(v.Stock==2&&rest.PickedCrop==2&&v.Game.HarvestUnits(rest)==units-2&&v.ClaimFor(rest)==claim,"Voller Anspruch und nur offene Menge auf dem Beet");  // ↳ Verhindert eine doppelte Mengenprognose.
                Check(v.Cover!.Cases==0&&v.F.Money==cash&&v.S.Dry!.Lost==0,"Erste Ladung ohne Erstattung oder Verlustbuchung");  // ↳ Nur der letzte Gang darf die Kulturrunde abschließen.
                Check(v.Balance().Goods==Euro.Round(64m/units)&&v.Balance().Growing==32-v.Balance().Goods,"Anteilig gebundene Saatkosten");  // ↳ Der Restwert bleibt bis zur Ernte auf dem Beet.
                if(route==2){v.Cancel();Wait(v);}  // ↳ Beendet nur den begonnenen Heimweg.
                if(route!=0)v=Reload(v);  // ↳ Lädt mit laufendem oder abgebrochenem Ernteauftrag.
                if(route==2)Do(v.Order("harvest",site.At));  // ↳ Setzt nach dem Abbruch nur die noch stehende Menge fort.
                Wait(v);Audit(v);v=Reload(v);  // ↳ Prüft die Bilanz und die tatsächlich gespeicherten Abrechnungen.
                Check(v.Stock==units&&v.F.Money==cash+(claim?.Paid??0)&&v.S.Dry!.Lost==(dry?1:0),"Eine Erstattung und ein Verlust je geschädigter Runde");  // ↳ Schließt doppelte Zahlungen beim Neustart aus.
                Check(dry?v.Cover is {Cases:1,Claims:18.48m}&&v.Cover.Recent.Single()==claim:v.Cover is {Cases:0,Claims:0},"Erstattungsbeleg nach Laden");  // ↳ Prüft den unveränderten Gesamtbeleg und die unbeschädigte Gegenprobe.
                Check(v.Balance() is {Growing:0,Goods:32}&&v.S.Lots.Sum(v.CostOf)==32,"Vollständiger Kostenübergang einschließlich Centrest");  // ↳ Auch bei sieben Stück gehen keine Cent verloren.
                if(dry)continue;  // ↳ Acht gleichwertige Stücke erlauben den exakten Vergleich beim Teilverkauf.
                Check(v.StandCosts("radish",1,2)?.Cost==8,"Zwei Radieschen zu vier Euro Herstellkosten");  // ↳ Der erste Korb trägt nur seinen eigenen Anteil.
                Sell(v,v.S.Lots.First());Audit(v);  // ↳ Verkauft nur die erste Zweiercharge.
                Check(v.ProductResultOf("radish") is {Sold:2,Cost:8,Stored:6,StoredCost:24}&&v.StandCosts("radish",1,2)?.Cost==8,"Restbestand und nächster Korb nach Teilverkauf");  // ↳ Prüft die Kosten vor dem nächsten Verkauf erneut.
            }  // ↳ Ende der drei Arbeitswege
        }  // ↳ Ende der beiden Wasserverläufe
        Console.WriteLine("OK ERNTEKÖRBE · 32 m² · 7 Stück und ein Verlust · 18,48 € einmalig · Durchlauf, Laden und Abbruch · 8 € verkauft, 24 € im Lager");  // ↳ Meldet die vollständig geprüften Varianten.
    }  // ↳ Ende von SplitHarvest
    // Ernteversicherung nach Teilernte (Codeprüfung vom 20.12.). Wird nach einigen Körben der Rest gerodet, bleibt der
    // Anspruch für die gepflückten Stück: ihr Güteverlust und ihr abgerundeter Anteil an den fehlenden Stück. Räumen bringt
    // nie mehr als die volle Ernte, Räumen ohne Ernte nichts. Die Erstattung kommt einmal, auch nach dem Laden.
    public static void PartialCover(){  // ↳ Gehört auch zum Kurzlauf --preisschutz, weil Geld über einen weiteren Handgriff den Hof erreicht.
        var farm=Valley.Create(1);Do(farm.SetDryRule(3));Do(farm.TakeCover());  // ↳ Derselbe trockene Hof wie in SplitHarvest, Police vor der Aussaat.
        Work(farm,farm.PrepareBeds([new(0,0),new(8,0),new(8,4),new(0,4)],PlotStyle.Polygon));  // ↳ 32 m² brauchen mehrere Körbe.
        var site=farm.S.Sites.Single(x=>x.Kind=="bed");  // ↳ Alle Körbe stammen aus demselben Beet.
        Work(farm,farm.Buy("radish",8-farm.F.Seeds["radish"]));  // ↳ Saat für die ganze Fläche.
        Work(farm,farm.Order("sow",site.At,"radish"));  // ↳ Sät die Fläche in einem Gang.
        var tile=farm.F.Find(site.Id)!;  // ↳ Das versicherte Beet.
        for(int i=0;i<16&&!tile.Ready;i++){  // ↳ Höchstens sechzehn Nächte bis zur Reife.
            if(farm.History(tile)!.Thirst>=3&&!farm.Game.Wet(tile))Work(farm,farm.Order("water",site.At));  // ↳ Erst nach drei trockenen Nächten gießen.
            Do(farm.Finish());farm.FlushNotes();  // ↳ Wetter, Wachstum und Beitrag rechnen regulär ab.
        }  // ↳ Ende der Kultur bis zur Reife
        var whole=farm.ClaimFor(tile);  // ↳ Der Anspruch bei voller Ernte.
        Check(tile.Ready&&whole is {Units:7,Lost:1,From:1,To:0,Damage:26.4m,Paid:18.48m},"Trockenes Beet mit vollem Anspruch · "+whole);  // ↳ Wie in SplitHarvest.
        var bare=Reload(farm);decimal before=bare.F.Money;  // ↳ Gegenprobe ohne jede Ernte.
        Check(bare.ClaimFor(bare.F.Find(site.Id)!,true)==null,"Ohne Ernte kein Anspruch beim Räumen");  // ↳ Wer ohne Ernte räumt, verwirft die Kultur selbst.
        Work(bare,bare.Order("uproot",site.At));Audit(bare);  // ↳ Rodet die volle Kultur.
        Check(bare.F.Money==before&&bare.Cover is {Cases:0,Claims:0}&&bare.F.Find(site.Id)!.Crop=="","Roden ohne Ernte ohne Erstattung");  // ↳ Keine Buchung.
        var paid=new List<string>();  // ↳ Sammelt die Beträge für die Meldung.
        foreach(int loads in new[]{1,2}){  // ↳ Einmal nach dem ersten, einmal nach dem zweiten Korb roden.
            var v=Reload(farm);decimal cash=v.F.Money;  // ↳ Jede Variante beginnt mit derselben erntereifen Fläche.
            Do(v.Order("harvest",site.At));  // ↳ Beauftragt die Ernte im Spiel.
            for(int i=0;i<16000&&v.Busy&&v.F.Find(site.Id)!.PickedCrop<2*loads;i++)v.Advance(.05);  // ↳ Hält nach dem gewünschten Korb an.
            v.Cancel();Wait(v);v=Reload(v);  // ↳ Der begonnene Heimweg endet, weitere Gänge entfallen.
            var rest=v.F.Find(site.Id)!;int picked=rest.PickedCrop;  // ↳ Der Rest steht noch im Freiland.
            var share=v.ClaimFor(rest,true);  // ↳ Anspruch, wenn der Rest jetzt geräumt wird.
            decimal damage=2.2m*picked,due=Euro.Round(damage*CropCover.Share);  // ↳ Güteverlust je gepflücktem Stück, das fehlende Stück liegt zu 2/7 oder 4/7 im Rest.
            Check(picked==2*loads&&v.Stock==picked&&rest.RemainingCrop==7-picked&&v.ClaimFor(rest)==whole,$"Nach {loads} Korb: {picked} gepflückt, voller Anspruch bei voller Ernte");  // ↳ Die bisherige Rechnung bleibt.
            Check(share is {Units:var u,Lost:0,From:1,To:0}&&u==picked&&share.Damage==damage&&share.Paid==due&&due<whole!.Paid,$"Anteil nach {loads} Korb · {share}");  // ↳ Nie mehr als bei voller Ernte.
            Check(v.Cover is {Cases:0}&&v.F.Money==cash,"Vor dem Roden keine Erstattung");  // ↳ Die Körbe allein zahlen nichts.
            Work(v,v.Order("uproot",site.At));Audit(v);  // ↳ Rodet den Rest über den gewöhnlichen Auftrag.
            string note=$"Ernteversicherung · Radieschen von Beet {site.Id}: Schaden durch Trockenheit {Euro.Show(damage)}, Erstattung {Euro.Show(due)}.";  // ↳ Dieselbe Hofpost wie bei der letzten Pflückung.
            Check(v.F.Money==cash+due&&v.Cover is {Cases:1}&&v.Cover.Claims==due&&v.Cover.Recent.Single()==share&&v.F.Log.Events.Contains(note)&&v.F.Find(site.Id)!.Crop=="",$"Erstattung beim Roden nach {loads} Korb");  // ↳ Einmal gebucht, Beet geräumt.
            v=Reload(v);Wait(v);  // ↳ Laden zahlt nichts nach.
            Check(v.F.Money==cash+due&&v.Cover is {Cases:1}&&v.Cover.Claims==due&&v.Balance().Unexplained==0,"Nach dem Laden keine zweite Erstattung");  // ↳ Die Buchung steht im Kassenbuch.
            paid.Add($"nach {picked} Stück {Euro.Show(due)}");  // ↳ Für die Meldung.
        }  // ↳ Ende der beiden Rodungszeitpunkte
        Console.WriteLine($"OK VERSICHERUNG NACH TEILERNTE · 32 m² Radieschen, volle Ernte {Euro.Show(whole!.Paid)} · Rest gerodet {string.Join(", ",paid)}, ohne Ernte nichts · einmal gebucht, auch nach Laden");  // ↳ Meldet die geprüften Rodungen.
    }  // ↳ Ende von PartialCover

    static void FrostCover(){  // ↳ Wächst bis zur Ernte über einen echten Jahreswechsel mit Spätfrost.
        var v=Valley.Create(263);  // ↳ Gleiche Periode und Lage wie in der Klima-Gegenprobe.
        Do(v.SetChainRules(0,0,0));  // ↳ Übrige Deckungen sind für die Rechnung zunächst aus.
        Check(!v.TakeCover(true).Ok&&v.Cover==null,"Ohne Spätfrost keine Zusatzdeckung");  // ↳ Ablehnung hinterlässt keinen Vertrag.
        Do(v.SetFrostRule(1));Do(v.TakeCover(true));  // ↳ Nur die erste Spätfroststufe wählen.
        Check(v.FrostPremiumRate(1)==0&&v.FrostPremiumRate(56)==0&&v.FrostPremiumRate(57)==.005m&&v.FrostPremiumRate(71)==0,"Schonzeit und Kalenderwechsel");  // ↳ Nacht 56 führt zum Frühling, das Risiko wirkt ab Nacht 57.
        for(int d=1;d<=56;d++){v.F.Forecast=d%3==0?"rain":"cloud";Do(v.Finish());}  // ↳ Keine verkürzte Saison durch einen Testeingriff.
        v=Reload(v);Check(v.Insured&&v.Cover!.Frost&&v.Cover.Premiums==0,"Frostvertrag ohne Beitrag im ersten Jahr");  // ↳ Der Schutz läuft ohne belegtes Freiland weiter.
        Cell p=new(0,0);Work(v,v.Buy("tomato"));Sow(v,p,"tomato");  // ↳ Die wärmeliebende Kultur reagiert auf die erste Frostnacht.
        int id=v.At(p)!.Id;Tile Bed(Valley x)=>x.F.Find(id)!;  // ↳ Nach dem Laden die gültige Instanz suchen.
        decimal nightly=Math.Max(.01m,Euro.Round(Planting.For(Bed(v)).Yield*Valley.Content.Goods["tomato"].Base*.005m));  // ↳ Erwartete Kosten unabhängig vom Tarifweg.
        int nights=0;bool blocked=false;  // ↳ Zählt tatsächlich beitragspflichtige Nächte und die Warnprobe.
        while(!Bed(v).Ready&&nights<18){  // ↳ Die Nacht der Reife wird wie die übrigen Wachstumsnächte gebucht.
            var quote=v.Forecast(1).Days[0].Cover;  // ↳ Vergleicht Kassenplan und echte Abbuchung.
            decimal expected=v.F.Season==0?nightly:0m;  // ↳ Der Sommer bleibt selbst bei fortbestehendem Frostschaden beitragsfrei.
            Check(quote==expected&&v.CoverTonight==expected,$"Heute Nacht {v.F.Day} {quote} statt {expected}");  // ↳ Abweichungen zeigen den falschen Abend.
            if(!blocked&&v.FrostTonight.Stage>0){  // ↳ Prüft die verbotene Nachversicherung im zweiten Frühling.
                var late=Reload(v);Do(late.EndCover());  // ↳ Die Vergleichspolice wird vor der Frostnacht beendet.
                Check(!late.TakeCover(true).Ok&&!late.Insured&&late.CoverBlock(true)!.Contains("Frost"),"Nicht während der Warnung abschließen");blocked=true;  // ↳ Kein nachträglicher Wiedereinstieg.
            }  // ↳ Ende Warnprobe.
            v.F.Forecast="sun";Do(v.Finish());nights++;  // ↳ Klare Nächte senken die Temperatur.
            Check(v.F.Reports[^1].Log.Expense.GetValueOrDefault(CropCover.Premium)==expected,"Frostbeitrag einmal abgebucht");  // ↳ Der Tagesbericht ist die unabhängige Kassenquelle.
            if(!Bed(v).Ready&&!v.Game.Wet(Bed(v)))Work(v,v.Order("water",p));  // ↳ Hält den Trockenstress aus der Frostprobe heraus.
        }  // ↳ Ende der Kultur.
        v=Reload(v);var bed=Bed(v);var toll=v.FrostToll(bed);  // ↳ Prüft die alte Historie unmittelbar vor der Ernte.
        Check(bed.Ready&&blocked&&toll.Missing>0&&v.CoverTonight==0,$"Spätfrost am reifen Beet {toll} nach {nights} Nächten");  // ↳ Nur echte Frostfolgen erlauben eine Erstattung.
        var compare=Reload(v);var other=Bed(compare);compare.History(other)!.Frost=0;  // ↳ Lässt alle anderen Pflanzen- und Standortwerte unverändert.
        decimal Value(Valley x,Tile t)=>x.Game.HarvestUnits(t)*Valley.CoverPrice(t.Crop,x.Game.Grade(t));  // ↳ Stellt die beiden vollständigen Ernten gegenüber.
        decimal damage=Value(compare,other)-Value(v,bed),paid=Euro.Round(damage*.70m);  // ↳ 70 Prozent des belegten Gesamtausfalls.
        var claim=v.ClaimFor(bed);  // ↳ Vor der Ernte nur lesen.
        Check(claim is {Cause:CoverCause.Frost}&&claim.Damage==damage&&claim.Paid==paid&&paid>0&&v.Cover!.Cases==0,"Genauer Frostschaden ohne Buchung");  // ↳ Kein Vorgriff auf den letzten Korb.
        var old=Reload(v);old.Cover!.Frost=false;  // ↳ Ebenfalls reif, aber ohne den optionalen Tarif.
        Check(Reload(old).ClaimFor(Bed(old))==null,"Die Grunddeckung zahlt keinen Frostschaden");  // ↳ Frühere Verträge bleiben unverändert.
        var storm=Reload(v);Do(storm.SetWetRule(3));storm.History(Bed(storm))!.Hail=2;  // ↳ Stärkerer gleichzeitig wirkender Hagel ist ausgeschlossen.
        Check(storm.ClaimFor(Bed(storm))==null,"Kein doppelter Anspruch für denselben Verlust durch Hagel");  // ↳ Keine Addition konkurrierender Schäden.
        decimal money=v.F.Money;Reap(v,p);v=Reload(v);  // ↳ Die Auszahlung muss über die normale Ernte laufen.
        Check(v.F.Money==money+paid&&v.Cover is {Cases:1} c&&c.Claims==paid&&c.Recent.Single()==claim&&v.F.Log.Income[CropCover.Payout]==paid,"Frost einmal bezahlt und gespeichert");  // ↳ Kassenbuch, geschützter Verlauf und Guthaben abgleichen.
        Check(CropCover.Tariff(9.99m,0)==0&&CropCover.Tariff(10,0)==-10&&CropCover.Tariff(10,10)==0&&CropCover.Tariff(10,10.01m)==10&&v.CoverAdjustment==0,"Erfahrung nur für den nächsten Abschluss");  // ↳ Kein Tarifwechsel im laufenden Vertrag.
        Reject(v,x=>x.Cover!.Adjustment=20,"Unbekannte Beitragsstufe");  // ↳ Ein fehlerhafter Speicherwert verändert keine Buchung.
        Console.WriteLine($"OK FROSTPOLICE · {nights} Wachstumsnächte, {Euro.Show(damage)} Schaden, {Euro.Show(paid)} einmal erstattet, Hagel und alte Police ohne Zusatzanspruch");  // ↳ Dokumentiert ausschließlich die geprüfte Partie.
    }  // ↳ Ende FrostCover.
    static void Cover(){  // ↳ Definiert die Aktion Cover
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var goods=Valley.Content.Goods;  // ↳ Initialisiert goods mit Valley.Content.Goods
        Check(v.Cover==null&&v.CoverTonight==0&&v.CoveredBeds==0&&v.Forecast().Fixed==0,"ohne Police");  // ↳ Prüft „ohne Police“
        Do(v.SetDryRule(0));Do(v.SetWetRule(0));  // ↳ Ruft Do mit v.SetDryRule(0) auf
        Check(!v.TakeCover().Ok&&v.CoverBlock()!.Contains("Aus")&&v.Cover==null,"ohne Wetterregeln keine Police");  // ↳ Prüft „ohne Wetterregeln keine Police“
        // Rain until wet days begin. Then no new contract is taken either.
        var rainy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert rainy mit ValleyStore.Decode(ValleyStore.Encode(v))
        Do(rainy.SetWetRule(2));  // ↳ Ruft Do mit rainy.SetWetRule(2) auf
        Check(rainy.CoverBlock()==null,"Police allein gegen Staunässe möglich");  // ↳ Prüft „Police allein gegen Staunässe möglich“
        for(int n=0;n<8&&rainy.WetStage==0;n++){rainy.F.Forecast="rain";rainy=Night(rainy);}  // ↳ Wiederholt den Schritt, solange n<8&&rainy.WetStage==0
        Check(rainy.WetStage>0&&!rainy.TakeCover().Ok&&rainy.CoverBlock()!.Contains("nasser Tage")&&rainy.Cover==null,"Annahmestopp an nassen Tagen");  // ↳ Prüft „Annahmestopp an nassen Tagen“
        Do(v.SetDryRule(2));  // ↳ Ruft Do mit v.SetDryRule(2) auf
        static decimal Price(string k,int q)=>Euro.Round(Valley.Content.Goods[k].Base*(q==0?.8m:q==1?1:1.35m));  // ↳ Definiert die lokale Funktion Price
        static decimal Premium(string k,int density)=>  // ↳ Definiert die lokale Funktion Premium
            Math.Max(.01m,Euro.Round(Planting.For(Valley.Content.Goods[k],density).Yield*Price(k,1)*.01m));  // ↳ Ruft Math.Max auf
        Tile Bed(Valley w,Cell p)=>w.F.Find(w.At(p)!.Id)!;  // ↳ Definiert die lokale Funktion Bed
        void Plant(Cell p,string crop,int density=0){  // ↳ Definiert die lokale Funktion Plant
            if(v.At(p)==null)Work(v,v.Order("hoe",p));  // ↳ Ruft Work auf, falls v.At(p)==null
            Work(v,v.Order("sow",p,crop,density));  // ↳ Ruft Work auf
        }  // ↳ Ende von Plant
        // A bed sown the day before the policy stays uninsured for its whole round.
        Cell early=new(0,0),fine=new(2,0),dense=new(4,0);  // ↳ Legt early, fine, dense vom Typ Cell an
        Sow(v,early);  // ↳ Ruft Sow auf
        v.F.Forecast="sun";v=Night(v);  // ↳ Setzt v.F.Forecast auf "sun"
        Do(v.TakeCover());  // ↳ Ruft Do mit v.TakeCover() auf
        Check(v.Cover is {Since:2,Ended:0,Running:true}&&!v.TakeCover().Ok&&!v.Covered(Bed(v,early))&&v.CoverTonight==0,"früheres Beet bleibt unversichert");  // ↳ Prüft „früheres Beet bleibt unversichert“
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
        copy.History(Bed(copy,early))!.Thirst=3;  // ↳ Setzt copy.History(Bed(copy,early))!… auf 3
        Check(copy.DryToll(Bed(copy,early)).Grade<0&&copy.ClaimFor(Bed(copy,early))==null,"Trockenschaden vor Vertragsbeginn ohne Erstattung");  // ↳ Prüft „Trockenschaden vor Vertragsbeginn ohne Erstattung“
        // Dry weather until the dry days begin. Then no new contract is taken.
        for(int n=0;n<12&&v.DryStage==0;n++){  // ↳ Wiederholt den Schritt, solange n<12&&v.DryStage==0
            if(Bed(v,early).Ready)Reap(v,early);  // ↳ Ruft Reap auf, falls Bed(v,early).Ready
            v.F.Forecast="sun";v=Night(v);  // ↳ Setzt v.F.Forecast auf "sun"
        }  // ↳ Ende von Zählschleife
        Check(v.DryStage>0,"keine trockenen Tage");  // ↳ Prüft „keine trockenen Tage“
        var late=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert late mit ValleyStore.Decode(ValleyStore.Encode(v))
        Do(late.EndCover());  // ↳ Ruft Do mit late.EndCover() auf
        Check(late.Cover is {Running:false} ended&&ended.Ended==late.F.Day&&!late.TakeCover().Ok&&late.CoverBlock()!.Contains("trockener Tage"),"Annahmestopp in trockenen Tagen");  // ↳ Prüft „Annahmestopp in trockenen Tagen“
        // Two insured beds without water: a radish loses its grade, a dense carrot a piece.
        Plant(fine,"radish");  // ↳ Ruft Plant auf
        int held=v.F.Seeds.GetValueOrDefault("carrot");  // ↳ Initialisiert held mit v.F.Seeds.GetValueOrDefault("carrot")
        if(held<2)Do(v.Buy("carrot",2-held));  // ↳ Ruft Do mit v.Buy("carrot",2-held) auf, falls held<2
        Plant(dense,"carrot",1);  // ↳ Ruft Plant auf
        decimal tonight=Premium("radish",0)+Premium("carrot",1);  // ↳ Initialisiert tonight mit Premium("radish",0)+Premium("carrot",1)
        var plan=v.Forecast();  // ↳ Initialisiert plan mit v.Forecast()
        Check(v.CoveredBeds==2&&v.CoverTonight==tonight&&plan.Days[0].Cover==tonight&&plan.Days[0].Fixed==tonight&&  // ↳ Prüft „Beitrag in der Prognose“
            plan.Days[0].Low==v.F.Money-tonight&&string.Join(" ",v.ExplainForecast(plan)).Contains("Ernteversicherung"),"Beitrag in der Prognose");  // ↳ Verknüpft die Teilausdrücke mit ==
        // With the rule Dauerregen the premium adds the risk of waterlogging, weighted by soil and drainage.
        var soaked=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert soaked mit ValleyStore.Decode(ValleyStore.Encode(v))
        Do(soaked.SetWetRule(2));  // ↳ Ruft Do mit soaked.SetWetRule(2) auf
        decimal wetPremium=0,drainedPremium=0;  // ↳ Legt wetPremium, drainedPremium vom Typ decimal an
        foreach(var p in new[]{fine,dense}){  // ↳ Verarbeitet jedes p aus new[]{fine,dense}
            var bed=Bed(soaked,p);  // ↳ Initialisiert bed mit Bed(soaked,p)
            int tolerance=soaked.DrainageOf(bed);  // ↳ Initialisiert tolerance mit soaked.DrainageOf(bed)
            decimal value=Planting.For(Valley.Content.Goods[bed.Crop],bed.Crop=="carrot"?1:0).Yield*Price(bed.Crop,1);  // ↳ Initialisiert value mit Planting.For(Valley.Content.Goods[bed.Crop…
            decimal expected=Math.Max(.01m,Euro.Round(value*(.01m+.01m*(tolerance<=0?1.5m:tolerance==1?1:tolerance==2?.5m:0))));  // ↳ Initialisiert expected mit den größeren Wert aus (.01m,Euro.Round(value*(.01m+.01m*…
            Check(soaked.CoverPremium(bed)==expected&&expected>=Premium(bed.Crop,bed.Crop=="carrot"?1:0),$"Beitrag mit Staunässe am Beet {bed.Id}: {soaked.CoverPremium(bed)} statt {expected}");  // ↳ Prüft soaked.CoverPremium(bed)=…
            wetPremium+=expected;  // ↳ Ergänzt wetPremium um expected
            int at=soaked.S.Wet!.Drained.BinarySearch(bed.Id);  // ↳ Initialisiert at mit soaked.S.Wet!.Drained.BinarySearch(bed.Id)
            if(at<0)soaked.S.Wet.Drained.Insert(~at,bed.Id);  // ↳ Ruft Insert auf, falls at<0
            Check(soaked.DrainageOf(bed)==Math.Min(3,tolerance+2)&&soaked.CoverPremium(bed)<expected||tolerance>=3,$"Drainage senkt den Beitrag am Beet {bed.Id}");  // ↳ Prüft soaked.DrainageOf(bed)==Math.Min…
            drainedPremium+=soaked.CoverPremium(bed);  // ↳ Ergänzt drainedPremium um soaked.CoverPremium(bed)
        }  // ↳ Ende von Schleife über new[]{fine,dense}
        Check(soaked.CoverTonight==drainedPremium&&wetPremium>tonight&&drainedPremium<wetPremium,"Beitrag gegen Staunässe nach Boden und Drainage");  // ↳ Prüft „Beitrag gegen Staunässe nach Boden und Drainage“
        decimal premiums=v.Cover!.Premiums;  // ↳ Initialisiert premiums mit v.Cover!.Premiums
        bool lapsed=false;  // ↳ Initialisiert lapsed mit false
        for(int n=0;n<10&&(v.History(Bed(v,fine))!.Thirst<2||v.History(Bed(v,dense))!.Thirst<3);n++){  // ↳ Wiederholt den Schritt, solange n<10&&(v.History(Bed(v,fine))!.Thirst<2||v…
            decimal planned=v.Forecast(1).Days[0].Cover;  // ↳ Initialisiert planned mit v.Forecast(1).Days[0].Cover
            if(!lapsed){  // ↳ Führt den Zweig aus, wenn !lapsed
                // Without the money for the premium the policy ends that night, without debt.
                var poor=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert poor mit ValleyStore.Decode(ValleyStore.Encode(v))
                decimal cash=poor.F.Money;  // ↳ Initialisiert cash mit poor.F.Money
                poor.F.Money=0;  // ↳ Setzt poor.F.Money auf 0
                Do(poor.Finish());  // ↳ Ruft Do mit poor.Finish() auf
                Check(poor.Cover is {Running:false} gone&&gone.Ended==poor.F.Day-1&&poor.F.Reports[^1].Log.Expense.GetValueOrDefault(CropCover.Premium)==0&&  // ↳ Prüft „Police endet ohne Beitrag“
                    poor.F.Reports[^1].Money==0&&!poor.Covered(Bed(poor,fine))&&poor.CoverTonight==0,"Police endet ohne Beitrag");  // ↳ Verknüpft die Teilausdrücke mit ==
                Audit(Reload(poor),-cash);  // ↳ Ruft Audit auf
                lapsed=true;  // ↳ Setzt lapsed auf true
            }  // ↳ Ende von Bedingung !lapsed
            v.F.Forecast="sun";v=Night(v);  // ↳ Setzt v.F.Forecast auf "sun"
            Check(planned>0&&v.F.Reports[^1].Log.Expense.GetValueOrDefault(CropCover.Premium)==planned,$"Beitrag der Nacht {v.F.Day-1} wie vorhergesagt");  // ↳ Prüft planned>0&&v.F.Reports[^1].Log…
        }  // ↳ Ende von Zählschleife
        Check(v.History(Bed(v,fine))!.Thirst>=2&&v.History(Bed(v,dense))!.Thirst>=3&&v.Cover!.Premiums>premiums,"Trockennächte ohne Wasser");  // ↳ Prüft „Trockennächte ohne Wasser“
        // Watered again until both beds are ripe.
        for(int n=0;n<12&&!(Bed(v,fine).Ready&&Bed(v,dense).Ready);n++){  // ↳ Wiederholt den Schritt, solange n<12&&!(Bed(v,fine).Ready&&Bed(v,dense)…
            foreach(var p in new[]{fine,dense})if(!Bed(v,p).Ready&&!v.Game.Wet(Bed(v,p)))Work(v,v.Order("water",p));  // ↳ Verarbeitet jedes p aus new[]{fine,dense}
            v=Night(v);  // ↳ Setzt v auf Night(v)
        }  // ↳ Ende von Zählschleife
        Check(Bed(v,fine).Ready&&Bed(v,dense).Ready,"Beete werden nicht reif");  // ↳ Prüft „Beete werden nicht reif“
        // The damage against the same bed without dry nights, as the game itself grows it.
        decimal paidOut=0;int pieces=0,rotCases=0;  // ↳ Initialisiert paidOut mit 0
        foreach(var p in new[]{fine,dense}){  // ↳ Verarbeitet jedes p aus new[]{fine,dense}
            var bed=Bed(v,p);  // ↳ Initialisiert bed mit Bed(v,p)
            var sound=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert sound mit ValleyStore.Decode(ValleyStore.Encode(v))
            sound.History(Bed(sound,p))!.Thirst=0;  // ↳ Setzt sound.History(Bed(sound,p))!… auf 0
            int n=v.Game.HarvestUnits(bed),q=v.Game.Grade(bed),n0=sound.Game.HarvestUnits(Bed(sound,p)),q0=sound.Game.Grade(Bed(sound,p));  // ↳ Legt n, q, n0, q0 vom Typ int an
            decimal damage=n0*Price(bed.Crop,q0)-n*Price(bed.Crop,q),paid=Euro.Round(damage*CropCover.Share);  // ↳ Legt damage, paid vom Typ decimal an
            var expected=new CoverClaim(v.F.Day,bed.Id,bed.Crop,n,n0-n,q0,q,damage,paid);  // ↳ Initialisiert expected mit ein neues Objekt vom Typ CoverClaim
            Check(damage>0&&v.ClaimFor(bed)==expected,$"Schaden am Beet {bed.Id}: {v.ClaimFor(bed)} statt {expected}");  // ↳ Prüft damage>0&&v.ClaimFor(bed)=…
            // Fäulnis aus Staunässe ist mitversichert. Trockenstress und Fäulnis treffen eine Ernte nur
            // einmal mit dem stärkeren Verlust: Nachgerechnet wird gegen dieselbe Ernte ohne beide.
            foreach(int rot in new[]{1,6}){  // ↳ Verarbeitet jedes rot aus new[]{1,6}
                var wet=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert wet mit ValleyStore.Decode(ValleyStore.Encode(v))
                Do(wet.SetWetRule(3));  // ↳ Ruft Do mit wet.SetWetRule(3) auf
                wet.History(Bed(wet,p))!.Rot=rot;  // ↳ Setzt wet.History(Bed(wet,p))!.Rot auf rot
                var clean=ValleyStore.Decode(ValleyStore.Encode(wet));  // ↳ Initialisiert clean mit ValleyStore.Decode(ValleyStore.Encode(wet)…
                clean.History(Bed(clean,p))!.Thirst=0;clean.History(Bed(clean,p))!.Rot=0;  // ↳ Setzt clean.History(Bed(clean,p))!… auf 0
                var rotten=ValleyStore.Decode(ValleyStore.Encode(wet));  // ↳ Initialisiert rotten mit ValleyStore.Decode(ValleyStore.Encode(wet)…
                rotten.History(Bed(rotten,p))!.Thirst=0;  // ↳ Setzt rotten.History(Bed(rotten,p))!… auf 0
                var b=Bed(wet,p);var rb=Bed(rotten,p);  // ↳ Initialisiert b mit Bed(wet,p)
                int wn=wet.Game.HarvestUnits(b),wq=wet.Game.Grade(b),cn=clean.Game.HarvestUnits(Bed(clean,p)),cq=clean.Game.Grade(Bed(clean,p));  // ↳ Legt wn, wq, cn, cq vom Typ int an
                int rn=rotten.Game.HarvestUnits(rb),rq=rotten.Game.Grade(rb);  // ↳ Legt rn, rq vom Typ int an
                decimal both=cn*Price(b.Crop,cq)-wn*Price(b.Crop,wq),wetOnly=cn*Price(b.Crop,cq)-rn*Price(b.Crop,rq);  // ↳ Legt both, wetOnly vom Typ decimal an
                var due=both>0?new CoverClaim(wet.F.Day,b.Id,b.Crop,wn,cn-wn,cq,wq,both,Euro.Round(both*CropCover.Share)){Cause=CoverCause.Both}:null;  // ↳ Initialisiert due mit je nach both>0 entweder new CoverClaim… oder null
                Check(wet.WetToll(b).Grade<0&&wet.ClaimFor(b)==due&&due!=null&&both>=damage,$"Trockenheit und Fäulnis am Beet {b.Id} nach {rot} Nächten: {wet.ClaimFor(b)} statt {due}");  // ↳ Prüft wet.WetToll(b).Grade<0&&wet…
                var only=wetOnly>0?new CoverClaim(rotten.F.Day,rb.Id,rb.Crop,rn,cn-rn,cq,rq,wetOnly,Euro.Round(wetOnly*CropCover.Share)){Cause=CoverCause.Wet}:null;  // ↳ Initialisiert only mit je nach wetOnly>0 entweder new CoverClaim… oder null
                Check(rotten.ClaimFor(rb)==only&&(rot==1||only!=null),$"Fäulnis allein am Beet {rb.Id} nach {rot} Nächten: {rotten.ClaimFor(rb)} statt {only}");  // ↳ Prüft rotten.ClaimFor(rb)==only&&(rot=…
                if(only!=null)rotCases++;  // ↳ Erhöht rotCases um eins, falls only!=null
            }  // ↳ Ende von Schleife über new[]{1,6}
            decimal before=v.F.Money,booked=v.F.Log.Income.GetValueOrDefault(CropCover.Payout);  // ↳ Legt before, booked vom Typ decimal an
            var lot=Reap(v,p);  // ↳ Initialisiert lot mit Reap(v,p)
            Check(lot.N==n&&lot.Q==q&&v.F.Money==before+paid&&v.F.Log.Income[CropCover.Payout]==booked+paid&&v.Cover!.Recent[^1]==expected&&  // ↳ Prüft lot.N==n&&lot.Q==q&&v.F.Money=…
                v.F.Log.Events.Any(e=>e.Contains("Ernteversicherung")&&e.Contains(Euro.Show(paid))),$"Erstattung am Beet {bed.Id}");  // ↳ Ruft v.F.Log.Events.Any auf
            paidOut+=paid;pieces+=n0-n;  // ↳ Ergänzt paidOut um paid
        }  // ↳ Ende von Schleife über new[]{fine,dense}
        var c=v.Cover??throw new InvalidOperationException("Versicherungskonto fehlt");  // ↳ Initialisiert c mit v.Cover!
        Check(c.Cases==2&&c.Claims==paidOut&&pieces>0&&c.Recent.Any(x=>x.To<x.From)&&v.CoverTonight==0,"zwei Schadensfälle, Stück und Güte");  // ↳ Vergleicht Meldungen und Auszahlung des bereits ausgewählten Versicherungskontos.
        var e=v.Earnings(Valley.BookWindow+1);  // ↳ Initialisiert e mit v.Earnings(Valley.BookWindow+1)
        Check(e.Running.Single(x=>x.Name==CropCover.Premium).Amount==c.Premiums&&e.Other==paidOut,"Beitrag als laufende Kosten, Erstattung als sonstiger Ertrag");  // ↳ Prüft e.Running.Single(x=>x.Name=…
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Audit(v);  // ↳ Ruft Audit mit v auf
        Reject(v,w=>w.S.Cover!.Premiums+=.01m,"Beitragssumme ohne Buchung");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Cover!.Recent[0]=w.S.Cover.Recent[0] with{Paid=w.S.Cover.Recent[0].Paid+.01m},"Erstattung über 70 Prozent");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Cover!.Recent[^1]=w.S.Cover.Recent[^1] with{Day=w.F.Day+1},"Schadensbeleg aus der Zukunft");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Cover!.Recent[0]=w.S.Cover.Recent[0] with{Lost=0,To=w.S.Cover.Recent[0].From},"Schadensbeleg ohne Schaden");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Cover!.Recent[0]=w.S.Cover.Recent[0] with{Cause=(CoverCause)7},"Schadensbeleg ohne bekannte Ursache");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Cover!.Since=w.F.Day+1,"Police aus der Zukunft");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Cover!.Ended=1,"Ende vor dem Beginn");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Cover=null,"Buchungen ohne Police");  // ↳ Ruft Reject auf
        Do(v.EndCover());  // ↳ Ruft Do mit v.EndCover() auf
        Check(!v.Insured&&!v.EndCover().Ok&&Reload(v).Cover is {Running:false},"Police beendet");  // ↳ Prüft „Police beendet“
        Console.WriteLine($"OK ERNTEVERSICHERUNG · Beitrag {Euro.Show(tonight)} je Nacht für 2 Beete wie vorhergesagt gebucht · {Euro.Show(c.Premiums)} Beiträge, {Euro.Show(paidOut)} erstattet für {(pieces==1?"ein fehlendes Stück":$"{pieces} fehlende Stück")} und verlorene Güte, gegen dasselbe Beet ohne Trockennächte nachgerechnet · Fäulnis aus Staunässe allein und mit Trockenheit gegen dieselbe Ernte ohne beide nachgerechnet, {rotCases} Fälle · mit Dauerregen {Euro.Show(wetPremium)} je Nacht nach Boden, mit Drainage {Euro.Show(drainedPremium)} · früheres Beet unversichert · Annahmestopp an trockenen und an nassen Tagen · Police endet ohne Beitrag statt Schulden · 8 beschädigte Stände abgelehnt");  // ↳ Gibt $"OK ERNTEVERSICHERUNG · Beitrag… aus
    }  // ↳ Ende von Cover

    // Haushaltsbuch. Jede Bewegung einer Geldbörse steht im Buch ihres Haushalts, an jedem Morgen
    // und nach jeder Lieferung geht das Buch mit der Geldbörse auf den Cent auf. Die Nachfrage im
    // Dorf rechnet wie die Dorfrunde selbst und sagt deren Mengen und Preise voraus.
    // Ware für die Probe in Chargen, wie sie eine Ernte liefert.
    static void Stock(Valley v,string k,int n,int q=1){  // ↳ Definiert die Aktion Stock
        int most=Planting.For(Valley.Content.Goods[k],1).Yield+Valley.YieldRoom(k);  // ↳ Initialisiert most mit Planting.For(Valley.Content.Goods[k],1)…
        for(;n>0;n-=most){  // ↳ Wiederholt den Schritt, solange n>0
            v.F.Bag[k][q]+=Math.Min(most,n);  // ↳ Ergänzt v.F.Bag[k][q] um Math.Min(most,n)
            v.S.Lots.Add(new(v.F.Next++,k,q,Math.Min(most,n),v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Ergänzt new(v.F.Next++,k,q,Math.Min(most… in v.S.Lots
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Stock
    // Die Zeilen beginnen mit dem Grundpreis, jeder Einfluss steht einmal, und die Summe ist der Preis des ersten Stücks.
    static bool PriceParts(Valley v,int id,string k,decimal top){  // ↳ Definiert PriceParts mit Rückgabetyp bool
        var parts=v.DoorPriceParts(id,k);  // ↳ Initialisiert parts mit v.DoorPriceParts(id,k)
        bool ok=parts.Count>=2&&parts[0].Label=="Grundpreis"&&parts.Sum(x=>x.Amount)==top&&  // ↳ Initialisiert ok mit parts.Count>=2&&parts[0].Label=…
            parts.Select(x=>x.Label.Split(' ')[0]).Distinct().Count()==parts.Count&&parts.Skip(1).All(x=>x.Amount!=0);  // ↳ Verknüpft die Teilausdrücke mit ==
        if(!ok)Console.WriteLine($"  {k} bei {id}: {string.Join(" · ",parts.Select(x=>$"{x.Label} {x.Amount}"))} statt {top}");  // ↳ Gibt $" {k} bei {id}: {string.Join("… aus, falls !ok
        return ok;  // ↳ Liefert ok
    }  // ↳ Ende von PriceParts
    static void Purses(Valley v,string where){  // ↳ Definiert die Aktion Purses
        foreach(var a in v.Buyers){  // ↳ Verarbeitet jedes a aus v.Buyers
            var days=v.BudgetOf(a.Id);  // ↳ Initialisiert days mit v.BudgetOf(a.Id)
            Check(days.Count is >0 and <=HouseholdBook.Days&&days[^1].Closing==a.Wallet&&days[0].Day>v.F.Day-HouseholdBook.Days,$"{where} · Buch von {a.Name} geht nicht auf");  // ↳ Prüft days.Count is >0 and <…
            for(int i=1;i<days.Count;i++)Check(days[i].Opening==days[i-1].Closing&&days[i].Day>days[i-1].Day,$"{where} · Lücke im Buch von {a.Name}");  // ↳ Wiederholt den Schritt, solange i<days.Count
        }  // ↳ Ende von Schleife über v.Buyers
    }  // ↳ Ende von Purses
    static void Households(){  // ↳ Definiert die Aktion Households
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Check(v.S.Budgets==null&&v.BudgetOf(2).Count==0&&v.ExplainBudget(2).StartsWith("Noch keine"),"neuer Hof ohne Haushaltsbuch");  // ↳ Prüft „neuer Hof ohne Haushaltsbuch“
        var start=v.Buyers.ToDictionary(a=>a.Id,a=>a.Wallet);  // ↳ Initialisiert start mit v.Buyers.ToDictionary(a=>a.Id,a=>a.Wallet)
        Do(v.Finish());v=Reload(v);  // ↳ Ruft Do mit v.Finish() auf
        foreach(var a in v.Buyers){  // ↳ Verarbeitet jedes a aus v.Buyers
            var e=v.BudgetOf(a.Id).Single();  // ↳ Initialisiert e mit den eindeutigen Treffer aus v.BudgetOf(a.Id)
            Check(e.Day==v.F.Day&&e.Opening==start[a.Id]&&a.LastPay is {} pay&&e.Local==pay.Local&&e.External==pay.External&&  // ↳ Prüft e.Day==v.F.Day&&e.Opening==start…
                e.Closing==a.Wallet&&e.Spent==0,$"Lohn des Vorabends bei {a.Name}");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Schleife über v.Buyers
        // Die Dorfrunde nimmt genau, was die Nachfrage im Dorf vorhersagt, bis die Ladung voll ist.
        const string k="radish";  // ↳ Initialisiert k mit "radish"
        Stock(v,k,30);  // ↳ Ruft Stock auf
        var board=v.DoorShares(k);  // ↳ Initialisiert board mit v.DoorShares(k)
        var demand=v.VillageDemand().Single(d=>d.K==k);  // ↳ Initialisiert demand mit den eindeutigen Treffer aus v.VillageDemand()
        Check(demand.Units==board.Sum(x=>x.Units)&&demand.Value==board.Sum(x=>x.Value)&&demand.Fans==v.Buyers.Count(a=>v.Favorite(a.Id,k))&&  // ↳ Prüft „Nachfrage im Dorf“
            board.All(x=>x.Units<=v.Demand(x.Household)&&x.Value<=v.S.People[x.Household].Wallet&&(x.Units>0||x.Reason!="")),"Nachfrage im Dorf");  // ↳ Ruft board.All auf
        // Preisaufschlüsselung (BP-066.05): Für jeden Haushalt und jede Ware ergeben die Zeilen den Preis des ersten Stücks.
        int priced=0;  // ↳ Initialisiert priced mit 0
        foreach(var d in v.VillageDemand())foreach(var s in d.Shares){  // ↳ Verarbeitet jedes d aus v.VillageDemand()
            Check(PriceParts(v,s.Household,d.K,s.Top),$"Preisaufschlüsselung {d.K} bei Haushalt {s.Household}");  // ↳ Prüft PriceParts(v,s.Household,d.K,s…
            priced++;  // ↳ Erhöht priced um eins
        }  // ↳ Ende von Schleife über d.Shares
        // Der erste Haushalt der Vorhersage bekommt allein genau seine Menge zu seinem Preis.
        var first=board.First(x=>x.Units>0);  // ↳ Initialisiert first mit board.First(x=>x.Units>0)
        var single=v.PlanFreight(new(0,Valley.Village,v.LoadLimit,Mask:1<<(first.Household-2)));  // ↳ Initialisiert single mit v.PlanFreight(new(0,Valley.Village,v…
        Check(single.CanStart&&single.Count==first.Units&&single.Value==first.Value,$"erster Haushalt wie vorhergesagt: {single.Count} Stück für {single.Value} statt {first.Units} für {first.Value}");  // ↳ Prüft single.CanStart&&single.Count=…
        // Die ganze Runde füllt die Ladung, je Haushalt höchstens die vorhergesagte Menge und
        // jedes Stück zwischen dem Preis des ersten und des letzten Stücks der Runde.
        var plan=v.PlanFreight(new(0,Valley.Village,v.LoadLimit));  // ↳ Initialisiert plan mit v.PlanFreight(new(0,Valley.Village,v…
        Check(plan.CanStart&&plan.Count==Math.Min(v.LoadLimit,board.Sum(x=>x.Units)),"Dorfrunde · "+plan.Reason);  // ↳ Prüft plan.CanStart&&plan.Count==Math…
        foreach(var g in plan.Lines.GroupBy(l=>l.Person)){  // ↳ Verarbeitet jedes g aus plan.Lines.GroupBy(l=>l.Person)
            var share=board.Single(x=>x.Household==g.Key);  // ↳ Initialisiert share mit den eindeutigen Treffer aus board
            int n=g.Sum(l=>l.N);  // ↳ Initialisiert n mit die Summe für g
            decimal paidHere=g.Sum(l=>l.Value),last=Euro.Round(v.Game.Price(k,1,plan.Count-1)*(100+share.Premium)/100m);  // ↳ Legt paidHere, last vom Typ decimal an
            Check(n<=share.Units&&paidHere<=n*share.Top&&paidHere>=n*last&&share.Top==Euro.Round(v.Game.Price(k,1,0)*(100+share.Premium)/100m),  // ↳ Prüft n<=share.Units&&paidHere<…
                $"Dorfrunde bei Haushalt {g.Key}: {n} Stück für {paidHere}, vorhergesagt {share.Units} Stück zwischen {last} und {share.Top}");  // ↳ Übergibt $"Dorfrunde bei Haushalt {g.Key}: {n}…
        }  // ↳ Ende von Schleife über plan.Lines.GroupBy(l=>l…
        var before=v.Buyers.ToDictionary(a=>a.Id,a=>a.Wallet);  // ↳ Initialisiert before mit v.Buyers.ToDictionary(a=>a.Id,a=>a.Wallet)
        decimal income=v.F.Log.Income.Values.Sum();  // ↳ Initialisiert income mit die Summe für v.F.Log.Income.Values
        Work(v,v.Send(plan));  // ↳ Ruft Work auf
        var paid=plan.Lines.GroupBy(l=>l.Person).ToDictionary(g=>g.Key,g=>g.Sum(l=>l.Value));  // ↳ Initialisiert paid mit plan.Lines.GroupBy(l=>l.Person)…
        foreach(var a in v.Buyers){  // ↳ Verarbeitet jedes a aus v.Buyers
            var today=v.BudgetOf(a.Id)[^1];  // ↳ Initialisiert today mit v.BudgetOf(a.Id)[^1]
            Check(today.Farm==paid.GetValueOrDefault(a.Id)&&a.Wallet==before[a.Id]-today.Farm,$"Ausgabe bei dir im Buch von {a.Name}");  // ↳ Prüft today.Farm==paid…
        }  // ↳ Ende von Schleife über v.Buyers
        Check(v.F.Log.Income.Values.Sum()-income==plan.Value,"Dorfrunde als Einnahme des Hofes");  // ↳ Prüft „Dorfrunde als Einnahme des Hofes“
        Purses(v,"nach der Dorfrunde");  // ↳ Ruft Purses auf
        // Zwei Wochen weiter mit zwei weiteren Dorfrunden: Lohn bis zur Etatgrenze und das rollende Buch über 14 Tage.
        int rounds=1;  // ↳ Initialisiert rounds mit 1
        for(int night=0;night<15;night++){  // ↳ Wiederholt den Schritt, solange night<15
            Do(v.Finish());v=Reload(v);  // ↳ Ruft Do mit v.Finish() auf
            Purses(v,$"Tag {v.F.Day}");  // ↳ Ruft Purses auf
            if(night is 4 or 9){  // ↳ Führt den Zweig aus, wenn night is 4 or 9
                Stock(v,k,12);  // ↳ Ruft Stock auf
                var more=v.PlanFreight(new(0,Valley.Village,v.LoadLimit));  // ↳ Initialisiert more mit v.PlanFreight(new(0,Valley.Village,v…
                if(more.CanStart){Work(v,v.Send(more));rounds++;Purses(v,$"Dorfrunde an Tag {v.F.Day}");}  // ↳ Führt den Zweig aus, wenn more.CanStart
            }  // ↳ Ende von Bedingung night is 4 or 9
        }  // ↳ Ende von Zählschleife
        var all=v.Buyers.SelectMany(a=>v.BudgetOf(a.Id)).ToArray();  // ↳ Initialisiert all mit ein Array aus v.Buyers.SelectMany(a=>v.BudgetOf(a.Id))
        int loyalDoors=0,focusDoors=0;  // ↳ Legt loyalDoors, focusDoors vom Typ int an
        Check(v.Buyers.All(a=>v.BudgetOf(a.Id).Count==HouseholdBook.Days&&v.BudgetWeek(a.Id).Day==HouseholdBook.Week)&&  // ↳ Prüft „rollendes Buch, Lohn bis zur Etatgrenze“
            all.Where(e=>e.Opening==HouseholdBook.Purse).All(e=>e.Income==0)&&all.Any(e=>e.Income>0)&&all.Any(e=>e.Farm>0),"rollendes Buch, Lohn bis zur Etatgrenze");  // ↳ Ruft All mit e=>e.Income==0 auf
        foreach(var a in v.Buyers){  // ↳ Verarbeitet jedes a aus v.Buyers
            var week=v.BudgetWeek(a.Id);  // ↳ Initialisiert week mit v.BudgetWeek(a.Id)
            string text=v.ExplainBudget(a.Id);  // ↳ Initialisiert text mit v.ExplainBudget(a.Id)
            Check(text.Contains(week.Income>0?Euro.Show(week.Income)+" Lohn":"kein Lohn")&&text.Contains(Euro.Show(week.Farm)+" bei dir"),"Erklärung des Haushaltsbuchs · "+text);  // ↳ Prüft text.Contains(week.Income>0?Euro…
            // Der Aufschlag an der Haustür in Worten: Lieblingsware, Vertrauen und Stufe im Kundenbuch.
            string door=v.ExplainDoor(a.Id);  // ↳ Initialisiert door mit v.ExplainDoor(a.Id)
            bool liked=v.VillageDemand().Any(g=>v.Favorite(a.Id,g.K));  // ↳ Initialisiert liked mit ob es einen Treffer in v.VillageDemand() gibt
            Check(door.Contains(a.Name)&&door.Contains(liked?"18 % mehr":"keine Lieblingsware")&&  // ↳ Prüft door.Contains(a.Name)&&door…
                (v.TrustBonus(a.Id)==0)!=door.Contains("Vertrauen")&&(v.Loyalty(a.Id)==0||door.Contains($"+{v.Loyalty(a.Id)} %"))&&  // ↳ Verknüpft die Teilausdrücke mit !=
                v.VillageDemand().All(g=>g.Shares.Single(x=>x.Household==a.Id).Premium==v.DoorPremium(a.Id,g.K))&&  // ↳ Ruft v.VillageDemand().All auf
                door.Contains("Schausiegel")==v.VillageDemand().Any(g=>v.Seal(g.K)>0)&&door.Contains("Schwerpunkt")==v.VillageDemand().Any(g=>v.Focus(g.K)>0),"Aufschlag an der Haustür · "+door);  // ↳ Verknüpft die Teilausdrücke mit ==
            if(v.Loyalty(a.Id)>0)loyalDoors++;  // ↳ Erhöht loyalDoors um eins, falls v.Loyalty(a.Id)>0
        }  // ↳ Ende von Schleife über v.Buyers
        // Ein Stammkunde mit vielen Kauftagen nennt seine Stufe und ihren Aufschlag.
        var regular=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert regular mit ValleyStore.Decode(ValleyStore.Encode(v))
        if(regular.S.Chronicle is {} book){  // ↳ Führt den Zweig aus, wenn regular.S.Chronicle is {} book
            int id=regular.Buyers.First().Id;  // ↳ Initialisiert id mit regular.Buyers.First().Id
            book.Patrons[id]=new Patron(1,regular.F.Day,20,40,0,0,0,100m,0);  // ↳ Setzt book.Patrons[id] auf ein neues Objekt vom Typ Patron
            int loyal=regular.Loyalty(id);  // ↳ Initialisiert loyal mit regular.Loyalty(id)
            Check(loyal>0&&regular.ExplainDoor(id).Contains($"{Patron.Names[loyal/Patron.Step]} +{loyal} %")&&  // ↳ Prüft „Stufe im Kundenbuch an der Haustür“
                regular.DoorShares(regular.VillageDemand()[0].K).Single(x=>x.Household==id).Premium==regular.DoorPremium(id,regular.VillageDemand()[0].K),"Stufe im Kundenbuch an der Haustür");  // ↳ Verknüpft die Teilausdrücke mit ==
            loyalDoors++;  // ↳ Erhöht loyalDoors um eins
            // Ein Schwerpunkt gilt je Ware für alle Haushalte: Der Text nennt ihn, und die Nachfrage rechnet ihn ein.
            if(regular.VillageDemand().Select(g=>g.K).FirstOrDefault(x=>ShowBook.ClassOf(x)!=null) is {} focusGood){  // ↳ Führt den Zweig aus, wenn regular.VillageDemand().Select(g=>g.K)…
                book.Focus=[new FocusEntry(ShowBook.ClassOf(focusGood)!.Key,regular.F.Day)];  // ↳ Setzt book.Focus auf [new FocusEntry(ShowBook.ClassOf(focusGood…
                string marked=regular.ExplainDoor(id);  // ↳ Initialisiert marked mit regular.ExplainDoor(id)
                Check(regular.Focus(focusGood)==FocusBook.Bonus&&marked.Contains($"Schwerpunkt gibt auf seine Waren {FocusBook.Bonus} % dazu")&&  // ↳ Prüft regular.Focus(focusGood)=…
                    regular.DoorShares(focusGood).Single(x=>x.Household==id).Premium==regular.DoorPremium(id,focusGood),"Schwerpunkt an der Haustür · "+marked);  // ↳ Verknüpft die Teilausdrücke mit ==
                var parts=regular.DoorPriceParts(id,focusGood);  // ↳ Initialisiert parts mit regular.DoorPriceParts(id,focusGood)
                Check(PriceParts(regular,id,focusGood,regular.DoorShares(focusGood).Single(x=>x.Household==id).Top)&&  // ↳ Prüft PriceParts(regular,id,focusGood…
                    parts.Any(x=>x.Label==$"Schwerpunkt +{FocusBook.Bonus} %")&&parts.Any(x=>x.Label.StartsWith("Kundenbuch +")),  // ↳ Ruft parts.Any auf
                    "Schwerpunkt und Kundenbuch in der Preisaufschlüsselung · "+string.Join(" · ",parts.Select(x=>x.Label)));  // ↳ Übergibt "Schwerpunkt und Kundenbuch in der…
                focusDoors++;  // ↳ Erhöht focusDoors um eins
            }  // ↳ Ende von Bedingung regular.VillageDemand().Select(g…
        }  // ↳ Ende von Bedingung regular.S.Chronicle is {} book
        Purses(v,"nach zwei Wochen");  // ↳ Ruft Purses auf
        // Wer kein Geld mehr hat, nimmt nichts ab, und das Dorf nennt den Grund.
        var broke=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert broke mit ValleyStore.Decode(ValleyStore.Encode(v))
        int poorest=broke.DoorShares(k).First(x=>broke.Demand(x.Household)>0).Household;  // ↳ Initialisiert poorest mit broke.DoorShares(k).First(x=>broke.Demand…
        broke.S.People[poorest].Wallet=.01m;  // ↳ Setzt broke.S.People[poorest].Wallet auf .01m
        Check(broke.DoorShares(k).Single(x=>x.Household==poorest) is {Units:0,Reason:"Etat zu klein"},"Etat zu klein");  // ↳ Prüft „Etat zu klein“
        // Ein älterer Spielstand ohne Buch beginnt es am nächsten Morgen.
        var old=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert old mit ValleyStore.Decode(ValleyStore.Encode(v))
        old.S.Budgets=null;  // ↳ Setzt old.S.Budgets auf null
        old=Reload(old);  // ↳ Setzt old auf Reload(old)
        Do(old.Finish());old=Reload(old);  // ↳ Ruft Do mit old.Finish() auf
        Check(old.Buyers.All(a=>old.BudgetOf(a.Id).Count==1),"älterer Spielstand");  // ↳ Prüft „älterer Spielstand“
        Reject(v,w=>w.S.People[3].Wallet+=1,"Geld ohne Eintrag");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Budgets!.Entries[^1]=w.S.Budgets.Entries[^1] with{External=w.S.Budgets.Entries[^1].External+1},"Lohn ohne Lohnzettel");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Budgets!.Entries[^5]=w.S.Budgets.Entries[^5] with{Farm=w.S.Budgets.Entries[^5].Farm+1},"Ausgabe ohne Geld");  // ↳ Ruft Reject auf
        Reject(v,w=>{var days=w.BudgetOf(2);w.S.Budgets!.Entries.Remove(days.Take(days.Count-1).First(e=>e.Income>0));},"Lücke im Buch");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Budgets!.Entries[^1]=w.S.Budgets.Entries[^1] with{Day=w.F.Day+1},"Eintrag aus der Zukunft");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Budgets!.Entries.Insert(0,new(w.F.Day-HouseholdBook.Days,2,0)),"Eintrag vor dem Buchfenster");  // ↳ Ruft Reject auf
        Reject(v,w=>w.S.Budgets!.Entries.Add(new(w.F.Day,6,0)),"unbekannter Haushalt");  // ↳ Ruft Reject auf
        {  // ↳ Beginn von Households
            var e=v.BudgetOf(4)[0];  // ↳ Initialisiert e mit v.BudgetOf(4)[0]
            decimal extra=HouseholdBook.Purse-e.Opening;  // ↳ Initialisiert extra mit HouseholdBook.Purse-e.Opening
            Check(extra>v.F.Reports.Single(r=>r.Day==e.Day).Log.Income.Values.Sum(),"Probe der Tageseinnahme");  // ↳ Prüft „Probe der Tageseinnahme“
            Reject(v,w=>{int i=w.S.Budgets!.Entries.IndexOf(e);w.S.Budgets.Entries[i]=e with{Opening=HouseholdBook.Purse,Farm=e.Farm+extra};},"mehr bei dir ausgegeben als der Hof einnahm");  // ↳ Ruft Reject auf
        }  // ↳ Ende von Households
        Console.WriteLine($"OK HAUSHALTSBUCH · Lohn am Morgen wie der Lohnzettel · erster Haushalt {first.Units} Stück für {Euro.Show(first.Value)} wie vorhergesagt · Dorfrunde {plan.Count} Stück für {Euro.Show(plan.Value)} in Menge und Preisspanne der Nachfrage im Dorf · Ausgaben bei dir im Buch der Haushalte und als Einnahme des Hofes · {rounds} Dorfrunden in 16 Tagen · 14 Tage je Haushalt, Buch und Geldbörse nach jedem Morgen gleich · Aufschlag an der Haustür je Haushalt in Worten, {loyalDoors} mit Stufe im Kundenbuch und {focusDoors} mit Schwerpunkt nachgeprüft · {priced} Preisaufschlüsselungen auf den Cent · volle Geldbörse ohne Lohn · Etat zu klein benannt · älterer Spielstand beginnt sein Buch · 8 beschädigte Bücher abgelehnt");  // ↳ Gibt $"OK HAUSHALTSBUCH · Lohn am… aus
    }  // ↳ Ende von Households
    static void HouseholdPeriods(){  // ↳ Stimmt vier Wochen mit realer Dorfrunde, Ladenkasse und vier verschiedenen Verbrauchsmengen ab.
        var v=Valley.Create(263);  // ↳ Startet ohne Änderungen an Geldbörsen oder Lohnsätzen.
        const string key="radish";  // ↳ Verwendet eine einzige Ware, damit alle Abgänge zugeordnet werden können.
        var entries=new List<BudgetDay>();  // ↳ Bewahrt für die Gegenprobe auch die aus dem Buch gerollten Tage auf.
        Check(v.CompareBudget(2) is {Current.Day:0,Previous.Day:0}&&v.S.Budgets==null,"Vergleich ohne Einträge");  // ↳ Das Lesen eines neuen Hofes darf kein Buch anlegen.
        Do(v.Build("lamp",new(-6,5)));  // ↳ Finanziert einen echten lokalen Lohnanteil.
        Do(v.SaveBasket([new BasketLine("compost",1)]));  // ↳ Aktiviert die Fachmarktbesuche des Dorfes ohne Kauf des Hofes.
        int sold=0,used=0,expired=0;  // ↳ Zählt Waren unabhängig von den Summenzählern der Simulation.
        for(int day=1;day<=28;day++){  // ↳ Bewegt beide Fenster zweimal über die Länge des gespeicherten Buchs.
            var morning=v.Buyers.ToDictionary(a=>a.Id,a=>(a.Wallet,Stock:v.Pantry(a.Id)));  // ↳ Hält die Anfangswerte vor allen Einkäufen fest.
            decimal till=v.VillageTakings;  // ↳ Merkt den Kassenstand des Fachmarkts vor den beiden Besuchen.
            if(day%7!=0)while(v.F.Bag[key][1]<12){  // ↳ Füllt an sechs Tagen jeder Woche den Testbestand auf zwölf Stück.
                v.F.Bag[key][1]++;  // ↳ Legt für jedes Stück eine eigene Testpartie im Rucksack an.
                int until=day+(day%2==0?0:Valley.ShelfLife(key)-1);  // ↳ Wechselt zwischen heute ablaufender und frischer Ware.
                v.S.Lots.Add(new(v.F.Next++,key,1,1,day,until));  // ↳ Bindet jedes Stück an sein Haltbarkeitsdatum.
            }  // ↳ Ende der Testlieferung.
            int before=v.Stock;  // ↳ Misst den gesamten Hofbestand vor der Fahrt.
            var plan=v.PlanFreight(new(0,Valley.Village,v.LoadLimit));  // ↳ Lässt die Tour selbst die Käufer und Mengen wählen.
            if(plan.CanStart)Work(v,v.Send(plan));  // ↳ Verwendet ausschließlich die reguläre Auslieferung.
            Check(before-v.Stock==(plan.CanStart?plan.Count:0),"Hofabgang der Dorfrunde");  // ↳ Gleicht den Verkäuferbestand unmittelbar nach Abschluss ab.
            sold+=before-v.Stock;  // ↳ Summiert nur tatsächlich abgegangene Stücke.
            foreach(int slot in Valley.VillageShoppingTimes){  // ↳ Berücksichtigt den Vormittags- und den Nachmittagsbesuch.
                Check(v.F.Minutes<slot,"Fahrt vor dem Ladenbesuch");  // ↳ Verhindert eine rückwärts laufende Testuhr.
                v.F.Minutes=slot-1;v.Advance(150);  // ↳ Überspringt nur die Wartezeit und lässt die Kundschaft selbst einkaufen.
            }  // ↳ Ende der Ladenbesuche.
            var preview=v.Buyers.ToDictionary(a=>a.Id,a=>v.CompareBudget(a.Id));  // ↳ Friert die unveränderte Lage vor dem Tagesabschluss ein.
            foreach(var a in v.Buyers){  // ↳ Prüft die Geld- und Warenwege je Haushalt einzeln.
                int id=a.Id;var start=morning[id];  // ↳ Bezieht sich auf den Morgen nach Lohnzahlung.
                var lines=plan.Lines.Where(l=>plan.CanStart&&l.Person==id).ToArray();  // ↳ Trennt die Quittungen der tatsächlich bedienten Käufer.
                decimal paid=lines.Sum(l=>l.Value),shop=start.Wallet-a.Wallet-paid;  // ↳ Ermittelt den Fachmarktbetrag unabhängig vom Haushaltsbuch.
                int stock=start.Stock+lines.Sum(l=>l.N);  // ↳ Addiert die Lieferungen zum Vorrat des Morgens.
                Check(shop>=0&&a.Wallet>=0&&stock==v.Pantry(id),"Kaufkraft und Vorrat nach den Käufen");  // ↳ Verwirft Überziehung und fehlende Ware.
                var bill=v.BudgetOf(id).SingleOrDefault(e=>e.Day==day);  // ↳ Der erste Tag ohne Käufe kann noch unbelegt sein.
                if(bill!=null){  // ↳ Nimmt nur belegte Tage in die Vergleichssummen auf.
                    Check(bill.Farm==paid&&bill.Shop==shop&&bill.Closing==a.Wallet&&bill.Opening+bill.Income==start.Wallet,"Tagesbuch und Geldbörse");  // ↳ Gleicht beide Bezugswege mit dem Endbestand ab.
                    entries.Add(bill);  // ↳ Sichert die Werte vor dem späteren Herausfallen aus dem Buch.
                }else Check(day==1&&shop+paid==0,"fehlender Buchtag");  // ↳ Lässt keine stillen Lücken bei stattgefundenen Käufen zu.
                var view=preview[id];  // ↳ Vergleicht beide Zeiträume getrennt mit den gesammelten Tageszeilen.
                void Period(BudgetDay shown,int end){  // ↳ Prüft die Kalendergrenzen auch bei kurzen und leeren Zeiträumen.
                    var days=entries.Where(e=>e.Household==id&&e.Day>=end-6&&e.Day<=end).ToArray();  // ↳ Springt bei fehlenden Buchungen nicht über die Kalendergrenze.
                    Check(shown.Day==days.Length&&shown.Household==id&&shown.Opening==(days.FirstOrDefault()?.Opening??0)&&  // ↳ Prüft Zahl der Einträge, Haushalt und Anfangsetat.
                        shown.Local==days.Sum(e=>e.Local)&&shown.External==days.Sum(e=>e.External)&&shown.Farm==days.Sum(e=>e.Farm)&&  // ↳ Prüft getrennte Lohnquellen und Hofausgaben.
                        shown.Shop==days.Sum(e=>e.Shop)&&shown.Closing==(days.LastOrDefault()?.Closing??0),"Siebentagesfenster");  // ↳ Vergleicht Fachmarkt und den letzten nachgewiesenen Etat.
                }  // ↳ Ende der Gegenrechnung.
                var page=v.BudgetPage(id);  // ↳ Prüft die für dieselbe Tagesliste zusammengefasste Abfrage.
                Check(page.Total==view.Current&&page.Text==v.ExplainBudget(id)&&page.Days.SequenceEqual(entries.Where(e=>e.Household==id&&e.Day>day-7)),  // ↳ Verlangt gleiche Beträge, Erklärungen und einzelne Buchungen in richtiger Reihenfolge.
                    "Tagesliste und Wochenvergleich nach Käufen und Laden");  // ↳ Kennzeichnet Abweichungen zwischen den Ansichten.
                Period(view.Current,day);Period(view.Previous,day-7);  // ↳ Schließt eine Doppelzählung des Grenztags aus.
                Check(view.Stock==stock&&view.Used==Math.Min(stock,v.Consumption(id)),"Verbrauch vor dem Nachtwechsel");  // ↳ Prüft die begrenzte Mahlzeit pro Haushalt.
                used+=view.Used;expired+=view.Expired;  // ↳ Sammelt die Vorschauen für den Abgleich mit den tatsächlichen Verlusten.
            }  // ↳ Ende der Haushaltsprüfung.
            var today=entries.Where(e=>e.Day==day).ToArray();  // ↳ Grenzt die Abrechnung auf die aktuelle Nacht ein.
            Check(today.Sum(e=>e.Shop)==v.VillageTakings-till&&today.Sum(e=>e.Farm)==v.F.Log.Income.Values.Sum(),"Kassen der beiden Verkäufer");  // ↳ Prüft die Zahlungen auf der Verkäuferseite.
            Do(v.Finish());v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Schließt den Tag ab und lädt jede Nacht neu.
            foreach(var a in v.Buyers){  // ↳ Vergleicht die Vorausschau mit der gespeicherten Wirklichkeit.
                var view=preview[a.Id];  // ↳ Liest die Werte des Vorabends.
                Check(a.LastPay==view.Pay&&a.Wallet==view.MorningWallet&&v.Pantry(a.Id)==view.MorningStock,"Morgen nach dem Laden");  // ↳ Verlangt übereinstimmenden Lohn, Etat und Restvorrat.
            }  // ↳ Ende der Morgenkontrolle.
            Check(v.S.Flow is {} flow&&flow.Purchases==sold&&flow.Used==used&&flow.Discarded==expired&&flow.Forwarded==0,"Warenbuch der Haushalte");  // ↳ Prüft echte Verbräuche und Abgänge nach jeder Nacht.
        }  // ↳ Ende der vier Wochen.
        int rest=v.Buyers.Sum(a=>v.Pantry(a.Id));  // ↳ Zählt den verbleibenden Vorrat auf dem neuen Morgen.
        Check(used>0&&expired>0&&rest>0&&sold==used+expired+rest&&entries.Any(e=>e.Local>0)&&v.VillageTakings>0,"vollständige Mehrperiodenprobe");  // ↳ Verlangt tatsächlich belegte Waren- und Geldbewegungen.
        Console.WriteLine($"OK WOCHENVERGLEICH · 28 Tage, vier Haushalte · Ausbau {Euro.Show(entries.Sum(e=>e.Local))} · auswärts {Euro.Show(entries.Sum(e=>e.External))} · Hof {Euro.Show(entries.Sum(e=>e.Farm))} · Fachmarkt {Euro.Show(v.VillageTakings)} · {sold} geliefert, {used} verzehrt, {expired} verdorben, {rest} übrig · 28-mal geladen");  // ↳ Meldet ausschließlich Summen über das gesamte Dorf.
    }  // ↳ Ende der Mehrperiodenprobe.
    static void StatementViews(){  // ↳ Vergleicht die wiederverwendeten Abfragen auf demselben Hof und nach einem Wechsel des Spielstands.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Legt einen Testhof mit ausreichend Geld für den Fachmarkt an.
        Do(v.Checkout(v.QuoteBasket([new("lamp",3),new("pea",1)])));  // ↳ Erzeugt einen geplanten Nachschub mit zwei unterschiedlichen Lieferzeiten.
        foreach(var (key,cost) in new[]{("radish",.33m),("pea",.53m),("radish",.47m)}){  // ↳ Mischt zwei Kostenpositionen derselben Ware mit einem zweiten Produkt.
            Stock(v,key,1);  // ↳ Legt je ein Stück mit eigener Herkunft an.
            v.Books.Lots[v.S.Lots[^1].Origin]=new CostPool{K=key,Parts={[Valley.SeedPart]=cost}};  // ↳ Ordnet der jeweiligen Charge ihren Centbetrag zu.
            v.Books.Opening+=cost;  // ↳ Berücksichtigt den eingebrachten Vorrat im Anfangsvermögen.
        }  // ↳ Ende der Testbestände.
        Stock(v,"radish",1);Stock(v,"carrot",1);  // ↳ Fügt eine weitere Teilmenge und eine Ware ohne eigene Kostenzeile hinzu.
        var saved=ValleyStore.Encode(v);  // ↳ Hält den Ausgangshof unverändert für die Wiederholung fest.
        foreach(var farm in new[]{v,ValleyStore.Decode(saved),Valley.Create(263),ValleyStore.Decode(saved)}){  // ↳ Wechselt zwischen Höfen mit gleichem Startwert und Kalendertag.
            var raw=ValleyStore.Encode(farm);  // ↳ Prüft die vollständige Partie vor und nach den Abfragen.
            foreach(int days in new[]{0,1,7,28,Valley.BookWindow}){  // ↳ Prüft alle gebräuchlichen Zeiträume und die gesamte Buchführung.
                var rows=farm.ProductResults(days);  // ↳ Liest die Produktliste einmal für die Tabellenansicht.
                if(farm.S.Lots.Count==0)Check(rows.Count==0,"Leerer Hof ohne alte Produktwerte");  // ↳ Verhindert übernommene Lagerwerte vom vorherigen Hof.
                else Check(rows.Count==2&&rows[0] is {K:"radish",Stored:3,StoredCost:.80m}&&rows[1] is {K:"pea",Stored:1,StoredCost:.53m},"Mengen, Kosten und Reihenfolge der Produktzeilen");  // ↳ Verlangt die handgerechneten Mengen und Centbeträge.
                foreach(var row in rows)Check(Valley.ExplainResult(row).SequenceEqual(farm.ExplainProduct(row.K,days)),"Erklärung der sichtbaren Zeile");  // ↳ Vergleicht den vollständigen Text mit der Einzelabfrage.
            }  // ↳ Ende der Zeiträume.
            foreach(string key in new[]{"lamp","pea","radish"})Check(farm.SupplyText(farm.Outlook(key))==farm.SupplyLine(key),"Lieferhinweis aus demselben Ausblick");  // ↳ Prüft volle Regale und beide Lieferzeiten.
            Check(raw.SequenceEqual(ValleyStore.Encode(farm)),"Abfragen verändern den Hof");  // ↳ Verlangt ohne jede Buchung identische Speicherbytes.
        }  // ↳ Ende des Hofwechsels.
        Console.WriteLine("OK BETRIEBSABFRAGEN · fünf Zeiträume, drei Radieschen zu 0,80 € und eine Erbse zu 0,53 €, gleiche Erklärungen und Lieferhinweise nach Hofwechsel");  // ↳ Meldet die Prüfung der gemeinsamen Werte.
    }  // ↳ Ende der Abfrageprobe.
    static void CompareSales(Valley v,Valley waste,ProductResult first,ProductResult second,ProductResult mixed){  // ↳ Vergleich der echten Verkaufstage mit einem Hof, auf dem der Rest verdirbt.
        var before=ValleyStore.Encode(v);var pair=v.CompareProduct("radish",1);  // ↳ Die Prüfung beginnt bei noch offener Tagesabrechnung.
        Check(pair.Previous is {Produced:3,Sold:1,Lost:0} prior&&prior.From==v.F.Day-1&&prior.To==prior.From&&  // ↳ Der Erntetag liegt genau vor dem zweiten Verkauf.
            prior.Wage==Valley.ShiftCost&&prior.Revenue==first.Revenue&&prior.Cost==first.Cost&&prior.AfterLoss==first.Margin&&  // ↳ Einmaliger Verkaufslohn für das erste Stück.
            pair.Current is {Produced:0,Sold:2,Wage:0} current&&current.From==v.F.Day&&current.To==v.F.Day&&  // ↳ Die übrigen Stücke verkauft die Spielfigur selbst.
            current.UnitMargin==second.UnitMargin&&current.AfterLoss==second.Margin&&pair.Change==second.Margin-first.Margin,"Vergleich der tatsächlichen Verkaufswege");  // ↳ Veränderte Anzahl und Lohn bleiben getrennt nachrechenbar.
        var both=v.CompareProduct("radish",2);  // ↳ Die zweite Länge schließt beide Buchungen im selben Fenster ein.
        Check(both.Current is {Produced:3,Sold:3} all&&all.Margin==first.Margin+second.Margin&&  // ↳ Beide Rechnungen dürfen zusammen keinen Grenztag doppelt enthalten.
            both.Previous is {Sold:0,UnitMargin:null,AfterLoss:0},"Keine Stückrendite ohne Verkäufe");  // ↳ Ein belegter Nullbetrag ist keine fehlende Vorperiode.
        var expired=waste.CompareProduct("radish",1);  // ↳ Der alternative Hof hat die beiden verbliebenen Stücke im Lager verloren.
        Check(expired.Current is {Produced:0,Sold:0,Lost:2,UnitMargin:null} day&&day.AfterLoss==-mixed.Loss&&day.AfterLoss<0,"Verderb älterer Ware ohne Ernte oder Verkauf");  // ↳ Es gibt hier keinen Verlustanteil an der aktuellen Ernte.
        Check(v.CompareProduct("radish",56) is {Current:null,Previous:null,Change:null}&&before.SequenceEqual(ValleyStore.Encode(v)),"Keine fiktiven Vormonate oder Buchung");  // ↳ Ein junger Hof hat keine volle Jahresreihe.
        var restored=Reload(v);Check(restored.CompareProduct("radish",1)==pair,"Unveränderter Zeitvergleich nach Laden");  // ↳ Innere Werte und Zeitraum werden nach dem Laden neu gelesen.
        restored.F.Reports.RemoveAll(r=>r.Day==v.F.Day-1);  // ↳ Nur an der Kopie einen einzelnen Tagesabschluss entziehen.
        Check(restored.CompareProduct("radish",1) is {Current:not null,Previous:null,Change:null},"Keine Veränderung über fehlenden Bericht");  // ↳ Die belegte aktuelle Auswahl bleibt erhalten.
        Console.WriteLine("OK PRODUKTZEIT · drei Radieschen, Verkaufslohn und Eigenverkauf, Verderb im Lager, Zeitfenster, fehlender Bericht und Laden");  // ↳ Eigener Prüfmarker für die zwei Zeitabschnitte.
    }  // ↳ Ende der Gegenprobe für den Produktvergleich.
    static void AreaResults(){  // ↳ BP-071.09 · Unterscheidet eine belegte Null von einem fehlenden Flächenbezug.
        var v=Valley.Create(263);  // ↳ Beginnt mit der eigenen Startparzelle und fremden Nachbarflächen.
        Check(v.Earnings(7) is {FarmSquareMetres:576,ResultPerSquareMetre:0},"Leerer Hof mit Ergebnis null");  // ↳ Gemeinde und freie Nachbarflächen zählen nicht.
        var parcel=v.S.Land.First(p=>p.Owner==-1&&v.Adjacent(p));  // ↳ Wählt eine tatsächlich erreichbare Erweiterung.
        Check(!v.BuyLand(parcel.Key).Ok&&v.Earnings(1).FarmSquareMetres==576,"Abgelehnter Zukauf");  // ↳ Eine fehlende Zahlung verändert den Nenner nicht.
        Do(v.Hire());  // ↳ Die Aushilfe wird ohne Verkauf als Aufwand verbucht.
        Check(v.Earnings(1) is {Result:-18,ResultPerSquareMetre:-.03125m},"Verlust auf der Startparzelle");  // ↳ 18 Euro auf 576 m² bleiben vor der Anzeige ungerundet.
        Do(v.Finish());  // ↳ Der Grundstückskauf gehört zum Folgetag.
        v.F.Money+=600;  // ↳ Einmalige Testfinanzierung außerhalb des Ergebnisses für zwei echte Käufe.
        Do(v.BuyLand(parcel.Key));  // ↳ Der erste Kauf unterbricht die konstante Flächenbasis.
        Do(v.BuyLand(v.S.Land.First(p=>p.Owner==-1&&v.Adjacent(p)).Key));  // ↳ Beide Käufe landen in einer Anlage desselben Tages.
        v=Reload(v);  // ↳ Vergleicht Bücher, Hof und Auswertung vor und nach dem Laden.
        Check(v.Earnings(1) is {Result:0,FarmSquareMetres:null,ResultPerSquareMetre:null},"Zukauftag ohne Flächenbezug");  // ↳ Keine nachträgliche Verteilung auf den vergrößerten Hof.
        Do(v.Finish());  // ↳ Erst ab diesem Tag sind alle drei Parzellen durchgängig im Besitz.
        Do(v.Hire());  // ↳ Gleiche Schichtkosten erlauben den unabhängigen Flächenvergleich.
        byte[] raw=ValleyStore.Encode(v);  // ↳ Sichert die Bücher vor dem Wechsel der Auswertung.
        Check(v.Earnings(1) is {FarmSquareMetres:1728} today&&today.ResultPerSquareMetre==-18m/1728m,"Drei eigene Parzellen");  // ↳ Zählt Grundstücke statt Anlagenzeilen.
        foreach(int days in new[]{2,7,28,112})  // ↳ Prüft die Grenze am ersten Auswertungstag und alle längeren Fenster.
            Check(v.Earnings(days).ResultPerSquareMetre==null,"Zeitraum mit Landkauf");  // ↳ Auch am ersten Tag fehlt die genaue Kaufzeit.
        Check(raw.SequenceEqual(ValleyStore.Encode(v)),"Flächenauswertung bucht nichts");  // ↳ Kasse und Spielzustand bleiben bytegleich.
        Audit(Reload(v),600);  // ↳ Nur die Testfinanzierung darf außerhalb der Rechnung stehen.
        Do(v.Finish());  // ↳ Schiebt den Kauftag aus dem Zweitagesfenster.
        Check(v.Earnings(2).FarmSquareMetres==1728,"Zwei volle Tage nach dem Zukauf");  // ↳ Belegt den Bezugswert vor dem künstlichen Verlust eines Tagesberichts.
        v.F.Reports.Clear();  // ↳ Simuliert eine Lücke im Tagesbuch außerhalb des heutigen Tags.
        Check(v.Earnings(2).ResultPerSquareMetre==null&&v.Earnings(1).FarmSquareMetres==1728,"Lücke nur im gewählten Zeitraum");  // ↳ Heute bleibt auch ohne Vortagsbeleg unabhängig lesbar.
        Console.WriteLine("OK HOFFERGEBNIS · 18 € Verlust auf 576 und 1728 m² · zwei Zukäufe am selben Tag · Zeitraum mit Kauf ohne Quotient · Speichern und Laden");  // ↳ Hält die Grenzen der Flächenrechnung fest.
    }  // ↳ Ende der Probe zur Hoffläche.
    static void GardenAsset(){  // ↳ Der Stuhl gehört zur Terrasse und hat keine eigene Anlagenkarte.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Genug Testkapital für beide Anschaffungen bereitstellen.
        Do(v.Build("terrace",new(3,-4),1));  // ↳ Zuerst die Sitzgruppe samt Stühlen erwerben.
        int table=v.S.Sites.Single(b=>b.Kind=="terrace"&&b.Owner==0).Id;  // ↳ Die Terrasse behält ihre Kennung beim Herausstellen.
        Do(v.Build("stand",new(7,7)));  // ↳ Ein zweites Bauwerk mit eigener Anlagenkarte erwerben.
        int retired=v.At(new(7,7))!.Id;  // ↳ Die spätere Kennung wäre formal auch für einen Gartenstuhl gültig.
        Do(v.Dismantle(retired));  // ↳ Die Karte bleibt bis zum Abend im Buch.
        decimal cash=v.F.Money;  // ↳ Das Umstellen darf den Kassenstand nicht ändern.
        Do(v.PlaceGardenFurniture(v.By(table)!,1,new Site(0,"chair",new(2,2),0,0){Pivot=new FinePoint(50,50)}));  // ↳ Einen freien Standort mit eigener Kennung wählen.
        v=Reload(v);  // ↳ Ein zulässiger offener Abgang muss vor Tagesende ladbar bleiben.
        decimal rest=v.AssetRegister().Single(a=>a.Site==retired&&a.Kind=="bau").Worth;  // ↳ Den noch auszubuchenden Restwert aus der echten Karte lesen.
        Check(rest>0&&v.By(retired)==null&&v.F.Money==cash,"Abgebauter Stand bis zum Tagesabschluss");  // ↳ Nur das Buch enthält noch die Standkennung.
        Reject(v,w=>{  // ↳ Stuhl und Tischverweis in einer Kopie übereinstimmend verfälschen.
            var seat=w.By(table)!;  // ↳ Die frisch geladene Sitzgruppe verwenden.
            var chair=w.FurnitureLocation(seat,1);  // ↳ Nur die Kennung des herausgestellten Stuhls ändern.
            w.S.Sites[w.S.Sites.IndexOf(chair)]=chair with{Id=retired};  // ↳ Den offenen Anlagenabgang mit einem Stuhl überdecken.
            w.S.Sites[w.S.Sites.IndexOf(seat)]=seat with{Chairs=seat.ChairColours.WithGarden(1,retired)};  // ↳ Die Zuordnung zum Tisch bleibt eindeutig.
        },"Gartenstuhl übernimmt Anlagenkarte des Hofstands");  // ↳ Das Buch darf den abgebauten Stand nicht weiter abschreiben.
        Do(v.Finish());v=Reload(v);  // ↳ Den unveränderten Hof regulär abschließen und erneut laden.
        int id=v.FurnitureLocation(v.By(table)!,1).Id;  // ↳ Der Stuhl steht nach dem Abschluss weiter im Garten.
        Check(id>retired&&v.AssetRegister().All(a=>a.Site!=retired&&a.Site!=id)&&v.Earnings(2).Disposal==rest,"Abgang ohne Stuhlanlage");  // ↳ Nur der Restwert des Hofstands geht ab.
        Console.WriteLine("OK STUHLANLAGE · offener Hofstandabgang, fremde Kennung gesperrt, Restwert nach Laden");  // ↳ Den geprüften Sonderfall im Protokoll nennen.
    }  // ↳ Ende der Anlagenprobe für Gartenstühle.
    public static void Run(){  // ↳ Definiert die Aktion Run
        GardenAsset();  // ↳ Die Kennungen von beweglichen Stühlen gegen offene Anlagenabgänge prüfen.
        AreaResults();  // ↳ Prüft den Flächenbezug der Ergebnisrechnung.
        FirstRadish();  // ↳ Ruft FirstRadish auf
        Twin();  // ↳ Ruft Twin auf
        Uproot();  // ↳ Roden und Neusaat am selben Tag führen über dieselbe Kostenstelle des Beets.
        Supplies();  // ↳ Ruft Supplies auf
        BatteryAssets();  // ↳ Kauf, Übernahme und Ausbuchung von Batteriespeichern prüfen.
        Adoption(Assets());  // ↳ Ruft Adoption mit Assets() auf
        Labour();  // ↳ Ruft Labour auf
        ClockTests.LateShiftSale();  // ↳ Auch ein über den Tageswechsel laufender Verkauf bleibt bei der bezahlten Schicht.
        Staff();  // ↳ Ruft Staff auf
        StaffDays();  // ↳ Ruft StaffDays auf
        Storage();  // ↳ Ruft Storage auf
        Kitchen();  // ↳ Ruft Kitchen auf
        Eggs();  // ↳ Ruft Eggs auf
        Honey();  // ↳ Futter, Gläser und Dochte der Imkerei folgen dem Honig und den Kerzen (Paket 10).
        Herd();  // ↳ Heu, Wolle, Milch und ihre Verarbeitung im Offenstall (Paket 10).
        Cycle();  // ↳ Ruft Cycle auf
        Forecasts();  // ↳ Ruft Forecasts auf
        ForecastLimits();  // ↳ Ruft ForecastLimits auf
        CoolingAfterWages();  // ↳ Prüft die Kühlung in der Kassenprognose nach dem Lohn des Tages.
        CountTexts();  // ↳ Prüft Einzahl und Mehrzahl in Meldungen des Betriebs.
        FarmCounts();  // ↳ Prüft die Einzahl in Imkerei, Teich, Zuchtbuch, Obstbau, Rat und Beetprognose (BP-105.06).
        VerbTests.Run();  // ↳ Prüft das Verb nach einer Stückzahl bei Einkauf, Rückgabe, Lager, Hofrat und Liefervertrag (BP-105.06).
        SplitHarvest();  // ↳ Prüft die Kosten und Versicherung bei mehreren Ladungen.
        PartialCover();  // ↳ Prüft die Erstattung, wenn nach einer Teilernte der Rest gerodet wird.
        FrostCover();  // ↳ Prüft die freiwillige Frostdeckung über den Jahreswechsel.
        Cover();  // ↳ Ruft Cover auf
        Households();  // ↳ Ruft Households auf
        StatementViews();  // ↳ Prüft Lagerwerte und Erklärungen unabhängig von der Reihenfolge der geöffneten Höfe.
        HouseholdPeriods();  // ↳ Prüft vier Wochen mit beiden Verkaufswegen und echten Mahlzeiten.
    }  // ↳ Ende von Run
}  // ↳ Ende von EnterpriseTests
