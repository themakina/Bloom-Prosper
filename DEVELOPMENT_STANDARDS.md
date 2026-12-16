# Entwicklungs- und Abnahmestandard

[Master](docs/Weitental2/MASTER_CONCEPT.md) · [30 Technik- und 41 Grafikabschnitte](docs/Hofgarten/Qualitaet.psv) · [Risiken](TECHNICAL_DEBT.md)

Größere spielbare Pakete bündeln. Entwicklung, Grafik, Fehlerbehebung, Stabilität und Leistung haben Vorrang. Pro Änderung nur betroffene Registerzeilen und Unterlagen pflegen. Wiederholungen automatisieren. Direkt betroffene Systeme und ihre Abhängigkeiten immer testen, umfassende Regressionen nach Risiko. Keine Routineaufnahmen, Videos, Vergleichsgalerien oder Präsentationen. Interne Sichtprüfung gezielt bei konkretem Prüfanlass. Windows-Spiel, vollständigen Quellstand mit Git, Register, gezielte Dokumentation und technische Nachweise gemeinsam liefern. Änderungen, Testergebnisse, Fehler und offene Risiken in den zugehörigen GitHub-Dateien pflegen. Die visuelle Spielabnahme liegt beim Spieler.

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

Die Werkzeuge `freigabe.py` und `wiederaufnahme.py` für hofgarten gehören zum historischen SHA-1-Stand. [Aktueller Prüfablauf](TESTING.md) · [Sicherung](BESTANDSSCHUTZ.md). Bei aktuellen Prüfungen den tatsächlichen Branch und die aktuelle Testbasis verwenden. Eingaben im laufenden Spiel prüfen. Fehlende Messwerte gesondert kennzeichnen.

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
7. Ohne bestätigte Synchronisation bleibt der Schritt offen. Bei Berechtigungs- oder technischen Fehlern zuerst verlustfrei sichern, Ursache und Restumfang ausdrücklich melden. Version, zugehörige Commits, Prüfungen und offene Grenzen direkt im Repository nachführen. Keinen gesonderten Abschlussbericht erstellen.

## Wartbarkeit und Entwicklungseffizienz

- Den Arbeitsauftrag aus dem Register ableiten. Vorhandenes Verhalten, Zugang, Daten, wiederverwendbare Komponenten, Schnittstellen, Abhängigkeiten, Änderungsbedarf, Prüfungen und offene Arbeit bestimmen. Für einen Einstieg `python3 -B native/Tools/arbeitsplan.py 024 --json`, für lokale Änderungen `python3 -B native/Tools/arbeitsplan.py --diff origin/main`. Die Dateizuordnung ist eine Reviewhilfe. Querschnittsänderungen zusätzlich anhand der Projektverweise und indirekter Nutzer prüfen.
- Vor fachlichen Eingriffen Bestand und Verhalten absichern. Besonders bei Hud, Valley und Main fachlich zusammengehörige Regeln schrittweise aus Eingabe, Darstellung, Datenhaltung und Simulation herauslösen. Gemeinsame Objekt-IDs, Zustände, Befehle, Mengen, Transaktionen, Arbeit, Transport, Qualität, Freigaben, Bedienelemente, Hilfe, Meldungen und Migration nutzen. Veränderbare Daten nur nach Validierung freigeben. Kein paralleler Kern.
- Inhalte über stabile IDs und geprüfte Schemata mit Standardwerten anlegen. Fehlende, doppelte und unzulässige Definitionen ablehnen. Harte Grenzen fachlich begründen. Historische Abhängigkeiten prüfen, bevor Code entfernt wird. Keine Unterdrückung von Warnungen zur Statistikpflege.
- Inkrementell bauen, betroffene Proben zuerst ausführen. Unabhängige Läufe nur mit getrennten Arbeits- und Speicherpfaden parallelisieren. Ergebnisse nur bei nachweislich gleichen Voraussetzungen weiterverwenden. Vor einer Versionsfreigabe vollständige Regression aus frischem Checkout und risikogerechte Langzeitläufe durchführen.
- Vor und nach größeren Architekturarbeiten gleiche Eingaben, Werkzeugstände und Messbedingungen festhalten. Build- und Testzeit, betroffene Dateien, Methodenkomplexität, Abhängigkeiten, Duplikate, Warnungen, Speicher und Simulationszeiten vergleichen. Erweiterungsaufwand anhand realer neuer Inhalte, Interaktionen und Menüs mit vergleichbarem Umfang messen. Fehlende Zeitreihen ausdrücklich offen lassen.

### Verbindliche visuelle Zielreferenz

Die [Konzeptvisualisierung „Sommermorgen nach Regen“](docs/Weitental2/Konzept-Sommermorgen.png) und die [Kriterien für den Vergleich](docs/Weitental2/GRAFIK.md#verbindliches-bildziel) gelten für die gesamte Welt, alle neuen Objekte und künftigen Erweiterungen. Ultra+ ist der Maßstab für Detail und natürliche Beleuchtung. Niedrigere Profile reduzieren den Aufwand und erhalten Spiellogik, Nutzbarkeit und räumliche Orientierung.

Die Wirkung entsteht im regulären 3D-Spiel. Bloom Atmosphere muss Licht, Schatten, Luftfeuchte, Wind, Tau und Nässe an die bestehende Simulation und den Ort koppeln. Kein Einblenden der Vorlage, keine vorgerenderten Szenen, keine kamerafeste Dekoration, keine Sonderdarstellung nur im Schaugarten und keine Kaschierung fehlender Geometrie durch Nachschärfen.

Vor grafischer Bestätigung die tatsächliche Ausgabe intern am Referenzmotiv und an weiteren regulären Orten prüfen. Vergleichsumstände, Abweichungen und offen gebliebene Sichtprüfungen im bestehenden Register kennzeichnen. Messwerte und bestandene Funktionstests belegen für sich keine visuelle Gleichwertigkeit.

### Verbindliche Bedienoberfläche

Die [Premium-UI-Vorlage](docs/vision/Bloom-Prosper-Premium-UI-Target.png) bestimmt die Gestaltung aller Ansichten. Waldgrün, Elfenbein, Salbei, Gold für die Auswahl, dünne Konturen, abgerundete Linienzeichen, Fraunces für Titel und Nunito für Lesetexte gemeinsam definieren. Status, faltbare Navigation, Werkzeuggruppen, Hilfe und Karte rahmen eine freie Spielfläche ein. Werte und Hinweise kommen aus der laufenden Simulation.

Für neue Menüs dieselben Bausteine für Fokus, Symbol, Zustand, Erklärung, Kosten und Bestätigung verwenden. Tastaturzugang, Kontrast, Farbsehschwäche, weniger Bewegung, vergrößerte Texte und Einheiten mit Dezimalkomma mitprüfen. Die tatsächliche Darstellung einschließlich schmaler Sicht, Full HD, WQHD, 4K und Ultrawide intern an der Vorlage messen. Trefferflächen, verdeckte Inhalte, Ebenen, Rückkehr und ältere Bedienwege im Spiel prüfen.

### Materialstandard für die gesamte Spielwelt

- Bei neuen und überarbeiteten Objekten zuerst passende CC0-Ressourcen von Poly Haven prüfen. Vor der Übernahme die Herkunft und Nutzungsrechte jeder Ressource verifizieren. Lizenztext, unveränderte Quelladresse, Auflösung, Kanäle und den tatsächlichen Einsatz im [Materialkatalog](native/Tal/Haven/Katalog.psv) und in den [Lizenzangaben](native/Licenses/Poly-Haven.txt) nachführen. Kundendaten, Dienste und Downloads sind für das Spiel entbehrlich.
- Vorhandene Regeln in [Haven](native/Tal/Haven.cs) und gemeinsam genutzte Materialien bevorzugen. Fehlende Zuordnungen, bewusst berechnete Spezialoberflächen und Lücken in der [Abdeckung](docs/Weitental2/GRAFIK.md#poly-haven-in-der-spielwelt) festhalten. Identität, Kollision, Maßstab, Bedienpunkte und Simulationsdaten des Spielobjekts erhalten.
- Auflösung und Detailstufe nach Bildgröße, Gerät und gemessenem Nutzen wählen. Für 8K den sichtbaren Vorteil und Speicherbedarf vorab nachweisen. Filterung, GPU-Kompression, Mipmaps, Hintergrundladen, Rücknahme und Freigabe auf dem regulären Spielweg prüfen. Wetter und Nutzung folgen dem Spielzustand. Die [Paketprüfung](native/TalTests/check_package.py) muss alle hinzukommenden Ressourcen erfassen.

### Bloom Intelligence
Jedes neue Thema und jede Teilfunktion erhält in `docs/Hofgarten/KI.psv` eine fachliche Einordnung einschließlich begründeter Grenzen im Funktionsregister. Bestehende Zuständigkeiten zuerst in `native/TalCore/BloomModules.psv` prüfen. Aktionen nutzen die versionierte Schnittstelle `IBloomAdapter`, Zustandsbindung und native Fachbefehle. Lesezugriff, Fremdwissen, fehlende Rechte, Doppelbuchung, Abbruch, Überlast, abgeschaltetes Modell und Wiederaufnahme als Prüffälle berücksichtigen. Abdeckung und Ziele mit `check_registry.py` prüfen. Die Zuordnung ersetzt keine Funktionsprobe.
