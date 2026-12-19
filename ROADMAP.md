# Weiterentwicklung von Bloom & Prosper

[Startseite](README.md) · [Was ist bereits spielbar?](docs/Weitental2/SPIELTIPPS.md) · [Veröffentlichte Änderungen](CHANGELOG.md)

Wer eine Aufgabe übernimmt, findet im [Einstieg für die Entwicklung](docs/Entwicklung/Einstieg.md) die zuständigen Dateien und Prüfwege. Die [technischen Risiken](TECHNICAL_DEBT.md) halten offene Abnahmen und Grenzen der automatischen Prüfungen fest.

## Was kann ich schon spielen?

Die Tabelle beschreibt den Entwicklungsstand. Der [Änderungsverlauf](CHANGELOG.md) trennt ihn von der [Windows-Version zum Herunterladen](https://github.com/themakina/Bloom-Prosper/releases/latest). Die [Prüfberichte](docs/Hofgarten/Pruefbericht.md) nennen die jeweils verwendete Plattform.

| Thema | Im Spiel ausprobierbar | Nächster offener Schritt |
|---|---|---|
| Aufträge und Geld · BP-115.03, BP-066.07 | Gießarbeit abgeben, Abholbeleg und festen Vertragspreis nach dem Laden prüfen | Weitere gleichzeitige Aufträge und Teilübergaben absichern |
| Verträge und Ernte · BP-066.06, BP-066.10, BP-106.02 | Eine bis vier Abholungen wählen, bei mehreren den Abstand von einem bis sieben Tagen einstellen und vor der Zusage die erste gefährdete Frist erkennen. Im Kalender Platzbedarf, Wassermangel und Frost prüfen | Mehrere Verträge zusammen planen, weitere Laufzeiten und Preisbindungen prüfen |
| Verkauf und Bilanz · BP-066.05, BP-071.09 | Standkosten, Dorfmarkt und Warenkorb nachrechnen, kleinere Mengen liefern, Eigenkapitalquote und Verderb prüfen | Weitere Preiswege erklären, Ergebnisse je Arbeitsstunde und Fläche vergleichen |
| Personal und Regeln · BP-024, BP-025, BP-079 | Mit knapper Wassermenge eine Teilrunde freigeben, Frostschutz bis zum Tagesbudget wählen | Zuständigkeiten und Gebiete mit Fristen verknüpfen, Rückwege bei Dienstende prüfen |
| Bedienung und Hilfe · BP-131 bis BP-142 | Nach dem Saatkauf zur Fläche zurückkehren, Pflege im Mischbeet über drei Zugänge auslösen | Rückwege und große Schrift in weiteren Fenstern prüfen, persönliche Bedienproben durchführen |
| Saatgut und Fachmarkt · BP-035, BP-065 | Saatgutnamen im Hofatlas suchen, zur Grundkultur wechseln und sieben zusätzliche Werkzeuge einsetzen, Nachschub und Bedarf einzelner Teilflächen prüfen | Weitere Sorten und Baustoffe erst mit eigener Funktion und messbarem Nutzen freischalten |
| Pflanzen und Umwelt · BP-032, BP-040 bis BP-047, BP-103 | Bodenfeuchte, Bodentemperatur und Regen prüfen, Trockenheit und Staunässe unterscheiden | Wasserschichten, Schadbilder und Wetterschutz am gleichen Standort vergleichen |
| Bloom Intelligence · BP-081 bis BP-084 | Geräteprofil mit sechs Fragen prüfen, Zeit für drei Gartenhilfen wählen und den Hof offline führen | [Modell im Windows-Paket](docs/Entwicklung/KI-Pruefungen.md) mit CPU und GPU messen, Empfehlung und tatsächlichen Nutzen vergleichen |
| Preise und Dorfleben · BP-066.08, BP-066.09, BP-086 | Haushaltswochen vom Gebot aus vergleichen. Nachbarhöfe treffen eigene Entscheidungen | Fixkosten und Sparen vertiefen, Preisstrategie vor wirksamer Modellwahl prüfen |
| Bauen und Freizeit · BP-018, BP-021, BP-047 | Gebäude und Gartenobjekte platzieren, eigene Holzwände einzeln lasieren und am gedeckten Gartentisch sitzen | Weitere Oberflächen, einzelne Terrassenmöbel und Probesitzen. Danach eigene Wände, Räume und Badebecken mit Wasserbilanz |
| [Hofleben](docs/Entwicklung/Hofleben.md) · BP-055 bis BP-059, BP-090 | Hunger, Durst und Müdigkeit im Hofalltag berücksichtigen | Freiwillige Wünsche und Stimmungen, Einladungen, Beziehungen, Familien und Hofübergabe ausarbeiten |
| Berufswahl · BP-035.04, BP-073, BP-074 | Eigene Blumen binden, auf den Tisch stellen oder am Hofstand verkaufen | Verpackung und Vorlagen ergänzen. Die 18 Berufsprofile bleiben geplant |
| Leistung und Langzeitspiel · BP-117, BP-141 | Grafikeinstellungen wählen und vorhandene Höfe weiterführen | Große Höfe im direkten Vergleich messen, den Langzeitlauf mit aktiven Betrieben und die höchsten Grafikstufen auf geeigneter Hardware prüfen |

Die [Teilfunktionen mit Abnahmekriterien](docs/Hofgarten/Funktionen.psv) bleiben maßgeblich. Karten im Katalog, vorbereitete Modellzugänge und Berufsprofile allein schalten keine Aktion frei.

## Welche Arbeiten hängen voneinander ab?

Die [Teilfunktionen](docs/Hofgarten/Funktionen.psv) enthalten die offenen Abnahmen. Die [zehn priorisierten Spielproben](docs/Hofgarten/Prioritaeten.psv) und die Fachprioritäten bleiben bestehen. Die folgenden Abhängigkeiten gelten auch für Vorschläge von Bloom Intelligence.

| Bereich | Voraussetzung und nächste Entscheidung |
|---|---|
| P0 · Preise und Belegung | Nach [Szenario I](ARCHITECTURE.md#wie-bleiben-preis-und-bestand-konsistent) bleiben für BP-115.03 und BP-066.07 weitere Belegungskonflikte sowie historische Preisgrundlagen zu prüfen. Erst nach abgeglichener Versorgung und geschützten Preiszusagen folgen Anbieterstrategien in BP-066.08 und danach eine begrenzte Modellwahl in BP-081.04. |
| Lieferungen und Hofplanung | BP-066.06 und BP-106.02 zeigen vier Fristen, die erste offene Lücke und das heutige Gießrisiko je Woche. Der Abholtag vergleicht Ernte, Weg und Entladen mit der verfügbaren Zeit. Der kommende Nachtfrost wird geprüft. Für BP-066.10 bleiben späteres Wetter, die künftige Arbeitszeit und abweichende Intervalle zu beurteilen. Ernteplan, Lager, Arbeitskarte und Kasse verwenden dieselben freien Mengen. BP-106.02, BP-091.07 und BP-071.09 trennen Erwartung, Zusage und Buchung. |
| Personal und Regeln | BP-024.08, BP-025.13 und BP-079.02 berücksichtigen dieselben Fristen, Wege, Qualifikationen und Reservierungen. Die Freigabe prüft den Hof erneut. Ein abgelehnter Vorschlag blockiert keine Mittel. |
| Hilfe und Garten | Den ersten Verkauf, teilweise gesperrte Pinselstriche und die Rückkehr zum ausgewählten Beet mit BP-136.07, BP-136.08 und BP-134.01 prüfen. Beratung in BP-032.13 und BP-091.04–05 braucht belastbare Messwerte und ausführbare Maßnahmen. |
| Lokale KI | Nach dem [Gerätebenchmark](docs/Entwicklung/KI-Pruefungen.md#benchmark-im-gerätefenster) unter Windows mit CPU und GPU [Modellantworten je Gartenhilfe messen](docs/Entwicklung/KI-Pruefungen.md#wie-oft-erreicht-ein-modellvorschlag-das-spiel-rechtzeitig). BP-082.03 schützt Budgets und Einmalfreigaben. BP-080.04 und BP-091.08 vergleichen erwartete und tatsächliche Wirkung. Jede Fachfunktion bleibt ohne Modell spielbar. |
| Welt und Langzeitbetrieb | Nach der [Ausbauprobe](GAME_BALANCE.md#wie-viel-kann-das-dorf-abnehmen) die Wirkung von Teilverkäufen, Wetter und Haushaltsbudgets getrennt messen. BP-083.05 trennt Wissen je Person. Vor dem Lastvergleich mehrerer Betriebe in BP-117.07 zuerst einen Betrieb in BP-086.03 über mehrere Jahre bilanzieren. |

Die [vier Ideen für neue Modellwege](docs/Entwicklung/KI-Pruefungen.md#welche-ideen-brauchen-noch-eine-entscheidung) bleiben Vorschläge. Eine vorhandene Modulzuordnung belegt keine Modellentscheidung. Persönliche Bedienproben und echte Hardwaremessungen bleiben gesonderte Abnahmen.

### Wie kommen Haus und Hofleben dazu?

Die [Lebenssimulation](docs/Entwicklung/Hofleben.md#lebenssimulation) ergänzt bestehende Pläne unter anderem für Tiere, Floristik und Energie. Café, Ferienwohnung und Fotoexport bleiben geplant. Die erste gemeinsame Probe verbindet Schnittblumen mit Haltbarkeit und Absatz.

Die [Planung für Haus und Hofleben](docs/Entwicklung/Hofleben.md) ergänzt die bestehenden Themen. Sie verschiebt keine der zehn priorisierten Proben. Innerhalb des Baupakets zuerst die vorhandene Terrasse samt Pause aus alten Höfen übernehmen. Danach zwei Stühle unabhängig gestalten, verschieben und benutzen. Die Folgepakete prüfen Wände, Räume und Möbel sowie Badebecken mit eigener Wasserbilanz. Private Besuche und Generationen bleiben freiwillige Vorschläge und setzen geklärte Zugänge, Haushaltsrechte und Bestandsübernahme voraus.

Ultra+ darf auf leistungsfähigen Rechnern mehr Speicher und Rechenzeit für sichtbar bessere Darstellung nutzen. BP-101.04 und BP-117.06 prüfen die Bildzeiten und den Speicherverbrauch bei identischer Simulation. Das Geräteprofil für die lokale KI wird getrennt beurteilt.

Die [18 Berufsprofile](docs/Entwicklung/Hofleben.md#selbstständig-arbeiten-und-aufgaben-teilen) bleiben Planung. Ein selbst gebundener Strauß lässt sich bereits am eigenen Hofstand verkaufen. Die nächsten Schritte sind unterschiedliche Stiellängen, Verpackung und Vorlagen. Dann folgen die Bestellung zum Hochzeitstag, der Vergleich mit einer Topfpflanze und einem Gartenpflegeauftrag sowie der Dreijahresvergleich von Stand, Laden und Mischbetrieb. Einzelaufträge, Nebenberuf und der Betrieb durch Angestellte verwenden dieselben Schichten und Buchungen. Die P0-Arbeit und die zehn priorisierten Spielproben behalten ihre Reihenfolge.

## In welcher Reihenfolge wird der Hof weiterentwickelt?

Zuerst werden die [teilweise spielbaren Funktionen](Anforderungsregister.html) in diesen Bereichen weitergeführt. Die Beispiele zeigen, woran sich die nächste Verbesserung im Spiel prüfen lässt.

| Reihenfolge | Bereich | Nächste Probe |
|---|---|---|
| 1 | Freies Bauen und Gestalten | Zwei Stände nebeneinanderstellen, einen Weg an der Wand entlangziehen und die Kreuzung umbauen. BP-015.01 und BP-021.02 |
| 2 | Bedienung und Hilfe | Am gewählten Objekt erkennen, welches Material fehlt, wie lange der Umbau dauert und was er kostet. BP-131.01 und BP-134.01 |
| 3 | Pflanzenwelt | Geschädigte Blätter auch bei niedriger Grafik erkennen und eine passende Pflege wählen. BP-032.07 und BP-032.12 |
| 4 | Natur | Die Ausbreitung von Wildblumen nach der Mahd und an feuchten Stellen verfolgen. BP-046.04 |
| 5 | Leben im Tal | Die Nachfrage einzelner Haushalte und die Anbauentscheidung eines Nachbarbetriebs über mehrere Tage vergleichen. BP-066.03 und BP-086.01 |
| 6 | Wirtschaft | Bei einem Verkauf sehen, welche Kosten und Zuschläge den Preis verändern. BP-066.05 |
| 7 | Personal | Nach einer Schicht den Lohn je Produkt und die übrige bezahlte Zeit nachvollziehen. BP-071.06 |
| 8 | Grafik | Bei der Gartenarbeit Hände am Werkzeug und den Stand der Figur mit schwerer Last am Hang prüfen. BP-102.01 und BP-102.02 |

## Vom trockenen Beet bis zur Abrechnung

Mit dem [Kochplan](docs/Weitental2/SPIELTIPPS.md#reichen-die-äpfel-für-mus-und-saft) auf main lassen sich drei Rezepte vor dem Verbrauch vergleichen. Als Nächstes Zutaten aus mehreren kleinen Ernten, Abholtermine und Verkaufspreise über ein Hofjahr beobachten.

Seit 1.0.0.0 kannst du [Personal einstellen](docs/Weitental2/SPIELTIPPS.md#personal-einstellen-und-einplanen), das im Dienst gießt, jätet und erntet. **Seit 1.1.0.0** versorgen Angestellte mit Tierpflege auch die [Hühnerställe](docs/Weitental2/SPIELTIPPS.md#stallarbeit-abgeben) und übernehmen deine [geplante Aussaat](docs/Weitental2/SPIELTIPPS.md#aussaat-übergeben). Wer die [Tagesplanung](docs/Weitental2/SPIELTIPPS.md#tagesplanung-abgeben) führt, verteilt deine geplanten Aufträge zu Schichtbeginn. Mira bucht der Hof auf Wunsch an [festen Tagen](docs/Weitental2/SPIELTIPPS.md#mira-an-festen-tagen). Fällt jemand aus, schlägt das Fenster Personal eine [Vertretung](docs/Weitental2/SPIELTIPPS.md#vertretung-bei-ausfall) vor. Unter **Vorrang** legst du fest, welche [Arbeit zuerst](docs/Weitental2/SPIELTIPPS.md#vorrang-der-arbeit) dran ist. Als Nächstes sollen sie Verkauf und Lieferfahrten übernehmen. Mira soll dann einen Vertrag wie alle anderen bekommen. [Offene Übergaben](TECHNICAL_DEBT.md#welche-übergaben-sind-noch-offen)

## Nächste Ziele für Grafik und Spielgefühl

Die [freien Wegenden](docs/Weitental2/SPIELTIPPS.md#wie-baue-ich-einen-weg-ohne-raster) an Kreuzungen und Hofeinfahrten verbinden. Als Nächstes sollen sich mehrere Wegstücke innerhalb eines Meters ergänzen und beim Rückbau getrennt auswählen lassen. Die bisherigen Vorlagen und deren Preise dabei erhalten.

Die [Wurzelringe](docs/Weitental2/SPIELTIPPS.md#wie-viel-platz-brauchen-die-wurzeln) in einem großen, schmalen Pinselbeet und an der Grenze zweier Kulturen ausprobieren. Lässt sich der gestrichelte Nachbarring auch am Rand gut erkennen? Kann man den Mindestabstand und den Platzbedarf bei Reife beim ersten Versuch unterscheiden?

Den [Ernteplan](docs/Weitental2/SPIELTIPPS.md#wann-kann-ich-welches-beet-ernten) während einer Trockenperiode mit den tatsächlichen Ernten vergleichen. Anschließend die Lagerbelegung und Nachfrage für diese Tage prüfen.

Den [Flug an Blüten](docs/Weitental2/SPIELTIPPS.md#was-trägt-der-wind-mit-sich) bei tiefer Kamera neben Dachüberständen und einzelnen Zierteilen sichten.

Den [Bauvergleich](docs/Weitental2/SPIELTIPPS.md#lohnt-sich-der-eigenbau) mit knapper Hofkasse spielen. Anschließend die tatsächlich gewählte Transportart mit Wegzeit und Kosten vor dem Einkauf ausweisen.

Bei [einzelnen Pflanzplätzen](docs/Weitental2/SPIELTIPPS.md#wie-kann-ich-eine-einzelne-pflanze-versetzen) auf main nun Schatten und Boden unter einer versetzten Pflanze aus Arbeitsabstand prüfen. Bei dichtem Bewuchs den Weg vom gewählten Punkt im Bestand zurück in die Spielwelt beobachten.

[Gestalten im Garten](docs/Weitental2/GESTALTUNG.md) · Freie Striche und Blühsaum auf main sind der erste Schritt. Kreiswege und die freie Lage drehbarer Objekte sind auf main. Auch Wildbienen reagieren auf den [Blühsaum](docs/Weitental2/SPIELTIPPS.md#wie-helfe-ich-den-wildbienen). Anschlüsse in engen Gärten und die Entwicklung der Nistplätze über mehrere Jahre prüfen.

Der [Sommergarten](docs/Weitental2/SPIELTIPPS.md#den-sommergarten-erkunden) ist spielbar. Es gibt vier Wuchsvarianten je Beetkultur. Im Schaugarten lassen sich Wiese und Beet unter Glas nach Regen direkt vergleichen. Im Freiland stehen alle drei Leitkulturen erntereif im Blickfeld.

1. **Formen und Maßstab.** Kopfsalat, Kürbis und Tomate aus normaler Kamerahöhe und nach erneutem Laden beurteilen. Aus Arbeitsabstand Möhren und Radieschen am Laub unterscheiden. Bei Tomaten und Erdbeeren die Fruchtstiele und den Wechsel in die Fernansicht prüfen. Danach Hülsenfrüchte, Geräte und Gebäude vergleichen.
2. **Oberflächen und Licht.** Den Morgendunst über dem Gras und das Blattlicht unter Glas aus der normalen Kamera beurteilen. Nach dem Gießen auf den Rand der feuchten Furche, Abdrücke im Pflaster und die Schatten an der Tür achten. Im Gegenlicht Dachpfannen, Fenster und Spiegelbild am Teich prüfen.
3. **Veränderung im Spiel.** Die [Windkarte auf main](docs/Weitental2/SPIELTIPPS.md#wo-steht-ein-beet-windgeschützt) zeigt die örtliche Strömung mit Düsen und Wirbeln. Gras, Blätter und Zweige folgen ihr. Jede Kultur schwingt auf ihre Art, und mit der Regel Sturm legen starke Böen hohe Pflanzen um. Staub und Laub folgen ihr ebenfalls ([Seit 1.1.0.0](docs/Weitental2/SPIELTIPPS.md#was-trägt-der-wind-mit-sich)). Der Boden trocknet je nach Ort verschieden schnell ab, die Standortkarte zeigt es als Ebene Feuchte ([Seit 1.1.0.0](docs/Weitental2/SPIELTIPPS.md#wo-trocknet-der-boden-zuerst)). Im nächsten Schritt soll sich das Wetter örtlich entwickeln. Die Bewegung in der gesamten Spielwelt unter Windows abgleichen. Pflege und Jahreszeit sollen am Wuchs erkennbar sein. Nach dem Laden sollen Pflanzen wiedererkennbar bleiben.
4. **Materialabdeckung.** Die [Übersicht je Objektgruppe](docs/Weitental2/GRAFIK.md#poly-haven-in-der-spielwelt) führt durch die offenen Arbeiten. Eigene Blattaufnahmen für weitere Kulturen, bessere Übergänge am Stammfuß, feinere Hände und Stofffalten sowie die Sichtprüfung der Griffpunkte haben Vorrang. Beim Mähen bleiben Bergung und Heuernte offen.
5. **Tageslänge.** Seit 1.1.0.0 dauert ein wacher Tag bei 1× 17 statt 8,5 Minuten, Laufen und Arbeit bleiben gleich schnell. Prüfen, ob Spieler lieber mit 1× oder 2× spielen und ob Löhne und Tagesziele zur doppelten Arbeit je Spieltag passen.

Die 14 Handgriffe des Inspektors und der Vliesvorschlag bei Frost sind im Client geprüft. Bei Pflanzenrat, Sitzplatzwahl und Morgenrunde die Bedienung mit und ohne eingerichtetes Modell vergleichen. Finden Spieler **Heute fortsetzen** nach einer Lieferung? Erkennen sie bei einem eingezäunten Sitzplatz den Weg zum Eingang und die Kosten vor dem Bau?

## Was lässt sich in der Welt direkt bedienen?

Seit 1.0.0.0 zeigt ein [Rechtsklick auf ein eigenes Objekt](docs/Weitental2/SPIELTIPPS.md#handgriffe-am-objekt) alle Handgriffe mit Dauer, Weg und Sperrgrund. Marken und Figuren lassen sich anklicken, und auf der Terrasse macht die Figur Pause. Als Nächstes sollen Lüftung und Tür des Gewächshauses, Tore und einzelne Möbel eigene Handgriffe erhalten. Geplante Arbeiten sollen am Objekt selbst zu sehen sein, bevor die Figur dort ankommt.

## Wie kann das Dorf lebendiger werden?

Heute kannst du [Pflegerunden und Tagesziele planen](docs/Weitental2/SPIELTIPPS.md#den-tag-planen) und am Hofstand verhandeln. Das geht auch ohne Sprachmodell. Seit 1.0.0.0 kaufen die Haushalte zusätzlich im Fachmarkt ein. Sie gehen sichtbar durch die Halle, stellen sich an der Kasse an und bezahlen aus ihrem Einkaufsetat. Das Pflanzensortiment folgt der Jahreszeit. Nachschub braucht je nach Lieferant einen bis drei Tage, Schnee und Lieferengpässe verzögern ihn. Seit 1.1.0.0 halten die Lieferanten Angebotstage, räumen vor dem Sortimentswechsel und nehmen Vorbestellungen für größere Mengen an. Der Fachmarkt nimmt unbenutzte Ware gegen Beleg zurück. Weitere Verpackungsgrößen und Reklamationen bleiben offen. Seit 1.0.0.0 fragt das Dorf auf Wunsch jeden Morgen eine Ware besonders nach, und [drei Nachbarbetriebe](docs/Weitental2/SPIELTIPPS.md#den-tag-planen) liefern eigene Kulturen an den Regionalmarkt. Diese Betriebe haben noch keinen Ort auf der Karte und kein eigenes Kapital. Weitere Ziele sind längerfristige Pläne für die Haushalte, mehr jahreszeitliche Anlässe und Nachbarbetriebe, die investieren und um Kunden werben.

## Was hält einen Hof auf lange Sicht spannend?

Seit 1.0.0.0 führt das Hofbuch eine [Hofchronik](docs/Weitental2/SPIELTIPPS.md#hofchronik-ansehen-und-stammkunden) mit 82 Auszeichnungen, Ansehen in sechs Rängen, Jahresseiten und Hofrekorden. Haushalte werden über ihre Einkaufstage zu Stammkunden und zahlen dann etwas mehr. Am letzten Tag jeder Jahreszeit bewertet die [Dorfschau](docs/Weitental2/SPIELTIPPS.md#dorfschau-und-schausiegel) je Schauklasse ein Stück aus deinem Lager. Eine Medaille gilt ein Hofjahr lang als Schausiegel und hebt die Preise für dieses Erzeugnis leicht. Als Nächstes sind größere Gemeinschaftsvorhaben im Dorf und Wetterereignisse mit Vorsorge geplant. Auf der Dorfschau sollen später auch Mitbewerber aus dem Dorf antreten. Auf main tragen Züchtung und Personal ihre Erfolge bereits in dieselbe Chronik ein, mit elf weiteren Wertungen und einem siebten Rang. Die Ernte einer eigenen Hofsorte zählt dort auf der Dorfschau wie eine benannte Sorte. Ebenfalls auf main richtet sich ein Hof mit [Schwerpunkten](docs/Weitental2/SPIELTIPPS.md#schwerpunkte-des-hofs) auf Schauklassen aus, in denen er eine Medaille gewonnen hat. Die Plätze öffnen sich mit dem Rang, und Haushalte zahlen für die Ware dieser Klassen etwas mehr. Erfüllte Lieferverträge sollen folgen, sobald es sie gibt. Gemeinschaftsvorhaben, Wetterereignisse und Mitbewerber sind noch nicht spielbar.

Seit 1.0.0.0 lassen sich aus Erbse und Buschbohne [eigene Sorten züchten](docs/Weitental2/SPIELTIPPS.md#wie-züchte-ich-eine-eigene-sorte): mit Saatposten, Kreuzung am Blühtag, Stammbaum und Sortenname. Seit 1.1.0.0: Robuste Linien zählen in Trockenperioden weniger Stresstage, werden später befallen und stehen fester im Wind, und der Beetvergleich zeigt mit der Frage „Sorte“, ob die eigene Linie mehr bringt als Handelssaat. Freie eigene Saatposten lassen sich verwerfen, ohne den Stammbaum zu verlieren. Die Auslese behält je nach Hofrang den besten von drei bis fünf Nachkommen, und der Geschmack eigener Linien zählt auf der Dorfrunde im Preis. Linien, Kreuzungen und Hofsorten zählen dort auch als Wertungen der Hofchronik. Als Nächstes soll der Geschmack auch am Stand und auf dem Markt zählen und die Wünsche der Haushalte beeinflussen. Danach folgen weitere Kulturen und der Tausch eigener Sorten im Dorf.

## Was verdient der Hof wirklich?

Seit 1.0.0.0 rechnet die [Betriebsrechnung im Hofbuch](docs/Weitental2/SPIELTIPPS.md#was-verdient-der-hof) aus den tatsächlichen Buchungen vor, was jedes Erzeugnis gekostet und eingebracht hat. Dazu kommen Ergebnisrechnung, Bilanz und Anlagen mit Abschreibung. Seit 1.1.0.0 ist die [Prognose](docs/Weitental2/SPIELTIPPS.md#was-verdient-der-hof) für Kasse und Ergebnis der nächsten sieben Tage, die sich jeden Abend mit dem tatsächlichen Verlauf vergleicht, und eine freiwillige [Ernteversicherung](docs/Weitental2/SPIELTIPPS.md#was-tun-wenn-es-lange-nicht-regnet), die belegten Trockenschaden an der Ernte erstattet. Die Ernteversicherung deckt in Entwicklung auf main auch Fäulnis aus Staunässe, ihr Beitrag dafür folgt Boden und Drainage. Ebenfalls in Entwicklung auf main sind freiwillige Regeln für die Betriebsaufgabe bei dauerhafter Zahlungsunfähigkeit und für Verschleiß und Wartung der Kühlzellen. Ohne diese Regeln bleibt der Hof wie bisher. Die Ernteversicherung soll später auch gegen Sturm und Lagerschäden absichern, sobald es dafür belegte Ereignisse gibt. Seit 1.1.0.0 ist außerdem das [Haushaltsbuch](docs/Weitental2/FRISCHE.md#warum-kauft-ein-haushalt-nichts), das Lohn, Ausgaben und Etat jedes Haushalts und die Nachfrage im Dorf je Ware zeigt. Seit 1.1.0.0 geht der Geschmack eigener Sorten in den Preis ein, und ein [Liefervertrag](docs/Weitental2/SPIELTIPPS.md#im-dorf-handeln) sichert vier Wochen lang eine feste Menge zum festen Preis. Danach sollen Nachbarbetriebe um Kunden und Preise konkurrieren und Lieferverträge auch mit Haushalten, Hotels und Handel möglich werden. Das ist noch nicht spielbar.

## Welche Wirkungsketten kommen als Nächstes?

Seit 1.0.0.0 löst eine [Trockenperiode](docs/Weitental2/SPIELTIPPS.md#was-tun-wenn-es-lange-nicht-regnet) eine Kette aus zwölf Gliedern aus, vom sinkenden Brunnen über Ernte und Preise bis zu den Geschäftsbeziehungen. Seit 1.1.0.0 kommen [Dauerregen](docs/Weitental2/SPIELTIPPS.md#was-tun-wenn-es-tagelang-regnet) und [Spätfrost](docs/Weitental2/SPIELTIPPS.md#was-tun-bei-frost-im-frühling) hinzu. Dauerregen staut Wasser in schweren Böden, lässt Kulturen faulen und verknappt verderbliche Ware. Spätfrost erfriert junge Kulturen und Apfelblüten in klaren Frühlingsnächten, Vlies schützt die Beete. Alle drei Ketten stehen im selben Fenster des Hofbuchs und teilen sich Knappheit, Preise und das Vertrauen der Haushalte. Als Nächstes sollen weitere Auslöser dieselbe Darstellung nutzen:

1. **Hitze und Starkregen.** Seit 1.1.0.0 zeigt eine erste [Hitzekette](docs/Weitental2/SPIELTIPPS.md#was-tun-bei-hitze-im-sommer) heiße Tage, Hitzewellen, Verdunstung, Bodenfeuchte, Wasserbedarf und Hitzelast aus dem laufenden Spiel. An heißen Tagen brauchen Kühlzellen je Grad über 25 °C 5 % mehr Strom, die Kette zeigt den Zuschlag. Es fehlen Sonnenbrand an Kulturen, Schutz unter Schattiernetz und Durst der Hühner. Frost nach warmen Tagen, wenn das Frühlingsklima stärker schwankt. Die [Starkregenkette](docs/Weitental2/SPIELTIPPS.md#was-tun-bei-starkregen-und-hagel) kündigt einen Gewitterguss nach heißen Tagen am Vortag an. Hagel hat einen eigenen Schaden, Hagelnetze schützen einzelne Freilandbeete, und die Hofpost meldet Guss, Hagel und den Beginn einer Hitzewelle. Ohne andere Wetterlage steht die Hitzewelle vorn im Talboten. Es fehlen eine eigene Regenmenge, Abschwemmung und sichtbares Wasser in Senken.
2. **Überangebot nach guten Ernten.** Fallende Preise, volle Lager und der Anreiz, einzukochen oder später zu verkaufen.
3. **Örtliche Unterschiede.** Wind, Sonne, Schatten und Gefälle sollen bestimmen, wie schnell ein einzelnes Beet austrocknet oder Wasser staut.
4. **Weitere Folgen der Nässe.** Aufgeweichte Wege, die das Tragen verlangsamen, und geerntete Ware, die bei feuchter Luft schneller verdirbt.

Offen bleibt bei beiden Ketten die persönliche Probe unter Windows: Versteht ein Spieler ohne Erklärung, warum der Brunnen weniger gibt oder ein Beet fault, und findet er Wasserlieferung und Drainage? Gemessen ist die Spielbalance über zwei Spieljahre: Ein täglich gepflegter Hof gewinnt mit **Mittel** und **Stark**, ein nachlässig geführter verliert bis zu 11,7 % seiner Kasse. Ob sich das für Spieler fair anfühlt, zeigt erst die persönliche Probe.

## Entwicklungsauftrag vom 17. Dezember 2026: Stand je Abschnitt

Einordnung nach dem Register mit S spielbar, T teilweise, K technische Grundlage und G geplant. Neu angelegt und geplant, jeweils mit Abnahmekriterium: 017.04, 024.07, 025.11 bis 025.13, 066.05, 066.06, 068.02, 079.01, 091.07, 094.07, 103.13 und 106.02. Davon sind 024.07, 066.06, 079.01, 091.07 und 106.02 inzwischen teilweise umgesetzt, 025.11 ist spielbar.

- **Spielspaß (3):** durch den dauerhaften Mechanik-Audit BP-121 und die Inhaltsziele BP-123 abgedeckt. Eine Bewertung je Mechanik fehlt.
- **Planungsmodus (4.1):** teilweise spielbar mit Entwurf vor Kauf und Bauvorschau (017.01 bis 017.03). Gespeicherte, abschnittsweise freigegebene Pläne sind geplant (017.04).
- **Zonen (4.2):** teilweise spielbar (BP-033). Zonen mit Zuständigen, Zeiten und Wasserbudget sind geplant (025.13).
- **Betriebsübersicht (4.3):** teilweise spielbar mit Heute am Hof (BP-136) und Betriebsrechnung (BP-071). Die Übersicht im Hofbuch zeigt neun Bereiche mit Stufe, Ursache und Sprung, zählt Aufträge in Arbeit, wartend und blockiert, nennt die Auslastung des Personals, die Nächte bis zur ersten Reife, eine gefährdete Vertragslieferung und den Verderb der Nacht und führt zum betroffenen Beet, zur betroffenen Person oder zum Liefervertrag (106.02, teilweise). Ein Ernteplan über mehrere Tage, Wirtschaftsrisiken über Kasse und Liefervertrag hinaus und das Hervorheben der einzelnen Bestellung im Lieferplan fehlen noch.
- **Personal (5):** teilweise spielbar (025.01 bis 025.11, ohne 025.07), mit Vertretung bei Ausfällen und Überstundenvorschlägen bei dringender Arbeit (025.11). Prioritäten gibt es für Arbeitsbereiche, einzelne Aufgaben und je Person (024.07, teilweise), Stufen für Zonen und Betriebsregeln fehlen noch. Mehr als drei Angestellte (025.12) sind geplant.
- **Automatisierung (6):** teilweise (079.01): Betriebsregeln für Feuchte, Saatvorrat, Ernte, Brunnen, Lager, Kasse, Ausfall im Team, Frost und fehlende Vertragsware melden sich als Hinweis mit Tageslimit und Verlauf. Für trockene Beete, reife Ernte, den Brunnen, fehlende Schichten und knappen Saatvorrat schlagen sie Gießen, Ernten, die Wasserlieferung, eine Vertretung oder Saat für die Einkaufsliste vor oder führen sie selbst aus, bis zu einem Kostenlimit je Tag. Bei Frost kann der Hof Vlies bis zum Tageslimit legen und für übrige Beete einen Vorschlag anzeigen. Ein volles Lager schlägt Einkochen oder Verkauf vor, wie es Abschnitt 6 als Beispiel nennt. Überholte Vorschläge entfallen. Zuständigkeit für Angestellte, Mengenlimit, Priorität und Abbruch fehlen noch.
- **Preise (7.1):** teilweise spielbar (066.01 bis 066.04). Die Aufschlüsselung für jeden Verkaufsweg ist geplant (066.05).
- **Konkurrenz (7.2):** teilweise spielbar (086.01), Wettbewerb um Kunden und Preise geplant (086.02).
- **Verträge (7.3):** teilweise spielbar (066.06, 066.10). Ein Liefervertrag umfasst eine bis vier Abholungen mit Terminprüfung, Strafe und Bonus. Bisherige Verträge behalten ihren Wochenabstand. Die Betriebsregeln melden fehlende Vertragsware, die Betriebsübersicht eine gefährdete Vertragslieferung.
- **Finanzen und Insolvenz (8):** teilweise spielbar (BP-069, BP-071, 072.01 bis 072.06, 007.02). Die Betriebsaufgabe (072.06) ist als freiwillige Regel in Entwicklung auf main, ebenso Verschleiß und Wartung der Kühlzellen (071.07). Verschleiß weiterer Geräte, Fahrzeuge und Gebäude ist geplant.
- **Logistik und Fachmarkt (9):** teilweise spielbar (BP-060 bis BP-065). Mietfahrzeuge (062.04) sind geplant, die Rückgabe im Fachmarkt (065.23) ist spielbar.
- **Pflanzen und Boden (10):** teilweise spielbar (BP-032, BP-040, BP-041, BP-046).
- **Wasser (11):** teilweise spielbar (BP-042, BP-043), die Salzbilanz ist technische Grundlage (043.03).
- **Züchtung (12):** teilweise spielbar (BP-038), zertifizierte Herkunft geplant (063.02).
- **Wetter (13):** Trockenheit, Dauerregen und Spätfrost sind spielbar (103.07, 103.09, 103.12), die Bodenfeuchte je Feld teilweise (103.11). Hitzewelle, Gewitterguss und Hagel nach Hitze sind als Ketten in Entwicklung auf main, ebenso Staunässe in Senken, Hagelnetze und die Warnung vor Guss, Hagel und Hitzewelle in der Hofpost; Wasser, das sichtbar in Mulden steht und Wiese und Wege überflutet, ist geplant (103.13).
- **Versorgung (14):** teilweise spielbar mit Kühlung (068.01) und Gewächshaus (045.01). Die Stromversorgung ist geplant (068.02).
- **Lokale KI (15):** spielbar oder technische Grundlage (BP-080 bis BP-083).
- **Bewohner (16):** teilweise spielbar (BP-056, BP-058, 066.02, 066.03, 094.03).
- **Ereignisse (17):** teilweise spielbar (BP-088), Risiko und Vorsorge geplant (BP-089).
- **Freischaltungen (18):** teilweise spielbar (094.01 bis 094.06, 038.10). Freischaltungen für alle Bereiche sind geplant (094.07).
- **Bedienung (19):** teilweise spielbar (BP-105, BP-106, BP-130 bis BP-142).
- **Ursachen (20):** teilweise spielbar mit Pflanzenrat und Wirkungsketten (091.02, 091.03, 091.06). Ursachen für Güte und Ertrag je Beet stehen im Hofbuch, aus derselben Rechnung wie Wachstum und Ernte (091.07, teilweise). Ursachen für Gewinn und Aufträge fehlen noch.
- **Spielmodi (21):** teilweise spielbar (007.01, 007.04), fachübergreifende Profile geplant (007.03).
- **Prüfung und Balancing (23, 24):** Die Logikprüfung im Kernlauf spielt KI aus, Modellausfall, Lieferengpass in der Dürre und einen Großhof mit drei Angestellten (115.02). Persönliche Spieltests fehlen und werden getrennt von automatischen Proben geführt.
- **Wartbarkeit (25):** in aktiver Entwicklung. Die Ruhezeit im Dorf folgt dem Bildanteil, ungeordnete Mengen werden sortiert gespeichert. Der Rest von BP-024.06 ist offen.

## Master-Auftrag Intelligente Spielwelt vom 17. Dezember 2026

Der Master-Auftrag (34 Abschnitte, 17.12. abends) ergänzt den Entwicklungsauftrag vom selben Tag. Teilstände sind schon vorhanden: Preisaufschlüsselung an der Haustür (066.05), Lieferverträge erste Stufe (066.06), Betriebsregeln (079.01), Vorrang (024.07), Vertretung (025.11), Ursachen je Beet (091.07), Betriebsübersicht (106.02), Wetterketten (103.07 bis 103.13), Entscheidungsprotokoll der lokalen KI (BP-081) und Nachbarbetriebe (086.01). Neu geplant, jeweils mit Abnahmekriterium in `docs/Hofgarten/Funktionen.psv` und KI-Stand in `KI.psv`:

| Priorität | Registerpunkt | Abschnitt | Zuständiger Bereich |
|---|---|---|---|
| P0 | 115.03 Integritätsregeln in der Logikprüfung, in Entwicklung: Verträge, Betriebsregeln und Versicherung im fünften Zufallshof, nach jedem Schritt Ware an genau einem Ort und Angestellte ohne unvereinbare Aufgaben. Personal, Gießkanne, Schubkarre und Arbeitsziele mit neun Gegenproben geprüft. Manuelle Zuteilung unabhängig von automatischer Zuständigkeit geprüft. Vorzeitiges Dienstende und Konkurrenz um eine Karre geprüft. Planmäßiges Schichtende, Einkauf und Dorfrunden geprüft. Szenario I prüft auch Rabatte, Reservierungen und Rückkäufe. Gießübergabe und gemeinsam beanspruchter Kompost geprüft. Weitere Arbeitsketten und Teilübergaben prüfen | 27, 28 I | Systemintegration (Master-Auftrag) |
| P0 | 066.07 Eine Preisrechnung für alle Absatzwege, in Entwicklung: Aufschlüsselung in gemeinsamer Form für Markt, Haustür, Dorfrunde mit mehreren Stücken, Hofstand, Nachbarverhandlung, Aufträge und Lieferverträge. Neue Anfragen und Verträge runden je Stück. Regionaler Angebotsfaktor eingeführt. Überlagerte Ausfälle mit Überangebot geprüft. Dorfanfragen prüfen die mögliche Preisgrundlage vor dem Laden. Fehlende historische Daten begrenzen den Nachweis | 4, 20.1 | Wirtschaft (Bloom Economy), Messprobe aus dem Master-Auftrag |
| P1 | 066.08 Preisstrategien und Preisversuche | 5.1 bis 5.3, 5.5 | Wirtschaft, danach lokale KI |
| P1 | 081.04 Preiswahl des lokalen Modells | 3.2, 5.4 | Lokale KI |
| P1 | 066.09 Haushalte mit Budget und Vorräten | 9 | Wirtschaft |
| P1 | 066.10 Lieferverträge vollständig | 10 | Wirtschaft |
| P1 | 065.24 Fachmarkt plant Einkauf und Sortiment | 6 | Wirtschaft (Fachmarkt) |
| P1 | 079.02 Betriebsregeln mit verknüpften Bedingungen | 12 | Gesamtsystem (Betriebsregeln) |
| P1 | 024.08 Aufgabenwahl nach Dringlichkeit, Weg und Risiko | 13 | Personal (Bloom Workforce) |
| P1 | 091.08 Warum-Fragen über den ganzen Betrieb | 20.1, 20.2 | Gesamtsystem (Übersicht, Ursachen) |
| P1 | 080.04 KI-Entscheidungen mit Gründen und Nachprüfung | 21 | Lokale KI |
| P1 | 082.03 Berechtigungsstufen je KI-Modul | 22 | Lokale KI |
| P1 | Wirtschaftliche Balance (GAME_BALANCE.md, `--balance`) | 11 | Balance (PR 84) |
| P2 | 086.03 Konkurrenzbetriebe mit eigenem Zustand | 7 | noch ohne Bereich, nach P1 |
| P2 | 083.05 Gedächtnis mit Gewicht und Verfall | 8 | Lokale KI |
| P2 | 071.09 Kennzahlen und Prognose in drei Szenarien | 11 | Wirtschaft |
| P2 | 062.05 Gebündelte Wege und Fahrten | 14 | Personal |
| P2 | 115.04 Schlanke Prüfung auf GitHub | 29 | Systemintegration |
| P1 | 094.08 Ausbauziele für das zweite Jahr und danach | 23, Lückenliste | Balance, danach Langzeitmotivation |
| P1 | 007.03 Spielprofile von Sandbox bis Experte | 24 | noch ohne Bereich |
| P2 | 065.25 Hofladen als Ausbau des Hofstands | 23, Lückenliste | Wirtschaft |
| P2 | 043.05 Wasserleitungen im zusammenhängenden Versorgungsnetz | 19 | Wetter und Infrastruktur |
| P2 | 034.06 Eigene Krone und Wuchsform je Obstart | Lückenliste | Vielfalt (Obstbäume), Grafik |
| P2 | 102.03 Modelle und Animationen für Hof- und Weidetiere | Lückenliste | Grafik (ruht), nach 052.02 |
| bereits geplant | 025.13 Zonen, 068.02 Strom, 063.02 Herkunft, 062.04 Mietfahrzeuge, 086.02 Wettbewerb, 094.07 Freischaltungen | 15, 19, 17, 14, 7, 23 | wie im Abschnitt davor |
| P3 | Produktionsketten, Boden- und Wasserqualität (BP-040, BP-041, BP-044, BP-046), Seltenheit und Herkunft (BP-038, BP-063), regionale Entwicklung | 16, 17, 19, 23 | eigene Pakete nach P2 |

**Lückenliste vom 17. Dezember abends.** Die Projektleitung hat die offenen Lücken aus Sicht des Projekts ins Register aufnehmen lassen. Schon geplant waren die lebendige Wirtschaft (066.07, 066.08, 081.04, 086.02, 086.03), Kunden mit Budget und Gedächtnis (066.09, 083.05), weitere Tiere und Tierprodukte (052.01 bis 052.03, 054.01, 048.02), weitere Ressourcen (034.05, 035.03 bis 035.05, 046.07, 115.05), der Betrieb mit Zonen, Fahrzeugen und Betriebsregeln (025.13, 062.04, 062.05, 079.02), Strom (068.02) und Gewächshausklima (045.01). Neu sind Ausbauziele ab dem zweiten Jahr (094.08) mit Hofladen (065.25), Wasserleitungen im zusammenhängenden Versorgungsnetz (043.05), eigene Kronen der Obstbäume (034.06) und Modelle der Tiere (102.03). Die Spielprofile von Sandbox bis Experte (007.03) nennen jetzt alle Stufen und Einstellungen. Der wichtigste offene Nachweis bleibt eine persönliche Spielprobe unter Windows.

Reihenfolge: P0 zuerst, weil Preisstrategien und die Preiswahl des Modells auf der einheitlichen Preisrechnung und den Integritätsproben aufbauen. Wetter wirkt in Preisen nur über Bestand und Ernte, nie als zweiter Knappheitsaufschlag. Gemeinsame Fachlogik hat genau einen Eigentümer: Preisrechnung, Haushalte, Verträge und Fachmarkt die Wirtschaft, Aufgabenwahl und Wege das Personal, Regeln und Ursachen das Gesamtsystem, Modellanbindung, Gedächtnis und Berechtigungen die lokale KI. Wetterwirkungen (Abschnitt 18) bleiben bei Wind und Atmosphäre, neue Kulturen bei Vielfalt, die Tageslänge bei PR 85. Die Rückgabe (065.23) und das Verwerfen eigener Saat (038.17) sind integriert. Vor der Landung `python3 -B native/Tools/registry.py` laufen lassen (braucht `dotnet`), damit die erzeugten Registerseiten nachziehen.

## Mehr Vielfalt im Anbau

Die Projektleitung wünscht mehr Pflanzen, Gemüse, Obst und Inhalte, die in allen Mechaniken Platz finden. Paket 1 ist in main (BP-035.02): zwölf neue Beetkulturen aus `native/TalCore/Flora/Kulturen.json` und vier Gläser.

- Jede weitere Kultur braucht eine Zeile in `Flora/Mechanik.psv`, Saat und `bulk.<key>` am Ende von `native/TalCore/Regalplan.psv`, eine Glasmenge gleich der Erntemenge eines Beets und eine Saat bis 16 Euro (dichte Pflanzung mit Startgeld). Proben mit festen Zahlen nennen die Anzahl der Erzeugnisse (ChronicleTests, ShowTests).
- Im Beet leiht sich eine Katalogkultur die Wuchsform einer Kultur aus `PlantAtlas.Shapes` und zeigt in `Tal/PlantForms.cs:CatalogueForm` ihre eigene Höhe und ihr Ernteorgan. Die Kunstprobe verlangt für jede Kultur eine eigene Form.
- Ältere Spielstände übernehmen neue Kulturen beim Laden (`Valley.AdoptCatalog`).
- Paket 2 ist in main (BP-034.03): Quitte, Zwetschge, Aprikose, Pfirsich und Granatapfel als Obstbäume. Die Sorte in `Inhalte/sort.json` nennt ihre Frucht (`orchard.fruit`), `Valley.TreeFruits` in `native/TalCore/Orchard.cs` führt Name, Mehrzahl, Baum und Grundpreis je Frucht. Neue Baumfrüchte brauchen `WeeklyDemand`, sonst verschiebt ihr Tagespreis Wetter und Seeds aller Proben. Offen dort: eigene Fruchtformen im Bild, Winterfrost am Holz, Verarbeitung in der Hofküche (Rezepte nehmen nur Äpfel), Birne und Kirsche (brauchen Namen auf Artebene in `Flora/Namen.psv`).
- Weitere Ideen: weitere Apfelsorten (`Inhalte/sort.json`, mit Quellen), Blumen als Beetkultur (braucht eine eigene Form neben `PlantAtlas.Shapes`), weitere Topfpflanzen (`Gartencenter.json`), Stufen der Chronik für Vielfalt, Züchtungslinien für neue Kulturen mit dem Genetics-Bereich.

## Ressourcen-Auftrag vom 17. Dezember 2026: Bestand und Lücken

Der Auftrag „Ressourcen, Artenvielfalt und funktionale Spielintegration“ verlangt, dass jede Ressource im Spiel mindestens einen wirksamen Nutzen hat. Ein bloßer Katalogeintrag gilt nicht als umgesetzt. Dies ist Schritt 1, die Bestandsaufnahme auf dem Spielcode 4fcd79a (mit den Obstbäumen aus BP-034.03). Die Pakete am Ende stehen als geplante Teilfunktionen im Register.

**Vorhandenes Gerüst.** Jede Ressource ist eine Karte in `Valley.Library` (`native/TalCore/BloomContent.cs`, Daten in `native/TalCore/Inhalte/*.json`, Pflanzennamen in `native/TalCore/Flora/Namen.psv`) mit Verweisen, Abhängigkeiten, Quelle und Stand. Die zehn Stände in `BloomContent.Stages` decken sieben der acht Zustände aus dem Auftrag ab: Katalogisiert, Fachlich überprüft (fachliches Profil), Datenstruktur vollständig, Simulationslogik integriert, Grafisch umgesetzt, Spielerisch nutzbar und Getestet (funktional geprüft). Das Ressourcenregister (`native/TalCore/ResourceRegister.cs`, BP-115.05) baut auf diesen Karten auf und legt kein zweites Register an. „Vollständig integriert“ ist dort eine spielbare Karte mit Beleg ohne offene Lücke. Eine Ware braucht dazu eine Herkunft (Anbau, Hofküche, Tierhaltung oder Teich) und einen Absatz (Markt, Abnehmer oder Verarbeitung). „Spielerisch nutzbar“ setzt heute nur `BloomContent.Live`.

**In Entwicklung** · Der [Sortimentsabgleich](docs/Entwicklung/Kataloge.md#sortimentsabgleich) umfasst Pflanzen, Saatgut, Handgeräte, Baustoffe und Mietgeräte. Anbau, Materialeinsatz und Vermietung benötigen jeweils eigene Fachproben. Sieben Werkzeuge sind nach dem Entladen verwendbar. [Spielnutzen und Abnahme](docs/Entwicklung/Sortiment.md) ordnet 339 Karten und 302 offene Anforderungen den vorhandenen Arbeitsabläufen zu. Bei der Umsetzung zuerst Bestand, Kosten, Bedienweg und Abbruch prüfen, danach Varianten mit abweichenden Eigenschaften ergänzen.

**Integrationsquote.** `OK RESSOURCENREGISTER` im Kernlauf zählt 909 Karten in 32 Gruppen, davon 210 mit Spielbezug, also rund 23 Prozent, und 17 vollständig integriert. Alle 57 Waren des Spiels haben Herkunft und Absatz, 10 Waren stehen nur im Katalog. Die Seiten unter `docs/BloomContent/` sind ein eingefrorener Stand von 0.2.0.23 und gehören zum Freigabenachweis (`native/Tools/freigabe.py` liest `Katalog.json`). Sie werden deshalb nicht neu erzeugt, die Zahlen hier stammen aus dem Kern.

| Gruppe | Karten | spielbar | nur katalogisiert (Auswahl) |
|---|---:|---:|---|
| Waren und Produkte | 67 | 57 | Schurwolle, Wollgarn, Blütenhonig, Bienenwachs, Stabkerze, Ziegenmilch, Ziegenfrischkäse, Wiesenstrauß, Weidenruten, Weidenkorb |
| Pflanzenarten | 331 | 36 | 295 Namen ohne Anbauprofil, darunter Chili, Paprika, Rose, Löwenzahn, Heidelbeere, Aubergine, Artischocke |
| Saatgut und Pflanzmaterial | 48 | 31 | Edelreis, Apfelunterlage, Saatband, Pflanzkartoffel, Blühsaum-Mischung, Beerensteckling, Blumenzwiebel |
| Rezepte | 22 | 18 | Wolle verspinnen, Kerze ziehen, Frischkäse herstellen, Korb flechten |
| Gebäudetypen | 22 | 14 | Offenstall, Maschinenhalle, Kühlhaus, Mosterei, Folientunnel |
| Handwerkzeuge und Geräte | 37 | 16 | Bypass-Schere, Obstbaumleiter, Plattformwaage, Bodenfeuchtemesser |
| Pflanzensorten | 157 | 9 | 148 Saatgutnamen, darunter Vertus 2 und Vittoria |
| Infrastruktur | 23 | 6 | Tropfschlauch, Bodenfühler, Weidetränke, Batteriespeicher |
| Dekoration und Landschaft | 12 | 4 | Feldhecke, Trockenmauer, Nisthilfe für Wildbienen, Starenkasten, Pflanzkübel |
| Unternehmenstypen | 9 | 4 | Bäckerei, Agrarlabor, Kühlspedition, Baumschule |
| Gebäudemodule | 18 | 4 | Traufrinne, Holzfassade, Streifenfundament, Laderampe |
| Verpackungen | 8 | 3 | Erntekiste, Versandkarton, Kartoffelsack, Mehrwegflasche |
| Materialien und Oberflächen | 20 | 3 | Ortbeton, Klinker, Wellpappe, Sackleinen |
| Nutz- und Haustiere | 8 | 3 | Hausziege, Hausrind, Hausschaf, Hofhund, Honigbiene (spielbar: Haushuhn, Karpfen, Schleie) |
| Betriebsmittel | 18 | 1 | Wiesenheu, Mineraldünger, Holzhäcksel, Anzuchtsubstrat, Pflanzpfahl, Diesel (spielbar: Reifkompost) |
| Dienstleistungen und Verträge | 12 | 1 | Standplatzmiete, Leergutrücknahme, Herkunftsprüfung, Bodenanalyse |
| 16 weitere Gruppen | 97 | 0 | Forschung, Möbel, Pilze, Ereignisse, Berufe, Anbaugeräte, Maschinen, Regionen, Wildtiere und Bodenleben, Arbeitskleidung, Krankheiten und Schädlinge, Gartenstile, Personen, Tierrassen, Ton und Animation, Flechten |

Der Katalog unterschätzt einzelne Karten: Blütenfrost (Krankheiten und Schädlinge) und Spätfrostwarnung (Ereignisse) wirken seit der Spätfrostkette (BP-103.12) im Spiel, ihre Karten stehen aber auf „Katalogisiert“. Die 96 Topfpflanzen aus `native/TalCore/Gartencenter.json` (darunter Rose, Pflaume, Heidelbeere, Lavendel) sind Ware des Gartencenters und keine eigenen Karten.

**Die Anforderungsliste im Abgleich.**

| Ressource | heute | Lücke |
|---|---|---|
| Chili, Paprika | Namen FL-029 und FL-143 nur als Gattung *Capsicum* mit Beleg „auftrag“ | eine Art *Capsicum annuum* mit zwei Kulturformen, Beetkultur mit Wärmebedarf, Chiliflocken, Gewürzmischung |
| Lilien | fehlen | mehrere Arten und Blütenfarben, mehrjährige Zwiebel, Schnittblume |
| Rosen | Gattungsname FL-162, Topfpflanze, Hagebutte FL-074 | Schnittrose mit Ernte, Vasenleben und Strauß |
| Pflaume | Hauszwetschge (*Prunus domestica*) seit BP-034.03 mit Ernte, Lager und Verkauf | Pflaumenmus, Pflaumenkonfitüre, Trockenpflaumen |
| Löwenzahn | Gattungsname FL-120 | Wildpflanze der Wiese mit Konkurrenz, Tracht und Küchennutzung |
| Grassamen, Rasensorten | Wiese wächst als Gelände nach Bodenfeuchte (BP-103.11), keine Grasarten | Saat, Rasen, Weide, Mahd, Rasenschnitt, Heu |
| Cranberry | fehlt (Heidelbeere als Gattung, Preiselbeere als Art) | *Vaccinium macrocarpon* mit saurem, nassem Boden |
| Rinder, Ziegen, Schafe | Karten und zwei Rassen (Rotes Höhenvieh, Thüringer Waldziege), nur katalogisiert | Haltung mit Alter, Geschlecht, Gesundheit, Futter, Wasser, Stall, Weide und Tierwohl |
| Honigbienen | Karte Honigbiene, nur katalogisiert | Bienenvolk mit Tracht, Bestäubung, Honig und Wachs |
| Hunde, Katzen | Karte Hofhund, nur katalogisiert, Katze fehlt | Aufgaben ohne Warenproduktion |
| Milch, Käse, Wolle, Garn, Honig, Wachs, Kerzen | Waren- und Rezeptkarten vorhanden, nur katalogisiert | an die Tierhaltung koppeln, Kuhmilch, Joghurt und Butter fehlen |
| Schnittblumen, Sträuße | Wiesenstrauß katalogisiert, Lavendel und Sonnenblume sind Beetkulturen | Schnittblume als Ware, Strauß binden |
| Rasenschnitt, Heu, Tiermist, organischer Dünger | Wiesenheu und Mineraldünger katalogisiert, Reifkompost spielbar | Kreislauf Wiese, Heu, Tier, Mist, Kompost, Boden |

**Fest verdrahtete Stellen.** Diese Stellen kennen Ressourcen einzeln statt über ein Profil. Jede neue Ressource muss dort mitgezogen werden, bis ein gemeinsames Profil sie ersetzt:

- Hofküche: Rezepte mit `cooking` in `native/TalCore/Inhalte/rezept.json` verlangen die Ware Apfel (`BloomContent.Configure` und `BloomContent.Load`). Gläser der Beetkulturen kommen aus `process` in `Flora/Kulturen.json`. Baumobst außer Apfel und Tierprodukte haben keinen Verarbeitungsweg.
- Tierhaltung: `Flock` und die Aufgaben `hen_water`, `hen_feed`, `hen_care` und `hen_collect` sind auf Hühner zugeschnitten. Ein allgemeines Tierprofil fehlt.
- Beratung der lokalen KI: `PlantConsult.Varieties` kennt nur Apfelsorten. Salzgrenzen in `WaterQuality.CropLimit` gibt es für fünf Kulturen.
- Dorfschau (`VillageShow.cs`), Hofchronik (`Chronicle.cs`) und Fracht (`Freight.cs`) führen Schlüssel einzeln, im Client ebenso Marktstand (`Person.cs`), Kisten (`Architecture.cs`) und Saattüten (`Merchandise.cs`).
- Züchtung kennt Erbse und Buschbohne.
- Viele Pflanzennamen stehen nur auf Gattungsebene mit Beleg „auftrag“. Eine spielbare Kultur braucht einen Artnamen mit eigener Quelle (BotanyTests).

**Reihenfolge der Umsetzung** nach Abhängigkeit, Nutzen, Aufwand und Risiko:

1. Ressourcenregister mit Integrationsquote und Vollständigkeitsprüfungen im Kernlauf (BP-115.05, in main). Offen dort: Quote und Lücken je Karte als Tabelle und im Spiel zeigen, vorhandene Mechaniken wie Blütenfrost mit ihrer Karte verbinden.
2. Verarbeitung aller Baumfrüchte (BP-034.04, in main mit Pflaumenmus und Quittengelee). Die Küche nimmt jede Baumfrucht, für die `Inhalte/rezept.json` ein Rezept mit ihrer Sorte führt. Offen: Pflaumenkonfitüre, Trockenpflaumen (Dörren als eigener Arbeitsgang), Gläser aus Aprikose, Pfirsich und Granatapfel.
3. Paprika und Chili als Kulturformen von *Capsicum annuum* mit Chiliflocken und Gewürzmischung (BP-035.03).
4. Die Floristik mit Lavendel und Sonnenblumen um Rosen und Lilien mit eigenen Blütenformen erweitern (BP-035.04).
5. Imkerei mit Bienenvolk, Tracht, Bestäubung, Honig, Wachs und Kerzen (BP-052.01).
6. Gräser, Rasen und Heu (BP-035.05), Löwenzahn als Wildpflanze (BP-046.07).
7. Weidetiere auf einem allgemeinen Tierprofil (BP-052.02), dann Milch, Käse, Joghurt, Butter, Wolle und Garn (BP-054.01) sowie Tiermist und organischer Dünger (BP-048.02). Größtes Paket, berührt Personal, Bauen und Spielstände.
8. Hofhund und Hofkatze (BP-052.03), Cranberry im Moorbeet (BP-034.05).
9. Übrige katalogisierte Pflanzen, Tiere, Pilze und Geräte nach dem Register aus Schritt 1.

## Balance: mehr Spaß, die Herausforderung bleibt

Die Projektleitung wünscht einen Balance-Durchgang nach dem Vorbild anderer Hofsimulationen (17.12.). Stufe 1 ist eine Messung: `Tal.Tests.dll --balance <Welten> <Tage>` (native/TalTests/BalanceTrials.cs). Befund und Vergleich mit Stardew Valley, Farming Simulator und Harvest Moon stehen in [Spielregeln und Balance](GAME_BALANCE.md#seit-1100--wie-fühlt-sich-das-erste-jahr-an).

- Stufe 2 (BP-010.01): Jede weitere Zukauffläche kostet je bereits zugekaufter Fläche 50 % ihres Grundpreises mehr. Die volle Hoffläche ist in der Messung an Tag 57 statt an Tag 30 bezahlt.
- Messung Nachlässig (17.12.): Wer nur jeden zweiten Tag gießt und nie jätet, erntet 27 % weniger und verdient im ersten Jahr die Hälfte; Wetter kostet beide Höfe höchstens fünf Stück. Vorschlag: Wetterketten für Höfe, die Warnungen übergehen, spürbarer machen.
- Messung Talgeschehen (17.12.): Mit „Täglich automatisch“ in Economy, World und Dynamics liefern Nachbarhöfe rund 107 Stück im Jahr an den Regionalmarkt, die Jahreskasse sinkt um 1,6 %. Eine Modellattrappe, die stets gegen den Spieler wählt, kostet nur 0,1 % mehr, über zwei Jahre 0,9 %. Offen: Verkäufe am Hofstand mit Tagesnachfrage in die Messung nehmen.
- Messung Wachstum (17.12.): Ein Hof, der Erntekorb, je ein Nutzgebäude und alle Flächen kauft, hat alle 15 Ziele an Tag 76 erreicht und ist danach in 7 von 12 Jahreszeiten ohne Ziel, nach drei Jahren liegen 5.311 € ungenutzt. Nächster Schritt: Stufe 3 in [Spielregeln und Balance](GAME_BALANCE.md#seit-1100--wie-fühlt-sich-das-erste-jahr-an) (BP-094.08), zuerst Gewächshaustechnik.
- Einstieg Stufe 3, Gewächshaustechnik: Ein Gewächshaus ist eine Baustelle der Art `glass` mit eigenem Beet, die Saat startet dort mit Alter 1 (native/TalCore/Activity.cs). Das Klima unter Glas rechnet `ClimateGrid.At(…, glass)` in native/TalCore/Microclimate.cs (+4,6 °C, kein Regen), Hitze (HeatSpell.cs) und Spätfrost (FrostSpell.cs) behandeln Glas schon gesondert. Der Ausbau braucht ein gespeichertes Feld an `Site` (heute erlaubt `ValidBays` Module nur für Schuppen und Teich), den Bau über `Valley.BuildSite` und `BuildCost` mit Buchung auf „Hofausbau“, Strom als laufende Kosten über `Pay`, bis BP-068.02 kommt, Proben nach dem Muster von ExpansionTests und FarmPlaythrough und die Variante Wachstum um das neue Ziel erweitert.
- Nächste Stufen, jeweils vor und nach der Änderung mit `--balance` gemessen: Saatgut auf Anschreiben als Puffer am Anfang, neue Ausbauziele über das erste Jahr hinaus, eine Messung mit genutzten Zukaufflächen, kleine laufende Kosten je Beet, Hitze, Gewitterguss, Hagel, einen nachlässigen Hof sowie Schuppen, Kühlung, Land und Personal in die Messung aufnehmen.

## Weitere offene Prüfungen

- Erstverkauf unter Windows ohne Einweisung, einschließlich Einkauf, Übergabe und Zahlung. Seit 1.0.0.0 führt **Weg zeigen** bis zum ersten Verkauf und danach durch Einkauf und Abholung bis zum laufenden Hof. Ob eine Person ohne Vorwissen damit ohne Stocken zurechtkommt, ist noch nicht beobachtet.
- Die [gemeinsamen Schaltflächen auf main](docs/Weitental2/SPIELTIPPS.md#schaltflächen-lesen) unter Windows ansehen: auf echter Grafikkarte, in 4K, mit Controller und mit großer Schrift. Bisher sind Kontraste, Maße und Zustände gemessen und die Fenster nur in einer Softwaredarstellung gesichtet.
- Bei mehreren Baustellen den gemeinsamen Vorrat vergleichen und prüfen, ob der Einfluss von Lieferungen und Vorrang auf die Rücklage verständlich ist.
- Das lokale Sprachmodell unter Windows starten und mit Grafikkarte messen. Unter Linux ohne Grafikkarte ist der Betrieb mit drei Modellen [geprüft](docs/Weitental2/TESTING.md#lokale-ki-mit-echten-sprachmodellen-unter-linux).
- [Musik und Geräuschkulisse auf main](docs/Weitental2/SPIELTIPPS.md#ton-und-musik) unter Windows mit Lautsprechern und Kopfhörern anhören. Bisher sind sie nur gemessen. Passen Musik, Umgebung, Arbeit und Hinweise in der Lautstärke zueinander? Bleiben die acht Stücke über mehrere Spieltage angenehm?

## Wann läuft das Spiel auf Godot 4.8?

**Seit 1.2.0.0.** Das Spiel ist von Godot 4.5.1 mit .NET 8 auf Godot 4.8 mit .NET 11 und C# 15 gewechselt. Spielregeln und Spielstände bleiben dabei erhalten, unter Compatibility sieht der Hof so hell aus wie vorher. Das Windows-Paket startet in der automatischen Prüfung auf GitHub, die bei jedem Pull Request läuft, und die Versionen aller Werkzeuge stehen in einem [Abhängigkeitsregister](docs/Hofgarten/ABHAENGIGKEITEN.md). Die Pflanzenformen sind mit Blender 5.3.1 geprüft. Das CPU-Startskript nutzt llama.cpp 1.2.0. Offen sind Forward+, der Windows-Modellstart und Messungen mit Grafikkarte. Danach geht die Grafik Schritt für Schritt auf das Niveau des [Zielbilds](docs/vision/Bloom-Prosper-Premium-UI-Target.png): Hochbeete, ein Plattenweg mit Pfützen, dichtere Bepflanzung, Laub am Bildrand und Lichtstrahlen. Zielstand, Ausgangsmessung und die Reihenfolge der Pakete stehen im [Plan zur Modernisierung](docs/Weitental2/MODERNISIERUNG.md). **Seit 1.3.0.0** läuft die [Browser-Vorschau](vorschau/README.md) mit .NET 11 und Three.js 0.187.0 und wird bei jedem Pull Request in Chromium gespielt. Preise, Maschinenmiete und Löhne stimmen wieder auf den Cent wie bis 1.1.0.0, in 1.2.0.0 lagen einzelne Beträge durch .NET 11 einen Cent daneben ([Gleichlauf über .NET-Versionen](docs/Weitental2/MODERNISIERUNG.md#gleichlauf-über-net-versionen)). Als erster Grafikschritt mit Godot 4.8 bleiben Gras und Farn in der Ferne dicht ([Gras und Farn in der Ferne](docs/Weitental2/MODERNISIERUNG.md#gras-und-farn-in-der-ferne)).

**Seit 1.3.0.0** · [Ebenerdige Beete und Hochbeete](docs/Weitental2/SPIELTIPPS.md#welches-beet-passt-zu-meinem-hof) lassen sich nebeneinander anlegen und umbauen. Den Holzrahmen und die Schritte am Rand noch mit Bildausgabe prüfen. Im Grafikplan folgen die Plattenwege mit Pfützen.

**Seit 1.3.0.0** · [G2 Plattenweg und Pfützen](docs/Weitental2/SPIELTIPPS.md#welcher-weg-passt-zu-meinem-hof) nutzt vier Steinmuster für eigene Wege. Bei Regen und abtrocknendem Pflaster die Übergänge zum Kies, die Reichweite der Spiegelungen und die Bildzeit auf Zielhardware prüfen.

**Seit 1.3.0.0** · [G3 und freie Beetflächen](docs/Weitental2/TESTING.md#blätter-beetformen-und-mischkulturen-unter-linux) verbinden dichtere Blätter und Blütensäume mit frei gezeichneten Beeten. Für [Mischkulturen](docs/Weitental2/SPIELTIPPS.md#wie-pflanze-ich-mehrere-kulturen-in-ein-beet) den Ressourcenverbrauch und Verkauf über mehrere Ernten prüfen. Danach den Lichtvergleich G5 fortsetzen.

Den Stand je Funktion findest du im [Anforderungsregister](FEATURE_REGISTRY.md). Weitere Pläne stehen im [Master-Konzept](docs/Weitental2/MASTER_CONCEPT.md).

[Frühere Fassung im Archiv](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/ROADMAP.md)
