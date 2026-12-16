using System.Collections.Frozen;
using System.Security.Cryptography;
using System.Text;
using Bloom;

namespace Tal;

public enum Assistance { Off, Classic, Analysis, Decision, Autonomous }
public enum ModelTier { Small, Balanced, Detailed }
public enum Authority { Read, Propose, Dispatch }
public enum Pulse { Open, Condition, Stock, Offer, Accepted, Delivered, Cancelled, Declined, NewDay }
public sealed record ModulePolicy(Assistance Mode=Assistance.Classic,int Strength=2,int Interval=15,
    ModelTier Tier=ModelTier.Balanced,Authority Permission=Authority.Dispatch)
{
    public bool Valid()=>Enum.IsDefined(Mode)&&Strength is >=1 and <=3&&Interval is 5 or 15 or 60 or 180&&
        Enum.IsDefined(Tier)&&Enum.IsDefined(Permission);
    public bool CanRead=>Mode!=Assistance.Off;
    public bool CanOrder=>CanRead&&Mode!=Assistance.Analysis&&Permission==Authority.Dispatch;
}
public sealed record BloomModule(string Id,int System,string Name,string Purpose,string Inputs,string Decision,string Boundary);
public static class BloomDirectory
{
    public const int Protocol=1;
    public static readonly FrozenDictionary<string,BloomModule> Modules=Load();
    public static readonly BloomModule[] List=Modules.Values.OrderBy(x=>x.Name,StringComparer.Ordinal).ToArray();
    public static bool Key(string? id)=>id is {Length:>0 and <=64}&&id.All(c=>char.IsAsciiLetterLower(c)||char.IsAsciiDigit(c)||c is '.' or '_');
    static FrozenDictionary<string,BloomModule> Load(){
        using var stream=typeof(BloomDirectory).Assembly.GetManifestResourceStream("BloomModules.psv");
        using var file=new StreamReader(stream!);
        Dictionary<string,BloomModule> map=[];
        while(file.ReadLine() is {} line){
            if(line.StartsWith('#')||line.Length==0)continue;
            string[] s=line.Split('|');
            if(s.Length!=7||!Key(s[0])||s.Any(string.IsNullOrWhiteSpace)||!int.TryParse(s[1],out int n)||n is <1 or >45||
                !map.TryAdd(s[0],new(s[0],n,s[2],s[3],s[4],s[5],s[6])))
                throw new InvalidDataException("Fehler in BloomModules.psv bei "+s[0]);
        }
        if(map.Values.Select(m=>m.System).Distinct().Count()!=45)throw new InvalidDataException("Lücke im Systemauftrag");
        return map.ToFrozenDictionary();
    }
}

// An adapter is trusted game code. The text model receives only the selected facts and choice IDs.
public sealed record ActionSpec(string Id,string Module,Pulse Trigger,Authority Right,string Requirement,string Cost,
    string Benefit,string Risk,string Validation,IReadOnlyList<string> Depends,int Version=BloomDirectory.Protocol,int Priority=1)
{
    // The task for a local model. Without one the general instruction applies.
    public string Brief {get;init;}="";
    // A decision of the world for one day. It outlives the clock and binds to its own facts only.
    public bool Daily {get;init;}
    // The alternatives belong to the player, who may select any verified one. Offers of another party stay fixed.
    public bool Own {get;init;}
}
public sealed record WorldEvent(Pulse Kind,int Actor,int Site,int Day,long Cause);
public sealed record Intention(string Action,int Actor,int Site=0,string Item="",int Grade=0,int Count=0,
    decimal Ask=0,bool Helper=false,int Round=0,decimal Previous=0);
public sealed record OptionNote(string Id,string Label,decimal Unit=0,decimal Total=0,double Minutes=0,double Metres=0)
{
    // Stable category of an alternative for the decision memory. Empty means the id itself.
    public string Kind {get;init;}="";
}
public sealed record Snapshot(string Condition,string Block,string Fingerprint,IReadOnlyList<OptionNote> Options,
    string Native,string Reason,string Next)
{
    // Compact verified facts for a local model, without identifiers of people or lots.
    internal string? GardenFacts {get;init;}
    // A daily decision that already stands. Native then names the current choice.
    internal bool Settled {get;init;}
    public static Snapshot Refuse(string reason,string next)=>new("",reason,"",[],"","",next);
}
public interface IBloomAdapter
{
    ActionSpec Spec {get;}
    Snapshot Read(Valley world,Intention intent);
    Result Check(Valley world,Intention intent,OptionNote choice);
    Result Execute(Valley world,Intention intent,OptionNote choice);
}

// Registration is a startup operation. Runtime lookup is proportional to the relevant module,
// not to every actor, object and capability in the world.
public sealed class ActionDirectory
{
    readonly Dictionary<string,IBloomAdapter> actions=[];
    readonly Dictionary<(string,Pulse),List<ActionSpec>> events=[];
    readonly Dictionary<string,List<ActionSpec>> byModule=[];
    bool sealedRegistry;
    public int Count=>actions.Count;
    public void Register(IBloomAdapter adapter){
        ArgumentNullException.ThrowIfNull(adapter);
        if(sealedRegistry)throw new InvalidOperationException("Katalog bereits gebunden");
        var s=adapter.Spec;
        if(!BloomDirectory.Key(s.Id)||!BloomDirectory.Modules.ContainsKey(s.Module)||!Enum.IsDefined(s.Trigger)||
           s.Version!=BloomDirectory.Protocol||!Enum.IsDefined(s.Right)||s.Priority is <0 or >9||
           new[]{s.Requirement,s.Cost,s.Benefit,s.Risk,s.Validation}.Any(string.IsNullOrWhiteSpace)||
           s.Depends is not {Count:<=32}||s.Depends.Any(d=>d==s.Module||!BloomDirectory.Modules.ContainsKey(d))||
           s.Depends.Distinct().Count()!=s.Depends.Count||s.Brief is not {Length:<=320}||s.Brief.Any(char.IsControl)||
           s.Daily&&(s.Right!=Authority.Dispatch||s.Trigger!=Pulse.NewDay||s.Own)||!actions.TryAdd(s.Id,adapter))
            throw new InvalidDataException("Ungültige KI-Funktion "+s.Id);
        if(!events.TryGetValue((s.Module,s.Trigger),out var entries))events[(s.Module,s.Trigger)]=entries=[];
        entries.Add(s);
        if(!byModule.TryGetValue(s.Module,out var group))byModule[s.Module]=group=[];
        group.Add(s);
    }
    public ActionDirectory Seal(){
        foreach(var list in events.Values)list.Sort((a,b)=>a.Priority!=b.Priority?b.Priority.CompareTo(a.Priority):string.CompareOrdinal(a.Id,b.Id));
        Daily=actions.Values.Select(a=>a.Spec).Where(s=>s.Daily).OrderByDescending(s=>s.Priority)
            .ThenBy(s=>s.Id,StringComparer.Ordinal).ToArray();
        sealedRegistry=true;return this;
    }
    // Decisions the world takes once per day, most important first.
    public IReadOnlyList<ActionSpec> Daily {get;private set;}=[];
    public IEnumerable<ActionSpec> Select(string module,Pulse cause,int max=8)=>events.TryGetValue((module,cause),out var e)?
        e.Take(Math.Clamp(max,0,32)):[];
    public IReadOnlyList<ActionSpec> In(string module)=>byModule.TryGetValue(module,out var list)?list.AsReadOnly():(IReadOnlyList<ActionSpec>)[];
    internal IBloomAdapter? Find(string id)=>actions.GetValueOrDefault(id);
    public static ActionDirectory Standard {get;}=Build();
    static ActionDirectory Build(){
        var catalog=new ActionDirectory();
        catalog.Register(new NeighbourBid());
        catalog.Register(new VillageDay());
        catalog.Register(new CarePlanner());
        FieldAdvisor.Register(catalog);
        foreach(var adapter in new IBloomAdapter[]{new DemandPulse(),new NeighbourSeason(),new DispatchPlanner(),
            new SiteOutlook(),new Reconciliation(),new PlantTriage(),new SituationAdvice()})catalog.Register(adapter);
        return catalog.Seal();
    }
}

public sealed class BloomTicket
{
    internal readonly BloomHub Owner;
    internal readonly string Seal;
    internal bool Consumed;
    internal ReplyKind Source=ReplyKind.Native;
    internal string Proposal;
    public Intention Ask {get;}
    public Snapshot State {get;}
    public long Code {get;}
    public string Selected {get;internal set;}
    public OptionNote? Pick=>State.Options.FirstOrDefault(x=>x.Id==Selected);
    public ActionSpec Spec {get;}
    internal BloomTicket(BloomHub owner,string seal,Intention ask,Snapshot snapshot,long code,ActionSpec spec){
        Owner=owner;Seal=seal;Ask=ask;State=snapshot;Code=code;Spec=spec;Selected=Proposal=snapshot.Native;
    }
    public bool Available=>!Consumed&&State.Block.Length==0;
}

// All financial and inventory effects remain in the existing world commands.
// The internal ticket never leaves this world or survives a reload.
public sealed partial class BloomHub
{
    readonly Valley world;
    readonly ActionDirectory catalog;
    long serial;
    readonly HashSet<long> valid=[];
    readonly Queue<long> recent=[];
    readonly Queue<WorldEvent> news=[];
    readonly HashSet<(Pulse,int,int,long)> handled=[];
    readonly Queue<(Pulse,int,int,long)> history=[];
    bool dispatching;
    public long Change {get;private set;}
    internal Guid Session {get;}=Guid.NewGuid();
    public IReadOnlyList<WorldEvent> Events=>news.ToArray();
    public BloomHub(Valley world,ActionDirectory? registry=null){
        this.world=world;catalog=registry??ActionDirectory.Standard;
    }
    internal void Publish(WorldEvent message){
        // One wave, no recursion. Follow-up suggestions are read-only until a fresh explicit request.
        if(dispatching)return;
        var key=(message.Kind,message.Actor,message.Site,message.Cause);
        if(!handled.Add(key))return;
        history.Enqueue(key);if(history.Count>128)handled.Remove(history.Dequeue());
        dispatching=true;
        try{
            Change++;
            news.Enqueue(message);if(news.Count>32)news.Dequeue();
            FieldAdvisor.React(world,message);
        }finally{dispatching=false;}
    }
    string Stamp(ActionSpec spec,Snapshot snapshot){
        var s=world.S;
        // A daily decision is asked while the day goes on. Its adapter lists every fact that binds it.
        string raw=spec.Daily?
            FormattableString.Invariant($"{world.F.Day}/{s.Intelligence?.SettingsRevision??0}/{spec.Id}/{snapshot.Fingerprint}"):
            FormattableString.Invariant($"{world.F.Day}/{world.F.Minutes:R}/{world.Revision}/{Change}/{s.Intelligence?.Serial??0}/{s.Intelligence?.SettingsRevision??0}/{spec.Id}/{snapshot.Fingerprint}");
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
    }
    public BloomTicket? Prepare(Intention ask){
        if(!BloomDirectory.Key(ask.Action)||catalog.Find(ask.Action) is not {} adapter)return null;
        var spec=adapter.Spec;
        var policy=world.Policy(spec.Module);
        var view=policy.CanRead?adapter.Read(world,ask):Snapshot.Refuse("Dieser Bereich ist ausgeschaltet.","Unter Bloom Intelligence den Bereich wieder einschalten.");
        if(view.Options.Count>16||view.Options.Any(x=>!BloomDirectory.Key(x.Id)||x.Kind!=""&&!BloomDirectory.Key(x.Kind))||
            view.Options.Select(x=>x.Id).Distinct().Count()!=view.Options.Count||
            view.Block==""&&view.Options.All(x=>x.Id!=view.Native))throw new InvalidDataException("Ungültige Aktionsauswahl "+spec.Id);
        view=view with{Options=Array.AsReadOnly(view.Options.ToArray())};
        long code=++serial;
        valid.Add(code);recent.Enqueue(code);if(recent.Count>128)valid.Remove(recent.Dequeue());
        return new(this,Stamp(spec,view),ask,view,code,spec);
    }
    public Result Validate(BloomTicket ticket,string decision,bool confirm){
        if(ticket.Owner!=this||ticket.Consumed||!valid.Contains(ticket.Code))
            return Result.No("Vorgang beendet oder fremder Hof. Bitte neu anfragen.");
        if(ticket.State.Block!=""||!BloomDirectory.Key(decision)||ticket.State.Options.FirstOrDefault(x=>x.Id==decision) is not {} choice)
            return Result.No("Das gehört nicht zum geprüften Angebot.");
        var action=catalog.Find(ticket.Spec.Id)!;
        var policy=world.Policy(ticket.Spec.Module);
        if(!policy.CanRead||confirm&&(action.Spec.Right==Authority.Read||!policy.CanOrder||policy.Permission<action.Spec.Right))
            return Result.No("Nur Auskunft. Berechtigung und Modus prüfen.");
        var now=action.Read(world,ticket.Ask);
        if(now.Block!=""||Stamp(ticket.Spec,now)!=ticket.Seal||!now.Options.Contains(choice))
            return Result.No("Die Lage hat sich geändert. Bitte neu anfragen.");
        return action.Check(world,ticket.Ask,choice);
    }
    public Result Commit(BloomTicket ticket,string decision){
        if(dispatching||decision!=ticket.Selected)return Result.No("Nur der aktuelle Vorschlag ist freigegeben.");
        var status=Validate(ticket,decision,true);
        if(!status.Ok)return status;
        var choice=ticket.State.Options.First(a=>a.Id==decision);
        var result=catalog.Find(ticket.Spec.Id)!.Execute(world,ticket.Ask,choice);
        if(result.Ok){
            ticket.Consumed=true;valid.Remove(ticket.Code);
            Record(ticket,choice);
        }
        return result;
    }
    // An own decision offers alternatives. The selection is checked like the proposal itself.
    public Result Choose(BloomTicket ticket,string decision){
        if(!ticket.Spec.Own)return Result.No("Diese Auswahl trifft die Gegenseite.");
        var status=Validate(ticket,decision,false);
        if(!status.Ok)return status;
        ticket.Selected=decision;
        return status;
    }
}
