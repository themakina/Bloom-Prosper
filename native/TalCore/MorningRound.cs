using Bloom;
using System.Text.Json.Serialization;
using static Bloom.Result;

namespace Tal;

public enum CareWater { Bedarf, Auffüllen, Aus }
public enum CareCompost { Aus, Mangel, Alle }
public enum CareHarvest { Stehenlassen, HülsenSchonen, Alles }

public sealed record CareSettings(CareWater Water=CareWater.Bedarf,bool Weed=true,
    CareCompost Compost=CareCompost.Aus,CareHarvest Harvest=CareHarvest.Stehenlassen,
    decimal Keep=0,bool IncludeTrials=false)
{
    [JsonIgnore] public bool Valid=>Enum.IsDefined(Water)&&Enum.IsDefined(Compost)&&
        Enum.IsDefined(Harvest)&&Measures.Fits(Keep,Unit.Litre,0,84);
}

public sealed record BedCare(int Id,string Crop,int Age,decimal Moisture,int Grade,bool Ready,
    decimal Need,decimal Litres,bool Weed,bool Feed,int Picked,string Note,bool Skipped,bool Trial)
{
    public bool Omitted=>Skipped||Trial;
    public bool Active=>Litres>0||Weed||Feed||Picked>0;
}

// A quote belongs to one frozen view of one farm. Neither an unconfirmed plan
// nor a preview path is ever placed in the save. Only ordinary jobs are issued.
public sealed class MorningRound
{
    internal Valley Owner {get;}
    public bool BelongsTo(Valley v)=>Owner==v;
    internal WayMap Roads {get;}
    internal int Day {get;}
    internal double Start {get;}
    public CareSettings Settings {get;}
    public IReadOnlyList<BedCare> Beds {get;}
    public IReadOnlyList<GardenStop> Stops {get;}
    public string Block {get;}
    public decimal Supply {get;}
    public int Bags {get;}
    public int Space {get;}
    public decimal Water {get;}
    public int Compost {get;}
    public int Harvest {get;}
    public int Trips {get;}
    public int Refill {get;}
    public double Minutes {get;}
    public double Metres {get;}
    public bool Overnight=>Start+Minutes>=1440;

    internal MorningRound(Valley v,CareSettings settings,List<BedCare> beds,
        IReadOnlyList<GardenStop> stops,string block){
        Owner=v;Roads=v.Map;Day=v.F.Day;Start=v.F.Minutes;Settings=settings;
        Beds=beds.AsReadOnly();Stops=stops;Block=block;
        Supply=v.S.Water.Can+v.S.Water.Well;
        Bags=v.F.Items["compost"];Space=v.Capacity-v.Stock;
        Water=stops.Sum(s=>s.Applied);Compost=beds.Count(b=>b.Feed);
        Harvest=stops.Sum(s=>s.Unloaded);Trips=stops.Sum(s=>s.Drops);
        Refill=stops.Sum(s=>s.Refills);
        Minutes=stops.Sum(s=>s.Minutes);Metres=stops.Sum(s=>s.Metres);
    }
}

public sealed partial class Valley
{
    // Mira can finish her own delivery while the player tends a bed.
    public bool CanPlanMorning=>Player.Jobs.Count==0&&Player.Next==null&&Trip?.Actor!=0;
    public CareSettings MorningSettings=>Diary.Morning??new();

    public Result SaveMorningSettings(CareSettings? settings){
        if(settings is {Valid:false})return No("Bitte die Wasserrücklage und die Auswahl prüfen.");
        Diary.Morning=settings;Revision++;
        return Yes(settings==null?"Morgenrunde auf Standard gesetzt.":"Auswahl für diesen Hof gemerkt. Du startest jede Runde selbst.");
    }

    // Only the next growth step matters. Compost cannot reverse a harvest
    // that has already happened, and is never spent on a fallow plot here.
    bool ShortOfNutrients(Tile t){
        if(!F.Options.Nutrients)return false;
        var p=Planting.For(t);
        return t.Soil.Deficit||t.Soil.N<p.N||t.Soil.P<p.P||t.Soil.K<p.K;
    }

    // Cover as many full minima as possible. Optional reserve watering only
    // shares what remains AFTER the minimum for all selected beds is set aside.
    Dictionary<int,decimal> Distribute(List<BedCare> beds,CareWater mode,decimal available){
        Dictionary<int,decimal> doses=[];
        if(mode==CareWater.Aus)return doses;
        foreach(var b in beds.Where(b=>b.Need>0&&!b.Omitted).OrderBy(b=>b.Need)){
            if(b.Need>available)break;
            doses.Add(b.Id,b.Need);available-=b.Need;
        }
        if(mode==CareWater.Auffüllen){
            foreach(var b in beds){
                if(available==0)break;
                if(!doses.TryGetValue(b.Id,out var planned))continue;
                decimal extra=Math.Min(Math.Max(0,decimal.Ceiling((100-b.Moisture)*Decimals.From(F.Find(b.Id)!.SquareMetres)*2.5m)/100m-planned),available);
                doses[b.Id]+=extra;available-=extra;
            }
        }
        return doses;
    }

    public MorningRound PlanMorning(CareSettings settings,IEnumerable<int>? selection=null,
        IEnumerable<int>? skip=null){
        MorningRound Blocked(string why)=>new(this,settings,[],[],why);
        if(!settings.Valid)return Blocked("Einstellungen oder Wasserrücklage ungültig.");
        if(!CanPlanMorning)
            return Blocked("Schließe deinen laufenden Auftrag zuerst ab.");
        var ids=selection?.ToHashSet();
        var omitted=skip?.ToHashSet()??[];
        var plots=S.Sites.Where(s=>s.Grows&&s.Owner==0&&(ids==null||ids.Contains(s.Id)))
            .ToDictionary(s=>s.Id);
        if(ids!=null&&plots.Count!=ids.Count||!omitted.IsSubsetOf(plots.Keys))
            return Blocked("Die Beetauswahl hat sich geändert. Wähle die Fläche erneut.");
        if(plots.Count==0)return Blocked("Wähle eigene Beete oder lege ein Beet an.");
        var tiles=F.Tiles.Where(t=>plots.ContainsKey(t.Id)).ToDictionary(t=>t.Id);
        var protectedIds=new HashSet<int>();
        if(!settings.IncludeTrials&&Diary.Trials is {} book){
            foreach(var trial in book.Runs.Where(t=>t.Running)){
                if(trial.A.Harvest==null)protectedIds.Add(trial.A.Id);
                if(trial.B.Harvest==null)protectedIds.Add(trial.B.Id);
            }
        }
        List<BedCare> beds=[];
        var ordered=plots.Values.GroupBy(p=>p.At.Z).OrderBy(row=>row.Key)
            .SelectMany((row,i)=>row.OrderBy(p=>i%2==0?p.At.X:-p.At.X));
        foreach(var plot in ordered){
            var t=tiles[plot.Id];
            string note=omitted.Contains(t.Id)?"Manuell ausgelassen":
                protectedIds.Contains(t.Id)?"Laufender Beetvergleich":t.Crop==""?"Frei für die Aussaat":"";
            beds.Add(new(t.Id,t.Crop,t.Age,Game.ExactMoisture(t),t.Crop==""?0:Game.Grade(t),t.Ready,
                S.Water.Required(t,null,0),0,false,false,0,note,omitted.Contains(t.Id),protectedIds.Contains(t.Id)));
        }
        var doses=Distribute(beds,settings.Water,Math.Max(0,S.Water.Well+S.Water.Can-settings.Keep));
        List<TaskOrder> jobs=[];
        int bags=F.Items["compost"],space=Capacity-Stock;
        // Visit each growing plant once. Harvest last so the basket can stay
        // loaded between consecutive harvests. Routes include actual returns.
        foreach(int i in Enumerable.Range(0,beds.Count).OrderBy(i=>beds[i].Ready)){
            var b=beds[i];var tile=tiles[b.Id];
            if(b.Omitted||b.Crop=="")continue;
            List<string> notes=[];
            bool Add(string action,decimal? dose=null){
                var r=StageTask(jobs,action,plots[b.Id].At,"",0,100,dose);
                if(!r.Ok&&!notes.Contains(r.Message))notes.Add(r.Message);
                return r.Ok;
            }
            if(b.Ready){
                int yield=Game.HarvestUnits(tile);
                if(settings.Harvest==CareHarvest.Stehenlassen)notes.Add("Ernte ausgeschaltet");
                else if(settings.Harvest==CareHarvest.HülsenSchonen&&SeedCrop(b.Crop))
                    notes.Add(SeedReady(tile)?"Für eigene Saat bereit":"Bleibt für eigene Saat stehen");
                else if(Picking(tile)>LoadLimit)notes.Add($"Korb zu klein für {yield} Stück");
                else if(yield>space)notes.Add($"Lager braucht {yield} freie Plätze");
                else if(Add("harvest")){space-=yield;b=b with{Picked=yield};}
            }else{
                if(b.Need>0){
                    decimal dose=doses.GetValueOrDefault(b.Id);
                    if(settings.Water==CareWater.Aus)notes.Add("Gießen ausgeschaltet");
                    else if(dose==0)notes.Add("Wasser nach Rücklage zu knapp");
                    else if(Add("water",settings.Water==CareWater.Bedarf?0:dose))b=b with{Litres=dose};
                }
                if(tile.Weed&&settings.Weed&&Add("weed"))b=b with{Weed=true};
                bool shortfall=ShortOfNutrients(tile);
                if(!tile.Feed&&(settings.Compost==CareCompost.Alle||settings.Compost==CareCompost.Mangel&&shortfall)){
                    if(bags==0)notes.Add("Kompost fehlt");
                    else if(Add("feed")){bags--;b=b with{Feed=true};}
                }else if(shortfall&&!tile.Feed)notes.Add("Nährstoffmangel · Kompost prüfen");
            }
            beds[i]=b with{Note=string.Join(" · ",notes)};
        }
        var stops=GardenRun.Preview(this,jobs);
        if(stops==null)return Blocked("Weg zum Beet, Brunnen oder Haus versperrt. Prüfe die Zugänge.");
        if(stops.Any(s=>s.Missing>0||s.LeftStanding>0)||stops.Sum(s=>s.Applied)!=beds.Sum(b=>b.Litres))
            return Blocked("Aufteilung nicht ausführbar. Bitte die Vorräte prüfen.");
        return new(this,settings,beds,stops,jobs.Count==0?"Keine passenden Arbeiten in dieser Auswahl.":"");
    }

    public Result StartMorning(MorningRound plan){
        const string changed="Die Runde hat sich geändert. Bitte neu prüfen.";
        if(plan.Block!="")return No(plan.Block);
        if(plan.Owner!=this||plan.Roads!=Map||plan.Day!=F.Day||plan.Start!=F.Minutes)return No(changed);
        var live=PlanMorning(plan.Settings,plan.Beds.Select(b=>b.Id),plan.Beds.Where(b=>b.Skipped).Select(b=>b.Id));
        if(live.Block!=""||live.Supply!=plan.Supply||live.Bags!=plan.Bags||live.Space!=plan.Space||
           !live.Beds.SequenceEqual(plan.Beds)||live.Minutes!=plan.Minutes||
           !live.Stops.Select(s=>s.Job).SequenceEqual(plan.Stops.Select(s=>s.Job)))return No(changed);
        SetGardenRoute(live.Stops.Select(s=>s.Job).ToList());
        RecordStep("morning");
        return Yes($"Morgenrunde · {live.Stops.Count} Arbeiten auf {live.Beds.Count(b=>b.Active)} Beeten.");
    }
}
