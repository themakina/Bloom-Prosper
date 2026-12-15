using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed partial record Site
{
    // Match the already served metre cell even when the new door is off-centre.
    public Cell AnchorForDoor(Cell door){
        var old=Door;
        return Anchor.Offset(door.X-old.X,door.Z-old.Z);
    }
}

public sealed partial class Valley
{
    // A worker can cross an empty bed. A path cannot be built on it. Use the same
    // cost function as walking, on a surface restricted to legal building land.
    public Result ApproachPlan(int id,out Blueprint? draft){
        draft=null;
        if(By(id) is not {Owner:0,Entrance:true} b||(!Site.Rotatable(b.Kind)&&b.Kind!="well"))
            return No("Wähle ein Gebäude auf deinem Hof.");
        var owners=S.Land.Where(l=>l.Owner==0).Select(l=>l.Key).ToHashSet();
        var blocked=S.Sites.Where(s=>s.Kind!="path").SelectMany(s=>s.Cells()).ToHashSet();
        for(int i=0;i<Cell.Count;i++){
            var c=Cell.At(i);
            if(!owners.Contains(Plot(c)))blocked.Add(c);
        }
        var lanes=S.Sites.Where(s=>s.Kind=="path"&&s.Owner==0).ToArray();
        var network=new WayMap(blocked,lanes.Select(s=>s.At),S.Terrain,lanes.Where(s=>s.Pavers).Select(s=>s.At));
        var origin=Home.Door;
        var path=network.Find(origin,b.Door);
        if(path==null)return No("Kein Bauweg auf deinem Hof. Prüfe Beete, Tore und Grenzen.");
        if(path.Count==0)return No("Die Eingänge liegen bereits beieinander.");
        path.Insert(0,origin);
        if(lanes.Select(s=>s.At).ToHashSet().IsSupersetOf(path))return No("Der schnellste Bauweg ist bereits befestigt.");
        // Merge equal directions only. Expanding this polyline reproduces the exact cells.
        var bends=new List<Cell>{origin};
        for(int i=1;i<path.Count-1;i++){
            var p=path[i];
            if(p.X*2!=path[i-1].X+path[i+1].X||p.Z*2!=path[i-1].Z+path[i+1].Z)bends.Add(p);
        }
        bends.Add(b.Door);
        var plan=new Blueprint("path",bends.ToArray(),3);
        if(!plan.Valid)return No("Teile den Weg in kürzere Bauphasen.");
        draft=plan;
        return Yes("Zuweg vorgeschlagen. Verlauf und Belag sind frei anpassbar.");
    }
}
