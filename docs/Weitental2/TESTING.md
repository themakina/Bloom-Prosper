# 0.2.0.30 · Vom ersten Blatt zur Frucht

**In Entwicklung** · [Geprüfter Spielcode](https://github.com/themakina/Bloom-Prosper/commit/ab0e08b8f161cb0456e4daeecb0ad6a9c8af30e9d19a7cb07d4e9066be85fedc) · [Prüfstand](../Hofgarten/Pruefstand.json) · [Prüfverfahren](../../TESTING.md) · [Veröffentlichte Version 0.2.0.29](https://github.com/themakina/Bloom-Prosper/blob/release-0.2.0.29/docs/Weitental2/TESTING.md)

## Sommermorgen nach Regen

Am 16. Dezember 2026 wurde das Windows-Paket mit `-Gezielt` gebaut. Der [Kernlauf](Tests30/Blick/Kern.txt) deckt Pflanzenrat, letzte Wassergabe, Literfragen, bestätigte Arbeit am nassen Beet, kombinierte Sitzplatzwünsche, freie Wege, Tageswahl, Lieferfristen, Schichtwechsel und die Aufteilung gemeinsamer Vorräte ab. Ein [lokaler HTTP-Prüfdienst](../../native/TalTests/GardenLoopback.cs) ersetzte das Sprachmodell.

Im [Spieltest der entpackten EXE](Tests30/Blick/Spiel.txt) beginnt Tag 74 um 07:38 Uhr mit 75,55 €. Im Sichtfeld liegen reife Freilandkulturen, die Wiese mit 75 % Feuchte und die Tomate unter Glas mit 25 %. Geprüft wurden der direkte Feuchtevergleich, Texteingabe, Teilgabe, Abbruch, Zoom, Laden beim Gießen, die einmalige Buchung von 3,5 l mit 0,5 l Rest und die anschließende Aufrichtung. Beim Umfüllen betrug der gemessene Versatz am Auslauf 2 mm. Auf dem eigenen Hof wurden das Beet im Freien, das Fortsetzen der Morgenrunde und die Arbeitsübergabe geprüft.

Die Startkamera zeigt das Beet unter Glas mit 141,2 statt 117,9 logischen Pixeln Breite bei 1600 × 900. Durch den Rahmen erreichten 54 statt 46 von 81 Strahlen die Bodenhöhe und 61 statt 59 die Laubhöhe. Die geometrische Prüfung lässt die Verdeckung durch Pflanzen aus. Sie belegt keine persönliche Sichtabnahme.

Die [Bedienprobe](../../native/Tal/ResponseChecks.cs) löste zehn Klicks aus. Vom Einspeisen der Eingabe bis zur Rückkehr vergingen im Median 0,80 ms, bis `FramePostDraw` 8,74 ms und höchstens 39,86 ms. Während der lokale Prüfdienst schwieg, stellte das Spiel 160 Bilder dar. Eingabegerät und Bildschirm sind in der Messung nicht enthalten.

Die [Detailprobe mit Vulkan Mobile](Tests30/Blick/Mobile.txt) erreichte alle sechs Perspektiven. Beim ersten Beenden reagierte die EXE nach der letzten Meldung nicht mehr. Das Testskript beendete sie nach 80 Sekunden. Zwei weitere Starts endeten mit Code 0. Die Ursache bleibt offen. Compatibility ist voreingestellt.

Beim [Paarvergleich](Tests30/Blick/Paar.txt) stimmten [vorher](Tests30/Blick/Vorher.jsonl) und [nachher](Tests30/Blick/Nachher.jsonl) alle sechs Kameras, Wetterbedingungen und Zustandsprüfsummen überein. Beide entpackten Fassungen nutzten denselben [Schaugarten](https://github.com/themakina/Bloom-Prosper/blob/088156bec184dbe339a9bf66d89865e15230d391770d5eae0e38db1cd061eed6/native/Tal/Schaugarten.bloomtal) auf der RTX 3060 Laptop mit Compatibility, Mittel und 1920 × 1080. Je Kamera wurden zwölf Bilder gemessen. Im Garten lagen die Mittel bei 4,34 und 4,22 ms. Über alle Ansichten stieg die mittlere Bildzeit von 5,4 auf 7,3 ms, das 95. Perzentil sank von 23,4 auf 14,8 ms. Der Spitzenwert des Arbeitsspeichers stieg von 588 auf 702 MiB.

Der Dorfwert von 13,06 statt 3,63 ms fiel mit unterschiedlichem GPU-Takt zusammen. Bei einer Gegenprobe in umgekehrter Startfolge lagen [alter Stand](Tests30/Blick/Dorf-Alt.jsonl) und [neuer Stand](Tests30/Blick/Dorf-Neu.jsonl) im Dorf bei 3,64 und 4,58 ms. Beide letzten Taktproben vor dem Messende zeigten 1425 MHz. Die kurzen Läufe erlauben keine Aussage zur Dauerleistung. [Früherer Vergleich](Tests30/Pflege/Paar.txt)

## Vom Handstart zum Sommergarten

Die folgenden Angaben bis zum Windows-Abschnitt beziehen sich auf den [früheren Stand derselben Entwicklungsversion](https://github.com/themakina/Bloom-Prosper/commit/c20e5f18cf3d14e636947be9434d8ab0e3c024d9bfa03947eb23694064b5602e). Die umfassenden Tests und längeren Messreihen wurden für den Sommermorgen nicht erneut ausgeführt.

- Ein [frischer Windows-Build](../../BUILD_WINDOWS.md) mit Godot 4.5.1 .NET und .NET SDK 8.0.428 lieferte [160 Kernprüfungen](Tests30/Build-und-Spieltests.txt) einschließlich 1.120 Tagen mit 106 Beeten und [101 verschiedenen Clientmeldungen](Tests30/Spielablauf-Windows.txt). [Früherer Kern](Tests30/Bloom-Core.txt) · [36 Menüfälle](Tests30/Bedienung.txt) · [21 Wegproben](Tests30/Wegprobe.txt) · [Register](Tests30/Register.txt)
- Am Markt bleiben beim erneuten Laden von zwölf Zwischenständen drei Kompostbeutel auf zwei Wegen, ein Restposten und eine Zahlung erhalten. Die Morgenrunde lehnt nach getrennten Änderungen an Weg, Wasser und Lager jeweils beide Startversuche ohne Buchung ab. Der neu berechnete Auftrag funktioniert.
- Die [Gegenprobe](Tests30/Gegenprobe.txt) fand bei Radieschen zwei gleiche Modelle. Nun unterscheiden sich vier Formen je Kultur bei 18 Kulturen. Die Probe erfasst 300 Beetquadrate, auch bei negativen Koordinaten. Tomaten und Erdbeeren behalten ihre Blattstellung ab der zweiten Wachstumsstufe.
- Im [Schaugarten](Tests30/Schaugarten.txt) stimmen sieben Pflanzplätze mit dem gespeicherten Hof überein. Über **F2 → Schaugarten testen** sind der Tageswechsel, Speichern und Rückkehr zum eigenen Hof geprüft. Das Format BPTAL02 bleibt erhalten.
- Aus dem [Ausgangshof](Tests29/Referenz28/Schaugarten.bloomtal) erzeugte `--summer-garden` unter Windows mit beiden Versionen denselben Spielstand. Gegenüber der mitgelieferten Linux-Datei wich im dekodierten JSON nur die Neigung eines Triebs ab. `world.diary.nature.beds.184.leanZ` betrug 0,19185376 statt 0,19185378. Für diese frühere Probe blieb der mitgelieferte Hof unverändert.

## Grafik und Leistung

[Messverfahren](GRAFIK.md#reproduzierbarer-vergleich) · [Prüfergebnis](Tests30/Messung/Vergleich.txt) · [Alle vier Profile](Tests30/Messung/Profile.jsonl) · [Ortswechsel](Tests30/Messung/Wechsel.jsonl)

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

**Renderverfahren.** [Compatibility](Tests30/Grafik-Windows.txt) und beide [Forward+-Läufe](Tests30/Messung/Renderpfade.txt) erreichten alle sechs Perspektiven und endeten regulär. Mobile unter Vulkan erreichte die letzte Detailmeldung, beendete sich jedoch zweimal innerhalb von 360 Sekunden nicht. Beim bisherigen Spielcode trat der Stillstand im Debug-Client mit einem Zeitlimit von 85 Sekunden ebenfalls auf. Der separate kurze Mobile-Kameralauf endete regulär. Den späteren Stand dokumentiert die [erneute Mobile-Probe](Tests30/Pflege/Mobile.txt). Compatibility bleibt Standard.

## Windows und offene Abnahmen

Das [Windows-Archiv](Tests30/Windows-Archiv.txt) aus einem sauberen [Checkout](https://github.com/themakina/Bloom-Prosper/commit/ab0e08b8f161cb0456e4daeecb0ad6a9c8af30e9d19a7cb07d4e9066be85fedc) stimmt mit dem Exportordner überein. Geprüft wurden alle 201 Einträge, PE32+, PCK, die lokale Laufzeit, 32 Texturen, Lizenzen, CRC und SHA-256.

Beim [automatischen Spieltest](Tests30/Windows-Start.txt) verwendeten alle drei Prozesse die .NET-Laufzeit 8.0.34 aus dem Paket. Der Suchpfad war isoliert. Der Marktverkauf ergab nach einem Neustart einmalig 43,26 € Kassenstand. Im dritten Prozess ließen sich zwei [Originalspielstände aus 0.2.0.29](../../native/TalTests/Fixtures) laden, weiterspielen und erneut laden. Auf dem Testrechner liegt ein separates portables SDK.

**Offen** bleiben der Start auf einem frischen Rechner ohne SDK, der erste Verkauf ohne Anleitung, Sicht- und Tonprüfung, Eingabeverzögerung am Gerät, Videospeicher je Profil, Vulkan Mobile beim ersten Beenden und der Test mit einem echten lokalen Modell. Der Windows-Linux-Vergleich des Schaugartens und die [Messung auf der RTX 5080](../../ROADMAP.md) stehen aus.
