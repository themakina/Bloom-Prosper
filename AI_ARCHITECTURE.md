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
