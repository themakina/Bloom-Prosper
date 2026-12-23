using Godot;  // ↳ Die Ansicht liefert die Bodenposition des Zeigers.
namespace Tal;  // ↳ Die Geometrie der fertigen Beete prüft der Spielkern.

// Eine freie Zeichnung speichert Weltzentimeter. Der Rasterpinsel behält seine eigenen Einheiten.
public partial class Main  // ↳ Freie Eingabe und Entwurf teilen sich die normalen Bauphasen.
{
    internal bool InkBed=>Tool=="hoe"&&Layout==PlotStyle.InkBed;  // ↳ Die Raster sind eigene Werkzeuge.
    internal string InkMode="Malen";  // ↳ Eine Spur malen oder eine freie Fläche umfahren.
    internal int InkWidth=100;  // ↳ Durchmesser in Zentimetern, auch für den Radierer.
    internal static readonly int[] InkWidths=[10,20,30,60,100,200,300];  // ↳ Vorgaben im Beetfenster vom feinen Saum bis zur großen Pflanzfläche, auch Stufen des Steuerkreuzes.
    internal Cell? InkCursor;  // ↳ Letzter Zeigertreffer in Weltzentimetern.
    internal IReadOnlyList<Cell> InkPreview {get;private set;}=[];  // ↳ Der Rand bleibt auch vor dem dritten Stützpunkt sichtbar.
    readonly List<Cell> inkSamples=[];  // ↳ Nur die tatsächlichen Zeigerereignisse gehören zum Strich.
    string inkIssue="";  // ↳ Bei einem ungültigen Rand bleibt der vorige Entwurf erhalten.

    internal void InkTool(string mode){
        if(!InkBed||pressWorld)return;  // ↳ Keine Umdeutung eines begonnenen Strichs.
        InkMode=mode;Eraser=false;NoteTime=0;UpdateDraft();  // ↳ Ein Wechsel erhält alle fertigen Teilflächen.
    }
    internal void SetInkWidth(int width){
        if(!InkBed||pressWorld)return;  // ↳ Die Breite gilt für den gesamten folgenden Zug.
        InkWidth=Math.Clamp(width,10,300);NoteTime=0;UpdateDraft();  // ↳ Regler, Eingabe und Mausrad verwenden dieselben Grenzen.
    }
    // Nächste Vorgabe über oder unter der aktuellen Breite, auch von einem Zwischenwert aus. An den Enden bleibt die Breite.
    int InkPreset(int delta)=>delta>0?InkWidths.FirstOrDefault(cm=>cm>InkWidth,InkWidths[^1]):InkWidths.LastOrDefault(cm=>cm<InkWidth,InkWidths[0]);  // ↳ Hoch zur nächstgrößeren, runter zur nächstkleineren Vorgabe.
    void ClearInk(){
        inkSamples.Clear();InkPreview=[];inkIssue="";lastStroke=null;  // ↳ Die bereits bestätigten Punkte liegen getrennt im Entwurf.
    }
    void TrackInk(bool blocked){
        if(blocked||InkCursor is not Cell p){interrupted=true;lastStroke=null;return;}  // ↳ Kein unsichtbarer Strich durch ein Fenster.
        if(inkSamples.Count>FieldBrush.InkLimit||inkSamples.Count>0&&inkSamples[^1]==p)return;  // ↳ Auch bei hohem Eingabetakt nur geänderte Punkte sammeln.
        if(interrupted){
            if(InkMode!="Malen"&&!Removing)return;  // ↳ Eine unterbrochene Kontur darf keine Fläche quer über das Fenster einschließen.
            if(inkSamples.Count>0)inkSamples.Add(FieldBrush.Break);  // ↳ Ein Pinsel beginnt jenseits der Unterbrechung neu.
            interrupted=false;  // ↳ Den vorherigen Abschnitt erhalten.
        }
        if(inkSamples.Count>=2&&inkSamples[^2]!=FieldBrush.Break&&inkSamples[^1]!=FieldBrush.Break){
            var a=inkSamples[^2];var b=inkSamples[^1];  // ↳ Gerade Zwischenpunkte ohne Richtungswechsel sind überflüssig.
            int dx=b.X-a.X,dz=b.Z-a.Z,ex=p.X-b.X,ez=p.Z-b.Z;  // ↳ Das Vorzeichen unterscheidet Vorwärtsbewegung und Umkehr.
            if(dx*ez==dz*ex&&dx*ex+dz*ez>0)inkSamples.RemoveAt(inkSamples.Count-1);  // ↳ Die Spur selbst bleibt exakt dieselbe.
        }
        inkSamples.Add(p);lastStroke=null;  // ↳ Auch ein einziger Zentimeter verändert die Vorschau.
    }

    List<Cell> MakeInk(){
        List<Cell> next=Draft??[];  // ↳ Neue Spuren verändern die alte Punktliste nie direkt.
        inkIssue="";  // ↳ Einen früheren Hinweis beim Weiterzeichnen neu prüfen.
        if(inkSamples.Count==0)return next;  // ↳ Überfahren allein hat keine Wirkung.
        if(interrupted){inkIssue="Ziehe die Form in der freien Ansicht ohne Unterbrechung.";return next;}
        if(inkSamples.Count>FieldBrush.InkLimit){inkIssue="Setze den Pinsel ab und zeichne in kürzeren Abschnitten.";return next;}
        bool closed=!Removing&&InkMode!="Malen";  // ↳ Der Radierer verwendet immer die runde Pinselspitze.
        foreach(var part in FieldBrush.Contours(inkSamples)){
            var edge=part.ToList();  // ↳ Alle Formen folgen den echten Mausbewegungen.
            if(closed){
                if(edge.Count>1&&edge[0]==edge[^1])edge.RemoveAt(edge.Count-1);  // ↳ Auch manuell geschlossene Ränder genau einmal schließen.
                if(edge.Count<3){inkIssue="Zeichne den Rand um die gewünschte Fläche.";return edge;}  // ↳ Erst ein geschlossener Umriss kann Fläche abdecken.
                var check=new BedOutline(PlotStyle.InkBed,edge.ToArray());  // ↳ Eine überkreuzte Kontur vor dem Verbinden abweisen.
                if(check.Cells.Count==0){inkIssue=check.Problem;return edge;}  // ↳ Die Handbewegung bleibt zur Korrektur erkennbar.
            }
            next=InkStroke.Draw(next,edge,InkWidth,Removing,closed,out inkIssue);  // ↳ Verbinde nur tatsächlich übermalte Bereiche.
            if(inkIssue!="")break;  // ↳ Bei einem Fehler den gesamten aktuellen Strich zurückhalten.
        }
        return next;  // ↳ Ein Strich lässt sich auch nach einem Fensterübergang in einem Schritt zurücknehmen.
    }
    void PreviewInk(){
        var key=(default(Cell),V.Revision,inkSamples.Count,InkWidth,V.F.Money,V.Player.Jobs.Count+V.Helper.Jobs.Count,PlanTurn,0);  // ↳ Nur Eingaben oder veränderte Hofdaten erfordern eine neue Prüfung.
        if(lastStroke==key)return;  // ↳ Unveränderte Ränder während des Zeichnens weiterverwenden.
        lastStroke=key;ForeignBed=false;  // ↳ Beim Ansetzen eines neuen Strichs die Besitzlage neu bewerten.
        InkPreview=MakeInk();  // ↳ Diese Punktliste wird beim Loslassen übernommen.
        if(inkIssue!=""){BedPreview=new([],[],inkIssue);return;}  // ↳ Bei einem Zeichenfehler keine Bestätigung anbieten.
        BedPreview=InkPreview.Count==0?null:V.InspectInk(InkPreview);  // ↳ Flächenmaß und Baufreigabe kommen aus dem Spielkern.
        if(BedPreview is {Painted:null,Hint.Length:>0} problem)inkIssue=problem.Hint;  // ↳ Beschädigte Ränder dürfen einen guten Entwurf nicht ersetzen.
        if(BedPreview is {Ready.Count:0,Skipped.Count:>0,Painted:{} fields})
            ForeignBed=fields.All(f=>f.Cells.All(c=>V.Land(c)?.Owner!=0));  // ↳ Die Hilfe führt nur von vollständig fremden Flächen zurück.
    }
    void FinishInk(){
        PreviewInk();  // ↳ Die Loslassposition kann vom letzten Bewegungsereignis abweichen.
        var old=Snapshot();string problem=inkIssue;  // ↳ Auch bei einer fehlgeschlagenen Vereinigung bleibt der vorige Entwurf erhalten.
        if(problem=="")Draft=InkPreview.Count==0?null:InkPreview.ToList();  // ↳ Lediglich den Entwurf ändern, keine Arbeit buchen.
        bool unchanged=Removing&&old.Cells.SequenceEqual(Draft??[]);  // ↳ Eine leere Radierbewegung soll nichts zurücknehmen.
        pressWorld=false;Drag=null;interrupted=eraseStroke=false;ClearInk();  // ↳ Den Folgestrich mit eigener Ausgangsposition beginnen.
        RecordPoints(old);NoteTime=0;UpdateDraft();  // ↳ Dieselbe Rücknahme wie beim Rasterpinsel anbieten.
        if(problem!="")Tell(problem);else if(unchanged)Tell("Der Radierer entfernt nur eigene Markierungen.");  // ↳ Den tatsächlichen Grund erklären.
    }
    void ShiftInk(Vector2 screen){
        if(FineGround(screen) is not {} p||ActivePhase() is not {} draft)return;  // ↳ Die Vorlage bleibt bei einem Fehltreffer unverändert.
        int dx=p.Cell.X*100+p.Point.X-draft.Points[0].X,dz=p.Cell.Z*100+p.Point.Z-draft.Points[0].Z;  // ↳ Den ersten Randpunkt direkt unter den Zeiger versetzen.
        var next=draft with{Points=draft.Points.Select(c=>c==FieldBrush.Break?c:c.Offset(dx,dz)).ToArray()};  // ↳ Auch mehrere Ränder behalten ihren Abstand.
        if(!next.Valid){Tell("Die ganze Vorlage muss auf die Karte passen.");return;}  // ↳ Außerhalb der Welt nichts abschneiden.
        Recall(next,false);  // ↳ Position und Belegung erneut prüfen, ohne die Kamera zu versetzen.
    }
}
