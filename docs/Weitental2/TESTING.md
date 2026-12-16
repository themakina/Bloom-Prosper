# 0.2.0.30 · Vom ersten Blatt zur Frucht

**Windows x64** · [Geprüfter Spielcode](https://github.com/themakina/Bloom-Prosper/commit/be486e7a7892327d62b0f25e1285cb43854dedf7db418ddb48f400d6afce3838) · [Prüfstand](../Hofgarten/Pruefstand.json) · [Prüfverfahren](../../TESTING.md) · [Vorherige Version 0.2.0.29](https://github.com/themakina/Bloom-Prosper/blob/release-0.2.0.29/docs/Weitental2/TESTING.md)

## Sommermorgen nach Regen

Am 16. Dezember 2026 lief der vollständige Windows-Build in einem frischen Checkout. Der [Kernlauf](Tests30/Build-und-Spieltests.txt) umfasst auch 20 simulierte Jahre mit Bewuchs. Die [Sommerprobe](Tests30/Natur/Kern.txt) deckt Pflanzenrat, letzte Wassergabe, Literfragen, bestätigte Arbeit am nassen Beet, kombinierte Sitzplatzwünsche, freie Wege, Tageswahl, Lieferfristen, Schichtwechsel und die Aufteilung gemeinsamer Vorräte ab. Ein [lokaler HTTP-Prüfdienst](../../native/TalTests/GardenLoopback.cs) ersetzte das Sprachmodell.

Im [Spieltest der entpackten EXE](Tests30/Natur/Spiel.txt) beginnt Tag 74 um 07:38 Uhr mit 75,55 €. Im Sichtfeld liegen reife Freilandkulturen, die Wiese mit 75 % Feuchte und die Tomate unter Glas mit 25 %. Geprüft wurden der direkte Feuchtevergleich, Texteingabe, Teilgabe, Abbruch, Zoom, Laden beim Gießen, die einmalige Buchung von 3,5 l mit 0,5 l Rest und die anschließende Aufrichtung. Beim Umfüllen betrug der gemessene Versatz am Auslauf 2 mm. Auf dem eigenen Hof wurden das Beet im Freien, das Fortsetzen der Morgenrunde und die Arbeitsübergabe geprüft. Zusätzlich decken die [Clientprüfungen](Tests30/Spielablauf-Windows.txt) Mähbahnen mit Abbruch, alle sechs Grafikprofile, Wasservorrat, Schneeschmelze, Regenschutz in der Markthalle, Seerosen und die Auswahl der Materialien ab. Der Kern prüft 66 m² über 13 Mähstopps, Speichern, Laden und Fortsetzung.

Die Startkamera zeigt das Beet unter Glas mit 141,2 statt 117,9 logischen Pixeln Breite bei 1600 × 900. Durch den Rahmen erreichten 54 statt 46 von 81 Strahlen die Bodenhöhe und 61 statt 59 die Laubhöhe. Die geometrische Prüfung lässt die Verdeckung durch Pflanzen aus. Sie belegt keine persönliche Sichtabnahme.

Die [Bedienprobe](../../native/Tal/ResponseChecks.cs) maß zehn synthetische Klicks. Die Rückkehr aus der Ereignisverarbeitung dauerte im Median 1,08 ms. Bis zur Bildausgabe der Engine vergingen im Median 13,61 ms und höchstens 51,04 ms. Während die Prüfantwort ausblieb, stellte das Spiel 113 Bilder dar. Eine zusätzliche Probe ohne Speicherreserve erlaubte weiterhin das manuelle Gießen und startete keine Inferenz. Die Zeit vom physischen Eingabegerät bis zum Monitor bleibt offen.

Das neue Nachtlicht deckte einen Fehler beim Beenden auf. Nach der letzten Bildausgabe blieben Vulkan-Prozesse des Zwischenstands 859a64d stehen. Der Client synchronisiert jetzt die Grafik nach dem Abbau der Szene und lässt die Hintergrundwarteschlange vor dem Schließen weiterlaufen. [Vulkan Mobile](Tests30/Natur/Mobile.txt) endete mit leerem und erneut mit vorhandenem Cache regulär. [Forward+](Tests30/Natur/Forward.txt) und [Compatibility](Tests30/Grafik-Windows.txt) beendeten die Grafikprobe ebenfalls mit Code 0.

Beim [Kurzvergleich](Tests30/Natur/Paar.txt) von [ab0e08b](Tests30/Natur/Vorher.jsonl) mit [be486e7](Tests30/Natur/Nachher.jsonl) stimmten alle sechs Kameras, Umgebungen und Zustandsprüfsummen überein. Je zwölf Bilder pro Ort in Mittel auf der RTX 3060 Laptop ergaben im Schnitt 5,5 und 6,6 ms. Am Garten stieg die Bildzeit von 4,70 auf 5,53 ms, am Ufer von 4,55 auf 6,07 ms. Im Dorf sank sie von 6,00 auf 5,34 ms. Die höchste Prozessbelegung lag bei 667 und 777 MiB, die Gerätebelegung über alle Prozesse bei 539 und 536 MiB. Takt und Hintergrundlast schwankten. Der Kurzlauf liefert keine dauerhafte Bildrate.

In der längeren Gegenprobe bei 22:06 Uhr kostete das 61. Bild im Dorf [vor der Lichtkorrektur](Tests30/Natur/Dorf-Vorher.jsonl) 2.627,88 ms. Das Einschalten der ersten Fenster fiel mit dem Stillstand zusammen. Die Simulation selbst brauchte bei der gezielten Fehlersuche unter einer Millisekunde. Mit der Lichtart der Straßenlampen lag das [entsprechende Bild](Tests30/Natur/Dorf-Nachher.jsonl) bei 5,86 ms. Der höchste Wert aller 100 Bilder im Dorf betrug 10,74 ms. Treiberzwischenspeicher und Takt waren nicht festgelegt. Die Messung belegt weder dauerhaft konstante Bildzeiten noch die visuelle Qualität.

## Vom Handstart zum Sommergarten

Die folgenden Angaben bis zum Windows-Abschnitt beziehen sich auf den [früheren Stand derselben Entwicklungsversion](https://github.com/themakina/Bloom-Prosper/commit/c20e5f18cf3d14e636947be9434d8ab0e3c024d9bfa03947eb23694064b5602e). Die längeren Messreihen und Tabellen bleiben historische Vergleichsdaten. Die verlinkten Windows-Protokolle der Kern- und Spieltests dokumentieren inzwischen den aktuellen Build.

- Ein [frischer Windows-Build](../../BUILD_WINDOWS.md) mit Godot 4.5.1 .NET und .NET SDK 8.0.428 lieferte [Kernprüfungen](Tests30/Build-und-Spieltests.txt) einschließlich 1.120 Tagen mit 106 Beeten und [Clientprüfungen](Tests30/Spielablauf-Windows.txt). [Früherer Kern](Tests30/Bloom-Core.txt) · [36 Menüfälle](Tests30/Bedienung.txt) · [21 Wegproben](Tests30/Wegprobe.txt) · [Register](Tests30/Register.txt)
- Am Markt bleiben beim erneuten Laden von zwölf Zwischenständen drei Kompostbeutel auf zwei Wegen, ein Restposten und eine Zahlung erhalten. Die Morgenrunde lehnt nach getrennten Änderungen an Weg, Wasser und Lager jeweils beide Startversuche ohne Buchung ab. Der neu berechnete Auftrag funktioniert.
- Die [Gegenprobe](Tests30/Gegenprobe.txt) fand bei Radieschen zwei gleiche Modelle. Nun unterscheiden sich vier Formen je Kultur bei 18 Kulturen. Die Probe erfasst 300 Beetquadrate, auch bei negativen Koordinaten. Tomaten und Erdbeeren behalten ihre Blattstellung ab der zweiten Wachstumsstufe.
- Im [Schaugarten](Tests30/Schaugarten.txt) stimmen sieben Pflanzplätze mit dem gespeicherten Hof überein. Über **F2 → Schaugarten testen** sind der Tageswechsel, Speichern und Rückkehr zum eigenen Hof geprüft. Das Format BPTAL02 bleibt erhalten.
- Aus dem [Ausgangshof](Tests29/Referenz28/Schaugarten.bloomtal) erzeugte `--summer-garden` unter Windows mit beiden Versionen denselben Spielstand. Gegenüber der mitgelieferten Linux-Datei wich im dekodierten JSON nur die Neigung eines Triebs ab. `world.diary.nature.beds.184.leanZ` betrug 0,19185376 statt 0,19185378. Für diese frühere Probe blieb der mitgelieferte Hof unverändert. Bei der [aktuellen Prüfung](Tests30/Schaugarten.txt) stimmen bis auf die neu gespeicherten Bautage und sechs Zeitpunkte der Wassergaben alle Werte der Windows-Vergleichsstände überein.

## Grafik und Leistung

[Messverfahren](GRAFIK.md#reproduzierbarer-vergleich) · [Prüfergebnis](Tests30/Messung/Vergleich.txt) · [Vier damalige Profile](Tests30/Messung/Profile.jsonl) · [Ortswechsel](Tests30/Messung/Wechsel.jsonl)

Auf dem Lenovo Legion 5 82JU mit Ryzen 5 5600H und RTX 3060 Laptop liefen die Messfenster außerhalb des sichtbaren Desktops. Compatibility, 1.920 × 1.080 Pixel, ohne Ton, VSync oder feste Bildrate. Je Profil dieselben sechs Ansichten mit je sechs Aufwärmbildern und 100 Messwerten. Kamera, Wetter, Anfangs- und Endzustand stimmten pro Ort überein. Der Tiefwert je Ort ergibt sich hier aus dem langsamsten Einzelbild. Die 2.400 Bildzeiten der Windows-EXE belegen keine dauerhafte Bildrate im sichtbaren Spiel.

Pro Profil sind die mittlere Bildzeit in Millisekunden, der niedrigste FPS-Tiefwert der sechs Orte und der höchste gemessene Prozessspeicher in MiB angegeben.

| Profil | ms | FPS | MiB |
|---|---:|---:|---:|
| Niedrig | 2,880 | 68,9 | 616 |
| Mittel | 3,419 | 73,7 | 569 |
| Hoch | 4,874 | 29,5 | 650 |
| Ultra | 5,525 | 43,7 | 652 |

Bei 24 Ortswechseln hatte jeder Ort bei jeder Rückkehr dieselbe Knotenzahl, ohne verwaiste Knoten. Am Startort belegte der Prozess 548, 586, 581 und 592 MiB. Längere Sitzungen bleiben zu untersuchen. Eine isolierte Kopie von **Bildvergleich.ps1** lieferte für Mittel und Hoch [zwölf CSV-Zeilen](Tests30/Messung/Skript.csv). Angepasst waren nur Ausgabepfad, Fensterposition und Tonausgabe.

**Versionsvergleich im Debug-Client auf Mittel.** Der [Ausgangsstand](Tests30/Messung/Base30.jsonl) nutzte für die Messung dieselbe Fensterkorrektur wie der [Entwicklungsstand](Tests30/Messung/Test30.jsonl). Zuvor waren unter Windows nur 1.920 × 1.055 Pixel verfügbar. Die mittlere Bildzeit stieg von 3,901 auf 3,953 ms, das 95. Perzentil sank von 7,3 auf 6,6 ms. Bei jeweils 522,45 Zeichenaufrufen je Bild stieg die Zahl der Geometrieprimitive im Mittel von 1.181.439 auf 1.189.655. Die höchste beobachtete Prozessbelegung lag bei 606 und 549 MiB. Aus je einem Lauf lässt sich kein belastbarer Geschwindigkeitsvorteil ableiten.

**Renderverfahren im früheren Stand.** [Beide Forward+-Läufe](Tests30/Messung/Renderpfade.txt) erreichten alle sechs Perspektiven und endeten regulär. Mobile blieb nach der letzten Detailmeldung zweimal hängen. Die [spätere Gegenprobe](Tests30/Natur/Mobile.txt) dokumentiert den neuen Ablauf zum Beenden.

## Windows und offene Abnahmen

Das [Windows-Archiv](Tests30/Windows-Archiv.txt) aus einem sauberen [Checkout](https://github.com/themakina/Bloom-Prosper/commit/be486e7a7892327d62b0f25e1285cb43854dedf7db418ddb48f400d6afce3838) stimmt mit dem Exportordner überein. Geprüft wurden alle 202 Einträge, PE32+, PCK, die lokale Laufzeit, 109 Oberflächenkarten, sieben Modelle, drei HDR-Panoramen, Lizenzen, CRC und SHA-256.

Beim [automatischen Spieltest](Tests30/Windows-Start.txt) verwendeten alle vier Prozesse die .NET-Laufzeit 8.0.34 aus dem Paket. Der Suchpfad war isoliert. Der Marktverkauf ergab nach einem Neustart einmalig 43,26 € Kassenstand. Die zusätzliche Grafikprobe prüfte die sechs Profile, den Tiefenpuffer und die Ausgabe auf Shaderfehler. Im vierten Prozess ließen sich zwei [Originalspielstände aus 0.2.0.29](../../native/TalTests/Fixtures) laden, weiterspielen und erneut laden. Auf dem Testrechner liegt ein separates portables SDK. Bei einem Lauf ohne Grafikausgabe meldete Godot beim Beenden noch registrierte Objekte. In der gezielten Wiederholung mit `--verbose` und in den vier Paketprozessen trat die Warnung nicht auf. Die Ursache bleibt offen.

Der [interne Bildvergleich](Tests30/Natur/Sommerlicht.txt) nutzt die gerenderte Szene und die [Konzeptvorlage](GRAFIK.md#verbindliches-bildziel). Unter Ultra+ liegt der dunkle Bildanteil im ersten Blick auf den Schaugarten bei 14,6 % gegenüber 15,6 % in der Vorlage. Helle Stellen sind seltener. Die Tomate unter Glas liegt noch stark im Schatten. Der Vergleich umfasst außerdem Haus, Baum, Ufer, Dorf, Markt und eigenen Hof. Er bestätigt weder Fotorealismus noch die visuelle Qualität der Modelle.

**Offen** bleiben der Start auf einem frischen Rechner ohne SDK, der erste Verkauf ohne Anleitung, Sicht- und Tonprüfung, Eingabeverzögerung am Gerät, Videospeicher je Profil und der Test mit einem echten lokalen Modell. Der Windows-Linux-Vergleich des Schaugartens und die [Messung auf der RTX 5080](../../ROADMAP.md) stehen aus.
