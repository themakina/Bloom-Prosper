using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed partial record Site  // ↳ Definiert den Datensatz Site
{  // ↳ Beginn von Site
    // Match the already served metre cell even when the new door is off-centre.
    public Cell AnchorForDoor(Cell door){  // ↳ Definiert AnchorForDoor mit Rückgabetyp Cell
        var old=Door;  // ↳ Initialisiert old mit Door
        return Anchor.Offset(door.X-old.X,door.Z-old.Z);  // ↳ Liefert Anchor.Offset(door.X-old.X,door.Z-old.Z)
    }  // ↳ Ende von AnchorForDoor
}  // ↳ Ende von Site

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // A worker can cross an empty bed. A path cannot be built on it. Use the same
    // cost function as walking, on a surface restricted to legal building land.
    public Result ApproachPlan(int id,out Blueprint? draft){  // ↳ Definiert ApproachPlan mit Rückgabetyp Result
        draft=null;  // ↳ Setzt draft auf null
        if(By(id) is not {Owner:0,Entrance:true} b||(!Site.Rotatable(b.Kind)&&b.Kind!="well"))  // ↳ Meldet die Ablehnung „Wähle ein Gebäude auf deinem Hof.“, falls By(id) is not {Owner:0,Entrance:true}…
            return No("Wähle ein Gebäude auf deinem Hof.");  // ↳ Meldet die Ablehnung „Wähle ein Gebäude auf deinem Hof.“
        var owners=S.Land.Where(l=>l.Owner==0).Select(l=>l.Key).ToHashSet();  // ↳ Initialisiert owners mit S.Land.Where(l=>l.Owner==0).Select(l=>l…
        var blocked=S.Sites.Where(s=>s.Kind!="path").SelectMany(s=>s.Cells()).ToHashSet();  // ↳ Initialisiert blocked mit S.Sites.Where(s=>s.Kind!="path")…
        for(int i=0;i<Cell.Count;i++){  // ↳ Wiederholt den Schritt, solange i<Cell.Count
            var c=Cell.At(i);  // ↳ Initialisiert c mit Cell.At(i)
            if(!owners.Contains(Plot(c)))blocked.Add(c);  // ↳ Ergänzt c in blocked, falls !owners.Contains(Plot(c))
        }  // ↳ Ende von Zählschleife
        var lanes=S.Sites.Where(s=>s.Kind=="path"&&s.Owner==0).ToArray();  // ↳ Initialisiert lanes mit ein Array aus S.Sites.Where(s=>s.Kind=="path"&&s.Owner=…
        var network=new WayMap(blocked,lanes.Select(s=>s.At),S.Terrain,lanes.Where(s=>s.Pavers).Select(s=>s.At));  // ↳ Initialisiert network mit ein neues Objekt vom Typ WayMap
        var origin=Home.Door;  // ↳ Initialisiert origin mit Home.Door
        var path=network.Find(origin,b.Door);  // ↳ Initialisiert path mit network.Find(origin,b.Door)
        if(path==null)return No("Kein Bauweg auf deinem Hof. Prüfe Beete, Tore und Grenzen.");  // ↳ Meldet die Ablehnung „Kein Bauweg auf deinem Hof. Prüfe Beete, Tore und Grenzen.“, falls path==null
        if(path.Count==0)return No("Die Eingänge liegen bereits beieinander.");  // ↳ Meldet die Ablehnung „Die Eingänge liegen bereits beieinander.“, falls path.Count==0
        path.Insert(0,origin);  // ↳ Ruft path.Insert auf
        if(lanes.Select(s=>s.At).ToHashSet().IsSupersetOf(path))return No("Der schnellste Bauweg ist bereits befestigt.");  // ↳ Meldet die Ablehnung „Der schnellste Bauweg ist bereits befestigt.“, falls lanes.Select(s=>s.At).ToHashSet()…
        // Merge equal directions only. Expanding this polyline reproduces the exact cells.
        var bends=new List<Cell>{origin};  // ↳ Initialisiert bends mit ein neues Objekt vom Typ List<Cell>
        for(int i=1;i<path.Count-1;i++){  // ↳ Wiederholt den Schritt, solange i<path.Count-1
            var p=path[i];  // ↳ Initialisiert p mit path[i]
            if(p.X*2!=path[i-1].X+path[i+1].X||p.Z*2!=path[i-1].Z+path[i+1].Z)bends.Add(p);  // ↳ Ergänzt p in bends, falls p.X*2!=path[i-1].X+path[i+1].X||p.Z*2!…
        }  // ↳ Ende von Zählschleife
        bends.Add(b.Door);  // ↳ Ergänzt b.Door in bends
        var plan=new Blueprint("path",bends.ToArray(),3);  // ↳ Initialisiert plan mit ein neues Objekt vom Typ Blueprint
        if(!plan.Valid)return No("Teile den Weg in kürzere Bauphasen.");  // ↳ Meldet die Ablehnung „Teile den Weg in kürzere Bauphasen.“, falls !plan.Valid
        draft=plan;  // ↳ Setzt draft auf plan
        return Yes("Zuweg vorgeschlagen. Verlauf und Belag sind frei anpassbar.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von ApproachPlan
}  // ↳ Ende von Valley
