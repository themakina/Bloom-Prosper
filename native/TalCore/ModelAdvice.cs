using System.Text;
using System.Text.Json;
using Bloom;
namespace Tal;

public sealed partial class BloomHub
{
    // Garden tickets already have a bounded vocabulary. Keep the labels paired
    // with the allowed identifiers, without personal or commercial history.
    static readonly JsonSerializerOptions GardenJson=new(){
        Encoder=System.Text.Encodings.Web.JavaScriptEncoder.Create(
            System.Text.Unicode.UnicodeRanges.BasicLatin,System.Text.Unicode.UnicodeRanges.Latin1Supplement,
            System.Text.Unicode.UnicodeRanges.GeneralPunctuation,System.Text.Unicode.UnicodeRanges.CurrencySymbols)
    };
    static string GardenContext(BloomTicket ticket){
        var state=ticket.State;
        bool design=ticket.Spec.Id=="creative.seat";
        return JsonSerializer.Serialize(new{
            action=ticket.Spec.Id,
            facts=state.GardenFacts??state.Condition,
            choices=state.Options.ToDictionary(x=>x.Id,x=>design?
                $"{x.Label} · {Euro.Show(x.Total)} · Weg {x.Metres:0.#} m":x.Label)
        },GardenJson);
    }
    // The game thread snapshots the permitted facts, then releases the world. The model
    // cannot address other actors or propose a new amount, target, route or action.
    public Task<MindAnswer> AskLocal(BloomTicket ticket,ModelEndpoint device,MachineLoad load,
        CancellationToken token=default,MindService? service=null)
    {
        var native=new MindAnswer(ticket.Code,ticket.State.Native,"direct",ReplyKind.Native){
            Session=Session,State=ticket.Seal};
        Task<MindAnswer> Fallback(ReplyKind why)=>Task.FromResult(native with{Kind=why});
        if(!ticket.Available||ticket.Owner!=this||!Validate(ticket,ticket.State.Native,false).Ok)return Fallback(ReplyKind.Stale);
        var policy=world.Policy(ticket.Spec.Module);
        if(policy.Mode<Assistance.Analysis||policy.Permission<Authority.Propose||ticket.Spec.Right==Authority.Read)return Fallback(ReplyKind.Native);
        if(!device.Enabled||!device.Valid()||OperatingSystem.IsBrowser())return Fallback(ReplyKind.Inactive);
        int budget=load.Budget(device,policy.Tier);
        if(budget==0)return Task.FromResult(native with{Kind=ReplyKind.Budget,Reason=load.Limit(device)});
        if(token.IsCancellationRequested)return Fallback(ReplyKind.Budget);
        var ids=ticket.State.Options.Select(o=>o.Id).ToArray();
        var input=ticket.Ask;
        string context;
        if(ticket.Spec.Id is "botany.bed" or "creative.seat" or "priority.morning"||ticket.Spec.Brief!="")context=GardenContext(ticket);
        else{
            var memory=input.Actor>=2&&world.Policy("relations").CanRead?world.Experience(input.Actor):null;
            var last=memory?.Recall(input.Item,world.F.Day);
            var data=new{
                version=ticket.Spec.Version,action=ticket.Spec.Id,goal=ticket.Spec.Benefit,
                facts=ticket.State.Condition,product=input.Item,grade=input.Grade,count=input.Count,round=input.Round,
                requested=input.Ask,lastOffer=input.Previous,success=memory?.Sales,aborted=memory?.Interrupted,
                history=last==null?null:new{last.Item,last.Unit,last.Count,result=last.Outcome.ToString(),daysAgo=world.F.Day-last.Day},
                options=ticket.State.Options.Select(o=>new{choice=o.Id,price=o.Total,detail=o.Label}),native=ticket.State.Native};
            context=JsonSerializer.Serialize(data);
        }
        // Conservative bound on payload bytes in addition to the server's context limit.
        if(Encoding.UTF8.GetByteCount(context)>budget*2)
            return Task.FromResult(native with{Kind=ReplyKind.Budget,Reason="Auftrag größer als das Rechenbudget"});
        return (service??MindService.Shared).Enqueue(new(context,ids,budget,ticket.Spec.Priority,device){Action=ticket.Spec.Id,Brief=ticket.Spec.Brief},
            Session,input.Actor,native,token);
    }
    public Result ApplyAnswer(BloomTicket ticket,MindAnswer answer){
        if(answer.Session!=Session||answer.State!=ticket.Seal||answer.Ticket!=ticket.Code||answer.Kind==ReplyKind.Stale||
           answer.FromModel&&answer.Canonical!=answer.Choice+"/"+answer.Tone||
           !answer.FromModel&&answer.Choice!=ticket.State.Native)return Result.No("Fremde oder veraltete Antwort.");
        var status=Validate(ticket,answer.Choice,false);
        if(!status.Ok)return status;
        var policy=world.Policy(ticket.Spec.Module);
        if(answer.FromModel&&(policy.Mode<Assistance.Analysis||policy.Permission<Authority.Propose))
            return Result.No("Keine Modellfreigabe für dieses Angebot.");
        // Only a proposal that the model may replace counts as the model's decision.
        if(policy.Mode>=Assistance.Decision&&policy.Permission==Authority.Dispatch){
            ticket.Selected=ticket.Proposal=answer.Choice;ticket.Source=answer.Kind;
        }
        return Result.Yes(answer.Status);
    }
}
