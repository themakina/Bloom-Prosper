using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// CPU audit before material passes and automatic mesh LOD. Headless rendering
// exposes no GPU statistics. These counts are upper bounds, never frame timings.
public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    internal void GeometryBudget(string scene)  // ↳ Definiert die Aktion GeometryBudget
    {  // ↳ Beginn von GeometryBudget
        var layers=new Dictionary<string,(long Surfaces,long Faces,int Meshes)>();  // ↳ Initialisiert layers mit ein neues Objekt vom Typ Dictionary<string,(long Surfaces,long…
        var planes=Eye.GetFrustum();  // ↳ Initialisiert planes mit Eye.GetFrustum()
        var at=Eye.GlobalPosition;  // ↳ Initialisiert at mit Eye.GlobalPosition
        void Count(GeometryInstance3D n,Mesh mesh,int copies,string family)  // ↳ Definiert die lokale Funktion Count
        {  // ↳ Beginn von Count
            if(copies==0)return;  // ↳ Beendet den Aufruf, falls copies==0
            var box=n.GlobalTransform*n.GetAabb();  // ↳ Initialisiert box mit n.GlobalTransform*n.GetAabb()
            var center=box.GetCenter();  // ↳ Initialisiert center mit box.GetCenter()
            var distance=at.DistanceTo(center);  // ↳ Initialisiert distance mit at.DistanceTo(center)
            if(n.VisibilityRangeBegin>distance||n.VisibilityRangeEnd>0&&n.VisibilityRangeEnd<distance)return;  // ↳ Beendet den Aufruf, falls n.VisibilityRangeBegin>distance||n…
            foreach(var plane in planes)  // ↳ Verarbeitet jedes plane aus planes
                if(plane.DistanceTo(center)>box.Size.Dot(plane.Normal.Abs())*.5f+n.ExtraCullMargin)return;  // ↳ Beendet den Aufruf, falls plane.DistanceTo(center)>box.Size.Dot…
            int passes=mesh.GetSurfaceCount();  // ↳ Initialisiert passes mit mesh.GetSurfaceCount()
            long triangles=0;  // ↳ Initialisiert triangles mit 0
            if(mesh is ArrayMesh form)  // ↳ Führt den Zweig aus, wenn mesh is ArrayMesh form
                for(int i=0;i<passes;i++)triangles+=Math.Max(0,form.SurfaceGetArrayIndexLen(i)/3);  // ↳ Wiederholt den Schritt, solange i<passes
            var a=layers.GetValueOrDefault(family);  // ↳ Initialisiert a mit layers.GetValueOrDefault(family)
            layers[family]=(a.Surfaces+passes,a.Faces+triangles*copies,a.Meshes+1);  // ↳ Setzt layers[family] auf (a.Surfaces+passes,a.Faces…
        }  // ↳ Ende von Count
        void Visit(Node n,string group)  // ↳ Definiert die lokale Funktion Visit
        {  // ↳ Beginn von Visit
            if(n is Node3D spatial&&!spatial.Visible)return;  // ↳ Beendet den Aufruf, falls n is Node3D spatial&&!spatial.Visible
            if(group.Length==0){  // ↳ Führt den Zweig aus, wenn group.Length==0
                if(n is Person or CentreView or PoolView or BirdView or WeatherView)group=n.GetType().Name;  // ↳ Setzt group auf n.GetType().Name, falls n is Person or CentreView or PoolView or…
                else if(n is Node3D&&n!=this&&n!=land&&n is not Camera3D){  // ↳ Sonst gilt die Bedingung n is Node3D&&n!=this&&n!=land&&n is not…
                    string name=n.Name;  // ↳ Initialisiert name mit n.Name
                    group=new(name.TakeWhile(char.IsLetter).ToArray());  // ↳ Setzt group auf eine neue Instanz mit (name.TakeWhile(char.IsLetter).ToArray())
                    if(group=="")group="Sonstige";  // ↳ Setzt group auf "Sonstige", falls group==""
                }  // ↳ Ende von Bedingung n is Node3D&&n!=this&&n!=land&&n…
            }  // ↳ Ende von Bedingung group.Length==0
            if(n is MeshInstance3D {Mesh:{} m} single)Count(single,m,1,group);  // ↳ Ruft Count auf, falls n is MeshInstance3D {Mesh:{} m} single
            if(n is MultiMeshInstance3D {Multimesh:{Mesh:{} mesh} batch} multi)  // ↳ Ruft Count auf, falls n is MultiMeshInstance3D…
                Count(multi,mesh,batch.VisibleInstanceCount<0?batch.InstanceCount:batch.VisibleInstanceCount,group);  // ↳ Ruft Count auf
            foreach(var child in n.GetChildren())Visit(child,group);  // ↳ Verarbeitet jedes child aus n.GetChildren()
        }  // ↳ Ende von Visit
        Visit(this,"");  // ↳ Ruft Visit auf
        foreach(var (key,a) in layers.OrderByDescending(pair=>pair.Value.Faces))  // ↳ Setzt GeometryBudget fort
            GD.Print($"GEOMETRIE|{scene}|{key}|{a.Surfaces}|{a.Faces}|{a.Meshes}");  // ↳ Gibt $"GEOMETRIE|{scene}|{key}|{a… aus
    }  // ↳ Ende von GeometryBudget
}  // ↳ Ende von WorldView
