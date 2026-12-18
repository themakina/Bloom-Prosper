using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal enum TraceMode { Straight, Curve, Freehand, Polyline }  // ↳ Definiert die Aufzählung TraceMode
    internal TraceMode Trace;  // ↳ Legt Trace vom Typ TraceMode an
    internal PlotStyle Layout;  // ↳ Legt Layout vom Typ PlotStyle an
    internal int PathWidth=1,RowGap,BedGap,Bays=1;  // ↳ Legt PathWidth, RowGap, BedGap, Bays vom Typ int an
    internal bool Across,Pavers;  // ↳ Legt Across, Pavers vom Typ bool an
    internal Cell? Anchor;  // ↳ Legt Anchor vom Typ Cell? an
    internal List<Cell>? Draft;  // ↳ Legt Draft vom Typ List<Cell>? an
    List<Cell>? redo;  // ↳ Legt redo vom Typ List<Cell>? an
    internal Cell? placement=>Anchor??Hover;  // ↳ placement liefert Anchor oder ersatzweise Hover
    internal void UpdateDraft(){shapeError=null;lastStroke=null;PreviewStroke(Draft?.LastOrDefault()??Hover);}  // ↳ Definiert die Aktion UpdateDraft
    internal void RevisePlan(){  // ↳ Definiert die Aktion RevisePlan
        if(redo==null||!Drawing)return;  // ↳ Beendet den Aufruf, falls redo==null||!Drawing
        Draft=redo;redo=null;UpdateDraft();Tell("Entwurf wiederhergestellt.");  // ↳ Setzt Draft auf redo
    }  // ↳ Ende von RevisePlan
    internal void ConfirmStroke(){  // ↳ Definiert die Aktion ConfirmStroke
        if(Draft==null)return;  // ↳ Beendet den Aufruf, falls Draft==null
        if(ShapeError!=""){Tell(ShapeError);return;}  // ↳ Führt den Zweig aus, wenn ShapeError!=""
        bool ok=Tool=="mowbrush"?Act(V.MowBrush(Draft)):Tool=="hoe"?Act(V.PrepareBeds(Draft,Layout,Aligned,RowGap,BedGap,Across,RaisedBeds,PlanTurn)):  // ↳ Initialisiert ok mit je nach Tool=="mowbrush" entweder Act(V.MowBrush… oder Tool=="hoe"?Act(V…
            Act(V.BuildLine(Plan,Shapes.Trail(Draft,Plan=="path"?PathWidth:1),PlanTurn,Plan=="path"&&Pavers),true);  // ↳ Ruft Act auf
        if(ok)ResetDrawing();  // ↳ Ruft ResetDrawing auf, falls ok
    }  // ↳ Ende von ConfirmStroke
    internal bool Aligned=true,RaisedBeds;  // ↳ Legt Aligned, RaisedBeds vom Typ bool an
    internal bool LaneTool=>Tool=="build"&&Moving==0&&Plan is "fence" or "path";  // ↳ LaneTool liefert Tool=="build"&&Moving==0&&Plan is "fence"…
    internal bool Drawing=>LaneTool||Tool is "hoe" or "mowbrush";  // ↳ Drawing liefert LaneTool||Tool is "hoe" or "mowbrush"
    internal bool Brush=>Tool=="mowbrush"||Tool=="hoe"&&Layout==PlotStyle.Marks;  // ↳ Brush liefert Tool=="mowbrush"||Tool=="hoe"&&Layout=…
    internal bool SingleBed=>Tool=="hoe"&&BedOutline.Individual(Layout);  // ↳ SingleBed liefert Tool=="hoe"&&BedOutline.Individual(Layout)
    bool eraseStroke;  // ↳ Legt eraseStroke vom Typ bool an
    internal (Cell a,Cell b)? Chord;  // ↳ Legt Chord vom Typ (Cell a,Cell b)? an
    readonly List<Cell> samples=[];  // ↳ Initialisiert samples mit []
    bool interrupted;  // ↳ Legt interrupted vom Typ bool an
    internal BedDraft? BedPreview;  // ↳ Legt BedPreview vom Typ BedDraft? an
    internal List<Cell> RoadPreview=[];  // ↳ Initialisiert RoadPreview mit []
    internal bool RoadOK;  // ↳ Legt RoadOK vom Typ bool an
    internal string RoadHint="";  // ↳ Initialisiert RoadHint mit ""
    (Cell to,int rev,int count,int size,decimal cash,int jobs,int direction,int people)? lastStroke;  // ↳ Legt lastStroke vom Typ (Cell to,int rev,int count,int size… an
    internal PlotStyle ZoneShape;  // ↳ Legt ZoneShape vom Typ PlotStyle an
    internal HashSet<Cell> ZoneFootprint(Cell start,Cell end){  // ↳ Definiert ZoneFootprint mit Rückgabetyp HashSet<Cell>
        var points=ZoneShape==PlotStyle.Rectangle?new List<Cell>{start,end}:new List<Cell>(samples);  // ↳ Initialisiert points mit je nach ZoneShape==PlotStyle… entweder new List<Cell>{st… oder new List<Cell>…
        if(points.Count==0)points.Add(start);  // ↳ Ergänzt start in points, falls points.Count==0
        if(points[^1]!=end)points.Add(end);  // ↳ Ergänzt end in points, falls points[^1]!=end
        return Shapes.Coverage(points,ZoneShape);  // ↳ Liefert Shapes.Coverage(points,ZoneShape)
    }  // ↳ Ende von ZoneFootprint
    bool free=>Tool=="zones"?ZoneShape!=PlotStyle.Rectangle:LaneTool?Trace==TraceMode.Freehand:Brush||Layout is PlotStyle.Stroke or PlotStyle.Outline;  // ↳ free liefert je nach Tool=="zones" entweder ZoneShape!… oder LaneTool?Trace=…

    internal void ResetDrawing()  // ↳ Definiert die Aktion ResetDrawing
    {  // ↳ Beginn von ResetDrawing
        ClearPoints();ErasePhase=ShiftPhase=false;Draft=null;redo=null;Anchor=null;  // ↳ Ruft ClearPoints auf
        interrupted=false;samples.Clear();Chord=null;Drag=null;pressWorld=false;  // ↳ Setzt interrupted auf false
        lastStroke=null;BedPreview=null;RoadPreview=[];RoadHint="";  // ↳ Setzt lastStroke auf null
    }  // ↳ Ende von ResetDrawing
    bool CancelDrawing()  // ↳ Definiert CancelDrawing mit Rückgabetyp bool
    {  // ↳ Beginn von CancelDrawing
        if(ShiftPhase){ShiftPhase=false;NoteTime=0;return true;}  // ↳ Führt den Zweig aus, wenn ShiftPhase
        if(Anchor!=null){Anchor=null;World.Preview(null,false);return true;}  // ↳ Führt den Zweig aus, wenn Anchor!=null
        if(Selection!=null){Selection=null;UpdateEarth(null);return true;}  // ↳ Führt den Zweig aus, wenn Selection!=null
        if(!Drawing||Chord==null&&Drag==null&&Draft==null)return false;  // ↳ Liefert false, falls !Drawing||Chord==null&&Drag==null&&Draft…
        if(Draft!=null){var keep=Draft;ResetDrawing();redo=keep;Tell("Entwurf zurückgenommen. Strg + Y stellt ihn wieder her.");return true;}  // ↳ Führt den Zweig aus, wenn Draft!=null
        ResetDrawing();Tell("Entwurf verworfen.");return true;  // ↳ Ruft ResetDrawing auf
    }  // ↳ Ende von CancelDrawing
    internal void UndoDrawing()  // ↳ Definiert die Aktion UndoDrawing
    {  // ↳ Beginn von UndoDrawing
        if((Nodes||Brush)&&HasUndo){StepPoint(false);return;}  // ↳ Führt den Zweig aus, wenn (Nodes||Brush)&&HasUndo
        if(CancelDrawing())return;  // ↳ Beendet den Aufruf, falls CancelDrawing()
        if(!LaneTool)return;  // ↳ Beendet den Aufruf, falls !LaneTool
        Act(V.UndoLine(),true);ResetDrawing();  // ↳ Ruft Act auf
    }  // ↳ Ende von UndoDrawing
    void Sample(Cell? p,bool blocked)  // ↳ Definiert die Aktion Sample
    {  // ↳ Beginn von Sample
        if((!Drawing&&Tool!="zones")||!pressWorld||!free)return;  // ↳ Beendet den Aufruf, falls (!Drawing&&Tool!="zones"…
        if(p==null||blocked){interrupted=true;return;}  // ↳ Führt den Zweig aus, wenn p==null||blocked
        if(samples.Count==0||samples[^1]!=p.Value)samples.Add(p.Value);  // ↳ Ergänzt p.Value in samples, falls samples.Count==0||samples[^1]!=p.Value
    }  // ↳ Ende von Sample
    List<Cell> Points(Cell here)  // ↳ Definiert Points mit Rückgabetyp List<Cell>
    {  // ↳ Beginn von Points
        if(Draft!=null&&Drag==null)return Draft;  // ↳ Liefert Draft, falls Draft!=null&&Drag==null
        if(Chord is {} bend)return Shapes.Bend(bend.a,here,bend.b);  // ↳ Liefert Shapes.Bend(bend.a,here,bend.b), falls Chord is {} bend
        if(Drag is not Cell start)return [here];  // ↳ Liefert [here], falls Drag is not Cell start
        if(!free)return [start,here];  // ↳ Liefert [start,here], falls !free
        var points=new List<Cell>(samples);  // ↳ Initialisiert points mit ein neues Objekt vom Typ List<Cell>
        if(points.Count==0||points[^1]!=here)points.Add(here);  // ↳ Ergänzt here in points, falls points.Count==0||points[^1]!=here
        return points;  // ↳ Liefert points
    }  // ↳ Ende von Points
    // Each stroke is interpolated separately. There is no segment from
    // the end of one stroke to the beginning of the next.
    List<Cell> Painted(Cell here){  // ↳ Definiert Painted mit Rückgabetyp List<Cell>
        if(Drag==null&&Draft!=null)return Draft;  // ↳ Liefert Draft, falls Drag==null&&Draft!=null
        var stroke=Shapes.Trail(Points(here));  // ↳ Initialisiert stroke mit Shapes.Trail(Points(here))
        var prior=Draft??[];  // ↳ Initialisiert prior mit Draft oder ersatzweise []
        if(Tool=="hoe"){  // ↳ Führt den Zweig aus, wenn Tool=="hoe"
            var cells=Shapes.Beds(prior,PlotStyle.Marks,Aligned,RowGap,BedGap,Across);  // ↳ Initialisiert cells mit Shapes.Beds(prior,PlotStyle.Marks,Aligned…
            if(!Aligned&&cells.Count>0){  // ↳ Führt den Zweig aus, wenn !Aligned&&cells.Count>0
                var offset=cells[0];  // ↳ Initialisiert offset mit cells[0]
                int sx=2+(Across?RowGap:BedGap),sz=2+(Across?BedGap:RowGap);  // ↳ Legt sx, sz vom Typ int an
                stroke=stroke.Select(c=>offset.Offset((int)Math.Floor((c.X-offset.X)/(double)sx)*sx,  // ↳ Setzt stroke auf eine Liste aus stroke.Select(c=>offset.Offset((int)Math…
                    (int)Math.Floor((c.Z-offset.Z)/(double)sz)*sz)).Distinct().ToList();  // ↳ Übergibt (int)Math.Floor((c.Z-offset.Z)/(double)sz…
            }else stroke=Shapes.Beds(stroke,PlotStyle.Marks,Aligned,RowGap,BedGap,Across);  // ↳ Ende von Bedingung !Aligned&&cells.Count>0
            prior=cells;  // ↳ Setzt prior auf cells
        }else stroke=stroke.Where(c=>V.MeadowAllowed(c)&&V.FloraAt(c).Cuttable).ToList();  // ↳ Ende von Bedingung Tool=="hoe"
        bool remove=eraseStroke||stroke.Count==1&&prior.Contains(stroke[0]);  // ↳ Initialisiert remove mit eraseStroke||stroke.Count==1&&prior…
        return remove?prior.Except(stroke).ToList():prior.Union(stroke).ToList();  // ↳ Liefert je nach remove entweder prior.Except… oder prior.Union…
    }  // ↳ Ende von Painted

    void FinishBrush(Cell end){  // ↳ Definiert die Aktion FinishBrush
        var old=Snapshot();  // ↳ Initialisiert old mit Snapshot()
        var next=Painted(end);  // ↳ Initialisiert next mit Painted(end)
        pressWorld=false;Drag=null;samples.Clear();eraseStroke=false;interrupted=false;  // ↳ Setzt pressWorld auf false
        Draft=next.Count==0?null:next;  // ↳ Setzt Draft auf je nach next.Count==0 entweder null oder next
        RecordPoints(old);NoteTime=0;UpdateDraft();  // ↳ Ruft RecordPoints mit old auf
    }  // ↳ Ende von FinishBrush

    List<Cell> ProposedLine(Cell here)=>Shapes.Trail(Points(here),Plan=="path"?PathWidth:1);  // ↳ ProposedLine liefert Shapes.Trail(Points(here),Plan=…
    void DrawWork(Cell start,Cell end)  // ↳ Definiert die Aktion DrawWork
    {  // ↳ Beginn von DrawWork
        if(interrupted){  // ↳ Führt den Zweig aus, wenn interrupted
            if(Brush){pressWorld=false;Drag=null;samples.Clear();interrupted=false;UpdateDraft();}  // ↳ Führt den Zweig aus, wenn Brush
            else ResetDrawing();  // ↳ Führt den Alternativzweig aus
            Tell("Zeichne innerhalb der Karte und außerhalb der Fenster.");return;  // ↳ Ruft Tell auf
        }  // ↳ Ende von Bedingung interrupted
        if(Brush){FinishBrush(end);return;}  // ↳ Führt den Zweig aus, wenn Brush
        if(LaneTool&&Trace==TraceMode.Curve&&Chord==null&&start!=end){  // ↳ Führt den Zweig aus, wenn LaneTool&&Trace==TraceMode.Curve&&Chord=…
            ResetDrawing();Chord=(start,end);NoteTime=0;return;  // ↳ Ruft ResetDrawing auf
        }  // ↳ Ende von Bedingung LaneTool&&Trace==TraceMode…
        var path=Points(end);  // ↳ Initialisiert path mit Points(end)
        ResetDrawing();Draft=path;NoteTime=0;UpdateDraft();  // ↳ Ruft ResetDrawing auf
    }  // ↳ Ende von DrawWork
    internal void PreviewStroke(Cell? cursor)  // ↳ Definiert die Aktion PreviewStroke
    {  // ↳ Beginn von PreviewStroke
        if(Nodes&&ShapeError!=""){  // ↳ Führt den Zweig aus, wenn Nodes&&ShapeError!=""
            lastStroke=null;BedPreview=null;RoadPreview=[];RoadHint=ShapeError;RoadOK=false;return;  // ↳ Setzt lastStroke auf null
        }  // ↳ Ende von Bedingung Nodes&&ShapeError!=""
        if(Draft!=null&&Drag==null)cursor=Draft[^1];  // ↳ Setzt cursor auf Draft[^1], falls Draft!=null&&Drag==null
        if(!Drawing||cursor is not Cell here){  // ↳ Führt den Zweig aus, wenn !Drawing||cursor is not Cell here
            lastStroke=null;BedPreview=null;RoadPreview=[];RoadHint="";  // ↳ Setzt lastStroke auf null
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !Drawing||cursor is not Cell…
        int people=0;  // ↳ Initialisiert people mit 0
        if(LaneTool&&Plan=="fence")  // ↳ Führt den Zweig aus, wenn LaneTool&&Plan=="fence"
            foreach(var a in V.S.People)people=HashCode.Combine(people,a.At,a.Next);  // ↳ Verarbeitet jedes a aus V.S.People
        var key=(here,V.Revision,samples.Count,PathWidth,V.F.Money,V.Player.Jobs.Count+V.Helper.Jobs.Count,PlanTurn,people);  // ↳ Initialisiert key mit (here,V.Revision,samples.Count,PathWidth,V…
        if(key==lastStroke)return;  // ↳ Beendet den Aufruf, falls key==lastStroke
        lastStroke=key;  // ↳ Setzt lastStroke auf key
        if(interrupted){BedPreview=null;RoadPreview=[];RoadHint="Zeichenfläche verlassen. Ziehe die Strecke neu.";RoadOK=false;return;}  // ↳ Führt den Zweig aus, wenn interrupted
        if(Tool=="mowbrush"){  // ↳ Führt den Zweig aus, wenn Tool=="mowbrush"
            RoadPreview=Painted(here);  // ↳ Setzt RoadPreview auf Painted(here)
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung Tool=="mowbrush"
        if(Tool=="hoe"){  // ↳ Führt den Zweig aus, wenn Tool=="hoe"
            var path=Brush?Painted(here):Points(here);  // ↳ Initialisiert path mit je nach Brush entweder Painted(here) oder Points(here)
            BedPreview=SingleBed?V.InspectForm(new BedOutline(Layout,path.ToArray(),PlanTurn)):  // ↳ Setzt BedPreview auf je nach SingleBed entweder V.InspectForm(new… oder V.InspectBeds…
                V.InspectBeds(Shapes.Beds(path,Layout,Aligned,RowGap,BedGap,Across));  // ↳ Ruft V.InspectBeds auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung Tool=="hoe"
        RoadPreview=ProposedLine(here);  // ↳ Setzt RoadPreview auf ProposedLine(here)
        var test=V.CheckLine(Plan,RoadPreview,PlanTurn,Plan=="path"&&Pavers);  // ↳ Initialisiert test mit V.CheckLine(Plan,RoadPreview,PlanTurn,Plan…
        RoadOK=test.Ok;RoadHint=test.Message;  // ↳ Setzt RoadOK auf test.Ok
    }  // ↳ Ende von PreviewStroke
}  // ↳ Ende von Main

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal int PhaseIndex;  // ↳ Legt PhaseIndex vom Typ int an
    internal bool ErasePhase,ShiftPhase;  // ↳ Legt ErasePhase, ShiftPhase vom Typ bool an
    internal bool CanPlan=>Moving==0&&Plan!="pot"&&(Panel=="garden"||Panel=="build");  // ↳ CanPlan liefert Moving==0&&Plan!="pot"&&(Panel=…
    internal Blueprint? ActivePhase(){  // ↳ Definiert ActivePhase mit Rückgabetyp Blueprint?
        if(!CanPlan||ShapeError!="")return null;  // ↳ Liefert null, falls !CanPlan||ShapeError!=""
        if(Tool=="hoe"&&Draft!=null)return new("bed",Draft.ToArray(),(int)Layout,Direction:PlanTurn,Align:Aligned,RowGap:RowGap,BedGap:BedGap,Across:Across){Raised=RaisedBeds};  // ↳ Liefert eine neue Instanz mit ("bed",Draft.ToArray(),(int)Layout…, falls Tool=="hoe"&&Draft!=null
        if(LaneTool&&Draft!=null)return new(Plan,Draft.ToArray(),(int)Trace,PlanTurn,Plan=="path"?PathWidth:1,Plan=="path"&&Pavers);  // ↳ Liefert eine neue Instanz mit (Plan,Draft.ToArray(),(int)Trace,PlanTurn…, falls LaneTool&&Draft!=null
        if(!Drawing&&Anchor is Cell at)return new(Plan,[at],Direction:PlanTurn,Modules:Plan is "shed" or "pond"?Bays:1){Cultivar=Plan=="apple"?Sapling:null,Skew=Site.Rotatable(Plan)?Fine:0,ExtraRows=Plan=="shed"?DepthRows-1:0};  // ↳ Liefert eine neue Instanz mit (Plan,[at],Direction:PlanTurn,Modules:Plan…, falls !Drawing&&Anchor is Cell at
        return null;  // ↳ Liefert null
    }  // ↳ Ende von ActivePhase
    internal void Remember(){  // ↳ Definiert die Aktion Remember
        if(ActivePhase() is {} draft&&Act(V.SavePhase(draft),true)){  // ↳ Führt den Zweig aus, wenn ActivePhase() is {} draft&&Act(V…
            PhaseIndex=V.PhaseCount-1;ErasePhase=ShiftPhase=false;  // ↳ Setzt PhaseIndex auf V.PhaseCount-1
        }  // ↳ Ende von Bedingung ActivePhase() is {} draft&&Act(V…
    }  // ↳ Ende von Remember
    internal void Recall(Blueprint b,bool focus=true){  // ↳ Definiert die Aktion Recall
        if(!b.Valid)return;  // ↳ Beendet den Aufruf, falls !b.Valid
        SwitchTool(b.Beds?"hoe":"build");  // ↳ Ruft SwitchTool mit b.Beds?"hoe":"build" auf
        ResetDrawing();PlanTurn=b.Direction;  // ↳ Ruft ResetDrawing auf
        if(b.Beds){Layout=(PlotStyle)b.Style;Aligned=b.Align;RowGap=b.RowGap;BedGap=b.BedGap;Across=b.Across;RaisedBeds=b.Raised;}  // ↳ Führt den Zweig aus, wenn b.Beds
        else{Plan=b.Kind;Sapling=b.Cultivar;Trace=(TraceMode)b.Style;Pavers=b.Paved;PathWidth=b.Width;Bays=b.Modules;Fine=b.Skew;DepthRows=1+b.ExtraRows;}  // ↳ Führt den Alternativzweig aus
        if(b.Beds||b.Lane){  // ↳ Führt den Zweig aus, wenn b.Beds||b.Lane
            Draft=b.Points.ToList();  // ↳ Setzt Draft auf eine Liste aus b.Points
            if(b.Beds&&Layout==PlotStyle.Stroke){  // ↳ Führt den Zweig aus, wenn b.Beds&&Layout==PlotStyle.Stroke
                Draft=Shapes.Beds(Draft,Layout,Aligned,RowGap,BedGap,Across);  // ↳ Setzt Draft auf Shapes.Beds(Draft,Layout,Aligned,RowGap…
                Layout=PlotStyle.Marks;  // ↳ Setzt Layout auf PlotStyle.Marks
            }  // ↳ Ende von Bedingung b.Beds&&Layout==PlotStyle.Stroke
            UpdateDraft();  // ↳ Ruft UpdateDraft auf
        }  // ↳ Ende von Bedingung b.Beds||b.Lane
        else Anchor=b.Points[0];  // ↳ Führt den Alternativzweig aus
        if(focus){  // ↳ Führt den Zweig aus, wenn focus
            float left=b.Points.Min(p=>p.X),right=b.Points.Max(p=>p.X);  // ↳ Legt left, right vom Typ float an
            float top=b.Points.Min(p=>p.Z),bottom=b.Points.Max(p=>p.Z);  // ↳ Legt top, bottom vom Typ float an
            World.Focus(new((left+right+1)*.5f,0,(top+bottom+1)*.5f),Math.Clamp(18+Math.Max(right-left,bottom-top)*2.1f,20,110));  // ↳ Ruft World.Focus auf
        }  // ↳ Ende von Bedingung focus
        RefreshSite();NoteTime=0;  // ↳ Ruft RefreshSite auf
    }  // ↳ Ende von Recall
    internal void ShiftPlan(Cell pos,int turns){  // ↳ Definiert die Aktion ShiftPlan
        var next=ActivePhase()?.MoveTo(pos,turns);  // ↳ Initialisiert next mit ActivePhase()?.MoveTo(pos,turns)
        if(next==null){Tell("Die ganze Vorlage muss auf die Karte passen.");return;}  // ↳ Führt den Zweig aus, wenn next==null
        Recall(next,false);  // ↳ Ruft Recall auf
    }  // ↳ Ende von ShiftPlan
}  // ↳ Ende von Main
