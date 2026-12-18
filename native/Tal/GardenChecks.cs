using Godot;
namespace Tal;

public partial class Landscape
{
    sealed partial class Geometry
    {
        internal bool FlowerLods(){
            bool Valid(List<int> indices)=>indices.Count>0&&indices.Count%3==0&&
                indices.All(i=>i>=0&&i<Vertices.Count)&&indices.Any(i=>Colors[i].A>.5f)&&
                indices.Any(i=>Vertices[i].Y<=0);
            return Vertices.All(p=>p.IsFinite())&&Normals.All(n=>n.IsFinite())&&
                Triangles.Count>distant.Count&&distant.Count>skyline.Count&&
                Valid(Triangles)&&Valid(distant)&&Valid(skyline);
        }
    }

    internal void FlowerChecks(Valley garden,Camera3D eye)
    {
        int original=density;
        var saved=ValleyStore.Encode(garden);
        HashSet<(int Kind,Transform3D Pose)> Roots()=>wildflowers
            .SelectMany((c,i)=>c.Poses.Select(p=>(i,p))).ToHashSet();
        var initial=Roots();
        var previous=new HashSet<(int Kind,Transform3D Pose)>();
        for(int i=0;i<wildflowers.Length;i++){
            if(!GrassClump(new Random(unchecked((int)borderSeed+i*179)),true,i,true).FlowerLods())
                throw new InvalidOperationException($"Entfernungsstufen am Blütensaum {i}");
        }
        for(int level=0;level<4;level++){
            Density(level);
            var roots=Roots();
            if(!RootedFringe||roots.Count!=WaysideBlooms||
                (level==0?roots.Count!=0:!previous.IsProperSubsetOf(roots)||wildflowers.Any(c=>c.Count==0)))
                throw new InvalidOperationException($"Versetzte oder fehlende Blütengruppen {level}");
            int framed=roots.Count(r=>eye.IsPositionInFrustum(r.Pose.Origin));
            GD.Print($"OK BLÜTENSAUM · Stufe {level} · {framed}/{roots.Count} Wurzeln im Kamerabereich · Mohn {wildflowers[0].Count} · Margeriten {wildflowers[1].Count} · Salbei {wildflowers[2].Count} · Kerbel {wildflowers[3].Count} · Lavendel {wildflowers[Lavender].Count}");
            previous=roots;
        }
        // Buy a real path on a copy. Both the replacement and restoring
        // the example must rebuild the edge without touching the live farm.
        var trial=ValleyStore.Decode(saved);
        static Cell At(Transform3D pose)=>new(Mathf.FloorToInt(pose.Origin.X),Mathf.FloorToInt(pose.Origin.Z));
        var cell=wildflowers[Lavender].Poses.Select(At).Distinct().First(c=>trial.BuildLine("path",[c]).Ok);
        Sync(trial);
        if(!RootedFringe||Roots().Any(r=>At(r.Pose)==cell))
            throw new InvalidOperationException("Blüten auf dem neuen Weg");
        Sync(garden);
        if(!previous.SetEquals(Roots()))throw new InvalidOperationException("Veränderter Saum nach Laden");
        Density(original);
        if(!initial.SetEquals(Roots())||!ValleyStore.Encode(garden).SequenceEqual(saved))
            throw new InvalidOperationException("Blütensaum änderte den Garten");
        GD.Print("OK BLÜTENWECHSEL · fünf Arten in drei Entfernungsstufen, vier Dichten, Wegbau und Rückkehr zum unveränderten Schaugarten");
    }
}

public partial class Main
{
    void VolumeChecks()
    {
        float worst=0;
        foreach(float pitch in new[]{0,.07f,.34f,.51f,.72f})foreach(float roll in new[]{-.05f,.04f}){
            var n=Vector3.Up.Rotated(Vector3.Right,pitch).Rotated(Vector3.Back,roll);
            float last=-1;
            foreach(float f in new[]{.01f,.06f,.19f,.32f,.5f,.77f,.94f,1f}){
                float plane=Person.WaterPlane(n,f);
                Must(plane>last,"Pegel muss mit der Menge steigen");
                last=plane;
                // Independent sum of uniformly spaced vertical columns.
                int points=0;
                double amount=0;
                for(int i=-60;i<=60;i++)for(int j=-60;j<=60;j++){
                    if(i*i+j*j>3600)continue;
                    float h=(plane-n.X*i*(.119f/60)-n.Z*j*(.138f/60))/n.Y;
                    points++;amount+=Math.Clamp((h+.124f)/.235f,0,1);
                }
                worst=Math.Max(worst,Math.Abs((float)(amount/points)/.85f-f));
            }
        }
        Must(worst<.001f,"Füllstand in der gekippten Kanne "+worst);
        var player=World.Actor(V.Player);
        var jug=player.GetNode<MeshInstance3D>("Gießkanne").Mesh;
        using var data=jug.SurfaceGetArrays(0);
        var pointsOnFace=data[(int)Mesh.ArrayType.Vertex].AsVector3Array()
            .Where(p=>Math.Abs((p-Person.RoseTip).Dot(Person.RoseAxis))<.00005f).ToArray();
        var holes=new HashSet<Vector3>();
        for(int i=0;i<17;i++){
            var mouth=Person.Nozzle(i);
            Must(holes.Add(mouth)&&Math.Abs(pointsOnFace.Min(p=>p.DistanceTo(mouth))-.0037f)<.00001f&&
                pointsOnFace.Count(p=>p.DistanceTo(mouth)<.00372f)>=12,"Messingbrause "+i);
        }
        Must(data[(int)Mesh.ArrayType.Color].AsColorArray().Select(c=>c.A).Distinct().Count()>=3,
            "Emaille, Stahlreifen und Messing");
        GD.Print("OK GIESSBRAUSE · 17 Bohrungen am bewegten Brausekopf, Emaille, Stahl und Messing");
        GD.Print("OK KANNENVOLUMEN · 80 Füllstände mit Neigung und Seitwärtsbewegung, Abweichung unter 0,1 Prozentpunkten");
    }

    // Sample sight lines against physical bars, fittings and benches. This
    // measures the available opening through the glass, not perceived quality.
    void GlassSight(Site glass)
    {
        var door=World.GlassDoor(glass.Id);
        var house=door.GetParent<MeshInstance3D>();
        List<Vector3> faces=[];
        foreach(var part in house.GetChildren().OfType<MeshInstance3D>().Prepend(house)){
            for(int i=0;i<part.Mesh.GetSurfaceCount();i++){
                if(part.Mesh.SurfaceGetMaterial(i)?.ResourceName=="Klarglas")continue;
                using var arrays=part.Mesh.SurfaceGetArrays(i);
                var p=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var ix=arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
                var pose=part.GlobalTransform;
                foreach(int j in ix)faces.Add(pose*p[j]);
            }
        }
        using var frame=new TriangleMesh();
        frame.CreateFromFaces(faces.ToArray());
        var eye=World.Eye;
        int Open(float height){
            int clear=0;
            for(int i=-4;i<=4;i++)for(int j=-4;j<=4;j++){
                var at=house.GlobalTransform*new Vector3(i*.21f,height,j*.21f);
                using var hit=frame.IntersectSegment(eye.GlobalPosition,at);
                if(hit.Count==0&&eye.IsPositionInFrustum(at))clear++;
            }
            return clear;
        }
        float Span(Vector3 centre){
            var d=eye.GlobalBasis.X*.83f;
            return (eye.UnprojectPosition(centre+d)-eye.UnprojectPosition(centre-d)).Length();
        }
        float width=Span(house.GlobalPosition+Vector3.Up*.41f);
        int soil=Open(.398f),leaves=Open(.83f);
        Must(width>=135&&soil>=50&&leaves>=57,$"Glasblick {width} · Erde {soil} · Blatt {leaves}");
        GD.Print($"OK GLASBLICK · Beetbreite {width:F1} px, freie Strahlen zum Boden {soil}/81 und zum Laub {leaves}/81 durch den Baukörper");
    }

    void RoofChecks(Site glass)
    {
        const int half=WeatherView.MapSide/2;
        using var img=Image.CreateEmpty(half*2,half*2,false,Image.Format.Rgbaf);
        for(int angle=0;angle<360;angle+=15){
            var house=glass with {At=new(-6,1),Skew=angle%90,Dir=angle/90};
            img.Fill(new(0,0,0,0));
            WeatherView.MarkRoof(img,house,.18f);
            var (a,u)=WeatherView.Mouth(house,.18f,1);
            var (other,w)=WeatherView.Mouth(house,.18f,-1);
            var centre=new Vector3((float)house.X,.334f,(float)house.Z);
            Must(((a+other)*.5f).IsEqualApprox(centre)&&u.IsEqualApprox(-w)&&Math.Abs(u.Length()-1)<.0001f&&
                (a-centre).Dot(new(u.X,0,u.Y))>Architecture.GlassWidth*.5f,"Fallrohre "+angle);
            var (dx,dz)=house.Shape.World(0,3.8);
            Must(img.GetPixel(Mathf.FloorToInt((float)dx)+half,Mathf.FloorToInt((float)dz)+half).A==0,"Regenschutz vor der Tür");
            foreach(double x in new[]{-2.37,0,2.37})foreach(double z in new[]{-1.86,0,1.86}){
                var (px,pz)=house.Shape.World(x,z);
                var r=img.GetPixel((int)Math.Floor(px)+half,(int)Math.Floor(pz)+half);
                var p=new Vector2((float)px-r.R,(float)pz-r.G).Rotated(1-r.A);
                float y=r.B-Math.Abs(p.Y)*2*Architecture.GlassRise/Architecture.GlassDepth;
                Must(Math.Abs(p.X-x)+Math.Abs(p.Y-z)<.001&&Math.Abs(y-(3.231-.939*Math.Abs(z)/1.88))<.001,
                    "Regenschutz am Glasdach "+angle);
            }
        }
        var rainfall=new WeatherView();
        try{
            World.AddChild(rainfall);
            rainfall.Build(World.Eye);rainfall.Configure(1,false);
            rainfall.UpdateRoofs(V);
            rainfall.UpdateWeather(1,"rain",10,false,V.Airflow);
            float wet=rainfall.Runoff;
            Must(rainfall.Outlets==2&&rainfall.Flowing&&wet>.25f,"Regenrinne");
            rainfall.UpdateWeather(18,"sun",10,true,V.Airflow);
            Must(rainfall.Runoff==wet,"Dachablauf in Pause");
            rainfall.UpdateWeather(1,"sun",10,false,V.Airflow);
            Must(rainfall.Runoff<wet&&rainfall.Runoff>0,"Ablauf nach Schauer");
            rainfall.UpdateWeather(6,"sun",10,false,V.Airflow);
            Must(!rainfall.Flowing&&rainfall.Runoff==0,"Trockenes Fallrohr");
        }finally{rainfall.Free();}
        GD.Print("OK REGENRINNE · zwei Ausläufe in 24 Drehungen, Pause, Nachlauf und Versiegen");
        var vent=World.Vent(glass.Id);
        float actual=vent.Angle;
        var sun=SunPosition.At(V.F.Season,V.F.Date,V.F.Options.Length,(int)V.F.Minutes/60f);
        Must(Mathf.IsEqualApprox(actual,Architecture.RoofVent.Opening(V.ClimateAt(glass).Temperature,sun.Height,V.F.Weather)),
            "Dachflügel an Standort und Uhrzeit");
        Must(Architecture.RoofVent.Opening(35,.9f,"rain")==0&&Architecture.RoofVent.Opening(35,.9f,"snow")==0&&
            Architecture.RoofVent.Opening(35,-.1f,"sun")==0&&Architecture.RoofVent.Opening(14,.46f,"sun")==0,
            "Geschlossenes Dach bei Niederschlag, nachts und im Kalten");
        float last=-1;
        for(int i=0;i<12;i++){
            vent.Pose(Architecture.RoofVent.Opening(20+i,.66f,"sun"));
            Must(vent.End.DistanceTo(vent.Tip)<.0001f&&vent.Tip.Y>last&&
                Math.Abs(vent.Elbow.DistanceTo(vent.Base)-.393f)<.0001f,"Gelenke der Dachlüftung "+i);
            last=vent.Tip.Y;
        }
        Must(vent.Tip.Y-vent.Base.Y>.55f,"Hub Dachflügel");
        vent.Pose(actual);
        GD.Print("OK DACHFLÜGEL · Standorttemperatur, Sonnenhöhe, Niederschlag und zwölf Scherenstellungen");
        GD.Print("OK REGENDACH · 24 Drehungen, First und beide Traufen, freier Vorplatz");
    }

    void GroundChecks(Site glass)
    {
        var land=World.GetChildren().OfType<Landscape>().Single();
        var scene=land.Contacts;
        var lane=V.S.Sites.First(b=>b.Kind=="path");
        var gravel=(MeshInstance3D)Lanes.Model(lane with{Pavers=false},5);
        var pavement=(MeshInstance3D)Lanes.Model(lane with{Pavers=true},15);
        try{
            using var chips=gravel.Mesh.SurfaceGetArrays(0);
            using var flags=pavement.Mesh.SurfaceGetArrays(0);
            var vertices=flags[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var marks=flags[(int)Mesh.ArrayType.TexUV].AsVector2Array();
            var edge=vertices.Where((v,i)=>marks[i].Y>.9f&&Math.Abs(v.X+.5f)<.00001f).ToArray();
            Must(edge.Length==6&&edge.All(v=>vertices.Any(p=>p.IsEqualApprox(v+Vector3.Right)))&&
                chips[(int)Mesh.ArrayType.TexUV].AsVector2Array().Any(v=>v.Y<-.5f),"Fugen und Kiesweg");
        }finally{gravel.Free();pavement.Free();}
        GD.Print("OK PFLASTERRELIEF · versetzte Steinreihen, sechs bündige Randpunkte und Kies am Wegrand");
        int updates=land.FringeUpdates,flowers=land.WaysideBlooms;
        var soil=V.F.Find(glass.Id)!.Soil;
        int last=soil.Moisture;
        soil.Moisture=(last+1)%101;land.Sync(V);
        soil.Moisture=last;land.Sync(V);
        var forms=land.GetChildren().OfType<MultiMeshInstance3D>()
            .Where(n=>n.Name.ToString().StartsWith("Wiese",StringComparison.Ordinal)&&n.Name!="Wiesenrand")
            .Select(n=>n.Multimesh.Mesh).Distinct().Count();
        Must(forms>=4&&land.VergeCount>100&&land.RootedFringe&&updates==land.FringeUpdates,
            $"Wiesensaum {forms} · {land.VergeCount} · {land.RootedFringe} · {updates}/{land.FringeUpdates}");
        Must(flowers>0&&land.WaysideBlooms==flowers,"Blütensaum bleibt verwurzelt");
        GD.Print($"OK WIESENSAUM · {flowers} Gruppen aus Mohn, Margeriten, Salbei, Kerbel und Lavendel, {forms} Grasformen, {land.VergeCount} verwurzelte Büschel, stabil beim Gießen");
        land.FlowerChecks(V,World.Eye);
        var front=glass.Shape.World(0,Architecture.GlassDepth*.5+.32);
        Must(scene.At(new((float)front.Item1,0,(float)front.Item2))>100,"Kontakt an der Eingangsstufe");

        using var field=new GroundContact();
        using var material=new ShaderMaterial();
        var model=Architecture.Model("glass");
        try{
            var dict=new Dictionary<int,(Node3D,string)>{{glass.Id,(model,"")}};
            model.Position=new(2,0,3);
            model.RotationDegrees=new(0,-45,0);
            field.Update(dict,material);
            Vector3 At(float x,float z)=>model.Transform*new Vector3(x,0,z);
            int baseShadow=field.At(At(0,2.21f));
            int threshold=field.At(At(0,2.42f));
            Must(baseShadow>100&&threshold<baseShadow&&threshold>0&&field.At(At(0,2.92f))==0&&
                field.At(At(-2.39f,0))>100,"Schräger Sockel und auslaufender Schatten");
            field.Update(dict,material);
            Must(field.Revision==1,"Unveränderte Grundrisse erneut gezeichnet");
            var old=At(-2.39f,0);
            model.Position+=new Vector3(12,0,0);
            field.Update(dict,material);
            Must(field.At(old)==0&&field.At(At(-2.39f,0))>100,"Schatten nach dem Versetzen");
            dict.Clear();field.Update(dict,material);
            Must(field.At(At(-2.39f,0))==0,"Schatten nach dem Entfernen");
        }finally{model.Free();}
        GD.Print("OK SOCKEL · Stufe und Fundament am gedrehten Gewächshaus, Auslauf, Versetzen und Entfernen");
    }

    void MaterialAgeChecks(){
        var copy=ValleyStore.Decode(ValleyStore.Encode(V));
        var added=copy.S.Sites.Where(t=>t.Kind=="terrace").MaxBy(t=>t.Id)!;
        Must(added.BuiltDay==copy.F.Day&&SurfaceHistory.Trace(copy,added).R==0&&
            SurfaceHistory.Trace(copy,copy.Home).R>.11f,"Baualter bei Bestand und neuem Sitzplatz");
        Must(copy.Finish().Ok&&SurfaceHistory.Trace(copy,added).R>0,"Alter nach Tageswechsel");
        var lamp=copy.S.Sites.MaxBy(t=>t.Id)!;
        Must(lamp.Kind=="lamp"&&copy.Build("lamp",lamp.At,lamp.Dir,lamp.Id).Ok&&
            copy.By(lamp.Id)!.StandingDays(copy.F.Day)==1,"Standzeit beim Versetzen");
        int idx=copy.S.Sites.FindIndex(t=>t.Id==added.Id);
        copy.S.Sites[idx]=added with{BuiltDay=copy.F.Day+1};
        bool rejected=false;
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){rejected=true;}
        Must(rejected,"Baujahr in der Zukunft");
        GD.Print("OK BAUALTER · Bestand, Neubau, Tageswechsel, Versetzen und Prüfung des Bautages");
    }

    // Identical farm, starting level and work phase. Only the player's
    // requested volume changes. Both previews must survive cancellation.
    void MeasuredFlowChecks(){
        (float radius,int drops) Sample(decimal litres){
            LoadWorld(Example());
            var glass=V.S.Sites.Single(site=>site.Kind=="glass");
            var water=V.S.Water;
            water.Fill();
            decimal total=water.Total,can=water.Can;
            World.Focus(WorldView.Locate(glass),6);World.Camera(V,0,true);
            Must(V.Irrigate(glass.At,glass.At,litres).Ok,"Dosierung "+litres);
            var worker=World.Actor(V.Player);
            for(int i=0;i<3200;i++){
                V.Advance(.0125);
                if(V.Player.Action!="water")continue;
                World.Display(V,.0125f,false);
                if(worker.Phase<.49f)continue;
                var sample=(World.WetRadius,worker.Specks);
                Must(worker.Dose==litres&&sample.Specks>0&&sample.WetRadius>0&&worker.GripError("water")<.001f&&
                    Math.Abs(worker.AppliedLitres-(float)litres*.5f)<.09f*(float)litres&&water.Total==total,
                    $"Menge und Hand am Griff {litres} l bei {worker.Phase} · {worker.AppliedLitres} l");
                V.Cancel();World.Display(V,.01f,false);
                Must(water.Total==total&&water.Can==can&&World.WetBed==0,"Abbruch der Dosis "+litres);
                return sample;
            }
            throw new InvalidOperationException("Gießstelle nicht erreicht");
        }
        var few=Sample(.25m);var many=Sample(5.75m);
        Must(many.radius>few.radius*2.7f&&many.drops>few.drops*2,"Unterschied der Wassergaben");
        GD.Print($"OK GIESSSTRAHL · 0,25 / 5,75 l · {few.drops} / {many.drops} Tropfen · Radius {few.radius:0.00} / {many.radius:0.00} m · beide abgebrochen");
    }

    IEnumerable<int> FormChecks()
    {
        foreach(var style in new[]{PlotStyle.Oval,PlotStyle.Triangle,PlotStyle.Polygon}){
            LoadWorld(Valley.Create(263));yield return 0;
            Hit("Beete");yield return 0;
            Hit(style==PlotStyle.Oval?"Rund / Oval":style==PlotStyle.Triangle?"Dreieck":"Freiform");yield return 0;
            Hit("Hochbeet");yield return 0;
            Draft=style==PlotStyle.Polygon?[new(0,0),new(4,0),new(4,1),new(1,1),new(1,4),new(0,4)]:[new(0,0),new(3,3)];
            UpdateDraft();yield return 0;
            Must(BedPreview?.Ready.Count==1&&BedPreview.Form?.Style==style,"Einzelbeet in der Vorschau");
            Hit("Vormerken");yield return 0;
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
            Hit("Beete");yield return 0;Hit("Phase öffnen");yield return 0;
            Hit("Beete anlegen");Drain();yield return 0;
            var site=V.S.Sites.Single(b=>b.Kind=="bed");
            var form=site.Form!;
            Must(site.Raised&&form.Style==style&&World.Contact(.12f,.12f)<
                (style==PlotStyle.Polygon?.43f:.2f),"Beetform und Randkontakt");
            int id=site.Id;
            V.F.Seeds["chive"]=(int)Math.Ceiling(form.Area/4);
            Must(V.Order("sow",site.At,"chive").Ok,"Schnittlauch säen");Drain();
            Must(V.F.Seeds["chive"]==0,"Passende Saatmenge");
            var plant=V.F.Find(id)!;
            plant.Age=plant.Definition.Days;plant.Round=plant.Definition.Cycles-1;
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
            var mesh=World.CropLayer(id);
            using var batch=mesh.SurfaceGetArrays(0);
            var pivots=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,Half>(
                batch[(int)Mesh.ArrayType.Custom0].AsByteArray().AsSpan()).ToArray();
            var roots=new HashSet<Vector2>();
            for(int i=0;i<pivots.Length;i+=2)roots.Add(new((float)pivots[i]+form.Centre.X,(float)pivots[i+1]+form.Centre.Y));
            Must(roots.Count==Bloom.Planting.For(plant).Plants&&roots.All(p=>form.Contains(p.X,p.Y)&&World.Contact(p.X,p.Y)>.24f),
                "Wurzeln und Höhe im freien Hochbeet");
            Inspect(id,true);yield return 0;
            Hit("Zurückschneiden");Drain();yield return 0;
            Must(V.F.Find(id) is {Crop:"chive",Ready:false},"Austrieb nach Klick");
            Inspect(id,true);yield return 0;Hit("Kultur entfernen");yield return 0;
            Must(!V.Busy,"Entfernung erst nach Bestätigung");
            Hit("Entfernen bestätigen");Drain();yield return 0;
            Must(V.F.Find(id) is {Crop:""}&&V.By(id)?.Form?.Style==style,"Form nach Entfernen");
        }
        LoadWorld(Valley.Create(263));yield return 0;
        Must(V.PrepareBeds([new(0,0),new(3,3)],PlotStyle.Oval,raised:true).Ok,"Rundes Mischbeet");Drain();yield return 0;
        var circle=V.S.Sites.Single(b=>b.Kind=="bed");
        Inspect(circle.Id,true);yield return 0;
        Hit("Mischkultur");yield return 0;Hit("Bereich teilen");yield return 0;
        var one=V.At(new(0,1))!;var two=V.At(new(3,1))!;
        Must(one.Id!=two.Id&&one.BedNumber==two.BedNumber&&Math.Abs(one.Area+two.Area-4*Math.PI)<1e-5,"Flächen der Halbkreise");
        Must(V.Order("sow",one.At,"radish").Ok&&V.Buy("chive",2).Ok&&V.Order("sow",two.At,"chive").Ok,"Zwei Kulturen");Drain();
        foreach(var tile in V.F.Tiles)tile.Age=tile.Definition.Days;
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Must(World.CropLayer(one.Id).GetSurfaceCount()>0&&World.CropLayer(two.Id).GetSurfaceCount()>0,"Zwei Kulturen sichtbar");
        foreach(var part in new[]{one,two}){
            Must(Enumerable.Range(0,part.Form!.Rim.Count).Count(i=>!part.Form.OutsideEdge(i))==1,"Keine Trennbretter");
            Inspect(part.Id,true);yield return 0;
            Hit("Kultur entfernen");yield return 0;Hit("Entfernen bestätigen");Drain();yield return 0;
        }
        Inspect(two.Id,true);yield return 0;
        Hit("Mischkultur");yield return 0;Hit("Alle Bereiche vereinen");yield return 0;
        Must(V.F.Tiles.Count==1&&V.By(circle.Id)?.Form?.Style==PlotStyle.Oval,"Kreis wiederhergestellt");
        LoadWorld(Valley.Create(263));yield return 0;
        Must(V.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon).Ok,"Großes Beet");Drain();
        var wide=V.S.Sites.Single(b=>b.Kind=="bed");
        Must(V.Order("sow",wide.At,"radish").Ok,"Große Aussaat");Drain();
        Must(V.Order("water",wide.At).Ok,"Großes Beet gießen");Drain();
        Must(V.Finish().Ok,"Wachstumsnacht");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        var grown=V.F.Find(wide.Id)!;
        Must(Bloom.Planting.For(grown).Plants==64&&Enumerable.Range(0,64).All(i=>World.SignalAt(wide,i)==V.Specimen(grown,i)),
            "64 individuelle Wuchsorte auf 16 m²");
        GD.Print("OK BEETFLÄCHE · 16 m², vier Saatportionen, 64 individuelle Pflanzen nach Gießen, Wachstum und Laden");
        GD.Print("OK MISCHBEET · Kreis in zwei Halbkreise teilen, Flächen, ein Außenrand, Radieschen und Schnittlauch, laden, getrennt räumen und vereinen");
        GD.Print("OK BEETKONTUR · Kreis, Dreieck und L als einzelne Hochbeete, Vorschau, Vorlage laden, Wurzeln, Höhenkontakt, Schnitt und bestätigtes Entfernen");
        LoadWorld(Valley.Create(263));yield return 0;
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;
        Hit("Beete");yield return 0;Hit("Pinsel");yield return 0;
        Plot(0,0,2,0);yield return 0;Plot(4,2);yield return 0;
        Must(BedPreview?.Ready.Count==3,"Zwei getrennte Beetstriche");
        Plot(4,2);yield return 0;
        Must(BedPreview?.Ready.Count==2,"Stelle aus dem Beetpinsel nehmen");
        StepPoint(false);yield return 0;
        Hit("Beete anlegen");Drain();yield return 0;
        Must(V.F.Tiles.Count==3&&V.At(new(2,2))==null,"Keine ungewollte Verbindung");
        LoadWorld(Valley.Create(263));yield return 0;
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;
        Hit("Mehr");yield return 0;Hit("Rasen mähen");yield return 0;Hit("Mähpinsel");yield return 0;
        Plot(0,0,2,0);yield return 0;Plot(2,2);yield return 0;
        Must(!V.Busy&&Draft?.Count==4,"Mähvorschau");
        Hit("Jetzt mähen");yield return 0;
        Must(V.Player.Jobs.SelectMany(Valley.MowingSquares).ToHashSet().SetEquals([new(0,0),new(1,0),new(2,0),new(2,2)]),"Mähauftrag");
        Drain();
        GD.Print("OK PINSELWAHL · zwei getrennte Striche, Abwahl, Rücknahme, drei Beete und vier markierte Quadratmeter Wiese");
    }

    IEnumerable<int> BedStyleChecks()
    {
        LoadWorld(Valley.Create(263));
        yield return 0;
        Hit("Beete");yield return 0;
        Must(!RaisedBeds,"Neue Beete zunächst ebenerdig");
        Hit("Hochbeet");Draft=[new(0,0)];UpdateDraft();yield return 0;
        Hit("Vormerken");yield return 0;
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Hit("Beete");yield return 0;Hit("Phase öffnen");yield return 0;
        Must(RaisedBeds&&V.Phase(0) is {Raised:true},"Hochbeet als Vorlage");
        Hit("Beete anlegen");yield return 0;
        Must(V.Player.Jobs.Single().Raised,"Bauart im Auftrag");
        Drain();yield return 0;
        var bed=V.At(new(0,0))!;
        Must(bed.Raised,"Hochbeet angelegt");
        Inspect(bed.Id,true);yield return 0;
        float high=World.Contact(1,1);
        Hit("Beet umbauen");yield return 0;
        Must(V.By(bed.Id) is {Raised:false}&&Mathf.IsEqualApprox(high-World.Contact(1,1),.26f),"Zum ebenerdigen Beet");
        Hit("Beet umbauen");yield return 0;
        Must(V.By(bed.Id) is {Raised:true}&&Mathf.IsEqualApprox(high,World.Contact(1,1)),"Zum Hochbeet");
        Open("");
        GD.Print("OK BEETART · Auswahl, Bauphase, Laden, Anlegen und Umbau in beide Richtungen");
    }

    IEnumerable<int> RainMorningChecks()
    {
        foreach(var frame in FormChecks())yield return frame;
        foreach(var frame in BedStyleChecks())yield return frame;
        MeasuredFlowChecks();
        LoadWorld(Example());
        World.MorningView(V);
        yield return 0;
        var glass=V.S.Sites.Single(b=>b.Kind=="glass");
        VolumeChecks();
        RoofChecks(glass);
        GlassSight(glass);
        GroundChecks(glass);
        var label=Ui.ActionArea("Feuchte am Beet");
        Must(label.HasArea()&&!label.Intersects(Ui.ActionArea("Karte"))&&!label.Intersects(Ui.ActionArea("Mehr")),
            "Beetanzeige verdeckt Schnellzugriff oder Kartenebene");
        Hit("Feuchte am Beet");yield return 0;
        Must(Frozen&&Panel=="nature"&&Ui.MeasuredSite==glass.Id&&Ui.HasAction("Gießen bestätigen")&&!V.Busy,
            "Aus der normalen Kamera direkt zum richtigen Beet");
        var door=World.GlassDoor(glass.Id);
        var doorSkin=door.GetSurfaceOverrideMaterial(0);
        var foliage=World.CropLayer(glass.Id);
        var skinBefore=foliage.SurfaceGetMaterial(0);
        Hit("Pflanze ansehen");yield return 0;
        World.Camera(V,0,true);
        Must(Selected==glass.Id&&Panel=="info"&&!V.Busy,"Beet ohne Gießauftrag ansehen");
        Must(door.GetSurfaceOverrideMaterial(0) is StandardMaterial3D faded&&faded.AlbedoColor.A<.05f&&
            foliage.SurfaceGetMaterial(0)==skinBefore,"Freie Sicht durch das Glas");
        void Frame(Site bed){
            var centre=World.OnGround(WorldView.Locate(bed))+Vector3.Up*(bed.Kind=="glass"?.58f:Architecture.BedLift(bed)+.32f);
            var side=World.Eye.GlobalBasis.X*.79f;
            var l=World.Eye.UnprojectPosition(centre-side);
            var r=World.Eye.UnprojectPosition(centre+side);
            Must(l.X>80&&r.X<1190&&l.Y is >140 and <740&&r.X-l.X>238,$"Beet im Blick {bed.Id} {l} {r}");
        }
        Frame(glass);
        foreach(string plant in new[]{"lettuce","tomato","pumpkin"}){
            var field=V.F.Tiles.First(t=>t.Ready&&t.Crop==plant&&V.By(t.Id)!.Kind=="bed");
            var site=V.By(field.Id)!;
            Inspect(site.Id,true);World.Camera(V,0,true);Frame(site);
            if(plant=="lettuce"){
                World.Zoom(new(800,450),.22f);World.Camera(V,0,true);
                Must(World.Distance is >1 and <1.3f&&World.Eye.Position.Y>.27f,"Detailansicht Kopfsalat");
            }
        }
        Open("");World.MorningView(V);yield return 0;
        Must(door.GetSurfaceOverrideMaterial(0)==doorSkin,"Tür nach der Untersuchung");
        GD.Print("OK NAHSICHT · Tomate unter Glas, drei Freilandkulturen, freie Sicht und wiederhergestellte Tür");
        GD.Print("OK MESSPUNKT · Direkte Untersuchung aus der Startkamera ohne Auftrag");
        var tile=V.F.Find(glass.Id)!;
        var station=World.Actor(V.Player);
        var required=V.S.Water.Required(tile,null,0);
        Must(V.S.Water.OpenGround==75&&tile.Soil.Moisture==25&&required==3.5m&&
            V.F.Tiles.Count(t=>V.S.Water.Need(t)>0)==1,"Morgen nach Regen");
        Must(World.Eye.IsPositionInFrustum(WorldView.Locate(glass))&&World.Eye.IsPositionInFrustum(
            WorldView.Locate(V.By(V.F.Tiles.First(t=>t.Crop=="pumpkin").Id)!)),"Glasdach und Freiland");
        foreach(string plant in new[]{"lettuce","tomato","pumpkin"}){
            var field=V.F.Tiles.First(t=>t.Ready&&t.Crop==plant&&V.By(t.Id)!.Kind=="bed");
            var site=V.By(field.Id)!;
            var point=World.OnGround(WorldView.Locate(site))+Vector3.Up*(Architecture.BedLift(site)+.36f);
            var at=World.Eye.UnprojectPosition(point);
            Must(WorldView.PhaseOf(field)==4&&World.Eye.IsPositionInFrustum(point)&&
                at.X is >70 and <1500&&at.Y is >140 and <755,"Reife Kultur in Startkamera "+plant+" "+at);
        }
        GD.Print("OK REIFE · Kopfsalat, Tomaten und Kürbis erntereif im Sichtfeld der Startkamera");
        var skin=World.CropLayer(tile.Id);
        int band=World.SoilBand(tile.Id);
        Must(World.Droop(glass)>0,"Trockenstress sichtbar");
        var copy=ValleyStore.Decode(ValleyStore.Encode(V));
        GardenChecks(copy);
        BedPlacementChecks(copy);
        var leaf=new PlantSignals();
        var sample=copy.F.Find(glass.Id)!;
        var yieldTest=ValleyStore.Decode(ValleyStore.Encode(copy));
        yieldTest.SetNature(HabitatSettings.Active);
        var control=yieldTest.F.Find(glass.Id)!;
        int full=yieldTest.Game.HarvestUnits(control);
        yieldTest.History(control)!.Missing=1;
        leaf.Start();leaf.Sample(yieldTest,control,glass);leaf.Finish();
        Must(yieldTest.Game.HarvestUnits(control)==full-1&&leaf.FruitLoss(glass)==255/full,
            "Fruchtfüllung bei vermindertem Ertrag");
        GD.Print("OK FRUCHTLAST · Ansatz und tatsächliche Ertragsminderung am Tomatenbeet");
        leaf.Start();leaf.Sample(copy,sample,glass);leaf.Finish();
        int wilt=leaf.Wilt(glass);
        Must(copy.ConfirmPour(copy.ConsultBed(sample.Id,1.1m)!).Ok,"Teilgabe");
        for(int i=0;i<6000&&copy.Busy;i++)copy.Advance(.05);
        leaf.Start();leaf.Sample(copy,sample,glass);leaf.Finish();
        Must(sample.Soil.Moisture==36&&leaf.Wilt(glass)==wilt&&
            Crops.SoilMoisture(36).Roughness<Crops.SoilMoisture(35).Roughness,"Boden bei Teilgabe");
        for(int i=0;i<35;i++)leaf.Animate(.1f*i);
        Must(leaf.Wilt(glass)>0&&leaf.Wilt(glass)<wilt,"Allmähliche Entlastung nach Teilgabe");
        foreach(float distance in new[]{5f,31f,16f}){
            World.Focus(WorldView.Locate(glass),distance);World.Camera(V,0,true);
            Must(World.CropLayer(tile.Id)==skin,"Wuchsform nach Zoom");
        }
        FixtureMotion();
        var w=V.S.Water;
        decimal total=w.Total,can=w.Can;
        Inspect(glass.Id,false);yield return 0;Hit("Standort");yield return 0;
        Hit("Pflanzenrat");yield return 0;
        var question=Ui.Widget<LineEdit>("bed.question");
        Must(question.Text=="Warum hängt meine Tomate?","Frage zur Kultur");
        question.Text="Wann habe ich zuletzt gegossen?";
        question.EmitSignal(LineEdit.SignalName.TextChanged,question.Text);yield return 0;
        Hit("Lokalen Rat fragen");yield return 0;
        Hit("Wasser");yield return 0;
        Must(question.Text=="Muss ich heute gießen?","Wasserfrage");
        var dose=Ui.Widget<LineEdit>("bed.dose.number");
        void EnterQuestion(string value){
            question.Text=value;
            question.EmitSignal(LineEdit.SignalName.TextChanged,value);
        }
        EnterQuestion("Reichen 700 ml?");yield return 0;
        Must(dose.Text=="0,7"&&Ui.HasAction("Gießen bestätigen")&&w.Total==total&&!V.Busy,"Menge im Fragetext");
        EnterQuestion("700 ml oder 1,2 l?");yield return 0;
        Must(!Ui.HasAction("Gießen bestätigen")&&!Ui.HasAction("Lokalen Rat fragen")&&!V.Busy,"Unklare Dosis sperrt Bestätigung");
        dose.Text="1,2";dose.EmitSignal(LineEdit.SignalName.TextChanged,dose.Text);yield return 0;
        Must(Math.Abs(Ui.Widget<HSlider>("bed.dose").Value-120)<.001&&Ui.HasAction("Gießen bestätigen")&&
            question.Text=="Muss ich heute gießen?","Manuelle Korrektur mit Dezimalkomma");
        GD.Print("OK MENGENVORSCHAU · 700 ml im Fragetext, Doppeldeutigkeit gesperrt, manuell auf 1,2 l geändert");
        EnterQuestion("Reichen 250 ml?");yield return 0;
        Must(dose.Text=="0,25"&&Ui.HasAction("Gießen bestätigen")&&w.Total==total&&!V.Busy,"Viertelliter als Vorschau");
        dose.Text="1,234";dose.EmitSignal(LineEdit.SignalName.TextChanged,dose.Text);yield return 0;
        Must(Ui.InvalidAmount("bed.dose")&&!V.Busy,"Keine ungenaue Eingabe übernehmen");
        GD.Print("OK BEETGESPRÄCH · Texteingabe, Themenwechsel, Dezimalkomma und ungültige Dosis");
        Hit("bed.dose.minus");yield return 0;Hit("Beetrat schließen");yield return 0;
        Must(can>=required&&V.Player.Jobs.Count==0&&w.Total==total,"Folgenlose Vorschau");
        Inspect(glass.Id,false);yield return 0;Hit("Pflanzenrat");yield return 0;
        Hit("bed.dose.minus");yield return 0;Hit("bed.dose.plus");yield return 0;
        Hit("Gießen bestätigen");yield return 0;
        Must(V.Player.Jobs is [{DoseLitres:3.5m}]&&Panel=="","Dosierung");
        void Midway(){
            for(int i=0;i<2400;i++){
                V.Advance(.0125);World.Display(V,.0125f,false);
                if(V.Player.Action=="water"&&V.Player.Jobs[0].Id==glass.Id&&World.Actor(V.Player).Phase<.274f)
                    Must(World.Actor(V.Player).Specks==0&&World.WetOpacity==0,"Erst nach dem Eintreten gießen");
                if(V.Player.Action=="water"&&V.Player.Work>=.48*Valley.Length(V.Player.Jobs[0]))return;
            }
            throw new InvalidOperationException("Gießphase nicht erreicht");
        }
        Midway();
        Must(World.Slide(glass.Id)>.95f&&station.Specks>0&&station.RenderedLitres>0&&
            station.RenderedLitres<(float)can&&w.Total==total,"Tür, Kanne und Strahl");
        Must(station.Splashes>4&&station.SplashHeight is >.018f and <.19f,
            "Tropfen an den Furchen "+station.SplashHeight);
        var splash=station.Impact-WorldView.Locate(glass);
        Must(Math.Abs(splash.X)<.97f&&Math.Abs(splash.Z)<.97f&&splash.Y>.29f,"Strahl außerhalb der Erde "+splash);
        Must(World.WetRadius is >.22f and <.64f&&World.WetOpacity>.8f&&
            Math.Abs(World.PourAt.X)<.98f&&Math.Abs(World.PourAt.Y)<.98f,"Sickerstelle unter Glas");
        float footprint=World.WetRadius;
        World.Focus(WorldView.Locate(glass),31);World.Camera(V,0,true);World.Display(V,0,false);
        Must(World.WetBed==glass.Id&&!World.Applied&&World.WetStart==25&&station.Specks>0&&
            Math.Abs(footprint-World.WetRadius)<.002f,"Wasser beim Herauszoomen");
        var paused=station.FirstDrop;
        int tracks=World.Impressions;
        World.Display(V,.3f,true);
        Must(tracks>0&&World.Impressions==tracks,"Aufgesetzte Stiefel "+tracks);
        GD.Print($"OK TRITTSPUREN · {tracks} Bodenkontakte auf dem Weg zum Gewächshaus, unverändert in Pause");
        Must(footprint==World.WetRadius&&paused.IsEqualApprox(station.FirstDrop),"Pausierter Strahl");
        int clean=V.Player.SoilMarks;
        V.Cancel();World.Display(V,.01f,false);
        Must(V.Player.SoilMarks==clean&&World.WaterMark(glass)==0,"Kein Arbeitsfleck beim Abbruch");
        Must(w.Can==can&&w.Total==total&&station.Specks==0&&World.WetOpacity==0&&tile.Soil.Moisture==25,"Abbruch");
        Must(V.Irrigate(glass.At,glass.At,required).Ok,"Zweiter Anlauf");
        Midway();
        var mid=ValleyStore.Encode(V);
        var previousField=World.GetChildren().OfType<Landscape>().Single().Field;
        LoadWorld(ValleyStore.Decode(mid));World.MorningView(V);World.Display(V,.01f,false);
        Must(World.Slide(glass.Id)>.95f&&World.Actor(V.Player).Specks>0&&Math.Abs(World.WetRadius-footprint)<.014f,"Tür und Strahl nach Laden");
        for(int i=0;i<200&&World.Actor(V.Player).Phase<.82f;i++){
            V.Advance(.0125);World.Display(V,.0125f,false);
        }
        Must(World.Actor(V.Player).Specks==0&&World.Actor(V.Player).Poured==1&&World.WetOpacity==1&&
            V.S.Water.Can==can&&V.Busy,"Rückweg vor Buchung");
        float finalRadius=World.WetRadius;
        var retreat=ValleyStore.Encode(V);
        LoadWorld(ValleyStore.Decode(retreat));
        World.Focus(WorldView.Locate(glass),59);World.Camera(V,0,true);World.Display(V,.01f,false);
        Must(World.Actor(V.Player).Specks==0&&World.WetOpacity==1&&Math.Abs(finalRadius-World.WetRadius)<.001f&&
            World.PourAt.Length()<.001f,"Nasse Erde beim Laden auf dem Rückweg");
        World.MorningView(V);
        GD.Print("OK RÜCKWEG · Spritzhöhe, trockene Türschwelle und nasse Erde auch nach Laden ohne sichtbaren Strahl");
        Drain();World.Display(V,.02f,false);
        w=V.S.Water;tile=V.F.Find(glass.Id)!;
        Must(w.Total==total+required&&w.Can==can-required&&tile.Soil.Moisture==60&&
             World.SoilBand(tile.Id)>band&&World.Droop(glass)>0,"Einmalige Buchung und feuchte Erde");
        Must(World.WetOpacity>.8f&&World.WetStart==25&&World.Applied,"Sickerstelle bei Buchung");
        var uniform=ValleyStore.Decode(ValleyStore.Encode(V));
        Must(uniform.Player.SoilMarks>clean&&World.Actor(V.Player).Marks==uniform.Player.SoilMarks&&
            uniform.Finish().Ok&&uniform.Player.SoilMarks==0,"Arbeitskleidung nach Pflege, Laden und neuem Morgen");
        GD.Print("OK ARBEITSSPUREN · Abbruch, Bodenkontakt, Laden und Kleiderwechsel am Morgen");
        for(int i=0;i<35;i++)World.Display(V,.1f,false);
        Must(World.Droop(glass)==0&&World.WetOpacity==0&&World.Slide(glass.Id)==0&&World.Actor(V.Player).Specks==0&&
             !V.Irrigate(glass.At,glass.At,required).Ok&&w.Total==total+required,"Erholung oder Doppelbuchung");
        float blot=World.WaterMark(glass);
        Must(blot>.88f,"Sickerstelle muss nach der Oberflächenwelle sichtbar bleiben");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));World.MorningView(V);World.Display(V,0,false);
        tile=V.F.Find(glass.Id)!;
        Must(Mathf.IsEqualApprox(World.WaterMark(glass),blot)&&V.S.Water.Total==total+required,"Gießspur nach Laden");
        var now=V.F.Minutes;
        V.F.Minutes+=114;World.Display(V,0,false);
        Must(World.WaterMark(glass)==0&&tile.Soil.Moisture==60,"Nur Oberflächenspur abtrocknen");
        V.F.Minutes=now;World.Display(V,0,false);
        GD.Print("OK GIESSFLECK · unter Glas nach Laden, mit der Hofzeit abgetrocknet, Vorrat und Feuchte erhalten");
        Must(V.ConsultBed(tile.Id) is {CanPour:false} advice&&advice.Next.Contains("Nicht gießen")&&
            V.History(tile)?.Care is {Litres:3.5m},"Pflanzenrat nach dem Gießen");
        GD.Print("OK VERSICKERN · Strahlkontakt, Teilmenge, Pause, Abbruch, Laden und Einziehen am selben Boden");
        GD.Print("OK PFLANZENRAT · Standort, Offline-Auswahl, Menge, Abbruch, Bestätigung und Nässe");
        GD.Print("OK REGENMORGEN · Wiese 75 %, Glas 25 → 60 %, 3,5 l einmalig, Zoom, Tür, Auftreffpunkt, Abbruch, Laden und Aufrichtung");
        Inspect(glass.Id,false);yield return 0;Hit("Pflanzenrat");yield return 0;
        Must(!Ui.HasAction("Gießen bestätigen")&&Ui.HasAction("Beetarbeit bestätigen")&&V.Player.Jobs.Count==0,
            "Bei ausreichender Feuchte nur die andere Pflege anbieten");
        Hit("Beetarbeit bestätigen");yield return 0;
        Must(V.Player.Jobs is [{Tool:"weed"}]&&Panel==""&&w.Total==total+required,"Unkraut statt Wasser");
        V.Cancel();
        Must(tile.Weed&&w.Total==total+required,"Pflege abbrechen");
        GD.Print("OK PFLEGEWAHL · bei feuchter Tomate Jäten statt Gießen, einzeln bestätigt und abgebrochen");
        SurfaceChecks();CropVariantChecks();
        Paused=true;
        var original=ValleyStore.Encode(V);
        SwitchTool("build");yield return 0;Hit("Gartenterrasse");yield return 0;
        Must(!IsInstanceValid(previousField)&&IsInstanceValid(World.GetChildren().OfType<Landscape>().Single().Field),
            "Bodenmaterial über den Hofwechsel hinaus behalten");
        GD.Print("OK HOFWECHSEL · altes Bodenmaterial freigegeben, neue Bodenmaske aktiv");
        Hit("Sitzplatz gestalten");yield return 0;
        Must(Frozen&&World.SeatModels==1,"3D-Sitzplatzvorschau");
        var wish=Ui.Widget<LineEdit>("seat.wish");
        wish.Text="Schattiger Sitzplatz bis 53,99 €";
        wish.EmitSignal(LineEdit.SignalName.TextChanged,wish.Text);yield return 0;
        Must(World.SeatModels==0,"Alten Entwurf beim Bearbeiten verwerfen");
        Hit("Wunsch prüfen");yield return 0;
        var firstSeat=World.Target;
        Hit("Weitere Lage");yield return 0;
        Must(World.SeatModels==1&&firstSeat.DistanceTo(World.Target)>2,"Andere Lage im Gelände");
        Hit("Vorige Lage");yield return 0;
        Must(World.Target.IsEqualApprox(firstSeat),"Vorherige Lage wiederfinden");
        wish.Text="Für 2 Personen, Sitzplatz ohne Leuchte und Pflaster";
        wish.EmitSignal(LineEdit.SignalName.TextChanged,wish.Text);yield return 0;Hit("Wunsch prüfen");yield return 0;
        Must(World.SeatModels==1&&!Ui.HasAction("Sitzplatz light")&&!Ui.HasAction("Sitzplatz paved")&&
            Ui.HasAction("Sitzplatz plain"),"Ausgeschlossene Extras in der Vorschau");
        wish.Text="Schattiger Sitzplatz mit Leuchte und Pflaster bis 68 €";
        wish.EmitSignal(LineEdit.SignalName.TextChanged,wish.Text);yield return 0;Hit("Wunsch prüfen");yield return 0;
        Must(World.SeatModels==4&&Ui.HasAction("Sitzplatz litpath")&&Ui.HasAction("Sitzplatz bauen")&&
            !Ui.HasAction("Sitzplatz plain"),"Schatten mit Leuchte und Pflaster");
        GD.Print("OK ABENDPLATZ · vier Vorschauobjekte unter gemeinsamer Preisgrenze mit freiem Zugang");
        wish.Text="Sitzplatz mit Abendlicht";
        wish.EmitSignal(LineEdit.SignalName.TextChanged,wish.Text);yield return 0;Hit("Wunsch prüfen");yield return 0;
        Must(World.SeatModels==2,"Hofleuchte am Sitzplatz");
        Hit("Sitzplatz paved");yield return 0;Must(World.SeatModels==3,"Pflasterzugang");
        Hit("Entwurf verwerfen");yield return 0;
        Must(World.SeatModels==0&&original.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne Kosten");
        decimal cash=V.F.Money;
        SwitchTool("build");yield return 0;Hit("Gartenterrasse");yield return 0;
        Hit("Sitzplatz gestalten");yield return 0;Hit("Sitzplatz light");yield return 0;
        Hit("Sitzplatz bauen");yield return 0;
        Must(Panel==""&&World.SeatModels==0&&V.F.Money==cash-62&&
            ValleyStore.Decode(ValleyStore.Encode(V)).S.Sites.Count(x=>x.Kind=="terrace")==2,"Entwurf übernommen");
        MaterialAgeChecks();
        GD.Print("OK SITZPLATZ · drei geprüfte 3D-Entwürfe, Preisgrenze, Lagewechsel, Abbruch, Bau und Laden");
        LoadWorld(Valley.Create(263));yield return 0;
        Must(V.Area("hoe",new(0,0),new(4,0)).Ok,"Drei Beete");Drain();
        Must(V.Area("sow",new(0,0),new(4,0),"radish").Ok,"Drei Aussaaten");Drain();yield return 0;
        Hit("Schnell jobs");yield return 0;Hit("Morgenrunde");yield return 0;
        Hit("Runde Heute");yield return 0;Hit("Priorität Kurzer Weg");yield return 0;
        var ideas=V.MorningIdeas(V.PlanMorning(V.MorningSettings),MorningPriority.Near);
        Must(ideas.Count==3,"Drei Vorschläge");
        Hit("Weg ansehen 2");yield return 0;
        Must(Ui.PreviewKey==ideas[2].Key&&!Ui.HasAction("Heute starten")&&Ui.HasAction("Als Erstes wählen")&&!V.Busy,
            "Anderen Weg ohne Ausführung ansehen");
        Hit("Weg ansehen 0");yield return 0;
        Must(Ui.PreviewKey==ideas[0].Key&&Ui.HasAction("Heute starten"),"Reihenfolge beim Wegvergleich behalten");
        Hit("Lokale Empfehlung für Schritt 1");yield return 0;Hit("Vorziehen 1");yield return 0;
        Hit("Heute starten");yield return 0;
        Must(V.Player.Jobs.Count==1&&"bed"+V.Player.Jobs[0].Id==ideas[1].Key,"Nur geänderter erster Schritt");
        var outside=V.By(V.Player.Jobs[0].Id)!;
        World.Focus(WorldView.Locate(outside),10);World.Camera(V,0,true);
        Midway();
        var mouth=World.Actor(V.Player);
        var ground=mouth.Impact;
        Must(World.WetRadius>.11f&&Math.Abs(ground.X-outside.X)<.98f&&Math.Abs(ground.Z-outside.Z)<.98f&&
            Math.Abs(ground.Y-World.Contact(ground.X,ground.Z))<.035f,"Strahlkontakt im Freiland "+ground);
        Drain();World.Display(V,.02f,false);
        Must(V.History(V.F.Find(outside.Id)!)?.Care is {Tool:"water",Litres:>0}&&World.WetOpacity>0,"Wirkung auf dem eigenen Hof");
        GD.Print("OK FREILAND · Gießstrahl und nasse Erde auf dem eigenen Hof");
        yield return 0;
        var snapshot=ValleyStore.Encode(V);
        Hit("Heute fortsetzen");yield return 0;
        Must(Panel=="morning"&&Frozen&&!V.Busy,"Folgeweg nur ansehen");
        Hit("Vorziehen 1");yield return 0;
        Hit("Heute starten");yield return 0;
        Must(V.Player.Jobs.Count==1&&"bed"+V.Player.Jobs[0].Id==ideas[2].Key,"Nächsten Schritt selbst wählen");
        V.Cancel();yield return 0;
        Must(!V.Busy,"Morgenrunde nach Abbruch");
        Hit("Heute fortsetzen");yield return 0;Hit("Heute starten");yield return 0;
        Must(V.Player.Jobs.Count==1&&"bed"+V.Player.Jobs[0].Id==ideas[2].Key,"Abgebrochenen Schritt erneut prüfen");
        LoadWorld(ValleyStore.Decode(snapshot));
        Must(!V.Busy&&V.MorningIdeas(V.PlanMorning(V.MorningSettings),MorningPriority.Near).Count==2,
            "Nur eine Ausführung nach Laden");
        GD.Print("OK FOLGEWEG · nach jedem Schritt neu geprüft, selbst umsortiert, abgebrochen, fortgesetzt und geladen");
        TransferChecks();
        foreach(int tick in SwitchAtDock())yield return tick;
        foreach(int tick in DeliveryMorning())yield return tick;
        foreach(int tick in SharedMaterials())yield return tick;
        GD.Print("OK HEUTE · maximal drei Schritte, Wegpriorität, umsortiert und einzeln gestartet");
        yield return 0;
    }

    IEnumerable<int> SharedMaterials(){
        LoadWorld(Valley.Create(884));
        foreach(int z in new[]{3,8})foreach(int x in new[]{0,-6,6})
            Must(V.Stake(new(0,"shed",new(x,z),0,0)).Ok,"Bauplatz");
        var yards=V.S.Sites.Where(s=>s.Kind=="yard").ToArray();
        var before=ValleyStore.Encode(V);
        Inspect(yards[0].Id,true);yield return 0;
        Hit("Material prüfen");yield return 0;
        Hit("Schritt prüfen");yield return 0;
        Hit("Baustellen vergleichen");yield return 0;
        var cash=Ui.Widget<LineEdit>("build.reserve.number");
        cash.Text="26,01";cash.EmitSignal(LineEdit.SignalName.TextChanged,cash.Text);yield return 0;
        Hit("Weitere");yield return 0;
        Hit("Vorrang "+yards[5].Id);yield return 0;
        Must(Ui.HasAction("Vorrang "+yards[0].Id)&&!Ui.HasAction("Vorrang "+yards[5].Id),"Vorrang von Seite zwei");
        Hit("Vorrang prüfen");yield return 0;
        Must(!Ui.HasAction("Materialentwurf")&&cash.Text=="26,01","Rücklage über Seiten hinweg");
        cash.Text="26,00";cash.EmitSignal(LineEdit.SignalName.TextChanged,cash.Text);yield return 0;
        Must(Ui.HasAction("Materialentwurf"),"Ein Paket ist bezahlbar");
        Hit("Materialentwurf");yield return 0;
        Open("");yield return 0;
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Kein Kauf durch Umverteilung");
        GD.Print("OK BAUVERGLEICH · sechs Baustellen, Vorrang auf Seite zwei, gemeinsame Rücklage, Entwurf verworfen");
    }

    IEnumerable<int> DeliveryMorning(){
        LoadWorld(Valley.Create(263));
        var at=new Cell(0,0);
        void Do(Bloom.Result result){
            Must(result.Ok,result.Message);Drain();
        }
        Do(V.Area("hoe",at,new(2,0)));Do(V.Area("sow",at,new(2,0),"radish"));
        for(int i=0;i<6&&!V.F.Tiles.First().Ready;i++){
            if(!V.Game.Wet(V.F.Tiles.First()))Do(V.Area("water",at,new(2,0)));
            Do(V.Finish());
        }
        Do(V.Order("harvest",at));Do(V.Finish());
        Do(V.SaveMorningSettings(new(Harvest:CareHarvest.Alles)));
        var request=V.F.World.Open!;
        Must(V.RequestQuote()!=null&&request.K=="radish","Lieferbare Dorfanfrage");
        decimal cash=V.F.Money;
        yield return 0;
        Hit("Schnell jobs");yield return 0;Hit("Morgenrunde");yield return 0;
        Hit("Runde Heute");yield return 0;
        var ideas=V.MorningIdeas(V.PlanMorning(V.MorningSettings),MorningPriority.Urgent);
        int delivery=ideas.ToList().FindIndex(s=>s.Delivery);
        Must(delivery>=0&&ideas.Count>1,"Anfrage und Pflege");
        Hit("Weg ansehen "+delivery);yield return 0;
        Must(Ui.PreviewKey==ideas[delivery].Key&&V.F.Money==cash&&!V.Busy,"Lieferroute ansehen");
        if(delivery!=0){Hit("Als Erstes wählen");yield return 0;}
        Hit("Heute starten");yield return 0;
        Must(V.Busy,"Lieferung starten");
        Open("");Drain();yield return 0;
        Must(V.F.Money==cash+request.Reward&&V.F.World.Open==null&&Ui.HasAction("Heute fortsetzen"),
            "Heute fortsetzen direkt am Hof nach dem Verkauf");
        Hit("Heute fortsetzen");yield return 0;
        Must(Panel=="morning"&&Frozen&&!V.Busy&&Ui.PreviewKey.StartsWith("bed")&&V.F.Money==cash+request.Reward,
            "Neue Pflegevorschau ohne zweite Lieferung");
        Open("");yield return 0;
        Hit("Runde ausblenden");yield return 0;
        Must(!Ui.HasAction("Heute fortsetzen")&&!V.Busy,"Runde ausblenden");
        GD.Print("OK LIEFERMORGEN · Ernte und Dorfanfrage, Wegvergleich, Verkauf, vom Hof zur nächsten Pflege und Ausblenden");
    }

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
        int count=0,picks=0,crossings=0;
        float maxStep=0;
        foreach(var t in saved.F.Tiles.Where(t=>WorldView.PhaseOf(t)>0)){
            var b=saved.By(t.Id)!;
            int variant=Crops.Variant(saved.S.Seed,b.At);
            var expected=Crops.Model(t.Crop,WorldView.PhaseOf(t),false,t.Weed,variant,t.Density,b.Kind=="glass");
            try{
                Must(World.CropLayer(t.Id)==expected.GetNode<MeshInstance3D>("Kultur").Mesh,
                    "Andere Pflanze nach dem Laden "+t.Id);
                float x=(float)b.X,z=(float)b.Z;
                float baseY=World.Rise(x,z)+(b.Kind=="glass"?.28f:b.Raised?.26f:0);
                Must(World.BedLayersAt(t.Id,baseY),"Erde und Pflanzen auf derselben Höhe "+t.Id);
                Must(Mathf.IsEqualApprox(World.Contact(x,z),baseY+Crops.Topsoil(0,0,variant)),"Standhöhe auf dem Beet "+t.Id);
                if(b.Raised){
                    // A ray to the far edge must not fall through onto the next row.
                    var target=new Vector3(x-.5f,baseY+.118f,z-.97f);
                    var screen=World.Eye.UnprojectPosition(target);
                    if(World.Eye.IsPositionInFrustum(target)){
                        var cell=new Cell(b.At.X,b.At.Z);
                        Must(World.Pick(V,screen,out _,bedsOnly:true)==cell&&World.Pick(V,screen)==cell,
                            "Auswahl am hinteren Beetrand "+t.Id);
                        picks++;
                    }
                    var outside=b.At.Offset(0,2);
                    if(saved.At(outside)==null){
                        float line=x-.5f;
                        float previous=World.WalkingHeight(line,z+.5f);
                        Must(previous>baseY&&World.Contact(line,z+.98f)>baseY+.11f,"Stand auf Erde und Brett");
                        for(int i=1;i<=100;i++){
                            float h=World.WalkingHeight(line,z+.5f+i*.01f);
                            maxStep=Math.Max(maxStep,Math.Abs(previous-h));
                            previous=h;
                        }
                        Must(Mathf.IsEqualApprox(previous,World.Rise(line,z+1.5f)),"Stand auf der Wiese");
                        crossings++;
                    }
                }
                count++;
            }finally{expected.Free();}
        }
        Must(count>=2&&picks>0&&crossings>0&&maxStep<.022f,"Hochbeete im Sommergarten "+picks+"/"+crossings+"/"+maxStep);
        GD.Print($"OK BEETSTAND · {count} geladene Kulturen, {picks} Treffer am hinteren Rand, {crossings} Übergänge zur Wiese, maximal {maxStep*1000:0.0} mm Höhenänderung je cm Weg");
    }

    IEnumerable<int> SwitchAtDock()
    {
        LoadWorld(Valley.Create(263));
        Must(V.Order("walk",V.Hall.Service).Ok,"Marktweg");Drain();
        Must(V.TakeCart(CartSize.Handkorb).Ok&&V.FetchItem("pea",1).Ok,"Erbsensaat");Drain();
        Must(V.Order("walk",V.Hall.Checkout).Ok,"Kassenweg");Drain();
        Must(V.PayAtTill(V.TillQuote()).Ok&&V.Hire().Ok,"Bezahlung und Schicht");
        decimal cash=V.F.Money;
        Ui.MarketObject(V.Hall.Dock,true);yield return 0;
        Hit("Ab Rampe");yield return 0;
        for(int i=0;i<1000&&V.Player.Work<.12;i++)V.Advance(.02);
        World.Display(V,.02f,false);yield return 0;
        Must(V.Player.At==V.Hall.Dock&&World.Centre.Packages==1,"Ware an der Rampe");
        Hit("Fahrten pausieren");yield return 0;
        Hit("Mira ab Rampe");yield return 0;
        Must(V.PendingPurchase is {Carrier:1}&&V.Player.Jobs.Count==0&&V.InStore("pea")==0,"Eindeutiger Träger");
        for(int i=0;i<5000&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.02);
        World.Display(V,0,true);
        Must(V.PendingPurchase is {Carrier:1,OnBoard:1}&&World.Centre.Packages==0,"Verladung mit Mira");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;
        Must(V.PendingPurchase==null&&V.InStore("pea")==1&&V.F.Money==cash&&V.S.Trips==1,"Entladung der Schicht");
        GD.Print("OK ABHOLUNG · Schicht an der Rampe, Ware verschwindet beim Verladen, Spielstand und Hoflager");
    }

    void TransferChecks()
    {
        LoadWorld(Example());
        var w=V.S.Water;
        var pump=V.Pump!;
        float offset=0;int carried=0;
        void Follow(string action,Site site){
            World.Focus(WorldView.Locate(site),7);World.Camera(V,0,true);
            for(int i=0;i<3200;i++){
                V.Advance(.0125);World.Display(V,.0125f,false);
                var worker=World.Actor(V.Player);
                if(V.Player.Action=="walk"&&V.Player.Jobs.FirstOrDefault()?.Tool==action){
                    Must(worker.CarryingCan&&worker.GripError("carry_can")<.001f&&worker.Specks==0&&
                        Math.Abs(worker.RenderedLitres-(float)w.Can)<.001f,"Kanne auf dem Weg "+action);
                    carried++;
                }
                if(V.Player.Action!=action||V.Player.Work<.31*Valley.Length(V.Player.Jobs[0]))continue;
                bool take=action!="store";
                var hand=take?"fill":action;
                Must(worker.GripError(hand)<.001f&&worker.Specks>0&&worker.Fixture.HasValue,"Griffe und Strahl "+action);
                Vector3 tap=worker.Fixture!.Value;
                if(take){
                    Must(worker.PlaneError<.0001f&&worker.Impact.DistanceTo(worker.Position+worker.Basis*worker.FillSurface)<.0001f,
                        "Zulauf endet am steigenden Wasser");
                    var first=worker.Position+worker.Basis*worker.FirstDrop;
                    var aim=worker.Inlet-tap;
                    offset=Math.Max(offset,new Vector2(aim.X,aim.Z).Length());
                    Must(first.DistanceTo(tap)<.029f&&aim.Y<-.03f&&offset<.09f,"Auslauf über der Öffnung "+action+" "+aim);
                }else Must(worker.Impact.DistanceTo(tap)<.04f,"Rücklauf in den Trichter");
                float change=worker.RenderedLitres-(float)w.Can;
                Must((take?change>0:change<0)&&Math.Abs(World.WaterHeight*(float)w.TankCapacity-
                    ((float)w.Reserve-(site==pump?change:0)))<.001f,"Pegel während "+action);
                float fromWell=site==pump?0:change*(action=="purify"?2:1);
                Must(Math.Abs(World.WellHeight*w.WellCapacity-((float)w.Well-fromWell))<.001f,
                    "Tageskontingent einschließlich Filterverlust "+action);
                if(V.Player.Work>=.53*Valley.Length(V.Player.Jobs[0]))return;
            }
            throw new InvalidOperationException("Kein Transfer "+action);
        }
        decimal tank=w.Reserve,can=w.Can,well=w.Well;
        Must(can>0&&tank<w.TankCapacity&&V.Order("store",pump.At).Ok,"Rücklauf starten");
        Follow("store",pump);
        Must(w.Can==can&&w.Reserve==tank,"Zu früh umgefüllt");
        V.Cancel();World.Display(V,.04f,false);
        Must(w.Can==can&&w.Reserve==tank&&World.Actor(V.Player).Specks==0&&
            Math.Abs(World.WaterHeight*(float)w.TankCapacity-(float)tank)<.001f,"Rücklauf abbrechen");
        Must(V.Order("store",pump.At).Ok,"Tonne füllen");Drain();
        Must(w.Can+w.Reserve==tank+can&&w.Reserve>tank,"Wasserbilanz beim Umfüllen");
        decimal stored=w.Reserve,left=w.Can;
        if(w.Quality==null)Must(V.StartWaterBook().Ok,"Wasserbuch");
        Must(V.CommissionBlend(V.PlanBlend(new(.5m,.3m,true))).Ok,"Mischauftrag");
        Follow("purify",V.Well);Follow("draw_tank",pump);
        Must(w.Well==well-1&&w.Can==left+.5m&&w.Reserve==stored,"Erster Teil der Mischung");
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V));
        LoadWorld(loaded);
        World.Display(V,0,false);
        Must(World.Actor(V.Player).ReserveChange<0,"Mischauftrag nach Laden");
        Drain();
        w=V.S.Water;
        Must(w.Well==well-1&&w.Reserve==stored-.3m&&w.Can==left+.8m,"Menge nach Laden");
        Must(V.Order("fill",V.Well.At).Ok,"Brunnenauftrag");
        Follow("fill",V.Well);V.Cancel();
        Must(w.Can==left+.8m&&w.Well==well-1,"Abbruch am Brunnen");
        Must(carried>30,"Weg von Brunnen zu Tonne");
        GD.Print($"OK UMFÜLLEN · Tragen, Auslauf, beide Griffe, Rücklauf, Pegel, Abbruch, Aufbereitung und Laden · Versatz {offset*1000:F1} mm");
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
        int reflections=Graphics[VisualSettings.Key.Reflections];
        Must(World.Mirrors.Active==(reflections>=2)&&World.Mirrors.Changes==(reflections>=2?1:0),
            "Spiegelkarte nur für örtliche Spiegelungen aufbauen");
        // Exercise the real graphics switch without changing saved preferences.
        Graphics.Select((int)VisualSettings.Key.Reflections,2);
        World.ApplyVisuals(Graphics);
        int changes=World.SkyChanges;
        int stamps=World.Mirrors.Changes;
        float dawn=0,noon=0,dusk=0;
        var hut=V.S.Sites.First(site=>site.Kind=="hut");
        float roof=World.Mirrors.TopAt(WorldView.Locate(hut));
        Must(roof>2,$"Dach im Spiegelbild {roof}");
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
            if(view.Item1=="terrace")dawn=World.Haze;
            if(view.Item1=="bed")noon=World.Haze;
            if(view.Item1=="pond")dusk=World.Haze;
            Must(World.Eye.IsPositionInFrustum(at)&&RenderingServer.GetRenderingInfo(
                RenderingServer.RenderingInfo.TotalDrawCallsInFrame)>0,"Bildausschnitt "+view.Item1);
        }
        Must(World.SkyChanges>=changes+5&&World.ReflectedSky,"Umgebungslicht folgt dem Himmel");
        int paused=World.SkyChanges;
        World.Display(V,0,true);
        Must(World.SkyChanges==paused,"Unveränderte Himmelsreflexion in Pause");
        Must(dawn>.03f&&noon<.01f&&dusk>.89f,$"Dunst {dawn} {noon} {dusk}");
        GD.Print("OK BODENDUNST · feuchter Morgen, klarer Mittag und Nebel am Teich");
        Must(World.Mirrors.Changes==stamps,"Kamera darf die Spiegelkarte nicht neu aufbauen");
        Graphics.Select((int)VisualSettings.Key.Reflections,1);
        World.ApplyVisuals(Graphics);
        Must(!World.Mirrors.Active&&World.Mirrors.Leaves.Count==0,"Spiegelkarte und Kronen bei mittlerer Qualität freigeben");
        Graphics.Select((int)VisualSettings.Key.Reflections,2);
        World.ApplyVisuals(Graphics);
        Must(World.Mirrors.Changes==stamps+1&&World.Mirrors.TopAt(WorldView.Locate(hut))==roof&&
            World.Mirrors.Leaves.Count>0&&World.Mirrors.Leaves.All(t=>t.IsFinite()&&t.W>0),
            "Spiegelkarte nach Profilwechsel erneuern");
        Graphics.Select((int)VisualSettings.Key.Reflections,reflections);
        World.ApplyVisuals(Graphics);
        var windows=World.FindChildren("Fensterschein","Light3D",true,false);
        bool gl=RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility";
        Must(windows.Count>0&&windows.All(node=>gl?node is OmniLight3D:node is SpotLight3D),"Lichttyp am Fenster");
        World.Focus(WorldView.Locate(V.Market),24);
        V.F.Minutes=22*60+6;V.F.Weather="sun";World.Camera(V,0,true);
        World.Display(V,.1f,false);yield return 0;
        Must(World.ThresholdLit(0)==(Graphics[VisualSettings.Key.Lighting]>0),"Fensterschein am Abend");
        V.F.Minutes=12*60;
        World.Display(V,.1f,false);yield return 0;
        Must(windows.All(node=>!((Light3D)node).Visible),"Fensterlicht am Mittag aus");
        GD.Print("OK FENSTERSCHEIN · Dorf bei Nacht, Lichttyp und Ausschalten am Tag");
        GD.Print("OK SPIEGELPROFIL · Mittel ohne Geländekopie, Hoch mit lokaler Karte, Rückkehr mit unveränderter Dachhöhe");
        GD.Print($"OK SPIEGELBILD · Hütte bis {roof:F2} m in Glas und Wasser, dieselbe Karte in sechs Ansichten");
        GD.Print("OK HIMMELSLICHT · Sonnenstand, Wetter, Spiegelung und pausierte Strahlungskarte");
        GD.Print("OK SOMMERLICHT · Schaugarten, sechs Kameras, Morgen bis Abend, Sonne, Regen, Wolken, Dunst und Schnee");
    }
}

public partial class WorldView
{
    internal int Droop(Site bed)=>signals.Wilt(bed);
    internal int SoilBand(int id)=>topsoils[id].level;
    internal MeshInstance3D GlassDoor(int id)=>panes[id].Door;
    internal Mesh CropLayer(int id)=>specimens[id].Mesh.Mesh;
    internal bool BedLayersAt(int id,float y)=>Mathf.IsEqualApprox(topsoils[id].node.GlobalPosition.Y,y)&&
        Mathf.IsEqualApprox(specimens[id].Mesh.ToGlobal(Vector3.Up*.098f).Y,y+.098f);
}
