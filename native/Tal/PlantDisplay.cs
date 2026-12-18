using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    readonly Dictionary<int,Specimen> specimens=[];  // ↳ Initialisiert specimens mit []
    readonly Dictionary<int,Extension> growing=[];  // ↳ Initialisiert growing mit []
    readonly record struct Specimen(MeshInstance3D Mesh,string Species,int Age,int Round);  // ↳ Definiert den Datensatz Specimen
    readonly record struct Extension(float Started,float From,float Goal);  // ↳ Definiert den Datensatz Extension
    float plantLod=1;  // ↳ Initialisiert plantLod mit 1

    // Age changes only on a successful growth step. Increased profile quality
    // moves the LOD boundary without altering plant count or spatial layout.
    internal static int PhaseOf(Tile? bed)  // ↳ Definiert PhaseOf mit Rückgabetyp int
    {  // ↳ Beginn von PhaseOf
        if(bed==null||bed.Crop.Length==0||bed.Age==0)return 0;  // ↳ Liefert 0, falls bed==null||bed.Crop.Length==0||bed.Age=…
        if(bed.Ready)return 4;  // ↳ Liefert 4, falls bed.Ready
        if(bed.Round>0)return bed.Age==bed.Definition.Days-bed.Definition.Regrow?2:3;  // ↳ Liefert je nach bed.Age==bed.Definition… entweder 2 oder 3, falls bed.Round>0
        return Math.Clamp(1+bed.Age*3/bed.Definition.Days,1,3);  // ↳ Liefert den begrenzten Wert aus (1+bed.Age*3/bed.Definition.Days,1,3)
    }  // ↳ Ende von PhaseOf

    void PlantQuality(int choice)  // ↳ Definiert die Aktion PlantQuality
    {  // ↳ Beginn von PlantQuality
        plantLod=choice switch{0=>.54f,1=>1,2=>1.62f,_=>2.45f};  // ↳ Setzt plantLod auf den passenden Fall für choice
        foreach(var sample in specimens.Values)sample.Mesh.LodBias=plantLod;  // ↳ Verarbeitet jedes sample aus specimens.Values
        foreach(var node in view.Values)  // ↳ Verarbeitet jedes node aus view.Values
            if(node.model.Name=="Apfelbaum"||node.model.Name=="Laubbaum")TreeQuality(node.model);  // ↳ Ruft TreeQuality mit node.model auf, falls node.model.Name=="Apfelbaum"||node.model…
    }  // ↳ Ende von PlantQuality

    void TreeQuality(Node3D tree)  // ↳ Definiert die Aktion TreeQuality
    {  // ↳ Beginn von TreeQuality
        foreach(var child in tree.GetChildren())  // ↳ Verarbeitet jedes child aus tree.GetChildren()
            if(child is GeometryInstance3D layer)layer.LodBias=plantLod;  // ↳ Setzt layer.LodBias auf plantLod, falls child is GeometryInstance3D layer
    }  // ↳ Ende von TreeQuality

    void RemovePlant(int id)  // ↳ Definiert die Aktion RemovePlant
    {  // ↳ Beginn von RemovePlant
        specimens.Remove(id);  // ↳ Entfernt id aus specimens
        growing.Remove(id);  // ↳ Entfernt id aus growing
    }  // ↳ Ende von RemovePlant

    void Tissue(Valley v,Tile bed,bool protectedBed,MeshInstance3D? replacement=null)  // ↳ Definiert die Aktion Tissue
    {  // ↳ Beginn von Tissue
        bool existed=specimens.TryGetValue(bed.Id,out var prior);  // ↳ Initialisiert existed mit specimens.TryGetValue(bed.Id,out var prior…
        if(!existed&&replacement==null)return;  // ↳ Beendet den Aufruf, falls !existed&&replacement==null
        var layer=replacement??prior.Mesh;  // ↳ Initialisiert layer mit replacement oder ersatzweise prior.Mesh
        var state=Crops.Condition(v,bed,protectedBed);  // ↳ Initialisiert state mit Crops.Condition(v,bed,protectedBed)
        Crops.Dress(layer,state);  // ↳ Ruft Crops.Dress auf
        if(replacement!=null)layer.LodBias=plantLod;  // ↳ Setzt layer.LodBias auf plantLod, falls replacement!=null
        if(replacement==null&&prior.Age==bed.Age&&prior.Round==bed.Round)return;  // ↳ Beendet den Aufruf, falls replacement==null&&prior.Age==bed…
        float age=bed.Age/(float)bed.Definition.Days;  // ↳ Initialisiert age mit bed.Age/(float)bed.Definition.Days
        float height=bed.Ready?1:.86f+.14f*age;  // ↳ Initialisiert height mit je nach bed.Ready entweder 1 oder .86f+.14f*age
        if(!bed.Ready&&bed.Round>0)height*=.84f;  // ↳ Multipliziert height mit .84f, falls !bed.Ready&&bed.Round>0
        bool step=existed&&prior.Species==bed.Crop&&prior.Round==bed.Round&&bed.Age>prior.Age;  // ↳ Initialisiert step mit existed&&prior.Species==bed.Crop&&prior…
        growing.Remove(bed.Id);  // ↳ Entfernt bed.Id aus growing
        if(step)growing.Add(bed.Id,new(clock,height*.81f,height));  // ↳ Ergänzt bed.Id in growing, falls step
        SetHeight(layer,step?height*.81f:height);  // ↳ Ruft SetHeight auf
        specimens[bed.Id]=new(layer,bed.Crop,bed.Age,bed.Round);  // ↳ Setzt specimens[bed.Id] auf eine neue Instanz mit (layer,bed.Crop,bed.Age,bed.Round)
    }  // ↳ Ende von Tissue

    static void SetHeight(Node3D mesh,float y)  // ↳ Definiert die Aktion SetHeight
    {  // ↳ Beginn von SetHeight
        mesh.Scale=new(1,y,1);  // ↳ Setzt mesh.Scale auf eine neue Instanz mit (1,y,1)
        mesh.Position=new(0,.098f*(1-y),0);  // ↳ Setzt mesh.Position auf eine neue Instanz mit (0,.098f*(1-y),0)
    }  // ↳ Ende von SetHeight

    void GrowShoots()  // ↳ Definiert die Aktion GrowShoots
    {  // ↳ Beginn von GrowShoots
        if(growing.Count==0)return;  // ↳ Beendet den Aufruf, falls growing.Count==0
        List<int>? complete=null;  // ↳ Initialisiert complete mit null
        foreach(var (id,step) in growing){  // ↳ Setzt GrowShoots fort
            float p=Mathf.SmoothStep(0,.68f,clock-step.Started);  // ↳ Initialisiert p mit Mathf.SmoothStep(0,.68f,clock-step.Started…
            SetHeight(specimens[id].Mesh,Mathf.Lerp(step.From,step.Goal,p));  // ↳ Ruft SetHeight auf
            if(p>=1)(complete??=[]).Add(id);  // ↳ Ergänzt id in (complete??=[]), falls p>=1
        }  // ↳ Ende von GrowShoots
        if(complete!=null)foreach(int id in complete)growing.Remove(id);  // ↳ Führt den Zweig aus, wenn complete!=null
    }  // ↳ Ende von GrowShoots
}  // ↳ Ende von WorldView
