using System.Text.Json.Serialization;

namespace Tal;

// Litres by origin, complementary to the authoritative volume in Irrigation.
// A pre-existing barrel is never silently relabelled as pure rainwater.
public readonly record struct Blend(decimal Well=0,decimal Rain=0,decimal Pure=0,decimal Legacy=0)
{
    [JsonIgnore] public decimal Litres=>Well+Rain+Pure+Legacy;
    internal bool Valid=>Well>=0&&Rain>=0&&Pure>=0&&Legacy>=0&&Litres<=int.MaxValue;
    public static Blend operator +(Blend a,Blend b)=>new(a.Well+b.Well,a.Rain+b.Rain,a.Pure+b.Pure,a.Legacy+b.Legacy);
    public static Blend operator -(Blend a,Blend b)=>new(a.Well-b.Well,a.Rain-b.Rain,a.Pure-b.Pure,a.Legacy-b.Legacy);
    public Blend Portion(decimal litres){
        if(litres<0||litres>Litres)throw new ArgumentOutOfRangeException(nameof(litres));
        if(litres==0)return default;
        if(litres==Litres)return this;
        decimal residual=litres,remaining=Litres;
        decimal Share(decimal available){
            if(available==0||residual==0)return 0;
            decimal left=remaining-available;
            // Allocate any fractional residual to the last nonempty source, never to an absent one.
            decimal amount=Math.Clamp(decimal.Round(residual*available/remaining,12),Math.Max(0,residual-left),Math.Min(residual,available));
            remaining=left;residual-=amount;
            return amount;
        }
        return new(Share(Well),Share(Rain),Share(Pure),Share(Legacy));
    }
}

// Simplified closed carbonate buffer at 25 °C. These are game scenarios, not local measurements.
// Compute inorganic carbon from each source, mix it and alkalinity by volume, then solve charge balance.
public readonly record struct WaterValues(decimal Salt,decimal Ec,decimal Calcium,decimal Magnesium,decimal Alkalinity,double Ph)
{
    public decimal Hardness=>Calcium/7.14m+Magnesium/4.34m;
    const double K1=4.4668359215e-7,K2=4.6773514129e-11,Kw=1e-14;
    static double Fraction(double h)=>(K1*h+2*K1*K2)/(h*h+K1*h+K1*K2);
    static double Carbon(double ph,double alk){
        double h=Math.Pow(10,-ph);
        return (alk*.001+h-Kw/h)/Fraction(h);
    }
    static double Balance(double carbon,double alkalinity){
        double lo=3,hi=11;
        for(int i=0;i<42;i++){
            double mid=(lo+hi)*.5,h=Math.Pow(10,-mid);
            if(carbon*Fraction(h)+Kw/h-h<alkalinity*.001)lo=mid;
            else hi=mid;
        }
        return (lo+hi)*.5;
    }
    public static decimal WellSalts(uint seed)=>.32m+(seed%4)*.26m;
    public static decimal SaltGrams(Blend blend,uint seed)=>WellSalts(seed)*(blend.Well+blend.Pure*.1m)+.032m*blend.Rain;
    public static WaterValues? Mix(Blend mix,uint seed){
        if(!mix.Valid||mix.Litres<=0||mix.Legacy>0)return null;
        decimal salt=SaltGrams(mix,seed)/mix.Litres;
        decimal mineral=1+(seed%4)*.4m;
        decimal raw=mix.Well/mix.Litres,pure=mix.Pure/mix.Litres,rain=mix.Rain/mix.Litres;
        decimal rock=mineral*(raw+.1m*pure);
        decimal alk=2*rock+.04m*rain;
        double carbon=(double)raw*Carbon(7.7,(double)(2*mineral))+(double)pure*Carbon(6.7,(double)(.2m*mineral))+
            (double)rain*Carbon(5.8,.04);
        return new(salt,salt/.64m,42*rock+2*rain,11*rock+rain,alk,Balance(carbon,(double)alk));
    }
    // EC of the root-zone extract, not EC of the incoming irrigation water.
    public static decimal? CropLimit(string crop)=>crop switch{
        "bean" or "carrot"=>1m,"radish"=>1.2m,"lettuce"=>1.3m,"tomato"=>2.5m,_=>null
    };
}

public enum WaterOrigin { Well, Can, Tank }
public sealed record WaterReading(int Day,WaterOrigin Place,Blend Sample,bool Lab);
public sealed record WaterRecipe(decimal Well,decimal Barrel,bool Filter){
    [JsonIgnore] public decimal Input=>Filter?2*Well:Well;
    [JsonIgnore] public decimal Brine=>Input-Well;
    [JsonIgnore] public decimal Energy=>Input*(Filter?.006m:0);
    [JsonIgnore] public decimal Price=>Filter?Bloom.Euro.Round(.25m+.06m*Input):0;
    [JsonIgnore] public bool Valid=>Well is >=0 and <=12&&Barrel is >=0 and <=12&&
        Well+Barrel is >0 and <=12&&Well%.1m==0&&Barrel%.1m==0&&(!Filter||Well>0);
}

public sealed class WaterLedger
{
    // One mineral balance for the whole farm, with a sparse root-zone reservoir per used bed.
    public uint Seed;
    public decimal InitialTotal,InitialLegacy,Withdrawn,Caught,Rejected;
    public Blend Can,Tank,Used;
    public Dictionary<int,decimal> Root=[];
    // Source of the last actual application, kept apart from the salt mass.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<int,Blend>? LastDose;
    [JsonIgnore] internal Dictionary<int,Blend> Applied=>LastDose??=[];
    public decimal Out;
    // Cash is paid once, on collection. Unrounded cost shares follow mixed water
    // through the two vessels. A final withdrawal takes the entire residual.
    public decimal TreatmentPaid,CanCost,TankCost;
    [JsonIgnore] public decimal AppliedCost=>TreatmentPaid-CanCost-TankCost;
    static decimal Share(ref decimal amount,decimal litres,decimal available){
        if(litres==0||amount==0)return 0;
        decimal taken=available==litres?amount:decimal.Round(amount*litres/available,12);
        amount-=taken;
        return taken;
    }
    public List<WaterReading> Samples=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public WaterRecipe? Favourite;
    public int Since;
    public decimal SoilEc(int id)=>Root.GetValueOrDefault(id)/6.4m;
    public decimal BrineGrams()=>Rejected*WaterValues.WellSalts(Seed)*1.9m;
    public decimal TotalGrams()=>Withdrawn*WaterValues.WellSalts(Seed)+Caught*.032m;
    public decimal FoundGrams()=>Out+Root.Values.Sum()+WaterValues.SaltGrams(Can+Tank,Seed)+BrineGrams();

    public bool Valid(Irrigation w,int day,uint seed){
        if(Seed!=seed||Since<1||Since>day||InitialTotal<0||InitialTotal>w.Total||InitialLegacy is <0 or >72||
           Withdrawn<0||Caught<0||Rejected<0||Withdrawn>72m*(day-Since+1)||Caught>24m*(day-Since)||
           !Bloom.Euro.Valid(TreatmentPaid)||TreatmentPaid>Rejected*2.7m||TreatmentPaid<Rejected*.1m||
           CanCost<0||TankCost<0||CanCost>Can.Litres*2.7m||TankCost>Tank.Litres*2.7m||AppliedCost<0||
           Rejected*2>Withdrawn||Out<0||!Can.Valid||!Tank.Valid||!Used.Valid||
           Can.Litres!=w.Can||Tank.Litres!=w.Reserve||InitialTotal+Used.Litres+Rejected!=w.Total||
           Can+Tank+Used!=new Blend(Withdrawn-2*Rejected,Caught,Rejected,InitialLegacy)||
           Root==null||Root.Any(kv=>kv.Key<=0||kv.Value<=0)||Math.Abs(TotalGrams()-FoundGrams())>.00000001m||
           Favourite is {Valid:false}||Samples is not {Count:<=24})return false;
        int previous=day;
        foreach(var s in Samples){
            if(s==null||s.Day<Since||s.Day>previous||!Enum.IsDefined(s.Place)||!s.Sample.Valid||
                s.Sample.Litres!=.1m||s.Sample.Legacy!=0||s.Place==WaterOrigin.Well&&s.Sample!=new Blend(.1m))return false;
            previous=s.Day;
        }
        return true;
    }

    internal void Collect(decimal rain){Caught+=rain;Tank+=new Blend(Rain:rain);}
    internal void Fill(decimal litres,bool filter=false){
        Withdrawn+=filter?2*litres:litres;
        if(filter){
            decimal price=new WaterRecipe(litres,0,true).Price;
            TreatmentPaid+=price;CanCost+=price;
            Rejected+=litres;Can+=new Blend(Pure:litres);
        }
        else Can+=new Blend(litres);
    }
    internal void Move(decimal litres,bool toTank){
        var part=(toTank?Can:Tank).Portion(litres);
        if(toTank){
            TankCost+=Share(ref CanCost,litres,Can.Litres);
            Can-=part;Tank+=part;
        }else{
            CanCost+=Share(ref TankCost,litres,Tank.Litres);
            Tank-=part;Can+=part;
        }
    }
    internal Blend Consume(decimal litres,WaterOrigin source,int bed=0,decimal runoff=0){
        Blend part;
        switch(source){
            case WaterOrigin.Well:Withdrawn+=litres;part=new(litres);break;
            case WaterOrigin.Tank:part=Tank.Portion(litres);Share(ref TankCost,litres,Tank.Litres);Tank-=part;break;
            default:part=Can.Portion(litres);Share(ref CanCost,litres,Can.Litres);Can-=part;break;
        }
        Used+=part;
        var salt=WaterValues.SaltGrams(part,Seed);
        if(bed==0)Out+=salt;
        else {
            if(litres>0)Applied[bed]=part;
            if(salt>0)Root[bed]=Root.GetValueOrDefault(bed)+salt;
            if(runoff>0)Leach(bed,runoff/(10+runoff));
        }
        return part;
    }
    internal void Leach(int id,decimal fraction){
        if(!Root.TryGetValue(id,out var before))return;
        decimal after=Math.Min(before,decimal.Round(before*(1-fraction),12));
        Out+=before-after;
        if(after==0)Root.Remove(id);
        else Root[id]=after;
    }
}
