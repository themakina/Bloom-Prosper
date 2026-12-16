# 0.2.0.31 · Hofansicht und Gartenlicht

**In Entwicklung** · Windows x64 · 16.12.2026 · [Spielcode](https://github.com/themakina/Bloom-Prosper/commit/770a04324a9e741a8fe4e5e516e7c18d770cf50efb14be463f2f97e25ae2f1eb) · [Prüfstand](../Hofgarten/Pruefstand.json) · [Freigabe 0.2.0.30](TESTING-0.2.0.30.md)

## Paket und Spielablauf

Der gezielte Export mit Godot 4.5.1 .NET aus einem frischen Checkout ergab ein [bytegleich geprüftes Archiv](Tests31/Windows-Archiv.txt). Die [entpackte EXE](Tests31/Windows-Start.txt) startete mit eigener Laufzeit, setzte den Marktauftrag genau einmal fort und lud die beiden Referenzstände aus 0.2.0.29. Die [Clientprobe](Tests31/Spielablauf-Windows.txt) deckt sechs Grafikprofile, 30 Einstellungen, alle vier Grasstufen, Mähstopp und die 20 Blender-Formen ab. Die [Kernprobe](Tests31/Build-und-Spieltests.txt) lief mit demselben Spielkern vor den abschließenden Darstellungsänderungen.

Im [Schaugarten](Tests31/Schaugarten.txt) und auf dem eigenen Hof wurden unter anderem Abbruch, Teilgabe, Vorrat und Wiederaufnahme [im Spiel](Tests31/Natur/Spiel.txt) geprüft. Der [lokale Prüfdienst](Tests31/Natur/Kern.txt) deckt Ausfälle der Beratung ab. Ein echtes Sprachmodell war nicht installiert.

## Hofansicht und Grafik

Die [Oberflächenprobe](Tests31/Hofansicht.txt) erfasste Full HD, QHD, Ultrawide und 4K. Nach der Ergänzung des Gießvergleichs erreichte der Test mit der entpackten EXE bei 3440 × 1440 alle 404 Ziele. Die Sichtprüfung umfasste das Hauptbild, Schaugarten und eigenen Hof. Eine vollständige visuelle Abnahme aller Dialoge und Eingabegeräte bleibt offen.

[Compatibility](Tests31/Grafik-Windows.txt) und [Vulkan Mobile](Tests31/Natur/Mobile.txt) durchliefen die Detailprüfung. Der [Kurzvergleich](Tests31/Natur/Paar.txt) auf der RTX 3060 Laptop mit 1920 × 1080 und Profil Mittel nutzt dieselben sechs Kameras und Zustände wie 0.2.0.30. Bei zwölf Bildern je Kamera lag das Mittel bei 6,0 statt 6,6 ms, das 95. Perzentil bei 8,5 statt 8,6 ms. Der Spitzenwert des Prozessspeichers stieg von 777 auf 818 MiB. Diese Stichprobe belegt keine allgemeine Leistungssteigerung.

Die Langzeitprobe zum Bewuchs, die ältere Kernprobe und die [lange Messreihe](Tests31/Messung/Vergleich.txt) sind als historische Belege gekennzeichnet. Die vollständige Freigabeprüfung für 0.2.0.31 steht aus. Öffentlich verfügbar bleibt [0.2.0.30](https://github.com/themakina/Bloom-Prosper/releases/tag/release-0.2.0.30).
