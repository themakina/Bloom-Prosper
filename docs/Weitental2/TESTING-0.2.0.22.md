# Bloom & Prosper 0.2.0.22 · Spielerführung und Fachmarkt

15. Dezember 2026 · Spielcode 821812a25 · [Vorversion](TESTING-0.2.0.21.md) · [Register](../../Anforderungsregister.html)

**Einstieg** · Öffne Hilfe → Lernwege → Erster Einkauf und dann Markt besuchen. F1 erklärt den aktuellen Schritt. Esc führt zurück. Der Fachmarkt hat 158 Angebote. Darin enthalten sind 96 dekorative Kübelpflanzen, vier produktive Apfeljungbäume und Einzel- und Großpackungen für 18 Saatarten. Waren erst nach Entladung verwenden. Eigenbau erlaubt die Anlieferung zum Bauplatz.

| Bereich | Tatsächlich geprüft |
|---|---|
| [Spiel im Linux-Client](Tests22/Spielablauf-Linux.txt) | 67 OK-Meldungen. Hilfe öffnen und zurückkehren, Weg zum fehlenden Beet, am Regal den Hilfemodus ändern, einkaufen und anliefern. Drei Bauphasen mit Fertigstellung eines Schuppens. |
| [Kern](Tests22/Build-und-Spieltests.txt) | 127 OK-Meldungen. Alle 43 Hilfethemen und Querverweise, Lernzielschlüssel der acht Kurse, sechs echte Einkaufsschritte, 4 × 158 Regalwege, 96 Kübel aufstellen und zurückholen. Negativfälle für Doppelzahlung, Überladung und Spielstanddaten. |
| [Speichern](Tests22/Ladevergleich.tsv) | 23 Referenzdateien, sechs davon mit Marktphasen aus der ausgelieferten 0.2.0.21. Beide Windows-Kernbibliotheken unter Linux geladen. Je 80 Schritte mit und ohne acht Neustarts sowie je zwei beschädigte Kopien. Alle Ausgangszustände nach Einlesen gleich. Beim Fortsetzen unterscheiden sich [zwei Journaltexte](Tests22/Journalvergleich.txt). |
| [Langzeit](Tests22/Garten.jsonl) | Fünf Kleingärten und [elf Anbaureihen](Tests22/Anbau.jsonl) über je 100 Jahre, [acht Obstversuche](Tests22/Obstwiese.jsonl) über je 25 Jahre, [zwölf Teichläufe](Tests22/Teiche.jsonl) über je zehn Jahre. Einzelne Szenarien, kein Nachweis für die gesamte Welt. |
| [Leistung](Tests22/Skala.jsonl) | Linux, fünf Messungen ohne Rendering bei 100.000 Positionen und 10.000 Beeten. Median der Standortprüfung 49,01 ms, Wachstum 3,59 ms. Parallelbetrieb mit weiteren Prüfungen, kein Gerätevergleich. |
| [Analyse](Tests22/Analyse/Diagnosen.tsv) | Regulärer Build ohne Fehler und Warnungen. Das zusätzliche empfohlene SDK-Regelwerk meldet 636 Stellen, zuvor 614. [Aufrufe](Tests22/Messung/Abdeckung.json) bei 146 von 146 messbaren Core- und 911 von 917 TalCore-Methoden. 293 ohne Messpunkt. Keine Aussage über Zweigabdeckung. |
| [Windows x64](Tests22/Windows-Archiv.txt) | Godot 4.5.1 .NET, SDK 8.0.428, PowerShell 7.5.4 unter Linux. ZIP-Inhalt mit dem Export verglichen. Windows-Start, Darstellung, Ton, FPS und persönliche Spielabnahme offen. |

**Prüfgrenze** · Der erste Sammellauf stoppte, weil die Katalogsuche mit einem Stand von 515 Karten verglichen wurde. Alle acht Obstverläufe stimmten überein. Nach Trennung der Vergleiche bestätigte die unabhängige Zählung 213.330 Treffer bei 10.000 Abfragen über 522 Karten. Die betroffenen Prüfungen, die langen Simulationen, die Registerprüfung und der Export liefen anschließend einzeln. Der komplette Sammellauf wurde nicht erneut am Stück ausgeführt. Keine verlorenen bisherigen Testkennungen. Die Anzahl der Logmeldungen ist kein Maß für die fachliche Vollständigkeit.

**Offen** · Einige gesperrte Aktionen erklären erst die Voraussetzungen ihres Bereichs. Weitere Fachwerte, verschachtelte Begriffshilfen und geführte Abläufe etwa für Finanzierung fehlen. Erklärungen lassen sich anheften, einzelne Tooltips noch nicht. Lernwege erkennen auch vorhandene Ergebnisse. Keine vollständige Prüfung aller Einstiegspfade. Händlernachschub bleibt vereinfacht. Kassenwarteschlangen, eigenständige Kundenkäufe, Mietfahrzeuge, Großgeräte und die volle Sortimentsbreite aller Fachabteilungen stehen aus. Die Gestaltungspflanzen haben keine zusätzliche Ertragssimulation.
