# Modernisierung auf Godot 4.8 und .NET 11

[Projektstand](../../PROJECT_STATUS.md) · [Prioritäten](../../ROADMAP.md) · [Windows-Build](../../BUILD_WINDOWS.md) · [Prüfwege](../../TESTING.md)

**Seit 1.2.0.0.** Stand 18. Dezember 2026: Spiel, Spielkerne, Prüfläufe und Werkzeuge laufen mit Godot 4.8, Godot.NET.Sdk 4.8.0, .NET 11 und C# 15. Umgesetzt sind Paket M1 (Werkzeugkette), der erste Teil von M2 (Import), aus M3 der Ausgleich des Himmelsnebels unter Compatibility, eine Fehlerbehebung für Godot 4.8 und aus M11 NuGetAudit, das maschinenlesbare [Abhängigkeitsregister](../Hofgarten/ABHAENGIGKEITEN.md) mit NuGet-Sperrdateien und die Prüfpipeline für Pull Requests. Die Zahlenfelder aus M1 kommen ohne die veraltete Endung `SpinBox.Suffix` aus. Damit übersetzt das Spiel ohne Warnung. M8 erhält die Euro-Beträge aus .NET 10. Das ist nötig, weil .NET 11 Kommazahlen anders in `decimal` umwandelt. Ohne Ausgleich weichen manche Preise und Löhne um einen Cent ab. Siehe [Gleichlauf über .NET-Versionen](#gleichlauf-über-net-versionen). Aus M5 bleiben Gras und Farn in der Ferne dicht, weil der Import mit Godot 4.8 die Deckung ihrer Masken beim Alphatest je Mip-Stufe erhält, siehe [Gras und Farn in der Ferne](#gras-und-farn-in-der-ferne). Der volle Prüflauf ist grün. Das Windows-Paket mit .NET 11 baut, besteht die Archivprüfung und startet in der Prüfpipeline auf einem Windows-Runner von GitHub ohne Grafikkarte, siehe [Stand der Umsetzung](#stand-der-umsetzung). Auf einem Rechner mit Grafikkarte ist es noch nicht gestartet. Diese Seite hält Auftrag, Zielstand, Ausgangsmessung, Abdeckung und Arbeitspakete fest, damit jede Folgesitzung ohne Chatverlauf weiterarbeiten kann. Umgesetzte Pakete wandern als Teilfunktionen in die [Registerquellen](../Hofgarten/Funktionen.psv) unter BP-118 (Windows-Ausgabe) und BP-113 (Bloom Engine). Diese Seite ist der Arbeitsplan, kein zweites Register.

- [Auftrag und Phasen](#auftrag-und-phasen)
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

## Auftrag und Phasen

Die Projektleitung hat die Modernisierung am 17. Dezember 2026 beauftragt („Vollständige Aktualisierung des gesamten aktiven Projekts“, am selben Abend auf die gesamte technische Infrastruktur erweitert). Sein Auftrag vom 18. Dezember 2026 („Vollständige technologische, grafische und architektonische Modernisierung“, 19 Abschnitte) gilt seitdem. Er macht die neueste stabile Version jeder Abhängigkeit zum Ziel: .NET 10 und C# 14 sind nur Zwischenstände. Eine ältere Zielversion braucht eine technische Begründung, die hier steht. Verlangt ist die tatsächliche Umsetzung in Paketen bis zum nachweisbaren Abschluss, nicht nur ein Plan.

| Phase | Inhalt | Pakete | Stand |
|---|---|---|---|
| 1 Bestandsaufnahme und Abhängigkeitsregister | Register aller Abhängigkeiten mit Zweck, alter, neuester stabiler und Zielversion, Quelle, Lizenz, Support, Sicherheit, direkten und transitiven Abhängigkeiten, Kompatibilität, Nutzen, Umsetzungsstand, Tests und Grenzen; Lockdateien für .NET, Node.js und Werkzeugversionen | M0, M11 | umgesetzt: [Abhängigkeitsregister](../Hofgarten/ABHAENGIGKEITEN.md) mit Prüfwerkzeug und NuGet-Sperrdateien im gesperrten Modus; offene Einträge stehen im Register |
| 2 Godot 4.8, .NET 11 und C# 15 | alle C#-Projekte, global.json, Directory.Build.props, Bauskripte, Exportvorlagen, Workflow, Laufzeitpfade; Simulation bleibt deterministisch, Spielstände bleiben ladbar; Windows-Export mit der .NET-11-Laufzeit | M1, M2 | umgesetzt für Spiel, Kerne, Tests, Werkzeuge und Windows-Paket, das mit .NET 11.0.1 auf einem Windows-Runner startet; Szenenformat offen |
| 3 Build-Systeme und Werkzeuge | alle GitHub Actions modernisieren, Prüfpipeline für Pull Requests mit Abhängigkeits-, Sicherheits-, Bau-, Regel-, Regressions-, Windows-, Paket- und Versionsprüfung samt vollem Spielstart unter Windows; ältere Releases bleiben mit ihrer Werkzeugkette reproduzierbar | M11 | Prüfpipeline [Prüfung](../../.github/workflows/pruefung.yml) für Pull Requests und main umgesetzt (Linux: Register, Sperrdateien mit Schwachstellenprüfung, Kern und Client; Windows: Bau, Archiv, Spielstart mit Altstand), Aktionen auf Commits festgelegt. Der Windows-Workflow wählt die Werkzeugkette je Tag (bis 1.1.0.0 Godot 4.5.1 und .NET 8, danach Godot 4.8 und .NET 11). Release-Prüfsummen in der Pipeline offen |
| 4 Grafik-Engine | Funktionen aus 4.6 bis 4.8 je Profil nutzen, Verhaltensänderungen ausgleichen, Bäume, Pflanzen, Hochbeete, Gewächshäuser, Wege, Pfützen, Materialien, Wetter, Jahreszeiten und Licht Richtung Zielbild | M3, M5, M6 | Himmelsnebel unter Compatibility ausgeglichen; Gras- und Farnmasken mit erhaltener Alpha-Abdeckung je Mip-Stufe ([Gras und Farn in der Ferne](#gras-und-farn-in-der-ferne)); G1 mit zwei Beetarten und Umbau, G2 mit Hofplatten und Nässe, G3 mit dichterem Blattwerk und Blütensäumen. Sichtprüfung und weitere Schritte bei G3 bis G7 und Forward+ offen |
| 5 Blender | Asset-Pipeline (native/Tools/Blender/pflanzen.py, Gartenformen.blend) auf Blender 5.3, eigene botanische Formen je Pflanze, bestehende Assets nur bei belegtem Gewinn ersetzen | M7 | Blender 5.3.1 geprüft, weitere Pflanzenformen offen |
| 6 Animation und Physik | Skeleton3D, IK, TwoBoneIK3D, Animationen; Jolt nur nach Vergleich, ohne Spielmechaniken unbeabsichtigt zu ändern | M7 | offen; das Spiel hat bisher keine Skelette |
| 7 Simulation und Leistung | datenorientierte Pfade, Pooling, Nebenläufigkeit nur mit gemessenem Gewinn; keine Neuentwicklung funktionierender Systeme ohne belegten Mehrwert | M8 | Gleichlauf der Simulation unter .NET 8, 10 und 11 hergestellt und mit Rechenzeit und Arbeitsspeicher gemessen ([Gleichlauf über .NET-Versionen](#gleichlauf-über-net-versionen)); datenorientierte Pfade, Pooling und Allokationen in häufigen Pfaden offen |
| 8 Lokale KI | Bloom Intelligence lokal und datensparsam mit llama.cpp und GGUF betreiben | M11 | llama.cpp 1.2.0 im Startskript, Windows-Modellprobe offen |
| 9 Ressourcen | neue Ressourcen nur mit echter Spielfunktion | – | über den Ressourcen-Auftrag, in Abstimmung |
| 10 Sicherheit, Tests und Abnahme | NuGetAudit, npm audit, automatische Sicherheitsupdates, geprüfte Downloads, reproduzierbare Builds, volle Tests, Windows-Start, persönliche Abnahme | M10, M11 | NuGetAudit an, in der Pipeline Abbruch ab mittlerer Schwere, ebenso `npm audit` für den Quellblick; Sperrdateien, Godot-Downloads mit SHA-512, Aktionen auf Commits; automatische Sicherheitsupdates, reproduzierbare Builds und Abnahme offen |

Regeln aus dem Auftrag: Keine experimentelle Version wird verbindliche Produktionsgrundlage. Keine Bibliothek und kein Programm ohne tatsächlichen Nutzen, keine künstlichen Python-Abhängigkeiten. Leistungswerte nur aus reproduzierbaren Vorher-Nachher-Messungen. Spielregeln und Spielstände bleiben gleich. Historische Versionen werden nicht nachträglich modernisiert. Sicherheitsmechanismen werden nicht entfernt, um Bauprobleme zu umgehen. Auf dem lokalen Rechner wird nichts ohne seine ausdrückliche Zustimmung installiert. Ein neues öffentliches Release gibt es nur mit seiner ausdrücklichen Freigabe. Jeder Stand wird getrennt ausgewiesen: implementiert, technisch geprüft, im Spiel geprüft, visuell geprüft, auf echter Hardware bestätigt, persönlich abgenommen. Eine fehlende Prüfung auf Grafikkarte oder unter Windows gilt nicht als bestanden.

## Zielstand

Geprüft am 17. und 18. Dezember 2026 an den offiziellen Quellen.

| Baustein | Ausgangsstand | Zielstand | Beleg |
|---|---|---|---|
| Godot .NET | 4.5.1-stable | **4.8-stable** (veröffentlicht 10. Dezember 2026). Eine Patchversion 4.8.x gibt es noch nicht. Letzte Patches der Zwischenlinien: 4.5.2, 4.6.3, 4.7.2. | Tags `4.8-stable` und Vorgänger im Repository godotengine/godot |
| Godot.NET.Sdk | 4.5.1 | **4.8.0** (stabil, keine Vorabversion) | NuGet `godot.net.sdk` |
| .NET | 8 (Cloud-SDK 8.0.134); Support endete am 10. November 2026 | **11** (SDK 11.0.101, Laufzeit 11.0.1). Godot 4.8 verlangt mindestens .NET 10 (GH-123738). .NET 11 ist eine Version mit Standardsupport (STS), wird aber wie .NET 10 LTS bis 14. November 2028 unterstützt. Der volle Prüflauf und das Windows-Paket laufen mit .NET 11 ohne Fehler, siehe [Stand der Umsetzung](#stand-der-umsetzung). | [Supportrichtlinie](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core), [Migrationsanleitung 4.7 → 4.8](https://docs.godotengine.org/en/stable/tutorials/migrating/upgrading_to_godot_4.8.html), Abschnitt .NET/C# |
| C# | 12 (`LangVersion` in native/Directory.Build.props) | **15** (Standard für `net11.0`; mit `net10.0` wäre C# 15 nicht unterstützt) | [Sprachversionen](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-versioning) |
| Exportvorlagen | 4.5.1.stable.mono | 4.8.stable.mono | Release-Dateien `Godot_v4.8-stable_mono_*` |
| Visual Studio (nur für Bearbeitung unter Windows) | 2022 | 2026 | Migrationsanleitung 4.7 → 4.8 |

Kumulativ gelten die offiziellen Anleitungen [4.5 → 4.6](https://docs.godotengine.org/en/stable/tutorials/migrating/upgrading_to_godot_4.6.html), [4.6 → 4.7](https://docs.godotengine.org/en/stable/tutorials/migrating/upgrading_to_godot_4.7.html) und [4.7 → 4.8](https://docs.godotengine.org/en/stable/tutorials/migrating/upgrading_to_godot_4.8.html).

Neue Sprachmittel von C# 15 (Union-Typen, geschlossene Hierarchien, Argumente für Collection-Ausdrücke, benannte `break` und `continue`) werden nur dort eingesetzt, wo sie nachweislich helfen. Die Regeln zur Speichersicherheit sind in C# 15 noch Vorschau und bleiben ungenutzt.

## Ausgangsmessung

Ausgangsstand: main `61e512b` (Ressourcenregister, PR 93), Linux-Cloud mit 4 Kernen, 15 GB RAM, ohne Grafikkarte. Die Zahlen sind Einzelmessungen derselben Umgebung und dienen dem Vorher-Nachher-Vergleich, nicht als Leistungsangabe für Spielerrechner.

| Messung | Godot 4.5.1, .NET 8 | Probe mit Godot 4.8, .NET 10 | Probe mit Godot 4.8, .NET 11 |
|---|---|---|---|
| Kernlauf `Tal.Tests` | 289 OK, Exit 0; Übersetzung 21 s, Lauf 162 s (gleichzeitig mit anderen Läufen) | Kern und TalCore übersetzen mit net10.0 fehlerfrei | 290 OK, Exit 0, Lauf 125 s, dieselben Meldungen wie main `06f5030` |
| Übersetzung `native/Tal` | 33 s, fehlerfrei | 0 Fehler, 1 veraltete API (`SpinBox.Suffix` → `SpinBox.Format`, native/Tal/Controls.cs:228), 33 s | 0 Fehler, dieselbe veraltete API |
| Import des Projekts | 89 s, ohne Fehler | 101 s, ohne Fehler | 70 s, ohne Fehler |
| Clientproben `--tal-check` | 184 OK, Exit 0, 155 s | 184 OK, Exit 0, 136 s; alle 184 Zeilen wortgleich mit 4.5.1, keine Fehler oder Warnungen im Protokoll | 184 OK, Exit 0, 126 s, wortgleich |

Die Probe mit .NET 11 lief am 18. Dezember auf dem Zweigstand `9dd9da9`, der main `06f5030` enthält, in einem getrennten Arbeitsbaum. Noch nicht gemessen, weil die Cloud keine Grafikkarte hat: GPU-Framezeiten, FPS-Verteilung und 1 %-Low, Grafikspeicher, Draw Calls mit echtem Treiber, Forward+ (lavapipe liefert kein brauchbares Bild) und der Start der Windows-EXE (Wine stürzt ab). Diese Werte entstehen im Windows-Workflow und auf dem lokalen Rechner (laut GRAFIK.md Legion 5 mit RTX 3060 Laptop). Vergleichsszene für Bilder bleibt der Schaugarten an Tag 74 um 07:38 (siehe [Grafik](GRAFIK.md)).

## Abdeckung der aktiven Bestandteile

Status: offen, in Arbeit, umgesetzt, blockiert, nicht anwendbar. Ein Bestandteil gilt erst mit Prüfbeleg als umgesetzt.

| Bestandteil | Pfad | Ausgangsstand | Zielstand und Änderung | Prüfung | Status |
|---|---|---|---|---|---|
| Spielprojekt 3D | native/Tal (BloomAndProsper.csproj, project.godot, export_presets.cfg) | Godot.NET.Sdk/4.5.1, net8.0, Funktionsliste „4.5“ | Godot.NET.Sdk/4.8.0, net11.0, „4.8“, Import und Szenenformat neu | `einzelnachweis.sh` (Kern, Client, Hilfeziele) | in Arbeit: SDK, Framework und Import umgestellt, Szenenformat offen |
| Gemeinsame Einstellungen | native/Directory.Build.props | net8.0, C# 12 | net11.0, C# 15, NuGetAudit mit `NuGetAuditMode all`; Source-Link-Sperre wegen SHA-256 neu bewerten | alle Projekte bauen | umgestellt; Source-Link-Sperre bleibt bis M11 |
| Feste SDK-Wahl | global.json (fehlte bisher) | keine | SDK 11.0.101 mit `rollForward: latestFeature`, ohne Vorabversionen, im Wurzelverzeichnis | `dotnet --version` in jedem Lauf (Kopfzeile des Protokolls) | umgesetzt |
| Spielkerne | native/Core, native/TalCore | net8.0 | net11.0, keine Regeländerung | Kernlauf | umgestellt |
| Tests | native/TalTests, native/Checks | net8.0 | net11.0 | Kernlauf, Logikprüfung | umgestellt, bauen fehlerfrei |
| Messwerkzeuge | native/Tools/Anbauprobe, Klangprobe, Teichlabor, Wegprobe, Methoden, Lieferprobe, Langzeit | net8.0 | net11.0 | jedes Werkzeug einmal starten | umgestellt, alle sieben bauen ohne Warnung; Methoden läuft in jeder Registerprüfung, Langzeit seit d32bfba wieder über 50 Jahre im Laufzeitvergleich; Startprobe der übrigen offen |
| Prüf- und Bauskripte | native/Tools/einzelnachweis.sh, native/TalTests/Build-Weitental.ps1 und die Python-Werkzeuge mit Versionsangaben (abdeckung, bestand, freigabe, inhalte, labor, mutanten, pflanzen, qualitaet) | 4.5.1 und .NET 8 fest eingetragen | 4.8 und .NET 11, Laufzeitdateien im Paket | Paketprüfung `check_package.py --compare` | umgestellt, Paketprüfung grün |
| Windows-Paket | .github/workflows/windows-paket.yml | Godot 4.5.1, `actions/setup-dotnet@v4` mit 8.0.x | Engine passend zum Godot.NET.Sdk des Tags (ältere Tags weiter mit 4.5.1), `actions/setup-dotnet@v6` mit 8.0.x und 11.0.x, SHA512-Prüfung der Godot-Downloads | Lauf auf windows-latest mit Spieltest | umgestellt; Export und Paketprüfung in der Cloud grün, Lauf auf Windows offen |
| Grafik und Licht | native/Tal (Daylight.cs, SkyLight.cs, LensPass.cs, Shader, Materialien) | 4.5.1-Verhalten | Verhaltensänderungen ausgleichen, neue Funktionen je Profil | Bildmessung der Vergleichsszene, Clientproben `--tal-grafik` | in Arbeit: Himmelsnebel unter Compatibility ausgeglichen, Forward+ offen |
| Spielstände | Speicherstände und Altstand im Spieltest | 1.1.0.0 | unverändert ladbar | Speichern- und Ladeproben im Kern- und Clientlauf, Altstand im Spieltest unter Windows, Langzeitprobe mit `laufzeitvergleich.py` | Kern- und Clientproben grün; Altstand aus 0.2.0.29 im Spielstart der Prüfpipeline unter Windows grün; Spielstand nach 50 Jahren unter .NET 8, 10 und 11 gleich ([Gleichlauf](#gleichlauf-über-net-versionen)) |
| Öffentliche und technische Seiten | README, BUILD_WINDOWS, TESTING, ARCHITECTURE, DEVELOPMENT_STANDARDS, SECURITY, [Spielumfang von A bis Z](../../SPIELUMFANG.md), ROADMAP, PROJECT_STATUS, TECHNICAL_DEBT, FEATURE_REGISTRY über Anforderungen.psv (BP-118) | nennen 4.5.1 | nennen 4.8 und .NET 11, ältere Stände bis 1.1.0.0 mit 4.5.1 und .NET 8 | `dokulinks.py`, Registerprüfungen | Die Umstellung erfasste BUILD_WINDOWS, DEVELOPMENT_STANDARDS, SECURITY, TESTING, ROADMAP, TECHNICAL_DEBT und die frühere CHANGELOG.md. Änderungen je Version stehen bei den [GitHub-Releases](https://github.com/themakina/Bloom-Prosper/releases). Die früheren Messwerte aus PERFORMANCE.md liegen im [Archiv](../../Historie/Dokumentation/README.md). Der Registerbezug unter BP-118 bleibt offen. |
| Lokale Zeilenansicht | `native/Tools/quellblick.py` und `native/Tools/Quellblick/` | Automatisierte Prüfung der HTML-Ausgabe | Eigenständiger Auftrag für den Quellblick | [Suche, Filter und Lesbarkeit bei drei Fensterbreiten](../../TESTING.md#quellblick-prüfen) | Prüfung mit Playwright in Chromium |
| 2D-Client | [Sonnenhof im Git-Verlauf](../../Historie/Dokumentation/README.md) | Godot 4.5.1 | aus der aktiven Projektstruktur entfernt | frühere Fassung im Archiv | historisch |
| Frühere Fassungen | [Quellen und Berichte](../../Historie/Dokumentation/README.md) | Godot 4.5.1 oder .NET 8 | nur noch benötigte Vergleichsdaten und aktive Prüfkette im Arbeitsbaum | Verweise auf feste Commits | historisch |

Die Bestandsaufnahme vor der Bereinigung fand 381 Nennungen von „4.5.1“ in 214 Dateien, davon die meisten in historischen Prüfprotokollen. Aktive Bindungen stehen in der Tabelle.

## Was die Migration im Spiel verändert

Aus den drei offiziellen Anleitungen und den Quellen von Godot, abgeglichen mit dem Code von `61e512b`.

| Änderung | Seit | Stelle im Spiel | Maßnahme |
|---|---|---|---|
| Der Tiefennebel wirkt auch in der Lichtkarte des Himmels, aus der Umgebungslicht und Spiegelungen kommen ([GH-107958](https://github.com/godotengine/godot/pull/107958)) | 4.8 | Himmelsshader `Atmosphere` in native/Tal/SkyLight.cs, Umgebungslicht aus dem Himmel in Daylight.cs | Unter Compatibility ausgeglichen (5477147), siehe [Bildvergleich und Himmelsnebel](#bildvergleich-und-himmelsnebel). Forward+ auf einer Grafikkarte messen |
| Glow mischt standardmäßig mit „Screen“ statt „Soft Light“ und wird heller | 4.6 | native/Tal/Daylight.cs:84 schaltet Glow ohne festen Mischmodus | Unter Compatibility ohne Wirkung: Mit „Soft Light“ bleibt das 4.8-Bild bytegleich. Für Forward+ Mischmodus festlegen oder neu abstimmen, nur auf einer Grafikkarte messbar |
| Volumetrischer Nebel wird physikalisch genauer und heller | 4.6 | Daylight.cs:52–57 und 136 (Dichte, Albedo) | Dichte ausgleichen, nur Forward+ betroffen |
| Szenen ohne `load_steps`, mit eindeutigen Knoten-IDs | 4.6 | alle .tscn und .tres | einmal mit 4.8 neu speichern, als eigener Commit |
| Der Import ergänzt jede Textur um `compress/high_quality_mode`, `mipmaps/preserve_alpha_test_coverage` (aus) und `mipmaps/alpha_test_threshold` | 4.8 | 193 .import-Dateien, vor allem native/Tal/Surfaces, Art und Haven; project.godot bleibt beim Import gleich | übernommen (35f52e3); Alpha-Abdeckung für die Gras- und Farnmaske eingeschaltet (dfec2b0), andere importierte Texturen dienen keinem Alphatest |
| Alt+Enter schaltet Vollbild eingebaut | 4.8 | eigenes F11 an drei Stellen: Main.cs:544, RestWindow.cs:21, Windows.cs:392; kein Konflikt, weil die Tastaturhilfe (Access.cs) Alt-Kombinationen übergeht | Alt+Enter wirkt neben F11 schon jetzt; F11 auf die Aktion `ui_toggle_fullscreen` legen, eine Stelle statt drei |
| `SpinBox.Suffix` veraltet | 4.8 | Controls.cs, `RangeField` | umgesetzt (20d70ee): `SpinBox.Format` mit `%s` und Einheit, Anzeige „110 %“ und „32 °“ vor und nach der Umstellung gleich |
| Ein `CheckButton` mit Rechts-nach-links-Anordnung wächst beim Setzen der Größe nach links | 4.8 | `Field()` in Controls.cs | behoben (feb9d48): erst Größe, dann Lage |
| Tiefenpuffer nach dem transparenten Pass nur mit `access_resolved_depth` | 4.8 | LensPass.cs (Tiefenkopie mit Umgehung für Compatibility 4.5.1) | Shader prüfen, Umgehung wenn möglich entfernen |
| Geräte-IDs für Maus und Tastatur | 4.7 | Eingabe in Main.cs und Fenstern | nicht betroffen: Das Spiel liest `InputEvent.Device` nirgends, project.godot hat keine eigenen Eingabeaktionen und `InputMap` wird nicht verändert |
| Jolt Physics ist Standard nur für neue Projekte | 4.6 | project.godot ohne Physikangabe | bewerten, nicht ohne Messung wechseln |
| Direct3D 12 ist unter Windows Standard nur für neue Projekte | 4.6 | Forward+-Start über Vulkan | bewerten |
| Namen im AnimationPlayer als StringName | 4.6 | keine Verwendung gefunden | nicht betroffen |
| `double` und `float` werden exakt in `decimal` umgewandelt, bisher auf 15 und 7 Stellen gerundet ([.NET 11](https://learn.microsoft.com/en-us/dotnet/core/compatibility/11)) | .NET 11 | Marktpreise mit Nachfrage (Trading.cs), Maschinenmiete (BloomContent.cs), Löhne nach Minuten (CrewWork.cs), Anzeigen von Längen, Litern und Geschwindigkeit im Client | umgesetzt (ce23f68): `Decimals.From` rechnet wie bis .NET 10, siehe [Gleichlauf über .NET-Versionen](#gleichlauf-über-net-versionen) |
| `Math.Round(double, Stellen)` und `MathF.Round(float, Stellen)` runden exakt | .NET 11 | einzige Stelle in den Spielkernen: Kosinus- und Sinustabelle auf 12 Stellen in Footprint.cs:31 | nicht betroffen: Die Tabelle ist unter .NET 8 und 11 an allen 360 Winkeln gleich |
| Gleitkommazahlen werden beim Umwandeln in `byte`, `sbyte`, `short`, `ushort` und `char` begrenzt statt umgebrochen | .NET 11 | Spielkerne: Luftfracht (AirCargo.cs:168) und Windhindernisse (Airflow.cs:214), Client: Bild- und Klangdaten | Spielregeln nicht betroffen, in den Kernen liegen die Werte zwischen 0 und 255. Im Client nicht einzeln geprüft, ein Überlauf ergibt dort jetzt den Randwert statt eines umgebrochenen Werts |

## Neue Engine-Möglichkeiten

Belegt an den offiziellen Seiten zu [Godot 4.6](https://godotengine.org/releases/4.6/) und [Godot 4.7](https://godotengine.org/releases/4.7/), am [Bericht zu Godot 4.8](https://www.gamingonlinux.com/2026/12/godot-4-8-is-out-with-built-in-3d-trails-and-texture-streaming-to-save-vram/) und an den Migrationsanleitungen. Eine Zeile gilt erst mit Implementierung und Beleg als umgesetzt. Wo die Quelle keinen Renderer nennt, steht „zu prüfen“.

| Möglichkeit | Seit | Renderer | Bisher im Spiel | Nutzen für Spielende | Status |
|---|---|---|---|---|---|
| Mipmaps mit erhaltener Alpha-Abdeckung (Importschalter `mipmaps/preserve_alpha_test_coverage`, `Image.GenerateMipmaps`) | 4.8 | beide (beim Import) | Gras- und Farnmaske wurden in der Ferne licht. Die eigenen Mipmaps in Venation.cs:18 (Blattrelief), Thicket.cs:52 (Zweigmuster der Laubkronen, wirkt im Rotkanal und nur bis 95 m), LineArt.cs:132 (Liniensymbole der Oberfläche), Lanes.cs:456 (Wege) und Landscape.cs:146 (Rauschen und Wasserfilm) tragen keine Maske im Alphakanal | dichteres Grün in der Ferne | umgesetzt für die Masken von Gras und Farn (dfec2b0, [Gras und Farn in der Ferne](#gras-und-farn-in-der-ferne)) |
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
| .NET 11 und C# 15 | Godot 4.8 verlangt .NET 10 oder neuer | – | .NET 8 und C# 12 | Laufzeitverbesserungen und Sprachmittel; Leistung nur gemessen werten | umgestellt (abeee89); Rechenzeit und Arbeitsspeicher der Langzeitprobe gemessen, siehe [Gleichlauf über .NET-Versionen](#gleichlauf-über-net-versionen); neue Sprachmittel ungenutzt |
| C#-Profiling mit Tracing-Profilern | 4.6 | – | eigene Messwerkzeuge | Messung häufiger Pfade (Paket M8) | offen |

Nicht anwendbar, weil das Spiel nur für Windows x64 mit Maus, Tastatur und Gamepad-Navigation erscheint: XR und Apple Vision Pro, Android- und iOS-Export, Web-Editor, Bildschirmleser auf Mobilgeräten, Editor-Docks und schwebende Editoransichten. Gamepad-Gyro und Mehrfachberührung am Gamepad bleiben ungenutzt, solange die Gamepad-Steuerung (Navigation.cs) nur Tasten abbildet.

## Stand der Umsetzung

| Paket | Commit | Inhalt | Prüfung | Status |
|---|---|---|---|---|
| M1 Werkzeugkette | 9e97619, abeee89 | Godot.NET.Sdk 4.8.0, project.godot „4.8“, global.json, Build-Weitental.ps1, einzelnachweis.sh, acht Python-Werkzeuge, Windows-Workflow mit Engine je Tag und SHA512-Prüfung. Zuerst net10.0 und C# 14 (9e97619), seit abeee89 net11.0 und C# 15 mit SDK 11.0.100 in global.json und `actions/setup-dotnet@v6` (8.0.x für ältere Tags, 11.0.x). | Lauf [Modernisierung-Linux](Tests31/Modernisierung-Linux.txt) auf abeee89 (Kern, Client und Hilfeziele, .NET SDK 11.0.101, Godot 4.8): 475 OK, dieselben Proben wie der letzte Lauf auf main (Aufschluesselung-Linux). Abweichend sind nur Zeiten und Speicher je Bild im Leerlauf (Hofalltag 7.104 → 6.608 Bytes, Werkzeugleiste 4.416 → 4.160, Schaltflächenmuster 64 → 56). Der Zwischenstand mit .NET 10 auf 4f7e536 war ebenfalls grün. | umgesetzt, Prüflauf grün |
| M2 Import, erster Teil | 35f52e3 | frischer Import mit Godot 4.8: 186 Texturen und 7 glTF-Modelle mit neuen Importschlüsseln, Werte unverändert | im selben Lauf | umgesetzt |
| Fehlerbehebung RTL-Felder | feb9d48 | Felder mit Rechts-nach-links-Anordnung stehen unter 4.8 wieder an ihrem Platz | im selben Lauf, Hilfeziele grün | umgesetzt |
| M3 Himmelsnebel unter Compatibility | 5477147 | Der Himmel wendet unter Compatibility den Himmelsnebel selbst an, wie unter Godot 4.5.1 nur auf den sichtbaren Himmel. Neue globale Shaderwerte `bp_sky_fog` und `bp_sky_sun` in project.godot, gesetzt je Bild in Daylight.cs. | [Bildvergleich](#bildvergleich-und-himmelsnebel), im selben Lauf | umgesetzt unter Compatibility; Forward+ ungemessen |
| Windows-Paket aus der Cloud | eff42be, abeee89 | `Build-Weitental.ps1 -Gezielt` unter Linux mit PowerShell 7.7.1, Godot 4.8 und den Vorlagen 4.8.stable.mono (SHA512 geprüft): 187 s, Exit 0. Das Paket bringt die .NET-Laufzeit 11.0.1 mit (`tfm` net11.0 in BloomAndProsper.runtimeconfig.json), 215 Einträge, 287.902.921 Bytes. | `check_package.py --compare`: alle Zeilen OK, Inhalt bytegleich mit dem Exportverzeichnis | gebaut und geprüft; gestartet in der Prüfpipeline (unten) |
| M11 NuGetAudit | 4f7e536 | `NuGetAuditMode all` in native/Directory.Build.props: keine bekannten Schwachstellen in direkten und transitiven Paketen von Spiel, Kernen, Tests und Prüfungen, auch unter .NET 11 | `dotnet list package --vulnerable --include-transitive` | eingeschaltet |
| Abruf des .NET-SDK in der Cloud | 5fb7394 | native/Tools/dotnet_aus_image.py holt ein SDK aus dem offiziellen Image `mcr.microsoft.com/dotnet/sdk`, prüft jede Schicht gegen ihren SHA-256-Digest und entpackt nur das SDK | Abruf von `11.0` am 18.12.: 12 Schichten geprüft, SDK 11.0.101 mit Laufzeit 11.0.1 | umgesetzt |
| M11 Abhängigkeitsregister und Sperrdateien | d4060dd, 7447491 | [Abhängigkeitsregister](../Hofgarten/Abhaengigkeiten.psv) mit anfangs 24 und nach der damaligen Bereinigung 22 Einträgen mit je 20 Feldern, Prüfwerkzeug native/Tools/abhaengigkeiten.py (Festlegungen, Zielframework, Sperrdateien, erzeugte Übersicht, `--online` gegen NuGet, npm, Node.js, .NET und Git-Tags), NuGet-Sperrdateien des Spiels für Debug und Windows-Export mit `RestoreLockedMode`, native/Tools/godot_holen.py für Godot und Vorlagen passend zum Projekt mit SHA-512 | Lauf [Werkzeugkette-Linux](Tests31/Werkzeugkette-Linux.txt) auf 7447491: 476 OK, die Abhängigkeitsprüfung und dieselben 475 Proben wie der Lauf davor; `--online` am 18.12. ohne Abweichung; Python 3.15.3 und 3.13.18 liefern in allen Registerwerkzeugen dieselben Ergebnisse | umgesetzt |
| M11 Prüfpipeline | d4060dd, 7447491 | Workflow [Prüfung](../../.github/workflows/pruefung.yml) bei Pull Requests, auf main und von Hand, Linux und Windows parallel; Aktionen auf Commits festgelegt, auch im Windows-Workflow; die Laufzeitprobe des Pakets liest die .NET-Hauptversion aus dem Zielframework (vorher fest .NET 8); Sperrdateien nicht mehr in der PCK | Erster Lauf auf d4060dd: Paket gebaut und geprüft, Start nach vier Sekunden mit Code 1 an der Laufzeitprobe. Lauf auf 7447491: Bau und Export 3:44 min, Archiv mit 215 Einträgen, Spielstart mit .NET 11.0.1, Verkauf mit 43,26 € und Altstand aus 0.2.0.29 grün, Windows-Auftrag 6:25 min ([Lauf](https://github.com/themakina/Bloom-Prosper/actions/runs/50202091085)) | umgesetzt; Windows-Start ohne Grafikkarte belegt |
| M12 Archiv | [Festgehaltener Prüfstand](https://github.com/themakina/Bloom-Prosper/blob/ce0899ccd336a80dbc81269c6fc84c034091c3bcee5db8d7982073a8defbf079/docs/Weitental2/MODERNISIERUNG.md#L153) | Die frühere separate Spielfassung ist im Git-Verlauf erhalten. | Der verlinkte Bericht hält Bau, Messwerte, Kasse, Beet und erneutes Laden mit den damaligen Prüfeinschränkungen fest. | abgeschlossen |
| M1 Zahlenfelder ohne veraltete Endung | 20d70ee | `RangeField` in Controls.cs setzt `SpinBox.Format` „%s Einheit“ (Prozentzeichen verdoppelt, ohne Übersetzung) statt `SpinBox.Suffix`; die Bedienungsprobe und `OK Baulage` lesen den angezeigten Text | Clientlauf vor und nach der Umstellung je 184 OK mit „110 %“ und „32 °“; Lauf [Zahlenformat-Linux](Tests31/Zahlenformat-Linux.txt) auf 20d70ee: 476 OK wie der Freigabelauf 1.2.0.0, Übersetzung von native/Tal ohne Warnung | umgesetzt |
| M8 Euro-Beträge wie bis .NET 10 | ce23f68 | `Decimals.From` (native/Core/Decimals.cs) wandelt `double` und `float` wie .NET 8 bis 10 in `decimal` um. Marktpreis, Maschinenmiete, Löhne und elf Stellen in den Anzeigen nutzen nur diesen Weg. Kernprobe `OK Dezimalumrechnung` mit Durchsicht des übersetzten Codes, `ValleyStore.StateDigest` und Feld `state` in der Langzeitprobe, native/Tools/laufzeitvergleich.py | Lauf [Dezimalumrechnung-Linux](Tests31/Dezimalumrechnung-Linux.txt) auf ce23f68: 477 OK, die neue Probe und dieselben 476 wie davor; [Gleichlauf über .NET-Versionen](#gleichlauf-über-net-versionen) | umgesetzt; Client nicht durchsucht |
| M8 Langzeitprobe mit Wetterverlusten | d32bfba | native/Tools/Langzeit rechnet Ernteverluste aus Trockenheit, Fäulnis, Frost und Hagel ein und läuft wieder 50 Jahre durch, vorher brach sie an Tag 396 ab | Lauf [Langzeitprobe-Linux](Tests31/Langzeitprobe-Linux.txt) auf d32bfba: 477 OK wie davor; 50 Jahre mit fünf Höfen unter .NET 8, 10 und 11 | umgesetzt |
| M5 Gras und Farn in der Ferne | dfec2b0 | Gras- und Farnmaske im Alphakanal (`process/channel_remap/alpha`), Import mit `mipmaps/preserve_alpha_test_coverage` und den Schwellen 0,44 und 0,47 der Shader von Wiese und Farn, die jetzt Alpha testen; neue Clientprobe `OK ALPHAABDECKUNG` | Lauf [Alphaabdeckung-Linux](Tests31/Alphaabdeckung-Linux.txt) auf dfec2b0: 478 OK, die neue Probe und dieselben 477 wie davor; Bildvergleich unter Compatibility | umgesetzt; Grafikkarte, Forward+ und Flimmern offen |
| M5 Hochbeete und ebenerdige Beete | 597fb9d | Wahl, Bauphase, Umbau, zusätzlicher Wasserverlust und halbierte Unkrautchance bei Wachstum | [Linux-Lauf](Tests31/Hochbeete-Linux.txt) und [Gartenproben](Tests31/Hochbeete-Garten-Linux.txt) | Geometrie und Spielregeln geprüft, Bildvergleich offen |
| M5 Plattenweg mit Pfützen | c26ea85 | Eigene Pflasterwege mit unregelmäßigen Platten und Moosfugen. Wasser bleibt in Mulden länger sichtbar. | [Linux-Lauf](Tests31/Hofplatten-Linux.txt) und [Gartenprobe](Tests31/Hofplatten-Garten-Linux.txt) | Geometrie geprüft, Sichtvergleich und Grafikleistung offen |
| M5 Blätter und Blütensäume | 819b1cd | Dichteres Blattwerk und fünf Arten am Saum | [Deckung und Stufenwechsel](TESTING.md#blätter-beetformen-und-mischkulturen-unter-linux) | Bildvergleich und GPU-Zeit offen |
| M11 Lizenzhinweise im Paket | c64e222 | `native/Licenses/Godot-COPYRIGHT.txt` aus Godot 4.8-stable statt 4.5.1, `Dotnet-THIRD-PARTY-NOTICES.txt` aus dem Laufzeitpaket `Microsoft.NETCore.App.Runtime.win-x64` 11.0.1 statt .NET 8, jeweils bytegleich. `abhaengigkeiten.py --online` vergleicht Hinweise und Lizenztexte von Godot und der .NET-Laufzeit mit der festgelegten Version | `--online` ohne Abweichung, Gegenprobe mit den alten Dateien meldet zwei Abweichungen; Windows-Paket in der Prüfpipeline | umgesetzt |

**Behobener Fehler unter Godot 4.8 (feb9d48):** Die Prüfung der Hilfeziele (`--tal-hilfeziele`) meldete fünf Umschalter außerhalb des Bildschirms: Kontrast, Bewegung und Hinweistöne in den Einstellungen, „Nur im Spiel“ im Inhaltsfenster und „Herkunft belegt“ in der Qualitätsprüfung. Alle fünf sind `CheckButton` mit Rechts-nach-links-Anordnung. Seit Godot 4.8 wächst ein solches Feld beim Setzen der Größe nach links. `Field()` in Controls.cs setzte erst die Lage, dann die Größe, dadurch rutschte jedes Feld um seine Breite nach links. Jetzt setzt es erst die Größe, dann die Lage.

Seit 20d70ee zeigen die Zahlenfelder ihre Einheit über `SpinBox.Format` statt des in 4.8 veralteten `SpinBox.Suffix`. Mit `%s` setzt Godot die Zahl so ein, wie das Feld sie ohne Format zeigt. Eigene Zahlformate wie `%d` oder `%0.2f` hätten Nachkommastellen anders dargestellt. Eine Anzeigeprobe liest „110 %“ und „32 °“ und lief mit beiden Fassungen grün, das Spiel übersetzt ohne Warnung. Der Zielrahmen `net11.0` steht in 27 Pfadangaben aktiver Skripte und Anleitungen. `abhaengigkeiten.py` meldet jede, die nicht zum Register passt. Ihn an einer Stelle abzulesen, bleibt offen.

### Bildvergleich und Himmelsnebel

**Messweg.** Der Schaugarten an Tag 74 um 07:38 wird unter Compatibility in der Darstellung Ultra+ mit 836 × 470 Bildpunkten gerendert, unter Linux mit Softwaredarstellung (llvmpipe). Dazu dient eine nicht eingecheckte Probe in native/Tal/Playthrough.cs vor der Zeile für `--tal-grafik`: Bei `--tal-vergleich` lädt sie `LoadWorld(Example())`, setzt `World.MorningView(V)`, wartet 16 Bilder und speichert das Bild des Viewports als PNG. Gemessen wird im mittleren Viertel der Bildfläche (halbe Breite und Höhe), nach Luminanz sortiert: Schatten sind das dunkelste Viertel der Bildpunkte, Mitten das mittlere, Lichter das hellste, jeweils als mittleres RGB von 0 bis 1. Dazu kommen die mittlere Luminanz des ganzen Bildes (0 bis 255), die mittlere Abweichung je Bildpunkt und Kanal und der Anteil der Bildpunkte, die in einem Kanal um mehr als 8 von 255 abweichen. Das Zielbild wird dafür mit Lanczos auf 836 × 470 verkleinert. Diese Bänder sind nur untereinander vergleichbar, nicht mit den früheren Messungen gegen das Zielbild im Abschnitt [Grafik auf Zielbild-Niveau](#grafik-auf-zielbild-niveau).

| Bild | Luminanz | Schatten | Mitten | Lichter |
|---|---|---|---|---|
| Godot 4.5.1 (main `06f5030`) | 90,06 | 0,205/0,194/0,108 | 0,405/0,402/0,241 | 0,689/0,668/0,461 |
| Godot 4.8 ohne Ausgleich (`b353337`) | 95,13 (+5,6 %) | 0,234/0,217/0,123 | 0,440/0,434/0,260 | 0,722/0,696/0,488 |
| Godot 4.8 mit Ausgleich (`5477147`) | 90,04 (−0,02 %) | 0,206/0,196/0,109 | 0,406/0,404/0,242 | 0,684/0,663/0,454 |
| Zielbild | 87,53 | 0,207/0,183/0,099 | 0,398/0,393/0,223 | 0,715/0,691/0,483 |

Gegen Godot 4.5.1 sinkt die mittlere Abweichung je Bildpunkt mit dem Ausgleich von 7,06 auf 3,21 von 255, der Anteil der Bildpunkte mit mehr als 8 Stufen Abweichung von 30,4 % auf 8,2 %. Die mittlere Abweichung der neun Bandwerte vom Zielbild beträgt 0,014 unter Godot 4.5.1, 0,025 unter Godot 4.8 ohne Ausgleich und 0,017 mit Ausgleich. Es sind Einzelmessungen einer Szene, Vergleichsbilder liegen nicht im Repository.

**Ursache.** Seit Godot 4.8 ([GH-107958](https://github.com/godotengine/godot/pull/107958), „Use non-volumetric fog in WorldEnvironment sky reflections“) wendet der Himmelsshader des Compatibility-Renderers den Tiefennebel auch beim Rendern der Lichtkarte des Himmels an. In `sky.glsl` von Godot 4.5.1, 4.6 und 4.7 lautet die Bedingung `!defined(DISABLE_FOG) && !defined(USE_CUBEMAP_PASS)`, in 4.8 nur noch `!defined(DISABLE_FOG)`. Das Spiel nimmt sein Umgebungslicht aus dem Himmel (Anteil 0,61 bei Ultra+) und nebelt den Himmel stark (`FogSkyAffect` 0,38, Sonnenstreuung 0,115). Dadurch wurde das Umgebungslicht heller. Glow ist nicht die Ursache: Mit dem alten Mischmodus „Soft Light“ bleibt das 4.8-Bild bytegleich.

**Ausgleich (5477147).** Der Himmelsshader `Atmosphere` in SkyLight.cs schaltet unter Compatibility den Nebel der Engine mit `render_mode disable_fog` ab und rechnet denselben Himmelsnebel selbst, aber nur außerhalb des Durchgangs für die Lichtkarte (`AT_CUBEMAP_PASS`). Daylight.cs übergibt dazu je Bild die Nebelfarbe mit Stärke und den Sonnenanteil mit Luftperspektive als globale Shaderwerte `bp_sky_fog` und `bp_sky_sun`. Die Formel folgt `fog_process` im Himmelsshader von Godot 4.8 einschließlich der kubischen sRGB-Näherung des GL-Renderers. Unter Forward+ bleibt der Nebel der Engine. Ob Forward+ von derselben Änderung betroffen ist, lässt sich nur auf einer Grafikkarte messen. Der Rest von etwa 8 % abweichenden Bildpunkten ist über das Bild verteilt. Er blieb in der Zerlegung (Linsenpass, Nebel, Umgebungslicht, Spiegelung, Tonemapping und Schatten einzeln abgeschaltet) in derselben Größe und stammt aus weiteren kleinen Änderungen der Engine.

### Gleichlauf über .NET-Versionen

**Befund.** .NET 11 wandelt `double` und `float` exakt in `decimal` um ([Änderungen in .NET 11](https://learn.microsoft.com/en-us/dotnet/core/compatibility/11), „Decimal and BigInteger floating-point conversions are correctly rounded“). Bis .NET 10 behielt die Umwandlung 15 signifikante Stellen bei `double` und 7 bei `float`. Aus `(decimal)0.955` wurde 0,955, unter .NET 11 ist es 0,9549999999999999600319711134, und `Euro.Round` ergibt 0,95 statt 0,96 €. Einen Schalter für das alte Verhalten gibt es nicht. Den Wert mit „G15“ zu formatieren und wieder einzulesen, trifft das alte Ergebnis nicht immer: Bei 37.380 von 2.000.000 Zufallswerten wich die 15. Stelle ab. Aufgefallen ist das beim Laufzeitvergleich: Dieselbe übersetzte Langzeitprobe ergab unter .NET 8.0.34 und 10.0.16 nach fünf Jahren denselben Spielstand, unter .NET 11.0.1 einen anderen. Ein Durchlauf aller Marktpreise (jede Ware des Markts, Nachfrage 0,400 bis 1,600 in Tausendsteln, drei Güten, zusammen 205.371 Preise) fand 1.501 Preise, die unter .NET 11 einen Cent niedriger lagen, keinen höheren. Dieselbe Umwandlung steckte in der Maschinenmiete, in Löhnen nach Minuten und an elf Stellen in den Anzeigen des Clients. Die Spielkerne der Freigabe 1.2.0.0 rechnen so, ohne Absturz und ohne ungültigen Betrag. Die beiden anderen Verhaltensänderungen von .NET 11 betreffen die Spielregeln nicht, siehe [Was die Migration im Spiel verändert](#was-die-migration-im-spiel-verändert).

**Umsetzung (ce23f68).** `Decimals.From` in native/Core/Decimals.cs bildet `VarDecFromR8` und `VarDecFromR4` aus System.Decimal von .NET 8 bis 10 nach ([MIT-Lizenz](../../native/Licenses/Dotnet-LICENSE.txt)): auf 15 und 7 Stellen skalieren, zur geraden Ziffer runden, Nullen wie damals kürzen. An 4.400.129 Werten je Typ, darunter Randwerte, zufällige Bitmuster und viele Halbwerte, ergibt es unter .NET 8.0.34, 10.0.16 und 11.0.1 dieselben Werte samt Stellenzahl wie die eingebaute Umwandlung unter .NET 8.0.34. Markt (Trading.cs), Maschinenmiete (BloomContent.cs), Löhne (CrewWork.cs) und die Anzeigen im Client wandeln nur noch darüber um, danach sind alle 205.371 Marktpreise unter .NET 11 und 8 gleich. Umwandlungen aus ganzen Zahlen bleiben, sie sind exakt. Die Kernprobe `OK Dezimalumrechnung` prüft bekannte Werte und liest den übersetzten Code jeder Methode in Bloom.Core und Tal.Core. Sie meldet `decimal.op_Explicit`, den `decimal`-Konstruktor und `Convert.ToDecimal` mit `double` oder `float` und fand eine absichtlich eingesetzte Umwandlung in den Löhnen. Konstanten wie `(decimal)0.1` rechnet schon der Compiler um, deshalb verlangt der [Entwicklungsstandard](../../DEVELOPMENT_STANDARDS.md) dort `decimal`-Literale. Die Erfolgsmeldungen des Kern- und Clientlaufs waren vor und nach der Umstellung gleich, ihre Szenarien treffen keinen der betroffenen Preise.

**Messweg.**

```bash
python3 -B native/Tools/laufzeitvergleich.py --dotnet /usr/lib/dotnet --dotnet /home/user/tools/dotnet11 --jahre 50 --wiederholungen 3 --commit d32bfba
```

Das Werkzeug packt Spielkerne und Langzeitprobe eines Commits zweimal aus, übersetzt sie einmal für net11.0 mit C# 15 und einmal für net8.0 mit C# 12 und lässt die net8.0-Fassung unter jeder gefundenen Laufzeit ab .NET 8 laufen (`dotnet exec --fx-version`), die net11.0-Fassung unter .NET 11, im Wechsel. Die Langzeitprobe spielt fünf Höfe über je 2.800 Spieltage und speichert und lädt jedes Jahr. Verglichen wird `ValleyStore.StateDigest`, die SHA-256-Prüfsumme des Spielstands ohne Kompression. Rechenzeit ist die Summe der fünf Höfe im Prozess, Prozess die ganze Dauer samt Start, Arbeitsspeicher der Höchstwert des Prozesses. Umgebung: Linux-Cloud mit 4 Kernen und 16 GB ohne weitere Last, .NET 8.0.34 und 10.0.16 aus den Ubuntu-Paketen, 11.0.1 aus dem SDK-Image.

**Ergebnis am 18. Dezember 2026** (d32bfba, 50 Jahre, 3 Wiederholungen):

| Fassung | Rechenzeit Median (Spanne) | Prozess | Arbeitsspeicher | Spielstand | Datei |
|---|---|---|---|---|---|
| net8.0 unter .NET 8.0.34 | 43,0 s (40,9–44,1) | 43,2 s | 182 MiB | 8d61aad99759 | 8cfd0c6ba0e2 |
| net8.0 unter .NET 10.0.16 | 41,2 s (39,4–43,0) | 41,3 s | 196 MiB | 8d61aad99759 | d884c514b365 |
| net8.0 unter .NET 11.0.1 | 39,3 s (38,8–40,3) | 39,3 s | 191 MiB | 8d61aad99759 | d884c514b365 |
| net11.0 unter .NET 11.0.1 | 39,2 s (37,9–40,1) | 39,3 s | 185 MiB | 8d61aad99759 | d884c514b365 |

Alle zwölf Läufe enden mit demselben Spielstand. Die Spielstanddatei ist unter .NET 10 und 11 gleich, unter .NET 8 schreibt Brotli für denselben Inhalt andere Bytes. In dieser Messung rechnet .NET 11 rund 9 % kürzer als .NET 8 (Median 39,2 statt 43,0 s, die Spannen überschneiden sich nicht), .NET 10 liegt dazwischen. Beim Arbeitsspeicher zeigt sich kein klarer Unterschied. Es sind drei Wiederholungen auf einer Cloud-Maschine, gemessen ist nur die Simulation kleiner Höfe, keine Bildrate.

**Gegenprobe.** Derselbe Stand mit den direkten Umwandlungen in Markt, Maschinenmiete und Löhnen (nicht eingecheckter Commit) meldet über fünf Jahre „Gleichlauf · nein · abweichender Spielstand in net8.0 unter 11.0.1, net11.0 unter 11.0.1“ und endet mit Exit 1. Mit `Decimals.From` gleicht der Spielstand nach fünf Jahren unter allen Laufzeiten dem früheren Stand unter .NET 8.

**Langzeitprobe.** Über fünf Jahre hinaus brach die Langzeitprobe vor d32bfba beim gedüngten dichten Hof an Tag 396 ab, weil sie Frostverluste nicht kannte, siehe [Langzeitprobe mit Wetterverlusten](TESTING.md#langzeitprobe-mit-wetterverlusten-unter-linux).

**Grenzen.** Gemessen ist nur unter Linux x64, nicht unter Windows. Der Client (native/Tal) wird nicht durchsucht, dort beträfe eine direkte Umwandlung nur die letzte Stelle einer Anzeige. Vor jedem Wechsel der .NET-Version und nach Änderungen an Markt, Löhnen oder Spielstand das Werkzeug erneut laufen lassen.

### Gras und Farn in der Ferne

**Befund.** Die fotografierten Grashalme am Wiesenrand (`grass_bermuda_01_alpha_1k.jpg`, Shader der Wiese in Landscape.cs) und die Farnwedel (`fern_02_alpha_1k.jpg`, Shader `FROND` in HavenModels.cs) sind Flächen mit einer Maske. Der Shader verwirft beim Gras alles unter 0,44, beim Farn alles unter 0,47. Aus der Ferne liest die Grafikkarte kleinere Mip-Stufen. Beim einfachen Verkleinern mitteln sich die dünnen Halme mit dem Hintergrund und fallen unter die Schwelle: Die Grasmaske deckt in Stufe 5 nur noch ein Fünftel ihrer vollen Fläche und ab Stufe 6 nichts mehr, die Farnmaske ab Stufe 7 nichts mehr (Tabelle unten). Andere importierte Texturen dienen keinem Alphatest. Baumkronen testen Rauschen und mischen ein Zweigmuster nur bis 95 m ein, Blattkanten (LeafSurface.cs) und Obstbäume (OrchardTree.cs) rechnen ihren Rand aus Formeln.

**Umsetzung (dfec2b0).** Godot 4.8 erhält beim Import die Deckung beim Alphatest je Mip-Stufe: `mipmaps/preserve_alpha_test_coverage` mit `mipmaps/alpha_test_threshold` ([Image.generate_mipmaps](https://github.com/godotengine/godot/blob/4.8-stable/doc/classes/Image.xml), [Texturimport](https://github.com/godotengine/godot/blob/4.8-stable/editor/import/resource_importer_texture.cpp)). Die Engine schätzt die Deckung jeder Stufe aus 4 × 4 Punkten je Texelzelle und skaliert Alpha in zehn Halbierungsschritten, bis sie der vollen Größe entspricht. Das wirkt nur auf den Alphakanal. Die Masken liegen in Rot, deshalb kopiert der Import Rot zusätzlich nach Alpha (`process/channel_remap/alpha=0`), die Schwelle steht wie im Shader auf 0,44 und 0,47, und beide Shader testen Alpha statt Rot. Rot bleibt die Kette ohne Ausgleich.

**Messung.** Die Clientprobe `OK ALPHAABDECKUNG` (ArtChecks.cs, `MaskCoverageChecks`) liest die importierten Masken, rechnet die Deckung bilinear wie die Grafikkarte mit 4 × 4 Punkten zwischen je zwei Texelzeilen und -spalten und verlangt in den Stufen 1 bis 6 höchstens 20 % Abweichung von der vollen Größe. Anteil der Fläche über der Schwelle in Prozent:

| Stufe | Bildpunkte | Gras ohne Ausgleich | Gras mit Ausgleich | Farn ohne Ausgleich | Farn mit Ausgleich |
|---|---|---|---|---|---|
| 0 | 1024 | 6,8 | 6,8 | 15,5 | 15,5 |
| 3 | 128 | 6,6 | 6,7 | 16,6 | 15,5 |
| 4 | 64 | 4,1 | 6,9 | 16,8 | 15,6 |
| 5 | 32 | 1,5 | 7,4 | 15,9 | 15,6 |
| 6 | 16 | 0,0 | 7,7 | 11,6 | 16,0 |
| 7 | 8 | 0,0 | 9,1 | 0,0 | 16,6 |

**Bild.** Messweg wie unter [Bildvergleich und Himmelsnebel](#bildvergleich-und-himmelsnebel), vor und nach der Änderung mit sonst gleichem Stand. Dazu kommen zwei Blicke über die Wiese von derselben Morgenansicht aus, gedreht um 0,34 rad, mit 0,16 rad Neigung aus 7,5 m und mit 0,27 rad Neigung aus 24 m:

| Ansicht | Luminanz vorher → nachher | Bildpunkte mit mehr als 8 Stufen Abweichung | Farbbänder |
|---|---|---|---|
| Vergleichsszene (Schaugarten, Tag 74, 07:38) | 90,04 → 89,80 | 1,35 % | gleich bis auf 0,001 |
| Wiese aus 24 m | 95,98 → 95,74 | 1,58 % | gleich bis auf 0,001 |
| Flacher Blick aus 7,5 m | 86,12 → 86,06 | 0,33 % | gleich bis auf 0,001 |

Die Abweichungen liegen auf Halmen und Wedeln in mittlerer Entfernung, die vorher fehlten. Der Vorher-Stand der Vergleichsszene gleicht dem Wert „Godot 4.8 mit Ausgleich“ in der Tabelle oben, die Messung ist also wiederholbar. Vergleichsbilder und die Kameraprobe liegen nicht im Repository.

**Kosten.** Mit Alphakanal speichert der Import die beiden Masken als BC3 statt BC1, je 1.398.180 statt 699.116 Byte samt Mip-Stufen, zusammen rund 1,4 MB mehr im Paket und im Grafikspeicher.

**Grenzen.** Geprüft ist nur unter Linux mit Compatibility ohne Grafikkarte. Forward+, Windows mit Grafikkarte und ein mögliches Flimmern dichterer Halme in Bewegung sind ungeprüft. Die Schwelle steht doppelt, in der .import-Datei und im Shader, siehe [offene Risiken](../../TECHNICAL_DEBT.md).

### Lizenzhinweise im Windows-Paket

**Befund.** `Build-Weitental.ps1` legt den Ordner `native/Licenses` neben das Spiel. Seit 1.2.0.0 enthält das Paket die Engine aus Godot 4.8 und die .NET-Laufzeit 11.0.1, die Hinweise stammten aber noch aus dem Stand vor der Modernisierung: `Godot-COPYRIGHT.txt` war die Drittanbieterliste von Godot 4.5.1, `Dotnet-THIRD-PARTY-NOTICES.txt` die Fassung der Laufzeit 8. In der Liste von Godot 4.8 sind unter anderem dr_libs, GamepadMotionHelpers, OffsetAllocator, re-spirv und die Grundlage von Trail3D hinzugekommen, MiniMP3 und mikktspace sind entfallen. Die Hinweise der Laufzeit 11 sind rund 30 KB länger. Die Lizenztexte von Godot und .NET selbst sind gleich geblieben. Die Pakete 1.2.0.0 bis 1.4.0.0 enthalten noch die alten Hinweise, ab 1.5.0.0 sind sie korrigiert.

**Umsetzung (c64e222).** Beide Dateien sind bytegleich mit `COPYRIGHT.txt` des Tags `4.8-stable` und mit `THIRD-PARTY-NOTICES.TXT` aus `Microsoft.NETCore.App.Runtime.win-x64` 11.0.1, dem Laufzeitpaket, das der Export einbindet. `abhaengigkeiten.py --online` lädt zur festgelegten Version der Zeilen `godot` und `dotnet-laufzeit` `COPYRIGHT.txt` und `LICENSE.txt` von Godot sowie `THIRD-PARTY-NOTICES.TXT` und `LICENSE.TXT` aus dotnet/runtime und vergleicht sie ohne Zeilenenden mit `native/Licenses`. Eine Abweichung zählt wie eine neuere Version. Mit den Dateien aus dem Stand davor meldet der Abgleich zwei Abweichungen. Bei jedem Wechsel von Godot oder der .NET-Laufzeit gehören die neuen Hinweise in denselben Commit ([Abhängigkeiten und Versionen ändern](../../TESTING.md#abhängigkeiten-und-versionen-ändern)).

**Grenzen.** Abgeglichen werden nur Godot und die .NET-Laufzeit. Die Schriften und die Texturen von Poly Haven haben eigene Lizenzdateien, die Sprachmodelle lädt das Startskript erst auf Wunsch, ihre Lizenzen sind im Register noch nicht einzeln erfasst.

## Grafik auf Zielbild-Niveau

Die Projektleitung wünscht sich am 17. Dezember 2026, dass die Grafik das Niveau des [Zielbilds](../vision/Bloom-Prosper-Premium-UI-Target.png) erreicht (1.672 × 941 Pixel, Sommermorgen nach Regen). Die Messlatte ist das Zielbild selbst, als Ergänzung dient das [Konzeptbild Sommermorgen](Konzept-Sommermorgen.png) aus [GRAFIK](GRAFIK.md). Verglichen wird immer dieselbe Szene: der Schaugarten an Tag 74 um 07:38, also Sommer, Jahr 2, mit einer Sonnenhöhe von 0,524. Gemessen werden die mittleren Farbwerte von Schatten, Mitten und Lichtern in der Bildmitte. Zielbild: 0,157/0,141/0,077 · 0,368/0,353/0,200 · 0,707/0,669/0,457. Stand nach dem goldenen Morgenlicht (PR 2): 0,159/0,150/0,079 · 0,378/0,362/0,208 · 0,677/0,651/0,437. Die Bildleiste und die Fenster entsprechen dem Zielbild schon weitgehend. Die Lücken liegen in der Spielwelt.

Das volle Zielbild ist nur im Forward+-Profil Ultra+ erreichbar, weil Kontaktschatten, Spiegelungen im Bildraum und volumetrischer Nebel dort allein laufen. Compatibility bekommt alle Bildbestandteile (Hochbeete, Weg, Pflanzen, Laubrahmen, Decals, Lichtstrahlen aus dem Linsenpass), aber ohne diese drei Effekte. Bilder für den Vergleich entstehen in der Cloud nur unter Compatibility. Forward+ wird auf dem Zielgerät geprüft. Vergleichsbilder werden nicht ins Repository übernommen.

| Paket | Lücke zum Zielbild | Umsetzung mit Godot 4.8 | Renderer | Prüfung | Status |
|---|---|---|---|---|---|
| G1 Hochbeete | Freilandbeete wahlweise mit hohem Holzrahmen | Die Krume liegt 26 cm höher. Die Rahmenoberkante liegt bei rund 38 cm. Gleich hohe Nachbarn teilen eine offene Kante. Pflanzen, Markierungen, Kameraziel und Auswahl folgen der Bauart. [Anlage und Umbau](SPIELTIPPS.md#welches-beet-passt-zu-meinem-hof) | beide | [Linux-Proben](TESTING.md#zwei-beetarten-im-freiland-unter-linux) für Geometrie, Bedienung und Schritte | Spielcode und [Windows-Start](https://github.com/themakina/Bloom-Prosper/actions/runs/50341672436) geprüft, Bildabnahme offen |
| G2 Plattenweg mit Pfützen | Unregelmäßige Steinplatten mit Moosfugen und spiegelnden Pfützen | Vier wiederverwendbare Plattenmuster mit abgeschrägten Kanten und der vorhandenen Steintextur. Das Wegmaterial legt Moos und Feuchte in Weltkoordinaten auf die Oberfläche. Die Höhe der Steine beeinflusst den Wasserfilm. | Beide, zusätzliche Reflexion im Bildraum unter Forward+ bei hohen Spiegelungsstufen | [Anschlüsse und Material](TESTING.md#hofplatten-und-weganschlüsse-unter-linux) und [Messweg mit Bildausgabe](../../TESTING.md#licht-und-pflaster-im-schaugarten-messen) | Spielcode c26ea85, Sichtvergleich und Aufwand je Zielgerät offen |
| G3 Dichtere Bepflanzung | Üppige Beete, Wildblumen mit Lavendel, Mohn und Margeriten am Rand | mehr Instanzen über MultiMesh, Wildblumensäume, Mipmaps mit Alpha-Abdeckung gegen lichte Ferne, bessere LOD-Erzeugung seit 4.6 | beide | Draw Calls, sichtbare Instanzen und Bildzeit je Profil vor und nach dem Paket | Masken von Gras und Farn mit Alpha-Abdeckung umgesetzt (dfec2b0); Blätter und Wildblumensäume in mehreren Detailstufen umgesetzt (819b1cd). Vergleich auf Zielhardware offen |
| G4 Laub als Bildrahmen | Baumkronen und Äste rahmen den oberen Bildrand, rechts Äpfel | Vordergrundlaub an der Kamera, im Wind bewegt, mit Alpha-Abdeckung, abschaltbar für freie Sicht | beide | Bildvergleich; Bedienung darf nicht verdeckt werden | offen |
| G5 Lichtstrahlen | sichtbare Strahlen durch das Laub links oben | vorhandene Strahlen im Linsenpass (LensPass.cs) verstärken; unter Forward+ volumetrischer Nebel, nach der Änderung in 4.6 neu abgestimmt; Kontaktschatten für feine Schatten unter Pflanzen | Strahlen beide, Nebel und Kontaktschatten nur Forward+ | Bildvergleich, Farbwerte | offen |
| G6 Materialien | Glas des Gewächshauses, Moos auf dem Schieferdach, verwittertes Holz | Moos als Decals, Glas mit Spiegelung, Texture Streaming für hochauflösende Karten im Profil Ultra | Decals beide, Streaming nur Forward+ | Grafikspeicher je Profil | offen |
| G7 Kleine Lebenszeichen | Vögel auf dem Dachfirst, Eimer und Sitzplatz mit Topfpflanzen | einfache Bewegungen ohne Skelett, vorhandene Poly-Haven-Gegenstände | beide | Clientproben | offen |

Als Nächstes G1 bis G3 auf Zielhardware mit der Referenzansicht vergleichen. Danach G5, dann G4, G6 und G7. Jedes Paket bekommt einen eigenen Prüflauf und landet einzeln über die Merge-Reihe.

## Technische Infrastruktur und Abhängigkeiten

Die maschinenlesbare Quelle ist das [Abhängigkeitsregister](../Hofgarten/Abhaengigkeiten.psv), die lesbare [Übersicht](../Hofgarten/ABHAENGIGKEITEN.md) entsteht daraus mit `python3 -B native/Tools/abhaengigkeiten.py --schreiben`. Je Komponente stehen dort Zweck, bisherige, festgelegte und neueste stabile Version mit Prüfdatum, Ziel, Stand, Quelle, Lizenz, Support, Sicherheit, Abhängigkeiten, Kompatibilität, Nutzen, Prüfung, Grenzen und die Stellen im Repository, an denen die Version steht. `abhaengigkeiten.py` prüft jede dieser Stellen, das Zielframework und die NuGet-Sperrdateien, mit `--online` auch die neuesten Versionen an den offiziellen Quellen. Ziel ist jeweils die neueste stabile Version, Beta-, Alpha-, Vorschau- und Nightly-Versionen sind ausgeschlossen. Eine ältere Zielversion steht mit ihrer Begründung im Register.

Stand 20. Dezember 2026 · Godot 4.8, Godot.NET.Sdk 4.8.0, das .NET SDK 11.0.101 mit der Laufzeit 11.0.1, C# 15, Python 3.15.3 und Node.js 26.15.1 in der Prüfpipeline sowie die Aktionen setup-dotnet 6.1.0, setup-python 7.1.0 und setup-node 7.2.0 sind festgelegt und geprüft, die Aktionen auf ihren Commit. Blender 5.3.1 und Git 2.56.1 sind unter Linux geprüft. Das Startskript verwendet den CPU-Build b13368 von llama.cpp 1.2.0. Der native Windows-Modellstart bleibt offen. PowerShell 7.7.1 baut das Windows-Paket in der Cloud. Die Pipeline nutzt die Version des Windows-Runners (7.6.11), weil Spieltest.ps1 und das Startskript bei Spielenden auch unter Windows PowerShell 5.1 laufen sollen. Für die [Prüfung der lokalen Zeilenansicht](../../TESTING.md#quellblick-prüfen) ist Playwright 1.66.1 mit Sperrdatei unter `native/Tools/Quellblick/` festgelegt. Der Abgleich am 20. Dezember 2026 fand an den offiziellen Quellen keine neuere stabile Version, auch nicht bei den NuGet- und npm-Paketen (keine bekannten Schwachstellen), den Runner-Images und den Schriften Fraunces und Nunito. Veraltet waren nur die [Lizenzhinweise im Windows-Paket](#lizenzhinweise-im-windows-paket).

Sicherheit: NuGetAudit ist in native/Directory.Build.props mit `NuGetAuditMode all` an, die Pipeline bricht die Wiederherstellung bei bekannten Schwachstellen ab mittlerer Schwere ab. Die NuGet-Sperrdateien des Spiels halten SHA-512 je Paket fest, wiederhergestellt wird nur im gesperrten Modus. Aktionen sind auf Commits festgelegt, `abhaengigkeiten.py --online` prüft, ob ihr Tag noch auf diesen Commit zeigt. Godot und Exportvorlagen werden gegen die SHA-512-Summen der Godot-Releases geprüft (`native/Tools/godot_holen.py`), das .NET-SDK in der Cloud gegen die SHA-256-Digests des Images. `npm audit` prüft die Pakete des Quellblicks in der Pipeline, Abbruch ab mittlerer Schwere. Offen sind automatische Sicherheitsupdates. Auf dem lokalen Rechner wird nichts ohne seine Zustimmung installiert.

## Arbeitspakete

Jedes Paket bekommt eigene Commits, einen eigenen Prüflauf nach [TESTING](../../TESTING.md#prüflauf-nach-einer-änderung-am-spiel) und landet über die Merge-Reihe. Die Spielregeln bleiben unverändert. Die Phasen des Auftrags stehen unter [Auftrag und Phasen](#auftrag-und-phasen).

1. **M0 Ausgangssicherung und Messung (Phase 1).** Zweig von main `61e512b`, Messung oben. Die Probe mit Godot 4.8 und .NET 10 änderte nur BloomAndProsper.csproj und Directory.Build.props und lief in einem getrennten Arbeitsbaum. Stand: erledigt bis auf die GPU-Werte.
2. **M1 Werkzeugkette (Phase 2).** global.json, Directory.Build.props, Godot.NET.Sdk 4.8.0, net11.0 und C# 15 in allen aktiven Projekten, Skripte und Workflow auf 4.8 und .NET 11. Stand: umgesetzt, seit 20d70ee übersetzt das Spiel ohne Warnung.
3. **M2 Projekt- und Szenenformat (Phase 2).** Import mit 4.8, Funktionsliste „4.8“, Szenen und Ressourcen neu speichern, `.uid`-Dateien. Prüfung: Import ohne Fehler, Clientproben. Stand: Import umgesetzt, Szenenformat offen.
4. **M3 Verhaltensänderungen ausgleichen (Phase 4).** Himmelsnebel, Glow, volumetrischer Nebel, Vollbild-Taste, Tiefenpuffer, Eingabegeräte. Prüfung: Bildmessung der Vergleichsszene vorher und nachher, Clientproben. Stand: Himmelsnebel unter Compatibility umgesetzt, eine automatische Probe dafür fehlt.
5. **M4 Spielstände und Langzeit (Phase 2).** Altstände laden, Langzeit- und Lastszenarien gleich wie vorher. Hängt an M2.
6. **M5 Grafik auf Zielbild-Niveau (Phase 4).** Pakete G1 bis G7 aus dem Abschnitt [Grafik auf Zielbild-Niveau](#grafik-auf-zielbild-niveau), jedes mit Bildvergleich der Vergleichsszene. Hängt an M3. Bei G1 sind Bauart und Umbau umgesetzt (597fb9d), der Bildvergleich steht aus. Bei G2 sind Steinplatten, Fugen und Nässe umgesetzt (c26ea85). Bei G3 ergänzen dichteres Blattwerk und Blütensäume (819b1cd) die Alpha-Abdeckung der Gras- und Farnmasken (dfec2b0, [Gras und Farn in der Ferne](#gras-und-farn-in-der-ferne)).
7. **M6 Grafikprofile (Phase 4).** Compatibility, Forward+ mit Vulkan und Forward+ mit Direct3D 12 getrennt, Texture Streaming und Kontaktschatten nur im Forward+-Profil, Profilprüfung je Renderer, Zielrechner unter anderem Legion 5 mit RTX 3060 Laptop. Hängt an M3.
8. **M7 Figuren, Tiere, Physik, Oberfläche, Blender (Phasen 5 und 6).** Blender 5.3, Skelette und IK, Decals, Trail3D, Control-Animationen, Jolt-Vergleich. Hängt an M3.
9. **M8 Leistung (Phase 7).** gleiche Szenarien wie M0 mit .NET 11, Allokationen in häufigen Pfaden. Hängt an M1. Stand: Euro-Beträge wie bis .NET 10 (ce23f68), Langzeitprobe wieder 50 Jahre lauffähig (d32bfba), Gleichlauf, Rechenzeit und Arbeitsspeicher unter .NET 8, 10 und 11 gemessen ([Gleichlauf über .NET-Versionen](#gleichlauf-über-net-versionen)). Offen: Zeiten je Probe im Kern- und Clientlauf vergleichen, Allokationen in häufigen Pfaden, Bildrate auf einer Grafikkarte.
10. **M9 Register und Seiten (alle Phasen).** Teilfunktionen unter BP-118 und BP-113, aktive Seiten auf 4.8 und .NET 11. Begleitet jedes Paket.
11. **M11 Werkzeuge, Sicherheit und Abhängigkeitsregister (Phasen 1, 3, 8 und 10).** Registerquelle für Abhängigkeiten mit Prüfwerkzeug, Sperrdateien, Prüfpipeline für Pull Requests mit Windows-Bau, Spielstart und Quellblick, Prüfsummen, festgelegte Versionen für Python, Blender, PowerShell, Git, llama.cpp und GitHub Actions. Hängt an M1. Stand: Register, Prüfwerkzeug, NuGet-Sperrdateien, Prüfpipeline mit Windows-Start und festgelegte Aktionen umgesetzt; Blender und CPU-Server aktualisiert. Der Windows-Modellstart, Release-Prüfsummen in der Pipeline und automatische Sicherheitsupdates bleiben offen.
12. **M10 Windows und Abnahme (Phase 10).** Windows-Workflow mit Spieltest (in der Prüfpipeline bei jedem Pull Request umgesetzt, ohne Grafikkarte), danach Start mit Grafikkarte und die persönliche Abnahme. Ein neues Release nur auf ausdrücklichen Wunsch der Projektleitung.

## Grenzen der Cloud-Umgebung

- Keine Grafikkarte: Forward+ und echte GPU-Messungen sind nur unter Windows möglich. Compatibility läuft in der Cloud über llvmpipe.
- Die Windows-EXE lässt sich in der Cloud nicht starten. Der Windows-Start läuft in der Prüfpipeline `pruefung.yml` und beim Veröffentlichen im Workflow `windows-paket.yml`, beide auf windows-latest ohne Grafikkarte. Ihre Protokolle liest `gh api repos/themakina/Bloom-Prosper/actions/jobs/<id>/logs`, die Kennung liefert `gh api repos/themakina/Bloom-Prosper/commits/<sha>/check-runs`.
- Das .NET-11-SDK gibt es in der Cloud weder über die Ubuntu-Paketquellen noch über den Downloadserver von Microsoft (vom Proxy gesperrt). native/Tools/dotnet_aus_image.py holt es aus dem offiziellen Container-Image.
- Tags und Releases legt nur die Projektleitung an.

## Wiedereinstieg

Werkzeugkette in der Cloud bereitstellen und den Prüflauf wie in [TESTING](../../TESTING.md#prüflauf-nach-einer-änderung-am-spiel) starten:

```bash
python3 -I native/Tools/dotnet_aus_image.py 11.0 /home/user/tools/dotnet11
export DOTNET_ROOT=/home/user/tools/dotnet11 PATH=/home/user/tools/dotnet11:$PATH DOTNET_CLI_TELEMETRY_OPTOUT=1
python3 -B native/Tools/godot_holen.py /home/user/tools/godot --vorlagen | tee /tmp/godot.txt
export "$(grep '^GODOT=' /tmp/godot.txt)"
python3 -B native/Tools/abhaengigkeiten.py
bash native/Tools/einzelnachweis.sh . <Name-Linux.txt> "<Zeile>"
```

Auch die Registerwerkzeuge bauen native/Tools/Methoden und brauchen dafür das .NET-11-SDK im Pfad. Das Windows-Paket entsteht in der Cloud mit PowerShell 7.7.1 (Tarball von den Releases von PowerShell/PowerShell, außerhalb des Repositorys entpacken) und den Exportvorlagen, die `godot_holen.py --vorlagen` passend zum Projekt holt, gegen `SHA512-SUMS.txt` des Godot-Releases prüft und nach `~/.local/share/godot/export_templates/4.8.stable.mono` entpackt, in einem eigenen Arbeitsbaum: `pwsh -File native/TalTests/Build-Weitental.ps1 -Godot $GODOT -Output /tmp/winpaket -Gezielt`, danach `python3 -B native/TalTests/check_package.py <zip> --compare`.
