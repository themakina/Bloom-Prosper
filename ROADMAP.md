# Weiterentwicklung von Bloom & Prosper

[Startseite](README.md) · [Was ist bereits spielbar?](docs/Weitental2/SPIELTIPPS.md) · [Veröffentlichte Änderungen](CHANGELOG.md)

## Vom trockenen Beet bis zur Abrechnung

Seit 1.0.0.0 kannst du [Personal einstellen](docs/Weitental2/SPIELTIPPS.md#personal-einstellen-und-einplanen), das im Dienst gießt, jätet und erntet. **In Entwicklung auf main** versorgen Angestellte mit Tierpflege auch die [Hühnerställe](docs/Weitental2/SPIELTIPPS.md#stallarbeit-abgeben) und übernehmen deine [geplante Aussaat](docs/Weitental2/SPIELTIPPS.md#aussaat-übergeben). Als Nächstes sollen sie Verkauf und Lieferfahrten übernehmen. Mira soll dann einen Vertrag wie alle anderen bekommen. [Offene Übergaben](TECHNICAL_DEBT.md#welche-übergaben-sind-noch-offen)

## Nächste Ziele für Grafik und Spielgefühl

Der [Sommergarten](docs/Weitental2/SPIELTIPPS.md#den-sommergarten-erkunden) ist spielbar. Es gibt vier Wuchsvarianten je Beetkultur. Im Schaugarten lassen sich Wiese und Beet unter Glas nach Regen direkt vergleichen. Im Freiland stehen alle drei Leitkulturen erntereif im Blickfeld.

1. **Formen und Maßstab.** Kopfsalat, Kürbis und Tomate aus normaler Kamerahöhe und nach erneutem Laden beurteilen. Aus Arbeitsabstand Möhren und Radieschen am Laub unterscheiden. Bei Tomaten und Erdbeeren die Fruchtstiele und den Wechsel in die Fernansicht prüfen. Danach Hülsenfrüchte, Geräte und Gebäude vergleichen.
2. **Oberflächen und Licht.** Den Morgendunst über dem Gras und das Blattlicht unter Glas aus der normalen Kamera beurteilen. Nach dem Gießen auf den Rand der feuchten Furche, Abdrücke im Pflaster und die Schatten an der Tür achten. Im Gegenlicht Dachpfannen, Fenster und Spiegelbild am Teich prüfen.
3. **Veränderung im Spiel.** Die [Windkarte auf main](docs/Weitental2/SPIELTIPPS.md#wo-steht-ein-beet-windgeschützt) zeigt die örtliche Strömung mit Düsen und Wirbeln. Gras, Blätter und Zweige folgen ihr. Jede Kultur schwingt auf ihre Art, und mit der Regel Sturm legen starke Böen hohe Pflanzen um. Blütenstaub, Staub und Laub folgen ihr ebenfalls ([In Entwicklung auf main](docs/Weitental2/SPIELTIPPS.md#was-trägt-der-wind-mit-sich)). Der Boden trocknet je nach Ort verschieden schnell ab, die Standortkarte zeigt es als Ebene Feuchte ([In Entwicklung auf main](docs/Weitental2/SPIELTIPPS.md#wo-trocknet-der-boden-zuerst)). Im nächsten Schritt soll sich das Wetter örtlich entwickeln. Die Bewegung in der gesamten Spielwelt unter Windows abgleichen. Pflege und Jahreszeit sollen am Wuchs erkennbar sein. Nach dem Laden sollen Pflanzen wiedererkennbar bleiben.
4. **Materialabdeckung.** Die [Übersicht je Objektgruppe](docs/Weitental2/GRAFIK.md#poly-haven-in-der-spielwelt) führt durch die offenen Arbeiten. Eigene Blattaufnahmen für weitere Kulturen, bessere Übergänge am Stammfuß, feinere Hände und Stofffalten sowie die Sichtprüfung der Griffpunkte haben Vorrang. Beim Mähen bleiben Bergung und Heuernte offen.

Bei Pflanzenrat, Sitzplatzwahl und Morgenrunde die Bedienung mit und ohne eingerichtetes Modell vergleichen. Finden Spieler **Heute fortsetzen** nach einer Lieferung? Erkennen sie bei einem eingezäunten Sitzplatz den Weg zum Eingang und die Kosten vor dem Bau?

## Was lässt sich in der Welt direkt bedienen?

Seit 1.0.0.0 zeigt ein [Rechtsklick auf ein eigenes Objekt](docs/Weitental2/SPIELTIPPS.md#handgriffe-am-objekt) alle Handgriffe mit Dauer, Weg und Sperrgrund. Marken und Figuren lassen sich anklicken, und auf der Terrasse macht die Figur Pause. Als Nächstes sollen Lüftung und Tür des Gewächshauses, Tore und einzelne Möbel eigene Handgriffe erhalten. Geplante Arbeiten sollen am Objekt selbst zu sehen sein, bevor die Figur dort ankommt.

## Wie kann das Dorf lebendiger werden?

Heute kannst du [Pflegerunden und Tagesziele planen](docs/Weitental2/SPIELTIPPS.md#den-tag-planen) und am Hofstand verhandeln. Das geht auch ohne Sprachmodell. Seit 1.0.0.0 kaufen die Haushalte zusätzlich im Fachmarkt ein. Sie gehen sichtbar durch die Halle, stellen sich an der Kasse an und bezahlen aus ihrem Einkaufsetat. Das Pflanzensortiment folgt der Jahreszeit. Nachschub braucht je nach Lieferant einen bis drei Tage, Schnee und Lieferengpässe verzögern ihn. In Entwicklung auf main halten die Lieferanten Angebotstage, räumen vor dem Sortimentswechsel und nehmen Vorbestellungen für größere Mengen an. Als Nächstes sollen unterschiedliche Verpackungsgrößen und Rückgaben den Einkauf abwechslungsreicher machen. Seit 1.0.0.0 fragt das Dorf auf Wunsch jeden Morgen eine Ware besonders nach, und [drei Nachbarbetriebe](docs/Weitental2/SPIELTIPPS.md#den-tag-planen) liefern eigene Kulturen an den Regionalmarkt. Diese Betriebe haben noch keinen Ort auf der Karte und kein eigenes Kapital. Weitere Ziele sind längerfristige Pläne für die Haushalte, mehr jahreszeitliche Anlässe und Nachbarbetriebe, die investieren und um Kunden werben.

## Was hält einen Hof auf lange Sicht spannend?

Seit 1.0.0.0 führt das Hofbuch eine [Hofchronik](docs/Weitental2/SPIELTIPPS.md#hofchronik-ansehen-und-stammkunden) mit 82 Auszeichnungen, Ansehen in sechs Rängen, Jahresseiten und Hofrekorden. Haushalte werden über ihre Einkaufstage zu Stammkunden und zahlen dann etwas mehr. Am letzten Tag jeder Jahreszeit bewertet die [Dorfschau](docs/Weitental2/SPIELTIPPS.md#dorfschau-und-schausiegel) je Schauklasse ein Stück aus deinem Lager. Eine Medaille gilt ein Hofjahr lang als Schausiegel und hebt die Preise für dieses Erzeugnis leicht. Als Nächstes sind größere Gemeinschaftsvorhaben im Dorf und Wetterereignisse mit Vorsorge geplant. Auf der Dorfschau sollen später auch Mitbewerber aus dem Dorf antreten. Auf main tragen Züchtung und Personal ihre Erfolge bereits in dieselbe Chronik ein, mit elf weiteren Wertungen und einem siebten Rang. Die Ernte einer eigenen Hofsorte zählt dort auf der Dorfschau wie eine benannte Sorte. Ebenfalls auf main richtet sich ein Hof mit [Schwerpunkten](docs/Weitental2/SPIELTIPPS.md#schwerpunkte-des-hofs) auf Schauklassen aus, in denen er eine Medaille gewonnen hat. Die Plätze öffnen sich mit dem Rang, und Haushalte zahlen für die Ware dieser Klassen etwas mehr. Erfüllte Lieferverträge sollen folgen, sobald es sie gibt. Gemeinschaftsvorhaben, Wetterereignisse und Mitbewerber sind noch nicht spielbar.

Seit 1.0.0.0 lassen sich aus Erbse und Buschbohne [eigene Sorten züchten](docs/Weitental2/SPIELTIPPS.md#wie-züchte-ich-eine-eigene-sorte): mit Saatposten, Kreuzung am Blühtag, Stammbaum und Sortenname. In Entwicklung auf main: Robuste Linien zählen in Trockenperioden weniger Stresstage, werden später befallen und stehen fester im Wind, und der Beetvergleich zeigt mit der Frage „Sorte“, ob die eigene Linie mehr bringt als Handelssaat. Eine Auslese behält beim Saatgewinnen den besten von drei Nachkommen, und der Geschmack eigener Linien zählt auf der Dorfrunde im Preis. Linien, Kreuzungen und Hofsorten zählen dort auch als Wertungen der Hofchronik. Als Nächstes soll der Geschmack auch am Stand und auf dem Markt zählen und die Wünsche der Haushalte beeinflussen. Danach folgen weitere Kulturen und der Tausch eigener Sorten im Dorf.

## Was verdient der Hof wirklich?

Seit 1.0.0.0 rechnet die [Betriebsrechnung im Hofbuch](docs/Weitental2/SPIELTIPPS.md#was-verdient-der-hof) aus den tatsächlichen Buchungen vor, was jedes Erzeugnis gekostet und eingebracht hat. Dazu kommen Ergebnisrechnung, Bilanz und Anlagen mit Abschreibung. In Entwicklung auf main ist die [Prognose](docs/Weitental2/SPIELTIPPS.md#was-verdient-der-hof) für Kasse und Ergebnis der nächsten sieben Tage, die sich jeden Abend mit dem tatsächlichen Verlauf vergleicht, und eine freiwillige [Ernteversicherung](docs/Weitental2/SPIELTIPPS.md#was-tun-wenn-es-lange-nicht-regnet), die belegten Trockenschaden an der Ernte erstattet. Die Ernteversicherung deckt in Entwicklung auf main auch Fäulnis aus Staunässe, ihr Beitrag dafür folgt Boden und Drainage. Als Nächstes folgen freiwillige Regeln für Verschleiß und Instandhaltung, die Ernteversicherung später auch gegen Sturm und Lagerschäden, sobald es dafür belegte Ereignisse gibt, und die Betriebsaufgabe bei dauerhafter Zahlungsunfähigkeit. Ohne diese Regeln bleibt der Hof wie bisher. In Entwicklung auf main ist außerdem das [Haushaltsbuch](docs/Weitental2/FRISCHE.md#warum-kauft-ein-haushalt-nichts), das Lohn, Ausgaben und Etat jedes Haushalts und die Nachfrage im Dorf je Ware zeigt. Danach sollen Nachbarbetriebe um Kunden und Preise konkurrieren, Lieferverträge feste Mengen und Preise sichern und der Geschmack eigener Sorten in den Preis eingehen. Diese Teile sind noch nicht spielbar.

## Welche Wirkungsketten kommen als Nächstes?

Seit 1.0.0.0 löst eine [Trockenperiode](docs/Weitental2/SPIELTIPPS.md#was-tun-wenn-es-lange-nicht-regnet) eine Kette aus zwölf Gliedern aus, vom sinkenden Brunnen über Ernte und Preise bis zu den Geschäftsbeziehungen. In Entwicklung auf main kommt [Dauerregen](docs/Weitental2/SPIELTIPPS.md#was-tun-wenn-es-tagelang-regnet) als zweite Kette hinzu: Er staut Wasser in schweren Böden, lässt Kulturen faulen und verknappt verderbliche Ware. Beide Ketten stehen im selben Fenster des Hofbuchs und teilen sich Knappheit, Preise und das Vertrauen der Haushalte. Als Nächstes sollen weitere Auslöser dieselbe Darstellung nutzen:

1. **Spätfrost und Hitze.** Schäden an jungen Kulturen, Schutz unter Glas, Durst der Hühner und Strombedarf der Kühlung.
2. **Überangebot nach guten Ernten.** Fallende Preise, volle Lager und der Anreiz, einzukochen oder später zu verkaufen.
3. **Örtliche Unterschiede.** Wind, Sonne, Schatten und Gefälle sollen bestimmen, wie schnell ein einzelnes Beet austrocknet oder Wasser staut.
4. **Weitere Folgen der Nässe.** Aufgeweichte Wege, die das Tragen verlangsamen, und geerntete Ware, die bei feuchter Luft schneller verdirbt.

Offen bleibt bei beiden Ketten die persönliche Probe unter Windows: Versteht ein Spieler ohne Erklärung, warum der Brunnen weniger gibt oder ein Beet fault, und findet er Wasserlieferung und Drainage? Gemessen ist die Spielbalance über zwei Spieljahre: Ein täglich gepflegter Hof gewinnt mit **Mittel** und **Stark**, ein nachlässig geführter verliert bis zu 11,7 % seiner Kasse. Ob sich das für Spieler fair anfühlt, zeigt erst die persönliche Probe.

## Weitere offene Prüfungen

- Erstverkauf unter Windows ohne Einweisung, einschließlich Einkauf, Übergabe und Zahlung. Seit 1.0.0.0 führt **Weg zeigen** bis zum ersten Verkauf und danach durch Einkauf und Abholung bis zum laufenden Hof. Ob eine Person ohne Vorwissen damit ohne Stocken zurechtkommt, ist noch nicht beobachtet.
- Die [gemeinsamen Schaltflächen auf main](docs/Weitental2/SPIELTIPPS.md#schaltflächen-lesen) unter Windows ansehen: auf echter Grafikkarte, in 4K, mit Controller und mit großer Schrift. Bisher sind Kontraste, Maße und Zustände gemessen und die Fenster nur in einer Softwaredarstellung gesichtet.
- Bei mehreren Baustellen den gemeinsamen Vorrat vergleichen und prüfen, ob der Einfluss von Lieferungen und Vorrang auf die Rücklage verständlich ist.
- Das lokale Sprachmodell unter Windows starten und mit Grafikkarte messen. Unter Linux ohne Grafikkarte ist der Betrieb mit drei Modellen [geprüft](docs/Weitental2/TESTING.md#lokale-ki-mit-echten-sprachmodellen-unter-linux).
- [Musik und Geräuschkulisse auf main](docs/Weitental2/SPIELTIPPS.md#ton-und-musik) unter Windows mit Lautsprechern und Kopfhörern anhören. Bisher sind sie nur gemessen. Passen Musik, Umgebung, Arbeit und Hinweise in der Lautstärke zueinander? Bleiben die acht Stücke über mehrere Spieltage angenehm?

Den Stand je Funktion findest du im [Anforderungsregister](FEATURE_REGISTRY.md). Weitere Pläne stehen im [Master-Konzept](docs/Weitental2/MASTER_CONCEPT.md).

[Frühere Fassung im Archiv](Historie/Dokumentation/ROADMAP.md)
