# Käufer und Figuren

> 3D · 0.2.0.18 · [Haushalte](docs/Weitental2/ARCHITECTURE.md) vergleichen Frische, Vorlieben, Weg, Bedarf und Etat. Sie verbrauchen aus ihren Vorräten und können Einkäufe verlieren. Berufslohn von außerhalb und regionale Weitergabe von Überschüssen bleiben als solche erkennbar.

> Der historische Fachtext bleibt als Referenz erhalten. Für die laufende 3D-Fassung gelten [Master und Prioritäten](docs/Weitental2/MASTER_CONCEPT.md), [Architektur](docs/Weitental2/ARCHITECTURE.md) und [Migrationsbefunde](MIGRATION_MATRIX.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](docs/Weitental2/MASTER_CONCEPT.md) und das [Prüfregister](FEATURE_REGISTRY.md).

Die vier Käufer verfügen über feste Interessen und veränderliche Budgets, Pausen und Beziehungen. Das Modell entscheidet einmal am Spielmorgen über mögliche Kontakte. Eigenständige Tagesroutinen, räumliche Bewegungen und konkurrierende Betriebe sind noch offen.

| Käufer | Interesse | Budgetgrenze | Höchstmenge | Pause in Tagen |
| --- | --- | ---: | ---: | ---: |
| Mila, Wiesencafé | Erdbeere, Konfitüre, Ei | 380 | 3 | 5 |
| Johann, Mühle | Radieschen, Salat, Möhre, Kürbis | 300 | 4 | 4 |
| Emil, Gasthaus | Tomate, Soße, Kürbis | 360 | 3 | 4 |
| Lotte, Markt | Lavendel, Sonnenblume | 260 | 3 | 6 |

Die Pause beginnt mit der Anfrage. Eine erfüllte Bestellung erhöht den Beziehungszähler des Käufers. Frühere Lieferungen wirken begrenzt auf Auswahl und Vergütung. Wer wenig einnimmt, verliert keinen Auftrag durch einen künstlichen Malus. Nicht jede Ware findet immer einen besonderen Abnehmer.

Die Hennen Greta und Rosi haben eigene Grafiken, aber noch einen gemeinsamen Zustand. Die Katze und das Küken sind dekorativ. Die Bäuerin bewegt sich über eine echte Arbeitsfolge mit Wegplanung. Sie ist keine autonom wirtschaftende Dorfbewohnerin. Als Nächstes sollen Tiervertrauen, Vorlieben und individuelle Wege aus beobachtbaren Pflegehandlungen entstehen.
