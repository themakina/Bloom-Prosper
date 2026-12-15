> **Historische Fassung** · [Aktuelle Seite](../../BESTANDSSCHUTZ.md) · [Archivübersicht](README.md)
>
> Angaben zu Zweigen, Befehlen, Downloads und Prüfergebnissen gelten für die damaligen Stände.

# Ein Hauptprojekt für Bloom & Prosper

[Master](../../docs/Weitental2/MASTER_CONCEPT.md) · [Migrationsmatrix](../../MIGRATION_MATRIX.md) · [Mechanikprüfung](../../MECHANIKEN.tsv) · [Spieltests](../../docs/Weitental2/TESTING.md)

Der verbindliche Arbeitszweig heißt **hofgarten**. Die Vollhistorie liegt im Git-Bundle des Quellarchivs. Der Name main verweist noch auf Windows 0.2.0. Der Zweig main, die anderen historischen Zweige und die alten Tags bleiben erhalten. Die Freigabeprüfung verlangt den aktuellen Zweig, eine saubere Arbeitskopie, eine eindeutige Versionsnummer, den vorherigen Release-Tag als Vorfahren und eine bekannte Git-Basis. Niemand soll eine ältere Kopie über einen neueren Hof entpacken.

## Was tatsächlich verglichen wurde

| Stand | Git | C#-Dateien | physische Zeilen | erfasste Symbole |
| --- | --- | ---: | ---: | ---: |
| Windows 0.2.0 | 34f4351 | 16 | 2.369 | 219 |
| 0.2.0.6 | 73b2842 | 81 | 16.741 | 1.166 |
| 0.2.0.7 einschließlich Prüfwerkzeug | 9fb3472 | 85 | 17.066 | 1.199 |
| 0.2.0.8 Spielcode | 36fa7e2 | 93 | 18.062 | 1.283 |
| 0.2.0.9 mit Langzeitprüfung | 414e534 | 99 | 19.016 | 1.386 |
| 0.2.0.10 mit Langzeitprüfung | cc13d13 | 103 | 19.872 | 1.440 |
| 0.2.0.11 Spielcode | cd895fa | 106 | 20.240 | 1.472 |
| 0.2.0.12 Spielcode | 06cd5f5 | 112 | 20.784 | 1.518 |
| 0.2.0.13 Spielcode | 0040553 | 117 | 21.427 | 1.582 |
| 0.2.0.14 Spielcode | b8a9dc3 | 120 | 22.044 | 1.637 |
| 0.2.0.15 mit Teichlabor | a95cffb | 127 | 23.345 | 1.719 |
| 0.2.0.16 einschließlich Anbauprobe | a13da5a | 135 | 24.524 | 1.807 |
| 0.2.0.17 mit Obstwiese | a01383f | 140 | 25.321 | 1.900 |
| 0.2.0.18 mit Absatzvergleich | ba6355a | 163 | 28.528 | 2.155 |

Der [Spielvergleich](../../docs/Weitental2/Tests18/Von0217/Vergleich.json) beginnt beim Vorgängertag release-0.2.0.17. 1.846 unveränderte, 255 neue, 52 inhaltlich und zwei in der Signatur geänderte Symbole. Die [309 Einzelzuordnungen](../../docs/Hofgarten/Methoden-0.2.0.18.tsv) bilden die Grundlage der Prüfung beim erneuten Export. Die [Bilanzprüfung](../../native/Tools/frische.py) kontrolliert Referenzreihen und verlangt vergleichbare Stichproben aus dem neu gebauten Kern. Der vollständige Freigabelauf vergleicht außerdem die endgültige Dokumentation und das Register mit dem letzten Tag. Die Messung von Methodenaufrufen ersetzt keine Zweigabdeckung.

Der [Vergleich](../../docs/Weitental2/Tests17/Von0216/Vergleich.json) von e7fbc00 mit a01383f umfasst den Spielcode. Die [Einzelbewertungen](../../docs/Hofgarten/Methoden-0.2.0.17.tsv) betreffen 93 neue, 44 geänderte, eine verschobene und zwei in ihrer Signatur geänderte Methoden. Der nachfolgende Abschluss enthält Werkzeuge, Register, Prüfungen und Texte. Die Exportprüfung vergleicht seine Spielquellen erneut. Historische Maschinen und KI bleiben im Archiv. Die neuen technischen Profile schalten diese nicht frei.

Die Version 0.2.0.16 folgt direkt auf 4b4b6ff. Der [Vergleich](../../docs/Weitental2/Tests16/Von0215/Vergleich.json) zeigt 1.668 unveränderte, 51 geänderte und 88 neue Symbole. Der Spielcode stammt aus 821d0d9. Die nachfolgenden Schritte ergänzen den reproduzierbaren Lasttest, Dokumentation und Nachweise. Die [Einzelvermerke](../../docs/Hofgarten/Methoden-0.2.0.16.tsv) trennen ausgeführte Proben von offener Detailabnahme. Die bisherige Inhaltszählung erfasst den Basiskatalog. Für die zusätzliche Flora prüft [Bloom Studio](../../native/Tools/pflanzen.py) die [231 Einzelbezüge](../../docs/Weitental2/Pflanzenbestand.tsv).

Die Version 0.2.0.15 stammt direkt von fd042f7 ab. [Vergleich](../../docs/Weitental2/Tests15/Von0214/Vergleich.json) und [151 Einzelvermerke](../../docs/Hofgarten/Methoden-0.2.0.15.tsv) zeigen 1.568 unveränderte, 65 geänderte und 82 neue Symbole, eine geänderte Signatur und drei zugehörige lokale Verschiebungen. Der ausgelieferte Spielcode stammt aus c8e9e62. Der Folgeschritt ergänzt die Prüfung von vier Teichbetrieben und die Nachverfolgung des Generators. Die Zuordnung gilt exakt für die geprüften Quell- und Zielprüfsummen. Kein Alpha-Zweig wurde eingemischt.

Der [Vergleich mit 0.2.0.13](../../docs/Weitental2/Tests14/Von0213/Vergleich.json) enthält 1.545 unveränderte, 35 geänderte, 55 neue und zwei verschobene Symbole. Die [92 Vermerke](../../docs/Hofgarten/Methoden-0.2.0.14.tsv) führen Prüfstellen und Grenzen. Append und Visit innerhalb von GardenRun wechselten von Trace in die gemeinsame Projektion. Der Codevergleich akzeptiert nur die geprüften Pfade und Tokenprüfsummen. Manipulierte, fehlende oder doppelte Treffer bleiben gesperrt. Kein früher nachgewiesener Methodenaufruf fiel aus.

Der [Vergleich mit 0.2.0.12](../../docs/Weitental2/Tests13/Von0212/Vergleich.json) bis zum Spieleexport enthält 1.492 unveränderte, 26 geänderte und 64 neue Symbole. Keines ist entfallen. Die [90 Entscheidungen](../../docs/Hofgarten/Methoden-0.2.0.13.tsv) benennen Umfang und Grenzen der Belege. Sieben vorherige Teststände blieben beim erneuten Schreiben bytegleich. Die Originaldaten und die gesonderte Archivhistorie bleiben getrennt.

Der [Vergleich mit 0.2.0.11](../../docs/Weitental2/Tests12/Von0211/Vergleich.json) bis zum Spieleexport enthält 1.425 unveränderte, 47 geänderte und 46 neue Symbole. Kein Symbol ist entfallen. Die [Einzelbelege](../../docs/Hofgarten/Methoden-0.2.0.12.tsv) halten die betroffenen Themen und Testgrenzen fest. Der historische Archivzweig bleibt unverändert. Eine unveränderte Signatur allein belegt kein unverändertes Verhalten.

Der [Vergleich mit 0.2.0.10](../../docs/Weitental2/Tests11/Von0210/Vergleich.json) bis zum Spieleexport enthält 1.419 unveränderte, 21 geänderte und 32 neue Symbole. Keine frühere Funktion fehlt in dieser Inventur. Die [53 Einzelvermerke](../../docs/Hofgarten/Methoden-0.2.0.11.tsv) unterscheiden Laufzeitbeleg, Codeprüfung und Stichprobe. Die nachfolgenden Registeränderungen und Protokolle werden durch den vollständigen Versionslauf erneut verglichen. Die frühere 3D-Fassung wurde mit allen 744 Projektdateien und 29 Git-Referenzen in einem leeren Ordner wiederhergestellt. Auf dem aktiven Zweig bleiben die Inhaltsgrenzen der selektiven Migration verbindlich.

Zwischen Windows 0.2.0 und 0.2.0.6 liegen auf diesem Zweig 26 Commits. Alle 219 Symbole finden sich im Quellbestand. 216 haben denselben Tokenstrom. Drei geänderte Methoden betreffen den Regen auf offenem Boden, den Tageswechsel mit optionalen Alttieren und laufenden Chargen sowie die Kapazität je Herd. Die originalen Desktop-Ansichten liegen weiterhin im Projekt. Ihre Existenz beweist keine 3D-Anbindung.

Im zweiten Vergleich von 0.2.0.6 bis zum Registerstand fd7291f nach dem Spielcode 9fb3472 sind 1.107 Symbole identisch, 59 überarbeitet und 33 hinzugekommen. Kein älteres Symbol blieb ohne Zuordnung. Der Registerstand ist vor dem Einchecken der Prüfberichte fixiert, damit diese sich nicht selbst zählen. Die Release-Prüfung kann jederzeit bis zum endgültigen Tag erneut laufen.

- Windows bis 0.2.0.6 · [Git und Summen](../../docs/Weitental2/Tests7/Basis/Vergleich.json) · [Dateien](../../docs/Weitental2/Tests7/Basis/Dateien.tsv) · [Methoden](../../docs/Weitental2/Tests7/Basis/Methoden.tsv) · [Katalog und Register](../../docs/Weitental2/Tests7/Basis/Daten.tsv)
- 0.2.0.6 bis zum Registerstand · [Git und Summen](../../docs/Weitental2/Tests7/Von0206/Vergleich.json) · [Dateien](../../docs/Weitental2/Tests7/Von0206/Dateien.tsv) · [Methoden](../../docs/Weitental2/Tests7/Von0206/Methoden.tsv) · [Katalog und Register](../../docs/Weitental2/Tests7/Von0206/Daten.tsv)
- [Prüfaufträge der 92 geänderten und neuen Symbole](../../docs/Hofgarten/Methoden-0.2.0.7.tsv) · [Gemessene Aufrufe](../../docs/Weitental2/Tests7/Messung/Abdeckung.tsv) · [Differenz](../../docs/Weitental2/Tests7/Messung/Abdeckungsdelta.tsv)

## Vergleich mit 0.2.0.8

Die [Wiederaufnahme](../../docs/Weitental2/Tests9/Git-Probe.txt) hat alle 677 Dateien und 14 Referenzen des Ausgangsarchivs überprüft. Der Spielcode basiert auf dem direkten Nachfolger der freigegebenen Entwicklungsreihe. [Vergleich](../../docs/Weitental2/Tests9/Von0208/Vergleich.json) bis zur Langzeitprüfung vor der Registerausgabe · 1.108 unveränderte, 154 geänderte, 21 umgestellte sowie 103 neue Symbole. Die Rohdaten der [Dateiänderungen](../../docs/Weitental2/Tests9/Von0208/Dateien.tsv) und des [Methodenvergleichs](../../docs/Weitental2/Tests9/Von0208/Methoden.tsv) bleiben unverändert. Der abschließende Versionslauf vergleicht den vollständigen Stand erneut.

[Dezimalwechsel](../../native/Tools/Dezimalwechsel-0209.tsv) bindet jede geprüfte Änderung an die Datei, beide Signaturen und beide Token-Hashes. Entfernte, fremde, doppelte und geänderte Ziele fallen im Test durch. [Prüfstellen](../../docs/Hofgarten/Methoden-0.2.0.9.tsv) belegen Teilabläufe. Zusätzlich verlangt die Versionsprüfung übereinstimmende Ergebnisse der fünf Langzeitläufe bis auf die Ausführungszeit. Das lokale Git-Testbundle enthält jetzt einen eigenen kurzen Probeverlauf. Der Projektzweig hatte zwischenzeitlich genau 47 Folgecommits erreicht. Die Alpha-Prüfung wies diesen gleich langen, aber fachfremden Verlauf korrekt zurück. Die Originalprüfung bleibt aktiv.

## Getrennter Archivzweig und aktuelle Version

Der Stand b72e3c6 liegt unter archiv/alpha-3 und unverändert mit allen gelieferten Referenzen unter refs/archiv/alpha3/. Die Basis für die weitere Arbeit ist ausschließlich hofgarten. Gemeinsamer Vorfahr ist 34f4351. Ab dort sind 47 Archivcommits und 55 Commits der Spiellinie bis cc13d13 exklusiv. Der Vergleich prüft alle 617 Quelldateien im ZIP gegen Git. Die alten Tags blieben isoliert. Die beiden gleichlautenden Eingabetexte stimmen mit der Windows-Erweiterung überein.

[Entscheidungen und Prüfgrenzen](../../docs/Hofgarten/Archiv/README.md) · [Nachweis der Referenzen](../../docs/Hofgarten/Archiv/Referenz.json) · [Vergleich 0.2.0.9](../../docs/Weitental2/Tests10/Von0209/Vergleich.json) · [92 geprüfte Änderungen](../../docs/Hofgarten/Methoden-0.2.0.10.tsv)

Die 1.440 Symbole der 0.2.0.10 enthalten gegenüber 0.2.0.9 genau 1.348 unveränderte, 35 geänderte, drei verschobene und 54 neue Einträge. Gegen die Alpha 3 erfolgt eine eigene Analyse. Das folgende Kommando im wiederhergestellten Vollrepository führt den historischen Code nicht aus.

~~~text
git switch hofgarten
git merge-base archiv/alpha-3 HEAD
python -B native/Tools/bestand.py --base archiv/alpha-3 --head cc13d13 --compare-only --out ../Alpha-Vergleich
~~~

Der reine Vergleich kennzeichnet technisch fehlende Übereinstimmungen als Prüfhinweise. Die Funktion darf erst nach fachlicher Entscheidung und passender Probe aktiviert werden. Wer bereits das vollständige Paket wiederhergestellt hat, braucht keinen zweiten Import.

## Verbindlicher Versionslauf

Das Quellprojekt mit Git-Historie verwenden. Git, .NET SDK 8, Python ab 3.10, Node.js, PowerShell 7 und Godot 4.5.1 .NET mit Exportvorlagen werden für den vollständigen Lauf benötigt. Den Ausgabeordner außerhalb der Arbeitskopie neu anlegen lassen.

~~~text
python -B native/Tools/freigabe.py --godot "C:\Godot\Godot_v4.5.1-stable_mono_win64_console.exe" --out ../Prueflauf-0218
~~~

Der Schalter --nur-quellen überspringt nur die Szenen- und Exportstufe. Der einzelne PowerShell-Build erzeugt ein lokales Testpaket. Für einen Release gilt der vollständige Lauf. Ein unvollständiges Archiv, eine unbekannte Abstammung, fehlende Methoden, Quellen- oder Datenverlust, unbesprochene Symboländerungen, ausgefallene frühere Prüfgruppen oder verlorene gemessene Methodenaufrufe stoppen die Freigabe. Bei beabsichtigtem Wegfall zunächst die Begründung, den Ersatz und den Äquivalenztest festhalten, dann die betroffene Regel gezielt mit einem Review anpassen. Eine kleinere Zeilenzahl ist kein Sperrgrund.

Vor einer Folgeversion die vorangegangene Freigabe per Tag schützen. Den Vergleich gegen diesen Tag laufen lassen und den Prüfauftrag pro geändertem Symbol mit neuem Hash, Thema, Test, Prüfstelle und Abnahme ergänzen. Das Protokollverzeichnis richtet sich für diese Reihe nach der letzten Versionskomponente. Die aktuellen Prüfprotokolle und die Messung der Vorgängerversion werden aufbewahrt. Neue Versionen erst nach vollständiger Prüfung kennzeichnen. Keine Änderung eines bereits vergebenen Tags.

Der Vergleich wertet C# mit dem Roslyn-Parser des installierten SDK aus. Er betrachtet deklarierte Funktionen, Konstruktoren, Operatoren, lokale Funktionen, explizite Zugriffe, Ausdruckseigenschaften, Primärkonstruktoren und die oberste Programmebene. Ein Hash deckt Tokens ohne Kommentare und Leerraum ab. Eine eindeutig belegte Verschiebung erhält beide Pfade. Gleiche Körper unter neuem Namen liefern höchstens einen Kandidaten. Compilererzeugte Funktionen, Lambdas als eigenständige Symbole und inaktive Präprozessorzweige sind keine eigene Vollständigkeitsmenge. Ein unveränderter Aufrufer kann sich durch Daten, Abhängigkeiten oder Konfiguration dennoch anders verhalten. Funktionsprüfungen und fachliche Abnahmen bleiben erforderlich.

Dateien werden projektweit einschließlich Ressourcen und Tests erfasst. Die Bereichszuordnung nutzt Pfade. Das inhaltliche Delta enthält Felder der Waren- und Käuferdaten, Registertexte und BP-Beziehungen. Es ersetzt keine pixelgenaue Prüfung von Texturen oder Animationen. Die historische Zuordnung vor 0.2.0.7 steht im Feld „Vorher“ des Quellregisters. Neue Erkenntnisse werden in den Quelldaten, nicht durch manuelle Bearbeitung der HTML-Ausgabe gepflegt.

## Wiederaufnahme und Fortschreibung 0.2.0.8

Vor der Weiterarbeit prüfte [wiederaufnahme.py](../../native/Tools/wiederaufnahme.py) das Quellarchiv 0.2.0.7 einschließlich aller 648 Dateien, 13 Git-Referenzen, Hauptzweig und Versionsmarke. Die Arbeitskopie auf dem historischen Windows-Stand wurde vor der Aktualisierung gesichert. Die belegte Basis ist 1eaabaf68edcff46164a2bf9c1c671d836ec57f9.

Der [Vergleich mit 0.2.0.7](../../docs/Weitental2/Tests8/Von0207/Vergleich.json) bis zur Registrierung erfasst 1.151 unveränderte, 48 angepasste und 84 neue Symbole. Die [132 Einzelverweise](../../docs/Hofgarten/Methoden-0.2.0.8.tsv) verbinden Tokenhash, Themenbezug und Ablaufprobe. Sie belegen keine vollständige Einzelabnahme. Spätere Änderungen an Dokumentation und Protokollen sind im Git-Verlauf enthalten. Als nächste Basis dient der Tag release-0.2.0.8 auf hofgarten. Eine ältere Zeitstempelkopie darf ihn nicht überschreiben.
