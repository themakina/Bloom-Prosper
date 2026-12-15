# Weitental 1 – Prüfregister und Migration

> Historischer Stand Weitental 1. [Aktuelle Version und Spielanleitung](../../WEITENTAL.md).

[Master und Reihenfolge](MASTER_CONCEPT.md) · [Mechanik und Kosten](ARCHITECTURE.md) · [Testbelege](TESTING.md)

Die IDs verweisen auf das hier vorliegende [Register 0.2.0 mit 2.226 Einträgen](../../FEATURE_REGISTRY-0.2.0.md). Seine ursprünglichen Texte und Status bleiben dem damaligen Stand zugeordnet. „Folgeauftrag“ markiert zusätzliche Nutzeranforderungen, für die keine gesicherte ID der Alpha-Fassung vorlag. Die Tabelle ist ein Änderungsnachweis für diesen Zweig. Sie ersetzt weder den Gesamtaudit noch die fehlenden 2.849 Quellanforderungen der späteren Fassung. Ungeprüfte Einträge erhalten keinen neuen Status.

Alle Tests unten liefen automatisiert unter Linux. „Bild“ bezeichnet eine intern kontrollierte Ansicht, „UI“ eine reproduzierte Eingabe im Godot-Client. Die Funktionsfälle beziehen sich auf die angegebene Teilmechanik. **Bei allen Zeilen bleiben Windows-Spieltest, Freigabe auf Referenzhardware und menschliche Abnahme offen.**

| Bezug | Spielerzweck und Abnahme | Umsetzung | Nachweis | Grenze und nächste Prüfung |
| --- | --- | --- | --- | --- |
| G05-0115, manueller Start | Selbst aufbauen. 32 €, sechs Saatportionen, eigenes Haus und Brunnen. Keine vorgefertigten Beete und keine kostenlosen Maschinen | Valley.Create, spielbar | PlayTests, Playthrough, UI und Bild | P1. Mehrere Ausgangsformen statt festem Heimstandort |
| G26-0810, zusammenhängende Welt | Angrenzendes Land aus Einnahmen erwerben. Bäume wechseln den Besitzer. Die Gemeinde bleibt getrennt | Valley, teilweise | PlayTests, Dorfansicht | P1. Weitere Grundstücksformen. Pacht und Streaming offen |
| G11-0318, freie Bauplätze | Türen und laufende Wege bleiben erreichbar. Gebäude, Zäune und Boden dürfen sich nicht unerlaubt überlagern | Valley.CheckSite, WayMap, Planner, teilweise | WayTests, PlayTests, Bild | P1. Tore, Kurven und kontinuierliche Ausrichtung fehlen |
| G06-0138, G06-0145, G06-0146 | Aufträge steuern, pausieren und freiwillig abschließen | Main, Activity, spielbar | Playthrough, PlayTests | P1. Bediengefühl und Bildratenwechsel prüfen |
| G07-0164, G09-0252, G11-0321, G14-0411, G14-0422 | Wasser holen oder investieren. Leere Kanne, knapper Tank und Reichweite müssen Folgen haben | Irrigation, Activity, teilweise | WaterTests, PlayTests, UI | P1. Eine Station pro Hof. Grundwasser, Leitungsnetz und Evaporation in Litern offen |
| G07-0167, Folgeauftrag Beetgruppen | Freie Zusammenstellung und portionierte Aufträge. Leere Beete nach Ernte nicht irrtümlich gießen | Zone, Activity, spielbar | ZoneTests, PlayTests.ReapBeforeWeeding, UI | P1. Individuelle Pflanzabstände und Konkurrenz aus der Alpha prüfen |
| G07-0172, E21-0662 | Obstwiese als Alternative. Abbruch vor Pflanzung kostet nichts. Bestäubung verändert Stückzahl | Orchard, OrchardTree, teilweise | OrchardTests und UI zur Pflanzung | P2. Nur Apfel. Alterung und Züchtung offen |
| G08-0233, Folgeauftrag Vorräte | Güte und verbleibende Zeit bestimmen die Verkaufsreihenfolge. Verderb entfernt Ware | Activity, ValleyStore, spielbar | OrchardTests, PlayTests, StoreTests | P1. Kühlung und Transportchargen fehlen |
| G05-0128, G18-0538, G18-0553 | Käufer geht zum Hofstand oder trifft den Verkäufer im Dorf. Kein Umsatz vor Ankunft, keine Doppelzahlung | Offer, Ship, Close, spielbar | PlayTests, Playthrough mit Neustart, UI und Bild | P1. Eine Übergabe gleichzeitig. Ein Hofstand ist noch kein Hofladen |
| Folgeauftrag Personal und Transport | Für Zeitersparnis zahlen. Verkauf durch Mira oder größerer Erntekorb | Hire, LoadLimit, teilweise | PlayTests mit sechs bezahlten Marktwegen | P2. Personalwege ab echter Wohnung, Lagerabholung und Verträge |
| G04-0098, Folgeauftrag Name und Löschen | Neustart mit laufendem Verkauf. Name und Erscheinung ändern. Löschen abbrechen und dann gezielt bestätigen | Main, Windows, ValleyStore, spielbar | StoreTests, Playthrough, UI | P0. Fremdformate und gleichzeitiger Betrieb mehrerer Instanzen nicht freigegeben |
| G04-0100, G04-0101 | Alte Höfe unbeschädigt übernehmen | Erhalten im alten Client, im Tal offen | Bloom.Checks nur für Altbestände | P0. Alpha-Quellen und Referenzstände für eine sichere Migration erforderlich |
| G03-0062, G06-0149 | Tageszeit, Wetter, Licht und Bewegung geben Rückmeldung. UI verdeckt das ausgewählte Ziel möglichst wenig | WorldView, WeatherView, Person, FarmAudio, teilweise | Sechs Bildproben, Menü und Beenden automatisiert | P1. Realistische Modelle, Tonabnahme und Display-Stabilität prüfen |

## Übernahmeentscheidungen

| Ausgangsbereich | Entscheidung für Weitental | Schutz vor Verlust |
| --- | --- | --- |
| Farm, Daten, Wetter, Wachstum, Pflege, Markt und Tagesprotokoll | Direkte Referenz auf Bloom.Core. Tal ergänzt räumliche Prüfungen, Apfel und Warenchargen | Kern unverändert, elf alte Prüfgruppen erneut ausgeführt |
| Alte Karte, Eingabe, Kamera, Figuren, Kollision | Aus dem gemeinsamen Weltzustand in 3D abgebildet | Ursprünglicher Client im Quellpaket und Git-Bundle |
| Speicherformat und Versionierung | Neuer isolierter Umschlag für Wege, Bäume, Personen, Zonen und Aufträge | Eigener Speicherort, eigener Reader. Keine Umdeutung alter Daten |
| Hennen, Einkochküche, Verträge, Talbote und weitere ältere Systeme | Im vorhandenen Altprojekt belassen. Im 3D-Spiel hier noch nicht bedienbar | Keine alten Dateien entfernt. Altprüfung gilt nur für den alten Kern |
| Spätere 3D-Alpha, Maschinen, Werkstatt, Studio, KI und weitere Registerstände | Quellvergleich offen. Keine Aussage über den Stand in der Alpha | Entwicklungszweig getrennt halten und neue Anforderungen beim Abgleich auf bestehende IDs abbilden |

## Gefundene Wechselwirkungen

- Der allgemeine Handbefehl konnte nach dem Ernten statt des veralteten Jätens bewässern. Vor Ausführung muss der Zielzustand noch zum Auftrag passen. Reproduktion mit Seed 12.
- Die Erntequalität muss vor dem Leeren des Beets bestimmt werden. Nur eine gelungene Ernte darf eine Charge erzeugen. Das Lager und die Chargen müssen beim Laden übereinstimmen.
- Die Anzeige am Markt folgt der aktiven Lieferung. Ein abgebrochener Handel darf weder Ware am Stand vortäuschen noch Einkommen buchen.
- Wiederholte Löschschaltflächen waren im automatisierten Bedienablauf mehrdeutig. Der Test adressiert den Platz explizit und prüft nach Bestätigung die beiden erhaltenen Profile.
- Die ursprüngliche Godot-Ausgabe konnte trotz einer EXE ohne .NET-Bibliotheken unvollständig sein. Der Build prüft jetzt die beteiligten Assemblies und die Laufzeit. Der Pakettest liest zusätzlich den Inhalt der ZIP.

Künftige Freigaben müssen zu jeder Änderung auch Lebenszyklus, Betriebsmittel, räumliche und zeitliche Voraussetzungen, NPC-Regeln, Alternativen, Fehleranzeige, Speicherverhalten, Folgeeffekte und tatsächlichen Spielnutzen dokumentieren. Eine bestandene automatisierte Probe allein ist keine vollständige Qualitätsabnahme.
