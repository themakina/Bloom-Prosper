# Vier Runden durch sechs Ansichten · 0.2.0.19

[Grafikbericht](GRAFIK.md) · [24 Rohmessungen in zeitlicher Reihenfolge](Tests19/Messung/Wechsel.jsonl)

Die isolierte Kopie des exportierten Quellstands lief unter Godot 4.5.1 .NET mit grafischer Linux-Ausgabe, llvmpipe, Compatibility, 1280 × 720 und Profil Mittel. Viermal dieselben sechs Orte in einem Prozess, abwechselnd vorwärts und rückwärts. Jede neue Szene lädt den Hof erneut. Je sechs Aufwärmbilder und drei Folgebilder. Kameraposition, Wetter und beide Prüfsummen sind je Ort über alle vier Runden gleich. Die Eingangsprüfsummen stimmen auch mit der 100-Bilder-Probe überein. Dieser Versuch beurteilt die Ressourcen beim Wechsel. Für Bildraten sind drei Bilder ungeeignet.

RSS ist der belegte Prozessspeicher. Die .NET-Messung nutzt GC.GetTotalMemory(false) ohne erzwungene Bereinigung. Godot-Zähler erfassen auch Engine- und Bedienobjekte. Keine Aufschlüsselung nach Treiber, Textur oder Grafikkartenspeicher.

| Runde | Ort | RSS MiB | .NET MiB | Nodes | Verwaiste Nodes | Ressourcen |
|---|---|---:|---:|---:|---:|---:|
| 1 | Start | 894 | 23,3 | 554 | 0 | 19 |
| 1 | Garten | 1187 | 52,6 | 603 | 0 | 19 |
| 1 | Ufer | 1286 | 46,8 | 603 | 0 | 19 |
| 1 | Abend | 1423 | 18,0 | 603 | 0 | 19 |
| 1 | Dorf | 1478 | 49,2 | 603 | 0 | 19 |
| 1 | Region | 1491 | 14,7 | 603 | 0 | 19 |
| 2 | Region | 1500 | 15,6 | 603 | 0 | 19 |
| 2 | Dorf | 1489 | 49,6 | 603 | 0 | 19 |
| 2 | Abend | 1503 | 18,3 | 603 | 0 | 19 |
| 2 | Ufer | 1513 | 46,5 | 603 | 0 | 19 |
| 2 | Garten | 1511 | 16,8 | 603 | 0 | 19 |
| 2 | Start | 1516 | 40,2 | 554 | 0 | 19 |
| 3 | Start | 1598 | 17,7 | 554 | 0 | 19 |
| 3 | Garten | 1604 | 46,1 | 603 | 0 | 19 |
| 3 | Ufer | 1591 | 49,6 | 603 | 0 | 19 |
| 3 | Abend | 1621 | 16,2 | 603 | 0 | 19 |
| 3 | Dorf | 1612 | 16,8 | 603 | 0 | 19 |
| 3 | Region | 1604 | 15,6 | 603 | 0 | 19 |
| 4 | Region | 1612 | 52,1 | 603 | 0 | 19 |
| 4 | Dorf | 1638 | 15,2 | 603 | 0 | 19 |
| 4 | Abend | 1639 | 16,7 | 603 | 0 | 19 |
| 4 | Ufer | 1615 | 49,6 | 603 | 0 | 19 |
| 4 | Garten | 1624 | 16,2 | 603 | 0 | 19 |
| 4 | Start | 1624 | 37,0 | 554 | 0 | 19 |

Die Speicherbelegung am Start liegt bei 894, 1.516, 1.598 und 1.624 MiB. Die Zahl der Nodes je Ort bleibt stabil, die Zahl verwaister Nodes bleibt null. Das schließt einen fortgesetzten Speicheranstieg an anderer Stelle nicht aus. Die Messung enthält Bildschirmkopien und den Softwaretreiber. Eine längere Gegenprobe ohne Bildschirmkopien sowie auf echter Grafik-Hardware steht aus.

## Reproduktion

Nur in einer isolierten Kopie den folgenden Prüfablauf anpassen. Danach wie bei der Grafikprobe starten. BLOOM_TAL_QA auf ein neues Verzeichnis setzen und die Projektargumente `-- --tal-bench --tal-licht --darstellung=1` mitgeben. Die vorgeschaltete Versionsprüfung und das ausgelieferte Spiel behalten den normalen Sechs-Szenen-Lauf.

```diff
--- a/native/Tal/VisualBenchmark.cs
+++ b/native/Tal/VisualBenchmark.cs
@@ -43,3 +43,3 @@
         var args=OS.GetCmdlineUserArgs();
-        int frames=args.Contains("--short")?12:100;
+        int frames=3;
         var watch=Stopwatch.StartNew();
@@ -54,3 +54,4 @@
         };
-        foreach(var (name,time,weather,centre,distance,pitch,yaw) in scenes)
+        for(int round=1;round<=4;round++)
+        foreach(var (name,time,weather,centre,distance,pitch,yaw) in round%2==0?scenes.Reverse():scenes)
         {
@@ -89,3 +90,3 @@
             double average=durations.Average();
-            var row=new {name,profile=Graphics.Title,weather,time,distance,pitch,yaw,buildMs,frames,
+            var row=new {round,nodes=Performance.GetMonitor(Performance.Monitor.ObjectNodeCount),orphans=Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount),managed=GC.GetTotalMemory(false),name,profile=Graphics.Title,weather,time,distance,pitch,yaw,buildMs,frames,
                 renderer=RenderingServer.GetVideoAdapterName(),method=RenderingServer.GetCurrentRenderingMethod(),
@@ -98,3 +99,3 @@
                 gpu=(double?)null,vram=(long?)null,durations};
-            var path=System.IO.Path.Combine(directory,name);
+            var path=System.IO.Path.Combine(directory,round+"-"+name);
             System.IO.File.WriteAllText(path+".json",JsonSerializer.Serialize(row));
```
