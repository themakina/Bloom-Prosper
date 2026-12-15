> **Historische Fassung** · [Aktuelle Seite](../../BUILD_WINDOWS.md) · [Archivübersicht](README.md)
>
> Angaben zu Zweigen, Befehlen, Downloads und Prüfergebnissen gelten für die damaligen Stände.

# Windows-Build · Bloom & Prosper 0.2.0

> 3D · 0.2.0.19 · [Export und Prüfung](../../docs/Weitental2/TESTING.md) · [Wiederholbarer Ablauf](../../DEVELOPMENT_STANDARDS.md). BloomSpiel0219.zip komplett entpacken, dann BloomAndProsper.exe starten. Bildvergleich.ps1 ist eine freiwillige lokale Zusatzmessung. Die Windows-Ausführung steht aus.

## Neue Paketprüfung in 0.2.0.18

Das Windows-Archiv enthält Spieltest.ps1 als freiwilligen Funktionstest neben der EXE. Der Test prüft die sechs neuen Liefer- und Lagerabläufe im Godot-Protokoll und den Neustart bei 43,26 € in beiden Dezimalschreibweisen. Er schreibt in einen eigenen Testordner. Die feste Bildrate dient nur der Eingabewiederholung. Der eigentliche Benchmark verwendet keine feste Bildrate.

Der Linux-Prüflauf führt den unveränderten PowerShell-Steuerteil mit dem echten Godot-Linux-Client aus. Der [Prüfadapter](../../native/Tools/spieltest_probe.py) übergibt nur auf Linux die Skriptargumente an diesen Prozess. Getrennte Protokolltests prüfen einen falschen Betrag, eine fehlende Szene und einen hängenden Kindprozess. Die Dateiüberprüfung verlangt außerdem das tatsächlich mitgelieferte Skript und die unveränderte Anleitung aus dem Quellprojekt. Windows und PowerShell 5.1 müssen noch auf einem entsprechenden Gerät geprüft werden.

> 3D · 0.2.0.18 · [Paket bauen](../../native/TalTests/Build-Weitental.ps1) · [Gesamtprüfung](../../BESTANDSSCHUTZ.md) · [Linux- und Exportnachweis](../../docs/Weitental2/TESTING-0.2.0.18.md). Das Archiv vollständig entpacken. Die Windows-Abnahme am Gerät steht aus.

> Der historische Fachtext bleibt als Referenz erhalten. Für die laufende 3D-Fassung gelten [Master und Prioritäten](../../docs/Weitental2/MASTER_CONCEPT.md), [Architektur](../../docs/Weitental2/ARCHITECTURE.md) und [Migrationsbefunde](../../MIGRATION_MATRIX.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](../../docs/Weitental2/TESTING-0.2.0.18.md) und das [Prüfregister](../../FEATURE_REGISTRY.md).

## Für Spieler

Die portable Ausgabe enthält `BloomAndProsper.exe`, `BloomAndProsper.pck` und `data_BloomAndProsper_windows_x86_64`. Entpacke alle Dateien zusammen. Starte die EXE mit normalen Benutzerrechten. Die .NET-Laufzeit und die [Kurzanleitung](../../native/SPIELSTART.txt) liegen bei. Spielstände liegen außerhalb des Installationsordners. Das ZIP enthält eine unsignierte Vorabfassung. Die eigentliche Abnahme unter Windows steht aus.

Für das ausgelieferte Archiv `Bloom-Prosper-0.2.0-Windows-x64.zip` ergibt `Get-FileHash .\Bloom-Prosper-0.2.0-Windows-x64.zip -Algorithm SHA256` den Wert `457c7540967b95c1602270624ec2b8bd7a750843cb770790ebb824d344c80e03`.

## Reproduzierbarer Export aus dem Quellprojekt

Der geprüfte Build verwendet [Godot 4.5.1 stable .NET und dessen .NET-Exportvorlagen](https://godotengine.org/download/archive/4.5.1-stable/), das [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) in Version 8.0.428 und PowerShell 7.4.13. Die Werkzeuge gehören auf den Entwicklungsrechner. Zur erstmaligen Installation von Vorlagen, SDK und NuGet-Paketen kann der Entwicklungsrechner Internetzugang benötigen.

1. Das Quellpaket entpacken. Godot in der **.NET-Variante** entpacken und den danebenliegenden Ordner GodotSharp erhalten. Im Editor unter „Editor → Exportvorlagen verwalten“ die passende .NET-TPZ-Datei installieren.
2. In PowerShell im Projektordner `dotnet --list-sdks` aufrufen. Das SDK 8.0 muss vorhanden sein. Das Spielprojekt befindet sich in `native/Client/project.godot`.
3. Im folgenden Aufruf den lokalen Pfad zur Konsolenfassung des Editors eintragen. Das Skript wählt für jeden Lauf einen eigenen Ausgabeordner unter `dist`.

```powershell
$Godot = 'C:\Tools\Godot\Godot_v4.5.1-stable_mono_win64_console.exe'
pwsh -NoProfile -File .\native\Tools\Build-Windows.ps1 -Godot $Godot
```

Für eine Debugausgabe am Ende `-DebugGame` ergänzen. Die Freigabevariante wurde mit diesem Skript unter Linux aus einem frischen Git-Export gebaut. Das Skript prüft den Kern, baut den Client, importiert Ressourcen, spielt einen Tag in einem temporären Profil, startet diesen Hof erneut, exportiert das Windows-Preset und kontrolliert erforderliche Laufzeitdateien. Es kopiert Lizenztexte und Anleitung und gibt den ZIP-Pfad und seine SHA-256-Prüfsumme aus. Eine andere Umgebung kann abweichende Dateizeitstempel und Archivprüfsummen ergeben.

Das [Exportpreset](../../native/Client/export_presets.cfg) legt x86-64, Anwendungssymbol, Version, Namen und den separaten Ressourcencontainer fest. Beide Lösungen mit der Endung `.sln` gehören zum Quellbaum. Der Godot-Export erwartet die gleichnamige Client-Lösung direkt neben dem Projekt.

## Abnahme auf Windows

Im entpackten Spielordner kann eine technische Prüfung über `pwsh -NoProfile -File .\Windows-Test.ps1` gestartet werden. Sie startet die echte EXE mit einem isolierten Testhof und einem zweiten Prozess, kontrolliert die Abschlussmeldungen und nennt die Protokolle und Kontrollbilder. Das Skript wurde syntaktisch geprüft. Der Lauf unter Windows ist noch ausstehend.

Anschließend auf einem Rechner ohne SDK und offline normal starten. Eingabe und Ton prüfen, einen zweiten Hof anlegen, einen Browserexport importieren, einen Screenshot und eine Kopie schreiben, neu starten und die Bilanz vergleichen. Die bisherige Ausgabe in einem anderen Ordner behalten. Keine Speicherstände im Installationsordner ablegen.

## Wenn der Export abbricht

- Bei fehlendem Godot.NET.Sdk die .NET-Ausgabe, lokale NuGet-Quellen und die Wiederherstellung der Pakete prüfen.
- Beim Erstimport gilt in [project.godot](../../native/Client/project.godot) die Einstellung `editor/import/use_multiple_threads=false`. Sie verhindert den parallelen Import der Bilder und Schriften, bei dem der Editor im Test zeitweise abstürzte. Dies betrifft nur die Projektaufbereitung. Bei einem Abbruch das Protokoll prüfen und die Ursache beheben, bevor das Paket verteilt wird.
- Wenn der Export nur eine EXE und eine PCK liefert, die Client-Lösung und den Inhalt des Datenordners kontrollieren. Ohne die Spiel- und Laufzeit-DLLs ist das Paket unvollständig.
- Der Quellstand enthält alle vorbereiteten Bilder und Katalogdaten. Der Windows-Build benötigt weder Node.js noch eine erneute Bildübertragung.

Weiterführend sind die [Godot-Kommandozeile](https://docs.godotengine.org/en/4.5/tutorials/editor/command_line_tutorial.html) und der [Windows-Export](https://docs.godotengine.org/en/4.5/tutorials/export/exporting_for_windows.html) dokumentiert.
