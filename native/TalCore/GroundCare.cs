using Bloom;
using static Bloom.Result;

namespace Tal;

public sealed partial class Valley
{
    internal static bool GardenWork(string tool)=>tool is "mow" or "prune" or "nurse";

    public int SincePruning(int id)=>Diary.Nature?.Pruned.GetValueOrDefault(id) is >0 and var day?F.Day-day:-1;

    public Result CanTend(string tool,Cell p)
    {
        if(!p.Inside||Land(p)?.Owner!=0)return No("Auf dem eigenen Grundstück arbeiten.");
        if(tool=="mow"){
            if(!MeadowAllowed(p))return No("Wähle eine freie Wiesenfläche abseits der Eingänge.");
            int area=CuttingArea(p).Count();
            return area==0?No("Die Wiese ist schon kurz. Einige Tage nachwachsen lassen."):
                Yes($"{area} m² kürzen. Blüten fallen aus, Schnittgut wird zu Humus.");
        }
        var site=At(p);
        if(site==null||site.Owner!=0)return No("Wähle einen eigenen Baum oder ein bepflanztes Beet.");
        if(tool=="prune"){
            if(site.Kind!="apple"||Fruit(site.Id) is not {} t)return No("Ein eigener Apfelbaum ist erforderlich.");
            if(t.Stage<2)return No("Ab sechs feuchten Wachstumstagen ist die Krone groß genug.");
            if(t.Fruit>0)return No("Erst alle reifen Früchte pflücken.");
            if(SincePruning(t.Id) is >=0 and <6)return No("Sechs Tage zwischen zwei Schnitten abwarten.");
            return Yes("Krone lichten. Weniger Schatten und Windschutz bis zum Neuaustrieb.");
        }
        if(tool!="nurse"||!site.Grows||F.Find(site.Id) is not {Crop.Length:>0} bed)
            return No("Ein bepflanztes Beet ist erforderlich.");
        if(History(bed) is not {} r||r.Infection+r.Insects+r.Stress<1)
            return No("Keine Belastung oder befallenen Blätter gefunden.");
        return Yes("Schädlinge ablesen und befallene Triebe entfernen. Alte Schäden bleiben sichtbar.");
    }

    internal bool ValidGardenWork(TaskOrder j)
    {
        if(j.Tool=="mow")return j==new TaskOrder("mow",j.Goal)&&j.Goal.Inside&&Land(j.Goal)?.Owner==0&&Map.Free(j.Goal);
        if(By(j.Id) is not {Owner:0} b||j!=new TaskOrder(j.Tool,b.Door,b.Id))return false;
        return j.Tool=="nurse"?b.Grows:j.Tool=="prune"&&b.Kind=="apple";
    }

    Result FinishGardenWork(TaskOrder j)
    {
        var at=j.Tool=="mow"?j.Goal:By(j.Id)?.At??j.Goal;
        var check=CanTend(j.Tool,at);
        if(!check.Ok)return check;
        if(j.Tool=="mow")return CutGrass(at);
        if(j.Tool=="prune"){
            EnvironmentBook().Pruned[j.Id]=F.Day;
            climate=null;
            return Yes("Apfelbaum ausgelichtet · die Krone treibt nach.");
        }
        var r=History(F.Find(j.Id)!)!;
        r.Record(new(F.Day,"nurse"));
        r.Infection=Math.Max(0,r.Infection-54);r.Insects=Math.Max(0,r.Insects-63);
        r.Stress=Math.Max(0,r.Stress-13);
        r.Vigor=Math.Min(100-r.Scar/3,r.Vigor+6);
        return Yes("Pflanze gepflegt · bei anhaltender Nässe und Enge ist neuer Befall möglich.");
    }
}
