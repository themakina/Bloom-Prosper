using Bloom;
using static System.Math;

namespace Tal;

// One update after irrigation but before the common growth and bookkeeping
// step. The profile is taken from the plant atlas, including old cultivars.
public readonly record struct PlantRange(int Low,int High,int Hours,int Root,int Stem,bool Flowers)
{
    public static PlantRange For(PlantProfile p)
    {
        var (low,high)=p.Climate switch{"kühl"=>(-4,23),"warm"=>(8,34),_=>(0,30)};
        return new(low,high,p.Shade?3:p.Climate=="warm"?7:5,p.Root,p.Height,
            p.Use is "Frucht" or "Hülse"||p.Key is "sunflower" or "pumpkin" or "tomato" or "zucchini" or "pea" or "bean");
    }
}

public readonly record struct BedSample(LocalClimate Site,Vegetation Soil,PlantRange Range,Injury Causes,
    int Water,int Loss,int Burden,int Pollination,int Neighbours,WaterValues? Irrigation);

public sealed partial class Valley
{
    // Never increase a contracted quantity above the variety/density forecast.
    // Successful pollination can retain a portion at risk and improve the grade.
    GrowthImpact Response(Tile tile)
    {
        if(History(tile) is not {} r)return default;
        var settings=Nature;
        bool yield=settings.Damage>0;
        // Die Linie verschiebt den möglichen Ertrag. Trockenstress, Fäulnis, Frost, Hagel und Dauerschaden treffen
        // dieselbe Ernte nur einmal: Es gilt der stärkere Verlust, die Mindesternte schützt der Anbaukern.
        var (missing,grade)=DryToll(tile);
        var rot=WetToll(tile);
        var frost=FrostToll(tile);
        var hail=HailToll(tile);
        missing=Max(missing,Max(rot.Missing,Max(frost.Missing,hail.Missing)));grade=Min(grade,Min(rot.Grade,Min(frost.Grade,hail.Grade)));
        int damage=yield?DamageGrade(tile,r.GradeChange):0;
        return new(Max(yield?r.Missing:0,missing)-BredYield(tile,r),grade<0?grade:damage,
            settings.Climate>0||DryRule>0?r.Consumption:0,
            r.Last==F.Day&&(settings.Climate>0&&r.Delayed||r.Held==F.Day));
    }

    // Die Note aus dem Schadensmodell. Standortstress (Salz, Schatten, Enge, Klima) und Nährstoffmangel kosten die Güte
    // bereits im Anbaukern, das Schadensmodell rechnet dieselben Lasten mit: Auch hier gilt der stärkere Verlust, nicht
    // die Summe (BP-040). Die Ernteversicherung vergleicht mit derselben Regel.
    internal int DamageGrade(Tile tile,int change)=>change<0&&(tile.Exposure>=2||F.Options.Nutrients&&tile.Soil.Deficit)?0:change;

    public static Cell CentreOf(Site b)=>new((int)Floor(b.X),(int)Floor(b.Z));

    public BedSample InspectPlant(Tile t)
    {
        if(t.Crop==""||By(t.Id) is not {} site)throw new ArgumentException("Kein bepflanztes Beet",nameof(t));
        var sky=ClimateAt(site);
        var centre=CentreOf(site);
        var soil=FloraAt(centre);
        var botany=Atlas.Profiles[t.Crop];
        var traits=PlantRange.For(botany);
        var history=History(t);
        var pattern=Planting.For(t);
        var rules=Nature;
        var q=S.Water.Quality;
        WaterValues? source=q?.LastDose?.GetValueOrDefault(t.Id) is {Litres:>0} dose?
            WaterValues.Mix(dose,S.Seed):null;
        int water=Game.Moisture(t),nearby=0,diversity=0;
        int required=pattern.Water;
        int demand=Clamp((int)Round(sky.Evaporation*(traits.Root>1?.73:1.07)*(t.Density>0?1.12:1)
            *(1+soil.Compaction*.0018-soil.Humus*.001)),0,24);
        int burden=0;
        var flags=Injury.None;
        void Risk(Injury cause,int amount){flags|=cause;burden+=amount;}
        foreach(var other in F.Tiles){
            if(other==t||other.Crop==""||other.Age==0)continue;
            double dx=other.X-t.X,dz=other.Y-t.Y,d=dx*dx+dz*dz;
            if(d>36)continue;
            var p=Atlas.Profiles[other.Crop];
            if(d<=6&&p.Root==traits.Root&&other.Density>=0&&t.Density>=0)nearby++;
            if(other.Crop!=t.Crop&&other.Age*2>=other.Definition.Days)diversity+=5;
        }
        int flowers=0,count=0;
        {
            var meadow=Diary.Nature?.Land;
            for(int dx=-3;dx<=3;dx++)for(int dz=-3;dz<=3;dz++){
                var p=centre.Offset(dx,dz);
                if(!p.Inside||Plot(p)!=Plot(centre))continue;
                count++;
                if(Climate.OpenGround(p))flowers+=meadow?.Flowers[p.Index]??128;
            }
        }
        int pollination=F.Season==3?0:Clamp(41+Min(18,diversity)+(count==0?17:flowers/count/7)
            +(F.Weather=="sun"?21:F.Weather is "rain" or "snow"?-18:4)-(sky.Glass?16:0)
            -(int)Max(0,sky.Breeze-4)*3,0,100);
        if(water<required&&!t.Ready)Risk(Injury.Drought,19+Min(13,(required-water)/3));
        if(sky.Temperature<traits.Low||sky.GroundTemperature<traits.Low-1)Risk(Injury.Frost,sky.Temperature<0?23:11);
        if(sky.Temperature>traits.High||sky.GroundTemperature>traits.High+2)Risk(Injury.Heat,15);
        if(water>=93&&(history?.HeavyRain??0)>0&&(sky.Ground==SoilKind.Ton||soil.Compaction>74))Risk(Injury.WetRoots,16);
        if(sky.SunHours<traits.Hours&&sky.Shade>.21f)Risk(Injury.Shade,10);
        if(Diary.SiteEffects&&q!=null&&WaterValues.CropLimit(t.Crop) is {} limit&&q.SoilEc(t.Id)>limit)
            Risk(Injury.Salt,15);
        if(source is {} mix&&(mix.Ph is <5.55 or >7.62||mix.Hardness>19)&&traits.Root<=2)Risk(Injury.Mineral,6);
        if(F.Options.Nutrients&&(t.Soil.Deficit||t.Soil.N<pattern.N||t.Soil.P<pattern.P||t.Soil.K<pattern.K))
            Risk(Injury.Nutrition,13);
        if((nearby>=2&&t.Density>0)||(!sky.Glass&&t.Weed&&F.Options.Weeds))Risk(Injury.Crowding,8);
        // Wind counts at the height of the crown, against the limits of the species.
        var gale=WindLoadAt(t,site,centre,DayWind);
        if(gale.Level>=WindStrain.Strained)Risk(Injury.Wind,7);
        if(rules.Storm>0&&gale.Level>=WindStrain.Lodging)
            Risk(Injury.Storm,(gale.Level==WindStrain.Breaking?12:8)*rules.Storm);
        if(rules.Traffic>1&&history?.Wheel>0)Risk(Injury.Wheel,Min(30,history.Wheel));
        if(rules.Infestation>0&&history?.Infection>=26)Risk(Injury.Mildew,14);
        if(rules.Infestation>0&&history?.Insects>=26)Risk(Injury.Insects,12);
        if(t.Ready&&history?.MatureDays>t.Definition.Days+1)Risk(Injury.Old,9);
        return new(sky,soil,traits,flags,water,demand,Clamp(burden,0,64),pollination,nearby,source);
    }

    public int EvaporationLoss(Tile t,BedSample current)=>
        t.Ready||!F.Options.Reserve?0:Min(36,(current.Loss*Nature.Climate+1)/2+DryEvaporation(t));

    // Persist the shoot angle response in steps of 0.01 %. Last-bit differences
    // in the native trigonometry and in older saves should not accumulate.
    internal static float LeanToLight(float previous,float light)
    {
        const int scale=10_000;
        int Units(float x)=>(int)Round(Clamp((double)x,-1,1)*scale);
        int weighted=71*Units(previous)+29*Units(light);
        return (weighted+Sign(weighted)*50)/100/(float)scale;
    }

    internal void VegetationNight()
    {
        // Fruit growth has just been booked. A previous inspection of the
        // orchard must never change the night's geometry or crop outcome.
        climate=null;
        FrostEvening();
        HeatEvening();
        DownpourEvening();
        bool hail=HailToday;
        var rules=Nature;
        int delayed=0,injured=0,health=0,thirsty=0,soaked=0,bitten=0;
        foreach(var t in F.Tiles){
            if(t.Crop=="")continue;
            var r=PlantState(t);
            if(r.Last==F.Day)continue;
            var a=InspectPlant(t);
            var micro=a.Site;
            bool dry=a.Causes.HasFlag(Injury.Drought);
            r.Last=F.Day;r.Causes=a.Causes;
            r.HeavyRain=a.Water>=93?r.HeavyRain+1:0;
            r.WaterDeficit=dry?r.WaterDeficit+1:0;
            if(dry&&DryStress(t)){r.Thirst=Min(99,r.Thirst+1);thirsty++;}
            if(Waterlogged(t,a.Water)){r.Rot=Min(99,r.Rot+1);soaked++;}
            if(FrostBite(t,micro,a.Range)){r.Frost=Min(99,r.Frost+1);bitten++;}
            if(hail&&Outdoors(t)&&!HailNetted(t.Id))r.Hail=Min(99,r.Hail+1);
            r.StormDays=(r.Causes&Injury.Storm)!=0?r.StormDays+1:0;
            r.MatureDays=t.Ready?r.MatureDays+1:0;
            r.LeanX=LeanToLight(r.LeanX,micro.ToLightX);
            r.LeanZ=LeanToLight(r.LeanZ,micro.ToLightZ);
            if((r.Causes&Injury.Storm)!=0)LayOver(t,r);
            int disease=rules.Infestation;
            bool spores=micro.Humidity>70&&micro.Temperature>8&&(t.Density>0||t.Weed||micro.Glass);
            bool pests=micro.Temperature>16&&(t.Weed||a.Neighbours>=2||micro.Humidity<43);
            // Own lines take up pressure by their hardiness (Breeding.cs, Spread). The threshold stays the same.
            r.Infection=Clamp(r.Infection+(spores&&disease>0?Spread(t,9*disease):-12),0,100);
            r.Insects=Clamp(r.Insects+(pests&&disease>0?Spread(t,8*disease):-11),0,100);
            if(r.Infection>=Outbreak||r.Insects>=Outbreak)health++;
            if(a.Range.Flowers&&t.Age*2>=t.Definition.Days&&!t.Ready){
                r.Pollination+=a.Pollination;r.SetDays++;
            }
            int recovery=a.Burden==0?18+(t.Feed?5:0)+a.Soil.Humus/55:6;
            int burden=Bred(t) is {} line?Genome.Burden(a.Burden,line.Score(Trait.Hardiness)):a.Burden;
            r.Stress=Clamp(r.Stress+burden-recovery,0,100);
            // A healed plant keeps its older scars. Only new tissue regains
            // vigour. Damage never deletes a bed or the last harvestable unit.
            bool chronic=r.Stress>=48&&a.Burden>0;
            int damage=0;
            if(rules.Damage>0&&(chronic||r.Wheel>0||r.StormDays>0||r.MatureDays>t.Definition.Days+3)){
                int shock=r.Wheel/4+r.StormDays*rules.Storm+(chronic?5:0)+(r.MatureDays>t.Definition.Days+3?4:0);
                damage=Clamp(shock*rules.Damage,0,35);
                if(damage>0){
                    r.Scar=Min(100,r.Scar+damage);
                    r.Scars|=r.Causes;
                    injured++;
                }
            }
            int dead=DevelopShoots(t,r,a,damage);
            r.Wheel=0;
            r.Vigor=Clamp(100+(r.SeedGrade-1)*4-r.Stress/2-r.Scar/3,16,110);
            int load=rules.Climate;
            r.Consumption=EvaporationLoss(t,a);
            r.Delayed=false;
            if(!t.Ready&&!dry&&load>0&&r.Stress>44){
                r.Deferred+=load*(r.Stress-32);
                if(r.Deferred>=135){r.Deferred-=135;r.Delayed=true;delayed++;}
            }
            if(SlowNight(t,r))r.Held=F.Day;
            if(!t.Ready){
                int poll=r.SetDays==0?60:(int)(r.Pollination/r.SetDays);
                int factor=r.Stress+r.Scar+(a.Range.Flowers&&poll<33?20:0);
                int baseYield=Planting.For(t).Yield;
                int deficit=factor*rules.Damage/2;
                r.Missing=Min(baseYield-1,Min(100,(baseYield*deficit+122)/245));
                r.Bonus=poll>=78&&r.Stress<22&&r.Scar==0&&a.Range.Flowers?1:0;
                int loss=baseYield*dead/Planting.For(t).Plants;
                r.Missing=Min(baseYield-1,Max(loss,r.Missing-r.Bonus));
                r.GradeChange=deficit>=41?-1:r.Bonus>0&&r.SeedGrade>=1?1:0;
            }
            if(r.Days.Count>=12)r.Days.RemoveAt(0);
            r.Days.Add(new(F.Day,a.Water,r.Vigor,r.Stress,r.Scar,(int)Round(micro.SunHours*10),
                (int)Round(micro.Temperature),r.Causes));
        }
        if(thirsty>0){
            S.Dry!.Thirst=Min(DryLedger.Counter,S.Dry.Thirst+thirsty);
            F.Log.Events.Add($"Trockenstress auf {thirsty} Beet{(thirsty>1?"en":"")}. Jeder weitere Tag ohne genug Wasser mindert Güte und Menge dieser Ernte.");
        }
        if(soaked>0){
            S.Wet!.Rot=Min(DryLedger.Counter,S.Wet.Rot+soaked);
            F.Log.Events.Add($"Staunässe auf {soaked} Beet{(soaked>1?"en":"")}. Jede weitere Nacht im Wasser mindert Güte und Menge dieser Ernte.");
        }
        if(bitten>0){
            S.Frost!.Bitten=Min(DryLedger.Counter,S.Frost.Bitten+bitten);
            F.Log.Events.Add($"Frost auf {bitten} Beet{(bitten>1?"en":"")} im Freiland. Erfrorene Triebe mindern Güte und Menge dieser Ernte.");
        }
        if(delayed>0)F.Log.Events.Add($"Mikroklima · {delayed} Wachstumspausen. Im Pflanzeninspektor Belastung und Pflege prüfen.");
        if(injured>0)F.Log.Events.Add($"Dauerschäden an {injured} Kulturen. Ursachen und Ernteprognose im Pflanzeninspektor.");
        if(health>0)F.Log.Events.Add($"Blattbefall auf {health} Beeten. Unter Vegetation die Pflege prüfen.");
    }
}
