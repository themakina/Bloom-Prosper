# Bloom & Prosper

Einstieg über [Projektstand](PROJECT_STATUS.md). GitHub `themakina/Bloom-Prosper` auf `main` ist die Quelle für neue Arbeiten. Lokale ZIP-Dateien, die Browser-Vorschau, Paket-Tags und [historische Anleitungen](Historie/Dokumentation/README.md) dienen anderen Zwecken. Nach dem Abruf mit `python3 -B native/Tools/projektstand.py` den Abstand zur letzten Prüfung feststellen. Bei parallelen Änderungen vor der Integration erneut abrufen und auf dem neuen Stand abgleichen.

Verbindlich für das ganze Repository und jede Folgesitzung ist [DEVELOPMENT_STANDARDS.md](DEVELOPMENT_STANDARDS.md), einschließlich der dortigen Register- und Sicherungsregeln.

- Vor Arbeitsbeginn [themakina/Bloom-Prosper](https://github.com/themakina/Bloom-Prosper) abrufen, `origin/main` und Arbeitsbaum vergleichen, lokale Abweichungen sowie einen wiederherstellbaren Ausgangsstand verlustfrei sichern. Bei Divergenz zuerst prüfen. Nur die aktuelle Hauptentwicklung fortsetzen. Historische Branches, Tags, Archivstände, Spielstände und Ausschlüsse erhalten. Keine destruktiven Resets oder Force-Pushes.
- Anforderungen, Entscheidungen und bestehende Funktionen zuerst prüfen. Im vorhandenen System arbeiten. Neue und geänderte Mechaniken samt Abhängigkeiten, Bedienweg, Grenzen und konkreten Nachweisen in der zentralen Registerquelle pflegen. Überholte Nachweise und Duplikate bereinigen. Register inklusive HTML neu erzeugen, validieren und mit Code, Tests, Versionsstand und Changelog versionieren.
- Sinnvolle Zwischencommits regelmäßig auf GitHub sichern. Vor Abschluss vollständigen Projektbestand einschließlich Assets, Inhaltsdaten, Konfiguration, Richtlinien, Werkzeugen und relevanten Prüfergebnissen kontrollieren. Keine Geheimnisse, persönlichen Daten, lokalen Spielstände, temporären Dateien oder Build-Zwischenprodukte übertragen. Falls nötig Git LFS nutzen.
- Den freigegebenen Stand ohne Historienverlust in `main` integrieren. Abgeschlossene Versionen eindeutig taggen, Tags übertragen und veröffentlichte Windows-Pakete als GitHub-Release bereitstellen. Remote-Commit, Dateibaum, Arbeitsbaum und soweit möglich Wiederherstellung und Build aus frischem Checkout prüfen.
- Erst nach bestätigter GitHub-Synchronisation abschließen. Bei Fehlern aktuellen Stand verlustfrei sichern, Ursache und offenen Umfang nennen. Nachweise direkt in GitHub pflegen. Kein separater Abschlussbericht. Nur konkrete, ungelöste Blocker mit nötiger Mitwirkung melden. Keine Medienaufzeichnungen. Automatisierte Nachweise, native Windows-Prüfung und persönliche Spielabnahme getrennt halten.

## Schnelleinstieg und Wartbarkeit

- Zuerst Sicherung, Registerabgleich und Verhaltensprobe. Dann Risiken priorisieren, kleine Fachgrenzen verbessern, automatisieren und mit gleichen Eingaben messen. Wartbarkeit, Wiederverwendung und Entwicklungseffizienz sind Abnahmekriterien.
- `python3 -B native/Tools/arbeitsplan.py 065 --json` liefert die betroffenen Dateien und offenen Arbeiten. `--diff origin/main` prüft Änderungen. Einstieg über [Registerquellen](docs/Hofgarten/Anforderungen.psv) und [Teilfunktionen](docs/Hofgarten/Funktionen.psv). Für ein Thema gezielt die benannten Dateien öffnen.
- Änderungen an Hud, Main und Valley nach Verantwortung trennen. Keine zweite Buchungslogik, unabhängige Simulationskerne oder Entfernung zugunsten besserer Statistiken. Anforderungen an Nachweise, Tests und Messungen stehen im Entwicklungsstandard.

## Öffentliche GitHub-Seiten pflegen

Bei jedem Arbeitspaket die betroffenen Seiten im selben Commit wie die zugehörigen Änderungen oder vor der Freigabe mitpflegen. Prüfe [Startseite](README.md), [Einstieg](WEITENTAL.md), [Spieltipps](docs/Weitental2/SPIELTIPPS.md), [Verkauf und Kühlung](docs/Weitental2/FRISCHE.md), [Vorschau](vorschau/README.md) und [Änderungen](CHANGELOG.md). Unveränderte Inhalte brauchen keine Neufassung.

- Schreibe für Menschen, die das Spiel zum ersten Mal sehen. Verwende einen Seitentitel und kurze Zwischenüberschriften, die ein Spielziel oder eine konkrete Frage benennen. Interne Dateinamen, Prüfnummern und Versionsfolgen gehören in die technischen Unterlagen oder den Änderungsverlauf.
- Halte den Download, den ersten Spielschritt und die Hilfe direkt erreichbar. Gliedere längere Seiten mit Sprunglinks und Rückwegen. Prüfe Lesbarkeit auf schmalen Bildschirmen, beschreibende Links und Alternativtexte. Nutze vorhandene Spielgrafiken sparsam. Keine Screenshots, Videos oder externen Zähler.
- Erkläre jede Funktion an einer Stelle ausführlich. Verlinke von den übrigen Seiten dorthin. Übernimm Menütexte und Tasten aus der spielbaren Version. Trenne veröffentlichte Funktionen, laufende Arbeiten und geplante Inhalte. Ändere generierte Seiten an ihrer Quelle.
- Pflege pro Version eine verständliche Überschrift und den Nutzen der Änderung. Ordne Nachweise der richtigen Version zu. Prüfe den Windows-Download und die Prüfsumme über GitHub Releases. Keine fortlaufend überschriebenen Prüfberichte für ältere Versionen verlinken.
- Führe `python3 -B native/Tools/dokulinks.py` aus und prüfe die Darstellung auf GitHub. Prüfe externe Ziele mit `--extern` und nach einer Veröffentlichung zusätzlich das aktuelle Windows-Paket mit `--download`. [Prüfablauf](TESTING.md#öffentliche-seiten-prüfen) Wenn ein Abschnitt umbenannt wird, zugehörige Links aktualisieren. Beim Anlegen weiterer Einstiegsseiten die Prüfliste erweitern.
