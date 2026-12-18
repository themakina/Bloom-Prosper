using Godot;
namespace Tal;

public partial class Main
{
    // Isolated renderer smoke test. Never read back a viewport or write media.
    IEnumerable<int> DetailChecks()
    {
        Must(Testing&&profiling&&DisplayServer.GetName()!="headless","Aktive Grafik erforderlich");
        LoadWorld(Valley.Create(263));
        SpecimenChecks();
        var tree=OrchardTree.Model(3,3,6,2,false,null,5);
        tree.Position=new(1.93f,0,-1.6f);
        World.AddChild(tree);
        foreach(var (key,n) in new[]{("berry",-1),("tomato",1)}){
            var model=Crops.Model(key,4,false,false,0);
            model.Position=new(n*1.13f,0,.38f);
            World.AddChild(model);
            Crops.Dress(model.GetNode<MeshInstance3D>("Kultur"),n>0?LeafState.Individuals:LeafState.Healthy);
        }
        foreach(var (hour,weather) in new[]{(6.2f,"sun"),(14f,"rain"),(17f,"snow")}){
            V.F.Weather=weather;V.F.Minutes=hour*60;
            World.Focus(new(0,.98f,-.29f),6.8f);World.Yaw=.18f;World.Pitch=.32f;
            World.Camera(V,0,true);
            for(int i=0;i<4;i++){World.Display(V,.27f,false);yield return 0;}
        }
        Must(RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame)>0,"Leerer Grafiklauf");
        foreach(var step in GardenViews())yield return step;
        GD.Print($"OK DETAILANSICHT · {RenderingServer.GetCurrentRenderingMethod()} · {RenderingServer.GetVideoAdapterName()} · Sonne, Regen, Schnee, Früchte und Laub");
    }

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
    static readonly string[] Skins=Haven.Library.Where(e=>e.Type=="Textur").Select(e=>e.Id).ToArray();

    // Golden light belongs to bright mornings and late afternoons. The highest
    // sun of the day, dusk, a low winter arc, rain and snow stay neutral.
    IEnumerable<int> GoldenLightChecks()
    {
        int count=0;
        foreach(int length in new[]{1,7,14,28,365})
        for(int q=0;q<4;q++){
            float peak=SolarCycle.At(q,1,length,12.05f).Height,early=0,late=0;
            for(int minute=0;minute<1440;minute+=3){
                var sun=SolarCycle.At(q,1,length,minute/60f);
                float share=sun.Golden(peak,.06f,0);
                Must(share is >=0 and <=1&&(share==0||sun.Height>.2599f&&sun.Height<.901f*peak)
                    &&sun.Golden(peak,.7f,0)==0&&sun.Golden(peak,.06f,1)==0,"Goldanteil im Tageslauf");
                if(minute<723)early=Math.Max(early,share);else late=Math.Max(late,share);
                count++;
            }
            Must(SolarCycle.At(q,1,length,12.05f).Golden(peak,.06f,0)==0,"Neutraler Tageshöchststand");
            if(length>1)Must(q switch{1=>early>.99f&&late>.99f,3=>early==0&&late==0,
                _=>early is >.5f and <.85f&&late is >.5f and <.85f},$"Goldanteil nach Jahreszeit {length} {q} {early} {late}");
        }
        // The scene hands the same share to the lens as the weather changes.
        LoadWorld(Example());World.MorningView(V);
        var seen=new List<float>();
        foreach(var (hour,sky) in new[]{(7.63f,"sun"),(12.05f,"sun"),(17.5f,"sun"),(20.5f,"sun"),(7.63f,"rain")}){
            V.F.Minutes=hour*60;V.F.Weather=sky;
            for(int i=0;i<4;i++){World.Display(V,.84f,false);yield return 0;}
            seen.Add(World.GoldenLight);
        }
        Must(seen[0]>.99f&&seen[1]==0&&seen[2] is >.2f and <.7f&&seen[3]==0&&seen[4]==0,"Goldlicht im Schaugarten "+string.Join(" ",seen));
        GD.Print($"OK GOLDLICHT · {count} Zeiten, vier Jahreszeiten, Schaugarten am Morgen und späten Nachmittag golden, Tageshöchststand, Dämmerung, Winter, Regen und Schnee neutral");
    }

    // Godot 4.8 keeps the alpha-test coverage of every mip level on import.
    // Red still holds the plain chain of each photographed mask, alpha the
    // compensated chain that the meadow and fern shaders test.
    void MaskCoverageChecks()
    {
        var de=System.Globalization.CultureInfo.GetCultureInfo("de-DE");
        string Percent(float share)=>(share*100).ToString("0.0",de)+" %";
        List<string> masks=[];
        foreach(var (path,threshold,name) in new[]{("res://Surfaces/grass_bermuda_01_alpha_1k.jpg",.44f,"Gras"),
            ("res://Haven/fern_02/textures/fern_02_alpha_1k.jpg",.47f,"Farn")}){
            using var image=GD.Load<Texture2D>(path).GetImage();
            Must(image.HasMipmaps()&&image.GetWidth()==1024&&image.DetectAlpha()!=Image.AlphaMode.None,"Maske ohne Alphakanal "+path);
            image.Decompress();
            image.Convert(Image.Format.Rgba8);
            var data=image.GetData();
            float full=TestCoverage(data,0,1024,3,threshold);
            Must(full>.03f&&Math.Abs(full-TestCoverage(data,0,1024,0,threshold))<.005f,"Maske nicht im Alphakanal "+path);
            float kept=0,plain=0;
            for(int level=1;level<=6;level++){
                int offset=(int)image.GetMipmapOffset(level),size=1024>>level;
                kept=TestCoverage(data,offset,size,3,threshold);
                plain=TestCoverage(data,offset,size,0,threshold);
                Must(kept>full*.8f&&kept<full*1.2f,$"Deckung {name} in Stufe {level} · {Percent(kept)} statt {Percent(full)}");
            }
            masks.Add($"{name} {Percent(full)} → {Percent(kept)}, ohne Ausgleich {Percent(plain)}");
        }
        GD.Print("OK ALPHAABDECKUNG · Gras- und Farnmaske decken in Mip-Stufe 6 wie in voller Größe · "+string.Join(" · ",masks));
    }

    // Share of a mask that passes the alpha test when sampled bilinearly like
    // the GPU: four by four points between each pair of texel rows and columns.
    static float TestCoverage(byte[] rgba,int offset,int size,int channel,float threshold)
    {
        float limit=threshold*255;
        long hits=0;
        for(int y=0;y+1<size;y++)for(int x=0;x+1<size;x++){
            int i=offset+4*(y*size+x)+channel,below=i+4*size;
            float a00=rgba[i],a10=rgba[i+4],a01=rgba[below],a11=rgba[below+4];
            for(int sy=0;sy<4;sy++){
                float fy=(sy+.5f)/4,left=a00+(a01-a00)*fy,right=a10+(a11-a10)*fy;
                for(int sx=0;sx<4;sx++)
                    if(left+(right-left)*(sx+.5f)/4>limit)hits++;
            }
        }
        return hits/(16f*(size-1)*(size-1));
    }

    void FlagstoneChecks()
    {
        var path=new Site(1,"path",new(0,0),0,0){Pavers=true};
        var surfaces=new HashSet<Mesh>();
        Material? shared=null;
        int min=int.MaxValue,max=0;
        for(int variant=0;variant<4;variant++){
            var site=path with{At=new Cell(0,variant)};
            // All neighbours, including an isolated end, T-junctions and
            // diagonal bridges. The base still owns the common boundary.
            for(int mask=0;mask<256;mask++){
                var lane=(MeshInstance3D)Lanes.Model(site,mask);
                try{
                    var mesh=lane.Mesh;
                    shared??=lane.MaterialOverride;
                    Must(shared==lane.MaterialOverride&&mesh.GetSurfaceCount()==1,"Geteilte Steinoberfläche");
                    if(mask==15)surfaces.Add(mesh);
                    using var data=mesh.SurfaceGetArrays(0);
                    var p=data[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                    var uv=data[(int)Mesh.ArrayType.TexUV].AsVector2Array();
                    var ids=data[(int)Mesh.ArrayType.Index].AsInt32Array();
                    int count=0;float low=1,high=0;
                    for(int i=0;i<p.Length;i++){
                        if(uv[i].Y<.99f)continue;
                        var v=p[i];count++;
                        Must(Math.Abs(v.X)<.5f&&Math.Abs(v.Z)<.5f&&v.Y is >=.079f and <=.0841f,
                            "Platte überdeckt den nächsten Meter");
                        low=Math.Min(low,v.Y);high=Math.Max(high,v.Y);
                    }
                    Must(count>=36&&count%9==0&&high>low,"Platten und Mulden");
                    for(int i=0;i<ids.Length;i+=3){
                        int a=ids[i],b=ids[i+1],c=ids[i+2];
                        if(uv[a].Y<.99f||uv[b].Y<.99f||uv[c].Y<.99f)continue;
                        Must((p[b]-p[a]).Cross(p[c]-p[a]).Y<0,"Oberseite der Platte");
                    }
                    min=Math.Min(min,ids.Length/3);max=Math.Max(max,ids.Length/3);
                }finally{lane.Free();}
            }
        }
        var again=(MeshInstance3D)Lanes.Model(path with{Id=9},15);
        var publicLane=(MeshInstance3D)Lanes.Model(path with{Owner=1},15);
        try{
            Must(surfaces.Count==4&&surfaces.Contains(again.Mesh)&&!surfaces.Contains(publicLane.Mesh)&&
                publicLane.MaterialOverride.ResourceName=="Dorfpflaster","Vier Muster, fester Ort und eigener Dorfbelag");
            Must(shared is ShaderMaterial finish&&finish.GetShaderParameter("paving").AsBool()&&
                finish.GetShaderParameter("flags_colour").As<Texture2D>()==SurfaceSet.Load("mixed_stone_tiles").Colour&&
                finish.GetShaderParameter("microclimate").As<Texture2D>()!=null,"Stein und Mikroklima");
        }finally{again.Free();publicLane.Free();}
        GD.Print($"OK HOFPLATTEN · 4 Muster × 256 Anschlüsse, {min} bis {max} Dreiecke pro Meter, eine Oberfläche, getrenntes Dorfpflaster");
    }

    void SurfaceChecks()
    {
        FlagstoneChecks();
        foreach(string kind in new[]{"hut","house","glass","inn","coop"}){
            var building=(MeshInstance3D)Architecture.Model(kind);
            try{
                var mesh=building.Mesh;
                int roof=0,panes=0,metal=0,runs=0;
                for(int i=0;i<mesh.GetSurfaceCount();i++){
                    var material=mesh.SurfaceGetMaterial(i);
                    if(material.ResourceName=="mud_forest"&&material is ShaderMaterial loam&&
                       loam.GetShaderParameter("poultry").AsBool()&&loam.GetShaderParameter("layer_relief").As<Texture2D>()!=null)runs++;
                    if(material.ResourceName=="Beschläge und Zink"){metal++;continue;}
                    bool clay=material.ResourceName==(kind is "hut" or "coop"?"roof_slates_02":"clay_roof_tiles_02");
                    if(!clay&&material.ResourceName is not ("Klarglas" or "Fenster"))continue;
                    using var arrays=mesh.SurfaceGetArrays(i);
                    var vertices=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                    var frames=arrays[(int)Mesh.ArrayType.Tangent].AsFloat32Array();
                    Must(frames.Length==4*vertices.Length&&frames.All(float.IsFinite),"Tangenten "+kind);
                    if(kind=="glass"&&material.ResourceName=="Klarglas"){
                        Must(vertices.Length>=4*(32+20+30)+3*4&&material is ShaderMaterial sheet&&
                            sheet.GetShaderParameter("neighbours").As<Texture2D>()!=null,"Einzelglas im Rahmen");
                    }
                    if(clay)roof=vertices.Length;
                    else panes++;
                }
                Must(runs==(kind=="coop"?1:0)&&panes>0&&metal==1&&(kind is "house" or "glass"||roof>=3000),
                    $"Bauteile {kind} · {panes} Glas · {metal} Metall · {roof} Dachpunkte");
            }finally{building.Free();}
        }
        GD.Print("OK DACHHAUT · Hütte, Haus, Glas, Hühnerstall und Gasthaus mit Fenstern, Beschlägen und Dachdeckung");
        int pieces=0;
        foreach(var prop in Enum.GetValues<Haven.Prop>()){
            var set=Haven.Model(prop);
            Must(set==Haven.Model(prop)&&set.Bounds.Size.Y>.18f&&set.Bounds.Size.Y<1.12f,"Maßstab und Instanzen "+prop);
            foreach(var part in set.Parts){
                var mesh=part.Mesh;
                Must(mesh.SurfaceGetMaterial(0) is ShaderMaterial finish&&finish.ResourceName==Haven.ModelName(prop)
                    &&finish.GetShaderParameter("diff").As<Texture2D>().GetWidth()==1024
                    &&finish.GetShaderParameter("nor_gl").As<Texture2D>().GetHeight()==1024
                    &&finish.GetShaderParameter("arm").As<Texture2D>()!=null,"Drei Objektkarten "+prop);
                pieces++;
            }
        }
        Must(World.Ferns>0&&Haven.Model(Haven.Prop.Fern).Parts.Length==4,"Farnsaum im Tal");
        GD.Print($"OK PH-MODELLE · sieben Modelle, {pieces} Teile, Maßstab, drei Karten pro Modell, {World.Ferns} Farne");
        HashSet<string> files=[];
        foreach(string name in Skins){
            var set=SurfaceSet.Load(name);
            Must(ReferenceEquals(set,SurfaceSet.Load(name)),"Doppelte Oberfläche "+name);
            foreach(var texture in new[]{set.Colour,set.Roughness,set.Normal,set.Occlusion,set.Height}){
                if(texture==null)continue;
                int size=texture.ResourcePath.EndsWith("_2k.jpg")?2048:1024;
                // The uncropped Poly Haven jersey has a 1024 × 1025 repeat.
                int height=name=="cotton_jersey"?1025:size;
                Must(texture.GetWidth()==size&&texture.GetHeight()==height&&files.Add(texture.ResourcePath),
                    $"Karte fehlt, doppelt oder falsches Maß {texture.ResourcePath} · {texture.GetWidth()} × {texture.GetHeight()}");
            }
        }
        foreach(string path in Crops.NearSoil){
            var texture=GD.Load<Texture2D>(path);
            int size=path.EndsWith("_4k.jpg")?4096:2048;
            Must(texture.GetWidth()==size&&texture.GetHeight()==size&&files.Add(path),"Feine Bodenkarte "+path);
        }
        var mask=GD.Load<Texture2D>("res://Surfaces/grass_bermuda_01_alpha_1k.jpg");
        Must(mask.GetWidth()==1024&&mask.GetHeight()==1024&&files.Add(mask.ResourcePath),"Wiesenmaske");
        MaskCoverageChecks();
        foreach(var entry in Haven.Library){
            Must(Haven.Select(entry.Type,entry.Medium,entry.Use,entry.Setting)==entry,"Materialregel "+entry.Id);
            if(entry.Type!="Textur")continue;
            foreach(var channel in entry.Maps){
                string path=$"res://Surfaces/{entry.Id}_{channel}.jpg";
                if(files.Contains(path))continue;
                int size=int.Parse(channel[^2].ToString())*1024;
                var image=GD.Load<Texture2D>(path);
                Must(image.GetWidth()==size&&image.GetHeight()==size&&files.Add(path),"Zusatzkarte "+path);
            }
        }
        Must(Haven.Get("Holz","Fenster","bewittert")!=Haven.Get("Holz","Fenster")
            &&Haven.Get("Stein","Boden","Halle")!=Haven.Get("Stein","Boden","Dorf")
            &&Haven.Get("Metall","Regal")==Haven.Get("Metall"),"Witterung, Standort und Rückfall");
        GD.Print("OK MATERIALKATALOG · 30 Textursätze, sieben Modelle, drei Himmelskarten und kontextabhängige Auswahl");
        Must(files.Count==124&&files.Count(x=>x.EndsWith("_2k.jpg"))==32&&
            files.Count(x=>x.EndsWith("_4k.jpg"))==1,"Nahmaterialien und Fugen");
        var plot=new Site(1,"bed",new(0,0),0,0);
        var sidePlot=new Site(2,"bed",new(2,0),0,0);
        var garden=sidePlot.Cells().ToDictionary(c=>c,c=>sidePlot);
        int exposed=Architecture.BedEdges(plot,garden);
        Must(exposed==243&&Architecture.BedEdges(plot with {Dir=1},garden)==207,
            "Benachbarte Beete ohne Querbrett");
        Must(Architecture.BedEdges(plot with{Raised=true},garden)==255,"Rahmen zwischen zwei Beetarten");
        garden.Remove(new(2,1));
        Must(Architecture.BedEdges(plot,garden)==247,"Versetzte Beete");
        var clean=Crops.Model("",0,false,false,0);
        Architecture.EdgeBoards(clean,255,1,false);
        var dimensions=clean.GetNode<MeshInstance3D>("Beetrand").GetAabb();
        Must(dimensions.Position.X>=-1.0001f&&dimensions.End.X<=1.0001f&&dimensions.Position.Z>=-1.0001f&&
            dimensions.End.Z<=1.0001f&&dimensions.Size.Y is >.17f and <.26f,"Niedrige Einfassung unter Glas");
        var rough=Crops.Model("",0,false,true,0);
        Architecture.EdgeBoards(rough,0,1,true);
        Must(!rough.HasNode("Beetrand"),"Innenbeet ohne Bretter");
        foreach(int edgeMask in new[]{255,exposed,247,207}){
            var frame=new Node3D();
            try{
                Architecture.EdgeBoards(frame,edgeMask,1,true);
                var boards=frame.GetNode<MeshInstance3D>("Beetrand");
                var bounds=boards.GetAabb();
                Must(bounds.Position.X>=-1.0001f&&bounds.End.X<=1.0001f&&bounds.Position.Z>=-1.0001f&&
                    bounds.End.Z<=1.0001f&&bounds.Position.Y+Architecture.FieldLift<0&&
                    bounds.End.Y+Architecture.FieldLift is >.39f and <.47f,"Hochbeet vom Boden bis zum Pfosten "+edgeMask);
                // Check the lower planks, not just the adjacency flags or the upper lip.
                var faces=boards.Mesh.GetFaces();
                for(int side=0;side<4;side++)for(int half=0;half<2;half++){
                    var probe=new Vector3(half-.5f,-.16f,1.1f).Rotated(Vector3.Up,side*Mathf.Pi*.5f);
                    var end=new Vector3(probe.X*.75f,probe.Y,probe.Z*.75f);
                    bool found=false;
                    for(int i=0;i<faces.Length&&!found;i+=3)
                        found=Geometry3D.SegmentIntersectsTriangle(probe,end,faces[i],faces[i+1],faces[i+2]).VariantType!=Variant.Type.Nil;
                    Must(found==((edgeMask&(1<<(side*2+half)))!=0),"Unteres Brett und Nachbar "+edgeMask);
                }
            }finally{frame.Free();}
        }
        GD.Print("OK BEETRAND · Hochbeet mit offenen Innenkanten, Versatz, Drehung und niedriger Einfassung unter Glas");
        Must(clean.GetNode<MeshInstance3D>("Krume").Mesh==rough.GetNode<MeshInstance3D>("Krume").Mesh
            &&rough.HasNode("Beikraut")&&!clean.HasNode("Beikraut"),"Jäten ohne Neuaufbau der Erde");
        rough.Free();clean.Free();
        var field=Crops.Topcoat(8);
        Must(field.NormalEnabled&&field.NormalTexture!=null&&field.RoughnessTexture!=null,"Krume ohne Relief");
        var top=Crops.Model("tomato",3,false,false,2);
        using var soil=top.GetNode<MeshInstance3D>("Krume").Mesh.SurfaceGetArrays(0);
        var colours=soil[(int)Mesh.ArrayType.Color].AsColorArray();
        Must(colours.Count(c=>c.A<.32f)>200&&colours.Count(c=>c.A>=.32f&&c.A<.64f)>100,
            "Minerale und Spreu im Beet");
        top.Free();
        for(int i=0;i<=100;i++){
            var mat=Crops.FieldSkin(i);
            var data=mat.GetShaderParameter("moisture").AsVector3();
            Must(mat==Crops.FieldSkin(i)&&Math.Abs(data.X*100-i)<.0001f&&
                data.Y==Crops.SoilMoisture(i).Roughness&&mat.GetShaderParameter("soil_colour").As<Texture2D>()==Crops.Loam.Colour,
                "Feuchtestufe der Beeterde "+i);
        }
        var ground=Crops.FieldSkin(76);
        Must(ground.GetShaderParameter("organic_normal").As<Texture2D>()==SurfaceSet.Load("brown_mud_leaves_01").Normal&&
            ground.GetShaderParameter("soil_relief").As<Texture2D>()==Crops.Loam.Height&&
            ground.GetShaderParameter("soil_occlusion").As<Texture2D>()==SurfaceSet.Load("farm_soil").Occlusion&&
            ground.GetShaderParameter("living_soil").As<ImageTexture>()==WindField.Soil(),"Bodenrelief und Humus");
        using(var veins=Venation.Atlas().GetImage()){
            Must(veins.HasMipmaps()&&veins.GetSize()==new Vector2I(512,1024)&&ReferenceEquals(Venation.Atlas(),Venation.Atlas()),"Blattrelief");
            for(int i=0;i<4;i++){
                int x=(i%2)*256,y=(i/2)*512;
                Must(Enumerable.Range(124,8).Max(u=>veins.GetPixel(x+u,y+126).R)>.71f,"Mittelrippe");
                int network=0;
                for(int u=24;u<106;u++)for(int v=96;v<425;v++)
                    if(veins.GetPixel(x+u,y+v).R>.38f)network++;
                Must(network>500,"Fehlende Seitenadern "+i);
            }
        }
        var canopy=Crops.Model("lettuce",4,false,false,1,0);
        try{
            var mesh=canopy.GetNode<MeshInstance3D>("Kultur").Mesh;
            using var parts=mesh.SurfaceGetArrays(0);
            var optical=parts[(int)Mesh.ArrayType.Custom2].AsByteArray();
            var leaves=Enumerable.Range(0,optical.Length/4).Where(i=>optical[i*4]>0).ToArray();
            Must(leaves.Length>100&&leaves.All(i=>optical[i*4] is 1 or 2)&&
                leaves.Any(i=>optical[i*4+1]>130)&&leaves.Any(i=>optical[i*4+1]<12),"Blattdruck und Himmelslicht");
            var shader=(ShaderMaterial)mesh.SurfaceGetMaterial(0);
            Must(shader.GetShaderParameter("broad_colour").As<Texture2D>()==SurfaceSet.Load("weed_plant_02").Colour&&
                shader.GetShaderParameter("toothed_normal").As<Texture2D>()==SurfaceSet.Load("nettle_plant").Normal,
                "Farb- und Reliefkarten am Blatt");
        }finally{canopy.Free();}
        GD.Print("OK BLATTLICHT · 2K Blattfotos auf gebogenen Flächen, freie und verdeckte Blattseiten");
        GD.Print("OK BLATTADERN · vier verzweigte Blattreliefs mit Mittelrippe, Seitenadern und Mipmaps");
        GD.Print("OK ACKERKRUME · 101 Feuchtestufen, Furchen, Steine und Spreu");
        GD.Print($"OK OBERFLÄCHEN · {Skins.Length} Sätze · {files.Count} eindeutige 1K/2K/4K-Texturen mit Farbe, Normalen und Rauheit");
    }

    void CropVariantChecks()
    {
        foreach(uint seed in new uint[]{0,263,uint.MaxValue})
        for(int x=-5;x<=4;x++)for(int z=-5;z<=4;z++){
            int forms=0;
            for(int i=0;i<2;i++)for(int j=0;j<2;j++)
                forms|=1<<Crops.Variant(seed,new(x+i*2,z+j*2));
            Must(forms==15,"Wiederholung im Beetquadrat");
        }
        int samples=0;
        foreach(string key in CropsList){
            var shapes=new HashSet<Vector3>();
            for(int v=0;v<4;v++){
                var bed=Crops.Model(key,4,false,false,v,-2);
                var copy=Crops.Model(key,4,true,true,v,-2);
                try{
                    var mesh=bed.GetNode<MeshInstance3D>("Kultur").Mesh;
                    Must(shapes.Add(mesh.GetAabb().Size),"Doppelte Wuchsform "+key+" "+v);
                    Must(mesh==copy.GetNode<MeshInstance3D>("Kultur").Mesh,
                        "Feuchte oder Beikraut ändert die Modellvariante "+key+" "+v);
                    if(key is "tomato" or "berry" or "pea" or "bean")FoliageChecks(key,v,mesh);
                    if(key is "tomato" or "lettuce" or "pumpkin" or "pea" or "bean" or "carrot" or "radish" or "berry")PivotChecks(key,v);
                    if(key=="tomato"){
                        var trained=Crops.Model(key,4,false,false,v,-2,true);
                        try{
                            var shelter=trained.GetNode<MeshInstance3D>("Kultur").Mesh;
                            Must(shelter!=mesh,"Getrennter Cache der Stabtomaten unter Glas");
                            using var surface=shelter.SurfaceGetArrays(0);
                            var points=surface[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                            foreach(var pt in points){
                                float top=Architecture.GlassEave+Architecture.GlassRise*(1-2*Math.Abs(pt.Z)/Architecture.GlassDepth);
                                Must(pt.Y+.28f<top-.035f,"Abstand zum Glasdach");
                            }
                            Crops.CheckSockets(key,v,3,true);Crops.CheckSockets(key,v,4,true);
                        }finally{trained.Free();}
                    }
                    if(key is "berry" or "tomato"){
                        Crops.CheckSockets(key,v,3);
                        Crops.CheckSockets(key,v,4);
                    }
                    samples++;
                }finally{copy.Free();bed.Free();}
            }
        }
        Crops.CheckOrgans();
        Crops.CoverageChecks();
        GD.Print("OK BLATTFALTEN · Kopfsalat und Kürbis, Blattrelief beider Wuchsstufen und gerippte Frucht");
        GD.Print("OK STABTOMATE · Dachabstand, Fruchtstiele unter Glas, unverrückte Stützen, Jutebindung und freie Rispen");
        GD.Print("OK FRUCHTSTIELE · Kelch, Frucht und Stiel von Tomate und Erdbeere in 16 Nah- und Fernpaaren");
        GD.Print("OK WURZELGEMÜSE · Möhrenfiedern, Radieschenrosetten und Bodenschluss in vier Varianten");
        GD.Print("OK FRUCHTAUFLAGE · Kürbisse in vier Beetformen und je 13 Winkeln an der Furche");
        GD.Print("OK WURZELPUNKTE · acht Kulturen, 32 Beetvarianten, feste Drehpunkte je Pflanze, bewegliche Blattstiele und Hülsen mit Kelchanschluss");
        GD.Print($"OK BEETVARIANTEN · {samples} Einzelpflanzen, vier Formen je Kultur, 300 Beetquadrate, geteilte Modelle");
        GD.Print("OK FRUCHTTRIEBE · Tomate und Erdbeere, gleiche Blattstellung vor der Blüte, im Fruchtansatz und bei Reife");
    }

    void PivotChecks(string key,int variant){
        var points=new Dictionary<int,Vector2>();
        Vector3[]? canes=null;
        foreach(int stage in new[]{2,4}){
            var field=Crops.Model(key,stage,false,false,variant,0);
            try{
                var mesh=field.GetNode<MeshInstance3D>("Kultur").Mesh;
                using var a=mesh.SurfaceGetArrays(0);
                var vertices=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var colours=a[(int)Mesh.ArrayType.Color].AsColorArray();
                var tags=a[(int)Mesh.ArrayType.TexUV2].AsVector2Array();
                var halves=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,Half>(
                    a[(int)Mesh.ArrayType.Custom0].AsByteArray().AsSpan());
                Must(halves.Length==vertices.Length*2,"Drehpunkte "+key);
                if(key is "tomato" or "lettuce" or "pumpkin" or "carrot" or "radish" or "berry"){
                    var joints=a[(int)Mesh.ArrayType.Custom1].AsByteArray();
                    Must(joints.Length==vertices.Length*4,"Blattgelenke "+key);
                    int branches=0,anchored=0;
                    var supported=new HashSet<int>();
                    float drop=0;
                    for(int i=0;i<vertices.Length;i++){
                        if(joints[i*4+2]==0)continue;
                        if(joints[i*4+2]>=240){
                            Must(key=="pumpkin"&&joints[i*4+2]==240+variant,"Fruchtauflage im falschen Beet");
                            if(tags[i].X!=2||!supported.Add(Mathf.RoundToInt(colours[i].A*255)))continue;
                            Vector2 pivot=new((float)halves[i*2],(float)halves[i*2+1]);
                            var actual=new Vector2(vertices[i].X,vertices[i].Z)-pivot;
                            var approx=new Vector2(joints[4*i]-128,joints[4*i+1]-128)/160;
                            for(int n=-6;n<=6;n++){
                                var planted=pivot+actual.Rotated(n*.12f);
                                var b=pivot+approx.Rotated(n*.12f);
                                float bottom=vertices[i].Y-joints[4*i+3]*.001f+.062f;
                                float y=bottom+Math.Max(0,Crops.Topsoil(b.X,b.Y,variant))-.008f;
                                float gap=y-Math.Max(0,Crops.Topsoil(planted.X,planted.Y,variant));
                                Must(gap is <.007f and >-.025f,"Kürbis über der Furche "+gap);
                            }
                            continue;
                        }
                        float length=(joints[4*i]-128)/160f;
                        float rise=(joints[4*i+1]-128)/160f;
                        float bend=joints[4*i+2]/510f;
                        float movement=length*MathF.Sin(bend)+rise*(1-MathF.Cos(bend));
                        Must(bend<.4f&&MathF.Abs(length)<.79f&&MathF.Abs(rise)<.79f&&
                            MathF.Round(tags[i].X) is not (2 or 5),"Hebel und Fruchtstiel "+key);
                        if(MathF.Abs(length)+MathF.Abs(rise)<.03f)anchored++;
                        drop=Math.Max(movement,drop);
                        branches++;
                    }
                    if(key=="pumpkin"&&stage==4)Must(supported.Count==points.Count,"Frucht ohne Auflage");
                    Must(branches>30&&anchored>2&&drop>(key=="lettuce"?.013f:key is "carrot" or "radish" or "berry"?.019f:.041f),
                        $"Bewegung der Blattstiele {key} {stage} {drop}");
                }
                if(key is "carrot" or "radish"){
                    var normal=a[(int)Mesh.ArrayType.Normal].AsVector3Array();
                    var shoots=new HashSet<int>();
                    int crowns=0;
                    for(int i=0;i<vertices.Length;i++){
                        if(tags[i].X==6){
                            if(i==0||tags[i-1].X!=6){
                                var soil=Crops.Topsoil((float)halves[i*2],(float)halves[i*2+1],variant);
                                float bottom=vertices[i].Y,top=bottom;
                                for(int j=i;j<vertices.Length&&tags[j].X==6;j++){
                                    bottom=Math.Min(bottom,vertices[j].Y);top=Math.Max(top,vertices[j].Y);
                                }
                                Must(bottom<soil-.032f&&top>soil+.008f,
                                    $"Wurzelhals {key}/{variant}/{stage} · unten {bottom} oben {top} Grund {soil}");
                                crowns++;
                            }
                            continue;
                        }
                        if(tags[i].X!=(key=="carrot"?7:1))continue;
                        Must(normal[i].IsFinite()&&normal[i].LengthSquared()>.95f,"Blattnormale "+key);
                        shoots.Add(Mathf.RoundToInt(colours[i].A*255));
                    }
                    int expected=Bloom.Planting.For(Valley.Content.Goods[key]).Plants;
                    Must(shoots.Count==expected&&crowns==(stage==4?expected:0),"Rosette und Knolle "+key);
                }
                if(key is "lettuce" or "pumpkin"){
                    var normals=a[(int)Mesh.ArrayType.Normal].AsVector3Array();
                    var uv=a[(int)Mesh.ArrayType.TexUV].AsVector2Array();
                    int folds=0;
                    for(int i=0;i<vertices.Length;i++){
                        if(tags[i].X!=1)continue;
                        Must(normals[i].IsFinite()&&normals[i].LengthSquared()>.95f&&vertices[i].IsFinite(),"Blattwölbung "+key);
                        if(Math.Abs(uv[i].X)>.28f&&Math.Abs(uv[i].X)<.39f)folds++;
                    }
                    Must(folds>50,"Innere Blattfaltung "+key);
                    if(key=="pumpkin"&&stage==4)Must(tags.Count(tag=>tag.X==2)>=540,"Kürbisrippen");
                }
                if(key=="tomato"){
                    var supports=vertices.Where((_,i)=>tags[i].X==8).ToArray();
                    var uv=a[(int)Mesh.ArrayType.TexUV].AsVector2Array();
                    var ties=uv.Where((_,i)=>tags[i].X==9).Select(p=>p.X).ToHashSet();
                    Must(supports.Length>50&&supports.Min(p=>p.Y)<.052f&&supports.Max(p=>p.Y)>1&&
                        ties.SetEquals(new[]{0f,.5f,1f}),"Stabeinlass und Bindung");
                    if(stage==2)canes=supports;
                    else{
                        float lowest=vertices.Where((_,i)=>MathF.Round(tags[i].X)==2).Min(p=>p.Y);
                        Must(canes!.SequenceEqual(supports)&&lowest>.15f,$"Feste Stäbe und freie Rispen {lowest}");
                    }
                }
                int pods=0;
                for(int i=0;i<vertices.Length;i++){
                    int id=Mathf.RoundToInt(colours[i].A*255);
                    Vector2 root=new((float)halves[i*2],(float)halves[i*2+1]);
                    if(stage==2)points.TryAdd(id,root);
                    Must(id>0&&root.IsFinite()&&points[id]==root,"Abgelöster Trieb "+key);
                    if(tags[i].X!=3||i==0||tags[i-1].X==3)continue;
                    Must(vertices[i].DistanceTo(vertices[i-1])<.009f,"Hülsenansatz "+key);
                    pods++;
                }
                if(stage==4&&key is "pea" or "bean")Must(pods>0,"Hülsen fehlen");
            }finally{field.Free();}
        }
        Must(points.Values.Distinct().Count()==points.Count,"Identische Wurzeln "+key);
    }

    void FoliageChecks(string key,int variant,Mesh mature)
    {
        static Vector3[] Leaves(Mesh mesh)
        {
            using var arrays=mesh.SurfaceGetArrays(0);
            var vertices=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var tags=arrays[(int)Mesh.ArrayType.TexUV2].AsVector2Array();
            return vertices.Where((_,i)=>tags[i].X==1).ToArray();
        }
        var crown=Leaves(mature);
        foreach(var (stage,scale) in new[]{(2,.655f),(3,.875f)}){
            var bed=Crops.Model(key,stage,false,false,variant,-2);
            try{
                var shoots=Leaves(bed.GetNode<MeshInstance3D>("Kultur").Mesh);
                Must(shoots.Length>0&&shoots.Length==crown.Length,"Blattverlust "+key);
                // Compare positions relative to the first leaf, independent of soil height.
                for(int i=1;i<shoots.Length;i++)
                    Must((shoots[i]-shoots[0]).DistanceTo((crown[i]-crown[0])*scale)<.0001f,
                        "Blattsprung "+key+" Stufe "+stage);
            }finally{bed.Free();}
        }
    }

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
                if(stage==4&&key is "berry" or "tomato"){
                    var rel=arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();
                    var sockets=new HashSet<Vector3>();
                    int skin=0,sepals=0;
                    for(int j=0;j<positions.Length;j++){
                        float part=MathF.Round(details[j].X);
                        if(part is not (2 or 5)||Math.Abs(details[j].X-part)<.0001f)continue;
                        var anchor=positions[j]-new Vector3(rel[j].X,details[j].X-part,rel[j].Y);
                        if(part==5)sepals++;else skin++;
                        sockets.Add(anchor.Snapped(Vector3.One*.002f));
                    }
                    Must(sepals>32&&skin>96&&sockets.Count>=4&&sockets.Count<=128,"Kelch und Fruchtanschluss "+key+" "+sockets.Count);
                }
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
        var site=valley.By(t.Id)!;
        var field=new PlantSignals();
        field.Start();field.Sample(valley,t,site);field.Finish();field.Animate(0);
        Must(field.Wilt(site)==255,"Keine sichtbare Welke");
        t.Water=true;
        field.Start();field.Sample(valley,t,site);field.Finish();field.Animate(.35f);
        Must(field.Wilt(site) is >0 and <255,"Blätter springen nach dem Gießen");
        for(int i=1;i<36;i++)field.Animate(.35f+i*.1f);
        Must(field.Wilt(site)==0,"Haltung bleibt trotz Wasser unverändert");
        var summer=OrchardTree.Model(2,3,0,1,false,null,10);
        var winter=OrchardTree.Model(2,3,0,3,false,null,10);
        var cut=OrchardTree.Model(2,3,0,1,false,null,10,0);
        var spring=OrchardTree.Model(2,2,0,0,false,null);
        var autumn=OrchardTree.Model(2,3,4,2,false,null,10);
        MeshInstance3D Wood(Node3D tree)=>tree.GetNode<MeshInstance3D>("Äste");
        Must(!winter.HasNode("Laub")&&summer.HasNode("Laub")&&spring.HasNode("Blüte"),"Jahreszeit am Baum");
        Must(cut.HasNode("Schnittstellen")&&Wood(cut).Scale.Y<Wood(summer).Scale.Y,"Schnittkrone");
        using var foliage=summer.GetNode<MeshInstance3D>("Laub").Mesh.SurfaceGetArrays(0);
        var blade=foliage[(int)Mesh.ArrayType.Color].AsColorArray();
        var normals=foliage[(int)Mesh.ArrayType.Normal].AsVector3Array();
        int anchors=blade.Count(c=>c.A<.001f);
        Must(anchors>1500&&anchors==blade.Count(c=>c.A>.999f)&&
            normals.All(n=>n.IsFinite()&&n.LengthSquared()>.95f),"Apfelblätter mit verankertem Ansatz");
        GD.Print($"OK LAUBKRONE · {anchors} Blattansätze mit biegsamen Spitzen, Frühjahr bis Winter");
        var apples=autumn.GetNode<MultiMeshInstance3D>("Äpfel").Multimesh;
        Must(apples.InstanceCount==4&&apples.UseCustomData,"Fruchtbehang");
        using var limbs=Wood(autumn).Mesh.SurfaceGetArrays(0);
        var wood=limbs[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        for(int i=0;i<apples.InstanceCount;i++){
            var scale=Wood(autumn).Scale;
            var anchor=OrchardTree.Socket(2,i,scale);
            float distance=wood.Min(v=>(v*scale).DistanceTo(anchor.Origin));
            Must(distance<.026f,$"Apfel {i} hat {distance:F4} m Abstand zum Zweig");
            if(DisplayServer.GetName()!="headless")
                Must(apples.GetInstanceTransform(i).IsEqualApprox(anchor),"Fruchtinstanz versetzt");
        }
        GD.Print("OK FRUCHTANSÄTZE · Erdbeere, Tomate, vier Apfelstiele an den Astspitzen");
        Must(Wood(spring).Mesh==Wood(summer).Mesh&&Wood(spring).MaterialOverride!=Wood(summer).MaterialOverride,"Dickenwachstum");
        foreach(var tree in new[]{summer,winter,cut,spring,autumn})tree.Free();
        GD.Print("OK AUSTRIEB · Wassergabe, graduelle Aufrichtung, Rückschnitt, Dickenzuwachs, Laubfall, Blüte und Fruchtzahl");
        t.Soil.Deficit=true;valley.F.Options.Nutrients=true;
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

public static partial class Crops
{
    internal static void CoverageChecks()
    {
        foreach(string key in Main.CropsList){
            int near=0,far=0,plants=0;
            var spacing=Bloom.Planting.For(Valley.Content.Goods[key]);
            for(int v=0;v<4;v++){
                var shape=new Geometry(v);
                using var mesh=shape.Grow(key,4,spacing.Across,spacing.Rows);
                var sample=shape.Coverage();
                plants+=sample.plants;
                near+=sample.close;far+=sample.far;
            }
            // Minimum coverage over four mature beds. The previous meshes
            // reached 35446/35204, 21999/20532 and 22080/20661 samples.
            var (minNear,minFar)=key switch{
                "lettuce"=>(37500,37000),"tomato"=>(22600,21200),"pumpkin"=>(24600,23200),_=>(1,1)
            };
            if(plants!=4*spacing.Plants||near<minNear||far<minFar||far<near*.5)
                throw new InvalidOperationException($"Beetdeckung {key} {plants}/{near}/{far}");
            GD.Print($"OK BEETDECKUNG · {key} · {plants} Wurzeln · nah {near}/40000 · fern {far}/40000");
        }
    }

    internal static void CheckOrgans()
    {
        var forms=Botany.Library;
        for(int i=0;i<forms.Length;i++){
            var form=forms[i];
            var socket=i<4?Vector3.Zero:i<8?Vector3.Down:form.Points[form.Columns/2].Position;
            if(form.Far.Length>=form.Near.Length||!form.Near.Any(v=>form.Points[v].Position.DistanceTo(socket)<.00001f)
                ||!form.Far.Any(v=>form.Points[v].Position.DistanceTo(socket)<.00001f))
                throw new InvalidOperationException("Blender-Anschluss "+i);
            if(i>=8&&form.Points.Any(v=>MathF.Abs(v.U)>1||v.T<0||v.T>1))
                throw new InvalidOperationException("Blattkoordinaten "+i);
        }
        GD.Print($"OK BOTANIK · {forms.Length} Blender-Formen · zwei Indexstufen mit Fruchtansatz, Auflage und Mittelrippe");
    }
    internal static int CheckSockets(string crop,int variant,int stage,bool trained=false)=>
        new Geometry(variant).CheckSockets(crop,stage,trained);

    sealed partial class Geometry
    {
        // Orthogonal leaf silhouette in four 2 × 2 m plots. Overlapping
        // leaves cover a two-centimetre sample just once in either LOD.
        public (int plants,int close,int far) Coverage(){
            // Chive tubes and lavender blades share the stem channel.
            int tissue=habit switch{"carrot"=>7,"onion" or "garlic" or "chive" or "lavender"=>0,_=>1};
            int Covered(List<int> indices){
                var mask=new bool[10000];
                Vector2 Point(int index)=>new(positions[index].X*50+49.5f,positions[index].Z*50+49.5f);
                for(int i=0;i<indices.Count;i+=3){
                    if(surfaceType[indices[i]].X!=tissue)continue;
                    var a=Point(indices[i]);var b=Point(indices[i+1]);var c=Point(indices[i+2]);
                    var low=a.Min(b).Min(c).Ceil().Max(Vector2.Zero);
                    var high=a.Max(b).Max(c).Floor().Min(Vector2.One*99);
                    for(int z=(int)low.Y;z<=high.Y;z++)for(int x=(int)low.X;x<=high.X;x++){
                        if(!mask[z*100+x]&&Geometry2D.PointIsInsideTriangle(new(x,z),a,b,c))mask[z*100+x]=true;
                    }
                }
                return mask.Count(on=>on);
            }
            return(roots.Count,Covered(near),Covered(distant));
        }

        public int CheckSockets(string crop,int stage,bool trained){
            using var mesh=Grow(crop,stage,2,2,trained);
            // Recover each attachment independently from the uploaded offsets.
            // Skin and sepals must both reach a retained stalk end in either LOD.
            HashSet<Vector3> Count(List<int> indices){
                var stems=new HashSet<Vector3>();
                var skins=new HashSet<Vector3>();
                var caps=new HashSet<Vector3>();
                foreach(int i in indices){
                    float kind=MathF.Round(surfaceType[i].X);
                    if(kind==0){stems.Add(positions[i]);continue;}
                    if(kind is not (2 or 5))continue;
                    var uv=bladeCoordinates[i];
                    var d=new Vector3(uv.X,surfaceType[i].X-kind,uv.Y);
                    var centre=(positions[i]-d).Snapped(Vector3.One*.001f);
                    if(d.LengthSquared()<.012f*.012f)(kind==2?skins:caps).Add(centre);
                }
                foreach(var centre in skins){
                    if(!caps.Any(p=>p.DistanceSquaredTo(centre)<.003f*.003f)||
                        !stems.Any(p=>p.DistanceSquaredTo(centre)<.007f*.007f))
                        throw new InvalidOperationException($"Fruchtstiel {crop}/{variant}/{stage} {centre}");
                }
                return skins;
            }
            var close=Count(near);
            var far=Count(distant);
            if(close.Count<4||close.Any(c=>!far.Any(p=>p.DistanceSquaredTo(c)<.003f*.003f)))
                throw new InvalidOperationException($"Fruchtwechsel {crop}/{variant}/{stage} {close.Count}/{far.Count}");
            return far.Count;
        }
    }
}
