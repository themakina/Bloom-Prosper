using Bloom;  // ↳ Importiert Bloom
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The growth habit decides which part of a plant gives way first.
public enum GrowthHabit { Rosette, Tuft, Bush, Stalk, Climber, Runner, Tree }  // ↳ Definiert die Aufzählung GrowthHabit

// Lodging and breakage only become injuries under the storm rule.
public enum WindStrain { Calm, Swaying, Strained, Lodging, Breaking }  // ↳ Definiert die Aufzählung WindStrain

// One species in moving air. Stem, Spring and Leaf are shares from 0 to 1:
// the stiffness of the shoot, how fully it swings back and how freely the
// leaves move. The three speeds are m/s at crown height for a grown, healthy
// plant in firm soil. Model values of the simulation, not measurements.
public readonly record struct PlantMechanics(GrowthHabit Habit,float Height,float Stem,float Spring,float Leaf,  // ↳ Definiert den Datensatz PlantMechanics
    float Strain,float Lodge,float Break)  // ↳ Übernimmt Strain vom Typ float
{  // ↳ Beginn von PlantMechanics
    // Seconds for one swing of the grown shoot, and until that swing has died away.
    public float Period=>Round((.3f+.85f*Pow(Height,.8f)*(1.2f-.8f*Stem))*100)/100;  // ↳ Period liefert Round((.3f+.85f*Pow(Height,.8f)*(1.2f-…
    public float Settle=>Round(Period*(.6f+2.6f*Spring)*100)/100;  // ↳ Settle liefert Round(Period*(.6f+2.6f*Spring)*100)/100
    // Sideways travel of the crown per metre of height in a full gust. Rosettes
    // sit on the ground, runners lie on it and climbers hang on their support.
    public float Give=>Round((.018f+.1f*(1-Stem)*(.5f+.5f*Spring)+.012f*Height)  // ↳ Give liefert Round((.018f+.1f*(1-Stem)*(.5f+.5f*Spring)…
        *(Habit switch{GrowthHabit.Rosette or GrowthHabit.Climber=>.5f,GrowthHabit.Runner=>.6f,_=>1})*10000)/10000;

    public string HabitName=>Habit switch{  // ↳ HabitName liefert den passenden Fall für Habit
        GrowthHabit.Rosette=>"Rosette",GrowthHabit.Tuft=>"Horst",GrowthHabit.Bush=>"Busch",GrowthHabit.Stalk=>"Stängel",  // ↳ Für GrowthHabit.Rosette gilt "Rosette"
        GrowthHabit.Climber=>"Ranke",GrowthHabit.Runner=>"Ausläufer",_=>"Baum"};  // ↳ Für GrowthHabit.Climber gilt "Ranke"

    static readonly Dictionary<string,PlantMechanics> table=Load();  // ↳ Initialisiert table mit Load()
    public static IReadOnlyCollection<string> Known=>table.Keys;  // ↳ Known liefert table.Keys
    public static PlantMechanics Of(string crop)=>table.TryGetValue(crop,out var found)?found:  // ↳ Of liefert je nach table.TryGetValue(crop… entweder found oder throw new…
        throw new ArgumentException("Keine Mechanikwerte für "+crop,nameof(crop));  // ↳ Ergänzt die Deklaration von Of

    static Dictionary<string,PlantMechanics> Load()  // ↳ Definiert Load mit Rückgabetyp Dictionary<string,PlantMechanics>
    {  // ↳ Beginn von Load
        static void Check(bool ok,string row){  // ↳ Definiert die lokale Funktion Check
            if(!ok)throw new InvalidDataException("Fehler in den Mechanikwerten · "+row);  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !ok
        }  // ↳ Ende von Check
        using var stream=typeof(PlantMechanics).Assembly.GetManifestResourceStream("Flora.Mechanik.psv")!;  // ↳ Initialisiert stream mit typeof(PlantMechanics).Assembly…
        using var reader=new StreamReader(stream);  // ↳ Initialisiert reader mit ein neues Objekt vom Typ StreamReader
        var culture=System.Globalization.CultureInfo.InvariantCulture;  // ↳ Initialisiert culture mit System.Globalization.CultureInfo…
        var result=new Dictionary<string,PlantMechanics>();  // ↳ Initialisiert result mit ein neues Objekt vom Typ Dictionary<string,PlantMechanics>
        foreach(var row in reader.ReadToEnd().Split('\n',StringSplitOptions.RemoveEmptyEntries).Skip(1)){  // ↳ Verarbeitet jedes row aus reader.ReadToEnd().Split('\n'…
            var v=row.TrimEnd('\r').Split('|');  // ↳ Initialisiert v mit row.TrimEnd('\r').Split('|')
            Check(v.Length==8&&Valley.Atlas.Profiles.TryGetValue(v[0],out _),row);  // ↳ Prüft v.Length==8&&Valley.Atlas…
            var habit=v[1] switch{  // ↳ Initialisiert habit mit den passenden Fall für v[1]
                "Rosette"=>GrowthHabit.Rosette,"Horst"=>GrowthHabit.Tuft,"Busch"=>GrowthHabit.Bush,"Stängel"=>GrowthHabit.Stalk,  // ↳ Für "Rosette" gilt GrowthHabit.Rosette
                "Ranke"=>GrowthHabit.Climber,"Ausläufer"=>GrowthHabit.Runner,"Baum"=>GrowthHabit.Tree,  // ↳ Für "Ranke" gilt GrowthHabit.Climber
                _=>throw new InvalidDataException("Unbekannte Wuchsform · "+row)};  // ↳ Für _ gilt throw new InvalidDataException("Unbekannte…
            var n=new float[6];  // ↳ Initialisiert n mit new float[6]
            for(int i=0;i<6;i++)  // ↳ Wiederholt den Schritt, solange i<6
                Check(float.TryParse(v[i+2],System.Globalization.NumberStyles.AllowDecimalPoint,culture,out n[i]),row);  // ↳ Prüft float.TryParse(v[i+2],System…
            Check(n[0] is >=0 and <=1&&n[1] is >=0 and <=1&&n[2] is >=0 and <=1&&  // ↳ Prüft n[0] is >=0 and <=1&&n[1] is >=0…
                n[3]>=2&&n[3]<n[4]&&n[4]<n[5]&&n[5]<=30&&(habit==GrowthHabit.Tree)==Valley.TreeFruitKey(v[0]),row);  // ↳ Verknüpft die Teilausdrücke mit >=
            Check(result.TryAdd(v[0],new(habit,Valley.Atlas.Profiles[v[0]].Height*.01f,n[0],n[1],n[2],n[3],n[4],n[5])),row);  // ↳ Prüft result.TryAdd(v[0],new(habit…
        }  // ↳ Ende von Schleife über reader.ReadToEnd().Split…
        Check(Valley.Atlas.Profiles.Keys.All(result.ContainsKey),"Kultur ohne Werte");  // ↳ Prüft „Kultur ohne Werte“
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Load
}  // ↳ Ende von PlantMechanics

// Wind on one bed at the height of its crop. Firmness holds what the plant
// itself brings along: age, roots, soil, load and health.
public readonly record struct WindLoad(PlantMechanics Plant,float Crown,LocalWind Air,float Firmness)  // ↳ Definiert den Datensatz WindLoad
{  // ↳ Beginn von WindLoad
    public float Lodge=>Round(Plant.Lodge*Firmness*10)/10;  // ↳ Lodge liefert Round(Plant.Lodge*Firmness*10)/10
    public float Break=>Round(Plant.Break*Firmness*10)/10;  // ↳ Break liefert Round(Plant.Break*Firmness*10)/10
    public WindStrain Level=>Air.Gust>=Break?WindStrain.Breaking:Air.Gust>=Lodge?WindStrain.Lodging:  // ↳ Level liefert je nach Air.Gust>=Break entweder WindStrain… oder Air.Gust>…
        Air.Speed>=Plant.Strain?WindStrain.Strained:Air.Speed>=.4f*Plant.Strain?WindStrain.Swaying:WindStrain.Calm;  // ↳ Verknüpft die Teilausdrücke mit >=
    public string Verdict=>Level switch{  // ↳ Verdict liefert den passenden Fall für Level
        WindStrain.Breaking=>"Triebe brechen",WindStrain.Lodging=>"Triebe kippen",  // ↳ Für WindStrain.Breaking gilt "Triebe brechen"
        WindStrain.Strained=>"steht im Dauerwind",WindStrain.Swaying=>"wiegt sich",_=>"steht ruhig"};  // ↳ Für WindStrain.Strained gilt "steht im Dauerwind"
}  // ↳ Ende von WindLoad

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // The fixed reference hour of the daily model: growth, strain and storm.
    internal Wind DayWind=>Wind.At(S.Seed,F.Day,F.Weather,14);  // ↳ DayWind liefert Wind.At(S.Seed,F.Day,F.Weather,14)

    // Without a wind this is the day's reference, which decides about injuries.
    public WindLoad WindLoadOn(Tile t,Wind? wind=null)  // ↳ Definiert WindLoadOn mit Rückgabetyp WindLoad
    {  // ↳ Beginn von WindLoadOn
        if(t.Crop==""||By(t.Id) is not {} site)throw new ArgumentException("Kein bepflanztes Beet",nameof(t));  // ↳ Lehnt die Eingabe mit ArgumentException ab, falls t.Crop==""||By(t.Id) is not {} site
        return WindLoadAt(t,site,CentreOf(site),wind??DayWind);  // ↳ Liefert WindLoadAt(t,site,CentreOf(site)…
    }  // ↳ Ende von WindLoadOn

    // Seedlings are tender, deep roots hold, soaked soil lets go, ripe heads
    // and trusses pull, and a weakened plant gives way sooner.
    WindLoad WindLoadAt(Tile t,Site site,Cell at,Wind wind)  // ↳ Definiert WindLoadAt mit Rückgabetyp WindLoad
    {  // ↳ Beginn von WindLoadAt
        var plant=PlantMechanics.Of(t.Crop);  // ↳ Initialisiert plant mit PlantMechanics.Of(t.Crop)
        var profile=Atlas.Profiles[t.Crop];  // ↳ Initialisiert profile mit Atlas.Profiles[t.Crop]
        float grown=Math.Clamp(t.Age/(float)Math.Max(1,t.Definition.Days),0,1);  // ↳ Initialisiert grown mit den begrenzten Wert aus (t.Age/(float)Math.Max(1,t.Definition.Days…
        float crown=Round(Max(.06f,plant.Height*Max(.1f,grown))*100)/100;  // ↳ Initialisiert crown mit Round(Max(.06f,plant.Height*Max(.1f,grown)…
        bool heavy=grown>=.8f&&plant.Habit is GrowthHabit.Stalk or GrowthHabit.Climber or GrowthHabit.Bush&&PlantRange.For(profile).Flowers;  // ↳ Initialisiert heavy mit grown>=.8f&&plant.Habit is GrowthHabit…
        float firm=(t.Age<=1?.85f:1)*(profile.Root switch{1=>.94f,3=>1.06f,_=>1})*(Game.Moisture(t)>=93?.92f:1)  // ↳ Initialisiert firm mit (t.Age<=1?.85f:1)*(profile.Root switch{1=>…
            *(heavy?.92f:1)*(1-.0015f*(History(t)?.Stress??0))*LineFirmness(t);
        return new(plant,crown,Climate.WindAt(at,wind,t.Id,site.Kind=="glass",crown),Round(firm*1000)/1000);  // ↳ Liefert eine neue Instanz mit (plant,crown,Climate.WindAt(at,wind,t.Id…
    }  // ↳ Ende von WindLoadAt

    // The same steps of 0.01 % as the lean towards the light.
    static float Laid(float lean,float push)=>  // ↳ Laid liefert (int)Math.Round(Math.Clamp((double)lean…
        (int)Math.Round(Math.Clamp((double)lean+push,-1,1)*10_000)/10_000f;  // ↳ Verknüpft die Teilausdrücke mit /

    // A storm lays the shoots over along the air at their own place. Springy
    // species come back up at once. The nightly lean towards the light raises
    // the others again over the following days.
    void LayOver(Tile t,PlantHistory r)  // ↳ Definiert die Aktion LayOver
    {  // ↳ Beginn von LayOver
        var load=WindLoadOn(t);  // ↳ Initialisiert load mit WindLoadOn(t)
        if(load.Level<WindStrain.Lodging)return;  // ↳ Beendet den Aufruf, falls load.Level<WindStrain.Lodging
        float push=Math.Clamp((.35f+.9f*(load.Air.Gust/load.Lodge-1))*(1-.55f*load.Plant.Spring),.1f,.95f);  // ↳ Initialisiert push mit den begrenzten Wert aus ((.35f+.9f*(load.Air.Gust/load.Lodge-1))*…
        r.LeanX=Laid(r.LeanX,load.Air.X*push);  // ↳ Setzt r.LeanX auf Laid(r.LeanX,load.Air.X*push)
        r.LeanZ=Laid(r.LeanZ,load.Air.Z*push);  // ↳ Setzt r.LeanZ auf Laid(r.LeanZ,load.Air.Z*push)
    }  // ↳ Ende von LayOver
}  // ↳ Ende von Valley
