# Das Pflanzenbuch im Hofalltag

[Master](MASTER_CONCEPT.md) · [Auftrag mit allen 15 Abschnitten](BOTANIK_AUFTRAG.md) · [Namens- und Quellenverzeichnis](Pflanzenbestand.tsv) · [Probeläufe](TESTING.md) · [Anforderungsregister](../../FEATURE_REGISTRY.md)

## Arten, Kulturformen und Sorten

Unter **Saatgut → Pflanzenbuch** findest du die Anbaudaten, Ernten und eigenen Notizen deines Hofs. **Im Spiel** zeigt Kulturen mit Spielprofil. Über **Alle anzeigen** kannst du auch Namen, Verwandtschaft und Warnhinweise zu reinen Nachschlageeinträgen prüfen. **Merken** legt einen Favoriten an. Mit **Vergleich merken** stellst du zwei Kulturen gegenüber.

In der [Windows-Version 1.3.0.0](https://github.com/themakina/Bloom-Prosper/releases/tag/release-1.3.0.0) und im Entwicklungsstand kannst du **30 Beetkulturen** anbauen. Daneben gibt es sechs Obstarten mit neun Sorten. Bei **Erbse und Buschbohne** kannst du eigene Linien züchten.

**In Entwicklung** · Im [Hofatlas unter Sorten](SPIELTIPPS.md#welche-sorten-kann-ich-anbauen) findest du zusätzlich 148 Saatgutnamen. Bei 58 davon öffnet **Saatgut der Grundkultur** eine von 20 spielbaren Kulturen. Bei Harzfeuer F1 gelangst du zur Tomatensaat. Du kaufst dabei die Grundkultur mit ihren üblichen Spielwerten. Bei Vertus 2 führt **Pflanze im Buch ansehen** zum Wirsing, der bisher nur im Katalog steht. Blumenkohl und Wirsing teilen die Art *Brassica oleracea*, haben aber getrennte Einträge.

## Die Obstwiese

Öffne **Handel → Hofatlas → Obstsorten**. Im Entwicklungsstand heißt die Seite **Sorten**. Vergleiche vor dem Pflanzen den Preis, die Zeit bis zur ersten Ernte, den Ernteabstand und die Haltbarkeit der Früchte. Neben vier Apfelsorten gibt es je eine Sorte für Quitte, Zwetschge, Aprikose, Pfirsich und Granatapfel.

Für einen Fremdpollenbonus beim Apfel brauchst du eine andere, passende Spendersorte in höchstens acht Metern Abstand. Die Blühgruppen dürfen höchstens eine Stufe auseinanderliegen. James Grieve kann Discovery bestäuben. Bramley’s Seedling kann Pollen empfangen, aber keinen Bonus als Spender vermitteln. Plane bei kurzer Lagerdauer den Verkauf oder einen freien Platz in der [Einkochküche](SPIELTIPPS.md#wie-plane-ich-die-obstwiese) ein.

Die [Sortendaten](../../native/TalCore/Inhalte/sort.json) und die [Regeln für Obstbäume](../../native/TalCore/Orchard.cs) verwenden Spielzeiträume. Weitere Unterlagen für die Veredelung, individuelle Veredelungen, Krankheitsdruck am Baum, Insektenflug und regionale Bewährung brauchen eigene Nachweise.

## Die erste Entscheidung am Beet

Suche „Beta vulgaris“, wähle bei Mangold **Vergleich merken** und öffne Rote Bete. Mangold liefert bei guter Versorgung drei Ernten. Rote Bete braucht bis zur ersten Ernte einen Wachstumstag länger, hält danach im Spiel zwölf Tage und lässt sich einkochen. Beide gehören derselben Art an. Der Wechsel zwischen ihnen bringt keinen Fruchtfolgebonus.

Wähle die [Pflanzdichte](SPIELTIPPS.md#welche-pflanzdichte-passt-zum-beet) und öffne **Kosten und Erlös**. Das Buch berechnet eine volle erste Ernte auf der Standardfläche von 4 m² zum heutigen Dorfpreis und zieht die Saatkosten ab. Der Stückpreis berücksichtigt die Menge, die du zusätzlich auf den Markt bringst. Die Vorschau setzt bei enger Saat Güte B an, sonst A. Nachschnitt, Wege, Dünger, Käuferbudget und Ernteausfälle bleiben offen. **Saat kaufen** öffnet den Handel. Die Zahlung erfolgt an der Kasse. Mit vorhandener Saat kannst du direkt **Aussaat** wählen.

**Eigene Saat oder Frischernte** · Lass reife Hülsen von Erbse oder Buschbohne zwei Nächte stehen. Gewinnst du dann Saat, räumst du das Beet und verzichtest auf den Verkauf der Frischernte. Ohne Auslese erhältst du so viele Saatportionen, wie das Beet Erntestücke getragen hätte. Die Saatgüte hängt von der Pflege der Mutterpflanze ab und gilt für diesen Posten. Die vererbten Merkmale der Linie bleiben davon getrennt.

**Eine Linie züchten** · Am Tag vor der Reife kannst du zwei blühende Beete derselben Art mit unterschiedlichen Linien kreuzen. Gewinne anschließend Saat am Mutterbeet. Bei einer Frischernte geht die Kreuzung verloren. In der [Saatgutbank](SPIELTIPPS.md#wie-züchte-ich-eine-eigene-sorte) vergleichst du Ertrag, Geschmack, Wuchstempo und Widerstandskraft, verfolgst den Stammbaum und legst ein Merkmal für die Auslese fest. Wenn die Auslese greift, kostet sie eine Saatportion. Ab 80 % Stabilität kannst du die Sorte benennen. Bei 100 % bleibt die Linie im Nachbau ohne Kreuzung sortenecht. Mit einem [Beetvergleich](SPIELTIPPS.md#wie-züchte-ich-eine-eigene-sorte) kannst du die Ernte neben Handelssaat prüfen.

## Welchen Zahlen kann man welche Bedeutung geben?

| Katalog und Spiel | Windows 1.3.0.0 | Entwicklung |
| --- | ---: | ---: |
| Namen im Pflanzenbuch | 232 | 340 |
| Davon Pflanzenbegriffe | 223 | 331 |
| Davon Pilze und Flechten | 8 und 1 | 8 und 1 |
| Zugeordnete Taxa einschließlich Gattungen und Sammelbegriffe | 210 | 276 |
| Namen mit eigenem Spielprofil | 36 | 36 |
| Namen nur zum Nachschlagen | 196 | 304 |
| Sortenkarten im Hofatlas | 9 | 157 |
| Davon Obstsorten mit eigener Spielmechanik | 9 | 9 |

Die [Namensliste der Windows-Version](https://github.com/themakina/Bloom-Prosper/blob/release-1.3.0.0/native/TalCore/Flora/Namen.psv) reicht bis FL-232. Die [Entwicklungsliste](../../native/TalCore/Flora/Namen.psv) ergänzt 108 Einträge ab FL-233. Mehrere Namen oder Kulturformen können zum selben [Taxon](../../native/TalCore/Flora/Taxa.psv) gehören. Sortenkarten im Hofatlas und auf dem Hof gezüchtete Linien werden getrennt gezählt. Der [Botanikauftrag, Abschnitt 13](BOTANIK_AUFTRAG.md#13-langfristige-inhaltsziele-erweitern), nennt als langfristiges Ziel 300–500 Pflanzenarten und 1.000–3.000 reale oder plausibel modellierte Sorten.

**Quellen und Grenzen** · Die Enzyklopädie V08 dient als Ausgangspunkt für die Recherche. Von den 340 Namen der Entwicklung haben 195 einen ergänzenden Bezug im [Quellenindex](../../native/TalCore/Flora/Belege.psv). Für die übrigen 145 steht im Feld Beleg noch „auftrag“. Ein Handelsangebot belegt beispielsweise einen Namen, liefert aber allein keine verlässlichen Anbauwerte. Vor der Freigabe müssen Art, Verwechslungsrisiken, Standort und Nutzung fachlich geprüft werden. Der Katalog eignet sich weder zur Bestimmung noch als Empfehlung zum Verzehr. Eine fehlende Warnung ist keine Freigabe.

| Frage | Entscheidung im Spiel | Beleg und Grenze |
| --- | --- | --- |
| Mangold, Rote Bete, Zuckerrübe | Gemeinsames Taxon, zwei unterschiedliche Spielprofile | [Artenverzeichnis, Anlage](https://www.gesetze-im-internet.de/saatartverzv_1985/BJNR017620985.html) und [University of Minnesota](https://extension.umn.edu/garden-and-home/yard-and-garden/gardening-in-minnesota/growing-spinach-and-swiss-chard). Das Verzeichnis dient zur Namensprüfung. |
| Minze und Nussbaum | Gattungsbegriff, Art und Hybrid getrennt suchen | Kew, [Pfefferminze](https://powo.science.kew.org/taxon/450969-1) und [Walnuss](https://powo.science.kew.org/taxon/442427-1). Keine allgemeine Kreuzungsfreigabe. |
| Buschbohne | Keine rohe Zwischenmahlzeit. Ein gekochtes Handelsprodukt ist möglich. | [Bundesinstitut für Risikobewertung](https://www.bfr.bund.de/presseinformation/bohnen-nur-gegart-geniessen/). Spielküche und Werkzeiten sind abstrahiert. |
| Fliegenpilz, Frühjahrslorchel, gefährliche Pflanzen | Warnung im Buch und keine freigegebene Kultur | [BfR zu Pilzen](https://mobil.bfr.bund.de/cm/350/risiko_pilze.pdf) und Pflanzenquellen im Einzelverzeichnis. Eine fehlende Warnung sagt nichts über die Sicherheit einer Art aus. |
| Isländisch Moos | Eigener Filter für Flechten | [EMA](https://www.ema.europa.eu/en/medicines/herbal/lichen-islandicus). Keine spielbare Verwendung. |

## Biologie und Spielwerte

- **Fläche und Dichte** · Die [Kulturprofile](../../native/TalCore/Flora/Kulturen.json) beschreiben unter anderem Höhe, Wurzelzone, Lichtverträglichkeit, Klima und Nutzung. Die [Pflanzmuster](../../native/Core/Planting.cs) legen Plätze, Portionen und Grundbedarf fest. Auf 4 m² braucht enge Saat zwei Portionen, das Einzelexemplar eine. Bei [Mischkulturen](SPIELTIPPS.md#wie-pflanze-ich-mehrere-kulturen-in-ein-beet) zählt die tatsächliche Fläche je Teil und der Saatbedarf wird je Teil aufgerundet.
- **Boden und Wasser** · Mindestfeuchte und Nährstoffvorräte für Stickstoff, Phosphor und Kalium verwenden eine Spielskala von 0 bis 100. Bei Kulturen mit eigenen Keim- und Spitzenwerten verändert sich die erforderliche Feuchte während des Wachstums. Eine trockene Fläche fasst im Spiel 2,5 Liter je Quadratmeter. Unter Glas fällt der direkte Regen aus. Das [Wasserbuch](SPIELTIPPS.md#wann-muss-ich-trotz-regen-gießen) zeigt bei einer Probe den pH-Wert des Gießwassers. Der pH-Wert des Bodens bleibt ein eigenes Entwicklungsziel.
- **Standort** · Die Option **Standortstress berücksichtigen** schaltet im Pflanzenbuch die [Standortregeln](../../native/TalCore/GardenDiary.cs) für die betreffenden Kulturprofile ein oder aus. Ein hoher Nachbar im Süden kann an sonnigen Sommertagen kühleliebende Kulturen schützen und lichtbedürftigen schaden. Bei eingeschalteter Nährstoffregel konkurrieren dicht gesäte Nachbarn mit gleichem Wurzelraum. Zwei Belastungsstufen kosten eine Gütestufe. Das Glasdach schirmt diese Nachbar- und Jahreszeiteffekte ab. Wasserqualität und weitere Schadensregeln werden getrennt geprüft.
- **Wachstum und Pflege** · Der [Pflanzenverlauf](../../WEITENTAL.md#hängende-blätter-untersuchen) trennt akuten Stress von bleibenden Schäden. Bei aktivierter Regel **Schädlinge & Pilze** kannst du mit **Pflanzen pflegen** Befall und Stress verringern. Die [Standortberechnung](../../native/TalCore/PlantResponse.cs) berücksichtigt auch nasse Wurzeln und Bestäubung. Zwischen benachbarten Beeten werden keine unterirdischen Vorräte übertragen. Ein Beet mit Erbsen erhält keinen pauschalen Stickstoffbonus.
- **Ernte und Nutzung** · Eine Jahreszeit dauert im Standardkalender 14 Spieltage. Bei [Schnittkräutern](SPIELTIPPS.md#wie-schneide-ich-kräuter-und-mähe-freie-flächen) kannst du Schnittlauch, Lavendel und Pfefferminze nach der Ernte erneut austreiben lassen. Für Bete im Glas, Erbsensuppe, Bohnen im Glas und Zucchinirelish konkurriert die Küche mit dem Frischverkauf. Ein Ansatz braucht zwei Stück derselben Güte, zwei Liter Wasser, Geld und Platz am Herd. Für Rezepte mit Gebinde muss auch das passende Leergut bereitstehen.

Die [Kulturprofile der Windows-Version](https://github.com/themakina/Bloom-Prosper/tree/release-1.3.0.0/native/TalCore/Flora) sind im Quellstand der Veröffentlichung festgeschrieben. Die [Linux-Spielproben der Entwicklung](Tests31/Kompostwege-Linux.txt) dokumentieren unter anderem Pflanzenbuch, Saatgutbank, Sortenversuch, Mischkultur und die Zuordnung der Saatgutkarten. Für die neu hinzugekommenen Inhalte steht die Windows-Abnahme noch aus.

## Bindende Zuordnung und offene Arbeit

Der [Originalauftrag](BOTANIK_AUFTRAG.md) bleibt im Wortlaut erhalten. Die Tabelle ordnet seine 15 Abschnitte den bestehenden BP-Themen zu. Status, Abhängigkeiten, Bedienwege und Prüfungen der Teilfunktionen stehen im [Funktionsregister](../Hofgarten/Funktionen.psv).

| Abschnitt | Fachliche Zuständigkeit | Nächste Abnahme |
| --- | --- | --- |
| 1, 2 und 13 | BP-035, 036, 114 | Taxa und vorläufige Bezeichnungen fachlich prüfen. Unterarten, Varietäten, Sorten und Herkünfte verlustfrei zuordnen. Pilze und Flechten separat halten. |
| 3 | BP-032, 034, 035, 040–042 | Bedarfswerte, Keimung, Standort und Lebenszyklen je Art nachweisen. Herkunft, pH, Wurzeltiefe, Klima, Vermehrungsform und Pflege unbekannt lassen, bis belastbare Daten vorliegen. |
| 4 und 5 | BP-030–035, 045, 101, 117 | Über freie Beetformen und Teilflächen hinaus einzelne Positionen und Winkel, Reichweite, Kübel, Spaliere, weitere Anbausysteme und Einzelzustände prüfen. Vergleich von Bestandssimulation und Detailansicht mit identischer Erntebilanz. |
| 6 und 7 | BP-040–046 | Ressourcenbilanz je Nachbar, Bestäuber und natürliche Gegenspieler, Schadensverlauf, Prävention und abschaltbare Komplexität. |
| 8 | BP-032, 038, 039 | Die belegte Zucht von Erbse und Buschbohne auf weitere geeignete Kulturen ausweiten. Inkompatible Kreuzungen abweisen. Stammbaum, Stabilität und Saatposten beim Laden erhalten. Saatguthandel und Sortenlizenzen gesondert prüfen (BP-038.11). |
| 9 | BP-063, 065, 066, 070 | Artikel nur nach realem Rohstoffeinsatz liefern. Weitere Ketten für Öl, Fasern, Getränke, Handwerk und Baumschulware nach dem gleichen Prüfstandard. |
| 10 | BP-101, 117, 142 | Wuchsform, Stress, Wetter, Saisonwechsel, Schnitt und LOD bei großen Beständen und auf echten Zielgeräten abnehmen. |
| 11 | BP-037, 091, 134, 136, 138, 139 | Fachübergreifende Querverweise, Sorten, Herbarium, interaktiver Saatkalender und eigene Entdeckungen ergänzen. |
| 12 | BP-036, 114, 115 | Kontrollierter Import neuer Profile, Modellprüfung, Versionshistorie und weitere Editoren. |
| 14 und 15 | BP-003, 111, 113, 117, 142 | Vorherige Spielabläufe, Archivschutz, Handstart und vollständige Lieferkette mit jeder Veröffentlichung erneut prüfen. |

## Inhalte prüfen und Varianten erproben

Quelle sind die versionierten Dateien unter [Flora](../../native/TalCore/Flora/). Das [Verzeichnis](Pflanzenbestand.tsv) verbindet Namen, Taxa, Quellen, Spielprofile, Grafik- und Teststatus. Änderungen lassen sich mit der FL-ID in der Git-Historie verfolgen. Das Werkzeug gleicht die 231 Namen des Originalauftrags in fester Reihenfolge mit FL-001 bis FL-231 ab. Weitere Namen benötigen einen Beleg und eine fortlaufende ID. Die gespeicherten Hofdaten enthalten nur Schlüssel und veränderliche Zustände.

~~~sh
python3 -B native/Tools/pflanzen.py --check
python3 -B native/Tools/pflanzen.py --set beet good.seed 8,25 --set beet good.rows 4 --draft Bete.json
~~~

Der zweite Befehl erzeugt einen getrennten Versuch mit anderem Saatpreis und vier Reihen. Der Versuch baut eine Kopie des Kerns und prüft ein Spieljahr je Anbauplan. Erst bei Erfolg entsteht die neue Datei. Gültige Felder und Bereiche stehen in [draft](../../native/Tools/pflanzen.py). Die Freigabe in den Spielkatalog erfolgt nach Prüfung der Unterschiede und erneuter Abnahme. Für geänderte Stammdaten erzeugt --export die Prüftabelle neu. Das Werkzeug ersetzt keine biologisch fachkundige Abnahme.
