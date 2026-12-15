# Aufbau des spielbaren Tals

> Historischer Stand Weitental 1. [Aktuelle Version und Spielanleitung](../../WEITENTAL.md).

[Spielkonzept](MASTER_CONCEPT.md) · [Prüfregister](FEATURE_REGISTRY.md) · [Testläufe](TESTING.md)

## Vom Auftrag zum Bild

Die Godot-Szene [Main](../../native/Tal/Main.cs) setzt Mausklicks und Tastatur in Werkzeuge um. Das [HUD](../../native/Tal/Hud.cs), die [Fenster](../../native/Tal/Windows.cs) und die [Bauvorschau](../../native/Tal/Planner.cs) zeigen den Zustand. Ein Klick auf das Dorf verschiebt die Kamera. Er lädt keine zweite Welt und versetzt die Figur nicht dorthin.

[Tal.Core](../../native/TalCore) ist eine C#-Bibliothek ohne Godot-Abhängigkeit. Sie referenziert [Bloom.Core](../../native/Core) aus 0.2.0. Der Kern liefert Farm, Datenkatalog, Wetter, Bodenzustand, Saatkauf, Pflege, Qualität, Lager, Verkaufspreis, Tagesabschluss und Bilanz. Das Tal baut darauf die räumlich verbundenen Vorgänge auf. Es ergänzt zur Laufzeit den Apfel im Katalog. Beim Zusammenführen mit einem anderen Apfelkatalog zuerst die Schlüssel abgleichen. Ein zweiter Eintrag löst absichtlich einen Fehler aus.

## Raum, Zeit und Eigentum

- [Valley](../../native/TalCore/Valley.cs) hält die Welt aus einem 32-Bit-Seed, neun Parzellen von 24 × 24 m, den Standorten, ihren IDs, Eigentümern und der Objektart. Die mittlere Fläche gehört dem Spieler. Von den acht äußeren Parzellen ist eine für die Gemeinde und ihre Bewohner reserviert. Die anderen sieben sind als angrenzendes Land für je 95–170 € erwerbbar. Bestehende Wildbäume wechseln mit dem Eigentum.
- Ein Meter entspricht einer Zelle im begehbaren Bereich von −36 bis unter +36 auf beiden Achsen. Der Seed wählt unter anderem Dorfname, Drehung des Orts, Landpreise und Baumbestand. Haus, Brunnen und Dorfgrundriss folgen Grundmustern. Das Tal ist begrenzt. Die entfernten Hügel und die Wasserlandschaft sind Kulisse. Das Spielfeld bleibt eben.
- Die Bauprüfung kontrolliert Fläche, Geld, Eigentum, belegte Zellen, Türen und die Erreichbarkeit aller Personen und Eingänge. Drehen erfolgt in 90°-Schritten. Mehrere Schuppen und Stände sind möglich. Eine Regenstation teilt sich aktuell einen einzigen Vorrat mit dem Hof. Der Abbau erstattet kein Geld.
- [WayMap](../../native/TalCore/WayMap.cs) bewertet die Wegzeit mit 1,50 m/s auf Gras und 2,45 m/s auf Kies. Hindernisse haben Vorrang. Ein Diagonalschritt darf keine gesperrte Ecke abschneiden. Personen können einander passieren. Die Prüfung deckt feste Grundflächen ab, keine vollständige Figurphysik.
- [Activity](../../native/TalCore/Activity.cs) führt Gehstrecke und Arbeit nacheinander aus. Eine Sekunde bei einfachem Tempo entspricht zwei Spielminuten. Pause, 1×, 2× und 4× ändern die Fortschrittsrate. Um 23.59 Uhr bleibt die Uhr stehen. Arbeit kann weitergehen. Ein Tag endet bewusst erst per Bestätigung, sobald laufende Arbeiten beendet oder abgebrochen sind.

## Ressourcen und Spielbalance

[Zonen](../../native/TalCore/Zone.cs) speichern vorhandene Beet-IDs und Saatart. Jede Tätigkeit wird wieder als Einzelauftrag eingereiht. Teilaufträge zeigen die tatsächlich angenommene Zahl. Das schlangenförmige Ablaufen der Reihen ersetzt keine Wegprüfung. Ein Beet repräsentiert 4 m². Einzelpflanzen in der Darstellung sind noch keine unabhängigen biologischen Individuen.

[Wasser](../../native/TalCore/Irrigation.cs) wird in Litern bilanziert. Brunnen bis 72 l pro Tag, Kanne 12 l. Eine Regenstation kostet 110 €, fasst 60 l und sammelt an einem Regentag bis 24 l. Im Umkreis von 6 m berücksichtigt sie die Bodenfeuchte, den konfigurierten Grenzwert und den Pflanzenbedarf. Der trockenste geeignete Standort hat Vorrang. Handarbeit füllt den Boden bis zur Sättigung. Ein Liter entspricht zehn Feuchtepunkten. Die tägliche Wachstumsentscheidung greift weiterhin auf Regeln des alten Kerns zurück. Das ist noch kein kontinuierliches hydrologisches Modell.

[Apfelbäume](../../native/TalCore/Orchard.cs) kosten 24 € und benötigen 4 m Abstand. Bezahlte Pflanzung, Wasser, Wachstum, Sommer- und Herbstfrucht, Fallobst, Ernte, Lagerung und Verkauf sind verbunden. Ein geeigneter Nachbar in bis zu 8 m erhöht den Ertrag von vier auf sechs Stück. Pflanzen besitzen einen eigenen Wasserstand. Die stationäre Bewässerung gilt bisher nur für Beete und Gewächshäuser.

Ein Hofstand kostet 68 €, ein Schuppen 85 € für 40 Lagerplätze und ein Gewächshaus 138 € für ein geschütztes Beet mit einem Wachstumstag Vorsprung. Vier Käufer suchen Wege und verfügen über begrenzte Geldbörsen. Täglich fließen je 40 € von außerhalb bis zur Obergrenze von 200 € zu. Das simuliert externes Einkommen. Die Wirtschaft ist noch kein geschlossener regionaler Kreislauf. Die bezahlte Aushilfe Mira ist eine Tagesschicht ohne dauerhafte Anstellung.

Vor der Reservierung prüft der Verkauf die Ware, die Wege und die Kaufkraft erneut. Zahlung und Warenabgang werden erst bei der Übergabe gebucht. Am gleichen Verkaufsort kann man nicht mehrere gleichzeitige Übergaben starten. Dies gilt aktuell hofweit. Die Logistik abstrahiert das Abholen aus dem Lager. Innerhalb von Art und Güte geht die frühest ablaufende Charge zuerst ab. Salat und Beeren halten 3, Tomaten 5, Radieschen 6, Äpfel 12, Lavendel und Sonnenblumen 14, übrige Kulturen 9 Tage einschließlich Erntetag.

## Grafik und Ton

[WorldView](../../native/Tal/WorldView.cs) hält die Kamera und bildet Standorte und Personen ab. Die Dateien Architecture, Landscape, Crops, OrchardTree, Person und WeatherView erzeugen eigene Modelle, Vegetation und Wettereindrücke. Lauf- und Arbeitsposen folgen Strecke und aktiver Tätigkeit. Es sind stilisierte prozedurale Modelle. Professionelles Rigging, natürliche Hände und ein realistischer Materialvergleich stehen aus. Die Schriften und Werkzeugbilder stammen aus dem vorhandenen Projekt. Lizenztexte liegen unter native/Licenses. Die Audioereignisse von FarmAudio verwenden einen eigenen Zufallsstrom und beeinflussen keine Erträge.

## Speicherformat und Migration

[ValleyStore](../../native/TalCore/ValleyStore.cs) nutzt unter Windows den eigenen Ordner `%APPDATA%\BloomAndProsper_Weitental\Welten`. Drei Plätze heißen Tal-1.bloomtal bis Tal-3.bloomtal. Der Umschlag BPTAL01 enthält eine Größenangabe, Brotli-komprimierte Daten und eine SHA-256-Prüfung. Das entpackte JSON ist auf 8 MiB begrenzt. Der Schnappschuss enthält den Weltzustand und die restlichen Wegpunkte. Vor der Übernahme werden unter anderem Verweise, Mengen und laufende Aufträge geprüft. Schreiben erfolgt über eine temporäre Datei und Umbenennung. Eine Sicherung bleibt zum Wiederherstellen verfügbar. Bestätigtes Löschen entfernt auch diese Sicherung.

Vor einer Migration alte Profile kopieren und den Original-Reader beibehalten. Erst nach Übereinstimmung von Geld, Qualität, Mengen, Eigentum und offenen Aufträgen eine getrennte Zieldatei anlegen. Ein unbekanntes Format darf nie durch einen neuen Spielstand überschrieben werden. Die Alpha-Migration bleibt ohne den Originalquellstand offen.
