# Prüfungen von Bloom Intelligence

[Architektur](AI_ARCHITECTURE.md) · [Spieltests und Prüfgrenzen](docs/Weitental2/TESTING.md) · [Prüfablauf](TESTING.md)

## Aktive 3D-Fassung

[Modulschnittstellen](native/TalTests/IntelligenceTests.cs), [Weltentscheidungen](native/TalTests/WorldMindTests.cs) und [Bedienwege](native/Tal/MindChecks.cs) prüfen. Bei Änderungen an Aufträgen und Verhandlungen auch Abbruch, veraltete Angebote, Laden während der Lieferung und doppelte Übergaben testen.

Für die [drei Gartenhilfen](native/TalTests/GardenAdviceTests.cs) prüft `Tal.Tests.dll --regen` die Modellanfragen über einen [lokalen HTTP-Prüfdienst](native/TalTests/GardenLoopback.cs). Der [Kernlauf](docs/Weitental2/Tests30/Natur/Kern.txt) deckt Trockenheit, Nässe, Sitzplatzwünsche, Tageswahl, Umleitung, doppelte Nachricht, Abbruch und unvollständige Ausgabe ab.

Die [entpackte EXE](docs/Weitental2/Tests30/Natur/Spiel.txt) verarbeitete im Test `--tal-bench --tal-reaktion` zehn synthetische Klicks. Während die Prüfantwort ausblieb, stellte das Spiel 130 Bilder dar. Nach dem Zeitlimit ließ sich die Dosis manuell ändern. Die Probe erfasst auch verspätete und ungültige Antworten. Sprachqualität und Rechenlast eines echten Modells bleiben offen. Bei absichtlich erschöpfter Speicherreserve wurde die lokale Anfrage abgewiesen. Die manuelle Bestätigung blieb erreichbar.

Die [Modellproben aus 0.2.0.28](docs/Weitental2/Tests28/Lokalmodell.txt) dokumentieren Ergebnisse unter Linux. Das bevorzugte Profil **Qwen4-35B-A3B** ist im [Windows-Starter](native/TalTests/Start-Modell.ps1) vorgesehen. Seine Ausführung unter Windows sowie CPU-, GPU- und Mischbetrieb zusammen mit dem Spiel sind offen. Bei fehlendem Modell, Zeitüberschreitung und ungültiger Auswahl die klassische Auswertung mitprüfen.

## Historische Dorfanfragen aus 0.2.0

Die Testgruppen K8, K10 und K11 stehen in [Program.cs](native/Checks/Program.cs). Der Aufruf erfolgt über `dotnet run --project native/Checks -c Release`.

- **K8** beginnt ohne Vorrat. Es darf keine Sonderanfrage entstehen. Nach Einlagerung von Tomaten müssen Ware und Budget bei einer Lieferung genau einmal sinken. Ein zweiter Klick muss den gesamten gespeicherten Zustand unverändert lassen. Die persönliche Pause verhindert den unmittelbaren Folgekontakt.
- **K10** vergleicht bei drei Startwerten einen durchgehenden Verlauf mit einem regelmäßig neu geladenen Verlauf. Wiederholbarkeit, nicht negative Bestände, mindestens eine Lieferung und die Größen der Historien werden geprüft. Die Ergebnisse stehen in [BENCHMARKS.md](BENCHMARKS.md).
- **K11** lädt die tatsächliche Referenzdatei 0.2.0 mit einer offenen Anfrage. Nach dem ersten Klick auf die Liefer-ID sind die letzte Tomate verbraucht und 236 Münzen vorhanden. Ein erneuter Klick wird abgewiesen.
- **Szene** zeigt einen Talboten aus dem realen Spielverlauf. Der Reiter Entscheidungen enthält Kandidaten, Sperrgründe und Losnummer. Ein Wechsel des Reiters erzeugt keinen weiteren Auftrag.

Offen bleiben Auswertungen über hunderte Startwerte, jede Spielweise, Nachfrageeinbrüche, seltene Mehrjahresereignisse und Ausstieg aus längeren Ketten. Gegenwärtig ist nur ein regionaler Ereignistyp vorhanden. Eine statistische Aussage über die Vielfalt späterer Geschichten wäre verfrüht.
