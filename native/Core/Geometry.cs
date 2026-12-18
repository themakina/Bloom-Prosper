namespace Bloom;  // ↳ Ordnet die Typen dem Namensraum Bloom zu

public static class GardenMap  // ↳ Definiert die Klasse GardenMap
{  // ↳ Beginn von GardenMap
    static readonly Point[] Road=[new(811,330),new(760,395),new(741,450),new(706,520),new(771,610),new(747,670),new(710,760),new(758,845)];  // ↳ Initialisiert Road mit [new(811,330),new(760,395),new(741,450)…
    public static bool Lawn(Point p,bool diag)  // ↳ Definiert Lawn mit Rückgabetyp bool
    {  // ↳ Beginn von Lawn
        var (x,y)=p;  // ↳ Setzt var (x,y) auf p
        double r=diag?1.32:1;  // ↳ Initialisiert r mit je nach diag entweder 1.32 oder 1
        if(y<385+27*r||y>797-27*r||x<150+37*r||x>1348-37*r||y<434&&x<690)return false;  // ↳ Liefert false, falls y<385+27*r||y>797-27*r||x<150…
        if(x>1148-35*r&&y>604-23*r&&y<704+24*r)return false;  // ↳ Liefert false, falls x>1148-35*r&&y>604-23*r&&y<704+24*r
        for(int i=1;i<Road.Length;i++)if(y<=Road[i].Y){  // ↳ Wiederholt den Schritt, solange i<Road.Length
            var a=Road[i-1];var v=Road[i]-a;  // ↳ Initialisiert a mit Road[i-1]
            return Math.Abs(x-a.X-v.X*(y-a.Y)/v.Y)>=34+37*r;  // ↳ Liefert Math.Abs(x-a.X-v.X*(y-a.Y)/v.Y)>=34+37*r
        }  // ↳ Ende von Bedingung y<=Road[i].Y
        return false;  // ↳ Liefert false
    }  // ↳ Ende von Lawn
    public static bool Covers(Tile t,Point p,double pad=.51){  // ↳ Definiert Covers mit Rückgabetyp bool
        var dx=Math.Abs(t.X-p.X)/78;var dy=Math.Abs(t.Y-p.Y)/58;  // ↳ Initialisiert dx mit Math.Abs(t.X-p.X)/78
        return t.Diag?dx+dy<pad*Math.Sqrt(2):dx<pad&&dy<pad;  // ↳ Liefert je nach t.Diag entweder dx+dy<pad*Math… oder dx<pad&&dy<pad
    }  // ↳ Ende von Covers
    public static bool Overlap(Tile a,Tile b){  // ↳ Definiert Overlap mit Rückgabetyp bool
        double pad=a.Diag==b.Diag?.988:1.19;  // ↳ Initialisiert pad mit je nach a.Diag==b.Diag entweder .988 oder 1.19
        return Covers(a,b.Pos,pad)&&Covers(b,a.Pos,pad);  // ↳ Liefert Covers(a,b.Pos,pad)&&Covers(b,a.Pos,pad)
    }  // ↳ Ende von Overlap
    public static bool Solid(Tile t)=>!t.Bed&&Data.Book.Decor[t.Kind].Solid;  // ↳ Solid liefert !t.Bed&&Data.Book.Decor[t.Kind].Solid
    public static bool Walk(Point p, List<Tile> blocks)  // ↳ Definiert Walk mit Rückgabetyp bool
    {  // ↳ Beginn von Walk
        var (x,y)=p;  // ↳ Setzt var (x,y) auf p
        bool lawn=y>=360&&y<=815&&x>151+Math.Max(0,y-724)*1.13&&x<1352-Math.Max(0,y-712)*.56;  // ↳ Initialisiert lawn mit y>=360&&y<=815&&x>151+Math.Max(0,y-724)*1…
        bool yard=y>=324&&y<368&&x>=408&&x<=1370&&(x>625||y>341)||x>785&&x<854&&y>=207&&y<326;  // ↳ Initialisiert yard mit y>=324&&y<368&&x>=408&&x<=1370&&…
        if(!(lawn||yard||x>692&&x<823&&y>=812&&y<947||x>=1335&&x<1525&&y>=481&&y<520))return false;  // ↳ Liefert false, falls !(lawn||yard||x>692&&x<823&&y>…
        if(x>1156&&x<1324&&y>602&&y<697)return false;  // ↳ Liefert false, falls x>1156&&x<1324&&y>602&&y<697
        foreach(var b in blocks)if(Covers(b,p,.43))return false;  // ↳ Verarbeitet jedes b aus blocks
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Walk
    static Point Cells(Point p,bool diag){  // ↳ Definiert Cells mit Rückgabetyp Point
        double x=p.X/78,y=p.Y/58;  // ↳ Legt x, y vom Typ double an
        return diag?new((x+y)/Math.Sqrt(2),(y-x)/Math.Sqrt(2)):new(x,y);  // ↳ Liefert je nach diag entweder new((x+y)/Math… oder new(x,y)
    }  // ↳ Ende von Cells
    public static Point Offset(Point p,bool diag){  // ↳ Definiert Offset mit Rückgabetyp Point
        var q=diag?new Point((p.X-p.Y)/Math.Sqrt(2),(p.X+p.Y)/Math.Sqrt(2)):p;  // ↳ Initialisiert q mit je nach diag entweder new Point((p.X-p… oder p
        return new(q.X*78,q.Y*58);  // ↳ Liefert eine neue Instanz mit (q.X*78,q.Y*58)
    }  // ↳ Ende von Offset
    public static Point Snap(Point p,bool diag,Point? anchor=null){  // ↳ Definiert Snap mit Rückgabetyp Point
        var a=anchor??new Point(426,468);  // ↳ Initialisiert a mit anchor oder ersatzweise new Point(426,468)
        var q=Cells(p-a,diag);  // ↳ Initialisiert q mit Cells(p-a,diag)
        return a+Offset(new(Math.Floor(q.X+.5),Math.Floor(q.Y+.5)),diag);  // ↳ Liefert a+Offset(new(Math.Floor(q.X+.5),Math.Floor…
    }  // ↳ Ende von Snap
    public static List<Point> Row(Point a,Point b,bool diag,bool area)  // ↳ Definiert Row mit Rückgabetyp List<Point>
    {  // ↳ Beginn von Row
        Point d=Cells(b-a,diag);  // ↳ Initialisiert d mit Cells(b-a,diag)
        double n=Math.Max(Math.Abs(d.X),Math.Abs(d.Y));  // ↳ Initialisiert n mit den größeren Wert aus (Math.Abs(d.X),Math.Abs(d.Y))
        int x=Math.Sign(d.X),y=Math.Sign(d.Y);  // ↳ Legt x, y vom Typ int an
        var list=new List<Point>();  // ↳ Initialisiert list mit ein neues Objekt vom Typ List<Point>
        if(!area){  // ↳ Führt den Zweig aus, wenn !area
            if(Math.Abs(d.X)<n*.42)x=0;  // ↳ Setzt x auf 0, falls Math.Abs(d.X)<n*.42
            if(Math.Abs(d.Y)<n*.42)y=0;  // ↳ Setzt y auf 0, falls Math.Abs(d.Y)<n*.42
            for(int i=0;i<=Math.Min(31,Math.Round(n));i++)list.Add(a+Offset(new(i*x,i*y),diag));  // ↳ Wiederholt den Schritt, solange i<=Math.Min(31,Math.Round(n))
        }else{  // ↳ Ende von Bedingung !area
            int w=(int)Math.Min(31,Math.Round(Math.Abs(d.X))),h=(int)Math.Min(31,Math.Round(Math.Abs(d.Y)));  // ↳ Legt w, h vom Typ int an
            for(int j=0;j<=h;j++)for(int i=0;i<=w;i++)list.Add(a+Offset(new((j%2==0?i:w-i)*x,j*y),diag));  // ↳ Wiederholt den Schritt, solange j<=h
        }  // ↳ Ende von Alternativzweig
        return list;  // ↳ Liefert list
    }  // ↳ Ende von Row
    // A* auf einem Raster relativ zur Bäuerin. Auch Kanten werden auf Kollision geprüft.
    public static Queue<Point> Route(Point start,Point end,List<Tile> blocks)  // ↳ Definiert Route mit Rückgabetyp Queue<Point>
    {  // ↳ Beginn von Route
        bool Edge(Point a,Point b){  // ↳ Definiert die lokale Funktion Edge
            var v=b-a;int steps=(int)Math.Ceiling(v.Size/7);  // ↳ Initialisiert v mit b-a
            for(int i=1;i<=steps;i++)if(!Walk(a+v*((double)i/steps),blocks))return false;  // ↳ Wiederholt den Schritt, solange i<=steps
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Edge
        if(Edge(start,end))return new(new[]{end});  // ↳ Liefert eine neue Instanz mit (new[]{end}), falls Edge(start,end)
        var open=new PriorityQueue<(int x,int y,double g),double>();  // ↳ Initialisiert open mit ein neues Objekt vom Typ PriorityQueue<(int x,int y,double g)…
        var prev=new Dictionary<(int,int),(int,int)>();  // ↳ Initialisiert prev mit ein neues Objekt vom Typ Dictionary<(int,int),(int,int)>
        var seen=new Dictionary<(int,int),double>{{(0,0),0}};  // ↳ Initialisiert seen mit ein neues Objekt vom Typ Dictionary<(int,int),double>
        open.Enqueue((0,0,0),0);  // ↳ Ruft open.Enqueue auf
        (int,int) best=(0,0);double min=(end-start).Size;bool hit=false;  // ↳ Initialisiert best mit (0,0)
        Point At((int i,int j) cell)=>start+new Point(cell.i*18,cell.j*18);  // ↳ Definiert die lokale Funktion At
        while(open.TryDequeue(out var a,out _)){  // ↳ Wiederholt den Block, solange open.TryDequeue(out var a,out _)
            var id=(a.x,a.y);  // ↳ Initialisiert id mit (a.x,a.y)
            if(a.g>seen[id])continue;  // ↳ Wechselt zum nächsten Durchlauf, falls a.g>seen[id]
            var p=At(id);double d=(end-p).Size;  // ↳ Initialisiert p mit At(id)
            if(d<min){min=d;best=id;}  // ↳ Führt den Zweig aus, wenn d<min
            if(d<=27&&Edge(p,end)){best=id;hit=true;break;}  // ↳ Führt den Zweig aus, wenn d<=27&&Edge(p,end)
            for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){  // ↳ Wiederholt den Schritt, solange i<=1
                if(i==0&&j==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i==0&&j==0
                var key=(a.x+i,a.y+j);var q=At(key);var g=a.g+(q-p).Size;  // ↳ Initialisiert key mit (a.x+i,a.y+j)
                if(seen.GetValueOrDefault(key,double.MaxValue)<=g||!Edge(p,q))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls seen.GetValueOrDefault(key,double…
                seen[key]=g;prev[key]=id;open.Enqueue((key.Item1,key.Item2,g),g+(end-q).Size);  // ↳ Setzt seen[key] auf g
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von while-Schleife
        Stack<Point> path=new();  // ↳ Initialisiert path mit eine neue Instanz mit ()
        if(hit)path.Push(end);  // ↳ Legt end auf path, falls hit
        while(best!=(0,0)){path.Push(At(best));best=prev[best];}  // ↳ Wiederholt den Block, solange best!=(0,0)
        return new(path);  // ↳ Liefert eine neue Instanz mit (path)
    }  // ↳ Ende von Route
}  // ↳ Ende von GardenMap
public sealed partial class Game  // ↳ Definiert die Klasse Game
{  // ↳ Beginn von Game
    void Remember(Change entry){  // ↳ Definiert die Aktion Remember
        S.Undo.Add(entry);  // ↳ Ergänzt entry in S.Undo
        if(S.Undo.Count>32)S.Undo.RemoveAt(0);  // ↳ Ruft S.Undo.RemoveAt mit 0 auf, falls S.Undo.Count>32
    }  // ↳ Ende von Remember
    public bool CanPlace(Tile t)=>GardenMap.Lawn(t.Pos,t.Diag)&&!S.Tiles.Any(o=>GardenMap.Overlap(o,t))&&  // ↳ CanPlace liefert GardenMap.Lawn(t.Pos,t.Diag)&&!S.Tiles.Any…
        (!GardenMap.Solid(t)||!GardenMap.Covers(t,S.Player.Pos,.43));  // ↳ Ergänzt die Deklaration von CanPlace
    public Result Move(int[] ids,Point delta,bool preview=false,bool record=true)  // ↳ Definiert Move mit Rückgabetyp Result
    {  // ↳ Beginn von Move
        if(ids.Length==0||ids.Distinct().Count()!=ids.Length||delta.Size<.001)return Result.No("Wähle einen neuen Platz.");  // ↳ Liefert Result.No("Wähle einen neuen Platz."), falls ids.Length==0||ids.Distinct().Count()!…
        var set=ids.ToHashSet();  // ↳ Initialisiert set mit ids.ToHashSet()
        var group=S.Tiles.Where(t=>set.Contains(t.Id)).ToList();  // ↳ Initialisiert group mit eine Liste aus S.Tiles.Where(t=>set.Contains(t.Id))
        if(group.Count!=ids.Length)return Result.No("Die Auswahl hat sich geändert.");  // ↳ Liefert Result.No("Die Auswahl hat sich geändert."…, falls group.Count!=ids.Length
        foreach(var t in group){  // ↳ Verarbeitet jedes t aus group
            var m=t.At(t.Pos+delta);  // ↳ Initialisiert m mit t.At(t.Pos+delta)
            if(!GardenMap.Lawn(m.Pos,m.Diag)||S.Tiles.Any(o=>!set.Contains(o.Id)&&GardenMap.Overlap(m,o))  // ↳ Liefert Result.No("Die Gruppe passt hier nicht hin…, falls !GardenMap.Lawn(m.Pos,m.Diag)||S.Tiles…
                ||GardenMap.Solid(m)&&GardenMap.Covers(m,S.Player.Pos,.43))  // ↳ Ergänzt die Bedingung !GardenMap.Lawn(m.Pos,m.Diag)||S.Tiles.Any…
                return Result.No("Die Gruppe passt hier nicht hin.");  // ↳ Liefert Result.No("Die Gruppe passt hier nicht hin…
        }  // ↳ Ende von Schleife über group
        if(!preview){  // ↳ Führt den Zweig aus, wenn !preview
            if(record)Remember(new(){Moved=group.Select(t=>new Target{Id=t.Id,Pos=t.Pos}).ToList()});  // ↳ Ruft Remember auf, falls record
            foreach(var t in group)t.Pos+=delta;  // ↳ Verarbeitet jedes t aus group
        }  // ↳ Ende von Bedingung !preview
        return Result.Yes("Verschoben.");  // ↳ Liefert Result.Yes("Verschoben.")
    }  // ↳ Ende von Move
    public Result Undo()  // ↳ Definiert Undo mit Rückgabetyp Result
    {  // ↳ Beginn von Undo
        if(S.Undo.LastOrDefault() is not {} u)return Result.No("Heute gibt es nichts zurückzunehmen.");  // ↳ Liefert Result.No("Heute gibt es nichts…, falls S.Undo.LastOrDefault() is not {} u
        if(u.Moved is {Count:>0} m){  // ↳ Führt den Zweig aus, wenn u.Moved is {Count:>0} m
            if(S.Find(m[0].Id) is not {} first)return Result.No("Auswahl fehlt.");  // ↳ Liefert Result.No("Auswahl fehlt."), falls S.Find(m[0].Id) is not {} first
            var res=Move(m.Select(t=>t.Id).ToArray(),m[0].Pos-first.Pos,false,false);  // ↳ Initialisiert res mit Move(m.Select(t=>t.Id).ToArray(),m[0]…
            if(!res.Ok)return res;  // ↳ Liefert res, falls !res.Ok
        }else if(u.Removed is {} removed){  // ↳ Ende von Bedingung u.Moved is {Count:>0} m
            if(!CanPlace(removed))return Result.No("Der Platz ist jetzt belegt.");  // ↳ Liefert Result.No("Der Platz ist jetzt belegt."), falls !CanPlace(removed)
            S.Tiles.Add(removed);  // ↳ Ergänzt removed in S.Tiles
        }else{  // ↳ Ende von Bedingung u.Removed is {} removed
            var t=S.Find(u.Add);  // ↳ Initialisiert t mit S.Find(u.Add)
            if(t==null||t.Crop!=""||t.Last!=""||t.Feed||t.Plan!="")return Result.No("Dieses Beet ist bereits genutzt.");  // ↳ Liefert Result.No("Dieses Beet ist bereits genutzt…, falls t==null||t.Crop!=""||t.Last!=""||t…
            S.Tiles.Remove(t);  // ↳ Entfernt t aus S.Tiles
            if(u.Cost>0){S.Money+=u.Cost;S.Log.Expense["Gestaltung"]-=u.Cost;}  // ↳ Führt den Zweig aus, wenn u.Cost>0
            S.Stats[t.Bed?"dug":"built"]--;  // ↳ Verringert S.Stats[t.Bed?"dug":"built"] um eins
        }  // ↳ Ende von Alternativzweig
        S.Undo.RemoveAt(S.Undo.Count-1);  // ↳ Ruft S.Undo.RemoveAt mit S.Undo.Count-1 auf
        return Result.Yes("Bauänderung zurückgenommen.");  // ↳ Liefert Result.Yes("Bauänderung zurückgenommen.")
    }  // ↳ Ende von Undo
}  // ↳ Ende von Game
