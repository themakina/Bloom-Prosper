# Spielregeln und Balance

## Wie wirkt Regen auf den Marktpreis?

Wenn es regnet und die Liefermenge gleich bleibt, bekommst du für Kopfsalat und Erdbeeren bei sonst gleichen Bedingungen denselben Marktpreis wie bei Sonne. Auch Hagel allein löst keinen Aufschlag aus. Führt Dauerregen, Trockenheit oder Spätfrost zu einem Engpass im Tal, steigt der Preis je nach betroffener Ware.

Die [Preisprobe](native/TalTests/PriceTests.cs) vergleicht den zweiten Tag bei Startwert 263, normaler Güte und einem Regentag ohne Lieferlücke. Die Beträge gelten für das erste Stück vor weiteren Verkäufen oder Lieferungen.

| Ware | Neuer Marktpreis | Frühere Rechnung mit 12 % Regenaufschlag |
| --- | ---: | ---: |
| Kopfsalat | 16,17 € | 18,11 € |
| Erdbeere | 18,62 € | 20,85 € |

Bereits vereinbarte Preise bleiben gültig. So zahlt der Dorfmarkt für einen früher zugesagten Kopfsalat weiterhin 18,11 €. Auch das damalige Höchstgebot von 23,72 € am Hofstand bleibt nach dem Laden erhalten.

**Regionales Angebot** · Eigene Verkäufe und Lieferungen der Nachbarhöfe erhöhen die angebotene Menge. Jedes weitere Stück senkt den Mengenfaktor um 3,2 Prozentpunkte bis auf 55 %. Bei vier Stücken beträgt er 87,2 %. Bei einem Knappheitsaufschlag von 15 % für diese Ware ergibt sich ein gemeinsamer Faktor von 0,872 × 1,15 = 1,0028. Die [Preisrechnung](native/Core/Trading.cs) berücksichtigt den Engpass einmal und rundet den Marktpreis nach der Güte je Stück auf Cent. Bei festen Marktpreisen zählen nur Grundpreis und Güte.

## Wie teuer ist ein frei gezogener Weg?

Neue [Geraden und Radiuswege](docs/Weitental2/SPIELTIPPS.md#wie-baue-ich-einen-weg-ohne-raster) kosten pro Quadratmeter 1 € für Kies oder 3 € für Pflaster. Ein neuer gerader Weg mit 3 m in Ost- und 4 m in Südrichtung ist 5 m lang. Bei einem Meter Breite kostet das Pflaster 15 €. Mit **Rücknahme** direkt nach dem Bau erhältst du den Kaufpreis zurück. Bereits belegte Wegfelder werden ausgelassen.

Im [Vergleich](docs/Weitental2/Tests31/Freibau-Linux.txt) kosten zwei aneinandergrenzende Hofstände je 68 €. Eine abgelehnte Überschneidung kostet nichts.

## Wurzelraum bei knapper Versorgung

Der Durchmesser der Wurzelzone wächst von 70 % bis zur vollen Breite. Beim Wiederaustrieb bleibt sie ausgewachsen. Die volle Breite beträgt bei flachen, mittleren und tiefen Wurzeln 90 %, 85 % oder 80 % des engeren normalen Reihen- oder Pflanzabstands. Die Dichte ändert die Positionen, der Platzbedarf bleibt an die Kultur gebunden.

Je Pflanze zählt die stärkste Überlappung mit einem lebenden Nachbarn derselben Aussaat. Für zwei gleich große Wurzelkörper mit dem Abstandsverhältnis x aus Abstand durch Durchmesser ergibt sich bei x unter 1 ein gemeinsamer Volumenanteil von 50 × (2 + x) × (1 − x)² Prozent. Die Rechnung rundet auf ganze Prozent. Die Ringe in der Karte zeigen die Ausdehnung von oben.

Nur bei aktivem Nährstoffmangel vor der Reife erhöht eine sichtbare Überschneidung den Wachstumsdruck um 1 bis 16 Punkte, proportional zum gerundeten Anteil. Das beeinflusst Stress und Wuchs über die bestehende Nachtberechnung. Das Beet verbraucht seine Nährstoffe einmal. Die Platzsuche ist kostenlos.

Beim [Radieschenpaar](docs/Weitental2/Tests31/Wurzelraum-Linux.txt) ergeben 28 cm Wurzelbreite und 16 cm Abstand 24 % Überlappung und bei Mangel vier zusätzliche Druckpunkte. Die [acht Vergleichsläufe](https://github.com/themakina/Bloom-Prosper/actions/runs/50489997702) mit je 12 Welten über 56 Tage stimmen in allen ausgegebenen Bilanzwerten mit dem [Ausgangsstand](https://github.com/themakina/Bloom-Prosper/actions/runs/50488442805) überein. Im normalen Lauf bleibt der erste Verkauf an Tag 4 und die Kasse am Jahresende bei 2.500,55 €.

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

**Was ändert die Börse im Tal?** (in Entwicklung auf main, BP-066.11 und BP-086.02) Auf neuen Höfen bewegt die Börse die Nachfrage jeder Ware jede Nacht, der Wochenmarkt bleibt. Mit ihr verkaufen drei [Nachbarhöfe](docs/Weitental2/SPIELTIPPS.md#wer-verkauft-noch-am-regionalmarkt) am Regionalmarkt. `Tal.Tests --boerse-balance 60 168` spielt den einfachen Hof der Messung in 60 Welten über drei Spieljahre, jede Welt ohne Börse, mit Börse samt Nachbarhöfen und mit Börse ohne Nachbarhöfe. Nach der ersten Woche stehen im Mittel 65,51 € ohne Börse in der Kasse, mit Börse 0,30 € mehr (+0,5 %, 31 Welten besser, 29 schlechter), die Nachbarhöfe haben dann noch nichts geliefert. An Tag 28 sind es 935,61 € ohne Börse, mit Börse und Nachbarhöfen 6,30 € weniger (−0,7 %), ohne Nachbarhöfe 5,51 € weniger (−0,6 %). Nach drei Jahren hat der Hof ohne Börse 8.781,24 €, mit Börse ohne Nachbarhöfe 20,25 € mehr (+0,2 %, 34 besser, 26 schlechter) und mit Börse und Nachbarhöfen 158,92 € weniger (−1,8 %, 8 besser, 52 schlechter). Die Börse verschiebt, welche Ware an welchem Tag gut bezahlt wird, nicht das Einkommen im Mittel. Die Nachbarhöfe kosten über drei Jahre rund 2 % der Kasse, weil ihre Lieferungen dieselben Waren billiger machen. Das ist ähnlich viel wie das Talgeschehen unter Bloom World und bleibt eine spürbare, aber keine bestimmende Herausforderung. Eine erste Fassung, die den Wochenmarkt durch den Kurs ersetzte, verlor in der ersten Woche 7 % und an Tag 28 6 % der Kasse, weil die ersten großen Verkäufe auf Freitage und Samstage fallen.

**Wie stark werden die Nachbarhöfe als Betriebe?** (in Entwicklung auf main, BP-086.03) Mit Betriebsbuch zahlen die Nachbarhöfe Pacht, Erntehilfen und Lager, wachsen nach vier Wochen Gewinn auf zwei oder drei Felder und reagieren auf deine Verkäufe. Dieselbe Messung `--boerse-balance 60 168` auf demselben Stand von main, einmal ohne und einmal mit Betriebsbuch: Nach der ersten Woche und an Tag 28 ändert sich an der Kasse nichts, größer wird ein Hof frühestens nach vier Wochen. Nach drei Jahren fehlen dem Hof mit Börse und Nachbarhöfen ohne Betriebsbuch 163,49 € gegenüber dem Hof ohne Börse (−1,9 %, 8 Welten besser, 52 schlechter), mit Betriebsbuch 247,54 € (−2,8 %, 3 besser, 57 schlechter). Die wachsenden Höfe kosten den einfachen Hof der Messung also rund einen weiteren Prozentpunkt seiner Kasse. Sie bleiben eine spürbare Konkurrenz, ohne den Hof zu bestimmen. In einer eigenen Messung mit dem Spieler der Balance-Messung über sechs Welten und 168 Tage geriet kein Nachbarhof in einen Kredit oder musste aufgeben.

**Was kostet dich das Hoftor der Nachbarhöfe?** (in Entwicklung auf main, BP-086.03) Am Erntetag verkauft ein Nachbarhof bis zur Hälfte seiner frischen Ernte direkt an Haushalte, die ihn stärker locken als dein Hof, siehe [Spieltipp](docs/Weitental2/SPIELTIPPS.md#wer-verkauft-noch-am-regionalmarkt). Dieselbe Messung `--boerse-balance 60 168` mit denselben 60 Welten, einmal auf dem Stand mit Betriebsbuch ohne Hoftor (Spielcode 4ed5111d) und einmal mit Hoftor (Spielcode 963ee75c): Woche 1 bleibt gleich, an Tag 28 hat der Hof mit Börse und Nachbarhöfen 7,45 € statt 7,43 € weniger als ohne Börse. Nach drei Jahren fehlen ihm mit Hoftor 233,64 € (−2,7 %, 3 Welten besser, 57 schlechter) statt 247,54 € (−2,8 %). Das Hoftor nimmt den Haushalten Bedarf und Geld, dafür kommt weniger Ware der Nachbarhöfe an den Regionalmarkt und drückt dort den Preis, in der Kernprobe der Nachbarhöfe 527 statt 838 Stück in 120 Tagen. Für den einfachen Hof der Messung, der jeden Tag am Markt verkauft, gleicht sich das fast aus. Haushalte, die seit drei Tagen nicht bei dir gekauft haben, zieht ein Nachbarhof nach der Regel mit 10 Punkten zusätzlich an. Wie stark das einen Hof trifft, der selten verkauft, misst diese Messung nicht, das zeigt erst die persönliche Abnahme. Der Messhof hat kein Dorfleben, die Erinnerungen der Haushalte (BP-083.05), die seit Spielcode bf97f416 die Bindung am Hoftor stärken oder lockern, wirken darin nicht.

**Was ändert das Weltmarkt-Modul?** (BP-066.12, abschaltbar, ohne Netz wirkungslos) Es verschiebt nur den Punkt, zu dem die Kurse der Börse nachts zurückkehren: halber Abstand der Teuerung einer Gruppe zur Teuerung aller Waren, höchstens ±5 %. Band, Nachtgrenze und Nachfrageband der Börse bleiben. `Tal.Tests --weltmarkt` misst mit einer Probelesung für November 2026 (Gemüse +9,2 %, alle Waren +2,7 %) in sechs Zwillingswelten über 112 Tage: Gemüse +3,2 %, Obst −1,7 %, Milch und Eier −2,2 %, Fisch +1,2 %, Schnittblumen ±0,0 %. `Tal.Tests --weltmarkt-balance 60 168` spielt den einfachen Hof der Messung in 60 Welten über drei Spieljahre mit Börse, jede Welt ohne Weltmarkt, mit der Novemberlesung und mit ihrem Spiegelbild um die Teuerung aller Waren (Gemüse −3,8 % statt +9,2 %). Ohne Weltmarkt stehen nach der ersten Woche im Mittel 65,63 €, an Tag 28 928,15 € und am Ende 8.796,18 € in der Kasse. Liegt Gemüse über der Teuerung, sind es +0,7 % (45 Welten besser, 15 schlechter), +3,4 % und +3,0 % (alle 60 besser), liegt es darunter −1,1 % (6 besser, 54 schlechter), −3,9 % und −3,2 % (alle 60 schlechter). Die Kasse des Gemüsehofs folgt damit etwa der Grundstimmung seiner Hauptware, die Grenze von 5 % hält auch die Wirkung auf die Kasse klein.

**Was ändert die KI-Spielleitung?** (in Entwicklung auf main, BP-088.03) `Tal.Tests --spielleitung-messung 60 112` vergleicht 60 Welten über 112 Tage mit Dorfrat und mit Spielleitung. Der Dorfrat plant je 28 Tage 2,12 Markttage und 1,53 Händler, im Mittel 7,0 Tage auseinander, an 41 % der Termine mit höchstens einem freien Tag dazwischen. Die Spielleitung plant 1,46 Markttage und 1,75 Händler, 8,2 Tage auseinander und ohne solches Gedränge. Gästetage gehen um etwa 9 % zurück, der Lohn der Haushalte nur um etwa 0,1 %.

**Wann gehen die Ziele aus?** Die Variante **Wachstum** kauft wie ein ehrgeiziger Spieler die heutigen Ausbauziele mit einmaligem Preis, sobald danach noch 40 € in der Kasse bleiben: den Erntekorb, je einen Hofstand, Geräteschuppen, Regenstation, Gewächshaus, Hühnerstall, Einkochküche und Fischteich und jede angrenzende Fläche. Nicht gezählt sind Personal, Tiere, Obstbäume, Erweiterungsmodule von Schuppen und Teich und die Gartengestaltung. In der ersten Messreihe über drei Spieljahre (`--balance 12 168`) hat sie alle 15 Ziele an Tag 76 erreicht, also im Sommer des zweiten Jahres. In 7 der 12 Jahreszeiten bleibt danach kein Ziel, und nach drei Jahren liegen 5.311 € ungenutzt in der Kasse. Ab dem zweiten Jahr verdient ein Hof mit acht Beeten rund 3.100 € im Jahr, gut 770 € je Jahreszeit. Personal bindet als Lohn laufend Geld; wie weit es die Lücke schließt, misst die nächste Stufe. Damit ein wachsender Hof in jeder Jahreszeit ein bezahlbares nächstes Ziel hat (Abnahme von BP-094.08), braucht das Spiel ab dem zweiten Jahr sechs bis acht weitere Ziele zwischen etwa 400 und 1.500 € mit spürbarem Nutzen und laufenden Kosten. Die Vorbilder machen es ähnlich: In Stardew Valley folgen auf die ersten Ausbauten teure Werkzeugstufen, Hausausbau und Gewächshaus, im Farming Simulator größere Maschinen und Produktionsketten mit Unterhalt. Die Messung baut die Gebäude, nutzt aber ihren Ertrag nicht (Hofstand, Stall, Küche, Teich), sie unterschätzt das Einkommen eines echten Spielers also eher. *(Seit 1.2.0.0.)*

**Stufe 3 (geplant, BP-094.08): Ziele ab dem zweiten Jahr.** Vorschlag in dieser Reihenfolge, jede Stufe mit der Variante Wachstum vorher und nachher gemessen: 1) Gewächshaustechnik (BP-045.01) mit Heizung und Lüftung als Ausbau des Gewächshauses, etwa 450 €, dazu Strom an kalten Tagen. 2) Weitere Gewächshäuser und Schuppen mit gestaffelten Preisen wie beim Land. 3) Hofladen (BP-065.25) als Ausbau des Hofstands, etwa 1.200 €, mit Strom und Bedienung. 4) Hoftechnik, die auf großen Flächen Gießen und Jäten spart, mit Wartung (BP-071.07). 5) Investitionskredit (BP-072.01), um ein Ziel vorzuziehen. Ziel der Stufe: in drei Spieljahren keine Jahreszeit ohne bezahlbares Ziel, und ein kleiner Garten bleibt ohne jeden Ausbau spielbar. Als erster Schritt hebt [Gäste im Tal](#wie-viel-mehr-kann-das-dorf-mit-gästen-kaufen) (BP-094.13) die Kaufkraft mit dem Ansehen, damit sich weitere Gewächshäuser verkaufen lassen. Als zweiter Schritt staffelt die [Baugebühr](#was-kostet-das-zehnte-gewächshaus) (BP-014.06) weitere Gewächshäuser und Schuppen. Der Variante Wachstum fehlen die Ziele weiter. Als nächster Schritt folgen [Dorfprojekte](docs/Weitental2/SPIELSPASS.md#was-soll-zuerst-kommen) (BP-088.05), die Hofware und Geld für sichtbare Vorhaben im Dorf binden.

**In Entwicklung auf main · Fertigkeiten der Hofleitung (BP-056.08).** Die Messung `--balance 12 168` vor und nach den Fertigkeiten (Ausgangsstand main `f3b6d6ce`, 20.12.) ergibt in allen neun Varianten dieselbe Ernte, dieselbe Kasse und dieselben erreichten Ziele. Nur die eigene Arbeit wird kürzer. Die Arbeitszeit je Tag sinkt bei Stand von 187 auf 185,5 min, bei Startgeld 45 von 185,5 auf 182,75 min, bei Landkauf von 187,5 auf 185,5 min, bei Wachstum von 192,25 auf 189,25 min und bei Ausbau von 393 auf 388,75 min. Nachlässig bleibt bei 114,5 min. In den zwölf Welten erreicht Gärtnern Stufe 1 um Tag 8 bis 11, Stufe 3 um Tag 28 bis 31 und Stufe 5 um Tag 89 bis 99. Handel erreichte in dieser Messung Stufe 3 um Tag 42 und Stufe 5 um Tag 134. Seitdem zählen Verladen und Entladen von Einkäufen im Fachmarkt nicht mehr, Handel wächst also langsamer. Die neue Messung dazu steht aus. Die Hausrezepte Zwetschgenröster ab Küche 2 und Quittenbrot ab Küche 4 (BP-070.08) kamen nach dieser Messung hinzu. Der Vorteil von höchstens 10 % je Fach, dazu 15 % für einen Kniff, macht Übung spürbar, ohne die Wirtschaft zu verschieben.

### Wie viel kann das Dorf abnehmen?

Am 19. Dezember wurde der [Ausbauversuch](native/TalTests/BalanceTrials.cs) auf Basis von `4e69876c` mit der überarbeiteten Messvariante aus `8ccc1ca7` erneut ausgeführt. Er ist mit `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --balance 12 168` im Release-Build enthalten. Jede der zwölf Welten läuft drei Jahre mit beiden Strategien. Wachstum kauft ein erstes Gewächshaus als Ziel. Ausbau bewirtschaftet die Häuser und kauft höchstens eines je Jahreszeit dazu, bis zu zwölf insgesamt. 40 € bleiben zurück. Wenn in der vorigen Jahreszeit mehr als fünf Prozent der Ernte verdarben, wartet der Betrieb mit dem nächsten Kauf. Beide verkaufen ganze Chargen, ohne Personal oder automatische Weltentscheidungen.

| Median aus zwölf Welten | Wachstum | Ausbau |
|---|---:|---:|
| Ernte in Stück | 632 | 951 |
| Verdorben in Stück | 0 | 77 |
| Arbeit in Minuten je Tag | 195 | 395 |
| Jahreszeiten ohne Ziel von zwölf | 7 | 4 |
| Kasse nach drei Jahren | 5.352,99 € | 4.955,68 € |

Jede Zeile verwendet separat den siebten sortierten Wert. Das ergibt keine Einzelbilanz. Zur Gegenprobe im Hof mit Startwert 263 verkaufte Wachstum alle 642 geernteten Stück. Ausbau investierte einmalig insgesamt 828 € in sechs Häuser. Von 969 geernteten Stück wurden 854 verkauft, 92 verdarben und 23 blieben übrig. Vor Verderb war für 86 Stück kein einziges Stück der jeweiligen Ware mehr erschwinglich. Für die übrigen sechs war ein Teilangebot möglich. Ob die neue Auswahl kleinerer Mengen die Bilanz verbessert, braucht einen eigenen Vergleich.

Die Geldbörsen der vier Haushalte dieses Hofs lassen sich gegenrechnen. 708 € zu Beginn, 14.323 € von außerhalb und 265,11 € aus dem Ort abzüglich 15.174,23 € für Hofkäufe ergeben 121,88 €. Es gab keine zusätzlichen auswärtigen Käufer. Die Endkasse enthält die Investitionen. Die Probe ändert weder Löhne noch Verkaufspreise. Vor der nächsten Ausbaustufe müssen Abnahme, Arbeitszeit und Verderb zusammen betrachtet werden.

### Wie viel mehr kann das Dorf mit Gästen kaufen?

Der Befund oben zeigt die Grenze: Ein Hof mit vielen Gewächshäusern erntet mehr, als die vier Haushalte bezahlen können. Ihr Geld kommt fast ganz von auswärts, zusammen rund 1.330 € je Jahreszeit. In Shop- und Hofsimulationen wächst die Kundschaft mit dem Ruf des Betriebs, etwa mit der Stufe eines Ladens. Deshalb bringt bei [Gäste im Tal](docs/Weitental2/SPIELTIPPS.md#hofchronik-ansehen-und-stammkunden) (BP-094.13) jeder Rang des Ansehens über „Neuer Hof“ den Haushalten 15 % mehr Lohn von auswärts. Ruhetage, Lohn aus dem Hofausbau und der Etat von höchstens 200 € bleiben. Der Hof bekommt kein Geld geschenkt, er muss seine Ware weiter verkaufen.

Gemessen mit `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --balance-ausbau 12 168`, das nur Wachstum und Ausbau spielt, und mit `--balance 12 168` für alle Varianten. Vorher heißt Stand `6fa5eb4a` ohne Gäste. Die Spalten mit 10 % und 20 % sind Gegenproben mit geändertem `Valley.GuestStep`.

| Median aus zwölf Welten, Variante Ausbau | vorher | 10 % je Rang | **15 % je Rang** | 20 % je Rang |
|---|---:|---:|---:|---:|
| Umsatz im 1., 2. und 3. Jahr (€) | 3.802 · 5.784 · 5.338 | 3.802 · 6.942 · 7.103 | 3.802 · 6.958 · 7.891 | 3.802 · 6.958 · 7.946 |
| Verdorben in Stück | 76,5 | 5 | 0 | 0 |
| Gewächshäuser | 6 | 10 | 10 | 10 |
| Jahreszeiten ohne Ziel von zwölf | 4 | 0 | 0 | 0 |
| Arbeit in Minuten je Tag | 393 | 410,5 | 408,25 | 407,75 |
| Spätester Feierabend | 18:54 Uhr | 20:34 Uhr | 21:42 Uhr | 21:42 Uhr |
| Kasse nach drei Jahren | 4.945,81 € | 7.222,47 € | 7.994,16 € | 8.194,65 € |

Die übrigen acht Varianten, darunter Stand, Nachlässig und Wachstum, ändern sich in keinem Wert. Ein Hof mit acht Beeten leert die Geldbörsen nicht, Gäste bringen ihm nichts, und der kleine Garten bleibt so fordernd wie vorher. Erst der Ausbauhof stößt an die Kaufkraft. Mit 15 % je Rang verkauft er seine ganze Ernte, betreibt bis zum Ende des dritten Jahres zehn Häuser und setzt im dritten Jahr 48 % mehr um als vorher, statt nach dem zweiten Jahr zu schrumpfen. 10 % lässt den Umsatz im dritten Jahr fast stehen und Ware verderben. 20 % bringt kaum mehr als 15 %, weil dann die Ernte begrenzt. Die neue Grenze ist die Arbeitszeit: Mit zehn Häusern endet der späteste Arbeitstag um 21:42 Uhr. Dort setzen Hoftechnik und Personal an. In drei Jahren erreicht der Ausbauhof 85 bis 90 Ansehen, also „Angesehener Betrieb“ mit 45 %. Höhere Ränge bis 90 % sind über längere Zeiträume noch nicht gemessen.

Ein Gästetag hebt den Lohn von auswärts für einen Abend auf 101 bis 150 %. Ihn setzt nur eine Spielleitung über `Valley.SetGuestDay`, etwa die KI-Marktlenkung. Die Messung oben enthält keinen Gästetag.

### Was kostet das zehnte Gewächshaus?

Mit Gästen betreibt der Ausbauhof zehn Gewächshäuser, und jedes kostete 138 €. Nach drei Jahren lagen 7.994,16 € ungenutzt in der Kasse, ab dem zweiten Jahr hatte das Geld kein Ziel mehr. Hof- und Aufbausimulationen staffeln deshalb den Preis weiterer Gebäude derselben Art, so wie dieses Spiel schon beim Land 50 % je Zukauf aufschlägt. Die [Baugebühr](docs/Weitental2/SPIELTIPPS.md#was-kostet-ein-weiteres-gewächshaus) (BP-014.06) verlangt für jedes weitere Gewächshaus und jeden weiteren Geräteschuppen die Hälfte des Grundpreises je vorhandenem Haus derselben Art, abgesteckte Baustellen eingeschlossen. Das zweite Gewächshaus kostet 207 €, das dritte 276 €, das zehnte 759 €. Im Eigenbau wird die Gebühr beim Abstecken fällig, sonst ließe sich die Staffel mit dem Eigenbau umgehen. Der Preisvorteil des Eigenbaus bleibt Grundpreis minus Material. Rückkauf und Abbau erstatten die Gebühr nicht. Versetzen und weitere Module eines Schuppens kosten keine Gebühr, alle anderen Bauten bleiben ungestaffelt.

Gemessen wie oben. Vorher heißt Stand `62507583` mit Gästen und ohne Gebühr. Die Spalten mit 25 % und 100 % sind Gegenproben mit geändertem `Valley.BuildStep`.

| Median aus zwölf Welten, Variante Ausbau | vorher | 25 % je Haus | **50 % je Haus** | 100 % je Haus |
|---|---:|---:|---:|---:|
| Preis des zehnten Gewächshauses | 138 € | 448,50 € | 759 € | 1.380 € |
| Baukosten der zehn Häuser | 1.380 € | 2.932,50 € | 4.485 € | 7.590 € |
| Gewächshäuser nach einem, zwei und drei Jahren | 2 · 6 · 10 | 2 · 6 · 10 | 2 · 6 · 10 | 2 · 6 · 10 |
| Umsatz im 1., 2. und 3. Jahr (€) | 3.802 · 6.958 · 7.891 | 3.812 · 6.822 · 8.141 | 3.812 · 6.988 · 7.882 | 3.829 · 6.857 · 8.078 |
| Verdorben in Stück | 0 | 0 | 0 | 0 |
| Jahreszeiten ohne Ziel von zwölf | 0 | 0 | 0 | 0 |
| Arbeit in Minuten je Tag | 408,25 | 387,25 | 397,5 | 406,25 |
| Spätester Feierabend | 21:42 Uhr | 20:46 Uhr | 21:19 Uhr | 21:31 Uhr |
| Kasse nach drei Jahren | 7.994,16 € | 6.557,72 € | 4.893,54 € | 1.881,97 € |

Die übrigen acht Varianten ändern sich in keinem Wert. Auch Wachstum baut nur je ein Nutzgebäude und zahlt keine Gebühr. Der Ausbauhof baut in jeder Spalte gleich schnell, denn ihn begrenzen Ernte, Fläche und Arbeitszeit, nicht das Geld. Die Gebühr wirkt deshalb vor allem als Ziel für das Geld ab dem zweiten Jahr. Im dritten Jahr setzt er mit zehn Häusern 7.882 € um, der Wachstumshof ohne weitere Häuser 4.532 €, also rund 335 € mehr je Haus. Mit 50 % trägt sich das zehnte Haus damit nach gut zwei Jahren. Nach drei Jahren liegt seine Kasse mit 4.893,54 € knapp unter den 5.310,63 € des Wachstumshofs, dafür setzt er 74 % mehr um. 25 % lässt 6.557,72 € ungenutzt. Mit 100 % trägt sich das zehnte Haus erst nach über vier Jahren, und der Ausbau brächte in drei Jahren weniger als gar kein weiteres Haus. Die kleinen Abweichungen bei Umsatz und Arbeitszeit kommen vom Lohn aus dem Hofausbau. Die Gebühr zählt wie jeder Bau zu den 5 % für die Haushalte und verschiebt Einkäufe um einzelne Tage.

### Was bringen die Dorfprojekte?

In Entwicklung auf main, nicht in 1.6.0.0. Die [Dorfprojekte](docs/Weitental2/SPIELTIPPS.md#dorfprojekte-unterstützen) (BP-088.05) verlangen zusammen 4.100 € und 132 Stück eigene Hofware. Der Dorfrat ruft sie über drei Jahre aus, höchstens eines je Jahreszeit und keines im Winter: frühestens an Tag 15, 43 und 71 im ersten Jahr, an Tag 127, 155 und 183 im zweiten und an Tag 239 im Frühling des dritten. So hat Geld auch in den Jahreszeiten ein Ziel, in denen der Wachstumshof oben keines hat.

Gemessen mit `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dorfprojekte-wert`. In drei Welten laufen je zwei gleiche neue Höfe bis Tag 336. Der eine gibt jedem Vorhaben am Tag des Aufrufs alles, der andere nichts. Gezählt wird in den 95 Tagen nach der letzten Einweihung der mögliche Lohn von auswärts der vier Haushalte, also was Gäste und Gästetage bei leerem Etat einbringen würden.

| Median aus drei Welten | ohne Gaben | mit allen Gaben |
|---|---:|---:|
| Gaben bis zur letzten Einweihung an Tag 241 | – | 4.100 € und 132 Stück |
| Möglicher Lohn von auswärts von Tag 242 bis 336 | 10.903,86 € | 13.525,71 € |
| Unterschied | – | 2.602,63 €, 23,9 % |

Die drei Welten liegen zwischen 2.600,49 € und 2.630,54 € auseinander. Der Probenhof verkauft nichts, deshalb bleiben die Etats voll und der tatsächlich gezahlte Lohn von auswärts ist in beiden Höfen 0. Rund 27 € mehr Kaufkraft am Tag bringt nur einem Hof Geld, der die Etats wie der Ausbauhof oben leert. Schöpft er sie ganz ab, sind die 4.100 € nach rund 150 Spieltagen zurück. Ein Hof mit acht Beeten merkt davon wenig. Markthütten bei Regen, der vierte Fisch, häufigere Wanderhändler und mehr Freundschaft je Gespräch zählt die Messung nicht. Der [Ausbauversuch](native/TalTests/BalanceTrials.cs) legt seine Höfe ohne Dorfleben an und kennt die Dorfprojekte noch nicht, siehe [offene Risiken](TECHNICAL_DEBT.md).

### Was bringt der Ausbau pro Arbeitsstunde?

In zwölf simulierten Höfen bringt der Ausbau in 168 Tagen 49,3 % mehr Ernte und erfordert 86,9 % mehr eigene Arbeitszeit einschließlich der Wege. Nach laufenden Ausgaben und vor Investitionen bleiben beim Wachstum **14,92 € je Arbeitsstunde**, beim Ausbau **8,31 €**. Das ist der Saldo aller zwölf Höfe geteilt durch ihre gesamte Arbeitszeit. Ein einzelner Standort kann davon abweichen.

| Variante | Ernte | Verkauf | Verderb | Bestand | Arbeit (min) | Einnahmen (€) | Laufende Ausgaben (€) | Operativer Saldo (€) | Investitionen (€) | Kasse (€) |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Wachstum · Hof 263 | 642 | 642 | 0 | 0 | 34.058,85 | 12.802,00 | 3.973,20 | 8.828,80 | 3.226,50 | 5.634,30 |
| Wachstum · 12 Höfe | 7.583 | 7.583 | 0 | 0 | 408.940,85 | 148.913,55 | 47.199,60 | 101.713,95 | 38.224,00 | 63.873,95 |
| Ausbau · Hof 263 | 969 | 854 | 92 | 23 | 60.142,80 | 15.174,23 | 6.334,05 | 8.840,18 | 3.916,50 | 4.955,68 |
| Ausbau · 12 Höfe | 11.323 | 10.106 | 882 | 335 | 764.407,10 | 179.847,57 | 73.967,30 | 105.880,27 | 47.056,00 | 59.208,27 |

Die Mengen sind Stückzahlen. Je Hof gilt Ernte = Rohverkauf + Verderb + Rest. Beide Strategien beginnen ohne Erntevorrat und mit 32 € je Hof. Die Kasse enthält Anfangsgeld und operativen Saldo abzüglich Investitionen. Es gibt hier weder Finanzierung noch Entnahmen oder Verarbeitung. Ein eigener Küchentest mit 500 € Startgeld verbraucht zwei Beeren für ein Glas Marmelade. Die Zutaten gehen nur einmal aus dem Bestand, das fertige Glas zählt einmal zum Bestand.

[Die Gegenrechnung nach Hof und Artikel](docs/Weitental2/Tests31/HofzieleSpiel-Linux.txt) entsteht mit `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --balance-bilanz 12 168`. Je Startwert läuft jede Strategie zweimal aus demselben gespeicherten Zustand. Die [Probe](native/TalTests/BalanceTrials.cs) kontrolliert Mengen und Kasse an jedem Tageswechsel und vergleicht die Schlussbilanzen. Reservierte Ware gehört weiterhin zum Bestand. Die Zahl der Tage ohne weiteres Kaufziel misst keine Spielmotivation.

### Wann lohnt sich Erbsensuppe?

Der Verkauf zweier Erbsen bringt im [Vergleichshof](native/TalTests/WorkshopTests.cs) 18,55 €. Wer stattdessen kocht, setzt beide Erbsen, zwei Liter Wasser, eine Nacht am Herd und 2,75 € ein. Der ausgewiesene Warenwert von 4,99 € ist dabei keine zusätzliche Abbuchung. Die Suppe hält laut Katalog 14 Tage, frische Erbsen drei. Solange kein Käufer feststeht, bleibt der spätere Erlös offen.

**Versuch über 168 Tage.** Zwölf ausgebaute Höfe spielen mit jeweils identischem Start. Die Vorschau allein ändert keinen der 2016 täglichen Speicherzustände. Die Küchenregel prüft vor dem Verfall ungebundene Paare, Rezept, Kapazität und Nachfrage. Bei gebündelten Wegen wartet der Test mit kleinen Marktladungen, soweit die Ware das zulässt. Alle Zahlen außer der Hofzahl sind Summen.

| Spielweise | Höfe mit weniger Rohverlust | Verdorbene Rohware | Ernte | Arbeit in Minuten | Operativer Saldo in € | Zutaten | Produkte verkauft |
|---|---:|---:|---:|---:|---:|---:|---:|
| Ausgangshof | — | 882 | 11323 | 764.407,10 | 105.880,27 | 0 | 0 |
| Küche | 4/12 | 868 | 11300 | 763.083,30 | 106.036,82 | 48 | 24 |
| Küche und Wege | 9/12 | 826 | 11295 | 751.234,15 | 106.073,55 | 36 | 18 |
| Nur Wege | 8/12 | 842 | 11348 | 754.078,00 | 105.741,80 | 0 | 0 |

Die Kombination spart 56 Stück Rohware und 13.172,95 Arbeitsminuten. Die Ernte sinkt um 28 Stück, der operative Saldo steigt um 193,28 €. Kein fertiges Produkt verdirbt. Allein die Küchenregel erreicht das Ziel von acht Höfen mit geringerem Verlust nicht. Schon die Kontrollreihe mit gebündelten Wegen verändert das Ergebnis. Aus diesen Versuchen folgt keine allgemeine Kaufempfehlung. Sie starten im Spiel keine selbsttätige Verarbeitung oder Lieferung.

[Protokoll mit den einzelnen Höfen](docs/Weitental2/Tests31/Erntevorrat-Linux.txt) · [Versuch wiederholen](docs/Weitental2/TESTING.md#absatz-vor-der-saat-und-nach-der-ernte)

### Was bringen Teilverkäufe?

[Die Vergleichsprobe](native/TalTests/BalanceTrials.cs) startet jede der zwölf Welten zweimal mit bytegleichem Hof. Die zweite Variante nimmt bei fehlender Kaufkraft je Listeneintrag eine bezahlbare Teilmenge an. Der Vergleich auf [29e28cbf](https://github.com/themakina/Bloom-Prosper/commit/29e28cbff115c7d8c292313b6a7974be222e7efdbd48b49862bbc484ed7964b6) ist mit `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --balance-teilmengen 12 168` im Release-Build wiederholbar.

| Summe aller zwölf Höfe nach drei Jahren | Ganze Charge | Teilmenge bei Bedarf |
|---|---:|---:|
| Geerntet | 11.323 | 11.351 |
| Verkauft | 10.106 | 10.077 |
| Verdorben | 882 | 976 |
| Restbestand | 335 | 298 |
| Umsatz | 179.847,57 € | 179.787,04 € |

1.441 Teilverkäufe betrafen 1.671 Stück. Der tägliche Arbeitsaufwand stieg in allen zwölf Höfen. In zehn Welten stieg auch der Verderb, in einer blieb er gleich und in einer sank er. In zwei Welten wurde ein Gewächshaus weniger gebaut. Die Folgeentscheidungen und Ernten können deshalb auseinanderlaufen. In sechs Fällen war die Endkasse höher, in sechs geringer. Einzelne Verkäufe können sich lohnen. Eine pauschale Automatik lässt sich aus dieser Probe nicht begründen.

**Stufe 2: Land wird mit jedem Zukauf teurer (seit 1.1.0.0).** Die erste Zukauffläche kostet weiter ihren Grundpreis aus dem Seed, jede weitere je bereits zugekaufter Fläche die Hälfte des Grundpreises mehr (`Valley.LandPrice`, `Valley.LandStep` = 0,5). Das folgt den Vorbildern, in denen große Ausbauten deutlich teurer werden als der erste. Wer klein bleibt, merkt davon nichts. Gemessen mit `--balance 12 112`, Variante Landkauf, acht Beete:

| Aufschlag je Zukauf | Alle sieben Flächen gekauft | Kaufpreis zusammen | Kasse nach zwei Jahren |
|---|---:|---:|---:|
| 0 % (bisher) | Tag 30 | 928 € | 4.642 € |
| 25 % | Tag 42 | 1.678 € | 3.961 € |
| **50 % (neu)** | **Tag 57** | **2.442 €** | **3.144 €** |

Der Kaufknopf im Planer und die Preisschilder auf der Karte zeigen den geltenden Preis, darunter steht der Grundpreis und der Aufschlag. Wer die neuen Flächen für mehr Beete nutzt, verdient schneller und kauft früher. Das zeigt die Messung noch nicht, weil sie bei acht Beeten bleibt.

**Nächste Schritte (noch nicht umgesetzt).** 1) Puffer am Anfang: Saatgut auf Anschreiben im Fachmarkt bis 20 €, bezahlt mit dem nächsten Verkauf, statt mehr Startgeld. 2) Weitere Ziele über das erste Jahr hinaus: neue Ausbauziele mit spürbarem Nutzen (zweiter Brunnen, größeres Gewächshaus, Hofladen) und die Messung mit genutzten Zukaufflächen. 3) Laufende Kosten im kleinen Rahmen: Grundsteuer oder Pacht je Beet ab Jahr 1, damit Größe eine Entscheidung bleibt. 4) Die Messung um Hitze, Gewitterguss und Hagel sowie um einen nachlässigen Hof ergänzen und prüfen, ob Vorwarnung und Gegenmittel den Schaden eines gepflegten Hofs unter einem Fünftel halten. Jeder Schritt wird mit `--balance` vor und nach der Änderung gemessen und hier eingetragen.

> 3D · 0.2.0.19 · Der Handstart bleibt bei 32,00 € und sechs Samen. Das separate Beispiel verwendet erspielte Anlagen. Die verglichenen Grafikprofile haben dieselben Anfangs- und Endstände je Szene. Sie ändern keine Nachfrage, Erträge oder Wasserbilanz.

### Wie schwer sind die Anliegen der Talgeschichte?

**In Entwicklung auf main (BP-094.14).** `Tal.Tests --geschichte-messung 6 168` spielt sechs Welten je 168 Tage mit den Strategien Wachstum und Grundhof, ohne die Anliegen gezielt anzugehen. Je Anliegen zählt die Messung, auf wie vielen Höfen es innerhalb seines Kapitels erfüllt wird, nach wie vielen Tagen und mit welchem Zuwachs je Tag. Die Mengen für Ernte, Verkauf und Umsatz erreichen alle Höfe, im Median nach 5 bis 11 von 14 Tagen. In mindestens der Hälfte der Welten erfüllt der Wachstumshof 24 und der Grundhof 20 der 36 Anliegen der ersten drei Jahre. Seit BP-094.19 misst sie jedes Kapitel an seiner Stelle im Katalog (`StoryInCatalogueOrder`), damit ein Anliegen in jeder Welt in derselben Jahreszeit gemessen wird. Im Spiel kann ein Kapitel früher kommen. Nie erfüllt werden Anliegen zu Tätigkeiten, die beide Strategien nicht spielen: Dorfanfragen, Dorfschau, Eier, Gläser, Personal, eigene Saat, Kreuzung und Fische. Die Mengen stehen in [Talgeschichte.psv](native/TalCore/Talgeschichte.psv) und gelten für Jahreszeiten von 14 Tagen. Vor einer Änderung die Messung mit denselben Welten wiederholen und Mengen nur senken.

**In Entwicklung auf main (BP-094.17).** Die zwölf Anliegen des vierten Jahres sind nicht gemessen. Ihre Mengen liegen bewusst niedrig: Vier Gläser Honig sind die kleinste Ernte, ein Ableger vom Sommeranfang füllt dafür bis etwa zum zwölften Tag den Honigraum. Zehn Liter Milch geben drei Ziegen an einem Melkgang mit vollen Eutern. Ein Vlies wächst 60 g am Tag und lässt sich ab 1 kg scheren, drei Portionen sind 1,5 kg. Darum bittet Leon erst im Herbst um Wolle, wenn ein Schaf aus dem Frühling oder Sommer genug trägt. Eine Messung über vier Jahre mit Bienen und Weidetieren steht aus.

**In Entwicklung auf main (BP-094.18).** Auch die zwölf Anliegen des fünften Jahres sind nicht gemessen. Orte und Freundschaften zählen als Zustand: Ein früher entdeckter Ort oder eine früher erreichte Stufe erfüllt das Anliegen mit dem Brief. Ein Streifzug entdeckt höchstens einen Ort, der Köhlerplatz zeigt sich ab dem vierten Streifzug, die alte Mühlenstelle ab dem fünften, die Weinbergmauern ab dem sechsten und die Reste der Fischerhütte ab dem zwölften. Gute Nachbarschaft, Freundschaft und enge Freundschaft brauchen 180, 360 und 600 Punkte. Ein Gespräch bringt 12, ein Lieblingsgeschenk 45 plus 5 je Güte, höchstens zwei Geschenke je Woche. Mit täglichen Gesprächen und zwei Lieblingsgeschenken je Woche kommen in 14 Tagen etwa 370 Punkte zusammen, die Lieblingsgeschenke kennt der Hof aber erst ab Nachbarschaft (60 Punkte). Gute Nachbarschaft gelingt so in einer Jahreszeit, Freundschaft knapp, enge Freundschaft mit Leon nur mit früherem Kontakt.

**In Entwicklung auf main (BP-094.22).** Auch die zwölf Anliegen des sechsten Jahres sind nicht gemessen. Die Gartenterrasse kostet im Direktbau 48 € und zählt sofort, wenn sie schon steht. Ein Kapitel dauert eine Jahreszeit und enthält damit genau eine Dorfschau, die zwei Medaillen müssen also an einem Schautag in zwei Klassen fallen, Bronze reicht. Vier Portionen Wolle sind 2 kg. Ein Vlies wächst 60 g am Tag bis höchstens 3 kg, ein Schaf, das ein Jahr lang nicht geschoren wurde, reicht allein. Zwölf Liter Milch geben drei Ziegen in zwei Melkgängen mit vollen Eutern. Die Herzensfreundschaft braucht 900 Punkte. Die erreichte Stufe sinkt nie, darüber verliert eine Freundschaft ohne Kontakt nach sieben Tagen 3 Punkte am Tag. Mit täglichen Gesprächen und zwei Lieblingsgeschenken je Woche kommen in einer Jahreszeit etwa 370 Punkte zusammen. Wer Hanna seit dem fünften Jahr nur als Freundin hat (360 Punkte), schafft das Anliegen in einer Jahreszeit nicht, ab enger Freundschaft (600 Punkte) gelingt es.

### Wann verdient ein Hof den Meisterbrief?

**In Entwicklung auf main (BP-094.15).** `Tal.Tests --meisterbrief-messung 6 185` spielt sechs Welten je 185 Tage mit eingeschalteter Talgeschichte und den Strategien Wachstum, Grundhof und Nachlässig, jede einmal ohne und einmal mit Dorfschau. Mit Dorfschau reicht der Hof an jedem Schautag je Klasse seine beste Charge ein. Die Zeilen nennen jeden Brief des Dorfrats am Ende eines Jahres mit den Punkten je Bedingung. In der Prüfung nach dem dritten Jahr kommt der Wachstumshof in allen Welten auf 6 von 12 Punkten: 89 Ansehen, 23 bis 25 Anliegen, 3.032 bis 3.266 € Jahresergebnis, 7 Anlagen und 11 verkaufte Waren. Der Grundhof ohne Ausbau kommt auf 4, der nachlässige Hof auf 2 Punkte. Mit Dorfschau gewinnt der Wachstumshof schon im ersten Jahr Gold und kommt in der Prüfung auf 8 bis 9 Punkte, er besteht in allen Welten. Der Grundhof kommt mit Gold auf 6 Punkte und verfehlt den Brief knapp, der nachlässige Hof mit einer Medaille auf 3 bis 4. Wer am Ausbau spart, braucht also einen weiteren Punkt aus Anlagen, Vielfalt oder Ansehen. Die Messung spielt die Kapitelfolge nach dem Hof (BP-094.19). Gegenüber der Folge im Katalog ändern sich die Punkte in 4 von 36 Läufen um einen, bestanden wird in denselben Welten, die erfüllten Anliegen weichen je Lauf um höchstens drei ab, im Mittel um ein halbes nach unten. Die Schwellen stehen in `MasterBook` in [Mastery.cs](native/TalCore/Mastery.cs). Vor einer Änderung die Messung mit denselben Welten wiederholen.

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

> Historische Münzrechnung. Für die laufende 3D-Fassung gilt die [Preisrechnung mit regionalem Angebot](#wie-wirkt-regen-auf-den-marktpreis).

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

Die normale Preisberechnung bleibt erhalten. Der Talbote kann eine zusätzliche Anfrage aus vorhandenem Vorrat, Tagesernte, Beziehung und verfügbarem Käuferbudget ableiten. Die Lieferung zieht Waren in der Reihenfolge B, A und Premium ab und bucht Erlös, Gegenkonto und Ansehen genau einmal. Eine abgelaufene Anfrage hat keine Strafe. Die Zahlen und Regeln stehen in [Gewichtung der damaligen Kaufanfragen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/Dorfleben.md#gewichtung-regionaler-kaufanfragen). Für übernommene Höfe ist diese Funktion zunächst aus.
