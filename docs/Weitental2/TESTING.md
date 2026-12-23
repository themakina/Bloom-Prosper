# 1.6.0.0 · Prüfungen für Hof, Handel und Bedienung

## Pflegezeile am Offenstall, Rassennamen und Stand der Möbel

[Spielcode bf2aca3cfa92](https://github.com/themakina/Bloom-Prosper/commit/bf2aca3cfa9244b82014f2f6225d8b2640bc3688fcefa29b967264adadd14ebc) · [Prüfstand d61e0ab049b9](https://github.com/themakina/Bloom-Prosper/commit/d61e0ab049b9b5866316c65554975c9da52d67437aca7b7ed71715e3f3e6db3e) · [Vollständiger Prüflauf unter Linux](Tests31/Fensteroptik16-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Fensteroptik16-Linux.txt 'Fensteroptik Paket 16: Pflegezeile am Offenstall mit Abstand zum Titel, Schur und Melken bündig, Weidetierrassen ohne doppelten Namen, Stand des gewählten Möbelstücks im Kopf der Karte; voller Kern- und Clientlauf mit Hilfezielen und Gartenprobe' --tal-regen
```

In Entwicklung auf main, nicht in 1.6.0.0. Am Offenstall stand die zweizeilige Wirkung von „Pflege und Einstreu“ nur 17,5 Punkte unter dem Titel, „Schur und Melken“ begann sechs Punkte weiter rechts als die Zeilen darüber. Auf der Seite „Rassen“ stand unter Merinolandschaf und Rhönschaf der Rassename ein zweites Mal. Beim Einrichten nannte der Kopf der Karte das Maß, das die Zeile darunter schon zeigte.

- **Pflegezeile.** `CareRows` in [PastureWindow.cs](../../native/Tal/PastureWindow.cs) misst die Wirkung mit `Fold` wie `Twofold` beim Zeichnen. Braucht sie zwei Zeilen, rückt der Titel acht Punkte höher, und die erste Zeile steht 23 Punkte darunter. Eine Zeile bleibt, wo sie war. „Schur und Melken“ steht bündig mit Heuboden, Tränke und Pflege.
- **Rassennamen.** `GrazerLine` in [BreedPage.cs](../../native/Tal/BreedPage.cs) setzt unter ein Weidetier, das wie seine Rasse heißt, den Rufnamen der Hofform, etwa „Mutterschaf · 115,00 €“ unter Merinolandschaf.
- **Stand der Möbel.** `PieceState` in [FurnishTool.cs](../../native/Tal/FurnishTool.cs) vergleicht das gewählte Stück mit dem gebauten Haus: „Im Haus“, „Geändert“ bei anderem Platz, Richtung, Farbe oder Namen, „Aus dem Lager“ aus dem gebauten Möbellager, sonst „Neu“.
- **Proben.** `OK WEIDETIERE SPIEL` misst beide Lagen der Pflegezeile. `OK RASSEN IM SPIEL` prüft alle Weidetierzeilen auf einen doppelten Namen. `OK EINRICHTEN IM SPIEL` prüft den Stand nach Aufstellen, Kauf, Umbenennen, Strg + Z und Aufstellen aus dem Möbellager.
- **Gegenproben.** Vier Gegenproben auf dem Spielcode des Pakets scheitern wie erwartet. Mit der alten Lage der Pflegezeile, die Wirkung 17,5 Punkte unter dem Titel, meldet `--tal-weide` „Pflegezeile mit Abstand zum Titel“. Mit dem Rufnamen der Rasse in der Unterzeile meldet `--tal-rassen` Merinolandschaf und Rhönschaf. Mit dem Maß im Kopf der Karte meldet `--tal-einrichten` „Neue Spüle im Kopf der Karte · 1 × 1 m“, ohne den Fall des Möbellagers „Hobelplatz aus dem Lager im Kopf der Karte · Neu“.
- **Übrige Prüfzeilen.** Gegen den [Sammellauf 31](Tests31/Sammlung31-Linux.txt) ändern sich im Text nur `OK WEIDETIERE SPIEL`, `OK RASSEN IM SPIEL` und `OK EINRICHTEN IM SPIEL` um die neuen Prüfungen. `OK BODENFEUCHTE`, `OK BEETSTAND`, `OK KI-SKALA` und `OK Routenvergleich` weichen nur in Zahlen ab, wie schon zwischen früheren Läufen. Die 17 Schlüssel der Grafikprobe fehlen, weil dieser Lauf sie nicht anhängt. `OK PFLANZENRAT` stammt deshalb aus der Gartenprobe statt aus der Wetterprobe.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 32 mit Außenflächen, Dorfprojekten, Fischarten, Jahresvergleich, eigener Stimme und klarem Glas

[Spielcode 8da08c64757f](https://github.com/themakina/Bloom-Prosper/commit/8da08c64757f67f49ad28041ab36bf5fb946c4e5822e64cbf0f2d130d9f6c336) · [Prüfstand 3f0f40cc019c](https://github.com/themakina/Bloom-Prosper/commit/3f0f40cc019c90469b912bc93fb379aa7e20811b67ea59b6968851d2d2afb0ab) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung32-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung32-Linux.txt 'Sammellandung 32 mit Außenflächen zum Kaufen, eigener Stimme beim Plaudern und viertem Geschichtenbogen, klarem Glas wie im Zielbild, Dorfprojekten mit Beitrag des Hofs, Fischarten nach Tageszeit und Wetter und Höfen im Jahresvergleich, Grafikprobe und Gartenprobe als Zusatzläufe, unter Linux. Windows und persönliche Abnahme offen.' --tal-grafik --tal-regen
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Außenflächen aus [#310](https://github.com/themakina/Bloom-Prosper/pull/310), die Dorfprojekte und Fischarten aus [#266](https://github.com/themakina/Bloom-Prosper/pull/266), den Jahresvergleich der Höfe aus [#313](https://github.com/themakina/Bloom-Prosper/pull/313), die eigene Stimme beim Plaudern und den vierten Geschichtenbogen aus [#315](https://github.com/themakina/Bloom-Prosper/pull/315) und das klare Glas aus [#318](https://github.com/themakina/Bloom-Prosper/pull/318), die mit [PR 321](https://github.com/themakina/Bloom-Prosper/pull/321) nach `main` kommen. Die Proben stehen unter [Außenflächen kaufen und nutzen](#außenflächen-kaufen-und-nutzen), [Dorfprojekte mit Beitrag des Hofs](#dorfprojekte-mit-beitrag-des-hofs), [Fischarten nach Tageszeit und Wetter](#fischarten-nach-tageszeit-und-wetter), [Fischarten und Dorfprojekte nach der Sammellandung 30](#fischarten-und-dorfprojekte-nach-der-sammellandung-30), [Höfe im Jahresvergleich](#höfe-im-jahresvergleich), [Eigene Stimme und vierter Geschichtenbogen auf dem Stand der Sammellandung 30](#eigene-stimme-und-vierter-geschichtenbogen-auf-dem-stand-der-sammellandung-30) und [Klares Glas wie im Zielbild](#klares-glas-wie-im-zielbild). Die Einzelläufe `Aussenflaechen-Linux.txt`, `Dorfbewohner-S30-Linux.txt`, `Dorfprojekte-Linux.txt`, `Dorfprojekte-Sammlung25-Linux.txt`, `Dorfprojekte-Sammlung27-Linux.txt`, `Fischarten-Linux.txt`, `Fischarten-Sammlung29-Linux.txt`, `Fischarten-Sammlung30-Linux.txt`, `Jahresvergleich-Linux.txt`, `Jahresvergleich-S30-Linux.txt`, `Klarglas-Linux.txt`, `Stimme-Plaudern-Linux.txt` und `Vierter-Bogen-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Die Außenflächen aus [#310](https://github.com/themakina/Bloom-Prosper/pull/310) entstanden auf dem Stand der Sammellandung 28, die Dorfprojekte aus [#266](https://github.com/themakina/Bloom-Prosper/pull/266) liefen zuerst auf dem der Sammellandung 23, die Fischarten darauf zuerst auf dem der Sammellandung 27. Die eigene Stimme und der vierte Geschichtenbogen aus [#315](https://github.com/themakina/Bloom-Prosper/pull/315), das klare Glas aus [#318](https://github.com/themakina/Bloom-Prosper/pull/318) und der Jahresvergleich aus [#313](https://github.com/themakina/Bloom-Prosper/pull/313) entstanden auf dem Stand der Sammellandung 29. #266, #313 und #315 zogen vorher den Stand der [Sammellandung 30 mit Rindern und Kuhmilch, Hilfe zu den Steuern, laufendem Hof, Folgen und Zielring in der Ego-Ansicht](#sammellandung-30-mit-rindern-und-kuhmilch-hilfe-zu-den-steuern-laufendem-hof-folgen-und-zielring-in-der-ego-ansicht) nach. Im Sammellauf stehen alle auf dem Stand der [Sammellandung 31 mit Zustandszeichen auf schmalen Schaltflächen, Schiefer mit Flechten und Zoomhinweis in der Ego-Ansicht](#sammellandung-31-mit-zustandszeichen-auf-schmalen-schaltflächen-schiefer-mit-flechten-und-zoomhinweis-in-der-ego-ansicht). #313 kommt direkt hinter #266, weil beide die Zeile 086.04 der Teilfunktionen tragen.

Im Spielcode trafen sich die Pakete an drei Stellen. Die Ladeprüfung eines Streifzugs in [Outskirts.cs](../../native/TalCore/Outskirts.cs) nimmt jetzt die eigene Außenfläche aus #310 und die Tageszeit am Talbach aus #266 zugleich an. In [PriceGuard.cs](../../native/TalTests/PriceGuard.cs) folgen die Schritte „Außenflächen“ und „Dorfprojekte“ aufeinander, [Program.cs](../../native/TalTests/Program.cs) kennt beide Kurzläufe `--aussenflaechen` und `--fischarten`. Git mischte den Rest ohne Konflikt: `ChatLines` in [Friendship.cs](../../native/TalCore/Friendship.cs) trägt die eigene Stimme aus #315 und die Zeile zum Dorfprojekt aus #266, [Wegweiser.psv](../../native/TalCore/Wegweiser.psv) die Suchwörter für Land und Karte aus #310 und das Thema Dorfprojekt mit den neuen Fischen aus #266. Beim Plaudern sind es damit zwölf Themen, der [Inhaltsbestand](../Entwicklung/Inhaltsbestand.md) nennt sie. Teilfunktionen und KI-Register tragen die Zeile 086.04 aus #313 mit den Bezügen aus #266.

Die Regel „Zeichen verdeckt“ aus der Sammellandung 31 läuft im selben Client über alle Fenster, die eine Probe öffnet, auch über Land und Karte aus #310, die Freunde im Dorf aus #315, Dorfprojekt, Umland und Räucherkammer aus #266 und die Seite Höfe im Jahresvergleich aus #313. Sie meldet keinen Befund. `OK SCHALTFLÄCHEN REGELN` prüft dabei 58 Ansichten. `OK DAUERLAUF` zählt 201 statt 202 Zufallsgriffe, 117 statt 82 Ernten, 252 statt 238 verkaufte Stück, 10 statt 9 Streifzüge, 30 statt 19 Funde, 9 statt 8 Gespräche und 3 statt 5 Geschenke als im Lauf der Sammellandung 31, genau wie der Lauf der Fischarten und Dorfprojekte nach der Sammellandung 30, weiterhin ohne Befund P0 bis P2.

Das klare Glas ändert das Bild. Der Sammellauf hängt deshalb wie die Sammellandung 31 die Grafikprobe an. Sie meldet 21 eigene Prüfzeilen, eine mehr als die [Sammellandung 31 mit Zustandszeichen auf schmalen Schaltflächen, Schiefer mit Flechten und Zoomhinweis in der Ego-Ansicht](#sammellandung-31-mit-zustandszeichen-auf-schmalen-schaltflächen-schiefer-mit-flechten-und-zoomhinweis-in-der-ego-ansicht) mit 20, darunter neu `OK KLARGLAS`, und wiederholt 81 Zeilen der Läufe davor. Goldlicht, Dachhaut, Abendsonne und Pfützenhimmel sind damit auch mit dem klaren Glas grün. Danach prüft die Gartenprobe (`--tal-bench --tal-regen`) Horste und Mischkultur. Sie meldet 51 eigene Prüfzeilen, darunter `OK BLÜTENHORSTE` und `OK MISCHBEET`, so viele wie in der Sammellandung 31, und wiederholt 71 Zeilen der Läufe davor.

Kern-, Client- und Hilfelauf haben 1466 OK-Zeilen, zehn mehr als die [Sammellandung 31 mit Zustandszeichen auf schmalen Schaltflächen, Schiefer mit Flechten und Zoomhinweis in der Ego-Ansicht](#sammellandung-31-mit-zustandszeichen-auf-schmalen-schaltflächen-schiefer-mit-flechten-und-zoomhinweis-in-der-ego-ansicht) mit 1456, dazu kommen die 21 eigenen Zeilen der Grafikprobe und die 51 der Gartenprobe. Neu sind `OK AUSSENFLÄCHEN`, `OK AUSSENFLÄCHEN IM PREISSCHUTZ`, `OK AUSSENFLÄCHEN IM SPIEL`, `OK DORFPROJEKTE`, `OK DORFPROJEKTE IM PREISSCHUTZ`, `OK DORFPROJEKTE IM BILD`, `OK FISCHARTEN`, `OK FISCHARTEN IM SPIEL`, `OK JAHRESVERGLEICH` und `OK JAHRESVERGLEICH SEITE`. `OK FREUNDSCHAFT` und `OK FREUNDE IM DORF` prüfen die eigene Stimme, `OK DORFGESCHICHTEN` und `OK DORFGESCHICHTEN IM FENSTER` den vierten Bogen, `OK DORFNACHRICHTEN` und `OK DORFNACHRICHTEN ZUR WETTERLAGE` die freie Kopfzeile des Jahresvergleichs. Mit den Fischen und dem Dorfprojekt zählen Katalog, Ressourcenregister, Preiswege, Schauordnung, Hofchronik, Umland, Räucherkammer, Anlässe, Börse, Nachbarhöfe, Spielleitung, Wegweiser und Möglichkeiten mehr. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 135 statt 125 Erzeugnisse in der Schauordnung, 1185 statt 1170 Karten im Katalog, 708 statt 693 spielbare Karten im Ressourcenregister, 94 statt 93 Anleitungen im Wegweiser, 630 statt 585 Vorschauen ohne Wirkung im Preisschutz, 148 statt 140 Entscheidungen auf geladenen Kopien, 174 statt 158 Kauf- und Rückkaufwege, 25651 statt 25057 durchsuchte Methoden in `OK Dezimalumrechnung`, 58 statt 57 Ansichten in `OK SCHALTFLÄCHEN REGELN`, 41288 statt 40958 Ziele in `OK SCHALTFLÄCHEN FORMAT` und 188 statt 186 Einstiege in `OK HILFEZIELE`.

### Außenflächen kaufen und nutzen

BP-012.05 kommt aus [#310](https://github.com/themakina/Bloom-Prosper/pull/310), entstanden auf dem Stand der Sammellandung 28. Neu sind `OK AUSSENFLÄCHEN`, `OK AUSSENFLÄCHEN IM PREISSCHUTZ` und `OK AUSSENFLÄCHEN IM SPIEL`.

Neu in BP-012.05: Ab dem zweiten Ring um den Hof steht in gut jedem dritten Gebiet ohne Ort, Fundstelle und Nachbarort Land zum Verkauf. Heuwiese, Streuobstwiese, Waldstück und Fischweiher bewirtschaftet die Hofperson selbst, Schafweide und Acker sind verpachtet und bringen Pacht ohne Gang. Nutzung, Lage, Größe, Verkäufer, Pächter und Grundpreis folgen fest aus Startwert und Gebiet, der Spielstand hält nur gekaufte Flächen fest. **Zur Fläche** zeigt Lage, Ertrag und Preis, **Kaufen** bucht die Fläche als Grundstück, das nicht zur Hoffläche zählt, **Hingehen** holt den Ertrag der Jahreszeit und **Weg herrichten** kürzt den Gang. Bis zu acht Flächen je Hof, jede weitere ein Viertel teurer.

- **Flächen und Preise.** `OK AUSSENFLÄCHEN` prüft 6 Nutzungen, 12 Lagen und 14 Verkäufer. In fünf Gegenden liegen 4530 Flächen nur in freien Gebieten, 97 davon bis sechs Gebiete weit. Gekauft wird erst nach dem Erkunden, die erste Fläche für 253,00 €, die zweite ein Viertel teurer, mehr als acht gehen nicht.
- **Weg, Ertrag und Pacht.** Der Weg für 30,00 € kürzt den Gang von 186 auf 154 Minuten. Im späten Frühling bringt die Heuwiese 264 kg Heu, ohne Heuboden für 47,52 € an den Nachbarhof, mit Offenstall 120 kg auf den Heuboden. Die Streuobstwiese gibt 14 Früchte von 4 Bäumen, der Acker 43,32 € Pacht am ersten Herbstmorgen, der Weiher 2 Fische mit der Angel und 17 beim Abfischen, im Winter ist er zu. 36 Aufträge unterwegs werden abgewiesen, 12 falsche Speicherteile abgelehnt.
- **Preisschutz.** `OK AUSSENFLÄCHEN IM PREISSCHUTZ` prüft sieben Vorschauen ohne Wirkung, Kauf, Gänge und Pachtmorgen auf geladenen Kopien, drei Käufe und einen Weg für genau den angezeigten Preis, keinen davon zweimal, 264 kg Heu ohne Heuboden für genau 47,52 € und nie als Ware, Obst ohne Geld, 32,66 € Pacht einmal am ersten Herbstmorgen und keinen zweiten Gang am selben Tag.
- **Bedienung.** `OK AUSSENFLÄCHEN IM SPIEL` misst die Texte von 27236 Flächen aus 30 Gegenden in Ansicht und Zeiger. Die Heuwiese an der Langenweide zeigt sich erst nach einem echten Gang mit Fähnchen, Lage am Zeiger und **Zur Fläche**. Sie kostet 253,00 €, der Weg für 30,00 € kürzt den Gang von 186 auf 154 Minuten. Der Gang über **Hingehen** mit Schild am Ausgang und Speichern unterwegs bringt 264 kg Heu für genau 47,52 €. Der Acker ist an Bauer Alois Gschwendtner verpachtet, kostet 204,13 € und braucht keinen Gang. Die Hofsuche führt hin, 157 Bedienflächen bleiben ohne Überlagerung.

Windows und die persönliche Abnahme stehen aus.

### Dorfprojekte mit Beitrag des Hofs

BP-088.05 kommt aus [#266](https://github.com/themakina/Bloom-Prosper/pull/266). Neu sind `OK DORFPROJEKTE` und `OK DORFPROJEKTE IM PREISSCHUTZ` im Kern und `OK DORFPROJEKTE IM BILD` im Spiel. `OK Auszeichnungskatalog` prüft auch die Stufe „Seele des Dorfes“: Wer alle sieben Vorhaben verspricht, verlangt alle sieben.

#### Dorfprojekte im Dorf

Neu in BP-088.05: Auf einem neuen Hof mit Dorfplatz ruft der Dorfrat über drei Jahre sieben Vorhaben aus, zusammen 4.100 € und 132 Stück Hofware. Gaben gehen in Teilen aus Hofkasse und Hoflager. Nach zwei Bautagen steht das Vorhaben im Dorf und wirkt dauerhaft. [Dorfprojekte unterstützen](SPIELTIPPS.md#dorfprojekte-unterstützen)

- **Kern.** Die [Kernprobe](../../native/TalTests/ProjectTests.cs) (`--dorfprojekte`) prüft den Katalog, einen Probenhof ohne Dorfleben und die Markthütten mit zwei Teilgaben, acht Sperren mit Grund, Bau und Einweihung an Tag 17 mit 30 Punkten Freundschaft und Gästetag 115 %. Am Markttag im Regen stehen vier Haushalte unter den Hütten. Im Probendorf und in fünf weiteren Dörfern stehen drei Hütten mit einer freien Zelle dazwischen, Leon verkauft an Arbeitstagen aus einer davon, und die Festtafel eines großen Jahreszeitenfests steht in allen 24 Fällen neben den Hütten. Danach gibt die Probe den übrigen sechs Vorhaben am Tag des Aufrufs alles und prüft je die Wirkung: Markttag 125 %, vier Fische am Talbach, Wanderhändler mit 50 % Neigung, Feste bis 150 %, vier Punkte mehr je Gespräch und zehn Prozentpunkte mehr Gäste jeden Abend. Dazu kommen vier Stufen der Hofchronik, Laden bytegenau und manipulierte Spielstände.
- **Preisschutz.** `OK DORFPROJEKTE IM PREISSCHUTZ` ([PriceGuard](../../native/TalTests/PriceGuard.cs), `--preisschutz`) prüft acht Vorschauen ohne Wirkung und vier Gaben nach dem Laden. Das Geld steht genau einmal auf dem Konto „Dorfprojekte“, die Ware verlässt das Hoflager genau einmal, acht ungültige Gaben buchen nichts.
- **Spiel.** Die [Clientprobe](../../native/Tal/ProjectChecks.cs) (`--tal-check --tal-dorfprojekt`) öffnet das Fenster vor dem Aufruf ohne Gaben. Am Tag des Aufrufs führen Hofpost-Karte, Posteingang, Talbote, Dorfkalender und Hofsuche hinein. Sie gibt 50 € und den Rest, knappe Ware als „4 Stück“ und den Rest jeder Klasse. Nach der Einweihung stehen drei Markthütten, Leon verkauft an seinem Arbeitstag aus einer davon ohne eigenen Stand, am Markttag zeigen die Hütten Ware statt Ständen. Nach allen sieben Einweihungen stehen Blumenkübel, Tränke, Terrasse, Schild und Lichterketten im Bild. Die Zeilen aller Vorhaben passen in ihre Fenster, und die Bedienregeln melden nichts.
- **Messung.** `--dorfprojekte-wert` gehört nicht zum Kernlauf. In drei Welten gibt ein Hof alles, ein gleicher Hof nichts. In den 95 Tagen nach der letzten Einweihung bringen die Gaben den vier Haushalten 2.602,63 € oder 23,9 % mehr möglichen Lohn von auswärts, siehe [Balance](../../GAME_BALANCE.md#was-bringen-die-dorfprojekte).
- **Gegenproben.** Ohne die Hütten in Leons Standwahl stand er in Dorf 70 neben ihnen, `--dorfprojekte` scheiterte an „Leon verkauft aus einer Markthütte · Dorf 70“. Ohne den Abstand der Festtafel zu den Hütten deckte Dorf 1 die Tafel des Frühlingsfests über einer Hütte, die Probe scheiterte an „Festtafel neben den Markthütten · Dorf 1 · fruehlingsfest“. Ohne die freie Zelle zwischen den Hütten scheiterte sie an „Drei Markthütten mit Abstand · Probendorf“. Ohne die Art in der Kennung von Leons Stand blieb im Bild am Morgen der Einweihung der alte Stand stehen, `--tal-check --tal-dorfprojekt` scheiterte an „Leon verkauft aus einer Markthütte · 1000000|0|20,-2“. Mit den ersten, längeren Texten der Wertung Dorfprojekte meldete der volle Clientlauf „Text der Wertungen passt nicht · dorf_1“.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Windows und die persönliche Abnahme stehen aus. Alle sieben Vorhaben bleiben persönlich zu spielen.

### Fischarten nach Tageszeit und Wetter

BP-047.14 entstand auf den Dorfprojekten aus [#266](https://github.com/themakina/Bloom-Prosper/pull/266). Neu sind `OK FISCHARTEN` im Kern und `OK FISCHARTEN IM SPIEL` im Spiel.

#### Fischarten am Talbach

Neu in BP-047.14: Am Talbach und im Auensee beißen neben Bachforelle und Flussbarsch der Bachsaibling, die Äsche, der Hecht, der Zander und der seltene Wels, jeder nur zu seiner Jahreszeit, Tageszeit und bei seinem Wetter. Es zählt die Uhrzeit der Ankunft am Wasser. Jede Art hat eine Räucherware, Anlässe im Gasthof oder am Markt und zählt für die neue Wertung **Fischarten**. [Wann beißt welcher Fisch?](SPIELTIPPS.md#wann-beißt-welcher-fisch)

- **Kern.** Die [Kernprobe](../../native/TalTests/OutskirtsTests.cs) (`--fischarten`) prüft den Katalog der fünf Arten mit Schonzeit, Preis, Käufer, Tierkarte, Räucherware, Dorfschau und Weltmarkt. 75 Beißregeln für drei Tageszeiten und fünf Wetterlagen vergleicht sie mit der Beschreibung, dazu die Grenzen um 9 und 18 Uhr. Ein Gang um 7 Uhr angelt am Morgen, einer um 12 Uhr am Tag und einer um 17:55 Uhr wegen des Wegs am Abend. Die Tageszeit steht im Auftrag und bleibt nach dem Laden gleich, drei falsche Aufträge weist das Laden ab. In 216 Fällen gehen Arten mit Beißzeit Forelle und Barsch auf der Tageskarte voraus. Mit echten Gängen und Tageswechseln fängt Hof 263 jede neue Art in fünf Gängen über 72 Tage, den Wels an 2 von 6 trockenen Sommerabenden. Danach zählt die Wertung Fischarten dieselben Arten wie die Hofchronik, und die Marktfrau lehnt jeden Fisch als Geschenk ab.
- **Räucherkammer, Anlässe und Hofchronik.** `OK RÄUCHERWAREN` räuchert Schleie, Bachforelle, Flussbarsch, Bachsaibling, Äsche, Hecht, Zander und Wels über das Weltmenü und verkauft sie, `OK RÄUCHERKARTEN` zählt neun Räucherwaren. `OK ANLÄSSE DER ANFRAGEN` findet für jede Ware und Jahreszeit mindestens zehn von 384 Anlässen. `OK Auszeichnungskatalog` zählt 153 Auszeichnungen in 43 Wertungen mit 496 Punkten, die Dorfschau ordnet 135 Erzeugnisse.
- **Spiel.** Die [Clientprobe](../../native/Tal/OutskirtsChecks.cs) (`--tal-check --tal-umland`) misst die Zeilen des Talbachs für jede Jahreszeit, Tageszeit und jedes Wetter. Am Sommermorgen nennt das Fenster den Saibling und „Abends auch Wels“, der Hinweis auf **Losgehen · Talbach** die Beißzeiten. Kurz vor 18 Uhr startet der Gang über das Fenster als **Abendfang**, der Fang entspricht der Vorschau und liegt im Lager. Die Räucherkammer zeigt alle neun Arten, sperrt den Hecht ohne Fang mit dem Weg ins Umland und räuchert den Wels. Nach Speichern und Laden ist der Hof gleich, und die Bedienregeln melden in sechs Ansichten nichts.
- **Gegenproben.** Mit der Abfahrt statt der Ankunft am Wasser scheiterte `--fischarten` an „Abends am Talbach · Bachforelle, Flussbarsch“. Ohne den Vorrang der Arten mit Beißzeit scheiterte sie an „Vorrang am Tag 5 · morgens“. Ohne den Ausblick auf später am Tag zeigte das Fenster am Sommermorgen „Im Herbst neu: Hecht“, und `--tal-check --tal-umland` scheiterte an „Talbach am Morgen“. Die erste Fassung der Clientprobe rechnete diese Zeile selbst nach und blieb dabei grün. Seitdem liest sie die Zeilen, die das Fenster zeichnet.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Windows und die persönliche Abnahme stehen aus. Ob sich die Beißzeiten beim Spielen lohnend anfühlen, bleibt persönlich zu prüfen.

### Fischarten und Dorfprojekte nach der Sammellandung 30

Die [Fischarten](#fischarten-am-talbach) und die [Dorfprojekte](#dorfprojekte-im-dorf) aus [#266](https://github.com/themakina/Bloom-Prosper/pull/266) zogen vor der Sammlung den Stand der [Sammellandung 30 mit Rindern und Kuhmilch, Hilfe zu den Steuern, laufendem Hof, Folgen und Zielring in der Ego-Ansicht](#sammellandung-30-mit-rindern-und-kuhmilch-hilfe-zu-den-steuern-laufendem-hof-folgen-und-zielring-in-der-ego-ansicht) nach. Hilfeziele, Anleitungen und Möglichkeiten zählen das Dorfprojekt mit, Dorfschau und Hofchronik die Wertung Fischarten (153 Auszeichnungen in 43 Wertungen) und neben der Kuhmilch die neuen Fische (135 Erzeugnisse), das Ressourcenregister 1185 Karten und die Räucherkammer neun Räucherwaren.

#### Echos und Anlässe für die neuen Fische und die Kuhmilch

- **Echos der Lieferungen.** Seit der Sammellandung 29 hat jede gefragte Ware im ersten Jahr acht Echos je Jahreszeit. Bachsaibling, Äsche, Hecht, Zander, Wels und ihre Räucherware hatten nur die fünf bis sechs allgemeinen Sätze ihres Betriebs. Jetzt teilen sie sich im Gasthof die Sätze über Fisch vom Hof und die Spezialitäten im Saal, Räucherhecht und Räucherwels am Markt die Sätze über Räucherfisch ([Lieferechos.psv](../../native/TalCore/Lieferechos.psv)). Die Kuhmilch aus der Sammellandung 30 bringt vier eigene Sätze im Gasthof mit, zusammen sind es 251. `OK ECHO DER LIEFERUNGEN` nennt wieder mindestens 8 Sätze je Ware, Jahreszeit und Jahr, im Lauf vor der Ergänzung waren es 5.
- **Anlässe der Anfragen.** `OK ANLÄSSE DER ANFRAGEN` prüft 384 Anlässe, darunter acht für die Kuhmilch in Café und Gasthof. Jede neue Art und jede neue Räucherware hat im ersten Jahr je Jahreszeit zwei bis vier eigene Anlässe, zusammen zehn bis zwölf zur Wahl, keiner kommt öfter als bei jeder vierten Anfrage. Das erfüllte die Regel der Sammellandung 29 schon ohne neue Zeile.

#### Gaben im Dorfprojekt mit Platz für das Zustandszeichen

Die Zeilen mit Gaben im Fenster **Dorfprojekt** stehen 44 statt 40 Punkte auseinander ([ProjectWindow.cs](../../native/Tal/ProjectWindow.cs)). Mit der Regel „Zeichen verdeckt“ aus [PR 308](https://github.com/themakina/Bloom-Prosper/pull/308) meldete `--tal-dorfprojekt` vorher die Schlösser der gesperrten Gaben „1 Stück“ in allen sieben Körben, weil die Marke auf der Oberkante die Gabe der Zeile darüber berührte. Mit dem neuen Abstand meldet sie keine, `--tal-umland` und `--tal-raeucherkammer` blieben mit der Regel ohne Befund. Seit der Sammellandung 31 läuft die Regel in jedem Clientlauf mit, im Sammellauf meldet sie in den Fenstern der Pakete keinen Befund.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Windows und die persönliche Abnahme stehen aus.

### Höfe im Jahresvergleich

Der Jahresvergleich der Höfe (BP-086.04) kommt aus [#313](https://github.com/themakina/Bloom-Prosper/pull/313), entstanden auf dem Stand der Sammellandung 29. Am ersten Morgen eines neuen Jahres halten die Nachbarhöfe ihren Jahresstand fest, auch wenn sie angehalten sind, und dein Hof Umsatz, Ergebnis und verkaufte Feldfrüchte des abgelaufenen Jahres. In der ersten Woche druckt der Talbote in einer freien Kopfzeile die Zeile „Jahresvergleich · Jahr …“ mit deinen Plätzen. Sie öffnet die Seite **Höfe im Jahresvergleich** mit den vier Höfen nach Umsatz, Ergebnis, Stück und Marktanteil, dazu Medaillen und Ansehen deines Hofs. Die Proben stehen unter [Nachbarhöfe am Markt](#nachbarhöfe-am-markt).

Neu sind `OK JAHRESVERGLEICH` und `OK JAHRESVERGLEICH SEITE`. In der ersten Woche von Jahr 2 belegt die Zeile des Jahresvergleichs die freie Kopfzeile. Darum steht die Nachricht aus dem Dorf in `OK DORFNACHRICHTEN` an 27 statt 32 von 80 Tagen im Talboten, der Jahresvergleich an 6 Tagen unter Wetterlage und Jahreszeit, an einem vollen Tag fehlt er. `OK DORFNACHRICHTEN ZUR WETTERLAGE` zählt 3 statt 7 von 30 Morgen mit Lage im Talboten, mit Preis, Hofküche, Ernte und Wetter weicht an 26 statt 31 von 80 Morgen nur die Erntezeile. Mit den Dorfprojekten aus #266 kann die Zeile zum Dorfleben auch ein Vorhaben nennen, die Kernprobe rechnet die Tage aus den freien Kopfzeilen nach.

Windows und die persönliche Abnahme stehen aus.

### Eigene Stimme und vierter Geschichtenbogen auf dem Stand der Sammellandung 30

Die eigene Stimme beim Plaudern (BP-058.15) und der vierte Bogen der Geschichten (BP-058.19) kommen aus [#315](https://github.com/themakina/Bloom-Prosper/pull/315). Beide Pakete entstanden auf dem Stand der [Sammellandung 29 mit Möbeln im Eigenheim, Erinnerungen am Hoftor, Gamepad, Nachrichten bis ins fünfte Jahr und Geschichten nach der Haltung](#sammellandung-29-mit-möbeln-im-eigenheim-erinnerungen-am-hoftor-gamepad-nachrichten-bis-ins-fünfte-jahr-und-geschichten-nach-der-haltung) und zogen vor der Sammlung den Stand der [Sammellandung 30 mit Rindern und Kuhmilch, Hilfe zu den Steuern, laufendem Hof, Folgen und Zielring in der Ego-Ansicht](#sammellandung-30-mit-rindern-und-kuhmilch-hilfe-zu-den-steuern-laufendem-hof-folgen-und-zielring-in-der-ego-ansicht) nach.

Beim Nachziehen der Sammellandung 30 mischte Git den Spielcode ohne Konflikt. In [Friendship.cs](../../native/TalCore/Friendship.cs) steht der Markttipp ohne Verb aus der Sammellandung 30 neben der eigenen Stimme, [FriendTests.cs](../../native/TalTests/FriendTests.cs) prüft beides in `OK FREUNDSCHAFT`. BP-058.15 in [Funktionen.psv](../Hofgarten/Funktionen.psv) nennt die eigene Stimme und den Markttipp, der [Inhaltsbestand](../Entwicklung/Inhaltsbestand.md) die eigenen Sätze und die Zahlen der Sammellandung 30.

Neue Texte stehen in `OK FREUNDSCHAFT` mit der eigenen Stimme neben dem Markttipp, in `OK FREUNDE IM DORF` mit den 168 eigenen Sätzen im Fenster und in `OK DORFGESCHICHTEN` mit 20 Kapiteln je Person. `OK DORFGESCHICHTEN IM FENSTER` misst 208 statt 161 Kapiteltexte und 513 statt 388 Titel, Bitten und Ankündigungen.

#### Vierter Bogen der Geschichten

Neu in BP-058.19: Nach Kapitel 15 erzählen die vier Personen im Wochenabstand fünf weitere Kapitel. Der vierte Bogen steht in `OK DORFGESCHICHTEN`, die Fenstermessung der 208 Kapiteltexte in `OK DORFGESCHICHTEN IM FENSTER`.

- **Kern.** Die [Kernprobe der Geschichten](../../native/TalTests/TaleTests.cs) (`--dorfgeschichten`) zählt 20 Kapitel je Person, 208 Fassungen, 64 Bitten und 32 Fassungen nach der Haltung, die alle direkt vor der Grundfassung stehen. Ein Kapitel 21 weist die Tabelle ab. Auf einem Hof ohne Entscheidungen erzählen alle vier Personen ihre 20 Kapitel, eine Woche nach Kapitel 15 kündigt die Seite Kapitel 16 an. Schenkt eine Kopie des Hofs Hanna vor Kapitel 18 Lauch, erzählt sie die Fassung mit Emils Suppe, der Hof ohne Geschenk die Grundfassung.
- **Spiel.** `OK DORFGESCHICHTEN IM FENSTER` misst alle 208 Kapiteltexte mit den Namen aus dem Spielstand in höchstens drei Zeilen, dazu Titel, Bitten mit ihrem längsten Stand und Ankündigungen bis Kapitel 20 in einer Zeile.

#### Eigene Stimme beim Plaudern

Neu in BP-058.15: Geburtstag, Fest, Wetter, Jahreszeit, Hof, Einkauf und Dorfschau sagt jede Person mit eigenen Sätzen. Die eigene Stimme steht in `OK FREUNDSCHAFT`, die Fenstermessung der 168 Sätze in `OK FREUNDE IM DORF`.

- **Kern.** Die [Kernprobe der Freundschaft](../../native/TalTests/FriendTests.cs) (`--freundschaft`) zählt 168 eigene Sätze in 18 Anlässen aus [Freundschaft.psv](../../native/TalCore/Freundschaft.psv), je Person und Anlass mindestens zwei, keinen davon bei zwei Personen. An drei Regentagen sagen alle vier Personen verschiedene eigene Sätze, die Mühle jeden ihrer drei Regensätze einmal. Die Ansage für morgen folgt dem eigenen Satz. Zwei Tage vor der Dorfschau nennen alle Namen und Tage, die Jahreszeit endet mit der Ware, die Einkaufstage tragen ihre Zahl. Ein Beet in Kultur steht in der Einzahl, zwei in der Mehrzahl, ein reifes Beet wieder in der Einzahl. Am Fest nennt jede Zeile das Fest mit „zum“, am Geburtstag beginnt sie mit „Heute habe ich Geburtstag.“. Punkte, Modellwahl und Speicherstand der übrigen Abschnitte von `OK FREUNDSCHAFT` bleiben gleich. `OK DORFGESCHICHTEN`, `OK TAGESABLAUF`, `OK GEDÄCHTNIS` und `OK DORFLEBEN` bleiben im selben Lauf grün.
- **Spiel.** `OK FREUNDE IM DORF` misst alle 168 Sätze mit den längsten Angaben und den Namen im Spielstand, beim Wetter mit der breitesten Ansage für morgen, samt Punkten in höchstens drei Zeilen des Fensters **Freunde im Dorf**.

Windows und die persönliche Abnahme stehen aus.

### Klares Glas wie im Zielbild

Das klare Glas (BP-021.04) kommt aus [#318](https://github.com/themakina/Bloom-Prosper/pull/318), entstanden auf dem Stand der Sammellandung 29. Im [Zielbild](../vision/Bloom-Prosper-Premium-UI-Target.png) sieht man durch das Glasdach des Gewächshauses klar auf Tomaten und Blätter. Im Schaugarten lag am Morgen nach dem Regen ein gleichmäßiges weißes Punkteraster aus Regenperlen und ein bläulich milchiger Schleier auf dem Glas.

- **Perlen nach Bildpunktgröße.** Der Glasshader in [BuildingSurfaces.cs](../../native/Tal/BuildingSurfaces.cs) misst mit `fwidth`, wie viele Tropfenzellen auf einen Bildpunkt fallen. Perlen, die kleiner als etwa anderthalb Bildpunkte wären, verschwinden, ab etwa fünf Bildpunkten Durchmesser bleiben sie ganz. Nur noch knapp jede zweite Zelle trägt eine Perle, und Perlen leuchten kaum noch von selbst. Die Regel gilt für Klarglas und Hausfenster, die bisherige Abblendung zwischen 10 und 31 m bleibt.
- **Klareres Glas.** Grundtrübung, Perlen, Beschlag, Dichtrand, Dachschimmer und Walzglanz decken halb so stark, die Scheibenmitte ohne Perlen und Glanz 0,024 statt 0,053, der Walzglanz höchstens 0,24 statt 0,50. Der gespiegelte Himmel wird nicht mehr zusätzlich blau verstärkt. Sonnenglanz und der streifende Blick bleiben. Hausfenster bleiben undurchsichtig.
- **Probe.** `OK KLARGLAS` läuft in der Grafikprobe (`--tal-grafik`) nach `OK PFÜTZENHIMMEL`. Sie liest die Regeln im Shader von Klarglas und Fensterglas und rechnet mit der echten Kamera auf jedem sichtbaren Glasdreieck des Gewächshauses nach, wie viele Tropfenzellen bei 1920 × 1080 Bildpunkten auf einen Bildpunkt fallen. In der Startansicht sind es im Median 0,26, Perlen liegen auf 0 % statt 96 % des Glases. Aus 3,5 m sind es 0,02, Perlen liegen auf 99 %.
- **Bildvergleich.** Im Schaugarten um 7:38 Uhr unter Linux mit Softwaredarstellung misst das Glasdach über den Tomaten: Sättigung 0,30 (Zielbild 0,39, vorher 0,19), Rot zu Blau 1,35 (Zielbild 1,49, vorher 1,12), fast weiße Bildpunkte 1,1 % (Zielbild 7,5 %, vorher 10,6 %). Die Helligkeit sinkt von 0,55 auf 0,48 (Zielbild 0,54), weil weniger Himmel und mehr Innenraum durchscheint. Ohne Glas läge die Sättigung bei 0,49.
- **Gegenprobe.** Mit dem alten Shader aus main scheitert die Probe an „Perlen nach Bildpunktgröße“.

Windows, Grafikkarte und die persönliche Abnahme stehen aus. Bei 4K fallen in der Startansicht nur halb so viele Tropfenzellen auf einen Bildpunkt, dort bleibt etwa ein Zehntel der Perlen sichtbar. Der Innenraum des Gewächshauses wirkt dunkler als im Zielbild.

## Sammellandung 31 mit Zustandszeichen auf schmalen Schaltflächen, Schiefer mit Flechten und Zoomhinweis in der Ego-Ansicht

[Spielcode 455a185f4381](https://github.com/themakina/Bloom-Prosper/commit/455a185f43813c0bd203609fcef71c6a3a7c1b3768a3e5d86d3a3d606daac534) · [Prüfstand 869c99a59ffb](https://github.com/themakina/Bloom-Prosper/commit/869c99a59ffb46cdf982b9790eb789f809332737b2036dc050cff153d19b3c17) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung31-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung31-Linux.txt 'Sammellandung 31 mit Zustandszeichen schmaler Schaltflächen auf der Oberkante, Regel „Zeichen verdeckt“ in jedem Fenster, Steuerkreuz der Landkarte als Blättertaste, Schiefer mit Flechten wie im Zielbild, Zoomhinweis in der Ego-Ansicht und Kamerakurs von vorn, Grafikprobe und Gartenprobe als Zusatzläufe, unter Linux. Windows und persönliche Abnahme offen.' --tal-grafik --tal-regen
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft den Schiefer mit Flechten aus [#309](https://github.com/themakina/Bloom-Prosper/pull/309), die Zustandszeichen schmaler Schaltflächen mit der Regel „Zeichen verdeckt“ und dem Steuerkreuz der Landkarte aus [#308](https://github.com/themakina/Bloom-Prosper/pull/308) und den Zoomhinweis in der Ego-Ansicht mit dem Kamerakurs von vorn aus [#312](https://github.com/themakina/Bloom-Prosper/pull/312), die mit [PR 314](https://github.com/themakina/Bloom-Prosper/pull/314) nach `main` kommen. Die Proben stehen unter [Schiefer mit Flechten wie im Zielbild](#schiefer-mit-flechten-wie-im-zielbild), [Zustandszeichen auf schmalen Schaltflächen](#zustandszeichen-auf-schmalen-schaltflächen) und [Zoomhinweis in der Ego-Ansicht und Kamerakurs von vorn](#zoomhinweis-in-der-ego-ansicht-und-kamerakurs-von-vorn). Die Einzelläufe `Bedienung-Ego-Zoom-Linux.txt`, `Fensteroptik14-Linux.txt`, `Fensteroptik14-S29-Linux.txt`, `Schieferflechten-Linux.txt` und `Schieferflechten-S28-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Die Fensteroptik 14 aus [#308](https://github.com/themakina/Bloom-Prosper/pull/308), der Schiefer aus [#309](https://github.com/themakina/Bloom-Prosper/pull/309) und der Zoomhinweis aus [#312](https://github.com/themakina/Bloom-Prosper/pull/312) entstanden auf dem Stand der Sammellandung 28, der Schiefer zuerst auf dem der Sammellandung 27. Im Sammellauf stehen alle auf dem Stand der [Sammellandung 30 mit Rindern und Kuhmilch, Hilfe zu den Steuern, laufendem Hof, Folgen und Zielring in der Ego-Ansicht](#sammellandung-30-mit-rindern-und-kuhmilch-hilfe-zu-den-steuern-laufendem-hof-folgen-und-zielring-in-der-ego-ansicht).

Git mischte den Spielcode ohne Konflikt. [Architecture.cs](../../native/Tal/Architecture.cs) trägt neben den Rindern aus der Sammellandung 30 und den Möbeln aus der Sammellandung 29 Maße und Farbe des Schiefers aus #309. `VillageHouse` in [VillageArchitecture.cs](../../native/Tal/VillageArchitecture.cs) blieb seit der Sammellandung 28 unverändert, der Tokenhash in `Signaturen.psv` aus #309 gilt darum weiter. [EgoView.cs](../../native/Tal/EgoView.cs) und [EgoLook.cs](../../native/Tal/EgoLook.cs) tragen den Ring am Ziel aus der Sammellandung 30 und den Zoomhinweis aus #312 an verschiedenen Stellen, [GuideSheet.cs](../../native/Tal/GuideSheet.cs) das Hilfethema für die Steuern und den Kamerakurs von vorn.

Die Regel „Zeichen verdeckt“ aus #308 läuft im selben Client über alle Fenster, die eine Probe öffnet, auch über das Einrichten am Eigenheim aus der Sammellandung 29, die Rinder im Offenstall und die Seite Steuern aus der Sammellandung 30. Im ersten Sammellauf traf sie im Möbellager das gesperrte „Hingehen“ eines gewählten Stücks: Seine Beschriftung füllt die Ecke, und die Marke auf der Oberkante berührte „Verkaufen“ in der Reihe darüber, die nur 6 Punkte entfernt lag. In [FurnishTool.cs](../../native/Tal/FurnishTool.cs) steht die zweite Reihe der Handgriffe deshalb 10 Punkte unter der ersten, das Schloss sitzt frei auf der Oberkante (BP-021.28). Die Fensteroptik fand dieselbe Stelle auf dem Stand der Sammellandung 29. Ihr neuer Kopf von #308 bringt dieselben Werte, geprüft im Lauf `Fensteroptik14-S29-Linux`, und kommt ohne Änderung am geprüften Baum in die Sammlung. Danach meldet die Regel keinen Befund. `OK SCHALTFLÄCHEN REGELN` prüft dabei 57 Ansichten. `OK DAUERLAUF` zählt dieselben Zufallsgriffe, Ernten, Verkäufe, Ansätze in der Küche, Streifzüge, Geschenke und Dorfanfragen wie im Lauf der Sammellandung 30, weiterhin ohne Befund P0 bis P2.

Der Schiefer ändert das Bild. Der Sammellauf hängt deshalb die Grafikprobe an. Sie meldet 20 eigene Prüfzeilen, so viele wie die [Sammellandung 28 mit Wiesenblumen, Laubgrün, Sperlingen und Fensteroptik 11 bis 13](#sammellandung-28-mit-wiesenblumen-laubgrün-sperlingen-und-fensteroptik-11-bis-13) mit 20, und wiederholt 81 Zeilen der Läufe davor, darunter `OK SCHIEFERFLECHTEN`. Goldlicht, Dachhaut, Abendsonne und Pfützenhimmel sind damit auch mit dem neuen Schiefer grün. Danach prüft die Gartenprobe (`--tal-bench --tal-regen`) Horste und Mischkultur mit der neuen Regel. Sie meldet 51 eigene Prüfzeilen, darunter `OK BLÜTENHORSTE` und `OK MISCHBEET`, so viele wie in der Sammellandung 28, und wiederholt 71 Zeilen der Läufe davor.

Kern-, Client- und Hilfelauf haben 1456 OK-Zeilen, eine mehr als die [Sammellandung 30 mit Rindern und Kuhmilch, Hilfe zu den Steuern, laufendem Hof, Folgen und Zielring in der Ego-Ansicht](#sammellandung-30-mit-rindern-und-kuhmilch-hilfe-zu-den-steuern-laufendem-hof-folgen-und-zielring-in-der-ego-ansicht) mit 1455, dazu kommen die 20 eigenen Zeilen der Grafikprobe und die 51 der Gartenprobe. Neu ist `OK SCHIEFERFLECHTEN`. `OK SCHALTFLÄCHEN MUSTER` nennt die Zeichen auf 36 Punkte hohen Platten, `OK EGOANSICHT` den Zoomhinweis und `OK EINSTIEG 3D` den Kamerakurs von vorn. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Schiefer mit Flechten wie im Zielbild

Im [Zielbild](../vision/Bloom-Prosper-Premium-UI-Target.png) trägt das Dach in der Bildmitte große dunkle, leicht blaue Schieferplatten mit hellen Laubflechten in kleinen Gruppen, orangegelben Krusten und dunklem Moos. Im Spiel liegt an dieser Stelle der Hühnerstall. Sein Dach wirkte olivgelb: Gelbflechten zogen als Linien über ganze Platten, Moos färbte ganze Platten hellgrün, die Platten waren klein und bräunlich (BP-021.03).

- **Größere blaugraue Platten.** Schieferreihen sind in [Architecture.cs](../../native/Tal/Architecture.cs) bis 33 cm hoch und 34 cm breit statt 26 cm. Der Hühnerstall deckt mit kühlerem Schiefer, das Landhaus mit kühlem Grau statt Braungrau. An der Traufe bräunt der Schiefer nur noch leicht. In [Facade.cs](../../native/Tal/Facade.cs) liegt die Oberkante jeder Platte dunkler im Schatten der nächsten Reihe. Der Fassadenshader in [BuildingSurfaces.cs](../../native/Tal/BuildingSurfaces.cs) dämpft die braunen Flecken der Schieferaufnahme.
- **Flechten und Moos.** Laubflechten wachsen in gelappten Gruppen aus bis zu vier Flecken, salbeigrün oder goldgelb. Gelbflechten erscheinen nur noch als Sprenkel, die Linien über ganze Platten entfallen. Moos ist dunkler und wächst in Büscheln. Ziegeldächer bleiben unverändert.
- **Probe.** `OK SCHIEFERFLECHTEN` folgt in jeder Linux- und Windows-Klickfolge auf `OK DACHHAUT`. Sie prüft die Regeln im Schieferblock des Shaders und misst am Modell des Hühnerstalls die erste Platte an der Traufe: 27 × 32 cm statt 22 × 25 cm, Blau zu Rot aller Schieferpunkte 1,58 statt 1,22, Oberkante 77 % der Unterkante statt 98 %. Auf allen Schieferflächen des Modells rechnet sie die Flechtenregel nach: 2,9 % der Fläche in 45 Gruppen, davon 45 gelappt und 12 goldgelb. Moos bleibt auf 59 % der Mooszone als Büschel stehen.
- **Bildvergleich.** Im Schaugarten um 7:38 Uhr unter Linux mit Softwaredarstellung misst das Dach des Hühnerstalls zwischen First und Traufe auf dem Stand mit Sammellandung 28: Median der Helligkeit 0,339 (Zielbild 0,336, vorher 0,351), Blau zu Rot der grauen Flächen 0,91 (Zielbild 0,96, vorher 0,80), helle Flechten 4,4 % (Zielbild 6,2 %, vorher 1,7 %), Gelb 3,6 % (Zielbild 4,1 %, vorher 10,9 %), Grün 3,3 % (Zielbild 5,6 %, vorher 1,3 %). Der Shader übersetzt dabei ohne Fehler. Die Bilder liegen nicht im Repository.
- **Gegenprobe.** Mit dem alten Shader scheitert die Probe an „Flechten und Moos im Schieferblock“, mit den alten Platten an „Große blaugraue Platten“. Beide liefen ohne Bildausgabe auf dem Spielcode des Pakets, jeweils mit den alten Dateien aus main.

Windows, Grafikkarte und die persönliche Abnahme stehen aus. Die Sonne steht im Schaugarten am Morgen hinter dem Dach statt wie im Zielbild davor, darum fehlen die goldenen Glanzlichter auf den Platten.

### Zustandszeichen auf schmalen Schaltflächen

War eine Schaltfläche zu schmal, um ihr Zustandszeichen vor die Beschriftung zu setzen, zeichnete sie Schloss, Warnzeichen, Haken oder Verarbeitung in ihre rechte obere Ecke. Bei langen Beschriftungen lag das Zeichen dort auf dem Wortende, etwa bei „Rückgängig“ und „Wiederholen“ im Hausbau oder bei gesperrten Aufgaben im Personal. Das Steuerkreuz der Landkarte trug am Rand der Reichweite ein Schloss, für das neben „Hof“ kein Platz war.

- **Ecke, Oberkante oder vorn.** `CornerSign` in [Faces.cs](../../native/Tal/Faces.cs) zeichnet das Zeichen nach der Beschriftung. Würde sein Feld in der Ecke die eigene Beschriftung berühren und ist die Oberkante frei, sitzt es dort als Marke von 16 Punkten in Fläche und Rand der Platte. `FaceInfo.Badge` hält die Lage im Bild fest. Sind Ecke und Oberkante belegt, etwa im engen Raster der Aufgaben im Personal bei großer Schrift, entscheidet `SignAhead` vor dem Zeichnen, dass das Zeichen vor der Beschriftung steht, sofern sie daneben in eine Zeile passt. `FitLabel` passt die Beschriftung dafür wie `Label` ein. `SignTouches` misst gegen den Schriftkörper der Zeilen und gegen fremde Flächen, Rahmen um die eigene Fläche zählen nicht.
- **Regel „Zeichen verdeckt“.** `LintFaces` in [FaceChecks.cs](../../native/Tal/FaceChecks.cs) meldet in jedem offenen Fenster ein Zeichen in der Ecke oder auf der Oberkante, das eine Zeile oder eine fremde Fläche berührt, mit Ansicht und Schaltfläche. Zeichen vor der Beschriftung, außerhalb der Fenster und die Punkte für Aufmerksamkeit, neu, Erfolg und Fehler prüft sie nicht.
- **Steuerkreuz der Landkarte.** Pfeile und „Hof“ in [LandMap.cs](../../native/Tal/LandMap.cs) sind Blättertasten wie die Zoomtasten. Am Rand der Reichweite und mit dem Hof in der Mitte sind sie matt ohne Schloss, der Grund steht am Zeiger.
- **Proben.** `OK SCHALTFLÄCHEN MUSTER` zeigt den Musterbogen mit allen Rollen und Zuständen auf 44 und auf 36 Punkte hohen Platten. `Badges` zählt dabei alle Zeichen im Bild, keines darf eine Zeile oder fremde Fläche berühren. Auf den 44 Punkte hohen Platten bleibt jedes Zeichen in der Ecke, auf den 36 Punkte hohen rückt es bei langen Beschriftungen wie „Nach Bedarf“ auf die Oberkante, bei „Bestätigen“ bleibt es in der Ecke. `OK LANDKARTE IM SPIEL` prüft „Hof“ in der Mitte als matt ohne Schloss. Die Regel läuft in jeder Clientprobe mit.
- **Gegenproben.** Vier Gegenproben scheitern. Steht jedes Zeichen wie bisher in der Ecke, scheitert der Musterbogen an „Zeichen auf flachen Platten (18, 0, 3)“: Drei Zeichen berühren auf den 36 Punkte hohen Platten ihre Beschriftung. Ist dann auch die Probe am Musterbogen still, scheitert die Schalterprobe an neun Befunden „Zeichen verdeckt“: „Rückgängig“ und „Wiederholen“ im Hausbau, „Schenken“ in der Freundschaft, „Anheften“ in der Talgeschichte, „Sofort“ und „Spezialisieren“ sowie drei gesperrte Hühneraufgaben im Personal. Ohne `SignAhead` bleiben die drei Hühneraufgaben. Trägt das Steuerkreuz der Landkarte wieder ein Schloss, meldet die Landkartenprobe den Pfeil nach Süden.

Windows und die persönliche Abnahme stehen aus.

### Zoomhinweis in der Ego-Ansicht und Kamerakurs von vorn

Paket 25 der Bedienung setzt auf [Gleiten, Fachmarkt, Gamepad und Zeigen in der Ego-Ansicht](#gleiten-fachmarkt-gamepad-und-zeigen-in-der-ego-ansicht) auf.

- **Zoomhinweis (BP-100.03).** Bisher blieb ein Zoomversuch in der Ego-Ansicht stumm. Im Mausblick verschluckte die Ansicht das Mausrad ganz. Jetzt nennen Mausrad, Zoomtasten, Spreizgeste und die Trigger eines Gamepads einmal je Besuch „Ego-Ansicht · Zoomen geht nur in der Hofansicht, Y führt zurück.“ Statt **Y** steht dort die unter **F4** belegte Taste. Gehaltene Zoomtasten und weiteres Scrollen wiederholen den Hinweis nicht.
- **Kamerakurs (BP-136.04).** Im Lernweg **Blick über den Hof** wartete der erste Schritt in der Ego-Ansicht auf einen Zoom, der dort nie kommt. Er heißt jetzt „Ändere in der Hofansicht den Abstand mit Mausrad oder Zoomtasten.“ Nach **Von vorn üben** blieb der Ausgangsabstand vom ersten Versuch stehen, der Zoomschritt schloss sich sofort. Jetzt misst jeder Schritt ab seinem Beginn.
- **Bleibt.** In der Hofansicht zoomen alle Wege wie bisher. Die Ego-Ansicht bleibt auf Augenhöhe. Der Hinweis ändert den Spielstand nicht.
- **Client.** `OK EGOANSICHT` (`--tal-check --tal-ego`) schickt in der Ego-Ansicht einen echten Radimpuls im Mausblick und ohne Mausblick, versucht es mit den Zoomtasten erneut und drückt in einem neuen Besuch RT. `OK EINSTIEG 3D` (`--tal-check --tal-ux`) wiederholt den Kamerakurs über die Hilfe, übt ihn mit **Von vorn üben** neu und spielt den Zoomschritt aus der Ego-Ansicht durch.
- **Gegenproben.** Ohne den Hinweis im Mausblick scheitert die Probe an „Mausrad nennt den Weg zur Hofansicht“, ohne ihn im Kamerazoom an „Mausrad ohne Mausblick nennt den Weg zur Hofansicht“, ohne ihn an den Triggern oder ohne Neubeginn je Besuch an „RT nennt im neuen Besuch den Weg zur Hofansicht“, mit Hinweis bei jedem Versuch an „Der Zoomhinweis kommt je Besuch nur einmal“. Ohne die Messung je Schritt scheitert die Kursprobe an „Von vorn üben verlangt den Zoom erneut“, mit dem alten Lernschritt an „Zoomschritt nennt die Hofansicht“.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 30 mit Rindern und Kuhmilch, Hilfe zu den Steuern, laufendem Hof, Folgen und Zielring in der Ego-Ansicht

[Spielcode a32952a78247](https://github.com/themakina/Bloom-Prosper/commit/a32952a78247904e277f0485110f397319e25762c9f97f6c550216439de3bcf7) · [Prüfstand 128875780a32](https://github.com/themakina/Bloom-Prosper/commit/128875780a32b93b229bcbe77098d1c4bb44c3d2092104873946ebdde513bc0f) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung30-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung30-Linux.txt 'Sammellandung 30 mit Rindern und Kuhmilch, Hilfethema für die Steuern, Markttipp, Schwerpunkt, Arbeitsvorrang, Glas und Nachbarbetrieb in passender Zahl, laufendem Hof nach dem Abbau eines Beets, Folgen der eigenen Figur und Ring am gezeigten Ziel in der Ego-Ansicht, unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Rinder mit Kuhmilch aus [#281](https://github.com/themakina/Bloom-Prosper/pull/281), Paket 17 und 18 der Spiellogik aus [#282](https://github.com/themakina/Bloom-Prosper/pull/282), den laufenden Hof aus [#304](https://github.com/themakina/Bloom-Prosper/pull/304), das Folgen der eigenen Figur aus [#306](https://github.com/themakina/Bloom-Prosper/pull/306) und den Ring am gezeigten Ziel aus [#307](https://github.com/themakina/Bloom-Prosper/pull/307), die mit [PR 311](https://github.com/themakina/Bloom-Prosper/pull/311) nach `main` kommen. Die Proben stehen unter [Tierrassen und Rinder im Stall](#tierrassen-und-rinder-im-stall), [Spiellogik beim Durchspielen mit einem Hilfethema für die Steuern](#spiellogik-beim-durchspielen-mit-einem-hilfethema-für-die-steuern), [Spiellogik beim Durchspielen mit Markttipp, Schwerpunkt, Arbeitsvorrang, Glas und Nachbarbetrieb in passender Zahl](#spiellogik-beim-durchspielen-mit-markttipp-schwerpunkt-arbeitsvorrang-glas-und-nachbarbetrieb-in-passender-zahl), [Laufender Hof nach dem Abbau eines Beets](#laufender-hof-nach-dem-abbau-eines-beets), [Folgen der eigenen Figur in der Ego-Ansicht](#folgen-der-eigenen-figur-in-der-ego-ansicht) und [Ring am gezeigten Ziel in der Ego-Ansicht](#ring-am-gezeigten-ziel-in-der-ego-ansicht). Die Einzelläufe `Bedienung-Ego-Folgen-Linux.txt`, `Bedienung-Ego-Ziel-Linux.txt`, `Bedienung-Hof-Laeuft-Linux.txt`, `Spiellogik17-Linux.txt`, `Spiellogik18-Linux.txt`, `Tierrassen3-Linux.txt`, `Tierrassen4-Linux.txt` und `Tierrassen5-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Die Pakete 17 und 18 der Spiellogik aus [#282](https://github.com/themakina/Bloom-Prosper/pull/282) stehen auf dem Stand der Sammellandung 27, ebenso die Rinder aus [#281](https://github.com/themakina/Bloom-Prosper/pull/281) und das Folgen aus [#306](https://github.com/themakina/Bloom-Prosper/pull/306). Der laufende Hof aus [#304](https://github.com/themakina/Bloom-Prosper/pull/304) entstand auf dem Stand der Sammellandung 26, der Ring aus [#307](https://github.com/themakina/Bloom-Prosper/pull/307) auf dem der Sammellandung 28. Im Sammellauf stehen alle auf dem Stand der [Sammellandung 29 mit Möbeln im Eigenheim, Erinnerungen am Hoftor, Gamepad, Nachrichten bis ins fünfte Jahr und Geschichten nach der Haltung](#sammellandung-29-mit-möbeln-im-eigenheim-erinnerungen-am-hoftor-gamepad-nachrichten-bis-ins-fünfte-jahr-und-geschichten-nach-der-haltung).

Git mischte den Spielcode bis auf eine Stelle ohne Konflikt. In `Valley.Dismantle` rechnet der Abbau erst den Möbelerlös des Eigenheims aus der Sammellandung 29 und hält dann mit `KeepEstablished` aus #304 den laufenden Hof fest, beides vor dem Abbau. Die Hofsuche in [Access.cs](../../native/Tal/Access.cs) bekommt die Rinder aus #281 und das Folgen der eigenen Figur aus #306. [Hud.cs](../../native/Tal/Hud.cs) und [Provision.cs](../../native/TalCore/Provision.cs) ändern je zwei Pakete an verschiedenen Zeilen.

Die Kuhmilch aus #281 kam mit drei Anlässen je Betrieb und ohne eigene Echos, auf dem Stand vor den strengeren Regeln der Sammellandung 29. In der Sammlung bekommt sie im Wiesencafé die Erdbeermilch und im Gasthof Pfannkuchen mit Gartenkräutern als Anlass für Frühling und Sommer, im Café die Sätze über Milch vom Hof und im Gasthof vier eigene Echos. So hat sie wie jede gefragte Ware im ersten Jahr je Jahreszeit mindestens zehn Anlässe und acht Echos zur Wahl. `OK ANLÄSSE DER ANFRAGEN` liest 376 Anlässe, `OK ECHO DER LIEFERUNGEN` 251 Echos. Der Registerblock von #281 hätte die Belegart der Anlässe auf seinen Einzellauf mit 173 Anlässen gesetzt, diese Zeilen entfallen.

Die Regeln „Kleinstschrift“ und „Weltmarke im Fenster“ aus der Sammellandung 28 laufen im selben Client auch über die Seite Steuern, die Rinder im Offenstall und den Ring in der Ego-Ansicht, ohne Befund. `OK SCHALTFLÄCHEN REGELN` prüft dabei 57 Ansichten. `OK DAUERLAUF` zählt dieselben Zufallsgriffe, Ernten, Verkäufe, Ansätze in der Küche, Streifzüge, Geschenke und Dorfanfragen wie im Lauf der Sammellandung 29, weiterhin ohne Befund P0 bis P2.

Kein Paket ändert Landschaft, Himmel, Dächer oder Wasser. Rind und Weidetränke stehen nur in einem Offenstall mit Weidetränke, die Höfe der Grafikprobe haben keine. Der Lauf hat deshalb wie die Läufe der Pakete keine Grafik- und keine Gartenprobe. Goldlicht, Dachhaut, Abendsonne, Pfützenhimmel, Horste und Mischkultur bleiben auf dem Lauf der [Sammellandung 28 mit Wiesenblumen, Laubgrün, Sperlingen und Fensteroptik 11 bis 13](#sammellandung-28-mit-wiesenblumen-laubgrün-sperlingen-und-fensteroptik-11-bis-13).

Kern-, Client- und Hilfelauf haben 1455 OK-Zeilen, zwei mehr als die [Sammellandung 29 mit Möbeln im Eigenheim, Erinnerungen am Hoftor, Gamepad, Nachrichten bis ins fünfte Jahr und Geschichten nach der Haltung](#sammellandung-29-mit-möbeln-im-eigenheim-erinnerungen-am-hoftor-gamepad-nachrichten-bis-ins-fünfte-jahr-und-geschichten-nach-der-haltung) ohne ihre Zusatzläufe mit 1453. Neu sind `OK STEUERN WEGWEISER` und ein Teilergebnis `OK Rassen` für die Rinder. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 125 statt 124 Erzeugnisse in der Schauordnung, 1170 statt 1169 Karten im Katalog, 693 statt 689 spielbare Karten im Ressourcenregister, 48 statt 47 vollständig integrierte Karten, 48 statt 47 Karten in `OK RESSOURCENWEGE`, 93 statt 92 Anleitungen im Wegweiser, 585 statt 573 Vorschauen ohne Wirkung im Preisschutz, 140 statt 136 Entscheidungen auf geladenen Kopien, 158 statt 153 Kauf- und Rückkaufwege, 25057 statt 25034 durchsuchte Methoden in `OK Dezimalumrechnung` und 186 statt 184 Einstiege in `OK HILFEZIELE`.

### Tierrassen und Rinder im Stall

[PR 281](https://github.com/themakina/Bloom-Prosper/pull/281) bringt zu BP-051.03 Weidetränke, Hausrind, Rotes Höhenvieh und Kuhmilch, entstanden auf dem Stand der Sammellandung 27. Hühner-, Schaf- und Ziegenrassen sind seit der [Sammellandung 26 mit Urteilen der Jury, Nachrichten aus dem Dorf, Kapitelfolge der Talgeschichte und Tierrassen](#sammellandung-26-mit-urteilen-der-jury-nachrichten-aus-dem-dorf-kapitelfolge-der-talgeschichte-und-tierrassen) in main. Neu ist das Teilergebnis `OK Rassen` der Rinder, zu `OK RASSEN` gehören damit neun statt acht Teilergebnisse. Das Ressourcenregister zählt mit dem Roten Höhenvieh alle zehn Rassen als vollständig integriert, `OK RESSOURCENWEGE` besucht deshalb 48 statt 47 Karten. Drei Stellen passten erst auf dem Stand der Sammellandung 27 zusammen: Beim Melken trägt jede Milch das Heu ihrer Tiere, die Kuhmilch also das Heu der Kühe und nicht die Ziegenmilch desselben Gangs. Die Hofübergabe zählt Rinder zum Eigentum, und in Nachbardörfern gehört Kuhmilch zur Gruppe Milch und Käse. Frühere Läufe des Pakets auf den Ständen der Sammellandungen 25 und 26 kamen zu denselben Werten der Rassen.

#### Hühner-, Schaf-, Ziegen- und Rinderrassen

Neu in BP-051.03: Alle zehn Rassen aus dem Hofatlas sind spielbar. Vorwerkhuhn, Sundheimer, Bielefelder Kennhuhn und Westfälischer Totleger leben im Hühnerstall neben dem Haushuhn. Merinolandschaf, Rhönschaf und Graue Gehörnte Heidschnucke stehen im Offenstall neben dem Hausschaf, Thüringer Waldziege und Bunte Deutsche Edelziege neben der Hausziege, das Rote Höhenvieh neben dem Hausrind. Rinder kommen nach einer Weidetränke in den Offenstall und geben Kuhmilch. Die Werte der Rassen kommen aus dem Profil `breed` in [rasse.json](../../native/TalCore/Inhalte/rasse.json), je Rasse mit einer Quelle in [Quellen.json](../../native/TalCore/Inhalte/Quellen.json).

- **Kern.** Die [Kernprobe](../../native/TalTests/BreedTests.cs) (`Tal.Tests --rassen`) liest die zehn Profile, kauft Henne und Hahn jeder Hühnerrasse zum Preis der Rasse und bucht den Tierkauf. 1250 g Futter ergeben zwei Portionen zu 750 g. Zehn Nächte ohne Pflege zeigen den Legetakt jeder Rasse mit 8, 5, 6, 7 und 7 Eiern für Haushuhn, Vorwerkhuhn, Sundheimer, Kennhuhn und Totleger. Sundheimer und Kennhuhn bleiben ruhig bis 85 und 86 %. Eine Mangelnacht kostet das Haushuhn 12 Punkte, das Vorwerkhuhn 6, das Kennhuhn 10, den Totleger 7 und einen gemischten Stall 12. Regen und Schnee kosten den Sundheimer 4 Punkte, Nebel nicht. Küken schlüpfen reinrassig nur aus Henne und Hahn derselben Rasse, auch aus dem Brutnest, und behalten ihre Rasse nach dem Laden. Im Offenstall brauchen Merinolandschaf, Rhönschaf, Heidschnucke und Hausschaf zusammen 7,5 kg Futter und 16 l Wasser, ihre Wolle einer Nacht wiegt 68, 52, 32 und 60 g, die Schur im Frühling bringt 6 Portionen. Die Waldziege gibt im Winter drei Viertel ihrer Milch, die Edelziege bis 2,5 l und im Winter die Hälfte. Die Weidetränke kostet 68,00 €, danach stehen Hausrind (640,00 €) und Rotes Höhenvieh (720,00 €) auf je zwei Plätzen und brauchen zusammen 23 kg Futter und 80 l Wasser. Das Schwimmerventil holt nachts 72 l aus dem Brunnen. Im Winter geben beide Kühe 9.744 und 8.613 ml Milch, das Melken holt erst die Ziegenmilch, dann die Kuhmilch, ein Mangeltag kostet das Höhenvieh 7 statt 12 Punkte. Nach einer Winternacht mit gekauftem Heu bringt ein Melkgang mit Ziege und Kuh das Heu der Ziege in die Ziegenmilch und das Heu der Kuh in die Kuhmilch, die Vorschau der Hofübergabe nennt die Rinder unter Eigentum, und die Nachbardörfer führen Kuhmilch unter **Milch und Käse**. Bucht der Melkgang zur Gegenprobe wie zuvor alles Heu auf die erste neue Charge, scheitert die Probe mit 6,53 € und 0 € statt 1,01 € und 5,52 €. Höfe ohne Rassen speichern ohne neue Felder, 16 verfälschte Rassen, Legetakte, Bruten, Küken und Weidetiere sowie 8 verfälschte Stände mit Rindern lehnt der Kern ab.
- **Preisschutz.** `OK HÜHNERRASSEN IM PREISSCHUTZ` macht 10 Tierkäufe auf zwei geladenen Kopien mit gleichem Ergebnis, je Kauf genau ein Tier der Rasse zu ihrem Preis, und lehnt vier fremde Schlüssel ab. `OK WEIDETIERE IM PREISSCHUTZ` kauft jede Art und Rasse des Offenstalls über denselben Tierkauf, die Rinder in einem zweiten Stall mit Weidetränke. 24 Vorschauen ändern nichts, 23 Arbeiten ergeben nach dem Laden dasselbe. Die Weidetränke wird genau einmal bezahlt, Kuhmilch entsteht nur beim Melken.
- **Anlässe und Echos.** `OK ANLÄSSE DER ANFRAGEN` findet für Kuhmilch in jeder Jahreszeit und jedem Jahr einen genauen Anlass in Wiesencafé und Gasthof, etwa Milchkaffee, Kakao, Erdbeermilch, Milchreis, Pfannkuchen oder Vanillecreme, im ersten Jahr mit zwei eigenen Sätzen je Jahreszeit. `OK ECHO DER LIEFERUNGEN` erzählt nach einer Lieferung von Kuhmilch im Café mit den Sätzen über Milch vom Hof und im Gasthof mit vier eigenen, etwa vom Milchreis.
- **Bedienung.** `OK RASSEN IM SPIEL` öffnet den Hühnerstall über die Gebäudekarte und die Seite **Rassen** mit fünf Zeilen, zeigt jeden Steckbrief über den Kaufknöpfen, kauft Vorwerkhenne, Vorwerkhahn und Sundheimer Henne, sperrt den zweiten Hahn mit „Hier lebt bereits ein Hahn.“ und findet die Rassen nach dem Laden auf der Seite **Hühner**. Im Offenstall wechselt die Probe zwischen den Reitern **Schafe**, **Ziegen** und **Rinder**. Der Reiter **Rinder** nennt ohne Weidetränke den Grund. Auf der Seite **Tiere** baut **Weidetränke bauen · 68,00 €** die Weidetränke, danach erscheint **Rind kaufen**. Die Probe kauft das Rote Höhenvieh, sperrt ein zweites Rind mit „Hausrind braucht 2 Plätze, im Offenstall ist nur noch einer frei.“ und melkt Kuhmilch und Ziegenmilch in einem Gang. Das Modell zeigt Weidetränke und Rind, die Hofsuche findet **Rinder**, Weidetränke und Rasse überdauern das Laden. Aus dem **Hofatlas** führt **Rasse im Stall ansehen** ohne Buchung zur Seite **Rassen**. Die Bedienregeln melden keinen Befund.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Ob sich die Rassen beim Spielen unterscheiden lassen und ob Wasser und Milch der Rinder im Hofalltag passen, bleibt persönlich zu prüfen.

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit einem Hilfethema für die Steuern

Paket 18 der Spiellogik aus [PR 282](https://github.com/themakina/Bloom-Prosper/pull/282) gibt der Seite Steuern der Hofkasse ein eigenes Hilfethema, entstanden auf dem Stand der Sammellandung 27 mit Paket 17. Neu ist `OK STEUERN WEGWEISER`, `OK STEUERN FENSTER`, `OK WEGWEISER` und `OK HILFEZIELE` prüfen mehr.

#### F1 auf der Seite Steuern erklärte den Kredit

Die Steuern sind eine freiwillige Regel der Hofkasse (BP-071.10). Der Wegweiser kannte sie nicht: Auf der Seite **Steuern** erklärten F1 und die Kurzhilfe die Hofkasse mit Finanzplan, Rate und Kredit, die Hilfesuche nach „Steuer“ fand nur die Kamerasteuerung, und unter „Möglichkeiten am Hof“ fehlte ein Eintrag.

- **Thema „Steuern auf den Hofgewinn“ (BP-071.10).** Es beginnt mit dem Weg „Öffne im Hofbuch die Hofkasse und wähle unter „Kassenstand“ die „Steuern“.“ und erklärt dann den „Überblick“ und „Erklärung und Bescheid“. Die Folgen nennen die Nachzahlung einen Monat nach dem Bescheid, die Vorauszahlung ab 400 € Jahressteuer am ersten Abend jeder Jahreszeit, die Zahlung nach Löhnen und Rate, 1 % Säumniszuschlag je angefangenen Monat und 10 % Aufschlag bei einer Schätzung, so wie das Steuerbuch rechnet. Querverweise führen zur Hofkasse und zum Betrieb.
- **F1 und Kurzhilfe auf der Seite (BP-136.01).** Auf der Seite Steuern öffnet F1 das neue Thema, und die Kurzhilfe nennt den ersten Schritt dort statt des Wegs. Im Kassenstand und auf den übrigen Seiten der Hofkasse bleibt das Thema der Hofkasse.
- **Eintrag unter „Möglichkeiten am Hof“ (BP-136.01).** „Steuern auf den Hofgewinn“ steht unter Betrieb und öffnet mit „Steuern öffnen“ die Seite Steuern wie die Hofsuche, bei offener Erklärung zuerst „Erklärung und Bescheid“. Die Seite steht jedem Hof offen, ohne Steuerpflicht mit dem Schalter.
- **Hilfesuche.** Steuer, Finanzamt, Steuererklärung, Bescheid, Vorauszahlung, Nachzahlung, Säumniszuschlag und weitere Wörter der Seite finden das Thema.

Steuerrecht, Beträge, Fristen, Buchungen und Spielstände bleiben unverändert. Versicherung und Hofübergabe haben weiter kein eigenes Thema, F1 erklärt dort die Hofkasse.

#### So prüfen die Proben das Thema

Die Steuerprobe des Kerns verlangt Weg, ersten Schritt und Querverweise des Themas, die Sätze des Steuerbuchs in den Folgen und die Suchwörter. Auf einem älteren Hof, einem neuen Hof und einem Hof mit Steuerpflicht steht der Eintrag offen unter Betrieb und führt zur Seite Steuern, das Lesen ändert den Spielstand nicht. Die Probe der Markthalle zählt die Themen, die zuerst den Weg in ihr Fenster nennen. Im Client öffnet die Steuerprobe die Seite über Hofbuch, Hofkasse und Kassenstand, liest die Kurzhilfe, drückt F1 und Esc, die Seite bleibt offen, und im Kassenstand erklärt F1 wieder die Hofkasse. Die Hilfezielprobe springt aus jedem Thema in sein Fenster und vergleicht dort die Kurzhilfe, jetzt auch auf der Seite Steuern.

Mit einem falschen Säumniszuschlag im Text, ohne Weg in Klammern, mit einem Eintrag, der zur Hofkasse statt zu den Steuern führt, und mit F1 wie bisher beim Kredit scheitern die Proben an „Folgen mit den Sätzen des Steuerbuchs“, „Weg ins Fenster in den Anleitungen“, „Eintrag der Steuern unter Möglichkeiten am Hof“ und „Kurzhilfe der Steuerseite“. Die Hilfezielprobe scheitert mit dem alten F1 und mit einem Sprung ohne Ziel an „Kurzhilfe im offenen Fenster“, weil die Seite Steuern dann ungeprüft bleibt.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --steuern
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --centre
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-steuern
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-hilfeziele
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Markttipp, Schwerpunkt, Arbeitsvorrang, Glas und Nachbarbetrieb in passender Zahl

Paket 17 der Spiellogik aus [PR 282](https://github.com/themakina/Bloom-Prosper/pull/282) setzt fünf Sätze in passende Zahl und passenden Fall, vor dem Hilfethema für die Steuern. `OK FREUNDSCHAFT`, `OK Schwerpunkte`, `OK PERSONAL Vorrang`, `OK Baumobst in der Hofküche` und `OK NACHBARHÖFE AM MARKT` prüfen mehr.

#### Fünf Sätze passten nicht zu jedem Namen

Warennamen stehen teils in der Einzahl wie Möhre, teils in der Mehrzahl wie Heidelbeeren oder Trockenpflaumen. Schauklassen und Arbeitsbereiche heißen etwa „Wurzeln und Knollen“ oder „Tiere“, ein Nachbarbetrieb „Gärtnerei Sonnenhang“. Fünf Sätze setzten den Namen vor ein Verb in der Einzahl oder ohne Artikel.

- **Tipp vom Wochenmarkt (BP-058.15).** Ab Guter Nachbarschaft sagte die Marktfrau „Tipp: Am Markt ist Heidelbeeren gerade am gefragtesten.“ Jetzt sagt sie „Tipp: Am Markt gerade am gefragtesten: Heidelbeeren.“
- **Schwerpunkt beenden (BP-094.05).** Wer eine Klasse beenden wollte, die nicht läuft, las „Wurzeln und Knollen ist kein laufender Schwerpunkt.“ Jetzt steht dort „Für Wurzeln und Knollen läuft kein Schwerpunkt.“
- **Gleiche Stufe im Arbeitsvorrang (BP-024.07).** Ein zweiter Klick auf die gewählte Stufe meldete „Tiere hat bereits die Stufe Normal.“ Jetzt meldet er „Der Bereich Tiere hat bereits die Stufe Normal.“, ebenso für „Jäten und Kompost“.
- **Glas abholen (BP-034.04).** Ein Ansatz ergibt ein Glas. Die Küche meldete „Trockenpflaumen wird abgeholt.“, jetzt „Ein Glas Trockenpflaumen wird abgeholt.“ wie die Arbeit „Glas abholen“.
- **Leere Kasse eines Nachbarbetriebs (BP-086.02).** Reicht das Geld nicht für das Saatgut, hieß der Grund „Gärtnerei Sonnenhang fehlt das Geld für das Saatgut.“ Jetzt steht er wie die übrigen Zeilen der Betriebe hinter dem Namen: „Gärtnerei Sonnenhang · kein Geld für das Saatgut.“

Regeln, Preise, Buchungen und Spielstände bleiben unverändert.

#### So prüfen die Proben den Wortlaut

Die Freundschaftsprobe macht auf je einem neuen Hof Möhre und Heidelbeeren zur gefragtesten Ware und liest beide Tipps wörtlich. Die Schwerpunktprobe verlangt den ganzen Satz für Wurzeln und Knollen, die Personalprobe die gleiche Stufe für „Jäten und Kompost“ auf Sehr hoch und für „Tiere“ auf Normal. Die Küchenprobe liest beim Abholen jedes Rezepts aus eigener Baumfrucht „Ein Glas … wird abgeholt.“, Trockenpflaumen eingeschlossen. Die Probe der Nachbarhöfe leert die Kasse der Gärtnerei, lässt sie säen und verlangt den Grund, keine Aussaat und eine Kasse von 0 €.

Mit den alten Texten scheitern die Proben an fünf Stellen: „Markttipp ohne Verb“, „Beenden ohne Schwerpunkt“, „Gleiche Stufe mit dem Bereich“, „Abholung“ und „Ohne Geld kein Saatgut“.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --freundschaft
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --show
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --workforce
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --content
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --konkurrenz
```

Windows und die persönliche Abnahme stehen aus.

### Laufender Hof nach dem Abbau eines Beets

Paket 22 der Bedienung setzt auf [Lernweg nach „Stopp“ zurück zu den Beeten](#lernweg-nach-stopp-zurück-zu-den-beeten) auf.

- **Laufender Hof (BP-136.09).** Bisher galt ein Hof unter zwölf verkauften Stück nur mit drei Beeten, einem abgeholten Einkauf und vier verkauften Stück als laufend. Baute der Spieler danach ein Beet ab, nannte die Zeile wieder die drei Ziele statt **Heute am Hof**, und Hinweise wie der auf eine Frostnacht fielen weg. Jetzt hält das Feld `Settled` vor dem Abbau den Tag fest und der Hof bleibt laufend. Dasselbe gilt beim Vereinen von Teilflächen, bei einem neuen Einkaufszettel und bei der Rückgabe von Ware.
- **Spielstand.** `Settled` fehlt, solange es 0 ist. Das Laden lehnt einen Tag nach heute, einen negativen Tag und einen laufenden Hof ohne Verkauf ab.
- **Vor dem Hofaufbau.** Wer vor dem laufenden Hof ein Beet abbaut, bekommt wie bisher den Beetschritt.
- **Kern.** `OK HOFAUFBAU` (`Tal.Tests --start`) baut auf dem laufenden Hof ein leeres Beet ab, lädt den Stand neu, vereint geteilte Teilflächen, kauft neu ein und prüft die abgelehnten Spielstände und den Abbau vor dem Hofaufbau.
- **Client.** `OK HOFAUFBAU 3D` (`--tal-check --tal-einstieg`) wählt auf dem laufenden Hof ein leeres Beet, klickt **Abbauen** und **Bestätigen** und erwartet die Zeile beim Alltag, ohne Karte und ohne Lernweg.
- **Gegenproben.** Ohne den festgehaltenen Tag in `Established` scheitert der Kern an „Laufender Hof nach dem Abbau eines Beets · Expand · Lege ein weiteres Beet an“ und der Client an „Zeile nach dem Abbau eines Beets · BEETE 2/3 · ✓ EINKAUF · ✓ VERKAUFT · Lege ein weiteres Beet an“. Ohne den Aufruf in `JoinBed` oder beim Einkauf scheitert der Kern an „Vereinen und Einkauf halten den laufenden Hof fest“, ohne die Ladeprüfung an „Verfälschter Tag des laufenden Hofs“.

Das Bezahlen einer Vorbestellung und die Rückgabe halten den Tag auf demselben Weg fest, haben aber keine eigene Probe.

Windows und die persönliche Abnahme stehen aus.

### Folgen der eigenen Figur in der Ego-Ansicht

Paket 23 der Bedienung setzt auf [Gleiten, Fachmarkt, Gamepad und Zeigen in der Ego-Ansicht](#gleiten-fachmarkt-gamepad-und-zeigen-in-der-ego-ansicht) auf.

- **Folgen der eigenen Figur (BP-100.07).** Bisher blieben **Verfolgen** im Arbeitsplan, ein Treffer für die eigene Figur in der Hofsuche und **Folgen** auf ihrer Personenkarte in der Ego-Ansicht ohne Wirkung. `Track` lässt die Ego-Ansicht stehen, wenn es der Hofperson folgt, damit Aufträge aus Fenstern den Blick nicht wegnehmen. Jetzt rufen diese drei Klicks `FollowPerson`. Bei der eigenen Figur verlässt es die Ego-Ansicht wie die Taste **F** und die Kamera folgt ihr von außen.
- **Bleibt.** Aufträge aus Fenstern, etwa Einpacken, Kompost oder Verkauf, lassen die Ego-Ansicht weiter stehen. Folgen einer anderen Figur und die Nahansicht verlassen sie wie bisher. Außerhalb der Ego-Ansicht ändert sich nichts.
- **Client.** `OK EGOHALLE` (`--tal-check --tal-egohalle`) klickt in der Ego-Ansicht **Verfolgen** im Arbeitsplan, sucht den eigenen Namen in der Hofsuche und wählt den Treffer und öffnet die eigene Personenkarte mit **Folgen**. Jedes Mal muss die Hofansicht der eigenen Figur folgen.
- **Gegenproben.** Ohne den Wechsel in `FollowPerson` scheitert die Probe an „Verfolgen der eigenen Figur verlässt die Ego-Ansicht“. Ruft die Hofsuche weiter `Track`, scheitert sie an „Treffer der eigenen Figur verlässt die Ego-Ansicht“, ruft die Personenkarte weiter `Track`, an „Folgen auf der eigenen Personenkarte verlässt die Ego-Ansicht“.

Windows und die persönliche Abnahme stehen aus.

### Ring am gezeigten Ziel in der Ego-Ansicht

Paket 24 der Bedienung setzt auf [Gleiten, Fachmarkt, Gamepad und Zeigen in der Ego-Ansicht](#gleiten-fachmarkt-gamepad-und-zeigen-in-der-ego-ansicht) auf.

- **Ring am Ziel (BP-100.09).** Bisher drehten **Zentrieren**, **Zeigen**, **H** und die Minikarte in der Ego-Ansicht nur den Blick in die Richtung des Ziels. Stand eine Wand oder Hecke davor, fehlte eine Markierung. Jetzt zeichnet die Oberfläche vier Sekunden lang einen ockerfarbenen Ring mit einem Strich darüber am Ziel. Er liegt über dem Bild und bleibt darum auch hinter Wänden und Hecken sichtbar. In der letzten Sekunde blendet er aus.
- **Bleibt.** Ferne Ziele zeigt die Hofansicht wie bisher, dort gibt es keinen Ring. Beim Verlassen und neuen Betreten der Ego-Ansicht verschwindet er. Zeigen ändert den Spielstand nicht.
- **Client.** `OK EGOZEIGEN` (`--tal-check --tal-egozeigen`) prüft nach **Zentrieren** im Fenster des Brunnens den Ring in der Bildmitte, dass er nach zwei Sekunden noch steht und nach vier verschwunden ist, den Ring am Wohnhaus nach der Taste für den Hof und dass ein Sprung in die Hofansicht einen frischen Ring entfernt.
- **Gegenproben.** Ohne den Ring in `EgoFace` scheitert die Probe an „Ring am gezeigten Objekt in der Bildmitte“, ohne `EgoMarkTick` an „Nach vier Sekunden verschwindet der Ring“, ohne die Bedingung der Ego-Ansicht in `EgoMark` an „Kein Ring in der Hofansicht“.
- **Bildprobe.** Mit `--tal-view --tal-diagnose=ego-ring` entsteht unter Linux ein Bild des Rings am Brunnen im Prüfordner. Es dient nur der internen Kontrolle und wird nicht abgelegt.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 29 mit Möbeln im Eigenheim, Erinnerungen am Hoftor, Gamepad, Nachrichten bis ins fünfte Jahr und Geschichten nach der Haltung

[Spielcode 0234539c33b8](https://github.com/themakina/Bloom-Prosper/commit/0234539c33b84a600b12339c799a7694ee1201bcd300cdb9cb95f2034f814117) · [Prüfstand 7b0f4bcb86f7](https://github.com/themakina/Bloom-Prosper/commit/7b0f4bcb86f76225695f5fc2322bc66d68e70a4052f2e402e182db6b824d15b8) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung29-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung29-Linux.txt 'Sammellandung 29 mit Erinnerungen am Hoftor, Eigenheim einrichten mit Möbellager und Rückkauf, Gamepad mit Pinselbreite und Wiederholen, Anlässen und Nachrichten bis ins fünfte Jahr und Geschichten nach der Haltung, unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft das Einrichten des Eigenheims aus [#297](https://github.com/themakina/Bloom-Prosper/pull/297), die Erinnerungen am Hoftor aus [#296](https://github.com/themakina/Bloom-Prosper/pull/296), die Geschichten nach der Haltung aus [#303](https://github.com/themakina/Bloom-Prosper/pull/303), Anlässe, Nachrichten und Echos bis ins fünfte Jahr aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254) und das Gamepad mit Pinselbreite aus [#301](https://github.com/themakina/Bloom-Prosper/pull/301), die mit [PR 305](https://github.com/themakina/Bloom-Prosper/pull/305) nach `main` kommen. Die Proben stehen unter [Eigenes Haus einrichten mit Möbellager und Rückkauf](#eigenes-haus-einrichten-mit-möbellager-und-rückkauf), [Erinnerungen am Hoftor der Nachbarhöfe](#erinnerungen-am-hoftor-der-nachbarhöfe), [Geschichten nach der Haltung](#geschichten-nach-der-haltung), [Mehr Anlässe der Anfragen im ersten Jahr](#mehr-anlässe-der-anfragen-im-ersten-jahr), [Anlässe, Nachrichten und Echos im vierten und fünften Jahr](#anlässe-nachrichten-und-echos-im-vierten-und-fünften-jahr), [Nachrichten aus dem Umland im zweiten bis fünften Jahr](#nachrichten-aus-dem-umland-im-zweiten-bis-fünften-jahr) und [Gamepad mit Pinselbreite und Wiederholen](#gamepad-mit-pinselbreite-und-wiederholen). Die Einzelläufe `Anlassvielfalt-Linux.txt`, `Bedienung-Gamepad-Pinsel-Linux.txt`, `Einrichten-S27-Linux.txt`, `Haltung-Geschichten-Linux.txt`, `Hoftor-Erinnerung-Linux.txt`, `Spaetjahre-Linux.txt` und `Umlandnachrichten-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Die Erinnerungen am Hoftor aus [#296](https://github.com/themakina/Bloom-Prosper/pull/296) und das Gamepad aus [#301](https://github.com/themakina/Bloom-Prosper/pull/301) entstanden auf dem Stand der Sammellandung 25. Das Einrichten des Eigenheims aus [#297](https://github.com/themakina/Bloom-Prosper/pull/297), die Geschichten nach der Haltung aus [#303](https://github.com/themakina/Bloom-Prosper/pull/303) und die drei Teile aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254) stehen auf dem Stand der Sammellandung 27, die Teile aus #254 setzen dort auf das Echo der Lieferungen auf. Im Sammellauf stehen alle auf dem Stand der [Sammellandung 28 mit Wiesenblumen, Laubgrün, Sperlingen und Fensteroptik 11 bis 13](#sammellandung-28-mit-wiesenblumen-laubgrün-sperlingen-und-fensteroptik-11-bis-13).

Im Spielcode trafen sich die Pakete nur in der Hofsuche: [Access.cs](../../native/Tal/Access.cs) führt hinter dem Hausbau zu Einrichten und Möbellager aus #297, danach zu den Nachbardörfern aus der Sammellandung 27. BP-083.05 in [Funktionen.psv](../Hofgarten/Funktionen.psv) nennt das Plaudern aus der Sammellandung 27, das Hoftor aus #296 und die Geschichten aus #303, der [Inhaltsbestand](../Entwicklung/Inhaltsbestand.md) die Zahlen aus #254 und #303.

Die Regeln „Kleinstschrift“ und „Weltmarke im Fenster“ aus der Sammellandung 28 laufen im selben Client auch über das Einrichten am Eigenheim und die Gamepadhinweise im Beetfenster, ohne Befund. `OK SCHALTFLÄCHEN REGELN` prüft dabei 57 Ansichten. `OK DAUERLAUF` zählt dieselben Zufallsgriffe, Ernten, Verkäufe, Ansätze in der Küche, Streifzüge, Geschenke und Dorfanfragen wie im Lauf der Sammellandung 28, weiterhin ohne Befund P0 bis P2.

Kein Paket ändert Landschaft, Himmel, Dächer oder Wasser. Möbel stehen nur in einem gebauten Eigenheim, die Höfe der Grafikprobe haben keines. Der Lauf hat deshalb wie die Läufe der Pakete keine Grafik- und keine Gartenprobe. Goldlicht, Dachhaut, Abendsonne, Pfützenhimmel, Horste und Mischkultur bleiben auf dem Lauf der [Sammellandung 28 mit Wiesenblumen, Laubgrün, Sperlingen und Fensteroptik 11 bis 13](#sammellandung-28-mit-wiesenblumen-laubgrün-sperlingen-und-fensteroptik-11-bis-13).

Kern-, Client- und Hilfelauf haben 1453 OK-Zeilen, vier mehr als die [Sammellandung 28 mit Wiesenblumen, Laubgrün, Sperlingen und Fensteroptik 11 bis 13](#sammellandung-28-mit-wiesenblumen-laubgrün-sperlingen-und-fensteroptik-11-bis-13) ohne ihre Zusatzläufe mit 1449. Neu sind `OK EINRICHTEN`, `OK MÖBELLAGER IM EIGENHEIM`, `OK EINRICHTUNG IM PREISSCHUTZ` und `OK EINRICHTEN IM SPIEL`. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 573 statt 555 Vorschauen ohne Wirkung im Preisschutz, 136 statt 130 Entscheidungen auf geladenen Kopien, 153 statt 150 Kauf- und Rückkaufwege, 66 statt 54 Angebote über Mitternacht, 268 statt 258 Bedienflächen in `OK HAUSBAU IM SPIEL`, 25034 statt 24764 durchsuchte Methoden in `OK Dezimalumrechnung` und 40958 statt 40046 Ziele in `OK SCHALTFLÄCHEN FORMAT`.

### Eigenes Haus einrichten mit Möbellager und Rückkauf

[PR 297](https://github.com/themakina/Bloom-Prosper/pull/297) bringt BP-021.28, BP-021.36 und BP-021.37, entstanden auf den Ständen der Sammellandungen 25 bis 27. Neu sind `OK EINRICHTEN`, `OK MÖBELLAGER IM EIGENHEIM`, `OK EINRICHTUNG IM PREISSCHUTZ` und `OK EINRICHTEN IM SPIEL`. Möbel stehen nur in einem gebauten Eigenheim, und die Höfe der Grafikprobe haben keines.

Neu in BP-021.36, BP-021.28 und BP-021.37: Im Eigenheim führt **Einrichten** zu einem Katalog mit 143 Möbeln und Gegenständen in zehn Gruppen. Aufgestellte Stücke lassen sich drehen, umsetzen, umfärben, benennen und einlagern, das **Möbellager** des Hauses hält sie für jeden Raum bereit. Bis **Einrichten** bleibt alles Entwurf, gebucht wird der Voranschlag des Hausbaus in einem Zug. Umstellen und Einlagern kosten nichts, ein Verkauf bringt den halben Katalogpreis. Die Spieltipps erklären [Katalog, Aufstellen, Lager und Kosten](SPIELTIPPS.md#wie-richte-ich-mein-haus-ein).

- **Katalog.** `OK EINRICHTEN` (`--einrichten`) liest 143 Stücke in 10 Gruppen mit 1052 Varianten und 132 Formen zu Preisen von 2 € bis 150 €. Die Suche „Spüle“ findet in der Küche drei Treffer, auch ohne Umlaut. Der Filter zeigt im Bad 22 und unter Licht 11 Stücke, die Preisfolge sortiert nach Preis.
- **Aufstellen.** Spüle und Holzherd brauchen ihre Wand. Türplätze, Wände und Überschneidungen werden abgelehnt, ein Stuhl sperrt keinen Weg. Die Lampe auf dem Tisch zieht beim Verschieben und Drehen mit und geht beim Verkauf des Tisches ins Lager. Eine zur Wand gedrehte Werkbank ist nicht erreichbar, nach dem Drehen schon. Von zwei gleichen Stücken wird nur eines umbenannt und gedreht. Bilder hängen nur an geschlossenen Wänden, Vorhänge nur am Fenster, an der Decke je Zelle ein Stück.
- **Kosten und Spielstand.** Die Einrichtung kostet 260 €, Umfärben und Neukauf 88 €, Umstellen nichts. Die Möbel stehen als eigene Anlage am Haus, ein veralteter Voranschlag bucht nicht. Nach dem Laden steht dieselbe Variante, 16 ungültige Einträge und 2 ungültige Spielstände werden abgelehnt. Zehn weitere Stücke kosten 233 €. Möbel sperren ihre Zellen, Teppich, Stuhl und Leuchte nicht, niemand wird zugestellt oder eingeschlossen.
- **Möbellager.** Tisch und Lampe werden eingelagert und einzeln wieder aufgestellt, ohne Kosten. Aus dem Lager verkauft bringt die Lampe 4 €, kein Stück der 143 bringt mehr als den halben Preis. `OK MÖBELLAGER IM EIGENHEIM` kauft einen Zweisitzer für 44 €, lagert ihn kostenlos ein, stellt ihn nach dem Laden in der Küche auf und verkauft ihn für 22 €. Die Anlage geht am Kauftag um 44 € ab, ein zweiter Rückkauf bleibt aus, und eine volle Kasse sperrt den Verkauf. Unter der Spüle meldet der Abriss einer Wand das Stück, mit eingelagerter Spüle geht er. Der Abbau des Hauses kauft alle Möbel für 130 € zurück, und beide Anlagen gehen ab. Eine eingelagerte Spüle bringt dabei 13,50 €.
- **Preisschutz.** `OK EINRICHTUNG IM PREISSCHUTZ` (`--preisschutz`) prüft auf 3 Höfen, einer am letzten Angebotstag für Bauteile, elf Stücke für 260 € in zwei Räumen. Voranschläge für Haus und Einrichtung bleiben dreimal ohne Wirkung und sind auf zwei geladenen Kopien gleich. Einer vom Vorabend und einer nach geänderter Kasse werden ohne Buchung abgelehnt, gebucht wird genau der Voranschlag und dieselbe Einrichtung kein zweites Mal. Umstellen, Drehen, Einlagern und Aufstellen aus dem Lager sind kostenlos, Umfärben kostet den Katalogpreis. Ein Verkauf bringt genau einmal den halben Katalogpreis, das verkaufte Stück kostet beim Wiederaufstellen den vollen Preis. Der Abbau kauft die übrigen Möbel ohne Gewinn zurück.
- **Bedienung.** `OK EINRICHTEN IM SPIEL` (`--tal-check --tal-einrichten`) baut 143 Stücke mit 282 Teilnetzen in ihrer Standfläche und 1052 Varianten mit 6 Materialien. Am Eigenheim führt **Einrichten** auch bei 120 % Schrift zu den Reitern **Bauen** und **Einrichten** und zum Katalog mit Seiten, Preisfolge, Raum- und Zweckfilter. Die Probe sucht die Spüle für die Küche, ohne Wand wird sie abgelehnt, in Salbei für 27 € steht sie und nach dem Laden ebenso. Zwei Werkbänke werden benannt und gedreht, die zur Wand gedrehte ist erst danach mit **Hingehen** erreichbar, über der Figur hebt sich das Dach ab. Umsetzen, Umfärben, Einlagern mit Entf, Namen mit der Eingabetaste und Strg + Z, Hofsuche und F1 folgen. Mit Umschalt bleibt ein Bild nach dem Aufhängen in der Hand, ein zweites an derselben Wandseite wird abgelehnt, ein Rechtsklick legt es ab, und Esc schließt danach das Fenster. Ein Hobelplatz wird eingelagert, in der Gruppe **Möbellager** gefunden, in der Küche aufgestellt und für 19 € verkauft, die Hofsuche „Möbellager“ führt ins Lager. 517 Bedienflächen überlagern sich nicht.
- **Hilfe.** Das Thema **Hausbau** nennt jetzt Einrichten, Einlagern und Verkaufen und passt wie die übrigen Anleitungen in seine Felder, `OK HILFEZIELE` zählt weiter 92. Der Fenstervergleich in `OK HILFEZIELE` übergeht jetzt auch den Speicher je Bild. Im ersten Lauf auf dem Stand nach der Sammellandung 25 fiel er im Kamerafenster nach F1 und Esc um 24 Bytes, ohne dass sich ein anderes Feld änderte. Drei Wiederholungen derselben Probe waren grün, die 42 Fenster bleiben nach der Hilfe unverändert.

Windows und die persönliche Abnahme stehen aus.

### Erinnerungen am Hoftor der Nachbarhöfe

Das Paket verbindet das Hoftor der Nachbarhöfe (BP-086.03) mit den Erinnerungen der Haushalte (BP-083.05), entstanden auf dem Stand der Sammellandung 25. Auf Höfen mit Dorfleben stärken gute Erinnerungen an deinen Hof die Bindung eines Haushalts gegen das Hoftor, schlechte lockern sie, höchstens um 6 Punkte in jede Richtung, so viel wie ihr Anteil an der Haustür. Ist eine schlechte Erinnerung der größte Anteil am Zug, nennen Beleg und Hofpost die stärkste schlechte Erinnerung, etwa „Hanna kauft Kopfsalat jetzt bei Bachwiesenhof: erinnert sich an „Kopfsalat · gleich nach dem Kauf verdorben““. Ohne Dorfleben bleibt das Hoftor wie bisher.

`OK HOFTOR` prüft das auf einem zweiten Hof mit Dorfleben: Eine Kundin wechselt nur wegen ihrer schlechten Erinnerungen (−5 Punkte) zum Bachwiesenhof, und die Hofpost nennt ihren verdorbenen Salat, obwohl eine Aussprache am Tag danach stärker wirkt. Eine andere bleibt nur wegen ihrer guten Erinnerungen (+6 Punkte), eine kleine schlechte Erinnerung verdrängt nicht den größeren Grund eines dritten Haushalts. Jeder mögliche Grund aus einer schlechten Erinnerung passt mit jeder Ware in die 80 Zeichen des Belegs. Zehn Gegenproben mit gezielten Fehlern in Bindung und Grund hat die Probe erkannt. `OK BEGRIFFE` erklärt das Hoftor mit den Erinnerungen in drei Zeilen.

Windows und die persönliche Abnahme stehen aus.

### Geschichten nach der Haltung

Ein zufriedener oder skeptischer Haushalt erzählt drei Kapitel seiner Geschichte anders (BP-058.19 mit BP-083.05). Das Paket entstand auf dem Stand der Sammellandung 27. Neu ist der Abschnitt zur Haltung in `OK DORFGESCHICHTEN`, das Fenster misst 161 statt 137 Kapiteltexte.

- **Kern.** Die [Kernprobe der Geschichten](../../native/TalTests/TaleTests.cs) (`--dorfgeschichten`) zählt 161 Fassungen und 46 Bitten. Die 24 Fassungen nach der Haltung stehen in jedem Kapitel direkt vor der Grundfassung und tragen deren Bitte. Auf einem neuen Hof mit Dorfleben merkt sich Leons Haushalt zweimal beste Güte oder eine abgesagte Übergabe. Am selben Tag gilt keine Haltung, am Morgen danach heißt sie zufrieden oder skeptisch wie im Fenster, und das erste Kapitel kommt in drei verschiedenen Fassungen, ohne dass Kasse, Lager, Kundenbuch, Markt oder Vertrauen sich ändern. Ein Hof ohne Dorfleben erzählt mit demselben Anlass die Grundfassung.
- **Spiel.** `OK DORFGESCHICHTEN IM FENSTER` misst alle 161 Kapiteltexte mit den Namen aus dem Spielstand in höchstens drei Zeilen.

Windows und die persönliche Abnahme stehen aus.

### Mehr Anlässe der Anfragen im ersten Jahr

Dieser Teil von [PR 254](https://github.com/themakina/Bloom-Prosper/pull/254) erweitert BP-065.30 und setzt auf das [Echo der Lieferungen im Talboten](#echo-der-lieferungen-im-talboten) aus der Sammellandung 27 auf. Neue Prüfzeilen gibt es nicht, `OK ANLÄSSE DER ANFRAGEN` und `OK ECHO DER LIEFERUNGEN` prüfen strenger. Mit dem [vierten und fünften Jahr](#anlässe-nachrichten-und-echos-im-vierten-und-fünften-jahr) liest die Probe danach 368 Anlässe.

- **Mehr Sätze.** `OK ANLÄSSE DER ANFRAGEN` liest 307 statt 167 Anlässe. Im ersten Jahr hat jeder Betrieb in jeder Jahreszeit mindestens acht allgemeine Sätze, jede gefragte Ware mindestens zwei für sie oder ihre Warengruppe. Je Ware, Jahreszeit und Jahr stehen jetzt mindestens zehn Sätze zur Wahl, bisher im ersten Jahr drei bis sieben. Der häufigste trägt höchstens 29 % des Gewichts, bisher bis zu 67 %. Die Probe verlangt mindestens acht Sätze und höchstens ein Drittel.
- **Warenlisten.** Wo Zeilen für jede Ware einer Warengruppe die Zeile der Gruppe verdrängt hätten, steht statt der Gruppe die Liste ihrer Waren, etwa bei Kräutern und Blattgemüse für das Wiesencafé. Jede Zeile bleibt erreichbar.
- **Sperre.** Kein Anlass nennt Dorfleute, die Betreiber von Wiesencafé, Mühle, Gasthof und Markt, Termine des Dorfkalenders, Dorfschau, Dorfprojekte oder Zahlen. Die Probe nutzt dieselbe Sperrliste wie die Nachrichten im Talboten.
- **Echo.** `OK ECHO DER LIEFERUNGEN` verlangt zusätzlich, dass kein Echo einen Anlass wörtlich wiederholt. Zwei Echos von Mühle und Gasthof sind dafür neu formuliert.
- **Bedienung.** `OK ANLÄSSE IM DORFHANDEL` findet unter der ersten Anfrage der Mühle den neuen Anlass „Die Mühle braucht Nachschub für die Küche.“, alle 307 Anlässe passen in eine Zeile der Karte.

Windows und die persönliche Abnahme stehen aus.

### Anlässe, Nachrichten und Echos im vierten und fünften Jahr

Dieser Teil von [PR 254](https://github.com/themakina/Bloom-Prosper/pull/254) bringt BP-065.30, BP-087.01 und BP-087.03 ins vierte und fünfte Jahr und setzt auf [Mehr Anlässe der Anfragen im ersten Jahr](#mehr-anlässe-der-anfragen-im-ersten-jahr) auf. Neue Prüfzeilen gibt es nicht, `OK ANLÄSSE DER ANFRAGEN`, `OK DORFNACHRICHTEN` und `OK ECHO DER LIEFERUNGEN` nennen jetzt das letzte Jahr mit neuen Sätzen. Mit dem [Umland](#nachrichten-aus-dem-umland-im-zweiten-bis-fünften-jahr) wächst die Zahl der Nachrichten danach auf 360.

- **Viertes und fünftes Jahr.** Bisher kamen nach dem dritten Jahr keine neuen Sätze, obwohl die Talgeschichte bis ins fünfte Jahr läuft. `OccasionTable` und `NewsBook` nehmen jetzt Sätze bis zum fünften Jahr an. 61 neue Anlässe, 50 Nachrichten aus dem Dorf und 26 Echos erzählen im vierten Jahr von Backkurs und Vorlesestunde im Wiesencafé, dem Lehrpfad zur Mühle, Kochabenden im Gasthof und Abokisten am Markt, im fünften von alten Rezepten, Mahlsteinen, Bildern und Sorten.
- **Anlässe.** `OK ANLÄSSE DER ANFRAGEN` liest 368 Anlässe, jeder Betrieb hat im vierten und fünften Jahr je drei allgemeine. Je Ware und Jahreszeit stehen im vierten Jahr 18 bis 26 Sätze zur Wahl, ab dem fünften 21 bis 30, und für jede Anfrage dieser Jahre ist ein Anlass des laufenden Jahres dabei.
- **Nachrichten.** `OK DORFNACHRICHTEN` liest 264 Nachrichten, im vierten und fünften Jahr je 25 neue ohne Wetter. Je Jahreszeit stehen im vierten Jahr 69 bis 71 zur Wahl, ab dem fünften 82 bis 84, mindestens zwölf davon aus dem laufenden Jahr. Wie die übrigen folgen sie dem Tagesablauf im Dorf, im Winter steht etwa das Mühlrad still.
- **Echos.** `OK ECHO DER LIEFERUNGEN` liest 247 Echos, je Betrieb zwei allgemeine im vierten und im fünften Jahr. Kein Echo wiederholt einen Anlass.
- **Karte und Talbote.** `OK ANLÄSSE IM DORFHANDEL` findet alle 368 Anlässe in einer Zeile der Karte, `OK DORFNACHRICHTEN IM TALBOTEN` alle 264 Nachrichten und `OK ECHO DER LIEFERUNGEN IM TALBOTEN` alle 247 Echos in zwei Zeilen der Spalte.
- **Sperre.** Kein neuer Satz nennt Dorfleute, die Betreiber der Dorfbetriebe, Feste, Markttag, Wanderhändler, Dorfschau, Dorfprojekte oder Zahlen. Bauten der Dorfprojekte wie Markthütten, Angelsteg oder Gästezimmer setzen die Sätze nicht voraus.

Windows und die persönliche Abnahme stehen aus.

### Nachrichten aus dem Umland im zweiten bis fünften Jahr

Dieser Teil von [PR 254](https://github.com/themakina/Bloom-Prosper/pull/254) bringt BP-087.01 für Talbach, Talwald und Talhang bis ins fünfte Jahr und setzt auf [Anlässe, Nachrichten und Echos im vierten und fünften Jahr](#anlässe-nachrichten-und-echos-im-vierten-und-fünften-jahr) auf. Neue Prüfzeilen gibt es nicht, `OK DORFNACHRICHTEN` prüft jetzt jeden Ort in jedem Jahr.

- **Umland in späteren Jahren.** Talbach, Talwald und Talhang hatten je acht Nachrichten, alle aus dem ersten Jahr. 96 neue Sätze erzählen ab dem zweiten Jahr von Ausflüglern, im dritten von Gästen von auswärts, im vierten von Schulklassen und dem Lehrpfad am Bach, im fünften von Erinnerungen der Älteren, je zwei je Ort und Jahreszeit.
- **Nachrichten.** `OK DORFNACHRICHTEN` liest 360 Nachrichten, davon 304 ohne Wetterlage, und verlangt für jeden der acht Orte in jedem Jahr bis zum fünften und jeder Jahreszeit eigene Sätze. Je Jahreszeit stehen im zweiten Jahr 50 bis 52 zur Wahl, im dritten 68 bis 70, im vierten 87 bis 89 und ab dem fünften 106 bis 108. Auf der Tabelle davor schlägt die Probe mit „keine eigene Nachricht für Talbach im Jahr 2, Jahreszeit 0“ fehl.
- **Talbote.** `OK DORFNACHRICHTEN IM TALBOTEN` findet alle 360 Nachrichten in zwei Zeilen der Spalte.
- **Sperre.** Kein neuer Satz nennt Dorfleute, Feste, Markttag, Wanderhändler, Dorfschau, Dorfprojekte oder Zahlen. Fische, Funde und Bauten am Wasser kommen in den neuen Sätzen nicht vor.

Windows und die persönliche Abnahme stehen aus.

### Gamepad mit Pinselbreite und Wiederholen

Paket 21 der Bedienung setzt auf [Gamepad nimmt im Werkzeug zurück](#gamepad-nimmt-im-werkzeug-zurück) auf.

- **Breite am Steuerkreuz (BP-100.08).** Bisher stellte mit dem Gamepad nur das Fenster die Breite ein, über Start, Steuerkreuz und A. Jetzt ändern ↑ und ↓ in Werkzeugen mit rundem Pinsel die Breite der nächsten Spitze wie Strg und Mausrad. Frei gemalte Beete springen von Vorgabe zu Vorgabe (10, 20, 30, 60, 100, 200 und 300 cm), das Feinraster wählt 10, 30 oder 50 cm, Meterpinsel und Mähpinsel ganze Meter je Seite. Mit Kontur, ohne Pinsel und mit gewählter Leiste wählt das Steuerkreuz wie bisher die Leiste.
- **Wiederholen mit dem rechten Stick.** Der gedrückte rechte Stick wirkt im Werkzeug wie Strg + Y. Er stellt einen mit X zurückgenommenen Strich wieder her und nach B den verworfenen Entwurf. Die Meldung nach B nennt das.
- **Mähpinsel.** Der Mähpinsel hat kein Seitenfenster. Dort wirkte X bisher wie ein Rechtsklick am Fadenkreuz und verwarf den ganzen Entwurf. Jetzt nimmt X nur den letzten Strich zurück.
- **Hinweise.** Beetfenster, untere Leiste und Mähpinsel nennen mit dem Gamepad vor dem ersten Strich A, Stick und ↑ ↓, danach RB, X und den rechten Stick. Die untere Leiste nennt mit dem Gamepad weder Enter noch Strg + Z. Die Gamepadseite unter F4 → Alle Tasten → Gamepad hat zwölf Zeilen.
- **Client.** `OK EGOPAD` (`--tal-check --tal-egopad`) prüft die Breite im frei gemalten Beet, auch von 45 cm aus, im Feinraster und im Meterpinsel, Wiederholen nach X und nach B, die Hinweise, das Steuerkreuz neben dem Saatgut und den Mähpinsel mit Breite, X und rechtem Stick.
- **Gegenproben.** Ohne `PadWidthButton` scheitert die Probe an „Steuerkreuz ändert die Breite der Spitze, 100 auf 100 cm“, ohne den rechten Stick in `PadKey` an „Rechter Stick stellt den dritten Strich wieder her“, mit der alten Weiche für X an „X nimmt im Mähpinsel nur den zweiten Strich zurück, 0 von 2 Schritten“.
- **Sichtprüfung.** Unter Linux mit Software-Darstellung stehen die zwölf Zeilen der Gamepadseite ohne Überlappung, der Hinweis im Beetfenster passt in zwei Zeilen und der im Mähpinsel in eine.

Windows, echte Gamepads und die persönliche Abnahme stehen aus.

## Sammellandung 28 mit Wiesenblumen, Laubgrün, Sperlingen und Fensteroptik 11 bis 13

[Spielcode abd25c1a7ede](https://github.com/themakina/Bloom-Prosper/commit/abd25c1a7edeeef0f22804a552399a4d11ea352e74ac3f0e015108cabac120d8) · [Prüfstand 65a795a4712c](https://github.com/themakina/Bloom-Prosper/commit/65a795a4712cf03d24ca0d2fe1ff79eba0ba7a4a8789d0feacf5429caf14c0d3) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung28-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung28-Linux.txt 'Sammellandung 28 mit Laubgrün am Morgen, Wiesenblumen in Horsten und Flecken, aufrechten Sperlingen am First, Zeilen ohne Kleinstschrift, Landkarte mit Hilfestreifen, Mischkultur als Seitenfenster, Umrissen aus Seitenfenstern und Hinweisband neben der Navigation, Grafikprobe und Gartenprobe als Zusatzläufe, unter Linux. Windows und persönliche Abnahme offen.' --tal-grafik --tal-regen
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Wiesenblumen in Horsten aus [#287](https://github.com/themakina/Bloom-Prosper/pull/287), das Laubgrün am Morgen aus [#294](https://github.com/themakina/Bloom-Prosper/pull/294), die aufrechten Sperlinge aus [#299](https://github.com/themakina/Bloom-Prosper/pull/299) und die Fensteroptik 11 bis 13 aus [#285](https://github.com/themakina/Bloom-Prosper/pull/285) und [#298](https://github.com/themakina/Bloom-Prosper/pull/298) mit [#292](https://github.com/themakina/Bloom-Prosper/pull/292), die mit [PR 302](https://github.com/themakina/Bloom-Prosper/pull/302) nach `main` kommen. Die Proben stehen unter [Wiesenblumen in Horsten und Flecken](#wiesenblumen-in-horsten-und-flecken), [Laub behält im Morgenlicht sein Grün](#laub-behält-im-morgenlicht-sein-grün), [Sperlinge sitzen aufrecht](#sperlinge-sitzen-aufrecht), [Zeilen in Fenstern ohne Kleinstschrift](#zeilen-in-fenstern-ohne-kleinstschrift), [Landkarte, Mischkultur und Versalzeilen](#landkarte-mischkultur-und-versalzeilen) und [Umrisse aus Seitenfenstern und Hinweisband neben der Navigation](#umrisse-aus-seitenfenstern-und-hinweisband-neben-der-navigation). Die Einzelläufe `Fensteroptik11-Linux.txt`, `Fensteroptik12-Linux.txt`, `Fensteroptik13-Linux.txt`, `Laubgruen-Linux.txt`, `Sperlingshaltung-Linux.txt` und `Wiesenhorste-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Die Wiesenblumen aus [#287](https://github.com/themakina/Bloom-Prosper/pull/287) entstanden auf dem Stand der Sammellandung 22, das Laubgrün aus [#294](https://github.com/themakina/Bloom-Prosper/pull/294) auf dem der Sammellandung 24 und die Sperlinge aus [#299](https://github.com/themakina/Bloom-Prosper/pull/299) auf dem der Sammellandung 25. Paket 11 der Fensteroptik aus [#285](https://github.com/themakina/Bloom-Prosper/pull/285) setzt auf Paket 10 auf, das mit der Sammellandung 24 kam. Paket 13 aus [#298](https://github.com/themakina/Bloom-Prosper/pull/298) enthält Paket 12 aus [#292](https://github.com/themakina/Bloom-Prosper/pull/292), beide entstanden auf dem Stand der Sammellandung 23. Im Sammellauf stehen alle auf dem Stand der [Sammellandung 27 mit Nachbardörfern, Echo der Lieferungen, Erinnerung im Plaudern und Spiellogik beim Durchspielen](#sammellandung-27-mit-nachbardörfern-echo-der-lieferungen-erinnerung-im-plaudern-und-spiellogik-beim-durchspielen).

Drei Stellen passten erst im Sammelstand zusammen. Das Kamerafenster nennt Zoom und Fokus nach Paket 11 in eigenen Zeilen und die Zoomtasten wie in `main` mit der Belegung aus der Tastenübersicht, etwa Bild↑ statt Pageup (BP-105.07). `IsSide` in [Layout.cs](../../native/Tal/Layout.cs) zählt das Werkzeug des Eigenheims aus der Sammellandung 25 und die Mischkultur aus Paket 12 zu den Seitenfenstern. Der Nachweis der Lesbarkeitsprobe nennt die Titel im Inspektor aus Paket 10, die Kleinstschrift aus Paket 11 und die Einheiten in Versalzeilen aus Paket 12.

Die Regeln „Kleinstschrift“ aus Paket 11 und „Weltmarke im Fenster“ aus Paket 13 laufen im selben Client über alle Fenster, die eine Probe öffnet, auch über die Nachbardörfer und das Echo der Lieferungen aus der Sammellandung 27, ohne Befund. `OK SCHALTFLÄCHEN REGELN` prüft dabei 57 Ansichten. `OK LAUBGRÜN` und `OK SPERLINGSHALTUNG` laufen in der Grafikprüfung jeder Klickfolge, `OK TEILFLÄCHE IM SAATPLAN` im selben Client wie `OK SAATPLAN 3D`. `OK DAUERLAUF` zählt dieselben Zufallsgriffe, Ernten, Verkäufe, Ansätze in der Küche, Streifzüge, Geschenke und Dorfanfragen wie im Lauf der Sammellandung 27, weiterhin ohne Befund P0 bis P2.

Laubgrün, Wiesenblumen und Sperlinge ändern das Bild. Der Sammellauf hängt deshalb die Grafikprobe an. Sie meldet 20 eigene Prüfzeilen, so viele wie die [Sammellandung 25 mit Erinnerungen im Tal, Kurzhilfe im Fenster, eigenem Haus und Hoftor der Nachbarhöfe](#sammellandung-25-mit-erinnerungen-im-tal-kurzhilfe-im-fenster-eigenem-haus-und-hoftor-der-nachbarhöfe) mit 20, und wiederholt 80 Zeilen der Läufe davor. Goldlicht, Dachhaut, Abendsonne und Pfützenhimmel sind damit auch auf diesem Stand grün. Danach prüft die Gartenprobe (`--tal-bench --tal-regen`) Horste und Mischkultur. Sie meldet 51 eigene Prüfzeilen, darunter `OK BLÜTENHORSTE` und `OK MISCHBEET`, und wiederholt 70 Zeilen der Läufe davor. Unter den Wiederholungen stehen `OK BEETSTAND`, `OK GLASHAUS` und `OK PFLANZENRAT`, die hier schon die Grafikprobe meldet. Im Lauf der Wiesenblumen ohne Grafikprobe zählten sie zu den 54 eigenen Zeilen der Gartenprobe.

Kern-, Client- und Hilfelauf haben 1449 OK-Zeilen, drei mehr als die [Sammellandung 27 mit Nachbardörfern, Echo der Lieferungen, Erinnerung im Plaudern und Spiellogik beim Durchspielen](#sammellandung-27-mit-nachbardörfern-echo-der-lieferungen-erinnerung-im-plaudern-und-spiellogik-beim-durchspielen) mit 1446, dazu kommen die 20 eigenen Zeilen der Grafikprobe und die 51 der Gartenprobe. Neu sind `OK LAUBGRÜN`, `OK SPERLINGSHALTUNG` und `OK TEILFLÄCHE IM SAATPLAN`, `OK LESBARKEIT` prüft zusätzlich die Hinweise im Kamerafenster und die Regel „Kleinstschrift“. Die übrigen Proben bleiben grün. Anders sind nur Zählwerte, weil der Hilfestreifen unter der Landkarte hinzukommt: `OK SCHALTFLÄCHEN FORMAT` prüft 40046 statt 40010 Ziele, `OK LANDKARTE IM SPIEL` 347 statt 290, `OK FUNDSTELLEN IM SPIEL` 95 statt 84, `OK NACHBARDÖRFER IM SPIEL` 213 statt 184 und `OK DORFWÜNSCHE IM SPIEL` 45 statt 32 Bedienflächen. Dazu schwanken die Zeitwerte in `OK BODENFEUCHTE`, `OK KI-SKALA 10000` und `OK Routenvergleich`.

### Wiesenblumen in Horsten und Flecken

Im [Zielbild](../vision/Bloom-Prosper-Premium-UI-Target.png) stehen Mohn, Margeriten und Lavendel in dichten Horsten am Rand der Wiese. Im Spiel standen die fünf Wiesenblumen bisher als kleine, lockere Gruppen, deren Art je Meter zufällig wechselte, und das Gras überragte viele Blüten.

- **Flecken gleicher Art.** Jede Art hat ein eigenes, langsam wechselndes Feld, am Ort gewinnt die stärkste. So entstehen Flecken von rund neun Metern, an den Rändern mischen sich die Arten. `OK BLÜTENHORSTE` zählt auf Üppig im Schaugarten 438 von 542 Horsten mit einer gleichen Art im Umkreis von 2,2 m (81 %).
- **Dichtere Kerne.** Im Kern eines Blütenflecks blüht auf Üppig etwa jeder dritte freie Wiesenmeter, dazwischen nur vereinzelte Horste. Im Schaugarten stehen auf Üppig 542 statt 342 Horste (Mohn 79, Margeriten 56, Salbei 163, Kerbel 175, Lavendel 69), auf Natürlich 228 statt 183. Höhere Dichten ergänzen weiterhin nur Horste, `OK BLÜTENSAUM` prüft das auf allen vier Stufen.
- **Volle Horste über dem Gras.** Lavendel wächst als halbrunder Busch mit silbrigem Blattpolster und 17 Ähren in Lavendelblau. Mohn trägt 11 statt 5 Blüten in Scharlachrot, Margeriten 15 statt 9, Salbei 13 statt 9 Ähren, Kerbel sechs statt vier Dolden. Die Stiele reichen 32 bis 72 cm hoch, die Horste sind etwas größer. Die Wurzel sitzt weiter innen im Meter, damit kein Horst in Wand oder Beet ragt.
- **Bildlast.** Ein Horst hat in der Nahansicht Mohn 462, Margeriten 1230, Salbei 975, Kerbel 1146 und Lavendel 970 Dreiecke. Die Messung auf einer Grafikkarte je Profil steht aus.
- **Unverändert.** Blüten stehen nur auf freien Wiesenmetern, unabhängig von Wegen und Beeten. Ein Wegbau und die Mahd entfernen sie je Meter, nach dem Nachwachsen kehren sie mit derselben Art an denselben Ort zurück (`OK WIESENMAHD`, `OK BLÜTENWECHSEL`). Die kleinen Wiesenblüten im Gras sind unverändert.
- **Gegenprobe.** Mit einer zufälligen Art je Meter in denselben dichten Flecken stehen nur 265 von 542 Horsten neben ihrer Art (49 %), die Probe scheitert an „Wiesenblumen ohne Flecken gleicher Art“. Sie lief auf dem Spielcode des Pakets.
- **Bildvergleich.** Unter Linux mit OpenGL-Softwaredarstellung auf Ultra+ zeigen die Nahansichten eines neuen Hofs Lavendelbüsche, Mohn- und Margeritenhorste über dem Gras. Aus der Startkamera wirkt die Wiese weiter wie Rasen mit einzelnen Blüten: Gras, Farbe und Abstand bestimmen das Bild dort stärker.

Windows, Grafikkarte und die persönliche Abnahme stehen aus.

### Laub behält im Morgenlicht sein Grün

Im [Zielbild](../vision/Bloom-Prosper-Premium-UI-Target.png) hat der Rasen ein weiches, leicht kühles Grün. Auf einem neuen Hof wirkte er um 7 Uhr im Frühling grell gelbgrün. Die Farbabstimmung im [Linsenpass](../../native/Tal/LensPass.cs) wärmt sonniges Laub bei tiefer Sonne und nahm ihm dabei fast das ganze Blau (BP-103.06).

- **Eigener Blauanteil bleibt.** Nach allen Schritten der Abstimmung fällt das Verhältnis von Blau zu Grün bei sonnigem Grün nicht unter den Wert vor der Abstimmung, höchstens bis 0,40 wie beim Rasen im Zielbild. Nur Blau wird angehoben, Rot und Grün bleiben gleich, die Wärme des Morgens bleibt erhalten.
- **Nur sonniges Grün.** Gelbe Blüten, Heu, Putz, Holz und Stein bleiben unverändert. Bei Wolken wirkt die Grenze schwächer, nachts gar nicht. In der Einstellung **Farbkorrektur → Neutral** entfällt sie mit der übrigen Abstimmung.
- **Probe.** `OK LAUBGRÜN` zu Beginn der Grafikprobe prüft, dass die Grenze nach der Abstimmung und vor der Rückwandlung im Shader steht, und rechnet sie für mittlere Farben aus dem Bildvergleich nach. Für den Morgenrasen eines neuen Hofs steigt Blau zu Grün von 0,12 auf 0,29, im Bild je Bildpunkt gemittelt auf 0,25. Der Rasen im Schaugarten bleibt bei 0,49. Gelb, Grau, Heu und die Nacht bleiben unverändert, bei Wolken hebt die Grenze schwächer an.
- **Bildvergleich.** Unter Linux mit OpenGL-Softwaredarstellung auf Ultra+ bei 1.672 × 941 Pixeln sinkt die Sättigung des Rasens eines neuen Hofs um 7 Uhr vorn von 0,91 auf 0,76, Blau zu Grün steigt von 0,12 auf 0,25. In der ganzen Bildmitte sinkt die Sättigung von 0,78 auf 0,71, Rot zu Blau von 2,62 auf 2,20. Im Zielbild liegt der Rasen bei 0,58 bis 0,65 und 0,40 bis 0,44, die Bildmitte bei 0,47 und 1,69. Die Vergleichsszene im Schaugarten um 7:38 Uhr bleibt fast unverändert, die Sättigung der Bildmitte sinkt von 0,468 auf 0,464. Um 18 Uhr sinkt die Sättigung der Bildmitte im Schaugarten von 0,56 auf 0,54, zu Mittag auf einem neuen Hof von 0,59 auf 0,56. Die Bilder liegen nicht im Repository.
- **Verworfen.** Ohne Farbabstimmung wirkt der Morgenrasen natürlicher, die Vergleichsszene im Schaugarten aber zu grau (Sättigung 0,34 statt 0,47 im Zielbild). Sonniges Grün gleichmäßig abzudunkeln statt Blau anzuheben senkte die Sättigung der Vergleichsszene auf 0,44. Den Goldton am Morgen abzuschalten hob Blau zu Grün auf dem neuen Hof nur von 0,12 auf 0,14.
- **Gegenprobe.** Ohne die Grenze im Shader scheitert die Probe an „Laub behält Blau nach der Abstimmung“. Sie lief ohne Bildausgabe auf dem Spielcode des Pakets.

Windows, Grafikkarte und die persönliche Abnahme stehen aus. Der Morgenrasen eines neuen Hofs ist weiter kräftiger als im Zielbild.

### Sperlinge sitzen aufrecht

Im [Zielbild](../vision/Bloom-Prosper-Premium-UI-Target.png) sitzen zwei Haussperlinge aufrecht mit heller Brust auf dem First. Im Spiel lagen sie auch im Sitzen waagerecht wie im Flug, Brust und Bauch waren sandbraun (BP-103.05).

- **Aufrecht im Sitzen.** Rumpf, Kopf, Schwanz und Flügel kippen im Shader des Gefieders in [RidgeBirds.cs](../../native/Tal/RidgeBirds.cs) um 25 Grad um die Körpermitte über den Füßen. Die Beine bleiben auf dem First, Sitzplatz und Flugbahn ändern sich nicht. Beim Auffliegen legt sich der Sperling mit dem Flügelschlag wieder waagerecht.
- **Hellgraue Brust.** Brust und Bauch sind hellgrau statt sandbraun. Rücken, Flügel, Schwanz und Kopfzeichnung bleiben unverändert.
- **Probe.** `OK SPERLINGSHALTUNG` am Ende der Grafikprüfung jeder Linux- und Windows-Klickfolge prüft die Haltung im Shader und rechnet sie an jedem Punkt des Modells nach. Der Scheitel steigt von 11,0 auf 12,6 cm über den Füßen, der Kopf bleibt 2,1 cm vor den Füßen, der tiefste Punkt von Rumpf und Schwanz liegt 0,4 cm über dem First. Im Flug bleibt jeder Punkt an seinem Ort.
- **Grenze der Neigung.** Bei 30 Grad taucht der Schwanz 0,25 cm in die Firstkappe ein, darum bleibt es bei 25 Grad.
- **Bildvergleich.** In einer Nahaufnahme des Firsts im Schaugarten um 7:38 Uhr unter Linux mit Softwaredarstellung sitzen beide Sperlinge aufrecht mit heller Brust wie im Zielbild. Aus der Startansicht bleiben sie lebensgroß und damit kleiner als im Zielbild. Die Bilder liegen nicht im Repository.
- **Gegenprobe.** Ohne die Haltung im Shader scheitert die Probe an „Sperling sitzt aufrecht“. Sie lief ohne Bildausgabe auf dem Spielcode des Pakets.

Windows, Grafikkarte und die persönliche Abnahme stehen aus. Die Kopfzeichnung des Männchens ist noch grob.

### Zeilen in Fenstern ohne Kleinstschrift

`T` verkleinert eine Zeile bei Enge bis auf 13 Punkte. Im Kamerafenster standen Zoom und Fokus in einer Zeile und schrumpften mit Tasten wie Pageup und Pagedown von 16 auf 13 Punkte. Ebenso schrumpften die Wirkung von Pflege und Ausmisten am Offenstall, lange Ertrags- und Saatzeilen im Beet und die Werte der Pflanzenakte im Pflanzenverlauf (BP-105.06).

- **Eigene Zeilen und zwei Zeilen.** `CameraPanel` in [CameraRig.cs](../../native/Tal/CameraRig.cs) nennt Zoom, Fokus und Drehen in drei Zeilen zu 16 Punkten. `PastureWindow` in [PastureWindow.cs](../../native/Tal/PastureWindow.cs), `Info` in [Planner.cs](../../native/Tal/Planner.cs) und `HealthPage` in [NatureRules.cs](../../native/Tal/NatureRules.cs) setzen diese Zeilen mit `Twofold`: eine Zeile, solange sie in 15 Punkten passt, sonst zwei Zeilen zu 15 Punkten. Über der Ertragszeile im Beet steht der Verweis ins Pflanzenbuch, ihre zweite Zeile rückt mit `lift` 0 darunter.
- **Regel „Kleinstschrift“.** `Write` in [Faces.cs](../../native/Tal/Faces.cs) merkt bei Textgröße 100 jede Zeile, die in 16 Punkten oder größer stehen soll und erst in 13 passt. `LintFaces` in [FaceChecks.cs](../../native/Tal/FaceChecks.cs) meldet sie im Fenster und in seiner Meldung als „Kleinstschrift“. Zeilen bis 15 Punkte wie die Kopfzeilen der Seitenfenster und Zeilen bei größerer Textgröße zählen nicht.
- **Erhebung.** Die Erhebung aus Paket 10 fand bei Textgröße 100 Zeilen, die von 16 oder 17 Punkten auf 13 schrumpften, im Kamerafenster, am Offenstall, im Beet und im Pflanzenverlauf. Ein voller Clientlauf auf main mit den Paketen 9 bis 11 findet keine solche Zeile mehr. 47 Zeilen zu 14 oder 15 Punkten geben weiter bis 13 nach, vor allem Kopfzeilen der Seitenfenster wie „WETTER / TALPROGNOSE“ und Zeilen in Saatgutbank, Personal und Hofbuch. Die Regel nennt sie nicht.
- **Proben.** `OK LESBARKEIT` öffnet im Kamerafenster „Steuerung & Touchpad“ und misst die gezeichneten Hinweiszeilen: drei Zeilen zu 16 Punkten. Die Regel „Kleinstschrift“ läuft wie alle Fensterregeln in `--tal-lesbar` und im vollen Clientlauf in jedem Fenster, das eine Probe öffnet.
- **Gegenproben.** Drei Gegenproben scheitern. Mit dem früheren Einzeiler im Kamerafenster scheitert `--tal-check --tal-lesbar` an der gemessenen Zeilengröße („Hinweise im Kamerafenster · 13 / 16 Punkte“), ohne diese Messung an der Regel („Kleinstschrift · camera · Zoom Pageup / Pagedown · Fokus per Doppelklick“). Mit der früheren einzeiligen Wirkung am Offenstall scheitert die Offenstallprobe im vollen Clientlauf („Kleinstschrift · flock · Wohlbefinden +8 · Mist 1,3 kg“).

Windows und die persönliche Abnahme stehen aus.

### Landkarte, Mischkultur und Versalzeilen

Über dem Kopf der Landkarte lag das Hinweisband, weil `GuideRibbon` große Fenster aus einer eigenen Liste ohne die Landkarte las. Die Mischkultur sah aus wie ein Seitenfenster, stand aber nicht in `IsSide`: Kopf- und Werkzeugleiste, Menü und Fensterleiste fehlten, das Fenster blieb rechts in Grundgröße, und die Vorschau der Teilung lag im vergrößerten oder links angedockten Fenster neben dem Beet und über dem Fenster. Versalzeilen schrieben Einheiten groß, etwa „BEET 294 / 4 M²“ und „1 GEBIET = 72 × 72 M“ (BP-105.05, BP-105.06).

- **Große Fenster aus der Liste der Seitenfenster.** `GuideRibbon` in [GuideSheet.cs](../../native/Tal/GuideSheet.cs) zählt jedes offene Fenster außer den Seitenfenstern (`IsSide` in [Layout.cs](../../native/Tal/Layout.cs)) und dem Weltmenü als großes Fenster, wie die Regeln in `LintFaces`. Unter der Landkarte steht jetzt der Streifen mit Hilfe, Wissen und Hofrat.
- **Mischkultur als Seitenfenster.** `IsSide` nennt die Mischkultur, `PanelTitle` ihren Titel im eingeklappten Fenster. `DrawSplitPreview` in [SketchPanel.cs](../../native/Tal/SketchPanel.cs) zeichnet die Vorschau mit den Weltmarken in [Hud.cs](../../native/Tal/Hud.cs), also unter dem Fenster. `SplitPieces` teilt das Beet für die Vorschau und für die Flächen im Fenster.
- **Versalzeilen.** `Caps` in [TextFlow.cs](../../native/Tal/TextFlow.cs) schreibt die Ortszeile großer Fenster (`Modal` in [Windows.cs](../../native/Tal/Windows.cs)) und die Kopfzeile der Seitenfenster (`SideHead` in [Planner.cs](../../native/Tal/Planner.cs)) groß. Einheitenzeichen hinter einer Zahl, wie `UnitWord` sie kennt, bleiben unverändert, „Uhr“, „Stück“, „Min“ und „Std“ werden groß.
- **Proben.** `OK LESBARKEIT` prüft `Caps` an einer Kopfzeile mit m², °C, kg, l, Uhr und Malzeichen. `OK LANDKARTE IM SPIEL` verlangt, dass die Hilfe unterhalb der Fensterkarte beginnt. `OK MISCHBEET` in der Gartenprobe (`--tal-bench --tal-regen`) öffnet die Mischkultur in Grundgröße rechts, auf 113 % vergrößert und links angedockt: Sie ist ein Seitenfenster mit Kopfleiste, und beide Teile der Vorschau decken im Bild genau den Rand des Hochbeets. Dafür hält `DrawnForms` in [Bearings.cs](../../native/Tal/Bearings.cs) während der Probe die Lage jedes Umrisses im Bild fest.
- **Gegenproben.** Vier Gegenproben scheitern. Ohne die Mischkultur in `IsSide` scheitert die Probe der Mischkultur in Grundgröße an den Leisten („Mischkultur als Seitenfenster · 100 % rechts · Leisten False“). Zeichnet `MixedBedPanel` die Vorschau wieder selbst, liegt sie bei 113 % neben dem Beet („113 % rechts · Leisten True · Vorschau (-107.86, 515.39), (1612.81, 1029.08) · Beet (85.63, 469.44), (1427.27, 910.69)“). Mit der früheren Liste großer Fenster in `GuideRibbon` scheitert `--tal-check --tal-landkarte` an „Hilfestreifen unter der Landkarte“. Ohne die Ausnahme für Einheiten scheitert `--tal-check --tal-lesbar` an „BEET 294 / 4 M² · BIS -3 °C, 12 KG UND 5 L“.

Windows und die persönliche Abnahme stehen aus.

### Umrisse aus Seitenfenstern und Hinweisband neben der Navigation

Der Saatplan eines geteilten Beets zeichnete den Umriss seiner Teilfläche selbst, also unter dem Versatz und der Vergrößerung des Seitenfensters. Im vergrößerten oder links angedockten Saatplan lag der Umriss an falscher Stelle und über dem Fenster. Paket 12 hatte denselben Fehler an der Vorschau der Mischkultur behoben. Neben einem links angedockten Seitenfenster lag außerdem das Hinweisband über der Navigation, etwa über „Hof“ (BP-105.05).

- **Anmelden statt zeichnen.** `PanelForm` in [Bearings.cs](../../native/Tal/Bearings.cs) nimmt einen Umriss mit Farbe und Bauart an. `DrawPanelForms` zeichnet die Anmeldungen im Weltdurchgang von [Hud.cs](../../native/Tal/Hud.cs) unter dem Fenster, solange das anmeldende Fenster offen und nicht eingeklappt ist. Das Fenster meldet in jedem Bild neu an. `SeedDraftPanel` in [SeedShopping.cs](../../native/Tal/SeedShopping.cs) meldet die Teilfläche an.
- **Regel „Weltmarke im Fenster“.** `MarkForm` und `Boundary` zählen Umrisse, die zwischen `StartPanel` und `FinishPanel` entstehen. `LintFaces` in [FaceChecks.cs](../../native/Tal/FaceChecks.cs) meldet sie im offenen Seitenfenster. In Proben läuft `LintFaces` in jedem Bild, so fällt jedes Seitenfenster auf, das in einer Clientprobe selbst auf den Boden zeichnet.
- **Hinweisband neben der Navigation.** Neben einem links angedockten Seitenfenster rückt `FarmHud` die Navigation hinter das Fenster. `GuideRibbon` in [GuideSheet.cs](../../native/Tal/GuideSheet.cs) verschiebt das Hinweisband dann so, dass es zehn Punkte hinter der Navigation beginnt, und zeichnet es mit `SideRibbon` in einem eigenen Block. Seine Schaltflächen liegen danach an der verschobenen Stelle. Rechts angedockt, frei verschoben und ohne Fenster bleibt das Band, wo es war.
- **Proben.** `OK TEILFLÄCHE IM SAATPLAN` öffnet den Saatplan der rechten Teilfläche eines geteilten Erbsenbeets in Grundgröße rechts, auf 113 % vergrößert und links angedockt. Der zuletzt gezeichnete grüne Umriss deckt im Bild genau den Rand der Teilfläche, und die Regeln melden nichts Neues. `OK MISCHBEET` prüft in denselben drei Lagen zusätzlich die Regeln der Ansicht. Beide Proben werten jede „Weltmarke im Fenster“ als Fehler, auch aus Bildern vor der Probe.
- **Gegenproben.** Vier Gegenproben scheitern. Zeichnet der Saatplan die Teilfläche wieder selbst, scheitert `--tal-check --tal-kauf` schon in Grundgröße an „Weltmarke im Fenster · seeds · 1“. Zeichnet die Mischkultur ihre Vorschau wieder aus dem Fenster, scheitert `OK MISCHBEET` in Grundgröße an „Weltmarke im Fenster · mixed · 2“. Ohne `DrawPanelForms` im Weltdurchgang fehlt der grüne Umriss ganz („Umriss (0, 0), (0, 0)“). Ohne die Verschiebung des Hinweisbands scheitern Saatplan und Mischkultur links angedockt an „Überlagerung · seeds · Hof  H (449, 130), (208, 46) / Kontexthilfe (577, 118), (553, 45)“, die Mischkultur ebenso mit „mixed“.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 27 mit Nachbardörfern, Echo der Lieferungen, Erinnerung im Plaudern und Spiellogik beim Durchspielen

[Spielcode 0b297655317f](https://github.com/themakina/Bloom-Prosper/commit/0b297655317f0a0e9883d0845f6282c61902fb23ff7805495eac448be3581a39) · [Prüfstand 4cb6238b975c](https://github.com/themakina/Bloom-Prosper/commit/4cb6238b975cefee844d9f8c8f8bd6ca90ea97c8bfac4d35b52f3f202eb5f602) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung27-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung27-Linux.txt 'Sammellandung 27 mit Echo der Lieferungen, Erinnerung im Plaudern, Saatgut und Gießen im gewählten Werkzeug, Nachbardörfern mit Kleinstadt und Wunsch der Woche sowie der Spiellogik beim Durchspielen 8 bis 16, unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft das Echo der Lieferungen aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254), die Erinnerung im Plaudern aus [#289](https://github.com/themakina/Bloom-Prosper/pull/289), die Nachbardörfer mit Kleinstadt und dem Wunsch der Woche aus [#288](https://github.com/themakina/Bloom-Prosper/pull/288), Saatgut und Gießen im gewählten Werkzeug aus [#295](https://github.com/themakina/Bloom-Prosper/pull/295) und die Spiellogik beim Durchspielen 8 bis 16 aus [#282](https://github.com/themakina/Bloom-Prosper/pull/282), die mit [PR 300](https://github.com/themakina/Bloom-Prosper/pull/300) nach `main` kommen. Die Proben stehen unter [Echo der Lieferungen im Talboten](#echo-der-lieferungen-im-talboten), [Erinnerung im Plaudern](#erinnerung-im-plaudern), [Nachbardörfer, Kleinstadt und Wunsch der Woche](#nachbardörfer-kleinstadt-und-wunsch-der-woche), [Saatgut und Gießen im gewählten Werkzeug](#saatgut-und-gießen-im-gewählten-werkzeug) und für die Spiellogik beim Durchspielen mit [Rate und Steuern des Abends](#spiellogik-beim-durchspielen-mit-rate-und-steuern-des-abends), [Tieren und Steuern in der Hofübergabe](#spiellogik-beim-durchspielen-mit-tieren-und-steuern-in-der-hofübergabe), [Kosten in Honig, Wolle, Milch und Räucherfisch](#spiellogik-beim-durchspielen-mit-kosten-in-honig-wolle-milch-und-räucherfisch), [dem Geld des Abends in den Betriebsregeln](#spiellogik-beim-durchspielen-mit-dem-geld-des-abends-in-den-betriebsregeln), [dem Geld des Abends vor Rate und Steuern](#spiellogik-beim-durchspielen-mit-dem-geld-des-abends-vor-rate-und-steuern), [Vertragsstrafe und Löhnen im Geld des Abends](#spiellogik-beim-durchspielen-mit-vertragsstrafe-und-löhnen-im-geld-des-abends), [Börsenmeldungen für Waren in Einzahl und Mehrzahl](#spiellogik-beim-durchspielen-mit-börsenmeldungen-für-waren-in-einzahl-und-mehrzahl), [der Tageskarte am Talbach auf dem Fang](#spiellogik-beim-durchspielen-mit-der-tageskarte-am-talbach-auf-dem-fang) und [Obstblüten, Streuobst und Baumschnitt für jede Obstart](#spiellogik-beim-durchspielen-mit-obstblüten-streuobst-und-baumschnitt-für-jede-obstart). Die Einzelläufe `Bedienung-Saat-Giessen-Linux.txt`, `Erinnerung-Plaudern-Linux.txt`, `Lieferecho-Linux.txt`, `Nachbardoerfer-Linux.txt`, `Spiellogik10-Linux.txt`, `Spiellogik11-Linux.txt`, `Spiellogik12-Linux.txt`, `Spiellogik13-Linux.txt`, `Spiellogik14-Linux.txt`, `Spiellogik15-Linux.txt`, `Spiellogik16-Linux.txt`, `Spiellogik8-Linux.txt` und `Spiellogik9-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Die Spiellogik 8 bis 16 aus [#282](https://github.com/themakina/Bloom-Prosper/pull/282) entstand auf dem Stand der Sammellandung 21, die Nachbardörfer mit dem Wunsch der Woche aus [#288](https://github.com/themakina/Bloom-Prosper/pull/288) auf dem Stand der Sammellandung 23, Saatgut und Gießen aus [#295](https://github.com/themakina/Bloom-Prosper/pull/295) und die Erinnerung im Plaudern aus [#289](https://github.com/themakina/Bloom-Prosper/pull/289) auf dem Stand der Sammellandung 25. Das Echo der Lieferungen aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254) folgt auf seinem Zweig den Nachrichten zur Wetterlage, der Zweig hat `main` zuletzt mit der Sammellandung 17 aufgenommen. Im Sammellauf stehen alle auf dem Stand der [Sammellandung 26 mit Urteilen der Jury, Nachrichten aus dem Dorf, Kapitelfolge der Talgeschichte und Tierrassen](#sammellandung-26-mit-urteilen-der-jury-nachrichten-aus-dem-dorf-kapitelfolge-der-talgeschichte-und-tierrassen).

Zwei Stellen passten erst im Sammelstand zusammen. Die Chronikprobe aus #282 kannte die Fundstücke und Sammlungen aus verlassenen Orten noch nicht. Jetzt verlangt sie auch von „Volle Vitrine“ alle 70 Fundstücke und von „Heimatmuseum“ alle elf Sammlungen. In der Wertung Sammlungen beschreiben „Eine ganze Sammlung“ und „Fünf Sammlungen vollständig“ die einzelne Sammlung und versprechen nicht die ganze Wertung, `OK Auszeichnungskatalog` zählt deshalb sieben Stufen, die alles versprechen. Die Tageskarte vom Talbach aus #282 und der Handelsgang ins Nachbardorf aus #288 buchen im selben Fall des Streifzugs: Ein Gang an den Bach legt die Karte auf seine Fische, ein Handelsgang schreibt seine Verkaufsbelege gleich nach der Rückkehr und kauft keine Karte.

`OK UMLAND` mit der Tageskarte auf dem Fang, `OK NACHBARDÖRFER` und `OK DORFWÜNSCHE` sind im selben Kernlauf grün wie `OK FUNDSTELLEN` und `OK LANDKARTE`, `OK NACHBARDÖRFER IM SPIEL` im selben Client wie `OK LANDKARTE IM SPIEL`. Das Echo der Lieferungen steht in derselben freien Zeile wie die Nachrichten aus dem Dorf und zur Wetterlage, `OK ECHO DER LIEFERUNGEN IM TALBOTEN` ist im selben Client grün wie `OK DORFNACHRICHTEN IM TALBOTEN` und `OK DORFNACHRICHTEN ZUR WETTERLAGE IM TALBOTEN`. Die Erinnerung im Plaudern ist im selben Kernlauf grün wie `OK GEDÄCHTNIS` und `OK DORFGESCHICHTEN`. `OK DAUERLAUF` zählt dieselben Zufallsgriffe, Ernten, Verkäufe, Ansätze in der Küche, Streifzüge, Geschenke und Dorfanfragen wie im Lauf der Sammellandung 26, weiterhin ohne Befund P0 bis P2.

Die Pakete ändern weder Licht noch Dächer oder Wasser, der Lauf hat deshalb keine Grafikprobe. Goldlicht, Dachhaut, Abendsonne und Pfützenhimmel bleiben auf dem Lauf der [Sammellandung 25 mit Erinnerungen im Tal, Kurzhilfe im Fenster, eigenem Haus und Hoftor der Nachbarhöfe](#sammellandung-25-mit-erinnerungen-im-tal-kurzhilfe-im-fenster-eigenem-haus-und-hoftor-der-nachbarhöfe).

Kern-, Client- und Hilfelauf haben 1446 OK-Zeilen, 19 mehr als die [Sammellandung 26 mit Urteilen der Jury, Nachrichten aus dem Dorf, Kapitelfolge der Talgeschichte und Tierrassen](#sammellandung-26-mit-urteilen-der-jury-nachrichten-aus-dem-dorf-kapitelfolge-der-talgeschichte-und-tierrassen) mit 1427. Neu sind für das Echo `OK ECHO DER LIEFERUNGEN` und `OK ECHO DER LIEFERUNGEN IM TALBOTEN`, für die Nachbardörfer `OK NACHBARDÖRFER`, `OK NACHBARDÖRFER IM PREISSCHUTZ`, `OK NACHBARDÖRFER IM SPIEL`, `OK DORFWÜNSCHE`, `OK DORFWÜNSCHE IM PREISSCHUTZ` und `OK DORFWÜNSCHE IM SPIEL` und für die Spiellogik `OK STEUERN BUDGET`, `OK STEUERN ABEND`, `OK HOFUEBERGABE TIERE`, `OK HOFUEBERGABE STEUERN`, `OK KOSTENRECHNUNG BIENENSTAND`, `OK KOSTENRECHNUNG OFFENSTALL`, `OK REGELABEND`, `OK STEUERN ABENDFOLGE`, `OK STEUERN ABHOLABEND`, `OK REGELABHOLUNG` und `OK OBSTSCHNITT`. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 555 statt 537 Vorschauen ohne Wirkung im Preisschutz, 130 statt 128 Entscheidungen auf geladenen Kopien und 150 statt 148 Kauf- und Rückkaufwege.

### Echo der Lieferungen im Talboten

Neu sind `OK ECHO DER LIEFERUNGEN` und `OK ECHO DER LIEFERUNGEN IM TALBOTEN`.

- **Sätze und Auswahl.** `OK ECHO DER LIEFERUNGEN` liest 221 Sätze für die vier Dorfbetriebe: 75 für das Wiesencafé, 58 für den Gasthof, 48 für den Wochenmarkt und 40 für die Mühle. Für jede Ware, die ein Betrieb wünscht, gibt es in jeder Jahreszeit und in jedem der ersten fünf Jahre mindestens acht passende Sätze, ab dem zweiten Jahr auch Sätze des laufenden Jahres, und jeder Satz ist erreichbar. Sätze zur Ware verdrängen die zu ihrer Warengruppe. Kein Satz nennt Dorfleute, Termine des Dorfkalenders, Dorfschau, Dorfprojekte, Zahlen oder Preise.
- **Talbote.** Die Probe liefert auf einem neuen Hof sechsmal Radieschen aus einem Liefervertrag an die Mühle und einmal Ware auf eine Anfrage. Am Morgen danach steht das Echo genau dann an der Stelle der Nachricht aus dem Dorf, wenn diese Platz hätte. Wie bei der Nachricht weicht höchstens die Erntezeile, Preis, Hofküche und Wetter bleiben. Das Echo stand an 2 von 6 Morgen. Die Jahreszeit zählt vom Liefertag, auch nach einer Lieferung am letzten Tag des Frühlings. Verkäufe an Markt, Hofstand und in der Dorfrunde, Verluste und Belege ohne Ware bekommen kein Echo, ein Hof ohne Dorfplatz ebenso. Lesen verbraucht keinen Zufallszug und ändert den Spielstand nicht, nach dem Laden steht dasselbe Echo.
- **Bedienung.** `OK ECHO DER LIEFERUNGEN IM TALBOTEN` öffnet den Talboten am Morgen nach der ersten Abholung der Mühle. „Mühle · Die Radieschen vom Hof sind bei den Gästen schnell vergriffen.“ steht in zwei Zeilen ohne Überlagerung, die Anzeige bucht nichts, nach dem Laden steht dasselbe Echo, und jeder der 221 Sätze passt mit Ort in zwei Zeilen der Spalte.

Windows und die persönliche Abnahme stehen aus.

### Erinnerung im Plaudern

Neu ist der Abschnitt zur Erinnerung in `OK FREUNDSCHAFT`.

- **Kern.** Die [Kernprobe der Freundschaft](../../native/TalTests/FriendTests.cs) (`--freundschaft`) lässt Hannas Haushalt auf einem neuen Hof mit Dorfleben eine abgesagte Übergabe von Tomaten merken. Am selben Tag fehlt die Zeile, am Morgen danach steht nach dem Laden genau eine Zeile „memory“ mit dem Satz aus [Erinnerungen.psv](../../native/TalCore/Erinnerungen.psv) und dem Namen der Ware, bei Jonas keine. Das Gespräch über diese Zeile bringt dieselben 12 Punkte, merkt den Satz als letzte Zeile und lässt Vertrauen, Treue, Aufschläge, Markt und Kasse gleich. Ein Hof ohne Dorfleben mit demselben Anlass hat keine solche Zeile. `OK GEDÄCHTNIS`, `OK TAGESABLAUF` und `OK DORFGESCHICHTEN` bleiben im selben Kernlauf grün.
- **Spiel.** Das Fenster **Freunde im Dorf** ändert sich nicht. `OK FREUNDE IM DORF`, `OK DORFGESCHICHTEN IM FENSTER` und `OK ERINNERUNGEN FENSTER` bleiben im selben Clientlauf grün.

Windows und die persönliche Abnahme stehen aus.

### Nachbardörfer, Kleinstadt und Wunsch der Woche

Neu sind `OK NACHBARDÖRFER`, `OK NACHBARDÖRFER IM PREISSCHUTZ` und `OK NACHBARDÖRFER IM SPIEL`, dazu `OK DORFWÜNSCHE`, `OK DORFWÜNSCHE IM PREISSCHUTZ` und `OK DORFWÜNSCHE IM SPIEL`.

Neu in BP-012.03: Ab dem dritten Ring um den Hof liegen in Gebieten ohne Ort und ohne Fundstelle Nachbardörfer aus zwölf Dorfarten, sieben bis neun Gebiete weit genau eine Kleinstadt. Name, Art, Einwohner, Läden, Leute, Markttag und Geschichte folgen fest aus Startwert und Lage, der Spielstand hält nur Besuche, Erlöse, erfüllte Wünsche und den laufenden Gang fest. Unter **Ins Dorf** wählt man bis zu drei Waren, **Losgehen** bringt sie hin, bis zur Rückkehr bleiben sie gebunden. Neu in BP-012.04: In gut der Hälfte der Wochen wünscht sich in einem Dorf jemand eine bestimmte Menge einer Warengruppe, in der Kleinstadt fast jede Woche. Wer sie bis Sonntag in einem Gang bringt, bekommt für genau diese Stück ein Viertel mehr.

- **Dörfer und Kleinstadt.** `OK NACHBARDÖRFER` prüft 12 Dorfarten mit je drei Geschichten, 22 Läden und 10 Warengruppen, für jede Hofware fragt ein Ort. In fünf Gegenden liegen 360 Dörfer nur in leeren Gebieten mit Abstand, je genau eine Kleinstadt sieben bis neun Gebiete weit, ein neuer Startwert ergibt eine andere Gegend. Faktoren und Bedarf steigen mit Lieblingsware und Markttag, die Stadt kauft jede Gruppe.
- **Handelsgang.** Der Gang nach Steinkirchen (Brauereidorf) bringt 12 Eier und 8 Möhren für 290,94 € statt 220,72 € am Talmarkt und dauert 144 Minuten. Die Ware bleibt unterwegs gebunden, auch nach Speichern und Laden, kein anderer Auftrag kommt dazwischen. Nach der Rückkehr bucht der gemeinsame Verkaufsweg genau das Angebot mit Beleg „Nachbardorf“, Tagebuch und Erfahrung im Handel, der Talmarkt bleibt unberührt. Ein Gang je Ort und Tag, die Nachwirkung klingt in vier Tagen ab, ein Abbruch gibt die Ware frei, falsche Speicherteile werden abgelehnt.
- **Wunsch der Woche.** `OK DORFWÜNSCHE` prüft vier Anlässe je Warengruppe und ein Jahr in drei Gegenden: 55 % der Dorfwochen und 76 % der Stadtwochen haben einen Wunsch. Ludwig in Eichenrode wünscht 6 Stück Gemüse bis Tag 14. 5 Stück bringen keinen Aufschlag, 6 Stück 163,27 € statt 130,59 €, mehr Stück tragen den Aufschlag nur auf die gewünschte Menge. Danach gilt der Wunsch als erfüllt, ein zweiter Gang in derselben Woche bringt keinen zweiten Aufschlag, falsche Wochen im Spielstand werden abgelehnt.
- **Preisschutz.** `OK NACHBARDÖRFER IM PREISSCHUTZ` und `OK DORFWÜNSCHE IM PREISSCHUTZ` prüfen Vorschauen ohne Wirkung, denselben Gang auf zwei geladenen Kopien, Ware erst mit der Rückkehr fort und Geld genau in der angekündigten Höhe, mehr Stück nie teurer je Stück und den Aufschlag des Wunschs nur für die volle Menge einmal je Woche.
- **Bedienung.** `OK NACHBARDÖRFER IM SPIEL` misst die Texte von 2164 Orten aus 30 Gegenden mit 11995 Kärtchen, zeigt die Kleinstadt als Gerücht im Nebel und ein Dorf erst als Dächer, entdeckt es auf einem echten Gang, wählt Ware mit Plus, Minus und Mengenzahl über die Seiten der Dorfansicht und geht über **Losgehen** für genau 90,63 € statt 69,53 €, mit Speichern unterwegs und der Hofsuche als Einstieg. `OK DORFWÜNSCHE IM SPIEL` misst 62114 Wünsche aus 30 Gegenden über ein Jahr, findet den Hinweis auf der Karte und Person und Anlass am Zeiger und erfüllt den Wunsch über die Dorfansicht. Zusammen bleiben 216 Bedienflächen ohne Überlagerung.

Windows und die persönliche Abnahme stehen aus.

### Saatgut und Gießen im gewählten Werkzeug

Paket 20 der Bedienung setzt auf [Kurzhilfe in sechs weiteren Fenstern](#kurzhilfe-in-sechs-weiteren-fenstern) auf.

- **Saatgut und Gießen (BP-136.01).** Bisher stand im gewählten Saatwerkzeug weiter „Wähle „Saatgut“, die Art und den Abstand“, im Gießwerkzeug „Wähle „Gießen“ und den Bedarf oder eine Menge in Litern“. Jetzt steht der Weg in [Wegweiser.psv](../../native/TalCore/Wegweiser.psv) als eigener Satz in eckigen Klammern. Im gewählten Werkzeug nennen Hinweisband und Kurzhilfe „Lege Art und Abstand fest“ und „Lege den Bedarf oder eine Menge in Litern fest“.
- **Objekthilfe und Schlauchwagen.** Objekthilfe und Weltmenü eines leeren Beets führen zur Aussaat, der Schlauchwagen zum Gießen. Das Werkzeug ist dort noch nicht gewählt, darum nennen sie weiter den Weg, „Wähle „Saatgut““ und „Wähle „Gießen““.
- **Kern.** `OK WEGWEISER` (`--centre`) prüft siebzehn Themen mit Weg, darunter Saatgut und Gießen.
- **Client.** `OK HILFEZIELE` (`--tal-check --tal-hilfeziele`) springt aus der Hilfe in alle siebzehn Fenster und Werkzeuge. Weil der Sprung zur Aussaat ohne leeres Beet zur Beetplanung führt, prüft die Probe das Saatwerkzeug an einem frisch gegrabenen Beet. Dort prüft sie auch Objekthilfe und Schlauchwagen mit Weg.
- **Gegenprobe.** Zählt die Objekthilfe als Werkzeug, scheitert die Probe an „Objekthilfe am leeren Beet nennt den Weg zur Aussaat · Lege Art und Abstand fest“.

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Rate und Steuern des Abends

`OK STEUERN BUDGET` und `OK STEUERN ABEND` sind neu, `OK STEUERN FENSTER` prüft und nennt mehr.

#### Ein Kauf übersieht die Steuern des Abends

**Befund (BP-071.10, BP-091.01, BP-131.01).** Vor einer Ausgabe hielten der Hofrat mit „Budget vor dem Kauf“, der Kostenhinweis im Fensterkopf, „Kosten und Folgen“ und die Nachtvorschau nur die nächste Kreditrate und den Kühlstrom frei. Am Fälligkeitstag einer Nachzahlung ließ sich so ein Kauf ohne Warnung abschließen, nach dem das Geld für das Finanzamt fehlte, und am Abend kam der Säumniszuschlag.

Jetzt bindet `Valley.BoundCash` die nächste Rate und die Steuern des Abends aus `Valley.TaxTonight`, wie Hofkasse und Prognose sie rechnen. Der Hofrat warnt vor einem solchen Kauf und nennt die Steuern als Grund, „Kosten und Folgen“ nennt „Steuern heute Abend“, der Kostenhinweis zeigt „Steuern heute Abend gefährdet“ vor „Nächste Rate gefährdet“, und die Nachtvorschau zieht die Steuern ab. Ohne Steuerbuch und nach der Zahlung bleiben alle Texte wie bisher. Die Probe nimmt den Hof aus dem Steuerjahreslauf am Fälligkeitstag der Nachzahlung von 214,64 € mit 400 € in der Kasse: Bis zu einem Kauf von 185,36 € bleibt der Hofrat still, bei 200 € warnt er. Ohne die Steuern im gebundenen Geld oder ohne ihren Satz in „Kosten und Folgen“ scheitert sie an „Gebundenes Geld mit Steuern“, mit einem Hofrat, der nur die Rate prüft oder die Steuern nicht nennt, an „Kauf gefährdet die Steuern“. Im Client scheitert `OK STEUERN FENSTER` ohne den neuen Kostenhinweis an „Kostenhinweis warnt vor den Steuern“ und mit einer Nachtvorschau ohne Steuern an „Nachtvorschau zieht die Steuern ab“.

#### Rate und Steuern am selben Abend

**Befund (BP-071.10, BP-136.10).** Am Abend bucht die Bank die Kreditrate vor dem Finanzamt, und zwar nur ganz. „Heute am Hof“ verglich die Steuern der nächsten drei Abende aber allein mit der Kasse. Deckte die Kasse Rate und Nachzahlung jeweils für sich, beide zusammen jedoch nicht, schwieg die Zeile, die Bank nahm die Rate, und die Nachzahlung blieb mit Säumniszuschlag offen. Das Ruhefenster nannte vor der Nacht weder Rate noch Steuern.

Jetzt zählt `Valley.RateOn` die fällige oder überfällige Rate ab ihrem Abend vor den Steuern, und die Zeile nennt sie im Text. Das Ruhefenster zeigt nach Ställen und Bienen `Valley.NightBill`: Rate und Steuern des Abends, den Fehlbetrag nach Löhnen, Kühlstrom und Police in derselben Rechnung wie die Kassenprognose und die Folge in der Reihenfolge des Abends. „Hofkasse öffnen“ führt zum Ratenplan oder ohne fällige Rate zur Seite **Steuern**. Die Probe leiht auf demselben Hof 20 € für zwei Wochen, die erste Rate von 10,20 € fällt mit der Nachzahlung auf Tag 63. Mit 220 € meldet die Zeile zwei Tage vorher 4,84 € Fehlbetrag mit der Rate davor, das Ruhefenster am Abend ebenso, ohne Geld für die Rate meldet zuerst die Bank, mit 224,84 € bleibt alles still, und der gespielte Abend zahlt die Rate und lässt die Nachzahlung offen. Eigene Texte gelten für einen Abend nur mit Steuern, nur mit Rate und für eine überfällige Rate. Ein versichertes Beet und eine Abendschicht einer Aushilfe zeigen, dass Police und Lohn wie in der Prognose vor der Rate abgehen, bis auf den Cent. Ohne die Rate in der Zeile scheitert die Probe an „Rate vor den Steuern“, mit dem Kühlstrom allein oder ohne Police an „Police vor der Rate“, ohne Lohn an „Lohn vor der Rate“, mit einer immer gedeckten Rate an „Beides offen“ und ohne überfällige Raten an „Überfällige Rate“. Rechnet die gemeinsame Police der Prognose nichts mehr, scheitern Steuer- und Betriebsprobe. Im Client scheitert `OK STEUERN FENSTER` ohne den Hinweis an „Ruhefenster nennt die Steuern des Abends“ und mit einem Weg nur zum Ratenplan an „Ruhefenster führt zu den Steuern“.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --steuern
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-steuern
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Tieren und Steuern in der Hofübergabe

`OK HOFUEBERGABE TIERE` und `OK HOFUEBERGABE STEUERN` sind neu, `OK HOFUEBERGABE SPIEL` und `OK KERZEN` prüfen mehr.

#### Die Hofübergabe kennt Weidetiere, Bienenvölker und Steuern nicht

**Befund (BP-072.04, BP-052.01, BP-052.02).** Die Gegenüberstellung der Hofübergabe zählte unter Eigentum Flurstücke, Beete, Bauten, Obstbäume, Hühner, Teichfische und Ware. Schafe und Ziegen im Offenstall und Bienenvölker fehlten, obwohl die Übergabe sie wie alle Tiere beim Hof lässt.

Jetzt nennt die Zeile Schafe, Ziegen und Bienenvölker nach Art und Zahl wie das Fenster am Offenstall. Eine leere Beute zählt nur als Bau. Die Probe baut auf einem Hof einen Offenstall und einen Bienenstand: Ohne Tiere nennt die Zeile keine Tiere, mit zwei Schafen, einer Ziege und einem Volk „2 Schafe · 1 Ziege · 1 Bienenvolk“. Die Übergabe lässt den Spielstand bis auf die Leitung gleich, auch nach dem Laden, und nach der Abgabe des Volks an den Imkerverein fehlt es in der Zeile. Ohne Weidetiere oder ohne Volk scheitert die Probe an „Eigentum mit Weidetieren und Volk“, zählt eine leere Beute mit, an „Leere Ställe und Beute“.

**Befund (BP-072.04, BP-071.10).** Unter Verpflichtungen standen Kredit, Liefervertrag, Vorbestellungen, Lieferung, Police und Personal, die Steuern fehlten. Eine Nachzahlung mit Säumniszuschlag oder eine Erklärung mit Frist ging so ohne Hinweis an die neue Leitung.

Jetzt nennt die Zeile die Steuerpflicht beim Finanzamt mit offenem Betrag und frühestem Termin, mit einer Erklärung bis zum Fristende, dem Bescheid am Abend der Abgabe oder der Schätzung nach Fristende. Nach dem Ende der Pflicht bleiben Forderungen und die Erklärung für die gezählten Tage des Jahres stehen, ohne Rest verschwindet die Angabe. Die Probe spielt den Hof aus dem Steuerjahreslauf: Pflicht allein, Erklärung für Jahr 1 bis Tag 70, Bescheid am Abend, 214,64 € fällig an Tag 63, heute fällig und fällig seit Tag 63, nach dem Ende Forderung und Erklärung für Jahr 2. Ohne die Steuern scheitert sie an „Laufende Pflicht“, mit einem heutigen Termin als überfällig an „Heute fällig“, ohne Bescheid an „Bescheid am Abend“, ohne Erklärung nach dem Ende an „Nach dem Ende“ und mit einer Angabe ohne Rest an „Beendete Pflicht ohne Rest“.

**Befund (BP-072.04).** Mit Steuern und Tieren passte die volle Gegenüberstellung eines ausgebauten Hofs mit dem längsten erlaubten Namen nicht mehr auf die Karte, die letzte Zeile wurde gekürzt. Jetzt rücken erst die Abstände zwischen den Themen von 10 bis auf 6 Punkte und dann die Zeilen von 20 bis auf 17 Punkte zusammen, bevor die Karte kürzt. Im Client scheitert `OK HOFUEBERGABE SPIEL` ohne diese Anpassung an „Volle Gegenüberstellung ohne Kürzung“.

`OK KERZEN` prüft dazu, dass Kerzen wie jedes Hoferzeugnis als Geschenk wählbar sind. Die offenen Risiken sagten bisher das Gegenteil.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --hofuebergabe
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-uebergabe
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Kosten in Honig, Wolle, Milch und Räucherfisch

`OK KOSTENRECHNUNG BIENENSTAND` und `OK KOSTENRECHNUNG OFFENSTALL` sind neu, `OK RÄUCHERGANG` und `OK Weidetiere · Heu hält` prüfen mehr.

#### Honig, Wolle, Milch und ihre Waren trugen keine Herstellkosten

**Befund (BP-071.01, BP-052.01).** Die Betriebsrechnung legt Saat, Kompost, Hühnerfutter, Besatz und Zutaten auf Beet, Stall, Teich oder Herd und mit der Ernte in die Ware. Die Spieltipps versprechen das für jeden Einkauf. Am Bienenstand dagegen standen Winterfutter, Gläser und Dochte als laufende Kosten des Tages im Hofbuch, und der Honig ging ohne Herstellkosten in den Deckungsbeitrag.

Jetzt liegt Winterfutter auf dem Volk, bis die nächste Ernte es mit ihren Gläsern in den Honig trägt. Kerzen tragen ihre Dochte, Wachsplatten bleiben ohne Kosten. Gibt man das Volk ab, steht sein Futter sofort als Verlust des Honigs unter Verderb, und ein neues Volk am selben Stand beginnt ohne fremde Kosten. Stirbt es, schließt die Nacht seine Kostenstelle ebenso. Die Probe setzt auf Hof 263 ein Volk ein und füttert es für 4,50 €. Das Futter liegt über Nacht auf dem Stand und nicht unter den laufenden Kosten. Mit vollem Honigraum und Schubkarre erntet die Hofperson 18 Gläser: Der Honig trägt Futter und 11,70 € Gläser, die sechs Wachsplatten tragen nichts, acht Kerzen tragen 2,00 € Dochte. Sechs verkaufte Gläser bringen ihren Anteil an Futter und Gebinde in den Wareneinsatz, der Rest bleibt mit seinem Anteil im Lager. Nach einer zweiten Gabe am nächsten Tag gibt sie das Volk ab. Liegt das Futter nicht auf dem Volk, scheitert die Probe an „Futter liegt auf dem Stand“, hält ein lebendes Volk seine Kosten nicht über Nacht, an „Futter bleibt über Nacht auf dem Volk“. Tragen Ernte oder Gläser nicht in den Honig, scheitert sie an „Honig trägt Futter und Gläser“, ohne Dochte auf den Kerzen an „Kerzen tragen ihre Dochte“ und mit Futter auf dem Stand nach der Abgabe an „Abgabe lässt das Futter als Verlust zurück“.

**Befund (BP-052.02, BP-052.04, BP-054.01).** Gekauftes Heu stand am Kauftag als laufende Kosten im Hofbuch. Wolle und Milch gingen ohne Herstellkosten in Garn, Käse und Joghurt, und Lab, Salz, Kultur und Gläser blieben Tagesaufwand.

Jetzt ist gekauftes Heu Vorrat zum Kaufpreis, jedes Gramm mit demselben Anteil, Heu aus der Mahd ohne Wert. Frisst eine Gruppe nachts Heu, geht der Anteil des gefressenen gekauften Heus nach dem Futterbedarf auf ihre Tiere. Schur und Melken tragen die Kosten der Tiere, die Wolle oder Milch gaben, in die neue Charge. Garn, Käse und Joghurt übernehmen den Anteil ihrer Wolle oder Milch, Käse dazu Lab und Salz, Joghurt Kultur und Gläser. Ein abgegebenes oder gestorbenes Tier lässt sein Heu in der Nacht als Verlust seiner Ware zurück, aussortiertes gekauftes Heu geht mit seinem Anteil unter Verderb. Die Probe baut auf Hof 783 einen Offenstall mit zwei Schafen und zwei Ziegen und kauft vier Ballen für 27,60 €. Das Heu steht im Vorrat, die ersten Nächte weiden die Tiere, ab der sechsten fressen sie Heu, und jedes gefressene Gramm trägt seinen Anteil auf die Tiere. Eine abgegebene Ziege lässt nach der Nacht 2,11 € Heu als Verlust der Milch zurück. Schur und Melken tragen 14,46 € in die Wolle und 7,95 € in die Milch, nur Tiere, die Wolle oder Milch gaben, leeren ihre Kostenstelle. Garn übernimmt den Anteil seiner Portion Wolle, ein Frischkäse zwei Liter Milch und 0,40 € Lab und Salz, zwei Gläser Joghurt einen Liter mit Kultur und Gläsern. Der verkaufte Käse trägt Milch als Zutat und Lab und Salz als Verarbeitung im Wareneinsatz. Ist das Heu kein Vorrat oder fehlt ihm der Name, scheitert die Probe an „Heu ist Vorrat“. Geht das gefressene Heu nicht auf jedes Tier oder hält ein Tier seine Kosten nicht über Nacht, scheitert sie an „Jedes Tier trägt Heu, bevor der Vorrat endet“. Ohne Kostenübergang bei Schur und Melken scheitert sie an „Heu in Wolle und Milch“, ohne die Wolle im Garn an „Garn übernimmt seine Wolle“, mit Lab und Salz als Tagesaufwand an „Käse trägt Milch, Lab und Salz“ und mit einem Spielstand, der den Heuvorrat nicht annimmt, an „Form des Betriebsbuchs“. `OK Weidetiere · Heu hält` scheitert mit Wert auf dem Mahdheu an „Mahdheu ohne Buchwert“ und ohne den Verderb des aussortierten Ballens an „Verdorbener Ballen mit seinem Buchwert unter Verderb“.

**Befund (BP-047.13).** Die Räucherkammer legte die Kosten des Fangs auf den Räucherfisch, die Späne blieben laufende Kosten, anders als Zutaten und Kochkosten am Herd. Jetzt trägt der Räucherfisch Fang und Späne, und der Warenwert des Hofs wächst genau um die Späne. Mit den Spänen als Tagesaufwand scheitert `OK RÄUCHERGANG` an „Fang und Späne liegen auf dem Räucherfisch“.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --enterprise
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --weidetiere
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --raeucherkammer
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit dem Geld des Abends in den Betriebsregeln

`OK REGELABEND` ist neu.

#### Betriebsregeln gaben das Geld des Abends aus

**Befund (BP-079.01, BP-071.10).** Eine Regel, die selbst handelt, gab bis zu ihrem Kostenlimit aus, ohne auf den Abend zu sehen. Vor einem Kauf warnen Kostenhinweis und Hofrat, wenn danach Rate, Steuern oder Kühlstrom des Abends nicht mehr gedeckt sind, und das Ruhefenster rechnet Löhne, Kühlstrom und Police vor Rate und Steuern. Eine Wasserlieferung, eine Vertretung oder Vlies aus einer Regel konnte die Kasse dagegen so weit leeren, dass am Abend Rate oder Steuern offen blieben.

Jetzt zieht die Regel vor einem Auftrag, der Geld kostet, dieselben Beträge ab wie das Ruhefenster: offene Löhne, Kühlstrom der Nachtvorschau, Police, die fällige Rate und die Steuern des Abends. Fehlt danach Geld, wird der Auftrag ein Vorschlag, und die Hofpost nennt Betrag, Posten und Fehlbetrag. Ein höheres Kostenlimit hilft dann nicht, deshalb nennt die Meldung diesen Grund vor dem Kostenlimit. Vlies deckt nur so viele Beete, wie Kostenlimit und Kasse nach dem Abend bezahlen. Von Hand bleibt jeder Vorschlag ausführbar. Den Lohn einer Vertretung zahlt der Hof zu Schichtbeginn, die Regel hält ihn deshalb über den Abend hinaus in der Kasse.

Die Probe nimmt drei Fälle. Hof 1 hat eine Schicht von 20 bis 22 Uhr, ein versichertes Beet und die erste Rate eines kleinen Kredits heute Abend, zusammen 17,10 €, und in einer Trockenzeit fehlen dem Brunnen 15 l für 4,50 €. Mit einem Cent zu wenig wird die Lieferung ein Vorschlag mit „Heute Abend braucht die Kasse 17,10 € für Löhne, Police und Rate. Mit diesem Auftrag fehlten 0,01 €.“ Von Hand geliefert nennt das Ruhefenster den Cent, mit dem Cent liefert die Regel selbst und lässt genau den Betrag des Abends in der Kasse. Auf Hof 263 ist Tomke krank und Enno vertritt morgen für 13,36 €, heute Abend sind Rate und 40 € Steuern fällig: Mit einem Cent zu wenig wartet die Vertretung als Vorschlag, mit dem Cent bucht die Regel selbst. In der Frostnacht der Frostprobe reicht das Kostenlimit von 9 € für drei Beete, die Kasse nach der Rate für eines: Die Regel legt Vlies über ein Beet und schlägt zwei weitere vor. Mit 2 € nach der Rate legt sie nichts, schlägt alle drei vor und nennt den Abend statt des Kostenlimits von 5 €.

Ohne die Prüfung des Abends scheitert die Probe an „Lieferung wartet auf das Geld des Abends“, ohne Löhne, Police oder Rate im Betrag ebenso, ohne Steuern an „Vertretung wartet auf das Geld des Abends“. Kauft die Regel Vlies nur nach dem Kostenlimit, scheitert sie an „Vlies nur so weit, wie die Kasse nach der Rate reicht“, und nennt sie das Kostenlimit vor dem Abend, an „Ohne Geld für ein Beet der ganze Bedarf mit dem Grund des Abends“. Den Kühlstrom liest die Regel aus derselben Nachtvorschau wie das Ruhefenster, die Probe hat keinen. Was während einer Sanierung abends an den Fonds geht, rechnen weder Ruhefenster noch Regel ein.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --regeln
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit dem Geld des Abends vor Rate und Steuern

`OK STEUERN ABENDFOLGE` ist neu.

#### „Heute am Hof“ und Kreditwarnung übersahen die Zahlungen vor der Rate

**Befund (BP-071.10, BP-136.10).** Am Abend bucht der Hof zuerst offene Löhne, Kühlstrom und die Police der Ernteversicherung, dann die Rate der Bank und zuletzt die Steuern. Das Ruhefenster rechnet so, „Heute am Hof“ und die Kreditwarnung der Hofkasse verglichen Rate und Steuern aber nur mit der heutigen Kasse. Reichte das Geld für die Rate allein, aber nicht nach dem Lohn einer Schicht am Abend, sagte die Zeile nichts, und die Hofkasse nannte keinen Fehlbetrag. Am Abend blieb die Rate dann offen.

Jetzt ziehen Zeile, Kreditwarnung und der Schritt zu den Steuern vorher ab, was der heutige Abend bucht, mit denselben Beträgen wie das Ruhefenster (`BeforeCredit`). Vor einer Rate an einem späteren Tag zählen auch die Steuern von heute, denn das Finanzamt zieht sie heute Abend ein (`RateGap`). Die Kreditwarnung sagt dann „Nach den Zahlungen von heute Abend fehlen …“, am Tag der Rate „Nach den übrigen Zahlungen des Abends fehlen …“ wie das Ruhefenster. Der Schritt zu den Steuern nennt Betrag und Posten: „Davor gehen heute Abend 6,68 € für Löhne ab.“ Die Betriebsregeln lesen dieselben Posten (`AheadOfCredit`).

Die Probe spielt Hof 263 mit Steuerpflicht, einem kleinen Kredit über 20 € und der Aushilfe Enno von 20 bis 22 Uhr. Am Tag 63, dem Vortag der Rate von 10,20 €, fällt die Nachzahlung von 214,64 € an, Ennos Lohn beträgt 6,68 €. Mit 231,51 € in der Kasse nennen Zeile und Kreditwarnung „Für die Rate fehlen 0,01 €“, das Ruhefenster schweigt, weil Lohn und Steuern selbst gedeckt sind. Der bis Mitternacht gespielte Abend zahlt Lohn und Steuern, an Tag 64 fehlt der Cent, und die Rate bleibt offen. Mit dem Cent mehr bezahlt der Hof alles. Am Tag 64 arbeitet Enno wieder, Zeile, Kreditwarnung und Ruhefenster nennen nach dem Lohn denselben Cent, und wieder bestätigt der gespielte Abend die Ansage. Derselbe Hof ohne Kredit nennt am Tag 63 „Für die Steuern fehlen 0,01 €“ mit dem Lohn als Posten, und die Nachzahlung bleibt am Abend offen.

Ohne die Zahlungen des Abends in `RateGap` scheitert die Probe an „Rate morgen nach Lohn und Steuern“, ebenso ohne die Steuern von heute vor einer späteren Rate, mit dem alten Fehlbetrag in der Kreditwarnung und mit dem alten Vergleich in der Zeile. Ohne den Lohn im Schritt zu den Steuern scheitert sie an „Steuern nach dem Lohn“, ohne den Lohn im Ruhefenster an „Lohn vor der Rate“ in der Abendprobe der Steuern. `Finish` schließt in den Proben einen Tag sofort, eine später am Tag gebuchte Schicht entfällt dann ohne Lohn. Die Probe lässt den Tag deshalb wie die Ruhe im Spiel bis Mitternacht laufen. Löhne, Kühlstrom und Police späterer Abende vor einer Rate in ein oder zwei Tagen zählen Zeile und Warnung nicht, die nennt die Kassenprognose.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --steuern
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Vertragsstrafe und Löhnen im Geld des Abends

`OK STEUERN ABHOLABEND` und `OK REGELABHOLUNG` sind neu, `OK STEUERN FENSTER` prüft mehr.

#### Hofkasse und „Heute am Hof“ rechneten verschiedene Abende

**Befund (BP-071.10, BP-136.10, BP-072.01, BP-079.01).** Ist heute eine Abholung aus dem Liefervertrag fällig und fehlt die Ware, nimmt der Abend nach Löhnen und Kühlstrom eine Vertragsstrafe, soweit Geld da ist. Erst danach folgen Police, Rate und Steuern. Der Kopf der Hofkasse zog die Strafe vor der Rate ab, „Heute am Hof“, die Kreditwarnung, das Ruhefenster und die Betriebsregeln nicht. Reichte die Kasse für die Rate, aber nicht nach der Strafe, schwiegen sie, und am Abend blieb die Rate offen. Umgekehrt ließ der Kopf der Hofkasse die Löhne der Schichten weg, die heute noch beginnen, obwohl „Heute am Hof“ sie seit dem letzten Paket abzieht.

Jetzt nennt `AheadOfCredit` die Posten in der Reihenfolge des Abends: Löhne, Kühlstrom, die Vertragsstrafe aus der Kasse danach (`MissedPickupRisk`) und die Police. Zeile, Kreditwarnung, Ruhefenster, Betriebsregeln und der Kopf der Hofkasse (`EveningCosts`) lesen dieselben Beträge. Der Kassenstand zeigt offene Löhne als erste Zeile unter „Heute Nacht“, ohne Police warnt er nicht mehr vor einem ungedeckten Beitrag. Weil die Strafe höchstens nimmt, was in der Kasse liegt, zählt eine Betriebsregel sie nur, wenn danach noch Police, Rate oder Steuern folgen.

#### Der Kostenhinweis kannte Löhne und Police nicht

**Befund (BP-131.01, BP-091.01).** Der Kostenhinweis im Fensterkopf von Fachmarkt, Markthalle und Baumenü warnte vor den Steuern des Abends und der nächsten Rate. Ein Kauf, nach dem der Lohn einer Schicht am Abend oder die Police nicht mehr gedeckt war, hieß „Danach …“. Hofrat und Nachtvorschau zogen Löhne und Police ebenso wenig ab.

Jetzt warnt `SpendingRisk` in der Reihenfolge des Abends: „Guthaben reicht nicht“, „Löhne heute gefährdet“ (auch mit Kühlstrom), „Police heute gefährdet“, „Steuern heute Abend gefährdet“ und „Nächste Rate gefährdet“. Eine Vertragsstrafe allein warnt nie, sie rückt nur die folgenden Zahlungen näher an die Grenze. Der Hofrat nennt unter „Budget vor dem Kauf“ dieselben Posten, die Nachtvorschau (`NightRest`) zieht sie ab und nennt sie.

#### So prüfen die Proben

Die Kernprobe spielt Hof 263 mit einem kleinen Kredit über 24 € und einem Liefervertrag über Radieschen, dessen Abholung am Ratentag fällig ist. Die Strafe beträgt 30,30 €, die Rate 12,24 €. Ein Cent unter beiden nennen Zeile, Kreditwarnung und Ruhefenster „fehlen 0,01 €“, und der bis Mitternacht gespielte Abend nimmt die Strafe und lässt die Rate offen. Genau gedeckt zahlt er beides. Derselbe Hof ohne Kredit warnt nie. Mit Ennos Schicht für 6,68 € am Abend warnt der Kostenhinweis einen Cent nach „Nächste Rate gefährdet“ mit „Löhne heute gefährdet“, der Hofrat nennt die offenen Löhne, die Nachtvorschau zieht den Lohn ab. Ein Hof mit einer Police von 0,22 € hört „Police heute gefährdet“. Die Regelprobe lässt die Brunnenregel am ersten Abholabend ohne Ware für 4,50 € selbst liefern, danach nimmt die Strafe nur, was bleibt. Am Ratentag wartet dieselbe Lieferung als Vorschlag, solange danach Strafe und Rate offen blieben, mit einem Cent mehr liefert die Regel selbst. Im Client warnt der Kostenhinweis am Hofstand zuerst vor dem Lohn, der Kassenkopf zieht ihn ab, und der Kassenstand nennt Löhne, Kühlung, Versicherung, Fällige Rate, Steuern und Fehlbetrag ohne Überlagerung.

Ohne die Strafe in `AheadOfCredit` scheitert die Kernprobe an „Strafe vor der Rate“ und die Regelprobe an „Strafe allein hält die Regel nicht auf“, eine Regel, die die Strafe immer zählt, an derselben Stelle. Ohne Lohn und Kühlstrom im Kostenhinweis scheitert die Kernprobe an „Kostenhinweis nach der Strafe“, ohne Police die Regelprobe an „Kostenhinweis vor der Police“. Ohne Löhne in der Nachtvorschau scheitert sie an „Nachtvorschau mit Lohn“, ohne Lohn im Hofrat an „Hofrat mit Lohn“, mit der Strafe aus der Kasse vor dem Kauf an „Strafe allein ohne Warnung“. Im Client scheitert der Kassenkopf ohne Löhne an „Kassenkopf mit Lohn“, der Kostenhinweis mit der alten Reihe an „Kostenhinweis warnt zuerst vor dem Lohn“ und der Kassenstand ohne Zeile an „Kassenstand nennt den Lohn zuerst“. Mögliche Erlöse einer Teilabholung rechnet keine Warnung ein, Löhne und Strafen späterer Abende zeigt die Kassenprognose.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --steuern
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --regeln
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Börsenmeldungen für Waren in Einzahl und Mehrzahl

`OK BÖRSE` und `OK SPIELLEITUNG` prüfen mehr.

#### Meldungen bogen Verb und Zahlwort nicht nach der Ware

**Befund (BP-066.11, BP-088.03).** Ein Mitschnitt der Hofpost aus einem Dauerlauf über zwei Spieljahre zeigte Sätze wie „Saisonauftakt: erste Wassermelone sind gefragt“ und „Wiesenblumen steht an der Börse bei −4,2 %“. Waren haben nur einen Namen, teils in der Einzahl (Möhre, Wassermelone), teils in der Mehrzahl (Heidelbeeren, Wiesenblumen, Holunderbeeren). Die Vorlagen der Börse („… wird knapp“, „Viel … auf dem Markt“, „erste … sind gefragt“, „… wird reichlich angeboten“) und der Spielleitung („… steht an der Börse“, „… liegt dann auf dem Hof“, „Viel … am Markt“) passten jeweils nur zu einer der beiden Formen.

Jetzt nennen alle Anlässe die Ware ohne Verb oder Zahlwort, das sich nach ihr richten müsste: „Ernteausfälle im Tal: Knappheit bei …“, „Überangebot bei …, Händler halten sich zurück“, „Saisonauftakt: … wieder gefragt“ und „Gute Ernte im Umland: großes Angebot an …“, in der Spielleitung „… an der Börse bei −4,2 %“, „Bis dahin … auf dem Hof“ und „Überangebot bei …“. Gespeicherte Meldungen behalten ihren Wortlaut, das Laden älterer Spielstände bleibt unverändert.

#### Das Zusammenspiel von Kurs und Mengenfaktor war ungeprüft

**Befund (BP-066.11).** Knappheit und Überangebot wirken zweifach: als Marktmeldung über den Kurs und direkt über `Game.SupplyFactor`. Das Register führte als offenen Punkt, dass keine Probe prüft, ob einer der beiden Wege doppelt oder gar nicht zählt.

Jetzt rechnet die Kernprobe an jedem Tag der vier Höfe für jede Ware mit Kurs den Preis nach: Grundpreis mal Nachfrage aus Kurs und Saison mal genau einem Mengenfaktor aus Liefermenge und Knappheit des Tals. Beide Wege kamen vor, an 297 Warentagen das Angebot und an 5792 die Knappheit.

#### So prüfen die Proben Wortlaut und Preis

Die Börsenprobe prüft den Wortlaut aller Anlässe der täglichen Auswahl auf vier Höfen über 120 Tage, dazu den genauen Anlass nach zwanzig verkauften Stück und am ersten Tag einer Jahreszeit. Die Probe der Spielleitung prüft die Anlässe jeder Auswahl über 120 Tage, 58 davon nennen eine Ware, und je einen Termin mit tiefem Kurs, Vorrat und Überangebot. Im Client passen alle Anlässe mit dem längsten Warennamen ohne Kürzung.

Mit den alten Vorlagen scheitert die Börsenprobe an „Anlass passt nicht zu jeder Ware“ mit „Saisonauftakt: erste Wassermelone sind gefragt“, „Ernteausfälle im Tal: Basilikum wird knapp“ und „Gute Ernte im Umland: Brokkoli wird reichlich angeboten“, die Probe der Spielleitung an „Wiesenblumen steht an der Börse bei −4,2 %“, „Ziegenfrischkäse liegt dann auf dem Hof“ und „Viel Ziegenfrischkäse am Markt“. Ohne Knappheit im Mengenfaktor und mit doppelter Knappheit scheitert die Börsenprobe am selben Tag an „Preis aus Kurs, Liefermenge und Knappheit“.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --boerse
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --spielleitung
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit der Tageskarte am Talbach auf dem Fang

`OK UMLAND` und `OK GARTENGERÄTE` prüfen mehr.

#### Die Fische vom Talbach kosteten nichts

**Befund (BP-093.01, BP-071.01).** Am Dorfsee trägt der Fang seine Tageskarte: Die Buchung hält die Gebühr während des Angelns zurück und legt sie auf die neue Charge, verkauft wird sie mit dem Fisch. Die Tageskarte am Talbach dagegen, 4,50 € je Streifzug, lief in der Betriebsrechnung als Aufwand des Tages. Bachforelle und Flussbarsch kamen ohne Kosten ins Lager, ihr Deckungsbeitrag war um die Karte zu hoch, und Forellencreme, saurer Barsch oder Räucherfisch daraus erbten nichts.

Jetzt hält `PostEntry` die Karte während des Streifzugs als Gebühr zurück wie am Dorfsee. Nach dem Gang verteilt sie sich nach Stück auf die Fische, die er bringt. Beißt kein Fisch, bleibt sie Aufwand des Tages. Im Haushaltsbuch steht die Karte wie bisher unter „Tageskarte“, Kasse und Preise bleiben unverändert.

#### Zwei Gründe im Fachmarkt passten nicht zu jedem Werkzeug

**Befund (BP-065.23).** Der Fachmarkt führt ein Werkzeug mit einem Namen in der Mehrzahl: Saatgutsiebe. Der Doppelkauf meldete „Saatgutsiebe ist schon im Einsatz“, die Rückgabe „Saatgutsiebe ist vom Umtausch ausgeschlossen“. Jetzt stehen beide Gründe wie die übrigen am Regal hinter dem Namen: „… · schon im Einsatz.“ und „… · vom Umtausch ausgeschlossen.“

#### So prüfen die Proben Fang und Werkzeug

Die Umlandprobe fängt im Frühling eine Bachforelle und einen Flussbarsch. Beide tragen je 2,25 €, zusammen genau die Karte, und unter den laufenden Kosten des Tages steht keine Tageskarte. Auf einer Kopie im Winter sucht die Probe den ersten Tag, an dem kein Barsch beißt, geht an den Bach und findet die 4,50 € unter den laufenden Kosten des Tages. Die Markthallenprobe kauft die Gießbrause ein zweites Mal und erwartet „Feine Gießbrause · schon im Einsatz.“, die Rückgabeprobe den neuen Grund für ein Werkzeug.

Ohne die zurückgehaltene Karte und ohne ihre Verteilung auf den Fang scheitert die Umlandprobe an „Tageskarte liegt auf dem Fang“ mit „1 × forelle 0,00 €, 1 × barsch 0,00 €“. Mit den alten Gründen scheitert die Markthallenprobe an „Doppelkauf“ und „ohne Beleg keine Rückgabe“.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --umland
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --centre
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Obstblüten, Streuobst und Baumschnitt für jede Obstart

`OK OBSTSCHNITT` ist neu, `OK SPÄTFROST BLÜTEN` und `OK Auszeichnungskatalog` prüfen mehr.

#### Die Spätfrostkette kannte nur Äpfel

**Befund (BP-032.17, BP-034.03).** Blütenfrost trifft jeden Obstbaum, Aprikose, Pfirsich und Granatapfel schon in einer einfachen Frostnacht. Das Glied der Kette hieß trotzdem „Erfrorene Apfelblüten“, erklärte nur Apfelbäume und versprach für einen zweiten Baum „zwei Äpfel mehr je Ansatz“. Der Mehrertrag hängt aber von der Sorte ab, eine bis drei Früchte, und nur ein Pollenspender derselben Frucht bestäubt. Die Zeile schrieb „bis 1 Äpfel weniger“, am Aprikosenbaum „bis 1 Aprikosen weniger“.

Jetzt heißt das Glied „Erfrorene Obstblüten“. Zahl und Fruchtwort passen zusammen, etwa „bis 1 Aprikose weniger je Ansatz“, bei verschiedenen Obstarten steht „Früchte“. Die Erklärung nennt die wärmeliebenden Obstarten aus dem Pflanzenatlas, der Rat den Mehrertrag aus den Sorten. Regeltexte und Kettenübersicht sprechen von Obstblüten und Obst.

#### Auszeichnungen versprachen mehr, als sie verlangten

**Befund (BP-094.01).** Die Wertung Streuobst zählt die Früchte aller Obstbäume, ihre Stufen hießen aber „Erster Apfel“, „100 Äpfel gepflückt“ und „Apfelreich“. „Alles, was das Tal hergibt“ verlangte 22 Erzeugnisse, das Tal kennt inzwischen 78. „Vollständiger Betrieb“ verlangte acht der zwölf Anlagen. Jetzt heißen die Stufen „Erste Baumfrucht“, „Streuobstwiese“ und „Obstreich“ und zählen Früchte, die beiden anderen „Breit aufgestellt“ und „Vielseitiger Betrieb“. Schwellen, Ansehen und erreichte Auszeichnungen bleiben.

#### Schnitt und Pflücken verlangten einen Apfelbaum

**Befund (BP-034.01).** Nach dem Schnitt einer Kirsche meldete das Spiel „Apfelbaum ausgelichtet“. Die Gründe beim Schnitt, Pflücken und Wurzelgießen verlangten einen Apfelbaum, obwohl jeder Obstbaum geht. Jetzt nennt die Meldung den Baum nach seiner Frucht, die Gründe sprechen vom Obstbaum.

#### So prüfen die Proben Blüten, Auszeichnungen und Schnitt

Die Frostprobe liest nach dem Spätfrost am Apfelbaum „1 von 1 Apfelbäumen mit Blütenfrost · bis 1 Apfel weniger je Ansatz“ und nach dem Sommer „bisher 1 Apfel weniger“. Am Aprikosenbaum erwartet sie „bis 1 Aprikose weniger je Ansatz“, die drei wärmeliebenden Obstarten, „Mindestens eine Frucht bleibt.“, einen Mehrertrag von 1 bis 3 Früchten und kein Wort von Äpfeln. Die Chronikprobe sucht jede Stufe, die alle, alles, jede oder das ganze Tal verspricht, und verlangt dort die ganze Menge ihrer Wertung, also alle Erzeugnisse, Flurstücke, Haushalte, Anlagen, Orte, Schauklassen, Anliegen, Fundstücke oder Sammlungen. Streuobst muss in Früchten zählen und darf keine Obstart nennen. Die Landschaftsprobe schneidet eine Hedelfinger Riesenkirsche und liest „Kirschbaum ausgelichtet · die Krone treibt nach.“, beim Pflücken ohne Baum und beim Schnitt am Brunnen die Gründe für jeden Obstbaum.

Mit den alten Texten scheitern die Proben an elf Stellen: „Alles heißt alles“ an der höchsten Stufe der Vielfalt und am vollständigen Betrieb, „Streuobst für alle Obstarten“ an der Einheit und an der ersten Stufe in Äpfeln, „Glied Blütenfrost“ an „bis 1 Äpfel“, „Glied Blütenfrost an der Aprikose“ am alten Rat und an der Erklärung ohne wärmeliebende Obstarten, „Blütenfrost nach dem Ansatz“ an „bisher 1 Äpfel“, „Gründe für jeden Obstbaum“ an beiden alten Gründen und „Schnitt am Kirschbaum“ an der alten Meldung.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --frost
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --chronicle
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --habitat
```

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 26 mit Urteilen der Jury, Nachrichten aus dem Dorf, Kapitelfolge der Talgeschichte und Tierrassen

[Spielcode a80a081b96e3](https://github.com/themakina/Bloom-Prosper/commit/a80a081b96e38a423348cf717d64ed203b2674f0d649fe36129acf985367e443) · [Prüfstand a84152c66d81](https://github.com/themakina/Bloom-Prosper/commit/a84152c66d816ca5b45ed49d461be20bade22b2fc391a72864685a8a39408c35) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung26-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung26-Linux.txt 'Sammellandung 26 mit Urteilen der Jury, Café-Anlässen ohne Terrasse, Nachrichten aus dem Dorf, Kapitelfolge der Talgeschichte nach dem Hof, Hühner-, Schaf- und Ziegenrassen und der Figur hinter dem kleinen Beet, unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Urteile der Jury, die Café-Anlässe ohne fertige Terrasse und die Nachrichten aus dem Dorf und zur Wetterlage aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254), die Kapitelfolge der Talgeschichte aus [#272](https://github.com/themakina/Bloom-Prosper/pull/272), die Hühner-, Schaf- und Ziegenrassen aus [#281](https://github.com/themakina/Bloom-Prosper/pull/281) und die Figur hinter dem kleinen Beet aus [#290](https://github.com/themakina/Bloom-Prosper/pull/290), die mit [PR 293](https://github.com/themakina/Bloom-Prosper/pull/293) nach `main` kommen. Der Nachtrag im Inhaltsbestand aus [#289](https://github.com/themakina/Bloom-Prosper/pull/289) kommt ohne eigenen Lauf mit. Die Proben stehen unter [Urteile der Jury bei der Dorfschau](#urteile-der-jury-bei-der-dorfschau), [Café-Anlässe ohne fertige Terrasse](#café-anlässe-ohne-fertige-terrasse), [Nachrichten aus dem Dorf im Talboten](#nachrichten-aus-dem-dorf-im-talboten), [Nachrichten zur Wetterlage im Talboten](#nachrichten-zur-wetterlage-im-talboten), [Kapitelfolge der Talgeschichte nach dem Hof](#kapitelfolge-der-talgeschichte-nach-dem-hof), [Tierrassen im Stall](#tierrassen-im-stall) und [Figur tritt hinter das kleine Beet](#figur-tritt-hinter-das-kleine-beet). Die Einzelläufe `Bedienung-Figur-Beet-Linux.txt`, `Cafeanlaesse-Linux.txt`, `Dorfnachrichten-Linux.txt`, `Jury-Linux.txt`, `Kapitelfolge-Linux.txt`, `Tierrassen-Linux.txt`, `Tierrassen2-Linux.txt` und `Wetterlage-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Die Urteile der Jury, die Sätze des Cafés und die Nachrichten aus dem Dorf und zur Wetterlage aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254) entstanden nach den Anlässen der Anfragen auf dem Zweig des Pakets, der `main` zuletzt mit der Sammellandung 17 aufgenommen hat. Die Kapitelfolge aus [#272](https://github.com/themakina/Bloom-Prosper/pull/272) und die Tierrassen aus [#281](https://github.com/themakina/Bloom-Prosper/pull/281) entstanden auf dem Stand der Sammellandung 22, die Figur am Beet aus [#290](https://github.com/themakina/Bloom-Prosper/pull/290) auf dem Stand der Sammellandung 23. Im Sammellauf stehen alle auf dem Stand der [Sammellandung 25 mit Erinnerungen im Tal, Kurzhilfe im Fenster, eigenem Haus und Hoftor der Nachbarhöfe](#sammellandung-25-mit-erinnerungen-im-tal-kurzhilfe-im-fenster-eigenem-haus-und-hoftor-der-nachbarhöfe).

Die Kapitelfolge entstand vor dem fünften Jahr der Talgeschichte. Im Sammellauf rücken weiterhin nur die Kapitel 2 bis 11 vor, die Kapitel ab dem vierten Jahr folgen dem Katalog. `OK TALGESCHICHTE FOLGE IM FENSTER` nennt auf der Hofpostkarte jetzt „Kapitel 4 von 20“, `OK TALGESCHICHTE FÜNFTES JAHR` und `OK FÜNFTES JAHR IM FENSTER` sind im selben Lauf grün. Die Belege des fünften Jahres stehen deshalb wie Katalog, viertes Jahr und Meisterbrief auf diesem Lauf.

`OK JURYURTEILE`, `OK DORFNACHRICHTEN`, `OK DORFNACHRICHTEN ZUR WETTERLAGE` und `OK ANLÄSSE DER ANFRAGEN` sind im selben Kernlauf grün wie `OK DORFLEBEN` mit den Festformen und `OK GEDÄCHTNIS`, `OK URTEILE DER JURY 3D` und beide Proben im Talboten im selben Client. `OK DAUERLAUF` zählt dieselben Zufallsgriffe, Ernten, Verkäufe, Ansätze in der Küche, Streifzüge, Geschenke und Dorfanfragen wie im Lauf der Sammellandung 25, weiterhin ohne Befund P0 bis P2.

Die Pakete ändern weder Licht noch Dächer oder Wasser, der Lauf hat deshalb keine Grafikprobe. Goldlicht, Dachhaut, Abendsonne und Pfützenhimmel bleiben auf dem Lauf der [Sammellandung 25 mit Erinnerungen im Tal, Kurzhilfe im Fenster, eigenem Haus und Hoftor der Nachbarhöfe](#sammellandung-25-mit-erinnerungen-im-tal-kurzhilfe-im-fenster-eigenem-haus-und-hoftor-der-nachbarhöfe). Den Platz der Figur am Beet misst `OK ERSTES BEET NAH` im Clientlauf.

Kern-, Client- und Hilfelauf haben 1427 OK-Zeilen, 20 mehr als die [Sammellandung 25 mit Erinnerungen im Tal, Kurzhilfe im Fenster, eigenem Haus und Hoftor der Nachbarhöfe](#sammellandung-25-mit-erinnerungen-im-tal-kurzhilfe-im-fenster-eigenem-haus-und-hoftor-der-nachbarhöfe) mit 1407 ohne ihre Grafikprobe. Neu sind `OK JURYURTEILE`, `OK URTEILE DER JURY 3D`, `OK DORFNACHRICHTEN`, `OK DORFNACHRICHTEN IM TALBOTEN`, `OK DORFNACHRICHTEN ZUR WETTERLAGE`, `OK DORFNACHRICHTEN ZUR WETTERLAGE IM TALBOTEN`, `OK TALGESCHICHTE FOLGE`, `OK TALGESCHICHTE FOLGE IM FENSTER`, `OK RASSEN`, `OK TESTNACHWEIS RASSEN`, `OK HÜHNERRASSEN IM PREISSCHUTZ` und `OK RASSEN IM SPIEL`, dazu acht Teilergebnisse `OK Rassen`. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 1169 statt 1163 Karten im Katalog, 689 statt 680 spielbare Karten im Ressourcenregister, 47 statt 38 vollständig integrierte Karten, 47 statt 38 Karten in `OK RESSOURCENWEGE`, 537 statt 522 Vorschauen ohne Wirkung im Preisschutz, 128 statt 113 Entscheidungen auf geladenen Kopien und 148 statt 129 Kauf- und Rückkaufwege.

### Urteile der Jury bei der Dorfschau

Neu sind `OK JURYURTEILE` und `OK URTEILE DER JURY 3D`.

- **Tabelle und Wahl.** `OK JURYURTEILE` liest 262 Sätze, 207 Befunde und 55 Urteile. Für jede der 124 Waren der sieben Schauklassen rechnet die Probe jede erreichbare Wertung durch: Güte B bis Premium, Frische von 1 bis 100 %, Saison, wenn die Ware eine hat, und benannte Sorte. Je Ware und Wertung stehen mindestens drei Befunde, davon einer zu Ware oder Klasse, und drei Urteile zur Wahl, jede Zeile kommt vor. Ein Satz mit Medaille und Hebel hält sein Versprechen: Wäre nur dieser Teil besser, gäbe es die nächste Medaille. Die Wahl trifft jeden Satz genau so oft wie sein Gewicht.
- **Erste Wertung.** Dieselbe Probe reicht frische Radieschen in Premium ein und liest das Urteil. Der Spielstand bleibt bytegleich, nach dem Laden steht derselbe Absatz. Über 400 Schautage erscheint jeder passende Befund und jedes passende Urteil.
- **Bedienung.** `OK URTEILE DER JURY 3D` reicht am ersten Schautag in allen sieben Klassen über die Seite ein und findet unter jeder Wertung den Absatz des Kerns. Blättern bucht nichts, nach dem Laden steht derselbe Absatz, und jeder mögliche Absatz passt in drei Zeilen. Die Schauproben mit Gasthausbrief bleiben grün, der Brief steht jetzt unter dem Urteil.

Windows und die persönliche Abnahme stehen aus.

### Café-Anlässe ohne fertige Terrasse

Neue Prüfzeilen gibt es nicht.

- **Sätze des Cafés.** Acht Anlässe des Wiesencafés im zweiten Jahr sprachen von der neuen Terrasse. Seit die Terrasse am Café als Dorfprojekt geplant ist ([PR 266](https://github.com/themakina/Bloom-Prosper/pull/266)), erzählen sie von Ausflüglern am Wochenende, etwa „Ausflügler bestellen im Café gern einen Obstteller.“ Waren, Jahreszeiten, Jahre und Gewichte bleiben gleich.
- **Proben.** `OK ANLÄSSE DER ANFRAGEN` findet weiterhin 167 erreichbare Anlässe mit mindestens drei Sätzen je Ware und Jahreszeit, `OK ANLÄSSE IM DORFHANDEL` alle 167 in einer Zeile der Karte.

Windows und die persönliche Abnahme stehen aus.

### Nachrichten aus dem Dorf im Talboten

Neu sind `OK DORFNACHRICHTEN` und `OK DORFNACHRICHTEN IM TALBOTEN`. Die Zahlen unten gelten für die 158 Sätze dieses Pakets, mit den Nachrichten zur Wetterlage zählen beide Proben 214.

- **Tabelle und Folge.** `OK DORFNACHRICHTEN` liest 158 Sätze an acht Orten. Jede Jahreszeit hat in jedem Jahr mindestens 31 Sätze ohne Wetter, jedes Jahr bringt eigene dazu, und jeder Satz erscheint auf 24 Höfen in den ersten drei Jahren. Kein Satz nennt Dorfleute, Termine des Dorfkalenders, Dorfschau, Dorfprojekte oder Zahlen. Innerhalb einer Jahreszeit wiederholt sich kein Satz ohne Wetter, Sätze des laufenden Jahres kommen früher. Bei Regen, Nebel und Schnee steht an 40 bis 60 % der Tage ein Satz zum Wetter, bei Sonne und Wolken nie.
- **Talbote.** Dieselbe Probe spielt einen neuen Hof 80 Morgen lang. Die Nachricht steht genau dann unter Wetterlage, Jahreszeit und Termin, wenn eine Zeile frei ist, und keine Meldung zu Preis, Hofküche, Ernte oder Wetter fehlt. Sie stand an 32 von 80 Morgen. Lesen verbraucht keinen Zufallszug und ändert den Spielstand nicht, nach dem Laden stehen dieselbe Nachricht und dieselbe Ausgabe. Ein Hof ohne Dorfplatz bekommt keine Nachricht.
- **Bedienung.** `OK DORFNACHRICHTEN IM TALBOTEN` öffnet den Talboten an einem Morgen mit Nachricht. Sie steht in zwei Zeilen ohne Überlagerung, die Anzeige bucht nichts, nach dem Laden steht dieselbe Nachricht, und jeder der 158 Sätze passt mit Ort in zwei Zeilen der Spalte.

Windows und die persönliche Abnahme stehen aus.

### Nachrichten zur Wetterlage im Talboten

Neu sind `OK DORFNACHRICHTEN ZUR WETTERLAGE` und `OK DORFNACHRICHTEN ZUR WETTERLAGE IM TALBOTEN`. `OK DORFNACHRICHTEN` und `OK DORFNACHRICHTEN IM TALBOTEN` zählen jetzt 214 Sätze.

- **Sätze und Auswahl.** `OK DORFNACHRICHTEN ZUR WETTERLAGE` liest 56 Sätze zu sechs Wetterlagen: Gewitterguss, Gewitter angesagt, Frost in der Nacht, Dauerregen, Hitzewelle und Trockenperiode. Jede Lage hat in jeder Jahreszeit, in der sie vorkommt, mindestens fünf Sätze, Frost nur im Frühling, Hitze und Gewitter nicht im Winter. An 67 % der Tage einer Lage steht ein Satz dazu, zwei Tage nacheinander nie derselbe. An den übrigen Tagen und ohne Lage bleibt die Nachricht wie bisher.
- **Talbote.** Ein neuer Hof erlebt in 80 Morgen 30 mit Lage, an 7 davon steht ein Satz zur Lage im Talboten, nie einer zu einer anderen Lage. Die Probe setzt an jedem Morgen zusätzlich Preis, Hofküche, Ernte und Wetter als Meldungen des Kerns. An 31 Morgen nimmt die Nachricht den Platz der Erntezeile ein, Preis, Hofküche und Wetter weichen nie. Nach einer echten Ernte erkennt sie die Erntezeile des Kerns, bei einem Stück jetzt „Auf dem Hof wurde gestern 1 Produkt eingesammelt.“
- **Bedienung.** `OK DORFNACHRICHTEN ZUR WETTERLAGE IM TALBOTEN` öffnet den Talboten an einem Morgen mit Frost in der Nacht. „Talbach · Am Bach wird es nach Sonnenuntergang empfindlich kalt.“ steht in zwei Zeilen, mit Preis, Hofküche, Ernte und Wetter bleiben vier Meldungen ohne Erntezeile und ohne Überlagerung, der Spielstand bleibt unverändert.

Windows und die persönliche Abnahme stehen aus.

### Kapitelfolge der Talgeschichte nach dem Hof

Neu sind `OK TALGESCHICHTE FOLGE` im Kern und `OK TALGESCHICHTE FOLGE IM FENSTER` im Spiel.

- **Folge im Kern.** `OK TALGESCHICHTE FOLGE` prüft zehn bewegliche Kapitel in festen Fenstern: 1610 verschiedene Folgen aus 1024 Signalmengen und 3000 wechselnden, jede vollständig. Auf einem Hof mit Hühnerstall rückt Kapitel 6 an Stelle 4 und bringt die eigene Fassung, die erste Dorfschau holt Kapitel 3 an Stelle 2, Medaille und stilles Fest stehen im nächsten Brief hinter der Anrede. Speichern und Laden ändern kein Byte, 15 veränderte Spielstände weist das Laden ab. `OK TALGESCHICHTE IM SPIEL` zählt auf zwei gespielten Höfen in 112 Tagen 9 statt 8 begonnene Kapitel und 20 statt 18 erfüllte Anliegen.
- **Bedienung.** `OK TALGESCHICHTE FOLGE IM FENSTER` setzt 1120 Briefe mit Fassung und Bezug in höchstens sieben Zeilen. Nach dem Hühnerstall zeigt die Übersicht Kapitel 6 an Stelle 4, die Hofpostkarte nennt „Kapitel 4 von 20“, Brief, Dank und Übersicht führen zu Stelle 4, und Blättern geht nach Stellen. Alle 137 Bedienflächen bleiben ohne Überlagerung, Ansehen ändert den Spielstand nicht.

Windows und die persönliche Abnahme stehen aus.

### Tierrassen im Stall

Neu sind `OK RASSEN` mit acht Teilergebnissen `OK Rassen`, `OK TESTNACHWEIS RASSEN`, `OK HÜHNERRASSEN IM PREISSCHUTZ` und `OK RASSEN IM SPIEL`. Das Ressourcenregister zählt 47 statt 38 vollständig integrierte Karten, `OK RESSOURCENWEGE` besucht deshalb 47 Karten.

#### Hühner-, Schaf- und Ziegenrassen

Neu in BP-051.03: Neun der zehn Rassen aus dem Hofatlas sind spielbar. Vorwerkhuhn, Sundheimer, Bielefelder Kennhuhn und Westfälischer Totleger leben im Hühnerstall neben dem Haushuhn. Merinolandschaf, Rhönschaf und Graue Gehörnte Heidschnucke stehen im Offenstall neben dem Hausschaf, Thüringer Waldziege und Bunte Deutsche Edelziege neben der Hausziege. Ihre Werte kommen aus dem Profil `breed` in [rasse.json](../../native/TalCore/Inhalte/rasse.json), je Rasse mit einer Quelle in [Quellen.json](../../native/TalCore/Inhalte/Quellen.json).

- **Kern.** Die [Kernprobe](../../native/TalTests/BreedTests.cs) (`Tal.Tests --rassen`) liest die neun Profile, kauft Henne und Hahn jeder Hühnerrasse zum Preis der Rasse und bucht den Tierkauf. 1250 g Futter ergeben zwei Portionen zu 750 g. Zehn Nächte ohne Pflege zeigen den Legetakt jeder Rasse mit 8, 5, 6, 7 und 7 Eiern für Haushuhn, Vorwerkhuhn, Sundheimer, Kennhuhn und Totleger. Sundheimer und Kennhuhn bleiben ruhig bis 85 und 86 %. Eine Mangelnacht kostet das Haushuhn 12 Punkte, das Vorwerkhuhn 6, das Kennhuhn 10, den Totleger 7 und einen gemischten Stall 12. Regen und Schnee kosten den Sundheimer 4 Punkte, Nebel nicht. Küken schlüpfen reinrassig nur aus Henne und Hahn derselben Rasse, auch aus dem Brutnest, und behalten ihre Rasse nach dem Laden. Im Offenstall brauchen Merinolandschaf, Rhönschaf, Heidschnucke und Hausschaf zusammen 7,5 kg Futter und 16 l Wasser, ihre Wolle einer Nacht wiegt 68, 52, 32 und 60 g, die Schur im Frühling bringt 6 Portionen, im Winter behalten alle ihr Vlies. Ein Mangeltag kostet die drei Schafrassen 9, 7 und 6 Punkte, Regen die Heidschnucke 2. Die Waldziege gibt im Winter drei Viertel ihrer Milch, die Edelziege bis 2,5 l und im Winter die Hälfte. Vier Tiere jeder Rasse trinken an heißen Tagen höchstens die 24 l der Tränke. Höfe ohne Rassen speichern ohne neue Felder, 16 verfälschte Rassen, Legetakte, Bruten, Küken und Weidetiere lehnt der Kern ab.
- **Preisschutz.** `OK HÜHNERRASSEN IM PREISSCHUTZ` macht 10 Tierkäufe auf zwei geladenen Kopien mit gleichem Ergebnis, je Kauf genau ein Tier der Rasse zu ihrem Preis, und lehnt vier fremde Schlüssel ab. `OK WEIDETIERE IM PREISSCHUTZ` kauft jede Art und Rasse des Offenstalls über denselben Tierkauf.
- **Bedienung.** `OK RASSEN IM SPIEL` öffnet den Hühnerstall über die Gebäudekarte und die Seite **Rassen** mit fünf Zeilen, zeigt jeden Steckbrief über den Kaufknöpfen, kauft Vorwerkhenne, Vorwerkhahn und Sundheimer Henne, sperrt den zweiten Hahn mit „Hier lebt bereits ein Hahn.“ und findet die Rassen nach dem Laden auf der Seite **Hühner**. Im Offenstall wechselt die Probe zwischen den Reitern **Schafe** mit vier und **Ziegen** mit drei Zeilen, zeigt nur die Tiere des gewählten Reiters, jeden Steckbrief und kauft die Waldziege. Aus dem **Hofatlas** führt **Rasse im Stall ansehen** ohne Buchung zur Waldziege auf der Seite **Rassen**. Die Bedienregeln melden keinen Befund.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ob sich die Rassen beim Spielen unterscheiden lassen, bleibt persönlich zu prüfen.

### Figur tritt hinter das kleine Beet

Paket 19 der Bedienung.

- **Figur am kleinen Beet (BP-136.07).** Bisher blieb die Figur nach dem Umgraben auf der Zelle des ersten Beets stehen und verdeckte einen Teil davon, gerade wenn dort die Aussaat folgte. Jetzt tritt eine Figur ohne Auftrag an einem Beet bis 1,5 m² hinter das Beet, von der Kamera aus gesehen, und schaut auf seine Mitte. Gerät der Platz nach einer Drehung der Kamera vor das Beet, geht sie am Rand nach hinten. Mit dem nächsten Auftrag tritt sie zurück.
- **Was bleibt.** Der Kern behält die Zelle der Figur. Spielstand, Wege, Arbeitszeiten und Buchungen bleiben gleich. In der Ego-Ansicht bleibt die Hofperson an ihrer Zelle. Größere Beete und Figuren mit Auftrag bleiben unverändert.
- **Client.** `OK ERSTES BEET NAH` (`--tal-check --tal-einstieg`) misst im Lernweg nach dem Umgraben, dass die Figur 0,35 m außerhalb der Erde hinter dem Beet steht.
- **Gegenprobe.** Bleibt die Figur an ihrer Zelle, scheitert die Probe an „Figur verdeckt das erste Beet“.
- **Sichtprüfung.** Unter Linux mit Software-Darstellung steht die Figur nach dem Umgraben hinter dem runden Beet. Nach einer halben Drehung der Kamera geht sie am Rand auf die neue Rückseite.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 25 mit Erinnerungen im Tal, Kurzhilfe im Fenster, eigenem Haus und Hoftor der Nachbarhöfe

[Spielcode b9ebca15fb47](https://github.com/themakina/Bloom-Prosper/commit/b9ebca15fb4783e42c3a1d4b02b0da107cb42a74cd107a920a3dfab5dfb3bc07) · [Prüfstand 364db268c6f1](https://github.com/themakina/Bloom-Prosper/commit/364db268c6f1adcc35635aae0a1382d140d947b58a98ed143270aea3dc0132ac) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung25-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung25-Linux.txt 'Sammellandung 25 mit Erinnerungen der Menschen im Tal, Kurzhilfe, Tasten und Rücksprung der Hilfe, Lernweg nach Stopp, Rücknahme mit dem Gamepad, eigenem Haus und Nachbarhöfen als Betrieben mit Hoftor, Grafikprobe als Zusatzlauf, unter Linux. Windows und persönliche Abnahme offen.' --tal-grafik
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Erinnerungen der Menschen im Tal aus [#278](https://github.com/themakina/Bloom-Prosper/pull/278), Paket 18 der Bedienung mit den Paketen 13 bis 17 aus [#286](https://github.com/themakina/Bloom-Prosper/pull/286), das Eigenheim aus [#270](https://github.com/themakina/Bloom-Prosper/pull/270) und die Nachbarhöfe als Betriebe mit Hoftor aus [#279](https://github.com/themakina/Bloom-Prosper/pull/279), die mit [PR 291](https://github.com/themakina/Bloom-Prosper/pull/291) nach `main` kommen. Die Proben stehen unter [Erinnerungen der Menschen im Tal](#erinnerungen-der-menschen-im-tal), [Kurzhilfe in sechs weiteren Fenstern](#kurzhilfe-in-sechs-weiteren-fenstern) und den Abschnitten der Bedienung danach, [Eigenes Haus mit Räumen, Türen, Fenstern und Belägen](#eigenes-haus-mit-räumen-türen-fenstern-und-belägen), [Nachbarhöfe als Betriebe](#nachbarhöfe-als-betriebe) und [Hoftor der Nachbarhöfe](#hoftor-der-nachbarhöfe). Die Einzelläufe `Bedienung-Gamepad-Zurueck-Linux.txt`, `Bedienung-Hilfe-Ruecksprung-Linux.txt`, `Bedienung-Kurzhilfe-Fenster-Linux.txt`, `Bedienung-Kurzhilfe-Rest-Linux.txt`, `Bedienung-Lernweg-Stopp-Linux.txt`, `Bedienung-Pakete13bis16-S21-Linux.txt`, `Bedienung-Tasten-Hilfe-Linux.txt`, `Gedaechtnis-Linux.txt`, `Hausbau-S22-Linux.txt`, `Hoftor-Linux.txt` und `Nachbarbetriebe-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Die Erinnerungen aus [#278](https://github.com/themakina/Bloom-Prosper/pull/278), das Eigenheim aus [#270](https://github.com/themakina/Bloom-Prosper/pull/270) und die Nachbarhöfe aus [#279](https://github.com/themakina/Bloom-Prosper/pull/279) entstanden auf dem Stand der Sammellandung 22. Im Sammellauf stehen sie auf dem Stand der [Sammellandung 24 mit Geschichten der Dorfbewohner, neuen Bewerbungen und spiegelnden Pfützen](#sammellandung-24-mit-geschichten-der-dorfbewohner-neuen-bewerbungen-und-spiegelnden-pfützen). Haushalte, Betriebe und Angestellte merken sich dort, was der Hof tut, neben den Geschichten der Dorfbewohner und den neuen Bewerbungen. `OK GEDÄCHTNIS`, `OK DORFGESCHICHTEN` und `OK PERSONAL NEUE BEWERBUNGEN` sind im selben Kernlauf grün, `OK ERINNERUNGEN FENSTER` im selben Client.

Paket 18 der Bedienung aus [#286](https://github.com/themakina/Bloom-Prosper/pull/286) enthält die Pakete 13 bis 17 aus [#280](https://github.com/themakina/Bloom-Prosper/pull/280) und [#283](https://github.com/themakina/Bloom-Prosper/pull/283). Im Wegweiser stehen die Fundstellen der Landkarte aus der Sammellandung 23 neben den Tastenzeichen der Ego-Ansicht aus Paket 16, mit dem Hausbau zählt er 92 Anleitungen. `OK HILFEZIELE` springt in 184 Einstiege mit 270 gesperrten Schaltflächen, ohne Regelbefund, und lässt 42 Fenster nach F1, Querverweis, „Voriges Thema“ und Esc unverändert. Die Hofsuche kennt Fundstücke und Hausbau, die Clientprobe prüft nach der Landkarte die Fundstellen und danach den Hausbau.

Die Nachbarhöfe wirtschaften als Betriebe, `OK BETRIEBSBUCH` zählt in zwei Welten über je 168 Tage 415 Stück, die sie am Hoftor an Haushalte im Dorf verkaufen. `OK HOFTOR`, `OK BETRIEBSBUCH` und `OK GEDÄCHTNIS` sind im selben Kernlauf grün, `OK NACHBARHÖFE FENSTER` im selben Client. Weil Haushalte am Hoftor einkaufen, verläuft `OK DAUERLAUF` anders als im Lauf der Sammellandung 24: 82 statt 84 Ernten, 238 statt 237 verkaufte Stück und 1 statt 2 Ansätze in der Küche, weiterhin ohne Befund P0 bis P2.

Das Eigenheim baut eigene Wände, Dächer und Beläge in die Welt. Der Sammellauf hängt deshalb wie dessen Einzellauf die Grafikprobe als Zusatzlauf an. Sie meldet 20 eigene Prüfzeilen, so viele wie die [Sammellandung 24 mit Geschichten der Dorfbewohner, neuen Bewerbungen und spiegelnden Pfützen](#sammellandung-24-mit-geschichten-der-dorfbewohner-neuen-bewerbungen-und-spiegelnden-pfützen) mit 20, und wiederholt 78 Zeilen des Clientlaufs. Goldlicht, Dachhaut, Abendsonne und Pfützenhimmel sind damit auch auf diesem Stand grün.

Kern-, Client- und Hilfelauf haben 1407 OK-Zeilen, sieben mehr als die [Sammellandung 24 mit Geschichten der Dorfbewohner, neuen Bewerbungen und spiegelnden Pfützen](#sammellandung-24-mit-geschichten-der-dorfbewohner-neuen-bewerbungen-und-spiegelnden-pfützen) mit 1400, dazu kommen die 20 eigenen Zeilen der Grafikprobe. Neu sind `OK GEDÄCHTNIS`, `OK ERINNERUNGEN FENSTER`, `OK HAUSBAU`, `OK EIGENHEIM IM PREISSCHUTZ`, `OK HAUSBAU IM SPIEL`, `OK BETRIEBSBUCH` und `OK HOFTOR`. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 92 statt 91 Anleitungen im Wegweiser, 522 statt 489 Vorschauen ohne Wirkung im Preisschutz, 113 statt 104 Entscheidungen auf geladenen Kopien, 129 statt 126 Kauf- und Rückkaufwege und 184 statt 182 Einstiege mit 270 statt 262 gesperrten Schaltflächen in `OK HILFEZIELE`.

### Erinnerungen der Menschen im Tal

Neu sind `OK GEDÄCHTNIS` im Kern und `OK ERINNERUNGEN FENSTER` im Spiel, `OK PREISSCHUTZ` prüft den neuen Schritt „Gedächtnis“ mit.

#### Erinnerungen mit Gewicht und Verfall

Neu in BP-083.05: Auf einem neuen Hof mit Dorfleben merken sich die vier Haushalte, die vier Vertragsbetriebe und jede angestellte Person, was der Hof getan hat. Eine Erinnerung wirkt ab dem nächsten Morgen und verliert je Halbwertszeit die Hälfte. Die Spieltipps erklären [Anlässe, Wirkung und Bedienung](SPIELTIPPS.md#was-merken-sich-haushalte-betriebe-und-angestellte).

- **Kern.** Die [Kernprobe](../../native/TalTests/MemoryTests.cs) (`--gedaechtnis`) liest 18 Arten in drei Kreisen. Höfe ohne Dorfleben merken sich nichts und speichern denselben Stand, elf Gegenproben weisen fehlerhafte Erinnerungen beim Laden zurück. Nach zwei Beschwerden ist das Café enttäuscht und bietet für Tomaten 14,83 € statt 15,61 €, am Tag kommen höchstens sechs neue Erinnerungen dazu. Dasselbe Kürbisgebot liegt nach einem frischen Vorfall bei 92,61 €, nach einem alten bei 94,00 € und ohne Vorfall bei 94,70 €. Am Hofstand entstehen Premiumgüte, fairer Preis, Absage und am letzten Frischetag gekauftes, verdorbenes Basilikum aus echten Verkäufen. Dieselbe Lieferbeschwerde steht im Kontext von `relations.talk` und senkt das Gebot von `market.counter` bis zur nächsten Übergabe, nach dem Laden gleich. Zwei Aussprachen heben die Haltung von −11 auf −2. Gelöscht wird nur der gewählte Haushalt oder Betrieb, auch für den nächsten Modellkontext. Die Mühle schließt nach Ausfällen bei drei Waren bis Tag 34 keinen neuen Vertrag, der Gasthof ist nach erfüllter Lieferung zufrieden. Tomke lehnt nach drei Diensten mit je zwei Überstunden ab, ist nach Ruhetagen wieder bereit und nach ausgebliebenem Lohn verstimmt. Über zehn Spieljahre mit täglich sechs Anlässen je Person bleiben höchstens 18 Einträge und 1085 Byte je Person und 6428 Byte im Abschnitt, getrennt von der Hofchronik mit 1320 Byte.
- **Preisschutz.** `OK PREISSCHUTZ` prüft zusätzlich einen Hof mit Erinnerungen in allen drei Kreisen: Ansichten und Vorschauen ändern nichts, Gebote und Entscheidungen sind auf zwei geladenen Kopien gleich.
- **Spiel.** Die [Clientprobe](../../native/Tal/MemoryChecks.cs) (`--tal-check --tal-gedaechtnis`) meldet nach der Nacht einen verärgerten Haushalt und einen Betrieb ohne neuen Vertrag unter **Handel und Fristen**. Von der Karte und aus den Nachrichten mit **Zur Hofchronik** öffnet sie die acht Karten unter **Erinnerungen im Tal**, 1287 Zeilen für alle Arten und Waren passen in ihre Breite. Sie prüft den Umschalter, die Hofsuche „Gedächtnis“, das Haltungswort bei den Freunden, **Erinnert sich** im Personal und das Löschen eines Haushalts und eines Betriebs unter **Gespräche**. Ein bestehender Hof ohne Dorfleben zeigt nur die Treue. 204 Bedienflächen überlagern sich nicht, das Ansehen ändert den Spielstand nicht.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein Spielabschnitt mit Ärger, Aussprache und Vertragssperre bleibt persönlich zu prüfen.

### Kurzhilfe in sechs weiteren Fenstern

Paket 18 der Bedienung setzt auf [Kurzhilfe im offenen Fenster ohne Weg dorthin](#kurzhilfe-im-offenen-fenster-ohne-weg-dorthin) auf.

- **Sechs weitere Fenster (BP-136.01).** Bisher stand etwa in den offenen Grundstücken „Öffne „Land“ und wähle eine angrenzende Fläche“, ebenso in Kasse, Belegen, Wirkungskette, Saatgutbank und auf der Seite „Boden“ im Wasserbuch. Jetzt steht der Weg in [Wegweiser.psv](../../native/TalCore/Wegweiser.psv) als eigener Satz in eckigen Klammern, im offenen Fenster nennt die Kurzhilfe den Schritt dort, etwa „Wähle eine angrenzende Fläche“. `HereStep` in [GuideSheet.cs](../../native/Tal/GuideSheet.cs) zählt das Wasserbuch als offenes Fenster, **Möglichkeiten am Hof** nennen weiter den Weg.
- **Haushalte und Bedienoptionen.** Sie sind auch aus der Hauskarte und dem Spielmenü erreichbar und nennen darum den Schritt mit Ort: „Prüfe unter „Haushalte“ die passende Ware“ und „Passe in den Bedienoptionen Darstellung, Fenster und Tasten an“.
- **Kern.** `OK WEGWEISER` (`--centre`) prüft fünfzehn Themen mit Weg und den Weg zur Seite „Boden“.
- **Client.** `OK HILFEZIELE` (`--tal-check --tal-hilfeziele`) springt aus der Hilfe in alle fünfzehn Fenster und prüft dort die Kurzhilfe.
- **Gegenprobe.** Zählt das Wasserbuch nicht als offenes Fenster, scheitert die Probe an „Hinweis nennt im offenen Fenster den Weg dorthin · soil · Öffne „Boden““.

Windows und die persönliche Abnahme stehen aus.

### Kurzhilfe im offenen Fenster ohne Weg dorthin

Paket 17 der Bedienung setzt auf [Bedienung Pakete 13 bis 16 auf dem Stand nach Sammlung 21](#bedienung-pakete-13-bis-16-auf-dem-stand-nach-sammlung-21) auf.

- **Kurzhilfe im offenen Fenster (BP-136.01).** Bisher stand in der offenen Hofchronik unter dem Fenster und im Hinweisband „Öffne das Hofbuch und wähle „Hofchronik““, ebenso der Weg in Hofchronik, Betrieb, Beete, Vegetation, Grafik, Nachtvorschau, Spielstände, Gelände und Morgenrunde, sobald das Fenster offen war. Jetzt steht dieser Weg in [Wegweiser.psv](../../native/TalCore/Wegweiser.psv) als erster Satz in eckigen Klammern. `HereStep` in [GuideSheet.cs](../../native/Tal/GuideSheet.cs) nennt im offenen Fenster den Schritt danach. Unter **Möglichkeiten am Hof** und ohne Fenster bleibt der Weg. Die Warenausgabe nennt „Prüfe in der Warenausgabe Ladegewicht und Volumen“, weil auch der Handel zu ihr führt.
- **Kern.** `OK WEGWEISER` (`--centre`) prüft, dass Weg und Schritte die ganze Anleitung ergeben, keine Klammer im Text steht und neun Themen einen Weg haben.
- **Client.** `OK HILFEZIELE` (`--tal-check --tal-hilfeziele`) springt aus der Hilfe in jedes Fenster eines Themas mit Weg und prüft die Kurzhilfe, auf zwei Höfen. Unter **Möglichkeiten am Hof** nennt die Kurzhilfe zur Hofchronik den Weg ins Hofbuch.
- **Gegenproben.** Mit dem ganzen ersten Satz scheitert die Probe an „Hinweis nennt im offenen Fenster den Weg dorthin · garden · Öffne Beete“. Ohne die Ausnahme für **Möglichkeiten am Hof** scheitert sie an „Möglichkeiten am Hof nennen den Weg zur Hofchronik“.

Windows und die persönliche Abnahme stehen aus.

### Bedienung Pakete 13 bis 16 auf dem Stand nach Sammlung 21

Die Pakete 13 bis 16 der Bedienung liefen zuerst einzeln nacheinander auf Paket 12: [Gamepad nimmt im Werkzeug zurück](#gamepad-nimmt-im-werkzeug-zurück), [Lernweg nach „Stopp“ zurück zu den Beeten](#lernweg-nach-stopp-zurück-zu-den-beeten), [Sprung aus der Hilfe ins offene Fenster](#sprung-aus-der-hilfe-ins-offene-fenster) und [Hilfe nennt die belegten Tasten](#hilfe-nennt-die-belegten-tasten). Danach liefen alle vier gemeinsam auf dem Stand nach der Sammellandung 21, die Pakete 17 und 18 setzen darauf auf.

- **Zusammenführung.** Einziger Konflikt im Spielcode: Das Fenster **Grundstücke** endet in main nach seinem Inhalt (BP-105.05), Paket 16 nennt in seinem Kopf die belegte Taste (BP-105.07). Beides bleibt.
- **Belege.** Die Arten `Egopad`, `Einstiegkern`, `Einstiegspiel`, `Hilfezielspiel` und `Tastenspiel` stehen auf diesem Lauf.

Windows und die persönliche Abnahme stehen aus.

### Hilfe nennt die belegten Tasten

- **Belegte Tasten in der Hilfe (BP-105.07).** Bisher nannten die Anleitung der Ego-Ansicht, der Eintrag unter **Möglichkeiten am Hof**, die **Spielhilfe** und die Meldung beim Wechsel ohne Mausblick immer W, A, S, D, Q, E, ↑, ↓, Y, F, Tab, H und X, auch wenn Gehen, Ego-Ansicht oder Personal unter F4 auf anderen Tasten lagen. Jetzt stehen in [Wegweiser.psv](../../native/TalCore/Wegweiser.psv) Platzhalter wie `{up}`, `Explanation.Keyed` setzt die belegte Taste ein. Pfeile, Bildtasten, Pos1, Ende und Nummernblock heißen in allen Hinweisen wie in der Übersicht, etwa „Zoom Bild↑ / Bild↓“ im Kamerafenster und im Kostenhinweis der Kamera, wo vorher „Pageup“ stand. Das Kamerafenster der Ego-Ansicht nennt die belegten Tasten zum Gehen.
- **Kern.** `OK WEGWEISER` (`--centre`) prüft, dass kein Platzhalter stehen bleibt, ohne Spieloberfläche die Standardtasten gelten und eine gemeldete Taste in Anleitung und Möglichkeiten erscheint.
- **Client.** `OK TASTENBELEGUNG` (`--tal-check --tal-titel`) vergleicht die Standardtasten des Wegweisers mit der Tastenübersicht, legt im Spiel „Kamera vor“ auf O und die Ego-Ansicht auf P und prüft Anleitung, Möglichkeiten, Spielhilfe und die Meldung beim Wechsel. Die Probe wechselt mit P in die Ego-Ansicht und zurück. Mit dem alten Bedienprofil stehen wieder W, A, S und D da.
- **Gegenprobe.** Ohne `Explanation.Keys` im Client scheitert die Probe an „Hilfe nennt die belegten Tasten“.

Windows und die persönliche Abnahme stehen aus.

### Sprung aus der Hilfe ins offene Fenster

- **Sprung ins offene Ziel (BP-136.03).** Bisher öffnete der Knopf einer Anleitung sein Ziel immer neu, auch wenn es schon offen war. Das Pflanzenbuch sprang zur Erbse, der Hofatlas zum ersten Gerät, die Grundstücke drehten die Kamera nach Norden, das Beetwerkzeug verlor die Malart, die Bauplanung die Drehung, das Zonenfenster die gewählte Zone und der Saatplan die Beetzahl. Jetzt fragt `Launch` in [Journey.cs](../../native/Tal/Journey.cs) zuerst, ob Fenster oder Werkzeug schon offen sind, und schließt dann nur die Hilfe.
- **Client.** `OK HILFEZIELE` (`--tal-check --tal-hilfeziele`) vergleicht alle einfachen Felder von `Main`, `Hud` und `WorldView` vor und nach der Hilfe. In 42 Fenstern mit gedrehter und gezoomter Kamera, im Hofatlas und in der Suche zusätzlich mit Suchbegriff und Gruppe, öffnet die Probe F1, liest einen Querverweis, geht mit **Voriges Thema** zurück und schließt mit Esc. Fenster, Felder und Spielstand bleiben gleich. Danach springt sie aus der Hilfe in sieben schon offene Ziele: Pflanzenbuch, Hofatlas, Grundstücke, Beetwerkzeug mit Kontur, Schuppenentwurf mit Drehung, Zonen mit der zweiten Zone und Saatplan für zwei Beete.
- **Gegenprobe.** Ohne die Abfragen in `Launch` meldet die Probe alle sieben Rücksprünge: Pflanzenbuch FL-001 → FL-047, Hofatlas `dienst.liefer` → `motor.a24`, Grundstücke Kameradrehung 0,37 → 0, Beetwerkzeug Kontur → Malen, Bauplanung Drehung 1 → 0, Zonen zweite → erste Zone, Saatplan 2 → 1 Beet.

Windows und die persönliche Abnahme stehen aus.

### Lernweg nach „Stopp“ zurück zu den Beeten

- **Lernweg nach „Stopp“ (BP-136.09).** Bisher ging ein Lernweg nie zurück. Wer die bestellten Beete mit „Stopp“ abbrach, sah im Band weiter „Säe auf jedem freien Beet aus und gieße die Saat.“, während Zeile und Zeiger schon wieder zu **Beete** führten. Jetzt prüft `Valley.CheckLesson` vor dem Weitergehen die erledigten Beetschritte. Gilt ihr Zustand nicht mehr, steht der Lernweg wieder bei „Lege mit „Beete“ weitere Beete an, bis es drei sind.“. Dasselbe gilt für das erste Beet in **Dein erster Verkauf** und **Vom Beet zur Ernte**. Ein übersprungener Schritt kommt nicht zurück, ein abgeschlossener Lernweg bleibt abgeschlossen, gebucht wird nichts.
- **Kern.** `OK HOFAUFBAU` (`--start`) bestellt nach dem ersten Verkauf die fehlenden Beete, bricht sie mit „Stopp“ ab und prüft Lernweg, Zeile und Kasse, nach Speichern und Laden ebenso. Neu bestellte Beete führen wieder zur Aussaat. Ein übersprungener Beetschritt bleibt übersprungen.
- **Client.** `OK HOFAUFBAU 3D` (`--tal-check --tal-einstieg`) klickt einmal während der Beetarbeit auf „Stopp“. Danach nennt das Band den Beetschritt, der Zeiger führt nicht zu **Saatgut**, und die Probe legt die Beete erneut über die markierten Ziele an.
- **Gegenproben.** Ohne `Recall` am Beetschritt scheitert die Kernprobe an „Abgebrochene Beete führen den Lernweg zurück“ und die Clientprobe an „Nach „Stopp“ nennt der Lernweg wieder die Beete“. Holt der Lernweg auch übersprungene Schritte zurück, lehnt die Prüfung des Lernstands den Spielstand ab.

Windows und die persönliche Abnahme stehen aus.

### Gamepad nimmt im Werkzeug zurück

- **X im Werkzeug (BP-100.08).** Bisher blieb X neben dem Fenster eines Werkzeugs ohne Wirkung, ein falscher Strich ließ sich mit dem Gamepad nur über die Schaltfläche „Rückgängig“ im Fenster oder mit B für den ganzen Entwurf zurücknehmen. Jetzt wirkt X wie Strg + Z. Es nimmt den letzten Strich oder Punkt zurück, ohne weiteren Schritt verwirft es den Entwurf, bei Wegen und Zäunen ohne Entwurf nimmt es die letzte unveränderte Strecke zurück. Ohne Fenster öffnet X weiter die Handgriffe, neben Fenstern ohne Werkzeug bleibt es ohne Wirkung. Der Hinweis im Beetwerkzeug nennt X, die Gamepadseite der Tastenübersicht ebenso.
- **Client.** `OK EGOPAD` (`--tal-check --tal-egopad`) malt einen dritten Strich, X nimmt ihn zurück, Fläche und Rücknahmeschritte stehen wieder wie nach dem zweiten Strich. Das Beetfenster mit dem längeren Hinweis bleibt ohne Befund der Bedienregeln.
- **Gegenproben.** Ohne die neue Zeile in `PadKey` bleibt die Fläche stehen. Ohne Strg wählt X über die Taste Z die Zonen, das Beetfenster schließt sich. Mit einem überlangen Hinweis meldet die Probe „Text in Fläche“ an „Beete anlegen“ und „Lösen“.

Windows und die persönliche Abnahme stehen aus.

### Eigenes Haus mit Räumen, Türen, Fenstern und Belägen

Neu sind `OK HAUSBAU`, `OK EIGENHEIM IM PREISSCHUTZ` und `OK HAUSBAU IM SPIEL`. `OK FENSTERHILFE` und `OK FENSTERHILFE 3D` prüfen mit dem Hausbau fünfzehn Fenster, `OK WEGWEISER` zählt 92 Anleitungen.

Neu in BP-021.25 bis BP-021.27: Neben dem Landhaus entsteht ein Eigenheim nach eigenem Grundriss aus Wandstücken von 1 m mit Türen, Fenstern und Belägen. Bis **Bauen** bleibt alles Entwurf, gebucht wird der Kostenvoranschlag in einem Zug: 12 € je Meter Wand mit Grundputz auf beiden Seiten, 28 € je Tür, 22 € je Fenster, dazu Böden, Wandbeläge und Dach je m².

- **Grundriss.** `OK HAUSBAU` (`--hausbau`) erkennt Räume aus geschlossenen Umrissen, zählt eine gemeinsame Wand einmal, benennt einen Raum ohne Tür, reißt eine Trennwand ohne Kosten ab und misst einen Winkelraum mit 18 m². Offene Umrisse, eine freistehende Wand, 25 m Kantenlänge, 420 m² und getrennte Räume werden abgelehnt, ebenso 9 ungültige Grundrisse im Spielstand.
- **Kosten.** Wohnraum 4 × 3 m und Küche 3 × 3 m mit zwei Türen, einem Fenster, Eichendielen und Ziegeldach kosten 585 €. Der Anbau der Küche kostet 178 €, Küchenwände nur auf der Küchenseite 56,80 €, eine Klinkerfassade 221,40 €, Küchenfliesen 63 €, ein Schieferdach 168 €, dieselbe Auswahl noch einmal 0 €. Der Katalog hat 29 Böden, 49 Wandbeläge und 7 Dachdeckungen in 16 Arten, ein gleichnamiger Farbton bleibt beim Wechsel der Art.
- **Bau auf dem Hof.** Auf Hof 263 bucht der Bau 585 € im Hofausbau und im Anlagenbuch, ein veralteter Voranschlag bucht nichts. Wände und Fenster sperren im Wegnetz Kanten, Türen lassen nur gerade durch, die Figur geht durch Haus- und Innentür in die Küche. Der Umbau der Küchenwände kostet 56,80 €, derselbe Entwurf bucht kein zweites Mal. Nach dem Laden ist der Stand gleich, 6 ungültige Spielstände werden abgelehnt. Vor der Haustür bleibt es frei, und das Haus verstellt keinen fremden Zugang. Der Abbau bringt keinen Erlös.
- **Preisschutz.** `OK EIGENHEIM IM PREISSCHUTZ` (`--preisschutz`) prüft auf 3 Höfen, einer davon am letzten Angebotstag für Bauteile, drei Voranschläge ohne Wirkung und den Bau auf zwei geladenen Kopien. Ein Voranschlag vom Vorabend und einer nach geänderter Kasse werden ohne Buchung abgelehnt, gebucht wird genau der Voranschlag, derselbe Entwurf kein zweites Mal, der Abbau bringt keinen Erlös.
- **Bedienung.** `OK HAUSBAU IM SPIEL` (`--tal-check --tal-hausbau`) öffnet den Hausbau am Landhaus, auch bei 120 % Schrift ohne Überlagerung, zieht Raum, Tür und Fenster mit der Maus, nimmt mit Strg + Z zurück und wiederholt. Fliesen in Taubenblau, Tapete in Salbei über Farbputz und zurück und Klinker gelten für das Ganze, eine falsche Wandseite bleibt ohne Wirkung. Die Vorschau zeigt das Schieferdach, offen und mit tiefen Wänden. Das Haus wird für 616,40 € gebaut und in der Welt getroffen, die Küche über **Umbauen** für 253,00 € angebaut. Der Entwurf bleibt erhalten oder wird verworfen, nach dem Laden, über Hofsuche und F1, mit 258 Bedienflächen ohne Überlagerung.
- **Hilfe.** `OK FENSTERHILFE` prüft das Thema **Hausbau** mit eigenem Ziel unter **Möglichkeiten am Hof**, `OK FENSTERHILFE 3D` öffnet es mit F1 im Hausbau auf zwei Höfen mit zwei Schrift- und Fenstergrößen.
- **Gegenprobe.** Mit einem dritten Verweis „Eigenheim“ im Kopf der Bauplanung neben **Dorfsee** und **Gelände** scheiterte der volle Clientlauf in der Freibauprobe an „Überlagerung · build · Gelände (1426, 161), (127, 38) / Eigenheim (1311, 161), (118, 38)“. Der Einstieg liegt deshalb am Landhaus.

Windows und die persönliche Abnahme stehen aus.

### Nachbarhöfe als Betriebe

Neu in BP-086.03: Die drei Nachbarhöfe am Markt wirtschaften als Betriebe mit Pacht, Erntehilfen, Lagerkosten, Zinsen und Kredit. Sie wachsen und schrumpfen nach vier Wochen, geben mit Nachfolge auf, verlieren bei Knappheit Ernte und reagieren auf deine Verkäufe. Partien bringen je gepachtetem Feld drei bis fünf Stück. Neu ist `OK BETRIEBSBUCH` im Kern, `OK NACHBARHÖFE FENSTER` prüft zusätzlich Reaktion oder Kredit, Betriebszahlen und deinen Marktanteil. Die Proben stehen unter [Nachbarhöfe am Markt](#nachbarhöfe-am-markt).

Windows und die persönliche Abnahme stehen aus.

### Hoftor der Nachbarhöfe

Neu in BP-086.03: Am Erntetag verkauft ein Nachbarhof bis zur Hälfte seiner frischen Ernte an Haushalte im Dorf, die Preis, Lieblingsware oder eine lange Pause bei dir stärker locken als Treue und Vertrauen. Neu ist `OK HOFTOR` im Kern. `OK BETRIEBSBUCH` zählt zusätzlich 415 Stück am Hoftor, nur am Erntetag und höchstens die Hälfte der Ernte.

Diese Stück fehlen am Regionalmarkt. Im Lauf des Pakets zählte `OK NACHBARHÖFE AM MARKT` deshalb 157 Lieferungen mit 527 Stück statt 153 mit 838, in `OK BETRIEBSBUCH` gingen 17 statt 61 Partien über fünf Stück an den Markt. Auch `OK BÖRSE`, `OK HOFPOST MARKT` und `OK DAUERLAUF` verliefen anders, weiterhin ohne Befund P0 bis P2.

`OK NACHBARHÖFE FENSTER` öffnet nach einem Einkauf am Hoftor zusätzlich **Haushalte**, das Haushaltsbuch eines Haushalts mit Wochenvergleich und Tagesliste und die Frage **Kundschaft**. `OK BEGRIFFE` kennt das Hoftor. Die Proben stehen unter [Nachbarhöfe am Markt](#nachbarhöfe-am-markt).

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 24 mit Geschichten der Dorfbewohner, neuen Bewerbungen und spiegelnden Pfützen

[Spielcode cf5080790815](https://github.com/themakina/Bloom-Prosper/commit/cf508079081570463158d4174c521c6381d839ca9c2d958939b32a617c9054b5) · [Prüfstand 669c1d3aaa85](https://github.com/themakina/Bloom-Prosper/commit/669c1d3aaa85cce4755c4b5ee3d42758131dd7099b2f5fa68ffdc9664bb8aec7) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung24-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung24-Linux.txt 'Sammellandung 24 mit Geschichten der Dorfbewohner, neuen Bewerbungen über die Jahre, Pfützen, die den Himmel spiegeln, und langen Titeln im Inspektor in zwei Zeilen, Grafikprobe als Zusatzlauf, unter Linux. Windows und persönliche Abnahme offen.' --tal-grafik
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Geschichten der Dorfbewohner aus [#274](https://github.com/themakina/Bloom-Prosper/pull/274), die neuen Bewerbungen über die Jahre aus [#275](https://github.com/themakina/Bloom-Prosper/pull/275), die Pfützen, die den Himmel spiegeln, aus [#276](https://github.com/themakina/Bloom-Prosper/pull/276) und Paket 10 der Fensteroptik mit langen Titeln im Inspektor in zwei Zeilen aus [#277](https://github.com/themakina/Bloom-Prosper/pull/277), die mit [PR 284](https://github.com/themakina/Bloom-Prosper/pull/284) nach `main` kommen. Die Proben stehen unter [Geschichten der Dorfbewohner](#geschichten-der-dorfbewohner), [Neue Bewerbungen über die Jahre](#neue-bewerbungen-über-die-jahre), [Pfützen spiegeln den Himmel](#pfützen-spiegeln-den-himmel) und [Lange Titel im Inspektor in zwei Zeilen](#lange-titel-im-inspektor-in-zwei-zeilen). Die Einzelläufe `Dorfgeschichten-Sammlung22-Linux.txt`, `Bewerbungen-Linux.txt`, `Pfuetzenhimmel-Linux.txt` und `Fensteroptik10-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Die Geschichten der Dorfbewohner aus [#274](https://github.com/themakina/Bloom-Prosper/pull/274) entstanden auf dem Landestand der Sammellandung 22, die neuen Bewerbungen aus [#275](https://github.com/themakina/Bloom-Prosper/pull/275) auf dem Stand der Sammellandung 21. Im Sammellauf stehen beide auf dem Stand der [Sammellandung 23 mit Fundstellen, fünftem Jahr der Talgeschichte, Anlässen der Anfragen und Festformen](#sammellandung-23-mit-fundstellen-fünftem-jahr-der-talgeschichte-anlässen-der-anfragen-und-festformen). Hanna, Jonas, Ida und Leon erzählen ihre Kapitel dort neben den Freundschaften des fünften Jahres der Talgeschichte. `OK DORFGESCHICHTEN`, `OK FREUNDSCHAFT` und `OK TALGESCHICHTE FÜNFTES JAHR` sind im selben Kernlauf grün, `OK DORFGESCHICHTEN IM FENSTER` und `OK FREUNDE IM DORF` im selben Client. Der [Inhaltsbestand](../Entwicklung/Inhaltsbestand.md#bestand-je-bereich) zählt jetzt 26 Bewerbungen mit 84 Anlässen für Urlaubswünsche. `OK DAUERLAUF` zählt dieselben Zufallsgriffe, Ernten, Verkäufe, Streifzüge, Geschenke und Dorfanfragen wie im Lauf der Sammellandung 23, weiterhin ohne Befund P0 bis P2.

Paket 10 der Fensteroptik aus [#277](https://github.com/themakina/Bloom-Prosper/pull/277) setzt auf Paket 9 aus der Sammellandung 23 auf. Lange Titel im Inspektor stehen damit in zwei Zeilen zu 20 Punkten, Kopfleiste und Meldungen behalten ihre Größe. `OK LESBARKEIT` prüft beides im selben Clientlauf, `OK HILFEZIELE` bleibt ohne Regelbefund.

Die Pfützen aus [#276](https://github.com/themakina/Bloom-Prosper/pull/276) ändern das Bild. Der Sammellauf hängt deshalb die Grafikprobe als Zusatzlauf an. Sie meldet 20 eigene Prüfzeilen, eine mehr als die [Sammellandung 22 mit Tagesablauf im Dorf, viertem Jahr der Talgeschichte, Wildnisklang und Abendsonne](#sammellandung-22-mit-tagesablauf-im-dorf-viertem-jahr-der-talgeschichte-wildnisklang-und-abendsonne) mit 19, darunter `OK PFÜTZENHIMMEL` neben `OK GOLDLICHT` und `OK ABENDSONNE`, und wiederholt 78 Zeilen des Clientlaufs. Goldlicht, Dachhaut, Abendsonne und Pfützenhimmel stehen damit auf diesem Lauf.

Kern-, Client- und Hilfelauf haben 1400 OK-Zeilen, vier mehr als die [Sammellandung 23 mit Fundstellen, fünftem Jahr der Talgeschichte, Anlässen der Anfragen und Festformen](#sammellandung-23-mit-fundstellen-fünftem-jahr-der-talgeschichte-anlässen-der-anfragen-und-festformen) mit 1396, dazu kommen die 20 eigenen Zeilen der Grafikprobe. Neu sind `OK DORFGESCHICHTEN` und `OK DORFGESCHICHTEN IM FENSTER`, dazu `OK PERSONAL NEUE BEWERBUNGEN` im Kern und `OK NEUE BEWERBUNGEN 3D` im Spiel. `OK LESBARKEIT` prüft zusätzlich lange Titel im Inspektor in höchstens zwei Zeilen zu 20 Punkten, `OK PERSONAL Erste Schicht` vergleicht die Liste zu Spielbeginn mit den ersten sechs Zeilen der Bewerbungstabelle. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 262 statt 261 gesperrte Schaltflächen in `OK HILFEZIELE`.

### Geschichten der Dorfbewohner

Neu sind `OK DORFGESCHICHTEN` im Kern und `OK DORFGESCHICHTEN IM FENSTER` im Spiel. In **Freunde im Dorf** kommt neben der Stufe der Umschalter **Geschichte** dazu, die Proben der Freundschaft und des Tagesablaufs zählen seine Flächen mit.

#### Drei Geschichten in 15 Kapiteln je Person

Neu in BP-058.19: Hanna, Jonas, Ida und Leon erzählen beim Plaudern ab Nachbarschaft je drei aufeinander aufbauende Geschichten in 15 Kapiteln. Welche der 137 Fassungen eine Person erzählt, entscheidet der Spielstand des Hofs in diesem Augenblick, 44 Fassungen enden mit einer Bitte.

- **Kern.** Die [Kernprobe](../../native/TalTests/TaleTests.cs) (`--dorfgeschichten`) prüft die Tabelle mit 15 Kapiteln je Person, 137 Fassungen und 44 Bitten, alle Texte auch mit langen Namen, und weist acht falsche Zeilen ab, etwa ein Kapitel 16, eine unbekannte Bedingung oder einen fremden Platzhalter. Die zwölf früheren Geschichten der Stufen 3 bis 5 stehen wörtlich in den neuen Kapiteln. Auf einem frischen Hof erzählt Hanna erst ab Nachbarschaft, die Kernregel nimmt Kapitel 1 vor den Tagesthemen, und Kasse, Lager, Saat, Kundenbuch, Markt, Vertrauen und Müdigkeit bleiben gleich. Kapitel 2 folgt nach drei Tagen mit der Bitte „Tomaten schenken“, Kapitel 3 erst ab Guter Nachbarschaft. Mit geschenkten Tomaten erzählt derselbe Hof Kapitel 3 anders, und Kapitel 5 unterscheidet zwanzig verkaufte Stück, eine abgesagte Lieferung und keinen Verkauf. Alle 16 Bedingungen lesen nur den Spielstand. Wählt das lokale Modell die Wetterzeile, zählt das Kapitel trotzdem und die Rückmeldung nennt Kapitel und Titel. Ein Spielstand ohne erzähltes Kapitel bekommt keine neuen Felder, nach dem Laden gilt derselbe Abstand, sechs falsche Speicherteile weist die Ladeprüfung ab. Ein Hof ohne besondere Entscheidungen hört alle 60 Kapitel, nach der höchsten Stufe die Kapitel 11 bis 15 im Wochenabstand. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dorfgeschichten`.
- **Spiel.** Die [Clientprobe](../../native/Tal/TaleChecks.cs) misst alle 137 Kapiteltexte auf höchstens drei Zeilen und alle Titel, Bitten mit ihrem längsten Stand und Ankündigungen auf eine Zeile. In **Freunde im Dorf** zeigt **Geschichte** vor der Nachbarschaft die Erklärung und „Kapitel 1 folgt ab Nachbarschaft.“, mit fälligem Kapitel trägt der Umschalter eine Marke. **Plaudern** öffnet die Seite mit Kapitel 1, drei Nächte später steht Kapitel 2 mit „Bitte: Tomaten schenken · offen“ und nach dem Geschenk „erfüllt“. **‹** und **›** blättern, ohne den Hof zu ändern, der Wechsel der Person behält die Seite, **Zurück** zeigt wieder Geburtstag und Vorlieben. Die Flächen überlagern sich nicht. Kurzlauf: `--tal-check --tal-dorfgeschichten`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ob sich die Geschichten über Wochen gut lesen, bleibt persönlich zu prüfen.

### Neue Bewerbungen über die Jahre

Neu sind `OK PERSONAL NEUE BEWERBUNGEN` im Kern und `OK NEUE BEWERBUNGEN 3D` im Spiel. `OK PERSONAL Erste Schicht` vergleicht die Liste zu Spielbeginn mit den ersten sechs Zeilen der Bewerbungstabelle, `OK PERSONAL FENSTER` findet weiter sechs Bewerbungen.

- **Ankunft und Wegzug.** `OK PERSONAL NEUE BEWERBUNGEN` spielt zehn Jahreszeiten mit echten Tageswechseln. Zu Spielbeginn liegen dieselben sechs Bewerbungen vor wie bisher. Am ersten Morgen einer Jahreszeit meldet die Hofpost jede neue und jede zurückkehrende Person genau einmal, in zehn Jahreszeiten 13 Meldungen. Die Liste zeigt die neueste Ankunft zuerst. Eine Saisonkraft fehlt außerhalb ihrer Jahreszeiten und nimmt dann kein Angebot an, ein Erntehelfer auf Wanderschaft zieht nach dem Herbst weiter. Wer eingestellt ist, bleibt über seine Jahreszeit hinaus auf dem Hof und in der Liste. Nach der Kündigung gilt wieder sein Aufenthalt.
- **Anlass und Spielstand.** Der Urlaubswunsch einer Teilzeitkraft nennt genau einen Anlass aus ihrem Leben. Nach dem Laden stehen dieselben 15 Bewerbungen, keine Meldung kommt doppelt. Ein Hof, der zehn Jahreszeiten ohne Meldungen zum Hof gespielt wurde, zeigt nach dem Laden die 14 Personen, die gerade im Tal sind, und meldet frühere Ankünfte nicht nach. Der Aufenthalt folgt allein aus Jahreszeit und Jahr, der Spielstand braucht kein neues Feld.
- **Bedienung.** `OK NEUE BEWERBUNGEN 3D` geht im Fenster Personal mit echten Tageswechseln in den Herbst von Jahr 1, den Sommer von Jahr 3 und den Winter von Jahr 5 mit 7, 15 und 22 Bewerbungen. Die neueste steht oben und ist dieselbe Person wie in der Hofpost. Jede Seite und jede Bewerbung öffnet in normaler und großer Schrift, alle 26 Lebensläufe passen in höchstens drei Zeilen und nennen den Aufenthalt, die Regelprüfung meldet nichts. Clara Vogt wird über den Knopf als Aushilfe eingestellt und bleibt nach dem Sommer, Svenja Petersen hat das Tal dann verlassen.

Windows und die persönliche Abnahme stehen aus.

### Pfützen spiegeln den Himmel

In der Startansicht am Morgen wirkten die Pfützen in der Wiese grauweiß wie Schnee, im [Zielbild](../vision/Bloom-Prosper-Premium-UI-Target.png) spiegeln sie klares Himmelsblau. Der Wasserfilm des Geländes mischte bei tiefer Sonne in jeder Blickrichtung ein Drittel blasses Gold in den gespiegelten Himmel, und den matten Wasserton färbte das warme Sonnenlicht grau (BP-103.03).

- **Gold nur zur Sonne.** Der Goldanteil im Spiegelbild folgt dem Winkel zwischen gespiegeltem Blick und Sonne. In Sonnenrichtung bleibt er wie bisher, im Rücken der Sonne fällt er auf null. Wolken und hohe Sonne nehmen ihn wie bisher zurück.
- **Himmelston nach Spiegelungsstufe.** Ab „Himmel“ leuchtet der gespiegelte Himmel selbst und gilt in jeder Entfernung, der Dunst der Ferne dämpft ihn wie vorher den matten Ton. Gartenformen bleiben nah und ab „Himmel & Ufer“. Nur bei „Aus“ bleibt der matte Wasserton. Wegpfützen in `Lanes.cs` sind unverändert.
- **Probe.** `OK PFÜTZENHIMMEL` liest die Ausdrücke im Geländeshader und rechnet den Goldanteil aus Kamera und Sonnenstand des Schaugartens nach. In der Startansicht um 7:38 Uhr fällt er von 0,33 auf 0,00, über den ganzen Vormittag bleibt er höchstens bei 0,02. Um 19:08 Uhr liegt er zur Sonne bei 0,44, in der üblichen Sicht bei 0,19 und abgewandt bei 0,00. Nachts folgt das Licht dem Mond, darum zählt die Probe nur Zeiten mit der Sonne über dem Horizont.
- **Bildvergleich.** Unter Linux mit OpenGL-Softwaredarstellung auf Ultra+ bei 1.672 × 941 Pixeln steigt die Sättigung der Pfützen zwischen Gewächshaus und Schuppen um 7:38 Uhr von 0,10 auf 0,23, das Verhältnis von Blau zu Rot von 1,08 auf 1,29. Im Zielbild liegen die Pfützen bei 0,20 und 1,27. Der ganze Ausschnitt bleibt bei einer Helligkeit von 0,41 und einer Sättigung von 0,47. Um 18 Uhr steigt die Sättigung von 0,07 auf 0,16. Im Profil Mittel ändert sich das Bild kaum. Die Bilder liegen nicht im Repository.
- **Verworfen.** Wolken im Spiegelbild und ein hellerer Himmelston machten die Pfützen wieder grauweiß, weil die Tonwertkurve helle Farben entsättigt.
- **Gegenproben.** Mit dem Gold in jeder Blickrichtung scheitert die Probe an „Gold im Wasser nur zur Sonne“. Mit dem matten Ton auf jeder Stufe scheitert sie an „Himmelston nach Spiegelungsstufe“. Mit einer zur Morgensonne gedrehten Startansicht scheitert sie an „Morgenpfützen spiegeln Blau“. Jede Gegenprobe lief einzeln ohne Bildausgabe auf dem Spielcode des Pakets.

Windows, Forward+, Wegpfützen bei Regen und die persönliche Abnahme stehen aus.

### Lange Titel im Inspektor in zwei Zeilen

Der Titel im Inspektor eines eigenen Stücks steht in einer 208 Punkte breiten Zeile. Lange Namen wie „Konstantinopeler Apfelquitte“ schrumpften dort von 25 auf 15 Punkte und standen kaum größer als die Zeile darüber. Titel fremder Stücke und der Fachansichten schrumpften in 300 Punkten Breite ebenso ohne Untergrenze (BP-105.06).

- **Titel in zwei Zeilen.** `PanelTitle` in [TextFlow.cs](../../native/Tal/TextFlow.cs) verkleinert einen Titel höchstens bis 20 Punkte. Passt er auch dann nicht, stehen zwei Zeilen zu 20 Punkten, getrennt nach `Folded`. `MarkHeading` in [MarkPanel.cs](../../native/Tal/MarkPanel.cs) und `MarkSide` in [Planner.cs](../../native/Tal/Planner.cs) zeichnen ihre Titel damit. Ein benanntes Stück zeigt seine Bezeichnung weiter in einer Zeile zu 17 Punkten über dem Kennzeichen.
- **Trennstellen.** `Fold` und `Folded` messen einen Titel in der Schrift der Namen. Ein Bruch wie „0 / 3“ im Eigenbau bleibt ganz: Nach `FractionSlash` verbindet ein Schrägstrich mit höchstens einem Leerzeichen auf einer Seite, zwischen mehreren Leerzeichen trennt er wie bisher. Ein Wort mit Bindestrich wie „Garten-Stiefmütterchen“ teilt sich nach dem Bindestrich, wenn an keinem Leerzeichen beide Zeilen passen. Passt keine Teilung, bleibt ein Titel einzeilig, eine Meldung nutzt wie bisher `Wrapped`.
- **Erhebung.** Die Erhebung aus Paket 9 fand im vollen Spiellauf auf dem Stand der Sammlung 20 mit Paket 7 bis 9 bei normaler Schriftgröße noch 32 Texte unter ihrer Wunschgröße, darunter drei Titel im Inspektor unter 20 Punkten: „Konstantinopeler Apfelquitte“ in 15, „Roter Weinbergpfirsich“ in 18 und „Geräteschuppen 0 / 3“ in 19 Punkten. Mit diesem Paket bleiben 29, Titel im Inspektor stehen nur noch ab 20 Punkten.
- **Proben.** `OK LESBARKEIT` prüft „Konstantinopeler Apfelquitte“, „Geräteschuppen 0 / 3“ und „Garten-Stiefmütterchen“ in zwei Zeilen und „Granatapfel Provence“ in einer. Alle 301 Namen von Obstsorten, Waren, Bauwerken, auch im Eigenbau mit Fortschritt, und Kübelpflanzen passen in höchstens zwei Zeilen zu 20 Punkten, 21 davon brauchen zwei. Im Inspektor eines frisch gepflanzten Quittenbaums misst die Probe die gezeichneten Titelzeilen: zwei Zeilen zu 20 Punkten, ohne neuen Befund der Fensterregeln.
- **Gegenproben.** Fünf Gegenproben lassen `--tal-check --tal-lesbar` scheitern: der frühere einzeilige Titel im Inspektor und eine Schwelle bei 15 Punkten („Titel im Inspektor · 15 Punkte“), der Schrägstrich in „0 / 3“ als Trenner („Geräteschuppen 0“ über „3“), ohne Teilung am Bindestrich („Garten-Stiefmütterchen“ in einer Zeile) und Titel in der Fließschrift gemessen („Geräteschuppen 0 / 3“ in einer Zeile).

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 23 mit Fundstellen, fünftem Jahr der Talgeschichte, Anlässen der Anfragen und Festformen

[Spielcode ef89aecf4d7c](https://github.com/themakina/Bloom-Prosper/commit/ef89aecf4d7c160d29e7348c8471a4efdac4520c47ab7dba58afd671bda6ad55) · [Prüfstand 0425e9f7ae45](https://github.com/themakina/Bloom-Prosper/commit/0425e9f7ae456c86e02750438675aebf37c0e5dbd242be2064cf121f5be86104) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung23-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung23-Linux.txt 'Sammellandung 23 mit Fundstellen mit Beute in verlassenen Orten, dem fünften Jahr der Talgeschichte, Anlässen der Anfragen, Festformen der Jahreszeitenfeste sowie Kopfleiste und Meldungen in gleichbleibender Größe, unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Fundstellen mit Beute in verlassenen Orten aus [#265](https://github.com/themakina/Bloom-Prosper/pull/265), das fünfte Jahr der Talgeschichte und die Anlässe der Anfragen aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254), die Festformen der Jahreszeitenfeste aus [#272](https://github.com/themakina/Bloom-Prosper/pull/272) und Paket 9 der Fensteroptik mit Kopfleiste und Meldungen in gleichbleibender Größe aus [#271](https://github.com/themakina/Bloom-Prosper/pull/271), die mit [PR 273](https://github.com/themakina/Bloom-Prosper/pull/273) nach `main` kommen. Die Proben stehen unter [Fundstellen mit Beute in verlassenen Orten](#fundstellen-mit-beute-in-verlassenen-orten), [Das fünfte Jahr der Talgeschichte](#das-fünfte-jahr-der-talgeschichte), [Anlässe der Anfragen](#anlässe-der-anfragen), [Festformen der Jahreszeitenfeste](#festformen-der-jahreszeitenfeste) und [Kopfleiste und Meldungen in gleichbleibender Größe](#kopfleiste-und-meldungen-in-gleichbleibender-größe). Die Einzelläufe `Fundstellen-Vielfalt-Linux.txt`, `Fuenftesjahr-Linux.txt`, `Anlaesse-Linux.txt`, `Festformen-Linux.txt` und `Fensteroptik9-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Beim Zusammenführen kam Paket 9 der Fensteroptik aus [#271](https://github.com/themakina/Bloom-Prosper/pull/271) auf Paket 8 aus der [Sammellandung 22 mit Tagesablauf im Dorf, viertem Jahr der Talgeschichte, Wildnisklang und Abendsonne](#sammellandung-22-mit-tagesablauf-im-dorf-viertem-jahr-der-talgeschichte-wildnisklang-und-abendsonne). Die Meldungen in zwei Zeilen und die Kopfleiste in 22 Punkten gelten damit auch für die neuen Texte der übrigen Pakete. `OK FUNDSTELLEN IM SPIEL` findet die Fundstücke nach dem Gang vorn in der Meldung, `OK HILFEZIELE` bleibt ohne Regelbefund.

Die Fundstellen aus [#265](https://github.com/themakina/Bloom-Prosper/pull/265) entstanden auf dem Stand der Sammellandung 20. Im Sammellauf liegen sie auf derselben Landkarte wie die Orte des fünften Jahres aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254), die reguläre Streifzüge finden. `OK LANDKARTE`, `OK FUNDSTELLEN` und `OK TALGESCHICHTE FÜNFTES JAHR` sind im selben Kernlauf grün. Die Hofchronik zählt 145 Auszeichnungen in 41 Wertungen, darunter **Fundstücke** und **Sammlungen** und die Tierwertungen aus der Sammellandung 21.

Die Anlässe aus #254 und die Festformen aus [#272](https://github.com/themakina/Bloom-Prosper/pull/272) wirken beide im Dorf. `OK ANLÄSSE IM DORFHANDEL` und `OK DORFFEST` laufen im selben Client, die Festformen kamen auf dem Stand der Sammellandung 21 dazu. `OK DAUERLAUF` zählt dieselben Zufallsgriffe, Ernten, Verkäufe, Streifzüge, Geschenke und Dorfanfragen wie im Lauf der Sammellandung 22, weiterhin ohne Befund P0 bis P2.

Kein Paket ändert das Bild. Der Lauf hat deshalb keine Grafikprobe, Goldlicht, Dachhaut und Abendsonne bleiben auf dem Lauf der [Sammellandung 22 mit Tagesablauf im Dorf, viertem Jahr der Talgeschichte, Wildnisklang und Abendsonne](#sammellandung-22-mit-tagesablauf-im-dorf-viertem-jahr-der-talgeschichte-wildnisklang-und-abendsonne).

Kern-, Client- und Hilfelauf haben 1396 OK-Zeilen, sechs mehr als die [Sammellandung 22 mit Tagesablauf im Dorf, viertem Jahr der Talgeschichte, Wildnisklang und Abendsonne](#sammellandung-22-mit-tagesablauf-im-dorf-viertem-jahr-der-talgeschichte-wildnisklang-und-abendsonne) mit 1390 ohne ihre Grafikprobe. Neu sind `OK FUNDSTELLEN` und `OK FUNDSTELLEN IM SPIEL`, `OK TALGESCHICHTE FÜNFTES JAHR` und `OK FÜNFTES JAHR IM FENSTER`, dazu `OK ANLÄSSE DER ANFRAGEN` im Kern und `OK ANLÄSSE IM DORFHANDEL` im Spiel. `OK LESBARKEIT` prüft zusätzlich Meldungen in zwei Zeilen und die Kopfleiste in 22 Punkten, `OK TALGESCHICHTE KATALOG` zählt 20 Kapitel und 60 Anliegen, `OK Auszeichnungskatalog` 145 Auszeichnungen, `OK DORFLEBEN` und `OK DORFFEST` prüfen die Festformen mit. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 489 statt 483 Vorschauen ohne Wirkung im Preisschutz, 104 statt 103 Entscheidungen auf geladenen Kopien, 126 statt 125 Kauf- und Rückkaufwege und 182 Einstiege in `OK HILFEZIELE` wie vorher.

### Fundstellen mit Beute in verlassenen Orten

Die Fundstellen prüfen `OK FUNDSTELLEN` im Kern und `OK FUNDSTELLEN IM SPIEL`. `OK LANDKARTE IM PREISSCHUTZ` durchsucht zusätzlich eine Fundstelle, `OK Auszeichnungskatalog` zählt 145 Auszeichnungen in 41 Wertungen mit höchstens 467 Punkten.

Neu in BP-012.02: In etwa jedem dritten Gebiet ohne Ort steht einer von sechzehn Arten verlassener Orte mit ein bis drei Behältnissen. Ein Gang dorthin durchsucht sie, der Rucksack trägt zwei Fundstücke heim, der Rest wartet bis zum nächsten Tag. Lage, Art, Geschichte, Inhalt und Seltenheit folgen fest aus Startwert und Gebiet, der Spielstand hält nur Gefundenes und Durchsuchtes fest.

- **Orte und Behältnisse.** `OK FUNDSTELLEN` prüft sechzehn Arten mit je drei Fassungen ihrer Geschichte und eigenem Kleinkram, 70 Stücke in elf Sammlungen und vier Teilen Ausrüstung. Auf drei Höfen stehen 339 von 1875 Gebieten mit Fundstelle, nur in Gebieten ohne Ort und passend zur Landschaft, und alle 48 Fassungen kommen vor. Ohne die jüngste Art bleiben alle übrigen Fundstellen gleich, eine neue Art verschiebt also keine alten. Nahe am Hof liegt meist Gewöhnliches, weit draußen öfter Seltenes und Kostbares, jedes dritte Behältnis hält nur Kleinkram. Jedes Stück gibt es einmal.
- **Gänge.** Ein echter Gang füllt den Rucksack, ein Behältnis bleibt zu und öffnet sich am nächsten Tag. Ein Gang vollendet die letzte Sammlung. Sturmlaterne, Wanderstiefel, Kraxe und Fernglas ändern Dämmerung, Gehzeit, Rucksack und Aussicht. Ältere Spielstände laden unverändert, falsche Speicherteile werden abgelehnt.
- **Preisschutz und Hofchronik.** Fundstücke bringen kein Geld und keine Ware. `OK LANDKARTE IM PREISSCHUTZ` prüft an einer Fundstelle Vorschau und Gang, auch auf geladenen Kopien, ohne Geld und mit Ware nur aus den festen Funden des Gebiets. Die Wertungen **Fundstücke** und **Sammlungen** haben sieben Stufen mit 14 Punkten Ansehen, die höchsten für alle 70 Stücke und alle elf Sammlungen.
- **Bedienung.** `OK FUNDSTELLEN IM SPIEL` prüft die Texte aller Orte mit jeder Fassung ihrer Geschichte, aller Sammlungen und Stücke, eine Kiste erst nach dem Gang, den Gang über **Hingehen und durchsuchen** mit den Fundstücken vorn in der Meldung, die Behältnisse am Zeiger, die Übersicht **Fundstücke** über den Kopf der Landkarte und die Hofsuche mit Blättern über beide Seiten und den Orten am Namen jeder Sammlung, den Rest am nächsten Tag und das Laden, ohne Befund der Bedienregeln.

Windows und die persönliche Abnahme stehen aus.

### Das fünfte Jahr der Talgeschichte

Neu in BP-094.18: Nach Kapitel 16 erzählen vier weitere Kapitel das fünfte Jahr, je mit einem Ort der Region und einer Freundschaft im Dorf. Neu sind `OK TALGESCHICHTE FÜNFTES JAHR` und `OK FÜNFTES JAHR IM FENSTER`, die Talgeschichte zählt 20 statt 16 Kapitel und 60 statt 48 Anliegen.

- **Kapitel 17 bis 20.** `OK TALGESCHICHTE FÜNFTES JAHR` spielt nach Kapitel 16 weiter. Die Hofpost meldet das Ende des vierten Jahres mit acht von zwölf Anliegen und dem Beginn von Kapitel 17 im Frühling von Jahr 5. Am Talbach zeigt der erste Streifzug die Hochwassermarke, der zweite am nächsten Tag die alte Mühlenstelle. Der Talhang zeigt die alten Weinbergmauern, der Köhlerplatz aus dem vierten Jahr erfüllt sein Anliegen mit dem Brief, und die Reste der Fischerhütte findet der zwölfte Streifzug. Die Freundschaften mit Ida, Hanna, Jonas und Leon stehen wie nach Wochen im Dorf eine Plauderei vor der verlangten Stufe, ein echtes Gespräch hebt sie, der Stand nennt die Stufe. Eier, Kreuzungen, Ernte und Stammkundschaft werden übersprungen. Am Ende stehen acht Anliegen des fünften Jahres und eine Schlussmeldung.
- **Katalog und Meisterbrief.** `OK TALGESCHICHTE KATALOG` prüft 20 Kapitel in drei Abschnitten und je Kapitel des fünften Jahres einen Ort, den Streifzüge in jeder Jahreszeit finden, und eine Freundschaft mit Name und Stufe in Worten. `OK MEISTERBRIEF ABLAUF` besteht nach Jahr 4 am Morgen, an dem Kapitel 17 beginnt.
- **Bedienung.** `OK FÜNFTES JAHR IM FENSTER` misst Briefe, Titel und Aufgaben des fünften Jahres und den Wartetext vor Kapitel 17, führt mit Zeigen bei einem Ort ins Umland und bei einer Freundschaft zu den Freunden im Dorf und blättert bis zum dritten Abschnitt mit Sperre am Rand. `OK TALGESCHICHTE FENSTER` misst alle 20 Briefe, Titel und Aufgaben mit langem Hofnamen und den Mengen der längsten Jahreszeit.

Windows und die persönliche Abnahme stehen aus.

### Anlässe der Anfragen

Neu in BP-065.30: Jede Anfrage aus dem Dorf nennt einen Anlass nach Betrieb, Ware, Jahreszeit und Spieljahr, gewählt ohne Zufallszug aus 167 Sätzen für Wiesencafé, Mühle, Gasthof und Markt. Neu sind `OK ANLÄSSE DER ANFRAGEN` im Kern und `OK ANLÄSSE IM DORFHANDEL` im Spiel.

- **Tabelle und Wahl.** `OK ANLÄSSE DER ANFRAGEN` liest 167 Anlässe für Wiesencafé, Mühle, Gasthof und Markt. Jede Zeile kommt für mindestens eine Ware, Jahreszeit und ein Jahr in Frage. Jede gefragte Ware hat in jeder Jahreszeit und in fünf Jahren einen genauen Anlass für Ware oder Schauklasse, zwei allgemeine und ab dem zweiten Jahr einen Anlass des laufenden Jahres. Über drei Umläufe trifft die Wahl jeden Satz genau so oft wie sein Gewicht: genaue Sätze vierfach, allgemeine einfach, Sätze des laufenden Jahres doppelt.
- **Erste Anfrage.** Dieselbe Probe liest den Anlass der ersten Anfrage der Mühle nach Radieschen. Der Spielstand bleibt bytegleich, kein Zufallszug wird verbraucht, nach dem Laden steht derselbe Satz. Eine Anfrage vom letzten Sommertag behält ihren Sommeranlass nach dem Wechsel in den Herbst. Im zweiten Jahr kommen die Anlässe des Mühlenladens zu denen des ersten Jahres.
- **Bedienung.** `OK ANLÄSSE IM DORFHANDEL` öffnet die erste Anfrage der Mühle über den Dorfhandel und findet den Anlass unter der Anfrage. Im Talboten nennt der Verweis „Anfrage“ Betrieb und Anlass. Nach dem Laden steht derselbe Satz, alle 167 Anlässe passen in eine Zeile der Karte.

Windows und die persönliche Abnahme stehen aus.

### Festformen der Jahreszeitenfeste

Neu in BP-088.07: Am Vorabend legt der Morgen nach Verkauf und Wetter der Jahreszeit fest, ob ein Jahreszeitenfest groß, still oder wie gewohnt mit Dank gefeiert wird. Neue Prüfzeilen gibt es nicht, `OK DORFLEBEN` und `OK DORFFEST` prüfen die Festformen mit.

- **Formen im Kern.** `OK DORFLEBEN` verkauft auf einem Hof in der Jahreszeit 60 Stück über den Markt. Am Vorabend plant der Morgen ein großes Frühlingsfest mit 140 statt 125 % Gästen, drei statt zwei Waren und einer Festtafel. Nach einer Dürre ohne Lieferung feiert das Dorf still mit 115 % Gästen und ohne Girlanden, mit 30 verkauften Stück wie gewohnt und mit Dank. Ausblick, Hofpost und Talbote nennen Form und Anlass, das Mittelstück steht in jeder Form am selben Platz. 14 manipulierte Festformen weist der Spielstand ab, das Laden ist bytegenau.
- **Bedienung.** `OK DORFFEST` öffnet den Dorfkalender ohne Termin und findet den Ausblick auf das nächste Fest mit den noch fehlenden Stück. Am großen Fest stehen Festtafel und dritte Ware auf dem Platz, am stillen fehlen die Girlanden, der Kalender nennt Herkunft und Anlass. Alle 208 Bedienflächen bleiben ohne Überlagerung.

Windows und die persönliche Abnahme stehen aus.

### Kopfleiste und Meldungen in gleichbleibender Größe

In der Kopfleiste schrumpfte die Kasse bei vierstelligen Beträgen auf 17 bis 19 Punkte und die Gießkanne bei Füllständen wie „10,04 / 12 l“ auf 18, während der Brunnen in 22 Punkten stand. Eine Meldung, die verkleinert gerade noch in eine Zeile passte, stand in 13 Punkten, eine längere in zwei Zeilen zu 15 Punkten (BP-105.06).

- **Spalten der Kopfleiste.** `HeadColumns` in [FarmHud.cs](../../native/Tal/FarmHud.cs) legt die Striche zwischen Kasse, Vorrat, Gießkanne und Brunnen fest, `HeadInset` und `HeadPad` den Platz für Titel und Wert. Der erste Strich steht nun wie die übrigen fünf Punkte hinter der Fläche davor, jedes Zeichen rückt näher an seinen Text. `HeadRoom` nennt die Breite je Spalte: 125 Punkte für die Kasse, 105 für den Vorrat, 114 für die Kanne und 73 für den Brunnen. Die Texte von Vorrat und Kanne bilden `StockText` und `CanText`, die Probe misst dieselben Texte.
- **Meldungen in zwei Zeilen.** `Twofold` in [TextFlow.cs](../../native/Tal/TextFlow.cs) fragt `Fold`: Passt der Text in der Größe der zweiten Zeile, bleibt er einzeilig und wird höchstens bis dahin verkleinert. Sonst teilt `Folded` ihn so, dass die längere Zeile so kurz wie möglich ist. Eine Teilung an einem Trenner „·“ oder „/“ geht vor, der Trenner entfällt. Einheit, Uhrzeit und Maß bleiben bei ihrer Zahl wie in `Rows`. Passt keine Teilung, gilt wie bisher `Wrapped`. Die Teilung wird je Text, Breite und Größe gemerkt. Das betrifft die Meldungen über Hofansicht und Fenstern, den Rat am freien Beet und den Hinweis beim Ziehen eines Wegs.
- **Erhebung.** Ein voller Spiellauf auf dem Stand der Sammlung 20 mit einer Ausgabe in `WriteSized` fand bei normaler Schriftgröße vorher 100 Texte, die kleiner als gewünscht standen: 39-mal die Kasse in 17 bis 19 Punkten, 5-mal die Gießkanne in 18 Punkten, 24 Meldungen in 13 oder 14 Punkten und 32 übrige, darunter 16 einzeilige Meldungen in 15 Punkten. Danach blieben nur diese 32, vor allem lange Sortennamen im Inspektor und dichte Zeilen einzelner Fenster.
- **Proben.** `OK LESBARKEIT` prüft die Meldung zu Idas Geschenk mit neuer Stufe in der Breite über der Hofansicht, getrennt hinter „+50 Freundschaft“, den Rat „Familienwechsel · Knapp: Stickstoff, Phosphor, Kalium“ in der Breite des Beetfensters, getrennt hinter „Familienwechsel“, und eine kurze Meldung in einer Zeile. Die Schichtmeldung „… bis 12:00 Uhr · 15,64 € werden beim Schichtbeginn gebucht“ teilt sie bei 196 Breiten zwischen 300 und 690 Punkten, keine Teilung trennt eine Zahl von ihrer Einheit. Für die Kopfleiste misst sie 35.467,45 € und 99.999,99 €, die breiteste Belegung des Vorrats bis 999 / 999 und jeden Füllstand von Kanne und Brunnen in Schritten von 0,01 l.
- **Gegenproben.** Mit der alten Schwelle von 13 Punkten scheitert `--tal-check --tal-lesbar` an „Meldung in zwei Zeilen“, weil die Meldung zu Idas Geschenk und der Rat am Beet einzeilig bleiben. Mit dem gierigen Umbruch endet die erste Zeile mit „Brief in“ und der Rat mit „Phosphor,“ vor „Kalium“, ohne Vorrang der Trenner endet der Rat mit „Knapp:“. Ohne die Einheitenregel trennt die Schichtmeldung bei 362 Punkten „12:00“ von „Uhr“. Mit den alten Spalten scheitert die Probe an „Kopfleiste in 22 Punkten · Spalte 0 · 124 > 92“.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 22 mit Tagesablauf im Dorf, viertem Jahr der Talgeschichte, Wildnisklang und Abendsonne

[Spielcode 62c82f379d8f](https://github.com/themakina/Bloom-Prosper/commit/62c82f379d8f0c039263635ffc1b3da3cfa5e01d6e5666ed5cd9eb7931b51d73) · [Prüfstand 67381d56091a](https://github.com/themakina/Bloom-Prosper/commit/67381d56091a97f3d99a5b68f94429237e308fd0f1cfe16756e40a63160e5304) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung22-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung22-Linux.txt 'Sammellandung 22 mit Absätzen ohne einzelnes Wort am Ende, dem vierten Jahr der Talgeschichte, eigenem Tagesablauf der Dorfbewohner, Wald, Bach und Tierstimmen am Hofrand mit Musik im Wechsel und der Abendsonne im Gegenlicht, Grafikprobe als Zusatzlauf, unter Linux. Windows und persönliche Abnahme offen.' --tal-grafik
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft Paket 8 der Fensteroptik aus [#267](https://github.com/themakina/Bloom-Prosper/pull/267), das vierte Jahr der Talgeschichte aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254), den eigenen Tagesablauf der Dorfbewohner aus [#263](https://github.com/themakina/Bloom-Prosper/pull/263), Wald, Bach und Tierstimmen am Hofrand mit Musik im Wechsel aus [#264](https://github.com/themakina/Bloom-Prosper/pull/264) und die Abendsonne im Gegenlicht aus [#268](https://github.com/themakina/Bloom-Prosper/pull/268), die mit [PR 269](https://github.com/themakina/Bloom-Prosper/pull/269) nach `main` kommen. Die Proben stehen unter [Das vierte Jahr der Talgeschichte](#das-vierte-jahr-der-talgeschichte), [Eigener Tagesablauf je Person im Dorf](#eigener-tagesablauf-je-person-im-dorf), [Wald, Bach und Tierstimmen am Hofrand und Musik im Wechsel](#wald-bach-und-tierstimmen-am-hofrand-und-musik-im-wechsel), [Abendsonne im Gegenlicht](#abendsonne-im-gegenlicht) und [Absätze ohne einzelnes Wort am Ende](#absätze-ohne-einzelnes-wort-am-ende). Die Einzelläufe `Fensteroptik8-Linux.txt`, `Viertesjahr-Linux.txt`, `Tagesablauf-Linux.txt`, `Wildnisklang-Linux.txt` und `Abendsonne-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Beim Zusammenführen kam Paket 8 der Fensteroptik aus [#267](https://github.com/themakina/Bloom-Prosper/pull/267) auf Paket 7 aus der [Sammellandung 21 mit Heu aus der Mahd, Bienenfutter, Steuern und F1 in der Ego-Ansicht](#sammellandung-21-mit-heu-aus-der-mahd-bienenfutter-steuern-und-f1-in-der-ego-ansicht). Der gemeinsame Umbruch ohne einzelnes Wort in der letzten Zeile läuft damit auch in den Texten, die [#254](https://github.com/themakina/Bloom-Prosper/pull/254) und [#263](https://github.com/themakina/Bloom-Prosper/pull/263) neu bringen, in den Briefen von Kapitel 13 bis 16, in der Zeile „Jetzt“ unter **Freunde im Dorf** und auf der Personenkarte. `OK TALGESCHICHTE FENSTER`, `OK VIERTES JAHR IM FENSTER`, `OK TAGESABLAUF IM BILD` und `OK HILFEZIELE` bleiben grün, die Regel „Leerer Fensterboden“ meldet auch in den Fenstern des Tagesablaufs keinen Befund.

Der Tagesablauf aus #263 ändert die Wege der Dorfbewohner. `OK DAUERLAUF` verläuft deshalb anders als im Lauf der Sammellandung 21: 202 statt 194 Zufallsgriffe, 84 statt 89 Ernten, 237 statt 226 verkaufte Stück, 9 statt 11 Streifzüge, 5 statt 4 Geschenke und 4 statt 2 Dorfanfragen, weiterhin ohne Befund P0 bis P2.

Die Abendsonne aus [#268](https://github.com/themakina/Bloom-Prosper/pull/268) bringt die Grafikprobe als Zusatzlauf in `einzelnachweis.sh`. Der Sammellauf hängt sie an, sie meldet 19 eigene Prüfzeilen, darunter `OK GOLDLICHT` und `OK ABENDSONNE`, und wiederholt 78 Zeilen des Clientlaufs. Goldlicht, Dachhaut und Abendsonne stehen damit auf diesem Lauf, ebenso Wald, Bach und Tierstimmen aus [#264](https://github.com/themakina/Bloom-Prosper/pull/264) im selben Kern- und Clientlauf wie der Tagesablauf.

Kern-, Client- und Hilfelauf haben 1390 OK-Zeilen, sechs mehr als die [Sammellandung 21 mit Heu aus der Mahd, Bienenfutter, Steuern und F1 in der Ego-Ansicht](#sammellandung-21-mit-heu-aus-der-mahd-bienenfutter-steuern-und-f1-in-der-ego-ansicht) mit 1384, dazu kommen die 19 eigenen Zeilen der Grafikprobe. Neu sind `OK TALGESCHICHTE VIERTES JAHR` und `OK VIERTES JAHR IM FENSTER`, `OK TAGESABLAUF` und `OK TAGESABLAUF IM BILD`, dazu `OK Wildnis` im Kern und `OK WILDNIS` im Spiel. `OK LESBARKEIT` prüft zusätzlich die letzte Zeile der Absätze, `OK Klangerzeugung` zählt 51 Klänge und `OK Saisonmusik` 16 Stücke. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 261 statt 259 gesperrte Schaltflächen in `OK HILFEZIELE`.

### Das vierte Jahr der Talgeschichte

Neu in BP-094.17: Nach Kapitel 12 erzählen vier weitere Kapitel das vierte Jahr, mit Anliegen zu Bienenstand, Offenstall, Räucherkammer, Streifzügen, Honig, Milch und Wolle. Die Talgeschichte zählt 16 statt 12 Kapitel und 48 statt 36 Anliegen.

- **Kapitel 13 bis 16.** `OK TALGESCHICHTE VIERTES JAHR` spielt nach Kapitel 12 weiter. Die Hofpost meldet das Ende der ersten drei Jahre mit dem Beginn von Kapitel 13 im Frühling von Jahr 4. In Kapitel 13 erfüllen Bienenstand und Offenstall über den regulären Bau ihr Anliegen sofort, drei Streifzüge an zwei Tagen das dritte. In Kapitel 14 bringen ein Volk mit vollem Honigraum und drei Ziegen Honig und Milch über dieselben Zähler wie die Wertungen der Hofchronik. Kapitel 15 erfüllen die Räucherkammer und die Schur eines Schafs im Herbst, Kapitel 16 drei Streifzüge im Winter, das Übrige wird übersprungen. Am Ende stehen acht Anliegen des vierten Jahres, eine Schlussmeldung und eine Chronikzeile je Kapitel.
- **Meisterbrief.** Dieselbe Probe zeigt, dass Kapitel 13 kein neues Jahr zählt und die nächste Prüfung am ersten Morgen im Frühling von Jahr 5 bleibt. Dort schreibt der Dorfrat wie ohne viertes Jahr. `OK MEISTERBRIEF ABLAUF` prüft weiter, wenn Kapitel 12 endet, `OK MEISTERBRIEF SCHUTZ` weist ein viertes Jahr am Tag der dritten Prüfung ab.
- **Bedienung.** `OK VIERTES JAHR IM FENSTER` blättert die Übersicht mit ‹ und › zwischen Kapitel 1 bis 12 und 13 bis 16, prüft die Sperren am Rand mit ihrem Grund und führt mit Zeigen beim Streifzug ins Umland. `OK TALGESCHICHTE FENSTER` misst alle 16 Briefe, Titel und Aufgaben mit langem Hofnamen und den Mengen der längsten Jahreszeit.

Windows und die persönliche Abnahme stehen aus.

### Eigener Tagesablauf je Person im Dorf

Weil die Dorfbewohner jetzt eigenen Wegen folgen und der Dauerlauf seine Zufallsgriffe aus dem Spielzustand wählt, verläuft `OK DAUERLAUF` anders als vor dem Paket, weiterhin ohne Befund P0 bis P2. Die Zählungen des Sammellaufs stehen im Absatz zur Zusammenführung.

#### Tagesablauf der vier Personen

Neu in BP-058.18: Auf einem neuen Hof mit Dorfplatz folgt jede Person ihrem eigenen Tagesplan. Figuren, Hausansicht, **Freunde im Dorf**, Personenkarte und die Gesprächszeile über die Nachbarn lesen dieselbe Zielwahl.

- **Kern.** Die [Kernprobe](../../native/TalTests/DayRoutineTests.cs) (`--tagesablauf`) spielt Arbeitstage in vier Dörfern mit je anderer Lage des Dorfplatzes. Leon steht in seinen Standzeiten am Stand, Hanna und Ida kaufen dort ein, Hanna trifft Leon am Stand in allen vier Dörfern, Jonas trägt auf der Mehlrunde den Korb, Ida bedient zweimal vor dem Café. Was die Figur über sich sagt, folgt in 720 von 722 Blicken dem angezeigten Plan, die Probe verlangt mindestens neun von zehn. Alle zehn Spielminuten speichert die Probe den Hof, und nach dem Laden sind die Pläne gleich. Regen kürzt den Stand auf viereinhalb Stunden und holt Ida und Hanna nach drinnen, Schnee und Winter auf vier Stunden, im Winter schnitzt Jonas Löffel. Am Ruhetag gibt es keinen Stand. Am Markttag bleibt der Stand weg, alle vier gehen zum Markt, das Café öffnet erst danach und Jonas bringt sein Mehl vorher. Am Tag des Wanderhändlers schließen Stand und Café, wenn Leon und Ida zum Händler gehen. Ein Dorfplan „Treffen am Gasthof“ geht dem eigenen Plan vor. Ältere Dörfer ohne Dorfplatz haben keinen Plan und keine Zeile. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --tagesablauf`.
- **Spiel.** Die [Clientprobe](../../native/Tal/DayRoutineChecks.cs) zeigt Leons Stand während seiner Standzeit und baut ihn danach ab, Jonas trägt auf der Mehlrunde den Korb. **Freunde im Dorf** zeigt unter der Begegnung „Jetzt: Am Marktstand · dann …“, die Personenkarte den nächsten Weg, die Hausansicht von Leon, Jonas und Hanna den Tagesablauf in höchstens zwei Zeilen. Am Ruhetag steht kein Stand. Alle Texte passen in ihre Felder, die Flächen überlagern sich nicht, und das Ansehen ändert den Spielstand nicht. Kurzlauf: `--tal-check --tal-tagesablauf`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein Spieltag im Dorf mit Stand, Mehlrunde und Café bleibt persönlich zu prüfen.

### Wald, Bach und Tierstimmen am Hofrand und Musik im Wechsel

Neu in BP-104.06 und BP-104.01: Am Hofrand rauschen Wald und Talbach, am Auensee rufen Frösche, zehn Tiere der Wildnis melden sich zu ihrer Zeit. Die Saisonmusik wechselt zwischen 16 Stücken und blendet zum Abend aus. `OK Klangerzeugung` zählt 51 statt 39 Klänge, `OK Saisonmusik` 16 statt acht Stücke, `OK KLANGKULISSE` verlangt 17 statt 15 Orte mit eigenem Strahler, und `OK SAISONMUSIK` hört zusätzlich den Wechsel und das Ausblenden.

**Neue Klänge.** Im [Kern](../../native/TalTests/SoundTests.cs) jeden der 51 Klänge zweimal berechnen und vergleichen, 14 Schleifen laufen nahtlos. Das Wipfelrauschen trägt zwischen 300 Hz und 1 kHz mehr als dreißigmal so viel Energie wie zwischen 3 und 6 kHz, beim Laubrascheln ist es umgekehrt. Der Bach plätschert zwischen 500 Hz und 2 kHz mehr als zehnmal so stark wie zwischen 6 und 8 kHz. Der Specht trommelt in Wirbeln mit hundertfach leiseren Pausen. Rothirsch und Kolkrabe klingen tief und gedämpft: Der Hirsch hat zwischen 80 und 400 Hz mehr als dreihundertmal so viel Energie wie zwischen 3 und 4 kHz, der Rabe zwischen 0,5 und 1,7 kHz mehr als dreihundertmal so viel wie zwischen 4 und 6 kHz. Eisvogel und Zaunkönig rufen hoch, der Eisvogel zwischen 6 und 7,5 kHz mehr als tausendmal so stark wie zwischen 0,5 und 2,5 kHz, der Zaunkönig zwischen 3,5 und 7,5 kHz mehr als tausendmal so stark wie zwischen 0,3 und 2 kHz. Der Bussard ruft fallend von etwa 2,5 auf 1,7 kHz.

**Wildnis im Hörmodell.** Der Kern legt im Schaugarten Laubwald, Nadelwald, einen See und einen Bach als Punkte an. Ohne Landschaft klingt alles wie bisher, und der Spielstand bleibt bytegleich. Am windigsten Sommertag rauscht der Waldrand deutlich, gut 50 m weiter weniger als halb so laut, in 100 m Abstand gar nicht und am ruhigsten Sonnentag des Sommers weniger als ein Viertel so laut. Im Winter rauscht der Nadelwald mehr als doppelt so laut wie kahles Laub und höher, im Sommer klingen beide etwa gleich laut. Der Bach plätschert im Frühling und bei Regen lauter als an einem trockenen Sommertag, im Winter leiser und fern vom Bach gar nicht. In Sommernächten quaken die Frösche am See. Buntspecht, Eichelhäher, Zaunkönig und Meisen rufen am Frühlingsmorgen am Waldrand, der Specht am Sommernachmittag kaum noch, der Bussard nur bei hellem Wetter, der Rothirsch nur in der ersten Hälfte des Herbsts, das Reh vor allem in der Dämmerung, der Fuchs in Winternächten, Stockente und Eisvogel am Wasser, die Ente fern vom See nicht, und der Kolkrabe aus dem Nadelwald.

**Wildnis im Spiel.** [Im Spiel](../../native/Tal/SoundChecks.cs) meldet die gezeichnete Landschaft rings um den Hof 456 Punkte aus Laubwald, Nadelwald, Auensee und Talbach. Am Waldrand rauscht es am windigsten Sommertag aus dem Wald jenseits des Hofs, am ruhigsten Sonnentag schweigt er, verlangt ist weniger als ein Drittel. Im Frühling plätschert der Talbach nördlich des Hofs, am Südrand des Hofs weniger als halb so laut. In einer Sommernacht quaken die Frösche am Auensee. Am Frühlingsmorgen hört die Probe fünf Minuten am Waldrand zu und verlangt Rufe von mindestens zwei Arten der Wildnis, der Buntspecht muss dort rufen dürfen.

**Musik im Wechsel.** Der Kern prüft 16 Stücke mit eigenem Titel und je Jahreszeit und Stimmung den Wechsel zwischen zwei Stücken in beiden Besetzungen, ohne dasselbe Stück zweimal hintereinander. Alle Stücke halten die Notenregeln, die Länge zwischen 90 und 140 Sekunden, die Aussteuerung und eine ausgewogene Stereomitte. Im Spiel folgt am Frühlingsvormittag auf „Erstes Grün“ beim nächsten Mal „Lerchenflug“. Kommt der Abend, blendet das Tagesstück in acht Sekunden aus, und nach kurzer Stille folgt mit „Aprilregen“ das zweite ruhige Stück des Frühlings.

**Gegenproben.** In einer Kopie des Spielcodes scheitert die Kernprobe, wenn das Wipfelrauschen den Wind übergeht („Bei Windstille schweigt der Wald“), wenn die Musik immer das erste Stück einer Stimmung wählt („Stücke wechseln sich ab“), wenn der Bach den Regen übergeht („Bach plätschert, voller im Regen und im Frühling“), wenn der Rothirsch das ganze Jahr röhrt („Rothirsch röhrt nur in der Brunft im frühen Herbst“) oder wenn die Stockente unabhängig vom Abstand zum See ruft („Stockente, Eisvogel und Zaunkönig am Wasser“). Im Spiel scheitert die Probe ohne das Ausblenden („Tagesstück zum Abend ausgeblendet“) und wenn die Kulisse die Punkte der Landschaft nicht bekommt („Wald rauscht im Wind (0,000)“).

**Hörliste.** Die [Klangprobe](../../native/Tools/Klangprobe/Program.cs) erzeugt mit `--alle` 16 Stücke in beiden Besetzungen und 51 Geräusche, zusammen 83 WAV-Dateien und die Hörliste. Zwei Ausgaben in neue Ordner waren bytegleich. In einen Ordner, der schon eine Hörliste enthält, schreibt sie nicht. Für die Hörprobe einen neuen Ordner außerhalb der Arbeitskopie wählen und keine Hördateien hochladen.

```sh
dotnet run --project native/Tools/Klangprobe -c Release -- "$AUSGABE" --alle
```

Die Proben prüfen Auslöser, Ort, Pegel, Tonlage und Wechsel. Niemand hat die zwölf neuen Geräusche und die acht neuen Stücke im Spiel angehört. Die Hörprobe unter Windows mit Lautsprechern und Kopfhörern bleibt offen, die Grenzen stehen unter [BP-104 in den offenen Risiken](../../TECHNICAL_DEBT.md).

### Abendsonne im Gegenlicht

Am klaren Abend steht die Sonne in der üblichen Hofansicht links vorn wie im [Zielbild](../vision/Bloom-Prosper-Premium-UI-Target.png). Das Bild blieb aber dunkel und ohne Dunst. Die mittlere Helligkeit der Bildmitte lag um 18:00 bei 0,24 und um 19:15 bei 0,19, im Zielbild bei 0,41 (BP-103.06, BP-103.03).

- **Goldton bis zum Untergang.** `SolarCycle.Low` steigt mit dem Sonnenaufgang auf eins und fällt bis etwa 29 Grad Sonnenhöhe auf null. `SolarCycle.Glow` gibt der tiefen Sonne an klaren Tagen außerhalb des Winters bis zu 80 % des Goldtons. Wolken, Schnee und die Dämmerung bleiben neutral. Der Goldton am hellen Morgen und am späten Nachmittag bleibt wie bisher.
- **Abenddunst.** Nach dem Tageshöchststand steigt mit dem Goldton Dunst auf, über trockenem Boden kräftiger als über nassem. Der Morgendunst bleibt beim Tau des Vormittags.
- **Belichtung im Gegenlicht.** `WorldView.Backlight` misst, wie weit die Kamera zur tiefen Sonne blickt. Die Belichtung öffnet sich dann um bis zu 0,3. Mit der Sonne im Rücken, bei Wolken und Schnee bleibt sie wie bisher.
- **Lichtbahnen.** Der Linsenpass verstärkt die Bahnen durch das Laub in Sonnenrichtung bis auf das 2,4-Fache. Mit der Sonne im Rücken bleibt die bisherige Stärke.
- **Probe.** `OK ABENDSONNE` prüft den Anteil über 9.600 Zeiten in vier Jahreszeiten und fünf Kalenderlängen. Im Schaugarten prüft sie um 19:08 Goldton, Dunst und Belichtung in der üblichen Sicht, zur Sonne und von ihr weg, dazu den Regenabend und den Morgen um 4:55 ohne Abenddunst. `OK GOLDLICHT` bleibt unverändert grün.
- **Zusatzprobe.** `einzelnachweis.sh` kennt `--tal-grafik`. Bisher wurde die Grafikprobe von Hand an einzelne Protokolle angehängt. Jetzt steht sie wie im Windows-Paketbau als Zusatzlauf im Protokoll.
- **Bildvergleich.** Unter Linux mit OpenGL-Softwaredarstellung auf Ultra+ bei 1.672 × 941 Pixeln steigt die mittlere Helligkeit der Bildmitte um 18:00 von 0,24 auf 0,32 und um 19:15 von 0,19 auf 0,30. Die Vergleichsszene um 07:38 bleibt bei 0,41. Die Bilder liegen nicht im Repository.
- **Gegenproben.** Ohne die geöffnete Belichtung scheitert die Probe an „Belichtung im Gegenlicht“ mit 1,16 in allen drei Blickrichtungen. Nehmen Wolken das Gegenlicht nicht zurück, scheitert sie am „Regenabend neutral“. Steigt der Abenddunst auch am Morgen auf, scheitert sie an „Morgensonne ohne Abenddunst“. Ohne Ausnahme für den flachen Winterbogen scheitert sie an „Abendgold nach Jahreszeit“ im Winter. Jede Gegenprobe lief einzeln ohne Bildausgabe auf dem Spielcode dieses Laufs.

Windows, Forward+ und die persönliche Abnahme stehen aus.

### Absätze ohne einzelnes Wort am Ende

Im Fachmarkt stand bei jedem Saatgut „Bedarf“ allein in der zweiten Zeile der Artikelkarte, im Talboten die Temperatur von morgen allein unter der Wetterzeile (BP-105.06).

- **Witwenregel im Umbruch.** `Rows` in [TextFlow.cs](../../native/Tal/TextFlow.cs) merkt sich beim Umbruch die zuletzt abgeschlossene Zeile ohne ihr letztes Wort, ohne dafür neue Zeichenketten zu bilden. Steht in der letzten Zeile nur ein Wort, ruft es `Widow`: Steht in der vorigen Zeile ein Schrägstrich als Trenner, rückt alles dahinter mit, sonst ihr letztes Wort. Ein Trenner „·“ oder „/“ am Ende der vorigen Zeile entfällt. Das geschieht nur, wenn die neue letzte Zeile in die Breite passt und die vorige mindestens zwei Wörter behält. Die Zahl der Zeilen bleibt gleich, Fensterhöhen und Zeilenzähler ändern sich nicht. Ein Maß wie „2 × 2 m“ zählt als mehrere Wörter.
- **Erhebung.** Ein voller Spiellauf auf dem Stand der Sammlung 20 mit einer Ausgabe in `Hint`, `Twofold` und beiden `Paragraph` fand vorher 265 Absätze mit einem einzelnen Wort in der letzten Zeile, in rund 30 Ansichten, am häufigsten in Wegweiser und Erklärungen, im Hofbuch, im Inspektor, in den Optionen, im Talboten und im Fachmarkt. Danach blieb nur „Eigenständig wirtschaftende Nachbarbetriebe.“ in den Optionen, wo die vorige Zeile sonst ein einzelnes Wort behielte.
- **Proben.** `OK LESBARKEIT` prüft „Saatportion · Pflanzabstand bestimmt“ und „den Bedarf“ in der Breite der Artikelkarte, die Wetterzeile des Talboten am Schrägstrich getrennt, „+12 Freundschaft“ ohne Trenner am Zeilenende und zwei Wörter, von denen keins nachrücken kann. Dazu bricht sie die Verwendung jedes Artikels im Fachmarkt um und verlangt, dass keine mit einem einzelnen Wort endet, wo eins nachrücken kann.
- **Gegenproben.** Ohne die Regel scheitert `--tal-check --tal-lesbar` an „Letzte Zeile mit mehr als einem Wort“ mit „Pflanzabstand bestimmt den / Bedarf“, „Morgen · Sonnig / 12 °C“ und „+12 / Freundschaft“. Ohne den Trenner mit Schrägstrich scheitert sie an „Morgen / Sonnig 12 °C“, bleibt der Trenner „·“ am Zeilenende stehen, an „+12 / Freundschaft“.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 21 mit Heu aus der Mahd, Bienenfutter, Steuern und F1 in der Ego-Ansicht

[Spielcode 76f7cf0b8d07](https://github.com/themakina/Bloom-Prosper/commit/76f7cf0b8d077d01aa7e2b066e4c15ad0c7f6921e8b3b50c888c19b5854bed1f) · [Prüfstand f9097286e5f4](https://github.com/themakina/Bloom-Prosper/commit/f9097286e5f4680ea4834558b8da97f39a802450d15cd1b5d21c9bd2af4b685f) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung21-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung21-Linux.txt 'Sammellandung 21 mit Heu aus der eigenen Mahd, Futter für die Bienen in der Not, Tränkenwasser in der Morgenrunde, Steuern in Kassenprognose und „Heute am Hof“, Seitenfenstern ohne leeren Boden und F1 in der Ego-Ansicht, unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft Heu aus der eigenen Mahd aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254), die Pakete 4 bis 7 der Spiellogik aus [#260](https://github.com/themakina/Bloom-Prosper/pull/260), das Paket 7 der Fensteroptik aus [#261](https://github.com/themakina/Bloom-Prosper/pull/261) und das Paket 12 der Bedienung aus [#259](https://github.com/themakina/Bloom-Prosper/pull/259), die mit [PR 262](https://github.com/themakina/Bloom-Prosper/pull/262) nach `main` kommen. Die Proben stehen unter [Heu aus der eigenen Mahd](#heu-aus-der-eigenen-mahd), [Spiellogik beim Durchspielen mit Futter für die Bienen](#spiellogik-beim-durchspielen-mit-futter-für-die-bienen), [Spiellogik beim Durchspielen mit Tränkenwasser in der Morgenrunde](#spiellogik-beim-durchspielen-mit-tränkenwasser-in-der-morgenrunde), [Spiellogik beim Durchspielen mit Steuern in der Kassenprognose](#spiellogik-beim-durchspielen-mit-steuern-in-der-kassenprognose), [Spiellogik beim Durchspielen mit Steuern in „Heute am Hof“](#spiellogik-beim-durchspielen-mit-steuern-in-heute-am-hof), [Seitenfenster ohne leeren Boden](#seitenfenster-ohne-leeren-boden) und [F1 in der Ego-Ansicht](#f1-in-der-ego-ansicht). Die Einzelläufe `Heumahd-Linux.txt`, `Spiellogik4-Linux.txt`, `Spiellogik5-Linux.txt`, `Spiellogik6-Linux.txt`, `Spiellogik7-Linux.txt`, `Fensteroptik7-Linux.txt`, `Bedienung-Ego-Hilfe-Linux.txt` und `Bedienung-Ego-Hilfe-S20-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Beim Zusammenführen kam die Ego-Ansicht aus [#259](https://github.com/themakina/Bloom-Prosper/pull/259) mit eigenem Hilfethema zur Landkarte aus der [Sammellandung 20 mit Räucherkammer, Landkarte, Tierwertungen und F1 in vierzehn Fenstern](#sammellandung-20-mit-räucherkammer-landkarte-tierwertungen-und-f1-in-vierzehn-fenstern). Beide Ziele stehen am Ende von `Destination`, erst `ShowLandMap`, dann `Ego`, damit die Nummern der älteren Ziele bleiben. Der Wegweiser, die [Wegprobe](../../native/Tools/Wegprobe/Program.cs) und die Proben `OK FENSTERHILFE` und `OK FENSTERHILFE 3D` kennen beide Themen. F1 erklärt damit vierzehn Fenster und die Ego-Ansicht mit eigenem Thema, `OK WEGWEISER` zählt 91 Anleitungen, `OK FENSTERHILFE 3D` 28 Aufrufe aus der Hilfe.

Heu aus der Mahd aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254) und das Tränkenwasser der Morgenrunde aus [#260](https://github.com/themakina/Bloom-Prosper/pull/260) ändern beide die Weidetiere. `--weidetiere` prüft im selben Kernlauf erst das Heu aus der Mahd und dann die Morgenrunde mit leerer Tränke, die offenen Risiken der Weidetiere nennen beides.

Die Regel „Leerer Fensterboden“ aus [#261](https://github.com/themakina/Bloom-Prosper/pull/261) läuft jetzt auch in den Fenstern, die #254, #259 und #260 und die Sammellandung 20 ohne sie geändert oder neu gebracht haben, darunter Bienenstand, Offenstall, Ruhefenster, Räucherkammer und Landkarte. Die Regelprüfung meldet in keinem Fenster einen leeren Fensterboden.

Der Lauf hat 1384 OK-Zeilen, sieben mehr als die [Sammellandung 20 mit Räucherkammer, Landkarte, Tierwertungen und F1 in vierzehn Fenstern](#sammellandung-20-mit-räucherkammer-landkarte-tierwertungen-und-f1-in-vierzehn-fenstern) mit 1377. Neu sind `OK HEU AUS DER MAHD`, `OK HEU AUS DER MAHD IM PREISSCHUTZ` und `OK HEU AUS DER MAHD IM SPIEL`, dazu `OK BIENENHUNGER`, die Zeile `OK Weidetiere · Morgenrunde lässt Tränkenwasser`, `OK STEUERN PROGNOSE` und `OK STEUERN TAGESZEILE`. `OK FENSTERHILFE` und `OK FENSTERHILFE 3D` prüfen zusätzlich die Ego-Ansicht, `OK EGOMAUS` F1 im Mausblick, `OK HOF` „Hof erweitern“ ohne freie Fläche und `OK LESBARKEIT` die Bodenreserve unter Glas und bei Regen. `OK IMKEREI SPIEL`, `OK WEIDETIERE SPIEL` und `OK STEUERN FENSTER` folgen den neuen Hinweisen bis ins Fenster. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 91 statt 90 Anleitungen im Wegweiser, 483 statt 474 Vorschauen ohne Wirkung im Preisschutz, 103 statt 101 Entscheidungen auf geladenen Kopien, 125 statt 123 Kauf- und Rückkaufwege und 182 statt 180 Einstiege in `OK HILFEZIELE`.

### Heu aus der eigenen Mahd

Neu in BP-052.05: Mit Offenstall kommt gemähtes Gras an Tagen ohne Regen und Schnee als Heu auf den Heuboden, 5,2 kg von neun vollen Wiesenmetern. Regen, Schnee und ein voller Heuboden lassen es wie bisher als Mulch liegen.

- **Heu aus der Mahd.** `OK HEU AUS DER MAHD` mäht auf einem Hof mit Offenstall an einem sonnigen Tag neun volle Wiesenmeter über den regulären Auftrag. 5,2 kg Heu kommen als Partie mit der Herkunft Mahd auf den Heuboden, das Gras im Heu fehlt dem Mulch. Bei Regen und auf vollem Heuboden bleibt das Schnittgut liegen, bei knappem Platz der Rest. Ein Hof ohne Offenstall mäht mit altem Wortlaut und alter Mulchregel. 300 Partien im Wechsel von Kauf und Mahd ergeben 256 Partien in einem gültigen Spielstand.
- **Preisschutz.** `OK HEU AUS DER MAHD IM PREISSCHUTZ` prüft drei Vorschauen ohne Wirkung, Mähen und Wiesenpinsel nach dem Laden gleich und genau die angekündigte Menge ohne Geld und Ware, an einem Regentag kein Heu.
- **Bedienung.** `OK HEU AUS DER MAHD IM SPIEL` prüft die Vorschau am Standort der Vegetationskarte in einer Zeile, öffnet über Mehr → Rasen mähen das Mährechteck und findet nach der Rückmeldung mit etwa 5,2 kg Heu dieselbe Menge auf dem Heuboden, ohne Befund der Bedienregeln.

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Futter für die Bienen

Beim Durchspielen verhungerten Bienenvölker, ohne dass **Heute am Hof**, das Ruhefenster oder der Bienenstand vorher warnten.

#### Bienen verhungern ohne Warnung

**Befund (BP-052.01, BP-136.10).** Ein Volk zehrt in der Nacht je 1.000 Bienen 18 g, im Herbst 12 g und im Winter 35 g. Reichte der Vorrat im Stock nicht, stand erst am nächsten Morgen eine Zeile im Tagesbuch, und die Hofübersicht färbte den Stand. **Heute am Hof** und das Ruhefenster schwiegen, im Fenster und im Weltmenü führte die Ernte vor dem Füttern, und mit Honig im Honigraum ließ sich nicht füttern („Erst den Honig ernten“). Wer den Bienenstand nicht jeden Tag öffnete, verlor ein Fünftel der Bienen je Hungernacht und nach drei Nächten das Volk. Am häufigsten trifft es Völker, die im Spätherbst einziehen.

Jetzt rechnet der Hof wie die Nacht: die Zehrung gegen den Vorrat im Stock und die Tracht, die die Blüten des Tages bringen, geteilt unter allen Völkern. Reicht beides nicht, nennt **Heute am Hof** den Bienenstand vor den Beeten mit Zehrung und Vorrat, das Ruhefenster warnt und öffnet ihn mit **Bienenstand öffnen**, Fenster und Weltmenü stellen **Füttern** vorn, und Winterfutter geht dann auch mit Honig im Honigraum. Nach einer Hungernacht nennt die Zeile die Zahl der Hungernächte, vor der dritten, dass das Volk die Nacht ohne Futter nicht überlebt. An einem Flugtag mit genug Tracht bleibt alles still. Die Probe spielt ein Volk mit 12.000 Bienen und 100 g im Stock an einem Sonnentag, einem Regentag und im Winter durch, mit und ohne Futter. Ohne den Bienenstand in **Heute am Hof** scheitert sie an „Regentag mit Warnung“, ohne die Notfütterung an „Notfütterung trotz Honig“, ohne die Tracht des Tages an „Flugtag ohne Warnung“, ohne den Vorrang im Weltmenü an „Füttern führt im Weltmenü“. Im Client scheitert `OK IMKEREI SPIEL` ohne den Weg aus der Zeile ins Fenster und ohne den Vorrang im Fenster an „Füttern führt im Fenster“, ohne das Ruhefenster an „Ruhefenster nennt den Bienenstand“.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --imkerei
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-imkerei
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Tränkenwasser in der Morgenrunde

Beim Durchspielen verteilten Morgenrunde, Pflegeweg und Flächengießen auch das Wasser auf die Beete, das den Tränken der Offenställe für die Nacht fehlte.

#### Morgenrunde leert den Brunnen vor der Tränke

**Befund (BP-052.02, BP-024.02, BP-042.02).** Gießschichten des Personals und Feuchteregeln lassen das Wasser, das den Tränken der Offenställe für die Nacht fehlt, im Brunnen. Morgenrunde, Pflegeweg der Tagesplanung und das Gießen über eine gezogene Fläche verteilten dagegen alles über der Rücklage. Mit sechs trockenen Beeten, Schaf und Ziege, leerer Tränke und 20 l im Brunnen gab die Morgenrunde 18 l auf vier Beete, für die Tränke blieben 2 von 9 l.

Jetzt lassen Morgenrunde, Pflegeweg und Flächengießen dieses Wasser zusätzlich zur Rücklage im Brunnen. Beete, die nur deshalb trocken bleiben, nennen „Wasser bleibt für die Tränke“, **Teilmenge prüfen** rät, zuerst die Tränke zu füllen, die Wasserbilanz zeigt die Tränke neben der Rücklage, und das Flächengießen nennt „Wasser bleibt für die Tränke.“, wenn ohne dieses Wasser eine ganze Gabe passte. Gießideen der Tagesplanung behalten ihre Gabe. Mit voller Tränke bleibt die Runde, wie sie war. Einzelne Gaben der Hofperson und die Sparrunde der Gießroute bleiben frei. Die Probe spielt denselben Hof durch: Runde, Ideen, Flächengießen, Tränkengang und eine Nacht ohne Durst. Ohne das Zurückhalten scheitert sie an „Runde lässt das Tränkenwasser“, ohne den Abzug in den Ideen an „Ideen behalten ihre Gabe“, ohne den Abzug beim Flächengießen an „Flächengießen lässt das Tränkenwasser“, ohne den Grund an „Flächengießen nennt die Tränke als Grund“. Im Client führt `OK WEIDETIERE SPIEL` Morgenrunde und Flächengießen mit leerer Tränke durch. Ohne den Rat an **Teilmenge prüfen** scheitert er an „Morgenrunde nennt die Tränke“.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --weidetiere
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-weide
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Steuern in der Kassenprognose

Beim Durchspielen sah die Siebentageprognose die Kasse im Plus, während die Hofkasse für die Steuern des Abends einen Fehlbetrag nannte.

#### Die Prognose übersieht das Finanzamt

**Befund (BP-071.10, BP-071.08, BP-131.01).** Mit Steuerpflicht rechneten Kopf und Kassenstand der Hofkasse die Steuern des Abends ein, die Siebentageprognose im Hofbuch dagegen nicht. Nach dem Bescheid für Jahr 1 mit 214,64 € Nachzahlung an Tag 63 und 100 € in der Kasse nannte die Hofkasse einen Fehlbetrag, Prognose, Betriebsübersicht und die Wochenansicht unter **F1 → Kosten und Folgen** sahen die Kasse im Plus. Der Abgleich am nächsten Morgen zählte die gezahlte Steuer als ungeplante Ausgabe.

Jetzt lesen Hofkasse und Prognose denselben Betrag aus `Valley.TaxDueOn`: am ersten Abend jeder Jahreszeit die Vorauszahlung, solange die Steuerpflicht läuft, an ihrem Abend fällige Nachzahlungen und Zuschläge, Rückstände nur am laufenden Tag. Die Prognose führt sie unter den festen Zahlungen, zieht sie in beiden Kassenverläufen ab, nennt das Ergebnis nach Steuern wie die Betriebsrechnung und bei einem Engpass den Säumniszuschlag als Folge. Betriebsübersicht, Wochenansicht vor einer Ausgabe und Bauvergleich rechnen damit, der Abgleich zählt gezahlte Steuern zu den festen Zahlungen. Ein Bescheid oder Säumniszuschlag, der erst an einem Abend der Woche entsteht, zählt ab dem folgenden Morgen. Die Probe spielt den Hof aus dem Steuerjahreslauf: Nachzahlung an Tag 63, Fehlbetrag wie in der Hofkasse, Vorauszahlung am ersten Sommerabend, Ende der Steuerpflicht auf einer Kopie und ein Rückstand mit Zuschlag. Ohne den Steuerbetrag scheitert sie an „Nachzahlung an Tag 63“, ohne den Abzug oder das Ergebnis nach Steuern an „Kasse ohne und mit Verkauf, Ergebnis nach Steuern“, ohne die Steuerkonten im Abgleich an „Abgleich zählt die Steuer zu den festen Zahlungen“, mit dem Rückstand an jedem Tag an einer zweiten Nachzahlung, ohne die Prüfung der Steuerpflicht an „Ohne Steuerpflicht keine Vorauszahlung“ und ohne die neue Folge an „Engpass nennt den Säumniszuschlag“. Im Client öffnet `OK STEUERN FENSTER` am Fälligkeitstag die Prognose. Ohne die Steuern in der Kachel **Feste Zahlungen** scheitert er an „Prognose mit Steuern“.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --steuern
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-steuern
```

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Steuern in „Heute am Hof“

Beim Durchspielen nannte **Heute am Hof** weder Steuern, die die Kasse nicht deckt, noch die Frist der Steuererklärung.

#### „Heute am Hof“ schweigt zum Finanzamt

**Befund (BP-071.10, BP-136.10).** Für eine Kreditrate ohne Deckung führt „Heute am Hof“ zwei Tage vorher in die Hofkasse. Für die Steuern nannte die Zeile nichts: Fehlte das Geld für eine Nachzahlung oder Vorauszahlung, kam der Säumniszuschlag ohne Hinweis vor der Nacht, und eine offene Steuererklärung blieb bis zum Fristende unerwähnt. Danach schätzt das Finanzamt mit 10 % Aufschlag und Verspätungszuschlag.

Jetzt nennt die Zeile nach der Kreditrate und vor der Nachtruhe zuerst Steuern der nächsten drei Abende, die die Kasse zusammen nicht deckt, mit Betrag, Abend und Säumniszuschlag, und danach die offene Erklärung in den letzten drei Tagen ihrer Frist. Die Beträge kommen aus `Valley.TaxDueOn` wie in Hofkasse und Prognose. Die Schaltfläche öffnet die Seite **Steuern** der Hofkasse, mit offener Erklärung deren Reiter. Nach der Abgabe, nach Fristende, mit genug Geld, ohne Steuerbuch und nach der Betriebsaufgabe bleibt die Zeile beim Alltag. Die Probe spielt den Hof aus dem Steuerjahreslauf: zwölf Tage vor Fristende still, zwei Tage vorher „Steuererklärung für Jahr 1 abgeben“ mit „bis Tag 70“, am letzten Tag „heute“, nach Fristende und nach der Abgabe still. Mit 250 € deckt die Kasse die Vorauszahlung von 53,66 € und die Nachzahlung von 214,64 € einzeln, zusammen fehlen 18,30 €. Am Fälligkeitstag mit 100 € fehlen 114,64 €, nach dem Ende der Steuerpflicht bleiben offene Beträge in der Zeile. Ohne den Schritt in „Heute am Hof“ und ohne den Fristhinweis scheitert sie an „Frist der Erklärung“, mit Beträgen je Abend statt der Summe an „Vorauszahlung und Nachzahlung zusammen“, mit zwölf statt drei Tagen an „Frist noch weit“ und ohne die Prüfung der Abgabe an „Nach der Abgabe still“. Im Client folgt `OK STEUERN FENSTER` der Zeile am Fälligkeitstag bis zur Seite Steuern. Öffnet die Zeile nur die Hofkasse, scheitert er an „Heute am Hof öffnet die Steuern“.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --steuern
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-steuern
```

Windows und die persönliche Abnahme stehen aus.

### Seitenfenster ohne leeren Boden

„Hof erweitern“ ohne kaufbare Fläche endete rund 210 Punkte unter seinem Hinweis, das Beetfenster eines Gewächshausbeets zeigte „Unter Glas · kein direkter Regen“ über einem Balken ohne Zahl (BP-105.05, BP-105.06, BP-010.01).

- **Neue Regel „Leerer Fensterboden“.** `FinishPanel` misst in Proben mit `PaneFloor` die Unterkante des untersten Inhalts im offenen Seitenfenster: Zeilen, Flächen und Kästen seit `StartPanel`, deren Mitte im Fenster liegt. Endet das Fenster mehr als 90 Punkte darunter, meldet `LintFaces` „Leerer Fensterboden“ mit Ansicht und Höhe. Große Fenster, eingeklappte Seitenfenster und Balken unter 16 Punkten Höhe zählen nicht.
- **Erhebung.** Ein voller Spiellauf mit der Regel ohne Abbruch fand drei Zustände: „Hof erweitern“ ohne Auswahl und an einer Fläche ohne Verkauf mit 110 und 111 Punkten, die Regenstation ohne Station mit 132 Punkten. „Hof erweitern“ ohne freie Fläche erreicht der Lauf sonst nicht.
- **Fensterhöhen.** „Hof erweitern“ ist ohne freie Fläche 300, ohne Auswahl und an einer Fläche ohne Verkauf 400 Punkte hoch, mit Kaufangebot wie bisher 480. Die Regenstation ohne Station ist 480 statt 582 Punkte hoch, mit Station bleibt sie bei 630. Jedes dieser Fenster endet rund 30 Punkte unter seinem Inhalt.
- **Hof ohne freie Fläche.** `OK HOF` gibt jede freie Fläche dem Hof, ohne Buchung, und prüft, dass „Hof erweitern“ höchstens 60 Punkte unter dem Hinweis endet. `LoadWorld` stellt den Stand danach wieder her.
- **Bodenreserve.** Über dem Balken im Beetfenster steht auch unter Glas und bei Regen ihr Wert: „Unter Glas ohne Regen · Bodenreserve 100 %“ statt „Unter Glas · kein direkter Regen“, „Regen bewässert · Bodenreserve 63 %“ statt „Durch Regen bewässert“. `WaterSource` liefert den Text, `Held` schreibt ihn nur bei neuem Wert. `OK LESBARKEIT` prüft beide Fassungen und die Breite in 16 Punkten.
- **Gegenproben.** Mit den alten Höhen scheitert `--tal-check --tal-schalter` an „Leerer Fensterboden · land“ mit 108 bis 111 Punkten. Mit der alten Glasfassung scheitert `--tal-check --tal-lesbar` an „Wasserquelle mit Bodenreserve · Unter Glas · kein direkter Regen“. Die Erhebung mit der Regel ohne Abbruch meldete mit der alten Höhe außerdem die Regenstation ohne Station mit 132 Punkten.

Windows und die persönliche Abnahme stehen aus.

### F1 in der Ego-Ansicht

Paket 12 der Bedienung baut auf den Paketen 8 bis 11 auf, siehe [Gamepad in Werkzeugen und F1 im Betrieb](#gamepad-in-werkzeugen-und-f1-im-betrieb).

- **F1 in der Ego-Ansicht (BP-136.01).** Bisher öffnete F1 in der Ego-Ansicht ohne Fenster die ersten Schritte der Hofansicht. Jetzt hat die Ansicht ein eigenes Thema mit W, A, S und D, Mausblick, Q, E, ↑ und ↓, Links- und Rechtsklick am Fadenkreuz und dem Weg zurück über Y, F, Tab oder eine feste Ansicht. Werkzeuge ohne Fenster wie Jäten behalten ihr Thema.
- **Eintrag unter Möglichkeiten (BP-100.03).** „Ego-Ansicht“ unter Möglichkeiten am Hof wechselt mit „Zur Ego-Ansicht“ wie Taste Y in die Ansicht, auf jedem Hof. Aus der Ego-Ansicht heraus schließt der Sprung nur die Hilfe.
- **Hinweisband.** Für Einsteiger zeigt das Band über dem Hof in der Ego-Ansicht wie auf dem freien Hof Rat und Warnungen, nicht den ersten Schritt der Anleitung. Die Ego-Ansicht kann einen ganzen Spieltag dauern.
- **Kern.** `OK FENSTERHILFE` (`--fensterhilfe`) prüft Thema, Ziel und Schaltfläche der Ego-Ansicht auf beiden Ausgangshöfen, `OK WEGWEISER` (`--centre`) zählt im Sammellauf 91 Anleitungen.
- **Client.** `OK EGOMAUS` (`--tal-check --tal-egomaus`) drückt F1 im Mausblick: Die Hilfe zeigt das Thema `ego` und gibt den Zeiger frei, Esc fängt ihn wieder. Auf der Stufe Einsteiger öffnet der Hinweis im Band ein Ratthema, danach gelten wieder Mausblick und alte Stufe. `OK FENSTERHILFE 3D` (`--tal-check --tal-hilfeziele`) springt aus der Hilfe auf beiden Höfen in die Ego-Ansicht und verlässt sie wieder.
- **Gegenproben.** Ohne die neue Zuordnung in `ContextTopic` scheitern `--tal-egomaus` an „F1 erklärt die Ego-Ansicht · basics“ und `--tal-hilfeziele` an „Ego-Ansicht aus der Hilfe · basics“. Ohne die Ausnahme im Band scheitert `--tal-egomaus` an „Band in der Ego-Ansicht zeigt Rat statt Anleitung · ego“.
- **Beim Zusammenführen.** Die Wegprobe (`dotnet run --project native/Tools/Wegprobe -c Release`) kennt das Thema `ego` als neu seit 0.2.0.26.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 20 mit Räucherkammer, Landkarte, Tierwertungen und F1 in vierzehn Fenstern

[Spielcode 41b18e49fd97](https://github.com/themakina/Bloom-Prosper/commit/41b18e49fd97d8c78e7a75e1a435c826c498933fe83b6128b772c5f349823878) · [Prüfstand f94908fcf71b](https://github.com/themakina/Bloom-Prosper/commit/f94908fcf71b255f072e016b55c3c431a57e6e7bc140ec7cb95e3d699184ced8) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung20-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung20-Linux.txt 'Sammellandung 20 mit der Räucherkammer für den Fang, Wertungen für Tiere und Umland in der Hofchronik, einer Landkarte mit Nebel rings um den Hof, Fenstern ohne abgeschnittene Zeilen, Schildern in der Karte ohne Überdeckung, dem Gamepad in Werkzeugen und F1 in vierzehn Fenstern mit eigenem Thema, unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Räucherkammer und die Wertungen für Tiere und Umland aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254), die Landkarte mit Nebel aus [#253](https://github.com/themakina/Bloom-Prosper/pull/253), die Pakete 5 und 6 der Fensteroptik aus [#255](https://github.com/themakina/Bloom-Prosper/pull/255) und [#257](https://github.com/themakina/Bloom-Prosper/pull/257) und die Pakete 8 bis 11 der Bedienung aus [#256](https://github.com/themakina/Bloom-Prosper/pull/256), die mit [PR 258](https://github.com/themakina/Bloom-Prosper/pull/258) nach `main` kommen. Die Proben stehen unter [Räucherkammer für den Fang](#räucherkammer-für-den-fang), [Wertungen für Tiere und Umland](#wertungen-für-tiere-und-umland), [Landkarte mit Nebel rings um den Hof](#landkarte-mit-nebel-rings-um-den-hof), [Fenster ohne abgeschnittene Zeilen](#fenster-ohne-abgeschnittene-zeilen), [Schilder in der Karte ohne Überdeckung](#schilder-in-der-karte-ohne-überdeckung), [Gamepad in Werkzeugen und F1 im Betrieb](#gamepad-in-werkzeugen-und-f1-im-betrieb), [F1 erklärt Wetterstation, Regenmesser, Bodenarten und Ortsentwicklung](#f1-erklärt-wetterstation-regenmesser-bodenarten-und-ortsentwicklung) und [F1 erklärt Mischkultur und Sitzplatzberatung](#f1-erklärt-mischkultur-und-sitzplatzberatung). Die Einzelläufe `Raeucherkammer-Linux.txt`, `Tierwertungen-Linux.txt`, `Landkarte-Linux.txt`, `Fensteroptik5-Linux.txt`, `Fensteroptik6-Linux.txt`, `Hilfe-Wetter-Boden-Viertel-Linux.txt` und `Hilfe-Mischkultur-Sitzplatz-Linux.txt` und der gemeinsame Lauf der Bedienung `Bedienung-Pakete8bis11-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Beim Zusammenführen kam die Landkarte aus [#253](https://github.com/themakina/Bloom-Prosper/pull/253) als siebtes Fenster mit eigenem Hilfethema, [#256](https://github.com/themakina/Bloom-Prosper/pull/256) zählte ohne sie dreizehn. Im Spielcode dieses Laufs erklärt F1 vierzehn Fenster mit eigenem Thema: Die Landkarte steht in der Zuordnung von `GuideSheet`, ihr Ziel `ShowLandMap` neben den übrigen Zielen unter **Möglichkeiten am Hof** und in den Listen von `OK FENSTERHILFE` und `OK FENSTERHILFE 3D`, die 28 Aufrufe aus der Hilfe zählt. Die [Wegprobe](../../native/Tools/Wegprobe/Program.cs) kennt neben den sieben Themen aus #256 auch `smoke` aus [#254](https://github.com/themakina/Bloom-Prosper/pull/254) und `karte` als neu seit 0.2.0.26, die historischen Prüfsummen bleiben unverändert.

Die Regel „Zeile gekürzt“ aus [#255](https://github.com/themakina/Bloom-Prosper/pull/255) und die ausweichenden Schilder aus [#257](https://github.com/themakina/Bloom-Prosper/pull/257) laufen jetzt auch in den Fenstern der Räucherkammer und der Landkarte, die ohne sie entstanden. `OK RÄUCHERKAMMER IM SPIEL` und `OK LANDKARTE IM SPIEL` bleiben ohne Befund.

Der Lauf hat 1377 OK-Zeilen, zwölf mehr als die [Sammellandung 19 mit Testnachweis, Gläsern vom Talbach, Tränken und Fensterhilfe](#sammellandung-19-mit-testnachweis-gläsern-vom-talbach-tränken-und-fensterhilfe) mit 1365. Neu sind `OK RÄUCHERGANG`, `OK RÄUCHERWAREN`, `OK RÄUCHERKAMMER IM SPIELSTAND`, `OK RÄUCHERKARTEN`, `OK TESTNACHWEIS RÄUCHERKAMMER`, `OK RÄUCHERKAMMER IM PREISSCHUTZ` und `OK RÄUCHERKAMMER IM SPIEL`, dazu `OK WERTUNGEN FÜR TIERE UND UMLAND` und `OK WERTUNGEN DER TIERE IM SPIEL` sowie `OK LANDKARTE`, `OK LANDKARTE IM PREISSCHUTZ` und `OK LANDKARTE IM SPIEL`. `OK FENSTERHILFE` und `OK FENSTERHILFE 3D` prüfen vierzehn statt sechs Fenster, `OK UMLAND` nennt den Wanderweg am Nordrand, `OK PERSONEN` zählt 11 Schilder in der Karte ohne Überdeckung, `OK EGOPAD` das Fadenkreuz neben den Werkzeugen und `OK LESBARKEIT` die Packungsangabe und die gezählte Namensliste. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 124 statt 120 Erzeugnisse in der Schauordnung, 1163 statt 1158 Karten im Katalog, 90 statt 81 Anleitungen im Wegweiser und 180 statt 162 Einstiege mit 259 statt 232 gesperrten Schaltflächen in `OK HILFEZIELE`.

### Räucherkammer für den Fang

Neu in BP-047.13: Eine eigene Räucherkammer für 145 € räuchert bis zu sechs frische Karpfen, Schleien, Bachforellen oder Flussbarsche einer Art und Güte zu Räucherfisch mit zehn Tagen Frist. Die Buchenspäne kosten 0,45 € je Fisch und werden erst an der Kammer bezahlt.

- **Räuchergang.** `OK RÄUCHERGANG` baut die Kammer für 145 €, prüft sechs Sperren in Vorschau und Auftrag, fängt am Dorfsee einen Karpfen und räuchert ihn. Die Späne werden erst an der Kammer bezahlt, die Kosten des Fangs gehen auf den Räucherkarpfen über, nach dem Laden ist der Stand gleich, und der Räucherkarpfen wird am Markt verkauft.
- **Vier Waren.** `OK RÄUCHERWAREN` räuchert Schleie, Bachforelle und Flussbarsch über das Weltmenü in der Güte, von der die meisten Fische im Haus liegen, und verkauft alle drei. Über zehn Nächte mit Laden verdirbt frischer Fisch nach zwei Nächten, Räucherfisch erst nach zehn.
- **Spielstand.** `OK RÄUCHERKAMMER IM SPIELSTAND` lehnt zehn manipulierte Spielstände ab, sperrt den Abbau während des Gangs und prüft die Zeit vor Mitternacht und das Geld bis zum Cent. `OK RÄUCHERKAMMER IM PREISSCHUTZ` prüft vier Vorschauen ohne Wirkung und drei Gänge nach dem Laden.
- **Katalog.** `OK RÄUCHERKARTEN` prüft Bau und vier Waren mit Herkunft, Abnehmer, Preis und Frist, den Hofrat mit und ohne Kammer, Hofausbau und Wegweiser. `OK TESTNACHWEIS RÄUCHERKAMMER` verbindet fünf Katalogkarten mit der Probe.
- **Bedienung.** `OK RÄUCHERKAMMER IM SPIEL` plant die Kammer über den Hofrat, zeigt ohne Fisch den Weg zum Dorfsee, räuchert einen Karpfen im Fenster und eine Bachforelle über das Weltmenü und findet die Kammer über F1, Objekthilfe, Hofübersicht und Hofsuche, ohne Befund der Bedienregeln.

Windows und die persönliche Abnahme stehen aus.

### Wertungen für Tiere und Umland

Neu in BP-094.16: Die Hofchronik zählt geerntete Gläser Honig, geschorene Wolle, gemolkene Milch und Streifzüge ins Umland, je mit drei Stufen. Zusammen sind es 138 Auszeichnungen in 39 Wertungen und höchstens 453 Punkte Ansehen.

- **Vier Wertungen.** `OK WERTUNGEN FÜR TIERE UND UMLAND` erntet am eigenen Bienenstand 6 Gläser Honig, schert 6 Portionen Wolle, melkt 4 Liter Milch und geht einmal in den Talwald. Die ersten Stufen Erster Honig, Erste Schur, Erste Milch und Aufbruch ins Umland stehen mit Tag und Beleg in der Hofchronik und als Auszeichnung in der Hofpost. Abgabe des Volks und Abbau des Stands nehmen weder Zähler noch Ansehen zurück, nach dem Laden ist der Stand gleich.
- **Ältere Spielstände.** Ein Spielstand der Fassung davor kennt 126 Auszeichnungen. Beim Laden bekommt er die vier erreichten Stufen ohne Meldung mit dem Tag des Ladens nachgetragen.
- **Bedienung.** `OK WERTUNGEN DER TIERE IM SPIEL` erntet im Spiel Honig, öffnet über die Karte der Hofpost die Hofchronik bei der Imkerei auf der zweiten Seite der Wertungen und blättert zur dritten Seite mit Schäferei, Ziegenhaltung und Streifzügen, ohne Befund der Bedienregeln.

Windows und die persönliche Abnahme stehen aus.

### Landkarte mit Nebel rings um den Hof

Neu in BP-012.01: Rings um den Hof liegt die Gegend in Gebieten zu 72 × 72 m im Nebel. Ein Streifzug deckt ein Gebiet am Rand des Bekannten auf. Landschaft, Flurname, Ort und Funde folgen fest aus Startwert und Lage, der Spielstand hält nur das Erkundete fest.

- **Gegend und Nebel.** `OK LANDKARTE` prüft acht Landschaften und 16 Orte mit fester Wahl je Startwert und Anteilen je Landschaft. Hof, Dorf und die drei Orte am Wanderweg sind von Beginn an bekannt, die Gebiete daneben zeigen ihre Landschaft, dahinter liegt Nebel.
- **Erkunden.** Der erste Gang führt in das Gebiet −1,0 westlich des Hofs, den Heckenhang Hirschbühl, und bringt zwei Funde, mit Speichern unterwegs. Jedes Gebiet einmal am Tag, das zweite Gebiet dahinter dauert doppelt so lange, die Wiederkehr endet am Vorrat der Jahreszeit. Eine Kette nach Westen reicht 10 Gebiete weit, dann sperrt die Dämmerung. Ein Aussichtspunkt im Gebiet 3,5 überblickt drei Gebiete in jede Richtung. Unterwegs werden 10 weitere Aufträge abgewiesen, ein älterer Spielstand lädt, 15 falsche Speicherteile werden abgelehnt.
- **Preisschutz.** `OK LANDKARTE IM PREISSCHUTZ` prüft vier Vorschauen ohne Wirkung und einen Gang ins Gebiet nach dem Laden. Der Gang kostet nichts, die Ware stammt nur aus den festen Funden, ein zweiter Gang am selben Tag wird abgewiesen.
- **Bedienung.** `OK LANDKARTE IM SPIEL` öffnet die Landkarte über Kartenmenü, Hofsuche und Umland, zoomt über sechs Stufen und das Mausrad, verschiebt die Karte und holt sie zum Hof zurück. Hof, Talwald und Dorf führen auf ihre eigenen Wege, Gebiete im Nebel sind gesperrt. Der Gang startet im Fenster, am Ausgang steht ein Schild zur Landkarte, die Figur ist unterwegs ausgeblendet und kommt nach dem Laden mit ihren Funden zurück. 275 Bedienflächen ohne Überlagerung, die Texte passen in jeder Jahreszeit.
- **Hilfe.** `OK FENSTERHILFE` prüft das Thema **Gegend erkunden** mit eigenem Ziel, unter **Möglichkeiten am Hof** öffnet der Eintrag die Landkarte. `OK FENSTERHILFE 3D` öffnet das Thema mit F1 im Fenster Landkarte, auf zwei Höfen mit zwei Schrift- und Fenstergrößen.

Windows und die persönliche Abnahme stehen aus.

### Fenster ohne abgeschnittene Zeilen

Beim Durchspielen endeten Zeilen in vielen Fenstern mit „…“. Ein voller Spiellauf mit Aufrufort fand 20 Stellen in elf Ansichten, 14 gekürzte Meldungen, die Hofpost-Karte und Schilder an Handgriffen (BP-105.05, BP-105.06, BP-047.06).

- **Neue Regel „Zeile gekürzt“.** `Write` merkt jede Zeile von `T`, die auch in 13 Punkten nicht passt und mit „…“ endet. `LintFaces` meldet sie im offenen Fenster und in seiner Meldung mit Ansicht und vollem Text. Hofansicht, Weltmenü und Zeigerschicht bleiben wie bei den übrigen Textregeln außen vor.
- **Drei Hilfen in `TextFlow.cs`.** `Twofold` schreibt eine Zeile und bricht erst um, wenn der Text auch in 13 Punkten nicht passt. `Listed` nennt so viele Namen, wie in die Zeile passen, und zählt den Rest, etwa „und 7 weitere“. `Gist` endet am letzten ganzen Satz oder vor dem letzten „·“ und zeigt den vollen Text am Zeiger. Beide merken ihr Ergebnis je Text und Breite, im Zeichenweg entsteht kein neuer Speicher.
- **Fensterstellen.** Land kaufen nennt „+50 % für 1 Zukauf“. Schilder an Bauplatz und Handgriffen wachsen mit ihrem Text bis 560 Pixel. Der Rat am freien Beet und der Hinweis zum Weg nutzen bei Enge zwei Zeilen. Hofbuch, Ortskarte, Saatgutbank, Hofatlas, Talpuls, Tagesplan und lange Treffer der Hofsuche zeigen eine Kurzfassung, Dorfschau und Schwerpunkte zählen weitere Waren. Die Hofsuche hat kürzere Unterzeilen, entfallene Wörter stehen bei den Suchbegriffen, die Treffer bleiben gleich. Börse und Personal schreiben ihren Leerlauf in zwei Zeilen. Der Hühnerstall nennt „Feld 1 · Tränke“, die Ortskarte Gemeindeland kurz „Gemeinde“, eine lernfreudige Person „Doppelte Erfahrung, Fortbildung einen Tag kürzer.“
- **Meldungen, Hofpost und Sitzplatz.** Lange Meldungen stehen in zwei Zeilen. Die Hofpost-Karte bricht einen langen Grund um und wächst dafür um eine Zeile. Der Sitzplatz ohne Vorschlag zeigt **Pflegeleicht vorschlagen** und **Abbrechen** direkt unter dem Hinweis und endet darunter statt über einer leeren Fläche.
- **Laub am Teich.** `PondCare.Kilos` schreibt über `Measures.Weight` wie die Ställe: „350 g“ statt „0,35 kg“, „1,2 kg“ statt „1,23 kg“. `OK TEICHLAUB` prüft vier Werte.
- **Lesbarkeit.** `OK LESBARKEIT` prüft die Kurzfassung am Satzende und vor dem Trenner sowie eine Namensliste mit gezähltem Rest.
- **Gegenproben.** Mit der Regel und ohne die Behebungen scheitert `--tal-check --tal-schalter` an elf gekürzten Zeilen im Hofatlas, in den Schwerpunkten der Hofchronik und im Personal. Mit einzeiliger Meldung scheitert der volle Clientlauf in der Steuerprobe an „Zeile gekürzt · ledger · Steuerpflicht beendet …“. Mit dem alten `PondCare.Kilos` scheitert die Teichprobe an „Laubgewicht ruhig wie in den Ställen“.

Windows und die persönliche Abnahme stehen aus.

### Schilder in der Karte ohne Überdeckung

In der Karte lag „Auengrund · Markt“ über dem Ortsschild „Auengrund“ und der Name der Hofperson über „Mein Hof“. Die Artikelkarte im Fachmarkt rundete einen Saatbeutel auf „0,04 kg · 0,11 l“, und **Zeigen** trug an drei Fenstern den Pfeil ↗, obwohl nur die Kamera wandert (BP-134.04, BP-065.17, BP-103.14, BP-103.17, BP-088.01).

- **Schilder weichen einander aus.** `Marks` leert zu Beginn jedes Bildes die Liste `worldPlates`. Marken, Namen und Ortsschilder tragen sich dort mit ihrer Fläche ein. `SettlePlate` rückt ein Namensschild, das einen früheren Namen, das Marktschild oder eine Marke der Handgriffe berührt, auf derselben Höhe daneben. `PlaceMarks` zeichnet „Mein Hof“, das Dorf und Bodenpreise zuletzt, bei Bedarf unter dem Anker, sonst nicht. Außerhalb des Landkaufs nennt nur das Marktschild das Dorf. `Leader` setzt die Linie zur Figur über fremden Schildern aus.
- **Packungsangabe.** `PackMeasure` schreibt Mengen unter 1.000 in Gramm und Millilitern, darüber in Kilogramm und Litern wie Wagen und Korb: „35 g · 105 ml je Packung“ statt „0,04 kg · 0,11 l“. `OK LESBARKEIT` prüft Saatbeutel und Kompost.
- **Zeigen als Platte.** An Regenmesser, Wetterstation und Dorfkalender ist **Zeigen** eine Platte wie **Vorige** und **Nächste**. `OK REGENMESSER FENSTER`, `OK WETTERSTATION FENSTER` und `OK DORFFEST` prüfen die Rolle der Fläche.
- **Karte.** `OK PERSONEN` stellt Hofperson und Mira an die Mitte des eigenen Grundstücks, öffnet die Karte und prüft, dass sich keine zwei Namen oder Ortsschilder berühren, dass „Mein Hof“ steht, das Dorf nur am Marktschild heißt und das Schild der Hofperson über ihr bleibt.
- **Gegenproben.** Ohne Ausweichen scheitert `--tal-check --tal-welt` an „Schilder in der Karte · Schilder überdecken sich · Mila / Mira“. Mit **Zeigen** als Verweis scheitert `--tal-check --tal-regenschatten` an „Zu den Regenmessern · Zeigen ist eine Platte wie Vorige und Nächste“. Mit der alten Packungsformel scheitert `--tal-check --tal-lesbar` an „Packungsangabe · 0,04 kg   ·   0,11 l je Packung“.

Windows und die persönliche Abnahme stehen aus.

### Gamepad in Werkzeugen und F1 im Betrieb

Neu in BP-100.08 und BP-136.01: Das Gamepad bedient auch Werkzeuge mit Seitenfenster, und F1 erklärt im Fenster „Dein Betrieb“ die Betriebsübersicht. Die übrigen Fenster der Pakete 8 und 9 stehen unter [F1 erklärt Wetterstation, Regenmesser, Bodenarten und Ortsentwicklung](#f1-erklärt-wetterstation-regenmesser-bodenarten-und-ortsentwicklung) und [F1 erklärt Mischkultur und Sitzplatzberatung](#f1-erklärt-mischkultur-und-sitzplatzberatung).

- **Gamepad in Werkzeugen (BP-100.08).** Bisher bedienten A und das Steuerkreuz bei jedem offenen Fenster nur die Schaltflächen, Beete, Saatgut, Gießen und Bauen gingen nur mit der Maus. Jetzt bleibt neben dem Seitenfenster eines Werkzeugs das Fadenkreuz, solange das Fenster die Bildmitte frei lässt, und A klickt dort. Gehalten zieht A wie die Maustaste: Die Kamera nimmt die Sticks weiter an, der Strich folgt je Bild der Bildmitte. LB dreht wie R, RB bestätigt wie Enter, B verwirft den Entwurf. Neben Fenstern ohne Werkzeug wie dem Talboten wählt A weiter die Schaltflächen.
- **F1 im Betrieb (BP-136.01).** Bisher erklärte F1 im Fenster „Dein Betrieb“ (Taste K) den Arbeitsplan mit Aufträgen und Warteschlange. Jetzt hat die Betriebsübersicht ein eigenes Thema zu „Betriebsbereiche“, „Ansehen“, „Öffnen“ und „Heute im Blick“ und den Eintrag „Betrieb im Überblick“ unter Möglichkeiten am Hof. `OK FENSTERHILFE` (`--fensterhilfe`) und `OK FENSTERHILFE 3D` (`--tal-check --tal-hilfeziele`) prüfen mit der Landkarte vierzehn Fenster, der Client auch den Weg über die Taste des Betriebs und F1.
- **Client.** `OK EGOPAD` (`--tal-check --tal-egopad`) wählt „Beete“ nur mit Start, Steuerkreuz und A, zeigt mit dem Stick das Fadenkreuz neben dem Beetfenster, malt mit gehaltenem A bei bewegter Kamera ein Beet und legt es mit RB an. Der Strich ist so lang wie die Kamerafahrt. B verwirft einen zweiten Entwurf, neben Saatgut, Gießen und Bauen erscheint das Fadenkreuz ebenso, LB dreht den Bauentwurf, neben dem Talboten wählt A die Schaltflächen. Die Gamepadseite der Tastenübersicht hat elf Zeilen.
- **Gegenproben.** Mit dem alten Kamerastopp beim Ziehen, mit A nur ohne Fenster oder ohne `PadFollow` scheitert der Strich, ohne RB bleibt das Beet ungebaut, ohne LB bleibt der Bauentwurf ungedreht, mit Fadenkreuz neben jedem Seitenfenster scheitert die Probe am Talboten. Mit der alten Zuordnung des Betriebs scheitert die Clientprobe an „F1 im Fenster farm · work“.
- **Beim Zusammenführen.** Die Wegprobe (`dotnet run --project native/Tools/Wegprobe -c Release`) kennt die sieben neuen Hilfethemen `mixed`, `retreat`, `sky`, `rain`, `bodenart`, `settlement` und `farm` als neu seit 0.2.0.26.

Windows und die persönliche Abnahme stehen aus.

### F1 erklärt Wetterstation, Regenmesser, Bodenarten und Ortsentwicklung

F1 und das Hilfeband erklärten in der **Wetterstation** und bei den **Regenmessern** bisher den Talboten, in den **Bodenarten** das Gießen und in der **Ortsentwicklung** die Dorfanfragen. Jedes der vier Fenster hat jetzt ein eigenes Thema in `Wegweiser.psv` mit den Schritten aus dem Fenster und seinen Grenzen. Unter **Möglichkeiten am Hof** öffnen **Wetter am Hof messen**, **Regenschatten messen**, **Boden der Beete vergleichen** und **Zuzug ins Marktviertel** die Fenster. Ohne eigenes Freilandbeet nennt der Eintrag der Bodenarten „Lege zuerst ein Beet im Freiland an.“ und führt wie bei der Mischkultur zur Beetplanung. Das Thema der Bodenarten heißt `bodenart`, weil `soil` im Wasserbuch die Salzbelastung erklärt.

- **Kern.** `OK FENSTERHILFE` (`--fensterhilfe`) prüft Thema und Ziel von Wetterstation, Regenmessern und Ortsentwicklung auf der älteren Ortsanlage und dem neuen Hof, die Bodenarten auf einem Hof ohne Beet mit dem Sperrgrund und nach dem ersten Beet mit genau diesem Beet in der Liste. `OK WEGWEISER` (`--centre`) zählt im Sammellauf 90 Anleitungen.
- **Client.** `OK FENSTERHILFE 3D` (`--tal-check --tal-hilfeziele`) springt aus der Hilfe in alle Fenster mit eigenem Thema und drückt dort F1, auf dem Neustart führen Mischkultur und Bodenarten zur Beetplanung. Am frisch gegrabenen Beet öffnet der Eintrag die Bodenarten mit diesem Beet. `OK HILFEZIELE` zählt im Sammellauf 180 Einstiege und 90 Anleitungen ohne Regelbefund. Die Proben der vier Fenster (`--tal-wetterstation`, `--tal-regenschatten`, `--tal-bentonit` und `--tal-halle`) drücken F1 im Fenster, das sie über ihren gewohnten Einstieg öffnen, und schließen mit Escape nur die Hilfe.
- **Gegenproben.** Mit der alten Zuordnung in `GuideSheet.ContextTopic` scheitert `--tal-wetterstation` an „Hilfe zur Wetterstation · paper“ und `--tal-bentonit` an „Hilfe zu den Bodenarten · water“. Ohne die Sperre der Bodenarten scheitert die Kernprobe an „Bodenarten ohne Beet“.

Windows und die persönliche Abnahme stehen aus.

### F1 erklärt Mischkultur und Sitzplatzberatung

In der **Mischkultur** und in der **Sitzplatzberatung** öffneten F1 und das Hilfeband bisher die allgemeine Hilfe. Beide Fenster haben jetzt ein gleichnamiges Thema in `Wegweiser.psv` mit den Schritten aus dem Fenster und ihren Grenzen. Unter **Möglichkeiten am Hof** öffnet **Beet in Bereiche teilen** die Mischkultur am ersten leeren eigenen Beet. Ohne ein solches Beet nennt der Eintrag den Grund und führt zur Beetplanung. **Sitzplatz vorschlagen lassen** öffnet die Beratung wie **Sitzplatz gestalten** in der Bauplanung. Beim Rundgang durch die Hilfe fiel auf, dass **Vorige Lage** und **Weitere Lage** in der Beratung gesperrt ohne Grund dastanden. Jetzt nennen sie „Du siehst bereits die erste Lage.“ und „Die Beratung zeigt höchstens drei Lagen.“.

- **Kern.** `OK FENSTERHILFE` (`--fensterhilfe`) prüft zusätzlich beide Themen, die Mischkultur auf einem Hof ohne Beet mit „Lege zuerst ein Beet an.“, am frisch gegrabenen Beet mit genau diesem Ziel und nach der Aussaat mit „Alle eigenen Beete sind bepflanzt. Teile ein Beet nach der Ernte oder lege ein neues an.“ sowie die Sitzplatzberatung auf jedem Hof.
- **Client.** `OK FENSTERHILFE 3D` (`--tal-check --tal-hilfeziele`) springt aus der Hilfe auch in die Sitzplatzberatung, auf Höfen ohne leeres Beet zur Beetplanung und an einem frisch gegrabenen Beet in die Mischkultur. F1 öffnet dort jeweils das Thema des Fensters. `OK HILFEZIELE` zählt im Sammellauf 180 Einstiege und 90 Anleitungen ohne Regelbefund. `OK TERRASSENRÜCKWEG 3D` (`--tal-check --tal-freibau`) und im Einzellauf mit Zusatzprobe `OK MISCHBEET` (`--tal-bench --tal-regen`) drücken F1 im Fenster, das sie über **Sitzplatz gestalten** und **Mischkultur** öffnen, und schließen mit Escape nur die Hilfe.
- **Gegenproben.** Ohne die Zuordnung in `GuideSheet.ContextTopic` scheitert die Clientprobe an „F1 im Fenster retreat · basics“. Ohne die Sperre der Mischkultur scheitert die Kernprobe an „Hof ohne Beet“. Ohne Grund an den gesperrten Lagen scheitert sie an „retreat · leerer Grund · Vorige Lage“.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 19 mit Testnachweis, Gläsern vom Talbach, Tränken und Fensterhilfe

[Spielcode e2edadfc3981](https://github.com/themakina/Bloom-Prosper/commit/e2edadfc398133813e0a84a85b37046881d0d5aaacc3631e92f937627c807160) · [Prüfstand fcaf53b44576](https://github.com/themakina/Bloom-Prosper/commit/fcaf53b445760a01869d8d2b56dce119af5589a130aab879e5912c1020f8baaa) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung19-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung19-Linux.txt 'Sammellandung 19 mit dem Testnachweis für Bienenstand, Wiesenblumen, Wiesenstrauß und Angel, Gläsern aus dem Fang am Talbach, ruhigen Gewichten in den Ställen und einer Zonenauswahl ohne gesperrte Platten, Wasser für die Tränken beim Durchspielen (Offenstall warnt in Fenster und Hofübersicht nach derselben Rechnung wie der Stallhinweis), einem Lernweg mit bestellten Beeten und F1 in den Fenstern seit 1.6 (Umland-Hilfe auch für den Talhang), unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft den Testnachweis und die Gläser vom Talbach aus [#246](https://github.com/themakina/Bloom-Prosper/pull/246), das Paket 4 der Fensteroptik aus [#249](https://github.com/themakina/Bloom-Prosper/pull/249), das Paket 3 der Spiellogik aus [#250](https://github.com/themakina/Bloom-Prosper/pull/250) und die Pakete 6 und 7 der Bedienung aus [#251](https://github.com/themakina/Bloom-Prosper/pull/251), die mit [PR 252](https://github.com/themakina/Bloom-Prosper/pull/252) nach `main` kommen. Die Proben stehen unter [Testnachweis für Bienenstand, Wiesenblumen, Wiesenstrauß und Angel](#testnachweis-für-bienenstand-wiesenblumen-wiesenstrauß-und-angel), [Gläser aus den Fischen vom Talbach](#gläser-aus-den-fischen-vom-talbach), [Ruhige Gewichte in den Ställen und eine Zonenauswahl ohne gesperrte Platten](#ruhige-gewichte-in-den-ställen-und-eine-zonenauswahl-ohne-gesperrte-platten), [Spiellogik beim Durchspielen mit Wasser für die Tränken](#spiellogik-beim-durchspielen-mit-wasser-für-die-tränken), [Lernweg geht mit bestellten Beeten zur Aussaat](#lernweg-geht-mit-bestellten-beeten-zur-aussaat) und [F1 erklärt die Fenster seit 1.6](#f1-erklärt-die-fenster-seit-16). Die Einzelläufe `Katalognachweis-Linux.txt`, `Talbachkueche-Linux.txt`, `Fensteroptik4-Linux.txt`, `Spiellogik3-Linux.txt`, `Lernweg-Beete-Linux.txt` und `Fensterhilfe-Linux.txt` und der gemeinsame Lauf der Bedienung `Bedienung-Pakete67-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Beim Zusammenführen warnte der Offenstall nach zwei Regeln. Der Kopfzustand aus [#249](https://github.com/themakina/Bloom-Prosper/pull/249) verglich die Tränke mit dem gewöhnlichen Bedarf der Tiere, Stallhinweis und **Heute am Hof** aus [#250](https://github.com/themakina/Bloom-Prosper/pull/250) rechnen mit dem Höchstbedarf der Nacht: an sonnigen Sommertagen ein Liter mehr je Tier, an Regentagen mit den 8 l, die der Regen nachfüllt. An heißen Tagen schwieg das Fenster, während der Stallhinweis warnte, an Regentagen warnte es allein. Im Spielcode dieses Laufs rechnen Kopfzustand, Kurzzustand der Hofübersicht, Tränkenbalken, Hinweis und Haupthandlung des Fensters wie der Stallhinweis, der Balken nennt den Bedarf für heute Nacht (BP-052.02). `OK WEIDETIERE SPIEL` stellt ohne Bild dazwischen einen sonnigen Sommertag und einen Regentag ein, mit der alten Regel scheitert die Probe an „Sommerhitze und Regen in Fenster, Hofübersicht und Stallhinweis“.

Das Hilfethema Umland aus [#251](https://github.com/themakina/Bloom-Prosper/pull/251) kannte nur Wald und Bach, der Talhang kam mit der Sammellandung 18. Es nennt jetzt auch den Hang (BP-136.01). `OK FENSTERHILFE` prüft Wald, Bach und Hang, ohne „Hang“ scheitert die Probe an „Umland-Hilfe kennt Wald, Bach und Hang“.

Die Wegprobe verglich die sechs neuen Hilfeeinträge aus [#251](https://github.com/themakina/Bloom-Prosper/pull/251) mit der Prüfsummenreihe von 0.2.0.26 und brach bei Seed-263 ab, daran war auch die Linux-Prüfung von #251 gescheitert. Wie Bienenstand und Offenstall stehen Talgeschichte, Dorfkalender, Freunde im Dorf, Börse, Nachbarhöfe und Umland jetzt unter den Bereichen nach den Referenzen. Die [Wegprobe](../../native/Tools/Wegprobe/Program.cs) vergleicht 1.863 Hilfseinträge auf 23 Höfen vor und nach dem Laden, die historischen Prüfsummen bleiben unverändert.

Der Lauf hat 1365 OK-Zeilen, fünf mehr als die [Sammellandung 18 mit ruhigen Fenstern und dem Talhang](#sammellandung-18-mit-ruhigen-fenstern-und-dem-talhang) mit 1360. Neu sind `OK TESTNACHWEIS IMKEREI` und `OK TESTNACHWEIS WIESE`, die Zeile `OK Weidetiere · Tränke vor den Beeten` und `OK FENSTERHILFE` mit `OK FENSTERHILFE 3D`. `OK TESTNACHWEIS TEICH` zählt die Angel mit, `OK TESTNACHWEIS UMLAND` und `OK WILDKÜCHE` die Gläser vom Talbach, `OK WEIDETIERE SPIEL` prüft den Stallhinweis, den leeren Misthaufen und das Wasser bei Sommerhitze und Regen, `OK RUHIGE FENSTER` die Zonenauswahl ohne gesperrte Platten und `OK HOFAUFBAU` den Lernweg mit bestellten Beeten. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 120 statt 118 Erzeugnisse in der Schauordnung, 1158 statt 1154 Karten im Katalog, 81 statt 75 Anleitungen im Wegweiser und 162 statt 150 Einstiege mit 232 statt 240 gesperrten Schaltflächen in `OK HILFEZIELE`.

### Testnachweis für Bienenstand, Wiesenblumen, Wiesenstrauß und Angel

Neu in BP-115.07: Bienenstand, Wiesenblumen, Wiesenstrauß und Angel waren die letzten spielbaren Karten ohne Testnachweis. Ihre Proben melden sie jetzt an den Katalog zurück.

- **Imkerei.** Die Imkereiprobe meldet Bienenstand und Bienenvolk nach Bau, Kauf und Laden, Honig und Wachs nach Ernte, Heimweg mit Laden und Angebot am Dorfmarkt, Stabkerze und Kerzenrezept nach Ziehen, Laden und Verkauf. `OK TESTNACHWEIS IMKEREI` vergleicht die sechs Karten in beiden Richtungen.
- **Wiese.** Die Schnittblumenprobe schneidet Wiesenblumen, bindet einen Wiesenstrauß und verkauft ihn am Hofstand, jeder Schritt nach dem Laden gleich. `OK TESTNACHWEIS WIESE` vergleicht beide Karten. Der Kurzlauf `--preisschutz` startet dieselbe Wiesenprobe ohne diesen Vergleich.
- **Angel.** Die Teichprobe kauft die Angel einmal, lehnt einen zweiten Kauf und das Angeln ohne Angel ab und fängt danach am Dorfsee. `OK TESTNACHWEIS TEICH` zählt die Angel mit.

Mit den Gläsern vom Talbach tragen alle 675 spielbaren Karten im Hofatlas die Stufe „Getestet“.

Windows und die persönliche Abnahme stehen aus.

### Gläser aus den Fischen vom Talbach

Neu in BP-093.02: Aus dem Fang am Talbach kocht die Hofküche zwei Gläser, Forellencreme im Sommer und sauren Barsch im Herbst. Sie laufen über die Wildküche, die Proben des Umlands prüfen sie mit.

- **Zwei Gläser vom Bach.** `OK WILDKÜCHE` setzt im Sommer Forellencreme aus einer Bachforelle und im Herbst sauren Barsch aus zwei Flussbarschen derselben Güte an. Fehlt der Fang, geht die Probe am nächsten Morgen mit Angel und Tageskarte an den Bach. Jedes Glas wird nach dem Laden abgeholt und am Dorfmarkt verkauft, Zutat, Kosten, Wasser und Frist sind je Glas einmal gebucht.
- **Katalog.** `OK TESTNACHWEIS UMLAND` verbindet 32 Katalogkarten mit der Probe, darunter Rezept und Glas der beiden Fischgläser.
- **Bedienung.** `OK UMLAND IM SPIEL` blättert in der Hofküche durch fünf Seiten des Reiters **Umland**, die letzte zeigt Forellencreme und sauren Barsch ohne Befund der Bedienregeln.

Windows und die persönliche Abnahme stehen aus.

### Ruhige Gewichte in den Ställen und eine Zonenauswahl ohne gesperrte Platten

Beim Durchspielen zeigten Offenstall und Hühnerstall Gewichte mit bis zu drei Nachkommastellen, der Offenstall warnte im Fenster anders als in der Hofübersicht, und das Zonenfenster stand ohne markierte Beete voller gesperrter Platten (BP-105.05, BP-105.06, BP-052.02, BP-053.01).

- **Eine Schreibweise für Gewichte.** `Measures.Weight` zeigt unter einem Kilogramm zehn Gramm, darüber hundert Gramm, und rundet ab, damit keine Anzeige mehr verspricht als vorhanden ist. `Apiary.Weight` und `Pasture.Weight` rufen sie, der Hühnerstall nutzt sie für Kot und Mist der Einstreu. Aus „Vlies 0,42 kg“ wird „Vlies 420 g“, aus „37,856 kg“ Heu „37,8 kg“. Das Euter steht auf 0,1 l. Futtermengen am Automaten bleiben grammgenau. `OK Weidetiere · Weide vor Heu` prüft 0, 420, 37.850 und 1.234.567 Gramm sowie die 4 kg der Kompostschwelle.
- **Offenstall warnt gleich.** Der Kopfzustand im Fenster stand bei verschmutzter Einstreu oder zu wenig Wasser für die Nacht in Grün, während die Zeile der Hofübersicht schon warnte. Beide fragen jetzt `FoldAlarm` und zeigen Ocker. Ein leerer Misthaufen heißt „Haufen leer“ statt „0 kg reif von 0 kg“, die Bienen nennen bei einem Punkt „+1 Punkt“. `OK WEIDETIERE SPIEL` prüft den leeren Haufen ohne Warnung, die Warnung bei verschmutzter Einstreu ohne Hunger und Durst und den Haufen nach dem Ausmisten. „+1 Punkt“ hat keine eigene Probe, die Imkereiproben laufen unverändert.
- **Zonenauswahl ohne Sperrwand.** Ohne markierte Beete und ohne gewählte Zone zeigt das Zonenfenster statt fünf Aufträgen, **Anzeigen**, **Morgenrunde**, **Gruppierung auflösen** und der Blätterknöpfe einen Absatz zum ersten Schritt und darunter **Alle reifen** und **Alle trockenen**. Ohne gespeicherte Zone steht „Keine Zone gespeichert“ an der Stelle von **Vorige** und **Nächste**. Gesperrt bleibt nur **Zone speichern** mit seinem Grund. Sobald ein Beet markiert ist, steht das Fenster wie bisher. `OK RUHIGE FENSTER` prüft die leere Auswahl. Die Aufträge mit markierten Beeten bedienen weiter die Proben zu Kohlpause, Morgenrunde und Spielablauf.
- **Gegenproben.** Ohne den Leerlauf des Zonenfensters scheitert `OK RUHIGE FENSTER` an „Neue Zone ohne Auswahl nur mit gesperrtem Speichern“ mit neun gesperrten Platten. Mit dem alten Format von `Pasture.Weight` scheitert der Weidetierkern an „Gewicht ruhig und abgerundet“, mit `Measures.Weight` ohne Abrunden auch die Imkereiprobe. Mit der alten Farbregel des Kopfzustands scheitert `OK WEIDETIERE SPIEL` an „Verschmutzte Einstreu warnt in Fenster und Hofübersicht · Hunger 0, Durst 0“, ohne „Haufen leer“ an „Leerer Stall · Haufen leer ohne Warnung · 0 kg reif von 0 kg“.

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Wasser für die Tränken

Beim Durchspielen verdursteten Schafe und Ziegen, weil die Beete den Brunnen leerten, hinter dem Gang zum Offenstall hing ein Gießauftrag, und der Dauerlauf füllte die Tränken erst am Nachmittag.

#### Weidetiere verdursten, weil die Beete den Brunnen leeren

**Befund (BP-052.02, BP-136.10, BP-025.02, BP-079.01).** Im Dauerlauf mit eigenen Griffen für die Weidetiere lebten nach drei Spieljahren von 11 bis 28 gekauften Schafen und Ziegen je Hof noch zwei oder drei. Sie verdursteten. Der Brunnen gibt am Tag 72 Liter, Hofperson und Personal gossen damit zuerst die Beete, für die Tränke blieb nichts. Wer selbst spielt, bekam keinen Hinweis: **Heute am Hof** und der Stallhinweis kannten nur den Hühnerstall, „Für heute ist alles versorgt“ erschien auch bei leerer Tränke, und das Ruhefenster sprach nur von Eiern.

Jetzt nennt **Heute am Hof** einen Offenstall, dessen Tränke nicht für die Nacht reicht, oder dessen Tieren nach einer knappen Nacht Heu fehlt, vor dem Gießen der Beete. Er rechnet wie der Nachtlauf mit 4 l je Schaf und 5 l je Ziege ohne Weidegras, an sonnigen Sommertagen mit einem Liter mehr je Tier und an Regentagen mit den 8 l, die der Regen nachts bringt. Der Stallhinweis zählt ihn mit, das Ruhefenster nennt die Folge für Schafe und Ziegen. Gießschichten des Personals und Feuchteregeln mit Hoflimit lassen das Wasser, das den Tränken für die Nacht fehlt, im Brunnen. Die Aufgabenliste nennt dann „Wasser bleibt für die Tränke“, die Frage nach dem Stillstand führt zum Offenstall, eine direkte Zuteilung gießt trotzdem. Die Probe spielt einen Hof mit sechs trockenen Beeten, Schaf und Ziege, leerer Tränke und 20 Litern im Brunnen durch: Hinweis, Personal, Frage, Feuchteregel, Zuteilung, Tränkengang, Heu nach einer knappen Nacht und die Nacht danach. Ohne das Zurückhalten scheitert sie an „Zwei Gaben, das Tränkenwasser bleibt“, ohne den Offenstall in **Heute am Hof** an „Offenstall vor den Beeten“, ohne den Regen der Nacht an „Regen · es fehlen 9 l“. Ohne den Offenstall im Stallhinweis scheitert `OK WEIDETIERE SPIEL` an „Leere Tränke im Stallhinweis“.

#### Gießauftrag hinter dem Gang zum Offenstall

**Befund (BP-052.02).** Seit der Dauerlauf die Tränken morgens füllt, fand er einen Hof, der sich an Tag 85 nicht mehr speichern ließ („Ungültiger Tal-Spielstand (Weidetiere)“). Hinter dem Tränkengang stand ein Gießauftrag. Der Gang zum Offenstall gehörte nicht zu den Einzelbesuchen, deshalb hängte ein Klick mit der Gießkanne auf ein Beet oder eine Feuchteregel weitere Arbeit an. Jetzt ist er ein Einzelbesuch wie am Hühnerstall, weitere Aufträge melden „Erst den aktuellen Besuch abschließen.“ Ohne die Korrektur scheitert die Probe an „Kein Gießauftrag hinter dem Tränkengang“.

#### Dauerlauf mit Tränken am Morgen

**Absicherung (BP-115.02).** Der Dauerlauf füllte die Tränken erst am Nachmittag, oft aus einem leeren Brunnen. Jetzt füllt er sie morgens vor dem Verkauf, und die Jahreszeile nennt die gestorbenen Tiere. Der Dauerlauf mit 6 Höfen über je drei Spieljahre und zwölf Zufallsgriffen je Tag blieb ohne Befund der Klassen P0 bis P2 und ohne tote Tiere, mit 1.261 Speicherständen, davon 111 mitten in der Arbeit am Offenstall.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --weidetiere
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 3 9001 6 12
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-weide
```

Windows und die persönliche Abnahme stehen aus.

### Lernweg geht mit bestellten Beeten zur Aussaat

Nach dem ersten Verkauf zählte die Zeile **Nächster Schritt** bestellte Beete schon mit und führte den Zeiger noch während der Beetarbeit zu **Saatgut** für das abgeerntete Beet. Das Band des Lernwegs **Dein Hof wächst** verlangte dagegen weiter „Lege mit „Beete“ weitere Beete an, bis es drei sind.“, bis alle drei Beete fertig gegraben waren. Jetzt zählen beide über `Valley.BedsLaid` fertige Beete und offene Beetaufträge, und das Band steht mit dem Zeiger bei der Aussaat. Ziele, Abschluss des Abschnitts und Versorgung zählen weiter nur fertige Beete. Wer bestellte Beete wieder abbricht, sieht im Band schon die Aussaat, weil ein Lernweg nie zurückgeht. Zeile und Zeiger führen dann zurück zu den Beeten.

- **Kern.** `OK HOFAUFBAU` (`--start`) prüft nach jedem Schritt des zweiten Lernwegs, dass das Band keine Beete verlangt, solange die Zeile zur Aussaat führt, und dass der Lernweg mit den bestellten Beeten weitergeht, bevor sie gegraben sind.
- **Client.** `OK HOFAUFBAU 3D` (`--tal-check --tal-einstieg`) klickt nur markierte Ziele und prüft vor jedem Klick, dass der Pfeil nicht auf **Saatgut** zeigt, solange der Lernweg noch Beete verlangt, und dass das Band während der Beetarbeit schon bei der Aussaat steht.
- **Gegenproben.** Zählt der Lernweg wie bisher nur fertige Beete, scheitert die Kernprobe an „Lernweg verlangt Beete, während die Zeile zur Aussaat führt“ und die Clientprobe an „Lernweg verlangt Beete, während der Zeiger zur Aussaat führt“.

Windows und die persönliche Abnahme stehen aus.

### F1 erklärt die Fenster seit 1.6

In **Talgeschichte**, **Dorfkalender**, **Freunde im Dorf**, **Börse im Tal**, **Nachbarhöfe am Markt** und **Streifzug ins Umland** öffneten F1 und das Hilfeband bisher die allgemeine Hilfe mit „Wähle mit „Auswahl“ ein Beet oder Gebäude.“. Jedes dieser Fenster hat jetzt ein gleichnamiges Thema in `Wegweiser.psv` mit Schritten aus dem Fenster, Grenzen und zwei Verweisen. Unter **Möglichkeiten am Hof** öffnet je ein Eintrag das Fenster. Talgeschichte und Dorfkalender nennen dort, was fehlt. Der Titel des Eintrags weicht vom Treffer der Hofsuche ab, damit dort keine zwei gleichnamigen Treffer stehen.

- **Kern.** `OK FENSTERHILFE` (`--fensterhilfe`) prüft je Fenster Thema und eigenes Ziel auf einer älteren Ortsanlage und einem neuen Hof, die Sperren von Talgeschichte und Dorfkalender, die Freigabe der Talgeschichte mit Kapitel 1 und dass Lesen den Hof nicht ändert.
- **Client.** `OK FENSTERHILFE 3D` (`--tal-check --tal-hilfeziele`) springt aus der Hilfe in jedes der sechs Fenster und prüft, dass F1 dort das Thema des Fensters öffnet, auf zwei Höfen mit zwei Schrift- und Fenstergrößen. `OK HILFEZIELE` zählt jetzt 162 statt 150 Einstiege, `OK ANLEITUNGEN 3D` und `OK WEGWEISER` 81 Themen.
- **Gegenproben.** Ohne die Zuordnung in `GuideSheet.ContextTopic` scheitert die Clientprobe an „F1 im Fenster story · basics“. Ohne die Sperre der Talgeschichte scheitert die Kernprobe an „Ältere Ortsanlage“.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 18 mit ruhigen Fenstern und dem Talhang

[Spielcode af54d331e0a6](https://github.com/themakina/Bloom-Prosper/commit/af54d331e0a63e4f1fb03fc3693184ebbb27e4a91e86b9d47dcbbb9c1ab87bf2) · [Prüfstand 224530dc707c](https://github.com/themakina/Bloom-Prosper/commit/224530dc707c9d94a8d99a8c7025d004833638ec9c753e7c274af0e716763dd4) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung18-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung18-Linux.txt 'Sammellandung 18 mit ruhigen Köpfen der Seitenfenster und Verweisen mit Wegrichtung (Platte in der Kopfzeile auch im Seitenfenster, Pfeile ↗ hinüber und ← zurück, Wege als Verweise, lesbare Zeilen), Verweisen im Arbeitsplan, Bauplänen in zwei Zeilen und ruhigen Gewichten in der Imkerei und dem Talhang als drittem Ort im Umland, der wie der Talwald im Gärtnern zählt, unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Pakete 2 und 3 der Fensteroptik aus [#245](https://github.com/themakina/Bloom-Prosper/pull/245) und [#247](https://github.com/themakina/Bloom-Prosper/pull/247) und den Talhang aus [#246](https://github.com/themakina/Bloom-Prosper/pull/246) bis zum Stand `adcda92f`, die mit [PR 248](https://github.com/themakina/Bloom-Prosper/pull/248) nach `main` kommen. Die Proben stehen unter [Ruhige Fensterköpfe und Verweise mit Wegrichtung](#ruhige-fensterköpfe-und-verweise-mit-wegrichtung), [Verweise im Arbeitsplan, Baupläne in zwei Zeilen und ruhige Gewichte](#verweise-im-arbeitsplan-baupläne-in-zwei-zeilen-und-ruhige-gewichte) und [Talhang als dritter Ort im Umland](#talhang-als-dritter-ort-im-umland). Die Einzelläufe `Fensteroptik2-Linux.txt`, `Fensteroptik3-Linux.txt` und `Talhang-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Beim Zusammenführen mit der Spiellogik aus [#243](https://github.com/themakina/Bloom-Prosper/pull/243) bekam der Talhang kein Fach der Erfahrung. Die Zuordnung der Streifzüge kannte nur Talwald und Talbach, ein Gang an den Hang zählte nicht, und die Katalogprobe verlangt ein Fach für jeden Ort. Der Spielcode dieses Laufs zählt den Talhang wie den Talwald im Gärtnern (BP-056.08). `OK FERTIGKEITSKATALOG` vergleicht ihn mit dem Fallobst, `OK FERTIGKEIT IM UMLAND` geht nach Wald und Bach an den Hang, zählt dort einen Punkt im Gärtnern und misst das Tempo 1,02 ab Gärtnern Stufe 1. Ohne die Zuordnung scheitert `Tal.Tests --fertigkeiten` an „Streifzug im Fach seines Orts“.

Der Lauf hat 1360 OK-Zeilen, so viele wie die [Sammellandung 17 mit Spielständen, kahler Erde und Spiellogik beim Durchspielen](#sammellandung-17-mit-spielständen-kahler-erde-und-spiellogik-beim-durchspielen) mit 1360. Neue Zeilen gibt es nicht. `OK RUHIGE FENSTER` prüft zusätzlich die Pfeile ↗ und ← und die Wege als Verweise in Fachmarkt, Dorfmarkt, Landhaus, Arbeitsplan und Lager und die fünf Baupläne der Hofübersicht in zwei Zeilen, `OK HANDELSSORTEN 3D` alle 68 Sortennamen ungekürzt in der Fachmarktliste und `OK TRACHT` die abgerundeten Gewichte der Imkerei. `OK UMLAND`, `OK WILDKÜCHE`, `OK GESCHICHTE DER REGION` und `OK UMLAND IM SPIEL` führen den Talhang mit Löwenzahn, vier Gläsern und drei Orten der Geschichte, `OK DORFSCHAU SEITE` nennt bei leerer Klasse höchstens 16 Erzeugnisse, und `OK FERTIGKEIT IM UMLAND` zählt den Gang an den Hang im Gärtnern. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab, etwa 118 statt 110 Erzeugnisse in der Schauordnung und 126 statt 125 Auszeichnungen im Auszeichnungskatalog.

### Ruhige Fensterköpfe und Verweise mit Wegrichtung

Beim Durchspielen standen im Kopf mancher Seitenfenster noch Platten, Wege hinüber zeigten ← wie Rückwege, Wege in andere Fenster standen als Platten neben Handlungen, und einige Zeilen waren gekürzt oder missverständlich (BP-105.04, BP-105.05, BP-105.06, BP-036.04, BP-052.01).

- **Kopf der Seitenfenster.** Die Regel „Platte in der Kopfzeile“ gilt jetzt auch im Kopf eines Seitenfensters bis zur Linie unter dem Titel. In der Bauplanung führt **Gelände**, im Gelände **Zum Bauen**, im Saatgut **Punktsaat** und **Zum Entwurf** als Verweis. Auf dem alten Stand meldet die Regel genau diese drei Seitenfenster.
- **Pfeil nach dem Weg.** Ein Verweis hinüber zeigt ↗, auch wenn sein Name mit „Zum“ oder „Zur“ beginnt (`across`), etwa **Zum Regal** im Fachmarkt, **Zum Dorfsee** am Dorfmarkt, **Zum Dorfplatz** bei den Häusern, **Zur Hofküche** und **Zur Hofchronik** im Umland und die Wege in den Meldungen. Ein Rückweg ohne „Zum“ zeigt ← (`back`), etwa **Handel & Vorräte** im Fachmarkt. `OK RUHIGE FENSTER` liest die Pfeile über `LinkLead`, das nur in Proben mitschreibt.
- **Verweise statt Platten.** In den Meldungen sind die Wege jeder Meldung, **Text** und **Hinweise anpassen** Verweise, nur **Gelesen** und **Alle gelesen** bleiben Platten. Die Hofchronik führt unten zu **Hofkasse** und **Haushalte**, der Bauteilverkauf mit **Ansehen** zum Aufbau. Im Landhaus sind **Figur und Spielstände**, die Kompostecke und das Marktlager Verweise, **Gestalten** bleibt die Platte für die Vorschau am Haus. `OK RUHIGE FENSTER` prüft Fachmarkt, Dorfmarkt und Landhaus.
- **Lesbare Zeilen.** Die Artikelliste des Fachmarkts zeigt eine Handelssorte mit ihrer Kultur oben und dem Sortennamen darunter, alle 68 Namen ungekürzt, vorher waren 15 gekürzt (`OK HANDELSSORTEN 3D`). Honigernte und Kerzengang nennen ein Glas, eine Wachsplatte und eine Kerze in der Einzahl (`OK IMKEREI SPIEL`). Freunde im Dorf nennt auf Stufe Fremd Geburtstag und Lieblingsgeschenke kurz als noch unbekannt, statt dreimal „ab Nachbarschaft“ zu sagen (`OK FREUNDE IM DORF`). Die Fertigkeiten zählen „7 von 11 freigeschaltet“ statt „offen“, im Bauteilverkauf steht der Sperrgrund auf Höhe seiner Zeile.
- **Gegenproben.** Ohne `back` an **Handel & Vorräte**, mit **Zum Dorfsee** als Platte oder mit **Figur und Spielstände** als Platte scheitert `OK RUHIGE FENSTER` an genau dieser Stelle. Mit dem alten Ernte-Text scheitert die Imkerei an „Einzahl und Mehrzahl in der Honigernte“, mit der alten Artikelzeile die Handelssortenprobe an „Sorte in der Fachmarktliste · Ackerbohne „Dreifach Weiße““, mit dem alten Platzhalter die Freundschaftsprobe an „Platzhalter in Freunde im Dorf“.

Windows und die persönliche Abnahme stehen aus.

### Verweise im Arbeitsplan, Baupläne in zwei Zeilen und ruhige Gewichte

Beim Durchspielen standen im Arbeitsplan, im Lager und an der Regenstation Wege in andere Fenster noch als Platten, in der Hofübersicht standen zwei der fünf Baupläne größer in einer Zeile, und die Imkerei zeigte Gewichte mit drei Nachkommastellen (BP-105.05, BP-105.06, BP-052.01).

- **Wege als Verweise.** Im Arbeitsplan führen **Hilfe und Lohn prüfen**, **Aufgaben und Kosten zeigen**, **Beete planen** oder **Beete gruppieren** und **Hofbuch · heute …** als Verweise ↗ in ihr Fenster, in der ausführlichen Arbeitsliste auch **Meldungen** und **Hofbuch**. Im Lager ist **Lieferungen & Herkunft** ein Verweis, an der Regenstation zeigt **Zum Gerät** mit ↗ hinüber zur Pumpe. Morgenrunde oder Gartenroute bleibt die einzige Platte ihrer Zeile. `OK RUHIGE FENSTER` prüft Arbeitsplan und Lager, der Clientablauf prüft **Zum Gerät** nach „Programm übernehmen“ an der neu gebauten Pumpe.
- **Baupläne in zwei Zeilen.** Die Hofübersicht nennt **Einkochküche · 124,00 €** und **Fischteich · ab 82,50 €** wie die Liste darüber. So stehen alle fünf Baupläne mit Name und Preis gleich groß in zwei Zeilen. `OK RUHIGE FENSTER` vergleicht dazu Kennung und Schriftgrad aus `Ui.SplitLines`.
- **Ruhige Gewichte.** `Apiary.Weight` zeigt unter einem Kilogramm zehn Gramm, darüber hundert Gramm, und rundet ab. So verspricht keine Anzeige mehr als vorhanden ist, etwa vor „Ernte ab 1 kg“. Aus „2,186 kg“ wird „2,1 kg“, aus „−0,379 kg Zehrung“ wird „−370 g“. `OK TRACHT` prüft 0, 379, 999, 1.999 und 14.000 Gramm.
- **Gegenproben.** Ohne Verweis an Beete gruppieren scheitert OK RUHIGE FENSTER an „Arbeitsplan mit Wegen als Verweise ↗“, mit Lieferungen & Herkunft als Platte am Lager, mit der alten Teichbeschriftung an „Baupläne der Hofübersicht gleich in zwei Zeilen · 14, 14, 0, 14, 14“; mit dem alten Gewichtsformat scheitert die Imkereiprobe an „Gewicht ruhig und abgerundet“ und mit Zum Gerät als Platte der Clientablauf an „Weg von der Regenstation zur Pumpe als Verweis ↗“.

Windows und die persönliche Abnahme stehen aus.

### Talhang als dritter Ort im Umland

Neu in BP-093.04: Der Talhang mit Aussicht ist der dritte Ort im Umland. Je Jahreszeit wächst dort ein Fund, aus dem die Hofküche ein Glas kocht, und am Hang liegen drei weitere Orte der Geschichte.

- **Funde am Hang.** `OK UMLAND` führt zehn Waren mit Nachfrage, Käufern und Frist, sammelt im Frühling am Talhang Löwenzahn und verkauft ihn mit den übrigen Funden am Dorfmarkt. Die Jahreszeiten des Hangs und die Sperre bei erschöpftem Vorrat gelten wie im Wald. `OK UMLAND IM PREISSCHUTZ` prüft sieben Vorschauen ohne Wirkung und an allen drei Orten einen Streifzug nach dem Laden.
- **Vier Gläser.** `OK WILDKÜCHE` setzt Löwenzahnhonig, Holunderblütensirup, Holundergelee und Hagebuttenmark aus den Funden der vier Jahreszeiten in der eigenen Hofküche an, holt sie ab und verkauft sie am Dorfmarkt. `OK TESTNACHWEIS UMLAND` verbindet 28 Katalogkarten mit der Probe.
- **Drei Orte der Geschichte.** `OK GESCHICHTE DER REGION` entdeckt am Hang die Aussichtsbank und die Alten Weinbergmauern, im Winter das Hügelgrab am Kamm. Spurensuche, Heimatforschung, Ortskundig und Chronik des Tals bringen zusammen 11 Ansehen.
- **Bedienung.** `OK UMLAND IM SPIEL` zeigt die drei Orte untereinander mit passenden Textbreiten und Verweisen mit Pfeil, geht nach Wald und Bach an den Hang, bringt Löwenzahn heim und sperrt danach alle drei Orte für den Tag. Der Reiter **Geschichte** zeigt die Orte vor und nach drei Entdeckungen, die Hofküche hat im Reiter **Umland** vier Seiten.
- **Dorfschau.** `OK DORFSCHAU SEITE` wählt jede Schauklasse ohne Ware. Der Hinweis nennt höchstens 16 Erzeugnisse und die Zahl der übrigen, beim Eingemachten 16 von 44 Gläsern, und die Regelprüfung findet keine Überlagerung. Vorher nannte er alle Gläser, und mit denen vom Hang lief die Liste über die Schausiegel. Das fand die Regelprüfung im vollen Clientlauf der Vorprobe.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 17 mit Spielständen, kahler Erde und Spiellogik beim Durchspielen

[Spielcode 38ab3be13fab](https://github.com/themakina/Bloom-Prosper/commit/38ab3be13fab928388dc77893ea0f7c66b6cdf40149125c2eae602ab02c4d59a) · [Prüfstand 917d3c12e47e](https://github.com/themakina/Bloom-Prosper/commit/917d3c12e47eb61aefdf8dd35278b41c5a0055155c799fb7ca304e091b1bdae0) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung17-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung17-Linux.txt 'Sammellandung 17 mit Hier weiterspielen, das die Kopie auf freie Plätze erklärt und ohne geöffneten Hof entfällt, kahler Erde und Saat auf den Zehntelmeter genau und der Spiellogik beim Durchspielen (fremder Geburtstag erst bei der Person, Vorlieben passend zu ihren Gründen, jeder planbare Bau im Hofausbau, Erfahrung auf Streifzügen) unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Pakete 4 und 5 aus [#242](https://github.com/themakina/Bloom-Prosper/pull/242) und das Paket 2 der Spiellogik aus [#243](https://github.com/themakina/Bloom-Prosper/pull/243), die mit [PR 244](https://github.com/themakina/Bloom-Prosper/pull/244) nach `main` kommen. Die Proben stehen unter [Hier weiterspielen erklärt die Kopie](#hier-weiterspielen-erklärt-die-kopie), [Kahle Erde und Saat auf den Zehntelmeter](#kahle-erde-und-saat-auf-den-zehntelmeter) und [Spiellogik beim Durchspielen mit Geburtstag, Vorlieben und Erfahrung im Umland](#spiellogik-beim-durchspielen-mit-geburtstag-vorlieben-und-erfahrung-im-umland). Die Einzelläufe `Spielstaende-Kopie-Linux.txt`, `Teilmeter-Erde-Linux.txt` und `Spiellogik2-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs. Paket 5 ändert das Spielstandformat: Das Feld `GroundCover.SwardParts` steht nur für angeschnittene Meter im Spielstand, ältere Spielstände laden unverändert.

Der Lauf hat 1360 OK-Zeilen, eine mehr als die [Sammellandung 16 mit Fensteroptik, Hingehen und Geschichte der Region](#sammellandung-16-mit-fensteroptik-hingehen-und-geschichte-der-region) mit 1359. Neu ist die Zeile `OK FERTIGKEIT IM UMLAND`. `OK HAUPTMENÜ` prüft zusätzlich die Erklärung von **Hier weiterspielen** und die Platzwahl ohne geöffneten Hof, `OK ANSAAT` und `OK ANSAAT 3D` messen Abtragen und Saat auf den Zehntelmeter im Kern und in der Bodenmaske des Clients. `OK FREUNDSCHAFT` prüft den fremden Geburtstag und Eingemachtes aus einer Abneigung, `OK FERTIGKEITSKATALOG` den Streifzug im Fach seines Orts, die Probe der Hofchronik jeden planbaren Bau. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Hier weiterspielen erklärt die Kopie

Im Fenster der Spielstände stand **Hier weiterspielen** auf freien Plätzen ohne Erklärung, obwohl es den geöffneten Hof dorthin kopiert. In der Platzwahl ohne geöffneten Hof stand die Schaltfläche gesperrt da, und fehlte die Datei des laufenden Hofs, bot sein Platz zusätzlich **Neues Spiel** an. Jetzt nennt **Hier weiterspielen** beim Zeigen, was mit beiden Plätzen geschieht, entfällt ohne geöffneten Hof und ist am aktiven Platz ohne Datei die einzige Schaltfläche.

- **Client.** `OK HAUPTMENÜ` (`--tal-check --tal-titel`) zeigt auf Platz 2 „Speichert deinen Hof als Kopie auf Platz 2 und spielt dort weiter. Platz 1 bleibt beim letzten Speicherstand.“, findet ohne geöffneten Hof keine Kopie und **Neues Spiel** über die ganze Zeile, löscht dann die Datei von Platz 1 und legt den Hof mit **Hier weiterspielen** dort wieder an. Welt-Seed und Platz stimmen, das Fenster bleibt offen.
- **Gegenproben.** Ohne die Erklärung an der Schaltfläche scheitert die Clientprobe an „Hier weiterspielen erklärt die Kopie“. Bleibt die Kopie auch ohne geöffneten Hof stehen, scheitert sie an „Ohne geöffneten Hof keine Kopie, Neues Spiel über die ganze Breite“. Behandelt das Fenster den aktiven Platz ohne Datei wie einen freien Platz, scheitert sie an „Aktiver Platz ohne Datei“, weil die Schaltfläche dann „Speichert deinen Hof als Kopie auf Platz 1 und spielt dort weiter. Platz 1 bleibt beim letzten Speicherstand.“ nennt.

Windows und die persönliche Abnahme stehen aus.

### Kahle Erde und Saat auf den Zehntelmeter

Abtragen und Ansaat malten schon mit der runden Spitze, änderten aber ganze Meter, sobald die Spur sie zur Hälfte deckte, und kahle Erde erschien in Meterfeldern. Jetzt ändern beide genau die Zehntelmeter der Spur. Ein angeschnittener Meter steht als Teilmeter mit Wiese, kahler Erde und junger Saat je Zehntelmeter im Spielstand, Fläche und Preis zählen die geänderten Zehntelmeter. Die Landschaft zeigt offene Erde über eine Bodenmaske mit einem Wert je Zehntelmeter und rundem Rand. Einzelheiten stehen unter [Gras abtragen und Rasen ansäen](#gras-abtragen-und-rasen-ansäen).

- **Kern.** `OK ANSAAT` (`--rasen`, auch im Kurzlauf `--preisschutz`) trägt mit Ø 3 m 7,09 m² in 11 Metern ab, davon 8 als Teilmeter, sät Spielrasen nur auf die kahle Erde für 1,69 €, schließt die Saat nach 11 Nächten und lädt jeden Schritt bytegleich.
- **Client.** `OK ANSAAT 3D` (`--tal-check --tal-rasen`) trägt 2,72 m² in 5 Metern ab, davon 4 angeschnitten, findet genau diese Zehntelmeter in der Bodenmaske und sät für 0,82 €.
- **Gegenproben.** Ändert jeder berührte Meter wieder ganz, scheitert die Kernprobe an „Kleiner Kreis auf der Meterkante“, weil die Vorschau 4,00 m² statt der 0,81 m² des Kreises nennt. Ohne den Blick auf die Metermitte beim Löwenzahn scheitert sie an „Rosette geht mit der Metermitte“. Bekommt die Bodenmaske nur ganze Meter, scheitert die Clientprobe an „Offene Erde im Bild je Zehntelmeter“.

Windows und die persönliche Abnahme stehen aus.

### Spiellogik beim Durchspielen mit Geburtstag, Vorlieben und Erfahrung im Umland

Beim Durchspielen fielen ein fremder Geburtstag auf, der sich schon aus der Ferne zeigte, Vorlieben, die ihren Gründen widersprachen, und Streifzüge ins Umland ohne Erfahrung. Die Probe der Hofchronik sichert dazu den Hofausbau gegen neue Bauten ab.

#### Fremder Geburtstag erst bei der Person

**Befund (BP-058.01, BP-058.16).** Beim Durchspielen der Fenster zeigte **Freunde im Dorf** bei einer Person auf der Stufe Fremd „Heute Geburtstag · ein Geschenk zählt dreifach“, auch aus der Ferne. An anderen Tagen nennt die Seite „Geburtstag · erfährst du ab Nachbarschaft“, und Hofpost und Talbote melden einen Geburtstag erst ab Nachbarschaft. Jetzt kennt die Hoffigur einen Geburtstag ab Nachbarschaft immer. Davor erfährt sie ihn am Tag selbst bei der Person, und nach einem Gespräch oder Geschenk an diesem Tag bleibt er für den Rest des Tages bekannt. Die Geschenkliste nennt die dreifachen Punkte nur bei bekanntem Geburtstag. Vorschau und Buchung bei der Person zählen wie bisher dreifach. Die Probe prüft die Seite aus der Ferne, bei der Person, nach dem Gespräch, nach dem Laden und am Folgetag. Ohne die Korrektur scheitert `OK FREUNDSCHAFT` an „Fremder Geburtstag aus der Ferne verborgen“.

#### Vorlieben passen zu ihren Gründen

**Befund (BP-058.16).** Das Café lehnt Zwiebeln und Knoblauch ab, freute sich aber über Eingelegten Knoblauch und Zwiebelconfit. Grund war die Regel, nach der eine Person Waren aus der Schauklasse eines Lieblingsgeschenks mag, hier Eingemachtes. Jetzt lehnt eine Person Eingemachtes aus einer abgelehnten Ware mit demselben Grund ab, außer ihr Haushalt kauft es an der Haustür gern, wie Karpfenfond und Schleie in Aspik am Marktstand. Der Marktstand lehnt Fisch ab und nahm Bachforelle und Flussbarsch neutral, jetzt lehnt er auch sie ab. Die Gründe von Gasthof und Mühle nennen nur noch, was sie tatsächlich ablehnen: Die Mühle liebt Apfelkraut und lehnt nur Erdbeerkonfitüre ab. Die Probe verlangt für jede Person, dass Eingemachtes aus einer Abneigung abgelehnt wird und eine Abneigung gegen Fisch für jeden Fisch gilt, auch für künftige Waren. Ohne die Korrektur scheitert `OK FREUNDSCHAFT` an „Abneigung von 4 gilt für Verwandtes“, ohne die Bachfische an „Abneigung von 5 gilt für Verwandtes“.

#### Neuer Bau im Hofausbau

**Absicherung (BP-094.01).** Bienenstand und Offenstall fehlten bis zum [vorigen Paket](#spiellogik-beim-durchspielen-mit-weidetränke-erfahrung-hofausbau-und-fischerei) in der Wertung **Hofausbau**, weil die Liste der Anlagen fest war. Die Probe der Hofchronik verlangt jetzt auch umgekehrt, dass jeder planbare Bau außer Weg, Zaun und Laterne zählt. Ein neuer Bau ohne Eintrag fällt so schon in der Probe auf.

#### Erfahrung im Umland

**Befund (BP-056.08, BP-093.01).** Angeln am Dorfsee brachte Erfahrung in der Tierhaltung, Angeln am Talbach und Sammeln im Talwald brachten keine. Das Register hielt die Entscheidung über ein Fach für Streifzüge offen. Jetzt zählt jeder Streifzug einen Punkt im Fach der gleichen Arbeit auf dem Hof: Angeln am Talbach wie am Dorfsee in der Tierhaltung, Sammeln im Talwald wie Fallobst auflesen im Gärtnern. Die Stufe dieses Fachs macht den ganzen Gang schneller, der Kniff Teichkunde gilt weiter nur an Teich und Dorfsee. Die Probe geht vom neuen Hof aus beide Gänge mit Speichern dazwischen und vergleicht das Tempo mit demselben Hof ohne Erfahrung. Ohne die Weitergabe des Orts an die Erfahrung scheitert `OK FERTIGKEIT IM UMLAND` an „Talwald zählt im Gärtnern“, ohne das Fach je Ort scheitert schon der Katalog an „Streifzug im Fach seines Orts“. Das Einlagern der Funde zählt wie nach jeder Ernte im Handel.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --freundschaft
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --chronicle
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --fertigkeiten
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-freunde
```

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 16 mit Fensteroptik, Hingehen und Geschichte der Region

[Spielcode cc3786d1bbf2](https://github.com/themakina/Bloom-Prosper/commit/cc3786d1bbf2b246ad97a54a8dcb413d563c3012e83076e00a836dccff0f682c) · [Prüfstand f0a6ddb44571](https://github.com/themakina/Bloom-Prosper/commit/f0a6ddb4457179ed5ee463d34fd5746018b05034e026f0b8aa8f85667baac1e2) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung16-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung16-Linux.txt 'Sammellandung 16 mit Fenstern ohne überlappende Zeilen und Verweisen mit Pfeil (drei neue Regeln in jeder Clientprobe, ruhige Listen, Hilfeprobe über alle Anleitungen), Hingehen mit dem Grund schon beim Zeigen und der Geschichte der Region mit acht Orten im Umland unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft [#238](https://github.com/themakina/Bloom-Prosper/pull/238), Paket 3 aus [#236](https://github.com/themakina/Bloom-Prosper/pull/236) und [#240](https://github.com/themakina/Bloom-Prosper/pull/240), die mit [PR 241](https://github.com/themakina/Bloom-Prosper/pull/241) nach `main` kommen. Die Proben stehen unter [Fenster ohne überlappende Zeilen und Verweise mit Pfeil](#fenster-ohne-überlappende-zeilen-und-verweise-mit-pfeil), [Hingehen nennt den Grund schon beim Zeigen](#hingehen-nennt-den-grund-schon-beim-zeigen) und [Geschichte der Region mit acht Orten im Umland](#geschichte-der-region-mit-acht-orten-im-umland). Die Einzelläufe `Fensteroptik-Linux.txt`, `Hingehen-Vorschau-Linux.txt` und `Heimatkunde-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs. Mit der Fensteroptik gelten die neuen Regeln erstmals auch für die Fenster aus den Sammellandungen 14 und 15 und für den Reiter **Geschichte**. Dafür sind im Fenster **Umland** die Verweise **Wanderweg zeigen** 180 Pixel und **Zur Hofküche** oder **Zur Hofchronik** ab Left+188 mit 159 Pixeln breit, sonst fehlte dem Pfeil der Platz.

Der Lauf hat 1359 OK-Zeilen, eine mehr als die [Sammellandung 15 mit Spiellogik, Hofpost und Gamepad beim Durchspielen](#sammellandung-15-mit-spiellogik-hofpost-und-gamepad-beim-durchspielen) mit 1358. Neu ist die Zeile `OK GESCHICHTE DER REGION`. `OK HILFEZIELE` misst zusätzlich alle Anleitungen in ihren Feldern ohne Regelbefund, und die drei neuen Regeln „Text in Fläche“, „Text über Text“ und „Verweis ohne Pfeil“ laufen in allen Clientproben mit. `OK FREUNDSCHAFT` vergleicht die Vorschau für **Hingehen** mit der Antwort des Kerns, `OK FREUNDE IM DORF` den Grund beim Zeigen, `OK UMLAND IM SPIEL` prüft den Reiter **Geschichte** und `OK Auszeichnungskatalog` die Orte der Region. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Fenster ohne überlappende Zeilen und Verweise mit Pfeil

Beim Durchspielen liefen in mehreren Fenstern Zeilen in Schaltflächen oder in andere Zeilen, und Verweise verloren bei wenig Platz ihren Pfeil (BP-105.04, BP-105.05, BP-105.06).

- **Drei neue Regeln.** Die Regelprüfung in jeder Clientprobe meldet in Seitenfenstern und großen Fenstern „Text in Fläche“, wenn der Schriftkörper einer Zeile teilweise in eine bedienbare Fläche ragt, „Text über Text“, wenn sich zwei Zeilen überlagern, und „Verweis ohne Pfeil“, wenn einem Verweis der Platz für seinen Pfeil fehlt. Hofansicht, Weltmenü und Zeigerschicht bleiben außen vor. In einem Seitenfenster zählen nur Zeilen und Flächen ab seinem Beginn, Marken der Hofansicht darunter nicht. `OK SCHALTFLÄCHEN FORMAT` und `OK SCHALTFLÄCHEN REGELN` prüfen so alle Ansichten in drei Bildformaten mit je drei Skalierungen.
- **Behobene Stellen.** Im Talboten schieben lange Meldungen Hofrat und Wege nach unten, eine offene Anfrage steht in eigener Zeile. Die Börse führt oben im Kopf **Zum Talboten**, unten zu **Nachbarhöfe** und **Weltmarkt**. In der Bauplanung ist **Dorfsee** ein Verweis mit ↗ an der Stelle des Titels, vorher lag die Platte **Zum Dorfsee** über dem Titel, unter dem dreizeiligen Hinweis des Offenstalls rücken die Winkeltasten tiefer. Nachgezogen sind außerdem die Verweise im Kopf von Hofbuch, Hofchronik und Talgeschichte, Obstbaum, Schuppen, Fertigkeiten, Dorfkalender bei kleiner Schrift, Vegetation, Umland, Hofkasse, **Preise** neben dem Warenkorb im Fachmarkt bei 120 % Schrift, **Lieferungen** in der Betriebsübersicht, die Betriebsregeln mit dreizeiligen Erklärungen und Pflanzplätze mit höchstens sechs Reihen.
- **Ruhige Listen.** Schlauchwagen und Bodenarten zeigen Beete und Flächen als Zeilen mit Name links und Wert rechts. `OK SCHLAUCHWAGEN IM SPIEL` verlangt die Erklärung in höchstens vier Zeilen vor und nach dem Kauf und am Frosttag und misst Name und Schlauchweg in ihren Spalten. `OK BENTONIT IM SPIEL` misst Name und Bodenzeile in den Spalten der Listenzeile. `OK FERTIGKEITEN FENSTER` verlangt, dass die letzte Freischaltung sechs Punkte über der Fußzeile endet.
- **Hilfe.** `OK HILFEZIELE` misst alle Anleitungen aus `Wegweiser.psv` an ihren Feldern, „So geht’s“ mit höchstens fünf und „Folgen und Alternativen“ mit höchstens vier Zeilen, und verlangt alle Hilfeansichten in zwei Schrift- und Fenstergrößen ohne Regelbefund. Zwei Sätze der Anleitung zum Personal stehen jetzt bei Ernte und Hühnerstall.
- **Gegenproben.** Die Formatprüfung meldet auf dem alten Stand zehn Befunde, der volle Clientlauf vor den letzten Korrekturen sechzehn. Mit der alten Anleitung zum Personal scheitert die Hilfeprobe an „Anleitung zu lang crew“, ohne diese Messung an „Regelbefunde in der Hilfe“ (Text in Fläche · Hofrat im Wegweiser).

Windows und die persönliche Abnahme stehen aus.

### Hingehen nennt den Grund schon beim Zeigen

Offener Punkt von BP-058.01: Im Fenster „Freunde im Dorf“ war **Hingehen** nur gesperrt, wenn die Person schon bei der Hoffigur stand oder die Figur unterwegs war. Schlief die Person bei Ankunft schon oder lehnte der Gehauftrag ab, etwa während einer anderen Arbeit, meldete erst der Klick den Grund in der Statuszeile. Jetzt prüft `Valley.MeetWalkBlock` dasselbe ohne Wirkung, und Fenster wie Personenkarte sperren **Hingehen** vorher mit diesem Grund.

- **Kern.** `OK FREUNDSCHAFT` (`Tal.Tests --freundschaft`) vergleicht die Vorschau in 49 Fällen mit der Antwort von `GoMeet`: frei vor dem ersten Weg ohne Änderung am Spielstand, „Schon vorgemerkt.“ beim zweiten Weg, 6 Nachtwege mit „Bis du dort bist, schläft …“ in zwei Welten zu sechs Tageszeiten und während des Mähens „Erst den aktuellen Besuch abschließen.“, ohne dass das Mähen verschwindet. Die Trefferquote von **Hingehen** bleibt bei 40 von 42 Wegen.
- **Client.** `OK FREUNDE IM DORF` (`--tal-check --tal-freunde`) merkt Mähen vor und findet **Hingehen** im Seitenfenster und auf der Personenkarte gesperrt, beim Zeigen mit genau dem Grund des Kerns (2 Stellen). Nach dem Abbrechen ist **Hingehen** wieder frei.
- **Gegenproben.** Ohne die Prüfung des Gehauftrags in `MeetWalkBlock` scheitert die Kernprobe an „Zweites Hingehen wie die Vorschau“, weil die Vorschau frei meldet, während `GoMeet` „Schon vorgemerkt.“ antwortet. Ohne `FriendWalkBlock` am Knopf scheitert die Clientprobe an „Hingehen während des Mähens gesperrt mit „Erst den aktuellen Besuch abschließen.““, weil das Fenster nur den allgemeinen Hinweis zum Hingehen zeigt.

Windows und die persönliche Abnahme stehen aus.

### Geschichte der Region mit acht Orten im Umland

Neu in BP-093.03: Acht Orte aus der Geschichte des Tals liegen im Talwald und am Talbach. Jeder Streifzug kann einen davon entdecken, er kommt mit Eigentum und Zustand in Hofpost und Hofchronik.

- **Acht Orte.** Beim Start prüft der Kern Ziel, Jahreszeiten, steigende Schwellen und Textlängen der Orte. `OK GESCHICHTE DER REGION` geht eine feste Folge von Streifzügen durch Frühling, Sommer und Herbst. Jeder Gang entdeckt höchstens einen Ort, den Grenzstein nur ohne Laub, die Furt im Sommer und den Hohlweg im Herbst.
- **Hofpost, Hofchronik und Wertung.** Jeder Ort kommt mit Eigentum und Zustand in die Hofpost und als Eintrag Heimatkunde in die Hofchronik. Spurensuche, Heimatforschung und Chronik des Tals bringen zusammen 7 Ansehen. Laden nach jedem Gang vergibt nichts doppelt, ein älterer Spielstand ohne Geschichte lädt unverändert, acht falsche Speicherteile lehnt die Ladeprüfung ab.
- **Bedienung.** `OK UMLAND IM SPIEL` zeigt im Fenster **Umland** den Reiter **Geschichte** vor und nach zwei Orten, wählt einen Ort und führt mit **Zur Hofchronik** in die Chronik mit dem Filter Heimatkunde. **Zur Geschichte** in der Hofpost und die Hofsuche führen zum selben Reiter.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 15 mit Spiellogik, Hofpost und Gamepad beim Durchspielen

[Spielcode 28415dc51da4](https://github.com/themakina/Bloom-Prosper/commit/28415dc51da461058cfd96923eba3d896295292321ee4b62bac8a919023d52d9) · [Prüfstand 5db534e5ad72](https://github.com/themakina/Bloom-Prosper/commit/5db534e5ad721a989afaa51473f2fd23b22d12a38e93b86375aefdec4f69cf45) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung15-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung15-Linux.txt 'Sammellandung 15 mit der Spiellogik beim Durchspielen (Weidetränke mit der Gießkanne des Personals, Erfahrung an Offenstall und Bienenstand, Hofausbau, Bachfische in der Fischerei, jüngere Systeme im Dauerlauf), der Hofpost, die Marktmeldungen nur zu eigener Ware als neu zählt, und dem Gamepad in der Hofansicht unter Linux. Windows, echte Gamepads und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft [#237](https://github.com/themakina/Bloom-Prosper/pull/237) und die beiden Pakete aus [#236](https://github.com/themakina/Bloom-Prosper/pull/236), die mit [PR 239](https://github.com/themakina/Bloom-Prosper/pull/239) nach `main` kommen. Die Proben stehen unter [Spiellogik beim Durchspielen mit Weidetränke, Erfahrung, Hofausbau und Fischerei](#spiellogik-beim-durchspielen-mit-weidetränke-erfahrung-hofausbau-und-fischerei), [Hofpost zählt Marktmeldungen nur zu eigener Ware](#hofpost-zählt-marktmeldungen-nur-zu-eigener-ware) und [Gamepad in der Hofansicht](#gamepad-in-der-hofansicht). Die Einzelläufe `Spiellogik-Linux.txt`, `Hofpost-Markt-Linux.txt` und `Gamepad-Hofansicht-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Der Lauf hat 1358 OK-Zeilen, zwei mehr als die [Sammellandung 14 mit Wildküche aus den Funden des Umlands](#sammellandung-14-mit-wildküche-aus-den-funden-des-umlands) mit 1356. Neu sind die Zeilen `OK HOFPOST MARKT` und `OK Weidetiere · Gießkanne beim Personal`. `OK UMLAND` zählt zusätzlich die Bachfische in der Wertung Fischerei, `OK Meldungen und Zeitpunkt` Bienenstand und Offenstall im Hofausbau, `OK DAUERLAUF` die Griffe der jüngeren Systeme, `OK HOFPOSTGRUPPE` den erklärenden Filter der Hofpost und `OK EGOPAD` Sticks, Trigger und Fadenkreuz in der Hofansicht. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Spiellogik beim Durchspielen mit Weidetränke, Erfahrung, Hofausbau und Fischerei

Beim Durchspielen fielen ein Befund P0 an der Weidetränke und drei weitere Befunde an Erfahrung, Hofausbau und Fischerei auf. Der Dauerlauf spielt die jüngeren Systeme jetzt selbst.

#### Jüngere Systeme im Dauerlauf

Der [Dauerlauf](#speicherprobe-nach-den-zufallsgriffen-und-weltmarkt-im-dauerlauf) spielte Weidetiere, Streifzüge, Handelssorten, den runden Wiesenpinsel und das Dorf bisher nicht selbst. Eigene Griffe in `native/TalTests/LogicYoung.cs` bauen nach dem Bienenstand einen Offenstall, kaufen Schafe, Ziegen und Heu, füllen die Tränke, pflegen, misten, scheren, melken, sortieren verdorbenes Heu aus, bringen Mist zu Kompost, spinnen Wolle und machen Frischkäse und Joghurt. Sie gehen in Talwald und Talbach, kaufen Handelssorten und holen sie selbst ab, mähen, tragen ab und säen Rasen mit dem Pinsel, besuchen Nachbarn mit Gespräch und Geschenk, beliefern Dorfanfragen und wählen je Hof eine Frist für den Meisterbrief. Jeder Griff fragt zuerst die Vorschau. Lehnt der Befehl danach ab, ist das ein Befund P2, ändert eine Ablehnung den Hof, ein Befund P1. Ablehnungen, die nur der Befehl prüft, etwa der Weg spät am Abend, zählen getrennt. Speicherstände entstehen auch mitten im Streifzug und mitten in der Arbeit am Offenstall und auf der Wiese.

#### Weidetränke und Gießkanne

**Befund P0 (BP-052.02).** Auf vier von 13 Höfen ließ sich der Hof zwischen Tag 94 und Tag 159 nicht mehr speichern. Die Hofperson hatte die Gießkanne für die Weidetränke gefüllt, danach nahm eine Gießschicht des Personals dieselbe Kanne. Die Ladeprüfung lässt die Kanne nur einer Seite. Jetzt hält der Gang zur Tränke die Kanne wie der Gang an Herd und Komposter, und die Schicht wartet. Hält das Personal die Kanne, nennt das Fenster des Offenstalls den Grund wie an der Hühnertränke, und die Tränke wartet. Ältere Spielstände mit beiden Belegungen laden ohne den Tränkengang. `OK Weidetiere · Gießkanne beim Personal` prüft alle drei Wege und scheitert ohne die Korrektur an „Tränke wartet auf die Kanne“.

#### Erfahrung an Offenstall und Bienenstand

**Befund (BP-056.08).** Die Arbeit am Offenstall und am Bienenstand brachte keine Erfahrung, obwohl die Spieltipps jede selbst erledigte Arbeit dazu zählen. Tränken, Pflegen, Ausmisten, Scheren, Melken, Heu aussortieren, Spinnen, Durchsicht, Honigernte, Füttern und Kerzenziehen zählen jetzt zur **Tierhaltung**, Frischkäse und Joghurt zur **Küche** und Kompost vom Misthaufen zum **Gärtnern**. Käufe, Abgaben und Streifzüge zählen nicht. `OK FERTIGKEITEN` zählt 57 Handgriffe, die Proben der Imkerei und der Weidetiere prüfen die Punkte. Die Meldekarte nennt das Fach als „Arbeit mit den Tieren“. Ohne die Korrektur scheitern die Proben an „Zählende Handgriffe“ und „Durchsicht zählt zur Tierhaltung“.

#### Bienenstand und Offenstall im Hofausbau

**Befund (BP-094.01, BP-094.15).** Die Wertung **Hofausbau** der Hofchronik und der Teil Anlagen im Meisterbrief kannten neun Bauarten. Bienenstand und Offenstall kamen später ins Spiel und zählten nicht mit. Jetzt zählen elf Bauarten, die Grenze der Wertung steigt auf 11. Die Probe baut beide Anlagen, zählt zwei, prüft Meisterbrief und Laden. Ohne die Korrektur scheitert die Hofchronik an „Anlagen“.

#### Fische aus dem Talbach in der Fischerei

**Befund (BP-093.01).** Forellen und Barsche aus dem Talbach zählten nicht für die Wertung **Fischerei**. Jetzt zählen sie wie Karpfen und Schleien aus Teich und Dorfsee, auch für Anliegen der Talgeschichte, die Fische verlangen. Ohne die Korrektur scheitert `OK UMLAND` an „Bachfische in der Wertung Fischerei“.

#### Messung mit den neuen Griffen

Mit den Korrekturen blieben 16 Höfe über zusammen 64 Spieljahre mit vier bis zwölf Zufallsgriffen je Tag ohne Befund der Klassen P0 bis P2. Dabei entstanden 4.128 Speicherstände, davon 168 mitten im Streifzug und 272 mitten in der Arbeit am Offenstall, und 2.177 Speicherproben nach den Zufallsgriffen. Die Höfe kauften 9 bis 66 Weidetiere, machten 33 bis 102 Streifzüge und kauften 1 bis 22 Handelssorten. Tiere sterben im Lauf häufig und werden nachgekauft. Die Griffe füllen die Tränke höchstens einmal am Tag und kaufen Heu nur mit Rücklage, eine Probe mit voller täglicher Versorgung über ein Jahr fehlt.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --weidetiere
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --fertigkeiten
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --chronicle
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --umland
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 4 202 4 4
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 5 505 3 6
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 6 909 2 8
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 3 303 4 8
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 3 404 3 12
```

Windows und die persönliche Abnahme stehen aus.

### Hofpost zählt Marktmeldungen nur zu eigener Ware

Offener Punkt von BP-137.01: Beim Durchspielen eines neuen Hofs mit `Valley.NewFarm` standen ohne einen Blick in die Hofpost an Tag 5 elf und an Tag 9 schon 32 ungelesene Meldungen. Die meisten kamen von der Börse, den Nachbarhöfen und der Tagesnachfrage am Hofstand zu Waren, die der Hof gar nicht führt. Diese Meldungen erscheinen weiter, als neu zählen sie aber nur noch zu eigener Ware.

- **Kern.** `OK HOFPOST MARKT` (`Tal.Tests --hofpost`) prüft auf Hof 4711 die Regel `Guidance.OwnGood`: Die Startsaat zählt, Kopfsalat und Äpfel ohne Saat, Beet und Baum nicht. Saat im Haus, ein geplantes und ein gesätes Beet, Ware im Lager ab einer Einheit, ein eigener Obstbaum, heute Hergestelltes und ein Verkauf im Tagesbericht vor 14 Tagen zählen, ein leeres Los und eine Ernte vor 15 Tagen nicht. Zwölf Nächte ohne Spielzug ergeben 21 Marktmeldungen zu einzelnen Waren, davon 8 neu zu eigener Ware und 13 gelesen im Verlauf. Dieselbe Nacht mit einem Samen der gemeldeten Ware ergibt dieselbe Meldung ungelesen. Die Tagesnachfrage folgt derselben Regel, nach dem Laden bleibt die Zahl ungelesener Meldungen gleich.
- **Client.** `OK HOFPOSTGRUPPE` prüft zusätzlich, dass der Filter der Hofpost erklärt, wo die gelesenen Marktmeldungen stehen.
- **Durchspielen.** Mit derselben Spielprobe wie vor der Änderung stehen an Tag 5 sieben statt elf, an Tag 7 vierzehn statt 22 und an Tag 9 22 statt 32 ungelesene Meldungen. Den Rest bilden Auszeichnungen, Dorfleben, Angebote des Fachmarkts und Marktmeldungen zu eigener Ware. Die Spielprobe gehört nicht zum Prüflauf.
- **Gegenproben.** Zählt jede Marktmeldung als neu, scheitert die Kernprobe an „Tag 2 · neu · Börse · Das Wiesencafé kauft Ziegenjoghurt in größeren Mengen“. Ohne den Hinweis im Filter scheitert die Clientprobe an „Filter der Hofpost erklärt gelesene Marktmeldungen“.

Windows und die persönliche Abnahme stehen aus.

### Gamepad in der Hofansicht

Offener Punkt von BP-100.08: Beim Durchspielen mit dem Gamepad ließ sich der Hof nur aus der Ego-Ansicht bedienen. In der Hofansicht hatten Sticks und Trigger keine Aufgabe, **A** wählte nur die Leiste, und die Tastenübersicht nannte das Gamepad nicht. Jetzt schieben, drehen und zoomen Sticks und Trigger die Hofansicht über dieselben Kamerawege wie Tasten und Maus, **A** und **X** klicken am Fadenkreuz, **Y** wechselt die Ansicht und **Zurück** führt zum Hof.

- **Client.** `OK EGOPAD` (`--tal-check --tal-egopad`) gibt Sticks, Trigger und Knöpfe als Godot-Eingaben ohne echtes Gerät. In der Hofansicht schiebt der linke Stick die Kamera in einer halben Sekunde so weit wie **W** (8,9 m), halber Ausschlag halb so weit (0,50). Der rechte Stick dreht in einer halben Sekunde um 46 Grad wie die Maus nach rechts und blickt nach unten in 0,2 Sekunden 11 Grad steiler. **RT** zoomt in einer halben Sekunde auf 0,44 des Abstands heran, **LT** wieder heraus, der Spielstand bleibt dabei gleich. Nach dem Stick zeigt das Fadenkreuz die Bildmitte, **X** öffnet dort die Handgriffe am Wohnhaus, **B** schließt sie, und **A** öffnet dieselbe Karte wie ein Linksklick. Ein Mausklick nimmt das Fadenkreuz weg, danach wählt **A** wie bisher die Leiste und **Y** wirkt dort nicht. **Y** wechselt in die Ego-Ansicht und zurück, **Zurück** führt wie **H** zum eigenen Hof. Stick-Tempo 200 Prozent dreht doppelt so weit (92 Grad). Die Gamepadseite der Tastenübersicht zeigt neun Zeilen und den Regler, das Stick-Tempo bleibt im Fensterprofil, **Standardtempo** setzt 100 Prozent, Werte außerhalb von 50 bis 200 Prozent und ältere Profile werden begrenzt. Die Proben der Ego-Ansicht mit Totzone, Gehen, Blick sowie **A** und **X** am Fadenkreuz laufen unverändert mit.
- **Titelbild.** `OK TITELBILD` prüft die Gamepadseite bei jedem Fensterformat auf Schaltflächenregeln und Schriftbild, mit 981 statt 882 Zielen ohne Überlagerung.
- **Gegenproben.** Gibt `PadMove` in der Hofansicht nur die Tasten weiter, scheitert die Clientprobe an „Linker Stick schiebt die Hofansicht wie W, 0,0 statt 8,9 m“. Klickt **A** auch ohne Fadenkreuz in die Welt, scheitert sie an „Ohne Fadenkreuz wählt A in der Hofansicht die Leiste“. Ohne **Y** in der Menüsteuerung scheitert sie an „Y wechselt in die Ego-Ansicht“.

Windows, echte Gamepads und die persönliche Abnahme stehen aus.

## Sammellandung 14 mit Wildküche aus den Funden des Umlands

[Spielcode dd027762133a](https://github.com/themakina/Bloom-Prosper/commit/dd027762133a2d29e310608b5c798d82fd2b252fa9282adebb049da09ca6bcb9) · [Prüfstand 7f7f4af7f630](https://github.com/themakina/Bloom-Prosper/commit/7f7f4af7f6301b16603f493317be30f54c80750490b4d24782d4da8da37a7647) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung14-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung14-Linux.txt 'Sammellandung 14 mit der Wildküche: je Jahreszeit ein Glas aus den Funden des Umlands in der Hofküche, Reiter Umland und Wege zwischen Umland und Küche unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Wildküche aus [#234](https://github.com/themakina/Bloom-Prosper/pull/234), die mit [PR 235](https://github.com/themakina/Bloom-Prosper/pull/235) nach `main` kommt. Die Proben stehen unter [Gläser aus den Funden des Umlands](#gläser-aus-den-funden-des-umlands). Der Einzellauf `Wildkueche-Linux.txt` bleibt im Prüfordner und steht im Prüfstand als paralleler Nachweis dieses Laufs.

Der Lauf hat 1356 OK-Zeilen, zwei mehr als die [Sammellandung 13 mit Kohlpause im Saatplan](#sammellandung-13-mit-kohlpause-im-saatplan) mit 1354. Neu sind die Zeilen TESTNACHWEIS UMLAND und WILDKÜCHE. `OK UMLAND IM SPIEL` prüft zusätzlich die Wege zwischen Umland und Hofküche. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Gläser aus den Funden des Umlands

Neu in BP-093.02: Aus jedem Waldfund des Umlands kocht die Einkochküche ein Glas, Bärlauchpesto im Frühling, Heidelbeerkonfitüre im Sommer, Trockenpilze im Herbst und Schlehengelee im Winter.

- **Rezepte und Katalog.** Vier Gläser stehen als Rezepte mit Zutat, Menge, Herdkosten, Nächten, Haltbarkeit, Grundpreis und Abnehmer im Katalog. Beim Start prüft der Kern, dass jedes Glas mehr einbringt als Zutat und Herd kosten. `OK TESTNACHWEIS UMLAND` verbindet die 16 Katalogkarten der Waren, Fische, Tierkarten und Gläser mit dieser Probe.
- **Ein Glas je Jahreszeit.** `OK WILDKÜCHE` sammelt in jeder Jahreszeit im Talwald, setzt Bärlauchpesto, Heidelbeerkonfitüre, Trockenpilze und Schlehengelee in der eigenen Einkochküche an, holt die Gläser ab und verkauft sie am Dorfmarkt. Zutat, Herdkosten, Wasser und Frist werden je Glas einmal gebucht, Laden zwischen allen Schritten ändert nichts. Ein älterer Spielstand ohne Tagespreise der Gläser bleibt speicherbar.
- **Bedienung.** `OK UMLAND IM SPIEL` führt ohne Küche vom Fenster **Umland** über **Hofküche planen** in die Bauplanung und mit Küche über **Zur Hofküche** auf den Reiter **Umland** mit zwei Seiten. Ein Rezept ohne Fund verweist mit **Im Umland sammeln** zurück ins Umland. Das Bärlauchpesto wird über das Küchenfenster angesetzt und liegt nach dem Laden weiter am Herd.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 13 mit Kohlpause im Saatplan

[Spielcode aea2a703ba86](https://github.com/themakina/Bloom-Prosper/commit/aea2a703ba867d82c519cf56a0dd16f10be3fa40f57a9bd6ce606cb28a2d963c) · [Prüfstand b42c03e7f319](https://github.com/themakina/Bloom-Prosper/commit/b42c03e7f31978e91b68d781553d8392c6e8e336130bb2aef795f17426da897d) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung13-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung13-Linux.txt 'Sammellandung 13 mit dem gemerkten Saatplan, der Kohl auf einem Beet in laufender Kohlpause vor der Freigabe nennt, unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft Paket 15 aus [#226](https://github.com/themakina/Bloom-Prosper/pull/226), das mit [PR 233](https://github.com/themakina/Bloom-Prosper/pull/233) nach `main` kommt. Die Proben stehen unter [Kohlpause im Saatplan](#kohlpause-im-saatplan). Der Einzellauf `Kohlpause-Saatplan-Linux.txt` bleibt im Prüfordner und steht im Prüfstand als paralleler Nachweis dieses Laufs.

Der Lauf hat 1354 OK-Zeilen, eine mehr als die [Sammellandung 12 mit Bodenarten aus dem Weltmenü und Speicherprobe im Dauerlauf](#sammellandung-12-mit-bodenarten-aus-dem-weltmenü-und-speicherprobe-im-dauerlauf) mit 1353. Neu ist die Zeile KOHLPAUSE IM SAATPLAN. `OK KOHLPAUSE IM SPIEL` prüft zusätzlich die Warnung im Saatplan. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Kohlpause im Saatplan

Offener Punkt von BP-040.04: Der gemerkte Saatplan aus **Bedarf & Einkauf** nannte die Kohlpause nicht.

- **Kern.** `OK KOHLPAUSE IM SAATPLAN` merkt Brokkoli für ein Beet, das Romanesco gerade geräumt hat. `Valley.SowingPause` nennt „Kohlpause noch 28 Tage, Brokkoli verliert eine Gütestufe · Beet … ohne Pause“, mit derselben Regel wie Beetfenster und Zonenfenster. Radieschen, Salat und das Beet ohne Pause bleiben ohne Warnung. Die Warnung übersteht das Laden, nach einer anderen Aussaat auf dem Bereich entfällt sie.
- **Fenster.** `OK KOHLPAUSE IM SPIEL` öffnet den Saatplan über **Zum Saatplan** erst mit Radieschen, dann mit Brokkoli. Mit Brokkoli steht die Warnung in Rostrot über den Bodenzeilen, **Aussaat freigeben** nennt sie beim Zeigen zuerst und rückt mit allen Schaltflächen darunter tiefer. Die Bedienregeln finden keine Überlagerung. **Saatplan verwerfen** entfernt den Merkzettel wieder.
- **Gegenproben.** Liefert `SowingPause` keine Warnung, scheitern der Kern an „Warnung im Saatplan“ und der Client an „Warnung im Saatplan“. Rücken die Schaltflächen nicht nach unten, scheitert der Client an der Lage der Freigabe.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 12 mit Bodenarten aus dem Weltmenü und Speicherprobe im Dauerlauf

[Spielcode 2d5f436c7892](https://github.com/themakina/Bloom-Prosper/commit/2d5f436c78922770e595b97218809908eb4e1059c8f377cb375bc5d52e4c303b) · [Prüfstand 4802735c2612](https://github.com/themakina/Bloom-Prosper/commit/4802735c261220c18a6c1b87c197f6169a5c1a2927acba76d47d67a798547fd5) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung12-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung12-Linux.txt 'Sammellandung 12 mit dem Weg aus dem Weltmenü eines bepflanzten Sandbeets zu den Bodenarten und der Speicherprobe nach den Zufallsgriffen im Dauerlauf samt Weltmarkt auf Höfen mit KI unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft Paket 14 aus [#226](https://github.com/themakina/Bloom-Prosper/pull/226) und [#230](https://github.com/themakina/Bloom-Prosper/pull/230), die mit [PR 231](https://github.com/themakina/Bloom-Prosper/pull/231) nach `main` kommen. Die Proben stehen unter [Bodenarten aus dem Weltmenü eines Sandbeets](#bodenarten-aus-dem-weltmenü-eines-sandbeets) und [Speicherprobe nach den Zufallsgriffen und Weltmarkt im Dauerlauf](#speicherprobe-nach-den-zufallsgriffen-und-weltmarkt-im-dauerlauf). Die Einzelläufe `Bodenarten-Weltmenue-Linux.txt` und `Speicherprobe-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Der Lauf hat 1353 OK-Zeilen, so viele wie die [Sammellandung 11 mit Streifzug ins Umland, rundem Pinsel und Kohlpause im Zonenfenster](#sammellandung-11-mit-streifzug-ins-umland-rundem-pinsel-und-kohlpause-im-zonenfenster) mit 1353 ohne ihre Zusatzprobe `--tal-regen` (1407 mit ihr). Es gibt keine neuen Zeilen. `OK BENTONIT IM SPIEL` prüft zusätzlich den Weg aus dem Weltmenü, `OK DAUERLAUF` zählt die Speicherproben nach den Zufallsgriffen. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Bodenarten aus dem Weltmenü eines Sandbeets

Offener Punkt von BP-040.07: Das Fenster **Bodenarten** war nur über die Hofsuche erreichbar.

- **Weltmenü.** `OK BENTONIT IM SPIEL` teilt ein Beet an der Grenze von Sand und Lehm und sät auf beide Teile Möhren. Der Rechtsklick auf die Lehmfläche zeigt keinen Weg zu den Bodenarten. Der Rechtsklick auf die Sandfläche zeigt **Bodenarten ›**, beim Zeigen mit dem Grund „Sand trocknet schneller als Lehm …“. Zeilen, Sperren und Karte entsprechen dem Katalog. Der Klick öffnet die Bodenarten mit der Sandfläche als gewählter Fläche, Ansehen und Weg ändern den Hof nicht.
- **Reihenfolge im Weltmenü.** Ein leeres Beet führt weiter zur Saatwahl, ein Beet mit möglicher Kreuzung zur Kreuzung. Nur bepflanzte Beete mit Sand in der Mitte bekommen den neuen Weg, Hochbeete und Gewächshäuser nicht. `Valley.SandyPlot` nutzt dieselbe Mitte wie Liste und Angebot des Fensters. Die Prüfung aller Weltmenüs kennt **Bodenarten** als bekannten Verweis.
- **Gegenprobe.** Ohne den Weg im Weltmenü scheitert die Probe an „Weg zu den Bodenarten im Weltmenü“.

Windows und die persönliche Abnahme stehen aus.

### Speicherprobe nach den Zufallsgriffen und Weltmarkt im Dauerlauf

Nur die Prüfung ändert sich, das Spiel bleibt gleich.

**Speichern nach den Zufallsgriffen.** Der [Dauerlauf](#speichern-am-dorftermin-und-dauerlauf-mit-dorfleben) speichert einmal am Tag zu einer zufälligen Uhrzeit, aber immer vor den Zufallsgriffen des Tages. Die Griffe hängen oft neue Aufträge an Besuche und Gänge, die noch laufen, und bis zum nächsten Speichern ist alles erledigt. So blieb ein Fehler unentdeckt, den eine gezielte Probe vor der Sammellandung fand: Während eines Streifzugs ins Umland nahm die Hofperson weitere Aufträge an, danach ließ sich der Hof nicht speichern. Jetzt prüft der Lauf nach den Zufallsgriffen jedes Tages zusätzlich, ob der Hof speicherbar ist. Die Probe zieht keine Zufallszahl, deshalb verläuft jeder Hof genau wie vorher, die Kurzform im vollen Kernlauf meldet dieselben Zahlen und die Zahl der Proben.

**Weltmarkt auf Höfen mit KI.** Im Mehrhoflauf ist auf dem Hof, auf dem die KI selbst entscheidet, jetzt auch das [Weltmarkt-Modul](#weltmarkt-modul) an. Er beginnt mit einer Lesung und übernimmt je Spieljahr eine neue mit einem anderen Monat. Die Werte folgen festen Formeln, jedes vierte Jahr liegen Gemüse und Fisch an der Grenze von ±48 % zum Vorjahr, damit die Grundstimmung ihre Kappung erreicht. Eine abgelehnte Lesung ist ein Befund. Mit beiden Änderungen blieben die Höfe 777, 8696 und 16615 über je fünf Spieljahre mit acht Zufallsgriffen je Tag und die Höfe 4242, 12161 und 20080 über je drei Spieljahre mit zwölf Griffen ohne Befund der Klassen P0 bis P2, zusammen 24 Spieljahre mit 1.308 Speicherständen, 851 Speicherproben nach den Zufallsgriffen und zehn Weltmarktlesungen auf den beiden Höfen mit KI. Die Kurzform im vollen Kernlauf meldet dieselben Zahlen wie zuvor und dazu 49 Speicherproben. Gegenprobe vor der Landung des Umlands: Mit einem Streifzug-Griff im Dauerlauf und ohne dessen Korrektur meldete die Speicherprobe am sechsten Tag von Hof 263 „Spielstand nach Zufallsgriffen nicht speicherbar (Streifzug ins Umland)“, ohne die Speicherprobe lief derselbe Hof ein ganzes Jahr ohne Befund.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf-kurz
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 5 777 3 8
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 3 4242 3 12
```

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 11 mit Streifzug ins Umland, rundem Pinsel und Kohlpause im Zonenfenster

[Spielcode 3c729745b286](https://github.com/themakina/Bloom-Prosper/commit/3c729745b28697244ff1ac32919399771be8d2403db76da7188c687575cbd540) · [Prüfstand 7bcfd89ece4b](https://github.com/themakina/Bloom-Prosper/commit/7bcfd89ece4b6bba8c27cfb64f3f41b95809da41fba484a4d718e8fe7a1b58c0) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung11-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung11-Linux.txt 'Sammellandung 11 mit Streifzug ins Umland ohne weitere Aufträge unterwegs, rundem Pinsel für Mähen, Abtragen und Rasensaat samt Zusatzprobe Regenmorgen und Warnung im Zonenfenster vor dem Säen in eine Kohlpause unter Linux. Windows und persönliche Abnahme offen.' --tal-regen
```

In Entwicklung auf main, nicht in 1.6.0.0. Ein gemeinsamer Lauf prüft die Pakete aus [#223](https://github.com/themakina/Bloom-Prosper/pull/223), [#228](https://github.com/themakina/Bloom-Prosper/pull/228) und Paket 13 aus [#226](https://github.com/themakina/Bloom-Prosper/pull/226), die zusammen mit [PR 229](https://github.com/themakina/Bloom-Prosper/pull/229) nach `main` kommen. Jedes Paket hat darunter einen eigenen Abschnitt mit seinen Proben: [Streifzug ins Umland](#streifzug-ins-umland-mit-talwald-und-talbach) · [Runder Pinsel](#runder-mähpinsel-mit-fläche-aus-zehntelmetern) · [Kohlpause im Zonenfenster](#kohlpause-schon-im-zonenfenster). Die Einzelläufe `Umland-Linux.txt` (vor der Korrektur der Aufträge unterwegs), `Maehspur-Linux.txt` und `Rasenpinsel-Linux.txt` (runder Pinsel) sowie `Kohlpause-Zonenfenster-Linux.txt` bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Der Lauf hat 1407 OK-Zeilen, 58 mehr als die [Sammellandung 10 mit Speichern am Dorftermin, Dauerlauf mit Dorfleben und ruhigeren Fenstern für Garten und Gießen](#sammellandung-10-mit-speichern-am-dorftermin-dauerlauf-mit-dorfleben-und-ruhigeren-fenstern-für-garten-und-gießen) mit 1349. Davon bringt die Zusatzprobe `--tal-regen` 54 Zeilen mit, darunter `OK PINSELWAHL`. Neu im übrigen Lauf sind die Zeilen MÄHSPUR, UMLAND, UMLAND IM PREISSCHUTZ und UMLAND IM SPIEL. `OK UMLAND` nennt zusätzlich die 76 abgewiesenen Aufträge während der Streifzüge, `OK KOHLPAUSE IN DER ZONE` und `OK KOHLPAUSE IM SPIEL` prüfen die Warnung vor dem Auftrag, `OK ANSAAT 3D` malt mit dem runden Pinsel. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Streifzug ins Umland mit Talwald und Talbach

**Katalog und Wanderweg.** Der [Kern](../../native/TalTests/OutskirtsTests.cs) prüft sechs Waren mit Wochennachfrage, Käufern, Jahreszeiten und eigener Frist, ohne Beet und mit Herkunft „Umland“ im Ressourcenregister. Ein neuer Hof hat leere Plätze für Preis, Korb und Lager, aber keinen Abschnitt für das Umland im Spielstand. Auf Hof 263 liegt der Wanderweg am Nordrand bei 17/-36, frei und vom Landhaus aus erreichbar.

**Talwald und Talbach.** Im Frühling bietet der Talwald 3 bis 6 Bund Bärlauch ohne Kosten, die Vorschau ändert nichts. Die Figur geht zum Wanderweg, der Spielstand wird nach fünf Spielminuten draußen gespeichert und geladen. Danach liegen genau die festen Funde mit der Frist der Ware im Lager, hier 5 Bund, die Kasse bleibt gleich und Zähler und Hofchronik zählen den Fund. Ein zweiter Gang am selben Tag ist gesperrt. Ohne Angel ist der Talbach gesperrt. Mit Angel kostet die Tageskarte einmal 4,50 € im Haushaltsbuch, gefangen werden höchstens drei Fische, hier eine Forelle und ein Barsch. In der Betriebsrechnung tragen die beiden Fische die Karte wie der Fang am Dorfsee, als Aufwand des Tages erscheint sie nicht mehr. Nur an einem Wintertag, an dem kein Barsch beißt, bleibt sie Aufwand des Tages.

**Verkauf, Jahreszeiten und Grenzen.** Auf einer Kopie des Hofs gehen Bärlauch, Bachforelle und Flussbarsch über den Dorfmarkt, 7 Stück für 36,54 €, Bestand und Kasse ändern sich genau einmal. Volles Lager, Dämmerung um 21 Uhr, laufende Arbeit und ein erschöpfter Vorrat sperren den Gang. In Sommer, Herbst und Winter bietet der Wald Heidelbeeren, Maronenpilze und Schlehen mit neuem Vorrat, die Forelle nur im Frühling und Sommer. Ein Hof ohne Streifzug und ein echter Spielstand aus 0.2.0.14 laden ohne Abschnitt für das Umland, elf falsche Speicherteile lehnt das Laden ab. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --umland`. Die [Probe gegen Preismanipulation](../../native/TalTests/PriceGuard.cs) prüft fünf Vorschauen ohne Wirkung und je Ort einen Streifzug nach dem Laden mit denselben Funden und genau der angezeigten Zahlung. Ein zweiter Gang am selben Tag ist auch dort gesperrt.

**Bedienung.** Im [Spiel](../../native/Tal/OutskirtsChecks.cs) führt die Hofsuche mit „Talbach“ ins Fenster **Streifzug ins Umland**. Ohne Angel ist **Losgehen · Talwald** die Hauptschaltfläche, der Talbach ist gesperrt und nennt die Angel. Alle Zeilen passen in ihre Spalte. **Wanderweg zeigen** fährt die Kamera an den Wanderweg, der Wegweiser **Umland** dort öffnet dasselbe Fenster, das Ansehen ändert den Spielstand nicht. Nach dem Start ist die Figur unterwegs ausgeblendet, das Fenster nennt die Rückkehr, ein Spielstand im Wald lädt und bleibt unterwegs. Danach liegen die Funde mit ihrer Frist im Lager und die Figur ist zurück auf dem Hof. Mit Angel wird der Talbach zur Hauptschaltfläche, die Tageskarte wird einmal gebucht. Danach sind beide Orte für heute gesperrt, die Bedienregeln gelten ohne neue Befunde. Die Börse im Tal führt die sechs Waren mit Kurs, ihre Namen passen in alle Spalten. Kurzlauf: `--tal-check --tal-umland`.

**Korrektur nach dem Lauf.** Die Vorabprobe der Sammellandung 10 fand auf Hof 263, dass der Kern während des Streifzugs weitere Aufträge annahm, etwa Hingehen über das Weltmenü, Gehen, Wasser holen und Hacken. Danach lehnte das Speichern den Stand ab. Seither gilt der Streifzug in der Auftragsannahme wie das Angeln als Einzelbesuch. Die Gegenprobe in `--umland` versucht auf dem Hinweg und unterwegs im Talwald und am Talbach Gehen, Ego-Schritt, Hacken, Brunnen, eine Gießfläche und jeden Handgriff des Weltmenüs an je einem Ort jeder Art, zusammen 76 Versuche. Alle werden abgewiesen, der Streifzug bleibt der einzige Auftrag und der Stand bleibt speicherbar. Ohne die Korrektur bricht sie schon beim ersten Versuch ab. Der Einzellauf `Umland-Linux.txt` entstand vor der Korrektur, der Lauf der [Sammellandung 11 mit Streifzug ins Umland, rundem Pinsel und Kohlpause im Zonenfenster](#sammellandung-11-mit-streifzug-ins-umland-rundem-pinsel-und-kohlpause-im-zonenfenster) prüft sie.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein Streifzug je Jahreszeit mit Verkauf bleibt persönlich zu spielen.

### Runder Mähpinsel mit Fläche aus Zehntelmetern

**Kern.** `OK MÄHSPUR` aus dem [Kern](../../native/TalTests/HabitatTests.cs) zählt die runde Pinselspitze im Zehn-Zentimeter-Raster: Ø 1 m ergibt 0,81 m², Ø 3 m 7,09 m² und Ø 9 m 63,61 m². Ein Strich deckt in beide Richtungen dieselben Pixel, außerhalb der Karte keine. Auf hohem Gras liefern Vorschau und Auftrag für einen Klick mit Ø 3 m dieselbe Fläche. Jeder angeschnittene Meter trägt seinen Anteil in `TaskOrder.Share`, die Arbeitszeit folgt der Fläche, ein Anteil über 99 macht den Spielstand ungültig. Nach Laden und Arbeit ist die Mitte ganz gemäht, ein angeschnittener Randmeter nur anteilig, der Nachbar außerhalb unverändert. Ganze Meter ergeben dieselben Aufträge wie der bisherige Meterpinsel.

**Bedienung.** `OK RUNDPINSEL` aus dem [Spiel](../../native/Tal/SketchChecks.cs) klickt mit Ø 5 m auf die Wiese und liest 19,61 m² neben der Pinselgröße. Danach radiert die Probe die Mitte mit Ø 3 m aus und mäht. Fläche und Halte stimmen mit der Vorschau überein. Nach dem Laden ist die Mitte ungeschnitten, der Ring kürzer und ein Randmeter nur anteilig. `OK BLÜHSAUM` malt den Saum mit derselben runden Spur. `OK PINSELWAHL` aus der Zusatzprobe Regenmorgen malt zwei getrennte Mähstriche über echte Mausereignisse und vergleicht Fläche und gemähte Meter mit der tatsächlichen Spur. Abtragen, Spielrasen und Schattenrasen malen mit derselben Spitze, ihre Proben stehen unter [Gras abtragen und Rasen ansäen](#gras-abtragen-und-rasen-ansäen).

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --maehspur
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-gestalten
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-bench --tal-regen
```

Eine einmalige Sichtprüfung in der Cloud zeigte Vorschau, laufende Mahd und gemähtes Gras ohne Meterquadrate, ein automatischer Bildvergleich fehlt. Unter Windows ist dieser Stand weder gebaut noch gestartet. Die persönliche Abnahme steht aus.

### Kohlpause schon im Zonenfenster

Offener Punkt von BP-040.04: Das Zonenwerkzeug warnte erst in der Meldung nach dem Säen-Auftrag.

- **Zonenfenster.** `OK KOHLPAUSE IM SPIEL` öffnet nach Romanesco auf Beet 184 die **Mehrfachauswahl** und markiert dieses Beet und das Ausweichbeet 185. Mit **Radieschen** steht keine Warnung im Fenster. Mit **Brokkoli** steht unter der Saatwahl „Kohlpause auf Beet 184, dort eine Gütestufe weniger.“, **Zone speichern** und die Aufträge rücken darunter. Nach dem Speichern nennt **Aussäen** beim Zeigen dieselbe Warnung. **Gruppierung auflösen** entfernt die Probezone wieder. Trefferflächen und Bedienregeln bleiben ohne Befund.
- **Kern.** `OK KOHLPAUSE IN DER ZONE` prüft `Valley.PausedBeds` vor dem Auftrag: genannt wird nur das Beet mit Pause, Salat und das Beet ohne Pause bleiben ohne Warnung. Nach der Saat sind beide Beete besät und fallen aus der Warnung. Die Meldung nach dem Auftrag nutzt denselben Wortlaut aus `Valley.PauseWarning`.
- **Gegenproben.** Liefert `PausedBeds` keine Beete, scheitern die Kernprobe an „Warnung vor dem Auftrag“ und die Spielprobe an „Warnung im Zonenfenster“. Steht die Warnung im Fenster, ohne dass die Schaltflächen nach unten rücken, scheitert die Spielprobe an „Speichern bei 397 und 397“.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 10 mit Speichern am Dorftermin, Dauerlauf mit Dorfleben und ruhigeren Fenstern für Garten und Gießen

[Spielcode 02659da77a42](https://github.com/themakina/Bloom-Prosper/commit/02659da77a424ab18ea6a92fd31ba8e392c3bfecea147313f546d27964f71cfd) · [Prüfstand 21b385a473f4](https://github.com/themakina/Bloom-Prosper/commit/21b385a473f49cb78b175668e70a50aebdebf6d08581e44232d91795991da517) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung10-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung10-Linux.txt 'Sammellandung 10 mit Speichern am Dorftermin auf Höfen mit Dorfleben, Dauerlauf mit Dorfleben und ruhigeren Fenstern für Garten und Gießen mit erklärten Gießmengen unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Ein gemeinsamer Lauf prüft die Pakete aus [#225](https://github.com/themakina/Bloom-Prosper/pull/225) und [#226](https://github.com/themakina/Bloom-Prosper/pull/226), die zusammen mit [PR 227](https://github.com/themakina/Bloom-Prosper/pull/227) nach `main` kommen. Jedes Paket hat darunter einen eigenen Abschnitt mit seinen Proben: [Speichern am Dorftermin](#speichern-am-dorftermin-und-dauerlauf-mit-dorfleben) · [Garten und Gießen](#ruhigere-fenster-für-garten-und-gießen). Die Einzelläufe beider Pakete bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Der Lauf hat 1349 OK-Zeilen, so viele wie die [Sammellandung 9 mit Handelssorten aus dem Hofatlas im Fachmarkt](#sammellandung-9-mit-handelssorten-aus-dem-hofatlas-im-fachmarkt) mit 1349. Es gibt keine neuen Zeilen. Erweitert sind `OK DORFLEBEN` um das Speichern auf dem Weg zum Festplatz, `OK RUHIGE FENSTER` um die Gießkanne, `OK BLATTBILD`, `OK OBSTGLÄSER 3D` und `OK LESBARKEIT`. `OK DAUERLAUF` spielt jetzt einen neuen Hof wie im Spiel. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Speichern am Dorftermin und Dauerlauf mit Dorfleben

**Speichern während eines Dorftermins.** An einem Termin im [Dorfkalender](#feste-markttag-und-wanderhändler-im-dorf) gehen die Haushalte zu Plätzen vor dem Gasthof oder dem Fachmarkt. Lag ein solcher Platz auf Rasen statt auf einem Gemeindeweg, lehnte das Speichern den Hof mit „Ungültiger Tal-Spielstand (Besuchsziel)“ ab. Außerdem vergab das Spiel die Plätze in der Reihenfolge der Anfragen und merkte sie nur im Speicher. Nach dem Laden konnte ein Haushalt zuerst fragen und den Platz eines Nachbarn bekommen, dann lief der geladene Hof anders weiter. Jetzt vergibt der Kern die Plätze aller vier Haushalte je Tag in fester Reihenfolge, und die Ladeprüfung erkennt die Plätze an, die der heutige Termin dem Haushalt anbietet. Die Probe `--dorfleben` speichert, während ein Haushalt zu einem Platz auf dem Rasen geht, lädt und spielt beide Höfe eine Spielstunde Minute für Minute gleich weiter. Ohne die Korrektur scheitert sie mit „Besuchsziel“.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dorfleben
```

**Dauerlauf mit Dorfleben.** Bisher legte der [Dauerlauf](#dauerlauf-über-mehrere-spieljahre-und-spielstände-aus-1300) jeden Hof auf dem älteren Dorfplan ohne Dorfleben an. Jetzt beginnt er wie das Spiel mit Dorfkalender, Festen, Markttag, Wanderhändler und der Börse der Nachbarhöfe. Im Mehrhoflauf folgen reihum ein Hof, auf dem die KI-Module Wirtschaft, Welt und Dorfleben selbst entscheiden, und einer auf dem älteren Dorfplan. Die Kurzform im vollen Kernlauf spielt ein Jahr auf einem neuen Hof. Vor der Korrektur ließ sich Hof 1234 am Tag 24 und Hof 777 mit KI am Tag 163 nicht speichern, Hof 4242 mit KI lief nach dem Laden am Tag 217 anders weiter. Mit der Korrektur blieben diese drei und zehn weitere Höfe ohne Befund der Klassen P0 bis P2, zusammen 72 Spieljahre mit 3.819 Speicherständen, darunter ein Hof über zehn Jahre und drei Höfe mit 20 Zufallsgriffen je Tag.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf-kurz
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 6 31337 3 8
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 6 2026 3 12
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 4 9001 3 20
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 10 555 1 8
```

Windows und die persönliche Abnahme stehen aus.

### Ruhigere Fenster für Garten und Gießen

Punkt der Fertig-Liste „Die Fenster für Garten und Gießen sind sehr dicht beschrieben“ (BP-105.05) und lesbare Maße (BP-105.06).

- **Gießkanne.** `OK RUHIGE FENSTER` öffnet die Gießkanne. **Nach Bedarf**, **Voll gießen**, **Exakt bis Bedarf** und **Liter je Beet** nennen beim Zeigen ihre Gabe, etwa „Gießt genau bis zum Bedarf, auf 0,01 l genau. Das spart Wasser.“ Der Hinweis des Reglers **Ziel ab** nennt die Rundung auf ganze Liter, der des Mengenfelds die Teilmengen. Die grünen Fußzeilen darunter entfallen, eine ungültige Menge steht weiter rot im Fenster. Platten sind nur **Morgenrunde planen** oder **Gartenroute prüfen** und **Punkte wählen**. Das **Wasserbuch** ist wie am Brunnen ein Verweis.
- **Beet und Obstbaum.** `OK BLATTBILD` prüft im Beetfenster **Pflanzenbuch** und **Blattbild** als Verweise, `OK OBSTGLÄSER 3D` am Granatapfelbaum **Sorten im Hofatlas** und **Krone & Standort**. Ziele, Hinweise und Klickflächen bleiben gleich.
- **Maß ohne Umbruch.** `OK LESBARKEIT` hält „2 × 2 m.“ als ein Wort zusammen, „3 ×“ hängt an seiner Zahl. Reicht die Breite bis zum Malzeichen, beginnt das ganze Maß in „Eine Fläche aufziehen. Jedes Beet misst 2 × 2 m.“ die zweite Zeile. Auch eine Kurzangabe trennt vor „4 × 3 m“. Vorher brach der Hinweis unter **Beete anlegen** bei 1280 × 720 zwischen „2 ×“ und „2 m.“ um.
- **Gegenproben.** Ohne die Änderungen scheitern die Proben an „Gießmengen erklären sich beim Zeigen“, „Maß mit Malzeichen in einem Wort“, „Blattbild Secondary und Pflanzenbuch Secondary im Beetfenster als Verweise“ und „Hofatlas Secondary und Standort Secondary am Obstbaum als Verweise“. Steht nur das Wasserbuch wieder als Platte im Fenster, scheitert die Probe an „Gießkanne mit Platten Morgenrunde planen, Pflegepunkte, Wasserbuch“.

Windows und die persönliche Abnahme stehen aus.

## Sammellandung 9 mit Handelssorten aus dem Hofatlas im Fachmarkt

[Spielcode f73cdc370ed2](https://github.com/themakina/Bloom-Prosper/commit/f73cdc370ed2d03456bd73b2a1a90d1d47177e146a17b2903331f8272d984360) · [Prüfstand a14385a0c338](https://github.com/themakina/Bloom-Prosper/commit/a14385a0c338d7602fb21d898f9972b40dbe191a84e0ee4b9bfd658ca87e8cc8) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung9-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung9-Linux.txt 'Sammellandung 9 mit Handelssorten aus dem Hofatlas im Fachmarkt: Kauf, Lieferung in die Saatgutbank, Aussaat, Sortenversuch, Vorbestellung, Sortenkarte und Saatbilder unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Der Lauf prüft die Handelssorten aus [#196](https://github.com/themakina/Bloom-Prosper/pull/196), die mit [PR 224](https://github.com/themakina/Bloom-Prosper/pull/224) nach `main` kommen. Die Proben stehen unter [Handelssorten](#handelssorten-aus-dem-hofatlas-im-fachmarkt).

Der Lauf hat 1349 OK-Zeilen, 6 mehr als die [Sammellandung 8 mit Weltmarkt, KI-Spielleitung, Dauerlauf, Ego-Ansicht und Kohlpause](#sammellandung-8-mit-weltmarkt-ki-spielleitung-dauerlauf-ego-ansicht-und-kohlpause) mit 1343. Neu sind die Zeilen HANDELSSORTEN 3D, HANDELSSORTEN Hof, HANDELSSORTEN Katalog, HANDELSSORTEN Sortenversuch, HANDELSSORTEN Speicherstand, HANDELSSORTEN Vorbestellung und SORTENKARTE 3D, nicht mehr dabei GRUNDKULTUR 3D. Mit den Handelssorten zählen Fachmarkt, Anbau, Gartencenter, Lieferantenpreise, Markthalle, Marktliste und Regalgruppen mehr Artikel, der Preisschutz mehr Staffeln und die Logikprüfung nimmt einen anderen Zufallsweg. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Handelssorten aus dem Hofatlas im Fachmarkt

**Katalog und Preis.** Der [Kern](../../native/TalTests/TradeSeedTests.cs) verlangt 68 Handelssorten für 27 Kulturen aus `sort.json`, jede mit der genauen Pflanzenkennung ihrer Kultur, darunter zehn F1-Hybriden. Neu gegenüber der ersten Fassung sind die Sorten von Aubergine, Lauch, Pastinake, Schwarzwurzel, Radicchio und Romanesco. Nur vier Sorten weichen im Wuchstempo ab, weil ihr Angebot es belegt. Jede Sorte kostet wie die Saat ihrer Kultur, mit derselben Staffel und demselben Lieferanten, und steht am Ende des Regalplans. Dorfbewohner kaufen keine Sorten. Die übrigen 80 Saatgutnamen bleiben ohne Ersatzsaat. Kurzlauf: `--handelssorten`.

**Lieferung, Aussaat und Rückgabe.** Bestellte Saxa zählt unterwegs im Saatbedarf, die Lieferung legt in der Saatgutbank eine eigene Linie mit festen Erbanlagen an und wählt sie für die nächste Aussaat. Eine zweite Sorte ändert diese Wahl nicht. Zurück gehen nur freie Portionen. Saxa reift eine Nacht vor der Handelssaat, Superschmelz eine Nacht nach dem Kohlrabi. Die Erntecharge trägt die Sorte, aus samenfester Saxa wird sortenechte Saat. Gekaufte Sorten altern im Saatlager nicht, wie Handelssaat.

**Spielstand, Versuch und Vorbestellung.** Zehn beschädigte Sortenlisten werden abgewiesen. Radieschen „Parat“ lässt sich im Beetvergleich gegen Handelssaat prüfen, zweimal dieselbe Sorte nicht. Harzfeuer F1 lässt sich wie Tomatensaat vorbestellen und kommt als F1-Hybride an, Saat gibt es dann nur im Fachmarkt.

**Im Spiel.** Die [Clientprobe](../../native/Tal/TradeSeedChecks.cs) kauft Saxa und Harzfeuer F1, öffnet die Saatgutbank und wechselt in der Kulturwahl zur Tomate mit ihrer Sorte. Benennen, Auslese und Kreuzen sind mit Grund gesperrt, der Hof bleibt unverändert. Danach nennt der Saatplan der Tomate den gewählten Saatposten, und das gesäte Beet führt im Inspektor zur Saatgutbank, ohne eine Kreuzung anzubieten. Die [Hofatlasprobe](../../native/Tal/ContentChecks.cs) öffnet Harzfeuer F1 als eigene Sorte im Fachmarkt, Delikett bleibt ohne Erbsenersatz. Kurzlauf: `--tal-check --tal-content`. Die [Probe der Saatbilder](../../native/Tal/HallChecks.cs) verlangt für jede Sorte das Motiv ihrer Kultur.

Fachmarkt, Markthalle und Gartencenter zählen in diesem Lauf 342 Artikel. Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein Gartenjahr mit gekauften Sorten bleibt persönlich zu spielen.

## Sammellandung 8 mit Weltmarkt, KI-Spielleitung, Dauerlauf, Ego-Ansicht und Kohlpause

[Spielcode 8876bc23c58d](https://github.com/themakina/Bloom-Prosper/commit/8876bc23c58db5fe754cc9af94c50f379ced6f438834bd560a783cbe1f0cbbb2) · [Prüfstand 220fc68dbbfc](https://github.com/themakina/Bloom-Prosper/commit/220fc68dbbfca496338fae2506d001d03c959226db8b832cbde724414971ba53) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung8-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung8-Linux.txt 'Sammellandung 8 mit Weltmarkt-Modul und KI-Spielleitung, Dauerlauf wie im Spiel und hohen Seitenfenstern, Gleiten, Fachmarkt, Gamepad und Zeigen in der Ego-Ansicht sowie Kohlpause beim Vereinen geteilter Beete und beim Säen über eine Zone unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Ein gemeinsamer Lauf prüft sechs Pakete aus [#217](https://github.com/themakina/Bloom-Prosper/pull/217) mit [#215](https://github.com/themakina/Bloom-Prosper/pull/215), [#219](https://github.com/themakina/Bloom-Prosper/pull/219), [#221](https://github.com/themakina/Bloom-Prosper/pull/221) und [#208](https://github.com/themakina/Bloom-Prosper/pull/208) (Pakete 10 und 11), die zusammen mit [PR 222](https://github.com/themakina/Bloom-Prosper/pull/222) nach `main` kommen. Jedes Paket hat darunter einen eigenen Abschnitt mit seinen Proben: [Weltmarkt](#weltmarkt-modul) · [Spielleitung](#ki-spielleitung-im-dorfkalender) · [Dauerlauf](#dauerlauf-wie-im-spiel-und-hohe-seitenfenster-über-der-werkzeugleiste) · [Ego-Ansicht](#gleiten-fachmarkt-gamepad-und-zeigen-in-der-ego-ansicht) · [Beete vereinen](#kohlpause-beim-vereinen-geteilter-beete) · [Säen über eine Zone](#kohlpause-beim-säen-über-eine-zone). Die Einzelläufe der Pakete aus #219 und #208 bleiben im Prüfordner und stehen im Prüfstand als parallele Nachweise dieses Laufs.

Der Lauf hat 1343 OK-Zeilen, 11 mehr als die [Sammellandung 7 mit Regenschatten, Schlauchwagen, Bentonit, Ego-Mausblick, Kassenprognose und Einmünden an Wegen](#sammellandung-7-mit-regenschatten-schlauchwagen-bentonit-ego-mausblick-kassenprognose-und-einmünden-an-wegen) mit 1332. Neu sind die Zeilen EGOGLEITEN, EGOHALLE, EGOHOF, EGOPAD, EGOZEIGEN, KOHLPAUSE BEIM BEETUMBAU, KOHLPAUSE IN DER ZONE, SPIELLEITUNG, SPIELLEITUNG IM KALENDER, WELTMARKT und WELTMARKT FENSTER. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Weltmarkt-Modul

**Im Kern.** Die [Kernprobe](../../native/TalTests/WorldMarketTests.cs) liest sieben gleichwertige Formen einer Eurostat-Antwort im Format JSON-stat 2.0, dünn und dicht besetzt, mit Kennungen als Liste, Schnellschätzung, Monaten als `2026M11` und allen Einheiten, und übernimmt jedes Mal den November 2026 als jüngsten vollständigen Monat. Zwölf fehlerhafte Antworten, darunter falsches Land, falsche Einheit, Teuerung über 50 %, fehlende Teuerung aller Waren und abgeschnittener Text, lehnt sie mit Grund und ohne Ausnahme ab. Der Schalter wirkt nur mit Börse, ein neuer Monat schreibt genau eine Hofpost, das Ausschalten löscht die Lesung. Sechs Zwillingspaare spielen 112 Tage bei gleichem Wetter mit und ohne Modul: Die Kurse verschieben sich je Gruppe um den halben Abstand zur Teuerung aller Waren, Schnittblumen bleiben gleich, die Nachfrage bleibt im Band 0,82 bis 1,18. Jede Ware mit Kurs hat genau eine Gruppe oder steht bewusst ohne Weltmarkt. Zwölf beschädigte Spielstände werden abgelehnt.

**Kasse.** `--weltmarkt-balance 60 168` spielt den einfachen Hof der Balance-Messung in 60 Welten über drei Spieljahre mit Börse, jede Welt ohne Weltmarkt, mit der Novemberlesung und mit ihrem Spiegelbild, und vergleicht die Kasse nach einer Woche, an Tag 28 und am Ende. Das Ergebnis steht in [GAME_BALANCE.md](../../GAME_BALANCE.md) unter „Was ändert das Weltmarkt-Modul?“. Die Messung gehört nicht zum Prüflauf.

**Im Spiel.** Die [Clientprobe](../../native/Tal/WorldMarketChecks.cs) arbeitet mit einer Ersatzquelle und fester Uhr, ein Abruf ins Netz ist in Proben gesperrt. Sie öffnet den Weltmarkt über den Verweis in der Börse und über die Hofsuche „Inflation“, schaltet ihn ein, prüft Tabelle, Hofpost und den Zwischenspeicher `Weltmarkt.json` ohne Hofdaten, den Abruf von Hand höchstens einmal je Minute, das Verhalten bei Fehlern mit neuem Versuch nach 30 Minuten und das Ausschalten. Alle Texte passen in ihre Flächen, die Bedienregeln gelten für jede Schaltfläche.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --weltmarkt
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --weltmarkt-balance 60 168
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-weltmarkt
```

Der echte Abruf bei Eurostat, die Prüfung unter Windows und die persönliche Abnahme fehlen.

### KI-Spielleitung im Dorfkalender

**Planung im Kern.** Der [Kern](../../native/TalTests/DirectorTests.cs) spielt `Tal.Tests --spielleitung` 120 Tage mit Bloom Dynamics täglich automatisch. Die Spielleitung trägt Markttage und Wanderhändler mit mindestens zwei freien Tagen zu Festen und anderen Terminen ein, der Dorfrat schweigt. Vorschläge liegen drei bis vierzehn Tage voraus, „kein neuer Termin“ ist immer dabei. Jeder Anlass passt zu jeder gefragten Ware in Einzahl und Mehrzahl. Tiefer Kurs, Vorrat und Überangebot heben einen Termin mit „… an der Börse bei −15,0 %“, „Bis dahin … auf dem Hof“ und „Überangebot bei …“. Das Modell wählt einmal am Tag aus der gespeicherten Auswahl, bei Zeitlimit, Dienstfehler und ungültiger Antwort bleibt die Kernregel. Klassisch gibt am nächsten Morgen an den Dorfrat zurück, eingetragene Termine bleiben. Laden behält Auswahl und Verlauf, beschädigte Spielstände werden abgelehnt. Preise, Bestände und die Zufallsfolge des Hofs bleiben wie ohne Spielleitung.

**Im Kalender.** Im [Spiel](../../native/Tal/DirectorChecks.cs) prüft `--tal-check --tal-spielleitung` die Fußzeile des Dorfkalenders für Dorfrat, Spielleitung und lokales Modell, den Anlass am Termintag und die Rückgabe an den Dorfrat. Alle Fassungen der Fußzeile und jeder Anlass mit jeder Ware passen ohne Kürzung. Ansehen ändert den Spielstand nicht.

**Messung.** `Tal.Tests --spielleitung-messung 60 112` vergleicht 60 Welten über 112 Tage: Der Dorfrat plant je 28 Tage 2,12 Markttage und 1,53 Händler mit 7,0 Tagen Abstand und 41 % Gedränge, die Spielleitung 1,46 Markttage und 1,75 Händler mit 8,2 Tagen Abstand ohne Gedränge.

Unter Windows ist dieser Stand weder gebaut noch gestartet, die persönliche Abnahme fehlt.

### Dauerlauf wie im Spiel und hohe Seitenfenster über der Werkzeugleiste

**Talgeschichte, Hofpost, Steuer, Kredit und Imkerei im Dauerlauf.** Das Spiel beginnt für jeden Hof die Talgeschichte und lässt die Hofpost nach jedem Bild auf neue Möglichkeiten, Warnungen und Hofmeldungen schauen. Der [Dauerlauf](#dauerlauf-über-mehrere-spieljahre-und-spielstände-aus-1300) spielte bisher ohne beides. Jetzt beginnt er jeden Hof mit der Talgeschichte samt Anliegen aus dem Dorf und ruft die Hofpost nach jedem Abschnitt des Tages auf. Ab dem zweiten Jahr meldet der Hof die Steuerpflicht an und gibt einige Tage nach dem Jahresende die Erklärung ab. Er wählt das Kreditprofil „Normal“ mit Stundung, Umschuldung und Sanierungsverfahren, aber ohne Betriebsaufgabe. Er leiht in der Kassenflaute und gelegentlich für den Ausbau, stundet manche Rate, verlängert manche Laufzeit und löst bei voller Kasse ab. Zum Ausbau gehört jetzt ein Bienenstand. Der Hof kauft im Frühling ein Volk, sieht es durch, füttert es vor dem Winter, erntet Honig und zieht aus den Wachsplatten Kerzen. Bisher stellten weder der Dauerlauf noch das Zufallsspiel eine Beute auf, die Imkerei lief also nie über mehrere Jahre mit Speichern und Laden. Seit der Bienenstand dazugehört, erreichen auch die Zufallsgriffe die Arbeiten an der Beute. Alles läuft über die gewöhnlichen Befehle, mit Speichern und Laden an jedem Tag. Der volle Kernlauf nennt in `OK DAUERLAUF` das erreichte Kapitel. Fünf Höfe mit den Startwerten 101 und 8020 über vier, 2025 und 9944 über fünf und 5150 über sechs Spieljahre blieben mit zusammen 1.289 Speicherständen ohne Befund der Klassen P0 bis P2. Jeder Hof erreichte Kapitel 12 der Talgeschichte, nahm 2 bis 8 Kredite auf, gab 2 bis 4 Steuererklärungen ab und brachte sein Volk über jeden Winter, mit 258 bis 475 Gläsern Honig.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf-kurz
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 4 101 2 6
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 5 2025 2 10
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 6 5150 1 8
```

**Hohe Seitenfenster über der Werkzeugleiste.** Mit einem vorübergehenden Ladeweg öffnete die Formatprüfung `--tal-schalter` alle Fenster an zwei gewachsenen Höfen, einem Hof aus 1.3.0.0 nach zwölf und einem aus 1.6.0.0 nach elf Spieljahren, je in drei Bildformaten und drei Skalierungen. Bei 1280 × 720 mit Seitenfenster 113 % und Schrift 120 % lag der Verweis „Abholungen zur Arbeit“ in Arbeitsliste und Arbeitsplan über den Schaltflächen „Handel“ und „Land“ der Werkzeugleiste, solange ein Liefervertrag lief. Eine zweite vorübergehende Probe öffnete die Fenster, die die Formatprüfung nicht kennt, an zwei Höfen nach einem weiteren Jahr mit Bienenstand, Steuer, Kredit und geteilten Beeten. Dort lagen im selben Format „Alle Kapitel“ und „Talgeschichte anheften“ im Kapitel der Talgeschichte sowie „Entwurf verwerfen“ im Fenster Sitzplatz über denselben Schaltflächen. Jedes Seitenfenster wird zuerst für die Grundhöhe von 590 Punkten gesetzt. Nur Garten, Auswahl und Regenstation rückten danach für ihre tatsächliche Höhe zusammen. Jetzt gilt das für jedes höhere Seitenfenster, es endet über der Werkzeugleiste. Arbeitsplan mit Vertrag und Sitzplatz gibt es so schon in 1.6.0.0, die Talgeschichte erst auf main. Die Probe der Abholarbeit öffnet Liste und Plan mit Vertrag, die Probe der Talgeschichte ein Kapitel, beide in diesem Format. Die Formatprüfung öffnet zusätzlich Talgeschichte und Sitzplatz in allen Formaten und Skalierungen und zählt zwei Ansichten mehr. Jede der drei Proben scheitert ohne die Korrektur. Sonst zeigten die Fenster der Höfe keine gekürzte Beschriftung, keinen zu schwachen Kontrast und nur eine weitere Überlagerung: Im Fenster eines Obstbaums ragten „Sorten im Hofatlas“ und „Krone & Standort“ vier Punkte in „Kamera zentrieren“, in jedem Format und seit 1.3.0.0. Beide Knöpfe stehen jetzt acht Punkte höher. Die Probe der Obstgläser prüft das Fenster des Baums mit reifen Früchten und scheitert ohne die Korrektur.

```bash
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-personal
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-geschichte
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-schalter
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-content
```

Windows und die persönliche Abnahme stehen aus.

### Gleiten, Fachmarkt, Gamepad und Zeigen in der Ego-Ansicht

**Gleiten an Kanten.** Die [Gleitprobe](../../native/Tal/EgoSlideChecks.cs) stellt die Hofperson vor eine gerade, dünne Kante aus fünf belegten Feldern mit freiem Raum dahinter und vor eine Hauswand, deren Tür nur um das Haus herum erreichbar ist. Schräg mit 45 Grad gleitet sie ohne Meldung an der Kante entlang und hält beim Loslassen an. Gerade dagegen und mit etwa 14 Grad bleibt sie mit „Dieser Platz ist blockiert.“ stehen, ohne Umweg. Zurück gleitet sie in die Gegenrichtung, weg von der Kante geht sie schräg wie bisher, gegen die Hauswand bleibt sie stehen.

**Fachmarkt aus der Ego-Ansicht.** Die [Hallenprobe](../../native/Tal/EgoHallChecks.cs) öffnet **Markt** in der Ego-Ansicht. Die Hofperson geht selbst zur Wagenstation, unterwegs schaut der Blick in die Laufrichtung. Wagen- und Kassenschild sind unter 1,6 m Abstand ausgeblendet. Kasse und Wareneingang wechseln nur das Fenster, Wagen nehmen und **Einpacken** am Kompostregal lassen die Ego-Ansicht stehen. Danach fängt der Mausblick den Zeiger wieder, **W** geht durch den Gang. Folgen der eigenen Figur bleibt in der Ego-Ansicht, Folgen von Mira und die Nahansicht verlassen sie. Der Marktweg aus der Hofansicht ist unverändert.

**Ein Hoftag aus der Ego-Ansicht.** Die [Hofprobe](../../native/Tal/EgoFarmChecks.cs) geht mit **W** ein paar Schritte vom Beetplatz weg und zurück, legt ein Beet an, sät Radieschen und gießt mit freiem Zeiger im Werkzeugfenster, ruht bis zur Reife, erntet mit einem Klick am Fadenkreuz und verkauft auf dem Marktweg. Die Ego-Ansicht bleibt in jedem Bild erhalten.

**Gamepad.** Die [Gamepadprobe](../../native/Tal/EgoPadChecks.cs) gibt Sticks und Knöpfe als Godot-Eingaben ohne echtes Gerät. In der Hofansicht bleiben die Sticks ohne Wirkung, kleine Ruhewerte fängt die Totzone ab. Der linke Stick geht in Blickrichtung und hält beim Loslassen, der rechte dreht und neigt, auch mit **Neigen umkehren**, ohne den Spielstand zu ändern. **A** geht zum Boden am Fadenkreuz, **X** öffnet dort das Weltmenü, mit offenem Menü klickt **A** nicht in die Welt, **B** schließt es. Ohne Mausblick zeigen Stick und **A** das Fadenkreuz, eine Mausbewegung nimmt es weg.

**Zeigen.** Die [Zeigeprobe](../../native/Tal/EgoShowChecks.cs) dreht die Hofperson vom nahen Brunnen weg. **Kamera zentrieren** im Objektfenster dreht den Blick auf unter ein Grad zu ihm, wählt ihn aus und lässt die Ego-Ansicht stehen. Ohne Auftrag bleibt der Blick stehen, **W** führt danach näher heran. **H** dreht zum Wohnhaus. Der ferne Fachmarkt auf der Minikarte und ein ferner Ort springen in die Hofansicht, aus der Hofansicht zentriert der Knopf wie bisher.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-egogleiten
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-egohalle
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-egohof
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-egopad
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-egozeigen
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Wie der Hof aus den Augen der Hofperson im laufenden Bild wirkt, ist nicht geprüft. Unter Windows ist dieser Stand weder gebaut noch gestartet. Echte Maus, Touchpad und Gamepads sowie ein Hoftag unter Windows bleiben offen, siehe [Roadmap](../../ROADMAP.md#wie-spielt-sich-der-hof-aus-der-ego-ansicht).

### Kohlpause beim Vereinen geteilter Beete

Offener Punkt aus BP-040.04, Teil von BP-040.06.

- **Vereinen.** `OK KOHLPAUSE BEIM BEETUMBAU` teilt ein Beet, zieht Romanesco nur auf der abgeteilten Fläche und räumt sie. Zwei Tage später vereint **Alle Bereiche vereinen** beide Teile unter der ursprünglichen Nummer. Das ganze Beet trägt danach den Räumungstag der Romanesco-Fläche, die Meldung endet mit „Kohlpause noch 26 Tage“, und das Beetfenster warnt vor einer Kohlsaat. Vorher behielt das vereinte Beet nur den Räumungstag des Hauptteils und die Pause war verloren.
- **Teilen.** Nach dem Laden teilt die Probe das Beet quer. Beide Teile tragen dieselbe Pause. Danach lädt sie den Hof noch einmal.
- **Gegenprobe.** Ohne die Übernahme scheitert die Probe an „Zusammenlegen behält die Kohlpause“, die Meldung lautet nur „Die Bereiche bilden wieder eine gemeinsame Anbaufläche.“

### Kohlpause beim Säen über eine Zone

Offener Punkt aus BP-040.04.

- **Zone mit zwei Beeten.** `OK KOHLPAUSE IN DER ZONE` räumt Romanesco auf einem Beet und speichert es mit einem zweiten Beet ohne Pause als Zone mit Brokkoli. **Aussäen** über die Zone meldet „Aussäen · 2 von 2 Beeten · Kohlpause auf Beet 184, dort eine Gütestufe weniger“. Das zweite Beet steht nicht in der Meldung. Vorher nannte die Meldung die Pause nicht.
- **Folge der Saat.** Nach beiden Saaten trägt nur das Beet mit Pause den Abzug, wie bei einer Saat über das Beetfenster. Danach lädt die Probe den Hof.
- **Gegenprobe.** Ohne die Warnung scheitert die Probe an „Warnung beim Säen über die Zone“, die Meldung lautet nur „Aussäen · 2 von 2 Beeten“.

## Sammellandung 7 mit Regenschatten, Schlauchwagen, Bentonit, Ego-Mausblick, Kassenprognose und Einmünden an Wegen

[Spielcode 9a72f1294950](https://github.com/themakina/Bloom-Prosper/commit/9a72f12949500e24e9af5a21b7d713af208b9eed1d8c3c9f4b2cf94718cab40c) · [Prüfstand 83c972b9f088](https://github.com/themakina/Bloom-Prosper/commit/83c972b9f088735ebbfa63e2ab24499a3689cb4b400733ecc71fb6b2d552f056) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung7-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung7-Linux.txt 'Sammellandung 7 mit Regenschatten am Gebäude und Regenmessern, Schlauchwagen am Brunnen, Bentonit auf sandigen Teilflächen, Mausblick, Händen und Werkzeug in der Ego-Ansicht, Kassenprognose ohne Kühlstrom nach der höchsten Kühldauer und Einmünden an gezeichneten Wegen mit Wegfeldern in der Vorschau und anderem Belag unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Ein gemeinsamer Lauf prüft acht Pakete aus [#193](https://github.com/themakina/Bloom-Prosper/pull/193), [#194](https://github.com/themakina/Bloom-Prosper/pull/194), [#200](https://github.com/themakina/Bloom-Prosper/pull/200), [#213](https://github.com/themakina/Bloom-Prosper/pull/213) und [#208](https://github.com/themakina/Bloom-Prosper/pull/208) (Pakete 6 bis 9), die zusammen mit [PR 218](https://github.com/themakina/Bloom-Prosper/pull/218) nach `main` kommen. Jedes Paket hat darunter einen eigenen Abschnitt mit seinen Proben: [Regenschatten](#regenschatten-am-gebäude) · [Schlauchwagen](#schlauchwagen-am-brunnen) · [Bentonit](#bentonit-auf-sandigen-teilflächen) · [Ego-Ansicht](#mausblick-hände-und-werkzeug-in-der-ego-ansicht) · [Kassenprognose](#kassenprognose-ohne-kühlstrom-nach-der-höchsten-kühldauer) · [Einmünden](#abzweig-und-kreuzung-an-gezeichneten-wegen-mit-einmünden) · [Wegfelder](#gemeinsame-wegfelder-beim-einmünden-einrahmen) · [Belag](#einmünden-bei-anderem-belag).

Der Lauf hat 1332 OK-Zeilen, 10 mehr als die [Sammellandung 6 mit Ortsklima, Meisterbrief, Freundschaft, Waldaustrieb und Nachbarhöfen](#sammellandung-6-mit-ortsklima-meisterbrief-freundschaft-waldaustrieb-und-nachbarhöfen) mit 1322. Neu sind die Zeilen BENTONIT, BENTONIT IM SPIEL, EGOHÄNDE, EGOMAUS, REGENMESSER FENSTER, REGENSCHATTEN, SCHLAUCHWAGEN, SCHLAUCHWAGEN IM SPIEL, WEGEINMÜNDUNG und WEGEINMÜNDUNG 3D. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Eintrag der Sammellandung 7 im Prüfstand

Der Lauf begann auf dem Spielcode der Sammellandung 6, bevor deren Ergebnis-Commit bestand. Er steht deshalb wie ein Lauf auf einem Nachbarzweig als `parallel` mit Spielcode `9a72f129` und Ergebnis `83c972b9` im [Prüfstand](../Hofgarten/Pruefstand.json). Spielcode des Prüfstands ist [`e50f15e4`](https://github.com/themakina/Bloom-Prosper/commit/e50f15e417b3fe4b6c70c1785894a04dc50a75c7bc6038a9ce0f69d3f9b0e461), der Stand mit der Landung 6 ohne Unterschied in Spiel- und Testdateien, Ergebnisstand ist [`49e523b1`](https://github.com/themakina/Bloom-Prosper/commit/49e523b1e3761e1e0861c945e42a23bd02934657c925e723d9acc5c9c4f4980b). Dort liegen auch die Einzelprotokolle der gelandeten PRs wieder im Prüfordner, als parallele Nachweise mit ihrem eigenen Spielcode und Ergebnis: [Einmünden bei anderem Belag](Tests31/Einmuendung-Belag-Linux.txt), [Kassenprognose nach der höchsten Kühldauer](Tests31/Kuehlprognose-Hoechstdauer-Linux.txt), [Einmünden an Wegen](Tests31/Wegeinmuendung-Linux.txt) und [Wegfelder in der Vorschau](Tests31/Wegfelder-Vorschau-Linux.txt), aus der Sammellandung 6 [Dauerlauf mit Ortsklima](Tests31/Dauerlauf-Ortsklima-Linux.txt), [Nachbarhöfe am Markt](Tests31/Konkurrenz-Linux.txt) und [Waldaustrieb](Tests31/Waldaustrieb-Linux.txt). Künftige Sammellandungen behalten die Einzelprotokolle und tragen sie gleich so ein.

### Regenschatten am Gebäude

**Dach und Tropfenbahn.** Der [Kern](../../native/TalTests/RainShadowTests.cs) prüft das Satteldach des Landhauses mit Traufe 2,79 m, First 4,54 m und Überständen von 47 und 36 cm, das Gewächshaus ohne Überstand, das Pultdach des Schuppens, das zur Tür ansteigt, einen breiteren Schuppen mit zwei Feldern und den Brunnen ohne Dach. Senkrechter Regen erreicht den Platz unter der Traufe nicht, 5 cm vor der Dachkante schon. Wind gegen die Wand treibt Regen unter den Überstand, Wind über das Haus hält ihn ab. Bei 8 m/s endet der Schatten hinter dem Landhaus 5 m hinter der Dachkante, im Haus kommt nichts an. Sieben Punkte an einem Schuppen geben in vier Richtungen und vier Schrägen, also in 112 Vergleichen, im Gebäudemaß und im Tal dieselbe Antwort.

**Beete und Pflanzenrat.** Auf Hof 263 bekommt ein Radieschenbeet vor der Südwand des Landhauses an einem echten Regentag 5 % des Regens und genau 40 Punkte Bodenfeuchte je Millimeter, ein Beet weit draußen wird satt. Die Tagesmenge ist die des Hofklimas. Ein zweiter Aufruf am selben Tag und das Laden am Regentag geben nichts dazu. Bei Regen in der Ansage nennt der Pflanzenrat vor der Wand den Anteil mit dem Wind von morgen, draußen kommt alles an.

**Regenmesser.** Ohne Kauf lehnt der Kern Umstellen, Tauschen und Ablesen ab. Ohne Geld und mit einem veralteten Angebot bucht er nichts, der Kauf kostet einmal 12,00 €, steht im Anlagenbuch und stellt die Becher ins Freiland ohne Dach in 12 m und unter die Nordtraufe des Landhauses. Ein zweiter Kauf ist gesperrt. Zur Wahl stehen sieben Plätze: Freiland, vier Seiten des Landhauses mit Namen nach der Himmelsrichtung und zwei Beete. Umstellen ist kostenlos und gesperrt für einen dritten Becher, einen verschwundenen oder belegten Platz und einen Becher mit Inhalt. Am Regentag sammelt jeder Becher den Anteil seines Platzes, auch nach dem Laden und nach dem Tauschen. Ablesen ist ein Arbeitsgang von einer Spielminute mit Eintrag, Meldung und leerem Becher, ein unterwegs umgestellter Becher wird nicht abgelesen. Über 40 mm läuft ein Becher über. Verschwindet das Beet unter einem Becher, steht er am nächsten Morgen leer am ersten freien Platz und der Bericht der Nacht nennt das. Acht falsche Speicherteile lehnt das Laden ab, ein Hof ohne Kauf speichert kein Zusatzobjekt. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --regenschatten`. Die [Probe gegen Preismanipulation](../../native/TalTests/PriceGuard.cs) führt den Kauf als Vorschau, Entscheidung und Angebot über Mitternacht.

**Bedienung.** Im [Spiel](../../native/Tal/RainChecks.cs) stimmen die Dachmaße des Kerns mit 17 Modellen überein: fünf Ausführungen des Landhauses, Einkochküche, Hühnerstall, Gewächshaus und neun Schuppengrößen. Aus der Wetterstation führt **Regenmesser** ins Fenster, das ohne Kauf den Nutzen erklärt und den Spielstand nicht ändert. Ohne Geld ist der Kauf gesperrt, mit Geld bucht er einmal. Die Probe wählt die Südtraufe, zeigt sie, stellt Becher 2 kostenlos um und tauscht. Am Regentag ist das Tauschen gesperrt, **Ablesen** geht hin und meldet Platz und Menge. Die Karte „Regenmesser“ im Hofatlas zeigt den Regen am Beet und führt ins Fenster, ebenso die Hofsuche. Alle Platznamen, Mengen und Vergleichssätze passen in die Spalte, die Bedienregeln gelten ohne neue Befunde. Kurzlauf: `--tal-check --tal-regenschatten`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein Regentag mit Wind, zwei Regenmessern und einem Beet an der Hauswand bleibt persönlich zu prüfen.

### Schlauchwagen am Brunnen

**Schlauchweg.** Der [Kern](../../native/TalTests/HoseTests.cs) misst auf einer Prüfkarte mit zwei schmalen Gängen 9 m freien Weg als erreichbar und 11 m Umweg zu einem Feld in 3 m Luftlinie als zu weit. Auf freier Fläche kostet ein schräger Schritt √2 m. Neben einem Pfosten führt der Schlauch außen herum, weil schräge Schritte freie Schultern brauchen.

**Kauf und Reichweite.** Auf Hof 263 erreicht der Schlauch ohne Kauf kein Beet. Der Kauf kostet einmal 39,00 €, steht als Ausrüstung im Anlagenbuch, ein zweiter Kauf und ein Hof mit zu wenig Geld sind gesperrt. Ein Beet in 8,7 m und ein großes Beet in 5,7 m Schlauchweg sind erreichbar, ein Beet in 13 m und eines hinter dem Landhaus mit 10,2 m Schlauchweg bei 8,6 m Luftlinie nicht.

**Gießen.** Mit leerer Kanne gießt die Figur das nahe Beet einmal ohne und einmal mit Wagen auf demselben Hof. Mit Wagen läuft sie 11 m statt 14,3 m, Wasser, Brunnen, Kanne und Feuchte sind gleich, der Wagen zählt eine Füllung und 3,3 m gesparten Weg. Das ferne Beet gießt sie über den Brunnen. Am großen Beet füllt sie dreimal am Beet, so wie es Gartenrunde und Morgenrunde vorher zählen, Weg und Zeit der Vorschau treffen die Arbeit. Ein Spielstand mitten in der Füllung am Beet lädt und gießt fertig. Mira und das Gießen von Bäumen nutzen den Schlauch nicht, bei Dauerfrost ist er eingefroren. Sechs falsche Speicherteile lehnt das Laden ab, ein Hof ohne Kauf lädt ohne Zusatzobjekt. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --schlauchwagen`. Die [Probe gegen Preismanipulation](../../native/TalTests/PriceGuard.cs) führt den Kauf als Vorschau, Entscheidung und Angebot über Mitternacht.

**Bedienung.** Im [Spiel](../../native/Tal/HoseChecks.cs) führt die Brunnenkarte über **Schlauchwagen** ins Fenster. Ohne Kauf zeigt es fünf Beete mit ihrem Schlauchweg auf zwei Seiten, ein Klick auf ein Beet führt die Kamera hin, das Ansehen ändert den Spielstand nicht. Ohne Geld ist der Kauf gesperrt, mit Geld bucht er einmal. Danach gießt die Figur das nahe Beet mit Füllung am Beet und das ferne über den Brunnen, Morgenrunde und Gartenrunde zählen die Füllung am Schlauch. Die Hofsuche führt ins Fenster, am ersten Frosttag bleibt es erreichbar. Alle Längen und Zustandszeilen passen in ihre Spalte, die Bedienregeln gelten ohne neue Befunde. Kurzlauf: `--tal-check --tal-schlauchwagen`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein Gießtag mit Schlauchwagen bleibt persönlich zu prüfen.

### Bentonit auf sandigen Teilflächen

**Teilung und Sperren.** Der [Kern](../../native/TalTests/BentoniteTests.cs) sucht ab Hof 263 auf eigenem Land ein Beet, das halb auf Sand und halb auf Lehm liegt, und findet es auf Hof 2. Ungeteilt liegt die Mitte auf Lehm, die Gabe ist gesperrt und nennt die Teilung. Nach der Teilung an der Bodengrenze hat jede Teilfläche nur einen Boden. Die Lehmfläche bleibt gesperrt, ohne die Naturregel „Mikroklima“ auch die Sandfläche, weil Bentonit im Beet dann keine Wirkung hätte.

**Gabe und Wirkung.** Mit Mikroklima „Mittel“ bucht die Gabe auf den zwei Quadratmetern Sand 1 kg für 1,20 € im Hauptbuch und markiert nur die Sandfelder. Ein veraltetes Angebot und eine zweite Gabe lehnt der Kern ab. Verglichen mit demselben Hof ohne Gabe verdunstet der behandelte Sand genau im Verhältnis 1,20 zu 1,33 (6,7 statt 7,4), der Lehm bleibt in allen Werten gleich. Inspektor, Liste und Feuchtekarte nennen „Sand mit Bentonit“. Nach gleicher Wassergabe an jedem Morgen ist der behandelte Sand bis zur Ernte der Kartoffeln in 2 von 5 Nächten bis 1 Punkt feuchter und nie trockener, der Lehm daneben bleibt gleich. Nach dem Laden bleibt die Gabe, fünf falsche Speicherteile (Lehmfeld, doppeltes Feld, Betrag, Tag in der Zukunft, leere Gabe) lehnt das Laden ab. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --bentonit`. Die [Probe gegen Preismanipulation](../../native/TalTests/PriceGuard.cs) führt die Gabe als Vorschau, Entscheidung und Angebot über Mitternacht.

**Bedienung.** Im [Spiel](../../native/Tal/BentoniteChecks.cs) zeigt das Fenster „Bodenarten“ beide Teilflächen, die Sandfläche zuerst. Ohne Mikroklima ist die Gabe gesperrt, das Ansehen ändert den Spielstand nicht. Mit Mikroklima bleibt die gewählte Lehmfläche gesperrt, die Sandfläche bekommt das Bentonit mit einer Buchung, danach ist die Gabe gesperrt. Der Verweis führt zu den Naturregeln, die Hofsuche „Bentonit“ zu den Bodenarten. Alle Zeilen passen auch für große, teils behandelte Flächen jeder Bodenart, die Bedienregeln gelten ohne neue Befunde. Kurzlauf: `--tal-check --tal-bentonit`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein sandiges Beet mit Bentonit über eine Trockenzeit bleibt persönlich zu prüfen.

### Mausblick, Hände und Werkzeug in der Ego-Ansicht

**Mausblick (BP-100.04).** Die [Clientprobe](../../native/Tal/EgoLookChecks.cs) schaltet mit Taste Y in die Ego-Ansicht und prüft, dass das Spiel den Zeiger fängt und der Mausweg den Blick mit dem Drehgefühl dreht und neigt, ohne Kameragriff. Rad und mittlere Taste bleiben ohne Wirkung, Alt zeigt den Zeiger, Loslassen fängt ihn wieder. Ein Rechtsklick an der Bildecke öffnet das Weltmenü des Objekts am Fadenkreuz, ein Linksklick zeigt seine Objektkarte, ein Doppelklick bleibt in der Ego-Ansicht. Fenster geben den Zeiger frei, das Kameramenü setzt die Blickneigung und speichert den Schalter „Mausblick mit Fadenkreuz“ im Fensterprofil, der Spielstand bleibt unverändert (`OK EGOMAUS`).

**Hände und Werkzeug (BP-100.05).** Die [Clientprobe](../../native/Tal/EgoBodyChecks.cs) prüft, dass Kopf, Rumpf, Beine und Oberarme der eigenen Figur nur ihren Schatten werfen und Unterarme, Hände und Geräte sichtbar bleiben. Die stehende Hofperson dreht sich mit dem Blick. Beim Hacken liegen Hände und Gerät fast immer im Sichtfeld, der Blick senkt sich bis 57° in Arbeitsrichtung und kehrt danach zurück, ein eigener Blick hat Vorrang. Mit **Weniger Bewegung** wippt der Kopf beim Gehen weniger und der Blick springt in einem Schnitt zu den Händen. Die Rückkehr zeigt die ganze Figur, der Spielstand bleibt unverändert (`OK EGOHÄNDE`).

**Mit den übrigen Proben.** Die Ego-Ansicht aus der zweiten Sammellandung (`OK EGOANSICHT`) prüft jetzt die gezeichnete Figur mit Schattenteilen statt einer unsichtbaren. Die Probe der Körpersprache (`OK LEBENDIG`) liest das Handgelenk der Figur seit dieser Sammlung über `WristAt`, weil `HandAt` der Ego-Ansicht Weltkoordinaten liefert.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-ego
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-egomaus
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-egohaende
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-lebendig
```

Diese Proben verwenden die Godot-Oberfläche mit synthetischen Eingaben ohne Bildschirm. Der tatsächlich gefangene Zeiger lässt sich dort nicht beobachten, geprüft sind Zustand und Eingabeweg. Unter Windows ist dieser Stand weder gebaut noch gestartet. Maus, Touchpad, Alt + Tab, Bildschirmränder, Hände am Bildrand und Geräte dicht vor dem Auge bleiben persönlich zu prüfen.

### Kassenprognose ohne Kühlstrom nach der höchsten Kühldauer

Offener Punkt aus dem Lauf Kuehlung-Lohn-Linux (BP-071.08).

- **Karpfen an seiner höchsten Kühldauer.** `Tal.Tests --enterprise` meldet `OK KOSTENRECHNUNG ENGPASS` mit „Kühlstrom 0,30 € in drei Nächten, in der vierten keiner“. Ein Karpfen liegt in einer Kühlzelle mit intensiver Stufe, eine Schleie bleibt ungekühlt. Die Prognose über vier Tage setzt 0,30 € Kühlstrom für drei Nächte an und keinen für die vierte, weil der Karpfen dann seine höchste Kühldauer erreicht hat. Die vier Nächte buchen zusammen genau diesen Betrag. Die Gegenprobe ohne Korrektur scheitert an „Kühlstrom und Haltbarkeit über vier Nächte“, weil die Prognose auch die vierte Nacht mit 0,30 € rechnet.
- **Teilernte und Versicherung.** Der im Lauf Teilernte-Versicherung-Linux offen genannte Fall, dass der Rest nach einer Teilernte über Nacht abstirbt und die Erstattung entfällt, kann nicht eintreten. Ein angepflücktes Beet bleibt reif, und reife Beete verlieren keine Triebe. Geprüft am Code, ohne eigene Probe.

### Abzweig und Kreuzung an gezeichneten Wegen mit Einmünden

Offener Punkt aus BP-015.01 und aus der Codeprüfung vom 20.12. (Bogenweg).

- **Abzweig an einer freien Geraden.** `Tal.Tests --zaunlinie` meldet `OK WEGEINMÜNDUNG`. Ein 6 m langer, 1 m breiter Weg liegt über zwei Feldreihen, beide nur teilweise belegt. Ein Abzweig von Süden bis zur Wegmitte wird ohne Wahl abgelehnt („… oder einmünden“), der Spielstand bleibt unverändert. Mit Einmünden nennt die Vorschau „Einmündung · 1 gemeinsames Feld ganz belegt“, 2,69 m² und 2,69 € in Kies oder 8,06 € in Pflaster, ohne Buchung. Anderer Belag bleibt gesperrt. Nach dem Bau trägt das gemeinsame Feld seine alte Kennung und ist ganz belegt, auch nach dem Laden. Kasse, Konto Hofausbau und Wert der Wegstücke stimmen überein. Die Rücknahme stellt das Teilstück wieder her und erstattet nur die Einmündung.
- **Kreuzung.** Eine Strecke quer durch denselben Weg braucht dieselbe Wahl und belegt zwei gemeinsame Felder ganz, auch nach dem Laden.
- **Kreisbogen.** Eine Gerade quer durch einen gespeicherten Bogen mit 6 m Radius belegt zwei gemeinsame Felder ganz und kostet 4,99 €. Ein Teilstück des Bogens hatte durch die centgenaue Aufteilung 1 Cent mehr gekostet als ein ganzes Feld. Dieser Cent wird nicht erstattet und fehlt danach im Wert der Wegstücke.
- **Im Bauen-Fenster.** `--tal-check --tal-freibau` meldet `OK WEGEINMÜNDUNG 3D`. Nach einer freien Geraden heißt die Bauaktion beim Abzweig **Einmünden** statt **Strecke bauen**, mit Erklärung und den Mehrkosten in der Vorschau. Die Regelprüfung der Bauleiste läuft in diesem Zustand. Ruht der Zeiger auf der Bauleiste, bleibt die Wahl bestehen. **Einmünden** bezahlt 2,69 €, nach dem Laden ist das Feld ganz belegt, **Bau zurücknehmen** stellt das Teilstück wieder her.
- **Preisschutz.** Die Kernprobe läuft auch im Kurzlauf `Tal.Tests --preisschutz`, weil Geld den Hof verlässt. Gebucht wird wie bei jeder Strecke auf das Konto Hofausbau.
- **Gegenprobe.** Bleibt die Einmündung gesperrt, scheitert die Kernprobe an „Vorschau mit Anschlussstelle, Fläche und Mehrkosten“.

### Gemeinsame Wegfelder beim Einmünden einrahmen

Folgepaket zum Einmünden (BP-015.01).

- **Kern.** `CheckMerge` liefert dieselbe Meldung wie die Vorschau mit Einmünden und dazu die Meterfelder, die ganz belegt werden. `OK WEGEINMÜNDUNG` verlangt beim Abzweig genau das gemeinsame Feld, bei der Kreuzung beide gemeinsamen Felder und am Kreisbogen jedes Feld, in dem beide Wege liegen. Bei anderem Belag gibt es weder Einmündung noch Markierung.
- **Im Bauen-Fenster.** `OK WEGEINMÜNDUNG 3D` verlangt im Angebotszustand das gemeinsame Feld in der Vorschau, auch wenn der Zeiger auf der Bauleiste ruht, und nach dem Bau keine Markierung mehr. Die Vorschau rahmt das Feld als ganzes Meterfeld ein, die Erklärung an **Einmünden** nennt die markierten Felder. Das Bild wurde einmal unter Linux mit Software-Rendering angesehen und nicht gespeichert.

### Einmünden bei anderem Belag

Zweites Folgepaket zum Einmünden (BP-015.01).

- **Kiesabzweig am Pflasterweg.** `OK WEGEINMÜNDUNG` nennt „Kiesabzweig am Pflasterweg 3,06 € im vorhandenen Pflaster“. Ohne Wahl lehnt die Vorschau ab („mit anderem Belag“). Mit Einmünden nennt sie „im vorhandenen Pflaster“ und den Preis: 2,50 € für die neue Kiesstrecke und 0,56 € für den Rest des gemeinsamen Felds zum Pflastersatz. Auf einer Kopie des Hofs gebaut und geladen behält das gemeinsame Feld Kennung und Pflaster, der Abzweig ist Kies. Kasse und Wert der Wegstücke stimmen. Umgekehrt mündet ein Pflasterweg in einen Kiesweg mit dem gemeinsamen Feld in Kies.
- **Im Bauen-Fenster.** Die Erklärung an **Einmünden** nennt den Belag des vorhandenen Wegs. `OK WEGEINMÜNDUNG 3D` bleibt unverändert grün.

## Sammellandung 6 mit Ortsklima, Meisterbrief, Freundschaft, Waldaustrieb und Nachbarhöfen

[Spielcode edbba3f1befd](https://github.com/themakina/Bloom-Prosper/commit/edbba3f1befd87cdb970ac5b19ce9fcab4b44562a465b5f771fbbe9e95d8de48) · [Prüfstand 304999fdb826](https://github.com/themakina/Bloom-Prosper/commit/304999fdb8260c20e6ac45d21f49e45108c10a28d0e257dda3302fe6e0a86c25) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung6-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung6-Linux.txt 'Sammellandung 6 mit Ortsklima nach Ernte und Aussaat, Meisterbrief des Tals, Freundschaft im Dorf mit Festen und Geburtstagen, Austrieb der Wild- und Waldbäume und Nachbarhöfen am Markt unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Ein gemeinsamer Lauf prüft fünf Pakete aus [#209](https://github.com/themakina/Bloom-Prosper/pull/209) (Folgestand), [#212](https://github.com/themakina/Bloom-Prosper/pull/212), [#191](https://github.com/themakina/Bloom-Prosper/pull/191), [#199](https://github.com/themakina/Bloom-Prosper/pull/199) und [#214](https://github.com/themakina/Bloom-Prosper/pull/214), die zusammen mit [PR 216](https://github.com/themakina/Bloom-Prosper/pull/216) nach `main` kommen. Jedes Paket hat darunter einen eigenen Abschnitt mit seinen Proben: [Ortsklima](#ortsklima-nach-ernte-und-aussaat) · [Meisterbrief](#meisterbrief-des-tals-nach-drei-jahren) · [Freundschaft](#freundschaft-im-dorf) · [Waldaustrieb](#austrieb-der-wild--und-waldbäume) · [Nachbarhöfe](#nachbarhöfe-am-markt).

Der Lauf hat 1322 OK-Zeilen, 10 mehr als die [Sammellandung 5 mit Weidetieren, Kübelpflanzen, Gläsern, Testnachweisen, Werkzeugstufen, Einbauten und Zähltexten](#sammellandung-5-mit-weidetieren-kübelpflanzen-gläsern-testnachweisen-werkzeugstufen-einbauten-und-zähltexten) mit 1312. Neu sind die Zeilen FREUNDE IM DORF, FREUNDSCHAFT, MEISTERBRIEF ABLAUF, MEISTERBRIEF FENSTER, MEISTERBRIEF REGELN, MEISTERBRIEF SCHUTZ, NACHBARHÖFE AM MARKT, NACHBARHÖFE FENSTER, ORTSKLIMA NACH ERNTE und WALDAUSTRIEB. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

### Ortsklima nach Ernte und Aussaat

**Ortsklima nach einer Ernte.** Zwei Höfe über zehn und fünfzehn Spieljahre mit zwölf und acht Zufallsgriffen je Tag meldeten nach einzelnen Speicherständen „Spielverlauf nach Laden abweichend“: Die Kältestunden der Obstbäume und die Wassertemperatur im Teich liefen nach dem Laden um wenige Zehntel anders weiter als im laufenden Hof. Ursache war das Gitter des Ortsklimas. Es merkt sich die Wuchshöhe jedes Beets und entstand nur bei neuen Bauten, am Tageswechsel und nach Lockern, Auslichten, Roden und Mähen neu. Nach einer Ernte, einer Aussaat oder dem Räumen eines Beets rechneten Schatten und Windschutz im laufenden Hof bis Mitternacht mit der alten Höhe, ein geladener Spielstand dagegen schon mit der neuen. Das betrifft alle Freigaben bis 1.6.0.0. Jetzt entsteht das Gitter nach jeder Arbeit neu, die Kultur oder Alter eines Beets ändert, ebenso wenn ein Beet nachts eingeht. Die [Probe](../../native/TalTests/LogicYears.cs) erntet reife Sonnenblumen neben einem Spinatbeet: Das Nachbarbeet bekommt danach sofort 12,6 statt 11,2 Sonnenstunden, im laufenden wie im geladenen Hof, und beide rechnen bis zum nächsten Morgen gleich weiter. Ohne die Korrektur bleibt der laufende Hof bei 11,2 Sonnenstunden. Dieselben Läufe meldeten außerdem „Baum gießen“ als Abweichung zwischen Vorschau und Ausführung. Das lag am Dauerlauf selbst, der die Vorschau vor einem ersten Handgriff mit der Ausführung nach diesem Griff verglich, als die Wurzeln nach Regen schon feucht waren. Er vergleicht jetzt die Vorschau unmittelbar vor jeder Ausführung und nennt bei einer Ablehnung die Begründung.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --ortsklima
```

Die Probe verwendet die Spielbefehle mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet, lange Spielstände über mehrere Jahre bleiben persönlich zu prüfen.

### Meisterbrief des Tals nach drei Jahren

**Regeln (BP-094.15).** Der [Kern](../../native/TalTests/MasterTests.cs) prüft die sechs Bedingungen aus [Mastery.cs](../../native/TalCore/Mastery.cs) an ihren Schwellen: Ansehen 60 und 110, Nachbarschaft 18 und 27 erfüllte Anliegen, eine Medaille oder Goldmedaille der Dorfschau, 2.000 und 4.000 € Jahresergebnis in den letzten vier Jahreszeiten, 4 und 6 Anlagen, 8 und 12 verkaufte Waren. Jede Bedingung gibt bis zu zwei Punkte, der Brief kommt ab 7 von 12. Die Frist Gemütlich, Ausgewogen oder Experte (BP-007.03) lässt sich vor der ersten Prüfung ohne Buchung wählen und bleibt nach Speichern und Laden. Die Vorgabe Ausgewogen schreibt kein Feld in den Spielstand, ohne Talgeschichte gibt es keine Wahl. „Zeigen“ führt von Ansehen, Jahresergebnis und Vielfalt zu Hofchronik, Verkauf und Aussaat, vom Hofausbau zur günstigsten fehlenden Anlage: auf Hof 263 erst zum Apfelbaum und nach dessen Pflanzung zur Terrasse.

**Ablauf.** Mit dem Brief zu Kapitel 1 kündigt der Dorfrat den Meisterbrief an. Nach Jahr 1 und 2 kommt ein Zwischenzeugnis ohne Wirkung, auch mit 9 Punkten. Bei Ausgewogen folgt die Prüfung, wenn Kapitel 12 endet: Die Probe besteht sie mit 6 Punkten nicht und ein Jahr später mit 7. Bei Experte gibt es genau eine Prüfung, danach keinen Brief mehr. Bei Gemütlich kommt der Brief am Morgen, nachdem 7 Punkte erreicht sind, auch mitten im Jahr. Hofpost, Hofchronik mit eigenem Eintrag, Titel „Meisterbetrieb des Tals“ und Speichern stimmen an jeder Stelle.

**Schutz.** 24 veränderte Spielstände lehnt das Laden ab: unbekannte Frist, fehlende oder leere Briefe, falsche Zahl oder Höhe der Teilpunkte, Briefe vor dem Ende ihres Jahres, vor Kapitel 1 oder in der Zukunft, doppelte oder vertauschte Briefe, verdient ohne, unter oder abweichend von der Prüfung, eine zweite Prüfung bei Experte und ein Brief nach dem verdienten bei Gemütlich.

**Bedienung.** Im [Spiel](../../native/Tal/StoryChecks.cs) öffnet die Probe die Seite **Meisterbrief** aus der Übersicht der Talgeschichte, aus der Hofpost und aus der Hofchronik. Sie misst Einleitung, alle drei Fristtexte, die sechs Bedingungen an ihren Schwellen und mit großen Beträgen, Karte und Chronikeintrag auf ungekürzte Zeilen. „Zeigen“ steht nur bei Bedingungen mit offenem Punkt und führt zum laufenden Kapitel, zur Dorfschau, zum Verkauf und zur Planung der fehlenden Anlage. Weder die Wege noch die Wahl der Frist buchen etwas oder ändern das Ansehen.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Drei Hofjahre bis zur Prüfung bleiben persönlich zu spielen.

### Freundschaft im Dorf

**Begegnung und Plaudern (BP-058.01, BP-058.15).** Der [Kern](../../native/TalTests/FriendTests.cs) sperrt Plaudern und Schenken aus der Ferne, ohne etwas zu buchen. Hingehen trifft die Person in zwei Welten zu sechs Tageszeiten bei 40 von 42 Wegen beim ersten Versuch. Sechs Wege, an deren Ende die Person schon schläft, lehnt der Hof vorher ab. Ein Gespräch bringt 12 Punkte, einmal am Tag je Person, gleich welche Zeile fällt. Beim ersten Mal stellt sich die Person vor. In allen vier Jahreszeiten nennt das Gespräch zur Jahreszeit in 14 Fällen ein Lieblingsgeschenk mit Saison. Mit Bloom Social auf Entscheidung wählt ein Probemodell nur unter den erlaubten Zeilen, eine erfundene Zeile fällt auf die Kernregel. Auf einem neuen Hof mit Dorfkalender bringt ein Gespräch am Markttag 12 Punkte, auf dem Festplatz des Frühlingsfests 24 Punkte und dazu eine eigene Zeile zum Fest. Vor Festbeginn zählt es einfach. Vertrauen, Treuepunkte, Aufschläge, Markt und Kasse bleiben unverändert. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --freundschaft`.

**Geschenke (BP-058.16).** Ein Lieblingsgeschenk der Güte 1 bringt 50 Punkte, Neutrales 10, eine Abneigung kostet 20. Je Person gehen zwei Geschenke in sieben Tagen, am Geburtstag zählt ein gutes Geschenk dreifach und ohne Wochenlimit. Das Stück verlässt das Hoflager als Eigenverbrauch, Kasse und Erlöse bleiben gleich. Die Probe gegen Preismanipulation (`--preisschutz`) führt Geschenk, Plaudern und Gesprächswahl auf drei Höfen ohne Befund mit.

**Stufen und Briefe (BP-058.17).** Jede neue Stufe schreibt genau einen Brief in die Hofpost. Saatgut kommt ab Freundschaft, Erholung ab Enger Freundschaft und Saatgut zur Jahreszeit ab Herzensfreundschaft, in zwei Jahreszeiten je einmal. Ohne Kontakt sinken die Punkte nach sieben Tagen und halten an der erreichten Stufe. Nach dem Laden sind alle Stände gleich, 11 falsche Speicherteile lehnt das Laden ab, und ein Hof ohne Kontakt speichert kein Freundschaftsobjekt. Ein bekannter Geburtstag steht im Talboten hinter Ort und Zeit eines Markttags am selben Tag oder anstelle von Ort und Zeit eines späteren Termins. Ohne Kontakt nennt der Talbote den Geburtstag nicht.

**Bedienung.** Im [Spiel](../../native/Tal/FriendChecks.cs) führen Hofsuche, Personenkarte und Hofpost in das Fenster **Freunde im Dorf**, solange es offen ist, steht die Spielzeit. **Hingehen** öffnet das Fenster nach einem Weg bei der Person. Die Probe plaudert im Fenster und aus der Personenkarte, schenkt einen Apfel mit Brief der ersten Stufe und öffnet den Brief über **Zur Freundschaft**. Ein Probemodell wählt unter 4 erlaubten Zeilen, **Nicht warten** nimmt die Zeile der Kernregel. Am Geburtstag führt die Zeile im Talboten zur Person. Alle Texte passen in ihre Felder, 312 Bedienflächen überlagern sich nicht, und das Ablesen ändert den Spielstand nicht. Kurzlauf: `--tal-check --tal-freunde`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Eine Spielwoche mit Hingehen, Plaudern und Geschenken bleibt persönlich zu prüfen.

### Austrieb der Wild- und Waldbäume

**Winterruhe im Wald.** Der [Kern](../../native/TalTests/TreeRestTests.cs) rechnet für Gebüsch, Ahorn und Buche jede Nacht Kältestunden und Wärme aus Tageswärme und Nacht am Haus unabhängig nach und vergleicht sie genau mit dem Spielstand. Auf den beiden Höfen der Obstbaumprobe, einer mit Schnee an jedem Wintertag, treibt im dritten Jahr das Gebüsch am 1., der Ahorn am 3. und die Buche am 5. Frühlingstag aus, nach dem verschneiten Winter die Buche erst am 6. Auf beiden Höfen treibt in beiden Jahren das Gebüsch nie nach dem Ahorn und der Ahorn nie nach der Buche aus. Im ersten Frühling folgt der Wald dem Kalender. Das Laden lehnt drei ungültige Waldstände ab, ein alter Spielstand ohne Wald folgt dem Kalender. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --winterruhe`.

**Laub im Bild.** Die [Clientprobe](../../native/Tal/LeafoutChecks.cs) findet in der Landschaft je ein Laubmaterial für Gebüsch, Ahorn und Buche und vergleicht in jedem Schritt den Wert im Material mit dem Kern. Am Morgen, an dem nach dem Schneewinter die Aprikose austreibt, haben Gebüsch und Ahorn ausgetrieben, die Buche ruht noch. Nach dem Laden gilt derselbe Stand, im Sommer folgt das Laub wieder dem Kalender. Kurzlauf: `--tal-check --tal-austrieb`.

Obstbäume und Fallobst prüft derselbe Lauf mit unveränderten Werten wie unter [Winterruhe der Obstbäume und Fallobst](#winterruhe-der-obstbäume-und-fallobst). Die Bedarfswerte des Walds sind Richtwerte und nicht gemessen. Das grünende Laub ist auf einer Grafikkarte und unter Windows nicht gesehen, ein Winter mit Wald bleibt persönlich zu spielen.

### Nachbarhöfe am Markt

**Im Kern.** Die [Kernprobe](../../native/TalTests/RivalTests.cs) prüft zuerst die Gründung: `Valley.Create` bleibt ohne Nachbarhöfe, ein Hof aus `Valley.NewFarm` hat am Gründungstag noch keine Betriebe und am ersten Morgen drei. Alle drei säen eine Saisonkultur ihres eigenen Sortiments mit eigener Preisgrenze, keine zwei dieselbe, und bezahlen das Saatgut aus ihrer Kasse. Ein Zwilling ohne Nachbarhöfe hat dieselbe Hofkasse, dasselbe Wetter und dieselbe Zufallsfolge. Danach spielen drei Welten je 120 Tage neben ihrem Zwilling: jede Lieferung erhöht das Marktangebot ihrer Ware mindestens um ihre Menge, jede Aussaat ist eine Saisonkultur aus dem eigenen Sortiment, keine Kasse wird negativ, Ankündigungen liegen in der Zukunft und senken den Preis über `Game.Price` oder lassen ihn stehen. Speichern und Laden gelingt mitten im Jahr. Verkauft der Hof am Vorabend 40 Stück der Ware, die Hof Lindenau säen würde, weicht der Betrieb aus. Überfüllt der Hof den Markt am Vorabend einer Lieferung der Gärtnerei Sonnenhang, lagert sie die Partie, die Hofpost nennt sie und das Fenster zeigt das Lager. Anhalten lässt Felder, Lager und Kassen stehen, Zulassen bringt überfällige Partien frühestens am nächsten Morgen an den Markt. Ein Spielstand mit Börse aus der Zeit vor den Nachbarhöfen beginnt angehalten. Mit angehaltener Börse entstehen keine Betriebe. Unter Bloom World im Modus Täglich automatisch plant wie bisher der Tagesentscheid. Beschädigte Kassen lehnt das Laden ab.

**Betriebsbuch.** Die [Kernprobe der Nachbarbetriebe](../../native/TalTests/RivalFirmTests.cs) (BP-086.03) prüft zuerst, dass ein neuer Hof sein Betriebsbuch am ersten Morgen mit Börse anlegt und ohne Börse keines. Zwei Welten spielen je 168 Tage neben einem Zwilling ohne Nachbarhöfe. An jedem Morgen rechnet die Probe für jeden Hof Pacht, Löhne, Lager, Zinsen, Einrichtung, Saatgut, Erlös, Kredit und Tilgung nach. Keine Kasse wird negativ, Felder ändern sich nur montags nach vier Wochen, jede Partie bringt drei bis fünf Stück je Feld, Hofkasse, Wetter und Zufallsfolge bleiben wie beim Zwilling. Alle 56 Tage wird gespeichert und geladen. Danach folgen gezielte Fälle: ein Kredit bei leerer Kasse mit Abverkauf, Zinsen und Tilgung, eine Aufgabe ohne Kosten mit Nachfolge nach 14 Tagen, die drei Reaktionen auf deine Verkäufe mit ihrer Hofpost, der Ernteausfall bei Knappheit, die Marktanteile von Montag zu Montag, ein älterer Spielstand mit Betriebsbuch ab dem nächsten Morgen, angehaltene Höfe ohne Kosten und 19 beschädigte Betriebsbücher, die das Laden ablehnt.

**Hoftor.** Die [Kernprobe des Hoftors](../../native/TalTests/RivalHomeTests.cs) (BP-086.03) rechnet für vier Haushalte Zug und Bindung unabhängig nach: einen treuen Kunden mit Vertrauen, einen, der gestern bei dir war, einen, der seit vier Tagen fehlt, und einen, der noch nie bei dir gekauft hat. Am selben Morgen verkaufen Hof Lindenau und Bachwiesenhof höchstens die Hälfte ihrer Ernte, je Haushalt höchstens zwei Stück und nicht mehr, als Geldbörse, Tagesbedarf und Vorratsplatz zulassen. Die Probe vergleicht Geldbörse, Haushaltsbuch, Vorrat, Tagesbedarf und Kasse des Hofs auf den Cent, Hofkasse, Lager und Kundenbuch des Spielers bleiben unberührt. Der treue Haushalt bleibt, für die beiden Kunden, die wechseln, nennt die Hofpost Hof und Grund, ein zweiter Hoftorverkauf in derselben Woche meldet nichts mehr. Danach essen die Haushalte die Ware vom Hoftor in ihren Mahlzeiten, und die Frage **Kundschaft** und das Haushaltsbuch nennen die Ausgaben bei Nachbarhöfen. Ein einzelnes Stück, angehaltene und aufgegebene Höfe verkaufen nichts am Hoftor. Speichern und Laden behalten alles, 13 beschädigte Spielstände lehnt das Laden ab. Auf einem zweiten Hof mit Dorfleben legt die Probe Erinnerungen vom Vortag und vom Tag davor in den Spielstand (BP-083.05): Hanna war gestern Kundin, bekam vorgestern verdorbenen Kopfsalat und eine abgesagte Übergabe und hatte gestern eine Aussprache mit dem Hof. Mit −5 Punkten in der Bindung wechselt sie zum Bachwiesenhof, und die Hofpost nennt den verdorbenen Salat, nicht die stärkere Aussprache. Ida fehlt seit vier Tagen, vertraut dem Hof ein wenig und erinnert sich an eine Aussprache, Premiumgüte und einen fairen Preis, mit +6 Punkten bleibt sie. Ohne ihre Erinnerungen bliebe Hanna und käme Ida. Leon wurde gestern eine Übergabe abgesagt, er kommt trotzdem mit seinem größeren Grund „noch nie bei dir eingekauft“. Zug, Bindung und Grund rechnet die Probe für alle vier unabhängig nach, das Ansehen ändert den Spielstand nicht, Beleg und Meldung überstehen Speichern und Laden. Zuletzt bildet sie jeden Grund aus einer schlechten Erinnerung eines Haushalts mit jeder Ware des Katalogs, der längste hat 77 Zeichen, der Beleg erlaubt 80.

**Jahresvergleich.** Die [Kernprobe des Jahresvergleichs](../../native/TalTests/YearRaceTests.cs) (BP-086.04) spielt einen Hof mit Börse über vier Jahre zu 28 Tagen und rechnet jeden Jahresstand deines Hofs unabhängig aus den Tagesberichten nach. Für jedes Jahr vergleicht sie Rangfolge, Anteile, Medaillen und Ansehen mit den Betriebsbüchern der Nachbarhöfe, den Wertungen der Dorfschau und den Auszeichnungen. Gespeichert bleiben die Jahre 2 bis 4, ein viertes gespeichertes Jahr lehnt das Laden ab. In der ersten Woche eines Jahres steht die Zeile im Talboten an jedem Tag mit freier Kopfzeile, die Hofpost meldet den Vergleich genau einmal. Eine Medaille der Frühjahrsschau zählt in ihrem Jahr, eine Auszeichnung nach dem Jahresende und eine Schau im neuen Jahr ändern den Vergleich nicht. Ein Glas Honig zählt zum Umsatz, aber nicht zu den Feldfrüchten, die verkauften Bauteile einer Hofleuchte nur zum Ergebnis. Angehaltene Nachbarhöfe schreiben ihren Jahresstand ohne Kosten. Startet die Börse mitten im Jahr, vergleicht der Talbote dieses Jahr, wenn die Nachbarhöfe vorher nichts geliefert haben, nach Lieferungen unter Bloom World erst das nächste volle Jahr, und die Seite erklärt das. Ältere Spielstände holen den Jahresstand nach, solange die Tagesberichte das Jahr tragen, ein Hof ohne Börse bekommt kein Speicherfeld. 17 beschädigte Jahresstände lehnt das Laden ab. 22 Gegenproben mit gezielten Fehlern in Zählung, Rangfolge, Zeile, Meldung und Ladeprüfung hat die Probe erkannt.

**Kasse.** `--boerse-balance 60 168` spielt den einfachen Hof der Balance-Messung in 60 Welten über drei Spieljahre ohne Börse, mit Börse samt Nachbarhöfen und mit Börse ohne Nachbarhöfe. Das Ergebnis steht in [GAME_BALANCE.md](../../GAME_BALANCE.md) unter „Was ändert die Börse im Tal?“, die Wirkung von Betriebsbuch und Hoftor auf denselben Welten unter „Wie stark werden die Nachbarhöfe als Betriebe?“ und „Was kostet dich das Hoftor der Nachbarhöfe?“. Die Messung gehört nicht zum Prüflauf.

**Im Spiel.** Die [Clientprobe](../../native/Tal/RivalChecks.cs) öffnet das Fenster am Gründungstag mit dem Hinweis auf den ersten Morgen, wartet auf zwei Verkäufe und eine angekündigte Partie mit Preiswirkung und folgt dem Verweis **Nachbarhöfe** aus der Börse. Jede Karte zeigt Name, Kasse, Ausrichtung mit Reaktion oder Kredit, Felder, Erntehilfen, Anteil und Vorwoche, Feld oder Lager und Preiswirkung oder letzten Verkauf genau wie der Kern. Feld, Lager, Verkauf, Wirkung und Reaktion passen für jede Ware der drei Sortimente mit den längsten Zahlen in die Karte, ebenso Betriebszahlen, höchster Kredit und jede Form deines Marktanteils unter den Karten. **Nachbarhöfe anhalten** und **Nachbarhöfe zulassen** wirken im Fenster, angehalten liefert und sät niemand. Die Rückwege führen zur Börse und zum Talboten, die Hofsuche findet das Fenster über „Konkurrenz“. Nach dem ersten Einkauf am Hoftor öffnet sie **Haushalte**, das Haushaltsbuch eines Haushalts mit Wochenvergleich und Tagesliste und die Frage **Kundschaft** unter **Ursachen** und vergleicht die Ausgaben bei Nachbarhöfen mit dem Kern. Ein älterer Hof ohne Börse zeigt den Weg ohne Schalter. Ansehen ändert den Hof nicht, alle Bedienflächen liegen ohne Überlagerung im Bild.

**Seite im Talboten.** Die [Clientprobe des Jahresvergleichs](../../native/Tal/YearPaperChecks.cs) sucht auf einem neuen Hof „Jahresvergleich“ und nach drei Nächten „Rangliste“. Beide Male zeigt die Seite die Erklärung des Kerns, wann der erste Vergleich erscheint, die Tagesausgabe hat noch keine Zeile dazu. Am ersten Morgen von Jahr 2 steht die Zeile in zwei Zeilen im Talboten und öffnet die Seite mit denselben Werten wie der Kern. Alle Zeilen passen mit den längsten Namen und größten Beträgen, jede Medaillenzeile und jeder Rang passt in die Seite. **Nachbarhöfe** und **Zur Tagesausgabe** führen zurück, nach einem Fensterwechsel zeigt der Talbote wieder die Tagesausgabe. In Jahr 3 findet die Hofsuche die Seite unter „Platzierung“ mit Reitern für Jahr 1 und Jahr 2. Ansehen ändert den Hof nicht, alle Bedienflächen liegen ohne Überlagerung im Bild.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --konkurrenz
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --nachbarbetriebe
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --hoftor
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --boerse-balance 60 168
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-konkurrenz
```

Persönliche Abnahme und die Prüfung unter Windows fehlen.

## Sammellandung 5 mit Weidetieren, Kübelpflanzen, Gläsern, Testnachweisen, Werkzeugstufen, Einbauten und Zähltexten

[Spielcode ae23d19d748a](https://github.com/themakina/Bloom-Prosper/commit/ae23d19d748a2fee6d18dfe680a01e99a7cea157a39b659ab8cf6c3bbf137368) · [Prüfstand d8b11884de9f](https://github.com/themakina/Bloom-Prosper/commit/d8b11884de9f4515103c6a9222e69faa345956dc94bad130478b1553e8bfc847) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung5-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung5-Linux.txt 'Sammellandung 5 mit Schafen und Ziegen im Offenstall, Kübelpflanzen im Hofatlas, Gläsern aus dem Gemüsegarten, Testnachweisen je Katalogkarte, Werkzeugstufen je Handgriff und Einbauten an Schuppen und Regenstation unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Ein gemeinsamer Lauf prüft fünf Pakete aus [#186](https://github.com/themakina/Bloom-Prosper/pull/186), [#185](https://github.com/themakina/Bloom-Prosper/pull/185), [#190](https://github.com/themakina/Bloom-Prosper/pull/190), [#192](https://github.com/themakina/Bloom-Prosper/pull/192) und [#208](https://github.com/themakina/Bloom-Prosper/pull/208) (Paket 5), die zusammen mit [PR 211](https://github.com/themakina/Bloom-Prosper/pull/211) nach `main` kommen. Jedes Paket hat darunter einen eigenen Abschnitt mit seinen Proben: [Weidetiere](#schafe-und-ziegen-im-offenstall) · [Kübel, Gläser und Testnachweise](#kübelpflanzen-gläser-aus-dem-gemüsegarten-und-testnachweise) · [Werkzeugstufen](#werkzeugstufen-je-handgriff) · [Einbauten](#einbauten-an-geräteschuppen-und-regenstation) · [Zähltexte](#einzahl-und-mehrzahl-in-arbeitsplan-handel-betriebsfenster-und-spielmenü).

Der Lauf hat 1312 OK-Zeilen, 28 mehr als die [Sammellandung 4 mit Zahlenformat, Kreuzung und Frostregel, Ernteversicherung, Kühlstrom, Hauptmenü, Fertigkeiten und Dorfleben](#sammellandung-4-mit-zahlenformat-kreuzung-und-frostregel-ernteversicherung-kühlstrom-hauptmenü-fertigkeiten-und-dorfleben) mit 1284. Neu sind die Zeilen EINBAUTEN, EINBAUTEN IM SPIEL, GRUNDKULTUREN IM BEET, KÜBEL 3D, TESTNACHWEIS ABNEHMER, TESTNACHWEIS BAUTEN, TESTNACHWEIS BEET, TESTNACHWEIS BRUNNEN, TESTNACHWEIS DORF, TESTNACHWEIS FROST, TESTNACHWEIS HOF, TESTNACHWEIS KÜCHE, TESTNACHWEIS OBST, TESTNACHWEIS STALL, TESTNACHWEIS TEICH, WEIDETIERE, WEIDETIERE IM PREISSCHUTZ, WEIDETIERE SPIEL, WERKZEUGSTUFEN, Weidetiere (8-mal) und ZÄHLTEXTE IM BETRIEB. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

Die erste Prüfung von PR 211 mit der Sammellandung 3 und 4 brach im isolierten Katalogkern von `python3 -B native/Tools/inhalte.py audit` ab. Der Zwetschgenröster ist seit den Hausrezepten (BP-070.08) erst ab Küche Stufe 2 offen, `ContentTests.Trial` setzte ihn ohne diese Stufe an. Trial hebt die Küche jetzt wie der vollständige Kernlauf bis zur Stufe des Hausrezepts. Dieser Lauf prüft die Korrektur mit, die Sammellandung 5 kommt deshalb zusammen mit 3 und 4 in PR 211. Außerdem bekommen die 18 neuen Werkzeugstufen aus PR 190 im Fachmarkt eigene Regalformen, weil die Probe der Warenformen (`--tal-regalblick`) für jedes Werkzeug eine eigene sichtbare Form verlangt.

### Schafe und Ziegen im Offenstall

**Offenstall und Tiere (BP-052.02).** Der [Kern](../../native/TalTests/PastureTests.cs) baut einen Offenstall für 148 € mit vier Plätzen. Schafe und Ziegen kauft der Hof am Stall und bezahlt sie erst bei Ankunft. Die Probe gibt ein Tier ab, sperrt den Abbau des Stalls und lädt einen Spielstand ohne Stall unverändert (`OK Weidetiere · Offenstall`).

**Weide und Heu (BP-052.04).** Nachts weiden die Tiere zuerst die Wiese, den Rest des Tagesbedarfs von 8400 g deckt der Heuboden mit 120 kg. Mahdheu kommt in den Vorrat, Weidemist düngt die Wiese, 21 Nächte bleiben die Tiere gesund. Heu hält 42 Tage, ein verdorbener Ballen wird weder gefüttert noch im Vorrat gezählt und kommt aussortiert auf den Misthaufen. Der Vorrat steht in Tagen im Fenster (`OK Weidetiere · Weide vor Heu`, `OK Weidetiere · Heu hält`, `OK Weidetiere · Heuvorrat`).

**Milch, Käse, Joghurt, Wolle und Garn (BP-054.01).** Die Probe melkt einen Liter, macht aus 2 l Milch einen Frischkäse für 17,99 €, aus 1 l Milch Joghurt für 10,12 € und aus Schurwolle Garn für 34,96 €. Im Winter gibt es keine Schur (`OK Weidetiere · Melken`).

**Mist und Kompost (BP-048.02).** Ausmisten legt die Einstreu in Lagen auf den Misthaufen, nach zehn Nächten wird daraus eine Gabe Kompost, ein volles Kompostlager nimmt nichts mehr an (`OK Weidetiere · Ausmisten`).

**Vernachlässigung, Spielstand und Preisschutz.** Ohne Versorgung sterben die Tiere nach zwei Winternächten, Warnungen gehen voraus. Manipulierte Spielstände zu Art, Euter, Vlies, Gesundheit, Heu-, Bestands-, Garn- und Joghurtbilanz, Plätzen, Gruppen, Tränke und Aufträgen lehnt das Spiel ab (`OK Weidetiere · ohne Versorgung`, `OK Weidetiere · Art, Euter`). Die Probe gegen Preismanipulation bezahlt Tiere, Heu, Lab und Salz genau einmal und kennt Ware nur aus Schur, Melken, Spinnen, Käsen und Joghurt (`OK WEIDETIERE IM PREISSCHUTZ`).

**Im Spiel.** Die [Clientprobe](../../native/Tal/PastureChecks.cs) baut den Offenstall über die Hofübersicht, kauft Schaf und Ziege am Stall, versorgt sie mit Heu, Tränke und Pflege und lässt die erste Nacht auf der Weide laufen. Schur, Melken, Garn, Frischkäse und Joghurt gehen über das Fenster, F1, Objekthilfe, Weltmenü, Hofübersicht und Hofsuche führen zum Offenstall. Modell und Auslage der fünf Waren sind im Bild (`OK WEIDETIERE SPIEL`).

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --weidetiere
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --preisschutz
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-weide
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein Weidejahr mit Schur, Melken und Winterheu bleibt persönlich zu prüfen.

### Kübelpflanzen, Gläser aus dem Gemüsegarten und Testnachweise

**Testnachweis je Katalogkarte (BP-115.07).** Feste Regeln in [ContentProof](../../native/TalCore/ContentProof.cs) ordnen jede spielbare Karte der Probe zu, die sie einzeln durchspielt. Jede Probe meldet ihre Karten über [Proven](../../native/TalTests/Proven.cs) zurück und vergleicht beide Richtungen: kein Nachweis ohne Durchlauf und kein Durchlauf ohne Nachweis. Das zeigen die Zeilen `OK TESTNACHWEIS BEET`, `OBST`, `BAUTEN`, `TEICH`, `STALL`, `KÜCHE`, `ABNEHMER`, `HOF`, `DORF`, `BRUNNEN` und `FROST` sowie `OK GARTENCENTER` mit der Zahl seiner Katalogkarten. Seit dem Zusammenführen mit den Einbauten meldet dort auch der Eigenbau seine Baustoffe.

**Grundkulturen im Beet.** Eine neue Probe spielt acht Grundkulturen von Radieschen bis Sonnenblume mit Saatkauf, Pflege, Ernte nach dem Laden, Dorfverkauf, Kasse und Gegenkonto (`OK GRUNDKULTUREN IM BEET`).

**Kübelpflanzen (BP-036.03, BP-065.29).** 124 Kübelpflanzen des Gartencenters sind eigene Karten im Hofatlas, 28 davon sind neu. Die [Clientprobe](../../native/Tal/ContentChecks.cs) führt von der Kübelkarte ohne Kauf zum Artikel im Gartencenter, zeigt die Produktansicht mit Modell und Vorrat und erlaubt das Aufstellen erst nach dem Abladen (`OK KÜBEL 3D`).

**Gläser aus dem Gemüsegarten (BP-070.07).** Basilikumpesto, Eingelegter Knoblauch, Selleriesalat, Grünkohl im Glas und Brokkolisuppe entstehen in der Hofküche aus eigener Ernte. Die Pflanzenprobe kocht sie mit den übrigen Gläsern der Gartenernte (`OK Kulturfolge`, `OK TESTNACHWEIS BEET`), die Dorfschau wertet sie in der Klasse „Eingemachtes“.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --flora
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --content
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --centre
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-content
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-kochplan
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Kübel haben weder Wasserbedarf noch Wachstum, die neuen Gläser im 3D-Lager noch kein eigenes Etikett, siehe [offene Risiken](../../TECHNICAL_DEBT.md). Unter Windows ist dieser Stand weder gebaut noch gestartet.

### Werkzeugstufen je Handgriff

**Stufen.** Der [Kern](../../native/TalTests/ToolTierTests.cs) prüft für die fünfzehn Arbeiten mit Werkzeug die Liste aus `Valley.ToolsFor`. Jede bessere Stufe arbeitet schneller und kostet mehr als die nächstlangsamere. Boden lockern hat vier Stufen, Rollkultivator und Sauzahn liegen unter dem Grabespaten. Pflanzen pflegen hat drei, die Bypass-Schere liegt zwischen Pinzette und Kopflupe. Das Grundwerkzeug je Handgriff (`ToolsByWork`) ist die langsamste Stufe, jede Karte hat genau einen Platz im Werkzeugregal. Neue Handgriffe wie das Fallobstsammeln dürfen mit einem einzigen Werkzeug beginnen. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --werkzeugstufen`, die Probe läuft auch in `--centre`.

**Kauf und Arbeit (BP-023.10).** Zwei Höfe kaufen alle vierunddreißig Werkzeuge der sechzehn Arbeiten für 965,84 €, der eine von der langsamsten zur schnellsten Stufe, der andere umgekehrt. Jede Runde wird vor und nach der Abholung geladen. Bezahlt, aber noch nicht abgeholt, ändert sich kein Tempo. Danach wirkt je Arbeit genau der Bonus des schnellsten vorhandenen Werkzeugs, ein späterer Kauf der langsameren Stufe verdrängt es nicht. Ein zweiter Kauf derselben Karte bleibt gesperrt und bucht nichts.

**Aushilfe.** Eine Aushilfe jätet mit der Radhacke, die Ausrüstungszeile nennt sie. Jätet die Hofperson selbst, behält sie die Radhacke, der Aushilfe fehlen dann genau die 44 %. Der Pendeljäther bleibt ungenutzt, das ist in den [offenen Risiken](../../TECHNICAL_DEBT.md#werkzeugstufen-und-werkzeugverschleiß) festgehalten.

**Nahtstelle zum Werkzeugverschleiß.** Mit dem Werkzeugverschleiß aus `main` prüft die Probe die Wartungsliste, die Speicherung mit Verschleiß an allen Stufen und den Ersatz bei Ausfall (`OK WERKZEUGSTUFEN` mit „Verschleißnaht geprüft“).

Diese Proben verwenden die Spielbefehle des Kerns. Eine eigene Bedienprobe im Fachmarktfenster gibt es für die neuen Stufen nicht. Unter Windows ist dieser Stand weder gebaut noch gestartet.

### Einbauten an Geräteschuppen und Regenstation

**Einbau und Ausbau.** Der [Kern](../../native/TalTests/FittingTests.cs) kauft im Fachmarkt Lärchenleisten, Stahlprofile, Rinnensets, Faltspeicher und einen Ventilsatz. Ohne Teile nennt die gesperrte Menüzeile Menge, Teil und Fachmarkt. Ein Kistenregal bringt 10 Lagerplätze, je Schuppenfeld eines. Zwei Traufrinnen leiten an einem Regentag 24 Liter zusätzlich in die Tonne der Regenstation, die ohne Zisterne bei 60 Litern voll ist. Die Regenzisterne vergrößert die Tonne auf 180 Liter, der nächste Regentag füllt sie auf 108 Liter. Ein Einbau ist ein eigener Besuch in der angekündigten Zeit, kostet kein Geld und hält die Teile schon als vorgemerkter Auftrag zurück. Laden ändert nichts. Kurzlauf: `--einbauten`.

**Sperren.** Ein Regal lässt sich nur mit 10 freien Plätzen im Haus ausbauen. Die Zisterne lässt sich nur mit höchstens 60 Litern in der Tonne ausbauen und nicht an einem Tag, an dem schon mehr Wasser aus der Tonne kam, als die kleine Tonne fasst. Schuppen und Station mit Einbauten lassen sich weder abbauen noch zurückverkaufen, versetzen geht. Zehn gefälschte Spielstände lehnt das Laden ab, darunter Regalplätze ohne Regal, Einbauten an fremden Häusern, ungekaufte Teile und eine zu große Tonne.

**Preisschutz.** Der Schritt `Outfitted` in [PriceGuard](../../native/TalTests/PriceGuard.cs) baut jeden Einbau an seiner Hausart ein und wieder aus. Einbau und Ausbau buchen kein Geld, eingebaute Teile nimmt der Fachmarkt nicht zurück, und Kauf, Einbau, Ausbau und Rückverkauf ergeben keinen Gewinn.

**Testnachweise der Baustoffe.** Die [Eigenbauprobe](../../native/TalTests/HallTests.cs) baut jeden Gebäudetyp aus den Bauphasen einmal vollständig und vergleicht die Einkaufsliste mit den Mengen der drei Bauphasen. Granit, Sektionaltor, Pultdach und Lüftungsflügel tragen im Katalog den Testnachweis dieser Probe, Lärchenholz, Stahlblech, Faltspeicher und Ventilsatz den Nachweis der Einbauten. Eine Karte mit diesem Nachweis, deren Baustoff die Probe nicht verbaut hat, lässt den Lauf scheitern. Kurzlauf: `--centre`.

**Bedienung.** Im [Spiel](../../native/Tal/FittingChecks.cs) öffnet ein echter Rechtsklick auf den Schuppen das Weltmenü. Zwei Kistenregale und eine Traufrinne entstehen per Menüklick, das Modell zeigt Regale mit Holzkisten und die Rinne mit Fallrohr hinter der Rückwand innerhalb der Schuppenfläche. An der Regenstation stellt derselbe Weg die Zisterne als zweiten Speicher auf den Sockel. Nach dem Laden bleiben Einbauten und Modell, der Ausbau per Menü gibt die Teile zurück.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Regale, Rinne und Zisterne sind unter Windows und auf einer Grafikkarte nicht gesehen. Die persönliche Abnahme steht aus.

### Einzahl und Mehrzahl in Arbeitsplan, Handel, Betriebsfenster und Spielmenü

Punkt P2 der Fertig-Liste in [ROADMAP.md](../../ROADMAP.md) (BP-105.06).

- **Meldungen im Betrieb.** `Tal.Tests --enterprise` meldet `OK ZÄHLTEXTE IM BETRIEB`. Ohne Radieschensaat lehnt ein Standardbeet von 4 m² die Aussaat mit „Zu wenig Saatgut. Für 4 m² brauchst du 1 Portion, 0 frei.“ ab, mit genau einer Portion gelingt sie. `OK LIEFERVERTRAG` verlangt beim Vertragsende ohne Bonus „1 von 4 Lieferungen fehlte.“. Die Gegenproben ohne Korrektur scheitern an „1 Portionen“ und an „1 von 4 Lieferungen fehlten“.
- **Handel im Spiel.** `--tal-check --tal-lesbar` meldet `OK LESBARKEIT` jetzt mit „Mira · 1 Weg“: Hat Mira drei ihrer vier Wege hinter sich, steht im Handel „Mira · 1 Weg“. Die Gegenprobe ohne Korrektur scheitert an „Einzahl im Handel · Miras letzter Weg“.
- **Weitere Texte ohne eigene Probe.** Arbeitsplan (Plätze, Beete, Pflanzplätze, Lagertage, Nächte bis zur Ernte, Saatportionen, Eier, Jungfische, Fänge), Kühlfrist am Dorfmarkt, Abholwege im Fachmarkt, knappes Lager in der Spielhilfe, offene Arbeitsschritte, Rückschnitt, Lagerplätze, überholte Aufträge, weitere Posten im Betriebsfenster und bezahlbare Pläne im Spielmenü nutzen dieselben Helfer `Many` im Client und `Count` im Kern.

## Sammellandung 4 mit Zahlenformat, Kreuzung und Frostregel, Ernteversicherung, Kühlstrom, Hauptmenü, Fertigkeiten und Dorfleben

[Spielcode e41242e79856](https://github.com/themakina/Bloom-Prosper/commit/e41242e79856b8c39402fcb02dbac2d7dd8d029182f8cdfaaf52b49d6d7f3a00) · [Prüfstand 31cd7654babb](https://github.com/themakina/Bloom-Prosper/commit/31cd7654babb9ec16d8fd4f44f9ad45bb925d392bf13326fd40e7a6917b526ad) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung4-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung4-Linux.txt 'Sammellandung 4 mit Zahlen im deutschen Format, Kreuzung hinter dringender Arbeit, Frostregel mit Vlies, Ernteversicherung nach Teilernte, Kühlstrom nach den Löhnen, Hauptmenü und Tastenübersicht, Fertigkeiten und Dorfleben unter Linux. Windows und persönliche Abnahme offen.'
```

In Entwicklung auf main, nicht in 1.6.0.0. Ein gemeinsamer Lauf prüft sieben Pakete aus [#208](https://github.com/themakina/Bloom-Prosper/pull/208) (vier Pakete), [#210](https://github.com/themakina/Bloom-Prosper/pull/210), [#187](https://github.com/themakina/Bloom-Prosper/pull/187) und [#188](https://github.com/themakina/Bloom-Prosper/pull/188), die zusammen mit [PR 211](https://github.com/themakina/Bloom-Prosper/pull/211) nach `main` kommen. Jedes Paket hat darunter einen eigenen Abschnitt mit seinen Proben: [Zahlenformat](#zahlen-mit-komma-und-tausenderpunkt-auf-jedem-rechner) · [Kreuzung und Frostregel](#kreuzung-hinter-dringender-arbeit-und-frostregel-mit-wirksamem-vlies) · [Ernteversicherung](#ernteversicherung-nach-teilernte-beim-roden) · [Kühlstrom](#kühlung-nach-den-löhnen-in-der-kassenprognose) · [Hauptmenü](#hauptmenü-mit-seiten-und-tastenübersicht) · [Fertigkeiten](#fertigkeiten-und-freischaltungen) · [Dorfleben](#feste-markttag-und-wanderhändler-im-dorf).

Der Lauf hat 1284 OK-Zeilen, 19 mehr als die [Sammellandung 3 mit Speicherkorrektur, Steuern, Laubrahmen, Imkerei, Börse und Körpersprache](#sammellandung-3-mit-speicherkorrektur-steuern-laubrahmen-imkerei-börse-und-körpersprache) mit 1265. Neu sind die Zeilen DORFFEST, DORFLEBEN, FERTIGKEITEN, FERTIGKEITEN FENSTER, FERTIGKEITEN IM SPIELSTAND, FERTIGKEITEN SPIEL, FERTIGKEITSKATALOG, FREISCHALTUNG ÜBER DEN RANG, FREISCHALTUNGEN, FROSTREGEL STRENG, HAUPTMENÜ, HAUSREZEPT KÜCHE, HAUSREZEPTE, KREUZUNG WARTET, KÜHLUNG NACH LOHN, TASTENBELEGUNG, VERSICHERUNG NACH TEILERNTE, ZAHLEN DEUTSCH und ZAHLEN IM SPIEL. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen ab.

**Wegprobe.** Die [Wegprobe](../../native/Tools/Wegprobe/Program.cs) blendet beim Vergleich mit den beiden historischen Prüfsummenreihen auch den Bienenstand der Imkerei aus der dritten Sammellandung (BP-052.01) aus, wie die übrigen später hinzugekommenen Bereiche. Die Linux-Prüfung von [PR 211](https://github.com/themakina/Bloom-Prosper/pull/211) war vorher an diesem neuen Eintrag gescheitert. Die Wegprobe vergleicht jetzt 1.702 Hilfseinträge auf 23 Höfen vor und nach dem Laden, die Prüfsummen bleiben unverändert.

### Zahlen mit Komma und Tausenderpunkt auf jedem Rechner

Punkt P2 der [Fertig-Liste](../../ROADMAP.md#was-fehlt-damit-das-spiel-fertig-wirkt) ist umgesetzt (BP-105.06).

- **Zahlenformat unabhängig vom Rechner.** `Tal.Tests --quality` meldet `OK ZAHLEN DEUTSCH`. Die Probe stellt den Prozess wie ein englisch eingestelltes Windows auf en-US, die Gegenprobe ohne Umstellung schreibt „9.8 h“. Nach `Measures.UseGerman` stehen „9,8 h“ und „1,07 m/s“, auch in einer Hintergrundaufgabe. `Measures.Count` setzt den Tausenderpunkt, die Jahresseite der Hofchronik beginnt mit „12.345 Stück geerntet · 10.777 verkauft“.
- **Im laufenden Spiel.** Die Clientprobe `--tal-lesbar` meldet `OK ZAHLEN IM SPIEL`. Das Spiel rechnet mit deutschem Zahlenformat, die Hofübersicht zeigt „1.234 verkauft“ und „10.777 m zu Fuß“.

Windows mit englischer Spracheinstellung und die persönliche Abnahme stehen aus.

### Kreuzung hinter dringender Arbeit und Frostregel mit wirksamem Vlies

Zwei Befunde der [Codeprüfung vom 20.12.](../../TECHNICAL_DEBT.md#welche-befunde-aus-der-codeprüfung-vom-2012-sind-noch-offen) sind behoben. Jede Kernprobe schlägt ohne ihre Korrektur fehl.

- **Kreuzung wartet hinter dringender Arbeit (BP-136.10, BP-136.08).** `Tal.Tests --breeding` meldet `OK KREUZUNG WARTET`. Ware, die heute Nacht verdirbt, und ein trockenes Beet gehen dem Stehenlassen vor. Die Saatreife folgt nach dem Gießen, ohne dringende Arbeit nennt die Zeile die Kreuzung. Vor dem ersten Verkauf wartet die Kreuzung nur hinter trockenen Beeten. Die Clientprobe `--tal-zucht` (`OK SAATREIFE 3D`) gießt dafür den nachwachsenden Spender, bevor sie die Saatreife erwartet.
- **Frostregel legt Vlies nur, wo es rettet (BP-079.01, BP-042.06).** `Tal.Tests --regeln` meldet `OK FROSTREGEL STRENG`. Bei −6 °C sind vier Beete gefährdet, Vlies rettet eines. Vorschlag und Selbstmodus legen Vlies für 3 € statt für 12 €, nach dem Laden gleich. Die bisherige Frostprobe der Betriebsregeln zählt den Bedarf ebenso.

Windows und die persönliche Abnahme stehen aus.

### Ernteversicherung nach Teilernte beim Roden

Ein Befund der Codeprüfung vom 20.12. ist bestätigt und behoben (BP-072.05).

- **Roden nach einer Teilernte.** `Tal.Tests --enterprise` und der Kurzlauf `Tal.Tests --preisschutz` melden `OK VERSICHERUNG NACH TEILERNTE`. Ein versichertes Radieschenbeet von 32 m² erstattet bei voller Ernte 18,48 €. Wird der Rest nach zwei Stück mit „Kultur entfernen“ gerodet, bucht die Police 3,08 €, nach vier Stück 6,16 €, einmal je Kulturrunde, auch nach dem Laden. Ohne Ernte gibt es nichts. Die Gegenprobe ohne die Korrektur scheitert an „Erstattung beim Roden nach 1 Korb“.

### Kühlung nach den Löhnen in der Kassenprognose

Ein Befund der Codeprüfung vom 20.12. ist bestätigt und behoben (BP-071.08).

- **Kühlstrom nach dem Lohn.** `Tal.Tests --enterprise` meldet `OK KÜHLUNG NACH LOHN`. Ein Karpfen liegt in der Kühlzelle, der Kühlstrom kostet 0,30 € je Nacht. Eine Teilzeitkraft erhält am Mittwochmorgen 13,60 € Lohn, danach fehlt ein Cent für den Kühlstrom. Die Kassenprognose nennt den Kühlausfall und den Verderb an Tag 3, auch am Morgen vor Schichtbeginn, so wie der Abend es bucht. Reicht die Kasse nicht für den Lohn, fällt die Schicht aus und die Kühlung läuft weiter. Die Gegenproben ohne die Korrektur scheitern an „Kühlausfall nach dem Lohn: Tag 4, Verderb 0,0,0,1“ und an „Ausgefallene Schicht lässt die Kühlung laufen: Tag 4“.

### Hauptmenü mit Seiten und Tastenübersicht

**Titelbild.** Die [Titelprobe](../../native/Tal/TitleChecks.cs) prüft zusätzlich, dass **Neues Spiel**, **Spielstand laden**, **Einstellungen** sowie **Mitwirkende und Lizenzen** je eine Seite neben der Spalte öffnen und ihre Zeile dabei markiert ist. Ein zweiter Klick auf die Zeile, **Esc** und **×** schließen die Seite, erst danach gibt **Esc** den Hof frei. **Enter** startet das Spiel nur, solange keine Seite offen ist. Jeder Urheber auf der Seite „Mitwirkende und Lizenzen“ steht in der Lizenzdatei von Poly Haven. In den drei Formaten und drei Skalierungen gelten auf jeder Seite und in der Tastenübersicht die Regeln der Bedienelemente, der Text der Mitwirkenden endet über **Lizenztexte öffnen**.

**Hauptmenü.** Die Hauptmenüprobe in derselben Datei arbeitet in einem eigenen Spielstandordner mit einem begonnenen Hof auf Platz 1 und einem zweiten Hof auf Platz 3. **Spielstand laden** bietet für Platz 3 **Laden** und für den freien Platz 2 **Neues Spiel** an, **Weiterspielen** bleibt die einzige Haupthandlung. **Spielstände verwalten** öffnet das Fenster der Spielstände, **Esc** führt zur Seite zurück. **Laden** auf Platz 3 sichert Platz 1 mit Tag und Seed und lädt Platz 3, Platz 2 bleibt leer. **Neues Spiel** bietet danach nur Platz 2 an, die Gründung von „Mira“ mit Welt-Seed 263 belegt ihn und lässt Platz 1 und 3 unverändert. Sind alle Plätze belegt, bietet die Seite keine Gründung an. Gesamtlautstärke, Musikschalter und Grafikstufe der Einstellungen ändern dieselben Werte wie die Fenster. **Grafik und Leistung**, **Ton und Musik** und **Bedienung und Darstellung** führen beim Schließen ins Hauptmenü zurück, **Weiterspielen** im Tonfenster ins Spiel. Aus dem laufenden Spiel schließt das Grafikfenster wie bisher zum Hof. Zum Schluss stehen Spielstandordner, Platz, Ton und Grafik wieder wie vorher.

**Tastenbelegung.** Die Tastenprobe öffnet die Übersicht über **Einstellungen → Tastenbelegung** und findet für jede belegbare Funktion eine Zeile. **Standardtasten** ist ohne Abweichung gesperrt. Für „Hof durchsuchen“ lehnt sie **W** mit „Belegt mit „Kamera vor“. Wähle eine andere Taste.“ ab, **R** und **1** mit ihrem eigenen Grund, und übernimmt **P**. **Esc** und ein zweiter Klick auf die Zeile brechen ab, ohne die Taste zu ändern. **Standardtasten** setzt nur die Tasten zurück, Seitenfenster und Schrift des Profils bleiben. **Zurück zur Bedienung** zeigt die bisherige Auswahlliste mit **Alle Tasten**. Aus dem Hauptmenü geöffnet führt **Speichern und schließen** dorthin zurück, im Spiel öffnet **F4** wie bisher die Bedienung und die Übersicht schließt zum Hof.

```bash
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-titel
```

Die Seiten und die Tastenübersicht wurden lokal in der OpenGL-Softwaredarstellung bei 1280 × 720 angesehen. Windows, ein echter Bildschirm und die persönliche Abnahme bleiben offen.

### Fertigkeiten und Freischaltungen

**Fächer und Stufen (BP-056.08).** Der [Kern](../../native/TalTests/SkillTests.cs) ordnet 43 Handgriffe genau einem der vier Fächer Gärtnern, Tierhaltung, Küche und Handel zu, darunter Wasser messen und Laub abschöpfen am Teich sowie Fallobst auflesen und sichten. Gehen, Wasser holen, Pausen, Essen, Bauen, Käufe samt Verladen und Entladen im Fachmarkt und reine Ansichten zählen nicht, ein Einkochgang zählt dreifach. Auf einem neuen Hof erreicht Gärtnern durch eigene Arbeit die Stufen 1 bis 5 bei 25, 90, 220, 450 und 900 Erfahrung. Jede Stufe meldet sich genau einmal und steht in der Hofchronik. Die eigene Arbeit im Fach wird auf Stufe 1, 3 und 5 um 2, 6 und 10 % schneller, eine Arbeit in einem anderen Fach und Mira bleiben gleich schnell. Ein Blick in die Hofchronik und das Laden melden nichts nach. Zwölf manipulierte Fertigkeitsbücher verhindern das Speichern, Speichern und Laden bleiben bytegleich.

**Freischaltungen (BP-094.07).** Elf Freischaltungen öffnen sich über eine Stufe, über den Rang oder über das zuerst Erreichte. Die Auslese der Saatgutbank wächst mit Gärtnern 3 und 5 von drei auf vier und fünf Nachkommen. Mit der Ruhigen Hand hebt die eigene Hühnerpflege das Wohlbefinden um 12 statt 8, die Pflege durch Selma bleibt bei 8, auch in der Vorschau des Weltmenüs. Mit der Eingespielten Küche dauert ein Einkochauftrag 21,50 statt 22,10 Spielminuten, am Herd ist die Hofleitung 21 % schneller. Flinke Übergabe und Teichkunde wirken je 15 % zusätzlich zur Stufe und nur bei ihren Handgriffen. Der erste Schwerpunkt meldet sich mit dem Rang Bekannter Garten nach der Rangmeldung, ein älterer Hof von Tag 74 beginnt ohne nachträgliche Meldung.

**Hausrezepte (BP-070.08).** Vor Küche Stufe 2 nennt die Küche beim Zwetschgenröster den Grund „Hausrezept · Du lernst es mit Küche Stufe 2 (geübt). Bisher Stufe 0.“, setzt nichts an und lehnt auch einen eingeschobenen Kochauftrag ab. Pflaumenmus bleibt offen, und die Charge bietet weiter das Mus an. Mit Stufe 2 meldet sich die Freischaltung, der Röster wird angesetzt, gespeichert, geladen, abgeholt und verkauft. Ein Topf ohne die Stufe wird beim Speichern abgewiesen. Quittenbrot bleibt bis Küche Stufe 4 gesperrt. Alle Proben, die jedes Rezept einkochen, heben die Küche dafür vorher auf die Stufe des Hausrezepts.

**Im Spiel.** Die [Clientprobe](../../native/Tal/SkillChecks.cs) öffnet Hofbuch → Hofchronik → Fertigkeiten und die Hofsuche „Kniff“. Sie liest vier Fächer und elf Freischaltungen, folgt den Wegen zu Schwerpunkten und Saatgutbank und sieht ohne Hühnerstall nur den Grund. 374 Bedienflächen bleiben ohne Überlagerung, alle Texte ungekürzt, der Hof unverändert. Auf einem Hof kurz vor Gärtnern 3 hackt die Figur ein Beet. Zwei Karten melden die Stufe und die Auslese aus vier Nachkommen und führen beide in den Reiter, die Saatgutbank wählt danach aus vier statt drei. Hofpost und Chronik führen ebenfalls hin. Nach Speichern und Laden erscheint keine neue Meldung. In der Hofküche steht der Zwetschgenröster vor Küche Stufe 2 mit „Ab Küche Stufe 2“ statt „Ansetzen“, nach der Stufe setzt die Figur ihn an. Im Schaugarten zeigt die Seite den Ersten Schwerpunkt über den Rang und den Weg zum Hühnerstall.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --fertigkeiten
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-fertigkeiten
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Die persönliche Abnahme fehlt.

### Feste, Markttag und Wanderhändler im Dorf

**Kalender und Feste.** Der [Kern](../../native/TalTests/VillageEventTests.cs) prüft den Katalog: vier Jahreszeitenfeste am Schautag mit Gästetag 120 bis 140 %, Markttag und Wanderhändler mit Saisonwaren ohne Rezept. Ein Probenhof ohne Dorfplatz plant nichts und lehnt Befehle mit Grund ab. Auf einem neuen Hof steht am ersten Tag nur das Frühlingsfest am Tag 14 im Kalender, gleiche Höfe planen gleich. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dorfleben`.

**Spielleitung und Dorfrat.** Eine Spielleitung übernimmt den Kalender, Vorschläge gibt es nur von übermorgen bis zwei Wochen voraus. Ablehnungen nennen Fest, freien Tag, Mindestabstand und Planungsfenster. Drei Termine überstehen Speichern und Laden bytegenau. Nach der Rückgabe plant der Dorfrat in vier Wochen mehrere Termine jeweils vier Tage voraus. Zwölf veränderte Kalender weist das Laden ab.

**Am Termintag.** Hofpost und Talbote kündigen den Markttag am Vortag an. Am Tag hebt der Termin die Nachfrage der zwei gefragten Waren um 3 %, Eingekochtes folgt der Zutat, kein Preis ändert sich. Um halb elf steht jeder anwesende Haushalt auf einer eigenen Zelle auf dem Platz, nach 13:50 Uhr sind alle wieder im Alltag, und der Lohnzettel zeigt den Gästetag 115 %. Der Wanderhändler bleibt zwei Tage am Gasthof, bei Regen trifft sich das Dorf im Gasthof. Am Schautag nennt die Dorfschau das Frühlingsfest.

**Aufbau im Bild.** Auf drei Dorfplänen stehen Mittelstück, drei Marktstände und der Planwagen auf freiem Rasen oder im Beet des Dorfs, mit einem Weg vor jeder Theke und fern von Türen, Kronen, Laternen und Girlanden. Kein Haushalt steht in einem Stand oder im Wagen, und der Aufbau ändert den Spielstand nicht. Gegenprobe: Ohne die Regel für eigene Plätze teilen sich am Gasthof zwei Haushalte eine Zelle, und die Probe schlägt fehl.

**Regen am Vorabend.** Auf Weltzahl 7 sagt der Wetterbericht für den Markttag am Tag 3 Regen an. Beim Tageswechsel zum Tag 2 verlegt das Dorf ihn auf Tag 8, den ersten Tag mit freiem Tag zum zweitägigen Wanderhändler, mit denselben Waren und derselben Nachfrage. Die Hofpost meldet „Markttag verlegt“ mit dem neuen Termin, der Talbote zeigt am neuen Vorabend „verlegt“. Ein zweiter Regen verlegt nicht noch einmal, der Wanderhändler am Gasthof bleibt, und das Laden weist Verlegungen am Gasthof, auf denselben Tag und vor dem Vorabend ab.

**Bedienung.** Im [Spiel](../../native/Tal/VillageEventChecks.cs) zeigt der Dorfkalender kommende Termine ohne gekürzten Text. Die Hofpost-Karte führt mit **Meldung ansehen**, der Posteingang mit **Zum Kalender**, der Talbote über die Zeile zum Dorfleben und die Hofsuche mit „Markttag“ hinein. Am Markttag hängen um 7 Uhr nur Wimpel, um 10 Uhr stehen die Stände, eine Stunde nach Schluss sind sie fort. Der Planwagen steht vom ersten Händlertag bis zum Ende des zweiten am Gasthof, am Tag danach ist er fort. Am Frühlingsfest stehen Wimpel und Maibaum. **Zeigen** führt die Kamera zum Platz, das Ansehen ändert den Spielstand nicht. Kurzlauf: `--tal-check --tal-dorffest`.

**Mit der Börse.** Die Börse aus der dritten Sammellandung setzt die Nachfrage jeder Ware mit Kurs in der Nacht neu. Über den Haken `CalendarPush` rechnet sie den Schub eines Termins wieder ein, so wirkt er mit und ohne Börse genau einmal. Die Kernprobe liest für den Markttag 30 ‰, für den Wanderhändler 45 ‰ und am Tag danach nichts, und die Börsenprobe behält am Markttag den Wochenmarkt wie ohne Börse.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Eine Spielwoche mit Fest, Markttag und Wanderhändler bleibt persönlich zu prüfen.

## Sammellandung 3 mit Speicherkorrektur, Steuern, Laubrahmen, Imkerei, Börse und Körpersprache

[Spielcode 6cc5f3160ae4](https://github.com/themakina/Bloom-Prosper/commit/6cc5f3160ae45477c638e5a59926efba5d5ba47b16319175ae5e6b610cce9c55) · [Prüfstand 6fc32dd0fedf](https://github.com/themakina/Bloom-Prosper/commit/6fc32dd0fedf97c0bb56144b5c2df7a570195815357c6f471443ad373fffbf6d) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung3-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung3-Linux.txt 'Sammellandung 3 mit Erfahrungsgrenze des Personals, Spielständen aus 1.3.0.0, Dauerlauf, Steuern, Laubrahmen, Schollen, Hüttentür, Imkerei, Börse und Körpersprache unter Linux. Windows und persönliche Abnahme offen.'
```

Ein gemeinsamer Lauf prüft sechs Pakete aus [#209](https://github.com/themakina/Bloom-Prosper/pull/209), [#177](https://github.com/themakina/Bloom-Prosper/pull/177), [#178](https://github.com/themakina/Bloom-Prosper/pull/178), [#181](https://github.com/themakina/Bloom-Prosper/pull/181), [#182](https://github.com/themakina/Bloom-Prosper/pull/182) und [#184](https://github.com/themakina/Bloom-Prosper/pull/184), die zusammen mit [PR 211](https://github.com/themakina/Bloom-Prosper/pull/211) nach `main` kommen. Jedes Paket hat darunter einen eigenen Abschnitt mit seinen Proben: [Speicherkorrektur und Dauerlauf](#dauerlauf-über-mehrere-spieljahre-und-spielstände-aus-1300) · [Steuern](#steuern-auf-den-hofgewinn) · [Laubrahmen, Schollen und Hüttentür](#laub-als-bildrahmen) · [Imkerei](#imkerei-mit-bienenstand-honig-wachs-und-kerzen) · [Börse](#börse-im-tal) · [Körpersprache](#körpersprache-der-figuren).

Der Lauf hat 1265 OK-Zeilen, 28 mehr als die [Sammellandung 2 mit Obstbäumen, Schnittblumen, Rasen, Talgeschichte, Aubergine, Wintergemüse und Ego-Ansicht](#sammellandung-2-mit-obstbäumen-schnittblumen-rasen-talgeschichte-aubergine-wintergemüse-und-ego-ansicht) mit 1237. Neu sind die Zeilen BIENEN IM WELTMENÜ, BIENENJAHRE, BIENENKARTEN, BIENENSTAND, BIENENWINTER, BÖRSE, BÖRSE FENSTER, DAUERLAUF, ERFAHRUNGSGRENZE, FREIGABESTÄNDE, HONIGERNTE, HÜHNERALLTAG, HÜTTENTÜR, IMKEREI IM PREISSCHUTZ, IMKEREI IM SPIELSTAND, IMKEREI SPIEL, KERZEN, LAUBRAHMEN, LEBENDIG, SCHOLLEN, STEUERN BESCHEID, STEUERN BETRIEB, STEUERN FENSTER, STEUERN JAHRESLAUF, STEUERN SPIELSTAND, STEUERN TARIF, TRACHT und VOLKSABGABE. Die übrigen Proben bleiben grün, sonst weichen nur Messzeiten und Zählungen der neuen Waren ab.

### Dauerlauf über mehrere Spieljahre und Spielstände aus 1.3.0.0

**Spielstände aus 1.3.0.0.** Drei [Spielstände](../../native/TalTests/Fixtures/Freigaben) wurden mit dem Code der Freigabe 1.3.0.0 gespeichert. In jedem wässert Enno als Aushilfe einen Apfelbaum und hält die Gießkanne, während deine Figur zum Einkochen an den Herd, zum Kompostansatz an den Komposter oder zur Wasserprobe an den Brunnen geht. 1.3.0.0 ließ das zu. Seit 1.4.0.0 lehnte das Laden diese Stände mit „Gießkanne gleichzeitig für dich und das Personal reserviert“ ab, die Wasserprobe war bisher nicht als betroffen bekannt. Jetzt nimmt das Laden den Gang deiner Figur zurück wie ein Abbruch vor dem ersten Handgriff. Die [Kernprobe](../../native/TalTests/ReleaseSaveTests.cs) vergleicht mit den Rohdaten der Datei: Ennos Gießauftrag, die Kasse, das Wasser in Kanne und Brunnen und die Ware bleiben gleich. Die Hofpost meldet „Beim Laden zurückgenommen · Einkochen. Enno hat die Gießkanne. …“ genau einmal, auch nach erneutem Speichern und Laden. Sobald Enno fertig ist, nimmt das Spiel denselben Gang wieder an und erledigt ihn. Ohne die Übernahme scheitert die Probe schon beim Laden. Die Logikprüfung lädt die drei Stände wie alle anderen Testdaten und spielt sie zufällig weiter.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --freigabestaende
```

**Ein Spieljahr am Stück.** Der [Dauerlauf](../../native/TalTests/LogicYears.cs) gründet wie das Spiel einen Hof mit Dorfleben und 32 € und spielt nur über die gewöhnlichen Befehle: Beete anlegen, säen, gießen, jäten, düngen und ernten, verkaufen, einkochen, Stall, Teich und Bäume versorgen, Parzellen kaufen, Häuser und Anlagen bauen, Aushilfe und Teilzeitkraft einstellen und Schichten buchen. Ab dem zweiten Jahr kommen Ernteversicherung, Betriebsregeln, Lieferverträge, Steuerpflicht und ein Kreditprofil dazu, an jedem Tag Zufallsgriffe aus der Logikprüfung. Zum Ausbau gehört ein Bienenstand mit Volk, Durchsicht, Fütterung, Honigernte und Kerzen. Wie im Spiel laufen die Talgeschichte und die Hofpost von Anfang an mit ([Dauerlauf wie im Spiel](#dauerlauf-wie-im-spiel-und-hohe-seitenfenster-über-der-werkzeugleiste)). Nach jedem Teil des Tages gelten die Integritätsregeln für Ware, Dienste und Reservierungen, jeden Abend stimmt die Kasse mit den Buchungen. Einmal am Tag speichert der Lauf, lädt, vergleicht beide Kopien und spielt sie gleich weiter, jeden fünften Tag geht es mit der geladenen Kopie weiter. Nach den Zufallsgriffen muss der Hof außerdem speicherbar sein, auch wenn ihre Aufträge noch laufen ([Speicherprobe](#speicherprobe-nach-den-zufallsgriffen-und-weltmarkt-im-dauerlauf)). Ein Hof ohne Saat, Ware und Geld gilt als Sackgasse. Der volle Kernlauf spielt ein Jahr mit Startwert 1 und meldet `OK DAUERLAUF`.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf-kurz
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 6 101 3 4
```

**Erfahrung des Personals.** Ein Hof über zehn Spieljahre ließ sich im zehnten Jahr nicht mehr speichern: „Ungültiger Tal-Spielstand (Personal, Schicht oder Lohnzettel)“. Die Aushilfe Tomke war seit 86 Spieltagen angestellt und hatte 1.002 Punkte Erfahrung in Gartenpflege gesammelt. Über Stufe 3 führt Erfahrung zu keiner weiteren Stufe, sie zählte aber ohne Grenze weiter, während die Ladeprüfung höchstens 1.000 je Fach annimmt. Ausgeschiedene Kräfte bleiben mit ihrer Erfahrung im Personalbuch, eine Kündigung half daher nicht. Das betrifft alle Freigaben bis 1.6.0.0. Jetzt bleibt die Erfahrung an dieser Grenze stehen. Die [Probe](../../native/TalTests/LogicYears.cs) lässt Tomke mit 998 Punkten eine Schicht arbeiten: Die Erfahrung endet bei 1.000, der Hof lässt sich speichern und lädt unverändert. Ohne die Grenze endet sie bei 1.010 und das Speichern scheitert. In 1.6.0.0 setzt eine Fortbildung im betroffenen Fach die Erfahrung nach dem Kurs auf null, danach lässt sich der Hof wieder speichern.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --erfahrungsgrenze
```

**Längere Läufe.** Mit dem Spielcode von 1.6.0.0 blieben drei Höfe über je sechs Spieljahre (Startwerte 101, 8020 und 15939, 964 Speicherstände, zusammen knapp acht Minuten) ohne Befund der Klassen P0 bis P2, ebenso drei Höfe über je vier Spieljahre mit zwölf Zufallsgriffen je Tag (Startwerte 500, 8419 und 16338, 617 Speicherstände). Der Hof 900 über zehn Spieljahre mit sechs Zufallsgriffen je Tag ließ sich an Tag 549 nicht mehr speichern, das ist der Fehler bei der Erfahrung. Mit der Korrektur spielt derselbe Hof alle zehn Jahre ohne Befund: 2141 Ernten, 3832 Stück verkauft, 29 Einstellungen, 80 Schichten, 523 Speicherstände, Rang 5, rund sechs Minuten. Ein Hof über zwanzig Spieljahre (Startwert 77) blieb mit der Korrektur ebenfalls ohne Befund: 5215 Ernten, 10046 Stück verkauft, 101 Beete und Häuser, 875 Speicherstände, rund elf Minuten. Mit der Korrektur des Ortsklimas spielen Hof 3000 über zehn Spieljahre mit zwölf Zufallsgriffen je Tag (481 Speicherstände, 2155 Ernten, rund sechseinhalb Minuten) und Hof 5000 über fünfzehn Spieljahre mit acht Zufallsgriffen je Tag (633 Speicherstände, 3544 Ernten, rund siebeneinhalb Minuten) ohne Befund, ebenso die Höfe 101, 8020 und 15939 über je acht Spieljahre mit sechs Zufallsgriffen je Tag auf dem Stand nach der Sammellandung 2. Ohne die Korrektur meldeten Hof 3000 zwei, Hof 5000 drei und Hof 8020 drei Abweichungen nach dem Laden.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 4 500 3 12
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 10 900 1 6
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 20 77 1 6
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 10 3000 1 12
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --dauerlauf 15 5000 1 8
```

### Steuern auf den Hofgewinn

**Im Kern.** Die [Kernprobe](../../native/TalTests/TaxTests.cs) rechnet den Tarif nach § 32a EStG 2026 mit dem Freibetrag für Land- und Forstwirte (`OK STEUERN TARIF`) und stellt Bescheide mit Freibetrag, Verlustvortrag und Schätzung aus (`OK STEUERN BESCHEID`). Sie spielt drei Steuerjahre mit Vorauszahlungen, Erstattungen und Zuschlägen (`OK STEUERN JAHRESLAUF`), lehnt manipulierte Spielstände ab (`OK STEUERN SPIELSTAND`) und vergleicht auf einem gespielten Hof über zwei Jahre Tagesbuch, Steuerbuch und Ergebnisrechnung (`OK STEUERN BETRIEB`). Gebucht wird nur über die gemeinsamen Wege `Pay` und `Game.BookMoney`, die Probe gegen Preismanipulation nimmt Erklärung, Steuerpflicht und Abgabe mit auf.

**Im Spiel.** Die [Clientprobe](../../native/Tal/TaxChecks.cs) nimmt den Weg **Hofbuch → Hofkasse → Kassenstand → Steuern** und die Hofsuche „Steuererklärung“. Sie beginnt die Steuerpflicht über die Seite, gibt die Erklärung für Jahr 1 ab und liest den Bescheid. Danach prüft sie den Fehlbetrag im Kassenstand, die Zeile „Steuern vom Einkommen“ in der Ergebnisrechnung, Speichern und Laden sowie das Ende der Pflicht, die erst im nächsten Spieljahr wieder beginnen kann. Jede Zeile der Seite passt in ihren Platz (`OK STEUERN FENSTER`).

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --steuern
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --preisschutz
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-steuern
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein ganzes Steuerjahr mit Erklärung und Bescheid bleibt persönlich zu prüfen, siehe [offene Risiken](../../TECHNICAL_DEBT.md).

### Laub als Bildrahmen

**Lage im Bild.** Die [Clientprobe](../../native/Tal/FoliageFrameChecks.cs) lädt den Schaugarten in der Morgenansicht und schaltet **Grafik und Leistung → Laubrahmen** ein. Beide Zweige hängen an der Lage, die sich aus der Kamera berechnet, werfen keinen Schatten und haben keine Kollision. Für 4:3, 16:9 und 21:9 rechnet die Probe jeden Blattpunkt beider Zweige ins Bild. Kein Punkt liegt näher als 1,5 m am Auge oder innerhalb einer Ellipse über 86 % der Bildbreite und 52 % der Bildhöhe. Der linke Zweig bleibt links, der rechte rechts. Ganz zurückgezogen liegt jeder Punkt außerhalb des Sichtfelds. Bei 16:9 müssen mehr als 600 Blätter mit im Mittel mehr als sechs Punkten je Blatt im Bild liegen, der Lauf zählt 802 Blätter. Jeder der vier Äpfel hängt höchstens 2 cm vom Holz entfernt. Die Grafikprobe meldet 31 Einzelwerte.

**Jahreszeit und Zurückziehen.** Im Winter bleibt nur Holz, im Frühling kommen Laub und Blüte dazu, im Herbst Laub und Äpfel ohne Blüte. In der Draufsicht, in der Beetansicht und in der weiten Übersicht verschwinden die Zweige. Nach der Rückkehr zur Morgenansicht stehen sie wieder ganz im Bild. Mit **Aus** ist der Rahmen weg. Die Probe stellt die Wahl zurück, der Spielstand ist danach bytegleich.

**Schollen im frischen Beet.** Ein frisch angelegtes, frei gemaltes Beet liegt grob umgegraben, nach der Saat werden aus den Schollen feine Krümel. Die Gestaltungsprobe zählt die Schollen und prüft, dass sie mit den Füßen in der Krume liegen und an Hochbeeten nicht ins Holz ragen (`OK SCHOLLEN`).

**Eimer und Korb an der Hütte.** Holzeimer und Weidenkorb stehen neben der Tür der eigenen Hütte. Die Grafikprobe prüft Lage am Boden, in der Grundfläche, getrennt stehend und nur an der eigenen Hütte (`OK HÜTTENTÜR`).

Zur gezielten Wiederholung nach den regulären Builds:

```bash
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-laubrahmen
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-gestalten
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-grafik
```

Die Probe rechnet ohne Bildausgabe. Das Bild wurde in der Cloud nur unter Compatibility mit Softwaredarstellung angesehen. Bild auf einer Grafikkarte unter Windows, Forward+ mit Tiefenschärfe und persönliche Abnahme fehlen.

### Imkerei mit Bienenstand, Honig, Wachs und Kerzen

**Im Kern.** Die [Kernprobe](../../native/TalTests/ApiaryTests.cs) baut einen Bienenstand und kauft das Volk erst am Stand (`OK BIENENSTAND`), erntet Honig mit den Kosten für die Gläser (`OK HONIGERNTE`) und teilt die Tracht zwischen mehreren Völkern (`OK TRACHT`). Sie prüft Winterhunger und Futter (`OK BIENENWINTER`), die Abgabe eines Volks (`OK VOLKSABGABE`), 20 manipulierte Spielstände (`OK IMKEREI IM SPIELSTAND`), die spielbaren Karten (`OK BIENENKARTEN`), zwei Bienenjahre (`OK BIENENJAHRE`) und das Weltmenü (`OK BIENEN IM WELTMENÜ`). Aus eigenem Wachs entstehen Kerzen mit genau einmal bezahlten Dochten (`OK KERZEN`), auch die Probe gegen Preismanipulation kauft Dochte.

**Im Spiel.** Die [Clientprobe](../../native/Tal/ApiaryChecks.cs) baut den Bienenstand über die Hofübersicht, setzt im Fenster ein Volk ein, sieht es über das Weltmenü durch und erntet im Fenster. Danach zieht sie aus den Wachsplatten Kerzen, findet den Stand über die Hofsuche, öffnet die Hilfe, speichert, lädt und gibt das Volk mit Rückfrage ab. Modell und Auslage für Honig, Wachs und Kerzen sind dabei im Bild (`OK IMKEREI SPIEL`).

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --imkerei
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-imkerei
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein ganzes Bienenjahr mit Durchsicht, Ernte, Winterfutter und Kerzen bleibt persönlich zu prüfen.

### Börse im Tal

**Im Kern.** Die [Kernprobe](../../native/TalTests/MarketTests.cs) prüft zuerst die Gründung: `Valley.Create` bleibt ohne Börse, `Valley.NewFarm` beginnt mit ihr und mit einer Auswahl für morgen. Derselbe Hof läuft 40 Nächte neben einer Kopie ohne Börse. Wetter, Vorhersage und Zufallsfolge bleiben gleich, Wochenmarktware hat die Nachfrage der Kopie mal ihrem Kursfaktor, an zwölf Freitagen und Samstagen höher und an fünf Montagen niedriger. Ein Dorftermin hebt oder senkt die Nachfrage nur im Band. Zwei gleiche Höfe schreiben gleiche Kurse, auch nach dem Laden. Danach spielen vier neue Höfe je 120 Tage. Nach jeder Nacht liegt jeder Kurs höchstens 18 % vom Mittel und hat sich höchstens 6 % bewegt, die Bewegung ist als Schwung gespeichert, die Nachfrage folgt aus Kurs und Wochenmarkt im Band 0,82 bis 1,18, Eingekochtes folgt seiner Zutat, und zehn Spielstunden ändern die Nachfrage des Tages nicht. Der Preis jeder Ware ergibt sich an jedem dieser Tage aus Grundpreis, Nachfrage aus dem Kurs, Saison und genau einem Mengenfaktor aus Liefermenge und Knappheit des Tals (`Game.SupplyFactor`). Kein Weg zählt doppelt, und beide Wege kommen vor. Jede beginnende Marktmeldung steht in der Hofpost, der Talbote zeigt die Börsenzeile. Kein Anlass der Auswahl biegt ein Verb oder Zahlwort nach der Ware, weil Namen wie Möhre in der Einzahl und Heidelbeeren in der Mehrzahl stehen. Eine gewählte Meldung verschiebt den Kurs ihrer Ware in der ersten Nacht genau um ihren Schub gegen einen ruhigen Markttag und erreicht etwa die angekündigte Spitze, andere Waren bleiben unberührt. Viel verkaufte Ware ergibt ein Überangebot mit dem Anlass „Überangebot bei …, Händler halten sich zurück“, der erste Tag einer Jahreszeit einen „Saisonauftakt: … wieder gefragt“. Ein Gegenmodell wählt einmal am Tag eine andere Meldung aus der Auswahl. Bei Zeitlimit, Dienstfehler und ungültiger Antwort bleibt die Kernregel und ist für den Tag abgeschlossen. Anhalten lässt die Preise von heute stehen und stellt ab der Nacht die Nachfrage des Kerns her. Fortsetzen nach dem Laden setzt Kurse und Schwung fort, ein bestehender Hof schaltet die Börse ein. 30 beschädigte Spielstände lehnt das Laden ab.

**Kasse.** `--boerse-balance 60 168` spielt den einfachen Hof der Balance-Messung in 60 Welten über drei Spieljahre, jede Welt einmal mit und einmal ohne Börse, und vergleicht die Kasse nach einer Woche, an Tag 28 und am Ende. Das Ergebnis steht in [GAME_BALANCE.md](../../GAME_BALANCE.md) unter „Was ändert die Börse im Tal?“. Die Messung gehört nicht zum Prüflauf.

**Im Spiel.** Die [Clientprobe](../../native/Tal/MarketChecks.cs) gründet einen Hof, wartet auf einen Markttag mit laufender Meldung und öffnet die Börse über die Börsenzeile im Talboten. Das Fenster zeigt Talindex mit Verlauf, den Wochenmarkt als erste Zeile, laufende Meldungen, die Meldung für morgen und die Bewegungen der Nacht, jeder Text passt in seine Spalte. **Börse anhalten** ändert keinen Preis von heute, der Talbote zeigt danach wieder die Preiszeile des Kerns, **Börse einschalten** setzt fort. Die Hofsuche führt über „Aktie“ zur Börse. Ein bestehender Hof ohne Börse schaltet sie im Fenster ein, nach der ersten Nacht erscheint die Börsenzeile. Ansehen ändert den Hof nicht, alle Bedienflächen liegen ohne Überlagerung im Bild.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --boerse
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --boerse-balance 60 168
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-boerse
```

Persönliche Abnahme und die Prüfung unter Windows fehlen.

### Körpersprache der Figuren

Die [Clientprobe](../../native/Tal/LifeChecks.cs) lässt auf Hof 263 nur die Bilduhr laufen, der Hof bleibt im selben Zustand. Danach prüft die [Hühnerprobe](../../native/Tal/HenChecks.cs) eine eigene Hühneransicht ohne Spielwelt.

**Standbein und Gesten.** Fünfzig Sekunden ruhiger Stand: Das Gewicht liegt einmal ganz auf dem linken und einmal ganz auf dem rechten Bein. Eine Minute im Schnee zeigt Hände reiben oder Hände in den Taschen, nie Hände in den Hüften oder Stirnwischen. Eine Minute mittags in der Mitte des Sommers bei Sonne verlangt mindestens 25 °C am Wohnhaus und zeigt Stirnwischen oder Augen beschatten, nie eine Kältegeste. Mitten in einer Geste hält die Pause Körper, Kopf, beide Hände und den Blick an. Nach dem Hacken eines Beets streckt sich die Hofperson binnen sieben Sekunden. Steht die Müdigkeit der Hofperson sechs Sekunden lang auf 95 %, liegt ihre müde Haltung über 90 %, sechs Sekunden bei 10 % bringen sie unter 10 %. Erschöpft neigen sich die Schultern mehr als 0,08 rad und der Kopf mehr als 0,1 rad weiter nach vorn als ausgeruht, und unter den Gesten bei mildem Wetter liegt der Anteil von Hüften und Kreuz um mehr als zehn Prozentpunkte höher.

**Haltungen ohne eigene Pose.** Binden, Strauß aufstellen und zurückholen zeigen Handarbeit, Löwenzahn bei 30 % des Auftrags Jäten und bei 80 % Essen, Trinken und Mahlzeit die Essenshaltung. Jedes Mal liegt mindestens eine Hand mehr als 12 cm von ihrer Lage im leeren Stand entfernt, und die Pose bleibt endlich.

**Bögen an Wegecken.** Auf dem Weg vom Wohnhaus zum Beet bei (7, 4) weicht die Figur in den Bögen um mehr als 2 und höchstens 12 cm vom Zellenweg ab, zwischen zwei Bildern bewegt sie sich höchstens 5 cm und steht bei der Ankunft genau in der Zellmitte.

**Begegnung und Gespräch.** Mira geht einen Schritt auf die Hofperson zu. Beide sehen sich an und nicken, die Pause hält beide Köpfe an, danach blickt die Hofperson weg und wieder zu Mira. Für das Gespräch ersetzt die Probe die Kernabfrage `Valley.ChatPartner` aus dem Paket „Beziehungen zu Dorfbewohnern“, die bis dahin als Attrappe kein Gegenüber liefert. Mira steht dafür neben der Hofperson: Nach drei Sekunden zeigen beide die Gesprächshaltung und sind einander zugewandt (Kosinus über 0,95). Ohne Gegenüber stehen beide nach einer Sekunde wieder ruhig.

**Ausweichen.** Die Probe schiebt die Hofperson und Mira selbst über neun Felder eines geraden Wegs aufeinander zu, mit 1,25 Metern je Sekunde. Beide halten sich mehr als 20 cm rechts und kommen sich nie näher als 40 cm, keine weicht mehr als 30 cm vom Zellenweg ab, und zwischen zwei Bildern rückt die Hofperson höchstens 5 cm weiter. Mitten im Ausweichen halten zwei Bilder Pause beide an. Am Ziel stehen beide genau in der Zellmitte. Danach steht Mira mitten auf dem Weg. Die Hofperson geht mit mehr als 45 cm Abstand und höchstens 40 cm Versatz an ihr vorbei, Mira tritt dabei mehr als 10 und höchstens 15 cm zur Seite. Danach stehen beide wieder genau in der Zellmitte. Zuletzt sucht die Probe auf der Karte neun begehbare Felder in einer Reihe, neben denen rechts in der Mitte eine Wand, ein Gebäude oder ein Zaun liegt und links alles frei ist, nicht den Kartenrand. Gehen Hofperson und Mira dort aufeinander zu, rückt die Hofperson zur Wand hin mehr als 6 und weniger als 13 cm ab, Mira mehr als 20 cm, und beide bleiben mehr als 30 cm auseinander. Danach kehren beide an ihre vorigen Standorte zurück.

**Hühneralltag.** Fünf Hennen und ein Hahn laufen bei 40 Bildern je Sekunde im Auslauf mit gefüllten Trögen. In 100 Sekunden mildem Wetter beginnen Scharren, Putzen, Flügelschlagen und Strecken, aber weder Sandbad noch Stehen auf einem Bein, und keine Henne kräht. Beim Scharren reicht eine Zehe mehr als 7 cm hinter ihre Lage im Stand, danach pickt der Schnabel bis weniger als 6 cm über den Boden. Mitten im Putzen liegt der Schnabel mehr als 5 cm hinter der Körpermitte und 6 bis 14 cm daneben, beim Flügelschlagen stehen beide Flügel mehr als 1 rad offen, beim Strecken reicht eine Zehe mehr als 8 cm nach hinten. Unterwegs steht der Kopf in mehr als der Hälfte der Bilder still, während der Körper weitergeht, und schnellt mit mehr als doppelter Körpergeschwindigkeit vor. Im ruhigen Stand hält der Blick in mehr als der Hälfte der Bilder still und springt mit über 4 rad/s. Jeder Trogbesuch trifft mit dem Schnabel Futter oder Wasser, die Vorräte im Stall bleiben unverändert. Nach zwölf Sekunden Nacht schlafen alle ohne Tätigkeit, am Morgen kräht der Hahn mit dem Schnabel mehr als 3 cm über dem Kopf. Eine Minute Kälte plustert alle auf, ein Huhn zieht einen Fuß mehr als 6 cm hoch, Sandbad und Flügelschlagen beginnen nicht. Zwei Minuten Hitze mit Sonne bringen ein Sandbad mehr als 6 cm tief ohne sichtbare Füße, im Stand stehen die Flügel mindestens 0,15 rad ab, und niemand steht auf einem Bein. Eine halbe Minute Regen bringt kein Sandbad. Danach steht 40 Sekunden lang ein Mensch mitten im Auslauf. Ruhende Hühner, die seit einer halben Sekunde hinsehen, richten den Kopf in mehr als 80 % der Bilder auf weniger als 0,1 rad genau zu ihm aus, so weit der Hals reicht. Wer näher als 1,1 m steht, hat dabei keine Gewohnheit außer dem Krähen. Fünf Sekunden nach seinem Weggang sieht kein Huhn mehr hin. Der Schnabel geht nie mehr als 5 mm unter den Boden, und drei Bilder Pause halten Köpfe, Füße und Flügel an.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-lebendig
```

Die Gesten, Blicke, die Gesprächshaltung und die Hühner wurden in der Cloud mit OpenGL-Softwaredarstellung angesehen. Windows, große Schrift, die Wirkung über eine längere Spielzeit und die persönliche Abnahme bleiben offen.

## Sammellandung 2 mit Obstbäumen, Schnittblumen, Rasen, Talgeschichte, Aubergine, Wintergemüse und Ego-Ansicht

[Spielcode a00f64b027eb](https://github.com/themakina/Bloom-Prosper/commit/a00f64b027eba18908c059b57907176c80ee92a5fe6643331d25e5ecdbbd45bb) · [Prüfstand 1d9a6e933f87](https://github.com/themakina/Bloom-Prosper/commit/1d9a6e933f8785599e1101950bb8fd6471a11ad03f72b55c98a89a7b5214ac94) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung2-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung2-Linux.txt 'Sammellandung 2 mit Birne und Süßkirsche, Obstgläsern, Rosen, Lilien, Zinnien, Schmuckkörbchen, Wiesenstrauß, Rasen, Talgeschichte, Aubergine, Lauch, Pastinake, Schwarzwurzel, Radicchio und Ego-Ansicht unter Linux. Windows und persönliche Abnahme offen.'
```

Ein gemeinsamer Lauf prüft zehn Pakete aus [#180](https://github.com/themakina/Bloom-Prosper/pull/180), [#189](https://github.com/themakina/Bloom-Prosper/pull/189), [#198](https://github.com/themakina/Bloom-Prosper/pull/198), [#203](https://github.com/themakina/Bloom-Prosper/pull/203), [#204](https://github.com/themakina/Bloom-Prosper/pull/204) und [#201](https://github.com/themakina/Bloom-Prosper/pull/201), die zusammen mit [PR 207](https://github.com/themakina/Bloom-Prosper/pull/207) nach `main` kommen. Jedes Paket hat darunter einen eigenen Abschnitt mit seinen Proben: [Birne und Kirsche](#birnen-kirschen-und-fruchtformen) · [Rosen und Lilien](#rosen-und-lilien-als-schnittblumen) · [Sommerblumen](#zinnien-und-schmuckkörbchen-als-schnittblumen) · [Wiesenstrauß](#wiesenstrauß-aus-der-eigenen-wiese) · [Rasen](#gras-abtragen-und-rasen-ansäen) · [Talgeschichte](#talgeschichte-mit-kapiteln-und-anliegen) · [Aubergine](#aubergine-als-beetkultur) · [Lauch und Pastinake](#lauch-und-pastinake-als-wintergemüse) · [Schwarzwurzel und Radicchio](#schwarzwurzel-und-radicchio-für-herbst-und-winter) · [Ego-Ansicht](#ego-ansicht-der-hofperson).

Der Lauf hat 1237 OK-Zeilen, 35 mehr als der [Freigabelauf für 1.6.0.0](#freigabelauf-für-1600) mit 1202. Neu sind die Zeilen ANSAAT, ANSAAT 3D, AUBERGINE, BIRNE UND KIRSCHE, BLÜTENFORMEN, EGOANSICHT, EGOSCHRITT, FRUCHTFORMEN, LAUCH UND PASTINAKE, LILIEN, LILIENVASE 3D, ROSEN, ROSENSTRAUSS 3D, SCHNITTBLUMEN, SCHWARZWURZEL UND RADICCHIO, TALGESCHICHTE ABLAUF, TALGESCHICHTE FENSTER, zweimal TALGESCHICHTE IM SPIEL (Hof 263 und ein zweiter Hof), TALGESCHICHTE JAHRESZEITLÄNGE, TALGESCHICHTE KATALOG, TALGESCHICHTE SCHUTZ, TALGESCHICHTE ÄLTERER HOF, WIESENSTRAUSS, WIESENSTRAUSS 3D und ZINNIEN, dazu neun Zeilen BEETDECKUNG für die neuen Beetkulturen Aubergine, Lauch, Pastinake, Schwarzwurzel, Radicchio, Rose, Lilie, Zinnie und Schmuckkörbchen. Die übrigen Proben zählen die neuen Kulturen, Waren und Karten mit und bleiben grün, sonst weichen nur Messzeiten ab.

### Birnen, Kirschen und Fruchtformen

**Obstbäume.** Die Zeile `OK Obstbäume` aus dem [Kern](../../native/TalTests/ContentTests.cs) kauft und pflanzt jetzt auch Williams Christ, Conference, Hedelfinger Riesenkirsche und Lapins, prüft den Ertrag ohne Spender, die Zeile „Heute am Hof“, die Ernte mit Sorte und Lagerfrist, das Laden und den Verkauf. Im Pflanzenbuch stehen Birne und Kirsche als Art *Pyrus communis* und *Prunus avium* mit GBIF-Beleg (`--flora`). Die Beetberatung ordnet „Sind die Kirschen reif?“ einer anderen Kultur zu, „Braucht die Kirschtomate Wasser?“ bleibt beim Tomatenbeet.

**Gläser.** `OK Baumobst in der Hofküche` kocht Aprikosenkonfitüre, Pfirsichkompott, Granatapfelgelee, Birnenkompott und Kirschkonfitüre aus der Ernte der bevorzugten Sorte, prüft das Glas mit Sorte und Güte, Laden und Verkauf und lehnt Äpfel als Ersatz ab. Die Dorfschau zählt die neuen Gläser unter Eingemachtes, die Hofchronik zählt sie zu den Erzeugnissen.

**Fruchtformen und Bedienung.** Im [Spiel](../../native/Tal/FruitFormChecks.cs) misst `OK FRUCHTFORMEN` die Fruchtnetze aller Baumfrüchte: Jede Form weicht vom Apfel ab, die Birne ist mehr als 5 cm höher als der Apfel, Kirschen sind kleiner und hängen paarweise an langen Stielen. `OK BIRNE UND KIRSCHE` sucht Williams Christ und Lapins im Hofatlas und findet dort Art und „Sorte planen“, blättert in der Obsternte zu den fünf neuen Gläsern und folgt bei der Kirschkonfitüre ohne eigene Ernte „Obstsorte ansehen“ bis zur Sorte Lapins. Gebucht wird dabei nichts.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --content
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-fruchtformen
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Wie die Formen im laufenden Bild wirken, ist nicht geprüft. Unter Windows ist dieser Stand weder gebaut noch gestartet. Eine Obsternte mit Birne und Kirsche bleibt persönlich zu prüfen.

### Rosen und Lilien als Schnittblumen

**Arten und Nachfrage.** `OK SCHNITTBLUMEN` aus dem [Kern](../../native/TalTests/CutFlowerTests.cs) verlangt, dass jede Blütenkultur des Pflanzenbuchs auch eine Schnittblume ist. Die Rose steht als Gartenrose *Rosa × hybrida*, die Lilie als Madonnenlilie *Lilium candidum* im Pflanzenbuch, die Hagebutte bleibt bei der Gattung *Rosa*. Lotte am Markt fragt beide Blumen jede Woche nach, die Dorfschau zählt sie zu „Kräuter und Blüten“, die Kühlzelle verlängert ihre Vasenfrist wie bei Gemüse. Eine Tomate bindet keinen Strauß, der Hinweis nennt alle vier Blumen.

**Vom Beet zum Strauß.** `OK ROSEN` legt ein Beet an, setzt Jungpflanzen und fragt die Beetberatung: Lilien gelten dort als andere Pflanze, Rosen und Edelrosen gehören zum Beet. Mit Kompost zu jedem Schnitt bleiben drei Schnitte in Premium mit sechs Tagen Vasenfrist, die Pflanzung treibt danach weiter. Die drei Schnitte werden zum Strauß gebunden und am Hofstand mit genau einer Zahlung verkauft. `OK LILIEN` bindet drei Lilien, stellt sie auf den Gartentisch, holt sie zurück und löst den Strauß. Nach jedem Schritt wird gespeichert und geladen, der Stand muss gleich bleiben.

**Blütenformen und Bedienung.** Im [Spiel](../../native/Tal/BloomFormChecks.cs) misst `OK BLÜTENFORMEN` Rose und Lilie in vier Beetvarianten: Junge Pflanzen tragen keine Blüte, Knospen haben weniger Blütenfläche als offene Blüten, die reife Pflanze ist deutlich höher als die junge und anders geformt als Basilikum und Schnittlauch, deren Formen die übrigen Kulturen ausleihen. Jede Schnittblume hat eine eigene Vase und einen eigenen Bund in der Auslage des Hofstands. `OK ROSENSTRAUSS 3D` bindet über **Handel → Floristik** einen Rosenstrauß und verkauft ihn am Hofstand, `OK LILIENVASE 3D` stellt Lilien über das Weltmenü auf den Gartentisch und findet dort das Vasennetz der Lilie.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --schnittblumen
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-schnittblumen
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Wie Rosen und Lilien im laufenden Bild wirken, ist nicht geprüft. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein Rosenbeet über eine ganze Saison bleibt persönlich zu prüfen.

### Zinnien und Schmuckkörbchen als Schnittblumen

**Arten und Ware.** `OK SCHNITTBLUMEN` aus dem [Kern](../../native/TalTests/CutFlowerTests.cs) verlangt Zinnie (*Zinnia elegans*, FL-335) und Schmuckkörbchen (*Cosmos bipinnatus*, FL-332) als Arten mit eigenem Anbauprofil, drei und vier Schnitten, Wochennachfrage am Markt, einem Platz unter „Kräuter und Blüten“ in der Dorfschau, sieben und fünf Tagen Frist und beiden Namen im Hinweis der Floristik. Jede Kultur mit der Nutzung „Blüte“ muss sich binden lassen.

**Vom Beet zum Strauß.** `OK ZINNIEN` legt auf einem neuen Hof zwei Beete an, sät Zinnien und Schmuckkörbchen und pflegt beide mit Gießen und Jäten. Die Beetberatung am Schmuckkörbchen erkennt die Zinnie als andere Pflanze, Schmuckkörbchen und Kosmee als die eigene. Die Zinnien tragen drei Schnitte zu je zwei Stielen mit sieben Tagen Frist, der dritte räumt das Beet. Drei Stiele derselben Güte gehen als Strauß an den Hofstand, mit genau einer Zahlung. Das Schmuckkörbchen bringt beim ersten Schnitt zwei Stiele mit fünf Tagen Frist und bleibt für drei weitere Schnitte stehen. Jeder Schritt wird gespeichert und geladen.

**Bild.** Im [Spiel](../../native/Tal/BloomFormChecks.cs) verlangt `OK BLÜTENFORMEN` für beide Arten in vier Beetvarianten eine eigene Gestalt statt der Wuchsform von Basilikum oder Schnittlauch, keine Blüten an jungen Pflanzen, Knospen ab dem dritten Stand und mehr Blütenecken zur Ernte. Vase auf dem Gartentisch und Bund in der Auslage am Hofstand haben je Art ein eigenes Netz.

**Markthalle.** Das größere Sortiment verlängert das Regal im Fachmarkt. `OK DORFALLTAG` aus den [Proben der Markthalle](../../native/TalTests/HallTests.cs) spielt deshalb mindestens 28 und höchstens 56 Tage, bis jedes Ereignis des Hallenalltags einmal vorkam.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --schnittblumen
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-schnittblumen
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Wie Zinnien und Schmuckkörbchen im laufenden Bild wirken, ist nicht geprüft. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein Sommer mit beiden Blumen bleibt persönlich zu prüfen.

### Wiesenstrauß aus der eigenen Wiese

**Ware und Art.** `OK SCHNITTBLUMEN` aus dem [Kern](../../native/TalTests/CutFlowerTests.cs) verlangt die Wiesenblumen als Ware ohne Beet und Saat: drei Stiele je Schnitt, vier Tage Frist, Wochennachfrage am Markt und ein Platz unter „Kräuter und Blüten“ in der Dorfschau. Der Löwenzahn steht als Art *Taraxacum officinale* (FL-120) im Pflanzenbuch. Neue Höfe und ältere Spielstände bekommen Preis und Lager der neuen Ware, ältere Spielstände erst ab ihrem ersten Tagespreis eine Preisreihe. Das Ressourcenregister führt die eigene Wiese als Herkunft.

**Von der Wiese zum Strauß.** `OK WIESENSTRAUSS` sucht auf einem neuen Hof eine Stelle ohne Löwenzahn mit neun blühenden Feldern. Die Vorschau nennt die Güte, am Hofstand gibt es nichts zu schneiden, ein zweiter Auftrag während des Gangs wird abgewiesen. Jeder Schnitt bringt eine Charge mit drei Stielen und lässt auf den drei geschnittenen Feldern ein Drittel der Blüten stehen, die Nachbarn bleiben unverändert. Nach drei Schnitten ist die Reichweite abgeblüht und der vierte gesperrt. Ein Strauß aus drei Stielen wird am Hofstand mit genau einer Zahlung verkauft, nach sechs Nächten blüht jedes geschnittene Feld wieder stärker. Nach jedem Schritt wird gespeichert und geladen. Derselbe Weg läuft im Kurzlauf `--preisschutz` als neuer Zugang von Ware mit.

**Bedienung und Bild.** Im [Spiel](../../native/Tal/BloomFormChecks.cs) öffnet `OK WIESENSTRAUSS 3D` **Karte → Vegetation → Standort** an einer blühenden Stelle. Dort steht **Wiesenblumen schneiden** statt **Löwenzahn pflücken**. Die Figur schneidet nach dem Klick, die Stiele erscheinen im **Handel**, die **Floristik** bindet den Strauß und verkauft ihn am Hofstand, jeweils nach Laden. `OK BLÜTENFORMEN` verlangt für die Wiesenblumen eine eigene Vase und einen eigenen Bund in der Auslage. Beide zeigen Margerite, Wiesensalbei und Klatschmohn im Wechsel, wie sie auch auf der Wiese blühen.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --schnittblumen
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-schnittblumen
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Wie Wiesenblumen und Strauß im laufenden Bild wirken, ist nicht geprüft. Unter Windows ist dieser Stand weder gebaut noch gestartet. Ein Wiesenjahr mit Schnitt, Nachblühen und Wildbienen bleibt persönlich zu prüfen.

### Gras abtragen und Rasen ansäen

[Spielcode 38ab3be13fab](https://github.com/themakina/Bloom-Prosper/commit/38ab3be13fab928388dc77893ea0f7c66b6cdf40149125c2eae602ab02c4d59a) · [Prüfstand 917d3c12e47e](https://github.com/themakina/Bloom-Prosper/commit/917d3c12e47eb61aefdf8dd35278b41c5a0055155c799fb7ca304e091b1bdae0) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung17-Linux.txt)

**Abtragen.** `OK ANSAAT` aus dem [Kern](../../native/TalTests/SwardTests.cs) trägt auf einem neuen Hof neun Meter Grasnarbe ab. Die Vorschau ändert nichts und zählt doppelt übermalte Meter einmal. Danach sind Halme, Blüten, Gehölze und Moos fort, die Nachbarn unverändert, die Kasse gleich. Mähen findet dort nichts. Nach sechs Nächten mit Regen ist die Erde weiter kahl. Auf einem zweiten neuen Hof malt die Probe mit dem runden Pinsel: Ein Kreis mit 1 m Durchmesser auf einer Meterecke würde genau seine Zehntelmeter abtragen, ein Kreis mit 3 m Durchmesser trägt 7,09 m² in 11 Metern ab, davon 8 als Teilmeter mit Wiese daneben. Löwenzahn bleibt nur auf Teilmetern mit Wiese in der Mitte. Über vier Nächte bleibt die Erde kahl und der Wiesenteil geschlossen. Spielrasen einen halben Meter weiter östlich fällt nur auf die kahle Erde und kostet 1,69 €, die Wiese daneben gilt als geschlossen. Die Mahd kürzt junge Saat im Teilmeter auf Schnitthöhe. Nach 11 Nächten ist alle Saat geschlossen, neben Wiese als Teil der Wiese, ein ganz gesäter Meter als Spielrasen. Ein kleiner Kreis am Rand dieses Rasens lässt den Rest Spielrasen. Teilmeter mit Keimhöhe auf kahler Erde, über einem kahlen Meter oder doppelt weist der Spielstand ab, eine Spur über 1.024 m² wird abgewiesen.

**Ansäen und Nachsäen.** Bei Schnee bleibt die Saat im Laden. Spielrasen über kahle Erde und drei Meter geschlossene Narbe kostet nur die neun kahlen Meter, ein zweiter Strich mit Schattenrasen kostet nichts. Die Saat läuft nach einer Nacht auf, bleibt bis zum Schließen ohne Blüten, schließt nach höchstens vierzehn Nächten und lässt sich dann mähen. Bei gleichem Tritt wird Wiese dünner als geschlossener Spielrasen. Im Halbschatten keimt Schattenrasen schneller als Spielrasen, in der Sonne umgekehrt. An einem dauerhaft dunklen Meter am Haus sät die Ansaat nicht. Ein Spielstand mit unbekannter Mischung wird abgewiesen. Jeder Schritt wird geladen und bytegleich wieder gespeichert. Die Probe läuft auch im Kurzlauf `--preisschutz`.

**Bedienung.** `OK ANSAAT 3D` aus dem [Spiel](../../native/Tal/SwardChecks.cs) öffnet **Mehr → Rasen mähen**, wählt **Abtragen**, malt eine Spur mit dem runden Pinsel und prüft, dass Vorschau, Flächenangabe neben dem Pinsel und Kern dieselben Zehntelmeter nennen, im Lauf 2,72 m² in 5 Metern, davon 4 angeschnitten. Ein Wechsel zu **Mähen** und zurück behält die Spur. Nach **Jetzt abtragen** zeigt die Bodenmaske der Landschaft genau diese Zehntelmeter als Erde, der Rest der angeschnittenen Meter bleibt Wiese, und die Bewuchsmaske markiert die Meter nur als Kontur. Danach **Spielrasen** über dieselbe Spur mit Preis in der Vorschau (0,82 €) und **Jetzt säen**, die junge Saat zeigt weiter Erde. Nach dem Laden sind Teilmeter, Kasse und Bild gleich, der Pinsel steht wieder beim Mähen.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --rasen
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-rasen
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Eine einmalige Sichtprüfung in der Cloud zeigte nach dem Abtragen einer Spur mit 5 m Durchmesser kahle Erde mit rundem Rand ohne Meterquadrate, die Halme enden am Rand, und der Löwenzahn auf der abgetragenen Metermitte ist fort. Wie junge Saat im laufenden Bild wirkt, ist nicht geprüft. Unter Windows ist dieser Stand weder gebaut noch gestartet. Abtragen und Ansäen über einen Frühling bleibt persönlich zu prüfen.

### Talgeschichte mit Kapiteln und Anliegen

**Katalog.** Der [Kern](../../native/TalTests/StoryTests.cs) liest [Talgeschichte.psv](../../native/TalCore/Talgeschichte.psv) mit zwölf Kapiteln und 36 Anliegen und die Wertung Nachbarschaft mit fünf Stufen und 20 Ansehen. Die Hofchronik hat damit 122 Auszeichnungen in 34 Wertungen und höchstens 418 Ansehen. Jedes Anliegen hat einen Weg zu einem Eintrag unter „Möglichkeiten am Hof“, auf einem neuen und einem älteren Hof, ohne den Spielstand zu verändern. Ein Hof, auf dem die Geschichte nicht eingeschaltet ist, bleibt nach Speichern und Laden bytegleich. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --geschichte`.

**Ablauf (BP-094.14).** Kapitel 1 beginnt am Morgen nach dem laufenden Hof und heftet die Talgeschichte als Vorhaben an. Die Probe erfüllt Anliegen über Spielbefehle, überspringt eines ohne Kosten, nimmt es wieder auf und spielt alle zwölf Kapitel in zwölf Jahreszeiten bis zum Abschluss. Dank, Kapitelende und der Brief des nächsten Kapitels stehen in der Hofpost, am Ende ist das Vorhaben gelöst. Bei sieben Tagen je Jahreszeit halbieren sich die Mengen und das Kapitel endet nach einer Woche. Wird die Jahreszeit im offenen Kapitel länger, verlängert sich das Kapitel und die Mengen bleiben. Ein älterer Hof im zweiten Jahr beginnt am nächsten Morgen mit Kapitel 1, frühere Ernten zählen nicht. Zwei mit der Ausbaustrategie gespielte Höfe beginnen in 112 Tagen je acht Kapitel und erfüllen je 18 Anliegen. Wertung und Seiten stimmen nach dem Laden überein.

**Schutz.** 21 veränderte Spielstände lehnt das Laden ab: Bedarf unter dem Katalog oder mit Bruchteilen, erfüllt ohne Beleg, in der Zukunft oder zugleich übersprungen, Ausgangswerte über dem Zähler oder unter null, fremde, vertauschte oder fehlende Anliegen, fehlende Seiten, Kapitel und Jahreszeiten in der Zukunft, zwei Kapitel in einer Jahreszeit, ein Kapitel vor dem Abschluss des vorigen und mehr Kapitel als im Katalog.

**Bedienung.** Im [Spiel](../../native/Tal/StoryChecks.cs) prüft die Probe alle Briefe, Anliegen, Titel und Mengen bis zur längsten Jahreszeit auf ungekürzte Zeilen. Sie öffnet die Talgeschichte aus der Hofchronik, der Hofpost, den Eigenen Vorhaben und der Hofsuche, folgt mit „Zeigen“ den Wegen zu Verkauf, Ernte, Dorfanfragen und Dorfschau ohne Buchung, überspringt ein Anliegen und nimmt es ohne Buchung wieder auf, erfüllt eines im Spiel und schaltet das Anheften um. Nach einer Jahreszeit schließt Kapitel 1, Kapitel 2 beginnt am selben Morgen, und die Meldung zum Kapitelende führt zur abgeschlossenen Seite. Lesen und Blättern ändern den Spielstand nicht. Kurzlauf: `--tal-check --tal-geschichte`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Drei Hofjahre mit allen Kapiteln bleiben persönlich zu spielen.

### Aubergine als Beetkultur

**Namen und Saat.** Der [Kern](../../native/TalTests/AubergineTests.cs) verlangt die Art *Solanum melongena* unter FL-008 mit eigenem Beleg und eigener Beetkultur. Die Suche nach Aubergine, Melanzani und dem lateinischen Namen trifft die Art. Black Beauty und Pinstripe F1 führen im Hofatlas zur Auberginensaat. Eine Saatportion kostet höchstens 16 €. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --aubergine`.

**Wärme, Frost und Fruchtwechsel.** Die Aubergine hat wie die Tomate den Wärmebereich von 8 bis 34 °C, braucht sieben Sonnenstunden, blüht vor der Frucht und hat die Frostgrenze der Tomate. Sie wächst am besten im Sommer. Im Winter zeigt die Wachstumsaussicht draußen Kälte, unter Glas nicht. Nach Tomate, Kartoffel oder Paprika bringt der Fruchtwechsel keinen Vorteil, nach Bohne oder Möhre schon. Auf die Aubergine folgt Salat wieder mit Vorteil.

**Hofküche, Dorfschau und Rast.** Ein Glas eingelegte Auberginen braucht zwei Auberginen, also genau eine Ernte. Das Glas ist mehr wert als Zutaten und Kosten. Frische Auberginen halten 7 Tage, das Glas 60 Tage. Das Gasthaus nimmt frische Auberginen ab, der Markt das Glas. Frucht und Glas stehen in der Dorfschau bei den Früchten und den Gläsern, Karten für Saat, Ware und Rezept entstehen aus dem Katalog. Bei Hunger isst die Figur keine rohe Aubergine.

**Beetrat, Spielstände und Regale.** Am Auberginenbeet gilt eine Frage nach Paprika einer anderen Kultur, Fragen nach Melanzani oder der Reife der Aubergine dem eigenen Beet. Am Paprikabeet gelten Fragen nach Aubergine oder Eierfrucht einer anderen Kultur. Zwei ältere Spielstände aus 0.2.0.15 und 1.0.0.0 laden ohne Saat, Vorrat und Marktpreis der neuen Waren und haben nach dem ersten Tagesabschluss je einen Marktpreis. Saat und Sechserpackung liegen in allen vier Drehungen des Dorfs auf eigenen Plätzen im neuen Hallenteil.

**Dorfeinkauf.** Mit den neuen Artikeln wünscht sich der erste Haushalt im Tal 263 keine Kräuterpackung mehr. Die [Markthallenprobe](../../native/TalTests/HallTests.cs) und die [Hallenprobe im Spiel](../../native/Tal/HallChecks.cs) suchen deshalb ab Tal 263 das erste Tal, dessen erster Dorfeinkauf genau eine Kräuterpackung verlangt. Dort kauft der Haushalt Wiesensalbei statt Melisse, Regalweg, Kasse und Nachschub nach zwei Tagen bleiben gleich geprüft.

Die Aubergine wächst in der Blattform des Basilikums mit eigener Höhe und zwei länglichen Früchten. Unter Windows und im laufenden Bild ist sie nicht angesehen.

### Lauch und Pastinake als Wintergemüse

**Namen, Belege und Saat.** Der [Kern](../../native/TalTests/WinterVegTests.cs) verlangt die Arten *Allium ampeloprasum* unter FL-113 und *Pastinaca sativa* unter FL-144 mit eigener Beetkultur. Neben dem ursprünglichen Auftrag belegt jetzt das Saatgut im Handel beide Namen, ohne diesen Beleg nimmt das Pflanzenbuch kein Anbauprofil an. Die Suche nach Lauch, Porree, Pastinake und den lateinischen Namen trifft die Arten. Blaugrüner Winter führt im Hofatlas zur Lauchsaat, Halblange Weiße zur Pastinakensaat. Eine Saatportion kostet höchstens 8 €. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --wintergemuese`.

**Frost, Saison und Fruchtwechsel.** Beide Kulturen haben wie Grünkohl den Temperaturbereich von −4 bis 23 °C, dessen Frostgrenze und keine Blüte vor der Ernte. Ihre Saison sind Herbst und Winter, als Aussaatzeit empfiehlt das Pflanzenbuch wie beim Grünkohl Frühling und Herbst. Im Winter zeigt die Wachstumsaussicht draußen bei Lauch und Pastinake keine Kälte, bei der Aubergine schon. Lauch bringt nach Zwiebel, Knoblauch oder Schnittlauch keinen Vorteil im Fruchtwechsel, die Pastinake nicht nach Möhre, Sellerie, Petersilie oder Fenchel. Aufeinander, nach Grünkohl oder nach Erbsen folgen sie mit Vorteil.

**Abnehmer, Dorfschau und Rast.** Das Gasthaus nimmt Lauch und Pastinake ab, sonst niemand. Lauch hält 14 Tage, Pastinake 21 Tage, ein Glas gibt es für keine der beiden. In der Dorfschau steht der Lauch beim Blattgemüse, die Pastinake bei den Wurzeln. Karten für Saat und Ware entstehen aus dem Katalog. Bei Hunger isst die Figur keinen rohen Lauch und keine rohe Pastinake.

**Beetrat, Spielstände und Regale.** Am Lauchbeet gelten Fragen nach Porree oder Lauch dem eigenen Beet, Fragen nach Schnittlauch oder Knoblauch einer anderen Kultur. Am Schnittlauchbeet geht der längere Name vor, eine Frage nach Lauch gilt dort einer anderen Kultur. Am Zwiebelbeet bleibt die Lauchzwiebel eine Zwiebel. Am Pastinakenbeet gilt die Reifefrage dem eigenen Beet, eine Frage nach der Karotte einer anderen Kultur. Zwei ältere Spielstände aus 0.2.0.15 und 1.0.0.0 laden ohne Saat, Vorrat und Marktpreis der neuen Waren und haben nach dem ersten Tagesabschluss je einen Marktpreis. Saat und Sechserpackungen liegen in allen vier Drehungen des Dorfs auf eigenen Plätzen im neuen Hallenteil.

**Winterregal.** Mit den neuen Artikeln verlangt im Tal 263 im Winter kein Dorfeinkauf des Tages mehr eine Ware der Jahreszeit. Die [Hallenprobe im Spiel](../../native/Tal/HallChecks.cs) sucht deshalb ab Tal 263 das erste Tal, in dem im Winter mindestens ein Wunsch in die Jahreszeit passt. Winterregal ohne Kräuter, Saisongrund am Regal und der sichtbare Weg des Dorfkunden zur Kasse bleiben gleich geprüft.

Lauch und Pastinake wachsen in den Formen von Schnittlauch und Spinat mit eigenem Schaft und eigener Wurzelschulter. Unter Windows und im laufenden Bild sind sie nicht angesehen.

### Schwarzwurzel und Radicchio für Herbst und Winter

**Namen und Saat.** Der [Kern](../../native/TalTests/ScorzoneraTests.cs) verlangt die Art *Scorzonera hispanica* unter FL-178 und den Radicchio unter FL-282 als Kulturform von *Cichorium intybus*, beide mit eigenem Beleg und eigener Beetkultur. Die Suche nach Schwarzwurzel, Radicchio und dem lateinischen Namen der Schwarzwurzel trifft die Einträge. Einjährige Riesen führt im Hofatlas zur Schwarzwurzelsaat, Di Treviso zur Radicchiosaat. Eine Saatportion kostet höchstens 8 €. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --schwarzwurzel`.

**Frost, Saison und Fruchtwechsel.** Beide Kulturen haben wie Grünkohl den Temperaturbereich von −4 bis 23 °C, dessen Frostgrenze und keine Blüte vor der Ernte. Ihre Saison sind Herbst und Winter. Im Winter zeigt die Wachstumsaussicht draußen bei beiden keine Kälte, bei der Aubergine schon. Als Korbblütler bringen sie nach Salat, Sonnenblume oder einander keinen Vorteil im Fruchtwechsel, nach Pastinake, Lauch, Grünkohl oder Erbse schon.

**Abnehmer, Dorfschau und Rast.** Das Gasthaus nimmt die Schwarzwurzel ab, das Café den Radicchio, sonst niemand. Die Wurzel hält 14 Tage, der Kopf 10 Tage, ein Glas gibt es für keine der beiden. In der Dorfschau steht die Schwarzwurzel bei den Wurzeln, der Radicchio beim Blattgemüse. Karten für Saat und Ware entstehen aus dem Katalog. Bei Hunger isst die Figur keine rohe Schwarzwurzel und keinen Radicchio.

**Beetrat, Spielstände und Regale.** Am Schwarzwurzelbeet gilt die Reifefrage dem eigenen Beet, eine Frage nach der Pastinake einer anderen Kultur. Am Radicchiobeet gelten Fragen nach Salat oder Schwarzwurzel einer anderen Kultur. Zwei ältere Spielstände aus 0.2.0.15 und 1.0.0.0 laden ohne Saat, Vorrat und Marktpreis der neuen Waren und haben nach dem ersten Tagesabschluss je einen Marktpreis. Saat und Sechserpackungen liegen in allen vier Drehungen des Dorfs auf eigenen Plätzen im neuen Hallenteil.

Schwarzwurzel und Radicchio wachsen in der Spinatform mit dunkler Wurzelschulter und rotem Kopf. Unter Windows und im laufenden Bild sind sie nicht angesehen.

### Ego-Ansicht der Hofperson

**Gehen im Kern.** Die [Kernprobe](../../native/TalTests/WorldActionTests.cs) setzt auf dem gespeicherten und wieder geladenen Werkhof einen Schritt in Blickrichtung über `Valley.EgoStep`. Der Schritt ist ein gewöhnlicher Gehauftrag und zählt wie „Hingehen“ keine Revision, dasselbe Ziel ein zweites Mal plant nichts neu. Ein Richtungswechsel während des Gehens behält den begonnenen Fußschritt und ersetzt nur den Rest des Wegs. Ein Ziel außerhalb der Region wird abgelehnt und lässt den Weg unverändert. Der Gehauftrag übersteht Speichern und Laden mitten im Gehen. Läuft echte Arbeit, hier an der Regenstation, lehnt der Schritt mit „Erst den laufenden Auftrag abschließen.“ ab.

**Kamera und Bedienung.** Die [Clientprobe](../../native/Tal/CameraChecks.cs) schaltet mit **Y** und über **Kamera → Ego-Ansicht** in die Ego-Ansicht. Das Auge sitzt im Kopf der Hofperson und blickt in die bisherige Himmelsrichtung. Blick drehen und neigen ändert keinen Spielstand, gezoomt wird nur in der Hofansicht. Gehen in Blickrichtung läuft über den Gehbefehl, das Auge folgt, nach dem Loslassen endet der begonnene Schritt. Auf einem Weg aus dem Menü folgt der Blick der Laufrichtung, laufende Arbeit bleibt bei Ego-Schritten erhalten. **Y** kehrt zur Hofansicht über dem neuen Standort zurück, feste Ansichten, Sprünge und **F** beenden die Ego-Ansicht ebenfalls.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --handgriffe
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-ego
```

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Wie der Hof aus den Augen der Hofperson im laufenden Bild wirkt, ist nicht geprüft. Unter Windows ist dieser Stand weder gebaut noch gestartet. Mausblick, echte Maus, Touchpad und Gamepad sowie ein ganzer Hoftag aus der Ego-Ansicht bleiben offen, siehe [Roadmap](../../ROADMAP.md#wie-spielt-sich-der-hof-aus-der-ego-ansicht).

## Freigabelauf für 1.6.0.0

[Spielcode 5f209d7c4417](https://github.com/themakina/Bloom-Prosper/commit/5f209d7c4417b939d076a8110c1f0787097698f76157f2a031bf46f6ef8535df) · [Prüfstand 00c184c3374a](https://github.com/themakina/Bloom-Prosper/commit/00c184c3374a51289ddf8a90cb21f76fb620b279cf03950978ea395d4575ac7a) · [Vollständiger Prüflauf unter Linux](Tests31/Freigabe-1.6-Linux.txt) · [Windows-Paket](#veröffentlichte-windows-version)

```bash
bash native/Tools/einzelnachweis.sh . Freigabe-1.6-Linux.txt 'Bloom & Prosper 1.6.0.0 · Freigabelauf auf dem Stand nach der Sammellandung mit Versionsnummer 1.6.0.0. Windows-Paket getrennt per GitHub Action, Start mit Grafikkarte und persönliche Abnahme offen.'
```

Der Spielcode ist der Stand nach der [Sammellandung](#sammellandung-mit-kohlpause-gästen-im-tal-baugebühr-spielersicht-kompostecke-und-korrekturen-aus-der-codeprüfung) mit der Versionsnummer 1.6.0.0 im Godot-Projekt, in den Exportangaben, im Buildskript, in der Paketprüfung und in der Spielanleitung des Pakets. Die Spielanleitung nennt dazu 35 Beetkulturen und sechs Obstarten im Pflanzenbuch und keinen Entwicklungsstand mehr. Spielregeln und Proben sind unverändert. Der Lauf umfasst den Spielkern, den Godot-Client ohne Bildausgabe, die Pflichtmeldungen des Pakettests und alle Hilfeziele. Er enthält 1202 Erfolgsmeldungen.

Das Windows-Paket entstand aus demselben Spielcode auf einem Windows-Rechner von GitHub ([Nachweis](#veröffentlichte-windows-version)). Alle Neuerungen seit 1.5.0.0 sind damit nur automatisch geprüft: unter Linux vollständig, unter Windows mit Export, Archivprüfung und Spielstart samt Referenzprüfung ohne Grafikkarte. Ein Start mit Grafikkarte, eine Hörprobe und die persönliche Spielabnahme stehen aus.

**Bekannte Grenze.** Spielstände bis 1.3.0.0, die gespeichert wurden, während deine Figur kochte oder Kompost mischte und gleichzeitig eine Hilfskraft die Gießkanne hielt, lehnt 1.6.0.0 wie seit 1.4.0.0 ab. Auf main lädt das Spiel sie wieder und nimmt den Gang deiner Figur zurück ([Spielstände aus 1.3.0.0](#dauerlauf-über-mehrere-spieljahre-und-spielstände-aus-1300)).

## Sammellandung mit Kohlpause, Gästen im Tal, Baugebühr, Spielersicht, Kompostecke und Korrekturen aus der Codeprüfung

[Spielcode 6ef350e774e3](https://github.com/themakina/Bloom-Prosper/commit/6ef350e774e353a1f43c7b6b7e9819870e6592d9777d513bb980592d34e7f38b) · [Prüfstand 87848ee63fad](https://github.com/themakina/Bloom-Prosper/commit/87848ee63fad4455170d0fa6c6b68ead9d120f23abb456f3ba5e5f92c393eb0a) · [Vollständiger Prüflauf unter Linux](Tests31/Sammlung1-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sammlung1-Linux.txt 'Sammellandung mit Kohlpause, Gästen im Tal, Baugebühr, Jahreszeitenwechsel, Titelbild, lesbaren Texten, Lernweg, Wurmkiste, Sieb, Kostenstelle nach dem Entfernen, Speichern nach Kürbis-Beetvergleich und korrigiertem Blühplan sowie Blühplan unter Glas unter Linux. Windows und persönliche Abnahme offen.'
```

Ein gemeinsamer Lauf prüft sechs Pakete, die zusammen mit [PR 202](https://github.com/themakina/Bloom-Prosper/pull/202) nach `main` kommen. Jedes Paket hat darunter einen eigenen Abschnitt mit seinen Proben: [Kohlpause](#kohlpause-nach-kreuzblütlern) · [Gäste im Tal](#gäste-im-tal-und-gästetag) · [Baugebühr](#baugebühr-für-weitere-gewächshäuser-und-schuppen) · [Spielersicht](#jahreszeitenwechsel-startbild-titelbild-lesbare-texte-und-sprechblase) · [Kompostecke](#wurmkiste-und-sieb-über-der-schubkarre) · [Codeprüfung](#korrekturen-aus-der-codeprüfung).

### Kohlpause nach Kreuzblütlern

**Romanesco, dann Brokkoli.** Der [Kern](../../native/TalTests/RotationTests.cs) spielt auf Hof 263 mit sieben Tagen je Jahreszeit nur über die gewöhnlichen Befehle für Hacken, Säen, Gießen, Jäten und Ernten. Romanesco, Brokkoli, Grünkohl und Kohlrabi zählen als Kohl, Ölrettich als Wirt, Radieschen und Rainfarn-Phacelia nicht. Solange Romanesco steht, nennt der Hinweis für Brokkoli „Kohlpause ein Jahr ab Räumung“. Nach der Ernte merkt sich das Beet den Tag. Der Hinweis lautet dann „Kohlpause noch 28 Tage · Beet … ohne Pause“, das Vergleichsbeet und das genannte Ausweichbeet bleiben ohne Warnung. Kopfsalat nennt „Kohlpause läuft weiter“ und den Familienwechsel. Brokkoli wird auf beiden Beeten am selben Tag gesät. Nur das belastete Beet hält die offenen Tage fest und verliert genau eine Gütestufe, B statt A. Die Ursachen-Seite nennt dort „Kohlpause“ mit −1 Güte und den fehlenden Tagen, ihre Summe bleibt die Güte des Kerns. Nach der letzten Brokkoliernte beginnt die nächste Pause.

**Zwischenfrüchte.** Nach Kohlrabi auf zwei Beeten nennt der Hinweis beim Ölrettich „Kreuzblütler: Kohlpause beginnt nach Räumung neu“, bei der Phacelia „Kohlpause läuft weiter, noch 28 Tage“. Beide werden am selben Tag gesät und geräumt. Nach dem Ölrettich beginnt die Pause am Räumungstag neu, nach der Phacelia endet sie zum alten Termin. Der Unterschied ist genau die Standzeit der Zwischenfrucht. Ein Ölrettich, der nach einem Tag entfernt wird, beginnt die Pause wie eine Ernte. Radieschen hinterlassen keine Pause. Am letzten Pausentag nennt der Hinweis „noch 1 Tag“, einen Tag später keinen mehr, und Grünkohl wächst ohne Abzug.

**Spielstand.** Fünfmal Speichern und Laden mit Bytevergleich. Fünf falsche Stände verhindern das Speichern: ein Räumungstag in der Zukunft, ein negativer Räumungstag, eine Pause über 112 Tage, eine Pause auf einem freien Beet und eine Pause an einer Phacelia. Ein Hof ohne Kohlpause lädt ohne die neuen Felder.

**Im Spiel.** Die [Clientprobe](../../native/Tal/RotationChecks.cs) erntet Romanesco und öffnet das Beet mit Brokkoli als gewählter Saat. Das Beetfenster zeigt „Kohlpause noch 28 Tage · Beet … ohne Pause“ in der kleinsten Schrift ungekürzt, das Ausweichbeet zeigt keinen Hinweis. Die Hinweise für Ölrettich und Phacelia passen ebenfalls. Das Ansehen ändert den Spielstand nicht. Nach der Aussaat nennt **Hofbuch → Übersicht → Ursachen** beim Beet „Kohlpause“ mit −1 Güte, die Empfehlung passt in ihre Zeile. Nach dem Laden bleiben beide Felder erhalten, die Regeln für Bedienelemente melden nichts Neues.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --kohlpause
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-kohlpause
```

Die Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Die neuen Wuchsformen von Romanesco, Ölrettich und Phacelia hat niemand im laufenden Bild angesehen. Windows, große Schrift und eine persönlich gespielte Woche mit Romanesco, Brokkoli, Zwischenfrucht und Ausweichbeet bleiben offen.

### Gäste im Tal und Gästetag

**Lohn mit Gästen.** Die [Kernprobe](../../native/TalTests/GuestTests.cs) rechnet für die vier Haushalte an allen Wochentagen ohne Gäste genau den bisherigen Lohn nach. Mit 15 % Gästen verdienen sie von auswärts 36,51 €, 45,43 €, 31,97 € und 39,39 € statt 31,75 €, 39,50 €, 27,80 € und 34,25 €. Ruhetage bleiben ohne Lohn von auswärts, der Etat von 200 € kürzt den Gästeanteil wie den übrigen Lohn. Ein Lohnzettel ohne Gäste wird ohne die neuen Felder gespeichert, ein älterer Lohnzettel lädt mit 0 % Gästen.

**Rang am gespielten Hof.** Auf Hof 263 kauft die Probe drei Flurstücke und baut vier Arten von Anlagen. Mit 8 Ansehen erreicht der Hof Bekannter Garten, die Meldung „Mehr Gäste im Tal: +15 % Lohn von auswärts.“ erscheint genau einmal. Nach Dorfrunden mit direkt eingelagerter Ware, nach der das Dorf fragt, nennt das Haushaltsbuch den Beitrag der Gäste zum Lohn von morgen, und die Nacht zahlt genau diesen Lohn aus.

**Gästetag.** `SetGuestDay` lehnt 99 und 151 %, einen leeren Anlass und einen Anlass mit „·“ ab, ohne den Spielstand zu ändern. 130 % mit anschließender Rücknahme über 100 % lassen den Spielstand bytegleich. Ein Gästetag „Markttag“ mit 150 % übersteht das Laden, erscheint mit Anlass im Haushaltsbuch, gilt für genau eine Nacht und ist danach verbraucht.

**Spielstand.** Beim Speichern weist die Probe sieben veränderte Spielstände ab: Gästeanteil über dem belegten Rang an einem Ruhetag und an einem Lohntag, ein Lohnzettel mit Gästelohn ohne Gästeanteil, ein Gästetag ohne passenden Lohn sowie ein Gästetag zu einem anderen Tag, über 150 % und ohne Anlass. Die Prüfung der Hofchronik weist weiter 40 veränderte Spielstände ab.

**Texte im Spiel.** Die [Clientprobe](../../native/Tal/ShowChecks.cs) misst den Satz zu den Gästen in der Hofchronik und die Meldung zum neuen Rang für alle sieben Ränge sowie die längste Erklärung im Haushaltsbuch mit Gästetag in Schrift und Breite des Fensters. Kein Text wird gekürzt.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --gaeste
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-schau
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --balance-ausbau 12 168
```

Die Messung der Balance steht unter [Wie viel mehr kann das Dorf mit Gästen kaufen?](../../GAME_BALANCE.md#wie-viel-mehr-kann-das-dorf-mit-gästen-kaufen). Windows, eine Bedienung des Gästetags und die persönliche Abnahme bleiben offen.

### Baugebühr für weitere Gewächshäuser und Schuppen

**Rechenweg.** Die [Kernprobe](../../native/TalTests/BuildFeeTests.cs) rechnet die Gebühr ohne Hof nach: 0 €, 69 € und 207 € bei keinem, einem und drei vorhandenen Gewächshäusern, 42,50 € und 85 € bei einem und zwei Schuppen. Alle übrigen baubaren Anlagen bleiben auch bei fünf vorhandenen ohne Gebühr.

**Direktbau und Eigenbau.** Auf Hof 263 kostet das erste Gewächshaus 138 €, das zweite 207 €. Beide Beträge stehen einmal im Hofausbau und als Anschaffungswert im Anlagenbuch. Versetzen kostet nichts. Für das dritte Haus im Eigenbau werden beim Abstecken 138 € fällig. Der Bauvergleich der Baustelle nennt dieselbe Gebühr, 276 € für den Auftrag und als Vorteil weiter Grundpreis minus Material. Weil die Baustelle mitzählt, kostet das vierte Haus 345 €, auch nach dem Laden.

**Keine Erstattung.** Der Abbau der noch leeren Baustelle zahlt nichts zurück, danach kostet das nächste Haus wieder 276 €. Mit 137,99 € in der Kasse lehnt der Kern das Abstecken mit „Für die Baugebühr fehlen 0,01 €.“ ab und bucht nichts. Das Rückkaufangebot für das zweite Haus folgt dem Grundpreis und bleibt unter 207 €.

**Schuppen und andere Bauten.** Der erste Schuppen kostet 85 €, der zweite mit zwei Modulen 212,50 €, denn die Gebühr gilt je Gebäude. Ein drittes Modul kostet 85 € ohne Gebühr, zwei Hofstände kosten je 68 €. Nach dem zweiten Laden kostet das nächste Gewächshaus 276 € und der nächste Schuppen 170 €.

**Preisschutz.** Die [Probe gegen Preismanipulation](../../native/TalTests/PriceGuard.cs) baut je ein zweites Gewächshaus und einen zweiten Schuppen im Eigenbau, prüft die beim Abstecken gebuchte Gebühr und verkauft die Bauteile zurück. Im Kurzlauf `--preisschutz` stehen beide als „glass als zweites Haus“ und „shed als zweites Haus“ mit Gebühr, Material, Rückkauf und negativem Saldo.

**Im Spiel.** Die [Clientprobe](../../native/Tal/BuildFeeChecks.cs) öffnet **Bauen → Gewächshaus**, setzt das erste Haus für 138 € und wählt für das zweite einen freien Platz. Über den Schaltflächen steht „Baugebühr 69,00 € · 50 % des Grundpreises für jedes vorhandene Gewächshaus.“, der Bauvergleich rechnet Material und Baugebühr zusammen und nennt 207 € für den Auftrag. Mit 68,99 € sind Eigenbau („Für die Baugebühr fehlen 0,01 €.“) und Auftrag gesperrt. Der Eigenbau steckt den Platz für 69 € ab, das dritte Haus kostet als Auftrag 276 € und steht mit diesem Wert im Anlagenbuch. Nach dem Laden nennt der Kern für das nächste Haus 345 €. Auch vierstellige Gebühren passen ohne Kürzung in Bauplan und Bauvergleich. Die Kühlprobe im vollen Lauf rechnet die zweite Kühlzelle mit der Gebühr für den zweiten Schuppen.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --baugebuehr
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --preisschutz
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-baugebuehr
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --balance-ausbau 12 168
```

Die Messung der Balance steht unter [Was kostet das zehnte Gewächshaus?](../../GAME_BALANCE.md#was-kostet-das-zehnte-gewächshaus). Windows und die persönliche Abnahme bleiben offen.

### Jahreszeitenwechsel, Startbild, Titelbild, lesbare Texte und Sprechblase

**Hofpost und Talbote.** Der [Kern](../../native/TalTests/SeasonTests.cs) spielt Hof 263 vom ersten Frühlingstag bis zum zweiten Tag des zweiten Jahres und beobachtet jeden Morgen wie die Oberfläche. Nur am ersten Tag jeder Jahreszeit entsteht genau eine ungelesene Meldung „Sommer im Tal“, „Herbst im Tal“, „Winter im Tal“ und „Frühling im Tal“. Sie nennt die Saisonware mit „12 % mehr“ aus dem Schritt „Jahreszeit“ der Preisaufschlüsselung, im Herbst steht das zwei Tage vorher gesäte Radieschen vorn. Dazu kommen die Abteilungen, die der Fachmarkt wieder führt oder bis zum Herbst und bis zum Frühling zurücknimmt. Kasse und Ausgaben bleiben an jedem Morgen gleich. Der Talbote hat höchstens vier Zeilen, die Wetterlage steht vor der Jahreszeit, das Wetter zuletzt. Am zweiten Tag gilt die Karte nicht mehr, nach Speichern und Laden kommt keine zweite Meldung, am Neujahrsmorgen ist die Jahresseite neuer als der Frühling. Gegenproben: Sommer 1 und 2 ohne Beobachtung dazwischen ergeben eine Meldung, abgeschaltete Kategorie Handel ergibt keine Hofpost, aber die Zeile im Talboten, ohne Marktsimulation steht keine Zahl im Text.

**Karte und Startbild.** Die [Clientprobe](../../native/Tal/SeasonChecks.cs) spielt Hof 263 mit Jahreszeiten von sieben Tagen. Am ersten Sommermorgen zeigt die Hofansicht die Karte mit **Ansehen** und **Später**, der Hinweis an **Ansehen** beginnt mit der Saisonware. **Ansehen** öffnet den Talboten mit derselben Zeile und markiert die Meldung als gelesen. Nach dem Laden erscheint keine zweite Karte. Die Texte von Sommer, Herbst, Winter und Frühling brauchen höchstens vier Zeilen der Karte. Die Regelprüfung der Bedienelemente findet keine neuen Befunde. Das Startbild prüft sie über die Projekteinstellung: PNG mit 640 × 360 Pixeln, Originalgröße, Grund `Botanical.Pine`.

**Titelbild mit Hauptmenü.** Die [Titelprobe](../../native/Tal/TitleChecks.cs) legt das Titelbild über einen begonnenen Hof. Panel `title` hält die Zeit an, ein Bild Simulation ändert weder Tag noch Spielminute. Die Spalte hat genau eine Haupthandlung **Weiterspielen**, die übrigen Zeilen sind Navigation, Hof, Jahreszeit, Tag und Kasse stehen darüber, Kontexthilfe, Karte und Markthalle fehlen. Enter und Esc geben den Hof frei. F6, Tab und Enter folgen dem Tastaturfokus zu den Spielständen. **Spielstände und neuer Hof** und **Einstellungen** öffnen ihre Fenster, **Spielhilfe** legt die Hilfe über das Titelbild und Esc kehrt zurück, **Spiel beenden** steht bereit. Ein offenes Fenster und die Nachtruhe bleiben beim Aufruf erhalten. Ein neuer Hof heißt „Spiel beginnen“ und „Neuer Hof in …“, die Begrüßung erscheint erst nach Enter. Bei 1280 × 720, 1920 × 1080 und 2560 × 1080, jeweils mit Standardschrift, großer Schrift mit Kontrast und kleiner Schrift, liegen alle Bedienelemente im Bild, überdecken sich nicht und erfüllen die Regeln der Bedienelemente. Seit dem [Hauptmenü mit Seiten](#hauptmenü-mit-seiten-und-tastenübersicht) öffnen die Zeilen Seiten neben der Spalte.

**Lesbare Texte.** Die [Lesbarkeitsprobe](../../native/Tal/LegibilityChecks.cs) teilt typische Angaben aus Talbote, Kasse und Fachmarkt in Wörter. „21 °C,“, „12,50 €“, „+12 %“ und „(1.200 m²)“ bleiben je ein Wort, ein Zählwort wie „Beete,“ und ein Eurozeichen ohne Zahl bleiben eigene Wörter, doppelte Abstände um „·“ bleiben erhalten. Mit der Spielschrift brechen vier Sätze bei einer Breite um, in die die Zahl gerade noch passt, ihre Einheit aber nicht: Temperatur, Betrag, Anteil und Liter beginnen mit ihrer Zahl die nächste Zeile. Die zweizeilige Kurzangabe „Kosten heute 12,50 € je Beet und Tag“ trennt vor dem Betrag. Im Schaugarten nennen **Gelände**, **Hofverwaltung**, **Hofbuch** und **Bedienung** unter **Mehr** sowie **Figur verfolgen** und **Kameramenü** in der Kartenansicht beim ruhenden Zeiger ihren eigenen Satz. Kein Eintrag der Navigation, unter **Mehr**, in den Kartenebenen und in der Kartenansicht zeigt den allgemeinen Satz zur Auswahl eines Beets. Der Hinweis am Kompass lautet etwa „Blickrichtung 032° nach Nordosten, Neigung 33° nach unten“, nennt bei 0°, 90°, 180°, 270° und 359° die richtige Himmelsrichtung und folgt einer Drehung der Kamera um einen Viertelkreis. Ein einzelnes Beet als Gruppe meldet „1 Beet als Gruppe gespeichert.“. Die Regelprüfung der Bedienelemente findet keine neuen Befunde.

**Sprechblase im Lernweg.** Die [Einstiegsprobe](../../native/Tal/StartChecks.cs) folgt dem geführten ersten Verkauf und misst an jeder markierten Schaltfläche die Sprechblase. Sie verdeckt weder eine andere Schaltfläche noch eine Beschriftung und nie ein Schließen-Kreuz. Bei **Ausruhen** mit offenem Seitenfenster bleiben dessen Knöpfe **Halten**, Einklappen und Schließen frei, bei **Zum Markt bringen** im Handel bleibt die Überschrift „Hofstand“ lesbar.

**Erstes Beet aus der Nähe.** Im Lernweg fährt die Kamera nach **Beete anlegen** an die geplante Fläche heran, auf höchstens 7 m und mit mindestens 46° Neigung, die Blickrichtung bleibt. Die Probe misst die Breite eines Beets von einem Meter im Bild vor und nach der Fahrt, verlangt mindestens die doppelte Breite und gut ein Sechstel der Bildhöhe. Ohne Lernweg bleibt die Kamera beim ersten Beet stehen.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --jahreszeit
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-jahreszeit
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-titel
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-lesbar
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-einstieg
```

Karte, Talbote, Titelbild und die Sprechblase im ersten Verkauf wurden lokal in der OpenGL-Softwaredarstellung bei 1600 × 900 angesehen, das Titelbild zusätzlich bei 2560 × 1080 und mit großer Schrift. Windows, Startbild und Titelbild auf einem echten Bildschirm und die persönliche Abnahme bleiben offen.

### Wurmkiste und Sieb über der Schubkarre

**Sieb über der Schubkarre.** Im [Kern](../../native/TalTests/CompostKitTests.cs) zuerst das Registerbeispiel rechnen: Bei 3 kg freier Zuladung, 4 kg Feinanteil und 1 kg Holz liegen danach 3 kg in der Karre, 1 kg Siebrest und 1 kg Holz außerhalb, zusammen genau 2 kg. Ein Hof ohne Sieb siebt wie bisher eine Portion, sein Spielstand enthält keines der neuen Felder. Ohne Schubkarre bleibt der Siebgang gesperrt. Danach so lange reife Ansätze über der Karre sieben, bis sie mit 65 kg voll ist. Jeder Siebgang muss Karre, Siebrest und Holz genau nach der Rechnung ändern, nach 18 Gängen liegen 4 kg nachweisbar außerhalb. Eine volle Karre sperrt den nächsten Siebgang und den Rückbau des Komposters. Das Holz geht in die nächste Mischung, deren erste Nacht einen Reifepunkt mehr bringt. „Karre leeren“ bucht ganze Gaben, ein kleinerer Rest bleibt in der Karre. Fünf veränderte Spielstände lehnt das Laden ab: weniger Kompost in der Karre, Holz ohne Siebgang, ein zu großer Siebrest, Mengen ohne Sieb und eine zusätzliche Gabe.

**Wurmkiste.** Im Kern bleibt die Wurmzahl bei 1000. Unter täglicher Überfütterung wächst der Rückstand jeden Tag, bis die Kiste sehr feucht ist. Jede Kontrolle vor dem Nachfüllen speichert Tag, Rest, Feuchte und Herkunft des Futters. Eine Lage Karton senkt die Feuchte um 15 Punkte. In der Futterpause bei guter Feuchte sinkt der Rückstand jede Nacht, der Humus wächst, und 40 % des Gefressenen werden Wurmhumus. Der Rückbau des Komposters wartet auf die Humusernte, sie bucht ganze Gaben in den Kompostvorrat. Sechs veränderte Spielstände lehnt das Laden ab: mehr gefressen als gefüttert, eine andere Wurmzahl, eine Fütterung ohne Rest aus der Sammelbox, eine Ernte ohne Humus, eine Feuchte über 98 % und eine Kontrolle ohne gültige Herkunft.

**Im Spiel.** Die [Spielprobe](../../native/Tal/CompostKitChecks.cs) öffnet am Haus „Komposter am Haus“. Ohne Komposter verweisen die Seiten „Sieb und Karre“ und „Wurmkiste“ auf den Komposter, das Ansehen ändert den Spielstand nicht. Fehlt ein Cent, bleiben Sieb und Wurmkiste gesperrt, mit Geld bucht jeder Kauf einmal unter Ausrüstung. Ohne Schubkarre führt „Karre im Handel“ in den Handel. Ein Siebgang füllt 4 kg in die Karre und legt 1 kg Holz für die nächste Rotte bereit, „Karre leeren“ bringt eine Gabe in den Vorrat. Nach Speichern und Laden geht das Holz in die nächste Mischung. Die Kontrolle vor dem Nachfüllen wird gespeichert, „Karton einschichten“ wird erst bei nasser Kiste frei und „Humus ernten“ erst ab einem Kilogramm Humus. Sieb und Wurmkiste stehen nach dem Laden am Hausmodell. Die Hofsuche führt mit „Wurmkiste“ und „Durchwurfsieb“ auf die passende Seite. Die Bedienregeln prüfen jede Seite ohne Überlagerung und Kürzung. Kurzlauf: `--tal-check --tal-kompostecke`, für die Formatprobe zusätzlich `--tal-format=1280x720` und `--tal-format=3840x2160`. Im Kern: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --kompostecke`.

Die Proben prüfen Mengen, Buchungen, Spielstand und Bedienwege unter Linux. Eine Woche mit Sieb, Karre und Wurmkiste unter Windows und die persönliche Spielabnahme bleiben offen.

### Korrekturen aus der Codeprüfung

**Roden und Neusaat am selben Tag.** Die [Kernprobe](../../native/TalTests/EnterpriseTests.cs) sät auf Hof 263 Radieschen und entfernt die Kultur mit **Kultur entfernen**. Die Saat steht danach sofort als Verlust der Radieschen im Buch, die Kostenstelle des Beets ist leer. Nach Speichern und Laden sät sie am selben Tag erneut Radieschen. Die neue Kostenstelle trägt nur ihre eigene Saat, vor der Korrektur stand dort die doppelte Saat. Bilanz, Kassenbrücke und Erlöse bleiben stimmig.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --enterprise
```

**Speichern nach Beetvergleich und Blühplan.** Die [Kernproben](../../native/TalTests/PollinationTests.cs) der Bestäubung beobachten einen Beetvergleich mit einem Kürbisbeet aus eigener Kürbissaat und einen Elternbestand, der erst nach dem angekündigten Blühtag in die Erde kommt und nach dem Aufgang korrigiert wird. In 1.5.0.0 scheiterte danach das Speichern, jetzt lassen sich beide Höfe speichern und gleich wieder laden. Ein Elternbestand im Gewächshaus bekommt einen Aussaattag mit dem Wachstumstag Vorsprung unter Glas und blüht pünktlich gesät mit der Mutter. Die übrigen Befunde der Codeprüfung vom 20.12. stehen in den [offenen Risiken](../../TECHNICAL_DEBT.md).

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --bestaeubung
```

## Belegte Arbeit im Gewächshaus

[Spielcode 43ad2fadbf65](https://github.com/themakina/Bloom-Prosper/commit/43ad2fadbf656b9f6f09a3cb90ed9082aae01e156c1adbf42bbed3bdc11054f2) · [Prüfstand 638d8bfdb7f0](https://github.com/themakina/Bloom-Prosper/commit/638d8bfdb7f08743f760d7dd6f8b22b60cb9f5cc661c644774fa600276401d33) · [Linux-Protokoll](Tests31/Glasbelegung-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Glasbelegung-Linux.txt 'Gewächshaus mit belegter Anbaufläche, Abbruch, Übergabe und Laden. Linux ohne Bildausgabe.' --preiswege --preisschutz --logik-personal
```

**BP-115.03, BP-025.02, BP-045.06 und BP-045.07.** [Die Gegenprobe](../../native/TalTests/GlassTests.cs) bucht eine Schicht, sät Radieschen und teilt Tomke zum Düngen ein. Nach dem Laden zeigen die Einträge für Dachfenster, Fensteröffner, Schattiergewebe und Schattierung die Sperre. Auch der direkte Auftrag wird abgelehnt. Eine Übergabe ohne eigenen Auftrag lässt den gespeicherten Zustand unverändert. Nach dem Stoppen der Pflege lässt sich der Handgriff vormerken. Jetzt muss die Zuteilung an Tomke scheitern. Die Probe bricht jeden Handgriff wieder ab, führt zum Schluss beide Arbeiten nacheinander aus und prüft nach dem Laden eine Portion Kompost, einmal 24,00 € für das Gewebe und die halb ausgezogene Schattierung.

**Fehler nachstellen.** Beim Personallauf mit Startwert 263 belegte der Auftrag zum halben Ausziehen der Schattierung am 36. Tag von Hof 16101 um 09:13 Uhr dieselbe Fläche wie eine Gartenkraft. Nach der Übergabe konnte der Hof nicht gespeichert werden. Mit dem Spielcode [8e097034](https://github.com/themakina/Bloom-Prosper/commit/8e09703460748d4f5ef9828c2dd70a408257155dae5396f62d112ab7f9a97757) und der neuen Gegenprobe tritt die Doppelbelegung bereits beim Dachfenster auf. Die gemeinsame [Auftragsprüfung](../../native/TalCore/GlassVents.cs) fragt nun dieselbe Belegung wie die übrigen Pflegearbeiten ab. Die Prüfung beim Laden bleibt unverändert.

**Zusätzliche Bildratenvergleiche · BP-024.06 und BP-115.02.** Der gesonderte Lauf mit Startwert 7941 prüft zehn weitere Höfe, 25.000 Schritte und 1.010 Speicherstände. Er meldet einen P3-Befund im vierten Bildratenvergleich. Dieser Vergleich beginnt nach 400 Voraktionen auf einer eigenen Welt. Er verwendet denselben Ausgangsstand für 600 Sekunden am Stück und für Schritte von einer Sekunde, einer Fünfzehntel- und einer Sechzigstelsekunde.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --logik-personal 10 2500 7941
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --logik-bildrate 8039 600
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --logik-bildrate 263 600
```

Auf Welt 8039 steht im Gießvermerk von Beet 240 bei 15 Bildern pro Sekunde 08:24 statt 08:25 Uhr. Das tritt auch beim Vergleich mit dem Hauptzweig `50af2c17` und dem Stand `8e097034` auf. Die zusätzliche Einzelprobe mit Welt 263 zeigt beim Durst 79,15556 statt 79,15333. Im hier geprüften Spielcode bleiben Kasse, Bestände, Lohnzuordnung und Ehrungsbelege in beiden Einzelproben gleich. Offen bleibt der Vergleich der Pflegezeit an der Minutengrenze mit der sichtbaren Nässe und dem Pflanzenrat. Diese Zusatzläufe gehören nicht zum oben verlinkten Standardprotokoll.

Der Lauf prüft Godot unter Linux ohne Bildausgabe. Ein persönlicher Spieltest auf der Zielhardware bleibt offen.

## Fallobst, Küchenvorräte und Einzelwahl

[Spielcode 3ca0165fc675](https://github.com/themakina/Bloom-Prosper/commit/3ca0165fc675ffc29eaf573eee75f61d213107eb9a17bd18ba9a6dedec5797ed) · [Prüfstand 8e4f3badee4b](https://github.com/themakina/Bloom-Prosper/commit/8e4f3badee4b0eb00bb03531782cdb5e05168d2aacfd3a382c4d041af2e61edc) · [Linux-Protokoll](Tests31/Hofgriffe-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Hofgriffe-Linux.txt 'Gemeinsame Linux-Probe mit Fensteröffner, Gießreserve, Abholung, Saatgut, Fallobst, Küchenverlusten, Einzelwahl und lokalem Pflanzenrat. Ohne Bildausgabe.' --preiswege --preisschutz --mind --regen --tal-regen
```

**Fallobst.** Den Baum mit fünf Früchten am Boden abbauen wollen, die Ablehnung prüfen und das Fallobst auflesen. Nach Abbau und Laden bleiben in der Kiste fünf Früchte. Beim Sichten landen sie genau einmal im Lager. Die [Ernteprobe](../../native/TalTests/WindfallTests.cs) erfasst auch die erste Sichtung ohne frühere Pflückrunde. Das Gartenbuch zählt pro Sichtung einen Erntegang je gesunder Obstart, selbst wenn zwei Bäume dieselbe Art liefern.

**Küche.** Die [Abfüllprobe](../../native/TalTests/FillingTests.cs) und die [Vorschau](../../native/Tal/FillingChecks.cs) unterscheiden beim Granatapfelgelee 204 und 216 ml im Topf. Zu den 4 ml, die beim Abfüllen verschüttet werden, kommen 5 oder 17 ml, die in keinen Topf mehr passen. Der Vorrat wächst entsprechend um 12 oder 0 ml. Die [Abbauprobe](../../native/Tal/QualityChecks.cs) wechselt zwischen 251 und 286 ml, prüft das Behalten und verlangt eine neue Entscheidung. Nur der Bauteilverkauf bringt 49,60 € ein.

**Tassen.** Die [Weltklicks](../../native/Tal/ChairChecks.cs) unterscheiden gedrehte Henkel, Untertassen, Holz und Mast. Abbruch und Laden lösen keine Buchung aus.

**Züchtung.** Die [Zuchtfolge](../../native/TalTests/BreedingTests.cs) baut in Welt 61 vier Runden Buschbohnen an. Der letzte Schritt hebt das Ansehen von 16 auf 25. Bei der ersten Erbsenauslese nach dem Laden kommt ein vierter Kandidat hinzu. Die Widerstandskraft der ausgewählten Linie steigt im Vergleich zum neuen Hof von vier auf fünf. Die Schwelle bei 110 ist in dieser Folge offen.

**Pflanzenrat.** Die [Dienstprobe](../../native/Tal/GardenChecks.cs) gibt die Antworten vor und unterscheidet Fehlwahl und Dienstfehler. Nach dem Ausfall bleiben die manuelle Beetpflege und eine spätere Freigabe möglich. Die Einrichtungsprobe prüft den Ordner und die Startargumente aller drei Profile ohne Download. Die Installation im entpackten Windows-Paket bleibt separat zu prüfen.

**Wasserreserve.** Im [Kern](../../native/TalTests/MorningTests.cs) bleiben nach Abbruch, Laden und erneuter Auswahl von 72 Litern genau 68 Liter Rücklage. Die Figur läuft den verbleibenden Schritt einmal. Die [Bedienprobe](../../native/Tal/MorningChecks.cs) zeigt vor einer weiteren Vergabe den Arbeitsplan oder verlangt die Freigabe für fünf Ziele mit 19 Litern.

**Abholung und Verderb.** Die [Nachtvorschau](../../native/Tal/FarmReviewWindow.cs) trennt fällige Abholungen von den Resten in der Sammelbox. Von sieben Tomaten werden nach dem Laden sechs abgeholt. Die siebte bleibt für den Kompost. [Grenzfälle](../../native/TalTests/LogisticsTests.cs) umfassen Teilabholung, Abbruch, Kühlkosten und Bonus. Erst der Tagesabschluss bucht.

**Ausgabe und Saatplan.** Nach zwei von Hand abgeholten Säcken und erneutem Laden führt der [Saatplan](../../native/Tal/HallChecks.cs) zur fünften Belegposition. Ändert sich der Wunsch, entfällt die Vorauswahl. Die Erbsen werden erst nach der Restabholung ausgesät.

**Vase.** Der [Klick am Vasenhals](../../native/Tal/ChairChecks.cs) trifft die Keramik auch oberhalb des Umrisses des frei gestellten Tisches. Ein Zwischenraum bleibt frei, die davorstehende Tasse hat Vorrang. Die Blüten und Stiele dienen nicht als Griff.

**Fenster und Schriftgröße.** Die gemeinsame Formatprüfung erfasst 34.559 Bedienziele in 45 Ansichten. Vier zusätzliche Aufrufe mit `--tal-check --tal-rueckwege --tal-format=` und je einem der Werte `1280x720`, `1920x1080`, `2560x1080` und `3840x2160` prüfen Saatplan, Charge, Vorhaben und Textsuche bei 120 % Schrift. Die [Modellproben](../Entwicklung/KI-Pruefungen.md#pflanzenrat-bei-ausfall-und-unter-last) führen lokale Inferenz, vorgegebene Auswahl und grafische Eingabe getrennt auf.

Der Lauf prüft Godot unter Linux ohne Bildausgabe. Ein persönlicher Spieltest auf der Zielhardware bleibt offen.

## Saatbilder und Hofausbau

[Spielcode f9673dea9014](https://github.com/themakina/Bloom-Prosper/commit/f9673dea9014fc4b35ee4e423ae89ccd13e968c6227affe5138854022d4ae59d) · [Prüfstand 2a63a752d7d3](https://github.com/themakina/Bloom-Prosper/commit/2a63a752d7d312249970758ee0b24b391329e4b849b57f9768b5c90d0f373b30) · [Linux-Protokoll](Tests31/Obsthain-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Obsthain-Linux.txt 'Gemeinsame Probe von Fallobst, Winterruhe und Fruchtlast, Saattemperaturen, Paprika und Chili im Hofausbau. Linux ohne Bildausgabe.' --preiswege --preisschutz
```

**Fachmarkt.** Die [Regalprobe](../../native/Tal/HallChecks.cs) prüft 32 verschiedene Pflanzenbilder. Die Einzel- und die Großpackung einer Kultur zeigen dasselbe Motiv. Die Erbsentüte lässt sich drehen und vergrößern. Anschließend bleiben Kasse und Warenkorb auch nach dem Laden unverändert.

**Hof und Handel.** Die [Preisprobe](../../native/TalTests/PriceTests.cs) rechnet alle 66 Waren mit drei Güten und vier Abnehmern nach. In 792 Güte- und 264 Mengenfällen bleibt die Stückrechnung centgenau. Keine Vorschau bucht. Der gemeinsame Lauf umfasst außerdem 32 Saatprofile, die Winterruhe der sechs Baumarten, die Fruchtlast, das Fallobst sowie die Verarbeitung und die Dorfschau.

Der Lauf prüft Godot unter Linux ohne Bildausgabe. Ein persönlicher Spieltest auf der Zielhardware bleibt offen.
## Lüftung und Schattierung im Gewächshaus

[Spielcode c715b35de89e](https://github.com/themakina/Bloom-Prosper/commit/c715b35de89ee278a7c4971d8b08f275d5f62187c8c4e00fc8ca08e814353759) · [Prüfstand 05202ffb9863](https://github.com/themakina/Bloom-Prosper/commit/05202ffb9863e71a956839156684f19702aed2081bbafb18bc0f8b510173704c) · [Vollständiger Prüflauf unter Linux](Tests31/Glaslueftung-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Glaslueftung-Linux.txt 'Dachfenster, Fensteröffner und Schattiergewebe im Gewächshaus unter Linux. Windows und persönliche Abnahme offen.' --tal-regen
```

**Bestand und Kauf.** Der [Kern](../../native/TalTests/GlassTests.cs) prüft zuerst, dass ein geschlossenes Gewächshaus ohne Gewebe das Hofklima bitgleich wie bisher rechnet, auch nachdem ein eingezogenes Gewebe gekauft ist. Fensteröffner und Schattiergewebe buchen 46,00 € und 24,00 € je einmal unter „Ausbau“ und stehen im Anlagenbuch. Ein zweiter Kauf und Stellungen ohne passendes Teil werden abgelehnt. An einem Sommertag mit 32 °C unter geschlossenem Glas hält der Öffner das Haus bei 28 °C, wie es die Zeile **Fensteröffner einbauen** vor dem Kauf ankündigt, und die Luft wird trockener. Verriegelt bleibt der Flügel zu.

**Abend und Nacht.** An einem warmen Frühjahrstag mit kühlem Abend schließt die Hand den Flügel nach 1 min. Der Öffner steht zur selben Minute noch 18 % offen und ist bis zur Nacht zu, ohne Nachtkälte ins Haus zu lassen. Bleibt das Dachfenster über eine klare Nacht offen, sinkt die Luft unter Glas auf −2 °C, und das Basilikum zeigt Frostschaden. Wird es um 18 Uhr geschlossen, bleibt das Basilikum geschützt.

**Teilschattierung.** Halb ausgezogen erhalten 2 von 4 Reihen mittags halb so viel Licht, die freien Reihen behalten das volle Licht unter Glas, und das Haus wird kühler. Nach dem Einziehen haben alle Reihen wieder gleiches Licht.

**Eine Jahreszeit.** Derselbe Hof mit derselben Mangoldkultur läuft 14 Sommertage ohne und mit Öffner, beide täglich gegossen. Ohne Öffner zählt der Pflanzenverlauf 8 Hitzetage, mit Öffner 2. Die Zeile **Fensteröffner einbauen** nennt danach genau diese 8 Hitzetage. Ein offener Auftrag am Flügel lädt unverändert, 7 manipulierte Speicherteile werden abgelehnt, ein Hof ohne Handgriff am Gewächshaus speichert keinen Eintrag.

**Im Spiel.** Die [Clientprobe](../../native/Tal/GlassChecks.cs) baut auf Hof 263 ein Gewächshaus und öffnet an einem Sommermorgen das Rechtsklickmenü. In 9 Menüständen stimmen die Zeilen mit dem Katalog überein, das Öffnen eines Menüs bucht nichts. Von Hand steht der Flügel ganz auf und wieder zu. Öffner und Gewebe werden je einmal gebucht. Danach folgt der Flügel dem Öffner von 18 % bis ganz offen um 10:42 Uhr. Halb und ganz ausgezogen deckt die Bahn bei drei bis acht Reihen genau die Reihen, die im Kern weniger Licht erhalten, zusammen 66 Reihen. Nach dem Laden zeigen Flügel, Bahn und Kassette dasselbe Bild, und im laufenden Spiel bewegt die Welt den Flügel selbst. Im [Morgenbild](../../native/Tal/GardenChecks.cs) des Schaugartens (`--tal-regen`) folgt der Dachflügel der Lüftung aus dem Spielstand statt einer Bildregel nach Wärme und Sonne.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --gewaechshaus
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-gewaechshaus
```

Die Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Eine Saison mit Öffner und Gewebe bleibt persönlich zu prüfen.

## Bodentemperatur in Saattiefe

[Spielcode 7af65533c7dc](https://github.com/themakina/Bloom-Prosper/commit/7af65533c7dc800c0580866c66a555fe2cbb0115278d9ac5e8127d629d8b2b7c) · [Prüfstand c731a7de2474](https://github.com/themakina/Bloom-Prosper/commit/c731a7de2474079258da9d992d3c0e014230cbf80827587500ef00a881b4751b) · [Vollständiger Prüflauf unter Linux](Tests31/Saattiefe-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Saattiefe-Linux.txt 'Bodentemperatur in Saattiefe vor der Aussaat unter Linux. Windows und persönliche Abnahme offen.'
```

**Keimwerte und Bodenwelle.** Der [Kern](../../native/TalTests/SeedSoilTests.cs) verlangt für jede der 32 Beetkulturen genau eine Saattiefe in ganzen Zentimetern, eine Keimgrenze und einen Beleg. Wärmekeimer sind genau die zehn Kulturen mit warmem Klima im Pflanzenatlas. Auf zwei Höfen mit Humus und Sand rechnet er ein Jahr lang in jeder Tiefe von 1 bis 12 cm jede Minute des Tages: Das Mittel trifft das Tagesmittel, der Tiefstwert liegt bei Sonnenaufgang plus der Verspätung der Tiefe, tiefer schwingt der Boden schwächer und später. Schnee und Glas puffern, Ton leitet flacher als Sand.

**Warnung gleich Wirkung.** Für alle Wärmekeimer, jeden Tag eines Jahres und jede Viertelstunde von 7 bis 9 Uhr legt der Kern eine Messung an. Der Saatplan warnt genau dann, wenn eine Aussaat an diesem Tag in der ersten Nacht Kälte bekäme, an 4480 Morgenmessungen mit 3270 kalten und 138 knappen. Nach dem ersten Wachstum, in späteren Nächten und für kühle Kulturen bringt der Boden keine Kälte.

**Messung und Saatplan.** Am ersten Frühlingstag zeigt der Rechtsklick aufs freie Beet mit Tomatensaat „Bodentemperatur messen“, für Radieschen und ohne Saat nicht. Ohne Kultur, für Radieschen, auf fremdem Land, während eines anderen Auftrags und doppelt lehnt der Kern ab. Die Messung dauert drei Spielminuten und nennt Kultur, Tiefe, Uhrzeit, Wert und Keimgrenze. Der Saatplan sagt ungemessen, kalt auch für einen Nachmittagswert unter der Grenze, veraltet am nächsten Tag, kältefest für Radieschen, andere Tiefe nach einer Messung für Bohnen, warm an einem milden Morgen, später Wert um 10 Uhr und knapp für Basilikum. Unter Glas gibt es keine Messung und keine Kälte. Auf Hof 263 bekommt eine Tomate nach einer kalten Morgenmessung am sechsten Tag trotz warmer Nachmittagsluft in der ersten Nacht Kälte, ein Radieschen vom selben Morgen nicht. Nach einer warmen Morgenmessung sät der Hof ohne Kälte. Die Rückschau hält höchstens 24 Messungen. Nach dem Laden sind die Speicherbytes gleich, neun falsche Speicherteile lehnt das Laden ab. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --saattiefe`.

**Bedienung.** Im [Spiel](../../native/Tal/SoilChecks.cs) zeigt das Weltmenü des freien Beets mit Tomatensaat „Bodentemperatur messen“ mit derselben Vorschau wie die Taste **Messen** im Saatplan. Der Saatplan zeigt vor der Messung Tiefe und Keimgrenze, das Ansehen ändert den Spielstand nicht. Nach **Messen** steht der Morgenwert unter 10 °C rot im Plan, die Freigabe bleibt offen und nennt die Kälte. Die Aussaat trotz Warnung zeigt den Befund Kälte. Für alle 32 Beetkulturen passen die drei Bodenzeilen in jedem Fall bei normaler Schrift, die Bedienregeln gelten auch bei großer Schrift. Kurzlauf: `--tal-check --tal-saattiefe`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Eine Tomatensaat im kalten Frühling mit Messung, Warnung und späterer Aussaat bleibt persönlich zu prüfen.

## Winterruhe der Obstbäume und Fallobst

[Spielcode d4deecc848ea](https://github.com/themakina/Bloom-Prosper/commit/d4deecc848ea222c0877ef3571fbe8677bc5b38ee9e76ba1ffea15ac372ba003) · [Prüfstand 150fc070d86c](https://github.com/themakina/Bloom-Prosper/commit/150fc070d86c5ff0ebea308ca47f7fdb7acc7c9b7d8d45f05298cb84ad0617bd) · [Vollständiger Prüflauf unter Linux](Tests31/Obstwinter-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Obstwinter-Linux.txt 'Winterruhe nach Kältestunden je Baumart, Austrieb nach Witterung sowie Fallobst auflesen und sichten unter Linux, Windows offen.'
```

**Winterruhe.** Der [Kern](../../native/TalTests/TreeRestTests.cs) rechnet die Kältestunden zwischen 0 und 7,2 °C und die Gradstunden über 4,5 °C jede Nacht unabhängig aus Tageswärme und Nacht am Baum nach und vergleicht sie genau mit dem Spielstand. Das Dreiecksverfahren prüft er an 135 Tagesgängen gegen ein abgetastetes Dreieck. Zwei Höfe mit Apfel und Aprikose erleben dieselben Jahre, nur im Winter schneit es auf einem Hof jeden Tag. Am 5. Frühlingstag des zweiten Jahres hat der Apfel nach dem milden Winter 1.769 und nach dem verschneiten 1.263 Kältestunden. Er ist nur nach dem milden Winter ausgetrieben, die Aprikose nach beiden. Im dritten Jahr tauschen die Höfe den Winter. Dazu kommen der späteste Austrieb am ersten Sommermorgen, bytegleiches Laden, fünf abgelehnte Stände und ein alter Spielstand, der dem Kalender folgt. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --winterruhe`.

**Spätfrost.** Die [Frostprobe](../../native/TalTests/FrostTests.cs) lässt im zweiten Frühling zwei Frostnächte auf einen ausgetriebenen Apfelbaum fallen, sein erster Sommeransatz trägt 3 statt 4 Äpfel. Für einen Baum in Winterruhe bleiben dieselben Nächte ohne Folgen. Kurzlauf: `--frost`.

**Austrieb im Bild.** Die [Clientprobe](../../native/Tal/LeafoutChecks.cs) pflanzt Apfel und Aprikose und lässt es an jedem Wintertag schneien. Am Morgen, an dem nur die Aprikose ausgetrieben hat, zeigt die Austriebskarte, aus der die Kronen-Shader lesen, beide Stände auf ein Byte genau wie der Kern: den Apfel kahl, die Aprikose im Austrieb. Das Standortfenster nennt Kältesumme und Austrieb in höchstens fünf Zeilen, auch im längsten Fall mit Fallobst. Nach Speichern und Laden ist alles gleich, im Sommer folgen die Kronen wieder dem Kalender. Kurzlauf: `--tal-check --tal-austrieb`.

**Fallobst.** Der [Kern](../../native/TalTests/WindfallTests.cs) lässt die Äpfel einer Discovery mit Bestäuber eine Woche hängen. Danach liegen fünf Äpfel unter dem Baum, nach einer trockenen Nacht zwei davon faul. Auflesen bringt alle fünf in die Fallobstkiste. Die Sichtung am Haus bucht drei Äpfel in Güte B und meldet zwei faule. Für eine Flasche Apfelsaft fehlt dann einer. Ungekühlt verdirbt die Charge nach drei Tagen wie eine gepflückte Discovery. Am Bestäuber liest die Figur später eine faule Frucht unter sechs reifen Äpfeln auf, die Äpfel bleiben hängen und lassen sich danach voll pflücken. Trocken fault je Nacht ein Drittel der gesunden Früchte, nach Regen die Hälfte, und je Nacht zerfällt eine faule. Der Rollsammler kostet 47,99 € und beschleunigt nur das Auflesen um 40 %. Neun unzulässige Stände lehnt das Laden ab, ein überholter Auftrag entfällt um Mitternacht. Die [Probe gegen Preismanipulation](../../native/TalTests/PriceGuard.cs) führt Auflesen und Sichten mit. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --fallobst`.

**Bedienung.** Im [Spiel](../../native/Tal/WindfallChecks.cs) liegen unter der Krone drei rote und zwei braune Äpfel wie im Kern, das Standortfenster nennt das Fallobst. Ein echter Rechtsklick auf den Baum öffnet das Weltmenü mit **Fallobst auflesen**, ein Rechtsklick auf das Landhaus mit **Fallobst sichten**. Danach liegen drei Äpfel in Güte B im Lager. Laden ist mit liegendem Obst und voller Kiste bytegleich. Kurzlauf: `--tal-check --tal-fallobst`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Kahle Kronen und liegendes Obst sind unter Windows und auf einer Grafikkarte nicht gesehen. Zwei Winter mit Austrieb und Fallobst bleiben persönlich zu spielen.

## Paprika und Chili als Kulturformen einer Art

[Spielcode 610a73544964](https://github.com/themakina/Bloom-Prosper/commit/610a7354496464e62fa4bfe80cc18e6a50c60d73f64b2e8cce83bf38634ac712) · [Prüfstand bb5056cf40e1](https://github.com/themakina/Bloom-Prosper/commit/bb5056cf40e1ac8a22e4475aba9b8411e7b9a1fe2cda587181e148cfc7e2f2cd) · [Vollständiger Prüflauf unter Linux](Tests31/Capsicum-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Capsicum-Linux.txt 'Paprika als Art Capsicum annuum und Cayenne-Chili als Kulturform mit Paprikagewürz und Chiliflocken nach der Freigabe 1.5.0.0 unter Linux. Windows und persönliche Abnahme offen.'
```

**Namen und Saat.** Der [Kern](../../native/TalTests/CapsicumTests.cs) verlangt eine einzige Art *Capsicum annuum* unter FL-143 mit den Kulturformen Blockpaprika, Spitzpaprika und Cayenne-Chili (FL-341). Chili (FL-029) bleibt eine Gattung ohne Anbauprofil und zählt nicht mehr zu den Gattungen mit mehreren Namen. Die Suche nach Gemüsepaprika, Peperoni, Cayenne und Chili trifft die passenden Einträge, „Capsicum annuum“ nur die Art und ihre drei Kulturformen. California Wonder, Pusztagold und Yolo Wonder B führen zur Paprikasaat. Die Chilis anderer Arten sowie Bendigo F1 und Thor F1, die als Block- und Spitzpaprika eingetragen sind, führen zu keiner Grundkultur. Saat und Sechserpackung kosten höchstens 16 €. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --paprika`.

**Wärme, Frost und Fruchtwechsel.** Beide Kulturen haben wie die Tomate den Wärmebereich von 8 bis 34 °C, brauchen sieben Sonnenstunden, blühen vor der Frucht und haben ihre Frostgrenze. Sie wachsen am besten im Sommer. Auf einem Hof mit Gewächshaus zeigt die Wachstumsaussicht im Frühling keine Kälte. Im Winter zeigt sie draußen bei Paprika und Cayenne-Chili Kälte, bei der Paprika unter Glas und beim Spinat daneben nicht. Nach Tomate, Kartoffel oder einander bringt der Fruchtwechsel keinen Vorteil, nach Möhre oder Bohne schon. Auf Paprika folgt Salat wieder mit Vorteil.

**Hofküche, Dorfschau und Rast.** Paprikagewürz braucht zwei Paprika, Chiliflocken zwei Schoten, also genau eine Ernte für ein Glas. Jedes Glas ist mehr wert als Zutaten und Kosten. Frische Paprika hält 8 Tage, Paprikagewürz 75 Tage, frische Schoten 10 Tage und Chiliflocken 90 Tage. Das Gasthaus nimmt Paprikagewürz ab, der Markt Chiliflocken, die frische Ware hat je einen eigenen Abnehmer. Beide Früchte stehen in der Dorfschau bei den Früchten, die Gläser bei den Gläsern. Karten für Saat, Ware und Rezept entstehen aus dem Katalog. Bei Hunger isst die Figur eine Paprika roh, ein Chili nicht.

**Beetrat, Spielstände und Regale.** Am Paprikabeet erkennt der Beetrat Fragen nach Chili oder Peperoni als Fragen zu einer anderen Kultur, Fragen nach Spitzpaprika oder der Reife der Paprika gelten dem eigenen Beet. Am Chilibeet gilt eine Frage nach Paprika einer anderen Kultur, Fragen nach Cayenne oder Peperoni dem eigenen Beet. Zwei ältere Spielstände aus 0.2.0.15 und 1.0.0.0 laden ohne Saat, Vorrat und Marktpreis der neuen Waren. Nach dem ersten Tagesabschluss und erneutem Laden hat jede der vier Waren genau einen Marktpreis. Die vier Regalplätze für Saat und Sechserpackung liegen in allen vier Drehungen des Dorfs getrennt im neuen Hallenteil.

**Im Spiel.** Die [Pflanzenbuchprobe](../../native/Tal/BotanyChecks.cs) sucht „peperoni“ und findet beim Cayenne-Chili Saatkauf und Aussaat der eigenen Kultur, bei der Gattung Chili weder Kauf noch Aussaat, ohne den Spielstand zu ändern. Die [Beetprobe](../../native/Tal/ArtChecks.cs) zählt bei Paprika 36 und bei Chili 48 Wurzeln mit Blattdeckung in Nah- und Fernstufe. Die Blattprobe umfasst 32 Kulturen in 128 Wuchsformen, der Saatbedarf 32 Kulturen.

Der Lauf hat 939 OK-Zeilen, drei mehr als der [Freigabelauf für 1.5.0.0](#freigabelauf-für-1500). Mit den vier neuen Artikeln zählen Fachmarkt, Markthalle und Regalgruppen 198 statt 194 Regale, der Preisschutz prüft 990 statt 970 Preisstaffeln. Beim Dorfeinkauf wählt die Markthallenprobe Melisse statt Dill, die Zufallshöfe der Logikprüfung und der Wochenvergleich der Haushalte kaufen anders ein und bleiben in allen Regeln grün. Die Abhängigkeitsprobe zählt den Kurzlauf oben als 47. Pfadangabe mit net11.0, sonst weichen nur Messzeiten ab. Paprika und Cayenne-Chili wachsen in der Blattform des Basilikums mit eigener Höhe, Früchten und Schoten. Unter Windows und im laufenden Bild sind sie nicht angesehen.

## Freigabelauf für 1.5.0.0

[Spielcode 090a51fe94ba](https://github.com/themakina/Bloom-Prosper/commit/090a51fe94ba5d72a069ecfd98c3b16b6b1f42c81595a4bd71016f0354f3b545) · [Prüfstand e31baeaa3e89](https://github.com/themakina/Bloom-Prosper/commit/e31baeaa3e89cf48f5b95a2c46f04e6007e508f1f5836410c00744d47a01721e) · [Vollständiger Prüflauf unter Linux](Tests31/Freigabe-1.5-Linux.txt) · [Windows-Paket](#veröffentlichte-windows-version)

```bash
bash native/Tools/einzelnachweis.sh . Freigabe-1.5-Linux.txt 'Bloom & Prosper 1.5.0.0 · Freigabelauf auf dem Stand nach der Kürbissaat mit Versionsnummer 1.5.0.0. Windows-Paket getrennt per GitHub Action, Start mit Grafikkarte und persönliche Abnahme offen.'
```

Der Spielcode ist der Stand nach der [Kürbissaat](#kürbissaat-je-frucht-und-blühplan) mit der Versionsnummer 1.5.0.0 im Godot-Projekt, in den Exportangaben, im Buildskript, in der Paketprüfung und in der Spielanleitung des Pakets. Spielregeln und Proben sind unverändert. Der Lauf umfasst den Spielkern, den Godot-Client ohne Bildausgabe, die Pflichtmeldungen des Pakettests und alle Hilfeziele. Er enthält 936 Erfolgsmeldungen, ohne Zahlen dieselben wie im Lauf zur Kürbissaat.

Das Windows-Paket entstand aus demselben Spielcode auf einem Windows-Rechner von GitHub ([Nachweis](#veröffentlichte-windows-version)). Alle Neuerungen seit 1.4.0.0 sind damit nur automatisch geprüft: unter Linux vollständig, unter Windows mit Export, Archivprüfung und Spielstart samt Referenzprüfung ohne Grafikkarte. Ein Start mit Grafikkarte, eine Hörprobe und die persönliche Spielabnahme stehen aus.

**Bekannte Grenze.** Spielstände bis 1.3.0.0, die gespeichert wurden, während deine Figur kochte oder Kompost mischte und gleichzeitig eine Hilfskraft die Gießkanne hielt, lehnt das Laden wie schon in 1.4.0.0 ab ([offene Übergaben](../../TECHNICAL_DEBT.md#welche-übergaben-sind-noch-offen)).

## Kürbissaat je Frucht und Blühplan

[Spielcode 59daa893c99d](https://github.com/themakina/Bloom-Prosper/commit/59daa893c99dec68de189a50058be7f1b358d17e4b7f2c1bc8d494f8d4093cf5) · [Prüfstand 91f58fc89305](https://github.com/themakina/Bloom-Prosper/commit/91f58fc89305eb13abe69b98dd11aff01aa4c9c7228df8a998eb686c2ee8d5c1) · [Vollständiger Prüflauf unter Linux](Tests31/Kuerbissaat-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Kuerbissaat-Linux.txt 'Kürbissaat je gekennzeichneter Frucht und Blühplan für eine Kreuzung im Linux-Kern auf dem gemischten Stand mit Teichpflege. Bedienweg, Windows und persönliche Abnahme offen.'
```

Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --bestaeubung`

**Kürbissaat je Frucht.** Im [Kern](../../native/TalTests/PollinationTests.cs) blühen vier Kürbisbeete am selben Tag. Die Mutter mit Handelssaat erhält vier Etiketten: Pollen der eigenen Linien A und B aus früheren Früchten, Pollen der eigenen Pflanze und Pollen eines zweiten Beets derselben Handelssaat. Vor der Blüte, mit Bohnenpollen, mit einem noch nicht blühenden Kürbis, von einem unbekannten Beet und für ein fünftes Etikett bei vier Pflanzen lehnt der Auftrag mit Grund ab. Ein zweiter Auftrag für dasselbe Beet gilt als vorgemerkt, der Hof wird mitten im Auftrag geladen. Nach der Reife verlangt die Saatgewinnung zwei Nachreifenächte, reife Kürbisse ohne Etikett reifen nicht nach. Das Öffnen ergibt vier Posten zu je einer Portion mit den Fruchtnummern 1 bis 4 und den Vätern A, B, eigener Pollen und eigener Pollen. Die Erbanlagen entsprechen je Frucht der Familie aus Mutter und Vater, zwei Früchte mit eigenem Pollen bleiben getrennte Posten. Herkunft und Zuchthistorie nennen nach dem Laden die Frucht. Die Kosten des Mutterbeets stehen danach im Saatbestand, die Betriebsrechnung bleibt geschlossen. Eine frisch geerntete gekennzeichnete Frucht verwirft ihr Etikett. Der Posten aus Frucht 2 wird wie jede Linie gesät. 15 beschädigte Spielstände werden abgewiesen.

**Blühplan.** Auf einem zweiten Hof blüht eine Bohnenmutter mit langsamer Linie an Tag 5. Der Plan nennt für eine normale Linie Tag 2, für eine schnelle Tag 3 und für Handelssaat Tag 2 als Aussaattag. Gleiche Linie, Erbsenlinie, Mutterbeet als Elternbestand, belegtes Beet und Handelssaat auf beiden Seiten nennen ihren Grund. Eine trockene Nacht hält Mutter, normale Linie und Handelssaat zurück, Handelssaat passt danach noch am selben Tag. Die schnelle Linie wird pünktlich gesät, am nächsten Tag ist Handelssaat zu spät. Nach dem Aufgang korrigiert der Plan normale Linie und Handelssaat auf die gemeinsame Blüte an Tag 6. Die schnelle Linie hat danach keine gemeinsame Blüte mehr und kreuzt an ihrem Blühtag nicht. Eine weitere trockene Nacht für die Handelssaat hebt deren Überschneidung auf, die Kreuzung mit ihr bleibt gesperrt. Die normale Linie kreuzt am angekündigten Tag. 8 beschädigte Pläne werden abgewiesen.

Die Probe läuft nur im Kern. Weltmenü und Saatgutbank führen Kürbis und Blühpläne noch nicht, die Clientprobe der Züchtung bleibt bei Erbse und Buschbohne. Stangenbohne ist keine eigene Kultur. Windows und persönliche Abnahme fehlen.

## Teichpflege mit Messung, Futtergabe und Teichgeräten

[Spielcode 411fc917ecde](https://github.com/themakina/Bloom-Prosper/commit/411fc917ecde8cc1c7005296cdee37dfeaedc1fff051db92a6514f2d37792592) · [Prüfstand 993f3d3eaa91](https://github.com/themakina/Bloom-Prosper/commit/993f3d3eaa9156e3ee187e36d091ccacda261121a8e8bb72e413a2c723fbd79c) · [Vollständiger Prüflauf unter Linux](Tests31/Teichpflege-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Teichpflege-Linux.txt 'Teichpflege mit Wassermessung, passender Futtergabe, Belüfter, Eisfreihalter und Herbstlaub, Preisschutz am eigenen Teich unter Linux. Persönliche Abnahme offen.'
```

**Futter nach Wassertemperatur.** Der [Kern](../../native/TalTests/FishingTests.cs) vergleicht denselben Teich mit Jungfischen bei 10 °C und bei 22 °C Wasser. Die volle Ration lässt im kühlen Wasser 0,7 Portionen Reste zurück und senkt die Wasserqualität über Nacht um 3 Punkte. Nach der Messung empfiehlt das Spiel 30 % der Ration für 0,24 € statt 0,80 €. Die Wasserqualität bleibt dann gleich. Die Messung kostet Arbeitszeit und gilt nur für diesen Tag. Gabe und Preis gehören zusammen, ein verändertes Angebot wird abgelehnt. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --pond`.

**Belüfter.** Zwei voll besetzte Teiche erleben zwei Nächte mit 25 °C Wasser. Mit Belüfter bleibt der Tiefstwert bei 5,1 mg/l, ohne sinkt er auf 2,1 mg/l. Der Belüfter verbraucht 464 Wh für 0,16 €, die als Teichstrom in der Kostenstelle des Teichs stehen. Bei 30 °C und trübem Wasser verendet ohne Belüfter ein Fisch, sein Kostenanteil wird ausgebucht. Mit leerer Kasse bleibt der Belüfter aus, und die Hofpost meldet es.

**Eis.** Zwei Teiche mit Eisfreihalter gehen in den Winter, nur in einem ist das Gerät eingeschaltet. Das erste Eis kommt in der Nacht von Tag 42, der Winterstrom kostet 0,55 € für 100 W. In vier Eisnächten bleibt am Gerät eine Stelle offen, und der Sauerstoff bleibt höher als im zugefrorenen Teich. Ohne Geld schließt sich die Stelle in zwei Nächten.

**Laub.** Eine Böe aus Norden trägt 4,5 kg Falllaub vom Hang auf den Teich. Es treibt ans Südufer in Reichweite des Stegs. Weitere 0,8 kg schwimmen am Nordufer außer Reichweite. Das Abschöpfen kostet Arbeitszeit und legt das Laub ans Ufer. Nach drei Nächten liegen im gepflegten Teich 0,8 kg Schlamm, im Vergleichsteich ohne Abschöpfen 5,3 kg. Dort zehrt der Schlamm mehr Sauerstoff. Eine veränderte Laubbilanz und eine offene Stelle ohne Eisfreihalter lehnt das Laden ab.

**Bedienung.** Im [Spiel](../../native/Tal/FishingChecks.cs) führt **Teich bewirtschaften** zum Teichfenster. Unter **Pflege** misst „Wasser messen“ das Wasser, danach ist bei „Zufutter geben“ die empfohlene Gabe vorgewählt. Eine eigene Gabe von 50 % bucht den passenden Preis. „Laub abschöpfen“ holt Laub am Steg. Unter **Technik** sperrt fehlendes Geld den Kauf mit Grund. Mit Geld werden Belüfter und Eisfreihalter gekauft. Der Belüfter läuft „Jede Nacht“ und bucht in der Nacht genau den angezeigten Strom. Nach dem Laden bleiben Geräte und Betriebsart erhalten. Alle Bedienflächen liegen bei 120 % Schrift frei, die Bedienregeln gelten auch für das Teichfenster.

**Preisschutz.** Die [Probe gegen Preismanipulation](../../native/TalTests/PriceGuard.cs) legt auf dem ersten Hof einen Teich mit Jungfischen an. Gerätesperre, Teichnacht, Futtervorschau und Futterpreis bleiben bei dreimaligem Abruf ohne Wirkung. Der Kauf beider Geräte, die gemessene Gabe und eine Nacht mit Belüfter führen auf zwei geladenen Kopien zum selben Hof.

**Langzeitlabor.** Das [Teichlabor](../../native/Tools/Teichlabor/Program.cs) spielt drei Welten mit je vier Teichanlagen über zwei und über zehn Jahre. Die Mengenbilanz schließt verendete Fische ein. In diesen Läufen verendete kein Fisch.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Eine Spielsaison mit Teich, Herbstlaub und Winter bleibt persönlich zu prüfen.

## Hofausbau und Absatzplanung

[Spielcode f31bceb01fec](https://github.com/themakina/Bloom-Prosper/commit/f31bceb01fec772cee4e42d2699d759824c193fcb9b08e054c64b47c0cbbbc2d) · [Prüfstand fcb27e7b7498](https://github.com/themakina/Bloom-Prosper/commit/fcb27e7b7498b7f4a1a6f4b7c17227598509038d8f25f465c0818e8369bd4270) · [Topfreste auf Linux](https://github.com/themakina/Bloom-Prosper/blob/fcb27e7b7498b7f4a1a6f4b7c17227598509038d8f25f465c0818e8369bd4270/docs/Weitental2/Tests31/Topfreste-Linux.txt)

BP-070.01 und BP-070.05 · Die Kernprobe prüft zwei Ansätze mit 4,5 l gemeinsamem Wasser. Ein Ansatz mit 2,2 l Vorrat verbraucht 2 l. Bei 2,5 l reichen die zusätzlichen 0,5 l für den Trichter und weitere 35 ml Apfelmus. Die Gegenprobe lädt den Hof nach beiden Füllungen. Bei 120 % Schrift blättert die Spielprobe durch vier vorbereitete Topfreste. 216 ml Granatapfelgelee füllen ein kleines Glas, während drei größere Reste mit je 245 ml noch im Topf bleiben. Das Blättern erzeugt keinen Auftrag. Nach dem Abfüllen und Laden sind genau ein Glas verbraucht und alle drei Teilreste erhalten. Kurzläufe mit `--abfuellen` im Kern und `--tal-check --tal-kochplan` in Godot.

```bash
bash native/Tools/einzelnachweis.sh . Topfreste-Linux.txt "Alle Topfreste, Trichter mit wenig Wasser, Kochplan und Obsternte auf dem gemeinsamen Hof. Linux ohne Bildausgabe." --preiswege --preisschutz
```

[Spielcode 34d7747a7728](https://github.com/themakina/Bloom-Prosper/commit/34d7747a7728fd1971dbf8e76c021a4e51b966e77d5c39cc0ec66f473272f799) · [Prüfstand 4d28af5b1d5f](https://github.com/themakina/Bloom-Prosper/commit/4d28af5b1d5f990c1ca7ef0920a238a46c4292b71c24b0ef9e94bc59c68311a0) · [Einkochhof auf Linux](https://github.com/themakina/Bloom-Prosper/blob/4d28af5b1d5f990c1ca7ef0920a238a46c4292b71c24b0ef9e94bc59c68311a0/docs/Weitental2/Tests31/Einkochhof-Linux.txt)

Die gemeinsame Prüfung umfasst Glasheber, Einmachtrichter und Flaschenbürste im selben Hof wie die fünf Obstrezepte. Vor dem Küchenumbau gelten die Regeln des gemeinsamen Spielkerns. Die Preiswege, der Schutz vor doppelten Buchungen und die Bedienung der Einkochküche werden erneut geprüft.

```bash
bash native/Tools/einzelnachweis.sh . Einkochhof-Linux.txt "Gemeinsamer Hof mit Abfüllgeräten, Fruchtlast, Tischgedecken, Pflegegrenzen und gesicherten Lieferungen. Linux ohne Bildausgabe." --preiswege --preisschutz
```

[Spielcode 559bacdefe71](https://github.com/themakina/Bloom-Prosper/commit/559bacdefe714092153287de4954b734cb3384e7389c67e23efb0e1cda21c817) · [Prüfstand 2e5f1b0ce179](https://github.com/themakina/Bloom-Prosper/commit/2e5f1b0ce179ca414d57096263fc94d5f4e3c09b954682c7b41ae026a951d25c) · [Obstgarten auf Linux](https://github.com/themakina/Bloom-Prosper/blob/2e5f1b0ce179ca414d57096263fc94d5f4e3c09b954682c7b41ae026a951d25c/docs/Weitental2/Tests31/Obstgarten-Linux.txt)

Die Probe wechselt vom Saatentwurf zur Nachfrage und zurück. Von sechs Erbsen sind vier für die Lieferung vorgesehen, zwei bleiben frei. Die Prüfung umfasst auch eine gesperrte Kühlfahrt, Wartungsaufträge, Aufbau und Rückkehr zur Baustelle, Fruchtformen, Zweigkontakt, Schubkarrenlast, Bodenlagen und Moos an Plattenfugen. Bei 15,60 € gedecktem Frostschaden fließen einmalig 10,92 € zurück. Die 62 Waren ergeben bei vier Abnehmern 744 Gütefälle und 248 Mengenfälle ohne Abweichung zur Stückrechnung.

Beim Abschluss der Versicherung zeigt die Kasse Grunddeckung und Spätfrost als Tarifwahl. Das Umschalten bucht nichts. Nur der Knopf für den gewählten Vertrag löst die Zusage aus. Vor Abholung zeigt der Lieferplan, wann die laufende Heimfahrt ein Lager erreichen kann. Bis zur tatsächlichen Entladung bleibt die Ladung gebunden. Die vertragliche Prüfung rechnet am 27 °C heißen Tag mit 10 % Mehrbedarf und 0,26 € für die erste Kühlnacht. Auch bei fast verschlissener Kühlung bleiben ein tatsächlicher Ausfall und drohender Verderb bei der Zusage sichtbar. Für den Ausblick gelten die heutigen Wetter- und Lastwerte. Über 72 Tage vergleicht jeder der drei Betriebe eigene Verkäufe. Die Prüfung umfasst 22 zurückgestellte Fälle ohne Beleg, 34 veränderte Vergleiche nach eigenen Zahlungen und 33 Rangwechsel bei veränderter Nachfrage.

Die Suche findet eingelagerte Kübel nach Terrasse und freie Gartenmöbel mit Zentimeterposition. Ein versetzter Kübel gibt den Platz am gedrehten Tisch wieder frei. Die Maserung eines Stuhls bleibt erhalten, wenn ein anderer entfernt wird. Am Standort zeigt der Windvergleich, wie eine Hecke die Strömung an der tatsächlich gemessenen Kronenhöhe verändert.

Am Obstbaum bleiben zwei freie Zweige unbelastet, während vier Früchte zwei Nächte am selben Baum hängen. Die Senkung eines tragenden Astes wechselt von 65 auf 79 mm und nach dem Pflücken von 14 über 7 auf 0 mm. Das Blattbild trennt beobachtete Schäden und Messwerte. Auf dem Gartentisch lassen sich Blüten und beide Tassen mit Untertassen einzeln stellen. Die Schirmfaltung respektiert auch die ursprüngliche Position der Vase.

Für die KI-Pflegewege gelten die vorab gewählte Wassermenge und die geschätzte Zeit bei der Planung. Eine übernommene Bedarfsgabe darf nach einer Übergabe oder einem erneuten Laden weniger verbrauchen, als die genehmigte Obergrenze erlaubt. Die KI-Proben mit kontrollierten Antworten prüfen unter anderem das beim Start gewählte Profil, geänderte Rechte und eine tägliche Entscheidung im Dorf. Ein abgelehnter Modellzugriff belegt die Sperre. Für die tatsächliche Namenswahl siehe [Messungen mit dem lokalen Modell](../Entwicklung/KI-Pruefungen.md).

```bash
bash native/Tools/einzelnachweis.sh . Obstgarten-Linux.txt "Obstgarten, Pflegegrenzen, Haus und Terrasse, Wegfilm, Absatz und sichere Abholung mit der Stallausstattung. Linux ohne Bildausgabe." --preiswege --preisschutz --mind --tal-mind --tal-kauf --tal-betrieb --wege
```

### Rückkehr und große Schrift

Auf dem Spielcode für die Obstgartenprobe wurden zusätzlich vier Fensterformate bei 120 % Schrift mit dem laufenden Client ohne Bildausgabe geprüft. In allen vier Formaten bestanden die Rückwege zu Saatplan, Charge und Vorhaben sowie die Eingabe in die Textsuche ohne Weltaktion. Die Prüfung umfasst keine Bildrate auf dem Zielgerät.

```bash
for format in 3840x2160 1280x720 2560x1080 1920x1080
do
  BLOOM_TAL_QA=$(mktemp -d) nice -n 8 "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-rueckwege --tal-format=$format
done
```

### Zusätzliche Sichtprüfungen in Godot

Die folgenden Proben liefen getrennt auf Linux mit Xvfb und Softwaregrafik über Mesa llvmpipe. Sie prüfen nur die genannten Ansichten. Bewegungen und Leistung auf dem Windows-Zielgerät sowie die persönliche Abnahme bleiben offen.

- **BP-013.01** · [Spielcode b2ab5f1b7dc0](https://github.com/themakina/Bloom-Prosper/commit/b2ab5f1b7dc0d444aea44810ecac0b267b665fb68d2c29ba7a559b9270410506) · Die Fahrt am Beet misst je drei Bilder nach dem Aufwärmen. Bei 480 × 270 und einem gemeinsam genutzten CPU-Thread für die Grafik betrugen die Mediane von Niedrig bis Ultra+ 855,0 / 3 476,2 / 5 192,5 / 4 110,1 / 5 525,9 / 5 916,6 ms. Die Stichprobe erlaubt keine Aussage zur Bildrate auf einer Grafikkarte.
- **BP-034.03** · [Spielcode 321965540549](https://github.com/themakina/Bloom-Prosper/commit/3219655405491a28af1c58324cbe4cefc6bae767896c378dab3546b429c6c015) · Fünf Ansichten mit 1024 × 576 zeigen je eine oder mehrere Früchte am Baum. Die Prüfauswahl hält Sorte und Blickrichtung fest.
- **BP-101.02** · [Spielcode 4dd676fdfd03](https://github.com/themakina/Bloom-Prosper/commit/4dd676fdfd0308d68ed18676a77087d3910ec7948bf345bff0d5297bf756e408) · Bei 704 × 396 wurden freie Zweige, Druck und Kontakt an einer Wand verglichen. Dunkle Blattunterseiten und sichtbare Rasterung sind bei der Sichtprüfung auf dem Zielgerät nachzuprüfen.
- **BP-101.05** · [Spielcode 3920030d4a92](https://github.com/themakina/Bloom-Prosper/commit/3920030d4a92f5b80894597656f73da299e9a13e3c8aa304003ee48c878e64bb) · Zwei Ansichten mit 784 × 441 zeigen Brettrichtung und Maserung an Stuhl und Tisch. Das Modell der auf der Terrasse verbliebenen Möbel wird gemeinsam aufgebaut.
- **BP-101.06** · [Spielcode 9a5c4d9bf2e7](https://github.com/themakina/Bloom-Prosper/commit/9a5c4d9bf2e7b39f534c8d5a2dd6d38d8cbff3a6a5462e233094a72c1276b264) · Sechs feste Ansichten mit 1280 × 720 zeigen das Staudenbeet aus drei Entfernungen und beim Rückweg sowie den Waldrand aus zwei Entfernungen. Blütenähren und Blattumrisse bleiben erkennbar. Ein kameranaher Baumstamm zeigt Rasterung. Eine Fahrt ohne Zwischenstopps ist noch zu prüfen.
- **BP-021.04** · [Spielcode fefca769793f](https://github.com/themakina/Bloom-Prosper/commit/fefca769793faaa0012d25268e94b8948bbbf6eade91da874ce14cc83eeb98fc) · Am Landhaus wurden sechs Ansichten einschließlich Türbändern, Schild, Abendlicht und Rückseite geprüft. Der Lichtfleck liegt am Laternenfuß. Unter OpenGL ohne Laternenschatten erreicht Streulicht die Leiste über dem Vordach. Die Gewächshausansicht zeigt die Pflanzen, die Glashülle ist dabei ausgeblendet.
- **BP-032.07** · [Spielcode 8d881fd62b5e](https://github.com/themakina/Bloom-Prosper/commit/8d881fd62b5eaee8cd0c2b26b4bd606d3101f6f3fb8232a743ba3f6e6e891414) · Bei 120 % Schrift und hohem Kontrast sind alle acht Zeichen der Blattansicht vor dem dunklen Untergrund sichtbar. Die Verständlichkeit für zehn neue Spieler steht aus.
- **BP-032.09** · [Spielcode 0acdf106c80e](https://github.com/themakina/Bloom-Prosper/commit/0acdf106c80ec7b612e473df980d43618c756965f25df43edb4969f3ffb7d03f) · Der Detailtest lief bei niedriger Grafik und 480 × 270 mit einer Gegenprobe für den zuvor ausgeschalteten Tiefenpass. Sechs Stielansätze, zwei unterschiedlich belastete Zweige, korrespondierende Blatt- und Fruchtgeometrie sowie die unabhängige Nachbarkrone wurden am Modell geprüft. Die 3D-Probe verwendet 79 und 72 mm Sollwert für zwei tragende Äste. Die Sonnen-, Regen- und Schneeszene sowie der Bodendunst bestanden mit dem aktiven OpenGL-Treiber.
- **BP-103.03** · [Spielcode 5922fbcacbe8](https://github.com/themakina/Bloom-Prosper/commit/5922fbcacbe8eff3a9377241725ed68a886251ce44da69816cdfb8e1ebf6f936) · 451 Punkte am Weg, bei gleichem Licht und identischer Kamera. Der Wechsel von trocken zu nass verändert 141 Punkte um mehr als 8 von 255 Stufen, von Wasser zu Eis 126 und die trockene Kontrollwiederholung zwei. Die Schicht beschreibt den sichtbaren Wegzustand. Sie verändert weder den verfügbaren Wasservorrat noch die Hofkasse.
- **BP-103.01** · [Spielcode eeb16a71255a](https://github.com/themakina/Bloom-Prosper/commit/eeb16a71255ad3604126f398469db84633aa5bba14023f04974bfbfdbb26ea64) · Je 441 Punkte bei einem Abstand von mehr als 8 von 255 Stufen. Himmelsnebel von 0 auf 38 % verändert alle 441 Himmelspunkte, die Wiederholung ohne Nebel keinen. Auf der reflektierenden Kugel ohne direktes Sonnenlicht ändert sich kein Punkt. Der Wechsel zu Nachtlicht verändert dort alle 441 Punkte. Die Lichtkarte wurde je Durchgang vollständig neu berechnet. Die Messung betrifft Compatibility und lässt die schrittweise Aktualisierung offen.

```bash
export BLOOM_TAL_QA="$(mktemp -d)"
LP_NUM_THREADS=1 LIBGL_ALWAYS_SOFTWARE=1 nice -n 15 xvfb-run -a -s '-screen 0 1280x720x24 -nolisten tcp' "$GODOT" --fixed-fps 60 --resolution 480x270 --rendering-method gl_compatibility --audio-driver Dummy --path native/Tal -- --tal-bench --tal-licht --bodenfahrt --short --darstellung=0
for frucht in quince plum apricot peach pomegranate
do
  xvfb-run -a "$GODOT" --resolution 1024x576 --fixed-fps 60 --disable-vsync --rendering-method gl_compatibility --audio-driver Dummy --quit-after 62 --path native/Tal -- --tal-view --tal-check --tal-content --tal-diagnose=obst-$frucht
done
xvfb-run -a "$GODOT" --resolution 704x396 --rendering-method gl_compatibility --audio-driver Dummy --path native/Tal -- --tal-check --tal-view --tal-zweige
xvfb-run -a "$GODOT" --resolution 784x441 --rendering-method gl_compatibility --audio-driver Dummy --path native/Tal -- --tal-check --tal-welt --tal-stuhl --tal-maserung
for ansicht in stauden-nah stauden-mitte stauden-weit stauden-zurueck waldrand-nah waldrand-weit
do
  xvfb-run -a "$GODOT" --resolution 1280x720 --quit-after 32 --fixed-fps 60 --disable-vsync --rendering-method gl_compatibility --audio-driver Dummy --path native/Tal -- --tal-view --tal-check --tal-welt --tal-stuhl --tal-diagnose=$ansicht
done
for ansicht in tag links abend rueckseite morgen glas
do
  xvfb-run -a "$GODOT" --resolution 1280x720 --disable-vsync --fixed-fps 60 --rendering-method gl_compatibility --audio-driver Dummy --quit-after 26 --path native/Tal -- --tal-view --tal-check --tal-welt --tal-lasur --tal-diagnose=haustuer-$ansicht
done
LIBGL_ALWAYS_SOFTWARE=1 LP_NUM_THREADS=1 DOTNET_PROCESSOR_COUNT=1 nice -n 15 xvfb-run -a -s '-screen 0 960x540x24 -nolisten tcp' "$GODOT" --fixed-fps 60 --resolution 800x450 --rendering-method gl_compatibility --audio-driver Dummy --path native/Tal -- --tal-check --tal-view --tal-premium --tal-blattbild --tal-diagnose=blattbild
LP_NUM_THREADS=1 LIBGL_ALWAYS_SOFTWARE=1 nice -n 4 xvfb-run -a -s '-screen 0 1280x720x24 -nolisten tcp' "$GODOT" --path native/Tal --windowed --resolution 480x270 --disable-vsync --audio-driver Dummy --rendering-method gl_compatibility --rendering-driver opengl3 --fixed-fps 60 -- --tal-bench --tal-details --darstellung=0
for messung in wegfilm himmelsnebel
do
  LP_NUM_THREADS=1 LIBGL_ALWAYS_SOFTWARE=1 nice -n 15 xvfb-run -a -s '-screen 0 1280x720x24 -nolisten tcp' "$GODOT" --fixed-fps 60 --resolution 480x270 --rendering-method gl_compatibility --audio-driver Dummy --path native/Tal -- --tal-bench --tal-licht --$messung --darstellung=0
done
```

## Abfüllen in der Einkochküche

[Spielcode 5adb4125e62b](https://github.com/themakina/Bloom-Prosper/commit/5adb4125e62bb38ad6efd9d691eb79c0882ed208e2aef07cbfbcef7f4b3b0466) · [Prüfstand 9a2a2e71ef54](https://github.com/themakina/Bloom-Prosper/commit/9a2a2e71ef543c44f3df81d5b4307554fdb64e723f761b47af134f1a4146cccd) · [Vollständiger Prüflauf unter Linux](Tests31/Abfuellen-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Abfuellen-Linux.txt 'Abfüllen mit Glasheber, Einmachtrichter und Flaschenbürste in der Einkochküche unter Linux, Windows und persönliche Küchenwoche offen.'
```

**Zubehör.** Der [Kern](../../native/TalTests/FillingTests.cs) kauft Glasheber, Einmachtrichter und Flaschenbürste je einmal zu 7,90 €, 4,90 € und 3,40 €. Gebucht wird über denselben Weg wie Erntekorb und Angel, als Ausrüstung mit Anlage. Ohne Küche oder Geld bucht der Kauf nichts, ein zweiter Kauf desselben Teils ist gesperrt. Ältere Spielstände laden ohne die neuen Felder. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --abfuellen`.

**Glasheber (BP-070.06).** Am vollen Herd hebt der nächste Ansatz das älteste fertige Glas auf die Abkühlfläche mit zwei Plätzen, auch bei vollem Lager. Gläser im Wasserbad bleiben am Herd, bis ihre Nächte vorüber sind. Ist die Fläche voll, bleibt der Herd belegt. Abholung, Verderb nach der Haltbarkeit, Laden und fünf ungültige Spielstände sind geprüft.

**Einmachtrichter (BP-070.05).** Beim Weithalsglas gehen ohne Trichter 44 ml und mit Trichter 9 ml verloren, beim Sturzglas 21 und 4 ml. 13 Ansätze Apfelmus ergeben aus derselben Rohware ohne Trichter 13 und mit Trichter 14 volle Gläser. Das Restglas kostet weder Rohware noch Kochgeld und bekommt keinen Sortenvorteil. Ohne Spülwasser füllt die Figur ohne Trichter ab. Sechs ungültige Spielstände lehnt das Laden ab.

**Flaschenbürste (BP-070.04).** Von je zwei verkauften Saftflaschen kommt über Nacht eine in die Leergutkiste mit zwölf Plätzen. Von drei gebürsteten Flaschen stehen zwei sauber im Regal, eine wird ausgesondert. Der nächste Saft füllt zuerst eine saubere Flasche, ohne Neukauf. Gebürstete Flaschen tragen keinen Rückgabebeleg für den Fachmarkt. Die Probe gegen Preismanipulation (`--preisschutz`) führt Zubehörkauf, Leergut und Restglas mit.

**Bedienung.** Im [Spiel](../../native/Tal/FillingChecks.cs) kauft die Probe das Zubehör unter **Abfüllen** in der Küche, kocht am vollen Herd ein weiteres Glas und holt das abgehobene Glas von der Abkühlfläche. In einem zweiten Hof setzt sie ein Restglas ohne frische Äpfel und ohne Geldbuchung an und bürstet drei Flaschen, zwei stehen danach sauber im Regal. Nach dem Laden bleiben beide Stände gleich. Die Bedienregeln gelten bei 120 % Schrift mit einer Haupthandlung je Karte. Kurzlauf: `--tal-check --tal-kochplan`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Eine Küchenwoche mit allen drei Teilen bleibt persönlich zu prüfen.

## Ausstattung im Hühnerstall

[Spielcode 7eeced2ee90b](https://github.com/themakina/Bloom-Prosper/commit/7eeced2ee90b6246c1a3f7ee54aa18b97727360eae22d40d9bafeb33d5bba68b) · [Prüfstand 627a08f88779](https://github.com/themakina/Bloom-Prosper/commit/627a08f8877943371aa5e48804946fb8fc7e246ae5853813451208e2d15c728e) · [Vollständiger Prüflauf unter Linux](Tests31/Stallpflege-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Stallpflege-Linux.txt 'Ausstattung im Hühnerstall mit Futterautomat, Tanktränke, Einstreu und Brutnest unter Linux, Windows offen.'
```

**Futterautomat.** Der [Kern](../../native/TalTests/CoopGearTests.cs) füllt ein Kilogramm ein und entnimmt 200 Gramm. Behälter und Trog ergeben zusammen 800 g, auch nach dem Laden. Fehlt Futter im Lager, nennt die Ablehnung die fehlenden Portionen. 3 kg reichen zwei Hennen fünf Nächte. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --stallpflege`.

**Tanktränke.** Ohne Einstreu bleibt der Tank gesperrt. Während der Reinigung trinkt an der Rinne kein Huhn. Nach dem Öffnen laufen 2 l nach und der Tank sinkt von 22 auf 20 l. Ab der sechsten Nacht mit Trinkbetrieb ist die Rinne verschmutzt.

**Einstreu.** Bei einem von vier gleich belegten Feldern kostet der Austausch 1,50 €, ein Viertel der Neubelegung für 6,00 €. Der Mist enthält 1,3 kg nur aus diesem Feld. Eine Nacht auf durchnässter Einstreu senkt das Wohlbefinden um 6, eine trockene Stelle schadet nicht.

**Brutnest.** Drei Bruteier liegen unter der Glucke, aus dem Nachbarnest kommen genau zwei Eier ins Lager. Die Brutzeiten bleiben nach dem Laden erhalten, nach drei versorgten Nächten schlüpfen drei Küken. Manipulierte Behälter, Tanks, Felder und Brutnester weist das Laden zurück.

**Bedienung.** Im [Spiel](../../native/Tal/CoopGearChecks.cs) öffnet „Stall öffnen“ die Seite **Hühner**, der Reiter **Ausstattung** zeigt Futterautomat, Tanktränke, Einstreu und Brutnest. Gesperrte Schaltflächen nennen ihren Grund, etwa „Streue den Stall zuerst ein“. Die Probe füllt 1 kg ein, entnimmt 200 g, streut für 6,00 € ein, füllt den Tank, reinigt die Rinne, prüft die gesperrte Tränke auf der Seite Hühner, öffnet den Zulauf, erneuert die nasse Stelle für 1,50 €, wählt eine Glucke und markiert zwei Bruteier. Nach dem Laden liegt das Brutnest unverändert, nach drei Nächten schlüpfen zwei Küken. Die Bedienregeln prüfen 97 Bedienflächen. Kurzlauf: `$GODOT --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-stallpflege`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Eine Spielwoche mit Automat, Tank und Brutnest bleibt persönlich zu prüfen.

## Hofgestaltung, Fachmarkt und Verträge

[Spielcode 81a9261fb0b6](https://github.com/themakina/Bloom-Prosper/commit/81a9261fb0b60b829b4a4ae21f2c2337a2f0debbfd31289fbb6d4a0ead4cbc0a) · [Prüfstand af6b0d6e6560](https://github.com/themakina/Bloom-Prosper/commit/af6b0d6e6560db6da83717134b60af82a5f056762a703c67ff2307eaa4864b6c) · [Einrichtung auf Linux](https://github.com/themakina/Bloom-Prosper/blob/af6b0d6e6560db6da83717134b60af82a5f056762a703c67ff2307eaa4864b6c/docs/Weitental2/Tests31/Einrichtung-Linux.txt)

Nach dem Einlagern und Zurückstellen aller sieben Stücke bleiben im Vergleichshof nur die erwarteten Einträge in Hofbuch und Meldungen. Im Ratenplan einen Bauteilverkauf prüfen und die letzte Woche abwarten. Der Abschluss zeigt den gebuchten Tag, die Schlussbilanz und die Chronik. Für die Aufbereitung des Wassers lassen sich Netzbedarf, Akkureserve und die Kosten der nächtlichen Kühlung getrennt prüfen.

```bash
bash native/Tools/einzelnachweis.sh . Einrichtung-Linux.txt "Möbellager, Garderobe, Bodenpflege, Absatz, Tourfreigabe und Schlussbilanz im integrierten Stand mit den Betriebsfragen. Linux ohne Bildausgabe." --preiswege --preisschutz --mind --tal-mind --tal-betrieb --wege
```

[Spielcode eccffda9ce42](https://github.com/themakina/Bloom-Prosper/commit/eccffda9ce4263ff70408a0e443ed9d6edf95fc0ecec4d16ad464e6e8c738bd0) · [Prüfstand 0aff6a89fc67](https://github.com/themakina/Bloom-Prosper/commit/0aff6a89fc678016fce229275df38558ca1f2bbf82f61726117b2288fd8f9516) · [Gestaltung auf Linux](https://github.com/themakina/Bloom-Prosper/blob/0aff6a89fc678016fce229275df38558ca1f2bbf82f61726117b2288fd8f9516/docs/Weitental2/Tests31/Gestaltung-Linux.txt)

Im integrierten Stand zwei Fensterrahmen einer Hausseite gestalten, eine Zaunlinie als Ganzes versetzen und zwei Gebote vergleichen. Bei 112 Abholungen laufen zwei Vereinbarungen mit jeweils 56 Terminen. Vier Ladevorgänge prüfen Restmenge, Termine, Auszahlungen und Boni. Der Kalender lässt sich seitenweise bis zur letzten Frist prüfen. Die automatisierten Bedienproben laufen in Godot ohne Bildausgabe.

```bash
bash native/Tools/einzelnachweis.sh . Gestaltung-Linux.txt "Gestaltung, Zaunlinie, Abholjahr, Bietvergleich, Pflegedienst und Fachmarkt im gemeinsamen Stand mit der Hofübergabe. Linux ohne Bildausgabe." --enterprise --preisschutz --mind --tal-mind --tal-betrieb --tal-regen --tal-kauf --regeln --tal-regeln --wege
```

[Spielcode 815cca69232f](https://github.com/themakina/Bloom-Prosper/commit/815cca69232fbdff461108b5a6070f7394274e3a91eaced2274059dc746916a9) · [Prüfstand e380c5eeb99f](https://github.com/themakina/Bloom-Prosper/commit/e380c5eeb99f64b36f7439b86a0b3cb685ff6d099e35430cfbafc84b0e635b07) · [Gartenbetrieb auf Linux](https://github.com/themakina/Bloom-Prosper/blob/e380c5eeb99f64b36f7439b86a0b3cb685ff6d099e35430cfbafc84b0e635b07/docs/Weitental2/Tests31/Gartenbetrieb-Linux.txt)

Prüfen, welcher Käufer eine Charge tatsächlich erhält und wie viel aus der zweiten Lieferung übrig bleibt. Schichten, Werkzeuge, Wünsche, Pflanzen und Rückweg aus dem Gewächshaus über Speichern und Laden verfolgen. Die [Namenswahl mit echtem Modell](../Entwicklung/KI-Pruefungen.md#namenswahl-im-spiel-bis-zum-zuzug) ist ein eigener Lauf.

```bash
bash native/Tools/einzelnachweis.sh . Gartenbetrieb-Linux.txt "Mehrere Lieferverträge, getrennte Erinnerungen, Personal, Werkzeugpflege, Preisvergleich, Pflanzen und frei begehbarer Mittelgang. Gemeinsame Linux-Prüfung ohne Bildausgabe." --enterprise --preisschutz --mind --tal-mind --tal-betrieb --wege
```

[Spielcode 3755a6a1d452](https://github.com/themakina/Bloom-Prosper/commit/3755a6a1d4523cc36da0125f6f49e100b75bd8ab2a7bf29f65f4d7c572af368c) · [Prüfstand adb27a16bc87](https://github.com/themakina/Bloom-Prosper/commit/adb27a16bc8743f3bbf9a7e58759d7f6b0822e4d6e1b33ad83f86e0c5e4cc73f) · [Hofwege auf Linux](https://github.com/themakina/Bloom-Prosper/blob/adb27a16bc8743f3bbf9a7e58759d7f6b0822e4d6e1b33ad83f86e0c5e4cc73f/docs/Weitental2/Tests31/Hofwege-Linux.txt)

Die Lage jedes Terrassenstücks nach dem Laden kontrollieren. Für die freie Gießfläche reichen 20 Liter für fünf volle Gaben mit zusammen 19 Litern. Beim Transport und der Ernte Lohn, Gewicht und Verfügbarkeit getrennt von der Anzeige bilanzieren.

```bash
bash native/Tools/einzelnachweis.sh . Hofwege-Linux.txt "Hof und Fachmarkt, Einzelmöbel, Wasser, Verträge und Gedächtnis. Linux ohne Bildausgabe. Persönliche und Windows-Abnahme getrennt." --enterprise --preisschutz --mind --tal-mind --tal-kauf --tal-betrieb --regeln --tal-regeln --wege
```

Die Protokolle enthalten wiederkehrende Prüfungen desselben Spiels. Ihre Fallzahlen sind nicht additiv. Bedienung durch unabhängige Spieler, Geräteleistung, die Wirkung von Licht und Material auf dem Zielgerät und die Offline-Einrichtung eines Windows-Modells bleiben gesonderte Abnahmen.

## Warum-Fragen zum Betrieb

[Spielcode 3287bd96b23f](https://github.com/themakina/Bloom-Prosper/commit/3287bd96b23fc44c24856f85537fd751076e54bc38bbd02d08f08d147f73a7da) · [Prüfstand d163601a019f](https://github.com/themakina/Bloom-Prosper/commit/d163601a019f1a3c75d43bb6858df7d2bfbd13b5778599a65f01317c21a9f42e) · [Vollständiger Prüflauf unter Linux](Tests31/Warumfragen-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Warumfragen-Linux.txt 'Warum-Fragen zum Betrieb unter Hofbuch → Übersicht → Ursachen → Betrieb: acht Fragen zu Ergebnis, Warenwert, Kundschaft, Personal, Bewässerung, Liefervertrag, Lager und Kühlstrom, jede Summe auf den Cent wie die Rechnung des Kerns, Sprünge mit Rückweg, Spielstand unverändert (BP-091.08). Offen: KI-Entscheidungen, Windows, persönliche Abnahme.'
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --ursachen
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-ursachen
```

**Im Kern.** Die [Kernprobe](../../native/TalTests/QuestionTests.cs) stellt auf zehn Höfen alle acht Fragen für 7 und 28 Tage und für jede Auswahl. Jede Antwort muss auf den Cent aufgehen und dem Wert der Rechnung ihres Bereichs gleichen: Ergebnis des Hofbuchs, Marktpreis, Ausgaben der Haushalte im Haushaltsbuch, freie Aufträge, Wasserbilanz, Vertragssaldo, freie Plätze und Kühlstrom. Ein Hof verkauft 30 Tage lang täglich, sodass das Ergebnis gegen den Zeitraum davor steigt und sinkt. Ein Haushalt wird nach acht Kauftagen mit Premiumware Stammkunde, nach elf Tagen ohne Einkauf ruht seine Stufe, die Kundschaft meldet den Rückgang gegen die Woche davor, und eine abgesagte Übergabe erscheint mit 2 Vertrauen Abzug. Tomke steht ohne Zuständigkeit, bei zurückgehaltenem Gießen und ohne Selbstständigkeit still und arbeitet danach. Kühlzellen zeigen Grundlast, Last je Stück, Kühlstufe und Solardach, dazu den Stillstand bei leerer Kasse und zu kleinem Limit. Der Liefervertrag steht ohne Ware, mit Ware für den ersten Abend und vollständig gedeckt da. Vor und nach den Fragen ist der gespeicherte Spielstand byteweise gleich, nach dem Laden sind die Antworten gleich.

**Im Spiel.** Die [Clientprobe](../../native/Tal/QuestionChecks.cs) öffnet Hofbuch → Übersicht → Ursachen → Betrieb, wählt jede Frage und vergleicht sie mit dem Kern. Sie wechselt auf 28 Tage, springt ins Ergebnis, zur zweiten Ware im Handel, ins Haushaltsbuch des Haushalts in der zweiten Zeile der Kundschaft, in die Vorräte und in die Kühltechnik und kehrt jeweils mit „Zurück zur Frage“ zu Frage, Ware, Zeitraum und Zeile zurück. Tomke ohne Zuständigkeit führt zu ihrer Zuständigkeit im Team, die Zeile zum trockenen Beet, die Bewässerung zur Gießkanne und die Kundschaft zum Wohnhaus. Beim nächsten Öffnen bleibt die Frage gemerkt. Fragen und Sprünge ändern den Spielstand nicht. Alle Bedienflächen liegen ohne Überlagerung im Bild.

Persönliche Abnahme und die Prüfung unter Windows fehlen.

## Hofübergabe mit Bilanz und Chronik

[Spielcode 7c0f1bf41dc2](https://github.com/themakina/Bloom-Prosper/commit/7c0f1bf41dc2ea1c85dd297c9a58b5fb28d7ef842046dd13231396265e25afc7) · [Prüfstand ef3900a82f0f](https://github.com/themakina/Bloom-Prosper/commit/ef3900a82f0f0e96bd89aad44fde59b248518f84e0e2e4a993ea2b721610647c) · [Vollständiger Prüflauf unter Linux](Tests31/Hofuebergabe-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Hofuebergabe-Linux.txt 'Hofübergabe mit Vorschau, Übergabebilanz und Chronik unter Linux. Windows und persönliche Abnahme offen.' --enterprise --tal-betrieb
```

**Sperren ohne Wirkung.** Der [Kern](../../native/TalTests/TakeoverTests.cs) ruft auf Hof 263 die Vorschau unter **Hofkasse → Kassenstand → Hofübergabe** mit acht gesperrten Eingaben auf: leer, nur Leerzeichen, der eigene Name in Kleinschreibung, Mira, der Vorname einer Bewerbung in Großschreibung, der Ortsname, 23 Zeichen und ein Steuerzeichen. Jede nennt ihren Grund, die Bestätigung nennt denselben. Die Vorschau ändert keinen Byte des Spielstands. Nach einem Hackauftrag und nach einer Nacht lehnt die Bestätigung die alte Vorschau ab. Eine Vorschau aus der Zeit vor dem Laden gehört zu einer anderen Hofinstanz und wird ebenfalls abgelehnt.

**Bestätigung und Chronik.** Auf Hof 263 bestätigt der Kern an Tag 3 „ Jale “ als Bäuerin. Name und Figur wechseln, die Kasse bleibt bei 32,00 €. Außer Name, Figur und der Liste der Übergaben bleibt der Spielstand gleich. Der Eintrag nennt Tag 3, beide Personen, Vermögen 62,00 €, Schulden 0,00 € und Kasse 32,00 €. Eine zweite Bestätigung derselben Vorschau und eine zweite Übergabe am selben Tag werden abgelehnt. Die Chronik zeigt „Hofübergabe an Jale“, die Suche findet beide Personen, die Gründungszeile nennt weiter die erste Leitung. An Tag 4 macht eine Buchung von Mira an festen Tagen die Vorschau ungültig. Danach übernimmt die erste Leitung den Hof als Bauer zurück, nach dem Laden stehen zwei Übergaben in der Chronik.

**Spielstand.** Elf manipulierte Übergaben verhindern das Speichern: Tag nach heute, Tag 0, leerer Name, dieselbe Person auf beiden Seiten, Leerzeichen am Namensanfang, 23 Zeichen, negatives Vermögen, Schulden von 200,01 €, ein Bruchteil eines Cents, zwei Übergaben am selben Tag und eine leere Liste. Die echte Übergabe lädt danach unverändert.

**Ausgebauter Hof.** Auf Hof 783 mit 800 € stehen ein Hühnerstall mit Huhn, ein Erbsenbeet mit Liefervertrag, eine Teilzeitkraft mit Tagesplanung, Mira an festen Tagen, eine Betriebsregel, ein Kredit über 25 €, die Ernteversicherung und drei Radieschen im Lager. Die Gegenüberstellung nennt alles davon. Nach der Übergabe an Jale ist der Spielstand bis auf Name und Figur gleich, und ein Zwilling ohne Übergabe bleibt über drei Nächte gleich. Die [Clientprobe](../../native/Tal/TakeoverChecks.cs) bedient denselben Weg mit Sperren, **Nicht übergeben**, Laden vor der Bestätigung und Bestätigung als Bauer. Nach dem Laden führt die Hofsuche mit „Nachfolge“ zur leeren Seite. Der 22 Zeichen lange Name „Johanna-Friederike Ost“ passt auf diesem Hof ohne Kürzung in die Tabelle und in die Chronikzeile.

Zur gezielten Wiederholung nach den regulären Builds:

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --hofuebergabe
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-uebergabe
```

Die Gegenüberstellung wurde lokal in der OpenGL-Softwaredarstellung angesehen. Windows, große Schrift, Tastaturbedienung und die persönliche Abnahme bleiben offen.

## Arbeitstöne, Brunnen und Windpfeifen

[Spielcode b06dc29d4055](https://github.com/themakina/Bloom-Prosper/commit/b06dc29d405517f1322aabfbb50aac55d3368db44a5a4763d6d3ba9f2bfffb6b) · [Prüfstand c2c0f04dba3c](https://github.com/themakina/Bloom-Prosper/commit/c2c0f04dba3c989bac35890ade1c59fa8199e2792baeb59f5d21790ad012bd1b) · [Vollständiger Prüflauf unter Linux](Tests31/Arbeitstoene-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Arbeitstoene-Linux.txt 'Eigene Arbeitstöne für Düngen, Jäten, Pflanzen entfernen, Montieren und Demontieren, Brunnenplätschern und Windpfeifen in Düsen unter Linux. Hörprobe unter Windows offen.'
```

**Arbeitstöne.** Im [Kern](../../native/TalTests/SoundTests.cs) jeden der 39 Klänge zweimal berechnen und vergleichen. Beim Kompost muss nach dem Aufprall zwischen 60 und 140 Hz mehr als zehnmal so viel Energie liegen wie beim Schöpfen davor. Die Ratsche beim Montieren und Demontieren muss zwischen 3,3 und 4,3 kHz mehr als viermal so viel Energie haben wie zwischen 150 und 450 Hz. [Im Spiel](../../native/Tal/SoundChecks.cs) arbeitet die Figur ohne Buchung je einmal Düngen, Jäten, Pflanzen entfernen sowie Montieren und Demontieren am Schuppen durch. Düngen und Jäten klingen je einmal, die drei übrigen Arbeiten zweimal. Laubton und Pflasterschlag dürfen dabei nicht mehr erklingen.

**Brunnen.** Im Kern holt eine Person aus dem Dorf im Schaugarten Wasser am Hofbrunnen. Zur Hälfte der Arbeit plätschert es am Brunnen deutlich, in 9 m Abstand leiser, in 30 m nicht mehr. Beim Ansetzen und nach dem Abstellen bleibt es still, beim Aufbereiten plätschert es ebenso, bei leerem Brunnen nie. Im Spiel setzt das Plätschern beim Kannefüllen der Figur binnen einer halben Sekunde ein und verklingt nach dem Strahl. Zwischen 40 und 90 Hz hat der Klang weniger als ein Zehntel der Energie seines Strahls bei 1 bis 1,5 kHz, er brummt also nicht.

**Windpfeifen.** Im Kern an einem Sturmtag des Schaugartens alle Düsen der Windkarte suchen. An der stärksten pfeift es deutlich, an der von allen Düsen am weitesten entfernten Stelle nicht. Der Pfeifklang hat um 730 Hz mehr als dreißigmal so viel Energie wie um 400 Hz und um 2,65 kHz. Bei frischem Wind pfeift es leiser oder gar nicht, an einem ruhigen Sonnentag nirgends. Im Spiel über der stärksten Düse das Pfeifen höher als den Grundton hören, an einem stillen Sonnentag nicht. Die Zahl der Orte mit eigenem Strahler steigt von 13 auf 15, alle ohne Entfernungsfilter der Engine.

Die Proben prüfen Auslöser, Ort, Pegel und Tonlage. Niemand hat die sechs neuen Geräusche bisher angehört. Die Hörprobe unter Windows mit Lautsprechern und Kopfhörern und der zeitliche Abgleich mit der sichtbaren Figur bleiben offen.

## Wetterstation und Talprognose

[Spielcode c10eedc17c00](https://github.com/themakina/Bloom-Prosper/commit/c10eedc17c00f3d9ae3164f9f88047633df47ae520e987f7c1d5530b15f1b711) · [Prüfstand fd970dc6faa2](https://github.com/themakina/Bloom-Prosper/commit/fd970dc6faa2545a2d6c038aa7d942ef6fee4758e8dfbbdca318f71379d481c6) · [Vollständiger Prüflauf unter Linux](Tests31/Wetterstation-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Wetterstation-Linux.txt 'Wetterstation und Talprognose für morgen unter Linux, Windows offen.'
```

**Talprognose.** Der [Kern](../../native/TalTests/StationTests.cs) rechnet auf vier Höfen je ein Jahr lang die Ansage für morgen. Am nächsten Morgen muss dieselbe Zahl als Ansage für heute erscheinen. Die Ansage liegt höchstens anderthalb Grad neben der Luft des offenen Tals und weicht an mehr als einem Viertel der Tage wirklich ab. Ohne Kauf entsteht kein Speicherteil. Kurzlauf: `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --wetterstation`.

**Kauf und Messung.** Ohne Geld nennt das Angebot den fehlenden Betrag und bucht nichts, am Markt gibt es keinen Standort. Der Kauf am Landhaus bucht 58,00 € einmal unter Ausrüstung und legt das Gerät im Anlagenbuch an. Ein Doppelklick bucht nicht noch einmal. Danach misst die Station an 26 Abenden. Jeder Eintrag nennt die Ansage vom Vorabend und dieselbe Hoftemperatur wie die Hitzekette. Ein späterer Wechsel von Wetter oder Ansage ändert keinen Eintrag. Das Umstellen ans Beet ist kostenlos und beginnt dort eine eigene Rückschau. Wird das Beet entfernt, steht die Station am nächsten Abend wieder am Landhaus. Nach dem Laden sind die Speicherbytes gleich, vier falsche Speicherteile lehnt das Laden ab. Die [Probe gegen Preismanipulation](../../native/TalTests/PriceGuard.cs) führt Angebot, Kauf und ein Angebot über Mitternacht mit.

**Bedienung.** Im [Spiel](../../native/Tal/SkyChecks.cs) führt „Wetter morgen“ in der Hofübersicht zum Fenster **Wetterstation**. Ohne Geld bleibt der Kauf gesperrt, das Ansehen ändert den Spielstand nicht. Mit Geld bucht „Hier aufstellen“ einmal 58,00 €. „Nächste“ und „Vorige“ wählen ein neues Beet, „Zeigen“ führt die Kamera hin, „Hierher umstellen“ kostet nichts. Nach drei Abenden zeigt die Rückschau zwei Messungen und noch keine Ortsangabe. „Zum Talboten“ zeigt dort genau eine Zeile „Morgen · … °C“. Die Hofsuche findet „Wetterstation“. Der [Formatlauf](../../native/Tal/FaceChecks.cs) prüft das Fenster bei drei Fenstergrößen und drei Schriftgrößen ohne Kürzung und Überlagerung. Kurzlauf: `--tal-check --tal-wetterstation`.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Unter Windows ist dieser Stand weder gebaut noch gestartet. Eine Spielwoche mit Station und einem Umzug ans Beet bleibt persönlich zu prüfen.

## Gartenmöbel, Schatten und Windlast

[Spielcode 44c06e574344](https://github.com/themakina/Bloom-Prosper/commit/44c06e57434449ec4148584b9488762220e7c2f8e0c0229a5fe158ed2e286fbb) · [Prüfstand ca58da80af2b](https://github.com/themakina/Bloom-Prosper/commit/ca58da80af2bf1ca96d7e3d25873f7ed90a12e58781a8ade50298fe00c6f3b80) · [Vollständiger Prüflauf unter Linux](Tests31/Gartenwind-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Gartenwind-Linux.txt 'Einzeln nutzbare Gartenmöbel, Schirmfaltung, Licht und Windlast unter Linux. Persönliche Abnahme offen.' --wege --preisschutz --tal-rueckwege --tal-betrieb
```

**Frei stellen und benutzen.** Den benannten Stuhl anklicken, über einen Weg ziehen, den Sperrgrund prüfen und abbrechen. Auf der Wiese eine Lage bei 14° bestätigen, dann auf 23° versetzen. Die Hofsuche muss den einen gültigen Standort liefern. Dieselbe Lasur von der Terrasse auf die Wiese übertragen und vor der Bezahlung abbrechen. Kasse, Standort und beide Sitzfarben mit dem Ausgangszustand vergleichen. Den Stuhl benutzen, auf dem Weg und während der Pause laden. Einen zweiten Stuhl so stellen, dass beide denselben Antritt haben. Beiden denselben Namen geben. Links-, Rechts- und Doppelklick bei 100 und 120 % Schrift prüfen. Für die Formatprobe `--tal-check --tal-welt --tal-stuhl --tal-format=1280x720` und anschließend `--tal-check --tal-welt --tal-stuhl --tal-format=3840x2160` verwenden. Ein Tausch der Standorte in einem gespeicherten laufenden Auftrag muss abgelehnt werden. Nach dem Aufstehen bleibt der Rückweg frei. Ein ausgelagertes Stück darf weder noch einmal gekauft werden noch eine fremde Anlage im Betriebsbuch ersetzen.

**Spielstände aus zwei Quellständen.** Die zusätzliche lokale Kernprobe unter Linux verwendet `release-1.4.0.0` (`0403f893ba77`) und `393ac00e9532` mit .NET 11. Jeweils Hof 263 mit 500 € anlegen, die Terrasse bei (3, −4) mit Richtung 1 kaufen und 40 Müdigkeit einstellen. Pro Quellstand ergeben sich 32 Fälle aus vier Entscheidungen.

- Den linken oder rechten Stuhl als bevorzugten Sitz wählen.
- Die Ausgangsfarben behalten oder die Sitzfläche mit RGB `#275285` und den Schirmstoff mit `#763A21` streichen.
- Die Terrasse stehen lassen oder nach (5, −3) verschieben und auf 22° drehen.
- Vor der Pause, direkt nach dem Auftrag, nach einem Aufruf von `Advance(0.1)` oder bei laufender Sitzpause mit mindestens drei Arbeitseinheiten speichern.

Die 64 Dateien ließen sich im geprüften Spielcode laden. Beide Quellstände erzeugten je Fall bytegleiche Dateien, also insgesamt 32 unterschiedliche Spielstände. Standort, Farbwerte, Auftragsziel, Sitzwahl, Kasse und leerer Warenbestand stimmten mit dem erneuten Laden im Ursprungskern überein. Bei aktiver Pause blieb der reservierte Stuhl gesperrt. Anschließend die Figur am Stuhl ankommen lassen, die Pause abbrechen, den Stuhl und den Schirm frei aufstellen, den Schirm schließen und erneut laden. Nach dem Öffnen und der Rückkehr beider Stücke an den Tisch entsprachen Terrasse, Anzahl der Objekte und Kasse dem Zustand vor dem Umstellen. Diese Zusatzprobe betrifft den Spielkern. Das verknüpfte Standardprotokoll und die persönliche Windows-Abnahme werden getrennt geführt.

**Dach und Zugang.** Der Mast braucht einen freien Standplatz. Um zwei geöffnete Dächer mit je 1,218 m Radius zu trennen, reichen auf der gemeinsamen Achse 2,43 m Abstand nicht aus. 2,44 m sind ausreichend. Leuchte, Schuppen und zweites Dach in beiden Baurichtungen prüfen. Der Öffnungsraum bleibt beim Zuklappen reserviert. Der Stuhl darf unter dem Schirm stehen. Die eigene Tischgruppe ist erst nach der Rückkehr aller zugehörigen Stücke abbaubar. Bei 37° den überstehenden Saum treffen, den Schirm neu gestalten, fünf Bahnen mit 350 ml für 3,78 € bezahlen und die Farbe nach Laden am Tisch vergleichen.

**Licht.** Zwei Radieschenbeete bei gleichem Sonnenstand vergleichen. Prüfen, wie sich Ortswechsel, eine Drehung um 18°, tiefes Licht unter dem Saum und die schmalere gefaltete Form auswirken. Der freie Schirm verwendet die Stoffform und den Saum für die Schnittprüfung. Am Tisch bleibt für das offene Dach die vorhandene Klimaberechnung der Terrasse erhalten. Ohne offenes Dach wird die Höhe der verbliebenen Möbel berücksichtigt. Ein Gegenstand am Rand einer bereits von einem Baum berührten Meterzelle darf dessen Windschutz nicht löschen. Bei Pflaster und Teich bleibt die Bodenwirkung wirksam.

**Wind.** Das Spielmodell verwendet die örtliche Böe auf Masthöhe in m/s und den Staudruck `q = 0,5 · ρ · v²` mit einer angenommenen Luftdichte von 1,225 kg/m³. Horizontale Kraft und Kippmoment ergeben sich aus `F = q · cW · A` und `M = F · h`. Die angenommene seitliche Angriffsfläche ist kleiner als die von oben sichtbare Dachfläche.

| Stellung bei 10 m/s | Widerstandsbeiwert | Fläche | Hebel | Kraft | Kippmoment |
|---|---:|---:|---:|---:|---:|
| Offen | 1,2 | 0,7308 m² | 2,08 m | 53,71 N | 111,72 Nm |
| Gefaltet | 0,8 | 0,44 m² | 1,48 m | 21,56 N | 31,91 Nm |

Bei 5 m/s muss für dieselbe Stellung jeweils ein Viertel der Kraft und des Moments entstehen. Der Modellvergleich nimmt 40 kg Ballast und 32 cm Hebelarm an. Damit ergeben sich `40 · 9,81 · 0,32 = 125,568 Nm`. Die Probe vergleicht bei geöffnetem Schirm 10,60 m/s und 10,61 m/s vor der Rundung. Das Spiel empfiehlt das Schließen erst im zweiten Fall. Der Schirm ändert seine Stellung nur auf Befehl. Die Strömung hängt von Wetter, Tageszeit und Hindernissen ab. Die Schirmkarte verwendet die aktuelle örtliche Böe, während die Pflanzenmechanik ihre eigene Tagesauswertung beibehält. Die Berechnung dient als Spielhilfe. Die Werte sind keine Sicherheitsgrenzen für echte Schirme. Auftrieb, Umkippen, Materialbruch und Beschädigungen sind hier nicht simuliert.

**Mast und Gelände.** Die Messung ignoriert die eigene Abschirmung in 16 Windrichtungen. Die Standortkarte zeigt unter Glas die tatsächliche Dämpfung an. Im Schuppen müssen fünf Prozent von Windgeschwindigkeit und Böe messbar bleiben, obwohl sich kein Laub oder Staub mitbewegt. Bei einem schräg stehenden Schuppen die Böe außen am Mast und den Schutz im Innenraum innerhalb derselben Meterzelle unterscheiden. Den Wind einmal vom Schuppen und einmal von der freien Seite kommen lassen. Nach dem Laden wiederholen. An neun Sonnenpositionen je Tag wird das Licht an der Zellmitte geprüft. Die geometrische Schattenprobe reicht 19 m weit. Mast und Streben haben keinen eigenen Klimaschatten. Je nach Sonnenhöhe kann der gerenderte Schatten abweichen. Bei tief stehender Sonne kann ein Punkt unter dem offenen Saum Licht bekommen und nach dem Zuklappen im Schatten des zusammengelegten Stoffs liegen. Die Platzprüfung verwendet den reservierten Grundriss und die Dachreichweite. Ein gebäudeweises Abtasten der Dachhöhe auf unebenem Gelände erfolgt nicht.

Zur gezielten Wiederholung nach den regulären Builds laufen `--lasur`, `--habitat` und `--enterprise` jeweils einzeln über `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll`. Für die Möbelkarten dient der folgende Aufruf. Die Diagnosebilder bleiben lokal. Eine persönliche Sicht-, Bedien- und Leistungskontrolle auf dem Zielgerät bleibt offen.

```bash
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-welt --tal-stuhl
```

## Möbel auswählen und Bauvorschau ziehen

[Spielcode c3997cff78e1](https://github.com/themakina/Bloom-Prosper/commit/c3997cff78e122d5d4c162e7bac92870726b9b15a72d7262b2a3988f9017a131) · [Prüfstand 8f27bc26750d](https://github.com/themakina/Bloom-Prosper/commit/8f27bc26750d72b939be2f2293d0000651e5189855c24cc7b91c66110ebb9134) · [Vollständiger Prüflauf unter Linux](Tests31/Greifpunkt-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Greifpunkt-Linux.txt 'Griff beim freien Versetzen, eigene Möbelkarten und Sitzwahl unter Linux. Persönliche Abnahme offen.' --wege --preisschutz --tal-rueckwege --tal-betrieb --logik-personal
```

**Einzelstück.** Die Sitzfläche oder Lehne jedes Stuhls sowie Mast und Rand des Schirms direkt treffen. Die Karte muss zum getroffenen Möbel passen. Bei 120 % Schrift beide Stühle gleich benennen und nacheinander über die Hofsuche aufrufen. Bei geöffneter Gestaltung eine Sitzfarbe mit der Pipette aufnehmen, „Ziel wählen“ drücken und den anderen Stuhl anklicken. Zum Übertragen dasselbe Teil wählen. Abbrechen, den vorherigen Stoff und die Lasur prüfen und zum Terrassenboden zurückkehren. Die Karte, das bezahlte Material und die Vorschau getrennt prüfen.

**Sitzen.** Einen Pausenplatz vorgeben. Die andere Sitzfläche anklicken und „Hier sitzen“ wählen. Vor und nach Regen, bei voller Erholung, Doppelklick und Abbruch die tatsächlich belegte Sitzfläche und den Weg prüfen. Unterwegs und im Sitzen speichern, laden und die Körperhaltung kontrollieren. Die nächste reguläre Pause verwendet wieder die Vorgabe. Ein alter Sitzauftrag ohne Einzelwahl muss dieselbe Bedeutung behalten.

**Ziehen.** Elf frei stellbare Objektarten an je sechs Positionen, neun Strecken aus Kies, Pflaster und Holzzaun, Hausgrenze und Hofleuchte prüfen. Eine genau berührte Kante und 1 cm Überschneidung unterscheiden. Die Leuchte auf 40 cm erhöhtem Boden aus zwei Kamerawinkeln greifen. Zugriff über die Kühltechnik und den Aufbau des gedrehten Schuppens mit 40 Plätzen prüfen. Fensterwechsel im Test simulieren, bei einem laufenden Zug sowie vor der Freigabe. Die Tastatur darf nach dem Abbruch keinen unsichtbaren Auftrag bestätigen. Auch der Rückweg aus der Sitzplatzgestaltung erhält den Entwurf bei 17 Grad. Beim freien Zaun bleibt ein einzelnes Teilstück gegen Umwandlung in einen Meterzaun gesperrt. Das Verschieben einer vollständigen Freihandlinie bleibt offen.

Diese Proben verwenden die Spielbefehle und die Godot-Oberfläche mit synthetischen Eingaben. Persönliche Prüfung mit Maus, Touchpad und echtem Fensterwechsel bleibt offen.

## Standort und Auswahl

[Spielcode 3cd6b3e214a2](https://github.com/themakina/Bloom-Prosper/commit/3cd6b3e214a231cd274229b771824744da38b5a751d90e71432b5f83742e3942) · [Prüfstand ff1f68208cbf](https://github.com/themakina/Bloom-Prosper/commit/ff1f68208cbfdf671bfe6a25514624c85f719466b0f60215c6e53067f451f3cd) · [Gemeinsamer Prüflauf mit Saat und Ernte](Tests31/SaatundErnte-Linux.txt) · [Startbefehl](#absatz-und-teilernte)

**Schuppen wechseln.** Im [Kühlraum](../../native/Tal/ColdWindow.cs) zwei Schuppen wählen. Nur im zweiten ist eine Kühlzelle in Betrieb. Bei Stufe 2 und 87 Cent Tageslimit zum ersten wechseln und unmittelbar den vorigen Regler ändern. Auch ein Reiterwechsel, ein neu geladener Hof und der Wechsel vom Stufenvergleich dürfen keine Eingaben der alten Ansicht übernehmen. Mit ausreichend Geld einen verspäteten Dachkauf prüfen. Die [Bedienprobe](../../native/Tal/FreightChecks.cs) kontrolliert vor und nach dem Wechsel Kasse, Einbau, Grenzen und Zustand der Ware. Rückbau abbrechen, zur Hofkasse und zurück wechseln. Bei fehlendem Standort führt `BuildShed()` zur freien Schuppenvorschau mit `StartBuilding("shed")` und `RefreshSite()`.

**Handelsauswahl.** Im [Spiel](../../native/Tal/EnterpriseChecks.cs) vom zweiten Hofstand aus Preise und Anfrage prüfen. Der Entwurf für einen Apfel zu 3,50 € und die Auswahl von fünf Saatportionen bleiben erhalten. Acht Stück reduzieren sich mit Miras Korb auf sechs, nach Sperrung zweier Chargen auf drei. Über ein Erbsenbeet ohne freie Ware zu Preisen und Vertrag gehen. Nach dem Rückweg bleiben Menge null und der Erbsenhinweis sichtbar, bis der Spieler selbst Äpfel wählt. Die Vorschau bucht nichts. Persönliche Prüfung offen.

## Absatz und Teilernte

[Spielcode 3cd6b3e214a2](https://github.com/themakina/Bloom-Prosper/commit/3cd6b3e214a231cd274229b771824744da38b5a751d90e71432b5f83742e3942) · [Prüfstand ff1f68208cbf](https://github.com/themakina/Bloom-Prosper/commit/ff1f68208cbfdf671bfe6a25514624c85f719466b0f60215c6e53067f451f3cd) · [Vollständiger Lauf unter Linux](Tests31/SaatundErnte-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . SaatundErnte-Linux.txt 'Absatz, Menge, Teilernte, Kreuzungsentscheidung und Rückwege unter Linux. Persönliche Abnahme offen.' --enterprise --preisschutz --preiswege --regeln --tal-kauf --tal-rueckwege --tal-betrieb --logik-personal
```

**Saatplan.** Im [Kern](../../native/TalTests/DealTests.cs) drei Erbsen aus zwei Güteklassen und eine Möhre bereitstellen. Eine Erbse ins Kühllager bringen, zwei verkaufen. Während des Transports darf das Stück an keinem Lagerort als frei erscheinen. Nach dem Verkauf sind eine Erbse gekühlt und zwei in den Dorfvorräten. Den ersten Stückpreis vor und nach dem Verkauf, die Staffel und den gebuchten Erlös prüfen. Künftige Preise und Zahlung bleiben offen.

**Verkaufswege.** [Im Spiel](../../native/Tal/ShopChecks.cs) mit sechs geplanten Erbsen und vier für den Vertrag benötigten beginnen. Nach einem Rodungsauftrag für ein anderes Beet sind alle sechs nötig. Nach dem Abbruch bleiben wieder zwei offen. Ein Radieschen zur Anfrage über zwei Stück mit passender Güte und passendem Termin prüfen. Vorhandene freie Ware, regulären Marktverkauf und Vertragsbedarf getrennt betrachten. Bei 120 % Schrift Vor- und Rückweg ohne Buchung prüfen.

**Abbruch einer Frischernte.** Bei einer [bestäubten Erbse](../../native/TalTests/BreedingTests.cs) zuerst vor dem Pflücken abbrechen. Beim zweiten Versuch vier von zehn ernten, abbrechen und laden. Sechs bleiben als Frischware, die Saatoption entfällt auch nach zwei Nächten. Die Morgenrunde kann die verbleibende Ernte einplanen. [Am Beet](../../native/Tal/BreedingChecks.cs) eine weitere Teilernte aus Handelssaat mit 120 % Schrift auf den verbleibenden Bedienweg prüfen. Persönliche Abnahme offen.

## Einzelne Stühle am Tisch

[Spielcode 88cd2b279999](https://github.com/themakina/Bloom-Prosper/commit/88cd2b279999c472aebd68245f87aaf2b830426b149a5814cf081245fa7df932) · [Prüfstand c7b5dadeb4e2](https://github.com/themakina/Bloom-Prosper/commit/c7b5dadeb4e272acd7ca27bf15b536cc141576833ce87c7c344c6bcf4ceeaed3) · [Vollständiger Lauf unter Linux](Tests31/Terrassendetails-Linux.txt) · [Gemeinsamer Aufruf für die Terrasse](#stoffmuster-am-sonnenschirm)

**Stellung und Zugang.** Der [Kern](../../native/TalCore/ChairPlacement.cs) prüft in Tischkoordinaten den Stuhl, den Fußraum und den Einstieg. Bei gedrehter Terrasse den Klick mit −907 mm quer und 103 mm Tiefe prüfen. Ein gesperrtes Ziel darf nicht an den nächstgelegenen Rand springen. Auf der linken Seite −900 mm quer, 100 mm Tiefe und 90° eingeben. Rechts 900 mm, 100 mm und −90° am Kübel ablehnen. Bei 820 mm quer müssen Sitz und Zugang frei sein. Bei geänderten Voraussetzungen das frühere Angebot erneut prüfen. Durch Umstellen, Rückstellung und Doppelklick darf keine Buchung entstehen.

**Spielprobe.** Bei 120 % Schrift über [Regler und Zahlenfeld](../../native/Tal/ChairChecks.cs) eine Position verwerfen, dann beide Stühle getrennt aufstellen. Stellung und Blickrichtung anhand des Modells prüfen. Die Figur hinsetzen, die Pause laden und das Aufstehen kontrollieren. Solange ein Stuhl besetzt ist, auf dem anderen Platz eine Änderung prüfen. Kennzeichen und Farben bei Drehung und Rückstellung vergleichen. Persönliche Abnahme und frei stehende Möbel außerhalb der Terrasse bleiben offen.

## Kennzeichen am Hof

[Spielcode 88cd2b279999](https://github.com/themakina/Bloom-Prosper/commit/88cd2b279999c472aebd68245f87aaf2b830426b149a5814cf081245fa7df932) · [Prüfstand c7b5dadeb4e2](https://github.com/themakina/Bloom-Prosper/commit/c7b5dadeb4e272acd7ca27bf15b536cc141576833ce87c7c344c6bcf4ceeaed3) · [Vollständiger Lauf unter Linux](Tests31/Terrassendetails-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Terrassendetails-Linux.txt 'Individuelle Sitzpositionen, Kennzeichen, Schirmstoff, Vorlagen und Rückwege unter Linux. Persönliche Abnahme offen.' --wege --preisschutz --tal-regen --tal-rueckwege --regen --regeln --tal-betrieb --logik-personal
```

**Suchen und Ändern.** Im [Clienttest](../../native/Tal/ChairChecks.cs) bei 120 % Schrift beide Stühle gleich benennen. Auf derselben Terrasse Schirm und Gesamtobjekt getrennt kennzeichnen. Beim Schreiben J und Esc prüfen, einen Entwurf verwerfen, speichern und laden. Den Schirm über die Objektkarte öffnen und den zweiten Stuhl über die Suche umbenennen. Den Namen wieder entfernen. Der erste Stuhl, Schirm, Terrasse, Vorlage, Kosten und Einnahmen bleiben unverändert.

**Speicherstand und Rücknahme.** In den [Kernproben](../../native/TalTests/HouseFinishTests.cs) alte Höfe, fremdes Eigentum, überholte Angaben, ungültige Zeichen, Versetzen und Abbau prüfen. Bei [zwei Beetteilen](../../native/TalTests/ShapeTests.cs) bleibt nach dem Vereinen der Name des ursprünglichen Beets. Bei einer [Rücknahme](../../native/TalTests/LinearBuildTests.cs) bleiben die schon vorhandenen Wegstücke benannt. Das freie Versetzen einzelner Stühle über den Terrassenrand hinaus und die persönliche Bedienprobe stehen aus.

## Stoffmuster am Sonnenschirm

[Spielcode 88cd2b279999](https://github.com/themakina/Bloom-Prosper/commit/88cd2b279999c472aebd68245f87aaf2b830426b149a5814cf081245fa7df932) · [Prüfstand c7b5dadeb4e2](https://github.com/themakina/Bloom-Prosper/commit/c7b5dadeb4e272acd7ca27bf15b536cc141576833ce87c7c344c6bcf4ceeaed3) · [Vollständiger Lauf unter Linux](Tests31/Terrassendetails-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Terrassendetails-Linux.txt 'Individuelle Sitzpositionen, Kennzeichen, Schirmstoff, Vorlagen und Rückwege unter Linux. Persönliche Abnahme offen.' --wege --preisschutz --tal-regen --tal-rueckwege --regen --regeln --tal-betrieb --logik-personal
```

**Fläche und Geld.** Die [Kernprobe](../../native/TalTests/ChairFinishTests.cs) vergleicht 48 Ausgangsentwürfe mit jeweils 48 Zielen. Drei Muster und je vier mögliche Werte für beide Farben ergeben 2.304 Vergleiche. Pro sichtbar veränderter Bahn sind 0,56 m² mit 70 ml Farbe anzusetzen. Die Rundung erfolgt auf dem gesamten Auftrag. Übernahme, fehlendes Geld, veraltete Angebote, doppelte Freigabe und ungültige Vorlagen prüfen.

**Zwei Terrassen.** Im [Godot-Lauf](../../native/Tal/ChairChecks.cs) bei 120 % Schrift beide Farben wechseln, ein Muster speichern, die Vorschau abbrechen und die Vorlage nach dem Laden am anderen Tisch aufrufen. Je Bahn die 28 Dreiecke der Bespannung und acht am Volant vergleichen. Die drei Aufträge für fünf, vier und zehn Bahnen ergeben zusammen 14,36 €. Die Kosten betreffen genau die freigegebenen Bahnen. Mast und Stühle bleiben unverändert. Persönliche Sichtprüfung auf dem Zielgerät offen.

## Sortenwunsch am Gasthaus

[Spielcode 0682dff3cf8a](https://github.com/themakina/Bloom-Prosper/commit/0682dff3cf8ad08e5b04044f5e8eb81974fff476ffad950b3cc3afd0dd66d7b5) · [Prüfstand dfe061b02a73](https://github.com/themakina/Bloom-Prosper/commit/dfe061b02a73be5fb938219c67d24f4627113ea75606c8deb75feb4856477b42) · [Vollständiger Lauf unter Linux](Tests31/Sortenwunsch-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sortenwunsch-Linux.txt 'Wiederanbau für das Gasthaus, Chargenbindung und Korbprüfung unter Linux. Persönliche Abnahme offen.' --wege --enterprise --preiswege --preisschutz --regeln --tal-betrieb --tal-rueckwege --logik-personal
```

**Eine Erbse im Folgejahr.** Die [Kernprobe](../../native/TalTests/ShowTests.cs) sät die in „Talgold“ umbenannte „Talperle“ erneut aus und erntet sie. Bei sieben Tagen je Saison zählt eine bezahlte Abgabe an Tag 42 noch für den Wunsch, an Tag 43 bleibt sie ein gewöhnlicher Verkauf. Eine zu knappe Käuferkasse oder eine überschrittene Buchungsgrenze lässt den Wunsch offen. Nach Laden bleiben beide ursprünglichen Liefertage und der Name auf der Speisekarte erhalten.

**Chargenwechsel.** Beim Abgleich von BP-115.03 und BP-066.07 erhielt die falsche Linie bei absichtlich vertauschten Chargendaten einen Liefertag. Der Preis von 10,83 € unterschied die Erbsen nicht. Die Gegenprobe ändert bei gleicher Kennung und gleichem Preis nur die Sorte. Die alte Vorschau ist danach unwirksam. Vor und nach dem Beladen hält die Fahrt an, eine bereits geladene Erbse kommt zurück. Das Laden des widersprüchlichen Stands wird abgelehnt. Alte Ladescheine ohne Sortenangaben bleiben gültig. Ein gemeinsames Entfernen aller Sortenangaben ist von diesem Altformat nicht zu unterscheiden.

**Spielprobe.** Bei 120 % Schrift vom Gericht zur freien Erbse wechseln. Mit zwei Chargen nur beim betroffenen Posten vor der gefährdeten Lieferfrist warnen. Ladeschein prüfen, manuell versenden und erneut laden. Der Wunsch ist nach einer bezahlten Erbse erfüllt. Die persönliche Kontrolle am Zielgerät steht aus.

## Wetter nach Welt-Seed

[Spielcode 889065fd090f](https://github.com/themakina/Bloom-Prosper/commit/889065fd090f073e2c69c82012d949d37b0aa045696cac53867eac8833219285) · [Prüfstand a8db00aceace](https://github.com/themakina/Bloom-Prosper/commit/a8db00aceace1c37ba4e261d1ab8149c25d4ab17b503a8032065e238145f13d3) · [Vollständiger Lauf unter Linux](Tests31/Weltwetter-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Weltwetter-Linux.txt 'Welt-Seed, Wetterwahl, Kalender, Nachladen und Langzeitvergleich unter Linux. Persönliche Abnahme offen.' --regen --tal-regen --tal-rueckwege --regeln --tal-regeln --habitat-replay --weltvergleich
```

**Hofvergleich.** Für BP-006.02 und BP-103.03 in der [Wetterprobe](../../native/TalTests/ChainTests.cs) zwei Kopien von Welt 263 unterschiedlich gießen. Die Zustände des Zufallsgenerators laufen auseinander. Alle 56 Paare aus Tageswetter und Ausblick stimmen trotz Laden über alle vier Jahreszeiten überein. Welt 9331 zeigt an 41 dieser Tage anderes Tageswetter. Der Prüflauf kontrolliert die frühere Folge bei ausgeschalteter Wahl und einen älteren Hof ohne Auswahlfeld. Der Folgeabend muss die gespeicherte Vorhersage einlösen.

**Spielstart.** Bei 120 % Schrift den ersten Versuch abbrechen, die Gründung neu öffnen, die Zahl neu würfeln und zwei Höfe mit Weltzahl 734 anlegen. Nur im zweiten Hof den Schalter ausschalten. Beide Plätze einzeln laden. Die Anzeige bei den Speicherplätzen und die gespeicherte Regel müssen in beiden Richtungen übereinstimmen. Das Bearbeiten der Figur lässt die Wetterregel bestehen. Persönliche Prüfung auf dem Zielgerät offen.

## Erster Abholabend

[Spielcode 3e1d39641064](https://github.com/themakina/Bloom-Prosper/commit/3e1d396410640463ff94994487e35e283d762bbd94e38aac43522ac1c9653b2b) · [Prüfstand 18d432541fc5](https://github.com/themakina/Bloom-Prosper/commit/18d432541fc58ed0640243400c60814dbdb74c480c9a5575b29005bc11739128) · [Vollständiger Lauf unter Linux](Tests31/Abholbeginn-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Abholbeginn-Linux.txt 'Erster Abholabend, Zahlungen, Preisbindung und Vertragsregeln unter Linux. Persönliche Abnahme offen.' --enterprise --preisschutz --preiswege --regeln --tal-betrieb --tal-kauf --tal-rueckwege --logik-personal --weltvergleich
```

**Dorfhandel.** In J unter Liefervertrag acht Radieschen mit Haltbarkeit bis Tag 6 prüfen. Bei 120 % Schrift den ersten Termin zwischen Tag 6 und 7 wechseln. Für Tag 6 reicht der Bestand, für Tag 7 fehlt die gesamte Menge. Eine Zusage aus der alten Ansicht bleibt unwirksam. Nach dem Abschluss für Tag 6 und Laden folgt die zweite Abholung an Tag 8.

**Fristen.** Zu den 22 Folgen mit drei Tagen Vorlauf kommen 88 mit vier bis sieben Tagen hinzu. Bei wöchentlichem Abstand und einer Zusage an Tag 1 mit sieben Tagen Vorlauf sind die Abende 8, 15, 22 und 29 fällig. Die vollständige Marmeladenlieferung erhält erst am letzten Abend den Bonus. Ein weiterer Tageswechsel löst keine Zahlung aus.

**Hof 263.** Nach 24 € Kredit bleiben 56 € in der Kasse. Den Vertrag für zwei Abende an Tag 7 und 8 ohne Radieschen abschließen. Die Regel warnt ab Tag 5 einmal täglich. Am Abend 7 gehen 30,30 € ab. Vor der ersten Rate von 12,24 € verbleiben an Tag 8 nur 25,70 € für die zweite Strafe. Die Rate bleibt offen. Die Prüfung umfasst das Laden zwischen den Tagen. Die persönliche Kontrolle am Zielgerät steht aus.

## Regenstation am Solarspeicher

[Spielcode 0d01a3a64319](https://github.com/themakina/Bloom-Prosper/commit/0d01a3a64319466f7b295928a06fac547a4caa7e3260caa1b790691e76e12100) · [Prüfstand 1523910fcb82](https://github.com/themakina/Bloom-Prosper/commit/1523910fcb821cea94ad0dfa62007d182a6b83f381db0e7695fb2a3a192c5e40) · [Vollständiger Lauf unter Linux](Tests31/Solarpumpe-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Solarpumpe-Linux.txt 'Regenstation, Kühlvorrang, Energiebilanz und Rückwege unter Linux. Persönliche Abnahme offen.' --regen --tal-regen --tal-betrieb --tal-kauf --tal-rueckwege --regeln --tal-regeln --enterprise --preiswege --preisschutz
```

**Abgleich der Spielhilfe.** [Spielcode fb6337752759](https://github.com/themakina/Bloom-Prosper/commit/fb6337752759fa17303eef3ce45808145aee0200f00eea721b9c0ab097ae8637) · [Prüfstand 486f9ee579b7](https://github.com/themakina/Bloom-Prosper/commit/486f9ee579b72537cb58ba6b5315f497b1001de2a07c617bfdd595f141a61da2) · [Prüfung der Reichweiten](Tests31/Pumpenhilfe-Linux.txt). Der [Hilfevergleich](../../native/Tools/Wegprobe/Program.cs) prüft zuerst die aktuelle Beschreibung der Regenstation mit 6 und 9 m. Für den Vergleich mit den beiden Referenzen verwendet er nur für diesen Satz den ursprünglichen Wortlaut. Grundpreis, Reihenfolge, Ziele und Spielstände bleiben bei allen 23 Fällen mit 1.679 Einträgen in der Prüfung. Der Lauf ergänzt den obigen Aufruf um `--wege` und beschränkt die weiteren Zusatzprüfungen auf `--regen --tal-regen --tal-rueckwege`.

**Kern.** Über `--logistics` acht Abende mit drei Radieschenbeeten vergleichen. Bei 24 l Brunnenwasser erhalten die Beete je nach Reichweite jeweils 4,5 l oder bleiben trocken. Nach 0,86 kWh für zwölf Äpfel bleiben 1,54 kWh. Mit 1.540 Wh geschütztem Rest fällt die Station auf 6 m zurück. Bei 1.530 Wh bekommen auch beide Beete in 8 m Entfernung Wasser. Der Verbrauch beträgt zusammen 10 Wh. Eine ungenutzte Erweiterung, ein leeres Fass und eine abgeschaltete Station verbrauchen nichts. Bei vollem Akku zählt die Nachladung nach dem Pumpen. Der Kassenplan übernimmt die Restladung. Weitere Pumpengänge an späteren Tagen bleiben mangels gesicherter Bodenwerte offen.

**Laden und Bedienung.** `--quality` prüft alte Programme, ungültige Zuordnungen, Rückbau an beiden Enden und erneuten Aufbau. `--tal-check --tal-freight` prüft Programm und Solarstrom mit 120 % Schrift, den Entwurf beim Stufenvergleich, die Rückkehr über Kühltechnik, Übernahme, Versetzen sowie eine Gabe von 5 l mit 0,01 kWh. Die Schaltflächenprüfung zählt 96 Bedienflächen über beide Reiter.

**Zusätzlicher Vergleich im Linux-Kern.** Acht Verläufe von je sieben Abenden, je einmal durchgehend und einmal mit Neuladen nach jedem Abend. Hof 263 mit 600 € Versuchskasse, Regenstation bei (0, 0), Kühlzelle mit Solardach und Speicher bei (4, 3). Zwei sonnige Ladetage. Drei Radieschenbeete bei (3, 0), (8, 0) und (−8, 0) mit anfangs trockener Erde und Feindosierung. Tonne vorab mit zwei oder drei Kannen aus dem Brunnen füllen. Eine Wetterfolge bleibt sonnig, in der anderen regnet es am dritten Versuchstag. Die Wettertage vorgeben, weil der bisherige Zufall für Unkraut auch spätere Wetterwürfe verschieben kann. Die gespeicherten Zustände beider Durchläufe, Wasser- und Stromzähler stimmen bei allen 56 Vergleichen überein.

| Radius und Anfangsvorrat | Wasser gesamt | Pumpenstrom | Reife nach Abenden bei Sonne in 3 m, 8 m und −8 m | Mit Regen am dritten Tag |
| --- | ---: | ---: | --- | --- |
| 6 m, 24 l | 9 l | 0 Wh | 2, offen, offen | 2, 4, 4 |
| 9 m, 24 l, 2.400 Wh geschützt | 9 l | 0 Wh | 2, offen, offen | 2, 4, 4 |
| 9 m, 24 l, freie Reserve | 22,5 l | 20 Wh | 2, 2, offen | 2, 2, 3 |
| 9 m, 36 l, freie Reserve | 27 l | 20 Wh | 2, 2, 2 | 2, 2, 2 |

„Offen“ bedeutet nach sieben Abenden noch unreif. Bei gleicher Trockenheit bestimmt die Beetkennung die Reihenfolge. Der Ansatz von 10 Wh für den abendlichen Druckaufbau ist ein Spielwert. Anschlussleistung, gleichzeitiger Gewächshausbetrieb, Leitungswege und eine persönliche Spielprobe bleiben offen.

## Reihen, Kaufanfragen und Abholbelege

[Spielcode 28abaf4cdd3e](https://github.com/themakina/Bloom-Prosper/commit/28abaf4cdd3e921844b42e415b883f39949cf4d6feede026f9c5944927a6edcc) · [Prüfstand 836c7238aa62](https://github.com/themakina/Bloom-Prosper/commit/836c7238aa62c2479f052f93067c7bed560f07aa71d88a4d4d93ec6456c08bc3) · [Vollständiger Lauf unter Linux](Tests31/ReihenUndAbholung-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . ReihenUndAbholung-Linux.txt 'Saatabstand, Kaufanfragen, Hausbelege und Preiswirkung unter Linux. Persönliche Abnahme offen.' --preiswege --preisschutz --enterprise --tal-betrieb --tal-kauf --tal-rueckwege --regeln --tal-regeln --mind --tal-mind --logik-personal
```

**Freihandbeet.** Mit `--gartenform` und `--quality` im Kern den schmalen Bereich eines geteilten Beets prüfen. Ohne Gegenprüfung ließ sich die Reihe bei 13 cm vormerken, wenn zuerst die Möhre auf dem Nachbarstreifen lag. Die neue Probe sperrt beide Achsen bei 13 cm und erlaubt die Reihe bei 14 cm. Die Saat bleibt nach Abbruch verfügbar. Der gemerkte Saatplan zeigt bei einem zu engen Nachbarpunkt keine Absatzprognose. Ein freier Einzelpunkt ist weiter möglich. Nach dem Versetzen der Möhre lässt sich der ursprüngliche Plan genau einmal ausführen. Die Abstände gelten für die geprüfte Kombination aus Möhre und Radieschen.

**Abholung.** Die Kernprobe `--enterprise` verändert den Hausbeleg bei gleichbleibendem Erlös. Auch eine über dem Soll liegende Stückzahl muss die Übernahme verhindern. Ebenso werden Abnehmer, Personal, Ware, Mindestgüte und eine zweite Hausquittung desselben Abends geprüft. Es gibt derzeit höchstens einen laufenden Hausvertrag. Ältere Stände ohne Einzelbeleg und aus dem begrenzten Warenbuch verdrängte Einträge behalten die übrigen Prüfungen.

**Kaufanfrage.** Im Godot-Lauf `--tal-check --tal-betrieb` am Abholtag das verfügbare Radieschen im Dorf anbieten. Die Anfrage meldet die zusätzliche Lücke. Ändert sich die Deckung vor dem Klick, muss der Spieler die aktuelle Lage erneut sehen. Nach Laden und bewusster Lieferung bucht der Hof den Markterlös und die Strafe für die verpasste Abholung je einmal.

**Preiswirkung.** `--preiswege` vergleicht den Markt vor und nach der Nachbarlieferung, auch mit fünf vorherigen Fahrten zu je fünf Stück und bei Festpreis. Der Talbote zeigt einen unveränderten Preis ausdrücklich an. Der Mengenabschlag des zweiten Apfels beträgt im Prüffall 3,2 % vom Ausgangsbetrag von 6,00 € vor der Güte. Die Preiszeile weist 0,19 € Abzug aus.

**Grenzen.** Automatisierte Abläufe belegen keine persönliche Abnahme. Eine Kaufanfrage bleibt bei einer sichtbaren Vertragslücke freiwillig. Weitere Flächenkonflikte und die Unterscheidung früherer Preisgrundlagen ohne vollständige Belege bleiben offen.

## Solarstrom für die Kühlzelle

[Spielcode fba5dd993e06](https://github.com/themakina/Bloom-Prosper/commit/fba5dd993e06d7545724b601c3f58832f37632c93d21f64c87ceb4c7b3222b7c) · [Prüfstand a885eec9c846](https://github.com/themakina/Bloom-Prosper/commit/a885eec9c8468c33054931bbf79f01e906a846f3e0b60f2d6c63223ea276b5a9) · [Linux-Protokoll](Tests31/Solarhof-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Solarhof-Linux.txt 'Solardach, Ladung, Kassenplan und Kühlrisiko am Schuppen unter Linux. Persönliche Abnahme offen.' --regen --tal-regen --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln --enterprise
```

**Kühlung bei Regen.** Mit sechs Äpfeln und 120 % Schrift vergleicht der Spieltest beide Entscheidungen bei gleicher Ladung. 0,34 kWh Entladung sparen beim vorgegebenen Tarif 0,12 €. Im Speicher bleiben 1,28 kWh. Der Zähler weist 0,34 kWh Entladung aus. Der Kern prüft mit zwölf Äpfeln zwei Regentage. Im ersten Betrieb werden 0,16 € abgebucht. Am zweiten Abend sind es 0,50 €. Bei 16 Cent Tageslimit stoppt die zweite Kühlung und der Speicher lädt 0,45 kWh. Ein Hinweis zur Freigabe erscheint nur bei ausreichender Reserve und unverändert möglichem Betrieb der übrigen Kühlzellen.

**Kassenentscheidung.** Bei 39,62 € reichen Kaufpreis und Netzstrom genau. Bei 39,50 € nennt die Vorschau den Ausfall. Die getrennte Probe mit zwölf Karpfen weist am zweiten Abend 0,16 € fehlende Deckung und den tatsächlichen Verderb aus. Die Anlagenprobe vergleicht zwei Orte, Kauf, Eröffnung, Restwert und Neueinbau am selben Tag. Die vollständige Abschreibung wird am Stichtag geprüft. Das ist kein Lauf über acht gespielte Jahre.

**Inhalte.** Nach dem Release-Build der Kernproben prüfen `python3 -B native/Tools/inhalte.py check` und `python3 -B native/Tools/inhalte.py audit` die erzeugten Katalogseiten, die isolierte Kopie und die Übernahme eines vollständigen älteren Kühlprofils. Der gesonderte Importtest behält eigenen Tarif und Text bei und lehnt alle 14 unvollständigen Kombinationen ab. Die Betriebsrechnung braucht keinen Modelldienst.

**Ergänzende Kernproben unter Linux außerhalb des Standardlaufs.** Für beide Vergleichshöfe gelten Startwert 263, 500 € Versuchskasse, ein Schuppen bei (4, 3) mit Kühlzelle und Solardach. Nur ein Hof kauft den leeren Speicher. Der Versuchsbestand wird wie in der Lagerprobe in den Hausbestand gestellt, dann in zwei Fahrten zu je sechs Stück in die Zelle geliefert. In der Jahresprobe bleibt die Ware im Lager. Die gesonderte Kurzprobe führt bis zum Verkauf.

- **Kühlgrenze.** Zwei sonnige Tage ohne Ware, danach zwei Regentage mit zwölf frisch eingelagerten Karpfen, Intensiv und 20 Cent Limit. Ohne Speicher würden je Abend 0,50 € nötig. Die Kühlung steht und am fünften Tag sind alle zwölf verdorben. Mit 2,40 kWh Anfangsladung am dritten Tag werden zuerst 1,48 und dann 0,92 kWh entnommen. Netzstrom kostet 0 und 0,19 €. Am fünften Tag gelangen zwölf frische Karpfen auf zwei Fahrten zurück ins Haus. Nach jeder Nacht und jeder Rückfahrt laden. Zusätzlich den Versuch ohne Speicher mit 50 Cent Tageslimit wiederholen. Die Kühlung kostet 1,00 € für zwei Tage. Auf beiden Höfen mit erhaltener Ware werden am Markt je sechs Stück für 54,10 € und 42,80 € übergeben. Nach jeder Übergabe Hofkasse, Käuferbudget und Restware prüfen und neu laden. 96,90 € sind der Umsatz mit bereitgestellter Testware. Der Beschaffungspreis ist damit nicht bewertet. Eine vertragliche Lieferung wurde hier nicht geprüft.
- **Vergleich über 56 Tage.** Natürliches Wetter, 500 Cent Stromlimit. Bei leerem Lager an jedem dritten Tag der Woche zwölf Äpfel einstellen. Sparsam an Tag 1 und danach alle vier Tage, sonst Intensiv. Jede Woche speichern und laden. Beide Höfe benötigen 61,08 kWh für die Kühlung. Der Hof mit Speicher gewinnt vom Dach 54,37 kWh. Davon werden 36,90 direkt verbraucht und 9,36 gespeichert, 1,08 gehen beim Laden verloren und 7,03 bleiben ungenutzt. Nach Entnahme von 6,96 verbleiben 2,40 kWh. Die Netzkosten sinken im Vergleich von 8,19 auf 5,84 €. Die Ersparnis dieses Versuchs deckt den Kaufpreis von 39,50 € im ersten Jahr nicht. Eine allgemeine Amortisationsdauer folgt daraus nicht.
- **Ladegrenzen.** Für alle 43.621 Paare aus 0 bis 180 Hundertstel kWh Überschuss und 0 bis 240 Hundertstel kWh Ladung mit ganzen Hundertsteln gegenrechnen. Die neue Ladung ist das Minimum aus freiem Platz und neun Zehnteln des Überschusses, abgerundet. Wird der Speicher voll, die dafür nötige Eingangsenergie auf Hundertstel aufrunden. Zufluss, Verlust und Rest ergeben den Überschuss. Den Wert mit 0,34 € je kWh auf Cent runden.
- **Übernahme.** Gegen Spielcode 716c5c88 dieselben zehn mitgelieferten Höfe laden und die Zustandsprüfsumme vergleichen. Zusätzlich im Vorgänger mit 520 € fünf Zustände erzeugen. Start, Kühlzelle, Solardach mit Intensiv und 12 Cent Tageslimit, erster Tagesabschluss sowie Rückbau wurden bytegleich geladen und gespeichert.

**Grenzen.** Der Speicher gehört nur zur Kühltechnik am selben Schuppen. Das Tagesmodell verwendet in der Vorschau gleichbleibendes Wetter und gleichen Bedarf. Die persönliche Beurteilung von Bedienung und Balance steht aus.

## Saatbedarf und Liefertermine auf dem Hof

[Spielcode 716c5c88e148](https://github.com/themakina/Bloom-Prosper/commit/716c5c88e148b880b1e2173f6a342bf9539fcbb6a4b0fbf9b094582d3bfde777) · [Prüfstand cc23163b8c6a](https://github.com/themakina/Bloom-Prosper/commit/cc23163b8c6a5dd8ba5b61523f95a66c233ad3d2a1da7251ba5ed85083e3c5da) · [Linux-Protokoll](Tests31/Hofblick-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Hofblick-Linux.txt 'Punktsaat, Saatreife, Heimwege und Liefertermine unter Linux. Persönliche Abnahme offen.' --regen --tal-regen --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln --enterprise
```

**Saatgut und Beet.** Die Probe zeichnet Punkte vor dem Einkauf. Sie bezahlt die fehlende Möhrensaat, holt sie ab und bestätigt zwei Radieschen und zwei Möhren am gewählten Beet. Bei Belegung wird der frühere Entwurf erklärt und verworfen. Ein Spielstandswechsel entfernt den Verweis. Die Kernprobe prüft zwei Saatposten und die Freigabe nach einem Storno. Beim Setzen neben einer stehenden oder vorgemerkten Reihe scheitern 13 cm Abstand, 14 cm genügen. Die Gegenrichtung mit der Reihe als zweitem Auftrag bleibt offen.

**Saatreife und Personal.** Die Tastaturprobe mit 120 % Schrift öffnet das Mutterbeet. Ein überholter Vorschlag und fehlender Saatplatz erzeugen keinen Auftrag. Die Kernprobe lädt den Brunnenweg bei 128 Aufträgen, sperrt eine weitere Aufgabe und prüft beim Heimweg einen Praxispunkt je Ernte. Sie weist leere, doppelte und nachgestellte Heimwege zurück.

**Verkauf und Übergabe.** Bei zwei Stück Verkauf ist Tag 5 die erste gefährdete Frist. Ein Stück lässt beide Termine gedeckt. Der Hofstand rechnet fünf Stück und eine Strafe ab. Eine geänderte Auswahl braucht eine neue Entscheidung. Bei gleichzeitiger Hausabholung über Mitternacht bleiben Übergabepreis, Warenmenge und beide Kassen auch nach dem Laden konsistent. Die automatisierten Proben ersetzen keine persönliche Abnahme.

## Betrag und Stückzahl bei der Hausabholung

[Spielcode 7dbcc7c5a693](https://github.com/themakina/Bloom-Prosper/commit/7dbcc7c5a693f88b014616f78565040b2a725e12e6740f927f99d514ed7cdb2b) · [Prüfstand 64b0c2ba9e8f](https://github.com/themakina/Bloom-Prosper/commit/64b0c2ba9e8f3e8d162ad8cffab31c31b4f8ee786ab7873d474d2113a94acf5e) · [Linux-Protokoll](Tests31/Hauswert-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Hauswert-Linux.txt 'Vertrag und eindeutigen Hausbeleg bei Teilabholung in beide Richtungen prüfen. Linux ohne persönliche Abnahme.' --regen --tal-regen --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln --enterprise
```

**J → Dorfhandel → Liefervertrag.** Im [Vertragstest](../../native/TalTests/DealTests.cs) bei Startwert 263 die Teilabholung für Radieschen zulassen. Drei Stück der Güte 1 bereitstellen und vor der Abholung 1,23 € in der Kasse lassen. Die Strafe bleibt auf das verfügbare Geld begrenzt. Der Käufer übernimmt drei Stück zu je 15,15 €. Der unveränderte Spielstand bleibt nach Laden und erneutem Speichern bytegleich.

**Zwei Gegenproben.** Einmal nur die Hausquittung um einen Cent erhöhen oder senken. Dann ausgehend vom gültigen Hof die Teilabholung von drei auf zwei Stück kürzen und ein Stück samt Erlös den früheren Verkäufen zurechnen. Die Tagesmenge, der Tageserlös und die Strafe bleiben dabei gleich. Der [Spielkern](../../native/TalCore/Deals.cs) weist jede dieser Änderungen beim Laden wegen des widersprüchlichen Liefervertrags ab.

**Grenzen.** Der Abgleich gilt für eine eindeutig zuordenbare Hausabholung. Marktanfragen bleiben getrennt. Fehlende oder mehrdeutige Einzelbelege liefern keinen Gegenbeweis. Für mehrere parallele Verträge über dieselbe Ware bleibt die eindeutige Zuordnung zum jeweiligen Termin offen. Die Linux-Prüfung ersetzt keine persönliche Spielabnahme.

## Chargen am Verkaufsstand und Abholbelege am Haus

[Spielcode d7542f83e3ff](https://github.com/themakina/Bloom-Prosper/commit/d7542f83e3ff1612fac9c36d7452995bf1c920388835bdb3b55e08e7e67385ae) · [Prüfstand d02fc0271b54](https://github.com/themakina/Bloom-Prosper/commit/d02fc0271b545a9d8095c746d0c96c1085d9104ecf753ab64259776f735ceda9) · [Linux-Protokoll](Tests31/Kassenweg-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Kassenweg-Linux.txt 'Standverkauf nach gelöster Bindung und Hausabholung neben einem Marktauftrag. Linux-Prüfung ohne persönliche Abnahme.' --regen --tal-regen --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln --enterprise --balance-bilanz
```

**Standverkauf.** Einen Strauß mit drei Lavendelstielen aus zwei Chargen binden. Zwei weitere Stiele derselben Güte aus einer dritten Charge am Stand anbieten. Die [Gegenprobe](../../native/TalTests/VaseTests.cs) löst den Strauß vor der Bestätigung. Die beiden älteren Chargen sind jetzt wieder verfügbar. Bei gleichem Käufer, Preis und Umfang muss der [Verkaufsbefehl](../../native/TalCore/Activity.cs) das alte Angebot folgenlos ablehnen. Die neue Auswahl bestätigen, unterwegs laden und die Bestätigung wiederholen. Beide ursprünglich angebotenen Stiele müssen im Haus bleiben. Nur die neue Fahrt wird einmal bezahlt.

**Kundengebote → Kosten und Absatz → Meine Ware.** Die [Bedienprobe](../../native/Tal/FreightChecks.cs) wählt zwei Lavendelstiele zu je einem Cent. Nach dem Wechsel zurück zu „Alle Gebote“ wird der Strauß vor dem nächsten Bild im Test gelöst. Die alte Zusage muss ohne Reservierung abgelehnt werden. [Meine Ware](../../native/Tal/StandBids.cs) zeigt dann beide neuen Chargen. Über „Alle Gebote“ erneut bestätigen und vor der Übergabe laden. In der Prüffahrt zahlt der Haushalt zwei Cent und der Hof erhält genau zwei Cent. Beim [Direktverkauf](../../native/Tal/Windows.cs) wird derselbe Verkaufsbefehl verwendet.

**Zwei Lieferungen am selben Tag.** Im [Vertragstest](../../native/TalTests/DealTests.cs) ein Radieschen für eine Anfrage am Markt verkaufen. Eine Fortsetzung lässt den Vertrag am Haus ausfallen, eine zweite beliefert auch das Haus. Beim Laden müssen beide Verläufe mit ihrer jeweiligen Stückzahl und Kasse übereinstimmen. Ein nachträglich auf null gesetzter Abholbeleg darf bei eindeutigem [Warenbeleg der bezahlten Lieferung](../../native/TalCore/Deals.cs) den Erfolg nicht in einen Ausfall verwandeln. Ohne passenden Einzelbeleg gelten weiterhin die übrigen Vertragsprüfungen.

**Zwölf Höfe je 168 Tage.** Den [Ausgangsstand 30d321e70ff8](https://github.com/themakina/Bloom-Prosper/commit/30d321e70ff8c8f09fb1c16bd4f31ff8ed0acf1e284b356c137b67cfef824e32) und diesen Stand mit `--balance-bilanz 12 168` prüfen. Alle 296 Zeilen zu Artikeln, Mengen und Kassen einschließlich der Küchenprobe stimmen überein. Wachstum und Ausbau laufen je zweimal pro Hof. Die Tabelle zählt jede Welt je Spielweise einmal.

| Spielweise | Ernte | Rohverkauf | Verderb | Bestand am Ende |
|---|---:|---:|---:|---:|
| Wachstum | 7.583 | 7.583 | 0 | 0 |
| Ausbau | 11.323 | 10.106 | 882 | 335 |

Für Hof 263 ergeben sich bei Wachstum 642 Verkäufe aus 642 Stück. Im Ausbau verteilen sich 969 Stück auf 854 Verkäufe, 92 verdorbene Stücke und 23 im Lager. Der Abgleich prüft die Auswirkungen der geänderten Freigabe. Wie viele Menschen vor einer Ernte ihr Angebot an die Nachfrage anpassen, bleibt offen.

**Langzeitvergleich auf demselben Spielcode.** In einem separaten Lauf mit `--plan-years 88 1 100 --welt` den Startwert 1662113247 zunächst am Stück und dann mit 16.331 Ladeproben fortsetzen. Der Vergleich mit `spieltest_probe.py --weltvergleich` bestätigt alle 100 Jahresstände über jeweils 5.600 Tage. Die Werte der sechs ausgewiesenen Jahresstände, Wegzähler und Ladezahlen stimmen mit der [Referenzwelt](Tests31/Weltvergleich-Linux.txt) überein. Laufzeiten sind vom Rechner abhängig. Der Einzelversuch deckt vier Haushalte und den vorbereiteten Warenbestand ab. Die vollständige Langzeitprüfung mit vielen eigenständig wirtschaftenden Betrieben bleibt offen.

Die Gegenproben stellen widersprüchliche Daten gezielt im Kern her. Ob die veraltete Bestätigung bei normaler Mausbedienung noch erreichbar ist, bleibt offen. Es wird kein zusätzliches Spielstandfeld benötigt.

## Gartenberatung und Schichten für morgen

[Spielcode db824b641bb6](https://github.com/themakina/Bloom-Prosper/commit/db824b641bb667e16ce2c1631810ff99ed91beb8d7692326023da8a8fc3a36ab) · [Prüfstand fedd0db50c70](https://github.com/themakina/Bloom-Prosper/commit/fedd0db50c7008ed48268a84ac0567add9ab173b6f757867b4145cee2e93761e) · [Linux-Protokoll](Tests31/Gartenfrist-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Gartenfrist-Linux.txt 'Fristvermerk im laufenden Spiel und Gerätekurztest mit vorgegebenen Antworten unter Linux. Keine Hardwarewertung.' --regen --tal-regen --mind --tal-mind --geraeteprobe --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln --logik-personal
```

**Team → Schicht → Morgen.** In der [Bedienprobe](../../native/Tal/MorningChecks.cs) übernehmen Enno und Tomke auf Hof 263 bereits die Pflege. Beide für den Folgetag ab 08:00 Uhr vormerken. Das [Personalfenster](../../native/Tal/StaffWindow.cs) bleibt bei Enno. Der Weg über Mehr, Personal, zwei einzelne Buchungen und Schließen braucht fünf Eingaben. Die getrennte Probe mit Personenwechsel nach Arbeitsende braucht sechs. Beide Wege betreffen zwei und vier Stunden. Das ist keine Messung der Bedienzeit oder des gesamten Pflegeaufwands.

1. Bei 77,68 € Kassenstand wechseln 22,32 € in zwei Schritten aus den zusätzlichen Vorschlägen zu den geplanten Löhnen. Der rechnerische Rest nach allen Löhnen beträgt 55,36 €. Beide Vormerkungen absagen. Pflege, Gießkanne, Lohnzettel und Kasse bleiben unverändert.
2. Mit beiden Zusagen bis 08:05 Uhr ausruhen, um 07:59 Uhr speichern und laden. Bis zum Dienstbeginn steht kein neuer Lohn im Buch. Beim Aufstehen sind beide Kräfte im Dienst. Die Kasse ist um genau 22,32 € gesunken. In der zweiten Fortsetzung dieselbe Buchung nach direktem Tagesabschluss prüfen.
3. Auf dem zweiten Hof mit drei Aushilfen, einem Euro und 120 % Schrift prüfen. Eine Schicht ist für morgen gebucht, eine weitere möglich und die dritte durch eine Buchung für heute gesperrt. Der Fehlbetrag bezieht sich nur auf die beiden morgigen Löhne. Vorschläge aus dem vorherigen Hof dürfen nicht übernommen werden.

**Gerätefenster → Leistung und Test.** Das [Messprotokoll mit lokalem Modell](../Entwicklung/KI-Pruefungen.md#direkte-gartenhilfen-mit-lokalem-dienst) vergleicht die beiden Gartenfristen. Die [Bedienprobe](../../native/Tal/MindDeskChecks.cs) prüft mit einem kontrollierten Dienst die Hinweise im laufenden Spiel.

1. Die Anfrage im Pflanzenrat tatsächlich an den Prüfdienst übergeben. Die Gartenfrist verstreichen lassen. Die Handbedienung bleibt frei.
2. Eine rechtzeitige Antwort in der Morgenrunde abholen. Im Gerätefenster sechs rechtzeitige Testantworten erzeugen. Bei 120 % Schrift nennt die [erste Hinweiszeile](../../native/Tal/DeviceWindow.cs) weiterhin den Pflanzenrat. Die zweite bietet einen Versuch mit drei Sekunden oder die eigene Wahl an. F1 erklärt, weshalb ein erfolgreicher Kurztest und eine verpasste Frist im Spiel zusammenpassen.
3. Den [Gerätetest](../../native/TalCore/DeviceBenchmark.cs) erneut starten und beim ersten Aufruf ein Dienstzeitlimit simulieren. Der Pflanzenrat bleibt sichtbar. Die zweite Zeile verweist jetzt auf das Testergebnis und die freie Wahl. Die Anleitung in F1 bietet keinen Versuch mit drei Sekunden mehr an. Die gespeicherte Frist bleibt unverändert.
4. Beim Sitzplatz nach einem Zeitlimit von Hand wählen. Erst eine frische, rechtzeitige und zulässige Antwort derselben Hilfe löscht ihren Hinweis. Beim Laden eines Hofs oder Speichern eines geänderten Geräteprofils entfallen alle Vermerke.
5. Vor dem Versand gesperrte Anfragen und bewusstes Abbrechen gesondert prüfen. Die gespeicherte Frist, Freigaben, Geld und Waren dürfen sich durch den Hinweis nicht ändern.

Der [Fristvermerk](../../native/Tal/PlantCounsel.cs) bezieht sich auf das Abholen der Antwort im Spiel. Das Spiel hält nur die Namen der betroffenen Hilfen im Arbeitsspeicher. Entzieht man einer Hilfe die Freigabe, entfällt ihr Hinweis. Die Probe misst keine Modellleistung und belegt keine Antwortzeit auf einem Zielgerät.

## Die Erbsencharge für das Gasthaus wählen

[Spielcode c35dcef46200](https://github.com/themakina/Bloom-Prosper/commit/c35dcef462006cecb2a9ff61eed2430ef31982e3823529f12d35daf6b09ef7af) · [Prüfstand c2da388fef90](https://github.com/themakina/Bloom-Prosper/commit/c2da388fef90b2acdade8b86c90c78c84674ec64e077f5c606e6ac298b10b6c7) · [Linux-Protokoll](Tests31/Gasthauswahl-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Gasthauswahl-Linux.txt 'Chargenwahl nach Lager im Gasthausbrief unter Linux. Sichtprüfung und persönliche Wertung offen.' --regen --tal-regen --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln --enterprise
```

**Am Hofstand.** Unter „Kosten und Absatz“ die Seite „Meine Ware“ öffnen. Bei gleicher Güte die tatsächlich gewählten fünf Erbsen aus vier Chargen der Linien Talperle und Talgold kontrollieren. Auf der zweiten Seite zur vorherigen zurückkehren. Die Menge von fünf auf zwei und wieder auf fünf Stück ändern. Auch nach Laden müssen die Anteilsmengen der [Kostenrechnung](../../native/TalCore/Statements.cs) entsprechen. Eine Apfelsorte ist am Namen erkennbar. Bei Radieschen ohne entsprechende Angabe bleibt die Sorte ausdrücklich offen.

**Am Gasthaus.** Über die [Gebäudeauskunft](../../native/Tal/Planner.cs) den Brief vor dem ersten und vor dem zweiten Liefertag öffnen. Bei mehreren Einladungen zuerst den noch erfüllbaren angenommenen Wunsch mit der frühesten Frist zeigen, danach den jüngsten unbeantworteten Brief. Auf einem zweiten Hof bis zum letzten Tag warten. Ohne erste Lieferung muss der Brief davor warnen, dass für das Gericht zwei Tage nötig sind. Nach Ablauf gibt es keinen neuen Hinweis am Haus. Bei einer gleichnamigen zweiten Linie bleiben Speisekarte und neuer Brief getrennt erreichbar.

**Auf dem Ladeschein.** Talperle gegen Schneeperle wechseln und die Chargen- sowie die Liniennummer vergleichen. Auf automatische Mischung stellen. Hier gilt keine einheitliche Herkunft. Zur ersten Charge zurückkehren. Der Hof muss gegenüber dem Ausgangspunkt bytegleich geblieben sein.

**Gewächshaus bei laufender Aussaat versetzen.** Im [Personaltest](../../native/TalTests/WorkforceTests.cs) Tomke eine Portion Radieschen übergeben. Auf dem Weg und nach Beginn der Arbeit jeweils speichern und laden. Den Eingang versetzen. Die [Standortprüfung](../../native/TalCore/Valley.cs) muss die zuständige Person nennen, und der Bauversuch muss den gesamten Hof unverändert lassen. In der einen Fortsetzung die Aussaat am bisherigen Eingang abschließen. In der anderen zuerst die Aufträge stoppen. Erst dann werden der neue Zugang und die Saat frei. Beim Abbau zeigt der [Inspektor](../../native/Tal/Planner.cs) den Sperrgrund bereits vor der Bestätigung.

**Am achten Tag.** In der [Hofchronik](../../native/Tal/ChronicleWindow.cs) die angenommene Einladung öffnen. Im Haus liegt eine Erbse aus der eingeladenen Linie, in der Kühlung eine weitere. Eine andere Linie darf auch bei gleicher Güte im Brief nicht auftauchen. Ein Vertrag beansprucht am zehnten Tag genau die geeignete Hausmenge.

1. Die Charge im Haus wählen. Der Brief weist auf das eine fehlende Stück für Tag 10 hin. Der reguläre [Ladeschein](../../native/Tal/FreightWindow.cs) zeigt dieselbe Warnung.
2. Zur gekühlten Erbse blättern. Der Vertrag bleibt gedeckt. Vor und zurück wechseln, Lagerort und Chargennummer vergleichen. Beim Blättern bleiben beide Geldbeutel und die Ernte unverändert.
3. Im Kontrolllauf die ausgewählte Charge zwischenzeitlich umlagern. Die alte Fahrt darf keine andere Ware binden. Die Auswahl im Brief erst ausdrücklich erneuern.
4. Im [Kernlauf](../../native/TalTests/ShowTests.cs) die gekühlte Erbse liefern und so die Vertragsmenge im Haus erhalten. Im [Bedienlauf](../../native/Tal/ShowChecks.cs) nach sichtbarer Warnung bewusst die Hauscharge wählen und die angezeigte Fahrt bestätigen. Mit Ladung sichern und nach der Übergabe erneut laden. Genau ein Stück, ein Liefertag und ein regulärer Erlös einschließlich Gegenbuchung zählen. Der Vertragspreis ändert sich durch die Fahrt nicht.

**Die Zuständigkeit wechseln.** Wird eine von zwei Erbsen für das Gasthaus gewählt, bleiben diese Menge und der eine Empfänger beim Wechsel zu Mira erhalten. Eine von Hand gewählte Menge von sieben Stück wird für Mira auf sechs begrenzt. Beim direkten Zurückwechseln sind es wieder sieben. Eine neue Eingabe ersetzt die frühere Auswahl. Für die automatische Vollbeladung gelten weiterhin die Traglasten von 24 beziehungsweise 6 Stück.

Die [Auswahl im Kern](../../native/TalCore/VillageShow.cs) verwendet die Lager- und Liniennummer. Die Warnung prüft den Hausbestand gegen die geltenden Vertragstermine. Eine Einladung reserviert weder die Ware noch einen Preis. Eine spätere Ernte ist weiterhin unsicher.

## Aussaat auf eigenen Beetformen

[Spielcode f2be787d145a](https://github.com/themakina/Bloom-Prosper/commit/f2be787d145a5e7e955af50d4a1313224562740fb9e27eeeacc508e644855c03) · [Prüfstand 60c2aa0438e5](https://github.com/themakina/Bloom-Prosper/commit/60c2aa0438e5ab334c663173e1122d7b0725df7cbe89638bf64b5e78a35a105d) · [Linux-Protokoll](Tests31/Pflanzpunkte-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Pflanzpunkte-Linux.txt 'Frei gedrehte Vorlagen, Punktsaat, Abstand und mehrere Ernten unter Linux. Persönliche Sichtprüfung offen.' --regen --tal-regen --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln
```

**Beet während der Aussaat abbauen.** Zwei Aussaaten an eine Gartenkraft übergeben. Während der ersten Arbeit den Abbau beider Beete versuchen. Der [Abbau](../../native/TalCore/Valley.cs) muss die Zuständigkeit erklären und auf die noch gebundene Arbeit hinweisen. Fortschritt und Saatreservierung mit und ohne Neuladen abgleichen. Ein freies drittes Beet bleibt abbaubar. Nach dem ausdrücklichen Abbruch werden Saat und betroffene Fläche frei.

**Eine gezeichnete Kontur drehen.** Ein eigenes S mit 3,44 m² als [Bauvorlage](../../native/TalCore/Blueprints.cs) verwenden. An einer vollen Metergrenze ansetzen, um ein Viertel drehen, versetzen und in beiden Bauphasen speichern. Bei vier Drehungen muss die Kontur deckungsgleich zurückkehren. Die Fläche bleibt 3,44 m², die Handarbeit kostet 0 € und eine Portion reicht für 14 Radieschen. Die Probe bezieht sich auf freie Konturen.

**Vor der Aussaat entscheiden.** In der [Punktsaat](../../native/Tal/PointSeeds.cs) zwei Radieschen 16 cm auseinander setzen. 14 cm Abstand sind zulässig, 13 cm zu wenig. Bei 16 cm teilen sich die beiden ausgewachsenen Pflanzen rechnerisch 43 % ihres Wurzelraums. Diese Zahl beschreibt die Überschneidung. Wie sich die Konkurrenz auf den Zustand auswirkt, hängt von der Nährstoffregel und der tatsächlichen Versorgung ab. Bei einem einzelnen Punkt bleibt der Paarabstand offen. Mit „Punkt zurück“ oder Umschalt und Klick korrigieren. Beim Wechsel zwischen zwei Kulturen stimmen A1, A2 sowie B1, B2 mit den Punkten in der Meldung überein. Der Vergleich bezieht sich jeweils auf einen Pflegebereich.

**Nach dem Rückschnitt wieder ernten.** Auf 8 m² je 9, 10 und 18 Pfefferminzpflanzen setzen. Die drei Versuche benötigen 1, 2 und 2 Portionen zu je 8,40 €. Der Grundertrag liegt bei 1, 1 und 2 Einheiten. Nach vier Rückschnitten und der Schlussernte [Pflanzenpositionen, Verbrauch und Ertrag](../../native/TalTests/ShapeTests.cs) mit den gespeicherten Zwischenständen abgleichen.

## Hofpreise und Abholtermine

[Spielcode 429bab32ef2b](https://github.com/themakina/Bloom-Prosper/commit/429bab32ef2b4f0255911d92e485507b89fb79aeac8c0634827ed15903d4195e) · [Prüfstand 284e5d12ba04](https://github.com/themakina/Bloom-Prosper/commit/284e5d12ba04a0b54c9a3065aa6a6a5b9d76a9c30e00567760c8d9c1faaa7dc5) · [Linux-Protokoll](Tests31/Hofpreise-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Hofpreise-Linux.txt 'Preisvergleich und gebundene Verkaufsware vor und nach dem Laden unter Linux. Strategien und Modellpreise bleiben offen.' --regen --tal-regen --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln --logik-personal --enterprise
```

**Fachmarkt → Regal.** Vier Erbsenportionen im Einkaufswagen kosten zusammen 42,00 €. Bei fünf Portionen gilt der Mengenrabatt auf die ganze Position. Der [Warenkorb](../../native/TalCore/ShoppingRoute.cs) steigt um 7,88 € auf 49,88 €. Beim Zurückstellen der fünften Packung muss er um denselben Betrag sinken. Vor und nach dem Laden mit dem [Kassenbeleg](../../native/Tal/ShopChecks.cs) vergleichen. Am Angebotstag mit zusätzlichem Kompost beide gerundeten Positionen prüfen. Das Guthaben ändert sich erst an der Kasse.

**Am eigenen Hofstand.** [Preise testen](../../native/Tal/StandBids.cs) öffnen, 15,35 € merken und 15,34 € eingeben. Bei 120 % Schrift muss der erste Preis ohne Käufer bleiben und der zweite ein Gebot zulassen. 15,34 € für ein Stück abzüglich 4,00 € Herstellkosten ergeben 11,34 €. Die Vorschau, das Übernehmen ins Eingabefeld und ein ungültiger Preis mit drei Nachkommastellen lösen keine Zahlung aus. Die Menge wechseln, den Hof wechseln und eine zuständige Person losschicken. Nur für den noch gültigen Zustand darf ein Gebot übrig bleiben. Unter „Alle Gebote“ den Verkauf bestätigen. Auch nach dem Laden sind genau ein Zahlungseingang und die zugehörige Belastung des Käufers nötig.

**Ladung und Heimweg.** Zwei gleichartige Ernten mit 4,00 € und 0,00 € Herstellkosten gegeneinander austauschen. Den Eingriff im laufenden Spiel vor der Abholung, nach dem Laden unterwegs und nach dem Abbruch wiederholen. Bei geänderter Ladung darf der Hof die ursprüngliche Ware nicht nochmals verkaufen oder den veränderten Stand sichern. Verdirbt ein Teil der Rückladung über Nacht, muss genau der übrige Teil gebunden bleiben, bis er wieder im Lager liegt. Für einen zweiten Verkauf übernimmt die jeweils andere Person den neuen Auftrag. Beide Rollen mit Mira und der Spielfigur belegen vor und nach Mitternacht zwei getrennte Ladungen und je einen tatsächlichen Verkauf. Die Probe betrifft die laufende Zuordnung und lässt das Speicherformat unverändert.

**Saatplan → Absatz prüfen → Abholung.** Auf 4 m² Erbsen mit zwei erwarteten Stück planen. Drei Abende mit je sechs Stück verlangen. Am ersten Abend ist noch keine Erbse reif. Für den zweiten und dritten gelten die folgenden Ergebnisse. Die Vorschau verändert den Hof nicht.

| Vertrag | Am zweiten Abend passend / abgeholt / fehlend | Am dritten Abend passend / abgeholt / fehlend |
|---|---:|---:|
| Nur vollständige Abholung | 2 / 0 / 4 | 2 / 0 / 4 |
| Teilabholung erlaubt | 2 / 2 / 4 | 0 / 0 / 6 |

Die Lücke zur geforderten Menge beschreibt den Plan. Die [Abrechnung](../../native/TalCore/Deals.cs) folgt dem geschlossenen Vertrag. Vorschau, Rückweg und erneutes Laden sind getrennt geprüft.

## Dorfhandel und Teilabholung

[Spielcode 8cc2db58031d](https://github.com/themakina/Bloom-Prosper/commit/8cc2db58031d25fd423131ae677b724467fbbff58df48e1a4b9170447480b130) · [Prüfstand f803888f618c](https://github.com/themakina/Bloom-Prosper/commit/f803888f618cc29bc1ab2b970c7cf54de6d22d1278a6a7416efa8cf06ed732bd) · [Linux-Protokoll](Tests31/Weltvergleich-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Weltvergleich-Linux.txt 'Fachmarktkasse, Teilabholung und 100 Jahre Dorfhandel unter Linux. Teilversuch mit zugeführter Ware und Tagesaushilfe. Gesamtwirtschaft und persönliche Spielprobe offen.' --regen --tal-regen --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln --weltvergleich
```

**Ergebnis des Teilversuchs.** Beide Höfe durchlaufen je 5.600 Tage. Die 100 Jahresvergleiche stimmen überein. Alle 16.331 Ladungen ergeben beim sofortigen Speichern wieder dieselben Daten. Davon liegen 11.033 mitten auf einem Weg der Spielfigur mit anschließendem Wegstück und 2.248 auf einem solchen Weg der Aushilfe.

| Konto | Gegenprobe für 100 Jahre |
|---|---|
| Hofbestand | 30.777 zugeführte Stück minus 27.631 Verkäufe und 3.139 Verluste lassen 7 Stück übrig. |
| Vorrat im Dorf | Von 27.631 gekauften Stück werden 26.980 verbraucht. 645 gehen verloren. 6 bleiben übrig. |
| Hofkasse | 19.680,00 € nach Einrichtung plus 420.352,25 € Umsatz minus 16.812,00 € für Arbeit und 202,29 € für Kühlung ergeben 423.017,96 €. |
| Vier Haushalte | 687,00 € plus 48,00 € vor Ort und 433.067,71 € von außerhalb minus 420.352,25 € auf dem Hof und 12.905,15 € im Fachmarkt ergeben 545,31 €. |
| Fachmarkt | 706 Packungen verkauft und 706 nachgefüllt. 240,00 € plus 12.905,15 € Umsatz minus 8.509,86 € Einkauf ergeben 4.635,29 €. |
| Drei Nachbarn | Die drei Betriebe liefern 900, 902 und 1.102 Mal. Die Prüfung unterscheidet Lieferungen und einzelne Stücke. |

**BP-111.02, BP-065.09 und BP-115.03.** Drei Säcke Kompost und eine Saatpackung bezahlen. Mit Schubkarre passt alles auf eine Fahrt. An der Rampe „Nur eine Fahrt“ für Mira wählen. Nach dem Laden unterwegs mit zwei Säcken müssen ein Sack und die Erbsensaat offen bleiben. Diese selbst abholen. Nur die Zahlung von 19,50 € und ein Weg der Tagesaushilfe zählen.

**BP-065.10 und BP-066.03.** Im Fachmarkt kann ein Stammkunde zwischen Entnahme und Kasse ein Bauteil vom Hof kaufen. In der Probe bleiben ihm danach 80,00 €. Den Artikel für 42,47 € muss er zurücklegen. Bleiben nach beiden Käufen dagegen genau 80,00 €, kann er beide bezahlen. Einen Cent darunter bleibt die Packung im Regal. Nach einem Lohnzugang den nächsten Einkauf prüfen.

### Dorfhandel über hundert Jahre

**BP-117.03.** Der [Planlauf](../../native/TalTests/LogisticsMatrix.cs) mit Index 88 verwendet den Startwert 1662113247. Er erhält 20.000 € Startgeld und zugeführte Testware. Nach der Einrichtung müssen 19.680 € auf dem Hof und 240 € im Fachmarkt liegen. Vier Haushalte kaufen ein, drei Nachbarbetriebe liefern. Der Betrieb setzt eine Tagesaushilfe ein. Als Ausgangspunkt die unbezahlte Einkaufsliste mit einem Beutel Radieschen speichern.

```bash
tmp=$(mktemp -d)
dotnet build native/TalTests -m:1 -c Release -v:q
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --plan-years 88 1 100 --welt > "$tmp/welt.jsonl" 2> "$tmp/messung.jsonl"
python3 -B native/Tools/spieltest_probe.py --weltvergleich "$tmp/welt.jsonl" "$tmp/messung.jsonl"
```

Für die Wiederholung beide Ausgaben in einen neuen temporären Ordner schreiben. Pro Jahr den Tag, die Kassen, Haushaltsbudgets, Nachbarlieferungen, Bestände, Wege, Bewuchs und den gespeicherten Zustand des durchgehenden Laufs mit der Neuladefolge abgleichen. Jede der 800 Wochen muss eine Kontrolle enthalten. Monatliche oder jährliche Mittelwerte dürfen keine Abweichung ausgleichen. Ware und Geld nach jedem Tagesabschluss auch über die Gegenkonten prüfen. Bei jeder Ladung die erneute Speicherung mit dem Ausgangsstand vergleichen.

**Grenze für BP-117.04.** Die Probe verwendet ausgewählte Einkaufsfenster bis Mittag und gezielte Sprünge vor Mitternacht. Die Nachbarn führen Anbaupläne, Liefermengen und nominelle Erlöse. Eigene Kapital-, Kosten- und Lagerkonten der Nachbarn, die vollständige Unternehmenssimulation mit Personal und eine Messung der Bildzeiten fehlen. Der gesonderte [Bewuchsvergleich](#bewuchs-mit-und-ohne-neuladen) prüft andere Kalender und andere Höfe.

## Ortsentwicklung, Speisekarte und lokale Beratung

[Spielcode 83e78cadb3a9](https://github.com/themakina/Bloom-Prosper/commit/83e78cadb3a96a169a980c9488bdb76c63d4f96739d5e12d2fe447bdbb832624) · [Prüfstand aecbec7a302b](https://github.com/themakina/Bloom-Prosper/commit/aecbec7a302b3a2f200edfaf49c84c229153e32f616768dd3ea90c57e85c23cd) · [Linux-Protokoll](Tests31/Rueckhalt-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Rueckhalt-Linux.txt 'Geräteprofil, Pflanzenrat und Herkunft des Ortes unter Linux. Windows-Installation und persönliche Abnahme offen.' --regen --tal-regen --mind --tal-mind --geraeteprobe --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln
```

| Weg | Geprüftes Ergebnis |
|---|---|
| [Ortsentwicklung](../../native/Tal/SettlementPanel.cs) → Karte → Fachmarkt | Bei 120 % Schrift bleiben ein langer Ortsname und die Größenklasse getrennt lesbar. Neun Häuser ab Start sind vom neunten Haus an Tag zehn unterscheidbar. Nach Laden und Rückkehr stimmen Ort und Bewohner. |
| [Fachmarkt](../../native/Tal/HallChecks.cs) → Regal und Nachschub | Ein Rundgang ist schon vor der ersten Einkaufsliste sichtbar. Freie Radieschen, Preis, vier Haushaltskassen und Umsatz bleiben unverändert. Erst die Einkaufswege der vier Haushalte können zu einem Kauf führen. |
| [Chronik](../../native/Tal/ChronicleWindow.cs) → Gericht → Speisekarte → Zurück zur Chronik | Bei zwei gleichnamigen Gerichten öffnet die historische Zeile das richtige über die Liniennummer. Der alte Gruß fehlt nach 81 Meldungen. Auch nach dem Laden und Blättern auf der Karte bleiben beim Zurückgehen Jahr, Suche und Seite erhalten. |
| [Gerätefenster](../../native/Tal/DeviceWindow.cs) → Leistung und Test → F1 | Ein ungesicherter Entwurf ersetzt das gespeicherte Modell nicht. Bei sechs verspäteten Testantworten für das kleinste Paket empfiehlt die Hilfe, die Last zu verringern. Das erneute Speichern eines ausgeschalteten Profils oder ein Hofwechsel verhindert die spätere automatische Übernahme einer früher gestarteten Einrichtung. |
| [Pflanzenrat](../../native/Tal/PlantCounsel.cs) bei Dienstausfall | Der Ausfall beendet die offene Frage einmal. Derselbe Standort bleibt ausgewählt. Eine verspätete Antwort führt keinen Befehl aus. Die manuelle Pflege bleibt möglich. |

Der getrennte [Vergleich mit Gemma 4 E2B](../Entwicklung/KI-Pruefungen.md#direkte-gartenhilfen-mit-lokalem-dienst) prüft 126 Anfragen in drei Gartenhilfen und dokumentiert die weiteren Prüfungen von Gerätefenster, Spielfenstern und Kern mit einem echten lokalen Dienst.

Die [Prüfungen der Einrichtung](../Entwicklung/KI-Pruefungen.md#profilübernahme-und-ausfall-ohne-modellgewichte-prüfen) verwenden eine Prüfuhr, vorgegebene Antworten und einen simulierten Download. Die Erstinstallation und der zweite Start ohne Internet im entpackten Windows-Paket bleiben offen.

## Beete ablesen und den nächsten Dienst planen

[Spielcode 857858559452](https://github.com/themakina/Bloom-Prosper/commit/857858559452d8595f01213bc28d9a9b3f39b8fd23453fd0b100c9ff8c40b688) · [Prüfstand dd8e7ca87a25](https://github.com/themakina/Bloom-Prosper/commit/dd8e7ca87a25e02dbb113b72069acdffcb4e1b882f5cd8d66d9e77e053225d20) · [Linux-Protokoll](Tests31/Spielgefuehl-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Spielgefuehl-Linux.txt 'Beetzeichen, Punktsaat, Pflege und Folgeschichten sowie 120 Jahre Bewuchs unter Linux. Persönliche Abnahme und Windows-Zielgerät offen.' --regen --tal-regen --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln --habitat-replay
```

**F1 · Beet und Kamera.** [Karte und Inspektor](../../native/Tal/Planner.cs) verwenden dieselben Zeichen für Reife, die Mutter einer Kreuzung, Trockenheit und Staunässe. Die Gegenproben vergleichen den Pollenspender mit der Mutter, 15 und 96 % Feuchte, Ernte, Saatgewinn und erneutes Laden. Bei der [Punktsaat](../../native/Tal/PointSeedChecks.cs) die Reifekarte offen lassen, drei Stellen markieren, Kamera drehen und zoomen. Umschalt-Klick muss den richtigen Saatpunkt entfernen. Die Ziffern bleiben vor der Prozentanzeige lesbar. Geprüft mit 120 % Schrift, Kontrast und ruhiger Ansicht.

**BP-115.03 · Belegte Beete.** Im [Beetvergleich](../../native/TalCore/Trials.cs) stehen eine vorgemerkte Entfernung und der noch offene Weg der Gartenhilfe zum Beet der Beobachtung entgegen. Vor dem Vergleich dieselben Beete in umgekehrter Reihenfolge prüfen. Eine Ablehnung erhält nach dem Laden beide Aufträge und den gesamten Hof. Eigene Pflege und begonnenes Jäten bleiben möglich. In der Gegenprobe jätet Tomke einmal, während die Figur zwei weitere Arbeiten ausführt und eine Portion Kompost verbraucht.

**F4 · Vergleich der Bedienwege.** Am ersten Tag ab 8 Uhr auf Hof 263 fünfmal mit insgesamt 19 von 20 Litern gießen und ein weiteres Beet einmal jäten. [Bedienprobe](../../native/Tal/MorningChecks.cs) und [Kernprobe](../../native/TalTests/WorkforceTests.cs) zählen getrennt.

| Weg | Pflegegesten | Organisation | Spielminuten | Lohn |
|---|---:|---:|---:|---:|
| Einzeln | 9 | 0 | 34,55 | 0,00 € |
| Morgenrunde | 3 | 0 | 34,55 | 0,00 € |
| Zwei neue Aushilfen | 0 | 13 | 30,70 | 22,32 € |

Wer dieselben Schichten erneut plant, bekommt pro Person den zuletzt gebuchten Beginn und die Dauer vorgeschlagen. In der Einzelprobe ohne Vorbelegung brauchte der Folgetag zehn Organisationsgesten. Mit Vorbelegung genügen sechs einschließlich beider Bestätigungen. Die Vormerkung kostet nichts. Nach dem Laden und Dienstbeginn entstehen genau die beiden Löhne für vier und zwei Stunden. Die Schichten bleiben gespeichert, der unverbindliche Vorschlag gilt nur in derselben Sitzung. Diese simulierten Eingaben belegen weder die persönliche Bedienzeit noch das Ziel von 25 % weniger manuellen Eingriffen.

### Bewuchs mit und ohne Neuladen

**BP-117.05.** Die [Bewuchsprobe](../../native/TalTests/HabitatTests.cs) wiederholt die Welten 263, 1 und 9331 jeweils mit 7, 14 und 28 Tagen pro Saison. Am ersten Morgen werden Radieschen gesät, am ersten Herbsttag wird ein Quadratmeter gemäht. Das Vergleichsfeld daneben bleibt bei der Mahd unverändert. Eine Fassung läuft ununterbrochen, die zweite lädt nach jeder Saison.

Bei 120 Jahren je Kalender blieben die beiden Verläufe an allen 4.320 Saisonwechseln bytegleich. Das sind 70.560 simulierte Hoftage pro Verlauf über alle neun Paare hinweg. Der Größenvergleich erfasst auch die direkte Rückspeicherung. Die Ausgabe nennt je Hof die acht Rastersummen, gemähte und ungemähte Höhe, Gehölzzellen und Speicherstände. Der Wert des verwalteten Speichers nach der Speicherbereinigung ist eine Momentaufnahme. Für die Wirtschaft mit aktiven Betrieben gilt die getrennte Prüfung BP-117.04.

```bash
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --habitat-replay 120
```

### Hörliste und Fahrten vorbereiten

**F2 · Hörliste.** In der technischen Probe erzeugt [Klangprobe](../../native/Tools/Klangprobe/Program.cs) acht Musikstücke und 39 Geräusche. Mit beiden Besetzungen entstehen 55 WAV-Dateien. Bei einer zweiten Ausgabe in denselben Ordner bleiben alle Dateien bytegleich. Dauer und leere Beurteilungsfelder wurden maschinell geprüft. Für die persönliche Abnahme einen neuen Ordner außerhalb der Arbeitskopie wählen, die Hörliste mit Lautsprechern und Kopfhörern getrennt ausfüllen und danach 30 Minuten im Spiel prüfen. Keine Hördateien oder persönlichen Listen hochladen.

```sh
dotnet run --project native/Tools/Klangprobe -c Release -- "$AUSGABE" --alle
```

**F3 · Kamerafahrten.** [Fahrfolge](../../native/Tal/VisualBenchmark.cs) im Spiel mit Bildausgabe und [Auswertung](../../native/Tools/bildvergleich.py) immer am selben Gerät ausführen. Der kurze Linux-Funktionstest mit Mesa llvmpipe bei 1280 × 720 prüfte zwei Höfe, sechs Orte, zwölf Aufwärmfahrten und 36 Wiederholungen mit jeweils vier Bildern. Er erlaubt keine Aussage zur Bildrate auf dem Zielgerät.

```bash
export BLOOM_TAL_QA=$(mktemp -d)
"$GODOT" --resolution 1280x720 --rendering-method gl_compatibility --audio-driver Dummy --path native/Tal -- --tal-bench --tal-licht --tal-fahrten --short --darstellung=1
python3 -B native/Tools/bildvergleich.py "$BLOOM_TAL_QA/kurz.jsonl" --fahrten --raw "$BLOOM_TAL_QA/Kurzfahrten"
```

Für die vollständige Windows-Messung den Stand in `BLOOM_TAL_REVISION`, das Gerät in `BLOOM_TAL_HARDWARE` und die Treiberversion in `BLOOM_TAL_DRIVER` angeben. Ohne `--short` werden 600 Bilder je Fahrt unter `Fahrten` erfasst. Die Vergleichsmessung in einem eigenen Verzeichnis mit `BLOOM_TAL_REFERENCE` auf den ersten Ordner `Fahrten` ausführen und der Auswertung mit `--gegen` die erste JSONL-Datei übergeben. Spielstände und Rohdaten bleiben lokal.

## Die eigene Erbsensorte im Gasthaus

[Spielcode f8bc5b797d35](https://github.com/themakina/Bloom-Prosper/commit/f8bc5b797d357ad7866eecaff10acbb31c9779f3b57a6ed49850cab83fdadcfd) · [Prüfstand 9917ebadc6b6](https://github.com/themakina/Bloom-Prosper/commit/9917ebadc6b6082736bae40e6041c30303a82a635c7cbf5292a12b4489c03103) · [Linux-Protokoll](Tests31/Dorfkarte-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Dorfkarte-Linux.txt 'Dorfschau, Gasthaus und gesicherte Lieferungen unter Linux. Windows-Zielgerät und persönliche Abnahme offen.' --regen --tal-regen --tal-kauf --tal-betrieb --preiswege --preisschutz --regeln --tal-regeln --logik-personal
```

| Schritt | Ablauf im Client | Nachweis im Kern |
|---|---|---|
| D1 · BP-094.04 | In der [Dorfschau](../../native/Tal/ShowChecks.cs) „Andere Charge“ öffnen, durch sechs Posten blättern und die eigene Erbse der Güte A anstelle von Premium abgeben. | [Lager und Schau](../../native/TalTests/ShowTests.cs) verlieren nur ein Stück der bestätigten Charge. Eine zwischenzeitliche Sperre, Entnahme oder ein Doppelklick führen zu keiner zweiten Abgabe. |
| D2 · BP-094.10 | Bei einem Gasthausbrief die Frist und die im Zuchtbuch hinterlegte Linie prüfen. Vertagen, Absage prüfen, annehmen und laden. | Eine vorgestellte eigene Erbsenlinie genügt auch ohne Medaille. Der [Brief](../../native/TalCore/VillageShow.cs) zeigt das Ende der ersten vollständigen Erbsensaison ab Zusage. Getestet sind 7, 14 und 28 Tage je Jahreszeit. Keine Vertragsbindung oder Vorauszahlung. |
| D3 · BP-094.11 | Von der Einladung zum Ladeschein, den Vertragshinweis beachten und an zwei Tagen je eine Erbse derselben Linie ans Gasthaus liefern. | Erst nach der bezahlten Übergabe zählt ein Tag. Andere Linie, anderes Haus, zweite Fahrt am selben Tag, verweigerte Übergabe und bloße Umlagerung bringen keinen weiteren Liefertag. Mischladung und Kühlware sind zulässig. |
| D4 · BP-094.12 | Am Gasthaus die Speisekarte lesen. Über den Brief zurückkehren. Den Gruß im Folgejahr öffnen und zur Linie wechseln. | [Chronik und Speisekarte](../../native/TalCore/Chronicle.cs) halten den Namen beim Abschluss über 65 Lagerwechsel, Umbenennung, letzte Saatportion und zwei Jahreswechsel fest. Die Lohnbuchung bleibt einmalig, ausgeblendete Vorhaben bleiben verborgen. |

**Schutz der Lieferungen.** [Preisprobe](../../native/TalTests/PriceTests.cs) und [Ladeschein](../../native/TalCore/Freight.cs) prüfen BP-066.07 und BP-115.03 bei veränderter Beladung, Empfänger, Fahrer, Ziel, Vorlage und Restpreis. Eine Centverschiebung zwischen Haushalten bei gleicher Summe von 42,00 € stoppt die Übergabe. Sind 37,81 € bereits bezahlt, bleibt es bei diesem Umsatz. Nur die unbezahlte Restladung kehrt zurück. Geprüft sind auch doppelter Abbruch und teilweiser Verfall.

**Personal.** [Erntekiste](../../native/TalTests/WorkforceTests.cs) und [Logikprüfung](../../native/TalTests/LogicAudit.cs) erkennen bei einer kräftigen Aushilfe acht Radieschen als zulässige Handladung. Neun brauchen die tatsächlich belegte Schubkarre. Auch nach Stopp bleibt die Karre bis zur Einlagerung gebunden.

Logikprüfung · 10 Zufallshöfe · 25000 Schritte · 10429 ausgeführt · 8039 abgelehnt · 1010 Speicherstände · 21682 Auskünfte, 21367 auf dem laufenden Hof · 1323 Tageswechsel · 0 Befunde

Der Langlauf zählt automatisch erzeugte Handlungen. Ob Spielende die Einladung verstehen und sich im nächsten Frühjahr an die Sorte erinnern, bleibt persönlich zu prüfen. Die Wahlprojekte E1 bis E4 bleiben davon abhängig.

## Absatz vor der Saat und nach der Ernte

[Spielcode bef25f7c2a8e](https://github.com/themakina/Bloom-Prosper/commit/bef25f7c2a8eecea905c442e17da9476d4daeb360d37e584a48235660775a3b6) · [Prüfstand 7963769e3f26](https://github.com/themakina/Bloom-Prosper/commit/7963769e3f26d9231893529f14ee4fda3610c0ece1c14cb6b5a58f72a8e68915) · [Linux-Protokoll](Tests31/Erntevorrat-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Erntevorrat-Linux.txt 'Saatplan, Verwertung und Ausbau auf zwölf Höfen. Windows-Zielgerät und persönliche Abnahme offen.' --regen --tal-regen --tal-kauf --tal-betrieb --balance-bilanz --balance-wirkung --preiswege --preisschutz --regeln --tal-regeln
```

| Aufgabe | Probe | Ergebnis und Grenze |
|---|---|---|
| P0 · BP-066.03, BP-115.03 | Die [Vorratsprobe](../../native/TalTests/LogisticsTests.cs) liefert sechs Äpfel bei einem regionalen Engpass. Nach Regelwechsel und Laden beide Konten und den Vorrat prüfen. | Die Kasse enthält genau den Erlös der Fahrt. Drei Stück bleiben am Folgetag. Ein angeblicher Neukauf aus dem Vortagsbestand, ein siebtes Stück und fremde Bestände werden abgewiesen. |
| C2 · BP-106.04, BP-066.06 | Im [Saatplan](../../native/Tal/ShopChecks.cs) Absatz prüfen, neu laden, Vorrat und Güte ändern. Die Abholabende einzeln mit dem [Vertragskern](../../native/TalTests/DealTests.cs) abgleichen. | Von sechs erwarteten Erbsen dienen vier der Deckung. Zwei sind ohne Zusage. Der heutige Geldbeutel des Käufers garantiert keinen Erlös. Ein negativer Gesamtsaldo ist keine Strafe je Abend. |
| C3 · BP-065.15, BP-068.01, BP-070.01 | Im [Chargenfenster](../../native/Tal/KitchenPlanChecks.cs) Lieferung, Einlagerung und Küche mit der gleichen Auswahl vergleichen. Vor der Bestätigung Wasser entziehen und die betroffene Vertragsmenge prüfen. [Vom Saatplan bis zur Suppe](../../native/TalTests/WorkshopTests.cs) beide Lieferungen und den Rest getrennt abrechnen. | Je sechs Erbsen an Tag 5 und 6 für je 72,72 €, einmal 14,54 € Bonus. Zwei weitere Erbsen ergeben eine Suppe an Tag 8. Die 18,55 € für direkte Lieferung fließen ausschließlich auf dem Vergleichshof. |
| C4 · BP-071.09, BP-094.08, BP-117.03 | Die [Bilanzprobe](../../native/TalTests/BalanceTrials.cs) mit `--balance-bilanz 12 168` wiederholen. Dann `--balance-wirkung 12 168` getrennt mit `paare`, `wege` und `kontrolle` starten. | Die Vorschau verändert die Tagesstände nicht. [Ergebnisse der drei Versuche](../../GAME_BALANCE.md#wann-lohnt-sich-erbsensuppe) getrennt auswerten. Nur die Kombination erreicht alle Versuchskriterien. Persönliche Bedienzeit und Kaufentscheidungen bleiben offen. |

## Vorhaben, Erbsengärten und Hofbilanz

[Spielcode ec64e21d7a76](https://github.com/themakina/Bloom-Prosper/commit/ec64e21d7a7641d4cd91461c9f6306fb564fb8ad44b3f561c64a379c76655720) · [Prüfstand f5e2d4d3da0d](https://github.com/themakina/Bloom-Prosper/commit/f5e2d4d3da0d625e131d9d69917f807111b6d08ddcf69b9495f6658cf953198a) · [Linux-Protokoll](Tests31/HofzieleSpiel-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . HofzieleSpiel-Linux.txt 'Ziele, Rückwege, Erbsengärten und Tagesbilanzen unter Linux. Windows-Zielgerät und persönliche Abnahme offen.' --regen --tal-regen --tal-kauf --tal-rueckwege --tal-betrieb --balance-bilanz --preiswege --preisschutz --regeln --tal-regeln
```

| Aufgabe | Reproduzierbarer Ablauf | Messung und Grenze |
|---|---|---|
| A5 · BP-115.03 | [Mischabholung](../../native/TalTests/HallTests.cs) vor dem Laden abbrechen, Schichtfahrt neu vergeben und zwei Fahrten abrechnen. [Pflege](../../native/TalTests/MorningTests.cs) zweimal unterbrechen und fortsetzen. | Der Hinweg bleibt geleistet. Die offene Fahrt wird frei. In der Pflege stimmen Zeit und Verbrauch mit der Vergleichsrunde überein. Die Tests gelten für diese Übergaben. |
| B2 · BP-031.02, BP-133.01, BP-136.03 | [Saatplan](../../native/Tal/ShopChecks.cs) einer Teilfläche zum unbezahlten Warenkorb und zurück, [Kühlware](../../native/Tal/FreightChecks.cs) auf Seite zwei über Absatz und Tour zurück zur Charge. | Vor der Korrektur sprang die Kamera von (1,75 / 2,4) auf (2,5 / 2) und die Saatseite von drei auf zwei. Jetzt bleiben Kamera, Seite, Suchfilter und Tastaturziel erhalten. Werden zwei von drei Äpfeln gesperrt, verfällt der alte Vergleich. Der freie Apfel kann erneut verglichen werden. |
| B2 · BP-030.02, BP-134.03 | [Leuchte und Beet](../../native/Tal/FreeBuildChecks.cs) in beiden Baureihenfolgen laden. In dieselbe Meterzelle auf den freien Streifen, die Leuchte und den Beetrand klicken. | Reihen und Pflege beginnen nur auf der tatsächlich getroffenen Fläche. Die Lücke bleibt frei. |
| B3 · BP-094.09 | [Eigene Vorhaben](../../native/Tal/StartChecks.cs) auswählen, verbergen, laden, wieder anzeigen und abwählen. Die Erbsenlinie über Saatbank, Samenreife, Ersatzbeet und laufenden Vergleich verfolgen. | Die Auswahl löst keinen Auftrag aus. Bei leerer Haushaltskasse erscheint der Bedarf ohne Verkaufszusage. Fällige Ware hat Vorrang. Die Wasserbilanz bleibt freiwillig. |
| B4 · BP-038.13, BP-039.01 | [Im Schaugarten](../../native/Tal/VisualChecks.cs) über das Hofbuch oder F2 je einen freien Platz wählen. A und B nach der Ernte laden. [Vier Verkäufe](../../native/TalTests/TrialTests.cs) getrennt im Kern ausführen. | Ein belegter Platz, ein konkurrierend geänderter Ausgangshof oder ein Abbruch legt keinen fremden Versuch an. Eine vor dem Wechsel geänderte Zielwahl bleibt erhalten. Die Kernverkäufe sind keine automatischen Aufträge im Schaugarten. |
| C1 · BP-071.09, BP-117.03 | [Zwölf Ausgangshöfe](../../GAME_BALANCE.md#was-bringt-der-ausbau-pro-arbeitsstunde) über je 168 Tage für Wachstum und Ausbau zweimal fortsetzen. | 48 Durchläufe. Kassen und Mengen je Artikel sind abgestimmt. Zusätzliche Küchenprobe mit zwei Beeren und einem Glas. |

**Zwei Fenstergrößen.** Für den Rückweg galt der unveränderte Stand [7dc14acd](https://github.com/themakina/Bloom-Prosper/commit/7dc14acd77694b4f56c1e2834eefd2e2773dde51e0e058445eebff29f00d3564). Der gesonderte [Rückwegtest](../../native/Tal/FaceChecks.cs) lief zusätzlich unter Linux mit Godot 4.8, Mesa llvmpipe und OpenGL im virtuellen X11-Fenster bei 1280 × 720 und 1920 × 1080 mit 120 % Schrift. Die Eingaben für Maus und Tastatur sind simuliert. Ein Suchfeld verarbeitet die Texteingabe ohne Weltaktion. Das Ergebnis belegt keine Bildrate auf einer Grafikkarte und keine persönliche Lesbarkeitsprüfung.

```bash
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --fixed-fps 60 --resolution 1280x720 --rendering-method gl_compatibility --audio-driver Dummy --path native/Tal -- --tal-check --tal-rueckwege --darstellung=0
```

**Erbsenvergleich.** Bei zehn Litern pro Beet ergaben sich in der ersten Ernte zwei Erbsen aus Handelssaat und drei aus der vorbereiteten Linie, alle Güte A. Bei gleicher Saat und zwei Wasserprofilen waren es jeweils zwei Stück der Güte A. Der Aufwand für Saatersatz und Aufbereitung betrug 10,50 € und 11,95 €. Die Differenz von 1,45 € betrifft diesen Versuch. Die Erbse hat keine eigene Schadschwelle für den gemessenen Salzgehalt. Die Anzeige liefert Teilkosten und garantiert weder Mehrertrag noch bessere Güte. Weitere Ernten und die Entscheidungen neuer Spieler bleiben zu prüfen.

## Hinweise zu Saat, Zucht und Vorrat

[Spielcode bdfa82026887](https://github.com/themakina/Bloom-Prosper/commit/bdfa82026887ddad9a4fe1bee9d0b41d9102116bca401564d398b9245aa89922) · [Prüfstand fef503167706](https://github.com/themakina/Bloom-Prosper/commit/fef503167706d6a942f9daf9135ffb044f709a2b4565de0d54b78565c2df6382) · [Linux-Lauf](Tests31/Hofhilfe-Linux.txt) · [Entwicklungsplan](../../ROADMAP.md#vom-ersten-verkauf-zur-eigenen-sorte-im-dorf)

```bash
bash native/Tools/einzelnachweis.sh . Hofhilfe-Linux.txt 'Sechs Testhöfe, Zucht, Saatplan, Kühlwege, Übergabe. Linux ohne Bildausgabe. Windows und persönliche Prüfung offen.' --regen --tal-regen --tal-kauf --tal-betrieb --mind --tal-mind --preiswege --preisschutz --regeln --tal-regeln
```

**Ausgangslage.** Drei Gegenproben mit Startwert 263 lieferten auf den Quellständen b5b6a662 und d5740e75 dieselben Widersprüche. [Die ursprünglichen Ergebnisse](https://github.com/themakina/Bloom-Prosper/pull/134) betreffen die Empfehlung, die Behandlung der Kreuzung im Vertrag und das Lager für die Marktmenge. Zusätzlich löste der Klick neben dem Saatplan nach dem Einkauf einen ungewollten Auftrag aus.

| Plan | Prüfschritt und Ergebnis | Grenze |
|---|---|---|
| A1 · BP-115.02 | [Sechs Höfe](../../native/TalTests/StoreTests.cs) je zweimal laden und fortsetzen. Ausgangszustand mit Saat, Ware, Geld, Zeit und Aufträgen, Erwartung und Ergebnis stehen je Hof unter „Testhof“ in der ungekürzten Konsolenausgabe. | Vorgegebene Testdaten, darunter eine Lieferung um Mitternacht und ein Hof mit 60 Beeten. |
| A2 · BP-038.06, BP-066.06, BP-136.10 | [Erbsen](../../native/TalTests/BreedingTests.cs) liefern vier freie und zwei bedingte Stücke. Die [Bedienprobe](../../native/Tal/BreedingChecks.cs) bricht eine Frischernte ab, lädt die Kreuzung, verwirft eine alte Bestätigung und erntet bei zwei Freigaben nur einmal. | Der allgemeine Ertragsausblick kann die biologische Ernte nennen. Maßgeblich für die Lieferung ist die freie Menge. |
| A3 · BP-031.02, BP-136.08 | [18 Saatfälle](../../native/TalTests/GuideTests.cs) vergleichen 4, 8 und 12 m² bei zwei Dichten und drei Vorratsmengen. Der [Rückweg vom Einkauf](../../native/Tal/ShopChecks.cs) prüft Klick und Ziehen, Esc und Freigabe. | Vollständige Maus- und Tastaturprobe mit großen Schriften auf dem Zielgerät bleibt offen. |
| A4 · BP-064.03, BP-065.15 | [Haus und Kühlzelle](../../native/TalTests/SalesPathsTests.cs) getrennt und gemischt prüfen. Der [Bedienweg](../../native/Tal/FreightChecks.cs) vergleicht drei gekühlte Äpfel, plant eine Umlagerung und verwirft sie ohne Zahlung. | Der Markt braucht sowohl freie Hausware als auch Käuferbudget. |
| A5 · BP-115.03 | [Konkurrenz um eine Charge](../../native/TalTests/HaulTests.cs) bei Vertrag, Küche und Verkauf. Die zusätzliche Probe vergleicht Rückweg und Teilverkauf nach Laden. Weitere Proben zu Mischabholung, Rampenwechsel und Pflege stehen im selben Lauf. | Noch offen sind vollständige Zeitbilanzen je Übergabe an der Rampe und bei verschobenen Pflegeschritten. |

Persönliche Beobachtungen werden gesondert [im Prüfplan](../../TESTING.md#unbegleiteter-einstieg-und-windows-vergleich) festgehalten. Der Modellprüfdienst in diesem Lauf arbeitet mit festgelegten Antworten.

## Sechs wiederholbare Hofstände

Die Tabelle zeigt den Ausgangszustand und den Vergleich zweier unabhängig geladener Fortsetzungen je Hof. Die Spielminute ist auf eine Nachkommastelle gerundet. Die Kennungen der Saat, Waren und Aufträge stammen aus dem Spielstand. Der vollständige Release-Lauf gibt die Rohwerte mit `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll | grep '^Testhof '` aus. Das automatisch gekürzte Prüfprotokoll erfasst das gemeinsame Ergebnis als „SECHS HÖFE“.

| Hof | Startwert, Zeitpunkt und Kasse | Beete, Vorrat und Aufträge | Erwartung | In beiden Fortsetzungen gemessen |
|---|---|---|---|---|
| Erstverkauf | Startwert 273 · Tag 3 · Spielminute 429,7 · Kasse 32,00 € | Beete 1 · Saat carrot × 2, radish × 3 · Ware radish Güte 1 Lager 0 × 1 · Aufträge keine | Ein Marktgang übergibt das erste Stück und bucht den angebotenen Betrag einmal. | Erlös 13,49 €, Rest 0 Stück |
| Saatmangel | Startwert 263 · Tag 1 · Spielminute 427,1 · Kasse 32,00 € | Beete 1 · Saat radish × 1 · Ware keine · Aufträge 3/visit × 1 | 8 m², zwei Portionen nötig, eine verfügbar, keine Abbuchung. | Bedarf 2, frei 1 · Zu wenig Saatgut. Für 8 m² brauchst du 2 Portionen, 1 frei. |
| Kreuzung | Startwert 263 · Tag 1 · Spielminute 447,5 · Kasse 200,00 € | Beete 3 · Saat carrot × 2, radish × 4 · Ware keine · Aufträge 4/visit × 1 | Drei gleich gute Beete, vier Stück frei, zwei nur bei Aufgabe der Kreuzung. | Beet 184, freie Ernte 4, bedingt 2 |
| Kühllager | Startwert 263 · Tag 1 · Spielminute 434,1 · Kasse 382,50 € | Beete 0 · Saat carrot × 2, radish × 4 · Ware apple Güte 1 Lager 184 × 3 · Aufträge keine | Drei gekühlte Äpfel, kein Marktangebot am Haus, direkter Dorfweg möglich. | Kühlzelle 184 mit 3 Stück, am Haus 0, Dorfrunde 3 |
| Übergabe um Mitternacht | Startwert 263 · Tag 4 · Spielminute 1439,0 · Kasse 14,00 € | Beete 1 · Saat carrot × 2, radish × 3 · Ware radish Güte 1 Lager 0 × 1 · Aufträge 1/load × 1, 1/sell × 1, 2/meet × 1, 4/visit × 1 | Bei Tageswechsel noch keine Zahlung, danach genau 10,92 €. | Tag 5, Gutschrift 10,92 €, Rest 0 Stück |
| Großer Betrieb | Startwert 263 · Tag 1 · Spielminute 659,7 · Kasse 32,00 € | Beete 60 · Saat carrot × 2, radish × 60 · Ware keine · Aufträge 0/sow × 60 | 60 Beete mit je einer reservierten Saatportion, nach Ausführung kein Rest. | Bestellt 60, freie Saat 0, offene Aufträge 0 |

## Grasnarbe an der Hofleuchte

[Spielcode 7bddca8426b7](https://github.com/themakina/Bloom-Prosper/commit/7bddca8426b7f7e8e123dc5984f8feebd5a4d1dc979a6d18ccc544c61746d0ee) · [Prüfstand 970f70c85d7e](https://github.com/themakina/Bloom-Prosper/commit/970f70c85d7e5d7e695d569aec8dcbf2b06a01fb6ea06a47d95e6be8d4f727c9) · [Linux-Lauf](Tests31/Sockelgras-Linux.txt)

```bash
bash native/Tools/einzelnachweis.sh . Sockelgras-Linux.txt 'Beet, Leuchte und Rasen im selben Bodenmeter. Linux ohne Bildausgabe. Windows und persönliche Prüfung offen.' --regen --tal-regen
```

**BP-021.02 und BP-101.02.** [SOCKELGRAS](../../native/Tal/FreeBuildChecks.cs) prüft in beiden Baufolgen nach dem Laden den Ausschnitt am Lampenfuß, die freie Graslücke und das benachbarte Beet. [Die Grasmaske](../../native/Tal/Sod.cs) nutzt den gedrehten Versatz und den Radius des Lampenmodells. Bei Pflanzkübeln gilt der untere Stellring als Näherung. Die automatische Probe liest Maskenwerte. Sichtprüfung auf Windows, unterschiedliche Kübel und die Übergänge an schrägen Wegen bleiben offen.

## Punktwahl am Beet und Namensfolge

[Spielcode 3d16e57ee50c](https://github.com/themakina/Bloom-Prosper/commit/3d16e57ee50cfef446e89824bda564cc13057e75bf95f05410c30089667eecd3) · [Prüfstand f7cc32257f09](https://github.com/themakina/Bloom-Prosper/commit/f7cc32257f094cbdb93904718801dfb6eaee80392ff5512413d6f5cbf05401ba) · [Linux-Lauf](Tests31/Punktwahl-Linux.txt)

Auf dem sauberen Spielcode mit gesetztem GODOT aus dem Projektstamm ausführen.

```bash
bash native/Tools/einzelnachweis.sh . Punktwahl-Linux.txt 'Punktwahl am Beet und Namensfolge, Erdsaum, Ortsbedarf, Standort und Marktschild ohne Download oder Inferenz. Linux ohne Bildausgabe. Windows und persönliche Prüfung offen.' --regen --tal-regen --mind --tal-mind --geraeteprobe
```

**BP-134.03, BP-030.02, BP-031.01 und BP-135.** FEINTREFFER prüft in [FreeBuildChecks](../../native/Tal/FreeBuildChecks.cs) eine Leuchte neben dem gezeichneten Beetrand im selben Meter. Beide Baufolgen werden nach dem Laden verglichen. Berührung ist im geprüften Fall zulässig, ein Zentimeter Überlappung gesperrt. Freier Boden dazwischen trifft keines der Objekte. Am Beet werden Linksklick, Rechtsklick und Doppelklick geprüft. Der Dichtevergleich und die Pflegeauswahl treffen das Beet. Die Punktsaat verbraucht in der Vorschau keine Saat. Die bestätigte Saat belegt einen Pflanzplatz mit Radieschen und verbraucht eine Portion. Die Auswahl ändert keine Wege oder Baugrenzen.

**BP-058.13.** ORTSBEDARF prüft die Rechnung für den Tagesabschluss. Bei 30 Punkten Anziehung und 3,79 € Hofkäufen fehlen noch 0,21 €, bei 3,99 € nur ein Cent. Die Gegenprobe lädt eine wirkliche Lieferung und vergleicht den Hofzustand vor und nach der Auskunft. Der Betrag ist eine Bedingung, keine zugesagte Bestellung.

**BP-134.02 und BP-106.01.** BEETMESSPUNKT öffnet in [GardenChecks](../../native/Tal/GardenChecks.cs) nach dem Laden ein L-Beet, dessen Mitte frei ist. Der Standort bleibt beim ausgewählten Beet. Verlauf und Pflege sind ohne Pflanzenrat erreichbar.

**BP-058.14.** NAMENSFOLGE vergleicht in [VillageTests](../../native/TalTests/VillageTests.cs) je 95 Vorgaben für Ort und Person vor und nach dem Laden. Die erzeugten Namen können sich wiederholen. Die erweiterte Probe NAMENSVORSCHLAG prüft mit kontrollierten Antworten die Lastsperre und den Neustart der Folge. Sie liest das [Marktschild](../../native/Tal/HallChecks.cs) vor der Bestätigung, danach und nach dem Laden.

**BP-101.02.** Die wiederholte Probe GRASKANTE enthält [NarrowBankChecks](../../native/Tal/SketchChecks.cs). Bei einer großen Kontur mit einem zwei Zentimeter tiefen Steg bleiben die Zahlen der Eckpunkte und Dreiecke jeweils bei höchstens 128.000. Die projizierte Fläche darf um weniger als 0,001 m² vom Umriss abweichen. Sichtprüfung und Feinkollisionen bleiben offen.

## Beetrand, Pflanzenrat und Ortsleben

[Spielcode 49fd65c62389](https://github.com/themakina/Bloom-Prosper/commit/49fd65c623899f75584ef7a91a5135b27011cbbf2d4053515cd44e37cf7d1ead) · [Prüfstand 9590d3f7618f](https://github.com/themakina/Bloom-Prosper/commit/9590d3f7618f62a0c4b55f49bb35eb1dcf3a7c2f9a215824f761efbaa473a58c) · [Linux-Lauf](Tests31/GrasUndModell-Linux.txt) · [KI-Prüfungen](../Entwicklung/KI-Pruefungen.md#einrichtung-und-pflanzenrat-im-entwicklungsstand-prüfen)

**BP-030.02 und BP-101.02.** GRASKANTE vergleicht am geladenen S-Beet beide Einbuchtungen mit der Grasfläche bei vier Dichtestufen. Die [Geometrieprobe](../../native/Tal/SketchChecks.cs) prüft den abgestuften Erdsaum, den Wechsel des Umrisses innerhalb desselben belegten Meters und die wieder freie Fläche nach dem Abriss. Die Sichtprüfung in Bewegung und die Prüfung fein aufgelöster Kollisionen bleiben offen.

**BP-032.13, BP-081.01 bis BP-081.03, BP-081.05 und BP-084.01.** Die [Fensterproben](../../native/Tal/GardenChecks.cs) arbeiten mit kontrollierten Antworten. RATZUGANG prüft direkte Beetpflege und Standort ohne Modell, eine verspätete Rückmeldung nach Abbruch, einen fehlenden Dienst sowie Öffnen und Entzug des Pflanzenrats ohne Auftrag. MODELLSETUP prüft die drei CPU-Profile, die Bestätigung vor dem Download, den Paketwechsel, den Abbruch und die Grenzen der lokalen Modellliste. Es werden keine Modelldateien heruntergeladen. Windows-Installation, Offline-Start und echte Inferenz sind eigene Prüfungen.

**BP-058.13 und BP-065.10.** TAGESRHYTHMUS vergleicht im [selben Ort mit Startwert 263](../../native/TalTests/VillageTests.cs) je einen Spieltag in Schritten von je einer halben Spielminute. Die Probe erfasst Rundgänge und die über alle Besucher summierte Zeit am Regal. Sie vergleicht auch das Gehtempo, den Heimweg und die Standorte nach dem Laden während des Spaziergangs. Die Besuche lösen keine Buchung aus.

| Wetter | Rundgänge | Personenminuten am Regal |
| --- | ---: | ---: |
| Sonne | 9 | 1014,5 |
| Regen | 6 | 506 |
| Schnee | 5 | 367,5 |

**BP-058.14.** ORTSNAMEN prüft den bestätigten Ortsnamen und den Rufnamen eines Bewohners nach dem Laden. Gründungsname, laufender Weg und Buchungen bleiben erhalten. NAMENSVORSCHLAG prüft im [Ortsfenster](../../native/Tal/HallChecks.cs) die Gerätesperre, die Lastgrenze, zwei Varianten, die Übernahme, das Laden, den Zielwechsel, Abbruch, Widerruf und Schließen. Die kontrollierte Antwort erlaubt keine Aussage zur sprachlichen Qualität eines laufenden Modells.

## Weltstart und Marktviertel

[Spielcode cf8df7eae449](https://github.com/themakina/Bloom-Prosper/commit/cf8df7eae449cc85c0a062efbf87b1d78a7ee19e4040686cb97f6ec4d26fe91d) · [Prüfstand 7b86ac1a9b7c](https://github.com/themakina/Bloom-Prosper/commit/7b86ac1a9b7c573261a8741ea010e16f898270a9ff4b0781d9e88ee303173418) · [Linux-Lauf](Tests31/Marktviertel-Linux.txt) · [Spieltipps](SPIELTIPPS.md#das-marktviertel-erkunden)

**BP-006.02 und BP-011.02.** Die Probe WELTSEED startet auf einem freien Platz mit „Frühlingswiese“, lädt den Hof und vergleicht seine Lage mit dem Start über 1683439629. Sie prüft auch Schreibweisen des Umlauts, Zahlengrenzen, unzulässige Eingaben und das erneute Würfeln. Die Probe Wohnviertel erfasst bei 128 Starts alle 20 Kombinationen aus vier Drehungen und fünf Marktlagen. Für jede Kombination vergleicht sie nach dem Laden Wohnhäuser, Kassenposition und Weg vom Hof.

**BP-058.13.** ORTSWACHSTUM prüft Hofverkauf, Baustopp und Zuzug nach drei geeigneten Tagesabschlüssen mit zwischenzeitlichem Laden. ORTSARCHIV prüft einen Tag ohne Einnahmen nach Kürzung des Haushaltsbuchs. Die Speicherprüfung lehnt erfundene Hofkäufe von 1 € und 900 € ab. Der unveränderte Beleg bleibt ladbar.

**BP-106.03 und BP-065.10.** MARKTKARTE prüft den Klick auf das Fachmarktsymbol, das Kameraziel und die unveränderte Position und Kasse der Hofperson. FACHMARKTLEBEN prüft am versetzten Markt unter anderem Baugrenze, Haus und Standort einer Person, Blickrichtung beim Stöbern, die drei Kassenanzeigen und die Nachtruhe. Die vier kaufenden Haushalte und die zusätzlichen Besucher haben getrennte Rollen.

Der Linux-Lauf belegt keine persönliche Sichtprüfung unter Windows. Offene Gegenproben sind der Kartensprung bei großer Schrift und die Sichtbarkeit bei dichtem Gedränge vor der Tür und an Regalen. Das Wachstum am Kartenrand nach BP-012 bleibt offen.

## Zwei Kulturen und Pflegepunkte

[Spielcode 42ce2e071d6b](https://github.com/themakina/Bloom-Prosper/commit/42ce2e071d6b26e7acc8fd08f0230d924cf98a10c07c57fadf294590f0fef630) · [Linux-Lauf](Tests31/Mischpunkte-Linux.txt) · [Spieltipps](SPIELTIPPS.md)

**BP-031.01 und BP-031.04.** Im Einzelmodus auf einem leeren Beet die Kultur wechseln und von Hand weitersetzen. Der Kern prüft senkrechte und waagerechte Teilung, Saatvorrat, Grenzabstand und unveränderte Flächen bei Ablehnung. Die Spielprobe vergleicht nach dem Laden die Wurzelorte beider Arten mit ihren Modellen. Bewässerung und die beiden Ernten betreffen jeweils den gewählten Teil. Verschachtelte Pflanzenarten im selben Bodenmeter bleiben offen.

**BP-134.03 und BP-135.** Auf drei Beeten nur die beiden äußeren für die Morgenrunde markieren. Abwahl, Rücknahme, Hofwechsel, Jäten, Kompost, Wasser und Ernte mit dem mittleren Beet als Gegenprobe prüfen. Der Entwurf löst keine Arbeit aus. Die Pflege betrifft jeweils den gewählten Bereich. Das Spiel rechnet in der Runde mit dem Wasserbedarf und der eingestellten Rücklage.

Der Lauf prüft den nativen Client unter Linux ohne Bildausgabe. Persönliche Sichtprüfung unter Windows und Bedienprobe mit großer Schrift bleiben offen.

## Saat nach Maß und blühende Wiesen

[Spielcode e06a8016c212](https://github.com/themakina/Bloom-Prosper/commit/e06a8016c212f2b118dcc03108a90df80958533fd29b91785fbf88978ab84caf) · [Linux-Lauf](Tests31/Wiesenblueten-Linux.txt) · [Spieltipps](SPIELTIPPS.md) · [Materialien](GRAFIK.md#beetboden-aus-fotografien)

**Entwicklung nach 1.4.0.0.** Der Linux-Lauf prüft Spielkern, Bedienung und dreidimensionale Geometrie im nativen Spiel ohne Bildausgabe. Die Zahlen beziehen sich auf die dokumentierten Probehöfe.

| Bereich | Geprüfte Folge | Ergebnis |
|---|---|---|
| BP-030.02 · Freies Malen | Den Rundpinsel auf 10, 20, 30, 60, 100, 200 oder 300 cm stellen und 21 cm einzeln eingeben. Ein S mit einem zweiten Strich schließen. | Eine Lücke von 12 cm bleibt offen. Beim Verbinden füllen sich beide eingeschlossenen Flächen, die äußeren Buchten bleiben frei. Die Rücknahme stellt den offenen Strich wieder her. |
| BP-031.01 · Einzelne Pflanzen | Im S drei Radieschen markieren, eine Nummer gezielt entfernen, den Punkt neu setzen und die Aussaat bestätigen. | Die Vorschau bindet keine Saat. Die Figur verbraucht eine Portion. Nach Laden stimmen die drei Wurzelpositionen im Spielkern und im 3D-Modell. |
| BP-031.01 · Anzahl und Abstände | Drei Pflanzen verteilen, die Zahl ändern und vor dem Säen zur Einzelwahl wechseln. Ungültige Eingaben prüfen. Reihendichte je Profil und Kultur speichern. | Die Zahl ändert die Vorschau. Die bestätigten Orte bleiben erhalten. Unvollständige, zu große oder gebrochene Eingaben lösen keinen Auftrag aus. „Vorgabe erben“ hebt nur die Ausnahme der Kultur auf. |
| BP-039.01 · Beetvergleich | Auf je 8 m² drei und 32 Radieschen säen. Den Versuch laden und die Ernte im Archiv vergleichen. | Eine beziehungsweise zwei Saatportionen. Der Versuch weist die tatsächlich gesetzte Pflanzenzahl aus. |
| BP-046.03 und BP-101.02 · Wiese | Einzelne blühende Stellen ohne Randschutz mähen, andere Standorte vergleichen und vor sowie nach dem Schnitt laden. | Der Schnitt entfernt die dortigen Blüten. Sie können mit dem Bewuchs zurückkehren. Die vier Grasdichten ändern die vorhandenen Fundorte der nutzbaren Pflanzen nicht. |
| BP-046.07 · Löwenzahn | Eine eigene Pflanze über die Vegetationskarte finden und pflücken. Satt, gemäht, erneut angeklickt und während des Anmarschs geladen gegenprüfen. | Im geprüften Fall sinkt der Hunger um fünf Punkte. Kein zweiter Nutzen nach Pflücken oder Mahd. Eigene Ausbreitung der Art, Küche und Bestäuberwirkung sind offen. |
| BP-101.01 · Erde | 128 Materialkarten, alle 101 Feuchtewerte und einen schnellen Profilwechsel prüfen. | Die fünf 4K-Karten des Beetbodens wechseln gemeinsam. Bei reduzierten Einstellungen werden die passenden kleineren Texturen gebunden. |

Eine separate Bildprobe mit Godot 4.8 unter Linux (Mesa mit Software-Rendering, 1600 × 900, Kompatibilitätsmodus) verwendete den Spielcode 1472333b mit vorübergehender Kamerasteuerung und simulierten Mausereignissen. Ein 60 cm breiter Strich mit 82 Eingaben ergab ein S mit 7,4009 m². Bei der Vorgabe von 14 Radieschen lagen nach dem Laden alle 14 Wurzelorte im Beet.

Die persönliche Abnahme unter Windows, Bildzeiten und tatsächliche Speicherbelegung auf der Zielgrafikkarte sowie der Vergleich sehr schmaler Beete bei Reife bleiben offen.

## Freies Zeichnen und Rasterwahl

[Spielcode cd5aa206af8f](https://github.com/themakina/Bloom-Prosper/commit/cd5aa206af8fbbe5c5015e143315117d73ee562a84e22369bd3f2dd3d351dfaa) · [Linux-Lauf](Tests31/FreiesZeichnen-Linux.txt) · [Spieltipps](SPIELTIPPS.md#wie-male-ich-ein-beet-oder-eine-mähspur)

**Entwicklung nach 1.4.0.0.** Die Eingabeproben im nativen Spiel laufen auf Linux ohne Bildausgabe. Die persönliche Prüfung mit Maus und Tastatur unter Windows bleibt offen.

| Bereich | Geprüfte Folge | Ergebnis |
|---|---|---|
| BP-030.02 · Freies Beet | Eine runde Fläche malen, mit dem Radierer seitlich ausschneiden und das Beet anlegen. | Die Mondsichel hat 60 Randpunkte und 4,0092 m². Die Prüfung verwendet keine Formvorlage. Fläche und Auftrag bleiben nach Laden erhalten. |
| BP-013.04 und BP-030.02 · Entwurf | Den Umriss selbst zeichnen, vormerken, laden und anlegen. | Die Kontur mit acht Punkten hat 12,9884 m². Zwei getrennte Pinselspuren lassen sich gemeinsam auf den Zentimeter versetzen. |
| BP-015.01, BP-016.06 und BP-017.01 · Wege und Zäune | Freie Endpunkte, Freihand, Punktfolge, Kurve und Raster vergleichen. | Laden und Rücknahme erhalten die Abrechnung. Ein gerader Holzzaun über 1 m kostet 2 €, über 3 m 6 €. |
| BP-021.02, BP-034.03 und BP-105.01 · Standort | Freie Klicks, Gebäudeabstand, Baumstandort und bewusst gewähltes Raster prüfen. | Der freie Standort übersteht die Bauphase. Belegung und Zugänge bleiben verbindlich. |

## Feine Beete und freie Geländespuren

[Spielcode c46ed9cde697](https://github.com/themakina/Bloom-Prosper/commit/c46ed9cde697bddee62b7c3254ed37245201ce633206e3340fa47dfa2bba259e) · [Linux-Lauf](Tests31/Feinpinsel-Linux.txt) · [Spieltipps](SPIELTIPPS.md#wie-male-ich-ein-beet-oder-eine-mähspur)

**In Entwicklung nach 1.4.0.0.** Der Linux-Lauf prüft Spielkern, Eingaben in Godot ohne Bildausgabe und Hilfeziele. Sechs Proben betreffen die Pinsel.

| Bereich | Geprüfte Folge | Ergebnis |
|---|---|---|
| BP-030.02 · Beetfläche | Mit 10 cm Breite zeichnen, einen Punkt radieren, zurücknehmen und die Reihe verlängern. | 49 Pixel reichen nicht. Bei 50 Pixeln ist ein Beet mit 0,50 m² bereit. Vormerken, Laden und Anlegen erhalten die Spur. Die Aussaat verbraucht eine Portion für zwei Radieschen. |
| BP-030.02 · Grenzen | Zwei Inseln auf getrennten und auf gemeinsamen Bodenmetern anlegen. Entwürfe mit 4.096 und 4.097 Pixeln vergleichen. | Ein gemeinsam beanspruchter Bodenmeter oder ein Pixel über der Grenze sperrt die Freigabe. Die Ablehnung bucht keinen Teilauftrag. |
| BP-030.02 und BP-046.03 · Eingabe | Beim Beet 3 m eintippen und sofort malen. Beim Beet und beim Mähen mit gedrückter Taste ein Fenster überqueren. | Schon der erste Strich nutzt die neue Breite. Nach dem Loslassen auf der Wiese bleiben zwei sichtbare Abschnitte ohne Verbindung. Loslassen im Fenster oder Esc verwirft nur den laufenden Strich. |
| BP-013.04 · Gelände | Einen Winkel statt einer Geraden zwischen denselben Punkten ziehen. Den Auftrag laden und abrechnen. Aus dem Gelände mit „Erde malen“ zum Beet wechseln. | Im Prüffall kostet der Winkel 22 € statt 18 €. Das Laden weist eine ausgetauschte Spur auch bei gleichem Preis zurück. Der Wechsel öffnet den 10-cm-Pinsel ohne Erdauftrag. |

**Getrennte Bildprobe.** Auf [Spielcode 2b2fe079674b](https://github.com/themakina/Bloom-Prosper/commit/2b2fe079674bff03a20f0467b22f54621bfcb520a0c5ecfe124bb7cadb949ee0) zeigte `--tal-gestalten` bei 1280 × 720 eine 10 cm breite Reihe aus 50 Bodenpixeln. Sie ist 5 m lang. Die Anzeige nannte 0,50 m², ein bereites Beet und 32,00 € in der Kasse. Die Grenze bei 49 Pixeln belegt die Eingabeprobe. Für den vollständigen Linux-Lauf rückte die Schaltfläche „Erde malen“ um sieben Einheiten nach oben, damit sie Land und Handel frei lässt. Die Bildprobe zeigt das Beetfenster. Eine persönliche Abnahme und der Windows-Test der neuen Pinsel stehen aus.

## Natives Spiel und Quellblick

[Spielcode 31b6c472b362](https://github.com/themakina/Bloom-Prosper/commit/31b6c472b3621f72a5bcbbdb5e4a6bf664bf6219c047eacf8b0ba38ff1fc886a) · [Linux-Lauf](Tests31/NativesSpiel-Linux.txt) · [Verzeichnisse](../Entwicklung/Einstieg.md#welcher-ordner-hat-welche-aufgabe)

**BP-065 und BP-115.04.** Der Fachmarkt bleibt im nativen Spiel verfügbar. Die separate Browserfassung entfällt. Das HTML-Anforderungsregister und die lokale Zeilenansicht bleiben Werkzeuge für die Entwicklung. Deren Browserprüfung umfasst Dateisuche, Zeilensprünge und Offlinebetrieb bei 1420, 375 und 320 Pixeln Breite.

Der Linux-Lauf prüft Spielkern, Godot ohne Bildausgabe und Hilfeziele. Für den Vergleich mit 1.4.0.0 stimmen die Dateien von Spiel, Simulation, Spielstandproben und Windows-Export mit dem Freigabestand überein. Das [Windows-Paket](#veröffentlichte-windows-version) behält seinen eigenen Nachweis. Die persönliche Bild- und Tonprüfung bleibt offen.

## Hofschutz und Abrechnung

[Spielcode 953b1e8a8235](https://github.com/themakina/Bloom-Prosper/commit/953b1e8a8235c9f64e15eb7a9bc3297941f58478fc6d17c10db69184dad28c9c) · [Linux-Lauf](Tests31/Freigabe-1.4b-Linux.txt) mit Spielkern, Godot ohne Bildausgabe und Hilfezielen · [Windows-Paket](#veröffentlichte-windows-version)

| Bereich | Geprüfte Folge | Ergebnis |
|---|---|---|
| BP-110 und BP-115.03 | Zwei Fenster sehen denselben Platz. Vor der Bestätigung ändert sich der Hof oder nur die Sicherung. | Die alte Auswahl darf keine der beiden Dateien löschen. Auch ein beschädigter Stand bleibt nach einem Austausch geschützt. |
| BP-024.07, BP-025.02 und BP-034.07 | 513 wartende Aufgaben speichern, laden und eine weitere Schicht berechnen. Den letzten Schnittlauch-Rückschnitt vor und nach der Übergabe an eine Hilfskraft laden. | Die Wartezeiten bleiben gültig. Der Schnitt liefert einmal Ware und erhält die Wurzeln. Bei 0,5 l entstehen keine vergeblichen Aufträge für die Wurzelpflege. |
| BP-071.01 und BP-072.05 | Auf 32 m² sieben Radieschen in mehreren Körben ernten, dazwischen abbrechen, speichern und fortsetzen. Die Herstellkosten an einer zweiten Ernte prüfen. | Die Police ersetzt den Schaden einmal mit 18,48 €. Von 32 € Herstellkosten entfallen beim Verkauf von zwei der acht Stück 8 € auf den Verkauf und 24 € auf das Lager. |
| BP-066.06, BP-071.08 und BP-072.02 | An Tag 8 die Hofkasse laden. 25,70 € stehen bereit, eine Abholung und eine Kreditrate sind fällig. Vorrat, Mindestgüte und Teilabholung variieren. | Beim Ausfall bleiben nach 25,70 € Strafe für die Rate 12,24 € ungedeckt. Die Vorschau bucht nichts. Passende Ersatzware deckt die Lieferung. Die Rechnung vergleicht den heutigen Bestand mit dem vollständigen Abverkauf und nimmt keine möglichen Vertragserlöse vorweg. |
| BP-065.13, BP-065.22, BP-065.23 und BP-071.05 | 98 rückgabefähige Positionen am selben Tag kaufen. 48 vorbestellte Portionen als Liste laden, eine weitere Portion kaufen und alle 49 zurückgeben. Eine weitere Bestellung bei offener Abholung streichen. | Alle Ansprüche bleiben erhalten. Die Fahrten erstatten zusammen 464,10 €. Die Stornierung ändert weder die bezahlte Abholung noch die Kasse. Bereits verlorene Belege lassen sich aus einem alten Hof nicht rekonstruieren. |
| BP-080.03, BP-081.01, BP-084.01, BP-132.02 und BP-133.01 | Während der Geräteprobe den Abbruch fokussieren und nach ihrem Ende Eingabe drücken. Eine laufende Tagesfrage am Gerät widerrufen, erneut freigeben und die verspätete Antwort zustellen. | Der Testdienst bleibt bei sechs Antworten. Die Tagesentscheidung bleibt unverändert. Klassische Nachfrage erhöht keine neuen Gebote. Eine hohe Grafiklast allein begrenzt das CPU-Profil nicht. |

**Zusätzliche Proben außerhalb des Linux-Protokolls** · Beim Neustart im isolierten Testverzeichnis bleiben der ersetzte Hof und seine Sicherung geschützt. Die Kopie enthält die letzten Hinweise. Der Marktweg endet mit einer Zahlung und einem Guthaben von 43,26 €. Eine separate Gegenprobe mit einem 4 × 4 m großen Radieschenbeet auf Hof 263 ergibt bei drei geernteten und einem verlorenen Stück 17,60 € Schaden. Nach zwei Fahrten mit und ohne Zwischenladen liegen genau ein Beleg und 12,32 € Erstattung vor.

### Umfang der Codeprüfung

Der Abgleich am [Ausgangsstand](https://github.com/themakina/Bloom-Prosper/commit/b2f4fe8fdc0f23ecce702d18bff407129b1019c5432fdca5ead162c6b0f35974) erfasste 1.712 versionierte Dateien und 490 C#-Dateien. Der Lauf übersetzte alle 13 C#-Projekte dieses Stands einschließlich der Projektverweise mit .NET 11.0.101. Die zusätzliche Analyse mit `AnalysisLevel=latest-recommended` ergab nach Entfernung gleicher Meldungen 1.415 Hinweise, davon 850 zur Sichtbarkeit von Feldern. Diese Hinweise sind einzeln gegen Spielstandformat und Schnittstellen abzuwägen. Die Werkzeuge prüften außerdem die Syntax der Python-, JavaScript-, Shell- und PowerShell-Dateien sowie die Struktur der Projekt- und Datendateien. Die manuelle Prüfung verfolgte besonders Speichern und Laden, Geld, Ware, Personal, Pflanzen, Eingaben und Modellfreigaben. Sie umfasst keine lückenlose Sichtung aller Verzweigungen. Für 31 zunächst nicht zugeordnete Methoden des [Basisvergleichs](../Hofgarten/Pruefstand.json) sind die geprüften Nachfolger in der [Signaturtabelle](../Hofgarten/Signaturen.psv) hinterlegt. Die neue Löschfreigabe und die getrennten Mengengrenzen für Einkauf, Liste und Rückgabe sind dort ebenfalls erfasst.

Für die KI-Fälle gelten die [Grenzen der Prüfdienste](../Entwicklung/KI-Pruefungen.md#gerätefreigabe-und-tagesnachfrage). Eine persönliche Abnahme mit Bild und Ton, ein Langzeittest über 50 bis 100 Spieljahre und Modellmessungen auf einem Windows-PC mit eigener Grafikkarte stehen aus. Die [offene Messung der Artikelsuche](../../TECHNICAL_DEBT.md#suche-im-fachmarkt) erfordert einen Vergleich im laufenden Spiel.

## Fensterreiter und Wahl des Pausenplatzes

[Spielcode afb617fa833c](https://github.com/themakina/Bloom-Prosper/commit/afb617fa833ce075ece8c620b7015622699cc54cdb54c4bb2343ce214926aba2) · [Vollständiger Linux-Lauf](Tests31/Freigabe-1.4-Linux.txt). Die automatische Prüfung umfasst Kern, Spiel ohne Bildausgabe und Hilfeziele. Für die Hilfeziele meldet der Lauf 146 Einstiege · 236 gesperrte Schaltflächen bei Aufruf · zwei Schrift- und Fenstergrößen.

- **BP-105.02, BP-105.05, BP-106.01 und BP-133.01** · In der Karte zwischen Ebenen und Ansicht wechseln. Bodenfeuchte und Kamerablick bleiben erhalten. Im Grafikfenster mit F6 und Tab einen Reiter erreichen, mit der Eingabetaste öffnen, mit der Pfeiltaste weitergehen und mit der Leertaste bestätigen. Esc löst zuerst den Fokus und lässt das Fenster offen.
- **BP-065.03, BP-065.13 und BP-139.01** · Im Fachmarkt auf 970 Einheiten Breite suchen und eine Menge ändern. Nach der Zahlung einer Vorbestellung über Regalgröße bleibt „Abholung starten“ die einzige hervorgehobene Haupthandlung. „Vorbestellen“ bleibt eine Nebenhandlung. Lieferplan und Warenkorb ansehen, zum Artikel zurückkehren und Seite, Suche und Entwurf vergleichen. Im Warenkorb gilt nur die übernommene Menge. Der Einstieg über das Wissen kauft nichts.
- **BP-072.01, BP-072.02 und BP-072.05** · Aus der Kreditvorschau zum Kassenstand und zurück wechseln, ohne Geld auszuzahlen. Nach dem Laden fehlen 12,24 € für die Rate. Nach der Stundung ist heute keine Rate mehr fällig. In der Anzeigeprobe acht Schadensbelege auf drei Seiten mit drei, drei und zwei Einträgen in beide Richtungen ohne Buchung durchsehen.
- **BP-081.01** · Im lokalen Modell zwischen „Verbindung“ und „Leistung und Test“ wechseln. Eine laufende Prüfung endet beim Wechsel zur Verbindung. Ungespeicherte Eingaben bleiben als Entwurf erhalten.
- **BP-021.06 und BP-021.09** · Bei zwei Terrassen nur an einer Stuhl 2 wählen. Geld, Farben und Modell bleiben unverändert. An der um 22° gedrehten Terrasse Antritt, Sitzhöhe, gesperrten Wechsel und Laden während der Pause prüfen. Anschließend wieder Stuhl 1 wählen. Freies Aufstellen der Stühle und die allgemeine Objektkonfiguration unter BP-134.05 bleiben offen.

## Marktberatung widerrufen und Lieferzusage prüfen

[Spielcode b91b21e3529a](https://github.com/themakina/Bloom-Prosper/commit/b91b21e3529a885ef3863b6f6a6c913397d8d8a8956fd461842231443717829b) · [Linux-Lauf](Tests31/Marktzusage-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe, Hilfezielen und Zusatzläufen `--mind`, `--regen`, `--tal-mind` und `--wege` (23 Fälle · 1679 Einträge). **OK MARKTWIDERRUF** zählt im Kern einmal. Die Wiederholung in `--mind` bestätigt denselben Fall.

**BP-082.03, BP-082.01 und BP-084.01** · Bei einer laufenden und einer wartenden Marktfrage von Hand die Lieferung eines von drei Äpfeln bestätigen. Die Marktrechte ausschalten und sofort wieder erteilen. Beide Fragen enden vor der verspäteten Antwort als abgebrochen, nur eine erreicht den Prüfdienst. Die alte Freigabe bleibt ungültig. Ein Apfel ist weiterhin reserviert. Beide Geldbestände bleiben bis zur Übergabe unverändert.

**BP-066.07** · Nach Laden jeweils mit und ohne Abbruch von Hand prüfen. Im zweiten Durchgang den Stückpreis auf beiden Aufträgen um einen Cent senken. Nur die unveränderte Lieferung ohne Abbruch wird bezahlt und lässt zwei Äpfel frei. In den drei übrigen Fällen sind alle drei Äpfel wieder frei. Es gibt keinen Erlös und keine eigene Absage. Nach erneutem Laden den ursprünglichen Preis, genau einen Gesprächsabschluss, Hofkasse und Käufergeld vergleichen.

Die Einzelproben **OK GEBOTSABBRUCH**, **OK GEBOTSRÜCKBLICK** und **OK GARTENWIDERRUF** bleiben getrennt zugeordnet. Die gemeinsame Probe belegt weder Modelllaufzeiten noch die persönliche Windows-Bedienung. Die fünf Sekunden im Prüffall begrenzen nur das Warten auf eine festhängende Prüfung. Allgemeine finanzielle Budgets und zwei konkurrierende Zusagen bleiben offen.

## Sonnenschirm, Gießkanne, Preisgespräch und Widerruf

[Spielcode fbd349bd323f](https://github.com/themakina/Bloom-Prosper/commit/fbd349bd323f2838ff679ccd19fa8e2fcbd2f1c27f78ef07a0dbb48cbc043889) · [Linux-Lauf](Tests31/Gartenschirm-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe und Hilfezielen. Zusatzläufe mit `--regen`, `--mind`, `--tal-mind`, `--regeln` und `--wege` (23 Fälle · 1679 Einträge). Wiederholte Meldungen zählen je Prüfpunkt nur einmal.

- **BP-018.07, BP-018.08 und BP-021.06** · An der gedrehten Terrasse den Schirm wählen. Für die fünf farbigen Bahnen mit Volant 2,80 m² und 350 ml prüfen, für den Mast 0,32 m² und 40 ml. An 180 Stoffdreiecken und 64 Dreiecken am Mast Fläche, Material und Lage vergleichen. Einen Entwurf abbrechen. Bei einem Cent Fehlbetrag, laufender Sitzpause oder überholtem Angebot die Zahlung ablehnen. Stoff für 3,78 € und Holz für 0,43 € einzeln bezahlen. Am zweiten Schirm die gespeicherte Stofffarbe ausprobieren und verwerfen. Nach Versetzen und Laden bleiben beide Farben am ersten Tisch. Originaltöne zum regulären Preis wiederherstellen und nach Abbau die neue Terrasse ohne fremden Anstrich vorfinden.
- **BP-115.03, BP-025.02 und BP-079.01** · Bei laufendem Gießdienst einen Vorschlag für das andere Beet unter 50 % Feuchte auslösen. Nach Laden müssen Handgriff, Pflanzenrat und Regel dieselbe Kanne als belegt melden. Eine gezielt zusammengesetzte Doppelbelegung auf zwei Beeten beim Speichern und Laden zurückweisen. Nach Stopp der Schicht den Vorschlag einmal freigeben. Die zweite Kraft bleibt gesperrt. Nach Abschluss Vorrat, Feuchte und Verbrauch für genau eine Gabe prüfen.
- **BP-066.07 und BP-066.08** · Nach dem Laden den Preis auf beiden Aufträgen um einen Cent senken. Abgewiesene Übergabe und Abbruch vor dem Beladen getrennt prüfen. Das ursprüngliche Gebot endet genau einmal, drei Äpfel bleiben frei und ein neues Gespräch ist möglich. Im Fenster 3,50 € tatsächliche Zahlung und eine eigene Absage bei 199,00 € Wunschpreis vergleichen. Nach Laden und gezieltem Vergessen bleibt der Kassenstand erhalten.
- **BP-082.03** · Im offenen Fenster eine laufende und eine wartende Gartenfrage widerrufen und zur ursprünglichen Einstellung zurückkehren. Der [Prüfdienst](../Entwicklung/KI-Pruefungen.md#was-passiert-nach-dem-widerruf-einer-gartenberatung) erhält nur die erste Frage. Beide enden als abgebrochen. Eine frisch angeforderte Beratung darf wieder antworten und lässt die gespeicherten Hofdaten unverändert.

Offen bleiben bewegliche Einzelmöbel, adaptive Preisversuche, die sechste Berechtigungsstufe und konkurrierende Budgetfreigaben. Der Lauf belegt weder echte Modellinferenz noch persönliche Bedienung unter Windows.

## Hoffläche, Vertragsvorrat, Saatplan und Gerätehilfe

[Spielcode d7da80ac2d04](https://github.com/themakina/Bloom-Prosper/commit/d7da80ac2d04f55125bc160758864366bcef33eba14ff05589ac9879834e872f) · [Linux-Lauf](Tests31/Hofbedarf-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe und Hilfezielen. Zusatzläufe mit `--enterprise`, `--geraeteprobe`, `--tal-mind`, `--tal-betrieb`, `--tal-kauf` und `--wege` (23 Fälle · 1679 Einträge).

- **BP-071.09** · Zwei Verkäufe mit 15,38 € Ergebnis auf 576 m² ergeben 0,026701 € je m². Heute und sieben Tage vergleichen. Bei 18 € Verlust das Vorzeichen prüfen. Zwei Grundstücke am selben Tag kaufen, speichern und laden. Für den Zeitraum mit Kauf bleibt der Quotient offen, danach zählen 1.728 m². Die Auswertung verändert den Hof nicht.
- **BP-066.06 und BP-066.10** · Für sechs Tomaten ab Güte A am nächsten Abend zählen sieben Stück. Zwei weitere laufen heute ab. Vier Stück der Güte A zum Verkauf wählen, fünf passende bleiben. Auf drei kürzen und über „Vertrag prüfen“ zu „Je Abend“ wechseln. Dort stehen vor Auftrag weiterhin sieben bereit. „Zum Handel“ behält drei ausgewählte Stücke und zeigt sechs verbleibende.
- **BP-031.02, BP-065.14 und BP-111.02** · Eine Portion Erbsen liegt bereit, sechs bezahlte sind noch abzuholen. Nach der ersten Fahrt die rechten 12 m² mit Radieschen belegen und neu laden. Den Auftrag öffnen, Erbsen mit dichtem Abstand wiederfinden und die Sperre prüfen. Ein anderer Hof übernimmt weder Plan noch Auftrag. Nach der zweiten Fahrt links auf 4 m² zwei Portionen säen. Fünf bleiben frei, Kasse und Radieschen unverändert.
- **BP-081.01, BP-081.03 und BP-084.01** · Den Testdienst länger als die eingestellte Sekunde warten lassen. In der simulierten Reihe nach drei verspäteten gültigen Antworten die vierte Anfrage bei sechs Sekunden beenden. Im Profil stehen weiterhin 60 Sekunden. Im Fenster zwei getrennte Versuche, Rückkehr aus F1 ohne neue Anfrage und die freiwillige längere Frist nach vollständiger Gegenprobe prüfen. Den [Median](../Entwicklung/KI-Pruefungen.md#wie-wird-der-median-gemessen) für zwei, drei und sechs Werte prüfen.

Offen bleiben die gemeinsame Belegung durch mehrere Verträge, der Zeitanteil neuer Grundstücke, der Flächenertrag je Kultur und der persönliche Windows-Durchgang. Die Geräteprobe verwendet einen Testdienst. Für die Antwortzeiten echter Modelle auf CPU, GPU und im Hybridbetrieb sind getrennte Messungen nötig.

## Farben, Sitzplatzwahl und sichere Zusagen

[Spielcode 5cd9480d7178](https://github.com/themakina/Bloom-Prosper/commit/5cd9480d7178e1ee4a679cf603b244d2b136107f6402e0fa367037dae3a8b7a8) · integriert in `767fb2af8b04` · [Linux-Lauf](Tests31/Farbwahl-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe, Hilfezielen, zusätzlicher Prüfung mit `--tal-mind` und Wegprobe mit 23 Fällen und 1.679 Einträgen.

- **BP-018.07 und BP-018.08** · Am Stuhl sechs Anstriche mit einer Wiederholung bezahlen. Die vier jüngsten verschiedenen Sitzfarben in der richtigen Reihenfolge prüfen. Gestell, zweite Terrasse und Hauswand getrennt halten. Eine freie Wandfarbe am Giebel ausprobieren. Ein fehlender Cent sperrt den Auftrag. Nach Abbruch, Pause und Laden bleiben nur bezahlte Anstriche am Objekt. Die Liste beginnt nach dem Laden leer.
- **BP-025.02 und BP-115.03** · Mit leerer Kanne zuerst eine Bewässerung zuteilen, danach Ernte als Zuständigkeit wählen und laden. Vor und während des Füllauftrags die Frist der nächsten Ernte vergleichen. Im Prüfhof reichen 20 Restminuten nicht, die Karre bleibt frei. Mit 21 Minuten Ernte, Wasserbilanz und Einlagerung auch bei automatischer Zuteilung prüfen. Andere Wege und Qualifikationen ändern die Dauer.
- **BP-066.07 und BP-115.03** · Beide Belege nach Versand oder Laden gemeinsam ändern. Entfernte Regionalpreiskennzeichen, ein Standgebot von 0,99 € statt 1,00 € und ein um einen Cent erhöhter Festpreis verhindern Speichern und Übergabe. Konten, Angebot und Rückgabe prüfen. Eine heute geerntete Charge erlaubt keinen regionalen Vortagespreis. Den alten Marktpreis von 18,11 € und die neue Zusage über 16,17 € getrennt einlösen.
- **BP-021.08, BP-081.02 und BP-084.01** · In der zweiten Lage den Pflasterzugang wählen und denselben Wunsch erneut prüfen. Nach Zeitablauf bleibt die Auswahl stehen. Bei der nächsten Prüfung eine Leuchte wählen und eine späte Antwort abweisen. Erst ein neuer ausdrücklicher Versuch darf auf derselben Lage den Pflasterzugang empfehlen. „Entwurf verwerfen“ hinterlässt den Hof unverändert.

Der Sitzplatztest verwendet vorgegebene Antworten. Die fachliche Qualität und Geschwindigkeit eines echten Modells sowie die persönliche Windows-Abnahme bleiben offen.

## Beetpflege und Mindestgüte im Liefervertrag

[Spielcode 6f7f3ff99bc3](https://github.com/themakina/Bloom-Prosper/commit/6f7f3ff99bc30b672398385d91080ef6bce885a0ed4e6c2406e89501ce96ffc4) · integriert in `58610145979f` · [Linux-Lauf](Tests31/Feldpflege-Linux.txt) mit Kernprüfung, Godot ohne Bildausgabe und Hilfezielen.

- **BP-030.01 und BP-115.03** · Ein Freilandbeet in 12 und 4 m² teilen. Die Aussaat auf 4 m² dem Personal übergeben. Ein Umbau über eine der beiden Flächen lässt Hof und Revision unverändert. Nach dem Laden den Schutz beim Gießen prüfen. Ein separates Beet bleibt frei. Ein Pinselstrich über belegte und freie Flächen hinterlässt bei Ablehnung keinen Teilauftrag.
- **BP-025.02 und BP-115.03** · Zwei reife Beete, ein Lagerplatz und eine Schubkarre. Nach der ersten Ernte entfällt die zweite. Vor und nach Dienstende die Heimfahrt, die Bindung der Karre bis zum Abladen und eine einzige Lohnbuchung prüfen. Nach dem Laden die fehlende Rückfahrt in einem Altstand beim nächsten Personalschritt wieder aufnehmen.
- **BP-091.01, BP-091.02 und BP-091.05** · Den dringenden Pflanzenfall mit einem zweiten trockenen Beet vergleichen. Bei ausgeblendeter Pflanzenhilfe bleibt die Wasserhilfe erreichbar. Nach dem Laden die reservierte Kanne und nach der Freigabe den neuen Hinweis prüfen. Der Hofrat prüft den Weg des gewählten Ziels und sucht bei gesperrtem Zugang keine weiteren Wege.
- **BP-032.13 und BP-091.04** · Nach dem Laden den Pflanzenrat und die Sprechstunde bei vergebenem Beet und bei reservierter Kanne vergleichen. Nach dem Stopp genau eine Gabe von 0,7 l ausführen. Die Blattpflege zeigt und bewirkt ohne zusätzliches Wasser einen Rückgang der Insekten von 51 auf 0 und der Infektion von 84 auf 30.
- **BP-065.08, BP-065.09, BP-065.23 und BP-115.03** · Bei 59,85 € für sechs Portionen ergeben sich 42,00 € Rest und 17,85 € Erstattung. Abweichungen an Bestellung, Kassenbeleg, Rest oder Rückfahrt müssen beim Laden auffallen. Den Betrag erst bei der Übergabe gutschreiben. Die Abholung ohne optionale Belege bleibt möglich. Ältere Käufe ohne Einzelbeleg lassen sich nur über den verbleibenden Umsatz prüfen.
- **BP-066.06, BP-066.07, BP-066.10 und BP-106.02** · Je eine haltbare Ladung in B, A und Premium für drei tägliche Abholungen einlagern. Mindestgüte B deckt alle Abende. Mit A fehlt Ware am dritten, mit Premium am zweiten Abend. Preisvergleich, Teilabholung, Laden und Sprung aus der Übersicht prüfen. Ein Preisbeleg mit abweichender Güte verhindert das Laden.
- **BP-066.06 und BP-066.10** · Für sechs vereinbarte Tomaten eine einlagern und zwei am Beet reifen lassen. Den Tag mit und ohne Ernte abschließen. Der Betrieb bezahlt drei Tomaten oder eine und verlangt in beiden Fällen dieselbe Strafe. Am Einzelabend Restlücke und Zeitwarnung nach Laden prüfen. Andere Arbeit und Räumung verhindern eine irreführende Zeitangabe.

Der Pflanzenrat verwendet in dieser Probe den Spielkern. Offene Punkte sind die Beratung mit einem laufenden lokalen Modell und die persönliche Bedienprüfung unter Windows.

## Haus und Stühle in der Spielhilfe

[Spielcode e6eb8229e64b](https://github.com/themakina/Bloom-Prosper/commit/e6eb8229e64b53e204827878f523e6b866a892e4a1d06a12a83dd99ef90d466c) · [Linux-Lauf](Tests31/Hilfewege-Linux.txt) mit Kern, Godot ohne Bildausgabe, Hilfezielen und Wegprobe.

**BP-115.04 und BP-136.03** · Die Hausgestaltung führt zum eigenen Haus. Die Stuhlgestaltung führt zur eigenen Terrasse oder bei fehlender Terrasse in den richtigen Bauplan. Die Wegprobe prüft beide Ziele getrennt und vergleicht alle 1.679 Einträge auf 23 Höfen vor und nach dem Laden. Beide früheren Prüfsummenreihen für die gemeinsamen Einträge bleiben unverändert. Persönliche Sichtprüfung und Bedienung unter Windows sind offen.

## Stuhlfarben und Lieferfristen

Spielcode `d2d8482234af` · [Linux-Lauf](Tests31/Stuhlfarben-Linux.txt) am inhaltlich gleichen Spielcode `28c68242c963` mit Kernprüfung, Godot ohne Bildausgabe und Hilfezielen.

- **BP-018.07 und BP-018.08** · Zwei Terrassen drehen und versetzen. Einen Sitz und ein Gestell für zusammen 1,44 € färben. Zu wenig Geld, gleicher Ton und Abbruch dürfen keine weitere Ausgabe erzeugen. Im Spiel die Pipette und zwei Sitze mit einem Gestell für zusammen 2,17 € prüfen. Nach dem Laden bleiben Stuhlnummer, Teil und Farbe bei der gewählten Terrasse. Die zweite Gruppe bleibt unverändert.
- **BP-066.06 und BP-066.10** · Für sechs geforderte Tomaten die verfügbaren Mengen von null bis sechs in zwei Güten prüfen. Vor der Unterschrift zur Vollabholung zurückwechseln. Bei erlaubter Teilabholung drei Stück abgeben, laden und genau einen Erlös sowie höchstens eine Strafe für den Abend prüfen. Bei einer Buchungsgrenze bleiben Ware und Geld unverändert. Kein Nachholen.
- **BP-079.01** · Ablauf an der letzten haltbaren Nacht, höhere Güte, Reservierung, Kühlfahrt und erwartete Ernte vergleichen. Bei sechs Stück im Haus und null bis zum Abholabend haltbaren Stücken die Meldung zur vollen Stunde öffnen und zum Abendplan springen.

Die Modellprüfung erfasst Zustände und Zuordnungen. Materialwirkung im Gegenlicht, Bedienung am Windows-Export und persönliche Abnahme bleiben offen.

## Blumen am Gartentisch und Lasur am Haus

[Spielcode 3c92f75c](https://github.com/themakina/Bloom-Prosper/commit/3c92f75c0c06c38d76ecff6fa2d5981c73938d74c7e00cddd773beddc90bbb86) · [Linux-Lauf](Tests31/Gartenwahl-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe und Hilfezielen.

Im [ersten Lauf](Tests31/Gartentisch-Linux.txt) waren der Strauß, die Lasur mit sechs Farbfeldern und der Abbruch beim Gießauftrag bereits prüfbar. Die nachfolgenden Erweiterungen der Farbmischung, Vertragsabende und Belegzuordnung gehören zum gemeinsamen neuen Lauf.

**Abholabende** · Bei vier wöchentlichen Lieferungen zu je zehn und kumuliert 10, 10, 10 und 40 verfügbaren Stück sind 0, 10, 10 und 0 Stück je Abend ungedeckt. Der Gesamtsaldo bleibt 0, −10, −20 und 0. Für die bestehende Regel zählen die einzelnen Termine. Vier verfügbare und zwei am Folgetag reife Tomaten bei zwei Terminen zu sechs erlauben nur die zweite Abholung. Die erste Fehlmenge wird nicht erneut berechnet.

**Modellwechsel** · Der Vergleich in WorldView nutzt die Werte der Objekte direkt. Im isolierten Vergleich stimmten 83.710 Entscheidungen über Neuaufbau oder Weiterverwendung überein. Für die Zustandsprüfung im gebündelten Schaugarten fielen je Durchgang 80 statt 70.496 Byte neu an. Der dauerhafte Zustand benötigt auf x64 je Modell 192 Byte Nutzdaten zuzüglich Hülle und gegebenenfalls variablen Texts. Die Werte beziehen sich nur auf die Zustandsprüfung. Die Bildzeit des gesamten Spiels hängt auch von Rendering, Texturen und Treiber ab.

**Vertrag und Kompost** · Vor der Korrektur gelangten sechs am Lieferabend vollständig verkaufte Tomaten zugleich in den Komposter. Der Stand war wegen der ungültigen Reststoffbilanz nicht mehr ladbar. Die Gegenprobe vergleicht sechs verlangte Stück mit fünf, sechs und sieben vorhandenen. Bei vollständiger Abholung bleiben null oder ein Stück übrig. Ohne vollständige Deckung bleiben alle fünf für die normale Verderbsprüfung. Laden und Tagesabschluss gehören zur Probe.

Bei Startwert 67 endet das Jäten jetzt bei allen vier Schrittweiten rechtzeitig. Die integrierte Personalprobe vergleicht Arbeit, Lohn und Heimweg bei drei Beeten und einen geladenen Brunnenweg. Die Gerätehilfe prüft zusätzlich den Wechsel von Gerät, Modell und Antwortfrist. Ein gemessener Durchlauf mit sechs festen Anfragen trifft keine Aussage über spätere Spielentscheidungen.

Der Preisprüflauf und die Floristikprobe prüfen Abbruch vor und nach Aufnahme, Teilverderb, Laden während der Herstellung und unterwegs, freie Stiele bei Personalverkauf und Vertragslieferung sowie eine veränderte Preiszusage. Eine einzelne Antwort darf den Strauß nur einmal abgeben. Bei drei reservierten Lavendelstielen reichen fünf weitere für die Lieferung von sechs nicht. Sind sechs frei, passen Abholbeleg und Tagesbuch nach der Lieferung. Bei einer angeblich schon am Bindetag teilweise verwelkten Vase verweigert das Spiel den beschädigten Stand.

Die Weltprobe stellt beide Blumenarten per Mausklick an den Tisch, lädt den Hof und prüft drei, zwei und einen Stiel, Tischkontakt und Sitzpause. Bei niedriger Kamera kann die Kopfzeile die Blütenspitzen verdecken. Eine freie Sichtprüfung durch Spieler bleibt offen. Die Pipette überträgt den Grundton auch im Schatten. Für 9,11 und 10,27 m² ergeben sich 12,54 € und 13,93 € für zwei getrennte Aufträge. Beim Handel wird eine offene Sechserpackung Erbsensaat nach Teilabholung und zwei Ladevorgängen wieder erreicht. Die Hausprobe vergleicht die vier Wände, das Nachbarhaus, Kamera, Hilfe, Tasten, Guthaben und einen älteren Hof. Ein bestätigter Neuanstrich des ursprünglichen Rots kostet erneut Material und Arbeit.

## Kompost herstellen und ausbringen

[Spielcode dabea547](https://github.com/themakina/Bloom-Prosper/commit/dabea54761c33ae6f840432580e4459c84f4d9f0859c76a9e7ed6a32d2148462) · [Linux-Lauf](Tests31/Kompostwege-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe und Hilfezielen.

Im [zweiten Windows-Lauf von #123](https://github.com/themakina/Bloom-Prosper/actions/runs/50528201376/job/155908520359) erreichte das Spiel den letzten Klick. Die Paketprüfung wies anschließend zwei gleichnamige Meldungen für verschiedene Vorgänge zurück. Der frühere Enginefehler beim Regalaufbau trat in diesem Lauf nicht auf. Seine Ursache ist weiterhin offen.

Im vollständigen Spielprotokoll bezeichnet `OK KOMPOST ·` nur die Herstellung am Haus und `OK KOMPOSTWEGE ·` nur die Düngung per Werkzeug, Rechtsklick und Inspektor. Die Linux-Gegenprobe muss doppelte und fehlende Meldungen ablehnen. Der vorige Nachweis bleibt im Original erhalten. Beim gesonderten Linux-Doppellauf mit dem Prüfwerkzeug aus `8f5e7a14` ergaben sich 269 bestätigte Meldungen und nach dem Neustart fünf weitere. Die Übergabe wurde genau einmal mit einem Endstand von 43,26 € abgerechnet. Alle sieben Auslassungen und alle sieben Verdopplungen erkannte die Auswertung. Den Weg vom Komposter zur Düngung im entpackten Paket erneut prüfen.

## Abholtermine und Betriebsplanung

[Spielcode d484ac5a](https://github.com/themakina/Bloom-Prosper/commit/d484ac5a72d85decba5a4a673876efa9a120ba76fb671a52cf5568fa2005c54f) · [Linux-Lauf](Tests31/Betriebsplanung-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe und Hilfezielen.

Der [erste Lauf](Tests31/Liefertermine-Linux.txt) gehört zum [Zwischenstand edc51439](https://github.com/themakina/Bloom-Prosper/commit/edc51439359bfdaa2712f0867ad23f444177eb93d55cc8a9b33f94031f08ca74). Für den gemeinsamen Stand laufen alle Proben erneut. Alle 22 möglichen Folgen von Abholterminen sind mit dem Dorfhandel abgeglichen. In 30 Fällen an der Buchungsgrenze werden Ware, Erlös, Bonus und Ausfall getrennt geprüft. Die geteilte Fläche mit 4 und 12 m² benötigt bei dichter Erbsensaat acht Portionen. Die Reihenfolge darf nichts ändern. Der Gießrest über die Nacht ist auch nach dem Laden gültig. Im Beet darf das Verschwinden der gewählten Kompostgabe keine andere Arbeit auslösen.

Die Logikprüfung ruft dieselbe Besuchsprobe wie der Dorftest auf. Als eindeutigen Nachweis verwendet das Register den Gesamterfolg der Logikprüfung. Die Dorfprobe verfolgt vier Haushalte über Mitternacht und vergleicht Weg, Marktpause und Kasse. Die Bildratenreihen über 600 Sekunden zu 6, 37, 68 und 99 zeigen keine Abweichung mehr. Die Personalzeit bei 67 wird getrennt verfolgt. Der Modellprüfdienst deckt die Sperre vor Versand ab. [Echte Inferenz und ihre Grenzen](../Entwicklung/KI-Pruefungen.md#wie-liest-man-eine-gartenanfrage) sind getrennt dokumentiert.

**Speicherzuweisungen einzelner Abfragen** · Linux, .NET 11 Release, gestufte Kompilierung aus. Mit einem logischen Prozessor und 500 Aufwärmaufrufen je Pfad ergab der Median aus drei Durchläufen mit jeweils 12.000 Aufrufen pro Pfad für StaffHolder, StaffBlock und QuoteStaff zusammen 18.928.000 Byte vor und 14.608.000 Byte nach der gemeinsamen Belegungssuche (1c2ba1ce und 5d155e64). 520 Antworten aus zehn Spielständen blieben gleich. Mit zwei gemeldeten Prozessoren fiel die Produktliste mit Erklärung für 30 Produkte von 78.064 auf 33.048 Byte. Beim automatischen Regionalgebot sank der Median je Mengenwechsel von 101.400 auf 36.584 Byte, gemessen in fünf abwechselnden Durchgängen mit je 180 Wechseln nach 30 zum Aufwärmen. Diese Messungen über GC.GetAllocatedBytesForCurrentThread betreffen die genannten Abfragen. Bildzeit und gesamter Speicherbedarf sind gesondert zu messen.

## Regale nach dem Hofwechsel

[Spielcode 56e318e0](https://github.com/themakina/Bloom-Prosper/commit/56e318e06b9ca35a9f8ff504e46e9fb7b7ff186f80a3d92097a220f79d458e4d) · [Linux-Lauf](Tests31/Regalgruppen-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe und Hilfezielen.

Im [Windows-Lauf zu #123](https://github.com/themakina/Bloom-Prosper/actions/runs/50525739164/job/155900858131) meldete Godot beim Wechsel des Hofs in CentreView.Sync einen ungültigen Handle. Der bisherige Linux-Lauf zeigte den Fehler auch bei wiederholtem Laden und erzwungener Speicherbereinigung nicht. Die Ansicht verwendet nun die erzeugten MultiMesh-Ressourcen direkt. Je Aktualisierung entfallen zwei Zugriffe über die Engine auf die Ressource jeder der 194 Gruppen.

Der gezielte Hallenlauf erzwingt vor dem Laden eine Speicherbereinigung. Die Probe vergleicht vor und nach dem Laden alle Gruppen mit dem Spielbestand. Alle 16 bisherigen Erfolgsmeldungen bleiben gleich. Die neue Gegenprobe prüft die tatsächliche sichtbare Stückzahl. Der Windows-Lauf muss getrennt bestanden werden. Die genaue Ursache des ursprünglichen Ausfalls ist offen.

## Vertragspreise und Erntewege

[Spielcode 5e4a5491](https://github.com/themakina/Bloom-Prosper/commit/5e4a5491fef956c3a07effd5075ee3e84d522872f2133c384e80e9a3fbbe14e7) · [Linux-Lauf](Tests31/Vertragsbeleg-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe und Hilfezielen.

- BP-115.03 und BP-066.07 prüfen acht Radieschen zu 121,20 €. Vor dem Laden wurden alle drei Beträge, der Stückpreis und der Beleg in vier Varianten geändert. Nach Laden wurden 122 € für 121,20 € beziehungsweise 121,23 € eingesetzt und der Beleg entfernt. Der abgelehnte Tagesabschluss hinterlässt nach Wiederherstellung der Testfelder denselben Hof. Gültige Beträge bleiben erhalten. Siehe [Preisbindung](../../ARCHITECTURE.md#wie-bleiben-preis-und-bestand-konsistent).
- BP-024.01 und BP-115.03 vergleichen die Gießfolge vor und nach zwei abgelehnten Übergaben. 13 Restminuten genügen hier nicht, 30 Minuten reichen. Zwei Teilflächen teilen sich zwei Säcke. Ein fehlender Sack in der Hofkopie wird bei der Laufzeit-, Speicher- und Ladevalidierung erkannt.
- BP-066.06 und BP-106.02 prüfen die Haltbarkeit vor der zweiten Abholung, die Rückkehr über Vorräte und die persönliche Ernte am Abholtag. Die gemessene Gartenrunde mit einem Halt, Heimweg und Entladen wich um weniger als 0,22 Spielminuten von der Vorschau ab. Am letzten Zeitschritt bleibt eine erfolglose Lieferung möglich.
- BP-066.05 prüft Gegenangebote mit eigenem Eingabeentwurf und drei Posten auf dem Ladeschein. Sechs Äpfel in zwei Güten ergeben mit fünf Mengenabschlägen nach Laden 42,00 €. Eine geänderte Auswahl verwirft die alte Rechnung.
- BP-071.09 prüft bei einem Verkauf und zwei verdorbenen Einheiten 66,7 Prozent, im letzten Tagesabschnitt 100 Prozent. Die Bilanz prüft Kredit, Unterdeckung und fehlende Bezugsgröße. BP-094.08 vergleicht [zwölf Paare mit gleichem Ausgangshof](../../GAME_BALANCE.md#was-bringen-teilverkäufe).
- BP-134.01 und BP-134.03 prüfen im geteilten Rundbeet die einzelne Kompostgabe, Doppelklick, Reservierung durch Personal und Freigabe. Drei Bedienwege bei 15 und 96 Prozent Bodenfeuchte prüfen die Wirkung der Pflege und das unveränderte Nachbarbeet. BP-136.08 prüft die Rückkehr zur eigenen Wiese bei gedrehter Kamera. BP-105.04 prüft die Tastaturauswahl nach Vorratsverlust.
- BP-081.01, BP-081.03 und BP-084.01 unterscheiden Widerruf und Fristablauf und prüfen beide Grenzen auf die Millisekunde. Siehe die [Messung der Gartenhilfe](../Entwicklung/KI-Pruefungen.md#wie-viel-zeit-hat-die-gartenhilfe).
- Die zusätzliche Renderprobe auf [717cc1ad](https://github.com/themakina/Bloom-Prosper/commit/717cc1ad48e4d0f2cf1083cda79639574ef270bff0e26b0e1341a307e395bcbb) mit vier Vertragsdateien aus [910f74dc](https://github.com/themakina/Bloom-Prosper/commit/910f74dcf64fe1e32f32e83c09d02a73542623070fe279b5f216bc9dee62f799) lief vor der abschließenden Integration unter Linux mit Xvfb und Mesa llvmpipe bei 1280 × 720. Bei 100 Prozent sowie 120 Prozent Schrift und 113 Prozent Fenstergröße ergaben fünf Zustände der Ausgabe und die Vertragswochen insgesamt zwölf Flächenprüfungen ohne Befund. Diese Sichtprobe umfasst weder die später ergänzte Zeitwarnung noch eine persönliche Windows-Abnahme.

## Verkaufsmenge und Gießreserve

[Spielcode ec5bf038](https://github.com/themakina/Bloom-Prosper/commit/ec5bf038eed7f96dfe7b6483aadd63514c440ce3cc0034f00811ff23169c4d35) · [Linux-Lauf](Tests31/Hofausbau-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe und Hilfezielen.

- BP-115.03 und BP-066.07 prüfen die [Preiswege](../../ARCHITECTURE.md#wie-bleiben-preis-und-bestand-konsistent). Einzelbefunde mit `dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --preisschutz`. BP-072.03 vergleicht den Rückkauf mit Bauteilen nach Rabatt und Rundung.
- BP-066.03 prüft Auswahl, Rückkehr und Bestätigung der Teilmenge. BP-066.05 erklärt Gebot und Rundung bei einer Etatgrenze. BP-065.09 und BP-111.02 gleichen die gemischte Abholung vor und nach Laden mit der bezahlten Bestellung ab.
- BP-042.02 und BP-024.04 prüfen zwölf Beete mit unterschiedlichem Bedarf. 28 l fehlen, 20 l sind frei, fünf Gaben kosten 19 l. Die Vorschau zeigt den Rest und lässt zwei trockene Beete offen. Eine neue Auswahl startet erst nach Bestätigung.
- BP-106.02 und BP-066.06 vergleichen Hofbuch und Handel bis zur vierten Woche. Eine andere rechtzeitige Ernte kann die gefährdete Menge decken. Die Angabe für heutiges Gießen setzt ansonsten passende Wachstumsbedingungen voraus.
- BP-081.03 prüft den Widerruf von 16 wartenden Fragen mit gehaltenem Prüfdienst. Der Marker `OK BERATUNGSABBRUCH` steht sowohl im vollständigen Kernlauf als auch in der gesonderten Wiederholung mit `--mind`. Beide Durchläufe stehen im Protokoll, die Wiederholung erhält keine eigene Zählung. Der [separate Fensterlauf](../Entwicklung/KI-Pruefungen.md#wie-lange-wartet-das-spiel-auf-die-drei-gartenhilfen) mit Gemma 4 E2B gehört nicht zum regulären Kernlauf.
- BP-094.08 hat eine [Messvariante für den Ausbau](../../GAME_BALANCE.md). Persönliche Bedienung unter Windows und das Gleichgewicht des Hofs über mehrere Generationen bleiben offen.

## Frostschutz und offene Lieferwochen

[Spielcode 404e2ebe](https://github.com/themakina/Bloom-Prosper/commit/404e2ebe912514470765d5f9659aea28bec26f24ee2eb2ffbe17f89b42353b33) · [Linux-Lauf](Tests31/Frostregel-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe und Hilfezielen.

- BP-079.01, BP-042.06 und BP-103.12 vergleichen Vliespreis und Beetfolge mit dem manuellen Angebot im zweiten Frühling. Die Probe mit nur einer erlaubten Meldung fehlte im ursprünglichen Entwurf. Bei 5 € Kostenlimit blieb der Rest zunächst ohne Vorschlag. Jetzt bezahlt die Regel 3 € und bietet den Rest zur Wahl an. Ablehnen nach Laden kostet nichts. Auch zwei Meldungen, manuell überholter Schutz und beschädigte Vorschläge sind geprüft.
- BP-066.06 prüft Lieferung und Ausfall, dann Woche drei und vier mit neu berechnetem Restbedarf. Der Dorfhandel zeigt die erste verbleibende Lücke. Die Ernteschätzung setzt rechtzeitige Ernte und Einlagerung voraus.
- BP-115.03 und BP-066.07 prüfen die Schubkarre bei Einkauf, Dorfrunde und Ernte, planmäßiges Schichtende mit Last und unzulässige Kurse bei Dorfanfragen an allen drei Tagen. Am Ausgabetag ist die Nachfrage bekannt. An Folgetagen kann nur die rechnerische Plausibilität des früheren Angebots geprüft werden. Der frühere Regenpreis bleibt gültig.
- BP-024.04 prüft 4,5 l Wasser bei einem vom Personal belegten Beet und die Neuvergabe nach Abbruch. BP-032.13, BP-091.04 und BP-091.05 prüfen Gießen vor Blattpflege, dann Kompost, zwei Beete und eine Portion. Der Zusatzlauf mit `--regen` prüft die fachliche Entscheidung. Die Godot-Probe prüft Auswahl und Sperrgrund. Persönliche Abnahme und Inferenz für den neuen Pflegefall bleiben offen.

## Rücktransport und Reservierungen

[Spielcode 1ca6efeb](https://github.com/themakina/Bloom-Prosper/commit/1ca6efebd4fe360bbe4b2e9265202c0eaa6574ebf90baeab119f5699ce07e5b1) · [Linux-Lauf](Tests31/Hofschutz-Linux.txt) mit vollständigem Kern, Godot ohne Bildausgabe, Hilfezielen und zusätzlichem `--regen`.

- BP-115.03 prüft vorzeitiges Dienstende mit zwei Ernten, Wiederaufnahme und Karre in beiden Vergabereihenfolgen. Vier fehlerhafte Belegungen müssen auffallen. Das planmäßige Schichtende mit Last bleibt offen.
- BP-066.07 prüft bei regionalen Ausfällen von 33 und 15 Punkten sechs Fahrten mit insgesamt 18 Stück Kopfsalat. Unabhängige Rechnung und Buchungen ergeben 273,79 €. Überholte Vorschau und Doppelversand scheitern.
- BP-066.06 prüft ein reserviertes Lebensmittel bei der Abholung um Mitternacht. Nur frei verfügbare Güten dürfen abgehen. Ohne Ersatz greift die Ausfallregel. Der rechtzeitige Abbruch gibt die bisher gebundene Ware frei.
- BP-031.02 schützt den Entwurf vor belegten Flächen, ungültigen Werten und einer alten Freigabe nach Kulturwechsel.
- BP-032.13 und BP-091.02, BP-091.04, BP-091.05 vergleichen den Hofrat bei aktuellem Wasserstau und früherem Stress mit dem Pflanzenverlauf. Die Anzeige ohne Akte enthält keine erfundenen Zahlen. Keine persönliche Windows-Probe oder Messung eines echten Modells.

## Hofplanung und Preise

[Spielcode dc2fe72c](https://github.com/themakina/Bloom-Prosper/commit/dc2fe72cd46f6300067768fb01975c4493001fd0e85c1a8915833bf269d64747) · [Linux-Protokoll](Tests31/Hofplanung-Linux.txt). Frischer Kernlauf und Godot ohne Bildausgabe, ergänzt um die Pflanzenprobe mit `--regen`. Persönliche Spielprobe, Windows und Leistung auf echter Grafikhardware bleiben offen.

- BP-066.07 und BP-066.05 vergleichen regionale Versorgung, Regen ohne Ausfall und bereits vereinbarte Preise. Die Gießreihenfolge im Mehrjahresvergleich hängt vom Preis ab. Bei 263 und 9331 blieb die frostbedingte Angebotslücke im Zweijahreslauf aus. Startwert 1 ergänzt beide Höfe mit denselben Prüfbedingungen. Die Wetterregeln bleiben unverändert.
- BP-115.03 prüft nach dem Laden eine manuelle Zuteilung bei abgeschalteter automatischer Zuständigkeit. Ein besetztes Beet und eine belegte Kanne dürfen keine weitere Reservierung erzeugen.
- BP-066.06 vergleicht pro Frist freie Chargen nach Haltbarkeit und Güte mit einer getrennten Ernteschätzung. Bei 10, 10, 10, 40 kumuliert verfügbaren Stück und jeweils zehn fälligen Stück ist Woche zwei gefährdet. Eine geänderte Wochenfolge sperrt die alte Zusage. Der Saldo bestimmt keine Strafe.
- BP-031.02, BP-065.14 und BP-111.02 prüfen die gemerkte Teilfläche nach Einkauf und Laden. BP-063.01 und BP-064.03 unterscheiden gesperrte, unterwegs befindliche und freie Ware. Bei unbekannter Herkunft bleibt das Beet offen.
- BP-136.08 führt vom blockierten Pinsel zum Radierer und zurück. BP-032.13 und BP-091.04 unterscheiden Trockenheit und Staunässe vor der ersten Tagesmessung. Der Test belegt die Fachregel, keine Inferenz.

## Nutzen des Sortiments

[Spielcode a7476e1a](https://github.com/themakina/Bloom-Prosper/commit/a7476e1a87478987e935c8e19fb05dc1cd3c28a7cbe36c0f07bce50f84d3a59c) · [Linux-Protokoll](Tests31/Sortimentsnutzen-Linux.txt). Der Fachmarkt prüft 194 Regalorte und 372 zusätzliche Testartikel in vier Drehungen. Mahd, Saatgewinnung und Kreuzung führen über echte Arbeitsaufträge. Die Prüfung deckt fünf weitere Arbeitsraten und die Grenzen beim Besitz ab. Der Hofatlas öffnet für 58 von 148 Namen die passende Grundkultur. Beim Wechsel bleiben gespeicherte Mengen und abweichender Entwurf erhalten. Feuchte, Bodentemperatur und Regen werden ohne Änderung des Spielstands angezeigt. Die [302 weiteren Anforderungen](../Entwicklung/Sortiment.md) sind Planung.

Die Registerprobe gleicht die 339 Verwendungszwecke und 302 Produktbezüge mit den Karten und Teilfunktionen ab. Sie verwirft in drei Gegenproben eine fehlende Karte, einen doppelten Eintrag und einen leeren Zweck.

## Sortiment und Tagesabschluss

[Spielcode 1bf89b94](https://github.com/themakina/Bloom-Prosper/commit/1bf89b94ab0ccb9f022f788310dc6da5c20ae98fba1fcf8d9da25349bd8754dc) · [Linux-Protokoll](Tests31/Sortiment-Linux.txt). Die Prüfungen trennen Quellen, Suchtreffer, Kauf und tatsächliche Nutzung. Die 231 ursprünglichen Namen behalten ihre Prüfsumme. Die Sortenprüfung verlangt für jeden Saatgutnamen genau eine Pflanzenkarte ohne neue Kaufberechtigung. Der Hofatlas öffnet die Hauszwetschge und eine reine Katalogsorte im Pflanzenbuch, ohne den Hof zu ändern.

Die Fachmarktprobe prüft 189 Regalplätze in vier Drehungen. Ein Kauf für 24,25 € wird vor Abholung und nach dem Entladen neu geladen. Ein Liter am Beet bleibt ein Liter. Die Schnittpause bleibt wirksam. Im Modelltest werden Zeitlimit, Dienstausfall und ungültige Auswahl bei zwei Tagesentscheidungen simuliert. Ein fremder Hof, ein veralteter Vorschlag und eine Vorschau dürfen keinen Abschluss auslösen.

## Morgenvertrag

[Spielcode 69f02b39](https://github.com/themakina/Bloom-Prosper/commit/69f02b39ec5c601185354ffd2061cf62af982e3fbc2d8829431151b8283a57b1) · [Linux-Protokoll](Tests31/Morgenvertrag-Linux.txt). Der Windows-Lauf deckte eine unzulässige nachträgliche Friständerung in der Testvorbereitung auf. Die Morgenrunde vergleicht die beiden Fälligkeiten auf getrennten Höfen. Kern, Spiel und Zusatzlauf `--regen` unter Linux bestanden.

## Geräteprofil und Aufträge

[Spielcode c8ddf0d0](https://github.com/themakina/Bloom-Prosper/commit/c8ddf0d0eeb451fd7b97974d12e568d3c7b255e83347f0060f5fb4d3792009fd) · [Linux-Protokoll](Tests31/Geraeteprofil-Linux.txt) · Der Kern prüft die [Geräteempfehlung](../Entwicklung/KI-Pruefungen.md#benchmark-im-gerätefenster) mit Prüfuhr und die Folgen beider Referenzentscheidungen. Die Fensterprobe nutzt einen kontrollierten Anbieter und vergleicht den Hof byteweise. Nach einem Zeitlimit wartet die nächste Anfrage innerhalb ihrer eigenen Frist auf die tatsächliche Freigabe. Die Gegenprobe hält den ersten Aufruf nach dem Abbruch noch 150 ms aktiv.

Die Übergabe einer Dorfanfrage prüft die Konditionen ab Ausgabe oder Laden. Eine gleichzeitig geänderte Preisbasis und Belohnung darf keine Buchung auslösen. Nach Ablehnung bleiben drei Stück frei und beide Konten unverändert. Eine bereits vor dem Laden konsistent umgeschriebene Datei bleibt gesondert zu betrachten. Die Personalprüfung weist eine doppelte Belegung durch Spieler und Angestellte ab, lässt aber Pflege und Tränke am selben Stall zu.

## Werkzeugstand und Modellprobe

[Spielcode 2f257108](https://github.com/themakina/Bloom-Prosper/commit/2f2571083c7331b8160c2446cda9fc106fcca7acbafd707183b20c3d08d538e7) · Der [vollständige Linux-Lauf](Tests31/Werkzeugstand-Linux.txt) mit SDK 11.0.101 prüft Kern, Spiel ohne Bildausgabe und Hilfeziele. Die [Modellprobe mit Gemma 4 E2B](../Entwicklung/KI-Pruefungen.md#gemma-4-e2b-unter-linux) lief separat auf dem vorangehenden Stand mit unveränderter Spiellogik. Der Windows-Modellstart und die GPU-Messung bleiben offen.

## Modellfreigabe beim Pflanzenrat

Die [Zwischenprüfung](Tests31/Modellreserve-Linux.txt) im [Spielcode a6a959e6](https://github.com/themakina/Bloom-Prosper/commit/a6a959e635d7b8213bc7ef7382629f69840d2f76c9c70ceb168cbfb3aa726da2) umfasst Kern, Spiel ohne Bildausgabe und Hilfeziele. In der separaten Grafikprobe war die nächste Eingabe noch gesperrt. Der [Folgestand f4f43d57](https://github.com/themakina/Bloom-Prosper/commit/f4f43d570c7118b012b010d375260fa856e08b4984d81b3a3cf7cf6aba80cb7e) wartet auf die Freigabe und prüft erneut. Der [vollständige Lauf](Tests31/Modellfreigabe-Linux.txt) enthält zusätzlich die [Grafikprobe mit kontrollierten Antworten](../Entwicklung/KI-Pruefungen.md#wie-reagiert-der-pflanzenrat-auf-eine-gesperrte-anfrage). Die Zeitgrenze des Spiels bleibt unverändert.

## Preisbindung und Personalaufträge

**Teilprüfung** · [Spielcode 9c43053a](https://github.com/themakina/Bloom-Prosper/commit/9c43053ac3d7a7bf352e6f3be764914c20d18cc76abfddefdd29ecf01457b13b) · [Linux-Protokoll](Tests31/Preisbindung-Dienst-Linux.txt)

`--preiswege` prüft 66 Waren, drei Güten und vier Abnehmer. Die Stückrechnung stimmt bei neuen Angeboten in 792 Gütefällen und 264 Mengenfällen mit dem Gesamtbetrag überein. Die Probe stellt frühere Vereinbarungen nach und prüft nach Laden und Tageswechsel 66,00 € und 121,23 € gegenüber neuen 65,97 € und 121,20 €. Gleichzeitige Änderungen von Berechnungsgrundlage und Betrag bleiben ein offener Fall für Szenario I.

`--logik-kurz` zählt die tatsächlichen Auftragslisten unabhängig von der Anzeige. Neun Gegenproben decken Personal, Dienst, Werkzeug und Arbeitsziele ab. Der letzte Schritt darf über das Schichtende hinausreichen. Weitere Fahrzeug- und Flächenkonflikte bleiben offen.

## Nachbargebote am Hofstand

**Teilprüfung** · [Spielcode aa9644d3](https://github.com/themakina/Bloom-Prosper/commit/aa9644d34e7913afebd0053abd6dc9c221db0c72326b47ad1119079cccf203f1) · [Linux-Protokoll](Tests31/Nachbarpreis-Linux.txt)

`Tal.Tests --preiswege` vergleicht alle angebotenen Varianten in drei Runden, zwei Äpfel zum Wunschpreis und abgelehnte Anfragen. Der gespeicherte Hof bleibt bis zur Zusage bytegleich. Nach der Zusage scheitert eine zweite Annahme. Nach erneutem Laden wechselt genau ein Apfel den Besitzer. Beide Konten ändern sich um die Summe der Preiszeilen. Die gemeinsame Rundung und die persönliche Spielprobe bleiben offen.

## Freie Baukanten und Wegenden auf main

**Teilprüfung** · [Spielcode 3679b327](https://github.com/themakina/Bloom-Prosper/commit/3679b32769c18cc94f273b2e4457fba0302ca0d6a5112c30762302d0330e3295) · [Linux-Protokoll](Tests31/Freibau-Linux.txt) · [OpenGL und Spielverlauf](https://github.com/themakina/Bloom-Prosper/actions/runs/50495656555) · [Windows-Prüfung und weitere damalige Aufträge](https://github.com/themakina/Bloom-Prosper/actions/runs/50495695617)

Die Kernprobe mit `--freibau` prüft die [Abstände der Wände](GESTALTUNG.md#wann-dürfen-sich-zwei-bauflächen-berühren), die beiden Türen und den Kontostand. Sie lehnt einen nachträglich überlappenden Hof auch beim Laden ab. Das Drehen einer Wegvorlage trägt Zentimeter über Feldgrenzen hinweg. Ein Durchmesser von 8 m ist bei 4 m Radius möglich, ein Zentimeter mehr verlangt 5 m Radius.

Die Spielprobe mit `--tal-check --tal-freibau` klickt in die Wiese und korrigiert die Lage des zweiten Hofstands mit Strg und Pfeil rechts. Ein fünf Meter langer Weg belegt im gewählten Raster sechs Felder. Nach der Rückkehr zur freien Lage kostet die Gerade 5 €. Anschließend wird sie zurückgenommen und ein Kreisweg als Vorlage, dann als fertiger Weg geladen. Die Prüfung unter OpenGL verwendet ein virtuelles Fenster mit Softwaregrafik. Handprüfung auf einem Windows-PC und Bildzeitmessung bleiben offen.

Der [Ladevergleich](https://github.com/themakina/Bloom-Prosper/actions/runs/50495677773) erstellt einen Hof im [Ausgangsstand](https://github.com/themakina/Bloom-Prosper/commit/e5a4de841e4c7e9cf8eb911d507be65500dbd28099a854fa74d77e0d4a7bed68) und lädt die Datei im neuen Spiel. Er vergleicht Standort, Bogen, Türweg, zwei Bauphasen und 423,24 € Restguthaben. Die neu gespeicherte Datei stimmt Byte für Byte mit dem Original überein. Die acht Spielweisen über zwölf Welten und je 56 Tage behalten ihre Vergleichswerte.

## Wurzelraum vor dem Versetzen auf main

**Teilprüfung** · [Spielcode 4dc047ff](https://github.com/themakina/Bloom-Prosper/commit/4dc047ff5b0e789bf956e0d9a2da09648a38cdc082517438b195f00dd7a44196) · [Linux-Protokoll](Tests31/Wurzelraum-Linux.txt) · [OpenGL-Probe](https://github.com/themakina/Bloom-Prosper/actions/runs/50489600721/job/155789105028) · [Acht Spielweisen](https://github.com/themakina/Bloom-Prosper/actions/runs/50489997702).

Die Probe mit `--tal-check --tal-pflanzplatz` legt 16 Radieschen an und vergleicht zwei Abstände im selben Klimafeld. Bei Nährstoffmangel bekommen nur die engen Nachbarn mehr Stress und weniger Wuchs. Bei guter Versorgung und ausgeschalteter Nährstoffregel bleiben alle Einzelwerte gleich. Die Nährstoffvorräte und die Kasse stimmen in allen drei Paaren überein. Eine abgestorbene Pflanze konkurriert nicht mehr.

Aus **Vegetation → Bestand** die zweite Pflanze wählen, **Versetzen** öffnen, den Vorschlag mit **Mehr Platz** suchen und mit **Zum bisherigen Platz** verwerfen. Der Spielstand ist bytegleich. Die Suche wiederholen und den Vorschlag übernehmen. Nach dem Laden steht nur die zweite Pflanze anders. Die Probe unter Mesa llvmpipe bei 1280 × 720 prüft den Bedienweg. Die persönliche Beurteilung von Lesbarkeit und Spielgefühl ist offen.

Die [unabhängige Gegenrechnung](https://github.com/themakina/Bloom-Prosper/actions/runs/50490330536) prüft alle 30 Beetkulturen in vier Saatmustern von der Aussaat bis zur ersten Reife. Sie vergleicht jeden Standort mit allen anderen und nähert das gemeinsame Volumen durch 400 Querschnitte an. Bei 580 Kombinationen aus Kultur, Alter und Muster stimmen 4.303 Einzelwerte mit der Vorschau und der Druckberechnung überein, darunter 459 Überschneidungen. Ein absichtlich von 16 auf 24 Punkte erhöhter Faktor in einer getrennten Kopie löst die erwartete Abweichung aus. Dieser Rechentest ergänzt die Spielprobe am Radieschenpaar.

## Alle anstehenden Ernten im Hofbuch auf main

**Teilprüfung** · [Spielcode ce8e8409](https://github.com/themakina/Bloom-Prosper/commit/ce8e840963d00b8ad1751fc33ba265bfeb66f86917fc14b3e9086b0408da6ff1) · [Linux-Protokoll](Tests31/Ernteplan-Linux.txt). Mit `--tal-check --tal-uebersicht` die leere Ansicht öffnen, über Beete anlegen zum Pinsel wechseln und zwölf Beete bestellen. Die Probe setzt die Wachstumsalter für drei unterschiedliche Reifetage. Jedes Beet wird einmal gezählt. Stückzahl und Güte mit der Ernteberechnung vergleichen.

Das letzte von zehn Beeten des zweiten Tages über die zweite Seite öffnen. Ursachen, Rückkehr zum Tag, F1 und Sprung in den Garten prüfen. Nach dem Laden den ersten Bestand ernten und den Plan neu öffnen. Der erledigte Tag entfällt. Die [OpenGL-Probe](https://github.com/themakina/Bloom-Prosper/actions/runs/50418350207) lief unter Mesa llvmpipe bei 1280 × 720 Bildpunkten. Persönlicher Verlauf mit gestörtem Wachstum bleibt offen.

## Flugraum an einer Blüte auf main

**Teilprüfung** · [Spielcode 30166c46](https://github.com/themakina/Bloom-Prosper/commit/30166c46bebc98d04941a71e3ad80abe7236fa5bc743ca4347b2d21574a2ef20) · [Linux-Protokoll](Tests31/Flugraum-Linux.txt). Mit `--tal-check --tal-wildbienen` auf einer Kopie desselben Tomatenbeets den Flugraum vor dem Zaunbau, mit Zaun und nach seinem Rückbau vergleichen. Bei 50 cm Abstand bleiben 37 cm für den Flugkreis und 13 cm für Körper, Flügel und Abstand zur Kante. Dazu Seitenwand und Ecke eines um 37 Grad gedrehten Schuppens prüfen. Der Mittelpunkt des L-förmigen Beets liegt außerhalb der bepflanzten Fläche. Das Ziel des Falters muss innerhalb liegen.

Die [OpenGL-Probe](https://github.com/themakina/Bloom-Prosper/actions/runs/50417423921) lief unter Mesa llvmpipe bei 1280 × 720 Bildpunkten. Beim Lauf mit aktiver Grafik liest die Probe den tatsächlich an das Insektenmodell übergebenen Radius vor und nach dem Rückbau aus. Der Lauf ohne Bildausgabe prüft Geometrie und Simulation. Kein persönlicher Spieltest.

## Bauvergleich auf main

**Teilprüfung** · [Spielcode 29c9366f](https://github.com/themakina/Bloom-Prosper/commit/29c9366fe95a1dc3beb7ae085041492ae880ee9c3fd14b621636b925c755ed6c) · [Linux-Protokoll](Tests31/Bauvergleich-Linux.txt). Mit `--tal-check --tal-bauhilfe` alle sechs Baupläne aus dem Menü mit den Materialwerten abgleichen. Ein Schuppen mit neun Modulen hat 27 Schritte. Für den ersten Schritt fällt die Zeit eines Fundaments an.

Hofstand vor der Platzwahl öffnen, nächsten Schritt und gesamten Bedarf vergleichen, schließen und am selben Grundriss wiederholen. Kostenlos abstecken, Materialprüfung öffnen und den tatsächlichen Kaufpreis abgleichen. Die bezahlte Lieferung und die Teile vor Ort senken den offenen Einkauf. Die erste Montage während der Arbeit und nach dem Laden prüfen, danach fertigbauen und die Kasse kontrollieren.

Mit `--tal-check --tal-freight` F1 vor der Kühlzelle sowie Einbau, Solardach und Stromlimit prüfen. Die [OpenGL-Probe](https://github.com/themakina/Bloom-Prosper/actions/runs/50416823181) lief unter Mesa llvmpipe bei 1280 × 720 Bildpunkten. Persönliche Bedienung und weitere technische Umbauten bleiben offen.

## Einzelne Pflanzen versetzen auf main

**Teilprüfung** · [Spielcode 65c1a49e](https://github.com/themakina/Bloom-Prosper/commit/65c1a49e69f045ffcbf4f4a4fc2f1539d52a6724cc8e61c74652f16546682e12) · [Linux-Protokoll](Tests31/Pflanzplatz-Linux.txt). Mit `--tal-check --tal-pflanzplatz` eine Pflanze in jedem der vier Saatmuster versetzen. Die Probe vergleicht die Nachbarpositionen, verwirft den ersten Entwurf und prüft nach Bestätigung das Klimafeld, die Erneuerung des Modells und die Lage am nächsten Tag. Ein beschädigter Speicherstand mit einer Wurzel außerhalb des Beets muss abgewiesen werden.

Ein L-förmiges Pinselbeet prüft die Innenkante. Die freie Wiese ist gesperrt, der gegenüberliegende Schenkel nimmt die Pflanze auf. Mit `--tal-check --tal-schalter` auch Einzelpflanzen und Kochplan bei drei Auflösungen und jeweils drei Skalierungen prüfen.

Mit `--tal-check --tal-huelsen` über zwei Ernten die Blüten und Hülsen der tatsächlich erzeugten 3D-Modelle zählen. Beim ersten Durchlauf ließ sich eine versetzte Erbse nach dem Pflücken nicht wieder laden. Die Prüfung griff zu früh auf den kleineren Katalog des leeren Beets zu. Sie benutzt jetzt bereits vor dem Zuordnen der Pflanzen den vollständigen Hofkatalog. Nach dem Laden bleiben die Wurzeln erhalten. Erst die zweite Ernte räumt das Beet wieder frei.

Die [OpenGL-Probe](https://github.com/themakina/Bloom-Prosper/actions/runs/50415190933) prüft beide Abläufe unter Mesa llvmpipe bei 1280 × 720 Bildpunkten. Die optische Beurteilung im Garten bleibt offen.

## Kochplan und Obsternte auf main

**Teilprüfung** · [Spielcode 7ddcefce](https://github.com/themakina/Bloom-Prosper/commit/7ddcefce67417e5ec4242ec6d6147bdd529de4fd3956a724b0d21f665ddd581a) · [Linux-Protokoll](Tests31/Kochplan-Linux.txt). Mit `--tal-check --tal-kochplan` die Tests wiederholen. Vier Äpfel einer Güte aus zwei Ernten lassen sich nur einmal verteilen. Die früher verderbliche Charge kommt zuerst an die Reihe. Die beiden Äpfel einer anderen Güte bleiben getrennt. Ein zusätzliches Glas, ein belegter Platz, ein fehlender Cent und ein fehlender Liter werden einzeln berücksichtigt.

Im zweiten Durchgang einen Zwetschgenbaum pflanzen, gießen und ernten. Die eigene Ernte über **Obsternte** einplanen, einen Ansatz bestätigen und zwischen beiden Kochnächten laden. Am vorausgesagten Abholtag Sorte, Güte und Haltbarkeit des Glases prüfen.

Die [OpenGL-Probe](https://github.com/themakina/Bloom-Prosper/actions/runs/50413083502) lief unter Mesa llvmpipe bei 1280 × 720 Bildpunkten. Die persönliche Spielabnahme steht aus.

## Wildbienen und Kreditregeln auf main

**Teilprüfung** · [Spielcode 40089406](https://github.com/themakina/Bloom-Prosper/commit/400894066feb778337b262fee5ae17f666008c7b51350497efba3f0c9b6bc1cf) · [Linux-Protokoll](Tests31/Gartenleben-Linux.txt). Bei `--tal-check --tal-wildbienen` dieselben Blühstellen ungemäht, mit Saum und vollständig gemäht vergleichen. Der Lauf prüft auch den Besuch am Beet, Regen, Wiederbesiedlung, Winterruhe und das Laden. Doppelte Nistplätze werden abgewiesen.

Mit `--tal-check --tal-vertrag` zwei Höfe ohne Zahlungshilfe vergleichen. Jeder leiht 25 € und kauft vier Leuchten. An Tag 15 beginnt nur auf einem Hof die Sanierung. Nach dem Verkauf und vollständiger Tilgung bleiben beiden 9,35 €. Der zweite Tilgungsversuch muss scheitern. Erst an Tag 17 beziehungsweise 44 ist der nächste Antrag möglich.

Die [OpenGL-Probe](https://github.com/themakina/Bloom-Prosper/actions/runs/50411321791) lief unter Mesa llvmpipe bei 1280 × 720 Bildpunkten. Spielgefühl und Verständlichkeit sind gesondert zu prüfen.

## Kreiswege und freie Platzierung auf main

**Teilprüfung** · [Spielcode fc340c42](https://github.com/themakina/Bloom-Prosper/commit/fc340c42fc1dc2aec3aa39202e7035d14625dccb89cf5201dc53520ae064848e) · [Linux-Protokoll](Tests31/Bauplanung-Linux.txt). Mit `--tal-check --tal-gestalten` die Bauproben auf Hof 263 wiederholen. Die erste Gegenprobe belastete einen 8,76 m langen Kiesweg mit 22 € für alle berührten Felder. Das Spiel verteilt jetzt den Preis der Bogenfläche centgenau. Die Probe vergleicht den Preis mit den einzelnen Teilstücken und der Rücknahme.

Bei der freien Platzierung überquert der Test die Nullachse, dreht den Stand durch acht Winkel, prüft die Tür, lädt und verschiebt ihn bei unveränderter Identität. F1 und Esc erhalten den Entwurf. Mit `--tal-check --tal-schalter` auch Radius und freie Lage bei drei Größen und drei Skalierungen prüfen.

Die [OpenGL-Probe](https://github.com/themakina/Bloom-Prosper/actions/runs/50409850002) lief unter Mesa llvmpipe bei 1280 × 720 Bildpunkten. Spielgefühl und optische Nahtstellen zwischen älteren Wegen und Bogenstücken müssen noch direkt im Spiel beurteilt werden.

## Rundpinsel und Blühsaum auf main

**Teilprüfung** · [Spielcode eb2c0df8](https://github.com/themakina/Bloom-Prosper/commit/eb2c0df8679d337cc48293ef0de57de1ecedffa1b416bd7a039f5f4342a3f4c6) · [Linux-Protokoll](Tests31/GartenpinselOval-Linux.txt) · [Vergleich der Bauwerkzeuge](GESTALTUNG.md). Die neue Eingabeprobe scheiterte auf dem bisherigen Stand schon am L über acht Wiesenmeter. Das alte Muster wählte zunächst ausdrücklich den Gruppenstempel. Diese Bedienart bleibt unter **Gruppen**.

Mit `--tal-check --tal-gestalten` den Pinsel auf Hof 263 prüfen. Das L lässt die Mitte frei. Eine radierte Lücke trennt die Inseln. Übermalen, Abbruch, Rücknahme, Vorlage, Laden im Auftrag, Aussaat und erneutes Laden gehören zur Probe. Eine belegte zweite Stelle darf keine erste Teilbuchung auslösen. Vom 13 m² großen Mähkreis bleiben nach dem Radieren 12 m². Ein zusätzlicher Versuch lässt Gras und Blüten neben dem Beet stehen. Die Einstiegshilfe führt über weitere Beetaufträge bis zum laufenden Hof.

Die [OpenGL-Probe](https://github.com/themakina/Bloom-Prosper/actions/runs/50406683632) unter Mesa llvmpipe bestätigte das L und den gemähten Ring vor der anschließenden Kürzung des Knopfs für Ovale. Im letzten Lauf prüft die Formatprobe den Knopf **Oval** bei drei Fenstergrößen und jeweils drei Skalierungen. Die persönliche Sichtprüfung und die Beurteilung des Spielgefühls stehen aus.

## Wiese ohne Pollendreiecke auf main

**Teilprüfung** · Der [Spielcode b0e96b8c](https://github.com/themakina/Bloom-Prosper/commit/b0e96b8c770399c91a310e306cab5eca2f6372898a1f895cb2ca6d245dc6607a) enthält nach der Freigabe von 1.3.0.0 eine Änderung der Umgebungsdetails. Der [vollständige Linux-Lauf mit zusätzlicher Grafikprobe](Tests31/WieseOhnePollendreiecke-Linux.txt) prüft Kern, Godot-Client, Hilfeziele und die Darstellungseinstellungen ohne Bildausgabe.

Im selben Prüfhof mit 55 Gehölzen meldete die Grafikprobe je nach Stufe zuvor 0, 159, 385 und 683 Luftdetails. Jetzt meldet sie 0, 20, 48 und 83. Die Pollengruppe fehlt im Szenenbaum. Auf allen drei aktiven Stufen bleiben Wildbienen und Falter im Frühling und Sommer sichtbar. Der Test prüft außerdem Laub und Staub bei Böen, Regen und Windstille sowie die unveränderten Spielstanddaten.

Die [zusätzliche OpenGL-Probe](https://github.com/themakina/Bloom-Prosper/actions/runs/50401446229) hat die Spielszene im Kompatibilitätsrenderer mit Mesa llvmpipe geladen. Nach dem Zeichnen sind fünf Partikelgruppen vorhanden. Ihre Kapazitäten bleiben bei 188 fallenden Blättern, 52 Wildbienen, 31 Faltern, 140 vom Boden aufgewirbelten Blättern und 90 Staubwolken. Die 600 Pollendreiecke entfallen. Eine persönliche Sichtprüfung auf einer Grafikkarte steht aus.

## Veröffentlichte Windows-Version

**Freigabe 1.6.0.0** · 21.12.2026 · [Spielcode 5f209d7c4417](https://github.com/themakina/Bloom-Prosper/commit/5f209d7c4417b939d076a8110c1f0787097698f76157f2a031bf46f6ef8535df) · [Linux-Lauf](Tests31/Freigabe-1.6-Linux.txt) · [Windows-Lauf](https://github.com/themakina/Bloom-Prosper/actions/runs/50696667052) · [Windows-Paket und Prüfsumme](Freigaben/Windows-1.6.0.0.txt)

Linux und Windows verwenden denselben Spielcode. Der Windows-Lauf prüfte den Export, den ZIP-Inhalt und den Spielstart mit Referenzprüfung im entpackten Paket. Nach erneutem Download des Freigabeentwurfs stimmte die SHA-256-Prüfsumme überein. Die persönliche Spielabnahme mit Bild und Ton steht aus.

### Nachweis für 1.5.0.0

**Freigabe 1.5.0.0** · 20.12.2026 · [Spielcode 090a51fe94ba](https://github.com/themakina/Bloom-Prosper/commit/090a51fe94ba5d72a069ecfd98c3b16b6b1f42c81595a4bd71016f0354f3b545) · [Linux-Lauf](Tests31/Freigabe-1.5-Linux.txt) · [Windows-Lauf](https://github.com/themakina/Bloom-Prosper/actions/runs/50662021982) · [Windows-Paket und Prüfsumme](Freigaben/Windows-1.5.0.0.txt)

Linux und Windows verwenden denselben Spielcode. Der Windows-Lauf prüfte den Export, den ZIP-Inhalt und den Spielstart mit Referenzprüfung im entpackten Paket. Nach erneutem Download des Freigabeentwurfs stimmte die SHA-256-Prüfsumme überein. Erst der zweite Versuch des Laufs war grün: Im ersten bestand das Spiel alle Proben, Godot meldete beim Beenden aber nicht freigegebene Ressourcen als `ERROR`, und Spieltest.ps1 brach ab ([offener Punkt](../../TECHNICAL_DEBT.md#wechsel-auf-godot-48-und-net-11)). Die persönliche Spielabnahme mit Bild und Ton steht aus.

### Nachweis für 1.4.0.0

**Freigabe 1.4.0.0** · 19.12.2026 · [Spielcode 953b1e8a8235](https://github.com/themakina/Bloom-Prosper/commit/953b1e8a8235c9f64e15eb7a9bc3297941f58478fc6d17c10db69184dad28c9c) · [Linux-Lauf](Tests31/Freigabe-1.4b-Linux.txt) · [Windows-Lauf](https://github.com/themakina/Bloom-Prosper/actions/runs/50544365033) · [Windows-Paket und Prüfsumme](Freigaben/Windows-1.4.0.0.txt)

Linux und Windows verwenden denselben Spielcode. Der Windows-Lauf prüfte den Export, den ZIP-Inhalt und den Spielstart mit Referenzprüfung im entpackten Paket. Nach erneutem Download des Freigabeentwurfs stimmte die SHA-256-Prüfsumme überein. Die persönliche Spielabnahme mit Bild und Ton steht aus.

### Nachweis für 1.3.0.0

**Freigabe 1.3.0.0** · 18.12.2026 · [Linux-Lauf](Tests31/Freigabe-1.3-Linux.txt) · [Windows-Paket und Prüfsumme](Freigaben/Windows-1.3.0.0.txt) · [Freigabe 1.2.0.0](https://github.com/themakina/Bloom-Prosper/blob/release-1.2.0.0/docs/Weitental2/TESTING.md)

Der [Spielcode 4fca0f9a](https://github.com/themakina/Bloom-Prosper/commit/4fca0f9ac6584acccfab705b06c5f97ecd6749fa89c8bc086e7846c05b0e6acb) lief unter Linux durch den vollständigen Kernlauf, den Godot-Client ohne Bildausgabe und alle Hilfeziele. Das Protokoll enthält 520 Erfolgsmeldungen. Der [Windows-Lauf](https://github.com/themakina/Bloom-Prosper/actions/runs/50393499942) hat die ZIP erstellt, mit dem Quellstand verglichen und das entpackte Spiel mit der Spielstandprobe gestartet. Nach dem erneuten Download aus dem Entwurf stimmte die SHA-256-Prüfsumme überein. Sichtprüfung auf einer Grafikkarte, Hörprobe und persönliche Spielabnahme stehen aus.

## Einzelprüfungen für 1.3.0.0

**BP-025.11** · [Überstunden vor Dienstschluss](Tests31/Schichtende-Linux.txt) · [Spielcode b39068b8](https://github.com/themakina/Bloom-Prosper/commit/b39068b803f0f562e49207d9ee2d71fe505558d2b578130588ffee7984e079b1) · 514 Erfolgsmeldungen. Der vollständige Lauf umfasst den Kern, den Godot-Client ohne Bildausgabe und alle Hilfeziele.

Ist in der letzten halben Stunde noch dringende Arbeit offen, meldet sich die Hofpost einmal pro Person und Tag. Sie zeigt den Preis an. Du entscheidest im Fenster **Personal**, ob du die Stunde buchen möchtest.

**BP-032.13 und BP-134.03** · [Gießen und Saatgewinnung am Beet](Tests31/Beetgriff-Linux.txt) · [Spielcode 1a227886](https://github.com/themakina/Bloom-Prosper/commit/1a2278869653a94d194b1ce10721b73224ef70a79a05ff19a87ca29357aa3d8f) · 514 Erfolgsmeldungen. Der vollständige Lauf umfasst den Kern, den Godot-Client ohne Bildausgabe und alle Hilfeziele.

Die Beetkarte und das Rechtsklickmenü zeigen für **Gießen** und **Saat gewinnen** denselben Weg, dieselbe Vorschau und denselben Sperrgrund. Im Pflanzenrat kannst du die Wassermenge selbst einstellen.

**BP-038.10, BP-038.16 und BP-038.17** · [Mehr Auswahl in der Saatgutbank](Tests31/Saatwahl-Linux.txt) · [Spielcode be5977e7](https://github.com/themakina/Bloom-Prosper/commit/be5977e74d11480e0c4258d505ad7bd291211dcb0f142c5a142637e2d50e9bd3) · 518 Erfolgsmeldungen. Der vollständige Lauf umfasst den Kern, den Godot-Client ohne Bildausgabe und alle Hilfeziele.

Ab **Geschätzter Hof** wählst du bei der Auslese aus vier Nachkommen, ab **Musterhof** aus fünf. Überzählige eigene Saat kannst du nach Rückfrage verwerfen. Für die Aussaat reservierte Portionen und der Stammbaum bleiben erhalten.

**BP-042.06, BP-103.12 und BP-136.10** · [Frostwarnung in „Heute am Hof“](Tests31/Frosthinweis-Linux.txt) · [Spielcode 6c9af1bb](https://github.com/themakina/Bloom-Prosper/commit/6c9af1bb0087fbef3cf4919b3406442889b51b6f8aea1ef9c108a77d91c9692f) · 518 Erfolgsmeldungen. Der vollständige Lauf umfasst den Kern, den Godot-Client ohne Bildausgabe und alle Hilfeziele.

Wenn Vlies in der kommenden Nacht Beete retten kann und das Geld dafür reicht, bietet **Heute am Hof** den Schritt **Vlies legen** an. Erst deine Bestätigung im Hofbuch löst die Zahlung aus.

**BP-065.23** · [Unbenutzte Ware zurückbringen](Tests31/Marktrueckgabe-Linux.txt) · [Spielcode e5ab7822](https://github.com/themakina/Bloom-Prosper/commit/e5ab782208021f16664bdb794646573b0485d19391fd2a2f7a02d401d1ffbbd1) · 520 Erfolgsmeldungen. Der vollständige Lauf umfasst den Kern, den Godot-Client ohne Bildausgabe und alle Hilfeziele.

Im **Fachmarkt → Ausgabe** kannst du Saatgut, Großpackungen, Gläser, Kompost und Futterweizen gegen Beleg zurückgeben. Die Erstattung berücksichtigt Angebote und Mengenrabatte. Du erhältst das Geld bei der Übergabe.

## Frühere Freigaben

**Bisherige Angaben zu 1.2.0.0** · 18.12.2026 · [Linux-Lauf zur Freigabe](Tests31/Freigabe-1.2-Linux.txt) · [Freigabe 1.1.0.0](https://github.com/themakina/Bloom-Prosper/blob/release-1.1.0.0/docs/Weitental2/TESTING.md)

Der [Spielcode der Freigabe 1.2.0.0](https://github.com/themakina/Bloom-Prosper/commit/13ef090880a42c86344ff6cf3cba09ec4cdc741bfed7ac3e79328ce6af7e0d47) lief unter Linux mit Godot 4.8 und .NET 11 frisch übersetzt durch den vollständigen Kernlauf, den vollständigen Clientlauf ohne Bildausgabe und alle Hilfeziele. Das Windows-Paket baut der Workflow [Windows-Paket](../../.github/workflows/windows-paket.yml) beim Veröffentlichen auf einem Windows-Rechner von GitHub, prüft das Archiv mit `check_package.py --compare` und startet das entpackte Spiel mit `Spieltest.ps1` samt Altstand. Nur bei Erfolg hängen ZIP und Prüfsumme am Release. Grafikprobe mit Grafikkarte, Hörprobe und persönliche Spielabnahme fehlen.

**Bisherige Angaben zu 1.1.0.0** · 17.12.2026 · [Linux-Lauf zur Freigabe](Tests31/Freigabe-1.1-Linux.txt) · [Freigabe 1.0.0.0](https://github.com/themakina/Bloom-Prosper/blob/release-1.0.0.0/docs/Weitental2/TESTING.md)

Der [Spielcode der Freigabe 1.1.0.0](https://github.com/themakina/Bloom-Prosper/commit/51e5f0529187e0c00fd43074b8dd84cd380626f794232f6707b6154a027e34c5) lief unter Linux frisch übersetzt durch den vollständigen Kernlauf, den vollständigen Clientlauf ohne Bildausgabe und alle Hilfeziele. Das Windows-Paket baut der Workflow [Windows-Paket](../../.github/workflows/windows-paket.yml) beim Veröffentlichen auf einem Windows-Rechner von GitHub, prüft das Archiv mit `check_package.py --compare` und startet das entpackte Spiel mit `Spieltest.ps1` samt Altstand. Nur bei Erfolg hängen ZIP und Prüfsumme am Release. Grafikprobe mit Grafikkarte, Hörprobe und persönliche Spielabnahme fehlen.

**Bisherige Angaben zu 1.0.0.0** · 16.12.2026 · [Linux-Lauf zur Freigabe](Tests31/Freigabe-Linux.txt) · [Archivprüfung des Windows-Pakets](Tests31/Windows-Archiv.txt) · [Früherer Windows-Spielcode](https://github.com/themakina/Bloom-Prosper/commit/770a04324a9e741a8fe4e5e516e7c18d770cf50efb14be463f2f97e25ae2f1eb) · [Prüfstand](../Hofgarten/Pruefstand.json) · [Freigabe 0.2.0.30](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.30.md)

## Was ist für 1.0.0.0 geprüft?

Der [Spielcode der Freigabe](https://github.com/themakina/Bloom-Prosper/commit/057ed1408dbe568fd14b2a5439ac661bc55f19f0b1fd4eb58606904d780dff1d) lief unter Linux frisch übersetzt durch den vollständigen Kernlauf, den vollständigen Clientlauf ohne Bildausgabe und alle Hilfeziele. Das Windows-Paket wurde aus diesem Spielcode unter Linux mit Godot 4.5.1 .NET exportiert. Das Buildskript lief dabei vollständig durch, die Archivprüfung fand 202 Einträge, die Versionsressource 1.0.0.0 und ein mit dem Export bytegleiches Archiv.

- **Offen** · Das Paket 1.0.0.0 wurde unter Windows nicht gestartet. Spieltest.ps1, die Grafikprobe mit einer Grafikkarte, eine Hörprobe und die persönliche Spielabnahme fehlen. Alle seit 0.2.0.30 hinzugekommenen Teile sind nur unter Linux automatisch geprüft.

## Wo ist der aktuelle Prüflauf dokumentiert?

Der jüngste Lauf steht unter [Sammellandung 32 mit Außenflächen, Dorfprojekten, Fischarten, Jahresvergleich, eigener Stimme und klarem Glas](#sammellandung-32-mit-außenflächen-dorfprojekten-fischarten-jahresvergleich-eigener-stimme-und-klarem-glas) auf dem Spielcode 8da08c6. Davor kam [Sammellandung 31 mit Zustandszeichen auf schmalen Schaltflächen, Schiefer mit Flechten und Zoomhinweis in der Ego-Ansicht](#sammellandung-31-mit-zustandszeichen-auf-schmalen-schaltflächen-schiefer-mit-flechten-und-zoomhinweis-in-der-ego-ansicht) auf dem Spielcode 455a185. [Prüfstand und weitere Protokolle](../Hofgarten/Pruefstand.json) führen zu den zugehörigen Quellständen.

**Bis 1.3.0.0** · Die [fünf Einzelprüfungen](#einzelprüfungen-für-1300) und der [gemeinsame Freigabelauf](Tests31/Freigabe-1.3-Linux.txt) schließen die Version ab. [Quelltext und gemeinsame Hofproben](#quelltext-und-gemeinsame-hofproben-unter-linux) folgen auf die Gartenarbeiten. Die [Prüfläufe](../Hofgarten/Pruefstand.json) acht bis zehn nach 1.2.0.0 gelten [dichterem Laub, freien Beeten und Mischkulturen](#blätter-beetformen-und-mischkulturen-unter-linux). Der siebte belegt [Hofplatten und Weganschlüsse](#hofplatten-und-weganschlüsse-unter-linux) auf c26ea85. Der sechste belegt [Beetwahl und Umbau](#zwei-beetarten-im-freiland-unter-linux) auf dem Spielcode 597fb9d. Die [Probe zu Gras und Farn in der Ferne](#gras-und-farn-in-der-ferne-unter-linux) gehört zum fünften Spielcode dfec2b0. Davor kam der vierte Spielcode e8ac00c. Er lässt eine Lagerregel beim vollen Lager vorschlagen, die Ware mit dem meisten freien Vorrat in der eigenen Küche einzukochen oder auf dem Markt zum Preis wie von Hand zu verkaufen: [Volles Lager in den Betriebsregeln](#volles-lager-in-den-betriebsregeln-unter-linux). Davor kam der dritte Spielcode d32bfba. Er lässt die Langzeitprobe Ernteverluste aus Trockenheit, Fäulnis, Frost und Hagel einrechnen, damit sie wieder 50 Jahre durchläuft, ohne Spiel oder Spielregeln zu ändern: [Langzeitprobe mit Wetterverlusten](#langzeitprobe-mit-wetterverlusten-unter-linux). Davor kam der zweite Spielcode ce23f68. Er lässt Preise, Löhne und Anzeigen Kommazahlen wieder so in Euro umrechnen wie bis .NET 10, weil .NET 11 sonst manche Beträge um einen Cent anders rundet: [Euro-Beträge wie bis .NET 10](#euro-beträge-wie-bis-net-10-unter-linux). Davor kam der erste Spielcode 20d70ee. Er zeigt die Einheit der Zahlenfelder über die Formatangabe von Godot 4.8 statt der veralteten Endung, ohne Anzeige oder Spielregeln zu ändern: [Zahlenfelder mit Einheit](#zahlenfelder-mit-einheit-unter-linux). Davor kam der [Freigabelauf 1.2.0.0](Tests31/Freigabe-1.2-Linux.txt), davor der zehnte Spielcode nach der Freigabe 1.1.0.0, 7447491. Er bringt ein maschinenlesbares Abhängigkeitsregister, NuGet-Sperrdateien mit Prüfsummen, eine Prüfpipeline für Pull Requests mit Windows-Bau und Spielstart und eine Laufzeitprobe des Windows-Pakets, die die .NET-Version aus dem Zielframework liest, ohne Spielregeln zu ändern, und ist unter Linux mit vollständigem Kern- und Clientlauf und allen Hilfezielen geprüft: [Abhängigkeitsregister und Prüfpipeline](#abhängigkeitsregister-und-prüfpipeline-unter-linux). Davor kam der neunte Spielcode abeee89. Er stellt Spiel und Werkzeuge auf Godot 4.8 und .NET 11 mit C# 15 um und gleicht unter Compatibility den Himmelsnebel aus, den Godot 4.8 zusätzlich in Umgebungslicht und Spiegelungen rechnet, damit der Hof so hell bleibt wie unter Godot 4.5.1: [Godot 4.8 und .NET 11](#godot-48-und-net-11-unter-linux). Davor kam der achte Spielcode 15df7b0. Er gibt Anfragen, Aufträgen, angebotenen Lieferverträgen, den Geboten am Hofstand und mehreren Stücken in der Dorfrunde eine Preisaufschlüsselung in derselben Form wie Markt und Haustür, die auf den Cent den gezahlten oder gebotenen Betrag ergibt: [Aufschlüsselung für Hofstand, Aufträge und Lieferverträge](#aufschlüsselung-für-hofstand-aufträge-und-lieferverträge-unter-linux). Davor kam der siebte Spielcode d6c3512. Er bringt in den Betriebsregeln den Abbruch überholter Vorschläge, die nicht mehr ausgeführt werden und zur vollen Stunde entfallen: [Überholte Vorschläge in den Betriebsregeln](#überholte-vorschläge-in-den-betriebsregeln-unter-linux). Davor kam der sechste Spielcode 5a63138. Er lässt die Logikprüfung nach jedem Schritt prüfen, dass jede Ware in genau einer Charge liegt und keine Charge doppelt verplant ist und dass niemand krank, in Fortbildung, im Urlaub oder nach dem Weggang im Dienst ist: [Ware und Angestellte in der Logikprüfung](#ware-und-angestellte-in-der-logikprüfung-unter-linux). Davor kam der fünfte Spielcode 02750b9. Er ergänzt die Balance-Messung um einen nachlässigen Hof, die geernteten Stück, das Talgeschehen mit Kernwahl und Gegenmodell und einen wachsenden Hof über drei Jahre, ohne Spielregeln zu ändern: [Balance-Messung mit nachlässigem Hof, Talgeschehen und Wachstum](#balance-messung-mit-nachlässigem-hof-talgeschehen-und-wachstum-unter-linux). Davor kam der vierte Spielcode 2280bbe. Er bringt Pflaumenmus und Quittengelee in die Hofküche, die jetzt jede Baumfrucht mit eigenem Rezept verarbeitet: [Baumobst in der Hofküche](#baumobst-in-der-hofküche-unter-linux). Davor kam der dritte Spielcode f309f97. Er führt Warnungen zu Hitze, Gewitterguss und Hagel in ihre eigene Kette: [Warnungen zur passenden Kette](#warnungen-zur-passenden-kette-unter-linux). Davor kam der zweite Spielcode 87eaae4. Er bringt das Ressourcenregister mit acht Zuständen, Integrationsquote und Prüfungen auf Herkunft, Absatz und Dubletten: [Ressourcenregister mit Integrationsquote](#ressourcenregister-mit-integrationsquote-unter-linux). Davor kam der erste Spielcode 532dfc2. Er bringt in den Betriebsregeln die Saat für die Einkaufsliste, die der Saatvorrat vorschlägt oder selbst setzt, ohne zu kaufen: [Saat auf der Einkaufsliste in den Betriebsregeln](#saat-auf-der-einkaufsliste-in-den-betriebsregeln-unter-linux). Davor kam der [Freigabelauf 1.1.0.0](Tests31/Freigabe-1.1-Linux.txt), davor der sechzigste Spielcode nach der Freigabe 1.0.0.0, 78a1b39. Er bringt in der Betriebsübersicht die gefährdete Lieferung aus dem Liefervertrag, den Sprung zum Lieferplan im Fachmarkt und den Verderb der Nacht und ist unter Linux mit vollständigem Kern- und Clientlauf und allen Hilfezielen geprüft: [Gefährdete Vertragslieferung in der Betriebsübersicht](#gefährdete-vertragslieferung-in-der-betriebsübersicht-unter-linux). Davor kam der neunundfünfzigste Spielcode dac816f. Er bringt in die Logikprüfung einen fünften Zufallshof mit Liefervertrag, Betriebsregeln und Ernteversicherung, der nach jedem Schritt die Integritätsregeln des Master-Auftrags prüft, dazu eine Messprobe, die dieselbe Ware auf Markt, Haustür, Aufträgen und Lieferverträgen vergleicht: [Integritätsregeln und Preiswege](#integritätsregeln-und-preiswege-unter-linux). Davor kam der achtundfünfzigste Spielcode d5f3f8f. Er macht jede weitere Zukauffläche je bereits zugekaufter Fläche um 50 % ihres Grundpreises teurer, zeigt Preis und Grund im Planer und bringt die Balance-Messung für das erste Jahr: [Grundstückspreise je Zukauf](#grundstückspreise-je-zukauf-unter-linux). Davor kam der siebenundfünfzigste Spielcode 5ce4507. Er bringt fünf weitere Obstbäume aus der Baumschule: [Weitere Obstbäume aus der Baumschule](#weitere-obstbäume-aus-der-baumschule-unter-linux). Davor kam der sechsundfünfzigste Spielcode a5ef720. Er bringt längere Spieltage mit einer Spielminute je Sekunde bei 1×: [Längere Spieltage](#längere-spieltage-unter-linux). Davor kam der fünfundfünfzigste Spielcode 9120b79. Er bringt in den Betriebsregeln die Meldung fehlender Vertragsware vor einer Lieferung und einen Verlauf, der einen vollen Tag fasst: [Vertragsware und voller Tag in den Betriebsregeln](#vertragsware-und-voller-tag-in-den-betriebsregeln-unter-linux). Davor kam der vierundfünfzigste Spielcode de3134d. Er bringt den Mehrbedarf der Kühlzellen an heißen Tagen: [Kühlstrom bei Hitze](#kühlstrom-bei-hitze-unter-linux). Davor gehörte der Lauf zum dreiundfünfzigsten Spielcode 51ed6ca: [Erste Reife nach Nächten in der Betriebsübersicht](#erste-reife-nach-nächten-in-der-betriebsübersicht-unter-linux). Davor kam der zweiundfünfzigste Spielcode ede8d8a. Er bringt die Hitzewelle in den Talboten: [Hitzewelle im Talboten](#hitzewelle-im-talboten-unter-linux). Davor gehörte der Lauf zum einundfünfzigsten Spielcode d083ec4: [Hagelnetz und Hitzewelle in der Hofpost](#hagelnetz-und-hitzewelle-in-der-hofpost-unter-linux). Davor gehörte der Lauf zum fünfzigsten Spielcode 1f62cc2: [Aufträge, Auslastung und Sprung zum Beet in der Betriebsübersicht](#aufträge-auslastung-und-sprung-zum-beet-in-der-betriebsübersicht-unter-linux). Davor kam der neunundvierzigste Spielcode b443798. Er bringt zwölf weitere Beetkulturen und vier Gläser aus dem Pflanzenkatalog: [Neue Kulturen aus dem Pflanzenkatalog](#neue-kulturen-aus-dem-pflanzenkatalog-unter-linux). Davor kam der achtundvierzigste Spielcode 4e32f68. Er bringt die Betriebsregel für einen Ausfall im Team, die die Vertretung vorschlägt oder bis zum Kostenlimit selbst bucht: [Ausfall und Vertretung in den Betriebsregeln](#ausfall-und-vertretung-in-den-betriebsregeln-unter-linux). Davor kam der siebenundvierzigste Spielcode 46fb64a. Er bringt die Warnung vor Gewitterguss und Hagel in Hofpost und Talbote: [Gewitterwarnung in der Hofpost](#gewitterwarnung-in-der-hofpost-unter-linux). Davor gehörte der Lauf zum sechsundvierzigsten Spielcode 367aadf: [Ruhiger Inspektor](#ruhiger-inspektor-unter-linux). Davor kam der fünfundvierzigste Spielcode 12d03f5. Er bringt Lieferverträge mit Machbarkeitsprüfung in den Dorfhandel: [Lieferverträge](#lieferverträge-unter-linux). Davor kam der vierundvierzigste Spielcode e7095fe. Er bringt die Seite Ursachen im Hofbuch, die für jedes Beet zeigt, was Güte und erwartete Ernte bestimmt: [Ursachen für Güte und Ertrag](#ursachen-für-güte-und-ertrag-unter-linux). Davor kam der dreiundvierzigste Spielcode c267813. Er bringt Staunässe in Senken in die Wetterketten: [Staunässe in Senken](#staunässe-in-senken-unter-linux). Davor gehörte der Lauf zum zweiundvierzigsten Spielcode 139d64f: [Vorrang der Arbeit](#vorrang-der-arbeit-unter-linux). Davor gehörte der Lauf zum einundvierzigsten Spielcode 839d94a: [Ruhige Fenster in Handel, Grafik und Hofatlas](#ruhige-fenster-in-handel-grafik-und-hofatlas-unter-linux). Davor kam der vierzigste Spielcode 4ea5e45. Er bringt Betriebsregeln, die Gießen, Ernten oder die Wasserlieferung vorschlagen oder bis zu einem Kostenlimit selbst ausführen: [Vorschlag und Kostenlimit in den Betriebsregeln](#vorschlag-und-kostenlimit-in-den-betriebsregeln-unter-linux). Davor kam der neununddreißigste Spielcode dbfbd9a. Er bringt Verschleiß und Wartung der Kühlzellen als freiwillige Regel ins Spiel: [Verschleiß und Wartung](#verschleiß-und-wartung-unter-linux). Davor kam der achtunddreißigste Spielcode 8192792. Er bringt Hagel mit eigenem Schaden in die Kette Starkregen: [Hagel](#hagel-unter-linux). Davor gehörte der Lauf zum siebenunddreißigsten Spielcode f8f47a6: [Personalfenster mit Bereichen](#personalfenster-mit-bereichen-unter-linux). Davor kam der sechsunddreißigste Spielcode 00b50db. Er bringt Betriebsregeln, die sich auch bei leerem Brunnen, vollem Lager oder knapper Kasse in der Hofpost melden: [Brunnen, Lager und Kasse in den Betriebsregeln](#brunnen-lager-und-kasse-in-den-betriebsregeln-unter-linux). Davor kam der fünfunddreißigste Spielcode c224a0b. Er bringt die Betriebsaufgabe als freiwillige Regel in die Hofkasse: [Hofkasse und Betriebsaufgabe](#hofkasse-und-betriebsaufgabe-unter-linux). Davor kam der vierunddreißigste Spielcode b392ab8. Er bringt die Wirkungskette Starkregen mit dem Gewitterguss nach heißen Tagen und seiner Vorwarnung am Vortag: [Wirkungskette Starkregen](#wirkungskette-starkregen-unter-linux). Davor gehörte der Lauf zum dreiunddreißigsten Spielcode bb1aaf3: [Betriebsregeln](#betriebsregeln-unter-linux). Davor kam der zweiunddreißigste Spielcode 6460e24. Er räumt Spielmenü, Hofbuch, Fensterköpfe und das Hinweisband auf: [Ruhige Fenster und Menüs](#ruhige-fenster-und-menüs-unter-linux). Davor gehörte der Lauf zum einunddreißigsten Spielcode b869137: [Vertretung bei Ausfall](#vertretung-bei-ausfall-unter-linux). Davor gehörte der Lauf zum dreißigsten Spielcode 8437119: [Betriebsübersicht im Hofbuch](#betriebsübersicht-im-hofbuch-unter-linux). Davor kam der neunundzwanzigste Spielcode 9a49577. Er bringt die Wirkungskette Hitze mit heißen Tagen und Hitzewelle: [Wirkungskette Hitze](#wirkungskette-hitze-unter-linux). Davor schlüsselte der achtundzwanzigste Spielcode 056bc33 im Haushaltsbuch den Preis an der Haustür Zeile für Zeile auf: [Haushaltsbuch und Nachfrage im Dorf](#haushaltsbuch-und-nachfrage-im-dorf-unter-linux). Davor kam der siebenundzwanzigste Spielcode 0dcaffd. Er lässt Dorfbewohner nur so lange ruhen, wie ihr Anteil am Bildschritt reicht, speichert abgeschaltete Anschlüsse und die Merkliste des Ladens in fester Reihenfolge: [Teilschritt und feste Reihenfolge im Spielstand](#teilschritt-und-feste-reihenfolge-im-spielstand-unter-linux). Davor kam der sechsundzwanzigste Spielcode 5f156a8. Er rechnet Miras feste Tage als feste Zahlung in die Kassenprognose ein: [Miras feste Tage in der Kassenprognose](#miras-feste-tage-in-der-kassenprognose-unter-linux). Davor gehörte der Lauf zum fünfundzwanzigsten Spielcode df024bb: [Haushaltsbuch und Nachfrage im Dorf](#haushaltsbuch-und-nachfrage-im-dorf-unter-linux). Davor kam der vierundzwanzigste Spielcode 894282f. Er lässt das Gras im Bild nach der Feuchte seines Feldes dunkeln: [Gras nach der Feldfeuchte](#gras-nach-der-feldfeuchte-unter-linux). Davor brachte der dreiundzwanzigste Spielcode a10ddd8 Angaben aus dem Spielstand an Bauen, Land und Handel, die fest verplanten Zahlungen der nächsten sieben Tage beim Kauf von Land und Bauplänen und eine Zeilenprüfung aller Angaben an den Werkzeugen: [Schaltflächen und Bedienelemente](#schaltflächen-und-bedienelemente-unter-linux). Davor kam der zweiundzwanzigste Spielcode 8aed514. Er nennt im Haushaltsbuch auch Schausiegel und Schwerpunkt im Aufschlag an der Haustür: [Haushaltsbuch und Nachfrage im Dorf](#haushaltsbuch-und-nachfrage-im-dorf-unter-linux). Davor kam der einundzwanzigste Spielcode 53b6808. Er bringt die Tagesplanung durch Vorarbeit für Angestellte und feste Wochentage für Mira: [Tagesplanung durch Vorarbeit](#tagesplanung-durch-vorarbeit-unter-linux) und [Mira an festen Tagen](#mira-an-festen-tagen-unter-linux). Davor gehörte der Lauf zum zwanzigsten Spielcode 6b05f91: [Wiese nach der Feldfeuchte](#wiese-nach-der-feldfeuchte-unter-linux). Davor ließ der neunzehnte Spielcode c76c5a8 den Boden jedes Feldes nach Sonne, Schatten, Wind, Lage, Wassernähe und Bodenart in eigenem Tempo austrocknen, zeigte die Bodenfeuchte als sechste Standortkarte und im Bild des Hofs: [Bodenfeuchte je Feld](#bodenfeuchte-je-feld-unter-linux). Davor brachte der achtzehnte Spielcode 3c45277 die Handgriffe von Hühnerstall und Einkochküche aus dem Katalog des Rechtsklickmenüs in den Inspektor, ließ Marken geplanter Arbeiten nebeneinander rücken statt sich zu verdecken und nannte in der Meldung eines Handgriffs seinen Schritt im Arbeitsplan: [Handgriffe am Objekt, Personenkarte und Pause](#handgriffe-am-objekt-personenkarte-und-pause-unter-linux). Davor brachte der siebzehnte Spielcode 6f78852 Spätfrost als dritte Wirkungskette mit Frostnächten je Beet, Vlies, erfrorenen Apfelblüten und einer Lücke im Tal: [Wirkungskette Spätfrost](#wirkungskette-spätfrost-unter-linux). Davor brachte der sechzehnte Spielcode ab2670b das Haushaltsbuch mit der Nachfrage im Dorf und dem Aufschlag an der Haustür und die Ernteversicherung gegen Fäulnis aus Staunässe: [Haushaltsbuch und Nachfrage im Dorf](#haushaltsbuch-und-nachfrage-im-dorf-unter-linux) und [Ernteversicherung gegen Staunässe](#ernteversicherung-gegen-staunässe-unter-linux). Davor brachte der fünfzehnte Spielcode 46590bc die Schwerpunkte des Hofs mit Plätzen nach Rang in die Hofchronik und einen Aufschlag in jedes Gebot ihrer Schauklassen: [Schwerpunkte des Hofs](#schwerpunkte-des-hofs-unter-linux). Davor zählte der vierzehnte Spielcode Salz, Schatten, Enge und Nährstoffmangel bei der Güte nur noch einmal und brachte feste Szenarien in die [Logikprüfung](#systemübergreifende-logikprüfung-unter-linux). Davor ließ der dreizehnte Spielcode Blütenstaub, Laubtreiben und Staub der örtlichen Strömung der Windkarte folgen und Laub in böigen Nächten in den Windschatten wandern: [Blütenstaub, Staub und Laub im örtlichen Wind](#blütenstaub-staub-und-laub-im-örtlichen-wind-unter-linux). Davor ließ der zwölfte Spielcode 00ac31c robuste Zuchtlinien später von Schädlingen und Pilzen befallen werden und fester im Wind stehen und brachte die Auslese beim Saatgewinnen und den Geschmack eigener Linien in den Preis der Dorfrunde: [Befall, Wind, Auslese und Geschmack](#befall-wind-auslese-und-geschmack-unter-linux). Davor ließ der elfte Spielcode die Zeile über der Werkzeugleiste auf dem laufenden Hof als **Heute am Hof** stehen, die nennt, was als Nächstes ansteht: [Einstieg und Hofaufbau](#einstieg-und-hofaufbau-unter-linux). Davor brachte der zehnte Spielcode Stallarbeit und die übergebene Aussaat für Angestellte: [Stallarbeit und Aussaat](#stallarbeit-und-aussaat-unter-linux). Der neunte Spielcode brachte Angaben aus dem Spielstand an die Gartenwerkzeuge, eigene Pfeile an den Zahlenfeldern, Meldungen neben hohen Fenstern und Tastenkürzel in zweizeiligen Beschriftungen: [Schaltflächen und Bedienelemente](#schaltflächen-und-bedienelemente-unter-linux). Davor brachte der achte Spielcode das Startskript mit drei Profilen nach dem Arbeitsspeicher, die einzeilige Antwort des lokalen Modells und das mit dem Hof gespeicherte Entscheidungsprotokoll: [Lokale KI mit echten Sprachmodellen](#lokale-ki-mit-echten-sprachmodellen-unter-linux). Der siebte Spielcode brachte die Karte der Angestellten, Marken geplanter Arbeiten und Handgriffe im Inspektor: [Handgriffe am Objekt, Personenkarte und Pause](#handgriffe-am-objekt-personenkarte-und-pause-unter-linux). Der sechste Spielcode brachte elf Wertungen für Züchtung und Personal, einen siebten Rang und Hofsorten an der Dorfschau in die Hofchronik: [Wertungen für Züchtung und Personal](#wertungen-für-züchtung-und-personal-unter-linux). Davor brachte der fünfte Spielcode die Prognose für Ergebnis und Liquidität und die Ernteversicherung in die Betriebsrechnung: [Prognose und Ernteversicherung](#prognose-und-ernteversicherung-unter-linux). Davor nahm der vierte Spielcode die [systemübergreifende Logikprüfung](#systemübergreifende-logikprüfung-unter-linux) in den Kernlauf auf. Der dritte Spielcode brachte Angebotstage der Lieferanten und die Vorbestellung in den Fachmarkt: [Angebotstage und Vorbestellung im Fachmarkt](#angebotstage-und-vorbestellung-im-fachmarkt-unter-linux). Der zweite Spielcode ergänzte die Züchtung um die Widerstandskraft bei Trockenheit und Dauerregen und um den Sortenversuch im Beetvergleich: [Widerstandskraft und Sortenversuch](#widerstandskraft-und-sortenversuch-unter-linux). Als Erstes kamen Dauerregen, Staunässe und Drainage als zweite Wirkungskette hinzu: [Wirkungsketten Trockenheit und Dauerregen](#wirkungsketten-trockenheit-und-dauerregen-unter-linux). Der Freigabelauf bleibt im Archiv des Prüfstands, das Paket 1.0.0.0 und sein [Paketnachweis](Tests31/Windows-Archiv.txt) sind unverändert. Unter Windows wurde dieser Stand weder gebaut noch gestartet. Die nächste Versionsnummer folgt mit dem nächsten Windows-Lauf.

Die folgenden Abschnitte beschreiben die einzelnen Läufe mit ihrem jeweiligen Spielcode.

## Quelltext und gemeinsame Hofproben unter Linux

Die [deutschen Zeilenhinweise](../Entwicklung/Einstieg.md) und die gemeinsamen Projektverweise wurden auf [2a9ab33d](https://github.com/themakina/Bloom-Prosper/commit/2a9ab33d38a9df90d32a93c19ae50ced43ba3af928ce753f7bf7cb22c80ffb07) geprüft. Im [ersten Lauf](Tests31/Quellzeilen-Linux.txt) blieben sechs Warnungen im Testprojekt. Für die reine C#-Kommentierung wurden außerdem Syntaxbaum und Tokenfolge unter zwei Symbolkonfigurationen verglichen.

Der [zweite Lauf](Tests31/Pruefhelfer-Linux.txt) auf [fec6b60b](https://github.com/themakina/Bloom-Prosper/commit/fec6b60bd6ff75c5d90c733155ac0acebf28a5d73f7f254221e9f5885ad3f204) prüft den gemeinsamen Pflegetag, den Radieschenhof, Lagerchargen und das erneute Laden. Beide Builds sind ohne Warnungen und Fehler abgeschlossen. Beide Läufe enthalten jeweils 513 OK-Zeilen mit den Kernproben, dem Godot-Client ohne Bildausgabe und 142 Hilfeeinstiegen in zwei Größen. Grafikleistung, Windows-Paket und persönliche Sichtprüfung sind getrennt zu prüfen.

## Bereinigter Arbeitsbaum unter Linux

Der [Lauf auf 3589a819](Tests31/Altbestand-Linux.txt) enthält nach dem Entfernen der ausgemusterten HTML- und 2D-Fassungen 513 OK-Zeilen. Die vollständige Kette mit den Hilfezielen gilt für den aktiven 3D-Client ohne Bildausgabe. Die [früheren Anwendungen und Berichte](../../Historie/Dokumentation/README.md) liegen in einem festen Git-Stand.

Der [Linux-Lauf nach der Aktualisierung der Wegprobe](Tests31/Wegvergleich-Linux.txt) auf [b8dc41bc](https://github.com/themakina/Bloom-Prosper/commit/b8dc41bc2f417f6638196e791ae33e1a7f1d1ceb05dcc831aa26ef3f67e6eaa5) enthält 513 OK-Zeilen. Die nachfolgenden Vergleiche laufen separat.

## Vergleich mit früheren Spielständen und Messdaten

Diese Prüfungen benötigen die im Projekt behaltenen Vergleichsdaten. Im Projektordner ausführen. Für die letzte Probe muss PowerShell als `pwsh` verfügbar sein.

```sh
dotnet run --project native/Checks -c Release
dotnet run --project native/Tools/Wegprobe -c Release
python3 -B native/Tools/Betriebsvergleich/bericht.py --check
python3 -B native/Tools/frische.py docs/Weitental2/Tests18
python3 -B native/Tools/messprobe.py
```

Die [Wegprobe](../../native/Tools/Wegprobe/Program.cs) vergleicht 20 Höfe mit zwei historischen Prüfsummenreihen. Sie berücksichtigt die damalige Liste der Hilfeziele und die spätere Ergänzung der Sortenfrage beim Beetvergleich. Die Prüfsummen bleiben unverändert. Zwei Höfe aus 0.2.0.29 und der heutige Sommergarten haben keine alten Vergleichswerte. Bei allen 23 Fällen müssen die 1.679 aktuellen Hilfseinträge vor und nach dem Laden übereinstimmen. Die Hausgestaltung muss zum eigenen Haus führen. Die Stuhlgestaltung öffnet die eigene Terrasse oder ihre Bauplanung. Im Sommergarten prüft die Wegprobe zusätzlich vier Direktziele.

Die historischen Ladeproben prüfen frühere Speicherstände. Der [Betriebsvergleich](../../native/Tools/Betriebsvergleich/bericht.py) rekonstruiert den früheren Bericht. Die [Frischeprüfung](../../native/Tools/frische.py) rechnet die Reihen nach. Die [Messprobe](../../native/Tools/messprobe.py) prüft aufgezeichnete Zahlen und absichtlich verfälschte Eingaben ohne neue Bildaufnahmen. Die aktuellen Linux-Protokolle liegen in [Tests31](Tests31).

## Blätter, Beetformen und Mischkulturen unter Linux

Die Zahlen verlinken auf die Erfolgsmeldungen in den Läufen vom 18. Dezember 2026. Die Proben überschneiden sich. Alle liefen ohne Bildausgabe, auch bei der Wahl der Forward+-Shader.

| Gegenstand | Spielcode | Volltest | Garten | Forward+ |
| --- | --- | ---: | ---: | ---: |
| Blätter und Blüten | [819b1cd](https://github.com/themakina/Bloom-Prosper/commit/19a6825dd501b0726db6ee1b86d2ec346113e52b6af5f3df0dc33c9f59dd4b3e) | [509](Tests31/Gartenbluete-Linux.txt) | [93](Tests31/Gartenbluete-Garten-Linux.txt) | – |
| Formen und Schnitt | [eaff78d](https://github.com/themakina/Bloom-Prosper/commit/e9e0387b421bdda417f368413b546a52cda4fdcbd678c492479593e33e0f685a) | [512](Tests31/Beetformen-Linux.txt) | [95](Tests31/Beetformen-Garten-Linux.txt) | [95](Tests31/Beetformen-Forward-Linux.txt) |
| Mischkultur | [a560d6c](https://github.com/themakina/Bloom-Prosper/commit/4528eb920268bfd285051c03fac9a552bb5ebcabacb1d7363d767b790f2d427a) | [513](Tests31/Mischkulturen-Linux.txt) | [97](Tests31/Mischkulturen-Garten-Linux.txt) | [97](Tests31/Mischkulturen-Forward-Linux.txt) |

- **Blattwerk und Blüten.** Je Kultur vier erntereife Beete mit je 10.000 Messpunkten in Nah- und Fernstufe. Der Test zählt abgedeckte Punkte und Wurzeln für alle 30 Kulturen. Bei Kopfsalat, Tomate und Kürbis prüft er zusätzlich Mindestwerte. Die Gartenprobe wechselt Dichte, Entfernung und Wegverlauf.
- **Form und Pflege.** Kreis, Dreieck und ein L bleiben je ein Beet. Die Probe prüft Wurzeln, Bau, Umbau, freie Aussparung, Laden und einen sich kreuzenden Entwurf. Getrennte Pinselstriche lassen die Lücke frei. Bei Schnittlauch, Lavendel und Minze werden Austrieb und Entfernen getrennt geprüft.
- **Fläche und Teilernte.** Auf 16 m² prüft der Client vier Saatportionen und 64 Einzelpflanzen nach dem Laden. Im Kern erhält nur der 12-m²-Bereich 30 l über drei Kannen. Die Probe lädt einen Zwischenstand. Im runden Mischbeet behalten Radieschen und Schnittlauch einen gemeinsamen Rand, lassen sich getrennt räumen und anschließend vereinen.

[Messung mit Bildausgabe](../../TESTING.md#licht-und-pflaster-im-schaugarten-messen) · [Mischkultur selbst ausprobieren](SPIELTIPPS.md#wie-pflanze-ich-mehrere-kulturen-in-ein-beet)

## Hofplatten und Weganschlüsse unter Linux

Am 18. Dezember 2026 liefen auf dem [Spielcode c26ea85](https://github.com/themakina/Bloom-Prosper/commit/b06b5c2367fa41792d623641bd31d1a3947d3a61274a238197314b21d3d00f40) der [vollständige Linux-Lauf](Tests31/Hofplatten-Linux.txt) mit 479 Erfolgsmeldungen, die [Gartenprobe](Tests31/Hofplatten-Garten-Linux.txt) mit 58 und die [Gegenprobe mit der Shader-Auswahl für Forward+](Tests31/Hofplatten-Forward-Linux.txt) mit 58 Erfolgsmeldungen. Die Läufe überschneiden sich.

- **Platten.** Für jedes der vier Muster prüft Godot alle 256 Anschlussmöglichkeiten. Die Deckflächen liegen innerhalb der Wegzelle und auf unterschiedlichen Höhen. Die Wege verwenden je eine Oberfläche mit derselben Steintextur und Klimakarte. Der Test zählt 224 bis 325 Dreiecke je Wegstück einschließlich Rand.
- **Umgebung.** Die Gemeinde behält ihr eigenes Pflaster. Die Gartenprobe prüft die versetzten Reihen, die gemeinsamen Randpunkte und Kies am Rand. Die Wege zwischen Terrasse, Beeten und Gewächshaus bleiben nach dem Laden erhalten.

Alle drei Läufe verwendeten den Treiber ohne Bildausgabe. Godot prüft dabei den ausgewählten Shadercode. Die tatsächliche Spiegelung im Bildraum setzt eine aktive Forward+-Ausgabe voraus. Der [gesonderte Test mit Bildausgabe](../../TESTING.md#licht-und-pflaster-im-schaugarten-messen) erfasst die Schaugartenansicht und die Abweichung zwischen feuchten und trockenen Wegstücken.

## Zwei Beetarten im Freiland unter Linux

Am 18. Dezember 2026 liefen auf dem [Spielcode 597fb9d](https://github.com/themakina/Bloom-Prosper/commit/61309af341677174d1cf41e7d95853bc9222888743ecff0607b0d63ed7fcf2de) der [vollständige Linux-Lauf](Tests31/Hochbeete-Linux.txt) mit 478 Erfolgsmeldungen und die [Gartenproben](Tests31/Hochbeete-Garten-Linux.txt) mit 79 Erfolgsmeldungen. Die Läufe überschneiden sich. Zum vollständigen Lauf gehören die Abhängigkeiten, der Simulationskern, der Godot-Client und die Hilfeziele. Beide Builds waren fehlerfrei. Im Testprojekt blieben sechs bekannte Warnungen.

- **Kultur und Wasser.** Bei gleicher Radieschensaat und Sonne halbiert das Hochbeet die Wahrscheinlichkeit für neues Unkraut. Über eine Wachstumsnacht sank die Feuchte um fünf Punkte mehr als im ebenerdigen Beet. Die Prognose traf beide Werte. Der Wechsel der Bauart und zurück ergab vor dem Tageswechsel denselben gespeicherten Hof bis aufs Byte.
- **Bedienung.** Die Probe legt ein Hochbeet über eine gespeicherte Bauphase an und baut es in den Beetdetails in beide Richtungen um. Der Schaugarten prüft sieben Kulturen nach dem Laden, fünf Treffer am hinteren Rand und fünf Übergänge zur Wiese mit je 100 Schritten von einem Zentimeter. Die größte Höhenänderung des Körpers betrug 18,3 mm je Zentimeter Weg.
- **Modellgrenzen.** Strahlen durch die unteren Bretter prüfen die Außenkanten auch bei Versatz und Drehung. Bei Nachbarn gleicher Höhe entfällt die Trennwand. Unter Glas bleibt die niedrige Einfassung.

Der Lauf hatte keine Bildausgabe. Die [Windows-Prüfung](https://github.com/themakina/Bloom-Prosper/actions/runs/50341672436) hat das Paket gebaut, geprüft und das entpackte Spiel ohne Bildausgabe gestartet. Offen bleiben der visuelle Vergleich bei gleicher Kamera, die Animation der Füße an Ecken und Forward+. [Beide Gartenproben wiederholen](../../TESTING.md#prüflauf-nach-einer-änderung-am-spiel).

## Gras und Farn in der Ferne unter Linux

Die [zusätzliche Prüfung](Tests31/Alphaabdeckung-Linux.txt) gehört zum Linux-Spielcode dfec2b0 im [Prüfstand](../Hofgarten/Pruefstand.json), dem fünften Lauf nach der Freigabe 1.2.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die fotografierten Grashalme am Wiesenrand und die Farnwedel sind Flächen mit einer Maske: Was unter der Schwelle des Shaders liegt, 0,44 beim Gras und 0,47 beim Farn, bleibt durchsichtig. Aus der Ferne liest die Grafikkarte verkleinerte Fassungen der Maske, die Mip-Stufen. Beim einfachen Verkleinern mitteln sich die Halme mit dem Hintergrund und fallen unter die Schwelle: Die Grasmaske deckt in voller Größe 6,8 % ihrer Fläche, in Stufe 5 mit 32 Bildpunkten nur noch 1,5 % und ab Stufe 6 nichts mehr, die Farnmaske ab Stufe 7 nichts mehr. Seit Godot 4.8 passt der Import die Deckung jeder Stufe an die volle Größe an (`mipmaps/preserve_alpha_test_coverage`). Das wirkt nur auf den Alphakanal, deshalb kopiert der Import die Maske aus Rot in Alpha (`process/channel_remap/alpha`), und die Shader von Wiese und Farn testen Alpha. Die neue Clientprobe `OK ALPHAABDECKUNG` liest die importierten Masken, rechnet die Deckung bilinear wie die Grafikkarte und verlangt in den Stufen 1 bis 6 höchstens 20 % Abweichung von der vollen Größe: Gras 6,8 % und in Stufe 6 7,7 %, ohne Ausgleich 0,0 %; Farn 15,5 % und in Stufe 6 16,0 %, ohne Ausgleich 11,6 %. Rot hält zum Vergleich die Kette ohne Ausgleich. Mit Alphakanal liegen die beiden Masken als BC3 statt BC1 vor und brauchen je 1,4 statt 0,7 MB. Im Bildvergleich unter Compatibility (Ultra+, 836 × 470, Softwaredarstellung, siehe [Gras und Farn in der Ferne](MODERNISIERUNG.md#gras-und-farn-in-der-ferne)) ändern sich in der Vergleichsszene 1,35 % der Bildpunkte um mehr als 8 Stufen, in einem Blick über die Wiese aus 24 m 1,58 %, verteilt auf Halme und Wedel in mittlerer Entfernung. Die Farbbänder bleiben bis auf 0,001 gleich. Kern- und Clientlauf melden 478 Erfolgsmeldungen, die neue Probe und dieselben 477 wie der vierte Lauf, abweichend sind nur Zeiten. Spielregeln sind unverändert. Nicht geprüft sind das Bild auf einer Grafikkarte und Forward+, unter Windows baut, prüft und startet nur die Prüfpipeline das Paket ohne Grafikkarte.

## Langzeitprobe mit Wetterverlusten unter Linux

Die [zusätzliche Prüfung](Tests31/Langzeitprobe-Linux.txt) gehört zum Linux-Spielcode d32bfba im [Prüfstand](../Hofgarten/Pruefstand.json), dem dritten Lauf nach der Freigabe 1.2.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Langzeitprobe `native/Tools/Langzeit` spielt fünf kleine Höfe mit je einem Beet über viele Jahre, speichert und lädt jedes Jahr und prüft Kasse, Ware, Wasser und Ertragsprognose. Sie verlangte, dass jede Ernte genau der Prognose bei der Aussaat entspricht. Seit der Wirkungskette Spätfrost kann eine Frostnacht nach der Aussaat eine Einheit kosten. Deshalb brach die Probe beim gedüngten dichten Hof an Tag 396 mit „Abweichung von der Ertragsprognose“ ab, schon vor der Umrechnung wie bis .NET 10 und unter .NET 8 wie unter .NET 11. Jetzt muss die Ernte der Prognose bei der Aussaat abzüglich des stärksten Verlusts aus Trockenheit, Fäulnis, Frost und Hagel entsprechen und zugleich der Projektion, die das Spiel für das reife Beet zeigt. Über 50 Jahre laufen alle fünf Höfe durch, der gedüngte dichte Hof verliert 17 Einheiten an Frost, die Ausgabe nennt sie unter `weather`. Kern- und Clientlauf melden dieselben 477 Erfolgsmeldungen wie der zweite Lauf, abweichend sind nur Zeiten. Spiel und Spielregeln sind unverändert. Die Langzeitprobe gehört nicht zum Prüflauf, sie dient dem [Gleichlauf über .NET-Versionen](MODERNISIERUNG.md#gleichlauf-über-net-versionen).

## Euro-Beträge wie bis .NET 10 unter Linux

Die [zusätzliche Prüfung](Tests31/Dezimalumrechnung-Linux.txt) gehört zum Linux-Spielcode ce23f68 im [Prüfstand](../Hofgarten/Pruefstand.json), dem zweiten Lauf nach der Freigabe 1.2.0.0. Die zweite Zeile des Protokolls nennt den Commit. Seit .NET 11 wandelt die Laufzeit Kommazahlen (`double`, `float`) exakt in `decimal` um, bis .NET 10 rundete sie dabei auf 15 und 7 Stellen. Aus 0,955 wird so 0,9549999999999999600…, und der Betrag rundet auf 0,95 statt 0,96 €. Mit den Spielkernen der Freigabe 1.2.0.0 lagen unter .NET 11 dadurch 1.501 von 205.371 Marktpreisen (jede Ware des Markts, Nachfrage von 0,400 bis 1,600 in Tausendsteln, drei Güten) einen Cent unter .NET 8 und 10, und die Langzeitprobe endete nach fünf Jahren mit einem anderen Spielstand. `Decimals.From` (native/Core/Decimals.cs) rechnet jetzt wie .NET 8 bis 10 und gleicht an 4,4 Millionen Werten je Typ der Umwandlung von .NET 8.0.34 in Wert und Stellenzahl. Marktpreise mit Nachfrage, Maschinenmiete, Löhne nach Minuten und die Anzeigen von Längen, Litern und Geschwindigkeit nutzen nur noch diesen Weg, alle 205.371 Preise sind unter .NET 11 wieder gleich. Die neue Kernprobe `OK Dezimalumrechnung` prüft bekannte Werte und durchsucht den übersetzten Code von 12.710 Methoden in Bloom.Core und Tal.Core nach einer direkten Umwandlung. Mit einer absichtlich eingesetzten Umwandlung in den Löhnen schlug sie fehl. Sonst melden Kern- und Clientlauf dieselben 476 Erfolgsmeldungen wie der erste Lauf nach der Freigabe, abweichend sind nur Zeiten. Den Client durchsucht die Probe nicht, dort beträfe eine direkte Umwandlung nur die letzte Stelle einer Anzeige. Gleichlauf, Rechenzeit und Arbeitsspeicher unter .NET 8, 10 und 11 stehen in der [Modernisierung](MODERNISIERUNG.md#gleichlauf-über-net-versionen).

## Zahlenfelder mit Einheit unter Linux

Die [zusätzliche Prüfung](Tests31/Zahlenformat-Linux.txt) gehört zum Linux-Spielcode 20d70ee im [Prüfstand](../Hofgarten/Pruefstand.json), dem ersten Lauf nach der Freigabe 1.2.0.0. Die zweite Zeile des Protokolls nennt den Commit. Godot 4.8 führt die Endung `SpinBox.Suffix` als veraltet, beim Übersetzen des Spiels war das die letzte Warnung. Die Zahlenfelder neben den Schiebereglern zeigen ihre Einheit jetzt über `SpinBox.Format` mit `%s` und der Einheit: Godot setzt die Zahl so ein, wie das Feld sie ohne Format zeigt, die Einheit folgt nach einem Leerzeichen wie vorher. Ein Prozentzeichen wird dafür verdoppelt, Einheiten werden nicht übersetzt. Die Bedienungsprobe im Clientlauf liest jetzt den angezeigten Text „110 %“ der Schriftgröße, `OK Baulage` den Text „32 °“ beim Winkel im Bauplaner. Beide Proben liefen zuerst mit der alten Endung und danach mit `Format` grün, jeweils mit denselben 184 Erfolgsmeldungen im Clientlauf. Kern- und Clientlauf melden dieselben 476 Erfolgsmeldungen wie der Freigabelauf 1.2.0.0, das Spiel übersetzt ohne Warnung. Offen bleiben Forward+ auf einer Grafikkarte und die persönliche Abnahme.

## Abhängigkeitsregister und Prüfpipeline unter Linux

Die [zusätzliche Prüfung](Tests31/Werkzeugkette-Linux.txt) gehört zum Linux-Spielcode 7447491 im [Prüfstand](../Hofgarten/Pruefstand.json), dem zehnten Lauf nach der Freigabe 1.1.0.0. Die zweite Zeile des Protokolls nennt den Commit. Neu ist die erste Prüfung im Protokoll: `abhaengigkeiten.py` gleicht das [Abhängigkeitsregister](../Hofgarten/ABHAENGIGKEITEN.md) mit dem Repository ab. Sie findet 24 Einträge mit 27 festgelegten Versionen, das Zielframework `net11.0` in allen 27 Pfadangaben aktiver Skripte und Anleitungen und die beiden NuGet-Sperrdateien des Spiels für Debug und für den Windows-Export, deren Pakete zu Godot.NET.Sdk 4.8.0 passen und je eine SHA-512-Prüfsumme tragen. Das Spiel stellt seine Pakete nur noch im gesperrten Modus wieder her, ein abweichendes Paket bricht den Bau ab. Die Spielregeln bleiben gleich: Der Kernlauf meldet dieselben 290 Erfolgsmeldungen wie der neunte Lauf, der Clientlauf ohne Bildausgabe dieselben 184, und alle Hilfeziele laufen durch.

Die [Prüfung auf GitHub](../../.github/workflows/pruefung.yml) läuft bei jedem Pull Request nach main, nach jedem Merge und von Hand. Unter Linux prüft sie das Abhängigkeitsregister, die gesperrte Wiederherstellung mit Abbruch bei bekannten Schwachstellen ab mittlerer Schwere, die Registerwerkzeuge und öffentlichen Seiten, den vollständigen Kernlauf und die Clientproben ohne Bildausgabe mit allen Hilfezielen. Unter Windows baut sie das Paket mit Godot und Exportvorlagen von den Godot-Releases (SHA-512 geprüft), prüft das Archiv mit `check_package.py --compare` und startet das entpackte Spiel mit `Spieltest.ps1` samt Altstand. Sie lädt nichts hoch und legt weder Tags noch Releases an.

Ihr erster Lauf fand einen Fehler, den die Linux-Proben nicht sehen: Die Laufzeitprobe des Windows-Pakets verlangte fest .NET 8, deshalb endete der erste Start mit .NET 11 nach vier Sekunden. Sie liest die erwartete Hauptversion jetzt aus dem Zielframework des Spiels. Auf dem Spielcode dieses Laufs startete das Paket am 18. Dezember 2026 auf einem Windows-Runner von GitHub (Image windows-2025-vs2026, PowerShell 7.6.11, ohne Grafikkarte) mit der mitgelieferten Laufzeit .NET 11.0.1, verkaufte über zwei Prozesse mit 43,26 € Kassenstand und spielte beide Spielstände aus 0.2.0.29 weiter. Bau und Export dauerten 3:44 Minuten, der ganze Windows-Auftrag 6:25 Minuten ([Lauf auf GitHub](https://github.com/themakina/Bloom-Prosper/actions/runs/50202091085)). Das Archiv hat 215 Einträge, die beiden Sperrdateien sind aus den Exportvorgaben ausgeschlossen und liegen nicht mehr in der PCK. Offen sind ein Start mit Grafikkarte, Forward+ und die persönliche Abnahme.

## Godot 4.8 und .NET 11 unter Linux

Die [zusätzliche Prüfung](Tests31/Modernisierung-Linux.txt) gehört zum Linux-Spielcode abeee89 im [Prüfstand](../Hofgarten/Pruefstand.json), dem neunten Lauf nach der Freigabe 1.1.0.0. Die zweite Zeile des Protokolls nennt den Commit. Spiel, Prüfläufe und Werkzeuge übersetzen jetzt mit Godot.NET.Sdk 4.8.0 für .NET 11 (`net11.0`) mit C# 15. Die Spielregeln bleiben gleich: Der Kernlauf meldet dieselben 290 Erfolgsmeldungen wie der achte Lauf, der Clientlauf ohne Bildausgabe dieselben 184 mit demselben Wortlaut, und alle Hilfeziele laufen durch. Abweichungen gibt es nur bei gemessenen Zeiten und beim Speicher je Bild.

Godot 4.8 rechnet den Tiefennebel auch in die Lichtkarte des Himmels, aus der Umgebungslicht und Spiegelungen kommen ([GH-107958](https://github.com/godotengine/godot/pull/107958)). Unter Compatibility wurde die Vergleichsszene (Schaugarten an Tag 74 um 7:38 Uhr, Darstellung Ultra+, 836 × 470 Bildpunkte) dadurch 5,6 % heller als unter Godot 4.5.1. Der Himmel des Spiels wendet unter Compatibility den Himmelsnebel jetzt selbst an, wie unter Godot 4.5.1 nur auf den sichtbaren Himmel. Danach liegt die mittlere Helligkeit 0,02 % unter Godot 4.5.1, die mittlere Abweichung je Bildpunkt sinkt von 7,1 auf 3,2 von 255 Stufen, und 8 % statt 30 % der Bildpunkte weichen um mehr als 8 Stufen ab. Der Vergleich der beiden Godot-Versionen ist eine einmalige Bildprobe unter Linux mit Softwaredarstellung. Die [automatische Himmelsprobe](#zusätzliche-sichtprüfungen-in-godot) prüft in Godot 4.8 den sichtbaren Nebel und das reflektierte Licht getrennt. Forward+ behält den Nebel von Godot 4.8 und ist nicht gemessen. Messweg und Werte stehen im [Modernisierungsplan](MODERNISIERUNG.md#bildvergleich-und-himmelsnebel).

Aus demselben Spielcode wurde unter Linux das Windows-Paket mit Godot 4.8 exportiert. `check_package.py --compare` fand 215 Einträge, ein mit dem Export bytegleiches Archiv und die mitgelieferte .NET-Laufzeit 11.0.1. Offen sind der Start unter Windows mit `Spieltest.ps1`, eine Grafikprobe mit Grafikkarte unter Forward+ und die persönliche Spielabnahme.

## Balance-Messung mit nachlässigem Hof, Talgeschehen und Wachstum unter Linux

Die [zusätzliche Prüfung](Tests31/Balancevarianten-Linux.txt) gehört zum Linux-Spielcode 02750b9 im [Prüfstand](../Hofgarten/Pruefstand.json), dem fünften Lauf nach der Freigabe 1.1.0.0. Die zweite Zeile des Protokolls nennt den Commit. Der Lauf ändert keine Spielregel: Die Balance-Messung `--balance` spielt zusätzlich einen Hof, der nur jeden zweiten Tag gießt und nie jätet oder düngt, nennt die geernteten Stück und misst das Talgeschehen von Bloom Intelligence im Modus „Täglich automatisch“, einmal mit der Wahl des Kerns und einmal mit einer Modellattrappe, die jede erlaubte Rückfrage gegen den Spieler beantwortet, dazu einen wachsenden Hof, der alle heutigen Ziele kauft (BP-094.08). Sie ist Testcode und läuft nicht im Kernlauf mit, ihre Werte stehen in [Spielregeln und Balance](../../GAME_BALANCE.md#seit-1100--wie-fühlt-sich-das-erste-jahr-an). Die Belege der Grundstückspreise `OK Ein Hof` und `OK LANDPREIS` stehen auch in diesem Protokoll. Es enthält den vollständigen Kernlauf mit 290 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 184 und alle 142 Hilfeziele. Verlorene Stück durch Hitze, Gewitterguss und Hagel, Verkäufe am Hofstand mit Tagesnachfrage und ein echtes Sprachmodell misst die Balance-Messung noch nicht.

## Baumobst in der Hofküche unter Linux

Die [zusätzliche Prüfung](Tests31/Baumobst-Linux.txt) gehört zum Linux-Spielcode 2280bbe im [Prüfstand](../Hofgarten/Pruefstand.json), dem vierten Lauf nach der Freigabe 1.1.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Zutat eines Rezepts der Hofküche ist jetzt die Frucht seiner bevorzugten Sorte (`Inhalte/sort.json`, `orchard.fruit`) statt fest der Apfel. Neu sind Pflaumenmus aus der Hauszwetschge und Quittengelee aus der Konstantinopeler Apfelquitte. `OK Baumobst in der Hofküche` pflanzt je Rezept einen Baum der Sorte, erntet ihn, prüft, dass Äpfel die Frucht nicht ersetzen, setzt an, holt das Glas nach den Nächten am Herd ab und verkauft es (Pflaumenmus aus Hauszwetschge 34,62 €, Quittengelee aus Konstantinopeler Apfelquitte 42,53 €), mit Laden nach jedem Schritt. Das Glas trägt Sorte und um eine Stufe bessere Güte. `OK Sortenrein` und `OK Studio` gelten jetzt allen sechs Rezepten, `OK RESSOURCENREGISTER` zählt 57 Waren. Nicht geprüft: die Küchenseite Obsternte im Bild mit einer Zwetschgenernte, Windows und persönliche Abnahme.

## Ressourcenregister mit Integrationsquote unter Linux

Die [zusätzliche Prüfung](Tests31/Ressourcenregister-Linux.txt) gehört zum Linux-Spielcode 87eaae4 im [Prüfstand](../Hofgarten/Pruefstand.json), dem zweiten Lauf nach der Freigabe 1.1.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Ressourcenregister (`native/TalCore/ResourceRegister.cs`) ordnet jede Karte des Katalogs einem von acht Zuständen zu, von „Katalogisiert“ bis „Vollständig integriert“, und zählt die Integrationsquote je Gruppe. `OK RESSOURCENREGISTER` im Kernlauf prüft, dass jede Ware des Spiels eine Karte hat, jede spielbare Ware eine Herkunft (Anbau, Hofküche, Tierhaltung oder Teich) und einen Absatz (Markt, Abnehmer oder Verarbeitung) hat, kein Name in einer Gruppe doppelt steht und keine Art zweimal eingetragen ist. Zwei Gegenproben mit einer Ware ohne Karte und einer Ware ohne Absatz werden abgelehnt. Gattungen mit mehreren Namen ohne eigene Art (etwa Chili und Paprika) meldet die Zeile, ohne den Lauf anzuhalten. Nicht geprüft: Windows und persönliche Abnahme.

## Warnungen zur passenden Kette unter Linux

Die [zusätzliche Prüfung](Tests31/Warnkette-Linux.txt) gehört zum Linux-Spielcode f309f97 im [Prüfstand](../Hofgarten/Pruefstand.json), dem dritten Lauf nach der Freigabe 1.1.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 289 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 184 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main.

Die Kernproben `--heat` und `--downpour` prüfen an jedem Morgen von zwölf Sommern, dass die Hofpost Hitzewelle, Gewitterguss und Hagel mit dem Pfad ihrer eigenen Kette meldet. Der Godot-Client legt im zweiten Frühling, während der Spätfrost vorn steht, je eine Warnung zu Hagel und Hitze an: Die Karte „Ansehen“ öffnet die Kette Starkregen und die Kette Hitze und markiert die Meldung als gelesen. Die Proben der Wirkungsketten sind damit diesem Protokoll zugeordnet, das Protokoll des Kühlstroms bei Hitze bleibt der Beleg für den Stand davor. Windows und die persönliche Probe fehlen.

## Grundstückspreise je Zukauf unter Linux

Die [zusätzliche Prüfung](Tests31/Landpreis-Linux.txt) gehört zum Linux-Spielcode d5f3f8f im [Prüfstand](../Hofgarten/Pruefstand.json), dem achtundfünfzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die erste Zukauffläche kostet weiter ihren Grundpreis aus dem Seed, jede weitere je bereits zugekaufter Fläche die Hälfte des Grundpreises mehr. `OK Ein Hof` kauft in vier Welten alle sieben Flächen, prüft vor jedem Kauf den geltenden Preis und danach, dass das Kaufjournal genau die Summe der gezahlten Preise trägt. `OK LANDPREIS` kauft im Client die erste Fläche über den Planer, wählt die nächste und findet den Kaufknopf mit dem Aufschlag von 50 %; darunter nennt der Planer Grundpreis und Aufschlag. Die Balance-Messung `--balance` ist Testcode und läuft nicht im Kernlauf mit, ihre Werte stehen in [Spielregeln und Balance](../../GAME_BALANCE.md#seit-1100--wie-fühlt-sich-das-erste-jahr-an). Das Protokoll enthält den vollständigen Kernlauf mit 287 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 184 und alle 142 Hilfeziele. Eine Messung mit genutzten Zukaufflächen und der Blick unter Windows fehlen noch.

## Weitere Obstbäume aus der Baumschule unter Linux

Die [zusätzliche Prüfung](Tests31/Obstbaeume-Linux.txt) gehört zum Linux-Spielcode 5ce4507 im [Prüfstand](../Hofgarten/Pruefstand.json), dem siebenundfünfzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Neben dem Apfel gibt es fünf weitere Obstbäume: Konstantinopeler Apfelquitte, Hauszwetschge, Ungarische Beste (Aprikose), Roter Weinbergpfirsich und Granatapfel Provence. Die Zeile `OK Obstbäume` aus `--content` kauft und pflanzt jede Sorte, wartet bis zur Reife, prüft die Zeile „Heute am Hof“ des laufenden Hofs, pflückt, lädt den Hof neu und verkauft die Ernte. Sie prüft auch, dass nur Bäume derselben Frucht einander bestäuben. `OK SPÄTFROST BLÜTEN` aus `--frost` führt einen Aprikosenbaum mit, der schon einfache Frostnächte zählt. Der volle Kernlauf deckt Dorfschau (55 Erzeugnisse), Chronik, Kühlzelle und das Laden älterer Spielstände ab, der volle Clientlauf die unveränderten Apfeltexte. Nicht geprüft sind die neuen Bäume im laufenden Bild und unter Windows, eigene Fruchtformen, Winterfrost am Holz und die Verarbeitung der neuen Früchte in der Hofküche.

## Balance-Messung für das erste Jahr

`dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --balance 12 56` spielt in zwölf Welten einen einfachen Hof über 56 Tage und gibt je Variante (Stand, Saatpaket, Startgeld 45, Landkauf, Nachlässig, Talgeschehen, Talgeschehen mit Gegenmodell, Wachstum) eine Zeile `BALANCE …` mit Medianwerten aus (erster Verkauf, geerntete Stück, Kasse nach Woche 1, Tag 14, Tag 28 und Jahresende, erster bezahlbarer Ausbau, tiefster Kassenstand, Arbeitszeit je Tag, spätester Feierabend, Ernteverlust durch Trockenheit, Dauerregen und Spätfrost, bei den Talgeschehen auch Nachbarlieferungen und vom Modell geänderte Tagesentscheidungen, beim Wachstum erreichte Ziele, den Tag aller Ziele, Jahreszeiten ohne Ziel und die ungenutzte Kasse). Für die Ziele über drei Spieljahre gilt `--balance 12 168`. Der Lauf dauert etwa 30 Sekunden. Die Messung prüft keine Regel und gehört noch zu keinem Prüflauf. Werte und Deutung stehen in [Spielregeln und Balance](../../GAME_BALANCE.md#seit-1100--wie-fühlt-sich-das-erste-jahr-an).

## Neue Kulturen aus dem Pflanzenkatalog unter Linux

Die [zusätzliche Prüfung](Tests31/Kulturvielfalt-Linux.txt) gehört zum Linux-Spielcode b443798 im [Prüfstand](../Hofgarten/Pruefstand.json), dem neunundvierzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Zwölf weitere Beetkulturen stehen im Pflanzenkatalog: Gurke, Zwiebel, Knoblauch, Feldsalat, Petersilie, Fenchel, Brokkoli, Wassermelone, Ackerbohne, Kartoffel, Sellerie und Pfefferminze, dazu Gewürzgurken, Zwiebelconfit, Kartoffelsalat und Minzsirup. `OK Kulturfolge` baut im Kern jede Kultur aus dem Katalog in vier Pflanzmustern mit Kostenvorschau bis zum Verkauf an und kocht jedes Glas aus einer Beeternte. `OK Schauordnung` ordnet jedes Erzeugnis genau einer Klasse der Dorfschau zu. Die Chronikprobe lädt Höfe, die vor den neuen Kulturen gespeichert wurden. `OK BLATTPROBE` verlangt im Client für jede Kultur eine eigene Form im Beet, `OK KULTUREN` kauft die Saat im Handel und zieht alle neuen Kulturen im selben Hof bis zur Reife. Das Protokoll enthält den vollständigen Kernlauf mit 285 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 183 und alle 142 Hilfeziele. Offen sind die Sichtprüfung im laufenden Bild und ein Windows-Lauf.

## Hofkasse und Betriebsaufgabe unter Linux

Die Betriebsaufgabe ist eine freiwillige Regel neben der Sanierung. Die Kernprobe (`OK BETRIEBSAUFGABE`) lehnt die Regel ohne Sanierung ab, lässt einen Hof mit Sanierung, aber ohne die Regel 60 Tage weiterlaufen, setzt die Frist auf vier Wochen nach Beginn der Sanierung, verschiebt sie mit jeder Rate um eine Woche und beendet den Hof eine Woche nach der letzten Rate. Danach steht die Zeit still, ein Tagesabschluss wird abgelehnt, und Regel und Tag der Aufgabe überstehen Speichern und Laden; gefälschte Angaben lehnt das Speichern ab. Die Clientprobe (`OK BETRIEBSAUFGABE IM SPIEL`) zeigt den Schalter erst neben der Sanierung und anfangs aus, öffnet nach der Aufgabe die Speicherplätze ohne Schließen und prüft, dass die Zeit stillsteht. Die [zusätzliche Prüfung](Tests31/Betriebsende-Linux.txt) gehört zum Linux-Spielcode c224a0b im Prüfstand, dem fünfunddreißigsten Lauf nach der Freigabe 1.0.0.0, mit 281 Erfolgsmeldungen im Kern, 178 im Client und allen 142 Hilfezielen. Die [Prüfung auf dem Zweig](Tests31/Betriebsaufgabe-Linux.txt) steht dort als paralleler Beleg. Die Belege der Betriebsproben zeigen seitdem auf dieses Protokoll.

## Verschleiß und Wartung unter Linux

Verschleiß und Wartung sind eine freiwillige Regel für die Kühlzellen. Die Kernprobe (`OK VERSCHLEISS`) lässt eine Zelle ohne die Regel 30 Nächte ohne Verschleiß, zählt mit ihr einen Punkt je Nacht für das Alter und je einen für Nutzung und Intensivbetrieb, bucht die vorbeugende Wartung einmal als Instandhaltung, meldet die fällige Wartung bei 70 % und den Ausfall bei 100 %, nach dem die Zelle nicht mehr kühlt, repariert sie und prüft, dass die abgeschaltete Regel nicht wirkt. Zustand, Zähler und Kosten überstehen Speichern und Laden, gefälschte Werte lehnt das Speichern ab, und der Rückbau nimmt den Verschleiß mit. Die Clientprobe (`OK WARTUNG IM SPIEL`) schaltet die Regel im Kühlraum ein, zeigt bei einer frischen Zelle keine Wartung, wartet und repariert über den Knopf und prüft die Bedienflächen. Die [zusätzliche Prüfung](Tests31/Kuehlwartung-Linux.txt) gehört zum Linux-Spielcode dbfbd9a im Prüfstand, dem neununddreißigsten Lauf nach der Freigabe 1.0.0.0, mit 282 Erfolgsmeldungen im Kern, 179 im Client und allen 142 Hilfezielen. Die Belege der Betriebsproben zeigen seitdem auf dieses Protokoll.

## Lieferverträge unter Linux

Ein Liefervertrag bindet den Hof vier Wochen lang an einen Betrieb aus dem Dorf. Die Kernprobe (`OK LIEFERVERTRAG`) prüft Angebot und Machbarkeit ohne Ware, mit einer Woche und mit der Hälfte im Lager, schließt den Vertrag und lässt ihn kein zweites Mal zu. Am ersten Liefertag holt der Betrieb die niedrigste passende Güte zuerst ab und zahlt den festen Preis unter Lieferungen, ohne Anfragen und Verhältnis zum Abnehmer zu berühren. Fehlt Ware in der Mindestgüte, bucht der Abend die Vertragsstrafe. Stand und Bedingungen überstehen Speichern und Laden, fünf gefälschte Stände lehnt das Speichern ab, und erst ein vollständig erfüllter Vertrag bringt den Bonus. Die Clientprobe (`OK LIEFERVERTRAG IM SPIEL`) öffnet den Dorfhandel, zeigt Bedingungen und Machbarkeit, schließt den Vertrag über die Karte und prüft die Bedienflächen. Die [zusätzliche Prüfung](Tests31/Liefervertrag-Linux.txt) gehört zum Linux-Spielcode 12d03f5 im Prüfstand, dem fünfundvierzigsten Lauf nach der Freigabe 1.0.0.0, mit 285 Erfolgsmeldungen im Kern, 183 im Client und allen 142 Hilfezielen. Die Belege der Betriebsproben zeigen seitdem auf dieses Protokoll.

## Was war im früheren Windows-Paket geprüft?

Der [Windows-Verbundtest](Tests31/Verbund-Windows.txt) gehört zum [integrierten Spielcode](https://github.com/themakina/Bloom-Prosper/commit/a1a9cb7f2cf89fcce5c8727a061b1d87681f214c8a8676e0fa23291944012822). Die frische Quellkopie für den Export enthält denselben Spielcode. Die später übernommenen Linux-Protokolle ändern ihn nicht. Das Entwicklungsarchiv mit 202 Einträgen war bytegleich mit dem Export. Es gibt dafür keine öffentliche Freigabe.

- **Kern** · 64 Erfolgsmeldungen über die Läufe `--verbund`, `--chain`, `--chronicle`, `--mind`, `--brunnen`, `--breeding`, `--workforce` und `--centre`. Die Gebote decken 80 Kombinationen ab. Die Prüfung umfasst auch die reservierte Gießkanne, Lohn nach dem Laden, die Freigabe der letzten Packung, Trockenstress bei zwei Linien und die Grenze der täglichen Wasserlieferung.
- **Entpacktes Spiel** · Der automatisierte Spielbeginn umfasst beide Lieferwege für Wasser, die Saatgutbank, den ersten Verkauf und die lokalen Entscheidungsmodule. Auf den Neustart folgt eine einzige Übergabe. Der Altstand aus 0.2.0.29 lässt sich fortsetzen. Die Grafikprobe lief in Compatibility mit sechs Profilen.
- **Offen** · Die lokale KI wurde im Windows-Paket mit vorgegebenen Antworten und Ausfällen geprüft. Ein Lauf mit echten Modellgewichten liegt nur [unter Linux](#lokale-ki-mit-echten-sprachmodellen-unter-linux) vor. Die Bedienung der Personalverwaltung, eine Hörprobe und die persönliche Spielabnahme fehlen.

Nach dem Pakettest kamen die [Namensschilder am Fachmarkt](Tests31/Marken-Windows.txt) hinzu. Der Windows-Client prüfte mit OpenGL aus vier Blickrichtungen eine anklickbare Marke und drei reine Beschriftungen. Dieser Nachtrag wurde direkt im Projekt geprüft. Der Paketnachweis bleibt beim vorherigen Spielcode.

Danach kamen die [Lieferkette des Fachmarkts](#lieferzeiten-lieferengpässe-und-lieferplan-unter-linux) und [Einstieg und Hofaufbau](#einstieg-und-hofaufbau-unter-linux) hinzu. Beide sind nur unter Linux geprüft. Unter Windows wurden diese Spielcodes weder gebaut noch gestartet.

**Wiederherstellung** · Der [übernommene Stand](https://github.com/themakina/Bloom-Prosper/commit/4f3803e265974044a0a21e59470fd52975946c717043512530a6254023359553) ließ sich aus der vollständigen Git-Sicherung wiederherstellen. Alle 32 Referenzen und der Dateibaum stimmten überein. Die Objektprüfung und beide Release-Builds für Client und Kerntests liefen ohne Fehler oder Warnungen. Der veröffentlichte Windows-Download von 0.2.0.30 stimmte mit der SHA-256 auf GitHub und dem Paketnachweis überein.

Danach kam die vollständige Zuchtfolge hinzu, unter Linux mit vollständigem Kern- und Clientlauf und allen Hilfezielen geprüft: [Züchtung und Saatgutbank](#züchtung-und-saatgutbank-unter-linux). Der folgende Spielcode ergänzt im Rechtsklickmenü die Wege zur Wasserlieferung und zur Kreuzung und ist ebenso geprüft: [Handgriffe am Objekt](#handgriffe-am-objekt-personenkarte-und-pause-unter-linux). Der nächste Spielcode bringt die Pflanzenmechanik je Art und die Windlast in Kronenhöhe und ist ebenso geprüft: [Pflanzenmechanik, Windlast und Sturmneigung](#pflanzenmechanik-windlast-und-sturmneigung-unter-linux). Der darauf folgende Spielcode enthält die Betriebsrechnung im Hofbuch und ist ebenso geprüft: [Betriebsrechnung](#betriebsrechnung-unter-linux). Der folgende Spielcode enthält zusätzlich die Dorfschau mit ihren Schausiegeln und ist ebenso geprüft: [Hofchronik, Dorfschau und Stammkunden](#hofchronik-dorfschau-und-stammkunden-unter-linux). Der folgende Spielcode bringt das Fenster Personal mit Dienstplan, Aufgaben und Lohnbuch und ist ebenso geprüft: [Personal unter Linux](#personal-unter-linux). Der folgende Spielcode richtet die empfohlene Kaufmenge im geführten Einkauf nach Regalbestand und Kasse und ist ebenso geprüft: [Einstieg und Hofaufbau](#einstieg-und-hofaufbau-unter-linux). Der folgende Spielcode nennt bei einer gesperrten Anfrage an das lokale Sprachmodell die Grenze des Rechners und bringt die Spielprobe gegen ein echtes Modell und ist ebenso geprüft: [Lokale KI mit echten Sprachmodellen](#lokale-ki-mit-echten-sprachmodellen-unter-linux). Der letzte Spielcode vor der Freigabe gibt allen Schaltflächen gemeinsame Rollen und Zustände, vom Hauptmenü bis zum Fenster Personal, und ist ebenfalls unter Linux mit vollständigem Kern- und Clientlauf und allen Hilfezielen geprüft: [Schaltflächen und Bedienelemente](#schaltflächen-und-bedienelemente-unter-linux). Das frühere Windows-Paket enthält diese Stände nicht, das Paket 1.0.0.0 enthält sie.

Die folgenden Linux-Proben und der frühere Windows-Lauf behalten ihren jeweiligen Code-Stand im [Nachweisverzeichnis](../Hofgarten/Pruefstand.json).

## Windkarte und Ortsvergleich unter Linux

Die [zusätzliche Prüfung](Tests31/Wind-Linux.txt) gehört zum Linux-Spielcode im [Prüfstand](../Hofgarten/Pruefstand.json). Die zweite Zeile des Protokolls nennt den Commit. Der Kern prüft die acht Himmelsrichtungen, Abschirmung, Böen, Glas, den Tageswert und erneutes Laden. Für das örtliche Windfeld prüft er die Düse zwischen zwei Schuppen, den Stau vor der Wand, die Umlenkung an beiden Ecken, Rückströmung und Nachlauf, Innenraum und Dach, das Höhenprofil, eine Laubkrone im Sommer und im Winter, eine Kuppe, den Wertebereich aller Felder in 16 Richtungen und gleiche Werte nach dem Laden ohne Änderung des Spielstands. Der Godot-Client prüft ohne Bildausgabe die Navigation, den Wechsel der Fläche, den Vergleich und das Lösen. Dazu kommen gedrehte Pfeile und Wirbel auf der Karte, die Werte in drei Höhen und der Abgleich, dass das Feld für die Pflanzenbewegung dieselben Wirbel zählt wie das Kartenmodell. Der Kartenversatz wird rechnerisch geprüft. Eine echte Maus und die Sichtprüfung der neuen Karte stehen aus.

Seit der Pflanzenmechanik sind diese Proben dem [neueren Protokoll](#pflanzenmechanik-windlast-und-sturmneigung-unter-linux) zugeordnet. Das frühere Protokoll bleibt der Beleg für den Stand davor.

## Pflanzenmechanik, Windlast und Sturmneigung unter Linux

Die [zusätzliche Prüfung](Tests31/Pflanzenwind-Linux.txt) gehört zum Linux-Spielcode e86c169 im [Prüfstand](../Hofgarten/Pruefstand.json). Die zweite Zeile des Protokolls nennt den Commit. Die Windlast ersetzt die bisherige Regel für Windstress an allen Beeten. Das Protokoll enthält deshalb den vollständigen Kernlauf, den vollständigen Clientlauf ohne Bildausgabe und alle Hilfeziele, frisch übersetzt nach der Zusammenführung mit dem Weltmenü. Die Proben zum örtlichen Windfeld und zur Windkarte laufen darin mit.

Der Kern prüft für alle 19 Kulturen Wuchsform, Schwingdauer, Auslenkung und die Reihenfolge der drei Grenzen. Bei gleichem Wind steht die Sonnenblume in 1,82 m Höhe über der Kippgrenze, der Kopfsalat in 0,22 m wiegt sich nur. Geprüft sind der Sämling, durchnässter Boden, der Tageswert in Kronenhöhe, ein Zaun, der den Kopfsalat schützt und die Sonnenblume nicht, und Basilikum unter Glas. Fünf Höfe erleben dieselben Sturmnächte mit unterschiedlichen Regeln. Nur mit der Regel Sturm legen sich die Sonnenblumen in Richtung der örtlichen Strömung um. Nur mit der Regel Pflanzenschäden bleiben Narben und abgestorbenes Gewebe. Der Kopfsalat bleibt unversehrt. Dazu kommen das Aufrichten in drei ruhigen Nächten, der Bruch bei stärkeren Böen, gleiche Spielstände nach dem Laden und abgelehnte Abfragen.

Der Godot-Client prüft ohne Bildausgabe, dass die Windkarte für ein bepflanztes Beet dieselben Werte nennt wie der Kern, zur Spielzeit und um 14 Uhr. Fünf Pflanzennetze tragen Auslenkung, Schwingdauer und Blattspiel aus der Kerntabelle. Der Apfelbaum erhält seine Werte für Stamm, Ast und Blatt. Ein Sturmhof aus dem Kern wird geladen, und die Ansicht liest dieselbe Neigung in Windrichtung. Eine Darstellungsprobe mit OpenGL-Softwaredarstellung übersetzte alle Shader ohne Fehler. Sichtproben mit derselben Darstellung zeigten umgelegte Sonnenblumen neben stehenden, den Schaugarten im Regen, ein Beet im Dauerwind, den Apfelbaum mit roten Äpfeln und einen Falter in Farbe. Beides ist nicht Teil des Protokolls. Der Windows-Export, eine echte Grafikkarte und die Sichtprüfung des Schwingens im laufenden Bild stehen aus.

Seit der Luftfracht sind die Proben zu Windfeld, Windlast und Windkarte dem [neueren Protokoll](#blütenstaub-staub-und-laub-im-örtlichen-wind-unter-linux) zugeordnet. Das Protokoll der Pflanzenmechanik bleibt der Beleg für den Stand davor.

## Blütenstaub, Staub und Laub im örtlichen Wind unter Linux

Die [zusätzliche Prüfung](Tests31/Luftfracht-Linux.txt) gehört zum Linux-Spielcode bd6c59e im [Prüfstand](../Hofgarten/Pruefstand.json), dem dreizehnten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Laub, Schnittgut und Samen wandern nachts mit der örtlichen Strömung, und das Bild liest dieselbe Strömung. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 265 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 167 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit allen Paketen, die seit der Freigabe in main liegen. Die Kernprobe belegt Strömung, Driftweg, Wände, Düsen, Taschen hinter Wänden, Staubquellen und die Wanderung des Laubs in einer Böennacht als Rechenwerte. Die Clientprobe belegt, dass der Weg im Bild nach 12 m höchstens 0,4 m vom Kern abweicht, dass Laubtreiben und Staub an ihren Feldern starten und dass Böenfront und Wolkenschatten bei Windwechsel und Pause im Takt bleiben, nicht das Erscheinungsbild. Gesehen wurde die Darstellung nur in einer privaten Sichtprobe in der Softwaredarstellung. Windows und die persönliche Probe fehlen.

Seit der Bodenfeuchte sind die Proben zu Windfeld, Windlast, Windkarte und Luftfracht dem [neueren Protokoll](#bodenfeuchte-je-feld-unter-linux) zugeordnet. Das Protokoll der Luftfracht bleibt der Beleg für den Stand davor.

## Bodenfeuchte je Feld unter Linux

Die [zusätzliche Prüfung](Tests31/Bodenfeuchte-Linux.txt) gehört zum Linux-Spielcode c76c5a8 im [Prüfstand](../Hofgarten/Pruefstand.json), dem neunzehnten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Feuchte je Feld bestimmt, wo Staub aufsteigt, und der Boden im Bild liest sie. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 273 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 171 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit allen Paketen, die seit der Freigabe in main liegen. Die Kernprobe belegt, dass Regen jeden offenen Boden tränkt, dass die Felder nach zwei trockenen Tagen um das Talmittel streuen, dass Schatten, Ufer und Senke langsamer und Kuppe und Kies schneller trocknen, dass Beete ihre eigene Feuchte behalten, dass in einer langen Dürre alles austrocknet und dass Laden nichts verändert. Die Clientprobe belegt die Ebene Feuchte, die Zeile im Standortfenster und dass der Boden im Bild dieselben Werte trägt wie der Kern, nicht das Erscheinungsbild. Gesehen wurde das Bild nur in einer privaten Sichtprobe in der Softwaredarstellung. Windows und die persönliche Probe fehlen.

Seit dem Wiesenwuchs nach der Feldfeuchte sind die Proben zu Windfeld, Windlast, Windkarte, Luftfracht und Bodenfeuchte dem [neueren Protokoll](#wiese-nach-der-feldfeuchte-unter-linux) zugeordnet. Das Protokoll der Bodenfeuchte bleibt der Beleg für den Stand davor.

## Wiese nach der Feldfeuchte unter Linux

Die [zusätzliche Prüfung](Tests31/Wiesenfeuchte-Linux.txt) gehört zum Linux-Spielcode 6b05f91 im [Prüfstand](../Hofgarten/Pruefstand.json), dem zwanzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Nacht der Wiese läuft auf jedem Hof, deshalb enthält das Protokoll den vollständigen Kernlauf mit 273 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 171 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main. Die Kernprobe belegt an einem trockenen, bewölkten Tag, dass Gras im feuchten Schatten um 10 und in der trockenen Sonne um 6 wächst und Moos nur im Feuchten kommt. Die Laubprobe der Luftfracht belegt, dass Laub im feuchten Lee am Zaun schneller verrottet. Wie die Wiese im Bild aussieht, ist nicht geprüft. Windows und die persönliche Probe fehlen.

Seit der Grasfarbe nach der Feldfeuchte sind die Proben zu Windfeld, Windlast, Windkarte, Luftfracht, Bodenfeuchte und Wiese dem [neueren Protokoll](#gras-nach-der-feldfeuchte-unter-linux) zugeordnet. Das Protokoll der Wiese bleibt der Beleg für den Stand davor.

## Gras nach der Feldfeuchte unter Linux

Die [zusätzliche Prüfung](Tests31/Grasfeuchte-Linux.txt) gehört zum Linux-Spielcode 894282f im [Prüfstand](../Hofgarten/Pruefstand.json), dem vierundzwanzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Wiese steht in jedem Bild, deshalb enthält das Protokoll den vollständigen Kernlauf mit 275 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 173 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main. Die Clientprobe der Feuchtekarte belegt, dass jedes Material der Wiese dieselbe Feuchtetextur liest wie der Boden. Ein Lauf mit OpenGL in der Softwaredarstellung übersetzte die Shader ohne Fehler. Wie stark das Gras auf feuchten Feldern dunkelt, ist nicht gesehen. Windows und die persönliche Probe fehlen.

## Fachmarkt, Saisonsortiment und Dorfeinkauf unter Linux

Die [zusätzliche Prüfung](Tests31/Fachmarkt-Linux.txt) gehört zum Linux-Spielcode 2a56754. Der Kern prüft das Sortiment je Jahreszeit sowie bezahlte Ware und Wageninhalt über den Saisonwechsel. Beim Dorfeinkauf geht ein Haushalt zum Regal, nimmt die letzte Packung vor der Hofperson, bezahlt an der Kasse aus der Haushaltskasse und trägt den Einkauf heim. Geprüft sind auch die Rücklage von 80 €, der Vorrang einer Übergabe am Hof, das Tagesende mit vollem Korb und der Nachschub am Morgen.

Für die Kassenschlange prüft der Kern das Anstellen mit und ohne Ware, drei Wartende, das Aufrücken, das Verlassen der Reihe, die Geduld der Haushalte und die Bedienung am Band, wenn die Hofperson am Terminal stehen bleibt. Jeder Zwischenstand wird gespeichert und geladen. Ein Dauerlauf über 28 Tage mit zufälligen Rundgängen, Wartezeiten und häufigem Laden zählt Käufe, überholte Regalwege, Wartefälle und aufgegebene Einkäufe.

Der Godot-Client prüft ohne Bildausgabe das leere Winterregal, den Saisongrund am Regal, den Korb mit der Packung in der Hand des Dorfkunden, den Rundgang ohne den genommenen Artikel, die Schiebetür für Dorfkunden, den Platz in der Schlange im Kassenfenster, **Schlange verlassen**, das Laden in der Schlange und die Zahlung nach dem Aufrücken. Eine Sichtprobe mit OpenGL-Softwaredarstellung zeigte den Kunden mit Korb im Gang und drei Wartende an den Bodenmarken. Sie ist nicht Teil des Protokolls. Eine echte Maus und die Sichtprüfung von Kundschaft, Schlange und Winterregal stehen aus.

## Lieferzeiten, Lieferengpässe und Lieferplan unter Linux

Die [zusätzliche Prüfung](Tests31/Lieferkette-Linux.txt) gehört zum Linux-Spielcode d29fbbc im [Prüfstand](../Hofgarten/Pruefstand.json). Die zweite Zeile des Protokolls nennt den Commit. Die Lieferzeit ändert den Nachschub aller Regale. Das Protokoll enthält deshalb den vollständigen Kernlauf, den vollständigen Clientlauf ohne Bildausgabe und alle Hilfeziele.

Für die Lieferkette prüft der Kern die Lage der Engpässe bei 7, 14 und 28 Tagen je Jahreszeit, die Lieferzeiten von einem, zwei und drei Tagen, die Zahlung des Händlers bei Lieferung, neun ungültige Spielstände mit Ware unterwegs, den Tag Verspätung bei Schnee und einen Engpass des Baustoffhandels im Sommer mit Ankündigung zwei Tage vorher. Jeder Morgen wird gespeichert und geladen. Der Dauerlauf über 28 Tage zählt zusätzlich Schneemorgen und Engpassmorgen mit Ware unterwegs. Der Dorfeinkauf rechnet mit dem Nachschub nach der Lieferzeit des Lieferanten.

Der Godot-Client prüft ohne Bildausgabe die sieben Lieferanten im Lieferplan, den Sprung vom Lieferanten in seine Abteilung, die Lieferzeit am Artikel, die Bestellung unterwegs, die Ankündigung des Engpasses im Marktpostfach und den Nachschub am Regal. Sichtproben mit OpenGL-Softwaredarstellung zeigten Lieferplan, Artikelzeile, Postfachkarte und Regalfenster. Sie sind nicht Teil des Protokolls. Der Windows-Export, eine echte Maus und die Sichtprüfung des Lieferplans stehen aus.

## Angebotstage und Vorbestellung im Fachmarkt unter Linux

Die [zusätzliche Prüfung](Tests31/Lieferanten-Linux.txt) gehört zum Linux-Spielcode 911b0f6 im [Prüfstand](../Hofgarten/Pruefstand.json), dem dritten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Ein Angebot ändert den Preis an jeder Stelle, die im Fachmarkt rechnet, und eine Vorbestellung bucht Verkauf und Wareneingang des Händlers in einem Schritt. Das Protokoll enthält deshalb den vollständigen Kernlauf, den vollständigen Clientlauf ohne Bildausgabe und alle Hilfeziele, frisch übersetzt auf main nach der Freigabe 1.0.0.0: 247 Erfolgsmeldungen im Kern, 155 im Client und 142 Hilfeziele.

Der Kern prüft den Angebotskalender für zwei Weltstarts bei 7, 14 und 28 Tagen je Jahreszeit über je 40 Runden: kein Angebot in der ersten Woche, drei Tage Dauer, die Stufen 10, 15 und 20 %, nur Abteilungen mit Saison an allen drei Tagen, kein Angebot eines Lieferanten mit Engpass und jeder Lieferant höchstens einmal je Runde. Der Saisonschluss liegt in den letzten zwei Tagen vor Sommer und Winter. Für die Angebotstage des Landhandels prüft der Kern den Vortag im Lieferplan, die Meldung im Marktpostfach, den Preis im Warenkorb, die Ablehnung eines Angebots von gestern an der Kasse ohne Buchung, vier verfälschte Belege, den gültigen Beleg nach Ende des Angebots und die Abholung. Dazu kommen Mengenrabatt und Angebot zusammen an der Kasse, ein Haushalt, der den Angebotspreis aus seiner Kasse zahlt, und ein Tag, an dem Saisonschluss und Angebot derselben Gärtnerei zusammenfallen. Der Dauerlauf über 28 Tage zählt zusätzlich Einkäufe zum Angebotspreis.

Der Godot-Client prüft ohne Bildausgabe den Vortag im Lieferplan, die Meldung im Marktpostfach, den offenen Katalog über Mitternacht mit neuem Schild und neuem Warenkorb, den Kauf zum Angebotspreis, die Suche nach „Angebot“, die Sortierung **Angebote**, die Preiszeile und das Preisschild am Regal und die Zahlung an der Kasse. Sichtproben mit OpenGL-Softwaredarstellung zeigten Katalog, Artikelfeld, Lieferplan, Postfachkarte, Regalfenster und den Saisonschluss der Staudengärtnerei. Dabei fiel ein zu breites Preisschild am Regal auf, der Nachlass steht seitdem neben dem Namen. Die Sichtproben sind nicht Teil des Protokolls. Der Windows-Export, eine echte Maus und die Sichtprüfung auf einer Grafikkarte stehen aus.

Für die Vorbestellung prüft der Kern die Höchstmengen, jede Ablehnung mit ihrem Grund, die Zusage des Lieferanten mit Liefertag und Preis, drei Vorbestellungen mit Mengenrabatt, 19 verfälschte Spielstände, die Ankunft nach einem, zwei und drei Tagen mit Meldung im Marktpostfach, das Bezahlen ohne Berührung von Regal und Händlerkasse, zwei Vorbestellungen auf einem Beleg, die Abholung, die Erinnerung am letzten Tag, den Verfall ohne Buchung, das Streichen, Gläser und Glasregal, Schnee in der Zusage und am Liefermorgen und einen Engpass. Ein Zufallslauf über 40 Tage bestellt, streicht, bezahlt und lässt verfallen. Er speichert und lädt jeden Zwischenstand.

Der Godot-Client prüft ohne Bildausgabe das Vorbestellen im Katalog ab einer Stückzahl über dem Regalbestand, die gesperrte Einkaufsliste über der Regalmenge, die Vorbestellung im Lieferplan über Mitternacht, die Lieferanten des Morgens, die Meldung im Marktpostfach, Bezahlen, Abholung und das kostenlose Streichen. Sichtproben mit OpenGL-Softwaredarstellung zeigten die Zeile am Artikel und die Vorbestellungen im Lieferplan mit den gemeinsamen Schaltflächen. Sie sind nicht Teil des Protokolls. Der Windows-Export, eine echte Maus und die Sichtprüfung auf einer Grafikkarte stehen auch hier aus.

## Hofchronik, Dorfschau und Stammkunden unter Linux

Die [zusätzliche Prüfung](Tests31/Dorfschau-Linux.txt) gehört zum Linux-Spielcode 526f124 im [Prüfstand](../Hofgarten/Pruefstand.json). Die zweite Zeile des Protokolls nennt den Commit. Die Dorfschau ergänzt Auszeichnungen, einen Hofrekord und einen Anteil in jedem Gebot am Hofstand. Das Protokoll enthält deshalb den vollständigen Kernlauf, den vollständigen Clientlauf ohne Bildausgabe und alle Hilfeziele, frisch übersetzt. Das [frühere Protokoll](Tests31/Chronik-Linux.txt) gehört zum Stand 2a56754 vor der Dorfschau und bleibt als Beleg jenes Stands erhalten.

Der Kern prüft den Katalog mit 82 Auszeichnungen in 22 Wertungen gegen Erzeugnisse, Flurkarte, Haushalte und Baupläne. Vom leeren Feld bis zur ersten Ernte und zum ersten Verkauf entsteht jede Auszeichnung einmal mit Tag und Beleg, ohne Gutschrift und ohne Wiederholung nach dem Laden. Stumm geschaltete Meldungen ändern nichts am Eintrag. Ein Rückbau nimmt nichts zurück. Im Schaugarten werden vier Jahresseiten von Tag 74 bis Tag 225 gegen unabhängig gebildete Tagessummen nachgerechnet. Zehn ältere Spielstände ab 0.2.0.6 erhalten ihre Chronik aus Hofbuch und Belegen. Für die Stammkunden prüft der Kern 32 Verkaufstage am Hofstand mit den drei Stufen, dem Treueanteil in Gebot und Haustürpreis, Pause, Rückkehr und Absage. 36 gezielt veränderte Spielstände werden beim Laden abgewiesen.

Für die Dorfschau rechnet der Kern 1.200 Wertungen aus Güte, Frische, Saison und Sorte nach und prüft den Schautag über 101 Tage bei 7, 14 und 28 Tagen je Jahreszeit. Ein neuer Hof sät an Tag 5 Radieschen, erntet am Schautag und gewinnt Silber mit 80 Punkten. Das Stück verlässt das Lager ohne Gutschrift. In der Betriebsrechnung steht es mit seinen Herstellkosten als Eigenverbrauch, die Bilanz bleibt am Schautag und nach der Nacht ohne Differenz. An einem Schautag mit sieben Klassen entstehen drei Gold-, zwei Silber- und eine Bronzemedaille. Eine Charge ohne Herkunft, ein Glas mit unbelegter Zutat und eine gesperrte Charge werden abgewiesen. Der neue Rang wird genau einmal gemeldet. Für das Schausiegel vergleicht der Kern 24 Gebote und Haustürpreise mit und ohne Medaille, verkauft am Hofstand und auf einer Dorfrunde, lässt Bronze ein abgelaufenes Gold ablösen und das Siegel nach einem Hofjahr enden. 23 gezielt veränderte Spielstände werden beim Laden abgewiesen. Jede dieser Proben speichert und lädt.

Der Godot-Client prüft ohne Bildausgabe die Wege in das Fenster aus Hofbuch, Hofrat, Hofsuche, Kontexthilfe und Haushaltsübersicht, die vier Abschnitte der Hofchronik, Suche und Jahresfilter sowie die Bedienflächen ohne Überlagerung. In einem neuen Hof erscheint die erste Ernte als Karte mit Sprung zur Wertung. Der erste Verkauf steht im Kundenbuch. Nach Speichern und Laden bleiben zwei Auszeichnungen und zwei Punkte Ansehen. Im Schaugarten wird Jahr 2 im Spiel abgeschlossen, gebunden und gemeldet. Auf der Seite **Dorfschau** reicht die Probe am Schautag ein Radieschen über die Schaltfläche ein, folgt der Meldungskarte zur Wertung und findet den Eintrag über die Suche der Chronik. An einem vollen Lager mit 14 Chargen reicht sie sieben Stücke ein, blättert durch sieben Schausiegel auf drei Seiten und findet den Siegelanteil in den Kundengeboten am Hofstand. Sichtproben mit OpenGL-Softwaredarstellung dienten dem Abgleich der Textlängen. Sie sind nicht Teil des Protokolls. Eine echte Maus und der Abgleich von Schwellen, Punkten und Aufschlägen an langen Spielständen stehen aus.

## Schwerpunkte des Hofs unter Linux

Die [zusätzliche Prüfung](Tests31/Schwerpunkte-Linux.txt) gehört zum Linux-Spielcode 46590bc im [Prüfstand](../Hofgarten/Pruefstand.json), dem fünfzehnten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Ein Schwerpunkt greift in jedes Gebot am Hofstand, in jeden Haustürpreis und in die Preisgrenze einer Zusage ein. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 266 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 168 und alle Hilfeziele, frisch übersetzt. Die Belege der übrigen Proben von Hofchronik und Dorfschau zeigen seitdem auf dieses Protokoll. Das [frühere Protokoll](Tests31/Ehrungen-Linux.txt) gehört zum Stand 298749f und bleibt als Beleg jenes Stands erhalten.

Der Kern prüft die Plätze je Rang, die Sperre ohne Medaille und ohne freien Platz, die Wahl für den nächsten Morgen und das Zurücknehmen vor dem Beginn. Er vergleicht 24 Gebote und Haustürpreise mit und ohne Schwerpunkt, verkauft echt am Hofstand, beendet den Schwerpunkt nach der ersten Jahreszeit, belegt mit dem Rang Angesehener Betrieb den zweiten Platz und prüft die Preisgrenze einer Zusage und die Einträge der Chronik. 11 veränderte Spielstände werden beim Laden abgewiesen. Jede Probe speichert und lädt.

Der Godot-Client wählt nach der Sommerschau über die Seite, nimmt zurück, wählt erneut und findet den Aufschlag am nächsten Tag in den Kundengeboten neben dem Schausiegel. Er speichert, lädt, beendet den Schwerpunkt und erreicht die Seite über die Hofsuche. Offen sind Windows, eine echte Maus und der Abgleich des Aufschlags an langen Spielständen.

## Einstieg und Hofaufbau unter Linux

Die [zusätzliche Prüfung](Tests31/Hofalltag-Linux.txt) gehört zum Linux-Spielcode cda75e9 im [Prüfstand](../Hofgarten/Pruefstand.json), dem elften Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 260 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 164 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit allen Paketen, die seit der Freigabe in main liegen. Das [Protokoll der Kaufmenge](Tests31/Kaufmenge-Linux.txt) gehört zum Stand cbead7c vor der Zeile **Heute am Hof**, das [Protokoll des Hofaufbaus](Tests31/Hofaufbau-Linux.txt) zum Stand 4394bb9 vor der Begrenzung der Kaufmenge, das [erste Protokoll](Tests31/Einstieg-Linux.txt) zum Stand 2a56754 vor dem Hofaufbau. Alle drei bleiben als Belege ihrer Stände erhalten.

Der Kern lässt 24 neue Höfe in allen vier Dorflagen ausschließlich dem jeweils nächsten Schritt folgen. Jeder erreicht den ersten Erlös spätestens am dritten Tag mit höchstens sieben Handgriffen. Danach erreicht jeder den laufenden Hof spätestens am fünften Tag mit höchstens 25 weiteren Handgriffen: drei Beete, ein abgeholter Einkauf im Fachmarkt und vier verkaufte Stück. Geprüft sind auch laufende Arbeit, der leere Brunnen mit und ohne Wasserlieferung, fehlendes Saatgut, Ablehnungen ohne Änderung am Spielstand, beide Lernwege ohne Eingriff, das Wiederholen nach dem Laden und der Gelesen-Status eigener Rückmeldungen. Für den Hofaufbau kommen hinzu: mehrere Beete nacheinander vormerken, der Einkauf nur durch eigenen Befehl, die Abholung durch die Spielfigur und durch Mira, Speichern und Laden mit bezahlter Ware, ein Beet in der Hand einer Angestellten und ein Hof, der ohne Ausbau zwölf Stück verkauft. Die empfohlene Kaufmenge ist im Kern eigens geprüft: fehlende Portionen für drei Beete mit und ohne Vorrat, eine Kasse, die genau für zwei, für eine oder für keine Portion reicht, ein Regal mit zwei Portionen vor und nach dem Laden, eine ausverkaufte Sorte und ein großes Feld vor dem ersten Verkauf bei knapper und bei voller Kasse. Jede empfohlene Menge nimmt der Fachmarkt ohne Sperre an. Für die Zeile **Heute am Hof** (in Entwicklung auf main) stellt der Kern ab Tag 7 zwölf Lagen des laufenden Hofs her und prüft, was dieselbe Auskunft nennt: den ruhigen Tag mit der nächsten Ernte, Unkraut, Ware ohne Eile mit ihrer Haltbarkeit, Ware, die heute Nacht verdirbt, das volle Lager, das freie Beet mit Saatgeschenk, Saatkauf und Abholung, den Stall mit Futterkauf und Eiern im Nest, die Rate ohne Deckung, Miras Verkaufsweg, Angestellte im Dienst, die Regenstation und den Apfelbaum mit trockenen Wurzeln, reifen Äpfeln samt Frist und fehlendem Lagerplatz. Was vorgemerkt ist oder andere übernehmen, nennt die Auskunft nicht erneut. Sie verändert den Spielstand nicht und lautet nach dem Laden gleich. Bei Regenstation und Apfelbaum geben die folgenden Nächte der Auskunft recht: Die Beete wachsen ohne Kanne, und die Äpfel fallen in der genannten Nacht. In der zwölften Lage folgt ein Hof 70 Tage lang nur der Auskunft, durch alle vier Jahreszeiten: Jeder genannte Schritt lässt sich ausführen, keine Nacht bleibt aus, und die Kasse wächst.

Der Godot-Client prüft ohne Bildausgabe die Begrüßung, das freie Spielen mit der Zeile **Nächster Schritt**, Sperrgründe, Kurzinfos der Saatliste, den Hausinspektor, entfallende Hinweiskarten und die Erfolgskarte. Im geführten Teil klickt die Probe nur, was das Spiel selbst markiert. So erreicht sie mit 15 Klicks den ersten Verkauf und mit 23 weiteren den laufenden Hof, über **Handel**, den Preis der Saat, **Direkt bestellen** und **Abholung starten**. Geld bewegt sich dabei nur beim Bezahlen und beim Verkauf. Geprüft sind auch das Angebot **Beet zeigen** für ein verdecktes Beet, die Karte **Dein Hof läuft** mit dem Weg zur Hofchronik, die Zeile mit den drei Zielen im freien Spiel, das Ausblenden mit **×** und das Laden mit bezahlter Ware. Bei einer Kasse, die genau für zwei Portionen reicht, legt die Zeile zwei Portionen auf die Liste, **Direkt bestellen** bleibt frei, und die Bestellung leert die Kasse auf null. Auf dem laufenden Hof folgt die Probe der Zeile **Heute am Hof** ohne Eingriff, bis jede tägliche Arbeit einmal an der Reihe war, und prüft elf Zeilen mit eigenem Ziel: Aussaat, Nachtruhe, Ernte, Gießen, Jäten, Saatgeschenk, Verkauf, Stall, Futterkauf, Eier im Nest und Rate. Die Schaltfläche der Zeile wählt das Werkzeug oder öffnet Stall, Hofkasse und Fachmarkt mit Entwurf. Sie bewegt kein Geld und löst keine Arbeit aus. Gejätet, Eier gesammelt und der Apfelbaum gegossen und gepflückt wird mit dem eigenen Klick. Geprüft sind auch höchstens vier Auskünfte je Sekunde im Leerlauf, das Weichen der Zeile neben einem gewählten Werkzeug, Speichern und Laden, das Abschalten mit **×** und die Hilfestufe Experte. Die Bedienflächen von Begrüßung, Hausinspektor, Hinweiszeile, Hinweiskarte und beiden Erfolgskarten werden auf Überlagerung geprüft, die Saatliste nicht. Sichtproben mit OpenGL-Softwaredarstellung liefen auf Zwischenständen und sind nicht Teil des Protokolls. Eine echte Maus und vor allem die Probe mit einer Person ohne Vorwissen stehen aus. Die Probe klickt Bildschirmpunkte an, sie belegt nicht, dass ein Mensch die Markierung bemerkt und versteht.

## Musik und Geräuschkulisse unter Linux

Die [zusätzliche Prüfung](Tests31/Klangmessung-Linux.txt) gehört zum Linux-Spielcode f8aa019 im [Prüfstand](../Hofgarten/Pruefstand.json). Sie enthält den vollständigen Kernlauf und den vollständigen Clientlauf ohne Bild- und Tonausgabe, frisch übersetzt nach der Zusammenführung mit dem Windows-Verbund. Das [frühere Protokoll](Tests31/Klang-Linux.txt) gehört zum Klangstand 96dca9a vor der Korrektur am Mischpult und bleibt als Beleg jenes Stands erhalten. Der Kern prüft alle acht Stücke auf Tonart, Taktlängen und Akkordtöne und findet 55 Stichprobennoten im berechneten Klang wieder. Alle 33 Geräusche werden zweimal berechnet und verglichen. Geprüft sind auch Spitzenpegel, die Nähte der zehn Schleifen und die Tonlagen. Das Hörmodell wird im Schaugarten zu festen Zeiten abgefragt: Morgenchor, vier Jahreszeiten, Regen an Dach, Glas und Regentonne, geschlossener Regenzulauf, Windschatten, Sommernacht, Schnee, Abstand zum Wasser, Hahn und Stimmen. Der Spielstand bleibt dabei Byte für Byte gleich.

Der Godot-Client prüft die fünf Regler mit Hörbeispiel, den Musik- und den Tonschalter, die Standardwerte, die gespeicherte und begrenzte Auswahl und den Weg über die Hofsuche. Er hört am Teich, am Gewächshaus, an der Regenstation und an der Blumenrabatte, zählt die Vogelrufe aus fünf Minuten Morgendämmerung gegen einen verschneiten Wintermittag und prüft Donner, Pause, Stummschaltung, Sensenschwünge, Münze und Hinweistöne. Zwei Stücke werden berechnet und abgespielt. Am Mischpult misst er, was ein Ort abgibt: Ein tiefer und ein hoher Ton müssen beide mit dem eingestellten Pegel ankommen. Diese Messung fand einen Fehler, den die Zustandsproben nicht sahen. Die Engine behandelt eine leise platzierte Tonquelle wie eine entfernte und senkte hohe Töne um bis zu 30 dB ab, also fast den ganzen Vogelgesang. Orte und Rufe umgehen diesen Filter jetzt.

Die Proben stellen fest, was gestartet wird, wo und wie laut, und für die Orte auch, was am Mischpult ankommt. Niemand hat Musik und Geräusche bisher angehört. Die Lautstärken sind gegen die vorhandene Abmischung eingemessen. Ob es gut klingt, entscheidet erst die Hörprobe unter Windows mit Lautsprechern und Kopfhörern. Ebenso offen sind eine echte Tonausgabe und die Rechenzeit der Stücke auf dem Zielrechner.

## Goldlicht und Schieferdächer unter Linux

Die [zusätzliche Prüfung](Tests31/Gartenlicht-Linux.txt) gehört ebenfalls zum Linux-Spielcode im [Prüfstand](../Hofgarten/Pruefstand.json). Der Godot-Client prüft ohne Bildausgabe den Goldanteil über 9.600 Zeiten in vier Jahreszeiten und fünf Kalenderlängen sowie im Schaugarten am Morgen, zum Tageshöchststand, am späten Nachmittag, in der Dämmerung und bei Regen. Dachhaut, Materialkatalog und die sechs Grafikprofile laufen im selben Lauf. Die Dachhautprobe belegt den Aufbau der Schieferdeckung, nicht ihr Erscheinungsbild. Eine Darstellungsprobe mit OpenGL-Softwaredarstellung ohne Grafikkarte durchläuft Sonne, Regen, Schnee und sechs Gartenansichten ohne Fehlermeldung der Grafikschnittstelle. Sie belegt keine Bildqualität. Für das Protokoll werden beide Projekte ohne Zwischenstände neu übersetzt, die Warnungen des Übersetzers stehen darin. Der Vergleich mit dem [Bildziel](GRAFIK.md#verbindliches-bildziel) lief am Referenzmotiv in derselben Softwaredarstellung und ist nicht Teil des Protokolls. Die persönliche Sichtprüfung von Goldton, Pfützen und Schieferdächern steht aus.

## Wirkungsketten Trockenheit und Dauerregen unter Linux

Die [zusätzliche Prüfung](Tests31/Wetterketten-Linux.txt) gehört zum Linux-Spielcode 8c0f26e im [Prüfstand](../Hofgarten/Pruefstand.json), dem ersten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Regeln „Trockenperioden“ und „Dauerregen“ stehen in der Voreinstellung auf **Leicht** und wirken auf Brunnen, Beete, Ernte, Preise und Haushalte. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 242 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 151 und alle 142 Hilfeziele, frisch übersetzt auf main mit den gemeinsamen Schaltflächen. Das [frühere Protokoll](Tests31/Wirkungskette-Linux.txt) gehört zum Stand 2a56754 vor dem Dauerregen und bleibt als Beleg jenes Stands erhalten.

Für die Trockenheit erzwingt der Kern zwölf trockene Tage und anschließenden Regen und vergleicht jeden Tag mit einem Hof ohne Regel. Geprüft sind die Reihenfolge der zwölf Glieder, Grundwasser und Brunnenmenge, die zusätzliche Verdunstung bei flacher und tiefer Wurzel, die Wasserlieferung mit gleicher Vorschau und Buchung, Tagesgrenze und Restmenge, Stressnächte, Güte und Stückzahl an der Tomate, Knappheit, Preisaufschlag je Ware, Mehrbedarf, Gebote am Hofstand und an der Haustür, Stimmung und Vertrauen der vier Haushalte sowie das Tagesergebnis. Die Hofpost meldet sich genau an den Tagen 4, 7 und 12, auf dem Vergleichshof nie. Der Regelwechsel am selben Tag verliert und verschenkt nichts. Lesen der Kette, der Hilfe und des Talboten verändert den Spielstand nicht.

Für den Dauerregen erzwingt der Kern fünf Regentage bis **Land unter** und danach trockenes Wetter, wieder neben einem Hof ohne Regel. Fünf Beete liegen auf Ton, Lehm und Sand. Geprüft sind die Reihenfolge der zwölf Glieder, der Nässewert mit seinen drei Stufen, die Hofpost zu jeder neuen Stufe, die Staunässe je Boden und Kultur und die Drainage mit gleicher Vorschau und Buchung für 8,00 € je Beet. Ein veraltetes Angebot und der zweite Klick buchen nichts. Dazu kommen Fäulnisnächte, Güte und Stückzahl bei der Ernte, Knappheit, Preisaufschlag je Ware, Mehrbedarf, Haustürpreis, Stimmung und Vertrauen der vier Haushalte. Die Tomate auf Ton zählt vier Fäulnisnächte, die Möhre auf Lehm drei, auf Sand zwei und auf Ton mit nachträglich gelegter Drainage drei. Bei jeder Ernte bleibt ein Stück. Die Stufe **Aus** nimmt am selben Tag alle Folgen zurück, das Wiedereinschalten stellt sie ohne Verlust her. Zwölf beschädigte Hauptbücher weist die Spielstandprüfung ab.

Zwei weitere Kernproben verbinden beide Ketten. Eine Zusage am Hofstand mit dem Aufschlag aus der Nässe sperrt die Regel Dauerregen und jede Vorgabe für beide Regeln bis zur Übergabe. Die Regel Trockenperioden bleibt dabei frei. Folgen fünf Regentage, eine Dürre und wieder fünf Regentage auf Stufe **Stark** aufeinander, stehen an zwölf Tagen beide Lücken nebeneinander. Die Knappheit im Tal bleibt bei höchstens 45 %, der Aufschlag je Ware bei höchstens 67 %, und der Talbote nennt jeden Tag die gewichtigere Lage.

Die Mehrjahresprüfung führt zwei Startwerte mit allen vier Regelstufen je zwei Spieljahre durch das echte Wetter, beide Regeln auf derselben Stufe. Je Startwert erleben alle Höfe dieselbe Wetterfolge, damit die Stufen vergleichbar sind: 896 Tage mit täglicher Kontrolle von Grenzen, Kasse und Zählung und 212 Speicherproben. An keinem Tag gelten eine Trockenstufe und eine Nässestufe zugleich. Grundwasser und Angebot erholen sich nach der Trockenheit in höchstens 11 Tagen, nach der Nässe in höchstens 8. Auf **Leicht** mindert Fäulnis 19 von 1.111 Ernten und kostet 2 Stück, auf **Stark** 87 von 1.108 Ernten und 7 Stück. Der Prüfhof legt dabei Drainage in gefährdete Beete. Ohne Drainage zählt er auf **Mittel** 348 statt 118 Fäulnisnächte und 102 statt 23 geminderte Ernten. Einzelläufe über 224 Tage belegen, dass jede Regel für sich allein die andere Kette ruhen lässt. Zwei ältere Kernproben sind an die neue Regel angepasst: Eine Pflanzenprobe, die ihre Beete von Hand sättigt, schaltet den Dauerregen aus, und die Stammkundenprobe rechnet das Vertrauen aus der Knappheit in den Haustürpreis ein.

Dieselbe Prüfung vergleicht je Stufe zwei täglich gepflegte Höfe mit zwei nachlässig geführten. Die gepflegten gießen und ernten täglich, kaufen fehlendes Wasser zu und legen Drainage. Die nachlässigen gießen nur jeden zweiten Tag, ernten jeden dritten und verzichten auf Wasserlieferung und Drainage. Gegenüber der Stufe **Aus** endet die Kasse der gepflegten Höfe mit **Leicht** bei −3,6 %, mit **Mittel** bei +2,5 % und mit **Stark** bei +5,6 %. Die nachlässigen verlieren 7,7, 10,4 und 11,7 %. Sie zählen 426 bis 467 statt 122 bis 132 Stressnächte und 253 bis 263 statt 111 bis 118 Fäulnisnächte und büßen 11, 37 und 70 Stück statt 3, 8 und 18 ein. Ohne Regeln bleiben auch die nachlässigen Höfe frei von Stress- und Fäulnisnächten. Je strenger die Stufe, desto mehr kostet die fehlende Pflege.

Der Godot-Client prüft für die Trockenheit ohne Bildausgabe das Fenster in ruhiger Lage, eine Trockenperiode aus dem echten Wetter, die Hofpost, den Zugang über den Talboten, alle zwölf Glieder, die Wasserlieferung über die Schaltflächen mit Kasse und Brunnen, die Regelstufen im Fenster und auf der Spielregel-Seite samt den drei Vorgaben, die Sprünge zu Zeitvergleich, Haushalten und Pflanzenverlauf, den Hilfeweg, Speichern und Laden und den Eintrag der beendeten Trockenperiode. 531 Bedienfelder liegen ohne Überlagerung im Fenster.

Für den Dauerregen gibt die Clientprobe vier Regentage vor, weil das echte Wetter in einer kurzen Probe keinen Dauerregen sichert. Sie prüft den Umschalter zwischen beiden Ketten, die Hofpost zu jeder Stufe, den Talboten, alle zwölf Glieder und die Drainage über die Schaltflächen: Vorschlag, Untergrenze, Prüfschritt, Abbruch ohne Buchung, ein veraltetes Angebot und zwei Buchungen für zusammen 16,00 €. Dazu kommen die Regelstufen im Fenster, die neunte Zeile der Spielregel-Seite, die drei Vorgaben für beide Regeln, die Sprünge zu Talbote, Ernte, Haushalten, Handel, Zeitvergleich und Pflanzenverlauf, der Hilfeweg, Speichern und Laden und der Eintrag der beendeten nassen Phase. Die Tomate auf Ton zählt drei Fäulnisnächte, die Möhre auf Ton mit Drainage zwei, auf Sand eine. 604 Bedienfelder liegen ohne Überlagerung im Fenster. Im vollständigen Clientlauf prüft die Regelprüfung der gemeinsamen Schaltflächen auch beide Kettenfenster samt Prüfschritt der Drainage: je Kette ein Reiter, Auswahlfelder für die Regelstufen und je Fenster nur eine Haupthandlung.

Sichtproben mit OpenGL-Softwaredarstellung zeigten für die Trockenheit das Fenster in ruhiger Lage, in der Trockenperiode und nach dem Regen sowie den Talboten. Für den Dauerregen zeigten sie die Kette im Dauerregen, den Prüfschritt der Drainage, die Lage nach dem Abtrocknen, die Spielregel-Seite mit neun Zeilen und den Pflanzenverlauf. Sie sind nicht Teil des Protokolls und belegen keine Bildqualität. Die ältere Clientprobe „Regen auf dem Hof“ wartet auf den nächsten natürlichen Regen: Der erarbeitete Garten ist durch die höheren Preise der Trockenperiode zwei Tage früher bezahlt. Eine echte Maus, der Lauf unter Windows und die persönliche Probe, ob ein Spieler beide Ketten ohne Erklärung versteht, stehen aus. Wie oft Dauerregen im echten Wetter vorkommt, belegt allein die Mehrjahresprüfung im Kern.

## Wirkungskette Spätfrost unter Linux

Die [zusätzliche Prüfung](Tests31/Spaetfrost-Linux.txt) gehört zum Linux-Spielcode 6f78852 im [Prüfstand](../Hofgarten/Pruefstand.json), dem siebzehnten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Regel „Spätfrost“ steht in der Voreinstellung auf **Leicht** und wirkt auf Beete, Apfelbäume, Ernte, Preise und Haushalte. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 272 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 170 und alle 142 Hilfeziele, frisch übersetzt. Die Belege aller drei Ketten zeigen seitdem auf dieses Protokoll. Das [frühere Protokoll](Tests31/Wetterketten-Linux.txt) gehört zum Stand 8c0f26e vor dem Spätfrost und bleibt als Beleg jenes Stands erhalten.

Die Kernprobe `--frost` misst zuerst das echte Wetter: Vier Startwerte über drei Jahre bringen in zwölf Frühlingen 22 Frostnächte, davon 12 Spätfrost und 3 strengen, die tiefste mit −6 °C, die späteste am fünften Frühlingstag. Danach gibt sie dem Hof vier Kulturen mit den Grenzen 0, 0, −1 und −4 °C. Im ersten Frühling des Hofes zählen Frostnächte nur, Vlies wird nicht angeboten. Im zweiten zählt jedes Beet seine eigenen Frostnächte. Vlies für 3,00 € hält die Tomate 4 Grad wärmer, Vorschau und Buchung stimmen überein. Geprüft sind die Güte eine Klasse tiefer schon nach der ersten Nacht, ein Stück weniger ab der zweiten, die Vorschau gegenüber einem Vergleichshof ohne Regel, das Abnehmen des Vlieses am Ende des Frühlings und das Laden alter Spielstände. Zwei Nächte mit Spätfrost auf einem blühenden Apfelbaum kosten den ersten Fruchtansatz im Sommer einen Apfel. Auf **Mittel** fehlt nach einer Nacht mit Spätfrost bis zu 12 % junge Ware im Tal, die Lücke klingt täglich um 2 Punkte ab, und Tomate, Möhre und Salat verteuern sich im Verhältnis 3 zu 2 zu 1. Die Warnung steht am Morgen vor der Frostnacht in der Hofpost und im Talboten.

Die Mehrjahresprüfung führt dieselben acht Höfe jetzt mit allen drei Wetterregeln auf gleicher Stufe. Auf jeder Stufe erleben sie 6 Frostnächte am Hof, davon 5 Spätfrost. Die gepflegten Höfe legen vor jeder Frostnacht Vlies über gefährdete Beete, auf jeder Stufe 12 Beete für zusammen 36,00 €, und zählen keine Frostnacht am Beet. Ohne Vlies zählen sie auf **Mittel** 12. Frostempfindliche Ware fehlt im Tal auf **Leicht** bis 6 %, auf **Mittel** bis 12 % und auf **Stark** bis 18 %, das Angebot erholt sich in höchstens 7 Tagen. Ein Einzellauf über 112 Tage belegt, dass der Spätfrost allein Trockenstress und Fäulnis ruhen lässt. Gegenüber der Stufe **Aus** endet die Kasse der gepflegten Höfe mit **Leicht** bei −3,8 %, mit **Mittel** bei +2,6 % und mit **Stark** bei +6,1 %. Die nachlässigen, die auch kein Vlies legen, verlieren 8,1, 10,2 und 11,5 % und zählen 13 bis 14 Frostnächte am Beet.

Der Godot-Client prüft mit `--tal-frost` ohne Bildausgabe den ersten Frühling als Schonzeit und im zweiten eine klare Nacht mit −3 °C am Hof. Er öffnet das Hofbuch mit drei Reitern, liest alle zwölf Glieder und prüft Talbote, Hofpost, Pflanzenverlauf und die zehnte Zeile der Spielregel-Seite. Vlies läuft über die Schaltflächen mit Vorschlag, Prüfschritt, Abbruch ohne Buchung, einem veralteten Angebot und einer Buchung für 3,00 €. Danach zählen die Beete mit den Grenzen 0, 0, −1 und −4 °C die Frostnächte 0, 1, 1 und 0, weil das erste unter Vlies liegt und das letzte abgehärtet ist. Dazu kommen die Regelstufen **Aus**, **Mittel** und **Stark**, die drei Vorgaben für alle Ketten und Speichern und Laden. 598 Bedienfelder liegen ohne Überlagerung im Fenster. Eine echte Maus, der Lauf unter Windows und die persönliche Probe, ob ein Spieler die Warnung vor der Frostnacht rechtzeitig bemerkt, stehen aus.

Seit der Hitze sind die Proben der Wirkungsketten Trockenheit, Dauerregen und Spätfrost dem [neueren Protokoll](#wirkungskette-hitze-unter-linux) zugeordnet. Das Protokoll des Spätfrosts bleibt der Beleg für den Stand davor.

## Wirkungskette Hitze unter Linux

Die [zusätzliche Prüfung](Tests31/Hitze-Linux.txt) gehört zum Linux-Spielcode 9a49577 im [Prüfstand](../Hofgarten/Pruefstand.json), dem neunundzwanzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 276 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 173 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main.

Die Kernprobe `--heat` misst das echte Wetter: Vier Startwerte über drei Jahre bringen in zwölf Sommern 36 heiße Tage ab 27 °C am Hof, 3 Hitzewellen, davon 1 starke, die längste Folge mit 6 Tagen und höchstens 30 °C. Jeder Tag wird unabhängig aus dem Tagesklima nachgerechnet: Folge, Stufe, Hauptbuch, Meldung im Tagesbuch und Zahl der Hitzewellen. Das Lesen der Kette verändert den Spielstand nicht, und alle 28 Tage wird geladen und verglichen. Die Kette rechnet keinen eigenen Schaden, deshalb bleiben alle übrigen Proben unverändert.

Der Godot-Client prüft mit `--tal-frost` vier Reiter im Kettenfenster und den Reiter Hitze mit sechs ungekürzten Gliedern. Windows und die persönliche Probe fehlen.

Seit dem Starkregen sind die Proben der Wirkungsketten Trockenheit, Dauerregen, Spätfrost und Hitze dem [neueren Protokoll](#wirkungskette-starkregen-unter-linux) zugeordnet. Das Protokoll der Hitze bleibt der Beleg für den Stand davor.

## Wirkungskette Starkregen unter Linux

Die [zusätzliche Prüfung](Tests31/Starkregen-Linux.txt) gehört zum Linux-Spielcode b392ab8 im [Prüfstand](../Hofgarten/Pruefstand.json), dem vierunddreißigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 280 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 177 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main.

Die Kernprobe `--downpour` misst das echte Wetter: Vier Startwerte über drei Jahre bringen in zwölf Sommern 4 Gewittergüsse nach heißen Tagen, bis 29 °C davor. Jeder Tag wird aus Wetter, Vorhersage und Hitze des Vortags nachgerechnet: Guss, Vorwarnung, Stufe, Hauptbuch und Meldung im Tagesbuch. Jeder Guss war am Vortag angekündigt. Das Lesen der Kette verändert den Spielstand nicht, und alle 28 Tage wird geladen und verglichen. Die Kette rechnet keinen eigenen Schaden, deshalb bleiben alle übrigen Proben unverändert.

Der Godot-Client prüft mit `--tal-frost` fünf Reiter im Kettenfenster und den Reiter Starkregen mit sechs ungekürzten Gliedern. Windows und die persönliche Probe fehlen.

Seit dem Hagel sind die Proben der Wirkungsketten Trockenheit, Dauerregen, Spätfrost, Hitze und Starkregen dem [neueren Protokoll](#hagel-unter-linux) zugeordnet. Das Protokoll des Starkregens bleibt der Beleg für den Stand davor.

## Hagel unter Linux

Die [zusätzliche Prüfung](Tests31/Hagel-Linux.txt) gehört zum Linux-Spielcode 8192792 im [Prüfstand](../Hofgarten/Pruefstand.json), dem achtunddreißigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 281 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 178 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main.

Die Kernprobe `--downpour` misst das echte Wetter: Von 4 Gewittergüssen in zwölf Sommern fielen 2 mit Hagel, jeder am Vortag angekündigt. Ein eigener Hof mit zwei Freilandbeeten Salat erlebt Hagel im ersten Sommer: Das gegossene Beet verliert eine Güteklasse gegenüber derselben Ernte unter der Regel Dauerregen auf Aus, das durstige verliert nichts zusätzlich, weil mit der Trockenheit nur der stärkere Verlust zählt. Die Einbuße je Regelstufe ist als Tabelle geprüft, und der Hagelschaden übersteht das Laden.

Der Godot-Client prüft mit `--tal-frost` den Reiter Starkregen mit acht ungekürzten Gliedern. Weil Hagel die Ernte offener Beete mindert, läuft der vollständige Kern- und Clientlauf mit diesem Schaden. Windows und die persönliche Probe fehlen.

Seit der Staunässe in Senken sind die Proben der Wirkungsketten Trockenheit, Dauerregen, Spätfrost, Hitze, Starkregen und Hagel dem [neueren Protokoll](#staunässe-in-senken-unter-linux) zugeordnet. Das Protokoll des Hagels bleibt der Beleg für den Stand davor.

## Staunässe in Senken unter Linux

Die [zusätzliche Prüfung](Tests31/Senken-Linux.txt) gehört zum Linux-Spielcode c267813 im [Prüfstand](../Hofgarten/Pruefstand.json), dem dreiundvierzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 283 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 181 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main.

Die Kernprobe `--downpour` hebt auf einem eigenen Hof eine Mulde von 30 cm aus, hackt darin ein Beet und sät Radieschen. Verglichen mit demselben Beet ohne Gelände staut es eine Nässestufe früher: Auf Sand steht es schon bei Dauerregen im Wasser statt erst bei Land unter, und die Nacht zählt eine Fäulnisnacht. Die Feuchtekarte nennt dort eine Senke, nach dem Laden gilt dasselbe, und mit Drainage staut das Beet nicht mehr. Ohne Erdarbeiten ist das Tal eben, deshalb ändern sich alle übrigen Proben nicht.

Der Godot-Client prüft mit `--tal-frost`, `--tal-regen` und `--tal-zucht` die Ketten Starkregen und Dauerregen ungekürzt mit dem neuen Hinweis auf Senken. Windows und die persönliche Probe fehlen.

Seit der Gewitterwarnung sind die Proben der Wirkungsketten Trockenheit, Dauerregen, Spätfrost, Hitze, Starkregen und Hagel dem [neueren Protokoll](#gewitterwarnung-in-der-hofpost-unter-linux) zugeordnet. Das Protokoll der Senken bleibt der Beleg für den Stand davor.

## Gewitterwarnung in der Hofpost unter Linux

Die [zusätzliche Prüfung](Tests31/Gewitterwarnung-Linux.txt) gehört zum Linux-Spielcode 46fb64a im [Prüfstand](../Hofgarten/Pruefstand.json), dem siebenundvierzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 285 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 183 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main.

Die Kernprobe `--downpour` liest an jedem Morgen von zwölf Sommern die Hofpost: Vor jedem der vier Gewittergüsse steht am Vortag genau eine Meldung, vor Hagel als Warnung, sonst als Hinweis zum Wasser, und nach dem Laden bleibt sie gleich. An drei Tagen ohne andere Wetterlage steht der Guss vorn im Talboten, und Talbote, Einstieg und Hofübersicht führen zur Kette Starkregen.

Der Godot-Client prüft im vollständigen Lauf Hofbuch, Talbote und Ketten mit der geänderten Führung. Windows und die persönliche Probe fehlen.

Seit dem Hagelnetz sind die Proben der Wirkungsketten Hitze, Starkregen und Hagel und die Clientprobe Spätfrost dem [neueren Protokoll](#hagelnetz-und-hitzewelle-in-der-hofpost-unter-linux) zugeordnet. Das Protokoll der Gewitterwarnung bleibt der Beleg für den Stand davor.

## Hagelnetz und Hitzewelle in der Hofpost unter Linux

Die [zusätzliche Prüfung](Tests31/Hagelnetz-Linux.txt) gehört zum Linux-Spielcode d083ec4 im [Prüfstand](../Hofgarten/Pruefstand.json), dem einundfünfzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 285 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 183 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main.

Die Kernprobe `--downpour` spannt am Tag der Hagelwarnung ein Hagelnetz über eines von zwei Salatbeeten. Angebot, einmalige Buchung, Hofpost und Kette zählen danach nur das offene Beet, das Netz bleibt nach dem Laden, und der Hagel trifft nur das offene Beet. Die Kernprobe `--heat` liest an jedem Morgen von zwölf Sommern die Hofpost: Am ersten Tag jeder Stufe einer Hitzewelle steht genau eine Warnung, sonst keine.

Der Godot-Client prüft in der Spätfrostprobe auf dem Reiter Starkregen beim Glied Hagelschlag Prüfen, Abbrechen und Bestätigen der Hagelnetze, die Buchung im Hofbuch und das Netz nach dem Laden. Windows und die persönliche Probe fehlen.

Seit der Hitzewelle im Talboten ist die Probe der Wirkungskette Hitze dem [neueren Protokoll](#hitzewelle-im-talboten-unter-linux) zugeordnet. Das Protokoll des Hagelnetzes bleibt der Beleg für den Stand davor.

## Hitzewelle im Talboten unter Linux

Die [zusätzliche Prüfung](Tests31/Hitzewelle-Linux.txt) gehört zum Linux-Spielcode ede8d8a im [Prüfstand](../Hofgarten/Pruefstand.json), dem zweiundfünfzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 285 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 183 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main.

Die Kernprobe `--heat` liest an jedem Morgen von zwölf Sommern Hofpost, Talbote und Führung. Ohne Schlagzeile einer anderen Kette steht die Hitzewelle vorn, sonst nie. Weil jede gemessene Hitzewelle mit einer Trockenperiode zusammenfällt, prüft die Probe die Führung zusätzlich an einer Kopie des Spielstands ohne Trockenheit, Dauerregen und Spätfrost: Talbote, Einstieg und führende Kette nennen dann die Hitzewelle.

Der Godot-Client prüft im vollständigen Lauf Hofbuch, Talbote und Ketten mit der geänderten Führung. Windows und die persönliche Probe fehlen.

## Betriebsregeln unter Linux

Die [zusätzliche Prüfung](Tests31/Betriebsregeln-Linux.txt) gehört zum Linux-Spielcode bb1aaf3 im [Prüfstand](../Hofgarten/Pruefstand.json), dem dreiunddreißigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. `OK BETRIEBSREGELN` prüft im Kern ungültige und doppelte Regeln, die Erwartung aus denselben Werten wie im Spiel, das Tageslimit, die Meldung zur vollen Stunde, Ruhen und Entfernen, Speichern und Laden und die Ablehnung beschädigter Regeln. `OK BETRIEBSREGELN IM HOFBUCH` legt Regeln über **Hofbuch → Übersicht → Regeln** an, prüft die gesperrte doppelte Regel, die Meldung in Hofpost und Verlauf, Ruhen, Entfernen, den Stand nach dem Laden und die Regeln für Bedienelemente. Weil `Advance` die Regeln zu jeder vollen Stunde prüft, enthält das Protokoll den vollständigen Kernlauf mit 279 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 177 und alle 142 Hilfeziele. Offen bleiben Vorschlag mit Bestätigung, teilautomatische und automatische Ausführung, weitere Auslöser und Windows.

## Brunnen, Lager und Kasse in den Betriebsregeln unter Linux

Die [zusätzliche Prüfung](Tests31/Regelausloeser-Linux.txt) gehört zum Linux-Spielcode 00b50db im [Prüfstand](../Hofgarten/Pruefstand.json), dem sechsunddreißigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Zu Feuchte, Saatvorrat und Ernte kommen drei Auslöser: Brunnen unter 5 bis 70 l, Lager ab 50 bis 100 % belegt und Kasse unter 5 bis 1000 €. `OK BETRIEBSREGELN` lehnt im Kern Grenzen außerhalb dieser Spannen ab, legt die drei Regeln an, erwartet die Meldung aus denselben Werten wie im Spiel, mit festem Brunnenstand von 12 l, und prüft die Titel. `OK BETRIEBSREGELN IM HOFBUCH` legt über die zweite Reihe unter **Hofbuch → Übersicht → Regeln** eine Kassenregel an, verstellt ihre Grenze und entfernt sie wieder. Das Protokoll enthält den vollständigen Kernlauf mit 281 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 178 samt den Regeln für Bedienelemente und alle 142 Hilfeziele. Offen bleiben Vorschlag mit Bestätigung, teilautomatische und automatische Ausführung, Zeitfenster für die Ernte und Windows.

## Längere Spieltage unter Linux

Die [zusätzliche Prüfung](Tests31/Tageslaenge-Linux.txt) gehört zum Linux-Spielcode a5ef720 im [Prüfstand](../Hofgarten/Pruefstand.json), dem sechsundfünfzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Eine Sekunde bei Tempo 1× ist jetzt eine Spielminute statt zwei, ein wacher Tag von 07:00 Uhr bis Mitternacht dauert 17 statt 8,5 Minuten. Laufen und Arbeiten brauchen dieselbe echte Zeit wie vorher und damit halb so viele Spielminuten. Beim Ausruhen läuft die Uhr wie bisher mit 300 Spielminuten je Sekunde im Haus und 8 auf dem Heimweg. `OK TAGESLÄNGE` misst im Kern den wachen Tag und spielt dieselbe Lage Bild für Bild bei 1×, 2× und 4× bis zum ersten Verkauf: Hacken, Säen, Gießen, Ausruhen bis zum Morgen mit Speichern und Laden in der ersten Nacht, Ernten und Verkaufen. Alle drei Tempi erreichen ihn am dritten Tag um 07:31 Uhr nach 2912 Spielminuten und 49 s Arbeit und Weg mit derselben Kasse von 43,26 €, in 0:59, 0:35 und 0:23 Minuten echter Zeit. Dieselbe Probe auf dem Stand vor der Änderung (7a3908c, nicht im Protokoll) kam mit zwei Spielminuten je Sekunde um 08:03 Uhr nach 2943 Spielminuten an, in 1:00, 0:35 und 0:23 Minuten. Bis zum ersten Verkauf zählen vor allem die Nächte, deshalb bleibt die echte Zeit fast gleich. `OK Ausruhen` prüft im Client Weckzeit, Schlaf und den Übergang von 23:59 auf 00:00 mit der neuen Uhr. Proben mit festen Sekunden rechnen jetzt in Spielminuten. Das Protokoll enthält den vollständigen Kernlauf mit 286 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 183 und alle Hilfeziele. Löhne je Schicht, Tagesziele und Erträge je Tag sind für die doppelte Arbeit je Spieltag nicht neu abgestimmt. Eine Wahl der Tageslänge im Spiel, der Lauf unter Windows und die persönliche Abnahme fehlen.

## Gefährdete Vertragslieferung in der Betriebsübersicht unter Linux

Die [zusätzliche Prüfung](Tests31/Vertragslieferung-Linux.txt) gehört zum Linux-Spielcode 78a1b39 im [Prüfstand](../Hofgarten/Pruefstand.json), dem sechzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Zeile Lieferungen der Betriebsübersicht nennt neben den Bestellungen unterwegs die nächste Lieferung aus dem Liefervertrag. Fehlt höchstens drei Tage vorher Ware in der Vertragsgüte, ist die Zeile zu beachten, wenn Beete die fehlenden Stück bis zum Liefertag reif tragen, sonst wichtig mit der Vertragsstrafe, und „Zeigen“ öffnet den Liefervertrag im Dorfhandel. Sonst führt „Zeigen“ in dieser Zeile zum Lieferplan im Fachmarkt, wo Bestellungen unterwegs und Lieferzeiten stehen, statt zum Fenster Frische & Wege mit den eigenen Touren. Die Zeile Lager nennt außerdem, wie viele Stück heute Nacht verderben, aus derselben Rechnung wie die Kassenprognose mit Haltbarkeit und laufender Kühlung, und ist dann mindestens zu beachten. `OK BETRIEBSÜBERSICHT` lässt drei Radieschen ohne Kühlung bis zu ihrem letzten Tag altern, findet den Verderb erst dann angekündigt und genau so viel im Tagesabschluss gebucht. Sie schließt einen Tomatenvertrag ohne Ware im Haus (wichtig, mit Strafe), sät ein Tomatenbeet und lässt es reif werden (zu beachten, mit den reifenden Stück) und legt dann genug Ware ins Haus (ruhig). Jeder Blick ändert den Hof nicht und ergibt nach dem Laden dieselben Zeilen. Setzt man die Stufe der Vertragslieferung fest auf wichtig oder lässt den Verderb ohne Stufe, schlägt die Probe fehl. `OK BETRIEBSÜBERSICHT IM HOFBUCH` kommt bei Lieferungen im Lieferplan des Fachmarkts an, schließt den Vertrag im Client, findet die Zeile wichtig und kommt mit „Zeigen“ beim Liefervertrag an. Das Protokoll enthält den vollständigen Kernlauf mit 288 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 184 und alle Hilfeziele. Ein Ernteplan über mehrere Tage, weitere Wirtschaftsrisiken und das Hervorheben der einzelnen Bestellung im Lieferplan fehlen noch.

## Volles Lager in den Betriebsregeln unter Linux

Die [zusätzliche Prüfung](Tests31/Lagerregel-Linux.txt) gehört zum Linux-Spielcode e8ac00c im [Prüfstand](../Hofgarten/Pruefstand.json), dem vierten Lauf nach der Freigabe 1.2.0.0. Die zweite Zeile des Protokolls nennt den Commit. Ist das Lager mindestens so voll wie die Grenze, schlägt eine Lagerregel mit „Vorschlagen“ vor, die Ware mit dem meisten freien Vorrat am Haus in der eigenen Küche einzukochen, über denselben Befehl wie die Einkochküche, oder, wenn keine Küche dafür frei ist, auf dem Markt so viel zu verkaufen, wie ein Gang trägt, zum Preis wie von Hand. „Selbst“ ist für diese Regel gesperrt. Ware für einen laufenden Liefervertrag und am Herd gebundene Ware bleibt liegen. `OK BETRIEBSREGELN` füllt das Lager im Kern zu 92 % mit Gurken, vergleicht den Verkaufsvorschlag in Preis, Menge und Text mit dem Verkauf von Hand, lädt ihn, lehnt veränderte Vorschläge und „Selbst“ beim Laden ab, bestätigt ihn erst nach der laufenden Arbeit, prüft Erlös und Lager, lässt einen Vorschlag durch einen Verkauf von Hand überholen, kocht mit eigener Küche ein Glas ein und lässt Vertragsware liegen. `OK BETRIEBSREGELN IM HOFBUCH` legt die Regel unter **Hofbuch → Übersicht → Regeln** an, prüft das gesperrte „Selbst“, führt den Verkauf aus und prüft Erlös und Lager und merkt mit eigener Küche das Einkochen vor. Ohne den Ausschluss der Vertragsware schlägt die Kernprobe fehl. Das Protokoll enthält die Prüfung des Abhängigkeitsregisters, den vollständigen Kernlauf mit 291 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 184 und alle Hilfeziele, zusammen 477 Erfolgsmeldungen. Mehrere Waren in einem Vorschlag und der Verkauf am eigenen Hofstand fehlen noch.

## Überholte Vorschläge in den Betriebsregeln unter Linux

Die [zusätzliche Prüfung](Tests31/Regelabbruch-Linux.txt) gehört zum Linux-Spielcode d6c3512 im [Prüfstand](../Hofgarten/Pruefstand.json), dem siebten Lauf nach der Freigabe 1.1.0.0. Die zweite Zeile des Protokolls nennt den Commit. Trifft der Auslöser eines offenen Vorschlags nicht mehr zu, weil das Beet inzwischen feucht genug, erntereif oder leer ist, schon abgeerntet wurde oder Brunnen oder Saatvorrat wieder über der Grenze liegen, führt „Ausführen“ nichts aus und nennt den Grund. Zur nächsten vollen Stunde entfällt der Vorschlag mit Eintrag im Verlauf. Ein Vorschlag, dessen Auslöser weiter zutrifft, bleibt offen. `OK BETRIEBSREGELN` lässt einen Gießvorschlag durch Gießen von Hand überholen, prüft die Ablehnung ohne Auftrag, Buchung und Eintrag, auch nach dem Laden, das Entfallen zur vollen Stunde und denselben Weg für einen Saatvorschlag nach einem Kauf von Hand. `OK BETRIEBSREGELN IM HOFBUCH` kauft Saat von Hand, tippt „Ausführen“ und prüft, dass nichts auf die Einkaufsliste kommt und der Vorschlag zur vollen Stunde entfällt. Ohne die Prüfung beim Ausführen schlägt die Kernprobe fehl. Das Protokoll enthält den vollständigen Kernlauf mit 290 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 184 und alle Hilfeziele. Ein schon erteilter Auftrag läuft weiter, Zuständigkeit, Mengenlimit und Priorität fehlen noch.

## Saat auf der Einkaufsliste in den Betriebsregeln unter Linux

Die [zusätzliche Prüfung](Tests31/Saatliste-Linux.txt) gehört zum Linux-Spielcode 532dfc2 im [Prüfstand](../Hofgarten/Pruefstand.json), dem ersten Lauf nach der Freigabe 1.1.0.0. Die zweite Zeile des Protokolls nennt den Commit. Der Auslöser Saatvorrat kann jetzt handeln: Mit Vorschlagen legt er unter Vorschläge die Saat der Kultur auf den meisten Beeten für die Einkaufsliste des Fachmarkts ab, so viele Samen, wie bis zur Grenze fehlen, höchstens ein Regal. Mit Selbst schreibt er sie gleich auf die Liste. Ausgeführt wird mit demselben Speichern der Liste wie im Fachmarkt, gekauft wird nichts, Kasse und Saatvorrat bleiben gleich. Steht die Saat schon in dieser Menge auf der Liste, meldet die Regel nur. `OK BETRIEBSREGELN` prüft ohne Beet nur die Meldung, mit zwei Beeten Radieschen und einem Beet Möhren den Vorschlag für Radieschen, den Vorschlag nach dem Laden, die Bestätigung ohne Kauf, die abgelehnte zweite Bestätigung, die bloße Meldung mit voller Liste und die Arbeitsweise Selbst ohne Kosten, auch nach dem Laden. `OK BETRIEBSREGELN IM HOFBUCH` legt die Saatregel mit Vorschlag im Fenster an und schreibt die Saat mit „Ausführen“ auf die Einkaufsliste, das Lager meldet weiter nur. Das Protokoll enthält den vollständigen Kernlauf mit 288 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 184 und alle Hilfeziele. Zuständigkeit, Mengenlimit, Priorität, Abbruch und Handlungen für Lager, Kasse und Vertragsware fehlen noch.

## Vertragsware und voller Tag in den Betriebsregeln unter Linux

Die [zusätzliche Prüfung](Tests31/Vertragsregel-Linux.txt) gehört zum Linux-Spielcode 9120b79 im [Prüfstand](../Hofgarten/Pruefstand.json), dem fünfundfünfzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Der Auslöser Vertrag meldet sich, wenn die nächste Lieferung aus dem Liefervertrag in höchstens so vielen Tagen fällig ist, wie die Grenze sagt, und der freie Vorrat in der Vertragsgüte nicht reicht. Er rechnet wie die Abholung am Abend, meldet nur und bucht nichts. Der Verlauf fasst einen vollen Tag aus zwölf Regeln mit je drei Meldungen und ebenso vielen Bestätigungen oder Verwerfungen. Gekürzt werden nur frühere Tage, sodass Tageslimit und Kostenlimit immer alle heutigen Einträge zählen. `OK BETRIEBSREGELN` lehnt ungültige Vertragsregeln ab, bleibt ohne Vertrag und drei Tage vor der Lieferung still, meldet zwei Tage vorher die fehlende Ware ohne Buchung und schweigt mit genug Ware. Ein voller Tag im Verlauf verliert beim Kürzen keinen heutigen Eintrag, auch nach dem Laden. Mit dem alten Umfang von 60 Einträgen schlägt diese Probe fehl. `OK BETRIEBSREGELN IM HOFBUCH` legt die Vertragsregel im Fenster an, Vorschlagen und Selbst sind dort gesperrt, und zur nächsten vollen Stunde steht die Meldung im Verlauf. Das Protokoll enthält den vollständigen Kernlauf mit 285 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 183 und alle Hilfeziele. Zuständigkeit, Mengenlimit, Priorität, Abbruch und Handlungen für Saatvorrat, Lager, Kasse und Vertragsware fehlen noch.

## Ausfall und Vertretung in den Betriebsregeln unter Linux

Die [zusätzliche Prüfung](Tests31/Regelvertretung-Linux.txt) gehört zum Linux-Spielcode 4e32f68 im [Prüfstand](../Hofgarten/Pruefstand.json), dem achtundvierzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Betriebsregel **Ausfall** meldet sich, wenn jemand mit Vertrag heute oder morgen in einer Schicht fehlt, die innerhalb der Grenze beginnt, und noch niemand einspringt. Mit Vorschlagen oder Selbst bucht sie die Aushilfe, die auch das Fenster Personal vorschlägt, über denselben Befehl. `OK BETRIEBSREGELN` lehnt im Kern ungültige Grenzen und Kostenlimits ab, prüft die Meldung mit dem Vorschlag des Fensters Personal, einen einzigen Vorschlag bei zwei Regeln, Speichern und Laden, das Bestätigen nur mit der Person, die Buchung ohne sofortige Zahlung, dass danach keine Regel mehr meldet, den Vorschlag mit Grund unter dem Kostenlimit, die eigene Buchung darüber ohne Doppelbuchung und die Ablehnung eines Vertretungsvorschlags ohne Person. `OK BETRIEBSREGELN IM HOFBUCH` legt die Regel über den Auslöser Ausfall an, wartet die volle Stunde ab, findet die Vertretung unter Vorschläge, bucht sie mit Ausführen und prüft die Regeln für Bedienelemente. Das Protokoll enthält den vollständigen Kernlauf mit 285 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 183 und alle 142 Hilfeziele.

## Vorschlag und Kostenlimit in den Betriebsregeln unter Linux

Die [zusätzliche Prüfung](Tests31/Regelhandlung-Linux.txt) gehört zum Linux-Spielcode 4ea5e45 im [Prüfstand](../Hofgarten/Pruefstand.json), dem vierzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Regeln für Feuchte, Ernte und Brunnen arbeiten wahlweise mit einer Handlung: Vorschlagen legt Gießen, Ernten oder die Wasserlieferung unter **Vorschläge** ab, Selbst führt sie aus, solange die Kosten des Tages das Kostenlimit der Regel nicht übersteigen. `OK BETRIEBSREGELN` lehnt im Kern ungültige Arbeitsweisen ab, prüft, dass zwei Regeln für dasselbe Beet nur einen Vorschlag ergeben, bestätigt ihn über den Gießbefehl, lässt in einer Trockenzeit über dem Kostenlimit nur einen Vorschlag zu, verwirft ihn, liefert mit höherem Limit selbst, prüft, dass eine zweite Regel nicht doppelt liefert und sich nichts wiederholt, und weist ein ungültiges Kostenlimit beim Laden zurück. `OK BETRIEBSREGELN IM HOFBUCH` legt über das Fenster eine Vorschlagsregel für den Brunnen an, führt den Vorschlag zur vollen Stunde aus, wechselt die Arbeitsweise in der Liste, legt eine Regel mit Kostenlimit an und prüft die Regeln für Bedienelemente in allen drei Reitern. Das Protokoll enthält den vollständigen Kernlauf mit 282 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 179 und alle 142 Hilfeziele. Offen bleiben Zuständigkeit für Angestellte, Mengenlimit, Priorität, Abbruch und Windows.

## Ursachen für Güte und Ertrag unter Linux

Die [zusätzliche Prüfung](Tests31/Ursachen-Linux.txt) gehört zum Linux-Spielcode e7095fe im [Prüfstand](../Hofgarten/Pruefstand.json), dem vierundvierzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Unter **Hofbuch → Übersicht → Ursachen** zeigt das Spiel für jedes bepflanzte Beet, was Güte und erwartete Ernte bestimmt. `OK URSACHEN` prüft im Kern auf drei Höfen über acht Tage, gegossen und ungegossen, für jedes Beet, dass die gezeigten Einflüsse zusammen genau die Güte und die erwartete Ernte ergeben, die der Kern rechnet, dass jede Ursache genau eine Wirkung und eine Empfehlung hat, dass Trockenstress nach sechs Durstnächten als Ursache erscheint, dass die Beete nach Verlust geordnet sind und dass die Zeile Erwartete Ernten der Betriebsübersicht an jedem Tag dieselben Stück nennt. `OK URSACHEN IM HOFBUCH` öffnet die Seite über die Übersicht, prüft die leere Seite, zwei bepflanzte Beete mit denselben Werten wie im Kern, die Wahl eines Beets, den Sprung in seinen Pflanzenverlauf, den Rückweg, die Zeile Erwartete Ernten der Übersicht, die zu den Ursachen führt, und die Regeln für Bedienelemente. Das Protokoll enthält den vollständigen Kernlauf mit 284 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 182 und alle 142 Hilfeziele. Offen bleiben Wasser, pH, Licht, Temperatur und Wind als Einzelwerte, Ursachen für Gewinn und Aufträge und Windows.

## Ware und Angestellte in der Logikprüfung unter Linux

Die [zusätzliche Prüfung](Tests31/Warenort-Personal-Linux.txt) gehört zum Linux-Spielcode 5a63138 im [Prüfstand](../Hofgarten/Pruefstand.json), dem sechsten Lauf nach der Freigabe 1.1.0.0. Die zweite Zeile des Protokolls nennt den Commit. `OK LOGIKPRÜFUNG` prüft jetzt nach jedem Schritt aller fünf Zufallshöfe zwei weitere Integritätsregeln, ohne dafür den Spielstand zu speichern. Zur Ware: Jede Charge trägt eine eigene Kennung, die Chargen einer Ware und Güte ergeben genau den Bestand des Hofs, und keine Charge ist für Dorfrunde und Einzelverkäufe der eigenen Figur und Miras zusammen öfter verplant, als sie Stück hat. Zu den Angestellten: Wer gegangen ist, hat weder Dienst noch Aufträge, wer heute krank ist, lernt oder Urlaub hat, ist nicht im Dienst, und höchstens eine Person führt die Tagesplanung. Bisher prüfte das Speichern bei jedem 25. Schritt einen Teil davon, Dienst trotz Krankheit, Fortbildung oder Urlaub niemand. Gegenproben zeigen, dass ein stimmiger Hof still bleibt und dass eine Ware ohne Charge, eine doppelte Chargenkennung, eine doppelt verplante Charge, Dienst trotz Krankheit, Dienst im Urlaub, Dienst nach dem Weggang und zwei Personen in der Tagesplanung je ihren Befund auslösen. Das Protokoll enthält den vollständigen Kernlauf mit 290 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 184 und alle Hilfeziele. Offen sind Reservierungen anderer Ressourcen, die Zuständigkeit im Dienst und das Szenario Preismanipulation.

## Aufschlüsselung für Hofstand, Aufträge und Lieferverträge unter Linux

Die [zusätzliche Prüfung](Tests31/Aufschluesselung-Linux.txt) gehört zum Linux-Spielcode 15df7b0 im [Prüfstand](../Hofgarten/Pruefstand.json), dem achten Lauf nach der Freigabe 1.1.0.0. Die zweite Zeile des Protokolls nennt den Commit. Anfragen, Aufträge, angebotene Lieferverträge die Gebote der Haushalte am Hofstand und Halte der Dorfrunde mit mehreren Stücken haben jetzt eine Preisaufschlüsselung in derselben Form wie Markt und Haustür: erst die Faktoren des Tagespreises, dann die des Wegs, bei Aufträgen Güte, Aufschlag des Abnehmers, Beziehung und Menge, am Hofstand Menge, Frische, Vorliebe, Bedarf und Weg, Nachfrage, Vertrauen, Kundenbuch, Schausiegel, Schwerpunkt, Etat und Höchstpreis, in der Dorfrunde die übrigen Stücke und der fallende Grenzpreis. Jede Zeile ist der Unterschied zweier auf den Cent gerundeter Zwischenpreise. `OK Preiswege` prüft für 57 Waren in drei Güten bei vier Abnehmern (1140 Aufschlüsselungen für Aufträge, 51 für Lieferverträge, 4 Gebote am Hofstand und 171 Halte der Dorfrunde), dass die Zeilen genau den gezahlten Betrag ergeben, auch für die Vertragsmenge und mit Beziehung, am Hofstand genau das Gebot jedes Haushalts, auch wenn sein Etat begrenzt, in der Dorfrunde genau den Betrag jedes Halts, und dass nichts gebucht wird. Kein Preis ändert sich, laufende Verträge behalten ihren Preis vom Tag der Unterschrift. Das Protokoll enthält den vollständigen Kernlauf mit 290 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 184 und alle Hilfeziele. Offen sind das Feilschen der Nachbarn in derselben Form und eine gemeinsame Rundung.

## Integritätsregeln und Preiswege unter Linux

Die [zusätzliche Prüfung](Tests31/Integritaet-Preiswege-Linux.txt) gehört zum Linux-Spielcode dac816f im [Prüfstand](../Hofgarten/Pruefstand.json), dem neunundfünfzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. `OK LOGIKPRÜFUNG` spielt jetzt fünf Zufallshöfe. Der fünfte schließt über die gewöhnlichen Befehle Lieferverträge ab, auch mit veralteten Bedingungen, legt Betriebsregeln mit Vorschlag und selbstständiger Handlung an, bestätigt oder verwirft Vorschläge, ändert Modus und Kostenlimit und schließt die Ernteversicherung ab oder beendet sie. Nach jedem Schritt prüft die Logikprüfung mit eigener Zählung, unabhängig vom Verlauf des Spiels: Vertragsbedingungen bleiben wie vereinbart, jeder Liefertermin wird genau einmal abgerechnet, keine Regel meldet sich an einem Tag öfter oder bezahlt mehr als erlaubt, und jede Entschädigung beruht auf einem belegten Schaden.

`OK Preiswege` vergleicht dieselbe Ware auf allen Verkaufswegen: 55 Waren in drei Güten bei vier Abnehmern. Markt und Haustür gehen vom selben Stückpreis der Güte aus und runden je Stück. Ihre Aufschlüsselungen ergeben den gezahlten Betrag auf den Cent, und der Vergleich bucht nichts. Aufträge und Lieferverträge rechnen die Güte dagegen erst nach dem Runden auf, in 106 von 660 Fällen mit höchstens 0,01 € Unterschied, und runden die Vertragsmenge einmal statt je Stück, in 133 von 220 Fällen mit höchstens 0,04 € Unterschied. Die Probe zählt diese Abweichungen nur. Die gemeinsame Preisrechnung soll sie auf null bringen, ohne laufende Verträge zu ändern. Einzeln läuft die Probe mit `Tal.Tests --preiswege`.

Das Protokoll enthält den vollständigen Kernlauf mit 288 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG` und `OK Preiswege`, den vollständigen Clientlauf ohne Bildausgabe mit 184 und alle Hilfeziele. Offen sind die übrigen Integritätsregeln von BP-115.03 und die gemeinsame Preisrechnung von BP-066.07.

## Erste Reife nach Nächten in der Betriebsübersicht unter Linux

Die [zusätzliche Prüfung](Tests31/Erntereife-Linux.txt) gehört zum Linux-Spielcode 51ed6ca im [Prüfstand](../Hofgarten/Pruefstand.json), dem dreiundfünfzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Reift noch kein Beet, nennt die Zeile Erwartete Ernten die Nächte bis zur ersten Reife und die Kultur, die zuerst reif wird, und „Zum Beet“ führt zu ihrem Beet. Verliert ein Beet Güte oder Ertrag, führt „Zum Beet“ weiter zu diesem Beet. Ein Beet wächst nur in Nächten mit genug Wasser, deshalb steht dort „frühestens“. `OK BETRIEBSÜBERSICHT` sät im Kern ein Radieschenbeet, wässert es und zählt die Nächte Nacht für Nacht herunter, bis die Zeile das Beet als erntereif meldet. Eine trockene Nacht dazwischen hält Wachstum und Zahl an. `OK URSACHEN IM HOFBUCH` prüft im Client Wert und Kultur der Zeile an zwei Beeten. Das Protokoll enthält den vollständigen Kernlauf mit 285 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 183 und alle Hilfeziele. Ein Ernteplan über mehrere Tage, Wirtschaftsrisiken und der Sprung zur einzelnen Lieferung fehlen noch.

## Kühlstrom bei Hitze unter Linux

Die [zusätzliche Prüfung](Tests31/Kuehlstrom-Linux.txt) gehört zum Linux-Spielcode de3134d im [Prüfstand](../Hofgarten/Pruefstand.json), dem vierundfünfzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 285 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 183 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main.

Die Kernprobe `--heat` prüft an jedem Tag von zwölf Sommern den Zuschlag von 5 % je Grad über 25 °C an heißen Tagen und das siebte Glied der Kette Hitze. Am ersten heißen Tag baut sie an einer Kopie des Spielstands einen Schuppen mit Kühlzelle und vier Eiern: Die Vorschau trägt den Zuschlag, an einem Regentag fehlt er, und die Abrechnung um Mitternacht bucht genau die Vorschau. Der Godot-Client prüft die Kette Hitze mit sieben Gliedern und den Weg vom Glied „Mehr Kühlstrom“ in den Kühlraum. Die Proben der Wirkungsketten sind damit diesem Protokoll zugeordnet, das Protokoll der Hitzewelle im Talboten bleibt der Beleg für den Stand davor. Windows und die persönliche Probe fehlen.

## Aufträge, Auslastung und Sprung zum Beet in der Betriebsübersicht unter Linux

Die [zusätzliche Prüfung](Tests31/Auftragslage-Linux.txt) gehört zum Linux-Spielcode 1f62cc2 im [Prüfstand](../Hofgarten/Pruefstand.json), dem fünfzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Zeile Offene Aufträge zählt getrennt, was jemand hält, was wartet und was das Personal nach Pflegeplan nicht von selbst übernimmt, und nennt den ersten liegenden Auftrag mit Grund. Die Zeile Personal nennt, wie viele im Dienst beschäftigt sind. Kritische Pflanzen, Aufträge und erwartete Ernten tragen das betroffene Beet, und „Zum Beet“ führt dorthin. Fehlt jemand, öffnet „Zur Person“ die Person im Fenster Personal. `OK BETRIEBSÜBERSICHT` legt im Kern zwei trockene Beete an, stellt eine Vollzeitkraft ein, prüft die Zeile Personal mit der fehlenden Person und schaltet das Gießen im Pflegeplan aus: Das Gießen steht als blockiert mit Beet und Grund da. Mit Gießen nach Bedarf übernimmt das Personal, die Arbeit zählt als in Arbeit, und die Zeile Personal nennt die Beschäftigte. Bei jedem Blick stimmen die Zahlen mit der Aufgabenliste des Personals überein, und ein Beet steht nur in einer Zeile, die es betrifft. `OK BETRIEBSÜBERSICHT IM HOFBUCH` führt mit „Zum Beet“ zu jedem genannten Beet in die Hofansicht, mit „Zur Person“ zur fehlenden Person im Fenster Personal und prüft die Regeln für Bedienelemente. Das Protokoll enthält den vollständigen Kernlauf mit 285 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 183 und alle 142 Hilfeziele. Ernteerwartung nach Tagen, Wirtschaftsrisiken und der Sprung zur einzelnen Lieferung fehlen noch.

## Betriebsübersicht im Hofbuch unter Linux

Die [zusätzliche Prüfung](Tests31/Betriebsuebersicht-Linux.txt) gehört zum Linux-Spielcode 8437119 im [Prüfstand](../Hofgarten/Pruefstand.json), dem dreißigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. `OK BETRIEBSÜBERSICHT` prüft im Kern, dass jede der neun Zeilen ihren Wert aus der Rechnung ihres Bereichs nimmt, eine gültige Stufe und ein gültiges Ziel hat, den Spielstand nicht verändert und nach dem Laden gleich bleibt. `OK BETRIEBSÜBERSICHT IM HOFBUCH` öffnet die Übersicht aus dem Hofbuch, prüft die Regeln für Bedienelemente auf beiden Seiten und folgt jedem **Zeigen** bis zu seinem Ziel. Weil die Logikprüfung die dringenden Zeilen zählt und das Hofbuch eine neue Schaltfläche hat, enthält das Protokoll den vollständigen Kernlauf mit 277 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 174 und alle 142 Hilfeziele. Offen bleiben blockierte Aufträge, Auslastung, Ernteerwartung nach Tagen, Wirtschaftsrisiken über die Kasse hinaus, der Sprung zum einzelnen Objekt und Windows.

## Teilschritt und feste Reihenfolge im Spielstand unter Linux

Die [zusätzliche Prüfung](Tests31/Teilschritt-Linux.txt) gehört zum Linux-Spielcode 0dcaffd im [Prüfstand](../Hofgarten/Pruefstand.json), dem siebenundzwanzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Eine Ruhezeit der Dorfbewohner verbraucht nur ihren Anteil am Teilschritt, der Rest geht in den nächsten Besuch. Abgeschaltete Anschlüsse und die Merkliste des Ladens werden sortiert gespeichert. Beides wirkt in jedem Bild, deshalb enthält das Protokoll den vollständigen Kernlauf mit 275 Erfolgsmeldungen samt `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe mit 173 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit main. Die Logikprüfung zeigt seitdem auf dieses Protokoll. In der Bildratenprobe über 600 s weichen Bildschritt 1 s und 600 s bei den Startwerten 5, 7, 36, 67 und 98 nur noch einmal statt dreimal ab, beim Startwert 67 im Zeitpunkt einer Ehrung. Offen bleiben der Rest am Ende eines Besuchs und einer Arbeit, die Lohnminuten der Angestellten im Teilschritt und Windows.

## Systemübergreifende Logikprüfung unter Linux

Die [Probe mit den festen Szenarien](Tests31/Logikszenarien-Linux.txt) gehört zum Linux-Spielcode ee66d09 im [Prüfstand](../Hofgarten/Pruefstand.json), die [erste Probe](Tests31/Logik-Linux.txt) zum Spielcode a45f549. Beide enthalten den vollständigen Kernlauf mit der Zeile `OK LOGIKPRÜFUNG`, den vollständigen Clientlauf ohne Bildausgabe und alle Hilfeziele. Die [Logikprüfung](../../native/TalTests/LogicAudit.cs) ist keine zweite Simulation. Vier Zufallshöfe spielen je 500 Schritte über dieselben Befehle wie das Spiel: der erste mit 32 € wie beim Spielstart, der zweite mit Startkapital und Kreditregeln, der dritte zusätzlich mit strengem Naturprofil und starker Trockenregel, der vierte als laufender Hof mit acht Beeten, Anlagen und drei Angestellten im Dienst, denen der Spieler zwischendurch Aufträge gibt und Arbeit aus seiner Liste übergibt. Jeder Schritt wird nur mit dem Spiel selbst verglichen:

- Eine abgelehnte Handlung und jede Vorschau (Warenkorb, Kassenbeleg, Kreditplan, Verkaufsvergleich, Handgriffe) verändern den Spielstand nicht.
- Die Auskunft **Heute am Hof** zum nächsten Schritt und die Liste der Möglichkeiten lesen nur: Bei jedem Speichern und auf dem laufenden Hof nach jedem Handgriff wird gefragt, danach muss der Spielstand genau gleich sein. Die Kernzeile nennt, wie oft gefragt wurde und wie oft davon auf dem laufenden Hof. Acht Zufallshöfe mit je 2.000 Schritten stellten rund 8.800 Fragen, davon rund 8.400 auf laufenden Höfen, ohne Befund.
- Jeder Tagesabschluss ergibt die Kasse aus Anfangsbestand, Einnahmen, Ausgaben und Kredit. Geld ohne Buchung bricht die Prüfung ab.
- Jeder 25. Schritt speichert über die gewöhnlichen Speicherregeln, lädt und vergleicht. Jeder 100. spielt Original und geladene Kopie gleich lange weiter und vergleicht erneut.
- Derselbe Hof läuft 600 Spielsekunden mit Bildschritten von 600 s, 1 s, 1/15 s und 1/60 s. Kasse, Tag, Vorräte, Saat und Warenposten müssen gleich sein.
- Fester Fall: Das Ziel eines laufenden Personalauftrags, ein Apfelbaum beim Wurzelgießen, wird abgebaut. Der Auftrag verschwindet, das Wasser bleibt in der Gießkanne, der Lohn bleibt einmal gebucht, der Spielstand lädt.
- Gleicher Startwert, gleicher Verlauf: Der erste und der vierte Hof werden nach allen anderen Höfen ein zweites Mal gespielt und müssen genau denselben Stand ergeben. So fällt auf, wenn etwas außerhalb des Spielstands von einem Hof zum nächsten mitläuft. Drei getrennte Prozesse mit `--logik 4 800 11` lieferten dieselbe Ausgabe.
- Fester Fall: Tomaten auf versalztem Boden mit Standortwirkung wachsen einmal ohne und einmal mit Umweltfolgen. Die Güte muss gleich sein, der Ernteverlust der Umweltfolgen bleibt. Vor der Korrektur verlor die Tomate mit Umweltfolgen eine Güte mehr. Versichert und nach neun trockenen Nächten nennt die Ernteversicherung in beiden Profilen dieselbe Güte vor und nach der Trockenheit.
- Lieferengpass in einer Dürre: Der Baustoffhandel liefert im Sommer vier Tage nicht, während eine Dürre den Brunnen leert. Jeden Tag kommt die fehlende Wassermenge einmal und wird einmal gebucht. Eine Lampe vom Vortag des Engpasses kommt am Morgen danach, eine Vorbestellung im Engpass ebenso, sie wird einmal bezahlt. Jeder Morgen wird gespeichert, geladen und mit der geladenen Kopie weitergespielt.
- Großer Hof: Acht Beete, acht Anlagen und drei Angestellte (Teilzeit, Vollzeit, Aushilfe) arbeiten eine Woche. Mittags wird mitten in der Schicht gespeichert, Original und Kopie spielen gleich weiter, abends spielt die geladene Kopie weiter. Keine zwei Personen arbeiten zugleich mit demselben Werkzeug am selben Ziel, jede Schicht wird einmal bezahlt.
- Alte Spielstände: Jeder der zehn Spielstände früherer Versionen aus den [Testdaten](../../native/TalTests/Fixtures) wird geladen, gespeichert und mit denselben Prüfungen wie ein neuer Hof zufällig weitergespielt. Längere Läufe mit `--logik-alt <Schritte>`, 8.000 Schritte blieben ohne Befund.
- KI im Vergleich: Derselbe Hof spielt acht Tage mit abgeschalteter KI, mit einem Sprachmodell, das bei jeder Anfrage ausfällt, und mit einem Modell, das stets anders als die Kernregel wählt. Das Wetter bleibt gleich, beim Ausfall gilt die Kernregel, das Modell wählt nur aus den angebotenen Möglichkeiten, Verkäufe zur Tagesnachfrage buchen den Erlös des Gebots.

Für längere Läufe zeigt `Tal.Tests.dll --logik <Höfe> <Schritte> <Startwert>` alle Befunde und je Handlungsart, wie oft sie ausgeführt oder abgelehnt wurde. `--logik-bildrate <Startwert> <Sekunden>` vergleicht nur die Bildschritte. Langläufe mit zusammen rund 250.000 Schritten fanden keinen Befund der Klassen P0 bis P2. Die doppelte Anrechnung von Salz, Schatten und Enge bei eingeschalteten Umweltfolgen (BP-040.02) ist behoben. Der Vergleich wertet Abweichungen bei Löhnen oder Ehrungsbelegen als P1. Die noch offenen [Unterschiede bei Durst und Pflegezeit](#belegte-arbeit-im-gewächshaus) gehören zu BP-024.06. Abgeschaltete Leuchten und gemerkte Artikel im Fachmarkt werden sortiert gespeichert und als Mengen verglichen. `--logik-engpass`, `--logik-grosshof <Tage>`, `--logik-ki <Tage>` und `--logik-schichten <Art>` führen die festen Szenarien einzeln aus. `--logik-personal <Höfe> <Schritte> <Startwert>` spielt nur laufende Höfe mit Personal, 20.000 Schritte mit rund 200 Personalaufträgen und Übergaben blieben ohne Befund der Klassen P0 bis P2. Hallenweg, Kreuzung, Kühlzelle, Einkochen und Dorfschau erreicht das Zufallsspiel selten. Für sie gelten ihre gezielten Proben.

Die zwölf Prüfszenarien des Audits und ihre Belege im vollständigen Kernlauf:

1. Erster Einkauf bis Verkauf: `OK ERSTER VERKAUF`, `OK KOSTENRECHNUNG ERSTER VERKAUF`, `OK HOFAUFBAU`.
2. Trockenperiode mit Folgen: `OK WIRKUNGSKETTE`, `OK WIRKUNGSKETTE JAHRE`.
3. Eigene Züchtung: `OK ZÜCHTUNG Kreuzung`, `OK ZÜCHTUNG Zuchtbuch`, `OK ZÜCHTUNG Generationen`.
4. Personalwechsel während Ernte und Transport: `OK PERSONAL Ernte` mit Schichtende unter Ladung und Neuladen, `OK PERSONAL Schichtwechsel`, `OK PERSONAL Übergabe`.
5. Spieler und Dorfbewohner um den letzten Artikel: `OK DORFEINKAUF` mit letztem Posten.
6. Gemeinsame Gießkanne, Wasser und Vorrat: `OK PERSONAL Erste Schicht`, `OK PERSONAL Schichtwechsel`, `OK Wasserbilanz`.
7. Hof in Schwierigkeiten mit Kredit: `OK Hofkasse` mit Stundung, Verlängerung und manipulierten Buchungen, `OK KOSTENRECHNUNG KREISLAUF`, Logikprüfung mit Kreditregeln.
8. Lieferausfall in einer Hitzeperiode: `OK LIEFERKETTE` prüft Engpässe im Sommer, die Logikprüfung den Engpass des Baustoffhandels während einer Dürre mit Wasserlieferung und Vorbestellung.
9. Sprachmodell fällt mitten in einer Entscheidung aus: `OK MODELLDIENST` mit Zeitlimit und fehlerhafter Antwort, `OK TAGESNACHFRAGE` mit Rückfall.
10. Großer Hof speichern und laden: Logikprüfung mit Speicherständen alle 25 Schritte und dem Großhof mit drei Angestellten, acht Anlagen und Speicherständen mitten in der Schicht, dazu die Messläufe `--habitat-years` und `--save-bench`. Mehr als drei Angestellte erlaubt das Spiel nicht.
11. Ein ganzes Spieljahr: `OK WIRKUNGSKETTE JAHRE`, `OK DAUERREGEN JAHRE`.
12. Ganzer Lauf mit abgeschalteter und mit aktiver KI im Vergleich: Logikprüfung mit KI aus, Modellausfall und Modell über acht Tage. Längere Läufe mit `--logik-ki <Tage>`, ein echtes Sprachmodell nur in den Proben der lokalen KI.

Spielspaß, Balancing und Verständlichkeit belegt diese Prüfung nicht. Dafür braucht es die persönlichen Proben, die in den Abschnitten der einzelnen Bereiche stehen.

## Handgriffe am Objekt, Personenkarte und Pause unter Linux

Die [zusätzliche Prüfung](Tests31/Inspektor-Linux.txt) gehört zum Linux-Spielcode 3c45277 im [Prüfstand](../Hofgarten/Pruefstand.json), dem achtzehnten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 272 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 170 und alle Hilfeziele, frisch übersetzt nach der Zusammenführung mit der Wirkungskette Spätfrost. Die [Prüfung des siebten Laufs](Tests31/Weltgriffe-Linux.txt) gehört zum Linux-Spielcode bfa9454, die [Prüfung davor](Tests31/Objektfenster-Linux.txt) zu 9becb17 und das [erste Protokoll](Tests31/Handgriffe-Linux.txt) zum Stand 2a56754. Alle bleiben als Belege jener Stände erhalten. Der Kern prüft im Schaugarten und auf einem ausgebauten Hof 56 Objekte mit 127 Handgriffen. Jede Vorschau lässt den Spielstand unverändert. Der Sperrgrund stimmt mit dem Planungsbefehl überein. 94 Handgriffe werden ausgeführt und mit ihrer Vorschau verglichen. Die Dauer stimmt auf eine halbe Minute, der Weg auf einen halben Meter, Geld und Wasser genau. Dazu kommen der hervorgehobene Schritt je Objekt, der ersetzte Laufweg sowie die Pause mit Wetter, Abbruch, erneutem Laden und einem abgelehnten gefälschten Stand.

Der Godot-Client prüft ohne Bildausgabe das Menü an 21 Objektarten auf den Flächen 1600 × 900, 2150 × 900 und 1600 × 1280, an drei Bildlagen, mit großer Schrift und mit kleinem HUD. Jede Zeile entspricht dem Katalog, liegt im Bild und überdeckt keine andere. Mausereignisse öffnen das Menü am Beet, die Erklärung eines gesperrten Handgriffs, das Trinken am Brunnen, die Apfelmarke und die Personenkarte. Unter der Menükarte und unter der Navigation nimmt die Marke keinen Klick an. Mit einem Werkzeug in der Hand bleiben Marke und Namensschild Beschriftung. Dass das Namensschild im Fachmarkt kein Regal verdeckt, belegt die [Fachmarktprobe](Tests31/Fachmarkt-Linux.txt) mit dem Klick auf das Regal. Vor dem Fachmarkt prüft die Probe das Namensschild aus vier Blickrichtungen. Liegt der Markt dahinter, bleibt es Beschriftung, sonst ist es Schaltfläche. Im Hofbild fragt dafür keine Marke die Welt ab. Bei der Pause misst die Probe Sitzhöhe, Stiefel auf dem Pflaster, Blick zum Tisch sowie Nahansicht und Namensschild am Stuhl. Am Brunnen öffnet die Zeile **Wasserlieferung** das Fenster der Wasserlieferung. Für **Kreuzung planen** wächst ein Erbsenbeet über echte Aufträge und Nächte. Die Zeile steht am Blühtag im Menü und im Beetfenster, nicht am Tag davor, nicht am reifen und nicht am bestäubten Beet, auch nach Speichern und Laden. Sie öffnet die Saatgutbank im Reiter Kreuzen mit dem Beet als Mutter. Eine Aushilfe im Dienst wird am Körper gewählt, nicht an den Füßen. Ihre Karte führt zu Folgen, Nahansicht, Personal und Aufgaben, stoppt ihre Aufträge und übergibt ihr einen eigenen Gießauftrag, der danach mit ihrer Marke am Beet steht und zu ihren Aufgaben führt. Nach dem Laden ist die Figur wieder anklickbar, und das Schichtende schließt die Karte und löst die Kamera. Vier geplante Aufträge an drei Orten tragen nummerierte Marken. Gießen und Düngen am selben Beet teilen eine Marke über dem Beet. Flach und aus der Ferne über die Reihe gesehen, rückt eine Marke neben die andere, statt sie zu verdecken, und bleibt auf der Höhe ihres Orts. Mit einem Werkzeug in der Hand bleibt die Marke Beschriftung, ein Klick öffnet den Arbeitsplan, und nach der Arbeit ist sie verschwunden. Im Inspektor zeigen Beet, Apfelbaum, Brunnen, Regenstation, Hofleuchte, Hühnerstall und eine dafür gebaute Einkochküche jeden Handgriff genau dann gesperrt, wenn der Katalog ihn sperrt, mit demselben Grund oder derselben Wirkung, und ein Klick plant denselben Auftrag. Hinter einem anderen Auftrag bestätigt die Meldung ihn als Schritt 2 im Arbeitsplan. Am nächsten Morgen ist am Stall der im Menü hervorgehobene Schritt die einzige Haupthandlung der Karte. Menü, Marke, Personenkarte und Sitzhaltung wurden zusätzlich in der OpenGL-Softwaredarstellung bei 1600 × 900 angesehen. Diese Sichtung ist nicht Teil des Protokolls und belegt keine Bildqualität. Eine echte Maus, 4K und die persönliche Sichtprüfung stehen aus.

## Züchtung und Saatgutbank unter Linux

Die [zusätzliche Prüfung](Tests31/Zucht-Linux.txt) gehört zum Linux-Spielcode cc7904e im [Prüfstand](../Hofgarten/Pruefstand.json). Aussaat, Ernte und Beetfenster kennen jetzt den Saatposten. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 216 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 132 und alle 140 Hilfeziele.

Der Kern prüft den Erbgang an 4.000 Nachkommen aus 40 Welten: Spaltung im Verhältnis 1:2:1, eine einheitliche erste Generation, sortenechte reine Linien, 184 Mutationen und gleiche Kinder bei gleichen Eltern in derselben Welt. Für die Saatgutbank prüft er Handelssaat, die erste eigene Linie, Herkunft, Postenwahl, Vormerkung, Storno, Aufbrauchen und die Linie der Erntecharge. Sechs beschädigte Stände weist das Laden ab. Die Kreuzung umfasst Blühtag, Artgrenze, gleiche Linie, Handelssaat als Elter, einen verblühten Auftrag und die verworfene Kreuzung nach einer Frischernte. Die Merkmale wirken auf Ertrag, Reifezeit, Belastung und Stresstage. Unter der Regel Trockenperioden nimmt der Durst sein Stück, die Linie zählt ihres danach dazu oder ab, und das letzte Stück bleibt. Schlechte Pflege senkt die Saatgüte und lässt die Erbanlagen unverändert. Das Zuchtbuch prüft Rang, Seltenheit, den Namen ab 80 % Stabilität, Dubletten, das Aufräumen von 239 auf 121 Linien und das volle Buch. Eine Auslese über sechs Runden auf vier Beeten führt mit vier Kreuzungen von 10 % auf 100 % Stabilität. Dabei werden 52 Zwischenstände gespeichert und geladen.

Der Godot-Client prüft ohne Bildausgabe drei Abschnitte. Der erste öffnet die Saatgutbank aus dem Saatmenü, liest die Sperrgründe an Handelssaat und junger Linie, wählt einen Posten, sät, gewinnt Saat, speichert, lädt und baut aus dem gewählten Posten erneut an. Der zweite plant die Kreuzung vom Beet aus: gemeinsamer Blühtag, Sperrgrund ohne Pollenspender, Elternvergleich, Bestäubung, Kreuzungssaat und die Linie an der Erntecharge. Der dritte benennt eine Hofsorte mit Namensvorschlag, benennt sie um, sät sie nach dem Laden erneut, geht vom Beet ins Zuchtbuch, liest den Stammbaum bis zu den Eltern der Kreuzung, erntet drei statt zwei Stück durch die Erbanlage Ertrag und schließt den Lernweg in fünf Schritten ab. 181 Bedienflächen liegen ohne Überlagerung im Fenster.

Die Sortenstabilität für den Namen erreicht die Clientprobe über eine vorbereitete Linie. Das Fenster wurde zusätzlich in der OpenGL-Softwaredarstellung bei 1600 × 900 angesehen. Diese Sichtung ist nicht Teil des Protokolls und belegt keine Bildqualität. Der [Windows-Verbundtest](Tests31/Verbund-Windows.txt) enthält die Kernproben der Züchtung und das Öffnen der Saatgutbank auf einem früheren Spielcode. Die ganze Zuchtfolge unter Windows, eine echte Maus und die persönliche Probe, ob ein Spieler den Weg von der Saatgewinnung zur eigenen Sorte ohne Erklärung findet, stehen aus.

## Widerstandskraft und Sortenversuch unter Linux

Die [zusätzliche Prüfung](Tests31/Sortenversuch-Linux.txt) gehört zum Linux-Spielcode 2b60da2 im [Prüfstand](../Hofgarten/Pruefstand.json), dem zweiten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Widerstandskraft greift in beide Wirkungsketten ein, der Sortenversuch in den Beetvergleich. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 245 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 153 und alle 142 Hilfeziele. Die Belege der übrigen Zuchtproben zeigten bis zum zwölften Lauf ebenfalls auf dieses Protokoll. Das [frühere Protokoll](Tests31/Zucht-Linux.txt) bleibt der Beleg des Spielcodes cc7904e.

Der Kern prüft für eine sehr empfindliche Linie, Handelssaat, eine robuste und eine sehr robuste Linie, ab welcher Stressnacht einer Trockenperiode und ab welcher Fäulnisnacht im Dauerregen Güte und Stück verloren gehen, jeweils für die Stufen Leicht, Mittel und Stark. Vier Stressnächte und zwei Fäulnisnächte wirken nach dem Laden auf die Ernte. Die Wirkungsketten zählen die tatsächlichen Nächte und nennen die Regel nur auf einem Hof mit eigener Zucht. Für den Sortenversuch prüft der Kern die Sperrgründe bei gleicher Saat und bei Radieschen, die Notiz „Versuch gegen Handelssaat: +1 Stück, 1 Nacht früher reif“, zwei Linien gegeneinander, eine andere Frage mit verschiedener Saat als abweichenden Start und den Abbruch durch Saatgewinnung. 14 beschädigte Stände weist das Laden ab.

Der Godot-Client setzt an einem Beet mit Handelssaat und einem mit einer sehr robusten Linie vier Stresstage und zwei Fäulnisnächte. Er prüft die Folgen, die Zählung der Linie in Saatgutbank und Pflanzenverlauf ohne Kürzung, die Sätze beider Wirkungsketten, Speichern und Laden und die Ernte in zwei Güteklassen. Der Sortenversuch startet im Beetvergleich mit der Frage Sorte, zeigt den Sperrgrund bei gleicher Saat, übersteht Speichern und Laden, erntet drei statt zwei Stück nach drei statt vier Nächten und öffnet das Ergebnis in der Zuchthistorie.

Stresstage und Fäulnisnächte setzen die Proben selbst. Eine nasse oder trockene Phase mit zwei Linien im echten Wetter, die Prüfung unter Windows und die persönliche Probe stehen aus.

## Befall, Wind, Auslese und Geschmack unter Linux

Die [zusätzliche Prüfung](Tests31/Auslese-Linux.txt) gehört zum Linux-Spielcode 00ac31c, dem zwölften Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Widerstandskraft greift in Befall und Windlast ein, der Geschmack in den Preis der Dorfrunde. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 264 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 166 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit allen Paketen, die seit der Freigabe in main liegen. Die Belege der übrigen Zuchtproben zeigen seitdem ebenfalls auf dieses Protokoll. Das [Protokoll von Widerstandskraft und Sortenversuch](Tests31/Sortenversuch-Linux.txt) bleibt der Beleg des Spielcodes 2b60da2.

Der Kern prüft für eine sehr empfindliche Linie, Handelssaat, eine robuste und eine sehr robuste Linie, nach wie vielen Nächten Pilze und Schädlinge die Schadensschwelle erreichen, auf den Stufen Leicht, Mittel und Stark, dazu vier warme, nasse Nächte im Beet. Im Wind prüft er Standfestigkeit, Kipp- und Bruchgrenze reifer Erbsen und eine Böe, bei der Handelssaat kippt und die sehr robuste Linie steht. Für die Auslese vergleicht er 400 Familien mit und ohne Auslese, die Saat mit einer Portion weniger, eine sortenechte Linie und eine Einzelpflanze ohne Abzug und den Eintrag im Zuchtbuch. Für den Geschmack vergleicht er auf der Dorfrunde Linien mit Geschmack 1, 3 und 5 mit einem Posten Handelssaat gleicher Art und Güte, drei Stück mit Rundung je Stück und den Verkauf zum geplanten Preis mit Speichern und Laden.

Der Godot-Client prüft die Windlast einer robusten Linie im Standortfenster und alle Wirkungstexte der Merkmale ungekürzt. Er wählt die Auslese in der Saatgutbank, wechselt sie, gewinnt Saat mit einer Portion weniger, lädt den Stand, liest die Zuchthistorie und hebt die Auslese wieder auf. Für den Geschmack prüft er den Ladeschein unter **Handel → Lieferungen** mit „Geschmack +10 %“ neben einem Posten Handelssaat, startet die Dorfrunde, speichert und lädt unterwegs und vergleicht die Kasse mit dem Ladeschein.

Befall prüfen die Proben mit vier warmen, nassen Nächten, eine ganze Saison mit Befall oder Sturm und zwei Linien im echten Wetter ist nicht durchgespielt. Am Stand, auf dem Markt und in der Prognose zählt der Geschmack noch nicht. Die Prüfung unter Windows und die persönliche Probe stehen aus.

## Betriebsrechnung unter Linux

Die [zusätzliche Prüfung](Tests31/Betrieb-Linux.txt) gehört zum Linux-Spielcode 5da0c1f im [Prüfstand](../Hofgarten/Pruefstand.json). Die Betriebsrechnung liest an der gemeinsamen Buchungsstelle mit, und Aussaat, Ernte, Lager, Küche, Stall, Bau und Personal nennen dort jetzt ihren Kostenträger. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 229 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 137 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit der Pflanzenmechanik.

Der Kern prüft zwölf Abläufe. Das erste Radieschen eines neuen Hofs trägt 4,00 € Saatgut vom Vorrat über das Beet in die Ernte und bringt bei 11,26 € Erlös 7,26 € Deckungsbeitrag. Ein Hof mit drei Ladevorgängen führt Zeichen für Zeichen dasselbe Buch wie der durchgespielte Hof. Rabatt, Geschenk und Fachmarktware gehen mit ihrem tatsächlichen Preis in den Vorrat. Sechs Anlagen für 417,50 € sind kein Aufwand, schreiben in neun Tagen 4,66 € ab und buchen beim Abbau den Restwert aus. Ein älterer Spielstand erhält eine Eröffnungsbilanz, acht beschädigte Bücher weist das Laden ab, und eine von außen geänderte Kasse steht als ungeklärte Zeile in der Bilanz. Miras Schicht von 18,00 € macht ihr einzelnes Radieschen zum Verlust. Zwei Schichten eines Angestellten werden einmal gebucht: Gießlohn auf drei Beeten, Erntelohn in der Ware, Leerlauf und Prämie ohne Zuordnung, die Fortbildung als laufende Kosten. Ein Lauf über zehn Tage mit zwei Angestellten bucht 156,54 € Lohn genau einmal, speichert 48 Zwischenstände und führt mit und ohne Laden dasselbe Buch. Lager, Küche und Stall prüfen Tageskarte und Kühlstrom am Karpfen, Verderb ohne Kühlung, Zutaten, Herd und Gebinde im Glas und Futter im Ei. Der Kreislauf über neun Tage mit Kredit, Rabatt, Fachmarkt, drei Beeten und Mira schließt jeden Tag ohne Differenz. Nach jedem Schritt gilt: Vermögen minus Kredit ist gleich Eröffnungsbilanz plus Ergebnis. Dieselbe Bilanzprobe läuft in den langen Spielproben für Garten, Hühner und Teich mit.

Der Godot-Client prüft ohne Bildausgabe drei Abschnitte. Der erste öffnet das Fenster aus Hofbuch, Hofrat, Hofsuche und Kontexthilfe, wechselt durch vier Seiten und vier Zeiträume und liest an einem neuen Hof die Eröffnungsbilanz von 62,00 €. 70 Bedienflächen liegen ohne Überlagerung im Fenster, und der Hof bleibt unverändert. Der zweite spielt vier Tage: Einkauf als Vorrat, drei Beete, eigene Verkäufe, eine Nacht im Lager, Miras Schicht, eine Leuchte als Anlage, Speichern und Laden. Der dritte lädt den älteren Schaugarten, liest dessen Eröffnungsbilanz mit neun Anlagen auf zwei Seiten und spielt drei Tage weiter.

Die Proben belegen Rechenwerte und Zustände, nicht die Verständlichkeit der Seiten. Das Fenster wurde zusätzlich in der OpenGL-Softwaredarstellung bei 1600 × 900 angesehen. Diese Sichtung ist nicht Teil des Protokolls und belegt keine Bildqualität. Der Arbeitslohn von Angestellten ist nur im Kern geprüft, weil die Personalverwaltung im Client fehlt. Die Prüfung unter Windows, eine echte Maus und die persönliche Probe stehen aus: Versteht ein Spieler ohne Erklärung, warum sein Radieschen Gewinn oder Verlust bringt?

## Ernteversicherung gegen Staunässe unter Linux

Die [zusätzliche Prüfung](Tests31/Wetterpolice-Linux.txt) lief auf dem Zweig des Pakets auf dem Spielcode 3406c9a und steht im [Prüfstand](../Hofgarten/Pruefstand.json) als paralleler Beleg im sechzehnten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Ernteversicherung bucht in jeder Nacht vor dem Wachstum der Beete und bei jeder Ernte. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 255 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 161 und alle 142 Hilfeziele. Nach der Zusammenführung mit main rechnet die Police die gesunde Güte mit derselben Regel wie der Anbau, die Standortstress nur einmal zählt. Die [Prüfung des sechzehnten Laufs](Tests31/Haushaltsetat-Linux.txt) zeigt dieselbe Probe auf dem gemeinsamen Spielcode.

Der Kern rechnet jeden Schaden gegen dieselbe Ernte ohne Trocken- und Fäulnisnächte nach, für Fäulnis allein und für Fäulnis zusammen mit Trockenheit, jeweils nach einer und nach sechs Fäulnisnächten. Mit der Regel Dauerregen steigt der Beitrag je nach Nässetoleranz der Beete, eine Drainage senkt ihn wieder. Ohne beide Wetterregeln gibt es keine Police, eine Police allein gegen Staunässe ist möglich, und an nassen Tagen ruht die Annahme wie an trockenen. Einen Schadensbeleg mit unbekannter Ursache weist das Laden ab. Der Godot-Client schließt die Police wie bisher über die Hofkasse ab und bucht jede Nacht den angekündigten Beitrag, der den Teil gegen Staunässe enthält.

## Haushaltsbuch und Nachfrage im Dorf unter Linux

Die [Prüfung nach der Zusammenführung mit main](Tests31/Haushaltsetat-Linux.txt) gehört zum Linux-Spielcode ab2670b im [Prüfstand](../Hofgarten/Pruefstand.json), dem sechzehnten Lauf nach der Freigabe 1.0.0.0, mit dem vollständigen Kernlauf mit 267 Erfolgsmeldungen, dem vollständigen Clientlauf ohne Bildausgabe mit 169 und allen 142 Hilfezielen. Die [Prüfung des Aufschlags mit Schausiegel und Schwerpunkt](Tests31/Aufschlag-Linux.txt) lief auf dem Zweig des Pakets auf dem Spielcode 1a435d7 mit 267 Erfolgsmeldungen im Kern, 169 im Client und allen 142 Hilfezielen. Seitdem nennt die Erklärung des Aufschlags an der Haustür auch Schausiegel und Schwerpunkt, und der Kern prüft einen Haushalt mit Schwerpunkt. Die [Prüfung nach dem ersten Abgleich mit main](Tests31/Haustuerzuschlag-Linux.txt) lief ebenfalls auf dem Zweig, auf dem Spielcode c4d4474 mit 272 Erfolgsmeldungen im Kern, 170 im Client und allen 142 Hilfezielen. Seitdem rückt die Erklärung bei langem Text nach oben und bleibt im Fenster, das prüft die Clientprobe. Nach der Zusammenführung mit main gehört die [Prüfung des Aufschlags](Tests31/Siegelzuschlag-Linux.txt) zum Linux-Spielcode 8aed514 im Prüfstand, dem zweiundzwanzigsten Lauf nach der Freigabe 1.0.0.0, mit 275 Erfolgsmeldungen im Kern, 173 im Client und allen 142 Hilfezielen. Beide Prüfungen des Zweigs stehen dort als parallele Belege.

Liegt eine Ware schon auf dem Hof, rechnet die Nachfrage mit der Charge, die die Dorfrunde zuerst mitnähme, samt Güte und Geschmack einer eigenen Sorte. Die Geschmacksprobe der Züchtung (`OK ZÜCHTUNG Geschmack`) legt vier Erbsenchargen an und prüft, dass die Vorhersage für einen Haushalt dem Preis der Dorfrunde für die schmackhafteste Charge gleicht und nach deren Verkauf dem Preis der faden Charge, die die Runde als Nächstes nähme. Die [Prüfung auf dem Zweig](Tests31/Sortengeschmack-Linux.txt) lief auf dem Spielcode 3fba21a mit 275 Erfolgsmeldungen im Kern, 173 im Client und allen 142 Hilfezielen. Nach der Zusammenführung mit main gehört die [zusätzliche Prüfung](Tests31/Geschmacksnachfrage-Linux.txt) zum Linux-Spielcode df024bb im Prüfstand, dem fünfundzwanzigsten Lauf nach der Freigabe 1.0.0.0, mit 275 Erfolgsmeldungen im Kern, 173 im Client und allen 142 Hilfezielen. Die Prüfung des Zweigs steht dort als paralleler Beleg, und die Belege der Betriebsproben und der Züchtung im Kern zeigen seitdem auf dieses Protokoll. Vorher lief das Paket auf seinem Zweig dreimal mit vollständigem Kern- und Clientlauf. Diese Protokolle stehen im selben Lauf als parallele Belege: die [erste Prüfung](Tests31/Haushaltsbuch-Linux.txt) auf dem Spielcode c021bdc, die [Probe der Ernteversicherung gegen Staunässe](Tests31/Wetterpolice-Linux.txt) auf 3406c9a und die [Probe des Aufschlags an der Haustür](Tests31/Haustuer-Linux.txt) auf e44a0b0. Seit dieser nennt das Haushaltsbuch je Haushalt, woraus sich sein Aufschlag an der Haustür zusammensetzt, und der Kern prüft diesen Text gegen den gerechneten Aufschlag, auch für einen Stammkunden. Die zweite Zeile jedes Protokolls nennt den Commit. Das Haushaltsbuch führt die Geldbörsen der vier Haushalte und wird beim Laden jedes Spielstands geprüft. Es greift damit in jeden Verkauf an Haushalte, in die Kasse des Fachmarkts und in jeden Morgen ein. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 255 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 161 und alle 142 Hilfeziele. Die Belege der übrigen Betriebsproben zeigen seitdem ebenfalls auf dieses Protokoll. Das [frühere Protokoll](Tests31/Betriebsprognose-Linux.txt) bleibt der Beleg des Spielcodes 7efb002.

Der Kern prüft einen neuen Hof über 16 Tage. Nach der ersten Nacht trägt jeder Haushalt den Lohn genau wie auf seinem Lohnzettel ein. Die Nachfrage im Dorf sagt für einen einzelnen Haushalt Menge und Erlös der Dorfrunde auf den Cent voraus, für die ganze Dorfrunde die Menge und je Haushalt eine Preisspanne, weil die Tour die Preise in der Reihenfolge ihrer Wege neu rechnet. Jede Ausgabe beim Hof steht im Buch des Haushalts und als Einnahme des Hofes. Nach drei Dorfrunden führt jeder Haushalt 14 Tage, und Buch und Geldbörse stimmen nach jedem Morgen überein. Ein voller Etat bekommt keinen Lohn mehr, ein zu kleiner wird als Grund benannt, und ein älterer Spielstand beginnt sein Buch am nächsten Morgen. Acht beschädigte Bücher weist das Laden ab, darunter Geld ohne Eintrag, Lohn ohne Lohnzettel, Lücken und mehr Ausgaben beim Hof, als der Hof an diesem Tag einnahm.

Der Godot-Client findet das Haushaltsbuch über die Hofsuche unter „Etat“ und über den Reiter **Haushalte**. Er zeigt für alle vier Haushalte die sieben Tage des Kerns und die Nachfrage im Dorf wie im Kern. **Für … planen** wählt den Haushalt für die Tour, und die folgende Dorfrunde steht als Ausgabe in seinem Buch. Ansehen ändert den Hof nicht, Buch und Seite überstehen Speichern und Laden, und die Schaltflächenprüfung schließt die Seite in drei Bildformaten mit je drei Skalierungen ein.

Ein Klick auf eine Ware der Nachfrage zeigt den Preis des ersten Stücks für den gewählten Haushalt Zeile für Zeile. Die Betriebsprobe im Kern (`OK HAUSHALTSBUCH`) rechnet die Aufschlüsselung für jeden Haushalt und jede Ware nach: Sie beginnt mit dem Grundpreis, nennt jeden Einfluss einmal, und die Zeilen ergeben den Preis des ersten Stücks auf den Cent, auch mit Kundenbuch und Schwerpunkt. Die Clientprobe (`OK HAUSHALTSBUCH FENSTER`) öffnet die Aufschlüsselung einer Ware, vergleicht die Summe der Zeilen mit dem Kern und kehrt zur Liste zurück. Die [zusätzliche Prüfung](Tests31/Haustuerpreis-Linux.txt) gehört zum Linux-Spielcode 056bc33 im Prüfstand, dem achtundzwanzigsten Lauf nach der Freigabe 1.0.0.0, mit 275 Erfolgsmeldungen im Kern, 173 im Client und allen 142 Hilfezielen. Die [Prüfung auf dem Zweig](Tests31/Preisaufschluesselung-Linux.txt) steht dort als paralleler Beleg. Die Belege der Betriebsproben zeigen seitdem auf dieses Protokoll.

## Prognose und Ernteversicherung unter Linux

Die [zusätzliche Prüfung](Tests31/Betriebsprognose-Linux.txt) gehört zum Linux-Spielcode 7efb002 im [Prüfstand](../Hofgarten/Pruefstand.json), dem fünften Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Prognose schreibt an jedem Abend eine Notiz in den Spielstand, und die Ernteversicherung bucht in der Nacht vor dem Wachstum der Beete und bei der Ernte. Beide greifen damit in jeden Tagesabschluss ein. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 251 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 157 und alle 142 Hilfeziele. Die Belege der übrigen Betriebsproben zeigen seitdem ebenfalls auf dieses Protokoll. Das [frühere Protokoll](Tests31/Betrieb-Linux.txt) bleibt der Beleg des Spielcodes 5da0c1f.

Für die Prognose prüft der Kern drei Abläufe. Ein Hof mit drei Beeten sieht die früheste Ernte mit ihrem Marktwert, der Verkauf trifft die Obergrenze auf den Cent, Schicht und Rate werden wie vorhergesagt gebucht, ein ruhiger Tag schließt mit der Untergrenze, und ein ungeplanter Einkauf wird im Vergleich des Abends benannt. Vierzehn Notizen überstehen Speichern und Laden, sieben beschädigte weist das Laden ab, und das Lesen der Prognose ändert den Spielstand nicht. Im Engpass sagt sie Kühlstrom und Verderb voraus, kündigt eine Schicht an, die die Kasse nicht deckt, und eine Sanierung tilgt den Rückstand in drei Abenden auf den Cent.

Für die Ernteversicherung lässt der Kern zwei versicherte Beete in einer Trockenperiode ohne Wasser. Der Beitrag jeder Nacht entspricht der Vorhersage der Prognose. Die Erstattung wird gegen dasselbe Beet ohne Trockennächte nachgerechnet, für ein fehlendes Stück und für verlorene Güte. Fäulnis aus Staunässe in derselben Ernte erstattet die Police nicht, nach einer Fäulnisnacht bleibt nur der Mehrschaden der Trockenheit, nach sechs nichts. Ein vor dem Abschluss gesätes Beet bleibt unversichert, in trockenen Tagen gibt es keinen neuen Vertrag, ohne Geld für den Beitrag endet die Police ohne Schulden, und sieben beschädigte Stände weist das Laden ab.

Der Godot-Client öffnet die Prognose im Betriebsfenster, vergleicht zwei Abende mit ihrer Vorhersage und einen Erntetag mit der Spanne. Für die Versicherung findet er die Police über die Hofsuche, schließt sie in der Hofkasse ab, lässt zwei Beete in einer starken Trockenperiode dürsten, prüft den angekündigten Beitrag jeder Nacht, erntet zwei Schadensfälle, liest die Belege in der Hofkasse und speichert und lädt.

Trockenperiode und Wetter setzen die Proben selbst. Wie oft sich die Police über ein Spieljahr lohnt, ist nicht gemessen. Die Prüfung unter Windows und die persönliche Probe stehen aus.

## Wertungen für Züchtung und Personal unter Linux

Die [zusätzliche Prüfung](Tests31/Ehrungen-Linux.txt) gehört zum Linux-Spielcode 298749f im [Prüfstand](../Hofgarten/Pruefstand.json), dem sechsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die neuen Wertungen lesen die Lebenszähler von Zuchtbuch und Personal, und die Ernte benannter Hofsorten nimmt an der Dorfschau teil. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 254 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 157 und alle Hilfeziele, frisch übersetzt. Die Belege der übrigen Proben von Hofchronik und Dorfschau zeigen seitdem auf dieses Protokoll. Das [frühere Protokoll](Tests31/Dorfschau-Linux.txt) gehört zum Stand 526f124 und bleibt als Beleg jenes Stands erhalten.

Der Kern prüft den Katalog mit 117 Auszeichnungen in 33 Wertungen und sieben Rängen. In drei Zuchtrunden auf vier Beeten entstehen mit den Befehlen der Saatgutbank die erste eigene Linie, die erste Kreuzung, die fünfte Linie und die dritte Generation, jede Stufe mit Tag und Beleg. Ein Spielstand ohne Katalogstand erhält erreichte Stufen beim Laden still und genau einmal. Für das Personal folgen Einstellung, erste Schicht, zehn erledigte Arbeiten und eine Fortbildung. Ein Laden vor der nächsten Prüfung trägt nichts still ein. Auf der Dorfschau gewinnt eine am Schautag geerntete Erbse der Hofsorte „Talperle“ Gold mit 85 Punkten, davon 5 für die Sorte. Eine unbenannte Linie und Handelssaat bekommen den Sortenpunkt nicht. 40 veränderte Spielstände der Chronik und 8 weitere mit Hofsorte werden beim Laden abgewiesen. Jede Probe speichert und lädt.

Der Godot-Client blättert durch beide Wertungsseiten und prüft alle 117 Stufen am echten Font auf gekürzten Text. Am vollen Lager reicht er die Hofsorte „Talbohne“ ein, die in Güte A Gold gewinnt. Offen sind Windows, eine echte Maus und der Abgleich der Schwellen an langen Zuchtfolgen und vielen Schichten.

## Personal unter Linux

Die [zusätzliche Prüfung](Tests31/Personal-Linux.txt) gehört zum Linux-Spielcode 441b14e im [Prüfstand](../Hofgarten/Pruefstand.json). Die zweite Zeile des Protokolls nennt den Commit. Angestellte nutzen Aufträge, Wege, Gießkanne, Schubkarre, Lager und Hofkasse der Hofperson. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 237 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 144 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit Pflanzenmechanik, Betriebsrechnung und Dorfschau.

Der Kern prüft neun Abschnitte. Die erste Schicht führt von der Einstellung über die Buchung zum einmal gebuchten Lohn, zur reservierten Gießkanne, zum Abbruch und zum Neuladen. Die Ernte vergleicht Erntekiste und Schubkarre und gibt Ware erst am Haus zum Verkauf frei, auch wenn die Schicht mit Ladung endet. Beim Schichtwechsel endet der begonnene Schritt, die übrigen Aufträge sind wieder offen, und die nächste Person übernimmt die Gießkanne. Jede Arbeit zählt genau einmal. Die Verträge prüfen Wochenplan, Lohnfortzahlung bei Krankheit und Urlaub, eine unbezahlte Schicht, Abfindung und Kündigung. Die Fortbildung prüft die Qualifikation vor der Vergabe, den Aufstieg durch Erfahrung, zwei Kurse, Spezialisierung, Lohnerhöhung und Prämie. Die Übergabe gibt eingeplante Aufträge der Hofperson samt Gießkanne unverändert weiter. Ein Verlauf über zwei Wochen mit 22 Schichten, 65 Arbeiten, Abbrüchen, Übergaben und vorzeitigen Schichtenden wird an 250 Zwischenständen gespeichert und geladen und endet mit und ohne Laden gleich. Bestäubte Beete und geschonte Hülsen bleiben für die Saat stehen. Der Lernweg führt in drei Schritten durch Einstellung, Schichtbeginn und erste Arbeit. Die Warnung bei unbezahlter Schicht erscheint genau einmal und nach dem Laden nicht erneut.

Der Godot-Client prüft ohne Bildausgabe vier Abschnitte. Der erste öffnet das Fenster über sieben Einstiege und liest vier Abschnitte und sechs Bewerbungen, ohne den Hof zu verändern. Der zweite stellt eine Aushilfe ein, bucht eine Schicht, findet den Lohn einmal beim Schichtbeginn, öffnet das Fenster über das Namensschild, liest an der belegten Gießkanne den Sperrgrund, übergibt den eigenen Auftrag samt Gießkanne, teilt eine Arbeit mit Zeit und Lohnanteil zu, stoppt die Aufträge und sieht danach die selbstständige Übernahme. Der dritte speichert mitten in der Schicht, lädt und findet jedes Beet einmal gegossen und einen einzigen Lohnzettel. Danach folgen ein Teilzeitvertrag mit Dienstplan und eine Kündigung mit Rückfrage und einmaliger Abfindung. Der vierte führt durch Kurs, Lohnerhöhung, Prämie, eine unbezahlte Schicht mit Warnkarte und einen genehmigten Urlaubstag, der das Laden übersteht. Die Bedienflächen der Abschnitte liegen ohne Überlagerung im Fenster.

Krankheit und Urlaubswunsch entstehen nachts durch Zufall und sind nur im Kern belegt. Die Clientprobe setzt Urlaubstag und Wunsch von Hand. Das Fenster wurde zusätzlich in der OpenGL-Softwaredarstellung bei 1600 × 900 angesehen. Diese Sichtung ist nicht Teil des Protokolls und belegt keine Bildqualität. Der [Windows-Verbundtest](Tests31/Verbund-Windows.txt) enthält sieben Kernproben des Personals auf einem früheren Spielcode. Das Fenster unter Windows, eine echte Maus, die Figuren am Hof und die persönliche Probe, ob ein Spieler Einstellung, Schicht und Zuteilung ohne Erklärung findet, stehen aus.
## Stallarbeit und Aussaat unter Linux

Die [zusätzliche Prüfung](Tests31/Stall-Aussaat-Linux.txt) gehört zum Linux-Spielcode 88da23e im [Prüfstand](../Hofgarten/Pruefstand.json), dem zehnten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Angestellte nutzen am Stall und beim Säen dieselben Aufträge, Wege, Gießkanne, Futtervorräte, Saatposten, Erntekiste, Lager und Hofkasse wie die Hofperson. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 259 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 163 und alle 142 Hilfeziele, frisch übersetzt.

Der Kern prüft vier neue Abschnitte. Die Stallrunde bucht Tränke, Futter und ein Ei je einmal, reserviert die Gießkanne für die Tränke, lässt das Brutei im Nest und lädt mitten in jedem der drei Schritte neu, bei genau einem Lohn. Die Stallwoche versorgt sieben Tage lang zwei Hennen und einen Hahn nur mit Personal, an zwei Tagen mit einer gebuchten Aushilfe, und vergleicht den Verlauf mit und ohne Laden an 76 Zwischenständen. Die Stallregeln prüfen ein älteres Personalbuch, fehlendes Futter mit genau einer Meldung, zwei Ställe ohne doppelt versprochenes Futter, die Übergabe eines eigenen Stallauftrags und die Pflege, die ohne Stufe 2 beim Besitzer bleibt. Die Aussaat übergibt eine Erbse aus eigener Linie und zwei Beete Radieschen, hält die Saat dabei vorgemerkt, lädt mitten im Säen neu und findet die Saat genau einmal verbraucht, die Linie am Beet und den Lohnanteil auf den Beeten. Ein Beet mit zwei eigenen Aufträgen bleibt beim Spieler, ohne Gartenpflege Stufe 2 gibt es keine Übergabe, und Abbruch wie vorzeitiges Schichtende geben die Saat wieder frei.

Der Godot-Client prüft ohne Bildausgabe zwei neue Abschnitte. Er stellt eine Tierwirtin über das Fenster ein, findet alle vier Stallaufgaben eingeschaltet und bucht eine Schicht. Im Stallfenster liest er an Tränke und Kanne den Sperrgrund mit ihrem Namen, in der Aufgabenliste übernimmt er die Pflege mit **Selbst**. Nach Speichern und Laden mitten im Füttern sind Tränke, Futter, ein Ei und der Lohn je einmal gebucht, das Brutei liegt noch im Nest. Danach übergibt er einer Gärtnerin ein geplantes Beet aus der Aufgabenliste mit Zeit und Lohnanteil und die übrigen über **Meine Aufträge übergeben**. Nach Speichern und Laden mitten in der Aussaat sind drei Beete gesät, Saat und Lohn je einmal gebucht.

Das Stallfenster wurde zusätzlich in der OpenGL-Softwaredarstellung bei 1600 × 900 angesehen. Diese Sichtung ist nicht Teil des Protokolls und belegt keine Bildqualität. Der Lauf unter Windows, eine echte Maus und die persönliche Probe stehen aus: Lohnt sich eine Aushilfe für den Stall, und versteht ein Spieler, warum das Brutei liegen bleibt?

## Vorrang der Arbeit unter Linux

Die [zusätzliche Prüfung](Tests31/Arbeitsvorrang-Linux.txt) gehört zum Linux-Spielcode 139d64f im [Prüfstand](../Hofgarten/Pruefstand.json), dem zweiundvierzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 283 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 181 und alle 142 Hilfeziele, frisch übersetzt.

Der Kern setzt Jäten und Kompost auf Sehr hoch: Tomke jätet dann vor dem Gießen. Ein mit Sofort vorgezogenes Beet kommt vor allem anderen, nach dem Gießen endet die Vorziehung. Kommt eine Vorziehung hinzu, während Tomke schon jätet, läuft das Jäten zu Ende. Gießen auf Freie Kapazität steigt nach drei Stunden im Dienst auf Niedrig und nach sechs Stunden auf Normal, auch über das Laden hinweg. Eine eigene Stufe Sofort für Tomkes Gießen geht der Stufe des Hofs vor, „Wie Hof“ nimmt sie zurück. Ungültige Stufen weist das Speichern zurück. Der Client wählt die Stufen im Personalfenster, für den Hof und für Tomke, zieht ein trockenes Beet mit Sofort vor, speichert, lädt und spielt die Schicht: Erst das vorgezogene Beet, dann das Jäten vor dem übrigen Gießen.

Der Lauf unter Windows und die persönliche Probe stehen aus: Versteht ein Spieler ohne Erklärung, warum das Personal eine Arbeit vor einer anderen nimmt?

## Vertretung bei Ausfall unter Linux

Die [zusätzliche Prüfung](Tests31/Vertretung-Linux.txt) gehört zum Linux-Spielcode b869137 im [Prüfstand](../Hofgarten/Pruefstand.json), dem einunddreißigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 278 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 175 und alle 142 Hilfeziele, frisch übersetzt.

Der Kern stellt Tomke in Teilzeit ein und meldet sie für Mittwoch krank. Ohne Aushilfe nennt der Vorschlag den Grund. Mit zwei Aushilfen auf Abruf schlägt er Enno für 08:00 bis 12:00 Uhr vor und bucht ihn einmal. Ein zweiter Vorschlag bleibt aus, auch nach dem Laden. Am Mittwoch erhalten Tomke die Lohnfortzahlung und Enno den Schichtlohn, je einmal. Für einen Urlaubstag gilt der Vorschlag am Tag selbst nur für den Rest der Schicht. Der Client bucht die Vertretung im Personalfenster, speichert, lädt und spielt bis zum Beginn der vertretenen Schicht.

Der Lauf unter Windows und die persönliche Probe stehen aus: Findet ein Spieler die Vertretung im Personalfenster, wenn die Hofpost eine Krankmeldung zeigt?

## Miras feste Tage in der Kassenprognose unter Linux

Die [zusätzliche Prüfung](Tests31/Miraprognose-Linux.txt) gehört zum Linux-Spielcode 5f156a8 im [Prüfstand](../Hofgarten/Pruefstand.json), dem sechsundzwanzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Kassenprognose und der Abgleich am Abend rechnen für jeden Hof. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 275 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 173 und alle 142 Hilfeziele, frisch übersetzt.

Der Kern wählt am Montagvormittag Montag und Mittwoch als feste Tage. Der begonnene Montag ist nicht mehr fällig, der Mittwoch und die folgenden festen Tage kosten je 18,00 €. Die Prognose der Woche führt am Mittwoch 18,00 € Löhne und sonst keine, ihre Erklärung nennt „Löhne 18,00 €, davon Mira an festen Tagen 18,00 €“. Nach der Buchung am Mittwochmorgen ist der Tag nicht mehr fällig, und der Abgleich des Mittwochs zählt geplante und bezahlte 18,00 € als feste Zahlung.

Der Lauf unter Windows und die persönliche Probe stehen aus: Erkennt ein Spieler in der Prognose, dass ein Teil der Löhne Miras feste Tage sind?

## Mira an festen Tagen unter Linux

Die [zusätzliche Prüfung](Tests31/Personalplanung-Linux.txt) gehört zum Linux-Spielcode 53b6808 im [Prüfstand](../Hofgarten/Pruefstand.json), dem einundzwanzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die feste Buchung läuft in jedem Spielschritt des Personals und nimmt denselben Weg wie **Mira buchen** im Handel. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 275 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 173 und alle 142 Hilfeziele, frisch übersetzt.

Der Kern wählt am Montagvormittag Montag und Mittwoch. Der begonnene Montag bleibt ungebucht, der Dienstag auch. Am Mittwochmorgen bucht der Hof Mira einmal für 18,00 € unter Aushilfe und meldet es in der Hofpost, nach dem Laden nicht noch einmal. Ohne Geld meldet der Freitag den Grund und bucht nichts, auch nicht später am Tag. Beim Durchspielen der Nacht bucht der Samstag um 06:00 Uhr, nicht früher. Alle Tage aus beendet die Buchungen, und Spielstände mit ungültigen Tagen werden abgelehnt.

Der Godot-Client wählt im Personalfenster links unter Verkaufshilfe den nächsten Wochentag. Am nächsten Morgen ist Mira einmal für 18,00 € gebucht, und nach Speichern und Laden bleibt es bei dieser einen Buchung.

Der Lauf unter Windows, eine echte Maus und die persönliche Probe stehen aus: Hilft die feste Buchung über eine Woche, und fällt auf, wenn die Kasse an einem festen Tag nicht reicht?

## Tagesplanung durch Vorarbeit unter Linux

Die [zusätzliche Prüfung](Tests31/Personalplanung-Linux.txt) gehört zum Linux-Spielcode 53b6808 im [Prüfstand](../Hofgarten/Pruefstand.json), dem einundzwanzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Die Vorarbeit verteilt Aufträge über dieselbe Übergabe, mit denselben Geräten, Schichten und Sperrgründen wie das übrige Personal. Das Protokoll enthält deshalb den vollständigen Kernlauf mit 275 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 173 und alle 142 Hilfeziele, frisch übersetzt.

Der Kern stellt zwei Angestellte in Vollzeit ein und überträgt einer von ihnen die Tagesplanung. Am nächsten Morgen plant er kurz vor Schichtbeginn zweimal Gießen, zweimal Jäten und einmal Düngen. Zu Schichtbeginn gehen die vier einfachen Aufträge an den Kollegen und das Düngen, das Gartenpflege Stufe 2 verlangt, an die Vorarbeiterin. Mit und ohne Laden kurz vor Schichtbeginn ist die Verteilung gleich, die Hofpost meldet sie genau einmal, und nach dem Laden wird nichts doppelt verteilt. Ohne Stufe 3 und für eine Aushilfe bleibt die Tagesplanung gesperrt, ein Wechsel und die Kündigung beenden sie, und ohne Vorarbeit bleibt ein geplanter Auftrag beim Spieler.

Der Godot-Client prüft ohne Bildausgabe einen neuen Abschnitt und eine Sperre. Er stellt Tomke Harms in Vollzeit ein, schaltet im Team **Tagesplanung führen** ein und plant am nächsten Morgen zwei Gießaufträge. Zu Schichtbeginn liegen beide bei ihr, die Liste des Spielers ist leer. Nach Speichern und Laden wird nichts doppelt verteilt, und beide Beete werden gegossen. Bei Frieda Albrecht mit Stufe 1 ist der Schalter gesperrt und nennt den Grund.

Der Lauf unter Windows, eine echte Maus und die persönliche Probe stehen aus: Hilft die Vorarbeit an einem vollen Hoftag, und versteht ein Spieler, warum ein später geplanter Auftrag bei ihm bleibt?

## Lokale KI mit echten Sprachmodellen unter Linux

Die [zusätzliche Prüfung](Tests31/Startskript-Linux.txt) gehört zum Linux-Spielcode 35fc3f8 im [Prüfstand](../Hofgarten/Pruefstand.json), dem achten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 255 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 160 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit den Handgriffen in der Welt, dazu die PowerShell-Probe des Startskripts. Der Kern bucht 26 Entscheidungen, behält die letzten 24 im Spielstand und weist sieben beschädigte Protokolle beim Laden ab. Der Client vergleicht das Protokoll vor und nach dem Laden und bietet im Gerätefenster Gemma 4 E2B an. Die PowerShell-Probe prüft die Auswahl des Startskripts für 8, 12, 16, 32, 44, 48 und 64 GB, den Halt vor einem vergeblichen Download und `-Trotzdem`.

Drei Protokolle mit echten Sprachmodellen liegen als parallele Nachweise im Prüfstand, weil diese Läufe lange dauern. Das [erste](Tests31/Modellantwort-Linux.txt) gehört zum Spielcode 3d88fe8 und misst die einzeilige Antwort: Gemma 4 E2B beantwortete 28 von 28 Anfragen gültig und einzeilig, im Median nach 2,0 Sekunden, Gemma 4 12B im Kurzlauf 14 von 14 nach 25,8 Sekunden. Das [zweite](Tests31/Zwischenspeicher-Linux.txt) gehört zum Spielcode 6b8d5e1 und wiederholt die Spielprobe mit Gemma 4 12B ohne und mit begrenztem Zwischenspeicher des Dienstes. Beide Male kamen 8 von 8 Antworten, im Median nach 30,5 und 25,5 Sekunden. Mit 512 MiB las der Dienst nur 79 von 6441 Token weniger, deshalb bleibt das Startskript bei `--cache-ram 0`. Das [dritte](Tests31/Kleinmodell-Linux.txt) gehört zum Spielcode 0cabb2c und prüft Gemma 4 E2B mit derselben Datei wie das Profil Klein: Über das Gerätefenster kamen 8 von 8 Antworten im Median nach 2,8 Sekunden, im Kern waren 28 von 28 gültig, und sechs autonome Tage liefen ohne Rückfall.

Das [Protokoll der Modellläufe](Tests31/Sprachmodell-Linux.txt) gehört zum Linux-Spielcode e10c08f. Im [Prüfstand](../Hofgarten/Pruefstand.json) liegt es als paralleler Nachweis des Laufs 9ea136d, weil die Läufe mit drei Modellen zusammen etwa eine Stunde dauern. Drei Modelle liefen über `llama-server` auf einem Rechner mit vier Prozessorkernen und 16 GB Arbeitsspeicher ohne Grafikkarte: Gemma 4 E2B, Gemma 4 12B und Qwen4-35B-A3B. Die Modellgewichte liegen nicht im Repository.

Die [zusätzliche Prüfung](Tests31/KI-Linux.txt) gehört zum Linux-Spielcode 9ea136d im [Prüfstand](../Hofgarten/Pruefstand.json). Die zweite Zeile des Protokolls nennt den Commit. Sie nutzt vorgegebene Modellantworten und enthält den vollständigen Kernlauf mit 237 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 144 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit Personal und Kaufmenge. Darin stehen die benannte Lastgrenze im Kern und die Zeile **Jetzt möglich** oder **Jetzt gesperrt** im Gerätefenster.

Der Kern stellt in 14 Szenarien die sieben neuen Entscheidungen: Tagesnachfrage, Kultur der Nachbarbetriebe, Verkaufstour, Beetprognose, Aussprache, Pflanzensprechstunde und Hofrat. Jede Antwort muss eine erlaubte Alternative sein und wird gebucht, gespeichert und geladen. Gemma 4 E2B und Gemma 4 12B beantworteten 28 von 28 Anfragen gültig, im Median nach 3,1 und 24,2 Sekunden. Qwen4-35B-A3B beantwortete im Kurzlauf 14 von 14 gültig, im Median nach 31,3 Sekunden. 18 der 70 Antworten wichen von der Kernregel ab. Für 50 Antworten nennt die Probe eine Erwartung, alle 50 waren plausibel. Bei abgeschaltetem Dienst, an der Prozessor- und Speichergrenze, ohne Dienst am Port, am Zeitlimit und bei Abbruch blieb der Vorschlag des Kerns stehen und der Spielstand bytegleich. Die autonomen Tage liefen ohne Rückfall: sechs Tage mit Gemma 4 E2B, fünf mit Gemma 4 12B und einer mit Qwen4-35B-A3B. Jeden Abend wurde gespeichert und geladen. Bei drei Höfen am selben Dienst kam mit Gemma 4 12B die dritte Antwort nicht mehr vor dem Zeitlimit von 60 Sekunden.

Der Godot-Client speichert ohne Bildausgabe das Geräteprofil im Fenster, wartet neben dem laufenden Spiel auf zwei Tagesentscheide, holt fünf Vergleiche der Tagesplanung und eine Aussprache vom Modell und nimmt die Freigabe wieder zurück. Gemma 4 E2B beantwortete 8 von 8 Anfragen, im Median nach 3,8 Sekunden. Mit Gemma 4 12B gelang das erst an einem Dienst mit `--cache-ram 0`, dann 8 von 8 im Median nach 35,7 Sekunden. In der Voreinstellung war der Dienst nach dem Kernlauf auf 10,3 GiB gewachsen, und das Spiel sperrte jede Anfrage mit **Arbeitsspeicher knapp**. Das Startskript setzt die Option jetzt selbst. Qwen4-35B-A3B belegt den Arbeitsspeicher dieses Rechners schon nach dem Laden. Das Spiel sperrte dort jede Anfrage und entschied selbst.

Die Läufe belegen gültige Auswahl, Rückfall und Spielstand, nicht die Sprachqualität. Gemma 4 12B lief mit einer anderen Quantisierung als der im Startskript festgelegten Datei. Offen sind Windows, das Startskript mit echtem Download, Grafikkarte und Mischbetrieb, der Zielrechner neben dem sichtbaren Spiel und die persönliche Probe: Merkt ein Spieler, wann das Modell entschieden hat und wann das Spiel? Befehle und Einzelwerte stehen in der [Prüfanleitung](../Entwicklung/KI-Pruefungen.md#acht-bereiche-und-echtes-sprachmodell).

## Schaltflächen und Bedienelemente unter Linux

Die [zusätzliche Prüfung](Tests31/Werkzeughinweise-Linux.txt) gehört zum Linux-Spielcode a10ddd8 im [Prüfstand](../Hofgarten/Pruefstand.json), dem dreiundzwanzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 275 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 173 und alle 142 Hilfeziele, frisch übersetzt nach der Zusammenführung mit dem Haushaltsbuch. Die [Prüfung des Folgepakets](Tests31/Bedienfeinschliff-Linux.txt) gehört zum Linux-Spielcode 37d59de, die [erste Prüfung](Tests31/Schalter-Linux.txt) zum Linux-Spielcode ae5474d. Beide gelten für ihren Stand weiter. Jede Schaltfläche des Spiels entsteht an derselben Stelle.

Der Godot-Client prüft ohne Bildausgabe sieben Abschnitte. Der Musterbogen zeichnet 14 Rollen in 11 Zuständen, jeweils normal, mit hohem Kontrast und mit Farbhilfe. Er misst 462 Kontraste zwischen Schrift und Fläche ab 5,5 : 1, die Kontur gegen die Karte ab 3,1 : 1 und die Pfeile der Zahlenfelder ab 6,3 : 1, hält Fokus und Auswahl zugleich sichtbar und bucht bei einem Doppelklick nur einmal. Die Werkzeugleiste wechselt siebenmal das Werkzeug und findet jedes Mal genau eine Auswahl. Das Gießen liest am Auslöser Bedarf und Vorrat in Litern, die Teilgabe bei einem Liter, Sperre und Nachfüllweg ohne Wasser und in einer Trockenperiode die Wasserlieferung. Die Werkzeugangaben lesen im Hinweis an allen neun Werkzeugen Werte aus dem Spielstand: Saat für 1 von 3 Beeten mit dem Preis der Fehlmenge, 20 Liter mit Teilgabe und Sperre, Kompost für 1 von 3 Beeten, Unkraut, die nächste Ernte, Platz im Lager für 1 von 2 Beeten, das volle Lager, Land ab 115,00 € für drei angrenzende Grundstücke, die Grundpreise der Baupläne und ohne Geld bei Land und Bauen Fehlbetrag und Ausweg. Mit einer Teilzeitkraft nennen Land und Bauen 25,60 € fest verplanten Lohn bis Tag 7 und warnen, wenn der günstigste Kauf ihn nicht mehr deckt. Jede Angabe jeder besuchten Lage passt bei größter Schrift in höchstens zwei Zeilen. Der Kaufdialog im Fachmarkt führt von der Liste zum Bezahlen, mit einer Haupthandlung je Zustand, mit Kosten, Sperre und Ausweg am Auslöser, mit Abbruch ohne Buchung und ohne Doppelkauf. Danach nennt der Hinweis an „Handel“ die bezahlte Ware, die auf die Abholung wartet. Die Formatprüfung besucht Leisten, Navigation, die Fenster mit ihren Reitern, den Inspektor und die Handgriffe in 1280 × 720, 1920 × 1080 und 2560 × 1080. Jedes Format läuft normal, verkleinert sowie mit großer Schrift, hohem Kontrast und weniger Bewegung. An 27.507 Zielen fand sie keine gekürzte Beschriftung, keine Überlagerung und keine zweite Haupthandlung. In 721 Fensteransichten blieb die Meldung frei, 424-mal rückte sie dafür neben das Fenster. Das Tastenkürzel der Kontexthilfe steht in einer eigenen Zeile. Dieselben Regeln laufen in jeder anderen Clientprobe mit: In den 42 Ansichten des ganzen Laufs gab es keinen Befund zu Beschriftung, Haupthandlung, Trefferfläche und Kontrast.

Die Proben belegen Regeln, Maße und Zustände, nicht den Eindruck der Oberfläche. Die Fenster und die Hinweise der Gartenwerkzeuge wurden zusätzlich in der OpenGL-Softwaredarstellung bei 1600 × 900 angesehen. Diese Sichtung ist nicht Teil des Protokolls und belegt keine Bildqualität. Der Leerlauf der Hofansicht belegt jetzt 4.240 Bytes je Bild, beim Folgepaket waren es 1.688. Vorübergehende Messmarken zeigen die Ursache: Die Zeile des nächsten Schritts holt seit der Zeile „Heute am Hof“ jedes zweite Bild ihren Schritt neu und weist dabei rund 2,3 kB zu. Laufende Kosten eines einzelnen Bauplans, etwa Kühlstrom, nennt keine Angabe. Windows, eine echte Grafikkarte, 4K, Vulkan, Controller und die persönliche Abnahme stehen aus.

## Ruhige Fenster und Menüs unter Linux

Die [zusätzliche Prüfung](Tests31/Menueordnung-Linux.txt) gehört zum Linux-Spielcode 6460e24 im [Prüfstand](../Hofgarten/Pruefstand.json), dem zweiunddreißigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 278 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 176 und alle 142 Hilfeziele, frisch übersetzt.

Die Clientprobe öffnet das Spielmenü und findet genau eine Haupthandlung, **Weiterspielen**, dazu acht Zeilen in den Gruppen Spiel und Einstellungen und die Umschalter für Vollbild und Kamera. Hof durchsuchen, Regenstation und Lichtautomatik stehen dort nicht mehr. Bedienung, Grafik, Spielfigur und Spielstände sowie Ton und Musik öffnen ihr Fenster, Weiterspielen schließt das Menü. Im Hofbuch sind alle zehn Seiten Zeilen der Seitenleiste ohne Platte, das Hinweisband unter dem Fenster besteht aus Verweisen, und der Rückweg vom Zeitvergleich ins Tagesbuch ist ein Verweis. Die Regelprüfung meldet in jeder Clientprobe eine Haupt- oder Nebenhandlung in den oberen 104 Pixeln eines Fensters. Im vollständigen Clientlauf bleibt keine. Dabei fiel auf, dass **Kundengebote** im Handel auf dem Weg zum Fachmarkt lag, sobald Ware und ein eigener Stand da waren. Der Verweis steht jetzt in der Zeile des Hofstands.

Die Proben belegen Aufbau und Regeln, nicht den Eindruck der Oberfläche. Spielmenü, Hofbuch, Handel und Lieferungen wurden zusätzlich in der OpenGL-Softwaredarstellung bei 1600 × 900 angesehen. Diese Sichtung ist nicht Teil des Protokolls und belegt keine Bildqualität. Dicht blieben das Fenster Personal → Team, das ein [späterer Lauf](#personalfenster-mit-bereichen-unter-linux) ordnet, und lange erklärende Absätze in einzelnen Fenstern. Windows, eine echte Grafikkarte, 4K, Controller und die persönliche Probe stehen aus: Findet ein Spieler Hof durchsuchen, Regenstation und den Tonschalter an ihrem Ort?

## Personalfenster mit Bereichen unter Linux

Die [zusätzliche Prüfung](Tests31/Personalordnung-Linux.txt) gehört zum Linux-Spielcode f8f47a6 im [Prüfstand](../Hofgarten/Pruefstand.json), dem siebenunddreißigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 281 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 178 und alle 142 Hilfeziele, frisch übersetzt.

Auf der Seite **Team** des Personalfensters zeigt die rechte Spalte einen Bereich zur Zeit: **Schicht** mit Beginn, Dauer, Buchung und Überstunde, **Zuständigkeit** mit dem Schalter Selbstständig, den Aufgabenfeldern und der Übergabe, **Lohn und Entwicklung** mit Lohn, Prämie, Fortbildung, Spezialisierung und Kündigung. Vorher standen dort bis zu 31 Schaltflächen auf einmal. **Handel**, **Arbeitsplan** und **Zeigen** sind leise Verweise statt Platten. Die Personalprobe wechselt die Bereiche selbst und findet unter Schicht keine Handlung der Zuständigkeit und umgekehrt. Einstellung, Schicht, Stallarbeit, Aussaat, Übergabe, Fortbildung, Kündigung, Vorarbeit, Miras feste Tage und Vertretung laufen wie zuvor durch. Die Formatprüfung sieht alle drei Bereiche in drei Bildformaten mit je drei Skalierungen.

Die Proben belegen Aufbau und Regeln, nicht den Eindruck der Oberfläche. Die drei Bereiche wurden zusätzlich in der OpenGL-Softwaredarstellung bei 1600 × 900 angesehen. Diese Sichtung ist nicht Teil des Protokolls und belegt keine Bildqualität. Windows, eine echte Grafikkarte, 4K, Controller und die persönliche Probe stehen aus: Findet ein Spieler Lohn und Kündigung unter **Lohn und Entwicklung**?

## Ruhige Fenster in Handel, Grafik und Hofatlas unter Linux

Die [zusätzliche Prüfung](Tests31/Fensterordnung-Linux.txt) gehört zum Linux-Spielcode 839d94a im [Prüfstand](../Hofgarten/Pruefstand.json), dem einundvierzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 282 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 180 und alle 142 Hilfeziele, frisch übersetzt.

Gemessen wurden vorher alle Ansichten der Schaltflächenprobe bei 1600 × 900. Am meisten Platten trugen der **Handel** mit 14, **Bild und Leistung** mit 14 je Seite und die **Wirkungsketten** mit 12 bis 13. Jetzt ist das Saatgut im Handel eine Liste: Eine Zeile öffnet den Fachmarkt, der Preis steht rechts. Der gekaufte große Korb, die Schubkarre und das abgeholte Saatgeschenk stehen als Zeile da, **Lieferungen** ist ein Verweis. In Bild und Leistung erscheint **Standard** nur an Werten, die vom gewählten Profil abweichen. Einträge im **Hofatlas** und die Glieder einer Wirkungskette sind ruhige Karten. Querverweise im Hofatlas, Dorfhandel, Schnellbestellung und die Häuser am Dorfplatz, **Ansehen**, **Bewässerung**, **Reife anzeigen** und **Personal** in der Hofübersicht, **Wohnort zeigen** in den Lieferungen, der Rückweg **Handel & Vorräte** im Fachmarkt sowie Hofbuch, Dorfhandel, Handel und Wirkungskette im **Talboten** sind Verweise. Im Talboten bleibt der Vorschlag des Hofrats die einzige Platte.

`OK RUHIGE FENSTER` prüft im Client das Saatgut als Zeilen, Lieferungen als Verweis, Geschenk und Korb nach dem Kauf ohne Platte, den Rückweg aus dem Fachmarkt, die Wege der Hofübersicht und des Talboten als Verweise, im Talboten nur den Vorschlag des Hofrats als Platte, je Bildseite so viele Rücksetzer wie geänderte Werte sowie Hofatlas-Einträge, Querverweise und Kettenglieder ohne Platte. Die Proben belegen Aufbau und Regeln, nicht den Eindruck der Oberfläche. Handel, Bild und Leistung, Hofatlas und Wirkungskette wurden zusätzlich in der OpenGL-Softwaredarstellung bei 1600 × 900 angesehen. Diese Sichtung ist nicht Teil des Protokolls und belegt keine Bildqualität. Windows, eine echte Grafikkarte, 4K, Controller und die persönliche Probe stehen aus: Findet ein Spieler den Kauf von Saatgut über die Zeile?

## Ruhiger Inspektor unter Linux

Die [jüngste Prüfung](Tests31/Inspektorordnung-Linux.txt) gehört zum Linux-Spielcode 367aadf im [Prüfstand](../Hofgarten/Pruefstand.json), dem sechsundvierzigsten Lauf nach der Freigabe 1.0.0.0. Die zweite Zeile des Protokolls nennt den Commit. Das Protokoll enthält den vollständigen Kernlauf mit 285 Erfolgsmeldungen, den vollständigen Clientlauf ohne Bildausgabe mit 183 und alle 142 Hilfeziele, frisch übersetzt.

Nach den ruhigen Fenstern blieb der Inspektor am dichtesten: Im Dorfmarkt standen acht Platten, darunter **Folgen** für jede Person der Liste. Jetzt stehen **Folgen** und **Kamera zentrieren** ohne Platte da, weil sie nur die Kamera lenken. **Wasserbuch** und **Wasserlieferung** am Brunnen, **Auslauf ansehen** am Hühnerstall, **Küche ansehen** in der Einkochküche und **Zum Dorfplatz** am Haus einer Person sind Verweise. Im Dorfmarkt bleiben drei Platten: Waren anbieten, Markt besuchen und der Weg zum Dorfsee.

`OK RUHIGE FENSTER` prüft dazu im Client Folgen und Zentrieren im Dorfmarkt ohne Platte, die Zahl der Platten dort sowie Wasserbuch, Wasserlieferung und Auslauf als Verweise. Die Proben belegen Aufbau und Regeln, nicht den Eindruck der Oberfläche. Dorfmarkt und Brunnen wurden zusätzlich in der OpenGL-Softwaredarstellung bei 1600 × 900 angesehen. Diese Sichtung ist nicht Teil des Protokolls und belegt keine Bildqualität. Windows, eine echte Grafikkarte, 4K, Controller und die persönliche Probe stehen aus: Findet ein Spieler **Folgen** in der Liste ohne Platte?

## Paket und Spielablauf unter Windows vor der Windkarte

Der gezielte Export mit Godot 4.5.1 .NET aus einem frischen Checkout ergab ein [bytegleich geprüftes Archiv](Tests31/Windows-Archiv.txt). Die [entpackte EXE](Tests31/Windows-Start.txt) startete mit eigener Laufzeit, setzte den Marktauftrag genau einmal fort und lud die beiden Referenzstände aus 0.2.0.29. Die [Clientprobe](Tests31/Spielablauf-Windows.txt) deckt sechs Grafikprofile, 30 Einstellungen, alle vier Grasstufen, Mähstopp und die 20 Blender-Formen ab. Die [Kernprobe](Tests31/Build-und-Spieltests.txt) lief mit demselben Spielkern vor den abschließenden Darstellungsänderungen.

Im [Schaugarten](Tests31/Schaugarten.txt) und auf dem eigenen Hof wurden unter anderem Abbruch, Teilgabe, Vorrat und Wiederaufnahme [im Spiel](Tests31/Natur/Spiel.txt) geprüft. Der [lokale Prüfdienst](Tests31/Natur/Kern.txt) deckt Ausfälle der Beratung ab. Ein echtes Sprachmodell war nicht installiert.

## Hofansicht und Grafik unter Windows vor der Windkarte

Die [Oberflächenprobe](Tests31/Hofansicht.txt) erfasste Full HD, QHD, Ultrawide und 4K. Nach der Ergänzung des Gießvergleichs erreichte der Test mit der entpackten EXE bei 3440 × 1440 alle 404 Ziele. Die Sichtprüfung umfasste das Hauptbild, Schaugarten und eigenen Hof. Eine vollständige visuelle Abnahme aller Dialoge und Eingabegeräte bleibt offen.

[Compatibility](Tests31/Grafik-Windows.txt) und [Vulkan Mobile](Tests31/Natur/Mobile.txt) durchliefen die Detailprüfung. Der [Kurzvergleich](Tests31/Natur/Paar.txt) auf der RTX 3060 Laptop mit 1920 × 1080 und Profil Mittel nutzt dieselben sechs Kameras und Zustände wie 0.2.0.30. Bei zwölf Bildern je Kamera lag das Mittel bei 6,0 statt 6,6 ms, das 95. Perzentil bei 8,5 statt 8,6 ms. Der Spitzenwert des Prozessspeichers stieg von 777 auf 818 MiB. Diese Stichprobe belegt keine allgemeine Leistungssteigerung.

Die Langzeitprobe zum Bewuchs, die ältere Kernprobe und die [lange Messreihe](Tests31/Messung/Vergleich.txt) sind als historische Belege gekennzeichnet. Die vollständige Freigabeprüfung für 0.2.0.31 steht aus. Öffentlich verfügbar bleibt [0.2.0.30](https://github.com/themakina/Bloom-Prosper/releases/tag/release-0.2.0.30).
