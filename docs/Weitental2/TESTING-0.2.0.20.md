# 0.2.0.20 · Wasser einteilen

14. Dezember 2026 · [Master](MASTER_CONCEPT.md) · [Vorversion](TESTING-0.2.0.19.md) · [Änderungsprüfung](../Hofgarten/Methoden-0.2.0.20.tsv)

## Entscheidungen im Spiel

Bei drei trockenen Radieschenbeeten ergaben sich zunächst 30 l. Zwei Beete nach Bedarf und eines mit 71 % als Untergrenze verbrauchten zusammen 18 l und erreichten 50, 80 und 50 %. Rein bedarfsgerecht genügten 15 l. Bei 6 l verfügbar und Ausgangsfeuchten von 0, 24 und 15 % versorgte die Sparrunde die letzten zwei Beete ausreichend. Die normale Reihenfolge hätte nur das erste ausreichend versorgt. Die übrigen Beete bleiben auf dem Hof. Wer ein bestimmtes Beet bevorzugt, kann die Reihenfolge selbst ändern.

Die [Kernprüfungen](Tests20/Build-und-Spieltests.txt) vergleichen Restwasser, reservierte Arbeit, Tagesgrenze, falsche Ziele, Laufweg, Zeit und Rücklesen. Die [Bedienprobe](Tests20/Spielablauf-Linux.txt) geht von der Werkzeugwahl über das Zurücksetzen des Entwurfs bis zur Wiederaufnahme beim Gießen. Die Ausgabe des Werkzeugs folgt dem Auftrag. Das Wasser wird beim Abschluss gebucht. Startbedingungen, Regenstation und Wurzelgaben für Bäume bleiben unverändert.

## Was kostet die Wasserersparnis?

[15 Läufe](Tests20/Wasser.jsonl) über je fünf Spieljahre, fünf Ausgangslagen mit je drei Zielen. Ein Beet, Radieschen und Möhren im Wechsel, Verkauf und jährliches Neuladen. Nachstellbar mit `dotnet run --project native/Tools/Langzeit -c Release -- 5 --wasser`. Beispiel für Seed 263 bei normalem Abstand ohne Kompost.

| Ziel | Wasser | Gießaufträge | Strecke während dieser Aufträge | Verkaufte Stück | Endbestand |
|---|---:|---:|---:|---:|---:|
| Bedarf | 813 l | 185 | 1.037 m | 111 | 1.154,07 € |
| 70 % | 881 l | 185 | 1.084 m | 111 | 1.154,07 € |
| Voll | 892 l | 99 | 1.154 m | 111 | 1.154,07 € |

Bedarf spart hier 79 l und 117 m, verlangt aber 86 zusätzliche Gießaufträge. Über alle fünf Ausgangslagen waren Endbetrag und Absatz jeweils gleich. Bei dichter Saat sparte der volle Vorrat in diesen Läufen keinen Auftrag ein. Die Ergebnisse gelten für dieses Wechselmodell. Komplexe gemischte Pflanzungen, Staunässe und ein mehrtägiger Optimierer bleiben offen.

## Technische Grenzen

Der [Windows-Export](Tests20/Windows-Archiv.txt) wurde unter Linux gebaut und auf Paketstruktur, Integrität und Dateigleichheit geprüft. Windows-Start, visuelle Abnahme, Eingaben am Gerät sowie RTX-Leistung bleiben offen. [Schaugarten](Tests20/Schaugarten.txt) und [Registerprüfungen](Tests20/Register.txt) haben eigene Nachweise. Die [Messreihen](GRAFIK.md) stammen aus Software-Rendering. Die vier wiederholten Rückkehrpunkte der [Wechselprobe](Tests20/Messung/Wechsel.jsonl) lagen bei rund 878, 1.498, 1.501 und 1.537 MiB Prozessspeicher, jeweils 554 Nodes und 19 Ressourcen. Alle 24 Proben hatten null verwaiste Nodes. Die Ursache des Speicheranstiegs bleibt offen.

Die [122 Ansichtspunkte](Tests20/Grafik-Linux.txt) liefen in Godot 4.5.1 mit OpenGL und festem Zeitschritt zur Bedienprüfung. Gemessen wurden aktive Ansichten und Zustandsübergänge. Eine menschliche Bewertung folgt separat. Die 288 freien Bildzeiten stammen aus vier getrennten Profilprozessen. Die ersten drei Profile und die Wechselprobe entstanden nach der Messumstellung vor der Gießänderung. Der erste Ultra-Prozess lieferte sechs Ansichten, beendete sich aber nicht zeitnah. Für die Auswertung wurde Ultra mit dem neuen Client erneut gestartet. Godot beendete sich mit Code 0. Der lokale Wayland-Testhelfer protokollierte beim Trennen der Verbindung einen Schreibfehler. Alle sechs Proben waren vollständig. Unterschiedliche Hintergrundlasten erlauben keine Aussage über den Geschwindigkeitsgewinn.

## Wiederholung und Gegenproben

[Freigabe](Tests20/Endkontrolle.txt) · [Quellprüfung](../../CODE_QUALITY.md) · [Gegenproben](Tests20/Gegenprobe.txt). Nach einem Wechsel der Ausführungsumgebung wurde der unterbrochene Gartenversuch bei identischem Git-Stand vollständig neu begonnen. Die vorher abgeschlossenen Prüfungen blieben erhalten.

Im wiederhergestellten Git-Projekt am Projektstamm mit Python 3.12 und .NET 8 den Befehl `python -B docs/Weitental2/Tests20/Gegenprobe.py` ausführen. Die Probe nutzt zwei temporäre Kopien der geprüften Git-Stände, erzeugt einen [echten alten Hofstand](Tests20/Alt019.bloomtal) mit sechs Gießaufträgen und vergleicht die SHA-256-Werte beim Laden sowie nach der Fortsetzung bis Tag 2. Beide Stände ergaben nach 60 Litern Verbrauch den gleichen gespeicherten Zustand. Andere Altstände sind damit nicht pauschal abgenommen.

Bei 240 reproduzierbaren Verteilungen von Feuchte und Wasser prüfte die unabhängige Suche je 64 Teilmengen. Der Vorschlag erreichte in jedem Fall die maximale Anzahl ausreichend versorgter Beete. 1.239 Gaben nach Speichern und Laden wurden nachgerechnet. In drei Fällen reichte der Vorrat für kein einziges Beet. Der Kern benötigte für den Vorschlag bei sechs Beeten im Median 1,52 ms und im 95. Perzentil 2,91 ms. UI und Rendering waren dabei nicht beteiligt.
