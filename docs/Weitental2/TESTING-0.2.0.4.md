# Bloom & Prosper – Testbericht 0.2.0.4

14. Dezember 2026 · [Master-Konzept](MASTER_CONCEPT.md) · [Prüfregister](../../FEATURE_REGISTRY.md) · [Vorheriger Stand](TESTING-0.2.0.3.md)

Der Windows-Export basiert auf Git-Stand `304223d967e02d06113904b907260a57993c5094`. Die nachfolgende Dokumentation ergänzt die Protokolle. Geprüft wurde unter Linux x64 mit Godot 4.5.1 .NET, .NET SDK 8.0.428 und PowerShell 7. Die Spiel- und Testprojekte ließen sich ohne Compilerwarnungen und Fehler bauen. [Build und Prüfläufe](Tests4/Build-und-Spieltests.txt)

## Der erste eigene Hang

Der [Test im 3D-Spiel](../../native/Tal/EarthChecks.cs) verwendet Seed 263 und die regulären 32 €. Die Schaltflächen öffnen das Baumenü und die Geländeplanung. Die Maus markiert 2 × 2 m. Bei 40 cm Höhe sind 32 m² einschließlich Böschungen betroffen. Die Vorschau weist 4,8 m³ Aufschüttung, 5 m³ Zukauf und 20 € Kosten aus. Vor der Bestätigung bleibt die Kasse bei 32 €. Der Auftrag dauert 22 Spielminuten zuzüglich Fußweg.

Während der Arbeit prüft derselbe Ablauf die Schaltflächen für Pause, 1×, 2× und 4×. Das Handelsmenü pausiert. Der vorzeitige Tagesabschluss wird abgewiesen. Der Zustand wird im Speicher kodiert, zurückgelesen und in eine neue Szene übernommen. Nach der Arbeit bleiben 12 € und 0,2 m³ Erde. 108 Punkte werden aus drei Winkeln auf den Bildschirm und zurück projiziert. Der zulässige Fehler liegt unter 8 mm. Der vier Meter lange Kiesweg führt den Hang hinauf und kostet 4 €. Mit 8 € Restgeld bestellt die Figur das erhöhte Beet mit Radieschen und gießt es. Dies ist ein Funktionstest mit simulierten Eingaben. Ein separater Spielstandtest führt einen Verkauf über einen echten Prozesswechsel fort.

Beim ersten Test übernahm der neue Spielstand die zuvor eingestellte Wegbreite von zwei Metern. Die gleiche Mausbewegung hätte 10 € gekostet. Beim Weltwechsel werden nun Zeichenmodus, Breite, Ausrichtung, Werkzeug und Geländeauswahl zurückgesetzt. Der erneute Ablauf prüft die vier neuen Wegstücke am Kontostand und am Zielort.

[TerrainTests](../../native/TalTests/TerrainTests.cs) behandeln fehlendes Geld, Abbruch beim Laufen und Arbeiten, Sperren, unzulässige Höhen, Manipulation der Restzeit, schiefe Fundamente, Lagerbilanz, Wiederverwendung des Aushubs und die Ladeprüfung. Zwölf Startwelten erhielten zu Testzwecken je 300 € für den Bau eines Schuppens auf einer Terrasse. Eine weitere Probe verwendet 200 € und prüft das Gewächshaus, die Saatmenge und den Wachstumsvorsprung. Der Katalogtest kontrolliert deutsche und wissenschaftliche Namen sowie Familien für acht Kulturen.

Für den Materialtest erhält nur der Testhof 20.000 €. Unter dem Testseed 781 wurden 180 Pläne kombiniert. 122 wurden ausgeführt und nach jedem Abschluss neu geladen. 58 wurden abgewiesen. Die gebuchten 18 € stimmten mit den Einzelangeboten überein. Das prüft die Bilanz und die Ablehnung ungültiger Pläne. Ob die Spielpreise und die Arbeitszeiten gut ausbalanciert sind, bleibt offen.

## Register und Nachweise

Die [Registertests](Tests4/Register.txt) prüfen die Belegung, Rückverweise und zwölf absichtliche Fehler, darunter doppelte IDs, widersprüchliche Zuordnungen, fehlende Nachweise und ungültige Aufwandspunkte. Die HTML-Suche wurde mit Node und simulierten DOM-Elementen geprüft. Ein lokaler Chromium-Starter ohne installierte Browserdatei verhinderte eine echte Browserprüfung. Darstellung, Tastaturnavigation und mobile Breiten der Registeransicht sind offen.

## Vom ersten Beet bis zur Marktlieferung

Mit 32 € auf einem neuen Hof (Seed 263) lag der Kontostand im dokumentierten Spielablauf an Tag 37 bei 579 €. Ein Grundstückskauf für 115 € vergrößerte denselben Hof von 576 auf 1.152 m² und erhielt Haus, Brunnen und Person. Im Alternativlauf finanzierte das Guthaben Stall, Hühner, Küche und Hofstand. An Tag 44 waren ein Küken, ein verkauftes Glas und die Lieferung von Eiern durch Mira nachgewiesen. Ein getrennter Zweig kaufte die Schubkarre und transportierte Beeren zum Markt. Die Alternativen nutzen denselben Ausgangsstand. Ihre Kosten und Erlöse sind getrennt.

Die [Bedienprobe](../../native/Tal/FarmPlaythrough.cs) nutzt die Schaltflächen im Spiel und simulierte Mauspositionen in der 3D-Ansicht. Wiederholte Anbauzyklen und ein Teil der Bauaktionen rufen die normalen Simulationsbefehle direkt auf. Ein Prozesswechsel während eines Radieschenverkaufs ergab nach der Übergabe genau einmal 43 € aus ursprünglich 32 €. Getestet wurden auch Anlegen, Umbenennen, Wechseln und Löschen von Profilen, Abbruch des Neuladens und die Auswahl einer laufenden Lieferung nach dem Laden. [Protokoll des exportierten Linux-Spiels](Tests4/Spielablauf-Linux.txt)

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
| Spätere Änderungen beschädigen bisherige Abläufe | Zwei Layouts über je sechs Seeds und 42 Tage, sieben Flächenkäufe auf je vier Karten, Obst, Wasser, Lager, Zonen, drei Hennen und ein Hahn über 120 Nächte sowie parallele Küchen. [Simulation und Build](Tests4/Build-und-Spieltests.txt) |
| Spielstand wird nach Löschen erneut importiert | [Erster Start](Tests4/Startprobe.txt) prüft die einmalige Übernahme zweier früherer Teststände mit Auswahl, unveränderte Originale sowie eine Installation ohne Vorgänger. |
| Langzeitverhalten | [Elf Gruppen des historischen Kerns](Tests4/Bloom-Core.txt) einschließlich drei Seeds über je 50 Jahre bestanden. Für die gesamte 3D-Welt steht ein entsprechender Langzeitlauf aus. |

## Bildprüfung, Export und Grenzen

Erzeugt wurden je 20 Ansichten des [laufenden Projekts](Tests4/Bildpruefung.txt) und des [Linux-Exports](Tests4/Bildpruefung-Export.txt) unter OpenGL Compatibility mit Mesa llvmpipe bei 1280 × 720. Erdangebot und Terrassenbeet wurden in beiden Läufen visuell betrachtet. Zwölf Bilder waren bytegleich, bei acht betrug der normierte [Bildunterschied](Tests4/Bildvergleich.txt) höchstens 0,000362 (RMSE). Die künstlerische und menschliche Spielabnahme steht aus.

Bei zwei [normalen](Tests4/hof-view-timeout.txt) [Projektläufen](Tests4/hof-view.txt) und einer Gegenprobe mit einem Szenenthread beendete das Zeitlimit den Prozess nach allen Tests und dem Fensterabbau. Die virtuelle Anzeige meldet fehlende Wayland-Erweiterungen. In einem weiteren Versuch mit regelmäßigen Lebenszeichen der Testanzeige sowie im getrennten Standardlauf des exportierten Linux-Spiels endete der Prozess regulär mit Code 0. Das grenzt die Beobachtung auf die Testumgebung ein, belegt aber keine Fehlerbehebung. Die Ursache bleibt offen.

[CameraChecks](../../native/Tal/CameraChecks.cs) prüfen Mausanker, Bewegung mit Zeitschritten von 1/30, 1/60 und 1/144 Sekunde, Dachabstand, 144 Bodenproben und Materialrücksetzung. Der feste Zeitschritt dient nur reproduzierbaren Eingaben. Leistung auf der RTX 3060 Laptop bzw. RTX 5080, Forward+, Ton, reale Eingabegeräte und Laufzeit unter Windows bleiben ungeprüft.

Der [Windows-Export](Tests4/Windows-Archiv.txt) wurde aus einem frischen Git-Archiv erzeugt. Die Prüfung umfasst PE32+ für x64, PCK, die drei Spielbibliotheken, .NET, Lizenzen und alle 198 ZIP-Einträge samt CRC und Bytevergleich mit dem Exportordner. PowerShell startete unter Linux zwei eigenständige Testprozesse. Eine [zusätzliche Zeitprobe](Tests4/Pruefskript-Linux.txt) verwendete einen 40 Sekunden wartenden Testprozess. Das Skript meldete nach einer Sekunde den Abbruch mit Fehlercode 1. Anschließend war die Prozess-ID nicht mehr aktiv.

## Lokal nachbauen

Im Projektordner mit .NET SDK 8, Godot 4.5.1 .NET, passenden Exportvorlagen und PowerShell 7 arbeiten. Die Registerprüfung verwendet Python 3.10 oder höher. Der optionale HTML-Logiktest verwendet Node.js.

```powershell
python -B native/Tools/check_registry.py
python -B native/Tools/registry.py --check
node docs/Hofgarten/register-test.cjs
dotnet run --project native/Checks -c Release
dotnet run --project native/TalTests -c Release
pwsh -NoProfile -File native/TalTests/Build-Weitental.ps1 -Godot "C:\Godot\Godot_v4.5.1-stable_mono_win64_console.exe"
```

Der Export erzeugt einen eigenen Unterordner in dist und nennt zum Schluss den ZIP-Pfad. Für eingeschränkte Build-Umgebungen wurden DOTNET_PROCESSOR_COUNT=1 und UseSharedCompilation=false gesetzt. Das entpackte Windows-Paket enthält Spieltest.ps1. Die freiwillige Prüfung startet zwei isolierte Prozesse und beendet sie bei Zeitüberschreitung. [Der Testablauf](Tests4/Pruefskript-Linux.txt) wurde mit dem Linux-Export und einem lokalen Startskript geprüft. Das ist keine Windows-Ausführung. Zusätzliche Kontrollmöglichkeit mit `python native/TalTests/check_package.py PFAD_ZUR_ZIP`. Der Zusatz `--compare` erwartet den exportierten gleichnamigen Ordner neben dem Archiv.
