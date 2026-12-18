# Technische Qualitätsprüfung 0.2.0.26

[177 Prüfentscheidungen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Hofgarten/Methoden-0.2.0.26.tsv) · [Messung](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests26/Messung/Abdeckung.json) · [Analysator](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests26/Analyse/Diagnosen.tsv)

108 geänderte und 69 neue Symbole gegenüber 0.2.0.25. Die Kernprüfungen erreichten 964 von 970 messbaren Routinen in TalCore und 146 von 146 in Core. Kein zuvor geprüfter Aufruf ging verloren. Der erweiterte SDK-Analysator meldete 637 Befunde. Ergebnisse zu Windows und manueller Bedienung stehen aus.

## Technische Qualitätsprüfung 0.2.0.25

[Prüfergebnisse](docs/Weitental2/TESTING.md) · [45 Prüfentscheidungen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Hofgarten/Methoden-0.2.0.25.tsv) · [SDK-Diagnosen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests25/Analyse/Diagnosen.tsv)

2.958 Symbole unverändert, 20 geändert und 25 neu gegenüber release-0.2.0.24. Die bisherige Fehlerfunktion der Tourplanung bleibt aufrufbar. Die neue Zuordnung unterscheidet fachliche Sperrgründe. Die [Aufrufmessung](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests25/Messung/Abdeckung.json) erfasste 953 von 959 instrumentierten TalCore-Methoden. Die [Gegenprobe](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests25/Gegenprobe.txt) betrifft den tatsächlichen Sperrgrund, den rechnerisch verfügbaren Kassenbestand, die Auswahl einer Charge und die Wirkungslosigkeit der Vorschau.

Der normale Build läuft ohne Warnungen. Der zusätzliche SDK-Lauf meldet 637 Hinweise, zuvor 636. CA1859 schlägt für die interne Kühlprognose den konkreten Listentyp vor. Die Schnittstelle beschränkt den Zugriff derzeit auf Leseoperationen. Ob ein Wechsel an dieser Stelle einen messbaren Vorteil bringt, ist offen.

Die [Zeitmessung](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests25/Vergleichszeit.txt) in einer separaten Linux-Kopie mit zwei Schuppen und 24 Einzelchargen ergab im Median über sieben Serien 0,0148 ms für drei Kühlstufen und 0,7043 ms für drei alternative Touren je Anfrage. Die Laufzeitumgebung weist dem Tourvergleich auf dem ausführenden Thread pro Anfrage im Mittel rund 164 kB Speicher zu. Der Wert sagt nichts über die dauerhaft belegte Speichermenge aus. Im Spiel startet der Tourvergleich nur auf Anforderung. Die Kühlvorschau wird bei unveränderten Eingaben wiederverwendet.

Bei der [Skalierungsprobe](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests25/Skala.jsonl) unter Linux liegt der Median aus fünf Proben für 100.000 Positionsprüfungen bei 30,65 ms und für das Wachstum von 10.000 Beeten bei 2,09 ms. Bei den Positionsprüfungen reichten die Einzelwerte von 23,31 bis 46,77 ms. Last und Geräteumgebung erlauben keine Aussage zur Bildrate oder zur Eingabe auf dem Windows-Notebook.

## Technische Qualitätsprüfung 0.2.0.24

[Prüfergebnisse](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.24.md) · [39 Prüfentscheidungen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Hofgarten/Methoden-0.2.0.24.tsv) · [SDK-Diagnosen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests24/Analyse/Diagnosen.tsv)

Verglichen mit release-0.2.0.23 sind 2.939 Symbole unverändert, 21 geändert und 18 neu. Die bisherige Bestellfunktion bleibt erhalten und ruft die neue Variante mit null Rücklage auf. Ein Test ändert die Menge nach dem Entwurf, ein weiterer senkt die Kasse vor der Bestätigung um einen Cent. Die Rücklage betrifft nur die gewählte Materialbestellung. Der Vergleich der Spielstände prüft auch den Fortgang während der Lieferung.

Das empfohlene SDK-Regelwerk meldet 636 Hinweise wie in 0.2.0.23. Eine zusätzliche Formatwarnung aus dem Zwischenstand wurde behoben. Die normale Kompilierung läuft ohne Warnungen. Laufzeitprüfungen und statische Analyse sind getrennt. Die Linux-Sichtprüfung nutzt einen Software-Renderer und liefert keine belastbare Bildrate für Windows.

## Technische Qualitätsprüfung 0.2.0.23

[Ergebnisse](docs/Weitental2/TESTING.md) · [Prüfstellen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Hofgarten/Methoden-0.2.0.23.tsv) · [Diagnosen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests23/Analyse/Diagnosen.tsv) · [Instrumentierung](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests23/Messung/Abdeckung.json)

Interne Prüfung gegen release-0.2.0.22. 2.830 unveränderte, 51 geänderte und 79 neue Symbole. Alle 130 Änderungen sind zugeordnet. Die Kasse und die Routenplanung teilen sich die Prüfung der freien Glasplätze. Ein Regressionstest vergleicht zwei Größen, drei bereits im Wagen liegende Gläser, die Anlieferung und acht offene Einheiten. Das Kursprotokoll wertet übersprungene Schritte getrennt aus. Die Analyse meldet 636 Fundstellen nach 636 in der Vorversion. Erreicht wurden im TalCore 943/949 instrumentierte Methoden, zuvor 911/917. 314 Symbole ohne Messpunkt. Die Messung belegt Aufrufe, eine Zweigabdeckung liegt nicht vor.

[Skalierung](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests23/Skala.jsonl) unter Linux, je fünf Läufe. Median für 100.000 Positionsprüfungen 69,79 ms, zuvor 49,01 ms. Wachstum von 10.000 Beeten 3,50 ms, zuvor 3,59 ms. Parallele Prüfläufe verursachen schwankende CPU-Last. Aus den Messwerten lässt sich keine gesicherte Leistungsänderung ableiten. Die [Routenprobe](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests23/Marktprobe.jsonl) misst eine Neuberechnung ohne Anzeigezwischenspeicher. Bei 158 Positionen wurden dabei im Mittel 282280 verwaltete Bytes je Aufruf auf dem aktuellen Thread zugewiesen. Der Wert beschreibt keine dauerhaft belegte Speichermenge.

Nach der Gesamtprüfung cffbe1b betraf die letzte Änderung ausschließlich Suchbegriffe, die Eingabe in drei Ansichten, die Fachwortsuche und zugehörige Prüfungen. Bei der Löschung eines Buchstabens in „Prozent“ und „Käufer“ entstanden versehentlich als Umlaut behandelte Buchstabenfolgen. Die [Nachprüfung](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests23/Suchwege.txt) lief mit dem exportierten Kern für Deutsch, Englisch und Türkisch als Prozesskultur. Die Spieltexte sind deutsch. Analyse, Abdeckung, Kerntests, Client, Spielstandvergleich, Warenkorbprobe und Windows-Export wurden wiederholt. Langzeitsimulation, PowerShell-Fehlerfälle und Mutationen gehören zum vorherigen internen Stand. [Messung mit parallelen Prüfläufen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests23/Marktprobe-Last.jsonl) im Vergleich zur Einzelmessung.

Die Quellproben in Tests23 mit Endung .cs.txt sind .NET-8-Konsolenprogramme mit impliziten Usings und Verweisen auf die beiden Kern-DLLs im Windows-Paket. Zufallskorb ohne Argument und mit dem Argument glaeser prüft die gleichen Listen. Für Marktprobe war DOTNET_TieredCompilation=0 gesetzt. Ladeprobe nimmt die Pfade der Referenzstände als Argumente entgegen. Marktspielstaende erzeugt mit dem Kern der Vorversion sieben Referenzstände in einem neuen Zielordner.

# Technische Qualitätsprüfung 0.2.0.22

[Prüfergebnisse](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.22.md) · [Diagnosen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests22/Analyse/Diagnosen.tsv) · [Methoden](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Hofgarten/Methoden-0.2.0.22.tsv)

Interne Prüfung gegen release-0.2.0.21. 2.543 unveränderte, 94 geänderte und 243 neue Methoden. Ein zusätzlicher optionaler Hilfetext am gemeinsamen Button ist mit beiden Signaturprüfsummen zugeordnet. 338 Änderungen mit Prüfstelle, keine ungeklärte Entfernung. Das Verzeichnis ersetzt keine Einzelabnahme. Nächste technische Risiken sind einheitliche Sperrgründe, datengetriebene Erweiterung der Regalfläche und die gestiegene Zahl der Analysehinweise. Keine Unterdrückung von Hinweisen.

# Technische Qualitätsprüfung 0.2.0.21

[Spieltests und Grenzen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.21.md) · [Änderungen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests21/Vergleich.json) · [Prüfstellen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Hofgarten/Methoden-0.2.0.21.tsv) · [Altlasten](TECHNICAL_DEBT.md)

Interne Prüfung gegen release-0.2.0.20 auf hofgarten. 2.135 unveränderte, 112 geänderte und 387 neue Symbole sowie vier Signaturänderungen. Für alle 503 Änderungen sind Bezüge zu Prüfstellen vorhanden. Das belegt die Zuordnung. Die Bewertung der tatsächlichen Bedienung bleibt gesondert offen.

- Der reguläre Build meldete 0 Fehler und 0 Warnungen. Die gesonderte [Analyse](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests21/Analyse/Diagnosen.tsv) meldete 614 eindeutige Hinweise gegenüber 529 zuvor. 481 betreffen öffentlich zugängliche Felder. Bei künftigen Erweiterungen zuerst die Schreibpfade für Bestand, Beleg und Arbeitsauftrag begrenzen.
- [Roslyn](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests21/Analyse/Kennzahlen.json) erfasste 204 C#-Dateien, 274 Typen, 2.324 Routinen mit Rumpf und elf Projekte ohne Projektzyklus. Keine Duplikatgruppe nach dem verwendeten Filter. Das 95. Perzentil der Verzweigungsnäherung fiel von 29 auf 28, das Maximum in ValidatePeople stieg von 168 auf 178. Hohe Kopplung in Hud und Valley bleibt ein Risiko.
- [Messpunkte](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests21/Messung/Abdeckung.json) für 146 von 146 messbaren Routinen in Core und 810 von 810 in TalCore wurden betreten. 239 Routinen haben keinen Messpunkt. Zeilen- und Zweigabdeckung sind unbekannt. Vier kontrollierte Fehler wurden erkannt. Ein unzuverlässiger Vergleich von Messberichten nach Dateireihenfolge wurde korrigiert und gegen elf Fehlerfälle getestet.
- Abgelehnte Aktionen hinterließen zunächst dauerhafte Meldungen. Ablehnungen bleiben jetzt vorläufig. Doppelvergabe, manipulierte Belege, Sperrbestände, laufende Abholung und Wiederaufnahme werden mit eigenen Gegenproben geprüft.

# Technische Qualitätsprüfung 0.2.0.20

[Nachweise](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests20/Endkontrolle.txt) · [Spieltests](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.20.md) · [Altlasten](TECHNICAL_DEBT.md)

Interne Prüfung auf Linux. Auslieferung des Spielcodes **d89ae41d838ecc9006c12d5909529b578a71950e** auf hofgarten, Basis release-0.2.0.19. Die Wiederholung am Stand **1f7821883671b635d6e528197431361131fa334f** enthält zusätzliche Prüflogik und Dokumentation. Beide Exporte haben für alle drei Spielassemblies übereinstimmende IL-Methoden. Der Git-Stand im Paket unterscheidet sich. 196 von 199 Dateien sind bytegleich.

Die [Änderungsliste](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Hofgarten/Methoden-0.2.0.20.tsv) verknüpft 23 veränderte und 18 neue Symbole mit den Prüfstellen. Die statische Auswertung fand in elf Projekten keinen Projektzyklus und keine identischen Routinen nach dem verwendeten Filter. 175 C#-Dateien, 223 Typen, 1.973 Routinen mit Rumpf. [Kennzahlen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests20/Analyse/Kennzahlen.json).

Regulärer Build ohne Fehler oder Warnungen. Im separaten [Analyselauf](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests20/Analyse/Diagnosen.tsv) 529 Hinweise gegenüber 526 zuvor. Drei zusätzliche CA1861 betreffen kleine Erwartungslisten des einmaligen Gießtests. Für die Lesbarkeit bleiben sie am Vergleichsort. Keine Regel wurde abgeschaltet.

[Gemessene Methodeneintritte](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests20/Messung/Abdeckung.json) in TalCore 626 von 626, Core 140 von 140. Keine zuvor gemessenen Aufrufe verloren. Diese Zählung lässt die Zweigabdeckung und die Qualität einzelner Erwartungen offen. Vier gezielte [Fehlereinbauten](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests20/Mutationen.txt) und eine unabhängige vollständige Teilmengensuche für den Gießplan ergänzen sie. Der erste Ultra-Lauf, der Prozessspeicher und die Abnahme unter Windows sind im Prüfbericht gesondert erfasst.

## Archiv · Technische Qualitätsprüfung 0.2.0.19

14. Dezember 2026 · interne Prüfung · [Prüflauf](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.19.md) · [Altlasten](TECHNICAL_DEBT.md) · [Wiederholen](DEVELOPMENT_STANDARDS.md)

Der aktive Zweig hofgarten stammt unmittelbar von release-0.2.0.18 ab. Der Windows-Export verwendet **df28a0048c7f21cbd241da421916fde953d4c62d**. Der erneute vollständige Prüflauf erfolgte auf **5521cc20d7aaac10dd13e8bcbfb3807de673c95d** nach den Belegen, dem Register und der Berichtigung der Laborreferenz. Der Release-Tag ergänzt nur Berichte und Messreihen. [Unterschiede](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests19/Vergleich.json) · [Methodenentscheidungen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Hofgarten/Methoden-0.2.0.19.tsv)

## Befund

Die automatische Inventur umfasst die versionierten nativen C#-Quellen und Projektverweise. Die vertiefte manuelle Prüfung betraf Sicherungen und Berichte, Ressourcengrenzen, Ladevorgänge, Grafikzustand und Darstellung. Sie ist keine unabhängige externe Sicherheitsprüfung. Produktionsketten, KI, Animationen und sämtliche Altpfade sind damit nicht umfassend abgenommen.

| Roslyn-Auswertung | 0.2.0.18 | 0.2.0.19 |
|---|---:|---:|
| C#-Dateien | 163 | 174 |
| Typen | 214 | 223 |
| Routinen mit auswertbarem Rumpf | 1.891 | 1.957 |
| 95. Perzentil der syntaktischen Verzweigungsnäherung | 30 | 30 |
| Gruppen exakt gleicher Rumpftokens ab 50 Tokens | 0 | 0 |
| Projektzyklen in elf Projektdateien | 0 | 0 |
| Eindeutige Diagnosen der erweiterten Analyse | 526 | 526 |

[Vorher](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests19/Analyse/before/Kennzahlen.json) · [Nachher](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests19/Analyse/after/Kennzahlen.json) · [Methoden](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests19/Analyse/after/Methoden.tsv) · [Typen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests19/Analyse/after/Typen.tsv) · [Diagnosen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests19/Analyse/after/Diagnosen.tsv)

Das breitere Symbolinventar zählt auch Signaturen ohne eigenen Rumpf und lokale Funktionen. 2.112 unveränderte, 38 geänderte, 78 neue, zwei verschobene und drei in der Signatur geänderte Einträge. Jede der 121 Änderungen hat eine BP-Zuordnung und eine Prüfstelle. Das ist eine Zuordnung und keine Garantie erhaltener Spieltiefe. Lexikalische Typbezüge, Verzweigungen und Verschachtelungsgewicht sind Hinweise. Sie messen weder Laufzeitkopplung noch normierte kognitive Komplexität. Ähnliche Geschäftsregeln können trotz unterschiedlicher Tokens doppelt existieren.

Die normalen geprüften Release-Builds meldeten null Fehler und null Warnungen. Die zusätzliche SDK-Analyse erfasst 526 unterschiedliche Fundstellen, insbesondere 406 CA1051, 28 CA1305, 20 CA2201, 17 CA1861 und 13 CA1050. Keine Entwarnung aus gleicher Summe. Die Datenklassen vor einer Umstellung einzeln gegen Dateiformat, Inspector und Transaktionspfade testen. Keine pauschale Warnunterdrückung.

## Geänderte Grenzen

- ValleyStore koordiniert den Dateizugriff. Gleichzeitige Schreibversuche, veraltete geladene Stände und gelöschte Plätze werden abgefangen. Eine Folgespeicherung desselben Inhalts verdrängt den letzten unterschiedlichen Stand nicht. Kopieren prüft die angezeigte Sicherung erneut. [Details](SECURITY.md).
- SnapshotRules prüft nach dem Entpacken die inhaltlichen Regeln. Die jüngsten bis zu 112 Abschlüsse müssen fortlaufend sein. Für Erlöse werden Grenzen vor Warenübergabe geprüft. Tests enthalten unter anderem 128 Kaufentscheidungen, 96 einzelne Bitfehler und einen trotz richtiger Prüfsumme fachlich ungültigen Tagesverlauf.
- Grafikeinstellungen bleiben außerhalb des Spielstands. Das Umschalten verändert die dekorative Darstellung. Es erzeugt keine Ernte, keine Kühlleistung und keinen zusätzlichen Brunnen. Die Prüfstände vergleichen Spielzustände vor und nach der Darstellung.
- Die instrumentierten Tests betreten 140 von 140 messbaren Routinen in Core und 615 von 615 in TalCore. 202 weitere ohne Messpunkt. Keine Aussage zur Zweig- oder Zeilenabdeckung und kein Beleg für jedes fachliche Ergebnis. Vier ausgewählte Fehler wurden in isolierten Kopien erkannt. [Einschränkungen und Belege](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.20.md).

## Laden und Speicher

Je Zustand fünf Serien mit je 80 Dekodierungen nach Aufwärmen. Median der Serienzeit geteilt durch 80. Allokationen sind erzeugte Bytes pro Ladevorgang. RSS ist der höchste gemessene Prozesswert in dieser Serie. [Rohwerte 0.2.0.18](docs/Weitental2/Tests19/Messung/Laden-018.jsonl) · [Rohwerte 0.2.0.19](docs/Weitental2/Tests19/Messung/Laden-019.jsonl)

| Abschlüsse | ms vorher → jetzt | Bytes vorher → jetzt | RSS in Bytes vorher → jetzt |
|---|---:|---:|---:|
| 0 | 2,345 → 2,069 | 611.727 → 601.775 | 77.463.552 → 75.804.672 |
| 112 | 5,262 → 4,725 | 1.529.281 → 1.504.057 | 78.696.448 → 77.074.432 |

Gemeinsam genutzter Linux-Rechner. Unterschiede in Zeit oder RSS sind keine garantierte Beschleunigung. Die gesonderte [Grafikmessung](docs/Weitental2/GRAFIK.md) enthält sämtliche Bildzeiten der längeren Stichprobe und eine [gesonderte Kontrolle der Ressourcen bei 24 Szenenwechseln](docs/Weitental2/SZENENWECHSEL.md).
