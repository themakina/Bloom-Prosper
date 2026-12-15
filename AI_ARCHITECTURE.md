# Bloom Intelligence · lokale Architektur

> Der historische Fachtext bleibt als Referenz erhalten. Für die laufende 3D-Fassung gelten [Master und Prioritäten](docs/Weitental2/MASTER_CONCEPT.md), [Architektur](docs/Weitental2/ARCHITECTURE.md) und [Migrationsbefunde](MIGRATION_MATRIX.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](docs/Weitental2/MASTER_CONCEPT.md) und das [Prüfregister](FEATURE_REGISTRY.md).

`IWorldDirector.Step(Game, Report)` bildet den Übergang von der abgeschlossenen Tagesbilanz zur nächsten Ausgabe des Talboten. Die Standardimplementierung im [Kern](native/Core/Director.cs) verwendet ausschließlich lokale Spielwerte. Ein Netzwerkzugang und ein Sprachmodell sind für alle Funktionen entbehrlich.

| Eingang | Auswertung | Ergebnis |
| --- | --- | --- |
| Waren und tatsächliche Ernte | Vorlieben, Menge, Budget, Pause und Gewicht | Keine oder eine freiwillige Anfrage |
| Ausgaben für Saatgut und Hofbedarf | Begrenzter Rückfluss an Käufer | Geänderte Käuferbudgets |
| Preisänderungen, Log und Wetter | Auswahl belegbarer Aussagen | Heutige Nachrichten |
| Erfolgreiche Belieferung | Einmalige Abbuchung und geschäftliche Beziehung | Chronikeintrag und veränderte künftige Gewichtung |

Die separate Klasse Region enthält den Zustand des Tals. Sie wird mit dem Hof gespeichert. Nur der Simulationskern verarbeitet verbindliche Lieferungen. Beim Öffnen der Zeitung wird keine neue Auswahl getroffen. Unter J zeigt „Entscheidungen“ die letzte Prüfung.

## Geplanter Ausbau

Der nächste Schritt trennt Kandidatenbildung, Bewertungsfunktion und validierte Wirkung für zusätzliche Ereignistypen. Jede vorgeschlagene Wirkung benennt beteiligte IDs, Voraussetzungen, Kosten und Alternativen. Entscheidung und Ausführung prüfen dieselbe Revisionsnummer. Ein veralteter Vorschlag verfällt. Mehrere Regionen erfordern stabile Sortierung, begrenzte Wartelisten und Fernsimulation.

Ein späteres lokales Sprachmodell darf freigegebene Fakten formulieren. Es erhält keine direkte Schreibmöglichkeit für Geld, Waren, Verträge, Preise oder Personen. Strukturierte Vorschläge müssten wie jede andere Absicht erneut durch den Kern. Bei fehlendem Modell, Zeitüberschreitung oder ungültiger Ausgabe bleibt der lokale Vorlagentext verfügbar. Modellwahl, Lizenz, Quantisierung und konkrete Laufzeit sind offen.
