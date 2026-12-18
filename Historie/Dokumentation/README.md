# Frühere Fassungen im Git-Verlauf

[Zur aktuellen Dokumentation](../../docs/README.md) · [Ursprüngliche Git-Objekte](../README.md) · [Vollständiger Stand vor der Bereinigung](https://github.com/themakina/Bloom-Prosper/tree/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586)

Der letzte gemeinsame Stand der alten HTML-Ausgabe, des 2D-Spiels und der heutigen 3D-Entwicklung ist `81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586`. Für einen Vergleich lassen sich die Dateien dort einzeln lesen. Der aktuelle Arbeitsbaum enthält die heute benötigten Quellen, Testdaten und Nachweise.

| Gesucht | Fester Git-Stand | Heute |
| --- | --- | --- |
| Browserfassung 0.1.1 | [HTML](https://github.com/themakina/Bloom-Prosper/blob/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/Bloom-Prosper.html) · [Quelltext](https://github.com/themakina/Bloom-Prosper/tree/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/src) · [Assets](https://github.com/themakina/Bloom-Prosper/tree/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/assets) · [Tests](https://github.com/themakina/Bloom-Prosper/tree/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/tests) | [Fachmarkt-Vorschau](../../vorschau/README.md) |
| Sonnenhof in 2D | [Godot-Projekt](https://github.com/themakina/Bloom-Prosper/tree/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/native/Client) · [Spielanleitung](https://github.com/themakina/Bloom-Prosper/blob/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/Historie/Dokumentation/Sonnenhof.md) · [PDF](https://github.com/themakina/Bloom-Prosper/blob/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/Bloom-Prosper-Spielanleitung.pdf) | [Weitental](../../WEITENTAL.md) |
| Frühere Architektur und Entscheidungen | [Dokumentationsarchiv](https://github.com/themakina/Bloom-Prosper/tree/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/Historie/Dokumentation) · [Erste 3D-Fassung](https://github.com/themakina/Bloom-Prosper/tree/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/docs/Weitental) | [Zuständigkeiten](../../ARCHITECTURE.md) |
| Frühere Prüfungen | [Messreihen und Versionsberichte](https://github.com/themakina/Bloom-Prosper/tree/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/docs/Weitental2) · [Methodenvergleiche](https://github.com/themakina/Bloom-Prosper/tree/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/docs/Hofgarten) | [Prüfstand](../../docs/Weitental2/TESTING.md) |
| Historische Aufträge | [Gesamttext](https://github.com/themakina/Bloom-Prosper/blob/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/Bloom-Prosper-Masterauftrag.md) · [Register 0.2.0](https://github.com/themakina/Bloom-Prosper/blob/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/FEATURE_REGISTRY-0.2.0.md) | [Originale und heutige Zuordnung](../../FEATURE_REGISTRY.md) |

## Einen früheren Stand öffnen

Im vollständigen Git-Klon kann ein zweiter Arbeitsordner den früheren Stand aufnehmen. Laufende Änderungen bleiben im bisherigen Ordner erhalten.

```sh
git worktree add --detach ../Bloom-Archiv 81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586
```

Der [Änderungsverlauf](../../CHANGELOG.md) verweist auf die jeweiligen Versionsberichte. Die Vergleichsdaten für Betriebsrechnung, Zeitmessung und Wegprüfung, die [alten Ladeproben](../../tests/fixtures), der [Archivschutz](../../docs/Hofgarten/Archiv/README.md) und die [aktuelle Prüfkette](../../docs/Hofgarten/Pruefstand.json) bleiben im aktiven Projekt.
