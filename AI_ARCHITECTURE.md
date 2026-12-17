# Bloom Intelligence · Architektur der Spielwelt

[Arbeitsbeginn](PROJECT_STATUS.md) · [Module und Grenzen](native/TalCore/BloomModules.psv) · [Stand je Funktion](docs/Hofgarten/KI.tsv) · [Prüfungen](AI_TESTING.md)

## Aktive 3D-Fassung

[Das Spiel](docs/Weitental2/SPIELTIPPS.md#lokales-sprachmodell-einrichten) funktioniert offline. Das optionale Sprachmodell ist anfangs ausgeschaltet. Die Freigabe je Bereich bestimmt, ob es eine Empfehlung gibt oder eine geprüfte Option auswählen darf. Ein Eintrag im Modulverzeichnis kann auch ein Ausbauziel beschreiben.

- [Bloom Market](native/TalCore/NeighbourBid.cs) verknüpft Gegenangebote mit Haushalten, Preisen und der späteren Übergabe.
- [Bloom Dynamics](native/TalCore/LivingWorld.cs) bezieht Wetter und erreichbare Ziele in die Tagesplanung ein. Die Wegprüfung bleibt im Spielkern.
- [Bloom Botany](native/TalCore/FieldAdvisor.cs) priorisiert Pflege anhand des Bestands. Wasserverbrauch, Wachstum und Ertrag folgen weiter den Simulationsregeln.
- Der [Pflanzenrat](native/TalCore/PlantConsult.cs) ordnet Freitext direkt am Beet den Themen Symptome, Wasser, Pflege, Standort oder Ernte zu. Eindeutige Mengen in Litern oder Millilitern ändern die Vorschau. Die lokale Abfrage erhält geprüfte Angaben zum Thema und die erlaubten Kennungen. Der Fragetext bleibt in der Oberfläche. Bei Unterversorgung enthält `botany.bed` die gewählte Literzahl. Bei ausreichender Feuchte können Jäten, Pflanzenpflege oder Ernte zur Auswahl stehen. `ConfirmPour` und `ConfirmBedWork` prüfen das Angebot vor einem ausdrücklichen Auftrag erneut.
- [Bloom Creative](native/TalCore/SeatDesign.cs) wählt über `creative.seat` aus den vorab geprüften Sitzplätzen. Der Spielkern berücksichtigt kurze Wege, Pflegeaufwand, Licht, Schatten, Preisgrenzen und ausgeschlossene Ausstattung. Kombinierte Wünsche nach Schatten, Licht und Pflaster begrenzen die Auswahl. Die Entfernung folgt begehbaren Zellen vom Haus. Bis zu drei Lagen je Entwurf können durchgesehen werden. `BuildSeat` prüft Standort, Zugang, Kasse und Leuchtenbestand erneut.
- Die [Morgenrunde](native/TalCore/MorningIdeas.cs) bietet unter `priority.morning` bis zu drei Schritte an. Der Kern beachtet auch die Haltbarkeit der konkret reservierbaren Ware und den Rückweg nach der Ernte. Eine Empfehlung darf nur einen angezeigten Schritt nach vorne stellen. Nach der Arbeitsfreigabe bleiben für den laufenden Tag die bevorzugten Ziele in der Oberfläche. Vor jeder Fortsetzung werden die Angebote neu berechnet.

Die drei Gartenhilfen teilen sich den [lokalen Modellzugang](native/TalCore/ModelAdvice.cs). Der Kern stellt die auswählbaren Aktionen zusammen, bevor die Anfrage im Hintergrund startet. [Bloom Intelligence](native/TalCore/LocalReasoning.cs) bekommt nur die für diese Wahl relevanten Fachdaten. Treffen inzwischen geänderte Mengen oder Ziele ein, wird die frühere Auswahl verworfen. Während der Anfrage bleibt die Handbedienung verfügbar.

Die drei neuen Befehle geben Empfehlungen. Die [Bedienung](native/Tal/PlantCounsel.cs) wartet auf keine Antwort. Nach 1,4 Sekunden verwirft sie eine ausstehende Wahl. Änderungen von Hand und das Schließen des Fensters brechen die Anfrage ab. Vor jeder Buchung prüft der zugehörige Spielbefehl den Entwurf erneut.

Bei Erweiterungen zuerst die zulässigen Aktionen im [gemeinsamen Rahmen](native/TalCore/BloomFramework.cs) prüfen. Die [Modellanbindung](native/TalCore/ModelAdvice.cs) verarbeitet begrenzte Antworten. Die Fachbefehle prüfen die Ausführung erneut. [Gesprächsverlauf](native/TalCore/BloomMemory.cs) und Geräteeinstellungen bleiben getrennt.

## Acht Bereiche mit eigenen Entscheidungen

Seit 1.0.0.0. Jeder der acht Bereiche hat eine eigene Entscheidung, die das Spiel verändert. Überall gilt derselbe Ablauf: Der Kern stellt die erlaubten Alternativen zusammen und wählt selbst eine davon. Ein lokales Sprachmodell darf diese Wahl nur durch eine andere erlaubte Alternative ersetzen. Gebucht wird ausschließlich über den Fachbefehl des Kerns, der Besitz, Zeit, Vorrat und den aktuellen Zustand erneut prüft. Ohne Modell, bei Überlast, Zeitlimit oder ungültiger Antwort bleibt der Vorschlag des Kerns stehen.

| Bereich | Entscheidung | Aktion | Was der Kern festhält |
| --- | --- | --- | --- |
| [Bloom Economy](native/TalCore/DemandPulse.cs) | Welche Ware das Dorf heute besonders nachfragt | `economy.demand` | Kandidaten aus Saison, Wetter und Vortagespreisen. Der Aufschlag auf Gebote am Hofstand ist gedeckelt. Wetter, Preise und Anfragen bleiben unberührt. |
| [Bloom World](native/TalCore/NeighbourFarms.cs) | Welche Kultur ein Nachbarbetrieb als Nächstes anbaut | `world.season` | Drei Betriebe mit eigenen Saisonkulturen, feste Reifezeit, höchstens fünf Stück je Lieferung, höchstens ein Ruhetag zwischen zwei Lieferungen. Die Lieferung erhöht nur das Angebot am Regionalmarkt. |
| [Bloom Logistics](native/TalCore/DispatchPlanner.cs) | Welche Verkaufstour heute fährt | `logistics.dispatch` | Geprüfte Touren nach Erlös, Frist, Weg oder ablaufender Ware. Reservierung, Erlös wie zugesagt, Abbruch ohne Buchung. |
| [Bloom Atmosphere](native/TalCore/SiteOutlook.cs) | Welche Vorsorge die Beete bis zum Morgen brauchen | `climate.outlook` | Die Prognose folgt der Nachtregel des Wachstums. Das Wetter zieht allein der Kern. Eine Vorsorge startet als gewöhnliche Pflegerunde. |
| [Bloom Social](native/TalCore/Reconciliation.cs) | Wie ein verärgerter Haushalt auf die Bitte um Aussprache antwortet | `relations.talk` | Verzeihen steht nur bei passender Vorgeschichte zur Wahl. Kein Geld, keine Ware, ein Gespräch je Tag. |
| [Bloom Botany](native/TalCore/PlantTriage.cs) | Welches Beet zuerst behandelt wird | `botany.triage` | Befund und Behandlung kommen aus dem Pflanzenrat. Eine gesperrte Behandlung nennt ihren Grund und startet nicht. |
| [Bloom Advisor](native/TalCore/SituationAdvice.cs) | Welcher Hinweis des Hofrats jetzt zählt | `advisor.next` | Nur vorhandene Hinweise. Die Auswahl bucht nichts und öffnet nur das Ziel. |
| [Bloom Memory](native/TalCore/DecisionMemory.cs) | Was der Hof aus eigenen Entscheidungen lernt | – | Zählwerte je Art der Alternative, ab drei Entscheidungen mit klarer Mehrheit eine Gewohnheit. Keine Beträge, Personen oder Orte. Einzeln löschbar. |

**Entscheidungen der Welt.** Tagesnachfrage, Nachbarbetriebe und Dorfleben tragen das Merkmal `Daily`. Im Modus **Täglich automatisch** bucht `BloomHub.Dawn` am Morgen sofort die Wahl des Kerns. Das Spiel wartet nie auf ein Modell. Ist ein lokales Modell freigegeben, holt die Oberfläche über `NextDaily` höchstens eine Rückfrage je Entscheidung und Tag und übergibt die Antwort an `Revise`. Nach einer Revision steht die Entscheidung für den Tag fest.

**Eigene Entscheidungen.** Verkaufstour, Beetprognose, Pflanzensprechstunde und Hofrat tragen das Merkmal `Own`. Das Fenster zeigt den Vorschlag, alle Alternativen mit Erlös, Weg und Zeit und die Quelle des Vorschlags. Mit `Choose` wählt der Spieler eine andere Alternative. Erst die Bestätigung startet Arbeit.

**Auftrag an das Modell.** Jede Aktion hat einen eigenen Auftragstext (`Brief`), der das Ziel ausdrücklich nennt. Der Kontext enthält die Aktion, anonyme Fakten und die Etiketten der Alternativen. In den Proben blieb er unter 420 Byte. Namen der Haushalte, Kassenstände und Wissen über andere Höfe gehören nicht dazu. Jede Alternative trägt ihren Preis im Etikett, auch Nichtstun.

**Lastprüfung vor jeder Anfrage.** `MachineLoad.Limit` prüft das Geräteprofil, den freien Arbeitsspeicher gegen die Reserve, die Prozessorlast des Spiels, den Grafikspeicher und die Auslastung der Grafikkarte, bevor eine Anfrage in die Warteschlange kommt. Trifft eine Grenze zu, bleibt der Vorschlag des Kerns stehen, und die Antwort nennt die Grenze im Klartext, zum Beispiel „Arbeitsspeicher knapp · 300 MiB frei, Reserve 512 MiB“. Der Reiter **Lokales Modell** zeigt dieselbe Prüfung nach dem Speichern als **Jetzt möglich** oder **Jetzt gesperrt**. Als frei gilt der kleinere Wert aus verfügbarem Arbeitsspeicher und dem Abstand zur Lastschwelle der .NET-Laufzeit. Der Speicher des Modelldienstes zählt als belegt, im Linux-Prüflauf auch der Dateicache der Modelldatei. Das [Startskript](native/TalTests/Start-Modell.ps1) startet den Dienst deshalb mit `--cache-ram 0`. Ohne diese Option wuchs er mit jeder Anfrage, bis die Reserve unterschritten war.

**Gedächtnis und Protokoll.** `Commit` vermerkt jede gebuchte Entscheidung im Entscheidungsprotokoll mit Tag, Uhrzeit, Kernvorschlag, Wahl und Quelle (Kernregel, lokales Modell oder eigene Wahl). Die letzten 24 Einträge werden mit dem Hof gespeichert, jeder mit einer einzeiligen Bezeichnung von höchstens 160 Zeichen. Das Laden prüft Tag, Uhrzeit, Schlüssel und Quelle jedes Eintrags. Es wendet nichts aus dem Protokoll an, Beträge stehen nur im angezeigten Text. *(In Entwicklung auf main.)* Eigene Entscheidungen zählen zusätzlich in die [Gewohnheiten](native/TalCore/DecisionMemory.cs), die mit dem Hof gespeichert werden. Autonome Läufe lehren keine Gewohnheit. Eine Gewohnheit verschiebt den Vorschlag des Kerns, ablaufende Ware geht trotzdem vor.

Die [Bedienung](native/Tal/DayPlanner.cs) liegt unter **Esc → Bloom Intelligence** in den Reitern Tagesplanung, Gespräche und [Talgeschehen](native/Tal/ValleyPulse.cs). Neue Entscheidungen übernehmen diese Schnittstelle: einen Adapter mit `IBloomAdapter` anlegen, im [Rahmen](native/TalCore/BloomFramework.cs) registrieren, das Modul in [BloomModules.psv](native/TalCore/BloomModules.psv) prüfen und die Zuordnung in `docs/Hofgarten/KI.psv` eintragen.

## Historischer Stand 0.2.0

Der folgende Abschnitt beschreibt die ursprünglichen Dorfanfragen. Der damalige Ausblick ist als Entwicklungsentscheidung erhalten.

`IWorldDirector.Step(Game, Report)` bildet den Übergang von der abgeschlossenen Tagesbilanz zur nächsten Ausgabe des Talboten. Die Standardimplementierung im [Kern](native/Core/Director.cs) verwendet ausschließlich lokale Spielwerte. Ein Netzwerkzugang und ein Sprachmodell sind für alle Funktionen entbehrlich.

- **Anfragen.** Bei Lagerwaren und frischer Ernte entscheiden Vorlieben, Menge, Budget, Pause und Gewicht, ob jemand eine freiwillige Anfrage stellt.
- **Käuferbudgets.** Ein begrenzter Teil der Ausgaben für Saatgut und Hofbedarf fließt an die Käufer zurück.
- **Tagesnachrichten.** Die Auswahl stützt sich auf Preisänderungen, protokollierte Ereignisse und Wetter.
- **Lieferungen.** Eine erfolgreiche Belieferung wird einmal abgebucht und in der Chronik vermerkt. Die Geschäftsbeziehung beeinflusst die Gewichtung künftiger Anfragen.

Die separate Klasse Region enthält den Zustand des Tals. Sie wird mit dem Hof gespeichert. Nur der Simulationskern verarbeitet verbindliche Lieferungen. Beim Öffnen der Zeitung wird keine neue Auswahl getroffen. Unter J zeigt „Entscheidungen“ die letzte Prüfung.

### Damaliger Ausbauplan

Der nächste Schritt trennt Kandidatenbildung, Bewertungsfunktion und validierte Wirkung für zusätzliche Ereignistypen. Jede vorgeschlagene Wirkung benennt beteiligte IDs, Voraussetzungen, Kosten und Alternativen. Entscheidung und Ausführung prüfen dieselbe Revisionsnummer. Ein veralteter Vorschlag verfällt. Mehrere Regionen erfordern stabile Sortierung, begrenzte Wartelisten und Fernsimulation.

Ein späteres lokales Sprachmodell darf freigegebene Fakten formulieren. Es erhält keine direkte Schreibmöglichkeit für Geld, Waren, Verträge, Preise oder Personen. Strukturierte Vorschläge müssten wie jede andere Absicht erneut durch den Kern. Bei fehlendem Modell, Zeitüberschreitung oder ungültiger Ausgabe bleibt der lokale Vorlagentext verfügbar. Modellwahl, Lizenz, Quantisierung und konkrete Laufzeit sind offen.
