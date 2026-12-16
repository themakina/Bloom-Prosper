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
            case "rest":Accept(v.Finish());v.Observe();return;
            case "shop":
                if(step.Stage==StartStage.Pickup){Accept(v.CollectGoods());break;}
                if(step.Item!=""){
                    // Wie im Fachmarkt: Die empfohlene Menge liegt als Entwurf auf der Liste, bezahlt wird mit dem eigenen Klick.
                    Check(step.Stage is StartStage.Buy or StartStage.SeedShop&&step.Units>0,"Einkauf ohne Menge");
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
        // Alle vier Lagen des Dorfs, beide Figuren, kleine und große Startwerte.
        uint[] seeds=[1,3,6,7,12,77,263,2025,9331,182971,2357189,4294967295];
        var runs=seeds.SelectMany(seed=>new[]{Journey(seed,false),Journey(seed,true)}).ToArray();
        Check(runs.Select(r=>r.turn).Distinct().Count()==4,"Nicht alle Dorflagen geprüft");
        Console.WriteLine($"OK ERSTER VERKAUF · {runs.Length} Höfe in allen vier Dorflagen folgen nur dem nächsten Schritt · Erlös spätestens an Tag {runs.Max(r=>r.days)} nach höchstens {runs.Max(r=>r.steps)} Handgriffen · "+
            "Lernweg ohne Eingriff, alter Erlös zählt nicht, Ablehnungen nennen den Weg, erledigte Karten entfallen, eigene Rückmeldungen gelten als gelesen");
        Console.WriteLine($"OK HOFAUFBAU · {runs.Length} Höfe erreichen nach dem ersten Verkauf drei Beete, einen abgeholten Einkauf und vier verkaufte Stück · spätestens an Tag {runs.Max(r=>r.settled)} nach höchstens {runs.Max(r=>r.clicks)} weiteren Handgriffen · "+
            $"Kasse am Ziel {Euro.Show(runs.Min(r=>r.money))} bis {Euro.Show(runs.Max(r=>r.money))} · mehrere Beete nacheinander vormerken, Einkauf nur durch eigenen Befehl, Kaufmenge nach Regal und Kasse, Abholung auch durch Mira, Ernte in der Hand von Angestellten, Speichern und Laden, zweiter Lernweg, zwölf Verkäufe ohne Ausbau");
    }
}
