# Modernisierung auf Godot 4.8 und .NET 10

[Projektstand](../../PROJECT_STATUS.md) · [Prioritäten](../../ROADMAP.md) · [Windows-Build](../../BUILD_WINDOWS.md) · [Prüfwege](../../TESTING.md)

**In Arbeit auf einem eigenen Zweig, noch nicht in main.** Stand 17. Dezember 2026, 23:20 Uhr UTC: Paket M1 (Werkzeugkette), der erste Teil von M2 (Import), eine Fehlerbehebung für 4.8 und der erste Schritt von M11 (NuGetAudit) sind auf dem Zweig umgesetzt. Der volle Prüflauf unter Godot 4.8 ist grün, siehe [Stand der Umsetzung](#stand-der-umsetzung). Diese Seite hält Zielstand, Ausgangsmessung, Abdeckung und Arbeitspakete der Engine-Modernisierung fest, damit jede Folgesitzung ohne Chatverlauf weiterarbeiten kann. Auftrag der Projektleitung, 17. Dezember 2026 („Vollständige Aktualisierung des gesamten aktiven Projekts“). Umgesetzte Pakete wandern als Teilfunktionen in die [Registerquellen](../Hofgarten/Funktionen.psv) unter BP-118 (Windows-Ausgabe) und BP-113 (Bloom Engine). Diese Seite ist der Arbeitsplan, kein zweites Register.

- [Zielstand](#zielstand)
- [Ausgangsmessung](#ausgangsmessung)
- [Abdeckung der aktiven Bestandteile](#abdeckung-der-aktiven-bestandteile)
- [Was die Migration im Spiel verändert](#was-die-migration-im-spiel-verändert)
- [Neue Engine-Möglichkeiten](#neue-engine-möglichkeiten)
- [Stand der Umsetzung](#stand-der-umsetzung)
- [Grafik auf Zielbild-Niveau](#grafik-auf-zielbild-niveau)
- [Technische Infrastruktur und Abhängigkeiten](#technische-infrastruktur-und-abhängigkeiten)
- [Arbeitspakete](#arbeitspakete)
- [Grenzen der Cloud-Umgebung](#grenzen-der-cloud-umgebung)
- [Wiedereinstieg](#wiedereinstieg)

## Zielstand

Geprüft am 17. Dezember 2026 an den offiziellen Quellen.

| Baustein | Ausgangsstand | Zielstand | Beleg |
|---|---|---|---|
| Godot .NET | 4.5.1-stable | **4.8-stable** (veröffentlicht 10. Dezember 2026). Eine Patchversion 4.8.x gibt es noch nicht. Letzte Patches der Zwischenlinien: 4.5.2, 4.6.3, 4.7.2. | Tags `4.8-stable` und Vorgänger im Repository godotengine/godot |
| Godot.NET.Sdk | 4.5.1 | **4.8.0** (stabil, keine Vorabversion) | NuGet `godot.net.sdk` |
| .NET | 8 (Cloud-SDK 8.0.134) | **10** (Pflicht ab Godot 4.8, GH-123738) | [Migrationsanleitung 4.7 → 4.8](https://docs.godotengine.org/en/stable/tutorials/migrating/upgrading_to_godot_4.8.html), Abschnitt .NET/C# |
| C# | 12 (`LangVersion` in native/Directory.Build.props) | 14 | mit .NET 10 SDK |
| Exportvorlagen | 4.5.1.stable.mono | 4.8.stable.mono | Release-Dateien `Godot_v4.8-stable_mono_*` |
| Visual Studio (nur für Bearbeitung unter Windows) | 2022 | 2026 | Migrationsanleitung 4.7 → 4.8 |

Kumulativ gelten die offiziellen Anleitungen [4.5 → 4.6](https://docs.godotengine.org/en/stable/tutorials/migrating/upgrading_to_godot_4.6.html), [4.6 → 4.7](https://docs.godotengine.org/en/stable/tutorials/migrating/upgrading_to_godot_4.7.html) und [4.7 → 4.8](https://docs.godotengine.org/en/stable/tutorials/migrating/upgrading_to_godot_4.8.html).

## Ausgangsmessung

Ausgangsstand: main `61e512b` (Ressourcenregister, PR 93), Linux-Cloud mit 4 Kernen, 15 GB RAM, ohne Grafikkarte. Die Zahlen sind Einzelmessungen derselben Umgebung und dienen dem Vorher-Nachher-Vergleich, nicht als Leistungsangabe für Spielerrechner.

| Messung | Godot 4.5.1, .NET 8 | Probe mit Godot 4.8, .NET 10 |
|---|---|---|
| Kernlauf `Tal.Tests` | 289 OK, Exit 0; Übersetzung 21 s, Lauf 162 s (gleichzeitig mit anderen Läufen) | Kern und TalCore übersetzen mit net10.0 fehlerfrei; voller Lauf folgt mit Paket M1 |
| Übersetzung `native/Tal` | 33 s, fehlerfrei | 0 Fehler, 1 veraltete API (`SpinBox.Suffix` → `SpinBox.Format`, native/Tal/Controls.cs:228), 33 s |
| Import des Projekts | 89 s, ohne Fehler | 101 s, ohne Fehler |
| Clientproben `--tal-check` | 184 OK, Exit 0, 155 s | 184 OK, Exit 0, 136 s; alle 184 Zeilen wortgleich mit 4.5.1, keine Fehler oder Warnungen im Protokoll |

Noch nicht gemessen, weil die Cloud keine Grafikkarte hat: GPU-Framezeiten, FPS-Verteilung und 1 %-Low, Grafikspeicher, Draw Calls mit echtem Treiber, Forward+ (lavapipe liefert kein brauchbares Bild) und der Start der Windows-EXE (Wine stürzt ab). Diese Werte entstehen im Windows-Workflow und auf dem lokalen Rechner (laut GRAFIK.md Legion 5 mit RTX 3060 Laptop). Vergleichsszene für Bilder bleibt der Schaugarten an Tag 74 um 07:38 (siehe [Grafik](GRAFIK.md)).

## Abdeckung der aktiven Bestandteile

Status: offen, in Arbeit, umgesetzt, blockiert, nicht anwendbar. Ein Bestandteil gilt erst mit Prüfbeleg als umgesetzt.

| Bestandteil | Pfad | Ausgangsstand | Zielstand und Änderung | Prüfung | Status |
|---|---|---|---|---|---|
| Spielprojekt 3D | native/Tal (BloomAndProsper.csproj, project.godot, export_presets.cfg) | Godot.NET.Sdk/4.5.1, net8.0, Funktionsliste „4.5“ | Godot.NET.Sdk/4.8.0, net10.0, „4.8“, Import und Szenenformat neu | `einzelnachweis.sh` (Kern, Client, Hilfeziele) | in Arbeit: SDK, Framework und Import umgestellt, Szenenformat offen |
| Gemeinsame Einstellungen | native/Directory.Build.props | net8.0, C# 12 | net10.0, C# 14; Source-Link-Sperre wegen SHA-256 neu bewerten | alle Projekte bauen | umgestellt; Source-Link-Sperre bleibt bis M11 |
| Feste SDK-Wahl | global.json (fehlt bisher) | keine | SDK 10.0.100 mit `rollForward: latestFeature` im Wurzelverzeichnis | `dotnet --version` in jedem Lauf | umgesetzt |
| Spielkerne | native/Core, native/TalCore | net8.0 | net10.0, keine Regeländerung | Kernlauf | umgestellt |
| Tests | native/TalTests, native/Checks | net8.0 | net10.0 | Kernlauf, Logikprüfung | umgestellt, bauen fehlerfrei |
| Messwerkzeuge | native/Tools/Anbauprobe, Klangprobe, Teichlabor, Wegprobe, Methoden, Lieferprobe, Langzeit | net8.0 | net10.0 | jedes Werkzeug einmal starten | umgestellt, alle sieben bauen ohne Warnung; Startprobe je Werkzeug offen |
| Prüf- und Bauskripte | native/Tools/einzelnachweis.sh, Build-Windows.ps1, Windows-Test.ps1 und die Python-Werkzeuge mit Versionsangaben (abdeckung, bestand, freigabe, inhalte, labor, mutanten, pflanzen, qualitaet) | 4.5.1 und .NET 8 fest eingetragen | 4.8 und .NET 10, Laufzeitdateien im Paket | Paketprüfung `check_package.py --compare` | umgestellt: Build-Weitental.ps1, einzelnachweis.sh und acht Python-Werkzeuge; Paketprüfung offen |
| Windows-Paket | .github/workflows/windows-paket.yml | Godot 4.5.1, `setup-dotnet` 8.0.x | Engine passend zum Godot.NET.Sdk des Tags (ältere Tags weiter mit 4.5.1), .NET 8 und 10, SHA512-Prüfung der Godot-Downloads | Lauf auf windows-latest mit Spieltest | umgestellt; Export und Paketprüfung in der Cloud grün, Lauf auf Windows offen |
| Grafik und Licht | native/Tal (Daylight.cs, LensPass.cs, Shader, Materialien) | 4.5.1-Verhalten | Verhaltensänderungen ausgleichen, neue Funktionen je Profil | Bildmessung der Vergleichsszene, Clientproben `--tal-grafik` | offen |
| Spielstände | Speicherstände und Altstand im Spieltest | 1.1.0.0 | unverändert ladbar | Altstand laden, Speichern/Laden-Proben | offen |
| Öffentliche und technische Seiten | README, BUILD_WINDOWS, TESTING, ARCHITECTURE, PERFORMANCE, DEVELOPMENT_STANDARDS, SECURITY, CHANGELOG, ROADMAP, PROJECT_STATUS, FEATURE_REGISTRY über Anforderungen.psv (BP-118) | nennen 4.5.1 | nennen 4.8 und .NET 10 | `dokulinks.py`, Registerprüfungen | offen |
| Browser-Vorschau | vorschau/app (Live.csproj, WebAssembly, net8.0) | net8.0 | eigenständig vom Godot-Spiel; Umstellung auf .NET 10 prüfen | Bau der Vorschau | zu klären |
| 2D-Client | native/Client | Godot 4.5.1 | bleibt laut ARCHITECTURE.md für historische Vergleiche eingefroren | keine | nicht anwendbar (historisch) |
| Historische Stände | Historie/, docs/Weitental/, docs/Weitental2/TESTING-0.2.0.*.md, alle Prüfprotokolle unter Tests*/ | nennen 4.5.1 | bleiben unverändert (Bestandsschutz) | keine | nicht anwendbar |

Bestandsaufnahme: 381 Nennungen von „4.5.1“ in 214 Dateien, davon die meisten in historischen Prüfprotokollen. Aktive Bindungen stehen in der Tabelle.

## Was die Migration im Spiel verändert

Aus den drei offiziellen Anleitungen, abgeglichen mit dem Code von `61e512b`.

| Änderung | Seit | Stelle im Spiel | Maßnahme |
|---|---|---|---|
| Glow mischt standardmäßig mit „Screen“ statt „Soft Light“ und wird heller | 4.6 | native/Tal/Daylight.cs:84 schaltet Glow ohne festen Mischmodus | Unter Compatibility ohne Wirkung: Mit „Soft Light“ bleibt das 4.8-Bild bytegleich (siehe [Bildvergleich](#stand-der-umsetzung)). Für Forward+ Mischmodus festlegen oder neu abstimmen, nur auf einer Grafikkarte messbar |
| Volumetrischer Nebel wird physikalisch genauer und heller | 4.6 | Daylight.cs:52–57 und 136 (Dichte, Albedo) | Dichte ausgleichen, nur Forward+ betroffen |
| Szenen ohne `load_steps`, mit eindeutigen Knoten-IDs | 4.6 | alle .tscn und .tres | einmal mit 4.8 neu speichern, als eigener Commit |
| Der Import ergänzt jede Textur um `compress/high_quality_mode`, `mipmaps/preserve_alpha_test_coverage` (aus) und `mipmaps/alpha_test_threshold` | 4.8 | 193 .import-Dateien, vor allem native/Tal/Surfaces, Art und Haven; project.godot bleibt beim Import gleich | als eigener Commit übernehmen; Alpha-Abdeckung für Blätter und Gräser gezielt einschalten (Paket M5) |
| Alt+Enter schaltet Vollbild eingebaut | 4.8 | eigenes F11 an drei Stellen: Main.cs:544, RestWindow.cs:21, Windows.cs:392; kein Konflikt, weil die Tastaturhilfe (Access.cs) Alt-Kombinationen übergeht | Alt+Enter wirkt neben F11 schon jetzt; F11 auf die Aktion `ui_toggle_fullscreen` legen, eine Stelle statt drei |
| `SpinBox.Suffix` veraltet | 4.8 | Controls.cs:228 | `SpinBox.Format` |
| Tiefenpuffer nach dem transparenten Pass nur mit `access_resolved_depth` | 4.8 | LensPass.cs (Tiefenkopie mit Umgehung für Compatibility 4.5.1) | Shader prüfen, Umgehung wenn möglich entfernen |
| Geräte-IDs für Maus und Tastatur | 4.7 | Eingabe in Main.cs und Fenstern | Eingaben nach Ereignistyp prüfen |
| Jolt Physics ist Standard nur für neue Projekte | 4.6 | project.godot ohne Physikangabe | bewerten, nicht ohne Messung wechseln |
| Direct3D 12 ist unter Windows Standard nur für neue Projekte | 4.6 | Forward+-Start über Vulkan | bewerten |
| Namen im AnimationPlayer als StringName | 4.6 | keine Verwendung gefunden | nicht betroffen |

## Neue Engine-Möglichkeiten

Belegt an den offiziellen Seiten zu [Godot 4.6](https://godotengine.org/releases/4.6/) und [Godot 4.7](https://godotengine.org/releases/4.7/), am [Bericht zu Godot 4.8](https://www.gamingonlinux.com/2026/12/godot-4-8-is-out-with-built-in-3d-trails-and-texture-streaming-to-save-vram/) und an den Migrationsanleitungen. Eine Zeile gilt erst mit Implementierung und Beleg als umgesetzt. Wo die Quelle keinen Renderer nennt, steht „zu prüfen“.

| Möglichkeit | Seit | Renderer | Bisher im Spiel | Nutzen für Spielende | Status |
|---|---|---|---|---|---|
| Mipmaps mit erhaltener Alpha-Abdeckung (Importschalter `mipmaps/preserve_alpha_test_coverage`, `Image.GenerateMipmaps`) | 4.8 | beide (beim Import) | Laub und Gras werden in der Ferne licht; eigene Mipmaps in Venation.cs:18, Thicket.cs:52, LineArt.cs:132, Lanes.cs:456, Landscape.cs:146 | dichteres Grün in der Ferne | offen |
| Decals im Compatibility-Renderer | 4.8 (Forward+ schon vorher) | beide | keine Decals | Fußspuren, Schubkarren- und Reifenspuren, nasse Flecken, Beetmarken | offen |
| Kontaktschatten im Bildraum | 4.8 | nur Forward+, nur gerichtetes Licht (Sonne) | keine | Pflanzen, Steine und Werkzeuge stehen sichtbar auf dem Boden | offen |
| Texture Streaming (bei Godot experimentell) | 4.8 | Forward+ und Mobile, nicht Compatibility | alle Texturen ganz im Grafikspeicher | weniger Grafikspeicher bei Ultra; nur als abschaltbare Option, solange experimentell | offen |
| Trail3D | 4.8 | zu prüfen | keine | nur für konkrete Effekte, etwa Wasserstrahl oder Radspur | offen |
| Klänge im UI-Theme | 4.8 | – | Klänge je Schaltfläche im eigenen Klangsystem | einheitliche Klick- und Reiterklänge | offen |
| Schnelleres Entfernen vieler Knoten (Godot: 16.000 Knoten in 14 ms statt 3,1 s) | 4.8 | – | Szenenwechsel, Jahreszeiten, Laden | kürzere Hänger; nur nach eigener Messung als Gewinn werten | offen |
| Offset-Transformationen für Controls | 4.7 | – | eigene Übergänge im Schaltflächensystem | Knöpfe gleiten oder wachsen, ohne dass das Fenster springt | offen |
| AreaLight3D | 4.7 | zu prüfen | keine | weiches Licht an Fenstern, Stall und Hofladen | offen |
| HDR-Ausgabe | 4.7 | zu prüfen; Windows, macOS, Linux (Wayland) | keine | hellere Sonnenlichter auf HDR-Monitoren, als Option | offen |
| IK-Rahmen (TwoBoneIK3D, FABRIK3D, CCDIK3D, SplineIK3D, JacobianIK3D) | 4.6 | – | Figuren und Tiere haben kein Skeleton3D (keine Skelette in Szenen oder Code) | Fußkontakt und Werkzeugführung; setzt zuerst Figuren mit Skelett voraus | offen, hängt an Figurenumbau |
| SSR überarbeitet (halbe oder volle Auflösung) | 4.6 | nur Forward+ | Daylight.cs schaltet SSR ab Spiegelungsstufe 2 | sauberere Spiegelung in Teich und Pfützen | offen |
| Reflexionssonden mit oktaedrischen Karten | 4.6 | zu prüfen | keine Reflexionssonden | erst bei Bedarf | nicht anwendbar, solange keine Sonden |
| Jolt Physics | Standard für neue Projekte seit 4.6 | – | Godot Physics | nur nach Vergleich mit den vorhandenen Mechaniken | offen |
| .NET 10 und C# 14 | 4.8 | – | .NET 8 und C# 12 | Laufzeit und weniger Allokationen; nur gemessen werten | offen |
| C#-Profiling mit Tracing-Profilern | 4.6 | – | eigene Messwerkzeuge | Messung häufiger Pfade (Paket M8) | offen |

Nicht anwendbar, weil das Spiel nur für Windows x64 mit Maus, Tastatur und Gamepad-Navigation erscheint: XR und Apple Vision Pro, Android- und iOS-Export, Web-Editor, Bildschirmleser auf Mobilgeräten, Editor-Docks und schwebende Editoransichten. Gamepad-Gyro und Mehrfachberührung am Gamepad bleiben ungenutzt, solange die Gamepad-Steuerung (Navigation.cs) nur Tasten abbildet.

## Stand der Umsetzung

| Paket | Commit auf dem Zweig | Inhalt | Prüfung | Status |
|---|---|---|---|---|
| M1 Werkzeugkette | 9e97619 | Godot.NET.Sdk 4.8.0, net10.0, C# 14, global.json, project.godot „4.8“, Build-Weitental.ps1, einzelnachweis.sh, acht Python-Werkzeuge, Windows-Workflow mit Engine je Tag und SHA512-Prüfung | Voller Lauf mit `einzelnachweis.sh` auf 4f7e536 (Kern, Client und Hilfeziele, .NET SDK 10.0.116, Godot 4.8): 474 OK, dieselben 474 Proben wie der letzte Lauf auf main. Abweichend sind nur Messwerte: Zeiten unter wechselnder Last und weniger Speicher je Bild im Leerlauf (Hofalltag 7.104 → 6.832 Bytes, Werkzeugleiste 4.416 → 4.336, Schaltflächenmuster 168 → 64). | umgesetzt auf dem Zweig, Prüflauf grün |
| M2 Import, erster Teil | 35f52e3 | frischer Import mit Godot 4.8: 186 Texturen und 7 glTF-Modelle mit neuen Importschlüsseln, Werte unverändert | im selben Lauf | umgesetzt auf dem Zweig |
| Fehlerbehebung RTL-Felder | feb9d48 | Felder mit Rechts-nach-links-Anordnung stehen unter 4.8 wieder an ihrem Platz | im selben Lauf, Hilfeziele grün | umgesetzt auf dem Zweig |
| Windows-Paket aus der Cloud | eff42be | `Build-Weitental.ps1 -Gezielt` unter Linux mit PowerShell 7.7.1, Godot 4.8 und den Vorlagen 4.8.stable.mono (SHA512 geprüft): 195 s, Exit 0. Das Paket bringt die .NET-Laufzeit 10.0.16 mit, 207 Einträge, 284.892.226 Bytes. | `check_package.py --compare`: alle Zeilen OK, Inhalt bytegleich mit dem Exportverzeichnis | gebaut und geprüft; Start der EXE nur unter Windows möglich |
| M11 NuGetAudit | 4f7e536 | Probe mit `NuGetAuditMode all`: keine bekannten Schwachstellen in direkten und transitiven Paketen von Spiel, Kernen, Tests und Prüfungen | `dotnet list package --vulnerable --include-transitive` | eingeschaltet (4f7e536, `NuGetAuditMode all`) |

**Behobener Fehler unter Godot 4.8 (feb9d48):** Die Prüfung der Hilfeziele (`--tal-hilfeziele`) meldete fünf Umschalter außerhalb des Bildschirms: Kontrast, Bewegung und Hinweistöne in den Einstellungen, „Nur im Spiel“ im Inhaltsfenster und „Herkunft belegt“ in der Qualitätsprüfung. Alle fünf sind `CheckButton` mit Rechts-nach-links-Anordnung. Seit Godot 4.8 wächst ein solches Feld beim Setzen der Größe nach links. `Field()` in Controls.cs setzte erst die Lage, dann die Größe, dadurch rutschte jedes Feld um seine Breite nach links. Jetzt setzt es erst die Größe, dann die Lage.

Bewusst noch nicht umgestellt: `SpinBox.Suffix` (native/Tal/Controls.cs:228) ist in 4.8 veraltet, funktioniert aber weiter. `SpinBox.Format` zeigt Nachkommastellen anders an als die bisherige Anzeige, deshalb folgt die Umstellung erst mit einer Anzeigeprobe. Der Zielrahmen `net10.0` steht in zwölf Werkzeugen fest im Pfad. Ihn an einer Stelle abzulesen, gehört zu M11.

**Bildvergleich der Vergleichsszene (17.12., Compatibility, Darstellung Ultra+, 836×470, llvmpipe):** Der Schaugarten an Tag 74 um 07:38 wurde mit Godot 4.5.1 auf `06f5030` (main) und mit Godot 4.8 auf `b353337` (dieser Zweig) gerendert, mit einer nicht eingecheckten Probe in Playthrough.cs (`LoadWorld(Example())`, `World.MorningView`, 16 Bilder Vorlauf, Aufbau wie in [Grafik](GRAFIK.md)). Unter 4.8 ist das Bild im Mittel 5,6 % heller (Luminanz 90,1 → 95,1 von 255). Gemessen im mittleren Viertel der Bildfläche, nach Luminanz sortiert, steigen die Schatten (dunkelstes Viertel der Bildpunkte) von 0,205/0,194/0,108 auf 0,234/0,217/0,123, die Mitten (mittleres Viertel) von 0,405/0,402/0,241 auf 0,440/0,434/0,260 und die Lichter (hellstes Viertel) von 0,689/0,668/0,461 auf 0,722/0,696/0,488 (RGB). 30 % der Bildpunkte weichen um mehr als 8 von 255 ab, im Mittel 2,8 %. Mit Glow im alten Mischmodus „Soft Light“ ist das 4.8-Bild bytegleich mit dem ersten 4.8-Bild. Der neue Mischmodus erklärt die Aufhellung unter Compatibility also nicht. Nächster Schritt in M3: die Ursache eingrenzen, indem Linsenpass (Bild- und Tiefenlesen in LensPass.cs), Tiefennebel und Farbkorrektur nacheinander abgeschaltet werden, dann ausgleichen, bis die drei Bänder wieder bei den Werten von 4.5.1 liegen. Diese Bandgrenzen sind nur untereinander vergleichbar, nicht mit früheren Messungen gegen das Zielbild.

## Grafik auf Zielbild-Niveau

Die Projektleitung wünscht sich am 17. Dezember 2026, dass die Grafik das Niveau des [Zielbilds](../vision/Bloom-Prosper-Premium-UI-Target.png) erreicht (1.672 × 941 Pixel, Sommermorgen nach Regen). Die Messlatte ist das Zielbild selbst, als Ergänzung dient das [Konzeptbild Sommermorgen](Konzept-Sommermorgen.png) aus [GRAFIK](GRAFIK.md). Verglichen wird immer dieselbe Szene: der Schaugarten an Tag 74 um 07:38, also Sommer, Jahr 2, mit einer Sonnenhöhe von 0,524. Gemessen werden die mittleren Farbwerte von Schatten, Mitten und Lichtern in der Bildmitte. Zielbild: 0,157/0,141/0,077 · 0,368/0,353/0,200 · 0,707/0,669/0,457. Stand nach dem goldenen Morgenlicht (PR 2): 0,159/0,150/0,079 · 0,378/0,362/0,208 · 0,677/0,651/0,437. Die Bildleiste und die Fenster entsprechen dem Zielbild schon weitgehend. Die Lücken liegen in der Spielwelt.

Das volle Zielbild ist nur im Forward+-Profil Ultra+ erreichbar, weil Kontaktschatten, Spiegelungen im Bildraum und volumetrischer Nebel dort allein laufen. Compatibility bekommt alle Bildbestandteile (Hochbeete, Weg, Pflanzen, Laubrahmen, Decals, Lichtstrahlen aus dem Linsenpass), aber ohne diese drei Effekte. Bilder für den Vergleich entstehen in der Cloud nur unter Compatibility. Forward+ wird auf dem Zielgerät geprüft. Vergleichsbilder werden nicht ins Repository übernommen.

| Paket | Lücke zum Zielbild | Umsetzung mit Godot 4.8 | Renderer | Prüfung | Status |
|---|---|---|---|---|---|
| G1 Hochbeete | Im Zielbild stehen die Kulturen in Holzrahmen auf Kniehöhe, im Spiel flach im Boden | Entwurf `/mnt/project-files/grafik-zielbild/hochbeete-entwurf.patch` (Conservatory.cs, lässt sich auf 61e512b anwenden). Er hängt an Kontaktpunkt, Pflanzenposition, Beetmarke, Kamera, Planer und Auswahl. ArtChecks erlaubt eine Einfassung von 0,17 bis 0,26, GardenChecks prüft die Beethöhe. Die Figur darf am Rahmen nicht springen. | beide | Clientproben Garten und Kunst, Laufweg der Figur, Bildvergleich | offen |
| G2 Plattenweg mit Pfützen | Unregelmäßige Steinplatten mit Moosfugen und spiegelnden Pfützen | gescannte Steinplatten aus native/Tal/Surfaces, Moos und nasse Flecken als Decals (neu auch in Compatibility), Spiegelung der Pfützen über SSR | Weg und Decals beide, Spiegelung nur Forward+ | Bildvergleich, Kosten je Profil | offen |
| G3 Dichtere Bepflanzung | Üppige Beete, Wildblumen mit Lavendel, Mohn und Margeriten am Rand | mehr Instanzen über MultiMesh, Wildblumensäume, Mipmaps mit Alpha-Abdeckung gegen lichte Ferne, bessere LOD-Erzeugung seit 4.6 | beide | Draw Calls, sichtbare Instanzen und Bildzeit je Profil vor und nach dem Paket | offen |
| G4 Laub als Bildrahmen | Baumkronen und Äste rahmen den oberen Bildrand, rechts Äpfel | Vordergrundlaub an der Kamera, im Wind bewegt, mit Alpha-Abdeckung, abschaltbar für freie Sicht | beide | Bildvergleich; Bedienung darf nicht verdeckt werden | offen |
| G5 Lichtstrahlen | sichtbare Strahlen durch das Laub links oben | vorhandene Strahlen im Linsenpass (LensPass.cs) verstärken; unter Forward+ volumetrischer Nebel, nach der Änderung in 4.6 neu abgestimmt; Kontaktschatten für feine Schatten unter Pflanzen | Strahlen beide, Nebel und Kontaktschatten nur Forward+ | Bildvergleich, Farbwerte | offen |
| G6 Materialien | Glas des Gewächshauses, Moos auf dem Schieferdach, verwittertes Holz | Moos als Decals, Glas mit Spiegelung, Texture Streaming für hochauflösende Karten im Profil Ultra | Decals beide, Streaming nur Forward+ | Grafikspeicher je Profil | offen |
| G7 Kleine Lebenszeichen | Vögel auf dem Dachfirst, Eimer und Sitzplatz mit Topfpflanzen | einfache Bewegungen ohne Skelett, vorhandene Poly-Haven-Gegenstände | beide | Clientproben | offen |

Reihenfolge: G1 und G2 zuerst, weil sie das Bild am stärksten prägen. Danach G3 und G5, dann G4, G6 und G7. Jedes Paket bekommt einen eigenen Prüflauf und landet einzeln über die Merge-Reihe.

## Technische Infrastruktur und Abhängigkeiten

Am 17. Dezember 2026 hat die Projektleitung den Auftrag auf die gesamte technische Infrastruktur erweitert. Dazu gehören Sprachen, Bibliotheken, Werkzeuge, Laufzeiten, Build- und Prüfwege, Browser-Vorschau, lokale KI und Asset-Formate. Ziel ist jeweils die neueste stabile Version, eine LTS-Version nur dann, wenn sie für das Projekt nachweislich besser passt. Beta-, Alpha- und Nightly-Versionen sind ausgeschlossen.

Die Tabelle ist die erste Fassung des Abhängigkeitsregisters. Im Paket M11 wird daraus eine maschinenlesbare Registerquelle unter docs/Hofgarten, die ein Werkzeug gegen die offiziellen Quellen prüft. „Zu ermitteln“ heißt: Die Quelle war aus der Cloud nicht erreichbar oder ist noch nicht geprüft.

| Komponente | Einsatz im Projekt | Bisher | Neueste stabile Version (Quelle, 17.12.) | Ziel und offene Frage | Status |
|---|---|---|---|---|---|
| Godot .NET und Exportvorlagen | Spiel native/Tal | 4.5.1 | 4.8 (Tags godotengine/godot) | 4.8 | offen (M1) |
| Godot.NET.Sdk | native/Tal | 4.5.1 | 4.8.0 (NuGet) | 4.8.0 | offen (M1) |
| .NET SDK und Laufzeit | alle C#-Projekte, Windows-Paket | 8.0 (Cloud 8.0.134) | 11.0.1 (STS) und 10.0.16 (LTS), laut NuGet-Referenzpaketen | Vorschlag 10 LTS, weil Godot 4.8 darauf aufsetzt; 11 nur nach Probe mit Godot 4.8 | zu entscheiden (M1) |
| C# und Roslyn | alle C#-Projekte | C# 12 | C# 14 mit dem .NET-10-SDK | 14 | offen (M1) |
| MSBuild und NuGet | Bau | mit dem SDK | mit dem SDK | NuGetAudit ist heute in native/Directory.Build.props und vorschau/app/Live.csproj ausgeschaltet: wieder einschalten, Lockdateien `packages.lock.json` | offen (M11) |
| WebAssembly | Browser-Vorschau vorschau/app | net8.0 | Paket 11.0.1 | mit dem gewählten .NET | offen (M12) |
| Three.js | Browser-Vorschau und Prüfseiten | verstreute Stände r102 bis r109 | 0.187.0 (npm) | erst klären, ob aktiv oder historisch | zu klären (M12) |
| Node.js und npm | build.mjs, tests/*.mjs | Cloud v22.23.5; keine package.json und keine Lockdatei im Repository | LTS 26.15.1 „Lithium“ (nodejs.org) | LTS mit package.json und Lockdatei | offen (M12) |
| Playwright | Browserprüfungen | in der Cloud vorinstalliert, im Repository nicht gebunden | 1.66.0 (npm) | Version festlegen | offen (M12) |
| @napi-rs/canvas | Bildprüfungen in tests | nicht gebunden | 1.2.1 (npm) | Version festlegen | offen (M12) |
| WebKitGTK | tests/webkitgtk/run.py | Systempaket | zu ermitteln | Mindestversion dokumentieren | offen (M12) |
| Python und pip | Register- und Prüfwerkzeuge native/Tools/*.py | Cloud 3.13.18, keine Anforderungsdatei | zu ermitteln | Mindestversion festlegen, Anforderungsdatei mit Hashes, falls Pakete nötig | offen (M11) |
| Blender und Python-API | native/Tools/Blender/pflanzen.py | zu ermitteln | zu ermitteln | Version festlegen | offen (M11) |
| PowerShell | Build-Windows.ps1, Windows-Test.ps1, Spieltest.ps1, Windows-Workflow | 7.x | 7.7.1 (Tags PowerShell/PowerShell) | LTS-Linie gegen neueste prüfen | offen (M11) |
| Visual Studio | nur zum Bearbeiten unter Windows | 2022 | 2026, nötig für .NET 10 laut Godot | Hinweis in BUILD_WINDOWS | offen (M1) |
| Git und Git LFS | Repository mit SHA-256-Objekten | Cloud Git 2.43.0; LFS ungenutzt (0 Dateien) | Git LFS 3.8.1 | LFS nur bei Bedarf; Git-Mindestversion für SHA-256 dokumentieren | offen (M11) |
| GitHub Actions | .github/workflows/windows-paket.yml | actions/setup-dotnet@v4, Godot per Download ohne Prüfsummenvergleich | zu ermitteln | Aktionen auf Commit festlegen, Downloads gegen die SHA512-Summen der Godot-Releases prüfen | offen (M11) |
| llama.cpp und GGUF-Modelle | lokale KI (Startskript, MindLiveChecks.cs) | zu ermitteln | zu ermitteln | Version und Modellprüfsummen festlegen | offen (M11) |
| Vulkan, Direct3D 12, OpenGL | Renderer | Compatibility (OpenGL), Forward+ über Vulkan | Direct3D 12 ist seit 4.6 Standard für neue Windows-Projekte | Treiberwahl je Profil bewerten | offen (M6) |
| glTF und Texturformate | 7 Modelle und Texturen in native/Tal | Import 4.5.1 | Import 4.8 | Neuimport in M2 | offen (M2) |
| Windows-Laufzeit | .NET-Laufzeit im Paket | .NET 8 | mit dem gewählten .NET | Paketprüfung `check_package.py` | offen (M1) |

Sicherheit: NuGetAudit wieder einschalten, `dotnet list package --vulnerable --include-transitive` in den Prüflauf aufnehmen, `npm audit` sobald eine Lockdatei existiert, Downloads in Workflow und Skripten nur mit Prüfsumme. Auf dem lokalen Rechner wird nichts ohne seine Zustimmung installiert.

## Arbeitspakete

Jedes Paket bekommt eigene Commits, einen eigenen Prüflauf nach [TESTING](../../TESTING.md#prüflauf-nach-einer-änderung-am-spiel) und landet über die Merge-Reihe. Die Spielregeln bleiben unverändert.

1. **M0 Ausgangssicherung und Messung.** Zweig von main `61e512b`, Messung oben. Die Probe mit Godot 4.8 und .NET 10 änderte nur BloomAndProsper.csproj und Directory.Build.props und lief in einem getrennten Arbeitsbaum. Stand: erledigt bis auf die GPU-Werte.
2. **M1 Werkzeugkette.** global.json, Directory.Build.props, Godot.NET.Sdk 4.8.0, net10.0 in allen aktiven Projekten, Skripte und Workflow auf 4.8 und .NET 10, `SpinBox.Format`. Prüfung: voller Lauf mit `einzelnachweis.sh` unter Godot 4.8, Paketprüfung, Windows-Workflow. Hängt an nichts.
3. **M2 Projekt- und Szenenformat.** Import mit 4.8, Funktionsliste „4.8“, Szenen und Ressourcen neu speichern, `.uid`-Dateien. Prüfung: Import ohne Fehler, Clientproben. Hängt an M1.
4. **M3 Verhaltensänderungen ausgleichen.** Glow, Nebel, Vollbild-Taste, Tiefenpuffer, Eingabegeräte. Prüfung: Bildmessung der Vergleichsszene vorher und nachher, Clientproben. Hängt an M2.
5. **M4 Spielstände und Langzeit.** Altstände laden, Langzeit- und Lastszenarien gleich wie vorher. Hängt an M2.
6. **M5 Grafik auf Zielbild-Niveau.** Pakete G1 bis G7 aus dem Abschnitt [Grafik auf Zielbild-Niveau](#grafik-auf-zielbild-niveau), jedes mit Bildvergleich der Vergleichsszene. Hängt an M3.
7. **M6 Grafikprofile.** Compatibility und Forward+ getrennt, Texture Streaming und Kontaktschatten nur im Forward+-Profil, Profilprüfung je Renderer. Hängt an M3.
8. **M7 Figuren, Tiere, Physik, Oberfläche.** IK, Decals, Trail3D, Control-Animationen, Jolt-Vergleich. Hängt an M3.
9. **M8 Leistung.** gleiche Szenarien wie M0 mit .NET 10, Allokationen in häufigen Pfaden. Hängt an M1.
10. **M9 Register und Seiten.** Teilfunktionen unter BP-118 und BP-113, aktive Seiten auf 4.8. Begleitet jedes Paket.
11. **M11 Werkzeuge, Sicherheit und Abhängigkeitsregister.** Registerquelle für Abhängigkeiten mit Prüfwerkzeug, NuGetAudit, Lockdateien, Prüfsummen, festgelegte Versionen für Python, Blender, PowerShell, Git, llama.cpp und GitHub Actions. Hängt an M1.
12. **M12 Browser-Vorschau und Browserprüfungen.** WebAssembly, Node.js, Playwright, Three.js, @napi-rs/canvas und WebKitGTK festlegen und prüfen; zuerst klären, was davon aktiv ist. Hängt an M1.
13. **M10 Windows und Abnahme.** Windows-Workflow mit Spieltest, danach die persönliche Abnahme. Ein neues Release nur auf ausdrücklichen Wunsch der Projektleitung.

## Grenzen der Cloud-Umgebung

- Keine Grafikkarte: Forward+ und echte GPU-Messungen sind nur unter Windows möglich. Compatibility läuft in der Cloud über llvmpipe.
- Die Windows-EXE lässt sich in der Cloud nicht starten. Der Windows-Start läuft im Workflow `windows-paket.yml` auf windows-latest.
- Tags und Releases legt nur die Projektleitung an.

## Wiedereinstieg

Probeübersetzung mit Godot 4.8 in einem eigenen Arbeitsbaum:

```bash
sudo apt-get install -y dotnet-sdk-10.0      # Ubuntu 24.04 liefert 10.0.1xx
git worktree add --detach /tmp/mig48 origin/main
cd /tmp/mig48
sed -i 's#Godot.NET.Sdk/4.5.1#Godot.NET.Sdk/4.8.0#; s#net8.0#net10.0#' native/Tal/BloomAndProsper.csproj
sed -i 's#net8.0#net10.0#; s#<LangVersion>12#<LangVersion>14#' native/Directory.Build.props
dotnet build native/Tal
```

Godot 4.8 .NET für Linux liegt unter `https://github.com/godotengine/godot/releases/download/4.8-stable/Godot_v4.8-stable_mono_linux_x86_64.zip`, die Exportvorlagen unter `Godot_v4.8-stable_mono_export_templates.tpz`.
