# Architektur und Zuständigkeiten

[Arbeitsbeginn](PROJECT_STATUS.md) · [Entwicklungsregeln](DEVELOPMENT_STANDARDS.md) · [Fachliche Details nach Version](docs/Weitental2/ARCHITECTURE.md)

| Verantwortungsbereich | Einstieg |
| --- | --- |
| 3D-Spiel, Darstellung, Menüs und Eingabe | [native/Tal](native/Tal) · [Godot-Projekt](native/Tal/project.godot) |
| Spielwelt, Fachbefehle und dauerhafter Hofzustand | [native/TalCore](native/TalCore) · [Valley](native/TalCore/Valley.cs) · [Speichern](native/TalCore/ValleyStore.cs) |
| Gemeinsame Simulation | [native/Core](native/Core) · [Projektverweis](native/TalCore/Tal.Core.csproj) |
| Bloom Intelligence | [Module und Grenzen](native/TalCore/BloomModules.psv) · [Adapter](native/TalCore/BloomFramework.cs) · [Modellzugriff](native/TalCore/ModelAdvice.cs) |
| Spiel- und Kernprüfungen | [TalTests](native/TalTests) · [Checks](native/Checks) · [Werkzeuge](native/Tools) |
| Inhalte und Grafik | [Kataloge](docs/BloomContent/README.md) · [Grafik und Messverfahren](docs/Weitental2/GRAFIK.md) · [Lizenzen](native/Licenses) |
| Entwicklungsnachweise | [Registerquellen](docs/Hofgarten) · [Prüfablauf](TESTING.md) |

Fachbefehle validieren und buchen Änderungen am gemeinsamen Spielzustand. Oberfläche, Vorschau und optionale Modellvorschläge nutzen diese Befehle. Die [Browser-Vorschau](vorschau) hat einen getrennten Speicher.

Der ältere [2D-Client](native/Client) und die [frühere 3D-Grundlage](docs/Weitental/MASTER_CONCEPT.md) bleiben für historische Vergleiche erhalten. Für Windows gilt der [3D-Export](BUILD_WINDOWS.md).

[Frühere Fassung im Archiv](Historie/Dokumentation/ARCHITECTURE.md)
