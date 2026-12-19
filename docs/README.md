# Bloom & Prosper · Dokumentation

[Startseite](../README.md) · [Windows-Version](https://github.com/themakina/Bloom-Prosper/releases/latest) · [Änderungen](../CHANGELOG.md)

## Ich möchte spielen

- [Den ersten Hof starten](../WEITENTAL.md) und [Spieltipps nachschlagen](Weitental2/SPIELTIPPS.md)
- [Obst und Pflanzen kennenlernen](Weitental2/BOTANIK.md) oder [Frische und Verkauf planen](Weitental2/FRISCHE.md)
- [Im Katalog stöbern](BloomContent/README.md) und [die Fachmarktvorschau ausprobieren](../vorschau/README.md)

**In Entwicklung** · [Eigene Beetform zeichnen](Weitental2/SPIELTIPPS.md#wie-lege-ich-ein-rundes-oder-frei-geformtes-beet-an) · [Mehrere Kulturen kombinieren](Weitental2/SPIELTIPPS.md#wie-pflanze-ich-mehrere-kulturen-in-ein-beet) · [Kräuter schneiden und mähen](Weitental2/SPIELTIPPS.md#wie-schneide-ich-kräuter-und-mähe-freie-flächen)

## Ich möchte weiterentwickeln

Lies zuerst den [Projektstand](../PROJECT_STATUS.md) und die [Projektregeln](../AGENTS.md). Die [Prioritäten](../ROADMAP.md) zeigen die nächsten Schritte. Der [Entwicklungsstandard](../DEVELOPMENT_STANDARDS.md) beschreibt den Ablauf einer Änderung.

| Was suche ich? | Einstieg |
| --- | --- |
| Erste Änderung am Projekt | [Einstieg mit Zeilenansicht](Entwicklung/Einstieg.md) · [Dateiverzeichnis](Entwicklung/Dateien.tsv) |
| Idee und Spielregeln | [Master-Konzept](Weitental2/MASTER_CONCEPT.md) · [Spielbalance](../GAME_BALANCE.md) |
| Code und Datenmodell | [Zuständigkeiten](../ARCHITECTURE.md) · [Fachmodelle](Weitental2/ARCHITECTURE.md) · [Godot-Projekt](../native/Tal/project.godot) |
| Bedienung und Darstellung | [Oberfläche](Weitental2/UI_STANDARD.md) · [Gestaltung](Entwicklung/Gestaltung.md) · [Grafik und Messung](Weitental2/GRAFIK.md) |
| Bauen und Alltag | [Haus, Garten und Hofleben](Entwicklung/Hofleben.md) · [Sortimentsnutzen](Entwicklung/Sortiment.md) |
| Inhalte und Werkzeuge | [Kataloge und Bloom Studio](Entwicklung/Kataloge.md) · [Quellen](BloomContent/Quellen.md) |
| Spielwelt und lokale KI | [Architektur](Entwicklung/Spielwelt.md) · [Prüfungen](Entwicklung/KI-Pruefungen.md) · [Zuordnung je Funktion](Hofgarten/KI.tsv) |
| Spielstände | [Format und Kompatibilität](Entwicklung/Spielstaende.md) · [Sicherheit](../SECURITY.md) |
| Bauen und prüfen | [Windows](../BUILD_WINDOWS.md) · [Prüfablauf](../TESTING.md) · [Ergebnisse](Weitental2/TESTING.md) |
| Wartung | [Abhängigkeiten](Hofgarten/ABHAENGIGKEITEN.md) · [Modernisierung](Weitental2/MODERNISIERUNG.md) · [Offene Risiken](../TECHNICAL_DEBT.md) |

## Was ist der verbindliche Stand?

Das [Funktionsregister](../FEATURE_REGISTRY.md) und die [durchsuchbare HTML-Ausgabe](../Anforderungsregister.html) zeigen denselben Bestand. Für eine Änderung bearbeitest du die Quellen. Die [Anleitung zur Registerpflege](../TESTING.md#register-pflegen) beschreibt die Prüfungen und die erneute Ausgabe.

- [Anforderungen](Hofgarten/Anforderungen.psv) · [Teilfunktionen](Hofgarten/Funktionen.psv) · [Nachweise](Hofgarten/Nachweise.psv)
- [Prüfstand je Commit](Hofgarten/Pruefstand.json) · [Prüfbericht](Hofgarten/Pruefbericht.md) · [Stand der Übertragung](../MIGRATION_MATRIX.md)
- [Sicherung des Quellbestands](../BESTANDSSCHUTZ.md) · [Qualitätsprüfung](../CODE_QUALITY.md) · [Registerabgleich](../REGISTRY_AUDIT.md)

## Wo finde ich frühere Unterlagen?

Das [Archiv](../Historie/Dokumentation/README.md) führt zu festen Git-Ständen mit den früheren Spielregeln, Anwendungen und Messwerten. Der [Grundauftrag](ENTWICKLUNGSAUFTRAG.md) und die [Windows-Erweiterung](ERWEITERUNG_WINDOWS.md) liefern weiterhin die ursprünglichen IDs.

Die [Starthilfe und die Bildschirmbilder von Sonnenhof 0.2.0](../Historie/Dokumentation/README.md#sonnenhof-020-für-windows) gehören zur früheren 2D-Ausgabe.

<details>
<summary>Frühere Dateinamen nachschlagen</summary>

| Bisher im Hauptordner | Heutiges Ziel |
| --- | --- |
| `AI_ARCHITECTURE.md`, `AI_TESTING.md` | [Spielwelt](Entwicklung/Spielwelt.md) und [KI-Prüfungen](Entwicklung/KI-Pruefungen.md) |
| `ASSET_GUIDE.md`, `SAVE_FORMAT.md` | [Gestaltung](Entwicklung/Gestaltung.md) und [Spielstände](Entwicklung/Spielstaende.md) |
| `CONTENT_LIBRARY.md`, `BLOOM_STUDIO.md` | [Kataloge](Entwicklung/Kataloge.md) und [Bearbeitung](Entwicklung/Kataloge.md#bloom-studio) |
| `EVENT_SYSTEM.md`, `NPC_BEHAVIOR.md`, `WORLD_SIMULATION.md`, `AI_BALANCING.md`, `PROCEDURAL_GENERATION.md` | [Dorfleben im Sonnenhof](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/Dorfleben.md) |
| `PERFORMANCE.md`, `BENCHMARKS.md` | [Frühere Messwerte](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/Leistung.md) |
| `GAME_DESIGN.md`, `DESIGN_DECISIONS.md` | [Spielidee und Entscheidungen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/Spielidee.md) |
| `MIGRATION.md`, `MODDING.md` | [Datenübernahme](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/Uebernahme.md) |
| `SONNENHOF.md` | [Anleitung zur 2D-Ausgabe](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/Sonnenhof.md) |

</details>
