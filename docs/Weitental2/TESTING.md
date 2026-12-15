# Bloom & Prosper 0.2.0.24 · Material und Küche

15. Dezember 2026 · Spielcode 141e111 · Langzeitlauf 1057c0c · [Vorversion](TESTING-0.2.0.23.md)

**Einstieg** · Stecke unter Bauen einen Schuppen im Eigenbau ab. Öffne „Material prüfen“ und wähle den nächsten Schritt oder das gesamte Gebäude. Mit 32 € Guthaben und 12 € Rücklage kannst du bis zu 20 € für Material einplanen. Der Entwurf startet weder Kauf noch Transport. Eine spätere Lieferung kann zusätzlich kosten.

Wähle in der Einkochküche „Prüfen“. Vergleiche die Güten, das verfügbare Wasser, die Herdbelegung und die Kosten. Bei einer fehlenden Zutat führt die Prüfung zur Charge, zum Anbau oder zum Dorfsee. Am Komposter erreichst du bei Bedarf Hofkasse, Arbeitsplan, Chargen oder Wasserbuch.

## Geprüfte Abläufe

| Bereich | Ergebnis |
|---|---|
| [Materialplanung](Tests24/Materialprobe.txt) | 14 Bauformen einschließlich aller neun Schuppengrößen. 1.456 Budgetvergleiche und 123 Montagen mit Lieferung und erneutem Laden. Separater Test mit 3.201 Rücklagen von 0 bis 32 € in Cent-Schritten. |
| [Küche](Tests24/Build-und-Spieltests.txt) | Zwölf Rezepte in drei Güten. Fehlende Gebinde, ein Cent oder 0,01 l zu wenig, gebundene und ausgelagerte Posten, Doppelstart und Abbruch. |
| [Spielbedienung](Tests24/Spielablauf-Linux.txt) | 73 OK-Meldungen in Godot 4.5.1 .NET unter Linux ohne Bildausgabe. Unter anderem Mengenänderung über Budget, abgebrochener Kauf, Schuppen für 66 €, Apfelmus bis Abholung und Komposter bei Geldmangel. |
| [Register](Tests24/Register.txt) | 124 Themen, 2.226 Original-IDs, 45 Abschnitte des Systemauftrags, 30 UI-Abschnitte und 71 Prüfabschnitte für Technik und Grafik. 46 Anleitungen, 35 Begriffe und 16 Lernwege im Spiel. Die neuen Teilfunktionen ändern die Einstufung der übergeordneten Anforderungen nicht. |
| [Spielstände](Tests24/Ladevergleich.tsv) | 30 Referenzdateien mit 0.2.0.23 und 0.2.0.24 geladen, wiederholt gespeichert und fortgesetzt. Die Ergebnisdateien waren bytegleich. Je Version wurden 60 beschädigte Varianten erkannt. |
| [Langzeit](Tests24/Freigabe.txt) | Fünf Gartenbetriebe und elf Anbaureihen über je 100 Jahre, acht Obstversuche über je 25 Jahre und zwölf Teichbetriebe über je zehn Jahre. Getrennte Szenarien mit dem unveränderten Simulationskern des finalen Exports. |
| [Code](Tests24/Bestand.txt) | 21 geänderte und 18 neue Symbole. 135 OK-Meldungen der Simulation und elf Testgruppen des früheren Kerns. Regulärer Build ohne Warnungen. Zusätzliches SDK-Regelwerk mit 636 Hinweisen wie bei der Vorversion. [Aufrufmessung](Tests24/Messung/Abdeckung.json) für TalCore mit 947 von 953 instrumentierten Methoden. |
| [Windows x64](Tests24/Windows-Archiv.txt) | 199 Archiveinträge und deren Inhalt gegen den Export verglichen. PE32+, PCK, .NET-Laufzeit, Lizenzen und Spielbibliotheken geprüft. [PowerShell-Test](Tests24/PowerShell.txt) mit Linux-Client, Wiederaufnahme und Fehlerfällen bestanden. |

## Grenzen

Gezielte Sichtprüfung bei 1280 × 720 unter Linux mit Mesa llvmpipe für Bauplatz, Materialprüfung, Herd und Rezept. In der separaten Diagnosekopie wurde der Testablauf zur Ansichtsauswahl ergänzt. Der Währungskontrast wurde korrigiert und erneut geprüft. Auch die Singularform der Wartezeit und die Mengenprüfung im Clienttest wurden nach dem Start des Langzeitlaufs angepasst. Der endgültige Client wurde anschließend erneut gebaut und getestet.

Windows-Start, Darstellung auf dem Zielgerät, Ton, RTX-Leistung und persönliche Abnahme bleiben offen. Die Rücklage gilt nur für die gewählte Direktbestellung. Sie sperrt kein Geld bei späteren Ausgaben. Das Material ist erst nach der Entladung am Bauplatz verfügbar. Gemeinsame Reservierungen über mehrere Baustellen und die Rückkehr aus allen Detailansichten bleiben offen.
