# Bloom & Prosper 0.2.0.25 · Kühlung und Auslieferung

15. Dezember 2026 · Windows x64 · Spielcode a652568 · [Vorversion 0.2.0.24](TESTING-0.2.0.24.md)

## Im Spiel ausprobieren

1. Öffne **Handel → Lieferungen → Kühltechnik** und wähle einen Schuppen mit Kühlzelle. Klicke auf **Stufen vergleichen**. Setze das Limit zuerst einen Cent unter die Netzstromkosten und dann genau auf den benötigten Betrag. Prüfe, wie viele fällige Stücke einen Tag gewinnen und ob das Geld für weitere Schuppen reicht. Über die Hofkasse kommst du zurück zum Entwurf. Nur **Einstellungen übernehmen** speichert ihn. Die normalen Regler in der Kühltechnik wirken direkt.
2. Plane eine Fahrt zu einer vollen Zelle. Wähle **Alternativen prüfen** und sieh dir eine der angebotenen Touren an. Über **Vorigen Entwurf laden** stellst du die erste Auswahl wieder her. Erst der Start bindet die Ware.
3. Öffne ein Rezept mit einer fehlenden Zutat. Wechsle zur Hofkasse, ins Wasserbuch oder zu einer vorhandenen Charge und kehre über die Schaltfläche oben zum Rezept zurück. Küche und Güte bleiben gewählt. Auch Baustelle und Kompost bieten passende Rückwege.

## Ergebnisse

| Prüfung | Beobachtung |
|---|---|
| [Kühlung](Tests25/Kuehlprobe.txt) | 144.072 Vergleiche der Betriebsstufen mit Tageslimits von 0 bis 2.000 Cent. Zwei Schuppen, vier Solardachkombinationen und drei Mengen. Bei 768 simulierten Nächten mit erneutem Laden stimmten Kosten, Ausfälle und erhaltene Ware mit der Vorschau überein. |
| [Ausweichfahrten](Tests25/Kuehlprobe.txt) | 432 Entwürfe mit 16 Haushaltsauswahlen, drei Mengen und drei Startlagern. 336 angebotene Fahrten nach dem Laden beendet, davon 195 Umlagerungen. Buchungen und Mengen stimmten. |
| [Bedienung](Tests25/Spielablauf-Linux.txt) | 77 OK-Meldungen in Godot 4.5.1 .NET unter Linux ohne Bildausgabe. [Weitere Spielwege](Tests25/Spielwege.txt) prüfen leere Lager, Hofwechsel, Prüfsperre, Rücknahme einer Haushaltsauswahl und fehlendes Kompostwasser. |
| [Gegenproben](Tests25/Gegenprobe.txt) | Vier Fehler in getrennten Testläufen erkannt. Abweisung genau am Limit, fehlender Geldabzug vor dem nächsten Schuppen, verlorene Chargenwahl und ein Cent Abbuchung bei der Vorschau. Die unveränderte Referenz bestand den Test vor und nach den Fehlern. |
| [Speicherstände](Tests25/Ladevergleich.tsv) | 30 Referenzdateien aus 0.2.0.24 geladen, gespeichert und 80 Schritte fortgesetzt. Die Zustände waren mit der Vorversion bytegleich. 60 manipulierte oder abgeschnittene Dateien wurden abgewiesen. |
| [Langzeit](Tests25/Freigabe.txt) | Fünf Gartenbetriebe und elf Anbaureihen über je 100 Jahre, acht Obstversuche über je 25 Jahre und zwölf Teichbetriebe über je zehn Jahre. Frühere Bildzeiten dienten lediglich zur Prüfung der Messwerkzeuge. |
| [Register](Tests25/Register.txt) | 124 Themen mit 2.226 Original-IDs, 45 Abschnitte des Systemauftrags, 30 Bedienabschnitte sowie 71 Prüfbereiche für Technik und Grafik. Zwölf betroffene BP-Themen ergänzt. Der Gesamtstatus der Themen bleibt unverändert. |
| [Quellvergleich](Tests25/Bestand.txt) | 20 geänderte und 25 neue Symbole zugeordnet. 137 OK-Meldungen der Simulation und elf Testgruppen des früheren Kerns. Regulärer Build ohne Warnungen. [Aufrufmessung](Tests25/Messung/Abdeckung.json) für TalCore mit 953 von 959 instrumentierten Methoden, für Core mit 146 von 146. |
| [Windows-Paket](Tests25/Windows-Archiv.txt) | 199 Einträge, Windows-Programm, PCK, Laufzeit, Spielbibliotheken, Lizenzen und Übereinstimmung mit dem Exportordner geprüft. [PowerShell-Test](Tests25/PowerShell.txt) unter Linux mit Wiederaufnahme, ungültigen Werten und Zeitüberschreitung. |

## Grenzen und Beobachtungen

Die Vorschau verwendet den jetzigen Bestand und rechnet bis zur kommenden Nacht. Sie reserviert kein Geld. Die Suche zeigt bis zu drei mögliche Alternativen, ohne sämtliche Kombinationen zu optimieren. Rückwege gelten für direkte Aufrufe in der laufenden Sitzung.

Die gezielte Sichtprüfung unter Linux mit Mesa llvmpipe bei 1280 × 720 umfasste Kühltechnik, Stufenvergleich, Ausweichfahrten, volle Zelle und Rückkehrschaltfläche in der Hofkasse. Nach dem Entfernen doppelter Wege wurde die Bestandsanzeige erneut geprüft. Bei einem separaten Editorimport meldete Godot eine fehlende Editor-Einstellung. Der abschließende Export lief ohne diese Meldung durch. Das zusätzliche SDK-Regelwerk meldet 637 Hinweise, einen mehr als in 0.2.0.24. Der zusätzliche Hinweis betrifft den Rückgabetyp der internen Kühlprognose.

Der Windows-Start, Darstellung und Ton am Zielgerät, aktuelle Bildzeiten, RTX-Leistung und die persönliche Spielabnahme bleiben offen.

SHA-256 von BloomSpiel0225.zip

`6e556ecc15314a1db2a9f7eaee3f153c3b0fe79d9cbda114db6e7343dd69c275`
