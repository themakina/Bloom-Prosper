# Registerprüfung · 0.2.0.31 · 2026-12-16

[Git-Vergleich](https://github.com/themakina/Bloom-Prosper/compare/85a8ffdbf5a8e33bbfcbb666e90a4848a44196f455fa96bf5cf42749a095493c...7dee59b6e94ba3adce555539b1bbe48ca05719b0eddca587cdb18b1476e047fa) · [Prüfstand](https://github.com/themakina/Bloom-Prosper/commit/17479f9306f352761bcb76eaa0a5d99a3b4e2f8ca3430bfcf701c295e681257c) · [Register](FEATURE_REGISTRY.md) · [Teilfunktionen](docs/Hofgarten/Teilfunktionen.tsv) · [Dateizuordnung](docs/Hofgarten/Module.tsv) · [Methodendelta](docs/Hofgarten/Methoden-0.2.0.31.tsv)

Interner Arbeitsstand. Die Zuordnung einer Datei belegt weder vollständige Spiellogik noch Bedienqualität. Die technische Zuordnung erfasst 399 C#-Dateien einschließlich Altbestand, Vorschau, Prüfern und Labor. Roslyn zählt auch Konstruktoren, lokale Funktionen und Zugriffsmethoden.

| Merkmal | 0.2.0.30 | 0.2.0.31 |
|---|---:|---:|
| Roslyn-Einträge | 4231 | 5686 |
| Eigene Unterfunktions-IDs | 168 | 221 |
| Themen mit eigener Untergliederung | 59 | 66 |
| Mehrdimensionale Prüfwerte je Unterfunktion | 13 | 13 |

**Änderungen an C#-Symbolen** · Verschiebung 2, geändert 288, neu 1455, verschoben und geändert 10, Überarbeitet 23. Eine Namensänderung bleibt bis zur fachlichen Zuordnung ein Prüfauftrag.

**Wortlautvergleich** · 187 normalisierte Gruppen. 89 mit gemeinsamer Zuständigkeit, 94 mit mehreren fachlichen Bezügen, 4 mit Nachfolgeregel. Davon 47 mit unterschiedlichen Altstatus. [Abgrenzung](docs/Hofgarten/Textgruppen.psv) und [Konfliktentscheidungen](docs/Hofgarten/Konflikte.psv) bewahren die Originale. Semantische Ähnlichkeit über verschiedene Formulierungen hinweg bleibt eine Fachprüfung.

## Architektur unter Änderungslast

| Typ | Methoden vorher / jetzt | Dateien | Höchster Verzweigungswert vorher / jetzt | Aktuelle Prüfstelle |
|---|---:|---:|---:|---|
| Hud | 396 / 555 | 81 | 123 / 133 | [Tal.Hud.Info()](native/Tal/Planner.cs) |
| Valley | 551 / 853 | 81 | 95 / 186 | [Tal.Valley.ValidStaff()](native/TalCore/CrewWork.cs) |
| Main | 113 / 117 | 17 | 45 / 48 | [Tal.Main.HandleKey(InputEventKey)](native/Tal/Main.cs) |

Gezählt werden Methodendeklarationen im aktiven Kern, Client, Szenario und Messwerkzeug. Roslyn zählt Verzweigungen und logische Operatoren nach [Structure.cs](native/Tools/Methoden/Structure.cs). Die Zuordnung der aktuellen Dateien gilt für beide Stände. Das Verfahren misst keine Entwicklungszeit.

## Nächste zehn Prüf- und Entwicklungsschritte

1. **BP-111.02 · Marktweg wieder aufnehmen** · Eine gemischte Bestellung am Ausgabeschalter manuell abholen. Nach der Übergabe an Mira Restliste, Eigentum und einmalige Zahlung prüfen.
2. **BP-024.04 · Pflegeauftrag bestätigen und fortsetzen** · Mehrere Pflegeaufträge rasch umplanen und abbrechen. Bei geänderten Lagerplätzen und Vorräten Vorschau und tatsächlichen Start vergleichen.
3. **BP-065.09 · Warenausgabe und Verladung** · Halle, Kasse, Rampe und zwei Fahrten auf Windows mit tatsächlicher Eingabe prüfen.
4. **BP-113 · Bloom Engine** · Die Zugriffs- und Freigabeprüfungen in Valley mit unveränderlichen Vorschauen und kleinen Fachkomponenten absichern.
5. **BP-133 · Eingabe, Fokus und Belegung** · Ereignispriorität in Main isolieren. Menü, Textfeld und Kamera dürfen denselben Klick nur einmal verarbeiten.
6. **BP-134 · Kontextmenüs und Inspektoren** · Hud.Markierungen und Inspektor fachlich trennen. Lesbarkeit, Fokus und Weltbezug mit echten Spielern prüfen.
7. **BP-043.03 · Salzbilanz und Pflanzenstress** · Gleiche Saat unter zwei Wasserprofilen bis zum Verkauf begleiten. Kosten und Güte über mehrere Ernten bilanzieren.
8. **BP-025.02 · Hofarbeiten selbstständig übernehmen und zuteilen** · Einen Hoftag mit zwei Angestellten unter Windows persönlich spielen. Einstellung, Schicht, Gerätekonflikt und Lohnzettel ohne Einweisung finden. Danach die Stallarbeit als nächstes Aufgabenfeld anschließen.
9. **BP-117.06 · Szenen- und Wechselmessung** · Dieselben sechs Kamerawege länger im sichtbaren Spiel auf dem Legion und auf der RTX 5080 vergleichen. Beenden unter Vulkan wiederholt prüfen.
10. **BP-121 · Dauerhafter Mechanik-Audit** · Die weiteren Themen fachlich teilen, ältere Belege neu bewerten und die noch offenen Bedienwege einzeln durchspielen.

## Befunde und Grenzen

- Der [Windows-Verbundtest](https://github.com/themakina/Bloom-Prosper/blob/2c1fd5c5cb55baf13c00cfd0411752ce69d9c8e5efe0d6ebf8815ba9588874d7/docs/Weitental2/Tests31/Verbund-Windows.txt) verbindet BP-025, BP-038, BP-042, BP-065, BP-066, BP-081 und BP-094. Geprüft sind Gebotsgrenzen, Wasserlieferung, Kassenwechsel, Schichten, Saatgutlinien, der Paketstart und die Wiederaufnahme. Für Personal belegt dieser Lauf nur den Kern. Das Fenster Personal ist seither unter Linux geprüft. Die lokalen Modellwege verwenden vorgegebene Antworten. Die früheren Nachweise bleiben ihrem jeweiligen Code zugeordnet.

- BP-025.01 bis BP-025.05 sind für [Personal unter Linux](https://github.com/themakina/Bloom-Prosper/blob/17479f9306f352761bcb76eaa0a5d99a3b4e2f8ca3430bfcf701c295e681257c/docs/Weitental2/Tests31/Personal-Linux.txt) geprüft, im Kern und im Client ohne Bildausgabe. Das Protokoll enthält den vollständigen Kern- und Clientlauf auf dem aktuellen Spielcode, weil Angestellte Aufträge, Wege, Geräte, Lager und Hofkasse der Hofperson nutzen. Die Proben belegen Einstellung, Schichten, Lohnbuchung, Vergabe, Gerätekonflikt, Übergabe, Schichtwechsel, Fortbildung, Kündigung und Urlaub als Zustände und Rechenwerte mit Speichern und Laden, nicht die Verständlichkeit des Fensters oder das Bild der Figuren. Krankheit und Urlaubswunsch entstehen durch Zufall und sind nur im Kern belegt. Die Clientprobe setzt Urlaubstag und Wunsch von Hand. Löhne, Kursgebühren und Lernschwellen sind Spielannahmen. Die Windows-Läufe stammen von früheren Spielcodes und enthalten sieben Kernproben des Personals. Die persönliche Probe eines Hoftags mit Angestellten steht aus.
- BP-038.01 bis BP-038.08 und BP-032.02 sind für [Züchtung und Saatgutbank unter Linux](https://github.com/themakina/Bloom-Prosper/blob/da3eb42d8b2ea4174f1aa6d35549b2023aefc74412a3b1e01a60cfc11045278c/docs/Weitental2/Tests31/Zucht-Linux.txt) geprüft, im Kern und im Client ohne Bildausgabe. Das Protokoll enthält den vollständigen Kern- und Clientlauf und alle Hilfeziele auf demselben Spielcode. Die Proben belegen Erbgang, Saatposten, Kreuzung, Merkmalswirkung, Stammbaum und Sortennamen als Zustände und Rechenwerte mit Speichern und Laden, nicht die Verständlichkeit des Fensters. Die Sortenstabilität für den Namen erreicht die Clientprobe über eine vorbereitete Linie, die Auslese über sechs Runden läuft im Kern. Der Geschmack hat noch keine Preiswirkung. Die Windows-Läufe stammen von früheren Spielcodes. Die persönliche Probe der Zuchtfolge steht aus.
- BP-024.04 prüft Weg, Wasser und Lager getrennt mit wiederholtem Startversuch. BP-111.02 umfasst zwölf Wiederaufnahmen desselben Einkaufs. [Kernproben](https://github.com/themakina/Bloom-Prosper/blob/6036e24b15b582f077f1aafe525c8428f5b0e12e343d12a4f33ad071e0c71ba0/docs/Weitental2/Tests31/Natur/Kern.txt) decken das letzte Lagerfach neben Miras Lieferung und die Übergabe der Restmenge ab. Gemischte Bestellungen am Schalter und schnelles Umplanen am Hof bleiben als Bedienproben offen.
- BP-046.01, BP-103.02 und BP-106.01 sind für das [lokale Windfeld und die Windkarte unter Linux](https://github.com/themakina/Bloom-Prosper/blob/2a50c0462df63cd284407edda775dcb701c96eb7adc1c63897fcbb6b3ee60c69/docs/Weitental2/Tests31/Wind-Linux.txt) ergänzend geprüft. Die Kernprobe belegt Düse, Stau, Umlenkung, Rückströmung, Nachlauf und Höhenprofil als Rechenwerte. Die Clientprobe belegt, dass Karte und Pflanzenfeld dieselben Werte lesen, nicht ihr Erscheinungsbild. Eine persönliche Sichtprüfung von Windkarte und Pflanzenbewegung steht aus.
- BP-065.10 bis BP-065.12 sind für [Saisonsortiment, Dorfeinkauf und Kassenschlange unter Linux](https://github.com/themakina/Bloom-Prosper/blob/fe7747ebfb61151988b68cbb1775dfdcec8dea8e8e925ebedbf8c786b50f607e/docs/Weitental2/Tests31/Fachmarkt-Linux.txt) ergänzend geprüft, im Kern und im Client ohne Bildausgabe. Die Proben belegen Wege, Körbe, Reihenfolge und Zahlung als Zustände, nicht ihr Erscheinungsbild. Eine persönliche Sichtprüfung von Kundschaft, Schlange und Winterregal steht aus.
- BP-065.03 ist für [Lieferzeiten, Lieferengpässe und Lieferplan unter Linux](https://github.com/themakina/Bloom-Prosper/blob/aca66b7a234a6ce8f23cb284c1806eac2f993a84b1fb85b4ae107e5295f9714a/docs/Weitental2/Tests31/Lieferkette-Linux.txt) geprüft, im Kern und im Client ohne Bildausgabe. Das Protokoll enthält den vollständigen Kern- und Clientlauf auf demselben Spielcode, weil die Lieferzeit den Nachschub aller Regale ändert. Die Proben belegen Liefertage, Schneeregel, Engpässe, Zahlung bei Lieferung und die Anzeigen als Zustände, nicht ihr Erscheinungsbild. Lieferzeiten und Engpässe sind Spielannahmen. Die Proben zu BP-065.10 bis BP-065.12 laufen darin mit, ihr Nachweis bleibt beim früheren Protokoll. Die Prüfung unter Windows und eine persönliche Sichtprüfung des Lieferplans stehen aus.
- BP-090.01 bis BP-090.03 und BP-094.01 bis BP-094.03 sind für [Hofchronik, Auszeichnungen, Ansehen und Stammkunden unter Linux](https://github.com/themakina/Bloom-Prosper/blob/e5f5ccdf0b30abfa62419703263ed9f7f7b8b6cf0bf8916129be1fb86189ea79/docs/Weitental2/Tests31/Chronik-Linux.txt) geprüft, im Kern und im Client ohne Bildausgabe. Das Protokoll enthält den vollständigen Kern- und Clientlauf auf demselben Spielcode. Die Proben belegen Einträge, Belegwerte, Aufschläge und Bedienwege als Zustände, nicht das Erscheinungsbild des Fensters. Die Meldung zum Rangwechsel hat keine eigene Probe. Eine persönliche Bedienung und der Abgleich der Schwellen an langen Spielständen stehen aus.
- BP-021.03 und BP-103.06 sind für [Goldlicht und Dachhaut unter Linux](https://github.com/themakina/Bloom-Prosper/blob/f3db08e5787cfdfd1998c4ff53d9df71e67b57c04873526f83e746a9ead924f3/docs/Weitental2/Tests31/Gartenlicht-Linux.txt) ergänzend geprüft. Die Dachhautprobe belegt den Aufbau der Schieferdeckung, nicht ihr Erscheinungsbild. BP-103.03 hat für die warme Pfützenspiegelung keinen eigenen Nachweis. Die Sichtprüfung auf einer Grafikkarte steht aus.
- BP-136.07 bis BP-136.09 sind für [Einstieg und Hofaufbau unter Linux](https://github.com/themakina/Bloom-Prosper/blob/f35583210c6193def1981bc2600660082510e5e30816cb2d0baffbf3d806fe5a/docs/Weitental2/Tests31/Hofaufbau-Linux.txt) ergänzend geprüft, im Kern und im Client ohne Bildausgabe. Das Protokoll enthält den vollständigen Kern- und Clientlauf und alle Hilfeziele auf demselben Spielcode. BP-137.01 stützt sich für entfallende Karten und gelesene Rückmeldungen auf die beiden Zeilen zum ersten Verkauf. Die Clientprobe klickt nur markierte Ziele an, bis zum ersten Verkauf und weiter bis zum laufenden Hof. Sie belegt nicht, dass ein Mensch die Markierung bemerkt und versteht. Die drei Ziele des Hofaufbaus sind Spielannahmen. Die Probe mit einer Person ohne Vorwissen steht aus.
- BP-104.01 bis BP-104.05 sind für [Musik, Geräuschkulisse und Tonregler unter Linux](https://github.com/themakina/Bloom-Prosper/blob/65a676aa297b038e9ea3fa018c5c0fa4fe6444f82e4c9f3937167b022efb47e1/docs/Weitental2/Tests31/Klangmessung-Linux.txt) ergänzend geprüft, im vollständigen Kernlauf und im vollständigen Clientlauf ohne Bild- und Tonausgabe. Die Proben belegen Noten, Pegel, Schleifen, Hörwerte und Abläufe als Zustände und Messwerte, nicht den Höreindruck. Am Mischpult gemessen ist der Weg eines Ortes mit einem tiefen und einem hohen Prüfton, nicht jeder einzelne Klang. Die Hörprobe mit Lautsprechern und Kopfhörern steht aus.
- BP-134.03, BP-134.04 und BP-021.09 sind für [Handgriffe am Objekt, Personenkarte und Pause unter Linux](https://github.com/themakina/Bloom-Prosper/blob/cc1546c6660de208ba88c4c853a63a6d01e1e4cb107870a6c637cff57d2a0ee0/docs/Weitental2/Tests31/Handgriffe-Linux.txt) ergänzend geprüft, im Kern und im Client ohne Bildausgabe. Die Kernprobe vergleicht jede Vorschau mit dem ausgeführten Handgriff. Die Clientprobe belegt Lage, Text und Klickflächen des Menüs und die Sitzhaltung als Messwerte, nicht ihr Erscheinungsbild. Eine echte Maus und die persönliche Bedienung stehen aus.
- BP-103.07, BP-042.04, BP-032.14, BP-066.01, BP-066.02 und BP-091.03 sind für die [Wirkungskette Trockenheit unter Linux](https://github.com/themakina/Bloom-Prosper/blob/f1656a60fbc641d8467bb901e1fdd63285f3da27beb29b56d0e3bb748d7c9d0b/docs/Weitental2/Tests31/Wirkungskette-Linux.txt) geprüft, im Kern und im Client ohne Bildausgabe. Das Protokoll enthält den vollständigen Kern- und Clientlauf auf demselben Spielcode, weil die Regel Trockenperioden in der Voreinstellung auf Leicht steht. Die Proben belegen Brunnenmenge, Verdunstung, Lieferung, Ernteeinbußen, Preise, Gebote und Vertrauen als Rechenwerte über zwei Spieljahre, nicht die Verständlichkeit des Fensters. Die Spielbalance ist nur für einen täglich gepflegten Hof gemessen. Die persönliche Probe einer Trockenperiode steht aus.
- BP-035.01 und BP-006.01 enthalten technische Grafikproben. BP-117.06 führt Bildzeiten und Ortswechsel auf dem Legion 5, BP-118.01 den Neustart der Windows-EXE. Die Teilproben ersetzen keine Sichtprüfung oder persönliche Bedienung. Die historischen Qualitätsnotizen bleiben beim damaligen Stand.

- Fünf doppelte Verweise in BP-031, 091, 102, 104 und 117 entfernt. Drei verschobene Validierungsverweise unter BP-083 und 111 führen zu SnapshotRules. Sieben wiederverwendete Protokollzeilen werden über Schlüssel referenziert. Die Landhausprobe liegt in CameraChecks.
- BP-007 enthält aktive Finanzregeln. Das vollständige Regelprofil bleibt offen. BP-010, 050 und 060 führen zu echten Clientproben. BP-062 unterscheidet Abholung, beauftragten Weg, Bauplatz und künftigen Fuhrpark. BP-065 trennt den Verkauf am Hof vom Einkauf beim Händler. BP-117 trennt Wegezeiten, Monitor, Teilversuche und Gesamtwelt.
- Frühere Sicht-, Klang- und Bedienhinweise sind keine aktuelle Abnahme. Die letzte Spalte der Qualitätsquelle beschreibt Altnotizen. Der Bericht aus 0.2.0.18 bleibt im Versionsverlauf verfügbar. Hinweise auf die alte SHA-1-Hauptlinie beziehen sich auf das archivierte Bundle.
- Eine vollständige Zahl unregistrierter Mechaniken lässt sich aus einem Symbolvergleich nicht ermitteln. Die gezählten Teilfunktionen strukturieren vorhandene und geplante Arbeit. Sie zählen keine neuen Spielfunktionen. Ohne eigene Ebene bleiben Hauptthemen Sammelprüfstellen. Weitere Fehler, semantische Überschneidungen sowie körperliche Eingabe, Grafik, Ton und Spielspaß sind offen.

## Zusammenhängende Spielabläufe

| Ablauf | Aussage der Probe | Grenze und Arbeitsauftrag |
|---|---|---|
| Wasserbuch, Salz, Ernte, Preis | BP-043.01–03 und BP-039.02 prüfen Teilmengen, Belastung, Güte und Erlös in getrennten Versuchen. | Kosten und Folgeernten auf derselben Fläche mit wechselnden Käufern verbinden. |
| Regal, Kasse, Rampe, Lager, Beet | BP-065.04–09, BP-062.01 und BP-032.01 führen von der Warenaufnahme bis zur Nutzung. LISTE 3D enthält Zwischenstopp und Laden. | Die Lagerkonkurrenz mit einem weiteren Fachmarktkunden fehlt. |
| Ausbildung, Auftrag, Werkzeug und Lohn | BP-025.01 bis BP-025.05 führen von der Einstellung über Schicht, Qualifikation und Gerätereservierung bis zur einmaligen Lohnbuchung. Die Verkaufshilfe BP-057 bleibt eine eigene Teilstrecke. | Stallarbeit, Verkauf und Transport durch Angestellte fehlen (BP-025.06 und BP-025.07). Lohnkosten je Kultur stehen noch nicht in der Betriebsrechnung. |
| Raten und Wiederaufbau | Hofkasse, Rückstand, Stundung und Bauteilverkauf greifen ineinander. | BP-072.04 und die regionale Übernahme bleiben offen. |

## 47 gleichlautende Texte mit verschiedenem Altstatus

Die Suche vereinheitlicht Großschreibung, Leerraum und Satzzeichen. Die ursprünglichen Texte bleiben im Archiv. Unterschiedliche Kontexte werden nicht automatisch vereinigt. [Entscheidungen](docs/Hofgarten/Konflikte.psv)

| Wortlaut | Quelle und Altstatus | Thema | Entscheidung |
| --- | --- | --- | --- |
| **Maximale spielerische Tiefe bei minimalem Spielzwang.** | G02-0041 · Teilweise implementiert<br>E01-0027 · Implementiert | BP-002 | Spielprinzip. Der alte Status sagt nichts über Langzeitmotivation aus. |
| Mehrere unabhängige Spielstände. | G04-0098 · Getestet<br>E47-1532 · Implementiert | BP-110 | Getrennte Speicherplätze sind im 3D-Client geprüft. Unbegrenzte Profile sind damit nicht zugesagt. |
| Automatische Speicherung. | G04-0099 · Getestet<br>E10-0305 · Implementiert | BP-110 | Automatische Sicherung und manuelles Speichern getrennt im Ablauf prüfen. |
| Pflanzen pflegen. | G07-0167 · Geplant<br>E22-0690 · Implementiert | BP-032 | Pflege ist ein Sammelbegriff. Saat, Gießen, Düngen, Jäten und Ernten einzeln betrachten. |
| Diagonale Beete. | G07-0187 · Getestet<br>E14-0437 · Implementiert<br>E50-1650 · Getestet | BP-030 | Gezeichnete Konturen belegen keine diagonale Ausrichtung einzelner Pflanzen. |
| Botanik-Almanach. | G08-0207 · Geplant<br>G35-1058 · Teilweise implementiert | BP-037 | Die frühere Ansicht ersetzt keine durchsuchbare 3D-Enzyklopädie. |
| Wasserbedarf. | G08-0238 · Geplant<br>G29-0901 · Teilweise implementiert | BP-038, BP-103 | Vererbbares Merkmal einer Sorte und wetterabhängiger Tagesbedarf sind zwei Größen. |
| Marktwert. | G08-0240 · Geplant<br>G15-0439 · Implementiert | BP-038, BP-066 | Genetischer Marktwert und Bewertung eines konkreten Handelsguts getrennt lassen. |
| Bodenfruchtbarkeit. | G09-0250 · Teilweise implementiert<br>E24-0761 · Geplant | BP-040 | Daten der Bodenkarte und wirksame Bodenentwicklung im gleichen Themenbereich prüfen. |
| Fruchtfolge. | G09-0263 · Implementiert<br>G41-1259 · Implementiert<br>E50-1665 · Getestet | BP-040 | Phasenplan und Anbauregel gemeinsam referenzieren. Für die Abnahme zählt die Folge verschiedener Kulturen. |
| Hecken. | G10-0295 · Geplant<br>G11-0319 · Teilweise implementiert | BP-018 | Hecken verbinden Ökologie und Gestaltung. Die Wirkungen einzeln abnehmen. |
| Hühner. | G12-0347 · Teilweise implementiert<br>E26-0810 · Geplant | BP-050, BP-104 | Tierhaltung und Geräuschkulisse haben getrennte Nachweise. |
| Name. | G12-0363 · Teilweise implementiert<br>G24-0715 · Geplant | BP-025, BP-050 | Das Namensfeld eines Tiers ist unabhängig vom Personalstamm. |
| Gesundheit. | G12-0367 · Geplant<br>G29-0905 · Geplant<br>G36-1095 · Teilweise implementiert<br>E12-0370 · Geplant | BP-053, BP-069, BP-103, BP-134 | Tierzustand, Wetterwirkung, Statistik und Pflanzenzustand benötigen getrennte Daten. |
| Automatische Bewässerung. | G14-0418 · Implementiert<br>G34-1021 · Implementiert<br>G38-1153 · Teilweise implementiert | BP-043 | Ein Sensor und ein Wasservorrat decken nur einen Teil der Automatisierung ab. |
| Qualität. | G15-0434 · Getestet<br>G17-0496 · Getestet<br>E37-1178 · Teilweise implementiert | BP-063, BP-066, BP-088 | Chargenqualität, Preisbildung und Vertragsanforderung beschreiben getrennte Prüfungen. |
| Herstellungsverfahren. | G15-0438 · Teilweise implementiert<br>E17-0544 · Geplant | BP-063 | Herstellungsart als Warenmerkmal und als Preisfaktor sind getrennt zu testen. |
| Produktionskosten. | G15-0440 · Teilweise implementiert<br>G19-0582 · Geplant<br>G26-0794 · Geplant | BP-071 | Stückkosten zentral berechnen. Herstellung, Bewertung und Auswertung müssen sich auf dieselbe Rechnung beziehen. |
| Lagerbestände. | G16-0469 · Implementiert<br>E29-0896 · Geplant | BP-063, BP-088 | Ein vorhandener Warenbestand belegt keine Abfrage durch die Welt-KI. |
| Jahreszeiten. | G17-0494 · Getestet<br>G41-1260 · Implementiert<br>E50-1667 · Implementiert | BP-066, BP-103 | Saison als Preisfaktor und Saison als Entwicklungsziel unterscheiden. |
| Wetter. | G17-0495 · Getestet<br>G41-1261 · Teilweise implementiert<br>E29-0882 · Teilweise implementiert<br>E31-0969 · Geplant<br>E50-1666 · Teilweise implementiert | BP-066, BP-088, BP-103 | Preiswirkung, Wettermodell, KI-Kontext und Ereignisbedingung getrennt prüfen. |
| Seltenheit. | G17-0498 · Geplant<br>E17-0541 · Geplant<br>E30-0942 · Teilweise implementiert | BP-063, BP-066, BP-088 | Seltenheit eines Produkts und Gewichtung eines Ereignisses haben unterschiedliche Bedeutungen. |
| Wirtschaftliche Entwicklungen. | G17-0502 · Geplant<br>G30-0929 · Geplant<br>E18-0574 · Teilweise implementiert<br>E29-0884 · Teilweise implementiert | BP-066, BP-087, BP-088 | Preisursache, Ereignis, Zeitungsinhalt und KI-Eingabe brauchen je einen Nachweis. |
| Restaurants. | G18-0539 · Teilweise implementiert<br>G27-0844 · Geplant | BP-058, BP-074 | Eigener Vertrieb und fremde Restaurants im Dorf bleiben eigenständige Fälle. |
| Tierhaltung. | G21-0627 · Geplant<br>G39-1179 · Geplant<br>G41-1262 · Teilweise implementiert<br>E05-0132 · Teilweise implementiert<br>E25-0781 · Geplant<br>E31-0965 · Geplant<br>E50-1669 · Teilweise implementiert | BP-007, BP-052, BP-056, BP-088 | Breiter Oberbegriff für Beruf, System, KI, Phasenplanung und Spielablauf. |
| Handel. | G21-0632 · Geplant<br>E05-0135 · Getestet<br>E31-0972 · Geplant | BP-056, BP-067, BP-088 | Spezialisierung, Modul und KI-Entscheidung getrennt betrachten. |
| Marktpreise. | G29-0906 · Implementiert<br>E41-1313 · Geplant<br>E50-1680 · Getestet | BP-066, BP-082, BP-103 | Wetterwirkung, KI-Kontext und Entwicklungsziel liegen auf verschiedenen Ebenen. |
| Bewässerung. | G31-0952 · Geplant<br>G41-1237 · Getestet<br>E50-1653 · Getestet | BP-039, BP-042 | Forschungsziel, Grundfunktion und Lieferphase sind keine austauschbaren Tests. |
| Aufträge. | G35-1066 · Implementiert<br>E46-1496 · Geplant | BP-088, BP-116 | Almanach und Datenkatalog für Aufträge haben verschiedene Nutzer. |
| Werkzeuge. | G41-1234 · Getestet<br>E23-0723 · Geplant<br>E46-1495 · Geplant<br>E50-1648 · Getestet | BP-023, BP-062, BP-116 | Fortschritt, Bedienung und Datendefinition sind getrennte Abnahmepunkte. |
| Betriebsstatistiken. | G41-1268 · Teilweise implementiert<br>E18-0587 · Geplant | BP-071 | Kennzahlen im Ausbauplan benötigen denselben Zeitraum und dieselbe Datenbasis. |
| Grafikverbesserungen. | G41-1317 · Teilweise implementiert<br>E50-1742 · Geplant | BP-101 | Grafikqualität bleibt offen bis zur visuellen Abnahme. |
| Sounddesign. | G41-1318 · Teilweise implementiert<br>E50-1743 · Geplant | BP-104 | Die Tonwiedergabe erfordert einen Hörtest. Stummer Testbetrieb genügt dafür nicht. |
| Balancing. | G41-1319 · Teilweise implementiert<br>E50-1744 · Geplant | BP-121 | Dauerhafte Qualitätsaufgabe. Mehrere Betriebsstrategien über längere Zeit vergleichen. |
| Behebe erkennbare Fehler. | G42-1347 · Implementiert<br>E51-1763 · Teilweise implementiert | BP-121 | Fehlerbehebung ist eine laufende Vorgabe ohne einmaligen Fertigstatus. |
| Funktionierende Spielmechaniken. | G43-1363 · Implementiert<br>E52-1784 · Teilweise implementiert | BP-121 | Als Qualitätsanforderung führen. Pro Mechanik einen zusammenhängenden Ablauf nachweisen. |
| Keine erzwungene Spezialisierung. | G43-1369 · Teilweise implementiert<br>E47-1529 · Implementiert | BP-002 | Freiheit der Spezialisierung im kleinen und großen Betrieb prüfen. |
| **BloomAndProsper.exe** | E03-0082 · Implementiert<br>E48-1550 · Getestet | BP-118 | Das Exportpaket lässt sich statisch prüfen. Ein Windows-Start braucht eine eigene Abnahme. |
| NPC-KI. | E05-0140 · Teilweise implementiert<br>E25-0787 · Geplant | BP-080 | Native NPC-Logik von den geplanten Strategien und Modellvorschlägen trennen. |
| Ereignis-KI. | E05-0141 · Teilweise implementiert<br>E25-0788 · Geplant | BP-088 | Ereignislogik im älteren Kern separat von der Integration in den 3D-Client führen. |
| Wetter und Klima. | E05-0142 · Teilweise implementiert<br>E25-0785 · Geplant | BP-103 | Darstellung und Klimaeinflüsse unter einem Thema mit getrennten Teilprüfungen führen. |
| Qualitätsanforderungen. | E16-0512 · Geplant<br>E37-1194 · Teilweise implementiert | BP-066, BP-088 | Präferenzen einer Kundengruppe und Annahmekriterium eines Einzelauftrags trennen. |
| Marktberichte. | E18-0564 · Teilweise implementiert<br>E38-1213 · Geplant | BP-087 | Nachricht im bisherigen Kern vorhanden. Ein nutzbarer 3D-Marktbericht bleibt offen. |
| Produktionsstätten. | E29-0895 · Geplant<br>E50-1673 · Teilweise implementiert | BP-070, BP-088 | KI-Wissen über Produktionsstätten belegt weder Bau noch Betrieb. |
| Geschäftsbeziehungen. | E29-0898 · Geplant<br>E34-1073 · Geplant<br>E37-1181 · Teilweise implementiert | BP-086, BP-088 | Wissen, Unternehmensbeziehungen und Vertragsfolgen haben getrennte Zustände. |
| Sichere Rückfallmechanismen. | E41-1337 · Geplant<br>E43-1395 · Teilweise implementiert | BP-082 | Die Modellintegration muss bei ungültigen Ergebnissen und Ausfall nativ weiterarbeiten. |
| Produktionsketten. | E46-1501 · Geplant<br>E50-1685 · Teilweise implementiert | BP-070, BP-116 | Datenformat für Rezepte und spielbare Verarbeitungskette gesondert bewerten. |
