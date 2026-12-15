# Prüfbericht 0.2.0.7

14. Dezember 2026 · [Master](MASTER_CONCEPT.md) · [Git-Vergleich](../../BESTANDSSCHUTZ.md) · [Vorgänger](TESTING-0.2.0.6.md) · [Abnahme je Thema](../../MECHANIKEN.tsv)

Spielcode 9fb347274ac09bb4b7440fd05d1b9a4cf72086b5. Die Tests liefen unter Linux mit .NET 8 und Godot 4.5.1 .NET. Der Windows-x64-Export stammt aus einem frischen Archiv dieses Commits. Keine Ausführung unter Windows, keine Messung auf dem Lenovo oder der RTX 5080, keine menschliche oder aktuelle grafische Abnahme. Die feste Bildrate im Eingabetest dient der Reproduzierbarkeit. Es sind keine Leistungswerte.

## Durchgängiger Spielablauf

Der [Godot-Test](Tests7/Spielablauf-Linux.txt) beginnt mit 32 €, erreicht über Handarbeit und Verkauf Tag 37, erweitert denselben Hof von 576 auf 1.152 m² und prüft Kauf und Einsatz der Schubkarre. Der weitere Verlauf prüft Hühner, Nachzucht, Verarbeitung, Hof- und Marktverkauf sowie die Helferin. Die gespeicherte Lieferung wird nach dem Neustart genau einmal für 43 € übergeben. Im Eingabetest wurden unter anderem Talbote und Hofrat, Fotoansicht mit Eingabesperre, Palette, Nachkauf bei Saatmangel und Aussaat geprüft. Der Sammeltext „acht Referenzmenüs“ bezeichnet die getesteten Bedienfelder einschließlich Stationsprogramm. Die Fuhrparkverwaltung bleibt ohne Fahrzeugtest.

## Abstände im Radieschenbeet

Der Versuch verwendet denselben Seed 263, identische Beetgröße und zwei Wachstumsabschlüsse. Die Wasserwerte sind Feuchtepunkte im Spiel. Das Modell rechnet eine Saatportion in Belegungsplätze um. Es simuliert keine Einzelpflanzenbiomasse.

| Saatmuster | Plätze | Portionen | Wasser je Wachstum | Erntemenge | Gütestufe |
| --- | ---: | ---: | ---: | ---: | ---: |
| Weit | 12 | 1 | 34 | 1 | 1 |
| Normal | 16 | 1 | 45 | 1 | 1 |
| Eng | 20 | 2 | 56 | 2 | 0 |

[Messwerte](Tests7/Build-und-Spieltests.txt) · [Testcode](../../native/TalTests/ContinuityTests.cs)

Alle acht Gartenarten werden auf Richtmaß, Verbrauch und Normwerte geprüft. Der vollständige Dichtezyklus ist hier für Radieschen belegt. Bei drei Beeten und vier Saatportionen sind maximal zwei enge Aufträge reservierbar. Ein Storno vor der Ausführung belastet keinen Vorrat. Auftragsdauer, tatsächlicher Verbrauch, Boden, Lagerzugang und Güte werden einzeln kontrolliert. Ein falscher Dichtewert im Auftrag oder Beet wird abgewiesen. Die Gegenprobe zur Nährstoffempfehlung prüft die Schwelle zwischen normaler und enger Pflanzung. Die Kostenvorteile je Kultur über viele Anbaufolgen sind offen.

Die bestehenden 42-Tage-Tests verwenden je sechs Höfe in Reihen- und Eckanordnung. Beide erreichen einen Verkaufsstand und eine Station durch eigene Einnahmen. Die Geflügelprobe dauert 120 Nächte. Die [elf Gruppen des Desktop-Kerns](Tests7/Bloom-Core.txt) enthalten getrennt davon drei Läufe zu je 50 Jahren. Diese Aussage darf nicht auf die vollständige 3D-Welt übertragen werden.

## Bestand und entdeckte Regression

Die laufende Aussaat stammt aus dem Quellstand 73b2842. Der Test lädt [den alten Auftrag](../../native/TalTests/Fixtures/Aussaat0206.bloomtal), stellt Normalabstand her, führt ihn aus und prüft drei verbleibende Portionen. SHA-256 der Eingabe ist f51abf97a7a2da7cc7b79c9ced0d19882f0b2d223bd68be3de33dbcd095f7fad. Nicht alle historischen Spielstände sind damit abgenommen.

Beim gleichzeitigen Test beider Laufzeiten schlug der alte Export in Saves.Validate wegen eines fremden Marktschlüssels fehl. Mit getrennten Warenkatalogen funktionieren Desktop-Export und 3D-Laden wieder im selben Prozess. Der Pumpentest nutzt ausdrücklich 200 € Testkapital. Ein voller Tank verhindert den Abbau, die leere Anlage wird mitsamt Programm entfernt. Das reguläre Anfangskapital bleibt bei 32 €.

## Gemessene Reichweite der Tests

Die [Messhilfe](../../native/Tools/abdeckung.py) fügt in temporären Kopien von Bloom.Core und Tal.Core Zählpunkte am Methodeneingang ein. Beide Testprogramme laufen separat gegen diese Kopien. Die ausgelieferte Anwendung enthält keine Messpunkte. Erfasst wird, ob eine ausführbare Routine im jeweiligen Lauf mindestens einmal betreten wurde.

| Bereich | Referenz 0.2.0.6 | 0.2.0.7 |
| --- | ---: | ---: |
| Bloom.Core | 102 von 109 | 118 von 118 |
| Tal.Core | 230 von 233 | 240 von 240 |
| Vereinigung | 332 von 342 | 358 von 358 |
| Einträge ohne Messpunkt | 51 | 57 |

[Vorher](Tests7/Basis/Abdeckung.tsv) · [Heute](Tests7/Messung/Abdeckung.tsv) · [Unterschiede](Tests7/Messung/Abdeckungsdelta.tsv) · [Summen](Tests7/Messung/Abdeckung.json)

Kein zuvor gemessener Aufruf ist entfallen. Ausgenommen sind unter anderem automatisch implementierte Zugriffsmethoden, reine Deklarationen und Primärkonstruktoren ohne expliziten Körper. Diese Messung prüft weder alle Verzweigungen und Kombinationen noch den 3D-Renderer, Wahrnehmung oder Spielspaß. Die Zahl der aufgerufenen Methoden ist keine Prozentangabe zur Fertigstellung.

## Prüfgrenzen und Wiederholung

- [Archivtest](Tests7/Git-Probe.txt) mit kontrolliertem Testbundle in temporären Git-Kopien. Kein Alpha-Import.
- [Registertest](Tests7/Register.txt) mit 19 absichtlich beschädigten Eingaben. [HTML-Test](Tests7/Filter.txt) mit simulierten DOM-Elementen und umkehrbaren Verweisen.
- [Windows-Paket](Tests7/Windows-Archiv.txt) mit 198 Einträgen, CRC, PE32+, PCK, den drei Spielassemblies, lokaler Laufzeit und Bytevergleich. Ein früher abgebrochener Export ohne vollständige Bibliotheken wurde verworfen. Ein Prüflauf mit einem .NET-Arbeitsprozessor erzeugte das vollständige Paket.
- [Wiederholbarer Git-Lauf](../../BESTANDSSCHUTZ.md) mit Prüfung auf fehlende Funktionen, verlorene Daten und zuvor erreichte Methoden. Unter Windows nach dem vollständigen Entpacken zusätzlich Spieltest.ps1 ausführen. Die spätere manuelle Abnahme umfasst Eingabe, Erreichbarkeit, freie Kamera und Rückkehr aus dem Fotomodus, Arbeitsdarstellung, Ton, fehlende Ressourcen und Speichern bei laufenden Aufträgen.
