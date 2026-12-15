# Prüfbericht 0.2.0.13 · 14. Dezember 2026

[Master](MASTER_CONCEPT.md) · [Bedienung](UI_STANDARD.md) · [Bestandsschutz](../../BESTANDSSCHUTZ.md) · [Vorversion](TESTING-0.2.0.12.md)

Die folgenden Laufzeitprüfungen erfolgten unter Linux mit .NET 8 und Godot 4.5.1 .NET. Der ausgelieferte Spielcode stammt aus 0040553. Die späteren Änderungen betreffen Protokolle, Register und Dokumentation. Der maschinelle [Vergleich](Tests13/Von0212/Vergleich.json) bezieht sich auf den Spielcode. [Einzelbelege](../Hofgarten/Methoden-0.2.0.13.tsv) dokumentieren die betroffenen Methoden.

## Vier Beete in anderer Reihenfolge

Gleicher Spielstand mit Seed 263, vier Aufträge zum Lockern und identischer Kasse. Die erste Folge springt absichtlich von einer Hofseite zur anderen. Die Alternative sucht vom jeweiligen Standort das zeitlich nächste freie Ziel. Beide Läufe haben die Arbeiten bis zum Ende simuliert. Die Angaben sind Spielminuten.

| Vergleich | Ursprünglich | Vorschlag |
| --- | ---: | ---: |
| Zurückgelegter Weg | 62,04 m | 29,66 m |
| Vergangene Zeit | 96,10 min | 52,90 min |
| Fertige Beete | 4 | 4 |

Der einzelne Vergleich zeigt den Nutzen auf einer ungünstigen Strecke. Der Algorithmus garantiert keine kürzeste Gesamtroute. [Kernlauf](Tests13/Build-und-Spieltests.txt) und [Versuchsaufbau](../../native/TalTests/GardenRunTests.cs) trennen dies von einem zweiten Versuch. Für 60 Beete ergab die **Vorschau** 477,0 und 362,6 Spielminuten. Für Entwurf und Vorschlag zusammen wurden in diesem Linux-Exportlauf einmal 5,03 ms gemessen. Keine Messung der UI-Latenz oder des ausgeführten Großbetriebs.

| Prüffall | Beobachtung |
| --- | --- |
| [Umplanen](../../native/Tal/WorkChecks.cs) | Alle vier Nummern anwählbar. Auslassen, Tauschen, Rücksetzen, Vorschlag, Abbruch und Übernahme getestet. Während der Vorschau bleibt die Zeit stehen und der Spielstand bytegleich. |
| Reservierung | Ein fremder Spielstand und ein veralteter Plan lehnen die Übernahme ab. Der angefangene Schritt bleibt bestehen. Eine Portion Saat wird erst bei Bestätigung wieder verfügbar. |
| Wassermangel | Drei verfügbare Liter begrenzen die tatsächlich gebuchte Menge. Der Weg zum Brunnen ist im Vergleich enthalten. Über Mitternacht und bei Fehlmengen gibt es keinen automatischen Vorschlag. |
| Nahansicht | Perspektive öffnen und zur vorherigen Lage zurückkehren. Bei dichter Saat und 88 % bleibt die Handbewegung aktiv. Wasserstrahl bewegt sich, hält in Pause an und kehrt beim Laden wieder. Der Abschluss zählt nur eine Gabe. |
| Wegkante | 100 Messschritte zu je einem Zentimeter über einen Übergang. Höhenänderung jeweils unter 4 mm. Die Probe belegt keine vollständige Fuß- oder Radabnahme an allen Geländeformen. |
| [Vorversion](Tests13/Spielstaende-0212.txt) | Sieben unterschiedliche Dateien aus dem Bildlauf von 0.2.0.12 laden, erneut schreiben, nochmals laden. Inhalt einschließlich Kasse und Objekten bytegleich. |

Die erste Ansicht verdeckte eine Nummer mit der Hinweisleiste und legte den Beetumriss über die Figur. Der endgültige Bildlauf enthält den angepassten Abstand und die Nahansicht ohne diesen Rahmen. Bei der isolierten Vorprüfung blieb ein virtueller Anzeigelauf nach den Prüfschritten hängen, ein weiterer erreichte die Wayland-Initialisierung nicht. Getrennte Wiederholung und der vollständige Bildlauf endeten regulär. Die endgültige [Grafikprobe](Tests13/Grafik-Linux.txt) bleibt von einem Windows-Test getrennt. Hörprobe, längere Kamerafahrten am Zielgerät und die Ablesbarkeit deckungsgleicher Nummern stehen aus.

## Vom vorgemerkten Schuppen bis zum Hausweg

| Teilprüfung | Nachgewiesen | Beleg |
| --- | --- | --- |
| Bauhülle | 6 Typen × 360 Winkel. Stichproben im Inneren, Tür außerhalb, um 180° gedrehte Belegung, unzulässige Winkel, fremder Eingang und unebene Ecke. Alle 9 Schuppenvarianten bleiben innerhalb ihrer Maße. | [Kern](../../native/TalTests/BearingTests.cs) · [Client](../../native/Tal/BuildingChecks.cs) |
| Garten und Kasse | Zum Start mit 32 € einen 19°-Entwurf sichern und wieder öffnen. Mit Verkäufen auf 576,93 € kommen. Erstkauf 85 €, danach Ausbau von 4 × 3 m auf 8 × 6 m für 255 €. Es bleiben 236,93 €. Der Schuppen bietet 160 statt 40 Plätze. | [Ablauf](Tests13/Spielablauf-Linux.txt) · [Gartenerlöse](../../native/Tal/FarmPlaythrough.cs) |
| Direkte Bedienung | Schieber und Zahl synchron, Vierteldrehung und R, Griff mit Esc abbrechen, erneuter Griff auf 270°. Unzulässige dritte Reihe gesperrt. Tür an alter Zelle, Rücksetzen vor der Bestätigung. Laden, Anklicken, Versetzen ohne zweite Zahlung. | [Bedienprüfung](../../native/Tal/BuildingChecks.cs) · [Grafiklauf](Tests13/Grafik-Linux.txt) |
| Anschluss | Wegentwurf um sechs Beete, Wechsel auf Pflaster. 19 neue Meterzellen zu je 3 €, Rücknahme stellt Kasse und Türfläche wieder her. Separate Kernprobe mit bestehender Wegzelle. | [Kernprotokoll](Tests13/Build-und-Spieltests.txt) · [Eingabe](Tests13/Spielablauf-Linux.txt) |
| Betrieb nach Laden | Gewächshaus mit 45° erhalten, begonnene Radieschenaussaat über den Zugang abschließen. Beim Schuppen bleiben ID, Module und Türweg erhalten. | [Testfälle](../../native/TalTests/BearingTests.cs) |

Die Bedienprobe deckt einen Testhof ab. Untersucht wurden weder alle realen Bildschirmgrößen und Zeigegeräte noch die Spielbalance für neun Module. Die Geometrieprobe entspricht keiner grafischen Freigabe sämtlicher Winkel. Der Wegvorschlag ist freiwillig. Bereits gebaute Flächen werden nicht doppelt belastet.

Der vollständige Lauf mit DOTNET_PROCESSOR_COUNT=1 und UseSharedCompilation=false erzeugte die geprüfte Ausgabe. Der Vergleich mit dem Exportordner prüft alle Archivdateien, einschließlich der nativen Windows-EXE, der Spielbibliotheken und der PCK-Datei.

## Beete, Wege und Zäune direkt bearbeiten

| Bedienung und Zweck | Ergebnis | Beleg |
| --- | --- | --- |
| Umriss und Anbaufläche unterscheiden | Das L mit 20 m² enthält fünf Beete. In einem Trapez von 20 m² passen vier Beete mit 16 m². Ein schmales Hindernis am Rand schließt das betroffene Beet aus. | [Kernfälle](../../native/TalTests/ContourTests.cs) und [Client](../../native/Tal/SketchChecks.cs) |
| Kante teilen, Punkt entfernen, ziehen, über dem Menü loslassen | Sechs Beete bleiben nach dem Abbruch erhalten. Beim erneuten Verschieben sinkt der Wert auf vier. Zurück und Vor stellen die Vorschau wieder her. | [Spielablauf](Tests13/Spielablauf-Linux.txt) |
| Kanten kreuzen und berichtigen | Anlage und Vormerkung gesperrt. Die Skizze bleibt korrigierbar. Bestätigung der wieder geladenen Vorlage erzeugt genau vier manuelle Aufträge. | [Bildlauf](Tests13/Grafik-Linux.txt) und [Spielablauf](Tests13/Spielablauf-Linux.txt) |
| Entwurf in einen Kauf überführen | Der Kiesweg zeigt 8,3 m Linienlänge und neun neue Quadratmeter zu je 1 €. Der Zaun hat acht Segmente zu je 2 €. Jeder Kauf und seine Rücknahme wurden mit dem Guthaben verglichen. | [PointChecks](../../native/Tal/SketchChecks.cs) |

Die Prüfung belegt eine Auswahl möglicher Formen und Eingaben. Die größten erlaubten Konturen, der physische Fokuswechsel des Betriebssystems und Touchpad-Präzision bleiben offen. Die drei älteren Zeichenarten sind weiterhin verfügbar.

## Dorf und getrenntes Archiv

[Zusatzprobe des Ortsbilds aus 0.2.0.10](Tests10/Ortsprobe.txt) und [Simulation](../../native/TalTests/VillageTests.cs) · 128 Seeds, vier Drehungen, fünf Hausformen mit je fünf Varianten über die Stichprobe und fünf Adressen pro Ort. Ein Gemeindebeet blockierte bei einer Drehung die Begrüßung. Die Treffpunkte sind nun frei. Ein Klick auf den Ortsnamen, Personenverfolgung, Besuch, Übergabe und Pause wurden im [Client](../../native/Tal/VillageChecks.cs) geprüft. Die Schrittimpulse wurden mit einem virtuellen Audiotreiber geprüft. Die Hörqualität bleibt offen. In einer laufenden Lieferung aus 0.2.0.9 stieg das Guthaben nach dem Laden genau einmal von 32,00 € auf 43,26 €. Der alte Grundriss blieb bestehen.

[Archivvergleich](../Hofgarten/Archiv/README.md) · Der reale Import bewahrte den aktuellen Zweig. Das künstliche Testbundle prüft zusätzlich Kollisionen und Wiederholung. 25 Manipulationsproben betreffen unerlaubte Daten, Verweise, alte Steuerung, Zeit, Symbolrückkehr und Abstammung. Die historische Anwendung ist nicht Bestandteil des Spieltests.

## Vom ersten Beet bis zur vermarkteten Ware

- [Simulationslauf](Tests13/Build-und-Spieltests.txt) mit 53 unterschiedlichen benannten Prüfgruppen sowie [11 Prüfreihen im früheren Kern](Tests13/Bloom-Core.txt). Je sechs Reihen- und Eckgärten über 42 Tage, davon die Eckgärten mit Mischanbau und bezahlten Marktwegen. Der normale Start bleibt auf Handarbeit beschränkt. Stall, Hühner, Verarbeitung, Nachzucht, Transport, Boden, Regen, Bau, Abbruch, Schlaf und Mitternacht wurden erneut geprüft.
- [Automatisierte Godot-Eingaben](Tests13/Spielablauf-Linux.txt) mit 36 Meldungen einschließlich Neustart. Bei 32 € Guthaben ließ sich ein 75-€-Weg vormerken, laden, verschmälern und versetzen. Der Bau kostete danach 11 €. Die Rücknahme stellte 32 € her. Das anschließende Löschen der Vorlage löste keine weitere Zahlung aus. Kein Nachweis sämtlicher denkbarer Gebäudegrundrisse.
- [Geld und Altspielstand](../../native/TalTests/PriceTests.cs). Ein aus 0.2.0.8 stammender Verkauf erhöht die Kasse von 32,00 € auf 43,00 €. Eine neue Zusage über 3,50 € um 23:59 übersteht die Datumsgrenze und das Laden. Sechs Verkäufe zu je zwei Stück mit 0,05 €, 0,99 €, 3,50 €, 12,75 €, 0,05 € und 0,05 € ergaben 34,78 € Einnahmen und denselben Abgang bei den Käufern. Die Tests verwerfen Bruchteile von Cent und Manipulation an der Zusage. Auch der Kauf von sechs Saatportionen zu 85,50 € wurde im Client geprüft.
- [Konkurrenz](../../native/TalTests/GardenTrials.cs). N, P und K wurden separat um einen Punkt verknappt. Die Abschaltung der Nährstoffregel, die Gabe von Kompost, Ernteprognose, tatsächlicher Warenposten, Laden und Gegenrechnung werden einzeln kontrolliert. In sechs engen Folgen ohne Dünger brachte das Radieschenbeet 9 statt zuvor 12 Einheiten, das Möhrenbeet 7 statt 12. [Regenstation](../../native/TalTests/PaletteTests.cs) mit Vorschau und Sensor über 4,5 l, gespeicherter Restmenge und einmaligem Ablassen.
- [Bildlauf](Tests13/Grafik-Linux.txt) bei 1280 × 720, 64 gerenderte Ansichten. Visuell kontrolliert wurden vor allem die Gartenroute, Brunnenwege, Bodenlockern, Aussaat und Gießen im Nahblick. Im Client wurden Radimpulse, Alt, Umschalt, simulierte Touchpad-Ereignisse, Achsen, Belegungen, Gebäudefading und Kameraverhalten über 144 Geländepunkte geprüft. Die feste Bildrate der Bedienprüfung dient der Wiederholbarkeit.

## 100 Jahre mit Ernte und Verkauf

[Versuchsprogramm](../../native/Tools/Langzeit/Program.cs) · [Rohdaten](Tests13/Garten.jsonl) · [Beobachtung vor der Korrektur](Tests9/VorKonkurrenz.jsonl)

Gegenüber 0.2.0.12 sind die fünf Ergebnisdatensätze einschließlich der Prüfsummen bis auf die Laufzeit identisch. Ein Beet, abwechselnd Radieschen und Möhren, Dorfverkauf, zunächst 32 €, frische Saat nach Bedarf, Jäten und Handbewässerung. Jeder Hof erledigte 2.239 Verkäufe, 5.600 Tagesabschlüsse und 100 Speicher- und Ladezyklen. Jeder Tagesabschluss prüft Kasse, Kundengeld samt externem Zufluss, Menge, Lager und Wasserzähler. Die Variante mit Kompost kauft ihn bei prognostiziertem Ausfall des Mehrertrags.

| Seed | Abstand und Pflege | Jätgänge | Wasser in l | Verkaufte Stück | Ausgaben | Endkasse |
| ---: | --- | ---: | ---: | ---: | ---: | ---: |
| 263 | weit | 522 | 14.353 | 2.239 | 12.290,00 € | 22.238,02 € |
| 263 | normal | 408 | 18.451 | 2.239 | 12.290,00 € | 22.238,02 € |
| 263 | eng, ohne Kompost | 326 | 27.232 | 2.241 | 24.610,00 € | 3.041,53 € |
| 263 | eng, Kompost nach Bedarf | 326 | 27.232 | 4.477 | 29.983,00 € | 58.030,85 € |
| 9331 | normal | 388 | 18.100 | 2.239 | 12.290,00 € | 22.169,57 € |

Der Test erfasst Tiefststand, Eigentum, Kontrollwerte im ersten und jedem zehnten Jahr sowie den Hash des erneut gespeicherten Endstands. Alle fünf Höfe behielten eine eigene Parzelle und mindestens 32 € an den Messpunkten. Verkauf, Wasser, Einnahmen und Ausgaben entsprechen der Vorversion. Die Probe hat ein Beet und keine simulierte Großwirtschaft.

Ein enger Bestand erhielt vor der Korrektur in 0.2.0.9 auch auf erschöpftem Boden jede Zusatzportion. Der ursprüngliche Test erwartete bei Kompost immer volle Ernte. Diese Annahme war zu stark. Dichte Möhren brauchen dreimal 14 Kaliumeinheiten. Eine Gabe liefert 40. Nun berechnet ein zweiter Rechenweg die Vorhersage aus dem tatsächlichen NPK-Vorrat bei der Saat und gleicht sie mit der jeweiligen Charge ab. In 2.239 Ernten mit Pflege fehlte der Bonus einmal. Ohne Kompost fehlte er 2.237-mal.

Die große Renditedifferenz bleibt ein Balancingrisiko. Als Nächstes sollen die Kosten der Arbeit und die Nachfragegrenzen in trockenen, nassen und unterschiedlich großen Betrieben verglichen werden. Die Läufe nutzen den verkürzten Tagesabschluss und bewerten keine vollständigen Tagesroutinen, das Verhalten großer Firmen oder den Spielspaß über 100 Jahre. Der bisherige 100-Jahre-Leerlauf bleibt eine separate Gegenprobe. Die Größe der beobachteten jährlichen Spielstände lag zwischen 7.972 und 12.010 Bytes.

## Zwei technische Grafikmessungen

[Start](Tests13/Messung/Profil-0.json) · [Erweiterung](Tests13/Messung/Profil-1.json) · [Lauf](Tests13/Messung/Lauf.txt)

Godot OpenGL Compatibility auf Linux mit Mesa llvmpipe, virtuelle Wayland-Ausgabe 960 × 540, logische Breite 1.600. Warnungen zur Fenstereinbindung und Bildtaktung stehen im Protokoll. Kein Fixed-FPS. Pro Hof 12 Aufwärmbilder und 100 gemessene Bilder einer Kamerafahrt, davon fünf mit Öffnen des Kameramenüs. Die schlechtesten 1 % entsprechen hier einem einzelnen Bild. Der zweite Hof erarbeitet das angrenzende Grundstück durch Ernte und sät sechs Beete.

| Messwert | Handstart, 183 Objekte | Zukauf, 189 Objekte |
| --- | ---: | ---: |
| Durchschnitt in FPS | 3,65 | 3,72 |
| Framezeit im Mittel in ms | 274,13 | 269,05 |
| Niedrigstes 1 % in FPS | 1,80 | 2,43 |
| Frames mit Menüöffnung in ms | 280,96 | 267,19 |
| Weg zum Markt, Mittel aus 500 Suchen in µs | 363,86 | 359,42 |
| Simulationsschritt, Mittel aus 1.000 Aufrufen über je 0,05 s in µs | 0,71 | 0,75 |
| Prozessspeicher, Momentaufnahme in MiB | 665,22 | 800,64 |

Zum Vergleich lagen die Werte in der Vorversion bei 3,67 und 3,64 FPS. Diese kleinen Abweichungen reichen nicht für eine Aussage über einen Gewinn oder Verlust an Geschwindigkeit. Die Gartenroute und die Nahansicht laufender Arbeiten sind kein Teil der standardisierten Kamerafahrt. Der dichtere Ortskern ist der nächste Gegenstand der Grafikoptimierung. Die Softwaremessung erlaubt keine RTX-Prognose. Der kleine Unterschied zwischen den Szenen ist kein belastbarer Skalierungsvorteil. Beide Läufe nutzen denselben Prozess. Die Messung beim Öffnen umfasst einen ganzen Frame und erfasst keine Eingabelatenz. Kein separater VRAM-Messwert. Geprüft wurde Software-Rendering. Offen sind native Windows-Eingabe, Treibergesten, Skalierung, Forward+, Audio, CPU- und GPU-Last, VRAM sowie die Ziele 60 und 30 FPS am Lenovo Legion 5 und am geplanten RTX-5080-PC. Große Regionen, Vollbetriebe mit vielen Mitarbeitenden und lokale Modelllast sind gesonderte Szenarien.

## Reproduktion und Abnahme

Vom Projektstamm mit dem .NET-SDK 8 ausführen. Für Godot die .NET-Ausgabe 4.5.1 verwenden und BLOOM_TAL_QA auf ein leeres Testverzeichnis setzen. Der vollständige Versionslauf ist im [Bestandsschutz](../../BESTANDSSCHUTZ.md) beschrieben.

~~~sh
dotnet run -c Release --project native/Tools/Langzeit -- 100
dotnet build native/Tal/BloomAndProsper.csproj -m:1
godot --headless --path native/Tal --import
godot --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-werk
godot --path native/Tal --resolution 960x540 -- --tal-bench
~~~

[Abdeckung](Tests13/Messung/Abdeckung.json) · [Änderungen](Tests13/Messung/Abdeckungsdelta.tsv) · [Register](Tests13/Register.txt) · [Filter](Tests13/Filter.txt) · [Git-Probe](Tests13/Git-Probe.txt) · [Windows-Archiv](Tests13/Windows-Archiv.txt)

137 von 137 messbaren Methoden in Bloom.Core und 356 von 361 in Tal.Core wurden betreten. 98 Stellen ohne Messpunkt. Kein früher gemessener Aufruf fehlt. Methodenaufrufe belegen keine vollständige Zweigabdeckung. Das geprüfte Archiv enthält 198 Einträge und ist bytegleich mit dem zugehörigen Exportordner. Die EXE wurde hier nicht unter Windows ausgeführt. Spielgefühl und grafische Endabnahme bleiben offen.
