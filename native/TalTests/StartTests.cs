using Bloom;
using Tal;

// Der Weg vom leeren Hof zum ersten Verkauf: Die Auskunft über den nächsten Schritt
// muss auf jedem Hof bis zum Erlös führen und darf selbst nichts verändern.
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
    static void Follow(Valley v,StartStep step){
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
                if(step.Stage==StartStage.SeedShop){Accept(v.Game.Gift());return;}
                var lot=v.S.Lots.First(l=>v.Uncommitted(l)>0);
                Accept(v.Ship(v.Offer(v.Market.Id,lot.K,lot.Q,lot.N) ?? throw new Exception("Erster Verkauf · kein Angebot am Dorfmarkt")));break;
            default:Check(step.Waiting&&v.Busy,"Warten ohne laufende Arbeit · "+step.Stage);break;
        }
        Work(v);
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
        Check(v.Order("harvest",p) is {Ok:false} bare&&bare.Message.Contains("„Saatgut“")&&
            v.Order("water",p) is {Ok:false} idle&&idle.Message.Contains("Aussaat"),"Leeres Beet erklärt die Reihenfolge");
        Accept(v.Order("sow",p,"radish"));
        Check(v.NextStep().Stage==StartStage.SowWork,"Aussaat läuft");
        Work(v);
        Check(v.NextStep() is {Stage:StartStage.Water,Tool:"water"}&&
            v.Order("harvest",p) is {Ok:false} early&&early.Message.Contains("mindestens 2 Nächte"),"Durstige Saat und Wartezeit");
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
        Check(v.HasSold&&v.F.Money>32&&v.NextStep().Stage==StartStage.Seed,"Erlös und nächste Runde");
        // Rückmeldungen eigener Handgriffe bleiben im Verlauf, zählen aber nicht als ungelesen.
        var log=Farm();
        Check(log.AddNotice("4 m² Garten geplant",BulletinKind.Farm,read:true)&&log.Notices[0].Read&&
            !log.AddNotice("4 m² Garten geplant",BulletinKind.Farm,read:true)&&log.Notices[0] is {Count:2,Read:true}&&
            log.AddNotice("Brunnen prüfen",BulletinKind.Supply,0,"water")&&!log.Notices[0].Read&&log.Notices.Count(n=>!n.Read)==1,"Eigene Rückmeldung zählt als ungelesen");
        var mute=ValleyStore.Encode(log);
        Check(log.AddNotice("Hier gibt es noch kein Beet.",BulletinKind.Warning,read:true)&&log.Notices[0].Read&&ValleyStore.Encode(log).SequenceEqual(mute),"Abgelehnter Klick verändert den Spielstand");
        // Ohne Saat und ohne Kultur führt der Weg in den Handel.
        foreach(string key in v.F.Seeds.Keys.ToList())v.F.Seeds[key]=0;
        Check(v.NextStep() is {Stage:StartStage.SeedShop,Tool:"shop"},"Saatgut fehlt");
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
    }

    // Wer nur der Auskunft folgt, verkauft auf jedem Hof, auch bei Regen und trockenen Tagen.
    static (int days,int steps,int turn) Journey(uint seed,bool male){
        var v=Farm(seed,male);
        int steps=0;
        while(!v.HasSold){
            Check(++steps<=60&&v.F.Day<=12,$"Hof {seed} findet keinen Verkauf · Tag {v.F.Day} · {v.NextStep().Stage}");
            Follow(v,v.NextStep());
        }
        Check(v.F.Money>32&&v.F.Stats["sold"]>0,$"Hof {seed} ohne Erlös");
        return (v.F.Day,steps,Valley.VillageTurn(seed));
    }

    public static void Run(){
        Stages();
        Course();
        // Alle vier Lagen des Dorfs, beide Figuren, kleine und große Startwerte.
        uint[] seeds=[1,3,6,7,12,77,263,2025,9331,182971,2357189,4294967295];
        var runs=seeds.SelectMany(seed=>new[]{Journey(seed,false),Journey(seed,true)}).ToArray();
        Check(runs.Select(r=>r.turn).Distinct().Count()==4,"Nicht alle Dorflagen geprüft");
        Console.WriteLine($"OK ERSTER VERKAUF · {runs.Length} Höfe in allen vier Dorflagen folgen nur dem nächsten Schritt · Erlös spätestens an Tag {runs.Max(r=>r.days)} nach höchstens {runs.Max(r=>r.steps)} Handgriffen · "+
            "Lernweg ohne Eingriff, alter Erlös zählt nicht, Ablehnungen nennen den Weg, erledigte Karten entfallen, eigene Rückmeldungen gelten als gelesen");
    }
}
