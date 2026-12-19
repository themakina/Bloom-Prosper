# Verbindlicher Grafikleitfaden · Bloom & Prosper

## Aktuelle 3D-Fassung

[Gestaltungsziele](../../ROADMAP.md) · [Schaugarten und Messverfahren](../Weitental2/GRAFIK.md) · [Prüfaufträge](../Hofgarten/Qualitaet.psv)

Für neue Modelle zuerst den [Poly-Haven-Katalog](../../native/Tal/Haven/Katalog.psv) und die [Abdeckung](../Weitental2/GRAFIK.md#poly-haven-in-der-spielwelt) prüfen. Die [Auswahl](../../native/Tal/Haven.cs) nutzt die Tabelle unmittelbar im Spiel. Die [Importe](../../native/Tal/Haven) und [Oberflächen](../../native/Tal/Surfaces) bleiben offline verfügbar. [Materialstandard](../../DEVELOPMENT_STANDARDS.md#materialstandard-für-die-gesamte-spielwelt) · [Herkunft und Rechte](../../native/Licenses/Poly-Haven.txt) · [Paketkontrolle](../../native/TalTests/check_package.py)

[Sechs Referenzansichten](../Weitental2/GRAFIK.md) zeigen Handstart, Gemüse, Teich, Abend, Dorf und Region. Vorher-Nachher-Vergleiche benötigen identische Eingabedaten, Kamerapose, Uhr und Wetter. Keine fremden Spielinhalte. Für künftige externe Modelle Herkunft, Rechte, Maßstab, Drehpunkt, LOD, Rig und Arbeitskontakt einzeln prüfen.

Die [Vorlage für die Bedienoberfläche](../vision/Bloom-Prosper-Premium-UI-Target.png) stammt aus dem Projektauftrag vom 16. Dezember 2026. Unverändertes PNG, 1672 × 941, SHA-256 `541a274a98e481b5119e2312a45eb361cf51460eec0de0b3d5de897e441bf024`. Vom Auftraggeber zur Projektdokumentation bereitgestellt. Weitere Nutzungsrechte sind nicht ausgewiesen. Die Spieloberfläche verwendet eigene Linienzeichnungen und die lokalen Schriften Fraunces und Nunito unter der SIL Open Font License.

Für die Überschriften verwendet der 3D-Client ab 1.0.0.0 die variable [Fraunces von Undercase Type](https://github.com/google/fonts/tree/main/ofl/fraunces). `native/Tal/Art/Fraunces.ttf` ist die unveränderte aufrechte Schriftdatei mit vier Achsen, SHA-256 `177ff6c0f14e5550a3c624247cd1189611d4eb65d000b14944c63d967958abbb`. `Botanical.Heading` stellt den Schnitt lokal ein. Die [Lizenz](../../native/Licenses/Fraunces-Lizenz.txt) liegt dem Windows-Paket bei. `LineArt.cs` enthält die selbst gezeichneten, im Spiel gerasterten SVG-Pfade.

Für Lesetext und Beschriftungen verwendet der 3D-Client ab 1.0.0.0 die variable [Nunito der Nunito-Projektautoren](https://github.com/googlefonts/nunito). `native/Tal/Art/Nunito.ttf` ist eine Teilmenge von `Nunito-wght.ttf` in Version 3.602 mit 360 Zeichen für Deutsch und weitere lateinische Schriftsprachen und einer Gewichtsachse von 500 bis 900. 99.464 Bytes, SHA-256 `495417b10c1bdb6c95d5fd155977792aa0f06feb4e73c09091163e7e6f77bc38`. `Botanical.Reading` stellt Lesetext auf 640 und Beschriftungen auf 790. Die [Lizenz](../../native/Licenses/Nunito-Lizenz.txt) liegt dem Windows-Paket bei. Seit 1.1.0.0.

Die Zeichen der Werkzeugleiste, der Navigation und der Schaltflächenzustände sind eigene Zeichnungen für Bloom & Prosper in einem gemeinsamen Strich. Öffentlich gezeigte Oberflächen von Anno 1800, Cities: Skylines II, Farming Simulator 25 und Planet Zoo dienten nur als Anschauung für Hierarchie, Gruppierung und Zustände. Es wurden keine Symbole, Schriften, Bilder oder Maße daraus übernommen.

Die 20 [Gartenformen](../../native/Tools/Blender/Gartenformen.blend) entstanden für Bloom & Prosper in Blender 4.5 LTS. Das [Erzeugungsskript](../../native/Tools/Blender/pflanzen.py) schreibt die bearbeitbare Vorlage und die [Formbibliothek](../../native/Tal/Art/Gartenformen.bpm) gemeinsam. Bei der Prüfung unter Blender 5.3.1 ergab sich zweimal dieselbe Formbibliothek wie im Spiel. Für eine Probe ohne Überschreiben aus dem Projektordner `blender --background --factory-startup --python-exit-code 1 --python native/Tools/Blender/pflanzen.py -- --ausgabe ../Formprobe` ausführen. Das Ziel muss neu sein. Vor einem erneuten Lauf im Projekt Änderungen an den Käfigen sichern. Das Spiel bindet nur die Bibliothek mit den beiden Indexstufen ein. Die Nutzpflanzen behalten ihre individuellen Wurzeln, Stiele, Blattgelenke und Reifezustände.

## Frühere Gestaltungsentscheidungen

[Kälteanlage und Komposter](../Weitental2/FRISCHE.md) entstehen aus bezahlten Einbauten. Am Schuppen folgen Zelle und Dach dem Gebäude. Der Rotor braucht aktiven Betrieb. Am Haus den Sammel- und Reifezustand zeigen. Keine zusätzlichen verkäuflichen Waren durch Dekoration. Aus der Nähe, in der Übersicht und nach Laden, Abschalten und Rückbau prüfen. Modell-, Klang- und Hardwareabnahme bleiben offen.

[Modellaufbau](../../native/Tal/VillageArchitecture.cs) · Haus, Klinkergiebel, Sanierung, Neubau und Gasthof haben je fünf Ausprägungen. Grundriss und Tür folgen der Site. Fassaden, Fensterlicht, Markisen und Ziegeldächer in Nähe, Drehung und Dämmerung prüfen. Bei Solardächern zwischen der Fassade und dem bezahlten Einbau für die [Kühlung](../Weitental2/FRISCHE.md#kühlstufen-vergleichen-und-platz-schaffen) unterscheiden. Ein abgestelltes Rad ist kein Spielerfahrzeug.

Gestaltungsstudie für unterschiedliche Bauzeiten und die Wirkung von Giebeln und Dachflächen im Straßenraum · [Dorf Neukirchen](https://www.hvv-neukirchen.de/fileadmin/ihk/2018/Hof-_und_Fassadenprogramm/Gestaltungsleitfaden_Dorf_Neukirchen.pdf) und [Dorsten](https://www.dorsten.de/_Resources/Persistent/f/b/0/3/fb039f4b9f2a495addb25cf6ee13d8a0ceae5195/20250728%20Brosch%C3%BCre%20Redaktionsschluss%20website.pdf). [Orte und Figuren](https://www.rockstargames.com/VI/) als Referenz für wiedererkennbare Nachbarschaften. Die Spielgeometrie ist eigenständig.

Für die früheren Vorgaben zu Sprites und den damaligen Browsergrafiken siehe [Gestaltung der 2D-Fassungen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Entwicklung/Gestaltung.md#native-ausgabe-ab-020).
