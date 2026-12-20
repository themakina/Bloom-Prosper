# Weiterentwicklung von Bloom & Prosper

[Startseite](README.md) · [Projektstand](PROJECT_STATUS.md) · [Master-Konzept](docs/Weitental2/MASTER_CONCEPT.md) · [Anforderungsregister](FEATURE_REGISTRY.md)

**Zuerst Preise und Belegung absichern.** Ein Hof darf Ware, Arbeitszeit und Geld jeweils nur einmal verwenden. Darauf bauen verlässliche Verträge, Aufgabenplanung und die optionale lokale KI auf. Die Fachbereiche entwickeln ihre spielbaren Abläufe parallel weiter.

[Fertig-Liste](#was-fehlt-damit-das-spiel-fertig-wirkt) · [Nächste Runde](#vom-ersten-verkauf-zur-eigenen-sorte-im-dorf) · [Abhängigkeiten](#welche-arbeiten-hängen-voneinander-ab) · [Prioritäten](#prioritäten-der-spielwelt) · [Fachaufträge](#offene-arbeit-je-fachgebiet) · [Abnahme](#weitere-offene-prüfungen)

## Was kann ich schon spielen?

Die Tabelle zeigt den **Entwicklungsstand**. Für das [Windows-Paket](https://github.com/themakina/Bloom-Prosper/releases/latest) gelten die Angaben zum veröffentlichten Tag. Die [Prüfberichte](docs/Hofgarten/Pruefbericht.md) nennen die Plattform und den Umfang der automatischen Abnahme.

| Thema | Im Spiel ausprobierbar | Nächster offener Schritt |
|---|---|---|
| Aufträge und Geld · BP-115.03, BP-066.07 | Gießarbeit abgeben, den zugesagten Verkaufspreis auf dem Weg über Mitternacht und den festen Vertragspreis nach dem Laden prüfen | Nach Teillieferungen und bei Dienstende weitere gleichzeitige Aufträge auf dem Zielgerät prüfen |
| Verträge und Ernte · BP-066.06, BP-066.10, BP-106.02 | Den ersten Abholabend drei bis sieben Tage im Voraus wählen, eine bis vier Abholungen mit einem bis sieben Tagen Abstand planen und vor der Zusage die erste gefährdete Frist erkennen. Im Kalender Platzbedarf, Wassermangel und Frost prüfen | Mehrere Verträge zusammen planen, weitere Laufzeiten und Preisbindungen prüfen |
| Verkauf und Bilanz · BP-066.05, BP-071.09 | Standkosten, Dorfmarkt und Warenkorb nachrechnen, kleinere Mengen liefern, Eigenkapitalquote und Verderb prüfen | Weitere Preiswege erklären, Ergebnisse je Arbeitsstunde und Fläche vergleichen |
| Warum-Fragen · BP-091.07, BP-091.08 | Unter Hofbuch → Übersicht → Ursachen Güte und Ertrag je Beet, unter **Betrieb** Ergebnis, Warenwert, Kundschaft, Personal, Bewässerung, Liefervertrag, Lager und Kühlstrom auf den Cent nachvollziehen und zum betroffenen Bereich und zurück springen | Die Zeilen der Übersicht direkt zur passenden Frage führen, KI-Entscheidungen erklären, sobald BP-080.04 sie mit Gründen führt |
| Personal und Regeln · BP-024, BP-025, BP-079 | Bei der Ernte nach einer Gießzusage Brunnenweg und Fülldauer einrechnen, eine Teilrunde freigeben und Frostschutz bis zum Tagesbudget wählen | Zuständigkeiten und Gebiete mit Fristen verknüpfen, Rückwege bei Dienstende prüfen |
| Bedienung und Hilfe · BP-131 bis BP-142 | Karte, Fachmarkt, Hofkasse und Geräteprofil über Reiter bedienen, nach dem Saatkauf zur Fläche zurückkehren und Pflege im Mischbeet über drei Zugänge auslösen | Rückwege und große Schrift in weiteren Fenstern prüfen, persönliche Bedienproben durchführen |
| Saatgut und Fachmarkt · BP-035, BP-065 | Saatgutnamen im Hofatlas suchen, zur Grundkultur wechseln und acht zusätzliche Werkzeuge einsetzen, Nachschub und Bedarf einzelner Teilflächen prüfen | Weitere Sorten und Baustoffe erst mit eigener Funktion und messbarem Nutzen freischalten |
| Pflanzen und Umwelt · BP-032, BP-034, BP-040 bis BP-047, BP-103 | Bodenfeuchte, Bodentemperatur und Regen prüfen, Trockenheit und Staunässe unterscheiden, am Teich Wasser messen, Futter dosieren, Laub abschöpfen und Belüfter oder Eisfreihalter betreiben. Obstbäume nach einem milden und einem kalten Winter unterschiedlich austreiben sehen, Fallobst auflesen und am Landhaus sichten | Wasserschichten, Schadbilder und Wetterschutz am gleichen Standort vergleichen. Teichlaub in den Kompost übernehmen, Eis, Laub und Teichgeräte im Bild zeigen. Wild- und Waldbäume nach der Witterung austreiben lassen, Fallobst an Angestellte übergeben |
| Pflanzen und Umwelt · BP-032, BP-040 bis BP-047, BP-103 | Bodenfeuchte, Bodentemperatur und Regen prüfen, Trockenheit und Staunässe unterscheiden. Auf main nach Kohl oder Ölrettich die [Kohlpause](docs/Weitental2/SPIELTIPPS.md#wann-darf-wieder-kohl-ins-beet) im Beetfenster sehen und ein Beet ohne Pause wählen | Wasserschichten, Schadbilder und Wetterschutz am gleichen Standort vergleichen. Gründüngung auf Humus und Stickstoff wirken lassen |
| Bloom Intelligence · BP-081 bis BP-084 | Geräteprofil mit sechs Fragen prüfen, Zeit für drei Gartenhilfen wählen, die Sitzplatzlage bei erneuter Prüfung behalten und den Hof offline führen | [Modell im Windows-Paket](docs/Entwicklung/KI-Pruefungen.md) mit CPU, GPU und Hybridbetrieb messen, Empfehlung und tatsächlichen Nutzen vergleichen |
| Preise und Dorfleben · BP-066.08, BP-066.09, BP-086 | Haushaltswochen vom Gebot aus vergleichen. Nachbarhöfe treffen eigene Entscheidungen | Fixkosten und Sparen vertiefen, Preisstrategie vor wirksamer Modellwahl prüfen |
| Bauen und Freizeit · BP-018, BP-021, BP-047 | Gebäude und Gartenobjekte platzieren, bezahlte Farben für Wand, Sitzfläche, Gestell, Schirmstoff und Mast getrennt wiederverwenden, zwei Stofffarben in drei Mustern verteilen, Stühle und Schirm einzeln auf die Wiese stellen und dort sitzen | Weitere Oberflächen, eigene Karten für Tisch und Kübel, Möbel einlagern. Danach eigene Wände, Räume und Badebecken mit Wasserbilanz |
| [Hofleben](docs/Entwicklung/Hofleben.md) · BP-055 bis BP-059, BP-072.04, BP-090 | Hunger, Durst und Müdigkeit im Hofalltag berücksichtigen. Den Hof nach einer Gegenüberstellung an eine neue Leitung übergeben | Freiwillige Wünsche und Stimmungen, Einladungen, Beziehungen und Familien ausarbeiten. Die Hofübergabe mit Generationen, Beteiligung und Übernahme durch Dritte verbinden |
| Berufswahl · BP-035.04, BP-073, BP-074 | Eigene Blumen binden, auf den Tisch stellen oder am Hofstand verkaufen | Verpackung und Vorlagen ergänzen. Die 18 Berufsprofile bleiben geplant |
| Leistung und Langzeitspiel · BP-117, BP-141 | Grafikeinstellungen wählen und vorhandene Höfe weiterführen | Große Höfe im direkten Vergleich messen, den Langzeitlauf mit aktiven Betrieben und die höchsten Grafikstufen auf geeigneter Hardware prüfen |

**Vollständig spielbare Abläufe liefern.** Die Fachbereiche bündeln offene Arbeiten nach Priorität und Abhängigkeiten bis zur [Abnahme der betroffenen Teilfunktionen](docs/Hofgarten/Funktionen.psv). Für jede Mechanik und jeden Inhalt zählt der [belegte Weg im Spiel](DEVELOPMENT_STANDARDS.md#abgleich-bei-jeder-änderung) bis zum nutzbaren Ergebnis. Katalogeinträge, vorbereitete Modellzugänge und Berufsprofile allein schalten keine Aktion frei. Fehlende Schritte bleiben im Register und in der Planung sichtbar.

## Was fehlt, damit das Spiel fertig wirkt?

Die Fertig-Liste sammelt, was beim Durchspielen aus Sicht einer Person ohne Vorwissen unfertig wirkt: Einstieg, erste Woche, erste Jahreszeit und zweites Jahr. Grundlage sind Durchgänge im Entwicklungsstand, keine Abnahme unter Windows. **P0** betrifft jeden Hof, **P1** fällt in den ersten Spielstunden auf, **P2** ist Feinschliff. Erledigte Punkte bleiben bis zur nächsten Freigabe mit dem Vermerk „In Entwicklung auf main“ stehen.

| Priorität | Was wirkt unfertig? | Registerpunkt | Stand |
|---|---|---|---|
| P0 | Ab dem zweiten Jahr fehlen Ziele. Das Geld wächst, neue Aufgaben und lohnende Ausgaben fehlen. Der Umsatz stößt an die Kaufkraft der Haushalte im Dorf | BP-094.08 | Offen, siehe [Balance](GAME_BALANCE.md) |
| P0 | Die Grafik erreicht das Zielbild nicht. Ein frisch angelegtes Beet ist in der Hofansicht nur ein kleiner runder Fleck | BP-101, BP-030.02, BP-136.07 | Grafik offen, siehe [Grafik und Spielgefühl](#nächste-ziele-für-grafik-und-spielgefühl). In Entwicklung auf main: Im Lernweg fährt die Kamera nach „Beete anlegen“ an das erste Beet heran |
| P0 | Niemand hat das Spiel unter Windows ohne Vorwissen vom Start bis ins zweite Jahr gespielt | BP-118.01, BP-136 | Offen, siehe [Abnahme](#weitere-offene-prüfungen) |
| P1 | Beim Programmstart erschien das Logo der Spiel-Engine | BP-118.02 | In Entwicklung auf main: eigenes Startbild |
| P1 | Die Jahreszeit wechselte still, obwohl sich Saisonpreise und das Sortiment des Fachmarkts ändern | BP-103.18 | In Entwicklung auf main: Hofpost und Talbote melden den Wechsel |
| P1 | Es gab keinen Titelbildschirm mit Hauptmenü. Das Spiel öffnete direkt den Hof | BP-006.03 | In Entwicklung auf main: Titelbild mit Weiterspielen, Spielständen, Einstellungen, Spielhilfe und Beenden. Eigene Zeilen für neues Spiel und Laden sowie Mitwirkende offen |
| P1 | Viele Einträge im Katalog sind nicht spielbar. Ziegen, Schafe und Bienen fehlen | BP-115.05 | Offen |
| P1 | Die Sprechblase der Einführung überdeckte Schaltflächen im Fensterkopf und die Beschriftung „Hofstand“ | BP-136.07 | In Entwicklung auf main: die Sprechblase sucht eine Lage neben dem Ziel, die keine Schaltfläche und keine Beschriftung verdeckt |
| P1 | Die Fenster für Garten und Gießen sind sehr dicht beschrieben | BP-105.05 | Offen |
| P2 | Auf Rechnern ohne deutsche Spracheinstellung stehen manche Dezimalzahlen mit Punkt, etwa „9.8 h“ neben „1,07 m/s“. Große Zahlen haben keinen Tausenderpunkt, etwa „10777 m zu Fuß“ | BP-105 | Offen |
| P2 | Einzahl und Mehrzahl passten nicht überall, etwa „1 Beete erntereif“ oder „1 Plätze frei“ | BP-105.06 | In Entwicklung auf main für Nachtruhe, Morgenrunde, Lager, Wege, Gruppen, Hofübersicht und Brunnen. Arbeitsplan, Handel, Betriebsfenster und Texte für das lokale Modell offen |
| P2 | Nach dem ersten Verkauf stand der Erlös als Kassenstand da | BP-136.07 | In Entwicklung auf main |
| P2 | Gelände, Hofverwaltung, Hofbuch und Bedienung unter „Mehr“ sowie Figur verfolgen und Kameramenü in der Kartenansicht zeigten beim Zeigen nur den allgemeinen Satz zur Auswahl eines Beets | BP-105.06 | In Entwicklung auf main: jeder Eintrag erklärt seinen Zweck |
| P2 | Neben dem Kompass der Karte stehen Blickrichtung und Neigung ohne Erklärung als „032° / 33°“ | BP-105.06 | In Entwicklung auf main: der Hinweis beim Zeigen nennt „Blickrichtung 032° nach Nordosten, Neigung 33° nach unten“ |
| P2 | Beim Zeilenumbruch rutschte eine Einheit allein in die nächste Zeile, etwa „21“ am Ende und „°C“ am Anfang der nächsten Zeile im Talboten | BP-105.06 | In Entwicklung auf main: Zahl und Einheit bleiben in allen Fließtexten zusammen |
| P2 | Mitwirkende und Lizenzen lassen sich im Spiel nicht aufrufen. Die Texte liegen nur dem Paket bei | BP-001 | Offen |

## Welche Arbeiten hängen voneinander ab?

Die [zehn priorisierten Spielproben](docs/Hofgarten/Prioritaeten.psv) legen die Reihenfolge der Abnahme fest. Für die fachliche Umsetzung gelten die folgenden Voraussetzungen und die [Prioritäten der Spielwelt](#prioritäten-der-spielwelt). Sie gelten auch für Vorschläge von Bloom Intelligence.

| Bereich | Voraussetzung und nächste Entscheidung |
|---|---|
| P0 · Preise und Belegung | In [Szenario I](ARCHITECTURE.md#wie-bleiben-preis-und-bestand-konsistent) bleiben für BP-115.03 und BP-066.07 weitere Belegungskonflikte und die Preisgrundlagen vor dem ersten Laden zu prüfen. Nach Versand oder Laden schützt der Hof beide Verkaufsbelege auch vor gemeinsamen Änderungen. [Bei Teilabholungen](docs/Weitental2/TESTING.md#betrag-und-stückzahl-bei-der-hausabholung) stimmt der Vertrag mit der eindeutigen Hausquittung überein. Bei parallelen Verträgen dieselbe Ware je Termin getrennt zuordnen. Eine doppelt belegte Gießkanne sperrt den Speicherweg. BP-066.08 zeigt den letzten Preiswunsch, das Gebot und den Erlös je Gespräch. Erst nach abgeglichener Versorgung und geschützten Preiszusagen folgen Anbieterstrategien in BP-066.08 und danach eine begrenzte Modellwahl in BP-081.04. |
| Lieferungen und Hofplanung | BP-066.06 und BP-106.02 zeigen bis zu vier Fristen, die erste offene Lücke und das heutige Gießrisiko je Termin. Vor dem Verkauf lässt sich die Menge für den [nächsten Abholabend](docs/Weitental2/TESTING.md#hoffläche-vertragsvorrat-saatplan-und-gerätehilfe) kürzen. Mehrere Verträge gegen denselben freien Bestand prüfen. Der Abholtag vergleicht Ernte, Weg und Entladen mit der verfügbaren Zeit. Der kommende Nachtfrost wird geprüft. Für BP-066.10 bleiben späteres Wetter, die künftige Arbeitszeit und abweichende Intervalle zu beurteilen. Ernteplan, Lager, Arbeitskarte und Kasse verwenden dieselben freien Mengen. BP-106.02, BP-091.07 und BP-071.09 trennen Erwartung, Zusage und Buchung. |
| Personal und Regeln | In BP-024.08, BP-025.13 und BP-079.02 Fristen, Wege, Qualifikationen, Gebiete und Reservierungen gemeinsam prüfen. Bei Freigabe den Hof neu bewerten. Eine Ablehnung muss Mittel und Werkzeuge frei lassen. |
| Hilfe und Garten | Mit BP-031.02, BP-065.14 und BP-111.02 die zweite Fahrt bei belegtem Saatziel unter Windows prüfen. Den ersten Verkauf, teilweise gesperrte Pinselstriche und die Rückkehr zum ausgewählten Beet mit BP-136.07, BP-136.08 und BP-134.01 prüfen. Beratung in BP-032.13 und BP-091.04 und BP-091.05 braucht belastbare Messwerte und ausführbare Maßnahmen. |
| Lokale KI | In BP-081.01 und BP-084.01 erklärt F1 das erreichte Zeitlimit. Nach dem [Gerätebenchmark](docs/Entwicklung/KI-Pruefungen.md#benchmark-im-gerätefenster) unter Windows mit CPU, GPU und Hybridbetrieb [Modellantworten je Gartenhilfe messen](docs/Entwicklung/KI-Pruefungen.md#wie-oft-erreicht-ein-modellvorschlag-das-spiel-rechtzeitig). BP-082.03 entzieht auch wartenden Gartenfragen die Freigabe. Die sechste Stufe Empfehlung, Tages- und Wochenbudgets sowie zwei konkurrierende Einmalfreigaben bleiben offen. In BP-080.04 und BP-091.08 erwartete und tatsächliche Wirkung vergleichen. Jede Fachfunktion bleibt ohne Modell spielbar. |
| Welt und Langzeitbetrieb | Nach der [Ausbauprobe](GAME_BALANCE.md#wie-viel-kann-das-dorf-abnehmen) die Wirkung von Teilverkäufen, Wetter und Haushaltsbudgets getrennt messen. In BP-083.05 Wissen je Person begrenzen und nach Alter gewichten. Vor dem Lastvergleich mehrerer Betriebe in BP-117.07 zuerst einen Betrieb in BP-086.03 über mehrere Jahre bilanzieren. |

Die [vier Ideen für neue Modellwege](docs/Entwicklung/KI-Pruefungen.md#welche-ideen-brauchen-noch-eine-entscheidung) bleiben Vorschläge. Eine vorhandene Modulzuordnung belegt keine Modellentscheidung. Persönliche Bedienproben und echte Hardwaremessungen bleiben gesonderte Abnahmen.

### Wie kommen Haus und Hofleben dazu?

Die [Planung für Haus und Hofleben](docs/Entwicklung/Hofleben.md) verbindet Bau, Floristik und Freizeit. BP-018.07 und BP-018.08 trennen die Vorschau von der Zahlung an Hauswand, Sitzfläche, Gestell, Schirmstoff und Mast. „Zuletzt“ bietet bis zum Laden je vier bezahlte Farben. Bei BP-021.08 bleibt die gewählte Sitzplatzlage erhalten, wenn du denselben Wunsch erneut prüfen lässt. Beim Umbau einer Terrasse sind die bestehende Sitzpause, der aufgestellte Strauß und der freie Rückweg zu berücksichtigen. „Hier sitzen“ auf der Stuhlkarte startet eine einzelne Pause am gewählten Platz. Die mit „Als Pausenplatz“ gespeicherte Wahl bleibt erhalten. BP-021.06 und BP-021.09 verbinden [Stellplatz und Pause](docs/Weitental2/SPIELTIPPS.md#was-kann-ich-einzeln-platzieren) am Tisch und auf der Wiese. Am Schirm die Windlast ablesen und durch Aufspannen oder Zuklappen den Schatten am Beet verändern (BP-018.12 und BP-046.01). Offen bleiben die Prüfung möglicher Sonnensegel und das Einlagern einzelner Möbel. Danach Wände, Räume und Möbel sowie Badebecken mit eigener Wasserbilanz prüfen.

Die [18 Berufsprofile](docs/Entwicklung/Hofleben.md#welche-entscheidung-jeder-beruf-ergänzt) bleiben Planung. Für den Verkauf eigener Sträuße folgen unterschiedliche Stiellängen, Verpackung und Vorlagen. Danach eine Bestellung zum Hochzeitstag mit einer Topfpflanze und einem Gartenpflegeauftrag vergleichen. Stand, Laden und Mischbetrieb über drei Jahre beobachten. Einzelaufträge, Nebenberuf und der Betrieb durch Angestellte müssen dieselben Schichten und Buchungen nutzen.

Café, Ferienwohnung und Fotoexport bleiben geplant. Private Besuche und Generationen sind [freiwillige Vorschläge](docs/Entwicklung/Hofleben.md#neun-vorschläge-ohne-freigabe). Zuerst Zugänge, Haushaltsrechte und die Übernahme bestehender Höfe klären.

<a id="master-auftrag-intelligente-spielwelt-vom-17-dezember-2026"></a>

## Prioritäten der Spielwelt

Die Tabelle ordnet den Auftrag zur intelligenten Spielwelt nach Fachgebiet und Abschnitt. Die Spalte Priorität beschreibt die Reihenfolge der Arbeit. Den Umsetzungsgrad zeigen die [Teilfunktionen](docs/Hofgarten/Funktionen.psv), die Reichweite der Modellanbindung das [KI-Verzeichnis](docs/Hofgarten/KI.tsv).

| Priorität | Registerpunkt | Abschnitt | Zuständiger Bereich |
|---|---|---|---|
| P0 | 115.03 Belegung, Gegenkonten und Teilübergaben nach jedem Schritt und nach dem Laden prüfen | 27, 28 I | Systemintegration |
| P0 | 066.07 Gemeinsame Preisrechnung für Markt, Haustür, Dorfrunde, Hofstand, Nachbargebote, Aufträge und Verträge absichern | 4, 20.1 | Wirtschaft |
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
| P1 | [Wirtschaftliche Balance](GAME_BALANCE.md) mit `--balance` | 11 | Balance |
| P1 | 094.08 Ausbauziele für das zweite Jahr und danach, erster Schritt 094.13 [Gäste im Tal](GAME_BALANCE.md#wie-viel-mehr-kann-das-dorf-mit-gästen-kaufen), zweiter Schritt 014.06 [Baugebühr für weitere Gewächshäuser und Schuppen](GAME_BALANCE.md#was-kostet-das-zehnte-gewächshaus), beide in Entwicklung auf main | 23, Lückenliste | Balance, danach Langzeitmotivation |
| P1 | 007.03 Spielprofile von Sandbox bis Experte | 24 | noch ohne Bereich |
| P2 | 086.03 Konkurrenzbetriebe mit eigenem Zustand | 7 | noch ohne Bereich, nach P1 |
| P2 | 083.05 Gedächtnis mit Gewicht und Verfall | 8 | Lokale KI |
| P2 | 071.09 Kennzahlen und Prognose in drei Szenarien | 11 | Wirtschaft |
| P2 | 062.05 Gebündelte Wege und Fahrten | 14 | Personal |
| P2 | 115.04 Schlanke Prüfung auf GitHub | 29 | Systemintegration |
| P2 | 065.25 Hofladen als Ausbau des Hofstands | 23, Lückenliste | Wirtschaft |
| P2 | 043.05 Wasserleitungen im zusammenhängenden Versorgungsnetz | 19 | Wetter und Infrastruktur |
| P2 | 034.06 Eigene Krone und Wuchsform je Obstart | Lückenliste | Vielfalt (Obstbäume), Grafik |
| P2 | 102.03 Modelle und Animationen für Hof- und Weidetiere | Lückenliste | Grafik (ruht), nach 052.02 |
| Fachpriorität | 025.13 Zonen, 068.02 Strom, 063.02 Herkunft, 062.04 Mietfahrzeuge, 086.02 Wettbewerb, 094.07 Freischaltungen | 15, 19, 17, 14, 7, 23 | Jeweiliges Fachgebiet im Register |
| P3 | Produktionsketten, Boden- und Wasserqualität (BP-040, BP-041, BP-044, BP-046), Seltenheit und Herkunft (BP-038, BP-063), regionale Entwicklung | 16, 17, 19, 23 | eigene Pakete nach P2 |

Für Preisrechnung, Haushalte, Verträge und Fachmarkt ist die Wirtschaft zuständig. Aufgabenwahl und Wege liegen beim Personal. Regeln und Ursachen gehören zum Gesamtsystem. Wetterwirkungen aus Abschnitt 18 bleiben bei Wind und Atmosphäre. Sie verändern Preise über Bestand und Ernte. Ein zweiter Knappheitsaufschlag entfällt. Die lokale KI darf nur eine vom Spielkern geprüfte Option vorschlagen oder im erlaubten Rahmen wählen. Modellwahl, Freigabe und tatsächliche Buchung getrennt prüfen.

## Vom ersten Verkauf zur eigenen Sorte im Dorf

Wer eine eigene Erbse züchtet, soll sie nach der Dorfschau und zwei bezahlten Lieferungen auf der Speisekarte des Gasthauses wiederfinden. Wer lieber gärtnert, kann jede Einladung ablehnen. Nach dem Laden zählt, ob Spieler ihr eigenes Vorhaben wiederfinden und den nächsten Schritt selbst wählen können.

[A · Regeln](#a--spielregeln) · [B · Einstieg](#b--einstieg) · [C · Wirtschaft](#c--wirtschaft) · [D · Dorfschau](#d--dorfschau) · [E · Wahlprojekte](#e--wahlprojekte) · [F · Abnahme](#f--abnahme)

**Planungsstand.** A1 bis F5 ordnen die 26 Aufgaben den [BP-Einträgen](Anforderungsregister.html) und den [zehn priorisierten Spielproben](docs/Hofgarten/Prioritaeten.psv) zu. Die [Hofhilfe](docs/Weitental2/TESTING.md#hinweise-zu-saat-zucht-und-vorrat) schützt Zuchtpflanzen und berücksichtigt die vorhandene Saat und den Lagerort. Die sechs Testhöfe bilden die Grundlage für A1–A5.

**Spielbare Schritte.** Für B2 bleiben Saat- und Chargenauswahl auf dem Rückweg erhalten. Bei B3 führt die Karte nach dem Hofaufbau zu drei freiwilligen Zielen oder direkt zum freien Spiel. Für B4 bietet der Schaugarten die Erbsenversuche zu Sorte und Wasser an. Eine eigene Beobachtung am Hof bleibt unabhängig davon möglich. C1 misst Stückzahlen und Kassenbewegungen je Startwert. Vor der Aussaat zeigt C2, welche Erntemengen voraussichtlich Abholungen decken. C3 vergleicht Lieferung, Kühlung und Verarbeitung derselben Charge mit Hinweisen auf betroffene Vertragstermine. C4 misst auf zwölf Höfen die Folgen für Verderb, Arbeitszeit und Geld. Der Versuch löst keine automatischen Aufträge aus. In D1 bis D4 führt die selbst gewählte Schaucharge zum Gasthausbrief und über zwei bezahlte Liefertage zur Speisekarte. Der Frühlingsgruß öffnet die Karte der gelieferten Linie. F1 kennzeichnet Reife, Kreuzungen und Feuchte. Für F2 und F3 stehen eine Hörliste und feste Kamerafahrten zur Verfügung. F4 vergleicht Handarbeit, Morgenrunde und Schichten. Die Chronik öffnet das Gericht der gewählten Linie. Der Fachmarkt unterscheidet zahlende Haushalte von Besuchern aus dem wachsenden Viertel. Bei der Gerätewahl zählt das gespeicherte Profil. Bei der Teilabholung zählt die Tragkraft der gewählten Person. Die Fachmarktkasse berücksichtigt die Rücklage der Haushalte bis zur Zahlung. Der Langlauf vergleicht Hof, Haushalte, Fachmarkt und Nachbarlieferungen mit und ohne Neuladen. Am Stand lassen sich zwei Preise ohne Zusage vergleichen. Auch bei abgebrochener Lieferung bleibt die jeweilige Charge bis zur Rückkehr zugeordnet. Der Saatplan trennt passende Ware und voraussichtliche Abholung. Solange eine Gartenkraft eine Aussaat betreut, bleibt das Beet vor dem Abbau geschützt. Bei freien Konturen bleibt der Drehpunkt erhalten. Für die Punktsaat zeigt die Vorschau Pflanzabstände und gemeinsamen Wurzelraum. Bei einem Personalauftrag schützt die Standortprüfung auch den bisherigen Eingang des Gewächshauses. Im Gasthausbrief lassen sich freie Chargen der eigenen Linie vergleichen. Für den Hof entscheidet der Spieler, ob er bei einer drohenden Vertragslücke lieber den Kühlvorrat verwendet. Im Gerätefenster bleibt nach einer zu späten Gartenantwort der Hinweis für die betroffene Hilfe neben dem Kurztest sichtbar. Die gemeinsame Bedienprobe vom Zuchtbuch bis zum zweiten Liefertag und Vergleiche auf Windows-Zielgeräten bleiben offen. B1, Aussagen echter Spieler zu B4 und die persönlichen Abnahmen in F bleiben offen.

**Reihenfolge und Aufwand.** Zuerst A mit P0. Nach A1 am unveränderten Stand B1 und die Ausgangsmessung für F3 ansetzen. Nach A5 folgen B, C und D parallel nach ihren Voraussetzungen. F1–F3 beginnen, sobald ihre Voraussetzungen vorliegen. F4 und F5 prüfen den letzten Kandidaten samt gewählten E-Projekten. Für eine eingearbeitete Person sind A bis D und F mit 22 Aufgaben auf 58–97 Personentage geschätzt, alle 26 auf 69–115. Nach A1 und A5 neu schätzen. Rekrutierung, Wartezeiten, größere Grafikproduktion und weitere Korrekturen kommen gegebenenfalls hinzu.

**Gemeinsame Probe.** Zuerst reproduzieren und bei bereits gelösten Fällen nur fehlende Gegenproben ergänzen. Erfolg, Sperre, Mangel, Abbruch, Doppelklick und Laden prüfen. Vorschauen buchen nichts. Menge und Preis bei Ausführung erneut prüfen. Alle Wege funktionieren offline. Ein Modell darf erklären, der Spielkern entscheidet über Bestand und Buchung. Je Aufgabe Stand, System, Testhof, Startwert, Spieltag, Minute, Erwartung, Beobachtung und Beleg festhalten. [Automatik](TESTING.md), sichtbares Windows-Paket und persönliche Spielprobe getrennt dokumentieren. Nur Testkopien, anonyme Notizen und keine Medienaufnahmen verwenden.

### A · Spielregeln

**P0 · 11–18 Personentage.** Als Orientierung für die ersten zehn Arbeitstage an Tag 1–2 A1 und die Gegenproben anlegen, an Tag 3–5 A2, an Tag 6–8 A3 und an Tag 9–10 A4 mit dem ersten Abgleich aus A5 angehen. Bei Zeitmangel zuerst die Kreuzung sichern.

- **A1 · Sechs Höfe sichern** · BP-115.02, BP-115.03, BP-118.01, BP-121. Windows 1.5.0.0 und Entwicklung getrennt erfassen. Erstverkauf, Saatmangel, Kreuzung, Kühllager, Übergabe um Mitternacht und Großbetrieb mit Inventar, Aufträgen und Kasse laden und wiederholen. A2–A4 vor Eingriffen prüfen. Fehlende Hardware offen ausweisen.
- **A2 · Kreuzung schützen** · Nach A1 · BP-038.06, BP-038.07, BP-066.06, BP-136.10. Tageshilfe, Morgenrunde, Personal, Sammelernte und Lieferplan verwenden denselben Befund mit Sperrgrund und Nächten bis Saatreife. Drei rechtzeitig reife Beete zu je zwei Stück, eines gekreuzt, ergeben vier frei lieferbare und zwei nur bei Aufgabe der Kreuzung. Abbruch und Laden erhalten sie. Wird der bestätigte Auftrag vor dem ersten Pflücken abgebrochen, bleibt die Kreuzung erhalten. Nach dem ersten Korb zählt der Rest als Frischware. Auch nach Laden und zwei weiteren Nächten steht dann keine Saat zur Wahl. Normale Ernte bleibt direkt. Der Hofhinweis ist für den Übergang zur Saatreife und für volle Saatlager mit der Tastatur geprüft.
- **A3 · Saatbedarf prüfen** · Nach A1 · BP-031.01, BP-031.02, BP-065.14, BP-136.08. Hilfe und Saatplan rechnen je Beet mit Fläche, Abstand und Vormerkungen. Für 4, 8 und 12 m² normal 1, 2 und 3 Portionen, eng 2, 4 und 6. Je eine zu wenig, genau genug und eine mehr ergeben 18 Vergleiche mit der Ausführung. Bestellte Saat getrennt zeigen. Die [Bedarfsprobe](docs/Weitental2/TESTING.md#saatbedarf-und-liefertermine-auf-dem-hof) verbindet Punktsaat, Einkauf und Rückkehr in derselben Sitzung. Teilabholung, Dichtewechsel und spätere Reihen neben bereits gesetzten Punkten weiter prüfen.
- **A4 · Lagerort beachten** · Nach A1 · BP-064.03, BP-065.15, BP-068.01. Drei gekühlte Stücke ergeben ohne Hausbestand null Marktware, mit zwei im Haus höchstens zwei. Direkt aus der Kühlung die Dorfrunde vergleichen oder für den Markt umlagern. Gebundene, gesperrte und verladene Ware ausschließen. Budget, Frist und Transportperson erneut prüfen. Bei Sperre einen Ausweg zeigen, keine Fahrt starten.
- **A5 · Übergaben abrechnen** · Nach A2–A4 · BP-111.02, BP-024.04, BP-065.09, BP-066.07, BP-115.03. Gemischte Bestellung an Personal übergeben, Pflege umplanen und abbrechen, zwei Fahrten über Kasse und Rampe prüfen. Vertrag, Küche und Verkauf konkurrieren um dieselbe Charge. Preiszusage über Mitternacht erhalten. Vor und nach Übergabe laden. Geld, Lohn, Bestand, Restliste und Arbeitszeit stimmen auch nach Doppelklick und verweigerter Zweitnutzung. Nur offene Reservierungen lösen. Es bleibt bei einem laufenden Vertrag. Die Kernproben prüfen die vorgesehene Chargenfolge nach dem Auflösen eines Straußes sowie Marktauftrag und Vertragsabholung am selben Tag. Eine persönliche Gegenprobe am Verkaufsstand bleibt offen. Preisbindung über Mitternacht, Heimweg bei voller Arbeitsliste und die Warnung vor einem Verkauf mit Vertragslücke sind automatisiert geprüft.

### B · Einstieg

**P1 · 10–17 Personentage**

- **B1 · Fünf Einstiege beobachten** · Nach A1 · BP-136.07, BP-136.09, BP-118.01. Fünf neue Personen verkaufen auf dem unveränderten Windows-Stand selbst gezogenes Gemüse. Nur Spielhilfe zulassen. Je Person Zeit bis zur Einnahme, Sackgasse, Fehlziele, Fragen und nächste eigene Absicht erfassen. Bedienfehler, unklare Regel und technischen Fehler trennen. Zweimal beobachtete Hürden zuerst angehen. Für F5 andere Personen einladen.
- **B2 · Sicher zurückkehren** · Nach A3, A4 und B1 · BP-133, BP-134.01, BP-136.03, BP-136.08. Beet → Saatplan → Einkauf → Beet und Kühlzelle → Liefervergleich → Charge erhalten Ziel, Filter, Scrollposition und Kamera. Ersatz für veraltete Ziele erklären. Maus und Tastatur bei 1280 × 720 und 1920 × 1080 auch mit großer Schrift prüfen. Pro Eingabe ein Ziel, sichtbarer Fokus, eine Hauptaktion und ein Ausweg bei Sperren. Kein verdeckter Betrag, ungewollter Auftrag oder Kameraschwenk bei Texteingabe.
- **B3 · Ein eigenes Vorhaben wählen** · Nach A2 und B2 · BP-094.09, BP-136.09, BP-136.10. Auf „Dein Hof läuft“ führen „Meine Sorte“, „Das Dorf versorgen“ und „Weniger Gießgänge“ zum Beetvergleich, zum passenden Absatzweg und zur Wasserbilanz. Freies Spielen bleibt direkt möglich. Höchstens ein Ziel anheften, wechseln, ausblenden und nach Laden wiederfinden. Entfällt das Beet, ein neues wählen. Bei Saatmangel zum Einkauf führen, bei fehlendem Budget keinen Verkauf versprechen. Warnungen bleiben sichtbar.
- **B4 · Sorten vergleichen** · Nach B2 und B3 · BP-038.13, BP-039.01, BP-043.03, BP-091.07. Im Schaugarten und am eigenen Hof zwei Erbsenlinien unter gleichen Bedingungen vergleichen. Gegenprobe mit gleicher Saat und zwei Wasserprofilen bis zum Verkauf. Ertrag, Güte, Verbrauch und Kosten über mehrere Ernten samt Abweichungen zeigen. Spieler nennen einen beobachteten Unterschied und eine Entscheidung. Keine Garantie aus einem Versuch, kein Übertrag zwischen Höfen.

### C · Wirtschaft

**P1 · 12–19 Personentage**

- **C1 · Ausgangsbilanz wiederholen** · Nach A5 · BP-071.09, BP-117.03. [Wachstum und Ausbau](GAME_BALANCE.md) auf zwölf gleichen Startkopien je 168 Tage getrennt messen, Hof 263 einzeln verfolgen. Vor jeder Variante neu rechnen. Je Artikel Anfangsbestand, Zugänge, Rohverkauf, Verarbeitung, Verderb und Endbestand abstimmen. Zutaten und fertige Produkte getrennt führen. Arbeit, operative Geldflüsse, Investitionen und Restkasse müssen sich reproduzieren lassen, Geld centgenau. Tage ohne Kaufziel belegen keine Langeweile.
- **C2 · Absatz vor der Saat zeigen** · Nach C1 und A3 · BP-106.04, BP-066.03, BP-066.06, BP-071.08. Ernterahmen, freie Lagerplätze, Frist, Güte, Zuchtzweck und Bindungen mit Quellen zeigen. Bei sechs erwarteten Erbsen und vier noch benötigten bleiben zwei ohne feste Abnahme. Unter **Verkaufswege** die freie Menge aller Güten, das erste Stück zum heutigen Marktpreis und die heutigen Zugänge zu den Dorfvorräten vergleichen. Bei offener Anfrage Güte, Frist und die nach Vertragsbedarf übrige Ernte gegenüberstellen. Die Vorräte aller Güten decken eine konkrete Anfrage nicht automatisch. Heutiges Budget garantiert keine spätere Zahlung. Nach Frost, Güteverlust, Reservierung und Laden neu rechnen. Unsicherheit kenntlich machen. Vorschau ohne Zeitverbrauch oder Auftrag.
- **C3 · Charge verwerten** · Nach C2 und A4 · BP-065.15, BP-068.01, BP-070.01, BP-071.01. Unter **Kühltechnik → Betrieb** die heutige Stufe pro Schuppen prüfen. Standort, eigene Preiswahl und tatsächlich transportierbare Menge beim Rückweg aus dem Dorfhandel erneut prüfen. Als Nächstes Lieferung samt Weg und Erlös, Kühlplätze und Kosten sowie Küchenzeit und Haltbarkeit gemeinsam vergleichen. Zwei Erbsen gleicher Güte, zwei Liter Wasser, freier Küchenplatz, eine Nacht und 2,75 € ergeben nach Bestätigung eine Suppe. Haltbarkeit laut Katalog 14 statt drei Tage. Fehlende Mittel oder Abnahme erklären. Erlös nur mit Angebot anzeigen. Auf main verkürzt der Glasheber die Wartezeit am vollen Herd, der Einmachtrichter sammelt den Abfüllverlust zu einem Restglas und die Flaschenbürste macht zurückgebrachte Saftflaschen wieder nutzbar (BP-070.04 bis BP-070.06, [Spieltipp](docs/Weitental2/SPIELTIPPS.md#obstwiese-und-einkochküche)). Als Nächstes Pfand und Rücknahme bei einzelnen Abnehmern, die Abkühlfläche im Bild und Topfreste in der Betriebsübersicht.
- **C4 · Wirkung messen** · Nach C1–C3 · BP-071.09, BP-094.08, BP-117.03. Die vorhandenen Läufe `--balance 12 168` und `--balance-teilmengen 12 168` um einen Versuch ergänzen. A spielt wie bisher, B mit Vorschau und identischen Aktionen. Beide Zustände müssen übereinstimmen. Nur im Test verarbeitet C ungebundene Paare vor Ablauf mit Rezept, Kapazität und belegbarer Nachfrage. Gegen A weniger Rohverderb in mindestens acht von zwölf Ausbauwelten. Insgesamt keine Mehrarbeit und kein zusätzlicher Produktverderb. Mindestens 95 % der Ernte und des positiven operativen Überschusses erhalten, bei null oder Verlust keine Verschlechterung. Sonst Regel ändern und erneut messen.

### D · Dorfschau

**P1 · 12–20 Personentage**

- **D1 · Eigene Charge wählen** · Nach A2 und B2 · BP-094.04, BP-038.08. Empfehlung erhalten. Unter „Andere Charge“ alle Posten der Klasse mit ID, Sorte, Herkunft, Frische, Punkten und Sperren zeigen. Neben einer namenlosen Premiumerbse und vier weiteren Posten bleibt die eigene Erbse der Güte A erreichbar. Nach erneuter Prüfung genau ein Stück der bestätigten Charge je Klasse und Schautag abziehen, auch bei Doppelklick.
- **D2 · Zum Saisongericht einladen** · Nach D1 und B3 · BP-094.10, BP-090.04. Die Einreichung einer eigenen benannten Erbsenlinie genügt ohne Medaille. Einmalig mit Verweis zum Zuchtbuch annehmen, vertagen oder ablehnen. Vor Annahme das Ende der nächsten vollen Erbsensaison zeigen. Bei fehlender Anbaumöglichkeit zur nächsten geeigneten Saison führen. Keine Reservierung, Rangstrafe, Vertragsänderung oder zweite Einladung nach Laden.
- **D3 · Zwei Liefertage zählen** · Nach D2, A5 und C2 · BP-094.11, BP-064.03, BP-066.07. Nur bezahlte Dorfrunden zum zugeordneten Gasthaus zählen. Vor Verbrauch die Linien-ID sichern, nach Buchung je Tag höchstens einmal ab einem Stück zählen. Vertragsbedarf kennzeichnen. Mischladung und Kühlware zulassen. Falsche Linie gleicher Güte, anderes Haus, Umlagerung, verweigerte Übergabe und zweite Tagesfahrt geben keinen Fortschritt. Keine Zusatzvergütung.
- **D4 · Speisekarte erhalten** · Nach D3 · BP-094.12, BP-090.01, BP-090.04. Nach dem ersten Tag laden, nach dem zweiten die Suppe mit tatsächlichem Sortennamen zeigen. Linien-ID, Abschlussname, Schau, Tage, Frist und Zustand dauerhaft speichern. Nach 65 weiteren Belegen und Jahreswechsel bleiben Karte und Chronik trotz 64er Lieferhistorie korrekt. Einmal im Folgejahr erinnern, Ausblendung achten. Keine doppelte Buchung, kein zweiter Eintrag, keine rückwirkende Forderung.

### E · Wahlprojekte

**P2 · zusammen 11–18 Personentage.** Erst prüfen, woran sich Spieler aus D erinnern. E1–E4 jeweils nach Nutzen und erfüllten Voraussetzungen auswählen oder zurückstellen. Freies Gärtnern bleibt ohne Teilnahme möglich.

**Wiederanbau am Gasthaus.** Die Speisekarte unter BP-094.12 öffnet im Folgejahr den freiwilligen Sortenwunsch. Für E1 im Spieltest beobachten, ob der Weg über Gericht, Zuchtbuch und Lieferung bei mehreren eigenen Linien verständlich bleibt. Die Auswahl zwischen mehreren Jahresprojekten bleibt offen.

- **E1 · Ein Folgeprojekt anbieten** · Nach B3 und D4 · BP-094.08, BP-090.02, BP-056.06. Drei Testhöfe erhalten zum Jahreswechsel höchstens ein passendes Angebot aus belegten Erfolgen. Sorte weiterziehen, Stammkunden versorgen oder Wasser vergleichen. Bei Flächenwechsel je m² rechnen, fehlende Vorjahreswerte neu erfassen. Ohne Medaille oder teuren Ausbau erreichbar. Auswahl, Stand und Ursprung nach Laden erhalten, Ablehnung folgenlos.
- **E2 · Zwei Alternativen einzeln prüfen** · Nach E1 und C4 · BP-039.01, BP-094.03, BP-094.05. „Mit weniger Wasser“ vergleicht Wasser je Stück bei mindestens gleicher Güte und gleichem Flächenertrag. Ernteausfall zählt nie als Rekord. „Stammgast“ verlangt zwei verschiedene Saisonwaren für denselben Haushalt mit echtem Budget. Bei Geldmangel bleibt der Wunsch offen. Beide ohne Zucht, Neubau oder Personal abschließen und in Chronik oder Tischkarte wiederfinden.
- **E3 · Lüftung erproben** · Nach E1 und C4 · BP-045.01, BP-071.04, BP-094.08. Nur die Nachrüstung testen. Hitzetage, Kosten und Nutzen vor Kauf zeigen. Gleiche Höfe eine Saison mit und ohne Lüftung vergleichen, tags öffnen und nachts vor Kälte schließen. Aufwand und Preis variieren, keinen Paketpreis übernehmen. Bei durchgehendem Vorteil oder Wirkungslosigkeit nachjustieren oder zurückstellen. Kleinen Freilandhof drei Jahre als Kontrolle führen. Auf main gibt es die Nachrüstung: Dachfenster von Hand, [Fensteröffner für 46 € und Schattiergewebe für 24 €](docs/Weitental2/SPIELTIPPS.md#das-gewächshaus-lüften-und-beschatten) mit Wärme und erfassten Hitzetagen vor dem Kauf (BP-045.06, BP-045.07). Die Kernprobe vergleicht vierzehn Sommertage desselben Hofs mit und ohne Öffner. Offen sind Preis- und Aufwandsvarianten, eine ganze Saison auf mehreren Höfen und der Kontrollhof.
- **E4 · Saisonwunsch beim Zuzug** · Nach E1, nur mit übernommenem Marktviertel · BP-058.13, BP-066.03, BP-094.08. Beim ersten Großdorf oder dem nächsten passenden Anlass einen Wunsch aus einem der vier kaufenden Haushalte anbieten. Mit drei, sechs und neun Starthäusern testen. Baustopp, fehlende Nachfrage, neue Ausweisung und Laden lösen keine Wiederholung aus. Besuch allein bewegt kein Geld. Ohne Viertel entfällt E4, E2 bleibt möglich.

### F · Abnahme

**P1 · 13–23 Personentage.** Die persönlichen Zielwerte sind Vorschläge für Spielproben. Automatisierte Klickfolgen ersetzen keine Beobachtung.

- **F1 · Zustände erkennen** · Nach B2 und A2 · BP-032.07, BP-103.03, BP-134.02. Reife, Kreuzung und Wassermangel durch Form, kurze Erklärung und optionale Markierung unterscheiden. Bodenmessung trennt Trockenheit von Staunässe. Frischernte, Saatgewinn und Verkauf bei Ausführung bestätigen. Kleinen und großen Hof bei Sonne, Regen und Dämmerung mit Vergrößerung und reduzierter Bewegung prüfen. Ziel sind acht von zehn Neulingen, die ohne Farberklärung und Ton richtig handeln.
- **F2 · Hörprobe durchführen** · Nach B2 · BP-104.01 bis BP-104.04. Acht Stücke und 39 Geräusche einzeln über Kopfhörer und Lautsprecher abhören und vermerken. 30 Minuten Regen, Gießen und Marktbesuche spielen. Bestätigung und Warnung bleiben unterscheidbar. Wiederholung, Ermüdung und Lautstärkesprünge festhalten. Stummschalten, Wiederaufnahme und Laden respektieren die Einstellungen.
- **F3 · Bildzeiten vergleichen** · Ausgangsmessung nach A1, Vergleich nach B2 · BP-117.02, BP-117.06, BP-133. Klein- und Lasthof unter Windows mit gleichem Gerät, Renderer, Profil und Auflösung vor und nach Änderungen prüfen. Auf dem Legion 5 mit RTX 3060 Laptop in 1080p beginnen. Sechs Fahrten nach Aufwärmen je dreimal. Je Fahrt den mittleren der drei FPS-Mittelwerte, langsamstes Prozent, Bildzeiten, Speicher und Hänger beim Rückwechsel dokumentieren. Ziele 60 FPS normal und 30 unter Last. Jeweils eine Einstellung ändern, weitere Geräte getrennt ausweisen.
- **F4 · Kandidat durchspielen** · Nach A5, D4, F1–F3 und allen gewählten Erweiterungen · BP-025.02, BP-024.04, BP-071.06, BP-117.04, BP-118.01, BP-121. Windows-Export offline mit neuem Hof und unterstützten Altstandkopien starten. Bei Übergabe, Jahreswechsel und Einladung speichern. Sicherung auf freiem Platz wiederherstellen. Drei Jahre simulieren. Modell aus und verspätete Antwort getrennt prüfen. Keine reproduzierbaren Abstürze, beschädigten Speicherstände, verlorenen Waren, Doppelübergaben oder ungeklärten Geldabweichungen zulassen. Preis, Schicht, Lohn, Linie und Chronik nach Laden abgleichen.

  **Personalvergleich zu F4 und B3.** Die gemeinsame Vorschau unter Team und Schicht ermöglicht zwei Einzelzusagen mit fünf Eingaben einschließlich Öffnen und Schließen. Beim Vergleichsweg mit Personenwechsel sind es sechs. Die persönliche Messung über einen ganzen Pflegetag bleibt offen. Denselben Tag von Hand und mit zwei qualifizierten Angestellten spielen. Fünf freie Pflegeaufträge verbrauchen 19 von 20 Litern nach Rücklage. Ein weiteres bereits vergebenes Beet nur einmal abrechnen. Um dasselbe Werkzeug konkurrieren, Schichtende und Abbruch prüfen. Eingriffe, aktive Bedienzeit, Spielminuten, Arbeit und Lohn getrennt messen. Ziel sind mindestens 25 % weniger manuelle Eingriffe bei gleicher Pflege. Bei vielen Korrekturen Auftragswahl und Wiederaufnahme prüfen.
- **F5 · Eigene Ziele beobachten** · Nach F4 · BP-136.07, BP-136.09, BP-094.08, BP-121. Zehn neue Personen ohne externe Hilfe einladen, drei erfahrene zusätzlich am fortgeschrittenen Hof. Ziele bei zehn Eingeladenen sind neun Erstverkäufe innerhalb von 20 aktiven Minuten, acht in eigenen Worten genannte Vorhaben samt nächstem Schritt und acht Wiederaufnahmen binnen zwei Minuten nach 48 Stunden ohne Erinnerungshilfe. Fehlende Rückkehrer getrennt zählen. Sieben möchten ohne Belohnung freiwillig weiterspielen.

  Die Dorfschau separat vorbereiten. Jede neue Person spielt zwei vergleichbare Überschusssituationen. Fünf beginnen mit Vorschau, fünf ohne. Verderb, Zeit und Verständnis vergleichen. Offen fragen, was sie von ihrem Hof erzählen würden. Die zwei häufigsten Hürden beheben und mit neuen Personen nachprüfen. Bleibt die Sorte trotz stabiler Technik unerwähnt, ihre Wirkung im Dorf überarbeiten.

## In welcher Reihenfolge wird der Hof weiterentwickelt?

Die folgende fachliche Reihenfolge ergänzt die nächste Runde für [teilweise spielbare Funktionen](Anforderungsregister.html). Die Beispiele zeigen, woran sich die nächste Verbesserung im Spiel prüfen lässt.

| Reihenfolge | Bereich | Nächste Probe |
|---|---|---|
| 1 | Freies Bauen und Gestalten | Zwei Stände nebeneinanderstellen, einen Weg an der Wand entlangziehen und die Kreuzung umbauen. Einen Abzweig im freien Bogen ausdrücklich verbinden und den Platz zwischen Weg und Beet anhand der Umrisse prüfen. BP-015.01, BP-021.02 und BP-030.02 |
| 2 | Bedienung und Hilfe | Am gewählten Objekt erkennen, welches Material fehlt, wie lange der Umbau dauert und was er kostet. BP-131.01 und BP-134.01 |
| 3 | Pflanzenwelt | Geschädigte Blätter auch bei niedriger Grafik erkennen und eine passende Pflege wählen. BP-032.07 und BP-032.12 |
| 4 | Natur | Die Ausbreitung von Wildblumen nach der Mahd und an feuchten Stellen verfolgen. BP-046.04 |
| 5 | Leben im Tal | Die Nachfrage einzelner Haushalte und die Anbauentscheidung eines Nachbarbetriebs über mehrere Tage vergleichen. BP-066.03 und BP-086.01 |
| 6 | Wirtschaft | Bei einem Verkauf sehen, welche Kosten und Zuschläge den Preis verändern. BP-066.05 |
| 7 | Personal | Nach einer Schicht den Lohn je Produkt und die übrige bezahlte Zeit nachvollziehen. BP-071.06 |
| 8 | Grafik | Bei der Gartenarbeit Hände am Werkzeug und den Stand der Figur mit schwerer Last am Hang prüfen. BP-102.01 und BP-102.02 |

<a id="entwicklungsauftrag-vom-17-dezember-2026-stand-je-abschnitt"></a>

### Wie wirken sich Einzelpunkte und Kaufanfragen auf meine Pläne aus?

Für BP-031.03 und BP-031.04 gilt der Mindestabstand im geteilten Freihandbeet in beiden Reihenfolgen zwischen Reihe und Einzelpunkt. Als Nächstes versetzte Einzelpflanzen an drei Teilflächen mit unterschiedlichen Kulturen prüfen. Ein zu enger Plan muss nach der Korrektur wieder nutzbar sein.

Bei BP-066.06 und BP-066.10 siehst du vor einer Kaufanfrage, an welchem Abend danach mehr Ware für den Hausvertrag fehlt. [Die Probe](docs/Weitental2/TESTING.md#reihen-kaufanfragen-und-abholbelege) verfolgt den Verkauf bis zur Bezahlung und zur Vertragsstrafe. Vor parallelen Lieferverträgen jedem Abholbeleg die richtige Zusage zuordnen und gemeinsam beanspruchte Ware je Termin nur einmal zählen.

## Offene Arbeit je Fachgebiet

Die Abschnittsnummern beziehen sich auf den Entwicklungsauftrag. Die [Fachquellen](docs/Hofgarten/Anforderungen.psv) und die [Abnahmekriterien je Teilfunktion](docs/Hofgarten/Funktionen.psv) bleiben vollständig maßgeblich.

| Abschnitt | Fachgebiet und nächste Abnahme |
|---|---|
| 3 | BP-121 und BP-123 für jede Mechanik am Spielnutzen prüfen. Eine reine Katalogkarte schaltet keine Handlung frei. |
| 4.1–4.3 | Bauentwürfe aus BP-017.01 bis BP-017.03 abschnittsweise speichern und freigeben (BP-017.04). BP-033 mit Zuständigkeiten, Zeitfenstern und Wasserbudget je Zone verbinden. Von der Betriebsübersicht BP-106.02 bis zur Ursache eines Engpasses springen. |
| 5–6 | Vorrang, Vertretung und Überstunden in BP-024.07 und BP-025.11 mit BP-025.12, Gebiet und Schichtende abgleichen. Betriebsregeln BP-079.01 um verknüpfte Bedingungen erweitern. Tageslimit, Rücklage und erneute Prüfung bei Bestätigung erhalten. |
| 7.1–7.3 | Knappheit, Bedarf und Vertrauen aus BP-066.01 bis BP-066.04 einmal einrechnen. Die Aufschlüsselung BP-066.05 auf alle Verkaufswege ausdehnen. Eigene Betriebe mit Standort und Kapital vor Wettbewerb um Kunden und Preise aufbauen. |
| 8–9 | BP-069, BP-071 und BP-072.01 bis BP-072.06 mit freiwilliger Sanierung und Betriebsaufgabe prüfen. Verschleiß und Wartung der Kühlzellen (BP-071.07) auf weitere Geräte ausweiten. Mietfahrzeuge, Rückgabe gegen Beleg und gebündelte Fahrten in BP-060 bis BP-065 zusammenführen. |
| 10–12 | BP-032, BP-040 bis BP-043 und BP-046 verbinden. Die Kohlpause nach Kreuzblütlern (BP-040.04, BP-040.05) ist auf main. Als Nächstes die Pause beim Teilen und Zusammenlegen von Beeten erhalten (BP-040.06) und Zwischenfrüchte auf den Boden wirken lassen (BP-041). Salzbilanz BP-043.03 über mehrere Ernten prüfen. Für BP-038 Herkunft und Saatposten erhalten, zertifizierte Herkunft mit BP-063.02 ergänzen. [Wurmkiste und Sieb über der Schubkarre](docs/Weitental2/SPIELTIPPS.md#wie-nutze-ich-sieb-und-wurmkiste-am-komposter) (BP-048.03, BP-048.05) sind auf main spielbar. Als Nächstes Herbstlaub zwischen Winterquartier und Rotte aufteilen (BP-048.04) und die Schubkarre mit Kompost für Ernte und Personal belegen. Kürbissaat je Frucht (BP-038.20) und Blühpläne (BP-038.22) laufen auf main im Spielkern. Als Nächstes Weltmenü und Saatgutbank für Kürbis und Blühplan öffnen. |
| 13–14 | Wetterfolgen BP-103.07 bis BP-103.13 bis zur Abrechnung verfolgen. Die [Solarreserve](docs/Weitental2/TESTING.md#solarstrom-für-die-kühlzelle) BP-044.09 und BP-068.02 versorgt die Kühlung. Die [Regenstation](docs/Weitental2/FRISCHE.md#wie-erreicht-die-regenstation-entfernte-beete) nutzt mit BP-044.08 die freigegebene Restladung für einen größeren Gießkreis. Als Nächstes den täglichen Energieverbrauch von der zeitgleichen Leistung von Kühlung BP-068.01, Pumpe und Gewächshaus BP-045.01 am gemeinsamen Anschluss unterscheiden. Pumpzeit verschieben oder freie Speicherleistung einsetzen und die gefährdete Lieferung bis zur Übergabe vergleichen. |
| 15–16 | BP-080 bis BP-087 offline und mit echtem Modell vergleichen. Bei BP-056, BP-058 und BP-094.03 Kaufverhalten und Erinnerungen den richtigen Haushalten zuordnen. |
| 17–18 | BP-088 und BP-089 um Vorsorge ergänzen. Freischaltungen aus BP-094.01 bis BP-094.06 und BP-038.10 auf weitere Fachgebiete übertragen (BP-094.07). |
| 19–20 | Bedienung BP-105, BP-106 und BP-130 bis BP-142 prüfen. Aus den Messwerten von Pflanzenrat, Wirkungsketten und Ertrag (BP-091.02, BP-091.03, BP-091.06, BP-091.07) auch Gewinn, Auftragsverzug und verpasste Lieferungen erklären. |
| 21 | Kredit- und Umweltregeln BP-007.01, BP-007.02 und BP-007.04 als Grundlage für Sandbox, Gemütlich, Ausgewogen, Realistisch, Experte und Individuell verwenden. Die übergreifenden Profile bleiben geplant. |
| 23–25 | BP-115.02 mit ausgeschalteter KI, Modellausfall, Dürre, Lieferengpass und Großhof mit drei Beschäftigten prüfen. Bei BP-024.06 Arbeitszeit, Lohn und Ehrungen über Bildraten und Schichten vergleichen. Persönliche Spielproben getrennt auswerten. |

## Vom trockenen Beet bis zur Abrechnung

- **Lieferungen** · Gesamtplan und Abholabend müssen dieselben freien Mengen verwenden. Ein späterer Überschuss darf eine frühe Lücke nicht verdecken. Eine für Saatgewinnung oder Räumung reservierte Fläche liefert keine verfügbaren Vertragsfrüchte. Abholung vor Verderb, Restmenge im Kompost und Abbruch einer Teillieferung prüfen. Bestehende Wochenabstände und Festpreise erhalten.
- **Vertragserweiterung** · Mehrere Abnehmer, Laufzeiten, Intervalle, Mindestgüte, Teilmengen, Preisbindung, Zahlungsziele, Verlängerung, Kündigung, Strafe und Bonus gemeinsam prüfen. Später Haushalte, Hotels und Handel als Vertragspartner ergänzen.
- **Personal** · Für Pflege, Stall, geplante Aussaat und Tagesplanung die Übergabe bei Dienstende prüfen. Wasserholen, belegte Kanne, Karre und Ernteschere dürfen andere Aufträge nicht doppelt binden. Verkauf und Lieferfahrten an Angestellte abgeben (BP-025.07) und Mira in die gemeinsamen Vertragsregeln aufnehmen. Mehr als drei Beschäftigte erst zulassen, wenn Aufgaben, Wege und Speicherung auch mit Gruppen und Leitung funktionieren.
- **Hühnerstall** · Futterautomat, Tanktränke, Einstreu und Brutnest (BP-050.04, BP-051.02, BP-053.01, BP-053.03) bedient bisher nur die Hofperson. Als Nächstes den Automaten in die Futterplanung des Personals aufnehmen, den Mist über den Kompost in die Beete bringen und eine ausgekühlte Brut bei fehlender Versorgung auch nach dem Laden genau einmal verwerfen. Beim Abriss Futter und Stroh nicht verlieren.
- **Küche** · Drei Rezepte vor Verbrauch vergleichen. Zutaten aus mehreren kleinen Ernten, Abholtermine und Verkaufspreise über ein Hofjahr beobachten. Reservierte Mahlzeiten schützen.

## Was verdient der Hof wirklich?

Die Betriebsrechnung (BP-071.01 bis BP-071.08) verwendet dieselben Buchungen wie Kasse, Bilanz und Anlagen. BP-071.09 zeigt das Ergebnis je m² bei gleichbleibender Hoffläche. Zeitanteile bei Zukauf, Kulturflächen und tatsächliche Arbeitsstunden getrennt ermitteln. Löhne über `LabourDone` je Arbeit zuordnen und genau einmal abrechnen. Siebentageprognose und tatsächlichen Verlauf täglich vergleichen. In BP-072.05 sollen neben Trockenheit und Fäulnis belegbare Sturm- und Lagerschäden versicherbar werden. Boden, Drainage und tatsächliche Verluste bei der Prüfung berücksichtigen. Die Hofübergabe BP-072.04 wechselt im Entwicklungsstand nur die Leitung und bucht nichts. Für Beteiligung und Übernahme durch Dritte zuerst Kaufpreis, Ausgleich privater Mittel und Gläubiger in derselben Bilanz gegenüberstellen.

## Welche Wirkungsketten kommen als Nächstes?

Das Hofbuch verbindet Trockenheit, Dauerregen, Spätfrost, Hitze und Starkregen mit Ernte, Kühlung, Preisen und Vertrauen. Gemeinsame Folgen verwenden dieselben Berechnungen.

1. Bei Hitze Verdunstung, Hitzelast und den Stromzuschlag der Kühlzelle von 5 % je Grad über 25 °C abgleichen. Sonnenbrand, Schattiernetz, Durst der Hühner und Frost nach warmen Tagen ergänzen.
2. Starkregen mit Hagelwarnung, Hagelnetzen und Hofpost prüfen. Eigene Regenmengen, Abschwemmung, Wasser in Senken, langsamere Wege und Verderb bei feuchter Luft ergänzen.
3. Wind, Sonne, Schatten, Gefälle und örtliche Wetterentwicklung mit Bodenfeuchte, Staunässe und Austrocknung am einzelnen Beet vergleichen. Prüfen, ob Spieler ohne Erklärung Wasserlieferung, Vlies und Drainage finden. Die [Wetterstation](docs/Weitental2/SPIELTIPPS.md#wie-warm-wird-es-morgen) misst auf main schon die Tagestemperatur am gewählten Standort gegen die Talprognose (BP-103.17). Als Nächstes Frostnacht und Regenmenge am Standort messen, die Station in der Welt zeigen und Wegweiser und Möglichkeiten auf sie verweisen lassen. Die [Bodentemperatur in Saattiefe](docs/Weitental2/SPIELTIPPS.md#wann-ist-der-boden-warm-genug-für-tomaten) warnt auf main vor der Aussaat von Wärmekeimern in kalten Boden (BP-103.15). Als Nächstes soll kalter Boden die Keimung verzögern.
4. Überangebot nach guter Ernte mit Preisverfall, vollem Lager und der Entscheidung zwischen Einkochen und späterem Verkauf prüfen.

## Was lässt sich in der Welt direkt bedienen?

Werkzeug, Kontextmenü und Inspektor (BP-134.03 und BP-134.04) verwenden dieselbe Fachregel für Bedarf, Kosten und Ausführung. Dachfenster, Fensteröffner und Schattierung des Gewächshauses stehen auf main im Rechtsklickmenü (BP-045.06, BP-045.07). Als Nächstes Tür des Gewächshauses, Tore und einzelne Möbel direkt bedienen und die Handgriffe am Gewächshaus in den Inspektor übernehmen. Geplante Arbeit am Objekt anzeigen, bevor die Figur dort ankommt. Den Rückweg nach einer Lieferung, beim Wechsel des Beets und nach einem gesperrten Pinselstrich prüfen. Für BP-136.09 und BP-136.10 nach dem ersten Verkauf Küche, Kühlung, Teich und Gewächshaus anschließen und die Hofsuche sichtbar machen.

### Wie lassen sich Objekte frei aufstellen?

**BP-014.05 und BP-134.05.** Ein Ziel ist die Stelle unter dem Mauszeiger. Beim Drehen der Kamera, Zoomen und späteren Laden bleibt die Stelle in der Welt erhalten. Fangpunkte und Kästchen nur nach ausdrücklicher Wahl verwenden. Bei einem Konflikt auf dem Wunschpunkt bleiben und die Ursache am Objekt erklären. Bezugspunkt und Ausrichtung in der Vorschau sichtbar machen.

- Beim Ziehen eines Hauses, einer Lampe oder eines Kübels den gegriffenen Punkt festhalten. Grundstück, Tür, Hindernis und laufenden Auftrag vor der Freigabe prüfen. Eine Drehung darf den Zugang nicht versperren.
- Im Entwicklungsstand öffnet ein Klick auf einen Stuhl oder den Schirm im Hof die eigene Karte des Stücks. Am Tisch lassen sich beide Stühle auf ihrer jeweiligen Seite per Klick, Millimeter und Winkel stellen. Auf der Wiese haben Stühle und Schirm eigene Standorte. Für Tisch, Terrassenkübel und Dekoration fehlen noch eigene Karten und die unabhängige Platzierung. Eine Vase braucht eine geeignete freie Auflage, ein Gerät einen passenden Anschluss.
- Bei einem Baum Neupflanzung und fachgerechtes Umpflanzen unterscheiden. Bei gezeichneten Wegen und Zäunen die Form, Anschlüsse und Kosten beim Versetzen erhalten. Bei fremdem Eigentum oder einer festen Anlage zulässige Wege und Grenzen nennen.
- Abnahme pro Typ mit zwei gleichartigen Objekten, einer besetzten Stelle, einer versperrten Tür, einer ungültigen Auflage und einem Abbruch. Nach Laden müssen Lage, Kennzeichen, Material, Nutzbarkeit, Wege und Buchungen beider Stücke stimmen.

### Wie lässt sich jedes Objekt einzeln konfigurieren?

**Teilweise umgesetzt · BP-134.05.** Eigene Hofobjekte, beide Terrassenstühle und der Schirm lassen sich im Inspektor einzeln benennen. Die Hofsuche öffnet die Karte des jeweiligen Möbelstücks auch ohne eigenen Namen. Bei gleichen Namen helfen Tischseite und Standort. Die Objektkarte zeigt das zugehörige Kennzeichen, wenn der Platz reicht. Offen bleibt eine direkt anwählbare Karte für jedes einzelne Objekt und jedes nutzbare Teil. Die Karte funktioniert auch ohne eigenen Namen und zeigt Eigentum, Material, Farbe, Lage, Ausrichtung, Zugang und passende Handlungen am Stück. Das gewählte Ziel bleibt bei einer Sperre erhalten. Ein Rückweg führt zur Gruppe. Nummernreiter zur Stückwahl entfallen. Die Kennung bleibt beim Umbenennen, Umstellen und Laden erhalten. Je nach Objekt lassen sich Form, Material und Farbe einzelner Teile, Nutzung, Standort und Ausrichtung wählen. Für fremdes Eigentum, natürliche Eigenschaften, laufende Arbeiten und feste Anschlüsse gelten die jeweiligen Fachregeln. Die Vorschau erklärt jede Sperre, zeigt Kosten und nennt einen möglichen nächsten Schritt.

**Design und Vorlagen.** Unter BP-018.07 und BP-018.08 passende Bauformen, Beschläge, Oberflächen, Farben und Muster je Teil kombinieren. Am Schirm lassen sich beide Farben als Wechsel, Paare oder Hälften kombinieren. Die Hofvorlage lässt sich am zweiten Schirm laden und abwandeln. Der erste bleibt unverändert. Unter BP-017.04 weitere Vorlagen und passende Übertragungen auf mehrere Objekte prüfen. Unpassende Kombinationen erklären und vor dem Kauf Alternativen anbieten. Einzelne Teile oder das ganze Objekt auf die Grundausführung zurücksetzen. Vorschau und Abbruch bleiben kostenlos. Bei einem tatsächlich beauftragten Umbau Material und Arbeit vor der Freigabe ausweisen.

**Technische Optionen.** Die Fachsimulation bestimmt die Wirkung. BP-068.01 vergleicht beispielsweise zwei Kühlzellen mit gleicher Ladung. Nach einer Änderung an einer Zelle nur dort Strombedarf, Kühlleistung und laufende Kosten prüfen. Ein geändertes Muster beeinflusst weder Verbrauch noch Haltbarkeit.

**Nächste Abnahme.** Beide Stühle einer bestehenden Terrasse gleich benennen. Über Weltklick, Suche und Tastatur jeweils die Karte desselben Stuhls erreichen. Nach „Zur Terrasse“ den anderen Stuhl wählen und die getrennte Zuordnung prüfen. Beide Stühle lassen sich auf ihrer Tischseite in Millimetern verschieben und in ganzen Grad drehen. Bei einem zu engen Platz den Grund prüfen und den Stuhl korrigieren. Einen Stuhl auf die Wiese stellen und den anderen am Tisch lassen. Vom Gartenstuhl zur Terrasse wechseln und beide Standorte prüfen. Beim Umzug der Terrasse muss der Gartenstuhl an seinem Platz bleiben. Am besetzten Stuhl die Sperre erklären. Beim zweiten nur die Sitzfläche ändern und den Preis einmal abbuchen. Nach Laden müssen Lage, freie Wege, Sitzbelegung und Farben stimmen. Dieselbe Auswahl an einem anderen Objekttyp prüfen, etwa an einem Ventil mit laufender Bewässerung. BP-010.02, BP-131.02 und BP-134.03 prüfen Rechte und Bedienung, BP-111.01 den Altstand und BP-141 den Aufwand auf einem vollen Hof.

## Wie kann das Dorf lebendiger werden?

- **Marktviertel** · BP-058.13 und BP-065.10 verbinden die Baugrenze mit Nachfrage und sichtbaren Besuchen. Den wetterabhängigen Besuchsplan bei voller Belegung auf Feinkollisionen an Türen, Engstellen und Regalen prüfen. Für eine mögliche Kopplung des Zuzugs an die Versorgung zwei gleich stark nachgefragte Viertel mit unterschiedlicher Erreichbarkeit vergleichen. Derzeit zählen freie Wohnplätze und die bestehende Nachfrage. Für Gewerbe, Versorgung und Dienstleistungen den Flächenbedarf, den Zugang und die Verkehrsfolgen vor und nach einer Umwidmung vergleichen. Zusätzliche Käufe brauchen nachvollziehbare Haushaltsbudgets.
- **Namenswahl** · Bei BP-058.14 einen Vorschlag für Ort und Person mit einem laufenden lokalen Modell prüfen. Nach einem Zielwechsel darf keine verspätete Antwort die neue Auswahl verändern. Beim nächsten Einzug müssen bestätigte Namen und bestehende Wege erhalten bleiben.
- **Weltvielfalt** · BP-006.02 und BP-011.02 erlauben wiederholbare Starts mit unterschiedlichen Fachmarktlagen. Bei der Gründung kann das Wetter an die Weltzahl gebunden bleiben. Für Hofvergleiche nach BP-103.03 und BP-115.02 Weltzahl, Spieltag, Saisonlänge und Wetterregel gemeinsam festhalten. Den Kartensprung nach BP-106.03 in jeder Zoomstufe prüfen. Weitere Landschaften und Infrastruktur bleiben offen. Für BP-012 beim Verlassen und erneuten Laden eines Randgebiets Eigentum, Weltpositionen und laufende Wege vergleichen.
- Wochenpläne der Haushalte mit Vorrat, Fixkosten, Sparen und saisonalen Anlässen verbinden. Am Fachmarkt Wartezeit, Lieferengpass, Angebotstag, Vorbestellung und Rückgabe gegen Beleg zusammen prüfen. Weitere Packungsgrößen und Reklamationen ergänzen.
- Tagesnachfrage über mehrere Tage beobachten. Die drei Nachbarbetriebe brauchen Ort, Kapital, Investitionen und Wettbewerb um Käufer. Zuerst einen eigenen Betrieb über mehrere Jahre bilanzieren, dann viele gleichzeitig messen.
- Vor einer wirksamen Preiswahl pro Anbieter Preisversuche mit derselben Ausgangslage vergleichen. Die Zusage gilt auch nach Ende des Angebots. Abgebrochene, verfallene oder geänderte Vorgänge benötigen eine neue Bestätigung.

## Was hält einen Hof auf lange Sicht spannend?

Hofchronik, Ansehen, Dorfschau und Stammkundschaft (BP-090.01 bis BP-090.04 und BP-094.04 bis BP-094.06) verbinden Entscheidungen über mehrere Jahre. Bei Erweiterungen Wertungen, Medaillen, Siegel und Spezialisierungen aus den Einträgen nachvollziehbar erhalten. Nächste Ziele sind Erfolge für Vertragstreue, gemeinsame Dorfprojekte, Ereignisse mit Vorsorge und weitere Teilnehmer bei der Dorfschau.

Die Zucht von Erbse und Buschbohne verbindet Saatposten, Kreuzung, Auslese, Stammbaum und Hofsorte. Reservierte Saat schützen (BP-038.17). Neue Erbanlagen nur anhängen, ihre gespeicherte Bedeutung erhalten. Für BP-038.09 Geschmack, Seltenheit und Sortenname über Dorfrunde, Stand, Markt, Nachfrage und Prognose hinweg prüfen. Danach weitere Kulturen, Zuchtlinien und Sortentausch im Dorf ergänzen.

## Mehr Vielfalt im Anbau

Der [Katalogbestand](docs/BloomContent/README.md) trennt erfasste Karten von ihrer Nutzung und Prüfung. Der [Sortimentsplan](docs/Entwicklung/Sortiment.md) verbindet Saatgut, Werkzeuge, Materialien und Dienstleistungen mit überprüfbaren Entscheidungen. Jede Ergänzung braucht Herkunft, Nutzen, Kosten, Bedienweg und eine Probe von der Beschaffung bis zur Wirkung.

<a id="ressourcen-auftrag-vom-17-dezember-2026-bestand-und-lücken"></a>

### Welche Ressourcen brauchen eine eigene Spielfunktion?

1. BP-115.05 · Lücken und Integrationsquote je Karte im Register und im Spiel zeigen. Vorhandene Mechaniken wie Blütenfrost mit der passenden Karte verbinden.
2. BP-034.04 · Pflaumenmus und Quittengelee mit den verfügbaren Chargen abgleichen. Weitere Rezepte für Pflaume, Aprikose, Pfirsich und Granatapfel sowie Dörren als eigenen Arbeitsschritt ergänzen.
3. BP-035.03 · Paprika und Cayenne-Chili als Kulturformen von *Capsicum annuum* mit Paprikagewürz und Chiliflocken sind auf main unter Linux geprüft. Als Nächstes eine eigene Blattform, eine Gewürzmischung aus mehreren Zutaten, Trocknen als eigener Arbeitsschritt, Pflücken nach Reifestand (BP-035.31) und Lose nach Schärfe (BP-035.41).
4. Die Floristik mit Lavendel und Sonnenblumen um Rosen und Lilien mit eigenen Blütenformen erweitern (BP-035.04). Haltbarkeit pro Stiel, Kühlung und Verkauf verbinden.
5. Imkerei mit Bienenvolk, Tracht, Bestäubung, Honig, Wachs und Kerzen (BP-052.01).
6. Gräser, Rasen und Heu (BP-035.05), Löwenzahn als Wildpflanze (BP-046.07).
7. Weidetiere auf einem allgemeinen Tierprofil (BP-052.02), dann Milch, Käse, Joghurt, Butter, Wolle und Garn (BP-054.01) sowie Tiermist und organischer Dünger (BP-048.02). Größtes Paket, berührt Personal, Bauen und Spielstände.
8. Hofhund und Hofkatze (BP-052.03), Cranberry im Moorbeet (BP-034.05).
9. Übrige katalogisierte Pflanzen, Tiere, Pilze und Geräte nach dem Register aus Schritt 1.

Für BP-035.02 gelten die [Katalogregeln](docs/Entwicklung/Kataloge.md). Anbau, Saat, Regalplatz, Ernteorgan, Weiterverarbeitung, Angebotsprüfung und Übernahme beim Laden gehören zusammen. Die Saat kostet höchstens 16 € und bleibt für dichte Pflanzung mit dem Startgeld erreichbar. Bei Kulturen mit Glasrezept passen Erntemenge und Glasbedarf zusammen. Neue Pflanzennamen auf Artebene belegen und die Zahl der Produkte in Chronik und Dorfschau abgleichen.

Für BP-034.03 und BP-034.06 Sorte, Baum und Frucht verbinden. Die wöchentliche Nachfrage je Frucht festlegen, damit neue Kulturen den Zufallsablauf für Wetter und Hof nicht verschieben. Eigene Fruchtformen, Winterfrost am Holz, Birne, Kirsche, weitere Apfelsorten und Topfpflanzen prüfen. Für neue Tierarten Versorgung, Stall, Personal, Erzeugnisse und Spielstand gemeinsam erweitern.

<a id="balance-mehr-spaß-die-herausforderung-bleibt"></a>

## Wie bleiben Einstieg und Ausbau ausgewogen?

Vor und nach jeder Änderung dieselben Ausgangshöfe mit `Tal.Tests.dll --balance <Welten> <Tage>` vergleichen. Beide Messreihen in [Spielregeln und Balance](GAME_BALANCE.md) eintragen. Das persönliche Urteil über Fairness und Spielspaß getrennt erfassen.

- **Einstieg** · Saatgut auf Anschreiben als Puffer erproben. Regelmäßig und nachlässig gepflegte Höfe mit Hitze, Gewitterguss und Hagel vergleichen. Bei BP-004.01 dauern die Stunden von 7 Uhr bis Mitternacht bei einfachem Tempo 17 Minuten. Löhne, Tagesziele und den Wunsch nach einstellbarer Tageslänge prüfen.
- **Wachstum** · Bei BP-010.01 steigt der Preis jeder weiteren Zukauffläche je bestehender Zukauffläche um 50 % des Grundpreises. Flächen tatsächlich nutzen und laufende Beetkosten, Schuppen, Kühlung und Personal im Vergleich berücksichtigen. Neue Ziele über das erste Jahr hinaus an der Rentabilität messen.
- **Gewächshaus** · Ausbau am Gebäude speichern und als Hofausbau buchen. Strom bis zum Versorgungsnetz über die laufenden Kosten führen. Klima unter Glas, Hitze, Frost, fehlenden Regen und Ernte gemeinsam prüfen. Die Ausbauprobe und den Wachstumsvergleich um dieses Ziel ergänzen.

## Nächste Ziele für Grafik und Spielgefühl

[Gestaltung im Garten](docs/Weitental2/GESTALTUNG.md) · [Materialien je Objektgruppe](docs/Weitental2/GRAFIK.md#poly-haven-in-der-spielwelt) · [Grafikleitfaden](docs/Entwicklung/Gestaltung.md)

- **Wege und Gebäude** · BP-021.03 und BP-021.09 mit Dach, Entwässerung und Sitzpause berücksichtigen. Mehrere Wegstücke innerhalb eines Meters verbinden und einzeln zurückbauen. Vorlagen und Preise erhalten. Türen, Kreuzungen, Grundstücksgrenzen und Hofeinfahrten in engen Gärten prüfen. Vor dem Kauf Transportart, Wegzeit, Material, laufende Kosten und Rücklage bei mehreren Baustellen zeigen.
- **Mischkultur** · BP-031.04 lässt zwei Arten in getrennten Pflegebereichen zu. Für eine Mischung im selben Bodenmeter müssen Wasser, Nährstoffe und Wurzelraum gemeinsam bilanziert werden. Reife, Schnitt und Ernte brauchen getrennte Bestände je Art. Für BP-135 die Auswahl in engen und überlappenden Ansichten mit der Rückkehr zur Morgenrunde prüfen.
- **Beetrand** · Bei BP-030.02 und BP-101.02 an schmalen Buchten den Übergang zwischen Gras und Erde aus der Nähe und in Bewegung prüfen. Sichtbare Kontur, tatsächliche Belegung und Kollisionsgrenzen getrennt vergleichen.
- **Pflanzabstände** · Bei BP-031.01 und BP-039.01 auf einem schmalen Beet dieselbe Anzahl per Hand und automatisch verteilen. Tatsächliche Wurzelkonkurrenz, Wasser und Ernte über mehrere Durchgänge vergleichen. Für BP-046.07 die Wirkung des Löwenzahns auf Bestäuber und Nachbarbeete getrennt prüfen. In BP-101.01 Bildzeiten und Grafikspeicher bei gleicher Kamera mit 2K und 4K messen.
- **Pflanzen** · Freie Beete, Umbau und Mischkultur gemeinsam prüfen (BP-030.01, BP-030.02 und BP-031.04). Wurzelraum und Mindestabstand bei Reife in schmalen Pinselbeeten und an Mischkulturgrenzen vergleichen. Schatten, Boden und Auswahl nach dem Versetzen aus Arbeitsabstand prüfen. Ernteplan bei Trockenheit gegen tatsächliche Ernte, Lager und Nachfrage abgleichen.
- **Natur** · Die Standortkarte BP-106.01 mit Windschutz BP-046.06, Böen BP-103.02, Niederschlag BP-103.03, Staub und Laub BP-103.10 und Feuchte BP-103.11 abgleichen. Am Blühsaum Nistplätze, Mahd und Wildbienen über mehrere Jahre beobachten. Tiefe Kamerapositionen neben Dachüberständen und Zierteilen prüfen. Pflege, Wind und Jahreszeit sollen am Wuchs erkennbar sein. Nach dem Laden bleiben Pflanzen wiedererkennbar.
- **Schaugarten** · Insektenflug und Kontaktverschattung aus BP-103.05 und BP-103.06 kontrollieren. Kopfsalat, Kürbis und Tomate vor und nach Laden vergleichen. Möhren und Radieschen am Laub unterscheiden. Fruchtstiele, Blattlicht unter Glas, Morgendunst, feuchte Furchen, Pfützen, Türschatten, Spiegelungen und Fernübergänge prüfen. Eigene Blattaufnahmen, Stammfüße, Griffpunkte, Hände und Stofffalten verbessern.
- **Ton** · BP-104.01 bis BP-104.05 mit eigener Hörprobe abnehmen. Die acht Musikstücke über mehrere Spieltage mit Lautsprechern und Kopfhörern beurteilen. Umgebung, Arbeit und Hinweise getrennt abgleichen. Windpfeifen in Düsen, den Brunnen beim Wasserholen und die eigenen Töne für Düngen, Jäten, Montieren und Demontieren (in Entwicklung auf main) dabei mit anhören.

<a id="wann-läuft-das-spiel-auf-godot-48"></a>

## Weitere offene Prüfungen

1. **Windows und Bedienung** · Ohne Einweisung mit Weg zeigen bis zum ersten Verkauf, drei Beeten, einem abgeholten Einkauf und vier verkauften Stücken spielen. Fachmarkt, Nachlieferung, Hofchronik und Handgriffe mit echter Maus prüfen. Bei BP-105.02 bis BP-105.04 und BP-131.02 die [Schaltflächen](docs/Weitental2/SPIELTIPPS.md#schaltflächen-lesen) bei großer Schrift, in 4K und mit Controller beurteilen.
2. **Lokale KI** · Bei BP-081.01 bis BP-081.03 und BP-084.01 echte Modellantworten getrennt von kontrollierten Tests auswerten. Im entpackten Paket Download und Offline-Start getrennt prüfen. CPU, GPU und Hybridbetrieb im sichtbaren Spiel messen. Je Gartenhilfe Versand, Warteschlange, Dienstzeit, Abholung und Ausgang erfassen. Die sechs Gerätefragen erlauben keine Zusage für die nächste Beratung. Drei Sekunden bleiben eine ausdrückliche Wahl. Gemma 4 E2B, Gemma 4 12B und Qwen4-35B-A3B nur auf geeigneten Geräten mit freier Reserve vergleichen.
3. **Grafik und Leistung** · Godot 4.8 .NET mit .NET 11 und Compatibility als Standard. Forward+ und das Beenden unter Vulkan gesondert prüfen. BP-101.04 und BP-117.06 vergleichen dieselben sechs Kamerawege auf dem Legion und der RTX 5080. Ultra+ darf mehr Rechenzeit und Speicher für sichtbare Verbesserungen verwenden. Die Simulation bleibt gleich. Modelllast getrennt ausweisen.
4. **Freigabe** · [Prüfablauf](TESTING.md), [Bestandsschutz](BESTANDSSCHUTZ.md), [Windows-Paket](BUILD_WINDOWS.md) und [offene Risiken](TECHNICAL_DEBT.md) abgleichen. Export, Prüfsummen, entpacktes Spiel und persönliche Abnahme getrennt belegen.

[Projektstand und Arbeitsbeginn](PROJECT_STATUS.md) · [Entwicklungseinstieg](docs/Entwicklung/Einstieg.md) · [Startseite](README.md)
