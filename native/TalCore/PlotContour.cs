namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Vertices are metre intersections. Freehand selection still uses the original
// cell coverage. A measured contour instead admits only complete 2 m squares.
public static class PlotContour  // ↳ Definiert die Klasse PlotContour
{  // ↳ Beginn von PlotContour
    static int Cross(Cell a,Cell b,Cell c)=>(b.X-a.X)*(c.Z-a.Z)-(b.Z-a.Z)*(c.X-a.X);  // ↳ Cross liefert (b.X-a.X)*(c.Z-a.Z)-(b.Z-a.Z)*(c.X-a.X)
    static bool Touch(Cell a,Cell b,Cell c,Cell d){  // ↳ Definiert Touch mit Rückgabetyp bool
        if(Math.Max(a.X,b.X)<Math.Min(c.X,d.X)||Math.Max(c.X,d.X)<Math.Min(a.X,b.X)||  // ↳ Liefert false, falls Math.Max(a.X,b.X)<Math.Min(c.X,d.X…
            Math.Max(a.Z,b.Z)<Math.Min(c.Z,d.Z)||Math.Max(c.Z,d.Z)<Math.Min(a.Z,b.Z))return false;  // ↳ Verknüpft die Teilausdrücke mit <
        return Cross(a,b,c)*Cross(a,b,d)<=0&&Cross(c,d,a)*Cross(c,d,b)<=0;  // ↳ Liefert Cross(a,b,c)*Cross(a,b,d)<=0&&Cross(c,d,a…
    }  // ↳ Ende von Touch
    public static string Problem(IReadOnlyList<Cell> p,bool close){  // ↳ Definiert Problem mit Rückgabetyp string
        int n=p.Count;  // ↳ Initialisiert n mit p.Count
        if(n>1024||p.Any(v=>!v.Inside))return "Entwurf außerhalb der Karte oder zu viele Punkte.";  // ↳ Liefert "Entwurf außerhalb der Karte oder zu viele…, falls n>1024||p.Any(v=>!v.Inside)
        if(n<(close?3:2))return close?"Mindestens drei Ecken setzen.":"Mindestens zwei Punkte setzen.";  // ↳ Liefert je nach close entweder "Mindestens drei… oder "Mindestens zwei…, falls n<(close?3:2)
        for(int i=1;i<n;i++)if(p[i]==p[i-1])return "Zwei Punkte liegen übereinander.";  // ↳ Wiederholt den Schritt, solange i<n
        if(!close)return "";  // ↳ Liefert "", falls !close
        if(p.Distinct().Count()!=n)return "Doppelte Ecke. Der Umriss schließt sich selbst.";  // ↳ Liefert "Doppelte Ecke. Der Umriss schließt sich…, falls p.Distinct().Count()!=n
        for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
            var a=p[i];var b=p[(i+1)%n];var c=p[(i+2)%n];  // ↳ Initialisiert a mit p[i]
            if(Cross(a,b,c)==0&&(a.X-b.X)*(c.X-b.X)+(a.Z-b.Z)*(c.Z-b.Z)>0)  // ↳ Liefert "Kanten überlappen. Ziehe die Ecke zur…, falls Cross(a,b,c)==0&&(a.X-b.X)*(c.X-b.X)+(a…
                return "Kanten überlappen. Ziehe die Ecke zur Seite.";  // ↳ Liefert "Kanten überlappen. Ziehe die Ecke zur…
            for(int j=i+2;j<n;j++)  // ↳ Wiederholt den Schritt, solange j<n
                if(!(i==0&&j==n-1)&&Touch(a,b,p[j],p[(j+1)%n]))  // ↳ Liefert "Kanten kreuzen sich. Versetze eine Ecke.", falls !(i==0&&j==n-1)&&Touch(a,b,p[j],p[(j+1…
                    return "Kanten kreuzen sich. Versetze eine Ecke.";  // ↳ Liefert "Kanten kreuzen sich. Versetze eine Ecke."
        }  // ↳ Ende von Zählschleife
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von Problem

    // The line normal and the two axes of the square are separating axes.
    // Equality is a tangent. Following a boundary exactly is allowed.
    static bool Fits(IReadOnlyList<Cell> ring,Cell centre){  // ↳ Definiert Fits mit Rückgabetyp bool
        bool inside=false;  // ↳ Initialisiert inside mit false
        for(int i=0;i<ring.Count;i++){  // ↳ Wiederholt den Schritt, solange i<ring.Count
            var a=ring[i];var b=ring[(i+1)%ring.Count];  // ↳ Initialisiert a mit ring[i]
            int side=Cross(a,b,centre);  // ↳ Initialisiert side mit Cross(a,b,centre)
            if(Math.Min(a.X,b.X)<=centre.X&&Math.Max(a.X,b.X)>=centre.X&&  // ↳ Liefert false, falls Math.Min(a.X,b.X)<=centre.X&&Math.Max(a…
               Math.Min(a.Z,b.Z)<=centre.Z&&Math.Max(a.Z,b.Z)>=centre.Z&&  // ↳ Verknüpft die Teilausdrücke mit <=
               Math.Abs(side)<Math.Abs(b.X-a.X)+Math.Abs(b.Z-a.Z))return false;  // ↳ Verknüpft die Teilausdrücke mit <
            if((a.Z>centre.Z)!=(b.Z>centre.Z)&&(side>0)==(b.Z>a.Z))inside=!inside;  // ↳ Setzt inside auf !inside, falls (a.Z>centre.Z)!=(b.Z>centre.Z)&&(side>0)…
        }  // ↳ Ende von Zählschleife
        return inside;  // ↳ Liefert inside
    }  // ↳ Ende von Fits
    public static List<Cell> Fill(IReadOnlyList<Cell> ring,int sx,int sz,int ox,int oz){  // ↳ Definiert Fill mit Rückgabetyp List<Cell>
        if(sx is <2 or >6||sz is <2 or >6||Problem(ring,true)!="")return [];  // ↳ Liefert [], falls sx is <2 or >6||sz is <2 or >6||Problem…
        int left=ring.Min(c=>c.X),right=ring.Max(c=>c.X),top=ring.Min(c=>c.Z),bottom=ring.Max(c=>c.Z);  // ↳ Legt left, right, top, bottom vom Typ int an
        List<Cell> result=[];  // ↳ Initialisiert result mit []
        bool reverse=false;  // ↳ Initialisiert reverse mit false
        for(int z=top;z<=bottom-2;z++){  // ↳ Wiederholt den Schritt, solange z<=bottom-2
            if((z-oz)%sz!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (z-oz)%sz!=0
            int first=result.Count;  // ↳ Initialisiert first mit result.Count
            for(int x=left;x<=right-2;x++)  // ↳ Wiederholt den Schritt, solange x<=right-2
                if((x-ox)%sx==0&&Fits(ring,new(x+1,z+1)))result.Add(new(x,z));  // ↳ Ergänzt new(x,z) in result, falls (x-ox)%sx==0&&Fits(ring,new(x+1,z+1))
            if(first==result.Count)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls first==result.Count
            if(reverse)result.Reverse(first,result.Count-first);  // ↳ Ruft result.Reverse auf, falls reverse
            reverse=!reverse;  // ↳ Setzt reverse auf !reverse
        }  // ↳ Ende von Zählschleife
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Fill
    public static double Measure(IReadOnlyList<Cell> points,bool area){  // ↳ Definiert Measure mit Rückgabetyp double
        if(points.Count<2||points.Any(c=>!c.Inside))return 0;  // ↳ Liefert 0, falls points.Count<2||points.Any(c=>!c.Inside)
        double sum=0;  // ↳ Initialisiert sum mit 0
        for(int i=0;i<points.Count-(area?0:1);i++){  // ↳ Wiederholt den Schritt, solange i<points.Count-(area?0:1)
            var a=points[i];var b=points[(i+1)%points.Count];  // ↳ Initialisiert a mit points[i]
            sum+=area?(a.X*b.Z-a.Z*b.X)*.5:Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));  // ↳ Ergänzt sum um area?(a.X*b.Z-a.Z*b.X)*.5:Math…
        }  // ↳ Ende von Zählschleife
        return Math.Abs(sum);  // ↳ Liefert Math.Abs(sum)
    }  // ↳ Ende von Measure
}  // ↳ Ende von PlotContour
