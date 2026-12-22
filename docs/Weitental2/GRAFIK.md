# Schaugarten und Leistungsmessung

[Spielanleitung](SPIELTIPPS.md#den-sommergarten-erkunden) · [Grafikprofile](../../native/Tal/VisualSettings.cs) · [Aktueller Prüfstand](TESTING.md) · [Offene Prüfaufträge](../Hofgarten/Qualitaet.psv)

## Verbindliches Bildziel

[Sommermorgen nach Regen · Konzeptvisualisierung](Konzept-Sommermorgen.png) · Vom Auftraggeber am 16. Dezember 2026 bereitgestelltes Original, 1.672 × 941 Pixel. Das Bild ist die Zielreferenz für Ultra+ und die weitere Gestaltung. Es zeigt keinen nachgewiesenen Spielstand der veröffentlichten Version. Die Datei liegt außerhalb des Spielprojekts.

Im Vordergrund erkennt man im Gegenlicht einzelne feuchte Glasscheiben, hellere Tropfen und die Tomaten dahinter. Auf dem Dach wechseln dunkle Schieferplatten mit trockeneren Stellen, Moos und kleinen Flechten. Zwischen den Gebäuden spiegelt der nasse Weg helle Himmelslücken und dunkle Blätter. Der Garten dahinter bleibt lesbar. Verschieden hohe Blütenränder und einzelne Halme verbinden Wege und Beete. Die Sonne fällt schräg durch bewegte Kronen. Helles Blattlicht, kühler Schatten und feuchte Luft trennen die Entfernungen ohne harten Farbfilter.

**Vergleich im Spiel.** Dieselbe Perspektive und Uhrzeit zuerst unter gleichen Bedingungen prüfen. Anschließend Kamera drehen, an eine nasse Stelle herangehen, den Hof wechseln und zusätzlich einen Weg im Dorf, eine Warenauslage und ein bewachsenes Ufer betrachten. Auf wandernden Schatten, Durchlicht, Lufttiefe, Kontakt am Boden, Materialunterschiede und Lesbarkeit achten. Die Wirkung soll auch im Regen, bei flacher Abendsonne, bei bedecktem Himmel und im Winter zur jeweiligen Situation passen. Abweichende Blickrichtungen, Bepflanzung, Bebauung und Kontostände sind Teil der Simulation.

**Bloom Atmosphere.** Das [Mikroklima](../../native/Tal/BloomAtmosphere.cs) liefert je drei Meter Höhe, Verdunstung, Windschutz und Feuchte. Morgens kühlen Oberflächen ab. Bei ausreichend feuchter Luft entsteht Tau, bei Kälte Reif. Auf den Wegen bleiben Pfützen in Vertiefungen länger sichtbar. Der Wasserfilm und die Feuchte im Beet sind getrennt. Das Modell verändert den Vorrat nicht.

**In Entwicklung** · In allen 30 Kulturen bedecken die Blätter mehr Boden bei gleicher Zahl der Wurzeln. Auf der Stufe **Natürlich** zählt die [Gartenprobe](Tests31/Gartenbluete-Garten-Linux.txt) 688 Blütengruppen statt zuvor 407. Ob man sie sieht, hängt von Abstand und Blickrichtung ab. Bei [Mischkulturen](SPIELTIPPS.md#wie-pflanze-ich-mehrere-kulturen-in-ein-beet) folgen die Wurzelpunkte jeder Teilfläche. Der Holzrahmen umläuft das ganze Beet.

**Windkarte auf main.** Die [Feldbeobachtung](SPIELTIPPS.md#wo-steht-ein-beet-windgeschützt) nutzt das [Windmodell](../../native/TalCore/Microclimate.cs) zur aktuellen Spielzeit. Der Talwind hat eine Richtung für das ganze Tal. Das [örtliche Windfeld](../../native/TalCore/Airflow.cs) berechnet daraus für jeden Quadratmeter, wie die Luft in Bodennähe Gebäude, Hecken und Kronen umströmt: Umlenkung, Düsen in Lücken, Stau vor Wänden, Rückströmung und Wirbel dahinter, dazu ein Höhenprofil. Die Pfeile zeigen in die örtliche Strömungsrichtung. Ihre Länge und die Feldfarbe richten sich nach der örtlichen Geschwindigkeit. Für Pflanzen unter Glas gelten im Modell 95 % Windschutz. Gras, Laub und Zweige lesen [dasselbe Feld](../../native/Tal/WindField.cs). Sie biegen sich in die örtliche Richtung, in Düsen stärker und in Wirbeln unruhig. Auslenkung, Schwingdauer, Zurückfedern und Blattspiel jeder Kultur stammen aus der [Pflanzenmechanik](../../native/TalCore/Flora/Mechanik.psv), mit der auch der Kern die [Windlast](../../native/TalCore/PlantMechanics.cs) berechnet. Der Trieb federt nach dem Wellenkamm zurück und kommt je nach Art schneller oder langsamer zur Ruhe. Am Apfelbaum haben Stamm, Äste und Blätter eigene Werte. Nach einer Sturmnacht mit der Regel Sturm liegen umgelegte Pflanzen in Richtung der örtlichen Strömung. Das Feld ist eine vereinfachte Umströmung und keine Strömungssimulation mit wandernden Wirbeln. Laub und Staub folgen der örtlichen Strömung. Auf main entfällt die bisherige Darstellung von Blütenstaub als leuchtende Dreiecke. Das gilt auch bei hoher Detailstufe. Eine Steuerung durch ein lokales Sprachmodell ist hier nicht umgesetzt. Zur Prüfung gleichartige Pflanzen im Windschatten, in einer Lücke zwischen Gebäuden und im Freiland beobachten, dazu Sonnenblume, Schnittlauch und Kopfsalat bei gleichem Wind.

Für die [Lichtstrahlen](../../native/Tal/LensPass.cs) wird die Luft über dem Gelände bis zum sichtbaren Objekt abgetastet. Das [Höhenfeld](../../native/Tal/WaterLight.cs) unterscheidet Dächer und luftdurchlässige Kronen. Auf Ultra+ prüfen bis zu elf Schritte die Lichtwege mit dem Wind der Blätter. Die Spiegelbilder sind eine Näherung aus der Nachbarschaft und dem Himmel. [Vergleich und offene Sichtprüfung](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.30.md#windows-und-offene-abnahmen).

**Goldenes Licht auf main.** An klaren Tagen mischt die [Farbkorrektur](../../native/Tal/LensPass.cs) am hellen Morgen und am späten Nachmittag einen Goldton ins Bild. Schatten werden oliv und braun, helle Flächen wärmer. Der [Anteil](../../native/Tal/SolarCycle.cs) folgt der Sonnenhöhe im Verhältnis zum Tageshöchststand. Zum Mittag, in der Dämmerung, im Winter, bei Regen, dichter Bewölkung und Schnee bleibt das Licht neutral. Pfützen spiegeln bei tiefer Sonne einen hellen, warmen Himmel. Dunst streut das Licht der tiefen Sonne kräftiger. Die Schieferdächer an Hühnerhaus und Gartenhütte liegen in ruhigeren Reihen. In der Einstellung **Farbkorrektur → Neutral** entfällt der Goldton. Der Vergleich mit dem Bildziel lief am Referenzmotiv unter Linux mit OpenGL-Softwaredarstellung auf Ultra+. Die Farbwerte der Bildmitte liegen näher an der Vorlage. Bepflanzung und Lichtstrahlen weichen weiter deutlich ab. Die Sichtprüfung auf einer Grafikkarte unter Windows steht aus.

**In Entwicklung auf main · Abendsonne im Gegenlicht.** Am klaren Abend steht die Sonne in der Startansicht links vorn, ähnlich wie im Zielbild. Der Goldton reicht jetzt bis zum Untergang, über trockenem Boden steigt leichter Abenddunst auf. Blickt die Kamera gegen die tiefe Sonne, öffnet sich die [Belichtung](../../native/Tal/Daylight.cs) um bis zu 0,3. Die Lichtbahnen durch das Laub treten in Sonnenrichtung bis zu 2,4-mal kräftiger hervor. Mit der Sonne im Rücken bleiben Belichtung und Lichtbahnen wie bisher, die Vergleichsszene am Morgen ändert sich nicht. Unter Linux mit OpenGL-Softwaredarstellung auf Ultra+ steigt die mittlere Helligkeit der Bildmitte um 18:00 von 0,24 auf 0,32 und um 19:15 von 0,19 auf 0,30, im Zielbild liegt sie bei 0,41. Regen, Schnee, dichte Bewölkung und der Winter lassen das Abendlicht neutral. Die Sichtprüfung auf einer Grafikkarte unter Windows steht aus.

**Laubrahmen auf main.** Wie im Zielbild rahmen zwei Zweige eines Apfelbaums die oberen Bildecken. Der [Laubrahmen](../../native/Tal/FoliageFrame.cs) hängt in 3,2 m Tiefe vor der Kamera und nutzt Holz, Laub, Blüte, Äpfel, Wind und Jahreszeit der [Obstbäume](../../native/Tal/OrchardTree.cs). Links füllt feines, helles Laub den Winkel zwischen Kopfleiste, Hofmenü und Bildmitte, rechts hängen vier Äpfel. Kein Blatt liegt bei 4:3, 16:9 und 21:9 innerhalb einer Ellipse über 86 % der Bildbreite und 52 % der Bildhöhe. Unter 10 m Kameraabstand, ab 38 m, in der Draufsicht, dicht über dem Boden, im Gang des Fachmarkts sowie in Beet- und Fassadenansicht zieht sich der Rahmen in etwa einer halben Sekunde zurück. **Grafik und Leistung → Laubrahmen** schaltet ihn ab, im Profil Niedrig ist er aus. In der Vergleichsszene steht die Sonne hinter der Kamera. Gegenlicht und Strahlen durch das Laub wie im Zielbild entstehen dort nicht. Die Sichtprüfung auf einer Grafikkarte unter Windows steht aus.

## Spielstand und Vergleichsszene

Bei **Neues Spiel** beginnst du mit 576 m², einer einfachen Unterkunft, Brunnen, Handwerkzeug, vier Radieschen- und zwei Möhrensamen sowie 32 €. Der [Sommergarten](../../native/Tal/Schaugarten.bloomtal) ist ein eigener Hof. Er wurde mit regulären Aufträgen, Ernteverkäufen und Pflege in Welt 263 erspielt. **F2 → Schaugarten testen** speichert den bisherigen Hof und verlangt einen freien Platz. Bei einem Schreibfehler bleibt der Wechsel gesperrt.

[ShowGarden](../../native/TalTests/ShowGarden.cs) entwickelt den Garten von Tag 38 bis zum Sommer weiter. [VisualBenchmark](../../native/Tal/VisualBenchmark.cs) verwendet für wiederholbare Messungen weiterhin die kleinere Referenzanlage. Wetter, Blick und Uhrzeit sind dort fest vorgegeben. Die gesonderte Sommerprobe lädt den mitgelieferten Spielstand.

Im Schaugarten öffnet sich die Kamera über dem nassen Freiland und dem trockenen Gewächshaus. Die [Startkamera](../../native/Tal/ReferenceFarm.cs) steht 14,85 m vom Blickziel entfernt. **Pflanze ansehen** rückt die Pflanze in die Mitte. [Die Nahsicht](../../native/Tal/CameraRig.cs) blendet davorliegende Teile des Gewächshauses vorübergehend aus. Prüfe bei der Tomate den Wasserbedarf am Standort, gib eine Teilmenge und vergleiche dann mit dem vollständigen Bedarf. Für jeden Prozentpunkt Bodenfeuchte gibt es eine gemeinsam genutzte Materialstufe. [Pflanzensignale](../../native/Tal/PlantSignals.cs) steuern die allmähliche Entlastung der Blätter. [Hand und Kanne](../../native/Tal/WaterMotion.cs) zeigen den laufenden Vorgang, während der Kern das Wasser bei Abschluss einmal verbucht.

[Auftreffen und Versickern](../../native/Tal/Infiltration.cs) richten sich nach dem Wasserstrahl. Nach einem Abbruch vor dem Ausgießen bleibt die Bodenreserve erhalten. Auch beim Nachfüllen und Zurückgeben von Wasser folgen Handgriffe, Strahlrichtung und Pegelsäule dem laufenden Auftrag. Die Wasserfläche in der geneigten Kanne bleibt waagerecht. Die [Brause](../../native/Tal/WaterMotion.cs) hat 17 Öffnungen. Strahl, Spritzer und nasse Stelle folgen dem Relief am Auftreffpunkt.

## Modelle, Oberflächen und Licht

**Last je Fruchtzweig.** Die [Obstkrone](../../native/Tal/OrchardTree.cs) teilt sich weiterhin die Geometrie mit anderen Bäumen derselben Wuchsform. Im zweiten UV-Kanal liegen die Nummer des Fruchtansatzes und ein zum Stiel hin wachsender Hebel. Das vierte Feld der Fruchtinstanz ordnet den Stiel demselben Zweig zu. Zwei Vektoren je Baum übertragen die verbleibende Biegung, ohne das gemeinsame Material zu ändern. Sie gilt für Holz, Blätter, Blüten und Schnittflächen. Am Stamm geht der Hebel gegen null. Die [Belastungsdauer](../../native/TalCore/Orchard.cs) bleibt auf sieben Nächte je Ansatz begrenzt. Die [Baumkarte](SPIELTIPPS.md#wie-lese-ich-die-fruchtlast-am-baum) zeigt die Senkung am Stiel in Millimetern.

Bei den veröffentlichten Bildern von [Garden Simulator](https://store.steampowered.com/app/1403310/Garden_Simulator/) fallen die unterschiedlichen Steinkanten, das dichte Gras zwischen den Wegen, klar erkennbare Nutzpflanzen und gestaffelte Baumkulissen auf. Für Bloom & Prosper verbinden wir warmes Holz und helle Stoffbahnen mit glasierter Keramik, Terrakotta und Stauden. Ein direkter visueller Qualitätsvergleich im Spiel steht aus.

- [Möbel und Stauden](../../native/Tal/Joinery.cs) teilen Geometrie und Materialien nach Variante. Jedes Brett an Stuhl und Tisch hat einen festen Ausschnitt der Holztextur. Die fein gemaserte Holzaufnahme und die quer dazu fotografierte Patina laufen längs zum Brett und über seine abgeschrägten Kanten. Beim Drehen und Versetzen bleiben beide Muster am Holz. Licht und Feuchtigkeit wirken weiterhin am jeweiligen Ort. Die beiden Stirnflächen verwenden je einen durchgehenden Anschnitt. Messingstifte verbinden die Lehne mit dem Gestell, Abstandhalter tragen die erhöhten Randlatten. [Tür und Pegel](../../native/Tal/Conservatory.cs) folgen den laufenden Arbeiten und dem tatsächlichen Wasservorrat. Zwei Dachflügel reagieren auf Temperatur, Sonne und Niederschlag. Das Regenwasser läuft an den Auslässen der Rinnen nach.
- Die [Wuchsformen](../../native/Tal/Crops.cs) drehen sich um feste Wurzelpunkte. Die Triebe der Tomate, die Blätter des Kopfsalats und die Kürbisstiele reagieren mit ihren eigenen Gelenken auf Wassermangel. Die Früchte liegen an der Furche oder hängen am Fruchtstand. Erbsen und Bohnen tragen geformte Hülsen. [Tomaten](../../native/Tal/PlantForms.cs) sind an Bambusstäbe gebunden. Kopfsalat hat einen geschichteten Kopf und Kürbisse bilden Ranken und gerippte Früchte.
- Pro offenem Wiesenmeter trägt die [Grasnarbe](../../native/Tal/Sod.cs) 64 Wurzelgruppen mit je zwei bis zehn Trieben. Auch in der niedrigsten Dichte bleiben die beiden ausladenden Basisblätter erhalten. Zwischen gekrümmten Halmen stehen [Klee, Blüten und Samenstände](../../native/Tal/MeadowForms.cs). Steine und Stroh sitzen auf der Furche. Im [Pflaster](../../native/Tal/Lanes.cs) wechseln die Fugen von Reihe zu Reihe. Auf nassem Grund hinterlassen die Schuhe vorübergehend Abdrücke.
- [Kontaktschatten](../../native/Tal/GroundContact.cs) folgen den unteren Modellkanten von Stufen, Kübeln und Fundamenten. Ein gemeinsames Feld wird beim Aufstellen, Versetzen und Entfernen erneuert. Die [Niederschlagsprobe](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests30/Natur/Spiel.txt) prüft 24 Drehungen des Glasdachs.
- [30 CC0-Materialien](../../native/Licenses/Poly-Haven.txt) liefern im Entwicklungsstand 128 Oberflächenkarten, davon 91 in 1K, 32 in 2K und fünf in 4K. Zusätzlich enthält das Paket neun glTF-Modelle mit 28 Bildkarten und drei HDR-Panoramen. Holzeimer und Weidenkorb an der Hüttentür sind neu auf main und noch in keinem veröffentlichten Paket. Die Zuordnung gilt für eigene Höfe, Schaugarten, Markt und Dorf.
- [Licht und Schatten](../../native/Tal/Daylight.cs) reagieren auf Tageszeit und Wetter. Filmische Tonwertkurve, Bewölkung und gestaffelte Sonnenschatten wirken auf die Darstellung. Die Schattenkarte bestimmt die Auflösung, die Lichtqualität die Anzahl der Schattenbereiche.
- Das [Himmelslicht](../../native/Tal/SkyLight.cs) nutzt dieselbe Wolkenverteilung für die direkte Ansicht und die Umgebungsbeleuchtung. [Wasser und Glas](../../native/Tal/WaterLight.cs) spiegeln die Umgebung über eine vereinfachte Höhen- und Farbkarte der Gebäude und Bäume. Der [Morgendunst](../../native/Tal/LensPass.cs) wird über feuchtem Boden dichter. Die Effekte hängen vom Grafikprofil ab. Compatibility bleibt Standard.

## Poly Haven in der Spielwelt

Der [Katalog](../../native/Tal/Haven/Katalog.psv) enthält die Originalquelle, CC0-Lizenz, Auflösungen, Kanäle und Einsatzorte aller 39 Einträge. [Haven](../../native/Tal/Haven.cs) sucht zuerst die genaue Kombination aus Objektart, Material, Zweck und Umgebung. Bei fehlender Spezialregel folgen Zweck, Umgebung und Grundmaterial. Fehlt auch das Grundmaterial, meldet der Client die Kombination. So kann etwa dieselbe Bauform eine Ton- oder Schieferdeckung tragen. Die [Paketprüfung](../../native/TalTests/check_package.py) gleicht Quellen, Importdaten und Windows-Paket ab.

| Bereich | Im Spiel | Noch offen |
|---|---|---|
| Beetpflanzen und Stauden | 20 Blender-Formen für Tomate, Kürbis und Salat, zwei fotografierte Blattoberflächen, vier Aderprofile und gebogene Blätter auf artspezifischen Modellen. Wuchs, Mangel und Krankheit beeinflussen die Erscheinung. | Eigene Blattaufnahmen für jede Art. |
| Bäume | Rinde an Stamm und Ästen, belaubte Kronen und Schatten am Fuß. | Feinere Übergänge an Wurzeln und Schnittflächen. |
| Wiese und Unterwuchs | Grasnarbe mit leafy_grass bis 2K, einzelne Halme, Klee, Mohn, Salbei, Margeriten und vier Farnformen. Die Blüten stehen locker in der Wiese. Mahd und Nachwuchs ändern die sichtbaren Gruppen. Löwenzahn bleibt auch bei geringer Grasdichte auffindbar. | Weitere Wildkräuter nach Standort. |
| Erde, Kompost, Mulch und Sand | Feuchter Auslauf mit mud_forest, Bodenrelief, dunkle Gießstelle, Laub, Humus, Schnittgut und sandiges Ufer. | Eigene Fotosätze für Kompost und Mulch. |
| Stein und Kies | Moosiger Fels, Schotter, Ufersteine und Teichgrund. | Kleine Steine sind teilweise modelliert und eingefärbt. |
| Straßen, Wege und Plätze | Asphalt an der Anlieferung, Kopfsteinpflaster im Dorf, Kies und Platten auf dem Hof. In Entwicklung sind [unregelmäßige Hofplatten](SPIELTIPPS.md#welcher-weg-passt-zu-meinem-hof) mit Moos, Restnässe und Spiegelungen. | Kein dauerhaft ausgefahrener Straßenbelag. Bildabnahme auf Zielhardware offen. |
| Holz und Beete | Holzmaserung mit rough_wood bis 2K, verwitterte Bretter, Schalung, Pfosten und offene Innenkanten zwischen Beeten. | Abnutzung einzelner Zaunfelder. |
| Gebäude | Klinker, Putz, rotes Holz, Stein, gewölbte Ziegel, Schiefer und Metall. Bautag und Feuchte prägen Alterung und Bewuchs. | Keine getrennte Geschichte für jedes Bauteil. |
| Gewächshaus | Metallprofile, bewegliche Tür und Dachflügel. Die eigene Glasberechnung kombiniert Tau, Regen, Innenansicht und Spiegelung. | Brechung und Umgebungsspiegelung bleiben Näherungen. |
| Markt und Innenräume | Beton, Regale, Verpackungsmotive, Spaten, Kisten, Fässer und Kanne. Schutz durch das Hallendach. | Wohnhäuser haben begrenzte Raumtiefe. |
| Möbel und Dekoration | Beschläge, Holz, Markisenstoff, Pflanzkübel und Rankpflanzen. | Weitere Keramik- und Polstervarianten. |
| Fahrzeuge und Maschinen | Metall, Holz und Korrosion an Wagen, Haltern und Pumpen. | Eigene Fahrzeuglacke, Reifen und Anhänger beim Ausbau des Fuhrparks. |
| Werkzeuge | Auslagen und Schlauchhalter aus glTF. Auf main stehen außerdem eine Gießkanne und ein Holzeimer rechts neben der Tür der eigenen Hütte, links ein Weidenkorb mit angelehntem Deckel. Die Arbeitskanne nutzt eigene Geometrie für Griffe, Wasserstand und Brause. | Kontakt aller Griffe in Bewegung sichten. |
| Figuren und Stoffe | Denim an Arbeitskleidung, Handschuhe und abwaschbare Arbeitsspuren. Baumwolle an Schirmen und Markisen. | Gesichter, Haare und Faltenwurf weiter verfeinern. |
| Wasser und Ufer | Gekachelter Grund aus Sand und Kies, Uferbewuchs, Trübung, Wellen, Eis und Spiegellicht. | Dynamische Strömung und vollständige Unterwasseroptik. |
| Ferne und Himmel | Luftaufnahme für entfernten Bewuchs. Drei HDR-Panoramen folgen Sonnenstand und Wetter. | Übergänge im Fernbereich auf weiteren Geräten prüfen. |

Die [Modelle](../../native/Tal/HavenModels.cs) werden über ihre Begrenzungen am Aufstandspunkt ausgerichtet. Regalplätze, Begehbarkeit, Besitz, Preise und Bedienung bleiben beim jeweiligen Spielobjekt. Farne und Wiesenblüten wachsen auf freien Flächen. Sie reservieren keine Bauplätze. Die gelben Löwenzahnrosetten nutzen ein gemeinsames Modell mit einer einfacheren Fernansicht. Die Vegetationskarte und die Aktion zum Pflücken verwenden dieselben Fundorte. Ein Verkaufsobjekt und sein animiertes Arbeitsmodell können unterschiedliche Geometrien nutzen.

Farbe, Normalen und Rauheit bilden den Grundsatz. Verdeckung und Höhe ergänzen geeignete Flächen. Das Feinrelief der Erde nutzt tiefenabhängigen UV-Versatz und Eigenverschattung. Beetkanten, Furchen, Steine, Dachpfannen und Blätter erhalten räumliche Konturen. Versetzte Muster, lokale Masken, gedrehte Flächen und Bewuchs brechen die Wiederholung. Eine flächendeckende geometrische Verschiebung der Oberflächen ist nicht aktiv.

Mipmaps und GPU-Kompression gehören zum Import. Hochauflösende Paare für Rinde, Wiese und Boden werden im Hintergrund geladen. Auf integrierter Grafik und CPU-Geräten schalten Rinde und Wiese erst mit Texturstufe 3 um. Der Beetboden übernimmt alle fünf 4K-Karten gemeinsam, sobald Texturen und Details mindestens Stufe 3 erreichen und der vollständige Satz vorliegt. Bei Rücknahme wechseln die gemeinsam verwendeten Materialien auf die Grundkarten. Offene Ladeaufträge dürfen danach keine veralteten Karten einblenden. Ohne BPTC bleibt der berechnete Himmel erhalten. Für 8K-Karten fehlt bislang ein belegter Vorteil in der Spielkamera. Auch Himmel in 4K statt 2K änderten bei 1080p in Ultra+ an Glas und Pfützen nur 0,06 % der Bildpunkte um höchstens 3 von 255 Stufen, bei 32 MiB mehr Grafikspeicher. Sie bleiben deshalb aus.

### Beetboden aus Fotografien

Für [farm_soil von Amal Kumar](https://polyhaven.com/a/farm_soil) liegen Farbe und OpenGL-Normalen in 1K, 2K und 4K vor. Rauheit, Höhe und Umgebungsverdeckung gibt es in 1K und 4K. Der [Katalog](../../native/Tal/Haven/Katalog.psv) und die [CC0-Angaben](../../native/Licenses/Poly-Haven.txt) benennen die Quelle. Die Karten werden mit dem Spiel ausgeliefert. Im Spiel ist kein Download nötig.

| Auswahl | Gebundene Texturen auf dem Beet |
|---|---|
| Texturen unter Stufe 2 | Alle fünf Kanäle in 1K |
| Ab Texturstufe 2, solange Texturen oder Details unter Stufe 3 liegen | Farbe und Normalen in 2K, die übrigen Kanäle in 1K |
| Texturen und Details ab Stufe 3 | Alle fünf Kanäle in 4K, das 2K-Paar bleibt für schnelle Wechsel verfügbar |

Der Linux-Import erzeugt für die fünf S3TC-Karten einschließlich Mipmaps insgesamt rund 64 MiB. Davon entfallen rund 53,3 MiB auf die vier ergänzten Karten. Das sind Größen der importierten Texturdaten. Der tatsächliche Spitzenverbrauch an Grafikspeicher hängt von Gerät, Treiber und weiteren geladenen Materialien ab. Eine Verdoppelung beider Achsen auf 8K würde bei gleicher Kompression rund 256 MiB für diesen Satz beanspruchen. Der Bildgewinn bei gleichem Kamerastand auf der Zielhardware bleibt zu messen.

**Umgegrabene Erde auf main.** Ein unbestelltes, frei gemaltes Beet liegt grob umgegraben. [Schollen](../../native/Tal/FreeBeds.cs) von etwa 2 bis 8 cm Breite stehen mit dunklem Fuß und hellerer Kuppe auf der Krume, rund 400 je Quadratmeter. Nach der Aussaat liegen dort feine Krümel und einzelne Steinchen. Am Flachbeet ist die Flanke zum Gras zum Fuß hin dunkler, wie eine frisch abgestochene Kante. Schollen und Krümel stehen auf den tatsächlichen Dreiecken der Krume und nutzen deren Material, die Feuchteanzeige färbt beide. Bei gleicher Startkamera in 17 m Abstand wurde die Beetmitte im Bild rund 23 % dunkler und so körnig wie die Wiese daneben. Hochbeete und Beete mit Brettrand tragen dieselben Schollen. Dort messen sie den Abstand zur Innenseite der Bretter, weil Bretter und Pfosten bis zu 4,4 cm in den Umriss ragen. Beete im 2-×-2-m-Raster behalten ihre bisherige Oberfläche. Die Sichtprüfung auf einer Grafikkarte unter Windows steht aus.

## Eigene Messung

**Menü → Grafik und Leistung** wechselt die Voreinstellung sofort. Die rechte Schaltfläche jedes Felds setzt nur diesen Wert zurück. Das Profil lässt sich ganz zurücksetzen. Der Zusatz „angepasst“ kennzeichnet Abweichungen. Die Einstellungen liegen lokal in Grafik.cfg außerhalb der Spielstände. F11 wechselt den Fenstermodus.

**Wie weit siehst du Gras und Schatten?** Die Spalte „Wiese“ zeigt, wie viele Grasbüschel pro Sektor sichtbar sind und wie weit die Wiese reicht. „Schatten“ nennt die Kantenlänge der Schattenkarte in Pixeln und die Schattenweite.

| Profil | Wiese | Schatten |
|---|---:|---:|
| Niedrig | 13 % · 26 m | 1.024 · 38 m |
| Mittel | 46 % · 40 m | 2.048 · 72 m |
| Hoch | 75 % · 52 m | 4.096 · 105 m |
| Sehr hoch | 75 % · 52 m | 4.096 · 105 m |
| Ultra | 100 % · 68 m | 8.192 · 145 m |
| Ultra+ | 100 % · 68 m | 8.192 · 145 m |

**Wie fein ist das Bild?** Die Wasserstufen heißen wie im Grafikmenü. Die letzte Spalte zeigt die 3D-Auflösung und die Kantenglättung (MSAA).

| Profil | Wasser | 3D · MSAA |
|---|---|---:|
| Niedrig | Ruhig | 85 % · Aus |
| Mittel | Wellen | 100 % · 2× |
| Hoch | Regenringe | 100 % · 2× |
| Sehr hoch | Feinwellen | 100 % · 4× |
| Ultra | Feinwellen | 100 % · 4× |
| Ultra+ | Feinwellen | 100 % unter Compatibility, 120 % unter Vulkan · 4× |

Die Dichte ist ein Budget nach den Geländemasken. Die konkreten Werte sind einstellbare Ausgangspunkte. Die Richtung der Schatten folgt der Uhr. Am Abend sinkt die direkte Lichtenergie. Wolken dämpfen das Licht. Die Beetoberfläche unterscheidet 101 Feuchtestufen. Der letzte Gießfleck trocknet mit der Spielzeit ab. Der Kern bilanziert auch Zentiliter. Die artspezifische Gießentscheidung bleibt unabhängig von Farbe und Rauheit. Flächen für Wege und Bauten verdrängen dekorative Grasbüschel. Ufersteine, Wellen und flache Zonen liegen an der tatsächlichen Uferkontur. Die Tiefenwirkung ist eine Annäherung. Die Spiegelung des gesamten Dorfes wird nicht berechnet.

**F3** aktiviert oder beendet die Aufzeichnung. Mit **F7** speicherst du die jüngsten bis zu 600 Bildzeiten im lokalen Ordner „Messungen“. Öffne den Ordner über das Grafikmenü. Die sechs wichtigsten Livewerte sind Bildrate, aktuelle und mittlere Bildzeit, langsames Prozent, Renderaufrufe und belegter Prozessspeicher. Die JSON-Datei enthält zudem Kamera, Wetter, Uhrzeit, Einstellungen, Primitiven- und Ressourcenzähler. Ein Renderobjekt kann viele Instanzen enthalten. Die Besuchszahl des Dorfes lässt sich daraus nicht ableiten. GPU-Last und VRAM bleiben ohne verlässlichen Zähler leer.

Bei einem Profilwechsel beginnt die Probe neu. Für eine manuelle Vergleichsprobe nach dem Wechsel F3 aus- und einschalten und das Menü schließen. Bei geöffnetem Menü misst der laufende Zähler auch dessen Bildaufbau. Der Tiefwert ist 1.000 geteilt durch den Mittelwert der langsamsten aufgerundeten 1 % der Bilder und erscheint erst ab 100 Bildern.

## Reproduzierbarer Vergleich

Die mitgelieferte **Bildvergleich.ps1** startet standardmäßig Mittel und Hoch in getrennten Prozessen mit 1920 × 1080 und deaktivierter VSync. Auf Wunsch alle sechs über `./Bildvergleich.ps1 -Profile Niedrig,Mittel,Hoch,'Sehr hoch',Ultra,'Ultra+'`. Die sechs Prüfstände werden je 100 Bilder ohne feste Bildrate vermessen. Das Skript nutzt einen neuen Ordner unter Dokumente, prüft Profil, Auflösung, Renderverfahren, Kamerapose und Spieldaten und speichert JSON und CSV. Die regulären Läufe erstellen keine Bilddateien. Kein Hochladen. Im Entwicklungsstand schaltet die Messung zuerst auf ein randloses Fenster und prüft die tatsächliche Größe. So belegt die Windows-Titelleiste keine Messfläche mehr. Eine isolierte Windows-Probe mit Mittel und Hoch lieferte zwölf CSV-Zeilen. Ein abweichender Renderer wird abgewiesen. Das normale Spiel behält Compatibility.

Bei der [automatischen Prüfung](../../native/Tools/bildvergleich.py) vergleichen wir Spielzustand, Kameraposition und Messbedingungen. Der Kurzlauf umfasst je sechs Aufwärmbilder und zwölf gemessene Bildzeiten. Die Wechselprobe beobachtet Speicher, Knoten und Ressourcen über vier Runden mit je sechs Orten. [Ergebnisse und Grenzen](TESTING.md)

## Werkzeuggriffe in der Nahansicht

Im Entwicklungsstand folgen die Finger der Achse des Stiels, des Kannenbügels oder des jeweiligen Scherenschenkels. Die Handwurzel verbindet den gedrehten Handschuh mit dem gebeugten Unterarm. Die beiden Seiten des Mähwerkzeugs haben unterschiedlich dicke Griffe.

`--tal-check --tal-werk` umfasst die Nahansicht bei der Arbeit und einen Test beider Schulterbreiten in zehn Tätigkeiten. Die Prüfung vergleicht die Ausrichtung beider Handkanten mit dem Werkzeug, die Dreiecke der Handschuhe mit dem Griffquerschnitt und den Winkel am Ellbogen. Die persönliche Sichtprüfung aus wechselnden Blickrichtungen bleibt offen.

## Schritte an Böschungen

Im Entwicklungsstand folgen die Steigung und der seitliche Halt des Schuhs dem Gelände. In der Nähe prüft das Spiel an Kanten beide gedrehten Ränder von Sohle und Absatz. Die Hüfte senkt sich nur so weit, wie es für den Kontakt am Knöchel nötig ist. Das Gewicht im Fachmarkt, der Füllstand der Kanne und die Auslastung von Korb oder Karre bestimmen die jeweilige Haltung. Die Simulation der Gehzeit bleibt unverändert.

Die Probe `--tal-check --tal-werk` schüttet ein Plateau auf, füllt die Kanne und lädt den Hof erneut. Auf der Böschung misst sie das Schuhnetz gegen die Bodenhöhe und die Lage des Unterschenkels zum Knöchel. Sie prüft acht Richtungen im freien Gang und mit Kanne, kleinem Korb, großem Korb und Schubkarre. Die persönliche Sichtprobe auf weiteren Wegübergängen bleibt offen.

**Reifenspur in Entwicklung** · Das Kontaktfeld der Wiese erhält den Aufstandspunkt aus der Achse des gedrehten Schubkarrenrads. Die Hoffigur und das Personal nutzen dasselbe Feld. Bei der Ernte zählt die Zahl der belegten Plätze, bei abgeholten Packungen ihr tatsächliches Gewicht auf dieser Fahrt. Das leere Rad drückt mit 64 Prozent des Darstellungsmaximums auf die Halme, die mit 65 kg beladene Karre mit 100 Prozent. Diese Näherung verändert weder Boden noch Ertrag. In der Pause bleibt die Spur stehen. Die Probe `--tal-check --tal-ernte` vergleicht die Druckwerte unter dem sichtbaren Rad in acht Richtungen, beim Ausweichen am Haus und beim Aufrichten der Halme. Sie vergleicht außerdem zwölf Saatportionen mit zwölf Kompostbeuteln und lädt einen auf zwei Fahrten verteilten Einkauf unterwegs erneut.

**Zweige in Entwicklung** · Bei [Wildgehölzen](../../native/Tal/WildGrowth.cs) hängen Blätter und Holz am selben Ansatz. Jeder der fünf oder sieben Seitenzweige reagiert auf die Meterzelle an seiner Spitze. Die Berührung klingt mit der Spur in der Wiese ab. Über 1,85 m bleiben die Äste bei einem Durchgang ruhig. Eine feste Wand im Luftmodell lenkt die betroffenen Zweige bis zum Abbau aus. Das Modell stellt den Kontakt in 16 Winkelstufen dar. Der Stamm bleibt fest. Die Bewegung hat keine Folgen für Wachstum, Wegfindung oder Ertrag.

Mit `--tal-check --tal-zweige` prüfst du die Wildhecke einzeln. Dieselbe Probe läuft unter `--tal-check --tal-ernte`. Für den Bildvergleich stehen bei eingeschalteter Ansicht die Diagnoseziele `zweige-frei`, `zweige-druck` und `zweige-wand` bereit.

## Fotofokus und Kameraschwenk

Im Entwicklungsstand misst die Kamera den Abstand zum Ziel erst nach der Ausweichbewegung über Gelände und Dächern. Die Fotoansicht verwendet ihn für die Hintergrundunschärfe. Bei einem harten Richtungswechsel, über 100 ms Bildabstand und in der Fotoansicht setzt die Bewegungsunschärfe aus.

`--tal-check --tal-objektiv` prüft das Material bei einer Dachquerung, Zoom mit Mausrad und Touchpad, F10, ruhigem Schwenk und Kameraschnitt. Für die Bildprobe mit `--tal-view --tal-diagnose=dachfokus --tal-diagnose=objektiv-neutral` denselben Dachausschnitt mit und ohne Fotofokus vergleichen. Sichtprüfung und Messung auf einer Windows-Grafikkarte bleiben offen.

## Rendererentscheidung

Compatibility bleibt die Voreinstellung. Bei einer 3D-Auflösung ungleich 100 % verzichtet der Farbpass unter OpenGL auf die Tiefenkopie. Zusätzliche Kontaktschatten, lokale Lichtstrahlen und Tiefenschärfe benötigen dort 100 %. Sonnenlicht, Schattenkarten, Nebel und Tonwerte bleiben aktiv. Fenster nutzen in Compatibility eine kleine Lichtquelle an der Brüstung. [Forward+](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests30/Natur/Forward.txt) und [Vulkan Mobile](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests30/Natur/Mobile.txt) nutzen gerichtete Lichtkegel. Der optionale Start über **Forward-Plus.cmd** ermöglicht zusätzlich indirektes Licht, Spiegelungen im Bildraum und räumlichen Nebel je nach Einstellung.

**Ausbau von Ultra+** · Das vorhandene Profil darf die Anforderungen für zusätzliche Sichtweite, Pflanzen, Schatten, Materialauflösung und Reflexionen erhöhen. Vor einer Empfehlung auf dem Zielgerät dieselben Wege mit gleichen Spielständen, Auflösungen und Kameras fahren. Bildzeiten, Spitzenwerte von RAM und VRAM sowie sichtbaren Gewinn mit und ohne parallele lokale KI vergleichen. Der Wechsel zurück zu einer niedrigeren Stufe muss ohne Verlust von Pflanzen, Wegen, Simulationstiefe oder Aufträgen möglich bleiben. Die Reaktionszeit des Modells allein misst keine Grafikleistung.

Für die Abnahme auf dem Lenovo Legion 5 82JU mit Ryzen 5 5600H, RTX 3060 Laptop 6 GB, 16 GB RAM und Windows 11 sind 60 FPS im normalen Betrieb und 30 FPS im Lastfall Ziele. 120 Hz ist die Bildwiederholrate des Monitors. Auf der geplanten RTX 5080 mit 16 GB VRAM zusätzlich Speicherreserven mit und ohne lokales Modell prüfen. Die [ersten Messungen auf dem Legion](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.30.md#grafik-und-leistung) liefen außerhalb des sichtbaren Desktops. Große Szenarien, aktive Animationen, Threadlaufzeiten, Eingabelatenzen und die zweite Grafikkarte bleiben offen.

