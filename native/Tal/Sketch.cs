using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    internal enum TraceMode { Straight, Curve, Freehand, Polyline }
    internal TraceMode Trace;
    internal PlotStyle Layout;
    internal int PathWidth=1,RowGap,BedGap,Bays=1;
    internal bool Across,Pavers;
    internal Cell? Anchor;
    internal List<Cell>? Draft;
    List<Cell>? redo;
    internal Cell? placement=>Anchor??Hover;
    internal void UpdateDraft(){shapeError=null;lastStroke=null;PreviewStroke(Draft?.LastOrDefault()??Hover);}
    internal void RevisePlan(){
        if(redo==null||!Drawing)return;
        Draft=redo;redo=null;UpdateDraft();Tell("Entwurf wiederhergestellt.");
    }
    internal void ConfirmStroke(){
        if(Draft==null)return;
        if(ShapeError!=""){Tell(ShapeError);return;}
        bool ok=Tool=="hoe"?Act(V.PrepareBeds(Draft,Layout,Aligned,RowGap,BedGap,Across,RaisedBeds)):
            Act(V.BuildLine(Plan,Shapes.Trail(Draft,Plan=="path"?PathWidth:1),PlanTurn,Plan=="path"&&Pavers),true);
        if(ok)ResetDrawing();
    }
    internal bool Aligned=true,RaisedBeds;
    internal bool LaneTool=>Tool=="build"&&Moving==0&&Plan is "fence" or "path";
    internal bool Drawing=>LaneTool||Tool=="hoe";
    internal (Cell a,Cell b)? Chord;
    readonly List<Cell> samples=[];
    bool interrupted;
    internal BedDraft? BedPreview;
    internal List<Cell> RoadPreview=[];
    internal bool RoadOK;
    internal string RoadHint="";
    (Cell to,int rev,int count,int size,decimal cash,int jobs,int direction,int people)? lastStroke;
    internal PlotStyle ZoneShape;
    internal HashSet<Cell> ZoneFootprint(Cell start,Cell end){
        var points=ZoneShape==PlotStyle.Rectangle?new List<Cell>{start,end}:new List<Cell>(samples);
        if(points.Count==0)points.Add(start);
        if(points[^1]!=end)points.Add(end);
        return Shapes.Coverage(points,ZoneShape);
    }
    bool free=>Tool=="zones"?ZoneShape!=PlotStyle.Rectangle:LaneTool?Trace==TraceMode.Freehand:Layout!=PlotStyle.Rectangle;

    internal void ResetDrawing()
    {
        ClearPoints();ErasePhase=ShiftPhase=false;Draft=null;redo=null;Anchor=null;
        interrupted=false;samples.Clear();Chord=null;Drag=null;pressWorld=false;
        lastStroke=null;BedPreview=null;RoadPreview=[];RoadHint="";
    }
    bool CancelDrawing()
    {
        if(ShiftPhase){ShiftPhase=false;NoteTime=0;return true;}
        if(Anchor!=null){Anchor=null;World.Preview(null,false);return true;}
        if(Selection!=null){Selection=null;UpdateEarth(null);return true;}
        if(!Drawing||Chord==null&&Drag==null&&Draft==null)return false;
        if(Draft!=null){var keep=Draft;ResetDrawing();redo=keep;Tell("Entwurf zurückgenommen. Strg + Y stellt ihn wieder her.");return true;}
        ResetDrawing();Tell("Entwurf verworfen.");return true;
    }
    internal void UndoDrawing()
    {
        if(Nodes&&HasUndo){StepPoint(false);return;}
        if(CancelDrawing())return;
        if(!LaneTool)return;
        Act(V.UndoLine(),true);ResetDrawing();
    }
    void Sample(Cell? p,bool blocked)
    {
        if((!Drawing&&Tool!="zones")||!pressWorld||!free)return;
        if(p==null||blocked){interrupted=true;return;}
        if(samples.Count==0||samples[^1]!=p.Value)samples.Add(p.Value);
    }
    List<Cell> Points(Cell here)
    {
        if(Draft!=null&&Drag==null)return Draft;
        if(Chord is {} bend)return Shapes.Bend(bend.a,here,bend.b);
        if(Drag is not Cell start)return [here];
        if(!free)return [start,here];
        var points=new List<Cell>(samples);
        if(points.Count==0||points[^1]!=here)points.Add(here);
        return points;
    }
    List<Cell> ProposedLine(Cell here)=>Shapes.Trail(Points(here),Plan=="path"?PathWidth:1);
    void DrawWork(Cell start,Cell end)
    {
        if(interrupted){
            ResetDrawing();Tell("Zeichne innerhalb der Karte und außerhalb der Fenster.");return;
        }
        if(LaneTool&&Trace==TraceMode.Curve&&Chord==null&&start!=end){
            ResetDrawing();Chord=(start,end);NoteTime=0;return;
        }
        var path=Points(end);
        ResetDrawing();Draft=path;NoteTime=0;UpdateDraft();
    }
    internal void PreviewStroke(Cell? cursor)
    {
        if(Nodes&&ShapeError!=""){
            lastStroke=null;BedPreview=null;RoadPreview=[];RoadHint=ShapeError;RoadOK=false;return;
        }
        if(Draft!=null&&Drag==null)cursor=Draft[^1];
        if(!Drawing||cursor is not Cell here){
            lastStroke=null;BedPreview=null;RoadPreview=[];RoadHint="";
            return;
        }
        int people=0;
        if(LaneTool&&Plan=="fence")
            foreach(var a in V.S.People)people=HashCode.Combine(people,a.At,a.Next);
        var key=(here,V.Revision,samples.Count,PathWidth,V.F.Money,V.Player.Jobs.Count+V.Helper.Jobs.Count,PlanTurn,people);
        if(key==lastStroke)return;
        lastStroke=key;
        if(interrupted){BedPreview=null;RoadPreview=[];RoadHint="Zeichenfläche verlassen. Ziehe die Strecke neu.";RoadOK=false;return;}
        if(Tool=="hoe"){
            BedPreview=V.InspectBeds(Shapes.Beds(Points(here),Layout,Aligned,RowGap,BedGap,Across));
            return;
        }
        RoadPreview=ProposedLine(here);
        var test=V.CheckLine(Plan,RoadPreview,PlanTurn,Plan=="path"&&Pavers);
        RoadOK=test.Ok;RoadHint=test.Message;
    }
}

public partial class Main
{
    internal int PhaseIndex;
    internal bool ErasePhase,ShiftPhase;
    internal bool CanPlan=>Moving==0&&Plan!="pot"&&(Panel=="garden"||Panel=="build");
    internal Blueprint? ActivePhase(){
        if(!CanPlan||ShapeError!="")return null;
        if(Tool=="hoe"&&Draft!=null)return new("bed",Draft.ToArray(),(int)Layout,Align:Aligned,RowGap:RowGap,BedGap:BedGap,Across:Across){Raised=RaisedBeds};
        if(LaneTool&&Draft!=null)return new(Plan,Draft.ToArray(),(int)Trace,PlanTurn,Plan=="path"?PathWidth:1,Plan=="path"&&Pavers);
        if(!Drawing&&Anchor is Cell at)return new(Plan,[at],Direction:PlanTurn,Modules:Plan is "shed" or "pond"?Bays:1){Cultivar=Plan=="apple"?Sapling:null,Skew=Site.Rotatable(Plan)?Fine:0,ExtraRows=Plan=="shed"?DepthRows-1:0};
        return null;
    }
    internal void Remember(){
        if(ActivePhase() is {} draft&&Act(V.SavePhase(draft),true)){
            PhaseIndex=V.PhaseCount-1;ErasePhase=ShiftPhase=false;
        }
    }
    internal void Recall(Blueprint b,bool focus=true){
        if(!b.Valid)return;
        SwitchTool(b.Beds?"hoe":"build");
        ResetDrawing();PlanTurn=b.Direction;
        if(b.Beds){Layout=(PlotStyle)b.Style;Aligned=b.Align;RowGap=b.RowGap;BedGap=b.BedGap;Across=b.Across;RaisedBeds=b.Raised;}
        else{Plan=b.Kind;Sapling=b.Cultivar;Trace=(TraceMode)b.Style;Pavers=b.Paved;PathWidth=b.Width;Bays=b.Modules;Fine=b.Skew;DepthRows=1+b.ExtraRows;}
        if(b.Beds||b.Lane){Draft=b.Points.ToList();UpdateDraft();}
        else Anchor=b.Points[0];
        if(focus){
            float left=b.Points.Min(p=>p.X),right=b.Points.Max(p=>p.X);
            float top=b.Points.Min(p=>p.Z),bottom=b.Points.Max(p=>p.Z);
            World.Focus(new((left+right+1)*.5f,0,(top+bottom+1)*.5f),Math.Clamp(18+Math.Max(right-left,bottom-top)*2.1f,20,110));
        }
        RefreshSite();NoteTime=0;
    }
    internal void ShiftPlan(Cell pos,int turns){
        var next=ActivePhase()?.MoveTo(pos,turns);
        if(next==null){Tell("Die ganze Vorlage muss auf die Karte passen.");return;}
        Recall(next,false);
    }
}
