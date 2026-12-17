using Bloom;
namespace Tal;

// These are priorities, never instructions to walk through a wall or modify a plant.
// Public life depends on public information. Each household applies its own private needs.
public sealed record VillagePlan(int Day,string Focus)
{
    internal bool Valid(int today)=>Day==today&&Focus is "shelter" or "fair" or "garden" or "social";
    public string Caption=>Focus switch{"shelter"=>"Kurze Wege","fair"=>"Markttag","garden"=>"Blütenrunde",_=>"Treffen am Gasthof"};
}
public sealed partial class Valley
{
    public VillagePlan? DayPlan=>S.Intelligence?.Village is {} plan&&Policy("dynamics").CanOrder?plan:null;
    internal string PublicWeather=>$"{Content.Weather[F.Weather]} · morgen {Content.Weather[F.Forecast]}"+
        (DryStage>0?$" · {DryStageName(DryStage)}, Tag {DryDays} ohne Niederschlag":"")+
        (WetStage>0?$" · {WetStageName(WetStage)}, Tag {WetDays} der Nässe":"")+
        (FrostCounts&&FrostStage>0?$" · {FrostStageName(FrostStage)}, {S.Frost!.Cold} °C in der Nacht nach Tag {S.Frost.Last}":"");
    internal string LocalFocus=>F.Weather=="rain"?"shelter":(Mix(S.Seed,F.Day+739)%4) switch{
        0=>"fair",1=>"social",_=>"garden"};
    internal Result PlanVillage(string focus){
        var plan=new VillagePlan(F.Day,focus);
        if(!plan.Valid(F.Day)||!Policy("dynamics").CanOrder)return Result.No("Tagesplan nicht freigegeben.");
        (S.Intelligence??=new()).Village=plan;
        scenic.Clear();Revision++;
        return Result.Yes("Dorf heute · "+plan.Caption+". Laufende Wege bleiben bestehen.");
    }
    readonly Dictionary<int,(WayMap roads,int cover,Stop stop)> scenic=[];
    Stop FlowerWalk(Agent a,Stop fallback){
        if(scenic.TryGetValue(a.Id,out var cache)&&cache.roads==Map&&cache.cover==CoverRevision)return cache.stop;
        var home=Residence(a.Id).Door;
        int Score(Cell p){
            int flowers=0;
            foreach(var next in new[]{p.Offset(0,1),p.Offset(0,-1),p.Offset(1,0),p.Offset(-1,0)})
                if(next.Inside&&At(next)==null)flowers+=FloraAt(next).Flowers;
            return 4*flowers+(int)(Mix(S.Seed,p.Index+a.Id*373+F.Day*59)%109);
        }
        Stop chosen=fallback;
        var sites=S.Sites.Where(s=>s.Owner==1&&s.Kind=="path"&&Map.Free(s.At)).OrderByDescending(s=>Score(s.At)).Take(8);
        foreach(var s in sites){
            if(Map.Find(home,s.At) is not {Count:>0})continue;
            chosen=new(s.At,"Am blühenden Wegrand");break;
        }
        scenic[a.Id]=(Map,CoverRevision,chosen);
        return chosen;
    }
    Stop? DailyOuting(Agent a,int time,Stop home,Stop market,Stop inn){
        if(DayPlan is not {} plan)return null;
        int i=a.Id-2;
        int phase=(int)(Mix(S.Seed,F.Day*137+a.Id)%21);
        if(time<480||time>=1170)return null;
        if(time>=490+i*22&&time<544+i*22&&Pantry(a.Id)==0&&a.Wallet>0)return market;
        if(plan.Focus=="shelter"||F.Weather=="rain"){
            if(time>=705+phase&&time<746+phase)return i==0?home:inn;
            return home;
        }
        if(plan.Focus=="fair"&&time>=535+i*16&&time<651+i*16)return market;
        if(plan.Focus=="social"&&time>=930+phase&&time<1020+phase)return inn;
        if(plan.Focus=="garden"&&time>=788+phase&&time<894+phase)return FlowerWalk(a,market);
        if(time>=820+i*22&&time<855+i*22&&Pantry(a.Id)>0)return inn;
        return null;
    }
}
internal sealed class VillageDay:IBloomAdapter
{
    public ActionSpec Spec {get;}=new("dynamics.outing","dynamics",Pulse.NewDay,Authority.Dispatch,
        "Freigabe der Dorfplanung","Keine Hofkosten","Ausflüge an Wetter und öffentliche Wege anpassen",
        "Treffpunkte ändern sich bis Mitternacht","Öffentlicher Weg, Tagesgrenze, keine Käufe",["climate","households","ecology","space"]){Daily=true};
    public Snapshot Read(Valley v,Intention i){
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff.","Hofleitung erforderlich.");
        string facts=v.PublicWeather+" · Tagesplan "+(v.DayPlan?.Caption??"ortsüblicher Ablauf");
        var choices=new List<OptionNote>{new("shelter","Kurze Wege bei Regen")};
        if(v.F.Weather!="rain")choices.AddRange([new("garden","Blütenrunde am öffentlichen Wegrand"),
            new("social","Nachmittagstreffen am Gasthof"),new("fair","Längerer Marktbesuch")]);
        return new(facts,"",facts,choices,v.LocalFocus,"Jeder Haushalt berücksichtigt seinen Vorrat und seine Termine.","Gilt bis Mitternacht."){Settled=v.DayPlan!=null};
    }
    public Result Check(Valley v,Intention i,OptionNote o)=>new VillagePlan(v.F.Day,o.Id).Valid(v.F.Day)&&i.Actor==0?
        Result.Yes("Tagesplan geprüft."):Result.No("Unbekannter Plan.");
    public Result Execute(Valley v,Intention i,OptionNote o)=>v.PlanVillage(o.Id);
}
