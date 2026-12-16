using Tal;
using Bloom;

// Direct manipulation at objects. The catalogue may only read the simulation, a refusal
// must be the refusal of the command, and an announced effect must be the booked one.
public static class WorldActionTests
{
    static void Check(bool ok,string detail){
        if(!ok)throw new InvalidOperationException("Handgriffe · "+detail);
    }
    static void Do(Result r)=>Check(r.Ok,r.Message);
    static void Wait(Valley v){
        for(int i=0;i<4000&&(v.Busy||v.Player.Next!=null);i++)v.Advance(.1);
        Check(!v.Busy&&v.Player.Next==null,"Arbeit hängt");
    }
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static Valley Garden()=>ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Schaugarten029.bloomtal")));
    static void Stock(Valley v,string k,int n,int quality=1){
        for(int i=0;i<n;i++){
            (v.F.Free(true)>0?v.F.Bag:v.F.House)[k][quality]++;
            v.S.Lots.Add(new(v.F.Next++,k,quality,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));
        }
    }
    static int Site(Valley v,string kind)=>v.S.Sites.First(s=>s.Kind==kind&&s.Owner==0).Id;
    static WorldAction Row(Valley v,int site,string key,string seed="")=>v.ActionsAt(site,seed).Single(a=>a.Key==key);
    static double Clock(Valley v)=>v.F.Day*1440d+v.F.Minutes;
    static decimal Water(Valley v)=>v.S.Water.Can+v.S.Water.Well+v.S.Water.Reserve;

    // A counted yard for the objects the show garden lacks. Cash and berries are injected,
    // every building, animal, feed and jar goes through the commands of the game.
    static Valley Works(){
        var v=Valley.Create(263);v.F.Money=900;
        Do(v.Build("coop",new(4,1)));Do(v.Build("kitchen",new(-7,6)));Do(v.Build("terrace",new(3,-4)));
        Do(v.Build("lamp",new(-2,-2)));Do(v.Build("pump",new(-4,2)));
        Do(v.Area("hoe",new(-8,1),new(-6,1)));Wait(v);
        int coop=Site(v,"coop"),kitchen=Site(v,"kitchen");
        Do(v.Poultry(coop,"hen"));Wait(v);Do(v.Poultry(coop,"hen"));Wait(v);
        Do(v.Game.Buy("wheat",2));
        Do(v.Poultry(coop,"feed"));Wait(v);Do(v.Poultry(coop,"water"));Wait(v);
        Stock(v,"berry",2);
        Do(v.Prepare(kitchen,"jam",1));Wait(v);
        var bed=v.S.Sites.First(s=>s.Kind=="bed");
        Do(v.Order("sow",bed.At,"radish"));Wait(v);
        Do(v.Finish());Do(v.Finish());
        v.S.Body=new(50,70,60);
        return v;
    }

    public static void Run(){
        var garden=Garden();
        var yard=Works();
        var tally=Audit(garden,"Schaugarten","radish");
        var second=Audit(yard,"Werkhof","radish");
        Console.WriteLine($"OK HANDGRIFFBILANZ · {tally.Sites+second.Sites} Objekte, {tally.Actions+second.Actions} Handgriffe, {tally.Ready+second.Ready} ausgeführt · Vorschau ändert keinen Spielstand, Sperrgrund gleich Befehl, Dauer ±0,5 min, Weg ±0,5 m, Geld und Wasser exakt");
        Leads(garden,yard);
        Stroll(yard);
        Console.WriteLine("OK HANDGRIFFVORRANG · naheliegender Schritt je Objekt, ein Handgriff ersetzt den reinen Laufweg");
        Pause(yard);
        Console.WriteLine("OK PAUSENKERN · Pause am Sitzplatz mit Wetter, Abbruch, Neustart und abgelehnter Fälschung");
    }

    static (int Sites,int Actions,int Ready) Audit(Valley v,string name,string seed){
        int sites=0,actions=0,ready=0;
        var keys=new HashSet<string>();
        foreach(var group in v.S.Sites.GroupBy(s=>(s.Kind,Own:s.Owner==0))){
            foreach(var site in group.Take(group.Key.Own&&group.Key.Kind is not ("path" or "fence")?8:2)){
                var before=ValleyStore.Encode(v);
                int revision=v.Revision,signals=v.Signals;
                var jobs=v.Player.Jobs.ToArray();
                var list=v.ActionsAt(site.Id,seed);
                Check(v.Revision==revision&&v.Signals==signals&&v.Player.Jobs.SequenceEqual(jobs)&&
                    before.AsSpan().SequenceEqual(ValleyStore.Encode(v)),$"{name}: Vorschau verändert den Stand an {site.Kind} {site.Id}");
                Check(list.Count>0&&list[^1].Key=="walk"&&list.Count(a=>a.Primary)<=1&&list.Select(a=>a.Key).Distinct().Count()==list.Count,
                    $"{name}: Liste an {site.Kind} {site.Id}");
                if(site.Owner!=0)Check(list.Count==1,$"{name}: fremdes Eigentum bedienbar an {site.Kind} {site.Id}");
                sites++;
                foreach(var a in list){
                    actions++;keys.Add(a.Key);
                    Check(a.Ready?a.Reason==""&&a.Effect!="":a.Reason!=""&&a.Minutes==0,$"{name}: Zeile {a.Key} an {site.Id}");
                    if(!a.Ready){
                        var refused=v.Perform(site.Id,a.Key,seed);
                        Check(!refused.Ok&&refused.Message==a.Reason,$"{name}: Sperrgrund {a.Key} an {site.Id} · {a.Reason} / {refused.Message}");
                        continue;
                    }
                    ready++;
                    Outcome(Reload(v),site.Id,a,seed,name);
                }
                Check(before.AsSpan().SequenceEqual(ValleyStore.Encode(v)),$"{name}: Ablehnung verändert den Stand an {site.Kind} {site.Id}");
            }
        }
        Check(!v.Perform(-5,"walk").Ok&&!v.Perform(v.Home.Id,"harvest").Ok&&!v.Perform(v.Market.Id,"fill").Ok,$"{name}: unbekanntes Ziel oder fremder Handgriff");
        Console.WriteLine($"OK HANDGRIFFE {name} · {sites} Objekte · {string.Join(", ",keys.Order())}");
        return (sites,actions,ready);
    }

    // Run one announced action in a copy of the save and compare the booking with the forecast.
    static void Outcome(Valley v,int site,WorldAction told,string seed,string name){
        string at=$"{name}: {told.Key} an {v.By(site)!.Kind} {site}";
        Check(Row(v,site,told.Key,seed)==told,at+" · Vorschau nach Neustart anders");
        var bed=v.F.Find(site);var tree=v.Fruit(site);
        var flock=v.S.Flocks.Find(f=>f.Id==site);var stove=v.Stove(site);
        int units=told.Key=="harvest"?v.Game.HarvestUnits(bed!):told.Key=="pick"?tree!.Fruit:
            told.Key=="hen_collect"?flock!.Eggs.Count:told.Key=="jar"&&stove!.Ready.Count>0?1:0;
        int stock=v.Stock,seeds=seed==""?0:v.F.Seeds[seed],joy=flock?.Joy??0;
        bool linked=v.Connected(site);
        var body=v.S.Body;
        double start=Clock(v),walked=v.S.Distance;
        decimal money=v.F.Money,water=Water(v),can=v.S.Water.Can,tank=v.S.Water.Reserve;
        Do(v.Perform(site,told.Key,seed));
        Check(v.Player.Jobs.Count is 1 or 2,at+" · Auftragsliste");
        ValleyStore.Encode(v);
        var job=v.Player.Jobs[^1];
        for(int i=0;i<40000&&v.Player.Jobs.Any(j=>ReferenceEquals(j,job));i++)v.Advance(.05);
        Check(!v.Player.Jobs.Any(j=>ReferenceEquals(j,job)),at+" · hängt");
        double took=Clock(v)-start;
        Check(Math.Abs(took-told.Minutes)<=.5,at+$" · Dauer {took:0.00} statt {told.Minutes:0.00} min");
        Check(Math.Abs(v.S.Distance-walked-told.Metres)<=.5,at+$" · Weg {v.S.Distance-walked:0.00} statt {told.Metres:0.00} m");
        Check(money-v.F.Money==told.Money,at+$" · Geld {money-v.F.Money} statt {told.Money}");
        Check(water-Water(v)==told.Water,at+$" · Wasser {water-Water(v)} statt {told.Water}");
        bool right=told.Key switch{
            "harvest" or "pick" or "hen_collect" or "jar"=>units>0&&v.Stock==stock+units,
            "sow"=>bed!.Crop==seed&&v.F.Seeds[seed]<seeds,
            "water"=>v.Game.Wet(bed!),
            "weed"=>!bed!.Weed,
            "feed"=>bed!.Feed,
            "roots"=>tree!.Moisture==4||v.S.Water.Can+v.S.Water.Well==0,
            "fill"=>v.S.Water.Can>can,
            "store"=>v.S.Water.Reserve>tank&&v.S.Water.Can<can,
            "drink"=>v.S.Body.Thirst<=Math.Max(0,body.Thirst-60)+took/60*4+.01,
            "meal"=>v.S.Body.Hunger<=Math.Max(0,body.Hunger-65)+took/60*2.6+.01,
            "sit"=>Math.Abs(v.S.Body.Fatigue-(Math.Min(100,body.Fatigue+took/60*5)-Valley.PauseRelief))<.6,
            "switch" or "valve"=>v.Connected(site)!=linked,
            "hen_feed"=>flock!.Feed==flock.Need,
            "hen_water"=>flock!.Water==flock.Need,
            "hen_care"=>flock!.Joy==Math.Min(100,joy+8),
            "walk"=>v.Player.At==(v.By(site)!.Solid&&v.By(site)!.Entrance?v.By(site)!.Door:v.Player.At),
            _=>true
        };
        Check(right,at+" · Wirkung weicht von der Vorschau ab");
        Wait(v);
        ValleyStore.Encode(v);
    }

    static void Leads(Valley garden,Valley yard){
        string? Lead(Valley v,int site,string seed="")=>v.ActionsAt(site,seed).FirstOrDefault(a=>a.Primary)?.Key;
        var ripe=garden.S.Sites.First(s=>s.Grows&&garden.F.Find(s.Id)!.Ready);
        var dry=garden.S.Sites.First(s=>s.Grows&&garden.F.Find(s.Id) is {Ready:false,Crop.Length:>0} t&&!garden.Game.Wet(t));
        var fruit=garden.S.Sites.First(s=>s.Kind=="apple"&&garden.Fruit(s.Id)!.Fruit>0);
        Check(Lead(garden,ripe.Id)=="harvest"&&Lead(garden,dry.Id)=="water"&&Lead(garden,fruit.Id)=="pick"&&
            Lead(garden,garden.Well.Id)=="fill"&&Lead(garden,Site(garden,"terrace"))=="sit","Vorrang im Schaugarten");
        var full=Reload(garden);
        Do(full.Perform(full.Well.Id,"fill"));Wait(full);
        Check(full.S.Water.Can==full.S.Water.LitresPerCan&&Row(full,full.Well.Id,"fill") is {Ready:false,Reason:"Die Kanne ist voll."}&&
            Lead(full,full.Well.Id)=="drink","volle Kanne am Brunnen");
        var empty=yard.S.Sites.First(s=>s.Kind=="bed"&&yard.F.Find(s.Id)!.Crop=="");
        Check(yard.ActionsAt(empty.Id).Count==1&&Lead(yard,empty.Id,"radish")=="sow"&&
            Row(yard,empty.Id,"sow","radish").Needs=="1 × Saat","leeres Beet mit und ohne Saatwahl");
        Check(Lead(yard,Site(yard,"coop"))=="hen_collect"&&Lead(yard,Site(yard,"kitchen"))=="jar"&&
            Lead(yard,Site(yard,"lamp"))=="switch"&&Row(yard,yard.Home.Id,"meal") is {Money:Valley.MealPrice,Needs:"3,00 €"},"Vorrang im Werkhof");
        // A post has no door. The walk ends on a free neighbouring square.
        var lamp=yard.By(Site(yard,"lamp"))!;
        var walker=Reload(yard);
        Do(walker.Perform(lamp.Id,"walk"));Wait(walker);
        Check(Math.Abs(walker.Player.At.X-lamp.At.X)+Math.Abs(walker.Player.At.Z-lamp.At.Z)==1&&
            Row(walker,lamp.Id,"walk") is {Ready:false,Reason:"Du stehst schon hier."},"Weg zur Leuchte");
        // A harvest that the store cannot take is refused before the walk, never dropped on arrival.
        var crowded=Reload(garden);
        Stock(crowded,"apple",crowded.Capacity-crowded.Stock);
        var blocked=Row(crowded,ripe.Id,"harvest");
        Check(!blocked.Ready&&blocked.Reason.StartsWith("Im Lager sind nur 0 von",StringComparison.Ordinal)&&
            !crowded.Perform(ripe.Id,"harvest").Ok&&crowded.Player.Jobs.Count==0,"volles Lager");
    }

    static void Stroll(Valley yard){
        var v=Reload(yard);
        int well=v.Well.Id;
        Do(v.Order("walk",new(9,9)));v.Advance(.3);
        Check(v.Player.Next!=null&&v.Player.Jobs.Single().Tool=="walk"&&v.Player.Road.Count>0,"unterwegs");
        var drink=Row(v,well,"drink");
        Check(drink.Ready&&drink.Water==1&&v.Player.Jobs.Single().Tool=="walk","Handgriff im Gehen");
        // A refused action keeps the walk and its route.
        var closed=v.S.Sites.Where(s=>s.Owner==0).SelectMany(s=>v.ActionsAt(s.Id).Where(a=>!a.Ready&&a.Key!="walk").Select(a=>(s.Id,a))).First();
        var road=v.Player.Road.ToArray();
        var refused=v.Perform(closed.Id,closed.a.Key);
        Check(!refused.Ok&&refused.Message==closed.a.Reason&&v.Player.Jobs.Single().Tool=="walk"&&
            v.Player.Road.SequenceEqual(road),"Ablehnung behält den Bummelweg");
        double thirst=v.S.Body.Thirst;decimal level=v.S.Water.Well;
        double start=Clock(v);
        Do(v.Perform(well,"drink"));
        Check(v.Player.Jobs.Single().Tool=="drink"&&v.Player.Road.Count==0&&v.Player.Next!=null,"Bummelweg ersetzt");
        v=Reload(v);
        while(v.Busy)v.Advance(.05);
        Check(Math.Abs(Clock(v)-start-drink.Minutes)<=.5&&v.S.Water.Well==level-1&&v.S.Body.Thirst<thirst-50,"Trinken aus dem Gehen");
        // Real work is never replaced. The command names the reason and the list stays.
        var other=v.S.Sites.First(s=>s.Kind=="bed"&&v.F.Find(s.Id)!.Crop=="");
        var direct=Row(v,other.Id,"sow","radish");
        Do(v.Order("store",v.Pump!.At));
        var busy=Row(v,well,"drink");
        Check(!busy.Ready&&busy.Reason=="Erst die aktuelle Arbeit beenden."&&!v.Perform(well,"drink").Ok&&
            v.Player.Jobs.Single().Tool=="store","Arbeit bleibt stehen");
        // Garden work queues behind other work and is forecast from the end of the list.
        var next=Row(v,other.Id,"sow","radish");
        Check(direct.Ready&&next.Ready&&next.Minutes<direct.Minutes&&next.Metres<direct.Metres,"Folgeauftrag ab dem letzten Ziel");
        Do(v.Perform(other.Id,"sow","radish"));
        Check(v.Player.Jobs.Count==2&&v.Player.Jobs[0].Tool=="store"&&v.Player.Jobs[1] is {Tool:"sow",K:"radish"},"Folgeauftrag angehängt");
        Wait(v);
        Check(v.F.Find(other.Id)!.Crop=="radish","Folgeauftrag ausgeführt");
        ValleyStore.Encode(v);
    }

    static void Pause(Valley yard){
        int seat=Site(yard,"terrace");
        var rested=Reload(yard);rested.S.Body=rested.S.Body with{Fatigue=0};
        Check(Row(rested,seat,"sit") is {Ready:false,Reason:"Du bist ausgeruht."}&&!rested.Pause(seat).Ok,"ausgeruht");
        var wet=Reload(yard);wet.F.Weather="rain";
        Check(Row(wet,seat,"sit") is {Ready:false,Reason:"Bei Regen bleibt der Sitzplatz nass."}&&!wet.Perform(seat,"sit").Ok&&
            !wet.Pause(wet.Home.Id).Ok&&!wet.Pause(wet.Market.Id).Ok,"Regen oder falsches Ziel");
        var v=Reload(yard);
        var told=Row(v,seat,"sit");
        Check(told.Ready&&told.Primary&&told.Effect=="Müdigkeit −10 % nach 30 Minuten","Ansage");
        double tired=v.S.Body.Fatigue,start=Clock(v);
        Do(v.Perform(seat,"sit"));
        Check(!v.Order("hoe",new(0,3)).Ok&&!v.Pause(seat).Ok&&!v.Finish().Ok&&!v.Dismantle(seat).Ok,"keine Arbeit neben der Pause");
        while(v.Player.Work<3)v.Advance(.05);
        // Getting up early costs the time and gives no relief.
        var early=Reload(v);early.Cancel();Wait(early);
        Check(early.S.Body.Fatigue>=tired&&early.Player.Jobs.Count==0,"Abbruch ohne Erholung");
        // A reloaded save resumes on the chair, a forged target is rejected.
        var forged=Reload(v);
        forged.Player.Jobs[0]=forged.Player.Jobs[0] with{Id=forged.Home.Id};
        bool rejected=false;
        try{ValleyStore.Encode(forged);}catch(InvalidDataException){rejected=true;}
        Check(rejected,"gefälschter Sitzplatz");
        v=Reload(v);
        Check(v.Player.Work>=3&&v.Player.Jobs.Single().Tool=="sit","Neustart im Sitzen");
        while(v.Busy)v.Advance(.05);
        double took=Clock(v)-start;
        Check(Math.Abs(took-told.Minutes)<=.5&&took>=Valley.PauseMinutes&&
            Math.Abs(v.S.Body.Fatigue-(tired+took/60*5-Valley.PauseRelief))<.2&&v.Message.StartsWith("Pause beendet",StringComparison.Ordinal),
            $"Erholung {tired:0.0} → {v.S.Body.Fatigue:0.0} in {took:0.0} min");
        // Below the relief the pause clears what is there and never goes negative.
        var light=Reload(yard);light.S.Body=light.S.Body with{Fatigue=4};
        Check(Row(light,seat,"sit").Effect.StartsWith("Müdigkeit −4 %",StringComparison.Ordinal),"kleine Müdigkeit");
        Do(light.Pause(seat));Wait(light);
        Check(light.S.Body.Fatigue is >=0 and <4,"Untergrenze");
    }
}
