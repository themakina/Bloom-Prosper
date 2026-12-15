# Weitental 1 – Spielkonzept und Roadmap

> Historischer Stand Weitental 1. [Aktuelle Version und Spielanleitung](../../WEITENTAL.md).

[Zum Projekt](../../WEITENTAL.md) · [Prüfregister](FEATURE_REGISTRY.md) · Stand 14.12.2026

**Maximale spielerische Tiefe bei minimalem Spielzwang.** Die strategische 3D-Welt hat für die Weiterentwicklung Vorrang. Frühe Bildschirme, harte Sektorwechsel, eine feste Hofausstattung und die frühere 2D-Perspektive dienen im erhaltenen Altprojekt als Referenz. Die spielerischen Ziele bleiben bestehen.

## Welche Entscheidungen das Spiel jetzt ermöglicht

Der erste Hof umfasst 576 m², Haus, Brunnen, Handgeräte, vier Portionen Radieschen, zwei Portionen Möhren und 32 €. Die ersten Beete legt man auf der Wiese selbst an. Am Anfang stehen weder Automatiken noch Maschinen, Personal, Stallungen, Weiden oder Wirtschaftsgebäude zur Verfügung. Die Ausnahme für einen mittellosen Hof sind zwei Hilfsportionen Radieschen pro Tag. Es gibt keinen erzwungenen Tageswechsel.

Eine breite Reihe verkürzt die Laufwege. Ein aufgeteiltes Beetmuster nutzt Lücken um Gebäude. Mit gespeicherten Gruppen lassen sich auch getrennte Beete gemeinsam bearbeiten. Die Person läuft die Arbeit ab. Zwischen Aufträgen darf man Pause machen oder schneller spielen. Für die Obstwiese konkurriert der Platz zwischen zwei Bäumen mit dem Platzbedarf anderer Anschaffungen.

Frische Ware kann bis zum Verkauf verderben. Am Dorfmarkt beginnen die Verkäufe ohne Investition. Ein eigener Stand spart Wege und gibt einen gerundeten Aufschlag von 10 %. Die Aushilfe kostet 18 € für bis zu vier Verkaufsaufträge an diesem Tag, selbst wenn man die Schicht nicht ausschöpft. Ein Korb für 45 € erhöht die Verkaufsmenge pro Weg von sechs auf 14 Stück. Das eignet sich besonders für viele gleichartige Waren derselben Qualität.

Ein Beet benötigt Wasser. Wege, ein anderer Standort für die Regenstation und ein niedrigerer Schwellwert des Bodenfühlers ändern tatsächlich die Wege oder den Verbrauch. Eine Station kann leer sein. Wer nur wenige Beete pflegt, darf dauerhaft mit der Kanne arbeiten.

## Reihenfolge ab diesem Stand

1. **Bestand zusammenführen.** Alpha-4-Quellen, Inhalte, Tests, Register und Referenzspielstände unverändert sichern. Das bestehende Objekt-, Grundstücks-, Wasser-, Arbeits- und Speicherformat gegen die [Zuordnung](FEATURE_REGISTRY.md) prüfen. Nur die jeweils geeignete Implementierung übernehmen. Keine zweite dauerhaft zu pflegende Grafiklinie. Vor Freigabe müssen alte Spielstände und frühere Mechaniken den jeweiligen Regressionstest bestehen.
2. **Qualität und Spielgefühl.** Frisch entpackten Build auf Windows 11 testen. Körper, Schritte, Handgriffe, überdeckte Ziele, Lücken an Gebäudecken, Schriften, Menüfokus und Audiomischung bei Regen und Nacht prüfen. Eine Marktrunde muss ohne Bedienhinweise verständlich bleiben. Keine größere Karte vor diesem Test. Originalmodelle weiter verfeinern und professionelle Rig- und Materialvarianten samt Lizenz prüfen.
3. **Freiere Welt.** Die oberste Ebene der Simulation soll Saatpositionen, artabhängige Abstände, organische Flächen, Gelände, stufenlose Ausrichtung, Zugänge und gebogene Wege gemeinsam prüfen. Erweiterte Grundstücke behalten ihre Besitzer und Veränderungen beim Entladen. Bestehende Immobilien als eigene Kaufoption. Erst dann schrittweise zusätzliche Orte und Chunk-Streaming.
4. **Lebendige Region.** Reale Warenübergaben am Lager, Lieferungen und zahlungsfähige Betriebe vor autonomen Investitionen. Früher lokaler KI-Versuch mit einem Gespräch, einer typisierten Preisofferte, Kontextspeicher, Zeit- und Speicherbudget, Ablehnungsgrund und nativer Rückfallentscheidung. Core ohne Modell, Enhanced, Advanced und Ultimate optional. llama.cpp, GGUF, CUDA und CPU-/GPU-Mischbetrieb bleiben zu messende Kandidaten. Der Simulationskern entscheidet über jede Buchung.
5. **Ausbau in vollständigen Kreisläufen.** Lagerung und Kühlung, Fischteich und Angelgewässer, sichtbarer Fischverkauf, Tierhaltung und Vermehrung ohne Schweine, tierische Produkte, Verwertung und Handwerk, wetterbedingte Schäden und Vorsorge, Diebstahlrisiko, smarte Licht- und Wasserregeln, Bedürfnisse und gewichtete Eigenschaften der Figuren. Gebrauchtmarkt, Miete und Dienstleistungen als Alternativen zum eigenen Fuhrpark. Erst einen Traktor mit Kauf, Einsatz, Verbrauch, Reparatur und Wiederverkauf prüfen. Später folgen Ernteketten mit Mähdrescher und Transport.
6. **Langfristige Ziele.** Produktionsketten, Genetik, Ökologie, Tourismus, Personal, Forschung, Infrastruktur, Präzisionslandwirtschaft und Betriebsnachfolge mit Bloom Studio, Analytics, Development Center, Chronik und Simulation Lab verbinden. Große Inhaltskataloge, 100.000 Pflanzen und 50 bis 100 Jahre sind Ausbau- und Prüfziele. Es gibt keine Hochrechnung des Gesamtfortschritts aus diesem Teilstand.

Jede neue Mechanik braucht eine überprüfbare Entscheidung, Voraussetzungen, Kosten, Lebenszyklus und eine Alternative. Zu jedem Erfolgsfall kommen Abbruch, Mangel, Wiederherstellung und Wechselwirkungen. Windows-Prüfung, menschliche Spielabnahme und Leistungsmessung bleiben eigene Schritte.
