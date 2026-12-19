# Bloom & Prosper im Quellcode kennenlernen

[Projektstand](../../PROJECT_STATUS.md) · [Dateiverzeichnis](Dateien.tsv) · [Architektur](../../ARCHITECTURE.md) · [Testablauf](../../TESTING.md) · [Dokumentation](../README.md)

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
