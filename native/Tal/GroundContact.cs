using Godot;
using System.Runtime.CompilerServices;

namespace Tal;

public static partial class Architecture
{
    // Keep only the contact lines, never a copy of the complete model. Pots and
    // models used in a cancelled preview must be collectible with their nodes.
    static readonly ConditionalWeakTable<Node3D,Vector2[]> bases=new();
    internal static Vector2[]? Footing(Node3D node)=>bases.TryGetValue(node,out var points)?points:null;

    sealed partial class Builder
    {
        public Vector2[] Sole()
        {
            // Trace the lowest 7 cm of the actual walls, posts and steps. The
            // XZ sample is local and is reused for every orientation and zoom.
            const float floor=.07f,grid=16;
            var points=new HashSet<Vector2I>();
            void Edge(Vector3 a,Vector3 b)
            {
                if(a.Y>floor&&b.Y>floor)return;
                if(a.Y>floor)a=a.Lerp(b,(a.Y-floor)/(a.Y-b.Y));
                if(b.Y>floor)b=b.Lerp(a,(b.Y-floor)/(b.Y-a.Y));
                float dx=b.X-a.X,dz=b.Z-a.Z;
                int steps=Math.Max(1,Mathf.CeilToInt(grid*Math.Max(Math.Abs(dx),Math.Abs(dz))));
                for(int i=0;i<=steps;i++){
                    float t=(float)i/steps;
                    points.Add(new(Mathf.RoundToInt((a.X+t*dx)*grid),Mathf.RoundToInt((a.Z+t*dz)*grid)));
                }
            }
            foreach(var (coat,batch) in surfaces){
                if(coat is Coat.Glass or Coat.Pane or Coat.Herb or Coat.Canvas)continue;
                for(int i=0;i<batch.indices.Count;i+=3){
                    int first=batch.indices[i];
                    if(Math.Abs(batch.normal[first].Y)>.93f)continue;
                    var a=batch.position[first];
                    var b=batch.position[batch.indices[i+1]];
                    var c=batch.position[batch.indices[i+2]];
                    if(Math.Min(a.Y,Math.Min(b.Y,c.Y))>floor)continue;
                    Edge(a,b);Edge(b,c);Edge(c,a);
                }
            }
            return points.Select(p=>new Vector2(p.X/grid,p.Y/grid)).ToArray();
        }
    }
}

// One R8 field per farm. Contact is diffuse occlusion, so neither the sun angle
// nor shadow quality nor the observer should make it slide under a building.
internal sealed class GroundContact : IDisposable
{
    const int Scale=8,Side=72*Scale,Reach=4;
    readonly byte[] shade=new byte[Side*Side];
    readonly List<(Transform3D Pose,Vector2[] Foot)> structures=[];
    ImageTexture? mask;
    internal int Revision {get;private set;}
    static readonly byte[] kernel=Kernel();
    static byte[] Kernel()
    {
        var result=new List<byte>();
        for(int z=-Reach;z<=Reach;z++)for(int x=-Reach;x<=Reach;x++){
            float r=Mathf.Sqrt(x*x+z*z);
            float tight=Mathf.Exp(-r*r*.74f);
            float soft=Math.Max(0,1-r/(Reach+.5f));
            result.Add((byte)Mathf.RoundToInt(255*(.43f*tight+.57f*soft*soft)));
        }
        return result.ToArray();
    }
    static int Cell(float coordinate)=>Mathf.FloorToInt((coordinate+36)*Scale);
    internal int At(Vector3 p)=>shade[Cell(p.X)+Cell(p.Z)*Side];
    internal void Update(Dictionary<int,(Node3D model,string state)> view,ShaderMaterial soil)
    {
        int count=0;
        bool dirty=mask==null;
        foreach(var (model,_) in view.Values){
            if(Architecture.Footing(model) is not {Length:>0} foot)continue;
            var entry=(model.Transform,foot);
            if(count==structures.Count){structures.Add(entry);dirty=true;}
            else if(structures[count]!=entry){structures[count]=entry;dirty=true;}
            count++;
        }
        if(count<structures.Count){structures.RemoveRange(count,structures.Count-count);dirty=true;}
        if(!dirty)return;
        Array.Clear(shade);
        foreach(var (pose,foot) in structures)foreach(var sample in foot){
            var at=pose*new Vector3(sample.X,0,sample.Y);
            int x=Cell(at.X)-Reach,z=Cell(at.Z)-Reach,k=0;
            // Blend with max so neighbour plots and densely tessellated details
            // cannot accumulate into a black seam.
            for(int j=z;j<=z+2*Reach;j++)for(int i=x;i<=x+2*Reach;i++,k++){
                if((uint)i>=Side||(uint)j>=Side)continue;
                int p=j*Side+i;
                shade[p]=Math.Max(shade[p],kernel[k]);
            }
        }
        using var img=Image.CreateFromData(Side,Side,false,Image.Format.R8,shade);
        if(mask==null){
            mask=ImageTexture.CreateFromImage(img);
            soil.SetShaderParameter("footing",mask);
        }else mask.Update(img);
        Revision++;
    }
    public void Dispose()=>mask?.Dispose();
}
