namespace Tal;

// Brush coordinates always refer to actual metre cells, including on the negative side of the farm.
public enum PlotStyle { Rectangle, Stroke, Outline, Corners, Marks, Oval, Triangle, Polygon }
public static class Shapes
{
    static IEnumerable<Cell> Segment(Cell from,Cell to)
    {
        int dx=to.X-from.X,dz=to.Z-from.Z,n=Math.Max(Math.Abs(dx),Math.Abs(dz));
        if(n==0){yield return from;yield break;}
        for(int i=0;i<=n;i++)
            yield return new((int)Math.Round(((long)from.X*n+(long)dx*i)/(double)n),
                (int)Math.Round(((long)from.Z*n+(long)dz*i)/(double)n));
    }

    // The control point is a handle, not a waypoint. Each sample interval is < 1 cell on both axes.
    public static List<Cell> Bend(Cell start,Cell control,Cell end)
    {
        if(!start.Inside||!control.Inside||!end.Inside)return [];
        static int Span(Cell a,Cell b)=>Math.Max(Math.Abs(a.X-b.X),Math.Abs(a.Z-b.Z));
        int n=Math.Max(1,2*Math.Max(Span(start,control),Span(control,end)));
        List<Cell> line=[];
        for(int i=0;i<=n;i++){
            int u=n-i;
            int Axis(int a,int b,int c)=>(int)Math.Round((u*u*a+2*i*u*b+i*i*c)/(double)(n*n));
            Cell p=new(Axis(start.X,control.X,end.X),Axis(start.Z,control.Z,end.Z));
            if(line.Count==0||line[^1]!=p)line.Add(p);
        }
        return line;
    }

    // Wider strokes stamp a square brush. Even widths extend to the positive side.
    // Keep cells crossing a property edge so the purchase fails as a whole.
    public static List<Cell> Trail(IReadOnlyList<Cell> points,int width=1)
    {
        if(width is <1 or >5||points.Count==0||points.Any(p=>!p.Inside))return [];
        var path=new List<Cell>();var seen=new HashSet<Cell>();
        int off=(width-1)/2;
        for(int i=0;i<points.Count;i++)
            foreach(var p in Segment(points[Math.Max(0,i-1)],points[i]))
                for(int dz=0;dz<width;dz++)for(int dx=0;dx<width;dx++)
                    if(seen.Add(p.Offset(dx-off,dz-off)))path.Add(p.Offset(dx-off,dz-off));
        return path;
    }

    // Shared metre coverage for selecting existing beds or filling a new plot grid.
    // Copy the contour before closing it. Repainting must not mutate the input stream.
    public static HashSet<Cell> Coverage(IReadOnlyList<Cell> points,PlotStyle style){
        if(points.Count==0||points.Any(p=>!p.Inside)||!Enum.IsDefined(style))return [];
        if(style==PlotStyle.Corners||BedOutline.Individual(style))return [];
        if(style==PlotStyle.Marks)return points.ToHashSet(); // Corner plans belong to Beds, not brush selection.
        var ring=points.ToList();
        HashSet<Cell> blocks=[];
        if(style==PlotStyle.Rectangle){
            Cell a=ring[0],b=ring[^1];
            for(int z=Math.Min(a.Z,b.Z);z<=Math.Max(a.Z,b.Z);z++)
                for(int x=Math.Min(a.X,b.X);x<=Math.Max(a.X,b.X);x++)blocks.Add(new(x,z));
        }else{
            if(style==PlotStyle.Outline&&ring.Count>2&&ring[^1]!=ring[0])ring.Add(ring[0]);
            blocks.UnionWith(Trail(ring));
            if(style==PlotStyle.Outline&&ring.Count>3){
                int max=ring.Max(p=>p.Z);
                for(int z=ring.Min(p=>p.Z);z<max;z++){
                    List<double> at=[];
                    for(int i=1;i<ring.Count;i++){
                        var a=ring[i-1];var b=ring[i];
                        if((a.Z>z)!=(b.Z>z))at.Add(a.X+(double)(z-a.Z)*(b.X-a.X)/(b.Z-a.Z));
                    }
                    at.Sort();
                    for(int i=0;i+1<at.Count;i+=2)
                        for(int x=(int)Math.Ceiling(at[i]);x<=at[i+1];x++)blocks.Add(new(x,z));
                }
            }
        }
        return blocks;
    }

    // Close the hand-drawn contour on release. Even-odd fill also handles concave shapes.
    // Use the contour cells themselves as a border, so thin strokes and single clicks still work.
    public static List<Cell> Beds(IReadOnlyList<Cell> points,PlotStyle style,bool align=true,int rowGap=0,int bedGap=0,bool across=false)
    {
        if(points.Count==0||points.Any(p=>!p.Inside))return [];
        if(rowGap is <0 or >4||bedGap is <0 or >4)return [];
        int sx=2+(across?rowGap:bedGap),sz=2+(across?bedGap:rowGap);
        int ox=align?0:points[0].X,oz=align?0:points[0].Z;
        if(style==PlotStyle.Corners)return PlotContour.Fill(points,sx,sz,ox,oz);
        if(BedOutline.Individual(style))return [];
        var ring=new List<Cell>();
        foreach(var p in points){
            Cell q=new((int)Math.Floor((p.X-ox)/(double)sx),(int)Math.Floor((p.Z-oz)/(double)sz));
            if(ring.Count==0||ring[^1]!=q)ring.Add(q);
        }
        var blocks=Coverage(ring,style);
        var rows=blocks.GroupBy(p=>p.Z).OrderBy(g=>g.Key);
        List<Cell> result=[];bool reverse=false;
        foreach(var row in rows){
            foreach(var p in row.OrderBy(q=>reverse?-q.X:q.X))result.Add(new(sx*p.X+ox,sz*p.Z+oz));
            reverse=!reverse;
        }
        return result;
    }
}

public sealed record BedDraft(List<Cell> Ready,List<Cell> Skipped,string Hint)
{
    public BedOutline? Form {get;init;}
    public double Area=>Form?.Area??4*Ready.Count;
}

public sealed partial class Valley
{
    public const int WorkLimit=128;
    public BedDraft InspectBeds(IEnumerable<Cell> cells)
    {
        List<Cell> ready=[],skipped=[];
        var blocked=S.Sites.SelectMany(b=>b.Cells()).ToHashSet();
        blocked.UnionWith(S.Sites.Where(b=>b.Entrance).Select(b=>b.Door));
        foreach(var j in Player.Jobs.Where(j=>j.Tool=="hoe"))
            blocked.UnionWith(j.BedSite(0).Cells());
        var owned=S.Land.Where(p=>p.Owner==0).Select(p=>p.Key).ToHashSet();
        bool other=Player.Jobs.Any(j=>GardenWork(j.Tool)||j.Tool is "cook" or "jar" or "plant" or "earth"||j.Tool.StartsWith("hen_",StringComparison.Ordinal));
        var origin=Home.Door;
        string why="";
        foreach(var p in cells.Distinct()){
            var footprint=new Site(0,"bed",p,0,0);
            if(other)why="Erst den aktuellen Besuch abschließen.";
            else if(Player.Jobs.Count+ready.Count>=WorkLimit)why="Die Auftragsliste ist voll.";
            else if(!p.Inside||footprint.Cells().Any(c=>!c.Inside||!owned.Contains(Plot(c))))why="Außerhalb deines Hofs.";
            else if(!Level(footprint))why="Hier zuerst eine ebene Fläche schaffen.";
            else if(footprint.Cells().Any(blocked.Contains))why="Belegt oder vor einem Eingang.";
            else if(!Map.Connected(origin,[p]))why="Kein Zugang zu dieser Fläche.";
            else{
                ready.Add(p);blocked.UnionWith(footprint.Cells());continue;
            }
            skipped.Add(p);
        }
        return new(ready,skipped,why);
    }

    public BedDraft InspectForm(BedOutline form){
        if(form.Problem!="")return new([],[],form.Problem);
        var site=new Site(0,"bed",form.Anchor,0,0){Form=form};
        string hint=Busy?"Schließe zuerst die laufenden Arbeiten ab.":"";
        if(hint==""){
            var check=CheckSite(site);
            if(!check.Ok)hint=check.Message;
        }
        return hint==""?new([site.At],[],""){Form=form}:new([], [site.At],hint){Form=form};
    }

    public Bloom.Result PrepareBeds(IReadOnlyList<Cell> points,PlotStyle style,bool align=true,int rowGap=0,int bedGap=0,bool across=false,bool raised=false,int turn=0)
    {
        if(BedOutline.Individual(style)){
            var form=new BedOutline(style,points.ToArray(),turn);
            var draft=InspectForm(form);
            if(draft.Ready.Count!=1)return Bloom.Result.No(draft.Hint);
            Player.Jobs.Add(new("hoe",form.Anchor){Raised=raised,Form=form});
            return Bloom.Result.Yes($"Ein Beet mit {form.Area:0.##} m² geplant.");
        }
        if(style==PlotStyle.Corners&&PlotContour.Problem(points,true) is {Length:>0} error)return Bloom.Result.No(error);
        var plan=InspectBeds(Shapes.Beds(points,style,align,rowGap,bedGap,across));
        if(plan.Ready.Count==0)return Bloom.Result.No(plan.Hint==""?"Zeichne auf der Wiese.":plan.Hint);
        foreach(var p in plan.Ready)Player.Jobs.Add(new("hoe",p){Raised=raised});
        return Bloom.Result.Yes($"{plan.Area} m² Garten geplant"+(plan.Skipped.Count>0?$"   ·   {plan.Skipped.Count} ausgelassen":""));
    }

    public Bloom.Result ChangeBed(int id,bool raised){
        int index=S.Sites.FindIndex(b=>b.Id==id&&b.Owner==0&&b.Kind=="bed");
        if(index<0||F.Find(id)==null)return Bloom.Result.No("Wähle ein eigenes Freilandbeet.");
        if(Busy)return Bloom.Result.No("Schließe zuerst die laufenden Arbeiten ab.");
        var bed=S.Sites[index];
        if(bed.Raised==raised)return Bloom.Result.No("Das Beet hat diese Bauart bereits.");
        // The footprint, route, crop, trial and water history all retain their IDs.
        for(int i=0;i<S.Sites.Count;i++)if(S.Sites[i].BedNumber==bed.BedNumber)S.Sites[i]=S.Sites[i] with{Raised=raised};
        Revision++;
        return Bloom.Result.Yes(raised?"Zum Hochbeet umgebaut.":"Das Beet ist wieder ebenerdig.");
    }
}
