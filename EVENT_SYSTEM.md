# Ereignisse und ihre Folgen

> Der historische Fachtext bleibt als Referenz erhalten. Für die laufende 3D-Fassung gelten [Master und Prioritäten](docs/Weitental2/MASTER_CONCEPT.md), [Architektur](docs/Weitental2/ARCHITECTURE.md) und [Migrationsbefunde](MIGRATION_MATRIX.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](docs/Weitental2/MASTER_CONCEPT.md) und das [Prüfregister](FEATURE_REGISTRY.md).

Der erste Ereignistyp ist eine regionale Kaufanfrage. Sie ist vom regulären Auftragsbrett getrennt. Ihre Laufzeit umfasst den Erzeugungstag und die beiden folgenden Tage. Das Verstreichen ist ohne Geld- oder Rufverlust möglich.

1. Beim Tageswechsel läuft eine alte Anfrage gegebenenfalls aus. Der Direktor schreibt den Grund in die Chronik.
2. Er aktualisiert die verfügbaren Käuferbudgets anhand tatsächlich verbuchter Einkäufe.
3. Nur bei freier Anfrage und aktivierter Regel prüft er jede Kombination aus Person und bevorzugter Ware. Vorrat, Budget und persönliche Pause müssen passen.
4. Eine gewichtete Auswahl einschließlich der Möglichkeit „heute nichts“ erzeugt höchstens eine Anfrage. Die Anfrage hält weder Ware noch Geld des Hofs fest.
5. „Jetzt liefern“ prüft ID, Zeit, Budget und verfügbaren Bestand erneut. Zuerst werden die niedrigeren Qualitäten entnommen. Danach erhält der Hof den Erlös und der Käufer wird belastet. Die Anfrage wird geschlossen.
6. Nur die erfolgreiche Lieferung stärkt die Beziehung. Ein erneuter Klick auf dieselbe ID ist wirkungslos.

Beispiel aus dem geprüften Startprofil. Nach dem Einkochen bleibt eine Tomate übrig. Emil meldet sich an Tag 2 und bietet 19 Münzen bis Tag 4. Bei vorherigem Verkauf der letzten Tomate scheitert die Lieferung ohne Buchung. Im geprüften Referenzhof erhöht die Lieferung die Kasse von 217 auf 236 Münzen.

Andere Ereignisarten, Verzweigungen und gemeinsame Folgeketten fehlen noch. Dafür später Ursachen-IDs, Konfliktgruppen, maximale Tiefe, Ablaufzeit und Abbruchgrund speichern. Eine Zeitung darf erst nach erfolgreicher Zustandsänderung über einen Abschluss berichten.
