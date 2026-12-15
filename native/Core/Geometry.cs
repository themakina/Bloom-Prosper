namespace Bloom;

public static class GardenMap
{
    static readonly Point[] Road=[new(811,330),new(760,395),new(741,450),new(706,520),new(771,610),new(747,670),new(710,760),new(758,845)];
    public static bool Lawn(Point p,bool diag)
    {
        var (x,y)=p;
        double r=diag?1.32:1;
        if(y<385+27*r||y>797-27*r||x<150+37*r||x>1348-37*r||y<434&&x<690)return false;
        if(x>1148-35*r&&y>604-23*r&&y<704+24*r)return false;
        for(int i=1;i<Road.Length;i++)if(y<=Road[i].Y){
            var a=Road[i-1];var v=Road[i]-a;
            return Math.Abs(x-a.X-v.X*(y-a.Y)/v.Y)>=34+37*r;
        }
        return false;
    }
    public static bool Covers(Tile t,Point p,double pad=.51){
        var dx=Math.Abs(t.X-p.X)/78;var dy=Math.Abs(t.Y-p.Y)/58;
        return t.Diag?dx+dy<pad*Math.Sqrt(2):dx<pad&&dy<pad;
    }
    public static bool Overlap(Tile a,Tile b){
        double pad=a.Diag==b.Diag?.988:1.19;
        return Covers(a,b.Pos,pad)&&Covers(b,a.Pos,pad);
    }
    public static bool Solid(Tile t)=>!t.Bed&&Data.Book.Decor[t.Kind].Solid;
    public static bool Walk(Point p, List<Tile> blocks)
    {
        var (x,y)=p;
        bool lawn=y>=360&&y<=815&&x>151+Math.Max(0,y-724)*1.13&&x<1352-Math.Max(0,y-712)*.56;
        bool yard=y>=324&&y<368&&x>=408&&x<=1370&&(x>625||y>341)||x>785&&x<854&&y>=207&&y<326;
        if(!(lawn||yard||x>692&&x<823&&y>=812&&y<947||x>=1335&&x<1525&&y>=481&&y<520))return false;
        if(x>1156&&x<1324&&y>602&&y<697)return false;
        foreach(var b in blocks)if(Covers(b,p,.43))return false;
        return true;
    }
    static Point Cells(Point p,bool diag){
        double x=p.X/78,y=p.Y/58;
        return diag?new((x+y)/Math.Sqrt(2),(y-x)/Math.Sqrt(2)):new(x,y);
    }
    public static Point Offset(Point p,bool diag){
        var q=diag?new Point((p.X-p.Y)/Math.Sqrt(2),(p.X+p.Y)/Math.Sqrt(2)):p;
        return new(q.X*78,q.Y*58);
    }
    public static Point Snap(Point p,bool diag,Point? anchor=null){
        var a=anchor??new Point(426,468);
        var q=Cells(p-a,diag);
        return a+Offset(new(Math.Floor(q.X+.5),Math.Floor(q.Y+.5)),diag);
    }
    public static List<Point> Row(Point a,Point b,bool diag,bool area)
    {
        Point d=Cells(b-a,diag);
        double n=Math.Max(Math.Abs(d.X),Math.Abs(d.Y));
        int x=Math.Sign(d.X),y=Math.Sign(d.Y);
        var list=new List<Point>();
        if(!area){
            if(Math.Abs(d.X)<n*.42)x=0;
            if(Math.Abs(d.Y)<n*.42)y=0;
            for(int i=0;i<=Math.Min(31,Math.Round(n));i++)list.Add(a+Offset(new(i*x,i*y),diag));
        }else{
            int w=(int)Math.Min(31,Math.Round(Math.Abs(d.X))),h=(int)Math.Min(31,Math.Round(Math.Abs(d.Y)));
            for(int j=0;j<=h;j++)for(int i=0;i<=w;i++)list.Add(a+Offset(new((j%2==0?i:w-i)*x,j*y),diag));
        }
        return list;
    }
    // A* auf einem Raster relativ zur Bäuerin. Auch Kanten werden auf Kollision geprüft.
    public static Queue<Point> Route(Point start,Point end,List<Tile> blocks)
    {
        bool Edge(Point a,Point b){
            var v=b-a;int steps=(int)Math.Ceiling(v.Size/7);
            for(int i=1;i<=steps;i++)if(!Walk(a+v*((double)i/steps),blocks))return false;
            return true;
        }
        if(Edge(start,end))return new(new[]{end});
        var open=new PriorityQueue<(int x,int y,double g),double>();
        var prev=new Dictionary<(int,int),(int,int)>();
        var seen=new Dictionary<(int,int),double>{{(0,0),0}};
        open.Enqueue((0,0,0),0);
        (int,int) best=(0,0);double min=(end-start).Size;bool hit=false;
        Point At((int i,int j) cell)=>start+new Point(cell.i*18,cell.j*18);
        while(open.TryDequeue(out var a,out _)){
            var id=(a.x,a.y);
            if(a.g>seen[id])continue;
            var p=At(id);double d=(end-p).Size;
            if(d<min){min=d;best=id;}
            if(d<=27&&Edge(p,end)){best=id;hit=true;break;}
            for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){
                if(i==0&&j==0)continue;
                var key=(a.x+i,a.y+j);var q=At(key);var g=a.g+(q-p).Size;
                if(seen.GetValueOrDefault(key,double.MaxValue)<=g||!Edge(p,q))continue;
                seen[key]=g;prev[key]=id;open.Enqueue((key.Item1,key.Item2,g),g+(end-q).Size);
            }
        }
        Stack<Point> path=new();
        if(hit)path.Push(end);
        while(best!=(0,0)){path.Push(At(best));best=prev[best];}
        return new(path);
    }
}
public sealed partial class Game
{
    void Remember(Change entry){
        S.Undo.Add(entry);
        if(S.Undo.Count>32)S.Undo.RemoveAt(0);
    }
    public bool CanPlace(Tile t)=>GardenMap.Lawn(t.Pos,t.Diag)&&!S.Tiles.Any(o=>GardenMap.Overlap(o,t))&&
        (!GardenMap.Solid(t)||!GardenMap.Covers(t,S.Player.Pos,.43));
    public Result Move(int[] ids,Point delta,bool preview=false,bool record=true)
    {
        if(ids.Length==0||ids.Distinct().Count()!=ids.Length||delta.Size<.001)return Result.No("Wähle einen neuen Platz.");
        var set=ids.ToHashSet();
        var group=S.Tiles.Where(t=>set.Contains(t.Id)).ToList();
        if(group.Count!=ids.Length)return Result.No("Die Auswahl hat sich geändert.");
        foreach(var t in group){
            var m=t.At(t.Pos+delta);
            if(!GardenMap.Lawn(m.Pos,m.Diag)||S.Tiles.Any(o=>!set.Contains(o.Id)&&GardenMap.Overlap(m,o))
                ||GardenMap.Solid(m)&&GardenMap.Covers(m,S.Player.Pos,.43))
                return Result.No("Die Gruppe passt hier nicht hin.");
        }
        if(!preview){
            if(record)Remember(new(){Moved=group.Select(t=>new Target{Id=t.Id,Pos=t.Pos}).ToList()});
            foreach(var t in group)t.Pos+=delta;
        }
        return Result.Yes("Verschoben.");
    }
    public Result Undo()
    {
        if(S.Undo.LastOrDefault() is not {} u)return Result.No("Heute gibt es nichts zurückzunehmen.");
        if(u.Moved is {Count:>0} m){
            if(S.Find(m[0].Id) is not {} first)return Result.No("Auswahl fehlt.");
            var res=Move(m.Select(t=>t.Id).ToArray(),m[0].Pos-first.Pos,false,false);
            if(!res.Ok)return res;
        }else if(u.Removed is {} removed){
            if(!CanPlace(removed))return Result.No("Der Platz ist jetzt belegt.");
            S.Tiles.Add(removed);
        }else{
            var t=S.Find(u.Add);
            if(t==null||t.Crop!=""||t.Last!=""||t.Feed||t.Plan!="")return Result.No("Dieses Beet ist bereits genutzt.");
            S.Tiles.Remove(t);
            if(u.Cost>0){S.Money+=u.Cost;S.Log.Expense["Gestaltung"]-=u.Cost;}
            S.Stats[t.Bed?"dug":"built"]--;
        }
        S.Undo.RemoveAt(S.Undo.Count-1);
        return Result.Yes("Bauänderung zurückgenommen.");
    }
}
