using System.Text.Json.Serialization;
using Bloom;

namespace Tal;

// Level 0 keeps the original economy. Existing saves need no eager rewrite.
// Grass and traffic can evolve visually without imposing a production penalty.
public enum NatureRule { Fallow, Spread, Traffic, Climate, Damage, Storm, Infestation }
public sealed record HabitatSettings(int Fallow=1,int Spread=1,int Traffic=1,int Climate=0,
    int Damage=0,int Storm=0,int Infestation=0)
{
    public int this[NatureRule rule]=>rule switch{
        NatureRule.Fallow=>Fallow,NatureRule.Spread=>Spread,NatureRule.Traffic=>Traffic,
        NatureRule.Climate=>Climate,NatureRule.Damage=>Damage,NatureRule.Storm=>Storm,
        NatureRule.Infestation=>Infestation,_=>throw new ArgumentOutOfRangeException(nameof(rule))
    };
    public bool Valid=>Enum.GetValues<NatureRule>().All(k=>this[k] is >=0 and <=3);
    public static readonly HabitatSettings Relaxed=new(0,0,0,0,0,0,0);
    public static readonly HabitatSettings Natural=new();
    public static readonly HabitatSettings Active=new(2,2,2,2,2,2,2);
}

[Flags]
public enum Injury
{
    None=0, Drought=1, Frost=2, Heat=4, WetRoots=8, Shade=16, Salt=32, Mineral=64, Nutrition=128,
    Crowding=256, Wind=512, Storm=1024, Wheel=2048, Mildew=4096, Insects=8192, Old=16384
}

public sealed record Observation(int Day,int Water,int Vigor,int Stress,int Damage,int Light,int Warmth,Injury Causes);

public sealed record CareNote(int Day,string Tool,decimal Litres=0)
{
    // Old entries retain their known day without guessing a time.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Minute {get;init;}
    // Visible surface water is a projection. The storage and consumption
    // calculations use only the measured soil reservoir.
    public float SurfaceWater(int day,double minutes){
        if(Tool!="water"||Day!=day||Minute is not int at||at>minutes)return 0;
        float duration=24+32*MathF.Sqrt((float)Litres);
        float t=Math.Clamp(((int)minutes-at)/duration,0,1);
        return 1-t*t*(3-2*t);
    }
    internal bool Valid(int start,int day)=>Day>=start&&Day<=day&&
        (Minute==null||Tool=="water"&&Minute is >=0 and <1440)&&(Tool switch{
        "water" or "tank"=>Measures.Fits(Litres,Unit.Litre,0.01m,Tool=="tank"?60m:12m),
        "sow" or "weed" or "feed" or "nurse"=>Litres==0,
        _=>false
    });
    public string Describe(int day){
        string when=Day==day?"heute":Day==day-1?"gestern":$"vor {day-Day} Tagen";
        if(Minute is int at)when+=$" um {at/60:00}:{at%60:00}";
        string how=Tool switch{
            "water"=>"Gießkanne","tank"=>"Regenstation","sow"=>"Aussaat","weed"=>"Gejätet",
            "feed"=>"Kompost gegeben",_=>"Befall behandelt"
        };
        return $"{how}{(Litres>0?" · "+Measures.Show(Litres,Unit.Litre):"")} · {when}";
    }
}

public sealed class PlantHistory
{
    public string Crop="";
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public byte[]? Shoots;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CareNote? Care;
    // Only keep a second entry if other work would hide the last real water dose.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CareNote? EarlierWater;
    [JsonIgnore] public CareNote? LastWater=>Care is {Litres:>0}?Care:EarlierWater;
    internal void Record(CareNote note){
        EarlierWater=note.Litres>0||note.Tool=="sow"?null:LastWater;
        Care=note;
    }
    public int Started,Last,Stress,Scar,Infection,Insects,StormDays,HeavyRain,Wheel,WaterDeficit;
    public long Pollination;
    public int SetDays,SeedGrade=1,Vigor=100,MatureDays,LastCut,Deferred;
    public int Consumption,Bonus,Missing,GradeChange;
    // Nächte dieser Kulturrunde, in denen das Beet während einer trockenen Phase zu wenig Wasser hatte.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Thirst;
    // Nächte dieser Kulturrunde, in denen das Beet während einer nassen Phase im Wasser stand.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Rot;
    // Nächte dieser Kulturrunde, in denen das Freilandbeet im Frühling unter die Frostgrenze seiner Kultur fiel.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Frost;
    // Hagelschläge dieser Kulturrunde auf das Freilandbeet.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Hail;
    public float LeanX,LeanZ;
    public Injury Causes,Scars;
    public bool Delayed;
    // Breeding: seed line of this stand (0 = trade seed), pending pollen donor,
    // day of the last genetic growth pause and stress days a hardy line absorbed.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Line,Sire,Held,Spared;
    public List<Observation> Days=[];

    internal bool Valid(int day)=>Started>=1&&Started<=day&&(Care==null||Care.Valid(Started,day))&&
        (EarlierWater==null||Care is {Litres:0,Tool:not "sow"}&&EarlierWater.Litres>0&&EarlierWater.Valid(Started,Care.Day))&&
        Last>=0&&Last<=day&&
        Stress is >=0 and <=100&&Scar is >=0 and <=100&&Infection is >=0 and <=100&&Insects is >=0 and <=100&&
        StormDays>=0&&HeavyRain>=0&&Wheel is >=0 and <=100&&WaterDeficit>=0&&Hail is >=0 and <=99&&
        Pollination>=0&&SetDays>=0&&Pollination<=100L*SetDays&&SeedGrade is >=0 and <=2&&
        Vigor is >=0 and <=115&&MatureDays>=0&&LastCut>=0&&LastCut<=day&&Deferred>=0&&
        Thirst is >=0 and <=99&&Rot is >=0 and <=99&&Frost is >=0 and <=99&&Consumption is >=0 and <=36&&Bonus is >=0 and <=1&&Missing is >=0 and <=100&&GradeChange is >=-1 and <=1&&
        Math.Abs(LeanX)<=1&&Math.Abs(LeanZ)<=1&&(int)Causes is >=0 and <=32767&&(int)Scars is >=0 and <=32767&&
        Line>=0&&Sire>=0&&Held>=0&&Held<=day&&(Held==0||Held>=Started)&&Spared is >=0 and <=2&&
        Days is {Count:<=12}&&Days.All(o=>o!=null)&&Days.Select(o=>o.Day).SequenceEqual(Days.Select(o=>o.Day).Distinct().Order())&&
        Days.All(o=>o.Day>=Started&&o.Day<=Last&&o.Water is >=0 and <=100&&o.Vigor is >=0 and <=115&&
            o.Stress is >=0 and <=100&&o.Damage is >=0 and <=100&&o.Light is >=0 and <=240&&
            o.Warmth is >=-100 and <=100&&(int)o.Causes is >=0 and <=32767);
}

public sealed record SeedBatch(int Count,int TotalGrade);
public sealed class Habitat
{
    public HabitatSettings Settings=new();
    public Dictionary<int,PlantHistory> Beds=[];
    public Dictionary<string,SeedBatch> Seeds=[];
    public Dictionary<int,int> Pruned=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public GroundCover? Land;
    public int Seasons;
    internal bool Valid(State state)
    {
        if(Settings is not {Valid:true}||Seasons<0||Seasons>state.Farm.Day||Land is {Valid:false}||
           Beds==null||Seeds==null||Pruned==null||Beds.Count>state.Farm.Tiles.Count)return false;
        foreach(var (id,r) in Beds)
            if(r==null||string.IsNullOrEmpty(r.Crop)||state.Farm.Find(id) is not {} bed||bed.Crop!=r.Crop||
                !Valley.ValidShoots(bed,r.Shoots)||!r.Valid(state.Farm.Day)||
                r.LastWater is {Minute:int at} dose&&dose.Day==state.Farm.Day&&at>state.Farm.Minutes)return false;
        return Seeds.All(x=>Valley.Content.Crop(x.Key)&&x.Value!=null&&x.Value.Count>0&&x.Value.Count<=100_000_000&&
            x.Value.TotalGrade>=0&&x.Value.TotalGrade<=2*x.Value.Count)&&
            Pruned.All(x=>x.Value>=1&&x.Value<=state.Farm.Day&&state.Trees.Any(t=>t.Id==x.Key));
    }
}

public sealed partial class Valley
{
    Habitat EnvironmentBook()=>Diary.Nature??=new();
    public HabitatSettings Nature=>Diary.Nature?.Settings??HabitatSettings.Natural;
    public void SetNature(HabitatSettings settings)
    {
        if(!settings.Valid)throw new ArgumentOutOfRangeException(nameof(settings));
        if(Nature==settings)return;
        EnvironmentBook().Settings=settings;
        Revision++;
    }

    public PlantHistory? History(Tile t)=>Diary.Nature?.Beds.GetValueOrDefault(t.Id) is {} state&&state.Crop==t.Crop?state:null;
    PlantHistory PlantState(Tile tile)
    {
        if(History(tile) is {} record)return record;
        return EnvironmentBook().Beds[tile.Id]=new(){Crop=tile.Crop,Started=F.Day};
    }
    internal void RemoveNature(int id)
    {
        Diary.Nature?.Beds.Remove(id);
        Diary.Nature?.Pruned.Remove(id);
        S.Water.Quality?.LastDose?.Remove(id);
    }

    public int SeedGrade(string key)=>Diary.Nature?.Seeds.GetValueOrDefault(key) is {} lot?
        Math.Clamp((lot.TotalGrade+lot.Count/2)/lot.Count,0,2):1;

    // Vitality of the saved seed is a state of this stand, not a heritable
    // trait. It travels with the seed lot of the line in the seed bank.
    int RememberSeed(Tile t)
    {
        if(History(t) is not {} state)return 1;
        int grade=state.Vigor<65||state.Scar>=35?0:state.Vigor>=93&&state.Stress<15?2:1;
        Diary.Nature!.Beds.Remove(t.Id);
        return grade;
    }

    // Own lines bring their line and seed vitality. Trade seed keeps the
    // pooled grade that saves from before the seed bank may still hold.
    void StartCrop(Tile t,int line=0)
    {
        var record=PlantState(t);
        if(Line(line) is {} strain){
            record.Line=line;
            record.SeedGrade=strain.SeedGrade;
            SeedOut(t.Crop,line,Planting.For(t).Portions);
        }else if(Diary.Nature!.Seeds.TryGetValue(t.Crop,out var lot)){
            record.SeedGrade=SeedGrade(t.Crop);
            int used=Math.Min(Planting.For(t).Portions,lot.Count);
            int left=lot.Count-used;
            if(left==0)Diary.Nature.Seeds.Remove(t.Crop);
            else Diary.Nature.Seeds[t.Crop]=new(left,Math.Clamp(lot.TotalGrade-used*record.SeedGrade,0,2*left));
        }
    }

    void Stubble(Tile t)
    {
        if(Diary.Nature is not {} book)return;
        if(t.Crop==""){book.Beds.Remove(t.Id);return;}
        if(History(t) is not {} r)return;
        r.LastCut=F.Day;r.MatureDays=r.SetDays=r.Missing=r.Bonus=r.GradeChange=r.Thirst=r.Rot=r.Frost=r.Hail=0;r.Pollination=0;
        r.Stress/=2;r.Infection/=2;r.Insects/=2;
        r.Delayed=false;
        // A fresh harvest takes the pollinated pods with it.
        r.Sire=r.Spared=0;
    }
}
