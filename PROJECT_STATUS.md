# Projektstand und Arbeitsbeginn

**Arbeitsbasis für die Weiterentwicklung ist [`themakina/Bloom-Prosper` auf `main`](https://github.com/themakina/Bloom-Prosper).** Lies zuerst die [Projektanweisungen](AGENTS.md) und den [Entwicklungsstandard](DEVELOPMENT_STANDARDS.md). Für den Einstieg genügt das Repository.

## Welcher Stand gilt?

- **Quellcode.** Verwende den [aktuellen Stand von main](https://github.com/themakina/Bloom-Prosper/commits/main/). Das [Godot-Projekt](native/Tal/project.godot) nutzt [TalCore](native/TalCore) und [Bloom.Core](native/Core). Die [Architekturübersicht](ARCHITECTURE.md) führt zu den zuständigen Dateien.
- **Spielbare Version.** [Windows-Download und Prüfsumme](https://github.com/themakina/Bloom-Prosper/releases/latest) · [Änderungen je Version](CHANGELOG.md). Der Quell-Tag bezeichnet die freigegebenen Dateien. `main` kann bereits weitere Änderungen enthalten.
- **Prüfstand 0.2.0.30.** Der [Sommermorgen](docs/Weitental2/TESTING.md) ist Entwicklungsstand. Die [Windows-Veröffentlichung](https://github.com/themakina/Bloom-Prosper/releases/latest) bleibt bei 0.2.0.29. Der neue Export ist für die lokale Abnahme bestimmt.

## Wo weiterarbeiten?

**Sommermorgen nach Regen** · Im Schaugarten an Tag 74 die Feuchteanzeige über dem Gewächshaus anklicken. Die Wiese hat 75 % Feuchte, die Tomate unter Glas 25 %. Nach **Gießen bestätigen** erreichen 3,5 l die Wurzeln und 0,5 l bleiben in der Kanne. Im Freiland sind Tomaten, Kürbis und Kopfsalat erntereif. Pflanzenrat, **Sitzplatz gestalten** und **Morgenrunde → Heute** funktionieren ohne Modell.

Die [Windows-Proben](docs/Weitental2/TESTING.md) umfassen Abbruch, Laden während der Arbeit, Personalwechsel an der Rampe und das zuvor hängende Beenden mit Vulkan Mobile. Compatibility bleibt Standard. Offen bleiben die [persönliche Spielabnahme und der Modelltest](TECHNICAL_DEBT.md) sowie der Start ohne SDK.

Die [Roadmap](ROADMAP.md) beschreibt die nächsten Spielziele. Über **F2 → Schaugarten testen** den [Sommergarten](docs/Weitental2/SPIELTIPPS.md#den-sommergarten-erkunden) öffnen und mit einem frischen Hof vergleichen. Die Windows-EXE hat den automatischen Neustart mit Marktverkauf auf dem Legion 5 bestanden. Als Nächstes Möhren und Radieschen am Laub unterscheiden, den Fruchtansatz aus Arbeitsabstand prüfen und den ersten Verkauf ohne Einweisung durchspielen. Beim Mobile-Detailtest das Beenden unter Vulkan untersuchen. Die [offenen technischen Risiken](TECHNICAL_DEBT.md) und das [Messverfahren](docs/Weitental2/GRAFIK.md) geben den Rahmen für den Vergleich vor.

- **Garten, Pflanzen und Atmosphäre** · BP-006, BP-101 bis BP-103 · [Grafikleitfaden](ASSET_GUIDE.md)
- **Spielwelt und lokale KI** · BP-080 bis BP-087 · [Bloom Intelligence](AI_ARCHITECTURE.md)
- **Hilfe und Bedienung** · BP-105 und BP-130 bis BP-142 · [Bedienproben](docs/Hofgarten/Bedienproben.psv)
- **Windows und Leistung** · BP-118 bis BP-120 · [Export](BUILD_WINDOWS.md)
- **Bestehende Höfe** · [Speicherformat](SAVE_FORMAT.md) · [Migration](MIGRATION_MATRIX.md)

Für jedes Thema die [Anforderungen](docs/Hofgarten/Anforderungen.psv), [Teilfunktionen mit offenen Arbeiten](docs/Hofgarten/Funktionen.psv) und [Nachweise](docs/Hofgarten/Nachweise.psv) gemeinsam lesen. Die [Prüfaufträge](docs/Hofgarten/Qualitaet.psv) unterscheiden technische und grafische Ziele. Die [45 Systemabschnitte](docs/Hofgarten/Systemauftrag-45.txt) bleiben vollständig erhalten. Ein Registereintrag allein belegt keine Spielbarkeit.

## Arbeitsbeginn

Für eine [neue Arbeitskopie](BESTANDSSCHUTZ.md#neue-arbeitskopie) die vollständige Historie klonen. Bei vorhandener Kopie zuerst im Projektverzeichnis ausführen. Die Befehle ändern keine Arbeitsdateien.

```sh
git remote get-url origin
git fetch origin --tags
git status --short --branch
git log --oneline --left-right HEAD...origin/main
python3 -B native/Tools/projektstand.py
```

Vergleiche das Ziel mit [themakina/Bloom-Prosper](https://github.com/themakina/Bloom-Prosper). Sichere lokale Änderungen und unveröffentlichte Commits vor einem Zweigwechsel. Bei sauberem, ausschließlich zurückliegendem `main` mit `git merge --ff-only origin/main` aktualisieren. Bei abweichenden Linien die Änderungen gezielt zusammenführen.

## Arbeit am Spiel

1. Im [Register](FEATURE_REGISTRY.md) die BP-Nummer bestimmen. Für Landschaft und Modelle etwa `python3 -B native/Tools/arbeitsplan.py 101 --json` aufrufen. [Architektur](ARCHITECTURE.md) und betroffene Tests prüfen.
2. Änderungen mit `python3 -B native/Tools/arbeitsplan.py --diff origin/main` vor der Integration zuordnen. Bereits auf main veröffentlichte Änderungen mit dem passenden Quell-Tag vergleichen.
3. [Prüfungen](TESTING.md) ausführen, Register aus den Quellen aktualisieren und die [Sicherung](BESTANDSSCHUTZ.md) verifizieren. Für spielbare Freigaben zusätzlich den [Windows-Export](BUILD_WINDOWS.md) prüfen.
4. Die [öffentlichen Seiten](AGENTS.md#öffentliche-github-seiten-pflegen) im selben Schritt pflegen. Nach dem Push erneut abrufen, `python3 -B native/Tools/projektstand.py --streng` ausführen und [Dokumentation und Download prüfen](TESTING.md#öffentliche-seiten-prüfen).

[Zur Startseite](README.md) · [Frühere Unterlagen im Archiv](Historie/Dokumentation/README.md)
