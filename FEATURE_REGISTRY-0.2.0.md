# Anforderungsregister · Bloom & Prosper 0.2.0

Stand 13. Dezember 2026. **2.226 einzeln referenzierbare Einträge** aus dem [Grundauftrag](docs/ENTWICKLUNGSAUFTRAG.md) und der [Windows-Erweiterung](docs/ERWEITERUNG_WINDOWS.md). Die gleichlautende zweite Kopie der Erweiterung wird einmal gezählt. Alle 45 und 53 nummerierten Abschnitte sind erfasst.

## Leseschlüssel

- G benennt den ursprünglichen Auftrag, E die Erweiterung. Nach dem Abschnitt folgt die vierstellige Zeilennummer im unveränderten Quelldokument. Der Vorspann erhält 00, der abschließende Zieltext der Erweiterung 54.
- Eine Listenposition oder ein zusammenhängender Quellabsatz bildet einen Eintrag. Einleitende Zeilen stehen über der zugehörigen Tabelle. Überschriften geben den Kontext. Beispiele und wiederholte Vorgaben bleiben erkennbar. Die Zahl der Einträge ist keine Anzahl unterschiedlicher Spielfunktionen.
- Der Status bezieht sich auf den nativen Stand. Geplant bedeutet auch, dass eine weitergehende Anforderung noch keinen eigenständigen Nachweis hat. Teilweise implementiert bezeichnet einen begrenzten Anwendungsfall. Getestet gilt ausschließlich für den Umfang im [Testprotokoll](TESTING.md). Bei offenen Einträgen bezeichnet der Prüfbezug das künftige Prüffeld. K1 bis K11 sind Testgruppen. Szene bezeichnet den Linux-Lauf. Die Windows-Abnahme ist offen.
- Überarbeitungsbedarf bei G04 bezeichnet die durch E03 abgelöste Plattformwahl. Die [neue Reihenfolge](ROADMAP.md) hat Vorrang vor früheren Phasenangaben. Modulnamen für geplante Funktionen bezeichnen Zuständigkeiten im Entwurf.
- Änderungen an der Zuordnung erfolgen in [registry.py](native/Tools/registry.py). Die Quellen sind über Prüfsummen gebunden. Neue Aufträge separat hinzufügen, damit bestehende IDs stabil bleiben.

| Status | Einträge |
| --- | ---: |
| Geplant | 1363 |
| In Entwicklung | 4 |
| Teilweise implementiert | 423 |
| Implementiert | 277 |
| Getestet | 157 |
| Überarbeitungsbedarf | 2 |

## Teil I · Grundauftrag

### Vorspann


Der offizielle Arbeitstitel des Spiels lautet:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G00-0003 | **Bloom & Prosper – Deine Welt, dein Hof** | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G00-0005 | Priorisiere bei der Entwicklung Qualität, Stabilität, grafische Schönheit und funktionierende Spielmechaniken gegenüber einer möglichst schnellen Fertigstellung. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G00-0007 | Nutze den verfügbaren Denk- und Arbeitsaufwand für eine hochwertige technische Grundlage. Vermeide oberflächliche Implementierungen und provisorische Spielmechaniken. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G00-0009 | Alle beschriebenen Funktionen gehören verbindlich zum langfristigen Gesamtkonzept. Entwickle sie schrittweise und erhalte die bereits implementierten Funktionen bei sämtlichen Erweiterungen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G00-0011 | Die erste spielbare Version soll sich bereits wie ein eigenständiges, modernisiertes Alice Greenfingers anfühlen und nicht wie eine technische Demo. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G00-0013 | Beginne unmittelbar mit der tatsächlichen Entwicklung. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |

### G01 · Deine Rolle und dein Auftrag

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G01-0019 | Du übernimmst eigenständig die Rollen eines professionellen Game Designers, Softwarearchitekten, Spieleentwicklers, UI/UX-Designers, Wirtschaftssimulations-Experten, Grafikdesigners und Qualitätssicherers. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G01-0021 | Deine Aufgabe ist es, ein vollständiges, langfristig erweiterbares, tatsächlich spielbares Computerspiel zu entwickeln. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G01-0023 | Erstelle nicht nur ein Konzept, eine Beschreibung, eine statische Designstudie oder einen visuellen Prototyp. Programmiere das Spiel mit funktionierenden Mechaniken, Benutzeroberflächen, Grafiken, Spielständen und miteinander verbundenen Simulationssystemen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G01-0025 | Arbeite möglichst selbstständig. Triff sinnvolle technische und gestalterische Entscheidungen, sofern keine konkreten Vorgaben bestehen. Dokumentiere wichtige Entscheidungen und führe eine dauerhafte Entwicklungsübersicht. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

### G02 · Grundlegende Spielvision

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G02-0029 | Entwickle eine gemütliche, umfangreiche Farming-, Gartenbau-, Lebens- und Wirtschaftssimulation als unbegrenzte Sandbox. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

Die wichtigsten Inspirationen sind:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G02-0033 | Alice Greenfingers und Alice Greenfingers 2 für Grafik, Perspektive, Steuerung, Gartenarbeit und grundlegendes Spielgefühl. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G02-0034 | Stardew Valley für Atmosphäre, Dorfleben, Abwechslung und langfristige Motivation. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G02-0035 | Anspruchsvolle Wirtschaftssimulationen für Betriebsführung, Marktmechanismen, Logistik, Personalverwaltung und Unternehmensentwicklung. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G02-0037 | Das Spiel soll eine eigenständige Identität erhalten und keine bloße Kopie eines bestehenden Spiels sein. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

Der zentrale Grundsatz lautet:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G02-0041 | **Maximale spielerische Tiefe bei minimalem Spielzwang.** | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G02-0043 | Der Spieler soll selbst entscheiden, ob er einen kleinen gemütlichen Garten, einen botanischen Forschungsbetrieb, einen schönen Erlebnisbauernhof oder ein großes landwirtschaftliches Unternehmen betreiben möchte. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G02-0045 | Es gibt kein endgültiges Spielende, kein hartes Rundenlimit und keinen verpflichtenden Zeitdruck. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |

### G03 · Grafikstil – besonders wichtig

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G03-0049 | Die grafische Gestaltung soll sich sehr deutlich am ursprünglichen Alice Greenfingers orientieren, jedoch modernisiert werden. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |

Verwende einen eigenständigen, liebevoll gestalteten 2D-Grafikstil mit folgenden Eigenschaften:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G03-0053 | Leicht schräge Draufsicht wie bei Alice Greenfingers. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0054 | Freundliche, lebendige und natürliche Farben. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0055 | Handgezeichnet wirkende, detailreiche 2D-Sprites. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0056 | Gut erkennbare Pflanzen, Tiere, Gebäude, Werkzeuge und Gegenstände. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0057 | Runde, organische Formen. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0058 | Weiche Schatten. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0059 | Flüssige Animationen. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0060 | Sichtbare Wachstumsstadien der Pflanzen. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0061 | Harmonische Landschaftsgestaltung. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0062 | Moderne Beleuchtungs- und Wettereffekte. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0063 | Jahreszeitabhängige Landschaften. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0064 | Animierte Bäuerin und Mitarbeiter. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0065 | Animierte Tiere, Schmetterlinge, Bienen und Vögel. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0066 | Frei verschiebbare und zoombare Spielkamera. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0067 | Individuell gestaltbare Gebäude und Gärten. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |

Vermeide ausdrücklich:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G03-0071 | Grobe Pixelgrafik. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0072 | Minecraft-artige Grafik. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0073 | Fotorealistische 3D-Grafik. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0074 | Eine sterile Dashboard-Optik als Hauptspielansicht. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0075 | Eine ausschließlich aus Tabellen und Menüs bestehende Simulation. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0076 | Emojis als dauerhaften Ersatz für Spielgrafiken. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0077 | Farbige Rechtecke als endgültige Pflanzen-, Gebäude- oder Tiergrafiken. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0078 | Eine reine Karten- oder Textsimulation. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0080 | Die Hauptansicht muss eine echte, begehbare und interaktive Hoflandschaft sein. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| G03-0082 | Erstelle eigene grafische Assets oder verwende ausschließlich rechtlich geeignete Ressourcen. Kopiere keine Originalgrafiken aus Alice Greenfingers. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |

### G04 · Technische Anforderungen

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G04-0086 | Entwickle zunächst ein eigenständig lauffähiges, möglichst lokal nutzbares 2D-Browserspiel mit einer Architektur, die eine spätere Desktop-Version ermöglicht. | Überarbeitungsbedarf | Core und Client | Godot .NET | Ersetzt durch E03 |
| G04-0088 | Wähle geeignete Technologien selbstständig. Prüfe beispielsweise TypeScript, eine leistungsfähige 2D-Game-Engine wie Phaser oder eine vergleichbare Alternative. | Überarbeitungsbedarf | Core und Client | Godot .NET | Ersetzt durch E03 |

Wichtige Anforderungen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G04-0092 | Saubere, modulare Softwarearchitektur. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| G04-0093 | Trennung von Spielsimulation, Grafik, Benutzeroberfläche und Daten. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| G04-0094 | Datengetriebene Definitionen für Pflanzen, Tiere, Waren, Gebäude und Rezepte. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| G04-0095 | Zentrale Verwaltung der Spielmechaniken. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| G04-0096 | Erweiterbare Ereignis- und Auftragssysteme. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| G04-0097 | Zuverlässige Speicherung und Wiederherstellung sämtlicher Spielzustände. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| G04-0098 | Mehrere unabhängige Spielstände. | Getestet | Core und Client | Godot .NET | Build und Szene |
| G04-0099 | Automatische Speicherung. | Getestet | Core und Client | Godot .NET | Build und Szene |
| G04-0100 | Import und Export von Spielständen. | Getestet | Core und Client | Godot .NET | Build und Szene |
| G04-0101 | Versionierung und Migration älterer Spielstände. | Getestet | Core und Client | Godot .NET | Build und Szene |
| G04-0102 | Reproduzierbare Simulation durch kontrollierte Zufallsmechanismen. | Getestet | Core und Client | Godot .NET | Build und Szene |
| G04-0103 | Gute Performance auch bei großen Höfen. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| G04-0104 | Keine unnötigen externen Dienste oder kostenpflichtigen APIs. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| G04-0105 | Deutsche Benutzeroberfläche. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| G04-0106 | Architektur für spätere Mehrsprachigkeit. | In Entwicklung | Core und Client | Godot .NET | Build und Szene |
| G04-0107 | Unterstützung für unterschiedliche Bildschirmauflösungen. | In Entwicklung | Core und Client | Godot .NET | Build und Szene |
| G04-0108 | Maus- und Tastatursteuerung. | Getestet | Core und Client | Godot .NET | Build und Szene |
| G04-0109 | Fehlerbehandlung und automatisierte Tests. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| G04-0111 | Stelle den vollständigen Quellcode, alle benötigten Dateien und eine verständliche Startanleitung bereit. | Implementiert | Core und Client | Godot .NET | Build und Szene |

### G05 · Spielwelt und grundlegender Spielablauf

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G05-0115 | Der Spieler beginnt mit einer Bäuerin, einem kleinen Grundstück, einem einfachen Bauernhaus, grundlegenden Werkzeugen und einem überschaubaren Startkapital. | Implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0117 | Er kann sich frei auf dem Hof bewegen und direkt mit der Umgebung interagieren. | Teilweise implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |

Der grundlegende Spielkreislauf besteht aus:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G05-0121 | Hof planen und gestalten. | Implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0122 | Saatgut und Betriebsmittel erwerben. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0123 | Beete anlegen. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0124 | Pflanzen säen, gießen und pflegen. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0125 | Tiere versorgen. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0126 | Produkte ernten und einsammeln. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0127 | Waren lagern oder verarbeiten. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0128 | Produkte verkaufen. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0129 | Einnahmen investieren. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0130 | Den Tag freiwillig abschließen. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0131 | Tagesbilanz auswerten. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0132 | Den Hof nach eigenen Vorstellungen weiterentwickeln. | Implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G05-0134 | Alle Tätigkeiten sollen unmittelbar verständlich sein und visuelles Feedback liefern. | Teilweise implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |

### G06 · Zeitablauf und Tagesrhythmus

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G06-0138 | Der Spieler bestimmt selbst, wann ein Tag endet. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G06-0142 | Keinen verpflichtenden Tageswechsel. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G06-0143 | Keine erzwungene Schlafenszeit. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G06-0144 | Keine Bestrafung für langes Planen. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G06-0145 | Pausierbaren Simulationsablauf. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G06-0146 | Einstellbare Spielgeschwindigkeit. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G06-0147 | Optionalen automatischen Tageswechsel. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G06-0148 | Überspringen mehrerer Tage bei sichergestellter Hofversorgung. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G06-0149 | Morgen-, Mittags-, Abend- und Nachtatmosphäre. | Teilweise implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G06-0150 | Jahreszeiten und einen vollständigen Jahreskalender. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G06-0151 | Einstellbare Jahreszeitenlängen. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G06-0153 | Wesentliche biologische und wirtschaftliche Prozesse werden kontrolliert beim Tageswechsel oder anhand klar definierter Simulationsschritte berechnet. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G06-0155 | Verhindere, dass Spieler durch unbegrenzte Tagesdauer beliebig viele zeitabhängige Produktionszyklen auslösen und damit die Wirtschaft unbeabsichtigt aushebeln. | Getestet | Cultivation | Kalender und Wetter | K4 und Vergleich |

### G07 · Ackerbau und Gartenbau


Implementiere ein vollständiges Anbausystem mit:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G07-0161 | Boden umgraben. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0162 | Beete anlegen. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0163 | Saatgut säen. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0164 | Pflanzen gießen. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0165 | Düngen. | Implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0166 | Unkraut entfernen. | Implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0167 | Pflanzen pflegen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0168 | Ernten. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0169 | Mehrfachernten. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0170 | Nachwachsenden Pflanzen. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0171 | Saisonalen und mehrjährigen Pflanzen. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0172 | Obstbäumen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0173 | Beerensträuchern. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0174 | Kräutern. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0175 | Heilpflanzen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0176 | Schnittblumen. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0177 | Zierpflanzen. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0178 | Exotischen Pflanzen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0179 | Pilzzucht. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0180 | Wasserpflanzen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0181 | Nutzpflanzen. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0182 | Baumschulen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |

Unterschiedliche Anbauformen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G07-0186 | Klassische Beete. | Implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0187 | Diagonale Beete. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G07-0188 | Hochbeete. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0189 | Pflanzkübel. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0190 | Frühbeete. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0191 | Rankgitter. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0192 | Spalierobst. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0193 | Vertikale Gärten. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0194 | Gewächshäuser. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0195 | Obstwiesen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0196 | Weideland. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G07-0198 | Jede Pflanzenart erhält eigene Eigenschaften, Wachstumsstadien, Wachstumsdauer, Wasserbedarf, Nährstoffbedarf, Erntemengen, Saisonbedingungen, Qualitätsparameter und Marktwerte. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |

### G08 · Botanik, Pflanzenzucht und Genetik

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G08-0202 | Die Botanik soll ein wesentliches Alleinstellungsmerkmal des Spiels werden. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G08-0206 | Deutsche und lateinische Pflanzennamen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0207 | Botanik-Almanach. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0208 | Herbarium. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0209 | Saatgut-Almanach. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0210 | Pflanzenfamilien. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0211 | Unterschiedliche Sorten derselben Pflanzenart. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0212 | Historische Landsorten. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0213 | Seltene Pflanzensorten. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0214 | Saatgutgewinnung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0215 | Eigene Saatgutbank. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0216 | Kontrollierte Bestäubung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0217 | Kreuzungen kompatibler Pflanzen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0218 | Genetische Merkmale. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0219 | Vererbung über mehrere Generationen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0220 | Sortenstammbäume. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0221 | Obstbaumveredelung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0222 | Eigene Sortennamen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0223 | Verkauf selbst gezüchteter Sorten. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0224 | Botanische Forschungsaufträge. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |

Mögliche vererbbare Eigenschaften:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G08-0228 | Ertrag. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0229 | Geschmack. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0230 | Aroma. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0231 | Farbe. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0232 | Größe. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0233 | Haltbarkeit. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0234 | Wachstumsgeschwindigkeit. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0235 | Krankheitsresistenz. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0236 | Kälteresistenz. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0237 | Hitzeresistenz. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0238 | Wasserbedarf. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0239 | Nährstoffbedarf. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0240 | Marktwert. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G08-0242 | Verwende eine nachvollziehbare, spielerisch vereinfachte Genetik mit plausiblen botanischen Grundlagen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |

### G09 · Boden, Fruchtfolge und Mikroklima

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G09-0246 | Jedes Beet beziehungsweise jeder relevante Bodenbereich besitzt individuelle Eigenschaften. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |

Berücksichtige:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G09-0250 | Bodenfruchtbarkeit. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G09-0251 | Bodenart. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G09-0252 | Feuchtigkeit. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G09-0253 | Humusgehalt. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G09-0254 | pH-Wert. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G09-0255 | Stickstoff. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G09-0256 | Phosphor. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G09-0257 | Kalium. | Getestet | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G09-0258 | Sonneneinstrahlung. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G09-0259 | Schatten. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G09-0260 | Drainage. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G09-0261 | Bodenverdichtung. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G09-0262 | Bodenerschöpfung. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G09-0263 | Fruchtfolge. | Implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G09-0264 | Mischkulturen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G09-0265 | Gründüngung. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| G09-0266 | Brache. | Implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G09-0267 | Kompost. | Implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G09-0268 | Organische Dünger. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G09-0270 | Entwickle verständliche Bodenanalysen und grafische Übersichtskarten. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| G09-0272 | Im einfachen Modus sollen zusammengefasste Bodenwerte ausreichen. Im Expertenmodus können sämtliche Einzelwerte untersucht und beeinflusst werden. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |

### G10 · Ökosystem und Biodiversität


Entwickle ein dynamisches Hofökosystem mit:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G10-0278 | Bienen. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0279 | Hummeln. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0280 | Schmetterlingen. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0281 | Marienkäfern. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0282 | Vögeln. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0283 | Regenwürmern. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0284 | Fröschen. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0285 | Libellen. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0286 | Wildtieren. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0287 | Natürlichen Schädlingen. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G10-0291 | Bienenstöcke und Honigproduktion. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0292 | Blühstreifen. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0293 | Bestäubungsradien. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0294 | Mischkultur-Boni. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0295 | Hecken. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0296 | Nistkästen. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0297 | Insektenhotels. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0298 | Teiche. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0299 | Feuchtbiotope. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0300 | Wildblumenwiesen. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0301 | Natürliche Schädlingsbekämpfung. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0302 | Biodiversitätsbewertung. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0303 | Umwelt- und Nachhaltigkeitsbewertung. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0304 | Freiwillige Bio- und Nachhaltigkeitszertifizierungen. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |
| G10-0306 | Naturnahe Gestaltung soll sowohl ästhetische als auch praktische Vorteile bieten. | Geplant | Ökologie | Boden und Klima | Offen · Kreislauf prüfen |

### G11 · Landschaftsbau und kreative Hofgestaltung

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G11-0310 | Der Spieler soll seinen Hof möglichst frei gestalten können. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G11-0314 | Frei platzierbare Beete. | Implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0315 | Diagonale Ausrichtung von Beeten und Wegen. | Implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0316 | Unterschiedliche Objektrotationen. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0317 | Wege aus verschiedenen Materialien. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0318 | Zäune und Tore. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0319 | Hecken. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0320 | Mauern. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0321 | Brunnen. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0322 | Teiche. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0323 | Wasserläufe. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0324 | Brücken. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0325 | Stege. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0326 | Terrassen. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0327 | Pavillons. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0328 | Pergolen. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0329 | Gartenmöbel. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0330 | Sitzbänke. | Implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0331 | Gartenlaternen. | Implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0332 | Blumenarrangements. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0333 | Saisonale Dekorationen. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0334 | Eigene Gartenschilder. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0335 | Geländeänderungen, soweit technisch sinnvoll. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0336 | Kopieren und Verschieben kompletter Gartenbereiche. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0337 | Speicherung eigener Gestaltungsvorlagen. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| G11-0339 | Erstelle einen komfortablen Baumodus mit Platzierungsvorschau, Kostenanzeige, Kollisionsprüfung und Rückgängig-Funktion. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| G11-0341 | Die Landschaftsgestaltung beeinflusst Hofprestige, Beliebtheit, Tourismus, Biodiversität und Erholung. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |

### G12 · Tierhaltung und Tierzucht


Implementiere unterschiedliche Tierarten:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G12-0347 | Hühner. | Teilweise implementiert | Tierhaltung | Futter und Inventar | K9 und Tierzustand |
| G12-0348 | Kühe. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0349 | Schafe. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0350 | Ziegen. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0351 | Enten. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0352 | Gänse. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0353 | Kaninchen. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0354 | Alpakas. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0355 | Pferde. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0356 | Esel. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0357 | Hunde. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0358 | Katzen. | Teilweise implementiert | Tierhaltung | Futter und Inventar | K9 und Tierzustand |
| G12-0359 | Bienen und Hummeln. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |

Jedes größere Tier besitzt individuelle Eigenschaften:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G12-0363 | Name. | Teilweise implementiert | Tierhaltung | Futter und Inventar | K9 und Tierzustand |
| G12-0364 | Rasse. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0365 | Alter. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0366 | Geschlecht. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0367 | Gesundheit. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0368 | Wohlbefinden. | Teilweise implementiert | Tierhaltung | Futter und Inventar | K9 und Tierzustand |
| G12-0369 | Hunger. | Teilweise implementiert | Tierhaltung | Futter und Inventar | K9 und Tierzustand |
| G12-0370 | Durst. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0371 | Sauberkeit. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0372 | Charakter. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0373 | Genetische Merkmale. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0374 | Abstammung. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0375 | Produktivität. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0376 | Futterverwertung. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0377 | Produktqualität. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0379 | Implementiere Tierzucht, Tierstammbäume, seltene Rassen, Erhaltungszucht, tiergerechte Stallungen, Weideflächen und unterschiedliche Futtermischungen. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G12-0381 | Tierverluste durch Alter und schwere Krankheiten sollen deaktivierbar sein. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |

### G13 · Futterwirtschaft und Kreislaufwirtschaft

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G13-0385 | Ermögliche den Anbau und die Verarbeitung eigener Futtermittel. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |

Dazu gehören:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G13-0389 | Getreide. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G13-0390 | Klee. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G13-0391 | Futterrüben. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G13-0392 | Heu. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G13-0393 | Silage. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G13-0394 | Individuelle Futtermischungen. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G13-0395 | Futtermühlen. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G13-0396 | Futtersilos. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G13-0397 | Futterlager. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G13-0399 | Verbinde Pflanzenanbau, Tierhaltung, Verarbeitung und Kompostwirtschaft zu einem zusammenhängenden Wirtschaftskreislauf. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G13-0401 | Mist, Pflanzenreste und geeignete Nebenprodukte können wiederverwertet werden. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| G13-0403 | Ermögliche später auch Solarenergie, Regenwassernutzung und weitere nachhaltige Energie- und Versorgungssysteme. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |

### G14 · Bewässerung und Infrastruktur


Implementiere verschiedene Entwicklungsstufen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G14-0409 | Einfache Gießkanne. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0410 | Verbesserte Gießkannen. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0411 | Brunnen. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0412 | Regentonnen. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0413 | Wasserspeicher. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0414 | Wasserleitungen. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0415 | Pumpen. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0416 | Bewässerungsschläuche. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0417 | Sprinkleranlagen. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0418 | Automatische Bewässerung. | Implementiert | Bewässerung | Karte und Wasser | K4 und Regner |
| G14-0419 | Gewächshausbewässerung. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0420 | Drainagesysteme. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0422 | Berücksichtige Wasserverbrauch, Wasserreserven, Wetter und Bewässerungsreichweiten. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |
| G14-0424 | Automatisierung soll insbesondere bei größeren Höfen Routinearbeiten reduzieren. | Geplant | Bewässerung | Karte und Wasser | Offen · K4 und Regner |

### G15 · Waren, Qualität und Frische


Jede Ware besitzt relevante Eigenschaften:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G15-0430 | Warenart. | Implementiert | Lager und Logistik | Mengen und Wege | K3 und Transport |
| G15-0431 | Menge. | Getestet | Lager und Logistik | Mengen und Wege | K3 und Transport |
| G15-0432 | Gewicht beziehungsweise Lagerbedarf. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G15-0433 | Produktionsdatum. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G15-0434 | Qualität. | Getestet | Lager und Logistik | Mengen und Wege | K3 und Transport |
| G15-0435 | Frische. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G15-0436 | Haltbarkeit. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G15-0437 | Herkunft. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G15-0438 | Herstellungsverfahren. | Teilweise implementiert | Lager und Logistik | Mengen und Wege | K3 und Transport |
| G15-0439 | Marktwert. | Implementiert | Lager und Logistik | Mengen und Wege | K3 und Transport |
| G15-0440 | Produktionskosten. | Teilweise implementiert | Lager und Logistik | Mengen und Wege | K3 und Transport |
| G15-0441 | Lageranforderungen. | Teilweise implementiert | Lager und Logistik | Mengen und Wege | K3 und Transport |
| G15-0443 | Verwende mehrere Qualitätsstufen, beispielsweise C, B, A und Premium. | Implementiert | Lager und Logistik | Mengen und Wege | K3 und Transport |
| G15-0445 | Qualität entsteht durch gute Pflege, hochwertige Ausgangsmaterialien, Erfahrung, geeignete Lagerung und effiziente Verarbeitung. | Teilweise implementiert | Lager und Logistik | Mengen und Wege | K3 und Transport |
| G15-0447 | Verderb und Qualitätsverlust müssen konfigurierbar sein. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |

### G16 · Lagerung und Logistik


Implementiere spezialisierte Lager:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G16-0453 | Trockenlager. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0454 | Scheunenlager. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0455 | Kühlkammer. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0456 | Tiefkühllager. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0457 | Futterlager. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0458 | Düngerlager. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0459 | Saatgutlager. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0460 | Silos. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0461 | Reifekeller. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0462 | Werkzeuglager. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0463 | Versandlager. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0465 | Jedes Lager besitzt eigene Kapazitäten und gegebenenfalls geeignete Lagerbedingungen. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G16-0469 | Lagerbestände. | Implementiert | Lager und Logistik | Mengen und Wege | K3 und Transport |
| G16-0470 | Lagerauslastung. | Implementiert | Lager und Logistik | Mengen und Wege | K3 und Transport |
| G16-0471 | Mindestbestände. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0472 | Automatische Nachbestellung. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0473 | Chargenverwaltung. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0474 | Frischeverwaltung. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0475 | Warenreservierung für Aufträge. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0476 | Transportwege. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0477 | Schubkarren. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0478 | Handkarren. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0479 | Transportfahrzeuge. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0480 | Automatisierte Lagerlogistik. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0481 | Verständliche Kapazitätswarnungen. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| G16-0483 | Die Logistik soll wirtschaftlich relevant, aber komfortabel bedienbar sein. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |

### G17 · Dynamische Wirtschaftssimulation

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G17-0487 | Entwickle ein tatsächlich zusammenhängendes Angebot-Nachfrage-Modell. | Teilweise implementiert | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |

Preise werden beeinflusst durch:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G17-0491 | Verfügbares Angebot. | Teilweise implementiert | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |
| G17-0492 | Kundennachfrage. | Teilweise implementiert | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |
| G17-0493 | Marktübersättigung. | Getestet | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |
| G17-0494 | Jahreszeiten. | Getestet | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |
| G17-0495 | Wetter. | Getestet | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |
| G17-0496 | Qualität. | Getestet | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |
| G17-0497 | Frische. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0498 | Seltenheit. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0499 | Region. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0500 | Konkurrenz. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0501 | Veranstaltungen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0502 | Wirtschaftliche Entwicklungen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0503 | Kaufkraft. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0504 | Hofbekanntheit. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0506 | Simuliere Konkurrenzhöfe und lokale Gewerbebetriebe als eigenständige Marktteilnehmer. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G17-0510 | Historische Marktpreise. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0511 | Preisdiagramme. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0512 | Trendpfeile. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0513 | Marktprognosen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0514 | Preisverhandlungen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0515 | Auktionen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0516 | Mengenrabatte. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0517 | Großhandel. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0518 | Langfristige Abnahmeverträge. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0519 | Unterschiedliche Kundengruppen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0520 | Regionale Preisunterschiede. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0521 | Unterschiedliche Absatzmärkte. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0523 | Preise dürfen nicht ausschließlich zufällig schwanken. Wirtschaftliche Entwicklungen müssen nachvollziehbare Ursachen besitzen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G17-0525 | Verhindere unbegrenzte Gewinne durch einfache Handels- oder Produktionsschleifen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |

### G18 · Verkaufswege


Implementiere verschiedene Absatzkanäle:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G18-0531 | Versandkiste. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0532 | Dorfmarkt. | Getestet | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |
| G18-0533 | Stadtmarkt. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0534 | Wochenmarkt. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0535 | Eigener Hofladen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0536 | Selbstbedienungsstand. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0537 | Stammkundschaft. | Teilweise implementiert | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |
| G18-0538 | Direktverkauf. | Teilweise implementiert | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |
| G18-0539 | Restaurants. | Teilweise implementiert | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |
| G18-0540 | Hotels. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0541 | Floristen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0542 | Bäckereien. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0543 | Feinkosthändler. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0544 | Botanischer Fachhandel. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0545 | Großhandel. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0546 | Versandhandel. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0547 | Überregionale Märkte. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0548 | Export. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0549 | Auktionen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0550 | Lieferverträge. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0551 | Schwarzes Brett. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| G18-0553 | Jeder Absatzkanal besitzt eigene Vor- und Nachteile hinsichtlich Verkaufspreisen, Absatzmengen, Transportkosten, Arbeitsaufwand und Qualitätsanforderungen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |

### G19 · Produktionsketten und Wertschöpfung

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G19-0557 | Implementiere eine umfangreiche Weiterverarbeitung. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |

Beispiele:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G19-0561 | Milch zu Butter, Joghurt und Käse. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0562 | Obst zu Saft, Marmelade, Sirup und Essig. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0563 | Getreide zu Mehl, Brot und Backwaren. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0564 | Kräuter zu Tee, Gewürzen und Pflegeprodukten. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0565 | Wolle zu Garn, Kleidung und Textilien. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0566 | Blumen zu Sträußen und Kränzen. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0567 | Bienenwachs zu Kerzen. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0568 | Sonnenblumen zu Speiseöl. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0569 | Lavendel zu Duftöl und Seife. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0570 | Gemüse zu Konserven, Soßen und Chutneys. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0571 | Pilze zu getrockneten Spezialitäten. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0572 | Holz zu Möbeln und Dekoration. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |

Produktionsstätten besitzen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G19-0576 | Kapazität. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0577 | Verarbeitungsdauer. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0578 | Rezepte. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0579 | Rohstoffbedarf. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0580 | Personalbedarf. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0581 | Energiebedarf. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0582 | Produktionskosten. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0583 | Wartungsbedarf. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0584 | Ausbaustufen. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G19-0585 | Qualitätsboni. | Teilweise implementiert | Produktion | Rezepte und Waren | K2 und K3 |
| G19-0587 | Implementiere Produktionswarteschlangen, automatische Aufträge und optional komplexere Produktionsplanung. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |

### G20 · Eigene Produktrezepte und Hofmarke

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G20-0591 | Ermögliche individuelle Produktentwicklung. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |

Der Spieler kann:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G20-0595 | Zutaten kombinieren. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G20-0596 | Eigene Rezepte entwickeln. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G20-0597 | Produkte benennen. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G20-0598 | Verpackungen auswählen. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G20-0599 | Etiketten gestalten. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G20-0600 | Einen Hofnamen festlegen. | Implementiert | Produktion | Rezepte und Waren | K2 und K3 |
| G20-0601 | Ein Hoflogo erstellen beziehungsweise aus Vorlagen zusammenstellen. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G20-0602 | Eigene Produktlinien aufbauen. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G20-0603 | Geschenkpakete zusammenstellen. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G20-0604 | Premiumprodukte entwickeln. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G20-0605 | Rezepturen im Almanach sammeln. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G20-0606 | Werbung schalten. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| G20-0608 | Kundengeschmack, Qualität, Herstellungskosten, Bekanntheit und Verpackung beeinflussen die Erfolgsaussichten. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |

### G21 · Bäuerin und persönliche Entwicklung


Die Bäuerin besitzt vier zentrale Werte:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G21-0614 | **Gesundheit:** Wird durch Arbeit, Wetter, Krankheiten, Erholung, Ernährung und Lebensqualität beeinflusst. | Teilweise implementiert | Hof und Bäuerin | Arbeitsregeln | K6 und Szene |
| G21-0616 | **Beliebtheit:** Wird durch Beziehungen, Hofgestaltung, faire Löhne, erfüllte Aufträge und Veranstaltungen beeinflusst. | Teilweise implementiert | Hof und Bäuerin | Arbeitsregeln | K6 und Szene |
| G21-0618 | **Wissen:** Wächst durch praktische Erfahrung, Forschung, Lesen, Entdeckungen und Fortbildungen. | Teilweise implementiert | Hof und Bäuerin | Arbeitsregeln | K6 und Szene |
| G21-0620 | **Wohlstand:** Entwickelt sich durch Kapital, Sachwerte, Einkommen, Investitionen und wirtschaftlichen Erfolg. | Teilweise implementiert | Hof und Bäuerin | Arbeitsregeln | K6 und Szene |

Ergänze Fachkompetenzen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G21-0624 | Gartenbau. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0625 | Botanik. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0626 | Pflanzenzucht. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0627 | Tierhaltung. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0628 | Tierzucht. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0629 | Handwerk. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0630 | Kochen. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0631 | Verarbeitung. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0632 | Handel. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0633 | Verhandlung. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0634 | Unternehmensführung. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0635 | Personalführung. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0636 | Landschaftsgestaltung. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0637 | Forschung. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G21-0639 | Alle Fähigkeiten können langfristig erlernt werden. Es gibt keine dauerhaft ausschließenden Talententscheidungen. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |

### G22 · Bauernhaus, Freizeit und Lebensqualität

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G22-0643 | Implementiere ein individuell gestaltbares Bauernhaus. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |

Mögliche Inhalte:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G22-0647 | Möbel. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0648 | Tapeten. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0649 | Bodenbeläge. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0650 | Zimmerpflanzen. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0651 | Küche. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0652 | Schlafzimmer. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0653 | Bibliothek. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0654 | Arbeitszimmer. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0655 | Kleiderschrank. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0656 | Haustiere. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0657 | Hausausbau. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0658 | Gartenbereiche zur Erholung. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |

Freizeitaktivitäten:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G22-0662 | Kochen. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0663 | Lesen. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0664 | Angeln. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0665 | Malen. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0666 | Blumenbinden. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0667 | Spaziergänge. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0668 | Gartenpflege. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0669 | Fotografieren. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0670 | Sammeln. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G22-0672 | Freizeit und Lebensqualität sollen spielerische Vorteile bieten, ohne verpflichtend zu werden. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |

### G23 · Werkzeuge und Maschinen


Implementiere unterschiedliche Werkzeuge und Entwicklungsstufen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G23-0678 | Spaten. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0679 | Hacke. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0680 | Gießkanne. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0681 | Sense. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0682 | Schere. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0683 | Rechen. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0684 | Schaufel. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0685 | Erntewerkzeuge. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0686 | Schubkarre. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0687 | Transportkarren. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0688 | Kleine landwirtschaftliche Maschinen. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0689 | Größere Maschinen für professionelle Betriebe. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0691 | Verbesserungen erhöhen Reichweite, Effizienz, Transportkapazität oder Arbeitsgeschwindigkeit und reduzieren Kraftaufwand. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| G23-0693 | Werkzeugverschleiß und Wartung sind optional. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |

### G24 · Mitarbeiter und Personalmanagement


Implementiere unterschiedliche Mitarbeiter:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G24-0699 | Tagelöhner. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0700 | Gartenarbeiter. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0701 | Feldarbeiter. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0702 | Tierpfleger. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0703 | Lagerarbeiter. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0704 | Produktionsmitarbeiter. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0705 | Verkäufer. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0706 | Lieferfahrer. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0707 | Botaniker. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0708 | Forscher. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0709 | Handwerker. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0710 | Vorarbeiter. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0711 | Betriebsleiter. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |

Mitarbeiter besitzen individuelle Eigenschaften:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G24-0715 | Name. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0716 | Fähigkeiten. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0717 | Erfahrung. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0718 | Arbeitstempo. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0719 | Lohn. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0720 | Motivation. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0721 | Zufriedenheit. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0722 | Arbeitsmoral. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0723 | Spezialisierungen. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0724 | Persönliche Vorlieben. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G24-0728 | Einstellung und Entlassung. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0729 | Teilzeit. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0730 | Saisonarbeit. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0731 | Ausbildung. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0732 | Fortbildung. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0733 | Lohnverhandlungen. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0734 | Prämien. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0735 | Arbeitskleidung. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0736 | Pausenräume. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0737 | Mitarbeiterunterkünfte. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0738 | Arbeitsaufträge. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0739 | Prioritäten. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0740 | Wiederkehrende Aufgaben. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0741 | Arbeitsbereiche. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0742 | Automatische Teamorganisation. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |
| G24-0744 | Mitarbeiter sollen ihre Arbeiten sichtbar auf dem Hof durchführen, soweit technisch sinnvoll. | Geplant | Personal | Wege und Finanzen | Offen · Schichtablauf |

### G25 · Gebäude und Betriebsausbau


Implementiere unterschiedliche Gebäudetypen und mehrere Ausbaustufen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G25-0750 | Bauernhaus. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0751 | Scheune. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0752 | Kühlhaus. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0753 | Hühnerstall. | Teilweise implementiert | Regionen | Karte und Eigentum | Kartenwechsel |
| G25-0754 | Kuhstall. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0755 | Schafstall. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0756 | Weitere Tierställe. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0757 | Gewächshaus. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0758 | Hofladen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0759 | Hofcafé. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0760 | Werkstatt. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0761 | Futtermühle. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0762 | Getreidemühle. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0763 | Käserei. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0764 | Mosterei. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0765 | Bäckerei. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0766 | Einkochküche. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0767 | Floristikwerkstatt. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0768 | Spinnerei. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0769 | Destillerie. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0770 | Trocknungsanlage. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0771 | Ölpresse. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0772 | Forschungslabor. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0773 | Saatgutbank. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0774 | Logistikzentrum. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0775 | Ferienwohnungen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0776 | Mitarbeitergebäude. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0778 | Gebäude sollen funktional und optisch erweiterbar sein. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G25-0780 | Ergänze optionale Gebäudemodule wie Solaranlagen, Wassertanks, zusätzliche Lagerflächen, Kühltechnik, Heizungen, Laderampen und unterschiedliche Fassaden. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |

### G26 · Finanzen und Unternehmensführung

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G26-0784 | Implementiere eine umfassende, aber verständliche Betriebswirtschaft. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |

Dazu gehören:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G26-0788 | Einnahmen und Ausgaben. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0789 | Tagesgewinn. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0790 | Liquidität. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0791 | Vermögen. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0792 | Verbindlichkeiten. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0793 | Eigenkapital. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0794 | Produktionskosten. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0795 | Stückkosten. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0796 | Deckungsbeiträge. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0797 | Rentabilität. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0798 | Kostenstellen. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0799 | Fixkosten. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0800 | Variable Kosten. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0801 | Löhne. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0802 | Steuern. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0803 | Gebäudeunterhalt. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0804 | Kredite. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0805 | Zinsen. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0806 | Tilgung. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0807 | Leasing. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0808 | Versicherungen. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0809 | Förderprogramme. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0810 | Grundstückskauf. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0811 | Grundstückspacht. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0812 | Gebrauchtmarkt. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0813 | Investitionsplanung. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0814 | Jahresabschlüsse. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0816 | Komplexe Finanzinformationen werden in optionalen Expertenansichten dargestellt. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0818 | Der Spieler darf auch ohne detailliertes Finanzwissen erfolgreich spielen können. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G26-0820 | Vermeide endgültige Game-over-Zustände. Entwickle bei finanziellen Schwierigkeiten faire Sanierungs- und Erholungsmöglichkeiten. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |

### G27 · Dorfleben und Beziehungen

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G27-0824 | Entwickle ein lebendiges Dorf mit eigenständigen Bewohnern und Gewerbebetrieben. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |

Dorfbewohner besitzen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G27-0828 | Namen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0829 | Berufe. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0830 | Persönlichkeit. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0831 | Vorlieben. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0832 | Beziehungen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0833 | Bedürfnisse. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0834 | Individuelle Aufträge. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G27-0838 | Freundschaften. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0839 | Geschenke. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0840 | Nachbarschaftshilfe. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0841 | Saatguttausch. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0842 | Werkzeugverleih. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0843 | Dorfgeschäfte. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0844 | Restaurants. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0845 | Hotels. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0846 | Bäckereien. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0847 | Floristen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0848 | Molkereien. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0849 | Landwirtschaftsgenossenschaften. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0850 | Konkurrenzhöfe. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0851 | Kooperationen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0852 | Gemeinsame Projekte. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0854 | Das Dorf entwickelt sich über mehrere Spieljahre weiter. Neue Bewohner und Unternehmen können hinzukommen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G27-0856 | Der Spieler kann freiwillig zur Dorfentwicklung beitragen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |

### G28 · Tourismus und Erlebnisbauernhof


Ermögliche alternative Einnahmequellen durch:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G28-0862 | Hofbesucher. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0863 | Hofcafé. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0864 | Ferienwohnungen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0865 | Hofführungen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0866 | Selbstpflückfelder. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0867 | Botanische Schaugärten. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0868 | Tierbegegnungen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0869 | Workshops. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0870 | Gartenführungen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0871 | Saisonale Hoffeste. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0872 | Kleine Ausstellungen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0873 | Landwirtschaftsmuseum. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0874 | Naturerlebnisbereiche. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0876 | Besucherzufriedenheit hängt von Hofgestaltung, Sauberkeit, Atmosphäre, Service, Preisgestaltung und Produktqualität ab. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| G28-0878 | Auch ein kleiner, besonders schön gestalteter Hof soll wirtschaftlich erfolgreich sein können. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |

### G29 · Wetter und Jahreszeiten

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G29-0882 | Implementiere vier atmosphärisch unterschiedliche Jahreszeiten. | Teilweise implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |

Wetterarten:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G29-0886 | Sonnenschein. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G29-0887 | Bewölkung. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G29-0888 | Landregen. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G29-0889 | Starker Regen. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G29-0890 | Gewitter. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G29-0891 | Wind. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G29-0892 | Nebel. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G29-0893 | Hitze. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G29-0894 | Dürre. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G29-0895 | Frühfrost. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G29-0896 | Schnee. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |

Wetter beeinflusst:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G29-0900 | Wachstum. | Teilweise implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G29-0901 | Wasserbedarf. | Teilweise implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G29-0902 | Bodenfeuchtigkeit. | Teilweise implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G29-0903 | Erntequalität. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G29-0904 | Tierwohl. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G29-0905 | Gesundheit. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G29-0906 | Marktpreise. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| G29-0907 | Besucherverhalten. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G29-0909 | Extreme Wetterfolgen sollen deaktivierbar oder abschwächbar sein. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| G29-0911 | Auch der Winter muss durch Gewächshausanbau, Forschung, Handwerk, Verarbeitung und Planung abwechslungsreich bleiben. | Teilweise implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |

### G30 · Veranstaltungen, Zufallsereignisse und Aufträge


Implementiere abwechslungsreiche Ereignisse:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G30-0917 | Erntedankfest. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0918 | Gartenwettbewerbe. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0919 | Tierschauen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0920 | Blumenwettbewerbe. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0921 | Honigfest. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0922 | Saatguttauschbörsen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0923 | Wintermarkt. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0924 | Handwerksmesse. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0925 | Auktionen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0926 | Seltene Besucher. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0927 | Botanische Entdeckungen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0928 | Besondere Kundenanfragen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0929 | Wirtschaftliche Entwicklungen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0930 | Pflanzenkrankheiten. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0931 | Tierkrankheiten. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0932 | Förderprogramme. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0933 | Sonderangebote. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0935 | Entwickle kleine und große Aufträge mit unterschiedlichen Auftraggebern. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0937 | Aufträge können mehrere Schritte umfassen und besondere Belohnungen freischalten. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| G30-0939 | Veranstaltungen und Aufträge bleiben freiwillig. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |

### G31 · Forschung und Innovation


Implementiere langfristige Forschungsprojekte in folgenden Bereichen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G31-0945 | Pflanzenzucht. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0946 | Tierzucht. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0947 | Botanik. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0948 | Bodenverbesserung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0949 | Dünger. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0950 | Futtermischungen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0951 | Schädlingsbekämpfung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0952 | Bewässerung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0953 | Lagerhaltung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0954 | Haltbarkeit. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0955 | Lebensmittelverarbeitung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0956 | Energieversorgung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0957 | Automatisierung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0958 | Nachhaltigkeit. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0960 | Forschung kostet Zeit und Ressourcen und schaltet nachvollziehbare Verbesserungen frei. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| G31-0962 | Vermeide starre Forschungswege, die bestimmte Spielstile erzwingen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |

### G32 · Erkundung und Sammeln


Ergänze erkundbare Gebiete:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G32-0968 | Wälder. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0969 | Wiesen. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0970 | Seen. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0971 | Flüsse. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0972 | Alte Obstgärten. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0973 | Verlassene Gewächshäuser. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0974 | Historische Hofanlagen. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0975 | Naturreservate. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |

Mögliche Entdeckungen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G32-0979 | Wildkräuter. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0980 | Pilze. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0981 | Beeren. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0982 | Seltene Pflanzen. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0983 | Historische Saatgutsorten. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0984 | Alte Werkzeuge. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0985 | Rezepte. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0986 | Baupläne. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0987 | Sammlerstücke. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| G32-0989 | Implementiere Sammlungen, freiwillige Sammelbündel und Restaurierungsprojekte. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |

### G33 · Grundstücke, Regionen und Expansion

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G33-0993 | Ermögliche schrittweise Erweiterung des Hofes durch neue Parzellen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G33-0995 | Unterschiedliche Grundstückstypen besitzen individuelle Eigenschaften. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |

Später können weitere Standorte in unterschiedlichen Klimaregionen hinzukommen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G33-0999 | Fruchtbares Tal. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G33-1000 | Bergland. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G33-1001 | Seenlandschaft. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G33-1002 | Küstenregion. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G33-1003 | Mediterrane Region. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G33-1004 | Waldregion. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G33-1005 | Moorlandschaft. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G33-1007 | Weitere Standorte können durch Betriebsleiter organisiert werden. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| G33-1009 | Mehrere Standorte sind freiwillig und keine Voraussetzung für langfristigen Spielfortschritt. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |

### G34 · Betriebsplanung und Automatisierung


Entwickle komfortable Systeme für große Höfe:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G34-1015 | Anbauplaner. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1016 | Jahresplanung. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1017 | Fruchtfolgeplanung. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G34-1018 | Arbeitsplanung. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1019 | Produktionsplanung. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1020 | Wiederkehrende Aufgaben. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1021 | Automatische Bewässerung. | Implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G34-1022 | Automatische Nachsaat. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1023 | Automatische Ernte. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1024 | Automatische Fütterung. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1025 | Automatische Lagerverwaltung. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1026 | Automatische Nachbestellung. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1027 | Automatische Verkaufsregeln. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1028 | Mindestverkaufspreise. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1029 | Prioritätensysteme. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1030 | Betriebsbereiche. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1031 | Vorarbeiter. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1032 | Betriebsleiter. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G34-1034 | Automatisierung soll schrittweise verfügbar werden und Routinearbeit reduzieren, ohne die manuelle Gartenarbeit abzuschaffen. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |

### G35 · Spieloberfläche und Bedienung

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G35-1038 | Gestalte eine moderne, übersichtliche, freundliche Benutzeroberfläche, die sich harmonisch in den Alice-Greenfingers-inspirierten Grafikstil einfügt. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |

Die Hauptansicht enthält:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G35-1042 | Interaktive Hoflandschaft. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1043 | Bäuerin. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1044 | Werkzeugleiste. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1045 | Geldanzeige. | Implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1046 | Tages- und Jahreszeitenanzeige. | Implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1047 | Wetteranzeige. | Implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1048 | Gesundheitsanzeige. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1049 | Benachrichtigungen. | Implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1050 | Zugriff auf wichtige Menüs. | Implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1051 | Zoom- und Kamerafunktionen. | Implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |

Ergänze separate Ansichten für:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G35-1055 | Inventar. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1056 | Lager. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1057 | Saatgutkatalog. | Implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1058 | Botanik-Almanach. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1059 | Tier-Almanach. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G35-1060 | Rezept-Almanach. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1061 | Markt-Notizbuch. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1062 | Finanzen. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1063 | Mitarbeiter. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G35-1064 | Gebäude. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G35-1065 | Forschung. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G35-1066 | Aufträge. | Implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1067 | Beziehungen. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| G35-1068 | Kalender. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1069 | Hofstatistik. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1070 | Einstellungen. | Implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1072 | Implementiere kontextbezogene Informationen, Tooltips, verständliche Symbole, Suchfunktionen, Filter, Favoriten, Mehrfachauswahl und frei belegbare Tastenkürzel. | In Entwicklung | Work und Menüs | Eingabe und Wege | K6 und Szene |
| G35-1074 | Die Benutzeroberfläche darf die eigentliche Hofansicht nicht dominieren. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |

### G36 · Tagesbilanz und Statistik

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G36-1078 | Nach jedem Tagesabschluss erscheint eine übersichtliche Tagesbilanz. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |

Sie enthält:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G36-1082 | Gesamteinnahmen. | Getestet | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1083 | Gesamtausgaben. | Getestet | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1084 | Tagesgewinn oder Tagesverlust. | Getestet | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1085 | Aktuellen Kontostand. | Getestet | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1086 | Einnahmen nach Betriebszweigen. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1087 | Ausgaben nach Kategorien. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1088 | Verkaufte Waren. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1089 | Produzierte Waren. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1090 | Geerntete Pflanzen. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1091 | Qualitätsentwicklung. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1092 | Marktpreisänderungen. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1093 | Lagerauslastung. | Implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1094 | Mitarbeiterkosten. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| G36-1095 | Gesundheit. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1096 | Beliebtheit. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1097 | Wissen. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1098 | Wohlstand. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1099 | Besondere Ereignisse. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1100 | Freiwillige Empfehlungen für den nächsten Tag. | Teilweise implementiert | Finanzen und Statistik | Journal und Mengen | K2 und Vergleich |
| G36-1102 | Ergänze Wochen-, Monats-, Saison- und Jahresstatistiken sowie langfristige Diagramme. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |

### G37 · Intelligenter Hofberater

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G37-1106 | Entwickle einen optionalen, regelbasierten Hofberater, der den tatsächlichen Spielzustand analysiert. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |

Er erkennt beispielsweise:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G37-1110 | Überfüllte Lager. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G37-1111 | Gute Verkaufsgelegenheiten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G37-1112 | Fehlende Futtermittel. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G37-1113 | Unversorgte Tiere. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G37-1114 | Trockene Beete. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G37-1115 | Ungünstige Fruchtfolgen. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G37-1116 | Unwirtschaftliche Produktionsstätten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G37-1117 | Personalmangel. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G37-1118 | Mögliche Züchtungen. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G37-1119 | Sinnvolle Investitionen. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G37-1120 | Finanzielle Risiken. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G37-1122 | Empfehlungen müssen nachvollziehbar sein und dürfen keine verpflichtenden Spielhandlungen auslösen. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |

### G38 · Individuelle Sandbox-Einstellungen


Ermögliche verschiedene Voreinstellungen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G38-1128 | Gemütlich. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1129 | Ausgewogen. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1130 | Wirtschaftsexperte. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1131 | Kreativmodus. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1132 | Individuell. | Teilweise implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |

Folgende Mechaniken sollen einzeln konfigurierbar sein:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G38-1136 | Verderb. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1137 | Dynamische Marktpreise. | Implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |
| G38-1138 | Steuern. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1139 | Unterhaltskosten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1140 | Pflanzenkrankheiten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1141 | Tierkrankheiten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1142 | Tieralterung. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1143 | Konkurrenzhöfe. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1144 | Werkzeugverschleiß. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1145 | Transportzeiten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1146 | Bodenerschöpfung. | Teilweise implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |
| G38-1147 | Nährstoffsimulation. | Implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |
| G38-1148 | Wetterrisiken. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1149 | Mitarbeiterverwaltung. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1150 | Kredite. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1151 | Auftragszeitlimits. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G38-1152 | Gesundheitsverbrauch. | Implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |
| G38-1153 | Automatische Bewässerung. | Teilweise implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |
| G38-1154 | Spielgeschwindigkeit. | Implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |
| G38-1155 | Jahreszeitenlänge. | Implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |
| G38-1157 | Ermögliche soweit sinnvoll nachträgliche Änderungen dieser Einstellungen. | Teilweise implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |

### G39 · Unterschiedliche Spielstarts und Spezialisierungen


Biete verschiedene Ausgangssituationen an:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G39-1163 | Der kleine Garten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1164 | Der verlassene Hof. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1165 | Die Botanikerin. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1166 | Die Unternehmerin. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1167 | Der Selbstversorgerhof. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1168 | Das Blumenparadies. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1169 | Die alte Baumschule. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1170 | Der verschuldete Hof. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1171 | Kreative Sandbox. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |

Ermögliche beliebige Kombinationen von Spezialisierungen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G39-1175 | Gemüsebau. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1176 | Obstbau. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1177 | Pflanzenzüchtung. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1178 | Saatgutproduktion. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1179 | Tierhaltung. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1180 | Tierzucht. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1181 | Floristik. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1182 | Baumschule. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1183 | Kräuteranbau. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1184 | Feinkostproduktion. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1185 | Handwerk. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1186 | Tourismus. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1187 | Forschung. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1188 | Nachhaltige Landwirtschaft. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1189 | Professioneller Agrarbetrieb. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| G39-1191 | Keine Spezialisierung soll verpflichtend oder grundsätzlich überlegen sein. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |

### G40 · Langzeitmotivation und Atmosphäre


Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G40-1197 | Hofchronik. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1198 | Jahresalben. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1199 | Persönliche Rekorde. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1200 | Sammlungen. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1201 | Meilensteine. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1202 | Freiwillige Auszeichnungen. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1203 | Tierstammbäume. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1204 | Pflanzenstammbäume. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1205 | Seltene Entdeckungen. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1206 | Langfristige Forschungsprojekte. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1207 | Individuelle Großprojekte. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1208 | Alternde Obstbäume. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1209 | Historische Hofentwicklung. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1210 | Fotomodus. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1211 | Ausblendbare Benutzeroberfläche. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1213 | Gestalte eine gemütliche Geräuschkulisse mit Naturgeräuschen, dezenten Arbeitseffekten und saisonaler Musik aus rechtlich geeigneten Quellen. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| G40-1215 | Ergänze atmosphärische Details wie Morgentau, Glühwürmchen, Schmetterlinge, animierte Regentropfen, Pfützen, fallende Blätter, Schnee und beleuchtete Fenster. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |

### G41 · Entwicklungsstrategie

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G41-1219 | Alle beschriebenen Inhalte sind Bestandteil des langfristigen Gesamtkonzepts und sollen nicht ohne nachvollziehbaren Grund gestrichen werden. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G41-1221 | Versuche jedoch nicht, sämtliche Systeme gleichzeitig oberflächlich zu implementieren. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G41-1223 | Entwickle das Spiel in aufeinander aufbauenden, funktionsfähigen Versionen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

### Phase 1 – Spielbares Grundspiel


Priorisiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G41-1229 | Grafisch ansprechende Hoflandschaft. | Implementiert | Garten | Kern und Art | K1–K6 und Szene |
| G41-1230 | Alice-Greenfingers-inspirierte Perspektive und Steuerung. | Teilweise implementiert | Garten | Kern und Art | K1–K6 und Szene |
| G41-1231 | Bewegliche Bäuerin. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1232 | Kamera und Zoom. | Implementiert | Garten | Kern und Art | K1–K6 und Szene |
| G41-1233 | Beete und diagonale Beetgestaltung. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1234 | Werkzeuge. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1235 | Saatgutkauf. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1236 | Pflanzenanbau. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1237 | Bewässerung. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1238 | Wachstumsstadien. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1239 | Ernte. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1240 | Inventar. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1241 | Lager. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1242 | Einfacher Markt. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1243 | Verkauf. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1244 | Kontostand. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1245 | Freiwilliger Tagesabschluss. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1246 | Tagesbilanz. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1247 | Speichern und Laden. | Getestet | Garten | Kern und Art | K1–K6 und Szene |
| G41-1249 | Diese Version muss bereits ein unterhaltsames, funktionierendes Spiel sein. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

### Phase 2 – Landwirtschaft und Wirtschaft


Erweitere um:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G41-1255 | Dynamische Marktpreise. | Implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |
| G41-1256 | Angebot und Nachfrage. | Teilweise implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |
| G41-1257 | KI-Konkurrenzhöfe. | Geplant | Landwirtschaft | Boden und Markt | Offen · K2, K4 und Vergleich |
| G41-1258 | Bodenqualität. | Teilweise implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |
| G41-1259 | Fruchtfolge. | Implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |
| G41-1260 | Jahreszeiten. | Implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |
| G41-1261 | Wetter. | Teilweise implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |
| G41-1262 | Tierhaltung. | Teilweise implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |
| G41-1263 | Lagerlogistik. | Teilweise implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |
| G41-1264 | Qualitätsstufen. | Implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |
| G41-1265 | Gebäudeausbau. | Teilweise implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |
| G41-1266 | Grundstückserweiterungen. | Geplant | Landwirtschaft | Boden und Markt | Offen · K2, K4 und Vergleich |
| G41-1267 | Erste Produktionsketten. | Teilweise implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |
| G41-1268 | Betriebsstatistiken. | Teilweise implementiert | Landwirtschaft | Boden und Markt | K2, K4 und Vergleich |

### Phase 3 – Tiefe und Spezialisierung


Erweitere um:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G41-1274 | Pflanzenzucht. | Geplant | Spezialisierung | Herkunft und Handel | Offen · Forschung und Bilanz |
| G41-1275 | Tierzucht. | Geplant | Spezialisierung | Herkunft und Handel | Offen · Forschung und Bilanz |
| G41-1276 | Genetik. | Geplant | Spezialisierung | Herkunft und Handel | Offen · Forschung und Bilanz |
| G41-1277 | Almanache. | Teilweise implementiert | Spezialisierung | Herkunft und Handel | Forschung und Bilanz |
| G41-1278 | Biodiversität. | Geplant | Spezialisierung | Herkunft und Handel | Offen · Forschung und Bilanz |
| G41-1279 | Forschung. | Geplant | Spezialisierung | Herkunft und Handel | Offen · Forschung und Bilanz |
| G41-1280 | Mitarbeiter. | Geplant | Spezialisierung | Herkunft und Handel | Offen · Forschung und Bilanz |
| G41-1281 | Automatisierung. | Geplant | Spezialisierung | Herkunft und Handel | Offen · Forschung und Bilanz |
| G41-1282 | Hofladen. | Geplant | Spezialisierung | Herkunft und Handel | Offen · Forschung und Bilanz |
| G41-1283 | Verträge. | Geplant | Spezialisierung | Herkunft und Handel | Offen · Forschung und Bilanz |
| G41-1284 | Erweiterte Produktionsketten. | Geplant | Spezialisierung | Herkunft und Handel | Offen · Forschung und Bilanz |
| G41-1285 | Individuelle Produkte. | Geplant | Spezialisierung | Herkunft und Handel | Offen · Forschung und Bilanz |
| G41-1286 | Finanzmanagement. | Teilweise implementiert | Spezialisierung | Herkunft und Handel | Forschung und Bilanz |

### Phase 4 – Lebendige Spielwelt


Erweitere um:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G41-1292 | Dorfleben. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1293 | Beziehungen. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1294 | Dynamische Dorfentwicklung. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1295 | Tourismus. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1296 | Hofcafé. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1297 | Ferienwohnungen. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1298 | Veranstaltungen. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1299 | Erkundung. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1300 | Sammelsysteme. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1301 | Regionale Märkte. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1302 | Hofmarke. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1303 | Kooperationen. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| G41-1304 | Umfangreiche Gestaltungsmöglichkeiten. | Teilweise implementiert | Spielwelt | Karte und Dorf | Regionenwechsel |

### Phase 5 – Langfristige Sandbox und Feinschliff


Erweitere um:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G41-1310 | Mehrere Betriebsstandorte. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| G41-1311 | Fortgeschrittene Unternehmensführung. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| G41-1312 | Großprojekte. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| G41-1313 | Weitere Pflanzen- und Tierarten. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| G41-1314 | Vollständige Produktionsnetzwerke. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| G41-1315 | Langzeitstatistiken. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| G41-1316 | Modulare Inhaltserweiterungen. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| G41-1317 | Grafikverbesserungen. | Teilweise implementiert | Erweiterungen | Katalog und Build | Pakete und Lasttest |
| G41-1318 | Sounddesign. | Teilweise implementiert | Erweiterungen | Katalog und Build | Pakete und Lasttest |
| G41-1319 | Balancing. | Teilweise implementiert | Erweiterungen | Katalog und Build | Pakete und Lasttest |
| G41-1320 | Performanceoptimierung. | Teilweise implementiert | Erweiterungen | Katalog und Build | Pakete und Lasttest |
| G41-1321 | Komfortfunktionen. | Teilweise implementiert | Erweiterungen | Katalog und Build | Pakete und Lasttest |
| G41-1322 | Fehlerkorrekturen. | Teilweise implementiert | Erweiterungen | Katalog und Build | Pakete und Lasttest |

### G42 · Verbindliche Arbeitsweise


Erstelle und pflege innerhalb des Projekts folgende Dokumentationen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G42-1328 | GAME_DESIGN.md – vollständiges und aktuelles Spieldesign. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1329 | ROADMAP.md – Entwicklungsphasen und priorisierte Aufgaben. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1330 | ARCHITECTURE.md – technische Architektur. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1331 | GAME_BALANCE.md – Formeln, Preise und Simulationsregeln. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1332 | ASSET_GUIDE.md – verbindliche grafische Gestaltungsregeln. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1333 | CHANGELOG.md – Änderungen je Version. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1334 | TESTING.md – Tests und bekannte Fehler. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1335 | README.md – Installation und Spielstart. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1336 | PROJECT_STATUS.md – aktueller Entwicklungsstand, offene Aufgaben und nächste Schritte. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1338 | Nutze diese Dateien als dauerhafte Projektgrundlage, damit bei späteren Entwicklungsschritten keine bereits festgelegten Anforderungen verloren gehen. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1340 | Arbeite inkrementell. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |

Nach jedem Entwicklungsschritt:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G42-1344 | Prüfe, ob das Spiel startet. | Teilweise implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1345 | Teste die neu implementierten Funktionen. | Getestet | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1346 | Überprüfe bestehende Mechaniken auf Regressionen. | Getestet | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1347 | Behebe erkennbare Fehler. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1348 | Prüfe die Benutzeroberfläche visuell. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1349 | Aktualisiere die Projektdokumentation. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1350 | Halte den aktuellen Entwicklungsstand fest. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1351 | Sorge für eine weiterhin spielbare Version. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1353 | Verwende automatisierte Tests und, soweit verfügbar, tatsächliche Browser- und Interaktionstests. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| G42-1355 | Behaupte nicht, eine Funktion sei implementiert, wenn lediglich eine Schaltfläche, ein Platzhalter oder eine grafische Darstellung existiert. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |

### G43 · Qualitätsanforderungen


Besonders wichtig sind:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G43-1361 | Ein überzeugender, eigenständiger und modernisierter Alice-Greenfingers-Grafikstil. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1362 | Eine echte interaktive Spielwelt. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1363 | Funktionierende Spielmechaniken. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1364 | Nachvollziehbare Wirtschaftsprozesse. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1365 | Liebevolle Animationen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1366 | Komfortable Steuerung. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1367 | Hohe kreative Freiheit. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1368 | Langfristige Motivation. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1369 | Keine erzwungene Spezialisierung. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1370 | Keine unnötige Überforderung. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1371 | Erweiterbarkeit. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1372 | Stabile Spielstände. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1373 | Gute Performance. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1374 | Verständliche deutsche Benutzeroberflächen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1376 | Verwende keine unnötigen Platzhalter als Ersatz für fertiggestellte Funktionen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G43-1378 | Vorläufige Grafiken und Systeme müssen klar als solche dokumentiert und später überarbeitet werden. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

### G44 · Definition einer erfolgreichen ersten Version


Die erste Version gilt erst dann als erfolgreich, wenn ich tatsächlich:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G44-1384 | Eine Bäuerin auf einem grafisch ansprechenden Hof steuern kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1385 | Beete frei und diagonal anlegen kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1386 | Saatgut kaufen kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1387 | Unterschiedliche Pflanzen säen kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1388 | Pflanzen gießen und pflegen kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1389 | Mehrere Tage freiwillig abschließen kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1390 | Das Pflanzenwachstum visuell beobachten kann. | Implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1391 | Reife Pflanzen ernten kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1392 | Waren im Inventar und Lager sehen kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1393 | Waren verkaufen kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1394 | Geld verdienen und ausgeben kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1395 | Eine funktionierende Tagesbilanz sehen kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1396 | Meinen Hof gestalten kann. | Implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1397 | Den Spielstand speichern kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| G44-1398 | Das Spiel schließen und mit demselben Spielstand fortsetzen kann. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |

### G45 · Beginne jetzt mit der tatsächlichen Entwicklung

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| G45-1402 | Analysiere zunächst die verfügbare Entwicklungsumgebung und wähle eine geeignete technische Architektur. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G45-1404 | Erstelle die Projektstruktur und die notwendigen Dokumentationen. Beginne anschließend unmittelbar mit der Programmierung der ersten spielbaren Version. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G45-1406 | Bleibe nicht bei der Planung stehen. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G45-1408 | Nutze die verfügbaren Werkzeuge zur Dateierstellung, Programmierung, Grafikerstellung, Ausführung und Qualitätssicherung. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G45-1410 | Entwickle die erste Version so weit, wie es die verfügbare Arbeitsumgebung tatsächlich ermöglicht. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G45-1412 | Stelle mir anschließend die ausführbare beziehungsweise startbare Spielversion, den vollständigen Quellcode, eine Startanleitung und eine nachvollziehbare Übersicht der bereits implementierten und noch offenen Funktionen bereit. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G45-1414 | Falls technische Einschränkungen auftreten, dokumentiere diese und wähle geeignete Alternativen. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G45-1416 | Triff kleinere Entscheidungen eigenständig. Frage nur nach, wenn eine grundlegende Entscheidung nicht sinnvoll ohne meine Beteiligung getroffen werden kann. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| G45-1418 | Das übergeordnete Ziel ist ein hochwertiges, umfangreiches und langfristig weiterentwickelbares Spiel, das den gemütlichen Charme von Alice Greenfingers mit moderner Grafik und einer außergewöhnlich tiefen Farming- und Wirtschaftssimulation verbindet. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

## Teil II · Windows-Erweiterung

### Vorspann


### E01 · Grundlegende Projektfestlegung


Der offizielle Arbeitstitel des Spiels lautet:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E01-0009 | **Bloom & Prosper – Deine Welt, dein Hof** | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E01-0011 | Alle Anforderungen, Spielmechaniken und Inhalte des ursprünglichen Master-Prompts bleiben grundsätzlich bestehen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E01-0013 | Dieser ergänzende Entwicklungsauftrag erweitert das bestehende Konzept und überschreibt ausdrücklich die bisherige Vorgabe, das Spiel primär als Browserspiel zu entwickeln. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E01-0015 | Das Ziel ist ein hochwertiges, umfangreiches, eigenständiges Windows-Computerspiel mit langfristiger Erweiterbarkeit. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

Die Entwicklung soll auf folgenden fünf zentralen Säulen aufbauen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E01-0019 | **Bloom Botany:** Botanik, Pflanzenvielfalt, Genetik, Züchtungen und Forschung. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E01-0020 | **Bloom Economy:** Tiefgehende Wirtschaftssimulation, Handel, Wertschöpfung und Unternehmensentwicklung. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E01-0021 | **Bloom Intelligence:** Dynamische lokale Welt-KI, eigenständige NPCs und prozedurale Ereignisse. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E01-0022 | **Bloom Ecology:** Biodiversität, Ökosysteme, natürliche Kreisläufe und Nachhaltigkeit. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E01-0023 | **Bloom Creative:** Kreative Gartengestaltung, Landschaftsbau und individuelle Hofentwicklung. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

Der grundlegende Leitgedanke bleibt:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E01-0027 | **Maximale spielerische Tiefe bei minimalem Spielzwang.** | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E01-0029 | Es soll sich nicht um ein kleines Farming-Minigame handeln, sondern um eine umfangreiche Endlos-Sandbox, die auch nach mehreren hundert Spielstunden noch neue Entwicklungen und Herausforderungen bietet. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

### E02 · Verbindlicher Grafikstil

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E02-0033 | Die wichtigste grafische Referenz bleibt Alice Greenfingers beziehungsweise Alice Greenfingers 2. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0035 | Die Grafik soll den Charme und das Spielgefühl dieser Spiele bewahren, jedoch deutlich modernisiert und qualitativ verbessert werden. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |

Verwende:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E02-0039 | Liebevoll gezeichnete, eigenständige 2D-Grafik. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0040 | Leicht schräge Draufsicht entsprechend dem grundlegenden Erscheinungsbild von Alice Greenfingers. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0041 | Freundliche, lebendige und natürliche Farben. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0042 | Organische Formen und harmonische Landschaften. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0043 | Detailreiche Pflanzen, Tiere und Gebäude. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0044 | Flüssige Charakter- und Arbeitsanimationen. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0045 | Weiche Schatten. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0046 | Dezente moderne Beleuchtung. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0047 | Animierte Wasserflächen. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0048 | Jahreszeitabhängige Landschaften. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0049 | Wetteranimationen. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0050 | Sichtbare Pflanzenentwicklung. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0051 | Individuelle Wachstumsformen. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0052 | Frei bewegliche und zoombare Kamera. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0053 | Sichtbar arbeitende Bäuerin. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0054 | Sichtbar arbeitende Mitarbeiter. | Geplant | View und Art | Grafikleitfaden | Offen · Sichtprüfung |
| E02-0055 | Lebendige Tiere und Wildtiere. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0057 | Die Spielwelt soll einladend, gemütlich und hochwertig aussehen. | Teilweise implementiert | View und Art | Grafikleitfaden | Sichtprüfung |

Vermeide ausdrücklich:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E02-0061 | Grobe Pixelgrafik. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0062 | Minecraft-artige Darstellungen. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0063 | Fotorealistische 3D-Grafik. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0064 | Sterile Dashboard-Optik. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0065 | Emojis als dauerhaften Grafikersatz. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0066 | Farbige Rechtecke als endgültige Pflanzen- oder Gebäudegrafiken. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0067 | Eine hauptsächlich aus Tabellen bestehende Spielwelt. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0068 | Generische, leblose Benutzeroberflächen. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0070 | Die Benutzeroberfläche muss sich harmonisch in den Grafikstil einfügen. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0072 | Erstelle eigenständige Grafiken und Animationen. Verwende keine unrechtmäßig übernommenen Originalgrafiken bestehender Spiele. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |
| E02-0074 | Erstelle einen verbindlichen grafischen Styleguide, damit spätere Erweiterungen optisch einheitlich bleiben. | Implementiert | View und Art | Grafikleitfaden | Sichtprüfung |

### E03 · Native Windows-Desktop-Anwendung

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E03-0078 | Bloom & Prosper soll als eigenständige native Windows-Anwendung entwickelt werden. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |

Die ausführbare Datei soll lauten:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E03-0082 | **BloomAndProsper.exe** | Implementiert | Core und Client | Godot .NET | Build und Szene |
| E03-0084 | Das Spiel muss vollständig offline spielbar sein. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| E03-0086 | Es darf für den normalen Spielbetrieb keinen Browser, keinen lokalen Webserver, keine Internetverbindung und keine kostenpflichtigen externen APIs benötigen. | Implementiert | Core und Client | Godot .NET | Build und Szene |

Verwende vorzugsweise:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E03-0090 | Godot Engine 4.x mit .NET-Unterstützung. | Getestet | Core und Client | Godot .NET | Build und Szene |
| E03-0091 | C# als primäre Programmiersprache. | Getestet | Core und Client | Godot .NET | Build und Szene |
| E03-0092 | Native hardwarebeschleunigte 2D-Grafik. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E03-0093 | Windows x64 als primäre Zielplattform. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| E03-0094 | Git zur Versionsverwaltung. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| E03-0095 | Eine modulare und datenorientierte Architektur. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E03-0096 | SQLite bei Bedarf für umfangreiche historische Daten. | Geplant | Core und Client | Godot .NET | Offen · Build und Szene |
| E03-0098 | Eine reine Verpackung des Browserspiels mittels Electron oder Tauri ist nicht die angestrebte langfristige Architektur. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| E03-0100 | Verwende eine andere Spielengine nur, wenn dafür ein überzeugender technischer Vorteil besteht und die Entscheidung dokumentiert wird. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| E03-0102 | Eine spätere Veröffentlichung für Linux, macOS und gegebenenfalls Steam soll architektonisch möglich bleiben. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |

### E04 · Umgang mit bereits vorhandener Entwicklung


Falls bereits ein Browserprototyp oder eine andere Spielversion existiert:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E04-0108 | Analysiere den gesamten vorhandenen Projektstand. | Implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| E04-0109 | Sichere die vorhandene funktionierende Version. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| E04-0110 | Überprüfe sämtliche implementierten Spielmechaniken. | Teilweise implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| E04-0111 | Identifiziere wiederverwendbare Grafiken, Animationen, Spieldaten und Spielregeln. | Implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| E04-0112 | Erstelle einen strukturierten Migrationsplan. | Implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| E04-0113 | Übertrage vorhandene Mechaniken schrittweise in die native Architektur. | Teilweise implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| E04-0114 | Erhalte sämtliche bereits implementierten Funktionen. | Teilweise implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| E04-0115 | Entwickle bei Bedarf eine Spielstandmigration. | Getestet | Sonnenhof | Kern und Daten | Vergleich und Szene |
| E04-0116 | Vermeide unnötige vollständige Neuentwicklungen. | Implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |
| E04-0118 | Prüfe, welche Bestandteile tatsächlich portiert werden können und welche aufgrund unterschiedlicher Technologien neu implementiert werden müssen. | Implementiert | Sonnenhof | Kern und Daten | Vergleich und Szene |

### E05 · Professionelle Softwarearchitektur


Trenne das Spiel konsequent in unabhängige Module:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E05-0124 | Grafikengine. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0125 | Benutzeroberfläche. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0126 | Eingabesteuerung. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0127 | Spielweltverwaltung. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0128 | Unabhängiger Simulationskern. | Getestet | Core und Client | Godot .NET | Build und Szene |
| E05-0129 | Pflanzen- und Botaniksystem. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0130 | Genetiksystem. | Geplant | Core und Client | Godot .NET | Offen · Build und Szene |
| E05-0131 | Bodensimulation. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0132 | Tierhaltung. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0133 | Ökosystem. | Geplant | Core und Client | Godot .NET | Offen · Build und Szene |
| E05-0134 | Wirtschaftssimulation. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0135 | Handel. | Getestet | Core und Client | Godot .NET | Build und Szene |
| E05-0136 | Lagerverwaltung. | Getestet | Core und Client | Godot .NET | Build und Szene |
| E05-0137 | Produktionssystem. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0138 | Logistik. | Geplant | Core und Client | Godot .NET | Offen · Build und Szene |
| E05-0139 | Mitarbeiter-KI. | Geplant | Core und Client | Godot .NET | Offen · Build und Szene |
| E05-0140 | NPC-KI. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0141 | Ereignis-KI. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0142 | Wetter und Klima. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0143 | Forschung. | Geplant | Core und Client | Godot .NET | Offen · Build und Szene |
| E05-0144 | Aufgaben und Verträge. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0145 | Wegfindung. | Getestet | Core und Client | Godot .NET | Build und Szene |
| E05-0146 | Audio. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0147 | Spielstandverwaltung. | Getestet | Core und Client | Godot .NET | Build und Szene |
| E05-0148 | Statistik. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0149 | Modding. | Geplant | Core und Client | Godot .NET | Offen · Build und Szene |
| E05-0150 | Automatisierte Tests. | Getestet | Core und Client | Godot .NET | Build und Szene |
| E05-0152 | Der Simulationskern soll möglichst unabhängig von Godot ausgeführt und getestet werden können. | Getestet | Core und Client | Godot .NET | Build und Szene |
| E05-0154 | Biologische, wirtschaftliche und logistische Spielregeln dürfen nicht unnötig an Grafikobjekte, Animationen oder Bildraten gekoppelt sein. | Implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0156 | Verwende datengetriebene Definitionen für Pflanzen, Tiere, Waren, Gebäude, Rezepte, NPCs, Ereignisse und weitere Spielinhalte. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |
| E05-0158 | Neue Inhalte sollen möglichst ohne grundlegende Änderungen an der Spielengine hinzugefügt werden können. | Teilweise implementiert | Core und Client | Godot .NET | Build und Szene |

### E06 · Performance und langfristige Skalierbarkeit

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E06-0162 | Das Spiel muss von Anfang an für eine umfangreiche und wachsende Simulation ausgelegt werden. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |

Berücksichtige insbesondere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E06-0166 | Multithreading. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0167 | Thread-sichere Hintergrundberechnungen. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0168 | Datenorientierte Programmierung. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0169 | Effiziente Speicherstrukturen. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0170 | Chunk-basierte Weltverwaltung. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0171 | Räumliche Indizes. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0172 | Object Pooling. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0173 | Sprite-Batching. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0174 | Textur- und Sprite-Atlanten. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0175 | Viewport Culling. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0176 | Simulations-Level-of-Detail. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0177 | Ereignisbasierte Berechnungen. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0178 | Unterschiedliche Simulationsintervalle. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0179 | Asynchrones Laden. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0180 | Asynchrones Speichern. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0181 | Effiziente Wegfindung. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0182 | Inkrementelle Statistikberechnung. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0183 | Begrenzung unnötiger Neuberechnungen. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0184 | Effiziente Verwaltung großer Warenbestände. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0185 | Speicherbereinigung nicht mehr benötigter Objekte. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0187 | Verwende diese Techniken gezielt und anhand tatsächlicher Leistungsmessungen. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E06-0189 | Erstelle nicht für jede Pflanze, jede Wareneinheit oder jedes dauerhaft simulierte Objekt zwingend eine vollständige Godot-Szene. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |
| E06-0191 | Verwalte große Mengen simulierter Objekte in effizienten Datenstrukturen und stelle grafische Objekte abhängig von ihrer Sichtbarkeit und ihrem tatsächlichen Bedarf dar. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |
| E06-0193 | Nicht thread-sichere Godot-Funktionen dürfen nicht unkontrolliert aus Hintergrundthreads aufgerufen werden. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |
| E06-0195 | Verhindere widersprüchliche Spielzustände durch parallele Berechnungen. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |

### E07 · Unterschiedliche Simulationsgeschwindigkeiten

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E07-0199 | Nicht sämtliche Systeme müssen bei jedem gerenderten Bild aktualisiert werden. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |

Verwende geeignete Aktualisierungsintervalle:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E07-0203 | Grafik und Animationen entsprechend der Bildrate. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| E07-0204 | Charakterbewegungen über feste Echtzeitschritte. | Getestet | Cultivation | Kalender und Wetter | K4 und Vergleich |
| E07-0205 | Mitarbeiter und Transport über geeignete Arbeitsintervalle. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| E07-0206 | Tierverhalten nach Bedarf. | Teilweise implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| E07-0207 | Pflanzenwachstum hauptsächlich beim Tageswechsel. | Getestet | Cultivation | Kalender und Wetter | K4 und Vergleich |
| E07-0208 | Marktpreise bei Tageswechseln und relevanten Handelsereignissen. | Getestet | Cultivation | Kalender und Wetter | K4 und Vergleich |
| E07-0209 | Genetik bei tatsächlichen Züchtungsereignissen. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| E07-0210 | Statistiken bei relevanten Veränderungen. | Teilweise implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| E07-0211 | Entfernte Regionen in vereinfachten Simulationsschritten. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| E07-0212 | Langfristige Projekte anhand ihrer individuellen Entwicklungszeit. | Geplant | Cultivation | Kalender und Wetter | Offen · K4 und Vergleich |
| E07-0214 | Der freiwillige Tageswechsel bleibt verbindlich. | Getestet | Cultivation | Kalender und Wetter | K4 und Vergleich |
| E07-0216 | Es gibt keine erzwungene Schlafenszeit und keinen verpflichtenden Zeitdruck. | Implementiert | Cultivation | Kalender und Wetter | K4 und Vergleich |
| E07-0218 | Verhindere jedoch wirtschaftliche Exploits durch unbegrenzt wiederholbare zeitabhängige Produktionszyklen innerhalb eines einzigen Spieltages. | Getestet | Cultivation | Kalender und Wetter | K4 und Vergleich |

### E08 · Langfristige Belastungs- und Performanceziele


Plane automatisierte Belastungstests für folgende ambitionierte Größenordnungen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E08-0224 | 100.000 Pflanzen und Anbauobjekte. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E08-0225 | 5.000 Nutztiere. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E08-0226 | 500 Mitarbeiter. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E08-0227 | 1.000 Gebäude. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E08-0228 | 10.000 Waren-, Saatgut- und Produkttypen. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E08-0229 | Mehr als 100 simulierte Konkurrenzbetriebe. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E08-0230 | Mehrere regionale Betriebsstandorte. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E08-0231 | Mindestens 50 simulierte Spieljahre. | Getestet | Performance | Messfälle | Messprotokoll |
| E08-0232 | Umfangreiche historische Wirtschafts- und Ereignisdaten. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |
| E08-0234 | Diese Zahlen sind langfristige Testziele und keine garantierten Leistungsgrenzen oder Anforderungen an die erste Spielversion. | Implementiert | Performance | Messfälle | Messprotokoll |

Teste regelmäßig:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E08-0238 | CPU-Auslastung. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |
| E08-0239 | GPU-Auslastung. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E08-0240 | Arbeitsspeicherverbrauch. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |
| E08-0241 | Grafikspeicherverbrauch. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E08-0242 | Bildrate. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |
| E08-0243 | Framezeiten. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E08-0244 | Ladezeiten. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |
| E08-0245 | Speicherdauer. | Getestet | Performance | Messfälle | Messprotokoll |
| E08-0246 | Spielstandgröße. | Getestet | Performance | Messfälle | Messprotokoll |
| E08-0247 | Dauer eines Tageswechsels. | Getestet | Performance | Messfälle | Messprotokoll |
| E08-0248 | Wegfindungsleistung. | Getestet | Performance | Messfälle | Messprotokoll |
| E08-0249 | KI-Berechnungsdauer. | Geplant | Performance | Messfälle | Offen · Messprotokoll |
| E08-0250 | Langfristige Stabilität. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |
| E08-0251 | Wirtschaftliche Konsistenz. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |
| E08-0253 | Erstelle ein internes Performance-Dashboard. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |
| E08-0255 | Ermögliche beschleunigte Langzeitsimulationen ohne grafische Darstellung. | Getestet | Performance | Messfälle | Messprotokoll |
| E08-0257 | Optimiere anhand gemessener Engpässe. | Teilweise implementiert | Performance | Messfälle | Messprotokoll |

### E09 · Systemanforderungen und Grafikeinstellungen

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E09-0261 | Strebe eine gute Spielbarkeit auf gewöhnlichen modernen Windows-PCs an. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |

Vorläufige Entwicklungsziele:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E09-0265 | Windows 11 x64. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0266 | Mindestens 8 GB Arbeitsspeicher für kleinere und normale Spielstände. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0267 | Empfohlen 16 GB Arbeitsspeicher. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0268 | 32 GB als mögliche Ausstattung für besonders große Spielstände. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0269 | Unterstützung moderner integrierter und dedizierter Grafikkarten. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0270 | Unterstützung mehrerer Prozessorkerne. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0271 | 60 FPS als angestrebtes Standardziel. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0272 | Unterstützung hoher Bildschirmauflösungen einschließlich 4K. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0274 | Die tatsächlichen Anforderungen werden erst anhand realer Leistungstests festgelegt. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E09-0278 | Vollbildmodus. | Implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0279 | Randlosen Fenstermodus. | Implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0280 | Fenstermodus. | Implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0281 | Einstellbare Bildschirmauflösung. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0282 | VSync. | Implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0283 | FPS-Limit. | Implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0284 | Grafikeinstellungen von Niedrig bis Ultra. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0285 | Einstellbare Schatten. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0286 | Wetterpartikel. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0287 | Wasserqualität. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0288 | Pflanzenanimationen. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0289 | Umgebungsanimationen. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0290 | Dynamische Beleuchtung. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0291 | Sichtbare Wildtiere. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0292 | UI-Skalierung. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E09-0293 | Unterstützung von Ultrawide-Monitoren. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E09-0295 | Grafikqualität und Simulationstiefe müssen unabhängig voneinander einstellbar sein. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |

### E10 · Lokale Spielstandverwaltung

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E10-0299 | Verwende eine professionelle lokale Spielstandverwaltung statt Browser-Speicherung. | Implementiert | Profiles | Format und Validierung | K1, K7 und K11 |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E10-0303 | Mehrere unabhängige Spielprofile. | Getestet | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0304 | Manuelle Speicherung. | Implementiert | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0305 | Automatische Speicherung. | Implementiert | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0306 | Rotierende Sicherungskopien. | Getestet | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0307 | Spielstandversionierung. | Getestet | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0308 | Migration älterer Spielstände. | Getestet | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0309 | Integritätsprüfung. | Getestet | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0310 | Wiederherstellungsoptionen. | Teilweise implementiert | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0311 | Import und Export. | Teilweise implementiert | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0312 | Komprimierung großer Spielstände. | Getestet | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0313 | Möglichst atomare Speichervorgänge. | Implementiert | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0314 | Konsistente Speicherung paralleler Simulationszustände. | Geplant | Profiles | Format und Validierung | Offen · K1, K7 und K11 |
| E10-0315 | Vorschaubilder. | Geplant | Profiles | Format und Validierung | Offen · K1, K7 und K11 |
| E10-0316 | Informationen über Spieljahr, Hofgröße und Spielzeit. | Teilweise implementiert | Profiles | Format und Validierung | K1, K7 und K11 |

Verwende einen geeigneten Windows-Benutzerdatenordner, beispielsweise:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E10-0320 | %LOCALAPPDATA%\BloomAndProsper\ | Implementiert | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0322 | Updates dürfen vorhandene Spielstände nicht unbeabsichtigt löschen. | Teilweise implementiert | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0324 | Prüfe SQLite für umfangreiche historische Wirtschaftsstatistiken und strukturierte Datenbestände. | Teilweise implementiert | Profiles | Format und Validierung | K1, K7 und K11 |
| E10-0326 | Speichere auch sämtliche relevanten KI-Zustände, NPC-Erinnerungen, laufenden Ereignisketten und Zufallsgeneratorzustände. | Teilweise implementiert | Profiles | Format und Validierung | K1, K7 und K11 |

### E11 · Lebendige und individuelle Pflanzen

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E11-0330 | Pflanzen derselben Art und Sorte sollen nicht immer vollkommen identisch aussehen und sich identisch entwickeln. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E11-0334 | Individuelle Wuchshöhen. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| E11-0335 | Unterschiedliche Wuchsformen. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| E11-0336 | Unterschiedliche Fruchtgrößen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| E11-0337 | Farbvariationen. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| E11-0338 | Sichtbare Blütenbildung. | Implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| E11-0339 | Sichtbare Fruchtbildung. | Implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| E11-0340 | Sichtbare Reifung. | Implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| E11-0341 | Bewegung der Pflanzen im Wind. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| E11-0342 | Sichtbare Wassermangelerscheinungen. | Implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| E11-0343 | Sichtbare Nährstoffmangelerscheinungen. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| E11-0344 | Regeneration nach schlechter Pflege. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| E11-0345 | Unterschiedliche Blühzeiten. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| E11-0346 | Unterschiedliche Erntemengen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| E11-0347 | Natürliche Ausbreitung geeigneter Pflanzen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| E11-0348 | Verwilderung ungenutzter Gartenbereiche. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| E11-0349 | Seltene Mutationen. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| E11-0350 | Besondere Exemplare für Pflanzenwettbewerbe. | Geplant | Cultivation | Pflanzen und Boden | Offen · K4 und Vergleich |
| E11-0352 | Die Eigenschaften ergeben sich aus Genetik, Boden, Wetter, Pflege, Pflanzenalter und kontrolliertem Zufall. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |
| E11-0354 | Grafische Variationen sollen ressourceneffizient erzeugt werden. | Teilweise implementiert | Cultivation | Pflanzen und Boden | K4 und Vergleich |

### E12 · Botanischer Pflanzen- und Garteninspektor

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E12-0358 | Beim Anklicken einer Pflanze soll ein übersichtliches Informationsfenster erscheinen. | Implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |

Mögliche Informationen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E12-0362 | Deutscher Pflanzenname. | Implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0363 | Lateinischer Pflanzenname. | Implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0364 | Sorte. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E12-0365 | Pflanzenfamilie. | Implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0366 | Pflanzenalter. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E12-0367 | Generation. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E12-0368 | Abstammung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E12-0369 | Wachstumsstadium. | Implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0370 | Gesundheit. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E12-0371 | Wasserversorgung. | Getestet | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0372 | Nährstoffversorgung. | Getestet | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0373 | Sonneneinstrahlung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E12-0374 | Fruchtreife. | Implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0375 | Ertragspotenzial. | Teilweise implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0376 | Voraussichtliche Erntemenge. | Implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0377 | Voraussichtlicher Erntezeitpunkt. | Implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0378 | Erwartete Qualität. | Implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0379 | Möglichkeit der Saatgutgewinnung. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E12-0380 | Genetische Besonderheiten. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E12-0381 | Einfluss benachbarter Pflanzen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E12-0382 | Einfluss von Bestäubern. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E12-0383 | Pflegeempfehlungen. | Teilweise implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0385 | Ergänze verständliche Bodenanalysen und grafische Übersichtskarten für Wasserbedarf, Nährstoffe, Fruchtbarkeit, Sonneneinstrahlung und weitere relevante Eigenschaften. | Teilweise implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0387 | Im einfachen Modus sollen wenige verständliche Werte ausreichen. | Teilweise implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |
| E12-0389 | Experten können detaillierte botanische Informationen abrufen. | Teilweise implementiert | Botanik | Arten und Herkunft | Inspektor und K4 |

### E13 · Individuelle Tierpersönlichkeiten

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E13-0393 | Tiere sollen eigene Charaktere und Verhaltensweisen entwickeln. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E13-0397 | Neugierige Tiere. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0398 | Schüchterne Tiere. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0399 | Ruhige Tiere. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0400 | Verspielte Tiere. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0401 | Unterschiedliche Futtervorlieben. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0402 | Bevorzugte Schlafplätze. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0403 | Bevorzugte Weideplätze. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0404 | Gewohnheiten. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0405 | Vertrauen zur Bäuerin. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0406 | Beziehungen zu anderen Tieren. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0407 | Individuelle Reaktionen auf Pflege. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0408 | Unterschiedliche Tagesabläufe. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0410 | Tierhaltung soll nicht ausschließlich aus Produktionswerten und Statusanzeigen bestehen. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |
| E13-0412 | Der Spieler soll eine emotionale Beziehung zu seinen Tieren entwickeln können. | Geplant | Tierhaltung | Futter und Inventar | Offen · K9 und Tierzustand |

### E14 · Umfangreiches Gartendesign-System

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E14-0416 | Erweitere die kreative Hofgestaltung um zahlreiche Gartenstile. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |

Beispiele:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E14-0420 | Englischer Bauerngarten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0421 | Französischer Nutzgarten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0422 | Mediterraner Garten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0423 | Japanisch inspirierter Garten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0424 | Naturgarten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0425 | Barockgarten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0426 | Klostergarten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0427 | Botanischer Garten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0428 | Rosengarten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0429 | Tropischer Garten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0430 | Historischer Obstgarten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0431 | Moderner Landschaftsgarten. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0433 | Alle Stile lassen sich frei kombinieren. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E14-0437 | Diagonale Beete. | Implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| E14-0438 | Diagonale Wege. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| E14-0439 | Organische Beetformen. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0440 | Unterschiedliche Rotationen. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| E14-0441 | Symmetrische Gartenanlagen. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| E14-0442 | Freie Landschaftsgestaltung. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| E14-0443 | Rankbögen. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0444 | Formschnitt. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0445 | Rosenanlagen. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0446 | Natursteinmauern. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0447 | Wasserläufe. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0448 | Teiche. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0449 | Brücken. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0450 | Pavillons. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0451 | Individuelle Gartenbeschriftungen. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0452 | Themenbereiche. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0453 | Gestaltungsvorlagen. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0454 | Kopierbare Gartenabschnitte. | Geplant | Geometry und View | Karte und Kollision | Offen · K5 und Szene |
| E14-0455 | Rückgängig-Funktion. | Getestet | Geometry und View | Karte und Kollision | K5 und Szene |
| E14-0456 | Bauvorschau. | Implementiert | Geometry und View | Karte und Kollision | K5 und Szene |
| E14-0458 | Gestaltung soll ein eigenständiger und wirtschaftlich relevanter Spielbereich sein. | Teilweise implementiert | Geometry und View | Karte und Kollision | K5 und Szene |

### E15 · Mehrdimensionales Hofbewertungssystem


Bewerte den Hof nach unterschiedlichen, voneinander unabhängigen Kriterien:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E15-0464 | Gartengestaltung. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0465 | Wirtschaftlichkeit. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0466 | Tierwohl. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0467 | Biodiversität. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0468 | Innovation. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0469 | Ansehen. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0470 | Nachhaltigkeit. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0471 | Produktqualität. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0472 | Besucherzufriedenheit. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0473 | Mitarbeiterzufriedenheit. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0474 | Botanische Vielfalt. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0475 | Regionale Bedeutung. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |

Ermögliche freiwillige Auszeichnungen, beispielsweise:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E15-0479 | Botanisches Paradies. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0480 | Bienenfreundlicher Hof. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0481 | Ausgezeichneter Garten. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0482 | Regionale Manufaktur. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0483 | Vorbildlicher Tierzuchtbetrieb. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0484 | Nachhaltiger Musterbetrieb. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0485 | Innovativer Forschungsbetrieb. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0487 | Ein Hof muss nicht alle Kategorien maximieren. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |
| E15-0489 | Unterschiedliche Spielweisen sollen unterschiedliche Formen des Erfolgs ermöglichen. | Geplant | Finanzen und Statistik | Journal und Mengen | Offen · K2 und Vergleich |

### E16 · Simulierte Verbraucher und Kundengruppen

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E16-0493 | Erweitere die dynamische Wirtschaft um unterschiedliche Verbrauchergruppen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |

Beispiele:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E16-0497 | Familien. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0498 | Feinschmecker. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0499 | Umweltbewusste Kunden. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0500 | Hobbygärtner. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0501 | Pflanzensammler. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0502 | Gastronomen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0503 | Touristen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0504 | Wohlhabende Kunden. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0505 | Großhändler. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0506 | Botanische Fachhändler. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0507 | Regionale Unternehmen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |

Jede Kundengruppe besitzt eigene:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E16-0511 | Preisvorstellungen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0512 | Qualitätsanforderungen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0513 | Produktvorlieben. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0514 | Kaufkraft. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0515 | Kaufgewohnheiten. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0516 | Mengenanforderungen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0517 | Nachhaltigkeitspräferenzen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0518 | Reaktionen auf neue Produkte. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0519 | Reaktionen auf Markttrends. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0521 | Die Nachfrage soll aus diesen simulierten Bedürfnissen entstehen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0523 | Bevölkerungsentwicklung, Tourismus, Wohlstand und gesellschaftliche Trends verändern das Kaufverhalten langfristig. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E16-0525 | Dadurch sollen echte Marktlücken und wirtschaftliche Spezialisierungsmöglichkeiten entstehen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |

### E17 · Individuelle Produkteigenschaften

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E17-0529 | Ergänze die allgemeinen Qualitätsstufen durch individuelle Qualitätsprofile. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |

Je nach Produkt können folgende Eigenschaften relevant sein:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E17-0533 | Geschmack. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0534 | Aroma. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0535 | Frische. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0536 | Haltbarkeit. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0537 | Natürlichkeit. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0538 | Optik. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0539 | Verpackung. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0540 | Nachhaltigkeit. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0541 | Seltenheit. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0542 | Kundenbewertung. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0543 | Herkunft. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0544 | Herstellungsverfahren. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0546 | Eigene Produkte und Rezepturen sollen sich nachvollziehbar voneinander unterscheiden. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0548 | Kundenbewertungen liefern Hinweise auf Verbesserungsmöglichkeiten. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0550 | Erfolgreiche Produkte können eine eigene Bekanntheit entwickeln, unabhängig vom allgemeinen Ansehen des Hofes. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |
| E17-0552 | Ermögliche langfristige Produktmarken, saisonale Editionen, individuelle Geschenkpakete und Premiumprodukte. | Geplant | Produktion | Rezepte und Waren | Offen · K2 und K3 |

### E18 · Dynamische Dorfzeitung, Radio und Hofcomputer


Entwickle eine regelmäßig erscheinende Dorfzeitung mit dem vorläufigen Namen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E18-0558 | **Der Talbote** | Implementiert | Talbote | Journal und Meldungen | K8 und Szene |
| E18-0560 | Die Zeitung berichtet über tatsächliche Entwicklungen innerhalb der simulierten Spielwelt. | Teilweise implementiert | Talbote | Journal und Meldungen | K8 und Szene |

Mögliche Inhalte:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E18-0564 | Marktberichte. | Teilweise implementiert | Talbote | Journal und Meldungen | K8 und Szene |
| E18-0565 | Preisentwicklungen. | Implementiert | Talbote | Journal und Meldungen | K8 und Szene |
| E18-0566 | Wettervorhersagen. | Implementiert | Talbote | Journal und Meldungen | K8 und Szene |
| E18-0567 | Dorfgeschichten. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0568 | Forschungsergebnisse. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0569 | Neue Unternehmen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0570 | Konkurrenzbetriebe. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0571 | Seltene Züchtungen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0572 | Regionale Auszeichnungen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0573 | Veranstaltungen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0574 | Wirtschaftliche Entwicklungen. | Teilweise implementiert | Talbote | Journal und Meldungen | K8 und Szene |
| E18-0575 | Neue Handelsmöglichkeiten. | Teilweise implementiert | Talbote | Journal und Meldungen | K8 und Szene |
| E18-0576 | Grundstücksangebote. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0577 | Kundeninteressen. | Teilweise implementiert | Talbote | Journal und Meldungen | K8 und Szene |
| E18-0578 | Stellenanzeigen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0579 | Historische Rückblicke. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0581 | Ergänze ein Radio mit Nachrichten, Wetterinformationen und Veranstaltungshinweisen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |

Ein später verfügbarer Hofcomputer ermöglicht:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E18-0585 | Bestellungen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0586 | Kundenverwaltung. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0587 | Betriebsstatistiken. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0588 | Marktanalysen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0589 | Produktionsplanung. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0590 | Automatisierungsregeln. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0591 | Personalplanung. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0592 | Verwaltung mehrerer Standorte. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E18-0594 | Die Informationen müssen aus dem tatsächlichen Spielzustand erzeugt werden. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |

### E19 · Restaurierung und historische Entdeckungen

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E19-0598 | Neue Grundstücke sollen nicht ausschließlich aus leeren Flächen bestehen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |

Mögliche Besonderheiten:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E19-0602 | Verfallene Gewächshäuser. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0603 | Historische Obstgärten. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0604 | Alte Wirtschaftsgebäude. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0605 | Überwucherte Gärten. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0606 | Verschüttete Brunnen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0607 | Verlassene Baumschulen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0608 | Historische Mauern. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0609 | Alte Werkstätten. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |

Beim Restaurieren können entdeckt werden:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E19-0613 | Vergessene Rezepte. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0614 | Historische Baupläne. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0615 | Botanische Aufzeichnungen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0616 | Seltene Saatgutsorten. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0617 | Alte Werkzeuge. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0618 | Historische Pflanzenzüchtungen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0619 | Besondere Obstbäume. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0620 | Sammlerstücke. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E19-0622 | Entdeckungen sollen teilweise prozedural erzeugt werden und vom jeweiligen Spielstand abhängen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |

### E20 · Eigener botanischer Schaugarten

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E20-0626 | Ermögliche den Aufbau eines professionellen botanischen Gartens als langfristiges Großprojekt. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |

Mögliche Themenbereiche:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E20-0630 | Heilpflanzen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0631 | Historische Nutzpflanzen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0632 | Alte Landsorten. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0633 | Rosen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0634 | Exotische Pflanzen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0635 | Tropische Gewächshäuser. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0636 | Schmetterlingsgärten. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0637 | Wasserpflanzen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0638 | Eigene Pflanzenzüchtungen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0639 | Obstsortensammlungen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0640 | Seltene Zierpflanzen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |

Besucher können:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E20-0644 | Eintritt bezahlen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0645 | Pflanzen bewundern. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0646 | An Führungen teilnehmen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0647 | Saatgut kaufen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0648 | Pflanzen erwerben. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0649 | Workshops besuchen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0650 | Das Hofcafé nutzen. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0652 | Die Attraktivität ergibt sich aus Pflanzenvielfalt, Seltenheit, Gestaltung, Pflegezustand, Infrastruktur und Bekanntheit. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |
| E20-0654 | Auch kleine botanische Spezialgärten sollen erfolgreich sein können. | Geplant | Botanik | Arten und Herkunft | Offen · Inspektor und K4 |

### E21 · Mehrjährige Entwicklungsprozesse

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E21-0658 | Bestimmte Spielsysteme sollen sich über mehrere Spieljahre organisch entwickeln. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |

Beispiele:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E21-0662 | Obstbäume wachsen und verändern ihren Ertrag. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0663 | Rebstöcke entwickeln sich. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0664 | Käse reift. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0665 | Pflanzenzüchtungen stabilisieren sich. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0666 | Tierzuchtlinien entwickeln besondere Merkmale. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0667 | Naturteiche gewinnen an Artenvielfalt. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0668 | Mitarbeiter sammeln Erfahrung. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0669 | Böden werden langfristig verbessert. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0670 | Hofmarken gewinnen Bekanntheit. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0671 | Gehölze und historische Gärten wachsen heran. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0672 | Dorfbewohner und Unternehmen verändern sich. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0673 | Geschäftsbeziehungen entwickeln sich. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0675 | Die Entwicklung soll sichtbar und nachvollziehbar sein. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |
| E21-0677 | Ein alter Hof soll sich anders anfühlen als ein gerade neu gegründeter Betrieb. | Geplant | Langzeitentwicklung | Weltgedächtnis | Offen · Langlauf und Funde |

### E22 · Komfortable Arbeitswarteschlangen

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E22-0681 | Das direkte, komfortable Arbeiten der Bäuerin im Stil von Alice Greenfingers bleibt ein zentraler Bestandteil des Spiels. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0683 | Implementiere eine flexible Arbeitswarteschlange. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |

Der Spieler kann beispielsweise nacheinander folgende Aufträge vergeben:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E22-0687 | Beete umgraben. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0688 | Saatgut säen. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0689 | Pflanzen gießen. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0690 | Pflanzen pflegen. | Implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0691 | Ernten. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0692 | Waren transportieren. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| E22-0693 | Tiere füttern. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| E22-0694 | Produkte einsammeln. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0695 | Werkzeuge holen. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| E22-0696 | Ausruhen. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| E22-0698 | Die Bäuerin führt diese Aufgaben sichtbar aus. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0700 | Währenddessen kann der Spieler weitere Tätigkeiten planen, Warenpreise überprüfen, Gebäude platzieren oder den Hof gestalten. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |

Arbeitsaufträge müssen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E22-0704 | Veränderbar sein. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0705 | Verschiebbar sein. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0706 | Priorisierbar sein. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0707 | Abbrechbar sein. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0708 | Zusammengefasst werden können. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0709 | Auf mehrere Beete anwendbar sein. | Getestet | Work und Menüs | Eingabe und Wege | K6 und Szene |
| E22-0710 | Auf Mitarbeiter übertragbar sein. | Geplant | Work und Menüs | Eingabe und Wege | Offen · K6 und Szene |
| E22-0712 | Ergänze intelligente Wegfindung und verständliche Hinweise, wenn eine Aufgabe nicht ausgeführt werden kann. | Teilweise implementiert | Work und Menüs | Eingabe und Wege | K6 und Szene |

### E23 · Sichtbare Logistik

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E23-0716 | Waren sollen, soweit es für Spielmodus und Performance sinnvoll ist, sichtbar auf dem Hof transportiert werden. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |

Mitarbeiter bewegen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E23-0720 | Körbe. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| E23-0721 | Kisten. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| E23-0722 | Säcke. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| E23-0723 | Werkzeuge. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| E23-0724 | Futtermittel. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| E23-0725 | Ernteprodukte. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| E23-0726 | Produktionsmaterialien. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| E23-0727 | Fertigprodukte. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| E23-0729 | Die Platzierung von Wegen, Lagern und Produktionsstätten beeinflusst die Transporteffizienz. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| E23-0731 | Implementiere Schubkarren, Handkarren und weitere geeignete Transportmittel. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| E23-0733 | Im vereinfachten Spielmodus darf die Logistik stärker abstrahiert werden. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |
| E23-0735 | Die sichtbare Darstellung muss jedoch konsistent mit den tatsächlichen Lager- und Warenbeständen bleiben. | Geplant | Lager und Logistik | Mengen und Wege | Offen · K3 und Transport |

### E24 · Individuelle Startwelten

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E24-0739 | Ergänze unterschiedliche Karten und Ausgangsregionen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |

Beispiele:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E24-0743 | **Sonnental:** Fruchtbare Böden, mildes Klima und vielseitiger Gemüsebau. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0745 | **Seegarten:** Seenlandschaft, Wasserressourcen und Tourismus. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0747 | **Bergwiesen:** Tierhaltung, seltene Kräuter und Bergprodukte. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0749 | **Sonnenküste:** Mildes Klima, exotische Pflanzen und Obstbau. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0751 | **Waldlichtung:** Pilzzucht, Beeren und Baumschulen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0753 | **Alter Gutshof:** Restaurierung, historische Gebäude und alte Pflanzensorten. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0755 | Weitere Karten können später ergänzt werden. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |

Die Regionen unterscheiden sich hinsichtlich:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E24-0759 | Geländeform. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0760 | Bodenart. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0761 | Bodenfruchtbarkeit. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0762 | Klima. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0763 | Wasserverfügbarkeit. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0764 | Grundstückspreisen. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0765 | Infrastruktur. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0766 | Bevölkerung. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0767 | Konkurrenzbetrieben. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0768 | Handelsmöglichkeiten. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0769 | Historischen Besonderheiten. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |
| E24-0771 | Plane optional prozedural generierte Startwelten mit reproduzierbaren Welt-Seeds. | Geplant | Regionen | Karte und Eigentum | Offen · Kartenwechsel |

### E25 · Individuell einstellbarer Realismus

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E25-0775 | Die Simulationstiefe soll für jeden wichtigen Spielbereich unabhängig einstellbar sein. | Teilweise implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |

Beispielsweise:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E25-0779 | Botanik und Genetik. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0780 | Boden und Nährstoffe. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0781 | Tierhaltung. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0782 | Wirtschaft und Finanzen. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0783 | Lager und Logistik. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0784 | Mitarbeiterverwaltung. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0785 | Wetter und Klima. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0786 | Ökosystem. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0787 | NPC-KI. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0788 | Ereignis-KI. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0789 | Forschung. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0791 | Biete jeweils die Stufen Einfach, Normal und Experte an, sofern sinnvoll. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0793 | Ermögliche beispielsweise anspruchsvolle Pflanzenzüchtung bei gleichzeitig vereinfachter Buchhaltung. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0795 | Spieler sollen komplexe Systeme einzeln aktivieren, deaktivieren oder vereinfachen können. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E25-0797 | Änderungen während eines laufenden Spielstandes sollen möglich sein, soweit sie technisch konsistent umgesetzt werden können. | Teilweise implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |

### E26 · Atmosphäre und räumliche Geräusche

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E26-0801 | Entwickle eine lebendige, räumlich wahrnehmbare Geräuschkulisse. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |

Beispiele:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E26-0805 | Summende Bienen. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0806 | Vogelgesang. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0807 | Wind in Bäumen. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0808 | Plätschernde Brunnen. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0809 | Frösche am Teich. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0810 | Hühner. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0811 | Kühe. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0812 | Schafe. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0813 | Regen. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0814 | Gewitter. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0815 | Schrittgeräusche. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0816 | Gießgeräusche. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E26-0817 | Erntearbeiten. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E26-0818 | Handwerksarbeiten. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0819 | Maschinen. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0820 | Marktgeschehen. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0821 | Geräusche im Bauernhaus. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0823 | Geräusche verändern sich abhängig von Standort, Entfernung, Wetter und Jahreszeit. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |

Ergänze:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E26-0827 | Saisonale Musik. | Implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E26-0828 | Morgentau. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0829 | Glühwürmchen. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0830 | Schmetterlinge. | Implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E26-0831 | Fallende Blätter. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0832 | Pfützen. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0833 | Schneedecken. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0834 | Beleuchtete Fenster. | Geplant | Darstellung und Ton | Gerät und Optionen | Offen · Sicht- und Gerätetest |
| E26-0835 | Dezente Nachtbeleuchtung. | Teilweise implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |
| E26-0837 | Verwende ausschließlich rechtlich geeignete Audioinhalte. | Implementiert | Darstellung und Ton | Gerät und Optionen | Sicht- und Gerätetest |

### E27 · Keine sinnlosen Sackgassen

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E27-0841 | Alle wichtigen Spielmechaniken sollen langfristig relevant bleiben. | Teilweise implementiert | Hof und Bäuerin | Arbeitsregeln | K6 und Szene |
| E27-0843 | Vermeide, dass ältere Pflanzen, einfache Werkzeuge, kleine Gebäude und gewöhnliche Produkte vollständig nutzlos werden. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |

Beispiele:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E27-0847 | Minderwertige Ernten können verarbeitet oder kompostiert werden. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| E27-0848 | Alte Gebäude können restauriert oder umgenutzt werden. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| E27-0849 | Gewöhnliche Pflanzensorten können durch Züchtungen neue Bedeutung gewinnen. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| E27-0850 | Kleine Betriebe können über Premiumprodukte erfolgreich sein. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| E27-0851 | Handarbeit kann neben Automatisierung bestehen bleiben. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| E27-0852 | Historische Tierrassen können besondere Nischen bedienen. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |
| E27-0854 | Spielerfolg darf nicht ausschließlich an der Größe des Hofes gemessen werden. | Geplant | Hof und Bäuerin | Arbeitsregeln | Offen · K6 und Szene |

### E28 · Bloom Intelligence – lokale dynamische Welt-KI


Entwickle eine eigenständige lokale Welt-KI mit dem internen Namen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E28-0860 | **Bloom Intelligence** | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E28-0862 | Dieses System ist eines der wichtigsten Alleinstellungsmerkmale des gesamten Spiels. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E28-0864 | Die Welt darf nicht hauptsächlich auf statischen Zufallsereignissen, vorgefertigten Ereignisketten und immer gleichen Aufträgen basieren. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E28-0866 | Stattdessen soll sich die Welt durch das Zusammenspiel ihrer simulierten Systeme eigenständig entwickeln. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E28-0868 | Jeder Spielstand soll eine individuelle Geschichte hervorbringen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E28-0870 | Die lokale KI muss vollständig offline funktionieren. | Implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E28-0872 | Sie benötigt keine verpflichtenden Cloud-Dienste, keine kostenpflichtigen KI-APIs und keine permanente Internetverbindung. | Implementiert | Director | Zustand und Seeds | K8, K10 und K11 |

### E29 · Zentraler AI Director

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E29-0876 | Implementiere einen intelligenten Ereignisregisseur, der regelmäßig den aktuellen und historischen Weltzustand analysiert. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |

Berücksichtige:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E29-0880 | Spieljahr. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0881 | Jahreszeit. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E29-0882 | Wetter. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E29-0883 | Klima. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0884 | Wirtschaftliche Entwicklungen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E29-0885 | Angebot und Nachfrage. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E29-0886 | Regionale Marktpreise. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E29-0887 | Finanzielle Situation des Spielers. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0888 | Hofgröße. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0889 | Infrastruktur. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0890 | Pflanzenarten. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0891 | Pflanzenzüchtungen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0892 | Tierbestände. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0893 | Tierzuchtlinien. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0894 | Mitarbeiter. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0895 | Produktionsstätten. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0896 | Lagerbestände. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0897 | Kundenverhalten. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0898 | Geschäftsbeziehungen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0899 | Konkurrenzbetriebe. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0900 | Dorfentwicklung. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0901 | Tourismus. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0902 | Biodiversität. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0903 | Forschung. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0904 | Historische Ereignisse. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0905 | Spielverhalten. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0906 | Spielereinstellungen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E29-0907 | Bisherige Ereignishäufigkeit. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E29-0909 | Der Ereignisregisseur soll mögliche Entwicklungen bewerten, kombinieren, gewichten und auslösen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |

Unterscheide zwischen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E29-0913 | Ereignissen, die organisch aus der Simulation entstehen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E29-0914 | Prozedural generierten Gelegenheiten. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0915 | Seltenen unabhängigen Überraschungen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0916 | Langfristigen Entwicklungen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0917 | Reaktionen auf Entscheidungen von Spielern und NPCs. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E29-0919 | Der AI Director soll bestehende kausale Zusammenhänge nicht durch willkürliche Eingriffe zerstören. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |

### E30 · Prozedurales Ereignissystem

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E30-0923 | Entwickle ein datengetriebenes Ereignissystem, das dynamische Ereignisse aus modularen Komponenten erzeugt. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |

Ein Ereignis kann folgende Bestandteile besitzen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E30-0927 | Eindeutige ID. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0928 | Kategorie. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0929 | Ursache. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0930 | Auslöser. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0931 | Voraussetzungen. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0932 | Ausschlussbedingungen. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0933 | Beteiligte NPCs. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0934 | Betroffene Betriebe. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0935 | Betroffene Regionen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E30-0936 | Betroffene Pflanzen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E30-0937 | Betroffene Tiere. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E30-0938 | Betroffene Waren. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E30-0939 | Ressourcenbedarf. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E30-0940 | Eintrittswahrscheinlichkeit. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0941 | Priorität. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0942 | Seltenheit. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0943 | Beginn. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0944 | Dauer. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0945 | Auswirkungen. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0946 | Entscheidungsmöglichkeiten. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E30-0947 | Kurzfristige Konsequenzen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E30-0948 | Langfristige Konsequenzen. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0949 | Mögliche Folgeereignisse. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0950 | Abklingzeit. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0951 | Wiederholungsbeschränkung. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0952 | Dynamisch erzeugte Beschreibung. | Teilweise implementiert | Ereignisse | Ursache und Regeln | K8 und Folgekette |
| E30-0954 | Ermögliche zahlreiche sinnvolle Kombinationen, statt für jedes Ereignis eine vollständige individuelle Geschichte fest zu programmieren. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E30-0956 | Ereignisse sollen nicht nur unterschiedliche Texte besitzen, sondern unterschiedliche tatsächliche Ursachen, Beteiligte, Auswirkungen und Entwicklungsmöglichkeiten. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |

### E31 · Dynamische Ereigniskategorien


Berücksichtige insbesondere folgende Ereignisbereiche:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E31-0962 | Landwirtschaft. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0963 | Botanik. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0964 | Pflanzenzucht. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0965 | Tierhaltung. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0966 | Tierzucht. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0967 | Natur. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0968 | Biodiversität. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0969 | Wetter. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0970 | Klima. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0971 | Dorfleben. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0972 | Handel. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0973 | Wirtschaft. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0974 | Konkurrenz. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0975 | Forschung. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0976 | Innovation. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0977 | Personal. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0978 | Tourismus. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0979 | Infrastruktur. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0980 | Grundstücke. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0981 | Historische Entdeckungen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0982 | Kundenverhalten. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0983 | Gesellschaftliche Trends. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0984 | Regionale Entwicklungen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0985 | Persönliche Geschichten. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0986 | Seltene Überraschungen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0988 | Positive, neutrale und negative Ereignisse sollen ausgewogen auftreten. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E31-0990 | Nicht jeder Spieltag benötigt ein Ereignis. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |

### E32 · Dynamische Ereignisketten und emergente Geschichten

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E32-0994 | Ereignisse sollen sich gegenseitig beeinflussen und weitere Entwicklungen verursachen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |

Beispiel:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E32-0998 | Eine besonders aromatische Erdbeerzüchtung entsteht auf dem Hof. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1000 | Ein Restaurant entdeckt die Sorte und entwickelt daraus eine neue Nachspeise. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1002 | Die Nachspeise gewinnt an Beliebtheit. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1004 | Die Dorfzeitung berichtet darüber. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1006 | Die Nachfrage steigt. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1008 | Neue Händler interessieren sich für die Erdbeeren. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1010 | Ein Konkurrenzbetrieb passt seine Anbaustrategie an. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1012 | Eine Baumschule bietet einen Kooperationsvertrag an. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1014 | Die Gemeinde veranstaltet möglicherweise erstmals ein Erdbeerfest. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1016 | Diese Abfolge darf nicht als festes Skript implementiert werden. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1018 | Das System muss aus den tatsächlichen Entscheidungen, Bedürfnissen, Wahrscheinlichkeiten und wirtschaftlichen Entwicklungen vergleichbare Geschichten erzeugen können. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1020 | In einem anderen Spielstand kann dieselbe Züchtung vollkommen andere Entwicklungen auslösen oder unentdeckt bleiben. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1022 | Ereignisketten können sich über Tage, Jahreszeiten und mehrere Spieljahre erstrecken. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E32-1024 | Sie können sich verzweigen, miteinander verbinden oder ohne weitere Folgen enden. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |

### E33 · Eigenständige NPC-KI

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E33-1028 | Wichtige Dorfbewohner, Händler, Unternehmer, Kunden und Mitarbeiter erhalten eigene Entscheidungsmodelle. | Teilweise implementiert | Dorf und NPCs | Personen und Budgets | Verhalten und K8 |

NPCs besitzen je nach Typ:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E33-1032 | Persönlichkeit. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1033 | Ziele. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1034 | Bedürfnisse. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1035 | Finanzielle Mittel. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1036 | Ressourcen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1037 | Vorlieben. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1038 | Beziehungen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1039 | Erfahrungen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1040 | Erinnerungen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1041 | Fähigkeiten. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1042 | Risikobereitschaft. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1043 | Kooperationsbereitschaft. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1044 | Innovationsfreude. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1045 | Wirtschaftliche Interessen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1046 | Kurzfristige Planungen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1047 | Langfristige Planungen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1049 | Verwende geeignete Verfahren wie Utility AI, Zustandsmaschinen, zielorientierte Entscheidungsmodelle oder andere ressourceneffiziente Methoden. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1051 | NPCs sollen selbstständig Entscheidungen treffen können, ohne dass der Spieler entsprechende Aktionen auslöst. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |
| E33-1053 | Das Dorf soll nicht lediglich auf den Spieler reagieren, sondern mit jedem relevanten Simulationsschritt eine eigene Entwicklung durchlaufen. | Geplant | Dorf und NPCs | Personen und Budgets | Offen · Verhalten und K8 |

### E34 · Intelligente Konkurrenzbetriebe

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E34-1057 | Nachbarhöfe und andere Unternehmen sollen eigenständige simulierte Betriebe sein. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |

Sie besitzen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E34-1061 | Namen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1062 | Besitzer. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1063 | Grundstücke. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1064 | Gebäude. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1065 | Kapital. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1066 | Warenbestände. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1067 | Mitarbeiter. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1068 | Spezialisierungen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1069 | Produktionskapazitäten. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1070 | Geschäftsstrategien. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1071 | Investitionsziele. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1072 | Kreditverpflichtungen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1073 | Geschäftsbeziehungen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |

Konkurrenzbetriebe können:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E34-1077 | Grundstücke erwerben. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1078 | Grundstücke pachten. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1079 | Gebäude errichten. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1080 | Mitarbeiter einstellen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1081 | Mitarbeiter entlassen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1082 | Waren produzieren. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1083 | Neue Produkte entwickeln. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1084 | Preise anpassen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1085 | Kredite aufnehmen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1086 | Investieren. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1087 | Lieferverträge abschließen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1088 | Kooperationen eingehen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1089 | Geschäftsfelder wechseln. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1090 | Auf Nachfrageänderungen reagieren. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1091 | Wirtschaftliche Schwierigkeiten erleben. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1092 | Betriebsteile verkaufen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1093 | Sanierungsmaßnahmen durchführen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1095 | Sämtliche Entscheidungen müssen den tatsächlich verfügbaren Ressourcen und verbindlichen Spielregeln entsprechen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1097 | Konkurrenzbetriebe dürfen nicht beliebig Geld oder Waren aus dem Nichts erzeugen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E34-1099 | Entfernte Betriebe können abstrahiert simuliert werden, müssen jedoch wirtschaftlich konsistent bleiben. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |

### E35 · Gedächtnis der Spielwelt

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E35-1103 | Implementiere ein dauerhaftes strukturiertes Weltgedächtnis. | Teilweise implementiert | Region | Historie und Grenzen | K10 und K11 |

Speichere relevante Informationen über:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E35-1107 | Erfolgreiche Geschäftsbeziehungen. | Teilweise implementiert | Region | Historie und Grenzen | K10 und K11 |
| E35-1108 | Gescheiterte Geschäftsbeziehungen. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1109 | Frühere Ernteausfälle. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1110 | Historische Marktpreise. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1111 | Besondere Produkte. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1112 | Wettbewerbe. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1113 | Beziehungen zu Dorfbewohnern. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1114 | Spielerentscheidungen. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1115 | NPC-Entscheidungen. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1116 | Wetterextreme. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1117 | Wirtschaftliche Krisen. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1118 | Landschaftsveränderungen. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1119 | Pflanzenzüchtungen. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1120 | Tierzuchtlinien. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1121 | Historische Dorfentwicklung. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1123 | NPCs sollen sich an wichtige frühere Interaktionen erinnern können. | Geplant | Region | Historie und Grenzen | Offen · K10 und K11 |
| E35-1125 | Ein langjähriger zufriedener Geschäftspartner könnte beispielsweise bessere Vertragsbedingungen anbieten oder bei finanziellen Schwierigkeiten Unterstützung leisten. | Teilweise implementiert | Region | Historie und Grenzen | K10 und K11 |
| E35-1127 | Verwende begrenzte, gewichtete und zusammengefasste Erinnerungen, damit der Speicherbedarf nicht unbegrenzt wächst. | Teilweise implementiert | Region | Historie und Grenzen | K10 und K11 |
| E35-1129 | Relevante langfristige Erinnerungen sollen erhalten bleiben. | Teilweise implementiert | Region | Historie und Grenzen | K10 und K11 |

### E36 · Dynamische regionale Wirtschaftsentwicklung

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E36-1133 | Die regionale Wirtschaft soll sich nicht ausschließlich durch zufällige Preisänderungen verändern. | Teilweise implementiert | Wirtschaft | Angebot und Budgets | K8 und Preisvergleich |

Simuliere nachvollziehbare Entwicklungen wie:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E36-1137 | Regionale Dürre. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1138 | Ernteausfälle. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1139 | Überproduktion. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1140 | Neue Unternehmen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1141 | Neue Supermärkte. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1142 | Neue Molkereien. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1143 | Tourismusboom. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1144 | Neue Ernährungstrends. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1145 | Steigende Energiepreise. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1146 | Sinkende Transportkosten. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1147 | Bevölkerungswachstum. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1148 | Wirtschaftliche Abschwünge. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1149 | Forschungserfolge. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1150 | Infrastrukturprojekte. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1151 | Neue Förderprogramme. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1152 | Neue Absatzmärkte. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1153 | Veränderungen der Kaufkraft. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1155 | Auswirkungen müssen möglichst aus dem tatsächlichen Wirtschaftsmodell entstehen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |

Beispiel:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E36-1159 | Eine regionale Dürre verringert Ernteerträge. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1161 | Das Warenangebot sinkt. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1163 | Bei gleichbleibender Nachfrage steigen die Marktpreise. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1165 | Andere Betriebe reagieren mit Investitionen, veränderten Anbauentscheidungen oder Importen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |
| E36-1167 | Die Wirtschaft darf nicht ausschließlich aus willkürlich vergebenen Preisboni und zufälligen Multiplikatoren bestehen. | Geplant | Wirtschaft | Angebot und Budgets | Offen · K8 und Preisvergleich |

### E37 · Prozedurale Aufträge und Kundenwünsche

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E37-1171 | Generiere Aufträge aus tatsächlichen Bedürfnissen von Dorfbewohnern, Unternehmen, Händlern und anderen Marktteilnehmern. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |

Berücksichtige:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E37-1175 | Warenverfügbarkeit. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1176 | Produktionsmöglichkeiten. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1177 | Jahreszeit. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1178 | Qualität. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1179 | Preisentwicklung. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1180 | Kundenpräferenzen. | Geplant | Aufträge | Vorrat und Budget | Offen · K8 und K9 |
| E37-1181 | Geschäftsbeziehungen. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1182 | Unternehmensziele. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1183 | Regionale Nachfrage. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1184 | Verfügbare Budgets. | Geplant | Aufträge | Vorrat und Budget | Offen · K8 und K9 |
| E37-1185 | Transportmöglichkeiten. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1186 | Aktuelle Ereignisse. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1187 | Frühere Lieferungen. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1188 | Verlässlichkeit des Spielers. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |

Aufträge können enthalten:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E37-1192 | Individuelle Warenkombinationen. | Geplant | Aufträge | Vorrat und Budget | Offen · K8 und K9 |
| E37-1193 | Besondere Züchtungen. | Geplant | Aufträge | Vorrat und Budget | Offen · K8 und K9 |
| E37-1194 | Qualitätsanforderungen. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1195 | Mengen. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1196 | Individuelle Vergütungen. | Geplant | Aufträge | Vorrat und Budget | Offen · K8 und K9 |
| E37-1197 | Verhandlungsmöglichkeiten. | Geplant | Aufträge | Vorrat und Budget | Offen · K8 und K9 |
| E37-1198 | Mehrstufige Lieferungen. | Geplant | Aufträge | Vorrat und Budget | Offen · K8 und K9 |
| E37-1199 | Optionale Folgeaufträge. | Geplant | Aufträge | Vorrat und Budget | Offen · K8 und K9 |
| E37-1200 | Langfristige Geschäftsbeziehungen. | Geplant | Aufträge | Vorrat und Budget | Offen · K8 und K9 |
| E37-1202 | Aufträge müssen plausibel und erfüllbar sein. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1204 | Lieferfristen müssen zu den tatsächlichen Produktionsmöglichkeiten passen und konfigurierbar sein. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |
| E37-1206 | Aufträge bleiben grundsätzlich freiwillig. | Teilweise implementiert | Aufträge | Vorrat und Budget | K8 und K9 |

### E38 · Dynamische Kommunikation


Generiere folgende Inhalte aus dem tatsächlichen Weltzustand:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E38-1212 | Dorfzeitungen. | Teilweise implementiert | Talbote | Journal und Meldungen | K8 und Szene |
| E38-1213 | Marktberichte. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1214 | Wetterberichte. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1215 | Persönliche Briefe. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1216 | NPC-Gespräche. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1217 | Geschäftsangebote. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1218 | Einladungen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1219 | Wettbewerbsberichte. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1220 | Forschungsergebnisse. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1221 | Jahresrückblicke. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1222 | Regionale Nachrichten. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1223 | Kundenbewertungen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1224 | Danksagungen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1225 | Persönliche Geschichten. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1226 | Warnungen. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1227 | Gerüchte, die als solche erkennbar sind. | Geplant | Talbote | Journal und Meldungen | Offen · K8 und Szene |
| E38-1229 | Entwickle zunächst ein umfangreiches prozedurales Textsystem mit kontextabhängigen Vorlagen, variablen Textbausteinen, individuellen NPC-Ausdrucksweisen und Bezug zu früheren Ereignissen. | Teilweise implementiert | Talbote | Journal und Meldungen | K8 und Szene |
| E38-1231 | Vermeide ständige Textwiederholungen. | Teilweise implementiert | Talbote | Journal und Meldungen | K8 und Szene |
| E38-1233 | Nachrichten müssen mit dem tatsächlichen Spielzustand übereinstimmen. | Teilweise implementiert | Talbote | Journal und Meldungen | K8 und Szene |

### E39 · Seltene und außergewöhnliche Ereignisse

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E39-1237 | Einige Ereignisse sollen auch nach vielen Spieljahren noch überraschen können. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |

Beispiele:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E39-1241 | Verschollene Saatgutsorten. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1242 | Außergewöhnliche Pflanzenmutationen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1243 | Seltene Tiermerkmale. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1244 | Historische Funde. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1245 | Reisende Botaniker. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1246 | Besondere Händler. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1247 | Wandernde Bienenschwärme. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1248 | Ungewöhnliche Wetterphänomene. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1249 | Überraschende Grundstücksangebote. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1250 | Seltene Forschungsentdeckungen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1251 | Ungewöhnliche Geschäftsmöglichkeiten. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1252 | Besondere Kunden. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1253 | Unerwartete Kooperationen. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1255 | Nicht jeder Spieler muss jemals sämtliche Ereignisse erleben. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1257 | Vermeide einen verpflichtenden Sammlungszwang. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |
| E39-1259 | Seltene Ereignisse sollen nachvollziehbar in die Welt eingebunden sein. | Geplant | Ereignisse | Ursache und Regeln | Offen · K8 und Folgekette |

### E40 · Adaptive Spielwelt

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E40-1263 | Die lokale KI soll unterschiedliche Spielweisen erkennen und unterstützen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |

Berücksichtige, ob der Spieler bevorzugt:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E40-1267 | Gärtnert. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1268 | Pflanzen züchtet. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1269 | Tiere hält. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1270 | Den Hof gestaltet. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1271 | Wirtschaftlich expandiert. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1272 | Forschung betreibt. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1273 | Produkte entwickelt. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1274 | Handel betreibt. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1275 | Tourismus organisiert. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1276 | Historische Gebäude restauriert. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1278 | Erzeuge passende Gelegenheiten, ohne den Spieler dauerhaft auf seine bisherigen Interessen festzulegen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1280 | Biete auch gelegentlich Möglichkeiten aus bisher wenig genutzten Spielbereichen an. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1282 | Die KI darf den Spieler nicht künstlich für Erfolg bestrafen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E40-1284 | Keine manipulativen Mechaniken und kein erzwungener Zeitdruck. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |

### E41 · Optionale echte lokale Sprach-KI

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E41-1288 | Plane zusätzlich eine optionale Schnittstelle für lokal ausgeführte Sprachmodelle. | Implementiert | Lokale Sprachmodelle | Fakten und Validierung | Rückfall ohne Modell |
| E41-1290 | Das Grundspiel muss ohne ein Sprachmodell vollständig funktionieren. | Implementiert | Lokale Sprachmodelle | Fakten und Validierung | Rückfall ohne Modell |
| E41-1292 | Die eigentliche Spiel-KI besteht aus nativen C#-Systemen, regelbasierten Entscheidungen, prozeduraler Generierung, Wahrscheinlichkeiten, zielorientiertem Verhalten und strukturiertem Weltgedächtnis. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |

Ein optionales lokales Sprachmodell kann später folgende Aufgaben übernehmen:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E41-1296 | Natürlichere NPC-Dialoge. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1297 | Individuelle Briefe. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1298 | Abwechslungsreiche Ereignisbeschreibungen. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1299 | Zeitungsartikel. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1300 | Charakterbezogene Geschichten. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1301 | Atmosphärische Texte. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1302 | Formulierung dynamischer Aufträge. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1303 | Zusammenfassungen historischer Entwicklungen. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1305 | Optional kann das Sprachmodell strukturierte Ereignis- oder Auftragsvorschläge erzeugen. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1307 | Diese Vorschläge müssen vollständig durch den regulären Simulationskern validiert werden. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |

Das Sprachmodell darf niemals unmittelbar folgende verbindliche Spielzustände verändern:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E41-1311 | Geld. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1312 | Warenbestände. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1313 | Marktpreise. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1314 | Gebäude. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1315 | Tierbestände. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1316 | Pflanzenbestände. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1317 | Spielerwerte. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1318 | Verträge. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1319 | Wirtschaftliche Transaktionen. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1321 | Verwende keine verpflichtenden Cloud-KI-Dienste. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1323 | Prüfe geeignete lokale Modelltechnologien und ressourcenschonende Ausführungsverfahren erst zum Zeitpunkt der tatsächlichen Integration. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |

Berücksichtige:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E41-1327 | CPU-Ausführung. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1328 | Optionale GPU-Beschleunigung. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1329 | Quantisierte Modelle. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1330 | Begrenzten Arbeitsspeicherverbrauch. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1331 | Begrenzten Grafikspeicherverbrauch. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1332 | Kontextbegrenzung. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1333 | Zwischenspeicherung generierter Texte. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1334 | Hintergrundberechnungen. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1335 | Modelllizenzen. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1336 | Vollständige Deaktivierbarkeit. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1337 | Sichere Rückfallmechanismen. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1339 | Wenn kein geeignetes lokales Sprachmodell verfügbar ist, verwendet das Spiel automatisch das prozedurale Textsystem. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |
| E41-1341 | Die optionale Sprach-KI darf die Spielbarkeit, Bildrate oder Stabilität nicht unangemessen beeinträchtigen. | Geplant | Lokale Sprachmodelle | Fakten und Validierung | Offen · Rückfall ohne Modell |

### E42 · Individuelle KI-Einstellungen


Ermögliche unabhängige Einstellungen für:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E42-1347 | Ereignishäufigkeit. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1348 | Ereigniskomplexität. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1349 | Wirtschaftliche Risiken. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1350 | Wetterrisiken. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1351 | Pflanzenkrankheiten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1352 | Tierkrankheiten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1353 | NPC-Autonomie. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1354 | Konkurrenzintelligenz. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1355 | Dorfentwicklung. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1356 | Langfristige Ereignisketten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1357 | Seltene Überraschungen. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1358 | Benachrichtigungshäufigkeit. | Teilweise implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |
| E42-1359 | Dynamische Aufträge. | Teilweise implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |
| E42-1360 | Dynamische Nachrichten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1361 | Optionale lokale Sprachmodelle. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |

Biete folgende Voreinstellungen an:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E42-1365 | **Gemütlich:** Wenige negative Ereignisse, entspannte Entwicklung und zahlreiche freiwillige Gelegenheiten. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1367 | **Lebendige Welt:** Abwechslungsreiche dynamische Entwicklungen mit überschaubaren Risiken. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1369 | **Wirtschaftsexperte:** Anspruchsvollere Konkurrenz, komplexe wirtschaftliche Entwicklungen und stärkere Auswirkungen. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1371 | **Individuell:** Sämtliche wichtigen Einstellungen sind frei kombinierbar. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |
| E42-1373 | Nicht jedes Ereignis muss eine Benachrichtigung auslösen. | Teilweise implementiert | Regeln und Beratung | Profil und Optionen | Profilwechsel |
| E42-1375 | Viele Entwicklungen können über die Zeitung, den Markt oder persönliche Begegnungen entdeckt werden. | Geplant | Regeln und Beratung | Profil und Optionen | Offen · Profilwechsel |

### E43 · Plausibilität und Wiederholungsschutz

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E43-1379 | Die lokale KI benötigt verbindliche Kontrollmechanismen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |

Implementiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E43-1383 | Ereignisvoraussetzungen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1384 | Ausschlussbedingungen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1385 | Gewichtete Ereignisauswahl. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1386 | Abklingzeiten. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1387 | Historische Wiederholungskontrolle. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1388 | Kontextprüfung. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1389 | Erkennung widersprüchlicher Ereignisse. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E43-1390 | Begrenzung paralleler Ereignisketten. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1391 | Prüfung verfügbarer Ressourcen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1392 | Vermeidung unlösbarer Aufträge. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1393 | Prüfung wirtschaftlicher Konsequenzen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1394 | Begrenzung extremer Kettenreaktionen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E43-1395 | Sichere Rückfallmechanismen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1396 | Kontrollierte Zufallsgeneratoren. | Getestet | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1397 | Reproduzierbare Simulationen. | Getestet | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1398 | Speicherung laufender Ereignisse. | Getestet | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1400 | Zufall soll Vielfalt erzeugen, nicht willkürliche oder unlogische Spielzustände. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |

Verhindere beispielsweise:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E43-1404 | Aufträge verstorbener oder nicht vorhandener NPCs. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E43-1405 | Lieferverträge über nicht existierende Waren. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1406 | Unternehmen ohne finanzielle Grundlage. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E43-1407 | Unmögliche Lieferfristen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1408 | Widersprüchliche Nachrichten. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1409 | Unbeabsichtigte Geldvermehrung. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1410 | Negative Lagerbestände. | Getestet | Director | Zustand und Seeds | K8, K10 und K11 |
| E43-1411 | Unendlich weiterlaufende Ereignisketten. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E43-1412 | Unkontrollierte Inflation. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E43-1413 | Dauerhafte wirtschaftliche Zusammenbrüche ohne Erholungsmöglichkeiten. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |

### E44 · Technische Architektur von Bloom Intelligence

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E44-1417 | Bloom Intelligence ist Bestandteil des unabhängigen C#-Simulationskerns. | Implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E44-1419 | Entwickle das System modular und ressourceneffizient. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |

Berücksichtige:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E44-1423 | Ereignisbasierte Verarbeitung. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E44-1424 | Unterschiedliche Aktualisierungsintervalle. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E44-1425 | Prioritätswarteschlangen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E44-1426 | Effiziente Zustandsverwaltung. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E44-1427 | Räumliche Indizes. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E44-1428 | Zusammengefasste Simulation entfernter Regionen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E44-1429 | Begrenzte NPC-Erinnerungen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E44-1430 | Thread-sichere Hintergrundberechnungen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E44-1431 | Deterministische Übernahme berechneter Entscheidungen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E44-1432 | Kontrollierte Zufallsgeneratoren. | Getestet | Director | Zustand und Seeds | K8, K10 und K11 |
| E44-1433 | Datengetriebene Ereignisdefinitionen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E44-1434 | Erweiterbarkeit durch Mods. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E44-1435 | Versionierte Speicherung von KI-Zuständen. | Getestet | Director | Zustand und Seeds | K8, K10 und K11 |
| E44-1437 | Komplexe KI-Entscheidungen dürfen nicht unnötig bei jedem gerenderten Bild berechnet werden. | Implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E44-1439 | Die Welt-KI soll hauptsächlich während relevanter Simulationsschritte und Tageswechsel arbeiten. | Implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E44-1441 | Im manuellen Tagesmodus darf reine reale Wartezeit keine unbeabsichtigten biologischen oder wirtschaftlichen Fortschritte verursachen. | Implementiert | Director | Zustand und Seeds | K8, K10 und K11 |

### E45 · KI-Debugging und Langzeitsimulation

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E45-1445 | Erstelle ein internes KI-Debugging-System. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |

Es soll anzeigen können:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E45-1449 | Warum ein Ereignis ausgelöst wurde. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1450 | Welche Voraussetzungen erfüllt waren. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1451 | Welche Ereignisse verworfen wurden. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1452 | Welche Wahrscheinlichkeiten verwendet wurden. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1453 | Warum NPCs bestimmte Entscheidungen getroffen haben. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1454 | Welche Ereignisketten aktiv sind. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E45-1455 | Welche wirtschaftlichen Folgen entstanden sind. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1456 | Welche Erinnerungen relevant waren. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1457 | Wie viel Rechenzeit die KI benötigt. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E45-1458 | Ob Ereignisse zu häufig auftreten. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E45-1460 | Führe automatisierte Langzeitsimulationen über unterschiedliche Welt-Seeds und viele Spieljahre durch. | Getestet | Director | Zustand und Seeds | K8, K10 und K11 |

Teste:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E45-1464 | Ereignisvielfalt. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1465 | Wiederholungshäufigkeit. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1466 | Wirtschaftliche Stabilität. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1467 | Plausibilität. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1468 | Langfristige Weltentwicklung. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E45-1469 | Speicherverbrauch. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1470 | CPU-Auslastung. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1471 | Stabilität großer Spielstände. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1472 | Spielstandkompatibilität. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E45-1473 | Ungewollte Kettenreaktionen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1474 | Unterschiedliche Spielweisen. | Teilweise implementiert | Director | Zustand und Seeds | K8, K10 und K11 |
| E45-1475 | Unterschiedliche Simulationseinstellungen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |
| E45-1477 | Gleiche Ausgangszustände und Seeds sollen bei deaktivierter optionaler Sprach-KI möglichst reproduzierbare Simulationsergebnisse erzeugen. | Geplant | Director | Zustand und Seeds | Offen · K8, K10 und K11 |

### E46 · Modding und eigene Inhalte

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E46-1481 | Plane eine möglichst offene und datenbasierte Spielarchitektur. | Teilweise implementiert | Inhaltspakete | Katalog und Version | Ungültige Pakete |
| E46-1483 | Später sollen neue Inhalte ergänzt werden können, ohne die gesamte Spielengine umzuschreiben. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |

Mögliche Modding-Inhalte:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E46-1487 | Pflanzenarten. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1488 | Pflanzensorten. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1489 | Tierrassen. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1490 | Rezepte. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1491 | Waren. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1492 | Gebäude. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1493 | Dekorationen. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1494 | Kleidung. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1495 | Werkzeuge. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1496 | Aufträge. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1497 | NPCs. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1498 | Ereignisbausteine. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1499 | Karten. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1500 | Klimaregionen. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1501 | Produktionsketten. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1502 | Marktregeln. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1503 | Musik und Geräusche. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |

Plane langfristig:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E46-1507 | Einen Karteneditor. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1508 | Einen Garteneditor. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1509 | Einen Inhaltseditor. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1510 | Einen Ereigniseditor. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1511 | Dokumentierte Modding-Schnittstellen. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1512 | Versionsprüfung für Mods. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1513 | Abhängigkeitsverwaltung. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1514 | Sichere Validierung benutzerdefinierter Inhalte. | Geplant | Inhaltspakete | Katalog und Version | Offen · Ungültige Pakete |
| E46-1516 | Mods sollen nach Möglichkeit keine uneingeschränkte Ausführung beliebigen fremden Codes benötigen. | Teilweise implementiert | Inhaltspakete | Katalog und Version | Ungültige Pakete |

### E47 · Grundsätzliche Produktphilosophie


Folgende Festlegungen gelten:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E47-1522 | Eigenständiges Einzelspielerspiel. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1523 | Vollständig offline spielbar. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1524 | Keine verpflichtende Internetverbindung. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1525 | Keine Mikrotransaktionen. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1526 | Keine Energie mit Echtzeit-Wartezeiten. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1527 | Keine verpflichtenden täglichen Aufgaben. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1528 | Kein endgültiges Game-over. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1529 | Keine erzwungene Spezialisierung. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1530 | Kein hartes Rundenlimit. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1531 | Kein verpflichtendes Spielende. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1532 | Mehrere unabhängige Spielstände. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1533 | Kreativmodus. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| E47-1534 | Gemütlicher Spielmodus. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| E47-1535 | Expertenmodus. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| E47-1536 | Individuell konfigurierbare Spielregeln. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1537 | Optionale komplexe Wirtschaftssimulation. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1538 | Optionale komplexe biologische Simulation. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1539 | Deutsch als primäre Spielsprache. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E47-1540 | Vorbereitung weiterer Sprachen. | Geplant | Projektführung | Masterauftrag | Offen · Status und Roadmap |
| E47-1542 | Langfristiger Spielspaß soll durch kreative Freiheit, tatsächliche Spieltiefe, Entdeckungen und eine lebendige Welt entstehen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

### E48 · Professionelle Windows-Builds

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E48-1546 | Erstelle regelmäßig tatsächlich startbare Windows-Spielversionen. | In Entwicklung | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |

Eine Release-Version soll enthalten:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E48-1550 | BloomAndProsper.exe. | Getestet | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1551 | Erforderliche Laufzeitdateien. | Getestet | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1552 | Grafische Assets. | Getestet | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1553 | Audioinhalte. | Teilweise implementiert | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1554 | Spieldaten. | Getestet | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1555 | Anwendungssymbol. | Implementiert | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1556 | Versionsinformationen. | Getestet | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1557 | Startanleitung. | Getestet | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1558 | Rechtlich erforderliche Lizenzhinweise. | Getestet | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |

Ermögliche:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E48-1562 | Portable ZIP-Versionen. | Getestet | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1563 | Später einen Windows-Installer. | Geplant | Windows-Export | Vorlagen und Laufzeit | Offen · Paket und Zielgerät |
| E48-1564 | Automatisierte Release-Builds. | Getestet | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1565 | Debug-Versionen. | Implementiert | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1566 | Reproduzierbare Build-Prozesse. | Teilweise implementiert | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1567 | Updates ohne Spielstandverlust. | Teilweise implementiert | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1568 | Spätere Veröffentlichung über Steam. | Geplant | Windows-Export | Vorlagen und Laufzeit | Offen · Paket und Zielgerät |
| E48-1570 | Der Endnutzer soll keinen Godot-Editor, keine Entwicklungsumgebung und keinen Browser installieren müssen. | Teilweise implementiert | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1572 | Benötigte Laufzeitkomponenten sind mitzuliefern oder über einen geeigneten Installer bereitzustellen. | Implementiert | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1574 | Falls die aktuelle Entwicklungsumgebung keine Windows-EXE exportieren oder ausführen kann, erstelle trotzdem das vollständige native Projekt, die Exportkonfiguration und reproduzierbare Build-Skripte. | Implementiert | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1576 | Dokumentiere genau, welche Schritte auf einem Windows-PC notwendig sind. | Implementiert | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |
| E48-1578 | Behaupte nicht, eine Windows-Version sei erfolgreich getestet worden, wenn kein tatsächlicher Windows-Test stattgefunden hat. | Implementiert | Windows-Export | Vorlagen und Laufzeit | Paket und Zielgerät |

### E49 · Projektdokumentation

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E49-1582 | Erhalte sämtliche bereits vereinbarten Projektdokumentationen. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |

Pflege beziehungsweise ergänze:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E49-1586 | README.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1587 | GAME_DESIGN.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1588 | ROADMAP.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1589 | ARCHITECTURE.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1590 | GAME_BALANCE.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1591 | ASSET_GUIDE.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1592 | CHANGELOG.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1593 | TESTING.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1594 | PROJECT_STATUS.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1595 | PERFORMANCE.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1596 | BENCHMARKS.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1597 | SAVE_FORMAT.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1598 | BUILD_WINDOWS.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1599 | MIGRATION.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1600 | MODDING.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1601 | AI_ARCHITECTURE.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1602 | EVENT_SYSTEM.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1603 | NPC_BEHAVIOR.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1604 | WORLD_SIMULATION.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1605 | PROCEDURAL_GENERATION.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1606 | AI_BALANCING.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1607 | AI_TESTING.md | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1609 | Erstelle zusätzlich einen zentralen FEATURE_REGISTRY.md. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1611 | Dieser enthält eine vollständige Liste aller Anforderungen aus dem ursprünglichen Master-Prompt und sämtlichen späteren Erweiterungen. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |

Jede Anforderung erhält eine eindeutige ID und einen Status:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E49-1615 | Geplant. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1616 | In Entwicklung. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1617 | Teilweise implementiert. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1618 | Implementiert. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1619 | Getestet. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1620 | Überarbeitungsbedarf. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1622 | Ergänze Abhängigkeiten, zugehörige Module und relevante Tests. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E49-1624 | Keine Anforderung darf unbemerkt aus dem Projekt verschwinden. | Teilweise implementiert | Dokumentation und QA | Quellstand | Register und Tests |

### E50 · Verbindliche Entwicklungsreihenfolge

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E50-1628 | Entwickle das gesamte Spiel schrittweise in stabilen, spielbaren Versionen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

### Phase 1 – Native technische Grundlage

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E50-1632 | Projektanalyse. | Implementiert | Core und Client | Build | K1–K11 und Export |
| E50-1633 | Sicherung bestehender Entwicklungen. | Implementiert | Core und Client | Build | K1–K11 und Export |
| E50-1634 | Godot-/C#-Architektur. | Getestet | Core und Client | Build | K1–K11 und Export |
| E50-1635 | Unabhängiger Simulationskern. | Getestet | Core und Client | Build | K1–K11 und Export |
| E50-1636 | Datenmodelle. | Getestet | Core und Client | Build | K1–K11 und Export |
| E50-1637 | Weltverwaltung. | Teilweise implementiert | Core und Client | Build | K1–K11 und Export |
| E50-1638 | Grafikgrundlage. | Implementiert | Core und Client | Build | K1–K11 und Export |
| E50-1639 | Spielstandverwaltung. | Getestet | Core und Client | Build | K1–K11 und Export |
| E50-1640 | Windows-Export. | Getestet | Core und Client | Build | K1–K11 und Export |
| E50-1641 | Automatisierte Tests. | Getestet | Core und Client | Build | K1–K11 und Export |
| E50-1642 | Grundlegende Schnittstellen für Bloom Intelligence. | Implementiert | Core und Client | Build | K1–K11 und Export |

### Phase 2 – Spielbarer kleiner Garten

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E50-1646 | Modernisierte Alice-Greenfingers-Grafik. | Teilweise implementiert | Garten | Kern und Art | K2–K6 und Szene |
| E50-1647 | Bewegliche Bäuerin. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1648 | Werkzeuge. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1649 | Arbeitswarteschlangen. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1650 | Diagonale Beete. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1651 | Saatgutkauf. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1652 | Pflanzenanbau. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1653 | Bewässerung. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1654 | Wachstumsstadien. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1655 | Ernte. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1656 | Lager. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1657 | Verkauf. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1658 | Freiwilliger Tagesabschluss. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1659 | Tagesbilanz. | Getestet | Garten | Kern und Art | K2–K6 und Szene |
| E50-1660 | Speichern und Laden. | Getestet | Garten | Kern und Art | K2–K6 und Szene |

### Phase 3 – Lebendige Landwirtschaft

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E50-1664 | Bodenqualität. | Teilweise implementiert | Landwirtschaft | Boden und Erträge | K4, K9 und Vergleich |
| E50-1665 | Fruchtfolge. | Getestet | Landwirtschaft | Boden und Erträge | K4, K9 und Vergleich |
| E50-1666 | Wetter. | Teilweise implementiert | Landwirtschaft | Boden und Erträge | K4, K9 und Vergleich |
| E50-1667 | Jahreszeiten. | Implementiert | Landwirtschaft | Boden und Erträge | K4, K9 und Vergleich |
| E50-1668 | Pflanzenvariationen. | Teilweise implementiert | Landwirtschaft | Boden und Erträge | K4, K9 und Vergleich |
| E50-1669 | Tierhaltung. | Teilweise implementiert | Landwirtschaft | Boden und Erträge | K4, K9 und Vergleich |
| E50-1670 | Tierpersönlichkeiten. | Geplant | Landwirtschaft | Boden und Erträge | Offen · K4, K9 und Vergleich |
| E50-1671 | Biodiversität. | Geplant | Landwirtschaft | Boden und Erträge | Offen · K4, K9 und Vergleich |
| E50-1672 | Grundstückserweiterungen. | Geplant | Landwirtschaft | Boden und Erträge | Offen · K4, K9 und Vergleich |
| E50-1673 | Produktionsstätten. | Teilweise implementiert | Landwirtschaft | Boden und Erträge | K4, K9 und Vergleich |
| E50-1674 | Sichtbare Logistik. | Geplant | Landwirtschaft | Boden und Erträge | Offen · K4, K9 und Vergleich |

### Phase 4 – Dynamische Wirtschaft

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E50-1678 | Angebot und Nachfrage. | Teilweise implementiert | Handel | Lager und Preise | K2, K3 und K9 |
| E50-1679 | Kundengruppen. | Teilweise implementiert | Handel | Lager und Preise | K2, K3 und K9 |
| E50-1680 | Marktpreise. | Getestet | Handel | Lager und Preise | K2, K3 und K9 |
| E50-1681 | Konkurrenzbetriebe. | Geplant | Handel | Lager und Preise | Offen · K2, K3 und K9 |
| E50-1682 | Handelswege. | Geplant | Handel | Lager und Preise | Offen · K2, K3 und K9 |
| E50-1683 | Verträge. | Geplant | Handel | Lager und Preise | Offen · K2, K3 und K9 |
| E50-1684 | Hofladen. | Geplant | Handel | Lager und Preise | Offen · K2, K3 und K9 |
| E50-1685 | Produktionsketten. | Teilweise implementiert | Handel | Lager und Preise | K2, K3 und K9 |
| E50-1686 | Produktentwicklung. | Geplant | Handel | Lager und Preise | Offen · K2, K3 und K9 |
| E50-1687 | Finanzmanagement. | Teilweise implementiert | Handel | Lager und Preise | K2, K3 und K9 |
| E50-1688 | Mitarbeiterverwaltung. | Geplant | Handel | Lager und Preise | Offen · K2, K3 und K9 |
| E50-1689 | Automatisierung. | Geplant | Handel | Lager und Preise | Offen · K2, K3 und K9 |

### Phase 5 – Bloom Intelligence

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E50-1693 | Prozedurale Ereignisse. | Teilweise implementiert | Director | Region | K8, K10 und K11 |
| E50-1694 | AI Director. | Teilweise implementiert | Director | Region | K8, K10 und K11 |
| E50-1695 | Eigenständige NPC-Entscheidungen. | Teilweise implementiert | Director | Region | K8, K10 und K11 |
| E50-1696 | Dynamische Konkurrenz. | Geplant | Director | Region | Offen · K8, K10 und K11 |
| E50-1697 | Weltgedächtnis. | Teilweise implementiert | Director | Region | K8, K10 und K11 |
| E50-1698 | Ereignisketten. | Geplant | Director | Region | Offen · K8, K10 und K11 |
| E50-1699 | Prozedurale Aufträge. | Teilweise implementiert | Director | Region | K8, K10 und K11 |
| E50-1700 | Regionale Wirtschaftsentwicklung. | Teilweise implementiert | Director | Region | K8, K10 und K11 |
| E50-1701 | Dynamische Dorfzeitung. | Teilweise implementiert | Director | Region | K8, K10 und K11 |
| E50-1702 | Briefe und Kommunikation. | Geplant | Director | Region | Offen · K8, K10 und K11 |
| E50-1704 | Grundlegende Schnittstellen und Datenstrukturen hierfür müssen bereits in früheren Phasen berücksichtigt werden. | Implementiert | Director | Region | K8, K10 und K11 |

### Phase 6 – Botanik, Forschung und Spezialisierung

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E50-1708 | Pflanzenzucht. | Geplant | Forschung | Herkunft und Genetik | Offen · Vererbung und Langlauf |
| E50-1709 | Genetik. | Geplant | Forschung | Herkunft und Genetik | Offen · Vererbung und Langlauf |
| E50-1710 | Tierzucht. | Geplant | Forschung | Herkunft und Genetik | Offen · Vererbung und Langlauf |
| E50-1711 | Stammbäume. | Geplant | Forschung | Herkunft und Genetik | Offen · Vererbung und Langlauf |
| E50-1712 | Saatgutbank. | Geplant | Forschung | Herkunft und Genetik | Offen · Vererbung und Langlauf |
| E50-1713 | Botanische Forschung. | Geplant | Forschung | Herkunft und Genetik | Offen · Vererbung und Langlauf |
| E50-1714 | Individuelle Produkte. | Geplant | Forschung | Herkunft und Genetik | Offen · Vererbung und Langlauf |
| E50-1715 | Botanische Schaugärten. | Geplant | Forschung | Herkunft und Genetik | Offen · Vererbung und Langlauf |
| E50-1716 | Historische Entdeckungen. | Geplant | Forschung | Herkunft und Genetik | Offen · Vererbung und Langlauf |
| E50-1717 | Mehrjährige Entwicklungen. | Geplant | Forschung | Herkunft und Genetik | Offen · Vererbung und Langlauf |

### Phase 7 – Umfangreiche lebendige Spielwelt

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E50-1721 | Dorfentwicklung. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| E50-1722 | Tourismus. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| E50-1723 | Hofcafé. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| E50-1724 | Ferienwohnungen. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| E50-1725 | Erkundung. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| E50-1726 | Restaurierung. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| E50-1727 | Regionale Märkte. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| E50-1728 | Mehrere Betriebsstandorte. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| E50-1729 | Individuelle Startwelten. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |
| E50-1730 | Langfristige Großprojekte. | Geplant | Spielwelt | Karte und Dorf | Offen · Regionenwechsel |

### Phase 8 – Langfristiger Ausbau und Feinschliff

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E50-1734 | Weitere Pflanzen. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1735 | Weitere Tiere. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1736 | Weitere Produktionsketten. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1737 | Weitere Klimaregionen. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1738 | Erweiterte Automatisierung. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1739 | Modding. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1740 | Karteneditor. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1741 | Optionale lokale Sprach-KI. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1742 | Grafikverbesserungen. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1743 | Sounddesign. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1744 | Balancing. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1745 | Performanceoptimierung. | Teilweise implementiert | Erweiterungen | Katalog und Build | Pakete und Lasttest |
| E50-1746 | Umfangreiche Langzeittests. | Teilweise implementiert | Erweiterungen | Katalog und Build | Pakete und Lasttest |
| E50-1747 | Professioneller Installer. | Geplant | Erweiterungen | Katalog und Build | Offen · Pakete und Lasttest |
| E50-1749 | Die Reihenfolge kann aufgrund technischer Abhängigkeiten angepasst werden. Wesentliche Änderungen sind zu begründen und in der Roadmap festzuhalten. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |

### E51 · Verbindliche Qualitätskontrolle


Nach jedem größeren Entwicklungsschritt:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E51-1755 | Prüfe, ob das Spiel startet. | Teilweise implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1756 | Teste die neuen Funktionen tatsächlich. | Getestet | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1757 | Überprüfe bestehende Mechaniken auf Regressionen. | Getestet | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1758 | Überprüfe wirtschaftliche Transaktionen. | Getestet | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1759 | Überprüfe Lager- und Warenbestände. | Getestet | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1760 | Überprüfe Spielstände. | Getestet | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1761 | Überprüfe Grafik und Bedienbarkeit. | Teilweise implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1762 | Analysiere Performanceprobleme. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1763 | Behebe erkennbare Fehler. | Teilweise implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1764 | Aktualisiere die Projektdokumentation. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1765 | Aktualisiere den Feature-Status. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1766 | Erstelle eine nachvollziehbare Version. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1768 | Verwende automatisierte Tests, Simulationstests und tatsächliche Interaktionstests, soweit die Entwicklungsumgebung dies ermöglicht. | Teilweise implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1770 | Bezeichne eine Funktion nicht als fertig, wenn lediglich eine Schaltfläche, ein statischer Text, ein Platzhalter oder eine grafische Darstellung vorhanden ist. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |
| E51-1772 | Eine Spielmechanik gilt erst als umgesetzt, wenn sie den tatsächlichen Spielzustand nachvollziehbar beeinflusst und mit den relevanten anderen Systemen zusammenarbeitet. | Implementiert | Dokumentation und QA | Quellstand | Register und Tests |

### E52 · Besondere Anforderungen an die Zusammenarbeit

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E52-1776 | Arbeite möglichst selbstständig. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1778 | Triff kleinere technische und gestalterische Entscheidungen eigenständig. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1780 | Frage nur nach, wenn eine grundlegende Entscheidung nicht sinnvoll ohne meine Beteiligung getroffen werden kann. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |

Priorisiere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E52-1784 | Funktionierende Spielmechaniken. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1785 | Stabilität. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1786 | Grafikqualität und Spielgefühl. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1787 | Langfristige Erweiterbarkeit. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1788 | Performance. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1789 | Nachvollziehbare Simulation. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1790 | Komfortable Bedienung. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1791 | Kontinuierlichen Fortschritt. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1793 | Vermeide oberflächliche Implementierungen, unnötige Platzhalter und unkontrollierte Neuentwicklungen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1795 | Erhalte vorhandene funktionierende Inhalte. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1797 | Nutze Git mit nachvollziehbaren Commits, sofern die Umgebung dies unterstützt. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1799 | Dokumentiere technische Einschränkungen transparent. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E52-1801 | Wenn ein Entwicklungsschritt aufgrund der verfügbaren Umgebung nicht vollständig abgeschlossen oder getestet werden kann, liefere den bestmöglichen funktionsfähigen Zwischenstand mit klarer Dokumentation der verbleibenden Arbeit. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |

### E53 · Beginne unmittelbar mit der Umsetzung

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E53-1805 | Lies den ursprünglichen Master-Prompt, sämtliche vorhandenen Projektdokumentationen und den aktuellen Quellcode. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E53-1807 | Integriere diesen Erweiterungs-Master-Prompt verbindlich in das Projekt. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E53-1809 | Aktualisiere GAME_DESIGN.md, ROADMAP.md, ARCHITECTURE.md, FEATURE_REGISTRY.md und PROJECT_STATUS.md. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |

Überprüfe insbesondere:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E53-1813 | Ob das Projekt bereits eine native Godot-/C#-Architektur verwendet. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E53-1814 | Welche Browserbestandteile gegebenenfalls migriert werden müssen. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E53-1815 | Welche Spielmechaniken tatsächlich funktionieren. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E53-1816 | Welche Grafiken überarbeitet werden müssen. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E53-1817 | Welche technischen Voraussetzungen für Bloom Intelligence bestehen. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E53-1818 | Welche Performanceprobleme absehbar sind. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E53-1819 | Welche Anforderungen noch nicht umgesetzt wurden. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E53-1821 | Beginne anschließend unmittelbar mit der tatsächlichen Programmierung beziehungsweise Migration. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E53-1823 | Erstelle nicht lediglich eine weitere Konzeptbeschreibung. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E53-1825 | Stelle nach dem Entwicklungsschritt die tatsächlich vorhandenen Projektdateien, den Quellcode, eine startbare Version, soweit technisch möglich, und eine verständliche Übersicht des Entwicklungsstandes bereit. | Implementiert | Projektführung | Masterauftrag | Status und Roadmap |

### E54 · Übergeordnetes Entwicklungsziel

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E54-1829 | **Bloom & Prosper – Deine Welt, dein Hof** soll eine außergewöhnlich umfangreiche, gemütliche und lebendige Farming-, Gartenbau-, Botanik- und Wirtschaftssimulation werden. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |

Das Spiel verbindet:

| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |
| --- | --- | --- | --- | --- | --- |
| E54-1833 | Den grafischen Charme und die komfortable Gartenarbeit von Alice Greenfingers. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E54-1834 | Die Atmosphäre und langfristige Motivation gemütlicher Farming-Spiele. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E54-1835 | Die wirtschaftliche Tiefe einer anspruchsvollen Unternehmenssimulation. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E54-1836 | Wissenschaftlich inspirierte Botanik und Genetik. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E54-1837 | Kreative Landschafts- und Gartengestaltung. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E54-1838 | Nachhaltige ökologische Kreisläufe. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E54-1839 | Eine eigenständig handelnde, dynamische und lokal simulierte Spielwelt. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E54-1841 | Die Welt soll nicht lediglich auf vorgefertigte Ereignisse zurückgreifen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E54-1843 | Sie soll eigene Entwicklungen, Geschichten, wirtschaftliche Veränderungen, Beziehungen und Überraschungen hervorbringen. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E54-1845 | Jeder Hof, jede Region und jeder Spielstand soll eine individuelle Geschichte entwickeln können. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E54-1847 | Auch nach mehreren hundert Spielstunden soll es weiterhin Neues zu entdecken, zu gestalten, zu erforschen und zu entwickeln geben. | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
| E54-1849 | **Erschaffe kein kleines Browser-Minigame, sondern ein hochwertiges, langfristig erweiterbares, ressourceneffizientes und tatsächlich spielbares Desktop-Computerspiel.** | Teilweise implementiert | Projektführung | Masterauftrag | Status und Roadmap |
