# Bloom & Prosper – Testbericht 0.2.0.3

14. Dezember 2026 · [Master-Konzept](MASTER_CONCEPT.md) · [Prüfregister](FEATURE_REGISTRY.md) · [Vorheriger Stand](TESTING-0.2.0.2.md)

Der Windows-Export basiert auf Git-Stand `a0689e48c398d199e0e27b5715bebdfa6b14c158`. Die nachfolgende Dokumentation ergänzt die Protokolle. Geprüft wurde unter Linux x64 mit Godot 4.5.1 .NET, .NET SDK 8.0.428 und PowerShell 7. Die Spiel- und Testprojekte ließen sich ohne Compilerwarnungen und Fehler bauen. [Build und Prüfläufe](Tests3/Build-und-Spieltests.txt)

## Vom ersten Beet bis zur Marktlieferung

Mit 32 € auf einem neuen Hof (Seed 263) lag der Kontostand im dokumentierten Spielablauf an Tag 37 bei 579 €. Ein Grundstückskauf für 115 € vergrößerte denselben Hof von 576 auf 1.152 m² und erhielt Haus, Brunnen und Person. Im Alternativlauf finanzierte das Guthaben Stall, Hühner, Küche und Hofstand. An Tag 44 waren ein Küken, ein verkauftes Glas und die Lieferung von Eiern durch Mira nachgewiesen. Ein getrennter Zweig kaufte die Schubkarre und transportierte Beeren zum Markt. Die Alternativen nutzen denselben Ausgangsstand. Ihre Kosten und Erlöse sind getrennt.

Die [Bedienprobe](../../native/Tal/FarmPlaythrough.cs) nutzt die Schaltflächen im Spiel und simulierte Mauspositionen in der 3D-Ansicht. Wiederholte Anbauzyklen und ein Teil der Bauaktionen rufen die normalen Simulationsbefehle direkt auf. Ein Prozesswechsel während eines Radieschenverkaufs ergab nach der Übergabe genau einmal 43 € aus ursprünglich 32 €. Getestet wurden auch Anlegen, Umbenennen, Wechseln und Löschen von Profilen, Abbruch des Neuladens und die Auswahl einer laufenden Lieferung nach dem Laden. [Protokoll des exportierten Linux-Spiels](Tests3/Spielablauf-Linux.txt)

## Wie viel Arbeit spart die Schubkarre?

[RouteTrials](../../native/TalTests/RouteTrials.cs) erzeugt je Hoflayout 18 reife Radieschen. Die Testhöfe erhalten einmalig 400 € Versuchskapital für die Vergleichskäufe. Saat, Pflege, Wege und Ernte folgen den regulären Regeln. Für jedes Transportmittel beginnt die Ernte mit derselben gespeicherten Ausgangslage des jeweiligen Gartens. Gemessen wird ab Auftragsbeginn bis zur letzten Einlagerung. Der Marktweg ist ausgeklammert.

| Transportmittel | Wege zum Haus | Rechteck auf Wiese | L-Form mit Kurvenweg |
| --- | ---: | ---: | ---: |
| Korb mit 6 Plätzen | 3 | 108,4 m · 196,6 Spielminuten | 105,8 m · 169,1 Spielminuten |
| Großer Korb mit 14 Plätzen | 2 | 85,0 m · 163,1 Spielminuten | 77,4 m · 136,7 Spielminuten |
| Schubkarre mit 24 Plätzen | 1 | 60,1 m · 127,9 Spielminuten | 54,1 m · 111,0 Spielminuten |

Die Erntechargen waren innerhalb jedes Layouts identisch. Bei diesen Anordnungen verkürzte die Schubkarre die Erntestrecke gegenüber dem kleinen Korb um etwa 45 bzw. 49 Prozent. Die beiden Höfe unterscheiden sich auch in Lage und Bodenbelag. Der isolierte Vorteil einer bestimmten Beetform lässt sich daraus nicht ableiten. Für kleine Erntemengen reicht weiterhin der Handkorb.

## Kritische Fehlerfälle und Nachweise

| Risiko | Prüfergebnis unter Linux |
| --- | --- |
| Ein neu eingelagertes, früher verderbendes Ei ersetzt die bereits versandte Ware | [DispatchTests](../../native/TalTests/DispatchTests.cs) reproduzierte den Fehler vor der Korrektur. Die fest reservierte Charge erreicht jetzt den Käufer. Das später eingesammelte Ei bleibt verfügbar und verdirbt zum ursprünglichen Termin. |
| Doppelte Buchung oder Warenverlust beim Abbruch | [HaulTests](../../native/TalTests/HaulTests.cs) und DispatchTests prüfen beide Personen. Abbruch nach Abholung sperrt die Ware bis zur Rückkehr. Auch während des Entladens kann gespeichert werden. Parallel darf nur der freie Teil der Ware verkauft werden. |
| Doppelte Abholung, ungültige Liefereinheit oder überlagerte Baum- und Beetaufträge | [StoreTests](../../native/TalTests/StoreTests.cs) verwerfen unzulässige Ladungen und doppelte Aufträge. [OrchardTests](../../native/TalTests/OrchardTests.cs) prüfen Folgeaufträge während der Pflanzung. Die gültige Pflanzung bleibt speicherbar. |
| Doppelkosten, Zaun blockiert Eingang, unpassierbares Grundstück | [LinearBuildTests](../../native/TalTests/LinearBuildTests.cs) prüfen unter anderem 276 Zellen, Geldmangel, Kreuzungen, Grundstücksgrenzen und Rücknahme. [SketchChecks](../../native/Tal/SketchChecks.cs) prüfen Bogen, Breite, Freihandzaun und 14 manuell angelegte Beete über Eck. |
| Spätere Änderungen beschädigen bisherige Abläufe | Zwei Layouts über je sechs Seeds und 42 Tage, sieben Flächenkäufe auf je vier Karten, Obst, Wasser, Lager, Zonen, drei Hennen und ein Hahn über 120 Nächte sowie parallele Küchen. [Simulation und Build](Tests3/Build-und-Spieltests.txt) |
| Spielstand wird nach Löschen erneut importiert | [Erster Start](Tests3/Startprobe.txt) prüft die einmalige Übernahme zweier früherer Teststände mit Auswahl, unveränderte Originale sowie eine Installation ohne Vorgänger. |
| Langzeitverhalten | [Elf Gruppen des historischen Kerns](Tests3/Bloom-Core.txt) einschließlich drei Seeds über je 50 Jahre bestanden. Für die gesamte 3D-Welt steht ein entsprechender Langzeitlauf aus. |

## Bildprüfung, Export und Grenzen

Erzeugt wurden intern je 18 Ansichten des [laufenden Projekts](Tests3/Bildpruefung.txt) und des [Linux-Exports](Tests3/Bildpruefung-Export.txt) unter OpenGL Compatibility mit Mesa llvmpipe bei 1280 × 720. Stichproben umfassten Start, Unterkunft, Schubkarre, Erntestand, Handel, Ausbau, Kurvenvorschau und L-Garten. Elf Ansichten waren bytegleich, bei sieben betrug der normierte [Bildunterschied](Tests3/Bildvergleich.txt) höchstens 0,000418 (RMSE). Das prüft Abweichungen zwischen Ausführungen. Die künstlerische und menschliche Spielabnahme steht aus. Die virtuelle Anzeige meldet fehlende Wayland-Erweiterungen. Ein früher Projektlauf erreichte alle Spielprüfungen und den Fensterabbau, endete aber erst durch ein Zeitlimit. Beide abschließenden Läufe endeten regulär mit Code 0. Die Ursache des einmaligen Hängers ist offen.

[CameraChecks](../../native/Tal/CameraChecks.cs) prüfen Mausanker, Bewegung mit Zeitschritten von 1/30, 1/60 und 1/144 Sekunde, Dachabstand, 144 Bodenproben und Materialrücksetzung. Der feste Zeitschritt dient nur reproduzierbaren Eingaben. Leistung auf der RTX 3060 Laptop bzw. RTX 5080, Forward+, Ton, reale Eingabegeräte und Laufzeit unter Windows bleiben ungeprüft.

Der [Windows-Export](Tests3/Windows-Archiv.txt) wurde aus einem frischen Git-Archiv erzeugt. Die Prüfung umfasst PE32+ für x64, PCK, die drei Spielbibliotheken, .NET, Lizenzen und alle 198 ZIP-Einträge samt CRC und Bytevergleich mit dem Exportordner. PowerShell startete unter Linux zwei eigenständige Testprozesse. Eine [zusätzliche Zeitprobe](Tests3/Pruefskript-Linux.txt) verwendete einen 40 Sekunden wartenden Testprozess. Das Skript meldete nach einer Sekunde den Abbruch mit Fehlercode 1. Anschließend war die Prozess-ID nicht mehr aktiv.

## Lokal nachbauen

Im Projektordner mit .NET SDK 8, Godot 4.5.1 .NET, passenden Exportvorlagen und PowerShell 7 arbeiten. Für die Python-Paketprüfung genügt Python 3.

```powershell
dotnet run --project native/Checks -c Release
dotnet run --project native/TalTests -c Release
pwsh -NoProfile -File native/TalTests/Build-Weitental.ps1 -Godot "C:\Godot\Godot_v4.5.1-stable_mono_win64_console.exe"
```

Der Export erzeugt einen eigenen Unterordner in dist und nennt zum Schluss den ZIP-Pfad. Für eingeschränkte Build-Umgebungen wurden DOTNET_PROCESSOR_COUNT=1 und UseSharedCompilation=false gesetzt. Das entpackte Windows-Paket enthält Spieltest.ps1. Die freiwillige Prüfung startet zwei isolierte Prozesse und beendet sie bei Zeitüberschreitung. [Der Testablauf](Tests3/Pruefskript-Linux.txt) wurde mit dem Linux-Export und einem lokalen Startskript geprüft. Das ist keine Windows-Ausführung. Zusätzliche Kontrollmöglichkeit mit `python native/TalTests/check_package.py PFAD_ZUR_ZIP`. Der Zusatz `--compare` erwartet den exportierten gleichnamigen Ordner neben dem Archiv.
