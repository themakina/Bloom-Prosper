using Bloom;
namespace Tal;

// Betriebsrechnung. Every figure of the statements is traced back to a real booking
// or to a real movement of goods. Injected money must show up as an unbooked change.
public static class EnterpriseTests
{
    static void Check(bool ok,string detail){
        if(!ok)throw new InvalidOperationException("Betriebsrechnung · "+detail);
    }
    static void Do(Result r)=>Check(r.Ok,r.Message);
    static void Wait(Valley v){
        for(int i=0;i<9000&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.1);
        Check(!v.Busy&&v.Player.Next==null&&v.Helper.Next==null,"Arbeit hängt · "+v.Message);
    }
    static void Work(Valley v,Result r){Do(r);Wait(v);}
    static string Print(Valley v)=>System.Text.Json.JsonSerializer.Serialize(new object[]{
        v.ProductResults(),v.ProductResults(7),v.Earnings(1),v.Earnings(Valley.BookWindow+1),v.Balance(),
        v.AssetRegister(),v.SaleNotes(),v.GrowingCosts(),v.SupplyCosts(),
        v.Forecast(),v.ForecastHistory,v.ForecastChecks(),v.WeekChecks()},Data.Json);
    static Valley Reload(Valley v){
        byte[] raw=ValleyStore.Encode(v);
        Check(raw.SequenceEqual(ValleyStore.Encode(v)),"Lesen der Rechnung verändert den Spielstand");
        var w=ValleyStore.Decode(raw);
        Check(raw.SequenceEqual(ValleyStore.Encode(w)),"Speicherprobe");
        Check(Print(v)==Print(w),"Rechnung nach dem Laden");
        return w;
    }
    static void Reject(Valley v,Action<Valley> damage,string what){
        var w=ValleyStore.Decode(ValleyStore.Encode(v));
        damage(w);
        try{ValleyStore.Encode(w);}catch(InvalidDataException){return;}
        throw new InvalidOperationException("Betriebsrechnung · beschädigtes Buch angenommen · "+what);
    }

    // Identities that hold between two tasks of every farm. `paidIn` is money a test placed
    // in the till without a booking. An honest farm never has such a difference.
    public static void Audit(Valley v,decimal paidIn=0){
        Check(Valley.ValidCostBook(v.S),"Form des Betriebsbuchs");
        var b=v.Balance();
        Check(b.Unexplained==paidIn,$"Tag {v.F.Day} · nicht gebuchte Änderung {b.Unexplained} statt {paidIn}");
        Check(b.Equity==b.Opening+b.Earned+b.Unexplained&&b.Total==b.Cash+b.Supplies+b.Growing+b.Goods+b.Assets,"Bilanzgleichung");
        Check(b.Supplies>=0&&b.Growing>=0&&b.Goods>=0&&b.Fixed.All(x=>x.Amount>=0),"negativer Bestandswert");
        if(!v.Busy){
            var origins=v.S.Lots.Select(l=>l.Origin).ToHashSet();
            Check(v.Books.Lots.Keys.All(origins.Contains),"Herstellkosten ohne Ware im Lager");
        }
        foreach(int days in new[]{1,7,Valley.BookWindow+1}){
            var e=v.Earnings(days);
            Check(e.CashChange==e.Result+e.Depreciation+e.Disposal-e.Invested-e.StockChange+e.Funding,$"Kassenbrücke über {days} Tage");
            Check(e.IdleLabour>=0&&e.Losses>=0&&e.Wage>=0&&e.Depreciation>=0&&e.Disposal>=0,"negative Zeile im Ergebnis");
        }
        if(v.BooksSince!=1)return;
        var all=v.ProductResults();
        Check(all.Sum(r=>r.Revenue)==v.F.Stats["revenue"]&&all.Sum(r=>r.Sold)==v.F.Stats["sold"],"Erlöse und Stückzahlen gegen die Hofstatistik");
        Check(all.Sum(r=>r.Lost)<=v.S.Spoiled,"Verderb gegen die Lagerstatistik");
    }

    static void Sow(Valley v,Cell p,string crop="radish"){
        if(v.At(p)==null)Work(v,v.Order("hoe",p));
        Work(v,v.Order("sow",p,crop));
        if(!v.Game.Wet(v.F.Find(v.At(p)!.Id)!))Work(v,v.Order("water",p));
    }
    static void Ripen(ref Valley v,Cell p,decimal paidIn){
        for(int night=0;night<9&&!v.F.Find(v.At(p)!.Id)!.Ready;night++){
            Do(v.Finish());
            v=Reload(v);
            Audit(v,paidIn);
            var bed=v.F.Find(v.At(p)!.Id)!;
            if(!bed.Ready&&!v.Game.Wet(bed))Work(v,v.Order("water",p));
        }
        Check(v.F.Find(v.At(p)!.Id)!.Ready,"Beet wird nicht reif");
    }
    static Lot Reap(Valley v,Cell p){
        int next=v.F.Next;
        Work(v,v.Order("harvest",p));
        return v.S.Lots.Single(l=>l.Id>=next);
    }
    static decimal Sell(Valley v,Lot lot,int stall=0,bool staff=false){
        var t=v.Offer(stall==0?v.Market.Id:stall,lot.K,lot.Q,lot.N,staff);
        Check(t!=null&&t.Units==lot.N,"kein Angebot für "+lot.K);
        Work(v,v.Ship(t!));
        return t!.Price;
    }

    // The first sale of a new farm, exactly as a new player reaches it.
    static void FirstRadish(){
        var v=Valley.Create(263);
        var goods=Valley.Content.Goods;
        decimal seeds=4*goods["radish"].Seed+2*goods["carrot"].Seed;
        var open=v.Balance();
        Check(open is {Cash:32,Growing:0,Goods:0,Debt:0,Unexplained:0,Earned:0,Since:1}&&open.Supplies==seeds&&
            open.Opening==32+seeds&&open.Fixed.Length==0&&v.ProductResults().Count==0,"Eröffnungsbilanz");
        Audit(v);
        Cell p=new(0,0);
        int held=v.F.Seeds["radish"];
        Sow(v,p);
        decimal seed=goods["radish"].Seed*(held-v.F.Seeds["radish"]);
        var sown=v.Balance();
        Check(seed>0&&sown.Supplies==seeds-seed&&sown.Growing==seed&&sown.Earned==0&&
            v.GrowingCosts().Single()==new AmountLine(goods["radish"].Name,seed),"Saatgut liegt auf dem Beet");
        Ripen(ref v,p,0);
        var lot=Reap(v,p);
        var reaped=v.Balance();
        Check(v.CostOf(lot)==seed&&reaped.Growing==0&&reaped.Goods==seed&&v.GrowingCosts().Count==0&&
            v.ProductResultOf("radish") is {Sold:0,Stored:>0} stored&&stored.StoredCost==seed,"Ernte trägt die Saatkosten");
        v=Reload(v);
        Audit(v);
        lot=v.S.Lots.Single();
        decimal price=Sell(v,lot);
        var r=v.ProductResultOf("radish",1)!;
        Check(r.Sold==lot.N&&r.Revenue==price&&r.Cost==seed&&r.Costs.Single()==new AmountLine(Valley.SeedPart,seed)&&
            r.Wage==0&&r.Margin==price-seed&&r.Margin>0&&r.Stored==0&&r.StoredCost==0,"Deckungsbeitrag des ersten Radieschens");
        var note=v.SaleNotes("radish").Single();
        Check(note.Via=="Markt"&&note.Units==lot.N&&note.Value==price&&note.Cost==seed&&note.Day==v.F.Day,"Verkaufsbeleg");
        string why=string.Join(" ",v.ExplainProduct("radish",1));
        Check(why.Contains("Saatgut")&&why.Contains("bringt Gewinn")&&why.Contains(Euro.Show(price)),"Erklärung des Gewinns");
        var day=v.Earnings(1);
        Check(day.Revenue==price&&day.Goods==seed&&day.Contribution==price-seed&&day.Result==price-seed&&
            day.CashChange==price&&day.StockChange==-seed&&day.Running.Length==0,"Ergebnis des Verkaufstags");
        var end=v.Balance();
        Check(end.Cash==32+price&&end.Goods==0&&end.Earned==price-seed&&end.Equity==open.Equity+price-seed,"Bilanz nach dem Verkauf");
        Audit(v);
        v=Reload(v);
        Do(v.Finish());
        v=Reload(v);
        Audit(v);
        Check(v.Balance().Earned==price-seed&&v.ProductResultOf("radish")!.Margin==price-seed&&
            v.ProductResultOf("radish",1) is null or {Sold:0},"Abschluss der Nacht");
        Console.WriteLine($"OK KOSTENRECHNUNG ERSTER VERKAUF · Saatgut {Euro.Show(seed)} wandert vom Vorrat über das Beet in die Ernte · Erlös {Euro.Show(price)} · Deckungsbeitrag {Euro.Show(price-seed)} · Bilanz geht auf · Speichern und Laden");
    }

    // Purchases are supplies until they are used. Free seed dilutes the average.
    static void Supplies(){
        var v=Valley.Create(263);
        v.F.Money=200;
        const decimal paidIn=168;
        Audit(v,paidIn);
        var goods=Valley.Content.Goods;
        decimal start=v.Balance().Supplies,list=goods["radish"].Seed,ten=v.Game.PurchasePrice("radish",10);
        Check(ten<10*list,"Mengenrabatt");
        Do(v.Buy("radish",10));
        var bought=v.Earnings(1);
        Check(v.Balance().Supplies==start+ten&&bought.Running.Length==0&&bought.Result==0&&bought.StockChange==ten&&bought.CashChange==-ten,
            "Saatkauf ist Vorrat, kein Aufwand");
        Do(v.Game.Gift());
        Check(v.Balance().Supplies==start+ten&&v.F.Seeds["radish"]==16,"geschenktes Saatgut kostet nichts");
        decimal pool=4*list+ten;
        Cell p=new(0,0),second=new(-2,0);
        Sow(v,p);
        int used=16-v.F.Seeds["radish"];
        decimal first=Euro.Round(pool*used/16);
        Check(v.Balance().Growing==first&&first<list*used,"gleitender Durchschnitt mit Rabatt und Geschenk");
        // Fachmarkt: paid at the till, at home only after the walk.
        var q=v.QuoteBasket([new("pea",1),new("compost",1)]);
        decimal before=v.Balance().Supplies;
        Do(v.Checkout(q));
        Check(v.Balance().Supplies==before+q.Cost&&v.Earnings(1).Running.Length==0,"bezahlte Ware auf dem Weg zählt zum Vorrat");
        Audit(v,paidIn);
        v=Reload(v);
        Work(v,v.CollectGoods());
        Check(v.PendingPurchase==null&&v.Balance().Supplies==before+q.Cost,"Lieferung ändert den Wert nicht");
        decimal pea=q.Lines.Single(l=>l.Key=="pea").Price,compost=q.Lines.Single(l=>l.Key=="compost").Price;
        Sow(v,second,"pea");
        Work(v,v.Order("feed",second));
        var costs=v.Books.Centres[v.At(second)!.Id];
        Check(costs.K=="pea"&&costs.Parts[Valley.SeedPart]==pea&&costs.Parts[Valley.FeedPart]==compost&&
            v.Balance().Supplies==before&&v.Balance().Growing==first+pea+compost,"Fachmarktware auf dem Beet");
        Audit(v,paidIn);
        // One radish is eaten, not sold.
        Ripen(ref v,p,paidIn);
        var lot=Reap(v,p);
        v.S.Body=v.S.Body with{Hunger=60};
        Work(v,v.Refresh("snack"));
        var eaten=v.ProductResultOf("radish")!;
        Check(v.S.Lots.Sum(l=>l.N)==lot.N-1&&eaten.Own==1&&eaten.OwnCost==Euro.Round(first/lot.N)&&eaten.Sold==0&&
            v.ExplainProduct("radish").Any(x=>x.Contains("Selbst verbraucht")),"Eigenverbrauch");
        Audit(v,paidIn);
        v=Reload(v);
        Console.WriteLine($"OK KOSTENRECHNUNG VORRAT · 10 Saatportionen {Euro.Show(ten)} statt {Euro.Show(10*list)} · Geschenk verdünnt auf {Euro.Show(first)} je Aussaat · Fachmarkt {Euro.Show(q.Cost)} erst Vorrat, dann Beet · Eigenverbrauch {Euro.Show(eaten.OwnCost)}");
    }

    // Buildings and equipment are assets. They wear day by day and leave the books when removed.
    static Valley Assets(){
        var v=Valley.Create(263);
        v.F.Money=900;
        const decimal paidIn=868;
        int year=4*v.F.Options.Length;
        decimal stand=Spec.All["stand"].Price,shed=Spec.All["shed"].Price,lamp=Spec.All["lamp"].Price;
        Do(v.Build("stand",new(7,7)));
        int id=v.At(new(7,7))!.Id;
        var built=v.Earnings(1);
        Check(built.Invested==stand&&built.Running.Length==0&&built.Result==0&&built.CashChange==-stand,"Bau ist Anlage, kein Aufwand");
        Check(v.AssetRegister().Single() is {Kind:"bau",Worn:0,Day:1} card&&card.Cost==stand&&card.Life==10*year&&
            card.Site==id&&card.Name==Spec.All["stand"].Name&&card.Left==card.Life,"Anlagenkarte");
        Do(v.Upgrade());
        Do(v.Build("shed",new(4,3)));
        int room=v.At(new(4,3))!.Id;
        Do(v.Install(room));
        for(int i=0;i<3;i++)Do(v.Build("lamp",new(i-6,5)));
        var parcel=v.S.Land.Where(x=>x.Owner==-1).First(v.Adjacent);
        decimal land=parcel.Price;
        Do(v.BuyLand(parcel.Key));
        // A line taken back on the same day leaves no trace.
        string state=Print(v);
        Do(v.BuildLine("path",[new(-1,0),new(0,0),new(1,0)]));
        Check(Print(v)!=state&&v.CanUndoLine,"Streckenbau");
        Do(v.UndoLine());
        Check(Print(v)==state,"Rücknahme der Strecke");
        var cards=v.AssetRegister();
        decimal cost=stand+Valley.BasketCost+shed+Valley.Cooler.Price+3*lamp+land;
        Check(cards.Sum(a=>a.Cost)==cost&&cards.Count==6&&v.Earnings(1) is {Result:0,Running.Length:0} e&&e.Invested==cost&&
            cards.Single(a=>a.Kind=="land") is {Life:0,Left:0}&&cards.Single(a=>a.Kind=="wege") is {Day:7,Site:0} ways&&ways.Cost==3*lamp&&
            cards.Single(a=>a.Kind=="technik").Site==room&&cards.Single(a=>a.Kind=="geraet").Name=="Erntekorb","Anlagenverzeichnis");
        Audit(v,paidIn);
        decimal worn=0;
        for(int night=1;night<=9;night++){
            Do(v.Finish());
            v=Reload(v);
            Audit(v,paidIn);
            worn+=v.Earnings(2).Depreciation-v.Earnings(1).Depreciation;
            Check(v.AssetRegister().Sum(a=>a.Worn)==worn,"Summe der Tagesabschreibungen");
        }
        var old=v.AssetRegister();
        Check(old.Single(a=>a.Kind=="land").Worn==0&&old.Single(a=>a.Kind=="wege").Worn==Euro.Round(3*lamp*2/(6*year))&&
            old.Single(a=>a.Site==id).Worn==Euro.Round(stand*8/(10*year))&&worn>0,"lineare Abschreibung, Sammelposten erst ab der Folgewoche");
        Check(v.Earnings(10).Depreciation==worn&&v.Balance().Earned==-worn,"Abschreibung mindert das Ergebnis, nicht die Kasse");
        // Dismantling writes off what is left.
        decimal rest=old.Single(a=>a.Site==id).Worth,cash=v.F.Money;
        Do(v.Dismantle(id));
        Do(v.Finish());
        v=Reload(v);
        Audit(v,paidIn);
        Check(v.F.Money==cash&&v.AssetRegister().All(a=>a.Site!=id)&&v.Earnings(2).Disposal==rest,"Restwert beim Abbau");
        Console.WriteLine($"OK KOSTENRECHNUNG ANLAGEN · {cards.Count} Anlagen für {Euro.Show(cost)} sind kein Aufwand · {Euro.Show(worn)} Abschreibung in 9 Tagen · Grund ohne Verschleiß · Strecke zurückgenommen · Abbau bucht {Euro.Show(rest)} Restwert aus");
        return v;
    }

    // A farm saved before the books existed receives an opening balance.
    static void Adoption(Valley v){
        // The old farm has already bought seed on the day it is loaded. The books begin with that morning.
        decimal seed=Valley.Content.Goods["radish"].Seed;
        Do(v.Buy("radish"));
        decimal cash=v.F.Money;
        int day=v.F.Day,year=4*v.F.Options.Length;
        v.S.Books=null;
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        var b=v.Balance();
        var cards=v.AssetRegister();
        Check(b is {Unexplained:0,Growing:0,Goods:0}&&b.Since==day&&b.Cash==cash&&b.Earned==-seed&&b.Opening==b.Equity+seed&&
            v.Earnings(1) is {Revenue:0} morning&&morning.Result==-seed&&morning.Running.Single()==new AmountLine("Saatgut",seed)&&
            v.ProductResults().Count==0,"Eröffnungsbilanz eines älteren Hofs am Morgen des Ladetags");
        Check(cards.Single(a=>a.Kind=="bau") is {Day:1} shed&&shed.Cost==Spec.All["shed"].Price&&
            shed.Worn==Euro.Round(shed.Cost*(day-2)/(10*year))&&cards.Any(a=>a.Kind=="technik"&&a.Cost==Valley.Cooler.Price)&&
            cards.Any(a=>a is {Kind:"geraet",Name:"Erntekorb"})&&cards.Single(a=>a.Kind=="land").Cost>0&&
            cards.Single(a=>a.Kind=="wege").Cost==3*Spec.All["lamp"].Price,"übernommene Anlagen");
        Audit(v);
        v=Reload(v);
        Do(v.Finish());
        v=Reload(v);
        Audit(v);
        Check(v.Balance().Earned<0&&v.BooksSince==day,"Abschreibung läuft nach der Übernahme weiter");
        Reject(v,w=>w.S.Books!.Opening+=.001m,"Bruchteil");
        Reject(v,w=>w.S.Books!.Closed=w.F.Day,"Abschluss in der Zukunft");
        Reject(v,w=>w.S.Books!.Assets.Add(new(1,"zauber","Trank",5,10)),"unbekannte Anlage");
        Reject(v,w=>w.S.Books!.Assets.Add(new(1,"bau","Scheune",-5,10)),"negativer Wert");
        Reject(v,w=>w.S.Books!.Inputs["gold"]=5,"unbekannter Vorrat");
        Reject(v,w=>w.S.Books!.Lots[w.F.Next+5]=new(){K="radish"},"Kosten für künftige Ware");
        Reject(v,w=>w.S.Books!.Days.Add(new(){Day=w.F.Day+1}),"Tag in der Zukunft");
        Reject(v,w=>w.S.Books!.Totals["radish"]=new(){Sold=-1},"negative Stückzahl");
        // A changed total is accepted as data, and the balance sheet shows the difference.
        var forged=ValleyStore.Decode(ValleyStore.Encode(v));
        forged.S.Books!.Earned+=5;
        Check(ValleyStore.Decode(ValleyStore.Encode(forged)).Balance().Unexplained==-5,"geänderte Summe bleibt sichtbar");
        Console.WriteLine($"OK KOSTENRECHNUNG ÜBERNAHME · älterer Spielstand erhält an Tag {day} eine Eröffnungsbilanz mit {cards.Count} Anlagen zum Zeitwert · 8 beschädigte Bücher abgelehnt · geänderte Summe steht als ungeklärt in der Bilanz");
    }

    // Mira's shift belongs to what she sold. A shift without a sale stays unassigned.
    static void Labour(){
        var v=Valley.Create(263);
        v.F.Money=300;
        const decimal paidIn=268,shift=Valley.ShiftCost;
        Do(v.Build("stand",new(7,7)));
        int stand=v.At(new(7,7))!.Id;
        Cell p=new(0,0);
        Sow(v,p);
        Ripen(ref v,p,paidIn);
        var lot=Reap(v,p);
        decimal seed=v.CostOf(lot);
        Do(v.Hire());
        decimal price=Sell(v,lot,stand,true);
        var r=v.ProductResultOf("radish",1)!;
        Check(r.Wage==shift&&r.Revenue==price&&r.Cost==seed&&r.Margin==price-seed-shift&&r.Margin<0,"Schichtlohn am offenen Tag");
        string why=string.Join(" ",v.ExplainProduct("radish",1));
        Check(why.Contains("bringt Verlust")&&why.Contains("Verkaufslohn")&&why.Contains("Größter Posten ist der Verkaufslohn"),"Erklärung des Verlusts");
        var open=v.Earnings(1);
        Check(open.Wage==shift&&open.IdleLabour==0&&open.Contribution==r.Margin&&v.SaleNotes().First().Via=="Hofstand","Lohn im Ergebnis des Tages");
        Audit(v,paidIn);
        Do(v.Finish());
        v=Reload(v);
        Audit(v,paidIn);
        Check(v.ProductResultOf("radish",2)!.Wage==shift&&v.Earnings(2) is {IdleLabour:0} closed&&closed.Wage==shift,"Schichtlohn nach der Nacht");
        Do(v.Hire());
        Check(v.Earnings(1) is {Wage:0} idle&&idle.IdleLabour==shift,"Schicht ohne Verkauf");
        Audit(v,paidIn);
        v=Reload(v);
        Console.WriteLine($"OK KOSTENRECHNUNG LOHN · Miras Schicht {Euro.Show(shift)} auf ihr Radieschen: Deckungsbeitrag {Euro.Show(r.Margin,true)} · Schicht ohne Verkauf bleibt Lohn ohne Zuordnung");
    }

    static void Until(Valley v,Func<bool> done,string what){
        for(int i=0;i<60000&&!done();i++)v.Advance(.05);
        Check(done(),what);
    }
    // An employee is paid once when the shift begins. Every finished task carries the wage of its
    // minutes to the bed and from there into the harvest. Minutes without a task stay unassigned.
    static void Staff(){
        var v=Valley.Create(263);
        v.F.Money=100;
        const decimal paidIn=68;
        Cell[] beds=[new(0,0),new(2,0),new(4,0)];
        foreach(var p in beds){Work(v,v.Order("hoe",p));Work(v,v.Order("sow",p,"radish"));}
        foreach(var t in v.F.Tiles)t.Soil.Moisture=10;
        decimal seed=v.Balance().Growing;
        Do(v.Engage("enno",Contract.Aushilfe));
        Do(v.BookShift("enno",v.F.Day,300,120));
        Check(v.Earnings(1) is {IdleLabour:0,Wage:0}&&v.Balance().Growing==seed,"Buchung einer Schicht kostet noch nichts");
        Until(v,()=>v.Employee("enno")!.OnDuty,"Schichtbeginn");
        decimal wage=v.F.Log.Expense["Löhne"];
        Check(wage==Valley.ShiftWage(v.Employee("enno")!.Rate,120)&&v.Earnings(1).IdleLabour==wage&&v.Balance().Growing==seed,"Lohn beim Schichtbeginn ohne Zuordnung");
        Audit(v,paidIn);
        Until(v,()=>v.Employee("enno")!.Body.Work>0,"erste Arbeit");
        v=Reload(v);
        Until(v,()=>!v.Employee("enno")!.OnDuty,"Schichtende");
        decimal care=v.Books.Centres.Values.Sum(c=>c.Parts.GetValueOrDefault(Valley.LabourPart));
        Check(v.F.Tiles.All(t=>v.Game.Wet(t))&&care>0&&care<wage&&v.Books.Centres.Count==3&&
            v.Books.Centres.Values.All(c=>c.Parts.GetValueOrDefault(Valley.LabourPart)>0)&&v.Balance().Growing==seed+care&&
            v.Earnings(1) is {Wage:0} first&&first.IdleLabour==wage-care&&v.F.Log.Expense["Löhne"]==wage,"Gießlohn liegt auf den Beeten");
        Audit(v,paidIn);
        for(int night=0;night<9&&!v.F.Tiles.All(t=>t.Ready);night++){
            Do(v.Finish());
            v=Reload(v);
            Audit(v,paidIn);
            foreach(var t in v.F.Tiles.Where(t=>!t.Ready&&!v.Game.Wet(t)).ToArray())Work(v,v.Order("water",v.By(t.Id)!.At));
        }
        Check(v.F.Tiles.All(t=>t.Ready)&&v.Balance().Growing==seed+care,"Beete reif");
        Do(v.BookShift("enno",v.F.Day,300,120));
        Until(v,()=>v.LoadUnits(v.Employee("enno")!)>0,"Ernte in der Kiste");
        v=Reload(v);
        Until(v,()=>!v.Employee("enno")!.OnDuty,"zweites Schichtende");
        decimal second=v.F.Log.Expense["Löhne"];
        var lots=v.S.Lots.Where(l=>l.K=="radish").ToArray();
        decimal made=lots.Sum(l=>v.CostOf(l)),reaping=made-seed-care;
        var stored=v.Balance();
        Check(lots.Length==3&&v.F.Tiles.All(t=>t.Crop=="")&&stored.Growing==0&&stored.Goods==made&&reaping>0&&reaping<second&&
            lots.All(l=>v.CostOf(l)>seed/3)&&v.Earnings(1) is {Wage:0} day&&day.IdleLabour==second-reaping,"Ernte trägt Saat, Gießlohn und Erntelohn");
        Audit(v,paidIn);
        // A bonus is wage without a task. It never joins the cost of a product.
        Do(v.PayBonus("enno"));
        Check(v.Earnings(1).IdleLabour==second-reaping+Valley.BonusAmount&&v.Balance().Goods==made,"Prämie bleibt Lohn ohne Zuordnung");
        decimal price=0;
        foreach(var lot in lots)price+=Sell(v,lot);
        var r=v.ProductResultOf("radish",1)!;
        decimal labour=r.Costs.Single(c=>c.Name==Valley.LabourPart).Amount;
        Check(labour==care+reaping&&r.Cost==made&&r.Wage==0&&r.Revenue==price&&r.Margin==price-made&&v.Balance().Goods==0,"Lohn der Angestellten im Wareneinsatz");
        var all=v.Earnings(Valley.BookWindow+1);
        Check(all.Wage==0&&all.IdleLabour==wage+second+Valley.BonusAmount-labour&&all.CostOfSales.Single(c=>c.Name==Valley.LabourPart).Amount==labour&&
            all.Result==price-made-all.IdleLabour,"jeder Lohn genau einmal im Ergebnis");
        // A course is a cost of the period.
        Do(v.Finish());
        Do(v.StartCourse("enno","harvest"));
        decimal fee=Valley.CourseFee(Valley.Level(v.Employee("enno")!,"harvest")+1);
        Check(v.Earnings(1).Running.Single()==new AmountLine("Fortbildung",fee)&&v.Earnings(1).IdleLabour==0,"Fortbildung als laufende Kosten");
        Audit(v,paidIn);
        v=Reload(v);
        Console.WriteLine($"OK KOSTENRECHNUNG ANGESTELLTE · Enno Brandt: zwei Schichten {Euro.Show(wage+second)} einmal gebucht · Gießlohn {Euro.Show(care)} auf drei Beeten · Erntelohn {Euro.Show(reaping)} in der Ware · {Euro.Show(labour)} Lohn im Wareneinsatz · Deckungsbeitrag {Euro.Show(r.Margin,true)} · Leerlauf und Prämie {Euro.Show(all.IdleLabour)} ohne Zuordnung · Fortbildung {Euro.Show(fee)} als laufende Kosten");
    }

    // Ten days with a full-time gardener and a helper on call while the owner sells, sows and feeds.
    // The books balance after every stretch of the day, with and without loading in between.
    static void StaffDays(){
        static (string Books,string Facts) Play(bool load){
            var random=new Random(182971);
            var v=Valley.Create(263);
            v.F.Money=900;
            const decimal paidIn=868;
            Do(v.Buy("radish",12));
            Do(v.Buy("compost",4));
            Cell[] beds=[new(0,0),new(2,0),new(4,0),new(6,0),new(8,0),new(10,0)];
            foreach(var p in beds){Work(v,v.Order("hoe",p));Work(v,v.Order("sow",p,"radish"));}
            Do(v.Engage("frieda",Contract.Vollzeit));
            Do(v.Engage("enno",Contract.Aushilfe));
            int loads=0;
            for(int day=0;day<10;day++){
                foreach(var t in v.F.Tiles){
                    // Rain keeps every bed wet. A dry bed under rain is no state a saved farm can hold.
                    if(random.Next(2)==0&&v.F.Weather!="rain")t.Soil.Moisture=10;
                    if(t.Crop!=""&&!t.Ready&&random.Next(4)==0)t.Weed=true;
                }
                if(day%2==0)v.BookShift("enno",v.F.Day,300+5*random.Next(30),120+30*random.Next(5));
                while(v.F.Minutes<1020){
                    double until=v.F.Minutes+20+random.Next(40);
                    for(int i=0;i<4000&&v.F.Minutes<until;i++)v.Advance(.05);
                    Audit(v,paidIn);
                    var tile=v.F.Tiles[random.Next(v.F.Tiles.Count)];
                    var at=v.By(tile.Id)!.At;
                    switch(random.Next(6)){
                        case 0:
                            if(tile.Crop==""&&v.F.Seeds["radish"]==0&&v.F.Money>=10)v.Buy("radish",2);
                            v.Order("sow",at,"radish");break;
                        case 1:v.Order("feed",at);break;
                        case 2:v.Order("harvest",at);break;
                        case 3:
                            if(v.Busy||v.S.Lots.FirstOrDefault(l=>l.K=="radish"&&v.Employee("frieda")!.Load?.Contains(l.Id)!=true&&
                                v.Employee("enno")!.Load?.Contains(l.Id)!=true) is not {} lot)break;
                            if(v.Offer(v.Market.Id,lot.K,lot.Q,lot.N,false) is {} offer&&offer.Units==lot.N)v.Ship(offer);
                            break;
                        case 4:v.Cancel();break;
                    }
                    bool save=random.Next(3)==0;
                    if(save&&load){v=Reload(v);loads++;}
                }
                v.Cancel();
                Wait(v);
                Do(v.Finish());
                if(load)v=Reload(v);
                Audit(v,paidIn);
            }
            var all=v.Earnings(Valley.BookWindow+1);
            var radish=v.ProductResultOf("radish")!;
            decimal wages=v.Payroll.Sum(p=>p.Amount);
            decimal inGoods=radish.Costs.Where(c=>c.Name==Valley.LabourPart).Sum(c=>c.Amount);
            decimal bound=v.Books.Centres.Values.Concat(v.Books.Lots.Values).Sum(c=>c.Parts.GetValueOrDefault(Valley.LabourPart));
            Check(v.StaffTotals.Shifts>=10&&v.StaffTotals.Tasks>=30&&radish.Sold>=6&&radish.Sold==v.F.Stats["sold"]&&radish.Revenue==v.F.Stats["revenue"]&&
                inGoods>0&&bound>0&&all.Wage==0&&all.IdleLabour>0&&wages==inGoods+bound+all.IdleLabour&&radish.Lost==0&&
                radish.Costs.Any(c=>c.Name==Valley.FeedPart)&&all.CashChange==v.F.Money-900,
                $"Zehn Tage · {v.StaffTotals.Shifts} Schichten · {v.StaffTotals.Tasks} Arbeiten · {radish.Sold} verkauft · Löhne {wages} · in der Ware {inGoods} · gebunden {bound} · Leerlauf {all.IdleLabour}");
            return (System.Text.Json.JsonSerializer.Serialize(v.S.Books,Data.Json)+Print(v),
                $"{v.StaffTotals.Shifts} Schichten · {v.StaffTotals.Tasks} Arbeiten · Löhne {Euro.Show(wages)} genau einmal · davon {Euro.Show(inGoods)} in verkaufter Ware, "+
                $"{Euro.Show(bound)} auf Beet und im Lager, {Euro.Show(all.IdleLabour)} ohne Zuordnung · {radish.Sold} Radieschen für {Euro.Show(radish.Revenue)} · "+
                $"Deckungsbeitrag {Euro.Show(radish.Margin,true)} · Ergebnis {Euro.Show(all.Result,true)}"+(load?$" · {loads} Zwischenstände":""));
        }
        var straight=Play(false);var loaded=Play(true);
        Check(straight.Books==loaded.Books,"Zwischenladen verändert das Betriebsbuch mit Angestellten");
        Console.WriteLine("OK KOSTENRECHNUNG ZEHN TAGE · "+loaded.Facts+" · Bilanz nach jedem Abschnitt ohne Differenz · Buch mit und ohne Laden gleich");
    }

    // Fees and cooling power follow the goods. Spoilage shows what the lost piece had cost.
    static void Storage(){
        var v=Valley.Create(263);
        v.F.Money=600;
        const decimal paidIn=568;
        var lake=v.S.Sites.Single(b=>b.Kind=="lake");
        Do(v.Build("shed",new(4,3)));
        int room=v.At(new(4,3))!.Id;
        Do(v.Install(room));
        Do(v.ConfigureCold(room,2,200));
        Do(v.BuyRod());
        Work(v,v.Fish(v.PreviewFishing(lake.Id,"fish_catch","carp")));
        Work(v,v.Fish(v.PreviewFishing(lake.Id,"fish_catch","tench")));
        var carp=v.S.Lots.Single(l=>l.K=="carp");
        var tench=v.S.Lots.Single(l=>l.K=="tench");
        decimal ticket=Fishery.Bait+Fishery.Permit;
        Check(v.CostOf(carp)==ticket&&v.CostOf(tench)==Fishery.Bait&&v.Balance().Goods==ticket+Fishery.Bait&&
            v.Earnings(1).Running.All(x=>x.Name!="Angeln"),"Tageskarte und Köder liegen auf dem Fang");
        var move=v.PlanFreight(new(0,room,1,Lot:carp.Id));
        Check(move.CanStart,move.Reason);
        Work(v,v.Send(move));
        Check(v.CostOf(v.S.Lots.Single(l=>l.K=="carp"))==ticket&&v.SaleNotes().Count==0,"Umlagerung ist kein Verkauf");
        Audit(v,paidIn);
        for(int night=0;night<2;night++){
            Do(v.Finish());
            v=Reload(v);
            Audit(v,paidIn);
        }
        carp=v.S.Lots.Single();
        var lost=v.ProductResultOf("tench")!;
        Check(carp.K=="carp"&&lost is {Lost:1,Sold:0,Stored:0}&&lost.Loss==Fishery.Bait&&
            v.ExplainProduct("tench").Any(x=>x.Contains("Verdorben")),"Verderb im Hoflager");
        decimal chill=v.CostOf(carp)-ticket;
        var days=v.Earnings(3);
        Check(chill>0&&days.Running.All(x=>x.Name!="Kühlstrom")&&days.Losses==Fishery.Bait,"Kühlstrom liegt auf der gekühlten Ware");
        var round=v.PlanFreight(new(room,-1,1));
        Check(round.CanStart,round.Reason);
        Work(v,v.Send(round));
        var sold=v.ProductResultOf("carp",1)!;
        Check(sold.Sold==1&&sold.Revenue==round.Value&&sold.Cost==ticket+chill&&
            sold.Costs.Contains(new AmountLine(Valley.FeePart,ticket))&&sold.Costs.Contains(new AmountLine(Valley.CoolingPart,chill))&&
            v.SaleNotes("carp").Single() is {Via:"Dorfrunde"} note&&note.Cost==ticket+chill,"Verkauf aus dem Kühllager");
        Audit(v,paidIn);
        v=Reload(v);
        Console.WriteLine($"OK KOSTENRECHNUNG LAGER · Karpfen trägt Tageskarte {Euro.Show(ticket)} und Kühlstrom {Euro.Show(chill)} · ungekühlte Schleie verdirbt mit {Euro.Show(Fishery.Bait)} · Umlagerung ohne Beleg · Dorfrunde {Euro.Show(round.Value)}");
    }

    // The kitchen folds ingredients, cooking cost and the jar into the product.
    static void Kitchen(){
        var v=Valley.Create(263);
        v.F.Money=600;
        const decimal paidIn=568;
        var lake=v.S.Sites.Single(b=>b.Kind=="lake");
        var goods=Valley.Content.Goods;
        Do(v.Build("kitchen",new(4,1)));
        int k=v.S.Workshops.Single().Id;
        Do(v.BuyRod());
        Work(v,v.Fish(v.PreviewFishing(lake.Id,"fish_catch","carp")));
        var carp=v.S.Lots.Single();
        decimal ticket=Fishery.Bait+Fishery.Permit,fuel=goods["broth"].Cost;
        Work(v,v.Prepare(k,"broth",carp.Q));
        Check(v.S.Lots.Count==0&&v.Balance() is {Goods:0} cooking&&cooking.Growing==ticket+fuel&&
            v.GrowingCosts().Single()==new AmountLine(goods["broth"].Name,ticket+fuel)&&
            v.Earnings(1).Running.All(x=>x.Name!="Verarbeitung"),"Fang und Herd liegen auf dem Kochgang");
        // A recipe with a container. Two are bought, one is used.
        string preserve=goods.First(x=>Valley.Content.Recipe(x.Key)&&x.Value.RequiresContainer).Key;
        string pack=Valley.Library.Recipes[preserve].Pack;
        decimal jars=Valley.PackQuote(pack,2);
        Do(v.BuyPacks(pack,2));
        Check(v.Books.Inputs[pack]==jars&&v.Earnings(1).Running.All(x=>x.Name!="Gebinde"),"Gebinde sind Vorrat");
        var jam=goods[preserve];
        for(int i=0;i<jam.Count;i++){
            v.F.House[jam.Input][1]++;
            v.S.Lots.Add(new(v.F.Next++,jam.Input,1,1,v.F.Day,v.F.Day+Valley.ShelfLife(jam.Input)-1));
        }
        Work(v,v.Prepare(k,preserve,1));
        int pot=v.F.Kitchen.Single(b=>b.K==preserve).Id;
        decimal jar=Euro.Round(jars/2);
        Check(v.Books.Centres[pot].Parts.Count==2&&v.Books.Centres[pot].Parts[Valley.ProcessPart]==jam.Cost&&
            v.Books.Centres[pot].Parts[Valley.PackPart]==jar&&v.Books.Inputs[pack]==jars-jar,"zugekaufte Zutat ohne Kosten, Herd und Glas mit Kosten");
        Audit(v,paidIn);
        Do(v.Finish());
        v=Reload(v);
        Audit(v,paidIn);
        Work(v,v.FetchJar(k,v.F.Kitchen.Single(b=>b.K=="broth").Id));
        var glass=v.S.Lots.Single();
        Check(glass.K=="broth"&&v.CostOf(glass)==ticket+fuel&&v.GrowingCosts().Count==1,"Glas trägt Zutaten und Verarbeitung");
        decimal price=Sell(v,glass);
        var r=v.ProductResultOf("broth",1)!;
        Check(r.Costs.Length==2&&r.Costs.Contains(new AmountLine(Valley.InputPart,ticket))&&
            r.Costs.Contains(new AmountLine(Valley.ProcessPart,fuel))&&r.Margin==price-ticket-fuel&&
            v.ProductResultOf("carp") is null or {Sold:0,Loss:0},"Deckungsbeitrag des Karpfenfonds");
        Audit(v,paidIn);
        v=Reload(v);
        Console.WriteLine($"OK KOSTENRECHNUNG KÜCHE · Karpfenfond: Zutaten {Euro.Show(ticket)} + Verarbeitung {Euro.Show(fuel)} · Erlös {Euro.Show(price)} · Deckungsbeitrag {Euro.Show(r.Margin,true)} · {jam.Name} bindet Herd {Euro.Show(jam.Cost)} und Gebinde {Euro.Show(jar)}");
    }

    // Feed becomes the cost of the egg. The hen is an asset, the coop a building.
    static void Eggs(){
        var v=Valley.Create(263);
        v.F.Money=400;
        const decimal paidIn=368;
        Do(v.Build("coop",new(4,1)));
        int coop=v.S.Flocks.Single().Id;
        Work(v,v.Poultry(coop,"hen"));
        decimal wheat=v.Game.Cost("wheat"),start=v.Balance().Supplies;
        Do(v.Game.Buy("wheat"));
        Check(v.Balance().Supplies==start+wheat&&v.Earnings(1).Running.Length==0,"Futterkauf ist Vorrat");
        Work(v,v.Poultry(coop,"feed"));
        Work(v,v.Poultry(coop,"water"));
        Check(v.Balance().Supplies==start&&v.GrowingCosts().Single()==new AmountLine(Valley.Content.Goods["egg"].Name,wheat),"Futter liegt auf dem Stall");
        var cards=v.AssetRegister();
        Check(cards.Count==2&&cards.Single(a=>a.Kind=="tier").Cost==Flock.HenPrice&&
            cards.Single(a=>a.Kind=="bau") is {} house&&house.Cost==Spec.All["coop"].Price&&house.Site==coop,"Stall und Huhn sind Anlagen");
        Audit(v,paidIn);
        Do(v.Finish());
        v=Reload(v);
        Audit(v,paidIn);
        Work(v,v.Poultry(coop,"collect"));
        var egg=v.S.Lots.Single();
        Check(egg.K=="egg"&&v.CostOf(egg)==wheat&&v.GrowingCosts().Count==0,"Ei trägt das Futter");
        decimal price=Sell(v,egg);
        var r=v.ProductResultOf("egg",1)!;
        Check(r.Costs.Single()==new AmountLine(Valley.FodderPart,wheat)&&r.Margin==price-wheat,"Deckungsbeitrag des Eis");
        Audit(v,paidIn);
        v=Reload(v);
        Console.WriteLine($"OK KOSTENRECHNUNG STALL · Futter {Euro.Show(wheat)} wird zum Ei · Erlös {Euro.Show(price)} · Deckungsbeitrag {Euro.Show(r.Margin,true)} · Huhn {Euro.Show(Flock.HenPrice)} und Stall {Euro.Show(Spec.All["coop"].Price)} als Anlage");
    }

    // From purchase to balance sheet on an honest farm with 32 €: seed with discount, compost from the
    // garden centre, a loan, three beds, Mira's shift, one night in store and the sale by hand.
    static void Cycle(){
        var v=Valley.Create(263);
        var goods=Valley.Content.Goods;
        Do(v.SetMoneyRules(new(CreditRisk.Normal,true,false)));
        Do(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,20,2)));
        var funded=v.Balance();
        Check(funded is {Debt:20,Cash:52,Unexplained:0,Earned:0}&&v.Earnings(1) is {Funding:20,Result:0,CashChange:20},"Kredit ist Geld und Schuld, kein Ertrag");
        decimal five=v.Game.PurchasePrice("radish",5);
        Do(v.Buy("radish",5));
        var q=v.QuoteBasket([new("compost",1)]);
        Do(v.Checkout(q));
        Work(v,v.CollectGoods());
        Audit(v);
        Cell[] beds=[new(0,0),new(-2,0),new(-4,0)];
        foreach(var p in beds)Sow(v,p);
        Work(v,v.Order("feed",beds[0]));
        decimal growing=v.Balance().Growing;
        Check(growing>q.Cost&&v.Balance().Earned==0&&v.Earnings(1) is {Running.Length:0,Result:0},"Einkauf und Anbau sind noch kein Aufwand");
        Audit(v);
        Ripen(ref v,beds[0],0);
        foreach(var p in beds.Skip(1))Check(v.F.Find(v.At(p)!.Id)!.Ready,"Nachbarbeet");
        var lots=beds.Select(p=>Reap(v,p)).ToArray();
        Check(v.Balance() is {Growing:0} reaped&&reaped.Goods==growing&&lots.Sum(v.CostOf)==growing&&
            v.CostOf(lots[0])>v.CostOf(lots[1]),"gedüngtes Beet trägt den Kompost");
        // Mira carries one radish to the market. Her shift makes this piece a loss.
        Do(v.Hire());
        decimal hired=Sell(v,lots[1],0,true);
        var first=v.ProductResultOf("radish",1)!;
        Check(first.Margin==hired-v.SaleNotes().First().Cost-Valley.ShiftCost&&first.Margin<0&&first.Stored==lots[0].N+lots[2].N,"Verkauf mit Schichtlohn");
        string loss=string.Join(" ",v.ExplainProduct("radish",1));
        Check(loss.Contains("bringt Verlust")&&loss.Contains("Im Lager"),"Erklärung mit Lagerbestand");
        Audit(v);
        Do(v.Finish());
        v=Reload(v);
        Audit(v);
        // The stored radishes are sold by hand on the next day.
        decimal own=0,cost=0;
        foreach(var lot in v.S.Lots.OrderBy(l=>l.Id).ToArray()){
            cost+=v.CostOf(lot);
            own+=Sell(v,lot);
        }
        var second=v.ProductResultOf("radish",1)!;
        Check(second.Margin==own-cost&&second.Margin>0&&second.Wage==0&&second.Stored==0,"Verkauf von Hand nach einer Nacht im Lager");
        Check(string.Join(" ",v.ExplainProduct("radish",1)).Contains("bringt Gewinn"),"Erklärung des Gewinns");
        var total=v.ProductResultOf("radish")!;
        var run=v.Earnings(Valley.BookWindow+1);
        Check(total.Revenue==hired+own&&total.Cost==growing&&total.Wage==Valley.ShiftCost&&total.Margin==hired+own-growing-Valley.ShiftCost&&
            run.Revenue==total.Revenue&&run.Goods==growing&&run.Wage==Valley.ShiftCost&&run.IdleLabour==0&&run.Contribution==total.Margin&&
            run.Result==total.Margin&&run.Funding==20,"Ergebnis seit Eröffnung");
        var b=v.Balance();
        Check(b.Debt==20&&b.Goods==0&&b.Growing==0&&b.Earned==total.Margin&&b.Cash==32+20-five-q.Cost-Valley.ShiftCost+hired+own&&
            b.Equity==32+funded.Supplies+total.Margin&&b.Unexplained==0,"Bilanz");
        Audit(v);
        // The first instalment is due on day 8. Interest is a cost, repayment is not.
        while(v.F.Day<9){
            Do(v.Finish());
            v=Reload(v);
            Audit(v);
        }
        var paid=v.Earnings(Valley.BookWindow+1);
        Check(v.Balance().Debt==10&&paid.Funding==10&&paid.Interest>0&&paid.Result==total.Margin-paid.Interest&&
            v.Balance().Earned==paid.Result,"Rate und Zins");
        Console.WriteLine($"OK KOSTENRECHNUNG KREISLAUF · 32,00 € und 20,00 € Kredit · Saat mit Rabatt {Euro.Show(five)} und Fachmarkt {Euro.Show(q.Cost)} · 3 Beete · Miras Radieschen {Euro.Show(first.Margin,true)}, eigene Verkäufe {Euro.Show(second.Margin,true)} · Ergebnis {Euro.Show(paid.Result,true)} · Zins {Euro.Show(paid.Interest)} · Bilanz ohne Differenz an {v.F.Day} Tagen");
    }

    // A farm that was saved and loaded on the way keeps exactly the same books as one that kept running,
    // although supplies and cost centres disappear and return in between.
    static void Twin(){
        string Play(bool load){
            var v=Valley.Create(263);
            void Load(){if(load)v=ValleyStore.Decode(ValleyStore.Encode(v));}
            Cell[] beds=[new(0,0),new(-2,0),new(-4,0),new(-6,0)];
            foreach(var p in beds)Sow(v,p);
            Check(v.F.Seeds["radish"]==0&&!v.Books.Inputs.ContainsKey("radish"),"Saatvorrat aufgebraucht");
            Load();
            Do(v.Buy("compost"));
            Do(v.Buy("radish"));
            for(int night=0;night<9&&!v.F.Find(v.At(beds[0])!.Id)!.Ready;night++){
                Do(v.Finish());
                foreach(var p in beds)
                    if(v.F.Find(v.At(p)!.Id) is {Ready:false} bed&&!v.Game.Wet(bed))Work(v,v.Order("water",p));
            }
            var lot=Reap(v,beds[0]);
            Check(!v.Books.Centres.ContainsKey(v.At(beds[0])!.Id),"Kostenstelle des Beets geleert");
            Load();
            Sow(v,beds[0]);
            Work(v,v.Order("feed",beds[0]));
            Sell(v,lot);
            Load();
            Do(v.Finish());
            Audit(v);
            return System.Text.Json.JsonSerializer.Serialize(v.S.Books,Data.Json)+Print(v);
        }
        string straight=Play(false),loaded=Play(true);
        Check(straight==loaded,"Zwischenladen verändert das Betriebsbuch");
        Console.WriteLine("OK KOSTENRECHNUNG ZWILLING · Hof mit drei Ladevorgängen führt Zeichen für Zeichen dasselbe Betriebsbuch wie der durchgespielte Hof · Vorrat und Kostenstelle verschwinden und kehren zurück");
    }

    static void WaterBeds(Valley v){
        foreach(var t in v.F.Tiles.Where(t=>t.Crop!=""&&!t.Ready&&!v.Game.Wet(t)).ToArray())Work(v,v.Order("water",v.By(t.Id)!.At));
    }
    // Independent valuation: the beds of one crop sold piece by piece into today's market.
    static decimal BedWorth(Valley v,string crop){
        decimal value=0;int seen=0;
        foreach(var g in v.F.Tiles.Where(t=>t.Crop==crop).GroupBy(v.Game.Grade).OrderBy(g=>g.Key)){
            int n=g.Sum(v.Game.HarvestUnits);
            for(int i=0;i<n;i++)value+=v.Game.Price(crop,g.Key,seen+i);
            seen+=n;
        }
        return value;
    }
    static Valley Night(Valley v,decimal paidIn=0){
        Do(v.Finish());
        v=Reload(v);
        Audit(v,paidIn);
        return v;
    }
    // The forecast only reads. On a day on which nothing else happens the till closes exactly with
    // its lower bound. A sale lifts the evening into the range, an unplanned purchase pushes it below.
    static void Forecasts(){
        var v=Valley.Create(263);
        var goods=Valley.Content.Goods;
        byte[] raw=ValleyStore.Encode(v);
        var empty=v.Forecast();
        Check(empty is {Day:1,Cash:32,StockUnits:0,Stock:0,Fixed:0,Units:0,Low:32,High:32,Short:null,Result:0,Recovery:false}&&
            empty.Days.Select(d=>d.Day).SequenceEqual(Enumerable.Range(1,Valley.ForecastDays))&&
            v.ForecastHistory.Count==0&&v.ForecastChecks().Count==0&&v.WeekChecks().Count==0,"Prognose des leeren Hofs");
        string first=string.Join(" ",v.ExplainForecast(empty));
        Check(first.Contains("keine festen Zahlungen")&&first.Contains("wird kein Beet reif")&&first.Contains(Euro.Show(32))&&
            first.Contains("bucht und reserviert nichts"),"Sätze zum leeren Hof");
        Check(raw.SequenceEqual(ValleyStore.Encode(v)),"Prognose verändert den Spielstand");

        // Three beds: earliest harvest, value at today's market price, cost so far.
        Cell[] beds=[new(0,0),new(2,0),new(4,0)];
        foreach(var p in beds)Sow(v,p);
        var tiles=beds.Select(p=>v.F.Find(v.At(p)!.Id)!).ToArray();
        int ripe=v.F.Day+goods["radish"].Days,units=tiles.Sum(v.Game.HarvestUnits);
        decimal value=BedWorth(v,"radish");
        var sown=v.Forecast();
        var harvest=sown.Days.Single(d=>d.Beds>0);
        decimal seed=v.Balance().Growing;
        Check(harvest.Day==ripe&&harvest.Beds==3&&harvest.Units==units&&harvest.Harvest==value&&harvest.HarvestCost==seed&&seed>0&&
            tiles.All(t=>v.RipeDay(t)==ripe)&&sown.Low==32&&sown.High==32+value&&sown.Result==value-seed&&
            sown.Days.TakeWhile(d=>d.Day<ripe).All(d=>d.High==32)&&value<units*v.Game.Price("radish",tiles.Max(v.Game.Grade)),"Ernte der drei Beete zum Marktwert mit Sättigung");
        Check(string.Join(" ",v.ExplainForecast(sown)).Contains($"frühestens 3 Beete reif werden: {units} Stück"),"Satz zur Ernte");

        // A loan: the instalment appears on its due day, principal and interest apart.
        Do(v.SetMoneyRules(new(CreditRisk.Normal,true,false)));
        Do(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,20,2)));
        var due=v.Bank.Loan!.Next;
        var week=v.Forecast();
        var longer=v.Forecast(15);
        Check(due is {Day:8,Principal:10,Interest:.2m}&&week.Cash==52&&week.Fixed==0&&week.Low==52&&
            longer.Days.Single(d=>d.Day==8) is {Instalment:10,Interest:.2m}&&longer.Days.Single(d=>d.Day==15) is {Instalment:10,Interest:.1m}&&
            longer.Instalments==20&&longer.Interest==.3m&&longer.Low==52-20.3m&&longer.Days.Count(d=>d.Fixed>0)==2,"Raten am Fälligkeitstag");

        // A booked shift is due until it begins. Paying it moves the cash, not the lower bound.
        Do(v.Engage("enno",Contract.Aushilfe));
        Do(v.BookShift("enno",v.F.Day,300,120));
        decimal wage=Valley.ShiftWage(v.Employee("enno")!.Rate,120);
        var booked=v.Forecast();
        Check(wage>0&&booked.Days[0].Wages==wage&&booked.Wages==wage&&booked.Days[0].Low==52-wage&&booked.Low==52-wage,"gebuchte Schicht");
        Until(v,()=>v.Employee("enno")!.OnDuty,"Schichtbeginn");
        var begun=v.Forecast();
        Check(begun.Cash==52-wage&&begun.Wages==0&&begun.Days[0].Low==booked.Days[0].Low&&begun.Low==booked.Low,"bezahlte Schicht verschiebt die Untergrenze nicht");
        Do(v.BookShift("enno",v.F.Day+1,480,180));
        decimal second=Valley.ShiftWage(v.Employee("enno")!.Rate,180);
        Check(v.Forecast().Days[1].Wages==second&&v.Forecast().Days[0].Wages==0,"Schicht für morgen");
        Audit(v);

        // Night: the note of the new day and of the new week.
        decimal cash=v.F.Money;
        v=Night(v);
        var note=v.ForecastHistory.Single();
        value=BedWorth(v,"radish");
        Check(note==new ForecastNote(2,cash-second,cash-second,second,cash-second-due.Total,cash-second-due.Total+value)&&
            v.ForecastChecks().Count==0,"erste Notiz in der Nacht");
        WaterBeds(v);
        Until(v,()=>v.Employee("enno")!.OnDuty,"zweite Schicht");
        v=Night(v);
        var quiet=v.ForecastChecks().Single();
        string calm=v.ExplainCheck(quiet);
        Check(quiet is {Day:2,Verdict:0,Income:0,Other:0,Borrowed:0}&&quiet.Planned==second&&quiet.Paid==second&&quiet.Actual==quiet.Low&&
            quiet.Actual==v.F.Money&&calm.Contains("in der erwarteten Spanne")&&calm.Contains("wie geplant"),"ruhiger Tag schließt mit der Untergrenze");

        // An unplanned purchase pushes the evening below the range and is named.
        decimal bought=v.Game.PurchasePrice("radish",5);
        Do(v.Buy("radish",5));
        v=Night(v);
        var spent=v.ForecastChecks()[^1];
        string why=v.ExplainCheck(spent);
        Check(spent is {Day:3,Verdict:-1,Income:0,Paid:0,Planned:0}&&spent.Other==bought&&spent.Actual==spent.Low-bought&&
            spent.Extras.Single()==new AmountLine("Saatgut",bought)&&why.Contains("unter der erwarteten Spanne")&&why.Contains("Saatgut "+Euro.Show(bought)),"ungeplanter Einkauf");

        // Harvest and sale: the note of the morning already holds the ripe beds at today's price.
        var morning=v.ForecastHistory[^1];
        value=BedWorth(v,"radish");
        Check(v.F.Tiles.Count(t=>t.Ready)==3&&morning.Day==v.F.Day&&morning.Fixed==0&&morning.Low==v.F.Money&&morning.High==v.F.Money+value,"reife Beete am Morgen");
        var lots=beds.Select(p=>Reap(v,p)).ToArray();
        var store=v.Forecast();
        Check(store.StockUnits==lots.Sum(l=>l.N)&&store.StockCost==lots.Sum(v.CostOf)&&store.Units==0&&store.Stock==value&&
            store.Days[0].High==morning.High&&store.High==morning.WeekHigh,"Ernte liegt als Ware im Lager");
        decimal price=0;
        foreach(var lot in lots)price+=Sell(v,lot);
        v=Night(v);
        var sold=v.ForecastChecks()[^1];
        string gain=v.ExplainCheck(sold);
        Check(sold is {Day:4,Verdict:0,Paid:0,Other:0}&&price==value&&sold.Income==price&&sold.Actual==sold.High&&sold.Actual==sold.Low+price&&
            gain.Contains("in der erwarteten Spanne")&&gain.Contains("Einnahmen "+Euro.Show(price)),"Verkauf zum Marktpreis trifft die Obergrenze");

        // The instalment is paid on its day as forecast. The first note also looked a week ahead.
        while(v.F.Day<8){
            v=Night(v);
            var idle=v.ForecastChecks()[^1];
            Check(idle is {Verdict:0,Planned:0,Paid:0,Income:0,Other:0}&&idle.Actual==idle.Low&&idle.Actual==idle.High,"Tag ohne Bewegung");
        }
        Check(v.ForecastHistory[^1] is {Day:8} eighth&&eighth.Fixed==due.Total&&eighth.Low==v.F.Money-due.Total,"Rate in der Notiz des Fälligkeitstags");
        v=Night(v);
        var paid=v.ForecastChecks()[^1];
        var ahead=v.WeekChecks().Single();
        Check(paid is {Day:8,Verdict:0,Income:0,Other:0}&&paid.Planned==due.Total&&paid.Paid==due.Total&&paid.Actual==paid.Low&&
            v.Bank.Loan is {Due:15,Weeks:1,Principal:10}&&v.ExplainCheck(paid).Contains("wie geplant "+Euro.Show(due.Total)),"Rate wie vorhergesagt bezahlt");
        Check(ahead is {From:2,Day:8,Verdict:0}&&ahead.Low==note.WeekLow&&ahead.High==note.WeekHigh&&ahead.Actual==v.F.Reports[^1].Money&&
            ahead.Actual==ahead.Low+price-bought,"Wochenprognose der ersten Nacht gegen den achten Abend");

        // Fourteen notes are kept. Damaged notes are refused.
        while(v.F.Day<20)v=Night(v);
        var kept=v.ForecastHistory;
        Check(kept.Count==Valley.ForecastNotes&&kept.Select(n=>n.Day).SequenceEqual(Enumerable.Range(7,14))&&v.ForecastChecks().Count==13&&
            v.WeekChecks().Count==7&&v.Bank.Loan==null,"vierzehn Notizen");
        Reject(v,w=>w.S.Books!.Outlooks!.Add(new(21,0,0,0,0,0)),"Notiz für einen künftigen Tag");
        Reject(v,w=>w.S.Books!.Outlooks!.Insert(0,new(6,0,0,0,0,0)),"fünfzehn Notizen");
        Reject(v,w=>w.S.Books!.Outlooks![3]=w.S.Books.Outlooks[2],"doppelter Tag");
        Reject(v,w=>w.S.Books!.Outlooks![5]=w.S.Books.Outlooks[5] with{Low=.001m},"Bruchteil eines Cents");
        Reject(v,w=>w.S.Books!.Outlooks![5]=w.S.Books.Outlooks[5] with{Fixed=-1},"negative feste Zahlung");
        Reject(v,w=>w.S.Books!.Outlooks!.Clear(),"leere Liste");
        Reject(v,w=>w.S.Books!.Outlooks![0]=null!,"fehlende Notiz");
        Audit(v);
        Console.WriteLine($"OK KOSTENRECHNUNG PROGNOSE · 3 Beete frühestens an Tag {ripe} mit {Euro.Show(price)} Marktwert, Verkauf trifft die Obergrenze auf den Cent · Schicht {Euro.Show(second)} und Rate {Euro.Show(due.Total)} wie vorhergesagt gebucht · ruhiger Tag schließt mit der Untergrenze · ungeplanter Einkauf {Euro.Show(bought)} benannt · Wochenprognose trifft · 14 Notizen, 7 beschädigte abgelehnt · Lesen ändert den Spielstand nicht");
    }
    // Where the forecast meets a limit: cooling and shelf life, a shift the till cannot pay, a recovery plan.
    static void ForecastLimits(){
        // Cooling: tonight's electricity is a fixed payment, the cooled fish outlives its label.
        var v=Valley.Create(263);
        v.F.Money=600;
        decimal paidIn=568;
        var lake=v.S.Sites.Single(b=>b.Kind=="lake");
        Do(v.Build("shed",new(4,3)));
        int room=v.At(new(4,3))!.Id;
        Do(v.Install(room));
        Do(v.ConfigureCold(room,2,200));
        Do(v.BuyRod());
        Work(v,v.Fish(v.PreviewFishing(lake.Id,"fish_catch","carp")));
        Work(v,v.Fish(v.PreviewFishing(lake.Id,"fish_catch","tench")));
        var move=v.PlanFreight(new(0,room,1,Lot:v.S.Lots.Single(l=>l.K=="carp").Id));
        Check(move.CanStart,move.Reason);
        Work(v,v.Send(move));
        var tench=v.S.Lots.Single(l=>l.K=="tench");
        var carp=v.S.Lots.Single(l=>l.K=="carp");
        var cold=v.Forecast(4);
        decimal power=v.CoolingPlan().Single().Cost;
        Check(power>0&&cold.Days.All(d=>d.Cooling==power)&&cold.Days[0].Low==v.F.Money-power&&cold.StockUnits==2&&
            cold.StockCost==v.CostOf(carp)+v.CostOf(tench)&&cold.Days.Select(d=>d.Expiring).SequenceEqual([0,1,0,1])&&
            string.Join(" ",v.ExplainForecast(cold)).Contains("läuft bei 2 Stück im Lager die Haltbarkeit ab"),"Kühlstrom und Haltbarkeit über vier Nächte");
        decimal chilled=0;
        for(int night=1;night<=4;night++){
            var today=v.Forecast(1).Days[0];
            int lost=v.S.Spoiled;
            v=Night(v,paidIn);
            var log=v.F.Reports[^1];
            chilled+=log.Log.Expense.GetValueOrDefault("Kühlstrom");
            Check(log.Money==today.Low&&log.Log.Expense.GetValueOrDefault("Kühlstrom")==today.Cooling&&v.S.Spoiled-lost==today.Expiring,$"Nacht {night} wie vorhergesagt");
        }
        Check(v.S.Lots.Count==0&&v.S.Spoiled==2&&chilled==3*power&&v.ForecastChecks().All(c=>c.Paid==c.Planned&&c.Actual==c.Low),"beide Fische verdorben wie vorhergesagt");

        // A shift the till cannot pay: the forecast names the evening, the roster then really skips the shift.
        var s=Valley.Create(263);
        Do(s.Engage("tomke",Contract.Teilzeit));
        decimal shift=Valley.ShiftWage(s.Employee("tomke")!.Rate,Valley.ShiftMinutes(Contract.Teilzeit));
        var plan=s.Forecast();
        // Day 1 is a Monday and the day of hiring. The roster names Wednesday and Friday within the week.
        Check(plan.Days.Where(d=>d.Wages>0).Select(d=>d.Day).SequenceEqual([3,5])&&plan.Wages==2*shift&&plan.Short==null&&plan.Low==32-2*shift,"Dienstplan der Woche");
        decimal seeds=s.Game.PurchasePrice("radish",5);
        Do(s.Buy("radish",5));
        var tight=s.Forecast();
        Check(tight.Short is {Day:3} gap&&gap.Low==32-seeds-shift&&gap.Low<0&&
            string.Join(" ",s.ExplainForecast(tight)).Contains($"Am Abend von Tag 3 fehlen {Euro.Show(-gap.Low)}"),"Engpass am Mittwoch");
        s=Night(s);s=Night(s);
        Check(s.ForecastHistory[^1] is {Day:3} wednesday&&wednesday.Fixed==shift&&wednesday.Low==32-seeds-shift,"Notiz mit Engpass");
        Until(s,()=>s.Employee("tomke")!.Seen==3,"Schichtbeginn ohne Deckung");
        s=Night(s);
        var missed=s.ForecastChecks()[^1];
        Check(missed is {Day:3,Paid:0,Verdict:1}&&missed.Planned==shift&&missed.Actual==32-seeds&&
            s.ExplainCheck(missed).Contains($"Feste Zahlungen {Euro.Show(0)} statt geplanter {Euro.Show(shift)}"),"ausgefallene Schicht im Vergleich");

        // Recovery: the bank takes half of the cash above the protected amount, interest first.
        var r=Valley.Create(263);
        Do(r.SetMoneyRules(new(CreditRisk.Normal,true,true)));
        Do(r.AcceptFinance(r.FinancePlan(CreditAction.Borrow,25,2)));
        r.F.Money=1;
        while(r.F.Day<16)r=Night(r,-56);
        Check(r.Bank.Loan is {Crisis:15,Carry:.25m,Principal:25}&&r.Forecast() is {Recovery:true,Fixed:0,Low:1},"Sanierung ohne Geld");
        r.F.Money=40;
        var rescue=r.Forecast(3);
        Check(rescue.Recovery&&rescue.Days[0] is {Instalment:15.75m,Interest:.25m,Low:24}&&rescue.Days[1] is {Instalment:8,Interest:0,Low:16}&&
            rescue.Days[2] is {Instalment:1.25m,Interest:0,Low:14.75m}&&rescue.Instalments==25&&
            string.Join(" ",r.ExplainForecast(rescue)).Contains("Sanierung"),"Sanierungsraten aus der halben Kasse");
        foreach(var day in rescue.Days){
            r=Night(r,-17);
            Check(r.F.Reports[^1].Money==day.Low&&r.F.Reports[^1].Log.Repaid==day.Instalment,$"Sanierungsrate an Tag {day.Day}");
        }
        Check(r.Bank.Loan==null&&r.F.Money==14.75m,"Sanierung abgeschlossen wie vorhergesagt");
        Console.WriteLine($"OK KOSTENRECHNUNG ENGPASS · Kühlstrom {Euro.Show(power)} je Nacht und Verderb an Tag 2 und Tag 4 wie vorhergesagt · Schicht {Euro.Show(shift)} bei {Euro.Show(32-seeds)} Kasse: Engpass an Tag 3 angekündigt, Schicht fällt aus · Sanierung tilgt 25,25 € in drei Abenden auf den Cent");
    }
    // Ernteversicherung. A night's premium is exactly what the forecast announced. The harvest of an insured
    // bed shows its drought damage, valued at the base price against the same bed without its dry nights.
    static void Cover(){
        var v=Valley.Create(263);
        var goods=Valley.Content.Goods;
        Check(v.Cover==null&&v.CoverTonight==0&&v.CoveredBeds==0&&v.Forecast().Fixed==0,"ohne Police");
        Do(v.SetDryRule(0));Do(v.SetWetRule(0));
        Check(!v.TakeCover().Ok&&v.CoverBlock()!.Contains("Aus")&&v.Cover==null,"ohne Wetterregeln keine Police");
        // Rain until wet days begin. Then no new contract is taken either.
        var rainy=ValleyStore.Decode(ValleyStore.Encode(v));
        Do(rainy.SetWetRule(2));
        Check(rainy.CoverBlock()==null,"Police allein gegen Staunässe möglich");
        for(int n=0;n<8&&rainy.WetStage==0;n++){rainy.F.Forecast="rain";rainy=Night(rainy);}
        Check(rainy.WetStage>0&&!rainy.TakeCover().Ok&&rainy.CoverBlock()!.Contains("nasser Tage")&&rainy.Cover==null,"Annahmestopp an nassen Tagen");
        Do(v.SetDryRule(2));
        static decimal Price(string k,int q)=>Euro.Round(Valley.Content.Goods[k].Base*(q==0?.8m:q==1?1:1.35m));
        static decimal Premium(string k,int density)=>
            Math.Max(.01m,Euro.Round(Planting.For(Valley.Content.Goods[k],density).Yield*Price(k,1)*.01m));
        Tile Bed(Valley w,Cell p)=>w.F.Find(w.At(p)!.Id)!;
        void Plant(Cell p,string crop,int density=0){
            if(v.At(p)==null)Work(v,v.Order("hoe",p));
            Work(v,v.Order("sow",p,crop,density));
        }
        // A bed sown the day before the policy stays uninsured for its whole round.
        Cell early=new(0,0),fine=new(2,0),dense=new(4,0);
        Sow(v,early);
        v.F.Forecast="sun";v=Night(v);
        Do(v.TakeCover());
        Check(v.Cover is {Since:2,Ended:0,Running:true}&&!v.TakeCover().Ok&&!v.Covered(Bed(v,early))&&v.CoverTonight==0,"früheres Beet bleibt unversichert");
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));
        copy.History(Bed(copy,early))!.Thirst=3;
        Check(copy.DryToll(Bed(copy,early)).Grade<0&&copy.ClaimFor(Bed(copy,early))==null,"Trockenschaden vor Vertragsbeginn ohne Erstattung");
        // Dry weather until the dry days begin. Then no new contract is taken.
        for(int n=0;n<12&&v.DryStage==0;n++){
            if(Bed(v,early).Ready)Reap(v,early);
            v.F.Forecast="sun";v=Night(v);
        }
        Check(v.DryStage>0,"keine trockenen Tage");
        var late=ValleyStore.Decode(ValleyStore.Encode(v));
        Do(late.EndCover());
        Check(late.Cover is {Running:false} ended&&ended.Ended==late.F.Day&&!late.TakeCover().Ok&&late.CoverBlock()!.Contains("trockener Tage"),"Annahmestopp in trockenen Tagen");
        // Two insured beds without water: a radish loses its grade, a dense carrot a piece.
        Plant(fine,"radish");
        int held=v.F.Seeds.GetValueOrDefault("carrot");
        if(held<2)Do(v.Buy("carrot",2-held));
        Plant(dense,"carrot",1);
        decimal tonight=Premium("radish",0)+Premium("carrot",1);
        var plan=v.Forecast();
        Check(v.CoveredBeds==2&&v.CoverTonight==tonight&&plan.Days[0].Cover==tonight&&plan.Days[0].Fixed==tonight&&
            plan.Days[0].Low==v.F.Money-tonight&&string.Join(" ",v.ExplainForecast(plan)).Contains("Ernteversicherung"),"Beitrag in der Prognose");
        // With the rule Dauerregen the premium adds the risk of waterlogging, weighted by soil and drainage.
        var soaked=ValleyStore.Decode(ValleyStore.Encode(v));
        Do(soaked.SetWetRule(2));
        decimal wetPremium=0,drainedPremium=0;
        foreach(var p in new[]{fine,dense}){
            var bed=Bed(soaked,p);
            int tolerance=soaked.DrainageOf(bed);
            decimal value=Planting.For(Valley.Content.Goods[bed.Crop],bed.Crop=="carrot"?1:0).Yield*Price(bed.Crop,1);
            decimal expected=Math.Max(.01m,Euro.Round(value*(.01m+.01m*(tolerance<=0?1.5m:tolerance==1?1:tolerance==2?.5m:0))));
            Check(soaked.CoverPremium(bed)==expected&&expected>=Premium(bed.Crop,bed.Crop=="carrot"?1:0),$"Beitrag mit Staunässe am Beet {bed.Id}: {soaked.CoverPremium(bed)} statt {expected}");
            wetPremium+=expected;
            int at=soaked.S.Wet!.Drained.BinarySearch(bed.Id);
            if(at<0)soaked.S.Wet.Drained.Insert(~at,bed.Id);
            Check(soaked.DrainageOf(bed)==Math.Min(3,tolerance+2)&&soaked.CoverPremium(bed)<expected||tolerance>=3,$"Drainage senkt den Beitrag am Beet {bed.Id}");
            drainedPremium+=soaked.CoverPremium(bed);
        }
        Check(soaked.CoverTonight==drainedPremium&&wetPremium>tonight&&drainedPremium<wetPremium,"Beitrag gegen Staunässe nach Boden und Drainage");
        decimal premiums=v.Cover!.Premiums;
        bool lapsed=false;
        for(int n=0;n<10&&(v.History(Bed(v,fine))!.Thirst<2||v.History(Bed(v,dense))!.Thirst<3);n++){
            decimal planned=v.Forecast(1).Days[0].Cover;
            if(!lapsed){
                // Without the money for the premium the policy ends that night, without debt.
                var poor=ValleyStore.Decode(ValleyStore.Encode(v));
                decimal cash=poor.F.Money;
                poor.F.Money=0;
                Do(poor.Finish());
                Check(poor.Cover is {Running:false} gone&&gone.Ended==poor.F.Day-1&&poor.F.Reports[^1].Log.Expense.GetValueOrDefault(CropCover.Premium)==0&&
                    poor.F.Reports[^1].Money==0&&!poor.Covered(Bed(poor,fine))&&poor.CoverTonight==0,"Police endet ohne Beitrag");
                Audit(Reload(poor),-cash);
                lapsed=true;
            }
            v.F.Forecast="sun";v=Night(v);
            Check(planned>0&&v.F.Reports[^1].Log.Expense.GetValueOrDefault(CropCover.Premium)==planned,$"Beitrag der Nacht {v.F.Day-1} wie vorhergesagt");
        }
        Check(v.History(Bed(v,fine))!.Thirst>=2&&v.History(Bed(v,dense))!.Thirst>=3&&v.Cover!.Premiums>premiums,"Trockennächte ohne Wasser");
        // Watered again until both beds are ripe.
        for(int n=0;n<12&&!(Bed(v,fine).Ready&&Bed(v,dense).Ready);n++){
            foreach(var p in new[]{fine,dense})if(!Bed(v,p).Ready&&!v.Game.Wet(Bed(v,p)))Work(v,v.Order("water",p));
            v=Night(v);
        }
        Check(Bed(v,fine).Ready&&Bed(v,dense).Ready,"Beete werden nicht reif");
        // The damage against the same bed without dry nights, as the game itself grows it.
        decimal paidOut=0;int pieces=0,rotCases=0;
        foreach(var p in new[]{fine,dense}){
            var bed=Bed(v,p);
            var sound=ValleyStore.Decode(ValleyStore.Encode(v));
            sound.History(Bed(sound,p))!.Thirst=0;
            int n=v.Game.HarvestUnits(bed),q=v.Game.Grade(bed),n0=sound.Game.HarvestUnits(Bed(sound,p)),q0=sound.Game.Grade(Bed(sound,p));
            decimal damage=n0*Price(bed.Crop,q0)-n*Price(bed.Crop,q),paid=Euro.Round(damage*CropCover.Share);
            var expected=new CoverClaim(v.F.Day,bed.Id,bed.Crop,n,n0-n,q0,q,damage,paid);
            Check(damage>0&&v.ClaimFor(bed)==expected,$"Schaden am Beet {bed.Id}: {v.ClaimFor(bed)} statt {expected}");
            // Fäulnis aus Staunässe ist mitversichert. Trockenstress und Fäulnis treffen eine Ernte nur
            // einmal mit dem stärkeren Verlust: Nachgerechnet wird gegen dieselbe Ernte ohne beide.
            foreach(int rot in new[]{1,6}){
                var wet=ValleyStore.Decode(ValleyStore.Encode(v));
                Do(wet.SetWetRule(3));
                wet.History(Bed(wet,p))!.Rot=rot;
                var clean=ValleyStore.Decode(ValleyStore.Encode(wet));
                clean.History(Bed(clean,p))!.Thirst=0;clean.History(Bed(clean,p))!.Rot=0;
                var rotten=ValleyStore.Decode(ValleyStore.Encode(wet));
                rotten.History(Bed(rotten,p))!.Thirst=0;
                var b=Bed(wet,p);var rb=Bed(rotten,p);
                int wn=wet.Game.HarvestUnits(b),wq=wet.Game.Grade(b),cn=clean.Game.HarvestUnits(Bed(clean,p)),cq=clean.Game.Grade(Bed(clean,p));
                int rn=rotten.Game.HarvestUnits(rb),rq=rotten.Game.Grade(rb);
                decimal both=cn*Price(b.Crop,cq)-wn*Price(b.Crop,wq),wetOnly=cn*Price(b.Crop,cq)-rn*Price(b.Crop,rq);
                var due=both>0?new CoverClaim(wet.F.Day,b.Id,b.Crop,wn,cn-wn,cq,wq,both,Euro.Round(both*CropCover.Share)){Cause=CoverCause.Both}:null;
                Check(wet.WetToll(b).Grade<0&&wet.ClaimFor(b)==due&&due!=null&&both>=damage,$"Trockenheit und Fäulnis am Beet {b.Id} nach {rot} Nächten: {wet.ClaimFor(b)} statt {due}");
                var only=wetOnly>0?new CoverClaim(rotten.F.Day,rb.Id,rb.Crop,rn,cn-rn,cq,rq,wetOnly,Euro.Round(wetOnly*CropCover.Share)){Cause=CoverCause.Wet}:null;
                Check(rotten.ClaimFor(rb)==only&&(rot==1||only!=null),$"Fäulnis allein am Beet {rb.Id} nach {rot} Nächten: {rotten.ClaimFor(rb)} statt {only}");
                if(only!=null)rotCases++;
            }
            decimal before=v.F.Money,booked=v.F.Log.Income.GetValueOrDefault(CropCover.Payout);
            var lot=Reap(v,p);
            Check(lot.N==n&&lot.Q==q&&v.F.Money==before+paid&&v.F.Log.Income[CropCover.Payout]==booked+paid&&v.Cover!.Recent[^1]==expected&&
                v.F.Log.Events.Any(e=>e.Contains("Ernteversicherung")&&e.Contains(Euro.Show(paid))),$"Erstattung am Beet {bed.Id}");
            paidOut+=paid;pieces+=n0-n;
        }
        var c=v.Cover!;
        Check(c.Cases==2&&c.Claims==paidOut&&pieces>0&&v.Cover.Recent.Any(x=>x.To<x.From)&&v.CoverTonight==0,"zwei Schadensfälle, Stück und Güte");
        var e=v.Earnings(Valley.BookWindow+1);
        Check(e.Running.Single(x=>x.Name==CropCover.Premium).Amount==c.Premiums&&e.Other==paidOut,"Beitrag als laufende Kosten, Erstattung als sonstiger Ertrag");
        v=Reload(v);
        Audit(v);
        Reject(v,w=>w.S.Cover!.Premiums+=.01m,"Beitragssumme ohne Buchung");
        Reject(v,w=>w.S.Cover!.Recent[0]=w.S.Cover.Recent[0] with{Paid=w.S.Cover.Recent[0].Paid+.01m},"Erstattung über 70 Prozent");
        Reject(v,w=>w.S.Cover!.Recent[^1]=w.S.Cover.Recent[^1] with{Day=w.F.Day+1},"Schadensbeleg aus der Zukunft");
        Reject(v,w=>w.S.Cover!.Recent[0]=w.S.Cover.Recent[0] with{Lost=0,To=w.S.Cover.Recent[0].From},"Schadensbeleg ohne Schaden");
        Reject(v,w=>w.S.Cover!.Recent[0]=w.S.Cover.Recent[0] with{Cause=(CoverCause)7},"Schadensbeleg ohne bekannte Ursache");
        Reject(v,w=>w.S.Cover!.Since=w.F.Day+1,"Police aus der Zukunft");
        Reject(v,w=>w.S.Cover!.Ended=1,"Ende vor dem Beginn");
        Reject(v,w=>w.S.Cover=null,"Buchungen ohne Police");
        Do(v.EndCover());
        Check(!v.Insured&&!v.EndCover().Ok&&Reload(v).Cover is {Running:false},"Police beendet");
        Console.WriteLine($"OK ERNTEVERSICHERUNG · Beitrag {Euro.Show(tonight)} je Nacht für 2 Beete wie vorhergesagt gebucht · {Euro.Show(c.Premiums)} Beiträge, {Euro.Show(paidOut)} erstattet für {(pieces==1?"ein fehlendes Stück":$"{pieces} fehlende Stück")} und verlorene Güte, gegen dasselbe Beet ohne Trockennächte nachgerechnet · Fäulnis aus Staunässe allein und mit Trockenheit gegen dieselbe Ernte ohne beide nachgerechnet, {rotCases} Fälle · mit Dauerregen {Euro.Show(wetPremium)} je Nacht nach Boden, mit Drainage {Euro.Show(drainedPremium)} · früheres Beet unversichert · Annahmestopp an trockenen und an nassen Tagen · Police endet ohne Beitrag statt Schulden · 8 beschädigte Stände abgelehnt");
    }

    // Haushaltsbuch. Jede Bewegung einer Geldbörse steht im Buch ihres Haushalts, an jedem Morgen
    // und nach jeder Lieferung geht das Buch mit der Geldbörse auf den Cent auf. Die Nachfrage im
    // Dorf rechnet wie die Dorfrunde selbst und sagt deren Mengen und Preise voraus.
    // Ware für die Probe in Chargen, wie sie eine Ernte liefert.
    static void Stock(Valley v,string k,int n,int q=1){
        int most=Planting.For(Valley.Content.Goods[k],1).Yield+Valley.YieldRoom(k);
        for(;n>0;n-=most){
            v.F.Bag[k][q]+=Math.Min(most,n);
            v.S.Lots.Add(new(v.F.Next++,k,q,Math.Min(most,n),v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));
        }
    }
    // Die Zeilen beginnen mit dem Grundpreis, jeder Einfluss steht einmal, und die Summe ist der Preis des ersten Stücks.
    static bool PriceParts(Valley v,int id,string k,decimal top){
        var parts=v.DoorPriceParts(id,k);
        bool ok=parts.Count>=2&&parts[0].Label=="Grundpreis"&&parts.Sum(x=>x.Amount)==top&&
            parts.Select(x=>x.Label.Split(' ')[0]).Distinct().Count()==parts.Count&&parts.Skip(1).All(x=>x.Amount!=0);
        if(!ok)Console.WriteLine($"  {k} bei {id}: {string.Join(" · ",parts.Select(x=>$"{x.Label} {x.Amount}"))} statt {top}");
        return ok;
    }
    static void Purses(Valley v,string where){
        foreach(var a in v.Buyers){
            var days=v.BudgetOf(a.Id);
            Check(days.Count is >0 and <=HouseholdBook.Days&&days[^1].Closing==a.Wallet&&days[0].Day>v.F.Day-HouseholdBook.Days,$"{where} · Buch von {a.Name} geht nicht auf");
            for(int i=1;i<days.Count;i++)Check(days[i].Opening==days[i-1].Closing&&days[i].Day>days[i-1].Day,$"{where} · Lücke im Buch von {a.Name}");
        }
    }
    static void Households(){
        var v=Valley.Create(263);
        Check(v.S.Budgets==null&&v.BudgetOf(2).Count==0&&v.ExplainBudget(2).StartsWith("Noch keine"),"neuer Hof ohne Haushaltsbuch");
        var start=v.Buyers.ToDictionary(a=>a.Id,a=>a.Wallet);
        Do(v.Finish());v=Reload(v);
        foreach(var a in v.Buyers){
            var e=v.BudgetOf(a.Id).Single();
            Check(e.Day==v.F.Day&&e.Opening==start[a.Id]&&a.LastPay is {} pay&&e.Local==pay.Local&&e.External==pay.External&&
                e.Closing==a.Wallet&&e.Spent==0,$"Lohn des Vorabends bei {a.Name}");
        }
        // Die Dorfrunde nimmt genau, was die Nachfrage im Dorf vorhersagt, bis die Ladung voll ist.
        const string k="radish";
        Stock(v,k,30);
        var board=v.DoorShares(k);
        var demand=v.VillageDemand().Single(d=>d.K==k);
        Check(demand.Units==board.Sum(x=>x.Units)&&demand.Value==board.Sum(x=>x.Value)&&demand.Fans==v.Buyers.Count(a=>v.Favorite(a.Id,k))&&
            board.All(x=>x.Units<=v.Demand(x.Household)&&x.Value<=v.S.People[x.Household].Wallet&&(x.Units>0||x.Reason!="")),"Nachfrage im Dorf");
        // Preisaufschlüsselung (BP-066.05): Für jeden Haushalt und jede Ware ergeben die Zeilen den Preis des ersten Stücks.
        int priced=0;
        foreach(var d in v.VillageDemand())foreach(var s in d.Shares){
            Check(PriceParts(v,s.Household,d.K,s.Top),$"Preisaufschlüsselung {d.K} bei Haushalt {s.Household}");
            priced++;
        }
        // Der erste Haushalt der Vorhersage bekommt allein genau seine Menge zu seinem Preis.
        var first=board.First(x=>x.Units>0);
        var single=v.PlanFreight(new(0,Valley.Village,v.LoadLimit,Mask:1<<(first.Household-2)));
        Check(single.CanStart&&single.Count==first.Units&&single.Value==first.Value,$"erster Haushalt wie vorhergesagt: {single.Count} Stück für {single.Value} statt {first.Units} für {first.Value}");
        // Die ganze Runde füllt die Ladung, je Haushalt höchstens die vorhergesagte Menge und
        // jedes Stück zwischen dem Preis des ersten und des letzten Stücks der Runde.
        var plan=v.PlanFreight(new(0,Valley.Village,v.LoadLimit));
        Check(plan.CanStart&&plan.Count==Math.Min(v.LoadLimit,board.Sum(x=>x.Units)),"Dorfrunde · "+plan.Reason);
        foreach(var g in plan.Lines.GroupBy(l=>l.Person)){
            var share=board.Single(x=>x.Household==g.Key);
            int n=g.Sum(l=>l.N);
            decimal paidHere=g.Sum(l=>l.Value),last=Euro.Round(v.Game.Price(k,1,plan.Count-1)*(100+share.Premium)/100m);
            Check(n<=share.Units&&paidHere<=n*share.Top&&paidHere>=n*last&&share.Top==Euro.Round(v.Game.Price(k,1,0)*(100+share.Premium)/100m),
                $"Dorfrunde bei Haushalt {g.Key}: {n} Stück für {paidHere}, vorhergesagt {share.Units} Stück zwischen {last} und {share.Top}");
        }
        var before=v.Buyers.ToDictionary(a=>a.Id,a=>a.Wallet);
        decimal income=v.F.Log.Income.Values.Sum();
        Work(v,v.Send(plan));
        var paid=plan.Lines.GroupBy(l=>l.Person).ToDictionary(g=>g.Key,g=>g.Sum(l=>l.Value));
        foreach(var a in v.Buyers){
            var today=v.BudgetOf(a.Id)[^1];
            Check(today.Farm==paid.GetValueOrDefault(a.Id)&&a.Wallet==before[a.Id]-today.Farm,$"Ausgabe bei dir im Buch von {a.Name}");
        }
        Check(v.F.Log.Income.Values.Sum()-income==plan.Value,"Dorfrunde als Einnahme des Hofes");
        Purses(v,"nach der Dorfrunde");
        // Zwei Wochen weiter mit zwei weiteren Dorfrunden: Lohn bis zur Etatgrenze und das rollende Buch über 14 Tage.
        int rounds=1;
        for(int night=0;night<15;night++){
            Do(v.Finish());v=Reload(v);
            Purses(v,$"Tag {v.F.Day}");
            if(night is 4 or 9){
                Stock(v,k,12);
                var more=v.PlanFreight(new(0,Valley.Village,v.LoadLimit));
                if(more.CanStart){Work(v,v.Send(more));rounds++;Purses(v,$"Dorfrunde an Tag {v.F.Day}");}
            }
        }
        var all=v.Buyers.SelectMany(a=>v.BudgetOf(a.Id)).ToArray();
        int loyalDoors=0,focusDoors=0;
        Check(v.Buyers.All(a=>v.BudgetOf(a.Id).Count==HouseholdBook.Days&&v.BudgetWeek(a.Id).Day==HouseholdBook.Week)&&
            all.Where(e=>e.Opening==HouseholdBook.Purse).All(e=>e.Income==0)&&all.Any(e=>e.Income>0)&&all.Any(e=>e.Farm>0),"rollendes Buch, Lohn bis zur Etatgrenze");
        foreach(var a in v.Buyers){
            var week=v.BudgetWeek(a.Id);
            string text=v.ExplainBudget(a.Id);
            Check(text.Contains(week.Income>0?Euro.Show(week.Income)+" Lohn":"kein Lohn")&&text.Contains(Euro.Show(week.Farm)+" bei dir"),"Erklärung des Haushaltsbuchs · "+text);
            // Der Aufschlag an der Haustür in Worten: Lieblingsware, Vertrauen und Stufe im Kundenbuch.
            string door=v.ExplainDoor(a.Id);
            bool liked=v.VillageDemand().Any(g=>v.Favorite(a.Id,g.K));
            Check(door.Contains(a.Name)&&door.Contains(liked?"18 % mehr":"keine Lieblingsware")&&
                (v.TrustBonus(a.Id)==0)!=door.Contains("Vertrauen")&&(v.Loyalty(a.Id)==0||door.Contains($"+{v.Loyalty(a.Id)} %"))&&
                v.VillageDemand().All(g=>g.Shares.Single(x=>x.Household==a.Id).Premium==v.DoorPremium(a.Id,g.K))&&
                door.Contains("Schausiegel")==v.VillageDemand().Any(g=>v.Seal(g.K)>0)&&door.Contains("Schwerpunkt")==v.VillageDemand().Any(g=>v.Focus(g.K)>0),"Aufschlag an der Haustür · "+door);
            if(v.Loyalty(a.Id)>0)loyalDoors++;
        }
        // Ein Stammkunde mit vielen Kauftagen nennt seine Stufe und ihren Aufschlag.
        var regular=ValleyStore.Decode(ValleyStore.Encode(v));
        if(regular.S.Chronicle is {} book){
            int id=regular.Buyers.First().Id;
            book.Patrons[id]=new Patron(1,regular.F.Day,20,40,0,0,0,100m,0);
            int loyal=regular.Loyalty(id);
            Check(loyal>0&&regular.ExplainDoor(id).Contains($"{Patron.Names[loyal/Patron.Step]} +{loyal} %")&&
                regular.DoorShares(regular.VillageDemand()[0].K).Single(x=>x.Household==id).Premium==regular.DoorPremium(id,regular.VillageDemand()[0].K),"Stufe im Kundenbuch an der Haustür");
            loyalDoors++;
            // Ein Schwerpunkt gilt je Ware für alle Haushalte: Der Text nennt ihn, und die Nachfrage rechnet ihn ein.
            if(regular.VillageDemand().Select(g=>g.K).FirstOrDefault(x=>ShowBook.ClassOf(x)!=null) is {} focusGood){
                book.Focus=[new FocusEntry(ShowBook.ClassOf(focusGood)!.Key,regular.F.Day)];
                string marked=regular.ExplainDoor(id);
                Check(regular.Focus(focusGood)==FocusBook.Bonus&&marked.Contains($"Schwerpunkt gibt auf seine Waren {FocusBook.Bonus} % dazu")&&
                    regular.DoorShares(focusGood).Single(x=>x.Household==id).Premium==regular.DoorPremium(id,focusGood),"Schwerpunkt an der Haustür · "+marked);
                var parts=regular.DoorPriceParts(id,focusGood);
                Check(PriceParts(regular,id,focusGood,regular.DoorShares(focusGood).Single(x=>x.Household==id).Top)&&
                    parts.Any(x=>x.Label==$"Schwerpunkt +{FocusBook.Bonus} %")&&parts.Any(x=>x.Label.StartsWith("Kundenbuch +")),
                    "Schwerpunkt und Kundenbuch in der Preisaufschlüsselung · "+string.Join(" · ",parts.Select(x=>x.Label)));
                focusDoors++;
            }
        }
        Purses(v,"nach zwei Wochen");
        // Wer kein Geld mehr hat, nimmt nichts ab, und das Dorf nennt den Grund.
        var broke=ValleyStore.Decode(ValleyStore.Encode(v));
        int poorest=broke.DoorShares(k).First(x=>broke.Demand(x.Household)>0).Household;
        broke.S.People[poorest].Wallet=.01m;
        Check(broke.DoorShares(k).Single(x=>x.Household==poorest) is {Units:0,Reason:"Etat zu klein"},"Etat zu klein");
        // Ein älterer Spielstand ohne Buch beginnt es am nächsten Morgen.
        var old=ValleyStore.Decode(ValleyStore.Encode(v));
        old.S.Budgets=null;
        old=Reload(old);
        Do(old.Finish());old=Reload(old);
        Check(old.Buyers.All(a=>old.BudgetOf(a.Id).Count==1),"älterer Spielstand");
        Reject(v,w=>w.S.People[3].Wallet+=1,"Geld ohne Eintrag");
        Reject(v,w=>w.S.Budgets!.Entries[^1]=w.S.Budgets.Entries[^1] with{External=w.S.Budgets.Entries[^1].External+1},"Lohn ohne Lohnzettel");
        Reject(v,w=>w.S.Budgets!.Entries[^5]=w.S.Budgets.Entries[^5] with{Farm=w.S.Budgets.Entries[^5].Farm+1},"Ausgabe ohne Geld");
        Reject(v,w=>{var days=w.BudgetOf(2);w.S.Budgets!.Entries.Remove(days.Take(days.Count-1).First(e=>e.Income>0));},"Lücke im Buch");
        Reject(v,w=>w.S.Budgets!.Entries[^1]=w.S.Budgets.Entries[^1] with{Day=w.F.Day+1},"Eintrag aus der Zukunft");
        Reject(v,w=>w.S.Budgets!.Entries.Insert(0,new(w.F.Day-HouseholdBook.Days,2,0)),"Eintrag vor dem Buchfenster");
        Reject(v,w=>w.S.Budgets!.Entries.Add(new(w.F.Day,6,0)),"unbekannter Haushalt");
        {
            var e=v.BudgetOf(4)[0];
            decimal extra=HouseholdBook.Purse-e.Opening;
            Check(extra>v.F.Reports.Single(r=>r.Day==e.Day).Log.Income.Values.Sum(),"Probe der Tageseinnahme");
            Reject(v,w=>{int i=w.S.Budgets!.Entries.IndexOf(e);w.S.Budgets.Entries[i]=e with{Opening=HouseholdBook.Purse,Farm=e.Farm+extra};},"mehr bei dir ausgegeben als der Hof einnahm");
        }
        Console.WriteLine($"OK HAUSHALTSBUCH · Lohn am Morgen wie der Lohnzettel · erster Haushalt {first.Units} Stück für {Euro.Show(first.Value)} wie vorhergesagt · Dorfrunde {plan.Count} Stück für {Euro.Show(plan.Value)} in Menge und Preisspanne der Nachfrage im Dorf · Ausgaben bei dir im Buch der Haushalte und als Einnahme des Hofes · {rounds} Dorfrunden in 16 Tagen · 14 Tage je Haushalt, Buch und Geldbörse nach jedem Morgen gleich · Aufschlag an der Haustür je Haushalt in Worten, {loyalDoors} mit Stufe im Kundenbuch und {focusDoors} mit Schwerpunkt nachgeprüft · {priced} Preisaufschlüsselungen auf den Cent · volle Geldbörse ohne Lohn · Etat zu klein benannt · älterer Spielstand beginnt sein Buch · 8 beschädigte Bücher abgelehnt");
    }
    public static void Run(){
        FirstRadish();
        Twin();
        Supplies();
        Adoption(Assets());
        Labour();
        Staff();
        StaffDays();
        Storage();
        Kitchen();
        Eggs();
        Cycle();
        Forecasts();
        ForecastLimits();
        Cover();
        Households();
    }
}
