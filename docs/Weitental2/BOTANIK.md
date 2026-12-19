# Das Pflanzenbuch im Hofalltag

[Master](MASTER_CONCEPT.md) · [Auftrag mit allen 15 Abschnitten](BOTANIK_AUFTRAG.md) · [Namens- und Quellenverzeichnis](Pflanzenbestand.tsv) · [Probeläufe](TESTING.md) · [Anforderungsregister](../../FEATURE_REGISTRY.md)

## Arten, Kulturformen und Sorten

**In Entwicklung auf main** · Das Buch umfasst 340 Namen, darunter 331 Pflanzenbegriffe, acht Pilze und eine Flechte. Die 108 Ergänzungen ab FL-233 unterscheiden Arten und Kulturformen. So findest du Blumenkohl und Wirsing getrennt, obwohl beide zu *Brassica oleracea* gehören. Über [Sorten im Hofatlas](SPIELTIPPS.md#welche-sorten-kann-ich-anbauen) siehst du, was bereits spielbar ist. Ein Handelsname allein belegt weder Anbauwerte noch die Eignung zum Verzehr.

## Die Obstwiese

Die [vier Varianten des Kulturapfels](../Entwicklung/Kataloge.md) erweitern den früheren allgemeinen Baum. Diese Sorten erscheinen im Hofatlas und ändern die 231 historischen Namensbegriffe des Pflanzenbuchs nicht. Gleiche Sorten teilen sich keinen Fremdpollenbonus. Bramley kann ihn erhalten. Der Abstand allein entscheidet den Bonus nicht. Bei der Wahl zählen auch Alter, Lagerdauer, mögliche Frischverkäufe und die freie Küche. Die Daten bilden spielerische Zeiträume ab. Weitere Unterlagen, Krankheitsdruck, Insektenflug, individuelle Veredelung und regionale Bewährung bleiben Forschungs- und Ausbauaufgaben.

## Die erste Entscheidung am Beet

Öffne **Saatgut → Pflanzenbuch**, suche „Beta vulgaris“ und merke Mangold zum Vergleich. Mangold trägt bei guter Versorgung drei Ernten. Rote Bete beansprucht das Beet bis zur ersten Ernte länger, ist danach aber im Spiel zwölf Tage haltbar und lässt sich einkochen. Beide gehören zur selben Art. Beim Wechsel zwischen diesen Formen entsteht kein Fruchtfolgebonus.

Wähle die Dichte und öffne **Kosten und Erlös**. Das Buch rechnet die erste volle Ernte zum heutigen Dorfpreis abzüglich der Saat für das gewählte Muster. Jedes weitere Stück berücksichtigt die zusätzliche Marktmenge. Enger Anbau setzt ohne Pflegebonus bei Güte B an, sonst bei A. Der Vergleich lässt Nachschnitt, Wege, Dünger, Engpässe der Käufer und Ernteausfälle offen. Er verändert den Zustand des Hofes nicht. Erst **Saat kaufen** bucht Geld. Bereits vorhandene Saat lässt sich direkt über **Aussaat** einsetzen.

Erbse und Buschbohne bieten eine zweite Entscheidung. Nach der Reife kann man ernten oder zwei Nächte warten und im Inspektor eine Portion Saat gewinnen. Der Arbeitsauftrag räumt das Beet. Die Portion lässt sich wieder aussäen. Die wirtschaftliche Gegenleistung ist der entgangene Verkauf und die längere Belegung des Beets. Kreuzung, vererbte Merkmale, unterschiedliche Saatqualität und Saatguthandel zwischen Höfen sind noch offen.

## Welchen Zahlen kann man welche Bedeutung geben?

Das Spiel kennt 231 deutsche Ausgangsbegriffe. Davon entfallen 222 auf Pflanzen, acht auf Pilze und einer auf eine Flechte. Die 209 Zuordnungen enthalten Arten, Gattungen und bewusst offene Sammelbegriffe. Es gibt 18 Beetkulturen und einen Apfelbaum. Die verbleibenden 212 Begriffe sind Such- und Nachschlageeinträge. Ein Alias, ein Kultivar und ein Name in einer anderen Sprache erhöhen die Artenzahl nicht. Das langfristige Ziel bleibt bei mindestens 300–500 Pflanzenarten und 1.000–3.000 Sorten.

Die Quelle V08 ist Orientierung für den Gesamtauftrag. Der [Quellenindex](../../native/TalCore/Flora/Belege.psv) verweist auf eigenständig geprüfte ergänzende Belege. Für 82 Begriffe gibt es einen Bezug zu einer Fachquelle, dem deutschen Artenverzeichnis oder einem Warnhinweis. Ein solcher Bezug belegt immer nur den jeweiligen Aspekt. 149 weitere Zuordnungen bleiben Vormerkungen mit dem Verweis „auftrag“. Vor einer Freigabe müssen insbesondere die genaue Art, Verwechslungsrisiken, Standort und Nutzung geprüft werden. Der Katalog ist keine Bestimmungshilfe oder Anleitung zur realen Verwendung.

| Frage | Entscheidung im Spiel | Beleg und Grenze |
| --- | --- | --- |
| Mangold, Rote Bete, Zuckerrübe | Gemeinsames Taxon, zwei unterschiedliche Spielprofile | [Artenverzeichnis, Anlage](https://www.gesetze-im-internet.de/saatartverzv_1985/BJNR017620985.html) und [University of Minnesota](https://extension.umn.edu/garden-and-home/yard-and-garden/gardening-in-minnesota/growing-spinach-and-swiss-chard). Das Verzeichnis dient zur Namensprüfung. |
| Minze und Nussbaum | Gattungsbegriff, Art und Hybrid getrennt suchen | Kew, [Pfefferminze](https://powo.science.kew.org/taxon/450969-1) und [Walnuss](https://powo.science.kew.org/taxon/442427-1). Keine allgemeine Kreuzungsfreigabe. |
| Buschbohne | Keine rohe Zwischenmahlzeit. Ein gekochtes Handelsprodukt ist möglich. | [Bundesinstitut für Risikobewertung](https://www.bfr.bund.de/presseinformation/bohnen-nur-gegart-geniessen/). Spielküche und Werkzeiten sind abstrahiert. |
| Fliegenpilz, Frühjahrslorchel, gefährliche Pflanzen | Warnung im Buch und keine freigegebene Kultur | [BfR zu Pilzen](https://mobil.bfr.bund.de/cm/350/risiko_pilze.pdf) und Pflanzenquellen im Einzelverzeichnis. Eine fehlende Warnung sagt nichts über die Sicherheit einer Art aus. |
| Isländisch Moos | Eigener Filter für Flechten | [EMA](https://www.ema.europa.eu/en/medicines/herbal/lichen-islandicus). Keine spielbare Verwendung. |

## Biologie und Spielwerte

- Die [Profile](../../native/TalCore/Flora/Kulturen.json) definieren für neue Kulturen maximalen Modellhöhenwert in cm, eine von drei relativen Wurzelzonen, Lichtverträglichkeit, Klimagruppe, Nutzung, Wachstumstage, Schnittfolge, Haltbarkeit, Waren- und Küchenzuordnung. Die Zeiten sind komprimiert. Sie gelten für den Spielkalender mit standardmäßig 14 Tagen je Jahreszeit.
- Mindestfeuchte und N, P, K sind Werte auf der Spielskala 0–100. Für die zehn neuen Kulturen ändern sich Feuchtebedarf und Entnahme zwischen Aussaat, Wachstum und letztem Wachstumsschritt vor der Reife. Die Stufen sind keine gemessenen Feldkapazitäten. Hohe Dichte fordert zwei Saatportionen. Einzelexemplare wachsen auf einem vollständigen Beet und haben einen Ertrag von einer Spieleinheit je Ernte.
- Bei Sonne kann ein ausreichend hoher Nachbar südlich des Beets Schatten spenden. Das kann bei kühleliebenden Kulturen im Sommer helfen. Bei lichtbedürftigen Kulturen ist Beschattung selbst ein Risiko. Zwei dichte Nachbarbeete mit ähnlichem Wurzelraum konkurrieren bei aktiver Nährstoffregel. Eine kalte Jahreszeit belastet wärmebedürftige Kulturen. Getestet wird vor dem Wachstum aus demselben Tageszustand. Zwei belastete, ausreichend feuchte Wachstumstage senken die Güte um eine Stufe. Die Wirkung kann im Buch abgeschaltet werden. Bereits reife Ernten behalten ihre Güte.
- Das Glasdach schirmt in dieser Fassung die neuen Standortabzüge und den direkten Regen ab. Die Bewässerung bleibt erforderlich. Die alten Kulturen behalten ihre Bedarfsregeln und können Beschattung verursachen. Die Kalenderanzeige ist eine Spielorientierung. Es gibt weder freie Erträge durch Nachbarschaft noch einen pauschalen Stickstoffzuschlag für Erbsen. Tatsächlicher Austausch unterirdischer Wasser- und Nährstoffvorräte, Krankheiten, Staunässe, Bestäubungsnetz und Vererbung bleiben eigene Prüfziele.
- Alle vier neuen Rezepte benötigen zwei Stück einer Güte, 2 l Wasser, Kosten und Platz am Herd. Bete, Erbsen, Buschbohnen und Zucchini konkurrieren mit dem frischen Verkauf. Der jeweils älteste passende Bestand hat Vorrang. Arbeit, Abholung, Transport, Verfall und Bezahlung folgen den regulären Hofregeln.

## Bindende Zuordnung und offene Arbeit

Der [Originalauftrag](BOTANIK_AUFTRAG.md) bleibt im Wortlaut erhalten. Seine Einzelpunkte konkretisieren die bestehenden BP-Themen. Die Tabelle ersetzt keine Tests.

| Abschnitt | Fachliche Zuständigkeit | Nächste Abnahme |
| --- | --- | --- |
| 1, 2 und 13 | BP-035, 036, 114 | Taxa und vorläufige Bezeichnungen fachlich prüfen. Unterarten, Varietäten, Sorten und Herkünfte verlustfrei zuordnen. Pilze und Flechten separat halten. |
| 3 | BP-032, 034, 035, 040–042 | Bedarfswerte, Keimung, Standort und Lebenszyklen je Art nachweisen. Herkunft, pH, Wurzeltiefe, Klima, Vermehrungsform und Pflege unbekannt lassen, bis belastbare Daten vorliegen. |
| 4 und 5 | BP-030–035, 045, 101, 117 | Freie Positionen und Winkel, Reichweite, Kübel, Spaliere, weitere Anbausysteme und Einzelzustände. Vergleich von Bestandssimulation und Detailansicht mit identischer Erntebilanz. |
| 6 und 7 | BP-040–046 | Ressourcenbilanz je Nachbar, Bestäuber und natürliche Gegenspieler, Schadensverlauf, Prävention und abschaltbare Komplexität. |
| 8 | BP-032, 038, 039 | Fortpflanzung nach Art und Eignung zulassen, inkompatible Kreuzungen ablehnen. Generationen, Stammbäume, Stabilisierung, Saatbank und Lizenzen trennen. |
| 9 | BP-063, 065, 066, 070 | Artikel nur nach realem Rohstoffeinsatz liefern. Weitere Ketten für Öl, Fasern, Getränke, Handwerk und Baumschulware nach dem gleichen Prüfstandard. |
| 10 | BP-101, 117, 142 | Wuchsform, Stress, Wetter, Saisonwechsel, Schnitt und LOD bei großen Beständen und auf echten Zielgeräten abnehmen. |
| 11 | BP-037, 091, 134, 136, 138, 139 | Fachübergreifende Querverweise, Sorten, Herbarium, interaktiver Saatkalender und eigene Entdeckungen ergänzen. |
| 12 | BP-036, 114, 115 | Kontrollierter Import neuer Profile, Modellprüfung, Versionshistorie und weitere Editoren. |
| 14 und 15 | BP-003, 111, 113, 117, 142 | Vorherige Spielabläufe, Archivschutz, Handstart und vollständige Lieferkette mit jeder Veröffentlichung erneut prüfen. |

## Inhalte prüfen und Varianten erproben

Quelle sind die versionierten Dateien unter [Flora](../../native/TalCore/Flora/). Das [Verzeichnis](Pflanzenbestand.tsv) verbindet Namen, Taxa, Quellen, Spielprofile, Grafik- und Teststatus. Änderungen lassen sich mit der FL-ID in der Git-Historie verfolgen. Schema und Ausgabe gelten für diesen Katalog gemeinsam. Die gespeicherten Hofdaten enthalten nur Schlüssel und veränderliche Zustände.

~~~sh
python3 -B native/Tools/pflanzen.py --check
python3 -B native/Tools/pflanzen.py --set beet good.seed 8,25 --set beet good.rows 4 --draft Bete.json
~~~

Der zweite Befehl erzeugt einen getrennten Versuch mit anderem Saatpreis und vier Reihen. Der Versuch baut eine Kopie des Kerns und prüft ein Spieljahr je Anbauplan. Erst bei Erfolg entsteht die neue Datei. Gültige Felder und Bereiche stehen in [draft](../../native/Tools/pflanzen.py). Die Freigabe in den Spielkatalog erfolgt nach Prüfung der Unterschiede und erneuter Abnahme. Für geänderte Stammdaten erzeugt --export die Prüftabelle neu. Das Werkzeug ersetzt keine biologisch fachkundige Abnahme.
