using Godot;
using System.Globalization;
namespace Tal;

public partial class Main
{
    internal bool Nodes=>Tool=="hoe"?Layout is PlotStyle.Corners or PlotStyle.Polygon:LaneTool&&Trace==TraceMode.Polyline;
    internal int SelectedPoint=-1;
    readonly record struct PointEdit(Cell[] Cells,int Selected);
    readonly List<PointEdit> undoPoints=[],redoPoints=[];
    internal bool HasUndo=>undoPoints.Count>0;
    internal bool HasRedo=>redoPoints.Count>0;
    PointEdit? grab;
    Vector2 grabAt;
    Cell startCell;
    string? shapeError;
    internal string ShapeError=>!Nodes?"":shapeError??=PlotContour.Problem(Draft??[],Tool=="hoe");
    PointEdit Snapshot()=>new(Draft?.ToArray()??[],SelectedPoint);
    void ClearPoints(){
        grab=null;undoPoints.Clear();redoPoints.Clear();SelectedPoint=-1;shapeError=null;
    }
    void RestorePoints(PointEdit edit){
        Draft=edit.Cells.Length==0?null:edit.Cells.ToList();
        SelectedPoint=edit.Selected;ShiftPhase=ErasePhase=false;redo=null;NoteTime=0;UpdateDraft();
    }
    static void PushPoint(List<PointEdit> history,PointEdit edit){
        if(history.Count>=64)history.RemoveAt(0);
        history.Add(edit);
    }
    void RecordPoints(PointEdit old){
        if(old.Cells.SequenceEqual(Draft??[]))return;
        PushPoint(undoPoints,old);redoPoints.Clear();redo=null;
    }
    internal void StepPoint(bool forward){
        var from=forward?redoPoints:undoPoints;
        if(!(Nodes||Brush)||from.Count==0)return;
        PushPoint(forward?undoPoints:redoPoints,Snapshot());
        var state=from[^1];from.RemoveAt(from.Count-1);RestorePoints(state);
    }
    internal void RemovePoint(){
        if(!Nodes||Draft==null||SelectedPoint<0||SelectedPoint>=Draft.Count)return;
        var old=Snapshot();
        Draft.RemoveAt(SelectedPoint);SelectedPoint=Math.Min(SelectedPoint,Draft.Count-1);
        if(Draft.Count==0)Draft=null;
        RecordPoints(old);ShiftPhase=false;UpdateDraft();
    }

    // Beds have corner coordinates. Lanes run through the centre of each cell.
    Vector2? PointScreen(Cell c){
        float offset=Tool=="hoe"?0:.5f;
        var a=World.OnGround(new(c.X+offset,0,c.Z+offset));
        return World.Eye.IsPositionBehind(a)?null:World.Eye.UnprojectPosition(a);
    }
    Cell? PointCell(Vector2 screen){
        if(Tool!="hoe")return ToCell(screen);
        if(World.Ground(screen) is not {} p)return null;
        Cell cell=new(Mathf.RoundToInt(p.X),Mathf.RoundToInt(p.Z));
        return cell.Inside?cell:null;
    }
    internal IEnumerable<(int Index,Vector2 Screen,Cell At)> Handles(bool insert){
        if(Draft==null)yield break;
        for(int i=0;i<Draft.Count;i++){
            var a=Draft[i];
            if(PointScreen(a) is not {} p)continue;
            if(!insert){yield return (i,p,a);continue;}
            if(i==Draft.Count-1&&(Tool!="hoe"||Draft.Count<3))continue;
            var b=Draft[(i+1)%Draft.Count];
            // Only offer an insertion that preserves the line exactly.
            int dx=b.X-a.X,dz=b.Z-a.Z,g=Math.Abs(dx),t=Math.Abs(dz);
            while(t>0)(g,t)=(t,g%t);
            if(g<2||PointScreen(b) is not {} q)continue;
            var mid=a.Offset(dx/g*(g/2),dz/g*(g/2));
            if(PointScreen(mid) is {} m&&Math.Min(m.DistanceTo(p),m.DistanceTo(q))>25)yield return (i+1,m,mid);
        }
    }
    void BeginPoint(Vector2 p){
        if(PointCell(p) is not {} cell)return;
        float range=13;
        bool insert=true;
        int index=Draft?.Count??0;
        foreach(bool plus in new[]{false,true}){
            foreach(var h in Handles(plus)){
                float d=p.DistanceTo(h.Screen);
                if(d>range)continue;
                range=d;index=h.Index;cell=h.At;insert=plus;
            }
            if(!insert)break;
        }
        if(insert&&Draft?.Count>=1024){Tell("Die Vorlage hat bereits 1.024 Punkte.");return;}
        grab=Snapshot();grabAt=p;startCell=cell;SelectedPoint=index;NoteTime=0;
        if(insert){Draft??=[];Draft.Insert(index,cell);}
        UpdateDraft();
    }
    void DropPoint(bool commit){
        if(grab is not {} old)return;
        grab=null;
        if(commit)RecordPoints(old);else RestorePoints(old);
    }
    bool PointInput(InputEvent e){
        if(grab==null)return false;
        if(e is InputEventKey{Keycode:Key.Escape,Pressed:true} or InputEventMouseButton{ButtonIndex:MouseButton.Right,Pressed:true}){
            DropPoint(false);return true;
        }
        if(e is InputEventMouse mouse){
            bool release=e is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:false};
            var p=mouse.Position;
            var cell=grabAt.DistanceTo(p)<4?startCell:PointCell(p);
            bool ok=cell.HasValue&&!Ui.Covered(p);
            if(ok&&Draft!=null&&Draft[SelectedPoint]!=cell){
                Draft[SelectedPoint]=cell!.Value;UpdateDraft();
            }
            if(release)DropPoint(ok);
        }
        return true;
    }
}

public partial class Hud
{
    void DrawPoints(){
        if(App.Draft==null)return;
        Vector2? prev=null,first=null;
        int index=-1;
        var outline=App.ShapeError==""?Milk:Coral;
        void Link(Vector2 a,Vector2 b){
            if(a.DistanceSquaredTo(b)<1)return;
            DrawLine(a,b,Pine,4,true);DrawDashedLine(a,b,outline,2,7);
        }
        foreach(var h in App.Handles(false)){
            if(h.Index==0)first=h.Screen;
            if(prev.HasValue&&index+1==h.Index)Link(prev.Value,h.Screen);
            prev=h.Screen;index=h.Index;
        }
        if(first.HasValue&&App.Tool=="hoe"&&index>=2&&index==App.Draft.Count-1)Link(prev!.Value,first.Value);
        foreach(var h in App.Handles(true)){
            var p=h.Screen;
            DrawCircle(p,9,Pine,true,-1,true);
            DrawLine(p-Vector2.Right*5,p+Vector2.Right*5,Milk,2);
            DrawLine(p-Vector2.Up*5,p+Vector2.Up*5,Milk,2);
        }
        foreach(var h in App.Handles(false)){
            bool current=h.Index==App.SelectedPoint;
            DrawCircle(h.Screen,current?11:8,Pine,true,-1,true);
            DrawCircle(h.Screen,current?8:5,current?Ochre:Milk,true,-1,true);
            if(current)DrawCircle(h.Screen,3,Pine);
        }
    }
    void PointTools(ref string detail,ref string hint,ref bool issue){
        bool area=App.Tool=="hoe";
        int n=App.Draft?.Count??0;
        if(n>0||App.HasRedo){
            Card(436,562,729,49,Pine,13);
            string measure=App.ShapeError==""?PlotContour.Measure(App.Draft!,area).ToString("0.#",CultureInfo.GetCultureInfo("de-DE"))+(area?" m² Umriss":" m Linie"):"in Planung";
            T($"{n} "+(n==1?"Punkt":"Punkte")+"   ·   "+measure,451,588,285,16,Milk,true);
            Button(741,569,143,35,"Punkt löschen",App.RemovePoint,
                blocked:(App.SelectedPoint>=0)?null:"Wähle zuerst einen gesetzten Punkt.",dark:true,size:15);
            Button(892,569,125,35,"Rückgängig",()=>App.StepPoint(false),
                blocked:(App.HasUndo)?null:"Es gibt keinen Schritt zum Zurücknehmen.",dark:true,size:15);
            Button(1025,569,129,35,"Wiederholen",()=>App.StepPoint(true),
                blocked:(App.HasRedo)?null:"Du hast noch keinen Schritt zurückgenommen.",dark:true,size:15);
        }
        if(App.ShapeError!=""){
            detail=App.ShapeError;issue=n>=(area?3:2);
        }else if(area&&App.BedPreview?.Ready.Count==0&&!issue){
            detail="Kein ganzes Beet passt. Form, Raster oder Abstände anpassen.";issue=true;
        }
        if(!area||App.BedPreview?.Skipped.Count is not >0)
            hint="Klicken setzt Punkte. Ziehen verschiebt sie. Mit + teilst du eine Kante.";
    }
}
