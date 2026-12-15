# Bloom & Prosper – Deine Welt, dein Hof

Baue deinen Hof auf, pflege Pflanzen und handle mit den Haushalten im Dorf.

## Spielen

[Letzte Veröffentlichung und Windows-Download](https://github.com/themakina/Bloom-Prosper/releases/latest) · [Änderungen](CHANGELOG.md) · [Spielanleitung](native/TalTests/SPIELSTART.txt)

Entpacke die Windows-ZIP vollständig und starte **BloomAndProsper.exe**. Das Spiel funktioniert offline. Das optionale Sprachmodell ist separat erhältlich. Die automatisch von GitHub erstellten Quellarchive enthalten keine spielbare Windows-Version.

- **Erster Einkauf** führt dich unter **Hilfe → Lernwege** durch den Fachmarkt. [Weitere Spieltipps](docs/Weitental2/SPIELTIPPS.md)
- **F1** erklärt das aktuelle Menü. **Strg + K** findet Objekte und Aktionen. **F8** erklärt gesperrte Aktionen.
- **Vegetation → Standort** zeigt Licht und Wasserbedarf. Unter **Pflanzenverlauf** erkennst du die Folgen deiner Pflege.
- **Esc → Bloom Intelligence → Tagesplanung** zeigt Pflegewege und Dorfleben. [Alle Spielwege nach Version](WEITENTAL.md)

## Weiterentwickeln

**[Projektstand und Arbeitsbeginn](PROJECT_STATUS.md)** · [Projektregeln](AGENTS.md) · [Nächste Aufgaben](ROADMAP.md)

`main` enthält die laufende Entwicklung. Ein Release-Tag fixiert den zugehörigen Quellstand. Spielbare Pakete stehen unter [Releases](https://github.com/themakina/Bloom-Prosper/releases). Änderungen nach einem Tag können bereits auf `main` liegen, bevor ein neues Paket verfügbar ist.

| Aufgabe | Einstieg |
| --- | --- |
| Spiel öffnen und bauen | [Godot-Projekt](native/Tal/project.godot) · [Windows-Build](BUILD_WINDOWS.md) |
| Spielcode verstehen | [Architektur](ARCHITECTURE.md) · [Bedienung](docs/Weitental2/UI_STANDARD.md) · [Grafik](docs/Weitental2/GRAFIK.md) |
| Funktionen prüfen | [Register](FEATURE_REGISTRY.md) · [Suchbare HTML-Datei zum lokalen Öffnen](Anforderungsregister.html) · [KI-Zuordnung](docs/Hofgarten/KI.tsv) |
| Inhalte pflegen | [Kataloge](docs/BloomContent/README.md) · [Bloom Studio](BLOOM_STUDIO.md) |
| Änderungen absichern | [Prüfablauf](TESTING.md) · [Sicherung](BESTANDSSCHUTZ.md) · [Historie](Historie/Dokumentation/README.md) |

Die [Fachmarktvorschau](vorschau) hat einen eigenen lokalen Speicher. Sie deckt den Weg vom Einkauf bis zur ersten Beetpflege ab.
