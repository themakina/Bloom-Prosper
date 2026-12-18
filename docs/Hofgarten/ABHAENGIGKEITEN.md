# Abhängigkeiten und Werkzeugversionen

Diese Seite entsteht aus [Abhaengigkeiten.psv](Abhaengigkeiten.psv) mit `python3 -B native/Tools/abhaengigkeiten.py --schreiben`. Änderungen gehören in die Quelle. Der Plan der Modernisierung steht in [MODERNISIERUNG.md](../Weitental2/MODERNISIERUNG.md), die Prüfläufe in [TESTING.md](../../TESTING.md#prüflauf-nach-einer-änderung-am-spiel).

[Übersicht](#übersicht) · [Einzelheiten](#einzelheiten) · [Prüfen und ändern](#prüfen-und-ändern)

## Übersicht

„Festgelegt“ ist die Version, die das Repository vorgibt. „Neueste stabile Version“ stammt aus der offiziellen Quelle am genannten Tag, Vorabversionen zählen nicht. „Historisch“ heißt: Das Werkzeug gehört zu einer früheren Fassung und bleibt unverändert.

| Komponente | Bisher | Festgelegt | Neueste stabile Version | Ziel | Stand |
|---|---|---|---|---|---|
| [Godot Engine .NET mit Exportvorlagen](#godot-engine-net-mit-exportvorlagen) | 4.5.1 | 4.8 | 4.8 (18.12.2026) | 4.8 | umgesetzt |
| [Godot.NET.Sdk mit GodotSharp und Godot.SourceGenerators](#godotnetsdk-mit-godotsharp-und-godotsourcegenerators) | 4.5.1 | 4.8.0 | 4.8.0 (18.12.2026) | 4.8.0 | umgesetzt |
| [.NET SDK](#net-sdk) | 8.0 (Cloud 8.0.134) | 11.0.100 | 11.0.101 (18.12.2026) | 11.0.101 oder neuer | umgesetzt |
| [.NET-Laufzeit im Windows-Paket](#net-laufzeit-im-windows-paket) | 8.0 | 11.0.1 | 11.0.1 (18.12.2026) | 11.0.1 oder neuer | umgesetzt |
| [Zielframework der C#-Projekte](#zielframework-der-c-projekte) | net8.0 | net11.0 | net11.0 (18.12.2026) | net11.0 | umgesetzt |
| [C#-Sprachversion](#c-sprachversion) | 12 | 15 | 15 (18.12.2026) | 15 | umgesetzt |
| [.NET WebAssembly der Browser-Vorschau](#net-webassembly-der-browser-vorschau) | net8.0 | net11.0 | net11.0 (18.12.2026) | net11.0 | umgesetzt |
| [Three.js](#threejs) | 0.177.0 | 0.187.0 | 0.187.0 (18.12.2026) | 0.187.0 (r187) | umgesetzt |
| [Node.js](#nodejs) | nicht festgelegt (Cloud 22.23.5) | 26.15.1 | 26.15.1 (18.12.2026) | 26.15.1 (LTS) | umgesetzt |
| [Playwright](#playwright) | nicht festgelegt (in der Cloud vorinstalliert) | 1.66.1 | 1.66.1 (18.12.2026) | 1.66.1 | umgesetzt |
| [@napi-rs/canvas](#napi-rscanvas) | nicht festgelegt | – | 1.2.1 (18.12.2026) | 1.2.1, sobald ein aktives Werkzeug es braucht | historisch |
| [WebKitGTK](#webkitgtk) | Systempaket | – | 2.54.5 (18.12.2026) | 2.54.5 oder neuer als Systempaket, nur bei Bedarf | historisch |
| [Python](#python) | nicht festgelegt (Cloud 3.13.18) | 3.15.3 | 3.15.3 (18.12.2026) | 3.15.3 | umgesetzt |
| [PowerShell](#powershell) | 7.x, nicht festgelegt | – | 7.7.1 (18.12.2026) | 7.7.1 | teilweise |
| [Blender](#blender) | 4.5 LTS | 4.5 | 5.3.1 (18.12.2026) | 5.3.1 | offen |
| [llama.cpp mit llama-server](#llamacpp-mit-llama-server) | b13346 | b13346 | 1.2.0 (18.12.2026) | 1.2.0 nach Kompatibilitätstest | offen |
| [Sprachmodelle im GGUF-Format](#sprachmodelle-im-gguf-format) | – | gemma-4-E2B-it, gemma-4-12B-it-qat, Qwen4-35B-A3B | – (–) | Modellwahl im KI-Bereich | umgesetzt |
| [Git](#git) | nicht festgelegt (Cloud 2.43.0) | – | 2.56.1 (18.12.2026) | 2.56.1 oder neuer | teilweise |
| [Git LFS](#git-lfs) | nicht genutzt | – | 3.8.1 (18.12.2026) | 3.8.1, nur wenn große Binärdateien es verlangen | nicht benötigt |
| [GitHub-Runner](#github-runner) | windows-latest | windows-latest, ubuntu-latest | – (–) | aktuelle Images, Werkzeugversionen im Protokoll | umgesetzt |
| [GitHub-Aktion actions/setup-dotnet](#github-aktion-actionssetup-dotnet) | v4 | 6.1.0 | 6.1.0 (18.12.2026) | 6.1.0 | umgesetzt |
| [GitHub-Aktion actions/setup-node](#github-aktion-actionssetup-node) | – | 7.2.0 | 7.2.0 (18.12.2026) | 7.2.0 | umgesetzt |
| [GitHub-Aktion actions/setup-python](#github-aktion-actionssetup-python) | – | 7.1.0 | 7.1.0 (18.12.2026) | 7.1.0 | umgesetzt |
| [Visual Studio](#visual-studio) | 2022 | – | 2026 (–) | 2026 | extern |

## Einzelheiten

### Godot Engine .NET mit Exportvorlagen

- **Zweck und Einsatz:** Spiel native/Tal: Editor, Proben ohne Bildausgabe in Prüflauf und Prüfpipeline, Windows-Export
- **Versionen:** bisher 4.5.1, festgelegt 4.8, neueste stabile 4.8 (geprüft am 18.12.2026), Ziel 4.8
- **Stand:** umgesetzt
- **Quelle:** [github.com/godotengine/godot/releases](https://github.com/godotengine/godot/releases), Abfrage `git https://github.com/godotengine/godot ^(\d+\.\d+(?:\.\d+)?)-stable$`
- **Lizenz:** MIT
- **Support:** Patchversionen der Linie 4.8 nach der Release-Richtlinie von Godot
- **Sicherheit:** Engine und Exportvorlagen prüfen die Workflows gegen SHA512-SUMS.txt des Releases
- **Abhängigkeiten:** Godot.NET.Sdk 4.8.0, .NET ab 10, Exportvorlagen 4.8.stable.mono
- **Kompatibilität:** Godot 4.8 verlangt .NET 10 oder neuer (GH-123738). Seit 4.8 nebelt der Compatibility-Renderer auch die Himmelsreflexion (GH-107958), der Sky-Shader gleicht das aus. Spielregeln und Spielstände bleiben gleich
- **Nutzen:** Fehlerkorrekturen und Grafikfunktionen aus 4.6 bis 4.8, Voraussetzung für .NET 11
- **Prüfung:** Voller Kern- und Clientlauf Modernisierung-Linux.txt, Windows-Export mit check_package.py
- **Grenzen:** Start unter Windows, Forward+ und Messungen auf echter Grafikkarte offen. Die Browser-Vorschau nennt noch Godot 4.5.1 (Phase 8)
- **Festgelegt in:** `native/Tal/project.godot`, `native/TalTests/Build-Weitental.ps1`, `native/Tools/einzelnachweis.sh`

### Godot.NET.Sdk mit GodotSharp und Godot.SourceGenerators

- **Zweck und Einsatz:** MSBuild-SDK des Spielprojekts native/Tal, verbindet C# mit Godot
- **Versionen:** bisher 4.5.1, festgelegt 4.8.0, neueste stabile 4.8.0 (geprüft am 18.12.2026), Ziel 4.8.0
- **Stand:** umgesetzt
- **Quelle:** [www.nuget.org/packages/Godot.NET.Sdk](https://www.nuget.org/packages/Godot.NET.Sdk), Abfrage `nuget godot.net.sdk`
- **Lizenz:** MIT
- **Support:** wie Godot 4.8
- **Sicherheit:** NuGetAudit mit NuGetAuditMode all. Sperrdateien native/Tal/packages.lock.json (Debug) und packages.export.lock.json (Export) mit SHA-512 je Paket, Wiederherstellung nur im gesperrten Modus (RestoreLockedMode)
- **Abhängigkeiten:** direkt GodotSharp 4.8.0 und Godot.SourceGenerators 4.8.0, in Debug zusätzlich GodotSharpEditor 4.8.0; keine weiteren transitiven Pakete
- **Kompatibilität:** net11.0. GodotSharpEditor gehört nur zur Konfiguration Debug, deshalb hat der Export (ExportDebug, ExportRelease, win-x64) eine eigene Sperrdatei
- **Nutzen:** C#-Anbindung an Godot 4.8
- **Prüfung:** abhaengigkeiten.py vergleicht beide Sperrdateien mit dieser Version. Bau im gesperrten Modus im Prüflauf; Windows-Export am 18.12. in der Cloud ohne Änderung der Sperrdateien
- **Grenzen:** Das MSBuild-SDK selbst steht in keiner Sperrdatei, seine Version ist im Projekt exakt festgelegt
- **Festgelegt in:** `native/Tal/BloomAndProsper.csproj`

### .NET SDK

- **Zweck und Einsatz:** Bau von Spiel, Kernen, Tests und Werkzeugen, Godot-Export
- **Versionen:** bisher 8.0 (Cloud 8.0.134), festgelegt 11.0.100, neueste stabile 11.0.101 (geprüft am 18.12.2026), Ziel 11.0.101 oder neuer
- **Stand:** umgesetzt
- **Quelle:** [dotnet.microsoft.com/en-us/download/dotnet/11.0](https://dotnet.microsoft.com/en-us/download/dotnet/11.0), Abfrage `dotnet sdk`
- **Lizenz:** MIT
- **Support:** .NET 11 (Standardsupport) bis 14.11.2028
- **Sicherheit:** Monatliche Sicherheitsupdates von Microsoft. global.json lässt neuere Patch- und Featurebänder zu, aber keine Vorabversionen
- **Abhängigkeiten:** Roslyn (C# 15), MSBuild und NuGet. native/Tools/Methoden nutzt die Roslyn-Bibliotheken des SDK
- **Kompatibilität:** global.json verlangt 11.0.100 mit rollForward latestFeature; geprüft mit 11.0.101
- **Nutzen:** Voraussetzung für net11.0 und C# 15
- **Prüfung:** Prüflauf Modernisierung-Linux.txt mit SDK 11.0.101
- **Grenzen:** In der Cloud nicht über Paketquellen erhältlich, Abruf mit native/Tools/dotnet_aus_image.py aus dem offiziellen Image
- **Festgelegt in:** `.github/workflows/pruefung.yml`, `.github/workflows/windows-paket.yml`, `global.json`

### .NET-Laufzeit im Windows-Paket

- **Zweck und Einsatz:** Laufzeit des exportierten Spiels, im Paket mitgeliefert
- **Versionen:** bisher 8.0, festgelegt 11.0.1, neueste stabile 11.0.1 (geprüft am 18.12.2026), Ziel 11.0.1 oder neuer
- **Stand:** umgesetzt
- **Quelle:** [dotnet.microsoft.com/en-us/download/dotnet/11.0](https://dotnet.microsoft.com/en-us/download/dotnet/11.0), Abfrage `dotnet runtime`
- **Lizenz:** MIT
- **Support:** .NET 11 (Standardsupport) bis 14.11.2028
- **Sicherheit:** Kommt mit dem SDK des Exports. Das Spiel lädt nur die mitgelieferte Laufzeit mit isoliertem Suchpfad (BP-118.01)
- **Abhängigkeiten:** Microsoft.NETCore.App aus dem SDK, keine weiteren Laufzeitpakete
- **Kompatibilität:** Der Export nimmt die Laufzeit des verwendeten SDK, das SDK legt also die Patchversion fest
- **Nutzen:** Unterstützte Laufzeit im ausgelieferten Spiel
- **Prüfung:** check_package.py: runtimeconfig net11.0, Microsoft.NETCore.App 11.0.1, 215 Einträge. Spielstart in der Prüfpipeline auf dem Windows-Runner am 18.12.2026: Laufzeitprobe meldet .NET 11.0.1 aus dem Paketordner, Verkauf und Altstand grün
- **Grenzen:** Start auf einem Rechner mit Grafikkarte und auf einem frischen Windows ohne SDK offen
- **Festgelegt in:** –

### Zielframework der C#-Projekte

- **Zweck und Einsatz:** alle aktiven Projekte unter native, Pfade bin/Release/&lt;Zielframework&gt; in Skripten und Anleitungen
- **Versionen:** bisher net8.0, festgelegt net11.0, neueste stabile net11.0 (geprüft am 18.12.2026), Ziel net11.0
- **Stand:** umgesetzt
- **Quelle:** [learn.microsoft.com/en-us/dotnet/standard/frameworks](https://learn.microsoft.com/en-us/dotnet/standard/frameworks), Abfrage keine
- **Lizenz:** –
- **Support:** wie .NET 11
- **Sicherheit:** –
- **Abhängigkeiten:** .NET SDK 11
- **Kompatibilität:** C# 15 ist nur mit net11.0 unterstützt
- **Nutzen:** Laufzeit- und Bibliotheksverbesserungen von .NET 9 bis 11
- **Prüfung:** abhaengigkeiten.py prüft alle aktiven Projektdateien und jede Pfadangabe bin/Release/&lt;Zielframework&gt; in aktiven Skripten und Anleitungen
- **Grenzen:** native/Client (eingefrorener 2D-Client) bleibt net8.0. vorschau/app/Live.csproj folgt der Zeile dotnet-wasm
- **Festgelegt in:** `native/Directory.Build.props`, `native/Tal/BloomAndProsper.csproj`

### C#-Sprachversion

- **Zweck und Einsatz:** alle aktiven C#-Projekte
- **Versionen:** bisher 12, festgelegt 15, neueste stabile 15 (geprüft am 18.12.2026), Ziel 15
- **Stand:** umgesetzt
- **Quelle:** [learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-versioning](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-versioning), Abfrage keine
- **Lizenz:** MIT (Roslyn)
- **Support:** wie .NET 11
- **Sicherheit:** –
- **Abhängigkeiten:** Roslyn im .NET SDK 11
- **Kompatibilität:** Standard für net11.0
- **Nutzen:** Neue Sprachmittel nur dort, wo sie nachweislich helfen
- **Prüfung:** Bau aller Projekte im Prüflauf
- **Grenzen:** Sprachmittel im Vorschaustand (Regeln zur Speichersicherheit) bleiben ungenutzt
- **Festgelegt in:** `native/Directory.Build.props`

### .NET WebAssembly der Browser-Vorschau

- **Zweck und Einsatz:** vorschau/app/Live.csproj mit Microsoft.NET.Sdk.WebAssembly
- **Versionen:** bisher net8.0, festgelegt net11.0, neueste stabile net11.0 (geprüft am 18.12.2026), Ziel net11.0
- **Stand:** umgesetzt
- **Quelle:** [learn.microsoft.com/en-us/aspnet/core/client-side/dotnet-interop/wasm-browser-app](https://learn.microsoft.com/en-us/aspnet/core/client-side/dotnet-interop/wasm-browser-app), Abfrage keine
- **Lizenz:** MIT
- **Support:** wie .NET 11
- **Sicherheit:** NuGetAudit eingeschaltet. Keine NuGet-Sperrdatei: Das Projekt hat keine eigenen Paketverweise, das WebAssembly-Paket des SDK (11.0.1) folgt dem installierten SDK und würde jede Patchversion sperren
- **Abhängigkeiten:** Tal.Core und Bloom.Core als Quellen, WebAssembly-Werkzeuge des SDK
- **Kompatibilität:** Seit .NET 9 tragen die Laufzeitdateien einen Fingerabdruck statt der Version, seit .NET 10 steht die Startkonfiguration mit den Prüfsummen in dotnet.js. build.py und integration.mjs lesen beides so. Brotli fehlt in browser-wasm weiterhin, die Vorschau behält ihr getrenntes Speicherformat
- **Nutzen:** Unterstützte Laufzeit für die Vorschau mit demselben Zielframework wie das Spiel
- **Prüfung:** Prüfpipeline, Auftrag Vorschau: build.py mit flow.mjs und integration.mjs (jede Datei mit Prüfsumme aus der Startkonfiguration), danach vorschau/browser/pruefung.mjs in Chromium
- **Grenzen:** Der Build braucht Godot passend zum Godot.NET.Sdk für den Geometrieexport und Netz für NuGet und npm
- **Festgelegt in:** `vorschau/app/Live.csproj`

### Three.js

- **Zweck und Einsatz:** Darstellung der Browser-Vorschau, vorschau/build.py lädt das npm-Archiv
- **Versionen:** bisher 0.177.0, festgelegt 0.187.0, neueste stabile 0.187.0 (geprüft am 18.12.2026), Ziel 0.187.0 (r187)
- **Stand:** umgesetzt
- **Quelle:** [www.npmjs.com/package/three](https://www.npmjs.com/package/three), Abfrage `npm three`
- **Lizenz:** MIT
- **Support:** nur die jeweils neueste Version
- **Sicherheit:** npm-Archiv mit SHA-256 in vorschau/build.py geprüft
- **Abhängigkeiten:** keine
- **Kompatibilität:** r178 bis r187 abgeglichen: PCFSoftShadowMap ist seit r182 veraltet und seit r186 entfernt, die Vorschau nutzt PCFShadowMap, das seitdem ebenfalls weich zeichnet. Raue PBR-Materialien wirken seit r181 etwas heller, das ist nicht ausgeglichen. Seit r187 gibt es keine verkleinerten Builds mehr, die Vorschau lädt three.module.js und three.core.js
- **Nutzen:** Fehlerkorrekturen der Darstellung
- **Prüfung:** integration.mjs baut die Szene mit Testobjekten, vorschau/browser/pruefung.mjs zeichnet sie in Chromium mit WebGL 2
- **Grenzen:** Kein Bildvergleich mit der Fassung 0.177.0, keine Darstellung auf einer echten Grafikkarte geprüft
- **Festgelegt in:** `vorschau/README.md`, `vorschau/build.py`

### Node.js

- **Zweck und Einsatz:** Registertest docs/Hofgarten/register-test.cjs, Proben der Browser-Vorschau vorschau/tests/flow.mjs und integration.mjs und die Browserprüfung vorschau/browser/pruefung.mjs; historisch build.mjs und tests der HTML-Fassung 0.1.1
- **Versionen:** bisher nicht festgelegt (Cloud 22.23.5), festgelegt 26.15.1, neueste stabile 26.15.1 (geprüft am 18.12.2026), Ziel 26.15.1 (LTS)
- **Stand:** umgesetzt
- **Quelle:** [nodejs.org/en/about/previous-releases](https://nodejs.org/en/about/previous-releases), Abfrage `node lts`
- **Lizenz:** MIT
- **Support:** LTS-Linie 26 bis 30.04.2029
- **Sicherheit:** Nur vorschau/browser hat ein package.json mit Sperrdatei (Playwright). Die übrigen aktiven Skripte nutzen nur eingebaute Module
- **Abhängigkeiten:** Playwright in vorschau/browser, sonst keine npm-Pakete
- **Kompatibilität:** register-test.cjs und die Proben der Vorschau laufen mit 22.23.5 (Cloud) und 26.15.1 (Prüfpipeline)
- **Nutzen:** aktuelle LTS in der Prüfpipeline
- **Prüfung:** Registertest und Auftrag Vorschau in der Prüfpipeline
- **Grenzen:** Die lokale Version ist nicht erzwungen
- **Festgelegt in:** `.github/workflows/pruefung.yml`

### Playwright

- **Zweck und Einsatz:** vorschau/browser/pruefung.mjs, Prüfung der gebauten Browser-Vorschau in Chromium; historisch tests/browser.cjs der HTML-Fassung 0.1.1
- **Versionen:** bisher nicht festgelegt (in der Cloud vorinstalliert), festgelegt 1.66.1, neueste stabile 1.66.1 (geprüft am 18.12.2026), Ziel 1.66.1
- **Stand:** umgesetzt
- **Quelle:** [www.npmjs.com/package/playwright](https://www.npmjs.com/package/playwright), Abfrage `npm playwright`
- **Lizenz:** Apache-2.0
- **Support:** nur die jeweils neueste Version
- **Sicherheit:** package-lock.json mit SHA-512 je Paket, npm ci ohne Paketskripte, Chromium in der zu Playwright passenden Fassung
- **Abhängigkeiten:** playwright-core 1.66.1, Chromium Headless Shell 161 über npx playwright install
- **Kompatibilität:** In der Cloud läuft die Prüfung mit dem dort vorinstallierten Chromium 158 über BLOOM_BROWSER
- **Nutzen:** Prüfung in echten Browsern
- **Prüfung:** Prüfpipeline, Auftrag Vorschau
- **Grenzen:** Nur Chromium, ohne Grafikkarte über SwiftShader. Firefox, WebKit und echte Grafikkarten sind nicht geprüft. Die historische Prüfung bleibt unverändert
- **Festgelegt in:** `vorschau/browser/package-lock.json`, `vorschau/browser/package.json`

### @napi-rs/canvas

- **Zweck und Einsatz:** native/Tools/transfer.cjs, einmalige Übernahme aus der HTML-Fassung, keine Voraussetzung für den Build (Historie/Dokumentation/Uebernahme.md)
- **Versionen:** bisher nicht festgelegt, festgelegt –, neueste stabile 1.2.1 (geprüft am 18.12.2026), Ziel 1.2.1, sobald ein aktives Werkzeug es braucht
- **Stand:** historisch
- **Quelle:** [www.npmjs.com/package/@napi-rs/canvas](https://www.npmjs.com/package/@napi-rs/canvas), Abfrage `npm @napi-rs/canvas`
- **Lizenz:** MIT
- **Support:** nur die jeweils neueste Version
- **Sicherheit:** Nicht gebunden, weil kein aktives Werkzeug es lädt
- **Abhängigkeiten:** plattformabhängige Binärpakete
- **Kompatibilität:** –
- **Nutzen:** Bildbearbeitung in Node.js
- **Prüfung:** –
- **Grenzen:** Die einmalige Übernahme ist abgeschlossen
- **Festgelegt in:** –

### WebKitGTK

- **Zweck und Einsatz:** tests/webkitgtk, Prüfung der historischen HTML-Fassung 0.1.1 über libwebkit2gtk-4.1 und PyGObject
- **Versionen:** bisher Systempaket, festgelegt –, neueste stabile 2.54.5 (geprüft am 18.12.2026), Ziel 2.54.5 oder neuer als Systempaket, nur bei Bedarf
- **Stand:** historisch
- **Quelle:** [webkitgtk.org](https://webkitgtk.org/), Abfrage `git https://github.com/WebKit/WebKit ^webkitgtk-(2\.\d*[02468]\.\d+)$`
- **Lizenz:** LGPL-2.1 und BSD
- **Support:** stabile Linie 2.54 (gerade Nebenversionen sind stabil)
- **Sicherheit:** Systempaket der Distribution
- **Abhängigkeiten:** GTK 3 und PyGObject
- **Kompatibilität:** –
- **Nutzen:** Prüfung der alten HTML-Fassung
- **Prüfung:** –
- **Grenzen:** Systembibliothek, im Repository nicht festlegbar
- **Festgelegt in:** –

### Python

- **Zweck und Einsatz:** Register-, Prüf- und Bauwerkzeuge native/Tools/\*.py, native/TalTests/check_package.py, vorschau/build.py
- **Versionen:** bisher nicht festgelegt (Cloud 3.13.18), festgelegt 3.15.3, neueste stabile 3.15.3 (geprüft am 18.12.2026), Ziel 3.15.3
- **Stand:** umgesetzt
- **Quelle:** [www.python.org/downloads](https://www.python.org/downloads/), Abfrage `git https://github.com/python/cpython ^v(3\.\d+\.\d+)$`
- **Lizenz:** PSF-2.0
- **Support:** Sicherheitskorrekturen für 3.15 bis Oktober 2031 (PEP 790)
- **Sicherheit:** Nur die Standardbibliothek, deshalb keine Anforderungsdatei und keine künstlichen Abhängigkeiten
- **Abhängigkeiten:** keine externen Pakete; das Blender-Skript nutzt bpy aus Blender, tests/webkitgtk PyGObject (historisch)
- **Kompatibilität:** Registerwerkzeuge mit 3.13.18 und 3.15.3 gleich
- **Nutzen:** aktuelle Version in der Prüfpipeline
- **Prüfung:** Registerprüfungen in der Prüfpipeline
- **Grenzen:** Die lokale Version ist nicht erzwungen
- **Festgelegt in:** `.github/workflows/pruefung.yml`

### PowerShell

- **Zweck und Einsatz:** Build-Weitental.ps1, Spieltest.ps1, Test-Weitental.ps1 und Start-Modell.ps1; Windows-Export auch unter Linux
- **Versionen:** bisher 7.x, nicht festgelegt, festgelegt –, neueste stabile 7.7.1 (geprüft am 18.12.2026), Ziel 7.7.1
- **Stand:** teilweise
- **Quelle:** [github.com/PowerShell/PowerShell/releases](https://github.com/PowerShell/PowerShell/releases), Abfrage `git https://github.com/PowerShell/PowerShell ^v(\d+\.\d+\.\d+)$`
- **Lizenz:** MIT
- **Support:** laut Lebenszyklus von PowerShell
- **Sicherheit:** –
- **Abhängigkeiten:** .NET-Laufzeit von PowerShell
- **Kompatibilität:** Windows-Export in der Cloud mit 7.7.1
- **Nutzen:** aktuelle Fassung für die Bauskripte
- **Prüfung:** Windows-Export in der Cloud mit 7.7.1. Bau, Export und Spielstart der Prüfpipeline am 18.12.2026 mit 7.6.11 des Windows-Runners
- **Grenzen:** Die Pipeline nutzt die Version des Runners. Spieltest.ps1 und das Startskript laufen bei Spielenden auch unter Windows PowerShell 5.1 oder einer älteren 7er-Version, deshalb erzwingt das Repository keine Version
- **Festgelegt in:** –

### Blender

- **Zweck und Einsatz:** native/Tools/Blender/pflanzen.py, bearbeitbare Pflanzenformen und Gartenformen.blend
- **Versionen:** bisher 4.5 LTS, festgelegt 4.5, neueste stabile 5.3.1 (geprüft am 18.12.2026), Ziel 5.3.1
- **Stand:** offen
- **Quelle:** [www.blender.org/download](https://www.blender.org/download/), Abfrage `git https://github.com/blender/blender ^v(\d+\.\d+\.\d+)$`
- **Lizenz:** GNU GPL
- **Support:** LTS-Linien laut Supportplan von Blender
- **Sicherheit:** –
- **Abhängigkeiten:** bpy und bmesh aus Blender
- **Kompatibilität:** Python-API von 5.x mit pflanzen.py prüfen
- **Nutzen:** aktuelle Werkzeuge für eigene botanische Formen (Phase 5)
- **Prüfung:** Ausgabe „BP BOTANIK“ des Skripts
- **Grenzen:** Blender-Downloads sind aus der Cloud nicht erreichbar
- **Festgelegt in:** `native/Tools/Blender/pflanzen.py`

### llama.cpp mit llama-server

- **Zweck und Einsatz:** lokale KI, native/TalTests/Start-Modell.ps1 lädt die CPU-Fassung für Windows
- **Versionen:** bisher b13346, festgelegt b13346, neueste stabile 1.2.0 (geprüft am 18.12.2026), Ziel 1.2.0 nach Kompatibilitätstest
- **Stand:** offen
- **Quelle:** [github.com/ggml-org/llama.cpp/releases](https://github.com/ggml-org/llama.cpp/releases), Abfrage `git https://github.com/ggml-org/llama.cpp ^v(\d+\.\d+\.\d+)$`
- **Lizenz:** MIT
- **Support:** nur die jeweils neueste Version
- **Sicherheit:** ZIP mit SHA-256 in Start-Modell.ps1 geprüft
- **Abhängigkeiten:** GGUF-Modelle (Zeile gguf-modelle)
- **Kompatibilität:** Version 1.2.0 ist Build b13368, also 22 Builds nach b13346. Startparameter und Antwortformat mit den KI-Proben (MindLiveChecks) prüfen
- **Nutzen:** Fehlerkorrekturen des Servers
- **Prüfung:** Probe --tal-modell mit echtem Server
- **Grenzen:** Phase 8 in Abstimmung mit dem KI-Bereich; GPU-Fassungen wählt der Spieler selbst
- **Festgelegt in:** `native/TalTests/Start-Modell.ps1`

### Sprachmodelle im GGUF-Format

- **Zweck und Einsatz:** lokale KI, Profile Klein, Gemma4 und Qwen4 in Start-Modell.ps1
- **Versionen:** bisher –, festgelegt gemma-4-E2B-it, gemma-4-12B-it-qat, Qwen4-35B-A3B, neueste stabile – (geprüft am –), Ziel Modellwahl im KI-Bereich
- **Stand:** umgesetzt
- **Quelle:** [huggingface.co](https://huggingface.co/), Abfrage keine
- **Lizenz:** laut Modellkarte (Gemma-Nutzungsbedingungen, Modellkarte von Qwen4)
- **Support:** –
- **Sicherheit:** Download über feste Commits, SHA-256 je Datei geprüft
- **Abhängigkeiten:** llama.cpp
- **Kompatibilität:** GGUF-Fassung passend zum Server
- **Nutzen:** lokale Entscheidungen ohne Netz
- **Prüfung:** Modellläufe der KI-Proben
- **Grenzen:** Lizenzen der Modelle noch nicht einzeln erfasst; neuere Modelle aus der Cloud nicht abfragbar
- **Festgelegt in:** `native/TalTests/Start-Modell.ps1`

### Git

- **Zweck und Einsatz:** Repository mit SHA-256-Objekten, Werkzeuge projektstand.py und registry.py, Workflows klonen mit git clone
- **Versionen:** bisher nicht festgelegt (Cloud 2.43.0), festgelegt –, neueste stabile 2.56.1 (geprüft am 18.12.2026), Ziel 2.56.1 oder neuer
- **Stand:** teilweise
- **Quelle:** [git-scm.com/downloads](https://git-scm.com/downloads), Abfrage `git https://github.com/git/git ^v(\d+\.\d+\.\d+)$`
- **Lizenz:** GPL-2.0
- **Support:** laufende Version
- **Sicherheit:** –
- **Abhängigkeiten:** –
- **Kompatibilität:** actions/checkout kann SHA-256-Repositorys nicht klonen, deshalb git clone in allen Workflows
- **Nutzen:** aktuelle Fehlerkorrekturen
- **Prüfung:** projektstand.py; Prüfpipeline am 18.12.2026 mit 2.56.1 (Linux-Runner) und 2.56.1.windows.2 (Windows-Runner)
- **Grenzen:** Lokale Version und Runner-Version sind nicht erzwungen
- **Festgelegt in:** –

### Git LFS

- **Zweck und Einsatz:** keine, das Repository enthält keine LFS-Dateien
- **Versionen:** bisher nicht genutzt, festgelegt –, neueste stabile 3.8.1 (geprüft am 18.12.2026), Ziel 3.8.1, nur wenn große Binärdateien es verlangen
- **Stand:** nicht benötigt
- **Quelle:** [github.com/git-lfs/git-lfs/releases](https://github.com/git-lfs/git-lfs/releases), Abfrage `git https://github.com/git-lfs/git-lfs ^v(\d+\.\d+\.\d+)$`
- **Lizenz:** MIT
- **Support:** –
- **Sicherheit:** –
- **Abhängigkeiten:** –
- **Kompatibilität:** –
- **Nutzen:** –
- **Prüfung:** –
- **Grenzen:** –
- **Festgelegt in:** –

### GitHub-Runner

- **Zweck und Einsatz:** Windows-Paket und Prüfpipeline
- **Versionen:** bisher windows-latest, festgelegt windows-latest, ubuntu-latest, neueste stabile – (geprüft am –), Ziel aktuelle Images, Werkzeugversionen im Protokoll
- **Stand:** umgesetzt
- **Quelle:** [github.com/actions/runner-images](https://github.com/actions/runner-images), Abfrage keine
- **Lizenz:** MIT (Image-Beschreibungen)
- **Support:** laut GitHub
- **Sicherheit:** frische Maschine je Lauf, Downloads mit Prüfsummen
- **Abhängigkeiten:** –
- **Kompatibilität:** Windows-Image für Export und Spielstart, Linux-Image für Kern-, Client- und Registerprüfungen
- **Nutzen:** gleiche Ausgangslage in jedem Lauf
- **Prüfung:** Workflow-Läufe; am 18.12.2026 Images ubuntu-26.04 (20261214.36.1) und windows-2025-vs2026 (20261213.340.1)
- **Grenzen:** Die Runner haben keine Grafikkarte, Leistung ist dort nicht messbar
- **Festgelegt in:** `.github/workflows/pruefung.yml`, `.github/workflows/windows-paket.yml`

### GitHub-Aktion actions/setup-dotnet

- **Zweck und Einsatz:** .NET SDK in den Workflows Windows-Paket und Prüfung
- **Versionen:** bisher v4, festgelegt 6.1.0 auf Commit `0f4a354dd5547a28c70b7853dbd95d5b67886e73`, neueste stabile 6.1.0 (geprüft am 18.12.2026), Ziel 6.1.0
- **Stand:** umgesetzt
- **Quelle:** [github.com/actions/setup-dotnet/releases](https://github.com/actions/setup-dotnet/releases), Abfrage `git https://github.com/actions/setup-dotnet ^v(\d+\.\d+\.\d+)$`
- **Lizenz:** MIT
- **Support:** laufende Hauptversion v6
- **Sicherheit:** Auf den Commit des Tags festgelegt; abhaengigkeiten.py --online prüft, ob der Tag noch auf diesen Commit zeigt
- **Abhängigkeiten:** lädt das SDK von Microsoft
- **Kompatibilität:** Windows- und Linux-Runner
- **Nutzen:** gleiche Aktion in jedem Lauf
- **Prüfung:** Workflow-Läufe
- **Grenzen:** –
- **Festgelegt in:** `.github/workflows/pruefung.yml`, `.github/workflows/windows-paket.yml`

### GitHub-Aktion actions/setup-node

- **Zweck und Einsatz:** Node.js in der Prüfpipeline
- **Versionen:** bisher –, festgelegt 7.2.0 auf Commit `8fccf151e3ba8038c300f83b40c8fd1e94f9c5ce`, neueste stabile 7.2.0 (geprüft am 18.12.2026), Ziel 7.2.0
- **Stand:** umgesetzt
- **Quelle:** [github.com/actions/setup-node/releases](https://github.com/actions/setup-node/releases), Abfrage `git https://github.com/actions/setup-node ^v(\d+\.\d+\.\d+)$`
- **Lizenz:** MIT
- **Support:** laufende Hauptversion v7
- **Sicherheit:** Auf den Commit des Tags festgelegt, den Tag prüft --online
- **Abhängigkeiten:** lädt Node.js von nodejs.org
- **Kompatibilität:** Linux-Runner
- **Nutzen:** gleiche Aktion in jedem Lauf
- **Prüfung:** Workflow-Läufe
- **Grenzen:** –
- **Festgelegt in:** `.github/workflows/pruefung.yml`

### GitHub-Aktion actions/setup-python

- **Zweck und Einsatz:** Python in der Prüfpipeline
- **Versionen:** bisher –, festgelegt 7.1.0 auf Commit `6d4fd22b20465ccc0f7354476588e8df7c9ca0e0`, neueste stabile 7.1.0 (geprüft am 18.12.2026), Ziel 7.1.0
- **Stand:** umgesetzt
- **Quelle:** [github.com/actions/setup-python/releases](https://github.com/actions/setup-python/releases), Abfrage `git https://github.com/actions/setup-python ^v(\d+\.\d+\.\d+)$`
- **Lizenz:** MIT
- **Support:** laufende Hauptversion v7
- **Sicherheit:** Auf den Commit des Tags festgelegt, den Tag prüft --online
- **Abhängigkeiten:** lädt Python aus actions/python-versions
- **Kompatibilität:** Linux-Runner
- **Nutzen:** gleiche Aktion in jedem Lauf
- **Prüfung:** Workflow-Läufe
- **Grenzen:** –
- **Festgelegt in:** `.github/workflows/pruefung.yml`

### Visual Studio

- **Zweck und Einsatz:** nur zum Bearbeiten unter Windows, keine Voraussetzung für Bau und Prüfung
- **Versionen:** bisher 2022, festgelegt –, neueste stabile 2026 (geprüft am –), Ziel 2026
- **Stand:** extern
- **Quelle:** [visualstudio.microsoft.com](https://visualstudio.microsoft.com/), Abfrage keine
- **Lizenz:** Lizenz von Microsoft
- **Support:** laut Microsoft
- **Sicherheit:** –
- **Abhängigkeiten:** –
- **Kompatibilität:** Die Migrationsanleitung 4.7 → 4.8 von Godot nennt Visual Studio 2026
- **Nutzen:** bessere Unterstützung für C# 15 beim Bearbeiten
- **Prüfung:** –
- **Grenzen:** Liegt auf dem lokalen Rechner und wird nicht ohne seine Zustimmung installiert
- **Festgelegt in:** –

## Prüfen und ändern

- `python3 -B native/Tools/abhaengigkeiten.py` prüft ohne Netz, ob jede Festlegung im Repository der Registerzeile entspricht, ob alle aktiven Projekte, Skripte und Anleitungen dasselbe Zielframework nennen, ob jedes Projekt mit NuGet-Paketen seine Sperrdateien mit Prüfsummen hat und ob diese Seite aktuell ist. Der Prüflauf (einzelnachweis.sh) und die Prüfpipeline auf GitHub rufen es auf.
- `--online` fragt die offiziellen Quellen ab (NuGet, npm, nodejs.org, Releaseindex von .NET, Git-Tags der Projekte) und meldet neuere stabile Versionen. Bei GitHub-Aktionen prüft es zusätzlich, ob der Tag noch auf den festgelegten Commit zeigt. Es ändert nichts.
- Versionswechsel: neue Version an der offiziellen Quelle prüfen, keine Vorab-, Beta- oder Nightly-Versionen. Dann alle Stellen unter „Festgelegt in“ ändern, die Registerzeile anpassen (Festgelegt, Neueste stabile Version, Geprüft am, Stand), bei NuGet-Paketen `--sperrdateien` und zuletzt `--schreiben`. Betrifft der Wechsel das Spiel, folgt ein eigener Prüflauf.
- Neue Abhängigkeit nur mit tatsächlichem Nutzen und mit vollständiger Zeile. NuGet-Pakete bekommen Sperrdateien, npm-Pakete ein package.json mit package-lock.json. Die Python-Werkzeuge bleiben bei der Standardbibliothek, solange kein externes Paket nötig ist.
- Historische Fassungen, Tags und Releases werden nicht nachträglich modernisiert. Ältere Releases baut der Workflow Windows-Paket weiter mit ihrer eigenen Werkzeugkette.
