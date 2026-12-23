using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Zentimeter ab der nordwestlichen Ecke der Ankerzelle, unabhängig vom Drehwinkel.
public readonly record struct FinePoint(int X,int Z)  // ↳ Bewahrt die genaue Lage innerhalb eines Meters in ganzen Zentimetern.
{  // ↳ Beginn von Footprint
    internal bool ValidFor(string kind)=>Site.FreePosition(kind)&&InCell;  // ↳ Nur frei platzierbare Typen tragen einen versetzten Mittelpunkt.
    internal bool InCell=>X is >=0 and <100&&Z is >=0 and <100;  // ↳ Der nächste volle Meter gehört bereits zur Nachbarzelle.
    public static (Cell Cell,FinePoint Point) Split(int x,int z){  // ↳ Teilt Zentimeter auch westlich und nördlich der Kartenmitte korrekt auf.
        int left=(int)Math.Floor(x/100d),top=(int)Math.Floor(z/100d);  // ↳ Setzt left auf (int)Math.Floor(x/100d),top=(int)M…
        return (new(left,top),new(x-100*left,z-100*top));  // ↳ Liefert (new(left,top),new(x-100*left,z-100*top))
    }  // ↳ Ende von ValidFor
}  // ↳ Ende von ValidFor

// Old cardinal sites retain their north-west cell and their original door.
// Oblique ones store an occupied pivot cell so every tool can still act at Site.At.
public sealed partial record Site  // ↳ Definiert den Datensatz Site
{  // ↳ Beginn von Site
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Skew {get;init;}  // ↳ Ergänzt ValidFor um [JsonIgnore(Condition=JsonIgnoreCond…
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FinePoint? Pivot {get;init;}  // ↳ Ergänzt ValidFor um [JsonIgnore(Condition=JsonIgnoreCond…
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int ExtraRows {get;init;}  // ↳ Definiert die Eigenschaft ExtraRows vom Typ int
    public int Degrees=>Dir*90+Skew;  // ↳ Degrees liefert Dir*90+Skew
    public int Rows=>ExtraRows+1;  // ↳ Rows liefert ExtraRows+1
    public int Modules=>Bays*Rows;  // ↳ Modules liefert Bays*Rows
    public int Width=>House?.Width??Form?.Width??Spec.Width*Bays-Basin;  // ↳ Beim Eigenheim die Breite der Wohnfläche, sonst Beetkontur oder Bauplan.
    public int Depth=>House?.Depth??Form?.Depth??(Basin==0?Spec.Depth*Rows:4);  // ↳ Beim Eigenheim die Tiefe der Wohnfläche, sonst Beetkontur oder Bauplan.
    public bool Angled=>Skew!=0||Pivot.HasValue;  // ↳ Ermittelt Angled für die aktuelle Auswahl.
    public static bool Rotatable(string kind)=>kind is "shed" or "glass" or "stand" or "kitchen" or "coop" or "pump" or "pond" or "terrace"||ChairFinish.Linked(kind);  // ↳ Den frei stehenden Mast samt Stoffbahnen in einzelnen Gradschritten ausrichten.
    public static bool FitsStyle(string kind,int skew,int extraRows)=>  // ↳ FitsStyle liefert (skew==0||skew is >0 and <90&&Rotatable…
        (skew==0||skew is >0 and <90&&Rotatable(kind))&&  // ↳ Verknüpft die Teilausdrücke mit &&
        (extraRows==0||extraRows is 1 or 2&&kind=="shed");  // ↳ Ergänzt die Deklaration von FitsStyle
    public Cell Anchor=>Form!=null||Angled?At:At.Offset(W/2,D/2);  // ↳ Anchor liefert je nach Form!=null||Angled entweder At oder At.Offset(W/2,D/2…
    public Site Centred(Cell anchor)=>this with {At=Angled?anchor:anchor.Offset(-W/2,-D/2)};  // ↳ Centred liefert eine Kopie von this mit angepassten Werten
    public Footprint Shape=>new(this);  // ↳ Shape liefert eine neue Instanz mit (this)
}  // ↳ Ende von Site

// Occupancy is conservative: reserve a metre cell iff the interiors intersect.
// The separating axes are the world axes and both building axes. Exact contact
// at a corner or an edge does not occupy a second cell.
public readonly partial struct Footprint  // ↳ Teilt Lage, Sichtkontur und Überschneidungsprüfung zwischen beiden Dateien.
{  // ↳ Beginn von Footprint
    static readonly (double C,double S)[] Axes=Enumerable.Range(0,360)  // ↳ Initialisiert Axes mit ein Array aus Enumerable.Range(0,360) .Select(i=>(Math…
        .Select(i=>(Math.Round(Math.Cos(i*Math.PI/180),12),Math.Round(Math.Sin(i*Math.PI/180),12))).ToArray();  // ↳ Ergänzt die Argumente von Enumerable.Range(0,360)…
    readonly double x,z,c,s,w,d,rx,rz,r;  // ↳ Legt x, z, c, s, w, d, rx, rz, r vom Typ double an
    internal Footprint(System.Numerics.Vector2 a,System.Numerics.Vector2 b){  // ↳ Misst einen waagrechten Zaunriegel oder einen quadratischen Pfosten in Weltmetern.
        x=(a.X+(double)b.X)*.5;z=(a.Y+(double)b.Y)*.5;  // ↳ Die Mittellinie bleibt frei im Gelände.
        double length=System.Numerics.Vector2.Distance(a,b);  // ↳ Pfosten haben nur einen Standort.
        if(length==0){c=1;s=0;w=d=.074;}  // ↳ Deckt auch die leicht überstehende Pfostenkappe ab.
        else{c=(b.X-a.X)/length;s=(b.Y-a.Y)/length;w=length*.5;d=.033;}  // ↳ Die Streben messen wie im Modell 6,6 cm.
        rx=w*Math.Abs(c)+d*Math.Abs(s);rz=w*Math.Abs(s)+d*Math.Abs(c);  // ↳ Nur die tatsächlich berührten Zellen prüfen.
        r=.5*(Math.Abs(c)+Math.Abs(s));  // ↳ Projektion der Meterzelle für die Überlappungsprüfung.
    }  // ↳ Ende der Zaunkontur
    public Footprint(Site site){  // ↳ Initialisiert eine Instanz von Footprint
        x=site.X;z=site.Z;w=site.Width*.5;d=site.Depth*.5;  // ↳ Setzt x auf site.X
        (c,s)=Axes[site.Degrees];  // ↳ Setzt (c,s) auf Axes[site.Degrees]
        rx=w*Math.Abs(c)+d*Math.Abs(s);  // ↳ Setzt rx auf w*Math.Abs(c)+d*Math.Abs(s)
        rz=w*Math.Abs(s)+d*Math.Abs(c);  // ↳ Setzt rz auf w*Math.Abs(s)+d*Math.Abs(c)
        r=.5*(Math.Abs(c)+Math.Abs(s));  // ↳ Setzt r auf .5*(Math.Abs(c)+Math.Abs(s))
    }  // ↳ Ende von Footprint
    public (double X,double Z) World(double across,double forward)=>(x+c*across-s*forward,z+s*across+c*forward);  // ↳ World liefert (x+c*across-s*forward,z+s*across+c*forward…
    public (double Across,double Forward) Local(double px,double pz)=>((px-x)*c+(pz-z)*s,(pz-z)*c-(px-x)*s);  // ↳ Local liefert ((px-x)*c+(pz-z)*s,(pz-z)*c-(px-x)*s)
    public bool Overlaps(Cell p){  // ↳ Definiert Overlaps mit Rückgabetyp bool
        double dx=p.X+.5-x,dz=p.Z+.5-z;  // ↳ Legt dx, dz vom Typ double an
        const double eps=1e-9;  // ↳ Initialisiert eps mit 1e-9
        return Math.Abs(dx)<rx+.5-eps&&Math.Abs(dz)<rz+.5-eps&&  // ↳ Liefert Math.Abs(dx)<rx+.5-eps&&Math.Abs(dz)<rz+…
            Math.Abs(dx*c+dz*s)<w+r-eps&&Math.Abs(dz*c-dx*s)<d+r-eps;  // ↳ Verknüpft die Teilausdrücke mit <
    }  // ↳ Ende von Overlaps
    public IEnumerable<Cell> Touched(){  // ↳ Definiert Touched mit Rückgabetyp IEnumerable<Cell>
        int left=(int)Math.Floor(x-rx),top=(int)Math.Floor(z-rz);  // ↳ Legt left, top vom Typ int an
        int right=(int)Math.Ceiling(x+rx),bottom=(int)Math.Ceiling(z+rz);  // ↳ Legt right, bottom vom Typ int an
        for(int j=top;j<bottom;j++)for(int i=left;i<right;i++){  // ↳ Wiederholt den Schritt, solange j<bottom
            Cell p=new(i,j);  // ↳ Initialisiert p mit eine neue Instanz mit (i,j)
            if(Overlaps(p))yield return p;  // ↳ Gibt p als nächsten Wert aus, falls Overlaps(p)
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Touched
    public Cell Approach(double entrance){  // ↳ Definiert Approach mit Rückgabetyp Cell
        // Pick the first unoccupied cell on the perpendicular through the
        // physical door. Do not select a different wall if it is blocked.
        for(int n=0;n<=32;n++){  // ↳ Wiederholt den Schritt, solange n<=32
            var a=World(entrance,d+n/16d);  // ↳ Initialisiert a mit World(entrance,d+n/16d)
            Cell p=new((int)Math.Floor(a.X),(int)Math.Floor(a.Z));  // ↳ Initialisiert p mit eine neue Instanz mit ((int)Math.Floor(a.X),(int)Math.Floor(a.Z)…
            if(!Overlaps(p))return p;  // ↳ Liefert p, falls !Overlaps(p)
        }  // ↳ Ende von Zählschleife
        throw new InvalidOperationException("Keine freie Türzelle.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von Approach
}  // ↳ Ende von Footprint
