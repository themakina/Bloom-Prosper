using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed record BlendPlan(WaterRecipe Recipe,int Day,int Revision,decimal Money,decimal Well,Blend Can,
    Blend Tank,Blend After,double Metres,double Minutes,string Error)
{
    public bool Ok=>Error=="";
}

public sealed partial class Valley
{
    internal static bool WaterWork(string key)=>key is "draw_well" or "draw_tank" or "purify" or "water_sample" or "empty_can";
    public static decimal ProbeFee(bool lab)=>lab?1.95m:.35m;

    public Result StartWaterBook(){
        var w=S.Water;
        if(w.Quality!=null)return No("Die Bilanz läuft bereits.");
        if(Busy)return No("Erst die laufende Arbeit abschließen.");
        w.Quality=new(){Since=F.Day,InitialTotal=w.Total,InitialLegacy=w.Can+w.Reserve,Seed=S.Seed,
            Can=new(Legacy:w.Can),Tank=new(Legacy:w.Reserve)};
        Revision++;
        return Yes("Herkunft neuer Entnahmen wird erfasst. Alte Bestände bleiben unbekannt.");
    }

    public Result SaveRecipe(WaterRecipe recipe){
        if(S.Water.Quality is not {} quality||recipe is not {Valid:true})return No("Mischung mit 0,1 bis 12 l wählen.");
        quality.Favourite=recipe;Revision++;
        return Yes("Mischung gespeichert. Mengen werden beim nächsten Auftrag erneut geprüft.");
    }

    public BlendPlan PlanBlend(WaterRecipe recipe){
        var w=S.Water;
        var q=w.Quality;
        double metres=0,minutes=0;
        var can=q?.Can??default;
        var tank=q?.Tank??default;
        BlendPlan Quote(string error,Blend after=default)=>new(recipe,F.Day,Revision,F.Money,w.Well,can,tank,after,metres,minutes,error);
        if(q==null)return Quote("Beginne zuerst mit der Wasserbilanz.");
        if(recipe is not {Valid:true})return Quote("Zusammen 0,1 bis 12 l. Aufbereitung benötigt Brunnenwasser.");
        if(!WaterIdle)return Quote("Schließe deine laufende Arbeit oder den letzten Schritt ab.");
        if(w.Can+recipe.Well+recipe.Barrel>w.LitresPerCan)return Quote("Die Kanne fasst 12 l. Weniger beimischen oder zuerst gießen.");
        if(w.Well<recipe.Input)return Quote("Zu wenig Brunnenwasser. Die Quelle füllt sich über Nacht.");
        if(recipe.Barrel>0&&Pump==null)return Quote("Für aufgefangenes Wasser brauchst du eine Regenstation.");
        if(w.Reserve<recipe.Barrel)return Quote("Tonne zu leer. Warte auf Regen oder wähle weniger.");
        if(!WaterBudget(recipe.Price))return Quote("Die Aufbereitung übersteigt dein verfügbares Budget.");
        var point=Player.At;
        foreach(var job in BlendJobs(recipe)){
            var path=Map.Find(point,job.Goal);
            if(path==null)return Quote("Kein erreichbarer Weg zur Entnahmestelle.");
            foreach(var next in path){
                metres+=Map.Distance(point,next);minutes+=ClockRate*Map.Cost(point,next);point=next;
            }
            minutes+=ClockRate*Length(job);
        }
        var fresh=recipe.Filter?new Blend(Pure:recipe.Well):new Blend(recipe.Well);
        return Quote("",can+fresh+tank.Portion(recipe.Barrel));
    }

    IEnumerable<TaskOrder> BlendJobs(WaterRecipe r){
        if(r.Well>0)yield return new(r.Filter?"purify":"draw_well",Well.Door,Well.Id,Units:(int)(r.Well*10));
        if(r.Barrel>0&&Pump is {} pump)yield return new("draw_tank",pump.Door,pump.Id,Units:(int)(r.Barrel*10));
    }
    bool WaterIdle=>!Busy&&Player.Next==null&&S.Payload==null&&Trip==null;
    bool WaterBudget(decimal price)=>F.Money>=price&&Euro.Valid(F.Log.Cost+price);
    public Result CommissionBlend(BlendPlan proposal){
        if(proposal is not {Ok:true}||PlanBlend(proposal.Recipe)!=proposal)
            return No("Der Entwurf ist nicht mehr aktuell. Mengen, Kosten und Weg neu prüfen.");
        Player.Jobs.AddRange(BlendJobs(proposal.Recipe));Revision++;
        return Yes("Mischung beauftragt. Jede Entnahme wird erst vor Ort gebucht.");
    }

    internal static Blend SampleSource(WaterOrigin origin,WaterLedger q)=>origin switch{
        WaterOrigin.Well=>new(.1m),WaterOrigin.Tank=>q.Tank,WaterOrigin.Can=>q.Can,_=>default
    };
    public string ProbeBlock(WaterOrigin origin,bool lab){
        if(!Enum.IsDefined(origin)||S.Water.Quality is not {} q)return "Wasserbilanz fehlt.";
        if(!WaterIdle)return "Schließe zuerst den laufenden Auftrag ab.";
        if(!WaterBudget(ProbeFee(lab)))return "Für die Probe fehlt Geld.";
        if(origin==WaterOrigin.Tank&&Pump==null)return "Regenstation fehlt.";
        var source=SampleSource(origin,q);
        if(source.Legacy>0)return "Die Herkunft der alten Füllung ist unbekannt. Zuerst verbrauchen.";
        return source.Litres<.1m||origin==WaterOrigin.Well&&S.Water.Well<.1m?"Für die Probe fehlen 0,1 l.":"";
    }

    public Result ProbeWater(WaterOrigin origin,bool lab){
        string error=ProbeBlock(origin,lab);
        if(error!="")return No(error);
        var place=origin==WaterOrigin.Tank?Pump!:Well;
        return VisitWater(new("water_sample",place.Door,place.Id,origin.ToString(),lab?1:0));
    }
    public Result EmptyCan(){
        if(!WaterIdle||S.Water.Quality==null||S.Water.Can<=0)return No("Keine freie, gefüllte Gießkanne.");
        return VisitWater(new("empty_can",Well.Door,Well.Id));
    }
    Result VisitWater(TaskOrder task){
        if(Map.Find(Player.At,task.Goal)==null)return No("Kein freier Zugang zur Wasserstelle.");
        Player.Jobs.Add(task);Revision++;
        return Yes("Weg eingeplant. Die Entnahme zählt erst vor Ort.");
    }
    internal bool ValidWaterJobs(List<TaskOrder> jobs){
        if(jobs.Count is <1 or >2||S.Water.Quality==null)return false;
        var first=jobs[0];
        if(first.Tool=="empty_can")return jobs.Count==1&&first==new TaskOrder("empty_can",Well.Door,Well.Id);
        if(first.Tool=="water_sample"){
            if(jobs.Count!=1||!Enum.TryParse<WaterOrigin>(first.K,out var source)||!Enum.IsDefined(source)||first.Q is <0 or >1)return false;
            var target=source==WaterOrigin.Tank?Pump:Well;
            return target!=null&&first==new TaskOrder("water_sample",target.Door,target.Id,source.ToString(),first.Q);
        }
        var recipe=new WaterRecipe(first.Tool=="draw_tank"?0:first.Units/10m,
            jobs[^1].Tool=="draw_tank"?jobs[^1].Units/10m:0,first.Tool=="purify");
        return recipe.Valid&&recipe.Well+recipe.Barrel+S.Water.Can<=12&&jobs.SequenceEqual(BlendJobs(recipe));
    }

    Result CompleteWater(TaskOrder job){
        var w=S.Water;
        if(w.Quality is not {} q||!ValidWaterJobs(Player.Jobs))return No("Wasserauftrag ungültig. Rest verworfen.");
        if(job.Tool=="empty_can"){
            decimal amount=w.Can;
            w.Consume(amount);
            return Yes($"{Measures.Show(amount,Unit.Litre)} abgegeben und als Verbrauch erfasst.");
        }
        if(job.Tool=="water_sample"){
            var site=Enum.Parse<WaterOrigin>(job.K);
            var source=SampleSource(site,q);
            decimal price=ProbeFee(job.Q==1);
            if(!WaterBudget(price)||source.Litres<.1m||source.Legacy>0||site==WaterOrigin.Well&&w.Well<.1m)
                return No("Wasser oder Budget für die Probe fehlt. Keine Entnahme.");
            Blend sample=w.Consume(.1m,site);
            Pay("Wasserprobe",price);
            q.Samples.Insert(0,new(F.Day,site,sample,job.Q==1));
            if(q.Samples.Count>24)q.Samples.RemoveAt(24);
            return Yes($"Wasserprobe · 0,1 l · −{Euro.Show(price)} · Messwert im Wasserbuch.");
        }
        decimal litres=job.Units/10m;
        if(job.Tool=="draw_tank"){
            if(w.Reserve<litres)return No("Nicht mehr genug Wasser in der Tonne. Bisherige Füllung bleibt erhalten.");
            q.Move(litres,false);w.Reserve-=litres;w.Can+=litres;
        }else{
            var draw=new WaterRecipe(litres,0,job.Tool=="purify");
            if(w.Well<draw.Input||!WaterBudget(draw.Price))return No("Wasser oder Budget fehlt. Folgeweg entfällt.");
            q.Fill(litres,draw.Filter);w.Well-=draw.Input;w.Can+=litres;
            w.Total+=draw.Brine;w.Daily+=draw.Brine;
            Pay("Wasseraufbereitung",draw.Price);
        }
        return Yes($"{Measures.Show(litres,Unit.Litre)} entnommen · jetzt {Measures.Show(w.Can,Unit.Litre)} in der Kanne.");
    }
}
