# Entwicklungs- und Abnahmestandard

[Master](docs/Weitental2/MASTER_CONCEPT.md) · [30 Technik- und 41 Grafikabschnitte](docs/Hofgarten/Qualitaet.psv) · [Risiken](TECHNICAL_DEBT.md)

Größere spielbare Pakete bündeln. Entwicklung, Grafik, Fehlerbehebung, Stabilität und Leistung haben Vorrang. Pro Änderung nur betroffene Registerzeilen und Unterlagen pflegen. Wiederholungen automatisieren. Direkt betroffene Systeme und ihre Abhängigkeiten immer testen, umfassende Regressionen nach Risiko. Keine Routineaufnahmen, Videos, Vergleichsgalerien oder Präsentationen. Interne Sichtprüfung gezielt bei konkretem Prüfanlass. Windows-Spiel, vollständigen Quellstand mit Git, Register, gezielte Dokumentation und technische Nachweise gemeinsam liefern. Änderungen, Testergebnisse, Fehler und offene Risiken knapp zusammenfassen. Die visuelle Spielabnahme liegt beim Spieler.

1. Auf main die letzte Freigabe, Archiventscheidungen und betroffene BP-Themen prüfen. Jede Änderung auf Spielnutzen, Eingriff, Grenzfälle, Alternativen, Kosten, Erhaltung und Auswirkungen auf einen manuellen Hof untersuchen.
2. Eingabe und Darstellung dürfen Kosten oder Bestand nicht selbst buchen. Vorschauen bleiben unverbindlich. Ein gemeinsamer Befehl prüft Besitz, Zeit, Kapazität, Reservierungen und den aktuellen Zustand. Bei Ablehnung dürfen keine Nebenbuchungen entstehen.
3. Vor fachlich riskanten Änderungen eine Gegenprobe einrichten. Normalfall, Abbruch, konkurrierende Verwendung, Laden und Wiederholen prüfen. Zeit, Geld und Mengen unabhängig bilanzieren. Bei geeigneten Prüfungen einen gezielten Fehler in einer isolierten Kopie nachweisen.
4. Die native Anwendung mit Godot 4.5.1 .NET, passenden Exportvorlagen und .NET 8 aus einem sauberen Checkout prüfen. Einen neuen Ausgabeordner außerhalb des Projekts verwenden. Während der Laborproben keine Assemblies im selben Arbeitsbaum ersetzen.

```sh
python3 -B native/Tools/registry.py --check
python3 -B native/Tools/check_registry.py
node docs/Hofgarten/register-test.cjs
pwsh -NoProfile -File native/TalTests/Build-Weitental.ps1 -Godot "$GODOT" -Output ../Pruefung
```

Der frühere Freigabelauf auf hofgarten gehört zum historischen SHA-1-Stand. Bei aktuellen Prüfungen den tatsächlichen Branch und die aktuelle Testbasis verwenden. Eingaben im laufenden Spiel prüfen. Fehlende Messwerte gesondert kennzeichnen.

5. Die interne Zweitprüfung vergleicht Symbolverschiebungen und tatsächliches Verhalten. Unerklärte Verluste, fehlerhafte Bilanz, beschädigte Sicherungen oder ein fehlgeschlagener kritischer Test blockieren die betroffene Auslieferung. Fehlende Messungen offen lassen. Automatische, visuelle, native Windows-, Hardware- und menschliche Abnahmen getrennt dokumentieren.
6. Den geprüften Code samt genauen Berichtsständen sichern. Das Git-Bundle mit allen Referenzen wiederherstellen, Dateien und SHA-256 prüfen. Neue Auslieferungen bündeln zusammengehörige Änderungen. Die letzte stabile Fassung bleibt über ihren Tag erreichbar.

## Verbindlicher Ablauf für Register und GitHub

Diese Regeln gelten für jeden Entwicklungsschritt und nach einer Wiederherstellung. Maßgeblich ist [themakina/Bloom-Prosper](https://github.com/themakina/Bloom-Prosper), Branch `main`. Die [Projektanweisungen](AGENTS.md) gelten auch für neue Sitzungen.

1. Remote prüfen, Branches und Tags abrufen. Mit `git status --short --branch`, `git log --left-right HEAD...origin/main` und dem Dateivergleich auch unversionierte Änderungen erkennen. Ausgangsstand und alle Abweichungen vor Änderungen getrennt und wiederherstellbar sichern, beispielsweise über ein geprüftes Bundle aller Referenzen sowie lokale Kopien der Arbeitsdateien einschließlich des Index. Bei getrennter Entwicklung die Unterschiede einzeln klären. Keine erzwungenen Überschreibungen, keine Löschung historischer Referenzen.
2. Bestehende BP-Nummern, fachliche Zuständigkeiten, Entscheidungen, Abhängigkeiten und Bedienwege vor Implementierung abgleichen. Funktionierende Mechaniken erweitern. Historische IDs und Originale unverändert bewahren. Ersetzungen begründen und mit Nachfolgern verknüpfen. Jede neue Funktion eindeutig registrieren. Bestehende Einträge gezielt aktualisieren, doppelte Angaben und veraltete Behauptungen bereinigen.
3. Quell- und Datenverweise, Zugang, Fehler, Aufwand, nächste Arbeit, geänderte Voraussetzungen und betroffene Prüfnachweise pflegen. Nach Änderungen frühere Nachweise auf Gültigkeit prüfen. Testergebnisse ausschließlich dem geprüften Verhalten zuordnen. Implementierung, Integration, Spielbarkeit und Abnahme unabhängig beurteilen. Ausgaben aus derselben Quelle erzeugen, Gegenproben und Registerprüfung ausführen. Änderungen, Versionsnummern und Versionshistorie mit dem Quellcode sichern.
4. Regelmäßig klar beschriebene Zwischencommits auf GitHub sichern. Vor jeder Freigabe den vollständigen Dateibestand einschließlich aller Quellen, Modelle, Texturen, Sounds, Assets, Inhaltsbibliotheken, Datenbanken, Stammdaten, Kataloge, Konfigurationen, Anforderungsregister, HTML, Entwicklungsrichtlinien, Dokumentation, Buildskripte, Tests, Prüfwerkzeuge und relevanten bereinigten Ergebnisse sichten. Ignorierte und neue Dateien kontrollieren. Keine Zugangsdaten, Geheimnisse, persönlichen Spielstände, lokalen Pfade, temporären Dateien oder unnötigen Buildprodukte aufnehmen. Große Binärdateien bei Bedarf über Git LFS mit geprüften Remote-Objekten verwalten.
5. Alle Projektänderungen committen und übertragen. Freigegebenen Stand in main integrieren, Fortschreiben nur bei geprüftem Elternstand. Bestehende Branches, Tags und Archivstände erhalten. Kein Force-Push. Abgeschlossene Versionen eindeutig taggen und übertragen. Windows-Build bei Veröffentlichung als GitHub-Release am passenden Tag mit Prüfsumme bereitstellen.
6. Erneut abrufen. Branch- und gegebenenfalls Tag-Ziel mit dem Remote vergleichen. Dateipfade, Modi und Blob-IDs über den vollständigen Git-Tree vergleichen. `git fsck --full`, einen erneuten Arbeitsbaumvergleich und möglichst einen frischen Checkout mit Wiederherstellungs-, Register- und Buildprüfung ausführen. Prüfen, ob relevante Dateien oder Commits nur lokal vorliegen.
7. Ohne bestätigte Synchronisation bleibt der Schritt offen. Bei Berechtigungs- oder technischen Fehlern zuerst verlustfrei sichern, Ursache und Restumfang ausdrücklich melden. Der Kurzbericht enthält Version, Repository, Branch, Commit, Versionstag, Synchronisationsstatus, Ergebnis der Vollständigkeitsprüfung und offene Sicherungen.
