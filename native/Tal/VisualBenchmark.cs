using Godot;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
namespace Tal;

public partial class Main
{
    // Keep this probe independent of the plant generator. The same code can
    // measure the preceding meshes in a second, isolated checkout.
    IEnumerable<int> PlantProfiles()
    {
        var land=World.GetChildren().OfType<Landscape>().Single();
        foreach(int profile in VisualSettings.DisplayOrder){
            Graphics.Preset(profile);Graphics.Apply(GetViewport(),true);World.ApplyVisuals(Graphics);
            for(int i=0;i<3;i++)yield return 0;
            var elapsed=new double[3];
            for(int i=0;i<elapsed.Length;i++){
                long begin=Stopwatch.GetTimestamp();
                yield return 0;
                elapsed[i]=Stopwatch.GetElapsedTime(begin).TotalMilliseconds;
            }
            Array.Sort(elapsed);
            var draws=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);
            var triangles=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);
            int total=0,framed=0;
            foreach(var node in land.GetChildren().OfType<MultiMeshInstance3D>()){
                if(!node.Name.ToString().StartsWith("Wegsaum",StringComparison.Ordinal)||!node.IsVisibleInTree())continue;
                var batch=node.Multimesh;
                total+=batch.VisibleInstanceCount;
                for(int n=0;n<batch.VisibleInstanceCount;n++){
                    var root=node.ToGlobal(batch.GetInstanceTransform(n).Origin);
                    if(World.Eye.IsPositionInFrustum(root))framed++;
                }
            }
            Must(draws>0&&triangles>0&&(profile==0?total==0:framed>0&&framed<total),"Blüten im Kamerabereich");
            GD.Print($"OK BLÜTENPROFIL · {Graphics.Title} · {framed}/{total} Wurzeln im Kamerabereich · {draws} Zeichenaufrufe · {triangles} Primitive · Median {elapsed[1]:F1} ms");
        }
    }

    // Measure the real viewport in memory. Keep only numbers, never a recording
    // or a player save. The reference composition precedes the close-up.
    IEnumerable<int> GardenLightChecks()
    {
        Must(DisplayServer.GetName()!="headless"&&Graphics.Profile==5,"Bildausgabe mit Ultra+ erforderlich");
        LoadWorld(Example());
        World.MorningView(V);
        Must(V.F.Day==74&&(int)V.F.Minutes==458&&V.S.Water.OpenGround==75,"Sommermorgen");
        for(int i=0;i<16;i++)yield return 0;
        using(var view=GetViewport().GetTexture().GetImage()){
            int w=view.GetWidth(),h=view.GetHeight();
            Must(w==836&&h==470,"Messfenster 836 × 470 erforderlich");
            var middle=new List<Color>(w*h/4);
            double light=0;
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                var colour=view.GetPixel(x,y);
                light+=colour.Luminance;
                if(x>=w/4&&x<w/4+w/2&&y>=h/4&&y<h/4+h/2)middle.Add(colour);
            }
            middle.Sort((a,b)=>a.Luminance.CompareTo(b.Luminance));
            int quarter=middle.Count/4;
            string Band(int start,int count){
                var sum=Vector3.Zero;
                for(int n=start;n<start+count;n++)sum+=new Vector3(middle[n].R,middle[n].G,middle[n].B);
                sum/=count;
                return $"{sum.X:F3}/{sum.Y:F3}/{sum.Z:F3}";
            }
            Must(middle[^quarter].Luminance>middle[quarter].Luminance,"Leeres oder einfarbiges Bild");
            GD.Print($"OK GARTENLICHT · {RenderingServer.GetCurrentRenderingMethod()} · {w} × {h} · Luminanz {light*255/(w*h):F2} · RGB {Band(0,quarter)} · {Band(quarter,middle.Count-2*quarter)} · {Band(middle.Count-quarter,quarter)}");
        }

        foreach(var frame in PlantProfiles())yield return frame;
        if(OS.GetCmdlineUserArgs().Contains("--tal-blueten"))yield break;
        var lane=V.At(new(-5,-3))!;
        Must(lane is {Kind:"path",Owner:0,Pavers:true},"Pflaster zwischen Terrasse und Gemüse");
        var centre=WorldView.Locate(lane);
        World.Focus(centre,4.6f);World.Yaw=.34f;World.Pitch=1.03f;World.Camera(V,0,true);
        Color[] Sample(){
            using var image=GetViewport().GetTexture().GetImage();
            var scale=new Vector2(image.GetWidth(),image.GetHeight())/GetViewport().GetVisibleRect().Size;
            var points=new List<Color>();
            for(int z=-20;z<=20;z++)for(int x=-5;x<=5;x++){
                var at=World.OnGround(centre+new Vector3(x*.05f,0,z*.05f))+Vector3.Up*.08f;
                var p=World.Eye.UnprojectPosition(at)*scale;
                Must(p.X>=0&&p.X<image.GetWidth()&&p.Y>=0&&p.Y<image.GetHeight(),"Pflaster im Bild");
                points.Add(image.GetPixel((int)p.X,(int)p.Y));
            }
            return points.ToArray();
        }
        for(int i=0;i<5;i++)yield return 0;
        var wet=Sample();
        V.S.Water.OpenGround=0;
        for(int i=0;i<5;i++)yield return 0;
        var dry=Sample();
        int changed=wet.Zip(dry,(a,b)=>Math.Max(Math.Abs(a.R-b.R),Math.Max(Math.Abs(a.G-b.G),Math.Abs(a.B-b.B))))
            .Count(d=>d>8f/255);
        Must(changed>0,"Kein Unterschied zwischen feuchtem und trockenem Weg");
        GD.Print($"OK WEGLICHT · {changed}/{wet.Length} Messpunkte über 8/255 · 75 und 0 % Freilandfeuchte");
        V.S.Water.OpenGround=75;
        foreach(int profile in VisualSettings.DisplayOrder){
            Graphics.Preset(profile);Graphics.Apply(GetViewport(),true);World.ApplyVisuals(Graphics);
            for(int i=0;i<4;i++)yield return 0;
            var draws=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);
            var triangles=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);
            GD.Print($"OK WEGPROFIL · {Graphics.Title} · {draws} Zeichenaufrufe · {triangles} Primitive im Bild");
        }
    }

    // One reproducible garden purchased in the normal rules. No change to the player's slots.
    byte[] ReferenceGarden()
    {
        LoadWorld(Valley.Create(263));
        EarnGarden();
        void Work(Bloom.Result r) { Must(r.Ok, r.Message); Drain(); }
        Work(V.Build("shed", new(4,3)));
        Work(V.Build("glass", new(-10,6)));
        Work(V.Build("pond", new(5,-8)));
        Work(V.Build("lamp", new(-1,4)));
        Work(V.BuildLine("path", Enumerable.Range(-6,6).Select(x=>new Cell(x,5))));
        Work(V.BuildLine("path", Enumerable.Range(0,4).Select(x=>new Cell(x,5)), pavers:true));
        Work(V.Build("apple", new(6,0)));
        string[] crops=["carrot","radish","lettuce"];
        int index=0;
        foreach(var bed in V.F.Tiles.Where(t=>V.By(t.Id)!.Kind=="bed"))
        {
            var at=V.By(bed.Id)!.At;
            var k=crops[index++%crops.Length];
            if(bed.Weed) Work(V.Order("weed",at));
            if(V.F.Seeds[k]==0) Work(V.Buy(k));
            Work(V.Order("sow",at,k));
            if(!V.Game.Wet(bed))Work(V.Order("water",at));
        }
        Work(V.Finish());
        return ValleyStore.Encode(V);
    }

    IEnumerable<int> VisualBenchmark()
    {
        Must(Testing && profiling, "Isolierter Vergleich");
        // Windows can reduce the requested client area to leave room for the title bar.
        if(OS.GetCmdlineUserArgs().Contains("--tal-1080p")){
            var size=new Vector2I(1920,1080);
            DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless,true);
            DisplayServer.WindowSetSize(size);
            yield return 0;
            Must(DisplayServer.WindowGetSize()==size,"Messfenster benötigt 1920 × 1080 Pixel");
        }
        var initial=ValleyStore.Encode(Valley.Create(263));
        var grown=ReferenceGarden();
        string directory=QaDir;
        var args=OS.GetCmdlineUserArgs();
        // Isolate load-cycle measurements from throughput tests and viewport readbacks.
        bool cycles=args.Contains("--tal-wechsel");
        int frames=cycles?3:args.Contains("--short")?12:100;
        int rounds=cycles?4:1;
        var watch=Stopwatch.StartNew();
        using var proc=Process.GetCurrentProcess();
        var scenes=new[] {
            ("Start",7f,"sun",new Vector3(-3,0,-3),24f,.58f,.36f),
            ("Garten",15f,"sun",new Vector3(-2,.2f,1),12f,.45f,-.3f),
            ("Ufer",12f,"rain",new Vector3(7,0,-6),9f,.54f,-.5f),
            ("Abend",18.6f,"cloud",new Vector3(0,0,0),29f,.47f,.55f),
            ("Dorf",22f,"sun",Vector3.Zero,24f,.45f,0f),
            ("Region",11f,"sun",Vector3.Zero,79f,1.22f,0f)
        };
        for(int round=1;round<=rounds;round++)
        foreach(var (name,time,weather,centre,distance,pitch,yaw) in round%2==0?scenes.Reverse():scenes)
        {
            watch.Restart();
            var farm=ValleyStore.Decode(name=="Start"?initial:grown);
            if(System.Environment.GetEnvironmentVariable("BLOOM_TAL_REFERENCE") is {Length:>0} source)
                farm=ValleyStore.Decode(System.IO.File.ReadAllBytes(System.IO.Path.Combine(source,name+".bloomtal")));
            // Controlled weather/time inputs are restricted to this separate QA replay.
            farm.F.Minutes=time*60;
            farm.F.Weather=weather;
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));
            SwitchPhoto();
            World.Focus(name=="Dorf"?WorldView.Locate(V.Market):centre,distance);
            World.Pitch=pitch;
            World.Yaw=name=="Dorf"?-Mathf.Pi*.5f*V.Market.Dir:yaw;
            World.Camera(V,0,true);
            marketView=World.Eye.GlobalTransform;
            var save=ValleyStore.Encode(V);
            double buildMs=watch.Elapsed.TotalMilliseconds;
            for(int i=0;i<6;i++)yield return 0;
            if(args.Contains("--tal-geometrie"))World.GeometryBudget(name);
            var durations=new double[frames];
            var draws=new long[frames];var primitives=new long[frames];var objects=new long[frames];
            var cpu=proc.TotalProcessorTime;
            watch.Restart();
            for(int i=0;i<frames;i++)
            {
                long begin=Stopwatch.GetTimestamp();
                V.Advance(.05);
                yield return 0;
                durations[i]=Stopwatch.GetElapsedTime(begin).TotalMilliseconds;
                draws[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);
                primitives[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);
                objects[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalObjectsInFrame);
            }
            var cpuCores=(proc.TotalProcessorTime-cpu).TotalMilliseconds/watch.Elapsed.TotalMilliseconds;
            proc.Refresh();
            var eye=World.Eye.GlobalTransform;
            double average=durations.Average();
            var row=new {name,round,nodes=Performance.GetMonitor(Performance.Monitor.ObjectNodeCount),
                orphans=Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount),
                managed=GC.GetTotalMemory(false),profile=Graphics.Title,weather,time,distance,pitch,yaw,buildMs,frames,
                renderer=RenderingServer.GetVideoAdapterName(),method=RenderingServer.GetCurrentRenderingMethod(),
                width=DisplayServer.WindowGetSize().X,height=DisplayServer.WindowGetSize().Y,
                pos=new[]{eye.Origin.X,eye.Origin.Y,eye.Origin.Z,eye.Basis.Z.X,eye.Basis.Z.Y,eye.Basis.Z.Z},
                start=Convert.ToHexString(SHA256.HashData(save)),end=Convert.ToHexString(SHA256.HashData(ValleyStore.Encode(V))),
                draws=draws.Average(),primitives=primitives.Average(),objects=objects.Average(),
                frameMs=average,fps=1000/average,low=frames<100?(double?)null:1000/durations.OrderDescending().Take((frames+99)/100).Average(),
                rss=proc.WorkingSet64,cpuCores,resources=Performance.GetMonitor(Performance.Monitor.ObjectResourceCount),
                gpu=(double?)null,vram=(long?)null,durations};
            var path=System.IO.Path.Combine(directory,cycles?$"{round}-{name}":name);
            System.IO.File.WriteAllText(path+".json",JsonSerializer.Serialize(row));
            System.IO.File.WriteAllBytes(path+".bloomtal",save);
            // No GPU readback in measurement runs, even with display enabled.
            GD.Print($"OK Ansicht {name} · {row.fps:F2} FPS · {row.draws:F0} Aufrufe · {row.method}");
            SwitchPhoto();
            marketView=null;
        }
    }
}
