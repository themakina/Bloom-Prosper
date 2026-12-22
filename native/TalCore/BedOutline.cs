using System.Numerics;  // ↳ Importiert System.Numerics
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Save the player's controls only. Reconstruct the perimeter and occupied
// cells on load. The same coordinates drive soil, picking and construction.
public sealed partial class BedOutline  // ↳ Definiert die Klasse BedOutline
{  // ↳ Beginn von BedOutline
    readonly Cell[] points;  // ↳ Legt points vom Typ Cell[] an
    [JsonInclude] public Cell[] Points {get=>points.ToArray();private init=>points=value.ToArray();}  // ↳ Definiert die Eigenschaft Points vom Typ Cell[]
    [JsonInclude] public PlotStyle Style {get;private init;}  // ↳ Definiert die Eigenschaft Style vom Typ PlotStyle
    [JsonInclude] public int Turn {get;private init;}  // ↳ Definiert die Eigenschaft Turn vom Typ int
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public BedSlice? Slice {get;private init;}  // ↳ Definiert die Eigenschaft Slice vom Typ BedSlice?
    [JsonIgnore] public BedOutline? Outer {get;}  // ↳ Definiert die Eigenschaft Outer vom Typ BedOutline?
    [JsonIgnore] public IReadOnlyList<Vector2> Rim {get;}=[];  // ↳ Definiert die Eigenschaft Rim vom Typ IReadOnlyList<Vector2>
    [JsonIgnore] public IReadOnlyList<Cell> Cells {get;}=[];  // ↳ Definiert die Eigenschaft Cells vom Typ IReadOnlyList<Cell>
    [JsonIgnore] public Vector2 Centre {get;}  // ↳ Definiert die Eigenschaft Centre vom Typ Vector2
    [JsonIgnore] public int Width {get;}  // ↳ Definiert die Eigenschaft Width vom Typ int
    [JsonIgnore] public int Depth {get;}  // ↳ Definiert die Eigenschaft Depth vom Typ int
    [JsonIgnore] public double Area {get;}  // ↳ Definiert die Eigenschaft Area vom Typ double
    [JsonIgnore] public Cell Anchor {get;}  // ↳ Definiert die Eigenschaft Anchor vom Typ Cell
    [JsonIgnore] public string Problem {get;}="Ungültige Beetform.";  // ↳ Definiert die Eigenschaft Problem vom Typ string
    public static bool Individual(PlotStyle style)=>style is PlotStyle.Oval or PlotStyle.Triangle or PlotStyle.Polygon or PlotStyle.Paint or PlotStyle.FinePaint or PlotStyle.InkBed;  // ↳ Behandelt auch frei gezeichnete Außenränder als eigene Beetkonturen.

    [JsonConstructor]  // ↳ Initialisiert eine Instanz von BedOutline
    public BedOutline(PlotStyle style,Cell[] points,int turn=0,BedSlice? slice=null)  // ↳ Ergänzt die Deklaration von BedOutline
    {  // ↳ Beginn von BedOutline
        Style=style;  // ↳ Setzt Style auf style
        Turn=turn;Slice=slice;  // ↳ Setzt Turn auf turn
        this.points=points?.ToArray()??[];  // ↳ Setzt this.points auf points?.ToArray() oder ersatzweise []
        if(turn is <0 or >3||!Individual(style)&&style!=PlotStyle.Rectangle||points==null||points.Length==0)return;  // ↳ Verlangt eine bekannte Form mit Steuerpunkten.
        bool fine=style==PlotStyle.FinePaint;  // ↳ FinePaint bewahrt die bisherige Maske in Zehntelmetern.
        bool ink=style==PlotStyle.InkBed;  // ↳ Freie Konturen bestehen aus Randpunkten in Zentimetern.
        long twice=0;  // ↳ Speichert die doppelte Fläche in Quadratzentimetern ohne Gleitkommarundung.
        if(!ink&&(fine?points.Length>FieldBrush.FineLimit||!points.All(FieldBrush.FineInside):points.Length>1024||points.Any(p=>!p.Inside)))return;  // ↳ Legt Kartenrand und Höchstzahl passend zur gespeicherten Einheit aus.
        Vector2[] rim;  // ↳ Berechnet den sichtbaren Rand stets in Weltmetern.
        if(ink){  // ↳ Prüft die geschlossene Kontur vor der Umrechnung für Darstellung und Aussaat.
            Problem=InkProblem(points,out twice);  // ↳ Lehnt Selbstschnitte auch an der automatisch geschlossenen Kante ab.
            if(Problem!="")return;  // ↳ Ungültige Ränder ergeben keine belegbaren Meter.
            rim=points.Select(c=>new Vector2(c.X/100f,c.Z/100f)).ToArray();  // ↳ Bewahrt jeden Zentimeterpunkt statt auf ein Raster zu runden.
        }else if(fine){  // ↳ Baut die scharfkantige Beetfläche direkt aus den markierten Pixeln auf.
            if(slice!=null){  // ↳ Teilt auch feine Beete nur an den bestehenden Metergrenzen.
                Problem="Diese Teilung ergibt getrennte oder zu kleine Flächen.";  // ↳ Sperrt eine ungültige Teilung beim Laden und Planen.
                if(!slice.Valid)return;  // ↳ Akzeptiert nur gültige Ausschnitte.
                Outer=new(style,points,turn);  // ↳ Bewahrt die vollständige Pixelmaske für weitere Teilungen und das Vereinen.
                if(Outer.Problem!="")return;  // ↳ Lässt keinen gültigen Ausschnitt einer ungültigen Ursprungsform zu.
                points=points.Where(p=>slice.Includes(FieldBrush.Metre(p))).ToArray();  // ↳ Schneidet nur die lokale Berechnung zu, die gespeicherte Maske bleibt vollständig.
            }  // ↳ Ende der pixelgenauen Teilung.
            if(points.Length<FieldBrush.MinFinePixels){Problem="Jedes Beet braucht mindestens 0,50 m². Male die Spur größer.";return;}  // ↳ Verlangt mindestens fünfzig Pixel je Beet und Teilfläche.
            rim=FieldBrush.Rim(points,true);  // ↳ Verbindet die äußeren Pixelkanten ohne Rundung.
            if(rim.Length<3){Problem="Schließe Löcher im Beet und verbinde die Spur entlang der Kanten.";return;}  // ↳ Verhindert überbrückte Aussparungen und getrennte Teile.
        }else if(style==PlotStyle.Paint){  // ↳ Lässt die gespeicherten Meterbeete unverändert.
            rim=FieldBrush.Rim(points);  // ↳ Stellt den abgerundeten Rand auch nach Laden und Teilen wieder her.
            if(rim.Length<3)return;  // ↳ Prüft die Bedingung (rim.Length<3)return;
        }else if(style==PlotStyle.Polygon){  // ↳ Wechselt zum Alternativzweig.
            Problem=PlotContour.Problem(points,true);  // ↳ Setzt Problem auf PlotContour.Problem(points,true)
            if(Problem!="")return;  // ↳ Beendet den Aufruf, falls Problem!=""
            rim=points.Select(c=>new Vector2(c.X,c.Z)).ToArray();  // ↳ Setzt rim auf ein Array aus points.Select(c=>new Vector2(c.X,c.Z))
        }else{  // ↳ Ende von Bedingung style==PlotStyle.Polygon
            if(points.Length!=2)return;  // ↳ Beendet den Aufruf, falls points.Length!=2
            var a=points[0];var b=points[1];  // ↳ Initialisiert a mit points[0]
            float x=Math.Min(a.X,b.X),z=Math.Min(a.Z,b.Z);  // ↳ Legt x, z vom Typ float an
            float w=Math.Abs(a.X-b.X)+1,d=Math.Abs(a.Z-b.Z)+1;  // ↳ Legt w, d vom Typ float an
            var centre=new Vector2(x+w/2,z+d/2);  // ↳ Initialisiert centre mit ein neues Objekt vom Typ Vector2
            if(style==PlotStyle.Rectangle){  // ↳ Führt den Zweig aus, wenn style==PlotStyle.Rectangle
                rim=[new(x,z),new(x+w,z),new(x+w,z+d),new(x,z+d)];  // ↳ Setzt rim auf [new(x,z),new(x+w,z),new(x+w,z+d),new(x,z…
            }else if(style==PlotStyle.Oval){  // ↳ Ende von Bedingung style==PlotStyle.Rectangle
                int steps=Math.Clamp((int)(Math.Max(w,d)*6),32,144);  // ↳ Initialisiert steps mit den begrenzten Wert aus ((int)(Math.Max(w,d)*6),32,144)
                steps+=(-steps)&3;  // ↳ Ergänzt steps um (-steps)&3
                rim=Enumerable.Range(0,steps).Select(i=>{  // ↳ Setzt rim auf ein Array aus Enumerable.Range(0,steps).Select(i=>{…
                    float angle=i*MathF.Tau/steps;  // ↳ Initialisiert angle mit i*MathF.Tau/steps
                    return centre+new Vector2(w*MathF.Cos(angle),d*MathF.Sin(angle))*.5f;  // ↳ Liefert centre+new Vector2(w*MathF.Cos(angle)…
                }).ToArray();  // ↳ Ende von anonyme Funktion
            }else if(turn%2==1){  // ↳ Ende von Bedingung style==PlotStyle.Oval
                bool right=a.X>b.X||a.X==b.X&&turn==1;  // ↳ Initialisiert right mit a.X>b.X||a.X==b.X&&turn==1
                float baseX=right?x:x+w;  // ↳ Initialisiert baseX mit je nach right entweder x oder x+w
                rim=[new(right?x+w:x,centre.Y),new(baseX,z+d),new(baseX,z)];  // ↳ Setzt rim auf [new(right?x+w:x,centre.Y),new(baseX,z+d)…
            }else{  // ↳ Ende von Bedingung turn%2==1
                bool topSide=a.Z<b.Z||a.Z==b.Z&&turn==0;  // ↳ Initialisiert topSide mit a.Z<b.Z||a.Z==b.Z&&turn==0
                float baseZ=topSide?z+d:z;  // ↳ Initialisiert baseZ mit je nach topSide entweder z+d oder z
                rim=[new(centre.X,topSide?z:z+d),new(x+w,baseZ),new(x,baseZ)];  // ↳ Setzt rim auf [new(centre.X,topSide?z:z+d),new(x+w,baseZ…
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Alternativzweig
        double factor=1;  // ↳ Initialisiert factor mit 1
        if(!fine&&slice!=null){  // ↳ Schneidet Konturen an der gewählten Teilungsgrenze zu.
            Problem="Diese Teilung ergibt getrennte oder zu kleine Flächen.";  // ↳ Setzt Problem auf "Diese Teilung ergibt getrennte oder zu…
            Outer=new(style,points,turn);  // ↳ Setzt Outer auf eine neue Instanz mit (style,points,turn)
            if(Outer.Problem!=""||!slice.Valid)return;  // ↳ Beendet den Aufruf, falls Outer.Problem!=""||!slice.Valid
            factor=Outer.Area/Surface(rim);  // ↳ Gleicht die Fläche der gezeichneten Segmente an die tatsächliche Außenfläche an.
            rim=slice.Clip(rim);  // ↳ Setzt rim auf slice.Clip(rim)
            if(rim.Length<3||rim.Distinct().Count()!=rim.Length)return;  // ↳ Beendet den Aufruf, falls rim.Length<3||rim.Distinct().Count()!…
            // Do not bridge two disconnected pieces across a concave notch.
            for(int i=0;i<rim.Length;i++){  // ↳ Wiederholt den Schritt, solange i<rim.Length
                var a=rim[i];var b=rim[(i+1)%rim.Length];  // ↳ Initialisiert a mit rim[i]
                if(!Outer.CoversSegment(a,b))return;  // ↳ Beendet den Aufruf, falls !Outer.CoversSegment(a,b)
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung slice!=null
        Rim=Array.AsReadOnly(rim);  // ↳ Setzt Rim auf Array.AsReadOnly(rim)
        var min=rim.Aggregate(Vector2.Min);  // ↳ Initialisiert min mit rim.Aggregate(Vector2.Min)
        var max=rim.Aggregate(Vector2.Max);  // ↳ Initialisiert max mit rim.Aggregate(Vector2.Max)
        Centre=(min+max)*.5f;  // ↳ Setzt Centre auf (min+max)*.5f
        int left=(int)Math.Floor(min.X+.00001f),top=(int)Math.Floor(min.Y+.00001f);  // ↳ Legt left, top vom Typ int an
        Width=(int)Math.Ceiling(max.X-.00001f)-left;Depth=(int)Math.Ceiling(max.Y-.00001f)-top;  // ↳ Setzt Width auf (int)Math.Ceiling(max.X-.00001f)-left
        Area=ink?(slice==null?twice/20000d:slice.InkArea(points)):  // ↳ Rechnet nur einmal von der exakten Fläche in Quadratmeter um.
            fine?points.Length/(double)(FieldBrush.FineScale*FieldBrush.FineScale):  // ↳ Zählt ganze Pixel statt die Fläche aus gerundeten Weltkoordinaten zu schätzen.
            style==PlotStyle.Oval&&slice==null?Math.PI*Width*Depth/4:Surface(rim)*factor;  // ↳ Erhält die vorhandene Flächenrechnung für alle bisherigen Stile.
        if(!ink&&Area<.49){Problem="Das Beet braucht eine Fläche.";return;}  // ↳ Alte Beetformen behalten ihre bisherige Flächengrenze.
        var cells=new List<Cell>();  // ↳ Initialisiert cells mit ein neues Objekt vom Typ List<Cell>
        if(ink&&slice!=null)cells.AddRange(Outer!.Cells.Where(slice.Includes));  // ↳ Die Teilung folgt ganzen Bodenmetern der ursprünglichen Kontur.
        else if(ink)InkCells(points,left,top,cells);  // ↳ Erfasst auch kleinste angeschnittene Ecken, aber keine bloße Berührung.
        else if(fine)cells.AddRange(points.Select(FieldBrush.Metre).Distinct().OrderBy(p=>p.Z).ThenBy(p=>p.X));  // ↳ Belegt jeden berührten Bodenmeter genau einmal.
        else if(style==PlotStyle.Paint&&slice==null)cells.AddRange(points.OrderBy(p=>p.Z).ThenBy(p=>p.X));  // ↳ Der bisherige Pinsel belegt bereits ganze Meter.
        else for(int z=top;z<top+Depth;z++)for(int x=left;x<left+Width;x++)  // ↳ Verarbeitet den übrigen Fall.
            if(Touches(x,z))cells.Add(new(x,z));  // ↳ Ergänzt new(x,z) in cells, falls Touches(x,z)
        if(cells.Count==0||cells.Any(c=>!c.Inside)){Problem="Das Beet muss auf die Karte passen.";return;}  // ↳ Führt den Zweig aus, wenn cells.Count==0||cells.Any(c=>!c.Inside)
        Cells=cells.AsReadOnly();  // ↳ Setzt Cells auf cells.AsReadOnly()
        // Keep Site.At on the bed even for a concave perimeter whose centre
        // falls outside it. Tasks and old save files use that cell as the ID's location.
        Anchor=cells.MinBy(c=>Vector2.DistanceSquared(Centre,new(c.X+.5f,c.Z+.5f))+  // ↳ Setzt Anchor auf cells.MinBy(c=>Vector2.DistanceSquared…
            (Contains(c.X+.5f,c.Z+.5f)?0:20000));  // ↳ Ergänzt die Argumente von cells.MinBy
        Problem=ink&&Area<.5?"Jedes Beet braucht mindestens 0,50 m². Male die Spur größer.":"";  // ↳ Zeigt die Vorschau bereits unterhalb der Mindestfläche.
    }  // ↳ Ende von BedOutline

    internal double MeanMoisture(Func<Cell,int> read){  // ↳ Das Gewicht schmaler Beetränder auf die tatsächlich belegte Fläche begrenzen.
        if(Style==PlotStyle.Paint)return Cells.Average(read);  // ↳ Ganze Meter haben dasselbe Gewicht.
        if(Style==PlotStyle.FinePaint)return points.Average(p=>read(FieldBrush.Metre(p)));  // ↳ Jeder gesetzte Zehnzentimeterpunkt zählt genau einmal.
        if(Cells.Count==1)return read(Cells[0]);  // ↳ Innerhalb einer Zelle ist keine Teilung nötig.
        var rim=Rim.ToArray();double sum=0,area=0;  // ↳ Den vorhandenen Umriss auch bei gebogenen Beeten verwenden.
        foreach(var cell in Cells){  // ↳ Nur berührte Bodenfelder betrachten.
            var part=new BedSlice(1,cell.X,cell.Z,cell.X+1,cell.Z+1);  // ↳ Dieselben Schnittkanten wie bei einer Beetaufteilung.
            double share=Style==PlotStyle.InkBed?part.InkArea(points):Surface(part.Clip(rim));  // ↳ Freihand am Zentimeteroriginal statt am Darstellungsnetz messen.
            sum+=share*read(cell);area+=share;  // ↳ Bewusst erst nach allen Anteilen runden.
        }  // ↳ Ende der Feldanteile.
        return area>0?sum/area:read(Anchor);  // ↳ Numerisch entartete Ränder erzeugen keine ungültige Reserve.
    }  // ↳ Ende der gewichteten Bodenprobe.

    readonly record struct InkEdge(Cell A,Cell B){  // ↳ Verwendet dieselben ganzzahligen Kanten für Schnittprüfung und Bodenbelegung.
        public int Left=>Math.Min(A.X,B.X);  // ↳ Westlichster Punkt in Zentimetern.
        public int Right=>Math.Max(A.X,B.X);  // ↳ Östlichster Punkt in Zentimetern.
        public int Top=>Math.Min(A.Z,B.Z);  // ↳ Nördlichster Punkt in Zentimetern.
        public int Bottom=>Math.Max(A.Z,B.Z);  // ↳ Südlichster Punkt in Zentimetern.
        public long Side(Cell p)=>(long)(B.X-A.X)*(p.Z-A.Z)-(long)(B.Z-A.Z)*(p.X-A.X);  // ↳ Das Vorzeichen bestimmt die Seite des Punktes relativ zur Kante.
    }  // ↳ Ende der gerichteten Kante.

    static string InkProblem(Cell[] ring,out long twice){  // ↳ Prüft ein einfaches Polygon und summiert seine doppelte Fläche.
        twice=0;  // ↳ Eine abgewiesene Eingabe liefert keine nutzbare Fläche.
        if(ring.Length is <3 or >FieldBrush.ContourLimit)return "Ein Beet braucht 3 bis 2.048 Randpunkte.";  // ↳ Begrenzt Aufwand und Speicher je Insel.
        const int border=Cell.Half*100;  // ↳ Ein Randpunkt darf auch auf der äußeren Kartengrenze liegen.
        if(ring.Any(p=>p.X is <-border or >border||p.Z is <-border or >border))return "Der Beetrand muss auf der Karte liegen.";  // ↳ Prüft vor jeder Koordinatenrechnung.
        if(ring.Distinct().Count()!=ring.Length)return "Der Beetrand berührt sich selbst.";  // ↳ Verhindert doppelte Ecken und Nullkanten.
        var edges=new InkEdge[ring.Length];  // ↳ Hält die Eingabereihenfolge der Originalpunkte unverändert.
        for(int i=0;i<ring.Length;i++){  // ↳ Nimmt die Schlusskante ausdrücklich in beide Prüfungen auf.
            var a=ring[i];var b=ring[(i+1)%ring.Length];var c=ring[(i+2)%ring.Length];  // ↳ Drei Ecken reichen für die Prüfung einer Kehrtwende.
            var edge=edges[i]=new InkEdge(a,b);  // ↳ Die gemeinsame Ecke benachbarter Kanten ist erlaubt.
            if(edge.Side(c)==0&&(a.X-b.X)*(c.X-b.X)+(a.Z-b.Z)*(c.Z-b.Z)>0)return "Zwei Randstücke überdecken sich.";  // ↳ Verhindert die Rückkehr auf derselben Kante.
            twice+=(long)a.X*b.Z-(long)b.X*a.Z;  // ↳ Gaußsche Flächenformel in den ursprünglichen Zentimetern.
        }  // ↳ Ende der Flächensumme.
        Array.Sort(edges,(a,b)=>a.Left.CompareTo(b.Left));  // ↳ Vergleicht nur Kanten mit überlappender Ausdehnung in Ostrichtung.
        for(int i=0;i<edges.Length;i++){  // ↳ Jede nicht benachbarte Kantenkombination kommt höchstens einmal vor.
            var e=edges[i];  // ↳ Legt die erste Strecke fest.
            for(int j=i+1;j<edges.Length&&edges[j].Left<=e.Right;j++){  // ↳ Östlich gelegene Kanten können die Strecke nicht mehr schneiden.
                var f=edges[j];  // ↳ Wählt einen möglichen Schnittpartner.
                if(e.Bottom<f.Top||f.Bottom<e.Top||e.A==f.A||e.A==f.B||e.B==f.A||e.B==f.B)continue;  // ↳ Überspringt getrennte Höhenbereiche und direkte Nachbarkanten.
                if(e.Side(f.A)*e.Side(f.B)<=0&&f.Side(e.A)*f.Side(e.B)<=0)return "Der Beetrand kreuzt oder berührt sich selbst.";  // ↳ Auch eine Ecke im Inneren einer fremden Kante ist unzulässig.
            }  // ↳ Ende der möglichen Schnittpartner.
        }  // ↳ Ende der Schnittprüfung.
        twice=Math.Abs(twice);  // ↳ Die Zeichnungsrichtung verändert die Größe nicht.
        return twice==0?"Das Beet braucht eine Fläche.":"";  // ↳ Eine reine Linie ist kein Beet.
    }  // ↳ Ende der Polygonprüfung.

    void InkCells(Cell[] ring,int left,int top,List<Cell> cells){  // ↳ Belegt einen Bodenmeter nur bei echter Flächenüberschneidung.
        List<InkEdge> row=[];  // ↳ Hält nur die Kanten der laufenden Meterzeile.
        for(int z=top;z<top+Depth;z++){  // ↳ Erfasst die Zeilen von Norden nach Süden.
            row.Clear();int middle=z*100+50;  // ↳ Die Zeilenmitte liegt 50 cm vom Rand entfernt.
            for(int i=0;i<ring.Length;i++){  // ↳ Prüft den Höhenbereich jeder Kante einmal pro Zeile.
                var edge=new InkEdge(ring[i],ring[(i+1)%ring.Length]);  // ↳ Bezieht die abschließende Strecke mit ein.
                if(edge.Top<middle+50&&edge.Bottom>middle-50)row.Add(edge);  // ↳ Eine Kante auf dem Zeilenrand besitzt dort keine Fläche.
            }  // ↳ Ende der Zeilenauswahl.
            for(int x=left;x<left+Width;x++){  // ↳ Prüft alle Meter im Begrenzungsrechteck.
                Cell centre=new(x*100+50,middle);bool inside=false;  // ↳ Die Mittelpunktprobe erkennt vollständig überdeckte Meter.
                foreach(var e in row){  // ↳ Eine Kante kann den offenen Meter auch ganz knapp an einer Ecke schneiden.
                    long side=e.Side(centre);  // ↳ Misst den seitlichen Abstand im Maßstab der Kantenlänge.
                    if(e.Left<centre.X+50&&e.Right>centre.X-50&&Math.Abs(side)<50L*(Math.Abs(e.B.X-e.A.X)+Math.Abs(e.B.Z-e.A.Z))){  // ↳ Strenge Trennachsenprüfung lässt reine Tangenten frei.
                        inside=true;break;  // ↳ Ein Randstück im Inneren garantiert eine positive Fläche.
                    }  // ↳ Ende des Kantenschnitts.
                    if((e.A.Z>middle)!=(e.B.Z>middle)&&(side>0)==(e.B.Z>e.A.Z))inside=!inside;  // ↳ Zählt Strahlschnitte nach Osten ohne doppelte Ecktreffer.
                }  // ↳ Ende der Mittelpunktprobe.
                if(inside)cells.Add(new(x,z));  // ↳ Speichert jeden belegten Meter genau einmal.
            }  // ↳ Ende der Meterzeile.
        }  // ↳ Ende der Bodenbelegung.
    }  // ↳ Ende der exakten Schnittprüfung.

    public bool Contains(float x,float z){  // ↳ Definiert Contains mit Rückgabetyp bool
        bool inside=false;  // ↳ Initialisiert inside mit false
        for(int i=0,j=Rim.Count-1;i<Rim.Count;j=i++){  // ↳ Wiederholt den Schritt, solange i<Rim.Count
            var a=Rim[i];var b=Rim[j];  // ↳ Initialisiert a mit Rim[i]
            if((a.Y>z)!=(b.Y>z)&&x<a.X+(b.X-a.X)*(z-a.Y)/(b.Y-a.Y))inside=!inside;  // ↳ Setzt inside auf !inside, falls (a.Y>z)!=(b.Y>z)&&x<a.X+(b.X-a.X)*(z-a.Y…
        }  // ↳ Ende von Zählschleife
        return inside;  // ↳ Liefert inside
    }  // ↳ Ende von Contains

    // Match the building grid. Reserve a cell if its interior cuts an edge,
    // or if it lies entirely inside. A tangent alone never blocks a path.
    bool Touches(int x,int z){  // ↳ Definiert Touches mit Rückgabetyp bool
        if(Contains(x+.5f,z+.5f))return true;  // ↳ Liefert true, falls Contains(x+.5f,z+.5f)
        static bool Clip(float from,float step,float origin,ref float lo,ref float hi){  // ↳ Definiert die lokale Funktion Clip
            const float pad=.00001f;  // ↳ Initialisiert pad mit .00001f
            float a=origin+pad-from,b=origin+1-pad-from;  // ↳ Legt a, b vom Typ float an
            if(step==0)return a<=0&&b>=0;  // ↳ Liefert a<=0&&b>=0, falls step==0
            lo=Math.Max(lo,Math.Min(a/step,b/step));hi=Math.Min(hi,Math.Max(a/step,b/step));  // ↳ Setzt lo auf den größeren Wert aus (lo,Math.Min(a/step,b/step))
            return lo<=hi;  // ↳ Liefert lo<=hi
        }  // ↳ Ende von Clip
        for(int i=0,j=Rim.Count-1;i<Rim.Count;j=i++){  // ↳ Wiederholt den Schritt, solange i<Rim.Count
            var a=Rim[i];var d=Rim[j]-a;  // ↳ Initialisiert a mit Rim[i]
            float lo=0,hi=1;  // ↳ Legt lo, hi vom Typ float an
            if(Clip(a.X,d.X,x,ref lo,ref hi)&&Clip(a.Y,d.Y,z,ref lo,ref hi))return true;  // ↳ Liefert true, falls Clip(a.X,d.X,x,ref lo,ref hi)&&Clip(a.Y…
        }  // ↳ Ende von Zählschleife
        return false;  // ↳ Liefert false
    }  // ↳ Ende von Touches

    public float DistanceToRim(float x,float z){  // ↳ Definiert DistanceToRim mit Rückgabetyp float
        float best=float.MaxValue;  // ↳ Initialisiert best mit float.MaxValue
        var point=new Vector2(x,z);  // ↳ Initialisiert point mit ein neues Objekt vom Typ Vector2
        for(int i=0,j=Rim.Count-1;i<Rim.Count;j=i++){  // ↳ Wiederholt den Schritt, solange i<Rim.Count
            var a=Rim[i];var d=Rim[j]-a;  // ↳ Initialisiert a mit Rim[i]
            float t=Math.Clamp(Vector2.Dot(point-a,d)/d.LengthSquared(),0,1);  // ↳ Initialisiert t mit den begrenzten Wert aus (Vector2.Dot(point-a,d)/d.LengthSquared()…
            best=Math.Min(best,Vector2.DistanceSquared(point,a+t*d));  // ↳ Setzt best auf den kleineren Wert aus (best,Vector2.DistanceSquared(point,a+t*d)…
        }  // ↳ Ende von Zählschleife
        return MathF.Sqrt(best);  // ↳ Liefert MathF.Sqrt(best)
    }  // ↳ Ende von DistanceToRim
}  // ↳ Ende von BedOutline

// Divide horizontal spans in proportion to their length. The same stable
// world positions serve preview, local climate and the 3D crop layer.
public sealed partial class BedOutline  // ↳ Definiert die Klasse BedOutline
{  // ↳ Beginn von BedOutline
    IReadOnlyList<Vector2>? lastRoots;  // ↳ Legt lastRoots vom Typ IReadOnlyList<Vector2>? an
    public IReadOnlyList<Vector2> Roots(int count){  // ↳ Verteilt die vorgegebene Wurzelzahl innerhalb der nutzbaren Kontur.
        if(lastRoots is {} saved&&saved.Count==count)return saved;  // ↳ Liefert saved, falls lastRoots is {} saved&&saved.Count=…
        if(count<1||Problem!="")throw new ArgumentOutOfRangeException(nameof(count));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls count<1||Problem!=""
        float low=Rim.Min(p=>p.Y),high=Rim.Max(p=>p.Y);  // ↳ Legt low, high vom Typ float an
        int rows=Math.Clamp((int)Math.Round((high-low)*Math.Sqrt(count/Area)),1,count);  // ↳ Initialisiert rows mit den begrenzten Wert aus ((int)Math.Round((high-low)*Math.Sqrt…
        var spans=new List<(float from,float width,float z)>();  // ↳ Initialisiert spans mit ein neues Objekt vom Typ List<(float from,float width,float z)>
        var xs=new List<float>();  // ↳ Initialisiert xs mit ein neues Objekt vom Typ List<float>
        for(int row=0;row<rows;row++){  // ↳ Wiederholt den Schritt, solange row<rows
            float z=low+(row+.5f)*(high-low)/rows;  // ↳ Initialisiert z mit low+(row+.5f)*(high-low)/rows
            xs.Clear();  // ↳ Leert xs
            for(int i=0;i<Rim.Count;i++){  // ↳ Wiederholt den Schritt, solange i<Rim.Count
                var a=Rim[i];var b=Rim[(i+1)%Rim.Count];  // ↳ Initialisiert a mit Rim[i]
                if((a.Y>z)!=(b.Y>z))xs.Add(a.X+(z-a.Y)*(b.X-a.X)/(b.Y-a.Y));  // ↳ Ergänzt a.X+(z-a.Y)*(b.X-a.X)/(b.Y-a.Y) in xs, falls (a.Y>z)!=(b.Y>z)
            }  // ↳ Ende von Zählschleife
            xs.Sort();  // ↳ Ruft xs.Sort auf
            for(int i=1;i<xs.Count;i+=2)  // ↳ Wiederholt den Schritt, solange i<xs.Count
                if(xs[i]>xs[i-1])spans.Add((xs[i-1],xs[i]-xs[i-1],z));  // ↳ Ergänzt (xs[i-1],xs[i]-xs[i-1],z) in spans, falls xs[i]>xs[i-1]
        }  // ↳ Ende von Zählschleife
        var result=new Vector2[count];  // ↳ Initialisiert result mit new Vector2[count]
        double total=spans.Sum(a=>(double)a.width),sum=0;  // ↳ Legt total, sum vom Typ double an
        int first=0;  // ↳ Initialisiert first mit 0
        foreach(var (from,width,z) in spans){  // ↳ Setzt Roots fort
            sum+=width;  // ↳ Ergänzt sum um width
            int end=(int)Math.Round(count*sum/total);  // ↳ Rundet den kumulierten Anteil. Die letzte Reihe übernimmt den Rundungsrest.
            for(int i=first;i<end;i++)  // ↳ Wiederholt den Schritt, solange i<end
                result[i]=new(from+width*(i-first+.5f)/(end-first),z);  // ↳ Setzt result[i] auf eine neue Instanz mit (from+width*(i-first+.5f)/(end-first),z)
            first=end;  // ↳ Setzt first auf end
        }  // ↳ Ende von Roots
        return lastRoots=Array.AsReadOnly(result);  // ↳ Liefert lastRoots=Array.AsReadOnly(result)
    }  // ↳ Ende von Roots
}  // ↳ Ende von BedOutline
