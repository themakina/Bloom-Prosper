using System.Diagnostics;
using System.Text.Json;
namespace Tal;

public static class SaveTrial
{
    public static void Run()
    {
        foreach (int days in new[] { 0, 112 })
        {
            var g = Valley.Create(263, "Eva");
            for (int i = 0; i < days; i++)
                if (!g.Finish().Ok) throw new InvalidOperationException("Tagesgrenze");
            var data = ValleyStore.Encode(g);
            void Batch(int count)
            {
                for (int i = 0; i < count; i++)
                {
                    var loaded = ValleyStore.Decode(data);
                    if (loaded.F.Day != days + 1 || loaded.F.Money != 32 || loaded.S.Seed != 263 ||
                        loaded.F.Reports.Count != days || loaded.S.Name != "Eva")
                        throw new InvalidDataException("Abweichender Hof");
                }
            }
            Batch(32);
            var heap = GC.GetTotalMemory(true);
            for (int k = 0; k < 5; k++)
            {
                var before = GC.GetAllocatedBytesForCurrentThread();
                long time = Stopwatch.GetTimestamp();
                Batch(80);
                var ms = Stopwatch.GetElapsedTime(time).TotalMilliseconds;
                var bytes = GC.GetAllocatedBytesForCurrentThread() - before;
                Console.WriteLine(JsonSerializer.Serialize(new {
                    days, series = k+1, loads = 80, size = data.Length, ms,
                    bytes, managedAfterGc = GC.GetTotalMemory(true), heap,
                    rss = Environment.WorkingSet
                }));
            }
        }
    }
}
