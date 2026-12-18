# GitHub, Sicherung und Wiederaufnahme

[Projektstand](PROJECT_STATUS.md) · [Verbindlicher Ablauf](DEVELOPMENT_STANDARDS.md) · [Archivzuordnung](Historie/README.md)

## Neue Arbeitskopie

In einem Verzeichnis ohne vorhandenen Projektordner mit einer Git-Version klonen, die SHA-256-Repositories unterstützt. Der vollständige Verlauf wird für Register und Standvergleich benötigt.

```sh
git clone --branch main https://github.com/themakina/Bloom-Prosper.git
cd Bloom-Prosper
git fetch origin --tags
python3 -B native/Tools/projektstand.py
```

Danach [Projektanweisungen](AGENTS.md) und [Arbeitsbeginn](PROJECT_STATUS.md#arbeitsbeginn) beachten. Bei vorhandener Arbeitskopie zuerst lokale Änderungen sichern. Keine ZIP über den Arbeitsbaum entpacken.

## Bestehende Arbeit sichern

- Vor Änderungen Branch, HEAD, lokale Commits, Index, nicht versionierte Dateien und relevante ignorierte Daten prüfen. Lokale Änderungen separat sichern. Persönliche Speicherstände und Zugangsdaten bleiben außerhalb des Repositorys.
- Für eine unabhängige Git-Sicherung ein neues Ziel außerhalb des Arbeitsbaums wählen. `git bundle create ../Bloom-Sicherung.bundle --all` und `git bundle verify ../Bloom-Sicherung.bundle` prüfen die Git-Sicherung. Ein Bundle enthält weder uncommittete Dateien noch externe LFS-Inhalte. Diese bei Bedarf separat sichern.
- Zum Wiederherstellungstest das Bundle in ein neues Verzeichnis klonen, `git fsck --full` ausführen und Referenzen, Commit und Dateibaum mit dem Ausgangsstand vergleichen. Keine produktive Arbeitskopie überschreiben.
- Bei Übergabe nach dem Push erneut abrufen. Für den integrierten Stand müssen `git rev-parse HEAD` und `git rev-parse origin/main` übereinstimmen. Arbeitsbaum und nicht übertragene Dateien gesondert prüfen. Bei parallelen Änderungen zuerst die Unterschiede untersuchen.

## Versionen auseinanderhalten

`release-<Version>` bezeichnet den Quellstand. `paket-<Version>-windows-x64` kann auf einen separaten Paket-Commit zeigen. ZIP und Prüfsumme müssen zur Veröffentlichung passen. Der Paketzweig ist keine Entwicklungsbasis.

Der frühere Zweig `hofgarten` und sein SHA-1-Bundle gehören zum [Archiv](Historie/Dokumentation/README.md). Die damaligen Werkzeuge `wiederaufnahme.py` und `freigabe.py` setzen historische Referenzen voraus. Für die laufende Entwicklung gelten [Prüfablauf](TESTING.md) und [Windows-Export](BUILD_WINDOWS.md).

[Frühere Fassung im Archiv](https://github.com/themakina/Bloom-Prosper/blob/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/Historie/Dokumentation/BESTANDSSCHUTZ.md)
