# Tests und Freigabe

[Prüfergebnisse mit Grenzen](docs/Weitental2/TESTING.md) · [Zugehörige Commits](docs/Hofgarten/Pruefstand.json) · [Registeraudit](REGISTRY_AUDIT.md)

## Einstieg ohne Spielstart

Nach `git fetch origin --tags` zeigt `python3 -B native/Tools/projektstand.py` den Stand des lokalen Arbeitsbaums, den Abstand zu `origin/main` und Änderungen seit dem geprüften Code. Mit `--streng` führen Abweichungen zu einem Fehlerstatus. Diese Prüfung liest lokale Git-Daten und benötigt keinen Modellserver.

## Öffentliche Seiten prüfen

Mit `python3 -B native/Tools/dokulinks.py` die Überschriften, lokalen Inline-Links, Abschnittsziele und Versionsverweise der Einstiegsseiten prüfen. Die Prüfung deckt einfache Markdown-Überschriften ab. Externe Downloadziele, tatsächliche Bedienwege und die Darstellung auf GitHub separat prüfen. [Redaktionelle Regeln](AGENTS.md#öffentliche-github-seiten-pflegen)

## Register pflegen

1. [Themen](docs/Hofgarten/Anforderungen.psv), [Teilfunktionen](docs/Hofgarten/Funktionen.psv), [Nachweise](docs/Hofgarten/Nachweise.psv), [Dateizuständigkeiten](docs/Hofgarten/Bereiche.psv) und [KI-Zuordnung](docs/Hofgarten/KI.psv) gezielt pflegen. Bestehende IDs erhalten.
2. Den betroffenen Spielablauf prüfen und Ergebnisse dem tatsächlichen Code-Commit zuordnen. [Prüfstand](docs/Hofgarten/Pruefstand.json) erst nach den zugehörigen Prüfungen aktualisieren. Spätere Änderungen am Spiel können die Nachweise absichtlich ungültig machen.
3. Bei geänderten Quellen mit `python3 -B native/Tools/registry.py --require-logs` neu erzeugen. Generierte Markdown-, HTML- und TSV-Ausgaben gemeinsam prüfen und versionieren. Keine Statuskorrekturen nur in den Ausgaben.

Im vollständigen Checkout mit Python, .NET SDK und Node.js prüfen. Jeden Fehler vor dem nächsten Schritt untersuchen.

```sh
python3 -B native/Tools/registry.py --check
python3 -B native/Tools/check_registry.py
node docs/Hofgarten/register-test.cjs
```

## Spielbare Freigabe

[Entwicklungsstandard](DEVELOPMENT_STANDARDS.md) befolgen. Betroffene Mechaniken, Altspielstände und Rückwege prüfen. Den [Windows-Export und die Paketprüfung](BUILD_WINDOWS.md) aus einem sauberen Checkout ausführen. Bericht und Prüfsumme beim zugehörigen Release hinterlegen. Linux-Tests, Paketinhalt, native Windows-Ausführung, Hardwaremessungen und persönliche Spielabnahme getrennt bewerten.

Die historische Prüfkette für `hofgarten` setzt den alten SHA-1-Verlauf voraus. [Archiv und Wiederaufnahme](BESTANDSSCHUTZ.md)

[Frühere Fassung im Archiv](Historie/Dokumentation/TESTING.md)
