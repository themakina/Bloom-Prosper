# Prüfbericht 0.2.0.10 · 14. Dezember 2026

[Master](MASTER_CONCEPT.md) · [Bedienung](UI_STANDARD.md) · [Bestandsschutz](../../BESTANDSSCHUTZ.md) · [Vorversion](TESTING-0.2.0.9.md)

Die folgenden Laufzeitprüfungen erfolgten unter Linux mit .NET 8 und Godot 4.5.1 .NET. Das ausgelieferte Spiel wurde aus 9ebcbf9 gebaut. Die Langzeitprüfung folgte in cc13d13. Spielcode, Kataloge und bedienbare Funktionen blieben dabei gleich.

## Dorf und getrenntes Archiv

[Ortsprobe](Tests10/Ortsprobe.txt) und [Simulation](../../native/TalTests/VillageTests.cs) · 128 Seeds, vier Drehungen, fünf Hausformen mit je fünf Varianten über die Stichprobe und fünf Adressen pro Ort. Ein Gemeindebeet blockierte bei einer Drehung die Begrüßung. Die Treffpunkte sind nun frei. Ein Klick auf den Ortsnamen, Personenverfolgung, Besuch, Übergabe und Pause wurden im [Client](../../native/Tal/VillageChecks.cs) geprüft. Die Schrittimpulse wurden mit einem virtuellen Audiotreiber geprüft. Die Hörqualität bleibt offen. In einer laufenden Lieferung aus 0.2.0.9 stieg das Guthaben nach dem Laden genau einmal von 32,00 € auf 43,26 €. Der alte Grundriss blieb bestehen.

[Archivvergleich](../Hofgarten/Archiv/README.md) · Der reale Import bewahrte den aktuellen Zweig. Das künstliche Testbundle prüft zusätzlich Kollisionen und Wiederholung. 25 Manipulationsproben betreffen unerlaubte Daten, Verweise, alte Steuerung, Zeit, Symbolrückkehr und Abstammung. Die historische Anwendung ist nicht Bestandteil des Spieltests.

## Vom ersten Beet bis zur vermarkteten Ware

- [Simulationslauf](Tests10/Build-und-Spieltests.txt) mit 47 unterschiedlichen benannten Prüfgruppen sowie [11 Prüfreihen im früheren Kern](Tests10/Bloom-Core.txt). Je sechs Reihen- und Eckgärten über 42 Tage, davon die Eckgärten mit Mischanbau und bezahlten Marktwegen. Der normale Start bleibt auf Handarbeit beschränkt. Stall, Hühner, Verarbeitung, Nachzucht, Transport, Boden, Regen, Bau, Abbruch, Schlaf und Mitternacht wurden erneut geprüft.
- [Automatisierte Godot-Eingaben](Tests10/Spielablauf-Linux.txt) mit 30 Meldungen einschließlich Neustart. Bei 32 € Guthaben ließ sich ein 75-€-Weg vormerken, laden, verschmälern und versetzen. Der Bau kostete danach 11 €. Die Rücknahme stellte 32 € her. Das anschließende Löschen der Vorlage löste keine weitere Zahlung aus. Kein Nachweis sämtlicher denkbarer Gebäudegrundrisse.
- [Geld und Altspielstand](../../native/TalTests/PriceTests.cs). Ein aus 0.2.0.8 stammender Verkauf erhöht die Kasse von 32,00 € auf 43,00 €. Eine neue Zusage über 3,50 € um 23:59 übersteht die Datumsgrenze und das Laden. Sechs Verkäufe zu je zwei Stück mit 0,05 €, 0,99 €, 3,50 €, 12,75 €, 0,05 € und 0,05 € ergaben 34,78 € Einnahmen und denselben Abgang bei den Käufern. Die Tests verwerfen Bruchteile von Cent und Manipulation an der Zusage. Auch der Kauf von sechs Saatportionen zu 85,50 € wurde im Client geprüft.
- [Konkurrenz](../../native/TalTests/GardenTrials.cs). N, P und K wurden separat um einen Punkt verknappt. Die Abschaltung der Nährstoffregel, die Gabe von Kompost, Ernteprognose, tatsächlicher Warenposten, Laden und Gegenrechnung werden einzeln kontrolliert. In sechs engen Folgen ohne Dünger brachte das Radieschenbeet 9 statt zuvor 12 Einheiten, das Möhrenbeet 7 statt 12. [Regenstation](../../native/TalTests/PaletteTests.cs) mit Vorschau und Sensor über 4,5 l, gespeicherter Restmenge und einmaligem Ablassen.
- [Bildlauf](Tests10/Grafik-Linux.txt) bei 1280 × 720, 52 gerenderte Ansichten. Stichproben der neuen Gebäude, der Winkelanzeige, der Menüs, des Beetinspektors und der Preis- und Bauvorschau wurden visuell kontrolliert. Im Client wurden Radimpulse, Alt, Umschalt, simulierte Touchpad-Ereignisse, Achsen, Belegungen, Gebäudefading und Kameraverhalten über 144 Geländepunkte geprüft. Die feste Bildrate der Bedienprüfung dient der Wiederholbarkeit.

## 100 Jahre mit Ernte und Verkauf

[Versuchsprogramm](../../native/Tools/Langzeit/Program.cs) · [Rohdaten](Tests10/Garten.jsonl) · [Beobachtung vor der Korrektur](Tests9/VorKonkurrenz.jsonl)

Ein Beet, abwechselnd Radieschen und Möhren, Dorfverkauf, zunächst 32 €, frische Saat nach Bedarf, Jäten und Handbewässerung. Jeder Hof erledigte 2.239 Verkäufe, 5.600 Tagesabschlüsse und 100 Speicher- und Ladezyklen. Jeder Tagesabschluss prüft Kasse, Kundengeld samt externem Zufluss, Menge, Lager und Wasserzähler. Die Variante mit Kompost kauft ihn bei prognostiziertem Ausfall des Mehrertrags.

| Seed | Abstand und Pflege | Jätgänge | Wasser in l | Verkaufte Stück | Ausgaben | Endkasse |
| ---: | --- | ---: | ---: | ---: | ---: | ---: |
| 263 | weit | 522 | 14.353 | 2.239 | 12.290,00 € | 22.238,02 € |
| 263 | normal | 408 | 18.451 | 2.239 | 12.290,00 € | 22.238,02 € |
| 263 | eng, ohne Kompost | 326 | 27.232 | 2.241 | 24.610,00 € | 3.041,53 € |
| 263 | eng, Kompost nach Bedarf | 326 | 27.232 | 4.477 | 29.983,00 € | 58.030,85 € |
| 9331 | normal | 388 | 18.100 | 2.239 | 12.290,00 € | 22.169,57 € |

Der heutige Test ergänzt Tiefststand, Eigentum, Kontrollwerte im ersten und jedem zehnten Jahr sowie den Hash des erneut gespeicherten Endstands. Alle fünf Höfe behielten eine eigene Parzelle und mindestens 32 € an den Messpunkten. Verkauf, Wasser, Einnahmen und Ausgaben entsprechen der Vorversion. Die Probe hat ein Beet und keine simulierte Großwirtschaft.

Ein enger Bestand erhielt vor der Korrektur in 0.2.0.9 auch auf erschöpftem Boden jede Zusatzportion. Der ursprüngliche Test erwartete bei Kompost immer volle Ernte. Diese Annahme war zu stark. Dichte Möhren brauchen dreimal 14 Kaliumeinheiten. Eine Gabe liefert 40. Nun berechnet ein zweiter Rechenweg die Vorhersage aus dem tatsächlichen NPK-Vorrat bei der Saat und gleicht sie mit der jeweiligen Charge ab. In 2.239 Ernten mit Pflege fehlte der Bonus einmal. Ohne Kompost fehlte er 2.237-mal.

Die große Renditedifferenz bleibt ein Balancingrisiko. Als Nächstes sollen die Kosten der Arbeit und die Nachfragegrenzen in trockenen, nassen und unterschiedlich großen Betrieben verglichen werden. Die Läufe nutzen den verkürzten Tagesabschluss und bewerten keine vollständigen Tagesroutinen, das Verhalten großer Firmen oder den Spielspaß über 100 Jahre. Der bisherige 100-Jahre-Leerlauf bleibt eine separate Gegenprobe. Die Größe der beobachteten jährlichen Spielstände lag zwischen 7.972 und 12.010 Bytes.

## Zwei technische Grafikmessungen

[Start](Tests10/Messung/Profil-0.json) · [Erweiterung](Tests10/Messung/Profil-1.json) · [Lauf](Tests10/Messung/Lauf.txt)

Godot OpenGL Compatibility auf Linux mit Mesa llvmpipe, virtuelle Wayland-Ausgabe 960 × 540, logische Breite 1.600. Warnungen zur Fenstereinbindung und Bildtaktung stehen im Protokoll. Kein Fixed-FPS. Pro Hof 12 Aufwärmbilder und 100 gemessene Bilder einer Kamerafahrt, davon fünf mit Öffnen des Kameramenüs. Die schlechtesten 1 % entsprechen hier einem einzelnen Bild. Der zweite Hof erarbeitet das angrenzende Grundstück durch Ernte und sät sechs Beete.

| Messwert | Start, 183 Standorte | Ausbau, 189 Standorte |
| --- | ---: | ---: |
| FPS im Mittel | 3,60 | 3,80 |
| Framezeit im Mittel | 277,84 ms | 263,45 ms |
| Niedrigstes 1 % in FPS | 2,58 | 2,93 |
| Frames mit Menüöffnung | 301,71 ms | 265,46 ms |
| Weg zum Markt, Mittel aus 500 Suchen | 363,16 µs | 369,28 µs |
| Simulationsschritt, Mittel aus 1.000 Aufrufen über je 0,05 s | 0,72 µs | 0,78 µs |
| Prozessspeicher, Momentaufnahme | 697,9 MiB | 838,6 MiB |

Gegenüber 4,00 und 4,26 FPS in der Vorversion sank der Durchsatz um rund 10 und 11 Prozent. Der dichtere Ortskern ist der nächste Gegenstand der Grafikoptimierung. Die Softwaremessung erlaubt keine RTX-Prognose. Der kleine Unterschied zwischen den Szenen ist kein belastbarer Skalierungsvorteil. Beide Läufe nutzen denselben Prozess. Die Messung beim Öffnen umfasst einen ganzen Frame und erfasst keine Eingabelatenz. Kein separater VRAM-Messwert. Geprüft wurde Software-Rendering. Offen sind native Windows-Eingabe, Treibergesten, Skalierung, Forward+, Audio, CPU- und GPU-Last, VRAM sowie die Ziele 60 und 30 FPS am Lenovo Legion 5 und am geplanten RTX-5080-PC. Große Regionen, Vollbetriebe mit vielen Mitarbeitenden und lokale Modelllast sind gesonderte Szenarien.

## Reproduktion und Abnahme

Vom Projektstamm mit dem .NET-SDK 8 ausführen. Für Godot die .NET-Ausgabe 4.5.1 verwenden und BLOOM_TAL_QA auf ein leeres Testverzeichnis setzen. Der vollständige Versionslauf ist im [Bestandsschutz](../../BESTANDSSCHUTZ.md) beschrieben.

~~~sh
dotnet run -c Release --project native/Tools/Langzeit -- 100
dotnet build native/Tal/BloomAndProsper.csproj -m:1
godot --headless --path native/Tal --import
godot --path native/Tal --resolution 960x540 -- --tal-bench
~~~

[Abdeckung](Tests10/Messung/Abdeckung.json) · [Änderungen](Tests10/Messung/Abdeckungsdelta.tsv) · [Register](Tests10/Register.txt) · [Filter](Tests10/Filter.txt) · [Git-Probe](Tests10/Git-Probe.txt) · [Windows-Archiv](Tests10/Windows-Archiv.txt)

137 von 137 messbaren Methoden in Bloom.Core und 294 von 307 in Tal.Core wurden betreten. 86 Stellen ohne Messpunkt. Kein früher gemessener Aufruf fehlt. Methodenaufrufe belegen keine vollständige Zweigabdeckung. Das geprüfte Archiv enthält 198 Einträge und ist bytegleich mit dem zugehörigen Exportordner. Die EXE wurde hier nicht unter Windows ausgeführt. Spielgefühl und grafische Endabnahme bleiben offen.
