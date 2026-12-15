using Godot;
namespace Tal;

// CPU audit before material passes and automatic mesh LOD. Headless rendering
// exposes no GPU statistics. These counts are upper bounds, never frame timings.
public partial class WorldView
{
    internal void GeometryBudget(string scene)
    {
        var layers=new Dictionary<string,(long Surfaces,long Faces,int Meshes)>();
        var planes=Eye.GetFrustum();
        var at=Eye.GlobalPosition;
        void Count(GeometryInstance3D n,Mesh mesh,int copies,string family)
        {
            if(copies==0)return;
            var box=n.GlobalTransform*n.GetAabb();
            var center=box.GetCenter();
            var distance=at.DistanceTo(center);
            if(n.VisibilityRangeBegin>distance||n.VisibilityRangeEnd>0&&n.VisibilityRangeEnd<distance)return;
            foreach(var plane in planes)
                if(plane.DistanceTo(center)>box.Size.Dot(plane.Normal.Abs())*.5f+n.ExtraCullMargin)return;
            int passes=mesh.GetSurfaceCount();
            long triangles=0;
            if(mesh is ArrayMesh form)
                for(int i=0;i<passes;i++)triangles+=Math.Max(0,form.SurfaceGetArrayIndexLen(i)/3);
            var a=layers.GetValueOrDefault(family);
            layers[family]=(a.Surfaces+passes,a.Faces+triangles*copies,a.Meshes+1);
        }
        void Visit(Node n,string group)
        {
            if(n is Node3D spatial&&!spatial.Visible)return;
            if(group.Length==0){
                if(n is Person or CentreView or PoolView or BirdView or WeatherView)group=n.GetType().Name;
                else if(n is Node3D&&n!=this&&n!=land&&n is not Camera3D){
                    string name=n.Name;
                    group=new(name.TakeWhile(char.IsLetter).ToArray());
                    if(group=="")group="Sonstige";
                }
            }
            if(n is MeshInstance3D {Mesh:{} m} single)Count(single,m,1,group);
            if(n is MultiMeshInstance3D {Multimesh:{Mesh:{} mesh} batch} multi)
                Count(multi,mesh,batch.VisibleInstanceCount<0?batch.InstanceCount:batch.VisibleInstanceCount,group);
            foreach(var child in n.GetChildren())Visit(child,group);
        }
        Visit(this,"");
        foreach(var (key,a) in layers.OrderByDescending(pair=>pair.Value.Faces))
            GD.Print($"GEOMETRIE|{scene}|{key}|{a.Surfaces}|{a.Faces}|{a.Meshes}");
    }
}
