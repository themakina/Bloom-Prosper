# Projektstand und Arbeitsbeginn

[Startseite](README.md) · [Roadmap](ROADMAP.md) · [Anforderungsregister](FEATURE_REGISTRY.md) · [Dokumentation nach Thema](docs/README.md)

## Welcher Stand gilt?

- **In Entwicklung auf main.** Arbeitsbasis ist [main](https://github.com/themakina/Bloom-Prosper/commits/main/). Das [Godot-Projekt](native/Tal/project.godot) nutzt [TalCore](native/TalCore) und [Bloom.Core](native/Core). Für die Zuständigkeiten gelten [Architektur](ARCHITECTURE.md), [Projektanweisungen](AGENTS.md) und [Entwicklungsstandard](DEVELOPMENT_STANDARDS.md).
- **Kürbissaat je Frucht und Blühplan im Spielkern.** [Kernprobe prüfen](docs/Weitental2/TESTING.md#kürbissaat-je-frucht-und-blühplan) · [Spielcode 59daa893c99d](https://github.com/themakina/Bloom-Prosper/commit/59daa893c99dec68de189a50058be7f1b358d17e4b7f2c1bc8d494f8d4093cf5) · [Prüfstand 91f58fc89305](https://github.com/themakina/Bloom-Prosper/commit/91f58fc89305eb13abe69b98dd11aff01aa4c9c7228df8a998eb686c2ee8d5c1). Im Spielkern kennzeichnet der Kreuzungsauftrag einzelne Kürbisblüten mit ihrem Pollenspender, „Saatgut gewinnen“ öffnet danach jede gekennzeichnete Frucht zu einem eigenen Saatposten mit Fruchtnummer und Vater (BP-038.20). Ein Blühplan rechnet den Aussaattag eines Elternbestands auf die Blüte der Mutter, verlangt nach dem Aufgang eine Korrektur und hebt die Überschneidung bei einer Verzögerung auf (BP-038.22). Beides hat noch keinen Bedienweg, Weltmenü und Saatgutbank zeigen weiter nur Erbse und Buschbohne. [Offene Punkte](TECHNICAL_DEBT.md#welche-übergaben-sind-noch-offen).
- **Neu in 1.5.0.0.** Freie Beetformen mit Pinsel, Kontur und Radierer, Punktsaat mit Saatbedarf, Wetterstation, Teichpflege, Ausstattung im Hühnerstall, Abfüllen in der Einkochküche, Stromreserve und Regenstation am Solarspeicher, Hofübergabe, Warum-Fragen zum Betrieb, Ortsentwicklung mit Marktviertel, eigene Sorte im Gasthaus, einzeln gestellte Gartenmöbel und Arbeitstöne. [Versionshinweise](https://github.com/themakina/Bloom-Prosper/releases/tag/release-1.5.0.0) · [Spieltipps](docs/Weitental2/SPIELTIPPS.md) · [Spielumfang von A bis Z](SPIELUMFANG.md)
- **Spiel und Werkzeuge.** Das Spiel läuft im [nativen Client](docs/Weitental2/TESTING.md#natives-spiel-und-quellblick). Die [Quellansicht](docs/Entwicklung/Einstieg.md) und das HTML-Register bleiben erhalten. Engine, SDK, Pakete, Werkzeuge und Aktionen stehen laut [Abhängigkeitsregister](docs/Hofgarten/ABHAENGIGKEITEN.md) auf der neuesten stabilen Version (Abgleich am 20. Dezember 2026). Seit 1.5.0.0 passen die Lizenzhinweise im Windows-Paket zu Godot 4.8 und .NET 11.0.1, die Pakete 1.2.0.0 bis 1.4.0.0 enthalten noch die von Godot 4.5.1 und .NET 8 ([Lizenzhinweise im Windows-Paket](docs/Weitental2/MODERNISIERUNG.md#lizenzhinweise-im-windows-paket)).
- **Spielbare Ausgabe 1.5.0.0.** [Windows-Download und Prüfsumme](https://github.com/themakina/Bloom-Prosper/releases/latest) · [Spieltipps](docs/Weitental2/SPIELTIPPS.md). Für den Inhalt des Pakets gilt der veröffentlichte Quell-Tag. Die Arbeiten an der nächsten Ausgabe können darüber hinausgehen.
- **Prüfstand 1.5.0.0.** [Vollständiger Linux-Lauf](docs/Weitental2/Tests31/Freigabe-1.5-Linux.txt) und [Windows-Paket](docs/Weitental2/Freigaben/Windows-1.5.0.0.txt) beruhen auf demselben [Spielcode](https://github.com/themakina/Bloom-Prosper/commit/090a51fe94ba5d72a069ecfd98c3b16b6b1f42c81595a4bd71016f0354f3b545). [Freigabelauf und Grenzen](docs/Weitental2/TESTING.md#freigabelauf-für-1500) · [Prüfübersicht](docs/Weitental2/TESTING.md)

Maßgeblich sind [Prüfbericht](docs/Hofgarten/Pruefbericht.md), [Windows-Export](BUILD_WINDOWS.md) und [offene Abnahmen](TECHNICAL_DEBT.md). Ein erfolgreicher automatischer Lauf lässt die persönliche Spiel-, Grafik- und Tonabnahme offen.

## Wo weiterarbeiten?

**Vorrang haben BP-115.03 und BP-066.07.** Bei gleichzeitigen Aufträgen und Teilübergaben vor und nach dem Laden Menge, Ort, Eigentümer, Gegenkonto und freie Mittel vergleichen. Prüfen, welche gemeinsamen Änderungen beider Preisbelege bei fehlenden Ursprungsdaten erkennbar sind. Gültige Festpreise und Zusagen bestehender Höfe erhalten. Die [Abhängigkeiten](ROADMAP.md#welche-arbeiten-hängen-voneinander-ab) und die [zehn priorisierten Spielproben](docs/Hofgarten/Prioritaeten.psv) bestimmen die Reihenfolge.

| Bereich | Aktuelle Aufgabe | Nachweis oder Arbeitsgrundlage |
|---|---|---|
| Aufträge und Verträge | Mindestgüte, Teilabholung und [Verkauf vor dem nächsten Abholabend](docs/Weitental2/TESTING.md#hoffläche-vertragsvorrat-saatplan-und-gerätehilfe) im Windows-Paket erproben. Mehrere Verträge gegen dieselbe freie Ware prüfen. Fehlmengen je Abend von der Gesamtbilanz trennen. Wetter, Weg, Abladen und verfügbare Schichtzeit je Frist einrechnen. | [Beetpflege, Belege und Mindestgüte](docs/Weitental2/TESTING.md#beetpflege-und-mindestgüte-im-liefervertrag) · [Betriebsplanung](docs/Weitental2/Tests31/Betriebsplanung-Linux.txt) · [Vertragsbelege](docs/Weitental2/Tests31/Vertragsbeleg-Linux.txt) |
| Betrieb und Personal | Ergebnis je m² mit und ohne Grundstückskauf im Zeitraum vergleichen. Nach der Gießzusage Brunnenweg und Erntefrist bei wechselndem Vorrat vergleichen. Bei wechselnden Schichten Übergaben, Zeitpunkt von Ehrungen und Centanteile je Produkt vergleichen. Löhne einmal buchen und über die erledigte Arbeit zuordnen. | [Betriebsrechnung](docs/Weitental2/SPIELTIPPS.md#was-verdient-der-hof) · [Balance](GAME_BALANCE.md) |
| Garten und Hilfe | Herstellung und Ausbringung von Kompost getrennt belegen. Pflege auch nach Abbruch, Laden oder Beetwechsel an der gewählten Pflanze prüfen. | [Kompostwege](docs/Weitental2/Tests31/Kompostwege-Linux.txt) · [Bedienproben](docs/Hofgarten/Bedienproben.psv) |
| Fachmarkt und Dorf | Nachschub, Regalbestand und Kapazität beim Hofwechsel abgleichen. Restabholung bei belegtem Saatziel und Rückgabe mit echter Eingabe prüfen. Bei älteren Verkaufszusagen die Preisgrundlagen vor dem ersten Laden prüfen. Wunsch, Gebot und Erlös nach einem abgebrochenen Auftrag im Gespräch vergleichen. | [Regalgruppen](docs/Weitental2/Tests31/Regalgruppen-Linux.txt) · [Sortiment](docs/Entwicklung/Sortiment.md) |
| Bauen und Hofleben | „Zuletzt“ für Wände, Sitze, Gestelle, [Schirmstoff und Mast](docs/Weitental2/TESTING.md#sonnenschirm-gießkanne-preisgespräch-und-widerruf) unter Windows mit großer Schrift ausprobieren. Gartentisch, Strauß und freien Rückweg nach Laden und Tageswechsel prüfen. [Den gewünschten Stuhl direkt anklicken](docs/Weitental2/TESTING.md#möbel-auswählen-und-bauvorschau-ziehen) und eine einzelne Pause oder eine dauerhafte Vorgabe prüfen. Weiter mit [einzeln konfigurierbaren Objekten](ROADMAP.md#wie-lässt-sich-jedes-objekt-einzeln-konfigurieren), beweglichen Möbeln, Verpackung und Auftragsvorlagen. | [Farben, Sitzplatzwahl und sichere Zusagen](docs/Weitental2/TESTING.md#farben-sitzplatzwahl-und-sichere-zusagen) · [Hilfeziele für Haus und Stühle](docs/Weitental2/Tests31/Hilfewege-Linux.txt) · [Haus und Hofleben](docs/Entwicklung/Hofleben.md) · [Berufsprofile](docs/Entwicklung/Hofleben.md#welche-entscheidung-jeder-beruf-ergänzt) |
| Bloom Intelligence | Die Einrichtung im entpackten Windows-Paket mit Erstabruf, Abbruch und erneutem Offline-Start prüfen. Erst den Gerätebenchmark mit F1 nach einem Zeitlimit, dann den freigegebenen Pflanzenrat, Sitzplatzwahl mit erneuter Prüfung derselben Lage und Morgenrunde unter Windows getrennt messen. Nach Widerruf die Warteschlange, eine neue Gartenfrage und die [von Hand bestätigte Lieferung](docs/Weitental2/TESTING.md#marktberatung-widerrufen-und-lieferzusage-prüfen) im Windows-Paket prüfen. Ohne Modell und bei eigener Wahl muss der Hof bedienbar bleiben. | [Spielwelt](docs/Entwicklung/Spielwelt.md) · [KI-Prüfungen](docs/Entwicklung/KI-Pruefungen.md) |
| Grafik und Leistung | Schaugarten und eigenen Hof bei gleichem Wetter vergleichen. Blattlicht, Lesbarkeit unter Glas, Arbeitshaltung und Fernübergänge in Compatibility und Forward+ prüfen. | [Zielbild](docs/vision/Bloom-Prosper-Premium-UI-Target.png) · [Gestaltung](docs/Entwicklung/Gestaltung.md) · [Messung](docs/Weitental2/GRAFIK.md) |
| Bestehende Höfe | Beim Erweitern von Züchtung, Chronik und Hofausbau die Bedeutung gespeicherter Merkmale, Ränge, Siegel und Reservierungen erhalten. | [Speicherformat](docs/Entwicklung/Spielstaende.md) · [Migration](MIGRATION_MATRIX.md) |

Für jedes Thema die [Anforderungen](docs/Hofgarten/Anforderungen.psv), [offenen Schritte je Teilfunktion](docs/Hofgarten/Funktionen.psv) und [Nachweise](docs/Hofgarten/Nachweise.psv) gemeinsam lesen. Die [Prüfaufträge](docs/Hofgarten/Qualitaet.psv) trennen Technik und Grafik. Die [45 Systemabschnitte](docs/Hofgarten/Systemauftrag-45.txt) gelten vollständig. Die [Roadmap](ROADMAP.md) verknüpft Prioritäten, Spielproben und längerfristige Ziele.

## Arbeitsbeginn

Für eine [neue Arbeitskopie](BESTANDSSCHUTZ.md#neue-arbeitskopie) die vollständige Historie klonen. Bei vorhandener Kopie zuerst im Projektverzeichnis ausführen. Die Befehle ändern keine Arbeitsdateien.

```sh
git remote get-url origin
git fetch origin --tags
git status --short --branch
git log --oneline --left-right HEAD...origin/main
python3 -B native/Tools/projektstand.py
```

Vergleiche das Ziel mit [themakina/Bloom-Prosper](https://github.com/themakina/Bloom-Prosper). Sichere lokale Änderungen und unveröffentlichte Commits vor einem Zweigwechsel. Bei sauberem, ausschließlich zurückliegendem `main` mit `git merge --ff-only origin/main` aktualisieren. Bei abweichenden Linien die Änderungen gezielt zusammenführen.

## Arbeit am Spiel

1. Im [Register](FEATURE_REGISTRY.md) die BP-Nummer bestimmen. Für Landschaft und Modelle etwa `python3 -B native/Tools/arbeitsplan.py 101 --json` aufrufen. [Architektur](ARCHITECTURE.md) und betroffene Tests prüfen.
2. Änderungen mit `python3 -B native/Tools/arbeitsplan.py --diff origin/main` vor der Integration zuordnen. Bereits auf main veröffentlichte Änderungen mit dem passenden Quell-Tag vergleichen.
3. Für jede Änderung am Spielcode einen eigenen [Prüflauf](TESTING.md#prüflauf-nach-einer-änderung-am-spiel) mit neuem Protokoll ausführen, Register aus den Quellen aktualisieren und die [Sicherung](BESTANDSSCHUTZ.md) verifizieren. Für spielbare Freigaben zusätzlich den [Windows-Export](BUILD_WINDOWS.md) prüfen.
4. Die [öffentlichen Seiten](AGENTS.md#öffentliche-github-seiten-pflegen) im selben Schritt pflegen. Nach dem Push erneut abrufen, `python3 -B native/Tools/projektstand.py --streng` ausführen und [Dokumentation und Download prüfen](TESTING.md#öffentliche-seiten-prüfen).

[Startseite](README.md) · [Dateiverzeichnis](docs/Entwicklung/Dateien.tsv) · [Schnelleinstieg](docs/Entwicklung/Einstieg.md)
