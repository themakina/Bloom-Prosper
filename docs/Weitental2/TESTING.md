# Bloom & Prosper 0.2.0.23 · Vom Saatgutregal ins Beet

15. Dezember 2026 · Spielcode cea98400b · Langzeitlauf cffbe1b6c · [Vorversion](TESTING-0.2.0.22.md)

**Einstieg** · Öffne Saatgut → Bedarf & Einkauf. Bei einer fehlenden Portion kannst du den Packungsvorschlag prüfen und die Route im Fachmarkt aufrufen. Unter Hilfe → Lernwege findest du „Mehrere Regale in einem Gang“. Bezahlt wird erst an der Kasse. Nach dem Entladen führt der Beleg zur Verwendung.

| Bereich | Ergebnis |
|---|---|
| Spielerführung | 46 Anleitungen, 32 Begriffe und 16 freiwillige Lernwege. Auch „Proent“ und „Käuer“ führen nach einem Tippfehler zum richtigen Begriff. Der Wagen berücksichtigt Preisgrenzen, freie Plätze und die Reihenfolge der Liste. „Rest prüfen“ zeigt Gründe und passende nächste Schritte. |
| [Linux-Client](Tests23/Spielablauf-Linux.txt) | 70 OK-Meldungen in Godot ohne Bildausgabe. Warenpriorität, Küche planen, Abbruch, Neuladen und Aussaat vom Beleg. |
| [Simulation](Tests23/Build-und-Spieltests.txt) | 133 OK-Meldungen. 864 Saatvergleiche und alle 158 Artikel in zwei Rundgängen mit 85 Handtransporten unter Testbedingungen. |
| [Teilkäufe](Tests23/OhneKueche.jsonl) | 160 Listen jeweils mit und ohne gesperrte Gläser. Je 98 bezahlte Käufe und 62 Ablehnungen. Ware, Geld und Restmengen geprüft. |
| [Spielstände](Tests23/Ladevergleich.tsv) | 30 Referenzdateien, darunter sieben Marktphasen aus 0.2.0.22. Beide Versionen nach wiederholtem Speichern und Fortsetzen bytegleich. Je 60 beschädigte Varianten erkannt. |
| [Langzeit](Tests23/Freigabe.txt) | Fünf Gartenbetriebe und elf Anbaureihen über je 100 Spieljahre, Obst über 25, Teiche über zehn Jahre. Getrennte Szenarien. |
| [Leistung](Tests23/Marktprobe.jsonl) | Linux ohne Grafik und ohne parallele Builds. Neue Routenplanung für 158 Artikel, davon 72 Stopps in der ersten Runde. Median 5,82 ms und 95. Perzentil 7,73 ms über 31 Aufrufe. |
| [Code](Tests23/Analyse/Diagnosen.tsv) | Regulärer Build ohne Warnungen. Zusätzliches SDK-Regelwerk mit 636 Hinweisen, davor 636. TalCore erreichte 943 von 949 instrumentierten Methoden. |
| [Windows x64](Tests23/Windows-Archiv.txt) | ZIP, Programmformat, Laufzeit und Paketinhalt geprüft. Eine Editormeldung eines früheren Testexports trat bei den Wiederholungen nicht mehr auf. |

**Offen** · Windows-Start, Darstellung, Ton, RTX-Leistung und persönliche Spielabnahme. Die Route wählt jeweils das nächste erreichbare Regal. Weitere Sperrgründe außerhalb des Markts brauchen direkte Verweise.
