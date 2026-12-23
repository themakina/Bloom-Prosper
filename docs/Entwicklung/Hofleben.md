# Das eigene Zuhause in Bloom & Prosper

[Anforderungsregister](../../FEATURE_REGISTRY.md) · [Roadmap](../../ROADMAP.md) · [Spielwelt](Spielwelt.md) · [Gestaltung](Gestaltung.md)

**Planung für Hofleben und Berufe** · Gartenarbeit bleibt allein, manuell und offline möglich. Die folgenden Stufen ordnen den Ausbau innerhalb des Themas. Sie ändern weder die P0-Reihenfolge noch die [priorisierten Spielproben](../Hofgarten/Prioritaeten.psv). Für den Einzelhof gelten weiterhin eine Hoffigur und eine Kasse. Persönliche Ziele, Besuche und Familienentwicklung bleiben freiwillige Erweiterungen zur Prüfung.

## Was bereits vorhanden ist

**Die erste Spielprobe** verbindet das [eigene Haus](../../native/TalCore/HouseFinish.cs) mit dem [Gartentisch](../../native/TalCore/Floristry.cs). Lasur für eine einzelne Wand prüfen und bezahlen, aus einem älteren und zwei frischen Lavendelstielen einen Strauß binden, am Tisch aufstellen und beim Sitzen den Hof speichern. Nach Laden und Tageswechsel bleiben zwei Stiele. Nach dem Zurückholen sind sie einzeln verfügbar. Zum Vergleich einen vollständigen Strauß am Stand verkaufen. [Bedienung](../Weitental2/SPIELTIPPS.md#den-gartentisch-decken-und-das-haus-gestalten) und [technische Probe](../Weitental2/Tests31/Gartenwahl-Linux.txt) zeigen den aktuellen Teilumfang. Die Einladung und das gemeinsame Essen bleiben Vorschläge.

| Bestehender Ablauf | Grenze und Anschluss |
|---|---|
| G11-0329 führt zu BP-018, G22-0648 zu BP-021. [Landschaft, Haus und Dorf](../ENTWICKLUNGSAUFTRAG.md) und [Gartenstile](../ERWEITERUNG_WINDOWS.md) sehen Möbel und Tapeten vor. | Die vorhandenen Module lassen sich ausrichten. Sie bilden noch keinen frei gezeichneten Grundriss mit zwei gestaltbaren Seiten je Wand. |
| [Terrassenmodell](../../native/Tal/Joinery.cs) und [Sitzbewegung](../../native/Tal/SeatMotion.cs) | Je Stuhl lassen sich Sitzfläche und Gestell färben, am Schirm zwei Stofffarben und der Mast. Die gewählten Anstriche und das Schirmmuster gehören zur jeweiligen [Terrasse](../../native/TalCore/ChairFinish.cs). Die [Pause](../../native/TalCore/WorldActions.cs) nutzt den gewählten Sitz in seiner [eigenen Lage](../../native/TalCore/ChairPlacement.cs). Die Stellung am Tisch bleibt für die Rückkehr erhalten. Auf der Wiese haben der Schirm und jeder Stuhl einen eigenen Standort und Winkel. Alte Höfe behalten die ursprünglichen Plätze ohne Neukauf. |
| [Baupläne](../../native/TalCore/Blueprints.cs), [Zugänge](../../native/TalCore/Doorway.cs) und [Baubedarf](../../native/TalCore/BuildingSupply.cs) | Vorhandene Kosten, Wege und Freigaben auch für eigene Entwürfe verwenden. Eine Vorschau reserviert und verbraucht nichts. |
| [Teiche und Fischbestand](../../native/TalCore/Fishing.cs) | Bestehende Fischteiche beim Laden unangetastet lassen. Ein Badebecken braucht eine eigene Wasserbilanz und einen sicheren Ausstieg. BP-043.05 ist als Leitungsnetz geplant. |
| [Alltag](../../native/TalCore/Rest.cs), [Haushalte](../../native/TalCore/Households.cs), [Gedächtnis](../../native/TalCore/BloomMemory.cs) und [Laderegeln](../../native/TalCore/SnapshotRules.cs) | Hunger, Durst, Müdigkeit und Geschäftsvorgänge sind vorhanden. In Entwicklung auf main merken sich Haushalte, Vertragsbetriebe und Angestellte Geschäftsvorgänge mit Gewicht und Verfall ([PeopleMemory](../../native/TalCore/PeopleMemory.cs), BP-083.05). Das Wissen hängt an der Kennung der Person, Freundschaft zählt dort nicht. Eine Haushaltsänderung erfordert stabile Personenkennungen und die Übernahme der bisherigen festen Besetzung. Private Beziehungen dürfen keine Preiszusage ändern. |

## Einzelne Stücke im Hof auswählen

Im Entwicklungsstand öffnen die beiden Stühle, der Schirm, der Tisch und drei bepflanzte Kübel auf einen Klick im Hof jeweils ihre eigene Karte. „Gestalten“ und „Kennzeichen“ beziehen sich auf das gewählte Stück. „Stuhl stellen“ ändert die Lage am Tisch. Mit „Frei stellen“ auf die Wiese wechseln, die Grundfläche ziehen und mit „Platzieren“ bestätigen. „Zur Terrasse“ öffnet die Gruppe. „Zum Tisch“ stellt Stuhl oder Schirm kostenlos zurück. Für den Tisch und die drei Kübel heißt der Befehl „Zurückstellen“. Ein Strauß reist mit dem Tisch mit. Beim Umzug der Terrasse bleiben ausgelagerte Stücke an ihrem Ort. Stelle vor dem Abbau alle Stücke zurück.

**Sitzen und aufstehen · BP-021.06 und BP-021.09.** „Hier sitzen“ gilt für eine Pause. „Als Pausenplatz“ merkt den bevorzugten Stuhl für die Terrasse. Vom Hinweg bis zum Aufstehen bleibt der tatsächlich angesteuerte Sitz belegt. Bei zwei Gartenstühlen mit gemeinsamem Zugang müssen nach dem Laden Sitzrichtung, Zuordnung und verbleibende Zeit stimmen.

**Licht am Beet · BP-018.12 und BP-046.01.** Den Schirm neben ein Beet stellen und die [Standortwerte](../../native/TalCore/Microclimate.cs) am selben Spieltag vergleichen. Auf der Wiese folgen die Lichtwerte dem Dach und seinem Saum. Gefaltet wirft der Stoff am Tisch und auf der Wiese einen schmalen Schatten. Die niedrigeren Möbel der Terrasse wirken weiter. Am Tisch gilt mit offenem Dach wieder das bisherige Höhenmodell der Gruppe. Der Raum für das offene Dach bleibt in beiden Stellungen frei. Sonnensegel bleiben eine Prüfidee.

**Wind am Schirm.** Die Karte vergleicht das Kippmoment bei der örtlichen Böe mit einem vereinfachten Standmoment von 125,568 Nm. Im Spiel ergeben 40 kg Ballast, 9,81 m/s² und 32 cm Hebelarm diesen Wert. Auf der Wiese und am Tisch jeweils offen und gefaltet prüfen. Die Anzeige ist eine Spielhilfe ohne Aussage zur Belastbarkeit echter Schirme. Das Spiel schließt den Schirm nie automatisch und berechnet keinen Sturmschaden.

Als Nächstes für jedes weitere Objekt und jedes nutzbare Teil eine eigene Karte ohne Nummernreiter vorsehen (BP-014.05 und BP-134.05). Zwei gleich benannte Stücke nacheinander öffnen, an einem eine Änderung verwerfen und am anderen übernehmen. Nach dem Laden müssen Name, Lage, Kosten und Nutzung am richtigen Stück bleiben.

## Erste Abnahme im Garten

1. **Einrichtung lösen** · BP-021.06, BP-021.09 und BP-111.01. Eine gedrehte Altterrasse mit aktiver Pause laden. Beide Stühle und den Schirm über ihre eigenen Karten umstellen. Tisch und Terrassenkübel einzeln auswählen, färben und auf die Wiese stellen. Bei einem Tisch mit Blumen prüfen, ob der Weg zum neuen Standort führt. Jedes Stück über seine Karte einlagern und nach Laden über die Hofsuche wieder aufstellen. Für den Umzug der ganzen Terrasse bleibt die gemeinsame Auswahl offen. Bereits vorhandene Stücke kosten nichts.
2. **Gestalten** · BP-018.07–08, BP-101.05 und BP-017.01. An einem der beiden Stühle die Sitzfläche färben. Schirmstoff und Mast getrennt gestalten. Das Muster mit beiden Farben für diesen Hof speichern und am zweiten Schirm laden. Die tatsächlich geänderten Bahnen, den Volant und die übrigen Teile nach einem Umzug prüfen. Am Haus nur den Putz einer Fläche ändern. Vorschau, Pipette und Übertragung auf gleiche Teile zeigen betroffene Instanzen, Verbrauch und Kosten. Abbrechen, erneut öffnen und diesmal genau einmal bezahlen. Holzmaserung und Rahmen bleiben erhalten.
3. **Probesitzen** · BP-134.03 und BP-021.09. Einen Stuhl unter einen Baum stellen, den zweiten an die Wand rücken. Fehlenden Antritt markieren und Platz zum Aufstehen zeigen. Einen besetzten Sitz gegen Verschieben sichern. Nach Laden Position, Farbe, Pause, Kasse und freien Rückweg vergleichen.
4. **Erst bei Freigabe von Besuchen** · BP-058.02–04 und BP-115.02. Die Nachbarin nimmt den freigeräumten Platz ein. Ein gemeinsames Essen verbraucht die Zutaten einmal. Nach Laden bleiben die begründete Erinnerung und die Einzelbenutzung erhalten. Absage, Regen und Abbruch vor und nach dem Essen getrennt prüfen.

Die erste Abnahme endet beim Probesitzen. Einladungen gehören zum späteren Vorschlag. Die Gestaltungsvorlage von BP-017.04 zeigt verfügbare und fehlende Teile. BP-018.09–17, BP-018.04, BP-046.27 und BP-139.01 verbinden Möbel, Licht, Pflanzen und Schmuck mit den vorhandenen Katalogen. Ein Schild dient der Orientierung, eine Liege der Ruhe. Kopierte Dekoration vervielfacht keine Vorteile und erzeugt keine tägliche Pflicht.

## Vom Gartenhaus zum eigenen Grundriss

**In Entwicklung auf main · BP-021.25 bis BP-021.27, BP-014.03, BP-017.07, BP-100.02 und BP-140.01.** Am Landhaus führt **Eigenheim** in den Hausbau. Das [Eigenheim](../Weitental2/SPIELTIPPS.md#wie-baue-ich-ein-eigenes-haus) entsteht aus einem [Grundriss](../../native/TalCore/HousePlan.cs) mit Wandstücken von 1 m. Zwei Räume teilen eine Wand, jede Wandseite trägt ihren eigenen Belag, etwa Fliesen nur auf der Küchenseite. Türen und Fenster sitzen je auf einem Wandstück, das [Wegnetz](../../native/TalCore/WayMap.cs) führt nur durch Türen. [HomeBuilding](../../native/TalCore/HomeBuilding.cs) bucht den Kostenvoranschlag in einem Zug, beim Umbau kostet nur Neues, der Rückbau bringt nichts. Das fertige Haus hält wie die übrigen Häuser Wind ab, beschattet Beete und versiegelt den Boden darunter. Sein Dach folgt in acht Formen dem Grundriss ([HouseRoof](../../native/TalCore/HouseRoof.cs)), Giebelwände tragen den Fassadenbelag, und Regenschatten und Ortsklima rechnen mit seiner Höhe (BP-021.33). Entwurf und Werkzeuge stehen in [HouseTool](../../native/Tal/HouseTool.cs), das Modell in [HouseModel](../../native/Tal/HouseModel.cs), die Proben unter [Hausbau prüfen](../Weitental2/TESTING.md#eigenes-haus-mit-räumen-türen-fenstern-und-belägen).

Noch offen aus dem Plan: Licht und Fluchtweg nach dem Laden vergleichen, abgesenkte Wände weiter zum Wetterschutz zählen, Sonnenstunden am gleichen Vergleichstag nur bei belastbarer Datenlage ausweisen und beim Anbau die betroffenen Beete, Fenster und Wege zeigen. Schirm und Terrasse dürfen denselben Schatten nicht zweimal beitragen. Anschlüsse und Entwässerung mit BP-021.03 prüfen. Erst danach folgen schräge Wände und Innenhöfe (BP-021.30). Treppen, Obergeschosse und Gauben bleiben Optionen (BP-021.31). In Entwicklung auf main stehen Möbel aus einem [Katalog mit 143 Stücken](../../native/TalCore/Einrichtung.psv) mit nutzbarer Vorderseite im Haus, eine zur Wand gedrehte Werkbank bleibt als nicht erreichbar gekennzeichnet, ungenutzte Stücke wandern kostenlos ins Möbellager oder gehen zum halben Katalogpreis an den Möbelhandel zurück (BP-021.28, BP-021.36, BP-021.37, [Wie richte ich mein Haus ein?](../Weitental2/SPIELTIPPS.md#wie-richte-ich-mein-haus-ein)). Ebenfalls in Entwicklung auf main: Im Eigenheim wohnen (BP-021.41). Jeder Raum erhält seine Nutzung aus der erreichbaren Einrichtung, eine offene Wohnküche kocht und liest ohne Trennwand (BP-021.29), und Größe, Tageslicht, Beläge und Wohnschmuck ergeben eine Raumwirkung auf Schlaf und Pausen (BP-021.38). Regeln und Werte stehen in [HomeLife](../../native/TalCore/HomeLife.cs), die Bedienung unter [Wie wohne ich im eigenen Haus?](../Weitental2/SPIELTIPPS.md#wie-wohne-ich-im-eigenen-haus). Die Reihenfolge der weiteren Stufen steht im [Stufenplan der Roadmap](../../ROADMAP.md#wie-baue-ich-mein-eigenes-haus), die Grenzen in [TECHNICAL_DEBT](../../TECHNICAL_DEBT.md).

## Wasser und Freizeit

**BP-018.18–19, BP-014.04, BP-044.17–18, BP-043.05, BP-047.12 und BP-056.01.** Die erste Probe umfasst ein Rechteck von 4 × 3 m bei gleichmäßig 1,20 m Tiefe. Das ergibt 14,4 m³ oder 14.400 l vor Abzug der Einbauten. Nach 3.600 l bleiben 10.800 l. Ohne Zufluss stoppt das Füllen. Abbruch, Umbau und Laden dürfen kein Wasser erzeugen. Bei gemeinsamer Quelle mit den Beeten muss jede Teilmenge in beiden Ansichten stimmen.

Vor dem Bau Treppe und sicheren Rückweg prüfen. Ein gesperrtes oder leeres Becken gewährt keine Erholung. Aufbereitetes Wasser bleibt vom Gießen getrennt. Danach folgen freie Formen, Beleuchtung, Abdeckung, Filter, Strom, Regen, Verdunstung, Überlauf und Reinigung. Ein Schwimmteich erhält eine eigene bepflanzte Regenerationszone.

## Menschen, Haushalte und langfristige Ziele

- **BP-055.01 und BP-056.02–07.** Vorlieben, begründete Stimmung mit Dauer, Lieblingsort, Kleidung und ein selbst gewähltes Lebensziel ausprobieren. Gesellige Personen können sich bei Besuch erholen, ruhesuchende beim Lesen. Keine neue ständig sinkende Pflichtanzeige.
- **BP-058.01–06, BP-059.01–04 und BP-083.06.** Freundschaft, Tausch, Hilfe, offene Gärten, Ernteessen und Workshops als freiwillige Versuche. Erreichbare Plätze und private Wege begrenzen Besuche. Nur Beteiligte erinnern sich. Tätigkeit und Abrechnung funktionieren ohne Modell. In Entwicklung auf main gibt es die Freundschaft selbst (BP-058.01, BP-058.15 bis BP-058.17): Plaudern bei echter Begegnung in eigenen Worten jeder Person, mit Dorfleben auch über die stärkste Erinnerung an Geschäfte mit dem Hof (BP-083.05), Geschenke aus dem Hoflager als Eigenverbrauch und Briefe je Stufe. Ein Treffen ändert weder Preise noch Vertrauen. Mahlzeiten, Einladungen und Hilfe zählen noch nicht als gemeinsames Erlebnis.
- **BP-058.18, in Entwicklung auf main.** Auf neuen Höfen folgt jede der vier Personen ihrem eigenen Tagesplan aus [VillageDays](../../native/TalCore/VillageDays.cs): Leon am Marktstand, Hanna im Gasthof, Jonas in der Mühle und mit Mehl unterwegs, Ida im Café, mit Ruhetagen, Wetter, Jahreszeit und Vorrang für Termine und Dorfplan. Figuren und Anzeigen lesen dieselbe Zielwahl, der Plan bucht und speichert nichts. Die Geschichten der Personen erzählt BP-058.19 ([Spieltipp](../Weitental2/SPIELTIPPS.md#wer-ist-wann-wo-im-dorf)).
- **BP-058.19, in Entwicklung auf main.** Jede der vier Personen erzählt beim Plaudern vier aufeinander aufbauende Geschichten in 20 Kapiteln aus [VillageTales](../../native/TalCore/VillageTales.cs) und [Freundschaft.psv](../../native/TalCore/Freundschaft.psv). Welche von 215 Fassungen gilt, entscheidet der Hof: Kundenbuch, Absagen, Geschenke, Ernte, Gläser, Dorfschau, Anlagen, entdeckte Orte und mit Dorfleben die Haltung des Haushalts (BP-083.05) und eingeweihte Dorfprojekte (BP-088.05). 66 Bitten verändern spätere Kapitel, bringen aber nichts ein. Der Spielstand merkt sich nur Fassung und Tag ([Spieltipp](../Weitental2/SPIELTIPPS.md#mit-dem-dorf-freundschaft-schließen)).
- **BP-058.07–11, BP-072.04 und BP-090.04.** Familien, Mitbewohner, Berufswechsel, Alterung, Ruhestand und Hofübergabe setzen geklärtes Eigentum, Zuständigkeiten und einen kompatiblen Spielstand voraus. Ein Verkauf oder eine Übergabe erfolgt nur nach ausdrücklicher Entscheidung. Keine zweite Kasse und kein Verlust bisheriger Hofjahre. Im Entwicklungsstand gibt es die erste Stufe: Unter **Hofkasse → Kassenstand → Hofübergabe** stellt eine Vorschau Leitung, Eigentum, Kasse und Bilanz, Verpflichtungen, Zuständigkeiten und private Mittel gegenüber. Erst die Bestätigung wechselt Name und Figur der Hofleitung. Der Hof bleibt mit Flächen, Personal, Kasse, Kredit und Verträgen derselbe. Die Hofchronik hält die Übergabe mit Tag, beiden Personen und Übergabebilanz fest. Familienmitglieder, Generationen, Beteiligung und Übernahme durch Dritte bauen darauf auf.

## Abgleich der laufenden Entwicklungsaufträge

Die älteren Abschnitte des Hofleben-Auftrags bauen auf den vorhandenen BP-Nummern auf. Die folgenden Beispiele grenzen das bereits Geprüfte von der nächsten Abnahme ab.

| Bereich | Prüffall |
|---|---|
| Preis und Belegung | BP-115.03 und BP-066.07 bleiben vorrangig. Erst dann BP-066.08 und danach BP-081.04. Der pausierte Frostentwurf #109 bleibt separat. |
| Handel und Planung | BP-066.06 warnt bei 10, 10, 10, 40 in Woche zwei. Vor BP-066.10 noch Wetter-, Arbeits- und Transportrisiken prüfen. Bestand, Ernteprognose und Verpflichtungen auch in BP-106.02 und BP-071.09 trennen. |
| Bedienung und Personal | BP-031.02, BP-065.14, BP-111.02, BP-136.07–08 und BP-134.01 am selben Hof prüfen. Für BP-024.08 und BP-079.02 echte Reservierungen und manuelle Entscheidungen erhalten. |
| Pflanzen und Dorf | BP-040.01, BP-041.01, BP-046.06 und BP-103.11 an vergleichbaren Standorten prüfen. BP-066.09 und BP-086.01–03 müssen die Ausgaben beider Seiten erklären. Die Ausbauziele von BP-094.08 folgen den Langzeitkosten. |
| Leistung und KI | BP-117.04 bleibt die Gesamtweltprobe über 50 bis 100 Jahre. Einzelversuche und die [KI-Messungen](KI-Pruefungen.md) ersetzen sie nicht. Für BP-117.06 und BP-101.04 [Ultra+](../Weitental2/GRAFIK.md#rendererentscheidung) mit identischen Spielzuständen vergleichen. |

**Prüfideen ohne Freigabe.** Für Hilfe und Suche die Gruppen Garten, Bauen, Menschen, Betrieb, Handel und Analyse erproben. Bei 1600 × 900 sind 64, 156, 360 und 104 px für Kopfzeile, Navigation, Seitenfenster und Werkzeugleiste Versuchswerte. Trefferlisten bei überlappenden Pflanzen, Feuchtekarte beim Gießen und eigene Spezialisierungen auf kürzere Wege und echte Entscheidungen prüfen. Die Lastfälle mit 10.000 Pflanzen, 100 Mitarbeitern und 1.000 Ladezyklen sind getrennte Versuche. Beim Vergleich zweier Höfe mit acht Personen die Reihenfolge wechseln. Sieben richtige Pflegeentscheidungen, sechs erkannte Vertragslücken und keine unbeabsichtigten Käufe oder Doppelaufträge sind mögliche Ziele. Eine persönliche Abnahme steht aus.

## Lebenssimulation

Die Nummern aus Kapitel 10 dienen der Zuordnung. Offene P0-Arbeit an Belegung und Preisen behält Vorrang. Für wirksame Preisentscheidungen folgt auf BP-066.07 zuerst BP-066.08 und danach BP-081.04. Die weiteren Schritte richten sich nach [Roadmap](../../ROADMAP.md) und Abhängigkeiten. Jede Tätigkeit bleibt freiwillig und nutzt die Zeit, Wege, Bedienung, Buchungen und Speicherregeln des bestehenden Hofs.

### Neun Registeraufträge und ihre Abnahme

Acht bestehende [Teilfunktionen](../Hofgarten/Funktionen.psv) erhalten genauere Prüfaufträge. Drei eigenständige Lücken betreffen den Cafébetrieb, die Zimmerfreigabe und den Bildexport. Die folgenden Proben stehen aus.

| Kapitel und Bezug | Was im Spiel zu prüfen ist |
|---|---|
| 10.1 · Figur · BP-055.01 | Wetterkleidung ist teilweise vorhanden. Frisur, Körpermerkmale, Aussehen und Kleidung frei kombinieren. Beim Gehen, Bücken, Tragen und Sitzen dürfen Haare, Kopfbedeckung und Stoff einander nicht durchdringen. Nach Regenarbeit, Pause und Laden bleiben Identität, Schmutz, passende Kleidung, Werkzeug und getragene Ware erhalten. |
| 10.2 · Regelprofile · BP-007.03 | Freizeit, Wohlbefinden und persönliche Entwicklung im Profil regeln. Beim Wechsel offene Tätigkeiten nachvollziehbar fortführen oder beenden. Erinnerungen und Beziehungen pausieren und unverändert fortsetzen. Einen alten Einzelgarten mit seinen bisherigen Einstellungen mehrere Jahre ohne soziale Pflichttermine führen. Der Wechsel verändert weder Vermögen noch Beziehungen. |
| 10.9 · Haustiere · BP-052.03 | Zuerst den Hund über erlaubte Wege mitführen. Ein geschlossenes Tor stoppt ihn, ein Besuch wird auch nach dem Laden nur einmal gemeldet. Futter, Vertrauen, Ruhe, Betreuung bei Abwesenheit und den Hof ohne Tier prüfen. Hüten setzt eine Tiergruppe voraus, die Katze braucht tatsächlich simulierte Mäuse. Haustiere erzeugen keine Waren oder pauschalen Lagerboni. |
| 10.10 · Weidetiere · BP-052.02 | Vom Schaf auf der Weide über Heu, Wintervorrat, Tränke, Stall und Tierwohl bis zu Schur und Garn alle Mengen verfolgen. Ein zweiter Klick liefert keine weitere Wolle. Wintermangel und den Weg von Mist über Kompost zum Nährstoffeintrag prüfen. Bestehende Hühnerställe bleiben nutzbar. Weitere Arten und Milchverarbeitung folgen danach. |
| 10.11 · Imkerei · BP-052.01 | Zwei betreute Völker teilen eine begrenzte erreichbare Tracht. Volksstärke, Winterruhe und Vorräte prüfen. Die vorhandenen Wildbienen aus BP-046.02 getrennt ausweisen und jeden Besuch einmal zählen. Honig und Wachs bis zur Verarbeitung verfolgen. Eine Kerze aufstellen, verschenken oder verkaufen. Das verbrauchte Wachs fehlt danach im Rohstofflager. |
| 10.12 · Floristik · BP-035.04 | Eigene Blumen aus dem Hofatlas mit Schnittzeit, Güte, Kühlung und Vasenhaltbarkeit je Charge führen. Beim Binden Verpackung und Verwendung wählen. Abbruch, Umbinden und Laden während der Herstellung nach der unten beschriebenen Probe prüfen. |
| 10.14 · Gäste · BP-059.03, neu BP-059.05 und BP-059.06 | Erst einen Workshop oder Café-Nachmittag mit Zeitfenster, erreichbaren Plätzen, Personal und echtem Material erproben. Bei drei Plätzen und zwei Pflanzsets sind zwei Teilnahmen möglich. Ein leerer Platz bringt keinen Umsatz, die letzte Portion geht nur an eine Bestellung. Teilnahme, Einzelverkauf und Verbrauch getrennt buchen. Später Anreise, exklusive Raumbelegung und Abreise prüfen. Erst die Reinigung gibt das Zimmer frei. Nach Laden gibt es weder Doppelbelegung noch eine zweite Erstattung beim Storno. |
| 10.16 · Strom · BP-068.02 | Erzeugung, Speicher und Netzbezug mit Leistung in kW, Energie in kWh und Bezugskosten zeigen. Bei Netzausfall und leerem Speicher stoppen betroffene Pumpen, Kühlung und Gewächshaustechnik. Die gefährdete Lieferung bis zum wärmeren Lager zurückverfolgen. Gegen denselben Ausgangsfall einmal frühzeitig die Pooltechnik abschalten und einmal Ware in freie, versorgte Kühlung umlagern. Jede Kilowattstunde nur einer Quelle zurechnen. |
| 10.17 · Fotomodus · neu BP-107.01 | Aus dem vorhandenen F10-Modus ein Bild auf ausdrücklichen Wunsch lokal und getrennt vom Spielstand speichern. Nach Erfolg, Abbruch und Schreibfehler müssen Kamera, Werkzeug und vorheriger Pausenzustand stimmen. Ein gelöschtes Bild darf den Hof nicht beschädigen. Keine automatische Veröffentlichung oder Ablage in Git. Eine Verknüpfung mit Pflanze, Tier, Familienereignis oder Baufortschritt bleibt optional. |

**Abgleich mit #118.** Fensterbänke und Pergolen liegen bei BP-018.02 und BP-018.04, Garderobe, Fassadenanstrich und Innenputz bei BP-021.11, BP-021.18 und BP-021.19. Für Schnittplanung, Winterheu und Einstreu gelten BP-035.50, BP-052.04 und BP-053.01. Solarertrag, Wechselrichter, Speicher und Pumpen sind in BP-044.05–10, BP-044.13 und BP-044.15 eingeplant. Die spielbare Kühlvorschau BP-068.01 und der geplante Akkuwechsel BP-068.11 decken unterschiedliche Aufgaben ab. Die vollständigen Abläufe oben brauchen eigene Spielproben.

### Neun Vorschläge ohne Freigabe

Die BP-Verweise bezeichnen fachliche Anschlüsse. Erst bei Auswahl eines Vorschlags werden die folgenden Beispiele zu Prüfaufträgen.

| Kapitel und Anschluss | Möglicher Versuch |
|---|---|
| 10.3 · Fähigkeiten · BP-056, BP-025.03, BP-059 | Beim Blumenbinden zählt nur gelungene Arbeit mit echtem Material. Öffnen, Abbrechen und Laden erzeugen keine Erfahrung. Qualifikation, Lernzeit und entgangene Arbeit anzeigen. Eine erfahrene Person kann jemanden anleiten. Beide sind nur für die Unterrichtsdauer belegt. |
| 10.4 · Gleichzeitige Tätigkeiten · BP-024, BP-021.09, BP-056, BP-115.03 | Gespräch und Essen am Tisch anhand von Ort, Aufmerksamkeit, Händen und Objekten erlauben. Gleichzeitiges Wasserholen begründet ablehnen. Zeit und Mahlzeit zählen einmal. Nach Gesprächsabbruch kann die andere Person weiteressen. Nach Laden bleiben keine unnötigen Reservierungen oder doppelten Erholungseffekte. |
| 10.5 · Partnerschaft · BP-058, BP-056, BP-083.03, BP-090.04 | Zwei Erwachsene können Verabredung, Partnerschaft und Einzug annehmen oder ablehnen. Freundschaft bleibt möglich. Eigentum, gemeinsame Mittel, Wohnrecht und Mitarbeit getrennt vereinbaren. Keine automatische Hofübertragung oder Anstellung. Bei einvernehmlicher Trennung beide Auszugsrichtungen und die Rückkehr zum Einzelhaushalt mit vollständiger Ware und laufenden Verträgen prüfen. |
| 10.6 · Generationen · BP-058, BP-056, BP-090.04, BP-038.07 | Altersgerecht gemeinsam säen oder ein Herbarium anlegen. Eine gemeinsam gezüchtete Sorte verbindet Familienchronik und Zuchtbuch. Pflege, Herkunft und Übergabe getrennt nachweisen. Beim Hofwechsel bleibt die züchtende Person erhalten, das Erinnerungsstück hat genau einen Eigentümer und Familienzeit ersetzt keine gebuchte Arbeitskraft. |
| 10.7 · Vereinsleben · BP-005, BP-058, BP-059, BP-088, BP-092 | Einen freiwilligen Saatguttausch mit Ort, Mitgliedern und Wiederholung planen. Schicht, Lieferfrist, Ruhezeit und Wetter berücksichtigen. Nach Verschieben über den Saisonwechsel und Laden gibt es einen Folgetermin. Nur übergebene Setzlinge wechseln den Besitzer. Eine Absage bewegt keine Ware. |
| 10.8 · Nachbarschaft · BP-058.06, BP-083.05, BP-088, BP-092, BP-038.08 | Befristete Bewässerung oder einen Ableger nach Zeit, Bestand und Weg zusagen. Hilfe endet pünktlich, das Geschenk geht einmal ab. Auch ohne sichtbaren Nachbarhof braucht ein späterer Wachstumsbericht ein belegtes Ereignis. Eine Ablehnung lässt Verträge bestehen. |
| 10.13 · Zugang · BP-014, BP-016, BP-021, BP-025.13, BP-059 | Wege für Haushalt, Personal im Dienst, Gäste und Kundschaft vorab anzeigen. Kunden erreichen Hofladen und Gästetoilette, während Schlafzimmer und Lager privat bleiben. Bei Ladenschluss, Dienstende, Umbau und Laden mit belegtem Raum muss ein sicherer Ausgang bleiben. |
| 10.15 · Dorfaufträge · BP-017.04, BP-018, BP-074, BP-088, BP-094 | Auf einer freigegebenen Fläche einen schattigen Sitzplatz für zwei mit freiem Hauszugang planen. Budget, Pflichtziele und Wünsche trennen. Ablehnung lässt Fläche und Kasse unverändert. Nach Annahme die Ausführung prüfen. Eine unzugängliche Bank fällt durch. Leistung und Material getrennt je einmal abrechnen. |
| 10.18 · Sammelalbum · BP-037, BP-093, BP-090, BP-038.01 | In einem historischen Garten eine alte Sorte mit Fundort, Jahreszeit und eigener Beobachtung erfassen. Der Eintrag erzeugt keine Saatportion. Entnahme setzt Erlaubnis voraus. Laden und Wiederbesuch vervielfachen keinen einmaligen Fund. Geht die Sorte am Hof verloren, bleibt die Entdeckung erhalten. |

### Erste gemeinsame Spielprobe nach Freigabe

1. **Schneiden und binden.** Für BP-035.04 zwei frische Schnittblumen und eine ältere auswählen. Schnittzeiten, Resthaltbarkeit und Verpackung festhalten. Einen Entwurf abbrechen und die freien Bestände prüfen. Beim zweiten Versuch während des Bindens speichern und laden. Alle drei Blumen sind genau einmal gebunden. Umbinden verjüngt die ältere Blume nicht.
2. **Aufstellen und laden.** Den Strauß in der Vase auf dem Tisch aus Abschnitt 9 platzieren. Nach dem Laden Materialverbrauch, Standort und verbleibende Haltbarkeit mit dem Zustand vor dem Speichern vergleichen.
3. **Zwei Ausgänge vergleichen.** Aus demselben Spielstand verkaufen oder bei freigegebenen Besuchen verschenken. Der abgegebene Strauß verschwindet vom Tisch. Besitz, Kasse und gegebenenfalls die Erinnerung der Beteiligten je Ausgang prüfen. Ohne Besuchssystem genügen für die erste Probe Vase und Verkauf.
4. **Später einen Kurs erproben.** Bei Freigabe der Vorschläge 10.3 und 10.13 die Lernzeit und Raumfreigabe mit der Teilnehmerabrechnung aus 10.14 verbinden. Prüfen, ob Leitung, Plätze, Material und Einnahmen für denselben Zeitraum zusammenpassen.

## Selbstständig arbeiten und Aufgaben teilen

**Planung, noch keine spielbaren Berufe.** Alle 18 [Berufsprofile](../Hofgarten/Funktionen.psv) können als Nebenberuf beginnen. Ein einzelner Samstagsauftrag lässt die Arbeit von Montag bis Freitag bestehen. Niemand muss dazu den bisherigen Beruf aufgeben, einen Laden bauen oder Personal einstellen. Wer pausiert, sieht offene Zusagen weiter. Bei der Übernahme durch eine andere Person bleiben Erfahrung, Eigentum und Vollmacht getrennt.

### Ein Strauß zum Hochzeitstag

Der Verkauf eines eigenen Straußes ist als erster Teil von BP-035.04 erreichbar. Für die Abnahme des Berufs fehlen insbesondere Verpackung, eigene Vorlagen, Anlass und verbindlicher Kundenauftrag.

1. **Erster Verkauf.** BP-035.04 nutzt den vorhandenen Hofstand. Stiele schneiden, Haltbarkeit, Farbe und Güte prüfen, binden, verpacken und einmal verkaufen. Zwei frische Blumen machen eine dritte ältere Blume nicht wieder frisch. Der erste Verkauf braucht keine Medaille und kein Sprachmodell.
2. **Nach Vorlage binden.** BP-035.54 speichert Form und Stückliste. Sieben freie Zweige reichen für zwei Sträuße mit je drei Zweigen. Eine Vorlage reserviert nichts. Ist die dritte Farbe ausgegangen, braucht der Ersatz die Zustimmung der Kundin. Mit BP-073.02 kann die letzte Vase einzeln oder im Set verkauft werden.
3. **Auftrag prüfen.** BP-074.01 verlangt bis morgen Sonnenblumen, schließt rote Rosen aus und setzt 45 € als Obergrenze. Ein gelbes Band ist erwünscht. Ohne Band darf die Übergabe gelingen, bei 46 € oder einer roten Rose scheitert sie. Bestand, Anzahlung, Restzahlung und Frische einmal unmittelbar nach Zusage und einmal nach Fertigstellung laden und mit dem durchgehenden Ablauf vergleichen.
4. **In andere Arbeiten übertragen.** BP-067.04 prüft dieselbe Auftragsfolge mit Topfpflanze und Gartenpflege. Der erste Auftrag bindet Ware, der zweite Zeit und Zutritt. In allen Fällen nennt der Entwurf die fehlende Menge und bietet eine erreichbare Abhilfe. Bei zwölf Gestecken mit zehn verfügbaren Leihgefäßen müssen vor der Zusage zwei fehlen. Erst eine wirksame Rückgabe macht die Gefäße wieder frei.

### Wie eine Schicht ohne die Spielfigur funktioniert

Unter BP-058.12 und BP-067.03 sind Laden, Werkstatt und Hofstand kombinierbar. Der begehbare Fachmarkt ersetzt keinen eigenen Betrieb. An einem weiteren Standort muss die Ware tatsächlich eintreffen. Die Raumplanung prüft Anschlüsse, Laufwege, Theke, Zugang und private Wohnbereiche. BP-025.03, BP-025.07, BP-025.11 bis BP-025.13 und BP-057 verwenden den bestehenden Dienstplan, die Qualifikationen und die Lohnbuchungen.

- Am Auftrag stehen **Selbst übernehmen**, **Einmal zuweisen** und **Dauerhaft delegieren** zur Auswahl. Frühester Beginn und Schichtkonflikte sind vor der Freigabe sichtbar. Während die Spielfigur erntet, bindet eine Mitarbeiterin drei Sträuße, eine zweite verkauft zwei davon. Nach Ladenschluss und Laden bleiben ein Strauß, zwei Verkäufe und die tatsächlichen Material- und Lohnkosten.
- Personalwechsel erfolgen am nächsten sicheren Arbeitsschritt. Die erste Person wird erst nach der Übergabe frei. Restzeit, bereits verbrauchte Ware und bisherige Arbeit bleiben erhalten. Eine Vertretung braucht die passende Qualifikation und Erlaubnis. Bei Ausfall stehen Eigenübernahme, Terminänderung oder eingeschränkte Öffnung zur Wahl.
- Bei laufender Spielzeit kann eine Schichtleitung ohne die Spielfigur Routineaufgaben verteilen. Übersteigt der Einkauf das Limit, bleibt er offen und die anderen Aufträge laufen weiter. Für Rabatte und Zusagen gelten eigene Grenzen. Dringende Entscheidungen rechtzeitig vorlegen, Routineergebnisse im Tagesabschluss sammeln.
- Am selben Nachmittag kann eine Person nur eine Kasse betreuen. BP-115.03 prüft den Konflikt zwischen Hofcafé und Blumenladen vor der Zusage. Andere Schichtzeiten oder eine bestätigte Vertretung geben die zweite Kasse frei.

### Welche Entscheidung jeder Beruf ergänzt

| Register | Beruf und Spielprobe |
|---|---|
| BP-074.01 | Floristik · einen persönlichen Strauß oder einen Veranstaltungsauftrag mit Leihgefäßen zusagen |
| BP-074.02 | Gärtner in der Gärtnerei – Jungpflanzen auf Bestellung ziehen |
| BP-074.03 | Landschaftsgärtner – Gartenpflege auf fremdem Grund ausführen |
| BP-074.04 | Imker in der Honigmanufaktur – Honig nach Herkunft abfüllen |
| BP-074.05 | Bäcker in der Backstube – Brot für den Öffnungstag planen |
| BP-074.06 | Konditor – eine Torte nach Kundenwunsch liefern |
| BP-074.07 | Gastronom im Restaurant – einen Tisch gemeinsam abrechnen |
| BP-074.08 | Barista im Hofcafé – Getränke vor Ort und zum Mitnehmen anbieten |
| BP-074.09 | Winzer auf dem Weingut – eine Lese auf Saft und Wein aufteilen |
| BP-074.10 | Käser in der Hofkäserei – einen gereiften Laib nach Gewicht verkaufen |
| BP-074.11 | Tischler in der Möbelwerkstatt – einen Maßschrank montieren |
| BP-074.12 | Töpfer im Keramikatelier – eine Vase für die Floristik brennen |
| BP-074.13 | Schneider im Modeatelier – eine Arbeitsschürze anpassen und reparieren |
| BP-074.14 | Seifenhersteller im Naturkosmetikladen – ein duftfreies Set zusammenstellen |
| BP-074.15 | Dekorateur im Veranstaltungsservice – einen Festplatz ausstatten und räumen |
| BP-074.16 | Gemüsehändler im Obst- und Gemüseladen – eine saisonale Abokiste packen |
| BP-074.17 | Tierzüchter – eine nachgezogene Henne verantwortlich vermitteln |
| BP-074.18 | Hotelier in der Landpension – Zimmer und Frühstück getrennt buchen |

### Gemeinsame Bedienung und Abnahme

**Ein Auftrag, ein Kalender.** BP-105, BP-130, BP-131, BP-134, BP-139 und BP-142 prüfen den Einstieg am Objekt. Die Liste beginnt mit heute fälligen Aufträgen, fehlendem Material und abholbereiter Ware. Bei der Gestaltung bleiben Preis, Menge und Frist sichtbar. Farben erscheinen auch als Text. Maus und Tastatur müssen nach dem Abbruch zur bisherigen Auswahl zurückführen. Mehrere Berufe nutzen dieselbe Liste.

**Kosten und Einkommen.** BP-066.05, BP-066.07, BP-071.01, BP-071.02, BP-071.05 und BP-071.06 trennen Kalkulation, tatsächliche Buchung und private Entnahme. Material, Verpackung, Arbeit, Energie und Transport sind aufklappbar. Nur ausgeführte Arbeit bringt der ausführenden Person Erfahrung. BP-094.03 und BP-094.05 erhalten die bisherigen Stammkunden und Auszeichnungen. Die Balanceprobe BP-094.08 soll über drei Jahre je Saison Stand, Blumenladen und Mischbetrieb mit gleichem Start vergleichen. Umsatz, Deckungsbeitrag nach Personalkosten, Arbeitszeit, Verderb, Verpflichtungen und verfügbare Mittel zeigen, ob sich ein Hauptberuf lohnt. Der kleine manuelle Hof bleibt ein eigener Vergleichsfall.

**Bloom Intelligence.** Klassische Regeln tragen den gesamten Auftrag. Budget, Ausschlüsse, Besitz, Bewertung und Geld liegen bei den bestehenden Fachbefehlen. Die optionale Gesprächsvariante nutzt nur zulässige Fakten und Erinnerungen der beteiligten Person. Ein identischer Auftrag muss ohne Modell, mit gültigem Vorschlag, bei Zeitüberschreitung und bei ungültiger Antwort nach derselben Spielerentscheidung zur selben Abnahme und Buchung führen. Die Zuordnung in [KI.psv](../Hofgarten/KI.psv) enthält für die neuen Profile keine aktive Modellaktion.
