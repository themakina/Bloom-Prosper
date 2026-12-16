# Projektstand und Arbeitsbeginn

**Arbeitsbasis für die Weiterentwicklung ist [`themakina/Bloom-Prosper` auf `main`](https://github.com/themakina/Bloom-Prosper).** Lies zuerst die [Projektanweisungen](AGENTS.md) und den [Entwicklungsstandard](DEVELOPMENT_STANDARDS.md). Für den Einstieg genügt das Repository.

## Welcher Stand gilt?

- **Quellcode.** Verwende den [aktuellen Stand von main](https://github.com/themakina/Bloom-Prosper/commits/main/). Das [Godot-Projekt](native/Tal/project.godot) nutzt [TalCore](native/TalCore) und [Bloom.Core](native/Core). Die [Architekturübersicht](ARCHITECTURE.md) führt zu den zuständigen Dateien.
- **Spielbare Version.** [Windows-Download und Prüfsumme](https://github.com/themakina/Bloom-Prosper/releases/latest) · [Änderungen je Version](CHANGELOG.md). Der Quell-Tag bezeichnet die freigegebenen Dateien. `main` kann bereits weitere Änderungen enthalten.
- **Prüfstand 0.2.0.31.** Der [Verbundtest unter Windows](docs/Weitental2/Tests31/Verbund-Windows.txt) belegt Kern, Paketstart, Neustart, Grafikprofile und Übernahme aus 0.2.0.29. Danach wurden [Namensschilder am Fachmarkt](docs/Weitental2/Tests31/Marken-Windows.txt) im Windows-Client geprüft. Danach lief unter Linux die [Probe zu Musik und Geräuschkulisse](docs/Weitental2/Tests31/Klangmessung-Linux.txt) mit dem vollständigen Kern- und Clientlauf auf dem zusammengeführten Stand. Danach folgte die [Linux-Probe der Lieferkette im Fachmarkt](docs/Weitental2/Tests31/Lieferkette-Linux.txt), ebenfalls mit vollständigem Kern- und Clientlauf. Es folgte die [Linux-Probe von Einstieg und Hofaufbau](docs/Weitental2/Tests31/Hofaufbau-Linux.txt) mit vollständigem Kern- und Clientlauf und allen Hilfezielen. Zuletzt lief auf dem aktuellen Spielcode die [Linux-Probe der Züchtung](docs/Weitental2/Tests31/Zucht-Linux.txt), ebenfalls mit vollständigem Kern- und Clientlauf und allen Hilfezielen. Unter Windows ist dieser Spielcode nicht geprüft. [Spielcode und frühere Windows- und Linux-Prüfungen](docs/Hofgarten/Pruefstand.json) sind getrennt zugeordnet. Der [öffentliche Download mit SHA-256](https://github.com/themakina/Bloom-Prosper/releases/tag/release-0.2.0.30) bleibt 0.2.0.30.

## Wo weiterarbeiten?

**Zusammenspiel am Hof** · Bei Änderungen an Geboten, Ertrag oder Kasse zuerst die [gemeinsamen Prüfungen](docs/Weitental2/TESTING.md#was-ist-im-windows-paket-geprüft) heranziehen. Die Personalverwaltung ist nur im Kern aktiv. Den laufenden Zweig für die Bedienung abgleichen, bevor neue Schaltflächen entstehen. Beim Tageswechsel die Übergabe einer beladenen Schicht prüfen. Für die neuen KI-Wege sind Modellantworten vorgegeben. Ein echter lokaler Dienst und die persönliche Spielabnahme stehen aus.

**Sommermorgen nach Regen** · Über **F2 → Schaugarten testen** an Tag 74 an der Tomate unter Glas **Prüfen** wählen. Die Wiese hat 75 % Feuchte, die Tomate unter Glas 25 %. **Pflanze ansehen** bringt das Beet in Nahsicht. Die volle Gabe von 3,5 l hebt die Feuchte auf 60 % und lässt 0,5 l in der Kanne. Pflanzenrat, Sitzplatzwahl und Morgenrunde sind ohne Modell spielbar.

**Wind und Bedienung** · [Zwei Standorte vergleichen](docs/Weitental2/SPIELTIPPS.md#wo-steht-ein-beet-windgeschützt). BP-103.02 und BP-106.01 verbinden die Windkarte mit der Spielzeit und einem örtlichen Windfeld: eigene Richtung je Feld, Düsen, Stau, Wirbel und Höhenprofil. Gras, Laub und Zweige lesen dasselbe Feld. Als Nächstes auf Windows prüfen, ob der ausgewählte Quadratmeter auch am Kartenrand stimmt. Im eigenen Hof, im Schaugarten und auf Nachbarflächen die Bewegung von Laub und Gras an Hausecken, in Lücken und hinter Wänden mit den [Windwerten](docs/Weitental2/GRAFIK.md) vergleichen. Danach folgen artspezifische Pflanzenphysik mit Windschäden, Pollen und Laub in der Strömung, örtliche Bodenfeuchte und lokale Wetterentwicklung. Die Zielbilder sind Gestaltungsvorgaben. Die visuelle Qualität auf Ultra+ ist noch offen.

**Fachmarkt und Dorf** · [Saisonsortiment, Haushaltseinkäufe, Kassenschlange und Lieferzeiten](docs/Weitental2/SPIELTIPPS.md#einkauf-und-lieferung) (BP-065.03 und BP-065.10 bis BP-065.12) sind im Kern und im Linux-Client geprüft. Haushalte gehen zum Regal, tragen die Packung im Korb zur Kasse und bezahlen aus der Haushaltskasse. Die Hofperson stellt sich hinten an. Nachschub kommt je nach Lieferant nach einem bis drei Tagen. Schnee und ein Lieferengpass je Jahreszeit verzögern ihn, der Lieferplan im Katalog zeigt beides. Als Nächstes Verpackungsgrößen sowie Rückgaben und Reklamationen ausbauen. Kundschaft, Schlange, Winterregal und Lieferplan unter Windows persönlich ansehen.

**Hofchronik, Dorfschau und Stammkunden** · [Auszeichnungen, Jahresseiten und Treueaufschlag](docs/Weitental2/SPIELTIPPS.md#hofchronik-ansehen-und-stammkunden) sowie [Dorfschau und Schausiegel](docs/Weitental2/SPIELTIPPS.md#dorfschau-und-schausiegel) (BP-090.01 bis BP-090.03, BP-094.01 bis BP-094.04 und BP-094.06) sind im Kern und im Linux-Client geprüft. Das Fenster liegt unter **Hofbuch → Hofchronik**. Als Nächstes die Spezialisierung des Betriebs (BP-094.05) umsetzen und Wertungen für Züchtung, Lieferverträge und Personal an die Zähler der Fachsysteme hängen. Im [Auszeichnungskatalog](native/TalCore/Ehrungen.psv) neue Stufen nur anhängen und bestehende Schwellen nicht erhöhen, weil das Laden jede gespeicherte Auszeichnung daran prüft. Neue Wertungen brauchen Zähler, die nie sinken. Bei der [Dorfschau](native/TalCore/VillageShow.cs) Punkte und Medaillengrenzen nicht ändern und kein Erzeugnis in eine andere Schauklasse umhängen, weil das Laden Medaillen, Rekord und Siegel aus den Einträgen nachrechnet. Das Fenster unter Windows persönlich bedienen.

**Einstieg bis zum laufenden Hof** · [Begrüßung, Zeiger und nächster Schritt](WEITENTAL.md#das-erste-beet-anlegen) (BP-136.07 und BP-136.08) und der [Hofaufbau nach dem ersten Verkauf](WEITENTAL.md#nach-dem-ersten-verkauf) (BP-136.09) sind im Kern und im Linux-Client geprüft. Die Probe erreicht den ersten Erlös und danach drei Beete, einen abgeholten Einkauf und vier verkaufte Stück mit Klicks ausschließlich auf markierte Ziele. Als Nächstes eine Person ohne Vorwissen unter Windows spielen lassen und jede Stockung festhalten. Danach die Zeile **Nächster Schritt** über den Hofaufbau hinaus an Kasse, Lager und Wetter anschließen und der hofweiten Suche einen sichtbaren Einstieg in der Hofansicht geben.

**Wirkungskette Trockenheit** · [Was tun, wenn es lange nicht regnet?](docs/Weitental2/SPIELTIPPS.md#was-tun-wenn-es-lange-nicht-regnet) BP-103.07, BP-042.04, BP-032.14, BP-066.01, BP-066.02 und BP-091.03 verbinden Wetter, Brunnen, Verdunstung, Wasserlieferung, Trockenstress, Ernte, Knappheit, Preise, Nachfrage und das Vertrauen der Haushalte zu einer Kette aus zwölf Gliedern. Sie ist im Kern über zwei Spieljahre und im Linux-Client geprüft. Die Regel **Trockenperioden** steht bei allen Höfen auf Leicht. Als Nächstes eine Trockenperiode unter Windows persönlich durchspielen und die Stufen Mittel und Stark an einem nachlässig geführten Hof messen. Danach das Vertrauen mit den Stammkunden der Hofchronik zusammenführen und Dauerregen, Spätfrost und Hitze als weitere Ketten aufnehmen.

**Züchtung und Saatgutbank** · [Wie züchte ich eine eigene Sorte?](docs/Weitental2/SPIELTIPPS.md#wie-züchte-ich-eine-eigene-sorte) BP-038.01 bis BP-038.08 und BP-032.02 führen eigene Saat von Erbse und Buschbohne als Saatposten mit Linie, Herkunft, vier vererbten Merkmalen, Stammbaum, Zuchthistorie, Stabilität, Sortenname und Seltenheit. Gekreuzt wird am Blühtag. Die Folge von der Postenwahl über Aussaat, Ernte, Kreuzung und Hofsorte bis zum Wiederanbau nach dem Laden ist im Kern und im Linux-Client geprüft. Als Nächstes die ganze Folge unter Windows persönlich spielen. Danach rechnet die Betriebswirtschaft Geschmack und Seltenheit in Preis und Nachfrage ein (BP-038.09), und die Hofchronik erhält Wertungen aus den Zählern des Zuchtbuchs (BP-038.10). Die Erbanlagen liest man über `Valley.TraitsOf`, die Zähler über `Valley.BreedingRecord`. Das Zuchtbuch gehört zum Spielstand: neue Merkmale nur anhängen und die Bedeutung der vorhandenen Erbanlagen nicht ändern.

**Musik und Geräuschkulisse** · [Ton und Musik einstellen](docs/Weitental2/SPIELTIPPS.md#ton-und-musik). BP-104.01 bis BP-104.05 beschreiben acht berechnete Stücke zur Jahreszeit, die Geräuschkulisse nach Ort, Wetter, Tageszeit und Jahreszeit, Arbeits- und Hinweistöne und die fünf Lautstärkeregler. Alles ist im Kern und im Linux-Client geprüft und gemessen, aber noch nicht angehört. Als Nächstes unter Windows mit Lautsprechern und Kopfhörern einen Frühlingsmorgen, eine Sommernacht am Teich, einen Regentag am Gewächshaus und einen Wintertag anhören und Lautstärken und Klangfarben festlegen. Das Werkzeug [Klangprobe](native/Tools/Klangprobe/Program.cs) schreibt dafür alle Stücke und Klänge als WAV-Dateien in einen Ordner außerhalb des Repositorys. Danach folgen weitere Stücke je Jahreszeit, das Pfeifen des Windes in Düsen und eigene Töne für Düngen, Jäten und Montieren, die sich bisher einen Ton mit anderen Handgriffen teilen.

**Goldlicht und Schieferdächer** · [Grenzen und Vergleich](docs/Weitental2/GRAFIK.md#verbindliches-bildziel). BP-103.06, BP-103.03 und BP-021.03 beschreiben Goldton, warme Pfützen und ruhigere Schieferreihen. Als Nächstes auf Windows mit Grafikkarte am Referenzmotiv, am Abend, bei Regen und im Winter sichten. Die weitere Annäherung an das Bildziel mit Rahmenbeeten, Plattenweg, dichterer Bepflanzung, Laubrahmen und sichtbaren Lichtstrahlen ist zurückgestellt.

**Handgriffe am Objekt** · [Rechtsklick, Marken und Personen](docs/Weitental2/SPIELTIPPS.md#handgriffe-am-objekt). BP-134.03 und BP-134.04 lesen die Handgriffe aus dem Katalog im Kern, BP-021.09 ergänzt die Pause auf der Terrasse. Als Nächstes die Schaltflächen des Inspektors auf denselben Katalog umstellen, Lüftung und Tür des Gewächshauses bedienbar machen und das Menü unter Windows mit echter Maus prüfen.

Das [Zielbild für die Hofansicht](docs/vision/Bloom-Prosper-Premium-UI-Target.png) dient als Referenz. Im Spiel führt **Karte** zu den Ebenen und **Mehr** zur Rasenpflege. Die [Windows-Proben](docs/Weitental2/TESTING.md) umfassen Gießen, Mähen, Abbruch, Neustart, Laden alter Höfe, Vorschau, Meldungen, sechs Grafikprofile und die Bedienung bei ausbleibender Modellantwort. Compatibility bleibt Standard. Vor einer neuen Veröffentlichung stehen die vollständige Freigabe und die visuelle Abnahme aus.

Im [Materialkatalog](native/Tal/Haven/Katalog.psv) stehen die 30 Textursätze, sieben Modelle und drei Himmelskarten. Die [Abdeckung je Objektgruppe](docs/Weitental2/GRAFIK.md#poly-haven-in-der-spielwelt) nennt die verbleibenden Unterschiede. Für die persönliche Abnahme [Schaugarten](docs/Weitental2/SPIELTIPPS.md#den-sommergarten-erkunden) und eigenen Hof bei gleichem Wetter vergleichen. Besonders auf Blattlicht, Lesbarkeit unter Glas, Arbeitshaltung und Fernübergänge achten. [Offene Prüfungen](TECHNICAL_DEBT.md) · [Roadmap](ROADMAP.md)

- **Garten, Pflanzen und Atmosphäre** · BP-006, BP-101 bis BP-104 · [Grafikleitfaden](ASSET_GUIDE.md)
- **Spielwelt und lokale KI** · BP-080 bis BP-087 · [Bloom Intelligence](AI_ARCHITECTURE.md)
- **Hofchronik und Ansehen** · BP-090 und BP-094 · [Speicherformat](SAVE_FORMAT.md)
- **Hilfe und Bedienung** · BP-105 und BP-130 bis BP-142 · [Bedienproben](docs/Hofgarten/Bedienproben.psv)
- **Windows und Leistung** · BP-118 bis BP-120 · [Export](BUILD_WINDOWS.md)
- **Bestehende Höfe** · [Speicherformat](SAVE_FORMAT.md) · [Migration](MIGRATION_MATRIX.md)

Für jedes Thema die [Anforderungen](docs/Hofgarten/Anforderungen.psv), [Teilfunktionen mit offenen Arbeiten](docs/Hofgarten/Funktionen.psv) und [Nachweise](docs/Hofgarten/Nachweise.psv) gemeinsam lesen. Die [Prüfaufträge](docs/Hofgarten/Qualitaet.psv) unterscheiden technische und grafische Ziele. Die [45 Systemabschnitte](docs/Hofgarten/Systemauftrag-45.txt) bleiben vollständig erhalten. Ein Registereintrag allein belegt keine Spielbarkeit.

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
3. [Prüfungen](TESTING.md) ausführen, Register aus den Quellen aktualisieren und die [Sicherung](BESTANDSSCHUTZ.md) verifizieren. Für spielbare Freigaben zusätzlich den [Windows-Export](BUILD_WINDOWS.md) prüfen.
4. Die [öffentlichen Seiten](AGENTS.md#öffentliche-github-seiten-pflegen) im selben Schritt pflegen. Nach dem Push erneut abrufen, `python3 -B native/Tools/projektstand.py --streng` ausführen und [Dokumentation und Download prüfen](TESTING.md#öffentliche-seiten-prüfen).

[Zur Startseite](README.md) · [Frühere Unterlagen im Archiv](Historie/Dokumentation/README.md)
