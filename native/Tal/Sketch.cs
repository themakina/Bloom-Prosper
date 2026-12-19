using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal enum TraceMode { Straight, Curve, Freehand, Polyline, Radius=Blueprint.CircleStyle }  // ↳ Ergänzt Sketch um internal enum TraceMode { Straight…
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
        bool ok=Tool=="mowbrush"?Act(V.MowBrush(Draft,LeaveMargin)):Tool=="hoe"?Act(V.PrepareBeds(Draft,Layout,Aligned,RowGap,BedGap,Across,RaisedBeds,PlanTurn)):  // ↳ Setzt ok auf Tool=="mowbrush"?Act(V.MowBrush(Dr…
            Act(V.BuildLine(Plan,PrecisePath?[]:Shapes.Trail(Draft,Plan=="path"?PathWidth:1),PlanTurn,Plan=="path"&&Pavers,ArcFor(Draft)),true);  // ↳ Ruft Act auf.
        if(ok){ResetDrawing();Eraser=false;}  // ↳ Leert nur den erfolgreich bestätigten Entwurf und beendet das Radieren.
    }  // ↳ Ende von ConfirmStroke
    internal bool Aligned=true,RaisedBeds;  // ↳ Legt Aligned, RaisedBeds vom Typ bool an
    internal bool LaneTool=>Tool=="build"&&Moving==0&&Plan is "fence" or "path";  // ↳ LaneTool liefert Tool=="build"&&Moving==0&&Plan is "fence"…
    internal bool Radial=>LaneTool&&Plan=="path"&&Trace==TraceMode.Radius;  // ↳ Aktiviert Kreisgeometrie nur für den gewählten Wegmodus.
    internal bool FreeStraight=true;  // ↳ Neue gerade Wege beginnen am tatsächlichen Mauspunkt.
    internal bool StraightPath=>LaneTool&&Plan=="path"&&Trace==TraceMode.Straight;  // ↳ Der Zaun behält seine festen Segmente.
    internal bool PrecisePath=>Radial||StraightPath&&FreeStraight;  // ↳ Gerade und Radius teilen die Eingabe auf einen Zentimeter.
    internal void AlignPath(bool freeLine){  // ↳ Schaltet die Vorschau um, ohne einen vorhandenen Entwurf zu löschen.
        FreeStraight=freeLine;NoteTime=0;UpdateDraft();  // ↳ Fläche und Preis reagieren sofort auf den Wechsel.
    }  // ↳ Ende der Ausrichtungswahl.
    internal int BendRadius=6;  // ↳ Ein neuer Bogen erhält sechs Meter Radius.
    internal bool ReverseBend;  // ↳ Ergänzt ConfirmStroke um internal bool ReverseBend;
    internal CircularWalk? ArcPreview;  // ↳ Verbindet Preisangabe und sichtbare Vorschau mit einem einzigen Bogen.
    PathEnds? bendEnds;  // ↳ Der Entwurf behält beide Mauspunkte bis zum Bau oder Abbruch.
    PathEnds? FineEnds=>Radial&&bendEnds is {Start.X:50,Start.Z:50,End.X:50,End.Z:50}?null:  // ↳ Kreiswege zwischen zwei Feldmitten nutzen das bestehende Speicherformat.
        StraightPath&&FreeStraight?bendEnds??new PathEnds(new(50,50),new(50,50)):bendEnds;  // ↳ Ein übernommener Rasterweg kann auf freie Feldmitten umgestellt werden.
    CircularWalk? ArcFor(List<Cell> points)=>PrecisePath?new(points[0],points[^1],Radial?BendRadius:0,PathWidth,Radial&&ReverseBend){Ends=FineEnds}:null;  // ↳ Vorschau und Bestellung nehmen denselben geraden oder gebogenen Verlauf.
    internal void FlipBend(){  // ↳ Definiert die Aktion FlipBend.
        ReverseBend=!ReverseBend;NoteTime=0;UpdateDraft();  // ↳ Setzt ReverseBend auf !ReverseBend;NoteTime=0;UpdateDraf…
    }  // ↳ Ende von FlipBend
    internal bool Drawing=>LaneTool||Tool is "hoe" or "mowbrush";  // ↳ Drawing liefert LaneTool||Tool is "hoe" or "mowbrush"
    internal bool PaintBed=>Tool=="hoe"&&Layout==PlotStyle.Paint;  // ↳ Ermittelt PaintBed für die aktuelle Auswahl.
    internal bool RoundBrush=>Tool=="mowbrush"||PaintBed;  // ↳ Ermittelt RoundBrush für die aktuelle Auswahl.
    internal bool Brush=>RoundBrush||Tool=="hoe"&&Layout==PlotStyle.Marks;  // ↳ Ermittelt Brush für die aktuelle Auswahl.
    internal bool SingleBed=>Tool=="hoe"&&!PaintBed&&BedOutline.Individual(Layout);  // ↳ Ermittelt SingleBed für die aktuelle Auswahl.
    internal int BrushRadius;  // ↳ Speichert die Ausdehnung neben dem mittleren Wiesenmeter.
    internal bool Eraser,LeaveMargin;  // ↳ Merkt Werkzeug und Pflanzenschutz für die nächsten Striche.
    internal List<Cell> Spared=[];  // ↳ Markiert ausgelassene Wiese am Beetrand.
    internal void ToggleMargin(){  // ↳ Definiert die Aktion ToggleMargin.
        LeaveMargin=!LeaveMargin;NoteTime=0;UpdateDraft();  // ↳ Setzt LeaveMargin auf !LeaveMargin;NoteTime=0;UpdateDraf…
    }  // ↳ Ende von ToggleMargin
    bool eraseStroke;  // ↳ Hält die beim Drücken gewählte Strichart bis zum Loslassen fest.
    internal bool Removing=>Drag==null?Eraser:eraseStroke;  // ↳ Ermittelt Removing für die aktuelle Auswahl.
    readonly HashSet<Cell> freshPaint=[];  // ↳ Sammelt jeden Wiesenmeter des laufenden Zugs einmal.
    internal void SetBrush(int value){  // ↳ Definiert die Aktion SetBrush.
        BrushRadius=Math.Clamp(value,0,FieldBrush.Limit);  // ↳ Setzt BrushRadius auf Math.Clamp(value,0,FieldBrush.Limi…
        NoteTime=0;UpdateDraft();  // ↳ Setzt NoteTime auf 0;UpdateDraft();
    }  // ↳ Ende von SetBrush
    internal void ToggleEraser(){  // ↳ Definiert die Aktion ToggleEraser.
        Eraser=!Eraser;NoteTime=0;UpdateDraft();  // ↳ Setzt Eraser auf !Eraser;NoteTime=0;UpdateDraft();
    }  // ↳ Ende von ToggleEraser
    void AbortBrush(){  // ↳ Deklariert void AbortBrush
        pressWorld=false;Drag=null;interrupted=eraseStroke=false;  // ↳ Setzt pressWorld auf false;Drag=null;interrupted=eraseS…
        samples.Clear();freshPaint.Clear();UpdateDraft();  // ↳ Ruft samples.Clear auf.
        Tell("Strich verworfen. Lass die Taste auf der Wiese los.");  // ↳ Ruft Tell auf.
    }  // ↳ Ende von AbortBrush
    internal (Cell a,Cell b)? Chord;  // ↳ Legt Chord vom Typ (Cell a,Cell b)? an
    readonly List<Cell> samples=[];  // ↳ Initialisiert samples mit []
    bool interrupted;  // ↳ Legt interrupted vom Typ bool an
    internal bool ForeignBed {get;private set;}  // ↳ Merkt, ob die letzte abgelehnte Beetzeichnung vollständig auf fremdem Grund angesetzt wurde.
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
        ForeignBed=false;  // ↳ Beim Lösen entfällt auch der Rückweg aus der fremden Zeichnung.
        ClearPoints();ErasePhase=ShiftPhase=false;Draft=null;redo=null;Anchor=null;  // ↳ Ruft ClearPoints auf
        interrupted=eraseStroke=false;freshPaint.Clear();samples.Clear();Chord=null;Drag=null;pressWorld=false;  // ↳ Setzt interrupted auf eraseStroke=false;freshPaint.Clear…
        ArcPreview=null;bendEnds=null;lastStroke=null;BedPreview=null;RoadPreview=[];Spared=[];RoadHint="";  // ↳ Ein neuer Zug übernimmt keine Koordinaten seines Vorgängers.
    }  // ↳ Ende von ResetDrawing
    bool CancelDrawing()  // ↳ Definiert CancelDrawing mit Rückgabetyp bool
    {  // ↳ Beginn von CancelDrawing
        if(Brush&&pressWorld){AbortBrush();return true;}  // ↳ Esc verwirft zuerst nur den unfertigen Strich.
        if(ShiftPhase){ShiftPhase=false;NoteTime=0;return true;}  // ↳ Führt den Zweig aus, wenn ShiftPhase
        if(Anchor!=null){Anchor=null;World.Preview(null,false);return true;}  // ↳ Führt den Zweig aus, wenn Anchor!=null
        if(Selection!=null){Selection=null;UpdateEarth(null);return true;}  // ↳ Führt den Zweig aus, wenn Selection!=null
        if(!Drawing||Chord==null&&Drag==null&&Draft==null)return false;  // ↳ Liefert false, falls !Drawing||Chord==null&&Drag==null&&Draft…
        if(Draft!=null){var keep=Draft;var ends=bendEnds;ResetDrawing();redo=keep;bendEnds=ends;Tell("Entwurf zurückgenommen. Strg + Y stellt ihn wieder her.");return true;}  // ↳ Stellt beim Wiederholen auch die Zentimeter des Bogens her.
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
        if(samples.Count!=0&&samples[^1]==p.Value)return;  // ↳ Prüft die Bedingung (samples.Count!=0&&samples[^1]==p.Value)return;
        if(RoundBrush){  // ↳ Prüft die Bedingung (RoundBrush)
            if(samples.Count==0)freshPaint.Clear();  // ↳ Prüft die Bedingung (samples.Count==0)freshPaint.Clear();
            foreach(var centre in FieldBrush.Sweep(samples.Count==0?p.Value:samples[^1],p.Value))  // ↳ Steuert die Schleife mit var centre in…
                freshPaint.UnionWith(FieldBrush.Disc(centre,BrushRadius));  // ↳ Ruft freshPaint.UnionWith auf.
        }  // ↳ Ende von Sample
        samples.Add(p.Value);  // ↳ Ruft samples.Add auf.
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
        if(RoundBrush){  // ↳ Prüft die Bedingung (RoundBrush)
            if(Drag!=null)Sample(here,false);  // ↳ Auch ein schnelles Loslassen ohne letztes Bewegungsereignis erreicht den Endpunkt.
            IEnumerable<Cell> paint=Drag==null?FieldBrush.Disc(here,BrushRadius):freshPaint;  // ↳ Verwendet unter der Maus den Stempel und beim Ziehen die ganze Spur.
            var marked=Draft??[];  // ↳ Ermittelt marked für Painted.
            if(Removing)return marked.Except(paint).ToList();  // ↳ Prüft die Bedingung (Removing)return marked.Except(paint).ToList();
            if(Tool=="mowbrush")paint=paint.Where(c=>V.MeadowAllowed(c)&&V.FloraAt(c).Cuttable);  // ↳ Prüft die Bedingung (Tool=="mowbrush")paint=paint.Where(c=>V.MeadowA…
            return marked.Union(paint).ToList();  // ↳ Liefert marked.Union(paint).ToList()
        }  // ↳ Ende von Painted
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
        }  // ↳ Ende von Bedingung Tool=="hoe"
        bool remove=eraseStroke||stroke.Count==1&&prior.Contains(stroke[0]);  // ↳ Initialisiert remove mit eraseStroke||stroke.Count==1&&prior…
        return remove?prior.Except(stroke).ToList():prior.Union(stroke).ToList();  // ↳ Liefert je nach remove entweder prior.Except… oder prior.Union…
    }  // ↳ Ende von Painted

    void FinishBrush(Cell end){  // ↳ Definiert die Aktion FinishBrush
        var old=Snapshot();  // ↳ Initialisiert old mit Snapshot()
        var next=Painted(end);  // ↳ Ermittelt next für FinishBrush.
        bool unchanged=next.SequenceEqual(Draft??[]);  // ↳ Setzt unchanged auf next.SequenceEqual(Draft??[]);
        bool clearing=eraseStroke;  // ↳ Setzt clearing auf eraseStroke;
        pressWorld=false;Drag=null;samples.Clear();eraseStroke=false;interrupted=false;  // ↳ Setzt pressWorld auf false
        Draft=next.Count==0?null:next;  // ↳ Setzt Draft auf je nach next.Count==0 entweder null oder next
        freshPaint.Clear();RecordPoints(old);NoteTime=0;UpdateDraft();  // ↳ Ruft freshPaint.Clear auf.
        if(unchanged&&RoundBrush&&clearing)Tell("Der Radierer entfernt nur eigene Markierungen.");  // ↳ Prüft die Bedingung (unchanged&&RoundBrush&&clearing)Tell("Der…
        else if(unchanged&&Tool=="mowbrush"&&Draft==null)Tell("Wähle hohes Gras auf einer freien Fläche deines Hofs.");  // ↳ Prüft die Bedingung (unchanged&&Tool=="mowbrush"&&Draft==null)Tell("…
    }  // ↳ Ende von FinishBrush

    List<Cell> ProposedLine(Cell here)=>Shapes.Trail(Points(here),Plan=="path"?PathWidth:1);  // ↳ ProposedLine liefert Shapes.Trail(Points(here),Plan=…
    void DrawWork(Cell start,Cell end)  // ↳ Definiert die Aktion DrawWork
    {  // ↳ Beginn von DrawWork
        if(interrupted){  // ↳ Führt den Zweig aus, wenn interrupted
            if(Brush){AbortBrush();return;}  // ↳ Prüft die Bedingung (Brush){AbortBrush();return;}
            else ResetDrawing();  // ↳ Führt den Alternativzweig aus
            Tell("Zeichne innerhalb der Karte und außerhalb der Fenster.");return;  // ↳ Ruft Tell auf
        }  // ↳ Ende von Bedingung interrupted
        if(Brush){FinishBrush(end);return;}  // ↳ Führt den Zweig aus, wenn Brush
        if(LaneTool&&Trace==TraceMode.Curve&&Chord==null&&start!=end){  // ↳ Führt den Zweig aus, wenn LaneTool&&Trace==TraceMode.Curve&&Chord=…
            ResetDrawing();Chord=(start,end);NoteTime=0;return;  // ↳ Ruft ResetDrawing auf
        }  // ↳ Ende von Bedingung LaneTool&&Trace==TraceMode…
        var path=Points(end);  // ↳ Initialisiert path mit Points(end)
        var ends=bendEnds;ResetDrawing();bendEnds=PrecisePath?ends:null;Draft=path;NoteTime=0;UpdateDraft();  // ↳ Überträgt die letzte Mausposition in den abgeschlossenen Entwurf.
    }  // ↳ Ende von DrawWork
    internal void PreviewStroke(Cell? cursor)  // ↳ Definiert die Aktion PreviewStroke
    {  // ↳ Beginn von PreviewStroke
        if(Nodes&&ShapeError!=""){  // ↳ Führt den Zweig aus, wenn Nodes&&ShapeError!=""
            ArcPreview=null;lastStroke=null;BedPreview=null;RoadPreview=[];RoadHint=ShapeError;RoadOK=false;return;  // ↳ Setzt ArcPreview auf null;lastStroke=null;BedPreview=nu…
        }  // ↳ Ende von Bedingung Nodes&&ShapeError!=""
        if(Draft!=null&&Drag==null)cursor=Draft[^1];  // ↳ Setzt cursor auf Draft[^1], falls Draft!=null&&Drag==null
        if(!Drawing||cursor is not Cell here){  // ↳ Führt den Zweig aus, wenn !Drawing||cursor is not Cell here
            ArcPreview=null;lastStroke=null;BedPreview=null;RoadPreview=[];Spared=[];RoadHint="";  // ↳ Setzt ArcPreview auf null;lastStroke=null;BedPreview=nu…
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !Drawing||cursor is not Cell…
        int people=0;  // ↳ Initialisiert people mit 0
        if(LaneTool&&Plan=="fence")  // ↳ Führt den Zweig aus, wenn LaneTool&&Plan=="fence"
            foreach(var a in V.S.People)people=HashCode.Combine(people,a.At,a.Next);  // ↳ Verarbeitet jedes a aus V.S.People
        var key=(here,V.Revision,samples.Count,PathWidth,V.F.Money,V.Player.Jobs.Count+V.Helper.Jobs.Count,PlanTurn,people);  // ↳ Initialisiert key mit (here,V.Revision,samples.Count,PathWidth,V…
        if(key==lastStroke)return;  // ↳ Beendet den Aufruf, falls key==lastStroke
        lastStroke=key;  // ↳ Setzt lastStroke auf key
        if(interrupted){ArcPreview=null;BedPreview=null;RoadPreview=[];Spared=[];RoadHint="Zeichenfläche verlassen. Ziehe die Strecke neu.";RoadOK=false;return;}  // ↳ Prüft die Bedingung (interrupted){ArcPreview=null;BedPreview=null;Ro…
        if(Tool=="mowbrush"){  // ↳ Führt den Zweig aus, wenn Tool=="mowbrush"
            var check=V.InspectMowing(Painted(here),LeaveMargin,out RoadPreview,out Spared);  // ↳ Ermittelt check für PreviewStroke.
            RoadOK=check.Ok;RoadHint=check.Message;  // ↳ Setzt RoadOK auf check.Ok;RoadHint=check.Message;
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung Tool=="mowbrush"
        if(Tool=="hoe"){  // ↳ Führt den Zweig aus, wenn Tool=="hoe"
            var path=Brush?Painted(here):Points(here);  // ↳ Initialisiert path mit je nach Brush entweder Painted(here) oder Points(here)
            BedPreview=PaintBed?V.InspectPaint(path):SingleBed?V.InspectForm(new BedOutline(Layout,path.ToArray(),PlanTurn)):  // ↳ Setzt BedPreview auf PaintBed?V.InspectPaint(path):Sing…
                V.InspectBeds(Shapes.Beds(path,Layout,Aligned,RowGap,BedGap,Across));  // ↳ Ruft V.InspectBeds auf
            ForeignBed=(PaintBed||Layout==PlotStyle.Rectangle)&&BedPreview is {Ready.Count:0,Skipped.Count:>0}&&path.Count>0&&path.TrueForAll(p=>V.Land(p)?.Owner!=0);  // ↳ Prüft die Eingabe nur bei geänderter Vorschau. Schon ein eigener Pinselpunkt bleibt korrigierbar.
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung Tool=="hoe"
        ArcPreview=ArcFor(Points(here));  // ↳ Setzt ArcPreview auf Radial?ArcFor(Points(here)):null;
        RoadPreview=ArcPreview?.Layout().Tiles.Keys.ToList()??ProposedLine(here);  // ↳ Setzt RoadPreview auf ArcPreview?.Layout().Tiles.Keys.To…
        var test=V.CheckLine(Plan,RoadPreview,PlanTurn,Plan=="path"&&Pavers,ArcPreview);  // ↳ Ermittelt test für PreviewStroke.
        RoadOK=test.Ok;  // ↳ Setzt RoadOK auf test.Ok;
        RoadHint=RoadOK&&ArcPreview!=null?$"{ArcPreview.Layout().Length:0.0} m lang · {test.Message}":test.Message;  // ↳ Setzt RoadHint auf RoadOK&&ArcPreview!=null?$"{ArcPre…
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
        if(LaneTool&&Draft!=null){  // ↳ Prüft die Bedingung (LaneTool&&Draft!=null)
            if(PrecisePath&&!ArcFor(Draft)!.Layout().Inside)return null;  // ↳ Prüft die Bedingung (Radial&&!ArcFor(Draft)!.Layout().Inside)return…
            return new(Plan,Draft.ToArray(),(int)Trace,PlanTurn,Plan=="path"?PathWidth:1,Plan=="path"&&Pavers){  // ↳ Liefert new(Plan,Draft.ToArray(),(int)Trace,PlanTurn,Pla…
                Radius=Radial?BendRadius:0,ReverseBend=Radial&&ReverseBend,Ends=PrecisePath?FineEnds:null  // ↳ Speichert beide Endpunkte bei freier Lage.
            };  // ↳ Ende von PreviewStroke
        }  // ↳ Ende von PreviewStroke
        if(!Drawing&&Anchor is Cell at)return new(Plan,[at],Direction:PlanTurn,Modules:Plan is "shed" or "pond"?Bays:1){Cultivar=Plan=="apple"?Sapling:null,Skew=Site.Rotatable(Plan)?Fine:0,Pivot=FreeLocation?Pivot:null,ExtraRows=Plan=="shed"?DepthRows-1:0};  // ↳ Prüft die Bedingung (!Drawing&&Anchor is Cell at)return…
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
        ResetDrawing();PlanTurn=b.Direction;bendEnds=b.Ends;  // ↳ Ruft die genaue Lage der Vorlage auf.
        if(b.Kind=="path"&&b.Style==0)FreeStraight=b.Ends!=null;  // ↳ Bestehende Rastervorlagen behalten Länge und Preis.
        if(b.Beds){Layout=(PlotStyle)b.Style;Aligned=b.Align;RowGap=b.RowGap;BedGap=b.BedGap;Across=b.Across;RaisedBeds=b.Raised;}  // ↳ Führt den Zweig aus, wenn b.Beds
        else{Plan=b.Kind;Sapling=b.Cultivar;Trace=(TraceMode)b.Style;BendRadius=b.Radius>0?b.Radius:6;ReverseBend=b.ReverseBend;Pavers=b.Paved;PathWidth=b.Width;Bays=b.Modules;Fine=b.Skew;Pivot=b.Pivot;DepthRows=1+b.ExtraRows;}  // ↳ Verarbeitet den übrigen Fall.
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
