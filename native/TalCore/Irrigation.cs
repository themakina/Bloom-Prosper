using Bloom;
using System.Text.Json.Serialization;

namespace Tal;

/// <summary>One finite well, a hand can and the optional shared rain barrel. Legacy moisture goals use whole litres. Metered doses use centilitres.</summary>
public sealed class Irrigation
{
    internal const int Quota = 72;
    const int PointsPerLitre = 10;

    public int LitresPerCan => 12;
    public int WellCapacity => Quota;
    public int TankCapacity => 60;
    public int RainCollection => 24;

    // The current map has one regional weather cell. Newly dug beds inherit its
    // exposed topsoil reservoir. Planted beds have their own daily uptake.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]
    public int OpenGround;
    // Fraction of outdoor surfaces still covered at midnight. It is not
    // stored irrigation water and may never increase the usable supply.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]
    public int SnowAtDawn;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public WaterLedger? Quality;
    public decimal Can, Well = Quota;
    public decimal Reserve;
    public decimal Daily, Total, Pumped;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StationProgram? Program;
    public StationProgram Settings()=>Program??new();
    public void RemoveStation(){Program=null;Limit=55;Auto=true;}
    public int Limit = 55;
    public bool Auto = true;

    // Called exactly once after Game.Finish. Only a built collector can receive rain.
    public void Dawn(bool rain)
    {
        Validate();
        decimal nextReserve = rain ? Math.Min(TankCapacity, Reserve + RainCollection) : Reserve;
        if (Total + Quota + Can + nextReserve > int.MaxValue)
            throw new InvalidDataException("Wasserzähler außerhalb des Messbereichs.");
        Well = Quota;
        Daily = 0;
        Quality?.Collect(nextReserve-Reserve);
        Reserve = nextReserve;
    }

    public decimal Fill()
    {
        Validate();
        decimal litres = Math.Min(Well, LitresPerCan - Can);
        Quality?.Fill(litres);
        Well -= litres;
        Can += litres;
        return litres;
    }

    public decimal Store()
    {
        Validate();
        decimal litres = Math.Min(Can, TankCapacity - Reserve);
        Quality?.Move(litres,true);
        Can -= litres;
        Reserve += litres;
        return litres;
    }

    static int Litres(int points) => (points + PointsPerLitre - 1) / PointsPerLitre;

    // Rain has already entered exposed beds. A sheltered crop may still have a deficit.
    internal static int Deficit(Tile bed)
    {
        if (!bed.Bed || bed.Crop == "" || bed.Water) return 0;
        if (bed.Soil is null || bed.Crop is null || !bed.Soil.ValidMoisture ||
            !Valley.Content.Goods.TryGetValue(bed.Crop, out var crop) || crop.Days < 1)
            throw new InvalidDataException("Ungültige Pflanze oder Bodenfeuchte.");
        return bed.Ready ? 0 : Math.Max(0, Planting.For(bed).Water - bed.Soil.Moisture);
    }

    // A reference bed holds 10 l at saturation. Scale the volume per
    // moisture point and draw whole centilitres from the same water ledger.
    static decimal ToLitres(Tile bed,decimal points)=>decimal.Ceiling(Math.Max(0,points)*Decimals.From(bed.SquareMetres)*2.5m)/100m;
    public static decimal After(Tile bed,decimal litres)=>Math.Min(100m,decimal.Floor((bed.Soil.ExactMoisture+litres*40m/Decimals.From(bed.SquareMetres))*10m+.00000001m)/10m);
    internal static decimal Missing(Tile bed){
        int points=Deficit(bed);
        return points==0?0:ToLitres(bed,points-bed.Soil.Centilitres*.1m);
    }

    // Resolve demand at the bed. Rain, growth and nightfall can invalidate a forecast.
    public int Need(Tile bed) => Need(bed,null);
    public int Need(Tile bed,int? target)
    {
        if(target is <0 or >100)throw new ArgumentOutOfRangeException(nameof(target));
        int gap=Deficit(bed);
        if(gap==0)return 0;
        if(bed.SquareMetres!=4)return (int)decimal.Ceiling(ToLitres(bed,Math.Max(gap,(target??100)-bed.Soil.Moisture)-bed.Soil.Centilitres*.1m));
        return Litres(Math.Max(gap,(target??100)-bed.Soil.Moisture));
    }

    // A null dose retains the pre-0.2.0.21 whole-litre moisture target.
    // Zero adapts exactly to the current deficit. A fixed amount is capped at saturation.
    internal static bool ValidDose(decimal? dose) => dose==null||Measures.Fits(dose.Value,Unit.Litre,0,10);

    internal static bool ValidPour(decimal? dose,Tile? bed)=>ValidDose(dose)||
        bed is {SquareMetres:>4}&&dose is >10 and <=84&&dose%.01m==0;
    public decimal Required(Tile bed,int? target,decimal? dose)
    {
        if(dose==null){
            int need=Need(bed,target);
            if(need==0||bed.SquareMetres==4)return need;
            return ToLitres(bed,Math.Max(target??100,Planting.For(bed).Water)-bed.Soil.ExactMoisture);
        }
        if(!ValidPour(dose,bed)||target!=null)throw new ArgumentOutOfRangeException(nameof(dose));
        decimal gap=Missing(bed);
        if(gap==0||dose==0)return gap;
        return Math.Min(dose.Value,ToLitres(bed,100-bed.Soil.ExactMoisture));
    }

    public WaterPreview Preview(Tile bed,int? target,decimal? dose)
    {
        decimal need=Required(bed,target,dose);
        decimal draw=0,can=Can,apply=0;
        while(apply<need){
            if(can<need-apply&&draw<Well){
                decimal refill=Math.Min(Well-draw,LitresPerCan-can);can+=refill;draw+=refill;
            }
            if(can==0)break;
            decimal give=Math.Min(can,need-apply);apply+=give;can-=give;
        }
        decimal start=bed.Soil.ExactMoisture;
        int goal=bed.Soil.Moisture+Deficit(bed);
        return new(start,After(bed,apply),goal,need,apply,draw,Can+draw-apply,Well-draw){SquareMetres=Decimals.From(bed.SquareMetres)};
    }

    public decimal Water(Tile bed) => Water(bed,null);
    internal decimal Water(Tile bed,int? target) => Give(bed,target,null);
    internal decimal Give(Tile bed,int? target,decimal? dose,TrialBook? studies=null)
    {
        Validate();
        decimal litres=Math.Min(Can,Required(bed,target,dose));
        if(litres==0)return 0;
        Apply(bed,litres,WaterOrigin.Can,studies);
        return litres;
    }

    internal decimal ContinuePour(Tile bed,decimal remainder,TrialBook? studies){
        Validate();
        decimal amount=Math.Min(Can,Math.Min(remainder,ToLitres(bed,100-bed.Soil.ExactMoisture)));
        if(amount>0)Apply(bed,amount,WaterOrigin.Can,studies);
        return amount;
    }
    public decimal Sprinkle(IEnumerable<Tile> covered)
    {
        Validate();
        return Dispense(covered,Auto,Limit,Settings(),true);
    }

    internal decimal Dispense(IEnumerable<Tile> covered,bool on,int limit,StationProgram program,bool commit,TrialBook? studies=null)=>
        Supply(covered,on,limit,program,commit,studies,null);

    // reached nennt jedes Beet, das die Verteilung erreicht, auch in der Vorschau ohne commit.
    internal decimal Supply(IEnumerable<Tile> covered,bool on,int limit,StationProgram program,bool commit,
        TrialBook? studies,Action<Tile,decimal>? applied,Action<Tile>? reached=null)
    {
        if (!on || Reserve == 0) return 0;
        decimal budget=Math.Min(Reserve,program.Flow(Pumped));
        decimal initial = budget;
        // An overlapping nozzle must not create another demand. The driest beds go first,
        // stable across reloads. A short dose that cannot enable growth stays in the barrel.
        var plan = covered.DistinctBy(b => b.Id)
            .Select(b => (Bed: b, Dose: program.Fine||b.SquareMetres!=4?Missing(b):Litres(Deficit(b))))
            .Where(item => item.Dose > 0 && item.Bed.Soil.Moisture < limit)
            .OrderBy(item => item.Bed.Soil.ExactMoisture).ThenBy(item => item.Bed.Id).ToArray();
        foreach (var (bed, litres) in plan)
        {
            if (litres > budget) continue;
            budget-=litres;
            reached?.Invoke(bed);
            if(commit){
                Apply(bed,litres,WaterOrigin.Tank,studies);
                applied?.Invoke(bed,litres);
                Pumped += litres;
            }
            if (budget == 0) break;
        }
        return initial-budget;
    }

    internal Blend Consume(decimal litres,WaterOrigin source=WaterOrigin.Can,int bed=0,decimal runoff=0){
        decimal available=source switch{WaterOrigin.Well=>Well,WaterOrigin.Tank=>Reserve,_=>Can};
        if(litres<0||litres>available||litres%.01m!=0||!Enum.IsDefined(source))
            throw new InvalidOperationException("Ungültige Wasserentnahme.");
        Blend part=Quality?.Consume(litres,source,bed,runoff)??default;
        if(source==WaterOrigin.Well)Well-=litres;
        else if(source==WaterOrigin.Tank)Reserve-=litres;
        else Can-=litres;
        Total=checked(Total+litres);
        Daily+=litres;
        return part;
    }
    void Apply(Tile bed,decimal litres,WaterOrigin source,TrialBook? studies)
    {
        decimal runoff=Math.Max(0,litres-(100-bed.Soil.ExactMoisture)*Decimals.From(bed.SquareMetres)/40);
        decimal before=Quality?.AppliedCost??0;
        var mix=Consume(litres,source,bed.Id,runoff);
        studies?.Watered(bed.Id,litres,source==WaterOrigin.Tank,Quality==null?null:mix,Quality?.Seed??0,
            (Quality?.AppliedCost??0)-before);
        // The normal growth step consumes this reservoir. The binary Water flag would refill it.
        bed.Soil.SetMoisture(After(bed,litres));
    }

    public void Validate()
    {
        if (Program!=null&&!Program.Valid(Pumped))throw new InvalidDataException("Ungültiges Stationsprogramm.");
        if (SnowAtDawn is < 0 or > 100)throw new InvalidDataException("Schneedecke außerhalb von 0 bis 100 %.");
        if (OpenGround is < 0 or > 100)throw new InvalidDataException("Feuchte der Freifläche außerhalb von 0 bis 100 %.");
        if(Can%.01m!=0||Well%.01m!=0||Reserve%.01m!=0||Pumped%.01m!=0||Daily%.01m!=0||Total%.01m!=0)
            throw new InvalidDataException("Wasser in Schritten von 0,01 l messen.");
        if (Can < 0 || Can > LitresPerCan || Well < 0 || Well > WellCapacity ||
            Reserve < 0 || Reserve > TankCapacity || Limit is < 1 or > 100 ||
            Daily < 0 || Daily > Total || Pumped < 0 || Pumped > Total ||
            Total + Well + Can + Reserve > int.MaxValue ||
            Daily + Well + Can + Reserve > WellCapacity + LitresPerCan + TankCapacity)
            throw new InvalidDataException("Wasserstand, Verbrauch oder Sensorschwelle ungültig.");
    }
}

public readonly record struct WaterPreview(decimal Before,decimal After,int Goal,decimal Need,
    decimal Given,decimal Draw,decimal CanAfter,decimal WellAfter)
{
    public decimal SquareMetres {get;init;}=4;
    public decimal Short=>decimal.Ceiling(Math.Max(0,Goal-After)*SquareMetres*2.5m)/100m;
    public decimal Runoff=>Math.Max(0,Given-(100-Before)*SquareMetres/40m);
}

public sealed record StationProgram(int Radius=6,int Quota=60,decimal ServicedAt=0)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Fine {get;init;}
    public const int Interval=240;
    public bool Valid(decimal total)=>Radius is >=1 and <=6&&Quota is >=1 and <=60&&ServicedAt>=0&&ServicedAt<=total&&ServicedAt%.01m==0;
    public bool Due(decimal total)=>total-ServicedAt>=Interval;
    public int Flow(decimal total)=>Math.Min(Quota,Due(total)?30:60);
}

public sealed record StationDraft(int Site,bool Auto,int Limit,int Radius,int Quota){public bool Fine{get;init;}}
public sealed record StationEstimate(bool Ok,string Message,int Covered=0,decimal Litres=0);
public sealed partial class Valley
{
    // One sustained rainy day saturates the topsoil (10 l available per 4 m²).
    // Only the daily change collects roof water. Reapplying saturation when a
    // rainy save is loaded cannot create another tank fill or alter water usage.
    internal void RainOnSoil(){
        if(F.Weather!="rain")return;
        S.Water.OpenGround=100;
        var roofs=S.Sites.Where(b=>b.Kind=="glass").Select(b=>b.Id).ToHashSet();
        foreach(var bed in F.Tiles)if(!roofs.Contains(bed.Id))bed.Soil.SetMoisture(100);
        foreach(var tree in S.Trees)tree.Moisture=4;
    }
    void NewMorning(){
        bool rain=F.Weather=="rain";
        S.Water.Dawn(rain&&Pump is {} station&&Connected(station.Id));
        DryWell();
        foreach(var worker in S.People)worker.SoilMarks=0;
        if(rain){
            RainOnSoil();
            if(S.Water.Quality is {} q){
                foreach(var b in S.Sites)if(b.Kind=="bed")q.Leach(b.Id,.55m);
            }
        }
        else S.Water.OpenGround=Math.Max(0,S.Water.OpenGround-25-(DryRule>0?5*DryStage:0));
    }
    public const decimal ServiceFee=8;
    public StationDraft? CurrentStation()
    {
        if(Pump==null)return null;
        var w=S.Water;var p=w.Settings();
        return new(Pump.Id,w.Auto,w.Limit,p.Radius,p.Quota){Fine=p.Fine};
    }
    IEnumerable<Tile> Irrigated(Site pump,int radius)=>S.Sites.Where(x=>x.Grows&&x.Owner==0&&Range(x,pump)<=radius).Select(x=>F.Find(x.Id)!);
    internal decimal WaterAtDusk(Site pump){
        var w=S.Water;var program=w.Settings();
        return w.Supply(Irrigated(pump,program.Radius),w.Auto,w.Limit,program,true,Diary.Trials,
            (bed,litres)=>PlantState(bed).Record(new(F.Day,"tank",litres)));
    }
    public StationEstimate Estimate(StationDraft plan)
    {
        if(Pump is not { Owner:0 } plant||plan.Site!=plant.Id)return new(false,"Die Station ist nicht mehr verfügbar.");
        var w=S.Water;var p=w.Settings() with{Radius=plan.Radius,Quota=plan.Quota,Fine=plan.Fine};
        if(!p.Valid(w.Pumped)||plan.Limit is <1 or >100)return new(false,"Einstellung außerhalb des zulässigen Bereichs.");
        var tiles=Irrigated(plant,p.Radius).ToList();
        bool rain=F.Weather=="rain";
        decimal litres=w.Dispense(tiles,plan.Auto,plan.Limit,p,false);
        return new(true,!plan.Auto?"Automatik aus":rain&&litres>0?"Nur unter Glas bewässern":rain?"Freiland durch Regen versorgt":w.Reserve==0?"Tonne leer":
            tiles.Count==0?"Keine Beete in Reichweite":litres==0?"Keine passende Dosis":"Verteilung um Mitternacht",tiles.Count,litres);
    }
    public Result ProgramStation(StationDraft plan)
    {
        var proposal=Estimate(plan);
        if(!proposal.Ok)return Result.No(proposal.Message);
        var w=S.Water;
        w.Program=w.Settings() with{Radius=plan.Radius,Quota=plan.Quota,Fine=plan.Fine};
        w.Auto=plan.Auto;w.Limit=plan.Limit;Revision++;
        return Result.Yes("Stationsprogramm gespeichert.");
    }
    public Result EmptyStation(int id){
        if(Pump is not {Owner:0} pump||pump.Id!=id||S.Water.Reserve<=0||Busy)return Result.No("Station nicht bereit.");
        var w=S.Water;
        decimal removed=w.Reserve;
        w.Consume(removed,WaterOrigin.Tank);Revision++;
        return Result.Yes(Measures.Show(removed,Unit.Litre)+" abgelassen und im Wasserverbrauch erfasst.");
    }
    public Result ServiceStation(int id)
    {
        if(Pump is not {Owner:0} plant||plant.Id!=id)return Result.No("Keine eigene Regenstation.");
        var w=S.Water;var p=w.Settings();
        if(!p.Due(w.Pumped))return Result.No("Der Filter ist noch in Ordnung.");
        if(F.Money<ServiceFee)return Result.No("Für den Filter fehlen "+Euro.Show(ServiceFee-F.Money)+".");
        Pay("Filterwechsel",ServiceFee);
        w.Program=p with{ServicedAt=w.Pumped};Revision++;
        return Result.Yes("Filter ersetzt. Volle Durchflussleistung verfügbar.");
    }
}
