using Bloom;
using static Bloom.Result;
namespace Tal;

// An open piece of farm work and who holds it. Holder is empty while it is free.
public sealed record StaffTask(string Tool,int Site,string Title,int Units,string Holder){
    // Why employees leave this work to the player, in a few words for the task list. Empty while they take it on their own.
    public string Kept {get;init;}="";
    public bool Wanted=>Kept=="";
    // Level 1 (Sofort) to 6 (Freie Kapazität) and why it differs from Normal: pinned, waiting or the level of its area.
    public int Rank {get;init;}=Valley.NormalRank;
    public string Why {get;init;}="";
}
// The answer to "who can do this, when, and at what cost". Minutes are minutes of the day.
public sealed record StaffQuote(string Who,bool Ok,string Reason,double Start,double End,decimal Cost,string Kit){
    // Why not, in one word for a table: task, skill, duty, taken, can, compost, load, store, path or time.
    public string Code {get;init;}="";
}

// Employees finish ordinary farm jobs through the same Complete as the player.
// Reservations are read from their job lists, so a stopped job can never keep a tool.
public sealed partial class Valley
{
    // Animals first: without water and feed the hens lay nothing tomorrow. The stable round is done in one visit.
    // Eggs come last of it, so that a harvest may fill the same crate before it goes home.
    static readonly string[] StaffOrder=["hen_water","hen_feed","hen_care","hen_collect","harvest","pick","water","roots","weed","feed"];
    static bool CanJob(string tool)=>tool is "water" or "roots" or "fill" or "hen_water";
    static bool CropJob(string tool)=>tool is "harvest" or "pick";
    // Work that fills the crate. Whatever is in it goes home before any other work.
    static bool LoadJob(string tool)=>CropJob(tool)||tool=="hen_collect";
    Flock? Coop(int site)=>S.Flocks.Find(f=>f.Id==site);
    decimal StaffWater(TaskOrder j)=>j.Tool=="hen_water"?Coop(j.Id) is {} f?f.Need-f.Water:0:WaterRequired(j);
    // What this job adds to a crate that already holds some units. A bed or a tree is harvested whole, eggs as far as they fit.
    int StaffLoad(TaskOrder j,int carried,int limit)=>j.Tool=="hen_collect"?
        Coop(j.Id) is {} f?Math.Clamp(limit-carried,0,Math.Max(0,StaffEggs(f))):0:ReadyLoad(j).units;
    // Portions of feed already promised to other stables, by the owner's own order or by an employee's.
    int FodderPromised(int site)=>Player.Jobs.Concat(S.Staff?.Crew.SelectMany(w=>w.Body.Jobs)??[])
        .Where(j=>j.Tool=="hen_feed"&&j.Id!=site).Sum(j=>Coop(j.Id) is {} f?Math.Max(0,f.Need-f.Feed):0);
    TaskOrder HomeRun()=>new("deliver",Home.Door,Home.Id);
    // Sowing follows the owner's plan: crop, spacing and seed lot are fixed when the order is placed.
    // Employees take it on only when the owner hands it over. Its seed stays reserved while they hold it.
    IEnumerable<TaskOrder> StaffSowing=>S.Staff?.Crew.SelectMany(w=>w.Body.Jobs).Where(j=>j.Tool=="sow")??[];
    TaskOrder? PlannedSowing(int site)=>Player.Jobs.Find(j=>j.Tool=="sow"&&j.Id==site)??StaffSowing.FirstOrDefault(j=>j.Id==site);
    bool SowOpen(TaskOrder j)=>By(j.Id) is {Owner:0,Grows:true} site&&site.Door==j.Goal&&F.Find(j.Id) is {Crop:""}&&SeedAtHand(j);
    static string Beds(IReadOnlyList<int> ids)=>ids.Count==1?$"Beet {ids[0]}":$"den Beeten {string.Join(", ",ids)}";
    public Worker? CanHolder=>S.Staff?.Crew.Find(w=>w.Body.Jobs.Any(j=>CanJob(j.Tool)));
    public Worker? WheelHolder=>S.Staff?.Crew.Find(w=>w.Wheel);
    bool PlayerUsesCan=>Player.Jobs.Any(j=>j.Tool is "water" or "roots" or "fill" or "store" or "hen_water"||WaterWork(j.Tool));
    // Who has the one watering can and the one barrow right now, in words for the owner.
    public string CanUse=>CanHolder is {} w?"bei "+w.Name.Split(' ')[0]:PlayerUsesCan?"bei dir":"frei";
    public string WheelUse=>!HasBarrow?"nicht vorhanden":WheelHolder is {} w?"bei "+w.Name.Split(' ')[0]:WheelFree?"frei":"bei dir";
    public static int PracticeGoal(int level)=>level switch{1=>12,2=>30,_=>0};
    // Every limit the player's own loads were planned with still holds while the barrow is away.
    bool WheelFree=>HasBarrow&&WheelHolder==null&&Player.Jobs.Count==0&&Player.Next==null&&S.Payload==null&&
        Player.Dispatch==null&&Trip?.Actor!=0;
    internal bool CrewCarries(int lot)=>S.Staff?.Crew.Any(w=>w.Load?.Contains(lot)==true)==true;
    public static int StaffHand(Worker w)=>w.Card.Trait=="kraeftig"?8:HandLimit;
    // The barrow is the farm's vehicle. It takes a first level in trade and transport.
    public static bool MayWheel(Worker w)=>Level(w,"trade")>=1;
    public int StaffLimit(Worker w)=>w.Wheel?BarrowLimit:StaffHand(w);
    public int LoadUnits(Worker w)=>w.Load==null?0:S.Lots.Where(l=>w.Load.Contains(l.Id)).Sum(l=>l.N);
    IEnumerable<Cell> CrewCells()=>S.Staff==null?[]:S.Staff.Crew.Where(w=>w.OnDuty)
        .SelectMany(w=>w.Body.Jobs.Select(j=>j.Goal).Append(w.Body.At));
    bool CrewStands(Site proposed)=>S.Staff?.Crew.Any(w=>w.OnDuty&&(proposed.Has(w.Body.At)||
        w.Body.Next is Cell next&&proposed.Has(next)))==true;

    public string StaffJobTitle(TaskOrder j)=>j.Tool switch{
        "deliver"=>"Ernte einlagern","fill"=>"Wasser holen",
        "pick" or "roots"=>$"{Label(j.Tool)} · {FruitName(By(j.Id)?.Cultivar)}",
        "sow"=>$"{Label(j.Tool)} · {(Content.Goods.TryGetValue(j.K,out var seed)?seed.Name:j.K)} · Beet {j.Id}",
        _ when CoopJob(j.Tool)=>$"{Label(j.Tool)} · Hühnerstall{(S.Flocks.Count>1?" "+j.Id:"")}",
        _=>$"{Label(j.Tool)} · {(F.Find(j.Id) is {Crop.Length:>0} bed?Content.Goods[bed.Crop].Name+" · ":"")}Beet {j.Id}"};
    public IEnumerable<string> StaffKit(Worker w){
        if(w.Body.Jobs.Any(j=>CanJob(j.Tool)))yield return "Gießkanne";
        if(w.Wheel)yield return "Schubkarre";
        if(w.Body.Jobs.FirstOrDefault() is {} head&&StaffImplement(w,head) is {} card)yield return card.Name;
    }

    // The player always keeps an owned implement. The first employee who needs a free one uses it.
    ContentCard? StaffImplement(Worker w,TaskOrder job){
        if(!StaffTools.Contains(job.Tool)||WorkTool(job) is not {} card||Player.Jobs.Any(j=>j.Tool==job.Tool&&j!=job))return null;
        foreach(var other in S.Staff!.Crew){
            if(other==w)return card;
            if(other.OnDuty&&other.Body.Jobs.FirstOrDefault()?.Tool==job.Tool)return null;
        }
        return card;
    }
    internal double StaffRate(Worker w,TaskOrder j){
        if(j.Tool=="deliver")return 1+.1*Level(w,"trade")+(w.Focus=="trade"?.2:0);
        if(!StaffTools.Contains(j.Tool))return 1;
        string field=Demand(j.Tool).Field;
        double skill=Level(w,field) switch{<=1=>.8,2=>.95,3=>1.1,4=>1.25,_=>1.4};
        return (skill+(w.Focus==field?.2:0))*(.9+.002*w.Mood)*(1+(StaffImplement(w,j)?.Implement?.Percent??0)*.01);
    }

    bool InTrial(int bed)=>Diary.Trials?.Runs.Any(t=>t.Running&&(t.A.Id==bed&&t.A.Harvest==null||t.B.Id==bed&&t.B.Harvest==null))==true;
    // The same conditions the player's own orders are held to. A running bed comparison stays with the player.
    bool TaskOpen(string tool,Site site){
        if(site.Owner!=0)return false;
        if(site.Kind=="coop"||CoopJob(tool))return site.Kind=="coop"&&CoopJob(tool)&&Coop(site.Id) is {} flock&&CoopOpen(tool,site,flock);
        if(site.Kind=="apple"&&Fruit(site.Id) is {} tree)
            return tool=="pick"?tree.Fruit>0:tool=="roots"&&tree.Moisture<4&&F.Weather!="rain"&&S.Water.Can+S.Water.Well>0;
        if(!site.Grows||F.Find(site.Id) is not {Crop.Length:>0} bed||InTrial(bed.Id))return false;
        return tool switch{
            "harvest"=>bed.Ready,
            "water"=>!bed.Ready&&!Game.Wet(bed)&&S.Water.Need(bed)>0&&S.Water.Can+S.Water.Well>0,
            "weed"=>bed.Weed&&!bed.Ready,
            "feed"=>!bed.Feed&&!bed.Ready&&F.Items["compost"]>0,
            _=>false};
    }
    // Trough, feed and grooming follow the owner's own rules. Eggs are open while one may be taken.
    // A full store is no reason to hide them: the task list names it.
    bool CoopOpen(string tool,Site site,Flock f)=>tool=="hen_collect"?StaffEggs(f)>0:
        CheckPoultry(new(tool,site.Door,site.Id),f,true,false).Ok;
    // What employees leave alone until the player assigns it. Watering, compost and seed pods follow the care
    // settings of the morning round. A pollinated bed keeps its pods, because a fresh harvest discards the cross.
    public const string CrossKept="Kreuzung reift";
    string Kept(string tool,Site site){
        var care=MorningSettings;
        if(site.Kind=="coop")return "";
        if(site.Kind=="apple")return tool=="pick"||Fruit(site.Id)!.Moisture<=1?"":"Baum feucht genug";
        var bed=F.Find(site.Id)!;
        return tool switch{
            "harvest"=>PollenOf(bed)!=null?CrossKept:care.Harvest==CareHarvest.HülsenSchonen&&SeedCrop(bed.Crop)?"Saat reift":"",
            "water"=>care.Water==CareWater.Aus?"Pflegeplan ohne Gießen":
                S.Water.Can+S.Water.Well-S.Water.Required(bed,null,care.Water==CareWater.Bedarf?0:null)>=care.Keep?"":"Wasserrücklage",
            "feed"=>care.Compost==CareCompost.Alle||care.Compost==CareCompost.Mangel&&ShortOfNutrients(bed)?"":
                care.Compost==CareCompost.Aus?"Pflegeplan ohne Kompost":"kein Nährstoffmangel",
            _=>""};
    }
    bool Wanted(string tool,Site site)=>Kept(tool,site)=="";

    // Six levels decide which open work the staff take first. A work area carries a level, a single task may be taken
    // first. Normal everywhere keeps the order of before: animals, crops, water, care, each time the nearest place first.
    public const int NormalRank=4,RankRise=180,PinLimit=24;
    public static readonly string[] RankNames=["","Sofort","Sehr hoch","Hoch","Normal","Niedrig","Freie Kapazität"];
    public static readonly string[] WorkAreas=["animals","harvest","water","care"];
    public static string AreaOf(string tool)=>CoopJob(tool)?"animals":tool switch{"harvest" or "pick"=>"harvest","water" or "roots"=>"water",_=>"care"};
    public static string AreaName(string area)=>area switch{"animals"=>"Tiere","harvest"=>"Ernte","water"=>"Gießen","care"=>"Jäten und Kompost",_=>area};
    static string TaskKey(string tool,int site)=>tool+" "+site;
    static bool ValidTaskKey(string key)=>key.Split(' ') is [var tool,var id]&&StaffTools.Contains(tool)&&int.TryParse(id,out _);
    public int AreaRank(string area)=>S.Staff?.Ranks is {} ranks&&ranks.TryGetValue(area,out int rank)?rank:NormalRank;
    public int PinOf(string tool,int site)=>S.Staff?.Pins is {} pins&&pins.TryGetValue(TaskKey(tool,site),out int pin)?pin:0;
    // A person's own level of an area, else the level of the farm.
    public static int OwnRank(Worker w,string area)=>w.Ranks is {} own&&own.TryGetValue(area,out int rank)?rank:0;
    public int AreaRank(Worker w,string area)=>OwnRank(w,area) is >0 and var own?own:AreaRank(area);
    int Waited(string tool,int site)=>S.Staff?.Waits is {} waits&&waits.TryGetValue(TaskKey(tool,site),out int w)?w:0;
    // Work below Normal rises one level for every three hours it waits while staff are on duty, never above Normal,
    // so that nothing is left lying for good.
    static int Lifted(int rank,int waited)=>rank>NormalRank&&waited>=RankRise?Math.Max(NormalRank,rank-waited/RankRise):rank;
    // The level of a task now and why.
    public (int Rank,string Why) TaskRank(string tool,int site){
        if(PinOf(tool,site) is >0 and var pin)return (pin,"vorgezogen");
        string area=AreaOf(tool);
        int rank=AreaRank(area),waited=Waited(tool,site),lifted=Lifted(rank,waited);
        if(lifted<rank)return (lifted,$"wartet seit {waited/60} h");
        return (rank,rank==NormalRank?"":AreaName(area));
    }
    // The level of a task for one person: pinned work first for everyone, else the person's own level, lifted by waiting too.
    public int RankFor(Worker w,StaffTask t)=>w.Ranks==null||t.Why=="vorgezogen"?t.Rank:Lifted(AreaRank(w,AreaOf(t.Tool)),Waited(t.Tool,t.Site));
    // Low work waits and rises when the farm or anyone of the staff keeps its area below Normal.
    bool LowArea(string area)=>AreaRank(area)>NormalRank||Crew.Any(w=>OwnRank(w,area)>NormalRank);
    public Result SetAreaRank(string area,int rank){
        if(!WorkAreas.Contains(area)||rank is <1 or >6)return No("Bitte einen Arbeitsbereich und eine Stufe von 1 bis 6 wählen.");
        if(AreaRank(area)==rank)return No($"{AreaName(area)} hat bereits die Stufe {RankNames[rank]}.");
        var book=S.Staff??=new(){Rules=StaffRules};
        var ranks=book.Ranks??=[];
        if(rank==NormalRank)ranks.Remove(area);else ranks[area]=rank;
        if(ranks.Count==0)book.Ranks=null;
        Revision++;
        return Yes($"{AreaName(area)}   ·   Stufe {RankNames[rank]}. Das Personal nimmt die Arbeit mit der höchsten Stufe zuerst, begonnene Arbeit läuft zu Ende.");
    }
    // A person's own level of an area. Level 0 follows the farm again.
    public Result SetPersonRank(string key,string area,int rank){
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf dem Hof.");
        if(!WorkAreas.Contains(area)||rank is <0 or >6)return No("Bitte einen Arbeitsbereich und eine Stufe von 1 bis 6 wählen.");
        if(OwnRank(w,area)==rank)return No(rank==0?$"{w.Name} folgt im Bereich {AreaName(area)} bereits dem Hof.":$"{w.Name} hat im Bereich {AreaName(area)} bereits die Stufe {RankNames[rank]}.");
        if(rank==0){
            w.Ranks!.Remove(area);
            if(w.Ranks.Count==0)w.Ranks=null;
        }else (w.Ranks??=[])[area]=rank;
        Revision++;
        return Yes(rank==0?$"{w.Name}   ·   {AreaName(area)} wieder wie der Hof, Stufe {RankNames[AreaRank(area)]}.":
            $"{w.Name}   ·   {AreaName(area)} auf Stufe {RankNames[rank]}. Für alle anderen gilt weiter die Stufe des Hofs.");
    }
    // One open task taken first, or back to the level of its area.
    public Result PinTask(string tool,int site,bool on){
        var task=OpenStaffTasks().FirstOrDefault(t=>t.Tool==tool&&t.Site==site);
        if(task==null||tool=="sow")return No("Diese Aufgabe ist erledigt oder nicht mehr offen.");
        var book=S.Staff;
        if(on){
            if(book==null||!Crew.Any())return No("Ohne Personal gibt es nichts vorzuziehen.");
            if(PinOf(tool,site)==1)return No("Diese Aufgabe ist bereits vorgezogen.");
            if(task.Holder!="")return No(task.Holder=="Du"?"Diese Aufgabe hast du selbst eingeplant.":$"{task.Holder} hat diese Aufgabe bereits übernommen.");
            if(!task.Wanted)return No($"{task.Kept}. Teile die Aufgabe direkt zu, wenn sie trotzdem erledigt werden soll.");
            if((book.Pins?.Count??0)>=PinLimit)return No($"Höchstens {PinLimit} Aufgaben lassen sich vorziehen.");
            (book.Pins??=[])[TaskKey(tool,site)]=1;
        }else{
            if(book?.Pins is not {} pins||!pins.Remove(TaskKey(tool,site)))return No("Diese Aufgabe ist nicht vorgezogen.");
            if(pins.Count==0)book.Pins=null;
        }
        Revision++;
        return Yes(on?$"{task.Title}   ·   Sofort. Wer im Dienst ist und die Arbeit kann, nimmt sie als Nächstes.":
            $"{task.Title}   ·   wieder Stufe {RankNames[AreaRank(AreaOf(tool))]} wie ihr Bereich.");
    }
    // Every five minutes: waiting work below Normal ages while staff are on duty. A pin ends when its task is no longer open.
    void AgeTasks(){
        if(S.Staff is not {} book||book.Ranks==null&&book.Pins==null&&book.Waits==null&&!book.Crew.Any(w=>w.Ranks!=null))return;
        bool duty=Crew.Any(w=>w.OnDuty&&F.Minutes<w.Until);
        var open=OpenStaffTasks();
        if(book.Pins is {} pins){
            foreach(var key in pins.Keys.Where(k=>!open.Any(t=>TaskKey(t.Tool,t.Site)==k)).ToList())pins.Remove(key);
            if(pins.Count==0)book.Pins=null;
        }
        Dictionary<string,int> waits=[];
        foreach(var t in open){
            if(t.Holder!=""||!t.Wanted||t.Tool=="sow"||PinOf(t.Tool,t.Site)>0||!LowArea(AreaOf(t.Tool)))continue;
            string key=TaskKey(t.Tool,t.Site);
            int value=(book.Waits is {} old&&old.TryGetValue(key,out int w)?w:0)+(duty?5:0);
            if(value>0)waits[key]=value;
        }
        book.Waits=waits.Count>0?waits:null;
    }
    TaskOrder StaffJob(string tool,Site site)=>new(tool,site.Door,site.Id){
        DoseLitres=tool=="water"&&MorningSettings.Water!=CareWater.Auffüllen?0:null};
    bool StaffJobOpen(TaskOrder j)=>j.Tool=="sow"?SowOpen(j):By(j.Id) is {} site&&site.Door==j.Goal&&TaskOpen(j.Tool,site);
    Worker? AssignedWorker(int site)=>S.Staff?.Crew.Find(w=>w.Body.Jobs.Any(j=>j.Id==site&&StaffTools.Contains(j.Tool)));
    // The same piece of work: any job at a bed or tree, the same task at a stable.
    static bool SameWork(TaskOrder j,string tool,int site)=>j.Id==site&&(CoopJob(tool)||CoopJob(j.Tool)?j.Tool==tool:j.Tool!="walk");
    string Claimant(string tool,int site){
        if(Player.Jobs.Any(j=>SameWork(j,tool,site)))return "Du";
        return StaffHolder(tool,site)?.Name??"";
    }
    public IReadOnlyList<StaffTask> OpenStaffTasks(){
        List<StaffTask> list=[];
        foreach(string tool in StaffOrder)
            foreach(var site in S.Sites.Where(s=>s.Owner==0&&(s.Grows||s.Kind is "apple" or "coop")).OrderBy(s=>s.Id)){
                if(!TaskOpen(tool,site))continue;
                var job=StaffJob(tool,site);
                int units=tool=="hen_collect"?StaffEggs(Coop(site.Id)!):CropJob(tool)?ReadyLoad(job).units:0;
                var (rank,why)=TaskRank(tool,site.Id);
                list.Add(new(tool,site.Id,StaffJobTitle(job),units,Claimant(tool,site.Id)){Kept=Kept(tool,site),Rank=rank,Why=why});
            }
        // Planned sowings, the owner's own and those already handed over. Only the owner places them.
        foreach(var j in Player.Jobs.Concat(StaffSowing).Where(j=>j.Tool=="sow"&&By(j.Id) is {Owner:0}).OrderBy(j=>j.Id))
            list.Add(new("sow",j.Id,StaffJobTitle(j),0,Claimant("sow",j.Id)));
        // The most urgent first. The sort is stable, so the order of before holds within a level.
        return S.Staff is null or {Ranks:null,Pins:null,Waits:null}?list:list.OrderBy(t=>t.Rank).ToList();
    }

    // Why the owner cannot take this work at this place right now because of the staff. Null while nothing stands in the way.
    public string? StaffBlock(string tool,int site)=>StaffClaim(tool,By(site),Player.Jobs);
    // Who of the staff holds this piece of work.
    public Worker? StaffHolder(string tool,int site)=>
        S.Staff?.Crew.Find(w=>w.Body.Jobs.Any(j=>StaffTools.Contains(j.Tool)&&SameWork(j,tool,site)));
    // One actor per bed or tree, one user of the watering can, and no bag of compost promised twice.
    string? StaffClaim(string tool,Site? obj,List<TaskOrder> jobs){
        if(S.Staff is not {} book||tool=="walk")return null;
        foreach(var w in book.Crew){
            var list=w.Body.Jobs;
            if(list.Count==0)continue;
            if(obj!=null&&list.Find(j=>StaffTools.Contains(j.Tool)&&SameWork(j,tool,obj.Id)) is {} claim)
                return CoopJob(tool)?$"{w.Name} ist für diese Stallarbeit bereits eingeteilt ({Label(claim.Tool)}). Stoppe den Auftrag im Fenster Personal, wenn du sie selbst erledigen willst.":
                    $"{w.Name} ist hier bereits eingeteilt ({Label(claim.Tool)}). Stoppe den Auftrag im Fenster Personal oder wähle ein anderes Ziel.";
            if(tool is "water" or "roots" or "fill" or "store" or "hen_water"&&list.Find(j=>CanJob(j.Tool)) is {} watering)
                return $"Die Gießkanne ist für {w.Name} reserviert ({StaffJobTitle(watering)}). Stoppe den Auftrag im Fenster Personal oder warte, bis er erledigt ist.";
        }
        if(tool=="feed"){
            int held=book.Crew.Sum(w=>w.Body.Jobs.Count(j=>j.Tool=="feed")),mine=jobs.Count(j=>j.Tool=="feed");
            if(held>0&&F.Items["compost"]>mine&&F.Items["compost"]-held<=mine)
                return "Der letzte Kompost ist für das Personal vorgemerkt. Kaufe nach oder stoppe den Auftrag im Fenster Personal.";
        }
        if(tool=="hen_feed"&&obj!=null&&Coop(obj.Id) is {} flock){
            int held=book.Crew.SelectMany(w=>w.Body.Jobs).Where(j=>j.Tool=="hen_feed"&&j.Id!=obj.Id)
                .Sum(j=>Coop(j.Id) is {} f?Math.Max(0,f.Need-f.Feed):0),need=flock.Need-flock.Feed;
            if(held>0&&F.Items["wheat"]>=need&&F.Items["wheat"]-held<need)
                return "Das letzte Hühnerfutter ist für das Personal vorgemerkt. Kaufe nach oder stoppe den Auftrag im Fenster Personal.";
        }
        return null;
    }

    double StoreSeconds(Worker w)=>Duration("deliver")/StaffRate(w,HomeRun());
    double PathSeconds(Cell from,List<Cell> path){
        double t=0;
        foreach(var p in path){t+=Map.Cost(from,p);from=p;}
        return t;
    }
    // Where and when the present list of jobs ends. Goods always go home before other work.
    (Cell At,double Minute,int Carried) Projection(Worker w){
        var a=w.Body;var at=a.Next??a.At;
        double t=F.Minutes+(a.Next is Cell step?(1-a.Alpha)*Map.Cost(a.At,step)*ClockRate:0);
        int carried=LoadUnits(w),limit=StaffLimit(w);
        void Walk(Cell goal){
            if(Map.Find(at,goal) is {} path){t+=PathSeconds(at,path)*ClockRate;at=goal;}
        }
        for(int i=0;i<a.Jobs.Count;i++){
            var j=a.Jobs[i];
            if(carried>0&&!LoadJob(j.Tool)&&j.Tool!="deliver"){Walk(Home.Door);t+=StoreSeconds(w)*ClockRate;carried=0;}
            Walk(j.Goal);
            t+=Math.Max(0,Length(j)-(i==0?a.Work:0))/StaffRate(w,j)*ClockRate;
            if(LoadJob(j.Tool))carried+=StaffLoad(j,carried,limit);
            if(j.Tool=="deliver")carried=0;
        }
        return (at,t,carried);
    }

    // Qualification, availability, double assignment, equipment, vehicle, path and time, in this order.
    public StaffQuote QuoteStaff(string key,string tool,int siteId)=>Employee(key) is not {} w?
        new("",false,"Diese Person arbeitet nicht auf deinem Hof.",0,0,0,""){Code="duty"}:
        !StaffTools.Contains(tool)||By(siteId) is not {} site||(tool=="sow"?PlannedSowing(siteId):StaffJob(tool,site)) is not {} job?
            new(w.Name,false,"Diese Aufgabe ist erledigt oder nicht mehr offen.",0,0,0,""){Code="task"}:
        QuoteStaff(w,job);
    StaffQuote QuoteStaff(Worker w,TaskOrder job){
        string first=w.Name.Split(' ')[0],tool=job.Tool;
        int siteId=job.Id;
        StaffQuote Refuse(string why,string code)=>new(w.Name,false,why,0,0,0,""){Code=code};
        if(!StaffJobOpen(job))return Refuse("Diese Aufgabe ist erledigt oder nicht mehr offen.","task");
        var need=Demand(tool);
        int level=Level(w,need.Field);
        if(level<need.Level)
            return Refuse($"{Label(tool)} verlangt {FieldName(need.Field)} Stufe {need.Level} ({LevelNames[need.Level]}). {first} hat Stufe {level} ({LevelNames[level]}). Eine Fortbildung hilft.","skill");
        if(!w.OnDuty)return Refuse($"{first} ist nicht im Dienst · {StaffStatus(w)}.","duty");
        if(F.Minutes>=w.Until)return Refuse($"Die Schicht von {first} endet gerade.","time");
        // A planned sowing changes hands exactly as it was placed, as long as the owner has not begun it.
        if(tool=="sow"&&Player.Jobs.Contains(job)){
            if(Player.Jobs[0]==job&&Player.Work>0)return Refuse("Mit dieser Aussaat hast du schon begonnen.","taken");
            if(Player.Jobs.Count(j=>SameWork(j,tool,siteId))>1)return Refuse("An diesem Beet stehen weitere Aufträge von dir. Ein Beet bleibt in einer Hand.","taken");
        }else if(Player.Jobs.Any(j=>SameWork(j,tool,siteId)))return Refuse(CoopJob(tool)?"Diese Stallarbeit hast du selbst eingeplant.":"Dieses Ziel hast du selbst eingeplant.","taken");
        foreach(var other in Crew)
            if(other.Body.Jobs.Any(j=>StaffTools.Contains(j.Tool)&&SameWork(j,tool,siteId)))
                return Refuse(other==w?"Bereits vorgemerkt.":$"{other.Name} ist hier bereits eingeteilt.","taken");
        var (at,start,carried)=Projection(w);
        string kit="von Hand";
        if(CanJob(tool)){
            if(PlayerUsesCan)return Refuse("Die Gießkanne ist bei dir im Einsatz. Schließe deine Wasseraufträge ab oder brich sie ab.","can");
            if(CanHolder is {} holder&&holder!=w)
                return Refuse($"Die Gießkanne ist für {holder.Name} reserviert, voraussichtlich bis {Clock((int)Math.Ceiling(Projection(holder).Minute))} Uhr.","can");
            kit="Gießkanne";
        }
        if(tool=="feed"){
            int free=F.Items["compost"]-Player.Jobs.Count(j=>j.Tool=="feed")-Crew.Sum(c=>c.Body.Jobs.Count(j=>j.Tool=="feed"));
            if(free<1)return Refuse("Kein freier Kompost. Deine eigenen Aufträge haben Vorrang.","compost");
            kit="Kompost";
        }
        if(tool=="hen_feed"){
            var trough=Coop(siteId)!;
            if(F.Items["wheat"]-FodderPromised(siteId)<trough.Need-trough.Feed)
                return Refuse("Das Hühnerfutter ist schon für einen anderen Stall vorgemerkt. Deine eigenen Aufträge haben Vorrang.","fodder");
            kit="Hühnerfutter";
        }
        if(tool=="sow")kit=$"{StrainName(job.Line)} · {Portions(job.SeedCost)}";
        if(tool=="hen_collect"){
            // Eggs are taken as far as the crate has room. The store must hold the whole nest, as for the owner.
            bool wheel=w.Wheel||WheelFree&&MayWheel(w);
            var nest=Coop(siteId)!;
            int limit=wheel?BarrowLimit:StaffHand(w),eggs=StaffEggs(nest);
            if(nest.Eggs.Count-(Capacity-Stock) is >0 and var lacking)return Refuse(lacking==1?"Im Lager fehlt 1 Platz.":$"Im Lager fehlen {lacking} Plätze.","store");
            if(carried>=limit)return Refuse($"Die Erntekiste von {first} ist dann voll. Erst wird eingelagert.","load");
            kit=(wheel?"Schubkarre":"Erntekiste")+(limit-carried<eggs?$" · {limit-carried} von {eggs} Eiern":"");
        }else if(CropJob(tool)){
            int units=ReadyLoad(job).units;
            bool wheel=w.Wheel||WheelFree&&MayWheel(w);
            int limit=wheel?BarrowLimit:StaffHand(w);
            if(units>limit)
                return Refuse($"{units} Stück passen nicht in die Erntekiste ({limit} Stück). "+
                    (!HasBarrow?$"Eine Schubkarre fasst {BarrowLimit}.":!MayWheel(w)?$"Die Schubkarre verlangt {FieldName("trade")} Stufe 1. Eine Fortbildung hilft.":
                        WheelHolder is {} user?$"Die Schubkarre ist bei {user.Name}.":"Die Schubkarre ist bei dir im Einsatz."),"load");
            if(units-(Capacity-Stock) is >0 and var missing)return Refuse(missing==1?"Im Lager fehlt 1 Platz.":$"Im Lager fehlen {missing} Plätze.","store");
            if(carried+units>limit)return Refuse($"Die Erntekiste von {first} ist dann voll. Erst wird eingelagert.","load");
            kit=wheel?"Schubkarre":"Erntekiste";
        }else if(carried>0){
            if(Map.Find(at,Home.Door) is not {} drop)return Refuse("Kein Zugang zum Haus.","path");
            start+=(PathSeconds(at,drop)+StoreSeconds(w))*ClockRate;at=Home.Door;
        }
        if(Map.Find(at,job.Goal) is not {} path)return Refuse("Kein Zugang zu diesem Ziel.","path");
        double seconds=PathSeconds(at,path);
        if(CanJob(tool)&&S.Water.Can<StaffWater(job)&&S.Water.Well>0){
            if(Map.Find(at,Well.Door) is not {} there||Map.Find(Well.Door,job.Goal) is not {} back)return Refuse("Kein Zugang zum Brunnen.","path");
            seconds=PathSeconds(at,there)+1+PathSeconds(Well.Door,back);
        }
        double end=start+(seconds+Length(job)/StaffRate(w,job))*ClockRate,home=0;
        if(LoadJob(tool)){
            if(Map.Find(job.Goal,Home.Door) is not {} way)return Refuse("Kein Zugang vom Ziel zum Haus.","path");
            home=(PathSeconds(job.Goal,way)+StoreSeconds(w))*ClockRate;
        }
        if(end+home>w.Until)
            return Refuse($"Das dauert bis etwa {Clock((int)Math.Ceiling(end+home))} Uhr. Die Schicht von {first} endet um {Clock(w.Until)} Uhr.","time");
        if(StaffImplement(w,job) is {} card)kit+=$" · {card.Name} +{card.Implement!.Percent} %";
        return new(w.Name,true,"",start,end,Euro.Round(w.Rate*(decimal)((end-start)/60)),kit);
    }
    public Result AssignStaff(string key,string tool,int siteId){
        var q=QuoteStaff(key,tool,siteId);
        if(!q.Ok)return No(q.Reason);
        var w=Employee(key)!;
        var job=tool=="sow"?PlannedSowing(siteId)!:StaffJob(tool,By(siteId)!);
        if(tool=="sow"){
            // The owner's own order leaves the owner's list unchanged. Its seed stays reserved with the employee.
            var head=Player.Jobs.FirstOrDefault();
            Player.Jobs.Remove(job);
            if(head!=Player.Jobs.FirstOrDefault()){Player.Road.Clear();Player.Work=0;}
            SecureLoad();
        }
        Enlist(w,job);
        return Yes($"{w.Name}   ·   {StaffJobTitle(job)}   ·   etwa {Clock((int)q.Start)} bis {Clock((int)Math.Ceiling(q.End))} Uhr   ·   Lohnanteil {Euro.Show(q.Cost)}   ·   {q.Kit}");
    }
    // The player's own list is the farm's order book. Suitable open orders change hands exactly as they were placed.
    public Result HandOver(string key){
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");
        if(!w.OnDuty||F.Minutes>=w.Until)return No($"{w.Name} ist nicht im Dienst · {StaffStatus(w)}.");
        var mine=Player.Jobs;
        var original=mine.ToList();
        var head=original.FirstOrDefault();
        bool begun=Player.Work>0;
        var offered=original.Skip(begun?1:0).Where(j=>StaffTools.Contains(j.Tool)).ToList();
        if(offered.Count==0)return No("In deiner Auftragsliste steht keine Arbeit, die Personal übernehmen kann.");
        bool Spare(TaskOrder j)=>j.Tool=="fill"&&!(begun&&j==head);
        // Take them out first, so that the watering can and the claim on each bed can change hands.
        mine.RemoveAll(offered.Contains);
        if(!mine.Any(j=>j.Tool is "water" or "roots" or "hen_water"))mine.RemoveAll(Spare);
        List<TaskOrder> taken=[];
        string why="";
        void Refuse(string reason){if(why=="")why=reason;}
        // A bed or tree with several orders stays in one hand.
        var single=offered.GroupBy(j=>j.Id).Where(g=>g.Count()==1).Select(g=>g.First()).ToList();
        if(single.Count<offered.Count)Refuse("Mehrere Aufträge am selben Ziel bleiben bei dir.");
        // The watering can changes hands for all watering or not at all.
        var watering=single.Where(j=>CanJob(j.Tool)).ToList();
        if(watering.Count<offered.Count(j=>CanJob(j.Tool)))watering.Clear();
        foreach(var job in watering){
            var q=QuoteStaff(w,job);
            if(q.Ok){Enlist(w,job);taken.Add(job);continue;}
            Refuse(q.Reason);
            w.Body.Jobs.RemoveAll(taken.Contains);taken.Clear();
            break;
        }
        foreach(var job in single.Where(j=>!CanJob(j.Tool))){
            var q=QuoteStaff(w,job);
            if(q.Ok){Enlist(w,job);taken.Add(job);}else Refuse(q.Reason);
        }
        var rest=original.Where(j=>!taken.Contains(j)).ToList();
        if(taken.Any(j=>CanJob(j.Tool)))rest.RemoveAll(Spare);
        mine.Clear();mine.AddRange(rest);
        if(head!=mine.FirstOrDefault()){Player.Road.Clear();Player.Work=0;}
        SecureLoad();Settle(w);Revision++;
        if(taken.Count==0)return No(why);
        int left=offered.Count-taken.Count;
        return Yes($"{taken.Count} {(taken.Count==1?"Auftrag":"Aufträge")} an {w.Name} übergeben"+
            (left>0?$"   ·   {left} {(left==1?"bleibt":"bleiben")} bei dir: {why}":""));
    }
    void Enlist(Worker w,TaskOrder job){
        if(w.Body.Jobs.Count==0)w.Began=F.Minutes;
        if(LoadJob(job.Tool)&&!w.Wheel&&WheelFree&&MayWheel(w))w.Wheel=true;
        w.Body.Jobs.Add(job);Revision++;
    }
    static bool Duty(Worker w,string tool)=>(w.Duties>>Array.IndexOf(StaffTools,tool)&1)!=0&&Level(w,Demand(tool).Field)>=Demand(tool).Level;
    // Said once a day for each stable: an employee stands ready, but feed or water has run out.
    void StableShort(Worker w){
        foreach(var f in S.Flocks){
            if(f.Birds.Count==0||By(f.Id) is not {Owner:0})continue;
            string text=Duty(w,"hen_feed")&&f.Feed<f.Need&&F.Items["wheat"]<f.Need-f.Feed?
                "Für den Hühnerstall fehlt Hühnerfutter. Das Personal kann erst füttern, wenn du nachgekauft hast.":
                Duty(w,"hen_water")&&f.Water<f.Need&&S.Water.Can+S.Water.Well<f.Need-f.Water?
                "Für die Tränke im Hühnerstall fehlt Wasser. Kanne und Brunnen reichen nicht.":"";
            if(text!=""&&!Notices.Any(n=>n.Day==F.Day&&n.Site==f.Id&&n.Text==text))AddNotice(text,BulletinKind.Warning,f.Id,"crew");
        }
    }
    void Dispatch(Worker w){
        var a=w.Body;
        if(!w.Auto||!w.OnDuty||F.Minutes>=w.Until||a.Jobs.Count>0)return;
        StableShort(w);
        var at=a.Next??a.At;
        // The highest level first, by the person's own level where one is set. Within a level animals come before crops,
        // water and care, then the nearest place.
        foreach(var task in OpenStaffTasks().Where(t=>t.Holder==""&&t.Wanted&&Array.IndexOf(StaffOrder,t.Tool)>=0&&
                (w.Load==null||LoadJob(t.Tool))&&Duty(w,t.Tool))
            .OrderBy(t=>RankFor(w,t)).ThenBy(t=>Array.IndexOf(StaffOrder,t.Tool))
            .ThenBy(t=>By(t.Site)!.Door is var d?Math.Max(Math.Abs(d.X-at.X),Math.Abs(d.Z-at.Z)):0).ThenBy(t=>t.Site)){
            var job=StaffJob(task.Tool,By(task.Site)!);
            if(!QuoteStaff(w,job).Ok)continue;
            Enlist(w,job);
            return;
        }
    }
    // All jobs end here. The harvest already in the crate still goes home.
    void StandDown(Worker w){
        var a=w.Body;
        a.Jobs.Clear();a.Work=0;w.Way.Clear();
        if(w.Load!=null)a.Jobs.Add(HomeRun());
        w.Began=F.Minutes;
        Settle(w);Revision++;
    }
    void Settle(Worker w){
        if(w.Wheel&&w.Load==null&&!w.Body.Jobs.Any(j=>LoadJob(j.Tool)||j.Tool=="deliver"))w.Wheel=false;
    }
    // A sowing an employee leaves behind is done by nobody else. Its seed is free again, and the owner hears it once.
    void Unsown(Worker w,IEnumerable<TaskOrder> left){
        var beds=left.Where(j=>j.Tool=="sow").Select(j=>j.Id).ToList();
        if(beds.Count>0)AddNotice($"{w.Name} schafft die Aussaat an {Beds(beds)} nicht mehr. Die Saat ist wieder frei. Plane die Aussaat neu, wenn sie noch kommen soll.",
            BulletinKind.Warning,beds[0],"crew");
    }
    public Result StopStaff(string key){
        if(Employee(key) is not {} w||!w.Body.Jobs.Any(j=>StaffTools.Contains(j.Tool)))return No("Keine offenen Aufträge.");
        int n=w.Body.Jobs.Count(j=>StaffTools.Contains(j.Tool));
        bool sowing=w.Body.Jobs.Any(j=>j.Tool=="sow");
        StandDown(w);w.Auto=false;
        w.Mood=Math.Max(0,w.Mood-(w.Card.Trait=="gelassen"?1:3));
        return Yes($"{n} {(n==1?"Auftrag":"Aufträge")} von {w.Name} gestoppt. Gießkanne und Geräte sind wieder frei."+
            (w.Load!=null?" Die Ernte wird noch eingelagert.":"")+(sowing?" Die geplante Aussaat ist verworfen, die Saat ist wieder frei.":"")+
            " Schalte die selbstständige Arbeit wieder ein, wenn es weitergehen soll.");
    }

    // A newly reached qualification is switched on at once. The owner may switch it off again.
    static void Qualify(Worker w,string field,int before){
        for(int i=0;i<StaffTools.Length;i++){
            var need=Demand(StaffTools[i]);
            if(need.Field==field&&before<need.Level&&Level(w,field)>=need.Level)w.Duties|=1<<i;
        }
    }
    void Train(Worker w,string field){
        int level=Level(w,field);
        int points=w.Practice[field]=w.Practice.GetValueOrDefault(field)+(w.Card.Trait=="lernfreudig"?2:1);
        // Practice leads to "erfahren". Beyond that a course is needed.
        if(PracticeGoal(level)==0||points<PracticeGoal(level))return;
        w.Skill[field]=level+1;w.Practice[field]=0;Qualify(w,field,level);
        AddNotice($"{w.Name} ist jetzt {LevelNames[level+1]} in {FieldName(field)}.",BulletinKind.Farm,0,"crew");
    }

    void StepCrew(double dt){
        StepMira();
        if(S.Staff is not {} book||book.Crew.Count==0)return;
        AdoptStaff();
        bool look=(int)(F.Minutes/5)!=(int)((F.Minutes+dt*ClockRate)/5);
        if(look)AgeTasks();
        List<Worker>? started=null;
        foreach(var w in book.Crew){
            if(w.Left)continue;
            if(!w.OnDuty&&w.Seen<F.Day&&PlannedShift(w,F.Day) is {} plan&&F.Minutes>=plan.Start){
                BeginShift(w,plan);
                if(w.OnDuty)(started??=[]).Add(w);
            }
            if(!w.OnDuty)continue;
            bool closing=F.Minutes>=w.Until;
            if(closing)CloseShift(w);
            if(!w.OnDuty)continue;
            if(!closing&&look&&w.Body.Jobs.Count==0&&w.Body.Next==null)Dispatch(w);
            if(!closing&&look)UrgeOvertime(w);
            StepWorker(w,dt);
            Settle(w);
        }
        if(started!=null)Delegate(started);
    }
    // A foreman on duty hands the owner's planned work to the staff whose shift began, at the foreman's own start to
    // everyone on duty. The colleagues' shifts are filled first, the foreman takes the rest. Each shift begins once,
    // so a reload never hands the same plan out twice.
    void Delegate(List<Worker> started){
        if(Foreman is not {OnDuty:true} lead||F.Minutes>=lead.Until)return;
        bool Open(TaskOrder j)=>StaffTools.Contains(j.Tool);
        if(!Player.Jobs.Any(Open))return;
        var crew=(started.Contains(lead)?Crew.ToList():started).Where(w=>w.OnDuty&&F.Minutes<w.Until)
            .OrderBy(w=>w==lead).ThenByDescending(w=>w.Until).ThenBy(w=>w.Key).ToList();
        List<string> parts=[];
        int total=0;
        foreach(var w in crew){
            int had=w.Body.Jobs.Count;
            HandOver(w.Key);
            int got=w.Body.Jobs.Count-had;
            if(got>0){parts.Add($"{w.Name.Split(' ')[0]} {got}");total+=got;}
            if(!Player.Jobs.Any(Open))break;
        }
        if(total==0)return;
        int left=Player.Jobs.Count(Open);
        AddNotice($"{lead.Name} verteilt {total} {(total==1?"Auftrag":"Aufträge")} aus deinem Arbeitsplan · {string.Join(", ",parts)}"+
            (left>0?$" · {left} {(left==1?"bleibt":"bleiben")} bei dir":"")+".",BulletinKind.Farm,0,"crew");
    }
    void Drop(Worker w){
        w.Body.Jobs.RemoveAt(0);w.Body.Work=0;w.Way.Clear();w.Began=F.Minutes;Revision++;
    }
    void StepWorker(Worker w,double dt){
        var a=w.Body;
        if(a.Next is Cell next){
            double t=Map.Cost(a.At,next),used=Math.Min(dt,(1-a.Alpha)*t);
            a.Alpha+=used/t;a.Metres+=used/t*Map.Distance(a.At,next);
            if(a.Alpha<1-1e-8)return;
            a.At=next;a.Next=null;a.Alpha=0;
            Traffic(a,next);
            dt-=used;
        }
        if(a.Jobs.Count==0)return;
        var j=a.Jobs[0];
        if(w.Load!=null&&!LoadJob(j.Tool)&&j.Tool!="deliver"){
            a.Jobs.Insert(0,HomeRun());w.Way.Clear();a.Work=0;return;
        }
        if(StaffTools.Contains(j.Tool)&&a.Work==0){
            // Checked on the way and once more before the first move of the hand.
            bool open=StaffJobOpen(j)&&(j.Tool!="feed"||F.Items["compost"]>Player.Jobs.Count(p=>p.Tool=="feed"));
            if(open&&CropJob(j.Tool)&&ReadyLoad(j).units is var units&&(units>Capacity-Stock||LoadUnits(w)+units>StaffLimit(w)))open=false;
            if(open&&j.Tool=="hen_collect"&&(Coop(j.Id)!.Eggs.Count>Capacity-Stock||LoadUnits(w)>=StaffLimit(w)))open=false;
            if(!open&&j.Tool=="sow")AddNotice($"{w.Name} lässt die Aussaat an Beet {j.Id} aus. "+(F.Find(j.Id) is {Crop:""}?
                "Die Saat aus diesem Posten ist nicht mehr vorrätig.":"Das Beet ist nicht mehr frei."),BulletinKind.Warning,j.Id,"crew");
            if(!open){Drop(w);return;}
        }
        if(j.Tool is "water" or "roots" or "hen_water"&&S.Water.Well>0&&S.Water.Can<StaffWater(j)){
            a.Jobs.Insert(0,new("fill",Well.Door,Well.Id));w.Way.Clear();a.Work=0;return;
        }
        if(a.At!=j.Goal){
            if(w.Way.Count==0){
                if(Map.Find(a.At,j.Goal) is not {} route){
                    Unsown(w,a.Jobs);
                    StandDown(w);
                    AddNotice($"{w.Name} findet keinen Zugang. Die Aufträge sind wieder offen.",BulletinKind.Warning,j.Id,"crew");
                    return;
                }
                w.Way=route;
            }
            a.Next=w.Way[0];w.Way.RemoveAt(0);
            if(dt>1e-8)StepWorker(w,dt);
            return;
        }
        a.Work+=dt*StaffRate(w,j);
        if(a.Work+1e-8<Length(j))return;
        int previous=S.Lots.Count,health=F.Health;
        var sources=j.Tool=="deliver"&&w.Load!=null?w.Load.Select(id=>FindLot(id)?.Source??0).ToArray():[];
        bool crossed=j.Tool=="harvest"&&F.Find(j.Id) is {} pods&&PollenOf(pods)!=null;
        Result result;
        if(j.Tool=="deliver"){
            int n=LoadUnits(w);w.Load=null;
            result=Yes($"{w.Name} hat {n} Stück am Haus eingelagert.");
        }else result=CostedStep(a,j);
        if(result.Ok&&crossed)AddNotice($"{w.Name} hat das bestäubte Beet {j.Id} frisch geerntet. Die Kreuzung ist verworfen.",BulletinKind.Farm,j.Id,"crew");
        // The farm keeps the experience. The owner's own strength is not spent by employees.
        F.Health=health;
        a.Jobs.RemoveAt(0);a.Work=0;w.Way.Clear();Revision++;
        if(result.Ok&&StaffTools.Contains(j.Tool)){
            a.Stain(j,F.Find(j.Id)?.Soil.Moisture??S.Water.OpenGround);
            if(LoadJob(j.Tool)&&S.Lots.Count>previous){
                w.Load??=[];
                for(int i=previous;i<S.Lots.Count;i++)w.Load.Add(S.Lots[i].Id);
            }
            S.Staff!.Tasks++;
            Train(w,Demand(j.Tool).Field);
        }else if(j.Tool=="deliver"&&MayWheel(w))Train(w,"trade");
        if(j.Tool!="fill"){
            // Fetching water belongs to the watering that follows.
            double minutes=Math.Max(0,F.Minutes-w.Began);
            w.Busy+=minutes;w.Began=F.Minutes;
            decimal amount=Euro.Round(w.Rate*(decimal)minutes/60m);
            if(amount>0&&j.Tool!="deliver")LabourDone(j.Id,amount);
            else if(amount>0&&sources.Length>0)
                foreach(var part in sources.GroupBy(x=>x))LabourDone(part.Key,Euro.Round(amount*part.Count()/sources.Length));
        }
        if(!result.Ok&&CanJob(j.Tool))a.Jobs.RemoveAll(x=>CanJob(x.Tool));
        if(a.Jobs.Count>0)return;
        if(F.Minutes<w.Until)Dispatch(w);
        if(a.Jobs.Count==0&&w.Load!=null)a.Jobs.Add(HomeRun());
    }
    // After the end of the shift a step that has begun may end and goods still go home.
    void CloseShift(Worker w){
        var a=w.Body;
        int keep=a.Jobs.Count>0&&(a.Work>0||a.Jobs[0].Tool=="deliver")?1:0;
        if(a.Jobs.Count>keep){
            Unsown(w,a.Jobs.Skip(keep));
            a.Jobs.RemoveRange(keep,a.Jobs.Count-keep);
            if(keep==0){a.Work=0;w.Way.Clear();}
            Revision++;
        }
        if(a.Jobs.Count==0){
            if(w.Load!=null)a.Jobs.Add(HomeRun());
            else if(a.Next==null){
                w.Until=w.From=0;w.Began=0;a.At=Home.Door;Settle(w);Revision++;
                AddNotice($"{w.Name} hat die Schicht beendet.",BulletinKind.Farm,0,"crew");
            }
        }
    }
    // Night, dismissal and resignation end everything at once. Goods in the crate already count in the store.
    void Recall(Worker w){
        var a=w.Body;
        if(!w.OnDuty&&a.Jobs.Count==0&&w.Load==null&&!w.Wheel)return;
        Unsown(w,a.Jobs);
        a.Jobs.Clear();a.Work=0;a.At=Home.Door;a.Next=null;a.Alpha=0;w.Way.Clear();w.Load=null;w.Wheel=false;
        w.Until=w.From=0;w.Began=0;Revision++;
    }

    // A changed map never leaves an employee inside a wall or with a job at a site that is gone.
    void StaffRerouted(){
        if(S.Staff is not {} book)return;
        foreach(var w in book.Crew){
            var a=w.Body;var head=a.Jobs.FirstOrDefault();
            w.Way.Clear();
            a.Jobs.RemoveAll(j=>StaffTools.Contains(j.Tool)&&(By(j.Id) is not {} site||site.Door!=j.Goal));
            if(head!=a.Jobs.FirstOrDefault())a.Work=0;
            if(a.Next is Cell step&&!Map.Edge(a.At,step)){a.Next=null;a.Alpha=0;}
            if(!Map.Free(a.At)){a.At=Home.Door;a.Next=null;a.Alpha=0;a.Work=0;}
            Settle(w);
        }
    }

    // Structure only. A condition that the day may change is checked when the work begins, never here.
    internal bool ValidStaff(){
        if(S.Staff is not {} book)return true;
        if(book.Crew==null||book.Payroll==null||book.Crew.Count>Applicant.All.Count||book.Payroll.Count>PayrollLimit||
           book.Hires<book.Crew.Count||book.Shifts<0||book.Tasks<0||book.Courses<0||Crew.Count()>CrewLimit||
           book.Rules is <0 or >StaffRules||book.Mira is <0 or >127||book.MiraDay<0||book.MiraDay>F.Day)return false;
        int last=0;
        foreach(var p in book.Payroll){
            if(p==null||p.Day<Math.Max(1,last)||p.Day>F.Day||Applicant.Find(p.Who)==null||p.Minutes is <0 or >480||
               !Euro.Valid(p.Amount)||p.Amount<=0||p.Amount>1000||
               p.Kind is not ("Schicht" or "Krank" or "Urlaub" or "Abfindung" or "Prämie" or "Fortbildung" or "Überstunden"))return false;
            last=p.Day;
        }
        if(book.Crew.Count(w=>w?.Lead==true)>1)return false;
        if(book.Ranks is {} ranks&&ranks.Any(r=>!WorkAreas.Contains(r.Key)||r.Value is <1 or >6))return false;
        if(book.Crew.Any(w=>w?.Ranks is {} own&&own.Any(r=>!WorkAreas.Contains(r.Key)||r.Value is <1 or >6)))return false;
        if(book.Crew.Any(w=>w!=null&&(w.Urged<0||w.Urged>F.Day)))return false;
        if(book.Pins is {} pinned&&(pinned.Count>PinLimit||pinned.Any(p=>!ValidTaskKey(p.Key)||p.Value is <1 or >6)))return false;
        if(book.Waits is {} waiting&&(waiting.Count>512||waiting.Any(p=>!ValidTaskKey(p.Key)||p.Value is <=0 or >100000)))return false;
        HashSet<string> keys=[];HashSet<int> sites=[],carried=[];HashSet<(int,string)> stalls=[];
        int wheels=0,cans=0;
        foreach(var w in book.Crew){
            if(w==null||w.Key==null||Applicant.Find(w.Key) is not {} card||!keys.Add(w.Key)||w.Body is not {} a||w.Way==null||
               w.Skill==null||w.Practice==null||a.Jobs==null)return false;
            if(a.Id!=10+card.Number||a.Name!=card.Name||a.Wallet!=0||a.Visits!=0||a.Shopping!=null||a.LastPay!=null||
               a.Dispatch!=null||a.Rest!=0||a.SoilMarks is <0 or >100||!double.IsFinite(a.Metres)||a.Metres<0||
               !double.IsFinite(a.Work)||a.Work<0||!double.IsFinite(a.Alpha)||!a.At.Inside||!Map.Free(a.At))return false;
            if(!Enum.IsDefined(w.Kind)||!Euro.Valid(w.Rate)||w.Rate<1||w.Rate>RateCeiling||w.Since<1||w.Since>F.Day||
               w.Raises is <0 or >40||w.Duties<0||w.Duties>=1<<StaffTools.Length||w.Mood is <0 or >100||
               w.Content is <0 or >100||w.Sour is <0 or >3||w.Paid<0||w.Paid>F.Day||w.Seen<0||w.Seen>F.Day||
               w.Holidays is <0 or >6||w.Sick<0||w.Sick>F.Day+3||!double.IsFinite(w.Busy)||w.Busy is <0 or >1440||
               !double.IsFinite(w.Began)||w.Began is <0 or >1440)return false;
            if(w.Skill.Count!=StaffFields.Length||!StaffFields.All(f=>w.Skill.TryGetValue(f,out int n)&&n is >=0 and <=5)||
               !w.Practice.All(e=>StaffFields.Contains(e.Key)&&e.Value is >=0 and <=1000)||
               w.Focus!=null&&(!StaffFields.Contains(w.Focus)||Level(w,w.Focus)<3))return false;
            if(w.Lead&&(w.Left||LeadBlock(w)!=""))return false;
            if(w.Left){
                if(w.Gone<1||w.Gone>F.Day||w.Days!=0||w.Start!=0||w.Booked!=null||w.Off!=null||w.Wish!=0||w.Study!=null||
                   w.OnDuty||a.Jobs.Count!=0||w.Load!=null||w.Wheel)return false;
            }else if(w.Gone!=0||!ValidPlan(w.Kind,w.Days,w.Start))return false;
            if(w.Booked is {} b&&(w.Kind!=Contract.Aushilfe||b.Day<F.Day||b.Day>F.Day+1||b.Start is <300 or >1200||b.Start%5!=0&&b.Day!=F.Day||
               b.Minutes is <120 or >360||b.Minutes%30!=0||b.Start+b.Minutes>1320))return false;
            if(w.Study is {} c&&(!StaffFields.Contains(c.Field)||c.Until<F.Day||c.Until>F.Day+3||Level(w,c.Field)>=5))return false;
            if(w.Wish!=0&&(w.Wish<=F.Day||w.Wish>F.Day+10||w.Kind==Contract.Aushilfe))return false;
            if(w.Off is {} off&&(off.Count is <1 or >6||off.Distinct().Count()!=off.Count||off.Any(d=>d<F.Day||d>F.Day+14)||w.Kind==Contract.Aushilfe))return false;
            if(w.Until is <0 or >1320||w.From<0||w.From>w.Until)return false;
            if(!w.OnDuty){
                if(w.From!=0||a.Jobs.Count!=0||w.Load!=null||w.Wheel||w.Way.Count!=0||a.Next!=null||a.Alpha!=0||a.Work!=0)return false;
                continue;
            }
            if(w.Paid!=F.Day||w.Seen!=F.Day||a.Jobs.Count>WorkLimit)return false;
            if(a.Next is Cell p?!Map.Edge(a.At,p)||a.Alpha is <0 or >=1:a.Alpha!=0)return false;
            if(a.Work!=0&&(a.Next!=null||a.Jobs.Count==0||a.Jobs[0].Goal!=a.At||a.Work>=Length(a.Jobs[0])))return false;
            foreach(var j in a.Jobs){
                if(j.Tool=="fill"){if(j!=new TaskOrder("fill",Well.Door,Well.Id))return false;continue;}
                if(j.Tool=="deliver"){if(j!=HomeRun())return false;continue;}
                if(!StaffTools.Contains(j.Tool)||By(j.Id) is not {Owner:0} site||
                   (j.Tool=="sow"?!Content.Crop(j.K)||!Planting.Valid(j.Density)||j.Line<0||
                       j!=new TaskOrder("sow",site.Door,site.Id,j.K){Density=j.Density,Line=j.Line}:
                       j with{WaterTarget=null,DoseLitres=null}!=new TaskOrder(j.Tool,site.Door,site.Id))||
                   j.Tool!="water"&&(j.WaterTarget!=null||j.DoseLitres!=null)||j.WaterTarget is <0 or >=100||
                   j.DoseLitres!=null&&(j.WaterTarget!=null||!Irrigation.ValidDose(j.DoseLitres)))return false;
                // One actor per bed or tree. At a stable each task has one actor.
                if(site.Kind=="coop"||CoopJob(j.Tool)){
                    if(site.Kind!="coop"||!CoopJob(j.Tool)||Coop(j.Id)==null||!stalls.Add((j.Id,j.Tool)))return false;
                }else if(!sites.Add(j.Id)||(site.Kind=="apple"?j.Tool is not ("pick" or "roots")||Fruit(j.Id)==null:
                    !site.Grows||j.Tool is "pick" or "roots"||F.Find(j.Id)==null))return false;
            }
            if(a.Jobs.Any(j=>CanJob(j.Tool))&&++cans>1)return false;
            if(w.Way.Count>0){
                if(a.Jobs.Count==0||w.Way.Count>Cell.Count)return false;
                Cell at=a.Next??a.At;HashSet<Cell> seen=[at];
                foreach(var step in w.Way){
                    if(!seen.Add(step)||!Map.Edge(at,step))return false;
                    at=step;
                }
                if(at!=a.Jobs[0].Goal)return false;
            }
            if(w.Load is {} load){
                if(load.Count is <1 or >BarrowLimit||LoadUnits(w)>BarrowLimit)return false;
                foreach(int id in load)
                    if(!carried.Add(id)||FindLot(id) is not {Store:0,HeldSince:0}||Carried(id))return false;
            }
            if(w.Wheel&&(!HasBarrow||!MayWheel(w)||++wheels>1||w.Load==null&&!a.Jobs.Any(j=>LoadJob(j.Tool)||j.Tool=="deliver")))return false;
        }
        return true;
    }
}
