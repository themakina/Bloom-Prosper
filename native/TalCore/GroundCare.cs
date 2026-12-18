using Bloom;
using static Bloom.Result;

namespace Tal;

public sealed partial class Valley
{
    internal static bool GardenWork(string tool)=>tool is "mow" or "prune" or "nurse" or "uproot";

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
        if(tool=="uproot"){
            if(!site.Grows||F.Find(site.Id) is not {Crop.Length:>0} plant)return No("Auf diesem Beet wächst keine Kultur.");
            if(Diary.Trials?.OpenAt(site.Id)!=null)return No("Beende zuerst den Beetvergleich.");
            return Yes($"{plant.Definition.Name} mit Wurzeln entfernen. Keine Ernte oder Saat zurück. Das Beet bleibt.");
        }
        if(tool!="nurse"||!site.Grows||F.Find(site.Id) is not {Crop.Length:>0} bed)
            return No("Ein bepflanztes Beet ist erforderlich.");
        if(History(bed) is not {} r||r.Infection+r.Insects+r.Stress<1)
            return No("Keine Belastung oder befallenen Blätter gefunden.");
        return Yes("Schädlinge ablesen und befallene Triebe entfernen. Alte Schäden bleiben sichtbar.");
    }

    // A bit represents one square metre within arm's reach. Zero is reserved
    // for the original single mowing job from the vegetation inspector.
    static int CutBit(Cell goal,Cell point)=>1<<((point.Z-goal.Z+1)*3+point.X-goal.X+1);
    public static IEnumerable<Cell> MowingSquares(TaskOrder task){
        if(task.Tool!="mow")yield break;
        for(int i=0;i<9;i++)if((task.Cut&(1<<i))!=0)
            yield return task.Goal.Offset(i%3-1,i/3-1);
    }

    public IEnumerable<Cell> Lawn(Cell start,Cell end){
        if(!start.Inside||!end.Inside)yield break;
        int dx=end.X<start.X?-1:1,dz=end.Z<start.Z?-1:1;
        for(int z=0;z<=Math.Abs(end.Z-start.Z);z++)
            for(int x=0;x<=Math.Abs(end.X-start.X);x++){
                var cell=start.Offset(x*dx,z*dz);
                if(MeadowAllowed(cell)&&FloraAt(cell).Cuttable)yield return cell;
            }
    }

    Result MowLawn(Cell start,Cell end){
        return MowMarked(Lawn(start,end).ToArray(),start,end);
    }

    public Result MowBrush(IEnumerable<Cell> cells){
        var squares=cells.Distinct().Where(p=>MeadowAllowed(p)&&FloraAt(p).Cuttable).ToArray();
        if(squares.Length==0)return No("Zeichne auf der eigenen hohen Wiese.");
        return MowMarked(squares,new(squares.Min(p=>p.X),squares.Min(p=>p.Z)),new(squares.Max(p=>p.X),squares.Max(p=>p.Z)));
    }

    Result MowMarked(Cell[] squares,Cell start,Cell end){
        if(Busy||Trip?.Actor==0)return No("Zuerst den laufenden Auftrag abschließen.");
        if(squares.Length==0)return No("Wähle hohes Gras auf der eigenen freien Wiese.");
        int dx=end.X<start.X?-1:1,dz=end.Z<start.Z?-1:1;
        var blocks=squares.GroupBy(p=>(X:Math.Abs(p.X-start.X)/3,Z:Math.Abs(p.Z-start.Z)/3))
            .OrderBy(b=>b.Key.Z).ThenBy(b=>b.Key.X*(b.Key.Z%2==0?1:-1));
        var pending=new List<TaskOrder>();
        var at=Player.Next??Player.At;
        foreach(var block in blocks){
            var centre=start.Offset((block.Key.X*3+1)*dx,(block.Key.Z*3+1)*dz);
            var uncut=block.ToList();
            while(uncut.Count>0){
                // If the centre is a bed, a gate, or outside the parcel, work
                // from the closest selected lawn square and split the pass.
                var goal=uncut.MinBy(p=>Math.Abs(p.X-centre.X)+Math.Abs(p.Z-centre.Z));
                if(!Map.Free(goal)||Map.Find(at,goal)==null)return No("Ein Teil der Wiese ist nicht erreichbar.");
                int mask=0;
                for(int i=uncut.Count-1;i>=0;i--){
                    var p=uncut[i];
                    if(Math.Abs(p.X-goal.X)>1||Math.Abs(p.Z-goal.Z)>1)continue;
                    mask|=CutBit(goal,p);
                    uncut.RemoveAt(i);
                }
                pending.Add(new TaskOrder("mow",goal){Cut=mask});
                if(pending.Count>WorkLimit)return No("Mehr als 128 Mähstopps. Wähle eine kleinere Fläche.");
                at=goal;
            }
        }
        Player.Jobs.AddRange(pending);
        Revision++;
        return Yes($"Rasen mähen   ·   {squares.Length} m²   ·   Schnittgut bleibt als Mulch liegen.");
    }

    internal bool ValidMowing(IReadOnlyList<TaskOrder> jobs){
        if(jobs.Count>WorkLimit)return false;
        HashSet<Cell> marked=[];
        foreach(var task in jobs){
            if(task.Cut is <1 or >511||(task.Cut&16)==0||
               task!=new TaskOrder("mow",task.Goal){Cut=task.Cut}||
               !MeadowAllowed(task.Goal)||!Map.Free(task.Goal))return false;
            foreach(var p in MowingSquares(task))if(!marked.Add(p)||!MeadowAllowed(p))return false;
        }
        return true;
    }

    internal bool ValidGardenWork(TaskOrder j)
    {
        if(j.Tool=="mow")return j==new TaskOrder("mow",j.Goal)&&j.Goal.Inside&&Land(j.Goal)?.Owner==0&&Map.Free(j.Goal);
        if(By(j.Id) is not {Owner:0} b)return false;
        if(j.Tool=="uproot")return b.Grows&&F.Find(j.Id) is {Crop.Length:>0} plant&&
            j==new TaskOrder("uproot",b.Door,b.Id,plant.Crop);
        if(j!=new TaskOrder(j.Tool,b.Door,b.Id))return false;
        return j.Tool=="nurse"?b.Grows:j.Tool=="prune"&&b.Kind=="apple";
    }

    Result FinishGardenWork(TaskOrder j)
    {
        var at=j.Tool=="mow"?j.Goal:By(j.Id)?.At??j.Goal;
        var check=CanTend(j.Tool,at);
        if(!check.Ok)return check;
        if(j.Tool=="mow")return j.Cut==0?CutGrass(at):CutSelection(at,j.Cut);
        if(j.Tool=="prune"){
            EnvironmentBook().Pruned[j.Id]=F.Day;
            climate=null;
            return Yes("Apfelbaum ausgelichtet · die Krone treibt nach.");
        }
        if(j.Tool=="uproot"){
            var t=F.Find(j.Id)!;
            if(t.Crop!=j.K)return No("Die Kultur hat sich geändert.");
            var name=t.Definition.Name;
            ClearPlant(t);
            Stubble(t);
            climate=null;
            return Yes($"{name} entfernt. Das Beet ist frei für die Aussaat.");
        }
        var r=History(F.Find(j.Id)!)!;
        r.Record(new(F.Day,"nurse"));
        r.Infection=Math.Max(0,r.Infection-54);r.Insects=Math.Max(0,r.Insects-63);
        r.Stress=Math.Max(0,r.Stress-13);
        r.Vigor=Math.Min(100-r.Scar/3,r.Vigor+6);
        return Yes("Pflanze gepflegt · bei anhaltender Nässe und Enge ist neuer Befall möglich.");
    }
}
