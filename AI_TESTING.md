# Prüfungen von Bloom Intelligence

[Architektur](AI_ARCHITECTURE.md) · [Spieltests und Prüfgrenzen](docs/Weitental2/TESTING.md) · [Prüfablauf](TESTING.md)

## Aktive 3D-Fassung

[Modulschnittstellen](native/TalTests/IntelligenceTests.cs), [Weltentscheidungen](native/TalTests/WorldMindTests.cs) und [Bedienwege](native/Tal/MindChecks.cs) prüfen. Bei Änderungen an Aufträgen und Verhandlungen auch Abbruch, veraltete Angebote, Laden während der Lieferung und doppelte Übergaben testen.

Für die [drei Gartenhilfen](native/TalTests/GardenAdviceTests.cs) prüft `Tal.Tests.dll --regen` die Modellanfragen über einen [lokalen HTTP-Prüfdienst](native/TalTests/GardenLoopback.cs). Der [Kernlauf](docs/Weitental2/Tests30/Natur/Kern.txt) deckt Trockenheit, Nässe, Sitzplatzwünsche, Tageswahl, Umleitung, doppelte Nachricht, Abbruch und unvollständige Ausgabe ab.

Die [entpackte EXE](docs/Weitental2/Tests30/Natur/Spiel.txt) verarbeitete im Test `--tal-bench --tal-reaktion` zehn synthetische Klicks. Während die Prüfantwort ausblieb, stellte das Spiel 130 Bilder dar. Nach dem Zeitlimit ließ sich die Dosis manuell ändern. Die Probe erfasst auch verspätete und ungültige Antworten. Sprachqualität und Rechenlast eines echten Modells erfasst diese Probe nicht. Bei absichtlich erschöpfter Speicherreserve wurde die lokale Anfrage abgewiesen. Die manuelle Bestätigung blieb erreichbar.

Die [Modellproben aus 0.2.0.28](docs/Weitental2/Tests28/Lokalmodell.txt) dokumentieren Ergebnisse unter Linux. Der [Windows-Starter](native/TalTests/Start-Modell.ps1) wählt ab 48 GB Arbeitsspeicher **Qwen4-35B-A3B**, ab 16 GB **Gemma 4 12B** und darunter **Gemma 4 E2B**, das mit `-Profil Klein` auch auf größeren Rechnern startet. Ist der Rechner für ein von Hand gewähltes Modell zu klein, hält er vor dem Download an. Diese Auswahl prüft `pwsh -NoProfile -File native/TalTests/Startprofil-Test.ps1` ohne Netz, Modelldateien und Dienst, auch in Windows PowerShell 5.1. Die Grenzen von 16 und 48 GB sind aus Modellgröße, Spiel und System geschätzt und nicht auf solchen Rechnern gemessen. Für Gemma 4 E2B lädt das Skript genau die Datei, die unter Linux gemessen wurde (gleiche SHA-256), für Gemma 4 12B eine andere Quantisierung. Der Start unter Windows mit echtem Download sowie GPU- und Mischbetrieb zusammen mit dem Spiel sind offen. Den CPU-Betrieb neben dem Spiel unter Linux beschreibt der Abschnitt [Acht Bereiche und echtes Sprachmodell](#acht-bereiche-und-echtes-sprachmodell). Bei fehlendem Modell, Zeitüberschreitung und ungültiger Auswahl die klassische Auswertung mitprüfen.

## Acht Bereiche und echtes Sprachmodell

Seit 1.0.0.0. Die [Entscheidungen der acht Bereiche](native/TalTests/WorldDecisionTests.cs) prüft `Tal.Tests.dll --mind` mit vorgegebenen Antworten: Kandidaten, Grenzen, Buchung, Laden, Rückfall und defekte Spielstände je Bereich. Im Spiel geht `--tal-check --tal-mind` durch [Einstellungen, Tagesplanung, Talgeschehen und Gespräche](native/Tal/MindDeskChecks.cs). Beide Gruppen gehören zum Standardlauf.

Wie stark die Tagesentscheidungen der Welt die Wirtschaft verschieben, misst die [Balance-Messung](native/TalTests/BalanceTrials.cs) `--balance 12 56` mit den Varianten Talgeschehen (Kernwahl) und Talgeschehen mit Gegenmodell (eine Attrappe wählt bei jeder Rückfrage gegen den Spieler). Ergebnis und Deutung stehen in [Spielregeln und Balance](GAME_BALANCE.md#in-entwicklung-auf-main--wie-fühlt-sich-das-erste-jahr-an).

Der [Prüflauf mit echtem Modell](native/TalTests/RealModelTests.cs) braucht einen gestarteten `llama-server` und gehört deshalb nicht zum Standardlauf. Die Kennung hinter `--alias` muss der Kennung im Geräteprofil entsprechen.

```sh
llama-server --host 127.0.0.1 --port 8091 --alias gemma-4-12b-it --model <Datei.gguf> --ctx-size 4096 --parallel 1 --no-repack --poll 0 --n-gpu-layers 0 --no-webui --jinja --reasoning off --cache-ram 0
dotnet native/TalTests/bin/Release/net8.0/Tal.Tests.dll --real-model gemma-4-12b-it 8091 5
BLOOM_TAL_QA=$(mktemp -d) godot --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-modell=8091:gemma-4-12b-it
```

- **Kern.** 14 Szenarien für die sieben neuen Aktionen, jedes zweimal. Die Antwort muss eine erlaubte Alternative sein. Sie wird gebucht, gespeichert und geladen. Danach folgen die Rückfälle bei abgeschaltetem Dienst, an der CPU- und RAM-Grenze, ohne Dienst am Port, am Zeitlimit und bei Abbruch, jeweils mit bytegleichem Spielstand. Drei Höfe fragen gleichzeitig denselben Dienst. Zum Schluss laufen mehrere autonome Tage mit Speichern und Laden an jedem Abend. Die letzte Zahl im Aufruf ist die Zahl dieser Tage.
- **Kurzlauf.** Ein viertes Argument `kurz` fährt jedes Szenario einmal und duldet Ausfälle am Zeitlimit. Er ist für Modelle gedacht, die auf dem Prüfrechner an der Grenze laufen.
- **Spiel.** Die [Spielprobe](native/Tal/MindLiveChecks.cs) speichert das Geräteprofil im Fenster, wartet neben dem laufenden Spiel auf zwei Tagesentscheide, holt fünf Vergleiche der Tagesplanung und eine Aussprache vom Modell und nimmt die Freigabe wieder zurück. Danach vergleicht sie Kasse, Lager, Protokoll und Spielstand. Sie rechnet mit der echten Lastprüfung des Spiels, der Kernlauf mit einem festen freien Lastwert.

**Ergebnis unter Linux** · Das [Protokoll](docs/Weitental2/Tests31/Sprachmodell-Linux.txt) stammt von einem Rechner mit vier Prozessorkernen und 16 GB Arbeitsspeicher ohne Grafikkarte, mit llama.cpp b13346.

| Modell | Gültige Antworten im Kern | Antwortzeit im Kern | Autonome Tage | Spielprobe |
|---|---|---|---|---|
| Gemma 4 E2B, 3,2 GB | 28 von 28 | Median 3,1 s, höchstens 3,6 s | 6 Tage, 15 Rückfragen, 4 geändert, kein Rückfall | 8 von 8 beantwortet, Median 3,8 s |
| Gemma 4 12B, 6,7 GB | 28 von 28 | Median 24,2 s, höchstens 35,5 s | 5 Tage, 12 Rückfragen, 2 geändert, kein Rückfall | 8 von 8 beantwortet, Median 35,7 s, mit `--cache-ram 0` |
| Qwen4-35B-A3B, 35,2 GB | 14 von 14 im Kurzlauf | Median 31,3 s, höchstens 50,3 s | 1 Tag, 3 Rückfragen, 1 geändert, kein Rückfall | jede Anfrage gesperrt, Arbeitsspeicher knapp |

- **Auswahl.** Kein Modell wählte außerhalb der erlaubten Alternativen. 18 der 70 Antworten wichen von der Kernregel ab. Für 50 Antworten nennt die Probe eine Erwartung, alle 50 waren plausibel.
- **Gleichzeitige Höfe.** Drei Höfe fragten denselben Dienst. Gemma 4 E2B beantwortete alle drei in 8,9 s, Qwen4-35B-A3B in 33,2 s. Bei Gemma 4 12B kamen zwei Antworten in 60 s an, die dritte Anfrage fiel am Zeitlimit auf den Vorschlag des Kerns zurück.
- **Zwischenspeicher des Dienstes.** In der Voreinstellung legt `llama-server` jede Anfrage in einen Zwischenspeicher von bis zu 8 GiB. Nach den 47 Anfragen des Kernlaufs belegte der Dienst mit Gemma 4 12B 10,3 GiB, bei einer Modelldatei von 6,3 GiB. Das Spiel fand 410 MiB frei, sperrte jede Anfrage mit **Arbeitsspeicher knapp** und entschied selbst. Mit `--cache-ram 0` blieb der Bedarf gleich, 4512 MiB blieben frei und die Spielprobe lief durch. Das [Startskript](native/TalTests/Start-Modell.ps1) setzt die Option.
- **Qwen4-35B-A3B auf 16 GB.** Die Modelldatei belegt den Arbeitsspeicher schon nach dem Laden. Die Lastprüfung des Spiels sperrt jede Anfrage, mit und ohne Zwischenspeicher. Der Kernlauf mit festem freiem Lastwert zeigt, dass das Modell selbst gültig antwortet.
- **Grenzen.** Gemessen ist nur Linux ohne Grafikkarte. Im Container zählt der Dateicache der Modelldatei als belegter Arbeitsspeicher. Ob Windows genauso zählt, ist ungeprüft. Gemma 4 12B lief mit der Datei UD-Q4_K_XL und nicht mit der im Startskript festgelegten Datei q4_0. Das Startskript wurde nicht mit einem echten Download ausgeführt. Die Antworten sind einzelne Auswahlen, die Sprachqualität längerer Texte ist nicht bewertet.

**Einzeilige Antwort** · *(In Entwicklung auf main.)* Der Auftrag endet mit der Bitte, in einer Zeile ohne Leerzeichen zu antworten. Das JSON-Schema erlaubt Zeilenumbrüche und Einrückung. Gemma 4 E2B schrieb vorher jede Antwort über vier Zeilen, Gemma 4 12B die meisten, Qwen4-35B-A3B antwortete schon einzeilig. Das [zweite Protokoll](docs/Weitental2/Tests31/Modellantwort-Linux.txt) wiederholt den Kernlauf auf demselben Rechner mit derselben Einstellung des Dienstes.

| Modell | Gültig und einzeilig | Antwortzeit im Kern | Drei Höfe gleichzeitig | Autonome Tage |
|---|---|---|---|---|
| Gemma 4 E2B | 28 von 28 | Median 2,0 s statt 3,1 s | 3 Antworten in 5,6 s statt 8,9 s | 6 Tage, 15 Rückfragen, Median 1,9 s statt 3,1 s |
| Gemma 4 12B | 14 von 14 im Kurzlauf | Median 25,8 s, siehe unten | 3 Antworten in 48,7 s statt 2 in 60 s | 2 Tage, 6 Rückfragen, kein Rückfall, Median 19,2 s |

- **Vergleich am selben Auftrag.** Sieben aufgezeichnete Aufträge liefen direkt am Dienst mit `--cache-ram 0` einmal mit der bisherigen und einmal mit der neuen Schlussanweisung. Die Antwort sank bei Gemma 4 E2B von 26 auf 17 Token und von 3,3 auf 2,5 s, bei Gemma 4 12B von 26 auf 16 Token und von 27,9 auf 24,9 s. Bei Gemma 4 12B fiel die Erzeugung der Antwort von 9,5 auf 5,8 s, das Lesen des Auftrags mit rund 200 Token blieb bei 19 s. 13 von 14 Wahlen blieben gleich, die abweichende war bei der Verkaufstour frei wählbar.
- **Kernlauf von Gemma 4 12B.** Der Median ist nicht mit dem früheren Lauf vergleichbar. Damals las die zweite Runde jeden Auftrag aus dem Zwischenspeicher des Dienstes, der Kurzlauf hat keine zweite Runde.
- **Spielprobe neben dem laufenden Spiel.** Das [Messprotokoll zum Zwischenspeicher](docs/Weitental2/Tests31/Zwischenspeicher-Linux.txt) wiederholt die Spielprobe mit Gemma 4 12B zweimal, einmal mit `--cache-ram 0` und einmal mit 512 MiB. Beide Male beantwortete das Modell 8 von 8 Anfragen, im Median nach 30,5 und 25,5 s statt vorher 35,7 s. In beiden Läufen las der Dienst bei jeder Anfrage gleich viele Token, der Unterschied der Mediane ist Schwankung des Rechners.
- **Begrenzter Zwischenspeicher.** Ein Eintrag des Dienstes belegt mit Gemma 4 12B 137 bis 325 MiB, 512 MiB fassen also nur zwei bis drei Aufträge. In 34 Anfragen aus Spielprobe und Kurzlauf las der Dienst damit 6362 statt 6441 Token. Bei gleicher Tokenzahl schwankte die Lesezeit zwischen den beiden Läufen um bis zu 22 %. Das Startskript bleibt deshalb bei `--cache-ram 0`. Ein Speicher für alle Aktionen bräuchte mehrere GiB neben dem Spiel.
- **Grenzen.** Gemessen ohne Grafikkarte, dort überwiegt das Lesen des Auftrags. Mit Grafikkarte zählt die Antwortlänge stärker, das ist nicht gemessen. Zeiten aus verschiedenen Läufen weichen auf diesem Rechner um bis zu ein Fünftel voneinander ab.

**Kleines Profil** · *(In Entwicklung auf main.)* `Start-Modell.ps1 -Profil Klein` startet Gemma 4 E2B, auf Rechnern unter 16 GB auch ohne Angabe. Das [Prüfprotokoll des kleinen Profils](docs/Weitental2/Tests31/Kleinmodell-Linux.txt) wählt das Modell im Gerätefenster unter **Gemma 4 E2B IT** und nutzt dieselbe Datei wie das Skript. Neben dem laufenden Spiel beantwortete es 8 von 8 Anfragen, im Median nach 2,8 s, die zwei Tagesentscheide in 5,6 s. Im Kern waren 28 von 28 Antworten gültig und einzeilig, im Median nach 2,1 s. Drei Höfe bekamen ihre Antworten in 5,8 s. Sechs autonome Tage mit 15 Rückfragen liefen ohne Rückfall, der Spielstand mit dem Entscheidungsprotokoll wurde jeden Abend gespeichert und geladen.

Vor jedem Dienststart den Dateicache älterer Modelldateien leeren, sonst zählt er als belegter Arbeitsspeicher. Den Standardlauf mit vorgegebenen Antworten nach jeder Änderung wiederholen, den Lauf mit echtem Modell nach Eingriffen in Aufträge, Alternativen oder Lastprüfung.

## Historische Dorfanfragen aus 0.2.0

Die Testgruppen K8, K10 und K11 stehen in [Program.cs](native/Checks/Program.cs). Der Aufruf erfolgt über `dotnet run --project native/Checks -c Release`.

- **K8** beginnt ohne Vorrat. Es darf keine Sonderanfrage entstehen. Nach Einlagerung von Tomaten müssen Ware und Budget bei einer Lieferung genau einmal sinken. Ein zweiter Klick muss den gesamten gespeicherten Zustand unverändert lassen. Die persönliche Pause verhindert den unmittelbaren Folgekontakt.
- **K10** vergleicht bei drei Startwerten einen durchgehenden Verlauf mit einem regelmäßig neu geladenen Verlauf. Wiederholbarkeit, nicht negative Bestände, mindestens eine Lieferung und die Größen der Historien werden geprüft. Die Ergebnisse stehen in [BENCHMARKS.md](BENCHMARKS.md).
- **K11** lädt die tatsächliche Referenzdatei 0.2.0 mit einer offenen Anfrage. Nach dem ersten Klick auf die Liefer-ID sind die letzte Tomate verbraucht und 236 Münzen vorhanden. Ein erneuter Klick wird abgewiesen.
- **Szene** zeigt einen Talboten aus dem realen Spielverlauf. Der Reiter Entscheidungen enthält Kandidaten, Sperrgründe und Losnummer. Ein Wechsel des Reiters erzeugt keinen weiteren Auftrag.

Offen bleiben Auswertungen über hunderte Startwerte, jede Spielweise, Nachfrageeinbrüche, seltene Mehrjahresereignisse und Ausstieg aus längeren Ketten. Gegenwärtig ist nur ein regionaler Ereignistyp vorhanden. Eine statistische Aussage über die Vielfalt späterer Geschichten wäre verfrüht.
