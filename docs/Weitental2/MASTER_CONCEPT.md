# Bloom & Prosper · Master-Konzept und Entwicklungsentscheidungen

[Spielbare Funktionen](../../WEITENTAL.md) · [Aktuelle Prioritäten](../../ROADMAP.md) · [Umsetzungsstand](../../FEATURE_REGISTRY.md) · [Prüfungen](TESTING.md)

Auf 576 m² beginnt der Hof mit Handarbeit. Der Garten lässt sich offline und im eigenen Tempo bewirtschaften. Wer den Hof ausbaut, entscheidet selbst, ob sich ein Weg, ein Gebäude, eine zusätzliche Arbeitskraft oder eine Maschine lohnt. Für jede Entscheidung müssen Aufwand und Wirkung auf diesem Hof erkennbar sein.

## Orientierung

Die [Spieltipps](SPIELTIPPS.md) erklären die Bedienung. Das [Register](../../FEATURE_REGISTRY.md) unterscheidet spielbare Funktionen, Teilumsetzungen und offene Arbeiten. Für die Veröffentlichung zählt das [Windows-Paket](https://github.com/themakina/Bloom-Prosper/releases/latest). Der Entwicklungsstand auf `main` kann darüber hinausgehen.

| Frage | Einstieg |
| --- | --- |
| Wie beginnt ein Hof und wie wächst er? | [Spielwelt](#ein-hof-in-einer-gemeinsamen-welt) · [Gestaltung](#den-hof-selbst-gestalten) · [Investitionen](#die-erste-entscheidung-nach-der-gemüseernte) |
| Wie greifen Pflanzen, Wasser und Wetter ineinander? | [Anbau](#vom-samen-zum-absatz) · [Wasserbedarf](#bodenfeuchte-und-wasserbedarf) · [Wirkungsketten](#wirkungsketten-zwischen-den-mechaniken) |
| Wie kommt die Ernte zu den Menschen im Dorf? | [Arbeitswege](#gartenarbeit-im-eigenen-tempo) · [Absatz und Lager](#vom-beet-zum-haushalt) · [Fischerei](#vom-teich-zum-markt) |
| Wie helfen Bedienung und lokale KI bei Entscheidungen? | [Bedienstandard](#verbindlicher-bedienstandard-für-die-sandbox) · [Tagesplanung](#individuelle-tagesplanung) · [Einkauf](#vom-bedarf-zur-verwendung) |
| Welche Ziele und Prüfungen gelten für die Entwicklung? | [Sortiment](#nutzen-neuer-gegenstände-und-pflanzen) · [Quellbestand](#verbindlicher-quellbestand) · [Ausbauziele](#nächste-schritte-in-der-entwicklung) · [Qualitätsmaßstab](#verbindlicher-qualitätsmaßstab) |

## Ein Hof in einer gemeinsamen Welt

Ein Spielverlauf gehört zu einem ausbaubaren Hof. Angrenzende Flächen vergrößern ihn direkt. Eine einzige Kasse, Person, Betriebsübersicht, Infrastruktur und Lagerwirtschaft gelten auf der gesamten zusammenhängenden Fläche. Die benachbarte Gemeinde und ihre Käufer existieren auf derselben Karte. Zusätzliche Speicherplätze sind optional. Mehrere unabhängige Spielerhöfe bleiben zurückgestellt.

Vorrang haben Spielqualität und ein stabiler Ablauf vom ersten Beet bis zum Ausbau. In der Entwicklung hängt die Freigabe nicht von einer vollständigen Migration aller Spielstandsformate ab. Innerhalb derselben Version bleiben Speichern, Laden und Fortführen laufender Arbeiten Pflicht. Bei nicht kompatiblen Formaten wird ein neuer Speicherbereich verwendet und der nötige Neustart beim Download genannt. Vorhandene Profile bleiben unangetastet.

## Rhythmus und Entscheidungen

BP-004 regelt den kontinuierlichen Kalender mit Pause und freiwilliger Ruhe. Auch wer die ganze Nacht arbeitet, erlebt den nächsten Tag. Wetter und Wachstum wechseln zum Tageswechsel. Schlaf stellt Kraft wieder her, während Hunger und Durst ansteigen. Der morgendliche Hinweis verknüpft bestehende Tätigkeiten mit der passenden Ansicht. Der Hinweis erteilt keine Pflichtaufgabe. Im Standardspiel bleibt der Hof erhalten. Die [Betriebsaufgabe](SPIELTIPPS.md#einen-ausbau-bezahlen) erfordert eine ausdrücklich gewählte Zusatzregel zur Sanierung.

BP-056, BP-066, BP-067 und BP-088 machen Eigenverbrauch, sofortigen Erlös und spätere Lieferung zu Alternativen. Wer auf eine Anfrage wartet, riskiert Verderb. Zeit, Käuferbudget, Güte, Lager und Wege begrenzen den Ertrag. Der Hof darf auch ohne Aufträge langfristig funktionieren.

### Ein Garten zum Weiterspielen

Die Gartenansicht soll Entscheidungen erleichtern. Vorrat, Pflanzenzustand und laufende Arbeit bleiben an den Hof gebunden. Im [Schaugarten](GRAFIK.md) lässt sich ein eingerichteter Hof mit regulären Mitteln weiterentwickeln. Die Figuren arbeiten zu den Bedingungen des Spielstands. Ein neuer Hof beginnt mit Handarbeit.

## Das eigene Zuhause

**Ausbauziel für das Hofleben.** Die [Lebenssimulation](../Entwicklung/Hofleben.md#lebenssimulation) soll freiwillige Tätigkeiten mit vorhandenen Ressourcen verbinden. Für einen Strauß zählen die tatsächlich verfügbaren Schnittblumen. Ein Café braucht erreichbare Plätze und eine Ferienwohnung wird erst nach der Reinigung wieder frei.

Der Garten bleibt auch ohne Besuche, Lebensziele oder Sprachmodell vollständig spielbar. Auf der Terrasse kannst du zwei Stühle einzeln färben und einen eigenen Strauß auf den Tisch stellen. Die [Planung für Bau und Hofleben](../Entwicklung/Hofleben.md) führt von frei beweglichen Möbeln und selbst gezeichneten Räumen bis zur Wasserbilanz beim Baden und zu gemeinsamen Aktivitäten. Die Einrichtung entscheidet über die tatsächliche Nutzung eines Raums. Ein privates Erlebnis ändert keine geschäftliche Preiszusage. Ältere Höfe behalten Eigentum, Kasse und laufende Aufträge.

**Berufe und Personal.** Die [18 geplanten Berufsprofile](../Entwicklung/Hofleben.md#selbstständig-arbeiten-und-aufgaben-teilen) verbinden eigene Arbeit, nebenberufliche Aufträge und die Übergabe an qualifiziertes Personal. Ein Beispiel ist der Strauß zum Hochzeitstag. Für den Auftrag zählen der zugesagte Termin, verfügbare Blumen, Arbeitszeit und der Weg zur Übergabe. Das Binden und Verkaufen eigener Sträuße ist bereits spielbar.

[Zur Übersicht](#orientierung)

## Gegenwart, Planung und betriebliche Freiheit

Der Hof liegt im heutigen ländlichen Deutschland. Nur Neubauten erhalten durchgehend moderne Formensprache. Ältere Häuser, erkennbare Sanierungen und zeitgemäße Details ergeben zusammen ein gewachsenes Dorf. Der Gasthof ist ein Treffpunkt. Bewohner haben eigene Adressen, besuchen den Markt, lassen Spaziergänge bei Regen aus und kehren nach einem Kauf mit ihrer Ware heim. Sichtbare Handarbeit beschreibt den Stand des Betriebs. Gebäude, Ausstattung, Kleidung und Geräte müssen dazu passen. Der Ort behält seine eigenen Anlagen. Auf dem eigenen Land entstehen Nutzflächen, Bauten und Maschinen aus tatsächlichen Aktionen. Atmosphäre, etwa der jahreszeitliche Vogelflug, ist als solche von wirtschaftlich geführten Tieren getrennt.

BP-017 und BP-140 trennen Entwurf und Ausführung. Das optionale Raster hilft beim Ausrichten. Vorlagen brauchen keine Kaufkraft. Sie enthalten Absicht und Geometrie, nie garantierte Preise oder Eigentum. Ein beauftragter Schritt braucht aktuellen Zugang, Geld und Platz. Ziel bleiben feinere Positionen und freie Winkel auch für andere Baukörper, vermessbare Grundstückskonturen, zusammenhängende Leitungen, variable Gebäude und zeitlich planbare Arbeitsschritte. Die heutige Ausführung erfolgt phasenweise von Hand auf Meterzellen.

BP-014 und BP-021 erlauben bei sechs Wirtschaftsgebäuden Winkel in 1°-Schritten. Der Schuppen wächst in zwei Richtungen. Für 40 Plätze werden 85 € je 4 × 3 m fällig. Eine Erweiterung kauft nur die Differenz. Der Zugang kann beim Umbau auf der bisherigen Türzelle bleiben. Der Hof beginnt ohne Wirtschaftsgebäude. Zeit und Material für Umbauten sind noch nicht simuliert.

BP-015 trennt einen erreichbaren Eingang von einem befestigten Zuweg. Auf Wunsch entsteht ein veränderbarer Entwurf zwischen Haustür und Gebäude. Die Strecke meidet fremde Flächen und Beete und berücksichtigt vorhandene Beläge. Man kann den Weg mit Punkten individuell umlegen oder weiterhin auf der Wiese laufen.

Mit „Punkte“ lassen sich Beetkonturen, Wege und Zäune ändern, solange sie geplant sind. Der Spieler sieht die Größe des Entwurfs sowie die Zahl nutzbarer Beete oder die kostenpflichtigen Zellen vor dem Auftrag. Abstände und Ursprung bleiben wählbar. Ein Trapez und ein L mit identischer Fläche können unterschiedlich viel Anbaufläche bieten. Eine Korrektur des Plans darf keine Ausgabe auslösen. Die tatsächliche Platzierung muss die Regeln für Eigentum, Boden und Zugang erneut erfüllen.

Für jede neue Investition sind Anschaffung, laufende Kosten, Zeitgewinn, verfügbare Ressourcen und eine manuelle Alternative zu vergleichen. Haushaltseinkommen, Kundschaft und Dorfaufträge bleiben nachvollziehbar. Der erste kleine Garten muss ohne Mitarbeiter und technische Anlagen tragfähig bleiben. Zusätzliche Mechaniken erfordern eine Prüfung am bestehenden Hof sowie auf größeren Flächen, einstellbaren Komfort und einen Test ohne Sprachmodell. Modellvorschläge durchlaufen dieselben Besitz-, Zeit- und Ressourcenprüfungen wie menschliche Aufträge.

[Entwurfsregeln, Geldbeträge und Einheiten](ARCHITECTURE.md) · [Kamera und Bedienung](UI_STANDARD.md) · [Prüfung im Langzeitbetrieb](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.16.md)

## Den Hof selbst gestalten

Der reguläre Start bleibt Handarbeit auf 576 m² mit Unterkunft, Brunnen, Saatgut, 32 € und kleinem Korb. Wege, Zäune, Beete, Wirtschaftsgebäude, Automatisierung und Schubkarre kommen erst durch eigene Entscheidungen hinzu.

Beete können als Rechteck, Pinselstrich oder geschlossener Umriss in die vorhandene Umgebung eingepasst werden. Bei Gruppen aus 2 × 2 m großen Beeten kann der erste Klick das Raster um einen Meter versetzen. Die Vorschau zeigt Nutzfläche und ausgelassene Stellen. Erst die Arbeit der Figur legt die einzelnen Beete an.

**In Entwicklung.** Der [feine Beetpinsel](SPIELTIPPS.md#wie-male-ich-ein-beet-oder-eine-mähspur) zeichnet die Pflanzfläche in Schritten von 10 cm. Die markierten Pixel bestimmen die Nutzfläche. Für die Belegung bleibt jeder berührte Quadratmeter reserviert. „Erde malen“ im Geländewerkzeug öffnet denselben Pinsel. Die Geländehöhe bleibt dabei erhalten. Der Rundpinsel für Höhenänderungen soll frei gezogenen Kurven auf dem bestehenden Meterraster folgen.

Kieswege, Pflaster und Holzzäune lassen sich gerade, als Kurve oder frei zeichnen. Bei Kurven geben Anfang und Ende die Strecke vor. Die Maus formt anschließend den Bogen. Der nächste Klick fixiert die Form. Erst „Strecke bauen“ beauftragt den Bau. Ungültige Strecken bleiben zur Korrektur sichtbar. Die letzte geeignete Strecke lässt sich im Werkzeug mit Strg + Z zurücknehmen. Die [Bauregeln](ARCHITECTURE.md) schützen Eingänge und verhindern doppelte Kosten an vorhandenen Anschlüssen.

Die strategische Kamera unterstützt gleitende Übergänge, Zoom zum Mauszeiger und Verfolgung der Figur. Verdeckende Gebäude werden beim Folgen durchscheinend. Die Wege, das wechselnde Licht an der Unterkunft, der Brunnen und der bewegte Wiesenbewuchs sollen in der Nahansicht die Orientierung erleichtern. Die grafische Abnahme bleibt Teil der Phase **3D Visual & Gameplay Polish**.

## Terrassen und Böschungen

Ein ebener Hof bleibt eine günstige und dauerhaft spielbare Wahl. Das Gelände wird auf Wunsch mit Handarbeit verändert. Die Höhen gehören zum selben Hof wie die Pflanzen, Wege und Gebäude. Erdarbeiten benötigen Fußweg, Zeit und bei Bedarf zugekaufte Erde. Der Vorrat wird hofweit abstrahiert. Ein Aushub erzeugt Material und keinen Verkaufserlös. Gültige Hänge bleiben zu Fuß nutzbar. Kieswege passen sich an. Ein angehobenes Beet erhält keinen künstlichen Ertragsbonus.

Mit dem [Geländewerkzeug](SPIELTIPPS.md#gelände-verändern) lassen sich Rechtecke oder Flächen mit einem Pinselradius von 1 bis 5 m formen. Der Standort und die Dauer der Arbeit sind sichtbar. Die Figur bearbeitet den Auftrag am Anfangspunkt. Nach dem Abschluss ändert sich die ganze Fläche in einem Schritt. Das ist eine bewusste Vereinfachung. Vor größerem Weltumfang haben eine nachvollziehbare Bodenbearbeitung, Wasserhaushalt und tatsächliche Zugänglichkeit Vorrang.

## Die erste Entscheidung nach der Gemüseernte

Ein kleines Grundstück in einer zusammenhängenden 3D-Welt soll ein dauerhaft tragfähiger Betrieb sein. Ein Weg zum Markt, trockene Beete und die Versorgung der Tiere konkurrieren um die Zeit der Figur. Der Kalender läuft um Mitternacht weiter. Pausen und Ruhezeiten sind freiwillig. Arbeit kann unterbrochen und später fortgesetzt werden. Betriebsmittel kosten Euro, Lagerplätze sind begrenzt und frische Ware verliert durch Warten an Verkaufszeit. Die Spielhilfe mit zwei Portionen Radieschensamen pro Tag sichert den Wiedereinstieg.

| Ziel | Investition | Laufende Entscheidung |
| --- | ---: | --- |
| Kleine Ernten ins Dorf bringen | 0 € | Je Weg eine Qualität wählen, kurze Haltbarkeit beachten |
| Häufige Laufwege verkürzen | 1 €/m² Kies oder 3 €/m² Pflaster | 1 bis 5 m Breite gegen Beetfläche abwägen. Wegtempo 2,45 oder 2,85 m/s |
| Mehr Lagerraum | 85 € pro Modul | 1 bis 3 Module je Achse zu je 4 × 3 m und 40 Plätzen, Zugang und Drehung vorab prüfen |
| Bewässerung | 110 € und 8 € je Filterwechsel | Reserve, Niederschlag und trockene Beete abgleichen. Nach 240 l begrenzt der Filter den Tagesdurchsatz |
| Wege begrenzen | 2 € je Zaunsegment | Grundstück gestalten und Zugänge für Arbeit und Verkauf offen halten |
| Größere Mengen tragen | 45 € | Großer Korb mit 14 statt sechs Plätzen. Mira nutzt ebenfalls diese Korbgröße |
| Seltener zum Haus zurückkehren | 135 € | Schubkarre für 24 Stück direkt erwerben. Die eigene Figur und qualifizierte Angestellte teilen sich eine Karre. Mira nutzt den Korb |
| Direktverkauf | 68 € | Regionale Abnahme mit 10 % oder eigenen Preis und konkreten Kunden vergleichen |
| Frisch halten | 85 € für den kleinsten Schuppen, 52,50 € je Zelle | Bis zu zwölf zusätzliche Kühlplätze je Ausbauschritt, getrennte Wege und laufender Strombezug |
| Stromkosten senken | 69,50 € je Solardach | Tagesertrag am gleichen Schuppen selbst verwenden |
| Reste verwerten | 19,90 € | Aus vier Resten und zwei Litern Wasser Kompost gewinnen |
| Parallel verkaufen | 18 € pro Schicht | Mira für bis zu vier Aufträge am selben Tag buchen |
| Hof erweitern | 95 bis 170 € Grundpreis | Angrenzende 576 m² kaufen oder vorhandene Flächen dichter nutzen. Pro bereits zugekaufter Fläche steigt der Preis um 50 % des jeweiligen Grundpreises |
| Tierhaltung | 96 € und 26 € für die erste Henne | Weizen und Wasser einplanen, Eier sammeln oder ab einem Hahn nachziehen |
| Haltbarkeit und Verarbeitung | 124 € | Preise und Zeit bis zur Fertigstellung mit frischem Verkauf vergleichen |

Ernten, Eier und fertige Gläser beanspruchen bereits beim Einsammeln Lagerplatz. Erst nach dem Rückweg zum Haus stehen sie für Verkauf oder Verarbeitung bereit. Die Anzeige im Handel kennzeichnet gebundene Mengen. Ein Verkauf reserviert die konkreten Chargen. Wer ihn nach Abholung abbricht, kann diese Ware nach ihrer Rückkehr ins Lager wieder verwenden. Für Markt und Stand holt die eigene Figur oder Mira die Ware am Haus ab. Direkte Zustellung ist auch aus einem bezahlten Kühlraum möglich. Die Minikarte zeigt die laufende Etappe. Die Zahlung erfolgt erst bei der Übergabe. Dadurch beeinflussen Hoflayout, Transportkapazität und Entfernung zum Stand den Nutzen jeder Anschaffung.

Eine erste Henne kostet mit Stall und Futter für eine Nacht 126 €. Wer genau 122 € für Gebäude und Tier ausgibt, muss noch Futter beschaffen. Dieses Liquiditätsrisiko ist Teil der nächsten Bedienprüfung. Tierhaltung bleibt freiwillig. Der direkte Gemüseverkauf finanziert unabhängig davon den Ausbau.

[Zur Übersicht](#orientierung)

## Vom Samen zum Absatz

Für BP-031 bis BP-046 und die angrenzenden Fachbereiche gelten die [15 Abschnitte des Botanikauftrags](BOTANIK_AUFTRAG.md) und ihre [Zuordnung mit Spielwerten, Quellen und offenen Abnahmen](BOTANIK.md). Die Namen bleiben recherchierbar, auch wenn ein Begriff mehrdeutig oder für den Anbau ungeeignet ist. Nur validierte Kulturprofile führen zum Kauf, Pflanzen, Pflegen oder Handel. Die 231 Namen erweitern den Zielbestand. Sie sind keine Zählung unterschiedlicher Arten.

Entscheidungen beginnen vor dem Kauf. Ein schneller Schnitt, eine länger lagerfähige Rübe und eine Saatportion nach zwei zusätzlichen Nächten bieten unterschiedliche Alternativen. Das Pflanzenbuch lässt den Spieler Kosten, Tagespreis, Bedarf und eigene Beobachtungen vergleichen. Der Hof beginnt mit 32 €, vier Portionen Radieschensaat und zwei Portionen Karottensaat, Unterkunft und Brunnen. Keine Erwerbs- oder Technikpflicht. Das Regelwerk für den Standort ist unabhängig von der Grafik einstellbar.

### Standort und Pflanzenentwicklung

Standort, Versorgung und Pflege verändern den Pflanzenverlauf. [Standort und Bewässerung](SPIELTIPPS.md#pflanzen-und-wasser) bleiben auch bei niedriger Darstellungsqualität auswertbar.

### Pflanzen während des Wachstums erkennen

Das Laub soll Möhren und Radieschen schon vor der Ernte unterscheidbar machen. Bei Tomaten und Erdbeeren bleiben die Blätter beim Übergang von der Knospe zur Frucht ausgerichtet. Vier Formen je Kultur lockern benachbarte Beete auf. Pflegebedarf, Erntemenge und Güte hängen von der Simulation ab. Die [Abnahme aus der Spielperspektive](../../ROADMAP.md) bleibt offen.

### Entscheidungen am Beet

Beetform, Laufweg und Saatdichte sind getrennte Entscheidungen. Der Spieler kann sich mit weniger Wasser für einen größeren Abstand entscheiden oder mit mehr Saat und Arbeit den Ertrag auf gleicher Fläche erhöhen. Bei engem Bestand senkt die Lichtkonkurrenz die Güte. Mangelt es an Stickstoff, Phosphor oder Kalium, verliert der Bestand außerdem den Mehrertrag. Je nach verbleibender Wachstumszeit hilft Kompost. Offener Boden lässt häufiger Unkraut aufkommen. Licht und Wind hängen vom Standort ab. Im Bestand verändern Wachstum und Abstand die Überschneidung der Wurzelräume. Für einzelne Pflanzen lassen sich Befall und Schäden verfolgen. Die Wechselwirkungen zwischen Licht, Krankheitsdruck und Wurzelkonkurrenz sind weiter zu prüfen. Eine Vorschau reserviert nichts. Die Dichte eines erteilten Auftrags bleibt bis zum Abschluss oder Abbruch stabil.

Tagesausgabe und Hofrat lesen ausschließlich vorhandene Daten. Keine erneute Preisziehung beim Öffnen, kein Verbrauch beim Ansehen, kein autonomer Auftrag durch einen Hinweis. Der Spielkern in C# berechnet die Empfehlung ohne Sprachmodell. Für zusätzliche Formulierungen und Vorschläge der lokalen KI gelten eigene Prüfungen. Fotoansicht und Zeitsperre greifen nicht in die Wirtschaft ein.

## Bodenfeuchte und Wasserbedarf

Ein Regentag ist als anhaltender Niederschlag für die ganze Region modelliert. Beim Wetterwechsel um Mitternacht füllt er die Wiese, offene Beete und die Wurzeln von Apfelbäumen. Eine reine Vorhersage hat keine Wirkung. Bei der Beschaffung eines Gewächshauses ist auch die spätere Wasserversorgung zu bedenken. Der Tank erhält Regen bei geöffnetem Zulauf über den Sammler. Die Pflanzen unter Glas bekommen davon nur etwas über einen tatsächlichen Gießvorgang.

Die Skala reicht von 0 bis 100. Jeder Wachstumsschritt braucht mindestens den genannten Wert und zieht ihn aus der Bodenreserve ab. Ist zu wenig vorhanden, pausiert die Entwicklung. Die Tabelle gilt für eine junge, noch wachsende Kultur bei voller Bodenreserve und anschließend trockenem Wetter ohne weitere Standort- oder Wettereffekte. Das sind Werte für die Spielbalance.

| Kultur | Punkte je Wachstumstag | Reserve nach Tag 1 | Tag 2 ohne weiteres Wasser |
| --- | ---: | ---: | --- |
| Lavendel | 35 | 65 | wächst |
| Radieschen und Möhre | 45 | 55 | wachsen |
| Erdbeere und Sonnenblume | 50 | 50 | wachsen |
| Kopfsalat | 55 | 45 | wartet |
| Tomate | 60 | 40 | wartet |
| Kürbis | 65 | 35 | wartet |

Die [Bedarfsprobe mit acht Beetkulturen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests6/Pflanzenbedarf.txt) verwendet die tatsächlichen Katalogwerte. Handarbeit füllt bei Bedarf bis zur Sättigung auf. Die Automatik verteilt bei ausreichendem Vorrat im 4-m²-Beet die kleinste ganze Literzahl, die den Bedarf deckt. Bei feiner Dosierung oder abweichender Fläche zählt die genaue Fehlmenge. Eine unzureichende Teilgabe bleibt in der Tonne. Erneutes Gießen bei ausreichender Feuchte ist gesperrt. Ein einzelner Regentag allein löst keinen Fäulnisschaden aus.

Bei [Dauerregen](#dauerregen) können Staunässe und Fäulnis die Güte und die Menge der Ernte senken. Eine Drainage verändert die Schwelle für Staunässe. Die offene Prüfung BP-041 gilt dem Zusammenspiel von Boden, Entwässerung und Pflanzenart.

### Wasser je nach Beet einteilen

„Bedarf“ deckt die heutige Wachstumsgrenze. Mehr Vorrat kann spätere Wege sparen. Beim Gießen nach Zielfeuchte rundet die Kanne auf volle Liter. Solange genug Wasser da ist, gilt der Pflanzenbedarf als Untergrenze. Einzelgaben lassen sich auf 0,01 l genau einstellen. Die Sparrunde ist ein freiwilliger Entwurf. Sie bevorzugt die größte Zahl versorgter Beete. Welche Kultur zuerst kommt, entscheidet weiterhin der Spieler. Eine begonnene Arbeit bleibt geschützt. Für die Regenstation und für Apfelbäume gelten eigene Regeln. Die [Spieltipps zur Bewässerung](SPIELTIPPS.md#pflanzen-und-wasser) zeigen die Bedienung.

**Wasser aufteilen (BP-042.02, Prüffall auf `main`).** Von zwölf Beeten sind sieben trocken, drei versorgt und zwei für Aufträge eingeplant. Bei 28 l Bedarf und 20 l frei verfügbarem Wasser reichen 19 l für fünf trockene Beete. Die Teilmenge braucht eine eigene Bestätigung. Dabei bleibt 1 l frei und die Rücklage von 52 l ist geschützt.

## Wirkungsketten zwischen den Mechaniken

Im Hofbuch lassen sich fünf Wirkungsketten vergleichen. Trockenheit, Dauerregen und Spätfrost beeinflussen Ernten, Preise und Haushalte. Bei Hitze und Starkregen zeigt das Spiel die Auswirkungen auf dem Hof. Welche Folgen noch ausstehen, beschreibt der [Ausbau der Wetterregeln](#hitze-starkregen-und-weitere-folgen).

### Trockenheit

Wetter, Wasser, Pflanzen, Markt und Kundschaft greifen ineinander. Auslöser ist eine längere Zeit ohne Niederschlag. Die zwölf Glieder beginnen mit der Trockenperiode. Es folgen Wasservorrat, Verdunstung, Bewässerungskosten, Pflanzenstress, Erntequalität, Erntemenge, Marktangebot, Marktpreise, Kundenzufriedenheit, Rentabilität und Geschäftsbeziehungen. [So spielt sich die Kette](SPIELTIPPS.md#was-tun-wenn-es-lange-nicht-regnet).

**Grundsätze.** Die Wirkungskette nutzt Brunnen, Bodenreserve, Wachstumspause, Güteklassen, Tagespreise, Nachfrage der Haushalte und den Tagesbericht. Damit verknüpft sie Grundwasser, zusätzliche Verdunstung, Wasserlieferung, Folgen von Trockenstress, Knappheit im Tal und das Vertrauen der Haushalte. Jedes Glied nennt Wert, Einstufung, Ursache, Rat und ein Ziel im Spiel. Vorschau und Buchung der Wasserlieferung rechnen mit derselben Funktion, gebucht wird über die Hofkasse. Lesen verändert den Spielstand nicht. Auf Stufe **Aus** bleibt die Grundwirtschaft unverändert. Alle Kernprüfungen mit abgeschalteter Regel dienen als Vergleich.

**Stufen.** Vier Tage ohne Regen oder Schnee gelten als trockene Tage, sieben als Trockenperiode, zwölf als Dürre. Das Grundwasser beginnt bei 100 und sinkt je trockenem Tag um 2, 4 oder 6 Punkte, im Sommer um einen Punkt mehr, im Winter um einen weniger, höchstens bis 20. Ein Regentag bringt 12 Punkte zurück, ein Schneetag 6. Die Knappheit im Tal wächst ab der Trockenperiode täglich um Regelstufe mal Wetterstufe und klingt danach um 3 Punkte je Tag ab. Eine Wasserlieferung kostet je Liter 0,30 €, in der Trockenperiode 0,45 € und in der Dürre 0,60 €. Lieferbar ist die Menge, die dem Brunnen an diesem Tag gegenüber 72 Litern fehlt.

| Wert der Spielbalance | Leicht | Mittel | Stark |
| --- | ---: | ---: | ---: |
| Brunnen am Morgen bei tiefstem Grundwasser | 43 l | 28 l | 21 l |
| Zusätzliche Verdunstung je Tag bei Flachwurzlern, je Wetterstufe | 0,2 l | 0,3 l | 0,4 l |
| Güte sinkt um eine Klasse ab | 3 Stressnächten | 2 Stressnächten | 1 Stressnacht |
| Erstes Stück fehlt ab | 5 Stressnächten | 3 Stressnächten | 2 Stressnächten |
| Höchstens fehlende Stücke je Ernte | 1 | 2 | 3 |
| Knappheit im Tal höchstens | 18 % | 30 % | 45 % |
| Preisaufschlag höchstens bei flacher, mittlerer und tiefer Wurzel | 27, 18 und 9 % | 45, 30 und 15 % | 67, 45 und 22 % |
| Vertrauen eines Haushalts, der leer ausgeht, sinkt bis | kein Verlust | −5 | −10 |

Tiefer wurzelnde Kulturen verlieren die Hälfte der zusätzlichen Verdunstung. Beete unter Glas sind ausgenommen. Ein Stück je Ernte bleibt immer. Verarbeitete Ware folgt dem Preisaufschlag ihrer Zutat zur Hälfte. Ab 10 % Knappheit fragt jeder Haushalt ein Stück mehr nach. Ein Haushalt, der in der Knappheit Ware bekommt, gewinnt je Tag einen Vertrauenspunkt, bei guter Güte zwei, höchstens 10. Jeder Punkt hebt oder senkt sein Gebot um ein Prozent. Ohne Knappheit nähert sich das Vertrauen alle fünf Tage um einen Punkt der Mitte. Voreingestellt ist **Leicht**, auch für ältere Spielstände.

### Dauerregen

Auslöser ist Regen an mehreren Tagen hintereinander. Die zwölf Glieder sind anhaltender Regen, gesättigter Boden, Staunässe an den Wurzeln, Entwässerung, Fäulnis, Erntequalität, Erntemenge, Marktangebot, Marktpreise, Kundenzufriedenheit, Rentabilität und Geschäftsbeziehungen. [So spielt sich die Kette](SPIELTIPPS.md#was-tun-wenn-es-tagelang-regnet). Ein Nässewert von 0 bis 11 steigt je Regentag um 3 und sinkt je Tag ohne Niederschlag um 2, bei Schnee um 1. Ab 5 gelten nasse Tage, ab 8 Dauerregen, ab 11 Land unter.

Nach vier Tagen ohne Niederschlag liegt der Wert unter 5. Eine Trockenstufe und eine Nässestufe gelten deshalb nie zugleich. Ton staut Wasser schon an nassen Tagen, Lehm und Humus bei Dauerregen, Sand erst bei Land unter. Verdichtung und eine verderbliche Kultur kosten je eine Stufe, eine Drainage für einmalig 8 € je Beet bringt zwei. Steht ein bepflanztes Beet im Freiland über Nacht im Wasser, zählt die Kultur eine Fäulnisnacht. Beete unter Glas sind ausgenommen. Ein Stück je Ernte bleibt immer.

| Wert der Spielbalance | Leicht | Mittel | Stark |
| --- | ---: | ---: | ---: |
| Güte sinkt um eine Klasse ab | 2 Fäulnisnächten | 2 Fäulnisnächten | 1 Fäulnisnacht |
| Erstes Stück verfault ab | 4 Fäulnisnächten | 3 Fäulnisnächten | 2 Fäulnisnächten |
| Höchstens verfaulte Stücke je Ernte | 1 | 2 | 3 |
| Knappheit im Tal höchstens | 18 % | 30 % | 45 % |
| Preisaufschlag höchstens bei Haltbarkeit bis 5 Tage, bis 9 Tage und länger | 27, 18 und 9 % | 45, 30 und 15 % | 67, 45 und 22 % |

### Spätfrost

Auslöser ist eine klare Frühlingsnacht unter null, wenn die Saat schon im Boden ist. Die zwölf Glieder sind klare Frostnacht, gefährdete Beete, Aufwand für Frostschutz, erfrorene Triebe, Erntequalität, Erntemenge, erfrorene Apfelblüten, Marktangebot, Marktpreise, Kundenzufriedenheit, Rentabilität und Geschäftsbeziehungen. [So spielt sich die Kette](SPIELTIPPS.md#was-tun-bei-frost-im-frühling). Am Hof fällt die Nachttemperatur unter klarem Himmel 9 Grad unter die Tagestemperatur, unter Wolken 5, bei Regen, Nebel oder Schnee 3. Wer die Tageswerte liest, kann die Nacht also vorhersehen.

Unter 0 °C gilt eine Frostnacht, ab −2 °C Spätfrost, ab −5 °C strenger Spätfrost. Die Nachttemperatur hängt vom Standort des Freilandbeets ab. Senken, Schatten und nasser Boden machen es bis zu 2 Grad kälter, geschützte Lagen 1 Grad wärmer. Wärmeliebende Kulturen wie Tomaten erfrieren ab −1 °C, übliche wie Möhren ab −2 °C, abgehärtete wie Salat erst ab −5 °C.

Vlies für 3 € je Beet und Frühling hält die Nacht am Beet 4 Grad wärmer. Ein Apfelbaum blüht ab seinem sechsten Wachstumstag. Bei Spätfrost während der Blüte erfrieren in jeder Frostnacht Blüten. Jeder Fruchtansatz des Jahres trägt entsprechend weniger Äpfel. Mindestens ein Apfel bleibt je Ansatz. Im ersten Frühling eines Hofes werden Frostnächte nur gezählt. Beete unter Glas und reife Ernte sind ausgenommen. Ein Stück je Ernte bleibt immer.

| Wert der Spielbalance | Leicht | Mittel | Stark |
| --- | ---: | ---: | ---: |
| Güte sinkt um eine Klasse ab | 1 Frostnacht | 1 Frostnacht | 1 Frostnacht |
| Erstes Stück erfriert ab | 2 Frostnächten | 2 Frostnächten | 1 Frostnacht |
| Höchstens erfrorene Stücke je Ernte | 1 | 2 | 3 |
| Weniger Äpfel je Fruchtansatz nach Blütenfrost | 1 | 1 je Nacht, höchstens 2 | 2 je Nacht, höchstens 4 |
| Knappheit im Tal höchstens | 18 % | 30 % | 45 % |
| Preisaufschlag höchstens bei wärmeliebender, üblicher und abgehärteter Ware | 27, 18 und 9 % | 45, 30 und 15 % | 67, 45 und 22 % |

### Folgen für Markt und Haushalte

Ab dem Marktangebot laufen alle drei Ketten durch dieselben Mechaniken. Bei Dauerregen und Land unter wächst die Lücke der Nässe täglich um Regelstufe mal Nässestufe und klingt danach um 3 Punkte je Tag ab.

Nach jeder Nacht ab Spätfrost wächst die Lücke des Frosts um dreimal Regelstufe mal Froststufe und klingt danach um 2 Punkte je Tag ab.

Die Knappheit im Tal ist die Summe der drei Lücken, höchstens 45 %. Trockenheit verteuert vor allem flach wurzelnde Kulturen, Nässe leicht verderbliche Ware und Frost wärmeliebende Kulturen. Zusammen beträgt der Aufschlag je Ware höchstens 67 %. Mehrbedarf, Stimmung und Vertrauen der Haushalte folgen der gemeinsamen Knappheit. Treffen Trockenstress, Fäulnis und Frost dieselbe Ernte, zählt nur die größte Einbuße. Alle Ketten stehen im selben Fenster, und der Talbote nennt die gewichtigste Lage zuerst. Voreingestellt ist auch für Dauerregen und Spätfrost **Leicht**, ebenso für ältere Spielstände.

### Vergleich über zwei Spieljahre

Die [Mehrjahresprüfung](TESTING.md#wirkungskette-spätfrost-unter-linux) führt je Regelstufe zwei Höfe, einen je Startwert, die täglich gießen, ernten und verkaufen, fehlendes Wasser zukaufen, gefährdete Beete mit Drainage versehen und vor Frostnächten Vlies legen. Alle drei Wetterregeln stehen dabei auf derselben Stufe, und je Startwert erleben alle Stufen dieselbe Wetterfolge mit Trockenperioden, Dürren, nassen Phasen bis Land unter und Spätfrost.

Am Ende haben die beiden Höfe mit **Leicht** 3,8 % weniger in der Kasse als ohne Regeln, mit **Mittel** 2,6 % und mit **Stark** 6,1 % mehr, weil die Preisaufschläge die Einbußen übersteigen. Für Wasserlieferungen zahlen sie zusammen 259, 387 und 529 €, für Drainage je 112 € und für Vlies je 36 €.

Zwei nachlässig geführte Höfe, die nur jeden zweiten Tag gießen, jeden dritten ernten und weder Wasser zukaufen noch Drainage oder Vlies legen, verlieren dagegen 8,1, 10,2 und 11,5 %. Sie zählen etwa dreimal so viele Stressnächte, mehr als doppelt so viele Fäulnisnächte und 13 bis 14 Frostnächte am Beet statt keiner. Die Ketten belohnen also Pflege und kosten Nachlässigkeit umso mehr, je höher die Stufe ist. Die Werte gelten für zwei Startwerte und zeigen eine Größenordnung.

### Hitze, Starkregen und weitere Folgen

Bei [Hitze](SPIELTIPPS.md#was-tun-bei-hitze-im-sommer) zeigen Verdunstung, Bodenfeuchte und Wasserbedarf die Belastung der Kulturen. Je Grad über 25 °C brauchen Kühlzellen 5 % mehr Strom. Bei [Starkregen und Hagel](SPIELTIPPS.md#was-tun-bei-starkregen-und-hagel) kündigt die Hofpost den Gewitterguss nach heißen Tagen an. Hagelnetze schützen einzelne Freilandbeete.

**Geplant** sind weitere Folgen wie Sonnenbrand, der Schutz durch Schattiernetze und die Abschwemmung von Boden. Ein Überangebot nach guten Ernten soll die Preise drücken und das Abwägen zwischen Verkauf, Lagerung und Einkochen vertiefen. [Geplante Schritte](../../ROADMAP.md#welche-wirkungsketten-kommen-als-nächstes)

[Zur Übersicht](#orientierung)

## Gartenarbeit im eigenen Tempo

Auch beim Planen einer ganzen Runde führt die beauftragte Figur die Arbeit vor Ort aus. Im Arbeitsplan kann der Spieler eine bestehende Gartenfolge vor der Änderung in Ruhe prüfen. Er sieht die tatsächlichen Laufwege, die nötigen Brunnenstopps und die voraussichtliche Arbeitszeit. Das ermöglicht eine Entscheidung zwischen kurzen Wegen und einem besonders dringenden Beet. Bei Wasserknappheit bestimmt der Spieler selbst, welche Ziele Vorrang haben. Eine Empfehlung soll weder eigenständig die Reihenfolge ändern noch eine Versorgung garantieren.

Im Nahblick folgen Geräte, ausgesäte Körner, Gießstrahl und Anzeige demselben Arbeitsfortschritt. Beim Abbrechen oder Laden dürfen keine Güter oder Wasser unbemerkt entstehen. Das sichtbare Ausbringen ist eine Arbeitsanimation. Die mengenmäßige Buchung erfolgt einmal bei Abschluss. Die [Prüfung](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.13.md) unterscheidet den spielbaren Umfang von der noch offenen Abnahme auf Windows.

### Vom Beet zum Haus

Die Frage vor der Anschaffung eines Transportmittels lautet, wie viele Wege es auf diesem Hof tatsächlich spart. Zu Beginn fasst der Handkorb sechs Stück. Für 45,00 € bietet der große Korb 14 Plätze je Tour und zwölf weitere Vorratsplätze. Eine Schubkarre für 135,00 € trägt bis zu 24 Stück je Tour. Sie kann unabhängig vom großen Korb angeschafft werden. Allein durch den Kauf der Karre wächst der Vorratsraum nicht. Wer auf einem kleinen Hof nur wenige Stücke sammelt, muss nichts davon erwerben.

Die Ernte eines Beets behält ihre Herkunft. Wenn die nächste Ernte nicht mehr in den Korb passt, kehrt die Figur zum Haus zurück. Große Ernten können mehrere Ladungen erfordern. Reicht das Lager nicht, bleibt die Restmenge auf dem Beet. Waren in der Hand belegen bereits Platz und werden erst nach der Ablieferung verkäuflich. Droht das Lager voll zu werden, kann der Spieler die Reihenfolge ändern, nur passende Mengen vormerken oder die übrigen Pflanzen stehen lassen. Engere Aussaat, ein knappes Lager und ein längerer Weg zum Haus beeinflussen diese Entscheidung zusammen. Die [Vergleichsläufe](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.14.md) zeigen unterschiedliche Wege für das gleiche Erntevolumen.

## Vom Beet zum Haushalt

Eine Ernte entsteht im Garten, bleibt in der Hand gebunden und erreicht zuerst einen Lagerort. Vor dem Verkauf kann der Spieler tatsächliche Absatzwege nach Frist, Stückzahl, Weg und Erlös vergleichen. Ein Schuppen, eine Zelle, eine bezahlte Person und eine Photovoltaikanlage kommen erst nach der jeweiligen Investition hinzu. Jede davon muss einen Engpass verändern. Für eine Dorfrunde genügt der kleine Korb. [Ablauf und Entscheidungen](FRISCHE.md) · [Mechanikprüfung](../../MECHANIKEN.tsv).

### Eine Hofsorte wird im Dorf bekannt

Die persönliche Geschichte soll aus nachprüfbaren Handlungen entstehen. Wer eine Erbsenlinie züchtet und benennt, kann bei der Dorfschau die eigene Charge anstelle der Punkteempfehlung wählen. Die Teilnahme genügt für eine Einladung. Die Spielerin kann sie ablehnen oder später beantworten und behält ihre Freiheit bei der Anbauplanung.

Für die Speisekarte zählt das Gasthaus die tatsächlich bezahlten Liefertage dieser Linie. Eine Route, ein Vorschlag oder eine zweite Fahrt am selben Tag ersetzt keinen weiteren Liefertag. Die Dorfküche zahlt denselben Preis wie bei einer gewöhnlichen Übergabe. Der Hof erhält dafür einen bleibenden Eintrag mit Schau, Lieferdaten und Sortennamen. Der Eintrag überdauert die kurze Liste der einzelnen Warenbelege. Eine spätere Umbenennung ändert den damals veröffentlichten Namen nicht.

Die Chronik führt im Folgejahr von dieser Erinnerung zurück zur Sorte. Im Frühjahr und Sommer kann der Hof eine weitere Erbse derselben Linie an das Gasthaus verkaufen. Eine Umbenennung ändert die Herkunft der Erbse ebenso wenig wie den Namen auf der Speisekarte. Eine bezahlte Übergabe erfüllt den Wunsch einmal. Der Hof kann ihn auch folgenlos verstreichen lassen. Weitere Projekte setzen voraus, dass unabhängige Spieler die Verbindung zwischen Anbau, Dorf und eigener Entscheidung erkennen. [Abnahme und Grenzen](TESTING.md#die-eigene-erbsensorte-im-gasthaus)

### Entscheidungen vor der Nacht

Wer den Hof von Hand bewirtschaftet, kann direkt verkaufen oder die Ware im gekühlten Schuppen länger halten. Die Prognose zum Nachtabschluss macht sichtbar, welche heute fälligen Portionen von einer anderen Kühlstufe profitieren und ob die gemeinsame Kasse für weitere Schuppen reicht. Für eine blockierte Umlagerung kommen ein anderes Ziel, eine Rückfahrt oder ein direkter Verkauf infrage. Jeder Vorschlag bleibt änderbar. Es gibt keine automatische Ersatzfahrt und keinen stillen Kredit. [Spielablauf](FRISCHE.md) · [Technische Regeln](ARCHITECTURE.md)

## Vom Teich zum Markt

Die Fischerei ist ein freiwilliger zweiter Einstieg. Die Gemeinde stellt eine begrenzte Ressource bereit. Sie schenkt weder Ausrüstung noch einen privaten Teich. Bei einem Spielstand ohne Dorfsee erfordert dessen Ergänzung eine ausdrückliche Entscheidung. Falls Zugänge oder Flächen fehlen, bleibt die Welt unverändert. Ein eigener Teich steht unabhängig davon zur Wahl.

Zwei Arten konkurrieren um die freien Plätze. Schilf erleichtert die Pflege und begrenzt die Dichte. Die Entscheidung zwischen kleiner Anlage, getrennter Aufzucht und Marktverkauf hängt von Platz, Kapital, Zeit und der erreichbaren Nachfrage ab. Der Fang wird heimgetragen. Frische Ware, Weiterverarbeitung und Verkauf über Mira teilen sich den realen Bestand. [Regeln und Preise](ARCHITECTURE.md#gewässer-und-fischerei) · [Betriebsvergleich](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.15.md#zehn-jahre-am-teich)

[Zur Übersicht](#orientierung)

## Verbindlicher Bedienstandard für die Sandbox

Für jede bestehende und neue Mechanik gilt der [Bedienstandard mit Mechanikprüfung](UI_STANDARD.md). Ein Werkzeug beginnt mit einer Entscheidung, einer passenden Eingabe und einer klaren Auswirkung in der Welt. Zeit, Verbrauch, Preis, Reichweite, Grenzen und mögliche Sperren folgen den Regeln des Simulationskerns. Ein Entwurf kann geändert oder verworfen werden. Erst eine bestätigte Aktion darf einen Auftrag oder eine Buchung erzeugen. Das gilt auch für Automatisierung, Baupläne, Mitarbeiter und Vorschläge der optionalen lokalen KI. Schnelle Einzelarbeit wie das Anklicken einer erntereifen Pflanze bleibt direkt möglich.

Die Hauptleiste bietet Handarbeit und Grundfunktionen. Der ausgewählte Objekttyp bestimmt die Aktionen. Betrieb, Suche und Auftragsfenster verbinden Übersicht und Ort. Die erste konfigurierbare Maschine ist die für 110 € erworbene Regenstation. Traktor und Werkstatt benötigen weiterhin einen eigenständigen wirtschaftlichen Kreislauf. Im manuellen Start sind sie nicht verfügbar.

### Spielerführung

Anleitungen, Suche und Möglichkeiten teilen dieselben Tätigkeiten und Ziele. Hilfe folgt den tatsächlichen Regeln. Der Spieler entscheidet und erteilt den Auftrag selbst. Die Unterstützung ist pro Hof unabhängig von der Schwierigkeit wählbar.

### Individuelle Tagesplanung

Das [Modulverzeichnis](../../native/TalCore/BloomModules.psv) trennt erlaubte Vorschläge und geprüfte Aktionen. Bloom Intelligence unterstützt Preisgespräche, Tagesziele und Pflanzpflege. Die Spielregeln und die Prüfung vor der Ausführung liegen im Spielkern. Das [lokale Sprachmodell](SPIELTIPPS.md#lokales-sprachmodell-einrichten) ist freiwillig.

### Vom eigenen Ziel zur nächsten Handlung

Die erste Frage im Werkzeug ist, was man damit erreichen kann. Zeige Zustand, Voraussetzungen, Kosten, Bedienweg, Folgen und Alternativen am Ort der Entscheidung. Hilfe pausiert und führt zur vorherigen Ansicht zurück. Eine Erklärung, ein Tipp oder eine Suche löst keine Bestellung aus. Die Lernwege bleiben freiwillig und beobachten das echte Spiel. Neue Tätigkeiten brauchen einen verständlichen Eingang, Hinweise für gesperrte Zustände und einen geprüften Weg vom ersten Versuch bis zum Ergebnis.

Verbindlicher Referenzfall ist der Einkauf. Persönlicher Besuch, direkte Bestellung, eigene Abholung und beauftragte Lieferung nutzen dieselben Bestände. Das Sortiment wächst mit sinnvollen Anwendungen, Produktionsmitteln und Materialeigenschaften. Die Zahl der Angebote ist unabhängig von der Anzahl simulierter Arten. [Betriebswege und nächste Schritte](../../PROJECT_STATUS.md)

### Vom Bedarf zur Verwendung

Der Einstieg beginnt bei einem eigenen Vorhaben. In der Saatwahl lassen sich freie oder erst geplante Beete durchrechnen. Die Vorschau zeigt fehlende Portionen und eine passende Kombination aus Einzel- und Großpackungen. Dieselben Regale und Preise gelten für manuelle Entnahmen und einen geplanten Weg. Vor jedem Kauf bleibt der Spieler frei, nur einen Teil zu nehmen, die Wahl zu ändern oder abzubrechen. Nach der Ankunft führt ein Beleg zur nächsten passenden Tätigkeit.

Fachbegriffe führen von einem Beispiel zu zwei passenden Themen. Wo es der Sachverhalt erlaubt, sehen die Spieler dazu die Situation auf ihrem Hof. Lernwege dürfen ausgelassen werden. Eine Lücke bleibt sichtbar und verhindert keine Nutzung der Mechanik.

### Vom Engpass zur Entscheidung

Beim Eigenbau begrenzen verfügbare Baustoffe und die selbst gewählte Rücklage den Kaufvorschlag. Laufende Lieferungen und unbezahlte Wagen bleiben getrennt. In der Küche bestimmen verfügbare Güte, Gebinde, Herdplätze, Geld und Wasser den möglichen Ansatz. Dieselbe Regel prüft den Arbeitsauftrag. Beim Kompostieren bleiben Sammeln, Mischen und Sieben einzelne Handlungen. Ein Hilfesprung löst weder Verbrauch noch Finanzierung aus.

### Die Entscheidung am Regal wirkt bis zur Ernte

Maßstab für Bloom Experience und Bloom Quality ist der ganze Weg. Der Spieler erkennt, was er tun kann, welche Hilfe er braucht und was nach der Handlung anders ist. Kleine Handbetriebe bleiben tragfähig. Mehr Ausrüstung spart Wege, erfordert aber Geld. Die [Bedienung](UI_STANDARD.md) verbindet reale Ware, Aufträge, schaltbare Einrichtungen, Wasserbehandlung und Beetvergleiche. Herkunft, Messung, Kosten und mögliche Absatzwege bleiben unterscheidbar. Der freiwillige Versuch liefert eigene Beobachtungen. Ein Ergebnis löst keinen pauschalen Bonus aus. Finanzierungsrisiken sind abschaltbar.

[Zur Übersicht](#orientierung)

## Nutzen neuer Gegenstände und Pflanzen

Vor der Aufnahme ins Spiel braucht jede Ergänzung einen nachvollziehbaren Zweck und eine überprüfbare Folge. Dazu gehören Arbeitszeit, Verbrauch, verbleibende Fläche, Ertrag und Sicherheit ebenso wie Orientierung, Sichtschutz oder die Gestaltung eines Aufenthaltsorts. Eine neue Farbe oder Packungsgröße darf eine bestehende Funktion nutzen. Sie braucht keine erfundene Leistungssteigerung. Eine reine Auskunft muss zur Simulation passen und den Hof unverändert lassen.

Der [Sortimentsabgleich](../Entwicklung/Sortiment.md) verbindet Karten, Spielhandlungen und Abnahmefälle. Ein Eintrag im Pflanzenbuch allein gibt keine Sorte zum Anbau frei. Wirkung, Aufwand und Grenzen werden gemeinsam mit dem Bedienweg geprüft. Die vorhandenen BP-Prioritäten und Abhängigkeiten gelten weiter.

## Bloom Content und die Ziele für den Hofatlas

Die [32 Masterkataloge](../BloomContent/README.md) konkretisieren die bestehenden Themen. Für die Inhaltsgruppen gelten 25 Zielspannen. Weitere Ziele einschließlich individueller Züchtungen, 100–300 NPCs und mindestens 100 Konkurrenzbetrieben bleiben erhalten. Die Zahlen sind langfristige Richtwerte. Sie schreiben keinen Mindestbestand pro Veröffentlichung vor. Varianten brauchen einen fachlichen oder spielerischen Unterschied. Für Spielinhalte gelten die [zehn getrennten Nachweise](../Entwicklung/Kataloge.md). Ein neuer Name allein erhöht weder die Artenzahl noch den Implementierungsfortschritt.

Der [Hofatlas](../Entwicklung/Kataloge.md) und [Studio](../Entwicklung/Kataloge.md#bloom-studio) verwenden denselben Bestand. Der Referenzablauf reicht von der Sortenwahl über Wachstum, Partner, Lagerfrist und Gebinde bis zum Verkauf. Die sechs Maschinenmodelle sind planbare Vergleiche. Der Handstart bleibt unverändert. Übernahmen aus dem Archiv erfordern eine Einzelentscheidung. Schweine einschließlich aller Produkte sind ausgeschlossen. Die Gegenwart mit alten und neuen Häusern, ein erweiterbarer Hof, frei gestaltbare Anlagen und ein lokaler Spielbetrieb ohne Modellpflicht bleiben verbindlich.

Jedes weitere Paket verknüpft nur die für seinen Zweck nötigen Eigenschaften von Botanik, Ökologie, Wirtschaft, Gestaltung und Verhalten. Forschung ermöglicht neue Verfahren. Sie sperrt keine gewöhnlichen Werkzeuge. Für autonome Betriebe gelten dieselben Kosten, Ressourcen und Zutrittsregeln wie für den Spieler. Ein Ereignis braucht einen Auslöser in der Welt. Die optionale KI darf nur gültige, typisierte Vorschläge einreichen.

[Zur Übersicht](#orientierung)

## Verbindlicher Quellbestand

Für neue Arbeiten gilt der [Projektstand auf main](../../PROJECT_STATUS.md). Die Bestände im [Archiv](../../Historie/Dokumentation/README.md) dienen ausschließlich dem Vergleich. Bei jeder Version sind die [Git- und Funktionsprüfungen](../../BESTANDSSCHUTZ.md), die [Migrationsmatrix](../../MIGRATION_MATRIX.md) und die [Mechanikprüfung](../../MECHANIKEN.tsv) verbindlich. Archivstände werden niemals über das aktuelle Arbeitsverzeichnis kopiert. Ein Import schützt die Historie. Die Freigabe einer Spielmechanik verlangt zusätzlich einen nachgewiesenen Ablauf.

Bei Konflikten gilt zuerst der jüngste ausdrückliche Auftrag, dann dieses Konzept mit den aktuellen Fachunterlagen, danach der Quellstand und das Register. Für das getrennte Archiv Alpha 3 gelten eigene Übernahmeprüfungen. [Einzelentscheidungen](../Hofgarten/Archiv/README.md) halten die 3.124 Texte, 364 Hauptdefinitionen und den Quellvergleich nachvollziehbar. Archivquellen verändern weder den aktiven Umfang noch Kosten, Startwerte, Grafik, Bedienung oder Fortschritt. Ungeklärtes bleibt inaktiv. Eine gezielte Anpassung braucht einen konkreten Vorteil und einen Test auf dem heutigen Zweig.

Der [vollständige Simulationsentwurf](../Hofgarten/Systemauftrag-45.txt) bildet die fachliche Grundlage. Die [Zuordnung](../Hofgarten/Systembezug-45.psv) führt alle 45 Abschnitte auf bestehende Themen und Abnahmekriterien zurück. Die [Teilfassung](../Hofgarten/Systemauftrag.txt) dient dem Quellenabgleich. [Nächste Schritte](../../ROADMAP.md) · [Prüfung und Grenzen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.21.md)

Der [Entwicklungsstandard](../../DEVELOPMENT_STANDARDS.md) gilt für jede Änderung. Spielbare Funktionspakete, gezielte Prüfungen und knappe technische Nachweise haben Vorrang. Routinemäßige Bildvergleiche und Medienlieferungen sind keine Pflicht. Grafikqualität und die visuelle Abnahme unter Windows bleiben eigenständige Anforderungen.

### Regeln für die gemeinsame Simulation

Der Standardhof ist eine zusammenhängende, endlose Offline-Sandbox mit Handstart und variabler Bebauung. Verbindlich sind die ländliche Gegenwart und die festgelegten Ausschlüsse.

- Ein Begriff im Katalog, eine aus ihm abgeleitete Variante und ein konkretes Objekt müssen unterscheidbar bleiben. Die Simulation besitzt Bestand, Geld, Eigentums- und Zugangsregeln. Aktionen von Spieler, Beschäftigten, Automatik und vorgeschlagene KI-Aktionen benötigen dieselben Prüfungen. Beim Laden bleiben fehlende Angaben zur Vorgeschichte offen.
- Biologische, technische und wirtschaftliche Lebenszyklen teilen sich Zeit, Räume und Ressourcen. Für spezialisierte Zustände eigene Daten verwenden. Saat, Keimung, Ernte, Lagerung, Qualitätsentwicklung, Verarbeitung und Abgabe müssen mit den konkreten Eingängen erklärbar sein. Artenprofile und Vererbung bleiben verschieden. Auf `main` lassen sich einzelne Pflanzen im eigenen Freilandbeet [versetzen](SPIELTIPPS.md#wie-kann-ich-eine-einzelne-pflanze-versetzen). Bei Erbse und Buschbohne können Spieler eigene Linien [züchten und kreuzen](SPIELTIPPS.md#wie-züchte-ich-eine-eigene-sorte). Freie Pflanzorte über Beetgrenzen hinweg und die Ausdehnung der Vererbung auf weitere Arten bleiben Entwicklungsziele.
- Für jede Aktion sind Quelle, Menge, Einheit, Standort, Verfügbarkeit, Verbrauch, Ertrag, Rest und Geldfluss festzulegen. Ein Beleg ist kein weiterer Vorrat. Teilmengen behalten die Herkunft. Wiederholte Vorschauen verändern das Spiel nicht. Eine Zahlung braucht einen Anlass. Begonnene und beendete Übergaben bleiben über Mitternacht unterscheidbar.
- Die Reichweite muss im Register sichtbar sein. Die vier Haushalte verbrauchen Lebensmittel aus ihrem eigenen Vorrat. Variable Gebote und bezahlter Absatz ersetzen noch keine vollständige regionale Wirtschaft. Solarertrag am Schuppen ist von einem frei verschaltbaren Energienetz zu unterscheiden. Die Bilanz bezieht neben der Kasse auch Vorräte, Anlagen und Kredite ein.

## Zuständigkeit und Prioritäten

Die [124 lokalen Themen](../../FEATURE_REGISTRY.md) ordnen Quellen, verbindliche Entscheidungen, Prüfkriterien und Belege. P0 schützt Handstart, Spielfluss und Integrität. Die [47 Gruppen mit abweichenden Einstufungen](../../REGISTRY_AUDIT.md) erhalten jeweils eine eigene Begründung. Alle 2.226 verfügbaren Einzeltexte haben einen Themenbezug. Die fachliche Einzelabnahme und der Vergleich mit nicht überlieferten Originalständen bleiben offen. Verbindlich ist eine gemeinsame 3D-Welt. 2D-Vorgaben und Parallelwelten dienen nur dem Quellenvergleich.

## Anschauliche Simulation und überprüfbare Qualität

Die [30 technischen und 41 grafischen Prüfabschnitte](../Hofgarten/Qualitaet.psv) gelten dauerhaft in den dort benannten BP-Themen. Freigaben erfordern innere Konsistenz, sinnvolle Entscheidungen und [belegte Qualität](../../DEVELOPMENT_STANDARDS.md). Kritische Fehler zuerst beheben. Für jedes große Paket intern Code, Daten, Tests und Spielwirkung prüfen, Diagnosebefunde und menschliche Abnahme getrennt erfassen. Die Ausschlüsse und Inhaltsziele sind verbindlich. Für jede Übernahme aus dem Archiv ist eine Einzelprüfung erforderlich.

**Die gewachsene Region in der Gegenwart** verbindet ältere Häuser und Neubauten. Relevante Gebäude, Menschen, Arbeitsmittel, Wetter und Pflanzen werden gemäß dem Zustand der Welt dargestellt. [Der Schaugarten](GRAFIK.md) bleibt eine freiwillige, weiterspielbare Vergleichswelt auf einem freien Platz. Die sechs Grafikprofile von Niedrig bis Ultra+ regeln ausschließlich die Darstellung. Maßstab für die kommenden Pakete sind dieselben Orte aus mehreren Blickwinkeln, mit dokumentierten Kosten für verschiedene Geräte und unveränderter Simulationsbilanz. [Grundlagen der 3D-Darstellung](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/Spielidee.md#entscheidungen-der-3d-entwicklung) · [Interner Bericht](../../CODE_QUALITY.md) · [Risiken](../../TECHNICAL_DEBT.md)

[Projektstart](../../WEITENTAL.md) · [Aktuelles Register](../../FEATURE_REGISTRY.md) · [Statusabgleich](../../REGISTRY_AUDIT.md) · [Architektur](ARCHITECTURE.md) · [Tests](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.19.md)

[Zur Übersicht](#orientierung)

## Nächste Schritte in der Entwicklung

**Individuelle Pflanzorte prüfen.** Auf den versetzbaren Pflanzen innerhalb eines Beets aufbauen. Die Bedienung in einem kleinen und in einem dicht genutzten Garten bis zum Verkauf prüfen. Erst eine zusammenhängende Kette von Flächenentwurf, artspezifischem Abstand, Werkzeugeinsatz und Bodenbilanz über Ernteposition, Korb und Weg bis zum eindeutigen Ursprungsnachweis demonstrieren. Raster optional erhalten. Bestehende Beetbestände mit 18 Referenzkulturen, ihren Sorten, Feuchte und Verkauf vergleichen. Abnahme durch zwei verschieden geformte Anlagen mit gleicher Fläche, echter Bedienprobe, parallelen Wasserszenarien, unterbrochener Ernte und Wiederaufnahme. Anschließend Verarbeitung über Zwischenlager und Beschaffung durch gewerbliche Käufer ausbauen. Die [Betriebsproben](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.18.md) bilden die Referenz für Preis, Reichweite und Verderb.

**Regel für Veröffentlichungen.** Kleine Commits und unabhängige Tests bleiben Pflicht. Eine Auslieferung bündelt einen vollständigen, spielerisch neuen Ablauf von Planung und Finanzierung bis zu Ausführung, Folgen und Wiederaufnahme. Kern, Daten, UI, 3D-Darstellung, Ton, Varianten, Ökonomie, Fehler, Speicherung und Laufzeit gemeinsam prüfen. Neue Versionen erst nach dem Vergleich mit dem Vorgänger und der Prüfung der tatsächlichen Bedienung ausgeben. Bei technischen Grenzen bleiben der letzte belastbare Commit und präzise offene Arbeiten erhalten. Stabilisierungen können Bestandteil des nächsten Pakets sein.

### Sechs Ziele für die weitere Entwicklung

Die [Roadmap](../../ROADMAP.md) legt die Reihenfolge fest. Die folgenden Ziele verbinden jeweils mehrere Fachbereiche.

1. **Darstellung und Bedienung verfeinern.** Die Gartenroute bei eng benachbarten Nummern, auf großen Flächen und nach einem Tageswechsel prüfen. Die Prognose mit gleichzeitigem Verkauf durch Mira und an dicht besetzten Apfelbäumen abgleichen. Nach den Vergleichsmessungen am Dorfplatz den Zeichenaufwand nach Gebäuden, Pflanzen und Figuren aufschlüsseln. Weniger Details in der Ferne dürfen Wege und Käufer nicht verändern. Danach Tastaturwege, Schrift, Kontraste, überlagerte Fenster, Arbeits- und Rezeptvorschauen sowie die Bedienung bei vielen Aufträgen mit echten Spielerinnen und Spielern prüfen. Dazu Wegzeiten bei starkem Gefälle und das Arbeitsbild bei langen Aufträgen nachprüfen. Auf Windows 11 Erststart, lange Wege, Kamera an Hausecken, Eingangskollisionen, Schrittfolge, Interaktion im Dunkeln, Menüfokus, Stallgeräusche und Skalierung prüfen. Aktuelle 3D-Modelle und Animationen an den häufigsten Kameradistanzen verfeinern. Mögliche Übernahmen aus dem Alpha-Archiv einzeln an heutigen Entscheidungen und identischen Spielabläufen prüfen. Ein aktives 3D-Projekt genügt.
2. **Freier bauen und pflanzen.** Zehn weitere Kulturen als Beispiele für frei gesetzte Einzelpflanzen, Reihen und Mischbestände verwenden. Erreichbarkeit, Kronenraum, Wurzelbedarf, Handarbeit und Ertrag je Quadratmeter in denselben Entwürfen prüfen. Die Lücken im [Pflanzenbestand](Pflanzenbestand.tsv) nach Quellenlage schließen. Aufbauend auf den veränderbaren Punkten zuerst die Griffe bei überlagerten Fenstern, engen Abständen und sehr großen Flächen prüfen. Enge Nachbarschaften, Hofgrenzen und diagonale Zwischenräume vor kleineren Bauzellen und weiteren frei wählbaren Abmessungen prüfen. Den Wendebedarf späterer Fahrzeuge gesondert bewerten. Der [Vergleich der Anbaufolgen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.16.md) zeigt den Vorteil enger Saat auf gepflegtem Boden und ihre Kosten bei mangelnder Versorgung. Den Einfluss von Wasserknappheit, Wurzelraum und Licht in weiteren Wetterlagen prüfen. Den Wechsel von ebenen Flächen zu Terrassen auf Umwege und Mehrkosten prüfen. Geschwungene Wege, Umrisse und versetzte Beetgruppen in mehreren tatsächlich bewirtschafteten Hoflayouts vergleichen. Vor der Weltvergrößerung Ecken, Sackgassen und Zugänge nach einem Umbau prüfen. Variable Gebäudegrundrisse, feinere Winkel, weitere Beläge, Tore sowie Pflanzabstände, Wasserverlust, Nährstoffe und Konkurrenz pro Art bleiben Ausbauziele.
3. **Transport und regionale Wirtschaft.** Die an Einkäufe gekoppelten Geschäftskassen und den Lohnzufluss der Haushalte auf eine regionale Arbeitgeberrechnung erweitern. Nachfrage und Lagerwert über mehrere Betriebe abstimmen. Die [Wegvergleiche](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.14.md) mit 18 Radieschen und dem Mischgarten auf größere Bestände und Helferschichten ausweiten. Die Wege zwischen Ernte, Haus und Stand mit weiteren Lagerorten und Leerfahrten vergleichen. Kühlung, Lieferverträge, bedarfsgerechte Personaleinsätze und die Kulturwahl von Nachbarbetrieben weiterentwickeln. Ziel sind eigenständige Betriebe mit eigener Kapital- und Investitionsrechnung. Erst danach weitere generierte Dörfer und bei Bedarf nachladbare Flächen mit dauerhaftem Besitz. Leere Grundstücke bleiben vom Kauf eines bestehenden Betriebs getrennt.
4. **Bloom Intelligence im Betrieb prüfen.** Preisgespräche und verhandelbare Angebote mit Persönlichkeit, begrenztem Gedächtnis und prüfbarer Waren- und Geldbuchung ausbauen. Core bleibt offline ohne Modell. Für Enhanced, Advanced und Ultimate die lokale Ausführung mit llama.cpp und GGUF vergleichen. CUDA und CPU-/GPU-Mischbetrieb auf geeigneten Geräten prüfen. Zeitüberschreitung und ungültige Antworten führen zurück zur nativen Entscheidung. Grafik und KI teilen ein begrenztes Speicherbudget.
5. **Weitere vollständige Spielabläufe.** Für die Fischzucht Kühlung, Absatzgrenzen und Koexistenz mehrerer Arten vertiefen. Weitere Tierarten ohne Schweine, Zucht, Verwertung und Handwerk. Danach bezahlbare Alternativen zwischen Handarbeit, Dienstleistung, Miete und Maschinenkauf. Der erste Traktor braucht Einsatz, Betankung, Betriebsstunden, Verschleiß, Werkstatt und Wiederverkauf. Spätere Ernteketten schließen Transport und Anbaugeräte ein.
6. **Langfristige Welt.** Weitere Bedürfnisse und gewichtete Eigenschaften der Figuren, demografische Entwicklung, Naturereignisse, Diebstahlrisiko, Versicherungen, vernetzte Sensoren, Licht und Wasser, Genetik, Forschung, Tourismus, Betriebsnachfolge, Präzisionslandwirtschaft und modulare Versorgungsnetze. Studio, Development Center, Analytics, Chronik und Simulation Lab begleiten diese Systeme. Die Inhaltsziele dienen der langfristigen Planung.

## Verbindlicher Qualitätsmaßstab

Jede Änderung braucht eine Entscheidung des Spielers, präzise Voraussetzungen, Ressourcenbilanz, räumlichen Bezug, eine Alternative und einen Lebenszyklus bis zum Entfernen oder Verderb. Tests prüfen Erfolg, Abbruch, Mangel, Wiederherstellung und Wechselwirkungen. Funktion, Grafik, Spielspaß, Leistung und Windows-Freigabe werden getrennt bewertet. Eine fehlende Prüfung bleibt offen. Der [Quellnachweis für Weitental 1](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental/FEATURE_REGISTRY.md) bleibt nachvollziehbar. 2D-Primärdarstellung und kostenlose Startmaschinen sind ausgeschlossen. Getrennte Standorte bleiben zurückgestellt.
