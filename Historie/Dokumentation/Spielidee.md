# Frühe Spielidee und Entscheidungen

[Archiv](README.md) · [Master-Konzept](../../docs/Weitental2/MASTER_CONCEPT.md) · [Entwicklungsstandard](../../DEVELOPMENT_STANDARDS.md)

[Entscheidungen der 3D-Entwicklung](#entscheidungen-der-3d-entwicklung) · [Sonnenhof 0.2.0](#spielidee-im-sonnenhof)

## Entscheidungen der 3D-Entwicklung

0.2.0.23 · [Vom Bedarf zur Verwendung](../../docs/Weitental2/MASTER_CONCEPT.md)

0.2.0.19 · [Schaugarten testen](../../docs/Weitental2/GRAFIK.md) ist eine freiwillige Alternative zum Handstart. Ein Blick auf Beetboden und Ufer unterstützt die Orientierung. Für Entscheidungen gelten die tatsächlichen Werte im Inspektor.

0.2.0.18 · Bei [Frische und Absatz](../../docs/Weitental2/FRISCHE.md) entscheidet der Spieler zwischen kurzer Tour, hoher Zahlung, Lagerung und Verarbeitung. Erst an der Tür wechselt das Geld den Besitzer. Eine Erinnerung verpflichtet zu keinem Auftrag. Der Hof beginnt manuell.

### Entscheidungen vom 15. Dezember 2026 · 0.2.0.23

| Entscheidung | Grund und Folge |
|---|---|
| 0.2.0.23 · Erst Menge, dann Regalfolge | Wenn das Geld oder der Platz nicht reicht, haben frühe Listeneinträge Vorrang. Die räumliche Lage verändert die Auswahl nicht. |
| 0.2.0.23 · Kasse bleibt ein eigener Schritt | Eine Stornierung auf halbem Weg lässt die entnommene Ware im Wagen. Geld und Eigentum wechseln erst bei Bestätigung. |
| 0.2.0.23 · Ausgelassene Lernschritte | Überspringen hält die Sandbox offen. Die Hilfe unterscheidet ausgelassene Schritte von nachgewiesenen Aktionen. |
| Eine bezahlte Sammelbestellung am Dorfplatz | Ein gemeinsamer Beleg erlaubt Teilladungen und eine eindeutige Wiederaufnahme. Die nächste Bestellung wird erst nach Abschluss verfügbar. Eine bloße Liste blockiert keinen Bestand. |
| Manuelle Abholung oder vorhandene Hilfe | Laufzeit, Menge, Gewicht und Volumen machen Ausrüstung und Sammelwege spürbar. Der Handstart bleibt ohne Fahrzeug spielbar. |
| Einzelne Schalter als Arbeitsziele | Zugang, Weg und Dauer gelten auch für die Bedienung aus strategischer Entfernung. Die Funktion darf erst nach der Arbeit wechseln. |
| Gesperrte Ware altert weiter | Eine Prüfung verhindert irrtümliche Verwendung. Sie verlängert die Haltbarkeit nicht. |
| Freiwilliges Krisenrisiko | Eine offene Rate lässt Zeit zum Handeln. Erst nach sieben Tagen Rückstand kann bei aktivierter Regel eine Sanierung beginnen. Der geschützte Betrag bewahrt die Handarbeit. Endgültiges Scheitern gibt es nur mit der freiwilligen Regel Betriebsaufgabe, frühestens vier Wochen nach Beginn der Sanierung und erst nach einer Woche ohne Rate. Regionale Insolvenzen sind offen. |
| Originale erhalten | Die Textübernahme ergänzt ausschließlich separate Kopien. Die neue Zuordnung ist ein Entwurfsabgleich und kein Beleg für einen verlorenen Commit. |

### Entscheidungen vom 14. Dezember 2026 · 0.2.0.19

[Master](../../docs/Weitental2/MASTER_CONCEPT.md) · [Historische Entscheidungen](../../docs/Hofgarten/Archiv/Entscheidungen.tsv) · [Register](../../FEATURE_REGISTRY.md)

| Entscheidung | Begründung und Folge |
|---|---|
| Schaugarten nur auf einem freien Speicherplatz | Der natürliche Start mit 32,00 € bleibt erhalten. Ein separat erspielter Hof erlaubt den direkten Blick auf eine fortgeschrittene Anlage. Auch dort gelten Preise, Ernte und Pflege. |
| Vier umschaltbare Profile, zunächst Mittel und Compatibility | Dem positiven persönlichen Spieltest stehen keine Gerätemessungen gegenüber. Die Vulkan-Versuche wichen auf OpenGL aus. Ein Wechsel wird erst nach einer gültigen Gegenprobe erwogen. |
| Sichtbare Feuchte aus tatsächlichen Beeten | Wiederverwendete Materialstufen begrenzen die Zahl der Varianten. Gießbedarf, Beschattung und Ernte bleiben unabhängig von Sichtweite, Schattenkarte und Dekorationsdichte. |
| Sicherungsstand mit Vorschau und Kopie | Der letzte unterschiedliche Stand bleibt erhalten. Änderungen seit der Vorschau und belegte Ziele erfordern eine erneute Auswahl. Schreibfehler dürfen keinen erzwungenen Hofwechsel auslösen. |
| Vergleichsstand des Labors explizit binden | Die vollständigen Langzeitläufe der Vorversion bleiben datiert. Neue Stichproben werden anhand dieser Eingaben geprüft. Der Wechsel der Versionsnummer allein reicht nicht aus, um Messungen umzudatieren. |
| 71 Qualitätsabschnitte an bestehende Themen binden | Ein zusätzliches Prüfkriterium erhöht keinen Fortschrittswert. Neue Kennzahlen bleiben von fachlicher und menschlicher Abnahme getrennt. |

## Spielidee im Sonnenhof

Das langfristige Spiel ist eine deutschsprachige, vollständig lokale Einzelspieler-Sandbox für Windows x64. Die Regel „Maximale spielerische Tiefe bei minimalem Spielzwang“ gilt für den gesamten [Masterauftrag](../../Bloom-Prosper-Masterauftrag.md). Ein Tag lässt sich frei verlängern. Niemand verliert den Hof, weil eine Gelegenheit verstreicht.

![Sonnenhof in der exportierten Desktopfassung](../../docs/Sonnenhof-0.2.0.png)

### Fünf Säulen

| Säule | Einstieg im Sonnenhof | Ziel |
| --- | --- | --- |
| Bloom Botany | Acht Arten, Nachernte und Pflanzeninspektor | Saatgutbank, Genetik, Forschung und eigene Sorten |
| Bloom Economy | Anbau, Verkauf, Marktverlauf, Einmachen, Lieferungen | Haushalte, Konkurrenten, Verträge und eigene Marken |
| Bloom Intelligence | Zustandsabhängige Anfragen, Chronik und Tageszeitung | Lokale Entscheidungen, Gedächtnis und verzweigte Geschichten |
| Bloom Ecology | Bodenentzug, Feuchte, Wetter und Fruchtfolge | Bestäuber, Kreisläufe, Mikroklima und Biodiversität |
| Bloom Creative | Gerade und diagonale Gruppen frei gestalten | Landschaftsbau, kombinierbare Gartenstile und Schaugärten |

### Ein Morgen voller Entscheidungen

Zwei Tomatenpflanzen liefern am ersten Morgen vier Tomaten. Wer sofort Geld braucht, verkauft sie direkt. Mit 90 Münzen Anfangsinvestition lassen sich drei davon über Nacht zu Soße verarbeiten. Die letzte Tomate kann einen Käufer interessieren. Emil meldet sich nur, wenn der Vorrat zu seinen Wünschen passt, sein Budget ausreicht und er keine Pause zwischen Anfragen einhalten muss. Der Spieler kann trotzdem am Markt verkaufen. Beim Liefern wird der Bestand erneut geprüft.

Die Bäuerin bewegt sich zum Feld und arbeitet dort. Das Planen kostet nichts. Eine Handlung verändert das Inventar erst nach erfolgreicher Prüfung am Ziel. Die Arbeitsfolge zeigt aktive und wartende Aufgaben. „Zuerst“ priorisiert eine Aufgabe, „Streichen“ entfernt sie. Während geöffneter Menüs ruht die Feldarbeit. Der Tagesabschluss wartet auf die verbleibenden Handgriffe.

### Gestalten und pflegen

Das lokale Raster orientiert sich am ersten Feld. In beiden Winkeln lassen sich Rechtecke ziehen. Die Vorschau berücksichtigt Geld und Aufträge. Bei einer neuen Fläche entfallen ungültige Zellen. Bei einer Verschiebung bleibt die gesamte Gruppe am bisherigen Platz, wenn ein Teil nicht passt. Rückgängig wirkt am selben Tag und nimmt beim Versetzen nur Koordinaten zurück.

In der Bodenkarte zeigen Zahlen den Wasserstand oder den niedrigsten Nährstoff. Der Inspektor zeigt Pflanzenfamilie, lateinischen Namen, Bedarf, Reife, den Ertrag pro Ernte und die momentan erwartete Qualität. Eine Vormerkung prüft die verbleibenden Ernten des aktuellen Bestands mit. Ein späterer Familienwechsel kann die Qualität verbessern. Ein blaues Tropfensymbol kennzeichnet Bewässerungsbedarf. Reife Pflanzen bleiben stehen.

### Spielregeln und Rückmeldung

Restfeuchte, Bodenentzug, Unkraut, Kraft, Markt und Kalender sind einstellbar. Der manuelle Tag wartet am Abend auf die Bestätigung. Pausieren und die drei Geschwindigkeiten verändern die Dauer der Bedienung. Ernten, Eier, Produktion, Preisanpassungen und Anfragen hängen am Tageswechsel oder an einer tatsächlich erledigten Handlung. Guthaben, Waren und Zeit gehen beim Öffnen einer Zeitung nicht verloren.

Das Hofbuch enthält den Pflanzenkatalog und die jüngsten Tagesabschlüsse. Die Bilanz zeigt die vereinnahmten und ausgegebenen Münzen, den Saldo, Erntemengen und Ereignisse. Eine verkaufsfertige Produktion bleibt bis zur Abholung in der Küche. Bei Platzmangel wird keine Ware verworfen. Das gemeinsame Nest fasst sechs Eier.

![Talbote mit einer Anfrage nach der Tomatenernte](../../docs/Talbote-0.2.0.png)

Die Zeitung berichtet über den letzten Abschluss. Neue Anfragen sind freiwillig. Der Entscheidungsreiter zeigt abgelehnte Kandidaten, Gewichte und die Möglichkeit, dass keine Anfrage entsteht. Detaillierte Langzeitplanung der Dorfbewohner und autonome Betriebe bleiben eigene Ausbauschritte. Der [Projektstand](../../PROJECT_STATUS.md) nennt die übrigen Grenzen.
