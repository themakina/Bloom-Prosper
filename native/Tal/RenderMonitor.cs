using Godot;  // ↳ Importiert Godot
using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Real monotonic frame times, separate from simulation time and the deterministic test driver.
internal sealed class RenderMonitor  // ↳ Definiert die Klasse RenderMonitor
{  // ↳ Beginn von RenderMonitor
    const int Capacity=600;  // ↳ Initialisiert Capacity mit 600
    readonly double[] frames=new double[Capacity];  // ↳ Initialisiert frames mit new double[Capacity]
    readonly double[] sorted=new double[Capacity];  // ↳ Initialisiert sorted mit new double[Capacity]
    long last, refreshed;  // ↳ Legt last, refreshed vom Typ long an
    int position;  // ↳ Legt position vom Typ int an
    internal int Count { get; private set; }  // ↳ Definiert die Eigenschaft Count vom Typ int
    internal double Average { get; private set; }  // ↳ Definiert die Eigenschaft Average vom Typ double
    internal double Current { get; private set; }  // ↳ Definiert die Eigenschaft Current vom Typ double
    internal double Low { get; private set; }  // ↳ Definiert die Eigenschaft Low vom Typ double
    internal double Fps => Average>0?1000/Average:0;  // ↳ Fps liefert je nach Average>0 entweder 1000/Average oder 0
    internal long Rss, Draws, Objects, Primitives, Resources;  // ↳ Legt Rss, Draws, Objects, Primitives, Resources vom Typ long an
    internal bool Visible;  // ↳ Legt Visible vom Typ bool an
    internal void Clear()  // ↳ Definiert die Aktion Clear
    {  // ↳ Beginn von Clear
        Count=position=0;  // ↳ Setzt Count auf position=0
        last=refreshed=0;  // ↳ Setzt last auf refreshed=0
        Current=Low=Average=0;  // ↳ Setzt Current auf Low=Average=0
        Rss=Draws=Objects=Primitives=Resources=0;  // ↳ Setzt Rss auf Draws=Objects=Primitives=Resources=0
    }  // ↳ Ende von Clear

    internal void Frame()  // ↳ Definiert die Aktion Frame
    {  // ↳ Beginn von Frame
        if(!Visible) return;  // ↳ Beendet den Aufruf, falls !Visible
        long now=Stopwatch.GetTimestamp();  // ↳ Initialisiert now mit Stopwatch.GetTimestamp()
        if(last!=0) Sample(Stopwatch.GetElapsedTime(last,now).TotalMilliseconds);  // ↳ Ruft Sample auf, falls last!=0
        last=now;  // ↳ Setzt last auf now
        if(Count==0||Stopwatch.GetElapsedTime(refreshed,now).TotalSeconds<.5)return;  // ↳ Beendet den Aufruf, falls Count==0||Stopwatch.GetElapsedTime…
        Measure();  // ↳ Ruft Measure auf
        refreshed=now;  // ↳ Setzt refreshed auf now
    }  // ↳ Ende von Frame

    internal void Sample(double ms)  // ↳ Definiert die Aktion Sample
    {  // ↳ Beginn von Sample
        if(!double.IsFinite(ms)||ms<=0)return;  // ↳ Beendet den Aufruf, falls !double.IsFinite(ms)||ms<=0
        frames[position]=Current=ms;  // ↳ Setzt frames[position] auf Current=ms
        position=(position+1)%Capacity;  // ↳ Setzt position auf (position+1)%Capacity
        if(Count<Capacity)Count++;  // ↳ Erhöht Count um eins, falls Count<Capacity
    }  // ↳ Ende von Sample

    internal void Measure()  // ↳ Definiert die Aktion Measure
    {  // ↳ Beginn von Measure
        if(Count==0)return;  // ↳ Beendet den Aufruf, falls Count==0
        Array.Copy(frames,sorted,Count);  // ↳ Ruft Array.Copy auf
        Array.Sort(sorted,0,Count);  // ↳ Ruft Array.Sort auf
        double total=0,worst=0;  // ↳ Legt total, worst vom Typ double an
        int tail=(Count+99)/100;  // ↳ Initialisiert tail mit (Count+99)/100
        for(int i=0;i<Count;i++)  // ↳ Wiederholt den Schritt, solange i<Count
        {  // ↳ Beginn von Zählschleife
            total+=sorted[i];  // ↳ Ergänzt total um sorted[i]
            if(i>=Count-tail)worst+=sorted[i];  // ↳ Ergänzt worst um sorted[i], falls i>=Count-tail
        }  // ↳ Ende von Zählschleife
        Average=total/Count;  // ↳ Setzt Average auf total/Count
        Low=Count>=100?1000*tail/worst:0;  // ↳ Setzt Low auf je nach Count>=100 entweder 1000*tail/worst oder 0
        Rss=System.Environment.WorkingSet;  // ↳ Setzt Rss auf System.Environment.WorkingSet
        Draws=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);  // ↳ Setzt Draws auf (long)RenderingServer.GetRenderingInfo…
        Objects=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalObjectsInFrame);  // ↳ Setzt Objects auf (long)RenderingServer.GetRenderingInfo…
        Primitives=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);  // ↳ Setzt Primitives auf (long)RenderingServer.GetRenderingInfo…
        Resources=(long)Performance.GetMonitor(Performance.Monitor.ObjectResourceCount);  // ↳ Setzt Resources auf (long)Performance.GetMonitor(Performance…
    }  // ↳ Ende von Measure

    internal string Export(string directory, VisualSettings settings, Valley farm, WorldView view)  // ↳ Definiert Export mit Rückgabetyp string
    {  // ↳ Beginn von Export
        if(Count<1)throw new InvalidOperationException("Zuerst den Monitor einschalten und ein paar Bilder abwarten.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls Count<1
        Measure();  // ↳ Ruft Measure auf
        var history=new double[Count];  // ↳ Initialisiert history mit new double[Count]
        for(int i=0;i<Count;i++)history[i]=frames[(position+Capacity-Count+i)%Capacity];  // ↳ Wiederholt den Schritt, solange i<Count
        var size=DisplayServer.WindowGetSize();  // ↳ Initialisiert size mit DisplayServer.WindowGetSize()
        var at=view.Eye.GlobalPosition;  // ↳ Initialisiert at mit view.Eye.GlobalPosition
        var report=new {  // ↳ Initialisiert report mit new { schema=1,version=ProjectSettings…
            schema=1,version=ProjectSettings.GetSetting("application/config/version").AsString(),  // ↳ Ergänzt den Wert für report
            utc=DateTime.UtcNow,method=RenderingServer.GetCurrentRenderingMethod(),device=RenderingServer.GetVideoAdapterName(),  // ↳ Ergänzt den Wert für report
            width=size.X,height=size.Y,profile=settings.Title,  // ↳ Ergänzt den Wert für report
            options=VisualSettings.Choices.Select((c,i)=>(c.Caption,value:c.Labels[settings[(VisualSettings.Key)i]])).ToDictionary(x=>x.Caption,x=>x.value),  // ↳ Ergänzt den Wert für report
            frames=Count,frameMs=Current,meanMs=Average,fps=Fps,low1Fps=Count>=100?(double?)Low:null,  // ↳ Ergänzt den Wert für report
            ramProcessBytes=Rss,gpuPercent=(double?)null,vramBytes=(long?)null,  // ↳ Ergänzt den Wert für report
            draws=Draws,objects=Objects,primitives=Primitives,resources=Resources,  // ↳ Ergänzt den Wert für report
            day=farm.F.Day,minute=farm.F.Minutes,weather=farm.F.Weather,beds=farm.F.Tiles.Count,  // ↳ Ergänzt den Wert für report
            activeOrders=farm.S.People.Sum(a=>a.Jobs.Count),outdoors=farm.S.People.Count(a=>view.Outdoors(a.Id)),  // ↳ Ergänzt den Wert für report
            position=new[]{at.X,at.Y,at.Z},view.Yaw,view.Pitch,view.Distance,frameTimesMs=history  // ↳ Ergänzt den Wert für report
        };  // ↳ Ende von Export
        Directory.CreateDirectory(directory);  // ↳ Ruft Directory.CreateDirectory mit directory auf
        string path=Path.Combine(directory,$"Hof-{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}-{Guid.NewGuid():N}.json");  // ↳ Initialisiert path mit Path.Combine(directory,$"Hof-{DateTime…
        using var stream=new FileStream(path,FileMode.CreateNew,System.IO.FileAccess.Write,FileShare.None);  // ↳ Initialisiert stream mit ein neues Objekt vom Typ FileStream
        JsonSerializer.Serialize(stream,report);  // ↳ Ruft JsonSerializer.Serialize auf
        return path;  // ↳ Liefert path
    }  // ↳ Ende von Export
}  // ↳ Ende von RenderMonitor
