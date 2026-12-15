> **Historische Fassung** · [Aktuelle Seite](../../ROADMAP.md) · [Archivübersicht](README.md)
>
> Angaben zu Zweigen, Befehlen, Downloads und Prüfergebnissen gelten für die damaligen Stände.

# Roadmap für Windows x64

[Stand 0.2.0.26](../../PROJECT_STATUS.md) · **Nächste Prüfung**. Unbegleiteter Erstverkauf unter Windows und ein fortgeschrittener Hof mit knapper Liquidität, Wasseraufbereitung und Lieferplan. Unklare Zahlen, Rückwege und fehlende Kostenfolgen in BP-130 bis BP-142 nachführen.

[Stand 0.2.0.25](../../PROJECT_STATUS.md) · **Nächster Schwerpunkt nach den Rückwegen und der Kühlplanung.** Mehrere Baustellen sollen dieselben Teile am Hof zuverlässig untereinander aufteilen können. Zwei Entwürfe dürfen denselben Vorrat ansehen. Eine verbindliche Reservierung muss die noch verfügbare Menge für die andere Baustelle mindern und nach Abbruch wieder freigeben. Vor dem Ausbau auf feste Termine und Nachschub mit Lieferzeit die Fälle Teilmenge, Rücktransport, Laden und erneute Bestellung prüfen. BP-017, BP-021, BP-062, BP-131.

Bei der Logistik bleiben komplexe Umwege und die zeitliche Entwicklung von Beständen offen. Die drei Vorschläge prüfen einzelne Änderungen am aktuellen Entwurf. Künftige Warenzugänge und verändertes Wetter über mehrere Tage sind darin nicht enthalten.

[Stand 0.2.0.24](../../PROJECT_STATUS.md) · Als Nächstes Rückwege aus Detailansichten und weitere Sperrgründe in Kühlung und Auslieferung prüfen. Nachschub mit Lieferzeit und vereinbarte Baustellentermine bleiben offen. Materialentwürfe mehrerer Baustellen dürfen denselben Hofbestand nicht gleichzeitig reservieren.

[Priorität 0.2.0.23](../../PROJECT_STATUS.md) · Weitere Sperrgründe in Bau und Produktion direkt mit den fehlenden Voraussetzungen verbinden.

## 0.2.0.21 · Nächste vollständige Spielabläufe

1. **Vom Regal zur Baustelle.** Aus der heutigen Abholung am Dorfplatz modulare Fachmarktzonen mit tatsächlichen Regalplätzen, Lager, Kasse und Verladung entwickeln. Reservieren, Teil- und Terminlieferungen, Baustellenbestände und Materialentnahme auch für größere Projekte verknüpfen. Lose Mengen mit geeigneten Einheiten ergänzen. Gemietete Fahrzeuge, Ladungssicherung und mechanische Verladung über die vorhandenen Transportprüfungen einführen.
2. **Vom Schalter zur Nutzung des Gebäudes.** Gefahrloses Öffnen und Schließen von Toren, Türen und Fenstern mit Zugang, Wegfindung, Bedienzeiten und passender Animation verknüpfen. Regale, Behälter, Werkstatt und Küche mit demselben Bestand, Handarbeit, Sammelaufträgen und optionaler Automatisierung betreiben.
3. **Vom eigenen Erzeugnis zur nächsten Bestellung.** Geprüfte Chargen und echte Nachfrage für Lieferverträge mit dem Markt nutzen. Einkauf, Personal, Lieferanten, Engpässe und Kundengruppen der Betriebe vertiefen. Eigenhandel und Sanierung mit einem zusammenhängenden Hof vereinbaren. Keine Erweiterungspflicht.

Parallel bleiben Speicherschutz, Eingabekomfort, Herkunft und Wasserqualität sowie Windows-Messungen und visuelle Prüfung offen. [Umgesetzter Umfang](../../docs/Weitental2/TESTING.md) · [Register](../../FEATURE_REGISTRY.md)

> 3D · 0.2.0.19 · Als Nächstes den Ressourcenlebenszyklus bei wiederholtem Szenenwechsel und echte Windows-Messungen absichern. Danach Pflanzenformen und Reifestufen mit sichtbarer Handarbeit, Werkzeugkontakt und Kameranähe verbinden. Anschließend modulare Gebäudedetails, Bewohner und landwirtschaftliche Technik auf denselben Spielständen prüfen. [Abhängigkeiten und Risiken](../../TECHNICAL_DEBT.md) · [Prüfaufträge](../../docs/Hofgarten/Qualitaet.psv).

> 3D · 0.2.0.18 · [Jetzt spielbar](../../docs/Weitental2/FRISCHE.md) sind Touren mit Haushaltsbedarf, Lagerwahl und echte Kassenfolgen. Als nächstes [Pflanzorte und Arbeitsflächen](../../docs/Weitental2/MASTER_CONCEPT.md) von der Saat bis zur Erntetour individualisieren. Danach Zwischenlager, Verarbeitung und Belieferung von Betrieben vertiefen.

> Aktueller Stand 0.2.0.18 · [Entwicklungsgrundlage](../../docs/Weitental2/MASTER_CONCEPT.md) · [Migrationsmatrix](../../MIGRATION_MATRIX.md) · [Bestandsschutz](../../BESTANDSSCHUTZ.md)
>
> Für 0.2.0.18 gelten der [Bedienstandard](../../docs/Weitental2/UI_STANDARD.md) und die [Abnahmeliste](../../docs/Weitental2/TESTING.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](../../docs/Weitental2/MASTER_CONCEPT.md) und das [Prüfregister](../../FEATURE_REGISTRY.md).

Die [Erweiterung](../../docs/ERWEITERUNG_WINDOWS.md) hat bei der Plattform und der Phasenfolge Vorrang vor den Abschnitten 4 und 41 des [Grundauftrags](../../docs/ENTWICKLUNGSAUFTRAG.md). Beide Aufträge bleiben im [Register](../../FEATURE_REGISTRY.md) einzeln auffindbar. Die Browserfassung ist die eingefrorene Vergleichsbasis. Frühere Aufgaben wie Lagerchargen oder Textauslagerung bleiben eingeplant.

## Als Nächstes · 0.2.1

1. **P0 · Windows-Abnahme.** Einen sauberen Windows-11-x64-Rechner ohne SDK offline starten, den mitgelieferten Test ausführen, anschließend mit Maus und Tastatur spielen. Pfade mit Leerzeichen, Alt-Tab, Vollbild, DPI, Dialoge, echte Lautsprecher und Neustart überprüfen. Den Versionswechsel mit Kopien älterer Spielstände testen.
2. **P0 · Sicherung und Wiederherstellung.** Dritten belegten Platz, Datenträgerfehler, abgebrochene Schreibvorgänge und einen zeitgleichen zweiten Prozess absichern. Eine explizite Wiederherstellungsansicht, Vorschaubilder und ein archiviertes Ersetzen voller Plätze ergänzen. Einen neuen unabhängigen Referenzhof mit offener Anfrage und laufender Küche pflegen.
3. **P1 · Bedienparität.** Suchfeld, Finanzdetails, Kalenderansicht, kontextbezogene Hilfe und frei belegbare Tasten ausbauen. Texte und gespeicherte Meldungen nach stabilen Schlüsseln trennen. Historische Meldungen lesbar halten. Zoom und Bedienung für breite Anzeigen sowie Touch prüfen.
4. **P1 · Lastmessung.** Tagesabschluss, Kompression, Wegfindung, Speicher und Zeit je Bild bei steigender Dichte getrennt messen. Regner nach betroffenen Feldern indizieren, sobald Messungen den Aufwand rechtfertigen. Danach Bestände auf Herkunft, Erntetag, Menge und Qualität umstellen.

## Acht verbindliche Phasen

| Phase | Stand in 0.2.0 | Nächster prüfbarer Meilenstein |
| --- | --- | --- |
| 1 · Native technische Grundlage | Godot .NET, separater C#-Kern, Dateien und Windows-Export vorhanden | Tatsächlicher Windows-Neustart mit identischen Beständen und reparierbarer Sicherung |
| 2 · Spielbarer Garten | Vom Saatgutkauf bis zur Bilanz spielbar | Alle Bedienwege des Referenzhofs abnehmen und bei jeder Version vergleichen |
| 3 · Lebendige Landwirtschaft | Erste Bodenwerte, Wetter, zwei Hennen und Küche | Individuelle Tierzustände, weitere Bodenmerkmale, Bestäuber, Erntelose, Frische und sichtbare Transportwege |
| 4 · Dynamische Wirtschaft | Lokale Preise, Lieferungen, Verarbeitung und erste Käuferbudgets | Preisbildung aus Konsum und Produktion, Vertragsprüfung, Konkurrenz mit eigener Bilanz, Personal und Automatisierung |
| 5 · Bloom Intelligence | Regelbasierte Angebote, Gedächtnis und Zeitung im Tagesabschluss | Unabhängige NPC-Ziele, begrenzte Ereignisketten und regionale Entwicklungen mit erklärbaren Ursachen |
| 6 · Botanik, Forschung und Spezialisierung | Pflanzenbuch als Ausgangspunkt | Züchtung, Stammbäume, Forschung, Saatgutbank, Schaugarten und historische Sorten |
| 7 · Lebendige Spielwelt | Einzelne Lichtung | Wählbare Startregionen, Dorf, Tourismus, Restaurierung, mehrere Betriebe und Großprojekte |
| 8 · Ausbau und Feinschliff | Erste Leistungs- und Langzeittests | Datenpakete, Editoren, zusätzliche Kulturen, Grafik, Audio, optionale lokale Sprach-KI und Installer |

Die bereits spielbaren Teile aus späteren Phasen wurden beim Port erhalten. Die erste Käuferentscheidung prüft die in Phase 1 geforderte Schnittstelle mit einem echten Warenfluss. Ihr Umfang bleibt auf den Sonnenhof beschränkt. Keine Phase gilt allein aufgrund einer vorhandenen Menüseite als abgeschlossen.

## Fortlaufende Prüfungen

Jede Änderung am Kern muss die alten Referenzhöfe gegenprüfen. Bei bewusst geänderten Regeln sind Abweichung, Migration und neue Erwartungswerte festzuhalten. Die offenen Einzelprüfungen von 0.1.1 in Chromium, Firefox, Safari und auf Touchgeräten bleiben als Referenzaufgaben dokumentiert. Die Freigabe der Hauptversion richtet sich künftig nach dem nativen Windows-Test.
