# Bloom & Prosper

Verbindlich für das ganze Repository und jede Folgesitzung ist [DEVELOPMENT_STANDARDS.md](DEVELOPMENT_STANDARDS.md), einschließlich der dortigen Register- und Sicherungsregeln.

- Vor Arbeitsbeginn [themakina/Bloom-Prosper](https://github.com/themakina/Bloom-Prosper) abrufen, `origin/main` und Arbeitsbaum vergleichen, lokale Abweichungen sowie einen wiederherstellbaren Ausgangsstand verlustfrei sichern. Bei Divergenz zuerst prüfen. Nur die aktuelle Hauptentwicklung fortsetzen. Historische Branches, Tags, Archivstände, Spielstände und Ausschlüsse erhalten. Keine destruktiven Resets oder Force-Pushes.
- Anforderungen, Entscheidungen und bestehende Funktionen zuerst prüfen. Im vorhandenen System arbeiten. Neue und geänderte Mechaniken samt Abhängigkeiten, Bedienweg, Grenzen und konkreten Nachweisen in der zentralen Registerquelle pflegen. Überholte Nachweise und Duplikate bereinigen. Register inklusive HTML neu erzeugen, validieren und mit Code, Tests, Versionsstand und Changelog versionieren.
- Sinnvolle Zwischencommits regelmäßig auf GitHub sichern. Vor Abschluss vollständigen Projektbestand einschließlich Assets, Inhaltsdaten, Konfiguration, Richtlinien, Werkzeugen und relevanten Prüfergebnissen kontrollieren. Keine Geheimnisse, persönlichen Daten, lokalen Spielstände, temporären Dateien oder Build-Zwischenprodukte übertragen. Falls nötig Git LFS nutzen.
- Den freigegebenen Stand ohne Historienverlust in `main` integrieren. Abgeschlossene Versionen eindeutig taggen, Tags übertragen und veröffentlichte Windows-Pakete als GitHub-Release bereitstellen. Remote-Commit, Dateibaum, Arbeitsbaum und soweit möglich Wiederherstellung und Build aus frischem Checkout prüfen.
- Erst nach bestätigter GitHub-Synchronisation als abgeschlossen melden. Bei Fehlern aktuellen Stand verlustfrei sichern, Ursache und offenen Umfang nennen. Kurz über Version, Repository, Branch, Commit, Tag, Sync, Vollständigkeit und offene Sicherungen berichten. Keine Medienaufzeichnungen. Automatisierte Nachweise, native Windows-Prüfung und persönliche Spielabnahme getrennt halten.

## Schnelleinstieg und Wartbarkeit

- Zuerst Sicherung, Registerabgleich und Verhaltensprobe. Dann Risiken priorisieren, kleine Fachgrenzen verbessern, automatisieren und mit gleichen Eingaben messen. Wartbarkeit, Wiederverwendung und Entwicklungseffizienz sind Abnahmekriterien.
- `python3 -B native/Tools/arbeitsplan.py 065 --json` liefert die betroffenen Dateien und offenen Arbeiten. `--diff origin/main` prüft Änderungen. Einstieg über [Registerquellen](docs/Hofgarten/Anforderungen.psv) und [Teilfunktionen](docs/Hofgarten/Funktionen.psv). Für ein Thema gezielt die benannten Dateien öffnen.
- Änderungen an Hud, Main und Valley nach Verantwortung trennen. Keine zweite Buchungslogik, unabhängige Simulationskerne oder Entfernung zugunsten besserer Statistiken. Anforderungen an Nachweise, Tests und Messungen stehen im Entwicklungsstandard.
