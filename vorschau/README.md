# Der Fachmarkt im Browser

[Startseite](../README.md) · [Einkaufsanleitung](../WEITENTAL.md#im-fachmarkt-einkaufen) · [Windows-Spiel](https://github.com/themakina/Bloom-Prosper/releases/latest) · [Vorschau prüfen](#vorschau-im-browser-prüfen)

In dieser lokal erstellten Vorschau kannst du vom Einkauf bis zum ersten Gießen einen ganzen Arbeitsablauf ausprobieren. Sie speichert den Fortschritt getrennt. Für den [Rundgang im Schaugarten](../docs/Weitental2/SPIELTIPPS.md#den-sommergarten-erkunden) und den vollständigen Hof brauchst du das Windows-Spiel.

## Vom Warenkorb zum Beet

1. Wähle an der Wagenstation **Handkorb nehmen → Beide auf die Liste → Rundgang bis zur Kasse starten**.
2. Wähle die Ware am Regal oder über die Suche. Bezahle an der Kasse und hole den Einkauf selbst ab oder beauftrage Mira.
3. Bereite auf dem Hof ein Beet vor. Jetzt kannst du säen, düngen und gießen.

## Vorschau auf dem eigenen Rechner erstellen

**In Entwicklung auf main** · Vorausgesetzt werden Python ab 3.10, Git, das .NET-11-SDK, Godot 4.8 mit .NET und Node.js 22 oder neuer. Die passende Godot-Fassung holt `python3 -B native/Tools/godot_holen.py ZIELORDNER` und nennt am Ende ihren Pfad. Geprüft wurde mit SDK 11.0.101, Godot 4.8 und Node.js 22.23.5, die Prüfung auf GitHub nutzt Node.js 26.15.1. Zum Erstellen werden NuGet-Pakete und Three.js 0.187.0 benötigt. Das npm-Archiv wird per SHA-256 geprüft. Mit `--three PFAD_ZUR_TGZ` und lokal vorhandenen Paketen entfällt der direkte Download.

```sh
python3 vorschau/build.py --godot /pfad/zur/Godot.NET --output vorschau/dist
```

Der Zielordner muss neu sein. Die statischen Dateien über einen lokalen Webserver mit WebAssembly-Unterstützung bereitstellen. Auf dem Spielgerät braucht die Vorschau keine .NET-Installation. Die vollständige Windows-Version bleibt separat spielbar.

## Vorschau im Browser prüfen

Die Browserprüfung spielt den Weg oben mit echten Klicks in Chromium ohne Bildausgabe nach: Handkorb, ganzes Sortiment, Einkaufsliste, Rundgang, Kasse, Abholung, Beet lockern, säen und düngen und nach dem Neuladen weiterspielen. Sie prüft, dass WebGL 2 läuft und die Szene gezeichnet wird, und bricht bei Skriptfehlern, Fehlermeldungen, Warnungen von Three.js und fehlgeschlagenen Anfragen ab. Bilder speichert sie nicht. Hinweise wie „Dein Besuch wurde fortgesetzt“ blendet die Vorschau nach wenigen Sekunden aus. Die Prüfung schreibt sie deshalb mit, sobald sie erscheinen. So verpasst sie keinen Hinweis, wenn das erste Bild mit Software-Grafik länger dauert.

```sh
cd vorschau/browser
npm ci --ignore-scripts
npx playwright install --only-shell chromium
node pruefung.mjs ../dist
```

Playwright ist in `package-lock.json` festgelegt und lädt die dazu passende Chromium-Fassung. Mit `BLOOM_BROWSER=PFAD` nutzt die Prüfung ein vorhandenes Chromium. Auf GitHub erstellt und prüft der Auftrag **Vorschau** der [automatischen Prüfung](../TESTING.md#prüfung-auf-github) die Vorschau bei jedem Pull Request.

## Technik und Grenzen der Vorschau

- Die Webschriften Fraunces und Nunito liegen in [web](web) neben dem Stylesheet. Ihre Lizenztexte kommen beim Erstellen aus [native/Licenses](../native/Licenses). Die ausgemusterte HTML-Fassung wird dafür nicht benötigt.
- Der Build exportiert Geometrie, Materialfarben und Körperposen aus den Godot-Klassen ohne Bildaufnahmen. Three.js übernimmt Kamera und Darstellung. Ohne WebGL 2 gibt es einen Lageplan.
- Alle Einkäufe, Wege, Aufträge und Geldbuchungen verwenden Tal.Core und Bloom.Core. Ein normaler Hof startet mit der Figur an der Wagenstation, nachdem die Simulation den Weg dorthin ausgeführt hat. Die Vorschau lässt die Zeit nur bei laufenden Aufträgen fortschreiten.
- Nur die temporäre Browserkopie ersetzt die NFKC-Normalisierung durch die gleichnamige JavaScript-Operation und die Brotli-Hülle durch ein getrenntes Vorschauformat. Prüfungen von Länge, SHA-256, Welt und Wegen bleiben erhalten. Lokale Vorschaudaten und native Spielstände sind gegenseitig inkompatibel.
- Der Build prüft Artikeldaten, Reservierung, Rückgabe, Teilwege, Wiederaufnahme, Manipulation, doppelte Zahlung, Selbstabholung, Lieferung und Verwendung. Die zweite Probe führt die Steuerung und den Szenenaufbau in Node.js mit Testobjekten für DOM und Renderer aus und vergleicht jede Datei des Spielkerns mit ihrer Prüfsumme. Die [Browserprüfung](#vorschau-im-browser-prüfen) zeichnet die Szene in Chromium mit WebGL 2 ohne Grafikkarte. Darstellung auf einer echten Grafikkarte, andere Browser, Ton und menschliche Spielabnahme bleiben gesonderte Prüfungen.
