using Bloom;
using Tal;
using static IntelligenceTests;

// Kernel checks for the eight Bloom Intelligence modules. A model here is the in-process
// echo. The real local model runs in RealModelTests with the same scenarios.
internal static class WorldDecisionTests
{
    internal static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    internal static void Drain(Valley v){
        for(int i=0;i<16000&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.05);
        Require(!v.Busy&&v.Player.Next==null,"Auftrag beendet");
    }
    static void Reject(Valley v,string what){
        try{ValleyStore.Encode(v);}catch(InvalidDataException){return;}
        throw new Exception("Bloom Intelligence · beschädigter Zustand akzeptiert · "+what);
    }
    internal static void Stock(Valley v,string key,int units,int days=0){
        // One unit per lot stays below every crop's harvest size. Ware with days left was
        // harvested earlier, so that the lot stays a valid one in a save.
        int life=Valley.ShelfLife(key),made=days>0?v.F.Day-(life-days):v.F.Day;
        Require(made>=1,"Charge älter als der Hof");
        v.F.Bag[key][1]+=units;
        for(int n=0;n<units;n++)v.S.Lots.Add(new(v.F.Next++,key,1,1,made,made+life-1));
    }
    // A yard on its third day with berries that expire today.
    internal static Valley Expiring(){
        var v=Yard();
        Require(v.Finish().Ok&&v.Finish().Ok,"Zwei Tage später");
        Stock(v,"berry",2,1);
        return v;
    }
    internal static Valley Garden(){
        var v=Valley.Create(263);
        foreach(int x in new[]{0,2,4})Require(v.Order("hoe",new(x,0)).Ok,"Fläche");
        Drain(v);
        foreach(var bed in v.F.Tiles)Require(v.Order("sow",v.By(bed.Id)!.At,"radish").Ok,"Aussaat");
        Drain(v);
        int n=3;
        foreach(var t in v.F.Tiles){t.Soil.Moisture=n;n+=10;}
        return v;
    }
    static readonly MachineLoad Free=new(.11,4096,512,.1);
    static readonly ModelEndpoint Device=new(true);

    public static async Task Run(){
        await Economy();
        await World();
        Logistics();
        Atmosphere();
        await Social();
        Botany();
        Advisor();
        Memory();
        Trail();
        await Protocol();
    }

    static async Task Economy(){
        var plain=Valley.Create(263);
        var before=ValleyStore.Encode(plain);
        Require(plain.Brain.Prepare(new("economy.demand",0))!.Available&&before.SequenceEqual(ValleyStore.Encode(plain)),"Vorschau bucht nichts");
        Require(plain.Finish().Ok&&plain.S.Intelligence==null&&plain.DemandToday==null,"Ohne Freigabe keine Tagesnachfrage");
        var v=Valley.Create(263);v.F.Money=200;
        Require(v.Build("stand",new(0,5)).Ok,"Stand");
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;
        var preview=v.Brain.Prepare(new("economy.demand",0))!;
        Require(preview.Available&&preview.State.Options.Count>=2&&!v.Brain.Commit(preview,preview.Selected).Ok,"Klassisch nur Vorschau");
        Require(!v.Brain.Prepare(new("economy.demand",3))!.Available,"Kein Zugriff für Haushalte");
        v.ConfigureMind("economy",new(Assistance.Autonomous));
        Require(v.Finish().Ok&&v.DemandToday is {Final:false},"Tagesnachfrage am Morgen");
        string item=v.DemandToday!.Item;
        Stock(v,item,4);
        // The same morning without a focus is the control.
        var control=Reload(v);control.S.Intelligence!.Demand=null;
        var with=v.Bids(stand,item,1,1,0);var without=control.Bids(stand,item,1,1,0);
        decimal market=v.Game.Value(item,1,1);
        Require(with.Count==4&&with.Zip(without.OrderBy(b=>with.ToList().FindIndex(x=>x.Person==b.Person))).All(p=>p.First.Limit>=p.Second.Limit)&&
            with.Sum(b=>b.Limit)>without.Sum(b=>b.Limit),"Gebote steigen");
        Require(with.All(b=>b.Limit<=Euro.Round(market*(v.Favorite(b.Person,item)?145:124)/100)),"Standgrenze gehalten");
        var buyer=with.First(b=>b.Accepts);
        var offer=v.PersonalOffer(stand,item,1,1,false,buyer.Limit,buyer.Person)!;
        var cash=v.F.Money;
        Require(v.Ship(offer).Ok,"Verkauf zum Tagesgebot");
        v.Advance(.2);v=Reload(v);Drain(v);
        Require(v.F.Money==cash+buyer.Limit&&v.Pantry(buyer.Person)==1,"Zusage übersteht das Laden");
        // A model may revise once. The echo picks the last alternative: no particular demand.
        var echo=new ReasoningTests.Echo();var service=new MindService(echo);
        var ask=v.Brain.NextDaily()!;
        Require(ask.Spec.Id=="economy.demand"&&ask.State.Settled&&ask.Selected==item,"Rückfrage zum Tagesentscheid");
        v.Advance(3);
        var answer=await v.Brain.AskLocal(ask,Device,Free,service:service);
        Require(answer.Kind==ReplyKind.Local&&echo.Last.Contains("economy.demand")&&!echo.Last.Contains(v.S.People[2].Name),"Modellkontext");
        v.Advance(2);
        Require(v.Brain.Revise(ask,answer).Ok&&v.DemandToday==null&&v.S.Intelligence!.Demand is {Final:true,Item:DemandFocus.None},"Revision im laufenden Tag");
        Require(v.Brain.Trail[^1] is {Action:DemandPulse.Key,Source:ReplyKind.Local,Changed:false} line&&DecisionNames.Source(line)=="Lokales Modell"&&
            DecisionNames.Title(line.Action)=="Tagesnachfrage","Protokoll nennt das Modell");
        Require(!v.Brain.Revise(ask,answer).Ok&&v.Brain.NextDaily()==null&&!v.Brain.Prepare(new("economy.demand",0))!.Available,"Nur eine Revision");
        v=Reload(v);
        Require(v.S.Intelligence!.Demand is {Final:true},"Entscheid gespeichert");
        Require(v.Finish().Ok&&v.DemandToday is {Final:false,Day:3},"Neuer Tag, neuer Entscheid");
        // Model switched off or overloaded: the native decision stays.
        var quiet=v.Brain.NextDaily()!;
        var off=await v.Brain.AskLocal(quiet,Device with{Enabled=false},Free,service:service);
        string kept=v.DemandToday!.Item;
        Require(off.Kind==ReplyKind.Inactive&&v.Brain.Revise(quiet,off).Ok&&v.DemandToday is {Final:false} same&&same.Item==kept,"Abgeschaltetes Modell");
        var busy=await v.Brain.AskLocal(quiet,Device,Free with{Cpu=.99},service:service);
        Require(busy.Kind==ReplyKind.Budget&&v.DemandToday!.Item==kept,"Überlast");
        var broken=Reload(v);broken.S.Intelligence!.Demand=broken.S.Intelligence.Demand! with{Day=1};Reject(broken,"Nachfrage von gestern");
        broken=Reload(v);broken.S.Intelligence!.Demand=broken.S.Intelligence.Demand! with{Item="gold"};Reject(broken,"Nachfrage nach unbekannter Ware");
        v.ConfigureMind("economy",new(Assistance.Off));
        Require(v.DemandToday==null&&v.Finish().Ok&&v.S.Intelligence!.Demand==null,"Abschaltung");
        Console.WriteLine($"OK TAGESNACHFRAGE · {Valley.Content.Goods[item].Name} · Gebote {without.Sum(b=>b.Limit):0.00} → {with.Sum(b=>b.Limit):0.00} € · Standgrenze, Verkauf nach Laden, eine Modellrevision im laufenden Tag, Rückfall, Abschaltung und 2 defekte Zustände");
    }

    static async Task World(){
        var v=Valley.Create(263);var control=Valley.Create(263);
        v.ConfigureMind("world",new(Assistance.Autonomous));
        // The control keeps an empty book, so both worlds run the same code path at dawn.
        control.ConfigureMind("world",new(Assistance.Analysis));
        var preview=control.Brain.Prepare(new("world.season",0))!;
        Require(preview.Available&&!control.Brain.Commit(preview,preview.Selected).Ok&&control.Neighbours.Count==0,"Analyse nur Vorschau");
        Require(!v.Brain.Prepare(new("world.season",4))!.Available,"Kein Zugriff für Haushalte");
        int deliveries=0,lower=0;long units=0;
        string story="";
        for(int day=0;day<24;day++){
            Require(v.Finish().Ok&&control.Finish().Ok,"Tageswechsel");
            Require(v.F.Weather==control.F.Weather&&v.F.Forecast==control.F.Forecast&&v.F.World.Seed==control.F.World.Seed&&
                v.F.World.Draws==control.F.World.Draws,"Wetter und Anfragen unverändert");
            foreach(var farm in v.Neighbours.Where(f=>f.LastDay==v.F.Day)){
                deliveries++;units+=v.F.Market[farm.Last].Supply-control.F.Market[farm.Last].Supply;
                if(v.Game.Price(farm.Last)<control.Game.Price(farm.Last))lower++;
                if(story=="")story=$"{Valley.EstateName(farm.Id)} · {Valley.Content.Goods[farm.Last].Name} {control.Game.Price(farm.Last):0.00} → {v.Game.Price(farm.Last):0.00} €";
            }
            if(day==5)v=Reload(v);
        }
        Require(v.Neighbours.Count==3&&deliveries>=3&&lower>=1&&units>0&&v.Neighbours.Sum(f=>f.Units)>=units&&
            v.Neighbours.Sum(f=>f.Deliveries)==deliveries&&control.Neighbours.Count==0,"Lieferungen wirken auf den Regionalmarkt");
        Require(v.Notices.Any(n=>n.Kind==BulletinKind.Market&&n.Text.Contains("liefert")),"Ankündigung im Talboten");
        // Model revision of this morning's plan: the echo takes the last alternative, a fallow day.
        var echo=new ReasoningTests.Echo();var service=new MindService(echo);
        BloomTicket? ask=null;
        for(int day=0;day<12&&ask==null;day++){Require(v.Finish().Ok,"Weiter");ask=v.Brain.NextDaily();}
        Require(ask is {State.Settled:true}&&ask.Spec.Id=="world.season","Rückfrage zum Anbau");
        var planner=v.Planner!;
        var answer=await v.Brain.AskLocal(ask!,Device,Free,service:service);
        Require(answer.Kind==ReplyKind.Local&&v.Brain.Revise(ask!,answer).Ok&&planner.Plan==null&&planner.Rest==v.F.Day,"Brache nach Modellwahl");
        // The kernel bounds the rest: nothing more today, and tomorrow the farm has to grow whatever a model says.
        int rested=planner.Id;
        Require(v.Planner!=planner&&!v.PlanNeighbour(planner,"carrot").Ok,"Ruhetag gilt für den ganzen Tag");
        v=Reload(v);
        Require(v.Neighbours[rested].Rest==v.F.Day&&v.Neighbours[rested].Rested&&v.Brain.NextDaily()==null,"Ruhetag überlebt das Laden");
        // Farms take turns. When the rested one decides again, resting is no longer on offer.
        for(int day=0;day<6&&v.Planner?.Id!=rested;day++)Require(v.Finish().Ok,"Reihum");
        planner=v.Neighbours[rested];
        Require(planner.Plan is {Final:false} sown&&sown.Sown==v.F.Day&&v.Planner==planner,"Nach dem Ruhetag wird angebaut");
        ask=v.Brain.NextDaily();
        Require(ask is {State.Settled:true}&&ask.State.Options.All(o=>o.Id!=NeighbourSeason.Fallow)&&!v.Brain.Validate(ask,NeighbourSeason.Fallow,false).Ok&&
            !v.PlanNeighbour(planner,NeighbourSeason.Fallow).Ok,"Kein zweiter Ruhetag vor der nächsten Lieferung");
        answer=await v.Brain.AskLocal(ask!,Device,Free,service:service);
        Require(answer.Kind==ReplyKind.Local&&v.Brain.Revise(ask!,answer).Ok&&planner.Plan is {Final:true} grown&&grown.Crop==answer.Choice,"Modell wählt nur noch unter Kulturen");
        var broken=Reload(v);broken.S.Intelligence!.Farms![rested].Rest=v.F.Day+1;Reject(broken,"Ruhetag in der Zukunft");
        broken=Reload(v);broken.S.Intelligence!.Farms![rested].Rest=v.F.Day;Reject(broken,"Anbau am Ruhetag");
        broken=Reload(v);broken.S.Intelligence!.Farms![0].Units+=99;Reject(broken,"Liefermenge");
        broken=Reload(v);broken.S.Intelligence!.Farms!.RemoveAt(2);Reject(broken,"Fehlender Betrieb");
        v.ConfigureMind("world",new(Assistance.Classic));
        long total=v.Neighbours.Sum(f=>f.Units);
        for(int day=0;day<8;day++)Require(v.Finish().Ok,"Ruhe");
        Require(v.Neighbours.Sum(f=>f.Units)==total,"Klassisch ruhen die Betriebe");
        Console.WriteLine($"OK NACHBARBETRIEBE · {deliveries} Lieferungen in 24 Tagen · {story} · Wetter und Anfragen unverändert, Laden, Ankündigung, Modellrevision, höchstens ein Ruhetag je Lieferung, Ruhe und 4 defekte Zustände");
    }

    internal static Valley Yard(){
        var v=Valley.Create(263);v.F.Money=200;
        Require(v.Build("stand",new(0,5)).Ok,"Stand");
        Stock(v,"apple",3);Stock(v,"radish",3);
        return v;
    }
    static void Logistics(){
        var v=Yard();
        var before=ValleyStore.Encode(v);
        var t=v.Brain.Prepare(new(DispatchPlanner.Key,0))!;
        Require(t.Available&&t.State.Options.Count>=2&&before.SequenceEqual(ValleyStore.Encode(v)),"Tourenvergleich ohne Buchung");
        Require(!v.Brain.Prepare(new(DispatchPlanner.Key,2))!.Available&&!v.Brain.Prepare(new(DispatchPlanner.Key,0,Helper:true))!.Available,"Fremdzugriff und fehlende Schicht");
        Require(t.Selected=="revenue"&&!v.Brain.Choose(t,"teleport").Ok&&v.Brain.Choose(t,"deadline").Ok&&t.Selected=="deadline","Eigene Wahl");
        var cash=v.F.Money;int stock=v.Stock;
        decimal quoted=t.Pick!.Total;
        Require(v.Brain.Commit(t,t.Selected).Ok&&v.Busy&&!v.Brain.Commit(t,t.Selected).Ok,"Tour genau einmal");
        Require(v.Brain.Trail[^1] is {Action:DispatchPlanner.Key,Native:"revenue",Choice:"deadline",Source:ReplyKind.Native,Changed:true} own&&
            DecisionNames.Source(own)=="Eigene Wahl"&&DecisionNames.Kind(own.Action,own.Choice)=="Schnellste Rückkehr","Protokoll nennt die eigene Wahl");
        v.Advance(.3);v=Reload(v);Drain(v);
        Require(v.F.Money==cash+quoted&&v.Stock<stock&&v.Habit(DispatchPlanner.Key) is {Changed:1,Followed:0},"Erlös nach Laden und Gewohnheit");
        // Abort: the load returns, nothing is paid.
        var w=Yard();
        t=w.Brain.Prepare(new(DispatchPlanner.Key,0))!;
        cash=w.F.Money;
        Require(w.Brain.Commit(t,t.Selected).Ok,"Start");
        w.Advance(.2);w.Cancel();Drain(w);
        Require(w.F.Money==cash&&w.Stock==6,"Abbruch ohne Erlös");
        // Ware that expires today comes first, whatever the habit says.
        var due=Expiring();
        for(int n=0;n<3;n++)due.RememberChoice(DispatchPlanner.Key,"deadline",false);
        t=due.Brain.Prepare(new(DispatchPlanner.Key,0))!;
        Require(t.Selected=="expiry"&&t.State.Condition.Contains("Gewohnt")&&Reload(due).Stock==due.Stock,"Ablaufende Ware zuerst");
        var calm=Yard();
        for(int n=0;n<3;n++)calm.RememberChoice(DispatchPlanner.Key,"deadline",false);
        t=calm.Brain.Prepare(new(DispatchPlanner.Key,0))!;
        Require(t.Selected=="deadline"&&t.State.Condition.Contains("Gewohnt · Schnellste Rückkehr (3 von 3)"),"Gewohnheit bestimmt den Vorschlag");
        calm.ConfigureMind("logistics",new(Assistance.Analysis));
        t=calm.Brain.Prepare(new(DispatchPlanner.Key,0))!;
        Require(t.Available&&!calm.Brain.Commit(t,t.Selected).Ok,"Analyse ohne Auftrag");
        calm.ConfigureMind("logistics",new(Assistance.Off));
        Require(!calm.Brain.Prepare(new(DispatchPlanner.Key,0))!.Available&&calm.CompareSales(new(0,Valley.Village,6)).Options.Count>0,"Aus lässt den Verkaufsweg unberührt");
        Console.WriteLine($"OK VERKAUFSTOUR · {t.State.Options.Count} Wege · eigene Wahl, Reservierung, Laden, {Euro.Show(quoted,true)} wie zugesagt, Abbruch, Ablaufware, Gewohnheit, Analyse und Abschaltung");
    }

    static void Atmosphere(){
        var v=Garden();
        var before=ValleyStore.Encode(v);
        var view=v.Outlook();
        var t=v.Brain.Prepare(new(SiteOutlook.Key,0))!;
        Require(view.Count==3&&view.All(b=>b.Stalls)&&t.Available&&t.Selected=="water"&&before.SequenceEqual(ValleyStore.Encode(v)),"Prognose ohne Änderung");
        Require(!v.Brain.Prepare(new(SiteOutlook.Key,3))!.Available,"Hofwissen geschützt");
        // The forecast must equal the night: once untouched, once after the proposed round.
        var idle=Reload(v);
        var expected=idle.Outlook().ToDictionary(b=>b.Id,b=>b.Dawn);
        Require(idle.Finish().Ok&&idle.F.Tiles.All(bed=>idle.Game.ExactMoisture(bed)==expected[bed.Id]),"Prognose ohne Pflege trifft ein");
        Require(v.Brain.Commit(t,t.Selected).Ok&&!v.Brain.Commit(t,t.Selected).Ok,"Vorsorge genau einmal");
        v=Reload(v);Drain(v);
        view=v.Outlook();
        Require(view.All(b=>!b.Stalls)&&v.Habit(SiteOutlook.Key) is {Followed:1},"Runde gegossen");
        expected=view.ToDictionary(b=>b.Id,b=>b.Dawn);
        string weather=v.F.Forecast;
        Require(v.Finish().Ok&&v.F.Weather==weather&&v.F.Tiles.All(bed=>v.Game.ExactMoisture(bed)==expected[bed.Id]),"Prognose nach Pflege trifft ein");
        var next=v.Brain.Prepare(new(SiteOutlook.Key,0))!;
        string quiet=next.Selected;
        Require(next.Available&&v.Brain.Choose(next,"calm").Ok&&v.Brain.Commit(next,"calm").Ok&&!v.Busy,"Keine Vorsorge bucht nichts");
        v.ConfigureMind("climate",new(Assistance.Off));
        Require(!v.Brain.Prepare(new(SiteOutlook.Key,0))!.Available&&v.PlanMorning(v.MorningSettings).Block=="","Aus lässt die Morgenrunde unberührt");
        Console.WriteLine($"OK BEETPROGNOSE · 3 Beete · Nachtwert vor und nach der Pflege exakt getroffen · morgen {Valley.Content.Weather[weather]} · Vorsorge einmalig, Laden, am Folgetag „{SiteOutlook.Name(quiet)}“, eigene Wahl und Abschaltung");
    }

    static async Task Social(){
        var (v,a)=Context();
        Require(!v.Brain.Prepare(new(Reconciliation.Key,a.Actor))!.Available&&v.BondWith(a.Actor)==null,"Ohne Vorgeschichte kein Gespräch");
        var deal=v.Brain.Prepare(a)!;
        Require(v.Brain.Commit(deal,deal.Selected).Ok,"Zusage");
        v.Advance(.2);v.Cancel();Drain(v);
        Require(v.BondWith(a.Actor) is {Strained:true,Confidence:-2,Mood:"Angespannt"},"Abbruch belastet");
        int other=a.Actor==2?3:2;
        Require(!v.Brain.Prepare(new(Reconciliation.Key,other))!.Available&&!v.Brain.Prepare(new(Reconciliation.Key,0))!.Available,"Fremde Erinnerung bleibt verborgen");
        var before=ValleyStore.Encode(v);
        var talk=v.Brain.Prepare(new(Reconciliation.Key,a.Actor))!;
        Require(talk.Available&&talk.Selected=="prove"&&talk.State.Options.All(o=>o.Id!="forgive")&&!v.Brain.Choose(talk,"later").Ok&&
            before.SequenceEqual(ValleyStore.Encode(v)),"Ohne Lieferung kein Verzeihen, Haushalt entscheidet");
        var cash=v.F.Money;int stock=v.Stock;
        Require(v.Brain.Commit(talk,talk.Selected).Ok&&!v.Brain.Commit(talk,talk.Selected).Ok&&v.F.Money==cash&&v.Stock==stock,"Gespräch ohne Buchung");
        Require(v.BondWith(a.Actor) is {Promise:true}&&!v.Brain.Prepare(new(Reconciliation.Key,a.Actor))!.Available,"Beweis offen");
        v=Reload(v);
        deal=v.Brain.Prepare(a)!;
        Require(v.Brain.Commit(deal,deal.Selected).Ok,"Verlässliche Lieferung");
        Drain(v);
        Require(v.Experience(a.Actor) is {Sales:1,Interrupted:1,Goodwill:2,Promise:false,Confidence:1}&&v.BondWith(a.Actor) is {Strained:false},"Vertrauen wiederhergestellt");
        // A second break after the mended relation: the household may forgive, the model decides to wait.
        deal=v.Brain.Prepare(a)!;
        Require(v.Brain.Commit(deal,deal.Selected).Ok,"Zweite Zusage");
        v.Advance(.2);v.Cancel();Drain(v);
        Require(v.Finish().Ok,"Neuer Tag");
        v.ConfigureMind("relations",new(Assistance.Decision));
        talk=v.Brain.Prepare(new(Reconciliation.Key,a.Actor))!;
        Require(talk.Available&&talk.Selected=="prove"&&talk.State.Options.Count==3&&talk.State.Options[0].Id=="forgive","Verzeihen möglich, Kern rät zum Beweis");
        var echo=new ReasoningTests.Echo();
        var answer=await v.Brain.AskLocal(talk,Device,Free,service:new MindService(echo));
        Require(answer.Kind==ReplyKind.Local&&v.Brain.ApplyAnswer(talk,answer).Ok&&talk.Selected=="later"&&
            !echo.Last.Contains(v.S.People[a.Actor].Name)&&!echo.Last.Contains("Wallet"),"Modell spricht für den Haushalt");
        Require(v.Brain.Commit(talk,talk.Selected).Ok&&v.Experience(a.Actor) is {Goodwill:2,Promise:false} m&&m.Talked==v.F.Day,"Vertagt");
        var broken=Reload(v);broken.Experience(a.Actor)!.Goodwill=5;Reject(broken,"Wohlwollen");
        broken=Reload(v);broken.Experience(a.Actor)!.Talked=broken.F.Day+1;Reject(broken,"Gespräch in der Zukunft");
        Require(v.ForgetTalks(a.Actor).Ok&&Reload(v).BondWith(a.Actor)==null,"Vergessen löscht auch das Wohlwollen");
        Console.WriteLine("OK AUSSPRACHE · Abbruch, kein Fremdwissen, Beweis verlangt, verlässliche Lieferung zählt doppelt, Modell vertagt für den Haushalt, keine Buchung, Vergessen und 2 defekte Zustände");
    }

    static void Botany(){
        var v=Garden();
        var cases=v.PlantCases();
        var before=ValleyStore.Encode(v);
        var t=v.Brain.Prepare(new(PlantTriage.Key,0))!;
        Require(cases.Count==3&&cases[0].Tool=="water"&&t.Available&&t.Selected=="b"+cases[0].Id&&before.SequenceEqual(ValleyStore.Encode(v)),"Befunde ohne Änderung");
        Require(!v.Brain.Prepare(new(PlantTriage.Key,4))!.Available,"Hofwissen geschützt");
        var second=cases[1];
        Require(v.Brain.Choose(t,"b"+second.Id).Ok&&!v.Brain.Choose(t,"b0").Ok,"Eigene Wahl unter den Befunden");
        decimal wet=v.Game.ExactMoisture(v.F.Find(second.Id)!);
        Require(v.Brain.Commit(t,t.Selected).Ok&&!v.Brain.Commit(t,t.Selected).Ok,"Behandlung genau einmal");
        v=Reload(v);Drain(v);
        Require(v.Game.ExactMoisture(v.F.Find(second.Id)!)>wet&&v.Game.Wet(v.F.Find(second.Id)!)&&
            v.Habit(PlantTriage.Key) is {Changed:1} habit&&habit.Picks["water"]==1,"Gewähltes Beet gegossen");
        Require(v.PlantCases().All(c=>c.Id!=second.Id||c.Tool!="water"),"Befund aktualisiert");
        // While another job runs, the needed treatment is named with its obstacle and cannot start.
        var busy=Garden();
        Require(busy.Order("hoe",new(6,0)).Ok,"Laufender Auftrag");
        var held=busy.Brain.Prepare(new(PlantTriage.Key,0))!;
        var stock=ValleyStore.Encode(busy);
        Require(held.Available&&busy.PlantCases().All(c=>c.Tool=="water"&&c.Block!="")&&held.Pick!.Label.EndsWith("derzeit nicht möglich")&&
            !busy.Brain.Commit(held,held.Selected).Ok&&stock.SequenceEqual(ValleyStore.Encode(busy)),"Behandlung benannt, aber gesperrt");
        var ahead=busy.Brain.Prepare(new(SiteOutlook.Key,0))!;
        Require(ahead.Available&&ahead.Selected=="wait"&&!busy.Brain.Commit(ahead,ahead.Selected).Ok&&busy.Brain.Choose(ahead,"calm").Ok,"Vorsorge benannt, aber gesperrt");
        Drain(busy);
        held=busy.Brain.Prepare(new(PlantTriage.Key,0))!;
        Require(busy.PlantCases().All(c=>c.Block=="")&&busy.Brain.Commit(held,held.Selected).Ok,"Nach dem Auftrag wieder möglich");
        v.ConfigureMind("health",new(Assistance.Off));
        Require(!v.Brain.Prepare(new(PlantTriage.Key,0))!.Available&&v.ConsultBed(cases[0].Id)!=null,"Aus lässt den Pflanzenrat unberührt");
        Console.WriteLine($"OK PFLANZENSPRECHSTUNDE · {cases.Count} Befunde · {PlantGuidance.DamageNames(second.Causes)} · eigene Wahl, Auftrag über den Pflanzenrat, Laden, gesperrte Behandlung mit Grund, Feuchte {wet:0.#} → {v.Game.ExactMoisture(v.F.Find(second.Id)!):0.#} % und Abschaltung");
    }

    static void Advisor(){
        var v=Garden();
        var hints=v.Counsel().ToArray();
        var before=ValleyStore.Encode(v);
        var t=v.Brain.Prepare(new(SituationAdvice.Key,0))!;
        Require(hints.Length>0&&t.Available&&t.Selected==hints[0].Topic&&before.SequenceEqual(ValleyStore.Encode(v)),"Hinweise ohne Änderung");
        Require(!v.Brain.Prepare(new(SituationAdvice.Key,2))!.Available,"Nur Hofleitung");
        var cash=v.F.Money;
        Require(v.Brain.Commit(t,t.Selected).Ok&&!v.Brain.Commit(t,t.Selected).Ok&&v.F.Money==cash&&!v.Busy,"Hinweis bucht nichts");
        Require(v.Habit(SituationAdvice.Key) is {Followed:1}&&v.Brain.Trail.Count==1&&v.Brain.Trail[0].Action==SituationAdvice.Key,"Gemerkt und protokolliert");
        v.ConfigureMind("advisor",new(Assistance.Off));
        Require(!v.Brain.Prepare(new(SituationAdvice.Key,0))!.Available&&v.Counsel().Any(),"Aus lässt den Hofrat unberührt");
        Console.WriteLine($"OK HOFRAT-AUSWAHL · {t.State.Options.Count} Hinweise · {hints[0].Title} · Auswahl ohne Buchung, Gewohnheit, Protokoll und Abschaltung");
    }

    static void Memory(){
        var v=Yard();
        for(int n=0;n<2;n++){
            var t=v.Brain.Prepare(new(SituationAdvice.Key,0));
            if(t is {Available:true})v.Brain.Commit(t,t.Selected);
        }
        v.RememberChoice("logistics.dispatch","revenue",true);
        for(int n=0;n<4;n++)v.RememberChoice("logistics.dispatch","distance",false);
        var m=v.Habit("logistics.dispatch")!;
        Require(m.Total==5&&m.Preferred=="distance"&&m.Followed==1&&m.Last==v.F.Day,"Gewohnheit mit Mehrheit");
        for(int n=0;n<12;n++)v.RememberChoice("logistics.dispatch","kind"+n,false);
        Require(m.Picks.Count==8,"Höchstens acht Arten je Entscheidung");
        for(int n=0;n<40;n++)v.RememberChoice("sample.a"+n,"x",true);
        Require(v.Habits.Count==32,"Höchstens 32 Entscheidungen");
        v=Reload(v);
        Require(v.Habit("logistics.dispatch") is {Total:11,Preferred:null} kept&&kept.Picks["distance"]==4&&v.Habits.Count==32,"Gedächtnis überlebt das Laden, ohne Mehrheit keine Gewohnheit");
        var broken=Reload(v);broken.S.Intelligence!.Habits!["logistics.dispatch"].Followed+=1;Reject(broken,"Summe der Entscheidungen");
        broken=Reload(v);broken.S.Intelligence!.Habits!["Bad Key"]=new(){Picks={["x"]=1},Followed=1,Last=1};Reject(broken,"Schlüssel");
        broken=Reload(v);broken.S.Intelligence!.Habits!["logistics.dispatch"].Last=broken.F.Day+3;Reject(broken,"Zukunft");
        Require(v.ForgetHabit("logistics.dispatch").Ok&&!v.ForgetHabit("logistics.dispatch").Ok&&Reload(v).Habit("logistics.dispatch")==null,"Selektives Vergessen");
        v.ConfigureMind("memory",new(Assistance.Off));
        int count=v.S.Intelligence!.Habits!.Count;
        v.RememberChoice("logistics.dispatch","revenue",true);
        Require(v.Habits.Count==0&&v.S.Intelligence.Habits.Count==count,"Aus merkt und zeigt nichts");
        // An autonomous run is no decision of the player.
        var auto=Yard();auto.ConfigureMind("logistics",new(Assistance.Autonomous));
        var tour=auto.Brain.Prepare(new(DispatchPlanner.Key,0))!;
        Require(auto.Brain.Commit(tour,tour.Selected).Ok&&auto.Habit(DispatchPlanner.Key)==null&&auto.Brain.Trail.Count==1,"Autonom lehrt keine Gewohnheit");
        Console.WriteLine("OK ENTSCHEIDUNGSGEDÄCHTNIS · Mehrheit ab drei Entscheidungen, 8 Arten, 32 Entscheidungen, Laden, selektives Vergessen, Abschaltung, autonome Läufe ohne Lerneffekt und 3 defekte Zustände");
    }

    // The decision log travels with the farm: only its latest lines, and loading checks every one.
    static void Trail(){
        var v=Garden();
        Require(v.Brain.Trail.Count==0&&Reload(v).S.Intelligence?.Trail==null,"Ohne Entscheidung kein Protokoll im Spielstand");
        int made=0,own=0;
        for(int n=0;n<Decision.Kept+2;n++){
            var t=v.Brain.Prepare(new(SituationAdvice.Key,0))!;
            // Every third time the player picks another hint than the proposal.
            if(n%3==2&&t.State.Options.FirstOrDefault(o=>o.Id!=t.Selected) is {} other&&v.Brain.Choose(t,other.Id).Ok)own++;
            if(t.Available&&v.Brain.Commit(t,t.Selected).Ok)made++;
            v.Advance(.5);
        }
        var log=v.Brain.Trail.ToArray();
        Require(made==Decision.Kept+2&&own>0&&log.Length==Decision.Kept&&log.All(d=>d.Action==SituationAdvice.Key)&&
            log.Count(d=>d.Changed)==log.Count(d=>d.Choice!=d.Native)&&log[0].Minute<=log[^1].Minute,"Nur die letzten 24 Einträge");
        var loaded=Reload(v);
        Require(loaded.Brain.Trail.SequenceEqual(log)&&loaded.Habit(SituationAdvice.Key) is {Total:Decision.Kept+2},"Protokoll überlebt das Laden");
        string fit=Decision.Fit("Hinweis\nmit Umbruch "+new string('x',300),"advisor.next");
        Require(fit.Length==Decision.LabelLength&&fit.EndsWith('…')&&!fit.Any(char.IsControl)&&fit.StartsWith("Hinweis mit Umbruch",StringComparison.Ordinal)&&
            Decision.Fit(" \t ","water")=="water","Bezeichnung passt in eine Zeile");
        var broken=Reload(v);broken.S.Intelligence!.Trail!.Add(log[0]);Reject(broken,"Mehr als 24 Einträge");
        broken=Reload(v);broken.S.Intelligence!.Trail!.Clear();Reject(broken,"Leeres Protokoll");
        broken=Reload(v);broken.S.Intelligence!.Trail![0]=log[0] with{Day=broken.F.Day+1};Reject(broken,"Eintrag aus der Zukunft");
        broken=Reload(v);broken.S.Intelligence!.Trail![0]=log[0] with{Minute=1440};Reject(broken,"Minute");
        broken=Reload(v);broken.S.Intelligence!.Trail![0]=log[0] with{Choice="Bad Key"};Reject(broken,"Schlüssel");
        broken=Reload(v);broken.S.Intelligence!.Trail![0]=log[0] with{Label="Zeile\nzwei"};Reject(broken,"Steuerzeichen");
        broken=Reload(v);broken.S.Intelligence!.Trail![0]=log[0] with{Source=(ReplyKind)99};Reject(broken,"Quelle");
        Console.WriteLine($"OK ENTSCHEIDUNGSPROTOKOLL · {made} Entscheidungen, davon {own} eigene Wahl, die letzten {log.Length} mit dem Hof gespeichert, Laden, einzeilige Bezeichnung und 7 defekte Zustände");
    }

    // Every model-enabled decision sends a compact, anonymous context with its own task.
    static async Task Protocol(){
        var echo=new Probe();var service=new MindService(echo);
        var cases=new List<(Valley world,Intention ask)>();
        var eco=Valley.Create(263);eco.ConfigureMind("economy",new(Assistance.Autonomous));eco.Finish();
        cases.Add((eco,new("economy.demand",0)));
        var land=Valley.Create(263);land.ConfigureMind("world",new(Assistance.Autonomous));land.Finish();
        cases.Add((land,new("world.season",0)));
        cases.Add((Yard(),new(DispatchPlanner.Key,0)));
        cases.Add((Garden(),new(SiteOutlook.Key,0)));
        cases.Add((Garden(),new(PlantTriage.Key,0)));
        cases.Add((Garden(),new(SituationAdvice.Key,0)));
        var (talk,deal)=Context();
        var first=talk.Brain.Prepare(deal)!;talk.Brain.Commit(first,first.Selected);talk.Advance(.2);talk.Cancel();Drain(talk);
        cases.Add((talk,new(Reconciliation.Key,deal.Actor)));
        int largest=0;
        foreach(var (world,ask) in cases){
            string module=ActionDirectory.Standard.In(ask.Action.Split('.')[0]).First(s=>s.Id==ask.Action).Module;
            if(world.Policy(module).Mode<Assistance.Decision)world.ConfigureMind(module,new(Assistance.Decision,Tier:ModelTier.Small));
            var t=world.Brain.Prepare(ask)!;
            Require(t.Available,"Szenario "+ask.Action+" "+t.State.Block);
            var answer=await world.Brain.AskLocal(t,Device,Free,service:service);
            Require(answer.Kind==ReplyKind.Local&&echo.Brief.Length>40&&echo.Last.Length<=640&&echo.Last.Contains(ask.Action),"Kompakter Auftrag "+ask.Action+" "+answer.Kind+" "+echo.Last.Length);
            Require(world.S.People.Skip(1).All(p=>!echo.Last.Contains(p.Name))&&!echo.Last.Contains("Wallet"),"Anonymer Kontext "+ask.Action);
            Require(world.Brain.ApplyAnswer(t,answer).Ok&&t.Selected==answer.Choice,"Antwort angewendet "+ask.Action);
            largest=Math.Max(largest,System.Text.Encoding.UTF8.GetByteCount(echo.Last));
        }
        Console.WriteLine($"OK MODELLAUFTRÄGE · {cases.Count} neue Entscheidungen · eigener Auftrag je Aktion, größter Kontext {largest} Byte im kleinsten Budget, keine Namen, geprüfte Antwort");
    }
    sealed class Probe:ILocalInference
    {
        internal string Last="",Brief="";
        public Task<string> Complete(ModelQuery q,CancellationToken token){
            Last=q.Context;Brief=q.Brief;
            return Task.FromResult(System.Text.Json.JsonSerializer.Serialize(new{choice=q.Ids[0],tone="direct"}));
        }
    }
}
