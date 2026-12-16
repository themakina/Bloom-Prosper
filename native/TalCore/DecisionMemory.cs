using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// Bloom Memory. Long-term memory of the player's own decisions: counts per kind of
// alternative, never amounts, people or places. Kept per farm and forgotten per decision.
public sealed class HabitMemory
{
    public Dictionary<string,int> Picks=[];
    public int Followed,Changed,Last;
    [JsonIgnore] public int Total=>Followed+Changed;
    // A habit needs three decisions and a clear majority.
    [JsonIgnore] public string? Preferred{get{
        if(Total<3)return null;
        var top=Picks.MaxBy(x=>x.Value);
        return top.Value*2>Total?top.Key:null;
    }}
    internal bool Valid(int day)=>Picks is {Count:>0 and <=8}&&Picks.All(x=>BloomDirectory.Key(x.Key)&&x.Value is >=1 and <=1_000_000)&&
        Followed>=0&&Changed>=0&&Followed+(long)Changed==Picks.Values.Sum(n=>(long)n)&&Last>=1&&Last<=day;
}

// One line of the session log. Source names who made the committed proposal, Changed marks
// an alternative the player picked instead. It is not part of a save.
public sealed record Decision(int Day,int Minute,string Action,string Native,string Choice,string Label,ReplyKind Source,bool Changed);

// The words a window shows for a decision and for the kinds of its alternatives.
public static class DecisionNames
{
    public static string Title(string action)=>action switch{
        DemandPulse.Key=>"Tagesnachfrage",NeighbourSeason.Key=>"Nachbarbetrieb",DispatchPlanner.Key=>"Verkaufstour",
        SiteOutlook.Key=>"Beetprognose",Reconciliation.Key=>"Aussprache",PlantTriage.Key=>"Pflanzensprechstunde",
        SituationAdvice.Key=>"Hofrat",NeighbourBid.Key=>"Verhandlung","dynamics.outing"=>"Dorfleben","botany.route"=>"Pflegeweg",
        "botany.nurse"=>"Beetpflege",_=>BloomDirectory.Modules.GetValueOrDefault(action.Split('.')[0])?.Name??action};
    public static string Kind(string action,string kind)=>action switch{
        DispatchPlanner.Key=>DispatchPlanner.GoalName(kind),SiteOutlook.Key=>SiteOutlook.Name(kind),
        PlantTriage.Key=>PlantTriage.Name(kind),SituationAdvice.Key=>SituationAdvice.Name(kind),_=>kind};
    public static string Source(Decision d)=>d.Changed?"Eigene Wahl":d.Source is ReplyKind.Local or ReplyKind.Cached?"Lokales Modell":"Kernregel";
}

public sealed partial class Valley
{
    static readonly IReadOnlyDictionary<string,HabitMemory> NoHabits=new Dictionary<string,HabitMemory>();
    public IReadOnlyDictionary<string,HabitMemory> Habits=>Policy("memory").CanRead&&S.Intelligence?.Habits is {} all?all:NoHabits;
    public HabitMemory? Habit(string action)=>Habits.GetValueOrDefault(action);
    // Text for a window and for the model. Only kinds of this very decision are named.
    public string HabitNote(string action,Func<string,string> name)=>Habit(action) is {Preferred:{} kind} m?
        $"Gewohnt · {name(kind)} ({m.Picks[kind]} von {m.Total})":"";
    public Result ForgetHabit(string action){
        if(S.Intelligence?.Habits is not {} all||!all.Remove(action))return No("Zu dieser Entscheidung ist nichts gemerkt.");
        if(all.Count==0)S.Intelligence.Habits=null;
        Revision++;
        return Yes("Gewohnheit vergessen. Aufträge und Belege bleiben erhalten.");
    }
    internal void RememberChoice(string action,string kind,bool followed){
        if(!Policy("memory").CanRead||!BloomDirectory.Key(action)||!BloomDirectory.Key(kind))return;
        var all=(S.Intelligence??=new()).Habits??=[];
        if(!all.TryGetValue(action,out var m)){
            if(all.Count>=32)return;
            all[action]=m=new();
        }
        if(m.Total>=1_000_000||!m.Picks.ContainsKey(kind)&&m.Picks.Count>=8)return;
        m.Picks[kind]=m.Picks.GetValueOrDefault(kind)+1;
        if(followed)m.Followed++;else m.Changed++;
        m.Last=F.Day;
    }
}

public sealed partial class BloomHub
{
    readonly List<Decision> trail=[];
    readonly HashSet<(int Day,string Action)> consulted=[];
    public IReadOnlyList<Decision> Trail=>trail.AsReadOnly();
    void Record(BloomTicket ticket,OptionNote choice){
        bool changed=choice.Id!=ticket.Proposal;
        trail.Add(new(world.F.Day,(int)world.F.Minutes,ticket.Spec.Id,ticket.State.Native,choice.Id,choice.Label,ticket.Source,changed));
        if(trail.Count>48)trail.RemoveAt(0);
        // An autonomous run is no decision of the player and teaches no habit.
        if(ticket.Spec.Own&&ticket.Ask.Actor==0&&world.Policy(ticket.Spec.Module).Mode!=Assistance.Autonomous)
            world.RememberChoice(ticket.Spec.Id,choice.Kind==""?choice.Id:choice.Kind,!changed);
    }

    // The world decides at daybreak with its native rules. Nothing waits for a model.
    internal void Dawn(){
        consulted.RemoveWhere(x=>x.Day<world.F.Day);
        foreach(var spec in catalog.Daily){
            if(world.Policy(spec.Module) is not {Mode:Assistance.Autonomous,CanOrder:true})continue;
            var ticket=Prepare(new(spec.Id,0));
            if(ticket is {Available:true,State.Settled:false})Commit(ticket,ticket.Selected);
        }
    }
    // Later the client may ask a local model once per decision and day, while the game goes on.
    public BloomTicket? NextDaily(){
        foreach(var spec in catalog.Daily){
            if(world.Policy(spec.Module) is not {Mode:Assistance.Autonomous,CanOrder:true,Permission:Authority.Dispatch}||
                consulted.Contains((world.F.Day,spec.Id)))continue;
            consulted.Add((world.F.Day,spec.Id));
            var ticket=Prepare(new(spec.Id,0));
            if(ticket is {Available:true,State.Settled:true,State.Options.Count:>1})return ticket;
        }
        return null;
    }
    // Only a verified answer of the model replaces the native decision, through the same command.
    public Result Revise(BloomTicket ticket,MindAnswer answer){
        if(!ticket.Spec.Daily)return Result.No("Nur für Tagesentscheidungen der Welt.");
        var status=ApplyAnswer(ticket,answer);
        if(!status.Ok||!answer.FromModel)return status;
        return Commit(ticket,ticket.Selected);
    }
}
