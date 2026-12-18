# Bloom Studio · Arbeit mit Katalogen

> 3D · 0.2.0.19 · Die [Aufnahmen und der Messablauf](docs/Weitental2/GRAFIK.md) dienen als Referenz für die spätere Modellvorschau. Materialien, Varianten, Länge in Metern, Arbeitskontakt, Rechte, Ladebudget und Detailstufen müssen pro Ressource geprüft werden. Der heutige Katalogtest belegt keine vollständige 3D-Asset-Prüfung.

## Wirtschaftsversuche offline vergleichen

Im [Betriebsvergleich](docs/Weitental2/Betriebsvergleich.html) lassen sich zwei Verkaufsstrategien je Welt und Jahresende gegenüberstellen. Die Datei öffnet sich lokal. Alle Zahlen stammen aus dem Testkern. Sie ist unabhängig von den privaten Spielständen und führt keine Spielbefehle aus.

Die [Auswertung](native/Tools/Betriebsvergleich/bericht.py) liest die Rohdaten desselben Stands. Ausgaben, Preise und Maße verarbeitet das Diagramm als Ganzzahlen in Cent, Dezimetern und Hundertstel kWh. Der Generator prüft Reihenfolge, Welt-IDs und Bilanzen vor der Darstellung. Das Testprogramm übt anschließend die Auswahlwechsel mit simulierten Steuerelementen aus.

~~~text
python -B native/Tools/Betriebsvergleich/bericht.py --check
python -B native/Tools/frische.py docs/Weitental2/Tests18
~~~

Zum Neuberechnen der HTML-Datei bei geänderten Messdaten die erste Zeile ohne --check ausführen. Code und Daten immer zusammen versionieren.

[Master](docs/Weitental2/MASTER_CONCEPT.md) · [Kataloge und Status](CONTENT_LIBRARY.md) · [Werkzeug](native/Tools/inhalte.py) · [Prüfprotokoll](docs/Weitental2/Tests18/Studio.txt)

## Lager- und Versorgungstechnik prüfen

In den Katalogen modul, netz, mittel und dienst sind die kompakten Regeln für die [Kühlstrecke und den Komposter](docs/Weitental2/FRISCHE.md) verknüpft. Nach Änderungen an Anschluss, Preis, Kapazität, Wasserbedarf oder Reifepunkten die Angebots- und Lagergrenzen im isolierten Testhof prüfen. Die für diese Abläufe geltenden Profilfelder unterliegen strengeren Bereichs- und Verweisprüfungen. Der Editor aktiviert keinen neuen Gerätetyp ohne dessen Regeln.

Die [Werkzeugtests](docs/Weitental2/Tests18/Studio.txt) prüfen auch ungültige Datensätze. Der automatisierte [Vergleich](native/Tools/frische.py) unterscheidet die Wirtschaft einer frei gespielten Gartenfolge von künstlich zugeführten Waren. Detaillierte Angaben zur Wiederholung stehen unter [Tests](docs/Weitental2/TESTING.md).

Im Projektordner mit Python 3 und dem .NET-SDK aus [global.json](global.json) ausführen, seit Godot 4.8 .NET 11. Die Befehle schreiben in neue Ordner. Jeder Entwurf durchläuft einen separaten .NET-Prozess. Die vier vorhandenen Sorten, die jeweilige neue Sorte und die Rezepte werden dort mit einer Testkasse geprüft. Keine Testwelt wird als eigener Hof gespeichert. Das Windows-Spiel liest ausschließlich mitgebaute Daten.

~~~text
dotnet build native/TalTests -c Release
python -B native/Tools/inhalte.py check
python -B native/Tools/inhalte.py export --out Buch
python -B native/Tools/inhalte.py copy sort.grieve sort.kopie "Probelauf Apfel" --input Buch --out Versuch
python -B native/Tools/inhalte.py edit sort.kopie orchard.price 11.95 --input Versuch --out Vergleich
python -B native/Tools/inhalte.py compare Vergleich --input Versuch
python -B native/Tools/inhalte.py import --input Vergleich --out Eingelesen
python -B native/Tools/inhalte.py test --input Eingelesen
python -B native/Tools/inhalte.py audit
~~~

**Neuanlage.** Als Einzeldatei beispielsweise einen Eintrag aus der Liste entries eines exportierten Katalogs verwenden. ID, Bezeichnung und tatsächliche Eigenschaften neu festlegen. Mit dem folgenden Aufruf wird der geprüfte Eintrag in einer separaten Kopie ergänzt.

~~~text
python -B native/Tools/inhalte.py create sort.meinapfel MeinApfel.json --input Buch --out Obstversuch
~~~

Die Eingabe von edit ist ein JSON-Wert. Geldwerte in der Datei verwenden Dezimalpunkt und höchstens zwei Nachkommastellen. Quelle, Untergruppe, Beschreibung und Links sind Pflicht. Die Katalog-ID vor dem Punkt legt die Gruppe fest. Eine bestehende ID lässt sich über edit nicht umbenennen. Bei einer Kopie müssen fachlich eigenständige Merkmale entstehen, bevor sie als Projektinhalt infrage kommt. Die temporären Kopien aus den Tests gehören nicht zum Spiel.

**Arbeitsumfang.** 32 Eingabedateien, zugehörige Quellen und fünf ausführbare Profilformen für Sorten, Gebinde, Apfelrezepte, Modellvergleich und Gerätevergleich. Der gemeinsame Editor prüft redaktionelle Inhalte. Abgeleitete Karten werden aus dem Pflanzenbuch, Warenkatalog, Teich, Gebäuden und Markt erzeugt. Für detaillierte Beetkulturen steht weiterhin das [Pflanzenwerkzeug](native/Tools/pflanzen.py) bereit. Ein universeller grafischer Szenen- oder Modellimport gehört zu einem späteren Schritt.

**Ins Projekt übernehmen.** Erst Änderungen und Herkunft prüfen. Zulässige JSON-Daten in native/TalCore/Inhalte als Quelländerung einbringen. Die fachlichen Mindestkriterien stehen in [Fachrahmen.psv](docs/BloomContent/Fachrahmen.psv). Dann TalTests neu bauen und mit dem Modus build die Lesefassungen aus dem eingebetteten Katalog erzeugen. Danach check, audit und die Spieltests ausführen. Neue Waren und geänderte Fristen erfordern eigene Speicherproben. Prüfung einer Kopie allein belegt keine Altstandkompatibilität. Kein externes Skript oder Modell kann über diese Daten Aktionen anfordern.
