using System.Text.Json.Serialization;
namespace Tal;

// Old cardinal sites retain their north-west cell and their original door.
// Oblique ones store an occupied pivot cell so every tool can still act at Site.At.
public sealed partial record Site
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Skew {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int ExtraRows {get;init;}
    public int Degrees=>Dir*90+Skew;
    public int Rows=>ExtraRows+1;
    public int Modules=>Bays*Rows;
    public int Width=>Form?.Width??Spec.Width*Bays-Basin;
    public int Depth=>Form?.Depth??(Basin==0?Spec.Depth*Rows:4);
    public bool Angled=>Skew!=0;
    public static bool Rotatable(string kind)=>kind is "shed" or "glass" or "stand" or "kitchen" or "coop" or "pump" or "pond" or "terrace";
    public static bool FitsStyle(string kind,int skew,int extraRows)=>
        (skew==0||skew is >0 and <90&&Rotatable(kind))&&
        (extraRows==0||extraRows is 1 or 2&&kind=="shed");
    public Cell Anchor=>Form!=null||Angled?At:At.Offset(W/2,D/2);
    public Site Centred(Cell anchor)=>this with {At=Angled?anchor:anchor.Offset(-W/2,-D/2)};
    public Footprint Shape=>new(this);
}

// Occupancy is conservative: reserve a metre cell iff the interiors intersect.
// The separating axes are the world axes and both building axes. Exact contact
// at a corner or an edge does not occupy a second cell.
public readonly struct Footprint
{
    static readonly (double C,double S)[] Axes=Enumerable.Range(0,360)
        .Select(i=>(Math.Round(Math.Cos(i*Math.PI/180),12),Math.Round(Math.Sin(i*Math.PI/180),12))).ToArray();
    readonly double x,z,c,s,w,d,rx,rz,r;
    public Footprint(Site site){
        x=site.X;z=site.Z;w=site.Width*.5;d=site.Depth*.5;
        (c,s)=Axes[site.Degrees];
        rx=w*Math.Abs(c)+d*Math.Abs(s);
        rz=w*Math.Abs(s)+d*Math.Abs(c);
        r=.5*(Math.Abs(c)+Math.Abs(s));
    }
    public (double X,double Z) World(double across,double forward)=>(x+c*across-s*forward,z+s*across+c*forward);
    public (double Across,double Forward) Local(double px,double pz)=>((px-x)*c+(pz-z)*s,(pz-z)*c-(px-x)*s);
    public bool Overlaps(Cell p){
        double dx=p.X+.5-x,dz=p.Z+.5-z;
        const double eps=1e-9;
        return Math.Abs(dx)<rx+.5-eps&&Math.Abs(dz)<rz+.5-eps&&
            Math.Abs(dx*c+dz*s)<w+r-eps&&Math.Abs(dz*c-dx*s)<d+r-eps;
    }
    public IEnumerable<Cell> Touched(){
        int left=(int)Math.Floor(x-rx),top=(int)Math.Floor(z-rz);
        int right=(int)Math.Ceiling(x+rx),bottom=(int)Math.Ceiling(z+rz);
        for(int j=top;j<bottom;j++)for(int i=left;i<right;i++){
            Cell p=new(i,j);
            if(Overlaps(p))yield return p;
        }
    }
    public Cell Approach(double entrance){
        // Pick the first unoccupied cell on the perpendicular through the
        // physical door. Do not select a different wall if it is blocked.
        for(int n=0;n<=32;n++){
            var a=World(entrance,d+n/16d);
            Cell p=new((int)Math.Floor(a.X),(int)Math.Floor(a.Z));
            if(!Overlaps(p))return p;
        }
        throw new InvalidOperationException("Keine freie Türzelle.");
    }
}
