using Godot;
namespace Tal;

public partial class Main
{
    void SolarChecks()
    {
        float winter=SolarCycle.At(3,1,14,12).Height,summer=SolarCycle.At(1,1,14,12).Height;
        Must(summer>winter+.5f&&winter>0,"Sonnenstand im Jahreslauf");
        int count=0;
        foreach(int length in new[]{1,7,14,28,365})
        for(int q=0;q<4;q++){
            for(int minute=0;minute<1440;minute+=3){
                var sun=SolarCycle.At(q,1,length,minute/60f);
                Must(sun.Direction.IsNormalized()&&sun.Direction.Y>0&&sun.Beam(0)>=sun.Beam(1)
                    &&sun.Beam(1)>=0&&sun.Day is >=0 and <=1&&sun.Amber is >=0 and <=1,"Himmelslicht");
                count++;
            }
            var dusk=SolarCycle.At(q,length,length,24);
            var dawn=SolarCycle.At((q+1)%4,1,length,0);
            Must(dusk.Direction.DistanceTo(dawn.Direction)<.001f&&Mathf.Abs(dusk.Day-dawn.Day)<.001f,"Kalenderübergang");
        }
        GD.Print($"OK SONNENBOGEN · {count} Zeiten, vier Jahreszeiten, fünf Kalenderlängen und Übergang am Jahresende");
    }
}

public partial class Main
{
    void SpecimenChecks()
    {
        var before=ValleyStore.Encode(V);
        var forms=new HashSet<(int,float)>();
        int stages=0;
        foreach(string key in CropsList){
            for(int stage=0;stage<=4;stage++){
                var bed=Crops.Model(key,stage,false,false,0,0);
                var plant=bed.GetNodeOrNull<MeshInstance3D>("Kultur");
                if(stage==0){
                    Must(plant==null,"Keine vorzeitige Keimung");
                    bed.Free();continue;
                }
                var mesh=(ArrayMesh)plant!.Mesh;
                using var arrays=mesh.SurfaceGetArrays(0);
                var positions=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var details=arrays[(int)Mesh.ArrayType.TexUV2].AsVector2Array();
                Must(positions.Length==details.Length&&details.Length>2&&positions.All(p=>p.IsFinite())
                    &&details.All(d=>d.IsFinite()&&d.Y>0),"Endliche Pflanzengeometrie "+key);
                Must(mesh.SurfaceGetArrayIndexLen(0)%3==0&&mesh.GetAabb().Size.Y>.026f,"Wuchsform "+key);
                if(stage==4)forms.Add((positions.Length,mesh.GetAabb().Size.Y));
                var copy=Crops.Model(key,stage,false,false,0,0);
                Must(copy.GetNode<MeshInstance3D>("Kultur").Mesh==mesh,"Geteiltes Kulturmodell");
                copy.Free();bed.Free();stages++;
            }
        }
        Must(forms.Count==CropsList.Length,"Kulturen identisch");
        var valley=Example();
        var t=valley.F.Tiles.First();
        t.Crop="bean";t.Age=1;t.Exposure=t.Ripening=0;
        t.Water=t.Soil.Deficit=false;t.Soil.Moisture=0;
        var a=Crops.Condition(valley,t,false);
        Must((a&LeafState.Dry)!=0,"Trockenstress");
        t.Water=true;t.Soil.Deficit=true;valley.F.Options.Nutrients=true;
        var ledger=valley.S.Water.Quality??=new WaterLedger();
        ledger.Root[t.Id]=WaterValues.CropLimit(t.Crop)!.Value*6.4m;
        Must(Crops.Condition(valley,t,false)==LeafState.Hungry,"Grenzwert inklusive");
        ledger.Root[t.Id]+=.0001m;
        Must(Crops.Condition(valley,t,false)==(LeafState.Hungry|LeafState.Saline),"Salzrand oberhalb Grenzwert");
        t.Age=Tal.Valley.Content.Goods[t.Crop].Days;t.Ripening=2;
        Must(Crops.Condition(valley,t,true)==(LeafState.Seed|LeafState.Glass|LeafState.Hungry),"Reife unter Glas");
        Must(ValleyStore.Encode(V).SequenceEqual(before),"Darstellung änderte den Hof");
        GD.Print($"OK BLATTPROBE · {forms.Count} Kulturen · {stages} Wuchsformen · Modellteilung, Saat, Trockenheit, Nährstoffe, Glas und EC-Grenze");
    }
}
