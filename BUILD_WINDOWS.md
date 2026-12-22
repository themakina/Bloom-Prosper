# Windows x64 bauen und prüfen

[Veröffentlichte Pakete](https://github.com/themakina/Bloom-Prosper/releases) · [Projektstand](PROJECT_STATUS.md) · [Prüfablauf](TESTING.md)

## Spiel starten

Auf der Release-Seite den Windows-Download wählen. Prüfsumme mit der beim Paket verlinkten Datei vergleichen, die ZIP vollständig entpacken und **BloomAndProsper.exe** neben der PCK-Datei starten. [Bedienung und optionales lokales Modell](native/TalTests/SPIELSTART.txt) Für den optionalen Vulkan-Start liegt **Forward-Plus.cmd** bei. Die normale EXE startet weiterhin im Compatibility-Modus.

## Aus dem Quellstand bauen

Einen sauberen Checkout des gewünschten Quellstands mit vollständiger Historie verwenden. Voraussetzungen laut [Buildskript](native/TalTests/Build-Weitental.ps1) und [Standard](DEVELOPMENT_STANDARDS.md) sind Godot 4.8 .NET mit passenden Exportvorlagen, das .NET 11 SDK (festgelegt in [global.json](global.json)) und PowerShell 7. Für die Paketprüfung wird Python 3 benötigt. `python -B native/Tools/godot_holen.py <Ziel> --vorlagen` holt Godot und die Exportvorlagen passend zum Projekt von den Godot-Releases, prüft SHA-512 und nennt in der letzten Zeile `GODOT=`. Die Versionen aller Werkzeuge stehen im [Abhängigkeitsregister](docs/Hofgarten/ABHAENGIGKEITEN.md). Wer unter Windows mit Visual Studio arbeitet, braucht dafür Visual Studio 2026. Seit 1.2.0.0 nutzt auch die Windows-Version Godot 4.8 und .NET 11. Das Paket bringt die .NET-Laufzeit selbst mit, Spielende brauchen kein .NET. Quellstände bis 1.1.0.0 bauen weiter mit Godot 4.5.1 .NET und dem .NET 8 SDK, der [Windows-Workflow](.github/workflows/windows-paket.yml) wählt die passende Engine selbst.

Im Projektverzeichnis in PowerShell mit dem Pfad zur Godot-.NET-Anwendung in `$env:GODOT` starten. Ein eigenes Ausgabeziel außerhalb des Projekts verwenden.

```powershell
pwsh -NoProfile -File native/TalTests/Build-Weitental.ps1 -Godot $env:GODOT -Output ../Pruefung
```

Für einen gezielten Entwicklungsbuild des Sommermorgens `-Gezielt` anfügen. Beide Varianten prüfen den Spielkern mit `--regen` und den Client mit `--tal-bench --tal-regen`. Die vollständige Testfolge samt Mehrjahreslauf bleibt dem Standardaufruf vorbehalten. Archivprüfung, Entpacken und Spielstart sind in beiden Fällen eigene Schritte.

Der Ablauf baut die Tests und das [3D-Spiel](native/Tal/project.godot), importiert Ressourcen und exportiert das Windows-Paket. Während des Exports deaktiviert das Skript die Wiederverwendung von MSBuild-Prozessen und den gemeinsamen Compiler, damit sie den Ausgabekanal nach dem Export freigeben. Die bisherigen Werte werden auch nach einem Fehler wiederhergestellt. Bei Erfolg erscheint der genaue Archivpfad hinter `ZIP=`. Diesen Pfad in der folgenden Abfrage eingeben, solange der zugehörige Exportordner daneben liegt.

```powershell
$zip = Read-Host "Pfad der erzeugten ZIP"
python -B native/TalTests/check_package.py "$zip" --compare
Get-FileHash -LiteralPath $zip -Algorithm SHA256
```

Im entpackten Spielordner prüft `./Spieltest.ps1` den Start mit der mitgelieferten Laufzeit und den Verkauf über zwei Prozesse. Für die zusätzliche Ladeprobe den Pfad zum Ordner [Fixtures](native/TalTests/Fixtures) aus dem Checkout an `-Referenz29` übergeben. Das Skript verifiziert beide Dateien per SHA-256 und arbeitet mit Kopien im Testordner. Der isolierte Suchpfad schließt ein installiertes SDK aus der Laufzeitsuche aus. Die [Prüfung auf GitHub](TESTING.md#prüfung-auf-github) führt Bau, Archivprüfung und diesen Start mit Altstand bei jedem Pull Request auf einem Windows-Runner ohne Grafikkarte aus. Die Prüfung auf einem frischen Windows-Rechner bleibt separat.

Bei Fehlern den Export vor Veröffentlichung korrigieren. Paketprüfung, tatsächlicher Start unter Windows und manuelle Spielprüfung jeweils mit dem geprüften Stand dokumentieren. Die ZIP und **SHA256SUMS.txt** als zwei Anhänge derselben Freigabe bereitstellen. Beide direkten Downloadlinks in den Versionshinweisen angeben. Der Prüflauf in [TESTING.md](TESTING.md) vergleicht den veröffentlichten Download mit dem Archivprotokoll und der Prüfsummendatei.

### Wie bleibt das geprüfte Paket erhalten?

Der [Windows-Auftrag](.github/workflows/windows-paket.yml) lädt die beiden Dateien beim ersten Durchlauf gemeinsam hoch. Ein erneuter Lauf vergleicht bereits vorhandene Anhänge mit dem Windows-Nachweis des ausgecheckten Tags. Fehlt einer der Anhänge oder der zugehörige Beleg, bleibt der Bestand unangetastet. Bei einer Abweichung zuerst Tag, Windows-Lauf, Dateigröße und SHA-256 der tatsächlich geprüften ZIP abgleichen. Eine geänderte Ausgabe braucht eine eigene Freigabe.

Bei 1.0.0.0 bezog sich der [Archivbeleg](docs/Weitental2/Tests31/Windows-Archiv.txt) auf einen unter Linux erstellten Export mit 275 788 520 Bytes. Der [Windows-Lauf](https://github.com/themakina/Bloom-Prosper/actions/runs/50026581551) erstellte später die [veröffentlichte ZIP](https://github.com/themakina/Bloom-Prosper/releases/tag/release-1.0.0.0) mit 278 988 938 Bytes. Die Summen gehören zu zwei verschiedenen Dateien. Für 1.1 und 1.2 gibt es ebenfalls keinen versionsgebundenen Windows-Einzelbeleg im jeweiligen Quell-Tag. Ab 1.3 hält jede Freigabe ihren eigenen [Windows-Nachweis](docs/Weitental2/Freigaben/) fest.

[Frühere Fassung im Archiv](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/BUILD_WINDOWS.md)
