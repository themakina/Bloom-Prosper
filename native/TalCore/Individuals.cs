using Bloom;
using static System.Math;
namespace Tal;

// Fixed four-byte record per planting position. Height and water stress may
// recover. Necrosis remains on the older tissue. Decay is irreversible.
public readonly record struct Shoot(int Height,int Stress,int Necrosis,int Decay)
{
    public bool Dead=>Decay>0;
    public static Shoot Normal=>new(100,0,0,0);
    internal static Shoot Read(byte[] data,int i)=>new(data[4*i],data[4*i+1],data[4*i+2],data[4*i+3]);
    internal void Store(byte[] data,int i){
        data[4*i]=(byte)Height;data[4*i+1]=(byte)Stress;
        data[4*i+2]=(byte)Necrosis;data[4*i+3]=(byte)Decay;
    }
    internal bool Valid=>Height is >=42 and <=124&&Stress<=100&&Necrosis<=100&&Decay<=100&&(!Dead||Necrosis==100);
}

public sealed partial class Valley
{
    public Shoot Specimen(Tile bed,int index)
    {
        if(bed.Crop==""||(uint)index>=Planting.For(bed).Plants)throw new ArgumentOutOfRangeException(nameof(index));
        return History(bed)?.Shoots is {} list?Shoot.Read(list,index):Shoot.Normal;
    }

    // The greenhouse contains the same two-metre crop tray, with its own air.
    public Cell RootLocation(Tile t,int number)
    {
        var b=By(t.Id)!;
        var spacing=Planting.For(t);
        if(b.Form is {} shape){
            var root=shape.Roots(spacing.Plants)[number];
            return new((int)Floor(root.X),(int)Floor(root.Y));
        }
        float u=((number%spacing.Across+.5f)/spacing.Across-.5f)*1.77f;
        float v=((number/spacing.Across+.5f)/spacing.Rows-.5f)*1.76f;
        double theta=PI/180*b.Degrees;
        return new((int)Floor(b.X+u*Cos(theta)-v*Sin(theta)),(int)Floor(b.Z+v*Cos(theta)+u*Sin(theta)));
    }

    internal static bool ValidShoots(Tile bed,byte[]? data)
    {
        if(data==null)return true;
        if(!Planting.Valid(bed.Density)||!Content.Crop(bed.Crop))return false;
        int n=Planting.For(Content.Goods[bed.Crop],bed.Density).On(bed.SquareMetres).Plants;
        if(data.Length!=n*4)return false;
        int living=0;
        for(int i=0;i<n;i++){
            var shoot=Shoot.Read(data,i);
            if(!shoot.Valid)return false;
            if(!shoot.Dead)living++;
        }
        return living>0;
    }

    // Snapshot the common stand before changing any cell. Material returned
    // by a dead plant is recycled at the next soil update.
    int DevelopShoots(Tile t,PlantHistory history,BedSample input,int damage)
    {
        var layout=Planting.For(t);
        int count=layout.Plants,dead=0;
        var data=history.Shoots??=new byte[4*count];
        var site=By(t.Id)!;
        int hardy=Min(count-1,(int)(Wind.Noise(S.Seed,t.Id,history.Started)*count));
        int added=0;
        Dictionary<Cell,(LocalClimate air,LocalWind blow)> conditions=[];
        // Every plant meets the air of its own square metre at crown height.
        var gale=WindLoadOn(t);
        bool storm=(history.Causes&Injury.Storm)!=0;
        for(int i=0;i<count;i++){
            var root=RootLocation(t,i);
            if(!root.Inside)root=CentreOf(site);
            if(!conditions.TryGetValue(root,out var weather)){
                var wind=Climate.WindAt(root,DayWind,t.Id,site.Kind=="glass",gale.Crown);
                conditions[root]=weather=(Climate.At(root,t.Id,site.Kind=="glass"),wind);
            }
            var micro=weather.air;
            var old=data[i*4]==0?Shoot.Normal:Shoot.Read(data,i);
            if(old.Dead){
                int next=Min(100,old.Decay+(micro.GroundTemperature<2?0:micro.Rain>1?12:5));
                if(next>old.Decay)Decompose(root,next-old.Decay);
                (old with{Decay=next}).Store(data,i);dead++;continue;
            }
            float gene=Wind.Noise(S.Seed,t.Id,i,history.Started);
            float tendency=Wind.Noise(S.Seed,i,371+t.Id,history.Started);
            var ground=FloraAt(root);
            bool edge=i%layout.Across==0||i%layout.Across==layout.Across-1||i<layout.Across||i>=count-layout.Across;
            float pressure=Max(0,input.Range.Hours-micro.SunHours)*1.26f+ground.Compaction*.034f;
            pressure+=Max(0,weather.blow.Speed-.7f*gale.Plant.Strain)*.63f+(edge?0:Max(0,t.Density)*4);
            int stress=Clamp((int)Round(old.Stress*.51f+history.Stress*(.59f-.15f*gene)+pressure),0,100);
            // The further a gust goes beyond what the species bears, the more
            // tissue it tears. The outer rows take it, the stand behind is calmer.
            float exposed=storm?Clamp(weather.blow.Gust/gale.Plant.Lodge,.6f,1.6f)*(edge?1.12f:.94f):1;
            int injured=Min(100,old.Necrosis+(int)Round(damage*(.68f+.62f*tendency)*exposed));
            float target=91+19*gene+Min(6,micro.SunHours*.43f)+ground.Humus*.02f+(edge?1.7f:0)
                -stress*.21f-injured*.21f-.74f*pressure+(history.SeedGrade-1)*2;
            int growth=Clamp((int)Round(old.Height*.61f+target*.39f),42,124);
            // Keep at least one productive crown. No booked fruit or seed
            // disappears. Even the strongest rule preserves the basic harvest.
            bool severe=Nature.Damage==3&&!t.Ready&&i!=hardy&&injured>=90&&stress>=86&&
                (history.WaterDeficit>=5||history.StormDays>=3||history.Infection>=94);
            if(severe){
                new Shoot(growth,100,100,1).Store(data,i);
                dead++;added++;
            }else new Shoot(growth,stress,injured,0).Store(data,i);
        }
        if(added>0)F.Log.Events.Add($"Beet {t.Id} · {added} Pflanzen abgestorben. Ursache und verbleibende Ernte unter Vegetation → Bestand.");
        return dead;
    }

    void Decompose(Cell root,int amount)
    {
        var land=LandMemory();
        int i=root.Index;
        land.Litter[i]=ByteRange(land.Litter[i]+amount/2);
        land.Humus[i]=ByteRange(land.Humus[i]+Max(1,amount/6));
    }
}
