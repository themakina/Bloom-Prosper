using Tal;
using Bloom;
static class HallTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Markthalle · "+detail);}
    static void Accept(Result r)=>Check(r.Ok,r.Message);
    static void Wait(Valley v,Func<bool> until){
        for(int i=0;i<20000&&!until();i++)v.Advance(.1);
        Check(until(),"Auftrag hängt · "+v.Message);
    }
    static void Drain(Valley v)=>Wait(v,()=>!v.Busy&&v.Player.Next==null);
    static void Walk(Valley v,Cell goal){
        Accept(v.Order("walk",goal));Drain(v);
        Check(v.Player.At==goal,"Ziel verfehlt");
    }
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Invalid(Valley v,Action<Valley> corrupt){
        var copy=Reload(v);corrupt(copy);
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}
        throw new Exception("ungültiger Einkauf akzeptiert");
    }
    static void Extend()
    {
        var more=Enumerable.Range(0,372).Select(i=>new SupplyItem($"001.{i:D4}","Zusatz",i%3==0?SupplyKind.Kräuter:SupplyKind.Saatgut,1,1,5,1,"Test"));
        for(int turn=0;turn<4;turn++){
            var old=new MarketHall(turn);
            var next=new MarketHall(turn,more.Concat(Valley.RangeGoods.Values.Reverse()));
            Check(old.Bays.All(b=>next.Bay(b.Product)==b),"bestehende Regale verschoben");
            Check(next.Bays.Count==372+old.Bays.Count&&next.LimitZ<old.LimitZ,"Anbau fehlt");
            var ground=new WayMap([],[]){Extension=next};
            Check(ground.Connected(next.Door,next.Bays.Select(b=>b.Access)),"neuer Gang versperrt");
            Check(next.Bays.All(b=>next.Indoors(b.Shelf)&&!next.Free(b.Shelf)&&next.At(next.Index(b.Access))==b.Access),"Regalindex");
            Check(ground.Find(next.Checkout,next.Bays.Last().Access) is {Count:>44},"fehlende Route");
        }
        Console.WriteLine($"OK ANBAU · {Valley.RangeGoods.Count} feste Regalorte und 372 zusätzliche Produkte in vier Drehungen");
    }
    public static void Run(){
        Extend();
        MaterialChecks();
        Lessons();
        SeedPlans();
        MarketTours();
        ResumePurchase();
        SeasonalRange();
        VillageShoppers();
        TillQueue();
        VillageDays();
        Deliveries();
        Offers();
        Preorders();
        Returns();
        MixedBasket();
        FullAssortment();
        var reference=Valley.Create(83);
        var original=ValleyStore.Encode(reference);
        var topics=reference.Possibilities().ToDictionary(o=>o.Key);
        Check(Explanation.All.Keys.ToHashSet().SetEquals(topics.Keys)&&
            Valley.Courses.Values.SelectMany(c=>c.Steps).All(x=>topics.ContainsKey(x.Topic)),"Anleitungen und Ziele");
        foreach(var term in Glossary.Terms)
            Check(topics.ContainsKey(term.Topic)&&topics.ContainsKey(term.Related)&&Glossary.Search(term.Name,term.Topic).First()==term,"Wortverweis "+term.Name);
        Check(Glossary.Search("Leitfaehigket","basics").First().Name=="Leitfähigkeit EC"&&
            Glossary.Search("Kassenzettel","sow").Any(t=>t.Topic=="receipt")&&Glossary.Search("zzzzzzzz","sale").Length==0,"Synonyme und Tippfehler");
        foreach(var term in Glossary.Terms){
            var keywords=DiscoverySearch.Normalize(Glossary.Keywords(term.Topic));
            foreach(string text in term.Aliases.Split(' ',StringSplitOptions.RemoveEmptyEntries).Append(term.Name)){
                Check(Glossary.Search(text,term.Topic).Contains(term)&&
                    DiscoverySearch.Rank("",keywords,DiscoverySearch.Prepare(text))>=0,"Suchbegriff "+text);
                if(text.Length<6||!text.All(char.IsLetter))continue;
                string typo=text.Remove(text.Length/2,1);
                Check(Glossary.Search(typo,term.Topic).Contains(term)&&
                    DiscoverySearch.Rank("",keywords,DiscoverySearch.Prepare(typo))>=0,"Auslassung "+text+" / "+typo);
            }
        }
        Check(DiscoverySearch.Rank("prozent","prozent",DiscoverySearch.Prepare("pront"))<0&&
            DiscoverySearch.Rank("gemuse prozent","gemuse prozent",DiscoverySearch.Prepare("Gemuese Proent"))>=0,"Echte und zufällige Umlaute trennen");
        Check(ValleyStore.Encode(reference).SequenceEqual(original),"Nachlesen verändert die Welt");
        Console.WriteLine($"OK BEGRIFFE · {Glossary.Terms.Count} Einträge, jeweils zwei gültige Ziele, Namenssuche, Synonym, Tippfehler und leere Trefferliste");
        reference.ConfigureGuide(reference.HelpState with{Level=HelpLevel.Experte,Prompt=false,Tips=false,Pinned="stock"});
        reference.StudyTopic("garden");reference.StudyTopic("stock",true);
        reference.StudyCourse("first");Check(!reference.CheckLesson(),"Beet vorgetäuscht");
        Accept(reference.Order("hoe",new(0,0)));Drain(reference);Check(reference.CheckLesson(),"Beetfortschritt");
        reference.StudyCourse("");reference=Reload(reference);
        Check(reference.HelpState is {Level:HelpLevel.Experte,Prompt:false,Tips:false,Pinned:"stock",Course:""}&&
            reference.HelpState.Read.SequenceEqual(["garden"])&&reference.HelpState.Stars.SequenceEqual(["stock"]),"Profil");
        reference.StudyCourse("first");
        Check(reference.Lesson?.Topic=="sow"&&!reference.CheckLesson(),"Wiederaufnahme");
        reference.StudyCourse("first",true);Check(reference.Lesson?.Topic=="garden","Lektion neu starten");
        Invalid(reference,w=>w.S.Guide!.Help!.Steps["first"]=99);
        Invalid(reference,w=>w.S.Guide!.Help!.Read.Add("unbekannt"));
        Console.WriteLine($"OK WEGWEISER · {topics.Count} Anleitungen und Ziele · {Valley.Courses.Count} Kurse · Profil, Pause, Neustart und ungültiger Fortschritt");
        HashSet<int> rotations=[];
        for(uint seed=1;seed<=200&&rotations.Count<4;seed++){
            var v=Valley.Create(seed);var h=v.Hall;
            if(!rotations.Add(h.Turn))continue;
            Check(v.Map.Find(v.Home.Door,h.Dock)!=null&&v.Map.Find(v.Home.Door,h.Checkout)!=null&&
                  !v.Map.Free(h.Counter)&&!v.Map.Free(h.World(43,0))&&!v.Map.Free(h.World(52,7))&&
                  !v.Map.Edge(h.World(42,0),h.World(43,1)),"Wände oder Diagonale");
            foreach(var p in Valley.RangeGoods.Keys){
                var bay=h.Bay(p);var route=v.Map.Find(v.Home.Door,bay.Access);
                Check(!v.Map.Free(bay.Shelf)&&route!=null&&route.Any(c=>h.Local(c) is {X:43,Z:1 or 2})&&
                    route.All(v.Map.Free)&&route.Zip(route.Skip(1),v.Map.Edge).All(e=>e),"Weg zum Regal "+p);
            }
            v.StudyCourse("shop");
            void Step(int n)=>Check(v.CheckLesson()&&v.HelpState.Steps["shop"]==n,"Lernschritt "+n);
            Check(!v.TakeCart(CartSize.Handkorb).Ok&&!v.FetchItem("pea",1).Ok,"Fernzugriff");
            Accept(v.Order("walk",h.Service));Wait(v,()=>v.Player.At==h.Door||h.Indoors(v.Player.At));v=Reload(v);Drain(v);
            Step(1);Accept(v.TakeCart(CartSize.Handkorb));Step(2);Check(!v.FetchItem("compost",3).Ok,"Handkorb überladen");
            Accept(v.FetchItem("pea",2));v.Advance(.2);v.Cancel();Drain(v);
            Check(!v.CheckLesson()&&v.InCart("pea")==0&&v.OnShelf("pea")==24,"abgebrochener Zugriff");
            Accept(v.FetchItem("pea",2));Wait(v,()=>v.Player.Work>0);v=Reload(v);Drain(v);
            Check(v.Player.At==h.Bay("pea").Access&&v.InCart("pea")==2&&v.OnShelf("pea")==22&&
                  v.InStore("pea")==0&&v.F.Money==32&&v.QuoteBasket([new("pea",23)]).Block!="","Reservierung");
            Accept(v.FetchItem("pea",1,true));Drain(v);Accept(v.FetchItem("compost",1));Drain(v);
            Step(3);v=Reload(v);var q=v.TillQuote();
            Check(q.Cost==13.50m&&q.Grams==3235&&q.Millilitres==5105&&!v.PayAtTill(q).Ok&&!v.Checkout(q).Ok,"Kassenort");
            Invalid(v,w=>w.Cart!.Lines.Add(new("pea",1)));
            Invalid(v,w=>w.Cart!.Lines[1]=new("compost",4));
            Walk(v,h.Checkout);Check(!v.PayAtTill(q with{Cost=.01m}).Ok,"Preisschutz");
            Accept(v.PayAtTill(q));Check(!v.PayAtTill(q).Ok&&v.Cart==null&&v.F.Money==18.50m&&
                v.InStore("compost")==0&&v.OnShelf("pea")==23&&v.S.Retail!.LastSlip!.Lines.Length==2,"Kassenbeleg");
            Step(4);v=Reload(v);Accept(v.CollectGoods());
            Wait(v,()=>v.Player.Work>0);v=Reload(v);
            Check(v.Player.At==h.Dock&&v.InStore("pea")==0,"Verladezone");v.Cancel();Drain(v);v=Reload(v);
            Accept(v.CollectGoods());Wait(v,()=>v.PendingPurchase?.OnBoard>0);v=Reload(v);
            Step(5);Check(v.InStore("pea")==0&&v.InStore("compost")==0&&v.PendingPurchase!.OnBoard==2,"Transport");
            Wait(v,()=>v.Player.At==v.Home.Door&&v.Player.Work>0);v=Reload(v);Drain(v);
            Step(6);Check(v.Lesson==null&&v.F.Money==18.50m&&v.InStore("pea")==1&&v.InStore("compost")==1&&v.PendingPurchase==null,"Einlagerung");
            Accept(v.Order("hoe",new(0,0)));Drain(v);Accept(v.Order("sow",new(0,0),"pea",-2));Drain(v);
            Accept(v.Order("feed",new(0,0)));Drain(v);v=Reload(v);
            Check(v.F.Tiles.Single() is {Crop:"pea",Feed:true}&&v.InStore("pea")==0&&v.InStore("compost")==0,"Verwendung");
        }
        Check(rotations.Count==4,"Dorfvarianten");
        Console.WriteLine($"OK MARKTHALLE · 4 Ausrichtungen × {Valley.RangeGoods.Count} Regale · Hof, Schiebetür, Korb, Rückgabe, 13,50 €, Rampe, Entladung, Saat und Kompost");
        var paid=Valley.Create(37);var work=new TaskOrder("hoe",new(0,0));double rate=paid.Rate(paid.Player,work);
        Accept(paid.Checkout(paid.QuoteBasket([new("werk.spaten",1)])));var order=paid.PendingPurchase!;
        Accept(paid.BookCourier(order,0));paid.Cancel(true);paid=Reload(paid);
        Check(!paid.BookCourier(order,0).Ok&&paid.F.Money==7m&&paid.WorkTool(work)==null,"Expressweg");
        Wait(paid,()=>paid.PendingPurchase?.OnBoard>0);paid=Reload(paid);Drain(paid);paid=Reload(paid);
        Check(paid.WorkTool(work)?.Id=="werk.spaten"&&paid.InStore("werk.spaten")==1&&paid.F.Money==7m&&
            paid.Rate(paid.Player,work)>rate&&paid.Rate(paid.Helper,work)==1,"Werkzeugfreigabe");
        Accept(paid.Finish());Check(!paid.Checkout(paid.QuoteBasket([new("werk.spaten",1)])).Ok,"Keine unnötige Zweitausstattung");
        Console.WriteLine("OK EINZELFAHRT · Spaten 21,50 € + 3,50 € Zustellung, 7 € Rest, Werkzeug erst nach Entladung");
        GardenCentre();
        foreach(var kind in new[]{"stand","shed","glass","coop","kitchen","pump"})Make(kind);
        Console.WriteLine("OK EIGENBAU · 6 Gebäudetypen · Material, Storno, Umlagern, Teilmontage, Demontage und Inbetriebnahme");
    }
    static void GardenCentre(){
        var v=Valley.Create(263);v.F.Money=5000;
        var pots=Valley.Pots.Keys.Order().ToArray();
        int start=v.F.Seeds["pea"];
        int capacity=v.Capacity;
        var list=pots.Select(key=>new BasketLine(key,1)).Append(new("bulk.pea",1)).Append(new("sort.discovery",1)).ToArray();
        var ticket=v.QuoteBasket(list);
        var estimate=v.EstimateHaul(ticket,false);
        Check(estimate.Block==""&&estimate.Loads.Sum(l=>l.Units)==list.Length&&estimate.Loads.All(l=>l.Grams<=7000&&l.Millilitres<=10000),"Großbestellung");
        Accept(v.Checkout(ticket));
        var tree=new Site(0,"apple",new(2,3),0,0){Cultivar="sort.discovery"};
        Check(!v.BuildSite(tree).Ok,"Baum noch im Markt");
        Accept(v.CollectGoods());
        for(int i=0;i<5000&&v.Busy;i++){v.Advance(1);if(i%173==0)v=Reload(v);}
        Check(!v.Busy&&v.PendingPurchase==null&&v.Capacity==capacity&&v.F.Seeds["pea"]==start+6&&pots.All(k=>v.InStore(k)==1),"Verfügbarkeit");
        decimal money=v.F.Money;
        Accept(v.BuildSite(tree));Drain(v);v=Reload(v);
        Check(v.F.Money==money&&v.InStore("sort.discovery")==0&&v.S.Trees.Count==1,"Jungbaum nicht doppelt bezahlen");
        foreach(var key in pots){
            var kit=new Site(0,"pot",new(0,0),0,0){Display=key};
            Accept(v.BuildSite(kit));int id=v.At(kit.At)!.Id;
            Check(v.InStore(key)==0&&!v.BuildSite(kit with{At=new(1,0)}).Ok,"Kübel doppelt");
            if(key=="FL-114"){
                v=Reload(v);Invalid(v,w=>w.S.Sites[w.S.Sites.FindIndex(b=>b.Id==id)]=kit with{Id=id,Display="FL-001"});
                Accept(v.BuildSite(kit with{At=new(1,0)},id));v=Reload(v);
            }
            Accept(v.Dismantle(id));Check(v.InStore(key)==1&&v.F.Money==money,"Kübel rücklagern");
        }
        v=Reload(v);Check(v.InStore("sort.discovery")==0&&v.F.Money==money,"Saldo");
        Console.WriteLine($"OK GARTENCENTER · {v.Hall.Bays.Count} Artikel, {pots.Length} Topfpflanzen aufgestellt und eingelagert, Saatpack, Discovery · {estimate.Loads.Length} Handtransporte");
    }
    static void Lessons(){
        var v=Valley.Create(263);
        foreach(string key in Valley.Courses.Keys){
            v.StudyCourse(key,true);
            Check(v.Lesson==Valley.Courses[key].Steps[0],"falscher Einstieg "+key);
            Check(v.SkipLesson(),"Schritt überspringen");
            v.StudyCourse("");v=Reload(v);v.StudyCourse(key);
            Check(v.HelpState.Progress(key).Skipped==1&&v.HelpState.Steps[key]==1,"übersprungen als Erfolg");
            v.StudyCourse(key,true);
            Check(v.HelpState.Progress(key).Skipped==0&&v.HelpState.Steps[key]==0,"kein Neustart");
        }
        Invalid(v,w=>w.S.Guide!.Help!.Records!["first"]=new(Skipped:7));
        Invalid(v,w=>w.S.Guide!.Help!.Records!["first"]=new(Recorded:true));
        Invalid(v,w=>w.S.Guide!.Help!.Records!["unknown"]=new());
        v.StudyCourse("finance");decimal initial=v.F.Money;
        Check(!v.VisitGuideView("night")&&!v.VisitGuideView("water_sample")&&v.VisitGuideView("rules")&&
            v.VisitGuideView("instalments")&&v.VisitGuideView("night")&&v.Lesson==null&&v.Bank.Loan==null&&v.F.Money==initial,"Hofkasse im Lernweg");
        v.StudyCourse("water");
        Accept(v.StartWaterBook());Check(v.CheckLesson()&&!v.CheckLesson(),"Probe vorgetäuscht");
        Accept(v.ProbeWater(WaterOrigin.Well,false));v.Cancel();Drain(v);
        Check(!v.CheckLesson(),"Abbruch zählt als Probe");
        Accept(v.ProbeWater(WaterOrigin.Well,false));Drain(v);v=Reload(v);
        Check(v.CheckLesson()&&v.Lesson==null&&v.F.Money==initial-.35m,"Probenergebnis verloren");
        v.StudyCourse("water",true);Check(v.CheckLesson()&&!v.CheckLesson(),"alte Probe zählt erneut");
        v.F.Stats["revenue"]=10;v.StudyCourse("sale",true);Check(v.SkipLesson()&&!v.CheckLesson(),"alter Umsatz zählt erneut");
        v.F.Stats["revenue"]+=.01m;Check(v.CheckLesson()&&v.Lesson==null,"neuer Umsatz ignoriert");
        Console.WriteLine("OK LERNFORTSCHRITT · alle Kurse, markierte Lücken, Wiederaufnahme, ungültige Daten, alter Umsatz und Wasserprobe mit Abbruch");
    }
    static void SeedPlans(){
        var v=Valley.Create(263);
        var original=ValleyStore.Encode(v);
        var crops=Valley.RangeGoods.Values.Where(p=>p.Kind==SupplyKind.Saatgut).ToList();
        int n=0;
        foreach(var crop in crops){
            string key=crop.Key;
            string pack="bulk."+key;
            decimal unit=v.ShelfPrice(key,1);
            // Reference enumerates every possible combination independently of the planner.
            var options=(from a in Enumerable.Range(0,v.OnShelf(key)+1)
                         from b in Enumerable.Range(0,v.OnShelf(pack)+1)
                         let price=decimal.Round(unit*a*(a>=10?.90m:a>=5?.95m:1m),2,MidpointRounding.AwayFromZero)
                                  +b*decimal.Round(unit*6*.95m,2,MidpointRounding.AwayFromZero)
                         select (units:a+6*b,bags:a+b,price)).ToArray();
            foreach(int density in new[]{-2,-1,0,1})
                foreach(int plots in new[]{1,3,5,6,9,10,12,17,24,29,60,74}){
                    var d=v.PlanSeed(key,density,plots);
                    int need=Math.Max(0,plots*(density==1?2:1)-v.FreeSeed(key));
                    var best=options.Where(o=>o.units<=need).OrderByDescending(o=>o.units).ThenBy(o=>o.price).ThenBy(o=>o.bags).First();
                    Check(d.Missing==need&&d.Uncovered==need-best.units&&d.Price==best.price&&d.Target.Sum(l=>l.Units)==best.bags&&
                        d.Target.Sum(l=>l.Units*(l.Key==key?1:6))==best.units,"Preisstufen und Gebinde "+key+" "+plots);
                    n++;
                }
        }
        Check(ValleyStore.Encode(v).SequenceEqual(original),"Berechnung veränderte Welt");
        v.F.Money=500;
        var list=new BasketLine[]{new("bulk.pea",2),new("pea",1)};
        Accept(v.Checkout(v.QuoteBasket(list)));
        Check(v.PlanSeed("pea",1,7) is {Ordered:13,Missing:1,Free:0},"bezahlte Packungen");
        Accept(v.CollectGoods());Wait(v,()=>v.PendingPurchase is {OnBoard:>0});v=Reload(v);
        Check(v.PlanSeed("pea",0,15) is {Ordered:13,Missing:2,Free:0},"Saat auf Tour");
        Drain(v);Accept(v.Order("hoe",new(0,0)));Drain(v);
        Check(v.PlanSeed("pea",0,15) is {Ordered:0,Missing:2,Free:13,OpenBeds:1},"Saat nach Entladung");
        Accept(v.Order("sow",new(0,0),"pea",1));
        Check(v.PlanSeed("pea",0,15) is {Free:11,OpenBeds:0,Missing:4},"doppelt verplante Saat");
        Drain(v);Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));Accept(v.FetchItem("pea",2));Drain(v);
        Check(v.PlanSeed("pea",0,15) is {Free:11,Basket:2,Missing:2} d2&&d2.Target.Single()==new BasketLine("pea",4),"Wageninhalt");
        Console.WriteLine($"OK SAATBEDARF · {n} Vergleiche · {crops.Count} Kulturen, 4 Pflanzmuster, Rabatte, Packungen, Fracht, Reservierung");
    }
    // BP-065.12 · Ornamental plants follow the planting season. Paid goods and the cart keep their packs.
    static Valley OnDate(int season,int date){
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=500;
        while(v.F.Season!=season||v.F.Date<date)Accept(v.Finish());
        return Reload(v);
    }
    static void SeasonalRange(){
        string herb=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Kräuter).Key;
        string shrub=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Sträucher).Key;
        Check(Valley.OfferSeasons(SupplyKind.Saatgut).Count==4&&Valley.OfferSeasons(SupplyKind.Bauteile).Count==4&&
              Valley.OfferSeasons(SupplyKind.Obstbäume).Count==4&&
              !Valley.OfferSeasons(SupplyKind.Kräuter).Contains(3)&&!Valley.OfferSeasons(SupplyKind.Gehölze).Contains(1)&&
              Enumerable.Range(0,4).All(season=>Valley.Pots.Values.Any(p=>Valley.OfferSeasons(p.Section).Contains(season))),"Sortimentsplan");
        var v=OnDate(1,1);
        string summer=v.SeasonBlock(shrub);
        Check(v.F.Season==1&&v.InSeason(herb)&&v.InSeason("sort.discovery")&&!v.InSeason(shrub)&&v.OnDisplay(shrub)==0&&
              summer.Contains("Sommer")&&summer.Contains("Herbst")&&v.QuoteBasket([new(shrub,1)]).Block==summer&&
              v.QuoteBasket([new("sort.discovery",1)]).Block=="","Sommersortiment mit Obstbaum");
        v=OnDate(2,7);
        Check(v.F.Season==2&&v.InSeason(herb)&&v.InSeason(shrub)&&v.OnDisplay(herb)==v.OnShelf(herb),"Herbstsortiment");
        var paid=v.QuoteBasket([new(herb,1),new("pea",1)]);
        Accept(v.Checkout(paid));Accept(v.Finish());v=Reload(v);
        string off=v.SeasonBlock(herb);
        Check(v.F.Season==3&&!v.InSeason(herb)&&v.InSeason(shrub)&&v.InSeason("sort.discovery")&&v.InSeason("pea")&&
              v.OnDisplay(herb)==0&&v.OnShelf(herb)>0&&off.Contains("Winter")&&off.Contains("Frühling")&&
              v.QuoteBasket([new(herb,1)]).Block!=""&&v.PendingPurchase!.Lines.Any(l=>l.Key==herb),"Winter entzieht bezahlte Ware");
        Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.PendingPurchase==null&&v.InStore(herb)==1,"Bezahlte Topfpflanze geliefert");
        v=OnDate(2,7);
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Einkaufswagen));Accept(v.FetchItem(herb,1));Drain(v);
        Check(v.InCart(herb)==1,"Wagen im Herbst");
        Accept(v.Finish());v=Reload(v);
        var take=v.FetchItem(herb,1);
        Check(v.F.Season==3&&v.InCart(herb)==1&&!take.Ok&&take.Message==v.SeasonBlock(herb)&&
              v.TillQuote().Block==""&&v.QuoteBasket([new(herb,2)]).Block==v.SeasonBlock(herb),"Wageninhalt bleibt, Regal geschlossen");
        Accept(v.SaveBasket([new(herb,2),new("pea",1)]));
        var tour=v.PlanShopping(split:true);
        Check(tour.Gaps.Single() is {Reason:ShoppingBarrier.Season,Held:1,Selected:0,Open:1}&&tour.Picks.Single().Key=="pea","Rundgang ohne Saisonware");
        Walk(v,v.Hall.Checkout);Accept(v.PayAtTill(v.TillQuote()));
        Check(v.PendingPurchase!.Lines.Single() is {Units:1}&&v.PendingPurchase.Lines[0].Key==herb,"Wagen bezahlt");
        Console.WriteLine($"OK SAISONSORTIMENT · {Valley.RangeGoods[herb].Name} im Winter und {Valley.RangeGoods[shrub].Name} im Sommer nicht im Regal · Obstbäume ganzjährig · bezahlte Ware und Wageninhalt bleiben · Rundgang meldet den Saisongrund");
    }
    // BP-065.10 · Households walk to the rack themselves. Whoever gets there first takes the last pack.
    static bool Near(Agent a,Cell c,int cells)=>Math.Abs(a.At.X-c.X)+Math.Abs(a.At.Z-c.Z)<=cells;
    static (Valley v,int who,string key) LastPack(){
        var v=Valley.Create(263);v.F.Money=1000;
        var (who,wanted)=v.VillageVisit(0);
        Check(who>=2&&wanted.Length==1,"Dorfeinkauf geplant");
        string key=wanted[0];
        Accept(v.Checkout(v.QuoteBasket([new(key,v.OnShelf(key)-1)])));
        Accept(v.SaveBasket([new(key,1)]));
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Einkaufswagen));
        Check(v.F.Minutes<620&&v.OnShelf(key)==1&&v.VillageTakings==0&&v.HallGuests.Count==0,"letzter Posten vor dem Dorfeinkauf");
        return (v,who,key);
    }
    static void VillageShoppers(){
        var (v,who,key)=LastPack();
        var rack=v.Hall.Bay(key).Access;
        v.F.Minutes=629.5;
        Wait(v,()=>v.GuestOf(who)!=null);
        Check(v.Whereabouts(v.S.People[who])=="Zum Regal im Fachmarkt"&&v.OnShelf(key)==1&&v.ShopperFor(key)==v.S.People[who]&&
              v.ShopperFor("pea")==null,"Haushalt bricht zum Fachmarkt auf");
        // The household has almost reached the rack when the farm sends its own person.
        Wait(v,()=>Near(v.S.People[who],rack,3));
        Accept(v.FetchItem(key,1));
        Wait(v,()=>v.VillageHeld(key)==1);
        Check(!v.Busy&&v.Message.Contains("war zuerst am Regal")&&v.Message.Contains("endet hier")&&v.InCart(key)==0&&
              v.OnShelf(key)==0&&v.VillageBought(key)==0&&v.ShopperFor(key)==null,"Regalweg endet beim Dorfeinkauf");
        v=Reload(v);
        // The pack lies in the household's basket. It counts as sold only at the till.
        Invalid(v,x=>x.S.Retail!.Guests![0].Basket.Add("compost"));
        Invalid(v,x=>x.S.Retail!.Guests![0].Basket.Add(key));
        Invalid(v,x=>x.S.Retail!.Guests![0].Stop=3);
        Invalid(v,x=>x.S.Retail!.Guests![0].Who=1);
        Invalid(v,x=>x.S.Retail!.Guests!.Add(new(){Who=who,Wanted=[key]}));
        Invalid(v,x=>x.S.Retail!.Guests=[]);
        Invalid(v,x=>x.S.Retail!.Line=[]);
        Invalid(v,x=>x.S.Retail!.Line=[who==2?3:2]);
        Invalid(v,x=>x.S.Retail!.Line=[who,who]);
        var day=Reload(v);
        var called=Reload(v);
        Wait(v,()=>v.TillPlace(who)==0);
        var guest=v.S.People[who];
        decimal unit=v.ShelfPrice(key,1),wallet=guest.Wallet;
        Check(guest.At==v.Hall.Checkout&&v.Whereabouts(guest)=="An der Kasse"&&v.TillLine.Count==1&&v.VillageTakings==0,"Haushalt an der Kasse");
        v=Reload(v);guest=v.S.People[who];
        Invalid(v,x=>x.S.Retail!.Guests![0].Served=60);
        Wait(v,()=>v.VillageBought(key)==1);
        Check(guest.Wallet==wallet-unit&&v.VillageTakings==unit&&v.TillLine.Count==0&&v.GuestOf(who) is {Leaving:true}&&
              v.OnShelf(key)==0&&v.VillageHeld(key)==0&&v.Whereabouts(guest)=="Mit Einkauf heim"&&
              v.S.Retail!.Capital==240+v.S.Retail.Shelves.Values.Sum(s=>s.Income)+unit,"Haushalt bezahlt aus der eigenen Kasse");
        v=Reload(v);
        Invalid(v,x=>x.S.Retail!.Shelves[key].Village++);
        Invalid(v,x=>x.S.Retail!.Shelves[key].VillageIncome+=1);
        Invalid(v,x=>x.S.Retail!.Shelves["pea"]=new(){Village=1,VillageIncome=x.ShelfPrice("pea",1)});
        Wait(v,()=>v.GuestOf(who)==null);
        Check(v.Indoors(v.S.People[who])&&v.HallGuests.Count==0,"Haushalt mit Einkauf zu Hause");
        // Herbs come from the perennial nursery, which needs two days. One pack is ordered each night.
        Accept(v.Finish());v=Reload(v);
        Check(v.S.Retail!.Shelves[key].Restocked==0&&v.OnShelf(key)==0&&v.OnOrder(key)==1&&
              v.Outlook(key) is {Units:1,Snow:false,Gap:null} first&&first.Next==v.F.Day+1&&
              v.RestockNote(key)=="Nachschub morgen früh · 1 Stück.","Bestellung unterwegs");
        Accept(v.Finish());v=Reload(v);
        Check(v.S.Retail!.Shelves[key].Restocked==1&&v.OnShelf(key)==1&&v.OnOrder(key)==1,"Nachschub nach zwei Tagen");
        // The day ends while the pack is still in the basket. It is back on the rack in the morning.
        Drain(day);
        Check(day.VillageHeld(key)==1&&day.OnShelf(key)==0,"Packung im Korb am Abend");
        Accept(day.Finish());day=Reload(day);
        Check(day.HallGuests.Count==0&&day.TillLine.Count==0&&day.VillageBought(key)==0&&day.VillageHeld(key)==0&&
              day.OnShelf(key)==1+day.S.Retail!.Shelves[key].Restocked&&
              day.S.People[who].Jobs.Count==0,"Halle schließt mit dem Tag");
        // A handover at the farm comes first. The basket stays in the hall.
        var buyer=called.S.People[who];
        buyer.Jobs.Clear();buyer.Road.Clear();buyer.Jobs.Add(new("meet",buyer.At,called.Market.Id));
        called.Advance(.05);
        Check(called.GuestOf(who)==null&&called.VillageHeld(key)==0&&called.OnShelf(key)==1,"Übergabe am Hof geht vor");
        // Without a planned pick the market only reports that an item of the shopping list runs short.
        var (listed,_,_)=LastPack();
        listed.F.Minutes=629.5;
        Wait(listed,()=>listed.VillageHeld(key)==1);
        Check(listed.Message==$"{listed.S.People[who].Name} hat im Fachmarkt {Valley.RangeGoods[key].Name} genommen · noch 0 im Regal.","Hinweis zur Einkaufsliste");
        // Food comes first. Below the reserve nobody sets out for the garden centre, exactly at the limit they do.
        foreach(decimal spare in new[]{-.01m,0m}){
            var (thrift,_,_)=LastPack();
            thrift.S.People[who].Wallet=Valley.VillageReserve+unit+spare;
            thrift.F.Minutes=629.5;thrift.Advance(1);thrift=Reload(thrift);
            Check(thrift.F.Minutes>630&&(thrift.GuestOf(who)!=null)==(spare==0),"Rücklage der Haushalte");
        }
        // The farm is first at the rack. The household finds it empty and goes home without goods.
        var (w,_,same)=LastPack();
        Accept(w.FetchItem(same,1));Drain(w);
        Check(w.InCart(same)==1&&w.F.Minutes<630,"Spieler war zuerst am Regal");
        w.F.Minutes=629.5;
        Wait(w,()=>w.GuestOf(who) is {Leaving:true});
        w=Reload(w);
        Check(w.InCart(same)==1&&w.VillageBought(same)==0&&w.VillageHeld(same)==0&&w.OnShelf(same)==0&&w.TillLine.Count==0&&
              w.Whereabouts(w.S.People[who])=="Auf dem Heimweg","Wageninhalt geschützt");
        // Two racks on the round. The household takes one of the two wanted packs, the rest stays planned.
        var t=Valley.Create(263);t.F.Money=1000;
        Accept(t.SaveBasket([new(key,2),new("pea",1)]));
        Walk(t,t.Hall.Service);Accept(t.TakeCart(CartSize.Einkaufswagen));
        Check(t.OnShelf(key)==2&&t.F.Minutes<620,"zwei Packungen vor dem Dorfeinkauf");
        t.F.Minutes=629.5;
        Wait(t,()=>t.GuestOf(who)!=null&&Near(t.S.People[who],rack,2));
        var route=t.PlanShopping();
        Check(route.Block==""&&route.Picks.Length==2&&t.VillageHeld(key)==0,"Rundgang mit zwei Regalen");
        Accept(t.StartShopping(route));
        Wait(t,()=>t.VillageHeld(key)==1);
        Check(t.Player.Jobs.Count==2&&t.Player.Jobs[0].K=="pea"&&t.InCart(key)==0&&
              t.Message.Contains("geht ohne diesen Artikel weiter"),"Rundgang ohne den genommenen Artikel");
        t=Reload(t);Drain(t);t=Reload(t);
        Check(t.Player.At==t.Hall.Checkout&&t.InCart("pea")==1&&t.InCart(key)==0&&t.OnShelf(key)==1&&t.S.Retail!.List.Count==2,"Rundgang endet an der Kasse");
        Console.WriteLine($"OK DORFEINKAUF · {Valley.RangeGoods[key].Name} · Haushalt geht zum Regal, letzter Posten, Regalweg endet, Rundgang geht weiter, Wageninhalt geschützt, Kasse aus der Haushaltskasse, {Valley.VillageReserve:0} € Rücklage, Tagesende, Nachschub nach zwei Tagen");
    }
    // BP-065.11 · One till, one line. First come, first served. Whoever leaves gives up the place.
    static Valley WithGoods(){
        var v=Valley.Create(263);v.F.Money=1000;
        Accept(v.SaveBasket([new("pea",1)]));
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));Accept(v.FetchItem("pea",1));Drain(v);
        Check(v.InCart("pea")==1&&v.F.Minutes<620,"Ware vor dem Dorfeinkauf");
        return v;
    }
    static void TillQueue(){
        var hall=Valley.Create(263).Hall;
        var places=Enumerable.Range(0,MarketHall.TillPlaces+1).Select(hall.Queue).ToArray();
        Check(places[0]==hall.Checkout&&places.Distinct().Count()==places.Length&&places.All(hall.Indoors)&&
              places.All(p=>hall.Bays.All(b=>b.Access!=p&&b.Shelf!=p))&&
              places.Zip(places.Skip(1)).All(p=>Math.Abs(p.First.X-p.Second.X)+Math.Abs(p.First.Z-p.Second.Z)==1),"Stellplätze der Reihe");
        // The household stands at the till. The farm lines up behind it with goods.
        var q=WithGoods();
        var (who,wanted)=q.VillageVisit(0);string key=wanted[0],name=q.S.People[who].Name;
        Check(places.All(p=>q.Map.Free(p)),"Stellplätze begehbar");
        Walk(q,q.Hall.Queue(2));
        q.F.Minutes=629.5;
        Wait(q,()=>q.TillPlace(who)==0);
        q=Reload(q);
        Accept(q.Order("walk",q.Hall.Checkout));
        Wait(q,()=>q.TillPlace(0)==1);
        Check(q.Busy&&q.Player.At==q.Hall.Queue(1)&&q.Player.Next==null&&q.Message.Contains("Kasse besetzt")&&q.Message.Contains(name)&&
              !q.PayAtTill(q.TillQuote()).Ok&&q.VillageBought(key)==0,"Hof wartet hinter dem Haushalt");
        q=Reload(q);
        var leaves=Reload(q);
        Drain(q);
        Check(q.Player.At==q.Hall.Checkout&&q.VillageBought(key)==1&&q.TillPlace(0)==0&&q.TillLine.Count==1,"Hof rückt zur Kasse auf");
        q=Reload(q);
        Accept(q.PayAtTill(q.TillQuote()));q=Reload(q);
        Check(q.TillLine.Count==0&&q.PendingPurchase!=null&&q.Cart==null,"Hof bezahlt nach dem Haushalt");
        // Whoever leaves the line no longer queues. The goods stay in the basket.
        leaves.Cancel();
        Check(!leaves.Busy&&leaves.TillPlace(0)<0&&leaves.TillLine.Single()==who,"Platz sofort frei");
        leaves.Advance(.1);leaves=Reload(leaves);
        Check(!leaves.Busy&&leaves.TillPlace(0)<0&&leaves.TillLine.Single()==who&&leaves.InCart("pea")==1,"Hof verlässt die Reihe");
        // Even without goods the farm does not walk through the customer at the till. It waits behind and then stands free at the terminal.
        var e=Valley.Create(263);e.F.Money=1000;
        Accept(e.SaveBasket([new("pea",1)]));
        Walk(e,e.Hall.Queue(2));
        e.F.Minutes=629.5;
        Wait(e,()=>e.TillPlace(who)==0);
        Accept(e.Order("walk",e.Hall.Checkout));
        Wait(e,()=>e.TillPlace(0)==1);
        Check(e.Player.At==e.Hall.Queue(1)&&e.Cart==null&&e.VillageBought(key)==0,"Hof wartet ohne Ware");
        e=Reload(e);Drain(e);e.Advance(.1);e=Reload(e);
        Check(e.Player.At==e.Hall.Checkout&&e.VillageBought(key)==1&&e.TillLine.Count==0,"Hof steht nach dem Haushalt frei am Terminal");
        // Two households wait behind the farm. The farm steps aside and is third afterwards. First come, first served.
        var three=WithGoods();
        Walk(three,three.Hall.Checkout);three.Advance(.1);
        three.F.Minutes=629.5;
        Wait(three,()=>three.GuestOf(who)!=null);
        int other=who==2?3:2;
        three.S.Retail!.Guests!.Add(new(){Who=other,Slot=1,Wanted=["compost"]});
        var second=three.S.People[other];second.Jobs.Clear();second.Road.Clear();second.Rest=0;
        Wait(three,()=>three.TillLine.Count==3);
        var order=three.TillLine.ToArray();
        Check(order[0]==0&&three.S.People[order[1]].At==three.Hall.Queue(1)&&three.S.People[order[2]].At==three.Hall.Queue(2)&&
              three.Whereabouts(three.S.People[order[2]])=="In der Kassenschlange","zwei Haushalte hinter dem Hof");
        three=Reload(three);
        var aside=three.Hall.World(47,5);
        Check(three.Map.Free(aside)&&!three.TillCell(aside),"Platz neben der Reihe");
        Walk(three,aside);
        Check(three.TillPlace(0)<0&&three.TillLine.SequenceEqual(order.Skip(1)),"Reihe ohne den Hof");
        Accept(three.Order("walk",three.Hall.Checkout));
        Wait(three,()=>three.TillPlace(0)>=0);
        Check(three.TillPlace(0)==2&&three.Player.At==three.Hall.Queue(2)&&three.Message.Contains("2 Kunden sind vor dir"),"Hof ist der Dritte");
        three=Reload(three);
        Wait(three,()=>three.TillLine.Count==2);
        Check(three.GuestOf(order[1]) is {Leaving:true,Basket.Count:>0}&&three.GuestOf(order[2]) is {Paying:true}&&three.TillPlace(0)==1,"wer zuerst kam, bezahlt zuerst");
        three=Reload(three);Drain(three);three.Advance(.1);three=Reload(three);
        Check(three.Player.At==three.Hall.Checkout&&three.TillLine.Single()==0&&three.HallGuests.All(g=>g.Leaving)&&
              three.VillageBought(key)==1&&three.VillageBought("compost")==1&&three.InCart("pea")==1,"Hof rückt zweimal auf");
        // The farm stands at the till with goods and does not pay. The household lines up behind.
        var r=WithGoods();
        int shelf=r.OnShelf(key);
        Walk(r,r.Hall.Checkout);r.Advance(.1);
        Check(r.TillPlace(0)==0&&r.TillLine.Count==1,"Hof steht an der Kasse");
        r.F.Minutes=629.5;
        Wait(r,()=>r.TillPlace(who)==1);
        Check(r.S.People[who].At==r.Hall.Queue(1)&&r.Whereabouts(r.S.People[who])=="In der Kassenschlange"&&r.VillageHeld(key)==1,"Haushalt wartet hinter dem Hof");
        r=Reload(r);
        // When the farm walks off, the household moves up and pays.
        var next=Reload(r);
        Accept(next.Order("walk",next.Hall.Service));
        Wait(next,()=>next.VillageBought(key)==1);
        Check(next.TillPlace(0)<0&&next.InCart("pea")==1&&next.OnShelf(key)==shelf-1,"Nächster Kunde nach dem Abbruch");
        // When the farm stays undecided, the household gives up after a while. The pack is back on the rack.
        Wait(r,()=>r.GuestOf(who) is {Leaving:true});
        Check(r.VillageBought(key)==0&&r.VillageHeld(key)==0&&r.OnShelf(key)==shelf&&r.Message.Contains("wartet nicht länger")&&
              r.Message.Contains(name)&&r.TillPlace(0)==0&&r.TillLine.Count==1&&r.S.People[who].Wallet==Valley.Create(263).S.People[who].Wallet,"Haushalt gibt das Warten auf");
        r=Reload(r);
        Accept(r.PayAtTill(r.TillQuote()));
        // The farm lingers at the terminal after paying. The next household is served at the belt.
        Wait(r,()=>r.GuestOf(who)==null);
        var (later,list)=r.VillageVisit(1);
        Check(later>=2&&list.Length>0&&r.F.Minutes<950&&r.Player.At==r.Hall.Checkout&&r.Cart==null,"zweiter Dorfeinkauf geplant");
        r.F.Minutes=959.5;
        Wait(r,()=>r.TillPlace(later)==0||r.GuestOf(later) is {Leaving:true});
        Check(r.TillPlace(later)==0&&r.S.People[later].At==r.Hall.Queue(1)&&r.Player.At==r.Hall.Checkout&&
              r.Whereabouts(r.S.People[later])=="An der Kasse","Haushalt am Band neben dem Hof");
        r=Reload(r);
        Wait(r,()=>r.GuestOf(later) is {Leaving:true});
        Check(list.Sum(r.VillageBought)>=1&&r.TillLine.Count==0,"Haushalt am Band bedient");
        Console.WriteLine($"OK KASSENSCHLANGE · {name} und der Hof · Anstellen mit und ohne Ware, drei in der Reihe, Aufrücken, Abbruch ruft den Nächsten auf, Geduld endet nach {Valley.TillPatience:0} s, Bedienung am Band, jeder Zwischenstand geladen");
    }
    // Random lists and rounds around the household visits. Every state in between has to save.
    static void VillageDays(){
        // The sequence of chance decisions is chosen so that every case below occurs at least once.
        var random=new Random(298);
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=5000;
        int tours=0,overtaken=0,waits=0,lost=0,closed=0,snowed=0,scarce=0,cheaper=0;
        void Note(){
            if(v.Message.Contains("war zuerst am Regal"))overtaken++;
            else if(v.Message.Contains("Kasse besetzt"))waits++;
            else if(v.Message.Contains("wartet nicht länger"))lost++;
            else return;
            v.Say("");
        }
        void Run(int saves,Func<bool> more){
            for(int i=0;i<40000&&more();i++){
                v.Advance(.05+random.NextDouble()*.4);Note();
                if(random.Next(saves)==0)v=Reload(v);
            }
            Check(!more(),"Dorfalltag hängt · "+v.Message);
        }
        bool Moving()=>v.Busy||v.Player.Next!=null;
        const int days=28;
        for(int day=0;day<days;day++){
            int slot=day%Valley.VillageShoppingTimes.Length;
            var list=v.VillageVisit(slot).Wanted.Append("compost").Distinct()
                .Select(k=>new BasketLine(k,Math.Min(2,Valley.RangeGoods[k].Shelf))).ToList();
            Accept(v.SaveBasket(list));
            Walk(v,v.Hall.Service);
            if(v.Cart==null)Accept(v.TakeCart(CartSize.Plattformwagen));
            Check(v.F.Minutes<Valley.VillageShoppingTimes[slot]-3,"Rundgang zu spät");
            v.F.Minutes=Valley.VillageShoppingTimes[slot]-random.NextDouble()*3;
            // The household needs a while to reach the rack. The round starts at some point during that time.
            double lead=random.NextDouble()*40,idle=random.Next(3)==0?random.NextDouble()*45:random.NextDouble()*6;
            Run(6,()=>(lead-=.25)>0);
            var route=v.PlanShopping(split:true);
            if(route.Block==""){Accept(v.StartShopping(route));tours++;Run(5,Moving);}
            if(v.Cart!.Lines.Count>0){
                if(v.Player.At!=v.Hall.Checkout){Accept(v.Order("walk",v.Hall.Checkout));Run(5,Moving);}
                // Sometimes the farm stays undecided at the till.
                Run(6,()=>(idle-=.25)>0);
                // On offer days the till charges less than the list price.
                var bill=v.TillQuote();
                if(bill.Lines.Any(l=>l.Price<v.ListPrice(l.Key,l.Units)))cheaper++;
                Accept(v.PayAtTill(bill));v=Reload(v);
                Accept(v.CollectGoods());Run(40,Moving);
            }
            // On most days the household walks home in peace. Otherwise the hall closes with customers inside.
            if(random.Next(4)!=0)Run(9,()=>v.HallGuests.Count>0);
            else if(v.HallGuests.Count>0)closed++;
            Accept(v.Finish());v=Reload(v);
            Check(Valley.RangeGoods.Keys.All(k=>v.OnShelf(k)>=0)&&v.HallGuests.Count==0&&v.TillLine.Count==0,"Regal überzogen oder Halle nicht geschlossen");
            // Deliveries on the road: held back by snow or by the shortage of the season.
            if(v.F.Weather=="snow"&&v.OnTheRoad.Count>0)snowed++;
            if(v.ShortageOn(v.F.Day) is {} gap&&v.OnTheRoad.Any(load=>Valley.SupplierOf(load.Key)==gap.Supplier))scarce++;
        }
        int packs=Valley.RangeGoods.Keys.Sum(v.VillageBought);
        Check(tours>=days/2&&packs>=days/3&&overtaken>=1&&waits>=1&&lost>=1&&closed>=1&&snowed>=1&&scarce>=1&&cheaper>=1&&v.VillageTakings>0,
            $"Dorfalltag ohne Wettbewerb · {tours} Rundgänge · {packs} Käufe · {overtaken} überholt · {waits} angestellt · {lost} aufgegeben · {closed} geschlossen · {snowed} Schnee · {scarce} Engpass · {cheaper} Angebot");
        Console.WriteLine($"OK DORFALLTAG · {days} Tage · {tours} Rundgänge · {packs} Haushaltskäufe · {overtaken} überholte Regalwege · {waits}-mal angestellt · {lost}-mal gab ein Haushalt das Warten auf · {closed}-mal schloss die Halle mit Kundschaft · {snowed} Schneemorgen und {scarce} Engpassmorgen mit Ware unterwegs · {cheaper} Einkäufe zum Angebotspreis · jeder Zwischenstand gültig");
    }
    // BP-065.03 · Every supplier needs its own time. Snow and a shortage hold deliveries back.
    static void Deliveries(){
        string[] busy=["saat","stauden","bau","glas","baumschule","land"];
        foreach(int length in new[]{7,14,28}){
            var probe=Valley.Create(263);probe.F.Options.Length=length;
            Check(probe.ShortageOfSeason(0)==null&&probe.ShortageAhead==null&&probe.ShortageOn(probe.F.Day+3)==null,"erste Jahreszeit ohne Engpass");
            HashSet<string> seen=[];
            for(int quarter=1;quarter<=80;quarter++){
                var gap=probe.ShortageOfSeason(quarter)!;
                int first=probe.F.Day-probe.F.Calendar+quarter*length;
                Check(gap.Supplier.Rush==quarter%4&&gap.From>=first+2&&gap.Until==gap.From+Valley.ShortageDays(length)-1&&
                      gap.Until<=first+length-2&&gap.Until-gap.From+1<=Valley.MaxSupplyDelay,"Engpass in der Hochsaison "+quarter);
                Check(Enumerable.Range(gap.From,gap.Until-gap.From+1).All(day=>probe.ShortageOn(day)==gap)&&
                      probe.ShortageOn(gap.From-1)==null&&probe.ShortageOn(gap.Until+1)==null,"Grenzen des Engpasses "+quarter);
                seen.Add(gap.Supplier.Key);
            }
            Check(seen.SetEquals(busy),"jeder Lieferant mit Hochsaison");
        }
        var v=Valley.Create(263);v.F.Money=2000;
        Accept(v.Build("kitchen",new(0,4)));
        string jar=Valley.Library.Recipes["apfelmus"].Pack;
        string herb=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Kräuter).Key;
        string tree=Valley.Library.Varieties.Keys.First();
        string[] wares=["pea","compost",jar,"lamp",herb,tree];
        Check(wares.Select(key=>Valley.SupplierOf(key).Days).SequenceEqual([1,1,2,2,2,3])&&Valley.Suppliers.Length==7&&
              Valley.Suppliers.SelectMany(s=>s.Kinds).Order().SequenceEqual(Enum.GetValues<SupplyKind>().Order()),"jede Abteilung hat genau einen Lieferanten");
        Check(v.SupplyNews()==null&&v.OnTheRoad.Count==0&&wares.All(key=>v.RestockNote(key)==""&&v.Outlook(key).Next==0)&&
              v.SupplyBoard().Count()==7&&v.SupplyBoard().All(r=>r is {OnOrder:0,Next:0,Gap:null,Snow:false}),"voller Markt ohne Bestellung");
        Accept(v.Checkout(v.QuoteBasket(wares.Select(key=>new BasketLine(key,key==tree?3:1)))));
        int day=v.F.Day;
        decimal Wholesale(string key)=>Euro.Round(v.ListPrice(key,1)*.65m);
        decimal income=v.S.Retail!.Shelves.Values.Sum(s=>s.Income);
        Check(v.S.Retail.Capital==240+income&&v.OnTheRoad.Count==0&&
              v.RestockNote("pea")=="Nachschub morgen früh · 1 Stück."&&v.RestockNote(jar)=="Nachschub übermorgen · 1 Stück."&&
              v.RestockNote(tree)=="Nachschub in 3 Tagen · 1 Stück."&&v.Outlook(tree) is {OnOrder:0,Units:1} ahead&&ahead.Next==day+3&&
              v.QuoteBasket([new("pea",24)]).Block=="Erst die bezahlte Bestellung abholen."&&
              v.SupplyBoard().Single(r=>r.Supplier.Key=="baumschule") is {OnOrder:0,Status:"liefert in 3 Tagen"} nursery&&nursery.Next==day+3,"Ausblick am Tag des Kaufs");
        var start=ValleyStore.Encode(v);
        // Seed and compost are back the next morning. Jars, lamp and herb take two days, a tree three.
        Accept(v.Finish());v=Reload(v);
        Check(v.F.Day==day+1&&v.OnShelf("pea")==24&&v.OnShelf("compost")==16&&v.OnShelf(jar)==23&&v.OnShelf("lamp")==11&&v.OnShelf(herb)==1&&v.OnShelf(tree)==1&&
              v.S.Retail!.Capital==240+income-Wholesale("pea")-Wholesale("compost")&&
              v.OnTheRoad.Select(s=>(s.Key,s.Units,s.Due)).SequenceEqual(new[]{jar,"lamp",herb}.Order(StringComparer.Ordinal).Select(key=>(key,1,day+2)).Append((tree,1,day+3)))&&
              v.RestockNote(jar)=="Nachschub morgen früh · 1 Stück."&&v.RestockNote(tree)=="Nachschub übermorgen · 1 Stück."&&v.RestockNote("pea")==""&&
              v.SupplyNews()==null,"Saat über Nacht, Gläser unterwegs");
        Invalid(v,x=>x.S.Retail!.Incoming![0]=x.S.Retail.Incoming[0] with{Due=x.F.Day});
        Invalid(v,x=>x.S.Retail!.Incoming![^1]=x.S.Retail.Incoming[^1] with{Due=x.F.Day+Valley.MaxSupplyDelay+1});
        Invalid(v,x=>x.S.Retail!.Incoming![0]=x.S.Retail.Incoming[0] with{Units=0});
        Invalid(v,x=>x.S.Retail!.Incoming![0]=x.S.Retail.Incoming[0] with{Units=2});
        Invalid(v,x=>x.S.Retail!.Incoming![0]=x.S.Retail.Incoming[0] with{Key="radish"});
        Invalid(v,x=>x.S.Retail!.Incoming![0]=x.S.Retail.Incoming[0] with{Key="keine Ware"});
        Invalid(v,x=>x.S.Retail!.Incoming!.Reverse());
        Invalid(v,x=>x.S.Retail!.Incoming!.Add(x.S.Retail.Incoming[^1]));
        Invalid(v,x=>x.S.Retail!.Incoming=[]);
        Accept(v.Finish());v=Reload(v);
        Check(v.OnShelf(jar)==24&&v.OnShelf("lamp")==12&&v.OnShelf(herb)==2&&v.OnShelf(tree)==1&&
              v.OnTheRoad.Select(s=>(s.Key,s.Units,s.Due)).SequenceEqual([(tree,1,day+3),(tree,1,day+4)])&&
              v.SupplyBoard().Single(r=>r.Supplier.Key=="baumschule") is {OnOrder:2} row&&row.Next==day+3&&
              v.SupplyBoard().Where(r=>r.Supplier.Key!="baumschule").All(r=>r is {OnOrder:0,Next:0}),"Gläser, Lampe und Kraut nach zwei Tagen");
        // Three trees were sold. One is ordered each night, so two loads at most are on the road.
        Accept(v.Finish());v=Reload(v);
        Check(v.OnShelf(tree)==2&&v.OnOrder(tree)==2&&v.Arrivals().Select(a=>a.Day).SequenceEqual([day+4,day+5]),"erster Baum nach drei Tagen");
        Accept(v.Finish());Accept(v.Finish());v=Reload(v);
        Check(v.OnShelf(tree)==4&&v.OnTheRoad.Count==0&&v.S.Retail!.Incoming==null&&
              v.S.Retail.Capital==240+income-wares.Sum(key=>Wholesale(key)*(key==tree?3:1))&&v.RestockNote(tree)=="","Händler zahlt bei Lieferung");
        // Snow in the forecast: nothing arrives the next morning, everything comes a day later.
        var white=ValleyStore.Decode(start);
        white.F.Forecast="snow";
        Check(white.RestockNote("pea")=="Schnee hält die Lieferung auf. Nachschub übermorgen."&&white.Outlook("pea") is {Snow:true} late&&late.Next==day+2&&
              white.Outlook(jar) is {Snow:false} glass&&glass.Next==day+2&&
              white.SupplyBoard().Single(r=>r.Supplier.Key=="saat").Status=="Schnee · einen Tag später","Schnee in der Vorhersage");
        Accept(white.Finish());white=Reload(white);
        Check(white.F.Weather=="snow"&&white.OnShelf("pea")==23&&white.OnShelf("compost")==15&&white.S.Retail!.Capital==240+income&&
              white.OnTheRoad.Count==6&&white.OnTheRoad.Take(5).All(s=>s.Due==day+2)&&white.OnTheRoad[5]==new Inbound(tree,1,day+3)&&
              white.SupplyNews()=="Schnee · Die Lieferwagen kommen heute nicht ins Tal. Nachschub für den Fachmarkt frühestens morgen früh.","Schnee hält alle Lieferungen auf");
        white.F.Forecast="sun";
        Check(white.RestockNote("pea")=="Nachschub morgen früh · 1 Stück.","Ausblick nach dem Schnee");
        Accept(white.Finish());white=Reload(white);
        Check(white.OnShelf("pea")==24&&white.OnShelf("compost")==16&&white.OnShelf(jar)==24&&white.OnShelf("lamp")==12&&white.OnShelf(herb)==2&&
              white.OnOrder(tree)==2&&white.SupplyNews()==null,"Lieferung einen Tag später");
        // A shortage in summer: the building supplier delivers nothing until it is over, the tree nursery carries on.
        var s=Valley.Create(263);s.F.Options.Length=7;s.F.Money=2000;
        var hole=s.ShortageOfSeason(1)!;
        Check(hole.Supplier.Key=="bau"&&hole.Until==hole.From+1,"Baustoffhandel im Sommer");
        while(s.F.Day<hole.From-2)Accept(s.Finish());
        Check(s.SupplyNews()==null&&s.ShortageAhead==hole,"ohne Einkauf keine Meldung");
        Accept(s.Checkout(s.QuoteBasket([new("lamp",1),new(tree,1)])));
        string range=string.Join(", ",hole.Supplier.Kinds);
        Check(s.SupplyNews()==$"Lieferengpass von Tag {hole.From} bis Tag {hole.Until} · Der Baustoffhandel ({range}) liefert dann nicht. Was im Regal steht, bleibt zu kaufen."&&
              s.RestockNote("lamp")==$"Lieferengpass bis Tag {hole.Until} · Nachschub in 4 Tagen."&&
              s.Outlook("lamp") is {Gap:not null,Snow:false} wait&&wait.Gap==hole&&wait.Next==hole.Until+1&&
              s.RestockNote(tree)=="Nachschub in 3 Tagen · 1 Stück."&&s.Outlook(tree).Gap==null&&
              s.SupplyBoard().Single(r=>r.Supplier.Key=="bau").Status==$"Engpass ab Tag {hole.From}","Engpass zwei Tage vorher angekündigt");
        Accept(s.Finish());s=Reload(s);
        Check(s.SupplyNews()==null&&s.OnTheRoad.SequenceEqual([new Inbound("lamp",1,hole.From),new Inbound(tree,1,hole.From+1)])&&
              s.Outlook("lamp").Next==hole.Until+1,"Bestellung vor dem Engpass");
        Accept(s.Finish());s=Reload(s);
        Check(s.F.Day==hole.From&&s.ShortageOn(s.F.Day)==hole&&s.OnShelf("lamp")==11&&
              s.OnTheRoad.SequenceEqual([new Inbound(tree,1,hole.From+1),new Inbound("lamp",1,hole.Until+1)])&&
              s.SupplyNews()==$"Lieferengpass bis Tag {hole.Until} · Der Baustoffhandel ({range}) liefert nicht. Was im Regal steht, bleibt zu kaufen."&&
              s.RestockNote("lamp")==$"Lieferengpass bis Tag {hole.Until} · Nachschub übermorgen."&&
              s.SupplyBoard().Single(r=>r.Supplier.Key=="bau") is {Status:var status,OnOrder:1}&&status==$"Engpass bis Tag {hole.Until}","Lampe wartet im Engpass");
        Accept(s.Finish());s=Reload(s);
        Check(s.F.Day==hole.Until&&s.OnShelf(tree)==4&&s.OnShelf("lamp")==11&&s.OnOrder("lamp")==1&&s.SupplyNews()==null&&
              s.RestockNote("lamp")==$"Lieferengpass bis Tag {hole.Until} · Nachschub morgen früh.","Baum kommt trotz Engpass");
        Accept(s.Finish());s=Reload(s);
        Check(s.OnShelf("lamp")==12&&s.OnTheRoad.Count==0&&s.ShortageAhead==null&&s.ShortageOn(s.F.Day)==null&&s.SupplyNews()==null&&
              s.SupplyBoard().Single(r=>r.Supplier.Key=="bau").Status=="liefert in 2 Tagen","Lieferung am Morgen nach dem Engpass");
        Console.WriteLine($"OK LIEFERKETTE · {Valley.Suppliers.Length} Lieferanten · Saat über Nacht, Gläser nach 2 und Bäume nach 3 Tagen, Schnee hält einen Tag auf, Engpass im Sommer von Tag {hole.From} bis {hole.Until} mit Ankündigung, Zahlung bei Lieferung, jeder Morgen geladen");
    }
    // BP-065.21 · Offer days of the suppliers and the clearance before a plant range leaves the shelves.
    static void Offers(){
        static int Season(Valley w,int day)=>(w.F.Calendar+day-w.F.Day)/w.F.Options.Length%4;
        SupplyKind[] leavingInSummer=[SupplyKind.Gehölze,SupplyKind.Sträucher],leavingInWinter=[SupplyKind.Kräuter,SupplyKind.Blütenstauden,SupplyKind.Kübelpflanzen];
        int windows=0;
        foreach(uint seed in new uint[]{263,83})foreach(int length in new[]{7,14,28}){
            var probe=Valley.Create(seed);probe.F.Options.Length=length;
            // Offer days begin in the second week, so that a new farm starts at list prices.
            Check(probe.OfferOfWindow(0)==null&&Enumerable.Range(1,Valley.OfferWindow).All(day=>!probe.BargainsOn(day).Any(b=>!b.Clearance)),"erste Woche ohne Angebotstage");
            HashSet<string> seen=[];
            int offers=0;
            for(int round=0;round<40;round++){
                HashSet<string> turn=[];
                for(int i=0;i<Valley.Suppliers.Length;i++){
                    int window=round*Valley.Suppliers.Length+i,first=window*Valley.OfferWindow+1;
                    if(probe.OfferOfWindow(window) is not {} deal)continue;
                    Check(!deal.Clearance&&deal.From is var from&&(from==first+1||from==first+2)&&deal.Until==from+Valley.OfferDays-1&&
                          Valley.OfferSteps.Contains(deal.Percent)&&turn.Add(deal.Supplier.Key),"Angebotsfenster "+window);
                    // Every department on sale during all offer days takes part, and no other.
                    Check(deal.Kinds.Any()&&deal.Kinds.SequenceEqual(deal.Supplier.Kinds.Where(kind=>
                          Valley.OfferSeasons(kind).Contains(Season(probe,deal.From))&&Valley.OfferSeasons(kind).Contains(Season(probe,deal.Until)))),"Abteilungen im Angebot "+window);
                    Check(Enumerable.Range(deal.From,Valley.OfferDays+2).All(day=>probe.ShortageOn(day)?.Supplier!=deal.Supplier),"Angebot trifft Engpass "+window);
                    Check(Enumerable.Range(deal.From,Valley.OfferDays).All(day=>probe.BargainsOn(day).Contains(deal))&&
                          !probe.BargainsOn(deal.From-1).Contains(deal)&&!probe.BargainsOn(deal.Until+1).Contains(deal),"Grenzen des Angebots "+window);
                    offers++;seen.Add(deal.Supplier.Key);
                }
            }
            Check(seen.Count==Valley.Suppliers.Length&&offers>=210,$"jeder Lieferant mit Angebotstagen · {offers} von 280 Fenstern");
            windows+=offers;
            // Clearance: the last two days before woody plants leave in summer and pot plants in winter.
            int origin=probe.F.Day-probe.F.Calendar;
            for(int year=0;year<3;year++){
                (int First,string Key,SupplyKind[] Kinds)[] ends=[(origin+(year*4+1)*length,"baumschule",leavingInSummer),(origin+(year*4+3)*length,"stauden",leavingInWinter)];
                foreach(var (first,key,kinds) in ends){
                    for(int day=first-Valley.ClearanceDays;day<first;day++)
                        Check(probe.BargainsOn(day).Single(b=>b.Clearance) is {Percent:Valley.ClearancePercent} closing&&closing.Supplier.Key==key&&
                              closing.From==first-Valley.ClearanceDays&&closing.Until==first-1&&closing.Kinds.SequenceEqual(kinds),$"Saisonschluss an Tag {day}");
                    Check(!probe.BargainsOn(first-Valley.ClearanceDays-1).Any(b=>b.Clearance)&&!probe.BargainsOn(first).Any(b=>b.Clearance),"Grenzen des Saisonschlusses");
                }
                int autumn=origin+(year*4+2)*length,spring=origin+(year*4+4)*length;
                Check(!probe.BargainsOn(autumn-1).Any(b=>b.Clearance)&&!probe.BargainsOn(spring-1).Any(b=>b.Clearance),"kein Saisonschluss vor Herbst und Frühling");
            }
        }
        // Offer days of the farm supplier: compost is cheaper, seed keeps its price.
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=500;
        Accept(v.SaveBasket([new("compost",2)]));
        var deal15=Enumerable.Range(1,40).Select(v.OfferOfWindow).First(o=>o?.Supplier.Key=="land")!;
        int percent=deal15.Percent;
        BasketLine[] basket=[new("compost",2),new("pea",5)];
        while(v.F.Day<deal15.From-1)Accept(v.Finish());
        v=Reload(v);v.Observe();
        var early=v.QuoteBasket(basket);
        Check(v.Bargains.Count==0&&v.Off("compost")==0&&v.OfferTag("compost")==""&&v.OfferNote("compost")==""&&
              v.ShelfPrice("compost",2)==v.ListPrice("compost",2)&&early.Block==""&&early.Cost==v.ListPrice("compost",2)+v.ListPrice("pea",5)&&
              v.BargainsAhead.Single()==deal15&&v.BargainBoard().Single()==$"Ab morgen · Landhandel · {percent} % auf Garten, Tierbedarf"&&
              v.SupplyBoard().Single(r=>r.Supplier.Key=="land") is {Status:"Angebot ab morgen"} soon&&soon.Deal==deal15&&!v.OfferNews().Any()&&
              !v.ShopTerms(Valley.RangeGoods["compost"]).Contains("Angebot"),"Vortag des Angebots");
        Accept(v.Finish());v.Observe();
        string news=$"Angebot bis Tag {deal15.Until} · Der Landhandel gibt {percent} % auf Garten, Tierbedarf.";
        Check(v.Notices.Count(n=>n.Text==news)==1&&v.Notices.First(n=>n.Path=="supplies") is {Kind:BulletinKind.Market} post&&
              post.Day==deal15.From&&post.Site==v.Market.Id&&post.Text==news,"Angebot im Marktpostfach");
        v=Reload(v);
        decimal list=v.ListPrice("compost",2),reduced=Euro.Round(list*(100-percent)/100);
        Check(v.F.Day==deal15.From&&v.Bargains.Single()==deal15&&v.BargainFor("compost")==deal15&&v.BargainFor("pea")==null&&
              v.Off("compost")==percent&&v.Off("pea")==0&&v.OfferTag("compost")==$"−{percent} %"&&v.OfferNote("compost")==$"Angebot bis Tag {deal15.Until}"&&
              v.ShelfPrice("compost",2)==reduced&&reduced<list&&v.ShelfPrice("pea",5)==v.ListPrice("pea",5)&&
              v.OfferNews().Single()==news&&
              v.ShopTerms(Valley.RangeGoods["compost"]).EndsWith(" Angebot Rabatt reduziert Angebotstage",StringComparison.Ordinal)&&
              !v.ShopTerms(Valley.RangeGoods["pea"]).Contains("Angebot")&&
              v.BargainBoard().Single()==$"Landhandel · {percent} % auf Garten, Tierbedarf · bis Tag {deal15.Until}"&&
              v.SupplyBoard().Single(r=>r.Supplier.Key=="land") is {Deal:not null} row&&row.Status==$"Angebot {percent} %","erster Angebotstag");
        // Yesterday's quote names the old price. The till wants a fresh one, and nothing is booked.
        var untouched=ValleyStore.Encode(v);
        var stale=v.Checkout(early);
        Check(!stale.Ok&&stale.Message=="Bestellung hat sich geändert. Angebot erneut prüfen."&&ValleyStore.Encode(v).SequenceEqual(untouched),"alter Preis an der Kasse");
        var today=v.QuoteBasket(basket);
        decimal money=v.F.Money,capital=v.S.Retail!.Capital;
        Check(today.Block==""&&today.Cost==reduced+v.ListPrice("pea",5)&&today.Cost<early.Cost&&today.Lines[0].Price==reduced,"Angebotspreis im Warenkorb");
        Accept(v.Checkout(today));v=Reload(v);
        Check(v.F.Money==money-today.Cost&&v.S.Retail!.Capital==capital+today.Cost&&v.S.Retail.Shelves["compost"].Income==reduced&&
              v.PendingPurchase!.Lines[0]==new ReceiptLine("compost",2,reduced)&&v.S.Retail.LastSlip!.Lines[0].Price==reduced,"zum Angebotspreis bezahlt");
        // A receipt carries the list price or one of the offer steps, nothing in between.
        Invalid(v,x=>x.S.Retail!.Order!.Lines[0]=x.S.Retail.Order.Lines[0] with{Price=Euro.Round(list*.88m)});
        Invalid(v,x=>x.S.Retail!.Order!.Lines[0]=x.S.Retail.Order.Lines[0] with{Price=Euro.Round(list*.70m)});
        Invalid(v,x=>x.S.Retail!.LastSlip!.Lines[0]=x.S.Retail.LastSlip.Lines[0] with{Price=Euro.Round(list*.88m)});
        Invalid(v,x=>x.S.Retail!.Shelves["compost"].Income=Euro.Round(list*.60m));
        // The offer ends, the paid order waits at the market. Receipt and ledger stay valid.
        while(v.F.Day<=deal15.Until)Accept(v.Finish());
        v=Reload(v);
        var late=v.QuoteBasket([new("compost",2)]);
        Check(v.Bargains.Count==0&&v.Off("compost")==0&&v.ShelfPrice("compost",2)==list&&late.Block=="Erst die bezahlte Bestellung abholen."&&late.Cost==list&&
              v.PendingPurchase!.Lines[0].Price==reduced&&v.SupplyBoard().Single(r=>r.Supplier.Key=="land") is {Deal:null,Status:"liefert über Nacht"},"nach dem Angebot");
        Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.PendingPurchase==null&&v.InStore("compost")==2&&v.S.Retail!.LastSlip!.Lines[0].Price==reduced,"Abholung nach dem Angebot");
        // Offer days of the seed house: the quantity discount stays, the offer comes on top. Paid at the till in the hall.
        var seedDays=Enumerable.Range(1,40).Select(v.OfferOfWindow).First(o=>o?.Supplier.Key=="saat"&&o.From>v.F.Day)!;
        while(v.F.Day<seedDays.From)Accept(v.Finish());
        v=Reload(v);
        string bulk=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Großpackungen).Key;
        decimal five=v.ListPrice("pea",5),fiveNow=Euro.Round(five*(100-seedDays.Percent)/100);
        Check(five<5*v.ListPrice("pea",1)&&v.ShelfPrice("pea",5)==fiveNow&&fiveNow<five&&v.Off(bulk)==seedDays.Percent&&v.Off("compost")==0&&
              v.ShelfPrice(bulk,1)==Euro.Round(v.ListPrice(bulk,1)*(100-seedDays.Percent)/100),"Mengenrabatt und Angebot");
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Einkaufswagen));Accept(v.FetchItem("pea",5));Drain(v);
        Walk(v,v.Hall.Checkout);
        var bill=v.TillQuote();
        Check(v.F.Minutes<Valley.VillageShoppingTimes[0]&&bill.Block==""&&bill.Lines.Single()==new ReceiptLine("pea",5,fiveNow),"Angebotspreis an der Kasse");
        Accept(v.PayAtTill(bill));v=Reload(v);
        Check(v.PendingPurchase!.Lines.Single().Price==fiveNow,"Beleg der Kasse");
        // A household takes the offer too and pays today's price from its own purse.
        var village=Valley.Create(263);village.F.Options.Length=7;
        // Households only shop once the farm has used the market: a saved list opens the ledger.
        Accept(village.SaveBasket([new("compost",1)]));
        while(village.F.Day<deal15.From)Accept(village.Finish());
        (int Slot,int Who,string Key) visit=(-1,-1,"");
        for(;village.F.Day<=deal15.Until&&visit.Slot<0;){
            for(int slot=0;slot<Valley.VillageShoppingTimes.Length&&visit.Slot<0;slot++){
                var (who,wanted)=village.VillageVisit(slot);
                if(who>=0&&wanted.Length>0&&village.Off(wanted[0])>0&&village.OnShelf(wanted[0])>0)visit=(slot,who,wanted[0]);
            }
            if(visit.Slot<0)Accept(village.Finish());
        }
        Check(visit.Slot>=0,"kein Haushalt greift zum Angebot");
        village=Reload(village);
        var buyer=village.S.People[visit.Who];
        decimal purse=buyer.Wallet,takings=village.VillageTakings,pack=village.ShelfPrice(visit.Key,1);
        int had=village.VillageBought(visit.Key);
        village.F.Minutes=Valley.VillageShoppingTimes[visit.Slot]-.5;
        Wait(village,()=>village.VillageBought(visit.Key)==had+1);
        village=Reload(village);
        decimal paid=purse-village.S.People[visit.Who].Wallet;
        Check(pack<village.ListPrice(visit.Key,1)&&paid>=pack&&village.VillageTakings-takings==paid&&
              village.S.Retail!.Shelves[visit.Key].VillageIncome<village.ListPrice(visit.Key,1)*village.S.Retail.Shelves[visit.Key].Village,"Haushalt zahlt den Angebotspreis");
        // Offer days and a clearance of the same nursery meet: each department once, with the larger reduction.
        var both=Valley.Create(263);both.F.Options.Length=7;
        Accept(both.SaveBasket([new("compost",1)]));
        int meet=Enumerable.Range(1,700).First(day=>both.BargainsOn(day) is {Count:2} pair&&pair[0].Supplier==pair[1].Supplier&&pair[0].Kinds.Intersect(pair[1].Kinds).Any());
        var small=both.BargainsOn(meet).Single(b=>!b.Clearance);
        var sale=both.BargainsOn(meet).Single(b=>b.Clearance);
        string plant=Valley.RangeGoods.Values.First(p=>p.Kind==sale.Kinds.First()).Key;
        while(both.F.Day<meet-1)Accept(both.Finish());
        both.Observe();Accept(both.Finish());both.Observe();
        Check(both.Notices.First(n=>n.Path=="supplies") is {} last&&last.Day==sale.From&&last.Text==
              $"Saisonschluss bis Tag {sale.Until} · {sale.Supplier.The} gibt {Valley.ClearancePercent} % auf {sale.Range}. Im {Data.Book.Seasons[Season(both,sale.Until+1)]} sind sie nicht im Sortiment.","Saisonschluss im Marktpostfach");
        both=Reload(both);
        Check(small.Percent<sale.Percent&&both.Bargains.Count==2&&both.BargainFor(plant)==sale&&both.Off(plant)==Valley.ClearancePercent&&
              both.OfferNote(plant)==$"Saisonschluss bis Tag {sale.Until}"&&both.ShelfPrice(plant,1)==Euro.Round(both.ListPrice(plant,1)*.75m)&&
              both.BargainBoard().Count(line=>line.StartsWith(sale.Supplier.Name,StringComparison.Ordinal))==(small.Kinds.Except(sale.Kinds).Any()?2:1)&&
              both.SupplyBoard().Single(r=>r.Supplier==sale.Supplier) is {Deal:{Clearance:true}} shown&&shown.Status==$"Saisonschluss {Valley.ClearancePercent} %",
              "Saisonschluss vor Angebot");
        while(both.F.Day<=sale.Until)Accept(both.Finish());
        Check(!both.InSeason(plant)&&both.Off(plant)==0&&both.Bargains.All(b=>!b.Clearance),"nach dem Saisonschluss außerhalb der Saison");
        Console.WriteLine($"OK ANGEBOTE · {windows} Angebotsfenster in sechs Kalendern, Saisonschluss von Baumschule und Staudengärtnerei · {percent} % auf Kompost von Tag {deal15.From} bis {deal15.Until}, alter Preis an der Kasse abgewiesen, Beleg nach dem Angebot gültig · Mengenrabatt und {seedDays.Percent} % auf Saat an der Kasse · {village.S.People[visit.Who].Name} zahlt den Angebotspreis · an Tag {meet} gilt {sale.Percent} % Saisonschluss vor {small.Percent} % Angebot");
    }
    // BP-065.22 · A pre-order brings more than the rack holds. It waits at the dispatch counter and is paid on collection.
    static void Preorders(){
        string shrub=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Sträucher).Key;
        string herb=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Kräuter).Key;
        string tool=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Werkzeuge).Key;
        string tree=Valley.Library.Varieties.Keys.First();
        string jar=Valley.Library.Recipes["apfelmus"].Pack;
        static string Name(string key)=>Valley.RangeGoods[key].Name;
        Check(Valley.PreorderLimit(Valley.RangeGoods[shrub])==8&&Valley.PreorderLimit(Valley.RangeGoods[tree])==8&&
              Valley.PreorderLimit(Valley.RangeGoods["pea"])==48&&Valley.PreorderLimit(Valley.RangeGoods["compost"])==32&&
              Valley.PreorderLimit(Valley.RangeGoods[tool])==0,"Höchstmengen der Vorbestellung");
        var v=Valley.Create(263);v.F.Money=3000;v.S.Barrow=true;
        int day=v.F.Day;
        // Nothing is stored before the first pre-order, and whatever stands on the rack is simply bought.
        Check(v.Preorders.Count==0&&v.S.Retail==null&&v.PreorderOf("pea")==null&&!v.Deliveries.Any()&&!v.PreorderNews().Any()&&
              v.QuoteReady().Block=="Keine Vorbestellung liegt zur Abholung bereit."&&
              v.QuotePreorder("pea",24).Block=="24 Stück stehen im Regal. Vorbestellen kannst du, was heute fehlt."&&
              v.QuotePreorder("pea",49).Block=="Eine Vorbestellung fasst höchstens 48 Stück."&&v.QuotePreorder("pea",0).Block=="Eine Vorbestellung fasst höchstens 48 Stück."&&
              v.QuotePreorder(tool,1).Block==$"{Name(tool)} gibt es nur einzeln aus dem Regal."&&
              v.QuotePreorder("keine Ware",1).Block=="Unbekannter Artikel."&&
              v.QuotePreorder(jar,25).Block=="Für die Gläser brauchst du eine Einkochküche."&&
              !v.CancelPreorder("pea").Ok&&!v.PlacePreorder(v.QuotePreorder("pea",24)).Ok&&v.S.Retail==null,"Regal zuerst und Grenzen der Vorbestellung");
        var wish=v.QuotePreorder(shrub,8);
        decimal shrubPrice=v.ShelfPrice(shrub,8),money=v.F.Money;
        Check(wish==new PreorderTerms(shrub,8,shrubPrice,day+3,"")&&v.PreorderDay(shrub)==day+3&&v.PreorderDay(herb)==day+2&&v.PreorderDay("pea")==day+1,"Zusage des Lieferanten");
        var placed=v.PlacePreorder(wish);
        Check(placed.Ok&&placed.Message==$"Vorbestellt · 8 × {Name(shrub)} · Lieferung in 3 Tagen · {Euro.Show(shrubPrice)} bei Abholung."&&
              v.F.Money==money&&v.S.Retail is {Capital:RetailLedger.InitialCash,Shelves.Count:0} opened&&opened.Since==day&&
              v.Preorders.Single()==new Preorder(shrub,8,shrubPrice,day,day+3)&&v.PreorderOf(shrub) is {Ready:false} first&&first.Until==day+3+Valley.HoldDays&&
              v.OnShelf(shrub)==2&&v.OnTheRoad.Count==0,"Vorbestellung ohne Zahlung und ohne Regal");
        v=Reload(v);
        Check(v.QuotePreorder(shrub,3).Block==$"Für {Name(shrub)} läuft schon eine Vorbestellung."&&!v.PlacePreorder(wish).Ok,"eine Vorbestellung je Artikel");
        Accept(v.PlacePreorder(v.QuotePreorder(herb,6)));
        // A promise does not bind once price or day have changed: the terms are checked again when the order is placed.
        var seed=v.QuotePreorder("pea",30);
        var stale=v.PlacePreorder(seed with{Price=seed.Price-1});
        Check(!stale.Ok&&stale.Message=="Preis oder Liefertag haben sich geändert. Vorbestellung erneut prüfen."&&v.Preorders.Count==2,"geänderte Zusage");
        Accept(v.PlacePreorder(seed));
        decimal herbPrice=v.PreorderOf(herb)!.Price,seedPrice=seed.Price;
        Check(v.QuotePreorder("compost",20).Block=="Der Fachmarkt führt höchstens 3 Vorbestellungen für dich."&&
              v.Preorders.Select(p=>(p.Key,p.Units,p.Due)).SequenceEqual([(shrub,8,day+3),(herb,6,day+2),("pea",30,day+1)])&&
              v.PreorderLine(v.PreorderOf("pea")!)==$"30 × {Name("pea")} · {Euro.Show(seedPrice)} · Lieferung morgen früh (Tag {day+1})"&&
              v.QuoteReady().Block=="Keine Vorbestellung liegt zur Abholung bereit."&&v.QuoteReady(["pea"]).Block=="Vorbestellung prüfen."&&
              seedPrice==v.ListPrice("pea",30)&&seedPrice<30*v.ListPrice("pea",1),"drei Vorbestellungen, Mengenrabatt zählt");
        var start=ValleyStore.Encode(v);
        Invalid(v,x=>x.S.Retail!.Preorders=[]);
        Invalid(v,x=>x.S.Retail!.Preorders!.Add(new("compost",20,x.ShelfPrice("compost",20),x.F.Day,x.F.Day+1)));
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[0]);
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Units=0});
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Units=49,Price=x.ShelfPrice("pea",49)});
        Invalid(v,x=>x.S.Retail!.Preorders![2]=new(tool,1,x.ListPrice(tool,1),x.F.Day,x.F.Day+3));
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Key="keine Ware"});
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Price=x.S.Retail.Preorders[2].Price-.01m});
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Placed=x.F.Day+1,Due=x.F.Day+2});
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Placed=x.F.Day-1});
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Due=x.F.Day});
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Due=x.F.Day+Valley.MaxPreorderWait+1});
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Ready=true});
        Invalid(v,x=>x.S.Retail!.Docked=[]);
        Invalid(v,x=>x.S.Retail!.Docked=["saat","saat"]);
        Invalid(v,x=>x.S.Retail!.Docked=["land","saat"]);
        Invalid(v,x=>x.S.Retail!.Docked=["post"]);
        // The seed house delivers over night. Its van came in the morning, the packs wait at the counter.
        v.Observe();Accept(v.Finish());v.Observe();
        string ready=$"Vorbestellung abholbereit · 30 × {Name("pea")} für {Euro.Show(seedPrice)} · bis Tag {day+1+Valley.HoldDays} an der Ausgabe zurückgelegt. Bezahlen im Lieferplan des Fachmarkts.";
        Check(v.F.Day==day+1&&v.PreorderOf("pea") is {Ready:true} seedReady&&seedReady.Due==day+1&&v.PreorderOf(herb) is {Ready:false}&&
              v.PreorderNews().Single()==ready&&v.Notices.Count(n=>n.Text==ready&&n.Day==day+1&&n.Path=="supplies"&&n.Kind==BulletinKind.Market&&n.Site==v.Market.Id)==1&&
              v.Deliveries.Select(s=>s.Key).SequenceEqual(["saat"])&&v.OnShelf("pea")==24&&v.S.Retail!.Capital==RetailLedger.InitialCash&&
              v.PreorderLine(seedReady)==$"30 × {Name("pea")} · {Euro.Show(seedPrice)} · abholbereit bis Tag {day+1+Valley.HoldDays}","Saat nach einer Nacht an der Ausgabe");
        v=Reload(v);
        var bill=v.QuoteReady();
        decimal wholesale=Euro.Round(v.ListPrice("pea",1)*.65m)*30;
        Check(bill is {Block:"",InHall:true}&&bill.Lines.Single()==new ReceiptLine("pea",30,seedPrice)&&bill.Cost==seedPrice&&
              !v.Checkout(bill).Ok&&!v.PayAtTill(bill).Ok&&v.F.Money==money,"Beleg der Vorbestellung gilt nur an der Ausgabe");
        var paid=v.PayPreorders(bill);
        Check(paid.Ok&&paid.Message==$"Bezahlt · −{Euro.Show(seedPrice)} · 30 Stück warten an der Ausgabe."&&v.F.Money==money-seedPrice&&
              v.PendingPurchase is {InHall:true,FromShop:true} order&&order.Day==day+1&&order.Lines.Single()==new ReceiptLine("pea",30,seedPrice)&&
              v.S.Retail!.Shelves["pea"] is {Sold:30,Restocked:30,Received:0} line&&line.Income==seedPrice&&line.Cost==wholesale&&
              v.S.Retail.Capital==RetailLedger.InitialCash+seedPrice-wholesale&&v.OnShelf("pea")==24&&v.OnTheRoad.Count==0&&
              v.Preorders.Count==2&&v.PreorderOf("pea")==null&&v.S.Retail.LastSlip!.Lines.Single().Units==30&&
              !v.PayPreorders(bill).Ok,"bezahlt, ohne das Regal zu berühren");
        v=Reload(v);
        int seeds=v.F.Seeds["pea"];
        Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.F.Day==day+1&&v.PendingPurchase==null&&v.F.Seeds["pea"]==seeds+30&&v.S.Retail!.Shelves["pea"].Received==30&&v.OnShelf("pea")==24,"dreißig Saatportionen abgeholt");
        // Herbs after two days, shrubs after three. Both go on one receipt and into one barrow.
        Accept(v.Finish());v=Reload(v);
        Check(v.F.Day==day+2&&v.PreorderOf(herb) is {Ready:true}&&v.PreorderOf(shrub) is {Ready:false}&&v.Deliveries.Select(s=>s.Key).SequenceEqual(["stauden"])&&
              v.OnTheRoad.Count==0&&v.QuoteReady().Cost==herbPrice,"Kräuter nach zwei Tagen");
        Accept(v.Finish());v=Reload(v);
        var both=v.QuoteReady();
        Check(v.F.Day==day+3&&both.Block==""&&both.Lines.Select(l=>(l.Key,l.Units)).SequenceEqual([(shrub,8),(herb,6)])&&both.Cost==shrubPrice+herbPrice&&
              v.QuoteReady([herb]).Cost==herbPrice&&v.Deliveries.Select(s=>s.Key).SequenceEqual(["baumschule"]),"zwei Vorbestellungen auf einem Beleg");
        Accept(v.PayPreorders(both));v=Reload(v);
        Check(v.Preorders.Count==0&&v.S.Retail!.Preorders==null&&v.PendingPurchase!.Total()==14&&v.OnShelf(shrub)==2&&v.OnShelf(herb)==2&&
              v.QuotePreorder("compost",20).Block=="","Sträucher und Kräuter bezahlt");
        Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.F.Day==day+3&&v.PendingPurchase==null&&v.InStore(shrub)==8&&v.InStore(herb)==6,"acht Sträucher und sechs Kräuter im Hoflager");
        // Nobody collects the compost: a reminder on the last day, then the packs go back. Nothing was booked.
        Accept(v.PlacePreorder(v.QuotePreorder("compost",20)));
        decimal capital=v.S.Retail!.Capital,compostPrice=v.PreorderOf("compost")!.Price;
        Accept(v.Finish());
        Check(v.PreorderOf("compost") is {Ready:true} heap&&heap.Until==day+4+Valley.HoldDays&&v.Deliveries.Select(s=>s.Key).SequenceEqual(["land"]),"Kompost an der Ausgabe");
        while(v.F.Day<day+3+Valley.HoldDays){Accept(v.Finish());v=Reload(v);Check(!v.PreorderNews().Any()&&v.PreorderOf("compost")!=null,"Kompost bleibt zurückgelegt");}
        v.Observe();Accept(v.Finish());v.Observe();
        string last=$"Letzter Tag · Vorbestellung 20 × {Name("compost")} liegt nur noch heute an der Ausgabe. Bezahlen im Lieferplan des Fachmarkts.";
        Check(v.F.Day==day+4+Valley.HoldDays&&v.PreorderNews().Single()==last&&v.Notices.Count(n=>n.Text==last)==1&&v.QuoteReady().Cost==compostPrice,"Erinnerung am letzten Tag");
        Invalid(v,x=>x.S.Retail!.Preorders![0]=x.S.Retail.Preorders[0] with{Due=x.F.Day-Valley.HoldDays-1});
        Invalid(v,x=>x.S.Retail!.Preorders![0]=x.S.Retail.Preorders[0] with{Due=x.F.Day+1});
        Accept(v.Finish());v=Reload(v);
        Check(v.Preorders.Count==0&&v.S.Retail!.Preorders==null&&v.S.Retail.Capital==capital&&v.OnShelf("compost")==16&&!v.S.Retail.Shelves.ContainsKey("compost"),"nicht abgeholt, nichts gebucht");
        // Cancelling costs nothing.
        Accept(v.PlacePreorder(v.QuotePreorder("pea",30)));
        var gone=v.CancelPreorder("pea");
        Check(gone.Ok&&gone.Message==$"Vorbestellung gestrichen · 30 × {Name("pea")}."&&v.S.Retail!.Preorders==null&&!v.CancelPreorder("pea").Ok,"Vorbestellung streichen");
        // Jars need room on the jar rack of the kitchen, counted together with every other jar on its way.
        Accept(v.Build("kitchen",new(0,4)));
        Check(v.QuotePreorder(jar,25).Block=="Nur 24 weitere Plätze im Glasregal frei.","Gläser nur mit Platz im Glasregal");
        // Snow in the forecast: the supplier names the day after. Snow on the morning itself holds the van back once more.
        var white=ValleyStore.Decode(start);
        white.F.Forecast="snow";
        Check(white.QuotePreorder("pea",30).Block!=""&&white.PreorderDay("pea")==day+2&&white.PreorderDay(herb)==day+2,"Schnee in der Zusage");
        white.Observe();Accept(white.Finish());white.Observe();
        string held=$"Schnee · Vorbestellung 30 × {Name("pea")} kommt frühestens morgen früh.";
        Check(white.F.Weather=="snow"&&white.PreorderOf("pea") is {Ready:false} late&&late.Due==day+2&&!white.Deliveries.Any()&&white.S.Retail!.Docked==null&&
              white.PreorderNews().Single()==held&&white.Notices.Count(n=>n.Text==held)==1,"Schnee hält die Vorbestellung auf");
        white=Reload(white);
        white.F.Forecast="sun";
        Accept(white.Finish());white=Reload(white);
        Check(white.PreorderOf("pea") is {Ready:true} thawed&&thawed.Due==day+2&&thawed.Until==day+2+Valley.HoldDays&&white.PreorderOf(herb) is {Ready:true}&&
              white.Deliveries.Select(s=>s.Key).SequenceEqual(["saat","stauden"]),"zwei Lieferwagen nach dem Schnee");
        // A shortage is part of the promise: the supplier names the first morning after it.
        var scarce=Valley.Create(263);scarce.F.Money=3000;
        var gap=scarce.ShortageOfSeason(1)!;
        string part=Valley.RangeGoods.Values.First(p=>Valley.SupplierOf(p.Key)==gap.Supplier&&Valley.PreorderLimit(p)>p.Shelf).Key;
        while(scarce.F.Day<gap.From-1)Accept(scarce.Finish());
        int more=Valley.RangeGoods[part].Shelf+1;
        var slow=scarce.QuotePreorder(part,more);
        Check(slow.Block==""&&slow.Day==gap.Until+1&&slow.Day>scarce.F.Day+gap.Supplier.Days,"Engpass in der Zusage");
        Accept(scarce.PlacePreorder(slow));
        while(scarce.F.Day<gap.Until){Accept(scarce.Finish());scarce=Reload(scarce);Check(scarce.PreorderOf(part) is {Ready:false} waiting&&waiting.Due==gap.Until+1,"Vorbestellung wartet den Engpass ab");}
        Accept(scarce.Finish());scarce=Reload(scarce);
        Check(scarce.F.Day==gap.Until+1&&(scarce.F.Weather=="snow"?scarce.PreorderOf(part) is {Ready:false}:scarce.PreorderOf(part) is {Ready:true}&&scarce.Deliveries.Contains(gap.Supplier)),"Lieferung am Morgen nach dem Engpass");
        // Forty days at random: pre-orders are placed, struck off, paid and collected or left until they lapse.
        // Every step is saved and loaded, so each state has passed the checks of the save game.
        var soak=Valley.Create(263);soak.F.Money=50000;soak.S.Barrow=true;
        var dice=new Random(22);
        string[] wares=[..Valley.RangeGoods.Values.Where(p=>Valley.PreorderLimit(p)>0).Select(p=>p.Key)];
        int asked=0,settled=0,lapsed=0,struck=0,pieces=0;
        for(int n=0;n<40;n++){
            for(int k=0;k<2;k++){
                string key=wares[dice.Next(wares.Length)];
                var ask=soak.QuotePreorder(key,dice.Next(1,Valley.PreorderLimit(Valley.RangeGoods[key])+1));
                if(ask.Block!="")continue;
                Accept(soak.PlacePreorder(ask));asked++;
            }
            if(soak.Preorders.Count>0&&dice.Next(5)==0){Accept(soak.CancelPreorder(soak.Preorders[dice.Next(soak.Preorders.Count)].Key));struck++;}
            soak=Reload(soak);
            var due=soak.QuoteReady();
            if(due.Block==""&&dice.Next(3)>0){
                Accept(soak.PayPreorders(due));settled+=due.Lines.Length;pieces+=due.Lines.Sum(l=>l.Units);
                soak=Reload(soak);
                Accept(soak.CollectGoods());Drain(soak);
                Check(soak.PendingPurchase==null,"Zufallslauf · Abholung offen");
            }
            lapsed+=soak.Preorders.Count(p=>p.Ready&&p.Until==soak.F.Day);
            soak=Reload(soak);
            Accept(soak.Finish());
            soak=Reload(soak);
            Check(soak.Preorders.All(p=>!p.Ready||p.Until>=soak.F.Day),"Zufallslauf · verfallene Vorbestellung bleibt stehen");
        }
        Check(asked>=20&&settled>=8&&lapsed>=1&&struck>=2,$"Zufallslauf zu dünn · {asked} bestellt, {settled} bezahlt, {lapsed} verfallen, {struck} gestrichen");
        Console.WriteLine($"OK VORBESTELLUNG · 30 Saatportionen, 8 Sträucher und 6 Kräuter über den Regalbestand hinaus bestellt, nach {string.Join(", ",new[]{"pea",herb,shrub}.Select(k=>Valley.SupplierOf(k).Days))} Tagen an der Ausgabe und bei Abholung bezahlt · Regal und Händlerkasse unberührt · Erinnerung und Verfall nach {Valley.HoldDays} Tagen · Schnee und Engpass ({gap.Supplier.Name}, Tag {gap.From} bis {gap.Until}) verschieben die Lieferung · 40 Tage Zufallslauf mit {asked} Vorbestellungen, {settled} bezahlt ({pieces} Stück abgeholt), {lapsed} verfallen, {struck} gestrichen · Spielstand in jedem Zwischenstand");
    }
    // BP-065.23 · Unused supplies go back against the receipt: by hand or barrow, in part or whole, with the books in step.
    static void Returns(){
        static string Name(string key)=>Valley.RangeGoods[key].Name;
        string tool=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Werkzeuge).Key;
        string bulk=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Großpackungen).Key,grain=Valley.SeedOf(bulk);
        string jar=Valley.Library.Recipes["apfelmus"].Pack;
        var v=Valley.Create(271);v.F.Money=3000;v.S.Barrow=true;
        decimal paidIn=v.Balance().Unexplained;
        int day=v.F.Day;
        Check(v.Returnables().Count==0&&!v.Returning&&v.RefundFor("pea",1)==0&&v.OpenReturn("pea")==0&&!v.ReturnNews().Any()&&
              v.QuoteReturn([new("pea",1)]).Block==$"{Name("pea")} · kein Beleg aus den letzten 3 Tagen."&&
              v.QuoteReturn([]).Block=="Wähle Ware und Menge für die Rückgabe."&&v.QuoteReturn([new("pea",0)]).Block=="Wähle Ware und Menge für die Rückgabe."&&
              v.QuoteReturn([new(tool,1)]).Block==$"{Name(tool)} ist vom Umtausch ausgeschlossen."&&
              !v.StartReturn(v.QuoteReturn([new("pea",1)])).Ok&&!v.StartReturn(null!).Ok&&v.S.Retail==null,"ohne Beleg keine Rückgabe");
        int seeds=v.F.Seeds["pea"],compost=v.F.Items["compost"];
        decimal money=v.F.Money,peaPrice=v.ShelfPrice("pea",10),compostPrice=v.ShelfPrice("compost",4),toolPrice=v.ShelfPrice(tool,1);
        var basket=v.QuoteBasket([new("pea",10),new("compost",4),new(tool,1)]);
        Accept(v.Checkout(basket));
        Check(basket.Cost==peaPrice+compostPrice+toolPrice&&peaPrice==v.ListPrice("pea",10)&&peaPrice<10*v.ListPrice("pea",1)&&
              v.S.Retail!.Recent!.SequenceEqual([new Bought(day,"pea",10,peaPrice),new Bought(day,"compost",4,compostPrice)])&&
              v.QuoteReturn([new("pea",1)]).Block=="Erst die offene Lieferung abschließen.","Beleg merkt, was zurückgehen kann");
        Accept(v.CollectGoods());Drain(v);v=Reload(v);
        EnterpriseTests.Audit(v,paidIn);
        var rows=v.Returnables().ToDictionary(r=>r.Key);
        decimal peaBack=peaPrice-v.ListPrice("pea",7);
        Check(v.F.Day==day&&v.PendingPurchase==null&&v.F.Seeds["pea"]==seeds+10&&v.F.Items["compost"]==compost+4&&rows.Count==2&&
              rows["pea"]==new ReturnRow("pea",10,10,day+3,peaPrice)&&rows["compost"]==new ReturnRow("compost",4,4,day+3,compostPrice)&&
              v.RefundFor("pea",3)==peaBack&&peaBack>0&&peaBack<3*v.ListPrice("pea",1)&&v.RefundFor("pea",10)==peaPrice&&v.RefundFor("pea",11)==0&&
              v.QuoteReturn([new("pea",11)]).Block==$"{Name("pea")} · nur 10 Stück stehen auf Belegen der letzten 3 Tage.","Rückgabeliste und Erstattung nach Mengenrabatt");
        var slip=v.QuoteReturn([new("pea",3),new("compost",4)]);
        Check(slip is {Block:"",Leg:CargoLeg.Back,Yard:0,InHall:false}&&slip.Cost==peaBack+compostPrice&&
              slip.Lines.SequenceEqual([new ReceiptLine("pea",3,0),new ReceiptLine("compost",4,0)])&&v.EstimateHaul(slip,false) is {Block:"",Loads.Length:1}&&
              v.JourneyName(CargoLeg.Back,0)=="Hauslager → Fachmarkt","Rückgabeschein");
        var untouched=ValleyStore.Encode(v);
        Check(!v.StartReturn(slip with{Cost=slip.Cost+.01m}).Ok&&!v.MoveParts(slip).Ok&&!v.Checkout(slip).Ok&&!v.PayPreorders(slip).Ok&&
              !v.StartReturn(slip with{Leg=CargoLeg.Shopping}).Ok&&ValleyStore.Encode(v).SequenceEqual(untouched),"veränderter Schein bucht nichts");
        Invalid(v,x=>x.S.Retail!.Recent=[]);
        Invalid(v,x=>x.S.Retail!.Recent!.Add(new(x.F.Day,tool,1,toolPrice)));
        Invalid(v,x=>x.S.Retail!.Recent![0]=x.S.Retail.Recent[0] with{Units=11});
        Invalid(v,x=>x.S.Retail!.Recent![0]=x.S.Retail.Recent[0] with{Price=0});
        Invalid(v,x=>x.S.Retail!.Recent![0]=x.S.Retail.Recent[0] with{Price=10*x.ListPrice("pea",1)+.01m});
        Invalid(v,x=>x.S.Retail!.Recent![0]=x.S.Retail.Recent[0] with{Day=x.F.Day+1});
        Invalid(v,x=>x.S.Retail!.Recent![0]=x.S.Retail.Recent[0] with{Key="keine Ware"});
        Invalid(v,x=>x.S.Retail!.Carried=[new("pea",1,1)]);
        var started=v.StartReturn(slip);
        Check(started.Ok&&started.Message==$"Rückgabe begonnen · 7 Stück gehen zum Fachmarkt, {Euro.Show(slip.Cost)} kommen bei der Abgabe zurück."&&
              v.Returning&&v.PendingPurchase is {Leg:CargoLeg.Back,FromShop:false,Carrier:0,OnBoard:0} back&&back.Total()==7&&back.Day==day&&
              v.F.Money==money-basket.Cost&&v.F.Seeds["pea"]==seeds+10&&v.S.Retail!.Carried==null&&v.RefundOnBoard==0&&
              v.QuoteBasket([new("pea",1)]).Block=="Erst die Rückgabe abschließen oder beenden."&&
              v.QuoteReturn([new("pea",1)]).Block=="Die laufende Rückgabe zuerst abschließen oder beenden."&&!v.StartReturn(slip).Ok,"geplant ist noch nichts gebucht");
        Check(v.Counsel().Any(r=>r is {Topic:"pickup",Title:"Rückgabe unterwegs"}&&r.Cause.StartsWith("Für 7 Stück steht die Abgabe am Markt aus.",StringComparison.Ordinal))&&
              v.Possibilities().First(p=>p.Key=="supplies") is {Detail:"7 Stück gehen zurück an den Fachmarkt. Das Geld kommt bei der Abgabe.",Link:"Rückgabe ansehen"}&&
              v.Possibilities().First(p=>p.Key=="shopping_route") is {Block:"Schließe zuerst die Rückgabe ab oder beende sie.",Link:"Zur Rückgabe"}&&
              v.Possibilities().First(p=>p.Key=="receipt").Block=="Erst die Rückgabe abschließen oder beenden."&&
              v.BuyPacks(jar,1).Message=="Erst die Rückgabe abschließen oder beenden.","Rat und Wegweiser nennen die Rückgabe");
        v=Reload(v);
        Invalid(v,x=>x.S.Retail!.Order!.Lines[0]=new(tool,1,0));
        Invalid(v,x=>x.S.Retail!.Order!.Yard=1);
        Invalid(v,x=>x.S.Retail!.Order!.InHall=true);
        Invalid(v,x=>x.S.Retail!.Order!.Lines[0]=x.S.Retail.Order.Lines[0] with{Price=1});
        Wait(v,()=>v.PendingPurchase is {OnBoard:>0});v=Reload(v);
        EnterpriseTests.Audit(v,paidIn);
        Check(v.Player.At==v.Home.Door&&v.F.Seeds["pea"]==seeds+7&&v.F.Items["compost"]==compost&&v.S.Retail!.Carried is {Count:2} cargo&&
              cargo[0]==new ReceiptLine("pea",3,peaBack)&&cargo[1]==new ReceiptLine("compost",4,compostPrice)&&v.RefundOnBoard==slip.Cost&&
              v.F.Money==money-basket.Cost&&v.S.Retail.Shelves["pea"] is {Sold:10,Received:10}&&v.OnShelf("pea")==14&&
              v.S.Retail.Recent!.Single()==new Bought(day,"pea",7,v.ListPrice("pea",7))&&v.S.Retail.LastSlip is {Returned:false},"verladen · aus Lager und Büchern, Geld erst am Markt");
        Invalid(v,x=>x.S.Retail!.Carried=null);
        Invalid(v,x=>x.S.Retail!.Carried![0]=x.S.Retail.Carried[0] with{Units=2});
        Invalid(v,x=>x.S.Retail!.Carried![0]=x.S.Retail.Carried[0] with{Price=-1});
        Invalid(v,x=>x.S.Retail!.Carried![1]=x.S.Retail.Carried[1] with{Price=compostPrice-.01m});
        Invalid(v,x=>x.S.Retail!.Carried!.Reverse());
        Check(!v.EndTransfer().Ok,"geladene Ware kommt immer an");
        Drain(v);string said=v.Message;v=Reload(v);
        EnterpriseTests.Audit(v,paidIn);
        var kept=v.S.Retail!.Shelves["pea"];
        Check(v.Player.At==v.Market.Door&&v.PendingPurchase==null&&!v.Returning&&v.F.Money==money-basket.Cost+slip.Cost&&
              v.F.Log.Income[Valley.ReturnAccount]==slip.Cost&&kept is {Sold:7,Received:7}&&kept.Income==v.ListPrice("pea",7)&&
              v.S.Retail.Shelves.GetValueOrDefault("compost") is null or {Sold:0,Received:0,Income:0}&&v.OnShelf("pea")==17-kept.Village&&
              v.S.Retail.LastSlip is {Returned:true,Lines.Length:3}&&v.S.Retail.Carried==null&&v.F.Seeds["pea"]==seeds+7&&v.F.Items["compost"]==compost&&
              said==$"Rückgabe abgeschlossen · 7 Stück abgegeben · +{Euro.Show(slip.Cost)}."&&
              v.Books.Days[^1] is {} bookDay&&bookDay.Day==day&&bookDay.Returned==slip.Cost&&v.Earnings(1).Other==0,"abgegeben und erstattet");
        Invalid(v,x=>x.F.Log.Income[Valley.ReturnAccount]+=.01m);
        Invalid(v,x=>x.S.Retail!.Shelves["pea"].Sold=6);
        // The seven packs that stayed keep their own period. Tools stay with the farm.
        Check(v.Returnables().Single()==new ReturnRow("pea",7,7,day+3,v.ListPrice("pea",7))&&v.QuoteReturn([new(tool,1)]).Block==$"{Name(tool)} ist vom Umtausch ausgeschlossen.","Rest bleibt rückgabefähig");
        // Seed set aside for sowing and seed bred on the farm stay. Only free bought portions go back.
        int free=v.FreeOf("pea",0);
        v.F.Seeds["pea"]-=free-2;
        Check(v.Returnables().Single() is {Units:2,Open:7}&&
              v.QuoteReturn([new("pea",3)]).Block==$"{Name("pea")} · nur 2 gekaufte Portionen sind frei. Eigene Saat und vorgemerkte Aussaat bleiben am Hof.","nur freie Saat");
        v.F.Seeds["pea"]+=free-2;
        // Day three is the last day. The mailbox says so, and the morning after the receipt is filed away.
        Accept(v.Finish());Accept(v.Finish());v.Observe();Accept(v.Finish());v.Observe();v=Reload(v);
        string last=$"Letzter Tag für die Rückgabe · 7 × {Name("pea")}. Unbenutzte Ware nimmt der Fachmarkt nur noch heute zum bezahlten Preis zurück.";
        Check(v.F.Day==day+3&&v.ReturnNews().Single()==last&&v.Notices.Count(n=>n.Text==last&&n.Day==day+3&&n.Path=="receipt"&&n.Kind==BulletinKind.Market)==1&&
              v.Returnables().Single().Until==day+3&&v.QuoteReturn([new("pea",7)]).Block=="","letzter Tag mit Hinweis im Postfach");
        // A trip that was planned in time but waits over night finds the period over when it loads.
        Accept(v.StartReturn(v.QuoteReturn([new("pea",7)])));
        var waiting=v.PendingPurchase!;
        Accept(v.PausePickup(waiting,0,0,0));
        Check(v.Returning&&v.PendingPurchase is {Carrier:-1}&&!v.Busy,"Rückgabe pausiert");
        Accept(v.Finish());v=Reload(v);
        Check(v.F.Day==day+4&&v.Returning&&v.S.Retail!.Recent==null&&v.Returnables().Count==0&&!v.ReturnNews().Any(),"Beleg abgelegt");
        decimal cash=v.F.Money;
        Accept(v.CollectGoods());Drain(v);said=v.Message;v=Reload(v);
        EnterpriseTests.Audit(v,paidIn);
        Check(v.PendingPurchase==null&&!v.Busy&&v.F.Money==cash&&v.F.Seeds["pea"]==seeds+7&&v.S.Retail!.Shelves["pea"].Sold==7&&
              said==$"Rückgabe beendet · {Name("pea")} · die Frist von 3 Tagen ist abgelaufen."&&
              v.QuoteReturn([new("pea",1)]).Block==$"{Name("pea")} · kein Beleg aus den letzten 3 Tagen.","Frist abgelaufen");

        // By hand in several trips: stop after the first, end the rest, start again later. Bulk packs count six portions.
        v=Valley.Create(271);v.F.Money=600;
        paidIn=v.Balance().Unexplained;day=v.F.Day;money=v.F.Money;
        seeds=v.F.Seeds["pea"];int grains=v.F.Seeds[grain];
        decimal fourteen=v.ShelfPrice("pea",14),bulkPrice=v.ShelfPrice(bulk,1);
        Accept(v.Checkout(v.QuoteBasket([new("pea",14),new(bulk,1)])));
        Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.F.Seeds["pea"]==seeds+14+(grain=="pea"?6:0)&&v.F.Seeds[grain]==grains+6+(grain=="pea"?14:0)&&
              v.Returnables().Single(r=>r.Key==bulk) is {Units:1,Open:1} pack&&pack.Refund==bulkPrice,"Großpackung im Saatlager");
        var whole=v.QuoteReturn([new("pea",14),new(bulk,1)]);
        Check(whole.Block==""&&whole.Cost==fourteen+bulkPrice&&v.EstimateHaul(whole,false).Loads.Length==3,"drei Wege von Hand");
        Accept(v.StartReturn(whole));
        Wait(v,()=>v.PendingPurchase is {Delivered:6,Carrier:0,OnBoard:0});said=v.Message;v=Reload(v);
        EnterpriseTests.Audit(v,paidIn);
        decimal first=fourteen-v.ListPrice("pea",8);
        Check(v.F.Money==money-fourteen-bulkPrice+first&&v.S.Retail!.Recent![0]==new Bought(day,"pea",8,v.ListPrice("pea",8))&&
              v.S.Retail.Shelves["pea"] is {Sold:8,Received:8}&&said==$"6 Stück zurückgegeben · +{Euro.Show(first)} · 9 warten im Hauslager.","erste Ladung erstattet");
        var open=v.PendingPurchase!;
        Accept(v.PausePickup(open,6,0,0));
        var ended=v.EndTransfer();
        Check(ended.Ok&&ended.Message=="Rückgabe beendet. Was noch im Hauslager liegt, bleibt dort."&&v.PendingPurchase==null&&
              v.F.Seeds["pea"]==seeds+8+(grain=="pea"?6:0)&&v.Returnables().Count==2,"Rest bleibt am Hof und rückgabefähig");
        v=Reload(v);
        Accept(v.StartReturn(v.QuoteReturn([new(bulk,1),new("pea",8)])));Drain(v);v=Reload(v);
        EnterpriseTests.Audit(v,paidIn);
        Check(v.PendingPurchase==null&&v.F.Money==money&&v.F.Seeds["pea"]==seeds&&v.F.Seeds[grain]==grains&&v.S.Retail!.Recent==null&&
              v.S.Retail.Shelves.Values.All(x=>x.Sold==0)&&v.HasBought&&v.F.Log.Income[Valley.ReturnAccount]==fourteen+bulkPrice&&
              v.S.Retail.Capital==RetailLedger.InitialCash+v.S.Retail.Shelves.Values.Sum(x=>x.VillageIncome-x.Cost),"alles zurück, Kasse wie vor dem Einkauf");

        // A shortage at loading ends the trip before anything is booked.
        Accept(v.Checkout(v.QuoteBasket([new("compost",3)])));Accept(v.CollectGoods());Drain(v);
        Accept(v.StartReturn(v.QuoteReturn([new("compost",3)])));
        // A hand carries two bags of compost. One of them is missing when the first load is due.
        cash=v.F.Money;v.F.Items["compost"]=1;
        Drain(v);said=v.Message;v=Reload(v);
        Check(v.PendingPurchase==null&&!v.Busy&&v.F.Money==cash&&v.S.Retail!.Carried==null&&v.OpenReturn("compost")==3&&
              said==$"Rückgabe beendet · {Name("compost")} · nur {v.F.Items["compost"]} Stück liegen unverbraucht und frei im Hauslager."&&
              v.Returnables().Single() is {Units:var spare,Open:3}&&spare==v.F.Items["compost"],"fehlende Ware beendet die Rückgabe");
        // A bag that a planned bed waits for stays at the farm.
        int bags=v.F.Items["compost"];
        v.Player.Jobs.Add(new("feed",v.Home.Door,v.Home.Id));
        Check(bags>0&&v.Returnables().Single() is {Units:var held,Open:3}&&held==bags-1&&
              v.QuoteReturn([new("compost",bags)]).Block==$"{Name("compost")} · nur {bags-1} Stück liegen unverbraucht und frei im Hauslager.","vorgemerkter Kompost bleibt");
        v.Player.Jobs.Clear();

        // Jars: the rack in the kitchen and the sum paid for jars follow the return.
        v=Valley.Create(263);v.F.Money=900;v.S.Barrow=true;
        Accept(v.Build("kitchen",new(0,4)));
        paidIn=v.Balance().Unexplained;money=v.F.Money;
        decimal six=v.ShelfPrice(jar,6);
        Check(v.QuoteReturn([new(jar,1)]).Block==$"{Name(jar)} · kein Beleg aus den letzten 3 Tagen.","Gläser ohne Beleg");
        Accept(v.Checkout(v.QuoteBasket([new(jar,6)])));Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.Packs.Bought[jar]==6&&v.Packs.Paid==six&&six<6*v.ListPrice(jar,1),"sechs Gläser mit Mengenrabatt");
        Accept(v.StartReturn(v.QuoteReturn([new(jar,2)])));Drain(v);v=Reload(v);
        EnterpriseTests.Audit(v,paidIn);
        Check(v.Packs.Bought[jar]==4&&v.Packs.Paid==v.ListPrice(jar,4)&&v.F.Money==money-v.ListPrice(jar,4)&&v.Packs.Stored==4,"zwei Gläser zurück, Rabatt entfällt");
        Accept(v.StartReturn(v.QuoteReturn([new(jar,4)])));Drain(v);v=Reload(v);
        EnterpriseTests.Audit(v,paidIn);
        Check(!v.Packs.Bought.ContainsKey(jar)&&v.Packs.Paid==0&&v.F.Money==money&&v.Packs.Stored==0,"alle Gläser zurück");

        // A pre-order goes back like every purchase. The supplier takes back what the rack does not need.
        v=Valley.Create(263);v.F.Money=900;v.S.Barrow=true;
        paidIn=v.Balance().Unexplained;money=v.F.Money;seeds=v.F.Seeds["pea"];
        Accept(v.PlacePreorder(v.QuotePreorder("pea",30)));Accept(v.Finish());
        Accept(v.PayPreorders(v.QuoteReady()));Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.F.Seeds["pea"]==seeds+30&&v.Returnables().Single() is {Key:"pea",Units:30,Open:30},"Vorbestellung im Saatlager");
        Accept(v.StartReturn(v.QuoteReturn([new("pea",30)])));Drain(v);v=Reload(v);
        EnterpriseTests.Audit(v,paidIn);
        Check(v.F.Money==money&&v.F.Seeds["pea"]==seeds&&v.S.Retail!.Shelves.GetValueOrDefault("pea") is null or {Sold:0,Received:0,Income:0} &&
              v.S.Retail.Shelves.Values.All(x=>x.Restocked<=x.Sold+x.Village)&&v.OnShelf("pea")==24-(v.S.Retail.Shelves.GetValueOrDefault("pea")?.Village??0)+(v.S.Retail.Shelves.GetValueOrDefault("pea")?.Restocked??0),"Vorbestellung zurück");

        // Bought on an offer day: the refund follows the price that was paid.
        v=Valley.Create(263);v.F.Money=900;v.S.Barrow=true;
        paidIn=v.Balance().Unexplained;
        for(int night=0;night<80&&v.Off("pea")==0;night++)Accept(v.Finish());
        int off=v.Off("pea");
        Check(off>0,"kein Angebotstag des Saatguthauses gefunden");
        money=v.F.Money;
        decimal reduced=v.ShelfPrice("pea",10);
        Accept(v.Checkout(v.QuoteBasket([new("pea",10)])));Accept(v.CollectGoods());Drain(v);v=Reload(v);
        decimal rest=Euro.Round(v.ListPrice("pea",6)*(100-off)/100);
        Check(reduced==Euro.Round(v.ListPrice("pea",10)*(100-off)/100)&&v.RefundFor("pea",4)==reduced-rest,"Erstattung zum Angebotspreis");
        Accept(v.StartReturn(v.QuoteReturn([new("pea",4)])));Drain(v);v=Reload(v);
        EnterpriseTests.Audit(v,paidIn);
        Check(v.F.Money==money-rest&&v.S.Retail!.Recent!.Single().Price==rest&&v.S.Retail.Shelves["pea"].Income==rest,"Angebotsstufe bleibt am Rest");

        // Forty days of buying and giving back with a save after every step.
        v=Valley.Create(298);v.F.Money=2500;v.S.Barrow=true;
        paidIn=v.Balance().Unexplained;
        var random=new Random(23);
        string[] goods=["pea","compost","wheat",bulk,"radish"];
        int trips=0,packs=0;
        for(int round=0;round<40;round++){
            if(v.PendingPurchase==null&&random.Next(3)>0){
                var wish=goods.OrderBy(_=>random.Next()).Take(1+random.Next(3)).Select(k=>new BasketLine(k,1+random.Next(Math.Min(8,Math.Max(1,v.OnShelf(k)))))).ToList();
                var offer=v.QuoteBasket(wish);
                if(offer.Block==""){Accept(v.Checkout(offer));Accept(v.CollectGoods());Drain(v);v=Reload(v);EnterpriseTests.Audit(v,paidIn);}
            }
            var choice=v.Returnables().Where(r=>r.Units>0&&random.Next(2)==0).Select(r=>new BasketLine(r.Key,1+random.Next(r.Units))).ToList();
            if(choice.Count>0&&v.PendingPurchase==null&&v.QuoteReturn(choice) is {Block:""} note){
                decimal before=v.F.Money;
                Accept(v.StartReturn(note));
                if(random.Next(4)==0){Wait(v,()=>v.PendingPurchase is {OnBoard:>0});v=Reload(v);EnterpriseTests.Audit(v,paidIn);}
                Drain(v);v=Reload(v);
                EnterpriseTests.Audit(v,paidIn);
                Check(v.PendingPurchase==null&&v.F.Money==before+note.Cost,"Erstattung im Zufallslauf "+round);
                trips++;packs+=note.Lines.Sum(l=>l.Units);
            }
            Accept(v.Finish());v=Reload(v);
            EnterpriseTests.Audit(v,paidIn);
        }
        Check(trips>=8&&packs>=20,"zu wenige Rückgaben im Zufallslauf");
        Console.WriteLine($"OK RÜCKGABE · Erstattung nach Mengenrabatt und Angebotsstufe, drei Tage Frist mit Hinweis, Teilwege von Hand, Gläser, Großpackung und Vorbestellung, {trips} Rückgaben mit {packs} Stück in 40 Tagen, Betriebsrechnung ohne Differenz");
    }
    static void MixedBasket(){
        var v=Valley.Create(263);
        string[] jars=Valley.RangeGoods.Values.Where(p=>p.Kind==SupplyKind.Küche).Select(p=>p.Key).Take(2).ToArray();
        var list=new BasketLine[]{new(jars[0],1),new("pea",1)};
        Accept(v.SaveBasket(list));Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));
        var before=ValleyStore.Encode(v);
        var all=v.PlanShopping();var part=v.PlanShopping(split:true);
        Check(all.Block!=""&&all.Gaps.Single() is {Reason:ShoppingBarrier.Kitchen,Open:1}&&
              v.QuoteBasket(list).Block==all.Gaps[0].Message&&part.Block==""&&part.Picks.Single()==list[1],"Küche und Saat trennen");
        Check(!v.StartShopping(part with{Gaps=[]}).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Restliste verändert");
        Accept(v.StartShopping(part));Drain(v);
        Accept(v.PayAtTill(v.TillQuote()));v=Reload(v);
        Check(v.S.Retail!.List.Single()==list[0]&&v.PendingPurchase!.Total()==1,"Teilkauf erhält Gläser");
        v=Valley.Create(263);v.F.Money=500;
        Accept(v.Build("kitchen",new(0,4)));
        Accept(v.SaveBasket([new(jars[0],17),new(jars[1],15)]));
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Plattformwagen));
        Accept(v.FetchItem(jars[1],3));Drain(v);
        var rest=v.PlanShopping(split:true);
        Check(rest.Block==""&&rest.Receipt.Lines.Sum(l=>l.Units)==24&&rest.Gaps.Single() is
            {Reason:ShoppingBarrier.Rack,Held:3,Selected:4,Open:8},"gemeinsame Plätze mit vorbereiteten Gläsern");
        Accept(v.StartShopping(rest));Drain(v);Accept(v.PayAtTill(v.TillQuote()));
        Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.Packs.Stored==24&&v.S.Retail!.List.Single()==new BasketLine(jars[1],8),"Regal nach Ankunft");
        Console.WriteLine("OK RESTLISTE · gesperrte Küche, nutzbare Saat, Teilzahlung, 24 Plätze für zwei Glasgrößen und acht offene Gläser");
    }
    static void FullAssortment(){
        var v=Valley.Create(263);v.F.Money=25000;
        Accept(v.Build("kitchen",new(0,4)));
        var all=Valley.RangeGoods.Keys.Order(StringComparer.Ordinal).Select(k=>new BasketLine(k,1)).ToArray();
        Accept(v.SaveBasket(all));
        int tours=0,trips=0;
        decimal total=0;
        HashSet<string> paid=[];
        while(v.S.Retail!.List.Count>0){
            Check(tours++<all.Length,"Markttour macht keinen Fortschritt");
            Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Plattformwagen));
            var tour=v.PlanShopping(split:true);
            int open=v.S.Retail.List.Count,planned=v.F.Day;
            Check(tour.Block==""&&tour.Picks.Length>0&&tour.Left+tour.Picks.Length==open&&
                tour.Receipt.Grams<=180000&&tour.Receipt.Millilitres<=300000,"großer Rundgang "+tour.Block);
            Accept(v.StartShopping(tour));v.Advance(.4);v=Reload(v);Drain(v);
            var receipt=v.TillQuote();
            // A round that ends after midnight pays the prices of the new day: offer days may begin or end.
            Check(receipt.Lines.Select(l=>(l.Key,l.Units)).SequenceEqual(tour.Receipt.Lines.Select(l=>(l.Key,l.Units)))&&
                (v.F.Day!=planned||receipt.Lines.SequenceEqual(tour.Receipt.Lines))&&receipt.Lines.All(l=>paid.Add(l.Key)),"Kasse oder doppelte Ware");
            decimal cash=v.F.Money;Accept(v.PayAtTill(receipt));
            Check(v.F.Money==cash-receipt.Cost&&v.S.Retail!.List.Count==tour.Left,"Rest oder Geldfluss");
            total+=receipt.Cost;
            var freight=v.EstimateHaul(null,false);
            Check(freight.Block==""&&freight.Loads.Sum(l=>l.Units)==tour.Picks.Length,"Heimwege "+freight.Block);
            trips+=freight.Loads.Length;Accept(v.CollectGoods());
            for(int i=0;i<12000&&v.Busy;i++){v.Advance(1);if(i%471==0)v=Reload(v);}
            Check(!v.Busy&&v.PendingPurchase==null,"Großbestellung unterwegs");
            v=Reload(v);
        }
        Check(paid.SetEquals(Valley.RangeGoods.Keys)&&v.S.Retail!.Shelves.Count==all.Length&&
            v.S.Retail.Shelves.Values.All(l=>l.Sold==1&&l.Received==1)&&v.S.Retail.Shelves.Values.Sum(l=>l.Income)==total,"Saldo der gesamten Liste");
        Console.WriteLine($"OK MARKTLISTE · {paid.Count} unterschiedliche Artikel, {tours} Rundgänge, {trips} Handtransporte, je ein Verkauf und Wareneingang");
    }
    internal static void DockShift(){
        var v=Valley.Create(263);
        const string product="compost";
        int stock=v.InStore(product);
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Einkaufswagen));
        Accept(v.FetchItem(product,3));Drain(v);
        Walk(v,v.Hall.Checkout);Accept(v.PayAtTill(v.TillQuote()));Accept(v.Hire());
        var paid=v.PendingPurchase!;
        decimal cash=v.F.Money;
        Accept(v.AssignPickup(paid,0,false,false));
        Wait(v,()=>v.Player.At==v.Hall.Dock&&v.Player.Work>.1);
        Check(!v.AssignPickup(paid,0,true,true).Ok,"Keine zweite Person am selben Auftrag");
        v=Reload(v);
        Check(!v.PausePickup(paid,0,0,0).Ok,"Alter Beleg nach Laden");
        var order=v.PendingPurchase!;
        Accept(v.PausePickup(order,0,0,0));Accept(v.AssignPickup(order,0,true,true));
        Check(!v.PausePickup(order,0,0,0).Ok&&v.S.Trips==1,"Früherer Träger kann Fahrt nicht stoppen");
        Wait(v,()=>order.OnBoard>0);
        Check(!v.PausePickup(order,0,1,0).Ok&&!v.AssignPickup(order,0,false,true).Ok,"Verladung vor altem Klick");
        int first=order.OnBoard;
        Accept(v.PausePickup(order,0,1,first));
        v=Reload(v);Drain(v);
        var second=v.PendingPurchase!;
        Check(first is >0 and <3&&second.Delivered==first&&v.InStore(product)==stock+first&&
            !v.AssignPickup(second,0,false,true).Ok,"Rest am richtigen Abholort");
        Accept(v.AssignPickup(second,first,false,true));Drain(v);v=Reload(v);
        Check(v.InStore(product)==stock+3&&v.PendingPurchase==null&&v.F.Money==cash&&v.S.Trips==1,
            "Ein Einkauf, zwei Träger und eine gebuchte Schichtfahrt");
        Console.WriteLine("OK RAMPENWECHSEL · vor Verladung an Mira, Nachlauf gesichert, Rest selbst entladen und Beleg nur einmal bezahlt");
    }

    static void ResumePurchase(){
        // A cart fits the three paid bags. Only two fit on the first walk home.
        var v=Valley.Create(263);
        const string key="compost";
        int shelf=v.OnShelf(key),stock=v.InStore(key);
        decimal price=3*v.ShelfPrice(key,1);
        Accept(v.SaveBasket([new(key,4)]));
        Walk(v,v.Hall.Service);
        Accept(v.TakeCart(CartSize.Einkaufswagen));
        Accept(v.SetCartLimit(price));
        var route=v.PlanShopping(split:true);
        Check(route.Left==1&&route.Picks.Single()==new BasketLine(key,3),"Einkaufsgrenze");
        var temp=Directory.CreateTempSubdirectory("Bloom-Markt-");
        try{
            var store=new ValleyStore(temp.FullName);
            store.Create(1,v);
            int restarts=0;
            void Resume(int held,bool paid,int carried=0,int received=0){
                var before=ValleyStore.Encode(v);
                store.Save(1,v);
                store=new ValleyStore(temp.FullName);
                v=store.Load(1);
                restarts++;
                var shop=v.S.Retail!;
                decimal cost=paid?price:0;
                Check(!store.Recovered&&ValleyStore.Encode(v).SequenceEqual(before),"Abweichender Ladestand "+restarts);
                Check(v.F.Money==32-cost&&shop.Capital==240+cost+v.VillageTakings&&shop.List.Single()==new BasketLine(key,paid?1:4),
                    "Kassensaldo oder Restliste "+restarts);
                Check(v.InCart(key)==held&&v.OnShelf(key)==shelf-held-(paid?3:0)-v.VillageBought(key)-v.VillageHeld(key)&&
                    v.InStore(key)==stock+received,"Besitz nach Neustart "+restarts);
                if(paid){
                    var item=shop.Shelves[key];
                    Check(item.Sold==3&&item.Income==price&&item.Received==received&&
                        shop.LastSlip!.Lines.Single()==new ReceiptLine(key,3,price),"Beleg "+restarts);
                }
                if(paid&&received<3)
                    Check(v.PendingPurchase is {InHall:true} order&&order.Total()==3&&
                        order.OnBoard==carried&&order.Delivered==received,"Teilübergabe "+restarts);
                else Check(v.PendingPurchase==null,"Unerwarteter Abholauftrag "+restarts);
            }
            Accept(v.StartShopping(route));
            Wait(v,()=>v.Player.Work>0);Resume(0,false);
            Wait(v,()=>v.InCart(key)==3);Resume(3,false);
            Drain(v);Resume(3,false);
            var quote=v.TillQuote();
            Accept(v.PayAtTill(quote));Resume(0,true);
            var paidState=ValleyStore.Encode(v);
            Check(!v.PayAtTill(quote).Ok&&!v.StartShopping(route).Ok&&paidState.SequenceEqual(ValleyStore.Encode(v)),
                "Wiederholte Bestätigung nach dem Bezahlen");
            Accept(v.CollectGoods());
            Wait(v,()=>v.Player.At==v.Hall.Dock&&v.Player.Work>0);Resume(0,true);
            v.Cancel();Drain(v);Resume(0,true);
            Accept(v.CollectGoods());
            Wait(v,()=>v.PendingPurchase?.OnBoard==2);Resume(0,true,2);
            v.Cancel();
            Wait(v,()=>v.Player.At==v.Home.Door&&v.Player.Work>0);Resume(0,true,2);
            Drain(v);Resume(0,true,0,2);
            Accept(v.CollectGoods());
            Wait(v,()=>v.PendingPurchase?.OnBoard==1);Resume(0,true,1,2);
            Drain(v);Resume(0,true,0,3);
            Check(!v.CollectGoods().Ok&&!v.PayAtTill(quote).Ok,"Doppelter Bezug nach Entladung");
            Resume(0,true,0,3);
            Console.WriteLine($"OK MARKTNEUSTART · {restarts} Ladestände, zwei Wege, drei Beutel, ein Restposten, eine Zahlung");
        }finally{temp.Delete(true);}
    }

    static void MarketTours(){
        var v=Valley.Create(263);
        Accept(v.SaveBasket([new("compost",1),new("pea",1)]));
        Check(!v.StartShopping(v.PlanShopping()).Ok&&v.Cart==null,"Fernentnahme");
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));
        Check(!v.SetCartLimit(13.499m).Ok&&!v.SetCartLimit(-1).Ok,"ungültiges Budget");
        Accept(v.SetCartLimit(13.49m));v=Reload(v);
        var below=v.PlanShopping(split:true);
        Check(v.Cart?.Limit==13.49m&&v.PlanShopping().Block!=""&&below.Left==1&&below.Picks.Single().Key=="compost"&&
            below.Receipt.Cost<13.50m&&below.Block=="","Budget einen Cent zu knapp");
        Invalid(v,w=>w.S.Retail!.Cart=w.Cart! with{Limit=-1m});
        Accept(v.SetCartLimit(13.50m));
        var before=ValleyStore.Encode(v);var run=v.PlanShopping();
        Check(run.Block==""&&run.Picks.Length==2&&run.Left==0&&run.Path[^1]==v.Hall.Checkout&&
            run.Receipt.Cost==13.50m&&run.Minutes>0&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau verändert Welt");
        Cell at=v.Player.At;double metres=0;
        foreach(var cell in run.Path){
            Check(v.Map.Edge(at,cell),"Weg durch Regal");metres+=Math.Sqrt(Math.Pow(cell.X-at.X,2)+Math.Pow(cell.Z-at.Z,2));at=cell;
        }
        Check(Math.Abs(metres-run.Metres)<.01,"Weglänge");
        Check(!v.StartShopping(run with{Picks=[new("pea",24)]}).Ok,"geänderte Wunschmenge");
        Accept(v.StartShopping(run));
        Check(!v.StartShopping(run).Ok&&!v.Order("walk",v.Home.Door).Ok&&
            !v.Checkout(v.QuoteBasket([new("pea",1)])).Ok,"zweiter Auftrag springt dazwischen");
        Invalid(v,w=>w.Player.Jobs[1]=w.Player.Jobs[0]);
        Invalid(v,w=>w.Player.Jobs[^1]=new("walk",w.Home.Door));
        Invalid(v,w=>w.Player.Jobs[0]=w.Player.Jobs[0] with{Goal=w.Hall.Checkout});
        Invalid(v,w=>{int i=w.Player.Jobs.FindIndex(j=>j.K=="compost");w.Player.Jobs[i]=w.Player.Jobs[i] with{Units=3};});
        Wait(v,()=>v.Player.Work>0);v=Reload(v);
        Wait(v,()=>v.Cart!.Lines.Count==1);v.Cancel();Drain(v);v=Reload(v);
        Check(v.Cart!.Lines.Count==1&&v.F.Money==32&&v.S.Retail!.List.Count==2&&!v.StartShopping(run).Ok,"Teilergebnis verloren");
        var rest=v.PlanShopping();
        Check(rest.Picks.Length==1&&rest.Picks[0].Key!=v.Cart.Lines[0].Key,"doppelt entnommen");
        Accept(v.StartShopping(rest));Wait(v,()=>v.Player.Next!=null);v=Reload(v);Drain(v);
        Check(v.Player.At==v.Hall.Checkout&&v.PendingPurchase==null&&v.F.Money==32&&v.TillQuote().Cost==13.50m,"Kassenpflicht");
        var ok=v.TillQuote();Accept(v.SetCartLimit(13.49m));
        Check(!v.PayAtTill(ok).Ok&&v.F.Money==32&&v.S.Retail!.List.Count==2,"veraltete Bestätigung über Limit");
        Accept(v.SetCartLimit(null));
        Accept(v.PayAtTill(v.TillQuote()));Check(v.S.Retail!.List.Count==0&&v.F.Money==18.50m,"offene Posten");
        Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.InStore("compost")==1&&v.FreeSeed("pea")==1,"Entladung nach Stopp");
        v=Valley.Create(263);v.F.Money=500;
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));Accept(v.FetchItem("pea",4));Drain(v);
        Accept(v.SaveBasket([new("pea",6)]));Accept(v.SetCartLimit(v.ShelfPrice("pea",5)));
        var fifth=v.PlanShopping(split:true);
        Check(fifth.Left==1&&fifth.Picks.Single()==new BasketLine("pea",1)&&fifth.Receipt.Cost==v.ShelfPrice("pea",5),"Rabatt und Teilbudget");
        v=Valley.Create(263);v.F.Money=500;
        Accept(v.SaveBasket([new("compost",3)]));
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));
        Check(v.SuggestedCart(0)==CartSize.Einkaufswagen&&v.PlanShopping().Block!="","Überladung");
        var split=v.PlanShopping(split:true);
        Check(split.Left==1&&split.Picks.Single()==new BasketLine("compost",2)&&split.Receipt.Grams==6400&&split.Block=="","Teilmenge");
        Accept(v.StartShopping(split));Drain(v);
        Accept(v.PayAtTill(v.TillQuote()));Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.S.Retail!.List.Single()==new BasketLine("compost",1)&&v.InStore("compost")==2,"falscher Rest");
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));
        Accept(v.SaveBasket([new("compost",16)]));
        Accept(v.TakeCart(CartSize.Plattformwagen));
        Check(v.PlanShopping().Left==2,"fehlender Nachschub");
        Accept(v.SaveBasket([new("lamp",1)]));v.F.Money=1;
        Check(!v.StartShopping(v.PlanShopping()).Ok&&v.Cart!.Lines.Count==0,"fehlendes Geld");
        v=Valley.Create(884);v.F.Money=200;
        Accept(v.SaveBasket([new("pea",1)]));Accept(v.Stake(new(0,"shed",new(0,3),0,0)));
        var site=v.S.Sites.Single(b=>b.Kind=="yard");
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Plattformwagen));
        var phase=v.PlanShopping(site.Id,nextOnly:true);
        Check(phase.Picks.ToHashSet().SetEquals(v.ShoppingFor(site.Id,true))&&phase.Receipt.Cost<66,"Phasenbedarf");
        var all=v.PlanShopping(site.Id);Check(all.Receipt.Cost==66&&all.Block=="","Materialbedarf "+all.Block);
        Accept(v.StartShopping(all));Wait(v,()=>v.Player.Work>0);v=Reload(v);Drain(v);
        Check(v.Cart!.Yard==site.Id&&v.Player.At==v.Hall.Checkout,"Bauziel");
        var inCart=v.PlanMaterials(site.Id,false,0);
        Check(inCart.Order.Length==0&&inCart.Cost==66&&inCart.Lines.All(r=>r.Cart==r.Buy),"Marktwagen noch unbezahlt");
        Accept(v.PayAtTill(v.TillQuote(site.Id)));Accept(v.CollectGoods());Drain(v);Accept(v.Assemble(site.Id));Drain(v);v=Reload(v);
        Check(v.F.Money==134&&v.By(site.Id)?.Kind=="shed"&&v.S.Retail!.List.Single()==new BasketLine("pea",1),"Bau und eigene Liste");
        Console.WriteLine("OK RUNDGANG · Vorschau, Regalfolge, Manipulation, Abbruch, Restmenge, Teilladung, Wagenlimit, Rabatt, Kasse und Schuppen für 66 €");
    }
    internal static void MaterialChecks(){
        var v=Valley.Create(884);
        Accept(v.SaveBasket([new("pea",1)]));
        Accept(v.Stake(new(0,"shed",new(0,3),0,0)));
        int id=v.S.Sites.Single(b=>b.Kind=="yard").Id;
        var before=ValleyStore.Encode(v);
        var first=v.PlanMaterials(id,true,0);
        decimal unit=v.ShelfPrice("stoff.stein",1);
        Check(first is {Covered:1,Steps:1}&&first.Cost==unit*2&&first.Draft==first.Cost,"Fundament");
        Check(v.PlanMaterials(id,false,32.01m).Lines.Length==0&&v.PlanMaterials(id,false,.001m).Lines.Length==0&&
            v.PlanMaterials(-1,false,0).Order.Length==0,"ungültige Rücklagen und Bauziel");
        for(int cents=0;cents<=3200;cents++){
            decimal budget=cents/100m;
            var p=v.PlanMaterials(id,false,32-budget);
            Check(p.Cost==66&&p.Draft<=budget&&p.Draft==p.Lines.Sum(r=>r.Proposed*r.UnitPrice)&&
                p.Lines.All(r=>r.Proposed<=r.Buy&&r.Proposed<=r.Shelf)&&
                p.Lines.Single(r=>r.Key=="stoff.stein").Proposed==Math.Min(2,(int)(budget/unit)),"Rücklage "+budget);
        }
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau verändert Welt");
        var half=v.PlanMaterials(id,false,32-2*unit+.01m);
        Check(half.Covered==0&&half.Order.Single()==new BasketLine("stoff.stein",1),"ein Cent zu wenig");
        var guarded=v.QuoteForSite(id,half.Order,32-unit);
        Check(guarded.Block==""&&v.QuoteForSite(id,half.Order,-1).Block!="","Rücklage am Schalter");
        v.F.Money=31.99m;
        Check(!v.Checkout(guarded).Ok&&v.PendingPurchase==null&&v.F.Money==31.99m,"Rücklage erneut prüfen");
        v.F.Money=32;
        var draft=v.QuoteForSite(id,half.Order);
        v.F.Money=unit-.01m;Check(!v.Checkout(draft).Ok&&v.PendingPurchase==null,"veraltete Bestätigung");
        v.F.Money=32;Accept(v.Checkout(draft));
        var pending=v.PlanMaterials(id,true,0);
        Check(pending.Order.Length==0&&pending.Lines.Single() is {Delivery:1,Buy:1},"Zulauf");
        Accept(v.CollectGoods());Wait(v,()=>v.PendingPurchase?.OnBoard==1);
        v=Reload(v);Check(v.PlanMaterials(id,true,0).Lines.Single().Delivery==1,"unterwegs");
        Drain(v);v=Reload(v);
        var rest=v.PlanMaterials(id,true,0);
        Check(rest.Lines.Single() is {Local:1,Buy:1,Proposed:1}&&rest.Draft==unit,"Teilmenge");
        Accept(v.Checkout(v.QuoteBasket(rest.Order)));Accept(v.CollectGoods());Drain(v);
        var home=v.PlanMaterials(id,true,0);
        Check(home.Lines.Single() is {Home:1,Local:1,Buy:0}&&home.Draft==0,"Hofbestand");
        Accept(v.MoveParts(v.QuoteTransfer(id,nextOnly:true),nextOnly:true));Drain(v);
        Accept(v.Assemble(id,false));Drain(v);v=Reload(v);
        Check(v.ConstructionPlan(v.By(id)!).Step==1&&v.F.Money==32-unit*2&&v.S.Retail!.List.Single()==new BasketLine("pea",1),"Montage und persönliche Liste");
        Console.WriteLine("OK MATERIALPLAN · 3.201 Budgets, Centgrenze, Teilkauf, Hauslager, offene Fahrt, Laden und Montage");
    }
    static void Make(string kind){
        var v=Valley.Create(884);int capacity=v.Capacity;
        var plan=new Site(0,kind,new(0,3),0,0);
        Accept(v.Stake(plan));v=Reload(v);
        var yard=v.S.Sites.Single(b=>b.Kind=="yard");int id=yard.Id;
        var c=v.ConstructionPlan(yard);
        Check(c.Saving>0&&v.F.Money==32&&v.Capacity==capacity&&!v.Assemble(id).Ok,"Planung "+kind);
        v.F.Money=500;
        var rows=v.ShoppingFor(id);var quote=v.QuoteForSite(id,rows);
        var budget=v.PlanMaterials(id,false,0);
        Check(budget.Covered==3&&budget.Draft==quote.Cost&&budget.Order.SequenceEqual(rows),"Gesamtbedarf "+kind);
        Check(quote.Cost==c.Materials&&rows.Length==c.Parts.Length,"Stückliste");
        if(kind=="stand"){
            Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Plattformwagen));
            foreach(var l in rows){Accept(v.FetchItem(l.Key,l.Units));Drain(v);}
            Walk(v,v.Hall.Checkout);Accept(v.PayAtTill(v.TillQuote(id)));
        }else Accept(v.Checkout(quote));
        Check(!v.Assemble(id).Ok&&!v.CanRemoveSite(id).Ok&&!v.Checkout(quote).Ok,"Ware im Markt");
        Accept(v.CollectGoods(repeat:false));Drain(v);v=Reload(v);
        if(v.PendingPurchase!=null){Accept(v.CollectGoods());Drain(v);v=Reload(v);}
        Check(v.ConstructionPlan(yard).Parts.All(p=>p.Staged==p.Need&&p.Home==0),"Lieferziel");
        Invalid(v,w=>w.S.Retail!.Works![id].Delivered[rows[0].Key]++);
        Accept(v.Assemble(id,false));Wait(v,()=>v.Player.Work>0);v=Reload(v);Drain(v);v=Reload(v);
        Check(v.ConstructionPlan(yard).Step==1,"Teilbau");
        Accept(v.Assemble(id,false,true));Drain(v);
        var back=v.QuoteTransfer(id,true);Accept(v.MoveParts(back));Wait(v,()=>v.PendingPurchase?.OnBoard>0);
        v=Reload(v);v.Cancel();Drain(v);v=Reload(v);
        if(v.PendingPurchase!=null){Accept(v.EndTransfer());Accept(v.MoveParts(v.QuoteTransfer(id,true)));Drain(v);}
        Check(v.ConstructionPlan(yard).Parts.All(p=>p.Home==p.Need&&p.Staged==0),"Rückweg");
        Accept(v.MoveParts(v.QuoteTransfer(id)));Wait(v,()=>v.PendingPurchase?.OnBoard>0);v=Reload(v);Drain(v);
        Accept(v.Assemble(id));Drain(v);v=Reload(v);
        // A multi-day site acquires its building date on the final installation.
        int completed=v.F.Day==1?0:v.F.Day;
        Check(v.By(id)==plan with{Id=id,BuiltDay=completed}&&v.F.Money==500-c.Materials&&rows.All(r=>v.InStore(r.Key)==0)&&
            (kind!="shed"||v.Capacity==capacity+40),"Fertigstellung "+kind);
    }
}
