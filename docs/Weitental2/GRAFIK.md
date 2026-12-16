# Schaugarten und Leistungsmessung

[Spielanleitung](SPIELTIPPS.md#den-sommergarten-erkunden) · [Grafikprofile](../../native/Tal/VisualSettings.cs) · [Aktueller Prüfstand](TESTING.md) · [Offene Prüfaufträge](../Hofgarten/Qualitaet.psv)

## Spielstand und Vergleichsszene

Bei **Neues Spiel** beginnst du mit 576 m², einer einfachen Unterkunft, Brunnen, Handwerkzeug, vier Radieschen- und zwei Möhrensamen sowie 32 €. Der [Sommergarten](../../native/Tal/Schaugarten.bloomtal) ist ein eigener Hof. Er wurde mit regulären Aufträgen, Ernteverkäufen und Pflege in Welt 263 erspielt. **F2 → Schaugarten testen** speichert den bisherigen Hof und verlangt einen freien Platz. Bei einem Schreibfehler bleibt der Wechsel gesperrt.

[ShowGarden](../../native/TalTests/ShowGarden.cs) entwickelt den Garten von Tag 38 bis zum Sommer weiter. [VisualBenchmark](../../native/Tal/VisualBenchmark.cs) verwendet für wiederholbare Messungen weiterhin die kleinere Referenzanlage. Wetter, Blick und Uhrzeit sind dort fest vorgegeben. Die gesonderte Sommerprobe lädt den mitgelieferten Spielstand.

Im Entwicklungsstand öffnet sich die Kamera über dem nassen Freiland und dem trockenen Gewächshaus. Die [Startkamera](../../native/Tal/ReferenceFarm.cs) steht 14,85 m vom Blickziel entfernt. **Pflanze ansehen** rückt die Pflanze in die Mitte. [Die Nahsicht](../../native/Tal/CameraRig.cs) blendet davorliegende Teile des Gewächshauses vorübergehend aus. Prüfe bei der Tomate den Wasserbedarf am Standort, gib eine Teilmenge und vergleiche dann mit dem vollständigen Bedarf. Für jeden Prozentpunkt Bodenfeuchte gibt es eine gemeinsam genutzte Materialstufe. [Pflanzensignale](../../native/Tal/PlantSignals.cs) steuern die allmähliche Entlastung der Blätter. [Hand und Kanne](../../native/Tal/WaterMotion.cs) zeigen den laufenden Vorgang, während der Kern das Wasser bei Abschluss einmal verbucht.

[Auftreffen und Versickern](../../native/Tal/Infiltration.cs) richten sich nach dem Wasserstrahl. Nach einem Abbruch vor dem Ausgießen bleibt die Bodenreserve erhalten. Auch beim Nachfüllen und Zurückgeben von Wasser folgen Handgriffe, Strahlrichtung und Pegelsäule dem laufenden Auftrag. Die Wasserfläche in der geneigten Kanne bleibt waagerecht. Die [Brause](../../native/Tal/WaterMotion.cs) hat 17 Öffnungen. Strahl, Spritzer und nasse Stelle folgen dem Relief am Auftreffpunkt.

## Modelle, Oberflächen und Licht

Bei den veröffentlichten Bildern von [Garden Simulator](https://store.steampowered.com/app/1403310/Garden_Simulator/) fallen die unterschiedlichen Steinkanten, das dichte Gras zwischen den Wegen, klar erkennbare Nutzpflanzen und gestaffelte Baumkulissen auf. Für Bloom & Prosper verbinden wir warmes Holz und helle Stoffbahnen mit glasierter Keramik, Terrakotta und Stauden. Ein direkter visueller Qualitätsvergleich im Spiel steht aus.

- [Möbel und Stauden](../../native/Tal/Joinery.cs) teilen Geometrie und Materialien nach Variante. [Tür und Pegel](../../native/Tal/Conservatory.cs) folgen den laufenden Arbeiten und dem tatsächlichen Wasservorrat. Zwei Dachflügel reagieren auf Temperatur, Sonne und Niederschlag. Das Regenwasser läuft an den Auslässen der Rinnen nach.
- Die [Wuchsformen](../../native/Tal/Crops.cs) drehen sich um feste Wurzelpunkte. Die Triebe der Tomate, die Blätter des Kopfsalats und die Kürbisstiele reagieren mit ihren eigenen Gelenken auf Wassermangel. Die Früchte liegen an der Furche oder hängen am Fruchtstand. Erbsen und Bohnen tragen geformte Hülsen. [Tomaten](../../native/Tal/PlantForms.cs) sind an Bambusstäbe gebunden. Kopfsalat hat einen geschichteten Kopf und Kürbisse bilden Ranken und gerippte Früchte.
- Zwischen gekrümmten Halmen stehen [Klee, Blüten und Samenstände](../../native/Tal/MeadowForms.cs). Steine und Stroh sitzen auf der Furche. Im [Pflaster](../../native/Tal/Lanes.cs) wechseln die Fugen von Reihe zu Reihe. Auf nassem Grund hinterlassen die Schuhe vorübergehend Abdrücke.
- [Kontaktschatten](../../native/Tal/GroundContact.cs) folgen den unteren Modellkanten von Stufen, Kübeln und Fundamenten. Ein gemeinsames Feld wird beim Aufstellen, Versetzen und Entfernen erneuert. Die [Niederschlagsprobe](Tests30/Blick/Spiel.txt) prüft 24 Drehungen des Glasdachs.
- [Zehn CC0-Materialien](../../native/Licenses/Poly-Haven.txt) liefern 32 Karten, davon vier mit 2.048 und 28 mit 1.024 Pixeln Kantenlänge. [Materialbibliothek](../../native/Tal/SurfaceSet.cs) und Importprüfung verwenden die Quelldateien im [Projekt](../../native/Tal/Surfaces).
- [Licht und Schatten](../../native/Tal/Daylight.cs) reagieren auf Tageszeit und Wetter. Filmische Tonwertkurve, Bewölkung und gestaffelte Sonnenschatten wirken auf die Darstellung. Die Schattenkarte bestimmt die Auflösung, die Lichtqualität die Anzahl der Schattenbereiche.
- Das [Himmelslicht](../../native/Tal/SkyLight.cs) nutzt dieselbe Wolkenverteilung für die direkte Ansicht und die Umgebungsbeleuchtung. [Wasser und Glas](../../native/Tal/WaterLight.cs) spiegeln die Umgebung über eine vereinfachte Höhen- und Farbkarte der Gebäude und Bäume. Der [Morgendunst](../../native/Tal/LensPass.cs) wird über feuchtem Boden dichter. Die Effekte hängen vom Grafikprofil ab. Compatibility bleibt Standard.

## Eigene Messung

**Menü → Grafik und Leistung** wechselt die Voreinstellung sofort. Die rechte Schaltfläche jedes Felds setzt nur diesen Wert zurück. Das Profil lässt sich ganz zurücksetzen. Der Zusatz „angepasst“ kennzeichnet Abweichungen. Die Einstellungen liegen lokal in Grafik.cfg außerhalb der Spielstände. F11 wechselt den Fenstermodus.

**Wie weit siehst du Gras und Schatten?** Die Spalte „Wiese“ zeigt, wie viele Grasbüschel pro Sektor sichtbar sind und wie weit die Wiese reicht. „Schatten“ nennt die Kantenlänge der Schattenkarte in Pixeln und die Schattenweite.

| Profil | Wiese | Schatten |
|---|---:|---:|
| Niedrig | 13 % · 26 m | 1.024 · 38 m |
| Mittel | 46 % · 40 m | 2.048 · 72 m |
| Hoch | 75 % · 52 m | 4.096 · 105 m |
| Ultra | 100 % · 68 m | 8.192 · 145 m |

**Wie fein ist das Bild?** Die Wasserstufen heißen wie im Grafikmenü. Die letzte Spalte zeigt die 3D-Auflösung und die Kantenglättung (MSAA).

| Profil | Wasser | 3D · MSAA |
|---|---|---:|
| Niedrig | Ruhig | 85 % · Aus |
| Mittel | Wellen | 100 % · 2× |
| Hoch | Regenringe | 100 % · 2× |
| Ultra | Feinwellen | 100 % · 4× |

Die Dichte ist ein Budget nach den Geländemasken. Die konkreten Werte sind einstellbare Ausgangspunkte. Die Richtung der Schatten folgt der Uhr. Am Abend sinkt die direkte Lichtenergie. Wolken dämpfen das Licht. Die Erde nutzt elf Stufen aus dem Feuchtezustand des Beets. Die artspezifische Gießentscheidung bleibt unabhängig von Farbe und Rauheit. Flächen für Wege und Bauten verdrängen dekorative Grasbüschel. Ufersteine, Wellen und flache Zonen liegen an der tatsächlichen Uferkontur. Die Tiefenwirkung ist eine Annäherung. Die Spiegelung des gesamten Dorfes wird nicht berechnet.

**F3** aktiviert oder beendet die Aufzeichnung. Mit **F7** speicherst du die jüngsten bis zu 600 Bildzeiten im lokalen Ordner „Messungen“. Öffne den Ordner über das Grafikmenü. Die sechs wichtigsten Livewerte sind Bildrate, aktuelle und mittlere Bildzeit, langsames Prozent, Renderaufrufe und belegter Prozessspeicher. Die JSON-Datei enthält zudem Kamera, Wetter, Uhrzeit, Einstellungen, Primitiven- und Ressourcenzähler. Ein Renderobjekt kann viele Instanzen enthalten. Die Besuchszahl des Dorfes lässt sich daraus nicht ableiten. GPU-Last und VRAM bleiben ohne verlässlichen Zähler leer.

Bei einem Profilwechsel beginnt die Probe neu. Für eine manuelle Vergleichsprobe nach dem Wechsel F3 aus- und einschalten und das Menü schließen. Bei geöffnetem Menü misst der laufende Zähler auch dessen Bildaufbau. Der Tiefwert ist 1.000 geteilt durch den Mittelwert der langsamsten aufgerundeten 1 % der Bilder und erscheint erst ab 100 Bildern.

## Reproduzierbarer Vergleich

Die mitgelieferte **Bildvergleich.ps1** startet standardmäßig Mittel und Hoch in getrennten Prozessen mit 1920 × 1080 und deaktivierter VSync. Auf Wunsch alle vier über `./Bildvergleich.ps1 -Profile Niedrig,Mittel,Hoch,Ultra`. Die sechs Prüfstände werden je 100 Bilder ohne feste Bildrate vermessen. Das Skript nutzt einen neuen Ordner unter Dokumente, prüft Profil, Auflösung, Renderverfahren, Kamerapose und Spieldaten und speichert JSON und CSV. Die regulären Läufe erstellen keine Bilddateien. Kein Hochladen. Im Entwicklungsstand schaltet die Messung zuerst auf ein randloses Fenster und prüft die tatsächliche Größe. So belegt die Windows-Titelleiste keine Messfläche mehr. Eine isolierte Windows-Probe mit Mittel und Hoch lieferte zwölf CSV-Zeilen. Ein abweichender Renderer wird abgewiesen. Das normale Spiel behält Compatibility.

Bei der [automatischen Prüfung](../../native/Tools/bildvergleich.py) vergleichen wir Spielzustand, Kameraposition und Messbedingungen. Der Kurzlauf umfasst je sechs Aufwärmbilder und zwölf gemessene Bildzeiten. Die Wechselprobe beobachtet Speicher, Knoten und Ressourcen über vier Runden mit je sechs Orten. [Ergebnisse und Grenzen](TESTING.md)

## Rendererentscheidung

Compatibility bleibt die Voreinstellung. Im [früheren Windows-Detailtest](Tests30/Messung/Renderpfade.txt) endete Forward+ zweimal regulär. Mobile blieb nach der letzten Ansicht offen. Die [aktuelle Mobile-Probe](Tests30/Blick/Mobile.txt) erreichte die letzte Ansicht. Das Beenden blieb beim ersten Start hängen, bei zwei weiteren Versuchen lief es durch. Für die [Bildzeiten](Tests30/Blick/Paar.txt) lief die entpackte EXE mit Compatibility. Die kurzen Läufe erlauben keine Aussage über längere Sitzungen. [Renderverfahren in Godot 4.5](https://docs.godotengine.org/en/4.5/tutorials/rendering/renderers.html) unterscheiden sich bei Effekten und Hardwareanforderungen. Kontaktverdunkelung und Uferspiegelung sind eigene Näherungen.

Für die Abnahme auf dem Lenovo Legion 5 82JU mit Ryzen 5 5600H, RTX 3060 Laptop 6 GB, 16 GB RAM und Windows 11 sind 60 FPS im normalen Betrieb und 30 FPS im Lastfall Ziele. 120 Hz ist die Bildwiederholrate des Monitors. Auf der geplanten RTX 5080 mit 16 GB VRAM zusätzlich Speicherreserven mit und ohne lokales Modell prüfen. Die [ersten Messungen auf dem Legion](TESTING.md#grafik-und-leistung) liefen außerhalb des sichtbaren Desktops. Große Szenarien, aktive Animationen, Threadlaufzeiten, Eingabelatenzen und die zweite Grafikkarte bleiben offen.

