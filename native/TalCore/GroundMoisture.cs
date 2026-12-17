using Bloom;
using static System.MathF;

namespace Tal;

// The valley keeps one value for its open ground (Water.OpenGround): a rainy
// day soaks it, every dry day takes a share. Each field dries at its own pace
// on top of that: as fast as its evaporation on the day compared with the
// open meadow of the valley (sun, shade, wind, air, soil and slope come from
// the microclimate), slower in a hollow and near open water, faster on a
// crest and on a gravel path. Worked out per field when first asked and
// anew each day and weather, nothing in the save.
public sealed partial class ClimateGrid
{
    float[]? drying; // pace per field, 0 until asked, NaN without soil
    float meadow;
    string dryingSky="";

    // Roofs, glass and water keep the rain off or hold no soil.
    internal static bool Covered(Site site)=>site.Kind is "house" or "inn" or "hut" or "shed" or "glass"
        or "kitchen" or "coop" or "market" or "stand" or "terrace" or "pond" or "lake"||site.Kind=="path"&&site.Pavers;

    // How fast the ground of a field dries compared with the open meadow,
    // NaN where it holds no soil the rain reaches.
    public float Drying(Cell p)
    {
        if(!p.Inside)return float.NaN;
        if(drying==null||dryingSky!=farm.F.Weather){
            drying=new float[Side*Side];
            dryingSky=farm.F.Weather;
            meadow=Meadow();
        }
        ref float pace=ref drying[p.Index];
        if(pace==0)pace=Pace(p);
        return pace;
    }

    // What makes the ground of a field dry faster or slower than the open
    // meadow, strongest first.
    public IReadOnlyList<string> DryingReasons(Cell p)
    {
        var reasons=new List<(float Weight,string Name)>();
        if(!p.Inside||float.IsNaN(Drying(p)))return [];
        int i=p.Index;
        var site=owner[i]>0?farm.By(owner[i]):null;
        var here=At(p,owner[i]>0?owner[i]:0);
        if(here.Shade>.45f)reasons.Add((here.Shade,"Schatten"));
        else if(here.Shade<.05f&&Drying(p)>1.1f)reasons.Add((.4f,"Sonne"));
        if(here.Shelter>.4f)reasons.Add((here.Shelter,"Windschutz"));
        else if(here.Breeze>5)reasons.Add((here.Breeze/10,"Wind"));
        var (hollow,damp)=Lie(p);
        if(hollow>Sink)reasons.Add((hollow,"Senke"));
        else if(hollow<-Sink)reasons.Add((-hollow,"Kuppe"));
        if(damp>.2f)reasons.Add((damp,"Wasser nah"));
        if(site?.Kind=="path")reasons.Add((.6f,"Kies"));
        if(here.Ground is SoilKind.Sand)reasons.Add((.5f,"Sand"));
        else if(here.Ground is SoilKind.Ton)reasons.Add((.5f,"Ton"));
        return reasons.OrderByDescending(r=>r.Weight).Select(r=>r.Name).ToList();
    }

    // From this lie on a field counts as a hollow or a crest: the fields
    // around it lie on average 9 cm higher or lower than its middle.
    internal const float Sink=.3f;
    // The lie of a field: positive in a hollow, negative on a crest, and
    // how close open water is.
    internal (float Hollow,float Damp) Lie(Cell p)
    {
        float around=0,damp=0;int n=0;
        for(int x=-3;x<=3;x++)for(int z=-3;z<=3;z++){
            int d=x*x+z*z;
            var q=p.Offset(x,z);
            if(d==0||d>9||!q.Inside)continue;
            if(d<=4){around+=baseHeight[q.Index];n++;}
            damp=Max(damp,water[q.Index]*(1-Sqrt(d)*.25f));
        }
        float hollow=n>0?Math.Clamp((around/n-baseHeight[p.Index])/.3f,-1,1):0;
        return (hollow,damp);
    }

    // Evaporation of the open meadow on the day, from every third field of
    // the valley in both directions.
    float Meadow()
    {
        double sum=0;
        int n=0;
        for(int z=1;z<Side;z+=3)for(int x=1;x<Side;x+=3){
            int i=z*Side+x;
            if(owner[i]>0&&farm.By(owner[i])!=null)continue;
            sum+=At(Cell.At(i),0).Evaporation;
            n++;
        }
        return n>0?(float)(sum/n):0;
    }

    float Pace(Cell p)
    {
        int i=p.Index;
        var site=owner[i]>0?farm.By(owner[i]):null;
        if(site!=null&&Covered(site))return float.NaN;
        float r=meadow>0?At(p,owner[i]>0?owner[i]:0).Evaporation/meadow:1;
        var (hollow,damp)=Lie(p);
        r*=hollow>0?1-.4f*hollow:1-.25f*hollow;
        r*=1-.5f*damp;
        if(site?.Kind=="path")r*=1.5f;
        return Math.Clamp(r,.3f,2.2f);
    }
}

public sealed partial class Valley
{
    // Points the open meadow has lost since the last rain: the valley value,
    // and once that is spent a quarter of a soak for every dry day, so that
    // in a long drought the slow fields dry out as well. Rain soaks them all.
    int Deficit=>F.Weather=="rain"?0:Math.Max(100-S.Water.OpenGround,25*DryDays);
    int OpenMoisture(float rate)=>(int)Round(Math.Clamp(100-Deficit*rate,0,100));

    // Moisture of the ground at its place in percent: a bed has its own soil
    // water, open ground follows the valley at the pace of the field. None
    // under roofs, glass, paving and water.
    public int? GroundMoisture(Cell p)
    {
        if(!p.Inside)return null;
        if(At(p) is {Kind:"bed"} site&&F.Find(site.Id) is {} bed)return Game.Moisture(bed);
        float rate=Climate.Drying(p);
        return float.IsNaN(rate)?null:OpenMoisture(rate);
    }
}
