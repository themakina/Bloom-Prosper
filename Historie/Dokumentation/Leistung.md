# Leistung und Messwerte bis 0.2.0.19

[Archiv](README.md) · [Aktueller Prüfablauf](../../TESTING.md) · [Grafik heute messen](../../docs/Weitental2/GRAFIK.md)

Die folgenden Ergebnisse gelten für die damaligen Projekte, Geräte und Werkzeuge. Für die 3D-Proben von 0.2.0.18 und 0.2.0.19 siehe [Messreihen](#messreihen-der-frühen-3d-fassungen).

## Laufzeit und Skalierung

Derzeit zeichnet eine einzige Godot-Szene die Hofkarte, ernteabhängige Sprites und Menüs. Die Simulation verwaltet kompakte C#-Objekte und Ganzzahlbestände. Die 19 Zwischenbilder werden einmal aus dem Ausgangsbestand übernommen. Wegfindung läuft bei Auftragsbeginn. Wachstum und Marktwechsel werden erst am Abschluss berechnet. Der Ereignisregisseur läuft einmal je Morgen. Mit F3 erscheinen Bildrate, verwalteter Speicher, Objekt- und Auftragszahl sowie beide Zufallszustände.

### Grenzen der Version 0.2.0

Der Referenzhof enthält 34 Feld- und Gartenobjekte. Das aktuelle Format begrenzt die Liste auf 200. Die begehbare Lichtung begrenzt sie zusätzlich. Belegungsprüfung und Regnersuche sind linear, die Validierung auf überlappende Felder ist quadratisch. Die Wegfindung verwendet eine Prioritätswarteschlange. Die Dateirotation muss mehrere vollständige Fassungen prüfen. Synchrone Plattenzugriffe können einen sichtbaren Bildwechsel verzögern. Das wird vor dem Regionsausbau erneut gemessen.

### Messplan

| Versuch | Ziel und Vergleich |
| --- | --- |
| Heutige Karte, dichtes Raster und schmale Wege | Zeit je Pfad, Arbeitsabbrüche, Neuberechnung pro Feld, vollständiger Tagesabschluss |
| Bis 100.000 Anbauobjekte und 1.000 Gebäude | Regionen in Zellen teilen, sichtbare Ausschnitte zeichnen, Wasser- und Nachbarschaftsabfragen indizieren |
| 5.000 Tiere und 500 Beschäftigte | Getrennte Intervalle für Nähe und Fernsimulation, Anzahl aktiver Routen, Wartelänge |
| 10.000 Warenarten und mehr als 100 Konkurrenten | Aggregierte Lager, Budgeterhaltung und Zeit je Marktabschluss über mehrere Standorte |
| Mindestens 50 Spieljahre | Dauer und Größe des Speicherns, Wiederherstellung, CPU, Speichergrenzen, Markterholung und reproduzierbare Verläufe |

Die Größen sind Testziele. Für den kleinen Hof liegt ein Lauf über 50 Jahre vor. Kein anderer Lastwert ist freigegeben. Vor jeder Optimierung denselben Seed und Eingabeverlauf mit und ohne Änderung ausführen. Für CPU, GPU, RAM, VRAM, Bildzeiten und Ladezeiten auf echten integrierten und dedizierten Windows-Grafikkarten Median sowie 95. und 99. Perzentil protokollieren. 60 FPS, 4K und die genannten RAM-Klassen bleiben Ziele.

Sobald Messwerte einen Engpass zeigen, zuerst ruhende Daten cachen, danach räumliche Abfragen und sichtbare Ausschnitte beschränken. Für Nebenläufigkeit stehen konsistente Kopien und feste Übernahmereihenfolge vor Threadzahl. Weitere Maßnahmen wie Sprite-Atlanten, Mehrfachzeichnung, Objektpools und Fernsimulation erst mit demselben Messfall vergleichen. Einzelwerte stehen in [Messprotokoll](#messprotokoll).

## Messprotokoll

Linux x64, .NET SDK 8.0.428, Release-Kern ohne Godot. Die Messung läuft in einer geteilten Arbeitsumgebung. Werte dienen dem Vergleich mit weiteren Durchläufen. Sie sind keine Mindestanforderungen.

### Kleiner Referenzhof

`dotnet run --project native/Checks -c Release -- --metrics` simuliert zuerst 180 Tage. Der Hof hat 34 Objekte und 112 archivierte Berichte. Nach acht Aufwärmläufen werden je 100 Messungen ausgeführt, beim Schreiben 30. Angegeben ist jeweils der Median.

| Vorgang | Millisekunden |
| --- | ---: |
| Prüfen, serialisieren und komprimieren | 0,924 |
| Dekomprimieren, lesen und prüfen aus dem Arbeitsspeicher | 1,555 |
| Speichern mit Dateirotation und Flush | 8,913 |
| Weg von links nach rechts um den Hühnerstall | 0,185 |
| Tageswechsel des ruhenden Hofs | 0,032 |

Die komprimierte Datei belegt 6.746 Byte. Der Arbeitssatz des gesamten Messprozesses am Ende beträgt 56,6 MiB. Der Wert enthält die .NET-Laufzeit. Lastspitzen und Grafikspeicher wurden hier nicht erfasst.

### Langzeitvergleich

Pro Startwert werden zwei gleiche Höfe 2.800 Tage bei 14 Tagen je Jahreszeit fortgeführt. Ein Hof wird alle 175 Tage aus seiner Sicherung wiederhergestellt. Das Szenario sammelt Eier, kauft Futter, füttert die Hennen, beliefert Käufer und verkauft Überschüsse. Die Größen und Zahl der Lieferungen beziehen sich auf einen Hof. Die Zeit umfasst beide.

| Startwert | Laufzeit in ms | Letzte Datei in Byte | Lieferungen |
| --- | ---: | ---: | ---: |
| 1 | 289,8 | 8.388 | 70 |
| 3741 | 364,5 | 8.292 | 70 |
| 82901 | 400,0 | 8.333 | 71 |

Alle Vergleiche endeten mit identischen komprimierten Daten in Jahr 51. Die Laufzeiten schwanken je nach Systemlast. Diese Prüfung betrifft die Stabilität des kleinen Hofes. Für Grafikkarten, größere Welten oder eine vollständig simulierte Wirtschaftsregion liegen keine entsprechenden Messreihen vor.

## Messreihen der frühen 3D-Fassungen

0.2.0.19 · [Vier Grafikprofile und Rohmessungen](../../docs/Weitental2/GRAFIK.md) ergänzen die [Ladeproben](../../CODE_QUALITY.md). Niedrig bis Ultra sind unabhängig von der Simulationstiefe. Der Prozessspeicher über längere Szenenwechsel bleibt ein Messauftrag.

0.2.0.18 · [Messreihen](../../docs/Weitental2/TESTING-0.2.0.18.md) erfassen die Wege- und Preisvorschau mit wechselnder Reihenfolge der Testläufe. Zwischenstände im Vergleichsfenster nehmen keinen Simulationsspeicher ein. Bildzeiten und Verzögerung am Zielgerät separat prüfen.

0.2.0.19 · [Bildzeiten und Hardwaregrenzen](../../docs/Weitental2/GRAFIK.md) · [Technische Messungen](../../CODE_QUALITY.md). Das Windows-Paket enthält Bildvergleich.ps1. GPU-Zeit, VRAM und Messungen auf beiden Referenzgeräten stehen aus.

0.2.0.18 · [Versuche und Rohdaten](../../docs/Weitental2/TESTING-0.2.0.18.md) trennen Katalogsuche, Kassenrechnung, Wegeprognose, Speichervorgänge und tatsächliche Bildzeiten. Die Wegeproben vor und nach der Optimierung prüfen auch die Erlöse und das Zeitbudget.

### Messreihen 0.2.0.18 vom 14. Dezember 2026

[Versuchsbedingungen und Messwerte](../../docs/Weitental2/TESTING-0.2.0.18.md) · [Interaktiver Betriebsvergleich](../../docs/Weitental2/Betriebsvergleich.html) · [Plausibilitätsprüfung der Bildzeiten](../../native/Tools/bildmessung.py)

Das Kontrollprogramm rekonstruiert das arithmetische Mittel und die Bildrate aus jedem Einzelbild. Beim Rundflug umfasst das langsamste Prozent exakt ein Bild von hundert. Die Ortsprobe stellt drei Kameraabstände mit Blick auf den Markt oder vom Markt weg gegenüber. Bei jeder Drehung muss der Spielzustand nach gleicher Simulationsdauer dieselbe SHA-256-Prüfsumme haben.
