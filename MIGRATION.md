# Migration 0.1.1 → 0.2.0

> Der historische Fachtext bleibt als Referenz erhalten. Für die laufende 3D-Fassung gelten [Master und Prioritäten](docs/Weitental2/MASTER_CONCEPT.md), [Architektur](docs/Weitental2/ARCHITECTURE.md) und [Migrationsbefunde](MIGRATION_MATRIX.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](docs/Weitental2/ARCHITECTURE.md) und das [Prüfregister](FEATURE_REGISTRY.md).

## Ausgangslage und Sicherung

Der Ausgangsstand enthielt 15 JavaScript-Module, HTML, CSS, lokale Grafiken und Schriften, eine PDF-Anleitung und Tests. Es gab weder ein Godot-Projekt noch C#-Quellen. Der Git-Tag `browser-0.1.1` bezeichnet den vollständigen Stand vor der ersten Änderung. Die gebündelte Datei, `src/`, `assets/`, `build.mjs` und die bisherigen Tests bleiben im Quellpaket. Der Nutzerauftrag zur nativen Windows-Entwicklung hat Vorrang vor der früheren Wahl der Plattform.

Die Fassung 0.1.1 lässt sich nach dem Entpacken über die HTML-Datei starten. Für ihren Neubau genügen Node.js 20 oder neuer und `node build.mjs`. Das Hauptspiel wird aus der Godot-Lösung exportiert.

## Übernahme je Modul

| Browserstand | Native Umsetzung | Nachweis oder Lücke |
| --- | --- | --- |
| data.mjs, sim.mjs | Produktdaten, Anfangshof und Käufer im Katalog, C#-Buchungen | Zwei direkte 365-Tage-Vergleiche |
| soil.mjs, growth.mjs | Bodenwerte, Familie, Prognose, 19 vorberechnete Zwischenbilder | Alle Erntezyklen und Sichtprüfung |
| world.mjs, layout.mjs, walk.mjs | Raster, Gruppen, Wegsuche und geordnete Arbeiten | Tests für Hindernisse, Priorisierung und gemeinsame Rücknahme |
| paint.mjs, icons.mjs | Native Zeichenbefehle und die 58 bestehenden WebP-Dateien | Verarbeitung nutzt aktuell das Zutatenbild. Eigenständige Glasbilder noch übertragen |
| input.mjs, hud.mjs, views.mjs, style.css, shell.html | Deutsche, direkt gezeichnete Menüs, Tasten, Karten und Zoom | Noch fehlende Bedienwege siehe unten |
| audio.mjs | Zwei kurze Aktionstöne und saisonal transponierte Melodie | Audioausgabe über reale Lautsprecher und räumliche Klänge offen |
| saves.mjs | Einwegimport der Exporte, GZip und lokale Dateien | Originaldateien aus 0.1.0 und 0.1.1 geprüft |
| main.mjs | Szenenlebenszyklus, Pausen, Profilwechsel, Physiktakt, Schließen | Neustart mit demselben Testprofil erfolgreich |

## Reihenfolge der weiteren Übertragung

1. **Bestehende Daten schützen.** JSON immer aus dem bisherigen Spiel exportieren. Das Original bleibt erhalten. Der Import akzeptiert nur freie Plätze. Automatische Übernahme aus Browserprofilen findet nicht statt.
2. **Abweichungen in der Bedienung schließen.** Pflanzenbuchsuche, detaillierte Finanzansicht, Kalender, Hilfetexte und Touch-Bedienung benötigen eigene native Lösungen. Bei der Gestaltung fehlen noch zusätzliche Symbole, die vollständige Effektpalette und der frühere Detailgrad der Aktionsklänge.
3. **Abnahme auf Windows.** Die Kernprüfungen, die automatische Eingabefolge und ein freier Spieltag müssen mit derselben Auslieferung bestehen. Native Dateiauswahl, PNG, echte Audioausgabe, Größenänderung und der erneute Start folgen auf dem Zielgerät.
4. **Weiterentwickeln.** Die nächste Formatänderung erhält die vorhandenen Referenzdateien. Erst nach geprüfter Mengenerhaltung Chargen und Frische einführen.

Die alte Umsetzung bleibt eine Vergleichsbasis. Ihre Klassifikationen, Menüpfade und technischen Grenzen sind keine Vorgabe für alle späteren Systeme.
