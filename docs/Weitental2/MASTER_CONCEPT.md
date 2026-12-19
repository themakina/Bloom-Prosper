# Bloom & Prosper · Master-Konzept und Entwicklungsentscheidungen

[Spielbare Funktionen](../../WEITENTAL.md) · [Aktuelle Prioritäten](../../ROADMAP.md) · [Umsetzungsstand](../../FEATURE_REGISTRY.md) · [Prüfungen](TESTING.md)

Die Abschnitte dokumentieren Entscheidungen im jeweiligen Entwicklungsstand. Frühere Ausbauschritte und Vorschläge dienen der Nachverfolgung. Den aktuellen Funktionsumfang zeigt das Register.

## Das eigene Zuhause

Die [Lebenssimulation](../Entwicklung/Hofleben.md#lebenssimulation) verbindet freiwillige Tätigkeiten mit vorhandenen Ressourcen. Ein Strauß verbraucht echte Schnittblumen, ein Café braucht erreichbare Plätze und eine Ferienwohnung wird erst nach der Reinigung wieder frei. Diese Ausbaustufen sind geplant.

Der Garten bleibt auch ohne Besuche, Lebensziele oder Sprachmodell vollständig spielbar. Die [Planung für Bau und Hofleben](../Entwicklung/Hofleben.md) beginnt mit zwei unabhängig gestaltbaren Stühlen auf einer bestehenden Terrasse. Sie führt über selbst gezeichnete Räume und eine nachvollziehbare Wasserbilanz beim Baden zu freiwilligen gemeinsamen Aktivitäten. Die Einrichtung entscheidet über die tatsächliche Nutzung eines Raums. Ein privates Erlebnis ändert keine geschäftliche Preiszusage. Ältere Höfe behalten Eigentum, Kasse und laufende Aufträge.

## Nutzen neuer Gegenstände und Pflanzen

Vor der Aufnahme ins Spiel braucht jede Ergänzung einen nachvollziehbaren Zweck und eine überprüfbare Folge. Dazu gehören Arbeitszeit, Verbrauch, verbleibende Fläche, Ertrag und Sicherheit ebenso wie Orientierung, Sichtschutz oder die Gestaltung eines Aufenthaltsorts. Eine neue Farbe oder Packungsgröße darf eine bestehende Funktion nutzen. Sie braucht keine erfundene Leistungssteigerung. Eine reine Auskunft muss zur Simulation passen und den Hof unverändert lassen.

Der [Sortimentsabgleich](../Entwicklung/Sortiment.md) verbindet Karten, Spielhandlungen und Abnahmefälle. Ein Eintrag im Pflanzenbuch allein gibt keine Sorte zum Anbau frei. Wirkung, Aufwand und Grenzen werden gemeinsam mit dem Bedienweg geprüft. Die vorhandenen BP-Prioritäten und Abhängigkeiten gelten weiter.

## 1.0.0.0 · Wirkungsketten zwischen den Mechaniken

Seit 1.0.0.0 greifen Wetter, Wasser, Pflanzen, Markt und Kundschaft erstmals als geschlossene Kette ineinander. Auslöser ist eine längere Zeit ohne Niederschlag. Die zwölf Glieder stehen in fester Reihenfolge: Trockenperiode, Wasservorrat, Verdunstung, Bewässerungskosten, Pflanzenstress, Erntequalität, Erntemenge, Marktangebot, Marktpreise, Kundenzufriedenheit, Rentabilität und Geschäftsbeziehungen. [So spielt sich die Kette](SPIELTIPPS.md#was-tun-wenn-es-lange-nicht-regnet).

**Grundsätze.** Eine Kette nutzt vorhandene Mechaniken, wo es sie gibt: Brunnen, Bodenreserve, Wachstumspause, Güteklassen, Tagespreise, Nachfrage der Haushalte und den Tagesbericht. Neu sind nur die fehlenden Glieder: Grundwasser, zusätzliche Verdunstung, Wasserlieferung, Folgen von Trockenstress, Knappheit im Tal und das Vertrauen der Haushalte. Jedes Glied nennt Wert, Einstufung, Ursache, Rat und ein Ziel im Spiel. Vorschau und Buchung der Wasserlieferung rechnen mit derselben Funktion, gebucht wird über die Hofkasse. Lesen verändert den Spielstand nicht. Mit der Stufe **Aus** läuft die Wirtschaft wie vor der Kette. Das belegt der Vergleich aller Kernprüfungen mit abgeschalteter Regel.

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

**Beobachtung aus zwei Spieljahren.** Die [Mehrjahresprüfung](TESTING.md#wirkungskette-spätfrost-unter-linux) führt je Regelstufe zwei Höfe, einen je Startwert, die täglich gießen, ernten und verkaufen, fehlendes Wasser zukaufen, gefährdete Beete mit Drainage versehen und vor Frostnächten Vlies legen. Alle drei Wetterregeln stehen dabei auf derselben Stufe, und je Startwert erleben alle Stufen dieselbe Wetterfolge mit Trockenperioden, Dürren, nassen Phasen bis Land unter und Spätfrost. Am Ende haben die beiden Höfe mit **Leicht** 3,8 % weniger in der Kasse als ohne Regeln, mit **Mittel** 2,6 % und mit **Stark** 6,1 % mehr, weil die Preisaufschläge die Einbußen übersteigen. Für Wasserlieferungen zahlen sie zusammen 259, 387 und 529 €, für Drainage je 112 € und für Vlies je 36 €. Zwei nachlässig geführte Höfe, die nur jeden zweiten Tag gießen, jeden dritten ernten und weder Wasser zukaufen noch Drainage oder Vlies legen, verlieren dagegen 8,1, 10,2 und 11,5 %. Sie zählen etwa dreimal so viele Stressnächte, mehr als doppelt so viele Fäulnisnächte und 13 bis 14 Frostnächte am Beet statt keiner. Die Ketten belohnen also Pflege und kosten Nachlässigkeit umso mehr, je höher die Stufe ist. Die Werte gelten für zwei Startwerte und zeigen eine Größenordnung.

**Zweite Kette: Dauerregen.** Auslöser ist Regen an mehreren Tagen hintereinander. Die zwölf Glieder: anhaltender Regen, gesättigter Boden, Staunässe an den Wurzeln, Entwässerung, Fäulnis, Erntequalität, Erntemenge, Marktangebot, Marktpreise, Kundenzufriedenheit, Rentabilität und Geschäftsbeziehungen. [So spielt sich die Kette](SPIELTIPPS.md#was-tun-wenn-es-tagelang-regnet). Ein Nässewert von 0 bis 11 steigt je Regentag um 3 und sinkt je Tag ohne Niederschlag um 2, bei Schnee um 1. Ab 5 gelten nasse Tage, ab 8 Dauerregen, ab 11 Land unter. Nach vier Tagen ohne Niederschlag liegt der Wert unter 5. Eine Trockenstufe und eine Nässestufe gelten deshalb nie zugleich. Ton staut Wasser schon an nassen Tagen, Lehm und Humus bei Dauerregen, Sand erst bei Land unter. Verdichtung und eine verderbliche Kultur kosten je eine Stufe, eine Drainage für einmalig 8 € je Beet bringt zwei. Steht ein bepflanztes Beet im Freiland über Nacht im Wasser, zählt die Kultur eine Fäulnisnacht. Beete unter Glas sind ausgenommen. Ein Stück je Ernte bleibt immer.

| Wert der Spielbalance | Leicht | Mittel | Stark |
| --- | ---: | ---: | ---: |
| Güte sinkt um eine Klasse ab | 2 Fäulnisnächten | 2 Fäulnisnächten | 1 Fäulnisnacht |
| Erstes Stück verfault ab | 4 Fäulnisnächten | 3 Fäulnisnächten | 2 Fäulnisnächten |
| Höchstens verfaulte Stücke je Ernte | 1 | 2 | 3 |
| Knappheit im Tal höchstens | 18 % | 30 % | 45 % |
| Preisaufschlag höchstens bei Haltbarkeit bis 5 Tage, bis 9 Tage und länger | 27, 18 und 9 % | 45, 30 und 15 % | 67, 45 und 22 % |

**Dritte Kette: Spätfrost.** Auslöser ist eine klare Frühlingsnacht unter null, wenn die Saat schon im Boden ist. Die zwölf Glieder: klare Frostnacht, gefährdete Beete, Aufwand für Frostschutz, erfrorene Triebe, Erntequalität, Erntemenge, erfrorene Apfelblüten, Marktangebot, Marktpreise, Kundenzufriedenheit, Rentabilität und Geschäftsbeziehungen. [So spielt sich die Kette](SPIELTIPPS.md#was-tun-bei-frost-im-frühling). Die Nacht folgt dem Tag: Am Hof fällt sie unter klarem Himmel 9 Grad unter die Tagestemperatur, unter Wolken 5, bei Regen, Nebel oder Schnee 3. Wer die Tageswerte liest, kann die Nacht also vorhersehen. Unter 0 °C gilt eine Frostnacht, ab −2 °C Spätfrost, ab −5 °C strenger Spätfrost. Jedes Freilandbeet hat seine eigene Nacht: Senken, Schatten und nasser Boden machen sie bis zu 2 Grad kälter, geschützte Lagen 1 Grad wärmer. Wärmeliebende Kulturen wie Tomaten erfrieren ab −1 °C, übliche wie Möhren ab −2 °C, abgehärtete wie Salat erst ab −5 °C. Vlies für 3 € je Beet und Frühling hält die Nacht am Beet 4 Grad wärmer. Ein Apfelbaum blüht ab seinem sechsten Wachstumstag. Jede Nacht ab Spätfrost erfriert seine Blüte, und jeder Fruchtansatz des Jahres trägt weniger Äpfel, mindestens einen. Im ersten Frühling eines Hofes werden Frostnächte nur gezählt. Beete unter Glas und reife Ernte sind ausgenommen. Ein Stück je Ernte bleibt immer.

| Wert der Spielbalance | Leicht | Mittel | Stark |
| --- | ---: | ---: | ---: |
| Güte sinkt um eine Klasse ab | 1 Frostnacht | 1 Frostnacht | 1 Frostnacht |
| Erstes Stück erfriert ab | 2 Frostnächten | 2 Frostnächten | 1 Frostnacht |
| Höchstens erfrorene Stücke je Ernte | 1 | 2 | 3 |
| Weniger Äpfel je Fruchtansatz nach Blütenfrost | 1 | 1 je Nacht, höchstens 2 | 2 je Nacht, höchstens 4 |
| Knappheit im Tal höchstens | 18 % | 30 % | 45 % |
| Preisaufschlag höchstens bei wärmeliebender, üblicher und abgehärteter Ware | 27, 18 und 9 % | 45, 30 und 15 % | 67, 45 und 22 % |

**Gemeinsame Folgen.** Ab dem Marktangebot laufen alle drei Ketten durch dieselben Mechaniken. Bei Dauerregen und Land unter wächst die Lücke der Nässe täglich um Regelstufe mal Nässestufe und klingt danach um 3 Punkte je Tag ab. Nach jeder Nacht ab Spätfrost wächst die Lücke des Frosts um dreimal Regelstufe mal Froststufe und klingt danach um 2 Punkte je Tag ab. Die Knappheit im Tal ist die Summe der drei Lücken, höchstens 45 %. Jede Lücke verteuert die Waren, die ihr zuerst fehlen: die Trockenheit flach wurzelnde Kulturen, die Nässe verderbliche, der Frost wärmeliebende. Zusammen beträgt der Aufschlag je Ware höchstens 67 %. Mehrbedarf, Stimmung und Vertrauen der Haushalte folgen der gemeinsamen Knappheit. Treffen Trockenstress, Fäulnis und Frost dieselbe Ernte, zählt nur die größte Einbuße. Alle Ketten stehen im selben Fenster, und der Talbote nennt die gewichtigste Lage zuerst. Voreingestellt ist auch für Dauerregen und Spätfrost **Leicht**, ebenso für ältere Spielstände.

**Nächste Ketten.** Dieselbe Struktur soll Hitze und ein Überangebot nach guten Ernten tragen. [Geplante Schritte](../../ROADMAP.md#welche-wirkungsketten-kommen-als-nächstes)

## 0.2.0.30 · Pflanzen während des Wachstums erkennen

Im Entwicklungsstand sollen sich Möhren und Radieschen schon am Laub unterscheiden lassen. Bei Tomaten und Erdbeeren bleiben die Blätter beim Übergang von der Knospe zur Frucht ausgerichtet. Vier Formen je Kultur lockern benachbarte Beete auf. Pflegebedarf, Erntemenge und Güte hängen weiterhin von der Simulation ab. Die [Abnahme aus der Spielperspektive](../../ROADMAP.md) bleibt offen.

## 0.2.0.29 · Ein Garten zum Weiterspielen

Die Gartenansicht soll Entscheidungen erleichtern. Vorrat, Pflanzenzustand und laufende Arbeit bleiben an den Hof gebunden. Das [Beispiel](GRAFIK.md) entwickelt den bisherigen Schaugarten mit regulären Mitteln weiter. Die Figuren arbeiten zu den Bedingungen des Spielstands. Ein neuer Hof beginnt weiterhin mit Handarbeit.

## 0.2.0.28 · Individuelle Tagesplanung

Das [Modulverzeichnis](../../native/TalCore/BloomModules.psv) trennt erlaubte Vorschläge und geprüfte Aktionen. Das optionale Sprachmodell bietet Unterstützung bei Preisgesprächen, Tageszielen und Pflanzpflege. Der Spielkern prüft die Ausführung.

## 0.2.0.27 · Standort und Pflanzenentwicklung

Standort, Versorgung und Pflege verändern den Pflanzenverlauf. [Standort und Bewässerung](SPIELTIPPS.md#pflanzen-und-wasser) bleiben auch bei niedriger Darstellungsqualität auswertbar.

## 0.2.0.26 · Spielerführung

Anleitungen, Suche und Möglichkeiten teilen dieselben Tätigkeiten und Ziele. Hilfe folgt den tatsächlichen Regeln. Der Spieler entscheidet und erteilt den Auftrag selbst. Die Unterstützung ist pro Hof unabhängig von der Schwierigkeit wählbar.

## 0.2.0.25 · Entscheidungen vor der Nacht

Ein manueller Hof kann direkt verkaufen oder Ware im Schuppen länger halten. Die Prognose zum Nachtabschluss macht sichtbar, welche heute fälligen Portionen von einer anderen Kühlstufe profitieren und ob die gemeinsame Kasse für weitere Schuppen reicht. Für eine blockierte Umlagerung kommen ein anderes Ziel, eine Rückfahrt oder ein direkter Verkauf infrage. Jeder Vorschlag bleibt änderbar. Es gibt keine automatische Ersatzfahrt und keinen stillen Kredit. [Spielablauf](FRISCHE.md) · [Technische Regeln](ARCHITECTURE.md)

## 0.2.0.24 · Vom Engpass zur Entscheidung

Beim Eigenbau begrenzen verfügbare Baustoffe und die selbst gewählte Rücklage den Kaufvorschlag. Laufende Lieferungen und unbezahlte Wagen bleiben getrennt. In der Küche bestimmen verfügbare Güte, Gebinde, Herdplätze, Geld und Wasser den möglichen Ansatz. Dieselbe Regel prüft den Arbeitsauftrag. Beim Kompostieren bleiben Sammeln, Mischen und Sieben einzelne Handlungen. Ein Hilfesprung löst weder Verbrauch noch Finanzierung aus.

## 0.2.0.23 · Vom Bedarf zur Verwendung

Der Einstieg beginnt bei einem eigenen Vorhaben. In der Saatwahl lassen sich freie oder erst geplante Beete durchrechnen. Die Vorschau zeigt fehlende Portionen und eine passende Kombination aus Einzel- und Großpackungen. Dieselben Regale und Preise gelten für manuelle Entnahmen und einen geplanten Weg. Vor jedem Kauf bleibt der Spieler frei, nur einen Teil zu nehmen, die Wahl zu ändern oder abzubrechen. Nach der Ankunft führt ein Beleg zur nächsten passenden Tätigkeit.

Fachbegriffe führen von einem Beispiel zu zwei passenden Themen. Wo es der Sachverhalt erlaubt, sehen die Spieler dazu die Situation auf ihrem Hof. Lernwege dürfen ausgelassen werden. Eine Lücke bleibt sichtbar und verhindert keine Nutzung der Mechanik.

## 0.2.0.22 · Vom eigenen Ziel zur nächsten Handlung

Die erste Frage im Werkzeug ist, was man damit erreichen kann. Zeige Zustand, Voraussetzungen, Kosten, Bedienweg, Folgen und Alternativen am Ort der Entscheidung. Hilfe pausiert und führt zur vorherigen Ansicht zurück. Eine Erklärung, ein Tipp oder eine Suche löst keine Bestellung aus. Die Lernwege bleiben freiwillig und beobachten das echte Spiel. Neue Tätigkeiten brauchen einen verständlichen Eingang, Hinweise für gesperrte Zustände und einen geprüften Weg vom ersten Versuch bis zum Ergebnis.

Verbindlicher Referenzfall ist der Einkauf. Persönlicher Besuch, direkte Bestellung, eigene Abholung und beauftragte Lieferung nutzen dieselben Bestände. Das Sortiment wächst mit sinnvollen Anwendungen, Produktionsmitteln und Materialeigenschaften. Die Zahl der Angebote ist unabhängig von der Anzahl simulierter Arten. [Betriebswege und nächste Schritte](../../PROJECT_STATUS.md)

## 0.2.0.21 · Die Entscheidung am Regal wirkt bis zur Ernte

Maßstab für Bloom Experience und Bloom Quality ist der ganze Weg. Der Spieler erkennt, was er tun kann, welche Hilfe er braucht und was nach der Handlung anders ist. Kleine Handbetriebe bleiben tragfähig. Mehr Ausrüstung spart Wege, erfordert aber Geld. Die [Bedienung](UI_STANDARD.md) verbindet reale Ware, Aufträge, schaltbare Einrichtungen, Wasserbehandlung und Beetvergleiche. Herkunft, Messung, Kosten und mögliche Absatzwege bleiben unterscheidbar. Der freiwillige Versuch liefert eigene Beobachtungen. Ein Ergebnis löst keinen pauschalen Bonus aus. Finanzierungsrisiken sind abschaltbar.

Der [vollständige Simulationsentwurf](../Hofgarten/Systemauftrag-45.txt) ergänzt die erhaltene Teilfassung. Die [Zuordnung](../Hofgarten/Systembezug-45.psv) führt die 45 Abschnitte auf bestehende Themen zurück. Neuere Entscheidungen gelten vorrangig. Der Standardhof bleibt eine zusammenhängende, endlose Offline-Sandbox mit Handstart. [Nächste Schritte](../../ROADMAP.md) · [Prüfung und Grenzen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.21.md)

Der [Entwicklungsstandard](../../DEVELOPMENT_STANDARDS.md) gilt für sämtliche Folgestände. Spielbare Funktionspakete, gezielte Prüfungen und knappe technische Nachweise haben Vorrang. Die Vorgabe für routinemäßige Bildvergleiche und Medienlieferungen ist aufgehoben. Grafikqualität und die visuelle Abnahme unter Windows bleiben eigenständige Anforderungen.

## 0.2.0.20 · Wasser je nach Beet einteilen

Bedarf deckt die heutige Wachstumsgrenze. Mehr Vorrat kann spätere Wege sparen. Die Kanne rundet auf volle Liter. Ein Zielfeuchtewert unter dem Pflanzenbedarf unterschreitet diesen nur bei Wassermangel. Die Sparrunde ist ein freiwilliger Entwurf. Sie bevorzugt die größte Zahl versorgter Beete. Welche Kultur zuerst kommt, entscheidet weiterhin der Spieler. Eine begonnene Arbeit bleibt geschützt. Die Station und Apfelbäume behalten ihre eigenen Regeln.

## 0.2.0.19 · Anschauliche Simulation und überprüfbare Qualität

Die [30 technischen und 41 grafischen Prüfabschnitte](../Hofgarten/Qualitaet.psv) gelten dauerhaft in den dort benannten BP-Themen. Freigaben erfordern innere Konsistenz, sinnvolle Entscheidungen und [belegte Qualität](../../DEVELOPMENT_STANDARDS.md). Kritische Fehler zuerst beheben. Für jedes große Paket intern Code, Daten, Tests und Spielwirkung prüfen, Diagnosebefunde und menschliche Abnahme getrennt erfassen. Bisherige Ausschlüsse, Inhaltsziele und die selektive Verwendung historischer Arbeit bleiben verbindlich.

**Die gewachsene Region in der Gegenwart** verbindet ältere Häuser und Neubauten. Relevante Gebäude, Menschen, Arbeitsmittel, Wetter und Pflanzen werden gemäß dem Zustand der Welt dargestellt. [Der Schaugarten](GRAFIK.md) bleibt eine freiwillige, weiterspielbare Vergleichswelt auf einem freien Platz. Die vier Profile regeln ausschließlich die Darstellung. Maßstab für die kommenden Pakete sind dieselben Orte aus mehreren Blickwinkeln, mit dokumentierten Kosten für verschiedene Geräte und unveränderter Simulationsbilanz. [Entscheidungen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/Spielidee.md#entscheidungen-der-3d-entwicklung) · [Interner Bericht](../../CODE_QUALITY.md) · [Risiken](../../TECHNICAL_DEBT.md)

[Projektstart](../../WEITENTAL.md) · [Aktuelles Register](../../FEATURE_REGISTRY.md) · [Statusabgleich](../../REGISTRY_AUDIT.md) · [Architektur](ARCHITECTURE.md) · [Tests](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.19.md)

## Entscheidung 0.2.0.18 · Vom Beet zum Haushalt

Eine Ernte entsteht im Garten, bleibt in der Hand gebunden und erreicht zuerst einen Lagerort. Vor dem Verkauf kann der Spieler tatsächliche Absatzwege nach Frist, Stückzahl, Weg und Erlös vergleichen. Ein Schuppen, eine Zelle, eine bezahlte Person und eine Photovoltaikanlage kommen erst nach der jeweiligen Investition hinzu. Jede davon muss einen Engpass verändern. Eine Dorfrunde ist schon mit dem kleinen Korb möglich. [Ablauf und Entscheidungen](FRISCHE.md) · [Mechanikprüfung](../../MECHANIKEN.tsv).

Die [45 Abschnitte des vollständigen Planungsentwurfs](../Hofgarten/Systemauftrag-45.txt) ergänzen die bestehenden [Themen und Abnahmekriterien](../Hofgarten/Systembezug-45.psv). Die [frühere Teilfassung](../Hofgarten/Systemauftrag.txt) bleibt als Quelle erhalten. Die Produktentscheidungen zu einem zusammenhängenden Hof, regionaler Gegenwart, variabler Bebauung, Handstart, Offline-Betrieb und den ausgeschlossenen Inhalten bleiben unverändert.

- Ein Begriff im Katalog, eine aus ihm abgeleitete Variante und ein konkretes Objekt müssen unterscheidbar bleiben. Die Simulation besitzt Bestand, Geld, Eigentums- und Zugangsregeln. Aktionen von Spieler, Beschäftigten, Automatik und vorgeschlagene KI-Aktionen benötigen dieselben Prüfungen. Beim Laden einer Altdatei keine fiktiven Vorgeschichten anlegen.
- Biologische, technische und wirtschaftliche Lebenszyklen teilen sich Zeit, Räume und Ressourcen. Für spezialisierte Zustände eigene Daten verwenden. Saat, Keimung, Ernte, Lagerung, Qualitätsentwicklung, Verarbeitung und Abgabe müssen mit den konkreten Eingängen erklärbar sein. Artenprofile und Vererbung bleiben verschieden. Der Schritt zur freien Einzelpflanze und zur Genetik steht noch aus.
- Für jede Aktion sind Quelle, Menge, Einheit, Standort, Verfügbarkeit, Verbrauch, Ertrag, Rest und Geldfluss festzulegen. Ein Beleg ist kein weiterer Vorrat. Teilmengen behalten die Herkunft. Wiederholte Vorschauen verändern das Spiel nicht. Eine Zahlung braucht einen Anlass. Begonnene und beendete Übergaben bleiben über Mitternacht unterscheidbar.
- Die Reichweite muss im Register sichtbar sein. Die vier Haushalte essen tatsächlich aus ihrem Vorrat. Variable Gebote und bezahlter Absatz ersetzen noch keine vollständige regionale Wirtschaft. Dasselbe gilt für den Unterschied zwischen Solarertrag am Schuppen und einem frei verschaltbaren Energienetz sowie zwischen Kassenbewegung und Bilanz.

## Bloom Content · Entscheidung vom 14. Dezember 2026

Die [32 Masterkataloge](../BloomContent/README.md) konkretisieren die bestehenden Themen. Ihre 25 Zielspannen erweitern die früheren Zielwerte je Inhaltsgruppe. Weitere Ziele einschließlich individueller Züchtungen, 100–300 NPCs und mindestens 100 Konkurrenzbetrieben bleiben erhalten. Die Zahlen sind langfristige Richtwerte ohne Mindestbestand für die nächste Version. Varianten brauchen einen fachlichen oder spielerischen Unterschied. Für Spielinhalte gelten die [zehn getrennten Nachweise](../Entwicklung/Kataloge.md). Ein neuer Name allein erhöht weder die Artenzahl noch den Implementierungsfortschritt.

Der [Hofatlas](../Entwicklung/Kataloge.md) und [Studio](../Entwicklung/Kataloge.md#bloom-studio) verwenden denselben Bestand. Der erste vollständige Ablauf reicht von der Sortenwahl über Wachstum, Partner, Lagerfrist und Gebinde bis zum Verkauf. Die sechs Maschinenmodelle sind planbare Vergleiche. Der Handstart bleibt unverändert. Historische Übernahmen erfordern eine Einzelentscheidung. Schweine einschließlich aller Produkte sind ausgeschlossen. Die Gegenwart mit alten und neuen Häusern, ein erweiterbarer Hof, frei gestaltbare Anlagen und ein lokaler Spielbetrieb ohne Modellpflicht bleiben verbindlich.

Jedes weitere Paket verknüpft nur die für seinen Zweck nötigen Eigenschaften von Botanik, Ökologie, Wirtschaft, Gestaltung und Verhalten. Forschung ermöglicht neue Verfahren. Sie sperrt keine gewöhnlichen Werkzeuge. Für autonome Betriebe gelten dieselben Kosten, Ressourcen und Zutrittsregeln wie für den Spieler. Ein Ereignis braucht einen Auslöser in der Welt. Die optionale KI darf nur gültige, typisierte Vorschläge einreichen.

## Verbindlicher Quellbestand

Für neue Arbeiten gilt der [Projektstand auf main](../../PROJECT_STATUS.md). Die frühere Aufteilung in `hofgarten` und einen Windows-Zweig gehört zum [Archiv](../../Historie/Dokumentation/README.md). Bei jeder Version sind die [Git- und Funktionsprüfungen](../../BESTANDSSCHUTZ.md), die [Migrationsmatrix](../../MIGRATION_MATRIX.md) und die [Mechanikprüfung](../../MECHANIKEN.tsv) verbindlich. Archivstände werden niemals über das aktuelle Arbeitsverzeichnis kopiert. Ein Import schützt die Historie. Die Freigabe einer Spielmechanik verlangt zusätzlich einen nachgewiesenen Ablauf.

Bei Konflikten gilt zuerst der jüngste ausdrückliche Auftrag, dann dieses Konzept mit den aktuellen Fachunterlagen, danach der Quellstand und das Register. Die Alpha 3 ist ein getrenntes Archiv. [Einzelentscheidungen](../Hofgarten/Archiv/README.md) halten die 3.124 Texte, 364 Hauptdefinitionen und den Quellvergleich nachvollziehbar. Historische Inhalte verändern weder den aktiven Umfang noch Kosten, Startwerte, Grafik, Bedienung oder Fortschritt. Ungeklärtes bleibt inaktiv. Eine gezielte Anpassung braucht einen konkreten Vorteil und einen Test auf dem heutigen Zweig.

## Ein Hof in einer gemeinsamen Welt

Ein Spielverlauf gehört zu einem ausbaubaren Hof. Angrenzende Flächen vergrößern ihn direkt. Eine einzige Kasse, Person, Betriebsübersicht, Infrastruktur und Lagerwirtschaft gelten auf der gesamten zusammenhängenden Fläche. Die benachbarte Gemeinde und ihre Käufer existieren auf derselben Karte. Zusätzliche Speicherplätze sind optional. Frühere Ideen für mehrere unabhängige Spielerhöfe sind damit zurückgestellt.

Vorrang haben Spielqualität und ein stabiler Ablauf vom ersten Beet bis zum Ausbau. Während der frühen Entwicklung ist eine Migration aller älteren Spielstände kein Freigabekriterium mehr. Innerhalb derselben Version bleiben Speichern, Laden und Fortführen laufender Arbeiten Pflicht. Bei nicht kompatiblen Formaten wird ein neuer Speicherbereich verwendet und der nötige Neustart beim Download genannt. Vorhandene Profile bleiben unangetastet.

## Gegenwart, Planung und betriebliche Freiheit

Der Hof liegt im heutigen ländlichen Deutschland. Nur Neubauten erhalten durchgehend moderne Formensprache. Ältere Häuser, erkennbare Sanierungen und zeitgemäße Details ergeben zusammen ein gewachsenes Dorf. Der Gasthof ist ein Treffpunkt. Bewohner haben eigene Adressen, besuchen den Markt, lassen Spaziergänge bei Regen aus und kehren nach einem Kauf mit ihrer Ware heim. Sichtbare Handarbeit beschreibt den Stand des Betriebs. Gebäude, Ausstattung, Kleidung und Geräte müssen dazu passen. Der Ort behält seine eigenen Anlagen. Auf dem eigenen Land entstehen Nutzflächen, Bauten und Maschinen aus tatsächlichen Aktionen. Atmosphäre, etwa der jahreszeitliche Vogelflug, ist als solche von wirtschaftlich geführten Tieren getrennt.

BP-017 und BP-140 trennen Entwurf und Ausführung. Das optionale Raster hilft beim Ausrichten. Vorlagen brauchen keine Kaufkraft. Sie enthalten Absicht und Geometrie, nie garantierte Preise oder Eigentum. Ein beauftragter Schritt braucht aktuellen Zugang, Geld und Platz. Ziel bleiben feinere Positionen und freie Winkel auch für andere Baukörper, vermessbare Grundstückskonturen, zusammenhängende Leitungen, variable Gebäude und zeitlich planbare Arbeitsschritte. Die heutige Ausführung erfolgt phasenweise von Hand auf Meterzellen.

BP-014 und BP-021 erlauben bei sechs Wirtschaftsgebäuden Winkel in 1°-Schritten. Der Schuppen wächst in zwei Richtungen. Für 40 Plätze werden 85 € je 4 × 3 m fällig. Eine Erweiterung kauft nur die Differenz. Der Zugang kann auf die alte Türzelle zurückgelegt werden. Der Hof beginnt weiterhin ohne Wirtschaftsgebäude. Zeit und Material für Umbauten sind noch nicht simuliert.

BP-015 trennt einen erreichbaren Eingang von einem befestigten Zuweg. Auf Wunsch entsteht ein veränderbarer Entwurf zwischen Haustür und Gebäude. Die Strecke meidet fremde Flächen und Beete und berücksichtigt vorhandene Beläge. Man kann den Weg mit Punkten individuell umlegen oder weiterhin auf der Wiese laufen.

Mit „Punkte“ lassen sich Beetkonturen, Wege und Zäune ändern, solange sie geplant sind. Der Spieler sieht die Größe des Entwurfs sowie die Zahl nutzbarer Beete oder die kostenpflichtigen Zellen vor dem Auftrag. Abstände und Ursprung bleiben wählbar. Ein Trapez und ein L mit identischer Fläche können unterschiedlich viel Anbaufläche bieten. Eine Korrektur des Plans darf keine Ausgabe auslösen. Die tatsächliche Platzierung muss die Regeln für Eigentum, Boden und Zugang erneut erfüllen.

Für jede neue Investition sind Anschaffung, laufende Kosten, Zeitgewinn, verfügbare Ressourcen und eine manuelle Alternative zu vergleichen. Haushaltseinkommen, Kundschaft und Dorfaufträge bleiben nachvollziehbar. Der erste kleine Garten muss ohne Mitarbeiter und technische Anlagen tragfähig bleiben. Zusätzliche Mechaniken erfordern eine Prüfung am bestehenden Hof sowie auf größeren Flächen, einstellbaren Komfort und einen Test ohne Sprachmodell. Künftige Modellvorschläge durchlaufen dieselben Besitz-, Zeit- und Ressourcenprüfungen wie menschliche Aufträge.

[Entwurfsregeln, Geldbeträge und Einheiten](ARCHITECTURE.md) · [Kamera und Bedienung](UI_STANDARD.md) · [Prüfung im Langzeitbetrieb](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.16.md)

## Vom Samen zum Absatz

Für BP-031 bis BP-046 und die angrenzenden Fachbereiche gelten die [15 Abschnitte des Botanikauftrags](BOTANIK_AUFTRAG.md) und ihre [Zuordnung mit Spielwerten, Quellen und offenen Abnahmen](BOTANIK.md). Die Namen bleiben recherchierbar, auch wenn ein Begriff mehrdeutig oder für den Anbau ungeeignet ist. Nur validierte Kulturprofile führen zum Kauf, Pflanzen, Pflegen oder Handel. Die 231 Namen erweitern den Zielbestand. Sie sind keine Zählung unterschiedlicher Arten.

Entscheidungen beginnen vor dem Kauf. Ein schneller Schnitt, eine länger lagerfähige Rübe und eine Saatportion nach zwei zusätzlichen Nächten bieten unterschiedliche Alternativen. Das Pflanzenbuch lässt den Spieler Kosten, Tagespreis, Bedarf und eigene Beobachtungen vergleichen. Der Hof beginnt weiter mit 32 €, vier Portionen Radieschensaat und zwei Portionen Karottensaat, Unterkunft und Brunnen. Keine Erwerbs- oder Technikpflicht. Das Regelwerk für den Standort ist unabhängig von der Grafik einstellbar.

## Gartenarbeit im eigenen Tempo

Die Figur führt die Arbeit weiterhin selbst aus. Im Arbeitsplan kann der Spieler eine bestehende Gartenfolge vor der Änderung in Ruhe prüfen. Er sieht die tatsächlichen Laufwege, die nötigen Brunnenstopps und die voraussichtliche Arbeitszeit. Das ermöglicht eine Entscheidung zwischen kurzen Wegen und einem besonders dringenden Beet. Bei Wasserknappheit bestimmt der Spieler selbst, welche Ziele Vorrang haben. Eine Empfehlung soll weder eigenständig die Reihenfolge ändern noch eine Versorgung garantieren.

Im Nahblick folgen Geräte, ausgesäte Körner, Gießstrahl und Anzeige demselben Arbeitsfortschritt. Beim Abbrechen oder Laden dürfen keine Güter oder Wasser unbemerkt entstehen. Das sichtbare Ausbringen ist eine Arbeitsanimation. Die mengenmäßige Buchung erfolgt einmal bei Abschluss. Die [Prüfung](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.13.md) unterscheidet den spielbaren Umfang von der noch offenen Abnahme auf Windows.

### Vom Beet zum Haus

Die Frage vor der Anschaffung eines Transportmittels lautet, wie viele Wege es auf diesem Hof tatsächlich spart. Zu Beginn fasst der Handkorb sechs Stück. Für 45,00 € bietet der große Korb 14 Plätze je Tour und zwölf weitere Vorratsplätze. Eine Schubkarre für 135,00 € trägt bis zu 24 Stück je Tour. Sie kann unabhängig vom großen Korb angeschafft werden. Allein durch den Kauf der Karre wächst der Vorratsraum nicht. Wer auf einem kleinen Hof nur wenige Stücke sammelt, muss nichts davon erwerben.

Die Ernte eines einzelnen Beets bleibt zusammen. Wenn die nächste Ernte nicht mehr in den Korb passt, geht die Figur zum Haus. Waren in der Hand belegen bereits Platz und werden erst nach der Ablieferung verkäuflich. Droht das Lager voll zu werden, kann der Spieler die Reihenfolge ändern, nur passende Mengen vormerken oder die übrigen Pflanzen stehen lassen. Engere Aussaat, ein knappes Lager und ein längerer Weg zum Haus beeinflussen diese Entscheidung zusammen. Die [Vergleichsläufe](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.14.md) zeigen unterschiedliche Wege für das gleiche Erntevolumen.

## Vom Teich zum Markt

Die Fischerei ist ein freiwilliger zweiter Einstieg. Die Gemeinde stellt eine begrenzte Ressource bereit. Sie schenkt weder Ausrüstung noch einen privaten Teich. Bei einem älteren Ort erfordert der Ausbau eine ausdrückliche Entscheidung. Falls Zugänge oder Flächen fehlen, bleibt die Welt unverändert. Ein eigener Teich steht unabhängig davon zur Wahl.

Zwei Arten konkurrieren um die freien Plätze. Schilf erleichtert die Pflege und begrenzt die Dichte. Die Entscheidung zwischen kleiner Anlage, getrennter Aufzucht und Marktverkauf hängt von Platz, Kapital, Zeit und der erreichbaren Nachfrage ab. Der Fang wird heimgetragen. Frische Ware, Weiterverarbeitung und Verkauf über Mira teilen sich den realen Bestand. [Regeln und Preise](ARCHITECTURE.md#gewässer-und-fischerei) · [Betriebsvergleich](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.15.md#zehn-jahre-am-teich)

## Rhythmus und Entscheidungen

BP-004 ersetzt den alten Tagesknopf durch einen kontinuierlichen Kalender mit Pause und freiwilliger Ruhe. Auch wer die ganze Nacht arbeitet, erlebt den nächsten Tag. Wetter und Wachstum wechseln zum Tageswechsel. Schlaf stellt Kraft wieder her, während Hunger und Durst ansteigen. Der morgendliche Hinweis verknüpft bestehende Tätigkeiten mit der passenden Ansicht. Keine neue Pflichtaufgabe, keine Strafe durch Spielende.

BP-056, BP-066, BP-067 und BP-088 schaffen eine erste Abwägung zwischen Eigenverbrauch, sofortigem Erlös und späterer Lieferung. Wer auf eine Anfrage wartet, riskiert Verderb. Zeit, Käuferbudget, Güte, Lager und Wege begrenzen den Ertrag. Der Hof darf auch ohne Aufträge langfristig funktionieren.

## Den Hof selbst gestalten

Der reguläre Start bleibt Handarbeit auf 576 m² mit Unterkunft, Brunnen, Saatgut, 32 € und kleinem Korb. Wege, Zäune, Beete, Wirtschaftsgebäude, Automatisierung und Schubkarre kommen erst durch eigene Entscheidungen hinzu.

Seit 0.2.0.6 können Beete als Rechteck, Pinselstrich oder geschlossener Umriss in die vorhandene Umgebung eingepasst werden. Der erste Klick kann das 2-m-Raster um einen Meter versetzen. Die Vorschau zeigt Nutzfläche und ausgelassene Stellen. Erst die Arbeit der Figur legt die einzelnen Beete an.

Kieswege, Pflaster und Holzzäune lassen sich gerade, als Kurve oder frei zeichnen. Bei Kurven geben Anfang und Ende die Strecke vor. Die Maus formt anschließend den Bogen. Der nächste Klick fixiert die Form. Erst „Strecke bauen“ beauftragt den Bau. Ungültige Strecken bleiben zur Korrektur sichtbar. Die letzte geeignete Strecke lässt sich im Werkzeug mit Strg + Z zurücknehmen. Die [Bauregeln](ARCHITECTURE.md) schützen Eingänge und verhindern doppelte Kosten an vorhandenen Anschlüssen.

Die strategische Kamera unterstützt gleitende Übergänge, Zoom zum Mauszeiger und Verfolgung der Figur. Verdeckende Gebäude werden beim Folgen durchscheinend. Die Wege, das wechselnde Licht an der Unterkunft, der Brunnen und der bewegte Wiesenbewuchs sollen in der Nahansicht die Orientierung erleichtern. Die grafische Abnahme bleibt Teil der Phase **3D Visual & Gameplay Polish**.

## Verbindlicher Bedienstandard für die Sandbox

Für jede bestehende und neue Mechanik gilt der [Bedienstandard mit Mechanikprüfung](UI_STANDARD.md). Ein Werkzeug beginnt mit einer Entscheidung, einer passenden Eingabe und einer klaren Auswirkung in der Welt. Zeit, Verbrauch, Preis, Reichweite, Grenzen und mögliche Sperren folgen den Regeln des Simulationskerns. Ein Entwurf kann geändert oder verworfen werden. Erst eine bestätigte Aktion darf einen Auftrag oder eine Buchung erzeugen. Das gilt auch für künftige Automatisierung, Baupläne, Mitarbeiter und Vorschläge der optionalen lokalen KI. Schnelle Einzelarbeit wie das Anklicken einer erntereifen Pflanze bleibt direkt möglich.

Die Hauptleiste bietet Handarbeit und Grundfunktionen. Der ausgewählte Objekttyp bestimmt die Aktionen. Betrieb, Suche und Auftragsfenster verbinden Übersicht und Ort. Die erste konfigurierbare Maschine ist die für 110 € erworbene Regenstation. Traktor und Werkstatt benötigen weiterhin einen eigenständigen wirtschaftlichen Kreislauf. Im manuellen Start sind sie nicht verfügbar.

## Bodenfeuchte und Wasserbedarf

Ein Regentag ist als anhaltender Niederschlag für die ganze Region modelliert. Beim Wetterwechsel um Mitternacht füllt er die Wiese, offene Beete und die Wurzeln von Apfelbäumen. Eine reine Vorhersage hat keine Wirkung. Bei der Beschaffung eines Gewächshauses ist auch die spätere Wasserversorgung zu bedenken. Der Tank erhält Regen über den Sammler. Die Pflanzen unter Glas bekommen davon nur etwas über einen tatsächlichen Gießvorgang.

Die Skala reicht von 0 bis 100. Jeder Wachstumsschritt braucht mindestens den genannten Wert und zieht ihn aus der Bodenreserve ab. Ist zu wenig vorhanden, pausiert die Entwicklung. Die Tabelle gilt für eine junge, noch wachsende Kultur bei voller Bodenreserve und anschließend trockenem Wetter. Das sind Werte für die Spielbalance.

| Kultur | Punkte je Wachstumstag | Reserve nach Tag 1 | Tag 2 ohne weiteres Wasser |
| --- | ---: | ---: | --- |
| Lavendel | 35 | 65 | wächst |
| Radieschen und Möhre | 45 | 55 | wachsen |
| Erdbeere und Sonnenblume | 50 | 50 | wachsen |
| Kopfsalat | 55 | 45 | wartet |
| Tomate | 60 | 40 | wartet |
| Kürbis | 65 | 35 | wartet |

Die [frühere Probe für die acht bisherigen Beetkulturen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests6/Pflanzenbedarf.txt) verwendet die tatsächlichen Katalogwerte. Handarbeit füllt bei Bedarf bis zur Sättigung auf. Die Automatik verteilt die kleinste ausreichende ganze Literzahl, sofern sie verfügbar ist. Erneutes Gießen bei ausreichender Feuchte ist gesperrt. Die Simulation kennt keine Schäden durch dauerhafte Vernässung. Die offene Prüfung BP-041 betrifft das Zusammenspiel von Boden, Entwässerung und Pflanzenart. Ein einzelner Regentag ist kein Schadensereignis.

## Terrassen und Böschungen

Die Ebene bleibt eine günstige und dauerhaft spielbare Wahl. Das Gelände wird auf Wunsch mit Handarbeit verändert. Die Höhen gehören zum selben Hof wie die Pflanzen, Wege und Gebäude. Erdarbeiten benötigen Fußweg, Zeit und bei Bedarf zugekaufte Erde. Der Vorrat wird hofweit abstrahiert. Ein Aushub erzeugt Material und keinen Verkaufserlös. Gültige Hänge bleiben zu Fuß nutzbar. Kieswege passen sich an. Ein angehobenes Beet erhält keinen künstlichen Ertragsbonus.

Das Gelände lässt sich in dieser Fassung in rechteckigen Abschnitten formen. Der Standort und die Dauer der Arbeit sind sichtbar. Die Figur bearbeitet den Auftrag am Anfangspunkt. Nach dem Abschluss ändert sich die ganze Fläche in einem Schritt. Das ist eine bewusste Vereinfachung. Vor größerem Weltumfang haben eine nachvollziehbare Bodenbearbeitung, Wasserhaushalt und tatsächliche Zugänglichkeit Vorrang.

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
| Seltener zum Haus zurückkehren | 135 € | Schubkarre für 24 Stück direkt erwerben. Nur die eigene Figur schiebt sie |
| Direktverkauf | 68 € | Regionale Abnahme mit 10 % oder eigenen Preis und konkreten Kunden vergleichen |
| Frisch halten | 85 € für den kleinsten Schuppen, 52,50 € je Zelle | Bis zu zwölf zusätzliche Kühlplätze je Ausbauschritt, getrennte Wege und laufender Strombezug |
| Stromkosten senken | 69,50 € je Solardach | Tagesertrag am gleichen Schuppen selbst verwenden |
| Reste verwerten | 19,90 € | Aus vier Resten und zwei Litern Wasser Kompost gewinnen |
| Parallel verkaufen | 18 € pro Schicht | Mira für bis zu vier Aufträge am selben Tag buchen |
| Hof erweitern | 95 bis 170 € | Angrenzende 576 m² mit variablem Preis kaufen oder vorhandene Flächen dichter nutzen |
| Tierhaltung | 96 € und 26 € für die erste Henne | Weizen und Wasser einplanen, Eier sammeln oder ab einem Hahn nachziehen |
| Haltbarkeit und Verarbeitung | 124 € | Preise und Zeit bis zur Fertigstellung mit frischem Verkauf vergleichen |

Ernten, Eier und fertige Gläser beanspruchen bereits beim Einsammeln Lagerplatz. Erst nach dem Rückweg zum Haus stehen sie für Verkauf oder Verarbeitung bereit. Die Anzeige im Handel kennzeichnet gebundene Mengen. Ein Verkauf reserviert die konkreten Chargen. Wer ihn nach Abholung abbricht, kann diese Ware nach ihrer Rückkehr ins Lager wieder verwenden. Für Markt und Stand holt die eigene Figur oder Mira die Ware am Haus ab. Direkte Zustellung ist auch aus einem bezahlten Kühlraum möglich. Die Minikarte zeigt die laufende Etappe. Die Zahlung erfolgt erst bei der Übergabe. Dadurch beeinflussen Hoflayout, Transportkapazität und Entfernung zum Stand den Nutzen jeder Anschaffung.

Eine erste Henne kostet mit Stall und Futter für eine Nacht 126 €. Wer genau 122 € für Gebäude und Tier ausgibt, muss noch Futter beschaffen. Dieses Liquiditätsrisiko ist Teil der nächsten Bedienprüfung. Tierhaltung bleibt freiwillig. Der direkte Gemüseverkauf finanziert unabhängig davon den Ausbau.

## Neue Entscheidungen am Beet

Beetform, Laufweg und Saatdichte sind getrennte Entscheidungen. Der Spieler kann sich mit weniger Wasser für einen größeren Abstand entscheiden oder mit mehr Saat und Arbeit den Ertrag auf gleicher Fläche erhöhen. Bei engem Bestand senkt die Lichtkonkurrenz die Güte. Mangelt es an Stickstoff, Phosphor oder Kalium, verliert der Bestand außerdem den Mehrertrag. Je nach verbleibender Wachstumszeit hilft Kompost. Offener Boden lässt häufiger Unkraut aufkommen. Individuelle Lichtverhältnisse, Krankheitsdruck und Wurzelräume stehen noch aus. Eine Vorschau reserviert nichts. Die Dichte eines erteilten Auftrags bleibt bis zum Abschluss oder Abbruch stabil.

Tagesausgabe und Hofrat lesen ausschließlich vorhandene Daten. Keine erneute Preisziehung beim Öffnen, kein Verbrauch beim Ansehen, kein autonomer Auftrag durch einen Hinweis. Die aktuelle Empfehlung stammt aus C# und benötigt kein Sprachmodell. Die lokale generative Anbindung bleibt ein gesondertes Vorhaben. Fotoansicht und Zeitsperre greifen nicht in die Wirtschaft ein.

## Zuständigkeit und Prioritäten

Die [124 lokalen Themen](../../FEATURE_REGISTRY.md) ordnen Quellen, neuere Entscheidungen, Prüfkriterien und Belege. P0 schützt Handstart, Spielfluss und Integrität. Die [47 Gruppen mit unterschiedlichen Altstatus](../../REGISTRY_AUDIT.md) erhalten jeweils eine eigene Begründung. Alle 2.226 verfügbaren Einzeltexte haben einen Themenbezug. Die fachliche Einzelabnahme und der Vergleich mit nicht überlieferten Originalständen bleiben offen. Frühere 2D-Vorgaben und Parallelwelten sind historische Bezüge. Die 3D-Fassung hat Vorrang.

## Nächste Schritte in der Entwicklung

**Nächstes zusammenhängendes Paket.** Den Übergang von festen Beetflächen zu individuellen Pflanzorten aus Sicht eines kleinen und eines dicht genutzten Gartens entwickeln. Erst eine zusammenhängende Kette von Flächenentwurf, artspezifischem Abstand, Werkzeugeinsatz und Bodenbilanz über Ernteposition, Korb und Weg bis zum eindeutigen Ursprungsnachweis demonstrieren. Raster optional erhalten. Vorherige Beetbestände, 18 Kulturen, Sorten, Feuchte und Verkauf als Referenz prüfen. Abnahme durch zwei verschieden geformte Anlagen mit gleicher Fläche, echter Bedienprobe, parallelen Wasserszenarien, unterbrochener Ernte und Wiederaufnahme. Anschließend Verarbeitung über Zwischenlager und Beschaffung durch gewerbliche Käufer ausbauen. Die [neuen Betriebsproben](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.18.md) bilden die Referenz für Preis, Reichweite und Verderb.

**Regel für Veröffentlichungen.** Kleine Commits und unabhängige Tests bleiben Pflicht. Eine Auslieferung bündelt einen vollständigen, spielerisch neuen Ablauf von Planung und Finanzierung bis zu Ausführung, Folgen und Wiederaufnahme. Kern, Daten, UI, 3D-Darstellung, Ton, Varianten, Ökonomie, Fehler, Speicherung und Laufzeit gemeinsam prüfen. Neue Versionen erst nach dem Vergleich mit dem Vorgänger und der Prüfung der tatsächlichen Bedienung ausgeben. Bei technischen Grenzen bleiben der letzte belastbare Commit und präzise offene Arbeiten erhalten. Die folgenden Punkte beschreiben zusammenhängende Ziele. Stabilisierungen können Bestandteil des nächsten Pakets sein.

1. **3D Visual & Gameplay Polish.** Die Gartenroute bei eng benachbarten Nummern, auf großen Flächen und nach einem Tageswechsel prüfen. Die Prognose mit gleichzeitigem Verkauf durch Mira und an dicht besetzten Apfelbäumen abgleichen. Nach den Vergleichsmessungen am Dorfplatz den Zeichenaufwand nach Gebäuden, Pflanzen und Figuren aufschlüsseln. Weniger Details in der Ferne dürfen Wege und Käufer nicht verändern. Danach Tastaturwege, Schrift, Kontraste, überlagerte Fenster, Arbeits- und Rezeptvorschauen sowie die Bedienung bei vielen Aufträgen mit echten Spielerinnen und Spielern prüfen. Dazu Wegzeiten bei starkem Gefälle und das Arbeitsbild bei langen Aufträgen nachprüfen. Auf Windows 11 Erststart, lange Wege, Kamera an Hausecken, Eingangskollisionen, Schrittfolge, Interaktion im Dunkeln, Menüfokus, Stallgeräusche und Skalierung prüfen. Aktuelle 3D-Modelle und Animationen an den häufigsten Kameradistanzen verfeinern. Mögliche Übernahmen aus dem Alpha-Archiv einzeln an heutigen Entscheidungen und identischen Spielabläufen prüfen. Ein aktives 3D-Projekt genügt.
2. **Freier bauen und pflanzen.** Die zehn weiteren Kulturen als Beispiele für frei gesetzte Einzelpflanzen, Reihen und Mischbestände verwenden. Erreichbarkeit, Kronenraum, Wurzelbedarf, Handarbeit und Ertrag je Quadratmeter in denselben Entwürfen prüfen. Die Lücken im [Pflanzenbestand](Pflanzenbestand.tsv) nach Quellenlage schließen. Aufbauend auf den veränderbaren Punkten zuerst die Griffe bei überlagerten Fenstern, engen Abständen und sehr großen Flächen prüfen. Enge Nachbarschaften, Hofgrenzen und diagonale Zwischenräume vor kleineren Bauzellen und weiteren frei wählbaren Abmessungen prüfen. Den Wendebedarf späterer Fahrzeuge gesondert bewerten. Der [Vergleich der Anbaufolgen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.16.md) zeigt den Vorteil enger Saat auf gepflegtem Boden und ihre Kosten bei mangelnder Versorgung. Den Einfluss von Wasserknappheit, Wurzelraum und Licht in weiteren Wetterlagen prüfen. Den Wechsel von ebenen Flächen zu Terrassen auf Umwege und Mehrkosten prüfen. Geschwungene Wege, Umrisse und versetzte Beetgruppen in mehreren tatsächlich bewirtschafteten Hoflayouts vergleichen. Vor der Weltvergrößerung Ecken, Sackgassen und Zugänge nach einem Umbau prüfen. Variable Gebäudegrundrisse, feinere Winkel, weitere Beläge, Tore sowie Pflanzabstände, Wasserverlust, Nährstoffe und Konkurrenz pro Art bleiben Ausbauziele.
3. **Transport und regionale Wirtschaft.** Die bereits an Einkäufe gekoppelten Geschäftskassen und den Lohnzufluss der Haushalte auf eine regionale Arbeitgeberrechnung erweitern. Nachfrage und Lagerwert über mehrere Betriebe abstimmen. Die [Wegvergleiche](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.14.md) mit 18 Radieschen und dem Mischgarten auf größere Bestände und Helferschichten ausweiten. Die Wege zwischen Ernte, Haus und Stand bilden die Grundlage für weitere Lagerorte, Leerfahrten, Kühlung, Lieferverträge, bedarfsgerechte Angestellte und eigenständige Nachbarbetriebe. Erst danach weitere generierte Dörfer und bei Bedarf nachladbare Flächen mit dauerhaftem Besitz. Leere Grundstücke bleiben vom Kauf eines bestehenden Betriebs getrennt.
4. **Früher lokaler KI-Versuch.** Ein Gespräch und ein verhandelbares Angebot mit Persönlichkeit, begrenztem Gedächtnis und prüfbarer Waren- und Geldbuchung. Core bleibt offline ohne Modell. Für Enhanced, Advanced und Ultimate sind llama.cpp, GGUF, CUDA und CPU-/GPU-Mischbetrieb Kandidaten. Zeitüberschreitung und ungültige Antworten führen zurück zur nativen Entscheidung. Grafik und KI teilen ein begrenztes Speicherbudget.
5. **Weitere vollständige Spielabläufe.** Nach der ersten Fischzucht die Kühlung, Absatzgrenzen und Koexistenz mehrerer Arten vertiefen. Weitere Tierarten ohne Schweine, Zucht, Verwertung und Handwerk. Danach bezahlbare Alternativen zwischen Handarbeit, Dienstleistung, Miete und Maschinenkauf. Der erste Traktor braucht Einsatz, Betankung, Betriebsstunden, Verschleiß, Werkstatt und Wiederverkauf. Spätere Ernteketten schließen Transport und Anbaugeräte ein.
6. **Langfristige Welt.** Weitere Bedürfnisse und gewichtete Eigenschaften der Figuren, demografische Entwicklung, Naturereignisse, Diebstahlrisiko, Versicherungen, vernetzte Sensoren, Licht und Wasser, Genetik, Forschung, Tourismus, Betriebsnachfolge, Präzisionslandwirtschaft und modulare Versorgungsnetze. Studio, Development Center, Analytics, Chronik und Simulation Lab begleiten diese Systeme. Die früheren Inhaltsziele bleiben Planungsgrößen.

## Verbindlicher Qualitätsmaßstab

Jede Änderung braucht eine Entscheidung des Spielers, präzise Voraussetzungen, Ressourcenbilanz, räumlichen Bezug, eine Alternative und einen Lebenszyklus bis zum Entfernen oder Verderb. Tests prüfen Erfolg, Abbruch, Mangel, Wiederherstellung und Wechselwirkungen. Funktion, Grafik, Spielspaß, Leistung und Windows-Freigabe werden getrennt bewertet. Eine fehlende Prüfung bleibt offen. Der Bestand aus [Weitental 1](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental/FEATURE_REGISTRY.md) bleibt nachvollziehbar. 2D-Primärdarstellung und kostenlose Startmaschinen sind ausgeschlossen. Getrennte Standorte bleiben zurückgestellt.
