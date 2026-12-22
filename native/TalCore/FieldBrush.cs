using System.Numerics;  // ↳ Verwendet Vektoren für die abgerundete Beetkante.

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Eine Maske besteht aus den tatsächlich bemalten Rasterpunkten. Jeder Zug beginnt
// neu. Es gibt weder eine Verbindung zum letzten Zug noch ein gefülltes Rechteck.
public static class FieldBrush  // ↳ Berechnet Strich, Teilflächen und Außenkanten ohne den Hof zu ändern.
{  // ↳ Beginn von FieldBrush
    public const int InkLimit=4096,ContourLimit=2048;  // ↳ Begrenzt die gesamte Vorlage und jede einzelne Außenkontur.
    public static readonly Cell Break=new(int.MinValue,int.MinValue);  // ↳ Trennt Inseln außerhalb jedes gültigen Koordinatenbereichs.
    public static IEnumerable<Cell[]> Contours(IReadOnlyList<Cell> points){  // ↳ Liefert die gezeichnete Reihenfolge ohne künstliche Verbindungslinien.
        int first=0;  // ↳ Merkt den Beginn der nächsten Insel.
        for(int i=0;i<=points.Count;i++){  // ↳ Auch das Ende der Vorlage beendet die letzte Kontur.
            if(i<points.Count&&points[i]!=Break)continue;  // ↳ Die übrigen Einträge sind Randpunkte.
            var ring=new Cell[i-first];  // ↳ Leere Inseln bleiben für die Prüfung fehlerhafter Trenner sichtbar.
            for(int j=0;j<ring.Length;j++)ring[j]=points[first+j];  // ↳ Kopiert nur die Punkte dieser Insel.
            yield return ring;  // ↳ Übergibt den geschlossenen Umriss ohne doppelten Anfangspunkt.
            first=i+1;  // ↳ Überspringt genau den Trenner.
        }  // ↳ Ende der Aufteilung.
    }  // ↳ Ende des Konturlesers.

    public static bool ValidContours(Cell[] points)=>points!=null&&InkForms(points).Hint=="";  // ↳ Prüft Vorlagen unabhängig von Grundstücken und aktuellen Aufträgen.
    internal static BedDraft InkForms(IReadOnlyList<Cell> points){  // ↳ Baut Vorschau und gespeicherte Vorlagen mit derselben Geometrie auf.
        if(points.Count==0)return new([],[],"Zeichne mit der linken Maustaste ein Beet.");  // ↳ Kein Auftrag ohne Umriss.
        if(points.Count>InkLimit)return new([],[],"Teile die Zeichnung auf. Ein Entwurf fasst höchstens 4.096 Punkte.");  // ↳ Zählt auch die Trenner zwischen Beeten.
        List<BedOutline> forms=[];  // ↳ Hält jede zusammenhängende Kontur einzeln fest.
        HashSet<Cell> occupied=[];  // ↳ Ein Bodenmeter kann nur zu einem Beet gehören.
        string hint="";  // ↳ Bewahrt den ersten Sperrgrund für die Bedienung.
        foreach(var ring in Contours(points)){  // ↳ Prüft auch die letzte und jede leere Insel.
            if(forms.Count>=Valley.WorkLimit)return new([],[],"Zeichne weniger einzelne Beete.");  // ↳ Vermeidet mehr Geometrie als ein Hof gleichzeitig beauftragen kann.
            var form=new BedOutline(PlotStyle.InkBed,ring);  // ↳ Ermittelt die Fläche aus den tatsächlichen Zentimeterecken.
            if(form.Cells.Count==0)return new([],[],form.Problem);  // ↳ Unbrauchbare oder gekreuzte Umrisse dürfen nicht gezeichnet oder gebucht werden.
            if(hint==""&&form.Problem!="")hint=form.Problem;  // ↳ Zeigt bei kleinen Inseln schon die gemessene Fläche an.
            if(hint==""&&form.Cells.Any(c=>!occupied.Add(c)))hint="Zwei Beete teilen einen Bodenmeter. Verbinde die Spuren oder lasse mehr Abstand.";  // ↳ Sperrt auch getrennte Inseln im selben Meter.
            forms.Add(form);  // ↳ Behält die sichtbaren Konturen auch bei einer gesperrten Bestätigung.
        }  // ↳ Ende der geometrischen Prüfung.
        return new([],hint==""?[]:forms.Select(b=>b.Anchor).ToList(),hint){Painted=forms.ToArray()};  // ↳ Bei einem Fehler gilt die Sperre für den vollständigen Entwurf.
    }  // ↳ Ende der Konturprüfung.
    public const int Limit=4;  // ↳ Begrenzt den Durchmesser auf neun Wiesenmeter.
    public const int FineScale=10,FineLimit=4096,MinFinePixels=FineScale*FineScale/2;  // ↳ Teilt jeden Meter in zehn Schritte und begrenzt die gespeicherte Pixelzahl.
    public static Cell Metre(Cell pixel)=>new((int)Math.Floor(pixel.X/(double)FineScale),(int)Math.Floor(pixel.Z/(double)FineScale));  // ↳ Ordnet auch negative Pixel dem darunterliegenden Meter zu.
    public static bool FineInside(Cell pixel)=>Metre(pixel).Inside;  // ↳ Hält den feinen Pinsel auf derselben Karte wie die übrigen Werkzeuge.
    // Der runde Mähpinsel (BP-046.03) trifft Zehntelmeter statt ganzer Wiesenmeter. Sein Durchmesser bleibt
    // bei 1, 3, 5, 7 oder 9 m, die Fläche ergibt sich aus den tatsächlich überstrichenen Pixeln.
    public const int LawnLimit=FineScale*FineScale*1024;  // ↳ Ein Entwurf des runden Wiesenpinsels fasst höchstens 1.024 m² in Zehntelmetern.
    public static int LawnReach(int radius)=>(2*radius+1)*FineScale/2;  // ↳ Halber Durchmesser in Pixeln: 5 Pixel für Ø 1 m bis 45 Pixel für Ø 9 m.
    public static IEnumerable<Cell> LawnTrail(Cell a,Cell b,int radius)  // ↳ Liefert alle Pixel, deren Mitte höchstens einen Pinselradius von der Strecke a–b entfernt liegt.
    {  // ↳ Beginn der runden Mähspur.
        if(radius<0||radius>Limit||!FineInside(a)||!FineInside(b))yield break;  // ↳ Lehnt ungültige Größen und Punkte außerhalb der Karte vor jeder Rechnung ab.
        long reach=LawnReach(radius),dx=b.X-a.X,dz=b.Z-a.Z,length=dx*dx+dz*dz;  // ↳ Ganze Zahlen halten die Kante in beiden Zugrichtungen gleich.
        for(int z=Math.Min(a.Z,b.Z)-(int)reach;z<=Math.Max(a.Z,b.Z)+reach;z++)  // ↳ Durchläuft nur das umschließende Rechteck der Kapsel.
            for(int x=Math.Min(a.X,b.X)-(int)reach;x<=Math.Max(a.X,b.X)+reach;x++){  // ↳ Prüft jedes Pixel dieses Rechtecks genau einmal.
                long px=x-a.X,pz=z-a.Z,along=px*dx+pz*dz;  // ↳ Lage des Pixels gegenüber dem Anfang und entlang der Strecke.
                long ex=x-b.X,ez=z-b.Z,across=px*dz-pz*dx;  // ↳ Abstand zum Ende und seitlicher Versatz als Kreuzprodukt.
                bool near=along<=0?px*px+pz*pz<=reach*reach:  // ↳ Vor dem Anfang zählt der Abstand zum ersten Punkt.
                    along>=length?ex*ex+ez*ez<=reach*reach:  // ↳ Hinter dem Ende zählt der Abstand zum letzten Punkt.
                    across*across<=reach*reach*length;  // ↳ Dazwischen der senkrechte Abstand, ohne Division und Rundung.
                if(near&&FineInside(new(x,z)))yield return new(x,z);  // ↳ Schneidet die Spur am Kartenrand ab.
            }  // ↳ Ende der Zeile.
    }  // ↳ Ende der runden Mähspur.
    // Umriss einer Pixelfläche für die Vorschau: Die Linie läuft zwischen den Pixelmitten (Marching Squares).
    // Ecken werden dabei schräg abgeschnitten, sodass Kreise rund statt treppig oder eckig erscheinen.
    static readonly (int A,int B)[][] Edges=[[],[(3,0)],[(0,1)],[(3,1)],[(1,2)],[(3,0),(1,2)],[(0,2)],[(3,2)],  // ↳ Je Fall die Kantenpaare: 0 oben, 1 rechts, 2 unten, 3 links.
        [(2,3)],[(0,2)],[(0,1),(2,3)],[(1,2)],[(3,1)],[(0,1)],[(3,0)],[]];  // ↳ Diagonale Fälle trennen die beiden Ecken.
    public static List<Vector2[]> Outline(IReadOnlyCollection<Cell> pixels)  // ↳ Liefert geschlossene Linienzüge in Weltmetern.
    {  // ↳ Beginn des Umrisses.
        List<Vector2[]> loops=[];  // ↳ Außenränder und Löcher als eigene Züge.
        if(pixels.Count==0)return loops;  // ↳ Ohne Spur gibt es keinen Rand.
        int left=pixels.Min(p=>p.X)-1,top=pixels.Min(p=>p.Z)-1;  // ↳ Ein Pixel Rand, damit jede Fläche ringsum geschlossen ist.
        int width=pixels.Max(p=>p.X)-left+2,height=pixels.Max(p=>p.Z)-top+2;  // ↳ Größe des Rasters samt Rand.
        var set=new bool[width*height];  // ↳ Dichte Tabelle statt Hashzugriff für jeden Nachbarn.
        foreach(var p in pixels)set[(p.Z-top)*width+p.X-left]=true;  // ↳ Markiert die gemalten Pixel.
        Dictionary<long,List<long>> links=[];  // ↳ Jeder Kantenmittelpunkt verbindet genau zwei Teilstücke.
        static long Key(int x,int z)=>(long)x<<32|(uint)z;  // ↳ Punkte in halben Pixeln, verlustfrei als Schlüssel.
        void Link(long a,long b){  // ↳ Trägt ein Teilstück in beiden Richtungen ein.
            if(!links.TryGetValue(a,out var la))links[a]=la=[];la.Add(b);  // ↳ Nachbar von a.
            if(!links.TryGetValue(b,out var lb))links[b]=lb=[];lb.Add(a);  // ↳ Nachbar von b.
        }  // ↳ Ende der Verknüpfung.
        for(int z=0;z+1<height;z++)  // ↳ Jede Zelle aus vier benachbarten Pixelmitten.
            for(int x=0;x+1<width;x++){  // ↳ Zeilenweise von West nach Ost.
                int i=z*width+x;  // ↳ Index der linken oberen Ecke.
                int kind=(set[i]?1:0)|(set[i+1]?2:0)|(set[i+1+width]?4:0)|(set[i+width]?8:0);  // ↳ Welche der vier Ecken zur Fläche gehören.
                foreach(var (a,b) in Edges[kind]){  // ↳ Höchstens zwei Teilstücke je Zelle.
                    int gx=2*(x+left)+1,gz=2*(z+top)+1;  // ↳ Linke obere Pixelmitte in halben Pixeln.
                    long Mid(int edge)=>edge switch{0=>Key(gx+1,gz),1=>Key(gx+2,gz+1),2=>Key(gx+1,gz+2),_=>Key(gx,gz+1)};  // ↳ Mitte der jeweiligen Zellkante.
                    Link(Mid(a),Mid(b));  // ↳ Verbindet die beiden geschnittenen Kanten.
                }  // ↳ Ende der Teilstücke.
            }  // ↳ Ende der Zeile.
        while(links.Count>0){  // ↳ Folgt jedem Rand einmal ganz herum.
            var first=links.Keys.First();var ring=new List<Vector2>();  // ↳ Beginnt an einem beliebigen offenen Punkt.
            long previous=first,current=first;  // ↳ Merkt die Laufrichtung.
            do{  // ↳ Geht von Punkt zu Punkt.
                ring.Add(new((int)(current>>32)/(2f*FineScale),(int)current/(2f*FineScale)));  // ↳ Halbe Pixel in Weltmeter umrechnen.
                var next=links[current];links.Remove(current);  // ↳ Jeder Punkt gehört genau zu einem Rand.
                long step=next[0]!=previous||next.Count<2?next[0]:next[1];  // ↳ Nicht zurück zum vorigen Punkt.
                if(ring.Count==1)step=next[0];  // ↳ Am Anfang ist jede Richtung recht.
                previous=current;current=step;  // ↳ Weiter zum nächsten Kantenmittelpunkt.
            }while(links.ContainsKey(current));  // ↳ Endet wieder am Anfang.
            List<Vector2> simple=[];  // ↳ Lässt Punkte auf einer Geraden weg.
            for(int k=0;k<ring.Count;k++){  // ↳ Prüft jeden Punkt mit seinen Nachbarn.
                var a=ring[(k+ring.Count-1)%ring.Count];var b=ring[k];var c=ring[(k+1)%ring.Count];  // ↳ Vorgänger, Punkt und Nachfolger.
                var u=b-a;var v=c-b;  // ↳ Richtung davor und danach.
                if(MathF.Abs(u.X*v.Y-u.Y*v.X)>1e-6f)simple.Add(b);  // ↳ Nur Knicke bleiben erhalten.
            }  // ↳ Ende der Vereinfachung.
            if(simple.Count>=3)loops.Add(simple.ToArray());  // ↳ Ein Rand braucht mindestens drei Ecken.
        }  // ↳ Ende der Ränder.
        return loops;  // ↳ Fertige Linienzüge in Weltmetern.
    }  // ↳ Ende des Umrisses.
    public static IEnumerable<Cell> Disc(Cell centre,int radius)=>Stamp(centre,radius,false);  // ↳ Behält den bisherigen Pinsel in Metern.
    public static IEnumerable<Cell> FineDisc(Cell centre,int radius)=>Stamp(centre,radius,true);  // ↳ Stempelt ein, drei oder fünf Pixel breit.
    static IEnumerable<Cell> Stamp(Cell centre,int radius,bool fine)  // ↳ Verwendet dieselbe Kreisregel auf beiden Rastern.
    {  // ↳ Beginn des Pinselabdrucks.
        bool Inside(Cell c)=>fine?FineInside(c):c.Inside;  // ↳ Prüft die Koordinaten in der jeweiligen Einheit.
        if(radius<0||radius>(fine?2:Limit)||!Inside(centre))yield break;  // ↳ Lehnt eine ungültige Spitze vor der ersten Verschiebung ab.
        for(int z=-radius;z<=radius;z++)  // ↳ Steuert die Schleife mit int z=-radius;z<=radius;z++)
            for(int x=-radius;x<=radius;x++){  // ↳ Steuert die Schleife mit int x=-radius;x<=radius;x++)
                var cell=centre.Offset(x,z);  // ↳ Ermittelt cell für Disc.
                if(x*x+z*z<=radius*radius&&Inside(cell))yield return cell;  // ↳ Schneidet den Kreis am Kartenrand ab.
            }  // ↳ Ende der Spalte.
    }  // ↳ Ende des Pinselabdrucks.

    // Durchlaufe alle geschnittenen Felder. Bei exakt getroffenen Gitterecken
    // nehmen wir in beiden Richtungen denselben der zwei kürzesten Übergänge.
    public static IEnumerable<Cell> Sweep(Cell a,Cell b)=>a.Inside&&b.Inside?Trace(a,b):[];  // ↳ Verbindet zwei gültige Meterzellen.
    public static IEnumerable<Cell> FineSweep(Cell a,Cell b)=>FineInside(a)&&FineInside(b)?Trace(a,b):[];  // ↳ Verbindet zwei gültige Pixel auch bei schnellen Bewegungen.
    static IEnumerable<Cell> Trace(Cell a,Cell b)  // ↳ Durchläuft beide Raster mit identischer Eckregel.
    {  // ↳ Beginn der Spur.
        int dx=Math.Abs(b.X-a.X),dz=Math.Abs(b.Z-a.Z);  // ↳ Setzt dx auf Math.Abs(b.X-a.X),dz=Math.Abs(b.Z-…
        int sx=Math.Sign(b.X-a.X),sz=Math.Sign(b.Z-a.Z);  // ↳ Setzt sx auf Math.Sign(b.X-a.X),sz=Math.Sign(b.…
        int i=0,j=0;  // ↳ Setzt i auf 0,j=0;
        yield return a;  // ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        while(i<dx||j<dz){  // ↳ Steuert die Schleife mit i<dx||j<dz)
            int side=(2*i+1)*dz-(2*j+1)*dx;  // ↳ Setzt side auf (2*i+1)*dz-(2*j+1)*dx;
            if(side<0||side==0&&sx<0){i++;a=a.Offset(sx,0);}  // ↳ Prüft die Bedingung (side<0||side==0&&sx<0){i++;a=a.Offset(sx,0);}
            else{j++;a=a.Offset(0,sz);}  // ↳ Verarbeitet den übrigen Fall.
            yield return a;  // ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        }  // ↳ Ende von Sweep
    }  // ↳ Ende von Sweep

    // Pro Kante bleibt der Boden rechts. So braucht ein langes Beet nur einen Rand.
    // Innenlöcher und Berührungen in einem einzigen Eckpunkt brauchen mehrere Ränder.
    internal static Vector2[] Rim(IReadOnlyCollection<Cell> marks,bool fine=false)  // ↳ Verfolgt einen geschlossenen Rand in der jeweiligen Rastereinheit.
    {  // ↳ Beginn von Rim
        var set=marks.ToHashSet();  // ↳ Ermittelt set für Rim.
        if(set.Count==0||set.Count!=marks.Count)return [];  // ↳ Prüft die Bedingung (set.Count==0||set.Count!=marks.Count)return [];
        var next=new Dictionary<Cell,Cell>();  // ↳ Ermittelt next für Rim.
        foreach(var c in set){  // ↳ Steuert die Schleife mit var c in set)
            var e=c.Offset(1,0);var se=c.Offset(1,1);var s=c.Offset(0,1);  // ↳ Ermittelt e für Rim.
            if(!set.Contains(c.Offset(0,-1))&&!next.TryAdd(c,e)||  // ↳ Prüft die Bedingung (!set.Contains(c.Offset(0,-1))&&!next.TryAdd(c,e…
               !set.Contains(e)&&!next.TryAdd(e,se)||  // ↳ Ergänzt den freien Ostrand.
               !set.Contains(s)&&!next.TryAdd(se,s)||  // ↳ Ergänzt den freien Südrand.
               !set.Contains(c.Offset(-1,0))&&!next.TryAdd(s,c))return [];  // ↳ Bricht bei einer mehrdeutigen Ecke ab, um den Rand aufzuteilen.
        }  // ↳ Ende von Rim
        var first=next.Keys.MinBy(p=>(p.Z,p.X));  // ↳ Ermittelt first für Rim.
        var cursor=first;  // ↳ Ermittelt cursor für Rim.
        var ring=new List<Vector2>();  // ↳ Ermittelt ring für Rim.
        do{  // ↳ Beginnt den Rundgang am obersten Randpunkt.
            ring.Add(new(cursor.X,cursor.Z));  // ↳ Ruft ring.Add auf.
            if(!next.Remove(cursor,out cursor))return [];  // ↳ Prüft die Bedingung (!next.Remove(cursor,out cursor))return [];
        }while(cursor!=first);  // ↳ Schließt den Rundgang erst bei Rückkehr zum Ausgangspunkt.
        if(next.Count!=0)return [];  // ↳ Prüft die Bedingung (next.Count!=0)return [];

        // Runde nur die nach außen zeigenden Ecken nach innen ab. Eine
        // ausgesparte Wiese, ein Weg oder ein fremdes Feld bleibt ganz frei.
        List<Vector2> rim=[];  // ↳ Sammelt die gerundeten Außenkanten.
        for(int i=0;i<ring.Count;i++){  // ↳ Steuert die Schleife mit int i=0;i<ring.Count;i++)
            var p=ring[i];  // ↳ Ermittelt p für Rim.
            var incoming=p-ring[(i+ring.Count-1)%ring.Count];  // ↳ Ermittelt incoming für Rim.
            var outgoing=ring[(i+1)%ring.Count]-p;  // ↳ Ermittelt outgoing für Rim.
            float cross=incoming.X*outgoing.Y-incoming.Y*outgoing.X;  // ↳ Setzt cross auf incoming.X*outgoing.Y-incoming.Y*o…
            if(cross==0)continue;  // ↳ Prüft die Bedingung (cross==0)continue;
            if(fine){rim.Add(p/FineScale);continue;}  // ↳ Behält die scharfe Ecke und rechnet erst hier in Weltmeter um.
            if(cross<0){rim.Add(p);continue;}  // ↳ Prüft die Bedingung (cross<0){rim.Add(p);continue;}
            for(int k=0;k<=4;k++){  // ↳ Steuert die Schleife mit int k=0;k<=4;k++)
                float angle=k*MathF.PI/8;  // ↳ Setzt angle auf k*MathF.PI/8;
                rim.Add(p+.44f*((MathF.Sin(angle)-1)*incoming+(1-MathF.Cos(angle))*outgoing));  // ↳ Ruft rim.Add auf.
            }  // ↳ Ende von Rim
        }  // ↳ Ende von Rim
        return rim.ToArray();  // ↳ Liefert rim.ToArray()
    }  // ↳ Ende von Rim

    internal static IEnumerable<List<Cell>> Islands(IEnumerable<Cell> cells)  // ↳ Trennt nur Flächen ohne gemeinsame Kanten voneinander.
    {  // ↳ Beginn der Flächensuche.
        var left=cells.ToHashSet();  // ↳ Ermittelt left für Beds.
        Queue<Cell> queue=new();  // ↳ Merkt benachbarte Zellen für die Flächensuche.
        foreach(var seed in left.OrderBy(c=>c.Z).ThenBy(c=>c.X).ToArray()){  // ↳ Steuert die Schleife mit var seed in…
            if(!left.Remove(seed))continue;  // ↳ Prüft die Bedingung (!left.Remove(seed))continue;
            List<Cell> island=[];  // ↳ Sammelt zusammenhängende Wiesenmeter eines Beets.
            queue.Enqueue(seed);  // ↳ Ruft queue.Enqueue auf.
            while(queue.TryDequeue(out var c)){  // ↳ Steuert die Schleife mit queue.TryDequeue(out var c))
                island.Add(c);  // ↳ Ruft island.Add auf.
                void Visit(Cell n){if(left.Remove(n))queue.Enqueue(n);}  // ↳ Deklariert void Visit
                Visit(c.Offset(0,-1));Visit(c.Offset(1,0));Visit(c.Offset(0,1));Visit(c.Offset(-1,0));  // ↳ Ruft Visit auf.
            }  // ↳ Ende von Visit
            yield return island;  // ↳ Liefert jede zusammenhängende Fläche genau einmal.
        }  // ↳ Ende der Suche nach weiteren Startpunkten.
    }  // ↳ Ende der Flächensuche.

    // Der Meterpinsel teilt einen Ring mit Loch in mehrere gültige Beete.
    internal static IEnumerable<BedOutline> Beds(IEnumerable<Cell> cells)  // ↳ Erhält die bisherige Aufteilung der großen Pinselspur.
    {  // ↳ Beginn der Aufteilung.
        foreach(var island in Islands(cells)){  // ↳ Bearbeitet jede Insel unabhängig.
            var form=new BedOutline(PlotStyle.Paint,island.ToArray());  // ↳ Erstellt die gerundete Meterkontur.
            if(form.Problem==""||island.Count==1){yield return form;continue;}  // ↳ Prüft die Bedingung (form.Problem==""||island.Count==1){yield…
            int min=island.Min(c=>c.X),max=island.Max(c=>c.X);  // ↳ Setzt min auf island.Min(c=>c.X),max=island.Max(…
            if(min==max){yield return form;continue;}  // ↳ Prüft die Bedingung (min==max){yield return form;continue;}
            int cut=min+(max-min)/2;  // ↳ Setzt cut auf min+(max-min)/2;
            foreach(var part in island.GroupBy(c=>c.X<=cut))  // ↳ Steuert die Schleife mit var part in island.GroupBy(c=>c.X<=cut))
                foreach(var field in Beds(part))yield return field;  // ↳ Steuert die Schleife mit var field in Beds(part))yield return field;
        }  // ↳ Ende von Visit
    }  // ↳ Ende von Visit
}  // ↳ Ende von Visit

public sealed partial class Valley  // ↳ Erweitert den Hof um die gemeinsame Prüfung der gemalten Beete.
{  // ↳ Beginn von Visit
    public BedDraft InspectPaint(IReadOnlyList<Cell> marks)  // ↳ Definiert die Aktion InspectPaint.
    {  // ↳ Beginn von InspectPaint
        if(marks.Count==0)return new([],[],"Ziehe mit gedrückter linker Maustaste über die Wiese.");  // ↳ Prüft die Bedingung (marks.Count==0)return new([],[],"Ziehe mit…
        if(marks.Count>1024||marks.Any(p=>!p.Inside))return new([],[],"Markiere bis zu 1.024 m² innerhalb der Karte.");  // ↳ Prüft die Bedingung (marks.Count>1024||marks.Any(p=>!p.Inside))retur…
        var forms=FieldBrush.Beds(marks).Take(WorkLimit+1).ToArray();  // ↳ Ermittelt forms für InspectPaint.
        return InspectPainted(forms);  // ↳ Prüft alle Meterbeete gemeinsam gegen die laufenden Arbeiten.
    }  // ↳ Ende der Meterprüfung.

    public BedDraft InspectInk(IReadOnlyList<Cell> points){  // ↳ Misst zuerst den Umriss und prüft dann den Baugrund jeder Insel.
        var draft=FieldBrush.InkForms(points);  // ↳ Erhält auch die Fläche eines noch zu kleinen Beets.
        return draft.Hint==""?InspectPainted(draft.Painted!):draft;  // ↳ Eigentum, Belegung und Erreichbarkeit gelten wie beim Meterpinsel.
    }  // ↳ Ende der freien Beetvorschau.

    public BedDraft InspectFinePaint(IReadOnlyList<Cell> pixels)  // ↳ Prüft die vollständige Pixelspur vor der Vergabe von Aufträgen.
    {  // ↳ Beginn der Feinprüfung.
        if(pixels.Count==0)return new([],[],"Male mit gedrückter linker Maustaste ein Beet.");  // ↳ Leere Entwürfe erzeugen keine Arbeit.
        if(pixels.Count>FieldBrush.FineLimit)return new([],[],"Höchstens 4.096 Pixel pro Entwurf. Teile die Fläche auf.");  // ↳ Begrenzt auch Entwürfe mit mehreren Inseln.
        if(!pixels.All(FieldBrush.FineInside))return new([],[],"Die feine Spur muss auf die Karte passen.");  // ↳ Verhindert stilles Abschneiden einer Vorlage.
        if(pixels.Distinct().Count()!=pixels.Count)return new([],[],"Ein Pixel ist doppelt markiert.");  // ↳ Verhindert eine doppelt gezählte Fläche.
        List<BedOutline> forms=[];  // ↳ Sammelt nur geometrisch gültige Inseln.
        HashSet<Cell> occupied=[];  // ↳ Die Belegung des Hofs bleibt in ganzen Metern.
        foreach(var island in FieldBrush.Islands(pixels)){  // ↳ Verbindet mehrere Striche nur an gemeinsamen Kanten.
            var form=new BedOutline(PlotStyle.FinePaint,island.ToArray());  // ↳ Berechnet die Kontur wie beim Laden.
            if(form.Problem!="")return new([],[],form.Problem);  // ↳ Verwirft bei einer ungültigen Insel den gesamten Auftrag.
            if(form.Cells.Any(c=>!occupied.Add(c)))return new([],[],"Zwei Beete teilen einen Bodenmeter. Verbinde die Spuren oder lasse mehr Abstand.");  // ↳ Verhindert doppelt reservierte Bodenmeter.
            forms.Add(form);  // ↳ Hält die geprüfte Fläche für die gemeinsame Standortprüfung fest.
        }  // ↳ Ende der Inselprüfung.
        return InspectPainted(forms.ToArray());  // ↳ Nutzt dieselben Arbeitsgrenzen und Sperrgründe wie der Meterpinsel.
    }  // ↳ Ende der Feinprüfung.

    BedDraft InspectPainted(BedOutline[] forms)  // ↳ Prüft Warteschlange und Standort aller gemalten Beete.
    {  // ↳ Beginn der gemeinsamen Prüfung.
        if(Player.Jobs.Count+forms.Length>WorkLimit)return new([],[],"Zu viele einzelne Beete. Verbinde einige Flächen oder teile den Auftrag.");  // ↳ Reserviert keine Teilmenge eines zu großen Auftrags.
        BedDraft result=new([],[],""){Painted=forms};  // ↳ Hält Konturen und Sperrgründe für den Entwurf zusammen.
        foreach(var form in forms){  // ↳ Steuert die Schleife mit var form in forms)
            var test=InspectForm(form);  // ↳ Ermittelt test für InspectPaint.
            if(test.Ready.Count==1)result.Ready.Add(form.Anchor);  // ↳ Prüft die Bedingung (test.Ready.Count==1)result.Ready.Add(form.Ancho…
            else{  // ↳ Verarbeitet den übrigen Fall.
                result.Skipped.Add(form.Anchor);  // ↳ Ruft result.Skipped.Add auf.
                if(result.Hint=="")result=result with{Hint=test.Hint};  // ↳ Prüft die Bedingung (result.Hint=="")result=result…
            }  // ↳ Ende von InspectPaint
        }  // ↳ Ende von InspectPaint
        return result;  // ↳ Liefert result
    }  // ↳ Ende von InspectPaint

    Bloom.Result PreparePaint(BedDraft plan,bool raised)  // ↳ Übernimmt nur einen vollständig geprüften Entwurf.
    {  // ↳ Beginn der Auftragsvergabe.
        if(plan.Hint!="")return Bloom.Result.No(plan.Hint);  // ↳ Prüft die Bedingung (plan.Hint!="")return…
        foreach(var form in plan.Painted!)  // ↳ Steuert die Schleife mit var form in plan.Painted!)
            Player.Jobs.Add(new("hoe",form.Anchor){Raised=raised,Form=form});  // ↳ Ruft Player.Jobs.Add auf.
        return Bloom.Result.Yes($"{plan.Area:0.##} m² geplant · "+(plan.Ready.Count==1?"ein Beet":$"{plan.Ready.Count} Beete"));  // ↳ Liefert Bloom.Result.Yes($"{plan.Area:0.##} m² geplant…
    }  // ↳ Ende von InspectPaint
}  // ↳ Ende von InspectPaint
