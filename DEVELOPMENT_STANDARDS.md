# Entwicklungs- und Abnahmestandard

[Master](docs/Weitental2/MASTER_CONCEPT.md) · [30 Technik- und 41 Grafikabschnitte](docs/Hofgarten/Qualitaet.psv) · [Risiken](TECHNICAL_DEBT.md)

Größere spielbare Pakete bündeln. Entwicklung, Grafik, Fehlerbehebung, Stabilität und Leistung haben Vorrang. Pro Änderung nur betroffene Registerzeilen und Unterlagen pflegen. Wiederholungen automatisieren. Direkt betroffene Systeme und ihre Abhängigkeiten immer testen, umfassende Regressionen nach Risiko. Keine Routineaufnahmen, Videos, Vergleichsgalerien oder Präsentationen. Interne Sichtprüfung gezielt bei konkretem Prüfanlass. Windows-Spiel, vollständigen Quellstand mit Git, Register, gezielte Dokumentation und technische Nachweise gemeinsam liefern. Änderungen, Testergebnisse, Fehler und offene Risiken knapp zusammenfassen. Die visuelle Spielabnahme liegt beim Spieler.

1. Auf hofgarten die letzte Freigabe, Archiventscheidungen und betroffene BP-Themen prüfen. Jede Änderung auf Spielnutzen, Eingriff, Grenzfälle, Alternativen, Kosten, Erhaltung und Auswirkungen auf einen manuellen Hof untersuchen.
2. Eingabe und Darstellung dürfen Kosten oder Bestand nicht selbst buchen. Vorschauen bleiben unverbindlich. Ein gemeinsamer Befehl prüft Besitz, Zeit, Kapazität, Reservierungen und den aktuellen Zustand. Bei Ablehnung dürfen keine Nebenbuchungen entstehen.
3. Vor fachlich riskanten Änderungen eine Gegenprobe einrichten. Normalfall, Abbruch, konkurrierende Verwendung, Laden und Wiederholen prüfen. Zeit, Geld und Mengen unabhängig bilanzieren. Bei geeigneten Prüfungen einen gezielten Fehler in einer isolierten Kopie nachweisen.
4. Im sauberen Git-Arbeitsbaum aus dem Projektverzeichnis mit installiertem Godot .NET und Exportvorlagen den folgenden Lauf starten. Zielordner neu und außerhalb des Projekts wählen. Während der Laborproben keine Assemblies im selben Arbeitsbaum ersetzen.

```sh
python3 -B native/Tools/freigabe.py --godot "$GODOT" --out ../Pruefung-019
```

Der Befehl prüft Abstammung, Methodendelta, Archiventscheidungen, Regeln, Analysatoren, Bildmessdaten, Fehlereinbauten, Register, .NET, Inhalte, Labor, Langzeitstichproben, Messpunkte und erneuten Export. Mit --nur-quellen fehlen Export und Prüfung des Windows-Pakets. Eingaben im laufenden Spiel prüfen. Die [Grafikprüfung](docs/Weitental2/GRAFIK.md) verwendet echte Bildzeiten ohne feste FPS. Fehlende Messwerte gesondert kennzeichnen.

5. Die interne Zweitprüfung vergleicht Symbolverschiebungen und tatsächliches Verhalten. Unerklärte Verluste, fehlerhafte Bilanz, beschädigte Sicherungen oder ein fehlgeschlagener kritischer Test blockieren die betroffene Auslieferung. Fehlende Messungen offen lassen. Automatische, visuelle, native Windows-, Hardware- und menschliche Abnahmen getrennt dokumentieren.
6. Den geprüften Code samt genauen Berichtsständen sichern. Das Git-Bundle mit allen Referenzen wiederherstellen, Dateien und SHA-256 prüfen. Neue Auslieferungen bündeln zusammengehörige Änderungen. Die letzte stabile Fassung bleibt über ihren Tag erreichbar.
