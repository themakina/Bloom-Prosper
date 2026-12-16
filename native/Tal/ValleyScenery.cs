using Godot;
using static System.MathF;
namespace Tal;

public partial class Landscape
{
    // A single world seed can be retained. This owns only immutable mesh data
    // and textures. Each loaded scene supplies its own mutable shader uniforms.
    enum Layer { Trees, Pines, Plants, Stones }
    sealed record Group(string Name,MultiMesh Mesh,Layer Type,bool Shadows);
    sealed record Vista(uint Seed,Texture2D Grain,ArrayMesh Land,ArrayMesh Water,Texture2D Bank,List<Group> Groups);
    static Vista? lastVista;
    internal int SectorCount=>sectors.Count(s=>s.Node.Visible);
    internal Mesh? Horizon {get;private set;}
    internal Material Field=>groundFinish;

    static void Batch(List<Group> groups,string label,Geometry geometry,List<Transform3D> transforms,Layer type,bool shadows)
    {
        if(transforms.Count==0)return;
        var mesh=geometry.Bake();
        var sections=new Dictionary<Vector2I,List<Transform3D>>();
        // Far, small trees are coalesced by quadrant to reduce driver work.
        float pitch=label is "Laubwald" or "Nadelwald"?84:44;
        foreach(var t in transforms){
            var cell=new Vector2I((int)Floor(t.Origin.X/pitch),(int)Floor(t.Origin.Z/pitch));
            if(!sections.TryGetValue(cell,out var list))sections[cell]=list=[];
            list.Add(t);
        }
        foreach(var (cell,instances) in sections){
            var group=new MultiMesh {
                TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
                Mesh=mesh, InstanceCount=instances.Count
            };
            for(int i=0;i<instances.Count;i++)group.SetInstanceTransform(i,instances[i]);
            groups.Add(new(label+cell.X+"_"+cell.Y,group,type,shadows));
        }
    }

    void Mount(Vista vista,ShaderMaterial soil,ShaderMaterial deciduous,ShaderMaterial pine,ShaderMaterial plants)
    {
        var stone=Finish(Rock,vista.Grain);
        foreach(var group in vista.Groups){
            var material=group.Type switch{Layer.Stones=>stone,Layer.Pines=>pine,Layer.Plants=>plants,_=>deciduous};
            AddChild(new MultiMeshInstance3D{
                Name=group.Name,Multimesh=group.Mesh,MaterialOverride=material,
                CastShadow=group.Shadows?GeometryInstance3D.ShadowCastingSetting.On:GeometryInstance3D.ShadowCastingSetting.Off
            });
        }
        Horizon=vista.Land;
        var outskirts=(ShaderMaterial)soil.Duplicate();
        Haven.Get("Gras","Ferne").Bind(outskirts,"sod");
        outskirts.SetShaderParameter("offsite",true);
        climates.Add(outskirts);
        AddChild(new MeshInstance3D {
            Name="Auenboden",Mesh=vista.Land,MaterialOverride=outskirts,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
        });
        var water=Finish(Ripple,vista.Grain);
        water.SetShaderParameter("riverbank",vista.Bank);
        AddChild(new MeshInstance3D {
            Name="See",Mesh=vista.Water,MaterialOverride=water,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
        });
    }

    static Vista Surroundings(uint seed)
    {
        var rng=new Random(unchecked((int)seed));
        var groups=new List<Group>();
        var shade=new List<(Vector3 centre,float radius)>();
        List<Transform3D>[] trees=[[],[],[],[],[]];
        List<Transform3D> shrubs=[], flowers=[], reeds=[];
        float Range(float low,float high) => low+rng.NextSingle()*(high-low);
        Transform3D Place(Vector3 centre,float width,float height) =>
            new(new Basis(Up,Range(0,Tau)).Scaled(new(width,height,width)),centre);
        // Keep the southern sight line open when zooming between plots.
        for(int i=0;i<720;i++) {
            float x=Range(-117,117),z=Range(-120,115);
            float edge=Max(Abs(x),Abs(z));
            if(LotMargin(x,z,seed)<4||edge<40||z>32 && Abs(x)<32 && z<69)continue;
            if(Noise(x*.043f,z*.043f,seed+21)<.32f)continue;
            float y=Height(x,z,seed);
            if(y<-.03f)continue;
            bool distant=edge>73;
            if(!distant&&shade.Exists(c=> (c.centre.X-x)*(c.centre.X-x)+(c.centre.Z-z)*(c.centre.Z-z)<21))continue;
            bool pine=rng.NextSingle()<(edge>55?.57f:.21f);
            float size=Range(.65f,1.28f)*(distant?1.11f:1);
            int type=distant?(pine?4:3):(pine?2:rng.Next(2));
            Vector3 at=new(x,y,z);
            trees[type].Add(Place(at,size,size*Range(.81f,1.23f)));
            if(edge<110)shade.Add((at,(pine?2.3f:3.74f)*size));
        }
        Batch(groups,"Buchen",Broadleaf(rng,new("577633"),false),trees[0],Layer.Trees,true);
        Batch(groups,"Ahorn",Broadleaf(rng,new("779133"),false),trees[1],Layer.Trees,true);
        Batch(groups,"Fichten",Spruce(rng,false),trees[2],Layer.Pines,true);
        Batch(groups,"Laubwald",Broadleaf(rng,new("526d37"),true),trees[3],Layer.Trees,false);
        Batch(groups,"Nadelwald",Spruce(rng,true),trees[4],Layer.Pines,false);
        for(int i=0;i<290;i++) {
            float x=Range(-54,54),z=Range(-59,51);
            if(LotMargin(x,z,seed)<2||Max(Abs(x),Abs(z))<38)continue;
            float y=Height(x,z,seed);
            if(y<-.23f)continue;
            var at=new Vector3(x,y,z);
            float size=Range(.35f,1.2f);
            shrubs.Add(Place(at,size,size*Range(.54f,1.12f)));
            shade.Add((at,size*1.5f));
        }
        var bush=new Geometry();
        for(int i=0;i<3;i++)Crown(bush,rng,Radial(2.07f*i)*.42f+Up*.31f,new(.7f,.76f,.7f),new("637f3d"),true);
        Batch(groups,"Gebüsch",bush,shrubs,Layer.Trees,true);
        for(int i=0;i<2700;i++) {
            float x=Range(-26,61),z=Range(-73,-37.4f);
            float h=Height(x,z,seed);
            if(h>-.23f||h<-.91f||Noise(x*.27f,z*.27f,seed+19)<.46f)continue;
            reeds.Add(Place(new(x,h-.16f,z),Range(.65f,1.3f),Range(.72f,1.42f)));
        }
        Batch(groups,"Schilf",Verge(rng,true),reeds,Layer.Plants,false);
        for(int i=0;i<650;i++) {
            float x=Range(-43,43),z=Range(-43,43);
            float edge=Max(Abs(x),Abs(z));
            if(edge>=38.3f && LotMargin(x,z,seed)>1 && Height(x,z,seed)>=0){
                flowers.Add(Place(new(x,Height(x,z,seed)-.05f,z),1,Range(.66f,1.26f)));
            }
        }
        Batch(groups,"Blumen",Verge(rng,false),flowers,Layer.Plants,false);
        // The extra relief is purely visual and stays off the floodplain.
        var stoneGroups=new List<Transform3D>();
        for(int k=0;k<1100;k++){
            float x=Range(-24,57),z=Range(-78,-38.9f);
            float y=Height(x,z,seed);
            float slope=Abs(y-Height(x,z+1,seed));
            bool steep=slope>.55f && y>-.1f;
            if(LotMargin(x,z,seed)<3)continue;
            if(!steep && (y<-.74f || y>.06f))continue;
            if(Noise(x*.19f,z*.19f,seed+57)<.58f)continue;
            float baseSize=steep?Range(.63f,1.44f):Range(.17f,.61f);
            for(int j=0;j<3;j++){
                float sx=x+Range(-.7f,.7f)*baseSize,sz=z+Range(-.52f,.52f)*baseSize;
                float size=baseSize*(1-.28f*j);
                var contact=new Vector3(sx,Height(sx,sz,seed)-.19f*size,sz);
                stoneGroups.Add(Place(contact,size,size*Range(.66f,1.39f)));
                shade.Add((contact,size*1.12f));
            }
        }
        Batch(groups,"Ufersteine",Outcrop(rng),stoneGroups,Layer.Stones,true);
        return new(seed,Turf(seed),Ground(seed,shade).Bake(),Water(seed).Bake(),Shore(seed,shade),groups);
    }
}
