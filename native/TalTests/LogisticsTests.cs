using Bloom;
using Tal;
using System.Diagnostics;
using System.Text.Json;

public static partial class LogisticsTests
{
    static void Check(bool ok,string msg){
        if(!ok)throw new InvalidOperationException("Frische · "+msg);
    }
    static void Yes(Result r)=>Check(r.Ok,r.Message);
    static void Until(Valley v,Func<bool> ready){
        for(int i=0;i<6000&&!ready();i++)v.Advance(.05);
        Check(ready(),"Zeitüberschreitung "+v.Message);
    }
    static void Work(Valley v,Result r){
        Yes(r);Until(v,()=>!v.Busy&&v.Player.Next==null&&v.Helper.Next==null);
    }
    static Valley Reload(Valley v){
        byte[] raw=ValleyStore.Encode(v);
        var w=ValleyStore.Decode(raw);
        Check(raw.SequenceEqual(ValleyStore.Encode(w)),"Speicherprobe");
        return w;
    }
    static void Corrupt(Valley v,Action<Valley> damage){
        var w=Reload(v);damage(w);
        try{ValleyStore.Encode(w);}catch(InvalidDataException){return;}
        throw new Exception("Beschädigung angenommen");
    }
    // Counted test deliveries, separate from the hand-start exercise below.
    static int Supply(Valley v,string k,int n=1,string? cultivar=null){
        int days=cultivar==null?Valley.ShelfLife(k):Valley.Library.Varieties[cultivar].Orchard!.Keep;
        int id=v.F.Next++;
        Check(v.F.Free(true)>=n,"Testlager");
        v.F.Bag[k][1]+=n;
        v.S.Lots.Add(new(id,k,1,n,v.F.Day,v.F.Day+days-1){Cultivar=cultivar});return id;
    }
    static int Build(Valley v,Cell spot,bool solar=false){
        Yes(v.Build("shed",spot));int id=v.At(spot)!.Id;
        Yes(v.Install(id));if(solar)Yes(v.Install(id,true));
        Yes(v.ConfigureCold(id,2,200));return id;
    }
    static void Send(Valley v,Shipment q){
        var m=v.PlanFreight(q);Check(m.CanStart,m.Reason);Work(v,v.Send(m));
    }
    public static void Run(){
        LotChecks();HandStart();CoolingChoices();DispatchChoices();Refrigeration();Deliveries();Kitchen();TimeLimits();PremiumAndPantry();WasteCycle();Templates();ReviewTests();SalesPaths();
    }
    static void ReviewTests(){
        var v=Valley.Create(263);
        var empty=ValleyStore.Encode(v);
        Check(v.Review(7) is {Comparable:false,Days.Length:0}&&v.ForecastNight().Items.Length==0&&empty.SequenceEqual(ValleyStore.Encode(v)),"Leere Übersicht schreibt");
        Yes(v.SavePhase(new("shed",[new(4,3)])));
        Check(!v.RemovePhase(-1).Ok&&v.PhaseCount==1,"Kein fremder Entwurf");
        Yes(v.RemovePhase(0));
        Check(v.PhaseCount==0&&empty.SequenceEqual(ValleyStore.Encode(v)),"Keine Buchung für zurückgenommene Bauplanung");
        v.F.Money=450;
        var depot=Build(v,new(4,3));
        Yes(v.InstallBin());
        for(int i=0;i<6;i++)Supply(v,"carp");
        for(int i=0;i<4;i++)Supply(v,"berry");
        Send(v,new(0,depot,4));
        Yes(v.Finish());v=Reload(v);
        var fingerprint=ValleyStore.Encode(v);
        var plan=v.ForecastNight();
        Check(plan.Saved==4&&plan.Loss==2&&plan.Cost>0&&plan.Denied==0&&plan.Recovered==0&&fingerprint.SequenceEqual(ValleyStore.Encode(v)),"Vorschau Kühlstrom");
        var clone=Reload(v);Yes(clone.ConfigureCold(depot,2,0));
        var alternate=clone.ForecastNight();
        Check(alternate.Loss==6&&alternate.Denied==1&&alternate.Cost==0,"Sperrgrenze Prognose");
        Yes(clone.Finish());Check(clone.S.Spoiled==alternate.Loss,"Sperrgrenze Nacht");
        var cash=v.F.Money;
        Yes(v.Finish());Check(v.S.Spoiled==2&&v.Stock==8&&cash==v.F.Money+plan.Cost,"Kühlrechnung");
        var tomorrow=v.ForecastNight();
        Check(tomorrow.Recovered==4,"Reststoffe Vorschau");
        Send(v,new(depot,-1,3));
        var changed=v.ForecastNight();
        int lost=v.S.Spoiled;
        Yes(v.Finish());
        Check(v.Bin!.Recovered==changed.Recovered&&v.S.Spoiled==lost+changed.Loss,"Handel öffnet neue Vorschau");
        for(int i=3;i<14;i++)Yes(v.Finish());
        v=Reload(v);fingerprint=ValleyStore.Encode(v);
        var a=v.Review(7,7);var b=v.Review(7);
        Check(a.Days.Length==7&&a.Days[0].Day==1&&!a.Comparable&&a.Opening==450&&a.Gain>0&&a.Cost>0&&a.Opening+a.Change==a.Closing,"Erste Woche");
        Check(b.Days.Length==7&&b.Days[^1].Day==14&&b.Comparable&&b.Opening==a.Closing&&b.Delta==b.Change-a.Change&&b.Closing==v.F.Money,"Folgewoche");
        Check(b.Lines.Any(x=>x.FormerGain>0&&x.Gain==0)&&b.Lines.Sum(l=>l.Delta)==b.Delta&&fingerprint.SequenceEqual(ValleyStore.Encode(v)),"Entfallene Konten und Vorschau");
        for(int i=0;i<115;i++)Yes(v.Finish());
        v=Reload(v);
        Check(v.Review(56) is {Comparable:true,Change:0}&&v.Review(28,84).Days.First().Day==18&&v.Review(7,112).Days.Length==0,"Rollierendes Archiv");
        Console.WriteLine($"OK Hofbuch · 4 Fische länger haltbar, 2 fällig, 6 ohne Strom, 4 Reste · Anfang {a.Opening:F2} EUR, Ende {b.Closing:F2} EUR · Vorperiode, 112 Tage");
    }
    static void HandStart(){
        var v=Valley.Create(263);var point=new Cell(0,0);
        Check(v.S.Flow==null&&v.F.Money==32&&!v.Install(v.Home.Id).Ok&&!v.PlanFreight(new(0,-1,6)).CanStart,"Handstart");
        Work(v,v.Order("hoe",point));Work(v,v.Order("sow",point,"radish"));Work(v,v.Order("water",point));
        Yes(v.Finish());Yes(v.Finish());Work(v,v.Order("harvest",point));
        var lot=v.S.Lots.Single();
        Check(lot.Source==v.At(point)!.Id,"Beet fehlt");
        var cash=v.F.Money;var wallet=v.Buyers.Sum(a=>a.Wallet);
        var order=v.PlanFreight(new(0,-1,1));
        Work(v,v.Send(order));
        Check(v.F.Money==cash+order.Value&&wallet-v.Buyers.Sum(a=>a.Wallet)==order.Value&&v.Stock==0&&
            v.Ledger.Receipts.Single().Goods.Single().Source==lot.Source,"Übergabe");
        Reload(v);
        Console.WriteLine($"OK Handrunde · 32,00 EUR, Radieschen vom Beet bis zur Haustür · {order.Value:F2} EUR aus Haushaltskasse · {order.Metres:F1} m");
    }
    static void Refrigeration(){
        var v=Valley.Create(263);v.F.Money=500;
        int id=Build(v,new(4,3)),other=Build(v,new(-6,4));
        Check(!v.Install(id).Ok&&!v.ConfigureCold(id,3,200).Ok&&!v.ConfigureCold(id,0,-1).Ok,"Ausbaugrenze");
        int a=Supply(v,"apple",5,"sort.discovery");
        var before=ValleyStore.Encode(v);var q=v.PlanFreight(new(0,id,3,Lot:a));
        Check(q.CanStart&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau verändert Welt");
        Yes(v.Send(q));Check(v.AvailableStock("apple",1)==2&&!v.Order("walk",new(1,1)).Ok,"Reservierung");
        Until(v,()=>v.Trip!.Loaded&&v.Player.Next!=null);v=Reload(v);
        Check(v.Stored(id)==0&&!v.StripCold(id).Ok,"keine Fernbewegung");
        Until(v,()=>!v.Busy);
        Check(v.Stored(id)==3&&v.Stored(0)==2&&v.S.Lots.All(l=>l.Origin==a),"Teilung");
        Check(!v.Dismantle(id).Ok&&!v.StripCold(id).Ok&&!v.Build("shed",new(4,2),moving:id).Ok,"Leeren vor Umbau");
        Yes(v.ConfigureCold(id,2,0));var stalled=v.CoolingPlan().Single(r=>r.Site==id);
        decimal wallet=v.F.Money;
        Yes(v.Finish());Check(!stalled.Enabled&&v.F.Money==wallet&&v.Ledger.Meter[0].Stopped==1,"Limit");
        Yes(v.ConfigureCold(id,2,200));Yes(v.Finish());Yes(v.Finish());
        Check(v.S.Spoiled==2&&v.Stock==3&&v.F.Money==wallet-v.Ledger.Paid&&v.Ledger.Paid>0,"Kühlwirkung");
        v=Reload(v);
        Corrupt(v,w=>w.S.Lots[0]=w.S.Lots[0] with{Store=w.Home.Id});
        Corrupt(v,w=>w.S.Lots[0]=w.S.Lots[0] with{Cooling=99});
        Corrupt(v,w=>w.S.Lots[0]=w.S.Lots[0] with{Until=600});
        Corrupt(v,w=>w.Cold(id)!.Racks=3);
        Send(v,new(id,other,2));Send(v,new(other,0,2));Send(v,new(id,0,1));
        Check(v.AvailableStock("apple",1)==3&&v.S.Lots.All(x=>x.Origin==a&&x.Until==4),"Ablauf nach Umlagerung");
        Yes(v.StripCold(id));Yes(v.Dismantle(id));
        Yes(v.Finish());Check(v.Stock==0&&v.S.Spoiled==5,"Kein Frische-Reset");
        v=Valley.Create(263);v.F.Money=500;id=Build(v,new(4,3),true);
        Supply(v,"carp");Send(v,new(0,id,1));var energy=v.CoolingPlan().Single();
        Check(energy.Sun>0&&energy.Grid+energy.Sun==energy.Load&&energy.Cost==Euro.Round(energy.Grid*Valley.Cooler.Tariff),"Solardach");
        Yes(v.Finish());Yes(v.Finish());Check(v.Stock==1&&v.Ledger.SelfUsed>0,"Fisch bleibt erhalten");
        Yes(v.Finish());Yes(v.Finish());Yes(v.Finish());Check(v.Stock==0&&v.Ledger.Lost==1,"Kein ewiges Fischlager");
        v=Valley.Create(263);v.F.Money=500;id=Build(v,new(4,3));
        for(int i=0;i<13;i++)Supply(v,"egg");
        Work(v,v.Upgrade());Send(v,new(0,id,14));
        Check(v.Stored(id)==12&&v.Stored(0)==1&&!v.PlanFreight(new(0,id,1)).CanStart,"Regalplatz");
        v.F.Money=0;Yes(v.Finish());Check(v.Ledger.Paid==0&&v.Ledger.Meter.Single().Stopped==1&&v.F.Money==0,"Kein Kredit");
        Yes(v.ConfigureCold(id,0,200));Yes(v.Finish());Check(v.Ledger.Meter[0].Usage==0,"Ausschalten");
        Reload(v);
        Console.WriteLine("OK Kühlkette · Teilmenge, zwei Standorte, voller Schrank, Solardach, Tarif, Limit, leere Kasse, Rückbau, Apfel und Fisch bis Verderb");
    }
    static void Deliveries(){
        var v=Valley.Create(263);v.F.Money=500;
        int id=Build(v,new(4,3));Yes(v.Upgrade());Yes(v.Hire());
        Supply(v,"apple",6,"sort.grieve");
        for(int i=0;i<3;i++){Supply(v,"egg");Supply(v,"radish");}
        Send(v,new(0,id,12));
        var before=ValleyStore.Encode(v);
        var options=new Shipment(id,-1,12,true);
        var plan=v.PlanFreight(options);var revenue=v.PlanFreight(options with{Fastest=false});
        Check(plan.Count==12&&plan.Legs.Count>=4&&plan.Minutes<=revenue.Minutes+.00001&&plan.Value<=revenue.Value&&before.SequenceEqual(ValleyStore.Encode(v)),"Routenwahl");
        var li=plan.Lines[0];
        Check(!v.Send(plan with{Lines=[li with{Value=999}]}).Ok,"Phantompreis");
        Yes(v.Send(plan));Check(!v.Send(plan).Ok&&v.S.Trips==1,"Doppeltour");
        Corrupt(v,w=>w.Trip!.Lines[0]=li with{Value=li.Value+.01m});
        Corrupt(v,w=>w.Trip!.Lines[0]=li with{N=24});
        Corrupt(v,w=>w.Helper.Jobs[0]=w.Helper.Jobs[0] with{Units=1});
        v.Cancel(true);Check(v.S.Trips==0&&v.Stored(id)==12&&!v.Busy,"Abbruch vor Abholung");
        v=Reload(v);
        decimal start=v.F.Money,wallets=v.Buyers.Sum(a=>a.Wallet);
        Yes(v.Send(plan));Until(v,()=>v.Trip!.Loaded&&v.Helper.Next!=null);
        v=Reload(v);var other=Reload(v);
        Until(v,()=>v.Ledger.Sales>0);
        v=Reload(v);int done=v.Ledger.Sales;Check(done>0&&done<12,"Teillieferung");
        decimal partial=v.F.Money;v.Cancel(true);Check(v.Trip!.Returning,"Rückweg");
        v=Reload(v);Until(v,()=>!v.Busy);
        Check(v.F.Money==partial&&v.Stock==12-done&&v.Stored(id)==v.Stock&&v.S.Trips==1,"Rückladung und Kasse");
        Until(other,()=>!other.Busy);
        Check(other.Ledger.Sales==12&&other.Stock==0&&start+plan.Value==other.F.Money&&
            wallets-other.Buyers.Sum(a=>a.Wallet)==plan.Value&&other.Ledger.Turnover==plan.Value,"Sammelverkauf");
        int n=other.Buyers.Sum(a=>other.Pantry(a.Id));Check(n==12,"Vorrat der Kunden");
        Supply(other,"apple",3);var customer=plan.Lines[0].Person;
        var test=other.PlanFreight(new(0,-1,3,Mask:1<<(customer-2)));
        Check(test.Count<=other.Demand(customer),"Keine unbegrenzte Nachfrage");
        Yes(other.Finish());Check(other.Ledger.Food.Sum(g=>g.N)<12&&other.Ledger.Bought.Sum()==0,"Verzehr");
        Reload(other);
        Console.WriteLine($"OK Dorfrunde · Mira, {plan.Legs.Count-1} Haustüren, {plan.Count} Stück, {plan.Metres:F1} m, {plan.Value:F2} EUR · Teilabbruch nach {done} Stück, Rückweg und Wiederaufnahme");
    }
    static void Kitchen(){
        var v=Valley.Create(263);v.F.Money=500;
        Yes(v.Build("kitchen",new(4,3)));int k=v.S.Workshops.Single().Id;
        Yes(v.BuyPacks("pack.weit",1));int a=Supply(v,"apple",1,"sort.discovery");int b=Supply(v,"apple",1,"sort.grieve");
        foreach(var recipe in Valley.Library.Recipes.Keys){
            var batch=v.ForecastBatch(recipe,1);
            Check(batch.Margin==batch.ProductValue-batch.RawValue-batch.Cost&&batch.PerNight==Euro.Round(batch.Margin/batch.Nights),"Gefäß und Rohware nur einmal ansetzen");
        }
        Work(v,v.Prepare(k,"apfelmus",1));v=Reload(v);
        Check(v.Ledger.Inputs.Single().Value.Count==2&&v.Packs.Origins.Count==0,"Mischansatz");
        Yes(v.Finish());Work(v,v.FetchJar(k,v.F.Kitchen.Single().Id));v=Reload(v);
        Corrupt(v,w=>w.S.Lots[0].Inputs!.RemoveAt(0));
        Corrupt(v,w=>w.S.Lots[0].Inputs![0]=w.S.Lots[0].Inputs![0] with{N=100});
        Check(v.Ledger.Inputs.Count==0&&v.S.Lots[0].Cultivar==null,"Abholung");
        var offer=v.Offer(v.Market.Id,"apfelmus",1,1)!;
        Work(v,v.Ship(offer));var receipt=Reload(v).Ledger.Receipts.First();
        Check(receipt.Inputs.Select(x=>x.Lot).SequenceEqual([a,b])&&receipt.Value==offer.Price&&receipt.Goods[0].Source==k,"Beleg");
        Console.WriteLine("OK Herkunft · zwei Sorten, zwei Eingangschargen, Herd und Fertigware bis zum bezahlten Marktbeleg");
    }
    static void TimeLimits(){
        var v=Valley.Create(263);v.F.Money=500;
        var id=Build(v,new(4,3));
        Supply(v,"carp");Supply(v,"egg");Yes(v.Finish());
        v.F.Minutes=1439.8;
        Check(!v.PlanFreight(new(0,-1,2)).CanStart,"Fristvorschau");
        var plan=v.PlanFreight(new(0,id,2));Yes(v.Send(plan));
        v.Advance(1);v=Reload(v);Until(v,()=>!v.Busy&&v.Player.Next==null);
        Check(v.S.Spoiled==1&&v.Stock==1&&v.Stored(0)==1&&v.Stored(id)==0,"Verderb auf dem Weg");
        Yes(v.Send(v.PlanFreight(new(0,-1,1))));Until(v,()=>v.Trip!.Loaded);
        v.F.Minutes=1439.95;v.Advance(.1);v=Reload(v);Until(v,()=>!v.Busy);
        Check(v.Ledger.Sales==0&&v.Stock==1&&v.Trip==null,"Nächtlicher Rückweg");
        Console.WriteLine("OK Ablauf · verspäteter Start gesperrt, Verderb bei Abholung, laufende Tour um Mitternacht ohne Geldzuwachs");
    }

    static void PremiumAndPantry(){
        var v=Valley.Create(263);v.F.Money=350;Yes(v.Build("stand",new(0,5)));
        int id=v.At(new(0,5))!.Id;
        Supply(v,"apple",3,"sort.discovery");
        decimal basePrice=v.Game.Value("apple",1,1);
        decimal target=Euro.Round(basePrice*1.1m)+.01m;
        var initial=ValleyStore.Encode(v);
        var bids=v.Bids(id,"apple",1,1,target);
        var deal=v.StandOffer(id,"apple",1,1,false,target)!;
        Check(deal!=null&&deal.Price==target&&bids.First().Accepts&&bids.Last().Limit<bids.First().Limit,"Vorzugspreis");
        Check(v.StandOffer(id,"apple",1,1,false,200m)==null&&initial.SequenceEqual(ValleyStore.Encode(v)),"Preis ohne Käufer");
        var choice=Reload(v);
        foreach(var household in choice.Buyers){
            var house=choice.AddressOf(household.Id);
            var location=choice.AddressOf(house);
            Check(house.Owner==household.Id&&location.Name.Length>1&&location.Detail.Length>1&&Valley.Occupation(household.Id)!="","Haushalt und Adresse");
            if(house.Kind=="inn")Check(location.Name.Contains(location.InnName),"Name der Unterkunft");
        }
        var chosen=choice.Bids(id,"apple",1,1,3.50m).Last(x=>x.Accepts).Person;
        var selected=choice.PersonalOffer(id,"apple",1,1,false,3.50m,chosen)!;
        Check(selected.Buyer==chosen&&choice.PersonalOffer(id,"apple",1,1,false,3.50m,1)==null,"Persönliche Zusage");
        var walletBefore=choice.S.People[chosen].Wallet;
        choice.S.People[chosen].Wallet=0;
        Check(!choice.Ship(selected).Ok&&choice.Stock==3&&!choice.Busy,"Geänderte Zusage nicht weiterreichen");
        choice.S.People[chosen].Wallet=walletBefore;
        Work(choice,choice.Ship(selected));
        Check(Reload(choice).Pantry(chosen)==1&&choice.S.People[chosen].Wallet==walletBefore-3.50m&&choice.Stock==2,"Ausgewählter Haushalt");
        Check(choice.StandOffer(id,"apple",1,3,false,.99m)==null&&
            choice.PersonalOffer(id,"apple",1,3,false,.99m,chosen)==null,"Mengenwunsch nicht heimlich kürzen");
        foreach(int units in new[]{1,2,3}){
            foreach(decimal price in new[]{0,.05m,.99m,3.50m,12.75m,205.90m}){
                var panel=v.CompareStand(id,"apple",1,units,false,price);
                Check(panel.Bids.SequenceEqual(v.Bids(id,"apple",1,units,price)),"Gebot ändert sich durch Bündelung");
                Check(panel.Preferred==(price==0?null:v.StandOffer(id,"apple",1,units,false,price)),"Automatische Wahl weicht ab");
                foreach(var b in panel.Bids){
                    var personal=v.PersonalOffer(id,"apple",1,units,false,price==0?b.Limit:price,b.Person);
                    Check(panel.Deals.GetValueOrDefault(b.Person)==personal,"Angebot weicht ab");
                    if(personal==null)continue;
                    var test=Reload(v);
                    decimal money=test.F.Money,budget=test.S.People[b.Person].Wallet;
                    Work(test,test.Ship(personal));
                    Check(test.Stock==3-units&&test.F.Money==money+personal.Price&&test.S.People[b.Person].Wallet==budget-personal.Price&&
                        test.Pantry(b.Person)==units,"Vergleich muss am Stand gelten");
                }
            }
        }
        Check(initial.SequenceEqual(ValleyStore.Encode(v)),"Angebotsvergleich bucht");
        Console.WriteLine("OK Angebotsvergleich · vier Haushalte, drei Mengen, Eigengebote und fünf Stückpreise, tatsächlicher Vollzug, offene Kasse, keine stillen Teilmengen");
        var first=bids.First();
        decimal wallet=v.S.People[first.Person].Wallet;
        var poor=Reload(v);
        foreach(var buyer in poor.Buyers)buyer.Wallet=0;
        Check(poor.StandOffer(id,"apple",1,1,false,.01m)==null,"Kaufkraft");
        Yes(v.Ship(deal!));v=Reload(v);Until(v,()=>!v.Busy);
        Check(v.Pantry(first.Person)==1&&v.S.People[first.Person].Wallet==wallet-target,"Beleg in der Speisekammer");
        Corrupt(v,w=>w.Ledger.Food[0]=w.Ledger.Food[0] with{N=2});
        Corrupt(v,w=>w.Ledger.Food[0]=w.Ledger.Food[0] with{Until=0});
        Yes(v.Finish());v=Reload(v);
        Check(v.Ledger.Used==1&&v.Pantry(first.Person)==0,"Verbrauch");
        var old=v.Bids(id,"apple",1,1,target).First(x=>x.Person==first.Person);
        Check(old.Fresh<first.Fresh,"Frische sinkt");
        var fish=Valley.Create(263);
        for(int i=0;i<3;i++)Supply(fish,"carp");
        Yes(fish.Finish());Send(fish,new(0,-1,3,Mask:4));
        Check(fish.Pantry(4)==3,"Drei Portionen");
        Yes(fish.Finish());fish=Reload(fish);
        Check(fish.Ledger is {Used:1,Discarded:2}&&fish.Pantry(4)==0,"Keine doppelte Verwertung");
        Console.WriteLine($"OK Kunden · Erstes Gebot {first.Limit:F2} EUR, eigener Preis {target:F2} EUR über bisheriger Grenze, persönliches Budget, Nachfrage, Verbrauch und zwei verdorbene Einkäufe");
    }
    static void WasteCycle(){
        var v=Valley.Create(263);
        Check(v.Bin==null&&!v.BinWork().Ok,"Kein kostenloser Start");
        Yes(v.InstallBin());
        Check(v.F.Money==12.10m&&!v.InstallBin().Ok&&!v.BinWork().Ok,"Einmalige Kosten");
        for(int i=0;i<5;i++)Supply(v,"berry");
        Supply(v,"egg");Supply(v,"carp");
        for(int d=0;d<8;d++)Yes(v.Finish());
        v=Reload(v);
        Check(v.Bin!.Waiting==5&&v.S.Spoiled==7,"Keine tierischen Rohstoffe");
        var dry=Reload(v);dry.S.Water.Can=dry.S.Water.Well=0;
        Check(!dry.BinWork().Ok&&dry.Bin!.Waiting==5,"Wasser fehlt");
        int supply=v.F.Items["compost"];
        var water=v.S.Water.Total;
        Yes(v.BinWork());Check(!v.BinWork().Ok,"Zweiter Ansatz");
        v=Reload(v);v.Cancel();
        Check(!v.Busy&&v.S.Water.Total==water&&v.Bin!.Waiting==5,"Abbruch");
        Yes(v.BinWork());Until(v,()=>v.Player.Jobs[0].Tool=="blend"&&v.Player.Work>0);v=Reload(v);
        Until(v,()=>!v.Busy);v=Reload(v);
        Check(v.Bin is {Running:true,Waiting:1}&&v.S.Water.Total-water==2&&!v.BinWork().Ok&&!v.RemoveBin().Ok,"Verarbeitung");
        Corrupt(v,w=>w.Bin!.Nights.Add(2));
        Corrupt(v,w=>w.Bin!.Batch.RemoveAt(0));
        Corrupt(v,w=>w.Bin!.Recovered++);
        for(int i=0;i<3;i++){Yes(v.Finish());v=Reload(v);}
        Check(v.Bin!.Ready&&v.F.Items["compost"]==supply,"Erst sieben");
        Yes(v.BinWork());v=Reload(v);Until(v,()=>!v.Busy);v=Reload(v);
        Check(v.Bin is {Running:false,Made:1,Waiting:1}&&v.F.Items["compost"]==supply+1&&!v.BinWork().Ok,"Einmalige Ausgabe");
        var pt=new Cell(0,0);
        Work(v,v.Order("hoe",pt));Work(v,v.Order("sow",pt,"radish"));Work(v,v.Order("feed",pt));
        Check(v.F.Items["compost"]==supply&&v.F.Find(v.At(pt)!.Id)!.Feed,"Rückführung ins Beet");
        Yes(v.RemoveBin());v=Reload(v);
        Check(v.Bin==null&&v.F.Money==12.10m,"Kein rückwirkender Ertrag");
        var full=Valley.Create(263);Yes(full.InstallBin());
        for(int i=0;i<20;i++)Supply(full,"berry");
        for(int i=0;i<3;i++)Yes(full.Finish());
        Check(Reload(full).Bin!.Waiting==16&&full.S.Spoiled==20,"Begrenzter Platz");
        var remote=Valley.Create(263);remote.F.Money=400;Yes(remote.InstallBin());int shelf=Build(remote,new(4,3));
        Supply(remote,"berry");Send(remote,new(0,shelf,1));Yes(remote.ConfigureCold(shelf,0,0));
        for(int i=0;i<3;i++)Yes(remote.Finish());
        Check(Reload(remote).Bin!.Waiting==0&&remote.S.Spoiled==1,"Kein Transport aus dem Schuppen");
        Console.WriteLine("OK Reststoffe · Zukauf, 5 pflanzliche und 2 andere Verluste, keine Fernabholung, Abbruch, 2 l, drei Nächte, Sieben, Düngen, Kapazität und Rückbau");
    }

    static void Templates(){
        var v=Valley.Create(263);
        var proposal=new Shipment(0,Valley.Village,6,Mask:9);
        Check(!v.SaveRoute(proposal with{Lot=3},2).Ok&&!v.SaveRoute(proposal with{Mask=0},0).Ok,"Ungültiger Plan");
        Yes(v.SaveRoute(proposal,2));
        int id=v.RouteBook.Single().Id;
        Check(!v.SaveRoute(proposal,2).Ok&&v.F.Money==32&&v.Trip==null,"Keine Doppelanlage");
        Yes(v.Finish());Yes(v.Finish());v=Reload(v);
        Check(v.DueRoutes==1&&v.Trip==null&&v.F.Money==32,"Keine Automatik");
        Supply(v,"apple",6);
        var plan=v.PlanFreight(proposal);
        Check(plan.Lines.DistinctBy(l=>l.Person).Count()==2,"Zwei Stopps");
        Check(!v.SendPlan(id,plan with{Options=proposal with{Limit=3}}).Ok,"Falsche Vorlage");
        Yes(v.SendPlan(id,plan));
        Check(!v.ForgetRoute(id).Ok&&!v.SaveRoute(proposal,3).Ok&&v.DueRoutes==0,"Vorlage gesperrt");
        Corrupt(v,w=>w.Trip!.Sheet=92343);
        Until(v,()=>v.Ledger.Sales>0);v=Reload(v);
        v.Cancel();Until(v,()=>!v.Busy);v=Reload(v);
        Check(v.DueRoutes==1&&v.RouteBook.Single().Completed==0&&v.RouteBook.Single().Revenue==v.Ledger.Turnover,"Teilfahrt bleibt fällig");
        Yes(v.Finish());var next=v.PlanFreight(proposal);Work(v,v.SendPlan(id,next));
        v=Reload(v);
        var r=v.RouteBook.Single();
        Check(v.DueRoutes==0&&r.Units==6&&r.Revenue==v.Ledger.Turnover&&r.Completed==1&&r.Next==v.F.Day+2,"Nächster Termin");
        Yes(v.SaveRoute(proposal,0));Check(v.RouteBook.Count==1&&v.RouteBook.Single().Revenue==r.Revenue,"Intervallwechsel");
        Yes(v.ForgetRoute(id));v=Reload(v);
        Check(v.RouteBook.Count==0&&v.Ledger.Sales==6,"Belege behalten");
        v.F.Money=400;int depot=Build(v,new(4,3));
        var move=new Shipment(0,depot,3);
        Yes(v.SaveRoute(move,1));Supply(v,"apple",3);
        var switched=move with{Mask=0,Fastest=false};
        var saved=v.RouteBook.Single();
        Check(v.FindRoute(switched)==saved&&!v.SaveRoute(switched,1).Ok&&v.RouteBook.Count==1,"Verdeckter Haushaltsfilter");
        var specific=move with{Lot=v.S.Lots.Single().Id};
        Check(v.FindRoute(specific)==null&&!v.SendPlan(saved.Id,v.PlanFreight(specific)).Ok,"Chargenwahl nicht als Vorlage buchen");
        Work(v,v.SendPlan(saved.Id,v.PlanFreight(switched)));
        Check(Reload(v).RouteBook.Single().Units==3,"Umlagerung");
        Send(v,new(depot,0,3));Yes(v.StripCold(depot));Yes(v.Dismantle(depot));v=Reload(v);
        Check(v.PlanObstacle(move)!=""&&!v.PlanFreight(move).CanStart&&v.Stock==3,"Abgerissener Standort");
        Console.WriteLine("OK Vorlagen · leer planen, erinnern, zwei Haushalte, Teilabbruch, Geld und Menge, Wiederholung, Löschung und abgerissener Kühlort");
    }

    public static void Years(int years){
        if(years is <1 or >100)throw new ArgumentOutOfRangeException(nameof(years));
        foreach(string mode in new[]{"Markt","Haustür","Kühlzelle","Solardach","Mira"}){
            var v=Valley.Create(263);v.F.Money=500;Yes(v.Upgrade());
            bool cold=mode is "Kühlzelle" or "Solardach" or "Mira";
            int id=cold?Build(v,new(4,3),mode!="Kühlzelle"):0;
            decimal opening=v.F.Money;
            int supplied=0,trips=0;double metres=0;var timer=Stopwatch.StartNew();
            for(int d=0;d<56*years;d++){
                if(d%7==0){
                    Supply(v,"apple",3,"sort.discovery");Supply(v,"egg");Supply(v,"egg");Supply(v,"carp");Supply(v,"tench");supplied+=7;
                    if(cold)Send(v,new(0,id,7));
                }
                if(d%7>=2&&v.Stock>0){
                    if(mode=="Markt"){
                        foreach(var lot in v.S.Lots.ToArray()){
                            var sale=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N);
                            if(sale==null)continue;
                            Work(v,v.Ship(sale));trips++;metres+=sale.Metres;
                        }
                    }else{
                        if(mode=="Mira")Yes(v.Hire());
                        var batch=v.PlanFreight(new(id,-1,14,mode=="Mira"));
                        if(batch.CanStart){Work(v,v.Send(batch));trips++;metres+=batch.Metres;}
                    }
                }
                Yes(v.Finish());
                Check(v.Stock+v.S.Spoiled+v.Ledger.Sales==supplied&&
                    v.F.Money==opening+v.Ledger.Turnover-v.Ledger.Paid-(mode=="Mira"?18*trips:0),"Langzeitbilanz "+mode+" "+d);
                if(d%56==55)v=Reload(v);
            }
            var p=v.Ledger;
            Console.WriteLine(JsonSerializer.Serialize(new{mode,years,supplied,trips,metres=Math.Round(metres,1),p.Sales,p.Lost,p.Turnover,p.Energy,p.SelfUsed,p.Paid,opening,closing=v.F.Money,stock=v.Stock,bytes=ValleyStore.Encode(v).Length,elapsed=timer.ElapsedMilliseconds}));
        }
    }
}
