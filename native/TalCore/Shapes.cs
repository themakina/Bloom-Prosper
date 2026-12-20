namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// FinePaint speichert Zehntelmeter und InkBed die Randpunkte in Zentimetern. Das reguläre Raster zählt Meter.
public enum PlotStyle { Rectangle, Stroke, Outline, Corners, Marks, Oval, Triangle, Polygon, Paint, FinePaint, InkBed }  // ↳ Hängt den Pinsel nach den bestehenden Werten an, damit ältere Vorlagen gültig bleiben.
public static class Shapes  // ↳ Definiert die Klasse Shapes
{  // ↳ Beginn von Shapes
    static IEnumerable<Cell> Segment(Cell from,Cell to)  // ↳ Definiert Segment mit Rückgabetyp IEnumerable<Cell>
    {  // ↳ Beginn von Segment
        int dx=to.X-from.X,dz=to.Z-from.Z,n=Math.Max(Math.Abs(dx),Math.Abs(dz));  // ↳ Legt dx, dz, n vom Typ int an
        if(n==0){yield return from;yield break;}  // ↳ Führt den Zweig aus, wenn n==0
        for(int i=0;i<=n;i++)  // ↳ Wiederholt den Schritt, solange i<=n
            yield return new((int)Math.Round(((long)from.X*n+(long)dx*i)/(double)n),  // ↳ Gibt new((int)Math.Round(((long)from.X*n+(long… als nächsten Wert aus
                (int)Math.Round(((long)from.Z*n+(long)dz*i)/(double)n));  // ↳ Übergibt (int)Math.Round(((long)from.Z*n+(long)dz*i…
    }  // ↳ Ende von Segment

    // The control point is a handle, not a waypoint. Each sample interval is < 1 cell on both axes.
    public static List<Cell> Bend(Cell start,Cell control,Cell end)  // ↳ Definiert Bend mit Rückgabetyp List<Cell>
    {  // ↳ Beginn von Bend
        if(!start.Inside||!control.Inside||!end.Inside)return [];  // ↳ Liefert [], falls !start.Inside||!control.Inside||!end…
        static int Span(Cell a,Cell b)=>Math.Max(Math.Abs(a.X-b.X),Math.Abs(a.Z-b.Z));  // ↳ Definiert die lokale Funktion Span
        int n=Math.Max(1,2*Math.Max(Span(start,control),Span(control,end)));  // ↳ Initialisiert n mit den größeren Wert aus (1,2*Math.Max(Span(start,control),Span…
        List<Cell> line=[];  // ↳ Initialisiert line mit []
        for(int i=0;i<=n;i++){  // ↳ Wiederholt den Schritt, solange i<=n
            int u=n-i;  // ↳ Initialisiert u mit n-i
            int Axis(int a,int b,int c)=>(int)Math.Round((u*u*a+2*i*u*b+i*i*c)/(double)(n*n));  // ↳ Definiert die lokale Funktion Axis
            Cell p=new(Axis(start.X,control.X,end.X),Axis(start.Z,control.Z,end.Z));  // ↳ Initialisiert p mit eine neue Instanz mit (Axis(start.X,control.X,end.X),Axis(start…
            if(line.Count==0||line[^1]!=p)line.Add(p);  // ↳ Ergänzt p in line, falls line.Count==0||line[^1]!=p
        }  // ↳ Ende von Zählschleife
        return line;  // ↳ Liefert line
    }  // ↳ Ende von Bend

    // Wider strokes stamp a square brush. Even widths extend to the positive side.
    // Keep cells crossing a property edge so the purchase fails as a whole.
    public static List<Cell> Trail(IReadOnlyList<Cell> points,int width=1)  // ↳ Definiert Trail mit Rückgabetyp List<Cell>
    {  // ↳ Beginn von Trail
        if(width is <1 or >5||points.Count==0||points.Any(p=>!p.Inside))return [];  // ↳ Liefert [], falls width is <1 or >5||points.Count=…
        var path=new List<Cell>();var seen=new HashSet<Cell>();  // ↳ Initialisiert path mit ein neues Objekt vom Typ List<Cell>
        int off=(width-1)/2;  // ↳ Initialisiert off mit (width-1)/2
        for(int i=0;i<points.Count;i++)  // ↳ Wiederholt den Schritt, solange i<points.Count
            foreach(var p in Segment(points[Math.Max(0,i-1)],points[i]))  // ↳ Verarbeitet jedes p aus Segment(points[Math.Max(0,i-1)],points[i])
                for(int dz=0;dz<width;dz++)for(int dx=0;dx<width;dx++)  // ↳ Wiederholt den Schritt, solange dz<width
                    if(seen.Add(p.Offset(dx-off,dz-off)))path.Add(p.Offset(dx-off,dz-off));  // ↳ Ergänzt p.Offset(dx-off,dz-off) in path, falls seen.Add(p.Offset(dx-off,dz-off))
        return path;  // ↳ Liefert path
    }  // ↳ Ende von Trail

    // Shared metre coverage for selecting existing beds or filling a new plot grid.
    // Copy the contour before closing it. Repainting must not mutate the input stream.
    public static HashSet<Cell> Coverage(IReadOnlyList<Cell> points,PlotStyle style){  // ↳ Definiert Coverage mit Rückgabetyp HashSet<Cell>
        if(points.Count==0||points.Any(p=>!p.Inside)||!Enum.IsDefined(style))return [];  // ↳ Liefert [], falls points.Count==0||points.Any(p=>!p.Inside…
        if(style==PlotStyle.Corners||BedOutline.Individual(style))return [];  // ↳ Liefert [], falls style==PlotStyle.Corners||BedOutline…
        if(style==PlotStyle.Marks)return points.ToHashSet(); // Corner plans belong to Beds, not brush selection.  // ↳ Liefert points.ToHashSet(), falls style==PlotStyle.Marks
        var ring=points.ToList();  // ↳ Initialisiert ring mit eine Liste aus points
        HashSet<Cell> blocks=[];  // ↳ Initialisiert blocks mit []
        if(style==PlotStyle.Rectangle){  // ↳ Führt den Zweig aus, wenn style==PlotStyle.Rectangle
            Cell a=ring[0],b=ring[^1];  // ↳ Legt a, b vom Typ Cell an
            for(int z=Math.Min(a.Z,b.Z);z<=Math.Max(a.Z,b.Z);z++)  // ↳ Wiederholt den Schritt, solange z<=Math.Max(a.Z,b.Z)
                for(int x=Math.Min(a.X,b.X);x<=Math.Max(a.X,b.X);x++)blocks.Add(new(x,z));  // ↳ Wiederholt den Schritt, solange x<=Math.Max(a.X,b.X)
        }else{  // ↳ Ende von Bedingung style==PlotStyle.Rectangle
            if(style==PlotStyle.Outline&&ring.Count>2&&ring[^1]!=ring[0])ring.Add(ring[0]);  // ↳ Ergänzt ring[0] in ring, falls style==PlotStyle.Outline&&ring…
            blocks.UnionWith(Trail(ring));  // ↳ Ruft blocks.UnionWith mit Trail(ring) auf
            if(style==PlotStyle.Outline&&ring.Count>3){  // ↳ Führt den Zweig aus, wenn style==PlotStyle.Outline&&ring.Count>3
                int max=ring.Max(p=>p.Z);  // ↳ Initialisiert max mit ring.Max(p=>p.Z)
                for(int z=ring.Min(p=>p.Z);z<max;z++){  // ↳ Wiederholt den Schritt, solange z<max
                    List<double> at=[];  // ↳ Initialisiert at mit []
                    for(int i=1;i<ring.Count;i++){  // ↳ Wiederholt den Schritt, solange i<ring.Count
                        var a=ring[i-1];var b=ring[i];  // ↳ Initialisiert a mit ring[i-1]
                        if((a.Z>z)!=(b.Z>z))at.Add(a.X+(double)(z-a.Z)*(b.X-a.X)/(b.Z-a.Z));  // ↳ Ergänzt a.X+(double)(z-a.Z)*(b.X-a.X)/(b… in at, falls (a.Z>z)!=(b.Z>z)
                    }  // ↳ Ende von Zählschleife
                    at.Sort();  // ↳ Ruft at.Sort auf
                    for(int i=0;i+1<at.Count;i+=2)  // ↳ Wiederholt den Schritt, solange i+1<at.Count
                        for(int x=(int)Math.Ceiling(at[i]);x<=at[i+1];x++)blocks.Add(new(x,z));  // ↳ Wiederholt den Schritt, solange x<=at[i+1]
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung style==PlotStyle.Outline&&ring…
        }  // ↳ Ende von Alternativzweig
        return blocks;  // ↳ Liefert blocks
    }  // ↳ Ende von Coverage

    // Close the hand-drawn contour on release. Even-odd fill also handles concave shapes.
    // Use the contour cells themselves as a border, so thin strokes and single clicks still work.
    public static List<Cell> Beds(IReadOnlyList<Cell> points,PlotStyle style,bool align=true,int rowGap=0,int bedGap=0,bool across=false)  // ↳ Definiert Beds mit Rückgabetyp List<Cell>
    {  // ↳ Beginn von Beds
        if(points.Count==0||points.Any(p=>!p.Inside))return [];  // ↳ Liefert [], falls points.Count==0||points.Any(p=>!p.Inside…
        if(rowGap is <0 or >4||bedGap is <0 or >4)return [];  // ↳ Liefert [], falls rowGap is <0 or >4||bedGap is <0 or >4
        int sx=2+(across?rowGap:bedGap),sz=2+(across?bedGap:rowGap);  // ↳ Legt sx, sz vom Typ int an
        int ox=align?0:points[0].X,oz=align?0:points[0].Z;  // ↳ Legt ox, oz vom Typ int an
        if(style==PlotStyle.Corners)return PlotContour.Fill(points,sx,sz,ox,oz);  // ↳ Liefert PlotContour.Fill(points,sx,sz,ox,oz), falls style==PlotStyle.Corners
        if(BedOutline.Individual(style))return [];  // ↳ Liefert [], falls BedOutline.Individual(style)
        var ring=new List<Cell>();  // ↳ Initialisiert ring mit ein neues Objekt vom Typ List<Cell>
        foreach(var p in points){  // ↳ Verarbeitet jedes p aus points
            Cell q=new((int)Math.Floor((p.X-ox)/(double)sx),(int)Math.Floor((p.Z-oz)/(double)sz));  // ↳ Initialisiert q mit eine neue Instanz mit ((int)Math.Floor((p.X-ox)/(double)sx),(int…
            if(ring.Count==0||ring[^1]!=q)ring.Add(q);  // ↳ Ergänzt q in ring, falls ring.Count==0||ring[^1]!=q
        }  // ↳ Ende von Schleife über points
        var blocks=Coverage(ring,style);  // ↳ Initialisiert blocks mit Coverage(ring,style)
        var rows=blocks.GroupBy(p=>p.Z).OrderBy(g=>g.Key);  // ↳ Initialisiert rows mit blocks.GroupBy(p=>p.Z).OrderBy(g=>g.Key)
        List<Cell> result=[];bool reverse=false;  // ↳ Initialisiert result mit []
        foreach(var row in rows){  // ↳ Verarbeitet jedes row aus rows
            foreach(var p in row.OrderBy(q=>reverse?-q.X:q.X))result.Add(new(sx*p.X+ox,sz*p.Z+oz));  // ↳ Verarbeitet jedes p aus row.OrderBy(q=>reverse?-q.X:q.X)
            reverse=!reverse;  // ↳ Setzt reverse auf !reverse
        }  // ↳ Ende von Schleife über rows
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Beds
}  // ↳ Ende von Shapes

public sealed record BedDraft(List<Cell> Ready,List<Cell> Skipped,string Hint)  // ↳ Definiert den Datensatz BedDraft
{  // ↳ Beginn von BedDraft
    public BedOutline? Form {get;init;}  // ↳ Definiert die Eigenschaft Form vom Typ BedOutline?
    public BedOutline[]? Painted {get;init;}  // ↳ Ein freier Strich kann getrennte Flächen hinterlassen.
    public double Area=>Painted?.Sum(b=>b.Area)??Form?.Area??4*Ready.Count;  // ↳ Rechnet alle tatsächlich gezeichneten Flächen zusammen.
}  // ↳ Ende von BedDraft

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int WorkLimit=128;  // ↳ Initialisiert WorkLimit mit 128
    public BedDraft InspectBeds(IEnumerable<Cell> cells)  // ↳ Definiert InspectBeds mit Rückgabetyp BedDraft
    {  // ↳ Beginn von InspectBeds
        List<Cell> ready=[],skipped=[];  // ↳ Legt ready, skipped vom Typ List<Cell> an
        var blocked=S.Sites.SelectMany(b=>b.Cells()).ToHashSet();  // ↳ Initialisiert blocked mit S.Sites.SelectMany(b=>b.Cells()).ToHashSet…
        blocked.UnionWith(S.Sites.Where(b=>b.Entrance).Select(b=>b.Door));  // ↳ Ruft blocked.UnionWith auf
        foreach(var j in Player.Jobs.Where(j=>j.Tool=="hoe"))  // ↳ Verarbeitet jedes j aus Player.Jobs.Where(j=>j.Tool=="hoe")
            blocked.UnionWith(j.BedSite(0).Cells());  // ↳ Ruft blocked.UnionWith mit j.BedSite(0).Cells() auf
        var owned=S.Land.Where(p=>p.Owner==0).Select(p=>p.Key).ToHashSet();  // ↳ Initialisiert owned mit S.Land.Where(p=>p.Owner==0).Select(p=>p…
        bool other=ExclusiveVisit(Player.Jobs);  // ↳ Dieselbe Sperre gilt für Einzelbeete und gezeichnete Reihen.
        var origin=Home.Door;  // ↳ Initialisiert origin mit Home.Door
        string why="";  // ↳ Initialisiert why mit ""
        foreach(var p in cells.Distinct()){  // ↳ Verarbeitet jedes p aus cells.Distinct()
            var footprint=new Site(0,"bed",p,0,0);  // ↳ Initialisiert footprint mit ein neues Objekt vom Typ Site
            if(other)why="Erst den aktuellen Besuch abschließen.";  // ↳ Setzt why auf "Erst den aktuellen Besuch abschließen.", falls other
            else if(Player.Jobs.Count+ready.Count>=WorkLimit)why="Die Auftragsliste ist voll.";  // ↳ Sonst gilt die Bedingung Player.Jobs.Count+ready.Count>=WorkLimit
            else if(!p.Inside||footprint.Cells().Any(c=>!c.Inside||!owned.Contains(Plot(c))))why="Außerhalb deines Hofs. Wähle die Wiese am Haus.";  // ↳ Auch im Raster bekommt eine abgelehnte Fläche einen nächsten Schritt.
            else if(!Level(footprint))why="Hier zuerst eine ebene Fläche schaffen.";  // ↳ Sonst gilt die Bedingung !Level(footprint)
            else if(footprint.Cells().Any(blocked.Contains))why="Belegt oder vor einem Eingang.";  // ↳ Sonst gilt die Bedingung footprint.Cells().Any(blocked.Contains)
            else if(!Map.Connected(origin,[p]))why="Kein Zugang zu dieser Fläche.";  // ↳ Sonst gilt die Bedingung !Map.Connected(origin,[p])
            else{  // ↳ Führt den Alternativzweig aus
                ready.Add(p);blocked.UnionWith(footprint.Cells());continue;  // ↳ Ergänzt p in ready
            }  // ↳ Ende von Alternativzweig
            skipped.Add(p);  // ↳ Ergänzt p in skipped
        }  // ↳ Ende von Schleife über cells.Distinct()
        return new(ready,skipped,why);  // ↳ Liefert eine neue Instanz mit (ready,skipped,why)
    }  // ↳ Ende von InspectBeds

    public BedDraft InspectForm(BedOutline form){  // ↳ Definiert InspectForm mit Rückgabetyp BedDraft
        if(form.Problem!="")return new([],[],form.Problem);  // ↳ Liefert eine neue Instanz mit ([],[],form.Problem), falls form.Problem!=""
        var site=new Site(0,"bed",form.Anchor,0,0){Form=form};  // ↳ Initialisiert site mit ein neues Objekt vom Typ Site
        bool follow=(form.Style is PlotStyle.Paint or PlotStyle.FinePaint or PlotStyle.InkBed)&&Player.Jobs.Count>0&&Player.Jobs.All(j=>j.Tool=="hoe")&&Helper.Jobs.Count==0;  // ↳ Erlaubt weitere Pinselaufträge für eine laufende Beetfolge.
        string hint=Busy&&!follow?"Schließe zuerst die laufenden Arbeiten ab.":"";  // ↳ Erlaubt Folgestriche während der reinen Beetarbeit.
        if(follow&&Player.Jobs.SelectMany(j=>j.BedSite(0).Cells()).Any(site.Has))hint="Hier ist bereits ein Beet geplant. Radiere die Überschneidung aus.";  // ↳ Prüft die Bedingung (follow&&Player.Jobs.SelectMany(j=>j.BedSite(0).…
        if(hint==""){  // ↳ Führt den Zweig aus, wenn hint==""
            var check=CheckSite(site);  // ↳ Initialisiert check mit CheckSite(site)
            if(!check.Ok)hint=check.Message;  // ↳ Setzt hint auf check.Message, falls !check.Ok
        }  // ↳ Ende von Bedingung hint==""
        return hint==""?new([site.At],[],""){Form=form}:new([], [site.At],hint){Form=form};  // ↳ Liefert je nach hint=="" entweder new([site.At],[]… oder new([], [site.At]…
    }  // ↳ Ende von InspectForm

    public Bloom.Result PrepareBeds(IReadOnlyList<Cell> points,PlotStyle style,bool align=true,int rowGap=0,int bedGap=0,bool across=false,bool raised=false,int turn=0)  // ↳ Definiert PrepareBeds mit Rückgabetyp Bloom.Result
    {  // ↳ Beginn von PrepareBeds
        if(style==PlotStyle.Paint)return PreparePaint(InspectPaint(points),raised);  // ↳ Erstellt Aufträge aus der gerundeten Meterkontur.
        if(style==PlotStyle.FinePaint)return PreparePaint(InspectFinePaint(points),raised);  // ↳ Erstellt Aufträge aus derselben Pixelmaske wie die Anzeige.
        if(style==PlotStyle.InkBed)return PreparePaint(InspectInk(points),raised);  // ↳ Prüft die freien Konturen auch unmittelbar vor dem Auftrag erneut.
        if(BedOutline.Individual(style)){  // ↳ Führt den Zweig aus, wenn BedOutline.Individual(style)
            var form=new BedOutline(style,points.ToArray(),turn);  // ↳ Initialisiert form mit ein neues Objekt vom Typ BedOutline
            var draft=InspectForm(form);  // ↳ Initialisiert draft mit InspectForm(form)
            if(draft.Ready.Count!=1)return Bloom.Result.No(draft.Hint);  // ↳ Liefert Bloom.Result.No(draft.Hint), falls draft.Ready.Count!=1
            Player.Jobs.Add(new("hoe",form.Anchor){Raised=raised,Form=form});  // ↳ Ergänzt new("hoe",form.Anchor){Raised… in Player.Jobs
            return Bloom.Result.Yes($"Ein Beet mit {form.Area:0.##} m² geplant.");  // ↳ Liefert Bloom.Result.Yes($"Ein Beet mit {form…
        }  // ↳ Ende von Bedingung BedOutline.Individual(style)
        if(style==PlotStyle.Corners&&PlotContour.Problem(points,true) is {Length:>0} error)return Bloom.Result.No(error);  // ↳ Liefert Bloom.Result.No(error), falls style==PlotStyle.Corners&&PlotContour…
        var plan=InspectBeds(Shapes.Beds(points,style,align,rowGap,bedGap,across));  // ↳ Initialisiert plan mit InspectBeds(Shapes.Beds(points,style,align…
        if(plan.Ready.Count==0)return Bloom.Result.No(plan.Hint==""?"Zeichne auf der Wiese.":plan.Hint);  // ↳ Liefert Bloom.Result.No(plan.Hint==""?"Zeichne auf…, falls plan.Ready.Count==0
        foreach(var p in plan.Ready)Player.Jobs.Add(new("hoe",p){Raised=raised});  // ↳ Verarbeitet jedes p aus plan.Ready
        return Bloom.Result.Yes($"{plan.Area} m² Garten geplant"+(plan.Skipped.Count>0?$"   ·   {plan.Skipped.Count} ausgelassen":""));  // ↳ Liefert Bloom.Result.Yes($"{plan.Area} m² Garten…
    }  // ↳ Ende von PrepareBeds

    public Bloom.Result ChangeBed(int id,bool raised){  // ↳ Definiert ChangeBed mit Rückgabetyp Bloom.Result
        int index=S.Sites.FindIndex(b=>b.Id==id&&b.Owner==0&&b.Kind=="bed");  // ↳ Initialisiert index mit S.Sites.FindIndex(b=>b.Id==id&&b.Owner=…
        if(index<0||F.Find(id)==null)return Bloom.Result.No("Wähle ein eigenes Freilandbeet.");  // ↳ Liefert Bloom.Result.No("Wähle ein eigenes…, falls index<0||F.Find(id)==null
        var bed=S.Sites[index];  // ↳ Der Rahmen gehört allen Bereichen dieser Beetnummer.
        if(Busy||S.Sites.Any(part=>part.BedNumber==bed.BedNumber&&AssignedWorker(part.Id)!=null))  // ↳ Personal kann auch auf einem anderen Teil desselben Beets eingeteilt sein.
            return Bloom.Result.No("Schließe zuerst die laufenden Arbeiten ab.");  // ↳ Lässt die gemeinsame Bauart und alle Aufträge bestehen.
        if(bed.Raised==raised)return Bloom.Result.No("Das Beet hat diese Bauart bereits.");  // ↳ Liefert Bloom.Result.No("Das Beet hat diese Bauart…, falls bed.Raised==raised
        // The footprint, route, crop, trial and water history all retain their IDs.
        for(int i=0;i<S.Sites.Count;i++)if(S.Sites[i].BedNumber==bed.BedNumber)S.Sites[i]=S.Sites[i] with{Raised=raised};  // ↳ Wiederholt den Schritt, solange i<S.Sites.Count
        Revision++;  // ↳ Erhöht Revision um eins
        return Bloom.Result.Yes(raised?"Zum Hochbeet umgebaut.":"Das Beet ist wieder ebenerdig.");  // ↳ Liefert Bloom.Result.Yes(raised?"Zum Hochbeet…
    }  // ↳ Ende von ChangeBed
}  // ↳ Ende von Valley
