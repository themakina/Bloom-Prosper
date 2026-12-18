using Bloom;
namespace Tal;

public sealed record GardenStop(TaskOrder Job,IReadOnlyList<Cell> Steps,int Detour,
    double Metres,double Minutes,decimal Draw,decimal Applied,decimal Missing)
{
    public string Goods {get;init;}="";
    public int Refills {get;init;}
    public int Drops {get;init;}
    public int Picked {get;init;}
    public int LeftStanding {get;init;}
    public int Carrying {get;init;}
    public int Tour {get;init;}
    public int Unloaded {get;init;}
    public IReadOnlyList<Cell> Homeward {get;init;}=Array.Empty<Cell>();
}

public sealed record HarvestEstimate(int Limit,decimal Price,int Storage,IReadOnlyList<GardenStop> Stops)
{
    public int Trips {get;}=Stops.Sum(x=>x.Drops);
    public int Quantity {get;}=Stops.Sum(x=>x.Unloaded);
    public int Standing {get;}=Stops.Sum(x=>x.LeftStanding);
    public double Metres {get;}=Stops.Sum(x=>x.Metres);
    public double Minutes {get;}=Stops.Sum(x=>x.Minutes);
}

/// A draft can adjust the dose of an issued watering order. It cannot create an order,
/// duplicate seeds or rewrite a destination. Walking to a well is a projection until Step runs.
public sealed class GardenRun
{
    readonly Valley farm;
    readonly WayMap map;
    readonly TaskOrder[] original;
    readonly int locked;
    readonly (int day,double minute,Cell at,Cell? next,double alpha,double work,decimal can,decimal well,int revision) stamp;
    readonly List<TaskOrder> plan;
    public IReadOnlyList<GardenStop> Stops {get;private set;}
    public IReadOnlyList<HarvestEstimate> Options {get;private set;}=Array.Empty<HarvestEstimate>();
    public bool CanTrim=>Stops.Where((s,i)=>s.LeftStanding>0&&CanChange(i)).Any();
    public double Metres=>Stops.Sum(x=>x.Metres);
    public double Minutes=>Stops.Sum(x=>x.Minutes);
    public double InitialMinutes {get;}
    public decimal Missing=>Stops.Sum(x=>x.Missing);
    public bool Changed=>!plan.SequenceEqual(original);
    public bool CrossesNight=>stamp.minute+Minutes>=1440;
    public bool CanChange(int i)=>i>=locked&&i<plan.Count&&plan[i].Tool is not ("fill" or "deliver");
    public bool CanSwap(int i,int j)=>CanChange(i)&&CanChange(j)&&Math.Abs(i-j)==1&&plan[i].Tool==plan[j].Tool;
    public bool CanSuggest=>Enumerable.Range(0,plan.Count).Any(i=>CanSwap(i,i+1))&&Missing==0&&!CrossesNight&&!Stops.Any(s=>s.LeftStanding>0);
    static (int,double,Cell,Cell?,double,double,decimal,decimal,int) Stamp(Valley v)=>
        (v.F.Day,v.F.Minutes,v.Player.At,v.Player.Next,v.Player.Alpha,v.Player.Work,v.S.Water.Can,v.S.Water.Well,v.Revision);
    public bool Current(Valley v)=>v==farm&&map==v.Map&&Stamp(v)==stamp&&v.Player.Jobs.SequenceEqual(original);
    public static bool Suitable(Valley v)=>v.Player.Jobs.Count>0&&v.Player.Jobs.All(j=>
        j.Tool is "hoe" or "sow" or "feed" or "weed" or "water" or "roots" or "fill" or "harvest" or "pick" or "deliver");
    public static GardenRun? Begin(Valley v){
        if(!Suitable(v))return null;
        var run=new GardenRun(v);
        return run.Stops.Count==run.plan.Count?run:null;
    }
    internal static IReadOnlyList<GardenStop>? Preview(Valley v,List<TaskOrder> draft){
        if(v.Player.Jobs.Count!=0||v.Player.Next!=null)return null;
        return new GardenRun(v,draft).Stops is {} stops&&stops.Count==draft.Count?stops:null;
    }
    GardenRun(Valley v,List<TaskOrder>? draft=null){
        farm=v;map=v.Map;stamp=Stamp(v);
        locked=stamp.next!=null||stamp.work>0||v.Player.Road.Count>0?1:0;
        original=v.Player.Jobs.ToArray();plan=draft??[..original];
        Stops=Trace(plan,false)??[];InitialMinutes=Minutes;
        if(draft==null)CompareLoads();
    }

    void CompareLoads(){
        Options=Array.Empty<HarvestEstimate>();
        if(!plan.Any(j=>j.Tool is "harvest" or "pick" or "deliver")||Stops.Count!=plan.Count)return;
        List<HarvestEstimate> estimates=[new(farm.LoadLimit,0,farm.Capacity,Stops)];
        // Same order, same starting point, no hypothetical purchases in the save.
        void Compare(int limit,decimal price,int storage){
            if(Project(plan,false,limit,storage) is {} legs)
                estimates.Add(new(limit,price,storage,legs.AsReadOnly()));
        }
        if(farm.LoadLimit==Valley.HandLimit)
            Compare(Valley.BasketLimit,Valley.BasketCost,farm.Capacity+Farm.ExtraBasketSpace);
        if(!farm.HasBarrow)Compare(Valley.BarrowLimit,Valley.BarrowPrice,farm.Capacity);
        Options=estimates.AsReadOnly();
    }

    // One trace for both preview and suggestion. A started step includes only the residual edge.
    List<GardenStop>? Trace(List<TaskOrder> draft,bool choose)=>
        Project(draft,choose,farm.LoadLimit,farm.Capacity);

    List<GardenStop>? Project(List<TaskOrder> draft,bool choose,int limit,int storage){
        List<GardenStop> legs=[];
        var here=stamp.at;
        decimal can=stamp.can,well=stamp.well;
        int load=farm.InHand,free=storage-farm.Stock,tour=1;
        double minutes=0;
        // A projected return belongs to the last job in that load. An existing
        // delivery instead has its own job, with a possibly partial path or work.
        bool Drop(){
            if(legs.Count==0||map.Find(here,farm.Home.Door) is not {} back)return false;
            var leg=legs[^1];
            double t=Valley.Duration("deliver"),m=0;
            foreach(var cell in back){
                m+=map.Distance(here,cell);t+=map.Cost(here,cell);here=cell;
            }
            legs[^1]=leg with {Homeward=back.AsReadOnly(),Unloaded=leg.Unloaded+load,Drops=leg.Drops+1,
                Metres=leg.Metres+m,Minutes=leg.Minutes+t*Valley.ClockRate};
            minutes+=t*Valley.ClockRate;load=0;tour++;
            return true;
        }
        for(int i=0;i<draft.Count;i++){
            List<Cell> path=[];
            double elapsed=0,metres=0;
            void Append(Cell next,double part){
                metres+=map.Distance(here,next)*part;
                elapsed+=map.Cost(here,next)*part;
                path.Add(next);here=next;
            }
            bool Visit(Cell goal){
                var route=map.Find(here,goal);
                if(route==null)return false;
                foreach(var cell in route)Append(cell,1);
                return true;
            }
            if(i==0&&stamp.next is {} next)Append(next,1-stamp.alpha);
            if(choose&&i>=locked&&draft[i].Tool is not ("fill" or "deliver")){
                int end=i+1;
                while(end<draft.Count&&draft[end].Tool==draft[i].Tool)end++;
                if(end>i+1){
                    var goals=new HashSet<Cell>();
                    bool packing=load>0&&draft[i].Tool=="harvest";
                    for(int k=i;k<end;k++)
                        if(packing?farm.FitsNext(draft[k],load,limit,free):farm.WaterRequired(draft[k])<=can)
                            goals.Add(draft[k].Goal);
                    var start=here;
                    if(goals.Count==0){
                        start=packing?farm.Home.Door:farm.Well.Door;
                        for(int k=i;k<end;k++)goals.Add(draft[k].Goal);
                    }
                    if(map.Nearest(start,goals) is not {} close)return null;
                    int best=draft.FindIndex(i,end-i,j=>j.Goal==close);
                    (draft[i],draft[best])=(draft[best],draft[i]);
                }
            }
            var job=draft[i];
            bool delivery=job.Tool=="deliver";
            if(load>0&&!delivery&&!farm.FitsNext(job,load,limit,free)&&!Drop())return null;
            var (key,units)=farm.ReadyLoad(job);
            if(units>free||units>limit){
                legs.Add(new(job,path.AsReadOnly(),0,metres,elapsed*Valley.ClockRate,0,0,0)
                    {Goods=key,LeftStanding=units});
                continue;
            }
            decimal need=farm.WaterRequired(job),draw=0;
            int detour=0,refills=0;
            if(job.Tool=="fill"||well>0&&can<need){
                draw=Math.Min(well,farm.S.Water.LitresPerCan-can);well-=draw;can+=draw;
                if(draw>0)refills++;
                if(job.Tool!="fill"){
                    if(!Visit(farm.Well.Door))return null;
                    detour=path.Count;
                    elapsed+=Valley.Duration("fill");
                }
            }
            // Resume the exact already selected path. Re-running A* from the next
            // cell could choose another equal-time path after a save or a turn.
            if(i==0&&farm.Player.Road.Count>0){
                foreach(var tile in farm.Player.Road){
                    if(!map.Edge(here,tile))return null;
                    Append(tile,1);
                }
                if(here!=job.Goal)return null;
            }else if(!Visit(job.Goal))return null;
            decimal give=Math.Min(need,can);
            if(job.Tool=="roots")give=decimal.Floor(give);
            can-=give;
            // The work rate changes as the day progresses. Use the same need
            // curves as Advance evaluated halfway through the remaining work.
            double work=Valley.Length(job)-(i==0?stamp.work:0);
            var body=farm.S.Body.After(minutes+elapsed*Valley.ClockRate,false);
            double half=work*.5*Valley.ClockRate/farm.PersonalRate(job,body);
            elapsed+=work/farm.PersonalRate(job,body.After(half,false));
            // Extra journeys stay attached to the same editable order.
            while(job.Tool=="water"&&need>give&&well>0){
                if(!Visit(farm.Well.Door)||!Visit(job.Goal))return null;
                decimal refill=Math.Min(well,farm.S.Water.LitresPerCan);
                refills++;draw+=refill;well-=refill;
                decimal more=Math.Min(refill,need-give);
                can=refill-more;give+=more;
                elapsed+=Valley.Duration("fill")+Valley.Length(job)/farm.PersonalRate(job,body);
            }
            int unloaded=delivery?load:0,drops=delivery?1:0,carrying=load+units;
            free-=units;
            int remaining=job.Tool=="harvest"&&farm.F.Find(job.Id) is {SquareMetres:>4,Ready:true} t?
                farm.Game.HarvestUnits(t)-units:0;
            int grip=units;
            while(remaining>0&&grip>0){
                int more=Math.Min(remaining,grip);
                if(more>free)break;
                if(carrying+more>limit){
                    if(!Visit(farm.Home.Door)||!Visit(job.Goal))return null;
                    unloaded+=carrying;carrying=0;tour++;drops++;elapsed+=Valley.Duration("deliver");
                }
                carrying+=more;units+=more;free-=more;remaining-=more;
                elapsed+=Valley.Length(job)/farm.PersonalRate(job,body);
            }
            minutes+=elapsed*Valley.ClockRate;
            legs.Add(new(job,path.AsReadOnly(),detour,metres,elapsed*Valley.ClockRate,draw,give,need-give){
                Goods=delivery?job.K:key,Picked=units,Carrying=carrying,Tour=delivery||units>0?tour:0,
                Unloaded=unloaded,Refills=refills,Drops=drops,LeftStanding=remaining
            });
            load=carrying;
            if(delivery){load=0;tour++;}
        }
        if(load>0&&!Drop())return null;
        return legs;
    }

    bool Replace(List<TaskOrder> trial,bool faster=false){
        if(!Current(farm))return false;
        // Editing can leave a partly filled basket without another compatible
        // harvest. Preserve the mandatory return even when every bed was omitted.
        if(farm.InHand>0&&trial.FirstOrDefault()?.Tool!="deliver"&&
            !farm.FitsNext(trial.FirstOrDefault(),farm.InHand,farm.LoadLimit,farm.Capacity-farm.Stock))
            trial.Insert(0,farm.ReturnToStore());
        if(Trace(trial,faster) is not {} preview)return false;
        if(faster&&(preview.Any(x=>x.Missing!=0||x.LeftStanding>0)||preview.Sum(x=>x.Picked)!=Stops.Sum(x=>x.Picked)||preview.Sum(x=>x.Minutes)>=Minutes-.005))return false;
        plan.Clear();plan.AddRange(trial);Stops=preview.AsReadOnly();CompareLoads();return true;
    }
    public bool CanDose(int index)=>CanChange(index)&&plan[index].Tool=="water"&&plan[index].PourLeft==0;
    public bool HasWatering=>Enumerable.Range(0,plan.Count).Any(CanDose);
    public bool SetWaterTarget(int target,int? index=null){
        if(target is <0 or >100||!HasWatering||index is int at&&!CanDose(at))return false;
        int? desired=target==100?null:target;
        var next=plan.Select((j,i)=>CanDose(i)&&(index==null||index==i)?j with{WaterTarget=desired,DoseLitres=null}:j).ToList();
        return Replace(next);
    }
    public bool SetLitres(decimal dose,int? index=null){
        if(!Irrigation.ValidDose(dose)||!HasWatering||index is int at&&!CanDose(at))return false;
        return Replace(plan.Select((j,i)=>CanDose(i)&&(index==null||index==i)?
            j with{WaterTarget=null,DoseLitres=dose}:j).ToList());
    }
    static TaskOrder Minimum(TaskOrder j)=>j.DoseLitres==null?j with{WaterTarget=0}:j with{DoseLitres=0};
    public decimal MinimumLitres(int i)=>farm.WaterRequired(plan[i].Tool=="water"?Minimum(plan[i]):plan[i]);
    public int Supplied=>Stops.Where((s,i)=>s.Job.Tool=="water"&&s.Applied>=MinimumLitres(i)).Count();
    // In a pure, same-day watering round all beds are equally valuable by default.
    // Pick a maximum count of complete doses. Keep the player's order on ties AND on the walk.
    // The projected visit to the well still uses the normal route and can capacity.
    public bool CanRation=>locked==0&&plan.Count>1&&!CrossesNight&&Missing>0&&plan.All(j=>j.Tool=="water");
    public bool Ration(){
        if(!CanRation||!Current(farm))return false;
        decimal left=stamp.can+stamp.well;
        var selected=new bool[plan.Count];
        foreach(int i in Enumerable.Range(0,plan.Count).OrderBy(MinimumLitres)){
            decimal dose=MinimumLitres(i);
            if(dose==0)continue;
            if(dose>left)break;
            left-=dose;selected[i]=true;
        }
        var trial=plan.Where((_,i)=>selected[i]).Select(Minimum).ToList();
        if(trial.Count==0||Trace(trial,false) is not {} preview||
            preview.Any(s=>s.Missing>0)||stamp.minute+preview.Sum(s=>s.Minutes)>=1440)return false;
        return Replace(trial);
    }
    public bool TrimToStorage()=>CanTrim&&Replace(plan.Where((j,i)=>Stops[i].LeftStanding==0||!CanChange(i)).ToList());
    public bool Suggest()=>CanSuggest&&Replace([..plan],true);
    public bool Swap(int at,int other){
        if(!CanSwap(at,other))return false;
        List<TaskOrder> next=[..plan];
        (next[at],next[other])=(next[other],next[at]);
        return Replace(next);
    }
    public bool Omit(int at){
        if(!CanChange(at))return false;
        List<TaskOrder> next=[..plan];next.RemoveAt(at);
        return Replace(next);
    }
    public Result Apply(Valley target){
        if(!Changed)return Result.No("Die Reihenfolge ist unverändert.");
        if(!Current(target)||Trace(plan,false)==null)return Result.No("Die Planung ist überholt. Bitte den Arbeitsplan neu öffnen.");
        // No assignment to Work, Next, Alpha or Road. An active head cannot have moved.
        target.SetGardenRoute(plan);
        return Result.Yes(plan.Count==0?"Offene Gartenarbeiten verworfen.":$"Gartenarbeit geplant   ·   {plan.Count} Aufträge");
    }
}

public sealed partial class Valley
{
    internal void SetGardenRoute(List<TaskOrder> jobs){
        Player.Jobs.Clear();Player.Jobs.AddRange(jobs);SecureLoad();Revision++;
    }
}
