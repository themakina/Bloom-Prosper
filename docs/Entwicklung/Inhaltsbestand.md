# Wie viel Inhalt hat das Spiel?

Diese Übersicht zählt, was man beim Spielen in jedem Bereich zu sehen bekommt, und nennt den Zeitpunkt, ab dem sich der Inhalt wiederholt. Die [Masterkataloge](../BloomContent/README.md) zählen Begriffe und Datensätze. Diese Seite zählt Sätze, Termine, Anlässe und Ziele im Spielverlauf. Grundlage ist der Quellstand vom 23.12.2026 mit der Talgeschichte bis Kapitel 20 (BP-094.18), den Anlässen der Anfragen (BP-065.30), den neuen Bewerbungen über die Jahre (BP-025.18), dem Tagesablauf im Dorf (BP-058.18), den Geschichten der Dorfbewohner (BP-058.19) und der Erinnerung im Plaudern (BP-058.15 mit BP-083.05). Dieser Stand ist in Entwicklung auf main und nicht in 1.6.0.0. Wer einen Bereich auffüllt, trägt die neuen Zahlen im selben Commit hier ein.

[Kurzfassung](#kurzfassung) · [Bestand je Bereich](#bestand-je-bereich) · [Reihenfolge](#in-welcher-reihenfolge-wird-aufgefüllt) · [Zählweise](#wie-wird-gezählt) · [Zurück zur Dokumentation](../README.md)

## Kurzfassung

Das Spiel hat viele Systeme, aber in den meisten davon wenig Abwechslung. Wer ein Jahr gespielt hat, kennt im zweiten Jahr fast alle Sätze, Termine und Anlässe.

- **Talbote** · Bis zu vier Zeilen am Tag aus Preis, Hofküche, Ernte und Wetter. Nachrichten aus dem Dorf gibt es nicht.
- **Dorfkalender** · Vier feste Jahreszeitenfeste am Tag der Dorfschau und zwei wählbare Arten. Im zweiten Jahr kehren alle sechs wieder.
- **Plaudern** · Ein Satz am Tag aus elf Themen. Die 15 Kapitel der Geschichte jeder Person sind nach rund zehn Wochen erzählt, danach bleiben nur die Tagesthemen.
- **Dorfschau** · Viermal im Jahr dieselben sieben Klassen.

Reich ausgestattet sind Anbau und Waren mit 162 spielbaren Pflanzenarten, 81 Sorten und 124 Waren, davon 46 aus der Hofküche. Aufgefüllt sind die Anfragen der Dorfbetriebe: Statt eines festen Satzes je Betrieb, der oft nicht zur Ware passte, nennen sie seit BP-065.30 einen von 167 Anlässen nach Ware, Jahreszeit und Spieljahr. Unter den Bewerbungen stehen seit BP-025.18 nicht mehr nur sechs feste Personen: In den ersten fünf Jahren kommen 20 weitere ins Tal. Die vier Dorfhaushalte erzählen seit BP-058.19 je eine Geschichte in 15 Kapiteln. 137 Fassungen richten sich nach dem Hofverlauf, 44 Bitten verändern spätere Kapitel. Seit BP-058.18 hat jede Person einen eigenen Tagesablauf und erzählt beim Plaudern davon.

## Bestand je Bereich

| Bereich | Bestand | Wiederholt sich ab | Quelle |
|---|---|---|---|
| Talgeschichte | 20 Kapitel mit 60 Anliegen in drei Abschnitten, ein Kapitel je Jahreszeit | Nach dem fünften Jahr kommt kein neues Kapitel | [Talgeschichte.psv](../../native/TalCore/Talgeschichte.psv) |
| Meisterbrief | Ein Ziel mit sechs Bedingungen nach dem dritten Jahr, Zwischenzeugnisse nach dem ersten und zweiten Jahr | Danach je nach Frist jedes Jahr dieselbe Prüfung | [Mastery.cs](../../native/TalCore/Mastery.cs) |
| Ehrungen der Hofchronik | 138 Stufen in 39 Reihen, sieben Ränge | Jede Stufe kommt einmal, die letzten erst nach Jahren, etwa nach 2000 Ernten | [Ehrungen.psv](../../native/TalCore/Ehrungen.psv) |
| Dorfschau | Vier Schauen im Jahr mit denselben sieben Klassen und vier Wertungen | Ab der zweiten Schau | [VillageShow.cs](../../native/TalCore/VillageShow.cs) |
| Freundschaften | Vier Haushalte mit je fünf Briefen, fünf Lieblingsgeschenken und einer Geschichte in 15 Kapiteln. Die Kapitel gibt es in 137 Fassungen nach dem Hofverlauf, etwa nach Einkäufen, Absagen, Geschenken, Bauten und entdeckten Orten. 44 Fassungen enden mit einer Bitte, die spätere Kapitel verändert | Alle Briefe stehen bei Stufe 5. Mit täglichem Plaudern und zwei Lieblingsgeschenken je Woche ist das nach rund fünf Wochen je Person erreicht. Danach folgen noch sieben Kapitel, die letzten fünf im Wochenabstand. Das letzte kommt gut fünf Wochen nach Stufe 5 | [Freundschaft.psv](../../native/TalCore/Freundschaft.psv) · [VillageTales.cs](../../native/TalCore/VillageTales.cs) |
| Plaudern | Ein Satz am Tag aus elf Themen: Wetter, Dorfschau, Einkauf, Saisonware, Blick auf den Hof, der eigene Tag, die stärkste Erinnerung an Geschäfte mit dem Hof, das fällige Kapitel der Geschichte, Geburtstag, Fest und Vorstellung. Für die Erinnerung gibt es sechs Sätze je nach Anlass, meist mit der Ware. Für den eigenen Tag gibt es 29 Sätze nach Tagesplan, Ruhetag, Wetter, Jahreszeit und Termin. Ab Stufe 2 kommt ein Tipp dazu | Ab der ersten Woche. Nur die Kapitel kommen neu, bis die Geschichte erzählt ist | [Friendship.cs](../../native/TalCore/Friendship.cs) · [VillageDays.cs](../../native/TalCore/VillageDays.cs) |
| Geburtstage | Vier im Jahr | Jedes Jahr am selben Tag | [Freundschaft.psv](../../native/TalCore/Freundschaft.psv) |
| Anfragen der Dorfbetriebe | 167 Anlässe für Wiesencafé, Mühle, Gasthof und Markt nach Ware oder Schauklasse, Jahreszeit und Spieljahr. 116 von 124 Waren können gefragt sein, aber nur Ware, die der Hof gerade hat. Je Ware und Jahreszeit stehen im ersten Jahr 3 bis 7 Sätze zur Wahl, im zweiten 5 bis 11, ab dem dritten 8 bis 15 | Der häufigste Satz kommt im ersten Jahr bei knapp der Hälfte der Anfragen nach derselben Ware, ab dem dritten Jahr bei gut einem Viertel. Nach dem dritten Jahr kommen keine neuen Anlässe | [Anfragen.psv](../../native/TalCore/Anfragen.psv) · [Director.cs](../../native/Core/Director.cs) |
| Lieferverträge | Dieselben vier Betriebe ohne eigene Texte | Mit der ersten Anfrage | [Deals.cs](../../native/TalCore/Deals.cs) |
| Dorfkalender | Vier Jahreszeitenfeste am Tag der Dorfschau, Markttag und Wanderhändler | Wählbare Arten ab der ersten Jahreszeit, Feste ab dem zweiten Jahr | [VillageEvents.cs](../../native/TalCore/VillageEvents.cs) |
| Wetterlagen | Trockenheit, Dauerregen, Spätfrost, Hitzewelle, Gewitterguss mit Hagel und Staunässe | Je nach Wetter, die Texte bleiben gleich | [Wirkungsketten](../../ARCHITECTURE.md) |
| Talbote | Bis zu vier Zeilen am Tag: Preis- oder Börsenzeile, Hofküche, Ernte und Wetter, dazu Wetterlage, Jahreszeit und Dorfleben | Ab dem zweiten Tag, alle Zeilen sind Vorlagen mit Zahlen | [Edition.cs](../../native/TalCore/Edition.cs) · [Director.cs](../../native/Core/Director.cs) |
| Bewerbungen | 26 Personen mit Lebenslauf und 84 Anlässen für Urlaubswünsche. Sechs sind von Anfang an da, 20 kommen bis zum Winter des fünften Jahres. Sechs davon sind nur zu bestimmten Jahreszeiten im Tal, drei ziehen wieder weg | Nach dem fünften Jahr kommt niemand mehr dazu | [Personal.psv](../../native/TalCore/Personal.psv) |
| Umland | Talwald, Talbach und Talhang mit zehn Wildwaren, zehn Gerichten und elf Orten aus der Geschichte der Region | Funde jedes Jahr gleich nach Jahreszeit. Alle Orte sind nach zwölf Gängen je Ort gefunden | [Outskirts.cs](../../native/TalCore/Outskirts.cs) · [RegionHistory.cs](../../native/TalCore/RegionHistory.cs) |
| Anbau und Waren | 162 spielbare Pflanzenarten, 81 Sorten, 124 Waren, davon 46 aus der Hofküche | Kein Ablauf, Auswahl nach Jahreszeit | [Masterkataloge](../BloomContent/README.md) |
| Tiere | Acht spielbare Arten: Haushuhn, Hausziege, Hausschaf, Honigbiene und vier Fischarten. Keine der vier Rassen im Katalog ist spielbar | Kein Ablauf | [Ressourcenregister](../Hofgarten/Ressourcen.tsv) |
| Bauen und Wohnen | 17 spielbare Gebäudetypen, 128 Dekorationen und eines von acht Möbeln | Kein Ablauf | [Masterkataloge](../BloomContent/README.md) |

## In welcher Reihenfolge wird aufgefüllt?

Zuerst kommen die dünnsten Bereiche, die der Hof jede Woche erlebt. Neue Inhalte füllen vorhandene Systeme. Neue Mechaniken entstehen dabei nicht.

1. **Anfragen der Dorfbetriebe** · Erledigt mit BP-065.30: Anlässe je Betrieb, Ware oder Schauklasse und Jahreszeit, ab dem zweiten und dritten Jahr kommen neue dazu.
2. **Talbote** · Nachrichten aus dem Dorf je Jahreszeit und Jahr.
3. **Dorfschau** · Urteile der Jury je Klasse und Wertung.

Für Tierrassen, Dorfkalender, Talgeschichte nach dem Hofverlauf, Nachbarhöfe, Dorfprojekte, Hausbau und Möbel sowie Umland und Karte laufen eigene Pakete. Ihre Zahlen tragen diese Pakete hier nach.

## Wie wird gezählt?

Eine Zahl zählt, was im Spiel unterscheidbar erscheint: einen Satz, einen Termin, einen Anlass, ein Ziel oder eine spielbare Karte. Platzhalter wie Namen und Zahlen machen aus einer Vorlage keinen neuen Satz. „Wiederholt sich ab“ nennt den Zeitpunkt, ab dem ein aktiver Hof denselben Inhalt ein zweites Mal sieht oder in diesem Bereich nichts Neues mehr kommt. Die Zahlen der Kataloge stammen aus der [erzeugten Katalogtabelle](../BloomContent/README.md) und dem [Ressourcenregister](../Hofgarten/Ressourcen.tsv). Die übrigen stehen in den genannten Quellen und gelten für Höfe mit Dorfleben, die das Spiel über „Neues Spiel“ anlegt.
