# Technische Risiken und offene Prüfungen

[Arbeitsbeginn](PROJECT_STATUS.md) · [Prüfstand](docs/Weitental2/TESTING.md) · [Prüfaufträge](docs/Hofgarten/Qualitaet.psv)

## Welche Übergaben sind noch offen?

Der [Windows-Verbundtest](docs/Weitental2/Tests31/Verbund-Windows.txt) prüft Preisgrenzen, Abbruch, Schichtlohn und Wiederaufnahme. Offen sind die persönliche Bedienung des Trockenmenüs, Schichtwechsel mit Ladung über die künftige Personalverwaltung und der Vergleich eines eigenen Saatpostens unter gleichzeitigem Nährstoff- und Wassermangel. Die neuen lokalen Fachaufträge brauchen noch eine Messung mit einem echten Modell.

## Vor der nächsten Grafikfreigabe

- **BP-021 und BP-103.** Die [Linux-Probe zu Goldlicht und Schieferdächern](docs/Weitental2/Tests31/Gartenlicht-Linux.txt) deckt den Goldanteil im Tages- und Jahreslauf, die Dachhaut und einen Darstellungslauf ohne Grafikkarte ab. Die Sichtprüfung unter Windows fehlt. Prüfen, ob der Goldton am Morgen als Farbfilter auffällt, ob Pfützen bei tiefer Sonne zu hell wirken und ob die Schieferreihen aus der Nähe zu gleichmäßig sind. Mit **Farbkorrektur → Neutral** entfällt der Goldton.

- **BP-103 und BP-106.** Die [Linux-Probe von Windfeld und Windkarte](docs/Weitental2/Tests31/Pflanzenwind-Linux.txt) deckt Rechenwerte, das örtliche Windfeld und Menüaktionen ab. Die Bewegung von Gras, Laub und Zweigen im örtlichen Feld ist nur über fehlerfrei übersetzte Shader in der Darstellungsprobe ohne Grafikkarte belegt, nicht im laufenden Bild. Das Feld ist eine vereinfachte Umströmung in Bodennähe. Der Nachlauf folgt geraden Strahlen gegen den Talwind, Wirbel wandern nicht, und ab 7 m Höhe gilt der Talwind. Mit den Regeln Klima oder Sturm weichen Standortwerte nahe an Gebäuden, Hecken und Bäumen von früheren Ständen ab. Die Prüfung unter Windows mit breitem und schmalem Fenster, echter Eingabe und Sichtkontrolle der Pfeile und Kringel fehlt.
- **BP-032 und BP-046.** Die [Linux-Probe der Pflanzenmechanik](docs/Weitental2/Tests31/Pflanzenwind-Linux.txt) deckt im Kern die Werte je Art, die Windlast in Kronenhöhe, Lager, Bruch und Aufrichten ab, im Client die Übergabe der Werte an Pflanzennetze, Baum und Windkarte. Grenzen und Federwerte je Art sind Modellwerte ohne Messgrundlage. Das Schwingen ist eine Näherung im Shader: Der Trieb federt nach dem Wellenkamm des Talwinds zurück, Stöße zwischen Nachbarpflanzen gibt es nicht. Eine umgelegte Pflanze kippt als Ganzes um die Wurzel. Triebe knicken nicht sichtbar, Äste brechen nicht, Gehölze stürzen nicht um. Windstress richtet sich jetzt nach Kronenhöhe und Artgrenze statt nach Standortwind und Stängelanteil. Stress und Vitalität an windigen Tagen weichen deshalb von früheren Ständen ab, Menge und Güte ohne die Regel Pflanzenschäden nicht. Mit der Regel Sturm sind hohe Kulturen empfindlicher und niedrige unempfindlicher als zuvor. Im Compatibility-Renderer von Godot 4.5.1 zeichnen Instanzen mit eigenen Daten ohne Instanzfarbe schwarz. Äpfel, Falter, Wildbienen, Blütenstaub, Herbstlaub und Sperlinge setzen deshalb eine weiße Instanzfarbe. Belegt ist das an Apfel und Falter in der Softwaredarstellung. Die Sichtprüfung von Schwingen, Sturmneigung und Farben auf einer Grafikkarte unter Windows fehlt.

- **BP-101 bis BP-103.** [Breite und freie Sicht durch den Gewächshausrahmen](docs/Weitental2/Tests31/Natur/Spiel.txt) sind geometrisch geprüft. Aus normaler Spielperspektive beurteilen, ob die trockene Erde unter Glas neben der nassen Wiese auffällt. Blattkonturen, Spiegelungen, Begegnung von Hand und Kanne und den Wechsel der Detailstufen in Bewegung sichten. Eigene Arttexturen, Stofffalten und Übergänge am Stamm bleiben Schwerpunkte der [Materialabdeckung](docs/Weitental2/GRAFIK.md#poly-haven-in-der-spielwelt).
- **BP-119 und BP-120.** Compatibility bleibt Standard. Beim [Kurzvergleich auf Mittel](docs/Weitental2/Tests31/Natur/Paar.txt) sank die mittlere Bildzeit von 6,6 auf 6,0 ms, der maximale Prozessspeicher stieg von 777 auf 818 MiB. Dauerlast, Ultra+ und weitere Geräte bleiben offen. [Vulkan Mobile](docs/Weitental2/Tests31/Natur/Mobile.txt) wurde erneut geprüft. Der [Forward+-Lauf](docs/Weitental2/Tests30/Natur/Forward.txt) gehört zu 0.2.0.30.
- **BP-118 und BP-142.** Die [Windows-EXE](docs/Weitental2/Tests31/Windows-Start.txt) lief mit isoliertem Suchpfad und eigener .NET-Laufzeit. Ein getrennt installiertes Entwicklungswerkzeug ist auf dem Testrechner vorhanden. Erststart auf einem frischen Rechner ohne SDK, Ton, tatsächliche Eingabeverzögerung und erster Verkauf ohne Einweisung stehen aus.
- **BP-111 und BP-024.** Ergänzend zu den [Wiederaufnahmen](docs/Weitental2/Tests31/Build-und-Spieltests.txt) sind jetzt [Schichtwechsel an der Rampe und letztes Lagerfach neben Miras Lieferung](docs/Weitental2/Tests31/Natur/Kern.txt) geprüft. Der [alte Marktweg und Sommergarten](docs/Weitental2/Tests31/Windows-Start.txt) aus 0.2.0.29 ließen sich weiterspielen. Beide historischen Neigungswerte laufen bei der neuen Rundung auf dieselbe Stufe. Der plattformübergreifende Vergleich des frisch aufgebauten Schaugartens unter Windows und Linux bleibt offen.
- **BP-134 und BP-021.** Die [Linux-Probe der Handgriffe](docs/Weitental2/Tests31/Objektfenster-Linux.txt) deckt Katalog, Rechtsklick-Menü, die Wege zu Wasserlieferung und Kreuzung, anklickbare Marken, Personenkarte und die Pause auf der Terrasse ab. Die Prüfung unter Windows mit echter Maus, 4K und Touchpad fehlt. Der Inspektor nutzt für seine Schaltflächen noch eigene Regeln je Objektart. Solange beide Wege bestehen, können Text oder Reihenfolge voneinander abweichen. Für **Kreuzung planen** vergleicht die Probe Menü und Beetfenster nur an Erbsenbeeten im Freiland, nicht an Buschbohnen und nicht unter Glas. Die Sitzhaltung kennt nur den einen Stuhl der Terrasse. Lüftung und Tür des Gewächshauses, einzelne Möbel, Tore und Fahrzeuge haben keinen eigenen Handgriff. Die Marken in der Welt sind auch mit F6 erreichbar und verlängern die Fokusfolge vor der Hofleiste.
- **BP-065.** Die [Linux-Probe des Fachmarkts](docs/Weitental2/Tests31/Fachmarkt-Linux.txt) deckt Saisonsortiment, Haushaltseinkäufe mit Bezahlung aus der Haushaltskasse, überholte Regalwege und die Kassenschlange ab. Die [Linux-Probe der Lieferkette](docs/Weitental2/Tests31/Lieferkette-Linux.txt) deckt Lieferzeiten, Schneeregel, Engpässe und den Lieferplan ab. Die Sichtprüfung von Kundschaft, Schlange, Winterregal und Lieferplan fehlt, ebenso die Prüfung der Lieferkette unter Windows. Lieferzeiten, Schneeregel und Engpässe sind Spielannahmen mit festen Werten je Lieferant. Lieferanten haben keine eigenen Konten und Einkaufspreise. Ware lässt sich nicht vorbestellen, und die Anlieferung an der Rampe ist nicht zu sehen. Der Markt hat eine einzige Kasse ohne Personal. Figuren weichen einander nicht aus und können sich in einem Gang überdecken. Pro Tag gehen höchstens zwei Haushalte einkaufen, ihre Wünsche folgen noch keinen eigenen Vorlieben. Der Hinweis im Regalfenster auf einen Haushalt, der zum selben Regal unterwegs ist, ist im Kern geprüft und fehlt in der Clientprobe.
- **BP-090 und BP-094.** Die [Linux-Probe der Hofchronik](docs/Weitental2/Tests31/Chronik-Linux.txt) deckt Auszeichnungen, Ansehen, Jahresseiten, ältere Spielstände, Stammkunden und das Fenster im Hofbuch ab. Die persönliche Bedienung fehlt. Die Schwellen der 67 Auszeichnungen und der Treueaufschlag von 2 Prozentpunkten je Stufe sind nicht an langen Spielständen abgeglichen. Die Schwellen gehören zum Spielstand, weil das Laden jede gespeicherte Auszeichnung gegen ihre Schwelle prüft. Neue Stufen deshalb nur anhängen und bestehende nie erhöhen, sonst ist eine Migration nötig. Für ältere Spielstände lassen sich nur Hofjahre nachtragen, deren Tagesberichte noch vollständig vorliegen. Die Meldung zum Rangwechsel hat keine eigene Probe. Ränge schalten noch nichts frei. Generationen, besondere Tiere, eigene Sorten, Wettbewerbe und Spezialisierung fehlen.
- **BP-136 und BP-137.** Die [Linux-Probe von Einstieg und Hofaufbau](docs/Weitental2/Tests31/Hofaufbau-Linux.txt) deckt Begrüßung, Zeiger, nächsten Schritt, Sperrgründe, den ersten Verkauf und den Hofaufbau danach über markierte Ziele ab. Die Probe mit einer Person ohne Vorwissen unter Windows fehlt. Der Zeiger findet Schaltflächen über ihre Beschriftung, auch in **Handel** und im Fachmarkt. Eine Umbenennung fällt erst in der Clientprobe auf. Die Führung endet mit dem laufenden Hof. Sie kennt nur den Einkauf über **Handel → Preis → Direkt bestellen**. Der Rundgang durch die Markthalle, Hofstand und Lieferungen bleiben den übrigen Lernwegen überlassen. Die drei Ziele des Hofaufbaus sind aus dem Spielstand abgeleitet. Wer unter zwölf verkauften Stück ein Beet entfernt, sieht die Zeile wieder. Liegt im Fachmarkt keine Saat am Regal, nennt die Zeile keinen Einkauf und verweist nicht auf den Lieferplan. Liegt ein markiertes Beet unter der Hinweiszeile, erscheint **Beet zeigen** erst, wenn die laufende Rückmeldung verschwunden ist. Die hofweite Suche hat in der Hofansicht keinen sichtbaren Einstieg. In der Saatliste überlagern sich **×** und **Saat weiter** um einen Bildpunkt.
- **BP-103, BP-042, BP-032, BP-066 und BP-091.** Die [Linux-Probe der Wirkungskette](docs/Weitental2/Tests31/Wirkungskette-Linux.txt) enthält den vollständigen Kern- und Clientlauf mit der Regel Trockenperioden auf Leicht. Die persönliche Probe soll klären, ob Spieler den Rückgang am Brunnen verstehen und die Wasserlieferung finden. Die Spielbalance ist nur für einen täglich gepflegten Hof über zwei Spieljahre gemessen. Dort bringen Mittel und Stark mehr Erlös als ohne Regel, weil die Preisaufschläge die Einbußen übersteigen. Für einen nachlässig geführten Hof fehlt die Messung. Das Grundwasser ist ein einziger Wert für das ganze Tal, Trockenheit trifft jedes Freilandbeet gleich. Örtliche Unterschiede nach Wind, Sonne und Schatten fehlen. Das Vertrauen der Haushalte aus der Knappheit ist ein eigener Wert neben den Stammkunden der Hofchronik. Beide sollen zu einer Beziehung je Haushalt zusammengeführt werden. Ältere Höfe erhalten die Stufe Leicht ohne Rückfrage, die Hofpost meldet es erst mit den ersten trockenen Tagen. Hühner und Teich reagieren noch nicht auf Trockenheit. Obstbäume verlieren kein zusätzliches Wasser, nur der Apfelpreis folgt der Knappheit.
- **BP-038 und BP-032.** Die [Linux-Probe der Züchtung](docs/Weitental2/Tests31/Zucht-Linux.txt) enthält den vollständigen Kern- und Clientlauf. Die Prüfung der ganzen Zuchtfolge unter Windows und die persönliche Probe fehlen: Findet ein Spieler ohne Erklärung von der Saatgewinnung zur Saatgutbank, und versteht er, warum der Nachbau von Handelssaat aufspaltet? Züchten lassen sich nur Erbse und Buschbohne. Der Geschmack wird vererbt und angezeigt, wirkt aber noch nicht auf Preis und Nachfrage (BP-038.09). Blüten-, Hülsen- und Kornfarbe stehen nur im Fenster, nicht in der 3D-Ansicht. Die Clientprobe benennt eine vorbereitete stabile Linie, die Auslese über sechs Runden ist nur im Kern geprüft. Die Stärke der Wirkungen ist an langen Spielständen nicht abgeglichen. Es fehlen ein Sortenversuch mit Kontrollbeet, Fremdbestäubung und Abstand zwischen Linien, das Teilen, Verwerfen und Verkaufen von Saatposten, Lagerdauer und Keimfähigkeit sowie Wertungen der Hofchronik aus den Zählern des Zuchtbuchs (BP-038.10). Eigene Saat aus älteren Spielständen gilt als Handelssaat. Kreuzen steht nicht im Rechtsklickmenü, weil es den Elternvergleich braucht. Die Widerstandskraft mindert die allgemeine Belastung. Die Stressnächte der Trockenperiode zählen für alle Linien gleich. Erntet eine Hilfskraft ein bestäubtes Beet, verwirft das die Kreuzung wie jede Frischernte. Die Pflegevorgabe „Hülsen schonen“ verhindert das.
- **BP-104.** Die [Linux-Probe zu Musik und Geräuschkulisse](docs/Weitental2/Tests31/Klangmessung-Linux.txt) deckt Notenprüfung, Pegel, Schleifen, das Hörmodell, die Regler und die Abläufe im Client ab. Niemand hat die acht Stücke und die 33 Geräusche bisher angehört. Stücke, Vogelrufe und Klangfarben sind nach Regeln berechnet und nur gemessen. Die Hörprobe unter Windows mit Lautsprechern und Kopfhörern entscheidet über Lautstärken, Klangfarben und darüber, ob zwei Stücke je Jahreszeit über mehrere Spieltage genügen. Eine echte Tonausgabe und die Rechenzeit eines Stücks auf dem Zielrechner sind ungeprüft. Unter Linux brauchte ein Stück im Hintergrund 1,4 bis 3,4 Sekunden und belegt beim Abspielen 13 bis 18 MB Arbeitsspeicher. Die Kulisse folgt dem Blickpunkt der Kamera und nicht der Figur. Am Mischpult gemessen ist nur der Weg der Orte und Rufe mit zwei Prüftönen, nicht jeder einzelne Klang. Die Schritte der Nachbarn auf dem Dorfweg laufen weiter durch den Entfernungsfilter der Engine und klingen dadurch dumpf. Ob das so bleiben soll, zeigt die Hörprobe. Der Schalter **Hinweiston** gilt je Hof, die Lautstärke je PC. Kühe, Schafe, Geräusche im Bauernhaus, ein plätschernder Brunnen, Maschinen und das Pfeifen des Windes in Düsen fehlen.
- **BP-021, BP-024 und BP-032.** Die [Spielproben](docs/Weitental2/Tests31/Natur/Spiel.txt) decken Pflanzenrat, Gießen, Sitzplatz, Sortierung und die Rückkehr nach einer Lieferung ab. Die [Kernprobe](docs/Weitental2/Tests31/Natur/Kern.txt) nutzt einen lokalen Prüfdienst. Auswahlqualität am echten Modell und Bedienung ohne Einweisung bleiben offen.
- **BP-081 und BP-084.** Die [lokale Modellprobe](AI_TESTING.md) auf Zielhardware wiederholen. Die Rechenlast von Grafik und optionalem Modell zusammen messen.

## Frühere Befunde

Die folgenden Messungen und Prioritäten beziehen sich auf die damaligen Quellstände. Vor einer Übernahme mit den [aktuellen Teilfunktionen](docs/Hofgarten/Funktionen.psv) abgleichen.

### Stand 0.2.0.26

Bedienung 0.2.0.26 · Die Quellprüfung erkennt fehlende Sperrgrund-Argumente, Menüfälle und Navigationsziele. Für einzelne Kennzahlen und Sonderfälle greifen allgemeine Menütexte. Verständlichkeit, Lesbarkeit und die fachliche Passung jeder Alternative bleiben einzeln zu prüfen.

### Stand 0.2.0.25

Die [Messwerte 0.2.0.25](CODE_QUALITY.md) betreffen Linux. Die Kühlvorschau berechnet alle Schuppen in Nummernfolge. Der Client hält das Ergebnis nur bis zum nächsten Wechsel von Hof, Revision, Schuppen oder Limit vor. Bei vielen Chargen die Bedienzeit vor allem beim Ziehen des Reglers auf Windows messen. Die Tourplanung prüft bis zu drei verfügbare Alternativen auf Anforderung. Die Kombination mehrerer gleichzeitig geänderter Vorgaben und ein vollständiger Vergleich aller Lagerziele bleiben offen.

### Stand 0.2.0.24

Die [Messwerte 0.2.0.24](CODE_QUALITY.md) betreffen den internen Prüfstand. Bei der nächsten Erweiterung sind die Wechsel zwischen Abholort, unterwegs und Lager bei mehreren gleichzeitig möglichen Belegen zuerst als Gegenprobe abzusichern. Für den aktuellen einzelnen Beleg deckt ProvisionTests die Teilwege ab.

[Interne Prüfung](CODE_QUALITY.md) · [Prüfaufträge mit BP-Bezug](docs/Hofgarten/Qualitaet.psv)

#### Priorität P0

- **TQ-18, TQ-13** · Der Verlust der letzten abweichenden Sicherung durch doppelte Speicherung und ein Überschreiben durch einen veralteten geladenen Hof sind für die geprüften Pfade behoben. Der Zugriff aus einem ungeöffneten Kontext und das Löschen haben eine andere Semantik.

  **Prüfung** · Zwei echte Windows-Prozesse, Schreibfehler zwischen Sicherung und Hauptdatei und Löschung während einer offenen Vorschau testen.

- **TQ-08** · Vorprüfung der Umsatzgrenze verbessert. 481 Hinweise auf zugängliche Felder betreffen auch serialisierbare Zustände. Ein direkter Schreibzugriff kann eine Geschäftsregel umgehen.

  **Prüfung** · Schreibpfade für Verkaufsmenge, Lohn, Reservierung und Umbau einzeln je Transaktion erfassen. Abbruch vor und nach Übergabe testen. Fachbefehle vom Serialisierungsvertrag trennen.

#### Priorität P1

- **BP-136, BP-139** · Restposten einer Einkaufsliste nennen ihren Sperrgrund. Für Gläser führt der Weg direkt zur fehlenden Küche. Material, Rezepte und Kompost haben jetzt Kontextwege.

  **Prüfung** · 0.2.0.25 prüft direkte Rückwege sowie Sperren bei Kühlung und Lieferplanung. Weitere Schritte über Hofbuch, Finanzierungsaktionen, Arbeitsplan und Berater gesondert absichern.

- **TQ-03** · Teilklassen von Hud, Valley und Main umfassen zusammengefasst 5.609, 4.424 und 3.610 Deklarationszeilen, einschließlich Testpfaden. In der Eingabe überschneiden sich Fokus, Werkzeuge und Kamera.

  **Prüfung** · Den nächsten betroffenen Eingabefluss mit identischer Klickfolge für UI, Welt und Abbruch entkoppeln. Keine pauschale Neuaufteilung nach Zeilenzahl.

- **TQ-03, TQ-18** · Die ausgelagerte Personenprüfung in SnapshotRules hat 181 Zeilen und Verzweigungsnäherung 178. Prüfungen für Wege und Besitz hängen zusammen.

  **Prüfung** · Fehlerkorpus für Personen, gekoppelte Aufträge und Transporte anlegen, danach in benannte Invarianten aufteilen.

- **TQ-15, GQ-29** · Der Prozessspeicher steigt auch ohne Bildausgabe in der Wechselprobe mit sechs Orten. Die Linux-Testumgebung beendete den ersten Ultra-Lauf nicht zeitnah. Cache, Szenenwechsel und Softwaretreiber sind nicht getrennt. Die CA1001-Meldung zur Besitzdauer von Godot-Objekten prüfen.

  **Prüfung** · [24 Stichproben](docs/Weitental2/SZENENWECHSEL.md) mit denselben Zählwerten je Ort. Nächste Probe mit längerer Laufzeit, getrennt mit und ohne Bilderfassung und mit Aufteilung nach Treiber und Engine.

- **TQ-17, GQ-16** · Person.Pose umfasst 323 Zeilen und erreicht Schachtelungstiefe 19. Fußeinstand und Werkzeugkontakt sind aus der Nähe noch nicht abgenommen.

  **Prüfung** · Erst Bewegungsvergleich am gleichen Beet und Hang. Danach je Arbeitsgerät die Handziele trennen, sanfte Übergänge und geeignetes Rig prüfen.

- **GQ-04, GQ-31** · Für Vulkan und beide Referenzrechner fehlt ein gültiger Messlauf. Ultra ist wählbar, die Mittelwerte begründen keine automatische Hardwarewahl.

  **Prüfung** · Windows-Start, korrekte Automatikerkennung, 1080p, Vergleich derselben sechs Orte, Nacht und Regen, längere Bildzeitreihen und Speichernutzung.

#### Priorität P2

- **BP-062, TQ-14** · Die Routenberechnung ist zwischengespeichert, aber bei Änderungen der Liste oder Geldbestände fällt eine neue Wegsuche an.

  **Prüfung** · Offen. [Messwerte](docs/Weitental2/Tests23/Marktprobe.jsonl) im laufenden Windows-Client bei vollen Wagen und großen Listen mit der Eingabezeit vergleichen.

- **TQ-22** · Bei einem frühen Export meldete der Godot-Editor nach dem Packen eine fehlende Einstellung.

  **Prüfung** · Beobachten. [Fehler und Wiederholung](docs/Weitental2/Tests23/Exporter.txt) aufbewahren. Weitere Freigaben weiterhin bei Exportfehlern anhalten.

- **TQ-09, TQ-11, TQ-20** · Zweigabdeckung, systematische Nullable-Umstellung, Kulturdiagnosen und externer Abhängigkeitsabgleich sind offen.

  **Prüfung** · Zuerst TalCore-Eingabegrenzen mit unabhängigen Negativproben abdecken. Paketstände und Lizenzen vor Freigabe erneut prüfen.
