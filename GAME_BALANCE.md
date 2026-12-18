# Spielregeln und Balance

## Seit 1.1.0.0 · Wie fühlt sich das erste Jahr an?

Die Projektleitung hat am 17. Dezember 2026 einen Balance-Durchgang beauftragt: mehr Spaß, die Herausforderung bleibt, Maßstab sind andere Hofsimulationen. Der erste Schritt ist eine Messung, die jede spätere Änderung mit denselben Eingaben vergleicht.

**Messung.** `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --balance <Welten> <Tage>` spielt einen einfachen Hof ohne Personal: Beete anlegen, solange Geld und Zeit reichen (höchstens acht), die beste bezahlbare Kultur der Jahreszeit säen, gießen, jäten, bei Bedarf Kompost, alles täglich am Markt verkaufen. Kein Geschenk, keine Testlieferung. Varianten ändern nur den Startzustand, nie die Spielregeln. Die Ausgabe nennt je Variante den Median über alle Welten.

| Stand 17.12., 12 Welten, 56 Tage (ein Jahr mit 14 Tagen je Jahreszeit) | Wert |
|---|---:|
| Erster Verkauf | Tag 4 |
| Kasse nach der ersten Woche | 66 € |
| Kasse nach dem Frühling (Tag 14) | 172 € |
| Kasse nach dem Sommer (Tag 28) | 863 € |
| Kasse nach einem Jahr | 2.501 € |
| Erster Ausbau (Erntekorb, 45 €) bezahlbar | Tag 7 |
| Tiefster Kassenstand | 7,20 € |
| Verdorbene Ware, Leerlauf ohne Saat | 0 |
| Arbeitszeit je Tag mit acht Beeten (ab 7 Uhr) | 163 min (vor den längeren Spieltagen 327 min) |
| Spätester Feierabend | 12:34 Uhr (vorher 18:09 Uhr) |
| Ernteverlust durch Trockenheit, Dauerregen und Spätfrost | 0 Stück, höchstens 4 in einer Welt |

Mit 45 € statt 32 € Startgeld liegt der tiefste Stand bei 20,20 €, nach einem Jahr bei 2.621 €. Sechs statt vier Radieschen und zwei Salatsamen ändern fast nichts, weil zu Beginn die Zahl der Beete begrenzt und nicht die Saat. Die Zeit begrenzt den einfachen Hof nicht: Seit den längeren Spieltagen (eine Spielminute je Sekunde) brauchen acht Beete 163 von 1.020 wachen Minuten, vorher 327. Kasse, Ernten und Landkauf sind in der Messung vor und nach der Umstellung gleich, weil Wachstum und Preise je Tag gelten. Mehr Beete je Tag werden leichter, der Befund zu den fehlenden Zielen verstärkt sich.

**Vergleich mit anderen Hofsimulationen.** In Stardew Valley beginnt man mit 500 Gold und 15 Pastinakensamen (Saat 20, Verkauf 35, vier Tage). Die erste Ernte kommt an Tag 5, der erste Rucksack kostet 2.000, der zweite 10.000, Haus- und Stallausbauten gehen in die Zehntausende. Die Ziele reichen dadurch über zwei bis drei Spieljahre, und ein Fehlkauf in der ersten Woche kostet nie die ganze Kasse. Farming Simulator setzt auf schwankende Preise mit Erholung, Kredite und laufende Kosten für Maschinen und Felder. Harvest Moon und Story of Seasons setzen auf feste Jahreszeiten, nach denen ein Beet neu bestellt werden muss. Gemeinsam ist allen: ein schneller erster Erfolg, ein Puffer gegen den ersten Fehler, Ausbauziele mit wachsendem Abstand und Risiken, die man kommen sieht und abwenden kann.

**Befund.** Der Einstieg ist mit dem ersten Verkauf an Tag 4 und dem ersten Ausbau an Tag 7 schneller als in den Vorbildern. Danach wächst die Kasse ohne Gegenkosten: Nach einem Jahr stehen 2.500 € auf dem Konto. Die Bauten im Bauplaner kosten je einmal zusammen rund 750 € (Hofstand 68 €, Schuppen 85 € je Modul, Regenstation 110 €, Teich 82,50 €, Stall 96 €, Küche 124 €, Terrasse 48 €, Gewächshaus 138 €), die sieben Zukaufflächen bisher 95 bis 170 € je Fläche. Die Variante **Landkauf** kauft die günstigste angrenzende Fläche, sobald danach 40 € in der Kasse bleiben: Bisher war der ganze Hof an Tag 30 für 928 € gekauft, also im ersten Sommer. Danach fehlte ein großes Ziel. Wer täglich gießt und jätet, verliert an Trockenheit, Dauerregen und Spätfrost im Jahr höchstens vier Stück. Das entspricht den Vorbildern, in denen Wetter einen gepflegten Acker kaum beschädigt; die Herausforderung muss dort aus Zielen, Kosten und Zeit kommen. Hitze, Gewitterguss, Hagel, Schuppen, Kühlung, Land und Personal sind in dieser Messung noch nicht enthalten. Am Anfang dagegen sinkt die Kasse auf gut 7 €, ein einziger Fehlkauf hält den Hof an.

**Wie viel kostet Nachlässigkeit?** Die Variante **Nachlässig** gießt nur jeden zweiten Tag, jätet nie und gibt keinen Kompost. Sie erntet in einem Jahr 136 statt 187 Stück (−27 %) und hat am Ende 1.193 € statt 2.501 € (−52 %), der erste Verkauf kommt an Tag 5 statt Tag 4. An Trockenheit, Dauerregen und Spätfrost verliert auch sie höchstens fünf Stück. Die Herausforderung entsteht heute aus der Pflege, kaum aus dem Wetter. Das passt zu Stardew Valley, wo Wetter einen gepflegten Acker nicht beschädigt, während Farming Simulator Wetter über Erntefenster spürbar macht. Ein Vorschlag für eine spätere Stufe: Wetterketten sollen einen Hof, der Warnungen übergeht, sichtbar treffen, während Vorwarnung und Gegenmittel den gepflegten Hof schützen. *(Seit 1.2.0.0.)*

**Wie stark wirken Talgeschehen und lokales Sprachmodell?** Ab Werk ist das Sprachmodell aus und jeder Bereich von Bloom Intelligence steht auf „Klassisch“: Die Entscheidungen der Welt werden nur angezeigt. Alle Werte oben gelten für diese Einstellung. Die Variante **Talgeschehen** stellt Bloom Economy, World und Dynamics auf „Täglich automatisch“, der Kern entscheidet jeden Morgen selbst. Drei Nachbarhöfe liefern dann im Jahr rund 107 Stück an den Regionalmarkt, die Jahreskasse sinkt von 2.501 € auf 2.460 € (−1,6 %), an Tag 28 von 863 € auf 847 €. Die Variante **Talgeschehen mit Gegenmodell** ersetzt das Sprachmodell durch eine Attrappe, die bei jeder erlaubten Rückfrage gegen den Spieler wählt: Nachbarn bauen die Kultur seiner meisten Beete an, das Dorf fragt nichts besonders nach. Sie änderte im Median 106 Tagesentscheidungen und drückt die Jahreskasse auf 2.457 €, also nur 0,1 % unter die Kernwahl. Über zwei Jahre (`--balance 12 112`) liefern die Nachbarn rund 231 Stück, die Kasse endet ohne Talgeschehen bei 5.587 €, mit Kernwahl bei 5.492 € (−1,7 %) und mit Gegenmodell bei 5.442 € (−2,6 %, 0,9 % unter der Kernwahl). Ein Modell wählt nur unter den Möglichkeiten, die der Kern vorher geprüft hat, und eine Nachbarlieferung bringt höchstens fünf Stück. Die Tagesnachfrage hebt nur Gebote am Hofstand um höchstens 8 Prozentpunkte für eine Ware; die Messung verkauft am Markt und erfasst sie nicht. Für die Balance heißt das: Das Talgeschehen ist eine leichte Konkurrenz, und auch ein Modell, das stets gegen den Spieler wählt, verschiebt das erste Jahr in dieser Messung kaum. *(Seit 1.2.0.0.)*

**Wann gehen die Ziele aus?** Die Variante **Wachstum** kauft wie ein ehrgeiziger Spieler die heutigen Ausbauziele mit einmaligem Preis, sobald danach noch 40 € in der Kasse bleiben: den Erntekorb, je einen Hofstand, Geräteschuppen, Regenstation, Gewächshaus, Hühnerstall, Einkochküche und Fischteich und jede angrenzende Fläche. Nicht gezählt sind Personal, Tiere, Obstbäume, Erweiterungsmodule von Schuppen und Teich und die Gartengestaltung. Über drei Spieljahre (`--balance 12 168`) hat sie alle 15 Ziele an Tag 76 erreicht, also im Sommer des zweiten Jahres. In 7 der 12 Jahreszeiten bleibt danach kein Ziel, und nach drei Jahren liegen 5.311 € ungenutzt in der Kasse. Ab dem zweiten Jahr verdient ein Hof mit acht Beeten rund 3.100 € im Jahr, gut 770 € je Jahreszeit. Personal bindet als Lohn laufend Geld; wie weit es die Lücke schließt, misst die nächste Stufe. Damit ein wachsender Hof in jeder Jahreszeit ein bezahlbares nächstes Ziel hat (Abnahme von BP-094.08), braucht das Spiel ab dem zweiten Jahr sechs bis acht weitere Ziele zwischen etwa 400 und 1.500 € mit spürbarem Nutzen und laufenden Kosten. Die Vorbilder machen es ähnlich: In Stardew Valley folgen auf die ersten Ausbauten teure Werkzeugstufen, Hausausbau und Gewächshaus, im Farming Simulator größere Maschinen und Produktionsketten mit Unterhalt. Die Messung baut die Gebäude, nutzt aber ihren Ertrag nicht (Hofstand, Stall, Küche, Teich), sie unterschätzt das Einkommen eines echten Spielers also eher. *(Seit 1.2.0.0.)*

**Stufe 3 (geplant, BP-094.08): Ziele ab dem zweiten Jahr.** Vorschlag in dieser Reihenfolge, jede Stufe mit der Variante Wachstum vorher und nachher gemessen: 1) Gewächshaustechnik (BP-045.01) mit Heizung und Lüftung als Ausbau des Gewächshauses, etwa 450 €, dazu Strom an kalten Tagen. 2) Weitere Gewächshäuser und Schuppen mit gestaffelten Preisen wie beim Land. 3) Hofladen (BP-065.25) als Ausbau des Hofstands, etwa 1.200 €, mit Strom und Bedienung. 4) Hoftechnik, die auf großen Flächen Gießen und Jäten spart, mit Wartung (BP-071.07). 5) Investitionskredit (BP-072.01), um ein Ziel vorzuziehen. Ziel der Stufe: in drei Spieljahren keine Jahreszeit ohne bezahlbares Ziel, und ein kleiner Garten bleibt ohne jeden Ausbau spielbar.

**Stand der Stufe 3 (angehalten am 18.12.2026, nur auf dem Arbeitszweig `claude/project-thread-jy9052`, nicht im Spiel).** *Befund:* Ein Hof verdient höchstens, was die vier Haushalte des Dorfs ausgeben können. Ihr Lohn von auswärts bringt zusammen rund 1.330 € je Jahreszeit ([`Valley.Income`](native/TalCore/Households.cs), Etat höchstens 200 € je Haushalt), und schon die Variante Wachstum mit acht Beeten setzt ab dem zweiten Jahr rund 1.130 € je Jahreszeit um (Umsatz je Jahr 3.362 € / 4.529 € / 4.509 €). Die neue Variante **Ausbau** (`BalanceTrials`, `glass`) sät zusätzlich jedes eigene Gewächshaus und baut je Jahreszeit ein weiteres, solange der Hof in der Jahreszeit davor höchstens ein Stück von zwanzig geernteten verderben ließ. Auf main 0f4e59f (`--balance 12 168`) hört sie bei 6 Gewächshäusern auf, weil das Dorf die Mehrernte nicht mehr kauft: Umsatz je Jahr 3.827 € / 5.814 € / 5.343 €, 77 Stück verdorben, 406 min Arbeit je Tag, 4 von 12 Jahreszeiten ohne Ziel. Prototyp-Proben zeigen dasselbe: Mehr Gewächshäuser, mehr Brunnenwasser oder mehr verschiedene Kulturen heben den Umsatz ohne mehr Kaufkraft im Tal kaum. Heizung im Gewächshaus wirkt mit den Naturregeln ab Werk (Klima, Schäden, Sturm und Befall aus) nicht auf Wuchs und Ertrag; Schritt 1 des Vorschlags rückt deshalb nach hinten. In einer Probe, die den Lohn von auswärts je Rang des Ansehens um 20 % hebt, verkauft ein Hof mit acht Beeten und zwölf genutzten Gewächshäusern im zweiten und dritten Jahr rund 1.450 statt 1.150 € je Jahreszeit und lässt nichts mehr verderben; der Hof mit acht Beeten bleibt dabei unverändert, weil er die Haushalte nie leer kauft.

*Wiedereinstieg, erstes Paket „Gäste im Tal“ (neue Teilfunktion neben BP-094.02, Messung für BP-094.08):* 1) Kern in `Households.cs`: `PaySlip` bekommt `int Guests=0` (beim Schreiben weggelassen, solange 0, damit alte Spielstände gleich bleiben), `Valid` prüft `External` gegen die Grenze mit Gästen statt fest 39,50 €; `Income(id,day,balance,construction,int guests=0)` hebt den Tageslohn von auswärts um `guests` Prozent und rundet auf Cent; `FundHouseholds` nimmt den Rang aus `Standing()` vor den Auszeichnungen der Nacht (`ChronicleNight` läuft danach). Schritt je Rang zwischen 10 und 20 % mit der Variante Ausbau festlegen, Etat bleibt 200 €. 2) Ladeprüfung: `SnapshotRules` vergleicht mit `Income(…,LastPay.Guests)` und verlangt `Guests` höchstens wie beim heutigen Rang (Ansehen sinkt nie); `HouseholdBook` prüft `External` gegen die höchste Grenze. 3) Anzeige: Hofchronik links statt „Ansehen bringt kein Geld und stellt keine Aufgaben.“ den Anteil der Gäste und den des nächsten Rangs, Meldung „Neuer Rang“ um den Satz zu den Gästen ergänzen (`ShowTests` prüft den Text), Haushalt im Planer und `ExplainBudget` nennen den Gästeanteil, Textbreiten in `HonourMisfit`. 4) Proben im Kern (Lohn mit Gästen, Ruhetage, 200-€-Grenze, Rangwechsel, Speichern und Laden, manipulierter Anteil abgelehnt, alter Spielstand) und im Client (Hofchronik). 5) Register, Seiten und Prüflauf nach TESTING.md wie bei jedem Spielpaket. Danach in dieser Reihenfolge: Brunnen ausbauen (der Brunnen mit 72 l am Tag ist die nächste Grenze der Gewächshäuser), weitere Gewächshäuser mit gestaffeltem Preis, Hofladen, Hoftechnik, Investitionskredit.

**Stufe 2: Land wird mit jedem Zukauf teurer (seit 1.1.0.0).** Die erste Zukauffläche kostet weiter ihren Grundpreis aus dem Seed, jede weitere je bereits zugekaufter Fläche die Hälfte des Grundpreises mehr (`Valley.LandPrice`, `Valley.LandStep` = 0,5). Das folgt den Vorbildern, in denen große Ausbauten deutlich teurer werden als der erste. Wer klein bleibt, merkt davon nichts. Gemessen mit `--balance 12 112`, Variante Landkauf, acht Beete:

| Aufschlag je Zukauf | Alle sieben Flächen gekauft | Kaufpreis zusammen | Kasse nach zwei Jahren |
|---|---:|---:|---:|
| 0 % (bisher) | Tag 30 | 928 € | 4.642 € |
| 25 % | Tag 42 | 1.678 € | 3.961 € |
| **50 % (neu)** | **Tag 57** | **2.442 €** | **3.144 €** |

Der Kaufknopf im Planer und die Preisschilder auf der Karte zeigen den geltenden Preis, darunter steht der Grundpreis und der Aufschlag. Wer die neuen Flächen für mehr Beete nutzt, verdient schneller und kauft früher. Das zeigt die Messung noch nicht, weil sie bei acht Beeten bleibt.

**Nächste Schritte (noch nicht umgesetzt).** 1) Puffer am Anfang: Saatgut auf Anschreiben im Fachmarkt bis 20 €, bezahlt mit dem nächsten Verkauf, statt mehr Startgeld. 2) Weitere Ziele über das erste Jahr hinaus: neue Ausbauziele mit spürbarem Nutzen (zweiter Brunnen, größeres Gewächshaus, Hofladen) und die Messung mit genutzten Zukaufflächen. 3) Laufende Kosten im kleinen Rahmen: Grundsteuer oder Pacht je Beet ab Jahr 1, damit Größe eine Entscheidung bleibt. 4) Die Messung um Hitze, Gewitterguss und Hagel sowie um einen nachlässigen Hof ergänzen und prüfen, ob Vorwarnung und Gegenmittel den Schaden eines gepflegten Hofs unter einem Fünftel halten. Jeder Schritt wird mit `--balance` vor und nach der Änderung gemessen und hier eingetragen.

> 3D · 0.2.0.19 · Der Handstart bleibt bei 32,00 € und sechs Samen. Das separate Beispiel verwendet erspielte Anlagen. Die verglichenen Grafikprofile haben dieselben Anfangs- und Endstände je Szene. Sie ändern keine Nachfrage, Erträge oder Wasserbilanz.

## 0.2.0.18 · Ab wann tragen sich Anschaffungen?

[32 Vergleichswelten mit jeweils sechs Verkaufswegen](docs/Weitental2/TESTING.md) · Für die folgende Betrachtung bewirtschaftet die Figur ein Beet und liefert nach Erreichen von 270 € nur noch wöchentlich. Der Preis dieser Ruhe lässt sich in verdorbenen Portionen oder Kosten für zusätzliche Arbeit und Lagerung ausdrücken. Die 270 € dienen ausschließlich dem Versuch.

| Entscheidung | Erster Jahresabschluss im Plus gegenüber der Alternative | Was man dafür tut |
|---|---|---|
| Schuppen und Kühlzelle gegenüber der einfachen Wochentour | In neun Welten nach einem Jahr, in allen übrigen nach zwei | Ware rechtzeitig umlagern, Schuppen bezahlen und Strombudget einplanen |
| Komposter gegenüber der einfachen Wochentour | In 26 Welten nach drei Jahren, in den übrigen sechs nach vier | Je Ansatz vier Restportionen und zwei Liter Wasser einsetzen, warten und sieben |
| Solardach gegenüber derselben Kühlung am Netz | In 18 Welten nach sieben Jahren, in den übrigen 14 nach acht | Geld länger binden, dafür sinkt der Netzbezug je nach Jahreszeit und Wetter |

Wer direkt an der Haustür verkauft, darf ohne eine dieser Investitionen auskommen. In Welt 263 waren bei täglichen Touren nach fünf Jahren alle 142 Portionen verkauft. Der Überschuss berücksichtigt weder eine Vergütung der eigenen Figur noch eine spätere Wertermittlung der Bauten. Das Ergebnis betrifft diesen Ernte- und Lieferrhythmus. Bei größeren Höfen oder anderen Kulturen kann sich die Reihenfolge ändern. Eine allgemeine optimale Kaufreihenfolge wäre daraus nicht ableitbar.

> 3D · 0.2.0.18 · [Eigenfinanzierte Gartenstrategien](docs/Weitental2/TESTING.md) mit einer Mischfolge ab 32,00 € gegen getrennte Lieferproben prüfen. Handarbeit bleibt tragfähig. Kühlung mindert den Verderb bei seltenen Touren. Anschaffungen, zusätzliche Wege und Strom können den Vorteil im kleinen Betrieb aufzehren.

> Der historische Fachtext bleibt als Referenz erhalten. Für die laufende 3D-Fassung gelten [Master und Prioritäten](docs/Weitental2/MASTER_CONCEPT.md), [Architektur](docs/Weitental2/ARCHITECTURE.md) und [Migrationsbefunde](MIGRATION_MATRIX.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](docs/Weitental2/ARCHITECTURE.md) und das [Prüfregister](FEATURE_REGISTRY.md).

Abrechnungsperiode ist ein vom Spieler beendeter Tag. Zeit am Bildschirm begründet keinen zusätzlichen Ertrag. Startkapital und Preise werden in ganzen Münzen geführt.

## Anbau

| Sorte | Saatpreis | Nächte bis zur ersten Ernte | Stück pro Ernte | Ernten | Nächte bis zur Folgeernte | Grundpreis pro Stück | Preisbonus |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| Radieschen | 4 | 2 | 1 | 1 | – | 11 | Frühling, Herbst |
| Möhre | 7 | 3 | 1 | 1 | – | 18 | Frühling, Herbst |
| Kopfsalat | 6 | 2 | 1 | 1 | – | 14 | Frühling, Winter |
| Tomate | 19 | 4 | 2 | 3 | 2 | 13 | Sommer |
| Erdbeere | 15 | 3 | 1 | 3 | 2 | 16 | Frühling, Sommer |
| Kürbis | 21 | 5 | 1 | 1 | – | 54 | Herbst |
| Lavendel | 17 | 4 | 1 | 2 | 2 | 24 | Sommer, Winter |
| Sonnenblume | 12 | 4 | 1 | 1 | – | 32 | Sommer, Herbst |
| Hühnerei | – | 1 | 1–2 | – | – | 12 | Frühling, Winter |

### Feuchtigkeit und Nährstoffe

Neue und übernommene Beete starten mit je 70 Punkten Stickstoff (N), Phosphor (P) und Kalium (K) sowie 0 Punkten gespeicherter Feuchte. Bereits gegossene Beete bleiben gegossen. Alle Skalen reichen von 0 bis 100. Prozentwerte sind Spielwerte. Eine aktive Wasserquelle setzt die am Abend nutzbare Feuchte auf 100.

| Sorte | Wasser | N | P | K |
| --- | ---: | ---: | ---: | ---: |
| Radieschen | 45 | 7 | 6 | 9 |
| Möhre | 45 | 6 | 6 | 11 |
| Kopfsalat | 55 | 13 | 5 | 7 |
| Tomate | 60 | 10 | 6 | 13 |
| Erdbeere | 50 | 7 | 6 | 10 |
| Kürbis | 65 | 12 | 7 | 14 |
| Lavendel | 35 | 5 | 4 | 5 |
| Sonnenblume | 50 | 9 | 7 | 10 |

Die Tabelle gilt je Wachstumsnacht, auch beim Nachwachsen. Reicht das Wasser aus, sinkt es um den angegebenen Bedarf. Bei einer Trockenpause oder bei reifen Pflanzen gehen 15 Punkte verloren, bei freien Beeten 25. Die Restfeuchte ist mindestens 0. Ist die Option aus, wird die Reserve gelöscht und es zählt nur die tägliche Wasserquelle.

Nährstoffabzug erfolgt nur bei Wachstum, jeweils bis mindestens 0. Fehlt bei der Abbuchung auch nur ein Punkt eines Elements, wird für den aktuellen Erntezyklus ein Mangel vermerkt. Er kostet insgesamt einen Qualitätspunkt. Kompost bringt 40 N, 30 P und 40 K bis höchstens 100 und hebt einen bestehenden Mangel auf. Er ist einmal je Ernte möglich. Auf einem freien Beet steigt jedes Element unter 70 pro Nacht um 6 bis höchstens 70. Bei ausgeschalteter Simulation bleiben die Werte erhalten und der Abzug entfällt.

Die Karte zeigt den kleinsten der drei Werte. Unter 15 ist er rot, von 15 bis 39 ocker und ab 40 grün. Im Planer hat ausreichende Versorgung Vorrang vor dem Familienwechsel. Vom Vorrat geht zunächst der Restbedarf bis einschließlich letzter Nachernte ab. Der Planer vergleicht den Rest pro Element mit dem Bedarf aller Ernten der nächsten Sorte. Spätere Pflege und Brache können die Prognose verändern.

Ein versorgtes unreifes Beet erhält eine Wachstumsstufe am Tagesende. Regen, manuelle Bewässerung oder ein Regner im Radius 1,55 reichen aus. Die ausgebaute Brause gießt Zellen im Radius 1,05. Abstände werden in Beetbreiten und Beettiefen gemessen. Bewässerung addiert sich nicht. Bei einer Folgeernte wird das Alter auf die erste Wachstumsdauer abzüglich der Nachwuchsdauer gesetzt.

B, A und Premium entsprechen den Werten 0, 1 und 2. Der Wert beträgt 1 plus 1 für Kompost und 1 für eine andere Pflanzenfamilie gegenüber der letzten Ernte auf derselben Zelle. Bei Nährstoffmangel geht ein Punkt verloren. Pro ungejäteter Wachstumsnacht wird ein weiterer Punkt abgezogen, für Unkraut insgesamt höchstens zwei. Das Ergebnis wird auf 0 bis 2 begrenzt. Nach jeder versorgten Nacht kann auf einer noch nicht reifen, sauberen Pflanze mit 11,5 % Wahrscheinlichkeit Unkraut aufgehen. Es zählt frühestens in der folgenden Wachstumsnacht. Kompost und Pflegeabzug werden nach der Ernte zurückgesetzt.

## Einkochküche

Der dauerhafte Ausbau kostet 90 Münzen. Jeder Ansatz belegt einen von drei Plätzen und ergibt ein Glas derselben Qualität wie die Zutaten.

| Produkt | Zutaten | Kosten | Nächte | A-Grundpreis | Preisbonus |
| --- | --- | ---: | ---: | ---: | --- |
| Tomatensoße | 3 Tomaten | 4 | 1 | 56 | Herbst, Winter |
| Erdbeerkonfitüre | 2 Erdbeeren | 5 | 2 | 58 | Frühling, Winter |

Die Kosten und Zutaten werden vor dem Einstellen vollständig geprüft und dann einmal abgebucht. Ein Tageswechsel reduziert nur die Restzeit des ersten unfertigen Auftrags um eins. Auch bei einer Fertigstellung beginnt der folgende Auftrag frühestens mit dem nächsten Tageswechsel. Ein Glas braucht nach der Abholung einen Lagerplatz.

Bei festen Preisen bringen drei A-Tomaten zusammen 39 Münzen. Ein A-Glas Soße bringt 56, nach Abzug der vier Münzen für das Einkochen bleiben 52. Das sind 13 Münzen mehr als beim direkten Verkauf. Die einmalige Einrichtung hat sich unter diesen Annahmen nach sieben Gläsern bezahlt gemacht. Bei dynamischen Preisen ändern Angebot und Saison den Vergleich.

## Markt

Jede Ware hat einen eigenen Angebotswert S und eine Nachfrage N. Zu Beginn gelten S = 0 und N = 1. Im dynamischen Modus wird der Stückpreis kaufmännisch gerundet, mindestens eine Münze.

```text
Preis = Grundpreis × Qualität × Saison × Wetter × N × max(0,55 | 1 − 0,032 × S)
```

Der senkrechte Strich trennt die beiden Argumente der Maximumfunktion. Qualität liefert die Faktoren 0,80 / 1,00 / 1,35. Die Saison bringt in den genannten Jahreszeiten 1,12. Bei Regen bringen Salat und Erdbeeren zusätzlich 1,12. Sonst gelten Faktoren von 1. Feste Marktpreise verwenden nur Grundpreis und Qualität.

Jeder verkaufte Artikel erhöht S um eins. Eine Sammelzahlung addiert die nacheinander sinkenden Stückpreise. Am Tagesende sinkt S auf den größeren Wert aus 0 und dem abgerundeten Wert von 0,65 × S minus 1. Die Nachfrage ergibt sich aus 65 % altem Wert und 35 % eines gezogenen Werts von 0,73 bis unter 1,27. Sie bleibt zwischen 0,82 und 1,18. Gläser übernehmen nach jeder Nacht den Nachfragewert der jeweiligen Rohware. Angebotsdruck, Saison und Preisverlauf sind produktspezifisch. Der Regenbonus gilt nur für die genannten frischen Produkte. Das ist ein vereinfachter lokaler Markt. Konkurrenzhöfe und regionale Warenflüsse folgen später.

Beispiel für A-Radieschen am ersten Morgen. Die ersten drei Verkäufe bringen 12, 12 und 12 Münzen. Der Startauftrag für drei Radieschen zahlt 51 Münzen. Aufträge verbrauchen Ware, haben keine Frist und beeinflussen den Marktpreis nicht. Die Belohnung ist das aufgerundete Produkt aus Grundpreis, Stückzahl und 1,52. Offene Anfragen bleiben bestehen. Freie Plätze werden bis auf drei aufgefüllt. Gläser können ab dem Küchenausbau angefragt werden.

## Ausgaben und Kapazitäten

- Rucksack mit 24 Plätzen. Drei Ausbauten für 55, 110 und 180 Münzen bringen je 12 weitere Plätze.
- Lager mit 60 Plätzen. Drei Ausbauten für 95, 175 und 280 Münzen bringen je 40 weitere Plätze.
- Kompost kostet 3 Münzen, Futter 4, die breite Brause 145 und ein Regner 125. Blumen kosten 12, eine Bank 36, ein Busch 14, eine Laterne 28, ein Zaun 9 und Trittsteine 5.
- Ein Stück Ware belegt einen Platz. Saatgut und Hofbedarf werden gesondert geführt. Der Verkauf greift zuerst auf den Rucksack zu. Geforderte Lieferungen verbrauchen zuerst B-, dann A- und zuletzt Premiumware.
- Für zwei Hennen reicht eine Portion Futter. Füttern erhöht das Wohlbefinden über Nacht um 6, fehlendes Futter senkt es um 10. Einmal Streicheln pro Tag bringt 8 Punkte. Bei mindestens 50 von 100 nach der Nacht entstehen zwei Eier, sonst eines. Ohne Futter entstehen keine. Das Nest fasst sechs.
- Gesundheit sinkt bei Feldarbeit oder Bau um einen Punkt, mindestens auf 15. Unter 35 sinkt die Laufgeschwindigkeit auf 82 %. Ein Tag bringt 60 Punkte zurück. Ausruhen füllt auf 100 auf.
- Jede Ernte bringt 3 Wissenspunkte. Säen, Gießen, Düngen und Jäten bringen je einen. Ein erfüllter Auftrag oder Meilenstein bringt 2 Beliebtheitspunkte.

## Bau und Bodenwechsel

Das Versetzen kostet weder Münzen noch Gesundheit. Bodenwerte, letzte Ernte und Vormerkung gehören zum Beet. Wird es mit dem Spaten ganz entfernt, entfallen diese Werte. Ein neu angelegtes Beet beginnt mit den Startwerten. Die Bauhistorie hält höchstens 32 Schritte des laufenden Tages. Ein Rechteck zählt pro ausgeführter Zelle, eine Verschiebung pro Gruppe. Der Desktopclient zählt die laufende Arbeit zur Grenze von 80 Handgriffen. Die Browserfassung lässt zusätzlich eine laufende Arbeit zu.

## Zeit und Buchführung

Bei einfachem Tempo vergehen 1,35 Spielminuten pro aktiver Simulationssekunde. Die Uhr stoppt in Dialogen und bei Fokusverlust. Die Jahreszeiten dauern 7, 14 oder 28 Tage, voreingestellt sind 14. Bei Längenänderungen bleiben Jahr und Saison erhalten. Die Tagesnummer innerhalb der Saison wird bei Bedarf begrenzt.

Der Tagesgewinn ist der Saldo aller Zahlungen. Berichte enthalten getrennte Einnahmen, Ausgaben, Warenmengen, Qualitäten, Bestand, Gesundheit und Preisänderungen. Die Kontosumme ist Startkapital plus kumulierter Saldo einschließlich des laufenden Tages. Geplante Kostenarten wie Löhne oder Steuern werden in diesem Stand noch nicht erhoben.

## Regionale Anfragen ab 0.2.0

Die normale Preisberechnung bleibt erhalten. Der Talbote kann eine zusätzliche Anfrage aus vorhandenem Vorrat, Tagesernte, Beziehung und verfügbarem Käuferbudget ableiten. Die Lieferung zieht Waren in der Reihenfolge B, A und Premium ab und bucht Erlös, Gegenkonto und Ansehen genau einmal. Eine abgelaufene Anfrage hat keine Strafe. Die Zahlen und Regeln stehen in [AI_BALANCING.md](AI_BALANCING.md). Für übernommene Höfe ist diese Funktion zunächst aus.
