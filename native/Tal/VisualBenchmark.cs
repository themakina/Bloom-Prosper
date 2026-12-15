using Godot;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
namespace Tal;

public partial class Main
{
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
