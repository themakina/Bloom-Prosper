# Das eigene Zuhause in Bloom & Prosper

[Anforderungsregister](../../FEATURE_REGISTRY.md) · [Roadmap](../../ROADMAP.md) · [Spielwelt](Spielwelt.md) · [Gestaltung](Gestaltung.md)

**Planungsstand nach #118** · Gartenarbeit bleibt allein, manuell und offline möglich. Die folgenden Stufen ordnen den Ausbau innerhalb des Themas. Sie ändern weder die P0-Reihenfolge noch die [priorisierten Spielproben](../Hofgarten/Prioritaeten.psv). Für den Einzelhof gelten weiterhin eine Hoffigur und eine Kasse. Persönliche Ziele, Besuche und Familienentwicklung bleiben freiwillige Erweiterungen zur Prüfung.

## Was bereits vorhanden ist

| Bestehender Ablauf | Grenze und Anschluss |
|---|---|
| G11-0329 führt zu BP-018, G22-0648 zu BP-021. [Landschaft, Haus und Dorf](../ENTWICKLUNGSAUFTRAG.md) und [Gartenstile](../ERWEITERUNG_WINDOWS.md) sehen Möbel und Tapeten vor. | Die vorhandenen Module lassen sich ausrichten. Sie bilden noch keinen frei gezeichneten Grundriss mit zwei gestaltbaren Seiten je Wand. |
| [Terrassenmodell](../../native/Tal/Joinery.cs) und [Sitzbewegung](../../native/Tal/SeatMotion.cs) | Zwei Stühle sind sichtbar. Die [Pause](../../native/TalCore/WorldActions.cs) bezieht sich auf die Terrasse, die Figur nutzt bisher einen festen Sitz. Alte Höfe müssen diesen Platz ohne Neukauf behalten. |
| [Baupläne](../../native/TalCore/Blueprints.cs), [Zugänge](../../native/TalCore/Doorway.cs) und [Baubedarf](../../native/TalCore/BuildingSupply.cs) | Vorhandene Kosten, Wege und Freigaben auch für eigene Entwürfe verwenden. Eine Vorschau reserviert und verbraucht nichts. |
| [Teiche und Fischbestand](../../native/TalCore/Fishing.cs) | Bestehende Fischteiche beim Laden unangetastet lassen. Ein Badebecken braucht eine eigene Wasserbilanz und einen sicheren Ausstieg. BP-043.05 ist als Leitungsnetz geplant. |
| [Alltag](../../native/TalCore/Rest.cs), [Haushalte](../../native/TalCore/Households.cs), [Gedächtnis](../../native/TalCore/BloomMemory.cs) und [Laderegeln](../../native/TalCore/SnapshotRules.cs) | Hunger, Durst, Müdigkeit und Geschäftsvorgänge sind vorhanden. Eine Haushaltsänderung erfordert stabile Personenkennungen und die Übernahme der bisherigen festen Besetzung. Private Beziehungen dürfen keine Preiszusage ändern. |

## Erste Abnahme im Garten

1. **Einrichtung lösen** · BP-021.06, BP-021.09 und BP-111.01. Eine gedrehte Altterrasse mit aktiver Pause laden. Tisch, beide Stühle, Schirm und Kübel einzeln auswählen. Beim Umzug die Einrichtung auf Wunsch mitnehmen. Bereits vorhandene Stücke kosten nichts.
2. **Gestalten** · BP-018.07–08, BP-101.05 und BP-017.01. An einem der beiden Stühle die Sitzfläche färben. Am Haus nur den Putz einer Fläche ändern. Vorschau, Pipette und Übertragung auf gleiche Teile zeigen betroffene Instanzen, Verbrauch und Kosten. Abbrechen, erneut öffnen und diesmal genau einmal bezahlen. Holzmaserung und Rahmen bleiben erhalten.
3. **Probesitzen** · BP-134.03 und BP-021.09. Einen Stuhl unter einen Baum stellen, den zweiten an die Wand rücken. Fehlenden Antritt markieren und Platz zum Aufstehen zeigen. Einen besetzten Sitz gegen Verschieben sichern. Nach Laden Position, Farbe, Pause, Kasse und freien Rückweg vergleichen.
4. **Erst bei Freigabe von Besuchen** · BP-058.02–04 und BP-115.02. Die Nachbarin nimmt den freigeräumten Platz ein. Ein gemeinsames Essen verbraucht die Zutaten einmal. Nach Laden bleiben die begründete Erinnerung und die Einzelbenutzung erhalten. Absage, Regen und Abbruch vor und nach dem Essen getrennt prüfen.

Die erste Abnahme endet beim Probesitzen. Einladungen gehören zum späteren Vorschlag. Die Gestaltungsvorlage von BP-017.04 zeigt verfügbare und fehlende Teile. BP-018.09–17, BP-018.04, BP-046.27 und BP-139.01 verbinden Möbel, Licht, Pflanzen und Schmuck mit den vorhandenen Katalogen. Ein Schild dient der Orientierung, eine Liege der Ruhe. Kopierte Dekoration vervielfacht keine Vorteile und erzeugt keine tägliche Pflicht.

## Vom Gartenhaus zum eigenen Grundriss

**BP-021.02, BP-140.01, BP-021.25–31, BP-014.03, BP-100.02 und BP-017.07.** Zuerst ein ebenerdiges Gartenhaus platzieren, umbauen oder zeichnen. Zwei rechteckige Räume teilen eine Wand. Küchenseite grün, Rückseite cremefarben. Tür versetzen, Wand teilen und nach Laden beide Oberflächen, Kosten, Fenster, Licht, Zugang und Fluchtweg vergleichen. Eine ausgeblendete Wand trägt weiter zum Wetterschutz bei. Rücknahme eines Entwurfs und Rückbau einer fertigen Wand getrennt abrechnen.

Beim Anbau die betroffenen Beete, Fenster und Wege zeigen. Sonnenstunden am gleichen Vergleichstag nur bei belastbarer Datenlage ausweisen. Fertigstellung verändert die Standortwerte. Schirm und Terrasse dürfen denselben Schatten nicht zweimal beitragen. Anschlüsse und Entwässerung mit BP-021.03 prüfen. Erst danach folgen schräge Wände und Innenhöfe. Treppen, Obergeschosse und Gauben bleiben Optionen. In einer offenen Wohnküche bestimmen erreichbare Flächen, Sitzgelegenheiten und Licht die möglichen Tätigkeiten.

## Wasser und Freizeit

**BP-018.18–19, BP-014.04, BP-044.17–18, BP-043.05, BP-047.12 und BP-056.01.** Die erste Probe umfasst ein Rechteck von 4 × 3 m bei gleichmäßig 1,20 m Tiefe. Das ergibt 14,4 m³ oder 14.400 l vor Abzug der Einbauten. Nach 3.600 l bleiben 10.800 l. Ohne Zufluss stoppt das Füllen. Abbruch, Umbau und Laden dürfen kein Wasser erzeugen. Bei gemeinsamer Quelle mit den Beeten muss jede Teilmenge in beiden Ansichten stimmen.

Vor dem Bau Treppe und sicheren Rückweg prüfen. Ein gesperrtes oder leeres Becken gewährt keine Erholung. Aufbereitetes Wasser bleibt vom Gießen getrennt. Danach folgen freie Formen, Beleuchtung, Abdeckung, Filter, Strom, Regen, Verdunstung, Überlauf und Reinigung. Ein Schwimmteich erhält eine eigene bepflanzte Regenerationszone.

## Menschen, Haushalte und langfristige Ziele

- **BP-055.01 und BP-056.02–07.** Vorlieben, begründete Stimmung mit Dauer, Lieblingsort, Kleidung und ein selbst gewähltes Lebensziel ausprobieren. Gesellige Personen können sich bei Besuch erholen, ruhesuchende beim Lesen. Keine neue ständig sinkende Pflichtanzeige.
- **BP-058.01–06, BP-059.01–04 und BP-083.06.** Freundschaft, Tausch, Hilfe, offene Gärten, Ernteessen und Workshops als freiwillige Versuche. Erreichbare Plätze und private Wege begrenzen Besuche. Nur Beteiligte erinnern sich. Tätigkeit und Abrechnung funktionieren ohne Modell.
- **BP-058.07–11, BP-072.04 und BP-090.04.** Familien, Mitbewohner, Berufswechsel, Alterung, Ruhestand und Hofübergabe setzen geklärtes Eigentum, Zuständigkeiten und einen kompatiblen Spielstand voraus. Ein Verkauf oder eine Übergabe erfolgt nur nach ausdrücklicher Entscheidung. Keine zweite Kasse und kein Verlust bisheriger Hofjahre.

## Abgleich der laufenden Entwicklungsaufträge

Die älteren Abschnitte des Hofleben-Auftrags bauen auf den vorhandenen BP-Nummern auf. Die folgenden Beispiele grenzen das bereits Geprüfte von der nächsten Abnahme ab.

| Bereich | Prüffall |
|---|---|
| Preis und Belegung | BP-115.03 und BP-066.07 bleiben vorrangig. Erst dann BP-066.08 und danach BP-081.04. Der pausierte Frostentwurf #109 bleibt separat. |
| Handel und Planung | BP-066.06 prüft Woche zwei der Folge 10, 10, 10, 40 vor Vertragsoptionen in BP-066.10. Bestand, Ernteprognose und Verpflichtungen auch in BP-106.02 und BP-071.09 trennen. |
| Bedienung und Personal | BP-031.02, BP-065.14, BP-111.02, BP-136.07–08 und BP-134.01 am selben Hof prüfen. Für BP-024.08 und BP-079.02 echte Reservierungen und manuelle Entscheidungen erhalten. |
| Pflanzen und Dorf | BP-040.01, BP-041.01, BP-046.06 und BP-103.11 an vergleichbaren Standorten prüfen. BP-066.09 und BP-086.01–03 müssen die Ausgaben beider Seiten erklären. Die Ausbauziele von BP-094.08 folgen den Langzeitkosten. |
| Leistung und KI | BP-117.04 bleibt die Gesamtweltprobe über 50 bis 100 Jahre. Einzelversuche und die [KI-Messungen](KI-Pruefungen.md) ersetzen sie nicht. Für BP-117.06 und BP-101.04 [Ultra+](../Weitental2/GRAFIK.md#rendererentscheidung) mit identischen Spielzuständen vergleichen. |

**Prüfideen ohne Freigabe.** Für Hilfe und Suche die Gruppen Garten, Bauen, Menschen, Betrieb, Handel und Analyse erproben. Bei 1600 × 900 sind 64, 156, 360 und 104 px für Kopfzeile, Navigation, Seitenfenster und Werkzeugleiste Versuchswerte. Trefferlisten bei überlappenden Pflanzen, Feuchtekarte beim Gießen und eigene Spezialisierungen auf kürzere Wege und echte Entscheidungen prüfen. Die Lastfälle mit 10.000 Pflanzen, 100 Mitarbeitern und 1.000 Ladezyklen sind getrennte Versuche. Beim Vergleich zweier Höfe mit acht Personen die Reihenfolge wechseln. Sieben richtige Pflegeentscheidungen, sechs erkannte Vertragslücken und keine unbeabsichtigten Käufe oder Doppelaufträge sind mögliche Ziele. Eine persönliche Abnahme steht aus.
