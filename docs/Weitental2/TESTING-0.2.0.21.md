# 0.2.0.21 · Fachmarkt und Hofarbeit

15. Dezember 2026 · [Vorversion](TESTING-0.2.0.20.md) · [Codeprüfung](../../CODE_QUALITY.md) · [Gesamtlauf](Tests21/Endkontrolle.txt) · [Register](../../FEATURE_REGISTRY.md)

Interne Prüfung auf Linux mit Godot 4.5.1 .NET, .NET SDK 8.0.428 und PowerShell 7.5.4. Der veröffentlichte Windows-Export verwendet Spielcode **59e51a7425c9c96d9754d9a1ed75b1b0d9ff323f**. Der zweite Gesamtprüflauf basiert auf **a01dbe72c2cafe04a2c56b109ff9d78548fdcb47**. Beide enthalten denselben Spielcode. Siehe [Paketprüfung des Downloads](Tests21/Windows-Archiv.txt). Die beiden ZIP-Prüfsummen unterscheiden sich. Der direkte Vergleich nach Dateinamen und Inhalt bestätigte alle 199 Einträge bytegleich. Die [zweite Paketprüfung](Tests21/Zweitexport.txt) dokumentiert den separaten Export.

## Was tatsächlich geprüft wurde

| Bereich | Ergebnis und Grenze |
|---|---|
| Einkauf und Bau | [Spielablauf im Godot-Client](Tests21/Spielablauf-Linux.txt) mit Auswahl am Dorfplatz, Merkliste, Kauf, Abholung, Spielstand auf dem Heimweg, Einlagerung und Einbau des Lampenbausatzes ohne zweite Zahlung. Einzelleuchte und Hebelstellung nach Arbeitsabschluss geprüft. Geschlossener Zulauf 0 l, offen 24 l im Testregen. |
| Teilladungen | [Kernprüfungen](Tests21/Build-und-Spieltests.txt) mit 130 Einkaufstagen, 405 Wegen, 1.636 Packungen und 260 Wiederaufnahmen. Zwölf Säcke kosten sechs Handwege, drei mit Korb oder einen mit Schubkarre. Mira, Schichtwechsel und Abbruch geprüft. [Direkt aus dem Download](Tests21/Korbprobe.txt) 24 Einzel- und 60 Mischbestellungen, 297 Ladungen, 678 Wiederaufnahmen und 289 Ablehnungen ohne Zustandsänderung. |
| Vom Beet zum Handel | 45 Gaben zu je 0,1 l, 12.000 Wasserteilungen, 11.200 Tage im isolierten Speichervergleich. 4,6 l Brunnenwasser ergeben 2,3 l aufbereitetes Wasser und 2,3 l Konzentrat. Im Radieschenversuch betrug der Vorteil nach Teilkosten am Vergleichstag 1,24 €, beim festen Vergleichspreis 0,75 €. Keine allgemeine Gewinnprognose. Prüfsperren, Teilfreigabe und Verderb bis zur Lieferung geprüft. |
| Finanzen und Führung | 25.074 Ratenpläne gegen eine unabhängige Centrechnung. Stundung, Verlängerung, geschützte Kasse, Rückbau und Sanierung sowie 120 Tage Rückstand bei deaktiviertem Verfahren. Menüpfad über Möglichkeiten, Hofpost, Suche, Sperrgrund und Sprung ins Beet. |
| Spielstände | [17 Eingabedateien](Tests21/Ladevergleich.tsv) mit 16 verschiedenen Inhaltsprüfsummen. Vorgänger und ausgelieferter Kern ergaben identische Ausgaben einschließlich Kassenstand und Folgezustand. Acht erneute Ladevorgänge je Datei, beschädigte und unvollständige Kopien abgewiesen. [Probe und Nachbau](Tests21/Exportprobe/Ausführen.md). Andere Stände bleiben ungeprüft. |
| Dauerläufe | [Aktueller Gartenhandel](Tests21/Handel/Fachmarkt-59e51a7/Ergebnis.txt) mit 8 Welten × 6 Strategien × 100 Jahren und 4.800 jährlichen Wiederaufnahmen. Alle 48 gemeinsamen Ergebnisreihen stimmen mit beiden Referenzserien aus 0.2.0.18 überein. [Früherer Zwischenstand](Tests21/Handel/Zwischenstand-4773359/Ergebnis.txt) mit 32 Welten und 192 Reihen. Diese Szenarien modellieren den Gartenhandel. Fachmarkteinkauf und Gesamtwelt sind damit nicht für ein Jahrhundert geprüft. |
| Laufzeit | [Fünf Größen](Tests21/Skala.jsonl) mit je fünf Messungen ohne Rendering. Bei 10.000 Beeten und 100.000 Positionen lagen die Mediane der Standortberechnung bei 31,64 ms und der Wachstumsberechnung bei 1,96 ms. CPU-Messungen der Testumgebung. Keine aktuelle Messung von Bildrate, RAM oder VRAM auf den Zielgeräten. |

## Grenzen der Freigabe

Der erste Fachmarkt verwendet den vorhandenen Dorfplatz mit 24 Artikeln, einer bezahlten Bestellung und ganzen Packungen. Auslieferungsfahrzeuge, große Marktgebäude mit frei begehbaren Abteilungen, Händlerverträge und unternehmensweite Insolvenzverfahren bleiben offen. Die Schaltlogik ist an der Hofleuchte und am Regenzulauf nutzbar. Andere Türen, Fenster und Maschinen sind damit noch nicht allgemein bedienbar.

Der Client wurde ohne Bildschirm durchgespielt. Die Prüfungen kontrollieren Eingaben, Arbeitsabläufe, Szenenknoten und Werte. Darstellung, Ton, Windows-Start, Spielgefühl, Dauerbetrieb und Referenzhardware bleiben zur persönlichen Abnahme offen. Historische Grafikprotokolle im Gesamtlauf sind Datenprüfungen.

Zur Wiederholung aus einer sauberen Arbeitskopie mit den vorhandenen Buildvoraussetzungen `python3 -B native/Tools/freigabe.py --out ZIEL --godot PFAD_ZUR_GODOT_NET_DATEI --ohne-neue-bildmessung`. Für den gesonderten fachlichen Reihenvergleich im Projektstamm `python3 -B docs/Weitental2/Tests21/Langzeitvergleich.py docs/Weitental2/Tests21/Handel/Fachmarkt-59e51a7 8`.
