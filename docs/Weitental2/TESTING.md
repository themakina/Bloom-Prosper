# 0.2.0.29 · Sommermorgen im Schaugarten

[Code und Wegprobe](https://github.com/themakina/Bloom-Prosper/commit/4981f426374c10a7e830de7fd7a3a141d53688726306921bcd65f514111826d3) · [Prüfstand](../Hofgarten/Pruefstand.json) · [Spielwege](SPIELTIPPS.md#den-sommergarten-erkunden) · [Prüfverfahren](../../TESTING.md)

## Vom Handstart zum Sommergarten

- Frischer [Spiel-Checkout](https://github.com/themakina/Bloom-Prosper/commit/f89692d0e1d4975d03370d68f26b7176fd71d37c537fedd55e05667f1f91b512) mit Godot 4.5.1 .NET unter Linux. [Kern und Langzeitlauf](Tests29/Build-und-Spieltests.txt) mit 158 Prüfausgaben. Der Vegetationslauf umfasste 1.120 Tage und 106 Beete. [Spielabläufe](Tests29/Spielablauf-Linux.txt) mit 99 Prüfausgaben zu Hof, Markt, Bauen, Lieferungen, Finanzierung, Bedienung und Grafik. [Weitere Kernproben](Tests29/Bloom-Core.txt) · [Menüprüfung](Tests29/Bedienung.txt) · [Vorschau in Node](Tests29/Vorschau.txt).
- [Schaugarten](Tests29/Schaugarten.txt) über F2 laden, Tageswechsel, sichern und alten Hof prüfen. Zusätzlich zwölf Terrassenvarianten, Preis, Zugang, Abbau, Wiederaufbau, Schiebetür und Pegel geprüft. Das Speicherformat BPTAL02 bleibt erhalten. [Registerprüfung](Tests29/Register.txt)
- Der alte Vergleich schlug am neuen Spielstand wegen der hinzugekommenen Gebäude fehl. Die [Wegprobe](Tests29/Wegprobe.txt) prüft die bisherigen Texte weiterhin am [unveränderten Ausgangshof](Tests29/Referenz28/Schaugarten.bloomtal) und die vier Direktziele am neuen Hof. Die korrigierte Probe lief in einem eigenen Checkout. Der Spiel- und Exportcode ist zwischen den beiden verlinkten Commits identisch.
- Zum Nachspielen der Entwicklung im Release-Build der Tal-Tests `--summer-garden` mit dem Ausgangshof und einem freien Ausgabepfad aufrufen. Die Wiederholung erzeugte an Tag 74 einen bytegleichen Spielstand. Keine persönlichen Speicherplätze verwenden.

## Grafik und Leistung

[Messverfahren](GRAFIK.md) · [Referenz 0.2.0.28](Tests29/Messung/Base29.jsonl) · [Aktuelle Messwerte](Tests29/Messung/Test29.jsonl) · [Rendererproben](Tests29/Messung/Renderpfade.txt)

**Sechs Standorte mit identischen Blickwinkeln und Spielzuständen je Versionspaar.** OpenGL, Mesa llvmpipe, 800 × 450, Mittel, je sechs Aufwärmbilder und zwölf Messwerte. Der Test nutzt den bisherigen Vergleichsgarten. Die neue Anlage durchlief separat sechs Perspektiven mit Tageslicht, Regen, Bewölkung, Dunst und Schnee.

Im Kurzlauf von 0.2.0.28 auf 0.2.0.29 ergaben sich folgende Änderungen.

- Die mittlere Zahl der Renderaufrufe pro Bild sank von 612 auf 503. Im Regionsblick stieg sie von 452 auf 485.
- Die mittlere Anzahl der Geometrieprimitive pro Bild sank von 1.516.943 auf 1.052.202.
- Die mittlere Bildzeit stieg von 4.294 auf 5.919 ms. Die Softwaredarstellung teilte Prozessorzeit mit anderen Prüfungen. Der Zeitunterschied lässt sich nicht allein der Spielversion zuschreiben.
- Die höchste gemessene Speichernutzung des Prozesses stieg von 1.212 auf 1.603 MiB.

**Je 24 Ortswechsel.** [Bisheriger Lauf](Tests29/Messung/Base29-Wechsel.jsonl) und [neuer Lauf](Tests29/Messung/Test29-Wechsel.jsonl) mit stabilen Knotenzahlen pro Ort und ohne verwaiste Knoten. Am Startort lagen die vier Prozesswerte bei 880 → 1198 → 1201 → 1177 MiB und 878 → 1276 → 1275 → 1268 MiB. Spitzen der Wechselreihe lagen bei 1218 und 1313 MiB. Den Speicher bei längeren Sitzungen auf der Zielhardware weiter prüfen.

OpenGL beendete den Lauf regulär. Der erste Start ohne Vulkan-Treiber fiel auf OpenGL zurück und zählt nicht als Vulkan-Test. Mit Mesa Lavapipe erreichte Forward+ alle sechs Prüfpunkte. Der Treiber konvertierte RGB8 zu RGBA8. Nach der letzten Prüfmeldung blieb der Prozess über 90 Sekunden im Wartezustand und musste beendet werden. Beim erzwungenen Abbruch meldete Godot Fehler beim Freigeben von Zeichenketten. Die Ursache des Stillstands ist offen. Compatibility bleibt Standard.

## Windows und offene Abnahmen

[Windows-Archiv](Tests29/Windows-Archiv.txt) mit Exportordner verglichen. Geprüft sind PE32+, .NET-Laufzeit, Spieldaten, 32 Texturkarten, Lizenzen und SHA-256.

[Prüfsumme der Windows-ZIP](https://github.com/themakina/Bloom-Prosper/blob/paket-0.2.0.29-windows-x64/SHA256SUMS.txt)

**Offen** bleiben der native Windows-Start, die persönliche Sicht-, Ton- und Spielprüfung, die visuelle Bewertung gegenüber der Referenz sowie Bildrate, Eingabeverzögerung und Videospeicher auf den Zielgeräten. Die Messungen belegen keine 60 FPS. [Offene Grafikziele](../../ROADMAP.md) · [Prüfgrenzen für das lokale Modell](https://github.com/themakina/Bloom-Prosper/blob/release-0.2.0.28/docs/Weitental2/TESTING.md).
