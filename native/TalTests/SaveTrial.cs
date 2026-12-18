using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static class SaveTrial  // ↳ Definiert die Klasse SaveTrial
{  // ↳ Beginn von SaveTrial
    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        foreach (int days in new[] { 0, 112 })  // ↳ Verarbeitet jedes days aus new[] { 0, 112 }
        {  // ↳ Beginn von Schleife über new[] { 0, 112 }
            var g = Valley.Create(263, "Eva");  // ↳ Initialisiert g mit Valley.Create(263, "Eva")
            for (int i = 0; i < days; i++)  // ↳ Wiederholt den Schritt, solange i < days
                if (!g.Finish().Ok) throw new InvalidOperationException("Tagesgrenze");  // ↳ Bricht mit new InvalidOperationException… ab, falls !g.Finish().Ok
            var data = ValleyStore.Encode(g);  // ↳ Initialisiert data mit ValleyStore.Encode(g)
            void Batch(int count)  // ↳ Definiert die lokale Funktion Batch
            {  // ↳ Beginn von Batch
                for (int i = 0; i < count; i++)  // ↳ Wiederholt den Schritt, solange i < count
                {  // ↳ Beginn von Zählschleife
                    var loaded = ValleyStore.Decode(data);  // ↳ Initialisiert loaded mit ValleyStore.Decode(data)
                    if (loaded.F.Day != days + 1 || loaded.F.Money != 32 || loaded.S.Seed != 263 ||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls loaded.F.Day != days + 1 || loaded.F…
                        loaded.F.Reports.Count != days || loaded.S.Name != "Eva")  // ↳ Verknüpft die Teilausdrücke mit !=
                        throw new InvalidDataException("Abweichender Hof");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Batch
            Batch(32);  // ↳ Ruft Batch mit 32 auf
            var heap = GC.GetTotalMemory(true);  // ↳ Initialisiert heap mit GC.GetTotalMemory(true)
            for (int k = 0; k < 5; k++)  // ↳ Wiederholt den Schritt, solange k < 5
            {  // ↳ Beginn von Zählschleife
                var before = GC.GetAllocatedBytesForCurrentThread();  // ↳ Initialisiert before mit GC.GetAllocatedBytesForCurrentThread()
                long time = Stopwatch.GetTimestamp();  // ↳ Initialisiert time mit Stopwatch.GetTimestamp()
                Batch(80);  // ↳ Ruft Batch mit 80 auf
                var ms = Stopwatch.GetElapsedTime(time).TotalMilliseconds;  // ↳ Initialisiert ms mit Stopwatch.GetElapsedTime(time)…
                var bytes = GC.GetAllocatedBytesForCurrentThread() - before;  // ↳ Initialisiert bytes mit GC.GetAllocatedBytesForCurrentThread() -…
                Console.WriteLine(JsonSerializer.Serialize(new {  // ↳ Gibt JsonSerializer.Serialize(new {… aus
                    days, series = k+1, loads = 80, size = data.Length, ms,  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                    bytes, managedAfterGc = GC.GetTotalMemory(true), heap,  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                    rss = Environment.WorkingSet  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                }));  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über new[] { 0, 112 }
    }  // ↳ Ende von Run
}  // ↳ Ende von SaveTrial
