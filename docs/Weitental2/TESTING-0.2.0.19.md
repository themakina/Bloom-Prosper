# Prüfbericht 0.2.0.19 · Schaugarten und sichere Hofstände

14. Dezember 2026 · [Master](MASTER_CONCEPT.md) · [Vorversion](TESTING-0.2.0.18.md) · [Interne Codeprüfung](../../CODE_QUALITY.md) · [Abschlussprotokoll](Tests19/Endkontrolle.txt)

| Prüfung | Aussage und Abgrenzung |
|---|---|
| [Spielablauf](Tests19/Spielablauf-Linux.txt) und [Bedienung](Tests19/Grafik-Linux.txt) | Godot auf Linux. Handstart, Wasser holen, Bestellen, Ernte, Markt, Speicherung unterwegs, Kamera, Eingabeschutz, sichtbare Fenster und Zustände. Tests mit fester Zeitbasis belegen keine Bildrate. |
| [Schaugarten](Tests19/Schaugarten.txt) | Menü, freier Zielplatz, Tageswechsel, erneutes Speichern, Ausgangshof intakt. Vier Profile und zwölf Einzelwerte, Rücknahme, Datei, Messfenster und JSON. |
| [Bildvergleich](GRAFIK.md) | 30 kurze Läufe aus dem Spiel, weitere 600 Bildzeiten auf Mittel. Automatisch abgeglichene Spielstände und interne Sichtprüfung. Native Vulkan-Gegenprobe fehlgeschlagen. Menschliche Beurteilung von Bewegung, Bediengefühl, Ton und Lesbarkeit bleibt offen. |
| [Spieltests](Tests19/Build-und-Spieltests.txt) · [Kern](Tests19/Bloom-Core.txt) | 98 OK-Zeilen der direkten TalTests und 11 der Kernprüfung. Mehrere betreffen denselben Spielablauf. [Aufrufmessung](Tests19/Messung/Abdeckung.json) getrennt lesen. |
| [Vier Fehlereinbauten](Tests19/Mutationen.txt) | Nur temporäre Kopien. Vorher muss die unveränderte Fassung bestehen. Die Proben müssen einen veralteten Stand, den Verlust der Sicherung, vertauschte Abschlüsse und die fehlende Umsatzsperre erkennen. |
| [Labor](Tests19/Labor.txt) | Sechs Profile mit 594 möglichen Gruppen im Gesamtprofil. Aktuell erneut ausgeführt wurden die Einstiegsstichprobe und die gezielten Jahresläufe unten. Die vollständige Vergleichsreihe bleibt [0.2.0.18](Betriebsvergleich.html). |
| [Gärten](Tests19/Garten.jsonl) · [Fruchtfolgen](Tests19/Anbau.jsonl) | Fünf und elf Durchgänge über je 100 Spieljahre mit jährlichem Laden. Fachwerte mit Vorversion verglichen. Keine hundertjährige Vollsimulation aller Personen, Unternehmen oder Grafikeffekte. |
| [Obstwiese](Tests19/Obstwiese.jsonl) · [Teich](Tests19/Teiche.jsonl) | Acht Obstversuche über je 25 Jahre und zwölf Teichversuche über je zehn Jahre. Auch Verkauf und Wiedereinstieg in die Teichsimulation geprüft. |
| [Bestandsgrößen](Tests19/Skala.jsonl) | Fünf Größen bis 100.000 Positionen mit fünf Stichproben pro Größe im Simulationskern. Keine Zusage für die entsprechende 3D-Welt. |
| [Register](Tests19/Register.txt) · [Bestandsdelta](Tests19/Vergleich.json) | 2.226 verbundene G/E-Quellen, 124 Themen und 71 Qualitätsabschnitte. Archivstatus und Freigabe bleiben getrennt. |
| [Windows-Archiv der Auslieferung](Tests19/Windows-Archiv.txt) · [PowerShell](Tests19/PowerShell.txt) | Export für Windows x64 und Strukturprüfung auf Linux. Zusätzlich separater Export für den Vergleich, daher gilt für das gelieferte ZIP die Prüfsumme im Windows-Archiv. PowerShell-Test mit Linux-Client. Windows-Start, Windows-Skript für den Bildvergleich, RTX und menschliche Freigabe stehen aus. |

Bei einem zweiten Windows-Export auf dem Prüfstand waren 196 von 199 Einträgen bytegleich. Die drei Bibliotheken mit unterschiedlichen Git-Kennungen wurden auf Methodensignaturen und Zwischencode verglichen. Alle 6.009 erfassten IL-Methoden stimmten überein. Eine bitidentische ZIP-Datei wird nicht behauptet.

Der erste vollständige Prüflauf stoppte im Labor. Die Messreihen wurden anhand der aktuellen Versionsnummer gesucht. Die vollständige Referenz liegt in Tests18. Das Labor bindet den Eingabestand jetzt ausdrücklich. Eine parallel zu einem erneuten Build gestartete Einzelprobe verwarf veränderte Eingaben. Für die Bewertung gilt der anschließende sequenzielle Durchlauf mit unverändertem Kern. Keine Prüfsperre wurde entfernt.
