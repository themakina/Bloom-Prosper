using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    // Only the immutable public paving and village planting are batched. They
    // retain individual simulation IDs, occupancy, ownership and hit tests.
    // Neighbour masks also include new paths that join the public road.
    internal bool IndividualSquare;  // ↳ Legt IndividualSquare vom Typ bool an
    MeshInstance3D? squareRoad;  // ↳ Legt squareRoad vom Typ MeshInstance3D? an
    readonly List<MultiMeshInstance3D> planting=[];  // ↳ Initialisiert planting mit []
    readonly Dictionary<int,int> squareMasks=[];  // ↳ Initialisiert squareMasks mit []
    int squareSeason=-1;  // ↳ Initialisiert squareSeason mit -1
    internal int PavedSites=>squareMasks.Count;  // ↳ PavedSites liefert squareMasks.Count
    internal int Borders=>planting.Sum(t=>t.Multimesh.InstanceCount);  // ↳ Borders liefert die Summe für planting
    void SquareMeshes(Valley v,Dictionary<Cell,string> lanes){  // ↳ Definiert die Aktion SquareMeshes
        if(IndividualSquare)return;  // ↳ Beendet den Aufruf, falls IndividualSquare
        var sites=v.S.Sites;  // ↳ Initialisiert sites mit v.S.Sites
        bool dirty=squareRoad==null;  // ↳ Initialisiert dirty mit squareRoad==null
        foreach(var b in sites){  // ↳ Verarbeitet jedes b aus sites
            if(b.Owner!=1||b.Kind!="path")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls b.Owner!=1||b.Kind!="path"
            int mask=LinkMask(b,lanes);  // ↳ Initialisiert mask mit LinkMask(b,lanes)
            if(squareMasks.GetValueOrDefault(b.Id,-1)==mask)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls squareMasks.GetValueOrDefault(b.Id,-1)=…
            squareMasks[b.Id]=mask;dirty=true;  // ↳ Setzt squareMasks[b.Id] auf mask
        }  // ↳ Ende von Schleife über sites
        if(dirty){  // ↳ Führt den Zweig aus, wenn dirty
            using var batch=new SurfaceTool();  // ↳ Initialisiert batch mit ein neues Objekt vom Typ SurfaceTool
            Material? finish=null;  // ↳ Initialisiert finish mit null
            foreach(var b in sites){  // ↳ Verarbeitet jedes b aus sites
                if(b.Owner!=1||b.Kind!="path")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls b.Owner!=1||b.Kind!="path"
                var source=(MeshInstance3D)Lanes.Model(b,squareMasks[b.Id]);  // ↳ Initialisiert source mit (MeshInstance3D)Lanes.Model(b,squareMasks…
                finish??=source.GetActiveMaterial(0);  // ↳ Setzt finish nur dann auf source.GetActiveMaterial(0), wenn der Wert fehlt
                batch.AppendFrom(source.Mesh,0,new Transform3D(Basis.Identity,Locate(b)));  // ↳ Ruft batch.AppendFrom auf
                source.Free();  // ↳ Ruft source.Free auf
            }  // ↳ Ende von Schleife über sites
            if(squareRoad==null){  // ↳ Führt den Zweig aus, wenn squareRoad==null
                squareRoad=new(){Name="Dorfpflaster",CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};  // ↳ Setzt squareRoad auf eine neue Instanz mit ()
                AddChild(squareRoad);  // ↳ Hängt squareRoad in den Szenenbaum ein
            }  // ↳ Ende von Bedingung squareRoad==null
            squareRoad.Mesh=batch.Commit();squareRoad.MaterialOverride=finish;  // ↳ Setzt squareRoad.Mesh auf batch.Commit()
        }  // ↳ Ende von Bedingung dirty
        if(squareSeason==v.F.Season)return;  // ↳ Beendet den Aufruf, falls squareSeason==v.F.Season
        squareSeason=v.F.Season;  // ↳ Setzt squareSeason auf v.F.Season
        foreach(var node in planting)node.QueueFree();  // ↳ Verarbeitet jedes node aus planting
        planting.Clear();  // ↳ Leert planting
        foreach(var group in sites.Where(b=>b.Owner==1&&b.Kind=="border").GroupBy(b=>b.Id%3)){  // ↳ Verarbeitet jedes group aus sites.Where(b=>b.Owner==1&&b.Kind=…
            var template=(MeshInstance3D)Architecture.Model("border",squareSeason*3+group.Key);  // ↳ Initialisiert template mit (MeshInstance3D)Architecture.Model…
            var mesh=new MultiMesh{Mesh=template.Mesh,TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,InstanceCount=group.Count()};  // ↳ Initialisiert mesh mit ein neues Objekt vom Typ MultiMesh
            template.Free();  // ↳ Ruft template.Free auf
            int i=0;  // ↳ Initialisiert i mit 0
            foreach(var b in group){  // ↳ Verarbeitet jedes b aus group
                var rotation=new Basis(Vector3.Up,-Mathf.DegToRad(b.Degrees));  // ↳ Initialisiert rotation mit ein neues Objekt vom Typ Basis
                mesh.SetInstanceTransform(i++,new Transform3D(rotation,Locate(b)));  // ↳ Ruft mesh.SetInstanceTransform auf
            }  // ↳ Ende von Schleife über group
            var part=new MultiMeshInstance3D{Multimesh=mesh,Name="Stauden"+group.Key};  // ↳ Initialisiert part mit ein neues Objekt vom Typ MultiMeshInstance3D
            AddChild(part);planting.Add(part);  // ↳ Hängt part in den Szenenbaum ein
        }  // ↳ Ende von Schleife über sites.Where(b=>b.Owner==1&&b…
    }  // ↳ Ende von SquareMeshes
    internal PoolView WaterBody(int id)=>(PoolView)view[id].model;  // ↳ WaterBody liefert (PoolView)view[id].model
    internal int VisibleFish(int id)=>view.TryGetValue(id,out var pair)&&pair.model is PoolView pond?pond.Drawn:0;  // ↳ VisibleFish liefert je nach view.TryGetValue(id,out… entweder pond.Drawn oder 0
}  // ↳ Ende von WorldView
