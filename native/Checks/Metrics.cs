using Bloom;
using System.Diagnostics;
public static class Metrics
{
    static double Measure(Action action,int n=100)
    {
        for(int i=0;i<8;i++)action();
        var values=new double[n];
        for(int i=0;i<n;i++){
            long start=Stopwatch.GetTimestamp();action();
            values[i]=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        }
        Array.Sort(values);return values[n/2];
    }
    public static void Run()
    {
        var g=new Game();
        for(int i=0;i<180;i++)g.Finish();
        byte[] snapshot=Saves.Encode(g.S);
        var dir=Directory.CreateTempSubdirectory("BloomMetrics");
        try{
            var p=new Profiles(dir.FullName);
            double serialize=Measure(()=>Saves.Encode(g.S));
            double load=Measure(()=>Saves.Decode(snapshot));
            double save=Measure(()=>p.Write(1,g.S),30);
            var blocks=g.S.Tiles.Where(GardenMap.Solid).ToList();
            double path=Measure(()=>GardenMap.Route(new(1132,661),new(1340,630),blocks));
            double day=Measure(()=>g.Finish());
            Console.WriteLine($"Garten {g.S.Tiles.Count} Objekte, 112 Berichte · Datei {snapshot.Length} B");
            Console.WriteLine($"Median ms · Komprimieren {serialize:F3} · Lesen {load:F3} · Speichern {save:F3} · Weg {path:F3} · Tag {day:F3}");
            Console.WriteLine($"Prozess zum Messende · {Process.GetCurrentProcess().WorkingSet64/1048576d:F1} MiB");
        }finally{dir.Delete(true);}
    }
}
