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
        bool first=Tool=="hoe"&&V.F.Tiles.Count==0&&!V.Player.Jobs.Any(j=>j.Tool=="hoe");  // ↳ Vor dem Auftrag: Noch kein Beet und keines in Arbeit (BP-136.07).
        var trace=FineLawn?Draft:null;  // ↳ Die bestätigte Mähspur bleibt für die Anzeige der Halte erhalten.
        bool ok=Tool=="mowbrush"?Act(FineLawn?V.MowStroke(Draft,LeaveMargin):V.TendSward(Draft,TurfMode)):Tool=="hoe"?Act(V.PrepareBeds(Draft,Layout,Aligned,RowGap,BedGap,Across,RaisedBeds,PlanTurn)):  // ↳ Setzt ok auf Tool=="mowbrush"?Act(V.MowBrush(Dr…
            Act(V.BuildLine(Plan,PrecisePath?[]:Shapes.Trail(Draft,Plan=="path"?PathWidth:1),PlanTurn,Plan=="path"&&Pavers,ArcFor(Draft),MergeOffer),true);  // ↳ Baut die Strecke, mit „Einmünden“ samt ganz belegtem gemeinsamem Feld (BP-015.01).
        if(ok&&trace!=null){if(MowTrace.Owner!=V)MowTrace=(V,[]);MowTrace.Pixels.UnionWith(trace);}  // ↳ Laufende Halte zeigen den Umriss aller beauftragten Spuren statt ganzer Meterquadrate.
        if(ok){ResetDrawing();Eraser=false;}  // ↳ Leert nur den erfolgreich bestätigten Entwurf und beendet das Radieren.
        if(ok&&first)Ui.FirstBedOrdered();  // ↳ Der Lernweg zeigt das erste Beet aus der Nähe.
    }  // ↳ Ende von ConfirmStroke
    internal bool Aligned=true,RaisedBeds;  // ↳ Legt Aligned, RaisedBeds vom Typ bool an
    internal bool LaneTool=>Tool=="build"&&Moving==0&&Plan is "fence" or "path";  // ↳ LaneTool liefert Tool=="build"&&Moving==0&&Plan is "fence"…
    internal bool Radial=>LaneTool&&Plan=="path"&&Trace==TraceMode.Radius;  // ↳ Aktiviert Kreisgeometrie nur für den gewählten Wegmodus.
    internal bool FreeStraight=true;  // ↳ Neue gerade Wege beginnen am tatsächlichen Mauspunkt.
    internal bool MergeOffer;  // ↳ Die aktuelle Wegstrecke trifft einen gezeichneten Weg und lässt sich nur mit „Einmünden“ bauen (BP-015.01).
    internal Cell[] MergeFields=[];  // ↳ Gemeinsame Meterfelder, die „Einmünden“ ganz belegt, für die Markierung in der Vorschau.
    internal bool StraightPath=>LaneTool&&Trace==TraceMode.Straight;  // ↳ Gerade Linien sind für Wege und Zäune verfügbar.
    internal bool PrecisePath=>Radial||LaneTool&&FreeStraight;  // ↳ Das Raster bleibt für jede nicht kreisförmige Strecke wählbar.
    internal void AlignPath(bool freeLine){  // ↳ Wechselt die Ausrichtung ohne Kauf.
        if(FreeStraight==freeLine||!StraightPath&&(Draft!=null||Chord!=null||Drag!=null))return;  // ↳ Verhindert eine Umdeutung gespeicherter Zentimeter als Meter.
        redo=null;ClearPoints();  // ↳ Übernimmt keine Bearbeitungsschritte aus dem anderen Raster.
        FreeStraight=freeLine;NoteTime=0;UpdateDraft();  // ↳ Erhält bei Geraden die frei gesetzten Enden.
    }  // ↳ Ende der Rasterwahl.
    internal int BendRadius=6;  // ↳ Ein neuer Bogen erhält sechs Meter Radius.
    internal bool ReverseBend;  // ↳ Ergänzt ConfirmStroke um internal bool ReverseBend;
    internal CircularWalk? ArcPreview;  // ↳ Verbindet Preisangabe und sichtbare Vorschau mit einem einzigen Bogen.
    PathEnds? bendEnds;  // ↳ Der Entwurf behält beide Mauspunkte bis zum Bau oder Abbruch.
    PathEnds? FineEnds=>Radial&&bendEnds is {Start.X:50,Start.Z:50,End.X:50,End.Z:50}?null:  // ↳ Kreiswege zwischen zwei Feldmitten nutzen das bestehende Speicherformat.
        StraightPath&&FreeStraight?bendEnds??new PathEnds(new(50,50),new(50,50)):bendEnds;  // ↳ Ein übernommener Rasterweg kann auf freie Feldmitten umgestellt werden.
    internal void FlipBend(){  // ↳ Definiert die Aktion FlipBend.
        ReverseBend=!ReverseBend;NoteTime=0;UpdateDraft();  // ↳ Setzt ReverseBend auf !ReverseBend;NoteTime=0;UpdateDraf…
    }  // ↳ Ende von FlipBend
    internal bool Drawing=>LaneTool||Tool is "hoe" or "mowbrush";  // ↳ Drawing liefert LaneTool||Tool is "hoe" or "mowbrush"
    internal bool FineBed=>Tool=="hoe"&&Layout==PlotStyle.FinePaint;  // ↳ Ein feiner Entwurf verwendet durchgehend Zehntelmeter.
    internal bool FineLawn=>Tool=="mowbrush"&&TurfMode=="";  // ↳ Der runde Mähpinsel malt in Zehntelmetern, Abtragen und Ansaat bleiben bei ganzen Metern (BP-046.03).
    internal bool FinePixels=>FineBed||FineLawn;  // ↳ Beide Pinsel lesen den Zeiger auf zehn Zentimeter genau.
    internal int LawnPixels {get;private set;}  // ↳ Zehntelmeter, die der Mähauftrag tatsächlich kürzt; 100 ergeben einen Quadratmeter.
    internal IReadOnlyList<Cell> LawnPreview {get;private set;}=[];  // ↳ Alle Pixel der sichtbaren Mähspur einschließlich bereits kurzer Stellen.
    internal int LawnRevision {get;private set;}  // ↳ Zählt jede neue Mähspur, damit die Umrisslinie nur bei Änderungen neu entsteht.
    void ClearLawn(){if(LawnPreview.Count==0&&LawnPixels==0)return;LawnPreview=[];LawnPixels=0;LawnRevision++;}  // ↳ Leert die Mähspur und zählt weiter, sonst bliebe der alte Umriss nach dem Auftrag stehen.
    internal (Valley? Owner,HashSet<Cell> Pixels) MowTrace=(null,[]);  // ↳ Beauftragte Mähspuren dieses Hofs bis zum letzten Halt, nur zur Anzeige und nicht gespeichert.
    internal bool PaintBed=>Tool=="hoe"&&Layout is PlotStyle.Paint or PlotStyle.FinePaint or PlotStyle.InkBed;  // ↳ Beide Pinsel erlauben getrennte Striche und Korrekturen.
    internal int FineRadius {get;private set;}  // ↳ Radius in Zehntelmetern, unabhängig von der Mähbreite.
    internal Cell? FineHover {get;private set;}  // ↳ Der genaue Zielpunkt innerhalb der normalen Meterzelle.
    internal IReadOnlyList<Cell> FinePreview {get;private set;}=[];  // ↳ Auch zu kleine Inseln bleiben bis zur Korrektur sichtbar.
    Cell? FineGroundCell(Vector2 screen){  // ↳ Ein einziger Bodentreffer bestimmt sowohl das sichtbare Pixel als auch die Meterzelle.
        FineHover=null;  // ↳ Bei einem Fehltreffer kein vorheriges Pixel übernehmen.
        if(World.Ground(screen) is not {} hit)return null;  // ↳ Kein Malen außerhalb des Bodens.
        var pixel=new Cell(Mathf.FloorToInt(hit.X*FieldBrush.FineScale),Mathf.FloorToInt(hit.Z*FieldBrush.FineScale));  // ↳ Auch links und oberhalb der Nullachse abrunden.
        if(!FieldBrush.FineInside(pixel))return null;  // ↳ Respektiert den Kartenrand.
        FineHover=pixel;  // ↳ Der Strich erhält den genauen Rasterpunkt.
        return FieldBrush.Metre(pixel);  // ↳ Die übrige Bedienung behält ihre Weltkoordinaten.
    }  // ↳ Ende der Zielbestimmung.
    internal void StartFineBed(){  // ↳ Eröffnet eine neue Erdfläche aus dem Geländefenster.
        SwitchTool("hoe");  // ↳ Die Erde lässt sich frei malen oder ausdrücklich im Raster anlegen.
    }  // ↳ Ende des Direkteinstiegs.
    internal void SetFineBed(bool value){  // ↳ Verhindert eine Umdeutung von Meterpunkten als kleine Pixel.
        if(!PaintBed||Drag!=null||Draft!=null||(!InkBed&&value==FineBed))return;  // ↳ Einen laufenden Entwurf immer erhalten.
        ResetDrawing();Layout=value?PlotStyle.FinePaint:PlotStyle.Paint;  // ↳ Auch eine alte Rücknahme darf keine Einheiten mischen.
        Eraser=false;FineRadius=0;NoteTime=0;UpdateDraft();  // ↳ Mit der feinsten Spitze anfangen.
    }  // ↳ Ende der Rasterwahl.
    internal void SetFineRadius(int radius){  // ↳ Gilt für den nächsten Zug, auch beim Radieren.
        if(!FineBed||pressWorld)return;  // ↳ Laufende Striche behalten ihre Breite.
        FineRadius=Math.Clamp(radius,0,2);NoteTime=0;UpdateDraft();  // ↳ 10, 30 oder 50 cm.
    }  // ↳ Ende der Breitenwahl.
    internal bool RoundBrush=>Tool=="mowbrush"||PaintBed;  // ↳ Ermittelt RoundBrush für die aktuelle Auswahl.
    internal bool Brush=>RoundBrush||Tool=="hoe"&&Layout==PlotStyle.Marks;  // ↳ Ermittelt Brush für die aktuelle Auswahl.
    internal bool SingleBed=>Tool=="hoe"&&!PaintBed&&BedOutline.Individual(Layout);  // ↳ Ermittelt SingleBed für die aktuelle Auswahl.
    internal int BrushRadius;  // ↳ Speichert die Ausdehnung neben dem mittleren Wiesenmeter.
    internal bool Eraser,LeaveMargin;  // ↳ Merkt Werkzeug und Pflanzenschutz für die nächsten Striche.
    internal string TurfMode="";  // ↳ Leer mäht, "strip" trägt die Grasnarbe ab, ein Mischungsschlüssel sät Rasen (BP-035.05).
    internal void SetTurf(string mode){  // ↳ Wechselt die Arbeit des Wiesenpinsels, der Entwurf bleibt stehen.
        if(pressWorld)return;  // ↳ Ein laufender Strich behält sein Raster.
        bool fine=FineLawn;TurfMode=mode;  // ↳ Merkt das bisherige Raster vor dem Wechsel.
        if(fine!=FineLawn&&Draft!=null){  // ↳ Mähen malt in Zehntelmetern, Abtragen und Ansaat in Metern.
            // Ein Meter gilt beim Wechsel zu Abtragen oder Ansaat als markiert, wenn die Spur mindestens die Hälfte bedeckt.
            Draft=fine?Draft.GroupBy(FieldBrush.Metre).Where(g=>g.Count()>=FieldBrush.MinFinePixels).Select(g=>g.Key).ToList():  // ↳ Rechnet die Mähspur in ganze Meter um.
                Draft.SelectMany(Pixels).ToList();  // ↳ Ein ganzer Meter wird zu seinen 100 Pixeln.
            if(Draft.Count==0)Draft=null;  // ↳ Eine zu schmale Spur ergibt keinen ganzen Meter.
            redo=null;ClearPoints();  // ↳ Rücknahmen in der anderen Einheit gelten nicht mehr.
        }  // ↳ Ende der Umrechnung.
        if(mode!="")LeaveMargin=false;NoteTime=0;lastStroke=null;UpdateDraft();  // ↳ Der Blühsaum gilt nur beim Mähen, die Vorschau rechnet neu.
    }  // ↳ Ende von SetTurf
    static IEnumerable<Cell> Pixels(Cell metre){  // ↳ Alle 100 Zehntelmeter eines Wiesenmeters.
        for(int z=0;z<FieldBrush.FineScale;z++)for(int x=0;x<FieldBrush.FineScale;x++)  // ↳ Zeilenweise innerhalb des Meters.
            yield return new(metre.X*FieldBrush.FineScale+x,metre.Z*FieldBrush.FineScale+z);  // ↳ Gleiche Zuordnung wie FieldBrush.Metre.
    }  // ↳ Ende der Pixelliste.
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
        samples.Clear();freshPaint.Clear();ClearInk();UpdateDraft();  // ↳ Ruft samples.Clear auf.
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
        siteDrag=null;  // ↳ Beim Laden oder Werkzeugwechsel gehört kein Griff mehr zum neuen Entwurf.
        ClearInk();InkCursor=null;ResetLanes();  // ↳ Ein neuer Entwurf übernimmt keine Zeigerpunkte.
        ForeignBed=false;FineHover=null;FinePreview=[];earthTrail=null;  // ↳ Bei einem Werkzeugwechsel bleiben keine Restpunkte zurück.
        ClearPoints();ErasePhase=ShiftPhase=false;Draft=null;redo=null;Anchor=null;  // ↳ Ruft ClearPoints auf
        interrupted=eraseStroke=false;freshPaint.Clear();samples.Clear();Chord=null;Drag=null;pressWorld=false;  // ↳ Setzt interrupted auf eraseStroke=false;freshPaint.Clear…
        ArcPreview=null;bendEnds=null;lastStroke=null;BedPreview=null;RoadPreview=[];Spared=[];RoadHint="";MergeOffer=false;MergeFields=[];  // ↳ Ein neuer Zug übernimmt weder Koordinaten noch das Angebot zum Einmünden seines Vorgängers.
        ClearLawn();  // ↳ Auch die runde Mähspur beginnt leer.
    }  // ↳ Ende von ResetDrawing
    bool CancelDrawing()  // ↳ Definiert CancelDrawing mit Rückgabetyp bool
    {  // ↳ Beginn von CancelDrawing
        if(Brush&&pressWorld){AbortBrush();return true;}  // ↳ Nur die laufende Spur verwerfen.
        if(Tool=="terrain"&&pressWorld){EndEarthStroke();return true;}  // ↳ Die vorherige Auswahl bleibt bestehen.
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
    Cell[]? earthTrail;  // ↳ Identische Entwürfe müssen die Höhenberechnung nicht bei jedem Bild wiederholen.
    internal Cell[] EarthSamples(Cell start,Cell end){  // ↳ Verbindet auch schnell gesetzte Punkte ohne Diagonallücken.
        if(!pressWorld||samples.Count==0)return FieldBrush.Sweep(start,end).ToArray();  // ↳ Abdruck oder direkter Aufruf ohne laufende Geste.
        if(earthTrail!=null&&samples[^1]==end)return earthTrail;  // ↳ Unveränderter Zug.
        var path=new List<Cell>{start};  // ↳ Der Anfang bestimmt das Niveau beim Einebnen.
        foreach(var p in samples.Append(end)){  // ↳ Einschließlich Loslassen ohne letztes Bewegungsereignis.
            if(path[^1]==p)continue;  // ↳ Keine doppelten Stützpunkte.
            foreach(var q in FieldBrush.Sweep(path[^1],p).Skip(1)){  // ↳ Der erste Punkt steht bereits in der Spur.
                path.Add(q);  // ↳ Rückwege dürfen die Richtung ändern.
                if(path.Count>EarthPlan.MaxStroke)return path.ToArray();  // ↳ Die Fachprüfung lehnt Überlänge vollständig ab.
            }  // ↳ Ende des Teilstücks.
        }  // ↳ Ende der Stützpunkte.
        return earthTrail=path.ToArray();  // ↳ Die Vorschau und der Auftrag teilen dieselbe Spur.
    }  // ↳ Ende der Erdspur.
    void EndEarthStroke(){  // ↳ Trennt die vorläufige Spur vom zuletzt bestätigten Entwurf.
        samples.Clear();earthTrail=null;Drag=null;pressWorld=interrupted=false;UpdateEarth(Selection);  // ↳ Kein Auftrag bei Abbruch.
    }  // ↳ Ende der Geländeauswahl.
    IEnumerable<Cell> Stamp(Cell centre)=>FineBed?FieldBrush.FineDisc(centre,FineRadius):FineLawn?FieldBrush.LawnTrail(centre,centre,BrushRadius):FieldBrush.Disc(centre,BrushRadius);  // ↳ Vorschau und Markierung nutzen dieselbe Spitze, beim Mähen einen echten Kreis.
    void Sample(Cell? p,bool blocked){  // ↳ Ausschließlich echte Eingabeereignisse ändern den Strich.
        if(!pressWorld)return;
        if(PrecisePath){TrackLane(blocked);return;}  // ↳ Die Strecke behält ihre genaue Lage und alle Zwischenpunkte.
        if(InkBed){TrackInk(blocked);return;}  // ↳ Die freie Spitze folgt der Hand im Weltmaßstab.
        if(Tool=="terrain"&&EarthRadius>0){  // ↳ Der Geländepinsel folgt der Maus, das Rechteck bleibt unverändert.
            if(blocked||p==null){interrupted=true;return;}  // ↳ Niemals verdeckte Höhenänderungen beauftragen.
            if(samples.Count<=EarthPlan.MaxStroke&&(samples.Count==0||samples[^1]!=p.Value)){samples.Add(p.Value);earthTrail=null;}  // ↳ Begrenzt auch lange Rückwege.
            return;  // ↳ Höhen und Beeterde bleiben getrennt.
        }  // ↳ Ende des Geländepinsels.
        if((!Drawing&&Tool!="zones")||!free)return;  // ↳ Freie Formen zeichnen, feste Formen nur aufziehen.
        if(FinePixels)p=FineHover;  // ↳ Schon Bewegungen innerhalb eines Meters zählen.
        if(p==null||blocked){interrupted=true;return;}  // ↳ Keine Eingabe unter einer Karte.
        bool resume=RoundBrush&&interrupted;  // ↳ Bei der Rückkehr auf die Wiese einen eigenen Abschnitt beginnen.
        if(resume){interrupted=false;lastStroke=null;}  // ↳ Die sichtbaren Abschnitte bleiben zusammen rückgängig zu machen.
        if(!resume&&samples.Count!=0&&samples[^1]==p.Value)return;  // ↳ Das gleiche Pixel nur einmal verarbeiten.
        if(RoundBrush){  // ↳ Beet- und Mähspuren schließen Lücken bei schneller Bewegung.
            if(samples.Count==0)freshPaint.Clear();  // ↳ Ein neuer Strich beginnt unabhängig vom vorigen.
            var start=resume||samples.Count==0?p.Value:samples[^1];  // ↳ Fenster und Kartenränder nicht überbrücken.
            if(FineLawn)freshPaint.UnionWith(FieldBrush.LawnTrail(start,p.Value,BrushRadius));  // ↳ Der Kreis gleitet ohne Rasterstufen von Punkt zu Punkt.
            else foreach(var centre in FineBed?FieldBrush.FineSweep(start,p.Value):FieldBrush.Sweep(start,p.Value))  // ↳ Jeder Schritt liegt im gewählten Raster.
                freshPaint.UnionWith(Stamp(centre));  // ↳ Übermalte Pixel zählen nur einmal.
        }  // ↳ Ende des Pinselabdrucks.
        samples.Add(p.Value);  // ↳ Merkt den letzten echten Eingabepunkt.
    }  // ↳ Ende der Eingabe.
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
            // Das Zeichnen erfolgt in Sample. Eine Kamerabewegung ohne Mausereignis malt keine zusätzlichen Punkte.
            IEnumerable<Cell> paint=Drag==null?Stamp(here):freshPaint;  // ↳ Nach dem Ansetzen zählt nur die tatsächlich gezogene Spur.
            var marked=Draft??[];  // ↳ Ermittelt marked für Painted.
            if(Removing)return marked.Except(paint).ToList();  // ↳ Prüft die Bedingung (Removing)return marked.Except(paint).ToList();
            if(FineLawn){  // ↳ Die runde Mähspur bleibt auf der eigenen freien Wiese.
                Dictionary<Cell,bool> meadow=[];  // ↳ Prüft jeden Meter nur einmal statt jedes seiner 100 Pixel.
                paint=paint.Where(c=>{var m=FieldBrush.Metre(c);if(!meadow.TryGetValue(m,out bool ok))meadow[m]=ok=V.MeadowAllowed(m);return ok;});  // ↳ Kurzes Gras bleibt Teil der Spur, gemäht wird nur hohes (Kern zählt nach).
            }  // ↳ Ende der Mähspur.
            else if(Tool=="mowbrush")paint=paint.Where(c=>V.MeadowAllowed(c)&&(TurfMode!=""||V.FloraAt(c).Cuttable));  // ↳ Abtragen und Ansaat nehmen jede freie Wiese, auch kahle Erde.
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
        if(FineBed&&next.Count>FieldBrush.FineLimit){AbortBrush();Tell("Höchstens 4.096 Pixel pro Entwurf. Der letzte Strich wurde verworfen.");return;}  // ↳ Den bisherigen Entwurf behalten.
        if(FineLawn&&next.Count>FieldBrush.LawnLimit){AbortBrush();Tell("Höchstens 1.024 m² pro Mähentwurf. Der letzte Strich wurde verworfen.");return;}  // ↳ Dieselbe Grenze wie im Kern, der bisherige Entwurf bleibt.
        bool unchanged=next.SequenceEqual(Draft??[]);  // ↳ Keine leere Änderung in die Rücknahme übernehmen.
        bool clearing=eraseStroke;  // ↳ Setzt clearing auf eraseStroke;
        pressWorld=false;Drag=null;samples.Clear();eraseStroke=false;interrupted=false;  // ↳ Setzt pressWorld auf false
        Draft=next.Count==0?null:next;  // ↳ Setzt Draft auf je nach next.Count==0 entweder null oder next
        freshPaint.Clear();RecordPoints(old);NoteTime=0;UpdateDraft();  // ↳ Ruft freshPaint.Clear auf.
        if(unchanged&&RoundBrush&&clearing)Tell("Der Radierer entfernt nur eigene Markierungen.");  // ↳ Erklärt einen Zug ohne Treffer.
        else if(unchanged&&Tool=="mowbrush"&&Draft==null)Tell(TurfMode==""?"Wähle hohes Gras auf einer freien Fläche deines Hofs.":"Wähle eine freie Wiesenfläche deines Hofs.");  // ↳ Prüft die Bedingung (unchanged&&Tool=="mowbrush"&&Draft==null)Tell("…
    }  // ↳ Ende von FinishBrush

    List<Cell> ProposedLine(Cell here)=>Shapes.Trail(Points(here),Plan=="path"?PathWidth:1);  // ↳ ProposedLine liefert Shapes.Trail(Points(here),Plan=…
    void DrawWork(Cell start,Cell end)  // ↳ Definiert die Aktion DrawWork
    {  // ↳ Beginn von DrawWork
        if(interrupted){  // ↳ Führt den Zweig aus, wenn interrupted
            if(Brush){AbortBrush();return;}  // ↳ Prüft die Bedingung (Brush){AbortBrush();return;}
            else ResetDrawing();  // ↳ Führt den Alternativzweig aus
            Tell("Zeichne innerhalb der Karte und außerhalb der Fenster.");return;  // ↳ Ruft Tell auf
        }  // ↳ Ende von Bedingung interrupted
        if(InkBed){FinishInk();return;}  // ↳ Den letzten Punkt und die angezeigte Form gemeinsam übernehmen.
        if(Brush){FinishBrush(end);return;}  // ↳ Führt den Zweig aus, wenn Brush
        if(LaneTool&&FinishLane(start,end))return;  // ↳ Schließt den freien Verlauf vor einer möglichen Rasterberechnung ab.
        if(LaneTool&&Trace==TraceMode.Curve&&Chord==null&&start!=end){  // ↳ Führt den Zweig aus, wenn LaneTool&&Trace==TraceMode.Curve&&Chord=…
            ResetDrawing();Chord=(start,end);NoteTime=0;return;  // ↳ Ruft ResetDrawing auf
        }  // ↳ Ende von Bedingung LaneTool&&Trace==TraceMode…
        var path=Points(end);  // ↳ Initialisiert path mit Points(end)
        var ends=bendEnds;ResetDrawing();bendEnds=PrecisePath?ends:null;Draft=path;NoteTime=0;UpdateDraft();  // ↳ Überträgt die letzte Mausposition in den abgeschlossenen Entwurf.
    }  // ↳ Ende von DrawWork
    internal void PreviewStroke(Cell? cursor)  // ↳ Definiert die Aktion PreviewStroke
    {  // ↳ Beginn von PreviewStroke
        if(Nodes&&ShapeError!=""){  // ↳ Führt den Zweig aus, wenn Nodes&&ShapeError!=""
            ArcPreview=null;lastStroke=null;BedPreview=null;RoadPreview=[];RoadHint=ShapeError;RoadOK=false;MergeOffer=false;MergeFields=[];return;  // ↳ Setzt ArcPreview auf null;lastStroke=null;BedPreview=nu…
        }  // ↳ Ende von Bedingung Nodes&&ShapeError!=""
        if(InkBed){PreviewInk();return;}  // ↳ Die Vorschau misst genau den später gespeicherten Umriss.
        if(FineBed&&Draft==null&&Drag==null){  // ↳ Vor dem ersten Strich nur die Spitze zeigen, keine gesperrte Scheinfläche.
            FinePreview=[];BedPreview=null;lastStroke=null;ForeignBed=false;return;  // ↳ Die Mindestgröße erst ab dem ersten gemalten Pixel prüfen.
        }  // ↳ Ende der freien Zielsuche.
        if(Draft!=null&&Drag==null)cursor=Draft[^1];  // ↳ Nach dem Absetzen bleibt die gezeichnete Fläche sichtbar.
        if(RoundBrush&&Drag!=null&&samples.Count>0)cursor=samples[^1];  // ↳ Auch ohne schwebenden Mauszeiger die letzte echte Eingabe zeigen.
        if(!Drawing||cursor is not Cell here){  // ↳ Beim Verlassen auch den Vorschauvergleich zurücksetzen.
            FinePreview=[];ClearLawn();  // ↳ Entfernt nur die vorläufige Anzeige.
            ArcPreview=null;lastStroke=null;BedPreview=null;RoadPreview=[];Spared=[];RoadHint="";MergeOffer=false;MergeFields=[];  // ↳ Ohne Strecke gibt es auch kein Angebot zum Einmünden, eine fertige Strecke kommt mit ihrem letzten Punkt nicht hierher.
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !Drawing||cursor is not Cell…
        int people=0;  // ↳ Initialisiert people mit 0
        if(LaneTool&&Plan=="fence")  // ↳ Führt den Zweig aus, wenn LaneTool&&Plan=="fence"
            foreach(var a in V.S.People)people=HashCode.Combine(people,a.At,a.Next);  // ↳ Verarbeitet jedes a aus V.S.People
        var cursorKey=PrecisePath&&Draft==null?InkCursor??here:FineLawn&&Draft==null&&Drag==null?FineHover??here:here;  // ↳ Prüft die Vorschau bereits bei Bewegung innerhalb einer Meterzelle erneut.
        var key=(cursorKey,V.Revision,samples.Count,PathWidth,V.F.Money,V.Player.Jobs.Count+V.Helper.Jobs.Count,PlanTurn,people);  // ↳ Initialisiert key mit (here,V.Revision,samples.Count,PathWidth,V…
        if(key==lastStroke)return;  // ↳ Beendet den Aufruf, falls key==lastStroke
        lastStroke=key;  // ↳ Setzt lastStroke auf key
        MergeOffer=false;MergeFields=[];  // ↳ Angebot und Markierung gelten nur für die eben geprüfte Strecke, eine unveränderte Strecke behält beide.
        if(interrupted&&!RoundBrush){ArcPreview=null;BedPreview=null;RoadPreview=[];Spared=[];RoadHint="Zeichenfläche verlassen. Ziehe die Strecke neu.";RoadOK=false;return;}  // ↳ Nur zusammenhängende Linien erfordern einen Neustart.
        if(Tool=="mowbrush"){  // ↳ Führt den Zweig aus, wenn Tool=="mowbrush"
            if(FineLawn){  // ↳ Die runde Spur misst Zehntelmeter statt Meterfelder (BP-046.03).
                var trace=Drag==null&&Draft==null?(FineHover is Cell tip?Stamp(tip).ToList():[]):Painted(here);  // ↳ Vor dem Ansetzen zeigt die Vorschau genau den Kreis unter dem Zeiger.
                var lawn=V.InspectStroke(trace,LeaveMargin,out RoadPreview,out Spared,out int covered);  // ↳ Dieselbe Prüfung wie beim Auftrag.
                LawnPreview=trace;LawnPixels=covered;LawnRevision++;  // ↳ Die Fläche folgt Pixel für Pixel der Spur.
                RoadOK=lawn.Ok;RoadHint=lawn.Message;  // ↳ Fläche und Halte oder der Sperrgrund.
                return;  // ↳ Beendet die Vorschau der Mähspur.
            }  // ↳ Ende der runden Mähspur.
            ClearLawn();  // ↳ Abtragen und Ansaat zeigen ganze Meter.
            var check=TurfMode==""?V.InspectMowing(Painted(here),LeaveMargin,out RoadPreview,out Spared):V.InspectSward(Painted(here),TurfMode,out RoadPreview);  // ↳ Dieselbe Spur prüft Mähen, Abtragen oder Ansaat.
            if(TurfMode!="")Spared=[];  // ↳ Abtragen und Ansaat kennen keinen Blühsaum.
            RoadOK=check.Ok;RoadHint=check.Message;  // ↳ Setzt RoadOK auf check.Ok;RoadHint=check.Message;
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung Tool=="mowbrush"
        if(Tool=="hoe"){  // ↳ Führt den Zweig aus, wenn Tool=="hoe"
            var path=Brush?Painted(here):Points(here);  // ↳ Initialisiert path mit je nach Brush entweder Painted(here) oder Points(here)
            FinePreview=FineBed?path:[];  // ↳ Auch ein einzelnes Pixel ist für die Vorschau relevant.
            BedPreview=FineBed?V.InspectFinePaint(path):PaintBed?V.InspectPaint(path):SingleBed?V.InspectForm(new BedOutline(Layout,path.ToArray(),PlanTurn)):  // ↳ Vor der Freigabe gelten dieselben Fachregeln wie bei der Buchung.
                V.InspectBeds(Shapes.Beds(path,Layout,Aligned,RowGap,BedGap,Across));  // ↳ Ruft V.InspectBeds auf
            ForeignBed=(PaintBed||Layout==PlotStyle.Rectangle)&&BedPreview is {Ready.Count:0,Skipped.Count:>0}&&path.Count>0&&path.TrueForAll(p=>V.Land(FineBed?FieldBrush.Metre(p):p)?.Owner!=0);  // ↳ Eigentum bleibt an ganze Bodenmeter gebunden.
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung Tool=="hoe"
        ArcPreview=ArcFor(LanePoints?LaneDraft(here):Points(here));  // ↳ Liest freie Spuren in Zentimetern und ältere Entwürfe im Raster.
        RoadPreview=ArcPreview==null?ProposedLine(here):Plan=="fence"?FenceTrace.For(ArcPreview).Cells.ToList():ArcPreview.Layout().Tiles.Keys.ToList();  // ↳ Zeigt dieselben belegten Abschnitte wie der Auftrag.
        var test=V.CheckLine(Plan,RoadPreview,PlanTurn,Plan=="path"&&Pavers,ArcPreview);  // ↳ Ermittelt test für PreviewStroke.
        if(!test.Ok&&Plan=="path"&&V.CheckMerge(Plan,RoadPreview,PlanTurn,Pavers,ArcPreview,out var whole) is {Ok:true} joint){test=joint;MergeOffer=true;MergeFields=whole;}  // ↳ Trifft die Strecke einen gezeichneten Weg, bietet die Bauleiste „Einmünden“ an, nennt neue Fläche und Mehrkosten und markiert die gemeinsamen Felder.
        RoadOK=test.Ok;  // ↳ Setzt RoadOK auf test.Ok;
        RoadHint=RoadOK&&ArcPreview!=null?$"{ArcPreview.Layout().Length:0.##} m lang · {test.Message}":test.Message;  // ↳ Setzt RoadHint auf RoadOK&&ArcPreview!=null?$"{ArcPre…
    }  // ↳ Ende von PreviewStroke
}  // ↳ Ende von Main

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal int PhaseIndex;  // ↳ Legt PhaseIndex vom Typ int an
    internal bool ErasePhase,ShiftPhase;  // ↳ Legt ErasePhase, ShiftPhase vom Typ bool an
    internal bool CanPlan=>Moving==0&&Plan!="pot"&&!ChairFinish.Linked(Plan)&&(Panel=="garden"||Panel=="build");  // ↳ Ein vorhandener Schirm ist ebenso wie der Stuhl keine vervielfältigbare Bauvorlage.
    internal Blueprint? ActivePhase(){  // ↳ Definiert ActivePhase mit Rückgabetyp Blueprint?
        if(!CanPlan||ShapeError!="")return null;  // ↳ Liefert null, falls !CanPlan||ShapeError!=""
        if(Tool=="hoe"&&Draft!=null)return new("bed",Draft.ToArray(),(int)Layout,Direction:PlanTurn,Align:Aligned,RowGap:RowGap,BedGap:BedGap,Across:Across){Raised=RaisedBeds};  // ↳ Liefert eine neue Instanz mit ("bed",Draft.ToArray(),(int)Layout…, falls Tool=="hoe"&&Draft!=null
        if(LaneTool&&Draft!=null){  // ↳ Merkt ausschließlich den aktuellen Entwurf vor.
            var arc=ArcFor(Draft);  // ↳ Übernimmt die bereits sichtbare Geometrie.
            if(arc!=null&&(arc.Problem!=""||!arc.Layout().Inside))return null;  // ↳ Lässt ungültige Spuren zur Korrektur offen.
            return new(Plan,arc==null?Draft.ToArray():[arc.Start,arc.End],(int)Trace,PlanTurn,LaneWidth,Plan=="path"&&Pavers){  // ↳ Speichert bei freien Linien nur zwei Ankerzellen.
                Radius=Radial?BendRadius:0,ReverseBend=Radial&&ReverseBend,Ends=arc?.Ends,Bend=arc?.Bend,Ink=arc?.Ink  // ↳ Hält die präzisen Steuerpunkte unabhängig vom Raster fest.
            };  // ↳ Ende der Streckenvorlage.
        }  // ↳ Ende der vorgemerkten Linie.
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
        if(b.Lane&&b.Style!=Blueprint.CircleStyle)FreeStraight=b.Ends!=null;  // ↳ Ältere Kurven und Punktfolgen öffnen sich im gespeicherten Raster.
        if(b.Beds){Layout=(PlotStyle)b.Style;Aligned=b.Align;RowGap=b.RowGap;BedGap=b.BedGap;Across=b.Across;RaisedBeds=b.Raised;}  // ↳ Führt den Zweig aus, wenn b.Beds
        else{Plan=b.Kind;Sapling=b.Cultivar;Trace=(TraceMode)b.Style;BendRadius=b.Radius>0?b.Radius:6;ReverseBend=b.ReverseBend;Pavers=b.Paved;PathWidth=b.Width;Bays=b.Modules;Fine=b.Skew;Pivot=b.Pivot;DepthRows=1+b.ExtraRows;}  // ↳ Verarbeitet den übrigen Fall.
        if(b.Beds||b.Lane){  // ↳ Führt den Zweig aus, wenn b.Beds||b.Lane
            Draft=b.Points.ToList();  // ↳ Setzt Draft auf eine Liste aus b.Points
            if(b.Ink is {} ink)Draft=ink.Points.ToList();  // ↳ Öffnet die gesamte Spur ohne erneute Glättung.
            if(b.Bend is {} bend&&b.Ends is {} ends)Draft=[Cm(b.Points[0],ends.Start),Cm(bend.Cell,bend.Point),Cm(b.Points[1],ends.End)];  // ↳ Stellt die freie Kurve einschließlich Kontrollpunkt wieder her.
            if(b.Beds&&Layout==PlotStyle.Stroke){  // ↳ Führt den Zweig aus, wenn b.Beds&&Layout==PlotStyle.Stroke
                Draft=Shapes.Beds(Draft,Layout,Aligned,RowGap,BedGap,Across);  // ↳ Setzt Draft auf Shapes.Beds(Draft,Layout,Aligned,RowGap…
                Layout=PlotStyle.Marks;  // ↳ Setzt Layout auf PlotStyle.Marks
            }  // ↳ Ende von Bedingung b.Beds&&Layout==PlotStyle.Stroke
            UpdateDraft();  // ↳ Ruft UpdateDraft auf
        }  // ↳ Ende von Bedingung b.Beds||b.Lane
        else Anchor=b.Anchor;  // ↳ Bauvorlagen verwenden Meterkoordinaten.
        if(focus){  // ↳ Führt den Zweig aus, wenn focus
            var positions=LanePoints&&Draft!=null?Draft.Select(c=>Exact(c).Cell).ToArray():  // ↳ Erfasst beim Fokussieren auch seitliche Kurven und Zwischenpunkte.
                InkBed?b.Points.Where(p=>p!=FieldBrush.Break).Select(p=>FinePoint.Split(p.X,p.Z).Cell).ToArray():  // ↳ Trennzeichen zählen nicht zur Kameraausrichtung.
                FineBed?b.Points.Select(FieldBrush.Metre).ToArray():b.Points;  // ↳ Kamera und Hof verwenden Weltmeter.
            float left=positions.Min(p=>p.X),right=positions.Max(p=>p.X);  // ↳ Horizontale Ausdehnung.
            float top=positions.Min(p=>p.Z),bottom=positions.Max(p=>p.Z);  // ↳ Vertikale Ausdehnung.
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
