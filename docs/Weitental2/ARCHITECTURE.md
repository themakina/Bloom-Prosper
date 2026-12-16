# Bloom & Prosper · Architektur und Datenmodell

[Zuständigkeiten](../../ARCHITECTURE.md) · [Stand je Funktion](../../FEATURE_REGISTRY.md) · [Prüfungen](TESTING.md)

## 0.2.0.31 · Hofansicht und Vegetation

[Botanical](../../native/Tal/Botanical.cs) teilt Gestaltung, Schrift und Skalierung zwischen Hofansicht und Dialogen. [Navigation](../../native/Tal/Navigation.cs) und [Objektkarte](../../native/Tal/ObjectCard.cs) führen zu bestehenden Befehlen. Die [Produktvorschau](../../native/Tal/ModelPreview.cs) zeichnet ein eigenes Modell nur bei Änderungen. Sie bucht weder Artikel noch Geld.

[WorldActions](../../native/TalCore/WorldActions.cs) nennt je Objekt die Handgriffe mit Dauer, Weg, Geld, Wasser und Sperrgrund. Ob ein Handgriff möglich ist, entscheidet der jeweilige Planungsbefehl. Der Katalog führt ihn zur Probe aus und nimmt ihn zurück. Die Vorschau rechnet mit denselben Wegen und Arbeitszeiten wie der Tagesablauf. Das [Weltmenü](../../native/Tal/WorldMenu.cs) zeichnet daraus das Rechtsklick-Menü, die anklickbaren Marken und die Personenkarte. Es bucht nichts selbst. Während einer Pause führt [SeatMotion](../../native/Tal/SeatMotion.cs) die Figur vom Zugang zum Stuhl. Kamera und Namensschild nutzen denselben Weg.

In Entwicklung auf main führt [Workforce](../../native/TalCore/Workforce.cs) Bewerbungen, Verträge, Stufen, Kurse und Löhne. [Roster](../../native/TalCore/Roster.cs) beginnt und beendet Schichten mit der Spieluhr, bucht den Lohn je Person und Tag genau einmal und rechnet nachts Zufriedenheit, Krankheit und Urlaub. [CrewWork](../../native/TalCore/CrewWork.cs) vergibt Hofarbeit an Angestellte. Dieselbe Prüfung liefert die Auskunft für das Fenster und entscheidet die Vergabe: Qualifikation, Schichtzeit, Weg, Lagerplatz, Gießkanne und Schubkarre. Angestellte nutzen die Auftragsarten, Wege und Buchungen der Hofperson und haben eigene Figuren außerhalb der Dorfbevölkerung. Planungsbefehle der Hofperson fragen vor der Vergabe, ob ein Ziel schon beim Personal liegt. Das [Fenster Personal](../../native/Tal/StaffWindow.cs) zeigt Team, Aufgaben, Bewerbungen und Lohnbuch und bucht nichts selbst. [CrewView](../../native/Tal/CrewView.cs) zeichnet die Figuren im Dienst.

[Botany](../../native/Tal/Botany.cs) liest die eingebetteten Blatt- und Fruchtdaten. [Sod](../../native/Tal/Sod.cs) verwendet dieselben Belegungsdaten wie die übrige Wiese und gruppiert die Halme in MultiMeshes. Die Grafikstufe wählt das Netz, die Simulation liefert Schnitthöhe und Trittspuren.

## 0.2.0.30 · Beetgeometrie und Mikroklima

[Crops.Variant](../../native/Tal/Crops.cs) leitet die Form aus Weltstartwert und Position im Zwei-Meter-Raster ab. Auf jedem Quadrat aus zwei mal zwei Beeten kommen alle vier Varianten vor, auch über die Nullachse hinweg. [Weltaufbau](../../native/Tal/WorldView.cs) und [Standfläche bei der Arbeit](../../native/Tal/WorkView.cs) verwenden dieselbe Zuordnung. Die Form belegt kein Feld im Spielstand. Die Pflanzen teilen sich Modelle nach Kultur, Wachstumsstufe, Form und Pflanzdichte.

## 0.2.0.29 · Spielzustand und Darstellung

[Valley](../../native/TalCore/Valley.cs) liefert Grundriss, Preis und Zugang der Terrasse. [WorldView](../../native/Tal/WorldView.cs) setzt die zugehörige Variante und bindet die beweglichen Teile von Gewächshaus und Regenstation. Die Darstellung liest Aufträge und Wasserreserve. Sie führt keine Buchung aus. Das Speicherformat bleibt BPTAL02. [Aufbau und Vergleichsszenen](GRAFIK.md)

## 0.2.0.28 · Vorschläge und Handlungen

[Bloom Intelligence](../../native/TalCore/BloomFramework.cs) verwaltet die Freigabe je Modul. Der [Modellzugriff](../../native/TalCore/ModelAdvice.cs) ist optional. Angebote und zulässige Wege werden vom Spielkern bestimmt. [Zuständigkeiten nach Tätigkeit](../Hofgarten/KI.tsv)

## 0.2.0.27 · Vegetation

Der Hof hält die dauerhaften Pflanzendaten. [PlantSignals](../../native/Tal/PlantSignals.cs) überträgt Zustände an die Darstellung. Grafikprofile, Sichtweite und Instanzierung bleiben davon getrennt.

## 0.2.0.25 · Vorschauen und erneute Prüfung

[ProjectCooling](../../native/TalCore/ColdChain.cs) rechnet den Tagesabschluss für alle Standorte in derselben Reihenfolge wie die Abrechnung. CompareCooling variiert nur Betriebsstufe und Grenze des gewählten Schuppens. Unterwegs befindliche Ware bleibt vom Zeitgewinn am Startort ausgenommen. Der Vergleich zählt fällige Ware unter den Portionen, die tatsächlich die nächste Dreiergrenze erreichen. Eine unterbrochene Anlage benötigt rechnerisch Netzstrom, belastet das Guthaben jedoch nicht.

[OtherLoads](../../native/TalCore/DispatchAdvice.cs) prüft Varianten eines gesperrten Entwurfs mit [PlanFreight](../../native/TalCore/Freight.cs). Ein anderer Zielschuppen behält die gewählte Charge. Bei einer Leerfahrt zurück zum Hof wäre nichts zu transportieren, deshalb kommt diese Variante nur mit tatsächlich frei verfügbarer Ware zustande. Das Übernehmen einer Alternative setzt den Entwurf und verwirft das zwischengespeicherte Angebot. Send vergleicht vor dem Start erneut Waren, Preis und Weg.

[DetailReturn](../../native/Tal/DetailReturn.cs) bindet das Rücksprungziel an den aktuellen Hof. Beim regulären Menüwechsel wird es gelöscht. Gespeichert werden für den Rückweg nur Eingaben und Auswahl. Aktuelle Bestände, Kosten und Aufträge stammen weiter aus dem Hof. Neue Anzeigezustände gelangen nicht in die Spielstände.

## 0.2.0.23 · Einkauf über mehrere Regale

[Bedarf](../../native/TalCore/SeedDemand.cs) berechnet die fehlenden Portionen über freie Saat, noch ausstehende Lieferung und Wagen. Unter allen lieferbaren Kombinationen ohne Überschuss entscheidet erst die Deckung, dann der Kassenpreis und zuletzt die kleinere Zahl von Gebinden. Die kleine Schleife ist durch den Regalvorrat begrenzt.

[Regalroute](../../native/TalCore/ShoppingRoute.cs) wählt Mengen in Listenreihenfolge aus. Die Wegsuche führt danach jeweils zum nächsten erreichbaren Regal und zur Kasse. Sie garantiert keine global kürzeste Rundreise. Die Anzeige hält die letzte Berechnung passend zum Weltstand vor. Beim Start werden Verfügbarkeit und Angebot erneut geprüft. Die Figur erledigt reguläre Regalaufträge und wartet an der Kasse. Das Wagenlimit gilt für alle Positionen zusammen, Lieferkosten folgen separat. Die Zahlung schreibt die offene persönliche Liste nach Artikel fort. ReceivingSpace prüft für den Rundgang und die Kasse dieselben Voraussetzungen. Beim Teilkauf teilen sich alle Glasgrößen das Regal. Manuell in den Wagen gelegte Gläser zählen mit. Eine Baustelle hat eine eigene Materialrechnung.

[Anleitungen](../../native/TalCore/Wegweiser.psv) und [Begriffe](../../native/TalCore/Begriffe.psv) nutzen die bestehenden Navigationsziele. [Lernwege](../../native/TalCore/Walkthrough.cs) reagieren je nach Schritt auf Zustand, neues Ergebnis oder konkrete Bedienung. Optionale Daten für Kursfortschritt, Wagenlimit und Bauziel dürfen bei alten Spielständen fehlen.

## Marktzugang und Hilfe

Die öffentliche Anschlussfläche ergänzt den lokalen Weggraphen in vier Ausrichtungen. MarketHall definiert Eingänge, Kollision, Regal und Standpunkt sowohl für WayMap als auch für die 3D-Auswahl. Der alte Geländeraster behält seine Indizes. ShopFloor reserviert Ware im Wagen. Provision prüft sie vor der Übergabe erneut. BuildingSupply hält jede Lieferung auf einem Transportweg bis zur Entladung. Assembly macht die Gebäudefunktion erst nach Montage verfügbar. Das Gartencenter verwendet bestehende Pflanzen-IDs.

[Wegweiser](../../native/TalCore/Wegweiser.psv) referenziert die stabilen Schlüssel der Opportunities. Zweck, Schritte und Alternativen kommen aus dem Textbestand, Sperrgründe und Prognosen aus dem aktuellen Hof. Vor dem Sprung wird das Ziel erneut geprüft. GuideSheet pausiert die Welt über der aktuellen Ansicht. Lernschritte lesen echte Zustände und können bereits erfüllte Bedingungen anerkennen. Die Hilfestufe ändert keine Spielregel. Die optionalen Felder fehlen in alten Daten und bleiben bis zur Verwendung leer. Die Vollständigkeitsprüfung in HallTests verlangt je Schlüssel Text, gültige Verweise und bekannte Lernziele.

## Von der Vorschau zur sichtbaren Zustandsänderung

Die Fachlogik bleibt in TalCore. [Provision](../../native/TalCore/Provision.cs) verwendet den Saat- und Gebindekatalog, den Bestand der Verkaufsstelle, dieselbe Hofkasse und die bestehenden Personenwege. Ein unverbindlicher Wunschzettel reserviert nichts. Beim Bezahlen werden Angebot und Bestand geprüft. Der bezahlte Beleg ordnet jeden Artikel genau einem Abschnitt zu. Der erste Teil liegt bereits am Hof, danach folgt die aktuelle Ladung, der Rest wartet am Schalter. Stückzahl, Gramm und Milliliter begrenzen jede Tour. Erst beim Entladen entsteht nutzbarer Bestand. Die Kassenprüfung berücksichtigt auch Verkäufe, die aus dem 112-Tage-Journal herausgefallen sind. Der Markt finanziert begrenzten Nachschub aus eigenen Mitteln und bezahlt ihn bei Lieferung. In Entwicklung auf main gibt die [Lieferkette](../../native/TalCore/SupplyChain.cs) jedem der sieben Lieferanten eine Lieferzeit, hält Ware bei Schnee einen Tag auf und setzt je Jahreszeit einen Engpass. Die Lieferanten bleiben eine externe Bezugsquelle ohne eigene Konten.

[Fixtures](../../native/TalCore/Fixtures.cs) beschreibt erlaubte Schalter und ihre Wirkungen. Die Figur muss das Ziel erreichen und ihre Tätigkeit beenden. Spielstand und Darstellung verwenden denselben Anschlusszustand. [Storefront](../../native/Tal/Storefront.cs) liest den Bestand, das wartende Paket und die Verladung aus der Simulation. Der Lichtschalter beeinflusst die einzelne Lampe zusätzlich zur Tageszeit und zum Hauptschalter. Das Ventil beeinflusst den Zufluss in den Speicher, Niederschlag auf Beete bleibt davon unabhängig.

[WaterQuality](../../native/TalCore/WaterQuality.cs) ergänzt vorhandene Literbestände um ein optionales Herkunftsbuch. Vorbestand ohne Herkunft bleibt unbekannt. Die Teilung erhält Restmengen und verrechnete Gebühren. Die Messhistorie zeigt höchstens 24 Proben. Der pH-Mischwert verwendet ein vereinfachtes Carbonatgleichgewicht bei 25 °C. Zusammensetzung, Abscheidung, Energie, Gebühren, Auswaschung und kulturspezifische Reaktion sind Modellannahmen des Spiels. Fachliche Orientierung bieten die [USGS-Grundlagen zur Alkalinität, Kapitel 6.6](https://www.usgs.gov/publications/chapter-a6-section-66-alkalinity-and-acid-neutralizing-capacity) und die [FAO 56, Tabelle 23](https://www.fao.org/4/X0490e/x0490e0e.htm). Die Tests belegen die Rechnung im Modell. Es handelt sich um keine analytische Kalibrierung.

[Trials](../../native/TalCore/Trials.cs) verbindet den Arbeitsabschluss mit den Erntedaten zweier Beete. Beide Ernten werden zum selben Markttag verglichen. Saatersatz und zugeteilte Aufbereitungsgebühren sind Teilkosten. Die Vorschau bucht keinen Umsatz. [LotReview](../../native/TalCore/LotReview.cs) trennt gesperrte und freie Ware bei gleichbleibendem Alter und prüft Teilfreigaben. [Financing](../../native/TalCore/Financing.cs) trennt Geldzufluss, Tilgung und Zinsaufwand. Die Höhe des neuen Kreditrahmens hängt unter anderem von den Verkäufen der letzten 14 abgeschlossenen Tage ab. Offene Verträge behalten die gewählten Regeln.

Die Altform des Gießziels bleibt für bestehende Aufträge lesbar. DoseLitres erlaubt im neuen Auftrag Gaben ab 0,01 l. Fehlt der Zusatz, gilt das bisherige Ziel. Bei Nachfüllung und Ausführung gelten erneut tatsächlicher Bestand und Bodenfeuchte.

## Gießziele

Das [Werkzeug](../../native/Tal/WaterRoute.cs) übergibt ein Ziel an die Flächenauswahl. Der Auftrag speichert einen Wert von 0 bis 99. 0 verwendet das heutige Defizit, die Vollgabe 100 wird als fehlendes Feld gespeichert. Dadurch behalten bisherige Aufträge ihre Bedeutung. Nur eigene Beet-Gießaufträge dürfen das Feld tragen. Der [Kern](../../native/TalCore/Irrigation.cs) bestimmt die benötigten Liter beim Planen, Nachfüllen und Gießen aus der jeweils aktuellen Feuchtigkeit. Das Modell verbucht bei Arbeitsabschluss höchstens den Kanneninhalt.

[GardenRun](../../native/TalCore/GardenRun.cs) ersetzt ausschließlich noch offene Aufträge im Entwurf. Die Sparrunde sortiert vorübergehend nach Mindestbedarf und erhält für die Ausführung die gewählte Reihenfolge. Sie maximiert die Zahl vollständiger Gaben im Tagesvorrat. Arbeitszeit, Erntewert und Weglänge sind dabei keine Optimierungsziele. Beim Bestätigen werden Auftragsfolge, Zeit, Revision, Wegfortschritt und Wasserstände erneut geprüft. Änderungen während der Planung erfordern eine neue Vorschau.

## 0.2.0.19 · Zustand, Dateigrenze und Bildaufbau

- [ValleyStore](../../native/TalCore/ValleyStore.cs) verwaltet die Version je Platz, Dateisperren und Sicherungen. [SnapshotRules](../../native/TalCore/SnapshotRules.cs) führt die ausgelagerten fachlichen Prüfungen aus. Bei einem überholten Stand ist ein erneutes Laden oder eine freie Kopie erforderlich. [Vertrauensgrenzen](../../SECURITY.md).
- [VisualSettings](../../native/Tal/VisualSettings.cs) hält zulässige Optionen und Profile. [VisualWindow](../../native/Tal/VisualWindow.cs) wendet sie an, speichert sie und startet das Messfenster neu. [Daylight](../../native/Tal/Daylight.cs), [Landscape](../../native/Tal/Landscape.cs) und [Waterfront](../../native/Tal/Waterfront.cs) verändern die Darstellung. Ein Profilwechsel darf niemals das Pflanzenmodell, Lichtangebot der Simulation, Wetterereignisse oder Fischbestände ändern.
- [RenderMonitor](../../native/Tal/RenderMonitor.cs) begrenzt das Fenster auf 600 Bilder. [VisualBenchmark](../../native/Tal/VisualBenchmark.cs) hält Eingabedaten und Maschinenmessung getrennt. Keine Hochrechnung von Gerätewerten aus Renderzählern. [Prüfung und Rohdaten](GRAFIK.md).
- [Roslyn-Vergleich und Warnungsinventar](../../CODE_QUALITY.md) ergänzen die [Prüfkette](../../native/Tools/freigabe.py). Archivquellen werden nicht als neues Spiel ausgeführt.

[Master](MASTER_CONCEPT.md) · [Prüfregister](../../FEATURE_REGISTRY.md) · [Tests](TESTING-0.2.0.19.md)

## 0.2.0.18 · Ein Los vom Ursprung bis zum Verbrauch

Die [Rundenplanung](../../native/TalCore/Freight.cs) und der [Absatzvergleich](../../native/TalCore/SalesRoutes.cs) lesen denselben Zustand wie [Warenwirtschaft und Reservierung](../../native/TalCore/Hauling.cs). Die Oberfläche kennt keine eigene Preisformel. Die Zuordnung zum [Systemauftrag](../Hofgarten/Systembezug-45.psv) beschreibt auch den noch offenen Teil.

| Fachliche Grenze | Umsetzung und Prüfkriterium |
|---|---|
| Identität | Die Katalog-ID bezeichnet Inhalt und Sorte. Das Los trägt laufende ID, Erzeuger, Erntetag, Qualität und Ablauf. Beim Aufteilen entsteht eine neue ID mit gemeinsamer Ursprungs-ID. Ein Eintrag in einer Zutatenliste erhöht keinen Bestand. |
| Summen | Korb- und Hausmengen bleiben die vorhandene Mengenbuchführung. Die Chargen müssen deren Summe je Ware und Güte ergeben. Ein Kühlplatz ist eine Teilmenge davon. Unterwegs reservierte Stücke können weder anderweitig gekauft noch verarbeitet werden. |
| Planung | Herkunftslager, Ziel, Traglast, Person, optional ein Los, Auswahl der Haushalte und Prioritäten bilden eine Anfrage. Unter den zugelassenen vier Adressen alle nichtleeren Teilmengen prüfen. Für die nach Bedarf und Etat zusammengestellte Ladung die Reihenfolgen der Türen nach Zeit und Erlös vergleichen. Die Zuteilung selbst ist eine Heuristik. |
| Vergleich | Gleiche Übergaben nur einmal anbieten. Für Regionalabnahme aus dem Haus zusätzlich tatsächliche älteste Lose prüfen. Die Option „Nur diese Ladung“ verlangt dieselben Los-IDs in denselben Mengen. Preisauskunft, Angebotsgrenzen und Kassenvergleich bleiben bei bloßem Öffnen unverbindlich. |
| Zeit | Spielminuten folgen aus Wegkosten, Takt, Warte- und Arbeitsdauer. Bei Auftragserteilung und Zeitfilter je einen Wachschritt für die Abholung sowie Warten und Übergabe pro Halt reservieren. Tatsächliche Zeit durch die laufenden Figuren bestimmen. Bei 0,05 s je Teilschritt und zwei Spielminuten pro Sekunde sind das höchstens 0,9 Min. Puffer für vier Halte. |
| Ausführung | Bei Bestätigung Wege, Preis, Adressen und Lager erneut prüfen. Nach Abholung jede erreichte Übergabe einzeln abrechnen. Vor der nächsten Tür bleibt der Rest gebunden. Abbruch nach Abholung erzeugt einen Rückweg. Bei Tageswechsel unzustellbare Frischware ausbuchen, haltbare Restmengen zurückführen. |
| Verlauf | [Vorlagen](../../native/TalCore/RepeatedRoutes.cs) speichern Vorlieben ohne Chargenbindung und ohne Liefergarantie. Ein begonnener Auftrag behält seine Zuordnung. Erst vollständige Touren verschieben die Erinnerung. Auch Teilzahlungen zählen zur Umsatzsumme. |
| Haushalte | [Direkte Kaufentscheidungen](../../native/TalCore/BuyerChoice.cs) berücksichtigen Restzeit, bevorzugte Ware, bereits gelagerte Stücke, Kaufkraft und Weg. Beim Tageswechsel zuerst die kurz haltbaren Vorräte verbrauchen und danach abgelaufene Bestände abschreiben. Vertragslieferungen sind eigene Geschäftsvorgänge. |
| Nachweise | Die letzten 64 Übergaben, Verluste und Umlagerungen bewahren die belegten Mengen samt erreichbaren Eingängen. Gebundene Eingangsprodukte mehrerer Sorten bleiben unterscheidbar. Bei langen Verarbeitungsketten fehlen noch eine mehrstufige Kostenverteilung und ein Archiv alter Belege. |

### Tagesgrenze und Versorgungsbilanz

[Kälte](../../native/TalCore/ColdChain.cs) wird für frische Waren am konkreten Lagerort abgerechnet. Die Anlage kostet am Tag der Anschaffung Geld. Nur wirksamer Betrieb kostet Energie. Der Verbrauch in kWh beträgt im Spiel 0,48 je belegter Zwölfergruppe plus 0,06 je kühlbarem Stück. Intensivbetrieb multipliziert mit 1,65. Sommer und Winter haben die Faktoren 1,3 und 0,7. Das Dach liefert höchstens 1,8 kWh, vermindert durch Wetter und Winter und begrenzt durch die eigene Last. Die verbleibende Energie kostet 0,34 €/kWh. Es gibt weder Einspeiseerlös noch einen impliziten Kredit.

Die [Nachtvorschau](../../native/TalCore/FarmReview.cs) verwendet dieselbe Tagesplanung wie die Abrechnung und verteilt knappes Geld in stabiler Reihenfolge der Standort-IDs. Der Verkauf geladener Ware hat Vorrang vor einer fiktiven weiteren Kühlgutschrift am Ausgangsort. Nach drei Kühlpunkten verlängert sich die Haltbarkeit um einen Tag. Erloschene Ansprüche starten beim Umlagern nicht neu. Letzte 28 Stromwerte und 112 Kassenabschlüsse begrenzen die Auswertung. Stromzähler und Kasse halten auch die laufenden Summen.

[Kompost](../../native/TalCore/Recycling.cs) arbeitet auf ausgeschiedenen Rohwaren. Bereits verladene oder fest zugesagte Mengen werden bei der Auswahl geschützt. Nur der Hoflageranteil kommt in Frage. Für jedes Sammelobjekt muss die Zahl der übernommenen Stücke der noch wartenden Menge plus vier je bestehendem Ansatz und je gesiebter Portion entsprechen. Die eigentlichen Lebensmittel bleiben abgeschrieben. Wärme, Wasser und manuelle Arbeit führen zu einem nutzbaren Düngervorrat.

BPTAL02 kann ohne den optionalen Logistikzustand gelesen werden. Aus fehlenden Angaben wird keine Ausstattung abgeleitet. [ValleyStore](../../native/TalCore/ValleyStore.cs) prüft Standorte, Kapazitäten, Chargen, Kundenzusagen, Arbeitszustand, Vorrats- und Reststoffbilanzen vor Verwendung. Ein Unterbrechungstest muss dieselben Mengen und Cent ergeben. Bei einer neuen Ausgabe immer eine Kopie älterer Rohdateien behalten.

## 0.2.0.17 · Herkunft und Lebensdauer

[Stammdaten](../../native/TalCore/Inhalte) tragen Schemaversion 1. [BloomContent](../../native/TalCore/BloomContent.cs) prüft beim Aufbau Eindeutigkeit, Querverweise und typisierte Eigenschaften. Der Katalog leitet Einträge aus vorhandenen Kulturen, Waren, Bauten und Rezepten ab. Die [Ausgabe](../BloomContent/Katalog.json) ist eine reproduzierbare Ansicht und wird nicht in das Spiel zurückimportiert.

Stammbegriff, Sorte und Instanz bleiben getrennt. Zur Laufzeit verweisen individuelle Objekte und Lose auf stabile IDs. Saison, Feuchte, Alter, Position, Besitz, Geld und Aufträge gehören der Simulation. Sorten- und Verpackungsprofile liefern Regeln für mehrere Ansichten. Die [Oberfläche](../../native/Tal/ContentWindow.cs) zeigt Kosten an und reicht eine Entscheidung an den Kern weiter. Weder Navigation noch Maschinenvergleich legen Weltobjekte an. Aufträge prüfen den Zustand bei der Ausführung erneut. Entwürfe für Studio werden außerhalb der laufenden Welt getestet.

Den Textbestand gemeinsam lesen, schwere Ressourcen erst bei Bedarf laden. Vor einem größeren Katalog räumliche Abfragen für die Partnerwahl, Speicher für vorgeladene Bilder und Seitenaufbau messen. Eine lesbare ID in einer zukünftigen Mod ist kein Ausführungsrecht. Unbekannte aktive Profile ablehnen, die letzte gültige Fassung erhalten.

## Ein Name, ein Taxon und eine freigegebene Kultur

[PlantAtlas](../../native/TalCore/PlantAtlas.cs) lädt die eingebetteten Tabellen und 19 Profile. Referenzen, Artbezug, zulässige Nutzung, grafische Form, Einheiten, Erntefolge, Preispräzision und Käufer sind Startbedingungen. Eine Namens-ID kann auf dasselbe Taxon wie eine andere ID zeigen. Merklisten, Spielwaren und Beete verwenden getrennte Schlüssel. Der Hof ergänzt eine Kopie des bisherigen Katalogs. Ein Beet bekommt den Katalog beim Anlegen und Laden erneut zugeordnet.

[GardenDiary](../../native/TalCore/GardenDiary.cs) gehört zum Spielstand. Hofrat und Tageswechsel ermitteln Nachbarn mit derselben Standortfunktion. Sie erzeugt je Durchlauf einmal ein Verzeichnis der Freilandbeete nach Koordinaten und überspringt reife Kulturen als Empfänger. Hohe reife Pflanzen können weiterhin Schatten werfen. Der 3D-Hof arbeitet direkt mit den gebuchten Wassermengen im Boden. Die Suche nach Sprinklerfeldern bleibt auf den historischen Kern ohne räumliche Wasserbilanz begrenzt. Das Prüfen der einzelnen Nachbarpositionen bleibt pro Beet begrenzt. Die Einzelabfrage im Inspektor sucht noch in der Hofliste. Die Wachstumsberechnung nutzt Mindestfeuchte, Dichte und die vorherige Exposition. Die Auftragsprüfung verhindert konkurrierendes Ernten und Saatnehmen. Unterbrechung und Wiedereinstieg gehören zu den [Kernproben](../../native/TalTests/BotanyTests.cs).

BPTAL02 bleibt lesbar. Erst nach Prüfung des bisherigen Speicherzustands werden fehlende Marktschlüssel und ein Buch ab dem aktuellen Hoftag angelegt. Ältere Tagesberichte dürfen genau die erst später eingeführten Waren auslassen. Favoriten, Notizen, Erntetage, Belastung und Samenreife sind bei der Prüfung einzuschließen. Rückwärtskompatibilität mit älteren Programmen ist nicht zugesichert. Die [fachlichen Grenzen](BOTANIK.md) gelten auch für neue Inhalte.

## Wegvorschau und Handarbeit

[GardenRun](../../native/TalCore/GardenRun.cs) erstellt einen vorübergehenden Entwurf aus dem bestehenden Auftragsbestand. Er übernimmt die restliche Kante, den schon festgelegten Laufweg und die Restarbeit. Die Prüfung umfasst Weltidentität, Wegekarte, Revision, Uhr, Schritt, Wasser und Aufträge. Ein Entwurf kann nur bereits freigegebene Ziele auslassen oder benachbarte gleichartige Aufträge umordnen. Laufende Arbeiten, Einlagerungen und Brunnenaufträge bleiben gebunden. Der Entwurf enthält keine frei eingebbaren Kosten, Ziele oder Mengen. Die Bestätigung prüft erneut und übernimmt die Folge einmal. Speichern erhält ausschließlich bestätigte Aufträge im bestehenden BPTAL02-Format.

[WayMap](../../native/TalCore/WayMap.cs) verwendet dieselben Kantenkosten und Eckregeln für die A*-Zielsuche und die Suche nach dem zeitlich nächsten erreichbaren Ziel. Das Verfahren prüft eine alternative Folge und verspricht kein globales Optimum. Es bevorzugt mit der Kanne versorgbare Ziele. Beim Vergleich zählen der tatsächliche Brunnenumweg und das Füllen mit. Die Vorschau führt die Bedürfnisse mit Condition.After fort. WorkSpeed schätzt das Tempo in der Mitte des jeweiligen Arbeitsgangs. Temperatur, Bedarf und Ertrag nach Mitternacht werden nicht vorausberechnet. Taktgrenzen können die Dauer leicht verändern.

[Arbeitsansicht](../../native/Tal/WorkView.cs) und [Gartenplan](../../native/Tal/GardenPanelRoute.cs) lesen getrennt aus dem Kern. Das Bodenprofil kombiniert die Geländeprobe, geglättete Wegränder und dieselbe Krume wie das Beetmodell. Ferse und Spitze geben die Ausrichtung vor den Gelenkberechnungen vor. Ein wiederverwendetes MultiMesh zeigt in weniger als 22 m Abstand bis zu 144 kleine Instanzen je arbeitender Figur. Es gibt keine gesonderte Partikeluhr. Wasser bleibt bis zum Abschluss der Arbeit im Simulationsbestand.

## Gewässer und Fischerei

[Fishing.cs](../../native/TalCore/Fishing.cs) führt ein Gewässer je Site-ID. Das Dorf behält zwei erwachsene Tiere jeder Art. Ein öffentlicher Steg erlaubt zwei Entnahmen pro Tag. Die Angel kostet einmalig 16,50 €. Die erste erfolgreiche Entnahme kostet zusätzlich 2,50 € am Dorfsee. Ein Köder kostet 0,65 € je Fisch. Eigene Becken ohne Tageskarte und Fangquote kosten 82,50 € je Abschnitt von 5 × 4 m inklusive Erstfüllung durch den Teichbauer. Ein bis drei Abschnitte teilen sich einen mittigen Steg. Der Brunnen liefert das Wasser für die Küche. Eine vollständige hydraulische Teichbilanz bleibt offen.

| Art | Jungtier | Wachstumspunkte | Mindestqualität | Günstige Nächte je Geburt | Grundpreis | Küchenware |
| --- | ---: | ---: | ---: | ---: | ---: | --- |
| Karpfen | 3,20 € | 6 | 50 % | 4 | 8,75 € | Karpfenfond |
| Schleie | 4,45 € | 9 | 38 % | 6 | 11,50 € | Schleie in Aspik |

Das vereinfachte Spielmodell rechnet mit einem Punkt pro geeigneter Nacht außerhalb des Winters. Gekauftes Futter bringt bei ausreichender Wasserqualität einen zusätzlichen Punkt, kostet 0,80 € je angefangene acht Tiere und belastet die Wasserqualität. Die Fortpflanzung erfordert zwei Erwachsene, freie Plätze, mindestens 65 % Wasserqualität und eine frostfreie Spielsaison. Die Reihenfolge beider Arten wechselt täglich. Die Qualität reagiert auf Wetter, Besatz und Pflege. Schilf kostet 12,50 € pro Abschnitt, belegt zwei von acht Plätzen und verbessert die tägliche Bilanz um sechs Punkte. Uferpflege bringt einmal am Tag bis zu 28 Punkte. Individuelle Alterung und Genetik bleiben offen.

Die Vorschau reserviert keine Waren. Der Kern prüft beim Auftrag und beim Eintreffen Arbeit, Menge, Geld, Eigentum und freien Speicher. Fang, Chargenzugang, Aufwand und obligatorischer Heimweg gehören zusammen. Erst nach der Rückkehr kann man über die Charge verfügen. Rohe Ware ist einschließlich Folgetag verwendbar. Die Küche benötigt einen Fisch, 2 l, 1,85 € und eine Nacht je Glas. Die Haltbarkeit läuft ab Fertigstellung. Die bewusste Abgabe des gesamten Besatzes ist unbezahlt. Erst ein leerer Teich kann umgesetzt oder entfernt werden.

### Bestehende Orte

Alte BPTAL02-Stände erhalten leere Fischereikonten und einen Starttag für die neue Preishistorie. Die bisherige Ortsgeneration wird ohne See rekonstruiert. Auf Wunsch der Spieler sucht die Gemeinde deterministisch einen 5 × 6, 4 × 4 oder 3 × 4 m großen Platz. Die Varianten fassen 16, 9 oder 7 Tiere. Der Suchlauf hält Gebäude, Wege, Bäume und Türen frei. Belegte Laufwege und Zugang werden vor der Vergabe der nächsten ID geprüft. Beim Laden wird der Standort aus der alten Ortsgeneration neu geprüft. Neue Welten reservieren die Fläche vor der Waldverteilung. Abweichende Inventare, Doppelnutzung und inkonsistente Fischbilanzen sind unzulässig.

### Darstellung

[Waterfront](../../native/Tal/Waterfront.cs) erzeugt Ufer und Deck aus den Abmessungen. Die sichtbaren Tiere werden nach Art und Reife bis zu 35 m als MultiMesh dargestellt. [SquareBatch](../../native/Tal/SquareBatch.cs) vereinigt öffentliche Wege im Bild. Anschlussänderungen erneuern den Verbund. Die drei Staudenvarianten folgen der Saison. Die Kollisions- und Wegdaten der einzelnen Objekte bleiben erhalten.

## Ertrag, Ladung und Einlagerung

[Hauling](../../native/TalCore/Hauling.cs) liest ReadyLoad aus dem reifen Beet oder Obstbaum. Beim Beet gilt HarvestUnits einschließlich Nährstoffdefizit. FitsNext entscheidet mit zwei unabhängigen Grenzen über den nächsten Halt. Die nächste zusammenhängende Beeternte muss sowohl in den aktuellen Korb als auch in den freien Vorrat passen. Apfelbäume beginnen eine neue Ladung. Nach dem Pflücken können passende Beetaufträge folgen. Zurück am Haus werden die bereits gebuchten Chargen freigegeben. Unverkaufte Ware bleibt im Bestand.

GardenRun.Project verwendet dieselben Entscheidungen für den Entwurf und die verfügbaren Kaufalternativen. Der zusätzliche Weg hängt am letzten Auftrag der jeweiligen Tour. Ein bereits begonnener Lieferauftrag bleibt ein eigenständiges, gebundenes Ziel. Die Projektion übernimmt aktuelle Ladungen und bereits reservierten Platz. Reicht der Platz nicht, entfällt der Weg im Entwurf. Der Kern prüft beim Losgehen nochmals. Eine Vergrößerung des Korbs setzt die Revision hoch. Laufende Verkäufe durch Mira können die spätere Belegung ändern. Die Vorschau reserviert keinen zukünftigen Platz.

SecureLoad schützt die noch ausstehende Lieferung nach einer Änderung der Aufträge oder einem Wechsel des Datums. Die Änderung der Reihenfolge kann weder die Menge einer Charge erhöhen noch die Ware unterwegs für den Verkauf freischalten. [Person](../../native/Tal/Person.cs) verteilt die Waren einer Mischladung nach den Kennungen der Chargen. Die Zusatzkörbe der Karre verwenden dieselbe Reihenfolge. Die Aufnahme in der Hand folgt dem Fortschritt der Arbeit und erzeugt keinen zweiten Warenbestand.

## Punktentwürfe und verbindliche Aufträge

[Handles.cs](../../native/Tal/Handles.cs) projiziert die gewählte Position mit der Geländeoberfläche. Beetpunkte liegen auf Eckkoordinaten, Weg- und Zaunpunkte auf Zellmitten. Ein Griff behält bis zum Loslassen eine Kopie des Entwurfs. Positionswechsel berechnen die Vorschau neu. Unveränderte Eingaben verwenden den vorhandenen Prüfstand. Der Rücknahmeverlauf enthält ausschließlich die Geometrie und die Auswahl der laufenden Sitzung.

[PlotContour.cs](../../native/TalCore/PlotContour.cs) validiert Konturen in Meterkoordinaten. Nicht benachbarte Berührungen, Selbstschnitte, Rückläufe und doppelte Ecken sperren Flächen. Bei offenen Linien bleiben Kreuzungen erlaubt. Die Flächenberechnung verwendet die orientierte Polygonfläche. Pro Beet muss der Mittelpunkt im Innern liegen und keine Kante darf das Innere des Quadrats schneiden. Berührung am Rand ist zulässig. Die Ausrichtung folgt weiterhin den Weltachsen. Beim Füllen werden die beiden Lücken und der gewählte Rasterursprung berücksichtigt. Der Konturtest benötigt im ungünstigsten Fall quadratischen Aufwand in der Zahl der Punkte. Der bestehende Grenzwert von 1.024 Vorlagenpunkten dient dem Schutz der geladenen Daten. Für große Welten sind räumliche Vorfilter gesondert zu messen.

[Shapes.cs](../../native/TalCore/Shapes.cs) übergibt die Kandidaten erneut an die Besitz-, Boden-, Zugangs- und Auftragsprüfung. [Sketch.cs](../../native/Tal/Sketch.cs) führt Wege und Zäune über die bisherigen Befehle mit Kostenprüfung aus. Die Vermessung hat keine Buchungsfunktion. Die drei alten Moduswerte bleiben belegt. [Blueprints.cs](../../native/TalCore/Blueprints.cs) erlaubt zusätzlich Stil 3 für Punkte bei Beeten und Linien. BPTAL02 bleibt lesbar. Ein gespeicherter Punktplan ist für ältere Clients kein gültiger Entwurf. Rückwärtsöffnung mit älteren Programmversionen ist nicht freigegeben.

## Ortsbild, Anwesenheit und Besitz

[Neighbourhood](../../native/TalCore/Neighbourhood.cs) leitet Adresse, Baujahr und Variante aus Seed und Eigentümer ab. Die Ziehung beeinflusst weder Markt noch Wetter oder Vegetation. [VillageArchitecture](../../native/Tal/VillageArchitecture.cs) baut Geometrie auf dem tatsächlichen Grundriss auf. Die Ortsausrichtung bestimmt Tür und Treffpunkte. Gemeindeobjekte belegen eigene Standorte. Die städtischen Lampen und die gekaufte Hofbeleuchtung haben getrennte Zustände.

VillageEdition 0 rekonstruiert das bisherige Wegenetz einschließlich der ursprünglichen Objekt-IDs. Ein fehlendes Feld wird als 0 gelesen. Neue Höfe nutzen Version 1 mit Gemeindebeeten und öffentlichen Lampen. Der Validator bindet beide Varianten an den jeweiligen Generator. BPTAL02 bleibt erhalten. Der Einkaufsbeleg beschreibt die Anzeige des Rückwegs, erzeugt weder Bestand noch Erlös und endet bei der Heimkehr. Hauslicht setzt Anwesenheit und Wachzeit voraus. Gesten benötigen ein Gegenüber am Treffpunkt. Bezahlte Arbeit und aktive Kundenaufträge gehen dem Besuchsplan vor.

## Historische Referenzen

Die Archivtabellen gehören ausschließlich zur Entwicklung. Kein Projektverweis führt zu einem ausgelagerten Client. [Freigabe](../../native/Tools/freigabe.py) verbindet den Versionsvergleich mit der [Archivkontrolle](../../native/Tools/archivschutz.py). Der historische Modelladapter, die getrennten Standorte und die alte Fahrzeugbuchhaltung bleiben außerhalb der laufenden Simulation.

## Bauphasen ohne Vorabbuchung

[Blueprints](../../native/TalCore/Blueprints.cs) hält im optionalen Plans-Feld des Hofs maximal 24 Vorlagen mit je 1 bis 1.024 Punkten. Eine Kopie enthält Typ, Raster- und Beetparameter, Richtung, Breite, Belag oder Modulanzahl. Vierteldrehungen wirken um den ersten Punkt, bei Beeten wechselt auch die Reihenrichtung. Zu große, ungültige oder kartenfremde Daten werden zurückgewiesen. Die gespeicherte Vorlage bleibt beim Versetzen der Arbeitskopie erhalten. Ohne ausdrückliches Vormerken bleibt die Skizze flüchtig.

[Sketch](../../native/Tal/Sketch.cs) ruft die bestehende Vorschau wieder auf. Der Bauweg prüft dieselben Regeln wie beim frisch gezeichneten Objekt. Die Rechte, aktuelle Preise, Wege und Belegung kommen aus der geladenen Welt. Keine Reservierung in der Vorlage, keine Rückerstattung beim Löschen. Bei Beeten entstehen die üblichen manuellen Aufträge. Die Vorlagen enthalten weder eine Baukolonne noch einen automatisch ausgeführten Zeitplan.

## Geldkreislauf und Präzision

[Euro](../../native/Core/Euro.cs) verwendet Decimal in Euro. Die kleinste Geldeinheit ist 0,01 €. Geldbestände sind nicht negativ, Buchungsrichtungen und Salden vorzeichenbehaftet. Eingabe akzeptiert Komma oder Punkt und bis zu zwei Dezimalstellen ohne Gruppierung. Die Ausgabe verwendet deutsches Zahlenformat. Ab halben Cent wird vom Nullpunkt weg gerundet. Historische Ganzzahlen behalten ihre Einheit. Es erfolgt keine pauschale Division oder Multiplikation der Spielstände.

[Trading](../../native/Core/Trading.cs) berechnet die Nachfrage einschließlich zusätzlicher Einheiten je Marktstück und rundet den errechneten Stückpreis. Das Saatgut erhält positionsweise ab fünf Einheiten 5 % und ab zehn 10 % Rabatt. Beispiel aus der Probe mit verändertem Katalogpreis · 5 × 0,99 € × 0,95 ergeben 4,70 €. Die Staffel gilt jeweils für eine Sorte im aktiven 3D-Handel. Verkauf und Katalogkosten, Auftragsvergütung, Helferlohn, Bau, Verbrauch, Preisverläufe und Berichte bleiben in Euro. Kredite, Zinsen, Steuern, Abschreibungen und weitere Dienstleistungen fehlen als vollständige Systeme. Sie müssen für ihre künftigen Buchungen dieselben Centregeln übernehmen.

[Activity](../../native/TalCore/Activity.cs) prüft den Hofpreis gegen verfügbaren Vorrat, Eigentum, Transport, Kundenbudget und bei einer persönlichen Zusage gegen das aktuelle Kundengebot. Die frühere Obergrenze von 200 € entfällt. Ein Preis muss weiterhin eine positive, darstellbare Centzahl sein. Die Regionalabnahme am Hofstand verwendet weiter die gerundeten 10 %. Angebote werden bei Ausführung erneut verglichen. Erst bei Übergabe wechseln Geld und Ware. `UnitPrice` bildet den eigenen Stückpreis ab. `Cents` unterscheidet neue Direktauslieferungen und Anfragen von alten Zusagen mit Ganzzahlregeln. `Agreed` bewahrt die Preisbasis über Mitternacht. Der Projekttest lädt [einen echten Verkauf aus 0.2.0.8](../../native/TalTests/Fixtures/Markt0208.bloomtal). Ältere Clients dürfen neuere Dezimalspielstände nicht überschreiben.

[Households](../../native/TalCore/Households.cs) rechnet am Tagesabschluss pro Einkaufskasse höchstens 5 % des gebuchten Hofausbaus, abgerundet auf Cent, höchstens 12 € an. Die vier Haushalte erhalten zusammen höchstens ein Fünftel der Ausgabe. Der Rest fließt aus der betrachteten Region ab. Externe Beschäftigung füllt an fünf von sieben Tagen je nach Beruf um bis zu 31,75 €, 39,50 €, 27,80 € oder 34,25 € auf. Obergrenze je Einkaufskasse 200 €. Der letzte Zufluss enthält Tag, vorherigen Saldo sowie lokalen und externen Anteil. Laden prüft die Rechnung. Das verfügbare Einkaufsbudget stellt nur einen Teil des Vermögens dar. Der externe Arbeitgeber ist eine explizite Systemgrenze. Geschäftskassen für Anfragen bleiben getrennt.

[Measures](../../native/Core/Measures.cs) trennt Zahl und Darstellung. Höchstens drei Nachkommastellen für kg und kWh, zwei für m, m², h und m/s, eine für l, m³ und °C. Das sind Darstellungs- und Eingabegrenzen. Flaschen, Körbe, Tiere und Ernteposten bleiben Stückzahlen. Derzeit werden insbesondere Volumen, Wasser und Entfernungen im Client genutzt. Die Formatregeln begründen keine Energiesimulation.

## Konkurrenz und Wasser

[Cultivation](../../native/Core/Cultivation.cs) prüft den Nährstoffvorrat gegen Resttage und art- sowie abstandsabhängigen Tagesbedarf. Bei engem Abstand fällt nur die zusätzliche Ertragseinheit weg, wenn zum Erntetermin der Mangel gespeichert ist. Eine rechtzeitige Kompostgabe kann das Defizit ausgleichen. Bei deaktivierter Bodenregel gibt es keinen solchen Abzug. Inspektor, Ernte, Transport und Warenposten nutzen `HarvestUnits`. Die Unkrautwahrscheinlichkeit pro erfolgreichem Wachstum vor Reife beträgt 11,5 % mal Normalzahl der Plätze je Reihe geteilt durch aktuelle Zahl. Es gibt keinen zusätzlichen Zufallszug. Die Pflanzung bleibt eine Kohorte pro Beet.

## Eine Uhr für Arbeit und Ruhe

[Activity](../../native/TalCore/Activity.cs) teilt den Zeitfortschritt am Tagesrand und erhält Restzeit. CloseDate schließt die Buchführung und verarbeitet die Welt je Datum genau einmal. [Midnight](../../native/TalCore/Midnight.cs) hebt verfallene Reservierungen auf und prüft nach dem Wetterwechsel die Voraussetzungen offener Aufträge. Ein gültiger Verkauf behält den zugesagten Preis. Ein laufender Weg und Teilfortschritt bleiben für gültige Arbeit erhalten. Finish dient weiterhin den verkürzten Testabläufen.

[Rest](../../native/TalCore/Rest.cs) speichert den Weg zum Haus, das Zieldatum und die Zielminute im Auftrag. Der 3D-Client beschleunigt erst zu Hause. Der Zustand Body ändert sich pro Spielstunde. Im Wachzustand steigen Hunger, Durst und Müdigkeit um 2,6, 4 und 5 Punkte, im Schlaf um 1,8, 2,5 und −12,5 Punkte. Ein Wert oberhalb von 75 reduziert das Arbeitstempo graduell um bis zu 20 %. Vierundzwanzig Stunden Ruhe erzeugen nur die tatsächlich überschrittenen Kalenderwechsel. Eigene Rohkost, bezahlte Mahlzeit und Brunnenwasser werden am Ziel geprüft und belastet. Die Anzeige unter [Ausruhen](../../native/Tal/RestWindow.cs) berechnet eine unverbindliche Vorschau.

## Dorfhandel

[Requests](../../native/TalCore/Requests.cs) vermittelt zwischen ValleyDirector und dem 3D-Hof. Eine Anfrage benötigt freien Vorrat der richtigen Güte, passende Kundschaft, Budget und Frist. Die Annahme reserviert Ware. Die Person auf dem Markt vermittelt die Übergabe. Das Geschäft bezahlt aus seiner Kasse. Die Gutschrift erscheint erst nach Ankunft beider Personen. Bei Abbruch gelten dieselben Wege wie im Direktverkauf. Die geladene Welt prüft die Angebotsdaten erneut. Ältere BPTAL02-Dateien erhalten neutrale Körperwerte und keine automatische Teilnahme am Dorfhandel. Die Käufer verfügen über begrenzte Budgets. Noch fehlt eine vollständige regionale Refinanzierung.

## Grenzen zwischen Archiv, Kern und Client

Der [Bestandsschutz](../../BESTANDSSCHUTZ.md) führt auf Commit-Ebene über die gesamte Historie. Die [Migrationsmatrix](../../MIGRATION_MATRIX.md) trennt erhaltenden Quelltext von aufrufbarer Spiellogik. Reihenfolge bei fremdem Code ist Archivieren, Lesen, Abhängigkeiten prüfen, Kernprobe, Adapter, 3D-Interaktion, Abnahme. Keine parallele aktive 2D-Oberfläche.

**Pflanzabstand.** In [catalog.json](../../native/Core/catalog.json) stehen pro Art die bisher in der 3D-Geometrie eingebetteten Werte für Spalten und Reihen. Die zehn weiteren Profile liegen in [Kulturen.json](../../native/TalCore/Flora/Kulturen.json). [Planting.For](../../native/Core/Planting.cs) liefert die gemeinsame Ableitung für Vorschau, Darstellung, Arbeit und Tagesabschluss. Für die drei bisherigen Muster bleibt die Reihenanzahl fest. Die Sonderwahl −2 belegt einen Pflanzplatz, eine Saatportion und liefert eine Einheit je Schnitt. Saatzeit und Ressourcenbedarf sinken auf die Hälfte des Grundwerts. Auf der nutzbaren Breite von 177 cm ändern sich die Spalten um −1, 0 oder +1. Der angezeigte Abstand ist ein gerundetes Richtmaß, keine Positionseinmessung jeder Pflanze. Für Wasser und N/P/K gilt der gerundete Normwert mal 0,75, 1 oder 1,25. Die reine Saatdauer skaliert mit demselben Faktor. Die Wegzeit bleibt davon unabhängig. Die enge Wahl benötigt zwei Saatportionen, die anderen je eine. Ertrag ist Grundmenge plus Dichtestufe mit Untergrenze eins. Im engen Bestand sinkt die Güte vor Begrenzung um eine Stufe.

**Verbuchung.** Auftrag und Beet speichern die Dichte. FreeSeed berücksichtigt offene Reservierungen. Die Ausführung prüft den echten Bestand und verbraucht erst am Ziel. Abbruch vor Ausführung gibt die Vormerkung frei. Das Format BPTAL02 bleibt bestehen. Ein fehlender Wert ist Normabstand. Fremde Tätigkeiten mit Dichte sowie unmögliche Werte oder Vormerkungen werden abgelehnt. Nach der letzten Ernte wird das Feld zurückgesetzt. Geprüfte Altdatei unter [Aussaat0206.bloomtal](../../native/TalTests/Fixtures/Aussaat0206.bloomtal).

**Zeitung und Beratung.** Der vorhandene ValleyDirector aktualisiert die Tagesdaten. [Edition](../../native/TalCore/Edition.cs) liest sie in Euro, ohne den Zufallsgenerator zu berühren. FarmAdvice priorisiert den heutigen Fristablauf, Platzmangel, Wasser, Samenreife, Ernte, Standortstress und anschließend freie Beete. Die Ansicht springt zur Objekt-ID. Das Modell entscheidet nicht über Aufträge. Die Auftragsfunktion läuft im 3D-Client über die Chargen- und Wegprüfung. Im Fotomodus filtert Main die Eingabe, lässt die Kamera aktiv und friert den Ablauf ein.

## Eingabe und Vorschau

Der [Bedienstandard](UI_STANDARD.md) gilt für sämtliche Fenster. [Main](../../native/Tal/Main.cs) routet Eingaben an den aktiven Empfänger. Beim Ziehen bleibt das Fenster bis zum Loslassen verantwortlich. Textfelder haben Vorrang vor Bauen und Kamera. Die Anzeige trennt die Transformation des seitlichen Fensters und die Koordinaten der 3D-Kamera. [Layout](../../native/Tal/Layout.cs) projiziert die gezeichneten Flächen und die Trefferbereiche gemeinsam. Die Fensterposition ist im 1600 × 900 großen Entwurfsraum begrenzt.

[Controls](../../native/Tal/Controls.cs) hält echte Godot-Felder nach stabilen Schlüsseln. Regler und Zahlenfeld teilen Grenzen, Schrittweite und Rückruf. Rückschreiben des Istwerts löst kein neues Kommando aus. Ausgeblendete Felder erhalten keine neue Eingabe. [Interaction](../../native/Tal/Interaction.cs) hält einen vorübergehend unterbrochenen Entwurf im Speicher. Beim Wiederöffnen wird der Stand geprüft. [Access](../../native/Tal/Access.cs) ordnet Kürzel, Objektaktionen und Suchtreffer zu. [Operations](../../native/Tal/Operations.cs) verbindet Aufträge, Lager, Ereignisse und Bewässerung mit dem laufenden Hof. Aus dem Suchindex werden je fünf Treffer gezeichnet. Die Trefferliste ist keine zweite Simulationsquelle.

Die Vorschau der Gebäudezugänge ist an Objektgeometrie, Revision, Personenbewegung, Arbeitsstand und Geld gebunden. Die Ausführung ruft die Kernprüfung unabhängig davon erneut auf. Das optionale Feld `Site.Extension` zählt Schuppenerweiterungen, `Pavers` den Materialwechsel bei Wegen. Erweiterungen beeinflussen Grundfläche, Eingang, Preis, mögliche Kollisionen und nutzbare Lagerplätze. Beim Versetzen bleiben ID und Module erhalten. Die auf dem Weg erlaubte Geschwindigkeit beeinflusst die Routensuche.

[Bewässerung](../../native/TalCore/Irrigation.cs) ermittelt mit demselben Verteilungsverfahren Vorschau und Ausführung. Die Vorschau berücksichtigt bei Feindosierung den gespeicherten Zentiliterrest. Ein Feuchtepunkt entspricht 0,1 l. Unzureichende Einzeldosen bleiben im Tank. Handkanne und Vorräte unterstützen 0,01 l. Mischungen bleiben in Zehntellitern. Der optionale Schalter Fine fehlt bei alten Anlagen und ist dann aus. Beim Tagesabschluss gilt der dann aktuelle Bedarf. Die Einstellung `StationProgram` speichert Reichweite, Tagesbudget und Wartungszähler. Die Automatik setzt eine gekaufte Station voraus. Der bestehende Grenzwert, Regen, Tank, Reichweite und der Filter begrenzen den Durchsatz. Vorzeitiger und doppelter Filterwechsel sind gesperrt.

`user://Oberflaeche.cfg` hält zwei persönliche UI-Profile getrennt vom Spielstand. Beim Test liegt die Datei isoliert im Testverzeichnis. Beim Laden wird die flüchtige Skizze verworfen. Die ausdrücklich vorgemerkten Phasen befinden sich im Hofspielstand. Der Nachrichtenverlauf mit bis zu 80 Einträgen gilt für die Sitzung am jeweiligen Hof. Die schon vorhandene Hofchronik bleibt separat im Spielstand.

## Wetter, Freiland und Schutz unter Glas

Der Nachtabschluss verarbeitet zuerst die Bedarfe des gerade endenden Tages. Über die Wassermenge entscheidet der echte Bodenwert des jeweiligen Beets. Anschließend verarbeitet der [Wachstumskern](../../native/Core/Cultivation.cs) Verbrauch und Wachstum und übernimmt die Vorhersage. Erst danach füllt der [neue Morgen](../../native/TalCore/Irrigation.cs) den Brunnen und bei Regen den gekauften Tank um höchstens 24 l bis zu seiner Obergrenze von 60 l. Offene Erde erhält 100 Punkte und Wurzeln erhalten 4 l. Direkter Niederschlag ist kein entnommenes Brunnen- oder Tankwasser.

Die freie Fläche teilt sich einen regionalen Bodenwert `OpenGround`. Auf einem trockenen Morgen verliert diese Reserve 25 Punkte bis zur Untergrenze null. Ein neues Freilandbeet übernimmt sie zunächst. Danach führen die Beete ihre eigenen Bodenwerte. Ein unbepflanztes Beet verliert je Tagesabschluss 25 Punkte. Beim Wachstum gilt der Bedarf aus dem Katalog. Die Feuchtigkeit unter Glas bleibt von diesem Regeneintrag ausgenommen. Auf einem trockenen Tag erhält ein bereits zu trockenes, bepflanztes Beet aktuell keinen weiteren Verdunstungsabzug. Das ist noch kein durchgängiges hydrologisches Modell.

Der 3D-Hof aktiviert `RainStoredInSoil`. Der bestehende 2D-Kern behält sein Wetterverhalten. Beim Laden sättigt ein Regentag das Freiland idempotent. Nur der richtige Tageswechsel füllt die Tonne. Der optionale Wert für freie Erde wird bei 0 weggelassen und auf 0 bis 100 geprüft. Er enthält weder eine zusätzliche Uhr noch eine neue Welt. Dauer, Regenintensität, unterschiedliche Bodenschichten, lokale Staunässe, Abfluss am Hang und Schäden durch Sauerstoffmangel sind offen.

## Vom Bauplatz bis zur Zahlung

[Valley](../../native/TalCore/Valley.cs) verantwortet die gemeinsame Welt. Die [Geometrie und Grundregeln aus Weitental 1](../Weitental/ARCHITECTURE.md) für Gelände, Wege, acht Kulturarten, Zonen und Apfelbäume gelten weiter. Ein Grundstück misst 24 × 24 m. Die Karte hat neun Parzellen, davon eine für die Gemeinde. Erweiterungen sind endlich. Geländemodellierung, frei gedrehte Grundrisse und Fernsimulation bleiben offen.

Beim Grundstückskauf wechselt der Eigentümer der Fläche samt dortigem Gehölz. Der bestehende Hof behält seine IDs, Kasse und Waren. Feldgruppen können Grenzen früherer Käufe überspannen. Ein Kauf setzt eine gemeinsame Kante voraus. In der 3D-Ansicht verbergen sich gemeinsame Innenkanten der eigenen Flächen. Die Flächenanzeige berechnet sich aus der Eigentümerzuordnung, eine einzige Markierung benennt den gesamten Hof. Es gibt keinen Sektorwechsel.

Jeder neue Stall und jede Küche erhält bei erfolgreichem Bau die ID des zugehörigen Standorts. Größe, Tür, Belegung und Eigentümer werden im selben System wie bei den übrigen Gebäuden geprüft. Versetzen bewahrt die ID. Ein belegter Stall oder eine Küche mit Chargen lässt sich nicht abreißen. Stallkauf und Tierkauf sind getrennt. Es gibt keinen geschenkten Tierbestand. Alle Ställe und Küchen teilen sich Kasse, Personen, Brunnen und Lager.

[Bloom.Core](../../native/Core) liefert weiterhin Einkauf, Vorräte, Preise, Tagesabrechnung, Rezepte und Verarbeitung. [Tal.Core](../../native/TalCore) legt in derselben Farm die Zuordnung zu Gebäuden, Chargen und Wegen fest. Im Tal wird der historische Hennenablauf beim Tageswechsel übersprungen. Nur die aktive Charge je Küche wird verarbeitet. Ein Kauf, eine Abholung oder ein Auftrag kann eine zweite Prüfung am Ziel erfordern. Der Verkauf bucht erst bei Übergabe. Die Verkaufsreservierung der Aushilfe und ein Küchenauftrag dürfen nicht über dieselbe Menge verfügen.

## Höhen und Erdarbeiten

[Terrain.cs](../../native/TalCore/Terrain.cs) speichert die 72 × 72 m große bearbeitbare Region als 73 × 73 gemeinsame Höhenpunkte in Dezimetern. Das Startprofil ist eben. Höhen bleiben zwischen −2,4 und +2,4 m. Zwischen benachbarten Punkten einer Achse liegen höchstens 30 cm pro Meter. Diese vorläufigen Grenzen sichern zusammenhängende begehbare Flächen. Das Gitter ist noch keine nachladbare Welt.

1. [EarthPanel](../../native/Tal/EarthPanel.cs) hält einen flüchtigen Entwurf. Die Anzeige nennt Aushub, Auftrag, Kosten und betroffene Fläche. Jede Stufe beträgt 20, 40 oder 80 cm. Einebnen rundet die Höhe der ersten Zellmitte auf einen Dezimeter. Glätten gewichtet den Mittelpunkt doppelt und seine vier direkten Nachbarn einfach.
2. Die Funktion Survey ändert eine Kopie. Toleranzen am Rand werden über angrenzende Höhenpunkte ausgeglichen. Berührt eine Änderung fremdes Eigentum, ein belegtes Quadrat oder einen Zugang, scheitert die gesamte Planung. Nur Kieswege dürfen direkt auf einer Neigung entstehen. Flächenprüfung, Einzelbau und Zaunlinie nutzen dieselbe Fundamentregel.
3. Der äußere Rand bleibt auf null. Die sechs an einem inneren Punkt anliegenden Dreiecke ergeben zusammen genau einen Quadratmeter Integrationsgewicht. Ein Dezimeter Höhenänderung an einem Punkt entspricht somit 100 l. Abtrag und Auftrag werden pro Punkt gegeneinander aufgerechnet. Fehlmengen kosten 2 € je angefangene 500 l. Überschuss bleibt im Vorrat. Eingekaufte Menge abzüglich Nettohöhe ergibt den aktuellen Bestand. Transport und Lieferkosten sind im Spielpreis pauschal enthalten.
4. Eine Figur läuft zum Anfangspunkt. Die reine Dauer in Spielminuten beträgt zweimal die Summe aus einer Grundsekunde und der aufgerundeten bewegten Menge in halben Kubikmetern. Der Anmarsch kommt hinzu. Vor dem Abschluss prüft der Kern Form, Zeit und Kasse erneut. Nur ein erfolgreicher Abschluss ändert Geld, Boden und Wegkarte. Rückbau durch erneuten Abtrag gibt Erde zurück. Eine finanzielle Erstattung gibt es dafür nicht.
5. [WayMap](../../native/TalCore/WayMap.cs) berechnet die Strecke über zwei halbe Kanten einschließlich Höhenunterschied. Beim Aufstieg werden je Höhenmeter 1,8 zusätzliche Wegmeter für die Zeitbewertung angesetzt. Laufstatistik und Fahrtenplanung verwenden dieselbe räumliche Strecke. Die Schätzung unterschlägt keine Hangkuppe mit zwei gleich hohen Endpunkten. Die Zeittakte können die angezeigte Dauer geringfügig runden.

[WorldView](../../native/Tal/WorldView.cs) prüft den ersten Schnitt mit denselben Geländedreiecken, die [Landscape](../../native/Tal/Landscape.cs) zeichnet. Die gemeinsame Diagonale verläuft von der kleinen zur großen X/Z-Ecke. Bei einer Änderung wird das Innengitter neu erstellt, die Umgebung bleibt erhalten. Instanzierte Pflanzen, Spielfiguren, Bauvorschau, Auswahlflächen, Kamera und Wegränder beziehen ihre Höhe aus derselben Quelle.

## Entwurf, Prüfung und Ausführung

### Gebäude und Türwege ab 0.2.0.12

- Ein ganzzahliger Vierteldrehwert und der Restwinkel Skew von 0 bis 89° bilden die Lage. Bei Nullrest ist Site.At weiterhin die bisherige Eckzelle. Andernfalls markiert sie die belegte Drehzelle. Site.Centred und Anchor kapseln den Wechsel. Der Mittelpunkt kann sich beim Wechsel zur Achsenlage um einen halben Meter je Achse verschieben. Die Breite und Tiefe gelten im lokalen System.
- Footprint prüft positive Überlappung auf vier Trennachsen. Nur an der Kante berührte Meterzellen bleiben frei. Die übrigen werden für Besitz, Höhe, Laufwege, Bauraum und Vegetationsmaske verwendet. Unterschiedliche Objekte dürfen keine belegte Zelle teilen. Eine enge Lücke kann deshalb gesperrt bleiben. Bei Schräglage wird entlang der Frontnormalen der erste freie Meter außerhalb der eigenen Hülle als Zugang ermittelt. Ein fremdes Hindernis sperrt die Planung, die Tür wandert dabei nicht auf eine andere Gebäudeseite.
- Valley.Survey nutzt für die Vorschau ein vorläufiges Wegenetz. BuildSite validiert beim Auftrag erneut und verrechnet genau die neu gekauften Module. Ein kleineres Lager ist nur durch kontrollierten Rückbau möglich. Die neue Hülle ist ein gemeinsames zwischengespeichertes Mesh je Größe. Die Auswahl transformiert den Strahl ins Modellkoordinatensystem.
- ApproachPlan verwendet WayMap mit zusätzlichen Sperrflächen für Beete und nicht eigene Parzellen. Der Vorschlag bewertet die aktuelle Laufzeit, nicht einen zukünftigen Ausbaupreis. Gerade Folgen werden zu bearbeitbaren Kontrollpunkten zusammengefasst. Der reguläre Linienbau prüft und berechnet die neue Fläche beim Bestätigen. Der Laufweg aus der Bauvorschau kann davon abweichen. Er darf z. B. ein Beet queren.
- Site und Blueprint schreiben Skew und ExtraRows nur bei Werten ungleich null. Beim Laden alter BPTAL02-Stände entsprechen fehlende Felder der bisherigen Vierteldrehung ohne Zusatzwinkel und einer Modulreihe. Für neue Formen ist mindestens 0.2.0.12 nötig. Die frühere Spielversion ist kein Leseziel für diese Stände.

[Sketch](../../native/Tal/Sketch.cs) sammelt die Mauspositionen. [Shapes](../../native/TalCore/Shapes.cs) rechnet sie in Weltzellen um. Die [Vorschau](../../native/Tal/SketchPanel.cs) zeigt neue und bereits vorhandene Streckenabschnitte, Preis oder Ablehnungsgrund sowie geeignete und ausgelassene Beetplätze. Beim Auslösen prüft der Kern den Entwurf erneut. Esc oder Rechtsklick verwirft den laufenden Entwurf. Die Vorschau verändert weder Besitz noch Kasse.

**Beete.** Rechteck, Pinsel und automatisch geschlossener Umriss erzeugen 2 × 2 m große Beete. Im Modus „Metergenau“ bestimmt der erste Klick den Versatz des Rasters. Reihen- und Beetlücken von je 0 bis 4 m verändern den Abstand der Beetursprünge. Die Achsen können getauscht werden. Beim Umriss werden auch Einbuchtungen berücksichtigt. Die Planung prüft den vollständigen Platzbedarf auf eigenem Land, vorhandene Gebäude, Zugänge, vorgemerkte Arbeiten, Erreichbarkeit vom Haus und freie Einträge in der Arbeitsliste. Ungeeignete Stellen entfallen einzeln. Geeignete Stellen ergeben je einen Auftrag zur Bodenbearbeitung, reihenweise mit wechselnder Laufrichtung. Die Planung berücksichtigt das Limit von 128 regulären Aufträgen. Der Entwurf allein erzeugt keine fertigen Beete.

**Wege und Zäune.** Die Gerade, die quadratische Bézierkurve und die Freihandlinie werden auf das Meterraster übertragen. Der Wegpinsel belegt je Abtastpunkt ein Quadrat mit 1 bis 5 m Seitenlänge. Die Kosten folgen der Zahl neuer Zellen, auch bei diagonalen Bahnen. Handelt es sich um dasselbe Baumaterial, bleiben bestehende eigene Abschnitte an Kreuzungen erhalten. Der Holzzaun belegt je Segment eine Zelle.

[LinearBuild](../../native/TalCore/LinearBuild.cs) prüft die gesamte Strecke auf Eigentum, Anschluss innerhalb des Entwurfs, Überschneidungen, bezahlbare Kosten und Erreichbarkeit. Laufende Arbeitsaufträge sperren den Bau. Für einen Zaun enthält die vorläufige Wegkarte alle neuen Segmente zugleich. Alle Eingänge, Personen und Arbeitsziele müssen vom Haus aus erreichbar sein. Auch der nächste begonnene Schritt muss gültig bleiben. Ein Fehler verwirft die ganze Strecke. Bei Erfolg werden nur neue Zellen mit fortlaufenden IDs angelegt, Ausgaben unter Hofausbau gebucht und Routen neu berechnet.

**Rücknahme.** Strg + Z im Streckenwerkzeug verwirft zunächst einen offenen Entwurf. Ohne offenen Entwurf kann die letzte geeignete Strecke einmal zurückgenommen werden. Tageswechsel, Laden, Änderungen an der Wegkarte, der ID-Folge oder den geprüften Buchungswerten schließen die Erstattung aus. Die Rücknahme entfernt nur die hinzugefügten Abschnitte und korrigiert die Bauausgabe. Vergebene IDs werden nicht erneut vergeben. Die Quittung lebt nur in der aktuellen Sitzung.

## Ernte, Transport und Verkauf

[Hauling](../../native/TalCore/Hauling.cs) unterscheidet den Gesamtbestand von der am Haus verfügbaren Menge. Neu geerntete Ware, gepflückte Äpfel, Eier und abgeholte Gläser erhalten Chargen. Die Liste `Payload` verweist auf die mitgeführten Chargen-IDs. Damit zählen die Waren bereits zum Platzbedarf. `AvailableStock` zieht mitgeführte Mengen für Handel und Küche ab. Die Einlagerung am Haus löst diese Sperre, ohne die Ware ein zweites Mal zu erzeugen.

Weitere reife Beete können auf demselben Weg bearbeitet werden, solange die nächste Ernte in Transportmittel und Lager passt. Für ein größeres Gelege sind mehrere Wege möglich. Beim Stoppen der Arbeitsreihe bleibt die Rückkehr mit bereits geernteter Ware erhalten. Die eigene Figur transportiert 6 Stück, nach Korbkauf 14 und mit Schubkarre 24. Für Mira gilt nur die jeweilige Korbgröße.

[Activity](../../native/TalCore/Activity.cs) plant jeden neuen Verkauf in zwei Schritten. Die Verkaufsperson holt am Haus ab und bringt die Ware zum gewählten Stand. Mira startet ihre Schicht am Gasthaus. Der Käufer läuft parallel zum Treffpunkt. Die geschätzte Zeit bis zur Bezahlung umfasst den längeren der beiden Abläufe und die Übergabe. Die angezeigten Meter gehören zur Verkaufsroute einschließlich Abholung. [WayMap](../../native/TalCore/WayMap.cs) bewertet Wegzeiten mit 1,50 m/s auf Boden und 2,45 m/s auf Kies. Ein diagonaler Schritt braucht zwei freie Nachbarzellen an der Ecke. Eine Simulationssekunde entspricht zwei Spielminuten.

Sobald der Verkauf angenommen ist, enthält `Agent.Dispatch` pro verkauftem Stück die Chargen-ID, höchstens 24 Einträge. Von den freien passenden Chargen werden die mit kürzester verbleibender Haltbarkeit zuerst gebunden. Bei Gleichstand entscheidet die kleinere ID. Später eingetroffene Ware bleibt unberührt. Für die Küche und einen parallelen Transport sind nur die freien Anteile verwendbar. Die Prüfung umfasst die Summe aller Reservierungen pro Charge. Am Treffpunkt prüft der Kern Personen, Ort, Menge, Transportgrenze und Geldbörse erneut. Erst dort werden die reservierten Stücke und der Kaufpreis gebucht.

Ein Abbruch vor dem Abholen gibt die Ware frei. Nach dem Abholen führt der Auftrag `return` zum Haus. Währenddessen bleibt die Ware gesperrt. Der Käufer geht ohne Buchung. Die Rückkehr kann durch erneutes Stoppen nicht ausgelassen werden. Ein abgebrochener Verkaufsauftrag zählt nicht zum Limit von vier erfolgreichen Marktwegen einer Schicht. Die tatsächlich zurückgelegte Strecke und Zeit bleiben verbraucht.

## Hühner

[Bestand und Pflege](../../native/TalCore/Flock.cs) · [Stallfenster](../../native/Tal/FlockWindow.cs) · [Tierdarstellung](../../native/Tal/BirdView.cs)

- Der 6 × 5 m große Stall kostet 96 €. Sechs Plätze umfassen auch das aktive Brutei. Das Nest fasst zwölf Eier. Eine Henne kostet 26 €, ein Hahn 20 €. Erwachsene Tiere können nach Bestätigung ohne Verkaufserlös abgegeben werden. Für die brütende Henne ist diese Aktion gesperrt.
- Der Nachtbedarf je Stall ist die aufgerundete halbe Anzahl an Tieren in Weizenportionen und Litern. Ein Küken zählt mit. Die Figur arbeitet am Stall und holt fehlendes Wasser bei Bedarf am Brunnen. Der Kauf von Weizen ist ein direkter Einkauf. Die Lieferlogistik ist abstrahiert.
- Wohlbefinden wird pro Stall erfasst. Eine unversorgte Nacht mindert den Wert um zwölf Punkte. Das Alter steigt weiter, Brut und Aufwachsen pausieren. Mindestens 30 Punkte sowie ausreichende Versorgung und Platz erlauben die Eiablage. Ab 50 entsteht Güte A, ab 85 Premium. Jede Henne pausiert nach drei Eiern eine Nacht. Eine brütende Henne legt nicht.
- Ein befruchtetes Ei wird beim Brutbeginn verbraucht. Drei versorgte Nächte bis zum Schlupf und sieben weitere bis zum erwachsenen Tier sind verkürzte Spielzeiten. Die Abstammungs-IDs und der Seed machen das Ergebnis nach dem Laden reproduzierbar. Es gibt noch keine komplexe Genetik. Das bloße Sammeln verändert Alter und Güte eines Eis nicht. Es bleibt einschließlich Legetag acht Tage verfügbar.
- Der Tal-Katalog setzt beim Prozessstart den Basispreis eines Eis auf 7 €. Der Verkaufspreis berücksichtigt weiterhin Güte und Marktlage. Der Test über 120 Nächte kontrolliert die Buchungen. Die Profitabilität bei dauerhaft vielen Herden und die vereinfachten externen Einkommen der Käufer sind weiter zu prüfen.

## Küche und Verderb

[Herstellung](../../native/TalCore/Workshop.cs) · [Einkochfenster](../../native/Tal/KitchenWindow.cs) · [Tagesablauf und Waren](../../native/TalCore/Activity.cs)

Jede Küche kostet 124 € und belegt 5 × 4 m. Drei Chargenplätze teilen sich einen Herd. Nur ein laufender Ansatz pro Gebäude erhält pro Nacht einen Verarbeitungsschritt. Fertige Gläser beanspruchen Platz bis zur Abholung oder zum Verderb. Zwei Küchen können parallel arbeiten.

| Glas | Rohware gleicher Güte | Wasser | Sonstige Kosten | Nächte | Haltbarkeit ab Fertigstellung |
| --- | --- | ---: | ---: | ---: | ---: |
| Tomatensoße | 3 Tomaten | 2 l | 4 € | 1 | 28 Tage |
| Erdbeerkonfitüre | 2 Erdbeeren | 2 l | 5 € | 2 | 42 Tage |
| Karpfenfond | 1 Karpfen | 2 l | 1,85 € | 1 | 10 Tage |
| Schleie in Aspik | 1 Schleie | 2 l | 1,85 € | 1 | 10 Tage |

Die Figur erhält einen Arbeitsauftrag. Beim Ansetzen werden die ältesten passenden freien Chargen, Wasser und Geld abgebucht. Ein Abbruch davor verbraucht keine Rezeptzutaten. Das separat geholte Wasser bleibt in der Kanne. Die Anzeige vergleicht den heutigen Dorfpreis des Produkts mit dem Erlös für unverarbeitete Ware abzüglich Kosten. Spätere Preise können abweichen. Die Bestandspflege unterscheidet wartende, laufende, abholbare und eingelagerte Produkte. Eine volle Ablage verjüngt keine Ware. Bezahlte Arbeit, Kühltechnik und separat gehandelte Gläser sind Ausbauschritte.

## Grafik und Ton

[Lanes](../../native/Tal/Lanes.cs) erzeugt die Anschlüsse von Kieswegen, Pflaster und Holzriegeln aus ihren acht Nachbarzellen. Auf ebenem Grund teilen gleiche Nachbarschaften ihre Geometrie. Am Hang folgt eine angepasste Kopie des Kieswegs der Höhe der Oberfläche. [Landscape](../../native/Tal/Landscape.cs) verwendet eine Belegungsmaske für Wege, Bauten und Anbauflächen. Gras und Wiesenblumen werden in Gruppen dargestellt und im Wind bewegt. Sie sind atmosphärischer Bewuchs ohne Ertrag. [Architecture](../../native/Tal/Architecture.cs) modelliert unter anderem vertiefte Sprossenfenster, Vorhänge und Brunnenmauerwerk. Die Fenstertönung folgt dem Tageslicht und beleuchtet keine Arbeitsfläche im Freien.

[CameraRig](../../native/Tal/CameraRig.cs) dämpft Fokus und Zoom. Außerhalb der Verfolgung nutzt der Zoom einen erreichbaren Bodenpunkt unter dem Mauszeiger. Der Zielabstand liegt zwischen 4 und 110 m. Die Kamera hebt sich über Gelände und feste Modelle. Bei Verfolgung werden verdeckende Modelle über eigene Materialkopien transparent. Die Sichtprüfung ist unabhängig von der Wegfindung und ändert weder Gebäude noch deren Kollision.

Die [Minikarte](../../native/Tal/Hud.cs) zeichnet die aktuelle Etappe und das Ziel für Einlagerung, Abholung, Verkauf und Rücktransport. Ein Klick auf den Auftrag verfolgt die ausführende Person, auch wenn Mira den Marktweg übernimmt. Die Auftragsanzeige unterscheidet Abholung, Korb und Schubkarre mit Menge und Kapazität. [Barrow](../../native/Tal/Barrow.cs) koppelt die Raddrehung an die zurückgelegte Strecke. Im Ruhezustand wird die gekaufte Karre am Haus dargestellt. Abstellplatz und Leerfahrt sind abstrahiert. Die Figur bleibt der Wegteilnehmer.

Die [Hofübersicht](../../native/Tal/FarmWindow.cs) zeigt verfügbare Gebäude, Handlungsbedarf und abholbare Produkte. Die [Welt](../../native/Tal/WorldView.cs) bezieht Auslauf, Nest, Tränke, Tiere und Gebäudestände aus dem aktuellen Modell. Laufbewegung, Picken und Flügelschlag sind lokale Animationen. Das Geschlecht und das Entwicklungsstadium stammen aus dem Spielstand. Die einzelnen Schritte im Auslauf werden nicht gespeichert. [Person](../../native/Tal/Person.cs) zeigt Handgriffe und Transport, [FarmAudio](../../native/Tal/FarmAudio.cs) berücksichtigt den Tierbestand und die Entfernung. Die eigenen prozeduralen Modelle bleiben eine Zwischenstufe auf dem Weg zum angestrebten Realismus.

## Musik und Geräuschkulisse

**In Entwicklung** auf main. Alle Klänge entstehen aus Rechenvorschriften im Kern. Das Paket enthält keine Tonaufnahmen. [Synth](../../native/TalCore/Klang/Synth.cs) liefert Instrumente, Hall und Aussteuerung. [Songbook](../../native/TalCore/Klang/Songbook.cs) hält acht Stücke als Notenlisten, prüft Tonart, Taktlängen und Akkordtöne und berechnet ein Stück als Stereosignal. [Foley](../../native/TalCore/Klang/Foley.cs) berechnet 33 Geräusche: Schleifen, Tierrufe und Einzelklänge. Gleiche Eingaben ergeben dieselben Abtastwerte.

[Soundscape](../../native/TalCore/Soundscape.cs) ist das Hörmodell. Es liest Kalender, Sonnenstand, Wetter, den Wind am Hörort, Schneedecke, Bauten, Beete, Tiere und Personen. Für einen Hörort beschreibt es, was wie laut und aus welcher Richtung zu hören ist. Es schreibt nichts in den Spielstand, bucht nichts und verbraucht keinen Zufall der Simulation.

Im Client spielt [FarmAudio](../../native/Tal/FarmAudio.cs) Wind, Regen, Schritte und Werkzeuge. [FarmAmbience](../../native/Tal/FarmAmbience.cs) fragt das Hörmodell viermal je Sekunde am Blickpunkt der Kamera ab und setzt es in verortete Schleifen, Tierrufe, Donner und Hinweistöne um. Verortete Quellen bekommen von der Engine nur ihre Richtung. Abstandsdämpfung und Entfernungsfilter sind abgeschaltet, weil Godot sonst jede leise Quelle wie eine entfernte behandelt und ihre hohen Töne absenkt. Wie laut ein Ort ist, bestimmt allein das Hörmodell. [FarmMusic](../../native/Tal/FarmMusic.cs) lässt das Stück zur Jahreszeit im Hintergrund berechnen, spielt es einmal und hält danach Stille. Vier Mischgruppen für Musik, Umgebung, Arbeit und Hinweise hängen am Hauptkanal. Das Fenster [Ton und Musik](../../native/Tal/SoundWindow.cs) speichert die Regler mit den Einstellungen des PCs und nie im Spielstand. Das Werkzeug [Klangprobe](../../native/Tools/Klangprobe/Program.cs) schreibt alle Stücke und Klänge zum Anhören als WAV-Dateien in einen Ordner außerhalb des Repositorys.

## Datensicherheit

Die optionalen Felder Terrain und Earth halten Höhen und eine verbindlich beauftragte Änderung. Eine reine Vorschau wird beim Laden verworfen. Höhenzahl, Grenzen, Neigung, Materialbilanz, Bestandsobjekte, Dauer und Zuordnung zum Spieler werden geprüft. Eine frühere ausführbare Version kann die neuen Felder ablehnen.

Das Format BPTAL02 bleibt in 0.2.0.16 bestehen. Fehlen die optionalen Felder `Barrow` und `Payload`, gelten die Schubkarre als nicht erworben und der Korb als leer. Beim Laden werden Ladungs-IDs, Mengen, die Folge der Einlagerungsaufträge und die Zuordnung einer Abholung zum nachfolgenden Verkauf geprüft. Bei älteren laufenden Verkäufen ohne Dispatch rekonstruiert der Leser einmalig die reservierten Anteile aus den freien Chargen. Spiele vor 0.2.0.4 kennen diese neuen Zustände nicht. Entwürfe der Maussteuerung und Rücknahmequittungen sind kein Teil des Spielstands.

[ValleyStore](../../native/TalCore/ValleyStore.cs) prüft beim Schreiben und Lesen des Formats BPTAL02 unter anderem Standortzuordnung, eindeutige IDs, Vorräte, Chargen, Eier, Brut, aktive Aufträge und Zeitangaben. BPTAL01 wird mit eigenen Leseregeln übernommen. Der erste reguläre Start legt im neuen Profil eine Importmarkierung an. Bei leerem Ziel werden bis zu drei gültige Spielstände kopiert. Ein defekter Hauptstand kann durch eine geprüfte Sicherung ersetzt werden. Die Quelle bleibt unverändert. Die Markierung verhindert, dass gelöschte Kopien bei jedem Start wiederkehren. Nach einem abgebrochenen Erstimport gibt es bisher keinen automatischen zweiten Versuch.

Der neue Windows-Pfad ist `%APPDATA%\BloomAndProsper_Weitental_2\Welten`. Beim Platzwechsel wird zuerst der aktive Hof gesichert. F9 und „Laden“ auf dem aktiven Platz öffnen eine Rückfrage. Währenddessen pausieren Simulation, automatische Sicherung und Speichertaste. Abbrechen behält die Änderungen. Löschen erfordert separat eine Bestätigung und entfernt auch die zugehörige Sicherung. Ältere Alpha-Formate sind ungeprüft.

## Sortimente und Kompatibilität

Der frühere statische Initialisierer in Orchard erweiterte den gemeinsam geladenen Katalog um Äpfel und setzte den Eierpreis für alle Spieltypen. Nach einer 3D-Initialisierung konnte der Desktop-Export im selben Prozess den Markteintrag für apple nicht finden. Die 3D-Laufzeit erstellt jetzt einmal eine tiefe Kopie und wendet ihre Anpassungen dort an. Das ursprüngliche Preisobjekt bleibt unberührt. Game erhält den dazugehörigen Katalog über den Konstruktor. Director, Verkauf, Spielstandprüfung und 3D-Oberfläche lesen die zugehörigen Daten. Gemeinsame botanische Basiswerte bleiben für beide Spieltypen gleich. Eigene 3D-Arten mit abweichenden Wuchsregeln benötigen beim späteren Ausbau zusätzlich eine explizite Artauflösung in Tile und Planting. Die [Bestandsprobe](../../native/TalTests/ContinuityTests.cs) initialisiert beide Laufzeiten im selben Prozess und liest beide Spielstände zurück.
