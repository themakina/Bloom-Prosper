using Godot;
using System.Text.Json;
using System.Diagnostics;
namespace Tal;

// Real monotonic frame times, separate from simulation time and the deterministic test driver.
internal sealed class RenderMonitor
{
    const int Capacity=600;
    readonly double[] frames=new double[Capacity];
    readonly double[] sorted=new double[Capacity];
    long last, refreshed;
    int position;
    internal int Count { get; private set; }
    internal double Average { get; private set; }
    internal double Current { get; private set; }
    internal double Low { get; private set; }
    internal double Fps => Average>0?1000/Average:0;
    internal long Rss, Draws, Objects, Primitives, Resources;
    internal bool Visible;
    internal void Clear()
    {
        Count=position=0;
        last=refreshed=0;
        Current=Low=Average=0;
        Rss=Draws=Objects=Primitives=Resources=0;
    }

    internal void Frame()
    {
        if(!Visible) return;
        long now=Stopwatch.GetTimestamp();
        if(last!=0) Sample(Stopwatch.GetElapsedTime(last,now).TotalMilliseconds);
        last=now;
        if(Count==0||Stopwatch.GetElapsedTime(refreshed,now).TotalSeconds<.5)return;
        Measure();
        refreshed=now;
    }

    internal void Sample(double ms)
    {
        if(!double.IsFinite(ms)||ms<=0)return;
        frames[position]=Current=ms;
        position=(position+1)%Capacity;
        if(Count<Capacity)Count++;
    }

    internal void Measure()
    {
        if(Count==0)return;
        Array.Copy(frames,sorted,Count);
        Array.Sort(sorted,0,Count);
        double total=0,worst=0;
        int tail=(Count+99)/100;
        for(int i=0;i<Count;i++)
        {
            total+=sorted[i];
            if(i>=Count-tail)worst+=sorted[i];
        }
        Average=total/Count;
        Low=Count>=100?1000*tail/worst:0;
        Rss=System.Environment.WorkingSet;
        Draws=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);
        Objects=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalObjectsInFrame);
        Primitives=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);
        Resources=(long)Performance.GetMonitor(Performance.Monitor.ObjectResourceCount);
    }

    internal string Export(string directory, VisualSettings settings, Valley farm, WorldView view)
    {
        if(Count<1)throw new InvalidOperationException("Zuerst den Monitor einschalten und ein paar Bilder abwarten.");
        Measure();
        var history=new double[Count];
        for(int i=0;i<Count;i++)history[i]=frames[(position+Capacity-Count+i)%Capacity];
        var size=DisplayServer.WindowGetSize();
        var at=view.Eye.GlobalPosition;
        var report=new {
            schema=1,version=ProjectSettings.GetSetting("application/config/version").AsString(),
            utc=DateTime.UtcNow,method=RenderingServer.GetCurrentRenderingMethod(),device=RenderingServer.GetVideoAdapterName(),
            width=size.X,height=size.Y,profile=settings.Title,
            options=VisualSettings.Choices.Select((c,i)=>(c.Caption,value:c.Labels[settings[(VisualSettings.Key)i]])).ToDictionary(x=>x.Caption,x=>x.value),
            frames=Count,frameMs=Current,meanMs=Average,fps=Fps,low1Fps=Count>=100?(double?)Low:null,
            ramProcessBytes=Rss,gpuPercent=(double?)null,vramBytes=(long?)null,
            draws=Draws,objects=Objects,primitives=Primitives,resources=Resources,
            day=farm.F.Day,minute=farm.F.Minutes,weather=farm.F.Weather,beds=farm.F.Tiles.Count,
            activeOrders=farm.S.People.Sum(a=>a.Jobs.Count),outdoors=farm.S.People.Count(a=>view.Outdoors(a.Id)),
            position=new[]{at.X,at.Y,at.Z},view.Yaw,view.Pitch,view.Distance,frameTimesMs=history
        };
        Directory.CreateDirectory(directory);
        string path=Path.Combine(directory,$"Hof-{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}-{Guid.NewGuid():N}.json");
        using var stream=new FileStream(path,FileMode.CreateNew,System.IO.FileAccess.Write,FileShare.None);
        JsonSerializer.Serialize(stream,report);
        return path;
    }
}
