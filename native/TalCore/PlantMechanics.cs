using Bloom;
using static System.MathF;

namespace Tal;

// The growth habit decides which part of a plant gives way first.
public enum GrowthHabit { Rosette, Tuft, Bush, Stalk, Climber, Runner, Tree }

// Lodging and breakage only become injuries under the storm rule.
public enum WindStrain { Calm, Swaying, Strained, Lodging, Breaking }

// One species in moving air. Stem, Spring and Leaf are shares from 0 to 1:
// the stiffness of the shoot, how fully it swings back and how freely the
// leaves move. The three speeds are m/s at crown height for a grown, healthy
// plant in firm soil. Model values of the simulation, not measurements.
public readonly record struct PlantMechanics(GrowthHabit Habit,float Height,float Stem,float Spring,float Leaf,
    float Strain,float Lodge,float Break)
{
    // Seconds for one swing of the grown shoot, and until that swing has died away.
    public float Period=>Round((.3f+.85f*Pow(Height,.8f)*(1.2f-.8f*Stem))*100)/100;
    public float Settle=>Round(Period*(.6f+2.6f*Spring)*100)/100;
    // Sideways travel of the crown per metre of height in a full gust. Rosettes
    // sit on the ground, runners lie on it and climbers hang on their support.
    public float Give=>Round((.018f+.1f*(1-Stem)*(.5f+.5f*Spring)+.012f*Height)
        *(Habit switch{GrowthHabit.Rosette or GrowthHabit.Climber=>.5f,GrowthHabit.Runner=>.6f,_=>1})*10000)/10000;

    public string HabitName=>Habit switch{
        GrowthHabit.Rosette=>"Rosette",GrowthHabit.Tuft=>"Horst",GrowthHabit.Bush=>"Busch",GrowthHabit.Stalk=>"Stängel",
        GrowthHabit.Climber=>"Ranke",GrowthHabit.Runner=>"Ausläufer",_=>"Baum"};

    static readonly Dictionary<string,PlantMechanics> table=Load();
    public static IReadOnlyCollection<string> Known=>table.Keys;
    public static PlantMechanics Of(string crop)=>table.TryGetValue(crop,out var found)?found:
        throw new ArgumentException("Keine Mechanikwerte für "+crop,nameof(crop));

    static Dictionary<string,PlantMechanics> Load()
    {
        static void Check(bool ok,string row){
            if(!ok)throw new InvalidDataException("Fehler in den Mechanikwerten · "+row);
        }
        using var stream=typeof(PlantMechanics).Assembly.GetManifestResourceStream("Flora.Mechanik.psv")!;
        using var reader=new StreamReader(stream);
        var culture=System.Globalization.CultureInfo.InvariantCulture;
        var result=new Dictionary<string,PlantMechanics>();
        foreach(var row in reader.ReadToEnd().Split('\n',StringSplitOptions.RemoveEmptyEntries).Skip(1)){
            var v=row.TrimEnd('\r').Split('|');
            Check(v.Length==8&&Valley.Atlas.Profiles.TryGetValue(v[0],out _),row);
            var habit=v[1] switch{
                "Rosette"=>GrowthHabit.Rosette,"Horst"=>GrowthHabit.Tuft,"Busch"=>GrowthHabit.Bush,"Stängel"=>GrowthHabit.Stalk,
                "Ranke"=>GrowthHabit.Climber,"Ausläufer"=>GrowthHabit.Runner,"Baum"=>GrowthHabit.Tree,
                _=>throw new InvalidDataException("Unbekannte Wuchsform · "+row)};
            var n=new float[6];
            for(int i=0;i<6;i++)
                Check(float.TryParse(v[i+2],System.Globalization.NumberStyles.AllowDecimalPoint,culture,out n[i]),row);
            Check(n[0] is >=0 and <=1&&n[1] is >=0 and <=1&&n[2] is >=0 and <=1&&
                n[3]>=2&&n[3]<n[4]&&n[4]<n[5]&&n[5]<=30&&(habit==GrowthHabit.Tree)==Valley.TreeFruitKey(v[0]),row);
            Check(result.TryAdd(v[0],new(habit,Valley.Atlas.Profiles[v[0]].Height*.01f,n[0],n[1],n[2],n[3],n[4],n[5])),row);
        }
        Check(Valley.Atlas.Profiles.Keys.All(result.ContainsKey),"Kultur ohne Werte");
        return result;
    }
}

// Wind on one bed at the height of its crop. Firmness holds what the plant
// itself brings along: age, roots, soil, load and health.
public readonly record struct WindLoad(PlantMechanics Plant,float Crown,LocalWind Air,float Firmness)
{
    public float Lodge=>Round(Plant.Lodge*Firmness*10)/10;
    public float Break=>Round(Plant.Break*Firmness*10)/10;
    public WindStrain Level=>Air.Gust>=Break?WindStrain.Breaking:Air.Gust>=Lodge?WindStrain.Lodging:
        Air.Speed>=Plant.Strain?WindStrain.Strained:Air.Speed>=.4f*Plant.Strain?WindStrain.Swaying:WindStrain.Calm;
    public string Verdict=>Level switch{
        WindStrain.Breaking=>"Triebe brechen",WindStrain.Lodging=>"Triebe kippen",
        WindStrain.Strained=>"steht im Dauerwind",WindStrain.Swaying=>"wiegt sich",_=>"steht ruhig"};
}

public sealed partial class Valley
{
    // The fixed reference hour of the daily model: growth, strain and storm.
    internal Wind DayWind=>Wind.At(S.Seed,F.Day,F.Weather,14);

    // Without a wind this is the day's reference, which decides about injuries.
    public WindLoad WindLoadOn(Tile t,Wind? wind=null)
    {
        if(t.Crop==""||By(t.Id) is not {} site)throw new ArgumentException("Kein bepflanztes Beet",nameof(t));
        return WindLoadAt(t,site,CentreOf(site),wind??DayWind);
    }

    // Seedlings are tender, deep roots hold, soaked soil lets go, ripe heads
    // and trusses pull, and a weakened plant gives way sooner.
    WindLoad WindLoadAt(Tile t,Site site,Cell at,Wind wind)
    {
        var plant=PlantMechanics.Of(t.Crop);
        var profile=Atlas.Profiles[t.Crop];
        float grown=Math.Clamp(t.Age/(float)Math.Max(1,t.Definition.Days),0,1);
        float crown=Round(Max(.06f,plant.Height*Max(.1f,grown))*100)/100;
        bool heavy=grown>=.8f&&plant.Habit is GrowthHabit.Stalk or GrowthHabit.Climber or GrowthHabit.Bush&&PlantRange.For(profile).Flowers;
        float firm=(t.Age<=1?.85f:1)*(profile.Root switch{1=>.94f,3=>1.06f,_=>1})*(Game.Moisture(t)>=93?.92f:1)
            *(heavy?.92f:1)*(1-.0015f*(History(t)?.Stress??0))*LineFirmness(t);
        return new(plant,crown,Climate.WindAt(at,wind,t.Id,site.Kind=="glass",crown),Round(firm*1000)/1000);
    }

    // The same steps of 0.01 % as the lean towards the light.
    static float Laid(float lean,float push)=>
        (int)Math.Round(Math.Clamp((double)lean+push,-1,1)*10_000)/10_000f;

    // A storm lays the shoots over along the air at their own place. Springy
    // species come back up at once. The nightly lean towards the light raises
    // the others again over the following days.
    void LayOver(Tile t,PlantHistory r)
    {
        var load=WindLoadOn(t);
        if(load.Level<WindStrain.Lodging)return;
        float push=Math.Clamp((.35f+.9f*(load.Air.Gust/load.Lodge-1))*(1-.55f*load.Plant.Spring),.1f,.95f);
        r.LeanX=Laid(r.LeanX,load.Air.X*push);
        r.LeanZ=Laid(r.LeanZ,load.Air.Z*push);
    }
}
