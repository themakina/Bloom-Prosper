using Bloom;
using Godot;
namespace Tal;

public partial class WorldView
{
    readonly Dictionary<int,Specimen> specimens=[];
    readonly Dictionary<int,Extension> growing=[];
    readonly record struct Specimen(MeshInstance3D Mesh,string Species,int Age,int Round);
    readonly record struct Extension(float Started,float From,float Goal);
    float plantLod=1;

    // Age changes only on a successful growth step. Increased profile quality
    // moves the LOD boundary without altering plant count or spatial layout.
    internal static int PhaseOf(Tile? bed)
    {
        if(bed==null||bed.Crop.Length==0||bed.Age==0)return 0;
        if(bed.Ready)return 4;
        if(bed.Round>0)return bed.Age==bed.Definition.Days-bed.Definition.Regrow?2:3;
        return Math.Clamp(1+bed.Age*3/bed.Definition.Days,1,3);
    }

    void PlantQuality(int choice)
    {
        plantLod=choice switch{0=>.54f,1=>1,2=>1.62f,_=>2.45f};
        foreach(var sample in specimens.Values)sample.Mesh.LodBias=plantLod;
        foreach(var node in view.Values)
            if(node.model.Name=="Apfelbaum"||node.model.Name=="Laubbaum")TreeQuality(node.model);
    }

    void TreeQuality(Node3D tree)
    {
        foreach(var child in tree.GetChildren())
            if(child is GeometryInstance3D layer)layer.LodBias=plantLod;
    }

    void RemovePlant(int id)
    {
        specimens.Remove(id);
        growing.Remove(id);
    }

    void Tissue(Valley v,Tile bed,bool protectedBed,MeshInstance3D? replacement=null)
    {
        bool existed=specimens.TryGetValue(bed.Id,out var prior);
        if(!existed&&replacement==null)return;
        var layer=replacement??prior.Mesh;
        var state=Crops.Condition(v,bed,protectedBed);
        Crops.Dress(layer,state);
        if(replacement!=null)layer.LodBias=plantLod;
        if(replacement==null&&prior.Age==bed.Age&&prior.Round==bed.Round)return;
        float age=bed.Age/(float)bed.Definition.Days;
        float height=bed.Ready?1:.86f+.14f*age;
        if(!bed.Ready&&bed.Round>0)height*=.84f;
        bool step=existed&&prior.Species==bed.Crop&&prior.Round==bed.Round&&bed.Age>prior.Age;
        growing.Remove(bed.Id);
        if(step)growing.Add(bed.Id,new(clock,height*.81f,height));
        SetHeight(layer,step?height*.81f:height);
        specimens[bed.Id]=new(layer,bed.Crop,bed.Age,bed.Round);
    }

    static void SetHeight(Node3D mesh,float y)
    {
        mesh.Scale=new(1,y,1);
        mesh.Position=new(0,.098f*(1-y),0);
    }

    void GrowShoots()
    {
        if(growing.Count==0)return;
        List<int>? complete=null;
        foreach(var (id,step) in growing){
            float p=Mathf.SmoothStep(0,.68f,clock-step.Started);
            SetHeight(specimens[id].Mesh,Mathf.Lerp(step.From,step.Goal,p));
            if(p>=1)(complete??=[]).Add(id);
        }
        if(complete!=null)foreach(int id in complete)growing.Remove(id);
    }
}
