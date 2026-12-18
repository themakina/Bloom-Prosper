# Verbindlicher Grafikleitfaden · Bloom & Prosper

## Aktuelle 3D-Fassung

[Gestaltungsziele](../../ROADMAP.md) · [Schaugarten und Messverfahren](../Weitental2/GRAFIK.md) · [Prüfaufträge](../Hofgarten/Qualitaet.psv)

Für neue Modelle zuerst den [Poly-Haven-Katalog](../../native/Tal/Haven/Katalog.psv) und die [Abdeckung](../Weitental2/GRAFIK.md#poly-haven-in-der-spielwelt) prüfen. Die [Auswahl](../../native/Tal/Haven.cs) nutzt die Tabelle unmittelbar im Spiel. Die [Importe](../../native/Tal/Haven) und [Oberflächen](../../native/Tal/Surfaces) bleiben offline verfügbar. [Materialstandard](../../DEVELOPMENT_STANDARDS.md#materialstandard-für-die-gesamte-spielwelt) · [Herkunft und Rechte](../../native/Licenses/Poly-Haven.txt) · [Paketkontrolle](../../native/TalTests/check_package.py)

[Sechs Referenzansichten](../Weitental2/GRAFIK.md) zeigen Handstart, Gemüse, Teich, Abend, Dorf und Region. Vorher-Nachher-Vergleiche benötigen identische Eingabedaten, Kamerapose, Uhr und Wetter. Keine fremden Spielinhalte. Für künftige externe Modelle Herkunft, Rechte, Maßstab, Drehpunkt, LOD, Rig und Arbeitskontakt einzeln prüfen.

Die [Vorlage für die Bedienoberfläche](../vision/Bloom-Prosper-Premium-UI-Target.png) stammt aus dem Projektauftrag vom 16. Dezember 2026. Unverändertes PNG, 1672 × 941, SHA-256 `541a274a98e481b5119e2312a45eb361cf51460eec0de0b3d5de897e441bf024`. Vom Auftraggeber zur Projektdokumentation bereitgestellt. Weitere Nutzungsrechte sind nicht ausgewiesen. Die Spieloberfläche verwendet eigene Linienzeichnungen und die lokalen Schriften Fraunces und Nunito unter der SIL Open Font License.

Für die Überschriften verwendet der 3D-Client ab 1.0.0.0 die variable [Fraunces von Undercase Type](https://github.com/google/fonts/tree/main/ofl/fraunces). `native/Tal/Art/Fraunces.ttf` ist die unveränderte aufrechte Schriftdatei mit vier Achsen, SHA-256 `177ff6c0f14e5550a3c624247cd1189611d4eb65d000b14944c63d967958abbb`. `Botanical.Heading` stellt den Schnitt lokal ein. Die [Lizenz](../../native/Licenses/Fraunces-Lizenz.txt) liegt dem Windows-Paket bei. `LineArt.cs` enthält die selbst gezeichneten, im Spiel gerasterten SVG-Pfade.

Für Lesetext und Beschriftungen verwendet der 3D-Client ab 1.0.0.0 die variable [Nunito der Nunito-Projektautoren](https://github.com/googlefonts/nunito). `native/Tal/Art/Nunito.ttf` ist eine Teilmenge von `Nunito-wght.ttf` in Version 3.602 mit 360 Zeichen für Deutsch und weitere lateinische Schriftsprachen und einer Gewichtsachse von 500 bis 900. 99.464 Bytes, SHA-256 `495417b10c1bdb6c95d5fd155977792aa0f06feb4e73c09091163e7e6f77bc38`. `Botanical.Reading` stellt Lesetext auf 640 und Beschriftungen auf 790. Die [Lizenz](../../native/Licenses/Nunito-Lizenz.txt) liegt dem Windows-Paket bei. Seit 1.1.0.0.

Die Zeichen der Werkzeugleiste, der Navigation und der Schaltflächenzustände sind eigene Zeichnungen für Bloom & Prosper in einem gemeinsamen Strich. Öffentlich gezeigte Oberflächen von Anno 1800, Cities: Skylines II, Farming Simulator 25 und Planet Zoo dienten nur als Anschauung für Hierarchie, Gruppierung und Zustände. Es wurden keine Symbole, Schriften, Bilder oder Maße daraus übernommen.

Die 20 [Gartenformen](../../native/Tools/Blender/Gartenformen.blend) entstanden für Bloom & Prosper in Blender 4.5 LTS. Das [Erzeugungsskript](../../native/Tools/Blender/pflanzen.py) schreibt die bearbeitbare Vorlage und die [Formbibliothek](../../native/Tal/Art/Gartenformen.bpm) gemeinsam. Vor einem erneuten Lauf Änderungen an den Käfigen sichern. Das Spiel bindet nur die Bibliothek mit den beiden Indexstufen ein. Die Nutzpflanzen behalten ihre individuellen Wurzeln, Stiele, Blattgelenke und Reifezustände.

## Frühere Gestaltungsentscheidungen

[Kälteanlage und Komposter](../Weitental2/FRISCHE.md) entstehen aus bezahlten Einbauten. Am Schuppen folgen Zelle und Dach dem Gebäude. Der Rotor braucht aktiven Betrieb. Am Haus den Sammel- und Reifezustand zeigen. Keine zusätzlichen verkäuflichen Waren durch Dekoration. Aus der Nähe, in der Übersicht und nach Laden, Abschalten und Rückbau prüfen. Modell-, Klang- und Hardwareabnahme bleiben offen.

[Modellaufbau](../../native/Tal/VillageArchitecture.cs) · Haus, Klinkergiebel, Sanierung, Neubau und Gasthof haben je fünf Ausprägungen. Grundriss und Tür folgen der Site. Fassaden, Fensterlicht, Markisen und Ziegeldächer in Nähe, Drehung und Dämmerung prüfen. Bei Solardächern zwischen der Fassade und dem bezahlten Einbau für die [Kühlung](../Weitental2/FRISCHE.md#kühlstufen-vergleichen-und-platz-schaffen) unterscheiden. Ein abgestelltes Rad ist kein Spielerfahrzeug.

Gestaltungsstudie für unterschiedliche Bauzeiten und die Wirkung von Giebeln und Dachflächen im Straßenraum · [Dorf Neukirchen](https://www.hvv-neukirchen.de/fileadmin/ihk/2018/Hof-_und_Fassadenprogramm/Gestaltungsleitfaden_Dorf_Neukirchen.pdf) und [Dorsten](https://www.dorsten.de/_Resources/Persistent/f/b/0/3/fb039f4b9f2a495addb25cf6ee13d8a0ceae5195/20250728%20Brosch%C3%BCre%20Redaktionsschluss%20website.pdf). [Orte und Figuren](https://www.rockstargames.com/VI/) als Referenz für wiedererkennbare Nachbarschaften. Die Spielgeometrie ist eigenständig.

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](../Weitental2/ARCHITECTURE.md) und das [Prüfregister](../../FEATURE_REGISTRY.md).

Leicht schräge Draufsicht, runde Formen, goldene Beleuchtung von links oben, kühle weiche Kontaktschatten. Die Umgebung ist 1600 × 1000 Welteinheiten groß. Pflanzen, Werkzeuge, Tiere und Figuren haben eigene freigestellte Sprites. Spielfeld und Anzeige bleiben getrennt. Keine Emojis. Keine Übernahme fremder Spielgrafiken.

## Native Ausgabe ab 0.2.0

Die leicht schräge Draufsicht, die Richtung des Lichts und die gezeichneten Figuren bleiben verbindlich. Die 1600 × 1000 Einheiten der Referenz bestimmen Position und Fußpunkt. Die Bewegung läuft auf dem Physiktakt, während Wippen und Wind ausschließlich die Darstellung verändern. Keine fremden Figuren, Screenshots oder Grafiken aus den als Inspiration genannten Spielen übernehmen.

Die Hofansicht verwendet die 58 bisherigen WebP-Ressourcen und 19 vorberechnete PNG-Stufen unter `native/Client/Art/`. Die Figur wird in zwölf Einzelbildern bewegt. Alle 77 Texturen müssen im exportierten Spiel verfügbar sein. Die Schriften Nunito und Fraunces sind aus den vorhandenen WOFF-Teilmengen als TTF gespeichert. Die ursprünglichen Lizenzen liegen in `native/Licenses/`. Die saisonale Melodie und Aktionstöne entstehen lokal aus PCM-Daten.

- **Titel und wichtige Werte** · Fraunces, natürliche dunkle Grüntöne, helle Schrift auf grünem Grund
- **Lauftexte und Bedienhinweise** · Nunito, dunkles Braun #493622, ausreichende Kontraste
- **Flächen** · Creme #FFF6DF und helles Papier #FFFAF0, Kontur #DCB879, zurückhaltender Schatten
- **Auswahl** · Tiefgrün #21533C und helle Schrift, Beschriftung für jede wichtige Aktion
- **Rückmeldung** · Blau für Wasser, funkelndes Licht für Reife, Text oder Zahlen zusätzlich zur Farbe

Das [Kontrollbild des Sonnenhofs](../Sonnenhof-0.2.0.png) dient dem Vergleich. Neue Inhalte im gezoomten und normalen Zustand, bei Tag und Dämmerung, auf Wiese und Erde prüfen. Wegen unterschiedlicher Pixeldichte zusätzlich auf Windows mit 100 %, 150 % und 200 % prüfen. Die Gläser verwenden nativ noch die Bilder ihrer Zutaten. Eigene Produktsymbole und ausgeprägtere Mangelbilder sind weiter geplant.

## Material und Herkunft des Browserstands

Die Lichtung, der Figurensatz, die Pflanzen, die Werkzeuge und der Satz Hofobjekte wurden eigens für dieses Projekt mit Bildgenerierung erstellt. Sie zeigen eine eigene Welt und eigene Figuren. Im Ordner `assets/` befinden sich 58 WebP-Ressourcen einschließlich der Hintergrundkarte und einer freien Schildgrafik für spätere Hofschilder. Die transparenten Bildreihen wurden für das Spiel in einzelne Dateien getrennt. Alle erforderlichen Spielgrafiken befinden sich zusätzlich in der HTML-Datei.

Nunito und Fraunces werden als lokale WOFF-Teilmengen genutzt. Ihre SIL Open Font Licenses liegen in `assets/Nunito-Lizenz.txt` und `assets/Fraunces-Lizenz.txt`. Bei der Weitergabe bleiben die Lizenzhinweise erhalten. Aktionszeichen sind eigene SVG-Pfade im Programm. Geräusche und Musik entstehen aus selbst angeordneten Oszillatortönen über Web Audio. Es gibt keine nachgeladenen Aufnahmen.

## Regeln für neue Bilder

1. Im Tageslicht wirken Oberseiten warm, Schatten gedämpft und etwas kühler. Konturen in dunklen Lokalfarben verwenden. Blickwinkel, Massigkeit und Licht mit dem bestehenden Hof abgleichen.
2. Sprites freigestellt mit echtem Alphakanal liefern. Den Bodenschatten zeichnet die Engine unter dem Fußpunkt. Auf schmalen und breiten Ansichten sowie vor heller Wiese und dunklem Beet prüfen.
3. Der Fußpunkt liegt mittig am unteren Rand. Figurenframes behalten die gleiche Standhöhe. `f0` bis `f3` zeigen die Vorderseite, `f4` bis `f7` die rechte Seite und `f8` bis `f11` die Rückseite. Jede Richtung enthält Stand, zwei Schritte und Arbeit. Links wird gespiegelt.
4. Eine neue Pflanzenart benötigt ein eigenes, auf etwa 70 Welteinheiten lesbares Erntebild. Alle Sorten beginnen mit demselben Keimling. Für jede weitere unreife Altersstufe erzeugt `growth.mjs` beim Start ein eigenes Zwischenbild. Lokale Blatt- und Blütenbilder werden um gezeichnete Triebe, Blüten, Knospen oder unreife Früchte ergänzt. Jede neue Sorte braucht einen eigenen Zeichenpfad und eine Sichtprüfung in allen Altersstufen.
5. Die Werkzeugdarstellung muss bei 32 Pixeln noch lesbar sein. Große illustrierte Objekte und kleine einfarbige Aktionszeichen bleiben getrennt. Wichtige Zustände erhalten zusätzlich einen Text oder Tooltip.
6. Breiten und Höhen der Gartenobjekte stehen in `DECOR`. Änderungen der Geländekarte erfordern einen Vergleich mit Türen, Laufbereich, Bach und erlaubten Beetflächen.
7. Keine Preisschilder oder Menütexte in Bilder einbrennen. Animationen ergänzen Informationen, bleiben bei ausgeschalteter Umgebungsbewegung entbehrlich und beeinflussen keine Marktdaten.

## Neue Elemente in 0.1.1

Die 19 sortenspezifischen Zwischenbilder der acht Arten entstehen in je einer 216 × 198 Pixel großen Zeichenfläche. Der Entwurf verwendet ein lokales Koordinatensystem von 72 × 66. Erst das fertige Bild wird passend zum Wachstumsfortschritt skaliert. Das reife Bild und das Funkeln bleiben der Ernte vorbehalten.

Topf, Gläser, Flächenrahmen und Verschiebepfeile sind eigene SVG-Zeichnungen in `icons.mjs`. Die Gläser unterscheiden sich in Deckel, Inhalt und Etikett. Ihre Namen und Qualitäten stehen als Text daneben. Die Bodenkarte nutzt blass umrandete Wertmarken und Sortenbilder. Die Farbgebung ergänzt Zahlen und Detailtexte. Auswahlrahmen und Bodenkarte werden für den Fotomodus ausgeblendet.

## Noch auszubauen

Die vier Jahreszeiten nutzen Farbstimmungen derselben gemalten Karte. Eigene saisonale Karten, stärker differenzierte Keimlinge, tierindividuelle Richtungsanimationen und eine größere Klangbibliothek stehen noch aus.

[Zur Dokumentation](../README.md)
