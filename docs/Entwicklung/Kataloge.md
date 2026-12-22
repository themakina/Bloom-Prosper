# Kataloge pflegen und prüfen

[Dokumentation](../README.md) · [Aktueller Katalogbestand](../BloomContent/README.md) · [Quellennachweise](../BloomContent/Quellen.md) · [Werkzeug](../../native/Tools/inhalte.py)

Die Katalogübersicht entsteht aus den eingebetteten Daten. Sie zeigt für jede Gruppe getrennt, wie viele Karten vorhanden sind, im Spiel verwendet werden und eine Prüfung haben. Ein und dieselbe Pflanze kann in mehreren Karten vorkommen.

[Bloom Studio](#bloom-studio) · [Spielwirkung](#lager-kreislauf-und-zustellung) · [Obst und Rezepte](#vom-jungbaum-zum-erlös) · [Status](#status-und-herkunft) · [Quellen](#fachliche-grundlagen)

## Sortimentsabgleich

**In Entwicklung · Stand 19. Dezember 2026** · Grundlage sind die öffentlich erreichbaren Produktverzeichnisse für Deutschland. Die Vorauswahl nutzte Bezeichnungen in den URLs, bei der OBI-Saatgutsuche zusätzlich die sichtbaren Artikelnamen auf 67 Ergebnisseiten. Für passende Artikel wurden Produktseiten stichprobenartig geprüft. Die Zählung beschreibt den Umfang der Verzeichnisse. Überschneidungen zwischen Händlern sind enthalten. Preise, regionale Verfügbarkeit und Vollständigkeit des saisonalen Angebots wurden nicht erhoben.

| Anbieter | Eindeutige Produktlinks je Verzeichnis | Beispiele im Hofatlas |
|---|---:|---|
| OBI einschließlich Marktplatz | 215.721 | Baumsäge, Gießbrause, Schneckenzaun, Versickerungsschacht |
| toom | 131.310 | Spielrasen, Wühlmausgitter, Rollkultivator |
| BAUHAUS | 376.346 | Stegplatte, Wurmkiste, Bewässerungssack |
| HORNBACH | 413.911 | Pikierstab, Bentonit, Wirsing Vertus 2 |
| Gesamt | 1.137.288 | Zusätzlich wurden bei OBI Mietgeräte geprüft. |

Die OBI-Suche nach Saatgut enthielt 4.809 unterschiedliche Artikelnummern einschließlich Zubehör und Mischungen. Die Zuordnung trennt Arten, Kulturformen, Handelsnamen und Packungen. Gleiche Funktionen erhalten unabhängig vom Hersteller eine gemeinsame Karte. Die [Quellen](../BloomContent/Quellen.md) belegen das Angebot. Botanische Bezüge stehen im [Pflanzenbestand](../Weitental2/Pflanzenbestand.tsv). Bei der Spaghettibohne bleibt die Artzuordnung wegen widersprüchlicher Angaben offen.

| Umfang | Zugang und Grenze |
|---|---|
| 108 neue Pflanzenbegriffe | [Pflanzenbuch](../BloomContent/flora.md) mit 61 Arteneinträgen, 46 Kulturformen und einer Hybride. Die ersten 231 Namen bleiben unverändert. |
| 148 Saatgutnamen | [Sorten](../BloomContent/sort.md) mit jeweils einem Pflanzenverweis. Die neun Obstsorten behalten ihre Anbauprofile. 68 Karten mit genauer Pflanzenkennung einer Beetkultur tragen das Feld `seed` mit vier Stufen, Hybridangabe und Beleg und sind Handelssorten im Fachmarkt (BP-036.04). |
| 76 weitere Katalogkarten | Unter anderem [Werkzeuge](../BloomContent/werk.md), [Baustoffe](../BloomContent/stoff.md), [Infrastruktur](../BloomContent/netz.md), [Pflanzmaterial](../BloomContent/saat.md) und [Mietgeräte](../BloomContent/dienst.md). |
| Sieben spielbare Werkzeuge | Kosten, Gewicht, Volumen und Wirkung sind eigene Spielwerte. Die ersten 187 und die danach ergänzten zwei Regale behalten ihre Orte. Die fünf weiteren Geräte belegen eine neue Reihe. |

[Zweck aller 339 Ergänzungen und 302 konkrete Anforderungen](Sortiment.md) · 68 Saatgutnamen sind als Handelssorte im Fachmarkt kaufbar, drei davon seit BP-035.03 für die Paprika, zwei seit BP-035.55 für die Aubergine, je einer seit BP-035.56 für Lauch und Pastinake seit BP-035.57 für Schwarzwurzel und Radicchio und seit BP-040.04 für Romanesco. Drei Messkarten führen zu Standortwerten.

**Nächste Schritte** · Für weitere Anbauprofile erst Saatmengen, Wuchs, Wetter, Krankheiten, Ertrag und Absatz samt Altständen prüfen. Für Stegplatten Wärme, Licht und Materialbedarf mit dem Gewächshaus verbinden. Bei Bewässerungssack und Fasspumpe die Wasserbilanz und bei Mietgeräten Hinweg, Kapazität, Kosten, Rückgabe und gleichzeitige Reservierung prüfen. Die [Roadmap](../../ROADMAP.md) behält ihre Prioritäten.

## Bloom Studio

Bearbeite eine Arbeitskopie und vergleiche sie mit dem Ausgangsbestand. Die folgenden Befehle laufen vom Hauptverzeichnis des Repositorys aus.

### Katalogseiten erzeugen

Nach Änderungen an den eingebetteten Daten zuerst `dotnet build native/TalTests -c Release` ausführen. Dann mit `python3 -B native/Tools/inhalte.py build` die Übersicht, die Fachseiten, das Quellenverzeichnis und den JSON-Export gemeinsam erneuern. Mit `python3 -B native/Tools/inhalte.py check` den Stand prüfen. Änderungen an den erzeugten Seiten gehen beim nächsten Lauf verloren.

### Lager- und Versorgungstechnik prüfen

In den Katalogen modul, netz, mittel und dienst sind die kompakten Regeln für die [Kühlstrecke und den Komposter](../Weitental2/FRISCHE.md) verknüpft. Nach Änderungen an Anschluss, Preis, Kapazität, Wasserbedarf oder Reifepunkten die Angebots- und Lagergrenzen im isolierten Testhof prüfen. Die für diese Abläufe geltenden Profilfelder unterliegen strengeren Bereichs- und Verweisprüfungen. Der Editor aktiviert keinen neuen Gerätetyp ohne dessen Regeln.

Die [Werkzeugtests](../Weitental2/Tests18/Studio.txt) prüfen auch ungültige Datensätze. Der automatisierte [Vergleich](../../native/Tools/frische.py) unterscheidet die Wirtschaft einer frei gespielten Gartenfolge von künstlich zugeführten Waren. Detaillierte Angaben zur Wiederholung stehen unter [Tests](../Weitental2/TESTING.md).

Mit Python 3 und dem .NET-SDK aus [global.json](../../global.json) ausführen, seit Godot 4.8 .NET 11. Die Befehle schreiben in neue Ordner. Jeder Entwurf durchläuft einen separaten .NET-Prozess. Die neun vorhandenen Obstsorten, die jeweilige neue Sorte und die Rezepte werden dort mit einer Testkasse geprüft. Keine Testwelt wird als eigener Hof gespeichert. Das Windows-Spiel liest ausschließlich mitgebaute Daten.

~~~text
dotnet build native/TalTests -c Release
python -B native/Tools/inhalte.py check
python -B native/Tools/inhalte.py export --out Buch
python -B native/Tools/inhalte.py copy sort.grieve sort.kopie "Probelauf Apfel" --input Buch --out Versuch
python -B native/Tools/inhalte.py edit sort.kopie orchard.price 11.95 --input Versuch --out Vergleich
python -B native/Tools/inhalte.py compare Vergleich --input Versuch
python -B native/Tools/inhalte.py import --input Vergleich --out Eingelesen
python -B native/Tools/inhalte.py test --input Eingelesen
python -B native/Tools/inhalte.py audit
~~~

**Älteren Entwurf mit Kühlzelle übernehmen.** Für ein vollständiges Studio-Paket aus der Zeit vor dem Batteriespeicher gibt es einen einmaligen Import in einen neuen Ordner. Der normale Import und die Inhaltsprüfung bleiben streng. Mit dem Schalter `--altkuehlung` übernimmt Bloom Studio den Speicherpreis und die Kapazität aus dem mitgelieferten Profil. Es ergänzt `cooling.battery` und `cooling.capacity` auf `modul.kalt` sowie je einen Verweis auf `netz.akku` von `modul.kalt` und `netz.pv`. Alle vier Angaben müssen fehlen. Die bisherigen sieben Kühlwerte, eigenen Texte und vorhandenen Verweise bleiben erhalten. Prüfe insbesondere, ob eigene Beschreibungen den neuen Ausbau zutreffend erklären.

~~~text
python -B native/Tools/inhalte.py import --altkuehlung --input Altentwurf --out MitSpeicher
python -B native/Tools/inhalte.py compare MitSpeicher --input Altentwurf
python -B native/Tools/inhalte.py test --input MitSpeicher
~~~

Der Import prüft das ergänzte Paket im Spielkern, bevor er das Ergebnis schreibt. Die Eingabe bleibt unverändert. Der Schalter kann bei Schema 1 eine absichtliche Entfernung aller vier Angaben nicht von einem alten Paket unterscheiden. Verwende ihn daher nur für bekannte Altentwürfe. Bei teilweise vorhandenen Angaben zuerst einen aktuellen Katalog exportieren und die eigenen Änderungen mit `compare` abgleichen. Die Probe `audit` prüft die Übernahme und die Ablehnung aller 14 unvollständigen Kombinationen.

**Neuanlage.** Als Einzeldatei beispielsweise einen Eintrag aus der Liste entries eines exportierten Katalogs verwenden. ID, Bezeichnung und tatsächliche Eigenschaften neu festlegen. Mit dem folgenden Aufruf wird der geprüfte Eintrag in einer separaten Kopie ergänzt.

~~~text
python -B native/Tools/inhalte.py create sort.meinapfel MeinApfel.json --input Buch --out Obstversuch
~~~

Die Eingabe von edit ist ein JSON-Wert. Geldwerte in der Datei verwenden Dezimalpunkt und höchstens zwei Nachkommastellen. Quelle, Untergruppe, Beschreibung und Links sind Pflicht. Die Katalog-ID vor dem Punkt legt die Gruppe fest. Eine bestehende ID lässt sich über edit nicht umbenennen. Bei einer Kopie müssen fachlich eigenständige Merkmale entstehen, bevor sie als Projektinhalt infrage kommt. Die temporären Kopien aus den Tests gehören nicht zum Spiel.

**Arbeitsumfang.** 32 Eingabedateien, zugehörige Quellen und Profile für Sorten, Gebinde, Rezepte und Technik. Der gemeinsame Editor prüft redaktionelle Inhalte. Abgeleitete Karten werden aus dem Pflanzenbuch, Warenkatalog, Teich, Gebäuden und Markt erzeugt. Für detaillierte Beetkulturen steht weiterhin das [Pflanzenwerkzeug](../../native/Tools/pflanzen.py) bereit. Ein universeller grafischer Szenen- oder Modellimport gehört zu einem späteren Schritt.

**Ins Projekt übernehmen.** Erst Änderungen und Herkunft prüfen. Zulässige JSON-Daten in native/TalCore/Inhalte als Quelländerung einbringen. Die fachlichen Mindestkriterien stehen in [Fachrahmen.psv](../BloomContent/Fachrahmen.psv). Dann TalTests neu bauen und mit dem Modus build die Lesefassungen aus dem eingebetteten Katalog erzeugen. Danach check, audit und die Spieltests ausführen. Neue Waren und geänderte Fristen erfordern eigene Speicherproben. Prüfung einer Kopie allein belegt keine Altstandkompatibilität. Kein externes Skript oder Modell kann über diese Daten Aktionen anfordern.

### Wirtschaftsversuche offline vergleichen

Im [Betriebsvergleich](../Weitental2/Betriebsvergleich.html) lassen sich zwei Verkaufsstrategien je Welt und Jahresende gegenüberstellen. Die Datei öffnet sich lokal. Alle Zahlen stammen aus dem Testkern. Sie ist unabhängig von den privaten Spielständen und führt keine Spielbefehle aus.

Die [Auswertung](../../native/Tools/Betriebsvergleich/bericht.py) liest die Rohdaten desselben Stands. Ausgaben, Preise und Maße verarbeitet das Diagramm als Ganzzahlen in Cent, Dezimetern und Hundertstel kWh. Der Generator prüft Reihenfolge, Welt-IDs und Bilanzen vor der Darstellung. Das Testprogramm übt anschließend die Auswahlwechsel mit simulierten Steuerelementen aus.

~~~text
python -B native/Tools/Betriebsvergleich/bericht.py --check
python -B native/Tools/frische.py docs/Weitental2/Tests18
~~~

Zum Neuberechnen der HTML-Datei bei geänderten Messdaten die erste Zeile ohne --check ausführen. Code und Daten immer zusammen versionieren.

## Spielbeispiele aus 0.2.0.19

Preise und Mengen in den Beispielen beziehen sich auf den damaligen Stand. Den aktuellen Inhalt liefert der [Katalogexport](../BloomContent/Katalog.json).

### Lager, Kreislauf und Zustellung

Die Instanzen entstehen nur aus einer passenden Aktion. [Kühlmodul](../BloomContent/modul.md#modul.kalt), [Solardach](../BloomContent/netz.md#netz.pv) und [Batteriespeicher](../BloomContent/netz.md#netz.akku) liefern die Regeln für Platz, Kosten und die Nutzung von überschüssigem Solarstrom. [Kompost](../BloomContent/mittel.md) verwendet echte Reste und Wasser. Die [Dorfrunde](../BloomContent/dienst.md) bezieht ihre Möglichkeiten aus Zugängen, Ware und Bedarf. Die fünf Karten begründen keine neuen Arten. [Beispiel einer Lieferung](../Weitental2/FRISCHE.md)

### Vom Jungbaum zum Erlös

Im **Handel → Hofatlas → Obstsorten** (im Entwicklungsstand **Sorten**) zuerst Erntefenster, Partner und Lagerfrist vergleichen. Ein Plan darf auch dann bestehen bleiben, wenn die Kasse leer ist. Die Figur geht zum gewählten Standort. Das Geld wird erst beim Einpflanzen abgebucht. Alternativ bleibt der bekannte Apfelbaum für 24,00 € verfügbar. Alte Entwürfe ohne Sortenschlüssel und vorhandene Bäume behalten diese Regel.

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

## Status und Herkunft

Das [Ressourcenregister](../../native/TalCore/ResourceRegister.cs) bewertet die Integration in acht Stufen. Die letzte Stufe bedeutet vollständige Integration ins Spiel. Die Spalte **Vollprüfung** im Katalog verlangt darüber hinaus die redaktionelle Freigabe. Unterschiede zwischen diesen beiden Zahlen sind daher möglich.

Die [Tabelle je Karte](../Hofgarten/Ressourcen.tsv) enthält die Stufe, offene Punkte und den Bedienweg, bei Waren auch Herkunft und Absatz. Beide Quoten zählen alle Karten der jeweiligen Gruppe. Spielbar ist eine Karte ab Stufe sechs. Für Stufe acht braucht sie einen Funktionsbeleg und einen geprüften Weg im Spiel. Die Probe `--tal-check --tal-content` öffnet diese Wege nach dem Laden einzeln und kontrolliert die Vorschau auf unbeabsichtigte Buchungen. Im Kern prüft `--content` zusätzlich Karten ohne Spielfunktion, fehlende Waren und fehlenden Absatz.

Nach dem Release-Build von Tal.Tests erzeugt `python3 -B native/Tools/inhalte.py build` die Tabelle zusammen mit den Katalogen. `python3 -B native/Tools/inhalte.py check` vergleicht sie bytegenau. Für einen gezielten Durchlauf dienen `Tal.Tests --ressourcen` und `Tal.Tests --ressourcen --check` im Projektstamm.

Die [Grafikaufträge](../Hofgarten/Qualitaet.psv) unterscheiden je nach Einsatz Modell, Material, Wachstum, Saison, Detailstufen, Kollision, Ton und Vorschau. Lizenz und Maßstab gehören zu jeder Prüfung.

Die zehn Statusmerkmale sind getrennte Nachweise, keine Punkteskala. Vorgesehen bezeichnet den Bedarf im Fachrahmen. Katalogisiert setzt einen identifizierbaren Eintrag voraus. Fachlich überprüft benötigt Einzelnachweise, Datenstruktur vollständig einen überprüften Verwendungszweck. Simulationslogik integriert, grafisch umgesetzt und spielerisch nutzbar werden einzeln beurteilt. Getestet verweist nur auf die bezeichnete Einzelprobe. Ausbalanciert und freigegeben bleiben eigenständige Entscheidungen. Vollprüfung verlangt alle fachlichen und technischen Merkmale einschließlich Freigabe.

**Testnachweis je Karte (BP-115.07).** [ContentProof](../../native/TalCore/ContentProof.cs) setzt „Getestet“ nach festen Regeln, sobald eine Einzelprobe des Kernlaufs den Inhalt durchspielt. Beetkulturen mit Art, Saatgut, Ware und dem Glas der Hofküche gehören zur [Pflanzenprobe](../../native/TalTests/BotanyTests.cs), dort laufen die acht Grundkulturen in einem eigenen Beet und die neuen Kulturen in vier Pflanzmustern. Apfel, weitere Obstsorten mit Frucht und Baumart, die Obstrezepte und ihre Gebinde gehören zur [Inhaltsprobe](../../native/TalTests/ContentTests.cs), die Kübelpflanzen mit ihrer Art zur [Gartencenterprobe](../../native/TalTests/HallTests.cs). Planbare Bauten, Wege, Zäune und der aufgestellte Kübel gehören zur [Probe der Stellplätze](../../native/TalTests/LinearBuildTests.cs), Fischteich, Dorfsee, Karpfen, Schleie, Fond und Aspik zur [Teichprobe](../../native/TalTests/FishingTests.cs), Huhn und Ei zur [Hühnerprobe](../../native/TalTests/FlockTests.cs), Tomatensoße und Erdbeerkonfitüre zur [Küchenprobe](../../native/TalTests/WorkshopTests.cs), die vier Abnehmer Gasthaus, Café, Markt und Mühle zur [Probe der Dorfanfragen](../../native/TalTests/RequestTests.cs). Gartenbeet und Dorfmarkt belegt die Beetprobe der Grundkulturen. Landhaus und Laubbaum gehören zur [Probe der Hoferweiterung](../../native/TalTests/ExpansionTests.cs), Wohnhaus und Gasthaus als Gebäude zur [Dorfprobe](../../native/TalTests/VillageTests.cs), der Brunnen zur [Gießprobe](../../native/TalTests/GardenRunTests.cs), der Blütenfrost zur [Spätfrostprobe](../../native/TalTests/FrostTests.cs). Die Kennung einer Baukarte liefert `BloomContent.SpecCard` für Katalog und Nachweis gemeinsam. Jede Probe meldet die tatsächlich durchgespielten Karten über [Proven](../../native/TalTests/Proven.cs) zurück und vergleicht am Ende beide Mengen. Ein Nachweis ohne Durchlauf und ein Durchlauf ohne Nachweis brechen den Kernlauf ab. Vorhandene Belege bleiben, und die erste passende Regel gewinnt. Entwürfe aus dem Studio erhalten keinen Nachweis. Eine neue Kultur, Obstsorte, ein Rezept aus rezept.json oder eine Kübelpflanze aus Gartencenter.json bekommt den Nachweis ohne weitere Änderung, sobald die zuständige Probe sie durchläuft. Für eine neue Gruppe von Inhalten braucht es eine Regel in ContentProof und die Rückmeldung in der Probe.

Die Marker sind redaktionell und werden gemeinsam mit dem Release geprüft. Importierte Entwürfe erhalten keine Testfreigaben. Leere Grafikreferenzen bezeichnen fehlende oder nicht benötigte Darstellung. Links und Rückverweise sind Navigationsbeziehungen. Nur das jeweils typisierte Profil kann eine Mechanik aktivieren. Noch nicht erfasste Abhängigkeiten allgemeiner Entwürfe bedeuten keine kostenlose Freigabe. Das System ist lokal nutzbar, externe Belege sind Quellen zum Nachlesen.

### Frühere Zählungen

Nächste Version · [32 Kataloge](../BloomContent/README.md) mit 1043 Karten, davon 461 mit Spielbezug und 437 mit Testnachweis. Hinzu kamen die 96 Kübelpflanzen des Gartencenters als Dekorkarten, ihre Pflanzenarten zählen seitdem als spielbar. Danach folgten 28 weitere Kübelpflanzen mit belegten Namen aus Namen.psv und fünf Gläser der Hofküche aus Basilikum, Knoblauch, Sellerie, Grünkohl und Brokkoli. Zuletzt bekamen 39 vorhandene Karten ihren Testnachweis aus Stellplatz-, Teich-, Hühner-, Küchen-, Anfrage-, Beet-, Hof-, Dorf- und Gießprobe, die Schleie in Aspik und der Abbau des Laubbaums dafür eine eigene Prüfung. Der Blütenfrost ist als erste Karte der Schadbilder mit einer vorhandenen Mechanik verbunden, der Spätfrostkette.

0.2.0.22 · [32 Stammdatenkataloge](../BloomContent/README.md) mit 522 Karten, davon 139 mit Spielbezug. [158 Verkaufsartikel](../../native/TalCore/Provision.cs) entstehen aus diesen Daten, der Saatbibliothek und [96 ausgewählten Pflanzen](../../native/TalCore/Gartencenter.json). Kübel verwenden den botanischen Namen, Verkaufsgröße und Wuchsform als Gestaltung. Preise, Topfgrößen und Farben sind Spielparameter. Produktive Kulturen sind getrennt ausgewiesen.

0.2.0.19 · Die exportierten Daten enthielten 197 redaktionelle Ausgangskarten und 318 abgeleitete Einträge. 515 Karten umfassen unter anderem Namensbegriffe, Waren sowie ihre unterschiedlichen Rezepte. Beispielsweise sind FL-004, sort.discovery, saat.jungapfel und ware.apple vier verknüpfte Begriffe, zusammen eine Obstkultur. 222 pflanzliche Begriffe, acht Pilznamen und eine Flechte ergeben weiterhin 231 Ausgangsnamen. Bestehende Ziele für individuell züchtbare Sorten, 100–300 NPCs, mindestens 100 Konkurrenzbetriebe und weitere freie Gestaltung bleiben erhalten. Bei diesem Stand sind 122 Karten mit echter Spielnutzung verknüpft. 15 Karten besitzen explizite neue Einzeltestmarkierungen. Keiner Karte wurde eine abschließende Gesamtfreigabe erteilt. Prüfungen älterer Kulturen bleiben im bisherigen Pflanzenbuch und Testarchiv nachweisbar.

0.2.0.19 · Die [Aufnahmen und der Messablauf](../Weitental2/GRAFIK.md) dienen als Referenz für die spätere Modellvorschau. Materialien, Varianten, Länge in Metern, Arbeitskontakt, Rechte, Ladebudget und Detailstufen müssen pro Ressource geprüft werden. Der heutige Katalogtest belegt keine vollständige 3D-Asset-Prüfung.

## Fachliche Grundlagen

- Die [RHS-Sortenporträts](../BloomContent/Quellen.md) und die Übersicht zur Bestäubung geben die qualitative Orientierung für Erntezeit, Haltbarkeit und die besondere Pollenrolle von Bramley. [Gesamtliste Obst des Bundessortenamts](https://www.bundessortenamt.de/bsa/sorten/datenbanken/gesamtliste-obst/) als nächste Prüfquelle für Sortennamen und Schreibweisen. Die Werte der Spieltabellen, die Paarung mit Küchenwaren und alle Boni sind Designentscheidungen.
- TGRDEU, BfN und Landwirtschaftskammer liefern Vorbilder für Rasseporträts, Lebensräume und Nisthilfen. Daten zu Haltung, Leistung, Gesundheit, Gefährdung oder Genetik sind vor ihrer Verwendung im Kern fachlich einzeln zu prüfen. Ausgeschlossene Tierarten und Erzeugnisse bleiben gesperrt.
- Der KTBL-Kostenvergleich ist die Orientierung für getrennte Kostengrößen. Alle sechs Hersteller-Modelle und deren Leistungs- und Preisdaten sind erfundene Spielangebote ohne Bezug zu angebotenen Modellen. [BIBB-Berufsprofil](https://www.bibb.de/dienst/berufesuche/de/index_berufesuche.php/profile/apprenticeship/dsfkoerj) und [Pflanzenliste der Landwirtschaftskammer für den Obstbau](https://www.landwirtschaftskammer.de/bildung/pdf/gb-pflanzenliste-obstbau.pdf#page=1) dienen als Anhaltspunkte für Arbeitsaufträge und Ausbildung.
- Die [Verbraucherzentrale zur Einordnung von Speichern](https://www.verbraucherzentrale.de/wissen/energie/erneuerbare-energien/lohnen-sich-batteriespeicher-fuer-photovoltaikanlagen-24589) unterstützt die Trennung von Kapazität, Erzeugung und Eigenverbrauch. Die Energiepreiswahl im Hofatlas ist eine Beispielrechnung bei gleichmäßiger Last. Für die spätere Anschaffung fehlen dynamische Last, Zugkraft, Traktion, Transport- und Finanzierungskosten.
- Alle neuen Texte, Spielparameter und grafischen Anpassungen sind eigene Projektarbeit. Quellenverweise dokumentieren Orientierung, keine Lizenz für fremde Grafiken, Datenbanken oder Marken. Für spätere Importe sind Herkunft, Nutzungsrechte, Urheber, Bearbeitungen und Weitergabebedingungen vor der Aufnahme zu prüfen. Inhalte mit unklaren Rechten bleiben außerhalb des Builds.
