using Bloom;
using static Bloom.Result;
namespace Tal;

// One direct manipulation at an object in the world. Availability, the wording of a
// refusal and the forecast come from the command that later queues the work.
// Minutes and metres describe this step from the end of the current work list.
public sealed record WorldAction(string Key,string Label,bool Ready,string Reason,string Effect,string Needs,
    double Minutes,double Metres,decimal Money,decimal Water,bool Primary);

public sealed partial class Valley
{
    public const int PauseMinutes=30,PauseRelief=10;

    sealed record Handle(string Key,string Label,Func<Result> Plan,Func<string> Effect)
    {
        // A planning command may accept work that the arrival check would drop.
        public Func<string?>? Guard {get;init;}
        public string Needs {get;init;}="";
        public decimal Money {get;init;}
        public Func<decimal>? Drawn {get;init;}
        public bool Lead {get;init;}
    }

    // A plain walk is not work. A direct action at an object replaces it.
    bool Strolling=>Player.Jobs.Count>0&&Player.Jobs.TrueForAll(j=>j.Tool=="walk");

    public IReadOnlyList<WorldAction> ActionsAt(int site,string seed="",int density=0)
    {
        if(By(site) is not {} b)return [];
        var list=new List<WorldAction>();
        bool lead=false;
        foreach(var handle in HandlesAt(b,seed,density)){
            var action=Assess(handle);
            if(action.Ready&&handle.Lead&&!lead){action=action with{Primary=true};lead=true;}
            list.Add(action);
        }
        return list;
    }

    public Result Perform(int site,string key,string seed="",int density=0)
    {
        if(By(site) is not {} b)return No("Dieses Objekt gibt es nicht mehr.");
        var handle=HandlesAt(b,seed,density).FirstOrDefault(h=>h.Key==key);
        if(handle==null)return No("Dieser Handgriff ist hier nicht möglich.");
        if(handle.Guard?.Invoke() is {} refusal)return No(refusal);
        bool stroll=Strolling;
        var kept=stroll?Player.Jobs.ToArray():null;
        if(stroll)Player.Jobs.Clear();
        var result=handle.Plan();
        if(kept==null)return result;
        if(!result.Ok){Player.Jobs.Clear();Player.Jobs.AddRange(kept);return result;}
        // Keep the half-finished footstep, drop only the rest of the old route.
        Player.Road.Clear();Player.Work=0;Revision++;
        return result;
    }

    // Queue through the real command, read the appended work and take it out again.
    // Planning commands only append to the player's list and count a revision.
    WorldAction Assess(Handle handle)
    {
        WorldAction Blocked(string reason)=>new(handle.Key,handle.Label,false,reason,"",handle.Needs,0,0,handle.Money,0,false);
        if(handle.Guard?.Invoke() is {} refusal)return Blocked(refusal);
        var kept=Player.Jobs.ToArray();
        int revision=Revision;
        bool stroll=Strolling;
        if(stroll)Player.Jobs.Clear();
        Result result;TaskOrder[] queued;
        try{
            result=handle.Plan();
            queued=Player.Jobs.Skip(stroll?0:kept.Length).ToArray();
        }finally{
            Player.Jobs.Clear();Player.Jobs.AddRange(kept);Revision=revision;
        }
        if(!result.Ok)return Blocked(result.Message);
        var from=stroll||kept.Length==0?Player.Next??Player.At:kept[^1].Goal;
        var (minutes,metres,water)=Forecast(from,queued,stroll||kept.Length==0);
        return new(handle.Key,handle.Label,true,"",handle.Effect(),handle.Needs,minutes,metres,handle.Money,
            water+(handle.Drawn?.Invoke()??0),false);
    }

    // The same walking costs, work lengths and refill rule as the simulation step.
    (double Minutes,double Metres,decimal Water) Forecast(Cell from,IReadOnlyList<TaskOrder> queued,bool fromHere)
    {
        double seconds=0,metres=0;
        decimal can=S.Water.Can,well=S.Water.Well,used=0;
        var at=from;
        if(fromHere&&Player.Next is Cell step){
            seconds+=(1-Player.Alpha)*Map.Cost(Player.At,step);
            metres+=(1-Player.Alpha)*Map.Distance(Player.At,step);
        }
        void Walk(Cell goal){
            if(at==goal||Map.Find(at,goal) is not {} road)return;
            foreach(var next in road){seconds+=Map.Cost(at,next);metres+=Map.Distance(at,next);at=next;}
        }
        foreach(var job in queued){
            decimal need=job.Tool=="hen_water"&&S.Flocks.Find(f=>f.Id==job.Id) is {} flock?flock.Need-flock.Water:
                job.Tool=="cook"?PotWater:WaterRequired(job);
            if(job.Tool=="fill"){
                Walk(job.Goal);seconds+=Length(job);
                decimal drawn=Math.Min(well,S.Water.LitresPerCan-can);can+=drawn;well-=drawn;
                continue;
            }
            do{
            if(well>0&&can<need&&job.Tool is "water" or "roots"){
                Walk(Well.Door);seconds+=Duration("fill");
                decimal drawn=Math.Min(well,S.Water.LitresPerCan-can);can+=drawn;well-=drawn;
            }
            Walk(job.Goal);
            seconds+=Length(job)/Rate(Player,job);
            decimal poured=Math.Min(can,need);can-=poured;used+=poured;need-=poured;
            }while(job.Tool=="water"&&need>0&&well>0);
        }
        return (seconds*ClockRate,metres,used);
    }

    string? Room(int units)=>units>LoadLimit?"Die Ernte passt nicht in den Korb.":
        units>Capacity-Stock?$"Im Lager sind nur {Capacity-Stock} von {units} nötigen Plätzen frei.":null;

    static string Percent(double value)=>Math.Round(value).ToString("0",System.Globalization.CultureInfo.InvariantCulture);

    IEnumerable<Handle> HandlesAt(Site b,string seed,int density)
    {
        if(b.Owner==0){
            if(b.Grows&&F.Find(b.Id) is {} bed){
                foreach(var handle in BedHandles(b,bed,seed,density))yield return handle;
            }else if(b.Kind=="apple"&&Fruit(b.Id) is {} tree){
                yield return new("pick",Label("pick"),()=>Order("pick",b.At),()=>$"+{tree.Fruit} {FruitOn(tree).Plural}"){
                    Guard=()=>tree.Fruit>0?Room(tree.Fruit):null,Lead=true};
                yield return new("roots",Label("roots"),()=>Order("roots",b.At),
                    ()=>$"Wurzelwasser {tree.Moisture} → {Math.Min(4,tree.Moisture+(int)Math.Min(S.Water.Can+S.Water.Well,4-tree.Moisture))} von 4 l"){Lead=true};
                yield return new("prune",Label("prune"),()=>Order("prune",b.At),()=>CanTend("prune",b.At).Message);
            }else if(b.Kind=="well"){
                yield return new("fill","Kanne füllen",()=>Order("fill",b.At),
                    ()=>$"+{Measures.Show(Math.Min(S.Water.Well,S.Water.LitresPerCan-S.Water.Can),Unit.Litre)} in der Kanne"){
                    Guard=()=>S.Water.Can>=S.Water.LitresPerCan?"Die Kanne ist voll.":S.Water.Well<=0?"Der Brunnen füllt sich über Nacht.":null,Lead=true};
                yield return new("drink","Trinken",()=>Refresh("drink"),
                    ()=>$"Durst {Percent(S.Body.Thirst)} → {Percent(Math.Max(0,S.Body.Thirst-60))} %"){
                    Needs="1 l",Drawn=()=>1,Lead=true};
            }else if(b.Kind=="pump"){
                yield return new("store","Kanne in Tonne leeren",()=>Order("store",b.At),
                    ()=>$"+{Measures.Show(Math.Min(S.Water.Can,S.Water.TankCapacity-S.Water.Reserve),Unit.Litre)} in der Regenstation"){
                    Guard=()=>S.Water.Can<=0?"Die Kanne ist leer.":S.Water.Reserve>=S.Water.TankCapacity?"Die Tonne ist voll.":null,Lead=true};
                yield return Switch(b);
            }else if(b.Kind=="lamp"){
                yield return Switch(b);
            }else if(b.Kind=="coop"&&S.Flocks.Find(f=>f.Id==b.Id) is {} flock){
                yield return new("hen_collect",Label("hen_collect"),()=>Poultry(b.Id,"collect"),
                    ()=>{int n=Math.Min(LoadLimit,flock.Eggs.Count);return n==1?"+1 Ei":$"+{n} Eier";}){Lead=true};
                yield return new("hen_feed",Label("hen_feed"),()=>Poultry(b.Id,"feed"),
                    ()=>"Der Trog reicht danach für heute."){Needs=flock.Need>flock.Feed?$"{flock.Need-flock.Feed} × Futter":"",Lead=true};
                yield return new("hen_water",Label("hen_water"),()=>Poultry(b.Id,"water"),
                    ()=>"Die Tränke reicht danach für heute."){Lead=true};
                yield return new("hen_care",Label("hen_care"),()=>Poultry(b.Id,"care"),
                    ()=>$"Wohlbefinden {flock.Joy} → {Math.Min(100,flock.Joy+8)} %");
            }else if(b.Kind=="kitchen"&&Stove(b.Id) is {} stove){
                int batch=stove.Ready.Count>0?stove.Ready.Keys.Min():0;
                yield return new("jar",Label("jar"),()=>FetchJar(b.Id,batch),
                    ()=>$"1 × {Content.Goods[Pot(batch)!.K].Name} · haltbar ab Tag {stove.Ready[batch]}"){Lead=true};
            }else if(b.Kind=="hut"){
                yield return new("snack",Label("snack"),()=>Refresh("snack"),
                    ()=>$"1 × {Content.Goods[Snack()!.K].Name} · Hunger {Percent(S.Body.Hunger)} → {Percent(Math.Max(0,S.Body.Hunger-40))} %");
                yield return new("meal",Label("meal"),()=>Refresh("meal"),
                    ()=>$"Hunger {Percent(S.Body.Hunger)} → {Percent(Math.Max(0,S.Body.Hunger-65))} %"){
                    Needs=Euro.Show(MealPrice),Money=MealPrice};
            }else if(b.Kind=="terrace"){
                yield return new("sit",Label("sit"),()=>Pause(b.Id),
                    ()=>$"Müdigkeit −{Percent(Math.Min(S.Body.Fatigue,PauseRelief))} % nach {PauseMinutes} Minuten"){Lead=true};
            }
        }
        yield return new("walk","Hingehen",()=>Approach(b) is {} goal?Order("walk",goal):No("Kein freier Platz am Objekt."),
            ()=>b.Entrance&&b.Solid?"Zum Eingang gehen.":"Direkt dorthin gehen."){
            Guard=()=>Player.Next==null&&Player.Jobs.Count==0&&Approach(b)==Player.At?"Du stehst schon hier.":null};
    }

    IEnumerable<Handle> BedHandles(Site b,Tile bed,string seed,int density)
    {
        if(bed.Crop==""){
            if(Content.Crop(seed)&&Planting.Valid(density)){
                var good=Content.Goods[seed];var pattern=Planting.For(good,density).On(bed.SquareMetres);
                var source=Source(seed,pattern.Portions,Player.Jobs);
                yield return new("sow",good.Name+" säen",()=>Order("sow",b.At,seed,density),
                    ()=>(pattern.Plants==1?"1 Platz":$"{pattern.Plants} Plätze")+$" · reif nach {good.Days} Tagen"){
                    Needs=source.Line>0?$"{pattern.Portions} × {source.Name}":$"{pattern.Portions} × Saat",Lead=true};
            }
            yield break;
        }
        string name=Content.Goods[bed.Crop].Name;
        yield return new("harvest",Label("harvest"),()=>Order("harvest",b.At),
            ()=>$"{Game.HarvestUnits(bed)} × {name} · Güte {Content.Quality[Game.Grade(bed)]}"+
                (Bloom.Game.PerennialHerb(bed.Crop)&&bed.Round+1>=bed.Definition.Cycles?" · Letzte Ernte räumt das Beet. Rückschnitt erhält die Wurzeln.":"")){
            Guard=()=>bed.Ready?Room(Picking(bed)):null,Lead=true};
        if(Bloom.Game.PerennialHerb(bed.Crop))
            yield return new("cutback","Zurückschneiden",()=>Order("cutback",b.At),
                ()=>$"{Game.HarvestUnits(bed)} × {name}. Wurzeln bleiben, neue Ernte nach {bed.Definition.Regrow} Wachstumsnächten."){
                Guard=()=>bed.Ready?Room(Picking(bed)):null};
        yield return new("weed",Label("weed"),()=>Order("weed",b.At),()=>"Unkraut entfernen. Die Güte bleibt erhalten."){Lead=true};
        yield return new("water",Label("water"),()=>Order("water",b.At),()=>{
            var p=S.Water.Preview(bed,null,null);
            return $"Bodenfeuchte {Percent((double)p.Before)} → {Percent((double)p.After)} %"+(p.Draw>0?" · vorher Kanne füllen":"");
        }){Lead=true};
        yield return new("feed",Label("feed"),()=>Order("feed",b.At),()=>"Kompost einarbeiten. Gleicht fehlende Nährstoffe aus."){Needs="1 × Kompost"};
        if(SeedCrop(bed.Crop))
            // The bed gives as many portions as it would give harvest units. A pollinated bed gives the seed of the cross.
            yield return new("save_seed",Label("save_seed"),()=>Order("save_seed",b.At),
                ()=>$"{Portions(SeedPortions(bed))} {(History(bed) is {Sire:>0}?"der Kreuzung ":"")}statt Ernte"+
                    (Selecting(bed) is {} chosen?$", Auslese {TraitShort(chosen)}":"")+". Das Beet wird geräumt.");
        if(CanTend("nurse",b.At) is {Ok:true} care)
            yield return new("nurse",Label("nurse"),()=>Order("nurse",b.At),()=>care.Message);
    }

    Handle Switch(Site b)
    {
        var control=ControlFor(b)!;
        bool on=!Connected(b.Id);
        return new(b.Kind=="pump"?"valve":"switch",on?control.TurnOn:control.TurnOff,()=>SetFixture(b.Id,on),()=>control.Effect){Lead=b.Kind=="lamp"};
    }

    // The entrance, or for posts and trees the nearest free neighbouring square.
    Cell? Approach(Site b)
    {
        if(!b.Solid)return b.At;
        if(b.Entrance)return Map.Free(b.Door)?b.Door:null;
        var around=new HashSet<Cell>();
        foreach(var cell in b.Cells())
            foreach(var (dx,dz) in new (int,int)[]{(1,0),(-1,0),(0,1),(0,-1)})
                if(Map.Free(cell.Offset(dx,dz)))around.Add(cell.Offset(dx,dz));
        return around.Count==0?null:Map.Nearest(Player.Next??Player.At,around);
    }

    // A short rest at the garden table. Time passes at the normal pace, sleep stays at the house.
    public Result Pause(int site)
    {
        if(By(site) is not {Kind:"terrace",Owner:0} seat)return No("Wähle deine Gartenterrasse.");
        if(Player.Jobs.Count!=0||Player.Dispatch!=null||Trip?.Actor==0)return No("Erst die aktuelle Arbeit beenden.");
        if(F.Weather is "rain" or "snow")return No(F.Weather=="rain"?"Bei Regen bleibt der Sitzplatz nass.":"Bei Schnee bleibt der Sitzplatz frei.");
        if(S.Body.Fatigue<1)return No("Du bist ausgeruht.");
        if(Map.Find(Player.Next??Player.At,seat.Door)==null)return No("Kein Zugang zum Sitzplatz.");
        Player.Jobs.Add(new("sit",seat.Door,seat.Id));
        Revision++;
        return Yes(Label("sit")+" vorgemerkt");
    }
    internal bool ValidPause(TaskOrder j)=>Player.Jobs.Count==1&&By(j.Id) is {Kind:"terrace",Owner:0} seat&&
        j==new TaskOrder("sit",seat.Door,seat.Id);
    Result FinishPause(TaskOrder j)
    {
        if(!ValidPause(j))return No("Der Sitzplatz steht nicht mehr bereit.");
        var body=S.Body;
        double relief=Math.Min(body.Fatigue,PauseRelief);
        S.Body=body with{Fatigue=body.Fatigue-relief};
        return Yes($"Pause beendet   ·   Müdigkeit −{Percent(relief)} %");
    }
}
