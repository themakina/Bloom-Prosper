using Bloom;
namespace Tal;

public enum MorningPriority { Urgent, Garden, Near }

public sealed class MorningStep
{
    internal MorningStep(Valley v,string title,string why,int rank,MorningRound? care,Trade? offer){
        Title=title;Reason=why;Rank=rank;Care=care;Offer=offer;
        Key=offer!=null?"send"+offer.Request:"bed"+care!.Beds[0].Id;
        Stamp=State(v);
    }
    internal static string State(Valley v)=>FormattableString.Invariant(
        $"{v.Brain.Session}/{v.Revision}/{v.F.Day}/{v.F.Minutes:R}/{v.F.Weather}/{v.F.Forecast}/{v.F.World.Open?.Id}/{v.F.World.Open?.Until}");
    internal string Stamp {get;}
    internal int Rank {get;}
    internal MorningRound? Care {get;}
    internal Trade? Offer {get;}
    public string Key {get;}
    public string Title {get;}
    public string Reason {get;}
    public bool Delivery=>Offer!=null;
    public double Metres=>Offer?.Metres??Care!.Metres;
    public double Minutes=>Offer?.Minutes??Care!.Minutes;
}

public sealed partial class Valley
{
    // Quote each stop as the next commitment. Reconsider the remainder after a delivery
    // or care visit, as the route, remaining stock and even the day may have changed.
    public IReadOnlyList<MorningStep> MorningIdeas(MorningRound draft,MorningPriority priority){
        if(!Enum.IsDefined(priority)||!draft.BelongsTo(this)||draft.Roads!=Map||draft.Day!=F.Day||
           draft.Start!=F.Minutes||Busy||Player.Next!=null||Trip?.Actor==0)return [];
        var candidates=new List<(BedCare bed,int rank,double cost)>();
        foreach(var b in draft.Beds){
            if(!b.Active||b.Omitted||By(b.Id) is not {Grows:true,Owner:0} plot||F.Find(b.Id) is not {} tile)continue;
            int heat=F.Weather=="sun"?10:0;
            int weather=plot.Kind=="glass"?F.Weather=="rain"||F.Forecast=="rain"?22:8:F.Forecast=="rain"?-10:0;
            int stress=History(tile)?.Stress??0;
            int rank=b.Litres>0?60+(int)(b.Need*10)+heat+weather+stress/4:
                b.Picked>0?50+(F.Forecast=="rain"?10:0):b.Weed?30:20;
            var at=Player.At;
            double cost=0;
            bool AddWalk(Cell target){
                if(Map.Find(at,target) is not {} road)return false;
                foreach(var cell in road){cost+=Map.Distance(at,cell);at=cell;}
                return true;
            }
            if(b.Litres>S.Water.Can&&!AddWalk(Well.Door))continue;
            if(AddWalk(plot.Door))candidates.Add((b,rank,cost));
        }
        var sorted=priority==MorningPriority.Near?
            candidates.OrderBy(x=>x.cost).ThenByDescending(x=>x.rank):
            candidates.OrderByDescending(x=>x.rank).ThenBy(x=>x.cost);
        List<MorningStep> result=[];
        foreach(var (b,rank,_) in sorted){
            var visit=PlanMorning(draft.Settings,[b.Id]);
            if(visit.Block!=""||visit.Overnight)continue;
            var bed=visit.Beds.Single();
            string title=Content.Goods[bed.Crop].Name+" · Beet "+bed.Id;
            var tools=new List<string>();
            if(bed.Litres>0)tools.Add(Measures.Show(bed.Litres,Unit.Litre)+" gießen");
            if(bed.Weed)tools.Add("jäten");
            if(bed.Feed)tools.Add("düngen");
            if(bed.Picked>0)tools.Add(bed.Picked+" ernten");
            string why=bed.Litres>0?$"{bed.Moisture} %{(By(b.Id)!.Kind=="glass"?" unter Glas":"")} · ":"";
            result.Add(new(this,title,why+string.Join(", ",tools),rank,visit,null));
            if(result.Count==3)break;
        }
        if(F.World.Open is {} order&&RequestQuote() is {} quote&&
            F.Minutes+quote.Minutes<(order.Until-F.Day+1)*1440d){
            int left=order.Until-F.Day;
            string deadline=left==0?"heute":left==1?"morgen":$"Tag {order.Until}";
            result.Add(new(this,$"Liefern · {quote.Units} × {Content.Goods[quote.K].Name}",
                $"Frist {deadline} · {Euro.Show(quote.Price,true)}",left==0?250:left==1?85:55,null,quote));
        }
        return (priority switch{
            MorningPriority.Garden=>result.OrderBy(x=>x.Delivery).ThenByDescending(x=>x.Rank).ThenBy(x=>x.Metres),
            MorningPriority.Near=>result.OrderBy(x=>x.Metres).ThenByDescending(x=>x.Rank),
            _=>result.OrderByDescending(x=>x.Rank).ThenBy(x=>x.Metres)
        }).Take(3).ToArray();
    }

    public Result StartStep(MorningStep step){
        if(Busy||step.Stamp!=MorningStep.State(this)||Player.Next!=null||Trip?.Actor==0)
            return Result.No("Die Lage hat sich geändert. Bitte neu planen.");
        if(step.Care is {} visit)return StartMorning(visit);
        if(step.Offer is {} quote&&F.World.Open is {} request&&
            F.Minutes+quote.Minutes<(request.Until-F.Day+1)*1440d)return Ship(quote);
        return Result.No("Lieferung nicht mehr rechtzeitig möglich.");
    }
}

internal sealed class PriorityAdvice:IBloomAdapter
{
    public ActionSpec Spec {get;}=new("priority.morning","priority",Pulse.Open,Authority.Propose,
        "Freie Hände, eigene Beete und offene Anfrage","Keine Buchung","Ersten Schritt des Morgens empfehlen",
        "Frist und Wetter können sich ändern","Vor jedem Schritt neu prüfen",["botany","climate","logistics","market"],Priority:5);
    public Snapshot Read(Valley v,Intention i){
        var order=(MorningPriority)i.Grade;
        if(i.Actor!=0||!Enum.IsDefined(order)||!v.Policy("botany").CanRead||!v.Policy("climate").CanRead||
            !v.Policy("logistics").CanRead||!v.Policy("market").CanRead)
            return Snapshot.Refuse("Kein Zugriff auf die Morgenplanung.","Manuell planen.");
        var ideas=v.MorningIdeas(v.PlanMorning(v.MorningSettings),order);
        if(ideas.Count==0)return Snapshot.Refuse("Keine passenden Schritte.","Profil oder Aufträge prüfen.");
        var notes=ideas.Select(x=>new OptionNote(x.Key,$"{x.Title} · {x.Reason} · {x.Metres:0.#} m · {x.Minutes:0.#} min",
            Minutes:x.Minutes,Metres:x.Metres)).ToArray();
        string focus=order switch{MorningPriority.Near=>"Kurze Wege",MorningPriority.Garden=>"Pflege zuerst",_=>"Dringlichkeit"};
        string context=$"{focus} · heute {Valley.Content.Weather[v.F.Weather]} · morgen {Valley.Content.Weather[v.F.Forecast]}";
        return new(context,"",ideas[0].Stamp+context+string.Join('/',notes.Select(x=>x.Label)),
            notes,notes[0].Id,focus,"Reihenfolge prüfen und ersten Schritt bestätigen.");
    }
    public Result Check(Valley v,Intention i,OptionNote choice)=>Result.Yes(choice.Label);
    public Result Execute(Valley v,Intention i,OptionNote choice)=>Result.No("Den ersten Schritt bitte selbst bestätigen.");
}
