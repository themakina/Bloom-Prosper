namespace Tal;

// Vertices are metre intersections. Freehand selection still uses the original
// cell coverage. A measured contour instead admits only complete 2 m squares.
public static class PlotContour
{
    static int Cross(Cell a,Cell b,Cell c)=>(b.X-a.X)*(c.Z-a.Z)-(b.Z-a.Z)*(c.X-a.X);
    static bool Touch(Cell a,Cell b,Cell c,Cell d){
        if(Math.Max(a.X,b.X)<Math.Min(c.X,d.X)||Math.Max(c.X,d.X)<Math.Min(a.X,b.X)||
            Math.Max(a.Z,b.Z)<Math.Min(c.Z,d.Z)||Math.Max(c.Z,d.Z)<Math.Min(a.Z,b.Z))return false;
        return Cross(a,b,c)*Cross(a,b,d)<=0&&Cross(c,d,a)*Cross(c,d,b)<=0;
    }
    public static string Problem(IReadOnlyList<Cell> p,bool close){
        int n=p.Count;
        if(n>1024||p.Any(v=>!v.Inside))return "Entwurf außerhalb der Karte oder zu viele Punkte.";
        if(n<(close?3:2))return close?"Mindestens drei Ecken setzen.":"Mindestens zwei Punkte setzen.";
        for(int i=1;i<n;i++)if(p[i]==p[i-1])return "Zwei Punkte liegen übereinander.";
        if(!close)return "";
        if(p.Distinct().Count()!=n)return "Doppelte Ecke. Der Umriss schließt sich selbst.";
        for(int i=0;i<n;i++){
            var a=p[i];var b=p[(i+1)%n];var c=p[(i+2)%n];
            if(Cross(a,b,c)==0&&(a.X-b.X)*(c.X-b.X)+(a.Z-b.Z)*(c.Z-b.Z)>0)
                return "Kanten überlappen. Ziehe die Ecke zur Seite.";
            for(int j=i+2;j<n;j++)
                if(!(i==0&&j==n-1)&&Touch(a,b,p[j],p[(j+1)%n]))
                    return "Kanten kreuzen sich. Versetze eine Ecke.";
        }
        return "";
    }

    // The line normal and the two axes of the square are separating axes.
    // Equality is a tangent. Following a boundary exactly is allowed.
    static bool Fits(IReadOnlyList<Cell> ring,Cell centre){
        bool inside=false;
        for(int i=0;i<ring.Count;i++){
            var a=ring[i];var b=ring[(i+1)%ring.Count];
            int side=Cross(a,b,centre);
            if(Math.Min(a.X,b.X)<=centre.X&&Math.Max(a.X,b.X)>=centre.X&&
               Math.Min(a.Z,b.Z)<=centre.Z&&Math.Max(a.Z,b.Z)>=centre.Z&&
               Math.Abs(side)<Math.Abs(b.X-a.X)+Math.Abs(b.Z-a.Z))return false;
            if((a.Z>centre.Z)!=(b.Z>centre.Z)&&(side>0)==(b.Z>a.Z))inside=!inside;
        }
        return inside;
    }
    public static List<Cell> Fill(IReadOnlyList<Cell> ring,int sx,int sz,int ox,int oz){
        if(sx is <2 or >6||sz is <2 or >6||Problem(ring,true)!="")return [];
        int left=ring.Min(c=>c.X),right=ring.Max(c=>c.X),top=ring.Min(c=>c.Z),bottom=ring.Max(c=>c.Z);
        List<Cell> result=[];
        bool reverse=false;
        for(int z=top;z<=bottom-2;z++){
            if((z-oz)%sz!=0)continue;
            int first=result.Count;
            for(int x=left;x<=right-2;x++)
                if((x-ox)%sx==0&&Fits(ring,new(x+1,z+1)))result.Add(new(x,z));
            if(first==result.Count)continue;
            if(reverse)result.Reverse(first,result.Count-first);
            reverse=!reverse;
        }
        return result;
    }
    public static double Measure(IReadOnlyList<Cell> points,bool area){
        if(points.Count<2||points.Any(c=>!c.Inside))return 0;
        double sum=0;
        for(int i=0;i<points.Count-(area?0:1);i++){
            var a=points[i];var b=points[(i+1)%points.Count];
            sum+=area?(a.X*b.Z-a.Z*b.X)*.5:Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));
        }
        return Math.Abs(sum);
    }
}
