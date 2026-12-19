using Bloom;  // ↳ Importiert Bloom
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
public static class Metrics  // ↳ Definiert die Klasse Metrics
{  // ↳ Beginn von Metrics
    static double Measure(Action action,int n=100)  // ↳ Definiert Measure mit Rückgabetyp double
    {  // ↳ Beginn von Measure
        for(int i=0;i<8;i++)action();  // ↳ Wiederholt den Schritt, solange i<8
        var values=new double[n];  // ↳ Initialisiert values mit new double[n]
        for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
            long start=Stopwatch.GetTimestamp();action();  // ↳ Initialisiert start mit Stopwatch.GetTimestamp()
            values[i]=Stopwatch.GetElapsedTime(start).TotalMilliseconds;  // ↳ Setzt values[i] auf Stopwatch.GetElapsedTime(start)…
        }  // ↳ Ende von Zählschleife
        Array.Sort(values);return Measures.MedianOfSorted(values);  // ↳ Mittelt bei 30 oder 100 Wiederholungen die beiden mittleren Laufzeiten.
    }  // ↳ Ende von Measure
    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        var g=new Game();  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
        for(int i=0;i<180;i++)g.Finish();  // ↳ Wiederholt den Schritt, solange i<180
        byte[] snapshot=Saves.Encode(g.S);  // ↳ Initialisiert snapshot mit Saves.Encode(g.S)
        var dir=Directory.CreateTempSubdirectory("BloomMetrics");  // ↳ Initialisiert dir mit Directory.CreateTempSubdirectory…
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            var p=new Profiles(dir.FullName);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Profiles
            double serialize=Measure(()=>Saves.Encode(g.S));  // ↳ Initialisiert serialize mit Measure(()=>Saves.Encode(g.S))
            double load=Measure(()=>Saves.Decode(snapshot));  // ↳ Initialisiert load mit Measure(()=>Saves.Decode(snapshot))
            double save=Measure(()=>p.Write(1,g.S),30);  // ↳ Initialisiert save mit Measure(()=>p.Write(1,g.S),30)
            var blocks=g.S.Tiles.Where(GardenMap.Solid).ToList();  // ↳ Initialisiert blocks mit eine Liste aus g.S.Tiles.Where(GardenMap.Solid)
            double path=Measure(()=>GardenMap.Route(new(1132,661),new(1340,630),blocks));  // ↳ Initialisiert path mit Measure(()=>GardenMap.Route(new(1132,661)…
            double day=Measure(()=>g.Finish());  // ↳ Initialisiert day mit Measure(()=>g.Finish())
            Console.WriteLine($"Garten {g.S.Tiles.Count} Objekte, 112 Berichte · Datei {snapshot.Length} B");  // ↳ Gibt $"Garten {g.S.Tiles.Count}… aus
            Console.WriteLine($"Median ms · Komprimieren {serialize:F3} · Lesen {load:F3} · Speichern {save:F3} · Weg {path:F3} · Tag {day:F3}");  // ↳ Gibt $"Median ms · Komprimieren… aus
            Console.WriteLine($"Prozess zum Messende · {Process.GetCurrentProcess().WorkingSet64/1048576d:F1} MiB");  // ↳ Gibt $"Prozess zum Messende ·… aus
        }finally{dir.Delete(true);}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von Run
}  // ↳ Ende von Metrics
