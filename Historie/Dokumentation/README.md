# Frühere Fassungen im Git-Verlauf

[Zur aktuellen Dokumentation](../../docs/README.md) · [Ursprüngliche Git-Objekte](../README.md) · [Vollständiger Stand vor der Bereinigung](https://github.com/themakina/Bloom-Prosper/tree/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432)

Der letzte gemeinsame Stand der alten HTML-Ausgabe, des 2D-Spiels und der heutigen 3D-Entwicklung ist `35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432`. Für einen Vergleich lassen sich die Dateien dort einzeln lesen. Der aktuelle Arbeitsbaum enthält die heute benötigten Quellen, Testdaten und Nachweise.

| Gesucht | Fester Git-Stand | Heute |
| --- | --- | --- |
| Browserfassung 0.1.1 | [HTML](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Bloom-Prosper.html) · [Quelltext](https://github.com/themakina/Bloom-Prosper/tree/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/src) · [Assets](https://github.com/themakina/Bloom-Prosper/tree/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/assets) · [Tests](https://github.com/themakina/Bloom-Prosper/tree/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/tests) | [Fachmarkt-Vorschau](../../vorschau/README.md) |
| Sonnenhof in 2D | [Godot-Projekt](https://github.com/themakina/Bloom-Prosper/tree/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/native/Client) · [Spielanleitung](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/Sonnenhof.md) · [PDF](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Bloom-Prosper-Spielanleitung.pdf) | [Weitental](../../WEITENTAL.md) |
| Frühere Architektur und Entscheidungen | [Dokumentationsarchiv](https://github.com/themakina/Bloom-Prosper/tree/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation) · [Erste 3D-Fassung](https://github.com/themakina/Bloom-Prosper/tree/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental) | [Zuständigkeiten](../../ARCHITECTURE.md) |
| Frühere Prüfungen | [Messreihen und Versionsberichte](https://github.com/themakina/Bloom-Prosper/tree/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2) · [Methodenvergleiche](https://github.com/themakina/Bloom-Prosper/tree/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Hofgarten) | [Prüfstand](../../docs/Weitental2/TESTING.md) |
| Historische Aufträge | [Gesamttext](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Bloom-Prosper-Masterauftrag.md) · [Register 0.2.0](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/FEATURE_REGISTRY-0.2.0.md) | [Originale und heutige Zuordnung](../../FEATURE_REGISTRY.md) |

## Einen früheren Stand öffnen

Im vollständigen Git-Klon kann ein zweiter Arbeitsordner den früheren Stand aufnehmen. Laufende Änderungen bleiben im bisherigen Ordner erhalten.

```sh
git worktree add --detach ../Bloom-Archiv 35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432
```

Der [Änderungsverlauf](../../CHANGELOG.md) verweist auf die jeweiligen Versionsberichte. Die Vergleichsdaten für Betriebsrechnung, Zeitmessung und Wegprüfung, die [alten Ladeproben](../../tests/fixtures), der [Archivschutz](../../docs/Hofgarten/Archiv/README.md) und die [aktuelle Prüfkette](../../docs/Hofgarten/Pruefstand.json) bleiben im aktiven Projekt.
