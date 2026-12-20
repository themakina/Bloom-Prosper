# Prüfungen von Bloom Intelligence

[Architektur](Spielwelt.md) · [Spieltests und Prüfgrenzen](../Weitental2/TESTING.md) · [Prüfablauf](../../TESTING.md)

## Pflanzenrat bei Ausfall und unter Last

**Bedienung.** Bei einem Dienstfehler der aktiven Beetfrage führt der Pflanzenrat am selben Beet zur manuellen Pflege zurück. Erst die bestätigte Erreichbarkeit öffnet den Zugang wieder. Eine ungültige Auswahl und ein Zeitablauf werden getrennt behandelt. Der [Lauf mit vorgegebenen Antworten](../Weitental2/Tests31/Hofgriffe-Linux.txt) auf [3ca0165fc675](https://github.com/themakina/Bloom-Prosper/commit/3ca0165fc675ffc29eaf573eee75f61d213107eb9a17bd18ba9a6dedec5797ed) prüft den Ausfall und die erneute Freigabe mit `OK RATDIENST`. `OK MODELLORDNER` prüft die gemeinsamen Startargumente aller drei Profile ohne Download. Der tatsächliche Offline-Start des Windows-Pakets bleibt offen.

**Echter Dienst.** Am 20.12.2026 unter Debian 13.7 mit AMD EPYC 9V45, CPU-Kontingent für vier Kerne und 16 GiB RAM. Gemma 4 E2B IT UD-Q4_K_XL, llama.cpp b13368, vier Threads, 4.096 Kontextplätze, ein Serverplatz, keine GPU-Schichten. Die [Aufrufe für die Gartenhilfen](#direkte-gartenhilfen-mit-lokalem-dienst) verwenden eine eigene Testablage je Spielstart. Die Reihenfolge ist Pflanzenrat, Sitzplatz, Morgenrunde. Bei „Start“ ist der Dienst neu gestartet, nur der Pflanzenrat ist dann die erste Anfrage. Beim Folgelauf bleibt der Dienst aktiv. Ein kalter Dateicache ist nicht belegt.

| Code | Frist | Lauf | Pflanzenrat | Sitzplatz | Morgenrunde | Rechtzeitig |
|---|---:|---|---:|---:|---:|---:|
| [17fe3212fecc](https://github.com/themakina/Bloom-Prosper/commit/17fe3212feccbdc98c67146087d55ac63a4d541760bfa9cb9d65df172e9d35ba) | 1.400 ms | Start, parallele Spielprobe | Frist | Frist | Frist | 0/3 |
| [17fe3212fecc](https://github.com/themakina/Bloom-Prosper/commit/17fe3212feccbdc98c67146087d55ac63a4d541760bfa9cb9d65df172e9d35ba) | 3.000 ms | Folgelauf, parallele Spielprobe | Frist | Frist | 2.544 ms | 1/3 |
| [17fe3212fecc](https://github.com/themakina/Bloom-Prosper/commit/17fe3212feccbdc98c67146087d55ac63a4d541760bfa9cb9d65df172e9d35ba) | 3.000 ms | Start nach Ende der Spielprobe | 1.332 ms | 1.340 ms | 1.628 ms | 3/3 |
| [28b9074dbd78](https://github.com/themakina/Bloom-Prosper/commit/28b9074dbd788a02b3ec5a14daefa9e1d7afc94e2cd4325dfb3f23eb5a88a5ce) | 1.400 ms | Start ohne weiteren Spiellauf | Frist | Frist | Frist | 0/3 |
| [28b9074dbd78](https://github.com/themakina/Bloom-Prosper/commit/28b9074dbd788a02b3ec5a14daefa9e1d7afc94e2cd4325dfb3f23eb5a88a5ce) | 3.000 ms | Start ohne weiteren Spiellauf | 1.744 ms | 1.668 ms | 1.684 ms | 3/3 |

Alle 15 Anfragen wurden abgesendet. Zeiten bezeichnen die Abholung im Spiel. „Frist“ zählt je eine Zeitüberschreitung mit manueller Bedienung, die vollständige Dienstzeit ist unbekannt. Die sieben rechtzeitigen Antworten entsprachen dem jeweiligen Kernvorschlag. Keine Beratung löste eine Buchung aus. Dieser Kurzvergleich belegt weder eine Leistung auf dem Zielgerät noch eine optimale Wartefrist. Die Spielvorgaben bleiben unverändert.

**Eingabe mit Bildausgabe.** Die gesonderte Probe auf [3ca0165fc675](https://github.com/themakina/Bloom-Prosper/commit/3ca0165fc675ffc29eaf573eee75f61d213107eb9a17bd18ba9a6dedec5797ed) nutzte Godot 4.8, Xvfb mit Mesa llvmpipe, Compatibility, 320 × 180, synthetische Antworten und zehn synthetische Klicks. Während der Wartezeit entstanden zwei Bilder. Median bis zur Rückkehr des Eingabehandlers 0,92 ms, bis zum gezeichneten Bild 560,17 ms, Maximum 692,57 ms. Eine Messung auf der Spielgrafikkarte bleibt offen.

```bash
BLOOM_TAL_QA=$(mktemp -d) LIBGL_ALWAYS_SOFTWARE=1 LP_NUM_THREADS=2 xvfb-run -a -s '-screen 0 1600x900x24 -nolisten tcp' "$GODOT" --fixed-fps 60 --resolution 320x180 --rendering-method gl_compatibility --audio-driver Dummy --path native/Tal -- --tal-bench --tal-reaktion
```

**Spiel und Kern mit echtem Modell.** Auf 3ca0165f folgten bei eigenem Dienst mit denselben Parametern der [Gerätetest und der Kernvergleich](#direkte-gartenhilfen-mit-lokalem-dienst). Währenddessen lief der allgemeine Spiellauf parallel. Der Modelldienst und seine beiden Prüfprozesse liefen mit `nice -n 7`. Die kleine Stichprobe dient zum Nachweis des Zugriffs und der korrekten Übergänge.

- Das Gerätefenster zählte eine von sechs Antworten innerhalb von 1,4 Sekunden und alle sechs unter drei Sekunden. Das Maximum lag bei 2.420 ms. Das Fenster schlug drei Sekunden und einen erneuten Test vor.
- Mit `--tal-modell=8091:gemma-4-e2b-it --tal-geraeteprobe` wurden alle acht Anfragen aus den Spielfenstern vom Modell beantwortet. Die acht Entscheidungen stimmten mit der Kernregel überein. Nach dem Laden stimmten die Verkaufstour über 46,66 €, Kasse und Lager.
- Mit `--real-model gemma-4-e2b-it 8091 1` bestanden 14 Szenarien je zweimal. Alle 28 Antworten waren formal gültig, ohne Fristüberschreitung. Median 1,6 Sekunden, Maximum 2,8 Sekunden. Vier von vier Referenzfällen waren fachlich richtig und 16 von 16 geprüften Präferenzen plausibel. Acht Modellentscheidungen wichen von der Kernwahl ab. Der Tageslauf bestätigte zwei Entscheidungen und änderte eine. Der Nutzen der Änderungen bleibt gesondert zu beurteilen.

## Direkte Gartenhilfen mit lokalem Dienst

**Gemma 4 E2B auf der Linux-CPU.** Am 20.12.2026 mit [Spielcode 83e78cadb3a9](https://github.com/themakina/Bloom-Prosper/commit/83e78cadb3a96a169a980c9488bdb76c63d4f96739d5e12d2fe447bdbb832624) erreichten bei warmem Dienst **34 von 60** Anfragen die Frist von 1,4 Sekunden. Bei 3 Sekunden waren es **60 von 60**. Alle gültigen Vorschläge bestätigten hier die Wahl der Spielregel. Bei den übrigen 26 Anfragen griff die Zeitgrenze. Insbesondere die Morgenrunde fiel mit der kurzen Frist 14-mal auf die Kernwahl zurück. Die Zahlen beschreiben diese Aufgaben auf diesem Rechner. Die Fristen und die Freigaben im Spiel bleiben unverändert.

### Messung wiederholen

Debian 13.7 x86-64, Kernel 6.18.64, AMD EPYC 9V45 mit fünf sichtbaren logischen Prozessoren, Kontingent für vier CPU-Kerne und 16 GiB Arbeitsspeicher. Godot 4.8 mit .NET ohne Bildausgabe, keine GPU-Schichten. Der Dienst verwendet llama.cpp Build 13368 (`7b923e60a`) und Gemma 4 E2B IT als UD-Q4_K_XL. Der SHA-256-Wert der lokalen GGUF-Datei ist `b52f438017efaec5debf1c0d8be690571e212a07c312f1102bbce927258cfc32`. Die Variable `MODELL` bezeichnet diese lokale Datei.

```bash
export DOTNET_PROCESSOR_COUNT=3 OMP_NUM_THREADS=4
llama-server --host 127.0.0.1 --port 8091 --alias gemma-4-e2b-it --model "$MODELL" --threads 4 --threads-batch 4 --ctx-size 4096 --parallel 1 --no-repack --poll 0 --n-gpu-layers 0 --no-ui --offline --cors-origins localhost --jinja --reasoning off --cache-ram 0
```

Nach der Bereitschaftsmeldung des Dienstes in einer zweiten Shell im Projektstamm mit gebautem Spiel und gesetztem `GODOT` jeweils die betreffende Zeile aufrufen. Jede Zeile startet einen neuen Spielprozess mit eigener Testablage.

```bash
export DOTNET_PROCESSOR_COUNT=3 OMP_NUM_THREADS=4
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-modell=8091:gemma-4-e2b-it --tal-gartenmodell
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-modell=8091:gemma-4-e2b-it --tal-gartenmodell --tal-gartenlang
```

Zunächst jede Frist einmal mit einem frisch gestarteten Dienst messen. Nach dem dritten Dienststart einen Durchlauf mit 1,4 Sekunden zum Einlaufen auslassen. Dann 20 Paare bei fortlaufendem Dienst messen. In ungeraden Paaren mit der kurzen Frist beginnen, in geraden Paaren mit der langen. Jeweils eine Sekunde Abstand nach dem Spielende lassen. 42 ausgewertete Spielstarts ergeben 126 Anfragen. Der zusätzliche Einlauf zählt in keiner Tabelle.

Je Lauf drei Hilfen in fester Reihenfolge. Im ersten Lauf nach dem Dienststart beginnt nur der Pflanzenrat als erste der drei Anfragen. Das belegt keinen kalten Modell- oder Dateicache.

Die Quote zählt gültige, vor der Frist abgeholte lokale Antworten je Versand, einschließlich abgebrochener Anfragen im Nenner. Versand bezeichnet den Aufruf des Dienstanbieters im Spiel. Gleich und anders beziehen sich auf die Kernwahl. Die Probe löst keine Buchung aus.

Zeiten in ms als n / Median / p95. Wartezeit ab Einreihung, Dienstzeit ab Versand, Abholung ab Aufruf der Hilfe. Je Spalte zählen nur vorhandene Zeitwerte der versandten Anfragen. Die Dienstzeit schließt die lokale HTTP-Anfrage ein. Nach einem Abbruch fehlt teilweise das Dienstende. Der Zeitpunkt der Abholung enthält dann auch die Zeit bis zur nächsten Prüfung im Spiel. Der Median mittelt bei geradem n die mittleren Werte. Ab 20 Werten gilt für p95 der aufgerundete Rang 0,95 × n.

### Erster Lauf je Frist nach Dienststart

| Frist in ms | Hilfe | Versuche | Versand | Gültig | Quote | Gleich | Anders | Zeitlimit | Dienstfehler | Ungültig | Veraltet | Abbruch |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1400 | `botany.bed` | 1 | 1 | 0 | 0,0 % | 0 | 0 | 1 | 0 | 0 | 0 | 0 |
| 1400 | `creative.seat` | 1 | 1 | 0 | 0,0 % | 0 | 0 | 1 | 0 | 0 | 0 | 0 |
| 1400 | `priority.morning` | 1 | 1 | 0 | 0,0 % | 0 | 0 | 1 | 0 | 0 | 0 | 0 |
| 3000 | `botany.bed` | 1 | 1 | 1 | 100,0 % | 1 | 0 | 0 | 0 | 0 | 0 | 0 |
| 3000 | `creative.seat` | 1 | 1 | 1 | 100,0 % | 1 | 0 | 0 | 0 | 0 | 0 | 0 |
| 3000 | `priority.morning` | 1 | 1 | 1 | 100,0 % | 1 | 0 | 0 | 0 | 0 | 0 | 0 |

| Frist in ms | Hilfe | Wartezeit | Dienstzeit | Abholung |
|---:|---|---:|---:|---:|
| 1400 | `botany.bed` | 1 / 2,473 / – | 0 / – / – | 1 / 1412 / – |
| 1400 | `creative.seat` | 1 / 0,143 / – | 0 / – / – | 1 / 1416 / – |
| 1400 | `priority.morning` | 1 / 0,109 / – | 0 / – / – | 1 / 1416 / – |
| 3000 | `botany.bed` | 1 / 2,434 / – | 1 / 1683,241 / – | 1 / 1708 / – |
| 3000 | `creative.seat` | 1 / 0,202 / – | 1 / 1489,468 / – | 1 / 1504 / – |
| 3000 | `priority.morning` | 1 / 0,086 / – | 1 / 1225,396 / – | 1 / 1240 / – |

Alle Versuche wurden versandt. Es gab keine Sperre, keinen Zwischenspeichertreffer und kein Warteende vor Versand.

### Fortlaufende Messung am warmen Dienst

| Frist in ms | Hilfe | Versuche | Versand | Gültig | Quote | Gleich | Anders | Zeitlimit | Dienstfehler | Ungültig | Veraltet | Abbruch |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1400 | `botany.bed` | 20 | 20 | 13 | 65,0 % | 13 | 0 | 7 | 0 | 0 | 0 | 0 |
| 1400 | `creative.seat` | 20 | 20 | 15 | 75,0 % | 15 | 0 | 5 | 0 | 0 | 0 | 0 |
| 1400 | `priority.morning` | 20 | 20 | 6 | 30,0 % | 6 | 0 | 14 | 0 | 0 | 0 | 0 |
| 3000 | `botany.bed` | 20 | 20 | 20 | 100,0 % | 20 | 0 | 0 | 0 | 0 | 0 | 0 |
| 3000 | `creative.seat` | 20 | 20 | 20 | 100,0 % | 20 | 0 | 0 | 0 | 0 | 0 | 0 |
| 3000 | `priority.morning` | 20 | 20 | 20 | 100,0 % | 20 | 0 | 0 | 0 | 0 | 0 | 0 |

| Frist in ms | Hilfe | Wartezeit | Dienstzeit | Abholung |
|---:|---|---:|---:|---:|
| 1400 | `botany.bed` | 20 / 2,549 / 2,969 | 15 / 1239,849 / – | 20 / 1328 / 1412 |
| 1400 | `creative.seat` | 20 / 0,119 / 0,252 | 16 / 1209,056 / – | 20 / 1282 / 1412 |
| 1400 | `priority.morning` | 20 / 0,101 / 2,704 | 9 / 1361,368 / – | 20 / 1404 / 1412 |
| 3000 | `botany.bed` | 20 / 2,591 / 3,044 | 20 / 1350,504 / 1669,175 | 20 / 1376 / 1680 |
| 3000 | `creative.seat` | 20 / 0,123 / 1,915 | 20 / 1258,929 / 1477,927 | 20 / 1286 / 1512 |
| 3000 | `priority.morning` | 20 / 0,097 / 1,421 | 20 / 1476,89 / 1580,537 | 20 / 1494 / 1596 |

Alle Versuche wurden versandt. Es gab keine Sperre, keinen Zwischenspeichertreffer und kein Warteende vor Versand.

### Frist im laufenden Hof abgleichen

Am 20.12.2026 lief eine gesonderte Kurzprobe mit dem [Spielcode 30d321e70ff8](https://github.com/themakina/Bloom-Prosper/commit/30d321e70ff8c8f09fb1c16bd4f31ff8ed0acf1e284b356c137b67cfef824e32) unter Linux. Der vor dem Einchecken gebaute Quellstand der Spielprojekte entspricht dem verlinkten Commit. Für CPU, Gemma 4 E2B IT, Quantisierung, Server und Godot gelten die [Parameter der Messreihe](#messung-wiederholen). Die Probe prüft, wann der Hinweis für die betroffene Hilfe gesetzt wird.

Je Frist einmal mit neu gestartetem Dienst beginnen. Dann den Dienst neu starten und nach einem nicht gewerteten Einlauf die Fristen zweimal paarweise vergleichen. Im zweiten Paar die Reihenfolge wechseln. Die drei Hilfen rufen jeweils einen frischen Hof auf. Die zusätzliche Zeile `GARTENHINWEIS` vor `GARTENMODELL` meldet den Zustand der Hilfe im Spiel. Die Probe enthält keine persönliche Sichtprüfung.

| Dienst | Frist | Versandt | Rechtzeitig gültig | Zeitlimit | Fristvermerke |
|---|---:|---:|---:|---:|---:|
| Erster Lauf | 1,4 s | 3 | 3 | 0 | 0 |
| Erster Lauf | 3 s | 3 | 3 | 0 | 0 |
| Warm | 1,4 s | 6 | 3 | 3 | 3 |
| Warm | 3 s | 6 | 6 | 0 | 0 |

Im warmen Lauf mit kurzer Frist stand der Hinweis einmal beim Pflanzenrat und zweimal in der Morgenrunde. Beim Sitzplatz gab es keine Verspätung. In allen 15 rechtzeitigen Fällen entsprach der Vorschlag der Kernwahl. Bei drei Zeitüberschreitungen blieb die manuelle Wahl frei. Keine der Anfragen buchte einen Auftrag. Die Stichprobe erlaubt keine Empfehlung für eine Windows-GPU oder die dauerhafte Änderung der Frist.

### Gleichzeitige Rechenlast bei der Modellprüfung

Am 20.12.2026 lief auf [Stand 61b24160ad10](https://github.com/themakina/Bloom-Prosper/commit/61b24160ad104d6586ab8ca34061b6f9fd6ad88da35c4ed16db2062e93098637) parallel zur Modellprüfung ein weiterer Kernprüflauf. Plattform und Dienst entsprechen der [Linux-CPU-Messung](#messung-wiederholen) mit Gemma 4 E2B IT. Die beiden Befehle stehen im [Ablauf für Gerätefenster und Kern](#gerätefenster-und-andere-aufgaben). Die Hintergrundlast ist keine fest definierte Benchmarklast.

- Gerätefenster mit sechs festen Fragen. Alle sechs Antworten kamen nach 1,4 s und vor 3 s an, maximal 1.768 ms. Das Spiel empfahl eine längere Frist zum Ausprobieren.
- Acht weitere Anfragen aus den Spielfenstern. Alle acht beantwortete das Modell ohne Rückfall. Alle acht Vorschläge stimmten mit der Kernwahl überein.
- Kernlauf mit zwei Durchgängen für 14 Szenarien. Die 28 zulässigen Antworten kamen ohne Zeitüberschreitung an. Median 1,3 s, Maximum 1,8 s. Achtmal wich die Wahl von der Kernregel ab. Jede Wahl wurde geprüft, gebucht und nach dem Laden verglichen. Die Gegenproben für Dienst- und Lastgrenzen hielten den Spielstand unverändert.

Diese Aufgaben haben unterschiedliche Fristen. Die acht Abweichungen belegen keinen spielerischen Vorteil. Der Test bewertet weder den Windows-Start noch GPU- oder Hybridbetrieb.

### Gerätetest und Gartenhilfe im selben Lauf

Am 20.12.2026 auf [Spielcode d7542f83e3ff](https://github.com/themakina/Bloom-Prosper/commit/d7542f83e3ff1612fac9c36d7452995bf1c920388835bdb3b55e08e7e67385ae) mit dem [Linux-CPU-Profil](#messung-wiederholen) von Gemma 4 E2B IT. Parallel lief eine weitere Spielprüfung ohne Bildausgabe. Vier Spielstarts mit demselben lokalen Dienst und den Fristen 1,4 s, 3 s, 3 s und 1,4 s. Für die lange Frist zusätzlich `--tal-gartenlang` übergeben. Der erste Gerätevergleich folgt unmittelbar auf die Dienstfreigabe.

```bash
BLOOM_TAL_QA=$(mktemp -d) DOTNET_PROCESSOR_COUNT=3 OMP_NUM_THREADS=4 "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-modell=8091:gemma-4-e2b-it --tal-geraeteprobe --tal-gartenmodell
```

| Gewählte Frist | Gerätefragen rechtzeitig | Gartenhilfen rechtzeitig | Fristwarnungen im Hof |
|---|---:|---:|---:|
| 1,4 s | 5 von 12 | 0 von 6 | 6 |
| 3 s | 12 von 12 | 6 von 6 | 0 |

In beiden kurzen Läufen empfahl der Gerätetest, drei Sekunden auszuprobieren. Im Hof blieben bei allen sechs Zeitüberschreitungen die Kernwahl und die manuelle Bedienung verfügbar. Der Hinweis erschien bei Pflanzenrat, Sitzplatz und Morgenrunde. Bei drei Sekunden kamen alle sechs gültigen Vorschläge nach 1.828 bis 2.036 ms im Spiel an. Sie entsprachen der Kernwahl. Keine Beratung löste eine Buchung aus. Die festen Gerätefragen und die Anfragen aus dem Hof sind unterschiedliche Aufgaben. Die kleine CPU-Stichprobe unter wechselnder Last erlaubt keine allgemeine Fristvorgabe oder Aussage zur Leistung eines Windows-Laptops.

### Gerätefenster und andere Aufgaben

Einen eigenen Dienst mit den gleichen Serverparametern starten. Der zweite Lauf verwendet den bereits laufenden Dienst. Die drei Gartenhilfen aus dem Fristvergleich werden hierbei getrennt betrachtet.

```bash
export DOTNET_PROCESSOR_COUNT=3
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-modell=8091:gemma-4-e2b-it --tal-geraeteprobe
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --real-model gemma-4-e2b-it 8091 1
```

| Probe | Ergebnis |
|---|---|
| Gerätefenster | Alle sechs Anfragen rechtzeitig, längste Antwort nach 1.356 ms. Der kurze Test sagt die Zuverlässigkeit der Morgenrunde im längeren Vergleich nur eingeschränkt voraus. |
| Laufendes Spiel | 8 von 8 Anfragen aus den Spielfenstern vom Modell beantwortet, 8 gleiche Entscheidungen wie im Kern, kein Rückfall. Nach dem Laden stimmen die bestätigte Tour für 46,66 €, Kasse und Lager überein. |
| Kern mit echtem Dienst | 14 Szenarien je zweimal, 28 gültige Antworten, keine Fristüberschreitung, 8 abweichende Entscheidungen. Alle 16 geprüften Präferenzen sind nach den Fallregeln plausibel. |
| Schutz und Tageslauf | Bei abgeschaltetem Dienst, Ressourcenmangel, unerreichbarem Port, Zeitlimit oder Abbruch bleibt der Hof bytegleich. Separat über einen Tag 3 Rückfragen, 2 Bestätigungen, 1 Änderung und kein Rückfall. |

**Offen bleiben** der Nutzen im mehrjährigen Vergleich, Prüfungen mit natürlichem Spieltempo und sichtbarer Grafik, die Bildzeit und die Geräteprüfung mit Windows und GPU. Die Prüfung der CPU-Fristen liefert keine Aussage über eine bestimmte Laptop-Grafikkarte.

## Hofgrenzen für verhandelte Verkäufe

BP-082.03 und BP-085.01 · [Preiswahl](../Weitental2/SPIELTIPPS.md#verhandeln-und-preise-nachrechnen). Die Empfehlung beschränkt sich auf vorhandene, zulässige Optionen der jeweiligen Runde. Das Modell kann eine Kennung vorschlagen. Den Stückpreis erzeugt die Spielregel. Die Vergleichsgröße für die Abweichung ist das klassische Gebot derselben Runde.

- [Marktprobe](../../native/TalTests/IntelligenceTests.cs) mit `--mind` und `OK GEBOTSGRENZEN` prüft zwei zunächst mögliche Zusagen, die Sperre bis zur Übergabe, eine neue Anfrage gegen den Restbetrag sowie Abbruch, erneute Freigabe und Laden. Die Umsätze bleiben unabhängig vom Gesprächsverlauf erhalten. Frühere Höfe ohne Umsatzstand starten die Zählung bei null.
- [Bedienprobe](../../native/Tal/MindChecks.cs) mit `--tal-check --tal-mind` und `OK PREISEMPFEHLUNG` prüft die Eingabe der Grenzen, einen ungültigen Centbetrag und die unverbindliche Übernahme des Preisvorschlags. Sie vergleicht den gespeicherten Hof vor und nach dem Gegenangebot. Beide Proben benötigen kein Modell und belegen keine Preisqualität einer echten Inferenz.

Der [Vergleich im Gespräch](../../native/Tal/TalkWindow.cs) zeigt nur erreichbare Erstgebote anderer Haushalte mit derselben Menge, Güte und dem letzten übermittelten Wunschpreis. `OK KUNDENWECHSEL` aus `--mind` prüft die Übereinstimmung mit einzelnen Erstrunden, die Sperre bei geänderten Hofgrenzen und die ausschließliche Zahlung des gewählten Haushalts nach Laden. `OK GEBOTSVERGLEICH` aus `--tal-check --tal-mind` prüft Rückkehr mit ungesendeter Eingabe und den Betrag nach dem Wechsel. Die Haushalte bieten dabei nicht eigenständig nach.

**Preisversuche der Nachbarbetriebe** · BP-066.08. Keine neue Modellfrage. Die [Preisregel](../../native/TalCore/NeighbourFarms.cs) beginnt beim Kurs der eigenen Kultur am Anbautag. Die drei Betriebe rechnen mit 92 %, 106 % und 98 % des jeweiligen Bezugswerts. Am Verkaufsmorgen ist dieser Wert der auf Cent abgerundete Stückdurchschnitt des echten Marktgebots. Nach einer Ablehnung sinkt das Ziel auf höchstens 90 % des neuen Durchschnitts. Die Preisgrenze übernimmt die halbe Änderung ab zwei Cent. Vor Verderb, spätestens am dritten Morgen, und bei ausgeschalteter Marktregel gilt der erreichbare Preis. Eine abgelehnte oder nach einer Betriebspause verdorbene Partie erhöht das Marktangebot nicht. Die Rechnung nach Saat vergleicht den Erlös mit dem Katalogpreis für Saatgut anteilig zur Standardernte.

`--mind` und `OK PREISREAKTION` vergleichen die erste Ernte vom selben Hof mit und ohne zusätzlichen Angebotsdruck. Im ersten Gegenversuch beginnen 60 Stück als regionales Überangebot. Im zweiten verkauft der Hof in fünf echten Fahrten je fünf Stück vor der Ernte der Nachbarn. Wiederholtes Laden führt zur gleichen einzelnen Abnahme. `--tal-check --tal-mind` prüft mit `OK PREISKARTEN` die sichtbare Preiswahl und die gelagerte Partie nach Laden. `--preiswege` behält den Vergleich für den bisherigen festen Lieferplan bei.

**Pflanzengesundheit und Einzelrat** · BP-082.03. `--mind` prüft mit `OK DIAGNOSERECHT` die Sperre des Kurzauftrags und der Sprechstunde. Bei ausgeschalteter Pflanzengesundheit vergleicht der Prüfdienst nach Laden den vollständigen [Modellkontext](../../native/TalCore/PlantConsult.cs) eines gleich feuchten Radieschenbeets mit und ohne Insektenbefall. Beide Anfragen sind identisch. `--tal-check --tal-mind` prüft mit `OK DIAGNOSEZUGANG` am einzelnen Beet, dass das Öffnen allein keine Modellfrage auslöst. Der bei erteilter Freigabe mögliche Behandlungsvorschlag entfällt nach dem Widerruf. Die manuelle Vorschau muss nach dem Wechsel erneut bestätigt werden. Die Prüfung verwendet einen lokalen Prüfdienst ohne Modellgewichte.

**Automatische Dorfplanung** · BP-082.03. `--mind` prüft mit [OK DORFFREIGABE](../../native/TalTests/WorldDecisionTests.cs) einen offenen Morgenplan und einen Spielstand ohne Vormerkung. Nur die automatische Wahl zwischen mehreren Zielen erlaubt eine Rückfrage. Die Vormerkung gilt für die Freigaben des Morgens und erlischt vor dem Einreihen beim lokalen Dienst. Bei zu wenig Arbeitsspeicher bleibt sie im Spielstand erhalten. Laden während einer offenen Antwort, Dienstfehler, Zeitlimit und eine ungültige Antwort eröffnen keinen zweiten Versuch. Die [Bedienprobe](../../native/Tal/MindDeskChecks.cs) unter `--tal-check --tal-mind` zeigt mit `OK DORFZIEL` den Weg von der Lesesperre zur Tagesfreigabe, die manuelle Bestätigung, Laden mit verfügbarem Prüfdienst und eine neue bewusste Auswahl. Beide Proben verwenden kontrollierte Antworten ohne Modellgewichte.

**Handwahl und Freigaben** · BP-082.03. `--mind` prüft mit `OK AUFTRAGSGRENZEN` die [Auftragsfreigabe](../../native/TalCore/BloomFramework.cs) für Tagesnachfrage, Nachbaranbau, Verkaufstour, Beetprognose, Pflanzensprechstunde, Hofrat, Aussprache, Hofgebot, Pflegeweg, Einzelpflege und Dorfplan. Jede Probe trennt Leserecht, Vorschlagsrecht, Widerruf mit Wiedererteilung, Tageswechsel, Laden und zwei konkurrierende Bestätigungen ohne Gerät. Beim Dorfplan und beim Hofhinweis bleibt selbst bei gleichem Vorschlag nur eine Bestätigung wirksam. Ein erfolgreicher Abschluss entwertet gleichzeitig offene Vorgänge derselben Aktionsart in dieser Sitzung. Neu geöffnete Vorschläge bleiben möglich. Eine verspätet übergebene Antwort des Prüfdienstes auf eine Tour darf die Handwahl nicht ersetzen. Das ist eine Gegenprobe im Kern, die Oberfläche bietet während der Wartezeit bereits den klassischen Ausstieg an.

`--tal-check --tal-mind` prüft mit `OK WAHLRECHTE` die Wahl des Vorschlagsrechts in der Arbeitsplanung, die gesperrte Übernahme im Hofrat und den Rückweg zur Freigabe. Erst die bewusste Wahl öffnet den Hinweis. Die Prüfung nutzt keinen echten Modellserver.

**Pflegegrenzen je Weg** · BP-082.03. In `--mind` prüft `OK KI-PFLEGEGRENZE` [beim Pflegevergleich](../../native/TalCore/CarePlanner.cs), welche Wege das Spiel dem Prüfdienst anbietet. Bei einem Hundertstelliter oder einer Minute unter dem nötigen Rahmen fehlt die ganze Runde. Ohne passenden Weg bleibt der Dienst unberührt. Der [Kernlauf](../../native/TalTests/WorldDecisionTests.cs) prüft auch Widerruf und erneute Erlaubnis, ungültige Eingaben, Verwerfen alter Antworten, Laden und bewusste Umplanung von Hand. `OK BEDARFSGRENZE` verfolgt den bestätigten Bedarf bis zur tatsächlichen Abgabe durch eine Gartenkraft und über zwei Kannen mit kleiner gewordenem Bedarf nach dem Laden.

Im [Bedienlauf](../../native/Tal/MindChecks.cs) mit `--tal-check --tal-mind` zeigt `OK PFLEGEWEGRECHT`, dass sich die Grenzen mit 120 % Schrift setzen, bei einem abgebrochenen Entwurf erhalten und aus der gesperrten Planung erneut öffnen lassen. Auf den bestätigten Teilweg folgt die restliche Morgenrunde von Hand. Der Minutenwert begrenzt die Planung beim Start. Es gibt keine automatische Unterbrechung laufender Arbeit nach einer Stoppuhr. Die Prüfungen erfordern weder ein Modell noch einen Download.

**Geplante Verkaufstouren** · BP-082.03. `OK KI-TOURFREIGABE` mit `--mind` prüft die [Auswahl aus ausführbaren Wegen](../../native/TalCore/DispatchPlanner.cs) am exakten Zeit- und Erlösgrenzwert sowie bei einer Minute zu wenig oder einem Cent zu viel Mindestforderung. Eine unzulässige Tour erreicht den Prüfdienst nicht. Konkurrierende Bindungen, Laden, Tageswechsel und Widerruf vor und nach der Zusage sind getrennte Fälle. Der gesperrte Schnellweg zur Pflanzenpflege hindert die direkte Handarbeit nicht. `OK TOURRECHTE` unter `--tal-check --tal-mind` prüft die Aussprachefreigabe und die Bedienung der Tourgrenzen. Die Grenzen zählen pro Tour und lassen die getrennten Verhandlungsgrenzen am Hofstand unverändert.

**Mitbieten am Hofstand** · BP-085.01 und BP-082.03. Ein Erstgespräch kann die lokale Modellwahl verwenden. Der gemeinsame Wunschpreis löst ausschließlich zwei klassische Berechnungen aus. Ein Haushalt erfährt weder das vorangegangene Gebot noch die Gesprächsgeschichte des anderen. Bei der Wahl werden beide Gebote erneut geprüft. Die ausdrückliche Zusage im gewählten Gespräch bleibt erforderlich.

- `--mind` prüft mit `OK MITGEBOT` zwei Einzelrechnungen, verschiedene Vorgeschichten, Abbruch, konkurrierende Bindung und Widerruf. `OK BIETWEGE` prüft dieselbe Lieferung nach Laden ohne Gerät und mit genau einer Antwort eines Prüfdienstes. Beide Wege kontrollieren Kasse, Erinnerung und die Meldung im Hofjournal.
- `--tal-check --tal-mind` prüft mit `OK MITGEBOT 3D` die Centgrenze, den Abbruch des Vergleichs und die Wahl des zweiten Haushalts samt Preisnachweis. Die Bedienprobe endet vor der Zusage.
- `dotnet run --project native/TalTests -- --local-model gemma-4-e2b-it 8091 --mitgebot` erwartet einen bereits laufenden lokalen Dienst und eine gültige Antwort auf die erste Preisfrage. `OK LOKALES MITGEBOT` setzt die tatsächliche Übergabe nach Laden voraus. Die Probe verwendet fest vorgegebene Lastwerte und bis zu 60 Sekunden Dienstfrist. Sie prüft weder die Gartenfrist noch die Eignung eines Geräts.

Linux x64, Stand `9f5fdda5` vom 20.12.2026 · `OK LOKALES MITGEBOT` mit Gemma 4 E2B IT, UD-Q4_K_XL, lokal geprüftem Modell und CPU ohne Grafikbeschleunigung. Ein neuer Prozess auf Port 8091 mit zwei Rechenthreads beantwortete genau eine Frage. Der klassische Folgevergleich erzeugte keine weitere Modellanfrage. Guthaben, Erinnerung und Hofjournal stimmten nach der Übergabe auf dem wieder geladenen Hof. Der Lauf ist ein Funktionsnachweis unter paralleler Last.

```sh
llama-server --host 127.0.0.1 --port 8091 --alias gemma-4-e2b-it --model klein.gguf --ctx-size 4096 --parallel 1 --no-repack --poll 0 --n-gpu-layers 0 --no-ui --offline --cors-origins localhost --jinja --reasoning off --cache-ram 0 -t 2 -tb 2 --threads-http 1 --log-disable --load-mode mmap --lazy-mode on
```

Der Rundenvergleich nutzt den letzten geprüften Preis desselben Haushalts und dieselbe Menge. `OK RUNDENERLÖS` aus `--mind` prüft drei Runden, Laden der Zusage und der Zahlung, Abbruch, fehlende frühere Preise und unzulässige Centbeträge. `OK RUNDENVERGLEICH` aus `--tal-check --tal-mind` trennt die Angebotsdifferenz für zwei Stück von der bezahlten Einzelübergabe im Rückblick. Weder Vergleich noch Absage erzeugen einen Erlös.

Die [Prüfung der Marktfreigabe](../../native/TalTests/ReasoningTests.cs) mit `--mind` und `OK HAUSHALTSFREIGABE` kontrolliert den tatsächlichen Inhalt der Anfrage an einen Prüfdienst. Ein gesperrter Haushalt und eine Preisgrenze außerhalb des Angebots verhindern den Versand. Bei 0 % Abweichung erhält der Dienst nur die klassische Variante. Ein höherer Mindestpreis kann ausschließlich eine höhere Variante zulassen. Eine weitere Antwort ersetzt keine angenommene Wahl. Die Sperre nach der Zusage hält die vereinbarte Zahlung nach Laden aufrecht. `OK KUNDENFREIGABE` aus `--tal-check --tal-mind` prüft die einzelnen Haushaltsschalter, einen abgebrochenen Entwurf und den weiterhin erreichbaren manuellen Handverkauf. Die Auswahl umfasst nur Verhandlungen am eigenen Stand. Modellqualität und automatische Entscheidungen in anderen Bereichen sind damit nicht geprüft.

## Abholungen im Betriebsgedächtnis

BP-083.02 · [Bedienung und Vergessen](../Weitental2/SPIELTIPPS.md#verhandeln-und-preise-nachrechnen). Die Suche nach Waren und Ereignissen verknüpft Begriffe im Spiel mit gebuchten Ergebnissen. „Fehlmenge“ umfasst beispielsweise Ausfälle und Teilabholungen. Die Suche nutzt lokal die Schreibvarianten der Hofchronik. Sie sendet weder Daten noch Suchtexte an ein Modell. Eine freie Sprachsuche über beliebige Hofdaten ist damit nicht belegt.

Im [Hofgedächtnis](../../native/TalCore/BloomMemory.cs) bleibt je Betrieb und angefragter Ware für höchstens fünf Ergebnisse je eine Zeile mit Häufigkeit und letztem Termin erhalten. Die Ergebnisse unterscheiden vollständige Abholung, Abholung mit Bonus, Teilabholung, Ausfall und Buchungsgrenze. Bei alten Höfen lassen sich nur geprüfte Einzelbelege aller noch laufenden Verträge übernehmen. Eine leere Liste nach dem Vergessen verhindert, dass diese Belege wieder als Erinnerung auftauchen. Ein abgeschlossener Altvertrag ohne Einzelbelege lässt sich aus dem Tageserlös nicht eindeutig rekonstruieren.

- [Kernprobe](../../native/TalTests/DealTests.cs) mit `--enterprise` und `OK VERTRAGSGEDÄCHTNIS` prüft zwei Betriebe, die Zusammenfassung wiederholter Teilabholungen, Ausfall, Bonus, getrenntes Vergessen, Althöfe und das Abweisen doppelter oder falsch zugeordneter Daten.
- [Bedienprobe](../../native/Tal/MindChecks.cs) mit `--tal-check --tal-mind` und `OK ABHOLRÜCKBLICK` sucht nach einem abgeschlossenen Vertrag, wechselt bei offener Löschbestätigung zum anderen Betrieb und prüft die Kasse sowie erneutes Laden. Beide Läufe arbeiten ohne Sprachmodell.

Die Probe `OK PARALLELRÜCKBLICK` aus `--enterprise` prüft je zwei vereinbarte Kürbisse für Gasthaus und Mühle an verschiedenen Abenden. Beide Abholungen gelten als vollständig. Die Belege behalten ihre Preise nach Laden, Übernahme aus zwei laufenden Verträgen und Löschen der Erinnerung eines Käufers. Eine beschädigte Sollmenge unter der abgeholten Menge wird abgewiesen.

Die Suche im Haushalt ergänzt die zwölf jüngsten Gespräche um höchstens einen älteren Beleg pro Ware und Ausgang, sofern er im kurzen Verlauf fehlt. Das Verhandlungsmodell erhält diese Zusatzbelege nicht. Die [Zehnjahresprobe](../../native/TalTests/DealTests.cs) mit `--enterprise` und `OK ZEHNJAHRESRÜCKBLICK` durchläuft zehn Jahre mit je vier Jahreszeiten zu sieben Tagen. Sie vergleicht die frühe Zahlung und den ersten Vertragsbeleg mit der späteren Suche. Jährlich wird ein weiterer Vertrag des zweiten Käufers zwischen den beiden Abholungen geladen und die Folgezahlung getrennt vom Bonus geprüft. Die [Bedienprobe](../../native/Tal/MindChecks.cs) mit `--tal-check --tal-mind` und `OK GESPRÄCHSSUCHE` trennt bezahlte und abgelehnte Angebote und wechselt den Haushalt. Beide Proben verwenden nur lokale Suchregeln und belegen keine allgemeine Sprachverarbeitung oder Modellanpassung.

Die lokale Suche bildet aus dem belegten Ausgang, der Warennummer, Soll- und Istmenge, Zahlung, Strafe, Bonus und Tag voneinander unabhängige Merkmale. Die Auswertung nutzt einen begrenzten Wortschatz mit Formulierungen für Ein- und Ausschluss. Sie bewertet nur den letzten vorhandenen Einzelbeleg der jeweiligen Zusammenfassung. Ein unbekannter Ausdruck oder ein Widerspruch liefert keine passende Zeile. Der Suchbegriff ändert nie den ausgewählten Haushalt oder Betrieb.

`OK BELEGFRAGEN` prüft mit `--enterprise` nach zehn Spieljahren die Abgrenzung von Tomate und Tomatensoße, volle Abholung mit und ohne Bonus, Fehlmenge mit und ohne Geld, verneinte Aussagen, Datum und Löschung. In diesem Verlauf bleiben vier Betriebsbelege sowie zwölf Gespräche und ein älterer Zahlungsnachweis erhalten. `OK SUCHMERKMALE` prüft mit `--tal-check --tal-mind` die Ergebnisse beim Wechsel der Frage im selben Fenster. Keine Ähnlichkeitsvektoren oder Suchtexte werden gespeichert.

## Namen mit lokalem Modell prüfen

[Spielcode 3d16e57e](https://github.com/themakina/Bloom-Prosper/commit/3d16e57ee50cfef446e89824bda564cc13057e75bf95f05410c30089667eecd3) · Debian 13, AMD EPYC 9V45, CPU, Gemma 4 E2B IT (UD-Q4_K_XL), Kontext 4096, eine Anfrage gleichzeitig. Im Kern entstehen bei Welt-Seed 3 je ein Orts- und Rufname im ersten Versuch. Die beiden Aufrufe von `SuggestName` mit einer Frist von 35 Sekunden dauern 4.506 und 2.156 ms. Beide Vorschläge bestehen die Spielprüfung und bleiben nach Übernahme mit `AcceptName` und dem Laden erhalten. Zwei Aufrufe, keine Fristüberschreitung und kein Ersatzname. Die Lastwerte für die Freigabe sind vorgegeben.

Im Godot-Client 4.8 ohne Bildausgabe mit demselben Dienst und `--tal-check --tal-modell=8091:gemma-4-e2b-it --tal-gartenmodell` überschreiten alle drei gesendeten Anfragen die Frist von 1.400 ms. Der Client holt die Zeitüberschreitung nach 1.404 ms für Pflanzenrat, 1.424 ms für Sitzplatz und 1.412 ms für Morgenrunde ab. Damit sind 0 von 3 Antworten rechtzeitig verwendbar. Die Bedienung bleibt frei, kein Modellvorschlag löst eine Buchung aus. Ein Aufruf je Aktion unter paralleler Prüflast erlaubt keine Aussage zur Verteilung oder zur Leistung unter Windows. Ersteinrichtung, Offline-Neustart und Grafikbeschleunigung auf dem Zielgerät sind offen.

### Namenswahl im Spiel bis zum Zuzug

**Zwei bestätigte Vorschläge.** Mit [Spielcode 815cca69232f](https://github.com/themakina/Bloom-Prosper/commit/815cca69232fbdff461108b5a6070f7394274e3a91eaced2274059dc746916a9) hat der laufende Godot-Client auf Debian 13.7 (AMD EPYC 9V45, CPU-Kontingent für vier Kerne, 16 GiB RAM) den unten beschriebenen Weg bis zum Zuzug geprüft. Der lokale Dienst llama.cpp b13368 mit Gemma 4 E2B IT UD-Q4_K_XL, zwei CPU-Threads und 4096 Kontextplätzen antwortete bei Orts- und Rufname jeweils im ersten Versuch. Zwei gültige Antworten, keine Zeitüberschreitung und kein Rückfall. Reines Leserecht sperrte die Übernahme. Beide Namen blieben nach Bestätigung und Laden erhalten. Der Dienst meldete für die beiden Anfragen 19,02 und 10,80 Sekunden bei parallelen Prüfungen. Die Werte erfassen die Serverzeit. Sie eignen sich weder als Messung der gesamten Bedienzeit noch für eine Hardwareempfehlung. Windows und GPU sind separat zu prüfen.

Entwicklungsstand der Namensprobe · BP-058.14 und Teilprüfung BP-082.03. [Bedienung](../Weitental2/SPIELTIPPS.md#lokales-sprachmodell-einrichten). Für einen eigenen Prüflauf unter Linux die bereits geprüfte Gemma-4-E2B-IT-Datei (UD-Q4_K_XL) als `MODELL` und die ausführbare Godot-4.8-.NET-Datei als `GODOT` setzen. Im ersten Terminal den Dienst starten und nach der Probe beenden.

```sh
llama-server --host 127.0.0.1 --port 8091 --alias gemma-4-e2b-it --model "$MODELL" --threads 2 --threads-batch 2 --ctx-size 4096 --parallel 1 --no-repack --poll 0 --n-gpu-layers 0 --no-ui --offline --cors-origins localhost --jinja --reasoning off --cache-ram 0
```

Im zweiten Terminal aus dem Projektstamm mit gebautem Client und vorhandenem Importcache ausführen.

```sh
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-modell=8091:gemma-4-e2b-it --tal-namensmodell
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-halle
```

**Echter Dienst auf der CPU** · In [LiveNameChecks](../../native/Tal/MindLiveChecks.cs) am Hof mit Welt-Seed 151 blieben Vorschläge nach Laden mit reinem Leserecht gesperrt. Nach der Freigabe im Fenster bestand je ein Orts- und Personenname im ersten Versuch die Fachprüfung. Die Vorschau änderte den gespeicherten Hof nicht. Beide einzeln bestätigten Namen überstanden Laden, Zuzug und erneutes Laden. Das Marktschild und die ursprüngliche Wohnadresse stimmten. Die Gerätefreigabe wurde zurückgenommen. Bei einem gesonderten Wiederholungslauf mit lokaler Durchleitung zur Sichtprüfung entsprachen beide Vorschläge der Zielart und dem vorgegebenen Anfangsbuchstaben. Der Ortsname griff das Bachmotiv auf. Dies ist eine sprachliche Stichprobe, keine allgemeine Qualitätsmessung. `OK NAMENSFENSTER` prüft die technische Annahme, keine Sprachbewertung, Windows-Einrichtung oder Grafikbeschleunigung.

**Kontrollierte späte Antworten** · [TownNameChecks](../../native/Tal/HallChecks.cs) lieferte einen gültigen Namen erst nach Zielwechsel und Rückkehr oder nach Entzug und sofortiger erneuter Freigabe. Beide Male blieb die alte Antwort unverfügbar (`OK NAMENSRÜCKKEHR`). Der Hallenlauf benötigt keinen Modelldienst.

## Einrichtung und Pflanzenrat im Entwicklungsstand prüfen

[Bedienweg im Spiel](../Weitental2/SPIELTIPPS.md#lokales-sprachmodell-einrichten) · Die folgenden Schritte sind Abnahmekriterien für die Entwicklung nach Windows 1.4.0.0. Die bisherigen Messungen gelten für die jeweils genannten Versionen.

1. Im entpackten Windows-Paket ein CPU-Profil wählen. Vor und nach Abbruch des Internethinweises prüfen, dass kein Download beginnt. Den ersten Abruf nur mit **Herunterladen und starten** auslösen. **Offline starten** getrennt mit fehlenden und vollständigen Dateien prüfen. **Dienst beenden** darf keinen fremden Prozess beenden. GPU und Hybrid mit eigenem Server getrennt prüfen.
2. Nach erfolgreicher Einrichtung die automatisch gespeicherte CPU-Verbindung prüfen. Kein Spielbereich darf dadurch zusätzliche Rechte erhalten. Gerätefreigabe aus, nur als Entwurf, gespeichert und wieder entzogen prüfen. Beim Bereich **Bloom Botany** nacheinander **Klassisch**, **Analyse** mit **Nur lesen** und **Analyse** mit **Vorschläge** wählen. Nur die letzte Kombination darf bei gespeicherter Gerätefreigabe und passendem Dienst den Pflanzenrat öffnen. Alle Zugänge am Beet prüfen, auch über die Feuchteanzeige und den Standort.
3. Die [Modellliste](../../native/Tal/BedService.cs) mit `BedService.CheckReplies()` ohne Server prüfen. Für die Verbindungsprobe ausschließlich `GET http://127.0.0.1:<Port>/v1/models` ohne Proxy, Umleitung, Cookies oder Hofdaten zulassen. Fehlender Dienst, Abbruch, Fristüberschreitung von zwei Sekunden, Fehlerstatus, mehr als 64 KiB Antwortinhalt und abweichende Kennung müssen den Zugang sperren. Nur eine exakt passende Kennung in `data[].id` zählt. Nach einem Profilwechsel darf eine alte Antwort das Fenster nicht öffnen.
4. Ohne Modell Feuchte, Standort, Verlauf, Pflege und Teilgabe prüfen. Bei aktivem Dienst am trockenen Beet die Menge ändern, abbrechen und anschließend genau eine Gabe bestätigen. Die Modellliste belegt nur die gemeldete Kennung. Den tatsächlichen Versand einer Frage und eine rechtzeitige gültige Antwort unabhängig davon prüfen.

### Profilübernahme und Ausfall ohne Modellgewichte prüfen

Aus dem Projektstamm mit gebautem Spiel, PowerShell und der in der [Prüfanleitung](../../TESTING.md) gesetzten Variable `GODOT`. Jeder Godot-Lauf erhält einen eigenen Prüfstand.

```sh
pwsh -NoProfile -File native/TalTests/Startprofil-Test.ps1
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --geraeteprobe
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-mind
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-bench --tal-regen
```

| Nachweis | Aussage der Probe |
| --- | --- |
| [`OK MODELLPAKET`](../../native/TalTests/Startprofil-Test.ps1) | Ein Ersatz für curl prüft den Internethinweis vor dem Abruf, Unterbrechung und Fortsetzung. Die Prüfung unterscheidet eine fehlerhafte Teildatei von einer bereits vorhandenen abweichenden Datei. |
| [`OK RAMWAHL`](../../native/TalTests/Startprofil-Test.ps1) | Der Starter erhält für jede CPU-Grenze von 12 und 44 GiB einmal den genauen Wert und einmal ein Byte weniger. Der angezeigte Speicher in ganzen MiB bleibt unterhalb der Sperre erkennbar. Bei abgewiesenem Qwen4-Profil besteht die genannte Alternative die CPU-Prüfung mit derselben Speichervorgabe. |
| [`OK DIENSTHERKUNFT`](../../native/Tal/MindChecks.cs) | Zwei simulierte Meldungen eines bereits laufenden Dienstes mit passender Modellkennung und passendem Port prüfen die gespeicherten Profile Hybrid und GPU. Eine vorgegebene Überschreitung des Grafiklimits um ein MiB sperrt weiterhin. Auch bei ausgeschalteter Verbindung ändert die Rückmeldung keine Freigabe. Die Probe startet keinen Windows-Prozess und misst keine Grafiklast. |
| [`OK MODELLHINWEISE`](../../native/Tal/GardenChecks.cs) | Das Gerätefenster zeigt vor der Bestätigung Internetbedarf und CPU-Profil. Die [Startprüfung](../../native/Tal/ModelSetup.cs) prüft die Plattformbedingung mit vorgegebenen Werten und akzeptiert für Dateihinweise nur die bekannten Paketnamen. |
| [`OK STARTENTWURF`](../../native/Tal/MindChecks.cs) | Ein ungespeicherter Port führt bei 120 % Schrift zum Prüfen oder Verwerfen. Eine simulierte späte Meldung des eigenen CPU-Dienstes bleibt nach Änderung und Rücknahme der Freigabe sowie bei einer neuen Hardwarewahl ohne Wirkung. Die Probe startet keinen Dienst und nutzt keine GPU. |
| [`OK STARTERKOPIE`](../../native/Tal/MindChecks.cs) | Der [Vergleich vor dem Start](../../native/Tal/ModelSetup.cs) akzeptiert eine Kopie des eingebetteten Skripts. Kürzung, angehängtes Byte und ein geändertes Bit bei gleicher Länge werden abgewiesen. Die Prüfung arbeitet ausschließlich im Speicher. Sie belegt weder das Öffnen und Sperren der Datei unter Windows noch eine Installation. |
| [`OK PROFILÜBERNAHME`](../../native/Tal/MindChecks.cs) | Nur ein passender, noch erwarteter Start durch das Spiel darf das Geräteprofil übernehmen. Auch das erneute Speichern von „Aus“ und der Wechsel von Hof 263 zu Hof 264 verwerfen den offenen Übernahmewunsch. Die gespeicherte Gerätewahl gilt weiter. Fachrechte bleiben unverändert. |
| [`OK KLEINSTES MODELL`](../../native/TalTests/DeviceBenchmarkTests.cs) | Für Gemma 4 E2B liefert die Prüfuhr bei 3.000 und 3.001 ms den Rat, die Last zu senken oder klassisch zu spielen. Bei 1.400 und 2.999 ms zeigt sie einen möglichen Vorteil der längeren Frist. Eine ungültige Auswahl begründet keine Friständerung. Das Spiel stellt nichts automatisch um. |
| [`OK PROFILHILFE`](../../native/Tal/MindDeskChecks.cs) | Beim Wechsel zwischen Qwen4 und Gemma 4 E2B zeigt [F1](../../native/Tal/GuideSheet.cs) in beiden Richtungen den ungespeicherten Entwurf an. Bis zum Speichern bleibt das bisherige Profil aktiv. Für gespeichertes E2B nennt F1 vor und nach sechs gültigen Antworten mit je 3.001 ms auf der Prüfuhr das kleinste Paket. Die Hilfe löst keine weitere Anfrage aus. |
| [`OK RATAUSFALL`](../../native/Tal/GardenChecks.cs) | Bei einer offenen Frage fällt die vorgezogene Folgeprüfung aus. Der Rat schließt, die verspätete Antwort bleibt wirkungslos. Am selben Standort gelingt die erneute Prüfung. Nach weiterem Ausfall lässt sich das trockene Beet von Hand genau einmal gießen. Ein zweiter Auftrag bleibt gesperrt. |

**Grenzen der Aussage.** Der [CPU-Starter](../../native/TalTests/Start-Modell.ps1) prüft bei bekanntem Gesamtspeicher für Gemma 4 12B die Schwelle von 12 GiB und für Qwen4 die Schwelle von 44 GiB. 16 beziehungsweise 48 GB sind Empfehlungen. Für E2B gibt es keine feste Untergrenze im Starter. Daraus folgen weder eine garantierte Speicherreserve noch eine Antwortzeit. Die Prüfuhr misst keine Inferenz.

**Wiederaufnahme.** Bei unterbrochener Übertragung die Teildatei behalten und den Abruf erneut bestätigen. Bei falscher Prüfsumme die bezeichnete Datei in `%LOCALAPPDATA%\Bloom-Prosper\Lokale-Modelle` vor dem nächsten bestätigten Download umbenennen. Den echten Abruf, Abbruch, Offline-Neustart und die Prozessverwaltung im entpackten Windows-x64-Paket gesondert prüfen. Ein echter Modelllauf braucht einen eigenen Nachweis.

## Platzbedarf der Modelldateien

Das [Linux-Protokoll](../Weitental2/Tests31/Sprachmodell-Linux.txt) und der [Windows-Starter](../../native/TalTests/Start-Modell.ps1) nennen für Gemma 4 E2B und Qwen4-35B-A3B dieselben Dateien und Prüfsummen. Ein GiB entspricht 1.073.741.824 Byte.

| CPU-Profil | Modell | Platz auf dem Datenträger |
| --- | --- | --- |
| Klein | Gemma 4 E2B | 3.184.496.736 Byte, rund 3 GiB |
| Gemma4 | Gemma 4 12B | Geschätzt 7 GiB laut Startskript. Die Linux-Messung mit 6.716.356.800 Byte betrifft eine andere Quantisierung. |
| Qwen4 | Qwen4-35B-A3B | Zusammen 35.184.587.040 Byte für zwei Dateien, rund 32,8 GiB |

Der Dienst, sein Archiv und das Entpacken brauchen zusätzlichen Platz. Die Werte beschreiben die Modelldateien. Für die Auswahl nach Arbeitsspeicher verwendet das Skript eigene Grenzen.

## Aktive 3D-Fassung

[Modulschnittstellen](../../native/TalTests/IntelligenceTests.cs), [Weltentscheidungen](../../native/TalTests/WorldMindTests.cs) und [Bedienwege](../../native/Tal/MindChecks.cs) prüfen. Bei Änderungen an Aufträgen und Verhandlungen auch Abbruch, veraltete Angebote, Laden während der Lieferung und doppelte Übergaben testen.

Für die [drei Gartenhilfen](../../native/TalTests/GardenAdviceTests.cs) prüft `Tal.Tests.dll --regen` die Modellanfragen über einen [lokalen HTTP-Prüfdienst](../../native/TalTests/GardenLoopback.cs). Der [Kernlauf](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests30/Natur/Kern.txt) deckt Trockenheit, Nässe, Sitzplatzwünsche, Tageswahl, Umleitung, doppelte Nachricht, Abbruch und unvollständige Ausgabe ab.

Die [entpackte EXE](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests30/Natur/Spiel.txt) verarbeitete im Test `--tal-bench --tal-reaktion` zehn synthetische Klicks. Während die Prüfantwort ausblieb, stellte das Spiel 130 Bilder dar. Nach dem Zeitlimit ließ sich die Dosis manuell ändern. Die Probe erfasst auch verspätete und ungültige Antworten. Sprachqualität und Rechenlast eines echten Modells erfasst diese Probe nicht. Bei absichtlich erschöpfter Speicherreserve wurde die lokale Anfrage abgewiesen. Die manuelle Bestätigung blieb erreichbar.

Die [Modellproben aus 0.2.0.28](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests28/Lokalmodell.txt) dokumentieren Ergebnisse unter Linux. Der [Windows-Starter](../../native/TalTests/Start-Modell.ps1) wählt ab 48 GB Arbeitsspeicher **Qwen4-35B-A3B**, ab 16 GB **Gemma 4 12B** und darunter **Gemma 4 E2B**, das mit `-Profil Klein` auch auf größeren Rechnern startet. Ist der Rechner für ein von Hand gewähltes Modell zu klein, hält er vor dem Download an. Diese Auswahl prüft `pwsh -NoProfile -File native/TalTests/Startprofil-Test.ps1` ohne Netz, Modelldateien und Dienst, auch in Windows PowerShell 5.1. Die Grenzen von 16 und 48 GB sind aus Modellgröße, Spiel und System geschätzt und nicht auf solchen Rechnern gemessen. Für Gemma 4 E2B lädt das Skript genau die Datei, die unter Linux gemessen wurde (gleiche SHA-256), für Gemma 4 12B eine andere Quantisierung. Der Start unter Windows mit echtem Download sowie GPU- und Mischbetrieb zusammen mit dem Spiel sind offen. Den CPU-Betrieb neben dem Spiel unter Linux beschreibt der Abschnitt [Acht Bereiche und echtes Sprachmodell](#acht-bereiche-und-echtes-sprachmodell). Bei fehlendem Modell, Zeitüberschreitung und ungültiger Auswahl die klassische Auswertung mitprüfen.

## Acht Bereiche und echtes Sprachmodell

Seit 1.0.0.0. Die [Entscheidungen der acht Bereiche](../../native/TalTests/WorldDecisionTests.cs) prüft `Tal.Tests.dll --mind` mit vorgegebenen Antworten: Kandidaten, Grenzen, Buchung, Laden, Rückfall und defekte Spielstände je Bereich. Im Spiel geht `--tal-check --tal-mind` durch [Einstellungen, Tagesplanung, Talgeschehen und Gespräche](../../native/Tal/MindDeskChecks.cs). Beide Gruppen gehören zum Standardlauf.

Wie stark die Tagesentscheidungen der Welt die Wirtschaft verschieben, misst die [Balance-Messung](../../native/TalTests/BalanceTrials.cs) `--balance 12 56` mit den Varianten Talgeschehen (Kernwahl) und Talgeschehen mit Gegenmodell (eine Attrappe wählt bei jeder Rückfrage gegen den Spieler). Ergebnis und Deutung stehen in [Spielregeln und Balance](../../GAME_BALANCE.md#seit-1100--wie-fühlt-sich-das-erste-jahr-an).

Der [Prüflauf mit echtem Modell](../../native/TalTests/RealModelTests.cs) braucht einen gestarteten `llama-server` und gehört deshalb nicht zum Standardlauf. Die Kennung hinter `--alias` muss der Kennung im Geräteprofil entsprechen.

Setze `MODELLDATEI` auf den Pfad zur vorhandenen GGUF-Datei. Starte den Dienst in einem eigenen Terminal.

```sh
llama-server --host 127.0.0.1 --port 8091 --alias gemma-4-12b-it --model "$MODELLDATEI" --ctx-size 4096 --parallel 1 --no-repack --poll 0 --n-gpu-layers 0 --no-webui --jinja --reasoning off --cache-ram 0
```

Sobald der Dienst bereit ist, in einem zweiten Terminal im Projektordner mit gesetztem `GODOT` ausführen.

```sh
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --real-model gemma-4-12b-it 8091 5
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-modell=8091:gemma-4-12b-it
```

- **Kern.** 14 Szenarien für die sieben neuen Aktionen, jedes zweimal. Die Antwort muss eine erlaubte Alternative sein. Sie wird gebucht, gespeichert und geladen. Danach folgen die Rückfälle bei abgeschaltetem Dienst, an der CPU- und RAM-Grenze, ohne Dienst am Port, am Zeitlimit und bei Abbruch, jeweils mit bytegleichem Spielstand. Drei Höfe fragen gleichzeitig denselben Dienst. Zum Schluss laufen mehrere autonome Tage mit Speichern und Laden an jedem Abend. Die letzte Zahl im Aufruf ist die Zahl dieser Tage.
- **Kurzlauf.** Ein viertes Argument `kurz` fährt jedes Szenario einmal und duldet Ausfälle am Zeitlimit. Er ist für Modelle gedacht, die auf dem Prüfrechner an der Grenze laufen.
- **Spiel.** Die [Spielprobe](../../native/Tal/MindLiveChecks.cs) speichert das Geräteprofil im Fenster, wartet neben dem laufenden Spiel auf zwei Tagesentscheide, holt fünf Vergleiche der Tagesplanung und eine Aussprache vom Modell und nimmt die Freigabe wieder zurück. Danach vergleicht sie Kasse, Lager, Protokoll und Spielstand. Sie rechnet mit der echten Lastprüfung des Spiels, der Kernlauf mit einem festen freien Lastwert.

**Ergebnis unter Linux** · Das [Protokoll](../Weitental2/Tests31/Sprachmodell-Linux.txt) stammt von einem Rechner mit vier Prozessorkernen und 16 GB Arbeitsspeicher ohne Grafikkarte, mit llama.cpp b13346.

| Modell | Gültige Antworten im Kern | Antwortzeit im Kern | Autonome Tage | Spielprobe |
|---|---|---|---|---|
| Gemma 4 E2B, 3,2 GB | 28 von 28 | Median 3,1 s, höchstens 3,6 s | 6 Tage, 15 Rückfragen, 4 geändert, kein Rückfall | 8 von 8 beantwortet, Median 3,8 s |
| Gemma 4 12B, 6,7 GB | 28 von 28 | Median 24,2 s, höchstens 35,5 s | 5 Tage, 12 Rückfragen, 2 geändert, kein Rückfall | 8 von 8 beantwortet, Median 35,7 s, mit `--cache-ram 0` |
| Qwen4-35B-A3B, 35,2 GB | 14 von 14 im Kurzlauf | Median 31,3 s, höchstens 50,3 s | 1 Tag, 3 Rückfragen, 1 geändert, kein Rückfall | jede Anfrage gesperrt, Arbeitsspeicher knapp |

- **Auswahl.** Kein Modell wählte außerhalb der erlaubten Alternativen. 18 der 70 Antworten wichen von der Kernregel ab. Für 50 Antworten nennt die Probe eine Erwartung, alle 50 waren plausibel.
- **Gleichzeitige Höfe.** Drei Höfe fragten denselben Dienst. Gemma 4 E2B beantwortete alle drei in 8,9 s, Qwen4-35B-A3B in 33,2 s. Bei Gemma 4 12B kamen zwei Antworten in 60 s an, die dritte Anfrage fiel am Zeitlimit auf den Vorschlag des Kerns zurück.
- **Zwischenspeicher des Dienstes.** In der Voreinstellung legt `llama-server` jede Anfrage in einen Zwischenspeicher von bis zu 8 GiB. Nach den 47 Anfragen des Kernlaufs belegte der Dienst mit Gemma 4 12B 10,3 GiB, bei einer Modelldatei von 6,3 GiB. Das Spiel fand 410 MiB frei, sperrte jede Anfrage mit **Arbeitsspeicher knapp** und entschied selbst. Mit `--cache-ram 0` blieb der Bedarf gleich, 4512 MiB blieben frei und die Spielprobe lief durch. Das [Startskript](../../native/TalTests/Start-Modell.ps1) setzt die Option.
- **Qwen4-35B-A3B auf 16 GB.** Die Modelldatei belegt den Arbeitsspeicher schon nach dem Laden. Die Lastprüfung des Spiels sperrt jede Anfrage, mit und ohne Zwischenspeicher. Der Kernlauf mit festem freiem Lastwert zeigt, dass das Modell selbst gültig antwortet.
- **Grenzen.** Gemessen ist nur Linux ohne Grafikkarte. Im Container zählt der Dateicache der Modelldatei als belegter Arbeitsspeicher. Ob Windows genauso zählt, ist ungeprüft. Gemma 4 12B lief mit der Datei UD-Q4_K_XL und nicht mit der im Startskript festgelegten Datei q4_0. Das Startskript wurde nicht mit einem echten Download ausgeführt. Die Antworten sind einzelne Auswahlen, die Sprachqualität längerer Texte ist nicht bewertet.

**Einzeilige Antwort** · *(Seit 1.1.0.0.)* Der Auftrag endet mit der Bitte, in einer Zeile ohne Leerzeichen zu antworten. Das JSON-Schema erlaubt Zeilenumbrüche und Einrückung. Gemma 4 E2B schrieb vorher jede Antwort über vier Zeilen, Gemma 4 12B die meisten, Qwen4-35B-A3B antwortete schon einzeilig. Das [zweite Protokoll](../Weitental2/Tests31/Modellantwort-Linux.txt) wiederholt den Kernlauf auf demselben Rechner mit derselben Einstellung des Dienstes.

| Modell | Gültig und einzeilig | Antwortzeit im Kern | Drei Höfe gleichzeitig | Autonome Tage |
|---|---|---|---|---|
| Gemma 4 E2B | 28 von 28 | Median 2,0 s statt 3,1 s | 3 Antworten in 5,6 s statt 8,9 s | 6 Tage, 15 Rückfragen, Median 1,9 s statt 3,1 s |
| Gemma 4 12B | 14 von 14 im Kurzlauf | Median 25,8 s, siehe unten | 3 Antworten in 48,7 s statt 2 in 60 s | 2 Tage, 6 Rückfragen, kein Rückfall, Median 19,2 s |

- **Vergleich am selben Auftrag.** Sieben aufgezeichnete Aufträge liefen direkt am Dienst mit `--cache-ram 0` einmal mit der bisherigen und einmal mit der neuen Schlussanweisung. Die Antwort sank bei Gemma 4 E2B von 26 auf 17 Token und von 3,3 auf 2,5 s, bei Gemma 4 12B von 26 auf 16 Token und von 27,9 auf 24,9 s. Bei Gemma 4 12B fiel die Erzeugung der Antwort von 9,5 auf 5,8 s, das Lesen des Auftrags mit rund 200 Token blieb bei 19 s. 13 von 14 Wahlen blieben gleich, die abweichende war bei der Verkaufstour frei wählbar.
- **Kernlauf von Gemma 4 12B.** Der Median ist nicht mit dem früheren Lauf vergleichbar. Damals las die zweite Runde jeden Auftrag aus dem Zwischenspeicher des Dienstes, der Kurzlauf hat keine zweite Runde.
- **Spielprobe neben dem laufenden Spiel.** Das [Messprotokoll zum Zwischenspeicher](../Weitental2/Tests31/Zwischenspeicher-Linux.txt) wiederholt die Spielprobe mit Gemma 4 12B zweimal, einmal mit `--cache-ram 0` und einmal mit 512 MiB. Beide Male beantwortete das Modell 8 von 8 Anfragen, im Median nach 30,5 und 25,5 s statt vorher 35,7 s. In beiden Läufen las der Dienst bei jeder Anfrage gleich viele Token, der Unterschied der Mediane ist Schwankung des Rechners.
- **Begrenzter Zwischenspeicher.** Ein Eintrag des Dienstes belegt mit Gemma 4 12B 137 bis 325 MiB, 512 MiB fassen also nur zwei bis drei Aufträge. In 34 Anfragen aus Spielprobe und Kurzlauf las der Dienst damit 6362 statt 6441 Token. Bei gleicher Tokenzahl schwankte die Lesezeit zwischen den beiden Läufen um bis zu 22 %. Das Startskript bleibt deshalb bei `--cache-ram 0`. Ein Speicher für alle Aktionen bräuchte mehrere GiB neben dem Spiel.
- **Grenzen.** Gemessen ohne Grafikkarte, dort überwiegt das Lesen des Auftrags. Mit Grafikkarte zählt die Antwortlänge stärker, das ist nicht gemessen. Zeiten aus verschiedenen Läufen weichen auf diesem Rechner um bis zu ein Fünftel voneinander ab.

**Kleines Profil** · *(Seit 1.1.0.0.)* `Start-Modell.ps1 -Profil Klein` startet Gemma 4 E2B, auf Rechnern unter 16 GB auch ohne Angabe. Das [Prüfprotokoll des kleinen Profils](../Weitental2/Tests31/Kleinmodell-Linux.txt) wählt das Modell im Gerätefenster unter **Gemma 4 E2B IT** und nutzt dieselbe Datei wie das Skript. Neben dem laufenden Spiel beantwortete es 8 von 8 Anfragen, im Median nach 2,8 s, die zwei Tagesentscheide in 5,6 s. Im Kern waren 28 von 28 Antworten gültig und einzeilig, im Median nach 2,1 s. Drei Höfe bekamen ihre Antworten in 5,8 s. Sechs autonome Tage mit 15 Rückfragen liefen ohne Rückfall, der Spielstand mit dem Entscheidungsprotokoll wurde jeden Abend gespeichert und geladen.

Vor jedem Dienststart den Dateicache älterer Modelldateien leeren, sonst zählt er als belegter Arbeitsspeicher. Den Standardlauf mit vorgegebenen Antworten nach jeder Änderung wiederholen, den Lauf mit echtem Modell nach Eingriffen in Aufträge, Alternativen oder Lastprüfung.

## Wie reagiert der Pflanzenrat auf eine gesperrte Anfrage?

[Spielcode f4f43d57](https://github.com/themakina/Bloom-Prosper/commit/f4f43d570c7118b012b010d375260fa856e08b4984d81b3a3cf7cf6aba80cb7e) · [Linux-Protokoll](../Weitental2/Tests31/Modellfreigabe-Linux.txt) · Godot 4.8, OpenGL über Mesa llvmpipe, 640 × 360, niedrige Grafikstufe. Bei 0 MiB freiem Speicher zeigt der Pflanzenrat die Reserve von 512 MiB und startet keine Anfrage. Manuelles Gießen bleibt möglich. Die nächste Anfrage darf erst starten, wenn die Schaltfläche wieder freigegeben ist. Der Test lässt der Anzeige dafür höchstens ein zusätzliches Bild.

Die Probe spielt zehn Klicks mit einem kontrollierten Dienst durch. Nach einer ungültigen oder verspäteten Antwort entsteht kein Auftrag. Eine gültige Wahl markiert nur einen Vorschlag. Bei ausbleibender Antwort zeichnet das Spiel fünf Bilder während der Zeitgrenze. Danach lässt sich die Wassermenge manuell ändern und das Fenster ohne Buchung schließen. Die beobachteten Bildzeiten gelten ausschließlich für diese Softwaregrafik. Ein echtes Modell wurde dabei nicht geladen.

### Was passiert nach dem Widerruf einer Gartenberatung?

Eine tatsächliche Änderung unter **Esc → Bloom Intelligence → Bereiche** entwertet ausstehende Modellfreigaben des Hofs. Die Gartenberatung entfernt wartende Fragen vor dem Versand und signalisiert einer laufenden Anfrage den Abbruch. Bereits versandte Daten kann sie nicht zurückholen. Ein externer Dienst kann noch weiterarbeiten. Das Zurückschalten zur vorigen Einstellung erteilt den alten Fragen keine neue Freigabe. Die Geräteprobe ohne Hofdaten bleibt unabhängig.

**BP-082.03** · Im [Lauf mit Prüfdienst](../Weitental2/Tests31/Gartenschirm-Linux.txt) lässt unverändertes Speichern beide Fragen bestehen. Nach Aus und Rückkehr zur Analyse meldet **OK GARTENWIDERRUF** zwei Abbrüche bei einer Übermittlung. Erst eine neue Beratung erreicht den Dienst erneut. Die Antwort bucht nichts. Modelllaufzeit, Tages- und Wochenbudgets sowie die sechste Stufe Empfehlung bleiben gesondert zu prüfen.

### Was geschieht nach Widerruf der Marktberatung mit einer bestätigten Lieferung?

**BP-082.03** · Die Freigabe für eine Modellfrage und der bereits von Hand bestätigte Verkauf sind getrennt. Beim Widerruf bleiben die zugesagten Äpfel reserviert. Die Rückkehr zur vorherigen Einstellung erteilt den alten Fragen keine neue Freigabe. Die [vier Fälle nach dem Laden](../Weitental2/TESTING.md#marktberatung-widerrufen-und-lieferzusage-prüfen) prüfen die Übergabe mit und ohne Abbruch und Preisänderung. Der gesteuerte Prüfdienst erhält jeweils eine Anfrage. Die wartende zweite Frage wird vor dem Versand entfernt.

## Tagesentscheidung nach einem Ausfall

Unter paralleler Last erreichte eine Rückfrage das Zeitlimit. Nach dem Laden kam dieselbe Tagesfrage erneut. Der [Folgetest](../Weitental2/Tests31/Sortiment-Linux.txt) stellt Zeitlimit, Dienstausfall und ungültige Auswahl für Nachfrage und Nachbarplan nach. Ein gültiger Tagesauftrag schließt die schon gebuchte Kernentscheidung mit der vorhandenen Markierung ab. Ein anderer Hof, die Vorschau oder eine überholte Anfrage dürfen das nicht. Die Steuerung von Ausflügen bleibt davon getrennt.

## Gerätefreigabe und Tagesnachfrage

[Spielcode 953b1e8a8235](https://github.com/themakina/Bloom-Prosper/commit/953b1e8a8235c9f64e15eb7a9bc3297941f58478fc6d17c10db69184dad28c9c) · [Linux-Protokoll](../Weitental2/Tests31/Freigabe-1.4b-Linux.txt) · BP-080.03, BP-081.01, BP-084.01, BP-132.02 und BP-133.01

- **OK GERÄTEWIDERRUF** · Beim bloßen Bearbeiten bleibt die Tagesanfrage offen. Erst das Speichern der ausgeschalteten Verbindung beendet sie. Nach erneuter Freigabe bleiben die Entscheidung des Kerns und das Protokoll trotz verspäteter Antwort unverändert.
- **OK NACHFRAGEWECHSEL** · Der Wechsel zur klassischen Vorschau lässt die gespeicherte Tageswahl bestehen. Neue Gebote erhalten den Nachfrageaufschlag nur bei „Täglich automatisch“ mit Auftragsrecht. Ein bestätigter Verkauf behält seinen Preis.
- **OK GRAFIKBUDGET** · Bei gleichem CPU- und Arbeitsspeicherzustand verringert eine hohe Grafiklast das Budget nur für GPU und Hybrid. Das ist ein Test der Grenzwerte.
- **OK PROFILPROBE** · Während der Geräteprüfung mit F6 und Tab „Test abbrechen“ markieren. Nach den sechs Antworten darf Eingabe keine weitere Prüfung starten.

Die Proben verwenden vorgegebene Antworten und kontrollierte Lastangaben. Sie belegen weder echte Modelllaufzeiten noch die Antwortqualität auf einem bestimmten Gerät. Die Zuordnung von `economy.demand` und der technischen Anbindungen in [KI.psv](../Hofgarten/KI.psv) bleibt erhalten.

### Zusätzlicher Lauf mit Gemma 4 E2B

Auf demselben Spielcode unter Linux mit CPU und lokalem Dienst auf Port 8091 liefen die Aufrufe getrennt von den vorgegebenen Antworten. Parallel liefen weitere Projektprüfungen. Diese Messung beschreibt diesen Prüfcomputer.

- **Kern** · Mit `--real-model gemma-4-e2b-it 8091 1` waren bei 14 Szenarien in zwei Durchgängen alle 28 Antworten zulässig. Keine Zeitüberschreitung der jeweiligen Kernprobe. Acht Entscheidungen wichen von der Spielregel ab. Alle 16 ausdrücklich bewerteten Präferenzen waren plausibel. Median 2,4 s, Maximum 17,2 s. Der separate Spieltag hatte drei Rückfragen, eine abweichende Entscheidung und keinen Rückfall.
- **Spiel** · Mit `--tal-check --tal-modell=8091:gemma-4-e2b-it --tal-geraeteprobe` kamen acht Antworten aus den Spielfenstern an. Alle entsprachen der Kernwahl. Der Vergleich von Kasse, Lager, Protokoll und gespeichertem Hof war erfolgreich. Vergleiche und Gespräch erreichten 3,2 s im Median, höchstens 4,0 s.
- **Gerätetest** · Keine der sechs festen Anfragen traf innerhalb von 1,4 s ein. Alle sechs lagen unter 3 s, die längste bei 2.028 ms. Die längere Frist bleibt eine Option zum erneuten Testen auf dem eigenen Gerät. Die Probe ändert die Einstellung des Spielers nicht.
- **Reaktionsprobe** · Bei zehn vorgegebenen Klicks unter Linux mit Software-OpenGL, 640 × 360 und Darstellungsstufe 0 betrug der Median bis zur Rückkehr 0,92 ms und bis zum gezeichneten Bild 229,85 ms. Die Grafik meldete fehlende VSync-Unterstützung und übersetzte einen Shader erneut. Dies ist keine Bildzeitmessung der Windows-Grafikkarte.

## Benchmark im Gerätefenster

**In Entwicklung** · In **Esc → Bloom Intelligence → Lokales Modell** den laufenden lokalen Dienst einstellen, Anfragen erlauben, **Geräteprofil speichern** und unter **Leistung und Test** den **Benchmark starten**. Die Option **Test abbrechen** beendet die Probe. Während der Messung bricht ein Wechsel zu **Verbindung** die Probe ab. Ein abgeschlossenes Ergebnis bleibt beim Wechsel zu **Verbindung** und zurück mit unverändertem Profil erhalten. **Einrichtung**, ein Profilwechsel oder das Schließen der Modellansicht verwerfen das Ergebnis. Weder Modell noch Spielregeln werden automatisch gewechselt.

Zweimal laufen Pflanzenrat, Sitzplatz und Morgenrunde mit festen Beispielen. Das Spiel überträgt keine Daten aus dem geöffneten Hof. Es prüft die Last vor jeder Anfrage und verwendet die gemeinsame Warteschlange ohne den Antwortspeicher des Spiels. Ein serverseitiger Zwischenspeicher ist möglich. Gemessen wird bis zum Abholen im Spielbild. Für sechs gültige Antworten unter der jeweiligen Grenze von 1.400 oder 3.000 ms empfiehlt das Spiel das getestete Profil. Sonst zeigt es eine Alternative oder den konkreten Sperrgrund. Ungültige Antworten werden getrennt gezählt. Pro Versuch gelten höchstens sechs Sekunden, bei kleinerem Profilwert dessen Frist. Die Messung im Menü ersetzt weder den Vergleich aller installierten Modelle noch einen Dauertest bei laufender Simulation.

Der Test mit `--geraeteprobe` prüft 1.399, 1.400 und 1.401 ms. Für die echte Fensterprobe zusätzlich zu `--tal-check --tal-modell=8091:gemma-4-e2b-it` den Schalter `--tal-geraeteprobe` angeben. Die [Ergebnisse](../Weitental2/Tests31/Geraeteprofil-Linux.txt) trennen den kontrollierten Test von der CPU-Messung mit dem unten beschriebenen Server unter Linux. Werte unter paralleler Testlast sind keine Prognose für einen anderen Rechner.

Im [Test mit kontrolliertem Dienst](../Weitental2/Tests31/Hofbedarf-Linux.txt) endet die erste Anfrage bei einem Dienstlimit von einer Sekunde. Bei 60 Sekunden im Profil bleiben für den Prüfauftrag sechs Sekunden einschließlich Wartezeit. Nach drei gültigen verspäteten Antworten und einer Zeitüberschreitung zeigt F1 den Abbruchgrund. Die Teilreihe liefert keine Empfehlung. F1 startet keine weitere Anfrage.

### Wie wird der Median gemessen?

Bei einer geraden Anzahl zählt der Mittelwert der beiden mittleren sortierten Werte, sonst der mittlere Messwert. Erst die Anzeige rundet. **OK MESSMEDIAN** prüft ohne Modell die Reihen 1/4, 1/4/10 und 1/2/3/8/9/10 mit 2,5 s, 4,0 s und 5,5 s. Bei 420 und 421 Spielminuten ergibt sich 420,5.

Für den Vergleich alter Messprotokolle gilt eine Einschränkung. Bei **OK ECHTMODELL 3D** mit fünf Vergleichen und einem Gespräch stand der vierte Wert der sortierten Sechserreihe für den Median. Die beiden gemeinsam gemessenen Tagesentscheide zählen separat. Auch ältere Ausgaben von **OK EINGABE**, Zeitprobe des Grundspiels und Balance wählten bei gerader Anzahl den oberen mittleren Wert. Ohne Einzelwerte lässt sich der Median nicht nachrechnen. Die Rangwerte p50, p95 und p99 bleiben unverändert.

### Vergleich mit laufender Vorschau

[Spielcode a7476e1a](https://github.com/themakina/Bloom-Prosper/commit/a7476e1a87478987e935c8e19fb05dc1cd3c28a7cbe36c0f07bce50f84d3a59c) · Linux, CPU, Gemma 4 E2B im unten beschriebenen kleinen Profil auf Port 8091. Parallel lief die Chromium-Probe mit Softwaregrafik. Beim Gerätebenchmark blieb keine der sechs Antworten unter der Frist von 1,4 Sekunden. Die Empfehlung war daher die klassische Auswahl oder ein kleineres Modell. Die acht regulären Anfragen im Spiel hatten eigene Fristen. Die Tagesnachfrage fiel einmal auf die klassische Entscheidung zurück. Im getrennten Kernlauf mit längeren Fristen waren alle 28 Antworten formal gültig und die vier fachlichen Referenzentscheidungen korrekt. Die übrigen Antworten haben keinen allgemeinen Richtigkeitsnachweis. Die Ergebnisse sind keine Messung auf einem Windows-Laptop.

Ausgaben von `--tal-modell=8091:gemma-4-e2b-it --tal-geraeteprobe` zusammen mit `--tal-check` und dem separaten Kernlauf `--real-model gemma-4-e2b-it 8091 1` ohne Eingaben und Antworttexte.

```text
OK GERÄTEFENSTER · 0 von 6 rechtzeitig · max. 3496 ms · Kleineres Modell oder klassische Auswahl empfohlen
OK ECHTMODELL 3D · gemma-4-e2b-it · Port 8091 · Geräteprofil im Fenster gespeichert und zurückgenommen · Jetzt möglich · 8028 MiB Arbeitsspeicher frei · Spiel nutzt 0 % des Prozessors · 8 Anfragen aus den Spielfenstern, 7 vom Modell beantwortet, 0 anders als die Kernregel, 1 Rückfall (Tagesentscheid: Tagesnachfrage) · zwei Tagesentscheide in 114.5 s neben dem laufenden Spiel · Vergleiche und Gespräch Median 3.7 s, Maximum 4.6 s · Beetprognose water, Verkaufstour 46,66 € nach Laden, Aussprache prove · Kasse, Lager, Protokoll und Spielstand stimmen
ECHTMODELL REFERENZEN · Volllauf · 4 von 4 fachlich richtig · 0 wegen Zeitlimit offen · 0 Zeitlimits insgesamt
OK ECHTMODELL MATRIX · gemma-4-e2b-it · 14 Szenarien je zweimal im Volllauf · 28 von 28 Antworten gültig, 0 Zeitlimit, 28 von 28 einzeilig, höchstens 37 Zeichen · 8 weichen von der Kernregel ab · 16 von 16 Präferenzen plausibel, 0 abweichend · 14 von 14 bei kleinstem Budget gleich · Median 2.4 s, Maximum 8.8 s · Kontext höchstens 414 Byte, im kleinsten Budget 414 Byte · jede Wahl geprüft, gebucht und geladen
OK ECHTMODELL RÜCKFALL · gemma-4-e2b-it · abgeschaltet, CPU- und RAM-Grenze, kein Dienst am Port, Zeitlimit 1 s, Abbruch nach 0,3 s · Kernvorschlag bleibt, Spielstand bytegleich · danach 3 Höfe gleichzeitig, 3 Antworten in 4.5 s, nie mehr als ein Aufruf
OK ECHTMODELL TAGESLAUF · gemma-4-e2b-it · 1 Tage · 3 Rückfragen, 2 bestätigt, 1 geändert, 0 Rückfall · Lieferungen der Nachbarbetriebe 0 · Verkäufe zur Tagesnachfrage 1 für 27,00 € · jeden Abend gespeichert und geladen · 13 s Modellzeit, Median 3.5 s
```

### Nachprüfung des Hofrats und der Geräteempfehlung

Auf [18b15020](https://github.com/themakina/Bloom-Prosper/commit/18b15020cef48321b0640a9fe1d92af480cf7b48107e5719c4b31d14eccb64cc) am 19.12.2026 unter Linux mit CPU und lokalem Gemma 4 E2B am Loopback-Port 8091. Das Modell lief bereits. Gleiche Aufrufe wie bei der Geräteprobe mit einem simulierten Tag.

- 14 Szenarien je zweimal im Kern ergaben 28 gültige Antworten, acht Abweichungen von der Kernwahl. Alle 16 bewerteten Präferenzen waren plausibel. Median 1,4 s, Maximum 1,7 s. Keine Zeitüberschreitung mit den Fristen dieses Vergleichs.
- Acht von acht Anfragen aus den Spielfenstern beantwortet, alle wie die Kernregel. Kein Rückfall. Vergleiche und Gespräch im Median 1,6 s, maximal 1,9 s. Verkaufstour nach Laden 46,66 €. Kasse, Lager und Protokoll geprüft.
- Die eigene Geräteprobe für zeitkritische Aktionen erreichte bei keiner von sechs Antworten die Frist von 1.400 ms. Maximum 3.508 ms. Empfehlung für diese Konfiguration bleibt ein kleineres Modell oder die klassische Wahl. Keine Windows-, GPU- oder Kaltstartmessung. Das Ergebnis belegt keinen spielerischen Vorteil gegenüber der Kernregel.

### Was sagt ein erfolgreicher Benchmark?

**In Entwicklung.** Unter **Esc → Bloom Intelligence → Lokales Modell** prüft der Benchmark sechs feste Fragen ohne Hofdaten. Bei sechs rechtzeitigen, zulässigen Antworten war der Dienst für diese Probe schnell genug. Eine Anfrage aus dem Spiel kann bei anderer Last oder Wartezeit trotzdem die Frist verfehlen. Prüfe selbst, ob der Vorschlag fachlich passt. Die Probe ändert weder das Geräteprofil noch die Freigabe einzelner Bereiche.

**F1** erklärt im Gerätefenster die Hardwareauswahl und nennt die gespeicherten Grenzen. CPU, GPU oder Hybrid müssen zum gestarteten Dienst passen. Die Wahl im Spiel legt fest, welche Lastgrenzen es prüft. Das Dienstlimit schließt die Warteschlange ein. Für Pflanzenrat, Sitzplatz und Morgenrunde gilt zusätzlich die gespeicherte Gartenfrist von 1,4 oder 3 Sekunden. Die frühere Grenze entscheidet. Du kannst sofort selbst wählen. Läuft der Test zu langsam, probiere ein kleineres Modell.

Über **Zum Geräteprofil** kehrst du ohne neue Anfrage zur Auswahl zurück. Beim Wechsel von Hardware, Modell oder Wartezeit verschwindet das frühere Ergebnis. Auch wenn du zum alten Profil zurückkehrst, startet die nächste Messung erst auf Wunsch.

### Wann lohnt es sich, die längere Wartezeit zu testen?

**In Entwicklung.** Bei **1,4 s** zeigt der Benchmark zuerst, wie viele Antworten vor deiner gespeicherten Grenze ankamen. Waren alle sechs Antworten zulässig und lagen mehr davon unter **3 s**, nennt er diese Zahl zusätzlich. Die zweite Zahl stammt aus denselben sechs Aufrufen. Die Empfehlung setzt ein Dienstlimit von mindestens 3 Sekunden voraus.

Zum Vergleichen wähle **Gartenhilfe · 3 s**, klicke auf **Geräteprofil speichern** und anschließend unter **Leistung und Test** auf **Benchmark starten**. Erst damit beginnt ein neuer Lauf. Eine Empfehlung allein ändert keine Einstellung. Die längere Wartezeit gilt nur für Pflanzenrat, Sitzplatz und Morgenrunde. Auch während einer Anfrage kannst du selbst entscheiden.

Fällt der Dienst aus, prüfe Start und Port. Bei einem Zeitlimit des Dienstes oder einer ungültigen Auswahl empfiehlt das Spiel keine längere Gartenfrist. Speicher- und Lastgrenzen bleiben wirksam. Wenn keine weitere gültige Antwort vor drei Sekunden ankam, kannst du ein kleineres Modell ausprobieren oder klassisch spielen.

**Kontrollierte Gegenprobe ohne Sprachmodell.** Mit [02808382](https://github.com/themakina/Bloom-Prosper/commit/028083820093b058b9b6cddf7c1ca6bc285d2fd9fa2744b51dbabbbf1d8c5e4e) wurden die neue Erklärung, die Rückkehr zur Auswahl sowie Hardware-, Modell- und Fristwechsel im Gerätefenster geprüft. Auf [c1d5f68b](https://github.com/themakina/Bloom-Prosper/commit/c1d5f68b06db9b3effb978f837f4256fd3c4b73b80280a63278e7c616bc80509) gab eine Prüfuhr im Fenster je Antwort 2000 ms vor. Alle sechs Antworten lagen außerhalb der gespeicherten Standardfrist. Der Hinweis auf die drei Sekunden löste keine siebte Anfrage aus. Entwurf, gespeicherte Frist und Hof blieben unverändert. Erst nach Wahl, Speichern und neuem Test zählten alle sechs Antworten als rechtzeitig. Die Kernprobe prüfte zusätzlich 1400, 2999 und 3000 ms. Für die ersten beiden Zeiten lohnte sich der Vergleich. Genau 3000 ms sind zu spät. Diese vorgegebenen Werte bleiben von der Messreihe mit echter Inferenz getrennt.

**Bedienprobe bei 1280 × 720.** Ein erster Grafiklauf bestand den Geräteteil, scheiterte später vor dem Hofwechsel. Die genaue Ursache blieb offen. Die [angepasste Prüfung](https://github.com/themakina/Bloom-Prosper/commit/ed4eaf25382222584eed309abd788ea43da545206acd3acdb4bdd315ed6b3d4d) wartet auf den tatsächlichen Versand an den Prüfdienst, ohne vorher ein Grafikbild zu erzwingen. Die Fristen im Spiel bleiben gleich. Die vollständige Prüfung bestand anschließend ohne Bildausgabe sowie unter Linux mit Xvfb und Mesa llvmpipe. Der Hinweis zum Fristvergleich war vollständig sichtbar. Der Hofwechsel brach die bereits verschickte Anfrage genau einmal ab. Eine verspätete Wahl und eine zusätzliche Zeitüberschreitung blieben aus.

### Wie liest man eine Gartenanfrage?

**In Entwicklung.** Die isolierte Fensterprobe mit `--tal-gartenmodell` schreibt für jede der drei Aktionen genau eine Zeile `GARTENMODELL`. Sie nutzt lokale Prüfhöfe und technische Kennungen. Weder Eingaben, Kontext und Modelltext noch eigene Spielstände gehen in die Messung ein. Im normalen Spiel läuft diese Protokollierung nicht.

- **Versand ja** bedeutet, dass die Warteschlange den Auftrag an `ILocalInference.Complete` übergeben hat. Das zählt den Aufruf des lokalen Clients, auch wenn der Dienst nicht erreichbar ist. Eine Empfangsbestätigung des Servers lässt sich daraus nicht ableiten.
- **Wartezeit** reicht von der Einreihung bis zur Übergabe. Sie umfasst auch das Warten auf die Freigabe durch den vorigen Aufruf. Endet die Frage vorher, erscheint die bis dahin beobachtete Wartezeit mit **Versand nein**. Sperren und Treffer im Antwortspeicher belegen keinen Warteplatz.
- **Dienstzeit** reicht von der Übergabe bis zur beobachteten Rückgabe oder zum gemeldeten Fehler des Anbieters. Sie umfasst beim lokalen HTTP-Client den Aufbau der Anfrage und das Lesen der Antwort. Bei Abbruch oder Zeitablauf ohne beobachtetes Ende bleibt sie offen. Ein Strich bezeichnet einen fehlenden Messpunkt. Auch ein sehr schneller Aufruf mit gerundet null Millisekunden ist ein Messwert.
- **Abholung** bleibt die Zeit vom Start der Fensteranfrage vor der Lastprüfung bis zum Abholen in der Oberfläche. Sie kann die Auswertung im Kern und das Warten auf das nächste Spielbild einschließen. Die erneute Prüfung im Fenster und das Zeichnen folgen nach dem Ablesen. Ein Zeitlimit zählt einmal. Verspätete Ergebnisse lösen keinen neuen Abschluss aus.
- **Kernwahl gleich/abweichend** vergleicht den geprüften Vorschlag mit der klassischen Vorauswahl. Ohne geprüften Vorschlag bleibt der Vergleich offen. Vorschau, eigene Übernahme und Ausführung sind getrennt zu bewerten. Die Fensterprobe bestätigt keinen Auftrag.

Die [Kernprobe](../../native/TalTests/ReasoningTests.cs) mit `--mind` hält einen Anbieter nach dem Widerruf weiter belegt. Für die Folgeanfrage läuft die Dienstfrist noch vor der Übergabe ab. Erst die dritte Anfrage erreicht den Anbieter erneut. Die [Bedienprobe](../../native/Tal/MindDeskChecks.cs) mit `--tal-check --tal-mind` prüft eine Arbeitsspeichersperre, einen tatsächlich aufgerufenen Prüfanbieter, einen Treffer ohne neuen Aufruf und einen Widerruf durch Laden im Pflanzenfenster.

**Kontrollierte Gegenprobe ohne Sprachmodell am 19.12.2026** auf [7b7c1364](https://github.com/themakina/Bloom-Prosper/commit/7b7c13646cfbfa8f3ffe044a2516d3d7cb27623c7c45ff32f66070d6e491cfc1). Nach sechs festen Geräteaufträgen je Profil erhielt der temporäre lokale HTTP-Prüfdienst genau einen Auftrag pro Gartenfenster. Er lieferte eine unzulässige Pflanzenoption, einen erlaubten abweichenden Sitzentwurf und eine um zwei Sekunden verzögerte Morgenempfehlung. Jede Zeile benennt einen Versand. Pro Messpunkt gibt es höchstens einen Wert. Daraus lässt sich keine Verteilung ableiten.

| Aktion | Frist | Wartezeit in ms | Dienstzeit in ms | Abholung in ms | Ausgang |
| --- | --- | --- | --- | --- | --- |
| `botany.bed` | 1,4 s | 0,330 | 4,622 | 28 | ungültig |
| `creative.seat` | 1,4 s | 0,081 | 2,536 | 44 | abweichender Vorschlag |
| `priority.morning` | 1,4 s | 5,459 | – | 1400 | Zeitlimit |
| `botany.bed` | 3 s | 0,312 | 5,838 | 56 | ungültig |
| `creative.seat` | 3 s | 0,092 | 6,118 | 64 | abweichender Vorschlag |
| `priority.morning` | 3 s | 0,090 | 2002,585 | 2032 | Vorschlag wie Kernwahl |

Die Ergebnisse prüfen die Messpunkte und die Auswahlgrenzen. Für die früheren Läufe mit echtem Modell bleiben die damals nicht gemessenen Teilzeiten offen. Die Abholung verwendet die bestehende Fristuhr in ganzen Millisekunden. Warteschlange und Dienst verwenden eine eigene monotone Stoppuhr.

**Echte Inferenz am 19.12.2026 auf [7b7c1364](https://github.com/themakina/Bloom-Prosper/commit/7b7c13646cfbfa8f3ffe044a2516d3d7cb27623c7c45ff32f66070d6e491cfc1).** Der bereits laufende CPU-Dienst mit Gemma 4 E2B IT UD-Q4_K_XL bearbeitete die Prüfaufträge von sechs frischen Godot-Prozessen ohne Bildausgabe. Vor dem Start um 19:50:36 MEZ beanspruchten die übrigen Prozesse in 24 Fünfsekundenabschnitten durchschnittlich 0,059 und höchstens 0,235 von vier verfügbaren Kernen. Der Spielprozess lief je Durchgang in einem eigenen Prüfverzeichnis.

**Erste zwei Paare in der Reihenfolge kurz/lang und lang/kurz.** Unter 1,4 Sekunden kamen 0 von 6 gültigen Vorschlägen rechtzeitig an, unter 3 Sekunden 6 von 6. Alle sechs entsprachen der Kernwahl. Die Tabelle nennt je Zeitspalte die Zahl der Messwerte und den Median in Millisekunden. Für ein belastbares 95. Perzentil ist die Stichprobe zu klein.

| Aktion | Frist | Versand | Wartezeit | Dienstzeit | Abholung | Abschlüsse |
| --- | --- | --- | --- | --- | --- | --- |
| `botany.bed` | 1,4 s | 2 von 2 | 2 / 3,1075 | 0 / – | 2 / 1416 | 2 TimedOut |
| `creative.seat` | 1,4 s | 2 von 2 | 2 / 0,153 | 0 / – | 2 / 1420 | 2 TimedOut |
| `priority.morning` | 1,4 s | 2 von 2 | 2 / 0,3075 | 0 / – | 2 / 1420 | 2 TimedOut |
| `botany.bed` | 3 s | 2 von 2 | 2 / 2,3835 | 2 / 2509,111 | 2 / 2530 | 2 Local |
| `creative.seat` | 3 s | 2 von 2 | 2 / 0,155 | 2 / 2330,144 | 2 / 2362 | 2 Local |
| `priority.morning` | 3 s | 2 von 2 | 2 / 0,7495 | 2 / 2136,6 | 2 / 2146 | 2 Local |

**Drittes Paar mit unterschiedlicher Last.** Beim Standardlauf bis 19:51:57 MEZ endeten alle drei Aufrufe am Zeitlimit. Im anschließenden langen Lauf von 19:51:57 bis 19:52:14 MEZ startete gegen 19:52:00,6 ein anderer Build. Weitere Builds und ab etwa 19:52:05,2 eine Logikprüfung liefen parallel. Die drei Serveraufträge begannen laut zeitlich abgeglichenem Serverprotokoll ungefähr um 19:52:02,7, 19:52:07,2 und 19:52:10,8. Die Fenster meldeten nach 3012, 3008 und 3020 ms jeweils das Zeitlimit. Die Überschneidung ist belegt. Welchen Anteil die parallele Arbeit an den Zeitüberschreitungen hatte, lässt sich daraus nicht bestimmen.

**Bilanz aller drei Paare.** 18 mögliche Anfragen, 18 Versände, 0 Sperren, 0 Treffer im Antwortspeicher, 0 vor Versand beendete Wartevorgänge. Beim Standard 0 von 9 rechtzeitig, mit 3 Sekunden 6 von 9. Genau ein Abschluss je Anfrage, insgesamt 6 geprüfte Vorschläge, 12 Zeitlimits, keine ungültige oder veraltete Auswahl, kein Dienstfehler und kein bewusster Abbruch. Die drei Fenster blieben manuell bedienbar und bestätigten keine Buchung. Die feste Geräteprobe vor dem ersten Paar erreichte getrennt 0 von 6 und 6 von 6. Aus dem früheren Lauf auf `24ed7f63` mit 9 von 9 rechtzeitigen Vorschlägen unter drei Sekunden folgt keine Garantie.

Über die sechs Prozesslaufzeiten einschließlich Spielstart lagen die Mittelwerte des Spiels zwischen 0,409 und 0,689 CPU-Kernen, die des Dienstes zwischen 2,024 und 2,865 Kernen. Beim Spiel betrug der höchste gemeldete residente Speicher 723 024 KiB. Beim Dienst lag die größte Stichprobe im Abstand von etwa 250 ms bei 1 839 028 KiB. Kaltstart des Modells, Grafiklast, Windows, GPU und Hybridbetrieb bleiben offen.

### Bleibt das Preisgespräch beim Prüfdienst?

**In Entwicklung.** In [550fbd10](https://github.com/themakina/Bloom-Prosper/commit/550fbd101322de1bb254e0d2554624149b65cc7292ed274cf7e5ef333404b396) übergeben Preisgespräch, Tagesplanung, Gartenberatung, Aussprache und Tagesrückfrage ihre Aufträge über [AskForWindow](../../native/Tal/IntelligenceWindow.cs) an den Spielkern. Zuvor wiederholten fünf Fenster die Auswahl von Gerät, Lastprüfung und Dienst. Das Preisgespräch überging dabei eine ausdrücklich eingerichtete Testlast und den zugehörigen Prüfdienst. Die eigenen Freigaben, Fristen, Abbruchsignale und Bestätigungen der Fenster bleiben erhalten.

Die [Gesprächsprobe](../../native/Tal/MindChecks.cs) mit `--tal-check --tal-mind` öffnet dasselbe Angebot bei 0 MiB und danach bei 4096 MiB simuliertem freiem Arbeitsspeicher. Ein abgeschirmter lokaler HTTP-Empfänger zählte vor der Korrektur bei der Sperre einen unerwarteten Aufruf. Nach der Korrektur zählte er während der gesamten Probe keinen. Erst mit freiem Speicher erhielt der eingerichtete Prüfdienst genau einen Auftrag. Nach der Rückkehr zur Angebotsliste war der Hof bytegleich. Zwei weitere Durchläufe mit unverändertem Prüfprofil bestätigten den Befund. Diese Gegenprobe verwendete kein Sprachmodell.

### Wie viel Zeit hat die Gartenhilfe?

**In Entwicklung.** Unter **Esc → Bloom Intelligence → Lokales Modell** kannst du für die Gartenhilfe **1,4 s (Standard)** oder **3 s** wählen. Klicke anschließend auf **Geräteprofil speichern**. Die gespeicherte Wartezeit steht unter dem Auswahlfeld. Ältere Geräteprofile bleiben bei 1,4 Sekunden. Für die Rückkehr zum Standard wähle wieder **1,4 s** und speichere. Die Wahl gehört nur zu diesem Gerät.

Die Einstellung gilt für den Pflanzenrat, die Sitzplatzsuche und die Empfehlung für Schritt 1 der Morgenrunde. Das **Dienstlimit** begrenzt den einzelnen Modellaufruf einschließlich der Wartezeit. Ist es kürzer als die Wartezeit der Gartenhilfe, kann der Aufruf schon vorher enden. Du kannst weiterhin sofort selbst wählen. Ein Themenwechsel, das Schließen oder Laden verwirft die offene Beratung. Die Modellfreigabe, die Lastgrenzen und die Bestätigung von Aufträgen bleiben davon unabhängig.

Unter **Lokales Modell → Verbindung** stehen Modellkennung und Port. Im Reiter **Leistung und Test** prüft **Benchmark starten** sechs feste Beispiele ohne Daten des aktuellen Hofs. Der Bericht nennt die geprüfte Zeitgrenze. Nur eine zulässige, vor der Grenze abgeholte Antwort zählt als rechtzeitig. Beim Wechsel der Wartezeit verschwindet das bisherige Ergebnis. Die neue Messung beginnt erst auf Wunsch nach dem Speichern. Der Benchmark ändert keine Einstellung.

Die [Kernprobe](../../native/TalTests/DeviceBenchmarkTests.cs) mit `--geraeteprobe` prüft das Altprofil, die gespeicherte Wahl, die Grenzen bei 1.399/1.400/1.401 sowie 2.999/3.000/3.001 ms und ein kürzeres Dienstlimit. Die [Bedienprobe](../../native/Tal/MindDeskChecks.cs) mit `--tal-check --tal-mind` prüft den Wechsel, die Anzeige, das Rücksetzen und den Widerruf. Für den getrennten echten Fenstervergleich im isolierten Prüfverzeichnis die beiden Aufrufe mit demselben lokalen Dienst verwenden.

```sh
BLOOM_TAL_QA="$(mktemp -d)" "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-modell=8091:gemma-4-e2b-it --tal-gartenmodell
BLOOM_TAL_QA="$(mktemp -d)" "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-modell=8091:gemma-4-e2b-it --tal-gartenmodell --tal-gartenlang
```

Der Zusatz `--tal-gartenlang` wählt die längere Frist über das sichtbare Profilfeld im [Testlauf](../../native/Tal/MindLiveChecks.cs). Nur die Kombination mit `--tal-gartenmodell` und dem bereits freigegebenen Modelltest verwendet diese Option. Der freiwillige Zusatz `--tal-geraeteprobe` stellt den sechs festen Beispielen dieselbe Frist ein. Die Ergebnisse von Geräteprobe und tatsächlichen Fensterabfragen getrennt auswerten.

**Kontrollierte Gegenprobe ohne Sprachmodell.** Auf [24ed7f63](https://github.com/themakina/Bloom-Prosper/commit/24ed7f63a62ae5d75319f543dbf22386dbf797738c47cb73ae4158e553287492) lieferte ein lokaler HTTP-Prüfdienst die Morgenwahl nach zwei Sekunden. Beim Standard meldete das Fenster nach 1.412 ms das Zeitlimit. Nach dem Wechsel auf drei Sekunden übernahm es nach 2.020 ms die zulässige Auswahl. Beide Profile verwarfen eine nicht angebotene Pflanzenoption und übernahmen einen zulässigen alternativen Sitzentwurf. Die Spielstände blieben unverändert. Die zusätzliche Geräteprobe mit Xvfb und Softwaregrafik prüfte bei 1.280 × 720 Pixeln das Auswahlfeld, die getrennten Ergebnisse und das Zurücksetzen. Der Softwaretreiber meldete, dass er die V-Sync-Einstellung nicht umschalten kann.

**Vergleich mit echter lokaler Inferenz am 19.12.2026.** Auf demselben Commit `24ed7f63` liefen sechs getrennte Godot-Prozesse ohne Bildausgabe mit je einem eigenen Prüfprofil. Die Reihenfolge der Fristen war kurz/lang, lang/kurz und kurz/lang. Der lokale Dienst lief durchgehend auf der CPU mit Gemma 4 E2B IT UD-Q4_K_XL. Vor dem Start lag die CPU-Nutzung außerhalb des Dienstes in 24 aufeinanderfolgenden Fünfsekundenabschnitten bei höchstens 0,034 von vier verfügbaren Kernen. Während des Vergleichs beanspruchten Spiel und übrige Prozesse zusammen im Mittel 0,56 Kerne.

| Gartenhilfe | 1,4 s · dreimal Zeitlimit, Abholung in ms | 3 s · dreimal rechtzeitig, Abholung in ms | Vorschlag bei 3 s |
| --- | --- | --- | --- |
| Pflanzenrat `botany.bed` | 1400 / 1408 / 1404 | 1960 / 1868 / 2212 | `water` |
| Sitzplatz `creative.seat` | 1412 / 1408 / 1412 | 2184 / 2136 / 2548 | `light` |
| Morgenrunde `priority.morning` | 1412 / 1436 / 1400 | 1892 / 2332 / 2020 | `bed407` |

Jede Anfrage endete genau einmal. Bei 1,4 Sekunden verwarf das Fenster alle neun Anfragen wegen Zeitablaufs. Diese Zeiten messen, wann die Oberfläche das Zeitlimit feststellte. Bei drei Sekunden übernahm sie neun zulässige Vorschläge aus je drei Optionen. Die manuelle Wahl blieb erreichbar und der Hof unverändert. Es gab je Hilfe und Frist null bewusste Abbrüche, ungültige Abschlüsse, Cachetreffer oder Dienstfehler. Die Freigabe wurde jeweils erst nach Abschluss zurückgenommen. Ein Widerruf während einer laufenden Anfrage gehört zur getrennten kontrollierten Probe.

Die zusätzliche Geräteprobe lief jeweils vor den drei Beratungen des ersten Paars. Bei 1,4 Sekunden lagen 0 von 6 festen Beispielen unter der Grenze, der langsamste Abschluss dauerte 3068 ms. Bei drei Sekunden lagen 6 von 6 darunter, der langsamste Abschluss dauerte 2340 ms. Die Geräteprobe wartet für die Zeitmessung auch über die gewählte Gartenfrist hinaus. Die kleine Stichprobe gilt nur für diese Linux-CPU-Konfiguration. Windows, GPU und Hybridbetrieb brauchen eigene Messungen. Der Standard bleibt bei 1,4 Sekunden.

### Wie lange wartet das Spiel auf die drei Gartenhilfen?

Der optionale [Fensterlauf](../../native/Tal/MindLiveChecks.cs) misst im laufenden Spiel vom Setzen der Frist unmittelbar vor `AskLocal` bis zum Abholen in [PollOpinion](../../native/Tal/PlantCounsel.cs). Er verwendet das im Testfenster gespeicherte Geräteprofil, den normalen lokalen Dienst und die Lastprüfung des Spiels. Den Server vorher selbst auf demselben Rechner starten. Das Beispiel setzt ein gebautes Spiel und den bereits laufenden Dienst für Gemma 4 E2B voraus.

```sh
BLOOM_TAL_QA="$(mktemp -d)" "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-modell=8091:gemma-4-e2b-it --tal-gartenmodell
```

Der [Pflanzenrat](../../native/Tal/PlantCounsel.cs) öffnet ein trockenes Beet. Die [Sitzplatzsuche](../../native/Tal/SeatPanel.cs) vergleicht mehrere bezahlbare Entwürfe für den Abend. Ein ausdrücklich verlangtes Bauteil kann die Wahl auf einen einzigen Entwurf beschränken und damit die Anfrage entfallen lassen. Die [Morgenrunde](../../native/Tal/TodayPanel.cs) vergleicht mehrere Schritte des gespeicherten Hofprofils. Alle drei Fälle laufen im Modus **Analyse** mit der Berechtigung für Vorschläge. Jeder Versuch prüft die manuelle Wahl, einen unveränderten Spielstand und das Ausbleiben eines Auftrags. Zum Schluss widerruft der Test die Gerätefreigabe.

Jede Zeile `GARTENMODELL` nennt die Aktion, die Zahl der geprüften Optionen, den Ausgang, die Abholzeit in Millisekunden und die Kennung einer übernommenen Auswahl. `Local` belegt eine gültige Antwort des Dienstes, `Cached` eine wiederverwendete Wahl. Im Standardprofil übernimmt die Oberfläche nur eine weiterhin freigegebene Option vor 1.400 ms. Ab dieser Grenze gilt `TimedOut`. Daraus lässt sich die Gültigkeit einer späteren Ausgabe nicht ableiten. `Invalid` bezeichnet eine unzulässige Antwort. `Budget` meldet eine Sperre vor dem Versand. Der Marker `OK GARTENFENSTER` bestätigt den Bedienweg einschließlich möglicher Rückfälle. Er zählt keine ausgeführten Behandlungen, Bauarbeiten oder Morgenaufträge.

Mit `--tal-geraeteprobe` zusätzlich zum obigen Aufruf läuft zuerst der Gerätevergleich mit sechs festen Beispielen. Seine Sammelmeldung `OK GERÄTEFENSTER` getrennt auswerten. Für wiederholte Messungen je Aufruf ein neues Prüfverzeichnis und einen eigenen Spielprozess verwenden. Der externe Server kann frühere Aufträge zwischenspeichern. Die Abholzeit umfasst Lastprüfung, Warteschlange, Modell und Spielbilder. Sie trennt diese Anteile noch nicht. Linux ohne Bildausgabe belegt weder Windows noch Grafiklast oder persönliche Spielabnahme.

**Prüfgerät.** Debian GNU/Linux 13 x86-64, Kernel 6.18.64, AMD EPYC 9V45, fünf sichtbare logische Prozessoren, CPU-Kontingent für vier Kerne und 16 GiB Speichergrenze. Godot 4.8 .NET ohne Bildausgabe, SDK 11.0.101. Gemma 4 E2B IT UD-Q4_K_XL (3.184.496.736 Byte) mit llama.cpp Build 13368, Stand `7b923e60a`. Der laufende Server nutzte fünf Rechenthreads, einen Platz, 4.096 Kontexttoken, `--n-gpu-layers 0`, `--reasoning off` und `--cache-ram 0`. Die Inferenz lief auf der CPU. Es wurde keine Windows-, GPU- oder Hybridmessung durchgeführt.

**Linux unter paralleler Last.** Der [erste Fensterlauf mit a71a50e4](https://github.com/themakina/Bloom-Prosper/commit/a71a50e4f6ebb2fe59dc5ac075d7bf92cc553bc031a9b87867819f4de45e8a6e) entstand vor der getrennten Erfassung bewusster Abbrüche. Beim Start der Probe neben weiteren Kernprüfungen betrug die Last im Minutenmittel 12,93 bei einem CPU-Kontingent von vier Kernen. Gemma 4 E2B auf Port 8091 erreichte schon bei der ersten festen Geräteaufgabe das Dienstzeitlimit der Geräteprobe. Von den sechs vorgesehenen Geräteaufgaben wurde deshalb nur eine abgeschlossen. Die drei Fenster boten jeweils drei Optionen an. Der Pflanzenrat verwarf die Auswahl nach 1.424 ms, der Sitzplatz und die Morgenrunde nach jeweils 1.408 ms. Die Zuordnung bleibt auch mit den [getrennten Ausgängen ab 1b4d5110](https://github.com/themakina/Bloom-Prosper/commit/1b4d5110864f48d85bc5f95b526686b56df5b09f477c09fee897488642b2188e) eindeutig. Die drei Fenster warteten jeweils bis über die Abholfrist hinaus. Damit zählen drei Zeitüberschreitungen, kein bewusster Abbruch und keine nachgewiesene ungültige Antwort. Nachträgliche Dienstabbrüche zählen nicht erneut. Die Dienstlaufzeiten einzelner Ausgaben wurden in diesem Fensterlauf nicht gemessen. Kein Vorschlag wurde übernommen, alle drei manuellen Wege blieben verfügbar. Diese Einzelprobe begründet keine Friständerung.

**Getrennte Gegenprobe ohne Modell.** Ein vorübergehender HTTP-Prüfdienst auf der Loopback-Adresse beantwortete alle sechs festen Aufträge rechtzeitig. Im folgenden Fensterlauf wies der Pflanzenrat eine nicht angebotene Kennung als `Invalid` zurück. Die Sitzplatzsuche übernahm eine erlaubte Alternative als Vorschau. Die Morgenrunde übernahm nach dem Fristende keine Wahl. Die drei Proben lösten keine Aufträge aus. Diese kontrollierte Gegenprobe belegt die Einhaltung der Auswahlgrenzen, nicht die Qualität oder Geschwindigkeit eines Sprachmodells.

### Vergleich bei geringer Hintergrundlast

[Spielcode 1b4d5110](https://github.com/themakina/Bloom-Prosper/commit/1b4d5110864f48d85bc5f95b526686b56df5b09f477c09fee897488642b2188e) · 19.12.2026 · gleicher Rechner, gleiches laufendes Modell. Vor Beginn lagen 24 aufeinanderfolgende Fünfsekundenabschnitte ohne den Modellprozess im Mittel bei 0,033 und höchstens bei 0,063 belegten Kernen. Dazu wurde die Prozesszeit von `llama-server` vom CPU-Verbrauch der gesamten Kontrollgruppe abgezogen. Während der Fensterläufe nutzte der Dienst im Mittel 2,404 Kerne, alle übrigen Prozesse einschließlich des Spiels zusammen 0,595. Während der folgenden Kernprobe waren es 3,604 und 0,239 Kerne. Der Server blieb durchgehend geladen. Ein Kaltstart wurde nicht gemessen.

Drei getrennte Spielstarts führten je eine Abfrage pro Gartenhilfe aus. Beim ersten Start lief zusätzlich die feste Geräteprobe. Von deren sechs Aufgaben war eine rechtzeitig, die langsamste dauerte 3.524 ms. Für die Spielfenster zählt der Zeitpunkt, zu dem die Antwort abgeholt oder das Zeitlimit erkannt wird.

| Gartenhilfe | Abholung im Fenster in ms | Rechtzeitig übernommen | Getrennte Kernprobe gültig | Median im Kern | Kernwahl und Modellwahl |
|---|---|---|---|---:|---|
| `botany.bed` | 1.412 / 1.404 / 1.408 | 0/3 | 3/3 | 1.894 ms | `water` |
| `creative.seat` | 1.400 / 1.404 / 1.416 | 0/3 | 3/3 | 1.623 ms | `light` |
| `priority.morning` | 1.404 / 1.428 / 1.412 | 0/3 | 3/3 | 1.908 ms | `bed407` |

Alle neun Fenster meldeten genau einmal `TimedOut`. Auch die Abholung bei genau 1.400 ms lag außerhalb der Frist. Die manuelle Wahl blieb möglich. Keine Abfrage veränderte den Hof. Keiner dieser Zeitwerte ist eine vollständige Dienstlaufzeit.

Eine getrennte, temporäre C#-Probe fragte danach auf demselben Spielkern dreimal abwechselnd jede Hilfe mit `AskLocal` ab. Pro Versuch wurden ein geprüfter Ausgangshof und ein frischer `MindService` verwendet. Nur die Lastfreigabe war simuliert (11 % CPU, 4.096 MiB frei, 512 MiB Grafikspeicher und 10 % Grafiklast). Die Dienstfrist betrug 60 Sekunden. Jede Antwort kam aus einem eigenen Aufruf, bestand die Auswahlprüfung und entsprach im jeweiligen Fall der Kernwahl. Alle neun Aufrufe dauerten länger als 1.400 ms. Die Spielstände blieben bytegleich.

Der frühere Formatfehler beim Abendplatz trat in diesen drei Kernversuchen nicht auf. Seit [4639688f](https://github.com/themakina/Bloom-Prosper/commit/4639688f1c21aad52972d1f5f8f69dbf8326a2e1896959ce5777b67096316698) benennt der Sitzplatzauftrag den Bezug zwischen Abendlicht und Leuchte. Die drei gültigen Antworten für diese Vorliebe belegen keine allgemeine Rangfolge aller Sitzwünsche. Aus den Messreihen folgt keine neue Zeitgrenze.

### Wie wirkt parallele CPU-Last auf die Gartenhilfe?

Am [Spielcode f3c41db48eee](https://github.com/themakina/Bloom-Prosper/commit/f3c41db48eee9654d4a14ef30160e9c73fd95c07810258856aa7cfbe9d3a1860) teilen sich Spiel und Dienst zwei logische Prozessoren unter Last. Die Linux-Probe vom 19.12.2026 nutzt Debian x64, Godot 4.8 .NET ohne Bildausgabe, SDK 11.0.101, Debug, llama.cpp b13368 und Gemma 4 E2B IT in UD-Q4_K_XL. Ein eigener Prozess je Start verwendet einen Prüfhof und temporäre Benutzerdaten. Modell und Spiel laufen lokal ohne GPU-Beschleunigung.

```sh
llama-server --host 127.0.0.1 --port 18091 --alias gemma-4-e2b-it --model klein.gguf --ctx-size 4096 --parallel 1 --no-repack --poll 0 --n-gpu-layers 0 --no-ui --offline --cors-origins localhost --jinja --reasoning off --cache-ram 0 -t 2 -tb 2 --threads-http 1 --log-disable --load-mode mmap --lazy-mode on
```

Starte das Spiel je Versuch mit eigenem `BLOOM_TAL_QA` und `"$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-modell=18091:gemma-4-e2b-it`. Für die erste Spalte ergänze `--tal-gartenmodell`, für die zweite außerdem `--tal-gartenlang`. Die Wiederholung nutzt einen neu gestarteten Dienst und den Godot-Schalter `--verbose` vor `--`. Die Werte zeigen die Zeit in der Warteschlange und die Zeit bis zur Abholung in Millisekunden. Jede Zelle steht für eine abgesendete Anfrage.

| Gartenhilfe | 1,4 s | 3 s | 3 s wiederholt |
|---|---:|---:|---:|
| Pflanzenrat · `botany.bed` | 6,336 / 1412 | 5,121 / 3000 | 9,181 / 3016 |
| Sitzplatz · `creative.seat` | 0,295 / 1404 | 2,592 / 3008 | 5,296 / 3008 |
| Morgenrunde · `priority.morning` | 0,179 / 1404 | 18,841 / 3000 | 1,745 / 3017 |

Alle neun Anfragen erreichten die Zeitgrenze. Das Spiel blieb manuell bedienbar, buchte nichts und beachtete den Widerruf. Beim Schließen des ersten Drei-Sekunden-Laufs meldete Godot sechs offene ObjectDB-Instanzen, drei Ressourcen und drei Texturzuweisungen. Die Wiederholung blieb ohne diese Meldungen. Die Ursache ist offen. Die Stichprobe erlaubt weder ein belastbares 95. Perzentil noch eine pauschale Empfehlung für andere Rechner.

**Längere Entscheidungen.** Ohne die Gartenzusätze antwortete das Modell auf alle acht Anfragen. Alle acht Wahlen stimmten mit der klassischen Entscheidung überein. Kein Rückfall. Die beiden Tagesentscheidungen brauchten zusammen 8,9 s. Bei sechs weiteren Messwerten lagen der vierte sortierte Wert bei 5,4 s und das Maximum bei 11,2 s. Die damalige Ausgabe bezeichnete den vierten Wert als Median. Für den Median werden bei sechs Messwerten der dritte und der vierte gemittelt. Die Verkaufstour brachte nach dem Laden die angekündigten 46,66 €. Das belegt die Übernahme im Spiel. Ein Vorteil gegenüber der klassischen Wahl und die Leistung im Windows-Paket sind damit noch offen.

### Was zählt als Abbruch oder Zeitlimit?

Ist ein laufender Gartenrat beim Wechsel der Frage, bei eigener Wahl, Schließen oder Laden noch offen, zählt die [Oberflächenprobe](../../native/Tal/PlantCounsel.cs) einen Widerruf als `Cancelled`. Ein [regulär abgeholtes Ergebnis](../../native/Tal/MindLiveChecks.cs) zählt einmal. Ab 1.400 ms gilt dabei `TimedOut`. Das anschließende Abmelden des Dienstes erzeugt keinen zweiten Ausgang. Die Zählung bleibt im Testprozess. Sie schreibt weder Freitext noch weitere Felder in den Spielstand.

Auf Dienstebene gibt eine [zurückgezogene Anfrage](../../native/TalCore/LocalReasoning.cs) ihren Warteplatz unmittelbar frei. Eine bereits gestartete Berechnung behält den einzigen Dienstplatz bis zur tatsächlichen Freigabe. Ein Abbruch vor dem Versand zählt weder als Budgetgrenze noch als Cachetreffer. Eine abgelaufene Dienstfrist bleibt ein Zeitlimit. Einen expliziten Widerruf darf der [Spielkern](../../native/TalCore/ModelAdvice.cs) weder als Modellwahl noch als abschließende Tagesentscheidung behandeln. Die bestehende Auswahl bleibt erhalten.

Die beiden Ebenen getrennt auswerten. Ein Beetrat kann im Fenster sein Zeitlimit erreichen und deshalb beim Dienst einen Widerruf auslösen. In der Statistik des Fensters zählt dafür nur das Zeitlimit. Vor dem Versand entfernte Warteaufträge sind keine Inferenzversuche. Die Probe erfasst noch keine vollständige Statistik aller Spielaktionen.

- `Tal.Tests.dll --mind` prüft mit `OK BERATUNGSABBRUCH` alle 16 belegten Warteplätze bei gehaltenem Dienst. Nach dem Widerruf sind alle 16 Fragen beendet. Eine neue Anfrage kann sofort warten. Insgesamt erreichen nur zwei Aufträge den Testdienst, jeweils einzeln.
- `Tal.Tests.dll --regen` prüft mit `OK LOKALAUSFALL` einen bewussten Abbruch während eines HTTP-Aufrufs auf der Loopback-Adresse. Die separate Auswertung mit einer Sekunde Dienstfrist muss weiterhin `TimedOut` ergeben.
- `Tal.Tests.dll --geraeteprobe` prüft unter anderem die Grenzen bei 1.399, 1.400 und 1.401 ms sowie die Weitergabe eines Abbruchs.
- `--tal-check --tal-mind` prüft mit `OK HOFABBRUCH` das Laden während einer offenen Pflanzenberatung. Die späte Prüfantwort gelangt nicht in den geladenen Hof. Der Fensterzähler steigt um genau eins.

### Wie wird fachliche Richtigkeit geprüft?

Die Vollprüfung verlangt die Rettung von sechs am selben Tag fälligen Beeren und das Gießen dreier trockener Beete ohne angekündigten Regen. Die frühere Probe mit zwei Beeren erlaubte zwei gleichwertige Wege. Der Test führt jede Alternative im eigenen Hof aus und prüft das Ergebnis. Im Modelllauf müssen beide Pflichtfälle in beiden Kontextgrößen gelingen. Bei persönlichen Vorlieben zählen Abweichungen separat. Fehlende Antworten im Kurzlauf bleiben offen.

Bei der Sitzplatzprobe endete die Ausgabe für Abendlicht nach 64 Token ohne Auswahl. Ein präziserer Auftrag brachte die Leuchte bei drei Wiederholungen mit 40 bzw. 64 Token Budget zurück. Für den kurzen Weg wählte das Modell den nächsten Platz. Beim Wunsch nach Schatten erhielt ein Platz mit 33 % Schatten den Vorzug vor einem mit 44 %. Die fachliche Rangfolge weiterer Wünsche bleibt zu prüfen.

## Gemma 4 E2B unter Linux

Die [Spielversion 7bddbe4b](https://github.com/themakina/Bloom-Prosper/commit/7bddbe4bd00f543fd9e8255bbb630f492819e1f4be11257ea894e6a764cf3951) lief im Linux-Container auf AMD EPYC 9V45 mit einem Limit von vier CPUs und 16 GiB RAM, ohne Hardware-GPU. Gemma 4 E2B IT UD-Q4_K_XL (3.184.496.736 Byte) lief mit llama.cpp b13368 (7b923e60a). Start im Modellordner mit umbenannter GGUF-Datei für diese Probe.

```sh
llama-server --host 127.0.0.1 --port 8091 --alias gemma-4-e2b-it --model klein.gguf --ctx-size 4096 --parallel 1 --no-repack --poll 0 --n-gpu-layers 0 --no-ui --offline --cors-origins localhost --jinja --reasoning off --cache-ram 0
```

- `--real-model gemma-4-e2b-it 8091 1` prüfte 14 Szenarien je zweimal. Alle 28 Antworten waren gültig, acht wichen von der Kernregel ab. Alle 20 bewerteten Antworten waren plausibel. Kein Zeitlimit wurde überschritten. Median 1,4 s, Maximum 1,8 s. Rückfall sowie Speichern und Laden nach einem Tag bestanden.
- Godot ohne Bildausgabe mit `--tal-check --tal-modell=8091:gemma-4-e2b-it` erhielt acht von acht Antworten aus den Spielfenstern. Alle entsprachen der Kernregel. Vergleiche und Gespräch dauerten im Median 1,7 s, höchstens 2,7 s.

Eine separate, temporäre C#-Probe rief im unveränderten Kern dreimal abwechselnd jede Gartenhilfe mit frischem `MindService` auf. Die Lastwerte waren simuliert (11 % CPU, 4.096 MiB freier RAM, 512 MiB Grafikspeicher und 10 % Grafiklast). Gemessen wurde die Zeit für `AskLocal` mit 60 Sekunden Dienstfrist, ohne Abbruch durch die Oberfläche und ohne die Wahl anzuwenden.

| Gartenhilfe | Gültig | Median | Gültig unter 1.400 ms |
|---|---:|---:|---:|
| `botany.bed` | 3/3 | 1.869 ms | 0/3 |
| `creative.seat` | 0/3 | 4.337 ms | 0/3 |
| `priority.morning` | 3/3 | 2.406 ms | 0/3 |

Schon vor dem Abholen im Spiel waren alle neun Aufrufe zu spät. Die spätere Gegenprobe steht im Abschnitt [Benchmark im Gerätefenster](#benchmark-im-gerätefenster). Aus drei Versuchen je Aufgabe lässt sich keine belastbare Aussage zur Verteilung oder zu anderen Geräten ableiten.

## Wie oft erreicht ein Modellvorschlag das Spiel rechtzeitig?

**Offene Messung für BP-081.02, BP-081.03, BP-084.01 und BP-117.07.** Der [erste Fensterlauf](#wie-lange-wartet-das-spiel-auf-die-drei-gartenhilfen) erfasst das Abholen in der Oberfläche. Für jede der drei Gartenhilfen fehlen noch unabhängige Reihen mit kaltem und warmem Dienst sowie Grafiklast.

Vor der Messung unter **Esc → Bloom Intelligence → Bereiche** für Bloom Botany, Bloom Creative und Arbeitsplanung **Analyse** einstellen. Bei Bloom Botany mindestens Vorschläge erlauben. Im Modus **Klassisch** entscheidet der Spielkern ohne Versand.

| Teilfunktion | Kennung | Wann kann eine Anfrage entstehen? |
|---|---|---|
| BP-032.13 · Pflanzenrat | `botany.bed` | Am Beet [Lokalen Rat fragen](../../native/Tal/PlantCounsel.cs) und eine gültige Auswahl vorbereiten. |
| BP-021.08 · Sitzplatz | `creative.seat` | Bei der [Sitzplatzsuche](../../native/Tal/SeatPanel.cs) müssen mindestens zwei passende, freie Entwürfe zur Wahl stehen. |
| BP-024.05 · Morgenrunde | `priority.morning` | Im [gespeicherten Hofprofil](../../native/Tal/TodayPanel.cs) mit mehr als einem Schritt, ohne Gebietseinschränkung oder ausgeschlossene Beete, **Lokale Empfehlung für Schritt 1** wählen. |

[RequestOpinion und PollOpinion](../../native/Tal/PlantCounsel.cs) setzen vor dem Aufruf von `AskLocal` die gespeicherte Frist von **1.400 oder 3.000 ms Echtzeit**. Beim Abholen ab dieser Grenze verwirft die Oberfläche die Antwort, selbst wenn der Dienst schon fertig ist. Daher auch die Zeit bis zum Abholen messen. Das [Geräteprofil](../../native/TalCore/LocalReasoning.cs) erlaubt 1 bis 60 Sekunden, standardmäßig 60. Diese Frist läuft ab Einreihung einschließlich Wartezeit. Eine Anfrage läuft, bis zu 16 warten. Bis zu 128 Ergebnisse bleiben für weniger als 40 Sekunden wiederverwendbar. Ein Treffer im Zwischenspeicher ist keine neue Dienstanfrage.

### Welche Prüfung belegt was?

Aus dem Projektordner mit gebautem Spiel und `GODOT` gemäß [Prüfablauf](../../TESTING.md). Den letzten Aufruf für die Reaktionsprobe mit Bildausgabe ausführen.

```sh
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --mind
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --regen
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-mind
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --path native/Tal -- --tal-bench --tal-reaktion
```

Die vorgegebenen Antworten und der lokale HTTP-Prüfdienst belegen Auswahlgrenzen und Rückfälle. Für echte Inferenz die [vollständigen Aufrufe für Kern und Spiel](#acht-bereiche-und-echtes-sprachmodell) mit identischer Kennung und passendem Port verwenden. Ein Kurzlauf mit geduldeten Zeitüberschreitungen bleibt ein Kurzlauf. Die drei Gartenhilfen anschließend einzeln in der Oberfläche auslösen. Sperren und verspätete Antworten auch bei eigener Auswahl, Widerruf, Fensterwechsel und Laden prüfen. Kein alter Vorschlag darf eine neuere Wahl ersetzen oder eine Buchung auslösen.

**Windows separat prüfen.** Die [Profilprobe](../../native/TalTests/Startprofil-Test.ps1) läuft im Quellstand ohne Download. Im entpackten Paket den ersten Download und den späteren Start ohne Netz getrennt prüfen. Beispiel für das kleine CPU-Profil in PowerShell, den Dienst vor dem zweiten Aufruf mit Strg+C beenden.

```powershell
.\Start-Modell.ps1 -Profil Klein -Betrieb CPU -Port 8080 -Herunterladen
.\Start-Modell.ps1 -Profil Klein -Betrieb CPU -Port 8080
```

Für beide Starts im Spiel unter **Esc → Bloom Intelligence → Lokales Modell** die Kennung `gemma-4-e2b-it`, Port 8080 und die Freigabe prüfen. Eine frische Antwort des Dienstes nachweisen. **Jetzt möglich** beschreibt nur die Lastfreigabe. Eine korrekt gesperrte Anfrage belegt den Schutz. Für GPU und Hybrid verlangt das [Startskript](../../native/TalTests/Start-Modell.ps1) einen passenden eigenen Server über `-Server`. Die geschätzten Rechnergrößen von 16 und 48 GB getrennt von den automatischen Auswahlgrenzen von 12 und 44 GiB gemeldetem RAM erfassen. Qwen4-35B-A3B mit ausreichender Reserve wiederholen. Fehlende Hardware als offene Probe ausweisen.

### Messprotokoll je Aktion

- Commit, Betriebssystem, CPU, GPU, RAM, VRAM, Modellkennung, Quantisierung und Serverparameter festhalten. CPU, GPU und Hybrid, kalten und warmen Dienst sowie Spieltempo getrennt auswerten. Spiel und Dienst getrennt auf Last und Speicherverbrauch prüfen. Bildzeiten und fachliche Qualität bei identischen Aufgaben vergleichen.
- Mögliche Anfragen, vorab gesperrte Versuche mit Grund, Zwischenspeichertreffer, vor dem Versand beendete Wartevorgänge und tatsächlich versandte Anfragen zählen. Für Wartezeit, Dienstzeit und Gesamtzeit je Messreihe Fallzahl, Median und bei ausreichender Stichprobe das 95. Perzentil nennen. Fehlt eine Messstelle, die Zeit offenlassen.
- Je versandter Anfrage genau einen Ausgang zählen. Möglich sind rechtzeitig gültig, Zeitlimit, Dienstfehler, ungültige Antwort, veralteter Zustand oder bewusster Abbruch. Eine später eintreffende Antwort nach Zeitlimit bleibt ein einziger Fall. Die Quote ist die Anzahl rechtzeitig gültiger Antworten geteilt durch alle versandten Anfragen, einschließlich der separat ausgewiesenen Abbrüche. Ohne Versand ist die Quote unbestimmt.
- Kernwahl, gleiche oder abweichende Modellwahl, Übernahme durch den Spieler und tatsächliche Ausführung getrennt zählen. Den Rückfallgrund festhalten. Nur lokale Messwerte ohne Freitext oder persönliche Daten verwenden. Modellgewichte und private Spielstände bleiben außerhalb des Projekts.

Erst nach der Ausgangsmessung kommen Versuche mit anderen Fristen infrage. Als Vergleichsbereiche sind 1–3 Sekunden für direkte Pflanzenaktionen, 5–15 für offene Beratung, 10–30 für Touren und 15–60 für Hintergrundplanung vorgeschlagen. Die Handbedienung bleibt jederzeit frei.

### Wie wird der Nutzen belegt?

Identische Ausgangshöfe und Ziele mehrfach mit Kernregel, echtem Modell und gezielt ungünstiger Testwahl spielen. Pflanzenverluste, Arbeitswege, Termintreue, Betriebsergebnis, Eingriffe und Verzögerungen vergleichen. Für BP-080.04 die Erwartung zum Entscheidungszeitpunkt sichern und nach dem zugehörigen Ereignis, etwa Ernte oder Lieferfrist, die tatsächliche Abweichung erklären. Für BP-142 getrennt erfassen, was echte Spieler bemerken und verstehen. Mehr Einfluss setzt einen nachgewiesenen Nutzen bei stabiler Spielbalance voraus.

### Welche Ideen brauchen noch eine Entscheidung?

Die folgenden Vorschläge haben bislang keinen deckungsgleichen Einzelauftrag. Die [KI-Zuordnung](../Hofgarten/KI.psv) bleibt bis zu einer belegten Anbindung unverändert.

- **Vorjahresvergleich** bei BP-032.13, 039.01, 090.02 und 091.07–08. Nur vergleichbar dokumentierte Sorten, Flächen, Wachstumsphasen, Wetter-, Boden- und Pflegedaten heranziehen. Messwerte und Vermutungen auseinanderhalten.
- **Wochenplan aus Freitext** bei BP-024.05, 024.08, 079.02, 071.09 und 082.03. Eine Rücklage von beispielsweise 100 € bleibt auch bei Zielkonflikten verbindlich. Änderungen erfordern eine neue Freigabe.
- **Freie Gespräche mit Bewohnern** bei BP-056, 058, 080.01, 083.05 und 085.01. Nur eigenes Wissen verwenden. Zusagen und Zahlungen erfordern einen gültigen Spielbefehl.
- **Gartenentwurf per Sprache** bei BP-018, 021.08, 131 und 134. Kosten, Licht, Zugang, Pflege und Flächenkonflikte je Variante prüfen. Ein Entwurf allein baut nichts.

[Zur Dokumentation](../README.md) · [Frühere Dorfanfragen und ihre Tests](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/Dorfleben.md)
