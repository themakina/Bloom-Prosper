# Bloom & Prosper im Quellcode kennenlernen

[Projektstand](../../PROJECT_STATUS.md) · [Dateiverzeichnis](Dateien.tsv) · [Architektur](../../ARCHITECTURE.md) · [Testablauf](../../TESTING.md) · [Dokumentation](../README.md)

## Welcher Ordner hat welche Aufgabe?

Für das Spiel sind drei Stellen besonders wichtig. [Core](../../native/Core) berechnet Grundwerte wie die Erntemenge. [TalCore](../../native/TalCore) prüft, welche Arbeit auf diesem Hof möglich ist, und verbucht die Ernte. [Tal](../../native/Tal) nimmt den Klick entgegen und zeigt die Wirkung. In Godot öffnest du [project.godot](../../native/Tal/project.godot).

| Wenn du … | Fang hier an |
| --- | --- |
| wissen willst, was du spielen kannst | [Spielumfang von A bis Z](../../SPIELUMFANG.md) und [Spieltipps](../Weitental2/SPIELTIPPS.md) |
| einen falschen Preis untersuchst | [Handelsregeln](../../native/Core/Trading.cs), [Preiswege](../../native/TalCore/PriceRoutes.cs) und [Preisproben](../../native/TalTests/PriceTests.cs) |
| die lokale KI verstehen willst | [Modulverzeichnis](../../native/TalCore/BloomModules.psv), [Modellzugriff](../../native/TalCore/LocalReasoning.cs) und [Modellprüfungen](KI-Pruefungen.md) |
| den nächsten Entwicklungsschritt suchst | [Projektstand](../../PROJECT_STATUS.md), [Roadmap](../../ROADMAP.md) und [Anforderungsregister](../../Anforderungsregister.html) |
| eine einzelne Datei suchst | [Dateiverzeichnis](Dateien.tsv) oder die [lokale Quellansicht](#den-ersten-arbeitstag-beginnen) |

Die Pfade beginnen im Projektstamm. Dort stehen auch die [Projektregeln](../../AGENTS.md), der [Entwicklungsstandard](../../DEVELOPMENT_STANDARDS.md), die [Bauanleitung für Windows](../../BUILD_WINDOWS.md) und die [Prüfbefehle](../../TESTING.md).

### Spiel und Simulation

| Ordner | Aufgabe |
| --- | --- |
| [`native`](../../native) | Das native Spiel, seine C#-Bibliotheken, Tests und Werkzeuge. Directory.Build.props legt gemeinsame Einstellungen für die .NET-Projekte fest. |
| [`native/Core`](../../native/Core) | Grundregeln für den Hof. Planting.cs berechnet die Aussaat, Cultivation.cs Wachstum und Ertrag, Trading.cs den Handel und Euro.cs die Geldbeträge. catalog.json enthält Grunddaten. |
| [`native/TalCore`](../../native/TalCore) | Verbindet die Grundregeln mit dem konkreten Hof. Hier laufen Zeit, Wetter, Personal, Wege, Lager, Bau, Dorf, Verträge und Buchungen zusammen. ValleyStore.cs speichert und lädt Höfe. Hier liegen auch die Entscheidungsregeln von Bloom Intelligence. |
| [`native/TalCore/Flora`](../../native/TalCore/Flora) | Botanische Fachdaten. Kulturen.json enthält Kulturprofile. Namen, Pflanzengruppen, Mechaniken und Belege sind in getrennten Tabellen miteinander verknüpft. |
| [`native/TalCore/Inhalte`](../../native/TalCore/Inhalte) | Maschinenlesbare Inhaltskataloge für das Spiel, etwa Saatgut, Berufe, Baustoffe und Rezepte. Tal.Core.csproj bettet die JSON-Dateien ein. Eine Katalogkarte allein belegt noch keine spielbare Funktion. |
| [`native/TalCore/Klang`](../../native/TalCore/Klang) | Erzeugt Musik und Geräusche aus Code. Songbook.cs enthält Stücke, Foley.cs die Geräuschgestaltung und Synth.cs die Klangerzeugung. |
| [`native/Tal`](../../native/Tal) | Das in Godot zu öffnende Projekt. project.godot startet die Anwendung. Main.cs verbindet die Spielwelt mit Eingaben, Kamera, 3D-Darstellung, Fenstern und Ton. Hier stehen auch Prüfungen, die den echten Bedienweg benötigen. |
| [`native/Licenses`](../../native/Licenses) | Lizenztexte und Hinweise zu Godot, .NET, Schriften und Poly Haven für die Weitergabe des Spiels. |

### Grafik und Modelle

Die unten einzeln aufgeführten Modelle unter `native/Tal/Haven/` haben jeweils eigene Materialbilder. Öffne den jeweiligen Ordner über den Modellnamen oder gehe mit „Texturen“ direkt zu den Bildern.

| Ordner | Aufgabe |
| --- | --- |
| [`native/Tal/Art`](../../native/Tal/Art) | Schriften, Symbole für Menüs und Werkzeuge sowie Gartenformen.bpm mit den für das Spiel vorbereiteten Pflanzenformen. |
| [`native/Tal/Surfaces`](../../native/Tal/Surfaces) | Gemeinsam verwendete Oberflächenbilder, etwa für Erde, Gras, Rinde und Wege. Farb-, Normalen- und Rauheitskarten bestimmen, wie das Material im Licht aussieht. |
| [`native/Tal/Haven`](../../native/Tal/Haven) | Übernommene Poly-Haven-Modelle und Himmelsbilder. Katalog.psv ordnet Bilder und Modelle ihrem Einsatzort, ihrer Quelle und Lizenz zu. |
| [`Sky`](../../native/Tal/Haven/Sky) | HDR-Himmelsbilder für klare, teilweise bewölkte und bedeckte Umgebungen. Die Wetterberechnung liegt im Spielkern. |
| [`barrel_03`](../../native/Tal/Haven/barrel_03) · [Texturen](../../native/Tal/Haven/barrel_03/textures) | 3D-Modell „Fass“ für die Darstellung im Lagerregal. Die Modelldatei verweist auf die Bilder im eigenen Texturordner. |
| [`fern_02`](../../native/Tal/Haven/fern_02) · [Texturen](../../native/Tal/Haven/fern_02/textures) | 3D-Modell „Farn“ für die Darstellung unter Bäumen und am Wasser. Die Modelldatei verweist auf die Bilder im eigenen Texturordner. |
| [`garden_hose_wall_mounted_01`](../../native/Tal/Haven/garden_hose_wall_mounted_01) · [Texturen](../../native/Tal/Haven/garden_hose_wall_mounted_01/textures) | 3D-Modell „Wandschlauch“ für die Darstellung außen an der Lagerhalle. Die Modelldatei verweist auf die Bilder im eigenen Texturordner. |
| [`planter_pot_clay`](../../native/Tal/Haven/planter_pot_clay) · [Texturen](../../native/Tal/Haven/planter_pot_clay/textures) | 3D-Modell „Tontopf“ für die Darstellung im Verkaufsbereich und im Garten. Die Modelldatei verweist auf die Bilder im eigenen Texturordner. |
| [`rusted_spade_01`](../../native/Tal/Haven/rusted_spade_01) · [Texturen](../../native/Tal/Haven/rusted_spade_01/textures) | 3D-Modell „Spaten“ für die Darstellung im Werkzeugregal und beim Einkauf. Die Modelldatei verweist auf die Bilder im eigenen Texturordner. |
| [`watering_can_metal_01`](../../native/Tal/Haven/watering_can_metal_01) · [Texturen](../../native/Tal/Haven/watering_can_metal_01/textures) | 3D-Modell „Metallgießkanne“ für die Darstellung an der Ausgabe. Die Modelldatei verweist auf die Bilder im eigenen Texturordner. |
| [`wooden_crate_01`](../../native/Tal/Haven/wooden_crate_01) · [Texturen](../../native/Tal/Haven/wooden_crate_01/textures) | 3D-Modell „Holzkiste“ für die Darstellung im Lagerregal. Die Modelldatei verweist auf die Bilder im eigenen Texturordner. |

### Prüfungen und Werkzeuge

| Ordner | Aufgabe |
| --- | --- |
| [`native/Checks`](../../native/Checks) | Eigenes Prüfprogramm für die Grundregeln von Bloom.Core. Liest ältere Referenzhöfe und prüft unter anderem die Vergleichbarkeit der Ergebnisse. |
| [`native/TalTests`](../../native/TalTests) | Automatische Tests der Hofsimulation, Spielstandkompatibilität und Abläufe. Build-Weitental.ps1 erstellt das Windows-Paket, Test-Weitental.ps1 prüft es und Start-Modell.ps1 richtet den optionalen Modelldienst ein. |
| [`native/TalTests/Fixtures`](../../native/TalTests/Fixtures) | Fest definierte Testhöfe für Laden, Speichern, Migration und unterbrochene Tätigkeiten wie Aussaat, Ernte oder Marktweg. Diese Dateien sind reproduzierbare Testeingaben. |
| [`native/Tools`](../../native/Tools) | Werkzeuge für Wartung und Qualität. arbeitsplan.py findet betroffene Anforderungen, registry.py erzeugt das Register, quellblick.py erschließt die Quellen und einzelnachweis.sh protokolliert einen Prüflauf. |
| [`native/Tools/Anbauprobe`](../../native/Tools/Anbauprobe) | Misst einen Wachstumsschritt an künstlich vorbereiteten Beetbeständen verschiedener Größe. Wege und 3D-Darstellung bleiben dabei außen vor. |
| [`native/Tools/Betriebsvergleich`](../../native/Tools/Betriebsvergleich) | Bereitet Vergleichsdaten von Höfen auf und erzeugt den interaktiven Betriebsvergleich in der Dokumentation. Enthält dessen Darstellung und Tests. |
| [`native/Tools/Blender`](../../native/Tools/Blender) | Bearbeitbare 3D-Quelle Gartenformen.blend und Python-Werkzeug für Pflanzenformen. Die für Godot aufbereiteten Daten liegen unter Tal/Art. |
| [`native/Tools/Klangprobe`](../../native/Tools/Klangprobe) | Erzeugt getrennte Hörproben und misst Pegel und Dauer einzelner Stücke, Klangschichten und Umgebungsgeräusche. |
| [`native/Tools/Langzeit`](../../native/Tools/Langzeit) | Simuliert einen kleinen Hof mit einem Beet über viele Spieljahre, wahlweise mit Wasserprobe. Der Lauf erlaubt Aussagen zu diesem Hof, eine große Welt mit vielen Betrieben braucht eigene Messungen. |
| [`native/Tools/Lieferprobe`](../../native/Tools/Lieferprobe) | Misst, wie schnell die Lieferplanung unterschiedlich große Warenmengen verarbeitet. Die Probe nutzt dafür die reguläre Planungslogik ohne Grafik. |
| [`native/Tools/Methoden`](../../native/Tools/Methoden) | Analysiert den C#-Code mit Roslyn. Erfasst Methoden, Struktur und Codezeilen und unterstützt den Vergleich verschobener oder geänderter Funktionen. |
| [`native/Tools/Methoden/Referenzen`](../../native/Tools/Methoden/Referenzen) | Vergleichstabellen für bekannte Änderungen an Methoden, Datentypen und Prüfungen. Sie helfen, Umbenennungen und Verschiebungen von echten Funktionsverlusten zu unterscheiden. |
| [`native/Tools/Teichlabor`](../../native/Tools/Teichlabor) | Vergleicht Fischteiche mit verschiedenen Aufteilungen und Schilf bei gleichen Ausgangsbedingungen, Wetter und Investitionsmitteln. |
| [`native/Tools/Wegprobe`](../../native/Tools/Wegprobe) | Prüft die Wegfindung mit festgelegten Höfen und Referenzstrecken. Vergleichstabellen machen geänderte Wege nachvollziehbar. |
| [`tests`](../../tests) | Gemeinsame Testdaten für die Kompatibilität der Grundsimulation. Der ausführbare Prüfcode liegt in native/Checks. |
| [`tests/fixtures`](../../tests/fixtures) | Drei ältere Referenzstände als JSON oder .bloom. Bloom.Checks kopiert sie zur Ausführung in sein Ausgabeverzeichnis. |

### Browser und Vorschau

| Ordner | Aufgabe |
| --- | --- |
| [`vorschau`](../../vorschau) | Die im Browser spielbare Vorschau. build.py bereitet dafür eine eigene Kopie der benötigten Quellen vor, baut WebAssembly und führt die Webtests aus. |
| [`vorschau/app`](../../vorschau/app) | C#-Anbindung für den Browser. Program.cs stellt der Weboberfläche ausgewählte Funktionen des gemeinsamen Hofkerns über WebAssembly bereit. |
| [`vorschau/browser`](../../vorschau/browser) | Prüft Vorschau und Quellblick im Browser. Die Paketdateien legen die dafür benötigten JavaScript-Abhängigkeiten fest. |
| [`vorschau/export`](../../vorschau/export) | Hilfen für den Export von 3D-Modellen und die Textverarbeitung in der Browserfassung. |
| [`vorschau/tests`](../../vorschau/tests) | Automatisierte JavaScript-Tests für Bedienfolgen und das Zusammenspiel von Weboberfläche und Spielkern. |
| [`vorschau/web`](../../vorschau/web) | Sichtbare Browseroberfläche mit HTML, CSS, Schriften und JavaScript. scene.js zeichnet die Szene, live.js verbindet sie mit den Spielaktionen. |

### Konzepte und Register

| Ordner | Aufgabe |
| --- | --- |
| [`docs`](../../docs) | Fachliche Aufträge, Konzepte, Spielhilfen, Entwicklerwissen und Nachweise. README.md führt nach Themen zu den passenden Quellen. |
| [`docs/BloomContent`](../../docs/BloomContent) | Fachrahmen, Quellen und lesbare Übersichten der Inhaltskataloge. Hier lässt sich nachschlagen, wie ein Eintrag eingeordnet und geprüft wird. |
| [`docs/Entwicklung`](../../docs/Entwicklung) | Arbeitsanleitungen für Code, Architektur, Katalogpflege, Gestaltung, KI, Spielstände und Hofleben. Dateien.tsv ordnet jede versionierte Datei ihrer Aufgabe zu. |
| [`docs/Hofgarten`](../../docs/Hofgarten) | Verbindliche Quellen des Anforderungsregisters. Anforderungen.psv und Funktionen.psv beschreiben Ziele und Umfang, Prioritaeten.psv die Reihenfolge, KI.psv die Modellanbindung und Nachweise.psv sowie Pruefstand.json die Prüfgrundlage. |
| [`docs/Hofgarten/Archiv`](../../docs/Hofgarten/Archiv) | Festgehaltene Registerentscheidungen und Vergleichsdaten für die Rückverfolgung älterer Anforderungen. Aktuelle Änderungen gehören in die Registerquellen eine Ebene höher. |
| [`docs/Weitental2`](../../docs/Weitental2) | Master-Konzept, Regeln für Bedienung und Grafik, Botanik, Spieltipps und technische Prüfdokumentation der 3D-Fassung. |
| [`docs/Weitental2/Freigaben`](../../docs/Weitental2/Freigaben) | Prüfnachweise der Windows-Ausgaben mit Quellstand, GitHub-Prüflauf, Größe und Prüfsumme. Die herunterladbaren Pakete liegen bei den GitHub Releases. |
| [`docs/vision`](../../docs/vision) | Grafische Zielvorlage für die Benutzeroberfläche. Sie dient als Gestaltungsreferenz, den tatsächlichen Bildschirm zeichnet Godot. |

### Referenzdaten und Messungen

| Ordner | Aufgabe |
| --- | --- |
| [`docs/Weitental2/Tests18`](../../docs/Weitental2/Tests18) | Referenzprotokolle zu Anbau, Dorf, Buchungen und Leistung. Sie liefern feste Vergleichswerte für wiederholbare Prüfungen. |
| [`docs/Weitental2/Tests18/Laufzeiten`](../../docs/Weitental2/Tests18/Laufzeiten) | Messreihen für einzelne Spieljahre. Sie helfen, die Entwicklung des Zeitbedarfs über längere Spielverläufe zu vergleichen. |
| [`docs/Weitental2/Tests18/Messung`](../../docs/Weitental2/Tests18/Messung) | Daten zur Prüfabdeckung, Bildkontrolle, Lieferplanung und weiteren Vorher-Nachher-Vergleichen. |
| [`docs/Weitental2/Tests18/Messung/Parallel`](../../docs/Weitental2/Tests18/Messung/Parallel) | Zwei getrennte Messprofile für den Vergleich paralleler Läufe. |
| [`docs/Weitental2/Tests18/Von0217`](../../docs/Weitental2/Tests18/Von0217) | Datei-, Daten- und Methodenvergleich mit dem Referenzstand 0.2.0.17 für die Kontrolle des Funktionsbestands. |
| [`docs/Weitental2/Tests19`](../../docs/Weitental2/Tests19) | Sammelt Messdaten zum Laden, zu Szenenwechseln und zur Bilddarstellung. Die Daten stehen im Unterordner Messung. |
| [`docs/Weitental2/Tests19/Messung`](../../docs/Weitental2/Tests19/Messung) | Bildvergleiche, Lade- und Wechselprotokolle sowie Tabellen zur Prüfabdeckung. |
| [`docs/Weitental2/Tests19/Messung/Mittel100`](../../docs/Weitental2/Tests19/Messung/Mittel100) | Sechs Messprofile für Start, Garten, Dorf, Region, Ufer und Abend. Gleiche Szenen lassen sich getrennt vergleichen. |
| [`docs/Weitental2/Tests23`](../../docs/Weitental2/Tests23) | Referenzhöfe für den Wiedereinstieg an verschiedenen Stationen des Einkaufs und Transports. |
| [`docs/Weitental2/Tests23/Alt022`](../../docs/Weitental2/Tests23/Alt022) | Sieben gespeicherte Zwischenstände aus 0.2.0.22, etwa an der Kasse, während der Fahrt und beim Entladen. |
| [`docs/Weitental2/Tests29`](../../docs/Weitental2/Tests29) | Prüfdaten zur Übernahme des eingerichteten Schaugartens. |
| [`docs/Weitental2/Tests29/Referenz28`](../../docs/Weitental2/Tests29/Referenz28) | Schaugarten.bloomtal als festgelegter Referenzhof aus 0.2.0.28 für Kompatibilitätsprüfungen. |
| [`docs/Weitental2/Tests31`](../../docs/Weitental2/Tests31) | Protokolle der automatischen Prüfläufe, darunter die Linux-Prüfung für 1.4.0.0. Welcher Lauf maßgeblich ist, steht in docs/Hofgarten/Pruefstand.json. |
| [`docs/Weitental2/Tests31/Messung`](../../docs/Weitental2/Tests31/Messung) | Vergleich von Bildzeiten und Rückkehr in sechs Ansichten bei gleichem Hofzustand und gleicher Kamera. |
| [`docs/Weitental2/Tests31/Natur`](../../docs/Weitental2/Tests31/Natur) | Vergleichsdaten und Laufprotokolle zu Naturdarstellung, Licht, Kameras und Leistung. |

### GitHub und Archiv

| Ordner | Aufgabe |
| --- | --- |
| [`.github`](../../.github) | Projektkonfiguration für GitHub. Die ausführbaren Automatisierungen stehen unter workflows. |
| [`.github/workflows`](../../.github/workflows) | GitHub Actions. pruefung.yml prüft Änderungen unter Linux, Windows und im Browser. windows-paket.yml automatisiert den Windows-Paketbau. |
| [`Historie`](../../Historie) | Git-Archiv, Zuordnung der ursprünglichen Quellstände und Anleitung zur Wiederherstellung. Diese Dateien halten den Anschluss an die frühere Projektgeschichte nachvollziehbar. |
| [`Historie/Dokumentation`](../../Historie/Dokumentation) | Wegweiser zu festgehaltenen Anleitungen und früheren Spielprojekten, die für gezielte Vergleiche gebraucht werden. |

### Was entsteht erst auf deinem Rechner?

- **`.git/`** enthält den lokalen Git-Verlauf und die Verweise auf Branches und Tags. **`.github/`** enthält die gemeinsam eingecheckten Einstellungen für GitHub.
- **`bin/` und `obj/`** entstehen beim Übersetzen der .NET-Projekte. Godot legt importierte Ressourcen und Zwischendaten unter **`native/Tal/.godot/`** ab. Die neben den Quellen eingecheckten `.uid`- und `.import`-Dateien gehören dagegen zum Projekt.
- **`dist/`** dient lokalen Ausgaben wie `Quellblick.html`. **`node_modules/`** enthält installierte JavaScript-Abhängigkeiten, **`__pycache__/`** den Python-Cache.
- **`user://Welten`** ist der Spielstandordner im Benutzerdatenbereich von Godot. Deine eigenen Höfe und die optionalen `.gguf`-Modelle bleiben außerhalb des Git-Bestands. Die mitgelieferten Testhöfe dienen ausschließlich der Wiederholbarkeit von Prüfungen.

[Zurück zur Dokumentation](../README.md) · [Eine bestimmte Datei finden](Dateien.tsv)

## Zu einer Aufgabe springen

Mit `python3 -B native/Tools/arbeitsplan.py --fokus BP-066.05` siehst du den Spielweg, den offenen Abnahmeschritt und die zugeordneten Dateien mit Methoden und Proben. Für eine geplante Funktion wie BP-035.54 bleibt der Bereich mit Spielcode leer. Die Angaben kommen aus den [Teilfunktionen](../Hofgarten/Funktionen.psv) und [Nachweisen](../Hofgarten/Nachweise.psv).

- Für den ganzen Bereich einschließlich verwandter Themen dient weiterhin `python3 -B native/Tools/arbeitsplan.py 066 --json`.
- Die [fünf historischen Tabellen](../../native/Tools/Methoden/Referenzen) gehören zum Methodenvergleich. Neue Zuordnungen stehen weiterhin in [Signaturen.psv](../Hofgarten/Signaturen.psv).
- Mit [einem Aufruf](../../TESTING.md#register-pflegen) kannst du Register, HTML, Links, Dateiverzeichnis, Betriebsvergleich und Projektstand prüfen.

## Den ersten Arbeitstag beginnen

1. Im Git-Klon `git fetch origin --tags` und `git status -sb` ausführen. Für eine neue Aufgabe von `origin/main` ausgehen. Für einen offenen Pull Request dessen genauen Commit prüfen. Eigene Änderungen vorher sichern.
2. [Projektregeln](../../AGENTS.md), [Entwicklungsstandard](../../DEVELOPMENT_STANDARDS.md) und [offene Arbeiten](../../ROADMAP.md) lesen. `python3 -B native/Tools/projektstand.py` unterscheidet den geprüften Code von weiteren Änderungen.
3. Die lokale Zeilenansicht öffnen. Dafür genügen Git, Python 3.12 oder neuer und ein Browser. Für das Spiel gelten die festgelegten [Werkzeugversionen](../Hofgarten/ABHAENGIGKEITEN.md).

```sh
python3 -B native/Tools/quellblick.py --oeffnen
```

Unter Windows funktioniert mit dem Python-Launcher auch `py -3 -B native/Tools/quellblick.py --oeffnen`. Ohne `--oeffnen` entsteht dieselbe Datei in `dist/Quellblick.html`. Öffne sie nach Bedarf per Doppelklick. Sie enthält eine Momentaufnahme der Quellen, arbeitet offline und bleibt außerhalb von Git. Nach Änderungen den Befehl wiederholen.

## Eine Änderung am Beet nachvollziehen

Öffne in der Dateisuche `Planting.cs` und suche im Text nach „Saatgut“. Links steht der Code, daneben die deutsche Erklärung. In schmalen Fenstern steht die Erklärung unter der Zeile. Mit Enter und Umschalt+Enter wechselst du zwischen den Fundstellen. Ein Klick auf eine Zeilennummer setzt die aktuelle Adresse auf diesen Pfad und diese Zeile. Beim Teilen eines Befunds immer auch die angezeigte Revision angeben.

| Fragestellung | Wo beginnen? | Wie prüfen? |
| --- | --- | --- |
| Wie viele Pflanzen passen in eine Teilfläche? | [Planting.On](../../native/Core/Planting.cs) rechnet mit 4 m² als Bezugsfläche. [BedOutline](../../native/TalCore/BedOutline.cs) bestimmt Kontur und Fläche. | In [ShapeTests](../../native/TalTests/ShapeTests.cs) Anzahl, Aussaat und Ertrag vergleichen. |
| Wie bleiben die Kulturen im selben Beet getrennt? | [BedSections](../../native/TalCore/BedSections.cs) verwaltet die Abschnitte. [Irrigation](../../native/TalCore/Irrigation.cs) bucht das Wasser. | Getrennt säen, gießen, einen Bereich ernten und den Hof wieder laden. |
| Wie kommt die Form ins Bild? | [SketchPanel](../../native/Tal/SketchPanel.cs) nimmt die Eingabe an. [FreeBeds](../../native/Tal/FreeBeds.cs) setzt die Konturen in die Szene um. | [GardenChecks](../../native/Tal/GardenChecks.cs) und die [Spielhilfe](../Weitental2/SPIELTIPPS.md) gemeinsam abgleichen. |
| Wie baue ich einen reproduzierbaren Testhof? | [FarmFixtures](../../native/TalTests/FarmFixtures.cs) bietet Speichervergleich, Lagerchargen und einen Radieschenhof. | Der Test übergibt die eigene Wartebedingung. Die Feldarbeit bleibt ein Auftrag des Spiels. |

Mit `/` gelangst du zur Dateisuche. Kombiniere dort etwa `BP-115 quellblick`. Für andere Aufgaben liefert `python3 -B native/Tools/arbeitsplan.py 065 --json` eine maschinenlesbare Auswahl zu BP-065. Ersetze die Zahl durch den gewünschten Bereich im [Funktionsregister](../../FEATURE_REGISTRY.md).

## Die richtigen Dateien ändern

| Bereich | Verbindliche Quelle | Weiterverarbeitung |
| --- | --- | --- |
| Spielregeln und Hof | [Core](../../native/Core) und [TalCore](../../native/TalCore) | Der [Godot-Client](../../native/Tal) und die [Vorschau](../../vorschau) nutzen die gemeinsamen Regeln. Preise und Mengen nur an der zuständigen Stelle buchen. |
| Katalog | [Inhaltsdaten](../../native/TalCore/Inhalte) und [Fachrahmen](../BloomContent/Fachrahmen.psv) | [Anleitung zur Erzeugung](Kataloge.md) und `python3 -B native/Tools/inhalte.py check` |
| Funktionen und Zuständigkeiten | [Anforderungen](../Hofgarten/Anforderungen.psv), [Teilfunktionen](../Hofgarten/Funktionen.psv), [Bereiche](../Hofgarten/Bereiche.psv) | [Register erzeugen und prüfen](../../TESTING.md#register-pflegen) |
| Prüfprojekte | [Probe.props](../../native/Tools/Probe.props) teilt Ausgabeart und TalCore-Verweis zwischen sechs Programmen. | Für neue Verweise auch den [Arbeitsplan](../../native/Tools/arbeitsplan.py) und die [Qualitätsprüfung](../../native/Tools/qualitaet.py) laufen lassen. |
| Frühere Fassungen | [Archiv](../../Historie/Dokumentation/README.md) und [Nachweiskette](../Hofgarten/Pruefstand.json) | Für Vergleiche lesen. Für neue Ergebnisse einen eigenen Lauf anlegen. |

Für eine zusammengeführte C#-Methode jeden früheren Pfad mit altem und neuem Tokenhash sowie Begründung in [Signaturen.psv](../Hofgarten/Signaturen.psv) nachweisen. Nur identische Methodenrümpfe dürfen unter einem neuen Ziel zusammenlaufen. So zeigt der [Registeraudit](../../REGISTRY_AUDIT.md) die frühere Herkunft weiterhin an.

Die ursprünglichen Aufträge stehen in [ENTWICKLUNGSAUFTRAG.md](../ENTWICKLUNGSAUFTRAG.md) und [ERWEITERUNG_WINDOWS.md](../ERWEITERUNG_WINDOWS.md). Das Werkzeug bildet im Speicher die früheren 2.226 Einträge und prüft sie gegen den unveränderten SHA-256-Wert. Nur die heutige Übersicht wird als Register im Projektordner ausgegeben.

## Hinweise am Code pflegen

Das Zeichen `↳` kennzeichnet eine Zeilenerklärung. Die Ansicht zeigt die Erklärung separat und lässt gewöhnliche Fachkommentare am Quelltext. Für Änderungen an Formeln und Spielregeln in eigenen Worten erklären, welche Einheit, Grenze oder Folge wichtig ist. Kommentare bei jeder Änderung an der zugehörigen Zeile mitpflegen. Besonders nützlich sind Hinweise auf Rundung, alte Speicherstände und den Grund für Abbrüche.

[Zeilen.cs](../../native/Tools/Methoden/Zeilen.cs) analysiert C# mit Roslyn. [zeilenhilfe.py](../../native/Tools/zeilenhilfe.py) behandelt Skripte und ergänzt Hinweise beim Lesen. Automatische Erklärungen benennen meist die erste Anweisung einer Zeile. Sie können bei langen Ausdrücken und mehreren Anweisungen unvollständig sein. Prüfe bei fachlichen Entscheidungen immer Implementierung und Test. Eine vorhandene Erklärung ist kein Beleg für die Richtigkeit des Codes.

Bei mehrzeiligen Zeichenketten, eingebetteten Shadern, Zeilenfortsetzungen und historischen Prüfdaten können zusätzliche Zeichen das Ergebnis ändern. Solche Stellen erläutert die Ansicht separat. Leerzeilen behalten ihre Nummer. Für die erzeugten HTML-Gesamtdateien zeigt sie die Dateidaten. Die bearbeitbaren Vorlagen und Skripte sind separat lesbar.

## Dateiverzeichnis aktuell halten

[Dateien.tsv](Dateien.tsv) enthält jeden Pfad im Git-Index. Die letzte Änderung in der Ansicht stammt aus der ersten Elternlinie der lokalen Git-Historie. Bei unvollständiger Historie kann das angezeigte Datum die Grenze des Klons sein. Der Hinweis „lokal geändert“ umfasst auch bereits vorgemerkte Änderungen.

- **Quelle** umfasst aktive Eingaben, Dokumente, Skripte und Tests. **Erzeugt** bezeichnet unter anderem Listen, Sperrdateien und Godot-Metadaten. **Ressource** umfasst etwa Modelle, Schriften und Lizenzen. **Referenz** kennzeichnet historische Pfade, Protokolle und frühere Fassungen.
- **Formprüfung** nennt die Prüfung je Datei. JSON, JSON-Zeilen, Python und Projekt-XML werden eingelesen. Für glTF werden die externen Puffergrößen abgeglichen. Godot-Importe müssen auf vorhandene Quellen zeigen. „Dateikennung“ prüft den Dateikopf. „Binärbestand“ bedeutet, dass die Datei lesbar und gefüllt ist. Darstellung und Spielbalance erfordern gesonderte Proben.
- **Inhaltsgleich mit** bezieht sich auf dasselbe Git-Objekt im Index. Git speichert denselben Inhalt einmal. Bei künftigen Treffern zuerst Verwendung, Lizenz und Verweise prüfen. Die historische HTML-Ausgabe, der 2D-Client und alte Berichte sind im [Git-Verlauf](../../Historie/Dokumentation/README.md) erreichbar. Bei mehr als zwei Pfaden ist ein Vergleichspfad angegeben.

Bei einer Auslagerung wie der [Starthilfe und den Bildern von Sonnenhof](../../Historie/Dokumentation/README.md#sonnenhof-020-für-windows) die Git-Objektkennungen der Dateien im Arbeitsstand und im Archiv vergleichen. Die Originale unter ihrem vollständigen Archiv-Commit verlinken. `dokulinks.py` prüft die Ziele im 2D-Archiv anhand des lokalen Git-Verlaufs. Auch nach dem Entfernen von Pfaden das Dateiverzeichnis neu erzeugen.

Nach dem Hinzufügen oder Verschieben von Dateien, nach einer Änderung der Zuordnung oder nach dem Auflösen einer Inhaltsgleichheit zuerst die betroffenen Pfade gezielt mit `git add` vormerken. Dann im Projektordner ausführen.

```sh
python3 -B native/Tools/quellblick.py --index
git add docs/Entwicklung/Dateien.tsv
python3 -B native/Tools/quellblick.py --check
python3 -B native/Tools/dokulinks.py
python3 -B native/Tools/arbeitsplan.py --diff origin/main
```

## Das Spiel bauen und prüfen

```sh
dotnet build native/TalTests -m:1 -c Release
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll
dotnet build native/Tal -m:1
```

Öffne danach [project.godot](../../native/Tal/project.godot) in der .NET-Ausgabe von Godot. Für Änderungen am Spiel gilt der [vollständige Prüflauf mit neuem Protokoll](../../TESTING.md#prüflauf-nach-einer-änderung-am-spiel). Der [Windows-Build](../../BUILD_WINDOWS.md) und die persönliche Spielabnahme bleiben eigene Schritte.
