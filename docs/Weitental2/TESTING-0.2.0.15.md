# Prüfbericht 0.2.0.15 · Vom Teich zum Markt

14. Dezember 2026 · [Master](MASTER_CONCEPT.md) · [Prüfung der Vorgängerversion](TESTING-0.2.0.14.md) · [Git-Vergleich](Tests15/Von0214/Vergleich.json) · [Methoden](../Hofgarten/Methoden-0.2.0.15.tsv)

Das Windows-Paket stammt aus c8e9e62. Nachfolgende Arbeit betrifft Prüfwerkzeuge, Protokolle und Register. [198 Einträge im Archiv](Tests15/Windows-Archiv.txt) einschließlich EXE, PCK und .NET-Dateien sind geprüft. Die ausführbaren Tests liefen unter Linux mit .NET 8 und Godot 4.5.1 .NET. Der Start auf Windows und die Messungen am Legion 5 und RTX-5080-PC stehen aus.

## Vom Startgeld zum eigenen Nachwuchs

[Simulation](Tests15/Build-und-Spieltests.txt) · [Programmlogik](../../native/TalTests/FishingTests.cs) · [Spielablauf](Tests15/Spielablauf-Linux.txt) · [Klickfolgen](../../native/Tal/FishingChecks.cs)

- Seed 61 beginnt mit 32 €, Brunnen, Unterkunft und ohne Angel. Der Verkauf von acht Fischen bringt 99,67 €. Nach 31,70 € für Angel, Karten und Köder bleiben 99,97 €. Am fünften Tag reichen 91,40 € für 20 m² Wasserfläche und zwei Jungschleien. An Tag 28 kann der Hof den eigenen Nachwuchs erstmals entnehmen, ohne das Elternpaar anzutasten. Nach dem Köder sind 7,92 € übrig. Das ist ein Beispiel für diesen Seed und diese Entscheidungen.
- Ohne Geld, bei belegtem Lager, vor Mitternacht und bei einem fehlenden Cent am Ufer darf der Auftrag keine Ware erzeugen. Geprüft sind auch Abbruch, falsche Kosten, Speichern beim Angeln sowie auf dem Rückweg, Käuferkonto, einmalige Gebühr und einmaliger Verderb. Die Anwendung schützt zwei erwachsene Tiere jeder Art im öffentlichen Bestand.
- Eine eigene Anlage wurde mit zwei Arten, Nachwuchs, Futter, Filter, Abgabe und Rückbau erprobt. Das Ufer liegt in allen 1.080 geprüften Winkel-Breiten-Kombinationen vor dem Steg. Der Test mit 500 € Startbudget prüft den gezielten Ausbau. Für die Küchenprobe sind ein Fisch, 2 l und 1,85 € gebucht. Miras Verkauf am Hofstand erzielt den eingestellten Preis von 9,95 €. Das reguläre Startkapital bleibt 32 €.
- Im 3D-Client sind 42 verschiedene OK-Kennungen einschließlich Neustart protokolliert. Der Bedienversuch umfasst den Kauf der Angel, zwei Schleien, Speichern während der Arbeit, Marktverkauf und einen Teich von 10 × 4 m mit 19° Drehung. Weitere Abnahmen der Handhaltung, der Tonmischung, der Barrierefreiheit und der Bedienung mit echter Hardware bleiben offen.

## Zehn Jahre am Teich

[Teichlabor](../../native/Tools/Teichlabor/Program.cs) · [12 vollständige Ergebniszeilen](Tests15/Teiche.jsonl)

Je Betrieb 400 € Versuchskapital, vier gekaufte Jungfische, zwei je Art, 560 Tage, keine Zuschüsse. Ein Teich kostet 82,50 €, zwei belegen die doppelte Fläche. Die Pflege startet unter 70 % Wasserqualität. Die Figur entnimmt maximal ein Tier je Art und Tag und belässt mindestens zwei Erwachsene. Die Ausführung verwendet normale Wege, Köder, Hauslager, Zeit und Marktangebote. Der Geld- und Mengenabgleich erfolgt täglich. Alle 28 Tage folgt eine Speicherprobe mit erneutem Laden. Es gab 240 solche Proben.

| Betriebsweise | Verkäufe | Uferpflege | Kasse nach zehn Jahren | Überschuss je Spielstunde |
| --- | ---: | ---: | ---: | ---: |
| Gemischt | 145 | 18 bis 20 | 1.900,64 bis 1.917,33 € | 5,64 bis 6,15 € |
| Gemischt mit Schilf | 79 | 0 | 1.337,43 € | 6,90 bis 7,22 € |
| Arten getrennt | 169 | 0 | 2.492,68 € | 6,67 bis 7,68 € |
| Arten getrennt mit Schilf | 169 | 0 | 2.467,68 € | 6,57 bis 7,57 € |

Bei geringem Platzangebot spart Schilf Arbeitsgänge und verbessert den Überschuss pro tatsächlich verstrichener Arbeitsstunde. Auf dem gemischten Hof konkurrieren aber beide Arten um nur noch zwei freie Plätze. Zwei Teiche ohne Schilf ergeben hier den höchsten absoluten Überschuss. Schilf zahlt sich im getrennten Betrieb bei diesem niedrigen Besatz in keinem der drei Fälle aus.

Für die Stundenrechnung zählt die seit 07 Uhr verstrichene Spielzeit bis zum freiwilligen Tageswechsel einschließlich der Transporte. Das Ergebnis enthält weder den Restwert der Anlagen noch einen kalkulatorischen Unternehmerlohn. Gleich hohe Erlöse mehrerer Testwelten zeigen die Grenze der aktuellen Nachfragesimulation. Andere Dichten, Ausfälle, Verkaufswege und Lagerengpässe weiter prüfen. Die Serie deckt drei Seeds ab. Die gesonderten 112-Tage-Proben mit einem gemischten Becken sind in den Simulationstests enthalten.

## Bestand und alte Orte

[Sieben unterschiedliche Dateien aus 0.2.0.14](Tests15/Spielstaende-0214.txt) behalten Geld und Objektfolge. Nach der Ergänzung der Warenkonten ist das zweite Schreiben stabil. Kein automatischer Eingriff in die Ortsgeometrie. Die Nachrüstung eines Sees ist im Testort freiwillig. Im ersten Versuch passte die große Form nur in 59 von 80 Altorten. Weitere, kleinere Formen mit geringerer Kapazität ermöglichten den Ausbau in allen 80 Testorten aus zwei Ortsgenerationen. Doppelanlage und ein manipulierter Uferstandort wurden abgewehrt. Enge oder vorübergehend blockierte Orte dürfen ablehnen. 80 neue Welten wurden gesondert auf Zugang und Besitz geprüft.

[Abdeckung](Tests15/Messung/Abdeckung.json) · [Änderungen](Tests15/Messung/Abdeckungsdelta.tsv) · [früherer Kern](Tests15/Bloom-Core.txt) · [Register](Tests15/Register.txt) · [Filter](Tests15/Filter.txt) · [Git-Probe](Tests15/Git-Probe.txt)

65 unterschiedliche OK-Kennungen in den Simulationstests. 137 von 137 messbaren Methoden in Bloom.Core und 401 von 406 in Tal.Core wurden betreten. 124 Stellen haben keinen Messpunkt. Nach der exakten Zuordnung des geänderten Ortsgenerators fehlt kein zuvor gemessener Aufruf. Eine betretene Methode liefert keine Aussage über alle ihre Verzweigungen.

## 100 Jahre mit Ernte und Verkauf

Die [fünf Gartenbetriebe](Tests15/Garten.jsonl) aus dem [Gartenlabor](../../native/Tools/Langzeit/Program.cs) liefen je 5.600 Tage. Alle wirtschaftlichen Mengen, Ausgaben, Erlöse, Wasserwerte und Kassenstände an den bisherigen Prüfpunkten stimmen mit [0.2.0.14](Tests14/Garten.jsonl) überein. Mit dem zusätzlichen Gewässerzustand und weiteren Warenkonten ändern sich Größen und Prüfsummen. Getestet ist die langfristige Gartenbewirtschaftung. Für Fischbetriebe liegen zehn Jahre und für eine gesamte Wirtschaftsregion noch keine Langzeitabnahme vor.

## Zwei technische Grafikmessungen

[Start](Tests15/Messung/Profil-0.json) · [Erweiterung](Tests15/Messung/Profil-1.json) · [Lauf](Tests15/Messung/Lauf.txt)

Der erste vollständige Messlauf im Entwicklungsstand 0.2.0.15 erfolgte vor dem letzten Uferfeinschliff. Godot Compatibility und OpenGL liefen auf Linux mit Mesa llvmpipe über eine virtuelle Wayland-Ausgabe von 960 × 540, logische Breite 1.600. Je 100 Bilder ohne feste Bildrate. Es gibt keine VRAM-Messung. Die Werte hängen von CPU-Auslastung und virtueller Anzeige ab und sind keine Prognose für die beiden Grafikkarten.

| Messwert | Handstart, 183 Objekte | Zukauf, 189 Objekte |
| --- | ---: | ---: |
| Durchschnitt in FPS | 3,67 | 3,66 |
| Mittlere Bildzeit in ms | 272,53 | 273,29 |
| Niedrigstes 1 % in FPS | 2,87 | 2,82 |
| Menüöffnung, Bildzeit in ms | 279,75 | 273,79 |
| Weg zum Markt in µs | 394,23 | 350,37 |
| Simulationsschritt in µs | 0,69 | 0,85 |
| Prozessspeicher in MiB | 681,20 | 833,52 |

## Dorfplatz und Gegenblick

[Messverfahren](../../native/Tal/MarketProfile.cs) · [Einzelzeichnung](Tests15/Messung/Einzeln/Ortskern.txt) · [Gebündelt](Tests15/Messung/Ortskern.txt)

Die ersten beiden vollständigen Messreihen vergleichen dieselbe Szene in der Entwicklungsversion mit und ohne gemeinsame Darstellung der Gemeindewege und Stauden. Für jede Distanz wurde die Kamera zusätzlich um 180° gedreht. Alle zwölf Endstände dieses Vergleichs tragen dieselbe Prüfsumme. Die Bilder enthalten je nach Blickwinkel unterschiedlich viele zum Zeichnen eingereichte Dreiecke.

| Abstand und Blick | Aufrufe einzeln | Gebündelt | ms einzeln | ms gebündelt |
| --- | ---: | ---: | ---: | ---: |
| 13 m · Markt | 1100 | 752 | 341,68 | 314,36 |
| 13 m · Gegenblick | 389 | 389 | 180,84 | 162,88 |
| 31 m · Markt | 1121 | 786 | 365,95 | 366,42 |
| 31 m · Gegenblick | 256 | 256 | 184,65 | 185,84 |
| 53 m · Markt | 1055 | 774 | 436,74 | 419,06 |
| 53 m · Gegenblick | 163 | 163 | 112,94 | 117,94 |

Der Dorfplatz erfordert etwa 27 bis 32 % weniger Zeichenaufrufe. Der Gegenblick blieb gleich. Größere gemeinsame Geometrien können einzelne verdeckte Teile mitzeichnen. Die Bildzeit sank nicht durchgehend. Für das nächste Paket bleiben die reale GPU-Zeit, Sichtgrenzen und Detailstufen wichtig.

## Reproduktion und Abnahme

[Grafiklauf](Tests15/Grafik-Linux.txt) · [Bedienung](UI_STANDARD.md) · [Freigabe](../../BESTANDSSCHUTZ.md)

Bei der ersten Grafikprobe meldete die virtuelle Anzeige nach der letzten geprüften Szene eine Zeitüberschreitung. Auch eine zusätzliche Ortsmessung war beim Beenden betroffen. Die obige Tabelle verwendet ausschließlich gepaarte Daten aus den abgeschlossenen Messreihen. Ein kompletter Wiederholungslauf mit getrenntem Start der 3D-Anwendung und korrigierter Übergabe des virtuellen Anzeigekanals beendete alle 83 Ansichten mit Prozesscode 0. Die Meldungen zur virtuellen Fensterverwaltung und Taktung stehen im Protokoll. Die einzelnen Szenen wurden automatisiert angefahren und gespeichert. Ausgewählte Ansichten von Ufer, Teich, Handarbeit und Menü wurden zusätzlich gesichtet. Eine menschliche Abnahme der gesamten Serie steht aus.

In einem leeren Testordner BLOOM_TAL_QA auf den absoluten Pfad setzen. Godot 4.5.1 .NET und das SDK 8 verwenden. Die feste Bildrate gilt nur für die Bedienproben. Die Modusauswahl für einzelne Beläge ist allein im Test verfügbar.

~~~sh
dotnet run -c Release --project native/TalTests -- --pond
dotnet run -c Release --project native/Tools/Teichlabor -- 10
dotnet run -c Release --project native/Tools/Langzeit -- 100
dotnet build native/Tal/BloomAndProsper.csproj -m:1
godot --headless --path native/Tal --import
godot --headless --path native/Tal --fixed-fps 60 -- --tal-check
godot --path native/Tal --resolution 1280x720 --fixed-fps 60 -- --tal-view --tal-teich
godot --path native/Tal --resolution 960x540 -- --tal-bench
godot --path native/Tal --resolution 960x540 -- --tal-bench --tal-ortsmessung --tal-einzeln
godot --path native/Tal --resolution 960x540 -- --tal-bench --tal-ortsmessung
~~~

Jeden Messmodus in einem eigenen Ordner ausführen, da die Ortsvarianten dieselben Dateinamen schreiben.
