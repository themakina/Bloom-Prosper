# Bloom Content · 0.2.0.19

> 0.2.0.22 · [32 Stammdatenkataloge](docs/BloomContent/README.md) mit 522 Karten, davon 139 mit Spielbezug. [158 Verkaufsartikel](native/TalCore/Provision.cs) entstehen aus diesen Daten, der Saatbibliothek und [96 ausgewählten Pflanzen](native/TalCore/Gartencenter.json). Kübel verwenden den botanischen Namen, Verkaufsgröße und Wuchsform als Gestaltung. Preise, Topfgrößen und Farben sind Spielparameter. Produktive Kulturen sind getrennt ausgewiesen.

## Frühere Zählung

> 3D · 0.2.0.19 · Die 32 Kataloge bleiben unverändert. Auf 515 Karten entfallen 122 mit Spielbezug, davon getrennt 15 mit Prüfmarke und keine pauschale Freigabe. Die [Grafikaufträge](docs/Hofgarten/Qualitaet.psv) verlangen je nach Einsatz Modell-, Material-, Wachstums-, Saison-, LOD-, Kollisions-, Ton- und Vorschaubezüge mit Lizenz und Maßstab. Die vollständige Verknüpfung ist offen.

[Verbindliches Master-Konzept](docs/Weitental2/MASTER_CONCEPT.md) · [32 Masterkataloge](docs/BloomContent/README.md) · [Quellennachweise](docs/BloomContent/Quellen.md) · [Editor](BLOOM_STUDIO.md) · [Spielproben](docs/Weitental2/TESTING.md)

## Lager, Kreislauf und Zustellung

Die Instanzen entstehen nur aus einer passenden Aktion. [Kühlmodul](docs/BloomContent/modul.md) und [Solardach](docs/BloomContent/netz.md) liefern die Regeln für Platz, Kosten und Leistung. [Kompost](docs/BloomContent/mittel.md) verwendet echte Reste und Wasser. Die [Dorfrunde](docs/BloomContent/dienst.md) bezieht ihre Möglichkeiten aus Zugängen, Ware und Bedarf. Die vier Karten begründen keine neuen Arten. [Beispiel einer Lieferung](docs/Weitental2/FRISCHE.md)

## Vom Jungbaum zum Erlös

Im **Handel → Hofatlas → Obstsorten** zuerst Erntefenster, Partner und Lagerfrist vergleichen. Ein Plan darf auch dann bestehen bleiben, wenn die Kasse leer ist. Die Figur geht zum gewählten Standort. Das Geld wird erst beim Einpflanzen abgebucht. Alternativ bleibt der bekannte Apfelbaum für 24,00 € verfügbar. Alte Entwürfe ohne Sortenschlüssel und vorhandene Bäume behalten diese Regel.

| Sorte | Einkauf | Erste mögliche Ernte nach Wachstumstagen | Saison | Abstand zwischen Ernten | Allein + Bonus | Haltbar ab Pflücktag | Geeignet für |
|---|---:|---:|---|---:|---:|---:|---|
| Discovery | 19,95 € | 7 | Sommer | 5 | 3 + 2 | 3 Tage | Apfelmus |
| James Grieve | 25,50 € | 9 | Sommer und Herbst | 7 | 2 + 2 | 7 Tage | Apfelsaft |
| Cox’s Orange Pippin | 28,75 € | 11 | Herbst | 7 | 3 + 2 | 16 Tage | Apfelgelee |
| Bramley’s Seedling | 30,50 € | 12 | Herbst | 8 | 3 + 3 | 19 Tage | Apfelkraut |

**Spielregel.** Ein Wachstumstag braucht Feuchte und eine frostfreie Spieljahreszeit. Die nächste Ernte ist frühestens nach dem Mindestabstand und im passenden Fenster möglich. Pflanzabstand mindestens 4 m. Ein Baum ab sechs Wachstumstagen innerhalb von 8 m kann den Ertrag verbessern. Namentliche Sorten brauchen dafür eine andere Sorte mit passender Blühgruppe, maximal eine Gruppe Abstand. Bramley gibt den Bonus nur als Empfänger. Der alte unspezifische Baum steht für eine gemischte Pflanzung. Die tatsächliche Flugbewegung von Insekten wird noch nicht ausgewertet.

Rohware zuerst nach Ablaufdatum und dann nach Los-ID entnehmen. Drei Tage ab Tag 15 bedeuten Verkauf bis einschließlich Tag 17. Ein passendes sortenreines Los hebt die Güte bei der Verarbeitung um höchstens eine Stufe an. Eine Mischung bleibt verwendbar. Die Herkunft der Einzelsorte bleibt an einem reinen Ansatz bis zur Abholung und am Fertiglos erhalten. Für gemischte Ansätze fehlt noch eine vollständige Liste aller Ursprungschargen.

| Erzeugnis | Äpfel | Gebinde | Ansatz | Nächte | Haltbarkeit ab Fertigstellung | Grundpreis | Anfrageprofil |
|---|---:|---|---:|---:|---:|---:|---|
| Apfelmus | 2 | 435 ml | 2,25 € | 1 | 26 Tage | 18,75 € | inn |
| Apfelsaft | 4 | 700 ml | 3,55 € | 1 | 16 Tage | 33,50 € | market |
| Apfelgelee | 3 | 212 ml | 3,20 € | 2 | 40 Tage | 26,95 € | cafe |
| Apfelkraut | 5 | 212 ml | 5,75 € | 3 | 54 Tage | 44,50 € | mill |

Hinzu kommen je Ansatz 2 l Wasser und das Gebinde. Die angegebenen Stücke sind spielinterne Ernteportionen. Die Rezeptdaten sind weder reale Mengenempfehlungen noch Aussagen zur Lebensmittelsicherheit. Ein Küchenplatz bindet den Ansatz bis zur Abholung oder bis zum Verderb. Pro Herd kocht ein Ansatz zur Zeit. Drei Plätze sind verfügbar. Die acht vorhandenen Rezepte behalten ihren bisherigen gebündelten Verpackungsaufwand.

**Preisentscheidung.** Der Herd stellt dem heutigen Verkauf der freien Äpfel den Erlös des Produkts abzüglich Ansatz und regulärem Einzelpreis der Hülle gegenüber. Im Lager bezahlte Rabatte sind bereits in der Kasse enthalten. Beim Einkauf von mindestens sechs identischen Gebinden reduziert sich der Gesamtpreis um 10 %, dann wird kaufmännisch auf Cent gerundet. 6 × 0,95 € kosten so 5,13 €. Verbrauch bucht keine zweite Zahlung. Je ein Viertel der anrechenbaren Einkäufe kann die vier regionalen Kundenkassen bis zur Obergrenze auffüllen. Das Regal ist ein gemeinsamer Hofvorrat mit 24 Plätzen. Nach Rückbau der letzten Küche ruht er bis zum Neubau. Neue Gläser sind erst mit einer Küche bestellbar. Leergutrücknahme und Pfand sind noch Entwürfe.

## Zählung und Herkunft

Die [exportierten Daten](docs/BloomContent/Katalog.json) führen 197 redaktionelle Ausgangskarten und 318 abgeleitete Einträge. 515 Karten umfassen unter anderem Namensbegriffe, Waren sowie ihre unterschiedlichen Rezepte. Beispielsweise sind FL-004, sort.discovery, saat.jungapfel und ware.apple vier verknüpfte Begriffe, zusammen eine Obstkultur. 222 pflanzliche Begriffe, acht Pilznamen und eine Flechte ergeben weiterhin 231 Ausgangsnamen. Bestehende Ziele für individuell züchtbare Sorten, 100–300 NPCs, mindestens 100 Konkurrenzbetriebe und weitere freie Gestaltung bleiben erhalten.

Die zehn Statusmerkmale sind getrennte Nachweise, keine Punkteskala. Vorgesehen bezeichnet den Bedarf im Fachrahmen. Katalogisiert setzt einen identifizierbaren Eintrag voraus. Fachlich überprüft benötigt Einzelnachweise, Datenstruktur vollständig einen überprüften Verwendungszweck. Simulationslogik integriert, grafisch umgesetzt und spielerisch nutzbar werden einzeln beurteilt. Getestet verweist nur auf die bezeichnete Einzelprobe. Ausbalanciert und freigegeben bleiben eigenständige Entscheidungen. Vollprüfung verlangt alle fachlichen und technischen Merkmale einschließlich Freigabe. Bei diesem Stand sind 122 Karten mit echter Spielnutzung verknüpft. 15 Karten besitzen explizite neue Einzeltestmarkierungen. Keiner Karte wurde eine abschließende Gesamtfreigabe erteilt. Prüfungen älterer Kulturen bleiben im bisherigen Pflanzenbuch und Testarchiv nachweisbar.

Die Marker sind redaktionell und werden gemeinsam mit dem Release geprüft. Importierte Entwürfe erhalten keine Testfreigaben. Leere Grafikreferenzen bezeichnen fehlende oder nicht benötigte Darstellung. Links und Rückverweise sind Navigationsbeziehungen. Nur das jeweils typisierte Profil kann eine Mechanik aktivieren. Noch nicht erfasste Abhängigkeiten allgemeiner Entwürfe bedeuten keine kostenlose Freigabe. Das System ist lokal nutzbar, externe Belege sind Quellen zum Nachlesen.

## Fachliche Grundlagen

- Die [RHS-Sortenporträts](docs/BloomContent/Quellen.md) und die Übersicht zur Bestäubung geben die qualitative Orientierung für Erntezeit, Haltbarkeit und die besondere Pollenrolle von Bramley. [Gesamtliste Obst des Bundessortenamts](https://www.bundessortenamt.de/bsa/sorten/datenbanken/gesamtliste-obst/) als nächste Prüfquelle für Sortennamen und Schreibweisen. Die Werte der Spieltabellen, die Paarung mit Küchenwaren und alle Boni sind Designentscheidungen.
- TGRDEU, BfN und Landwirtschaftskammer liefern Vorbilder für Rasseporträts, Lebensräume und Nisthilfen. Daten zu Haltung, Leistung, Gesundheit, Gefährdung oder Genetik sind vor ihrer Verwendung im Kern fachlich einzeln zu prüfen. Ausgeschlossene Tierarten und Erzeugnisse bleiben gesperrt.
- Der KTBL-Kostenvergleich ist die Orientierung für getrennte Kostengrößen. Alle sechs Hersteller-Modelle und deren Leistungs- und Preisdaten sind erfundene Spielangebote ohne Bezug zu angebotenen Modellen. [BIBB-Berufsprofil](https://www.bibb.de/dienst/berufesuche/de/index_berufesuche.php/profile/apprenticeship/dsfkoerj) und [Pflanzenliste der Landwirtschaftskammer für den Obstbau](https://www.landwirtschaftskammer.de/bildung/pdf/gb-pflanzenliste-obstbau.pdf#page=1) dienen als Anhaltspunkte für Arbeitsaufträge und Ausbildung.
- Die [Verbraucherzentrale zur Einordnung von Speichern](https://www.verbraucherzentrale.de/wissen/energie/erneuerbare-energien/lohnen-sich-batteriespeicher-fuer-photovoltaikanlagen-24589) unterstützt die Trennung von Kapazität, Erzeugung und Eigenverbrauch. Die Energiepreiswahl im Hofatlas ist eine Beispielrechnung bei gleichmäßiger Last. Für die spätere Anschaffung fehlen dynamische Last, Zugkraft, Traktion, Transport- und Finanzierungskosten.
- Alle neuen Texte, Spielparameter und grafischen Anpassungen sind eigene Projektarbeit. Quellenverweise dokumentieren Orientierung, keine Lizenz für fremde Grafiken, Datenbanken oder Marken. Für spätere Importe sind Herkunft, Nutzungsrechte, Urheber, Bearbeitungen und Weitergabebedingungen vor der Aufnahme zu prüfen. Inhalte mit unklaren Rechten bleiben außerhalb des Builds.
