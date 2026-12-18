using Godot;  // ↳ Importiert Godot
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using System.Text.Json;  // ↳ Importiert System.Text.Json
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Keep this probe independent of the plant generator. The same code can
    // measure the preceding meshes in a second, isolated checkout.
    IEnumerable<int> PlantProfiles()  // ↳ Definiert PlantProfiles mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von PlantProfiles
        var land=World.GetChildren().OfType<Landscape>().Single();  // ↳ Initialisiert land mit den eindeutigen Treffer aus World.GetChildren()…
        foreach(int profile in VisualSettings.DisplayOrder){  // ↳ Verarbeitet jedes profile aus VisualSettings.DisplayOrder
            Graphics.Preset(profile);Graphics.Apply(GetViewport(),true);World.ApplyVisuals(Graphics);  // ↳ Ruft Graphics.Preset mit profile auf
            for(int i=0;i<3;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<3
            var elapsed=new double[3];  // ↳ Initialisiert elapsed mit new double[3]
            for(int i=0;i<elapsed.Length;i++){  // ↳ Wiederholt den Schritt, solange i<elapsed.Length
                long begin=Stopwatch.GetTimestamp();  // ↳ Initialisiert begin mit Stopwatch.GetTimestamp()
                yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
                elapsed[i]=Stopwatch.GetElapsedTime(begin).TotalMilliseconds;  // ↳ Setzt elapsed[i] auf Stopwatch.GetElapsedTime(begin)…
            }  // ↳ Ende von Zählschleife
            Array.Sort(elapsed);  // ↳ Ruft Array.Sort mit elapsed auf
            var draws=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);  // ↳ Initialisiert draws mit RenderingServer.GetRenderingInfo…
            var triangles=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);  // ↳ Initialisiert triangles mit RenderingServer.GetRenderingInfo…
            int total=0,framed=0;  // ↳ Legt total, framed vom Typ int an
            foreach(var node in land.GetChildren().OfType<MultiMeshInstance3D>()){  // ↳ Verarbeitet jedes node aus land.GetChildren().OfType<MultiMeshInstanc…
                if(!node.Name.ToString().StartsWith("Wegsaum",StringComparison.Ordinal)||!node.IsVisibleInTree())continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !node.Name.ToString().StartsWith…
                var batch=node.Multimesh;  // ↳ Initialisiert batch mit node.Multimesh
                total+=batch.VisibleInstanceCount;  // ↳ Ergänzt total um batch.VisibleInstanceCount
                for(int n=0;n<batch.VisibleInstanceCount;n++){  // ↳ Wiederholt den Schritt, solange n<batch.VisibleInstanceCount
                    var root=node.ToGlobal(batch.GetInstanceTransform(n).Origin);  // ↳ Initialisiert root mit node.ToGlobal(batch.GetInstanceTransform(n…
                    if(World.Eye.IsPositionInFrustum(root))framed++;  // ↳ Erhöht framed um eins, falls World.Eye.IsPositionInFrustum(root)
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Schleife über land.GetChildren()…
            Must(draws>0&&triangles>0&&(profile==0?total==0:framed>0&&framed<total),"Blüten im Kamerabereich");  // ↳ Prüft „Blüten im Kamerabereich“
            GD.Print($"OK BLÜTENPROFIL · {Graphics.Title} · {framed}/{total} Wurzeln im Kamerabereich · {draws} Zeichenaufrufe · {triangles} Primitive · Median {elapsed[1]:F1} ms");  // ↳ Gibt $"OK BLÜTENPROFIL · {Graphics… aus
        }  // ↳ Ende von Schleife über VisualSettings.DisplayOrder
    }  // ↳ Ende von PlantProfiles

    // Measure the real viewport in memory. Keep only numbers, never a recording
    // or a player save. The reference composition precedes the close-up.
    IEnumerable<int> GardenLightChecks()  // ↳ Definiert GardenLightChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von GardenLightChecks
        Must(DisplayServer.GetName()!="headless"&&Graphics.Profile==5,"Bildausgabe mit Ultra+ erforderlich");  // ↳ Prüft „Bildausgabe mit Ultra+ erforderlich“
        LoadWorld(Example());  // ↳ Ruft LoadWorld mit Example() auf
        World.MorningView(V);  // ↳ Ruft World.MorningView mit V auf
        Must(V.F.Day==74&&(int)V.F.Minutes==458&&V.S.Water.OpenGround==75,"Sommermorgen");  // ↳ Prüft „Sommermorgen“
        for(int i=0;i<16;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<16
        using(var view=GetViewport().GetTexture().GetImage()){  // ↳ Begrenzt die Lebensdauer von var view=GetViewport().GetTexture()…
            int w=view.GetWidth(),h=view.GetHeight();  // ↳ Legt w, h vom Typ int an
            Must(w==836&&h==470,"Messfenster 836 × 470 erforderlich");  // ↳ Prüft „Messfenster 836 × 470 erforderlich“
            var middle=new List<Color>(w*h/4);  // ↳ Initialisiert middle mit ein neues Objekt vom Typ List<Color>
            double light=0;  // ↳ Initialisiert light mit 0
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){  // ↳ Wiederholt den Schritt, solange y<h
                var colour=view.GetPixel(x,y);  // ↳ Initialisiert colour mit view.GetPixel(x,y)
                light+=colour.Luminance;  // ↳ Ergänzt light um colour.Luminance
                if(x>=w/4&&x<w/4+w/2&&y>=h/4&&y<h/4+h/2)middle.Add(colour);  // ↳ Ergänzt colour in middle, falls x>=w/4&&x<w/4+w/2&&y>=h/4&&y<h/4+h/2
            }  // ↳ Ende von Zählschleife
            middle.Sort((a,b)=>a.Luminance.CompareTo(b.Luminance));  // ↳ Ruft middle.Sort auf
            int quarter=middle.Count/4;  // ↳ Initialisiert quarter mit middle.Count/4
            string Band(int start,int count){  // ↳ Definiert die lokale Funktion Band
                var sum=Vector3.Zero;  // ↳ Initialisiert sum mit Vector3.Zero
                for(int n=start;n<start+count;n++)sum+=new Vector3(middle[n].R,middle[n].G,middle[n].B);  // ↳ Wiederholt den Schritt, solange n<start+count
                sum/=count;  // ↳ Teilt sum durch count
                return $"{sum.X:F3}/{sum.Y:F3}/{sum.Z:F3}";  // ↳ Liefert $"{sum.X:F3}/{sum.Y:F3}/{sum.Z:F3}"
            }  // ↳ Ende von Band
            Must(middle[^quarter].Luminance>middle[quarter].Luminance,"Leeres oder einfarbiges Bild");  // ↳ Prüft „Leeres oder einfarbiges Bild“
            GD.Print($"OK GARTENLICHT · {RenderingServer.GetCurrentRenderingMethod()} · {w} × {h} · Luminanz {light*255/(w*h):F2} · RGB {Band(0,quarter)} · {Band(quarter,middle.Count-2*quarter)} · {Band(middle.Count-quarter,quarter)}");  // ↳ Gibt $"OK GARTENLICHT ·… aus
        }  // ↳ Ende von Ressourcenblock

        foreach(var frame in PlantProfiles())yield return frame;  // ↳ Verarbeitet jedes frame aus PlantProfiles()
        if(OS.GetCmdlineUserArgs().Contains("--tal-blueten"))yield break;  // ↳ Beendet die Folge, falls OS.GetCmdlineUserArgs().Contains…
        var lane=V.At(new(-5,-3))!;  // ↳ Initialisiert lane mit V.At(new(-5,-3))!
        Must(lane is {Kind:"path",Owner:0,Pavers:true},"Pflaster zwischen Terrasse und Gemüse");  // ↳ Prüft „Pflaster zwischen Terrasse und Gemüse“
        var centre=WorldView.Locate(lane);  // ↳ Initialisiert centre mit WorldView.Locate(lane)
        World.Focus(centre,4.6f);World.Yaw=.34f;World.Pitch=1.03f;World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
        Color[] Sample(){  // ↳ Definiert die lokale Funktion Sample
            using var image=GetViewport().GetTexture().GetImage();  // ↳ Initialisiert image mit GetViewport().GetTexture().GetImage()
            var scale=new Vector2(image.GetWidth(),image.GetHeight())/GetViewport().GetVisibleRect().Size;  // ↳ Initialisiert scale mit new Vector2(image.GetWidth(),image…
            var points=new List<Color>();  // ↳ Initialisiert points mit ein neues Objekt vom Typ List<Color>
            for(int z=-20;z<=20;z++)for(int x=-5;x<=5;x++){  // ↳ Wiederholt den Schritt, solange z<=20
                var at=World.OnGround(centre+new Vector3(x*.05f,0,z*.05f))+Vector3.Up*.08f;  // ↳ Initialisiert at mit World.OnGround(centre+new Vector3(x*.05f,0…
                var p=World.Eye.UnprojectPosition(at)*scale;  // ↳ Initialisiert p mit World.Eye.UnprojectPosition(at)*scale
                Must(p.X>=0&&p.X<image.GetWidth()&&p.Y>=0&&p.Y<image.GetHeight(),"Pflaster im Bild");  // ↳ Prüft „Pflaster im Bild“
                points.Add(image.GetPixel((int)p.X,(int)p.Y));  // ↳ Ergänzt image.GetPixel((int)p.X,(int)p.Y… in points
            }  // ↳ Ende von Zählschleife
            return points.ToArray();  // ↳ Liefert ein Array aus points
        }  // ↳ Ende von Sample
        for(int i=0;i<5;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<5
        var wet=Sample();  // ↳ Initialisiert wet mit Sample()
        V.S.Water.OpenGround=0;  // ↳ Setzt V.S.Water.OpenGround auf 0
        for(int i=0;i<5;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<5
        var dry=Sample();  // ↳ Initialisiert dry mit Sample()
        int changed=wet.Zip(dry,(a,b)=>Math.Max(Math.Abs(a.R-b.R),Math.Max(Math.Abs(a.G-b.G),Math.Abs(a.B-b.B))))  // ↳ Initialisiert changed mit wet.Zip(dry,(a,b)=>Math.Max(Math.Abs(a.R-b…
            .Count(d=>d>8f/255);  // ↳ Ergänzt die Argumente von wet.Zip(dry,(a,b)=>Math.Max…
        Must(changed>0,"Kein Unterschied zwischen feuchtem und trockenem Weg");  // ↳ Prüft „Kein Unterschied zwischen feuchtem und trockenem Weg“
        GD.Print($"OK WEGLICHT · {changed}/{wet.Length} Messpunkte über 8/255 · 75 und 0 % Freilandfeuchte");  // ↳ Gibt $"OK WEGLICHT · {changed}/{wet… aus
        V.S.Water.OpenGround=75;  // ↳ Setzt V.S.Water.OpenGround auf 75
        foreach(int profile in VisualSettings.DisplayOrder){  // ↳ Verarbeitet jedes profile aus VisualSettings.DisplayOrder
            Graphics.Preset(profile);Graphics.Apply(GetViewport(),true);World.ApplyVisuals(Graphics);  // ↳ Ruft Graphics.Preset mit profile auf
            for(int i=0;i<4;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<4
            var draws=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);  // ↳ Initialisiert draws mit RenderingServer.GetRenderingInfo…
            var triangles=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);  // ↳ Initialisiert triangles mit RenderingServer.GetRenderingInfo…
            GD.Print($"OK WEGPROFIL · {Graphics.Title} · {draws} Zeichenaufrufe · {triangles} Primitive im Bild");  // ↳ Gibt $"OK WEGPROFIL · {Graphics… aus
        }  // ↳ Ende von Schleife über VisualSettings.DisplayOrder
    }  // ↳ Ende von GardenLightChecks

    // One reproducible garden purchased in the normal rules. No change to the player's slots.
    byte[] ReferenceGarden()  // ↳ Definiert ReferenceGarden mit Rückgabetyp byte[]
    {  // ↳ Beginn von ReferenceGarden
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        EarnGarden();  // ↳ Ruft EarnGarden auf
        void Work(Bloom.Result r) { Must(r.Ok, r.Message); Drain(); }  // ↳ Definiert die lokale Funktion Work
        Work(V.Build("shed", new(4,3)));  // ↳ Ruft Work auf
        Work(V.Build("glass", new(-10,6)));  // ↳ Ruft Work auf
        Work(V.Build("pond", new(5,-8)));  // ↳ Ruft Work auf
        Work(V.Build("lamp", new(-1,4)));  // ↳ Ruft Work auf
        Work(V.BuildLine("path", Enumerable.Range(-6,6).Select(x=>new Cell(x,5))));  // ↳ Ruft Work auf
        Work(V.BuildLine("path", Enumerable.Range(0,4).Select(x=>new Cell(x,5)), pavers:true));  // ↳ Ruft Work auf
        Work(V.Build("apple", new(6,0)));  // ↳ Ruft Work auf
        string[] crops=["carrot","radish","lettuce"];  // ↳ Initialisiert crops mit ["carrot","radish","lettuce"]
        int index=0;  // ↳ Initialisiert index mit 0
        foreach(var bed in V.F.Tiles.Where(t=>V.By(t.Id)!.Kind=="bed"))  // ↳ Verarbeitet jedes bed aus V.F.Tiles.Where(t=>V.By(t.Id)!.Kind=="bed"…
        {  // ↳ Beginn von Schleife über V.F.Tiles.Where(t=>V.By(t.Id…
            var at=V.By(bed.Id)!.At;  // ↳ Initialisiert at mit V.By(bed.Id)!.At
            var k=crops[index++%crops.Length];  // ↳ Initialisiert k mit crops[index++%crops.Length]
            if(bed.Weed) Work(V.Order("weed",at));  // ↳ Ruft Work mit V.Order("weed",at) auf, falls bed.Weed
            if(V.F.Seeds[k]==0) Work(V.Buy(k));  // ↳ Ruft Work mit V.Buy(k) auf, falls V.F.Seeds[k]==0
            Work(V.Order("sow",at,k));  // ↳ Ruft Work mit V.Order("sow",at,k) auf
            if(!V.Game.Wet(bed))Work(V.Order("water",at));  // ↳ Ruft Work mit V.Order("water",at) auf, falls !V.Game.Wet(bed)
        }  // ↳ Ende von Schleife über V.F.Tiles.Where(t=>V.By(t.Id…
        Work(V.Finish());  // ↳ Ruft Work mit V.Finish() auf
        return ValleyStore.Encode(V);  // ↳ Liefert ValleyStore.Encode(V)
    }  // ↳ Ende von ReferenceGarden

    IEnumerable<int> VisualBenchmark()  // ↳ Definiert VisualBenchmark mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von VisualBenchmark
        Must(Testing && profiling, "Isolierter Vergleich");  // ↳ Prüft „Isolierter Vergleich“
        // Windows can reduce the requested client area to leave room for the title bar.
        if(OS.GetCmdlineUserArgs().Contains("--tal-1080p")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            var size=new Vector2I(1920,1080);  // ↳ Initialisiert size mit ein neues Objekt vom Typ Vector2I
            DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless,true);  // ↳ Ruft DisplayServer.WindowSetFlag auf
            DisplayServer.WindowSetSize(size);  // ↳ Ruft DisplayServer.WindowSetSize mit size auf
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            Must(DisplayServer.WindowGetSize()==size,"Messfenster benötigt 1920 × 1080 Pixel");  // ↳ Prüft „Messfenster benötigt 1920 × 1080 Pixel“
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        var initial=ValleyStore.Encode(Valley.Create(263));  // ↳ Initialisiert initial mit ValleyStore.Encode(Valley.Create(263))
        var grown=ReferenceGarden();  // ↳ Initialisiert grown mit ReferenceGarden()
        string directory=QaDir;  // ↳ Initialisiert directory mit QaDir
        var args=OS.GetCmdlineUserArgs();  // ↳ Initialisiert args mit OS.GetCmdlineUserArgs()
        // Isolate load-cycle measurements from throughput tests and viewport readbacks.
        bool cycles=args.Contains("--tal-wechsel");  // ↳ Initialisiert cycles mit args.Contains("--tal-wechsel")
        int frames=cycles?3:args.Contains("--short")?12:100;  // ↳ Initialisiert frames mit je nach cycles entweder 3 oder args.Contains…
        int rounds=cycles?4:1;  // ↳ Initialisiert rounds mit je nach cycles entweder 4 oder 1
        var watch=Stopwatch.StartNew();  // ↳ Initialisiert watch mit Stopwatch.StartNew()
        using var proc=Process.GetCurrentProcess();  // ↳ Initialisiert proc mit Process.GetCurrentProcess()
        var scenes=new[] {  // ↳ Initialisiert scenes mit new[] { ("Start",7f,"sun",new Vector3(-3,0…
            ("Start",7f,"sun",new Vector3(-3,0,-3),24f,.58f,.36f),  // ↳ Ergänzt den Wert für scenes
            ("Garten",15f,"sun",new Vector3(-2,.2f,1),12f,.45f,-.3f),  // ↳ Ergänzt den Wert für scenes
            ("Ufer",12f,"rain",new Vector3(7,0,-6),9f,.54f,-.5f),  // ↳ Ergänzt den Wert für scenes
            ("Abend",18.6f,"cloud",new Vector3(0,0,0),29f,.47f,.55f),  // ↳ Ergänzt den Wert für scenes
            ("Dorf",22f,"sun",Vector3.Zero,24f,.45f,0f),  // ↳ Ergänzt den Wert für scenes
            ("Region",11f,"sun",Vector3.Zero,79f,1.22f,0f)  // ↳ Ergänzt den Wert für scenes
        };  // ↳ Ende von Anfangswerte
        for(int round=1;round<=rounds;round++)  // ↳ Wiederholt den Schritt, solange round<=rounds
        foreach(var (name,time,weather,centre,distance,pitch,yaw) in round%2==0?scenes.Reverse():scenes)  // ↳ Setzt VisualBenchmark fort
        {  // ↳ Beginn von Zählschleife
            watch.Restart();  // ↳ Ruft watch.Restart auf
            var farm=ValleyStore.Decode(name=="Start"?initial:grown);  // ↳ Initialisiert farm mit ValleyStore.Decode(name=…
            if(System.Environment.GetEnvironmentVariable("BLOOM_TAL_REFERENCE") is {Length:>0} source)  // ↳ Setzt farm auf ValleyStore.Decode(System.IO.File…, falls System.Environment.GetEnvironmentVariabl…
                farm=ValleyStore.Decode(System.IO.File.ReadAllBytes(System.IO.Path.Combine(source,name+".bloomtal")));  // ↳ Setzt farm auf ValleyStore.Decode(System.IO.File…
            // Controlled weather/time inputs are restricted to this separate QA replay.
            farm.F.Minutes=time*60;  // ↳ Setzt farm.F.Minutes auf time*60
            farm.F.Weather=weather;  // ↳ Setzt farm.F.Weather auf weather
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));  // ↳ Ruft LoadWorld auf
            SwitchPhoto();  // ↳ Ruft SwitchPhoto auf
            World.Focus(name=="Dorf"?WorldView.Locate(V.Market):centre,distance);  // ↳ Ruft World.Focus auf
            World.Pitch=pitch;  // ↳ Setzt World.Pitch auf pitch
            World.Yaw=name=="Dorf"?-Mathf.Pi*.5f*V.Market.Dir:yaw;  // ↳ Setzt World.Yaw auf je nach name=="Dorf" entweder -Mathf.Pi*.5f*V… oder yaw
            World.Camera(V,0,true);  // ↳ Ruft World.Camera auf
            marketView=World.Eye.GlobalTransform;  // ↳ Setzt marketView auf World.Eye.GlobalTransform
            var save=ValleyStore.Encode(V);  // ↳ Initialisiert save mit ValleyStore.Encode(V)
            double buildMs=watch.Elapsed.TotalMilliseconds;  // ↳ Initialisiert buildMs mit watch.Elapsed.TotalMilliseconds
            for(int i=0;i<6;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<6
            if(args.Contains("--tal-geometrie"))World.GeometryBudget(name);  // ↳ Ruft World.GeometryBudget mit name auf, falls args.Contains("--tal-geometrie")
            var durations=new double[frames];  // ↳ Initialisiert durations mit new double[frames]
            var draws=new long[frames];var primitives=new long[frames];var objects=new long[frames];  // ↳ Initialisiert draws mit new long[frames]
            var cpu=proc.TotalProcessorTime;  // ↳ Initialisiert cpu mit proc.TotalProcessorTime
            watch.Restart();  // ↳ Ruft watch.Restart auf
            for(int i=0;i<frames;i++)  // ↳ Wiederholt den Schritt, solange i<frames
            {  // ↳ Beginn von Zählschleife
                long begin=Stopwatch.GetTimestamp();  // ↳ Initialisiert begin mit Stopwatch.GetTimestamp()
                V.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
                yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
                durations[i]=Stopwatch.GetElapsedTime(begin).TotalMilliseconds;  // ↳ Setzt durations[i] auf Stopwatch.GetElapsedTime(begin)…
                draws[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);  // ↳ Setzt draws[i] auf (long)RenderingServer.GetRenderingInfo…
                primitives[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);  // ↳ Setzt primitives[i] auf (long)RenderingServer.GetRenderingInfo…
                objects[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalObjectsInFrame);  // ↳ Setzt objects[i] auf (long)RenderingServer.GetRenderingInfo…
            }  // ↳ Ende von Zählschleife
            var cpuCores=(proc.TotalProcessorTime-cpu).TotalMilliseconds/watch.Elapsed.TotalMilliseconds;  // ↳ Initialisiert cpuCores mit (proc.TotalProcessorTime-cpu)…
            proc.Refresh();  // ↳ Ruft proc.Refresh auf
            var eye=World.Eye.GlobalTransform;  // ↳ Initialisiert eye mit World.Eye.GlobalTransform
            double average=durations.Average();  // ↳ Initialisiert average mit durations.Average()
            var row=new {name,round,nodes=Performance.GetMonitor(Performance.Monitor.ObjectNodeCount),  // ↳ Initialisiert row mit new {name,round,nodes=Performance…
                orphans=Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount),  // ↳ Ergänzt den Wert für row
                managed=GC.GetTotalMemory(false),profile=Graphics.Title,weather,time,distance,pitch,yaw,buildMs,frames,  // ↳ Ergänzt den Wert für row
                renderer=RenderingServer.GetVideoAdapterName(),method=RenderingServer.GetCurrentRenderingMethod(),  // ↳ Ergänzt den Wert für row
                width=DisplayServer.WindowGetSize().X,height=DisplayServer.WindowGetSize().Y,  // ↳ Ergänzt den Wert für row
                pos=new[]{eye.Origin.X,eye.Origin.Y,eye.Origin.Z,eye.Basis.Z.X,eye.Basis.Z.Y,eye.Basis.Z.Z},  // ↳ Ergänzt den Wert für row
                start=Convert.ToHexString(SHA256.HashData(save)),end=Convert.ToHexString(SHA256.HashData(ValleyStore.Encode(V))),  // ↳ Ergänzt den Wert für row
                draws=draws.Average(),primitives=primitives.Average(),objects=objects.Average(),  // ↳ Ergänzt den Wert für row
                frameMs=average,fps=1000/average,low=frames<100?(double?)null:1000/durations.OrderDescending().Take((frames+99)/100).Average(),  // ↳ Ergänzt den Wert für row
                rss=proc.WorkingSet64,cpuCores,resources=Performance.GetMonitor(Performance.Monitor.ObjectResourceCount),  // ↳ Ergänzt den Wert für row
                gpu=(double?)null,vram=(long?)null,durations};  // ↳ Ergänzt den Wert für row
            var path=System.IO.Path.Combine(directory,cycles?$"{round}-{name}":name);  // ↳ Initialisiert path mit System.IO.Path.Combine(directory…
            System.IO.File.WriteAllText(path+".json",JsonSerializer.Serialize(row));  // ↳ Ruft System.IO.File.WriteAllText auf
            System.IO.File.WriteAllBytes(path+".bloomtal",save);  // ↳ Ruft System.IO.File.WriteAllBytes auf
            // No GPU readback in measurement runs, even with display enabled.
            GD.Print($"OK Ansicht {name} · {row.fps:F2} FPS · {row.draws:F0} Aufrufe · {row.method}");  // ↳ Gibt $"OK Ansicht {name} · {row… aus
            SwitchPhoto();  // ↳ Ruft SwitchPhoto auf
            marketView=null;  // ↳ Setzt marketView auf null
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von VisualBenchmark
}  // ↳ Ende von Main
