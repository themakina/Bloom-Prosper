# Architektur und Zuständigkeiten

[Arbeitsbeginn](PROJECT_STATUS.md) · [Entwicklungsregeln](DEVELOPMENT_STANDARDS.md) · [Fachliche Details nach Version](docs/Weitental2/ARCHITECTURE.md)

| Verantwortungsbereich | Einstieg |
| --- | --- |
| 3D-Spiel, Darstellung, Menüs und Eingabe | [native/Tal](native/Tal) · [Godot-Projekt](native/Tal/project.godot) |
| Spielwelt, Fachbefehle und dauerhafter Hofzustand | [native/TalCore](native/TalCore) · [Valley](native/TalCore/Valley.cs) · [Speichern](native/TalCore/ValleyStore.cs) |
| Gemeinsame Simulation | [native/Core](native/Core) · [Projektverweis](native/TalCore/Tal.Core.csproj) |
| Fachsysteme im Kern | [Personal](native/TalCore/Workforce.cs) · [Schichten](native/TalCore/CrewWork.cs) · [Betriebsrechnung](native/TalCore/Enterprise.cs) · [Wirkungsketten](native/TalCore/DrySpell.cs) · [Züchtung](native/TalCore/Breeding.cs) · [Fachmarkt](native/TalCore/SupplyChain.cs) · [Hofchronik](native/TalCore/Chronicle.cs) · [Betriebsregeln](native/TalCore/FarmRules.cs) · [Übersicht](native/TalCore/FarmOverview.cs) · [Ursachen](native/TalCore/BedCauses.cs) |
| Bloom Intelligence | [Module und Grenzen](native/TalCore/BloomModules.psv) · [Adapter](native/TalCore/BloomFramework.cs) · [Modellzugriff](native/TalCore/ModelAdvice.cs) |
| Spiel- und Kernprüfungen | [TalTests](native/TalTests) · [Checks](native/Checks) · [Werkzeuge](native/Tools) |
| Inhalte und Grafik | [Kataloge](docs/BloomContent/README.md) · [Grafik und Messverfahren](docs/Weitental2/GRAFIK.md) · [Lizenzen](native/Licenses) |
| Entwicklungsnachweise | [Registerquellen](docs/Hofgarten) · [Prüfablauf](TESTING.md) · [Prüflauf nach einer Änderung](TESTING.md#prüflauf-nach-einer-änderung-am-spiel) |

Welche Datei zu welcher BP-Nummer gehört, nennen die [Dateizuständigkeiten](docs/Hofgarten/Bereiche.psv), `python3 -B native/Tools/arbeitsplan.py <Nummer> --json` listet sie je Thema.

Fachbefehle validieren und buchen Änderungen am gemeinsamen Spielzustand. Oberfläche, Vorschau und optionale Modellvorschläge nutzen diese Befehle. Die [Browser-Vorschau](vorschau) hat einen getrennten Speicher.

## Wie bleiben Preis und Bestand konsistent?

[Gebote am Hofstand](native/TalCore/BuyerChoice.cs) begrenzen zuerst den Nachfrageaufschlag. Vertrauen und Treue kommen danach je einmal hinzu. Die Zusage bindet die Faktoren an die Übergabe. [Aufträge](native/TalCore/Activity.cs) und [Lieferungen](native/TalCore/Freight.cs) lösen über dieselbe [Kassenübergabe](native/TalCore/TillQueue.cs) nur die Reservierungen des wechselnden Haushalts. Die [Ladeprüfung](native/TalCore/SnapshotRules.cs) vergleicht beide Auftragsseiten.

[Wasserlieferungen](native/TalCore/DrySpell.cs) verwenden die am Morgen gültige Brunnenregel. Der [Bestätigungsdialog](native/Tal/WellSupply.cs) teilt sich zwischen Hofbuch und Brunnen eine Preis- und Bestandsprüfung. [Schichten](native/TalCore/CrewWork.cs) und [Einstieg](native/TalCore/FirstSale.cs) beachten die gleiche Gerätereservierung. Das [Fenster Personal](native/Tal/StaffWindow.cs) liest Zeit, Lohnanteil und Sperrgrund aus derselben Prüfung, die auch die Vergabe entscheidet. Der [Ertragsvergleich](native/TalCore/PlantResponse.cs) berücksichtigt den Ausgangsertrag der gewählten Linie vor der zusätzlichen Trockenwirkung.

[Betriebsregeln](native/TalCore/FarmRules.cs) buchen nichts selbst. Gießen und Ernten laufen als Aufträge, die Wasserlieferung über die Bestätigung am Brunnen und eine Vertretung über dieselbe Buchung wie im Fenster Personal. Ein abgelehnter Befehl ändert nichts. Die [Betriebsübersicht](native/TalCore/FarmOverview.cs) und die [Ursachen je Beet](native/TalCore/BedCauses.cs) lesen nur und rechnen mit denselben Werten wie Wachstum, Ernte und Kasse.

Der ältere [2D-Client](native/Client) und die [frühere 3D-Grundlage](docs/Weitental/MASTER_CONCEPT.md) bleiben für historische Vergleiche erhalten. Für Windows gilt der [3D-Export](BUILD_WINDOWS.md).

[Frühere Fassung im Archiv](Historie/Dokumentation/ARCHITECTURE.md)
