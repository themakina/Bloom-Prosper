# Weitental 1 – Prüfbericht und Build

> Historischer Stand Weitental 1. [Aktuelle Version und Spielanleitung](../../WEITENTAL.md).

[Master](MASTER_CONCEPT.md) · [Register](FEATURE_REGISTRY.md) · [Architektur](ARCHITECTURE.md)

**14. Dezember 2026 · Spielcode 6a018eb · Basis 34f4351**
Godot 4.5.1 .NET, SDK 8.0.428, Linux x64. Der Windows-Export wurde aus einer frischen Git-Kopie in einem Verzeichnis mit Leerzeichen erzeugt. Alle 128 versionierten Dateien von Tal, TalCore, TalTests und Core stimmen nach dem Export bytegenau mit der Arbeitsfassung überein. Die nachfolgenden Dokumentationsänderungen beeinflussen den Build nicht.

## Spielabläufe

[Ergebnisse der 3D-Tests](Tests/Weitental.txt) · [Testquellen](../../native/TalTests) · [Bedientest](../../native/Tal/Playthrough.cs)

Zwei Strategien ab dem manuellen Spielbeginn, je sechs Seeds (1, 263, 9331, 182971, 2357189 und 4294967295), je 42 Tage. Die Zeitpunkte geben den spätesten erfolgreichen Kauf innerhalb dieser Läufe an. Die Mengen sind Summen über sechs Höfe.

| Strategie | Hofstand bis | Regenstation bis | Land bis | Verkauft | Aushilfswege | Automatisch gegossen |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Reihenbeete, allein | Tag 5 | Tag 11 | Tag 19 | 790 Stück | 0 | 3.144 l |
| Eckgarten, Mischanbau, Aushilfe | Tag 6 | Tag 8 | Tag 13 | 644 Stück | 6 | 3.210 l |

Es sind 504 simulierte Hoftage über zwölf Partien. Beide Strategien finanzierten alle drei Ausbauschritte. Das ist ein Erreichbarkeitstest. Der Versuch variiert gleichzeitig Bepflanzung, Standort und Arbeitsteilung. Ein einzelner Vorteil der Aushilfe lässt sich daraus nicht ableiten. Preise, optimale Wege und Spielspaß sind weiter zu prüfen.

- WayTests vergleicht Wegkosten in 48 Fällen mit einer unabhängigen Suche. Die Tests prüfen unter anderem Diagonalen, Abkürzungen und Hindernisse.
- WaterTests und PlayTests prüfen Verbrauch, leere Reserven, Überlappungen, Zugänglichkeit, Kosten und ungültige Pflegefolgen. ZoneTests deckt eine nicht rechteckige Gruppe, begrenzte Saat, Bewässerung, Ernte, Entfernen und Neuladen ab.
- OrchardTests deckt Abbruch, Jahreszeiten, Feuchte, Nachbarbaum, Ertrag, Verkauf, Rodung und Verderb ab. StoreTests prüft Beschädigungen, Sicherungen und unzulässige Zustände.
- [Linux-Release](Tests/Linux-Spiel.txt) startete zweimal in getrennten Prozessen. Seed 263, 32 €, Beet, Saat, 10 l Wasser, zwei Tageswechsel, Ernte und Verkauf. Beim Speichern ist der Verkauf unterwegs. Nach dem Neustart stehen 43 € und null Restware im Hof. Ein weiteres Laden erzeugt keinen zweiten Erlös. Auch die gespeicherte Zone, der Apfelbaum, die Umbenennung zu Karl, der Wechsel zum Bauern, das gezielte Löschen nach Abbruch und der Menüpunkt zum Beenden wurden geprüft.
- Beim [regulären Erststart](Tests/Erststart-Linux.txt) ohne Testargumente in einem leeren Linux-Benutzerordner entstand ein Hof. Sein Dateihash blieb beim zweiten kurzen Start gleich. Beide Starts liefen ohne Grafik. Das ergänzt die abgesonderten Bedienläufe.
- [Elf Testgruppen des ursprünglichen Kerns](Tests/Bloom.Core.txt) bestanden, einschließlich drei Seeds über je 50 Jahre. Diese Langläufe decken den alten Kern ab. Ein Langzeittest dieser Dauer für die vollständige 3D-Welt steht aus.

## Grafik und Ton

[Godot-Projekt](Tests/Grafik-Editor-Linux.txt) · [Linux-Export](Tests/Grafik-Spiel-Linux.txt) · [Drei Wiederholungen](Tests/Grafik-Wiederholungen.txt)

Unter virtuellem Wayland und OpenGL Compatibility auf Mesa llvmpipe wurden bei 1.280 × 720 Start, Reife, Handel, Dorf, Ausbau und Hofstand geprüft. Das Spiel erzeugte jeweils sechs Bilder zur internen Kontrolle. Die drei seriellen Wiederholungen des Linux-Exports mit zwei .NET-Prozessoren, drei Software-Renderer-Threads und deaktiviertem VSync erreichten den Endmarker und schlossen das Fenster. Die Testumgebung stellt mehrere Wayland-Protokolle nicht bereit. Andere Durchläufe scheiterten bei der Anzeigeinitialisierung, der Laufzeitinitialisierung oder durch Zeitüberschreitungen beim Beenden. Die Ursache ist nicht abschließend geklärt. Ein zusätzlicher Versuch bei 960 × 540 scheiterte beim Start. Keine Freigabe für diese Auflösung.

Ein vorheriger Lauf meldete aktive AudioStreamPlaybackWAV-Instanzen beim Beenden. Der Menüablauf stoppt nun die Stimmen und lässt 180 ms reale Zeit für die Verarbeitung der Tonpuffer. Der wiederholte Test mit simuliertem Audioausgang zeigte keine solche Meldung mehr. Die Tonqualität auf echter Hardware ist offen.

Feste 60 Simulationsschritte synchronisieren die Bedienprobe. Sie belegen keine FPS. Für eine Leistungsmessung sind Fixed-FPS und Bildexport auszuschalten. Separat zu erfassen sind Bildzeiten, 1%-Low, Speicher, Eingabelatenz und Ladezeiten bei denselben Kamerafahrten. Die Ziele auf dem Legion 5 82JU mit Ryzen 5 5600H, RTX 3060 Laptop 6 GB und 16 GB RAM sind 60 FPS bei normalem Spiel und 30 FPS in großen Szenarien bei 1080p. Das geplante RTX-5080-System mit 16 GB VRAM und 32, 64, 96 oder 128 GB RAM bleibt ein zweites Prüfprofil. Beide Geräte, Forward+ und lokale Inferenz sind ungeprüft.

## Nachbauen und prüfen

Benötigt werden .NET SDK 8, Godot 4.5.1 .NET mit den passenden Mono-Exportvorlagen, verfügbare NuGet-Pakete und PowerShell 7. Aus dem Ordner Bloom-Prosper ausführen. Den Pfad zur vorhandenen Godot-Konsole anpassen.

```powershell
dotnet run --project native/Checks -c Release
dotnet run --project native/TalTests -c Release
pwsh -NoProfile -File native/TalTests/Build-Weitental.ps1 -Godot "C:\Godot\Godot_v4.5.1-stable_mono_win64_console.exe"
```

Der Build erzeugt unter dist einen neuen Exportordner, prüft beide Spielstarts im Projekt und legt das Windows-Paket ab. Bei einer Umgebung ohne lokale MSBuild-Kommunikation wurden DOTNET_PROCESSOR_COUNT=1 und UseSharedCompilation=false für den Build gesetzt. Die erste Exportprobe scheiterte an der fehlenden Solution, eine zweite an der parallelen Kommunikation der Build-Prozesse. Die Solution ist jetzt Bestandteil des Quellstands.

[Archivnachweis](Tests/Windows-Archiv.txt) · [Python-Paketprüfung](../../native/TalTests/check_package.py)

Die letztlich ausgelieferte Windows-ZIP wurde auf ZIP-Integrität, Dateinamen, PE32+ für AMD64, PCK, Versionsdaten, Bibliotheken, Laufzeit, Schriftlizenzen und Bytegleichheit mit dem Exportverzeichnis geprüft. Der Befehl für eine erneute Prüfung im entpackten Quellprojekt lautet `python native/TalTests/check_package.py PFAD_ZUR_WINDOWS_ZIP`. Die optionale Angabe `--compare` setzt den gleichnamigen exportierten Ordner neben dem Archiv voraus.

[Prüfskript unter Linux](Tests/Pruefskript-Linux.txt) · [15 isolierte Fälle mit Testprogramm](Tests/Pruefskript-Testfaelle.txt)

Im entpackten Spiel führt `pwsh -NoProfile -File .\Test-Weitental.ps1` eine optionale, isolierte Prüfung über zwei Prozesse aus. Das Skript lief hier mit dem Linux-Export über einen lokalen Starter. Eine gesonderte Prüfung mit simulierten Prozessen deckte unter anderem fehlende und doppelte Meldungen, falsche Beträge, Ausgabefehler und zwei Zeitüberschreitungen ab. Beide hängenden Testprozesse wurden beendet. Es gab keinen Start der Windows-EXE unter Windows oder Wine. Installation, Treiber, Eingabegeräte, Ton und Spielgefühl unter Windows sind ausstehend.
