using Godot;
namespace Tal;

public partial class Main
{
    void GardenChecks(Valley farm)
    {
        var terrace=farm.S.Sites.Single(t=>t.Kind=="terrace");
        Must(farm.S.Trees.Count>=2&&farm.S.Trees.All(t=>t.Stage==3)&&farm.Pump!=null
            &&farm.S.Flocks.Single().Birds.Count>0&&farm.F.Tiles.Count(t=>t.Crop!="")>=6,"Ausbau und Besatz");
        Must(farm.S.Sites.All(s=>s==terrace||!s.Cells().Any(terrace.Has))&&
            !terrace.Has(terrace.Door)&&farm.Map.Find(farm.Home.Door,terrace.Door) is {Count:>0},"Terrassenzugang");
        var before=ValleyStore.Encode(farm);
        var row=new HashSet<Mesh>();
        for(int i=0;i<12;i++){
            var seat=(MeshInstance3D)Architecture.Model("terrace",i);
            var second=(MeshInstance3D)Architecture.Model("terrace",i);
            var bb=seat.GetAabb();
            Must(bb.Position.X>=-2&&bb.End.X<=2&&bb.Position.Z>=-1.5f&&bb.End.Z<=1.5f
                &&bb.End.Y is >2.46f and <2.58f&&bb.Position.Y is <0 and >-.1f,"Terrassengrenze "+bb);
            var m=seat.Mesh;
            Must(m==second.Mesh&&row.Add(m)&&m.GetSurfaceCount()>=7,"Terrassenvarianten und Materialgruppen");
            for(int j=0;j<m.GetSurfaceCount();j++){
                using var a=m.SurfaceGetArrays(j);
                var vertices=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var normals=a[(int)Mesh.ArrayType.Normal].AsVector3Array();
                Must(vertices.All(p=>p.IsFinite())&&normals.All(n=>n.IsFinite()&&n.LengthSquared()>.95f),"Defekte Geometrie");
            }
            seat.Free();second.Free();
        }
        Must(before.SequenceEqual(ValleyStore.Encode(farm)),"Sichtprüfung verändert Spielstand");
        var copy=ValleyStore.Decode(before);
        decimal cash=copy.F.Money;
        Must(copy.Dismantle(terrace.Id).Ok,"Terrasse abbauen");
        decimal built=copy.F.Money;
        Must(built>=cash&&copy.Build("terrace",terrace.At).Ok&&built-copy.F.Money==terrace.Price,"Kaufpreis");
        var restored=ValleyStore.Decode(ValleyStore.Encode(copy));
        Must(restored.At(terrace.At)?.Kind=="terrace"&&!restored.Build("lamp",terrace.At).Ok,"Belegter Sitzplatz nach Neustart");
        GD.Print("OK GARTENTERRASSE · 12 Varianten, Fußabdruck, Zugang, Materialteilung, Abbau, Bauen, Preis und Ladeprobe");
    }

    void BedPlacementChecks(Valley saved)
    {
        int count=0;
        foreach(var t in saved.F.Tiles.Where(t=>WorldView.PhaseOf(t)>0)){
            var b=saved.By(t.Id)!;
            int variant=Crops.Variant(saved.S.Seed,b.At);
            var expected=Crops.Model(t.Crop,WorldView.PhaseOf(t),false,t.Weed,variant,t.Density);
            try{
                Must(World.CropLayer(t.Id)==expected.GetNode<MeshInstance3D>("Kultur").Mesh,
                    "Andere Pflanze nach dem Laden "+t.Id);
                if(b.Kind=="bed"){
                    float x=(float)b.X,z=(float)b.Z;
                    float ground=World.Rise(x,z)+Crops.Topsoil(0,0,variant);
                    Must(Mathf.IsEqualApprox(World.Contact(x,z),ground),"Standhöhe auf dem Beet "+t.Id);
                }
                count++;
            }finally{expected.Free();}
        }
        Must(count>=2,"Pflanzen im Sommergarten");
        GD.Print($"OK BEETSTAND · {count} Kulturen im Schaugarten mit gespeichertem Hof verglichen, Bodenhöhe im Freiland");
    }

    // Isolated inputs for a renderer check. No polling of personal profiles.
    void FixtureMotion()
    {
        var site=V.S.Sites.Single(s=>s.Kind=="glass");
        var at=V.Player.At;
        decimal old=V.S.Water.Reserve;
        V.S.Water.Reserve=V.S.Water.TankCapacity*.5m;
        V.Player.At=site.Door;
        V.Player.Jobs.Add(new("water",site.Door,site.Id));
        World.Display(V,.31f,false);
        float slide=World.Slide(site.Id);
        Must(slide is >.3f and <.7f&&Mathf.IsEqualApprox(World.WaterHeight,.5f),"Tür auf Rollen und halber Tank");
        World.Display(V,1,true);
        Must(World.Slide(site.Id)==slide,"Tür in Pause");
        V.Player.Jobs.Clear();V.Player.At=at;
        V.S.Water.Reserve=0;
        World.Display(V,.8f,false);
        Must(World.Slide(site.Id)==0&&World.WaterHeight==0,"Türschluss und leerer Pegel");
        V.S.Water.Reserve=old;
        World.Display(V,0,false);
        GD.Print("OK GLASHAUS · Tür am Arbeitsziel, Pause und Rücklauf, halbvolle und leere Pegelsäule");
    }

    IEnumerable<int> GardenViews()
    {
        LoadWorld(Example());
        foreach(var view in new[]{
            ("terrace",6.8f,"sun",4.45f,.3f,.48f),
            ("bed",12f,"sun",3.3f,.59f,-.18f),
            ("glass",15.2f,"rain",8f,.41f,.31f),
            ("apple",18.8f,"cloud",8.7f,.32f,.75f),
            ("pond",20f,"mist",7.4f,.37f,-.46f),
            ("hut",8.3f,"snow",22f,.51f,.39f)
        }){
            var obj=V.S.Sites.First(o=>o.Kind==view.Item1);
            V.F.Minutes=60*view.Item2;
            V.F.Weather=view.Item3;
            var at=World.OnGround(WorldView.Locate(obj))+Vector3.Up*(obj.Kind=="bed"?.3f:.88f);
            World.Focus(at,view.Item4);World.Pitch=view.Item5;World.Yaw=view.Item6;
            World.Camera(V,0,true);
            for(int i=0;i<3;i++){World.Display(V,.84f,false);yield return 0;}
            Must(World.Eye.IsPositionInFrustum(at)&&RenderingServer.GetRenderingInfo(
                RenderingServer.RenderingInfo.TotalDrawCallsInFrame)>0,"Bildausschnitt "+view.Item1);
        }
        GD.Print("OK SOMMERLICHT · Schaugarten, sechs Kameras, Morgen bis Abend, Sonne, Regen, Wolken, Dunst und Schnee");
    }
}

public partial class WorldView
{
    internal Mesh CropLayer(int id)=>specimens[id].Mesh.Mesh;
}
