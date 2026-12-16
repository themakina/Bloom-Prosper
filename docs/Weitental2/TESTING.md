# 0.2.0.30 · Vom ersten Blatt zur Frucht

**In Entwicklung** · [Geprüfter Spielcode](https://github.com/themakina/Bloom-Prosper/commit/e42e52323a3079d5176d441d575368b1f5aac3dfac6bbb9c9d600a5a60f1ec04) · [Prüfstand](../Hofgarten/Pruefstand.json) · [Prüfverfahren](../../TESTING.md) · [Veröffentlichte Version 0.2.0.29](https://github.com/themakina/Bloom-Prosper/blob/release-0.2.0.29/docs/Weitental2/TESTING.md)

## Sommermorgen nach Regen

Am 16. Dezember wurde der Windows-Export mit `-Gezielt` geprüft. Der [Kernlauf](Tests30/Morgen/Kern.txt) deckt eigenen Hof und Schaugarten, Kannenfüllung, letzte Pflege, Nässe, Lieferfrist, Baukosten, Bestand und ungültige oder verspätete Modellantworten ab. Die Modellwahl wurde mit einem lokalen Prüfdienst getestet. Ein reales Sprachmodell war dabei ausgeschaltet.

Der [Spielweg in der entpackten EXE](Tests30/Morgen/Spiel.txt) beginnt an Tag 74 um 08:02 Uhr. Die Wiese hat 75 % Feuchte und die Tomate unter Glas 25 %. Geprüft wurden unter anderem Abbruch, Teilgabe, Gießen von 3,5 l mit 0,5 l Rest, Laden während der Arbeit, Tür, Auftreffpunkt, Erholung, alle drei Sitzplatzentwürfe und die geänderte Reihenfolge der Morgenrunde. Der Hof finanziert die Platzwahl durch einen Apfelverkauf am Vortag. Der erste Pakettest zeigte, dass das frühere Guthaben für den Wiederaufbau der Terrasse zu niedrig war.

Im [kurzen Vergleich](Tests30/Morgen/Paar.txt) stimmten sechs Kameras, Wetter sowie die Start- und Endprüfsummen überein. Für [vorher](Tests30/Morgen/Vorher.jsonl) und [nachher](Tests30/Morgen/Nachher.jsonl) diente derselbe [gesicherte Hof](https://github.com/themakina/Bloom-Prosper/blob/ad6ef550d08390c5fb23cd1cc03863f10aebe4a2d911e10aaff9e370dfd2c8e4/native/Tal/Schaugarten.bloomtal) vor dem zusätzlichen Apfelverkauf. Auf Mittel mit Compatibility und 1920 × 1080 sank die mittlere Bildzeit im Garten von 3,80 auf 3,73 ms. Über alle sechs Kameras stieg sie von 5,1 auf 5,9 ms, vor allem beim Start und im Dorf. P95 lag bei 23,1 und 23,0 ms. Zwölf Bilder je Kamera erlauben keine Aussage zur Dauerleistung.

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

**Renderverfahren.** [Compatibility](Tests30/Grafik-Windows.txt) und beide [Forward+-Läufe](Tests30/Messung/Renderpfade.txt) erreichten alle sechs Perspektiven und endeten regulär. Mobile unter Vulkan erreichte die letzte Detailmeldung, beendete sich jedoch zweimal innerhalb von 360 Sekunden nicht. Beim bisherigen Spielcode trat der Stillstand im Debug-Client mit einem Zeitlimit von 85 Sekunden ebenfalls auf. Der separate kurze Mobile-Kameralauf endete regulär. Die Ursache bleibt offen. Compatibility bleibt Standard.

## Windows und offene Abnahmen

Das [Windows-Archiv](Tests30/Windows-Archiv.txt) aus einem sauberen [Checkout](https://github.com/themakina/Bloom-Prosper/commit/c4a124176f038d294fe66f6d5ff9c040d7bab3809b3dd4a2039e209867ef01d3) stimmt mit dem Exportordner überein. Alle 201 Einträge sind inhaltlich identisch mit der für die 3D-Probe entpackten Fassung. Die Prüfung umfasst PE32+, PCK, lokale Laufzeit, 32 Texturen, Lizenzen, CRC und SHA-256. Der [automatische Spieltest](Tests30/Windows-Start.txt) startete die EXE zweimal ohne Grafikfenster mit isoliertem Speicherplatz. Die Übergabe nach dem Neustart erfolgte einmal, die Kasse enthielt 43,26 €. Der Rechner verfügt über ein separat eingerichtetes SDK. Für eine Veröffentlichung bleiben die offenen Prüfungen maßgeblich.

**Offen** bleiben der Start auf einem frischen Rechner ohne SDK, der erste Verkauf ohne Anleitung, Sicht- und Tonprüfung, Eingabelatenz, Videospeicher und das Spiel mit aktivem lokalem Modell. Die [nächsten Grafikziele](../../ROADMAP.md) umfassen Arbeitsabstand, Fernansicht und den Vergleich auf der RTX 5080.
