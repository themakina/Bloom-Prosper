using System.Numerics;
using System.Text.Json.Serialization;

namespace Tal;

// Save the player's controls only. Reconstruct the perimeter and occupied
// cells on load. The same coordinates drive soil, picking and construction.
public sealed partial class BedOutline
{
    readonly Cell[] points;
    [JsonInclude] public Cell[] Points {get=>points.ToArray();private init=>points=value.ToArray();}
    [JsonInclude] public PlotStyle Style {get;private init;}
    [JsonInclude] public int Turn {get;private init;}
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public BedSlice? Slice {get;private init;}
    [JsonIgnore] public BedOutline? Outer {get;}
    [JsonIgnore] public IReadOnlyList<Vector2> Rim {get;}=[];
    [JsonIgnore] public IReadOnlyList<Cell> Cells {get;}=[];
    [JsonIgnore] public Vector2 Centre {get;}
    [JsonIgnore] public int Width {get;}
    [JsonIgnore] public int Depth {get;}
    [JsonIgnore] public double Area {get;}
    [JsonIgnore] public Cell Anchor {get;}
    [JsonIgnore] public string Problem {get;}="Ungültige Beetform.";
    public static bool Individual(PlotStyle style)=>style is PlotStyle.Oval or PlotStyle.Triangle or PlotStyle.Polygon;

    [JsonConstructor]
    public BedOutline(PlotStyle style,Cell[] points,int turn=0,BedSlice? slice=null)
    {
        Style=style;
        Turn=turn;Slice=slice;
        this.points=points?.ToArray()??[];
        if(turn is <0 or >3||!Individual(style)&&style!=PlotStyle.Rectangle||points==null||points.Length is 0 or >1024||points.Any(p=>!p.Inside))return;
        Vector2[] rim;
        if(style==PlotStyle.Polygon){
            Problem=PlotContour.Problem(points,true);
            if(Problem!="")return;
            rim=points.Select(c=>new Vector2(c.X,c.Z)).ToArray();
        }else{
            if(points.Length!=2)return;
            var a=points[0];var b=points[1];
            float x=Math.Min(a.X,b.X),z=Math.Min(a.Z,b.Z);
            float w=Math.Abs(a.X-b.X)+1,d=Math.Abs(a.Z-b.Z)+1;
            var centre=new Vector2(x+w/2,z+d/2);
            if(style==PlotStyle.Rectangle){
                rim=[new(x,z),new(x+w,z),new(x+w,z+d),new(x,z+d)];
            }else if(style==PlotStyle.Oval){
                int steps=Math.Clamp((int)(Math.Max(w,d)*6),32,144);
                steps+=(-steps)&3;
                rim=Enumerable.Range(0,steps).Select(i=>{
                    float angle=i*MathF.Tau/steps;
                    return centre+new Vector2(w*MathF.Cos(angle),d*MathF.Sin(angle))*.5f;
                }).ToArray();
            }else if(turn%2==1){
                bool right=a.X>b.X||a.X==b.X&&turn==1;
                float baseX=right?x:x+w;
                rim=[new(right?x+w:x,centre.Y),new(baseX,z+d),new(baseX,z)];
            }else{
                bool topSide=a.Z<b.Z||a.Z==b.Z&&turn==0;
                float baseZ=topSide?z+d:z;
                rim=[new(centre.X,topSide?z:z+d),new(x+w,baseZ),new(x,baseZ)];
            }
        }
        double factor=1;
        if(slice!=null){
            Problem="Diese Teilung ergibt getrennte oder zu kleine Flächen.";
            Outer=new(style,points,turn);
            if(Outer.Problem!=""||!slice.Valid)return;
            factor=Outer.Area/Surface(rim);
            rim=slice.Clip(rim);
            if(rim.Length<3||rim.Distinct().Count()!=rim.Length)return;
            // Do not bridge two disconnected pieces across a concave notch.
            for(int i=0;i<rim.Length;i++){
                var a=rim[i];var b=rim[(i+1)%rim.Length];
                if(!Outer.CoversSegment(a,b))return;
            }
        }
        Rim=Array.AsReadOnly(rim);
        var min=rim.Aggregate(Vector2.Min);
        var max=rim.Aggregate(Vector2.Max);
        Centre=(min+max)*.5f;
        int left=(int)Math.Floor(min.X+.00001f),top=(int)Math.Floor(min.Y+.00001f);
        Width=(int)Math.Ceiling(max.X-.00001f)-left;Depth=(int)Math.Ceiling(max.Y-.00001f)-top;
        Area=style==PlotStyle.Oval&&slice==null?Math.PI*Width*Depth/4:Surface(rim)*factor;
        if(Area<.49){Problem="Das Beet braucht eine Fläche.";return;}
        var cells=new List<Cell>();
        for(int z=top;z<top+Depth;z++)for(int x=left;x<left+Width;x++)
            if(Touches(x,z))cells.Add(new(x,z));
        if(cells.Count==0||cells.Any(c=>!c.Inside)){Problem="Das Beet muss auf die Karte passen.";return;}
        Cells=cells.AsReadOnly();
        // Keep Site.At on the bed even for a concave perimeter whose centre
        // falls outside it. Tasks and old save files use that cell as the ID's location.
        Anchor=cells.MinBy(c=>Vector2.DistanceSquared(Centre,new(c.X+.5f,c.Z+.5f))+
            (Contains(c.X+.5f,c.Z+.5f)?0:20000));
        Problem="";
    }

    public bool Contains(float x,float z){
        bool inside=false;
        for(int i=0,j=Rim.Count-1;i<Rim.Count;j=i++){
            var a=Rim[i];var b=Rim[j];
            if((a.Y>z)!=(b.Y>z)&&x<a.X+(b.X-a.X)*(z-a.Y)/(b.Y-a.Y))inside=!inside;
        }
        return inside;
    }

    // Match the building grid. Reserve a cell if its interior cuts an edge,
    // or if it lies entirely inside. A tangent alone never blocks a path.
    bool Touches(int x,int z){
        if(Contains(x+.5f,z+.5f))return true;
        static bool Clip(float from,float step,float origin,ref float lo,ref float hi){
            const float pad=.00001f;
            float a=origin+pad-from,b=origin+1-pad-from;
            if(step==0)return a<=0&&b>=0;
            lo=Math.Max(lo,Math.Min(a/step,b/step));hi=Math.Min(hi,Math.Max(a/step,b/step));
            return lo<=hi;
        }
        for(int i=0,j=Rim.Count-1;i<Rim.Count;j=i++){
            var a=Rim[i];var d=Rim[j]-a;
            float lo=0,hi=1;
            if(Clip(a.X,d.X,x,ref lo,ref hi)&&Clip(a.Y,d.Y,z,ref lo,ref hi))return true;
        }
        return false;
    }

    public float DistanceToRim(float x,float z){
        float best=float.MaxValue;
        var point=new Vector2(x,z);
        for(int i=0,j=Rim.Count-1;i<Rim.Count;j=i++){
            var a=Rim[i];var d=Rim[j]-a;
            float t=Math.Clamp(Vector2.Dot(point-a,d)/d.LengthSquared(),0,1);
            best=Math.Min(best,Vector2.DistanceSquared(point,a+t*d));
        }
        return MathF.Sqrt(best);
    }
}

// Divide horizontal spans in proportion to their length. The same stable
// world positions serve preview, local climate and the 3D crop layer.
public sealed partial class BedOutline
{
    IReadOnlyList<Vector2>? lastRoots;
    public IReadOnlyList<Vector2> Roots(int count){
        if(lastRoots is {} saved&&saved.Count==count)return saved;
        if(count<1||Problem!="")throw new ArgumentOutOfRangeException(nameof(count));
        float low=Rim.Min(p=>p.Y),high=Rim.Max(p=>p.Y);
        int rows=Math.Clamp((int)Math.Round((high-low)*Math.Sqrt(count/Area)),1,count);
        var spans=new List<(float from,float width,float z)>();
        var xs=new List<float>();
        for(int row=0;row<rows;row++){
            float z=low+(row+.5f)*(high-low)/rows;
            xs.Clear();
            for(int i=0;i<Rim.Count;i++){
                var a=Rim[i];var b=Rim[(i+1)%Rim.Count];
                if((a.Y>z)!=(b.Y>z))xs.Add(a.X+(z-a.Y)*(b.X-a.X)/(b.Y-a.Y));
            }
            xs.Sort();
            for(int i=1;i<xs.Count;i+=2)
                if(xs[i]>xs[i-1])spans.Add((xs[i-1],xs[i]-xs[i-1],z));
        }
        var result=new Vector2[count];
        double total=spans.Sum(a=>(double)a.width),sum=0;
        int first=0;
        foreach(var (from,width,z) in spans){
            sum+=width;
            int end=(int)Math.Round(count*sum/total);
            for(int i=first;i<end;i++)
                result[i]=new(from+width*(i-first+.5f)/(end-first),z);
            first=end;
        }
        return lastRoots=Array.AsReadOnly(result);
    }
}
