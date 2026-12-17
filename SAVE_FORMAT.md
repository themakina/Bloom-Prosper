# Spielstände und Kompatibilität

## Aktuelles 3D-Spiel

**Version 1.0.0.0** · Ältere Höfe ohne Trockenverlauf und Nachfrage starten ohne rückwirkende Zuschläge. Das optionale Trockenbuch enthält Grundwasser, Knappheit, Verbrauch und Vertrauen pro Haushalt. Das Gedächtnis von Bloom Intelligence hält die Tageswahl und ihre einmalige Korrektur fest. Ein laufender Direktverkauf behält die gewählte Menge, den Käufer, die reservierten Chargen und den zugesagten Stückpreis. Bei neuen Direktzusagen speichern beide Seiten den Gebotsfaktor. Das Laden prüft Übereinstimmung, Preisgrenze, Etat und Vorratsplatz. Ältere Zusagen ohne Faktor erhalten keine zusätzlichen Spielräume für Knappheit und Vertrauen.

Wechselt die Trockenstufe bei gesunkenem Grundwasser, hält das Trockenbuch die Stufe der Morgenfüllung bis zum nächsten Tageswechsel fest. Bezahlte Lieferliter bleiben beim Umschalten und Laden erhalten. Eine laufende Bestellungsvorschau ist keine Buchung.

Personalbuch, gebuchte Schichten, Lohnzettel und mitgeführte Erntekisten sind optional. Frühere Höfe brauchen keinen Personalbestand. Aufträge belegen Beet und Gerät bis zur Ausführung oder zum Abbruch. Ware unterwegs zählt schon zum Lagerplatz und ist noch gesperrt. Das [Personalbuch](native/TalCore/Workforce.cs) führt je Person Vertrag, Stundenlohn, Dienstplan oder gebuchte Schicht, Stufen und Erfahrung in vier Fächern, Spezialisierung, Aufgabenfelder, Zufriedenheit, Motivation, Krankheit, Urlaubstage, Urlaubswunsch, laufende Fortbildung, die Schicht des Tages mit ihren Aufträgen und der getragenen Ware sowie die letzten 120 Lohnzettel. Auch ausgeschiedene Personen bleiben mit ihren Stufen im Buch. Das Laden weist unbekannte oder doppelte Personen, ungültige Dienstpläne, Aufträge außerhalb einer Schicht, doppelt vergebene Ziele, eine doppelt vergebene Gießkanne oder Schubkarre und doppelt getragene Ware zurück. Das Format BPTAL02 bleibt unverändert.

Die Saatgutbank bindet die gewählte Linie bereits beim Aussäen an den Auftrag. Ernteposten behalten ihre Herkunft. Bei Altständen bedeutet die fehlende Linie Handelssaat. Verwaiste Verweise oder unpassende Kreuzungspartner werden abgewiesen. Das optionale Zuchtbuch im Gartentagebuch führt je Linie Erbanlagen, Eltern, Generation, Vorrat, Saatgüte und Namen, dazu den gewählten Saatposten je Kultur und die letzten 80 Einträge der Zuchthistorie. Am Beet stehen Linie, Pollenspender, die Wachstumspause langsamer Linien und die verschonten Stresstage. Das Laden prüft das Buch gegen Saatvorrat, Beete, Ernteposten und Aufträge. Ein Hof ohne Zuchtbuch lädt unverändert. In Entwicklung auf main: Der Beetvergleich merkt je Versuchsbeet die Linie, den Vorsprung einer schnellen Linie und die Nächte bis zur Reife. Die vierte Versuchsfrage heißt Sorte. Ihr Ergebnis steht als Eintrag in der Zuchthistorie, das Zuchtbuch zählt die abgeschlossenen Sortenversuche. Versuche aus älteren Ständen laden unverändert, ihre Beete gelten als Handelssaat ohne erfasste Reife.

Die Zusage am Stand und die Haustürtour lösen den offenen Kassenvorgang des Haushalts sofort auf. Nur ein unbezahlter Korb gibt die Packung frei. Die bereits gebuchte Kasse bleibt auch nach dem Laden erhalten.

Die Hofchronik übernimmt bei älteren Höfen nur belegbare Jahresberichte, Verkaufsbelege und Zähler. Die Treuestufe zählt Kauftage und Tage mit Premiumware. Eine selbst gewählte Absage und ein automatischer Abbruch wegen Verderbs werden getrennt behandelt.

[ValleyStore](native/TalCore/ValleyStore.cs) schreibt das Format **BPTAL02** und erkennt den Vorgänger BPTAL01. [Main](native/Tal/Main.cs) verwendet `user://Welten`. Unter Windows liegt dieser Ordner bei der aktuellen [Projektkonfiguration](native/Tal/project.godot) unter `%APPDATA%\BloomAndProsper_Weitental_2\Welten`.

Der Ortsvergleich der Windkarte auf main ist temporär. Beim erneuten Öffnen verschwindet die Markierung. Das [örtliche Windfeld](native/TalCore/Airflow.cs) wird nicht gespeichert. Es entsteht beim Laden aus Gebäuden, Hecken, Bäumen und Gelände neu und liefert dieselben Werte. Das Speicherformat bleibt unverändert.

Auf main führt der Spielstand zusätzlich die [Hofchronik](native/TalCore/Chronicle.cs) im optionalen Zusatzobjekt `Chronicle`. Es enthält die Auszeichnungen mit Tag und Belegwert, die Jahresseiten, bis zu sieben Rekorde, das Kundenbuch der Haushalte, den ersten Tag der Chronik und zwei Zähler für Premiumernte und Gläser. Fehlt das Objekt in einem älteren Spielstand, entsteht es beim Laden still aus Hofbuch, Tagesberichten und den letzten 64 Belegen. Das Laden prüft jede Auszeichnung gegen ihre Schwelle im [Auszeichnungskatalog](native/TalCore/Ehrungen.psv) und gegen die Bücher des Hofs. Deshalb neue Stufen nur anhängen und bestehende Schwellen nicht erhöhen. Das Format BPTAL02 bleibt unverändert.

Auf main enthält `Chronicle` nach der ersten Einreichung zur [Dorfschau](native/TalCore/VillageShow.cs) zusätzlich die optionale Liste `Shows`. Jeder Eintrag nennt Schautag, Schauklasse, Erzeugnis, Güte, Frische in Prozent und Charge, bei sortenreiner Ware die Sorte und bei Saisonware den Vermerk `Season`. Der Vermerk hält den Befund der Jury fest, damit ein später geänderter Anbaukalender keine Medaille umschreibt. Punkte, Medaillen und Schausiegel stehen nicht im Spielstand. Das Laden rechnet sie aus den Einträgen nach und vergleicht damit den Rekord `schau` und die Auszeichnungen der Dorfschau. Deshalb die Punkte und Medaillengrenzen nicht ändern und kein Erzeugnis in eine andere Schauklasse umhängen. Neue Erzeugnisse lassen sich anhängen. Eine Sorte tragen wie im Hoflager nur Äpfel und daraus Eingemachtes. Wer Sortennamen auf weitere Erzeugnisse ausdehnt, erweitert die Prüfung der Chargen und die der Dorfschau gemeinsam. Schautage und Jahresseiten setzen voraus, dass die Länge der Jahreszeit eines Hofs gleich bleibt. Ein Spielstand ohne Einreichung enthält die Liste nicht. Das Format BPTAL02 bleibt unverändert.

Auf main kann die Arbeitsliste der Hofperson den Auftrag `sit` für die [Pause am Sitzplatz](native/TalCore/WorldActions.cs) enthalten. Er steht allein in der Liste und zeigt auf den Zugang der eigenen Gartenterrasse. Jede andere Form weist das Laden zurück. Nach dem Laden läuft die Pause dort weiter, wo sie gespeichert wurde. Ältere Programmversionen kennen diesen Auftrag nicht. Das Speicherformat bleibt unverändert.

Auf main führt das Händlerbuch des Fachmarkts drei optionale Listen. `Guests` und `Line` halten die Dorfkundschaft in der Halle und die Reihe an der Kasse fest. `Incoming` enthält bestellte Ware, die noch unterwegs ist. Jeder Eintrag der [Lieferkette](native/TalCore/SupplyChain.cs) nennt Artikel, Stückzahl und den Morgen der Lieferung. Das Laden weist leere Listen, unbekannte Artikel, vergangene oder zu ferne Liefertage, eine falsche Reihenfolge und mehr Ware zurück, als im Regal fehlt. Ältere Spielstände ohne diese Listen laden unverändert. Der Händler bestellt dann in der ersten Nacht nach. Das Format BPTAL02 bleibt unverändert. Die [Angebotstage der Lieferanten](native/TalCore/Bargains.cs) stehen nicht im Spielstand, sie folgen aus Weltstart und Kalender. Ein Beleg darf seitdem den Listenpreis oder einen festen Nachlass von 10, 15, 20 oder 25 % tragen. Die Einnahmen eines Regals liegen entsprechend zwischen dem Listenpreis und dem größten Nachlass. Belege älterer Spielstände zum Listenpreis bleiben gültig. Mit der [Vorbestellung](native/TalCore/Preorders.cs) kommen zwei weitere optionale Listen dazu. `Preorders` nennt je Vorbestellung Artikel, Stückzahl, Preis, Bestelltag, Liefertag und ob die Ware an der Ausgabe liegt. `Docked` nennt die Lieferanten, deren Wagen am Morgen kamen. Das Laden weist leere Listen, mehr als drei Vorbestellungen, doppelte oder unbekannte Artikel, Werkzeuge, Mengen über der Höchstmenge, einen Preis außerhalb von Listenpreis und festen Nachlassstufen, vergangene oder zu ferne Liefertage und abgelaufene Haltezeiten zurück. Ein Beleg aus einer Vorbestellung darf mehr Stück tragen als ein Regal fasst. Ältere Spielstände ohne diese Listen laden unverändert.

Auf main führt der Spielstand zusätzlich die [Betriebsrechnung](native/TalCore/Enterprise.cs) im optionalen Zusatzobjekt `Books`. Es enthält die Vorräte zum Einkaufswert, die Kosten je Beet, Stall, Teich und Küchenansatz, die Herstellkosten je Erntecharge, die Anlagen mit Kauftag und Nutzungsdauer, eine Tageszeile für die letzten 112 Tage, die Summen je Erzeugnis, die letzten Verkäufe, die Eröffnungsbilanz und das bisherige Ergebnis. Fehlt das Objekt in einem älteren Spielstand, entsteht beim Laden eine Eröffnungsbilanz zum Morgen des geladenen Tages: Vorräte zum Listenpreis, Gebäude zum Kaufpreis abzüglich der Abschreibung für ihr Alter. Ware im Lager trägt dann keine Herstellkosten. Das Laden prüft Form, Grenzen und Reihenfolge des Buchs und weist ein beschädigtes Buch zurück. Passt das Vermögen nicht zu Eröffnungsbilanz und Ergebnis, steht die Differenz als Zeile **Nicht gebuchte Änderungen** in der Bilanz. Die Betriebsrechnung liest die Buchungen nur mit und ändert weder Kasse noch Tagesbuch. Das Format BPTAL02 bleibt unverändert.

Seit 0.2.0.30 enthält der [Pflanzenverlauf](native/TalCore/Habitat.cs) optional den letzten erfolgreichen Pflegeschritt pro Bestand. Gespeichert werden Tag, Tätigkeit und bei einer Wassergabe die tatsächlich verabreichten Liter. Bei einer manuellen Gabe kann die Spielminute in `CareNote.Minute` stehen. Ohne Minute bleibt der alte Tagesvermerk erhalten. Folgt eine andere Pflege, bewahrt `EarlierWater` die letzte Wassergabe dieser Kultur. Bei älteren Spielständen bleibt eine Lücke, bis die Handlung stattgefunden hat. Das Laden prüft Tätigkeit, Tag und Menge. Der tägliche Lichtwuchs schreibt die Neigung in Schritten von 0,01 % fort.

Auf main schreibt auch eine Sturmnacht in die Felder `LeanX` und `LeanZ` des Pflanzenverlaufs. Mit der Regel Sturm legt die [Windlast](native/TalCore/PlantMechanics.cs) umgekippte Pflanzen in Richtung der örtlichen Strömung, in denselben Schritten von 0,01 % und begrenzt auf −1 bis 1. Die Werte je Art stehen in der [Mechaniktabelle](native/TalCore/Flora/Mechanik.psv) und nicht im Spielstand. Es gibt keine neuen Felder. Ältere Spielstände laden unverändert, und das Format BPTAL02 bleibt unverändert.

- `Dirt.Centilitres` ergänzt die ganzzahlige Feuchte um 0 bis 9 Zentiliter. Ein Zentiliter entspricht 0,1 Feuchtepunkten. Bei 100 % darf kein Rest stehen. `ExactMoisture` wird berechnet. Dosis und Vorrat sind auf 0,01 l genau.
- `Site.BuiltDay` bleibt beim Umsetzen erhalten. Der Wert 0 behandelt ältere Gebäude für die Darstellung wie Bestand vom ersten Tag. `Agent.SoilMarks` und `SnowAtDawn` liegen zwischen 0 und 100 und beginnen bei fehlenden Angaben mit 0.
- Beim [Mähen](native/TalCore/GroundCare.cs) hält `TaskOrder.Cut` die gewählten Nachbarfelder in neun Bits fest. Die Mitte gehört zum Auftrag. Überlappungen und unzulässige Felder weist die Prüfung zurück. Ältere Aufträge ohne die Maske behalten den bisherigen Zuschnitt.

Die [beiden Referenzstände](native/TalTests/Fixtures) stammen aus [0.2.0.29](https://github.com/themakina/Bloom-Prosper/tree/release-0.2.0.29). Die [Ladeprobe im Windows-Paket](docs/Weitental2/Tests30/Windows-Start.txt) gießt im damaligen Schaugarten die Freilandtomate mit 1,2 l. Nach dem Speichern und Laden bleiben 52 % Feuchte und 1,8 l in der Kanne. Beim zweiten Hof endet die laufende Fahrt zum Markt mit nur einer Abrechnung.

Laufende Arbeit bleibt wie bisher gespeichert. Freitextfragen, Modellantworten, Vorschau, die Reihenfolge der heutigen Vorschläge und noch nicht bestätigte Schritte bleiben in der laufenden Sitzung.

Die drei Plätze heißen `Tal-1.bloomtal` bis `Tal-3.bloomtal`. Vor dem Versionswechsel das Spiel schließen und den ganzen Ordner einschließlich der Sicherungen kopieren. Persönliche Spielstände gehören niemals ins Repository. Für Tests die [Referenzstände](native/TalTests/Fixtures) und den [Schaugarten](native/Tal/Schaugarten.bloomtal) verwenden.

[Bedienung der Speicherplätze](WEITENTAL.md#den-hof-später-weiterspielen) · [Migrationsstand](MIGRATION_MATRIX.md) · [Sicherung des Quellstands](BESTANDSSCHUTZ.md)

## Frühere Entscheidungen zum 3D-Format

> 3D · 0.2.0.19 · Im 3D-Spiel gilt BPTAL02. [ValleyStore und Inhaltsprüfung](SECURITY.md) erkennen veraltete geladene Stände, erhalten die letzte abweichende Sicherung und sperren belegte Kopierziele. Die Grafikprofil-Datei ist unabhängig vom Spielstand.

> 3D · 0.2.0.18 · [BPTAL02](docs/Weitental2/ARCHITECTURE.md) bewahrt laufende Aufträge, ursprüngliche Lose, Kühlpunkte, Übernahmen ins Vorratsfach, Reststoffe und Lieferpläne. Das Zusatzobjekt Flow kann in Altständen fehlen. Keine nachträglichen Einkäufe erzeugen. Die ältere Fassung darf die neue Datei nicht überschreiben.

## Historischer Client mit Format 4

Die folgenden Angaben zu Ordnern, Tasten und Dateiaufbau betreffen den [früheren Client](native/Client) der Version 0.2.0.

### Ordner und Lebenszyklus

Unter Windows liegt der Ordner in `%LOCALAPPDATA%\BloomAndProsper`, auf anderen Plattformen unter dem von .NET bestimmten lokalen Anwendungsdatenverzeichnis. `aktiv` enthält die Nummer 1, 2 oder 3. Pro Platz gibt es `Hof-N.bloom`, `.bak1` und `.bak2`. Kopien aus F2 besitzen einen Zeitstempel.

Strg + S, Tagesabschluss, Profilwechsel und reguläres Schließen sichern den Hof. Im laufenden Spiel prüft der Client den Speicherzeitpunkt regelmäßig. Ein erfolgreich abgeschlossener Auftrag zieht die nächste Sicherung vor. Die automatische Speicherung lässt keine neue Ernte entstehen.

Zum Schreiben entsteht eine temporäre Datei im gleichen Verzeichnis. Nach dem Schreiben und Flush ersetzt sie den Zielnamen. Die vorige lesbare Hauptfassung rückt in die erste Reserve, deren Vorgänger in die zweite. Beim Laden wird zuerst die Hauptdatei und anschließend jede Reserve geprüft. Sind alle beschädigt, wird der betroffene Platz gegen Überschreiben geschützt. Hauptdatei, Reserven und Aktivmarkierung bilden keine gemeinsame Dateisystemtransaktion. Gleichzeitige Bearbeitung desselben Platzes ist derzeit unzulässig.

### Aufbau

| Bereich | Inhalt |
| --- | --- |
| Byte 0–7 | ASCII BLOOM04 gefolgt von einem Zeilenumbruch |
| Byte 8–39 | 32 Byte SHA-256 der unkomprimierten Nutzdaten |
| Ab Byte 40 | GZip mit UTF-8-JSON des Hofes, Schema 4 |

Die Prüfsumme entdeckt Übertragungsfehler. Sie belegt keine Urheberschaft. Der Leser begrenzt Datei- und Entpackgröße jeweils auf 8 MiB und prüft unter anderem Lager, Qualitätsvektoren, Alter, Geometrie, IDs, Preise, Berichte, Bauhistorie und die aktuelle Anfrage.

Gespeichert werden auch Boden und Pflanzpläne, laufende Küchenansätze, Guthaben und Journal, bis zu 112 Tagesberichte, 28 Abschlusskurse je Ware, 32 Bauschritte, beide Zufallszustände, Einstellungen, Zähler, Guthaben der Käufer, Beziehungen, Pausentage, offene Anfrage und bis zu 32 Chronikeinträge. Die Kamera, Menüs und noch nicht ausgeführte Handgriffe sind vorübergehend. Der Arbeitsschritt zählt erst am Ziel.

### Herkunft und Kompatibilität

Der Import liest die unveränderten kompakten JSON-Exporte mit dem Umschlag `game/saved/hash/state`. Die bisherige FNV-Prüfsumme wird vor jeder Umstellung gegen den Originaltext von `state` geprüft. Neu formatierte JSON-Dateien können deshalb abgewiesen werden. Für Schema 1 und 2 werden fehlende Boden- und Küchenfelder ergänzt und die neuen Pflegeoptionen abgeschaltet. Für Schema 3 bleiben die Werte erhalten. Neue regionale Anfragen bleiben nach jedem alten Import zunächst aus. Originale der Schemata 2 und 3 sind geprüft. Für den internen Vorläufer 1 fehlt ein unabhängiger Originalexport.

Das native Format lässt sich erneut auf einen freien Desktopplatz laden. Es gibt keinen Rückexport in das Browserformat. F2 exportiert eine eigenständige Kopie. Sollte ein Platz beschädigt sein, zuerst den gesamten Ordner separat sichern. Eine intakte Kopie lässt sich auf einem anderen freien Platz öffnen.

SQLite bleibt für lange historische Reihen eine Option. Der derzeitige kompakte Referenzhof benötigt weder eine Datenbank noch ein zweites Transaktionsprotokoll. Vor der Umstellung sollen Dateigröße, Ladezeit und Abfragen über Jahrzehnte gemessen werden.
