# Vom Browser zum Sonnenhof

[Archiv](README.md) · [Heutige Kataloge](../../docs/Entwicklung/Kataloge.md) · [Aktuelle Migration](../../MIGRATION_MATRIX.md)

Der Wechsel von 0.1.1 zu 0.2.0 führte von der Browserfassung zum 2D-Spiel. Die folgenden Arbeitsschritte gelten für die damaligen Daten. Vor einem erneuten Import den Hinweis zum Überschreiben unter [Eigene Inhalte im Quellprojekt](#eigene-inhalte-im-quellprojekt) beachten.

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

## Inhaltsdaten und geplante Erweiterungen

Die gelieferte Version verwendet kuratierte Daten. Ein öffentlicher Mod-Lader oder ein Editor ist noch nicht verfügbar. Dateien aus fremden Quellen müssen zum Spielen nicht ausgeführt werden.

### Eigene Inhalte im Quellprojekt

Der Kern bindet [catalog.json](../../native/Core/catalog.json) ein. Er enthält Waren, Bedarfe, Objekte, Rezepte, Ziele, Gebäude, Käufer und den Referenzhof. Der Client verwendet dieselben Kennungen für die zugehörigen Texturen. Eine Änderung im Katalog benötigt einen Neubau.

Die erste Übernahme ist mit `node native/Tools/transfer.cjs` und dem Zusatzmodul `@napi-rs/canvas` nachvollziehbar. Sie liest `src/data.mjs`, `src/growth.mjs` und [buyers.json](../../native/Tools/buyers.json) und überschreibt die entsprechenden Daten und Zwischenbilder. Sie ist keine Voraussetzung für den Build. Vor einer erneuten Übernahme eigene Änderungen in Git sichern. Schriften liegen bereits im nativen Ressourcenverzeichnis.

Neue Käufer brauchen stabile IDs, gültige Waren, positive Gewichtungen, begrenzte Mengen und Budgets. Neue Waren benötigen alle vollständigen Lagereinträge und den Zustand im Markt. Eine neue Pflanze benötigt außerdem Bedarf, Saatbestand, Erntefolge, Pflanzenfamilie und passende Bilder. Die Prüfungen für frühere Spielstände müssen vor einer neuen Auslieferung eine ausdrückliche Migration abdecken.

### Spätere Schnittstelle

Ein Datenpaket soll Version, Abhängigkeiten, Namensraum und deklarative Inhalte angeben. Referenzen, rekursive Abhängigkeiten, Mengen, zulässige Pfade und Größenlimits vor dem Aktivieren gemeinsam prüfen. Bei einem Fehler bleibt die bisherige Inhaltsmenge aktiv. Fehlt beim Laden eine externe Definition, darf die Anwendung den Originalhof nicht überschreiben. Freie Skriptausführung wird für reine Inhaltsmods nicht vorausgesetzt.
