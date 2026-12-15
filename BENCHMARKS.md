# Messprotokoll

> 3D · 0.2.0.19 · [Bildzeiten und Hardwaregrenzen](docs/Weitental2/GRAFIK.md) · [Technische Messungen](CODE_QUALITY.md). Das Windows-Paket enthält Bildvergleich.ps1. GPU-Zeit, VRAM und Messungen auf beiden Referenzgeräten stehen aus.

## Messreihen 0.2.0.18 vom 14. Dezember 2026

[Versuchsbedingungen und Messwerte](docs/Weitental2/TESTING-0.2.0.18.md) · [Interaktiver Betriebsvergleich](docs/Weitental2/Betriebsvergleich.html) · [Plausibilitätsprüfung der Bildzeiten](native/Tools/bildmessung.py)

Das Kontrollprogramm rekonstruiert das arithmetische Mittel und die Bildrate aus jedem Einzelbild. Beim Rundflug umfasst das langsamste Prozent exakt ein Bild von hundert. Die Ortsprobe stellt drei Kameraabstände mit Blick auf den Markt oder vom Markt weg gegenüber. Bei jeder Drehung muss der Spielzustand nach gleicher Simulationsdauer dieselbe SHA-256-Prüfsumme haben.

> 3D · 0.2.0.18 · [Versuche und Rohdaten](docs/Weitental2/TESTING-0.2.0.18.md) trennen Katalogsuche, Kassenrechnung, Wegeprognose, Speichervorgänge und tatsächliche Bildzeiten. Die Wegeproben vor und nach der Optimierung prüfen auch die Erlöse und das Zeitbudget.

> Der historische Fachtext bleibt als Referenz erhalten. Für die laufende 3D-Fassung gelten [Master und Prioritäten](docs/Weitental2/MASTER_CONCEPT.md), [Architektur](docs/Weitental2/ARCHITECTURE.md) und [Migrationsbefunde](MIGRATION_MATRIX.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](docs/Weitental2/TESTING-0.2.0.18.md) und das [Prüfregister](FEATURE_REGISTRY.md).

Linux x64, .NET SDK 8.0.428, Release-Kern ohne Godot. Die Messung läuft in einer geteilten Arbeitsumgebung. Werte dienen dem Vergleich mit weiteren Durchläufen. Sie sind keine Mindestanforderungen.

## Kleiner Referenzhof

`dotnet run --project native/Checks -c Release -- --metrics` simuliert zuerst 180 Tage. Der Hof hat 34 Objekte und 112 archivierte Berichte. Nach acht Aufwärmläufen werden je 100 Messungen ausgeführt, beim Schreiben 30. Angegeben ist jeweils der Median.

| Vorgang | Millisekunden |
| --- | ---: |
| Prüfen, serialisieren und komprimieren | 0,924 |
| Dekomprimieren, lesen und prüfen aus dem Arbeitsspeicher | 1,555 |
| Speichern mit Dateirotation und Flush | 8,913 |
| Weg von links nach rechts um den Hühnerstall | 0,185 |
| Tageswechsel des ruhenden Hofs | 0,032 |

Die komprimierte Datei belegt 6.746 Byte. Der Arbeitssatz des gesamten Messprozesses am Ende beträgt 56,6 MiB. Der Wert enthält die .NET-Laufzeit. Lastspitzen und Grafikspeicher wurden hier nicht erfasst.

## Langzeitvergleich

Pro Startwert werden zwei gleiche Höfe 2.800 Tage bei 14 Tagen je Jahreszeit fortgeführt. Ein Hof wird alle 175 Tage aus seiner Sicherung wiederhergestellt. Das Szenario sammelt Eier, kauft Futter, füttert die Hennen, beliefert Käufer und verkauft Überschüsse. Die Größen und Zahl der Lieferungen beziehen sich auf einen Hof. Die Zeit umfasst beide.

| Startwert | Laufzeit in ms | Letzte Datei in Byte | Lieferungen |
| --- | ---: | ---: | ---: |
| 1 | 289,8 | 8.388 | 70 |
| 3741 | 364,5 | 8.292 | 70 |
| 82901 | 400,0 | 8.333 | 71 |

Alle Vergleiche endeten mit identischen komprimierten Daten in Jahr 51. Die Laufzeiten schwanken je nach Systemlast. Diese Prüfung betrifft die Stabilität des kleinen Hofes. Für Grafikkarten, größere Welten oder eine vollständig simulierte Wirtschaftsregion liegen keine entsprechenden Messreihen vor.
