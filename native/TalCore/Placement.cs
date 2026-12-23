using System.Numerics;  // ↳ Verwendet die Punkte der Beetumrisse und der gebauten Wegstücke.
namespace Tal;  // ↳ Hält Platzierung und Ladeprüfung im gemeinsamen Spielkern.

public readonly partial struct Footprint  // ↳ Vergleicht Grundflächen unabhängig von den berührten Meterfeldern.
{  // ↳ Beginn der Konturprüfung.
    const double Margin=1e-8;  // ↳ Fängt Rundungsreste der Winkelfunktionen an gemeinsamen Kanten ab.
    public bool Intersects(Footprint other){  // ↳ Prüft die vier Trennachsen zweier beliebig gedrehter Rechtecke.
        double dx=other.x-x,dz=other.z-z;  // ↳ Misst den Mittelpunktabstand in Weltkoordinaten.
        if(Math.Abs(dx)>=rx+other.rx-Margin||Math.Abs(dz)>=rz+other.rz-Margin)return false;  // ↳ Entfernte Hüllrechtecke brauchen keine weitere Prüfung.
        double along=Math.Abs(c*other.c+s*other.s),across=Math.Abs(c*other.s-s*other.c);  // ↳ Berechnet die Projektion der jeweiligen Seiten auf die andere Richtung.
        return Math.Abs(dx*c+dz*s)<w+along*other.w+across*other.d-Margin&&  // ↳ Prüft die Breite des ersten Rechtecks.
            Math.Abs(dz*c-dx*s)<d+across*other.w+along*other.d-Margin&&  // ↳ Prüft die Tiefe des ersten Rechtecks.
            Math.Abs(dx*other.c+dz*other.s)<other.w+along*w+across*d-Margin&&  // ↳ Prüft auch die Breite des gedrehten Nachbarn.
            Math.Abs(dz*other.c-dx*other.s)<other.d+across*w+along*d-Margin;  // ↳ Nur eine positive Schnittfläche blockiert den Bau.
    }  // ↳ Ende der Rechteckprüfung.
    internal bool Contains(double px,double pz,double extra=0){  // ↳ Testet einen Punkt mit optionaler Laufbreite.
        var (a,b)=Local(px,pz);  // ↳ Dreht den Punkt in das System der beiden Wände.
        return Math.Abs(a)<w+extra-Margin&&Math.Abs(b)<d+extra-Margin;  // ↳ Ein Punkt genau auf dem Rand gilt als frei.
    }  // ↳ Ende der Punktprobe.
    static bool Interval(double a,double b,double width,ref double first,ref double last){  // ↳ Begrenzt einen Streckenabschnitt auf den Innenbereich einer Achse.
        if(Math.Abs(a-b)<Margin)return Math.Abs(a)<width;  // ↳ Eine parallele Strecke bleibt vollständig innen oder außen.
        double start=(-width-a)/(b-a),end=(width-a)/(b-a);  // ↳ Schneidet die beiden gegenüberliegenden Seiten.
        first=Math.Max(first,Math.Min(start,end));  // ↳ Wählt den spätesten Eintritt beider Achsen.
        last=Math.Min(last,Math.Max(start,end));  // ↳ Wählt den frühesten Austritt.
        return first<last;  // ↳ Ein einzelner Berührungspunkt ist kein Durchgang.
    }  // ↳ Ende der Achsenprüfung.
    internal bool Crosses(double ax,double az,double bx,double bz,double extra=0){  // ↳ Prüft eine Kante des Beets oder einen Wegabschnitt gegen den Grundriss.
        var a=Local(ax,az);var b=Local(bx,bz);  // ↳ Bezieht beide Enden auf dieselbe gedrehte Fläche.
        double first=0,last=1;  // ↳ Beschränkt den Test auf die vorliegende Strecke.
        return Interval(a.Across,b.Across,w+extra-Margin,ref first,ref last)&&  // ↳ Schneidet an den Seitenwänden.
            Interval(a.Forward,b.Forward,d+extra-Margin,ref first,ref last);  // ↳ Schneidet zusätzlich an Vorderwand und Rückwand.
    }  // ↳ Ende der Streckenprüfung.
    internal bool Intersects(IReadOnlyList<Vector2> rim){  // ↳ Prüft auch konkave Beete mit ausgesparten Ecken.
        bool inside=false;  // ↳ Erkennt eine vollständig umschlossene Grundfläche ohne Kantenschnitt.
        for(int i=0,j=rim.Count-1;i<rim.Count;j=i++){  // ↳ Schließt den letzten Punkt wieder an den ersten an.
            var a=rim[j];var b=rim[i];  // ↳ Verwendet die im Spiel sichtbare Kante.
            if(Crosses(a.X,a.Y,b.X,b.Y))return true;  // ↳ Eine durch das Innere laufende Kante belegt den Standort.
            if((a.Y>z)!=(b.Y>z)&&x<a.X+(z-a.Y)*(b.X-a.X)/(b.Y-a.Y))inside=!inside;  // ↳ Prüft die Lage der Mitte mit der geraden oder ungeraden Zahl von Strahlschnitten.
        }  // ↳ Ende der Umrissprüfung.
        return inside;  // ↳ Ein umschlossener Baukörper belegt ebenfalls Fläche.
    }  // ↳ Ende des Flächenvergleichs.
}  // ↳ Ende der Grundrissgeometrie.

public sealed partial record Site  // ↳ Verbindet die Konturen aus Bauplanung, Wegbau und Garten.
{  // ↳ Beginn der gemeinsamen Belegungsregeln.
    public static bool FreePosition(string kind)=>Rotatable(kind)||kind is "lamp" or "pot" or "apple";  // ↳ Bei Obstbäumen ist nur der Pflanzort frei wählbar. Verwurzelte Bäume bleiben stehen.
    internal const double Passage=.25;  // ↳ Hält für die Figur einen halben Meter Durchgang frei.
    internal bool Closes(Cell cell)=>Fence!=null?FenceCloses(cell):Has(cell)&&(Pivot==null||Shape.Contains(cell.X+.5,cell.Z+.5,Passage));  // ↳ Eine freie Ecke im Randfeld kann begehbar bleiben.
    internal IEnumerable<Cell> Obstacles()=>House!=null?House.Blocked:Pivot==null&&Fence==null?Cells():Cells().Where(Closes);  // ↳ Räume des Eigenheims bleiben begehbar bis auf stehende Möbel, seine Wände sperren nur Kanten im Wegnetz.
    internal bool BlocksEntrance(Site building){  // ↳ Schützt den Laufpunkt und den kurzen Weg von dort zur Tür.
        if(Kind=="path"||!building.Entrance)return false;  // ↳ Wege vor der Tür bleiben möglich.
        var door=building.Door;  // ↳ Nutzt denselben Zielpunkt wie Personal und Spieler.
        if(Closes(door))return true;  // ↳ Der Laufpunkt muss Platz für die Figur lassen.
        if(Fence!=null)return FenceAcrossDoor(building);  // ↳ Prüft die tatsächliche Zaunlinie vor dem Zugang.
        if(!building.Angled||!building.Solid||!Solid)return false;  // ↳ Eine in der Feldkante sitzende Tür hat keinen zusätzlichen Anlauf.
        var entry=building.Shape.World(building.Outline=="pond"?0:-building.Extension*building.Spec.Width*.5,building.Depth*.5);  // ↳ Ermittelt die Mitte des vorderen Tors am tatsächlichen Grundriss.
        return Shape.Crosses(entry.X,entry.Z,door.X+.5,door.Z+.5);  // ↳ Verhindert eine Wand zwischen der erreichbaren Zelle und der Tür.
    }  // ↳ Ende des Türschutzes.
    internal bool CutsArc(CircularWalk arc,Cell cell){  // ↳ Prüft ausschließlich das an dieser Stelle vorhandene Teilstück des Bogens.
        if(Fence!=null)return FenceHitsPath(arc,cell);  // ↳ Prüft die Zaunlinie gegen den tatsächlichen Wegbogen.
        if(!Has(cell))return false;  // ↳ Unbeteiligte Felder benötigen keine Polygonprüfung.
        if(!Angled)return true;  // ↳ Ein vollständig belegtes Rasterfeld steht dem Weg im Weg.
        var shape=Shape;  // ↳ Berechnet die Drehachsen einmal für alle Streifen des Wegstücks.
        foreach(var strip in arc.Layout().Tiles[cell])  // ↳ Die Unterteilung entspricht der sichtbaren Wegekante.
            if(shape.Intersects(strip.Select(p=>p.At).ToArray()))return true;  // ↳ Keine Sperre allein durch eine freie Ecke derselben Zelle.
        return false;  // ↳ Alle gebauten Teilstreifen liegen außerhalb des Grundrisses.
    }  // ↳ Ende der Bogenprüfung.
    public bool Intersects(Site other){  // ↳ Dieselbe Regel gilt für Neubau, Versetzen, Eigenbau und das Laden.
        if(Fence!=null)return FenceIntersects(other);  // ↳ Nutzt den schmalen Verlauf statt der umgebenden Meterzellen.
        if(other.Fence!=null)return other.FenceIntersects(this);  // ↳ Dasselbe Ergebnis bei umgekehrter Baureihenfolge.
        if(Arc is {} a)return other.CutsArc(a,At);  // ↳ Prüft nur das gebaute Bogenstück, auch nach Teilrückbau.
        if(House is {} home)return home.Cells.Any(other.Has);  // ↳ Die Wohnfläche des Eigenheims folgt dem tatsächlichen Grundriss statt seinem Rechteck.
        if(other.House is {} house)return house.Cells.Any(Has);  // ↳ Dasselbe Ergebnis bei umgekehrter Baureihenfolge.
        if(other.Arc is {} b)return CutsArc(b,other.At);  // ↳ Das Ergebnis ist unabhängig von der Baureihenfolge.
        if(Form is {} left)return other.Angled?other.Shape.Intersects(left.Rim):left.Cells.Any(other.Has);  // ↳ Die freie Bebauung folgt der tatsächlichen Beetkante.
        if(other.Form is {} right)return Angled?Shape.Intersects(right.Rim):right.Cells.Any(Has);  // ↳ Das Anlegen eines Beets respektiert bestehende freie Wände.
        return Shape.Intersects(other.Shape);  // ↳ Rechtecke dürfen Kanten und Randfelder gemeinsam nutzen.
    }  // ↳ Ende des Standortvergleichs.
}  // ↳ Ende der Belegungsregeln.
