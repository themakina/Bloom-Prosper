# Bloom & Prosper – Testbericht 0.2.0.2

14. Dezember 2026 · [Master-Konzept](MASTER_CONCEPT.md) · [Prüfregister](FEATURE_REGISTRY.md)

Spielquellen ec2544b, Godot 4.5.1 .NET, .NET SDK 8.0.428, Linux x64. Der Quellstand nach diesem Commit ergänzt die Dokumentation und Prüfprotokolle. Die älteren Namen in Testausgaben und Projektpfaden bezeichnen interne Entwicklungsversionen.

## Was tatsächlich geprüft wurde

| Prüfung | Ergebnis | Beleg |
| --- | --- | --- |
| Ein ausbaubarer Hof | Aus 576 m² wurden durch einen regulären Kauf für 115 € insgesamt 1.152 m². Die Kasse sank von 579 € auf 464 €. Gleiche Person, Haus, Brunnen und Standortzahl. Eine zweite Buchung über denselben Knopf ist ausgeschlossen | [Szenentest](../../native/Tal/FarmPlaythrough.cs) und [Bildlauf](Tests/Bildpruefung.txt) |
| Sämtliche sieben Zukäufe | Vier Seeds, je 2.500 € isoliertes Testbudget. Anschließend eine gemeinsame Beetgruppe über acht Flächen. Laufende Aussaat gespeichert und fortgesetzt. Dorf blieb für Kauf und Bebauung gesperrt | [ExpansionTests](../../native/TalTests/ExpansionTests.cs) und [Protokoll](Tests/Build-und-Spieltests.txt) |
| Wirtschaft vom Handstart aus | Ein alternativer Zweig desselben Durchlaufs verwendet das Guthaben an Tag 37 für Stall, Küche, Tiere und Erdbeeren. Bis Tag 44 ein Küken, Konfitüre am Hof und Lieferung von Eiern an den Dorfmarkt durch Mira. Verdienst und Reservierungen geprüft | [Exportierter Linux-Client](Tests/Spielablauf-Linux.txt) |
| Garten und Wachstum | Reihen und Eckgärten auf je sechs Höfen für je 42 Tage. Vergleich von Stand, Bewässerung, Wegaufwand und Landkauf. Die Ergebnisse sind für diese Eingabefolgen gültig | [Build und Simulation](Tests/Build-und-Spieltests.txt) |
| Tierbestand | Beim Standardstart mit Seed 263 konnte der Stall ab Tag 5 gekauft werden. Separater Versuch mit 240 € Startbudget, drei Hennen und einem Hahn über 120 Nächte. 270 Eier verkauft, 240 Portionen Weizen und 240 l Wasser verbraucht, 1.763 € Endbestand. Wöchentlicher Speicherzyklus | [FlockTests](../../native/TalTests/FlockTests.cs) |
| Verarbeitung | Materialmangel, Wasser, Abbruch, Reservierung, getrennte Küchen, Qualitätsstufen, Verderb vor und nach Abholung, volles Lager, Verkauf | [WorkshopTests](../../native/TalTests/WorkshopTests.cs) |
| Spielstände und Neustart | Rückfrage bei F9 und beim aktiven Platz, keine F5-Buchung im Dialog. Kauf bei Abbruch behalten und nach bestätigtem Laden verworfen. Laufender Verkauf in neuem Prozess genau einmal bezahlt. Zwei alte Referenzstände einmal übernommen, Originale unverändert | [Erster Start](Tests/Startprobe.txt) und [Bedienung](Tests/Spielablauf-Linux.txt) |
| Historischer Kern | Elf Testgruppen. Darunter drei Seeds über je 50 Jahre. Diese Langzeitprobe gilt nur für den früheren Kern | [Bloom.Core](Tests/Bloom-Core.txt) |
| Windows-Export | Aus einem frischen Git-Archiv erzeugt. EXE für x64, PCK, Bibliotheken, Laufzeit, Lizenzen, ZIP-Prüfsummen und Inhalt mit Exportordner verglichen | [Dateiprüfung und SHA-256](Tests/Windows-Archiv.txt) |

Der Spieltest nutzt die echten Schaltflächen und die Projektion in die Spielwelt für gezielte Interaktionen wie den Grundstückskauf. Wiederholte Anbauzyklen und einige Bauaufträge laufen direkt über die Simulationsbefehle. Die abweichenden Entscheidungen ab Spieltag 37 wurden getrennt getestet. Der Kontostand wurde dabei nicht doppelt ausgegeben.

## Darstellung und Grenzen

Die virtuelle Testanzeige lief mit OpenGL Compatibility und Mesa llvmpipe bei 1280 × 720. Je vierzehn Ansichten wurden aus dem laufenden Projekt und dem [Linux-Export](Tests/Bildpruefung-Export.txt) erzeugt. Intern kontrolliert wurden vor allem die Kaufvorschau, die neue gemeinsame Außengrenze, die Betriebsübersicht, der Auslauf, die Stallliste, die Küche und der Verkauf. In früheren Läufen beendete ein Zeitlimit der virtuellen Anzeige die Verbindung nach 45 Sekunden ohne Nachrichten. Nach Anpassung des externen Testfensters lief die finale Projektprüfung einschließlich Fensterabbau durch. Das Spiel benötigt dieses Testfenster nicht.

Der feste Zeitschritt dient nur reproduzierbaren Eingaben. Hieraus lassen sich keine FPS, Frametimes oder Aussagen zur RTX 3060 oder 5080 ableiten. Die Prüfung umfasst weder das Starten der EXE unter Windows noch menschliche Spielabnahme, Lautsprechertest, Langzeitbetrieb der gesamten Welt oder einen Vergleich mit Forward+. Vor einer Freigabe auf einem echten Windows-PC testen, besonders Schriftgrößen, Kamerafahrten, Gänge entlang Gebäuden, Ton und das erneute Öffnen eines gespeicherten Hofs.

## Lokal nachbauen

Im Projektordner mit .NET SDK 8, Godot 4.5.1 .NET, passenden Exportvorlagen und PowerShell 7 arbeiten. Für die Python-Paketprüfung genügt Python 3.

```powershell
dotnet run --project native/Checks -c Release
dotnet run --project native/TalTests -c Release
pwsh -NoProfile -File native/TalTests/Build-Weitental.ps1 -Godot "C:\Godot\Godot_v4.5.1-stable_mono_win64_console.exe"
```

Der Export erzeugt einen eigenen Unterordner in dist und nennt zum Schluss den ZIP-Pfad. Für eingeschränkte Build-Umgebungen wurden DOTNET_PROCESSOR_COUNT=1 und UseSharedCompilation=false gesetzt. Das entpackte Windows-Paket enthält Spieltest.ps1. Die freiwillige Prüfung startet zwei isolierte Prozesse und beendet sie bei Zeitüberschreitung. [Der Testablauf](Tests/Pruefskript-Linux.txt) wurde mit dem Linux-Export und einem lokalen Startskript geprüft. Das ist keine Windows-Ausführung. Zusätzliche Kontrollmöglichkeit mit `python native/TalTests/check_package.py PFAD_ZUR_ZIP`. Der Zusatz `--compare` erwartet den exportierten gleichnamigen Ordner neben dem Archiv.
