# Prüfbericht 0.2.0.17 · Hofatlas und Obstwiese

14. Dezember 2026 · [Master](MASTER_CONCEPT.md) · [Katalogregeln](../Entwicklung/Kataloge.md) · [Vorversion](TESTING-0.2.0.16.md) · [Änderungen](Tests17/Von0216/Vergleich.json)

## Spielablauf

Der [Kernversuch](Tests17/Bloom-Content.txt) beginnt einmal mit dem regulären Handstart. Von 32,00 € gehen 19,95 € für Discovery ab. Beim ersten Absatz bringen drei Portionen 19,02 €. Die neue Kasse von 31,07 € zeigt, warum sich der Baum erst mit weiteren Ernten trägt. Die parallele Probe prüft den Verlust bei Überschreiten der Lagerfrist. Unterschiedliche Partner, Reichweite, ungültige Zuordnungen, Abbruch, verdorbene Ware, Rabatt und vier Ladepunkte pro Rezept sind getrennte Fälle in [ContentTests](../../native/TalTests/ContentTests.cs).

[Bedienprobe](Tests17/Spielablauf-Linux.txt) und [3D-Client](Tests17/Grafik-Linux.txt) · Im Linux-Client wurden Suche, Maschinenvergleich, Auswahl, Platzierung, Ernte, fehlendes Glas, Sechserkauf, Verarbeitung, Laden und Abholung ausgeführt. Die grafische Folge bei 1280 × 720 verwendet einen festen Zeitschritt zur Wiederholung von Eingaben. Sie umfasst 100 protokollierte Ansichten. Stichproben zu Sorten, Anbau, Küche und Katalog wurden auf Lesbarkeit und Zuordnung geprüft. Eine vollständige visuelle Abnahme, tatsächliche Laptopgesten und Hörtest stehen aus.

## Acht Läufe über je 25 Jahre

[Messdaten](Tests17/Obstwiese.jsonl) · Welt 263, 56 Tage pro Jahr, 11.200 Tagesabschlüsse, jährlich Wiederaufnahme. Die **Versuchskasse von 500,00 €** ermöglicht zwei Bäume und eine bezahlte Einkochküche in beiden Vergleichsarmen. Der reguläre Start bleibt bei 32,00 €. Je Sorte wird derselbe Ausgangsstand zweimal eingelesen. Partner ist James Grieve im Abstand von fünf Metern. Wasser nach Feuchte und Regen, tägliche Ernte, Abholung und Marktverkauf. Die zweite Strategie wählt den laut Vorschau günstigsten verfügbaren Ansatz nach positiver Marge je Nacht, kauft bei Bedarf sechs Hüllen und verkauft den Rest frisch.

| Sorte | Absatz | Ernte | Frisch | Verarbeitet | Ansätze | Anfang € | Umsatz € | Ansatz € | Gebinde € | Ende € |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Discovery | Frisch | 789 | 789 | 0 | 0 | 330,55 | 4.951,83 | 0,00 | 0,00 | 5.282,38 |
| Discovery | Küche | 789 | 335 | 454 | 152 | 330,55 | 7.453,07 | 439,50 | 147,42 | 7.196,70 |
| Cox | Frisch | 667 | 667 | 0 | 0 | 321,75 | 4.056,70 | 0,00 | 0,00 | 4.378,45 |
| Cox | Küche | 667 | 255 | 412 | 103 | 321,75 | 6.251,27 | 365,65 | 111,78 | 6.095,59 |
| Grieve | Frisch | 400 | 400 | 0 | 0 | 325,00 | 2.583,75 | 0,00 | 0,00 | 2.908,75 |
| Grieve | Küche | 400 | 0 | 400 | 100 | 325,00 | 4.514,88 | 355,00 | 105,57 | 4.379,31 |
| Bramley | Frisch | 500 | 500 | 0 | 0 | 320,00 | 3.129,07 | 0,00 | 0,00 | 3.449,07 |
| Bramley | Küche | 512 | 129 | 383 | 128 | 320,00 | 4.645,46 | 409,30 | 115,29 | 4.440,87 |

Jeden Tag werden Obstbilanz, verbrauchte Hüllen und Kasse geprüft. Bei Discovery beträgt der Abstand 1.914,32 €. Die Rechnung enthält beschaffte Restbestände im Regal, bewertet freie Arbeitszeit aber mit null. Sie beantwortet nicht, ab wann sich die Anschaffung der Küche lohnt. Bei Bramley unterscheiden sich auch die Erntemengen. Der Abstand im Ergebnis ist kein isolierter Preiseffekt. Die Verarbeitung lag hier bei allen Paaren vorn. Vor einer abschließenden Balanceentscheidung weitere Wetterfolgen, knappere Zeit, Anfahrten und kleineren Absatz untersuchen.

## Zeiten und Grenzen

Linux, Godot 4.5.1 .NET, OpenGL Compatibility, Mesa llvmpipe, 1600 × 900. Der erste Hilfsbildschirm lief nach der Messung in eine Zeitüberschreitung. Die ausgewertete Wiederholung mit längerer Wartefrist endete regulär. Die beiden Profile liefen **ohne feste Bildrate**. Der Testbildschirm meldete fehlende Fensterprotokolle einschließlich FIFO. Die Zahlen messen die virtuelle Umgebung mit Software-Rendering.

| Profil | Objekte | Beete | Bilder | FPS | Langsamstes 1 % in FPS | ms je Bild | RSS MiB | Route µs |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| [0](Tests17/Messung/Profil-0.json) | 183 | 0 | 100 | 2,82 | 1,87 | 354,01 | 778,64 | 379,45 |
| [1](Tests17/Messung/Profil-1.json) | 189 | 6 | 100 | 2,78 | 1,66 | 359,82 | 906,37 | 362,11 |

10.000 Suchanfragen abwechselnd nach Apfel und Beet, jede dritte mit Spielbezugfilter, ergaben 196663 Treffer unter 513 Karten in 218 ms. Der Messfaden reservierte dabei 1600048 Bytes. Keine Bildausgabe in dieser Probe. [Skalierung](Tests17/Messung/Skala.jsonl) bis zu 100.000 Positionen auf 10.000 Beeten misst Teiloperationen der Simulation. Weder 100.000 eigene 3D-Pflanzen noch die endgültige Kataloggröße wurden dabei gerendert. VRAM, GPU-Auslastung, Eingabelatenz, menschliche Abnahme sowie 60/30 FPS auf dem Legion 5 und RTX-5080-Rechner bleiben offen.

## Kompatibilität und Wiederholung

- [Sechs Stände](Tests17/Spielstaende.txt) aus 0.2.0.16 laden nach Ergänzung stabil. [Kern](Tests17/Bloom-Core.txt) und [Simulation](Tests17/Build-und-Spieltests.txt) ergänzen die neuen Fälle. [Messpunkte](Tests17/Messung/Abdeckung.json) wurden in 139 von 139 messbaren Core-Methoden und 462 von 472 TalCore-Methoden betreten. 161 Methoden ohne Messpunkt. Kein verlorener gemessener Aufruf. Das ist keine Zweig- oder Vollabdeckung.
- [Elf Anbaupläne](Tests17/Anbau.jsonl) und [fünf Gartenprofile](Tests17/Garten.jsonl) über je 100 Jahre, [zwölf Teichprofile](Tests17/Teiche.jsonl) über je zehn Jahre. Bei Garten- und Teichprofilen stimmen die wirtschaftlichen Ergebnisse mit dem Vorgänger überein. Laufzeiten, Dateigrößen und Prüfsummen können sich ändern.
- [Studio und Gegenproben](Tests17/Studio.txt), [Register](Tests17/Register.txt), [Filter](Tests17/Filter.txt), [Bestandsschutz](Tests17/Git-Probe.txt) und [Methodenprüfung](../Hofgarten/Methoden-0.2.0.17.tsv). 11 explizite Einzelmarkierungen gelten nur für die vier Sorten, drei Behälter und vier Rezepte. 0 Gesamtfreigaben.
- [Windows-Export](Tests17/Windows-Archiv.txt) aus Linux geprüft auf PE32+, PCK, Laufzeitumgebung, Lizenzen und 198 Archivbestandteile. Kein Ausführungstest unter Windows.

Im Quellverzeichnis mit .NET 8 und Python 3 ausführen. Für die grafische Bedienprobe und die Exportprüfung siehe [Windows-Anleitung](../../BUILD_WINDOWS.md) und [Freigabeprüfung](../../native/Tools/freigabe.py).

~~~text
dotnet build native/TalTests -c Release
dotnet native/TalTests/bin/Release/net8.0/Tal.Tests.dll --content
dotnet native/TalTests/bin/Release/net8.0/Tal.Tests.dll --orchard-years 25
python -B native/Tools/inhalte.py check
python -B native/Tools/inhalte.py audit
python -B native/Tools/registry.py --check
~~~
