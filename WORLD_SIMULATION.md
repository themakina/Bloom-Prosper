# Welt und Zeittakte

> 3D · 0.2.0.19 · [Tageslicht, feuchte Erde und Teichoberfläche](docs/Weitental2/GRAFIK.md) leiten sich aus dem Weltzustand ab. Eine geringere Dichte von Wiesendekoration beeinflusst keine Nutzpflanzen.

> 3D · 0.2.0.18 · [Hof, Lager und Dorf](docs/Weitental2/ARCHITECTURE.md) teilen eine Uhr. Nach dem Kauf erhält ein Haushalt verderbliche Vorräte. Das Solardach berücksichtigt Wetter und Jahreszeit. Der Kompost reift auch beim Ausruhen. Eine Lieferung darf die gleiche Ware nie zweimal ausgeben.

> Der historische Fachtext bleibt als Referenz erhalten. Für die laufende 3D-Fassung gelten [Master und Prioritäten](docs/Weitental2/MASTER_CONCEPT.md), [Architektur](docs/Weitental2/ARCHITECTURE.md) und [Migrationsbefunde](MIGRATION_MATRIX.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](docs/Weitental2/ARCHITECTURE.md) und das [Prüfregister](FEATURE_REGISTRY.md).

| Takt | Systeme |
| --- | --- |
| Bild | Kamera, Figurenbilder, Windeffekt, Licht und grafische Wetterpartikel |
| Physikschritt | Manueller Weg, A*-Route, Blickrichtung und Arbeitsdauer |
| Abgeschlossene Handlung | Geld, Waren, Hofgestaltung, Pflege, Erfahrung und Lieferbeziehung |
| Tagesabschluss | Wachstum, Feuchtigkeit, Nährstoffe, Eier, Küche, Marktdruck, Kalender, Wetter und neue Kontakte |
| Ausdrücklicher Aufruf | Dateien, Profilwechsel, Export, Inspektor und Berichte |

Der Tag beginnt um 08:00 Uhr, spätere Tage um 07:00 Uhr. Pro aktiver Sekunde bei einfachem Tempo vergehen 1,35 Spielminuten. In der manuellen Einstellung bleibt die Uhr um 23:59 Uhr stehen. Die Bäuerin kann weiterarbeiten. Erst die bestätigte Tagesgrenze verändert Produktionsdauer und Wachstum. Das Spiel berechnet bei einem Neustart keine nachträglichen Erträge für reale Abwesenheit.

Eine Spieljahreszeit hat 7, 14 oder 28 Tage. Bei Änderung der Länge bleiben das erreichte Jahr und die Saison erhalten. Eine neue Prognose wird beim Abschluss erzeugt. Die aktuelle Wetterlage beeinflusst Wasser und bestimmte Preise. Die Region besitzt noch keinen eigenen Flächenbestand und keine Konkurrenzhöfe.

Für weitere Standorte sind getrennte Ortszustände und aggregierte Materialflüsse vorgesehen. Sichtbare Transporte und vereinfachte Fernsimulation müssen dieselbe Ware eindeutig zuordnen. Eine entladene Region darf kein zweites Exemplar erzeugen.
