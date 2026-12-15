# Prüfbericht 0.2.0.8 · Ausruhen und Dorfhandel

14. Dezember 2026 · [Master und Roadmap](MASTER_CONCEPT.md) · [Prüflauf und Git-Bestand](../../BESTANDSSCHUTZ.md) · [Archiv 0.2.0.7](TESTING-0.2.0.7.md)

Alle folgenden Laufzeitprüfungen erfolgten unter Linux mit .NET 8 und Godot 4.5.1 .NET. Der Spielcode entspricht 36fa7e2. Die nachfolgenden Änderungen betreffen Prüfwerkzeuge, Register und Dokumentation. Der Windows-Export wurde auf Dateiebene geprüft. Es gab keinen Spieltest unter Windows, auf dem Legion oder der RTX 5080. Offen bleiben die persönliche Abnahme von Spielfluss und Spielspaß, die Tonqualität sowie belastbare Bildraten.

## Was im Spiel und Kern geprüft wurde

- [Uhr und Bedürfnisse](../../native/TalTests/ClockTests.cs). Der Sprung von 23:59 nach 00:00 liefert genau eine Tagesbilanz. Geprüft sind Uhrüberlauf mit Restzeit, Abbruch, Schlaf bis 06:35, Speichern und Laden, vorzeitiges Wecken, Essen, Trinken und laufende Arbeit. Ein Nickerchen am selben Tag gewährt keinen Wachstumsschritt. Im Nachtfall werden Wachstum und Regen tatsächlich angewendet. Verkauf über Mitternacht bindet Preis und Ware. Verderbliche Reservierungen werden freigegeben.
- [Dorfhandel](../../native/TalTests/RequestTests.cs). Für die erste geeignete Ernte im Prüfhof zahlt Johann 14 € statt des regulären 11-€-Erlöses. Geprüft sind Direktbuchungsschutz, Rückweg, falsche Daten, erneutes Laden, Frist und genau eine Zahlung bei eigener Übergabe oder Mira. Über 160 Tage mit Prüfvorrat wurden 19 Übergaben über zusammen 300 € aus 300 € Käuferbudget ausgeführt. Eine selbsttragende Regionalwirtschaft ist damit noch nicht belegt.
- [Spielablauf im Godot-Client](Tests8/Spielablauf-Linux.txt). Automatisierte Eingaben prüfen unter anderem den Wecker bis 06:30, Pause, Schlafspielstand, Brunnen, Morgenhinweis, Anzeige um Mitternacht und Auftragsannahme aus dem Hofbuch. Die [grafische Wiederholung](Tests8/Grafik-Linux.txt) lief mit Mesa llvmpipe im Compatibility-Modus. Bei einer ersten Aufnahme lief das Hilfsprogramm nach dem letzten Prüfschritt beim Beenden ins Zeitlimit. Der erneute Lauf mit 960 × 540 endete regulär. Die Sichtprüfung umfasste auch Regler und Nachtansicht bei 1280 × 720. Das virtuelle Fenster weist Einschränkungen beim Frame-Pacing auf. Keine GPU-Leistungsmessung.
- [Simulationsprotokoll](Tests8/Build-und-Spieltests.txt) und [älterer Kern](Tests8/Bloom-Core.txt). Der ruhende 3D-Hof ohne Handel behält über 5.600 Tagesabschlüsse 32 €. Die separate ältere Kernprüfung deckt drei Seeds über je 50 Spieljahre ab. Beides ersetzt keinen 100-Jahre-Test eines aktiv ausgebauten 3D-Betriebs. Eine echte Ernte aus 0.2.0.7 und die Aussaat aus 0.2.0.6 werden weiterverwendet.

## Entscheidung zwischen Saat und Wasser

[Sechs Anbaufolgen pro Variante](../../native/TalTests/GardenTrials.cs) auf 4 m² bei Seed 263. Einnahmen abzüglich Saat zum Wiederbeschaffungswert. Zeit und Wasser sind separate Größen. Kein vollständiger Betriebsgewinn.

| Art | Dichte | Tage | Ernte | Wasser | Minuten | Ergebnis |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Radieschen | weit | 12 | 6 | 31 l | 565 | 49 € |
| Radieschen | normal | 12 | 6 | 37 l | 568 | 44 € |
| Radieschen | eng | 12 | 12 | 52 l | 601 | 72 € |
| Möhren | weit | 18 | 6 | 52 l | 631 | 65 € |
| Möhren | normal | 18 | 6 | 64 l | 634 | 65 € |
| Möhren | eng | 18 | 12 | 94 l | 680 | 108 € |

Eng steht in diesem Versuch beim Erlös je Fläche vorn. Weite Möhren ergeben rund 1,25 € je Liter, enge rund 1,15 €. Die normale Dichte hat hier keinen klaren Vorteil. Weitere Wetterlagen und knappe Wasservorräte prüfen, bevor die Güte- und Ertragsregeln verändert werden.

## Nachvollziehbarkeit

- [Messung](Tests8/Messung/Abdeckung.json). 122 von 122 instrumentierten Einstiegen im Kern und 267 von 267 in TalCore wurden aufgerufen. 71 Symbole ohne Messpunkt. Die Messung belegt weder Zweigabdeckung noch die Vollständigkeit jeder Funktion.
- [Archiv und Git](Tests8/Git-Probe.txt), [Einzelvergleich](Tests8/Von0207/Methoden.tsv), [Register](Tests8/Register.txt), [Filter mit nachgebildetem DOM](Tests8/Filter.txt) und [Windows-Archiv](Tests8/Windows-Archiv.txt). Die ursprünglichen 898 fehlenden Alpha-Zeilen und 364 HF-Definitionen bleiben ausstehend.
- Die reproduzierbaren Aufrufe stehen im [Bestandsschutz](../../BESTANDSSCHUTZ.md). Auf Windows bitte insbesondere Erststart, Altspielstand, Speichern während Schlaf, 23:59 im Markttransport, Menüfokus, Audio und Kameraführung auf echter Hardware prüfen.
