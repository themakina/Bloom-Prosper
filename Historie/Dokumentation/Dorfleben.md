# Dorfleben und Kaufanfragen im Sonnenhof

[Archiv](README.md) · [Heutige Spielwelt](../../docs/Entwicklung/Spielwelt.md) · [Angebote im aktuellen Kern](../../native/TalCore/NeighbourBid.cs)

Diese Regeln beschreiben die 2D-Ausgabe 0.2.0. Uhr, Preise und Käuferbudgets gehören zu diesem Stand.

[Zeit](#welt-und-zeittakte) · [Käufer](#käufer-und-figuren) · [Ablauf](#ereignisse-und-ihre-folgen) · [Gewichtung](#gewichtung-regionaler-kaufanfragen) · [Zufall](#kontrollierter-zufall-und-meldungen) · [Prüfungen](#historische-dorfanfragen-aus-020)

## Tageswechsel im Spielkern

Der folgende Abschnitt beschreibt die ursprünglichen Dorfanfragen. Der damalige Ausblick ist als Entwicklungsentscheidung erhalten.

`IWorldDirector.Step(Game, Report)` bildet den Übergang von der abgeschlossenen Tagesbilanz zur nächsten Ausgabe des Talboten. Die Standardimplementierung im [Kern](../../native/Core/Director.cs) verwendet ausschließlich lokale Spielwerte. Ein Netzwerkzugang und ein Sprachmodell sind für alle Funktionen entbehrlich.

- **Anfragen.** Bei Lagerwaren und frischer Ernte entscheiden Vorlieben, Menge, Budget, Pause und Gewicht, ob jemand eine freiwillige Anfrage stellt.
- **Käuferbudgets.** Ein begrenzter Teil der Ausgaben für Saatgut und Hofbedarf fließt an die Käufer zurück.
- **Tagesnachrichten.** Die Auswahl stützt sich auf Preisänderungen, protokollierte Ereignisse und Wetter.
- **Lieferungen.** Eine erfolgreiche Belieferung wird einmal abgebucht und in der Chronik vermerkt. Die Geschäftsbeziehung beeinflusst die Gewichtung künftiger Anfragen.

Die separate Klasse Region enthält den Zustand des Tals. Sie wird mit dem Hof gespeichert. Nur der Simulationskern verarbeitet verbindliche Lieferungen. Beim Öffnen der Zeitung wird keine neue Auswahl getroffen. Unter J zeigt „Entscheidungen“ die letzte Prüfung.

### Damaliger Ausbauplan

Der nächste Schritt trennt Kandidatenbildung, Bewertungsfunktion und validierte Wirkung für zusätzliche Ereignistypen. Jede vorgeschlagene Wirkung benennt beteiligte IDs, Voraussetzungen, Kosten und Alternativen. Entscheidung und Ausführung prüfen dieselbe Revisionsnummer. Ein veralteter Vorschlag verfällt. Mehrere Regionen erfordern stabile Sortierung, begrenzte Wartelisten und Fernsimulation.

Ein späteres lokales Sprachmodell darf freigegebene Fakten formulieren. Es erhält keine direkte Schreibmöglichkeit für Geld, Waren, Verträge, Preise oder Personen. Strukturierte Vorschläge müssten wie jede andere Absicht erneut durch den Kern. Bei fehlendem Modell, Zeitüberschreitung oder ungültiger Ausgabe bleibt der lokale Vorlagentext verfügbar. Modellwahl, Lizenz, Quantisierung und konkrete Laufzeit sind offen.

## Welt und Zeittakte

| Takt | Systeme |
| --- | --- |
| Bild | Kamera, Figurenbilder, Windeffekt, Licht und grafische Wetterpartikel |
| Physikschritt | Manueller Weg, A*-Route, Blickrichtung und Arbeitsdauer |
| Abgeschlossene Handlung | Geld, Waren, Hofgestaltung, Pflege, Erfahrung und Lieferbeziehung |
| Tagesabschluss | Wachstum, Feuchtigkeit, Nährstoffe, Eier, Küche, Marktdruck, Kalender, Wetter und neue Kontakte |
| Ausdrücklicher Aufruf | Dateien, Profilwechsel, Export, Inspektor und Berichte |

Der Tag beginnt um 08:00 Uhr, spätere Tage um 07:00 Uhr. Pro aktiver Sekunde bei einfachem Tempo vergehen 1,35 Spielminuten. In der manuellen Einstellung bleibt die Uhr um 23:59 Uhr stehen. Die Bäuerin kann weiterarbeiten. Erst die bestätigte Tagesgrenze verändert Produktionsdauer und Wachstum. Das Spiel berechnet bei einem Neustart keine nachträglichen Erträge für reale Abwesenheit.

Eine Spieljahreszeit hat 7, 14 oder 28 Tage. Bei Änderung der Länge bleiben das erreichte Jahr und die Saison erhalten. Eine neue Prognose wird beim Abschluss erzeugt. Die aktuelle Wetterlage beeinflusst Wasser und bestimmte Preise. Die Region besitzt noch keinen eigenen Flächenbestand und keine Konkurrenzhöfe.

Für weitere Standorte sind getrennte Ortszustände und aggregierte Materialflüsse vorgesehen. Sichtbare Transporte und vereinfachte Fernsimulation müssen dieselbe Ware eindeutig zuordnen. Eine entladene Region darf kein zweites Exemplar erzeugen.

## Käufer und Figuren

Die vier Käufer verfügen über feste Interessen und veränderliche Budgets, Pausen und Beziehungen. Das Modell entscheidet einmal am Spielmorgen über mögliche Kontakte. Eigenständige Tagesroutinen, räumliche Bewegungen und konkurrierende Betriebe sind noch offen.

| Käufer | Interesse | Budgetgrenze | Höchstmenge | Pause in Tagen |
| --- | --- | ---: | ---: | ---: |
| Mila, Wiesencafé | Erdbeere, Konfitüre, Ei | 380 | 3 | 5 |
| Johann, Mühle | Radieschen, Salat, Möhre, Kürbis | 300 | 4 | 4 |
| Emil, Gasthaus | Tomate, Soße, Kürbis | 360 | 3 | 4 |
| Lotte, Markt | Lavendel, Sonnenblume | 260 | 3 | 6 |

Die Pause beginnt mit der Anfrage. Eine erfüllte Bestellung erhöht den Beziehungszähler des Käufers. Frühere Lieferungen wirken begrenzt auf Auswahl und Vergütung. Wer wenig einnimmt, verliert keinen Auftrag durch einen künstlichen Malus. Nicht jede Ware findet immer einen besonderen Abnehmer.

Die Hennen Greta und Rosi haben eigene Grafiken, aber noch einen gemeinsamen Zustand. Die Katze und das Küken sind dekorativ. Die Bäuerin bewegt sich über eine echte Arbeitsfolge mit Wegplanung. Sie ist keine autonom wirtschaftende Dorfbewohnerin. Als Nächstes sollen Tiervertrauen, Vorlieben und individuelle Wege aus beobachtbaren Pflegehandlungen entstehen.

## Ereignisse und ihre Folgen

Der erste Ereignistyp ist eine regionale Kaufanfrage. Sie ist vom regulären Auftragsbrett getrennt. Ihre Laufzeit umfasst den Erzeugungstag und die beiden folgenden Tage. Das Verstreichen ist ohne Geld- oder Rufverlust möglich.

1. Beim Tageswechsel läuft eine alte Anfrage gegebenenfalls aus. Der Direktor schreibt den Grund in die Chronik.
2. Er aktualisiert die verfügbaren Käuferbudgets anhand tatsächlich verbuchter Einkäufe.
3. Nur bei freier Anfrage und aktivierter Regel prüft er jede Kombination aus Person und bevorzugter Ware. Vorrat, Budget und persönliche Pause müssen passen.
4. Eine gewichtete Auswahl einschließlich der Möglichkeit „heute nichts“ erzeugt höchstens eine Anfrage. Die Anfrage hält weder Ware noch Geld des Hofs fest.
5. „Jetzt liefern“ prüft ID, Zeit, Budget und verfügbaren Bestand erneut. Zuerst werden die niedrigeren Qualitäten entnommen. Danach erhält der Hof den Erlös und der Käufer wird belastet. Die Anfrage wird geschlossen.
6. Nur die erfolgreiche Lieferung stärkt die Beziehung. Ein erneuter Klick auf dieselbe ID ist wirkungslos.

Beispiel aus dem geprüften Startprofil. Nach dem Einkochen bleibt eine Tomate übrig. Emil meldet sich an Tag 2 und bietet 19 Münzen bis Tag 4. Bei vorherigem Verkauf der letzten Tomate scheitert die Lieferung ohne Buchung. Im geprüften Referenzhof erhöht die Lieferung die Kasse von 217 auf 236 Münzen.

Andere Ereignisarten, Verzweigungen und gemeinsame Folgeketten fehlen noch. Dafür später Ursachen-IDs, Konfliktgruppen, maximale Tiefe, Ablaufzeit und Abbruchgrund speichern. Eine Zeitung darf erst nach erfolgreicher Zustandsänderung über einen Abschluss berichten.

## Gewichtung regionaler Kaufanfragen

Solange eine Anfrage offen ist, geht keine weitere ein. Pro Tag kann höchstens eine neue Anfrage entstehen. Die Menge ist das Minimum aus verfügbarem Vorrat und persönlicher Höchstmenge. Liegt die Auszahlung über dem Budget, fällt der Kandidat für diesen Tag weg.

- **Mila** · Grundgewicht 4 · Preisaufschlag 28 %
- **Johann** · Grundgewicht 5 · Preisaufschlag 23 %
- **Emil** · Grundgewicht 3 · Preisaufschlag 32 %
- **Lotte** · Grundgewicht 3 · Preisaufschlag 35 %

Pro Kandidat erhöhen bis zu drei gerade geerntete Einheiten derselben Ware und bis zu drei erfolgreiche frühere Lieferungen das Gewicht. Vier zusätzliche Lose lassen den Morgen ohne neue Anfrage vergehen. Ohne Kandidaten wird kein Los gezogen. Der Preis ist der aufgerundete aktuelle A-Stückpreis mal Menge mal Aufschlagsfaktor. Jeder erfolgreiche frühere Kontakt mit diesem Käufer erhöht den Aufschlag um einen Prozentpunkt bis maximal zehn zusätzliche Punkte.

Jeder Käufer startet mit seinem definierten Budget. Bei Erfüllung wird der volle Betrag abgezogen. Am Tagesabschluss erhält jeder Käufer höchstens ein Viertel der abgerundeten gemeinsamen Ausgaben für Saatgut und Hofbedarf zurück, begrenzt auf sein Ausgangsbudget. Die Summe der Rückflüsse übersteigt die entsprechenden Hofausgaben nicht. Dieses vereinfachte Modell ist auf Sonderanfragen beschränkt. Regulärer Markt und Auftragsbrett verfügen noch über keine vollständigen Gegenkonten.

Weitere Prüfgrößen sind die Verteilung der Kontakte über Käufer, Leerwochen, Budgeterschöpfung und Erlösunterschiede je Spielweise. Bei dauerhaft einseitigen Ergebnissen zuerst die erreichbaren Kandidaten untersuchen und erst danach Gewichte verändern.

## Kontrollierter Zufall und Meldungen

Der bisherige Zufallsstrom `rng` erzeugt Wetter, Unkraut, reguläre Aufträge und Nachfrage. Der Direktor verwendet ausschließlich `world.seed`. Beide arbeiten mit 32-Bit-Zuständen und derselben Fortschaltung über Multiplikator 1664525 und Summand 1013904223 modulo 2³². Der Anfangswert des Tals leitet sich über eine feste XOR-Maske aus dem Hofseed ab. Beim Import ist dafür der gespeicherte Marktstrom maßgeblich. Alle Zustände werden übernommen.

Die Simulation iteriert die Waren und Käufer in Katalogreihenfolge. Eine Änderung der Reihenfolge kann die Zuordnung eines Loses verändern. Daher müssen Inhaltsänderungen die Kompatibilitätsprüfungen durchlaufen. Kamerabewegungen, Animationen und Menüs verwenden keinen Spielzufall.

Der Talbote wählt die stärkste absolute Änderung eines A-Preises am Tageswechsel, die letzte Produktion, die Anzahl eingesammelter Produkte und die Wetterdaten. Bei gleichen Preisänderungen entscheidet die Reihenfolge der Waren. Ein Bericht ist eine Momentaufnahme. Verkäufe im Tagesverlauf verändern spätere Marktpreise, ohne den bereits erschienenen Morgenbericht umzuschreiben.

Noch offen sind unterschiedliche Schreibstimmen, mehrjährige Rückblicke und eine prozedurale Kartenerzeugung. Für neue Textvarianten stabile Ereignis- und Faktenkennungen mit sprachneutralen Parametern verwenden. Fehlende Fakten müssen zu einer kürzeren Nachricht führen.

## Historische Dorfanfragen aus 0.2.0

Die Testgruppen K8, K10 und K11 stehen in [Program.cs](../../native/Checks/Program.cs). Der Aufruf erfolgt über `dotnet run --project native/Checks -c Release`.

- **K8** beginnt ohne Vorrat. Es darf keine Sonderanfrage entstehen. Nach Einlagerung von Tomaten müssen Ware und Budget bei einer Lieferung genau einmal sinken. Ein zweiter Klick muss den gesamten gespeicherten Zustand unverändert lassen. Die persönliche Pause verhindert den unmittelbaren Folgekontakt.
- **K10** vergleicht bei drei Startwerten einen durchgehenden Verlauf mit einem regelmäßig neu geladenen Verlauf. Wiederholbarkeit, nicht negative Bestände, mindestens eine Lieferung und die Größen der Historien werden geprüft. Die Ergebnisse stehen in [Messprotokoll](Leistung.md#messprotokoll).
- **K11** lädt die tatsächliche Referenzdatei 0.2.0 mit einer offenen Anfrage. Nach dem ersten Klick auf die Liefer-ID sind die letzte Tomate verbraucht und 236 Münzen vorhanden. Ein erneuter Klick wird abgewiesen.
- **Szene** zeigt einen Talboten aus dem realen Spielverlauf. Der Reiter Entscheidungen enthält Kandidaten, Sperrgründe und Losnummer. Ein Wechsel des Reiters erzeugt keinen weiteren Auftrag.

Offen bleiben Auswertungen über hunderte Startwerte, jede Spielweise, Nachfrageeinbrüche, seltene Mehrjahresereignisse und Ausstieg aus längeren Ketten. Gegenwärtig ist nur ein regionaler Ereignistyp vorhanden. Eine statistische Aussage über die Vielfalt späterer Geschichten wäre verfrüht.

## Übergang zur 3D-Welt

0.2.0.18 · [Haushalte](../../docs/Weitental2/ARCHITECTURE.md) vergleichen Frische, Vorlieben, Weg, Bedarf und Etat. Sie verbrauchen aus ihren Vorräten und können Einkäufe verlieren. Berufslohn von außerhalb und regionale Weitergabe von Überschüssen bleiben als solche erkennbar.

0.2.0.19 · [Tageslicht, feuchte Erde und Teichoberfläche](../../docs/Weitental2/GRAFIK.md) leiten sich aus dem Weltzustand ab. Eine geringere Dichte von Wiesendekoration beeinflusst keine Nutzpflanzen.

0.2.0.18 · [Hof, Lager und Dorf](../../docs/Weitental2/ARCHITECTURE.md) teilen eine Uhr. Nach dem Kauf erhält ein Haushalt verderbliche Vorräte. Das Solardach berücksichtigt Wetter und Jahreszeit. Der Kompost reift auch beim Ausruhen. Eine Lieferung darf die gleiche Ware nie zweimal ausgeben.
