# Entscheidungen zur Alpha 3 im Stand 0.2.0.10

14. Dezember 2026 · [Master](../../Weitental2/MASTER_CONCEPT.md) · [Register](../../../FEATURE_REGISTRY.md) · [Migrationsmatrix](../../../MIGRATION_MATRIX.md) · [Quellstand und Prüfsummen](Referenz.json)

Die jüngsten ausdrücklichen Entscheidungen haben Vorrang. Danach gelten das heutige Master-Konzept und die Fachunterlagen, dann Implementierung und Register auf **hofgarten**. Die Alpha 3 dient als historischer Beleg. Für jede Übernahme sind ein konkreter Nutzen, Prüfung gegen neuere Entscheidungen, ein heutiger Zielpfad und ein Regressionstest nötig. Bei Konflikten bleibt die Funktion deaktiviert.

## So liest man die Entscheidungen

- [Entscheidungen.tsv](Entscheidungen.tsv) hat je eine Zeile für alle 3.124 Originaltexte und 364 HF-Definitionen aus der Alpha 3. Original-ID, Wortlaut, damaliger HF-Bezug, Punkte der Definition, aktueller fachlicher Prüfbezug und Entscheidungsgrund bleiben nebeneinander erhalten. Der BP-Bezug dient der Navigation und erteilt keine Freigabe. Die 2.226 G/E-Texte stimmen einzeln mit der bisherigen Quelle überein. Z, M, BE und N ergänzen das Archiv um 508, 275, 62 und 53 Texte. Historische Punkte gehen mit Gewicht null in die aktuelle Rechnung ein.
- [Themen.psv](Themen.psv) enthält die fachlichen Bezugspunkte der HF-Gruppen. Einzelentscheidungen können präziser zugeordnet sein. Beispielsweise fällt E08-0230 unter Leistungstests, muss aber wegen der getrennten Betriebe zurückgestellt bleiben.
- [Funktionen.tsv](Funktionen.tsv) enthält Pfad, Zeile, Symbol, Vergleich, BP-Bezug und Einzelentscheidung. Roslyn erfasst 935 C#-Symbole in 92 Dateien. 101 Tokenfolgen sind identisch, 96 geändert, fünf verschoben und geändert, eine Signatur geändert und 732 ohne exaktes Ziel. Die unmittelbar vergleichbaren Stellen stehen neben dem Original. Die Skriptprüfung erfasst zusätzlich 591 JavaScript-Funktionen einschließlich Callbacks, 100 Python-Definitionen einschließlich Lambdas und eine benannte PowerShell-Funktion. Bei Skripten steht der Dateihash mit Zeile und Spalte, bei C# der Tokenhash. Nicht benannte PowerShell-Blöcke und implizite Compilerfunktionen sind keine eigenen Einträge.
- Die Klassifikation ist ein regelgestützter Abgleich mit fachlichen Einzelkorrekturen. Große Gruppen teilen sich die gleiche Entscheidung, etwa die stillgelegten Browser-Callbacks. Ein fehlender Signaturtreffer belegt keine Löschung. Gleicher Code belegt keine Erreichbarkeit aus der Oberfläche. Funktionsgleichheit, Spielspaß und visuelle Qualität sind damit nicht abgenommen. Der Archivzweig wurde weder ausgeführt noch in die laufende Anwendung geladen.

## Maßgebliche Konflikte und Nutzen

| Beleg aus Alpha 3 | Heutige Entscheidung und nächste Probe |
| --- | --- |
| Z07-0293 und M12-1201 | Schweine und Folgeprodukte entfallen vollständig. Die anderen Tierarten der Sammelanforderung bleiben einzeln prüfbar. Die vier damaligen Weidearten Rind, Schaf, Ziege und Gans benötigen zuerst bezahlte Flächen und Futter. |
| HF-ALTSTIL, HF-STANDARD, HF-ALTSYSTEM, N-004 | Native strategische 3D-Welt der Gegenwart, neue Häuser neben älterem Bestand. Eine zusätzliche Projektion derselben Welt ist denkbar. Kein F8-Wechsel zu einem historischen Client. |
| HF-START, M40-4001, M48-4801, Z04-0143 | Ein ausbaubarer Hof. Betroffene Referenzbilder nur aus tatsächlichem Ausbau. Keine vorbereitete Weide, Maschinen, getrennten Hofkarten oder alten Grundstückspreise. |
| HF-ZEIT und HF-VORLAUF | Ausruhen mit Zielzeit, Pause und Ablauf über Mitternacht. Mehrtägiger Sprung bleibt ungeklärt und ausgeschaltet. |
| Fleet.FuelQuote und PayRate | Die frühere Aufrundung auf volle Euro sowie eine Festrate bis 30 € entfallen. Centgenaues Angebot, Teilfüllung und Schlussrate vor der ersten realen Buchung prüfen. |
| Diesel.Consumption, RegisterTime, Fleet.Service | Last, Verschleiß und Service sind fachliche Kandidaten. Der alte Umrechnungsfaktor von 1,35 Spielminuten pro Sekunde passt nicht zur heutigen Uhr. Kein Traktor im Handstart. |
| ValleyNight | Das frühere Unternehmen kann Ertrag als Umsatz vereinnahmen, ohne dass derselbe Verkauf die Kasse eines Käufers belastet. Für die spätere Integration zuerst Charge und zahlungsfähige Gegenseite binden. |
| LocalVoice.Choose, ParseChoice und Game.Confirm | Die Beschränkung auf angebotene Optionen und die erneute Validierung sind nützlich. Nur gegen heutige IDs, Reservierungen und Centpreise prüfen. Modell, Dienst und alte UI bleiben getrennt. |
| SmallholderLab.Run | Selektiv übernommen ist das Prüfprinzip. Der [heutige Lauf](../../../native/Tools/Langzeit/Program.cs) misst nach Arbeitsaufträgen den niedrigsten Kontostand, erfasst Langzeitstichproben und bildet einen SHA-256-Endwert nach dem Laden. Grundstück und Besitz werden täglich kontrolliert. Keine alten Geldtypen, Startpakete oder festen Wegpunkte. |

## Dauerhafte Kontrolle

Der ursprüngliche Zeitpunkt der Entscheidung ist durch [Referenz.json](Referenz.json) und den Git-Stand der Version festgehalten. Bei einem neuen Entscheid die alte Zeile im historischen Stand bewahren, Änderung mit ID, konkretem Auftrag, Test und Geltung protokollieren und den Prüfschutz gezielt anpassen. Automatische Importe dürfen die festgeschriebenen Tabellen nicht neu erzeugen.

[archivschutz.py](../../../native/Tools/archivschutz.py) prüft beim Registerbau Prüfsummen, Bezug, ausgeschlossene Inhaltsbegriffe und gesperrte Zuordnungen. Die Freigabe prüft zusätzlich Archiv-Refs, gemeinsamen Vorfahren, Originaltabellen und unverändert zurückkopierte alte Symbol- und Hashpaare. [25 Negativproben](https://github.com/themakina/Bloom-Prosper/blob/81df079e4bafbd10081b274b15d4dea78f5a8ecaf7a24e96615f4ea3b5ee4586/docs/Weitental2/Tests10/Register.txt) ergänzen die regulären Szenen- und Wirtschaftstests. Umbenannte, umgeschriebene oder semantisch neue Varianten erfordern weiterhin Codeprüfung und fachliche Abnahme.
