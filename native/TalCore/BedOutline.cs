using System.Numerics;
using System.Text.Json.Serialization;

namespace Tal;

// Save the player's controls only. Reconstruct the perimeter and occupied
// cells on load. The same coordinates drive soil, picking and construction.
public sealed class BedOutline
{
    readonly Cell[] points;
    [JsonInclude] public Cell[] Points {get=>points.ToArray();private init=>points=value.ToArray();}
    [JsonInclude] public PlotStyle Style {get;private init;}
    [JsonInclude] public int Turn {get;private init;}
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
    public BedOutline(PlotStyle style,Cell[] points,int turn=0)
    {
        Style=style;
        Turn=turn;
        this.points=points?.ToArray()??[];
        if(turn is <0 or >3||!Individual(style)||points==null||points.Length is 0 or >1024||points.Any(p=>!p.Inside))return;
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
            if(style==PlotStyle.Oval){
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
        Rim=Array.AsReadOnly(rim);
        var min=rim.Aggregate(Vector2.Min);
        var max=rim.Aggregate(Vector2.Max);
        Centre=(min+max)*.5f;
        int left=(int)Math.Round(min.X),top=(int)Math.Round(min.Y);
        Width=(int)Math.Round(max.X)-left;Depth=(int)Math.Round(max.Y)-top;
        double twice=0;
        for(int i=0;i<rim.Length;i++){
            var a=rim[i];var b=rim[(i+1)%rim.Length];
            twice+=(double)a.X*b.Y-(double)a.Y*b.X;
        }
        Area=style==PlotStyle.Oval?Math.PI*Width*Depth/4:Math.Abs(twice)*.5;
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
