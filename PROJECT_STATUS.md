# Projektstand und Arbeitsbeginn

[Startseite](README.md) · [Roadmap](ROADMAP.md) · [Anforderungsregister](FEATURE_REGISTRY.md) · [Dokumentation nach Thema](docs/README.md)

## Welcher Stand gilt?

- **In Entwicklung auf main.** Arbeitsbasis ist [main](https://github.com/themakina/Bloom-Prosper/commits/main/). Das [Godot-Projekt](native/Tal/project.godot) nutzt [TalCore](native/TalCore) und [Bloom.Core](native/Core). Für die Zuständigkeiten gelten [Architektur](ARCHITECTURE.md), [Projektanweisungen](AGENTS.md) und [Entwicklungsstandard](DEVELOPMENT_STANDARDS.md).
- **Ortsentwicklung.** [Weltstart und Marktviertel](docs/Weitental2/TESTING.md#weltstart-und-marktviertel) · [Spielcode cf8df7eae449](https://github.com/themakina/Bloom-Prosper/commit/cf8df7eae449cc85c0a062efbf87b1d78a7ee19e4040686cb97f6ec4d26fe91d). Die Startzahl für neue Höfe lässt sich auch als Text eingeben. Der Einkaufswagen auf der Minikarte führt die Kamera zum Fachmarkt. Im angrenzenden Viertel können je nach Nachfrage bis zu 16 Häuser stehen. Die vier kaufenden Dorfhaushalte bleiben eigenständig.
- **Mischkultur und Pflege.** [Zwei Kulturen und Pflegepunkte](docs/Weitental2/TESTING.md#zwei-kulturen-und-pflegepunkte) · [Spielcode 42ce2e071d6b](https://github.com/themakina/Bloom-Prosper/commit/42ce2e071d6b26e7acc8fd08f0230d924cf98a10c07c57fadf294590f0fef630). Zwei manuell gesetzte Arten können eine gemeinsame Außenform nutzen, wenn sich die Punkte in zwei zulässige Bereiche trennen lassen. Gießen, Düngen, Jäten und Ernten bieten eine Punktauswahl für die Morgenrunde.
- **Saat und Wiese.** [Saat nach Maß und blühende Wiesen](docs/Weitental2/TESTING.md#saat-nach-maß-und-blühende-wiesen) · [Spielcode e06a8016c212](https://github.com/themakina/Bloom-Prosper/commit/e06a8016c212f2b118dcc03108a90df80958533fd29b91785fbf88978ab84caf). Im Entwicklungsstand gibt es automatische Verteilung, korrigierbare Saatpunkte und eigene Dichtevorgaben pro Kultur. Der Mähpinsel entfernt Wiesenblüten. Löwenzahn lässt sich pflücken. Die höchsten Textur- und Detailstufen nutzen fünf 4K-Karten für den Beetboden.
- **Beete und Bauen.** [Freies Zeichnen und Rasterwahl](docs/Weitental2/TESTING.md#freies-zeichnen-und-rasterwahl) · [Spielcode cd5aa206af8f](https://github.com/themakina/Bloom-Prosper/commit/cd5aa206af8fbbe5c5015e143315117d73ee562a84e22369bd3f2dd3d351dfaa). Im Entwicklungsstand beginnt ein Beet mit dem freien Pinsel. Raster und Beetgruppen sind gesondert wählbar.
- **In Entwicklung nach 1.4.0.0.** [Feine Beete und freie Geländespuren](docs/Weitental2/TESTING.md#feine-beete-und-freie-geländespuren) · [Spielcode c46ed9cde697](https://github.com/themakina/Bloom-Prosper/commit/c46ed9cde697bddee62b7c3254ed37245201ce633206e3340fa47dfa2bba259e) · [Linux-Lauf](docs/Weitental2/Tests31/Feinpinsel-Linux.txt). Der Beetpinsel zeichnet in Schritten von 10 cm. Beim Formen des Geländes folgt die Vorschau der gezogenen Kurve. Überquert der Pinsel ein Fenster, bleiben beim Beet und beim Mähen die sichtbaren Abschnitte getrennt. Der Windows-Test dieser Änderungen steht aus.
- **Spiel und Werkzeuge.** Das Spiel läuft im [nativen Client](docs/Weitental2/TESTING.md#natives-spiel-und-quellblick). Die [Quellansicht](docs/Entwicklung/Einstieg.md) und das HTML-Register bleiben erhalten.
- **Spielbare Ausgabe 1.4.0.0.** [Windows-Download und Prüfsumme](https://github.com/themakina/Bloom-Prosper/releases/latest) · [Spieltipps](docs/Weitental2/SPIELTIPPS.md). Für den Inhalt des Pakets gilt der veröffentlichte Quell-Tag. Die Arbeiten an der nächsten Ausgabe können darüber hinausgehen.
- **Prüfstand 1.4.0.0.** [Vollständiger Linux-Lauf](docs/Weitental2/Tests31/Freigabe-1.4b-Linux.txt) und [Windows-Paket](docs/Weitental2/Freigaben/Windows-1.4.0.0.txt) beruhen auf demselben [Spielcode](https://github.com/themakina/Bloom-Prosper/commit/953b1e8a8235c9f64e15eb7a9bc3297941f58478fc6d17c10db69184dad28c9c). [Hofschutz, Abrechnung und verbleibende Prüfgrenzen](docs/Weitental2/TESTING.md#hofschutz-und-abrechnung) · [Prüfübersicht](docs/Weitental2/TESTING.md)

Maßgeblich sind [Prüfbericht](docs/Hofgarten/Pruefbericht.md), [Windows-Export](BUILD_WINDOWS.md) und [offene Abnahmen](TECHNICAL_DEBT.md). Ein erfolgreicher automatischer Lauf lässt die persönliche Spiel-, Grafik- und Tonabnahme offen.

## Wo weiterarbeiten?

**Vorrang haben BP-115.03 und BP-066.07.** Bei gleichzeitigen Aufträgen und Teilübergaben vor und nach dem Laden Menge, Ort, Eigentümer, Gegenkonto und freie Mittel vergleichen. Prüfen, welche gemeinsamen Änderungen beider Preisbelege bei fehlenden Ursprungsdaten erkennbar sind. Gültige Festpreise und Zusagen bestehender Höfe erhalten. Die [Abhängigkeiten](ROADMAP.md#welche-arbeiten-hängen-voneinander-ab) und die [zehn priorisierten Spielproben](docs/Hofgarten/Prioritaeten.psv) bestimmen die Reihenfolge.

| Bereich | Aktuelle Aufgabe | Nachweis oder Arbeitsgrundlage |
|---|---|---|
| Aufträge und Verträge | Mindestgüte, Teilabholung und [Verkauf vor dem nächsten Abholabend](docs/Weitental2/TESTING.md#hoffläche-vertragsvorrat-saatplan-und-gerätehilfe) im Windows-Paket erproben. Mehrere Verträge gegen dieselbe freie Ware prüfen. Fehlmengen je Abend von der Gesamtbilanz trennen. Wetter, Weg, Abladen und verfügbare Schichtzeit je Frist einrechnen. | [Beetpflege, Belege und Mindestgüte](docs/Weitental2/TESTING.md#beetpflege-und-mindestgüte-im-liefervertrag) · [Betriebsplanung](docs/Weitental2/Tests31/Betriebsplanung-Linux.txt) · [Vertragsbelege](docs/Weitental2/Tests31/Vertragsbeleg-Linux.txt) |
| Betrieb und Personal | Ergebnis je m² mit und ohne Grundstückskauf im Zeitraum vergleichen. Nach der Gießzusage Brunnenweg und Erntefrist bei wechselndem Vorrat vergleichen. Bei wechselnden Schichten Übergaben, Zeitpunkt von Ehrungen und Centanteile je Produkt vergleichen. Löhne einmal buchen und über die erledigte Arbeit zuordnen. | [Betriebsrechnung](docs/Weitental2/SPIELTIPPS.md#was-verdient-der-hof) · [Balance](GAME_BALANCE.md) |
| Garten und Hilfe | Herstellung und Ausbringung von Kompost getrennt belegen. Pflege auch nach Abbruch, Laden oder Beetwechsel an der gewählten Pflanze prüfen. | [Kompostwege](docs/Weitental2/Tests31/Kompostwege-Linux.txt) · [Bedienproben](docs/Hofgarten/Bedienproben.psv) |
| Fachmarkt und Dorf | Nachschub, Regalbestand und Kapazität beim Hofwechsel abgleichen. Restabholung bei belegtem Saatziel und Rückgabe mit echter Eingabe prüfen. Bei älteren Verkaufszusagen die Preisgrundlagen vor dem ersten Laden prüfen. Wunsch, Gebot und Erlös nach einem abgebrochenen Auftrag im Gespräch vergleichen. | [Regalgruppen](docs/Weitental2/Tests31/Regalgruppen-Linux.txt) · [Sortiment](docs/Entwicklung/Sortiment.md) |
| Bauen und Hofleben | „Zuletzt“ für Wände, Sitze, Gestelle, [Schirmstoff und Mast](docs/Weitental2/TESTING.md#sonnenschirm-gießkanne-preisgespräch-und-widerruf) unter Windows mit großer Schrift ausprobieren. Gartentisch, Strauß und freien Rückweg nach Laden und Tageswechsel prüfen. [Stuhl 1 oder 2](docs/Weitental2/TESTING.md#fensterreiter-und-wahl-des-pausenplatzes) je Terrasse wählen. Weiter mit [einzeln konfigurierbaren Objekten](ROADMAP.md#wie-lässt-sich-jedes-objekt-einzeln-konfigurieren), beweglichen Möbeln, Verpackung und Auftragsvorlagen. | [Farben, Sitzplatzwahl und sichere Zusagen](docs/Weitental2/TESTING.md#farben-sitzplatzwahl-und-sichere-zusagen) · [Hilfeziele für Haus und Stühle](docs/Weitental2/Tests31/Hilfewege-Linux.txt) · [Haus und Hofleben](docs/Entwicklung/Hofleben.md) · [Berufsprofile](docs/Entwicklung/Hofleben.md#welche-entscheidung-jeder-beruf-ergänzt) |
| Bloom Intelligence | Erst den Gerätebenchmark mit F1 nach einem Zeitlimit, dann Pflanzenrat, Sitzplatzwahl mit erneuter Prüfung derselben Lage und Morgenrunde unter Windows getrennt messen. Nach Widerruf die Warteschlange, eine neue Gartenfrage und die [von Hand bestätigte Lieferung](docs/Weitental2/TESTING.md#marktberatung-widerrufen-und-lieferzusage-prüfen) im Windows-Paket prüfen. Ohne Modell und bei eigener Wahl muss der Hof bedienbar bleiben. | [Spielwelt](docs/Entwicklung/Spielwelt.md) · [KI-Prüfungen](docs/Entwicklung/KI-Pruefungen.md) |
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
