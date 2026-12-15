# Kontrollierter Zufall und Meldungen

> Der historische Fachtext bleibt als Referenz erhalten. Für die laufende 3D-Fassung gelten [Master und Prioritäten](docs/Weitental2/MASTER_CONCEPT.md), [Architektur](docs/Weitental2/ARCHITECTURE.md) und [Migrationsbefunde](MIGRATION_MATRIX.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](docs/Weitental2/ARCHITECTURE.md) und das [Prüfregister](FEATURE_REGISTRY.md).

Der bisherige Zufallsstrom `rng` erzeugt Wetter, Unkraut, reguläre Aufträge und Nachfrage. Der Direktor verwendet ausschließlich `world.seed`. Beide arbeiten mit 32-Bit-Zuständen und derselben Fortschaltung über Multiplikator 1664525 und Summand 1013904223 modulo 2³². Der Anfangswert des Tals leitet sich über eine feste XOR-Maske aus dem Hofseed ab. Beim Import ist dafür der gespeicherte Marktstrom maßgeblich. Alle Zustände werden übernommen.

Die Simulation iteriert die Waren und Käufer in Katalogreihenfolge. Eine Änderung der Reihenfolge kann die Zuordnung eines Loses verändern. Daher müssen Inhaltsänderungen die Kompatibilitätsprüfungen durchlaufen. Kamerabewegungen, Animationen und Menüs verwenden keinen Spielzufall.

Der Talbote wählt die stärkste absolute Änderung eines A-Preises am Tageswechsel, die letzte Produktion, die Anzahl eingesammelter Produkte und die Wetterdaten. Bei gleichen Preisänderungen entscheidet die Reihenfolge der Waren. Ein Bericht ist eine Momentaufnahme. Verkäufe im Tagesverlauf verändern spätere Marktpreise, ohne den bereits erschienenen Morgenbericht umzuschreiben.

Noch offen sind unterschiedliche Schreibstimmen, mehrjährige Rückblicke und eine prozedurale Kartenerzeugung. Für neue Textvarianten stabile Ereignis- und Faktenkennungen mit sprachneutralen Parametern verwenden. Fehlende Fakten müssen zu einer kürzeren Nachricht führen.
