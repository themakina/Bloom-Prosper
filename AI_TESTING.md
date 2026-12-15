# Prüfungen von Bloom Intelligence

> Der historische Fachtext bleibt als Referenz erhalten. Für die laufende 3D-Fassung gelten [Master und Prioritäten](docs/Weitental2/MASTER_CONCEPT.md), [Architektur](docs/Weitental2/ARCHITECTURE.md) und [Migrationsbefunde](MIGRATION_MATRIX.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](docs/Weitental2/TESTING.md) und das [Prüfregister](FEATURE_REGISTRY.md).

Die Testgruppen K8, K10 und K11 stehen in [Program.cs](native/Checks/Program.cs). Der Aufruf erfolgt über `dotnet run --project native/Checks -c Release`.

- **K8** beginnt ohne Vorrat. Es darf keine Sonderanfrage entstehen. Nach Einlagerung von Tomaten müssen Ware und Budget bei einer Lieferung genau einmal sinken. Ein zweiter Klick muss den gesamten gespeicherten Zustand unverändert lassen. Die persönliche Pause verhindert den unmittelbaren Folgekontakt.
- **K10** vergleicht bei drei Startwerten einen durchgehenden Verlauf mit einem regelmäßig neu geladenen Verlauf. Wiederholbarkeit, nicht negative Bestände, mindestens eine Lieferung und die Größen der Historien werden geprüft. Die Ergebnisse stehen in [BENCHMARKS.md](BENCHMARKS.md).
- **K11** lädt die tatsächliche Referenzdatei 0.2.0 mit einer offenen Anfrage. Nach dem ersten Klick auf die Liefer-ID sind die letzte Tomate verbraucht und 236 Münzen vorhanden. Ein erneuter Klick wird abgewiesen.
- **Szene** zeigt einen Talboten aus dem realen Spielverlauf. Der Reiter Entscheidungen enthält Kandidaten, Sperrgründe und Losnummer. Ein Wechsel des Reiters erzeugt keinen weiteren Auftrag.

Offen bleiben Auswertungen über hunderte Startwerte, jede Spielweise, Nachfrageeinbrüche, seltene Mehrjahresereignisse und Ausstieg aus längeren Ketten. Gegenwärtig ist nur ein regionaler Ereignistyp vorhanden. Eine statistische Aussage über die Vielfalt späterer Geschichten wäre verfrüht.
