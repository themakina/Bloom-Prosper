# Laufzeit und Skalierung

> 3D · 0.2.0.19 · [Vier Grafikprofile und Rohmessungen](docs/Weitental2/GRAFIK.md) ergänzen die [Ladeproben](CODE_QUALITY.md). Niedrig bis Ultra sind unabhängig von der Simulationstiefe. Der Prozessspeicher über längere Szenenwechsel bleibt ein Messauftrag.

> 3D · 0.2.0.18 · [Messreihen](docs/Weitental2/TESTING-0.2.0.18.md) erfassen die Wege- und Preisvorschau mit wechselnder Reihenfolge der Testläufe. Zwischenstände im Vergleichsfenster nehmen keinen Simulationsspeicher ein. Bildzeiten und Verzögerung am Zielgerät separat prüfen.

> Aktueller Stand 0.2.0.18 · [Entwicklungsgrundlage](docs/Weitental2/MASTER_CONCEPT.md) · [Migrationsmatrix](MIGRATION_MATRIX.md) · [Bestandsschutz](BESTANDSSCHUTZ.md)
>
> Für 0.2.0.18 gelten der [Bedienstandard](docs/Weitental2/UI_STANDARD.md) und die [Abnahmeliste](docs/Weitental2/TESTING-0.2.0.18.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](docs/Weitental2/TESTING-0.2.0.18.md) und das [Prüfregister](FEATURE_REGISTRY.md).

Derzeit zeichnet eine einzige Godot-Szene die Hofkarte, ernteabhängige Sprites und Menüs. Die Simulation verwaltet kompakte C#-Objekte und Ganzzahlbestände. Die 19 Zwischenbilder werden einmal aus dem Ausgangsbestand übernommen. Wegfindung läuft bei Auftragsbeginn. Wachstum und Marktwechsel werden erst am Abschluss berechnet. Der Ereignisregisseur läuft einmal je Morgen. Mit F3 erscheinen Bildrate, verwalteter Speicher, Objekt- und Auftragszahl sowie beide Zufallszustände.

## Aktuelle Grenzen

Der Referenzhof enthält 34 Feld- und Gartenobjekte. Das aktuelle Format begrenzt die Liste auf 200. Die begehbare Lichtung begrenzt sie zusätzlich. Belegungsprüfung und Regnersuche sind linear, die Validierung auf überlappende Felder ist quadratisch. Die Wegfindung verwendet eine Prioritätswarteschlange. Die Dateirotation muss mehrere vollständige Fassungen prüfen. Synchrone Plattenzugriffe können einen sichtbaren Bildwechsel verzögern. Das wird vor dem Regionsausbau erneut gemessen.

## Messplan

| Versuch | Ziel und Vergleich |
| --- | --- |
| Heutige Karte, dichtes Raster und schmale Wege | Zeit je Pfad, Arbeitsabbrüche, Neuberechnung pro Feld, vollständiger Tagesabschluss |
| Bis 100.000 Anbauobjekte und 1.000 Gebäude | Regionen in Zellen teilen, sichtbare Ausschnitte zeichnen, Wasser- und Nachbarschaftsabfragen indizieren |
| 5.000 Tiere und 500 Beschäftigte | Getrennte Intervalle für Nähe und Fernsimulation, Anzahl aktiver Routen, Wartelänge |
| 10.000 Warenarten und mehr als 100 Konkurrenten | Aggregierte Lager, Budgeterhaltung und Zeit je Marktabschluss über mehrere Standorte |
| Mindestens 50 Spieljahre | Dauer und Größe des Speicherns, Wiederherstellung, CPU, Speichergrenzen, Markterholung und reproduzierbare Verläufe |

Die Größen sind Testziele. Für den kleinen Hof liegt ein Lauf über 50 Jahre vor. Kein anderer Lastwert ist freigegeben. Vor jeder Optimierung denselben Seed und Eingabeverlauf mit und ohne Änderung ausführen. Für CPU, GPU, RAM, VRAM, Bildzeiten und Ladezeiten auf echten integrierten und dedizierten Windows-Grafikkarten Median sowie 95. und 99. Perzentil protokollieren. 60 FPS, 4K und die genannten RAM-Klassen bleiben Ziele.

Sobald Messwerte einen Engpass zeigen, zuerst ruhende Daten cachen, danach räumliche Abfragen und sichtbare Ausschnitte beschränken. Für Nebenläufigkeit stehen konsistente Kopien und feste Übernahmereihenfolge vor Threadzahl. Weitere Maßnahmen wie Sprite-Atlanten, Mehrfachzeichnung, Objektpools und Fernsimulation erst mit demselben Messfall vergleichen. Einzelwerte stehen in [BENCHMARKS.md](BENCHMARKS.md).
