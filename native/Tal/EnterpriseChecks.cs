using Godot;
using Bloom;
namespace Tal;

// Client probe for the Betriebsrechnung (BP-069, BP-071, BP-122). An honest new farm goes from
// the purchase through growing, storage and wage to the sale. After every stage the Betrieb pages
// of the ledger must show what the statements of the core say. Looking never changes the farm.
public partial class Main
{
    IEnumerable<int> EnterpriseChecks(){
        phase="Betrieb";
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"betrieb"));
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        byte[] untouched=ValleyStore.Encode(V);
        string[] spans=["Heute","7 Tage","28 Tage",Valley.BookWindow+" Tage"];
        void Page(string name,int tab){
            Hit(name);Must(Panel=="ledger"&&Ui.EnterpriseView.Tab==tab,"Seite "+name);
        }
        void Balanced(string when){
            var b=V.Balance();
            Must(b.Unexplained==0&&b.Equity==b.Opening+b.Earned&&b.Total==b.Cash+b.Supplies+b.Growing+b.Goods+b.Assets,"Bilanz "+when);
            foreach(int days in new[]{1,7,Valley.BookWindow}){
                var e=V.Earnings(days);
                Must(e.CashChange==e.Result+e.Depreciation+e.Disposal-e.Invested-e.StockChange+e.Funding,$"Kassenbrücke {days} Tage "+when);
            }
        }
        string Statements()=>System.Text.Json.JsonSerializer.Serialize(new object[]{
            V.ProductResults(),V.ProductResults(7),V.Earnings(1),V.Earnings(7),V.Balance(),V.AssetRegister(),V.SaleNotes(),V.SupplyCosts(),V.GrowingCosts(),
            V.Forecast(),V.ForecastHistory,V.ForecastChecks(),V.WeekChecks()},Data.Json);
        // The forecast page lists the week of the core, every sentence and every compared evening.
        void Outlook(string when){
            var f=V.Forecast();
            Must(Ui.EnterpriseView.Tab==4&&Ui.ForecastView.Days==f.Days.Count&&Ui.ForecastView.Sentences==V.ExplainForecast(f).Count&&
                Ui.ForecastView.Checks==V.ForecastChecks().Count,"Prognoseseite "+when);
        }

        // The ledger leads to the Betrieb pages and back. A new farm shows its opening balance.
        Open("ledger");yield return 0;
        Must(Ui.HasAction("Zeitvergleich")&&Ui.HasAction("Heute Nacht")&&Ui.HasAction("Hofkasse")&&Ui.HasAction("Hofchronik"),"Hofbuch behält seine Ansichten");
        int controls=Ui.AuditPremium();Shot("betrieb-hofbuch");
        Hit("Betrieb");yield return 0;
        Must(Panel=="ledger"&&Frozen&&Ui.EnterpriseView is {Tab:0,Span:7,Rows:0,Product:""}&&spans.All(s=>Ui.HasAction("Betrieb "+s)),"Leere Produktseite mit vier Zeiträumen");
        controls+=Ui.AuditPremium();Shot("betrieb-leer");
        Page("Ergebnis",1);yield return 0;controls+=Ui.AuditPremium();
        Page("Bilanz",2);yield return 0;controls+=Ui.AuditPremium();Shot("betrieb-eroeffnung");
        var open=V.Balance();
        decimal seeds=V.SupplyCosts().Sum(x=>x.Amount);
        Must(open is {Cash:32,Growing:0,Goods:0,Debt:0,Earned:0,Unexplained:0,Since:1}&&seeds==30&&open.Supplies==seeds&&open.Equity==62,"Eröffnungsbilanz");
        Page("Anlagen",3);yield return 0;controls+=Ui.AuditPremium();
        Must(Ui.EnterpriseView.Rows==0,"Noch keine Anlagen");
        Page("Prognose",4);yield return 0;controls+=Ui.AuditPremium();Shot("betrieb-prognose-leer");
        Outlook("des leeren Hofs");
        Must(V.Forecast() is {Cash:32,Fixed:0,Units:0,Low:32,High:32,Short:null}&&Ui.ForecastView.Checks==0,"Leerer Hof ohne Zahlungen und Ernte");
        KeyPress(Key.F1);yield return 0;
        Must(Ui.Explaining&&Ui.GuideTopic=="enterprise","Kontexthilfe des Betriebs");Ui.AuditSheet();Shot("betrieb-hilfe");
        KeyPress(Key.Escape);yield return 0;
        Hit("Hofkasse");yield return 0;
        Must(Panel=="ledger"&&Ui.HasAction("Kühlkosten")&&!Ui.HasAction("Anlagen"),"Weg zur Hofkasse");
        Hit("Zum Hofbuch");yield return 0;Hit("Betrieb");yield return 0;
        Hit("Zeitvergleich");yield return 0;
        Must(Panel=="ledger"&&Ui.HasAction("Tagesbuch")&&!Ui.HasAction("Anlagen"),"Weg zum Zeitvergleich");
        Hit("Tagesbuch");yield return 0;Hit("Betrieb");yield return 0;
        Hit("Zum Hofbuch");yield return 0;
        Must(Panel=="ledger"&&Ui.HasAction("Betrieb")&&!Ui.HasAction("Betrieb Heute"),"Zurück im Tagesbuch");
        Open("");yield return 0;
        Ui.Explain("enterprise");yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Entscheidung öffnen");yield return 0;
        Must(Panel=="ledger"&&Ui.EnterpriseView.Tab==0&&Ui.HasAction("Betrieb Heute"),"Hofrat führt zum Betrieb");
        (string Hit,int Tab)[] finds=[("Deckungsbeitrag",0),("Ergebnisrechnung",1),("Bilanz",2),("Anlagen und Abschreibung",3),("Kassenprognose",4)];
        foreach(var (word,tab) in finds){
            Open("find");yield return 0;
            var global=Ui.Widget<LineEdit>("global");
            global.GrabFocus();global.Text=word;global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;
            Hit("Treffer "+word);yield return 0;
            Must(Panel=="ledger"&&Ui.EnterpriseView.Tab==tab,"Hofsuche führt zu "+word);
        }
        Open("");yield return 0;
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Lesen ändert den Hof nicht");
        GD.Print("OK KOSTENRECHNUNG FENSTER · Hofbuch, Hofrat, Hofsuche und Kontexthilfe führen hinein · 5 Seiten, 4 Zeiträume, Wege zu Hofkasse und Zeitvergleich · Eröffnungsbilanz ",
            Euro.Show(open.Equity)," aus ",Euro.Show(open.Cash)," Kasse und ",Euro.Show(seeds)," Saatgut · ",controls," Bedienflächen ohne Überlagerung · unveränderter Hof");

        // Purchase. One radish seed at the counter and compost from the garden centre become supplies, not costs.
        phase="Betrieb Einkauf";
        Must(Act(V.Buy("radish")),"Saatkauf");
        var basket=V.QuoteBasket([new("compost",1)]);
        Must(Act(V.Checkout(basket)),"Kasse im Fachmarkt");
        Must(Act(V.CollectGoods()),"Abholung");Drain();
        decimal seed=Valley.Content.Goods["radish"].Seed,bought=seed+basket.Cost;
        var stocked=V.Balance();
        Must(stocked.Cash==32-bought&&stocked.Supplies==seeds+bought&&stocked.Earned==0&&V.Earnings(1) is {Result:0,Running.Length:0}&&
            stocked.Equity==open.Equity,"Einkauf ist Vorrat und noch kein Aufwand");
        Balanced("nach dem Einkauf");

        // Growing. Seed and compost move from the supplies onto the beds.
        phase="Betrieb Anbau";
        Cell[] beds=[new(0,0),new(-2,0),new(-4,0)];
        foreach(var p in beds){
            Must(Act(V.Order("hoe",p)),"Beet");Drain();
            Must(Act(V.Order("sow",p,"radish")),"Saat");Drain();
            if(!V.Game.Wet(V.F.Find(V.At(p)!.Id)!)){Must(Act(V.Order("water",p)),"Gießen");Drain();}
        }
        Must(Act(V.Order("feed",beds[0])),"Düngen");Drain();
        decimal growing=3*seed+basket.Cost;
        var sown=V.Balance();
        Must(sown.Growing==growing&&sown.Supplies==seeds+bought-growing&&sown.Earned==0&&sown.Equity==open.Equity&&
            V.GrowingCosts().Single()==new AmountLine("Radieschen",growing),"Saat und Kompost liegen auf den Beeten");
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Page("Bilanz",2);yield return 0;Ui.AuditPremium();Shot("betrieb-anbau");
        // The forecast names the earliest harvest of the three beds at today's market price and their cost so far.
        Page("Prognose",4);yield return 0;Ui.AuditPremium();Shot("betrieb-prognose-anbau");
        Outlook("nach der Aussaat");
        var ahead=V.Forecast();
        int sowDay=V.F.Day;
        Must(ahead.Beds==3&&ahead.Units>=3&&ahead.Harvest>0&&ahead.HarvestCost==growing&&ahead.Fixed==0&&ahead.Low==V.F.Money&&ahead.High==V.F.Money+ahead.Harvest&&
            ahead.Days.Single(d=>d.Beds>0).Day==sowDay+Valley.Content.Goods["radish"].Days,"Prognose der drei Beete");
        Open("");yield return 0;
        for(int i=0;i<6&&!V.F.Tiles.All(t=>t.Ready);i++){
            foreach(var p in beds)
                if(V.F.Find(V.At(p)!.Id) is {Ready:false} bed&&!V.Game.Wet(bed)){Must(Act(V.Order("water",p)),"Gießen");Drain();}
            var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();
            Balanced("in der Nacht zu Tag "+V.F.Day);
        }
        Must(V.F.Tiles.Count==3&&V.F.Tiles.All(t=>t.Ready),"Beete werden reif");
        foreach(var p in beds){Must(Act(V.Order("harvest",p)),"Ernte");Drain();}
        var lots=V.S.Lots.Where(l=>l.K=="radish").OrderBy(l=>l.Id).ToArray();
        var reaped=V.Balance();
        Must(lots.Length==3&&reaped.Growing==0&&reaped.Goods==growing&&lots.Sum(V.CostOf)==growing&&V.CostOf(lots[0])==seed+basket.Cost&&
            V.ProductResultOf("radish") is {Sold:0,Stored:>0} stored&&stored.StoredCost==growing,"Ernte trägt Saat und Kompost als Herstellkosten");
        int harvestDay=V.F.Day;

        // Sale by hand. Two lots go to the market on the day of the harvest, the fed one stays in the store.
        phase="Betrieb Verkauf";
        decimal own=0,ownCost=0;int ownUnits=0;
        foreach(var lot in lots.Skip(1)){
            if(V.Offer(V.Market.Id,lot.K,lot.Q,lot.N) is not {} offer||offer.Units!=lot.N)throw new InvalidOperationException(phase+" · kein Marktangebot");
            ownCost+=V.CostOf(lot);ownUnits+=lot.N;
            Must(Act(V.Ship(offer)),"Verkauf");Drain();ObserveHof();own+=offer.Price;
        }
        var byHand=V.ProductResultOf("radish",1)!;
        Must(byHand.Sold==ownUnits&&byHand.Revenue==own&&byHand.Cost==ownCost&&byHand.Wage==0&&byHand.Margin==own-ownCost&&byHand.Margin>0&&
            byHand.Stored==lots[0].N&&byHand.StoredCost==seed+basket.Cost&&V.ExplainProduct("radish",1)[0].Contains("bringt Gewinn"),"Deckungsbeitrag der eigenen Verkäufe");
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;
        Must(Ui.EnterpriseView is {Tab:0,Span:7,Rows:1,Product:"radish"}&&Ui.HasAction("Warum Radieschen")&&
            Ui.EnterpriseView.Reasons==V.ExplainProduct("radish",7).Count,"Produktseite nennt jeden Grund");
        Ui.AuditPremium();Shot("betrieb-gewinn");
        Open("");yield return 0;

        // Storage and wage. The stored radish spends a night in the farm store. Mira carries it to the market, her shift costs more than it earns.
        phase="Betrieb Lager und Lohn";
        var over=V.Finish();Must(over.Ok,over.Message);ObserveHof();
        Balanced("nach der Nacht im Lager");
        var kept=V.S.Lots.Single(l=>l.K=="radish");
        Must(V.F.Day==harvestDay+1&&V.CostOf(kept)==seed+basket.Cost&&V.Balance().Goods==seed+basket.Cost,"Ware behält ihre Herstellkosten über Nacht");
        Must(Act(V.Hire()),"Mira einstellen");
        if(V.Offer(V.Market.Id,kept.K,kept.Q,kept.N,true) is not {} carried||carried.Units!=kept.N)throw new InvalidOperationException(phase+" · kein Marktangebot für Mira");
        Must(Act(V.Ship(carried)),"Mira verkauft");Drain();ObserveHof();
        var today=V.ProductResultOf("radish",1)!;
        var reason=V.ExplainProduct("radish",1);
        Must(today.Sold==kept.N&&today.Revenue==carried.Price&&today.Cost==seed+basket.Cost&&today.Wage==Valley.ShiftCost&&
            today.Margin==carried.Price-seed-basket.Cost-Valley.ShiftCost&&today.Margin<0&&reason[0].Contains("bringt Verlust")&&
            reason[0].Contains("Größter Posten ist der Verkaufslohn"),"Miras Schicht macht das Stück zum Verlust");
        var week=V.Earnings(7);
        var total=V.ProductResultOf("radish")!;
        Must(total.Revenue==own+carried.Price&&total.Cost==growing&&total.Wage==Valley.ShiftCost&&week.Revenue==total.Revenue&&week.Goods==growing&&
            week.Wage==Valley.ShiftCost&&week.IdleLabour==0&&week.Running.Length==0&&week.Contribution==total.Margin&&week.Result==total.Margin&&
            week.CashChange==V.F.Money-32,"Ergebnis seit dem ersten Tag");
        Balanced("nach dem Verkauf");

        // The window shows today's loss, the week and the balance from the same bookings.
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;
        Hit("Betrieb Heute");yield return 0;
        Must(Ui.EnterpriseView is {Tab:0,Span:1,Rows:1,Product:"radish"}&&Ui.EnterpriseView.Reasons==reason.Count,"Heute mit Verlust und allen Gründen");
        Ui.AuditPremium();Shot("betrieb-verlust");
        Hit("Betrieb 7 Tage");yield return 0;
        Must(Ui.EnterpriseView is {Span:7,Rows:1}&&Ui.EnterpriseView.Reasons==V.ExplainProduct("radish",7).Count,"Woche");
        Hit("Warum Radieschen");yield return 0;
        Must(Ui.EnterpriseView.Product=="radish","Warum bleibt beim Produkt");
        Page("Ergebnis",1);yield return 0;Ui.AuditPremium();Shot("betrieb-ergebnis");
        Page("Bilanz",2);yield return 0;Ui.AuditPremium();Shot("betrieb-bilanz");
        // Forecast against the evenings: the day of the harvest closed within its range, lifted by the two sales.
        Page("Prognose",4);yield return 0;Ui.AuditPremium();Shot("betrieb-prognose");
        Outlook("nach Ernte und Verkauf");
        var evenings=V.ForecastChecks();
        var reaping=evenings.Single(c=>c.Day==harvestDay);
        Must(evenings.Count==V.F.Day-2&&evenings.All(c=>c.Verdict==0&&c.Paid==c.Planned)&&reaping.Income==own&&reaping.Actual==reaping.Low+own&&
            reaping.Actual<reaping.High&&evenings.Where(c=>c.Day!=harvestDay).All(c=>c.Actual==c.Low),"Vorhersage und Verlauf bis zur Ernte");
        Open("");yield return 0;

        // An investment is no expense. The lamp appears among the assets and leaves the result untouched.
        phase="Betrieb Anlage";
        decimal result=V.Balance().Earned,lamp=Spec.All["lamp"].Price;
        Must(Act(V.Build("lamp",new(-6,5))),"Leuchte");Drain();
        var built=V.Balance();
        Must(built.Earned==result&&built.Assets==lamp&&V.Earnings(1).Invested==lamp&&V.AssetRegister().Single() is {Kind:"wege",Worn:0} card&&card.Cost==lamp,"Leuchte steht unter den Anlagen");
        Balanced("nach dem Bau");
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Page("Anlagen",3);yield return 0;
        Must(Ui.EnterpriseView.Rows==1,"Anlagenliste");Ui.AuditPremium();Shot("betrieb-anlagen");

        // Save and load keep every figure.
        phase="Betrieb Speichern";
        Open("");yield return 0;
        string before=Statements();
        Slot=3;Must(Save(false),"Speichern");
        var farm=V;Load(3);yield return 0;ObserveHof();
        Must(V!=farm&&!Store.Recovered&&Statements()==before&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm)),"Betriebsrechnung nach dem Laden");
        Balanced("nach dem Laden");
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;
        Must(Ui.EnterpriseView is {Tab:0,Rows:1,Product:"radish"}&&Ui.HasAction("Warum Radieschen"),"Betrieb nach dem Laden öffnen");
        Page("Prognose",4);yield return 0;Outlook("nach dem Laden");
        Open("");yield return 0;
        GD.Print("OK KOSTENRECHNUNG VORSCHAU · Prognoseseite: 3 Beete frühestens an Tag ",sowDay+Valley.Content.Goods["radish"].Days," mit ",Euro.Show(ahead.Harvest)," Marktwert bei ",Euro.Show(ahead.HarvestCost),
            " Herstellkosten · ",evenings.Count," Abende gegen ihre Vorhersage, alle im Rahmen · Erntetag ",Euro.Show(reaping.Actual)," in der Spanne ",Euro.Show(reaping.Low)," bis ",Euro.Show(reaping.High),
            " · sieben Tage, alle Sätze und der Vergleich im Fenster · gespeichert und geladen");
        GD.Print("OK KOSTENRECHNUNG SPIEL · Einkauf ",Euro.Show(bought)," als Vorrat · 3 Beete mit ",Euro.Show(growing)," Herstellkosten · eigene Verkäufe ",Euro.Show(byHand.Margin,true),
            " · eine Nacht im Lager · Miras Schicht ",Euro.Show(Valley.ShiftCost)," macht ihr Radieschen zu ",Euro.Show(today.Margin,true)," · Ergebnis ",Euro.Show(week.Result,true),
            " · Leuchte ",Euro.Show(lamp)," als Anlage · Bilanz ohne Differenz an ",V.F.Day," Tagen · gespeichert und geladen");

        // Ernteversicherung. The farm search leads to the policy in the till. Two insured beds, radish and a
        // dense carrot, go without water in dry days; the harvest shows the claims, listed after loading.
        phase="Betrieb Versicherung";
        for(int i=0;i<8&&V.DryStage>0;i++){Drain();V.F.Forecast="rain";var wet=V.Finish();Must(wet.Ok,wet.Message);ObserveHof();}
        Open("find");yield return 0;
        var search=Ui.Widget<LineEdit>("global");
        search.GrabFocus();search.Text="Ernteversicherung";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;
        Must(Ui.HasAction("Treffer Versicherungspolice"),"Hofsuche findet die Police unter Ernteversicherung");
        Hit("Treffer Versicherungspolice");yield return 0;
        Must(Panel=="ledger"&&Ui.CoverView is {Open:true,Claims:0}&&Ui.HasAction("Police abschließen")&&!V.Insured&&V.CoverBlock()==null,"Hofsuche führt zur Ernteversicherung");
        Ui.AuditPremium();Shot("kasse-versicherung-leer");
        Hit("Police abschließen");yield return 0;
        Must(V.Cover is {Running:true} policy&&policy.Since==V.F.Day&&Ui.HasAction("Police beenden")&&!Ui.HasAction("Police abschließen"),"Police über die Hofkasse abgeschlossen");
        Open("");yield return 0;
        Must(Act(V.SetDryRule(3)),"Trockenperioden stark");
        for(int i=0;i<10&&V.DryStage==0;i++){Drain();V.F.Forecast="sun";var dry=V.Finish();Must(dry.Ok,dry.Message);ObserveHof();}
        Must(V.DryStage>0,"trockene Tage");
        Must(Act(V.Order("sow",beds[0],"radish")),"Saat versichert");Drain();
        Must(Act(V.Order("sow",beds[1],"carrot",1)),"dichte Saat versichert");Drain();
        decimal premium=V.CoverTonight,charged=0;
        Must(V.CoveredBeds==2&&premium>0&&V.Forecast(1).Days[0].Cover==premium,"Beitrag für zwei Beete angekündigt");
        for(int i=0;i<2;i++){
            decimal due=V.CoverTonight;
            Drain();V.F.Forecast="sun";var dry=V.Finish();Must(dry.Ok,dry.Message);ObserveHof();
            Must(V.F.Reports[^1].Log.Expense.GetValueOrDefault(CropCover.Premium)==due,"Beitrag der Nacht gebucht");
            charged+=due;
        }
        for(int i=0;i<8&&!beds.Take(2).All(p=>V.F.Find(V.At(p)!.Id)!.Ready);i++){
            foreach(var p in beds.Take(2))if(V.F.Find(V.At(p)!.Id) is {Ready:false} bed&&!V.Game.Wet(bed)){Must(Act(V.Order("water",p)),"Gießen");Drain();}
            Drain();var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();
            charged+=V.F.Reports[^1].Log.Expense.GetValueOrDefault(CropCover.Premium);
        }
        decimal refund=beds.Take(2).Sum(p=>V.ClaimFor(V.F.Find(V.At(p)!.Id)!)?.Paid??0);
        foreach(var p in beds.Take(2)){Must(Act(V.Order("harvest",p)),"Ernte");Drain();}
        Must(V.Cover is {Cases:>=1} cover&&cover.Claims==refund&&refund>0&&cover.Premiums==charged,"Schadensfälle erstattet");
        int cases=V.Cover!.Cases;
        Balanced("mit Ernteversicherung");
        Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;Hit("Versicherung");yield return 0;
        Must(Ui.CoverView.Open&&Ui.CoverView.Claims==cases,"Schadensbelege in der Hofkasse");
        Ui.AuditPremium();Shot("kasse-versicherung");
        Open("");yield return 0;
        string insured=Statements();
        Slot=3;Must(Save(false),"Speichern mit Police");
        var held=V;Load(3);yield return 0;ObserveHof();
        Must(V!=held&&!Store.Recovered&&Statements()==insured&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(held))&&V.Cover is {Running:true} reloaded&&reloaded.Cases==cases,"Police nach dem Laden");
        Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;Hit("Versicherung");yield return 0;
        Must(Ui.CoverView.Open&&Ui.CoverView.Claims==cases,"Hofkasse nach dem Laden");
        Open("");yield return 0;
        GD.Print("OK ERNTEVERSICHERUNG KASSE · Hofsuche führt zur Police · Abschluss in der Hofkasse · ",Euro.Show(premium)," Beitrag je Nacht für 2 Beete wie angekündigt · ",
            Euro.Show(charged)," Beiträge, ",Euro.Show(refund)," erstattet für ",cases==1?"einen Schadensfall":cases+" Schadensfälle"," · Belege in der Hofkasse · gespeichert und geladen");

        // Haushaltsbuch. The farm search finds it under "Etat", the households tab leads there too. Every household
        // lists the days the core keeps, the demand of the village is the one of the core, and the planning button
        // selects the household for a tour. Looking changes nothing, the book survives saving and loading.
        phase="Betrieb Haushalte";
        Open("find");yield return 0;
        var budgetSearch=Ui.Widget<LineEdit>("global");
        budgetSearch.GrabFocus();budgetSearch.Text="Etat";budgetSearch.EmitSignal(LineEdit.SignalName.TextChanged,budgetSearch.Text);yield return 0;
        Must(Ui.HasAction("Treffer Haushaltsbuch")&&Ui.HasAction("Treffer Etat"),"Hofsuche findet Haushaltsbuch und Begriff unter Etat");
        Hit("Treffer Haushaltsbuch");yield return 0;
        byte[] looked=ValleyStore.Encode(V);
        var goods=V.VillageDemand();
        int listed=0,wanted=0;decimal pay=0,atFarm=0,atShop=0;
        foreach(var b in V.Buyers){
            Hit("Haushaltsbuch "+b.Id);yield return 0;
            int days=V.BudgetOf(b.Id).Count(e=>e.Day>V.F.Day-HouseholdBook.Week);
            Must(Panel=="freight"&&Ui.BudgetView is {Open:true} view&&view.Household==b.Id&&view.Days==days&&days==HouseholdBook.Week&&
                view.Goods==Math.Min(9,goods.Count)&&goods.Count>0,"Haushaltsbuch von "+b.Name);
            var sums=V.BudgetWeek(b.Id);
            listed+=days;pay+=sums.Income;atFarm+=sums.Farm;atShop+=sums.Shop;
            if(wanted==0&&V.Demand(b.Id)>0)wanted=b.Id;
        }
        Must(V.VillageDemand().Sum(g=>g.Units)==goods.Sum(g=>g.Units)&&goods.All(g=>g.Units==g.Shares.Sum(s=>s.Units)),"Nachfrage im Dorf wie im Kern");
        // Die Erklärung des Aufschlags bleibt bei jeder Länge im Fenster: Bis drei Zeilen steht sie unten, längere rücken hinauf.
        string longest=string.Join(" ",Enumerable.Repeat("Schausiegel und Schwerpunkt geben je Ware bis zu 14 % dazu.",5));
        Must(V.Buyers.All(b=>Ui.DoorTop(V.ExplainDoor(b.Id))==712)&&Ui.DoorTop(longest)<712,"Erklärung des Aufschlags im Fenster · "+Ui.DoorTop(longest));
        // Preisaufschlüsselung (BP-066.05): Ein Klick auf eine Ware zeigt ihren Preis für den gewählten Haushalt Zeile für Zeile.
        var priced=goods[0];int buyer=V.Buyers.Last().Id;
        Hit("Haushaltsbuch "+buyer);yield return 0;
        Hit("Preis "+priced.K);yield return 0;yield return 0;
        var price=Ui.PriceView;
        Must(price.Good==priced.K&&price.Household==buyer&&price.Lines>=2&&price.Sum==priced.Shares.Single(s=>s.Household==buyer).Top,
            $"Preisaufschlüsselung im Haushaltsbuch · {price.Lines} Zeilen, {price.Sum}");
        Ui.AuditPremium();
        Hit("Zurück zur Nachfrage");yield return 0;
        Must(Ui.PriceView.Good==""&&Ui.BudgetView.Goods==Math.Min(9,goods.Count),"Zurück zur Nachfrage im Dorf");
        Ui.AuditPremium();Shot("haushaltsbuch");
        Must(ValleyStore.Encode(V).SequenceEqual(looked),"Ansehen ändert den Hof nicht");
        Must(wanted>0,"Ein Haushalt hat Bedarf");
        Hit("Haushaltsbuch "+wanted);yield return 0;
        var share=V.VillageDemand().SelectMany(g=>g.Shares).Where(x=>x.Household==wanted).Sum(x=>x.Units);
        Hit("Buch liefern "+wanted);yield return 0;
        Must(Panel=="freight"&&!Ui.BudgetView.Open&&Ui.FreightMask==1<<(wanted-2),"Planen wählt den Haushalt für die Tour");
        var round=V.PlanFreight(new(0,Valley.Village,V.LoadLimit,Mask:Ui.FreightMask));
        Must(round.CanStart&&round.Lines.All(l=>l.Person==wanted)&&round.Count<=share,"Dorfrunde für den Haushalt · "+round.Reason);
        decimal purse=V.S.People[wanted].Wallet,spentBefore=V.BudgetOf(wanted)[^1].Farm;
        Must(Act(V.Send(round)),"Dorfrunde");Drain();ObserveHof();
        decimal delivered=round.Lines.Sum(l=>l.Value);
        Must(V.BudgetOf(wanted)[^1] is {} now&&now.Day==V.F.Day&&now.Farm==spentBefore+delivered&&V.S.People[wanted].Wallet==purse-delivered,"Dorfrunde im Haushaltsbuch");
        Open("freight");yield return 0;
        Hit("Haushalte");yield return 0;
        Hit("Haushaltsbuch");yield return 0;
        Must(Ui.BudgetView is {Open:true} back&&back.Household==wanted&&back.Days==HouseholdBook.Week,"Vom Reiter Haushalte zurück ins Buch");
        Hit("Zu den Haushalten");yield return 0;
        Must(Panel=="freight"&&!Ui.BudgetView.Open&&Ui.HasAction("Haushaltsbuch"),"Zurück zu den Haushalten");
        Open("");yield return 0;
        var books=V.Buyers.Select(b=>V.BudgetOf(b.Id).ToArray()).ToArray();
        Slot=3;Must(Save(false),"Speichern mit Haushaltsbuch");
        var booked=V;Load(3);yield return 0;ObserveHof();
        Must(V!=booked&&!Store.Recovered&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(booked))&&
            V.Buyers.Select(b=>V.BudgetOf(b.Id)).Zip(books).All(x=>x.First.SequenceEqual(x.Second)),"Haushaltsbuch nach dem Laden");
        Open("find");yield return 0;
        budgetSearch=Ui.Widget<LineEdit>("global");
        budgetSearch.GrabFocus();budgetSearch.Text="Haushaltsbuch";budgetSearch.EmitSignal(LineEdit.SignalName.TextChanged,budgetSearch.Text);yield return 0;
        Hit("Treffer Haushaltsbuch");yield return 0;
        Must(Ui.BudgetView is {Open:true,Days:HouseholdBook.Week} again&&again.Household==wanted,"Haushaltsbuch nach dem Laden geöffnet");
        Open("");yield return 0;
        GD.Print("OK HAUSHALTSBUCH FENSTER · Hofsuche unter Etat und Reiter Haushalte führen hinein · ",V.Buyers.Count()," Haushalte mit ",listed,
            " Tagen wie im Kern · ",Euro.Show(pay)," Lohn, ",Euro.Show(atFarm)," bei dir und ",Euro.Show(atShop)," im Fachmarkt in 7 Tagen · Nachfrage im Dorf für ",
            goods.Count," Waren wie im Kern · Erklärung des Aufschlags im Fenster · Preisaufschlüsselung auf den Cent · Planen wählt ",V.S.People[wanted].Name,", die Dorfrunde bringt ",round.Count," Stück für ",Euro.Show(delivered),
            " und steht als Ausgabe im Buch · Ansehen ändert nichts · gespeichert und geladen");

        // The show garden predates the books. It receives an opening balance and keeps its accounts in play.
        phase="Betrieb Altstand";
        LoadWorld(Example());Open("");yield return 0;
        var first=V.Balance();
        var register=V.AssetRegister();
        decimal morning=V.F.Log.Gain-V.F.Log.Cost;
        Must(V.BooksSince==V.F.Day&&first.Unexplained==0&&first.Earned==morning&&first.Cash==V.F.Money&&first.Assets>0&&register.Count>8&&
            first.Equity==first.Opening+morning&&V.ProductResults().All(r=>!r.Active),"Stille Eröffnungsbilanz im Schaugarten");
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Ui.AuditPremium();
        foreach(string span in spans){Hit("Betrieb "+span);yield return 0;Ui.AuditPremium();}
        Page("Ergebnis",1);yield return 0;Ui.AuditPremium();
        Page("Bilanz",2);yield return 0;Ui.AuditPremium();Shot("betrieb-schaugarten-bilanz");
        Page("Anlagen",3);yield return 0;Ui.AuditPremium();Shot("betrieb-schaugarten-anlagen");
        int pages=(register.Count+7)/8;
        Must(Ui.EnterpriseView.Rows==register.Count&&Ui.HasAction("Anlagen und Abschreibung weiter"),"Mehrseitige Anlagenliste");
        for(int i=1;i<pages;i++){Hit("Anlagen und Abschreibung weiter");yield return 0;Ui.AuditPremium();}
        Open("");yield return 0;
        int start=V.F.Day;
        for(int i=0;i<3;i++){
            Drain();
            var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();
            Balanced("im Schaugarten an Tag "+V.F.Day);
        }
        var run=V.Earnings(4);
        var later=V.Balance();
        Must(V.F.Day==start+3&&run.Depreciation>0&&later.Assets<first.Assets+run.Invested&&later.Earned==run.Result&&later.Equity==first.Opening+run.Result,"Abschreibung und Ergebnis im laufenden Schaugarten");
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Ui.AuditPremium();
        Page("Ergebnis",1);yield return 0;Ui.AuditPremium();Shot("betrieb-schaugarten-ergebnis");
        Page("Prognose",4);yield return 0;Ui.AuditPremium();Shot("betrieb-schaugarten-prognose");
        Outlook("im Schaugarten");
        Must(V.ForecastChecks().Count==2&&V.ForecastHistory.Count==3&&V.ForecastChecks().All(c=>c.Paid==c.Planned),"Schaugarten vergleicht zwei Abende");
        Open("");yield return 0;
        string kept2=Statements();
        Slot=2;Must(Save(false),"Schaugarten speichern");
        var garden=V;Load(2);yield return 0;
        Must(V!=garden&&!Store.Recovered&&Statements()==kept2&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(garden)),"Schaugarten nach dem Laden");
        GD.Print("OK KOSTENRECHNUNG ALTSTAND · Schaugarten erhält am Morgen von Tag ",start," eine Eröffnungsbilanz über ",Euro.Show(first.Opening)," · ",register.Count," Anlagen auf ",pages," Seiten · 3 Tage im Spiel · Abschreibung ",
            Euro.Show(run.Depreciation)," · Ergebnis ",Euro.Show(run.Result,true)," · Bilanz ohne Differenz · gespeichert und geladen");
        Open("");Store=primary;Slot=slot;

        // Betriebsaufgabe as an optional rule next to recovery: the contract names it, and a farm that stays
        // unable to pay leaves only the save slots. The window cannot be closed and time stands still.
        phase="Betrieb Betriebsaufgabe";
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        Open("ledger");yield return 0;
        Hit("Hofkasse");yield return 0;
        Hit("Normal");yield return 0;
        bool early;try{early=Ui.Widget<CheckButton>("credit.closure").Visible;}catch(KeyNotFoundException){early=false;}
        Must(!early,"Betriebsaufgabe nur mit Sanierung");
        Ui.Widget<CheckButton>("credit.crisis").ButtonPressed=true;yield return 0;yield return 0;
        Must(Ui.Widget<CheckButton>("credit.closure") is {Visible:true,ButtonPressed:false},"Schalter Betriebsaufgabe neben der Sanierung, anfangs aus");
        Ui.AuditPremium();
        Open("");yield return 0;
        Must(V.SetMoneyRules(new(CreditRisk.Normal,true,true,true)).Ok&&V.AcceptFinance(V.FinancePlan(CreditAction.Borrow,25,2)).Ok,"Kredit mit Betriebsaufgabe");
        Open("ledger");yield return 0;
        Hit("Hofkasse");yield return 0;
        Hit("Kreditregeln");yield return 0;
        Must(Panel=="ledger"&&Ui.HasAction("Zum Vertrag"),"Kreditregeln nennen den Vertrag");
        Ui.AuditPremium();
        Open("");V.F.Money=1;yield return 0;
        for(int guard=0;guard<90&&!V.FarmClosed;guard++)Must(V.Finish().Ok,"Tagesabschluss bis zur Betriebsaufgabe");
        Simulate(.1f);yield return 0;yield return 0;
        Must(V.FarmClosed&&V.Bank.Closed>=43&&Panel=="profiles"&&!Ui.HasAction("×")&&Note.StartsWith("Betriebsaufgabe an Tag "+V.Bank.Closed),
            $"Nur Spielstände nach der Betriebsaufgabe · {Panel} · {Note}");
        Ui.AuditPremium();
        int closedOn=V.F.Day;Open("");Simulate(.1f);yield return 0;yield return 0;
        Must(Panel=="profiles"&&V.F.Day==closedOn,"Kein Weiterspielen nach der Betriebsaufgabe");
        GD.Print("OK BETRIEBSAUFGABE IM SPIEL · Schalter erst neben der Sanierung und anfangs aus, Vertrag nennt die Regel, Aufgabe an Tag ",V.Bank.Closed,", danach nur Laden oder ein neues Spiel, die Zeit steht still");
        LoadWorld(Valley.Create(263));Open("");yield return 0;

        // Verschleiß und Wartung: the rule is switched on in the cold room, the cell shows its wear and the price of the
        // next service. A fresh cell needs none, a worn one is serviced, a failed one repaired, each booked once.
        phase="Betrieb Wartung";
        V.F.Money=500;
        Must(V.Build("shed",new(4,3)).Ok,"Schuppen für die Kühlzelle");
        int coldId=V.At(new(4,3))!.Id;
        Must(V.Install(coldId).Ok,"Kühlzelle");
        Inspect(coldId,false);yield return 0;
        Hit("Kühltechnik");yield return 0;
        Must(!V.UpkeepRule&&!Ui.HasAction("Wartung"),"Ohne Regel keine Wartung");
        Ui.Widget<CheckButton>("cold.wear").ButtonPressed=true;yield return 0;yield return 0;
        Must(V.UpkeepRule&&!Ui.HasAction("Wartung"),"Frische Zelle braucht keine Wartung");
        Ui.AuditPremium();
        V.S.Upkeep!.Wear[coldId]=80;yield return 0;
        decimal beforeService=V.F.Money;
        Hit("Wartung");yield return 0;
        Must(V.WearOf(coldId)==0&&V.F.Money==beforeService-2.63m&&V.F.Log.Expense.GetValueOrDefault("Instandhaltung")==2.63m,"Wartung bucht einmal");
        V.S.Upkeep.Wear[coldId]=Valley.WearFail;yield return 0;
        Must(V.Broken(coldId)&&Ui.HasAction("Wartung"),"Ausgefallene Zelle zeigt die Reparatur");
        Ui.AuditPremium();
        Hit("Wartung");yield return 0;
        Must(!V.Broken(coldId)&&V.S.Upkeep.Repairs==1&&V.S.Upkeep.Spent==13.13m,"Reparatur");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Must(V.UpkeepRule&&V.S.Upkeep!.Services==1&&V.S.Upkeep.Repairs==1,"Wartung nach Speichern und Laden");
        GD.Print("OK WARTUNG IM SPIEL · Schalter im Kühlraum, frische Zelle ohne Wartung, Wartung 2,63 € und Reparatur 10,50 € je einmal gebucht, Regelprüfung der Bedienflächen, Speichern und Laden");
        LoadWorld(Valley.Create(263));Open("");yield return 0;

        // Liefervertrag: the village trade shows terms and outlook before signing, afterwards the state of the deliveries.
        phase="Betrieb Liefervertrag";
        V.F.Money=200;
        Open("village");yield return 0;
        Hit("Liefervertrag");yield return 0;
        Ui.ChartGood("tomato");yield return 0;
        var terms=V.DealQuote("tomato");
        Must(Ui.DealView&&terms.Ok&&terms.Outlook=="Unrealistisch"&&Ui.HasAction("Liefervertrag schließen"),"Vertragsangebot mit Machbarkeit");
        Ui.AuditPremium();
        Hit("Liefervertrag schließen");yield return 0;
        Must(V.Deal is {Done:0,K:"tomato"} deal&&deal.Price==terms.Price&&deal.Next==terms.First&&!Ui.HasAction("Liefervertrag schließen"),"Vertrag geschlossen");
        Ui.AuditPremium();
        Hit("Kaufanfragen");yield return 0;
        Must(!Ui.DealView,"Zurück zu den Anfragen");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Must(V.Deal is {Done:0,K:"tomato"} signed&&signed.Next==terms.First,"Vertrag nach Speichern und Laden");
        GD.Print("OK LIEFERVERTRAG IM SPIEL · Bedingungen und Machbarkeit im Dorfhandel, Vertrag einmal geschlossen, Regelprüfung der Bedienflächen, Speichern und Laden");
        LoadWorld(Valley.Create(263));Open("");yield return 0;
    }
}
