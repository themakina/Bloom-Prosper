using Godot;
namespace Tal;

public partial class WorldView
{
    // Only the immutable public paving and village planting are batched. They
    // retain individual simulation IDs, occupancy, ownership and hit tests.
    // Neighbour masks also include new paths that join the public road.
    internal bool IndividualSquare;
    MeshInstance3D? squareRoad;
    readonly List<MultiMeshInstance3D> planting=[];
    readonly Dictionary<int,int> squareMasks=[];
    int squareSeason=-1;
    internal int PavedSites=>squareMasks.Count;
    internal int Borders=>planting.Sum(t=>t.Multimesh.InstanceCount);
    void SquareMeshes(Valley v,Dictionary<Cell,string> lanes){
        if(IndividualSquare)return;
        var sites=v.S.Sites;
        bool dirty=squareRoad==null;
        foreach(var b in sites){
            if(b.Owner!=1||b.Kind!="path")continue;
            int mask=LinkMask(b,lanes);
            if(squareMasks.GetValueOrDefault(b.Id,-1)==mask)continue;
            squareMasks[b.Id]=mask;dirty=true;
        }
        if(dirty){
            using var batch=new SurfaceTool();
            Material? finish=null;
            foreach(var b in sites){
                if(b.Owner!=1||b.Kind!="path")continue;
                var source=(MeshInstance3D)Lanes.Model(b,squareMasks[b.Id]);
                finish??=source.GetActiveMaterial(0);
                batch.AppendFrom(source.Mesh,0,new Transform3D(Basis.Identity,Locate(b)));
                source.Free();
            }
            if(squareRoad==null){
                squareRoad=new(){Name="Dorfpflaster",CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
                AddChild(squareRoad);
            }
            squareRoad.Mesh=batch.Commit();squareRoad.MaterialOverride=finish;
        }
        if(squareSeason==v.F.Season)return;
        squareSeason=v.F.Season;
        foreach(var node in planting)node.QueueFree();
        planting.Clear();
        foreach(var group in sites.Where(b=>b.Owner==1&&b.Kind=="border").GroupBy(b=>b.Id%3)){
            var template=(MeshInstance3D)Architecture.Model("border",squareSeason*3+group.Key);
            var mesh=new MultiMesh{Mesh=template.Mesh,TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,InstanceCount=group.Count()};
            template.Free();
            int i=0;
            foreach(var b in group){
                var rotation=new Basis(Vector3.Up,-Mathf.DegToRad(b.Degrees));
                mesh.SetInstanceTransform(i++,new Transform3D(rotation,Locate(b)));
            }
            var part=new MultiMeshInstance3D{Multimesh=mesh,Name="Stauden"+group.Key};
            AddChild(part);planting.Add(part);
        }
    }
    internal PoolView WaterBody(int id)=>(PoolView)view[id].model;
    internal int VisibleFish(int id)=>view.TryGetValue(id,out var pair)&&pair.model is PoolView pond?pond.Drawn:0;
}
