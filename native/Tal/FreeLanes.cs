using Godot;  // ↳ Verwendet die Mausposition und die Kamera für genaue Strecken.

namespace Tal;  // ↳ Bindet die Bedienung an den vorhandenen Weg- und Zaunbau.

public partial class Main  // ↳ Hält unbestätigte Zeichenpunkte außerhalb des Spielstands.
{  // ↳ Beginn der freien Strecken.
    readonly List<Cell> laneSamples=[];  // ↳ Sammelt ausschließlich Weltzentimeter eines einzelnen Zugs.
    internal bool LanePoints=>PrecisePath&&Trace is TraceMode.Polyline or TraceMode.Freehand or TraceMode.Curve;  // ↳ Trennt Zentimeterentwürfe von älteren Meterlisten.
    int LaneWidth=>Plan=="path"?PathWidth:1;  // ↳ Verhindert die Übernahme der Wegbreite beim Zaun.
    static Cell Cm(Cell c,FinePoint p)=>new(c.X*100+p.X,c.Z*100+p.Z);  // ↳ Verbindet Zelladresse und Abstand ohne Rundung.
    static PathBend Exact(Cell p){  // ↳ Wandelt eine Weltposition für den Kern in Zelle und Zentimeter um.
        var q=FinePoint.Split(p.X,p.Z);  // ↳ Berücksichtigt die negative Kartenseite.
        return new(q.Cell,q.Point);  // ↳ Liefert die genaue Position.
    }  // ↳ Ende der Punktumrechnung.
    void ResetLanes()=>laneSamples.Clear();  // ↳ Entfernt nur die laufende Spur, die Werkzeugwahl bleibt erhalten.
    void BeginLane(Vector2 screen){  // ↳ Erfasst das erste Ende unabhängig von vorherigen Mausbewegungen.
        ResetLanes();bendEnds=null;  // ↳ Verhindert eine Verbindung zur letzten Geste.
        if(!PrecisePath||!pressWorld)return;  // ↳ Belässt die Rasterbedienung beim bisherigen Zeichenweg.
        if(FineGround(screen) is not {} start){Drag=null;pressWorld=false;return;}  // ↳ Beginnt nur innerhalb der präzisen Kartenränder.
        Drag=start.Cell;bendEnds=new(start.Point,start.Point);  // ↳ Auch Anfang und Ende innerhalb eines Meters bleiben unterscheidbar.
        laneSamples.Add(Cm(start.Cell,start.Point));  // ↳ Nimmt den tatsächlichen Druckpunkt auf.
    }  // ↳ Ende des Linienanfangs.
    void TrackLane(bool covered){  // ↳ Folgt der Spur auch innerhalb einer einzelnen Meterzelle.
        if(!PrecisePath||!pressWorld||laneSamples.Count==0)return;  // ↳ Beeinflusst andere Werkzeuge nicht.
        if(covered||InkCursor is not {} point){interrupted=true;return;}  // ↳ Verbindet keine Wegstücke durch ein Fenster.
        TrackLanePoint(point);  // ↳ Übernimmt nur die aktuelle Weltposition.
    }  // ↳ Ende der Bewegung.
    void TrackLanePoint(Cell point){  // ↳ Nutzt denselben letzten Punkt für Anzeige und Freigabe.
        if(laneSamples.Count==0||laneSamples[^1]==point)return;  // ↳ Doppelte Mausmeldungen ergeben keine zusätzliche Länge.
        if(Trace!=TraceMode.Freehand&&laneSamples.Count>1)laneSamples.RemoveAt(1);  // ↳ Hält beim Ziehen nur die beiden Enden.
        if(laneSamples.Count>=4096){interrupted=true;return;}  // ↳ Beschränkt den vorläufigen Speicher vor dem Verdichten.
        laneSamples.Add(point);lastStroke=null;  // ↳ Aktualisiert die Vorschau bei einer Änderung um einen Zentimeter.
        if(bendEnds is {} ends)bendEnds=ends with{End=Exact(point).Point};  // ↳ Überträgt die Endkoordinaten der Geraden und Kreisbögen.
    }  // ↳ Ende der Punktübernahme.

    static List<Cell> SmoothLane(List<Cell> raw){  // ↳ Unterdrückt Handzittern, ohne die vom Spieler gesetzten Enden zu verschieben.
        if(raw.Count<3)return raw.ToList();  // ↳ Verändert die direkte Verbindung zweier Punkte nicht.
        List<Cell> knots=[raw[0]];  // ↳ Beginnt am ersten Mausklick.
        static int Distance(Cell a,Cell b)=>(a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z);  // ↳ Misst den quadratischen Abstand in Zentimetern.
        for(int i=1;i<raw.Count-1;i++)  // ↳ Reduziert dicht aufeinanderfolgende Bildschirmmeldungen.
            if(Distance(knots[^1],raw[i])>=35*35)knots.Add(raw[i]);  // ↳ Hält genügend Raum für die anschließende Richtungsänderung.
        if(knots.Count>1&&Distance(knots[^1],raw[^1])<20*20)knots.RemoveAt(knots.Count-1);  // ↳ Verhindert einen winzigen Knick direkt vor dem Ende.
        knots.Add(raw[^1]);  // ↳ Schließt exakt am Loslasspunkt ab.
        static Cell Quarter(Cell a,Cell b)=>new((int)Math.Round((3*a.X+b.X)/4d),(int)Math.Round((3*a.Z+b.Z)/4d));  // ↳ Schneidet die Ecke auf beiden Seiten gleichmäßig ab.
        List<Cell> result=[knots[0]];  // ↳ Bewahrt nur die geglätteten Steuerpunkte im Entwurf.
        for(int i=1;i<knots.Count-1;i++){  // ↳ Ersetzt jede innere Ecke durch zwei sanftere Übergänge.
            result.Add(Quarter(knots[i],knots[i-1]));result.Add(Quarter(knots[i],knots[i+1]));  // ↳ Belässt den Verlauf in der Nähe der gezeichneten Spur.
        }  // ↳ Ende der Kurvenglättung.
        result.Add(knots[^1]);return result;  // ↳ Übergibt die endgültige Linie unverändert an Vorschau und Bau.
    }  // ↳ Ende der Freihandkorrektur.

    List<Cell> LaneDraft(Cell here){  // ↳ Erstellt die Mittellinie für eine laufende oder abgeschlossene Geste.
        if(Draft!=null&&Drag==null)return Draft;  // ↳ Eine bestätigte Zeichnung folgt nicht mehr dem Mauszeiger.
        if(Chord is {} chord)return [chord.a,InkCursor??chord.a,chord.b];  // ↳ Beim Formen bleiben die beiden Enden fest.
        if(Trace==TraceMode.Freehand&&laneSamples.Count>0)return SmoothLane(laneSamples);  // ↳ Zeigt schon vor dem Loslassen die spätere Spur.
        if(laneSamples.Count>0)return [laneSamples[0],laneSamples[^1]];  // ↳ Zeigt beim ersten Ziehen zunächst die Verbindung der Enden.
        return [InkCursor??Cm(here,new(50,50))];  // ↳ Wartet vor der ersten Geste auf einen zweiten Punkt.
    }  // ↳ Ende der Vorschaupunkte.

    bool FinishLane(Cell start,Cell end){  // ↳ Trennt die Bearbeitung einer Linie ausdrücklich vom Bau.
        if(!PrecisePath)return false;  // ↳ Lässt die bisherigen Rasterwerkzeuge unverändert.
        var a=laneSamples.Count==0?Cm(start,new(50,50)):laneSamples[0];  // ↳ Verwendet die Feldmitte nur bei einem reinen Zellbefehl.
        var b=laneSamples.Count==0?Cm(end,new(50,50)):laneSamples[^1];  // ↳ Übernimmt auch den Endpunkt ohne vorherige Mausbewegung.
        if(Trace==TraceMode.Curve&&Chord==null){  // ↳ Fixiert zunächst Anfang und Ende.
            ResetDrawing();  // ↳ Verwirft den ersten Zug als aktiven Mauskontakt.
            if(a==b){Tell("Ziehe erst vom Anfang zum Ende der Kurve.");return true;}  // ↳ Verhindert eine Biegung ohne Länge.
            Chord=(a,b);NoteTime=0;return true;  // ↳ Der nächste Klick setzt den Kontrollpunkt.
        }  // ↳ Ende des ersten Kurvenschritts.
        List<Cell> line;  // ↳ Speichert die passende Einheit für jeden Werkzeugmodus.
        if(Chord is {} chord)line=[chord.a,b,chord.b];  // ↳ Übernimmt den präzisen Kontrollpunkt zwischen den beiden Enden.
        else if(Trace==TraceMode.Freehand)line=laneSamples.Count>0?SmoothLane(laneSamples):[a,b];  // ↳ Glättet ausschließlich die gezeichnete Spur.
        else{  // ↳ Gerade und Radius verwenden weiterhin zwei Meterzellen mit Zentimeteranteilen.
            if(a==b&&StraightPath){  // ↳ Ein Klick platziert ein einzelnes Meterstück um die gewählte Stelle.
                int dx=PlanTurn%2==0?50:0,dz=50-dx;  // ↳ Die Drehtaste wählt die Achse des Einzelstücks.
                a=a.Offset(-dx,-dz);b=b.Offset(dx,dz);  // ↳ Behält die Klickposition als genaue Mitte.
            }  // ↳ Ende des Einzelstücks.
            line=[Exact(a).Cell,Exact(b).Cell];  // ↳ Hält die Rasterumschaltung für Geraden verlustfrei.
        }  // ↳ Ende der Endpunktbehandlung.
        ResetDrawing();Draft=line;  // ↳ Beendet die Geste ohne den Entwurf zu kaufen.
        if(!LanePoints)bendEnds=new(Exact(a).Point,Exact(b).Point);  // ↳ Behält den bisherigen Präzisionsweg für Geraden und Radius.
        NoteTime=0;UpdateDraft();return true;  // ↳ Validiert den abgeschlossenen Entwurf sofort.
    }  // ↳ Ende der Zeichnung.

    CircularWalk? ArcFor(List<Cell> points){  // ↳ Benutzt eine einzige Beschreibung für Vorschau, Vorlage und Bau.
        if(!PrecisePath||points.Count==0)return null;  // ↳ Rasterwege brauchen keine freie Geometrie.
        if(!LanePoints)return new(points[0],points[^1],Radial?BendRadius:0,LaneWidth,Radial&&ReverseBend){Ends=FineEnds};  // ↳ Bewahrt bisherige Geraden und Radien.
        var a=Exact(points[0]);var b=Exact(points[^1]);  // ↳ Trennt die Weltzentimeter in Zellen und Teilpositionen.
        return new(a.Cell,b.Cell,0,LaneWidth,false){  // ↳ Stellt für Zaun und Weg dieselbe genaue Linie bereit.
            Ends=new(a.Point,b.Point),  // ↳ Fixiert beide Enden unabhängig von der Bewegungsrichtung.
            Bend=Trace==TraceMode.Curve&&points.Count==3?Exact(points[1]):null,  // ↳ Die mittlere Steuerposition legt den Bogen fest.
            Ink=Trace is TraceMode.Freehand or TraceMode.Polyline?new FreeTrace(points.ToArray()):null  // ↳ Verwendet die gespeicherte Stützpunktfolge auch nach dem Laden.
        };  // ↳ Ende der genauen Linienbeschreibung.
    }  // ↳ Ende der Kernübergabe.
}  // ↳ Ende der freien Strecken.

public partial class Main  // ↳ Ergänzt die Drehung eines unbestätigten Einzelstücks.
{  // ↳ Beginn der Achsenwahl.
    void ShiftExact(Vector2 screen){  // ↳ Verschiebt einen freien Entwurf ohne Rundung auf das Bodenraster.
        if(FineGround(screen) is not {} target||ActivePhase() is not {} draft)return;  // ↳ Behält die Vorlage bei einem Klick außerhalb der Karte.
        Blueprint next;  // ↳ Erstellt eine Kopie ohne Änderung der vorgemerkten Phase.
        if(draft.Pivot!=null)next=draft with{Points=[target.Cell],Pivot=target.Point};  // ↳ Verankert den Mittelpunkt des Einzelobjekts an der exakten Zielposition.
        else if(draft.Lane&&draft.Points.Length==2){  // ↳ Überträgt beide Wegenden und sämtliche Zwischenpunkte um denselben Abstand.
            var ends=draft.Ends??new PathEnds(new(50,50),new(50,50));  // ↳ Bestehende Kreisbögen ohne Zentimeterangaben beginnen in der Zellmitte.
            var origin=Cm(draft.Points[0],ends.Start);var goal=Cm(target.Cell,target.Point);  // ↳ Vergleicht beide Anker in Weltzentimetern.
            Cell Shift(Cell p)=>p.Offset(goal.X-origin.X,goal.Z-origin.Z);  // ↳ Erhält jeden Versatz auch über die Kartenmitte hinweg.
            var end=Exact(Shift(Cm(draft.Points[1],ends.End)));  // ↳ Rechnet negative Koordinaten in die jeweils richtige Zelle zurück.
            next=draft with{Points=[target.Cell,end.Cell],Ends=new(target.Point,end.Point),  // ↳ Verschiebt den Anfang genau an den Zeiger und behält die Länge bei.
                Bend=draft.Bend is {} c?Exact(Shift(Cm(c.Cell,c.Point))):null,  // ↳ Nimmt die Biegung ohne Verformung mit.
                Ink=draft.Ink is {} ink?new FreeTrace(ink.Points.Select(Shift).ToArray()):null};  // ↳ Verschiebt jeden Punkt der fertigen Spur ohne erneute Glättung.
        }else return;  // ↳ Andere Vorlagen nutzen weiterhin ihre eigene Verschiebung.
        if(!next.Valid){Tell("Die ganze Vorlage muss auf die Karte passen.");return;}  // ↳ Behält die alte Auswahl, falls die neue Lage nicht möglich ist.
        Recall(next,false);  // ↳ Bewertet Belegung und Kosten am neuen Ort ohne Kauf.
    }  // ↳ Ende der genauen Verschiebung.

    internal void TurnLane(){  // ↳ Richtet einen Klick oder eine gerade Strecke in Vierteldrehungen aus.
        if(Drag!=null)return;  // ↳ Dreht keine gerade gezogene Strecke unter der Maus.
        if(PrecisePath&&Draft is {Count:>=2} line&&FineEnds is {} ends){  // ↳ Behält die bisherige Länge und die Mitte der freien Geraden.
            var a=Cm(line[0],ends.Start);var b=Cm(line[^1],ends.End);  // ↳ Berücksichtigt die genauen Endpunkte auch innerhalb einer Zelle.
            int x=(int)Math.Floor((a.X+b.X)/2d),z=(int)Math.Floor((a.Z+b.Z)/2d);  // ↳ Fixiert die Drehachse auf einen ganzen Zentimeter.
            PathBend Rotate(Cell p)=>Exact(new(x+z-p.Z,z+p.X-x));  // ↳ Dreht um dieselbe Achse wie eine einzelne Bauvorlage.
            var first=Rotate(a);var last=Rotate(b);  // ↳ Prüft die neue Lage vor der Übernahme.
            if(!first.Cell.Inside||!last.Cell.Inside){Tell("Die gedrehte Strecke verlässt die Karte.");return;}  // ↳ Behält den alten Entwurf am Kartenrand bei.
            Draft=[first.Cell,last.Cell];bendEnds=new(first.Point,last.Point);  // ↳ Ändert nur den Entwurf und seine genauen Enden.
        }  // ↳ Ende der Drehung.
        PlanTurn=(PlanTurn+1)%4;UpdateDraft();  // ↳ Zeigt die neue Achse und prüft erneut auf Hindernisse.
    }  // ↳ Ende der Achsenwahl.
}  // ↳ Ende der Drehung im Hauptfenster.

public partial class Hud  // ↳ Ergänzt die freien Wegenden um eine sichtbare Biegehilfe.
{  // ↳ Beginn der Kurvenhilfe.
    void CurveHandles(CircularWalk arc,PathBend control){  // ↳ Zeigt die Verbindung zwischen Enden und Kontrollpunkt.
        if(arc.Ends is not {} ends)return;  // ↳ Nutzt für alte Rasterbögen die vorhandene Darstellung.
        Vector3 At(Cell c,FinePoint p)=>View.OnGround(new(c.X+p.X/100f,.16f,c.Z+p.Z/100f));  // ↳ Trifft die genaue Lage auf dem Gelände.
        var a=At(arc.Start,ends.Start);var b=At(arc.End,ends.End);var m=At(control.Cell,control.Point);  // ↳ Berechnet alle drei Steuerpunkte.
        var eye=View.Eye;  // ↳ Verwendet die aktuelle Weltkamera.
        if(eye.IsPositionBehind(a)||eye.IsPositionBehind(b)||eye.IsPositionBehind(m))return;  // ↳ Unterdrückt Projektionen hinter der Kamera.
        var hand=eye.UnprojectPosition(m);  // ↳ Verankert den Biegepunkt unter dem Mauszeiger.
        foreach(var p in new[]{a,b}){  // ↳ Zeichnet die beiden Schenkel mit gleichem Abstand.
            var end=eye.UnprojectPosition(p);  // ↳ Überträgt das feste Ende auf den Bildschirm.
            if(end.DistanceTo(hand)>1)DrawDashedLine(end,hand,Milk,1.5f,7);  // ↳ Vermeidet eine Linie ohne Länge.
            DrawCircle(end,5,Milk);  // ↳ Markiert die feste Lage des Endes.
        }  // ↳ Ende der Schenkel.
        DrawCircle(hand,7,Pine);DrawCircle(hand,4,Ochre);  // ↳ Kennzeichnet den beweglichen Kontrollpunkt farblich.
    }  // ↳ Ende der Biegehilfe.
}  // ↳ Ende der Kurvenhilfe.
