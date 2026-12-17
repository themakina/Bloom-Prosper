using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;

namespace Tal;

public enum ConversationEnd { Pending, Delivered, Cancelled, Declined }
public sealed record Exchange(long Id,int Actor,int Seller,int Site,string Item,int Grade,int Count,
    int Day,decimal Requested,decimal Unit,string Choice,ConversationEnd Outcome)
{
    public decimal Total=>Unit*Count;
    public bool Matches(int seller,TaskOrder job)=>job.Tool=="sell"&&job.Direct&&job.Buyer==Actor&&Seller==seller&&
        Site==job.Id&&Item==job.K&&Count==job.Units&&Grade==job.Q&&Unit==job.UnitPrice;
    internal bool Valid(int day,long max)=>Id>0&&Id<=max&&Day>=1&&Day<=day&&Seller is 0 or 1&&Actor is >=2 and <=5&&
        Site>0&&Grade is >=0 and <=2&&Count is >=1 and <=Valley.CupboardSize&&Euro.Valid(Requested)&&
        Unit>0&&Euro.Valid(Unit)&&Unit<=200&&Total<=200&&Item!=null&&Valley.Produce(Item)&&
        Choice is "match" or "careful" or "middle" or "limit"&&Enum.IsDefined(Outcome);
}

public sealed class ActorMemory
{
    public long Sales,Refusals,Interrupted;
    public int Last;
    public decimal Paid;
    public List<Exchange> Recent=[];
    // Bloom Social. A conversation after broken promises leaves a bounded trace per household.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Goodwill,Talked;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Promise;
    public int Confidence=>(int)Math.Clamp(Sales-Interrupted*2-Refusals/2+Goodwill,-6,6);

    public Exchange? Recall(string item,int day)=>Recent.MaxBy(x=>(x.Item==item?40:0)+
        (x.Outcome==ConversationEnd.Delivered?12:0)+Math.Min(8,x.Count)+Math.Max(0,28-(day-x.Day)));
    internal void Remember(Exchange note){
        if(note.Outcome==ConversationEnd.Delivered){Sales++;Paid+=note.Total;}
        else if(note.Outcome==ConversationEnd.Declined)Refusals++;
        else Interrupted++;
        // A requested reliable delivery is settled by the very next handover or cancellation.
        if(Promise&&note.Outcome!=ConversationEnd.Declined){
            Promise=false;
            Goodwill=note.Outcome==ConversationEnd.Delivered?Math.Min(3,Goodwill+2):Math.Max(-3,Goodwill-1);
        }
        Last=note.Day;
        Recent.Insert(0,note);
        if(Recent.Count>12)Recent.RemoveAt(12);
    }
    internal bool Valid(int owner,int day,long max){
        if(Sales<0||Refusals<0||Interrupted<0||Sales>max||Refusals>max||Interrupted>max||
            Sales+Refusals+Interrupted>max||Paid<0||Paid>Sales*200m||Paid!=Euro.Round(Paid)||
            Goodwill is <-3 or >3||Talked<0||Talked>day||Talked==0&&(Goodwill!=0||Promise)||
            Recent is not {Count:>0 and <=12}||Recent.Count!=Math.Min(12,Sales+Refusals+Interrupted))return false;
        long previous=max+1;int stamp=day;
        foreach(var e in Recent){
            if(e==null||!e.Valid(day,max)||e.Actor!=owner||e.Outcome==ConversationEnd.Pending||e.Id>=previous||e.Day>stamp)return false;
            previous=e.Id;stamp=e.Day;
        }
        var delivered=Recent.Where(e=>e.Outcome==ConversationEnd.Delivered).ToArray();
        return Last==Recent[0].Day&&delivered.Length<=Sales&&
            Recent.Count(e=>e.Outcome==ConversationEnd.Declined)<=Refusals&&
            Recent.Count(e=>e.Outcome==ConversationEnd.Cancelled)<=Interrupted&&
            (Sales==delivered.Length?Paid==delivered.Sum(e=>e.Total):Paid>delivered.Sum(e=>e.Total));
    }
}
public sealed class IntelligenceBook
{
    public int Version=BloomDirectory.Protocol,SettingsRevision;
    public long Serial;
    public Dictionary<string,ModulePolicy> Policies=[];
    public Dictionary<int,ActorMemory> Actors=[];
    public Exchange? Pending;
    public VillagePlan? Village;
    // Later additions are optional, so an older farm keeps its exact bytes until they are used.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DemandFocus? Demand;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<NeighbourFarm>? Farms;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,HabitMemory>? Habits;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Decision>? Trail;
    internal bool Valid(State s){
        if(Demand!=null&&!Demand.Valid(s.Farm.Day)||Farms!=null&&!NeighbourFarm.Valid(Farms,s.Farm.Day)||
           Trail!=null&&!Decision.Valid(Trail,s.Farm.Day)||
           Habits!=null&&(Habits.Count is 0 or >32||Habits.Any(h=>!BloomDirectory.Key(h.Key)||h.Value==null||!h.Value.Valid(s.Farm.Day))))return false;
        if(Village!=null&&!Village.Valid(s.Farm.Day)||Version!=BloomDirectory.Protocol||Serial is <0 or >1_000_000_000||SettingsRevision<0||
           Policies==null||Policies.Count>BloomDirectory.Modules.Count||Actors is not {Count:<=4}||
           Policies.Any(x=>!BloomDirectory.Modules.ContainsKey(x.Key)||x.Value==null||!x.Value.Valid())||
           Actors.Any(x=>x.Key is <2 or >5||x.Value==null||!x.Value.Valid(x.Key,s.Farm.Day,Serial)))return false;
        var ids=new HashSet<long>();
        if(Actors.Values.SelectMany(x=>x.Recent).Any(r=>!ids.Add(r.Id)))return false;
        if(Actors.Values.Sum(m=>m.Sales+m.Refusals+m.Interrupted)+(Pending==null?0:1)>Serial)return false;
        if(Pending is not {} p)return true;
        return p.Valid(s.Farm.Day,Serial)&&p.Outcome==ConversationEnd.Pending&&p.Id==Serial&&!ids.Contains(p.Id)&&
            s.People[p.Seller].Dispatch?.Count==p.Count&&s.People[p.Seller].Jobs.Count(x=>p.Matches(p.Seller,x))==1;
    }
}

public sealed partial class Valley
{
    BloomHub? brain;
    public BloomHub Brain=>brain??=new(this);
    public ModulePolicy Policy(string module)=>S.Intelligence?.Policies.GetValueOrDefault(module)??new();
    public Result ConfigureMind(string module,ModulePolicy policy){
        if(!BloomDirectory.Key(module)||!BloomDirectory.Modules.ContainsKey(module)||policy==null||!policy.Valid())
            return No("Ungültige KI-Einstellung.");
        if(Policy(module)==policy)return Yes("Einstellung unverändert.");
        var book=S.Intelligence??=new();
        if(policy==new ModulePolicy())book.Policies.Remove(module);else book.Policies[module]=policy;
        book.SettingsRevision=book.SettingsRevision==int.MaxValue?1:book.SettingsRevision+1;
        Revision++;
        brain?.ClearAdvice();
        return Yes($"{BloomDirectory.Modules[module].Name} · Einstellung für diesen Hof gespeichert.");
    }
    public ActorMemory? Experience(int actor)=>Policy("memory").CanRead?S.Intelligence?.Actors.GetValueOrDefault(actor):null;
    public Result ForgetTalks(int actor){
        if(S.Intelligence?.Actors.Remove(actor)!=true)return No("Keine Erinnerung für diese Person.");
        Revision++;
        return Yes("Gespräche dieses Haushalts vergessen. Verkäufe und Belege bleiben erhalten.");
    }
    internal void RememberDeal(Intention intent,OptionNote option,bool declined){
        var journal=S.Intelligence??=new();
        var note=new Exchange(++journal.Serial,intent.Actor,intent.Helper?1:0,intent.Site,intent.Item,intent.Grade,intent.Count,
            F.Day,intent.Ask,option.Unit,option.Id,declined?ConversationEnd.Declined:ConversationEnd.Pending);
        if(declined)RecordOutcome(note);
        else{
            journal.Pending=note;
            Brain.Publish(new(Pulse.Accepted,note.Actor,note.Site,F.Day,note.Id));
        }
    }
    void ResolveTalk(Agent seller,TaskOrder order,bool complete){
        if(S.Intelligence?.Pending is not {} pending||!pending.Matches(seller.Id,order))return;
        S.Intelligence.Pending=null;
        RecordOutcome(pending with{Day=F.Day,Outcome=complete?ConversationEnd.Delivered:ConversationEnd.Cancelled});
    }
    void RecordOutcome(Exchange note){
        var book=S.Intelligence!;
        if(Policy("memory").CanRead){
            if(!book.Actors.TryGetValue(note.Actor,out var m))book.Actors[note.Actor]=m=new();
            m.Remember(note);
        }
        var kind=note.Outcome switch{ConversationEnd.Delivered=>Pulse.Delivered,ConversationEnd.Declined=>Pulse.Declined,_=>Pulse.Cancelled};
        Brain.Publish(new(kind,note.Actor,note.Site,F.Day,note.Id));
    }
    void NewDayInMind(){
        if(S.Intelligence==null)return;
        S.Intelligence.Village=null;S.Intelligence.Demand=null;scenic.Clear();
        // Arrivals first, so that the decisions of the new day already know them.
        NeighbourDawn();
        Brain.Dawn();
        Brain.Publish(new(Pulse.NewDay,0,0,F.Day,-(long)F.Day));
    }
}
