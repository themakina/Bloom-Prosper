# Der Fachmarkt im Browser

[Startseite](../README.md) · [Einkaufsanleitung](../WEITENTAL.md#im-fachmarkt-einkaufen) · [Windows-Spiel](https://github.com/themakina/Bloom-Prosper/releases/latest)

In dieser lokal erstellten Vorschau kannst du vom Einkauf bis zum ersten Gießen einen ganzen Arbeitsablauf ausprobieren. Sie speichert den Fortschritt getrennt. Für den [Rundgang im Schaugarten](../docs/Weitental2/SPIELTIPPS.md#den-sommergarten-erkunden) und den vollständigen Hof brauchst du das Windows-Spiel.

## Vom Warenkorb zum Beet

1. Wähle an der Wagenstation **Handkorb nehmen → Beide auf die Liste → Rundgang bis zur Kasse starten**.
2. Wähle die Ware am Regal oder über die Suche. Bezahle an der Kasse und hole den Einkauf selbst ab oder beauftrage Mira.
3. Bereite auf dem Hof ein Beet vor. Jetzt kannst du säen, düngen und gießen.

## Vorschau auf dem eigenen Rechner erstellen

Vorausgesetzt werden Python ab 3.10, Git, das .NET-8-SDK, Godot 4.5.1 mit .NET und Node.js 22 oder neuer. Geprüft wurde mit SDK 8.0.428 und Node.js 24. Zum Erstellen werden NuGet-Pakete und Three.js 0.177.0 benötigt. Das npm-Archiv wird per SHA-256 geprüft. Mit `--three PFAD_ZUR_TGZ` und lokal vorhandenen Paketen entfällt der direkte Download.

```sh
python3 vorschau/build.py --godot /pfad/zur/Godot.NET --output vorschau/dist
```

Der Zielordner muss neu sein. Die statischen Dateien über einen lokalen Webserver mit WebAssembly-Unterstützung bereitstellen. Auf dem Spielgerät braucht die Vorschau keine .NET-Installation. Die vollständige Windows-Version bleibt separat spielbar.

## Technik und Grenzen der Vorschau

- Der Build exportiert Geometrie, Materialfarben und Körperposen aus den Godot-Klassen ohne Bildaufnahmen. Three.js übernimmt Kamera und Darstellung. Ohne WebGL 2 gibt es einen Lageplan.
- Alle Einkäufe, Wege, Aufträge und Geldbuchungen verwenden Tal.Core und Bloom.Core. Ein normaler Hof startet mit der Figur an der Wagenstation, nachdem die Simulation den Weg dorthin ausgeführt hat. Die Vorschau lässt die Zeit nur bei laufenden Aufträgen fortschreiten.
- Nur die temporäre Browserkopie ersetzt die NFKC-Normalisierung durch die gleichnamige JavaScript-Operation und die Brotli-Hülle durch ein getrenntes Vorschauformat. Prüfungen von Länge, SHA-256, Welt und Wegen bleiben erhalten. Lokale Vorschaudaten und native Spielstände sind gegenseitig inkompatibel.
- Der Build prüft Artikeldaten, Reservierung, Rückgabe, Teilwege, Wiederaufnahme, Manipulation, doppelte Zahlung, Selbstabholung, Lieferung und Verwendung. Die zweite Probe führt die Steuerung und den Szenenaufbau in Node.js mit Testobjekten für DOM und Renderer aus. Browsergrafik, Ton und menschliche Spielabnahme bleiben gesonderte Prüfungen.
