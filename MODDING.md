# Inhaltsdaten und geplante Erweiterungen

> Der historische Fachtext bleibt als Referenz erhalten. Für die laufende 3D-Fassung gelten [Master und Prioritäten](docs/Weitental2/MASTER_CONCEPT.md), [Architektur](docs/Weitental2/ARCHITECTURE.md) und [Migrationsbefunde](MIGRATION_MATRIX.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](docs/Weitental2/MASTER_CONCEPT.md) und das [Prüfregister](FEATURE_REGISTRY.md).

Die gelieferte Version verwendet kuratierte Daten. Ein öffentlicher Mod-Lader oder ein Editor ist noch nicht verfügbar. Dateien aus fremden Quellen müssen zum Spielen nicht ausgeführt werden.

## Eigene Inhalte im Quellprojekt

Der Kern bindet [catalog.json](native/Core/catalog.json) ein. Er enthält Waren, Bedarfe, Objekte, Rezepte, Ziele, Gebäude, Käufer und den Referenzhof. Der Client verwendet dieselben Kennungen für die zugehörigen Texturen. Eine Änderung im Katalog benötigt einen Neubau.

Die erste Übernahme ist mit `node native/Tools/transfer.cjs` und dem Zusatzmodul `@napi-rs/canvas` nachvollziehbar. Sie liest `src/data.mjs`, `src/growth.mjs` und [buyers.json](native/Tools/buyers.json) und überschreibt die entsprechenden Daten und Zwischenbilder. Sie ist keine Voraussetzung für den Build. Vor einer erneuten Übernahme eigene Änderungen in Git sichern. Schriften liegen bereits im nativen Ressourcenverzeichnis.

Neue Käufer brauchen stabile IDs, gültige Waren, positive Gewichtungen, begrenzte Mengen und Budgets. Neue Waren benötigen alle vollständigen Lagereinträge und den Zustand im Markt. Eine neue Pflanze benötigt außerdem Bedarf, Saatbestand, Erntefolge, Pflanzenfamilie und passende Bilder. Die Prüfungen für frühere Spielstände müssen vor einer neuen Auslieferung eine ausdrückliche Migration abdecken.

## Spätere Schnittstelle

Ein Datenpaket soll Version, Abhängigkeiten, Namensraum und deklarative Inhalte angeben. Referenzen, rekursive Abhängigkeiten, Mengen, zulässige Pfade und Größenlimits vor dem Aktivieren gemeinsam prüfen. Bei einem Fehler bleibt die bisherige Inhaltsmenge aktiv. Fehlt beim Laden eine externe Definition, darf die Anwendung den Originalhof nicht überschreiben. Freie Skriptausführung wird für reine Inhaltsmods nicht vorausgesetzt.
