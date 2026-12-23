using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Der Weg vom leeren Hof zum ersten Verkauf und weiter zum laufenden Hof: Die Auskunft über den nächsten Schritt
// muss auf jedem Hof bis zum Erlös und durch den Hofaufbau führen und darf selbst nichts verändern.
static class StartTests  // ↳ Definiert die Klasse StartTests
{  // ↳ Beginn von StartTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Erster Verkauf · "+detail);}  // ↳ Definiert die Aktion Check
    static void Accept(Result r)=>Check(r.Ok,r.Message);  // ↳ Accept liefert Check(r.Ok,r.Message)
    static void Work(Valley v){  // ↳ Definiert die Aktion Work
        for(int i=0;i<40000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<40000&&v.Busy
        Check(!v.Busy,"Auftrag nicht abgeschlossen · "+v.Message);  // ↳ Prüft !v.Busy
        v.Observe();  // ↳ Ruft v.Observe auf
    }  // ↳ Ende von Work
    // Wie im Spiel beginnt die Beobachtung mit dem Laden des Hofs.
    static Valley Farm(uint seed=263,bool male=false){var v=Valley.Create(seed,male?"Karl":"Mara",male);v.BeginObserving();return v;}  // ↳ Definiert Farm mit Rückgabetyp Valley
    static Valley Reload(Valley v){v=ValleyStore.Decode(ValleyStore.Encode(v));v.BeginObserving();return v;}  // ↳ Definiert Reload mit Rückgabetyp Valley

    // Führt genau den Handgriff aus, den die Auskunft nennt. Mehr weiß dieser Spieler nicht.
    // Ohne wait klickt er weiter, solange es etwas anzuklicken gibt, und wartet erst bei einer Wartestufe.
    static void Follow(Valley v,StartStep step,bool wait=true){  // ↳ Definiert die Aktion Follow
        Check(v.NextStep()==step,"Auskunft schwankt ohne Änderung");  // ↳ Prüft „Auskunft schwankt ohne Änderung“
        switch(step.Tool){  // ↳ Wählt den Fall für step.Tool
            case "hoe":Accept(v.Order("hoe",v.BedSpot() ?? throw new Exception("Erster Verkauf · keine freie Wiese")));break;  // ↳ Behandelt den Wert "hoe"
            case "sow":  // ↳ Behandelt den Wert "sow"
                string seed=v.F.Seeds.Keys.First(k=>Valley.Content.Crop(k)&&v.FreeSeed(k)>0);  // ↳ Initialisiert seed mit v.F.Seeds.Keys.First(k=>Valley.Content…
                Accept(v.Order("sow",v.By(step.Site)!.At,seed));break;  // ↳ Prüft den Erfolg von v.Order("sow",v.By(step.Site)!…
            case "water":Accept(v.Order("water",v.By(step.Site)!.At));break;  // ↳ Behandelt den Wert "water"
            case "harvest":Accept(v.Order("harvest",v.By(step.Site)!.At));break;  // ↳ Behandelt den Wert "harvest"
            case "weed":Accept(v.Order("weed",v.By(step.Site)!.At));break;  // ↳ Behandelt den Wert "weed"
            case "coop":  // ↳ Behandelt den Wert "coop"
                // Im Stall erledigt der Spieler den einen Handgriff, den das Fenster hervorhebt. Der Stall nimmt je Gang eine Arbeit an.
                var flock=v.S.Flocks.Single(f=>f.Id==step.Site);  // ↳ Initialisiert flock mit den eindeutigen Treffer aus v.S.Flocks
                if(step.Stage==StartStage.Eggs){  // ↳ Führt den Zweig aus, wenn step.Stage==StartStage.Eggs
                    Check(flock.Feed==flock.Need&&flock.Water==flock.Need||v.S.Flocks.All(f=>f.Feed==f.Need&&f.Water==f.Need||  // ↳ Prüft „Eier vor der Versorgung genannt“
                        (f.Need-f.Feed<=0||v.F.Items["wheat"]<f.Need-f.Feed)&&(f.Need-f.Water<=0||v.S.Water.Can+v.S.Water.Well<f.Need-f.Water)),"Eier vor der Versorgung genannt");  // ↳ Verknüpft die Teilausdrücke mit &&
                    Accept(v.Poultry(flock.Id,"collect"));break;  // ↳ Prüft den Erfolg von v.Poultry(flock.Id,"collect")
                }  // ↳ Ende von Bedingung step.Stage==StartStage.Eggs
                Check(step.Stage==StartStage.Coop&&(flock.Feed<flock.Need||flock.Water<flock.Need),"Stall ohne Bedarf");  // ↳ Prüft „Stall ohne Bedarf“
                if(flock.Feed<flock.Need&&v.F.Items["wheat"]>=flock.Need-flock.Feed)Accept(v.Poultry(flock.Id,"feed"));  // ↳ Prüft den Erfolg von v.Poultry(flock.Id,"feed"), falls flock.Feed<flock.Need&&v.F.Items["wheat"…
                else if(flock.Water<flock.Need&&v.S.Water.Can+v.S.Water.Well>=flock.Need-flock.Water)Accept(v.Poultry(flock.Id,"water"));  // ↳ Sonst gilt die Bedingung flock.Water<flock.Need&&v.S.Water.Can+v.S…
                Check(v.Player.Jobs.Count>0,"Im Stall ließ sich nichts auffüllen");break;  // ↳ Prüft „Im Stall ließ sich nichts auffüllen“
            case "rest":Accept(v.Finish());v.Observe();return;  // ↳ Behandelt den Wert "rest"
            // „Vlies legen“ öffnet die Kette beim Vlies mit den genannten Beeten im Vorschlag. Gebucht wird nach dem Prüfschritt.
            case "chain":  // ↳ Behandelt den Wert "chain"
                var fleece=v.FleeceOffer(step.Units);  // ↳ Initialisiert fleece mit v.FleeceOffer(step.Units)
                Check(step.Stage==StartStage.Frost&&fleece.Ok&&fleece.Sites.Contains(step.Site),"Vlies ohne Angebot · "+fleece.Reason);  // ↳ Prüft step.Stage==StartStage…
                Accept(v.ConfirmFleece(fleece));break;  // ↳ Prüft den Erfolg von v.ConfirmFleece(fleece)
            case "shop":  // ↳ Behandelt den Wert "shop"
                if(step.Stage==StartStage.Pickup){Accept(v.CollectGoods());break;}  // ↳ Führt den Zweig aus, wenn step.Stage==StartStage.Pickup
                if(step.Item!=""){  // ↳ Führt den Zweig aus, wenn step.Item!=""
                    // Wie im Fachmarkt: Die empfohlene Menge liegt als Entwurf auf der Liste, bezahlt wird mit dem eigenen Klick.
                    Check(step.Stage is StartStage.Buy or StartStage.SeedShop or StartStage.Fodder&&step.Units>0,"Einkauf ohne Menge");  // ↳ Prüft „Einkauf ohne Menge“
                    var basket=v.QuoteBasket([new(step.Item,step.Units)]);  // ↳ Initialisiert basket mit v.QuoteBasket([new(step.Item,step.Units)])
                    Check(basket.Block=="","Einkauf gesperrt · "+basket.Block);  // ↳ Prüft basket.Block==""
                    Accept(v.Checkout(basket));return;  // ↳ Prüft den Erfolg von v.Checkout(basket)
                }  // ↳ Ende von Bedingung step.Item!=""
                if(step.Stage==StartStage.SeedShop){Accept(v.Game.Gift());return;}  // ↳ Führt den Zweig aus, wenn step.Stage==StartStage.SeedShop
                var lot=v.S.Lots.Where(l=>v.Uncommitted(l)>0).OrderBy(l=>l.Until).First();  // ↳ Initialisiert lot mit v.S.Lots.Where(l=>v.Uncommitted(l)>0)…
                int units=Math.Min(v.AvailableStock(lot.K,lot.Q),v.TransportLimit(false));  // ↳ Initialisiert units mit den kleineren Wert aus (v.AvailableStock(lot.K,lot.Q),v…
                Accept(v.Ship(v.Offer(v.Market.Id,lot.K,lot.Q,units) ?? throw new Exception("Erster Verkauf · kein Angebot am Dorfmarkt")));break;  // ↳ Prüft den Erfolg von v.Ship(v.Offer(v.Market.Id,lot.K…
            default:Check(step.Waiting&&v.Busy,"Warten ohne laufende Arbeit · "+step.Stage);wait=true;break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für step.Tool
        if(wait)Work(v);  // ↳ Ruft Work mit v auf, falls wait
    }  // ↳ Ende von Follow

    static void Stages(){  // ↳ Definiert die Aktion Stages
        var v=Farm();  // ↳ Initialisiert v mit Farm()
        var saved=ValleyStore.Encode(v);  // ↳ Initialisiert saved mit ValleyStore.Encode(v)
        var first=v.NextStep();  // ↳ Initialisiert first mit v.NextStep()
        Check(first is {Stage:StartStage.Bed,Tool:"hoe",Waiting:false}&&!v.HasSold&&v.BedSpot() is {} spot&&  // ↳ Prüft „Start ohne Beet“
            v.InspectBeds([spot]).Ready.Count==1&&v.StillCurrent(new(1,0,"",0,BulletinKind.Farm)),"Start ohne Beet");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(ValleyStore.Encode(v).SequenceEqual(saved),"Auskunft verändert den Hof");  // ↳ Prüft „Auskunft verändert den Hof“
        Cell p=v.BedSpot()!.Value;  // ↳ Initialisiert p mit v.BedSpot()!.Value
        Check(v.Area("harvest",p,p) is {Ok:false} none&&none.Message.Contains("„Beete“"),"Ernten ohne Beet nennt keinen Weg");  // ↳ Prüft „Ernten ohne Beet nennt keinen Weg“
        Accept(v.Order("hoe",p));  // ↳ Prüft den Erfolg von v.Order("hoe",p)
        Check(v.NextStep() is {Stage:StartStage.BedWork,Waiting:true}&&v.BedSpot()!=p,"Arbeit am Beet");  // ↳ Prüft „Arbeit am Beet“
        Work(v);  // ↳ Ruft Work mit v auf
        var seed=v.NextStep();  // ↳ Initialisiert seed mit v.NextStep()
        Check(seed is {Stage:StartStage.Seed,Tool:"sow"}&&seed.Site==v.F.Tiles.Single().Id,"Freies Beet");  // ↳ Prüft „Freies Beet“
        // Die Karte zur Aussaat gilt, bis zum ersten Mal gesät ist.
        var sowing=v.Notices.First(n=>n is {Kind:BulletinKind.Discovery,Path:"sow"});  // ↳ Initialisiert sowing mit v.Notices.First(n=>n is {Kind:BulletinKind…
        Check(!sowing.Read&&v.StillCurrent(sowing),"Karte zur ersten Aussaat");  // ↳ Prüft „Karte zur ersten Aussaat“
        Check(v.Order("harvest",p) is {Ok:false} bare&&bare.Message.Contains("„Saatgut“")&&  // ↳ Prüft „Leeres Beet erklärt die Reihenfolge“
            v.Order("water",p) is {Ok:false} idle&&idle.Message.Contains("Aussaat"),"Leeres Beet erklärt die Reihenfolge");  // ↳ Fordert die Aktion „water“ an
        Accept(v.Order("sow",p,"radish"));  // ↳ Prüft den Erfolg von v.Order("sow",p,"radish")
        Check(v.NextStep().Stage==StartStage.SowWork,"Aussaat läuft");  // ↳ Prüft „Aussaat läuft“
        Work(v);  // ↳ Ruft Work mit v auf
        Check(v.NextStep() is {Stage:StartStage.Water,Tool:"water"}&&  // ↳ Prüft „Durstige Saat und Wartezeit“
            v.Order("harvest",p) is {Ok:false} early&&early.Message.Contains("mindestens 2 Nächte"),"Durstige Saat und Wartezeit");  // ↳ Fordert die Aktion „harvest“ an
        Check(v.Order("sow",p,"radish") is {Ok:false} taken&&taken.Message=="Hier wächst schon Radieschen. Wähle ein freies Beet.","Belegtes Beet nennt die Kultur");  // ↳ Prüft „Belegtes Beet nennt die Kultur“
        Check(v.Notices.First(n=>n.Kind==BulletinKind.Supply) is {Text:var one}&&one.StartsWith("1 Beet braucht Wasser"),"Einzahl in der Meldung");  // ↳ Prüft „Einzahl in der Meldung“
        var thirsty=v.Notices.First(n=>n.Kind==BulletinKind.Supply);  // ↳ Initialisiert thirsty mit v.Notices.First(n=>n.Kind==BulletinKind…
        var unlocked=v.Notices.First(n=>n is {Kind:BulletinKind.Discovery,Path:"sow"});  // ↳ Initialisiert unlocked mit v.Notices.First(n=>n is {Kind:BulletinKind…
        Check(v.StillCurrent(thirsty)&&!v.StillCurrent(unlocked),"Erledigte Freischaltung bleibt als Karte stehen");  // ↳ Prüft „Erledigte Freischaltung bleibt als Karte stehen“
        // Der kostenlose Weg bleibt auch bei einer lieferbaren Fehlmenge verfügbar.
        var dry=Reload(v);dry.S.Water.Can=0;dry.S.Water.Well=0;  // ↳ Initialisiert dry mit Reload(v)
        Check(dry.NextStep() is {Stage:StartStage.DryWell,Tool:"rest"} free&&!free.Detail.Contains("Wasserlieferung"),"Leerer Brunnen");  // ↳ Prüft „Leerer Brunnen“
        dry.S.Dry=new DryLedger{Rule=2,Table=80};  // ↳ Setzt dry.S.Dry auf ein neues Objekt vom Typ DryLedger
        decimal cash=dry.F.Money;  // ↳ Initialisiert cash mit dry.F.Money
        Check(dry.NextStep() is {Stage:StartStage.DryWell,Tool:"rest"} help&&help.Detail.Contains("Wasserlieferung")&&  // ↳ Prüft „Lieferhinweis bucht nichts“
            dry.F.Money==cash&&dry.S.Water.Well==0,"Lieferhinweis bucht nichts");  // ↳ Verknüpft die Teilausdrücke mit ==
        dry.F.Money=0;  // ↳ Setzt dry.F.Money auf 0
        Check(!dry.NextStep().Detail.Contains("Wasserlieferung"),"Kein kostenpflichtiger Rat ohne Etat");  // ↳ Prüft „Kein kostenpflichtiger Rat ohne Etat“
        Accept(v.Order("water",p));  // ↳ Prüft den Erfolg von v.Order("water",p)
        Check(v.NextStep().Stage==StartStage.WaterWork&&!v.StillCurrent(thirsty),"Gießen läuft");  // ↳ Prüft „Gießen läuft“
        Work(v);  // ↳ Ruft Work mit v auf
        Check(v.NextStep() is {Stage:StartStage.Grow,Tool:"rest"} grow&&grow.Detail.Contains("in 2 Nächten")&&!v.StillCurrent(thirsty),"Wachstum");  // ↳ Prüft „Wachstum“
        // Wer nebenher ein zweites Beet anlegt, kann erst nach der Arbeit ruhen. Danach ist das neue Beet an der Reihe.
        var extra=Reload(v);  // ↳ Initialisiert extra mit Reload(v)
        Accept(extra.Order("hoe",extra.BedSpot()!.Value));  // ↳ Prüft den Erfolg von extra.Order("hoe",extra.BedSpot(…
        Check(extra.NextStep() is {Stage:StartStage.Work,Waiting:true}&&extra.PlanRest(extra.F.Day+1,420)==null,"Ruhe während der Arbeit");  // ↳ Prüft „Ruhe während der Arbeit“
        Work(extra);  // ↳ Ruft Work mit extra auf
        Check(extra.NextStep() is {Stage:StartStage.Seed}&&extra.PlanRest(extra.F.Day+1,420)!=null,"Freies zweites Beet");  // ↳ Prüft „Freies zweites Beet“
        for(int night=0;night<8&&!v.F.Tiles[0].Ready;night++){  // ↳ Wiederholt den Schritt, solange night<8&&!v.F.Tiles[0].Ready
            var step=v.NextStep();  // ↳ Initialisiert step mit v.NextStep()
            Check(step.Stage is StartStage.Grow or StartStage.Water,"Wartezeit · "+step.Stage);  // ↳ Prüft step.Stage is StartStage.Grow or…
            Follow(v,step);  // ↳ Ruft Follow auf
        }  // ↳ Ende von Zählschleife
        var ripe=v.NextStep();  // ↳ Initialisiert ripe mit v.NextStep()
        Check(ripe is {Stage:StartStage.Ripe,Tool:"harvest"}&&v.Notices.First(n=>n.Kind==BulletinKind.Harvest) is {Text:var crop} harvest&&  // ↳ Prüft „Erntereife“
            crop.StartsWith("1 Beet ist erntereif")&&v.StillCurrent(harvest),"Erntereife");  // ↳ Ruft crop.StartsWith mit "1 Beet ist erntereif" auf
        Accept(v.Order("harvest",p));  // ↳ Prüft den Erfolg von v.Order("harvest",p)
        Check(v.NextStep().Stage==StartStage.HarvestWork&&!v.StillCurrent(v.Notices.First(n=>n.Kind==BulletinKind.Harvest)),"Ernte läuft");  // ↳ Prüft „Ernte läuft“
        Work(v);  // ↳ Ruft Work mit v auf
        var stock=v.NextStep();  // ↳ Initialisiert stock mit v.NextStep()
        Check(stock is {Stage:StartStage.Stock,Tool:"shop"}&&stock.Detail.StartsWith("1 Stück liegt im Haus.")&&stock.Detail.Contains("„Zum Markt bringen“"),"Ware im Haus");  // ↳ Prüft „Ware im Haus“
        // Mit offener Arbeit nimmt der Markt keinen Auftrag an. Dann heißt der nächste Schritt warten.
        var queued=Reload(v);  // ↳ Initialisiert queued mit Reload(v)
        Accept(queued.Order("hoe",queued.BedSpot()!.Value));  // ↳ Prüft den Erfolg von queued.Order("hoe",queued…
        var lot=queued.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus queued.S.Lots
        Check(queued.NextStep() is {Stage:StartStage.Work,Waiting:true}&&queued.Offer(queued.Market.Id,lot.K,lot.Q,lot.N)==null,"Verkauf während der Arbeit");  // ↳ Prüft „Verkauf während der Arbeit“
        var item=v.S.Lots.Single();  // ↳ Initialisiert item mit den eindeutigen Treffer aus v.S.Lots
        Accept(v.Ship(v.Offer(v.Market.Id,item.K,item.Q,item.N)!));  // ↳ Prüft den Erfolg von v.Ship(v.Offer(v.Market.Id,item…
        Check(v.NextStep() is {Stage:StartStage.Selling,Waiting:true}&&!v.HasSold,"Verkaufsweg");  // ↳ Prüft „Verkaufsweg“
        Work(v);  // ↳ Ruft Work mit v auf
        Check(v.HasSold&&v.F.Money>32&&v.NextStep() is {Stage:StartStage.Expand,Tool:"hoe"},"Erlös und nächster Abschnitt");  // ↳ Prüft „Erlös und nächster Abschnitt“
        // Das Beet ist wieder frei und Saat ist da. Die Karte zur ersten Aussaat kehrt trotzdem nicht zurück.
        Check(v.Possibilities().Any(e=>e.Key=="sow"&&e.Ready)&&!v.StillCurrent(sowing)&&v.StillCurrent(new(1,0,"Neu",0,BulletinKind.Discovery,"sale"))==v.Possibilities().Any(e=>e.Key=="sale"&&e.Ready),  // ↳ Prüft „Karte zur Aussaat nach der ersten Aussaat“
            "Karte zur Aussaat nach der ersten Aussaat");  // ↳ Übergibt "Karte zur Aussaat nach der ersten…
        // Was sich erledigt hat, zählt nicht mehr als ungelesen: gesät, gegossen und geerntet. Die Einträge bleiben im Verlauf.
        // Neue Möglichkeiten und Auszeichnungen bleiben ungelesen, bis der Spieler sie ansieht.
        var unread=v.Notices.Where(n=>!n.Read).ToList();  // ↳ Initialisiert unread mit eine Liste aus v.Notices.Where(n=>!n.Read)
        Check(v.Notices.Count(n=>n.Read&&n.Kind is BulletinKind.Harvest or BulletinKind.Supply)>=2&&v.Notices.Single(n=>n.Path=="sow").Read&&  // ↳ Prüft v.Notices.Count(n=>n.Read&&n…
            unread.Count>0&&unread.All(n=>n.Kind is BulletinKind.Discovery or BulletinKind.Honour)&&unread.Any(n=>n.Kind==BulletinKind.Honour),  // ↳ Verknüpft die Teilausdrücke mit >
            "Erledigte Hinweise zählen als ungelesen · "+string.Join(" | ",unread.Select(n=>n.Kind+" "+n.Path)));  // ↳ Übergibt "Erledigte Hinweise zählen als ungelesen ·…
        // Rückmeldungen eigener Handgriffe bleiben im Verlauf, zählen aber nicht als ungelesen.
        var log=Farm();  // ↳ Initialisiert log mit Farm()
        Check(log.AddNotice("4 m² Garten geplant",BulletinKind.Farm,read:true)&&log.Notices[0].Read&&  // ↳ Prüft „Eigene Rückmeldung zählt als ungelesen“
            !log.AddNotice("4 m² Garten geplant",BulletinKind.Farm,read:true)&&log.Notices[0] is {Count:2,Read:true}&&  // ↳ Ergänzt die Argumente von Check
            log.AddNotice("Brunnen prüfen",BulletinKind.Supply,0,"water")&&!log.Notices[0].Read&&log.Notices.Count(n=>!n.Read)==1,"Eigene Rückmeldung zählt als ungelesen");  // ↳ Ruft log.AddNotice auf
        var mute=ValleyStore.Encode(log);  // ↳ Initialisiert mute mit ValleyStore.Encode(log)
        Check(log.AddNotice("Hier gibt es noch kein Beet.",BulletinKind.Warning,read:true)&&log.Notices[0].Read&&ValleyStore.Encode(log).SequenceEqual(mute),"Abgelehnter Klick verändert den Spielstand");  // ↳ Prüft „Abgelehnter Klick verändert den Spielstand“
        // Ohne Saat und ohne Kultur führt der Weg in den Handel: erst zum Geschenk, dann zum Kauf. Ohne Geld bleibt die Nacht.
        var seedless=Farm();  // ↳ Initialisiert seedless mit Farm()
        Accept(seedless.Order("hoe",seedless.BedSpot()!.Value));Work(seedless);  // ↳ Prüft den Erfolg von seedless.Order("hoe",seedless…
        foreach(string key in seedless.F.Seeds.Keys.ToList())seedless.F.Seeds[key]=0;  // ↳ Verarbeitet jedes key aus seedless.F.Seeds.Keys.ToList()
        Check(seedless.NextStep() is {Stage:StartStage.SeedShop,Tool:"shop",Item:""},"Saatgut fehlt");  // ↳ Prüft „Saatgut fehlt“
        Accept(seedless.Game.Gift());  // ↳ Prüft den Erfolg von seedless.Game.Gift()
        Check(seedless.NextStep() is {Stage:StartStage.Seed},"Geschenkte Saat");  // ↳ Prüft „Geschenkte Saat“
        foreach(string key in seedless.F.Seeds.Keys.ToList())seedless.F.Seeds[key]=0;  // ↳ Verarbeitet jedes key aus seedless.F.Seeds.Keys.ToList()
        Check(seedless.NextStep() is {Stage:StartStage.SeedShop,Tool:"shop",Item:"radish",Units:1} buy&&buy.Detail.Contains("„Direkt bestellen“"),"Saatkauf nach dem Geschenk");  // ↳ Prüft „Saatkauf nach dem Geschenk“
        seedless.F.Money=0;  // ↳ Setzt seedless.F.Money auf 0
        Check(seedless.NextStep() is {Stage:StartStage.Tomorrow,Tool:"rest"},"Ohne Geld und Geschenk bleibt die Nacht");  // ↳ Prüft „Ohne Geld und Geschenk bleibt die Nacht“
    }  // ↳ Ende von Stages

    // Zweiter Abschnitt: vom ersten Verkauf zu drei Beeten, einem abgeholten Einkauf und vier verkauften Stück.
    // Liefert die Titel der Gießschritte. Bei Regen bleibt die Liste leer.
    static List<string> Growth(uint seed){  // ↳ Definiert Growth mit Rückgabetyp List<string>
        var v=Farm(seed);  // ↳ Initialisiert v mit Farm(seed)
        while(!v.HasSold)Follow(v,v.NextStep());  // ↳ Wiederholt den Block, solange !v.HasSold
        List<string> wet=[];  // ↳ Initialisiert wet mit []
        // Durst geht vor Aussaat. Jeder Schritt nennt ein Beet, das noch keinen Auftrag hat.
        void Soak(){  // ↳ Definiert die lokale Funktion Soak
            HashSet<int> sites=[];  // ↳ Initialisiert sites mit []
            while(v.NextStep() is {Stage:StartStage.Water} thirsty){  // ↳ Wiederholt den Block, solange v.NextStep() is {Stage:StartStage.Water}…
                Check(sites.Add(thirsty.Site)&&sites.Count<=3,"Vorgemerktes Beet wird erneut zum Gießen genannt");  // ↳ Prüft „Vorgemerktes Beet wird erneut zum Gießen genannt“
                wet.Add(thirsty.Title);Follow(v,thirsty,false);  // ↳ Ergänzt thirsty.Title in wet
            }  // ↳ Ende von while-Schleife
            if(sites.Count==0)return;  // ↳ Beendet den Aufruf, falls sites.Count==0
            Check(v.NextStep() is {Stage:StartStage.WaterWork,Waiting:true},"Gießen läuft auf allen Beeten");  // ↳ Prüft „Gießen läuft auf allen Beeten“
            Follow(v,v.NextStep());  // ↳ Ruft Follow auf
        }  // ↳ Ende von Soak
        string Goals()=>string.Join(" ",v.GrowthGoals().Select(g=>$"{g.Key} {g.Have}/{g.Need}"));  // ↳ Definiert die lokale Funktion Goals
        var saved=ValleyStore.Encode(v);  // ↳ Initialisiert saved mit ValleyStore.Encode(v)
        Check(Goals()=="beds 1/3 supply 0/1 sales 1/4"&&!v.Established&&!v.HasBought&&  // ↳ Prüft Goals()=="beds 1/3 supply 0/1…
            v.NextStep() is {Stage:StartStage.Expand,Tool:"hoe",Title:"Lege 2 weitere Beete an"},"Ziele nach dem ersten Verkauf · "+Goals());  // ↳ Ruft v.NextStep auf
        Check(ValleyStore.Encode(v).SequenceEqual(saved),"Auskunft zum Hofaufbau verändert den Hof");  // ↳ Prüft „Auskunft zum Hofaufbau verändert den Hof“
        var young=saved;  // ↳ Stand gleich nach dem ersten Verkauf für die Abbauprobe vor dem Hofaufbau (BP-136.09).
        // Vorgemerkte Beete zählen mit. Danach ist das abgeerntete Beet an der Reihe, noch während gehackt wird.
        Follow(v,v.NextStep(),false);  // ↳ Ruft Follow auf
        Check(v.NextStep() is {Stage:StartStage.Expand,Title:"Lege ein weiteres Beet an"}&&v.F.Tiles.Count==1,"Zweites Beet vorgemerkt");  // ↳ Prüft „Zweites Beet vorgemerkt“
        Follow(v,v.NextStep(),false);  // ↳ Ruft Follow auf
        var again=v.NextStep();  // ↳ Initialisiert again mit v.NextStep()
        Check(again is {Stage:StartStage.Seed,Tool:"sow"}&&again.Site==v.F.Tiles.Single().Id,"Aussaat während der Beetarbeit");  // ↳ Prüft „Aussaat während der Beetarbeit“
        Follow(v,again,false);  // ↳ Ruft Follow auf
        Check(v.NextStep() is {Stage:StartStage.BedWork,Waiting:true,Title:var digging}&&digging.EndsWith("legt die Beete an"),"Beetarbeit vor der Aussaat");  // ↳ Prüft „Beetarbeit vor der Aussaat“
        Follow(v,v.NextStep());  // ↳ Ruft Follow auf
        Check(v.F.Tiles.Count==3&&Goals().StartsWith("beds 3/3"),"Drei Beete");  // ↳ Prüft „Drei Beete“
        Soak();  // ↳ Ruft Soak auf
        // Mehrere Beete: Jeder Schritt nennt ein Beet, das noch keinen Auftrag hat.
        var sow=v.NextStep();  // ↳ Initialisiert sow mit v.NextStep()
        Check(sow is {Stage:StartStage.Seed,Title:"Säe auf 2 freien Beeten aus"},"Zwei freie Beete · "+sow.Title);  // ↳ Prüft sow is {Stage:StartStage.Seed…
        Follow(v,sow,false);  // ↳ Ruft Follow auf
        var last=v.NextStep();  // ↳ Initialisiert last mit v.NextStep()
        Check(last is {Stage:StartStage.Seed,Title:"Säe auf dem freien Beet aus"}&&last.Site!=sow.Site,"Vorgemerktes Beet wird erneut genannt");  // ↳ Prüft „Vorgemerktes Beet wird erneut genannt“
        Follow(v,last,false);  // ↳ Ruft Follow auf
        Check(v.NextStep() is {Stage:StartStage.SowWork,Waiting:true},"Aussaat läuft auf allen Beeten");  // ↳ Prüft „Aussaat läuft auf allen Beeten“
        Follow(v,v.NextStep());  // ↳ Ruft Follow auf
        Soak();  // ↳ Ruft Soak auf
        // Der Einkauf: Die Auskunft empfiehlt Art und Menge, bezahlt wird nur durch den eigenen Befehl.
        var buy=v.NextStep();  // ↳ Initialisiert buy mit v.NextStep()
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Check(buy is {Stage:StartStage.Buy,Tool:"shop",Item:"radish",Units:>=1,Title:"Kaufe Saatgut nach"}&&buy.Detail.Contains("„Handel“")&&buy.Detail.Contains("„Direkt bestellen“")&&  // ↳ Prüft buy is {Stage:StartStage.Buy…
            v.PendingPurchase==null,"Einkauf empfohlen · "+buy.Stage);  // ↳ Verknüpft die Teilausdrücke mit ==
        saved=ValleyStore.Encode(v);  // ↳ Setzt saved auf ValleyStore.Encode(v)
        var quote=v.QuoteBasket([new(buy.Item,buy.Units)]);  // ↳ Initialisiert quote mit v.QuoteBasket([new(buy.Item,buy.Units)])
        Check(quote.Block==""&&ValleyStore.Encode(v).SequenceEqual(saved)&&v.F.Money==cash,"Entwurf im Fachmarkt kostet Geld");  // ↳ Prüft „Entwurf im Fachmarkt kostet Geld“
        Portions(v);  // ↳ Ruft Portions mit v auf
        Follow(v,buy);  // ↳ Ruft Follow auf
        var fetch=v.NextStep();  // ↳ Initialisiert fetch mit v.NextStep()
        Check(v.F.Money==cash-quote.Cost&&!v.HasBought&&fetch is {Stage:StartStage.Pickup,Tool:"shop"}&&fetch.Units==buy.Units&&fetch.Detail.Contains("„Abholung“")&&  // ↳ Prüft „Bezahlte Ware wartet am Fachmarkt“
            Goals().Contains("supply 0/1"),"Bezahlte Ware wartet am Fachmarkt");  // ↳ Sucht "supply 0/1" in Goals()
        // Nach dem Laden gilt derselbe Schritt. Übernimmt Mira den Weg, heißt es warten.
        Check(Reload(v).NextStep()==fetch,"Abholung nach dem Laden");  // ↳ Prüft „Abholung nach dem Laden“
        var staff=Reload(v);  // ↳ Initialisiert staff mit Reload(v)
        Accept(staff.Hire());Accept(staff.CollectGoods(true));  // ↳ Prüft den Erfolg von staff.Hire()
        Check(staff.NextStep() is {Stage:StartStage.PickupWork,Waiting:true,Title:var helper}&&helper.StartsWith(staff.Helper.Name),"Abholung durch Mira");  // ↳ Prüft „Abholung durch Mira“
        Follow(v,fetch,false);  // ↳ Ruft Follow auf
        Check(v.NextStep() is {Stage:StartStage.PickupWork,Waiting:true,Title:var carrier}&&carrier.StartsWith(v.Player.Name)&&!v.HasBought,"Abholung läuft");  // ↳ Prüft „Abholung läuft“
        Follow(v,v.NextStep());  // ↳ Ruft Follow auf
        Check(v.HasBought&&v.PendingPurchase==null&&Goals()=="beds 3/3 supply 1/1 sales 1/4"&&!v.Established&&v.FreeSeed(buy.Item)>=buy.Units,"Einkauf am Haus");  // ↳ Prüft „Einkauf am Haus“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.HasBought&&Goals()=="beds 3/3 supply 1/1 sales 1/4","Wareneingang nach dem Laden");  // ↳ Prüft „Wareneingang nach dem Laden“
        // Bis zur Ernte bleibt nur die Nacht. Reife Beete werden zusammen vorgemerkt und in einem Gang verkauft.
        for(int night=0;night<8&&!v.F.Tiles.Any(t=>t.Ready);night++){  // ↳ Wiederholt den Schritt, solange night<8&&!v.F.Tiles.Any(t=>t.Ready)
            Soak();  // ↳ Ruft Soak auf
            var step=v.NextStep();  // ↳ Initialisiert step mit v.NextStep()
            Check(step.Stage==StartStage.Grow,"Wartezeit im Hofaufbau · "+step.Stage);  // ↳ Prüft step.Stage==StartStage.Grow
            Follow(v,step);  // ↳ Ruft Follow auf
        }  // ↳ Ende von Zählschleife
        var ripe=v.NextStep();  // ↳ Initialisiert ripe mit v.NextStep()
        Check(ripe is {Stage:StartStage.Ripe,Title:"3 Beete sind erntereif"},"Drei reife Beete · "+ripe.Title);  // ↳ Prüft ripe is {Stage:StartStage.Ripe…
        for(int i=0;i<3;i++)Follow(v,v.NextStep(),false);  // ↳ Wiederholt den Schritt, solange i<3
        Check(v.NextStep() is {Stage:StartStage.HarvestWork,Waiting:true},"Ernte aller Beete läuft");  // ↳ Prüft „Ernte aller Beete läuft“
        Follow(v,v.NextStep());  // ↳ Ruft Follow auf
        var stock=v.NextStep();  // ↳ Initialisiert stock mit v.NextStep()
        Check(stock is {Stage:StartStage.Stock,Tool:"shop"}&&stock.Detail.StartsWith("3 Stück liegen im Haus."),"Drei Stück im Haus · "+stock.Detail);  // ↳ Prüft stock is {Stage:StartStage.Stock…
        while(!v.Established){  // ↳ Wiederholt den Block, solange !v.Established
            var step=v.NextStep();  // ↳ Initialisiert step mit v.NextStep()
            Check(step.Stage is StartStage.Stock or StartStage.Selling,"Verkauf im Hofaufbau · "+step.Stage);  // ↳ Prüft step.Stage is StartStage.Stock…
            Follow(v,step);  // ↳ Ruft Follow auf
        }  // ↳ Ende von while-Schleife
        Check(Goals()=="beds 3/3 supply 1/1 sales 4/4"&&v.GrowthGoals().All(g=>g.Met)&&v.F.Stats["sold"]>=Valley.StarterSales,"Hof läuft · "+Goals());  // ↳ Prüft Goals()=="beds 3/3 supply 1/1…
        Lean(v,young);  // ↳ Abbau eines Beets vor und nach dem Hofaufbau, der Hof dieser Probe bleibt unverändert (BP-136.09).
        // Danach bleibt nur noch die Routine. Ausbau und Einkauf werden nicht mehr angemahnt.
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Established,"Laufender Hof nach dem Laden");  // ↳ Prüft „Laufender Hof nach dem Laden“
        for(int i=0;i<40&&v.F.Day<12;i++){  // ↳ Wiederholt den Schritt, solange i<40&&v.F.Day<12
            var step=v.NextStep();  // ↳ Initialisiert step mit v.NextStep()
            Check(step.Stage is not (StartStage.Expand or StartStage.Buy or StartStage.Bed),"Routine nach dem Hofaufbau · "+step.Stage);  // ↳ Prüft step.Stage is not (StartStage…
            Follow(v,step,false);  // ↳ Ruft Follow auf
        }  // ↳ Ende von Zählschleife
        // Wer schon lange verkauft, gilt auch mit einem Beet und ohne Einkauf als eingespielt.
        var old=Farm();  // ↳ Initialisiert old mit Farm()
        Accept(old.Order("hoe",old.BedSpot()!.Value));Work(old);  // ↳ Prüft den Erfolg von old.Order("hoe",old.BedSpot()!…
        old.F.Stats["revenue"]=90;old.F.Stats["sold"]=Valley.SeasonedSales-1;  // ↳ Setzt old.F.Stats["revenue"] auf 90
        Check(old.HasSold&&!old.Established&&old.NextStep().Stage==StartStage.Expand,"Elf Verkäufe ohne Ausbau");  // ↳ Prüft „Elf Verkäufe ohne Ausbau“
        old.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Setzt old.F.Stats["sold"] auf Valley.SeasonedSales
        Check(old.Established&&!old.HasBought&&old.NextStep().Stage==StartStage.Seed,"Zwölf Verkäufe gelten als eingespielt");  // ↳ Prüft „Zwölf Verkäufe gelten als eingespielt“
        return wet;  // ↳ Liefert wet
    }  // ↳ Ende von Growth

    // Fällt nach dem Hofaufbau unter zwölf Verkäufen ein Beet weg, bleibt der Hof laufend. Die Zeile nennt weiter den Alltag statt
    // der Einstiegsziele, auch nach dem Laden. Vor dem Hofaufbau führt sie wie bisher zurück zum Beetschritt (BP-136.09).
    static void Lean(Valley running,byte[] young){
        var v=Reload(running);  // ↳ Eine Kopie des eben laufenden Hofs.
        decimal sold=v.F.Stats["sold"];  // ↳ Vier bis elf verkaufte Stück, also nur über drei Beete laufend.
        var spare=v.F.Tiles.FirstOrDefault(t=>v.CanRemoveSite(t.Id).Ok);  // ↳ Nach dem Verkauf sind die Beete abgeerntet.
        Check(sold<Valley.SeasonedSales&&spare!=null&&v.Established&&v.F.Settled==0,"Leeres Beet auf dem laufenden Hof · "+sold);  // ↳ Ohne Abbau steht noch kein Tag im Spielstand.
        Accept(v.Dismantle(spare!.Id));  // ↳ Derselbe Kernweg wie „Abbauen“ im Fenster des Beets.
        var step=v.NextStep();  // ↳ Die Auskunft nach dem Abbau.
        Check(v.F.Tiles.Count==Valley.StarterBeds-1&&v.Established&&v.F.Settled==v.F.Day&&v.GrowthGoals()[0] is {Have:2,Met:false}&&  // ↳ Das Ziel zählt weiter echt, der Hof bleibt trotzdem laufend.
            step.Stage is not (StartStage.Expand or StartStage.Buy or StartStage.Bed),"Laufender Hof nach dem Abbau eines Beets · "+step.Stage+" · "+step.Title);  // ↳ Kein Ausbauschritt mehr.
        v=Reload(v);  // ↳ Gespeichert und geladen.
        Check(v.Established&&v.F.Settled>0&&v.NextStep()==step,"Laufender Hof nach Abbau und Laden · "+v.NextStep().Title);  // ↳ Dieselbe Zeile wie vor dem Speichern.
        // Ein verfälschter Tag wird beim Laden abgewiesen: nach dem heutigen Tag, negativ oder ohne einen Verkauf.
        static bool Refused(Valley x){try{ValleyStore.Decode(ValleyStore.Encode(x));return false;}catch(InvalidDataException){return true;}}  // ↳ Wie die übrigen Speicherproben.
        var late=Reload(v);late.F.Settled=late.F.Day+1;  // ↳ Ein Tag in der Zukunft.
        var negative=Reload(v);negative.F.Settled=-1;  // ↳ Kein gültiger Tag.
        var unsold=Farm();unsold.F.Settled=unsold.F.Day;  // ↳ Laufend ohne einen einzigen Verkauf.
        Check(Refused(late)&&Refused(negative)&&Refused(unsold),"Verfälschter Tag des laufenden Hofs");  // ↳ Alle drei Fälle abgelehnt.
        // Auch Teilflächen vereinen und ein neuer Einkaufszettel halten den Tag fest, bevor sie Beete oder den Wareneingang ändern.
        var joined=Reload(running);var halved=joined.F.Tiles.First(t=>joined.CanRemoveSite(t.Id).Ok).Id;  // ↳ Ein leeres Beet des laufenden Hofs.
        Accept(joined.SplitBed(halved,false,1));Check(joined.F.Tiles.Count==Valley.StarterBeds+1&&joined.F.Settled==0,"Beet geteilt");  // ↳ Teilen allein hält nichts fest.
        Accept(joined.JoinBed(halved));  // ↳ Vereint die beiden Teilflächen wieder.
        var bought=Reload(running);Accept(bought.Checkout(bought.QuoteBasket([new("radish",1)])));  // ↳ Ein weiterer Einkauf im Fachmarkt.
        Check(joined.Established&&joined.F.Settled==joined.F.Day&&bought.Established&&bought.F.Settled==bought.F.Day,"Vereinen und Einkauf halten den laufenden Hof fest");  // ↳ Beide Wege schreiben den Tag.
        // Vor dem Hofaufbau zählt das Beet wie bisher: Nach dem Abbau nennt die Zeile wieder den Beetschritt, kein Tag im Spielstand.
        var early=ValleyStore.Decode(young);early.BeginObserving();  // ↳ Stand gleich nach dem ersten Verkauf.
        var bed=early.F.Tiles.Single();  // ↳ Das abgeerntete erste Beet.
        Accept(early.Dismantle(bed.Id));  // ↳ Abbau vor dem Hofaufbau.
        Check(!early.Established&&early.F.Settled==0&&early.NextStep() is {Stage:StartStage.Expand,Tool:"hoe"},"Abbau vor dem Hofaufbau · "+early.NextStep().Title);  // ↳ Die Einstiegsziele bleiben.
    }  // ↳ Ende von Lean

    // Empfohlene Kaufmenge: was den Beeten fehlt, höchstens aber, was am Regal liegt und die Kasse hergibt.
    // Der Entwurf, den die Zeile im Fachmarkt auf die Liste legt, muss sich mit einem Klick bezahlen lassen.
    static void Portions(Valley farm){  // ↳ Definiert die Aktion Portions
        Valley Bare(){  // ↳ Definiert die lokale Funktion Bare
            var copy=Reload(farm);  // ↳ Initialisiert copy mit Reload(farm)
            foreach(string key in copy.F.Seeds.Keys.ToList())copy.F.Seeds[key]=0;  // ↳ Verarbeitet jedes key aus copy.F.Seeds.Keys.ToList()
            return copy;  // ↳ Liefert copy
        }  // ↳ Ende von Bare
        StartStep Advice(Valley v,string item,int units,string detail){  // ↳ Definiert die lokale Funktion Advice
            var step=v.NextStep();  // ↳ Initialisiert step mit v.NextStep()
            var basket=step.Item==""?null:v.QuoteBasket([new(step.Item,step.Units)]);  // ↳ Initialisiert basket mit je nach step.Item=="" entweder null oder v.QuoteBasket(…
            Check(step.Stage==StartStage.Buy&&step.Item==item&&step.Units==units&&basket is {Block:""}&&step.Detail.Contains(Valley.Content.Goods[item].Name),  // ↳ Prüft step.Stage==StartStage.Buy&&step…
                $"{detail} · {step.Stage} {step.Item} {step.Units} {basket?.Block}");  // ↳ Übergibt $"{detail} · {step.Stage} {step.Item}…
            return step;  // ↳ Liefert step
        }  // ↳ Ende von Advice
        var tight=Bare();  // ↳ Initialisiert tight mit Bare()
        int beds=tight.F.Tiles.Count;  // ↳ Initialisiert beds mit tight.F.Tiles.Count
        decimal one=tight.ShelfPrice("radish",1),two=tight.ShelfPrice("radish",2);  // ↳ Legt one, two vom Typ decimal an
        Check(beds==Valley.StarterBeds&&tight.F.Money>=tight.ShelfPrice("radish",beds),"Ausgangslage für die Kaufmenge");  // ↳ Prüft „Ausgangslage für die Kaufmenge“
        Advice(tight,"radish",beds,"Ohne Vorrat braucht jedes Beet eine Portion");  // ↳ Ruft Advice auf
        tight.F.Seeds["radish"]=1;  // ↳ Setzt tight.F.Seeds["radish"] auf 1
        Advice(tight,"radish",beds-1,"Vorrat zählt mit");  // ↳ Ruft Advice auf
        tight.F.Seeds["radish"]=beds+2;  // ↳ Setzt tight.F.Seeds["radish"] auf beds+2
        Advice(tight,"radish",1,"Mit vollem Vorrat bleibt eine Portion");  // ↳ Ruft Advice auf
        tight.F.Seeds["radish"]=0;  // ↳ Setzt tight.F.Seeds["radish"] auf 0
        tight.F.Money=two;  // ↳ Setzt tight.F.Money auf two
        Advice(tight,"radish",2,"Kasse reicht genau für zwei Portionen");  // ↳ Ruft Advice auf
        tight.F.Money=two-.01m;  // ↳ Setzt tight.F.Money auf two-.01m
        Advice(tight,"radish",1,"Kasse reicht für eine Portion");  // ↳ Ruft Advice auf
        tight.F.Money=one;  // ↳ Setzt tight.F.Money auf one
        Advice(tight,"radish",1,"Kasse reicht genau für eine Portion");  // ↳ Ruft Advice auf
        tight.F.Money=one-.01m;  // ↳ Setzt tight.F.Money auf one-.01m
        Check(tight.NextStep() is {Stage:StartStage.Grow,Item:""},"Einkauf ohne Geld empfohlen");  // ↳ Prüft „Einkauf ohne Geld empfohlen“
        // Das Dorf kauft am selben Regal. Was dort fehlt, empfiehlt die Auskunft nicht.
        var scarce=Bare();  // ↳ Initialisiert scarce mit Bare()
        void Village(string key,int units){  // ↳ Definiert die lokale Funktion Village
            var shop=scarce.S.Retail??=new(){Since=scarce.F.Day};  // ↳ Initialisiert shop mit scarce.S.Retail??=new(){Since=scarce.F…
            if(!shop.Shelves.TryGetValue(key,out var rack))shop.Shelves[key]=rack=new();  // ↳ Setzt shop.Shelves[key] auf rack=new(), falls !shop.Shelves.TryGetValue(key,out var…
            decimal income=scarce.ShelfPrice(key,1)*units;  // ↳ Initialisiert income mit scarce.ShelfPrice(key,1)*units
            rack.Village+=units;rack.VillageIncome+=income;shop.Capital+=income;  // ↳ Ergänzt rack.Village um units
        }  // ↳ Ende von Village
        int shelf=scarce.OnDisplay("radish");  // ↳ Initialisiert shelf mit scarce.OnDisplay("radish")
        Check(shelf>=beds,"Volles Regal zum Auftakt · "+shelf);  // ↳ Prüft shelf>=beds
        Village("radish",shelf-2);  // ↳ Ruft Village auf
        Check(scarce.OnDisplay("radish")==2,"Zwei Portionen am Regal");  // ↳ Prüft „Zwei Portionen am Regal“
        var few=Advice(scarce,"radish",2,"Regal begrenzt die Menge");  // ↳ Initialisiert few mit Advice(scarce,"radish",2,"Regal begrenzt…
        // Der knappe Stand ist ein gültiger Spielstand. Nach dem Laden gilt dieselbe Empfehlung.
        Check(Reload(scarce).NextStep()==few,"Knappes Regal nach dem Laden");  // ↳ Prüft „Knappes Regal nach dem Laden“
        Village("radish",2);  // ↳ Ruft Village auf
        var other=scarce.NextStep();  // ↳ Initialisiert other mit scarce.NextStep()
        Check(scarce.OnDisplay("radish")==0&&other is {Stage:StartStage.Buy,Units:>=1}&&other.Item!="radish"&&Valley.Content.Crop(other.Item)&&  // ↳ Prüft scarce.OnDisplay("radish")=…
            scarce.QuoteBasket([new(other.Item,other.Units)]).Block==""&&other.Detail.Contains(Valley.Content.Goods[other.Item].Name),  // ↳ Verknüpft die Teilausdrücke mit ==
            "Ausverkaufte Sorte · "+other.Stage+" "+other.Item+" "+other.Units);  // ↳ Übergibt "Ausverkaufte Sorte · "+other.Stage+" "…
        // Dasselbe gilt für den Kauf vor dem ersten Verkauf, wenn das Saatgeschenk schon abgeholt ist.
        var early=Farm();  // ↳ Initialisiert early mit Farm()
        Accept(early.Order("hoe",early.BedSpot()!.Value));Work(early);  // ↳ Prüft den Erfolg von early.Order("hoe",early.BedSpot(…
        Accept(early.Order("hoe",early.BedSpot()!.Value));Work(early);  // ↳ Prüft den Erfolg von early.Order("hoe",early.BedSpot(…
        Accept(early.Game.Gift());  // ↳ Prüft den Erfolg von early.Game.Gift()
        foreach(string key in early.F.Seeds.Keys.ToList())early.F.Seeds[key]=0;  // ↳ Verarbeitet jedes key aus early.F.Seeds.Keys.ToList()
        Check(early.NextStep() is {Stage:StartStage.SeedShop,Item:"radish",Units:2},"Zwei leere Beete ohne Saat");  // ↳ Prüft „Zwei leere Beete ohne Saat“
        early.F.Money=one;  // ↳ Setzt early.F.Money auf one
        Check(early.NextStep() is {Stage:StartStage.SeedShop,Item:"radish",Units:1} single&&early.QuoteBasket([new(single.Item,single.Units)]).Block=="",  // ↳ Prüft „Saatkauf über der Kasse“
            "Saatkauf über der Kasse");  // ↳ Übergibt "Saatkauf über der Kasse"
        // Ein großes Feld auf einmal: Zwölf Beete brauchen mehr Saat, als die Kasse nach dem ersten Verkauf bezahlt.
        var field=Bare();  // ↳ Initialisiert field mit Bare()
        for(int i=field.F.Tiles.Count;i<12;i++)Accept(field.Order("hoe",field.BedSpot()!.Value));  // ↳ Wiederholt den Schritt, solange i<12
        Work(field);  // ↳ Ruft Work mit field auf
        Accept(field.Game.Gift());  // ↳ Prüft den Erfolg von field.Game.Gift()
        foreach(string key in field.F.Seeds.Keys.ToList())field.F.Seeds[key]=0;  // ↳ Verarbeitet jedes key aus field.F.Seeds.Keys.ToList()
        int empty=field.F.Tiles.Count(t=>t.Crop=="");  // ↳ Initialisiert empty mit field.F.Tiles.Count(t=>t.Crop=="")
        field.F.Money=20;  // ↳ Setzt field.F.Money auf 20
        var large=field.NextStep();  // ↳ Initialisiert large mit field.NextStep()
        Check(empty==12-beds&&large is {Stage:StartStage.SeedShop,Item:"radish",Units:5}&&field.ShelfPrice("radish",5)<=20&&field.ShelfPrice("radish",6)>20&&  // ↳ Prüft empty==12-beds&&large is…
            field.QuoteBasket([new(large.Item,large.Units)]).Block=="","Großes Feld über der Kasse · "+large.Stage+" "+large.Item+" "+large.Units);  // ↳ Verknüpft die Teilausdrücke mit ==
        field.F.Money=200;  // ↳ Setzt field.F.Money auf 200
        Check(field.NextStep() is {Stage:StartStage.SeedShop,Units:var all}&&all==empty,"Großes Feld mit voller Kasse");  // ↳ Prüft „Großes Feld mit voller Kasse“
    }  // ↳ Ende von Portions

    // Personal: Ein Beet in der Hand einer Angestellten bietet die Auskunft nicht noch einmal an.
    static void Crew(){  // ↳ Definiert die Aktion Crew
        var v=Farm();  // ↳ Initialisiert v mit Farm()
        v.F.Seeds["radish"]=6;v.F.Money=100;  // ↳ Setzt v.F.Seeds["radish"] auf 6
        for(int i=0;i<3;i++)Accept(v.Order("hoe",new(2*i,0)));  // ↳ Wiederholt den Schritt, solange i<3
        Work(v);  // ↳ Ruft Work mit v auf
        foreach(var bed in v.F.Tiles)Accept(v.Order("sow",v.By(bed.Id)!.At,"radish"));  // ↳ Verarbeitet jedes bed aus v.F.Tiles
        Work(v);  // ↳ Ruft Work mit v auf
        foreach(var t in v.F.Tiles)t.Soil.Moisture=100;  // ↳ Verarbeitet jedes t aus v.F.Tiles
        var first=v.F.Tiles[0];first.Age=first.Definition.Days;  // ↳ Initialisiert first mit v.F.Tiles[0]
        Check(v.NextStep() is {Stage:StartStage.Ripe,Title:"Radieschen ist erntereif"} alone&&alone.Site==first.Id,"Reifes Beet ohne Personal");  // ↳ Prüft „Reifes Beet ohne Personal“
        Accept(v.Engage("tomke",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("tomke",Contract…
        Accept(v.BookShift("tomke",v.F.Day,300,240));  // ↳ Prüft den Erfolg von v.BookShift("tomke",v.F.Day,300…
        var tomke=v.Employee("tomke")!;  // ↳ Initialisiert tomke mit v.Employee("tomke")!
        for(int i=0;i<40000&&!tomke.Body.Jobs.Any(j=>j.Tool=="harvest");i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<40000&&!tomke.Body.Jobs.Any(j=>j.Tool=…
        Check(tomke.Body.Jobs.Any(j=>j.Tool=="harvest"&&j.Id==first.Id)&&v.Player.Jobs.Count==0,"Angestellte übernimmt die Ernte");  // ↳ Prüft „Angestellte übernimmt die Ernte“
        // Nichts mehr anzuklicken: Die Auskunft wartet auf die Angestellte und nennt sie beim Namen.
        var theirs=v.NextStep();  // ↳ Initialisiert theirs mit v.NextStep()
        Check(theirs is {Stage:StartStage.HarvestWork,Waiting:true}&&theirs.Title.StartsWith(tomke.Name),"Warten auf die Angestellte · "+theirs.Title);  // ↳ Prüft theirs is {Stage:StartStage…
        // Zwei weitere Beete werden reif. Gezählt und genannt werden nur die freien.
        foreach(var t in v.F.Tiles)t.Age=t.Definition.Days;  // ↳ Verarbeitet jedes t aus v.F.Tiles
        var open=v.NextStep();  // ↳ Initialisiert open mit v.NextStep()
        Check(open is {Stage:StartStage.Ripe,Title:"2 Beete sind erntereif"}&&open.Site!=first.Id,"Übernommenes Beet wird erneut angeboten · "+open.Title);  // ↳ Prüft open is {Stage:StartStage.Ripe…
        while(v.NextStep() is {Stage:StartStage.Ripe} mine){  // ↳ Wiederholt den Block, solange v.NextStep() is {Stage:StartStage.Ripe}…
            Check(mine.Site!=first.Id,"Beet der Angestellten zur Ernte genannt");  // ↳ Prüft „Beet der Angestellten zur Ernte genannt“
            Accept(v.Order("harvest",v.By(mine.Site)!.At));  // ↳ Prüft den Erfolg von v.Order("harvest",v.By(mine.Site…
        }  // ↳ Ende von while-Schleife
        Check(v.NextStep() is {Stage:StartStage.HarvestWork,Waiting:true,Title:var own}&&own.StartsWith(v.Player.Name),"Eigene Ernte läuft");  // ↳ Prüft „Eigene Ernte läuft“
    }  // ↳ Ende von Crew

    // Der laufende Hof: Nach dem Hofaufbau nennt dieselbe Auskunft, was heute ansteht. Dringendes zuerst, Warten zuletzt.
    static (int cases,int days,int strides,decimal opening,decimal closing) Routine(){  // ↳ Definiert Routine mit Rückgabetyp (int cases,int days,int strides,decimal…
        int cases=0;  // ↳ Initialisiert cases mit 0
        var v=Farm();  // ↳ Initialisiert v mit Farm()
        for(int i=0;i<400&&(v.F.Day<7||v.NextStep().Stage!=StartStage.Grow);i++)Follow(v,v.NextStep());  // ↳ Wiederholt den Schritt, solange i<400&&(v.F.Day<7||v.NextStep().Stage!…
        var calm=v.NextStep();  // ↳ Initialisiert calm mit v.NextStep()
        var saved=ValleyStore.Encode(v);  // ↳ Initialisiert saved mit ValleyStore.Encode(v)
        Check(v.Established&&v.F.Day>=7&&!v.Busy&&calm is {Stage:StartStage.Grow,Tool:"rest",Title:"Für heute ist alles versorgt"}&&  // ↳ Prüft v.Established&&v.F.Day>=7&&!v…
            calm.Detail.StartsWith("Nächste Ernte: "+Valley.Content.Goods[v.F.Find(calm.Site)!.Crop].Name+", reif ")&&calm.Detail.EndsWith("Über „Ausruhen“ vergeht die Nacht."),  // ↳ Ruft calm.Detail.StartsWith auf
            "Ruhiger Tag · "+calm.Stage+" "+calm.Title+" "+calm.Detail);  // ↳ Übergibt "Ruhiger Tag · "+calm.Stage+" "+calm.Title…
        Check(v.NextStep()==calm&&ValleyStore.Encode(v).SequenceEqual(saved)&&Reload(v).NextStep()==calm,"Auskunft zum Hofalltag verändert den Hof oder schwankt");  // ↳ Prüft „Auskunft zum Hofalltag verändert den Hof oder schwankt“
        cases++;  // ↳ Erhöht cases um eins
        // Ware im Testlager wie in den Proben der Logistik: gezählt im Korb, als Charge mit Erntetag und Frist.
        // Jede Charge ist die Ernte eines Beets, darum ein Stück je Charge.
        void Stocked(Valley farm,int units,bool due,int grade=1){  // ↳ Definiert die lokale Funktion Stocked
            int keep=Valley.ShelfLife("radish");  // ↳ Initialisiert keep mit Valley.ShelfLife("radish")
            Check(farm.F.Free(true)+farm.F.Free(false)>=units,"Testlager");  // ↳ Prüft „Testlager“
            for(int i=0;i<units;i++){  // ↳ Wiederholt den Schritt, solange i<units
                if(farm.F.Free(true)>0)farm.F.Bag["radish"][grade]++;else farm.F.House["radish"][grade]++;  // ↳ Erhöht farm.F.Bag["radish"][grade] um eins, falls farm.F.Free(true)>0
                farm.S.Lots.Add(due?new(farm.F.Next++,"radish",grade,1,farm.F.Day-keep+1,farm.F.Day):new(farm.F.Next++,"radish",grade,1,farm.F.Day,farm.F.Day+keep-1));  // ↳ Ergänzt due?new(farm.F.Next++,"radish"… in farm.S.Lots
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Stocked
        void Thirst(Valley farm){foreach(var t in farm.F.Tiles)t.Soil.Moisture=10;}  // ↳ Definiert die lokale Funktion Thirst

        // 1 · Unkraut: Jedes Beet wird einmal genannt, reife Beete nicht. Ohne die Regel Unkraut entfällt der Schritt.
        var weedy=Reload(v);  // ↳ Initialisiert weedy mit Reload(v)
        weedy.F.Tiles[0].Weed=weedy.F.Tiles[2].Weed=true;  // ↳ Setzt weedy.F.Tiles[0].Weed auf weedy.F.Tiles[2].Weed=true
        var weeds=weedy.NextStep();  // ↳ Initialisiert weeds mit weedy.NextStep()
        Check(weeds is {Stage:StartStage.Weed,Tool:"weed",Title:"Unkraut auf 2 Beeten"}&&weeds.Site==weedy.F.Tiles[0].Id&&weeds.Detail.Contains("„Jäten“")&&  // ↳ Prüft weeds is {Stage:StartStage.Weed…
            Reload(weedy).NextStep()==weeds,"Unkraut auf zwei Beeten · "+weeds.Stage+" "+weeds.Title);  // ↳ Verknüpft die Teilausdrücke mit ==
        Follow(weedy,weeds,false);  // ↳ Ruft Follow auf
        var second=weedy.NextStep();  // ↳ Initialisiert second mit weedy.NextStep()
        Check(second is {Stage:StartStage.Weed,Title:"Unkraut auf einem Beet"}&&second.Site==weedy.F.Tiles[2].Id,"Vorgemerktes Beet wird erneut zum Jäten genannt");  // ↳ Prüft „Vorgemerktes Beet wird erneut zum Jäten genannt“
        Follow(weedy,second,false);  // ↳ Ruft Follow auf
        Check(weedy.NextStep() is {Stage:StartStage.Work,Waiting:true} hoeing&&hoeing.Title.StartsWith(weedy.Player.Name),"Jäten läuft");  // ↳ Prüft „Jäten läuft“
        Follow(weedy,weedy.NextStep());  // ↳ Ruft Follow auf
        Check(weedy.NextStep()==calm&&weedy.F.Tiles.All(t=>!t.Weed),"Nach dem Jäten");  // ↳ Prüft „Nach dem Jäten“
        var plain=Reload(v);  // ↳ Initialisiert plain mit Reload(v)
        plain.F.Tiles[0].Weed=true;plain.F.Options.Weeds=false;  // ↳ Setzt plain.F.Tiles[0].Weed auf true
        Check(plain.NextStep().Stage==StartStage.Grow,"Unkraut ohne die Regel Unkraut");  // ↳ Prüft „Unkraut ohne die Regel Unkraut“
        var grown=Reload(v);  // ↳ Initialisiert grown mit Reload(v)
        grown.F.Tiles[1].Weed=true;grown.F.Tiles[1].Age=grown.F.Tiles[1].Definition.Days;  // ↳ Setzt grown.F.Tiles[1].Weed auf true
        Check(grown.F.Tiles[1].Ready&&grown.NextStep() is {Stage:StartStage.Ripe} pick&&pick.Site==grown.F.Tiles[1].Id,"Reifes Beet wird geerntet, nicht gejätet");  // ↳ Prüft „Reifes Beet wird geerntet, nicht gejätet“
        cases++;  // ↳ Erhöht cases um eins

        // 2 · Verkauf: Ware ohne Eile kommt nach der Pflege. Was heute verdirbt, geht vor dem Gießen zum Markt.
        var stocked=Reload(v);  // ↳ Initialisiert stocked mit Reload(v)
        Stocked(stocked,3,false);Thirst(stocked);  // ↳ Ruft Stocked auf
        var water=stocked.NextStep();  // ↳ Initialisiert water mit stocked.NextStep()
        Check(water is {Stage:StartStage.Water,Tool:"water",Title:"3 Beete brauchen Wasser"},"Pflege vor Ware ohne Eile · "+water.Stage+" "+water.Title);  // ↳ Prüft water is {Stage:StartStage.Water…
        while(stocked.NextStep() is {Stage:StartStage.Water} thirsty)Follow(stocked,thirsty,false);  // ↳ Wiederholt den Block, solange stocked.NextStep() is {Stage:StartStage…
        var busy=stocked.NextStep();  // ↳ Initialisiert busy mit stocked.NextStep()
        Check(busy is {Stage:StartStage.Work,Waiting:true}&&busy.Detail.Contains("verkaufst du die Ernte über „Handel“"),"Verkauf wartet auf die eigene Arbeit · "+busy.Detail);  // ↳ Prüft busy is {Stage:StartStage.Work…
        Follow(stocked,busy);  // ↳ Ruft Follow auf
        var sale=stocked.NextStep();  // ↳ Initialisiert sale mit stocked.NextStep()
        int keeps=stocked.S.Lots.Min(l=>l.Until)-stocked.F.Day;  // ↳ Initialisiert keeps mit stocked.S.Lots.Min(l=>l.Until)-stocked.F…
        Check(sale is {Stage:StartStage.Stock,Tool:"shop",Title:"Verkaufe deine Ernte"}&&keeps>=2&&  // ↳ Prüft sale is {Stage:StartStage.Stock…
            sale.Detail.StartsWith($"3 Stück liegen zum Verkauf bereit. Die älteste Ware hält noch {keeps} Tage.")&&  // ↳ Ruft sale.Detail.StartsWith auf
            sale.Detail.Contains("„Zum Markt bringen“")&&Reload(stocked).NextStep()==sale,"Ware ohne Eile · "+sale.Title+" "+sale.Detail);  // ↳ Sucht "„Zum Markt bringen“" in sale.Detail
        // Was morgen zum letzten Mal haltbar ist, eilt noch nicht, steht aber im Text.
        var aging=Reload(stocked);  // ↳ Initialisiert aging mit Reload(stocked)
        foreach(var aged in aging.S.Lots.ToList()){aging.S.Lots.Remove(aged);aging.S.Lots.Add(aged with{Day=aging.F.Day-Valley.ShelfLife(aged.K)+2,Until=aging.F.Day+1});}  // ↳ Verarbeitet jedes aged aus aging.S.Lots.ToList()
        Check(aging.NextStep() is {Stage:StartStage.Stock,Title:"Verkaufe deine Ernte"} old&&old.Detail.Contains("Die älteste Ware verdirbt morgen Nacht.")&&  // ↳ Prüft aging.NextStep() is…
            Reload(aging).NextStep()==old,"Ware für morgen · "+aging.NextStep().Title+" "+aging.NextStep().Detail);  // ↳ Verknüpft die Teilausdrücke mit ==
        Follow(stocked,sale,false);  // ↳ Ruft Follow auf
        Check(stocked.NextStep() is {Stage:StartStage.Selling,Waiting:true},"Eigener Verkaufsweg");  // ↳ Prüft „Eigener Verkaufsweg“
        Follow(stocked,stocked.NextStep());  // ↳ Ruft Follow auf
        Check(stocked.NextStep()==calm with{Detail=stocked.NextStep().Detail}&&stocked.S.Lots.Count==0,"Nach dem Verkauf · "+stocked.NextStep().Title);  // ↳ Prüft stocked.NextStep()==calm…
        var urgent=Reload(v);  // ↳ Initialisiert urgent mit Reload(v)
        Stocked(urgent,2,true);Stocked(urgent,3,false);Thirst(urgent);  // ↳ Ruft Stocked auf
        var spoil=urgent.NextStep();  // ↳ Initialisiert spoil mit urgent.NextStep()
        Check(spoil is {Stage:StartStage.Stock,Tool:"shop",Title:"2 Stück verderben heute Nacht"}&&spoil.Detail.Contains("verdirbt über Nacht")&&  // ↳ Prüft spoil is {Stage:StartStage.Stock…
            spoil.Detail.Contains("„Zum Markt bringen“")&&Reload(urgent).NextStep()==spoil,"Verderb vor dem Gießen · "+spoil.Stage+" "+spoil.Title);  // ↳ Sucht "„Zum Markt bringen“" in spoil.Detail
        var single=Reload(v);  // ↳ Initialisiert single mit Reload(v)
        Stocked(single,1,true);  // ↳ Ruft Stocked auf
        Check(single.NextStep() is {Stage:StartStage.Stock,Title:"1 Stück verdirbt heute Nacht"},"Einzahl beim Verderb");  // ↳ Prüft „Einzahl beim Verderb“
        // Reife Beete gehen auch dann vor: Die Ernte kommt in einem Gang mit zum Markt.
        urgent.F.Tiles[0].Age=urgent.F.Tiles[0].Definition.Days;  // ↳ Setzt urgent.F.Tiles[0].Age auf urgent.F.Tiles[0].Definition.Days
        Check(urgent.NextStep() is {Stage:StartStage.Ripe,Title:var reaping}&&reaping==Valley.Content.Goods[urgent.F.Tiles[0].Crop].Name+" ist erntereif","Ernte vor dem Verkauf");  // ↳ Prüft „Ernte vor dem Verkauf“
        Follow(urgent,urgent.NextStep(),false);  // ↳ Ruft Follow auf
        Check(urgent.NextStep() is {Stage:StartStage.Work,Waiting:true} hold&&hold.Detail.Contains("verkaufst du über „Handel“"),"Eiliger Verkauf wartet auf die Ernte");  // ↳ Prüft „Eiliger Verkauf wartet auf die Ernte“
        Follow(urgent,urgent.NextStep());  // ↳ Ruft Follow auf
        Check(urgent.NextStep() is {Stage:StartStage.Stock,Title:"2 Stück verderben heute Nacht"}&&urgent.S.Lots.Count>5,"Verderb nach der Ernte · "+urgent.NextStep().Title);  // ↳ Prüft urgent.NextStep() is…
        // Verschiedene Güten gehen einzeln zum Markt. Das sagt die Auskunft dazu.
        Stocked(urgent,1,false,2);  // ↳ Ruft Stocked auf
        Check(urgent.NextStep() is {Stage:StartStage.Stock} mixed&&mixed.Detail.EndsWith("Jede Sorte und Güte ist ein eigener Gang.")&&Reload(urgent).NextStep()==mixed,"Mehrere Güten im Lager");  // ↳ Prüft „Mehrere Güten im Lager“
        cases++;  // ↳ Erhöht cases um eins

        // 3 · Volles Lager: Die reife Ernte passt erst nach einem Verkauf ins Haus.
        var full=Reload(v);  // ↳ Initialisiert full mit Reload(v)
        Stocked(full,full.Capacity-full.Stock,false);  // ↳ Ruft Stocked auf
        foreach(var t in full.F.Tiles)t.Age=t.Definition.Days;  // ↳ Verarbeitet jedes t aus full.F.Tiles
        var crowded=full.NextStep();  // ↳ Initialisiert crowded mit full.NextStep()
        Check(full.Stock>=full.Capacity&&crowded is {Stage:StartStage.Stock,Tool:"shop",Title:"Das Lager ist voll"}&&crowded.Detail.Contains("passt erst ins Haus")&&  // ↳ Prüft full.Stock>=full…
            full.Possibilities().Any(e=>e.Key=="harvest"&&!e.Ready)&&Reload(full).NextStep()==crowded,"Volles Lager vor der Ernte · "+crowded.Stage+" "+crowded.Title);  // ↳ Ruft Any auf
        cases++;  // ↳ Erhöht cases um eins

        // 4 · Freies Beet: Saat im Vorrat wird gesät. Fehlt sie, führt der Weg zum Geschenk, dann zum Einkauf und zur Abholung.
        var sowing=Reload(v);  // ↳ Initialisiert sowing mit Reload(v)
        Accept(sowing.Order("hoe",sowing.BedSpot()!.Value));  // ↳ Prüft den Erfolg von sowing.Order("hoe",sowing…
        Check(sowing.NextStep() is {Stage:StartStage.Work,Waiting:true},"Beetarbeit am laufenden Hof");  // ↳ Prüft „Beetarbeit am laufenden Hof“
        Work(sowing);  // ↳ Ruft Work mit sowing auf
        void NoSeed(Valley farm){foreach(string key in farm.F.Seeds.Keys.ToList())farm.F.Seeds[key]=0;}  // ↳ Definiert die lokale Funktion NoSeed
        var bare=sowing.F.Tiles.Single(t=>t.Crop=="");  // ↳ Initialisiert bare mit den eindeutigen Treffer aus sowing.F.Tiles
        NoSeed(sowing);sowing.F.Seeds["radish"]=1;  // ↳ Ruft NoSeed mit sowing auf
        Check(sowing.NextStep() is {Stage:StartStage.Seed,Tool:"sow",Title:"Säe auf dem freien Beet aus"} seed&&seed.Site==bare.Id,"Freies Beet mit Saat");  // ↳ Prüft „Freies Beet mit Saat“
        NoSeed(sowing);sowing.F.DailySeed=false;  // ↳ Ruft NoSeed mit sowing auf
        Check(sowing.NextStep() is {Stage:StartStage.SeedShop,Tool:"shop",Item:""} gift&&gift.Detail.Contains("geschenkt"),"Saatgeschenk am laufenden Hof");  // ↳ Prüft „Saatgeschenk am laufenden Hof“
        Follow(sowing,sowing.NextStep());  // ↳ Ruft Follow auf
        Check(sowing.F.DailySeed&&sowing.NextStep().Stage==StartStage.Seed,"Geschenkte Saat am laufenden Hof");  // ↳ Prüft „Geschenkte Saat am laufenden Hof“
        NoSeed(sowing);  // ↳ Ruft NoSeed mit sowing auf
        var buy=sowing.NextStep();  // ↳ Initialisiert buy mit sowing.NextStep()
        decimal cash=sowing.F.Money;  // ↳ Initialisiert cash mit sowing.F.Money
        Check(buy is {Stage:StartStage.SeedShop,Tool:"shop",Units:1}&&Valley.Content.Crop(buy.Item)&&buy.Detail.Contains("„Direkt bestellen“")&&  // ↳ Prüft buy is {Stage:StartStage…
            sowing.QuoteBasket([new(buy.Item,buy.Units)]).Block==""&&sowing.F.Money==cash&&Reload(sowing).NextStep()==buy,"Saatkauf am laufenden Hof · "+buy.Stage+" "+buy.Item+" "+buy.Units);  // ↳ Verknüpft die Teilausdrücke mit ==
        Follow(sowing,buy);  // ↳ Ruft Follow auf
        var fetch=sowing.NextStep();  // ↳ Initialisiert fetch mit sowing.NextStep()
        Check(sowing.F.Money<cash&&fetch is {Stage:StartStage.Pickup,Tool:"shop",Units:1}&&Reload(sowing).NextStep()==fetch,"Abholung am laufenden Hof · "+fetch.Stage);  // ↳ Prüft sowing.F.Money<cash&&fetch is…
        // Mit eigener Arbeit in der Liste wartet der Weg zum Fachmarkt, weitere Beete lassen sich aber vormerken.
        var waiting=Reload(sowing);  // ↳ Initialisiert waiting mit Reload(sowing)
        waiting.F.Tiles[0].Weed=true;  // ↳ Setzt waiting.F.Tiles[0].Weed auf true
        Follow(waiting,waiting.NextStep(),false);  // ↳ Ruft Follow auf
        Check(waiting.NextStep() is {Stage:StartStage.Work,Waiting:true} queue&&queue.Detail.Contains("holst du deinen Einkauf am Fachmarkt ab"),"Abholung wartet auf die eigene Arbeit");  // ↳ Prüft „Abholung wartet auf die eigene Arbeit“
        // Übernimmt Mira die Abholung, bleibt am Hof nichts zu tun.
        var sent=Reload(sowing);  // ↳ Initialisiert sent mit Reload(sowing)
        Accept(sent.Hire());Accept(sent.CollectGoods(true));  // ↳ Prüft den Erfolg von sent.Hire()
        Check(sent.NextStep() is {Stage:StartStage.Work,Waiting:true,Title:var helper}&&helper.StartsWith(sent.Helper.Name),"Abholung durch Mira am laufenden Hof · "+sent.NextStep().Title);  // ↳ Prüft sent.NextStep() is…
        Follow(sowing,fetch,false);  // ↳ Ruft Follow auf
        Check(sowing.NextStep() is {Stage:StartStage.PickupWork,Waiting:true},"Eigener Weg zum Fachmarkt");  // ↳ Prüft „Eigener Weg zum Fachmarkt“
        Follow(sowing,sowing.NextStep());  // ↳ Ruft Follow auf
        Check(sowing.NextStep() is {Stage:StartStage.Seed}&&sowing.FreeSeed(buy.Item)==1,"Saat nach der Abholung");  // ↳ Prüft „Saat nach der Abholung“
        // Ohne Geschenk, Geld und Saat bleibt nur die Nacht. Ohne Beete beginnt es mit einem Beet.
        var broke=Farm();  // ↳ Initialisiert broke mit Farm()
        Accept(broke.Order("hoe",broke.BedSpot()!.Value));Work(broke);  // ↳ Prüft den Erfolg von broke.Order("hoe",broke.BedSpot(…
        broke.F.Stats["revenue"]=90;broke.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Setzt broke.F.Stats["revenue"] auf 90
        NoSeed(broke);broke.F.DailySeed=true;broke.F.Money=0;  // ↳ Ruft NoSeed mit broke auf
        Check(broke.Established&&broke.NextStep() is {Stage:StartStage.Tomorrow,Tool:"rest"},"Laufender Hof ohne Saat und Geld");  // ↳ Prüft „Laufender Hof ohne Saat und Geld“
        var empty=Farm();  // ↳ Initialisiert empty mit Farm()
        empty.F.Stats["revenue"]=90;empty.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Setzt empty.F.Stats["revenue"] auf 90
        Check(empty.Established&&empty.NextStep() is {Stage:StartStage.Bed,Tool:"hoe",Title:"Lege ein Beet an"},"Laufender Hof ohne Beet");  // ↳ Prüft „Laufender Hof ohne Beet“
        cases++;  // ↳ Erhöht cases um eins

        // 5 · Stall: genannt wird, was sich auffüllen lässt. Fehlt das Futter am Hof, führt der Weg in den Fachmarkt.
        var hens=Reload(v);  // ↳ Initialisiert hens mit Reload(v)
        hens.F.Money=400;  // ↳ Setzt hens.F.Money auf 400
        Cell[] spots=[new(4,1),new(-9,0),new(9,7),new(-8,7),new(12,-4)];  // ↳ Initialisiert spots mit [new(4,1),new(-9,0),new(9,7),new(-8,7),new…
        Check(spots.Any(p=>hens.Build("coop",p).Ok),"Kein Platz für den Stall");  // ↳ Prüft „Kein Platz für den Stall“
        int coop=hens.S.Flocks.Single().Id;  // ↳ Initialisiert coop mit hens.S.Flocks.Single().Id
        Accept(hens.Poultry(coop,"hen"));Work(hens);  // ↳ Prüft den Erfolg von hens.Poultry(coop,"hen")
        hens.F.Items["wheat"]=0;  // ↳ Setzt hens.F.Items["wheat"] auf 0
        var care=hens.NextStep();  // ↳ Initialisiert care mit hens.NextStep()
        Check(care is {Stage:StartStage.Coop,Tool:"coop",Title:"Im Stall fehlen Futter und Wasser"}&&care.Site==coop&&care.Detail.Contains("Stall")&&  // ↳ Prüft care is {Stage:StartStage.Coop…
            Reload(hens).NextStep()==care,"Stall ohne Futter und Wasser · "+care.Stage+" "+care.Title);  // ↳ Verknüpft die Teilausdrücke mit ==
        // Angestellte mit Tierpflege im Dienst versorgen den Stall von sich aus. Dann nennt ihn die Auskunft nicht.
        // Nach dem Stopp steht wieder da, was im Stall noch fehlt.
        var tended=Reload(hens);  // ↳ Initialisiert tended mit Reload(hens)
        tended.F.Items["wheat"]=4;  // ↳ Setzt tended.F.Items["wheat"] auf 4
        var ownCare=tended.NextStep();  // ↳ Initialisiert ownCare mit tended.NextStep()
        Check(ownCare is {Stage:StartStage.Coop,Title:"Im Stall fehlen Futter und Wasser"},"Stall mit Futter ohne Personal · "+ownCare.Stage+" "+ownCare.Title);  // ↳ Prüft ownCare is {Stage:StartStage…
        Accept(tended.Engage("kalle",Contract.Aushilfe));  // ↳ Prüft den Erfolg von tended.Engage("kalle",Contract…
        Accept(tended.BookShift("kalle",tended.F.Day,300,240));  // ↳ Prüft den Erfolg von tended.BookShift("kalle",tended…
        var kalle=tended.Employee("kalle")!;  // ↳ Initialisiert kalle mit tended.Employee("kalle")!
        for(int i=0;i<40000&&!kalle.OnDuty;i++)tended.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<40000&&!kalle.OnDuty
        var staffCare=tended.NextStep();  // ↳ Initialisiert staffCare mit tended.NextStep()
        Check(kalle.OnDuty&&kalle.Auto&&tended.Player.Jobs.Count==0&&staffCare.Stage is not (StartStage.Coop or StartStage.Eggs or StartStage.Fodder),  // ↳ Prüft kalle.OnDuty&&kalle.Auto&&tended…
            "Stall in der Hand des Angestellten · "+staffCare.Stage+" "+staffCare.Title);  // ↳ Übergibt "Stall in der Hand des Angestellten · "…
        Accept(tended.StopStaff("kalle"));  // ↳ Prüft den Erfolg von tended.StopStaff("kalle")
        var afterStop=tended.NextStep();  // ↳ Initialisiert afterStop mit tended.NextStep()
        var roost=tended.S.Flocks[0];  // ↳ Initialisiert roost mit tended.S.Flocks[0]
        Check(!kalle.Auto&&(roost.Feed<roost.Need||roost.Water<roost.Need?afterStop.Stage==StartStage.Coop:afterStop.Stage!=StartStage.Coop),  // ↳ Prüft !kalle.Auto&&(roost.Feed<roost…
            $"Stall nach dem Stopp · {afterStop.Stage} {afterStop.Title} · Futter {roost.Feed}/{roost.Need}, Wasser {roost.Water}/{roost.Need}");  // ↳ Übergibt $"Stall nach dem Stopp · {afterStop.Stage}…
        // Ohne Wasser, Futter und Geld lässt sich nichts auffüllen. Dann hält der Stall die Auskunft nicht auf.
        var stuck=Reload(hens);  // ↳ Initialisiert stuck mit Reload(hens)
        stuck.S.Water.Can=0;stuck.S.Water.Well=0;stuck.F.Money=0;  // ↳ Setzt stuck.S.Water.Can auf 0
        Check(stuck.NextStep().Stage is not (StartStage.Coop or StartStage.Fodder),"Stall ohne Ausweg · "+stuck.NextStep().Stage);  // ↳ Prüft stuck.NextStep().Stage is not…
        Follow(hens,care);  // ↳ Ruft Follow auf
        var fodder=hens.NextStep();  // ↳ Initialisiert fodder mit hens.NextStep()
        cash=hens.F.Money;  // ↳ Setzt cash auf hens.F.Money
        Check(hens.S.Flocks[0] is {Water:1,Feed:0}&&fodder is {Stage:StartStage.Fodder,Tool:"shop",Item:"wheat",Units:1,Title:"Im Stall fehlt Futter"}&&  // ↳ Prüft hens.S.Flocks[0] is {Water:1…
            fodder.Detail.Contains("Futterweizen")&&fodder.Detail.Contains("„Direkt bestellen“")&&hens.QuoteBasket([new(fodder.Item,fodder.Units)]).Block==""&&  // ↳ Sucht "Futterweizen" in fodder.Detail
            hens.F.Money==cash&&Reload(hens).NextStep()==fodder,"Futter fehlt am Hof · "+fodder.Stage+" "+fodder.Title);  // ↳ Verknüpft die Teilausdrücke mit ==
        Follow(hens,fodder);  // ↳ Ruft Follow auf
        Check(hens.NextStep().Stage==StartStage.Pickup,"Futter wartet am Fachmarkt");  // ↳ Prüft „Futter wartet am Fachmarkt“
        Follow(hens,hens.NextStep());  // ↳ Ruft Follow auf
        var feed=hens.NextStep();  // ↳ Initialisiert feed mit hens.NextStep()
        Check(hens.F.Items["wheat"]==1&&feed is {Stage:StartStage.Coop,Title:"Im Stall fehlt Futter"}&&feed.Site==coop,"Futter am Hof · "+feed.Stage+" "+feed.Title);  // ↳ Prüft hens.F.Items["wheat"]==1&&feed…
        Follow(hens,feed,false);  // ↳ Ruft Follow auf
        Check(hens.NextStep().Stage!=StartStage.Coop,"Vorgemerkte Fütterung wird erneut genannt");  // ↳ Prüft „Vorgemerkte Fütterung wird erneut genannt“
        Work(hens);  // ↳ Ruft Work mit hens auf
        Check(hens.S.Flocks[0] is {Water:1,Feed:1}&&hens.NextStep().Stage is not (StartStage.Coop or StartStage.Fodder),"Versorgter Stall · "+hens.NextStep().Stage);  // ↳ Prüft hens.S.Flocks[0] is {Water:1…
        // Am nächsten Morgen liegt ein Ei im Nest. Erst wird der Stall versorgt, dann gesammelt, und beides vor der Nachtruhe.
        hens.F.Items["wheat"]=4;  // ↳ Setzt hens.F.Items["wheat"] auf 4
        for(int move=0;move<24&&hens.NextStep() is {Tool:not "rest"} more;move++)Follow(hens,more);  // ↳ Wiederholt den Schritt, solange move<24&&hens.NextStep() is {Tool:not…
        Accept(hens.Finish());hens.Observe();  // ↳ Prüft den Erfolg von hens.Finish()
        Check(hens.S.Flocks[0] is {Eggs.Count:1,Feed:0,Water:0},"Kein Ei nach der versorgten Nacht");  // ↳ Prüft „Kein Ei nach der versorgten Nacht“
        var egg=hens.NextStep();  // ↳ Initialisiert egg mit hens.NextStep()
        int supplied=0;  // ↳ Initialisiert supplied mit 0
        for(int move=0;move<16&&egg.Stage!=StartStage.Eggs;move++){  // ↳ Wiederholt den Schritt, solange move<16&&egg.Stage!=StartStage.Eggs
            Check(egg.Tool!="rest","Nachtruhe vor dem Ei im Nest · "+egg.Stage+" "+egg.Title);  // ↳ Prüft egg.Tool!="rest"
            if(egg.Stage==StartStage.Coop)supplied++;  // ↳ Erhöht supplied um eins, falls egg.Stage==StartStage.Coop
            Follow(hens,egg);egg=hens.NextStep();  // ↳ Ruft Follow auf
        }  // ↳ Ende von Zählschleife
        Check(supplied==2&&hens.S.Flocks[0] is {Feed:1,Water:1}&&egg is {Stage:StartStage.Eggs,Tool:"coop",Title:"Im Nest liegt ein Ei"}&&egg.Site==coop&&  // ↳ Prüft supplied==2&&hens.S.Flocks[0] is…
            egg.Detail.Contains("„Eier sammeln“")&&Reload(hens).NextStep()==egg,$"Ei im Nest · {egg.Stage} {egg.Title} · {supplied} Gänge zur Versorgung");  // ↳ Sucht "„Eier sammeln“" in egg.Detail
        // Stallarbeit nimmt der Hof erst an, wenn die eigene Figur frei ist. Solange nennt die Auskunft sie für danach.
        var tied=Reload(hens);  // ↳ Initialisiert tied mit Reload(hens)
        Accept(tied.Order("hoe",tied.BedSpot() ?? throw new Exception("Hofalltag · keine freie Wiese")));  // ↳ Prüft den Erfolg von tied.Order("hoe",tied.BedSpot()…
        var held=tied.NextStep();  // ↳ Initialisiert held mit tied.NextStep()
        Check(held.Stage is not (StartStage.Eggs or StartStage.Coop)&&!tied.Poultry(coop,"collect").Ok&&  // ↳ Prüft held.Stage is not (StartStage…
            (held.Stage!=StartStage.Work||held.Detail.Contains("sammelst du die Eier im Stall ein")),"Stall bei laufender Arbeit · "+held.Stage+" · "+held.Detail);  // ↳ Ergänzt die Argumente von Check
        Work(tied);  // ↳ Ruft Work mit tied auf
        for(int move=0;move<24&&tied.NextStep() is {Tool:not ("rest" or "coop")} other;move++)Follow(tied,other);  // ↳ Wiederholt den Schritt, solange move<24&&tied.NextStep() is {Tool:not…
        Check(tied.NextStep()==egg,"Ei nach der Arbeit · "+tied.NextStep().Stage+" "+tied.NextStep().Title);  // ↳ Prüft tied.NextStep()==egg
        // Ohne Platz im Lager bleibt das Ei im Nest. Dann geht es mit der übrigen Arbeit weiter.
        var crammed=Reload(hens);  // ↳ Initialisiert crammed mit Reload(hens)
        Stocked(crammed,crammed.Capacity-crammed.Stock,false);  // ↳ Ruft Stocked auf
        Check(crammed.NextStep().Stage!=StartStage.Eggs&&!crammed.Poultry(coop,"collect").Ok,"Ei bei vollem Lager · "+crammed.NextStep().Stage);  // ↳ Prüft crammed.NextStep().Stage!…
        Follow(hens,egg);  // ↳ Ruft Follow auf
        Check(hens.S.Flocks[0].Eggs.Count==0&&hens.AvailableStock("egg",1)+hens.AvailableStock("egg",0)+hens.AvailableStock("egg",2)==1&&  // ↳ Prüft hens.S.Flocks[0].Eggs.Count=…
            hens.NextStep().Stage is not (StartStage.Eggs or StartStage.Coop),"Ei eingesammelt · "+hens.NextStep().Stage);  // ↳ Ruft hens.NextStep auf
        cases++;  // ↳ Erhöht cases um eins

        // 6 · Rate: Erst kurz vor der Fälligkeit und nur, wenn das Geld fehlt. Dann steht sie vor der Nachtruhe.
        var debt=Reload(v);  // ↳ Initialisiert debt mit Reload(v)
        Accept(debt.SetMoneyRules(new(CreditRisk.Normal,true,false)));  // ↳ Prüft den Erfolg von debt.SetMoneyRules(new…
        Accept(debt.AcceptFinance(debt.FinancePlan(CreditAction.Borrow,25,2)));  // ↳ Prüft den Erfolg von debt.AcceptFinance(debt…
        var loan=debt.Bank.Loan!;  // ↳ Initialisiert loan mit debt.Bank.Loan!
        debt.F.Money=0;  // ↳ Setzt debt.F.Money auf 0
        Check(loan.Due==debt.F.Day+7&&debt.NextStep().Stage==StartStage.Grow,"Rate lange vor der Fälligkeit");  // ↳ Prüft „Rate lange vor der Fälligkeit“
        debt.F.Money=60;  // ↳ Setzt debt.F.Money auf 60
        for(int i=0;i<200&&debt.F.Day<loan.Due-2;i++)Follow(debt,debt.NextStep());  // ↳ Wiederholt den Schritt, solange i<200&&debt.F.Day<loan.Due-2
        for(int i=0;i<60&&debt.NextStep() is {Tool:not "rest"} chore;i++)Follow(debt,chore);  // ↳ Wiederholt den Schritt, solange i<60&&debt.NextStep() is {Tool:not "rest"}…
        Check(debt.F.Day==loan.Due-2&&debt.Bank.Loan==loan&&debt.NextStep().Stage is StartStage.Grow or StartStage.Tomorrow,"Zwei Tage vor der Rate mit Geld · "+debt.NextStep().Stage);  // ↳ Prüft debt.F.Day==loan.Due-2&&debt…
        debt.F.Money=loan.Next.Total-3;  // ↳ Setzt debt.F.Money auf loan.Next.Total-3
        saved=ValleyStore.Encode(debt);  // ↳ Setzt saved auf ValleyStore.Encode(debt)
        var rate=debt.NextStep();  // ↳ Initialisiert rate mit debt.NextStep()
        Check(rate is {Stage:StartStage.Bank,Tool:"bank",Title:"Für die Rate fehlen 3,00 €"}&&rate.Detail.Contains($"an Tag {loan.Due} fällig")&&rate.Detail.Contains("Hofkasse")&&  // ↳ Prüft rate is {Stage:StartStage.Bank…
            ValleyStore.Encode(debt).SequenceEqual(saved)&&debt.Bank.Loan==loan,"Rate ohne Deckung · "+rate.Stage+" "+rate.Title+" "+rate.Detail);  // ↳ Ruft SequenceEqual mit saved auf
        debt.F.Money=loan.Next.Total;  // ↳ Setzt debt.F.Money auf loan.Next.Total
        Check(debt.NextStep().Tool=="rest","Gedeckte Rate wird angemahnt");  // ↳ Prüft „Gedeckte Rate wird angemahnt“
        cases++;  // ↳ Erhöht cases um eins

        // 7 · Mira verkauft: Der Markt nimmt keinen zweiten Auftrag an, am Hof geht es weiter. Die Nachtruhe wartet auf sie.
        var mira=Reload(v);  // ↳ Initialisiert mira mit Reload(v)
        Stocked(mira,2,false);  // ↳ Ruft Stocked auf
        Accept(mira.Hire());  // ↳ Prüft den Erfolg von mira.Hire()
        var lot=mira.S.Lots[0];  // ↳ Initialisiert lot mit mira.S.Lots[0]
        Accept(mira.Ship(mira.Offer(mira.Market.Id,lot.K,lot.Q,1,true) ?? throw new Exception("Erster Verkauf · kein Angebot für Mira")));  // ↳ Prüft den Erfolg von mira.Ship(mira.Offer(mira.Market…
        Check(mira.Selling&&mira.Player.Jobs.Count==0&&mira.NextStep() is {Stage:StartStage.Work,Waiting:true,Title:var away}&&away.StartsWith(mira.Helper.Name),  // ↳ Prüft mira.Selling&&mira.Player.Jobs…
            "Mira ist unterwegs · "+mira.NextStep().Stage+" "+mira.NextStep().Title);  // ↳ Übergibt "Mira ist unterwegs · "+mira.NextStep()…
        Thirst(mira);  // ↳ Ruft Thirst mit mira auf
        Check(mira.NextStep() is {Stage:StartStage.Water,Tool:"water"},"Hofarbeit während Miras Verkauf · "+mira.NextStep().Stage);  // ↳ Prüft mira.NextStep() is…
        while(mira.NextStep() is {Stage:StartStage.Water} pour)Follow(mira,pour,false);  // ↳ Wiederholt den Block, solange mira.NextStep() is {Stage:StartStage…
        Check(mira.NextStep() is {Stage:StartStage.Work,Waiting:true} mine&&mine.Title.StartsWith(mira.Player.Name),"Eigene Arbeit während Miras Verkauf");  // ↳ Prüft „Eigene Arbeit während Miras Verkauf“
        Work(mira);  // ↳ Ruft Work mit mira auf
        Check(!mira.Selling&&mira.NextStep() is {Stage:StartStage.Stock,Title:"Verkaufe deine Ernte"} rest&&rest.Detail.StartsWith("1 Stück liegt zum Verkauf bereit."),"Restliche Ware nach Miras Verkauf · "+mira.NextStep().Title);  // ↳ Prüft !mira.Selling&&mira.NextStep()…
        cases++;  // ↳ Erhöht cases um eins

        // 8 · Personal: Was Angestellte im Dienst von sich aus übernehmen, nennt die Auskunft nicht noch einmal.
        var staffed=Reload(v);  // ↳ Initialisiert staffed mit Reload(v)
        Follow(staffed,staffed.NextStep());  // ↳ Ruft Follow auf
        foreach(var t in staffed.F.Tiles){t.Age=t.Definition.Days;t.Soil.Moisture=100;t.Weed=false;}  // ↳ Verarbeitet jedes t aus staffed.F.Tiles
        int beds=staffed.F.Tiles.Count;  // ↳ Initialisiert beds mit staffed.F.Tiles.Count
        Check(staffed.NextStep() is {Stage:StartStage.Ripe,Title:var all}&&all==$"{beds} Beete sind erntereif","Reife Beete ohne Personal · "+staffed.NextStep().Title);  // ↳ Prüft staffed.NextStep() is…
        staffed.F.Money=100;  // ↳ Setzt staffed.F.Money auf 100
        Accept(staffed.Engage("tomke",Contract.Aushilfe));  // ↳ Prüft den Erfolg von staffed.Engage("tomke",Contract…
        Accept(staffed.BookShift("tomke",staffed.F.Day,300,240));  // ↳ Prüft den Erfolg von staffed.BookShift("tomke"…
        Check(staffed.NextStep().Stage==StartStage.Ripe,"Gebuchte Schicht vor dem Dienstbeginn");  // ↳ Prüft „Gebuchte Schicht vor dem Dienstbeginn“
        var tomke=staffed.Employee("tomke")!;  // ↳ Initialisiert tomke mit staffed.Employee("tomke")!
        for(int i=0;i<40000&&!tomke.Body.Jobs.Any(j=>j.Tool=="harvest");i++)staffed.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<40000&&!tomke.Body.Jobs.Any(j=>j.Tool=…
        var theirs=staffed.NextStep();  // ↳ Initialisiert theirs mit staffed.NextStep()
        Check(tomke.OnDuty&&tomke.Auto&&tomke.Body.Jobs.Any(j=>j.Tool=="harvest")&&staffed.F.Tiles.Count(t=>t.Ready)>=beds-1&&  // ↳ Prüft tomke.OnDuty&&tomke.Auto&&tomke…
            theirs.Stage is not (StartStage.Ripe or StartStage.HarvestWork)&&staffed.Player.Jobs.Count==0,"Ernte in der Hand der Angestellten · "+theirs.Stage+" "+theirs.Title);  // ↳ Ergänzt die Argumente von Check
        // Nach dem Stopp arbeitet sie nicht mehr von sich aus. Die offenen Beete stehen wieder in der Auskunft.
        Accept(staffed.StopStaff("tomke"));  // ↳ Prüft den Erfolg von staffed.StopStaff("tomke")
        int open=staffed.F.Tiles.Count(t=>t.Ready);  // ↳ Initialisiert open mit staffed.F.Tiles.Count(t=>t.Ready)
        var back=staffed.NextStep();  // ↳ Initialisiert back mit staffed.NextStep()
        Check(!tomke.Auto&&open>=beds-1&&back is {Stage:StartStage.Ripe}&&back.Title==(open==1?Valley.Content.Goods[staffed.F.Tiles.First(t=>t.Ready).Crop].Name+" ist erntereif":$"{open} Beete sind erntereif"),  // ↳ Prüft !tomke.Auto&&open>=beds-1&&back…
            "Offene Beete nach dem Stopp · "+back.Stage+" "+back.Title);  // ↳ Übergibt "Offene Beete nach dem Stopp · "+back…
        cases++;  // ↳ Erhöht cases um eins

        // 9 · Regenstation: Was die Automatik heute um Mitternacht versorgt, braucht die Kanne nicht.
        var auto=Reload(v);  // ↳ Initialisiert auto mit Reload(v)
        auto.F.Money=400;  // ↳ Setzt auto.F.Money auf 400
        // Die Station steht so nah an den Beeten, dass alle in ihrem Radius liegen.
        var plots=auto.F.Tiles.Select(t=>auto.By(t.Id)!.At).ToList();  // ↳ Initialisiert plots mit eine Liste aus auto.F.Tiles.Select(t=>auto.By(t.Id)!.At)
        var near=from dx in Enumerable.Range(-6,13) from dz in Enumerable.Range(-6,13)  // ↳ Initialisiert near mit from dx in Enumerable.Range(-6,13) from dz…
            let cell=new Cell(plots[0].X+dx,plots[0].Z+dz) orderby plots.Max(p=>Math.Abs(p.X-cell.X)+Math.Abs(p.Z-cell.Z)) select cell;  // ↳ Ergänzt den Wert für near
        Check(near.Any(p=>auto.Build("pump",p).Ok)&&auto.Pump!=null,"Kein Platz für die Regenstation");  // ↳ Prüft „Kein Platz für die Regenstation“
        Thirst(auto);  // ↳ Ruft Thirst mit auto auf
        int crops=auto.F.Tiles.Count(t=>t.Crop!=""&&!t.Ready);  // ↳ Initialisiert crops mit auto.F.Tiles.Count(t=>t.Crop!=""&&!t.Ready…
        var byHand=auto.NextStep();  // ↳ Initialisiert byHand mit auto.NextStep()
        Check(crops>=2&&auto.S.Water is {Reserve:0,Auto:true}&&byHand.Stage==StartStage.Water&&byHand.Title==$"{crops} Beete brauchen Wasser","Leere Tonne · "+byHand.Stage+" "+byHand.Title);  // ↳ Prüft crops>=2&&auto.S.Water is…
        auto.S.Water.Reserve=auto.S.Water.TankCapacity;  // ↳ Setzt auto.S.Water.Reserve auf auto.S.Water.TankCapacity
        var plan=auto.Estimate(auto.CurrentStation()!);  // ↳ Initialisiert plan mit auto.Estimate(auto.CurrentStation()!)
        var tank=auto.NextStep();  // ↳ Initialisiert tank mit auto.NextStep()
        Check(plan is {Ok:true}&&plan.Covered>=crops&&plan.Litres>0&&tank.Stage!=StartStage.Water&&Reload(auto).NextStep()==tank,  // ↳ Prüft plan is {Ok:true}&&plan.Covered>…
            $"Volle Tonne · {tank.Stage} {tank.Title} · {plan.Covered} Beete in Reichweite, {plan.Litres} l");  // ↳ Übergibt $"Volle Tonne · {tank.Stage} {tank.Title}…
        // Die Nacht gibt der Auskunft recht: Jedes Beet wächst, obwohl niemand gegossen hat.
        var night=Reload(auto);  // ↳ Initialisiert night mit Reload(auto)
        var ages=night.F.Tiles.ToDictionary(t=>t.Id,t=>t.Age);  // ↳ Initialisiert ages mit night.F.Tiles.ToDictionary(t=>t.Id,t=>t…
        for(int move=0;move<24&&night.NextStep() is {Tool:not "rest"} more;move++){Check(more.Stage!=StartStage.Water,"Gießen trotz Automatik");Follow(night,more);}  // ↳ Wiederholt den Schritt, solange move<24&&night.NextStep() is {Tool:not…
        Accept(night.Finish());  // ↳ Prüft den Erfolg von night.Finish()
        Check(night.S.Water.Pumped>0&&night.F.Tiles.Where(t=>ages.ContainsKey(t.Id)&&t.Crop!="").All(t=>t.Age>ages[t.Id]||t.Ready),"Nacht mit Automatik · gepumpt "+night.S.Water.Pumped);  // ↳ Prüft night.S.Water.Pumped>0&&night.F…
        // Reicht die Tonne nur für ein Beet, nennt die Auskunft die übrigen.
        var scarce=Reload(auto);  // ↳ Initialisiert scarce mit Reload(auto)
        var driest=scarce.F.Tiles.Where(t=>t.Crop!=""&&!t.Ready).OrderBy(t=>t.Soil.ExactMoisture).ThenBy(t=>t.Id).First();  // ↳ Initialisiert driest mit scarce.F.Tiles.Where(t=>t.Crop!=""&&!t…
        scarce.S.Water.Reserve=(Irrigation.Deficit(driest)+9)/10;  // ↳ Setzt scarce.S.Water.Reserve auf (Irrigation.Deficit(driest)+9)/10
        var others=scarce.NextStep();  // ↳ Initialisiert others mit scarce.NextStep()
        Check(others.Stage==StartStage.Water&&others.Site!=driest.Id&&others.Title==(crops==2?Valley.Content.Goods[scarce.F.Tiles.First(t=>t.Id==others.Site).Crop].Name+" braucht Wasser":$"{crops-1} Beete brauchen Wasser"),  // ↳ Prüft others.Stage==StartStage…
            "Knappe Tonne · "+others.Stage+" "+others.Title);  // ↳ Übergibt "Knappe Tonne · "+others.Stage+" "+others…
        // Ohne Automatik gießt wieder der Spieler.
        Accept(auto.ProgramStation(auto.CurrentStation()! with{Auto=false}));  // ↳ Prüft den Erfolg von auto.ProgramStation(auto…
        Check(auto.NextStep()==byHand,"Automatik aus · "+auto.NextStep().Stage+" "+auto.NextStep().Title);  // ↳ Prüft auto.NextStep()==byHand
        cases++;  // ↳ Erhöht cases um eins

        // 10 · Apfelbaum: Trockene Wurzeln und reife Äpfel gehören zum Tagwerk. Ein Baum wird nur ganz abgeerntet.
        var orchard=Reload(v);  // ↳ Initialisiert orchard mit Reload(v)
        orchard.F.Money=400;  // ↳ Setzt orchard.F.Money auf 400
        var home=orchard.By(orchard.F.Tiles[0].Id)!.At;  // ↳ Initialisiert home mit orchard.By(orchard.F.Tiles[0].Id)!.At
        var places=from dx in Enumerable.Range(-6,13) from dz in Enumerable.Range(-6,13) let cell=new Cell(home.X+dx,home.Z+dz)  // ↳ Initialisiert places mit from dx in Enumerable.Range(-6,13) from dz…
            orderby Math.Abs(dx)+Math.Abs(dz) select cell;  // ↳ Ergänzt den Wert für places
        Check(places.Any(p=>orchard.Build("apple",p).Ok),"Kein Platz für den Apfelbaum");  // ↳ Prüft „Kein Platz für den Apfelbaum“
        Work(orchard);  // ↳ Ruft Work mit orchard auf
        var tree=orchard.S.Trees.Single();  // ↳ Initialisiert tree mit den eindeutigen Treffer aus orchard.S.Trees
        Check(tree is {Moisture:>=3,Fruit:0}&&orchard.NextStep().Stage!=StartStage.Water,"Junger Baum · "+orchard.NextStep().Title);  // ↳ Prüft tree is {Moisture:>=3…
        // Der Hof folgt drei Tage nur der Auskunft. Sie nennt den Baum, sobald seine Wurzeln trocken sind, und er wächst jede Nacht.
        int poured=0;  // ↳ Initialisiert poured mit 0
        for(int i=0;i<600&&(orchard.F.Day<v.F.Day+3||orchard.NextStep().Stage!=StartStage.Grow);i++){  // ↳ Wiederholt den Schritt, solange i<600&&(orchard.F.Day<v.F.Day+3||orchard…
            var move=orchard.NextStep();  // ↳ Initialisiert move mit orchard.NextStep()
            if(move.Site==tree.Id){  // ↳ Führt den Zweig aus, wenn move.Site==tree.Id
                Check(move is {Stage:StartStage.Water,Tool:"water",Title:"Der Apfelbaum braucht Wasser"}&&tree.Moisture==0&&move.Detail.Contains("„Gießen“"),"Baum im Tagwerk · "+move.Stage+" "+move.Title);  // ↳ Prüft move is {Stage:StartStage.Water…
                poured++;  // ↳ Erhöht poured um eins
            }  // ↳ Ende von Bedingung move.Site==tree.Id
            Follow(orchard,move);  // ↳ Ruft Follow auf
        }  // ↳ Ende von Zählschleife
        Check(poured>=1&&tree.Days==orchard.F.Day-v.F.Day&&tree.Moisture>0,$"Baum wächst nicht jede Nacht · {tree.Days} Tage, gegossen {poured}, Feuchte {tree.Moisture}");  // ↳ Prüft poured>=1&&tree.Days==orchard.F…
        // Trockene Wurzeln: Beete gehen vor, Vorgemerktes entfällt, Regen gießt selbst.
        orchard.F.Weather="sun";tree.Moisture=0;  // ↳ Setzt orchard.F.Weather auf "sun"
        var roots=orchard.NextStep();  // ↳ Initialisiert roots mit orchard.NextStep()
        Check(roots is {Stage:StartStage.Water,Tool:"water",Title:"Der Apfelbaum braucht Wasser"}&&roots.Site==tree.Id&&Reload(orchard).NextStep()==roots,  // ↳ Prüft roots is {Stage:StartStage.Water…
            "Trockener Baum · "+roots.Stage+" "+roots.Title);  // ↳ Übergibt "Trockener Baum · "+roots.Stage+" "+roots…
        var wet=Reload(orchard);wet.F.Weather="rain";  // ↳ Initialisiert wet mit Reload(orchard)
        Check(wet.NextStep().Stage==StartStage.Grow,"Trockener Baum im Regen · "+wet.NextStep().Title);  // ↳ Prüft wet.NextStep().Stage==StartStage…
        var both=Reload(orchard);Thirst(both);  // ↳ Initialisiert both mit Reload(orchard)
        Check(both.NextStep() is {Stage:StartStage.Water} bedFirst&&bedFirst.Site!=tree.Id&&!bedFirst.Title.Contains("Apfel"),"Beete vor dem Baum · "+both.NextStep().Title);  // ↳ Prüft both.NextStep() is…
        Follow(orchard,roots,false);  // ↳ Ruft Follow auf
        Check(orchard.Player.Jobs.Any(j=>j.Tool=="roots"&&j.Id==tree.Id)&&orchard.NextStep() is {Stage:StartStage.Work,Waiting:true},"Vorgemerkter Baum wird erneut genannt · "+orchard.NextStep().Title);  // ↳ Prüft orchard.Player.Jobs.Any(j=>j…
        Follow(orchard,orchard.NextStep());  // ↳ Ruft Follow auf
        Check(tree.Moisture>0&&orchard.NextStep().Stage==StartStage.Grow,"Nach dem Gießen des Baums · "+orchard.NextStep().Title);  // ↳ Prüft tree.Moisture>0&&orchard…
        // Reife Äpfel: Die Auskunft nennt Menge und Frist. Die Nächte geben ihr recht.
        int crop=4;  // ↳ Initialisiert crop mit 4
        tree.Days=9;tree.Fruit=crop;tree.RipeDay=orchard.F.Day-2;  // ↳ Setzt tree.Days auf 9
        var apples=orchard.NextStep();  // ↳ Initialisiert apples mit orchard.NextStep()
        Check(apples is {Stage:StartStage.Ripe,Tool:"harvest"}&&apples.Title==$"Der Apfelbaum trägt {crop} reife Äpfel"&&apples.Site==tree.Id&&  // ↳ Prüft apples is {Stage:StartStage.Ripe…
            apples.Detail.Contains("„Ernten“")&&apples.Detail.EndsWith("In 4 Tagen fallen die Äpfel vom Baum.")&&Reload(orchard).NextStep()==apples,  // ↳ Sucht "„Ernten“" in apples.Detail
            "Reife Äpfel · "+apples.Stage+" "+apples.Title+" "+apples.Detail);  // ↳ Übergibt "Reife Äpfel · "+apples.Stage+" "+apples…
        var late=Reload(orchard);  // ↳ Initialisiert late mit Reload(orchard)
        var hanging=late.S.Trees.Single();  // ↳ Initialisiert hanging mit den eindeutigen Treffer aus late.S.Trees
        hanging.RipeDay=late.F.Day-5;  // ↳ Setzt hanging.RipeDay auf late.F.Day-5
        Check(late.NextStep().Detail.EndsWith("Morgen Nacht fallen die Äpfel vom Baum."),"Vorletzter Tag am Baum · "+late.NextStep().Detail);  // ↳ Prüft late.NextStep().Detail.EndsWith…
        Accept(late.Finish());  // ↳ Prüft den Erfolg von late.Finish()
        Check(hanging.Fruit==crop&&late.NextStep() is {Stage:StartStage.Ripe} lastDay&&  // ↳ Prüft hanging.Fruit==crop&&late…
            (lastDay.Site!=hanging.Id||lastDay.Detail.EndsWith("Heute Nacht fallen die Äpfel vom Baum.")),"Letzter Tag am Baum · "+late.NextStep().Title+" "+late.NextStep().Detail);  // ↳ Ergänzt die Argumente von Check
        Accept(late.Finish());  // ↳ Prüft den Erfolg von late.Finish()
        Check(hanging.Fruit==0&&late.S.Fallen==crop,"Äpfel fallen nicht in der genannten Nacht");  // ↳ Prüft „Äpfel fallen nicht in der genannten Nacht“
        // Der Winter kommt der Frist zuvor: Am letzten Herbsttag fallen die Äpfel morgen Nacht.
        var fall=Reload(orchard);  // ↳ Initialisiert fall mit Reload(orchard)
        var leafless=fall.S.Trees.Single();  // ↳ Initialisiert leafless mit den eindeutigen Treffer aus fall.S.Trees
        fall.F.Calendar=3*fall.F.Options.Length-1;  // ↳ Setzt fall.F.Calendar auf 3*fall.F.Options.Length-1
        var lastFall=fall.NextStep();  // ↳ Initialisiert lastFall mit fall.NextStep()
        Check(fall.F.Season==2&&lastFall.Site==leafless.Id&&lastFall.Detail.EndsWith("Morgen Nacht fallen die Äpfel vom Baum."),"Letzter Herbsttag · "+lastFall.Title+" "+lastFall.Detail);  // ↳ Prüft fall.F.Season==2&&lastFall.Site=…
        Accept(fall.Finish());  // ↳ Prüft den Erfolg von fall.Finish()
        Check(fall.F.Season==3&&leafless.Fruit==crop&&fall.NextStep() is {Stage:StartStage.Ripe} firstFrost&&  // ↳ Prüft fall.F.Season==3&&leafless.Fruit…
            (firstFrost.Site!=leafless.Id||firstFrost.Detail.EndsWith("Heute Nacht fallen die Äpfel vom Baum.")),"Erster Wintertag · "+leafless.Fruit+" Äpfel · "+fall.NextStep().Title+" "+fall.NextStep().Detail);  // ↳ Ergänzt die Argumente von Check
        Accept(fall.Finish());  // ↳ Prüft den Erfolg von fall.Finish()
        Check(leafless.Fruit==0,"Äpfel hängen nach der ersten Winternacht");  // ↳ Prüft „Äpfel hängen nach der ersten Winternacht“
        // Fehlt im Lager der Platz für die ganze Baumernte, geht der Verkauf vor und nennt den Grund.
        var packed=Reload(orchard);  // ↳ Initialisiert packed mit Reload(orchard)
        Stocked(packed,packed.Capacity-packed.Stock-crop+1,false);  // ↳ Ruft Stocked auf
        var room=packed.NextStep();  // ↳ Initialisiert room mit packed.NextStep()
        Check(packed.Capacity-packed.Stock==crop-1&&room is {Stage:StartStage.Stock,Tool:"shop",Title:"Für die Äpfel fehlt Platz im Lager"}&&room.Detail.StartsWith("Ein Baum wird nur ganz abgeerntet."),  // ↳ Prüft packed.Capacity-packed.Stock=…
            "Baumernte ohne Platz · "+room.Stage+" "+room.Title);  // ↳ Übergibt "Baumernte ohne Platz · "+room.Stage+" "…
        // Pflücken: Vorgemerktes entfällt, danach liegen die Äpfel zum Verkauf im Lager.
        Follow(orchard,apples,false);  // ↳ Ruft Follow auf
        Check(orchard.Player.Jobs.Any(j=>j.Tool=="pick"&&j.Id==tree.Id)&&orchard.NextStep() is {Stage:StartStage.Work,Waiting:true},"Vorgemerkte Baumernte wird erneut genannt · "+orchard.NextStep().Title);  // ↳ Prüft orchard.Player.Jobs.Any(j=>j…
        Follow(orchard,orchard.NextStep());  // ↳ Ruft Follow auf
        Check(tree.Fruit==0&&orchard.F.Amount("apple")==crop&&orchard.NextStep() is {Stage:StartStage.Stock,Title:"Verkaufe deine Ernte"},"Nach dem Pflücken · "+orchard.NextStep().Title);  // ↳ Prüft tree.Fruit==0&&orchard.F.Amount…
        cases++;  // ↳ Erhöht cases um eins

        // 11 · Langlauf: Ein Hof folgt 70 Tage nur der Auskunft, durch alle vier Jahreszeiten.
        // Jeder genannte Schritt lässt sich ausführen, keine Nacht bleibt aus, und der Hof wirtschaftet mit Gewinn.
        var steady=Reload(v);  // ↳ Initialisiert steady mit Reload(v)
        decimal opening=steady.F.Money;  // ↳ Initialisiert opening mit steady.F.Money
        var met=new HashSet<StartStage>();  // ↳ Initialisiert met mit ein neues Objekt vom Typ HashSet<StartStage>
        var year=new HashSet<int>();  // ↳ Initialisiert year mit ein neues Objekt vom Typ HashSet<int>
        int strides=0;  // ↳ Initialisiert strides mit 0
        for(;strides<40000&&steady.F.Day<v.F.Day+70;strides++){  // ↳ Wiederholt den Schritt, solange strides<40000&&steady.F.Day<v.F.Day+70
            var stride=steady.NextStep();  // ↳ Initialisiert stride mit steady.NextStep()
            met.Add(stride.Stage);year.Add(steady.F.Season);  // ↳ Ergänzt stride.Stage in met
            Follow(steady,stride);  // ↳ Ruft Follow auf
        }  // ↳ Ende von Zählschleife
        Check(steady.F.Day==v.F.Day+70&&year.Count==4&&steady.F.Money>opening&&  // ↳ Prüft steady.F.Day==v.F.Day+70&&year…
            new[]{StartStage.Seed,StartStage.Water,StartStage.Ripe,StartStage.Stock,StartStage.Grow}.All(met.Contains)&&Reload(steady).NextStep()==steady.NextStep(),  // ↳ Ruft All mit met.Contains auf
            $"Langlauf · Tag {steady.F.Day} · {year.Count} Jahreszeiten · Kasse {opening} → {steady.F.Money} · {string.Join(", ",met)}");  // ↳ Übergibt $"Langlauf · Tag {steady.F.Day} · {year…
        cases++;  // ↳ Erhöht cases um eins
        return (cases,v.F.Day,strides,opening,steady.F.Money);  // ↳ Liefert (cases,v.F.Day,strides,opening,steady.F…
    }  // ↳ Ende von Routine

    static void Course(){  // ↳ Definiert die Aktion Course
        var v=Farm();  // ↳ Initialisiert v mit Farm()
        var course=Valley.Courses["start"];  // ↳ Initialisiert course mit Valley.Courses["start"]
        Check(Valley.Courses.Keys.First()=="start"&&course.Steps.Length==7&&course.Steps.All(s=>Explanation.All.ContainsKey(s.Topic)),"Lernweg an erster Stelle");  // ↳ Prüft „Lernweg an erster Stelle“
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        v.StudyCourse("start");  // ↳ Ruft v.StudyCourse mit "start" auf
        Check(!v.CheckLesson()&&v.F.Money==cash&&!v.Busy,"Lernweg handelt selbst");  // ↳ Prüft „Lernweg handelt selbst“
        int guard=0;  // ↳ Initialisiert guard mit 0
        while(!v.HasSold&&guard++<40){  // ↳ Wiederholt den Block, solange !v.HasSold&&guard++<40
            Follow(v,v.NextStep());  // ↳ Ruft Follow auf
            while(v.CheckLesson()){}  // ↳ Wiederholt den Block, solange v.CheckLesson()
            Check(v.F.Money>=cash,"Lernweg kostet Geld");  // ↳ Prüft „Lernweg kostet Geld“
        }  // ↳ Ende von while-Schleife
        while(v.CheckLesson()){}  // ↳ Wiederholt den Block, solange v.CheckLesson()
        Check(v.HasSold&&v.Lesson==null&&v.HelpState.Steps["start"]==7&&v.HelpState.Progress("start").Skipped==0,"Lernweg endet nicht mit dem Erlös");  // ↳ Prüft „Lernweg endet nicht mit dem Erlös“
        // Ein alter Erlös zählt beim Wiederholen nicht.
        v=Reload(v);v.StudyCourse("start",true);  // ↳ Setzt v auf Reload(v)
        for(int i=0;i<7&&v.CheckLesson();i++){}  // ↳ Wiederholt den Schritt, solange i<7&&v.CheckLesson()
        Check(v.Lesson!=null&&v.HelpState.Steps["start"]<7,"Alter Erlös beendet den Lernweg");  // ↳ Prüft „Alter Erlös beendet den Lernweg“
        // Frei spielen merkt sich nur, dass der Lernweg bekannt ist.
        var free=Farm();  // ↳ Initialisiert free mit Farm()
        free.StudyCourse("start");free.StudyCourse("");  // ↳ Ruft free.StudyCourse mit "start" auf
        free=Reload(free);  // ↳ Setzt free auf Reload(free)
        Check(free.HelpState is {Course:""} h&&h.Steps["start"]==0&&free.Lesson==null,"Pausierter Einstieg nach dem Laden");  // ↳ Prüft „Pausierter Einstieg nach dem Laden“
        // Der zweite Lernweg begleitet den Hofaufbau. Er zählt nur, was der Spieler selbst erreicht hat.
        var grow=Valley.Courses["grow"];  // ↳ Initialisiert grow mit Valley.Courses["grow"]
        Check(Valley.Courses.Keys.ElementAt(1)=="grow"&&grow.Name=="Dein Hof wächst"&&grow.Steps.Length==5&&grow.Steps.All(s=>Explanation.All.ContainsKey(s.Topic)),"Zweiter Lernweg an zweiter Stelle");  // ↳ Prüft „Zweiter Lernweg an zweiter Stelle“
        v=Farm();  // ↳ Setzt v auf Farm()
        while(!v.HasSold)Follow(v,v.NextStep());  // ↳ Wiederholt den Block, solange !v.HasSold
        v.StudyCourse("grow");  // ↳ Ruft v.StudyCourse mit "grow" auf
        cash=v.F.Money;  // ↳ Setzt cash auf v.F.Money
        Check(!v.CheckLesson()&&v.F.Money==cash&&!v.Busy&&v.F.Tiles.Count==1&&v.PendingPurchase==null,"Zweiter Lernweg handelt selbst");  // ↳ Prüft „Zweiter Lernweg handelt selbst“
        int stage=0;guard=0;  // ↳ Initialisiert stage mit 0
        bool ahead=false;  // ↳ Merkt, ob der Lernweg schon während der Beetarbeit zur Aussaat weiterging (BP-136.09).
        while(!v.Established&&guard++<80){  // ↳ Wiederholt den Block, solange !v.Established&&guard++<80
            Follow(v,v.NextStep(),false);  // ↳ Ruft Follow auf
            decimal before=v.F.Money;  // ↳ Initialisiert before mit v.F.Money
            while(v.CheckLesson()){}  // ↳ Wiederholt den Block, solange v.CheckLesson()
            Check(v.F.Money==before&&v.HelpState.Steps["grow"]>=stage,"Zweiter Lernweg bucht oder springt zurück");  // ↳ Prüft „Zweiter Lernweg bucht oder springt zurück“
            // Führt die Zeile zur Aussaat, verlangt auch der Lernweg keine weiteren Beete mehr.
            Check(v.Lesson?.Topic!="garden"||v.NextStep().Tool!="sow","Lernweg verlangt Beete, während die Zeile zur Aussaat führt");  // ↳ Lernband und Zeiger widersprechen sich nicht (BP-136.09).
            ahead|=v.Lesson?.Topic=="sow"&&v.F.Tiles.Count<Valley.StarterBeds;  // ↳ Die bestellten Beete werden in diesem Fall noch gegraben.
            stage=v.HelpState.Steps["grow"];  // ↳ Setzt stage auf v.HelpState.Steps["grow"]
            if(stage==3&&v.PendingPurchase!=null){  // ↳ Führt den Zweig aus, wenn stage==3&&v.PendingPurchase!=null
                // Mitten im Lernweg gespeichert: Schritt und offene Abholung bleiben erhalten.
                v=Reload(v);  // ↳ Setzt v auf Reload(v)
                Check(v.Lesson?.Topic=="pickup"&&v.PendingPurchase!=null&&!v.CheckLesson(),"Lernweg nach dem Laden");  // ↳ Prüft „Lernweg nach dem Laden“
            }  // ↳ Ende von Bedingung stage==3&&v.PendingPurchase!…
        }  // ↳ Ende von while-Schleife
        while(v.CheckLesson()){}  // ↳ Wiederholt den Block, solange v.CheckLesson()
        Check(ahead,"Lernweg wartet auf fertige Beete");  // ↳ Bestellte Beete genügen für den ersten Schritt, wie in der Zeile (BP-136.09).
        Check(v.Established&&v.Lesson==null&&v.HelpState.Steps["grow"]==5&&v.HelpState.Progress("grow").Skipped==0,"Zweiter Lernweg endet nicht mit dem laufenden Hof");  // ↳ Prüft „Zweiter Lernweg endet nicht mit dem laufenden Hof“
        // Auf einem laufenden Hof ist der Abschnitt beim Wiederholen sofort erfüllt.
        v.StudyCourse("grow",true);  // ↳ Ruft v.StudyCourse auf
        for(int i=0;i<5&&v.CheckLesson();i++){}  // ↳ Wiederholt den Schritt, solange i<5&&v.CheckLesson()
        Check(v.Lesson==null,"Wiederholung auf dem laufenden Hof");  // ↳ Prüft „Wiederholung auf dem laufenden Hof“
        // Auf dem leeren Hof erfüllt sich kein Schritt von selbst.
        var idle=Farm();  // ↳ Initialisiert idle mit Farm()
        idle.StudyCourse("grow");  // ↳ Ruft idle.StudyCourse mit "grow" auf
        Check(!idle.CheckLesson()&&idle.Lesson?.Topic=="garden","Hofaufbau ohne Hof");  // ↳ Prüft „Hofaufbau ohne Hof“
        // Bricht der Spieler die bestellten Beete ab, nennt der Lernweg wieder die Beete wie Zeile und Zeiger (BP-136.09).
        var undo=Farm();  // ↳ Neuer Hof bis zum ersten Verkauf, dann der zweite Lernweg.
        while(!undo.HasSold)Follow(undo,undo.NextStep());  // ↳ Folgt der Zeile bis zum ersten Erlös.
        undo.StudyCourse("grow");  // ↳ Startet „Dein Hof wächst“ beim ersten Schritt.
        for(int i=0;i<4&&undo.NextStep().Tool=="hoe";i++)Follow(undo,undo.NextStep(),false);  // ↳ Bestellt die fehlenden Beete, ohne auf das Graben zu warten.
        while(undo.CheckLesson()){}  // ↳ Der Lernweg geht mit den bestellten Beeten weiter.
        Check(undo.Lesson?.Topic=="sow"&&undo.F.Tiles.Count<Valley.StarterBeds&&undo.BedsLaid>=Valley.StarterBeds,"Bestellte Beete führen zur Aussaat · "+undo.Lesson?.Topic);  // ↳ Ausgangslage wie im Spiel nach „Beete anlegen“.
        decimal kept=undo.F.Money;  // ↳ Kasse vor dem Abbruch.
        undo.Cancel();  // ↳ „Stopp“ streicht die bestellten Beete.
        Check(undo.CheckLesson()&&undo.Lesson?.Topic=="garden"&&!undo.CheckLesson()&&undo.HelpState.Steps["grow"]==0&&undo.F.Money==kept&&undo.NextStep().Tool=="hoe",  // ↳ Ein Schritt zurück, dann Ruhe.
            "Abgebrochene Beete führen den Lernweg zurück · "+undo.Lesson?.Topic);  // ↳ Band, Zeile und Zeiger verlangen wieder Beete.
        undo=Reload(undo);  // ↳ Der zurückgesetzte Schritt übersteht Speichern und Laden.
        Check(undo.Lesson?.Topic=="garden"&&!undo.CheckLesson(),"Zurückgesetzter Lernweg nach dem Laden");  // ↳ Prüft den geladenen Stand.
        for(int i=0;i<4&&undo.NextStep().Tool=="hoe";i++)Follow(undo,undo.NextStep(),false);  // ↳ Bestellt die Beete erneut.
        while(undo.CheckLesson()){}  // ↳ Der Lernweg geht wieder weiter.
        Check(undo.Lesson?.Topic=="sow","Neu bestellte Beete führen wieder zur Aussaat");  // ↳ Kein Schritt bleibt hängen.
        // Wer den Beetschritt bewusst übersprungen hat, bekommt ihn nicht zurück.
        var skip=Farm();  // ↳ Zweiter Hof bis zum ersten Verkauf.
        while(!skip.HasSold)Follow(skip,skip.NextStep());  // ↳ Folgt der Zeile bis zum ersten Erlös.
        skip.StudyCourse("grow");  // ↳ Startet den zweiten Lernweg.
        Check(skip.SkipLesson()&&!skip.CheckLesson()&&skip.Lesson?.Topic=="sow"&&skip.BedsLaid<Valley.StarterBeds,"Übersprungener Beetschritt kommt zurück");  // ↳ Überspringen bleibt eine Entscheidung des Spielers.
    }  // ↳ Ende von Course

    // Wer nur der Auskunft folgt, verkauft auf jedem Hof, auch bei Regen und trockenen Tagen.
    // Danach führt dieselbe Auskunft durch den Hofaufbau, ohne dass das Geld ausgeht.
    static (int days,int steps,int turn,int settled,int clicks,decimal money) Journey(uint seed,bool male){  // ↳ Definiert Journey mit Rückgabetyp (int days,int steps,int turn,int settled…
        var v=Farm(seed,male);  // ↳ Initialisiert v mit Farm(seed,male)
        int steps=0;  // ↳ Initialisiert steps mit 0
        while(!v.HasSold){  // ↳ Wiederholt den Block, solange !v.HasSold
            Check(++steps<=60&&v.F.Day<=12,$"Hof {seed} findet keinen Verkauf · Tag {v.F.Day} · {v.NextStep().Stage}");  // ↳ Prüft ++steps<=60&&v.F.Day<=12
            Follow(v,v.NextStep());  // ↳ Ruft Follow auf
        }  // ↳ Ende von while-Schleife
        Check(v.F.Money>32&&v.F.Stats["sold"]>0,$"Hof {seed} ohne Erlös");  // ↳ Prüft v.F.Money>32&&v.F.Stats["sold"…
        int sold=v.F.Day,clicks=0;  // ↳ Legt sold, clicks vom Typ int an
        decimal low=v.F.Money;  // ↳ Initialisiert low mit v.F.Money
        while(!v.Established){  // ↳ Wiederholt den Block, solange !v.Established
            Check(++clicks<=120&&v.F.Day<=sold+10,$"Hof {seed} bleibt im Hofaufbau stecken · Tag {v.F.Day} · {v.NextStep().Stage}");  // ↳ Prüft ++clicks<=120&&v.F.Day<=sold+10
            Follow(v,v.NextStep(),false);  // ↳ Ruft Follow auf
            low=Math.Min(low,v.F.Money);  // ↳ Setzt low auf den kleineren Wert aus (low,v.F.Money)
        }  // ↳ Ende von while-Schleife
        Check(low>=0&&v.F.Money>32&&v.F.Tiles.Count>=Valley.StarterBeds&&v.HasBought,$"Hof {seed} ohne Ausbau · {v.F.Money}");  // ↳ Prüft low>=0&&v.F.Money>32&&v.F.Tiles…
        return (sold,steps,Valley.VillageTurn(seed),v.F.Day,clicks,v.F.Money);  // ↳ Liefert (sold,steps,Valley.VillageTurn(seed),v.F…
    }  // ↳ Ende von Journey

    public static void Run(){  // ↳ Definiert die Aktion Run
        Stages();  // ↳ Ruft Stages auf
        // Ein Hof mit Regen am Tag des Ausbaus und einer, auf dem alle drei Beete gegossen werden.
        var watering=new uint[]{263,1}.Select(Growth).ToArray();  // ↳ Initialisiert watering mit ein Array aus new uint[]{263,1}.Select(Growth)
        Check(watering.Any(w=>w.Contains("2 Beete brauchen Wasser")&&w.Count(t=>t=="Radieschen braucht Wasser")>=2),"Kein Hof prüft das Gießen mehrerer Beete");  // ↳ Prüft „Kein Hof prüft das Gießen mehrerer Beete“
        Course();  // ↳ Ruft Course auf
        Crew();  // ↳ Ruft Crew auf
        var day=Routine();  // ↳ Initialisiert day mit Routine()
        // Alle vier Lagen des Dorfs, beide Figuren, kleine und große Startwerte.
        uint[] seeds=[1,3,6,7,12,77,263,2025,9331,182971,2357189,4294967295];  // ↳ Initialisiert seeds mit [1,3,6,7,12,77,263,2025,9331,182971…
        var runs=seeds.SelectMany(seed=>new[]{Journey(seed,false),Journey(seed,true)}).ToArray();  // ↳ Initialisiert runs mit ein Array aus seeds.SelectMany(seed=>new[]{Journey(seed…
        Check(runs.Select(r=>r.turn).Distinct().Count()==4,"Nicht alle Dorflagen geprüft");  // ↳ Prüft „Nicht alle Dorflagen geprüft“
        Console.WriteLine($"OK ERSTER VERKAUF · {runs.Length} Höfe in allen vier Dorflagen folgen nur dem nächsten Schritt · Erlös spätestens an Tag {runs.Max(r=>r.days)} nach höchstens {runs.Max(r=>r.steps)} Handgriffen · "+  // ↳ Gibt $"OK ERSTER VERKAUF · {runs… aus
            "Lernweg ohne Eingriff, alter Erlös zählt nicht, Ablehnungen nennen den Weg, erledigte Karten entfallen, eigene Rückmeldungen gelten als gelesen");  // ↳ Ergänzt die Argumente von Console.WriteLine
        Console.WriteLine($"OK HOFAUFBAU · {runs.Length} Höfe erreichen nach dem ersten Verkauf drei Beete, einen abgeholten Einkauf und vier verkaufte Stück · spätestens an Tag {runs.Max(r=>r.settled)} nach höchstens {runs.Max(r=>r.clicks)} weiteren Handgriffen · "+  // ↳ Gibt $"OK HOFAUFBAU · {runs.Length}… aus
            $"Kasse am Ziel {Euro.Show(runs.Min(r=>r.money))} bis {Euro.Show(runs.Max(r=>r.money))} · mehrere Beete nacheinander vormerken, Einkauf nur durch eigenen Befehl, Kaufmenge nach Regal und Kasse, Abholung auch durch Mira, Ernte in der Hand von Angestellten, Speichern und Laden, zweiter Lernweg geht mit den bestellten Beeten zur Aussaat, nach „Stopp“ zurück zu den Beeten, übersprungen bleibt übersprungen, zwölf Verkäufe ohne Ausbau, "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            "nach dem Hofaufbau bleibt der Hof mit einem abgebauten Beet, vereinten Teilflächen und neuem Einkauf laufend, auch nach dem Laden, vorher führt der Abbau zum Beetschritt, verfälschte Tage abgelehnt");  // ↳ Abbau unter zwölf Verkäufen (BP-136.09).
        Console.WriteLine($"OK HOFALLTAG · Auf dem laufenden Hof nennt dieselbe Auskunft, was heute ansteht · {day.cases} Lagen ab Tag {day.days} · "+  // ↳ Gibt $"OK HOFALLTAG · Auf dem… aus
            "Ernte, Verkauf vor dem Verderb und bei vollem Lager, Gießen, Stall mit Futterkauf und Eiern im Nest, Unkraut, Aussaat, Saatgeschenk, Saatkauf und Abholung, Ware ohne Eile, Rate ohne Deckung, Nachtruhe · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            "Apfelbaum mit trockenen Wurzeln, reifen Äpfeln samt Frist und fehlendem Lagerplatz · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $"70 Tage nur nach der Auskunft durch alle vier Jahreszeiten: {day.strides} Schritte, Kasse {Euro.Show(day.opening)} → {Euro.Show(day.closing)} · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            "eigene Arbeit, Miras Wege, Angestellte im Dienst und die Regenstation halten die Auskunft nicht auf · sie verändert den Spielstand nicht und gilt nach dem Laden unverändert");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Run
}  // ↳ Ende von StartTests
