using Bloom;
namespace Tal;

// Reuse the player's own morning-round rules. Rank only fully routable, bounded alternatives.
// Candidate ids never contain user-supplied text, coordinates or object keys.
internal sealed class CarePlanner:IBloomAdapter
{
    public ActionSpec Spec {get;}=new("botany.route","botany",Pulse.Condition,Authority.Dispatch,
        "Eigene Kulturen, freie Hände, Vorräte und erreichbare Beete","Wasser, Wege und Arbeitszeit",
        "Trockenstress verringern, bei Zeitmangel einen kurzen Weg wählen","Übrige Beete bleiben offen",
        "PlanMorning, Wegeprüfung und StartMorning",["climate","logistics","resources","health"],Priority:6);
    static IEnumerable<(OptionNote note,MorningRound plan)> Choices(Valley v){
        var settings=v.MorningSettings with{Compost=CareCompost.Aus,Harvest=CareHarvest.Stehenlassen};
        var all=v.PlanMorning(settings);
        if(all.Block!="")yield break;
        var beds=all.Beds.Where(x=>x.Active).ToList();
        var urgent=beds.OrderByDescending(x=>v.History(v.F.Find(x.Id)!)?.Stress??0)
            .ThenByDescending(x=>x.Need).ThenBy(x=>x.Moisture).First();
        var plots=beds.GroupBy(x=>v.By(x.Id)!.Door).ToDictionary(g=>g.Key,g=>g.First());
        var nearest=v.Map.Nearest(v.Player.At,plots.Keys.ToHashSet());
        (OptionNote,MorningRound) Option(string key,string text,MorningRound p)=>
            (new(key,$"{text} · {p.Water:0.##} l · {p.Metres:0.#} m · ca. {p.Minutes:0.#} Min.",Minutes:p.Minutes,Metres:p.Metres),p);
        if(beds.Count>1){
            var dry=v.PlanMorning(settings,[urgent.Id]);
            if(dry.Block=="")yield return Option("urgent",$"Dringend · Beet {urgent.Id}",dry);
            if(nearest is {} at&&plots[at].Id!=urgent.Id){
                int id=plots[at].Id;
                var quick=v.PlanMorning(settings,[id]);
                if(quick.Block=="")yield return Option("near",$"Nah · Beet {id}",quick);
            }
        }
        yield return Option("all",$"Runde · {beds.Count} Beete",all);
    }
    public Snapshot Read(Valley v,Intention i){
        if(i.Actor!=0||!v.Policy("logistics").CanRead)return Snapshot.Refuse("Kein Zugriff auf die Wege.","Logistik und Hofleitung prüfen.");
        var options=Choices(v).ToList();
        if(options.Count==0)return Snapshot.Refuse(v.PlanMorning(v.MorningSettings with{Compost=CareCompost.Aus,Harvest=CareHarvest.Stehenlassen}).Block,"Beete und Morgenrunde prüfen.");
        var whole=options[^1].plan;
        var best=whole.Overnight?options.MinBy(x=>x.note.Minutes):options[^1];
        string facts=$"{v.PublicWeather} · {whole.Supply:0.##} l verfügbar · Rücklage {whole.Settings.Keep:0.##} l · {1440-v.F.Minutes:0} Min. bis Mitternacht";
        string seal=facts+string.Join("|",whole.Beds)+string.Join("/",options.Select(x=>x.note));
        return new(facts,"",seal,options.Select(x=>x.note).ToList(),best.note.Id,"Gießen und Jäten gemäß Morgenrunde.","Arbeitsweg prüfen und bestätigen.");
    }
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor==0?Result.Yes("Pflege geprüft."):Result.No("Hofleitung erforderlich.");
    public Result Execute(Valley v,Intention i,OptionNote o){
        if(!v.Policy("logistics").CanOrder)return Result.No("Logistik lässt keine Aufträge zu.");
        var plan=Choices(v).FirstOrDefault(x=>x.note==o).plan;
        return plan==null?Result.No("Weg neu prüfen."):v.StartMorning(plan);
    }
}
