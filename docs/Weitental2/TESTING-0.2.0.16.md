# Prüfbericht 0.2.0.16 · Das Pflanzenbuch

14. Dezember 2026 · [Master](MASTER_CONCEPT.md) · [Botanik](BOTANIK.md) · [Vorversion](TESTING-0.2.0.15.md) · [Vergleich](Tests16/Von0215/Vergleich.json)

## Was spielbar ist

- [Handstart und Simulation](Tests16/Build-und-Spieltests.txt) mit 69 verschiedenen Prüfkennungen. [BotanyTests](../../native/TalTests/BotanyTests.cs) erproben je zehn Kulturen als Einzelpflanze und mit drei Abständen. Sie verfolgen Saatpreis, Aufzucht, jede Folgeernte, Güte, Lieferung und Gegenzahlung. Vier weitere Fälle gehen über den Herd und das Abholen bis zum bezahlten Verkauf. Der Versuch mit Bohnen verhindert einen rohen Imbiss.
- [Bedienfolgen im 3D-Client](Tests16/Spielablauf-Linux.txt) mit 45 Kennungen einschließlich Neustart. Das [Buch](../../native/Tal/BotanyChecks.cs) wurde über echte Steuerelemente geöffnet. Die Folge vergleicht zwei Kulturformen und prüft einen gesperrten Pilz, Favorit und Notiz, Dichte, Erbsenkauf, Platzierung, Ausreifen, Speichern, Wiedereinlesen und Gewinn einer Saatportion statt Frischware.
- Der ergänzende Testgarten mit 500 € Versuchskapital zeigt alle zehn Beetkulturen im selben Hof, Preisgeschichte, drei Saatseiten und zwei neue Rezeptseiten. In der ersten Fassung scheiterte der Prüfablauf nach Verbrauch der 72 l Brunnenwasser. Jetzt verschiebt er Gießgänge bis zum nächsten verfügbaren Vorrat. Kein zusätzliches Wasser im Spiel. Der separate Handstart beginnt mit 32 € und vier Portionen Radieschensaat und zwei Portionen Karottensaat.
- Bei der [grafischen Bedienprobe](Tests16/Grafik-Linux.txt) wurden 94 Kontrollbilder im Ablauf aufgezeichnet und ausgewählte Ansichten auf Überlagerungen, Beschriftungen, Artenunterschiede und Kaufanzeigen geprüft. Die 1280 × 720 große virtuelle Anzeige und eine fest getaktete Testeingabe erlauben keine Aussage zum Spielgefühl auf dem Laptop. Audio lief ohne Lautsprecherausgabe.
- Das [Studio](Tests16/Studio.txt) prüfte die Verknüpfungen aller Originalnamen und vier unzulässige Eingaben. Ein separater Einjahreslauf testete einen Datenentwurf mit geändertem Saatpreis und vier Reihen Roter Bete. In der Ausgabe kostet diese Saat weiter 8,35 €.
- [Sechs unterschiedliche Stände](Tests16/Spielstaende.txt) aus dem Testexport 0.2.0.15 ließen sich laden und nach einem erneuten Speichern stabil lesen. Zusätzlich liegt [ein Altstand](../../native/TalTests/Fixtures/Hof0215.bloomtal) im automatischen Test. Migration beliebiger historischer Entwicklungsstände bleibt offen.

## Ein Beet über 100 Jahre

[Alle elf Zeitreihen als JSONL](Tests16/Anbau.jsonl) · [Rechenweg](../../native/TalTests/GardenYears.cs)

Pro Hof Seed 263, 32 €, ein Beet in Normdichte und 5.600 freiwillige Tageswechsel. Unkraut entfernen, je nach Bodenvorrat Kompost kaufen, bei Bedarf gießen, nach jeder Ernte den Dorfmarkt beliefern und jedes Jahr speichern und neu laden. An jedem Tag müssen Saatbestand, Geld und die Aufteilung aller Ernteeinheiten auf Lager, Verkauf und Verderb stimmen. Die Schlusskasse enthält das Startkapital. Ein einzelnes Beet ist kein Test eines Großbetriebs.

| Kultur | Ernten | Verkaufte Stück | Kompost | Wasser in l | Ausgaben in € | Erlöse in € | Schlusskasse in € |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Mangold | 2399 | 2399 | 1259 | 22342 | 12.377,00 | 26.977,42 | 14.632,42 |
| Rote Bete | 1399 | 2798 | 1399 | 17976 | 15.887,00 | 49.361,61 | 33.506,61 |
| Spinat | 3732 | 3732 | 1539 | 20806 | 16.192,40 | 39.556,27 | 23.395,87 |
| Grünkohl | 1866 | 1866 | 1399 | 26449 | 12.607,50 | 34.783,24 | 22.207,74 |
| Kohlrabi | 1866 | 3732 | 1259 | 20930 | 21.233,45 | 51.417,86 | 30.216,41 |
| Erbse | 1866 | 3732 | 1118 | 18953 | 13.161,00 | 38.460,76 | 25.331,76 |
| Buschbohne | 1866 | 3732 | 1119 | 20626 | 14.331,50 | 42.300,51 | 28.001,01 |
| Zucchini | 2099 | 4198 | 1539 | 28868 | 15.782,00 | 48.497,54 | 32.747,54 |
| Basilikum | 3359 | 3359 | 839 | 17732 | 10.861,00 | 26.948,82 | 16.119,82 |
| Schnittlauch | 2488 | 2488 | 839 | 17516 | 8.933,90 | 25.634,22 | 16.732,32 |
| Fruchtwechsel | 2240 | 3080 | 1070 | 21897 | 12.934,10 | 37.864,51 | 24.962,41 |

Bei gleicher Strategie lieferte Mangold mehr Ernten als Rote Bete, aber eine erheblich geringere Schlusskasse. Die Zucchini kam nahe an die Kasse der Roten Bete und benötigte rund 61 % mehr Wasser. Kein Hof hatte am Ende Restware oder verbuchten Verderb. Der sofortige Absatz begünstigt leicht verderbliche Ware. Vor Preisänderungen sind seltenere Marktfahrten, mehrere gleichzeitige Kulturen und Verkauf unter begrenzter Nachfrage zu vergleichen. Der Lauf prüft eine feste Strategie, kein optimales Spiel.

## Bestand und Nachweislücken

[Abdeckung](Tests16/Messung/Abdeckung.json) · [Veränderungen](Tests16/Messung/Abdeckungsdelta.tsv) · [Kernproben](Tests16/Bloom-Core.txt) · [Git](Tests16/Git-Probe.txt) · [139 Prüfvermerke](../Hofgarten/Methoden-0.2.0.16.tsv)

Die Instrumentierung betrat 138 von 138 messbaren Methoden in Bloom.Core und 428 von 436 in Tal.Core. 133 Symbole hatten keinen Messpunkt. Kein früher nachgewiesener Aufruf ging verloren. Ausführung ist keine vollständige Abnahme der Zweige. Die [fünf bisherigen Gartenläufe](Tests16/Garten.jsonl) über je 100 Jahre und [zwölf Teichbetriebe](Tests16/Teiche.jsonl) über je zehn Jahre erreichten dieselben wirtschaftlichen Endwerte wie 0.2.0.15. Die neuen Speicherdaten ändern Prüfsummen und Dateigrößen.

## Was kostet ein Wachstumsschritt?

[Messprogramm](../../native/Tools/Anbauprobe/Program.cs) · [Vorher](Tests16/Messung/Vorher.jsonl) · [Nachher](Tests16/Messung/Nachher.jsonl)

Die erste Fassung suchte bei jeder Feuchteabfrage auf allen Beeten nach Sprinklern aus der flachen Karte. Auf dem 3D-Hof buchen die Stationen Wasser bereits direkt in die Bodenreserve. Die Feuchteabfrage kann dort die Suche überspringen. Der Hofrat nutzt dieselbe räumliche Suche wie die Standortprüfung, überspringt abgereifte Empfänger und erhält reife Nachbarn als Schattenspender.

| Pflanzplätze | Beete | Standort vorher in ms | nachher in ms | Wachstum vorher in ms | nachher in ms |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 100 | 10 | 0,0280 | 0,0309 | 0,0076 | 0,0035 |
| 1.000 | 100 | 0,4218 | 0,2248 | 0,1836 | 0,0274 |
| 10.000 | 1.000 | 15,8888 | 2,3467 | 13,0469 | 0,2536 |
| 50.000 | 5.000 | 317,2996 | 15,4958 | 317,3336 | 1,1123 |
| 100.000 | 10.000 | 621,3937 | 23,5292 | 625,3818 | 1,3925 |

Methode unter Linux mit .NET 8 in Release. Pro Größe ein Vorlauf und fünf Messungen mit demselben Prüfcode, Median getrennt für Standort und Wachstum. Der erste Lauf nutzte die Spielbibliotheken aus 5f2c4c2, der zweite aus 821d0d9. Die Ausführungsumgebung teilt sich Ressourcen, besonders bei kleinen Zeiten streuen die Werte. Die Probe belegt jedes synthetische Beet mit einer der zehn neuen Kulturen, füllt Bodenfeuchte und Nährstoffe auf und prüft nach jedem Durchlauf Entwicklungsfortschritt und Verbrauch. Die Beete stehen unabhängig vom Eigentums- und Geländemodell. 100.000 Pflanzplätze sind hier 10.000 simulierte Beetobjekte. Grafik, Markt, Wegfindung, Hofrat, Speicherzeit und vollständiger Tageswechsel sind außerhalb der Messung.

~~~sh
dotnet build native/Tools/Anbauprobe -c Release
dotnet native/Tools/Anbauprobe/bin/Release/net8.0/Anbauprobe.dll
~~~

Die Freigabe prüft alle fünf Größen und die Vollständigkeit der Einzelzeiten. Es gibt keine feste Laufzeitschranke für unbekannte Hardware.

## Zwei technische Grafikmessungen

[Handstart](Tests16/Messung/Profil-0.json) · [Sechs Beete](Tests16/Messung/Profil-1.json) · [Lauf](Tests16/Messung/Lauf.txt)

Die Bildzeiten, Ortsproben und der erste visuelle Durchlauf beziehen sich auf den Stand 5f2c4c2 vor der Optimierung der Beetberechnung. Der Code der 3D-Darstellung blieb gleich. Die [grafische Abschlussprobe](Tests16/Abschlussgrafik-Linux.txt) durchläuft das Buch, den Garten und die Küche mit der optimierten Fassung 821d0d9.

Godot 4.5.1 .NET, Linux, OpenGL Compatibility und Mesa llvmpipe auf einer virtuellen Wayland-Anzeige von 960 × 540, logische Breite 1.600. Je 100 Bilder ohne feste Bildrate. Es gibt keine VRAM-Messung, keinen Test mit Windows, RTX 3060 Laptop oder RTX 5080 und keine menschliche Qualitätsabnahme.

| Messwert | Handstart | Zwei Parzellen, sechs Beete |
| --- | ---: | ---: |
| Durchschnitt in FPS | 3,71 | 3,77 |
| Mittlere Bildzeit in ms | 269,30 | 265,31 |
| Niedrigstes 1 % in FPS | 2,64 | 2,68 |
| Menüöffnung, Bildzeit in ms | 300,22 | 259,42 |
| Weg zum Markt in µs | 362,59 | 372,38 |
| Simulationsschritt in µs | 0,75 | 0,78 |
| Prozessspeicher in MiB | 685,84 | 830,00 |

## Dorfplatz und Gegenblick

[Messverfahren](../../native/Tal/MarketProfile.cs) · [Ortsproben](Tests16/Messung/Ortskern.txt)

| Abstand und Blick | Zeichenaufrufe | Bildzeit in ms |
| --- | ---: | ---: |
| [13 m · Markt](Tests16/Messung/Ort-13-Markt.json) | 752 | 345,32 |
| [13 m · Gegenblick](Tests16/Messung/Ort-13-Gegenblick.json) | 389 | 182,04 |
| [31 m · Markt](Tests16/Messung/Ort-31-Markt.json) | 786 | 361,41 |
| [31 m · Gegenblick](Tests16/Messung/Ort-31-Gegenblick.json) | 256 | 200,56 |
| [53 m · Markt](Tests16/Messung/Ort-53-Markt.json) | 774 | 411,38 |
| [53 m · Gegenblick](Tests16/Messung/Ort-53-Gegenblick.json) | 163 | 113,86 |

Alle sechs Ortsproben verwendeten denselben Spielstand. Die virtuelle Anzeige meldete fehlende Fensterfunktionen. Nach beiden Hofmessungen schloss Godot den Kanal zur Anzeige. Der Hilfsprozess meldete dabei einen Verbindungsabbruch. Die erste Ortsmessung konnte die Wayland-Speicherfreigabe nicht initialisieren. Der Wiederholungslauf in einer frischen Anzeige erfasste sämtliche Ortsmessungen und endete erfolgreich. Die Werte hängen stark von der Softwaredarstellung ab.

## Reproduktion und Abnahme

[Windows-Paket](Tests16/Windows-Archiv.txt) · [Bedienung](UI_STANDARD.md) · [Freigabe](../../BESTANDSSCHUTZ.md)

Das Windows-x64-Paket aus Commit 821d0d9 umfasst 198 geprüfte Einträge. Die ausführbare Datei ist ein PE32+-Programm. Das Archiv mit 71.493.263 Bytes ist intern geprüft und gegenüber dem Exportordner bytegleich. Die Ausführung auf Windows, Leistung bei 1080p, Touchpad und Hörprüfung sind offen. Die nachfolgenden Änderungen ergänzen Werkzeuge, Dokumentation und Prüfwerte.

Jeden Messmodus in einem eigenen leeren Ordner ausführen. BLOOM_TAL_QA auf den absoluten Pfad setzen. Feste Bildrate nur für die wiederholbaren Eingabefolgen. Benötigt werden Python 3, Godot 4.5.1 .NET sowie das SDK 8.

~~~sh
python3 -B native/Tools/pflanzen.py --check
dotnet run -c Release --project native/TalTests -- --flora
dotnet run -c Release --project native/TalTests -- --flora-years 100
dotnet run -c Release --project native/Tools/Teichlabor -- 10
dotnet run -c Release --project native/Tools/Langzeit -- 100
dotnet build native/Tal/BloomAndProsper.csproj -m:1
godot --headless --path native/Tal --import
godot --headless --path native/Tal --fixed-fps 60 -- --tal-check
godot --path native/Tal --resolution 1280x720 --fixed-fps 60 -- --tal-view --tal-flora
godot --path native/Tal --resolution 960x540 -- --tal-bench
godot --path native/Tal --resolution 960x540 -- --tal-bench --tal-ortsmessung
~~~
