# Projektstand und Arbeitsbeginn

[Zur Startseite](README.md) · [Entwicklungsstandard](DEVELOPMENT_STANDARDS.md) · [Sicherung](BESTANDSSCHUTZ.md)

## Welcher Stand gilt?

| Frage | Verbindliche Quelle |
| --- | --- |
| Woran wird gerade gearbeitet? | [GitHub main](https://github.com/themakina/Bloom-Prosper/commits/main/) und der dort enthaltene Code |
| Was ist veröffentlicht? | [GitHub Releases](https://github.com/themakina/Bloom-Prosper/releases/latest) mit Quell-Tag, Windows-Paket und Prüfsumme |
| Was wurde geprüft? | [Prüfstand mit Code- und Ergebnis-Commit](docs/Hofgarten/Pruefstand.json) und [Prüfgrenzen](docs/Weitental2/TESTING.md) |
| Was ist geplant oder teilweise umgesetzt? | [Zentrale Registerquellen](docs/Hofgarten) und [Prioritäten](ROADMAP.md) |

Die Versionsnummer allein identifiziert keinen Commit. Der Prüfstand kann hinter `main` liegen. Für Aussagen über eine bestimmte Veröffentlichung immer deren Tag öffnen.

## Arbeitsbeginn

Im Projektverzeichnis ausführen. Die Befehle ändern keine Arbeitsdateien.

```sh
git remote get-url origin
git fetch origin --tags
git status --short --branch
git log --oneline --left-right HEAD...origin/main
python3 -B native/Tools/projektstand.py
```

Vergleiche das Ziel mit [themakina/Bloom-Prosper](https://github.com/themakina/Bloom-Prosper). Sichere lokale Änderungen und unveröffentlichte Commits vor einem Zweigwechsel. Bei sauberem, ausschließlich zurückliegendem `main` mit `git merge --ff-only origin/main` aktualisieren. Bei abweichenden Linien die Änderungen gezielt zusammenführen.

## Arbeit am Spiel

1. Im [Register](FEATURE_REGISTRY.md) die BP-Nummer bestimmen. Für den Hofstand etwa `python3 -B native/Tools/arbeitsplan.py 065 --json` aufrufen. [Architektur](ARCHITECTURE.md) und betroffene Tests prüfen.
2. Änderungen mit `python3 -B native/Tools/arbeitsplan.py --diff origin/main` vor der Integration zuordnen. Bereits auf main veröffentlichte Änderungen mit dem passenden Quell-Tag vergleichen.
3. [Prüfungen](TESTING.md) ausführen, Register aus den Quellen aktualisieren und die [Sicherung](BESTANDSSCHUTZ.md) verifizieren. Für spielbare Freigaben zusätzlich den [Windows-Export](BUILD_WINDOWS.md) prüfen.

## Frühere Freigaben

- [0.2.0.28 · Bloom Intelligence und Tagesplanung](https://github.com/themakina/Bloom-Prosper/releases/tag/release-0.2.0.28) · [Prüfgrenzen](https://github.com/themakina/Bloom-Prosper/blob/release-0.2.0.28/docs/Weitental2/TESTING.md)
- [0.2.0.27 · Lebendige Gärten](https://github.com/themakina/Bloom-Prosper/releases/tag/release-0.2.0.27) · [Grafikmessungen](https://github.com/themakina/Bloom-Prosper/blob/release-0.2.0.27/docs/Weitental2/TESTING.md)

[Frühere Fassung im Archiv](Historie/Dokumentation/PROJECT_STATUS.md)
