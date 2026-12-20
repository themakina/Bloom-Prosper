using Godot;  // ↳ Importiert Godot
using System.Globalization;  // ↳ Importiert System.Globalization
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal bool Nodes=>Tool=="hoe"?Layout is PlotStyle.Corners or PlotStyle.Polygon:LaneTool&&Trace==TraceMode.Polyline;  // ↳ Nodes liefert je nach Tool=="hoe" entweder Layout is… oder LaneTool&&Trace=…
    internal int SelectedPoint=-1;  // ↳ Initialisiert SelectedPoint mit -1
    readonly record struct PointEdit(Cell[] Cells,int Selected);  // ↳ Definiert den Datensatz PointEdit
    readonly List<PointEdit> undoPoints=[],redoPoints=[];  // ↳ Legt undoPoints, redoPoints vom Typ List<PointEdit> an
    internal bool HasUndo=>undoPoints.Count>0;  // ↳ HasUndo liefert undoPoints.Count>0
    internal bool HasRedo=>redoPoints.Count>0;  // ↳ HasRedo liefert redoPoints.Count>0
    PointEdit? grab;  // ↳ Legt grab vom Typ PointEdit? an
    Vector2 grabAt;  // ↳ Legt grabAt vom Typ Vector2 an
    Cell startCell;  // ↳ Legt startCell vom Typ Cell an
    string? shapeError;  // ↳ Legt shapeError vom Typ string? an
    internal string ShapeError=>!Nodes?"":LanePoints?(Draft is {Count:>=2}?"":"Setze mindestens zwei Punkte."):  // ↳ Die freie Linienprüfung erfolgt an den vollständigen Zentimeterpunkten.
        shapeError??=PlotContour.Problem(Draft??[],Tool=="hoe");  // ↳ Verwendet die bisherige Prüfung für Beete und Rasterlinien.
    PointEdit Snapshot()=>new(Draft?.ToArray()??[],SelectedPoint);  // ↳ Snapshot liefert eine neue Instanz mit (Draft?.ToArray()??[],SelectedPoint)
    void ClearPoints(){  // ↳ Definiert die Aktion ClearPoints
        grab=null;undoPoints.Clear();redoPoints.Clear();SelectedPoint=-1;shapeError=null;  // ↳ Setzt grab auf null
    }  // ↳ Ende von ClearPoints
    void RestorePoints(PointEdit edit){  // ↳ Definiert die Aktion RestorePoints
        Draft=edit.Cells.Length==0?null:edit.Cells.ToList();  // ↳ Setzt Draft auf je nach edit.Cells.Length==0 entweder null oder edit.Cells.ToList…
        SelectedPoint=edit.Selected;ShiftPhase=ErasePhase=false;redo=null;NoteTime=0;UpdateDraft();  // ↳ Setzt SelectedPoint auf edit.Selected
    }  // ↳ Ende von RestorePoints
    static void PushPoint(List<PointEdit> history,PointEdit edit){  // ↳ Definiert die Aktion PushPoint
        if(history.Count>=64)history.RemoveAt(0);  // ↳ Ruft history.RemoveAt mit 0 auf, falls history.Count>=64
        history.Add(edit);  // ↳ Ergänzt edit in history
    }  // ↳ Ende von PushPoint
    void RecordPoints(PointEdit old){  // ↳ Definiert die Aktion RecordPoints
        if(old.Cells.SequenceEqual(Draft??[]))return;  // ↳ Beendet den Aufruf, falls old.Cells.SequenceEqual(Draft??[])
        PushPoint(undoPoints,old);redoPoints.Clear();redo=null;  // ↳ Ruft PushPoint auf
    }  // ↳ Ende von RecordPoints
    internal void StepPoint(bool forward){  // ↳ Definiert die Aktion StepPoint
        var from=forward?redoPoints:undoPoints;  // ↳ Initialisiert from mit je nach forward entweder redoPoints oder undoPoints
        if(!(Nodes||Brush)||from.Count==0)return;  // ↳ Beendet den Aufruf, falls !(Nodes||Brush)||from.Count==0
        PushPoint(forward?undoPoints:redoPoints,Snapshot());  // ↳ Ruft PushPoint auf
        var state=from[^1];from.RemoveAt(from.Count-1);RestorePoints(state);  // ↳ Initialisiert state mit from[^1]
    }  // ↳ Ende von StepPoint
    internal void RemovePoint(){  // ↳ Definiert die Aktion RemovePoint
        if(!Nodes||Draft==null||SelectedPoint<0||SelectedPoint>=Draft.Count)return;  // ↳ Beendet den Aufruf, falls !Nodes||Draft==null||SelectedPoint<0||Se…
        var old=Snapshot();  // ↳ Initialisiert old mit Snapshot()
        Draft.RemoveAt(SelectedPoint);SelectedPoint=Math.Min(SelectedPoint,Draft.Count-1);  // ↳ Ruft Draft.RemoveAt mit SelectedPoint auf
        if(Draft.Count==0)Draft=null;  // ↳ Setzt Draft auf null, falls Draft.Count==0
        RecordPoints(old);ShiftPhase=false;UpdateDraft();  // ↳ Ruft RecordPoints mit old auf
    }  // ↳ Ende von RemovePoint

    // Beds have corner coordinates. Lanes run through the centre of each cell.
    Vector2? PointScreen(Cell c){  // ↳ Definiert PointScreen mit Rückgabetyp Vector2?
        float offset=Tool=="hoe"?0:.5f;  // ↳ Initialisiert offset mit je nach Tool=="hoe" entweder 0 oder .5f
        var a=World.OnGround(LanePoints?new(c.X/100f,0,c.Z/100f):new(c.X+offset,0,c.Z+offset));  // ↳ Initialisiert a mit World.OnGround(new(c.X+offset,0,c.Z+offset…
        return World.Eye.IsPositionBehind(a)?null:World.Eye.UnprojectPosition(a);  // ↳ Liefert je nach World.Eye.IsPositionBehin… entweder null oder World.Eye…
    }  // ↳ Ende von PointScreen
    Cell? PointCell(Vector2 screen){  // ↳ Definiert PointCell mit Rückgabetyp Cell?
        if(LanePoints)return FineGround(screen) is {} q?Cm(q.Cell,q.Point):null;  // ↳ Ermöglicht freie Punkte innerhalb derselben Meterzelle.
        if(Tool!="hoe")return ToCell(screen);  // ↳ Liefert ToCell(screen), falls Tool!="hoe"
        if(World.Ground(screen) is not {} p)return null;  // ↳ Liefert null, falls World.Ground(screen) is not {} p
        Cell cell=new(Mathf.RoundToInt(p.X),Mathf.RoundToInt(p.Z));  // ↳ Initialisiert cell mit eine neue Instanz mit (Mathf.RoundToInt(p.X),Mathf.RoundToInt(p…
        return cell.Inside?cell:null;  // ↳ Liefert je nach cell.Inside entweder cell oder null
    }  // ↳ Ende von PointCell
    internal IEnumerable<(int Index,Vector2 Screen,Cell At)> Handles(bool insert){  // ↳ Definiert Handles mit Rückgabetyp IEnumerable<(int Index,Vector2 Screen,Cell…
        if(Draft==null)yield break;  // ↳ Beendet die Folge, falls Draft==null
        for(int i=0;i<Draft.Count;i++){  // ↳ Wiederholt den Schritt, solange i<Draft.Count
            var a=Draft[i];  // ↳ Initialisiert a mit Draft[i]
            if(PointScreen(a) is not {} p)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls PointScreen(a) is not {} p
            if(!insert){yield return (i,p,a);continue;}  // ↳ Führt den Zweig aus, wenn !insert
            if(i==Draft.Count-1&&(Tool!="hoe"||Draft.Count<3))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i==Draft.Count-1&&(Tool!="hoe"||Draft…
            var b=Draft[(i+1)%Draft.Count];  // ↳ Initialisiert b mit Draft[(i+1)%Draft.Count]
            if(PointScreen(b) is not {} q)continue;  // ↳ Beide Enden müssen für die Abstandsprüfung sichtbar sein.
            Cell mid;  // ↳ Zeichnen und Anklicken verwenden dieselbe Einfügestelle.
            if(LanePoints){  // ↳ Eine freie Linie braucht keinen exakt auf der Kante liegenden Rasterpunkt.
                mid=new((int)Math.Round((a.X+b.X)/2d),(int)Math.Round((a.Z+b.Z)/2d));  // ↳ Rundet die Mitte unabhängig von der Zeichenrichtung auf ganze Zentimeter.
            }else{  // ↳ Im Meterraster bleibt der bisherige Kantenverlauf exakt erhalten.
                int dx=b.X-a.X,dz=b.Z-a.Z,g=Math.Abs(dx),t=Math.Abs(dz);  // ↳ Bestimmt die Verschiebung zwischen den Rasterpunkten.
                while(t>0)(g,t)=(t,g%t);  // ↳ Der größte gemeinsame Teiler zählt die möglichen Teilstrecken.
                if(g<2)continue;  // ↳ Zwischen den Enden liegt kein weiterer Rasterpunkt.
                mid=a.Offset(dx/g*(g/2),dz/g*(g/2));  // ↳ Wählt einen Rasterpunkt nahe der Mitte.
            }  // ↳ Ende der Wahl des Zwischenpunkts.
            if(PointScreen(mid) is {} m&&Math.Min(m.DistanceTo(p),m.DistanceTo(q))>25)yield return (i+1,m,mid);  // ↳ Gibt (i+1,m,mid) als nächsten Wert aus, falls PointScreen(mid) is {} m&&Math.Min(m…
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Handles
    void BeginPoint(Vector2 p){  // ↳ Definiert die Aktion BeginPoint
        if(PointCell(p) is not {} cell)return;  // ↳ Beendet den Aufruf, falls PointCell(p) is not {} cell
        float range=13;  // ↳ Initialisiert range mit 13
        bool insert=true;  // ↳ Initialisiert insert mit true
        int index=Draft?.Count??0;  // ↳ Initialisiert index mit Draft?.Count oder ersatzweise 0
        foreach(bool plus in new[]{false,true}){  // ↳ Verarbeitet jedes plus aus new[]{false,true}
            foreach(var h in Handles(plus)){  // ↳ Verarbeitet jedes h aus Handles(plus)
                float d=p.DistanceTo(h.Screen);  // ↳ Initialisiert d mit p.DistanceTo(h.Screen)
                if(d>range)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls d>range
                range=d;index=h.Index;cell=h.At;insert=plus;  // ↳ Setzt range auf d
            }  // ↳ Ende von Schleife über Handles(plus)
            if(!insert)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !insert
        }  // ↳ Ende von Schleife über new[]{false,true}
        if(insert&&LanePoints&&Draft?.Count>=FreeTrace.Limit){Tell("Die Linie hat bereits 512 Punkte.");return;}  // ↳ Belässt die vorhandene Spur bei Erreichen der Obergrenze.
        if(insert&&Draft?.Count>=1024){Tell("Die Vorlage hat bereits 1.024 Punkte.");return;}  // ↳ Führt den Zweig aus, wenn insert&&Draft?.Count>=1024
        grab=Snapshot();grabAt=p;startCell=cell;SelectedPoint=index;NoteTime=0;  // ↳ Setzt grab auf Snapshot()
        if(insert){Draft??=[];Draft.Insert(index,cell);}  // ↳ Führt den Zweig aus, wenn insert
        UpdateDraft();  // ↳ Ruft UpdateDraft auf
    }  // ↳ Ende von BeginPoint
    void DropPoint(bool commit){  // ↳ Definiert die Aktion DropPoint
        if(grab is not {} old)return;  // ↳ Beendet den Aufruf, falls grab is not {} old
        grab=null;  // ↳ Setzt grab auf null
        if(commit)RecordPoints(old);else RestorePoints(old);  // ↳ Ruft RecordPoints mit old auf, falls commit
    }  // ↳ Ende von DropPoint
    bool PointInput(InputEvent e){  // ↳ Definiert PointInput mit Rückgabetyp bool
        if(grab==null)return false;  // ↳ Liefert false, falls grab==null
        if(e is InputEventKey{Keycode:Key.Escape,Pressed:true} or InputEventMouseButton{ButtonIndex:MouseButton.Right,Pressed:true}){  // ↳ Führt den Zweig aus, wenn e is InputEventKey{Keycode:Key.Escape…
            DropPoint(false);return true;  // ↳ Ruft DropPoint mit false auf
        }  // ↳ Ende von Bedingung e is InputEventKey{Keycode:Key…
        if(e is InputEventMouse mouse){  // ↳ Führt den Zweig aus, wenn e is InputEventMouse mouse
            bool release=e is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:false};  // ↳ Initialisiert release mit e is InputEventMouseButton{ButtonIndex:Mou…
            var p=mouse.Position;  // ↳ Initialisiert p mit mouse.Position
            var cell=grabAt.DistanceTo(p)<4?startCell:PointCell(p);  // ↳ Initialisiert cell mit je nach grabAt.DistanceTo(p)<4 entweder startCell oder PointCell(p)
            bool ok=cell.HasValue&&!Ui.Covered(p);  // ↳ Initialisiert ok mit cell.HasValue&&!Ui.Covered(p)
            if(ok&&Draft!=null&&Draft[SelectedPoint]!=cell){  // ↳ Führt den Zweig aus, wenn ok&&Draft!=null&&Draft[SelectedPoint]!…
                Draft[SelectedPoint]=cell!.Value;UpdateDraft();  // ↳ Setzt Draft[SelectedPoint] auf cell!.Value
            }  // ↳ Ende von Bedingung ok&&Draft!=null&&Draft…
            if(release)DropPoint(ok);  // ↳ Ruft DropPoint mit ok auf, falls release
        }  // ↳ Ende von Bedingung e is InputEventMouse mouse
        return true;  // ↳ Liefert true
    }  // ↳ Ende von PointInput
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    void DrawPoints(){  // ↳ Definiert die Aktion DrawPoints
        if(App.Draft==null)return;  // ↳ Beendet den Aufruf, falls App.Draft==null
        Vector2? prev=null,first=null;  // ↳ Legt prev, first vom Typ Vector2? an
        int index=-1;  // ↳ Initialisiert index mit -1
        var outline=App.ShapeError==""?Milk:Coral;  // ↳ Initialisiert outline mit je nach App.ShapeError=="" entweder Milk oder Coral
        void Link(Vector2 a,Vector2 b){  // ↳ Definiert die lokale Funktion Link
            if(a.DistanceSquaredTo(b)<1)return;  // ↳ Beendet den Aufruf, falls a.DistanceSquaredTo(b)<1
            DrawLine(a,b,Pine,4,true);DrawDashedLine(a,b,outline,2,7);  // ↳ Ruft DrawLine auf
        }  // ↳ Ende von Link
        foreach(var h in App.Handles(false)){  // ↳ Verarbeitet jedes h aus App.Handles(false)
            if(h.Index==0)first=h.Screen;  // ↳ Setzt first auf h.Screen, falls h.Index==0
            if(prev.HasValue&&index+1==h.Index)Link(prev.Value,h.Screen);  // ↳ Ruft Link auf, falls prev.HasValue&&index+1==h.Index
            prev=h.Screen;index=h.Index;  // ↳ Setzt prev auf h.Screen
        }  // ↳ Ende von Schleife über App.Handles(false)
        if(first.HasValue&&App.Tool=="hoe"&&index>=2&&index==App.Draft.Count-1)Link(prev!.Value,first.Value);  // ↳ Ruft Link auf, falls first.HasValue&&App.Tool=="hoe"&&index>…
        foreach(var h in App.Handles(true)){  // ↳ Verarbeitet jedes h aus App.Handles(true)
            var p=h.Screen;  // ↳ Initialisiert p mit h.Screen
            DrawCircle(p,9,Pine,true,-1,true);  // ↳ Ruft DrawCircle auf
            DrawLine(p-Vector2.Right*5,p+Vector2.Right*5,Milk,2);  // ↳ Ruft DrawLine auf
            DrawLine(p-Vector2.Up*5,p+Vector2.Up*5,Milk,2);  // ↳ Ruft DrawLine auf
        }  // ↳ Ende von Schleife über App.Handles(true)
        foreach(var h in App.Handles(false)){  // ↳ Verarbeitet jedes h aus App.Handles(false)
            bool current=h.Index==App.SelectedPoint;  // ↳ Initialisiert current mit h.Index==App.SelectedPoint
            DrawCircle(h.Screen,current?11:8,Pine,true,-1,true);  // ↳ Ruft DrawCircle auf
            DrawCircle(h.Screen,current?8:5,current?Ochre:Milk,true,-1,true);  // ↳ Ruft DrawCircle auf
            if(current)DrawCircle(h.Screen,3,Pine);  // ↳ Ruft DrawCircle auf, falls current
        }  // ↳ Ende von Schleife über App.Handles(false)
    }  // ↳ Ende von DrawPoints
    void PointTools(ref string detail,ref string hint,ref bool issue){  // ↳ Definiert die Aktion PointTools
        bool area=App.Tool=="hoe";  // ↳ Initialisiert area mit App.Tool=="hoe"
        int n=App.Draft?.Count??0;  // ↳ Initialisiert n mit App.Draft?.Count oder ersatzweise 0
        if(n>0||App.HasRedo){  // ↳ Führt den Zweig aus, wenn n>0||App.HasRedo
            Card(436,562,729,49,Pine,13);  // ↳ Ruft Card auf
            string measure=App.ShapeError==""?(PlotContour.Measure(App.Draft!,area)/(App.LanePoints?100d:1d)).ToString("0.#",CultureInfo.GetCultureInfo("de-DE"))+(area?" m² Umriss":" m Linie"):"in Planung";  // ↳ Initialisiert measure mit je nach App.ShapeError=="" entweder PlotContour… oder "in Planung"
            T($"{n} "+(n==1?"Punkt":"Punkte")+"   ·   "+measure,451,588,285,16,Milk,true);  // ↳ Ruft T auf
            Button(741,569,143,35,"Punkt löschen",App.RemovePoint,  // ↳ Bietet „Punkt löschen“ als Aktion an
                blocked:(App.SelectedPoint>=0)?null:"Wähle zuerst einen gesetzten Punkt.",dark:true,size:15);  // ↳ Übergibt (App.SelectedPoint>=0)?null:"Wähle zuerst…
            Button(892,569,125,35,"Rückgängig",()=>App.StepPoint(false),  // ↳ Bietet „Rückgängig“ als Aktion an
                blocked:(App.HasUndo)?null:"Es gibt keinen Schritt zum Zurücknehmen.",dark:true,size:15);  // ↳ Übergibt (App.HasUndo)?null:"Es gibt keinen Schritt…
            Button(1025,569,129,35,"Wiederholen",()=>App.StepPoint(true),  // ↳ Bietet „Wiederholen“ als Aktion an
                blocked:(App.HasRedo)?null:"Du hast noch keinen Schritt zurückgenommen.",dark:true,size:15);  // ↳ Übergibt (App.HasRedo)?null:"Du hast noch keinen…
        }  // ↳ Ende von Bedingung n>0||App.HasRedo
        if(App.ShapeError!=""){  // ↳ Führt den Zweig aus, wenn App.ShapeError!=""
            detail=App.ShapeError;issue=n>=(area?3:2);  // ↳ Setzt detail auf App.ShapeError
        }else if(area&&App.BedPreview?.Ready.Count==0&&!issue){  // ↳ Ende von Bedingung App.ShapeError!=""
            detail="Kein ganzes Beet passt. Form, Raster oder Abstände anpassen.";issue=true;  // ↳ Setzt detail auf "Kein ganzes Beet passt. Form, Raster oder…
        }  // ↳ Ende von Bedingung area&&App.BedPreview?.Ready…
        if(!area||App.BedPreview?.Skipped.Count is not >0)  // ↳ Setzt hint auf "Klicken setzt Punkte. Ziehen verschiebt…, falls !area||App.BedPreview?.Skipped.Count is…
            hint="Klicken setzt Punkte. Ziehen verschiebt sie. Mit + teilst du eine Kante.";  // ↳ Setzt hint auf "Klicken setzt Punkte. Ziehen verschiebt…
    }  // ↳ Ende von PointTools
}  // ↳ Ende von Hud
