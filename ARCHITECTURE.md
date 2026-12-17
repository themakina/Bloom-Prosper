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

**Preiswege (Stand für BP-066.07).** Alle Verkaufswege gehen vom Tagespreis `Game.Price` in [Trading.cs](native/Core/Trading.cs) aus: Grundpreis × Nachfrage am Markt × Jahreszeit × Regenwetter × Knappheit im Tal × Angebot am Markt × Güte, einmal je Stück auf den Cent gerundet. `PriceSteps` zeigt dieselben Faktoren Schritt für Schritt. Darauf setzen die Wege eigene Faktoren: der Markt mit `Value` und sinkendem Preis je weiterem Stück, der Hofstand in [BuyerChoice.cs](native/TalCore/BuyerChoice.cs) mit gedeckeltem Nachfrageaufschlag, Vertrauen und Treue, das Feilschen in [NeighbourBid.cs](native/TalCore/NeighbourBid.cs) innerhalb des Gebots, die Haustür in [HouseholdBook.cs](native/TalCore/HouseholdBook.cs) mit den Prozentpunkten des Haushalts, Schausiegel, Schwerpunkt und Geschmack, Lieferungen in [Freight.cs](native/TalCore/Freight.cs) mit dem Anteil des Abnehmers je Stück, Anfragen und Lieferverträge über `RewardFor` in [Director.cs](native/Core/Director.cs) mit Güte, Aufschlag des Abnehmers und Beziehung, beim Vertrag zum Tag der Unterschrift festgeschrieben. Die [Kassenprognose](native/TalCore/CashForecast.cs) rechnet mit demselben Tagespreis. Wetter wirkt nur über die Knappheit im Tal aus den Wirkungsketten (`Scarcity` in [DrySpell.cs](native/TalCore/DrySpell.cs)). `Supply` am Markt zählt nur die eigenen Verkäufe. Sobald regionale Bestände oder Ernten anderer Betriebe in den Preis eingehen, muss dieser Bestand die Knappheit ersetzen und darf nicht zusätzlich wirken. Die Wege runden verschieden: je Stück, je Zeile oder je Lieferung. Die Messprobe `Routes` in [PriceTests.cs](native/TalTests/PriceTests.cs) vergleicht dieselbe Ware auf Markt, Haustür, Aufträgen und Lieferverträgen und zählt, wo Aufträge und Verträge vom Stückpreis der Güte abweichen (einzeln `Tal.Tests --preiswege`).

[Wasserlieferungen](native/TalCore/DrySpell.cs) verwenden die am Morgen gültige Brunnenregel. Der [Bestätigungsdialog](native/Tal/WellSupply.cs) teilt sich zwischen Hofbuch und Brunnen eine Preis- und Bestandsprüfung. [Schichten](native/TalCore/CrewWork.cs) und [Einstieg](native/TalCore/FirstSale.cs) beachten die gleiche Gerätereservierung. Das [Fenster Personal](native/Tal/StaffWindow.cs) liest Zeit, Lohnanteil und Sperrgrund aus derselben Prüfung, die auch die Vergabe entscheidet. Der [Ertragsvergleich](native/TalCore/PlantResponse.cs) berücksichtigt den Ausgangsertrag der gewählten Linie vor der zusätzlichen Trockenwirkung.

[Betriebsregeln](native/TalCore/FarmRules.cs) buchen nichts selbst. Gießen und Ernten laufen als Aufträge, die Wasserlieferung über die Bestätigung am Brunnen und eine Vertretung über dieselbe Buchung wie im Fenster Personal, Saat für die Einkaufsliste über dasselbe Speichern der Liste wie im Fachmarkt. Ein abgelehnter Befehl ändert nichts. Die [Betriebsübersicht](native/TalCore/FarmOverview.cs) und die [Ursachen je Beet](native/TalCore/BedCauses.cs) lesen nur und rechnen mit denselben Werten wie Wachstum, Ernte, Kasse und Liefervertrag.

Der ältere [2D-Client](native/Client) und die [frühere 3D-Grundlage](docs/Weitental/MASTER_CONCEPT.md) bleiben für historische Vergleiche erhalten. Für Windows gilt der [3D-Export](BUILD_WINDOWS.md).

[Frühere Fassung im Archiv](Historie/Dokumentation/ARCHITECTURE.md)
