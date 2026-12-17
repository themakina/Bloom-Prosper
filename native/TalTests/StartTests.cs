using Bloom;
using Tal;

// Der Weg vom leeren Hof zum ersten Verkauf und weiter zum laufenden Hof: Die Auskunft über den nächsten Schritt
// muss auf jedem Hof bis zum Erlös und durch den Hofaufbau führen und darf selbst nichts verändern.
static class StartTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Erster Verkauf · "+detail);}
    static void Accept(Result r)=>Check(r.Ok,r.Message);
    static void Work(Valley v){
        for(int i=0;i<40000&&v.Busy;i++)v.Advance(.05);
        Check(!v.Busy,"Auftrag nicht abgeschlossen · "+v.Message);
        v.Observe();
    }
    // Wie im Spiel beginnt die Beobachtung mit dem Laden des Hofs.
    static Valley Farm(uint seed=263,bool male=false){var v=Valley.Create(seed,male?"Karl":"Mara",male);v.BeginObserving();return v;}
    static Valley Reload(Valley v){v=ValleyStore.Decode(ValleyStore.Encode(v));v.BeginObserving();return v;}

    // Führt genau den Handgriff aus, den die Auskunft nennt. Mehr weiß dieser Spieler nicht.
    // Ohne wait klickt er weiter, solange es etwas anzuklicken gibt, und wartet erst bei einer Wartestufe.
    static void Follow(Valley v,StartStep step,bool wait=true){
        Check(v.NextStep()==step,"Auskunft schwankt ohne Änderung");
        switch(step.Tool){
            case "hoe":Accept(v.Order("hoe",v.BedSpot() ?? throw new Exception("Erster Verkauf · keine freie Wiese")));break;
            case "sow":
                string seed=v.F.Seeds.Keys.First(k=>Valley.Content.Crop(k)&&v.FreeSeed(k)>0);
                Accept(v.Order("sow",v.By(step.Site)!.At,seed));break;
            case "water":Accept(v.Order("water",v.By(step.Site)!.At));break;
            case "harvest":Accept(v.Order("harvest",v.By(step.Site)!.At));break;
            case "weed":Accept(v.Order("weed",v.By(step.Site)!.At));break;
            case "coop":
                // Im Stall erledigt der Spieler den einen Handgriff, den das Fenster hervorhebt. Der Stall nimmt je Gang eine Arbeit an.
                var flock=v.S.Flocks.Single(f=>f.Id==step.Site);
                if(step.Stage==StartStage.Eggs){
                    Check(flock.Feed==flock.Need&&flock.Water==flock.Need||v.S.Flocks.All(f=>f.Feed==f.Need&&f.Water==f.Need||
                        (f.Need-f.Feed<=0||v.F.Items["wheat"]<f.Need-f.Feed)&&(f.Need-f.Water<=0||v.S.Water.Can+v.S.Water.Well<f.Need-f.Water)),"Eier vor der Versorgung genannt");
                    Accept(v.Poultry(flock.Id,"collect"));break;
                }
                Check(step.Stage==StartStage.Coop&&(flock.Feed<flock.Need||flock.Water<flock.Need),"Stall ohne Bedarf");
                if(flock.Feed<flock.Need&&v.F.Items["wheat"]>=flock.Need-flock.Feed)Accept(v.Poultry(flock.Id,"feed"));
                else if(flock.Water<flock.Need&&v.S.Water.Can+v.S.Water.Well>=flock.Need-flock.Water)Accept(v.Poultry(flock.Id,"water"));
                Check(v.Player.Jobs.Count>0,"Im Stall ließ sich nichts auffüllen");break;
            case "rest":Accept(v.Finish());v.Observe();return;
            // „Vlies legen“ öffnet die Kette beim Vlies mit den genannten Beeten im Vorschlag. Gebucht wird nach dem Prüfschritt.
            case "chain":
                var fleece=v.FleeceOffer(step.Units);
                Check(step.Stage==StartStage.Frost&&fleece.Ok&&fleece.Sites.Contains(step.Site),"Vlies ohne Angebot · "+fleece.Reason);
                Accept(v.ConfirmFleece(fleece));break;
            case "shop":
                if(step.Stage==StartStage.Pickup){Accept(v.CollectGoods());break;}
                if(step.Item!=""){
                    // Wie im Fachmarkt: Die empfohlene Menge liegt als Entwurf auf der Liste, bezahlt wird mit dem eigenen Klick.
                    Check(step.Stage is StartStage.Buy or StartStage.SeedShop or StartStage.Fodder&&step.Units>0,"Einkauf ohne Menge");
                    var basket=v.QuoteBasket([new(step.Item,step.Units)]);
                    Check(basket.Block=="","Einkauf gesperrt · "+basket.Block);
                    Accept(v.Checkout(basket));return;
                }
                if(step.Stage==StartStage.SeedShop){Accept(v.Game.Gift());return;}
                var lot=v.S.Lots.Where(l=>v.Uncommitted(l)>0).OrderBy(l=>l.Until).First();
                int units=Math.Min(v.AvailableStock(lot.K,lot.Q),v.TransportLimit(false));
                Accept(v.Ship(v.Offer(v.Market.Id,lot.K,lot.Q,units) ?? throw new Exception("Erster Verkauf · kein Angebot am Dorfmarkt")));break;
            default:Check(step.Waiting&&v.Busy,"Warten ohne laufende Arbeit · "+step.Stage);wait=true;break;
        }
        if(wait)Work(v);
    }

    static void Stages(){
        var v=Farm();
        var saved=ValleyStore.Encode(v);
        var first=v.NextStep();
        Check(first is {Stage:StartStage.Bed,Tool:"hoe",Waiting:false}&&!v.HasSold&&v.BedSpot() is {} spot&&
            v.InspectBeds([spot]).Ready.Count==1&&v.StillCurrent(new(1,0,"",0,BulletinKind.Farm)),"Start ohne Beet");
        Check(ValleyStore.Encode(v).SequenceEqual(saved),"Auskunft verändert den Hof");
        Cell p=v.BedSpot()!.Value;
        Check(v.Area("harvest",p,p) is {Ok:false} none&&none.Message.Contains("„Beete“"),"Ernten ohne Beet nennt keinen Weg");
        Accept(v.Order("hoe",p));
        Check(v.NextStep() is {Stage:StartStage.BedWork,Waiting:true}&&v.BedSpot()!=p,"Arbeit am Beet");
        Work(v);
        var seed=v.NextStep();
        Check(seed is {Stage:StartStage.Seed,Tool:"sow"}&&seed.Site==v.F.Tiles.Single().Id,"Freies Beet");
        // Die Karte zur Aussaat gilt, bis zum ersten Mal gesät ist.
        var sowing=v.Notices.First(n=>n is {Kind:BulletinKind.Discovery,Path:"sow"});
        Check(!sowing.Read&&v.StillCurrent(sowing),"Karte zur ersten Aussaat");
        Check(v.Order("harvest",p) is {Ok:false} bare&&bare.Message.Contains("„Saatgut“")&&
            v.Order("water",p) is {Ok:false} idle&&idle.Message.Contains("Aussaat"),"Leeres Beet erklärt die Reihenfolge");
        Accept(v.Order("sow",p,"radish"));
        Check(v.NextStep().Stage==StartStage.SowWork,"Aussaat läuft");
        Work(v);
        Check(v.NextStep() is {Stage:StartStage.Water,Tool:"water"}&&
            v.Order("harvest",p) is {Ok:false} early&&early.Message.Contains("mindestens 2 Nächte"),"Durstige Saat und Wartezeit");
        Check(v.Order("sow",p,"radish") is {Ok:false} taken&&taken.Message=="Hier wächst schon Radieschen. Wähle ein freies Beet.","Belegtes Beet nennt die Kultur");
        Check(v.Notices.First(n=>n.Kind==BulletinKind.Supply) is {Text:var one}&&one.StartsWith("1 Beet braucht Wasser"),"Einzahl in der Meldung");
        var thirsty=v.Notices.First(n=>n.Kind==BulletinKind.Supply);
        var unlocked=v.Notices.First(n=>n is {Kind:BulletinKind.Discovery,Path:"sow"});
        Check(v.StillCurrent(thirsty)&&!v.StillCurrent(unlocked),"Erledigte Freischaltung bleibt als Karte stehen");
        // Der kostenlose Weg bleibt auch bei einer lieferbaren Fehlmenge verfügbar.
        var dry=Reload(v);dry.S.Water.Can=0;dry.S.Water.Well=0;
        Check(dry.NextStep() is {Stage:StartStage.DryWell,Tool:"rest"} free&&!free.Detail.Contains("Wasserlieferung"),"Leerer Brunnen");
        dry.S.Dry=new DryLedger{Rule=2,Table=80};
        decimal cash=dry.F.Money;
        Check(dry.NextStep() is {Stage:StartStage.DryWell,Tool:"rest"} help&&help.Detail.Contains("Wasserlieferung")&&
            dry.F.Money==cash&&dry.S.Water.Well==0,"Lieferhinweis bucht nichts");
        dry.F.Money=0;
        Check(!dry.NextStep().Detail.Contains("Wasserlieferung"),"Kein kostenpflichtiger Rat ohne Etat");
        Accept(v.Order("water",p));
        Check(v.NextStep().Stage==StartStage.WaterWork&&!v.StillCurrent(thirsty),"Gießen läuft");
        Work(v);
        Check(v.NextStep() is {Stage:StartStage.Grow,Tool:"rest"} grow&&grow.Detail.Contains("in 2 Nächten")&&!v.StillCurrent(thirsty),"Wachstum");
        // Wer nebenher ein zweites Beet anlegt, kann erst nach der Arbeit ruhen. Danach ist das neue Beet an der Reihe.
        var extra=Reload(v);
        Accept(extra.Order("hoe",extra.BedSpot()!.Value));
        Check(extra.NextStep() is {Stage:StartStage.Work,Waiting:true}&&extra.PlanRest(extra.F.Day+1,420)==null,"Ruhe während der Arbeit");
        Work(extra);
        Check(extra.NextStep() is {Stage:StartStage.Seed}&&extra.PlanRest(extra.F.Day+1,420)!=null,"Freies zweites Beet");
        for(int night=0;night<8&&!v.F.Tiles[0].Ready;night++){
            var step=v.NextStep();
            Check(step.Stage is StartStage.Grow or StartStage.Water,"Wartezeit · "+step.Stage);
            Follow(v,step);
        }
        var ripe=v.NextStep();
        Check(ripe is {Stage:StartStage.Ripe,Tool:"harvest"}&&v.Notices.First(n=>n.Kind==BulletinKind.Harvest) is {Text:var crop} harvest&&
            crop.StartsWith("1 Beet ist erntereif")&&v.StillCurrent(harvest),"Erntereife");
        Accept(v.Order("harvest",p));
        Check(v.NextStep().Stage==StartStage.HarvestWork&&!v.StillCurrent(v.Notices.First(n=>n.Kind==BulletinKind.Harvest)),"Ernte läuft");
        Work(v);
        var stock=v.NextStep();
        Check(stock is {Stage:StartStage.Stock,Tool:"shop"}&&stock.Detail.StartsWith("1 Stück liegt im Haus.")&&stock.Detail.Contains("„Zum Markt bringen“"),"Ware im Haus");
        // Mit offener Arbeit nimmt der Markt keinen Auftrag an. Dann heißt der nächste Schritt warten.
        var queued=Reload(v);
        Accept(queued.Order("hoe",queued.BedSpot()!.Value));
        var lot=queued.S.Lots.Single();
        Check(queued.NextStep() is {Stage:StartStage.Work,Waiting:true}&&queued.Offer(queued.Market.Id,lot.K,lot.Q,lot.N)==null,"Verkauf während der Arbeit");
        var item=v.S.Lots.Single();
        Accept(v.Ship(v.Offer(v.Market.Id,item.K,item.Q,item.N)!));
        Check(v.NextStep() is {Stage:StartStage.Selling,Waiting:true}&&!v.HasSold,"Verkaufsweg");
        Work(v);
        Check(v.HasSold&&v.F.Money>32&&v.NextStep() is {Stage:StartStage.Expand,Tool:"hoe"},"Erlös und nächster Abschnitt");
        // Das Beet ist wieder frei und Saat ist da. Die Karte zur ersten Aussaat kehrt trotzdem nicht zurück.
        Check(v.Possibilities().Any(e=>e.Key=="sow"&&e.Ready)&&!v.StillCurrent(sowing)&&v.StillCurrent(new(1,0,"Neu",0,BulletinKind.Discovery,"sale"))==v.Possibilities().Any(e=>e.Key=="sale"&&e.Ready),
            "Karte zur Aussaat nach der ersten Aussaat");
        // Was sich erledigt hat, zählt nicht mehr als ungelesen: gesät, gegossen und geerntet. Die Einträge bleiben im Verlauf.
        // Neue Möglichkeiten und Auszeichnungen bleiben ungelesen, bis der Spieler sie ansieht.
        var unread=v.Notices.Where(n=>!n.Read).ToList();
        Check(v.Notices.Count(n=>n.Read&&n.Kind is BulletinKind.Harvest or BulletinKind.Supply)>=2&&v.Notices.Single(n=>n.Path=="sow").Read&&
            unread.Count>0&&unread.All(n=>n.Kind is BulletinKind.Discovery or BulletinKind.Honour)&&unread.Any(n=>n.Kind==BulletinKind.Honour),
            "Erledigte Hinweise zählen als ungelesen · "+string.Join(" | ",unread.Select(n=>n.Kind+" "+n.Path)));
        // Rückmeldungen eigener Handgriffe bleiben im Verlauf, zählen aber nicht als ungelesen.
        var log=Farm();
        Check(log.AddNotice("4 m² Garten geplant",BulletinKind.Farm,read:true)&&log.Notices[0].Read&&
            !log.AddNotice("4 m² Garten geplant",BulletinKind.Farm,read:true)&&log.Notices[0] is {Count:2,Read:true}&&
            log.AddNotice("Brunnen prüfen",BulletinKind.Supply,0,"water")&&!log.Notices[0].Read&&log.Notices.Count(n=>!n.Read)==1,"Eigene Rückmeldung zählt als ungelesen");
        var mute=ValleyStore.Encode(log);
        Check(log.AddNotice("Hier gibt es noch kein Beet.",BulletinKind.Warning,read:true)&&log.Notices[0].Read&&ValleyStore.Encode(log).SequenceEqual(mute),"Abgelehnter Klick verändert den Spielstand");
        // Ohne Saat und ohne Kultur führt der Weg in den Handel: erst zum Geschenk, dann zum Kauf. Ohne Geld bleibt die Nacht.
        var seedless=Farm();
        Accept(seedless.Order("hoe",seedless.BedSpot()!.Value));Work(seedless);
        foreach(string key in seedless.F.Seeds.Keys.ToList())seedless.F.Seeds[key]=0;
        Check(seedless.NextStep() is {Stage:StartStage.SeedShop,Tool:"shop",Item:""},"Saatgut fehlt");
        Accept(seedless.Game.Gift());
        Check(seedless.NextStep() is {Stage:StartStage.Seed},"Geschenkte Saat");
        foreach(string key in seedless.F.Seeds.Keys.ToList())seedless.F.Seeds[key]=0;
        Check(seedless.NextStep() is {Stage:StartStage.SeedShop,Tool:"shop",Item:"radish",Units:1} buy&&buy.Detail.Contains("„Direkt bestellen“"),"Saatkauf nach dem Geschenk");
        seedless.F.Money=0;
        Check(seedless.NextStep() is {Stage:StartStage.Tomorrow,Tool:"rest"},"Ohne Geld und Geschenk bleibt die Nacht");
    }

    // Zweiter Abschnitt: vom ersten Verkauf zu drei Beeten, einem abgeholten Einkauf und vier verkauften Stück.
    // Liefert die Titel der Gießschritte. Bei Regen bleibt die Liste leer.
    static List<string> Growth(uint seed){
        var v=Farm(seed);
        while(!v.HasSold)Follow(v,v.NextStep());
        List<string> wet=[];
        // Durst geht vor Aussaat. Jeder Schritt nennt ein Beet, das noch keinen Auftrag hat.
        void Soak(){
            HashSet<int> sites=[];
            while(v.NextStep() is {Stage:StartStage.Water} thirsty){
                Check(sites.Add(thirsty.Site)&&sites.Count<=3,"Vorgemerktes Beet wird erneut zum Gießen genannt");
                wet.Add(thirsty.Title);Follow(v,thirsty,false);
            }
            if(sites.Count==0)return;
            Check(v.NextStep() is {Stage:StartStage.WaterWork,Waiting:true},"Gießen läuft auf allen Beeten");
            Follow(v,v.NextStep());
        }
        string Goals()=>string.Join(" ",v.GrowthGoals().Select(g=>$"{g.Key} {g.Have}/{g.Need}"));
        var saved=ValleyStore.Encode(v);
        Check(Goals()=="beds 1/3 supply 0/1 sales 1/4"&&!v.Established&&!v.HasBought&&
            v.NextStep() is {Stage:StartStage.Expand,Tool:"hoe",Title:"Lege 2 weitere Beete an"},"Ziele nach dem ersten Verkauf · "+Goals());
        Check(ValleyStore.Encode(v).SequenceEqual(saved),"Auskunft zum Hofaufbau verändert den Hof");
        // Vorgemerkte Beete zählen mit. Danach ist das abgeerntete Beet an der Reihe, noch während gehackt wird.
        Follow(v,v.NextStep(),false);
        Check(v.NextStep() is {Stage:StartStage.Expand,Title:"Lege ein weiteres Beet an"}&&v.F.Tiles.Count==1,"Zweites Beet vorgemerkt");
        Follow(v,v.NextStep(),false);
        var again=v.NextStep();
        Check(again is {Stage:StartStage.Seed,Tool:"sow"}&&again.Site==v.F.Tiles.Single().Id,"Aussaat während der Beetarbeit");
        Follow(v,again,false);
        Check(v.NextStep() is {Stage:StartStage.BedWork,Waiting:true,Title:var digging}&&digging.EndsWith("legt die Beete an"),"Beetarbeit vor der Aussaat");
        Follow(v,v.NextStep());
        Check(v.F.Tiles.Count==3&&Goals().StartsWith("beds 3/3"),"Drei Beete");
        Soak();
        // Mehrere Beete: Jeder Schritt nennt ein Beet, das noch keinen Auftrag hat.
        var sow=v.NextStep();
        Check(sow is {Stage:StartStage.Seed,Title:"Säe auf 2 freien Beeten aus"},"Zwei freie Beete · "+sow.Title);
        Follow(v,sow,false);
        var last=v.NextStep();
        Check(last is {Stage:StartStage.Seed,Title:"Säe auf dem freien Beet aus"}&&last.Site!=sow.Site,"Vorgemerktes Beet wird erneut genannt");
        Follow(v,last,false);
        Check(v.NextStep() is {Stage:StartStage.SowWork,Waiting:true},"Aussaat läuft auf allen Beeten");
        Follow(v,v.NextStep());
        Soak();
        // Der Einkauf: Die Auskunft empfiehlt Art und Menge, bezahlt wird nur durch den eigenen Befehl.
        var buy=v.NextStep();
        decimal cash=v.F.Money;
        Check(buy is {Stage:StartStage.Buy,Tool:"shop",Item:"radish",Units:>=1,Title:"Kaufe Saatgut nach"}&&buy.Detail.Contains("„Handel“")&&buy.Detail.Contains("„Direkt bestellen“")&&
            v.PendingPurchase==null,"Einkauf empfohlen · "+buy.Stage);
        saved=ValleyStore.Encode(v);
        var quote=v.QuoteBasket([new(buy.Item,buy.Units)]);
        Check(quote.Block==""&&ValleyStore.Encode(v).SequenceEqual(saved)&&v.F.Money==cash,"Entwurf im Fachmarkt kostet Geld");
        Portions(v);
        Follow(v,buy);
        var fetch=v.NextStep();
        Check(v.F.Money==cash-quote.Cost&&!v.HasBought&&fetch is {Stage:StartStage.Pickup,Tool:"shop"}&&fetch.Units==buy.Units&&fetch.Detail.Contains("„Abholung“")&&
            Goals().Contains("supply 0/1"),"Bezahlte Ware wartet am Fachmarkt");
        // Nach dem Laden gilt derselbe Schritt. Übernimmt Mira den Weg, heißt es warten.
        Check(Reload(v).NextStep()==fetch,"Abholung nach dem Laden");
        var staff=Reload(v);
        Accept(staff.Hire());Accept(staff.CollectGoods(true));
        Check(staff.NextStep() is {Stage:StartStage.PickupWork,Waiting:true,Title:var helper}&&helper.StartsWith(staff.Helper.Name),"Abholung durch Mira");
        Follow(v,fetch,false);
        Check(v.NextStep() is {Stage:StartStage.PickupWork,Waiting:true,Title:var carrier}&&carrier.StartsWith(v.Player.Name)&&!v.HasBought,"Abholung läuft");
        Follow(v,v.NextStep());
        Check(v.HasBought&&v.PendingPurchase==null&&Goals()=="beds 3/3 supply 1/1 sales 1/4"&&!v.Established&&v.FreeSeed(buy.Item)>=buy.Units,"Einkauf am Haus");
        v=Reload(v);
        Check(v.HasBought&&Goals()=="beds 3/3 supply 1/1 sales 1/4","Wareneingang nach dem Laden");
        // Bis zur Ernte bleibt nur die Nacht. Reife Beete werden zusammen vorgemerkt und in einem Gang verkauft.
        for(int night=0;night<8&&!v.F.Tiles.Any(t=>t.Ready);night++){
            Soak();
            var step=v.NextStep();
            Check(step.Stage==StartStage.Grow,"Wartezeit im Hofaufbau · "+step.Stage);
            Follow(v,step);
        }
        var ripe=v.NextStep();
        Check(ripe is {Stage:StartStage.Ripe,Title:"3 Beete sind erntereif"},"Drei reife Beete · "+ripe.Title);
        for(int i=0;i<3;i++)Follow(v,v.NextStep(),false);
        Check(v.NextStep() is {Stage:StartStage.HarvestWork,Waiting:true},"Ernte aller Beete läuft");
        Follow(v,v.NextStep());
        var stock=v.NextStep();
        Check(stock is {Stage:StartStage.Stock,Tool:"shop"}&&stock.Detail.StartsWith("3 Stück liegen im Haus."),"Drei Stück im Haus · "+stock.Detail);
        while(!v.Established){
            var step=v.NextStep();
            Check(step.Stage is StartStage.Stock or StartStage.Selling,"Verkauf im Hofaufbau · "+step.Stage);
            Follow(v,step);
        }
        Check(Goals()=="beds 3/3 supply 1/1 sales 4/4"&&v.GrowthGoals().All(g=>g.Met)&&v.F.Stats["sold"]>=Valley.StarterSales,"Hof läuft · "+Goals());
        // Danach bleibt nur noch die Routine. Ausbau und Einkauf werden nicht mehr angemahnt.
        v=Reload(v);
        Check(v.Established,"Laufender Hof nach dem Laden");
        for(int i=0;i<40&&v.F.Day<12;i++){
            var step=v.NextStep();
            Check(step.Stage is not (StartStage.Expand or StartStage.Buy or StartStage.Bed),"Routine nach dem Hofaufbau · "+step.Stage);
            Follow(v,step,false);
        }
        // Wer schon lange verkauft, gilt auch mit einem Beet und ohne Einkauf als eingespielt.
        var old=Farm();
        Accept(old.Order("hoe",old.BedSpot()!.Value));Work(old);
        old.F.Stats["revenue"]=90;old.F.Stats["sold"]=Valley.SeasonedSales-1;
        Check(old.HasSold&&!old.Established&&old.NextStep().Stage==StartStage.Expand,"Elf Verkäufe ohne Ausbau");
        old.F.Stats["sold"]=Valley.SeasonedSales;
        Check(old.Established&&!old.HasBought&&old.NextStep().Stage==StartStage.Seed,"Zwölf Verkäufe gelten als eingespielt");
        return wet;
    }

    // Empfohlene Kaufmenge: was den Beeten fehlt, höchstens aber, was am Regal liegt und die Kasse hergibt.
    // Der Entwurf, den die Zeile im Fachmarkt auf die Liste legt, muss sich mit einem Klick bezahlen lassen.
    static void Portions(Valley farm){
        Valley Bare(){
            var copy=Reload(farm);
            foreach(string key in copy.F.Seeds.Keys.ToList())copy.F.Seeds[key]=0;
            return copy;
        }
        StartStep Advice(Valley v,string item,int units,string detail){
            var step=v.NextStep();
            var basket=step.Item==""?null:v.QuoteBasket([new(step.Item,step.Units)]);
            Check(step.Stage==StartStage.Buy&&step.Item==item&&step.Units==units&&basket is {Block:""}&&step.Detail.Contains(Valley.Content.Goods[item].Name),
                $"{detail} · {step.Stage} {step.Item} {step.Units} {basket?.Block}");
            return step;
        }
        var tight=Bare();
        int beds=tight.F.Tiles.Count;
        decimal one=tight.ShelfPrice("radish",1),two=tight.ShelfPrice("radish",2);
        Check(beds==Valley.StarterBeds&&tight.F.Money>=tight.ShelfPrice("radish",beds),"Ausgangslage für die Kaufmenge");
        Advice(tight,"radish",beds,"Ohne Vorrat braucht jedes Beet eine Portion");
        tight.F.Seeds["radish"]=1;
        Advice(tight,"radish",beds-1,"Vorrat zählt mit");
        tight.F.Seeds["radish"]=beds+2;
        Advice(tight,"radish",1,"Mit vollem Vorrat bleibt eine Portion");
        tight.F.Seeds["radish"]=0;
        tight.F.Money=two;
        Advice(tight,"radish",2,"Kasse reicht genau für zwei Portionen");
        tight.F.Money=two-.01m;
        Advice(tight,"radish",1,"Kasse reicht für eine Portion");
        tight.F.Money=one;
        Advice(tight,"radish",1,"Kasse reicht genau für eine Portion");
        tight.F.Money=one-.01m;
        Check(tight.NextStep() is {Stage:StartStage.Grow,Item:""},"Einkauf ohne Geld empfohlen");
        // Das Dorf kauft am selben Regal. Was dort fehlt, empfiehlt die Auskunft nicht.
        var scarce=Bare();
        void Village(string key,int units){
            var shop=scarce.S.Retail??=new(){Since=scarce.F.Day};
            if(!shop.Shelves.TryGetValue(key,out var rack))shop.Shelves[key]=rack=new();
            decimal income=scarce.ShelfPrice(key,1)*units;
            rack.Village+=units;rack.VillageIncome+=income;shop.Capital+=income;
        }
        int shelf=scarce.OnDisplay("radish");
        Check(shelf>=beds,"Volles Regal zum Auftakt · "+shelf);
        Village("radish",shelf-2);
        Check(scarce.OnDisplay("radish")==2,"Zwei Portionen am Regal");
        var few=Advice(scarce,"radish",2,"Regal begrenzt die Menge");
        // Der knappe Stand ist ein gültiger Spielstand. Nach dem Laden gilt dieselbe Empfehlung.
        Check(Reload(scarce).NextStep()==few,"Knappes Regal nach dem Laden");
        Village("radish",2);
        var other=scarce.NextStep();
        Check(scarce.OnDisplay("radish")==0&&other is {Stage:StartStage.Buy,Units:>=1}&&other.Item!="radish"&&Valley.Content.Crop(other.Item)&&
            scarce.QuoteBasket([new(other.Item,other.Units)]).Block==""&&other.Detail.Contains(Valley.Content.Goods[other.Item].Name),
            "Ausverkaufte Sorte · "+other.Stage+" "+other.Item+" "+other.Units);
        // Dasselbe gilt für den Kauf vor dem ersten Verkauf, wenn das Saatgeschenk schon abgeholt ist.
        var early=Farm();
        Accept(early.Order("hoe",early.BedSpot()!.Value));Work(early);
        Accept(early.Order("hoe",early.BedSpot()!.Value));Work(early);
        Accept(early.Game.Gift());
        foreach(string key in early.F.Seeds.Keys.ToList())early.F.Seeds[key]=0;
        Check(early.NextStep() is {Stage:StartStage.SeedShop,Item:"radish",Units:2},"Zwei leere Beete ohne Saat");
        early.F.Money=one;
        Check(early.NextStep() is {Stage:StartStage.SeedShop,Item:"radish",Units:1} single&&early.QuoteBasket([new(single.Item,single.Units)]).Block=="",
            "Saatkauf über der Kasse");
        // Ein großes Feld auf einmal: Zwölf Beete brauchen mehr Saat, als die Kasse nach dem ersten Verkauf bezahlt.
        var field=Bare();
        for(int i=field.F.Tiles.Count;i<12;i++)Accept(field.Order("hoe",field.BedSpot()!.Value));
        Work(field);
        Accept(field.Game.Gift());
        foreach(string key in field.F.Seeds.Keys.ToList())field.F.Seeds[key]=0;
        int empty=field.F.Tiles.Count(t=>t.Crop=="");
        field.F.Money=20;
        var large=field.NextStep();
        Check(empty==12-beds&&large is {Stage:StartStage.SeedShop,Item:"radish",Units:5}&&field.ShelfPrice("radish",5)<=20&&field.ShelfPrice("radish",6)>20&&
            field.QuoteBasket([new(large.Item,large.Units)]).Block=="","Großes Feld über der Kasse · "+large.Stage+" "+large.Item+" "+large.Units);
        field.F.Money=200;
        Check(field.NextStep() is {Stage:StartStage.SeedShop,Units:var all}&&all==empty,"Großes Feld mit voller Kasse");
    }

    // Personal: Ein Beet in der Hand einer Angestellten bietet die Auskunft nicht noch einmal an.
    static void Crew(){
        var v=Farm();
        v.F.Seeds["radish"]=6;v.F.Money=100;
        for(int i=0;i<3;i++)Accept(v.Order("hoe",new(2*i,0)));
        Work(v);
        foreach(var bed in v.F.Tiles)Accept(v.Order("sow",v.By(bed.Id)!.At,"radish"));
        Work(v);
        foreach(var t in v.F.Tiles)t.Soil.Moisture=100;
        var first=v.F.Tiles[0];first.Age=first.Definition.Days;
        Check(v.NextStep() is {Stage:StartStage.Ripe,Title:"Radieschen ist erntereif"} alone&&alone.Site==first.Id,"Reifes Beet ohne Personal");
        Accept(v.Engage("tomke",Contract.Aushilfe));
        Accept(v.BookShift("tomke",v.F.Day,300,240));
        var tomke=v.Employee("tomke")!;
        for(int i=0;i<40000&&!tomke.Body.Jobs.Any(j=>j.Tool=="harvest");i++)v.Advance(.05);
        Check(tomke.Body.Jobs.Any(j=>j.Tool=="harvest"&&j.Id==first.Id)&&v.Player.Jobs.Count==0,"Angestellte übernimmt die Ernte");
        // Nichts mehr anzuklicken: Die Auskunft wartet auf die Angestellte und nennt sie beim Namen.
        var theirs=v.NextStep();
        Check(theirs is {Stage:StartStage.HarvestWork,Waiting:true}&&theirs.Title.StartsWith(tomke.Name),"Warten auf die Angestellte · "+theirs.Title);
        // Zwei weitere Beete werden reif. Gezählt und genannt werden nur die freien.
        foreach(var t in v.F.Tiles)t.Age=t.Definition.Days;
        var open=v.NextStep();
        Check(open is {Stage:StartStage.Ripe,Title:"2 Beete sind erntereif"}&&open.Site!=first.Id,"Übernommenes Beet wird erneut angeboten · "+open.Title);
        while(v.NextStep() is {Stage:StartStage.Ripe} mine){
            Check(mine.Site!=first.Id,"Beet der Angestellten zur Ernte genannt");
            Accept(v.Order("harvest",v.By(mine.Site)!.At));
        }
        Check(v.NextStep() is {Stage:StartStage.HarvestWork,Waiting:true,Title:var own}&&own.StartsWith(v.Player.Name),"Eigene Ernte läuft");
    }

    // Der laufende Hof: Nach dem Hofaufbau nennt dieselbe Auskunft, was heute ansteht. Dringendes zuerst, Warten zuletzt.
    static (int cases,int days,int strides,decimal opening,decimal closing) Routine(){
        int cases=0;
        var v=Farm();
        for(int i=0;i<400&&(v.F.Day<7||v.NextStep().Stage!=StartStage.Grow);i++)Follow(v,v.NextStep());
        var calm=v.NextStep();
        var saved=ValleyStore.Encode(v);
        Check(v.Established&&v.F.Day>=7&&!v.Busy&&calm is {Stage:StartStage.Grow,Tool:"rest",Title:"Für heute ist alles versorgt"}&&
            calm.Detail.StartsWith("Nächste Ernte: "+Valley.Content.Goods[v.F.Find(calm.Site)!.Crop].Name+", reif ")&&calm.Detail.EndsWith("Über „Ausruhen“ vergeht die Nacht."),
            "Ruhiger Tag · "+calm.Stage+" "+calm.Title+" "+calm.Detail);
        Check(v.NextStep()==calm&&ValleyStore.Encode(v).SequenceEqual(saved)&&Reload(v).NextStep()==calm,"Auskunft zum Hofalltag verändert den Hof oder schwankt");
        cases++;
        // Ware im Testlager wie in den Proben der Logistik: gezählt im Korb, als Charge mit Erntetag und Frist.
        // Jede Charge ist die Ernte eines Beets, darum ein Stück je Charge.
        void Stocked(Valley farm,int units,bool due,int grade=1){
            int keep=Valley.ShelfLife("radish");
            Check(farm.F.Free(true)+farm.F.Free(false)>=units,"Testlager");
            for(int i=0;i<units;i++){
                if(farm.F.Free(true)>0)farm.F.Bag["radish"][grade]++;else farm.F.House["radish"][grade]++;
                farm.S.Lots.Add(due?new(farm.F.Next++,"radish",grade,1,farm.F.Day-keep+1,farm.F.Day):new(farm.F.Next++,"radish",grade,1,farm.F.Day,farm.F.Day+keep-1));
            }
        }
        void Thirst(Valley farm){foreach(var t in farm.F.Tiles)t.Soil.Moisture=10;}

        // 1 · Unkraut: Jedes Beet wird einmal genannt, reife Beete nicht. Ohne die Regel Unkraut entfällt der Schritt.
        var weedy=Reload(v);
        weedy.F.Tiles[0].Weed=weedy.F.Tiles[2].Weed=true;
        var weeds=weedy.NextStep();
        Check(weeds is {Stage:StartStage.Weed,Tool:"weed",Title:"Unkraut auf 2 Beeten"}&&weeds.Site==weedy.F.Tiles[0].Id&&weeds.Detail.Contains("„Jäten“")&&
            Reload(weedy).NextStep()==weeds,"Unkraut auf zwei Beeten · "+weeds.Stage+" "+weeds.Title);
        Follow(weedy,weeds,false);
        var second=weedy.NextStep();
        Check(second is {Stage:StartStage.Weed,Title:"Unkraut auf einem Beet"}&&second.Site==weedy.F.Tiles[2].Id,"Vorgemerktes Beet wird erneut zum Jäten genannt");
        Follow(weedy,second,false);
        Check(weedy.NextStep() is {Stage:StartStage.Work,Waiting:true} hoeing&&hoeing.Title.StartsWith(weedy.Player.Name),"Jäten läuft");
        Follow(weedy,weedy.NextStep());
        Check(weedy.NextStep()==calm&&weedy.F.Tiles.All(t=>!t.Weed),"Nach dem Jäten");
        var plain=Reload(v);
        plain.F.Tiles[0].Weed=true;plain.F.Options.Weeds=false;
        Check(plain.NextStep().Stage==StartStage.Grow,"Unkraut ohne die Regel Unkraut");
        var grown=Reload(v);
        grown.F.Tiles[1].Weed=true;grown.F.Tiles[1].Age=grown.F.Tiles[1].Definition.Days;
        Check(grown.F.Tiles[1].Ready&&grown.NextStep() is {Stage:StartStage.Ripe} pick&&pick.Site==grown.F.Tiles[1].Id,"Reifes Beet wird geerntet, nicht gejätet");
        cases++;

        // 2 · Verkauf: Ware ohne Eile kommt nach der Pflege. Was heute verdirbt, geht vor dem Gießen zum Markt.
        var stocked=Reload(v);
        Stocked(stocked,3,false);Thirst(stocked);
        var water=stocked.NextStep();
        Check(water is {Stage:StartStage.Water,Tool:"water",Title:"3 Beete brauchen Wasser"},"Pflege vor Ware ohne Eile · "+water.Stage+" "+water.Title);
        while(stocked.NextStep() is {Stage:StartStage.Water} thirsty)Follow(stocked,thirsty,false);
        var busy=stocked.NextStep();
        Check(busy is {Stage:StartStage.Work,Waiting:true}&&busy.Detail.Contains("verkaufst du die Ernte über „Handel“"),"Verkauf wartet auf die eigene Arbeit · "+busy.Detail);
        Follow(stocked,busy);
        var sale=stocked.NextStep();
        int keeps=stocked.S.Lots.Min(l=>l.Until)-stocked.F.Day;
        Check(sale is {Stage:StartStage.Stock,Tool:"shop",Title:"Verkaufe deine Ernte"}&&keeps>=2&&
            sale.Detail.StartsWith($"3 Stück liegen zum Verkauf bereit. Die älteste Ware hält noch {keeps} Tage.")&&
            sale.Detail.Contains("„Zum Markt bringen“")&&Reload(stocked).NextStep()==sale,"Ware ohne Eile · "+sale.Title+" "+sale.Detail);
        // Was morgen zum letzten Mal haltbar ist, eilt noch nicht, steht aber im Text.
        var aging=Reload(stocked);
        foreach(var aged in aging.S.Lots.ToList()){aging.S.Lots.Remove(aged);aging.S.Lots.Add(aged with{Day=aging.F.Day-Valley.ShelfLife(aged.K)+2,Until=aging.F.Day+1});}
        Check(aging.NextStep() is {Stage:StartStage.Stock,Title:"Verkaufe deine Ernte"} old&&old.Detail.Contains("Die älteste Ware verdirbt morgen Nacht.")&&
            Reload(aging).NextStep()==old,"Ware für morgen · "+aging.NextStep().Title+" "+aging.NextStep().Detail);
        Follow(stocked,sale,false);
        Check(stocked.NextStep() is {Stage:StartStage.Selling,Waiting:true},"Eigener Verkaufsweg");
        Follow(stocked,stocked.NextStep());
        Check(stocked.NextStep()==calm with{Detail=stocked.NextStep().Detail}&&stocked.S.Lots.Count==0,"Nach dem Verkauf · "+stocked.NextStep().Title);
        var urgent=Reload(v);
        Stocked(urgent,2,true);Stocked(urgent,3,false);Thirst(urgent);
        var spoil=urgent.NextStep();
        Check(spoil is {Stage:StartStage.Stock,Tool:"shop",Title:"2 Stück verderben heute Nacht"}&&spoil.Detail.Contains("verdirbt über Nacht")&&
            spoil.Detail.Contains("„Zum Markt bringen“")&&Reload(urgent).NextStep()==spoil,"Verderb vor dem Gießen · "+spoil.Stage+" "+spoil.Title);
        var single=Reload(v);
        Stocked(single,1,true);
        Check(single.NextStep() is {Stage:StartStage.Stock,Title:"1 Stück verdirbt heute Nacht"},"Einzahl beim Verderb");
        // Reife Beete gehen auch dann vor: Die Ernte kommt in einem Gang mit zum Markt.
        urgent.F.Tiles[0].Age=urgent.F.Tiles[0].Definition.Days;
        Check(urgent.NextStep() is {Stage:StartStage.Ripe,Title:var reaping}&&reaping==Valley.Content.Goods[urgent.F.Tiles[0].Crop].Name+" ist erntereif","Ernte vor dem Verkauf");
        Follow(urgent,urgent.NextStep(),false);
        Check(urgent.NextStep() is {Stage:StartStage.Work,Waiting:true} hold&&hold.Detail.Contains("verkaufst du über „Handel“"),"Eiliger Verkauf wartet auf die Ernte");
        Follow(urgent,urgent.NextStep());
        Check(urgent.NextStep() is {Stage:StartStage.Stock,Title:"2 Stück verderben heute Nacht"}&&urgent.S.Lots.Count>5,"Verderb nach der Ernte · "+urgent.NextStep().Title);
        // Verschiedene Güten gehen einzeln zum Markt. Das sagt die Auskunft dazu.
        Stocked(urgent,1,false,2);
        Check(urgent.NextStep() is {Stage:StartStage.Stock} mixed&&mixed.Detail.EndsWith("Jede Sorte und Güte ist ein eigener Gang.")&&Reload(urgent).NextStep()==mixed,"Mehrere Güten im Lager");
        cases++;

        // 3 · Volles Lager: Die reife Ernte passt erst nach einem Verkauf ins Haus.
        var full=Reload(v);
        Stocked(full,full.Capacity-full.Stock,false);
        foreach(var t in full.F.Tiles)t.Age=t.Definition.Days;
        var crowded=full.NextStep();
        Check(full.Stock>=full.Capacity&&crowded is {Stage:StartStage.Stock,Tool:"shop",Title:"Das Lager ist voll"}&&crowded.Detail.Contains("passt erst ins Haus")&&
            full.Possibilities().Any(e=>e.Key=="harvest"&&!e.Ready)&&Reload(full).NextStep()==crowded,"Volles Lager vor der Ernte · "+crowded.Stage+" "+crowded.Title);
        cases++;

        // 4 · Freies Beet: Saat im Vorrat wird gesät. Fehlt sie, führt der Weg zum Geschenk, dann zum Einkauf und zur Abholung.
        var sowing=Reload(v);
        Accept(sowing.Order("hoe",sowing.BedSpot()!.Value));
        Check(sowing.NextStep() is {Stage:StartStage.Work,Waiting:true},"Beetarbeit am laufenden Hof");
        Work(sowing);
        void NoSeed(Valley farm){foreach(string key in farm.F.Seeds.Keys.ToList())farm.F.Seeds[key]=0;}
        var bare=sowing.F.Tiles.Single(t=>t.Crop=="");
        NoSeed(sowing);sowing.F.Seeds["radish"]=1;
        Check(sowing.NextStep() is {Stage:StartStage.Seed,Tool:"sow",Title:"Säe auf dem freien Beet aus"} seed&&seed.Site==bare.Id,"Freies Beet mit Saat");
        NoSeed(sowing);sowing.F.DailySeed=false;
        Check(sowing.NextStep() is {Stage:StartStage.SeedShop,Tool:"shop",Item:""} gift&&gift.Detail.Contains("geschenkt"),"Saatgeschenk am laufenden Hof");
        Follow(sowing,sowing.NextStep());
        Check(sowing.F.DailySeed&&sowing.NextStep().Stage==StartStage.Seed,"Geschenkte Saat am laufenden Hof");
        NoSeed(sowing);
        var buy=sowing.NextStep();
        decimal cash=sowing.F.Money;
        Check(buy is {Stage:StartStage.SeedShop,Tool:"shop",Units:1}&&Valley.Content.Crop(buy.Item)&&buy.Detail.Contains("„Direkt bestellen“")&&
            sowing.QuoteBasket([new(buy.Item,buy.Units)]).Block==""&&sowing.F.Money==cash&&Reload(sowing).NextStep()==buy,"Saatkauf am laufenden Hof · "+buy.Stage+" "+buy.Item+" "+buy.Units);
        Follow(sowing,buy);
        var fetch=sowing.NextStep();
        Check(sowing.F.Money<cash&&fetch is {Stage:StartStage.Pickup,Tool:"shop",Units:1}&&Reload(sowing).NextStep()==fetch,"Abholung am laufenden Hof · "+fetch.Stage);
        // Mit eigener Arbeit in der Liste wartet der Weg zum Fachmarkt, weitere Beete lassen sich aber vormerken.
        var waiting=Reload(sowing);
        waiting.F.Tiles[0].Weed=true;
        Follow(waiting,waiting.NextStep(),false);
        Check(waiting.NextStep() is {Stage:StartStage.Work,Waiting:true} queue&&queue.Detail.Contains("holst du deinen Einkauf am Fachmarkt ab"),"Abholung wartet auf die eigene Arbeit");
        // Übernimmt Mira die Abholung, bleibt am Hof nichts zu tun.
        var sent=Reload(sowing);
        Accept(sent.Hire());Accept(sent.CollectGoods(true));
        Check(sent.NextStep() is {Stage:StartStage.Work,Waiting:true,Title:var helper}&&helper.StartsWith(sent.Helper.Name),"Abholung durch Mira am laufenden Hof · "+sent.NextStep().Title);
        Follow(sowing,fetch,false);
        Check(sowing.NextStep() is {Stage:StartStage.PickupWork,Waiting:true},"Eigener Weg zum Fachmarkt");
        Follow(sowing,sowing.NextStep());
        Check(sowing.NextStep() is {Stage:StartStage.Seed}&&sowing.FreeSeed(buy.Item)==1,"Saat nach der Abholung");
        // Ohne Geschenk, Geld und Saat bleibt nur die Nacht. Ohne Beete beginnt es mit einem Beet.
        var broke=Farm();
        Accept(broke.Order("hoe",broke.BedSpot()!.Value));Work(broke);
        broke.F.Stats["revenue"]=90;broke.F.Stats["sold"]=Valley.SeasonedSales;
        NoSeed(broke);broke.F.DailySeed=true;broke.F.Money=0;
        Check(broke.Established&&broke.NextStep() is {Stage:StartStage.Tomorrow,Tool:"rest"},"Laufender Hof ohne Saat und Geld");
        var empty=Farm();
        empty.F.Stats["revenue"]=90;empty.F.Stats["sold"]=Valley.SeasonedSales;
        Check(empty.Established&&empty.NextStep() is {Stage:StartStage.Bed,Tool:"hoe",Title:"Lege ein Beet an"},"Laufender Hof ohne Beet");
        cases++;

        // 5 · Stall: genannt wird, was sich auffüllen lässt. Fehlt das Futter am Hof, führt der Weg in den Fachmarkt.
        var hens=Reload(v);
        hens.F.Money=400;
        Cell[] spots=[new(4,1),new(-9,0),new(9,7),new(-8,7),new(12,-4)];
        Check(spots.Any(p=>hens.Build("coop",p).Ok),"Kein Platz für den Stall");
        int coop=hens.S.Flocks.Single().Id;
        Accept(hens.Poultry(coop,"hen"));Work(hens);
        hens.F.Items["wheat"]=0;
        var care=hens.NextStep();
        Check(care is {Stage:StartStage.Coop,Tool:"coop",Title:"Im Stall fehlen Futter und Wasser"}&&care.Site==coop&&care.Detail.Contains("Stall")&&
            Reload(hens).NextStep()==care,"Stall ohne Futter und Wasser · "+care.Stage+" "+care.Title);
        // Angestellte mit Tierpflege im Dienst versorgen den Stall von sich aus. Dann nennt ihn die Auskunft nicht.
        // Nach dem Stopp steht wieder da, was im Stall noch fehlt.
        var tended=Reload(hens);
        tended.F.Items["wheat"]=4;
        var ownCare=tended.NextStep();
        Check(ownCare is {Stage:StartStage.Coop,Title:"Im Stall fehlen Futter und Wasser"},"Stall mit Futter ohne Personal · "+ownCare.Stage+" "+ownCare.Title);
        Accept(tended.Engage("kalle",Contract.Aushilfe));
        Accept(tended.BookShift("kalle",tended.F.Day,300,240));
        var kalle=tended.Employee("kalle")!;
        for(int i=0;i<40000&&!kalle.OnDuty;i++)tended.Advance(.05);
        var staffCare=tended.NextStep();
        Check(kalle.OnDuty&&kalle.Auto&&tended.Player.Jobs.Count==0&&staffCare.Stage is not (StartStage.Coop or StartStage.Eggs or StartStage.Fodder),
            "Stall in der Hand des Angestellten · "+staffCare.Stage+" "+staffCare.Title);
        Accept(tended.StopStaff("kalle"));
        var afterStop=tended.NextStep();
        var roost=tended.S.Flocks[0];
        Check(!kalle.Auto&&(roost.Feed<roost.Need||roost.Water<roost.Need?afterStop.Stage==StartStage.Coop:afterStop.Stage!=StartStage.Coop),
            $"Stall nach dem Stopp · {afterStop.Stage} {afterStop.Title} · Futter {roost.Feed}/{roost.Need}, Wasser {roost.Water}/{roost.Need}");
        // Ohne Wasser, Futter und Geld lässt sich nichts auffüllen. Dann hält der Stall die Auskunft nicht auf.
        var stuck=Reload(hens);
        stuck.S.Water.Can=0;stuck.S.Water.Well=0;stuck.F.Money=0;
        Check(stuck.NextStep().Stage is not (StartStage.Coop or StartStage.Fodder),"Stall ohne Ausweg · "+stuck.NextStep().Stage);
        Follow(hens,care);
        var fodder=hens.NextStep();
        cash=hens.F.Money;
        Check(hens.S.Flocks[0] is {Water:1,Feed:0}&&fodder is {Stage:StartStage.Fodder,Tool:"shop",Item:"wheat",Units:1,Title:"Im Stall fehlt Futter"}&&
            fodder.Detail.Contains("Futterweizen")&&fodder.Detail.Contains("„Direkt bestellen“")&&hens.QuoteBasket([new(fodder.Item,fodder.Units)]).Block==""&&
            hens.F.Money==cash&&Reload(hens).NextStep()==fodder,"Futter fehlt am Hof · "+fodder.Stage+" "+fodder.Title);
        Follow(hens,fodder);
        Check(hens.NextStep().Stage==StartStage.Pickup,"Futter wartet am Fachmarkt");
        Follow(hens,hens.NextStep());
        var feed=hens.NextStep();
        Check(hens.F.Items["wheat"]==1&&feed is {Stage:StartStage.Coop,Title:"Im Stall fehlt Futter"}&&feed.Site==coop,"Futter am Hof · "+feed.Stage+" "+feed.Title);
        Follow(hens,feed,false);
        Check(hens.NextStep().Stage!=StartStage.Coop,"Vorgemerkte Fütterung wird erneut genannt");
        Work(hens);
        Check(hens.S.Flocks[0] is {Water:1,Feed:1}&&hens.NextStep().Stage is not (StartStage.Coop or StartStage.Fodder),"Versorgter Stall · "+hens.NextStep().Stage);
        // Am nächsten Morgen liegt ein Ei im Nest. Erst wird der Stall versorgt, dann gesammelt, und beides vor der Nachtruhe.
        hens.F.Items["wheat"]=4;
        for(int move=0;move<24&&hens.NextStep() is {Tool:not "rest"} more;move++)Follow(hens,more);
        Accept(hens.Finish());hens.Observe();
        Check(hens.S.Flocks[0] is {Eggs.Count:1,Feed:0,Water:0},"Kein Ei nach der versorgten Nacht");
        var egg=hens.NextStep();
        int supplied=0;
        for(int move=0;move<16&&egg.Stage!=StartStage.Eggs;move++){
            Check(egg.Tool!="rest","Nachtruhe vor dem Ei im Nest · "+egg.Stage+" "+egg.Title);
            if(egg.Stage==StartStage.Coop)supplied++;
            Follow(hens,egg);egg=hens.NextStep();
        }
        Check(supplied==2&&hens.S.Flocks[0] is {Feed:1,Water:1}&&egg is {Stage:StartStage.Eggs,Tool:"coop",Title:"Im Nest liegt ein Ei"}&&egg.Site==coop&&
            egg.Detail.Contains("„Eier sammeln“")&&Reload(hens).NextStep()==egg,$"Ei im Nest · {egg.Stage} {egg.Title} · {supplied} Gänge zur Versorgung");
        // Stallarbeit nimmt der Hof erst an, wenn die eigene Figur frei ist. Solange nennt die Auskunft sie für danach.
        var tied=Reload(hens);
        Accept(tied.Order("hoe",tied.BedSpot() ?? throw new Exception("Hofalltag · keine freie Wiese")));
        var held=tied.NextStep();
        Check(held.Stage is not (StartStage.Eggs or StartStage.Coop)&&!tied.Poultry(coop,"collect").Ok&&
            (held.Stage!=StartStage.Work||held.Detail.Contains("sammelst du die Eier im Stall ein")),"Stall bei laufender Arbeit · "+held.Stage+" · "+held.Detail);
        Work(tied);
        for(int move=0;move<24&&tied.NextStep() is {Tool:not ("rest" or "coop")} other;move++)Follow(tied,other);
        Check(tied.NextStep()==egg,"Ei nach der Arbeit · "+tied.NextStep().Stage+" "+tied.NextStep().Title);
        // Ohne Platz im Lager bleibt das Ei im Nest. Dann geht es mit der übrigen Arbeit weiter.
        var crammed=Reload(hens);
        Stocked(crammed,crammed.Capacity-crammed.Stock,false);
        Check(crammed.NextStep().Stage!=StartStage.Eggs&&!crammed.Poultry(coop,"collect").Ok,"Ei bei vollem Lager · "+crammed.NextStep().Stage);
        Follow(hens,egg);
        Check(hens.S.Flocks[0].Eggs.Count==0&&hens.AvailableStock("egg",1)+hens.AvailableStock("egg",0)+hens.AvailableStock("egg",2)==1&&
            hens.NextStep().Stage is not (StartStage.Eggs or StartStage.Coop),"Ei eingesammelt · "+hens.NextStep().Stage);
        cases++;

        // 6 · Rate: Erst kurz vor der Fälligkeit und nur, wenn das Geld fehlt. Dann steht sie vor der Nachtruhe.
        var debt=Reload(v);
        Accept(debt.SetMoneyRules(new(CreditRisk.Normal,true,false)));
        Accept(debt.AcceptFinance(debt.FinancePlan(CreditAction.Borrow,25,2)));
        var loan=debt.Bank.Loan!;
        debt.F.Money=0;
        Check(loan.Due==debt.F.Day+7&&debt.NextStep().Stage==StartStage.Grow,"Rate lange vor der Fälligkeit");
        debt.F.Money=60;
        for(int i=0;i<200&&debt.F.Day<loan.Due-2;i++)Follow(debt,debt.NextStep());
        for(int i=0;i<60&&debt.NextStep() is {Tool:not "rest"} chore;i++)Follow(debt,chore);
        Check(debt.F.Day==loan.Due-2&&debt.Bank.Loan==loan&&debt.NextStep().Stage is StartStage.Grow or StartStage.Tomorrow,"Zwei Tage vor der Rate mit Geld · "+debt.NextStep().Stage);
        debt.F.Money=loan.Next.Total-3;
        saved=ValleyStore.Encode(debt);
        var rate=debt.NextStep();
        Check(rate is {Stage:StartStage.Bank,Tool:"bank",Title:"Für die Rate fehlen 3,00 €"}&&rate.Detail.Contains($"an Tag {loan.Due} fällig")&&rate.Detail.Contains("Hofkasse")&&
            ValleyStore.Encode(debt).SequenceEqual(saved)&&debt.Bank.Loan==loan,"Rate ohne Deckung · "+rate.Stage+" "+rate.Title+" "+rate.Detail);
        debt.F.Money=loan.Next.Total;
        Check(debt.NextStep().Tool=="rest","Gedeckte Rate wird angemahnt");
        cases++;

        // 7 · Mira verkauft: Der Markt nimmt keinen zweiten Auftrag an, am Hof geht es weiter. Die Nachtruhe wartet auf sie.
        var mira=Reload(v);
        Stocked(mira,2,false);
        Accept(mira.Hire());
        var lot=mira.S.Lots[0];
        Accept(mira.Ship(mira.Offer(mira.Market.Id,lot.K,lot.Q,1,true) ?? throw new Exception("Erster Verkauf · kein Angebot für Mira")));
        Check(mira.Selling&&mira.Player.Jobs.Count==0&&mira.NextStep() is {Stage:StartStage.Work,Waiting:true,Title:var away}&&away.StartsWith(mira.Helper.Name),
            "Mira ist unterwegs · "+mira.NextStep().Stage+" "+mira.NextStep().Title);
        Thirst(mira);
        Check(mira.NextStep() is {Stage:StartStage.Water,Tool:"water"},"Hofarbeit während Miras Verkauf · "+mira.NextStep().Stage);
        while(mira.NextStep() is {Stage:StartStage.Water} pour)Follow(mira,pour,false);
        Check(mira.NextStep() is {Stage:StartStage.Work,Waiting:true} mine&&mine.Title.StartsWith(mira.Player.Name),"Eigene Arbeit während Miras Verkauf");
        Work(mira);
        Check(!mira.Selling&&mira.NextStep() is {Stage:StartStage.Stock,Title:"Verkaufe deine Ernte"} rest&&rest.Detail.StartsWith("1 Stück liegt zum Verkauf bereit."),"Restliche Ware nach Miras Verkauf · "+mira.NextStep().Title);
        cases++;

        // 8 · Personal: Was Angestellte im Dienst von sich aus übernehmen, nennt die Auskunft nicht noch einmal.
        var staffed=Reload(v);
        Follow(staffed,staffed.NextStep());
        foreach(var t in staffed.F.Tiles){t.Age=t.Definition.Days;t.Soil.Moisture=100;t.Weed=false;}
        int beds=staffed.F.Tiles.Count;
        Check(staffed.NextStep() is {Stage:StartStage.Ripe,Title:var all}&&all==$"{beds} Beete sind erntereif","Reife Beete ohne Personal · "+staffed.NextStep().Title);
        staffed.F.Money=100;
        Accept(staffed.Engage("tomke",Contract.Aushilfe));
        Accept(staffed.BookShift("tomke",staffed.F.Day,300,240));
        Check(staffed.NextStep().Stage==StartStage.Ripe,"Gebuchte Schicht vor dem Dienstbeginn");
        var tomke=staffed.Employee("tomke")!;
        for(int i=0;i<40000&&!tomke.Body.Jobs.Any(j=>j.Tool=="harvest");i++)staffed.Advance(.05);
        var theirs=staffed.NextStep();
        Check(tomke.OnDuty&&tomke.Auto&&tomke.Body.Jobs.Any(j=>j.Tool=="harvest")&&staffed.F.Tiles.Count(t=>t.Ready)>=beds-1&&
            theirs.Stage is not (StartStage.Ripe or StartStage.HarvestWork)&&staffed.Player.Jobs.Count==0,"Ernte in der Hand der Angestellten · "+theirs.Stage+" "+theirs.Title);
        // Nach dem Stopp arbeitet sie nicht mehr von sich aus. Die offenen Beete stehen wieder in der Auskunft.
        Accept(staffed.StopStaff("tomke"));
        int open=staffed.F.Tiles.Count(t=>t.Ready);
        var back=staffed.NextStep();
        Check(!tomke.Auto&&open>=beds-1&&back is {Stage:StartStage.Ripe}&&back.Title==(open==1?Valley.Content.Goods[staffed.F.Tiles.First(t=>t.Ready).Crop].Name+" ist erntereif":$"{open} Beete sind erntereif"),
            "Offene Beete nach dem Stopp · "+back.Stage+" "+back.Title);
        cases++;

        // 9 · Regenstation: Was die Automatik heute um Mitternacht versorgt, braucht die Kanne nicht.
        var auto=Reload(v);
        auto.F.Money=400;
        // Die Station steht so nah an den Beeten, dass alle in ihrem Radius liegen.
        var plots=auto.F.Tiles.Select(t=>auto.By(t.Id)!.At).ToList();
        var near=from dx in Enumerable.Range(-6,13) from dz in Enumerable.Range(-6,13)
            let cell=new Cell(plots[0].X+dx,plots[0].Z+dz) orderby plots.Max(p=>Math.Abs(p.X-cell.X)+Math.Abs(p.Z-cell.Z)) select cell;
        Check(near.Any(p=>auto.Build("pump",p).Ok)&&auto.Pump!=null,"Kein Platz für die Regenstation");
        Thirst(auto);
        int crops=auto.F.Tiles.Count(t=>t.Crop!=""&&!t.Ready);
        var byHand=auto.NextStep();
        Check(crops>=2&&auto.S.Water is {Reserve:0,Auto:true}&&byHand.Stage==StartStage.Water&&byHand.Title==$"{crops} Beete brauchen Wasser","Leere Tonne · "+byHand.Stage+" "+byHand.Title);
        auto.S.Water.Reserve=auto.S.Water.TankCapacity;
        var plan=auto.Estimate(auto.CurrentStation()!);
        var tank=auto.NextStep();
        Check(plan is {Ok:true}&&plan.Covered>=crops&&plan.Litres>0&&tank.Stage!=StartStage.Water&&Reload(auto).NextStep()==tank,
            $"Volle Tonne · {tank.Stage} {tank.Title} · {plan.Covered} Beete in Reichweite, {plan.Litres} l");
        // Die Nacht gibt der Auskunft recht: Jedes Beet wächst, obwohl niemand gegossen hat.
        var night=Reload(auto);
        var ages=night.F.Tiles.ToDictionary(t=>t.Id,t=>t.Age);
        for(int move=0;move<24&&night.NextStep() is {Tool:not "rest"} more;move++){Check(more.Stage!=StartStage.Water,"Gießen trotz Automatik");Follow(night,more);}
        Accept(night.Finish());
        Check(night.S.Water.Pumped>0&&night.F.Tiles.Where(t=>ages.ContainsKey(t.Id)&&t.Crop!="").All(t=>t.Age>ages[t.Id]||t.Ready),"Nacht mit Automatik · gepumpt "+night.S.Water.Pumped);
        // Reicht die Tonne nur für ein Beet, nennt die Auskunft die übrigen.
        var scarce=Reload(auto);
        var driest=scarce.F.Tiles.Where(t=>t.Crop!=""&&!t.Ready).OrderBy(t=>t.Soil.ExactMoisture).ThenBy(t=>t.Id).First();
        scarce.S.Water.Reserve=(Irrigation.Deficit(driest)+9)/10;
        var others=scarce.NextStep();
        Check(others.Stage==StartStage.Water&&others.Site!=driest.Id&&others.Title==(crops==2?Valley.Content.Goods[scarce.F.Tiles.First(t=>t.Id==others.Site).Crop].Name+" braucht Wasser":$"{crops-1} Beete brauchen Wasser"),
            "Knappe Tonne · "+others.Stage+" "+others.Title);
        // Ohne Automatik gießt wieder der Spieler.
        Accept(auto.ProgramStation(auto.CurrentStation()! with{Auto=false}));
        Check(auto.NextStep()==byHand,"Automatik aus · "+auto.NextStep().Stage+" "+auto.NextStep().Title);
        cases++;

        // 10 · Apfelbaum: Trockene Wurzeln und reife Äpfel gehören zum Tagwerk. Ein Baum wird nur ganz abgeerntet.
        var orchard=Reload(v);
        orchard.F.Money=400;
        var home=orchard.By(orchard.F.Tiles[0].Id)!.At;
        var places=from dx in Enumerable.Range(-6,13) from dz in Enumerable.Range(-6,13) let cell=new Cell(home.X+dx,home.Z+dz)
            orderby Math.Abs(dx)+Math.Abs(dz) select cell;
        Check(places.Any(p=>orchard.Build("apple",p).Ok),"Kein Platz für den Apfelbaum");
        Work(orchard);
        var tree=orchard.S.Trees.Single();
        Check(tree is {Moisture:>=3,Fruit:0}&&orchard.NextStep().Stage!=StartStage.Water,"Junger Baum · "+orchard.NextStep().Title);
        // Der Hof folgt drei Tage nur der Auskunft. Sie nennt den Baum, sobald seine Wurzeln trocken sind, und er wächst jede Nacht.
        int poured=0;
        for(int i=0;i<600&&(orchard.F.Day<v.F.Day+3||orchard.NextStep().Stage!=StartStage.Grow);i++){
            var move=orchard.NextStep();
            if(move.Site==tree.Id){
                Check(move is {Stage:StartStage.Water,Tool:"water",Title:"Der Apfelbaum braucht Wasser"}&&tree.Moisture==0&&move.Detail.Contains("„Gießen“"),"Baum im Tagwerk · "+move.Stage+" "+move.Title);
                poured++;
            }
            Follow(orchard,move);
        }
        Check(poured>=1&&tree.Days==orchard.F.Day-v.F.Day&&tree.Moisture>0,$"Baum wächst nicht jede Nacht · {tree.Days} Tage, gegossen {poured}, Feuchte {tree.Moisture}");
        // Trockene Wurzeln: Beete gehen vor, Vorgemerktes entfällt, Regen gießt selbst.
        orchard.F.Weather="sun";tree.Moisture=0;
        var roots=orchard.NextStep();
        Check(roots is {Stage:StartStage.Water,Tool:"water",Title:"Der Apfelbaum braucht Wasser"}&&roots.Site==tree.Id&&Reload(orchard).NextStep()==roots,
            "Trockener Baum · "+roots.Stage+" "+roots.Title);
        var wet=Reload(orchard);wet.F.Weather="rain";
        Check(wet.NextStep().Stage==StartStage.Grow,"Trockener Baum im Regen · "+wet.NextStep().Title);
        var both=Reload(orchard);Thirst(both);
        Check(both.NextStep() is {Stage:StartStage.Water} bedFirst&&bedFirst.Site!=tree.Id&&!bedFirst.Title.Contains("Apfel"),"Beete vor dem Baum · "+both.NextStep().Title);
        Follow(orchard,roots,false);
        Check(orchard.Player.Jobs.Any(j=>j.Tool=="roots"&&j.Id==tree.Id)&&orchard.NextStep() is {Stage:StartStage.Work,Waiting:true},"Vorgemerkter Baum wird erneut genannt · "+orchard.NextStep().Title);
        Follow(orchard,orchard.NextStep());
        Check(tree.Moisture>0&&orchard.NextStep().Stage==StartStage.Grow,"Nach dem Gießen des Baums · "+orchard.NextStep().Title);
        // Reife Äpfel: Die Auskunft nennt Menge und Frist. Die Nächte geben ihr recht.
        int crop=4;
        tree.Days=9;tree.Fruit=crop;tree.RipeDay=orchard.F.Day-2;
        var apples=orchard.NextStep();
        Check(apples is {Stage:StartStage.Ripe,Tool:"harvest"}&&apples.Title==$"Der Apfelbaum trägt {crop} reife Äpfel"&&apples.Site==tree.Id&&
            apples.Detail.Contains("„Ernten“")&&apples.Detail.EndsWith("In 4 Tagen fallen die Äpfel vom Baum.")&&Reload(orchard).NextStep()==apples,
            "Reife Äpfel · "+apples.Stage+" "+apples.Title+" "+apples.Detail);
        var late=Reload(orchard);
        var hanging=late.S.Trees.Single();
        hanging.RipeDay=late.F.Day-5;
        Check(late.NextStep().Detail.EndsWith("Morgen Nacht fallen die Äpfel vom Baum."),"Vorletzter Tag am Baum · "+late.NextStep().Detail);
        Accept(late.Finish());
        Check(hanging.Fruit==crop&&late.NextStep() is {Stage:StartStage.Ripe} lastDay&&
            (lastDay.Site!=hanging.Id||lastDay.Detail.EndsWith("Heute Nacht fallen die Äpfel vom Baum.")),"Letzter Tag am Baum · "+late.NextStep().Title+" "+late.NextStep().Detail);
        Accept(late.Finish());
        Check(hanging.Fruit==0&&late.S.Fallen==crop,"Äpfel fallen nicht in der genannten Nacht");
        // Der Winter kommt der Frist zuvor: Am letzten Herbsttag fallen die Äpfel morgen Nacht.
        var fall=Reload(orchard);
        var leafless=fall.S.Trees.Single();
        fall.F.Calendar=3*fall.F.Options.Length-1;
        var lastFall=fall.NextStep();
        Check(fall.F.Season==2&&lastFall.Site==leafless.Id&&lastFall.Detail.EndsWith("Morgen Nacht fallen die Äpfel vom Baum."),"Letzter Herbsttag · "+lastFall.Title+" "+lastFall.Detail);
        Accept(fall.Finish());
        Check(fall.F.Season==3&&leafless.Fruit==crop&&fall.NextStep() is {Stage:StartStage.Ripe} firstFrost&&
            (firstFrost.Site!=leafless.Id||firstFrost.Detail.EndsWith("Heute Nacht fallen die Äpfel vom Baum.")),"Erster Wintertag · "+leafless.Fruit+" Äpfel · "+fall.NextStep().Title+" "+fall.NextStep().Detail);
        Accept(fall.Finish());
        Check(leafless.Fruit==0,"Äpfel hängen nach der ersten Winternacht");
        // Fehlt im Lager der Platz für die ganze Baumernte, geht der Verkauf vor und nennt den Grund.
        var packed=Reload(orchard);
        Stocked(packed,packed.Capacity-packed.Stock-crop+1,false);
        var room=packed.NextStep();
        Check(packed.Capacity-packed.Stock==crop-1&&room is {Stage:StartStage.Stock,Tool:"shop",Title:"Für die Äpfel fehlt Platz im Lager"}&&room.Detail.StartsWith("Ein Baum wird nur ganz abgeerntet."),
            "Baumernte ohne Platz · "+room.Stage+" "+room.Title);
        // Pflücken: Vorgemerktes entfällt, danach liegen die Äpfel zum Verkauf im Lager.
        Follow(orchard,apples,false);
        Check(orchard.Player.Jobs.Any(j=>j.Tool=="pick"&&j.Id==tree.Id)&&orchard.NextStep() is {Stage:StartStage.Work,Waiting:true},"Vorgemerkte Baumernte wird erneut genannt · "+orchard.NextStep().Title);
        Follow(orchard,orchard.NextStep());
        Check(tree.Fruit==0&&orchard.F.Amount("apple")==crop&&orchard.NextStep() is {Stage:StartStage.Stock,Title:"Verkaufe deine Ernte"},"Nach dem Pflücken · "+orchard.NextStep().Title);
        cases++;

        // 11 · Langlauf: Ein Hof folgt 70 Tage nur der Auskunft, durch alle vier Jahreszeiten.
        // Jeder genannte Schritt lässt sich ausführen, keine Nacht bleibt aus, und der Hof wirtschaftet mit Gewinn.
        var steady=Reload(v);
        decimal opening=steady.F.Money;
        var met=new HashSet<StartStage>();
        var year=new HashSet<int>();
        int strides=0;
        for(;strides<40000&&steady.F.Day<v.F.Day+70;strides++){
            var stride=steady.NextStep();
            met.Add(stride.Stage);year.Add(steady.F.Season);
            Follow(steady,stride);
        }
        Check(steady.F.Day==v.F.Day+70&&year.Count==4&&steady.F.Money>opening&&
            new[]{StartStage.Seed,StartStage.Water,StartStage.Ripe,StartStage.Stock,StartStage.Grow}.All(met.Contains)&&Reload(steady).NextStep()==steady.NextStep(),
            $"Langlauf · Tag {steady.F.Day} · {year.Count} Jahreszeiten · Kasse {opening} → {steady.F.Money} · {string.Join(", ",met)}");
        cases++;
        return (cases,v.F.Day,strides,opening,steady.F.Money);
    }

    static void Course(){
        var v=Farm();
        var course=Valley.Courses["start"];
        Check(Valley.Courses.Keys.First()=="start"&&course.Steps.Length==7&&course.Steps.All(s=>Explanation.All.ContainsKey(s.Topic)),"Lernweg an erster Stelle");
        decimal cash=v.F.Money;
        v.StudyCourse("start");
        Check(!v.CheckLesson()&&v.F.Money==cash&&!v.Busy,"Lernweg handelt selbst");
        int guard=0;
        while(!v.HasSold&&guard++<40){
            Follow(v,v.NextStep());
            while(v.CheckLesson()){}
            Check(v.F.Money>=cash,"Lernweg kostet Geld");
        }
        while(v.CheckLesson()){}
        Check(v.HasSold&&v.Lesson==null&&v.HelpState.Steps["start"]==7&&v.HelpState.Progress("start").Skipped==0,"Lernweg endet nicht mit dem Erlös");
        // Ein alter Erlös zählt beim Wiederholen nicht.
        v=Reload(v);v.StudyCourse("start",true);
        for(int i=0;i<7&&v.CheckLesson();i++){}
        Check(v.Lesson!=null&&v.HelpState.Steps["start"]<7,"Alter Erlös beendet den Lernweg");
        // Frei spielen merkt sich nur, dass der Lernweg bekannt ist.
        var free=Farm();
        free.StudyCourse("start");free.StudyCourse("");
        free=Reload(free);
        Check(free.HelpState is {Course:""} h&&h.Steps["start"]==0&&free.Lesson==null,"Pausierter Einstieg nach dem Laden");
        // Der zweite Lernweg begleitet den Hofaufbau. Er zählt nur, was der Spieler selbst erreicht hat.
        var grow=Valley.Courses["grow"];
        Check(Valley.Courses.Keys.ElementAt(1)=="grow"&&grow.Name=="Dein Hof wächst"&&grow.Steps.Length==5&&grow.Steps.All(s=>Explanation.All.ContainsKey(s.Topic)),"Zweiter Lernweg an zweiter Stelle");
        v=Farm();
        while(!v.HasSold)Follow(v,v.NextStep());
        v.StudyCourse("grow");
        cash=v.F.Money;
        Check(!v.CheckLesson()&&v.F.Money==cash&&!v.Busy&&v.F.Tiles.Count==1&&v.PendingPurchase==null,"Zweiter Lernweg handelt selbst");
        int stage=0;guard=0;
        while(!v.Established&&guard++<80){
            Follow(v,v.NextStep(),false);
            decimal before=v.F.Money;
            while(v.CheckLesson()){}
            Check(v.F.Money==before&&v.HelpState.Steps["grow"]>=stage,"Zweiter Lernweg bucht oder springt zurück");
            stage=v.HelpState.Steps["grow"];
            if(stage==3&&v.PendingPurchase!=null){
                // Mitten im Lernweg gespeichert: Schritt und offene Abholung bleiben erhalten.
                v=Reload(v);
                Check(v.Lesson?.Topic=="pickup"&&v.PendingPurchase!=null&&!v.CheckLesson(),"Lernweg nach dem Laden");
            }
        }
        while(v.CheckLesson()){}
        Check(v.Established&&v.Lesson==null&&v.HelpState.Steps["grow"]==5&&v.HelpState.Progress("grow").Skipped==0,"Zweiter Lernweg endet nicht mit dem laufenden Hof");
        // Auf einem laufenden Hof ist der Abschnitt beim Wiederholen sofort erfüllt.
        v.StudyCourse("grow",true);
        for(int i=0;i<5&&v.CheckLesson();i++){}
        Check(v.Lesson==null,"Wiederholung auf dem laufenden Hof");
        // Auf dem leeren Hof erfüllt sich kein Schritt von selbst.
        var idle=Farm();
        idle.StudyCourse("grow");
        Check(!idle.CheckLesson()&&idle.Lesson?.Topic=="garden","Hofaufbau ohne Hof");
    }

    // Wer nur der Auskunft folgt, verkauft auf jedem Hof, auch bei Regen und trockenen Tagen.
    // Danach führt dieselbe Auskunft durch den Hofaufbau, ohne dass das Geld ausgeht.
    static (int days,int steps,int turn,int settled,int clicks,decimal money) Journey(uint seed,bool male){
        var v=Farm(seed,male);
        int steps=0;
        while(!v.HasSold){
            Check(++steps<=60&&v.F.Day<=12,$"Hof {seed} findet keinen Verkauf · Tag {v.F.Day} · {v.NextStep().Stage}");
            Follow(v,v.NextStep());
        }
        Check(v.F.Money>32&&v.F.Stats["sold"]>0,$"Hof {seed} ohne Erlös");
        int sold=v.F.Day,clicks=0;
        decimal low=v.F.Money;
        while(!v.Established){
            Check(++clicks<=120&&v.F.Day<=sold+10,$"Hof {seed} bleibt im Hofaufbau stecken · Tag {v.F.Day} · {v.NextStep().Stage}");
            Follow(v,v.NextStep(),false);
            low=Math.Min(low,v.F.Money);
        }
        Check(low>=0&&v.F.Money>32&&v.F.Tiles.Count>=Valley.StarterBeds&&v.HasBought,$"Hof {seed} ohne Ausbau · {v.F.Money}");
        return (sold,steps,Valley.VillageTurn(seed),v.F.Day,clicks,v.F.Money);
    }

    public static void Run(){
        Stages();
        // Ein Hof mit Regen am Tag des Ausbaus und einer, auf dem alle drei Beete gegossen werden.
        var watering=new uint[]{263,1}.Select(Growth).ToArray();
        Check(watering.Any(w=>w.Contains("2 Beete brauchen Wasser")&&w.Count(t=>t=="Radieschen braucht Wasser")>=2),"Kein Hof prüft das Gießen mehrerer Beete");
        Course();
        Crew();
        var day=Routine();
        // Alle vier Lagen des Dorfs, beide Figuren, kleine und große Startwerte.
        uint[] seeds=[1,3,6,7,12,77,263,2025,9331,182971,2357189,4294967295];
        var runs=seeds.SelectMany(seed=>new[]{Journey(seed,false),Journey(seed,true)}).ToArray();
        Check(runs.Select(r=>r.turn).Distinct().Count()==4,"Nicht alle Dorflagen geprüft");
        Console.WriteLine($"OK ERSTER VERKAUF · {runs.Length} Höfe in allen vier Dorflagen folgen nur dem nächsten Schritt · Erlös spätestens an Tag {runs.Max(r=>r.days)} nach höchstens {runs.Max(r=>r.steps)} Handgriffen · "+
            "Lernweg ohne Eingriff, alter Erlös zählt nicht, Ablehnungen nennen den Weg, erledigte Karten entfallen, eigene Rückmeldungen gelten als gelesen");
        Console.WriteLine($"OK HOFAUFBAU · {runs.Length} Höfe erreichen nach dem ersten Verkauf drei Beete, einen abgeholten Einkauf und vier verkaufte Stück · spätestens an Tag {runs.Max(r=>r.settled)} nach höchstens {runs.Max(r=>r.clicks)} weiteren Handgriffen · "+
            $"Kasse am Ziel {Euro.Show(runs.Min(r=>r.money))} bis {Euro.Show(runs.Max(r=>r.money))} · mehrere Beete nacheinander vormerken, Einkauf nur durch eigenen Befehl, Kaufmenge nach Regal und Kasse, Abholung auch durch Mira, Ernte in der Hand von Angestellten, Speichern und Laden, zweiter Lernweg, zwölf Verkäufe ohne Ausbau");
        Console.WriteLine($"OK HOFALLTAG · Auf dem laufenden Hof nennt dieselbe Auskunft, was heute ansteht · {day.cases} Lagen ab Tag {day.days} · "+
            "Ernte, Verkauf vor dem Verderb und bei vollem Lager, Gießen, Stall mit Futterkauf und Eiern im Nest, Unkraut, Aussaat, Saatgeschenk, Saatkauf und Abholung, Ware ohne Eile, Rate ohne Deckung, Nachtruhe · "+
            "Apfelbaum mit trockenen Wurzeln, reifen Äpfeln samt Frist und fehlendem Lagerplatz · "+
            $"70 Tage nur nach der Auskunft durch alle vier Jahreszeiten: {day.strides} Schritte, Kasse {Euro.Show(day.opening)} → {Euro.Show(day.closing)} · "+
            "eigene Arbeit, Miras Wege, Angestellte im Dienst und die Regenstation halten die Auskunft nicht auf · sie verändert den Spielstand nicht und gilt nach dem Laden unverändert");
    }
}
