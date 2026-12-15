# Bloom & Prosper – Testbericht 0.2.0.6

14. Dezember 2026 · [Bedienprüfung](UI_STANDARD.md) · [Master und Roadmap](MASTER_CONCEPT.md) · [Register](../../FEATURE_REGISTRY.md) · [Älterer Stand](TESTING-0.2.0.5.md)

Spielcode `d9ee5b974f141a06c778db84801fec2b184fbbb4`. Ein frisches Git-Archiv lieferte die Builds. Getestet wurde mit .NET 8, Godot 4.5.1 .NET, Linux x64, OpenGL Compatibility und Software-Rendering. Die Windows-Laufzeit, die beiden Referenzgeräte, der Ton und die menschliche Abnahme stehen aus.

## Regen, Boden und Pflanzen

Im [Spieltest](Tests6/Spielablauf-Linux.txt) werden die regulären Anbau- und Verkaufszyklen bis Tag 37 durchlaufen. Am Regentag zeigen Wiese und sechs unbepflanzte Freilandbeete 100 % Feuchte. Am ersten trockenen Morgen, in diesem Lauf Tag 38, bleiben 75 %. Die Ansichten `rain` und `after-rain` stammen aus dem Spiel. Die [Aufnahmen](Tests6/Spielbilder.sha256) führen die Prüfsummen beider Zustände.

Die isolierten [Regenprüfungen](../../native/TalTests/RainTests.cs) steuern die Vorhersage im Testhof gezielt. Sie belegen, dass eine Prognose allein kein Wasser liefert. Vorhandene und gerade erst angelegte Außenbeete nutzen den Regen. Das manuelle Gießen dieser Beete bleibt gesperrt. Der Tank erhält ohne Sammler keinen Zulauf. Neue Beete am Folgetag übernehmen die Reserve der Wiese. Vier trockene Morgen senken sie auf null. Ein Wert oberhalb von 100 ist im Spielstand unzulässig.

Im technischen Test mit erhöhtem Kaufkapital erhält der Sammler 24 l. Eine geschützte Kultur benötigt 5 l aus der Station. Auf dem nächsten Regentag sind 43 l in der Tonne. Weitere Niederschläge überschreiten die Tankgrenze von 60 l nicht. Die manuelle Alternative bringt 10 l per Gießkanne ins Gewächshaus. Speichern und Laden am Regentag liefert dieselben Bytes und keinen doppelten Zulauf.

Der [Artenvergleich](Tests6/Pflanzenbedarf.txt) verwendet pro Art ein Freilandbeet und eine bereitgestellte Saatportion. Der Versuch prüft Gießsperre, Verbrauch, Restreserve und den zweiten Wachstumsschritt. Lavendel, Radieschen, Möhre, Erdbeere und Sonnenblume wachsen ein zweites Mal. Kopfsalat, Tomate und Kürbis warten auf Wasser. Die Vergleichsprobe läuft separat über [tests/Regenprobe.sh](../../tests/Regenprobe.sh) mit Bash und .NET 8. Keiner dieser Tests bescheinigt ein Schadensmodell für Überwässerung oder reale agronomische Bedarfswerte.

## Interaktion und Ressourcenschutz

Die [Bedienfolge](../../native/Tal/InteractionChecks.cs) läuft zusätzlich zum bisherigen [Spielablauf und Neustart](Tests6/Spielablauf-Linux.txt). Sie arbeitet mit tatsächlich aufgebauten Menüs in Godot. Die Mehrzahl der Schaltflächen wird über ihre aktuellen Trefferflächen ausgelöst. Die Geländepinselprobe sendet Mausereignisse an den Viewport, weitere Bewegungen und Tasten gehen über die Eingabemethoden. Andere Parameter werden als Godot-Feldwerte und Signale getestet. Zeitaufwendige Laufwege und Anbauzyklen können bis zum Abschluss vorgespult werden. Die [Aufnahme](Tests6/Aufnahme.txt) zu dieser Probe enthält Zeitsprünge.

| Versuch | Beobachtung |
| --- | --- |
| Standardspiel mit 32 € | Kein Kauf der 110-€-Anlage möglich. Loslassen, zwei Esc-Eingaben und ein Wechsel ins Lager erzeugen keine Belastung. |
| Geländepinsel und Zahlenfeld | Klick auf die Reglerbahn stellt 2 m ein und lässt die Weltposition unverändert. Eingabe 30 cm bleibt nach Unterbrechung im Entwurf. Die Vorschau legt kein Gelände an. |
| Beetflächen, Suche und Aufträge | Größere Lücken reduzieren die geplante Zahl. Rücknahme und Wiederherstellung vor Auftrag funktionieren. Drei angelegte Beete werden mit Pinsel und Freihand gewählt. „Raphanu“ öffnet die passende Kultur. Die B-Taste wechselt im Textfeld nicht zum Bauen. |
| Kontext, Lager und Verkauf | Reifes Beet rechts angeklickt und im Inspektor geprüft. Drei Einheiten geerntet, über das Lager zwei angeboten. Nach der Übergabe bleibt eine und der Erlös ist gebucht. |
| Fortgeschrittener Bestand | Zweiter Ablauf mit regulärem Start und erspielten 579 € an Tag 37. 20 m² Pflaster für 60 €, zwei Schuppenmodule für 170 €, Regenstation für 110 €. Rest 239 €. Kapazität steigt von 84 auf 164. |
| Programm und Wartung | Radius 5 m, Schwelle 65 % und 19 l bleiben bis zur Bestätigung ein Entwurf. Laden erhält alle Werte. Separater [Kerntest](../../native/TalTests/PaletteTests.cs) prüft ungültige Zahlen, Trockenheit, exakten Verbrauch und einmalige Servicekosten. |
| Fenster und Kürzel | Von der Meldung zum Objekt, ein- und ausklappen, fixieren und lösen, zwei Profile schreiben und neu lesen, links andocken, frei verschieben und zurücksetzen. W ist reserviert, P öffnet nach Neubelegung die Suche. F6 und Esc setzen und lösen den Fokus. |

**Korrekturen aus der Probe.** Der manuelle Ertrag eines Radieschenbeets liegt bei einer Einheit. Bei nur einem verkäuflichen Stück blendet der Handel die Mengeneinstellung aus. Die Mengenprobe benutzt drei tatsächlich abgeerntete Beete. Die Bedienprobe speichert in einem eigenen Ordner, damit ihr Tagesabschluss die laufende Lieferung der älteren Neustartprobe nicht überschreibt. Die Schrift- und Trefferflächen der Seitenfenster werden gemeinsam projiziert. Der Profiltest benutzt getrennte Konfigurationsdateien außerhalb der Spielstände.

Die [Registerprüfung](Tests6/Register.txt) bewahrt 2.226 historische IDs, 47 Gruppen mit abweichenden Bewertungen und 342 verknüpfte Originaleinträge. Zwölf absichtlich beschädigte Eingaben wurden erkannt. Die HTML-Logik wurde mit simulierten DOM-Elementen geprüft. Der ausstehende Einzelabgleich von 1.884 historischen Texten und das nicht vorliegende Beta-Register begrenzen die Aussagekraft.

## Vom ersten Beet bis zur Marktlieferung

Mit 32 € auf einem neuen Hof (Seed 263) lag der Kontostand im dokumentierten Spielablauf an Tag 37 bei 579 €. Ein Grundstückskauf für 115 € vergrößerte denselben Hof von 576 auf 1.152 m² und erhielt Haus, Brunnen und Person. Im Alternativlauf finanzierte das Guthaben Stall, Hühner, Küche und Hofstand. An Tag 44 waren ein Küken, ein verkauftes Glas und die Lieferung von Eiern durch Mira nachgewiesen. Ein getrennter Zweig kaufte die Schubkarre und transportierte Beeren zum Markt. Die Alternativen nutzen denselben Ausgangsstand. Ihre Kosten und Erlöse sind getrennt.

Die [Bedienprobe](../../native/Tal/FarmPlaythrough.cs) nutzt die Schaltflächen im Spiel und simulierte Mauspositionen in der 3D-Ansicht. Wiederholte Anbauzyklen und ein Teil der Bauaktionen rufen die normalen Simulationsbefehle direkt auf. Ein Prozesswechsel während eines Radieschenverkaufs ergab nach der Übergabe genau einmal 43 € aus ursprünglich 32 €. Getestet wurden auch Anlegen, Umbenennen, Wechseln und Löschen von Profilen, Abbruch des Neuladens und die Auswahl einer laufenden Lieferung nach dem Laden. [Protokoll des exportierten Linux-Spiels](Tests6/Spielablauf-Linux.txt)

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
| Spätere Änderungen beschädigen bisherige Abläufe | Zwei Layouts über je sechs Seeds und 42 Tage, sieben Flächenkäufe auf je vier Karten, Obst, Wasser, Lager, Zonen, drei Hennen und ein Hahn über 120 Nächte sowie parallele Küchen. [Simulation und Build](Tests6/Build-und-Spieltests.txt) |
| Spielstand wird nach Löschen erneut importiert | [Erster Start](Tests6/Startprobe.txt) prüft die einmalige Übernahme zweier früherer Teststände mit Auswahl, unveränderte Originale sowie eine Installation ohne Vorgänger. |
| Langzeitverhalten | [Elf Gruppen des historischen Kerns](Tests6/Bloom-Core.txt) einschließlich drei Seeds über je 50 Jahre bestanden. Für die gesamte 3D-Welt steht ein entsprechender Langzeitlauf aus. |

## Bildvergleich, Aufnahme und Windows-Paket

- 37 Ansichten des [laufenden Projekts](Tests6/Bildpruefung.txt) und dieselben 37 des [Linux-Exports](Tests6/Bildpruefung-Export.txt) in 1280 × 720, Mesa llvmpipe. [Vergleich](Tests6/Bildvergleich.txt) bestätigt 12 bytegleiche PNG-Paare und höchstens 0,000369136 normierten RMSE für die übrigen. [Prüfsummen](Tests6/Spielbilder.sha256) bezeichnen die unveränderten Bilder des Exports. Der Vergleich prüft Reproduzierbarkeit. Die bewusste Prüfung einzelner Ansichten betraf die Abstände der Felder, Lesbarkeit und Zuordnung der Planflächen.
- Projekt und Export haben ihre Bildläufe mit Code 0 beendet. Die virtuelle Anzeige meldet fehlende Fensterdekoration, Aktivierung und FIFO-Taktung. Für den grafischen Test wurde der Dummy-Audiotreiber verwendet.
- Das H.264-Video entstand aus 294 direkt im laufenden Godot-Projekt abgerufenen Bildern, 29,4 s bei 10 Bildern pro Sekunde. Die eingebetteten Kapitel ordnen den Wechsel zum zweiten Hofverlauf ein. Das gesamte Video wurde zur Kontrolle dekodiert. Der gewählte feste Zeitschritt dient der Wiederholbarkeit. Die Aufnahme liefert **keinen FPS-Benchmark**. Freie Bildrate, 1%-Low, GPU, VRAM, große Listen, lange Spielsitzungen, Auflösungen und Tastaturtests mit echten Eingabegeräten sind offen.
- Das [Windows-Archiv](Tests6/Windows-Archiv.txt) hat 198 Einträge und 71.296.053 Bytes. PE32+ x64, Spieldaten, Assemblies, .NET-Dateien, Lizenzen und CRC wurden geprüft und alle Inhalte mit dem Export verglichen. **Kein Start unter Windows.** Die automatisierte Prüfung des [PowerShell-Skripts](Tests6/Pruefskript-Linux.txt) benutzte den Linux-Export. Ein Testprozess, der 40 Sekunden warten sollte, wurde nach dem gesetzten Testlimit von einer Sekunde beendet. Der Fehlercode war 1 und der Prozess anschließend nicht mehr aktiv.

## Bedienprobe wiederholen

Beim Aufruf mit Godot oder dem Export muss die Umgebungsvariable `BLOOM_TAL_QA` auf ein eigenes, vorhandenes Testverzeichnis mit absolutem Pfad zeigen. Für wiederholte Läufe ein frisches Verzeichnis je Prüfung wählen. Der Neustart benutzt denselben Ordner wie der vorangehende Funktionslauf.

```powershell
$env:BLOOM_TAL_QA = (New-Item -ItemType Directory -Path (Join-Path $env:TEMP ([guid]::NewGuid().ToString()))).FullName
.\BloomAndProsper.exe --headless --fixed-fps 60 -- --tal-check
.\BloomAndProsper.exe --headless --fixed-fps 60 -- --tal-check --resume
.\BloomAndProsper.exe --resolution 1280x720 --fixed-fps 60 -- --tal-view
.\BloomAndProsper.exe --resolution 1280x720 --fixed-fps 60 -- --tal-film
```

Der letzte Aufruf schreibt JPG-Frames. Zum Verpacken mit FFmpeg im Zielordner `ffmpeg -framerate 10 -i %04d.jpg -c:v libx264 -pix_fmt yuv420p -crf 16 -movflags +faststart Spielablauf.mp4` verwenden. Die veröffentlichte Aufnahme enthält zusätzlich Kapitelmarken. Die Befehle für die EXE sind zur späteren Überprüfung unter Windows vorgesehen.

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

Der Export erzeugt einen eigenen Unterordner in dist und nennt zum Schluss den ZIP-Pfad. Für eingeschränkte Build-Umgebungen wurden DOTNET_PROCESSOR_COUNT=1 und UseSharedCompilation=false gesetzt. Das entpackte Windows-Paket enthält Spieltest.ps1. Die freiwillige Prüfung startet zwei isolierte Prozesse und beendet sie bei Zeitüberschreitung. [Der Testablauf](Tests6/Pruefskript-Linux.txt) wurde mit dem Linux-Export und einem lokalen Startskript geprüft. Das ist keine Windows-Ausführung. Zusätzliche Kontrollmöglichkeit mit `python native/TalTests/check_package.py PFAD_ZUR_ZIP`. Der Zusatz `--compare` erwartet den exportierten gleichnamigen Ordner neben dem Archiv.
