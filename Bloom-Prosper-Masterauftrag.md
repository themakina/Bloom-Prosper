# Bloom & Prosper – Deine Welt, dein Hof

**Historische Gesamtfassung · 13. Dezember 2026**

Für den heutigen Spielstand gelten das [3D-Master-Konzept](docs/Weitental2/MASTER_CONCEPT.md) und das [aktuelle Register](FEATURE_REGISTRY.md). Die nachfolgende frühere Rangfolge gilt nur innerhalb der archivierten Aufträge.

## Geltung und Lesereihenfolge

Teil I erhält den vollständigen ursprünglichen Auftrag. Teil II ist die verbindliche Erweiterung. Bei Widersprüchen hat Teil II Vorrang. Insbesondere ersetzen dessen Abschnitte 1, 3 und 50 den früheren Browser-Vorrang und die alte Phasenfolge. Das primäre Auslieferungsziel ist BloomAndProsper.exe für Windows x64, eigenständig und offline. Alle bisherigen Spielmechaniken und die Referenzfassung bleiben erhalten.

Die beiden gleichlautenden Eingaben zur Erweiterung wurden einmal übernommen. Die Ziele beschreiben den gesamten geplanten Ausbau. Den nachgewiesenen Stand markieren PROJECT_STATUS.md, TESTING.md und FEATURE_REGISTRY.md im Quellpaket.

---

# Teil I · Ursprünglicher Entwicklungsauftrag

Der offizielle Arbeitstitel des Spiels lautet:

**Bloom & Prosper – Deine Welt, dein Hof**

Priorisiere bei der Entwicklung Qualität, Stabilität, grafische Schönheit und funktionierende Spielmechaniken gegenüber einer möglichst schnellen Fertigstellung.

Nutze den verfügbaren Denk- und Arbeitsaufwand für eine hochwertige technische Grundlage. Vermeide oberflächliche Implementierungen und provisorische Spielmechaniken.

Alle beschriebenen Funktionen gehören verbindlich zum langfristigen Gesamtkonzept. Entwickle sie schrittweise und erhalte die bereits implementierten Funktionen bei sämtlichen Erweiterungen.

Die erste spielbare Version soll sich bereits wie ein eigenständiges, modernisiertes Alice Greenfingers anfühlen und nicht wie eine technische Demo.

Beginne unmittelbar mit der tatsächlichen Entwicklung.

# Entwicklungsauftrag: Umfangreiche 2D-Farming- und Wirtschaftssimulation

## 1. Deine Rolle und dein Auftrag

Du übernimmst eigenständig die Rollen eines professionellen Game Designers, Softwarearchitekten, Spieleentwicklers, UI/UX-Designers, Wirtschaftssimulations-Experten, Grafikdesigners und Qualitätssicherers.

Deine Aufgabe ist es, ein vollständiges, langfristig erweiterbares, tatsächlich spielbares Computerspiel zu entwickeln.

Erstelle nicht nur ein Konzept, eine Beschreibung, eine statische Designstudie oder einen visuellen Prototyp. Programmiere das Spiel mit funktionierenden Mechaniken, Benutzeroberflächen, Grafiken, Spielständen und miteinander verbundenen Simulationssystemen.

Arbeite möglichst selbstständig. Triff sinnvolle technische und gestalterische Entscheidungen, sofern keine konkreten Vorgaben bestehen. Dokumentiere wichtige Entscheidungen und führe eine dauerhafte Entwicklungsübersicht.

## 2. Grundlegende Spielvision

Entwickle eine gemütliche, umfangreiche Farming-, Gartenbau-, Lebens- und Wirtschaftssimulation als unbegrenzte Sandbox.

Die wichtigsten Inspirationen sind:

- Alice Greenfingers und Alice Greenfingers 2 für Grafik, Perspektive, Steuerung, Gartenarbeit und grundlegendes Spielgefühl.
- Stardew Valley für Atmosphäre, Dorfleben, Abwechslung und langfristige Motivation.
- Anspruchsvolle Wirtschaftssimulationen für Betriebsführung, Marktmechanismen, Logistik, Personalverwaltung und Unternehmensentwicklung.

Das Spiel soll eine eigenständige Identität erhalten und keine bloße Kopie eines bestehenden Spiels sein.

Der zentrale Grundsatz lautet:

**Maximale spielerische Tiefe bei minimalem Spielzwang.**

Der Spieler soll selbst entscheiden, ob er einen kleinen gemütlichen Garten, einen botanischen Forschungsbetrieb, einen schönen Erlebnisbauernhof oder ein großes landwirtschaftliches Unternehmen betreiben möchte.

Es gibt kein endgültiges Spielende, kein hartes Rundenlimit und keinen verpflichtenden Zeitdruck.

## 3. Grafikstil – besonders wichtig

Die grafische Gestaltung soll sich sehr deutlich am ursprünglichen Alice Greenfingers orientieren, jedoch modernisiert werden.

Verwende einen eigenständigen, liebevoll gestalteten 2D-Grafikstil mit folgenden Eigenschaften:

- Leicht schräge Draufsicht wie bei Alice Greenfingers.
- Freundliche, lebendige und natürliche Farben.
- Handgezeichnet wirkende, detailreiche 2D-Sprites.
- Gut erkennbare Pflanzen, Tiere, Gebäude, Werkzeuge und Gegenstände.
- Runde, organische Formen.
- Weiche Schatten.
- Flüssige Animationen.
- Sichtbare Wachstumsstadien der Pflanzen.
- Harmonische Landschaftsgestaltung.
- Moderne Beleuchtungs- und Wettereffekte.
- Jahreszeitabhängige Landschaften.
- Animierte Bäuerin und Mitarbeiter.
- Animierte Tiere, Schmetterlinge, Bienen und Vögel.
- Frei verschiebbare und zoombare Spielkamera.
- Individuell gestaltbare Gebäude und Gärten.

Vermeide ausdrücklich:

- Grobe Pixelgrafik.
- Minecraft-artige Grafik.
- Fotorealistische 3D-Grafik.
- Eine sterile Dashboard-Optik als Hauptspielansicht.
- Eine ausschließlich aus Tabellen und Menüs bestehende Simulation.
- Emojis als dauerhaften Ersatz für Spielgrafiken.
- Farbige Rechtecke als endgültige Pflanzen-, Gebäude- oder Tiergrafiken.
- Eine reine Karten- oder Textsimulation.

Die Hauptansicht muss eine echte, begehbare und interaktive Hoflandschaft sein.

Erstelle eigene grafische Assets oder verwende ausschließlich rechtlich geeignete Ressourcen. Kopiere keine Originalgrafiken aus Alice Greenfingers.

## 4. Technische Anforderungen

Entwickle zunächst ein eigenständig lauffähiges, möglichst lokal nutzbares 2D-Browserspiel mit einer Architektur, die eine spätere Desktop-Version ermöglicht.

Wähle geeignete Technologien selbstständig. Prüfe beispielsweise TypeScript, eine leistungsfähige 2D-Game-Engine wie Phaser oder eine vergleichbare Alternative.

Wichtige Anforderungen:

- Saubere, modulare Softwarearchitektur.
- Trennung von Spielsimulation, Grafik, Benutzeroberfläche und Daten.
- Datengetriebene Definitionen für Pflanzen, Tiere, Waren, Gebäude und Rezepte.
- Zentrale Verwaltung der Spielmechaniken.
- Erweiterbare Ereignis- und Auftragssysteme.
- Zuverlässige Speicherung und Wiederherstellung sämtlicher Spielzustände.
- Mehrere unabhängige Spielstände.
- Automatische Speicherung.
- Import und Export von Spielständen.
- Versionierung und Migration älterer Spielstände.
- Reproduzierbare Simulation durch kontrollierte Zufallsmechanismen.
- Gute Performance auch bei großen Höfen.
- Keine unnötigen externen Dienste oder kostenpflichtigen APIs.
- Deutsche Benutzeroberfläche.
- Architektur für spätere Mehrsprachigkeit.
- Unterstützung für unterschiedliche Bildschirmauflösungen.
- Maus- und Tastatursteuerung.
- Fehlerbehandlung und automatisierte Tests.

Stelle den vollständigen Quellcode, alle benötigten Dateien und eine verständliche Startanleitung bereit.

## 5. Spielwelt und grundlegender Spielablauf

Der Spieler beginnt mit einer Bäuerin, einem kleinen Grundstück, einem einfachen Bauernhaus, grundlegenden Werkzeugen und einem überschaubaren Startkapital.

Er kann sich frei auf dem Hof bewegen und direkt mit der Umgebung interagieren.

Der grundlegende Spielkreislauf besteht aus:

1. Hof planen und gestalten.
2. Saatgut und Betriebsmittel erwerben.
3. Beete anlegen.
4. Pflanzen säen, gießen und pflegen.
5. Tiere versorgen.
6. Produkte ernten und einsammeln.
7. Waren lagern oder verarbeiten.
8. Produkte verkaufen.
9. Einnahmen investieren.
10. Den Tag freiwillig abschließen.
11. Tagesbilanz auswerten.
12. Den Hof nach eigenen Vorstellungen weiterentwickeln.

Alle Tätigkeiten sollen unmittelbar verständlich sein und visuelles Feedback liefern.

## 6. Zeitablauf und Tagesrhythmus

Der Spieler bestimmt selbst, wann ein Tag endet.

Implementiere:

- Keinen verpflichtenden Tageswechsel.
- Keine erzwungene Schlafenszeit.
- Keine Bestrafung für langes Planen.
- Pausierbaren Simulationsablauf.
- Einstellbare Spielgeschwindigkeit.
- Optionalen automatischen Tageswechsel.
- Überspringen mehrerer Tage bei sichergestellter Hofversorgung.
- Morgen-, Mittags-, Abend- und Nachtatmosphäre.
- Jahreszeiten und einen vollständigen Jahreskalender.
- Einstellbare Jahreszeitenlängen.

Wesentliche biologische und wirtschaftliche Prozesse werden kontrolliert beim Tageswechsel oder anhand klar definierter Simulationsschritte berechnet.

Verhindere, dass Spieler durch unbegrenzte Tagesdauer beliebig viele zeitabhängige Produktionszyklen auslösen und damit die Wirtschaft unbeabsichtigt aushebeln.

## 7. Ackerbau und Gartenbau

Implementiere ein vollständiges Anbausystem mit:

- Boden umgraben.
- Beete anlegen.
- Saatgut säen.
- Pflanzen gießen.
- Düngen.
- Unkraut entfernen.
- Pflanzen pflegen.
- Ernten.
- Mehrfachernten.
- Nachwachsenden Pflanzen.
- Saisonalen und mehrjährigen Pflanzen.
- Obstbäumen.
- Beerensträuchern.
- Kräutern.
- Heilpflanzen.
- Schnittblumen.
- Zierpflanzen.
- Exotischen Pflanzen.
- Pilzzucht.
- Wasserpflanzen.
- Nutzpflanzen.
- Baumschulen.

Unterschiedliche Anbauformen:

- Klassische Beete.
- Diagonale Beete.
- Hochbeete.
- Pflanzkübel.
- Frühbeete.
- Rankgitter.
- Spalierobst.
- Vertikale Gärten.
- Gewächshäuser.
- Obstwiesen.
- Weideland.

Jede Pflanzenart erhält eigene Eigenschaften, Wachstumsstadien, Wachstumsdauer, Wasserbedarf, Nährstoffbedarf, Erntemengen, Saisonbedingungen, Qualitätsparameter und Marktwerte.

## 8. Botanik, Pflanzenzucht und Genetik

Die Botanik soll ein wesentliches Alleinstellungsmerkmal des Spiels werden.

Implementiere:

- Deutsche und lateinische Pflanzennamen.
- Botanik-Almanach.
- Herbarium.
- Saatgut-Almanach.
- Pflanzenfamilien.
- Unterschiedliche Sorten derselben Pflanzenart.
- Historische Landsorten.
- Seltene Pflanzensorten.
- Saatgutgewinnung.
- Eigene Saatgutbank.
- Kontrollierte Bestäubung.
- Kreuzungen kompatibler Pflanzen.
- Genetische Merkmale.
- Vererbung über mehrere Generationen.
- Sortenstammbäume.
- Obstbaumveredelung.
- Eigene Sortennamen.
- Verkauf selbst gezüchteter Sorten.
- Botanische Forschungsaufträge.

Mögliche vererbbare Eigenschaften:

- Ertrag.
- Geschmack.
- Aroma.
- Farbe.
- Größe.
- Haltbarkeit.
- Wachstumsgeschwindigkeit.
- Krankheitsresistenz.
- Kälteresistenz.
- Hitzeresistenz.
- Wasserbedarf.
- Nährstoffbedarf.
- Marktwert.

Verwende eine nachvollziehbare, spielerisch vereinfachte Genetik mit plausiblen botanischen Grundlagen.

## 9. Boden, Fruchtfolge und Mikroklima

Jedes Beet beziehungsweise jeder relevante Bodenbereich besitzt individuelle Eigenschaften.

Berücksichtige:

- Bodenfruchtbarkeit.
- Bodenart.
- Feuchtigkeit.
- Humusgehalt.
- pH-Wert.
- Stickstoff.
- Phosphor.
- Kalium.
- Sonneneinstrahlung.
- Schatten.
- Drainage.
- Bodenverdichtung.
- Bodenerschöpfung.
- Fruchtfolge.
- Mischkulturen.
- Gründüngung.
- Brache.
- Kompost.
- Organische Dünger.

Entwickle verständliche Bodenanalysen und grafische Übersichtskarten.

Im einfachen Modus sollen zusammengefasste Bodenwerte ausreichen. Im Expertenmodus können sämtliche Einzelwerte untersucht und beeinflusst werden.

## 10. Ökosystem und Biodiversität

Entwickle ein dynamisches Hofökosystem mit:

- Bienen.
- Hummeln.
- Schmetterlingen.
- Marienkäfern.
- Vögeln.
- Regenwürmern.
- Fröschen.
- Libellen.
- Wildtieren.
- Natürlichen Schädlingen.

Implementiere:

- Bienenstöcke und Honigproduktion.
- Blühstreifen.
- Bestäubungsradien.
- Mischkultur-Boni.
- Hecken.
- Nistkästen.
- Insektenhotels.
- Teiche.
- Feuchtbiotope.
- Wildblumenwiesen.
- Natürliche Schädlingsbekämpfung.
- Biodiversitätsbewertung.
- Umwelt- und Nachhaltigkeitsbewertung.
- Freiwillige Bio- und Nachhaltigkeitszertifizierungen.

Naturnahe Gestaltung soll sowohl ästhetische als auch praktische Vorteile bieten.

## 11. Landschaftsbau und kreative Hofgestaltung

Der Spieler soll seinen Hof möglichst frei gestalten können.

Implementiere:

- Frei platzierbare Beete.
- Diagonale Ausrichtung von Beeten und Wegen.
- Unterschiedliche Objektrotationen.
- Wege aus verschiedenen Materialien.
- Zäune und Tore.
- Hecken.
- Mauern.
- Brunnen.
- Teiche.
- Wasserläufe.
- Brücken.
- Stege.
- Terrassen.
- Pavillons.
- Pergolen.
- Gartenmöbel.
- Sitzbänke.
- Gartenlaternen.
- Blumenarrangements.
- Saisonale Dekorationen.
- Eigene Gartenschilder.
- Geländeänderungen, soweit technisch sinnvoll.
- Kopieren und Verschieben kompletter Gartenbereiche.
- Speicherung eigener Gestaltungsvorlagen.

Erstelle einen komfortablen Baumodus mit Platzierungsvorschau, Kostenanzeige, Kollisionsprüfung und Rückgängig-Funktion.

Die Landschaftsgestaltung beeinflusst Hofprestige, Beliebtheit, Tourismus, Biodiversität und Erholung.

## 12. Tierhaltung und Tierzucht

Implementiere unterschiedliche Tierarten:

- Hühner.
- Kühe.
- Schafe.
- Ziegen.
- Enten.
- Gänse.
- Kaninchen.
- Alpakas.
- Pferde.
- Esel.
- Hunde.
- Katzen.
- Bienen und Hummeln.

Jedes größere Tier besitzt individuelle Eigenschaften:

- Name.
- Rasse.
- Alter.
- Geschlecht.
- Gesundheit.
- Wohlbefinden.
- Hunger.
- Durst.
- Sauberkeit.
- Charakter.
- Genetische Merkmale.
- Abstammung.
- Produktivität.
- Futterverwertung.
- Produktqualität.

Implementiere Tierzucht, Tierstammbäume, seltene Rassen, Erhaltungszucht, tiergerechte Stallungen, Weideflächen und unterschiedliche Futtermischungen.

Tierverluste durch Alter und schwere Krankheiten sollen deaktivierbar sein.

## 13. Futterwirtschaft und Kreislaufwirtschaft

Ermögliche den Anbau und die Verarbeitung eigener Futtermittel.

Dazu gehören:

- Getreide.
- Klee.
- Futterrüben.
- Heu.
- Silage.
- Individuelle Futtermischungen.
- Futtermühlen.
- Futtersilos.
- Futterlager.

Verbinde Pflanzenanbau, Tierhaltung, Verarbeitung und Kompostwirtschaft zu einem zusammenhängenden Wirtschaftskreislauf.

Mist, Pflanzenreste und geeignete Nebenprodukte können wiederverwertet werden.

Ermögliche später auch Solarenergie, Regenwassernutzung und weitere nachhaltige Energie- und Versorgungssysteme.

## 14. Bewässerung und Infrastruktur

Implementiere verschiedene Entwicklungsstufen:

- Einfache Gießkanne.
- Verbesserte Gießkannen.
- Brunnen.
- Regentonnen.
- Wasserspeicher.
- Wasserleitungen.
- Pumpen.
- Bewässerungsschläuche.
- Sprinkleranlagen.
- Automatische Bewässerung.
- Gewächshausbewässerung.
- Drainagesysteme.

Berücksichtige Wasserverbrauch, Wasserreserven, Wetter und Bewässerungsreichweiten.

Automatisierung soll insbesondere bei größeren Höfen Routinearbeiten reduzieren.

## 15. Waren, Qualität und Frische

Jede Ware besitzt relevante Eigenschaften:

- Warenart.
- Menge.
- Gewicht beziehungsweise Lagerbedarf.
- Produktionsdatum.
- Qualität.
- Frische.
- Haltbarkeit.
- Herkunft.
- Herstellungsverfahren.
- Marktwert.
- Produktionskosten.
- Lageranforderungen.

Verwende mehrere Qualitätsstufen, beispielsweise C, B, A und Premium.

Qualität entsteht durch gute Pflege, hochwertige Ausgangsmaterialien, Erfahrung, geeignete Lagerung und effiziente Verarbeitung.

Verderb und Qualitätsverlust müssen konfigurierbar sein.

## 16. Lagerung und Logistik

Implementiere spezialisierte Lager:

- Trockenlager.
- Scheunenlager.
- Kühlkammer.
- Tiefkühllager.
- Futterlager.
- Düngerlager.
- Saatgutlager.
- Silos.
- Reifekeller.
- Werkzeuglager.
- Versandlager.

Jedes Lager besitzt eigene Kapazitäten und gegebenenfalls geeignete Lagerbedingungen.

Implementiere:

- Lagerbestände.
- Lagerauslastung.
- Mindestbestände.
- Automatische Nachbestellung.
- Chargenverwaltung.
- Frischeverwaltung.
- Warenreservierung für Aufträge.
- Transportwege.
- Schubkarren.
- Handkarren.
- Transportfahrzeuge.
- Automatisierte Lagerlogistik.
- Verständliche Kapazitätswarnungen.

Die Logistik soll wirtschaftlich relevant, aber komfortabel bedienbar sein.

## 17. Dynamische Wirtschaftssimulation

Entwickle ein tatsächlich zusammenhängendes Angebot-Nachfrage-Modell.

Preise werden beeinflusst durch:

- Verfügbares Angebot.
- Kundennachfrage.
- Marktübersättigung.
- Jahreszeiten.
- Wetter.
- Qualität.
- Frische.
- Seltenheit.
- Region.
- Konkurrenz.
- Veranstaltungen.
- Wirtschaftliche Entwicklungen.
- Kaufkraft.
- Hofbekanntheit.

Simuliere Konkurrenzhöfe und lokale Gewerbebetriebe als eigenständige Marktteilnehmer.

Implementiere:

- Historische Marktpreise.
- Preisdiagramme.
- Trendpfeile.
- Marktprognosen.
- Preisverhandlungen.
- Auktionen.
- Mengenrabatte.
- Großhandel.
- Langfristige Abnahmeverträge.
- Unterschiedliche Kundengruppen.
- Regionale Preisunterschiede.
- Unterschiedliche Absatzmärkte.

Preise dürfen nicht ausschließlich zufällig schwanken. Wirtschaftliche Entwicklungen müssen nachvollziehbare Ursachen besitzen.

Verhindere unbegrenzte Gewinne durch einfache Handels- oder Produktionsschleifen.

## 18. Verkaufswege

Implementiere verschiedene Absatzkanäle:

- Versandkiste.
- Dorfmarkt.
- Stadtmarkt.
- Wochenmarkt.
- Eigener Hofladen.
- Selbstbedienungsstand.
- Stammkundschaft.
- Direktverkauf.
- Restaurants.
- Hotels.
- Floristen.
- Bäckereien.
- Feinkosthändler.
- Botanischer Fachhandel.
- Großhandel.
- Versandhandel.
- Überregionale Märkte.
- Export.
- Auktionen.
- Lieferverträge.
- Schwarzes Brett.

Jeder Absatzkanal besitzt eigene Vor- und Nachteile hinsichtlich Verkaufspreisen, Absatzmengen, Transportkosten, Arbeitsaufwand und Qualitätsanforderungen.

## 19. Produktionsketten und Wertschöpfung

Implementiere eine umfangreiche Weiterverarbeitung.

Beispiele:

- Milch zu Butter, Joghurt und Käse.
- Obst zu Saft, Marmelade, Sirup und Essig.
- Getreide zu Mehl, Brot und Backwaren.
- Kräuter zu Tee, Gewürzen und Pflegeprodukten.
- Wolle zu Garn, Kleidung und Textilien.
- Blumen zu Sträußen und Kränzen.
- Bienenwachs zu Kerzen.
- Sonnenblumen zu Speiseöl.
- Lavendel zu Duftöl und Seife.
- Gemüse zu Konserven, Soßen und Chutneys.
- Pilze zu getrockneten Spezialitäten.
- Holz zu Möbeln und Dekoration.

Produktionsstätten besitzen:

- Kapazität.
- Verarbeitungsdauer.
- Rezepte.
- Rohstoffbedarf.
- Personalbedarf.
- Energiebedarf.
- Produktionskosten.
- Wartungsbedarf.
- Ausbaustufen.
- Qualitätsboni.

Implementiere Produktionswarteschlangen, automatische Aufträge und optional komplexere Produktionsplanung.

## 20. Eigene Produktrezepte und Hofmarke

Ermögliche individuelle Produktentwicklung.

Der Spieler kann:

- Zutaten kombinieren.
- Eigene Rezepte entwickeln.
- Produkte benennen.
- Verpackungen auswählen.
- Etiketten gestalten.
- Einen Hofnamen festlegen.
- Ein Hoflogo erstellen beziehungsweise aus Vorlagen zusammenstellen.
- Eigene Produktlinien aufbauen.
- Geschenkpakete zusammenstellen.
- Premiumprodukte entwickeln.
- Rezepturen im Almanach sammeln.
- Werbung schalten.

Kundengeschmack, Qualität, Herstellungskosten, Bekanntheit und Verpackung beeinflussen die Erfolgsaussichten.

## 21. Bäuerin und persönliche Entwicklung

Die Bäuerin besitzt vier zentrale Werte:

**Gesundheit:** Wird durch Arbeit, Wetter, Krankheiten, Erholung, Ernährung und Lebensqualität beeinflusst.

**Beliebtheit:** Wird durch Beziehungen, Hofgestaltung, faire Löhne, erfüllte Aufträge und Veranstaltungen beeinflusst.

**Wissen:** Wächst durch praktische Erfahrung, Forschung, Lesen, Entdeckungen und Fortbildungen.

**Wohlstand:** Entwickelt sich durch Kapital, Sachwerte, Einkommen, Investitionen und wirtschaftlichen Erfolg.

Ergänze Fachkompetenzen:

- Gartenbau.
- Botanik.
- Pflanzenzucht.
- Tierhaltung.
- Tierzucht.
- Handwerk.
- Kochen.
- Verarbeitung.
- Handel.
- Verhandlung.
- Unternehmensführung.
- Personalführung.
- Landschaftsgestaltung.
- Forschung.

Alle Fähigkeiten können langfristig erlernt werden. Es gibt keine dauerhaft ausschließenden Talententscheidungen.

## 22. Bauernhaus, Freizeit und Lebensqualität

Implementiere ein individuell gestaltbares Bauernhaus.

Mögliche Inhalte:

- Möbel.
- Tapeten.
- Bodenbeläge.
- Zimmerpflanzen.
- Küche.
- Schlafzimmer.
- Bibliothek.
- Arbeitszimmer.
- Kleiderschrank.
- Haustiere.
- Hausausbau.
- Gartenbereiche zur Erholung.

Freizeitaktivitäten:

- Kochen.
- Lesen.
- Angeln.
- Malen.
- Blumenbinden.
- Spaziergänge.
- Gartenpflege.
- Fotografieren.
- Sammeln.

Freizeit und Lebensqualität sollen spielerische Vorteile bieten, ohne verpflichtend zu werden.

## 23. Werkzeuge und Maschinen

Implementiere unterschiedliche Werkzeuge und Entwicklungsstufen:

- Spaten.
- Hacke.
- Gießkanne.
- Sense.
- Schere.
- Rechen.
- Schaufel.
- Erntewerkzeuge.
- Schubkarre.
- Transportkarren.
- Kleine landwirtschaftliche Maschinen.
- Größere Maschinen für professionelle Betriebe.

Verbesserungen erhöhen Reichweite, Effizienz, Transportkapazität oder Arbeitsgeschwindigkeit und reduzieren Kraftaufwand.

Werkzeugverschleiß und Wartung sind optional.

## 24. Mitarbeiter und Personalmanagement

Implementiere unterschiedliche Mitarbeiter:

- Tagelöhner.
- Gartenarbeiter.
- Feldarbeiter.
- Tierpfleger.
- Lagerarbeiter.
- Produktionsmitarbeiter.
- Verkäufer.
- Lieferfahrer.
- Botaniker.
- Forscher.
- Handwerker.
- Vorarbeiter.
- Betriebsleiter.

Mitarbeiter besitzen individuelle Eigenschaften:

- Name.
- Fähigkeiten.
- Erfahrung.
- Arbeitstempo.
- Lohn.
- Motivation.
- Zufriedenheit.
- Arbeitsmoral.
- Spezialisierungen.
- Persönliche Vorlieben.

Implementiere:

- Einstellung und Entlassung.
- Teilzeit.
- Saisonarbeit.
- Ausbildung.
- Fortbildung.
- Lohnverhandlungen.
- Prämien.
- Arbeitskleidung.
- Pausenräume.
- Mitarbeiterunterkünfte.
- Arbeitsaufträge.
- Prioritäten.
- Wiederkehrende Aufgaben.
- Arbeitsbereiche.
- Automatische Teamorganisation.

Mitarbeiter sollen ihre Arbeiten sichtbar auf dem Hof durchführen, soweit technisch sinnvoll.

## 25. Gebäude und Betriebsausbau

Implementiere unterschiedliche Gebäudetypen und mehrere Ausbaustufen:

- Bauernhaus.
- Scheune.
- Kühlhaus.
- Hühnerstall.
- Kuhstall.
- Schafstall.
- Weitere Tierställe.
- Gewächshaus.
- Hofladen.
- Hofcafé.
- Werkstatt.
- Futtermühle.
- Getreidemühle.
- Käserei.
- Mosterei.
- Bäckerei.
- Einkochküche.
- Floristikwerkstatt.
- Spinnerei.
- Destillerie.
- Trocknungsanlage.
- Ölpresse.
- Forschungslabor.
- Saatgutbank.
- Logistikzentrum.
- Ferienwohnungen.
- Mitarbeitergebäude.

Gebäude sollen funktional und optisch erweiterbar sein.

Ergänze optionale Gebäudemodule wie Solaranlagen, Wassertanks, zusätzliche Lagerflächen, Kühltechnik, Heizungen, Laderampen und unterschiedliche Fassaden.

## 26. Finanzen und Unternehmensführung

Implementiere eine umfassende, aber verständliche Betriebswirtschaft.

Dazu gehören:

- Einnahmen und Ausgaben.
- Tagesgewinn.
- Liquidität.
- Vermögen.
- Verbindlichkeiten.
- Eigenkapital.
- Produktionskosten.
- Stückkosten.
- Deckungsbeiträge.
- Rentabilität.
- Kostenstellen.
- Fixkosten.
- Variable Kosten.
- Löhne.
- Steuern.
- Gebäudeunterhalt.
- Kredite.
- Zinsen.
- Tilgung.
- Leasing.
- Versicherungen.
- Förderprogramme.
- Grundstückskauf.
- Grundstückspacht.
- Gebrauchtmarkt.
- Investitionsplanung.
- Jahresabschlüsse.

Komplexe Finanzinformationen werden in optionalen Expertenansichten dargestellt.

Der Spieler darf auch ohne detailliertes Finanzwissen erfolgreich spielen können.

Vermeide endgültige Game-over-Zustände. Entwickle bei finanziellen Schwierigkeiten faire Sanierungs- und Erholungsmöglichkeiten.

## 27. Dorfleben und Beziehungen

Entwickle ein lebendiges Dorf mit eigenständigen Bewohnern und Gewerbebetrieben.

Dorfbewohner besitzen:

- Namen.
- Berufe.
- Persönlichkeit.
- Vorlieben.
- Beziehungen.
- Bedürfnisse.
- Individuelle Aufträge.

Implementiere:

- Freundschaften.
- Geschenke.
- Nachbarschaftshilfe.
- Saatguttausch.
- Werkzeugverleih.
- Dorfgeschäfte.
- Restaurants.
- Hotels.
- Bäckereien.
- Floristen.
- Molkereien.
- Landwirtschaftsgenossenschaften.
- Konkurrenzhöfe.
- Kooperationen.
- Gemeinsame Projekte.

Das Dorf entwickelt sich über mehrere Spieljahre weiter. Neue Bewohner und Unternehmen können hinzukommen.

Der Spieler kann freiwillig zur Dorfentwicklung beitragen.

## 28. Tourismus und Erlebnisbauernhof

Ermögliche alternative Einnahmequellen durch:

- Hofbesucher.
- Hofcafé.
- Ferienwohnungen.
- Hofführungen.
- Selbstpflückfelder.
- Botanische Schaugärten.
- Tierbegegnungen.
- Workshops.
- Gartenführungen.
- Saisonale Hoffeste.
- Kleine Ausstellungen.
- Landwirtschaftsmuseum.
- Naturerlebnisbereiche.

Besucherzufriedenheit hängt von Hofgestaltung, Sauberkeit, Atmosphäre, Service, Preisgestaltung und Produktqualität ab.

Auch ein kleiner, besonders schön gestalteter Hof soll wirtschaftlich erfolgreich sein können.

## 29. Wetter und Jahreszeiten

Implementiere vier atmosphärisch unterschiedliche Jahreszeiten.

Wetterarten:

- Sonnenschein.
- Bewölkung.
- Landregen.
- Starker Regen.
- Gewitter.
- Wind.
- Nebel.
- Hitze.
- Dürre.
- Frühfrost.
- Schnee.

Wetter beeinflusst:

- Wachstum.
- Wasserbedarf.
- Bodenfeuchtigkeit.
- Erntequalität.
- Tierwohl.
- Gesundheit.
- Marktpreise.
- Besucherverhalten.

Extreme Wetterfolgen sollen deaktivierbar oder abschwächbar sein.

Auch der Winter muss durch Gewächshausanbau, Forschung, Handwerk, Verarbeitung und Planung abwechslungsreich bleiben.

## 30. Veranstaltungen, Zufallsereignisse und Aufträge

Implementiere abwechslungsreiche Ereignisse:

- Erntedankfest.
- Gartenwettbewerbe.
- Tierschauen.
- Blumenwettbewerbe.
- Honigfest.
- Saatguttauschbörsen.
- Wintermarkt.
- Handwerksmesse.
- Auktionen.
- Seltene Besucher.
- Botanische Entdeckungen.
- Besondere Kundenanfragen.
- Wirtschaftliche Entwicklungen.
- Pflanzenkrankheiten.
- Tierkrankheiten.
- Förderprogramme.
- Sonderangebote.

Entwickle kleine und große Aufträge mit unterschiedlichen Auftraggebern.

Aufträge können mehrere Schritte umfassen und besondere Belohnungen freischalten.

Veranstaltungen und Aufträge bleiben freiwillig.

## 31. Forschung und Innovation

Implementiere langfristige Forschungsprojekte in folgenden Bereichen:

- Pflanzenzucht.
- Tierzucht.
- Botanik.
- Bodenverbesserung.
- Dünger.
- Futtermischungen.
- Schädlingsbekämpfung.
- Bewässerung.
- Lagerhaltung.
- Haltbarkeit.
- Lebensmittelverarbeitung.
- Energieversorgung.
- Automatisierung.
- Nachhaltigkeit.

Forschung kostet Zeit und Ressourcen und schaltet nachvollziehbare Verbesserungen frei.

Vermeide starre Forschungswege, die bestimmte Spielstile erzwingen.

## 32. Erkundung und Sammeln

Ergänze erkundbare Gebiete:

- Wälder.
- Wiesen.
- Seen.
- Flüsse.
- Alte Obstgärten.
- Verlassene Gewächshäuser.
- Historische Hofanlagen.
- Naturreservate.

Mögliche Entdeckungen:

- Wildkräuter.
- Pilze.
- Beeren.
- Seltene Pflanzen.
- Historische Saatgutsorten.
- Alte Werkzeuge.
- Rezepte.
- Baupläne.
- Sammlerstücke.

Implementiere Sammlungen, freiwillige Sammelbündel und Restaurierungsprojekte.

## 33. Grundstücke, Regionen und Expansion

Ermögliche schrittweise Erweiterung des Hofes durch neue Parzellen.

Unterschiedliche Grundstückstypen besitzen individuelle Eigenschaften.

Später können weitere Standorte in unterschiedlichen Klimaregionen hinzukommen:

- Fruchtbares Tal.
- Bergland.
- Seenlandschaft.
- Küstenregion.
- Mediterrane Region.
- Waldregion.
- Moorlandschaft.

Weitere Standorte können durch Betriebsleiter organisiert werden.

Mehrere Standorte sind freiwillig und keine Voraussetzung für langfristigen Spielfortschritt.

## 34. Betriebsplanung und Automatisierung

Entwickle komfortable Systeme für große Höfe:

- Anbauplaner.
- Jahresplanung.
- Fruchtfolgeplanung.
- Arbeitsplanung.
- Produktionsplanung.
- Wiederkehrende Aufgaben.
- Automatische Bewässerung.
- Automatische Nachsaat.
- Automatische Ernte.
- Automatische Fütterung.
- Automatische Lagerverwaltung.
- Automatische Nachbestellung.
- Automatische Verkaufsregeln.
- Mindestverkaufspreise.
- Prioritätensysteme.
- Betriebsbereiche.
- Vorarbeiter.
- Betriebsleiter.

Automatisierung soll schrittweise verfügbar werden und Routinearbeit reduzieren, ohne die manuelle Gartenarbeit abzuschaffen.

## 35. Spieloberfläche und Bedienung

Gestalte eine moderne, übersichtliche, freundliche Benutzeroberfläche, die sich harmonisch in den Alice-Greenfingers-inspirierten Grafikstil einfügt.

Die Hauptansicht enthält:

- Interaktive Hoflandschaft.
- Bäuerin.
- Werkzeugleiste.
- Geldanzeige.
- Tages- und Jahreszeitenanzeige.
- Wetteranzeige.
- Gesundheitsanzeige.
- Benachrichtigungen.
- Zugriff auf wichtige Menüs.
- Zoom- und Kamerafunktionen.

Ergänze separate Ansichten für:

- Inventar.
- Lager.
- Saatgutkatalog.
- Botanik-Almanach.
- Tier-Almanach.
- Rezept-Almanach.
- Markt-Notizbuch.
- Finanzen.
- Mitarbeiter.
- Gebäude.
- Forschung.
- Aufträge.
- Beziehungen.
- Kalender.
- Hofstatistik.
- Einstellungen.

Implementiere kontextbezogene Informationen, Tooltips, verständliche Symbole, Suchfunktionen, Filter, Favoriten, Mehrfachauswahl und frei belegbare Tastenkürzel.

Die Benutzeroberfläche darf die eigentliche Hofansicht nicht dominieren.

## 36. Tagesbilanz und Statistik

Nach jedem Tagesabschluss erscheint eine übersichtliche Tagesbilanz.

Sie enthält:

- Gesamteinnahmen.
- Gesamtausgaben.
- Tagesgewinn oder Tagesverlust.
- Aktuellen Kontostand.
- Einnahmen nach Betriebszweigen.
- Ausgaben nach Kategorien.
- Verkaufte Waren.
- Produzierte Waren.
- Geerntete Pflanzen.
- Qualitätsentwicklung.
- Marktpreisänderungen.
- Lagerauslastung.
- Mitarbeiterkosten.
- Gesundheit.
- Beliebtheit.
- Wissen.
- Wohlstand.
- Besondere Ereignisse.
- Freiwillige Empfehlungen für den nächsten Tag.

Ergänze Wochen-, Monats-, Saison- und Jahresstatistiken sowie langfristige Diagramme.

## 37. Intelligenter Hofberater

Entwickle einen optionalen, regelbasierten Hofberater, der den tatsächlichen Spielzustand analysiert.

Er erkennt beispielsweise:

- Überfüllte Lager.
- Gute Verkaufsgelegenheiten.
- Fehlende Futtermittel.
- Unversorgte Tiere.
- Trockene Beete.
- Ungünstige Fruchtfolgen.
- Unwirtschaftliche Produktionsstätten.
- Personalmangel.
- Mögliche Züchtungen.
- Sinnvolle Investitionen.
- Finanzielle Risiken.

Empfehlungen müssen nachvollziehbar sein und dürfen keine verpflichtenden Spielhandlungen auslösen.

## 38. Individuelle Sandbox-Einstellungen

Ermögliche verschiedene Voreinstellungen:

- Gemütlich.
- Ausgewogen.
- Wirtschaftsexperte.
- Kreativmodus.
- Individuell.

Folgende Mechaniken sollen einzeln konfigurierbar sein:

- Verderb.
- Dynamische Marktpreise.
- Steuern.
- Unterhaltskosten.
- Pflanzenkrankheiten.
- Tierkrankheiten.
- Tieralterung.
- Konkurrenzhöfe.
- Werkzeugverschleiß.
- Transportzeiten.
- Bodenerschöpfung.
- Nährstoffsimulation.
- Wetterrisiken.
- Mitarbeiterverwaltung.
- Kredite.
- Auftragszeitlimits.
- Gesundheitsverbrauch.
- Automatische Bewässerung.
- Spielgeschwindigkeit.
- Jahreszeitenlänge.

Ermögliche soweit sinnvoll nachträgliche Änderungen dieser Einstellungen.

## 39. Unterschiedliche Spielstarts und Spezialisierungen

Biete verschiedene Ausgangssituationen an:

- Der kleine Garten.
- Der verlassene Hof.
- Die Botanikerin.
- Die Unternehmerin.
- Der Selbstversorgerhof.
- Das Blumenparadies.
- Die alte Baumschule.
- Der verschuldete Hof.
- Kreative Sandbox.

Ermögliche beliebige Kombinationen von Spezialisierungen:

- Gemüsebau.
- Obstbau.
- Pflanzenzüchtung.
- Saatgutproduktion.
- Tierhaltung.
- Tierzucht.
- Floristik.
- Baumschule.
- Kräuteranbau.
- Feinkostproduktion.
- Handwerk.
- Tourismus.
- Forschung.
- Nachhaltige Landwirtschaft.
- Professioneller Agrarbetrieb.

Keine Spezialisierung soll verpflichtend oder grundsätzlich überlegen sein.

## 40. Langzeitmotivation und Atmosphäre

Implementiere:

- Hofchronik.
- Jahresalben.
- Persönliche Rekorde.
- Sammlungen.
- Meilensteine.
- Freiwillige Auszeichnungen.
- Tierstammbäume.
- Pflanzenstammbäume.
- Seltene Entdeckungen.
- Langfristige Forschungsprojekte.
- Individuelle Großprojekte.
- Alternde Obstbäume.
- Historische Hofentwicklung.
- Fotomodus.
- Ausblendbare Benutzeroberfläche.

Gestalte eine gemütliche Geräuschkulisse mit Naturgeräuschen, dezenten Arbeitseffekten und saisonaler Musik aus rechtlich geeigneten Quellen.

Ergänze atmosphärische Details wie Morgentau, Glühwürmchen, Schmetterlinge, animierte Regentropfen, Pfützen, fallende Blätter, Schnee und beleuchtete Fenster.

## 41. Entwicklungsstrategie

Alle beschriebenen Inhalte sind Bestandteil des langfristigen Gesamtkonzepts und sollen nicht ohne nachvollziehbaren Grund gestrichen werden.

Versuche jedoch nicht, sämtliche Systeme gleichzeitig oberflächlich zu implementieren.

Entwickle das Spiel in aufeinander aufbauenden, funktionsfähigen Versionen.

### Phase 1 – Spielbares Grundspiel

Priorisiere:

- Grafisch ansprechende Hoflandschaft.
- Alice-Greenfingers-inspirierte Perspektive und Steuerung.
- Bewegliche Bäuerin.
- Kamera und Zoom.
- Beete und diagonale Beetgestaltung.
- Werkzeuge.
- Saatgutkauf.
- Pflanzenanbau.
- Bewässerung.
- Wachstumsstadien.
- Ernte.
- Inventar.
- Lager.
- Einfacher Markt.
- Verkauf.
- Kontostand.
- Freiwilliger Tagesabschluss.
- Tagesbilanz.
- Speichern und Laden.

Diese Version muss bereits ein unterhaltsames, funktionierendes Spiel sein.

### Phase 2 – Landwirtschaft und Wirtschaft

Erweitere um:

- Dynamische Marktpreise.
- Angebot und Nachfrage.
- KI-Konkurrenzhöfe.
- Bodenqualität.
- Fruchtfolge.
- Jahreszeiten.
- Wetter.
- Tierhaltung.
- Lagerlogistik.
- Qualitätsstufen.
- Gebäudeausbau.
- Grundstückserweiterungen.
- Erste Produktionsketten.
- Betriebsstatistiken.

### Phase 3 – Tiefe und Spezialisierung

Erweitere um:

- Pflanzenzucht.
- Tierzucht.
- Genetik.
- Almanache.
- Biodiversität.
- Forschung.
- Mitarbeiter.
- Automatisierung.
- Hofladen.
- Verträge.
- Erweiterte Produktionsketten.
- Individuelle Produkte.
- Finanzmanagement.

### Phase 4 – Lebendige Spielwelt

Erweitere um:

- Dorfleben.
- Beziehungen.
- Dynamische Dorfentwicklung.
- Tourismus.
- Hofcafé.
- Ferienwohnungen.
- Veranstaltungen.
- Erkundung.
- Sammelsysteme.
- Regionale Märkte.
- Hofmarke.
- Kooperationen.
- Umfangreiche Gestaltungsmöglichkeiten.

### Phase 5 – Langfristige Sandbox und Feinschliff

Erweitere um:

- Mehrere Betriebsstandorte.
- Fortgeschrittene Unternehmensführung.
- Großprojekte.
- Weitere Pflanzen- und Tierarten.
- Vollständige Produktionsnetzwerke.
- Langzeitstatistiken.
- Modulare Inhaltserweiterungen.
- Grafikverbesserungen.
- Sounddesign.
- Balancing.
- Performanceoptimierung.
- Komfortfunktionen.
- Fehlerkorrekturen.

## 42. Verbindliche Arbeitsweise

Erstelle und pflege innerhalb des Projekts folgende Dokumentationen:

- GAME_DESIGN.md – vollständiges und aktuelles Spieldesign.
- ROADMAP.md – Entwicklungsphasen und priorisierte Aufgaben.
- ARCHITECTURE.md – technische Architektur.
- GAME_BALANCE.md – Formeln, Preise und Simulationsregeln.
- ASSET_GUIDE.md – verbindliche grafische Gestaltungsregeln.
- CHANGELOG.md – Änderungen je Version.
- TESTING.md – Tests und bekannte Fehler.
- README.md – Installation und Spielstart.
- PROJECT_STATUS.md – aktueller Entwicklungsstand, offene Aufgaben und nächste Schritte.

Nutze diese Dateien als dauerhafte Projektgrundlage, damit bei späteren Entwicklungsschritten keine bereits festgelegten Anforderungen verloren gehen.

Arbeite inkrementell.

Nach jedem Entwicklungsschritt:

1. Prüfe, ob das Spiel startet.
2. Teste die neu implementierten Funktionen.
3. Überprüfe bestehende Mechaniken auf Regressionen.
4. Behebe erkennbare Fehler.
5. Prüfe die Benutzeroberfläche visuell.
6. Aktualisiere die Projektdokumentation.
7. Halte den aktuellen Entwicklungsstand fest.
8. Sorge für eine weiterhin spielbare Version.

Verwende automatisierte Tests und, soweit verfügbar, tatsächliche Browser- und Interaktionstests.

Behaupte nicht, eine Funktion sei implementiert, wenn lediglich eine Schaltfläche, ein Platzhalter oder eine grafische Darstellung existiert.

## 43. Qualitätsanforderungen

Besonders wichtig sind:

- Ein überzeugender, eigenständiger und modernisierter Alice-Greenfingers-Grafikstil.
- Eine echte interaktive Spielwelt.
- Funktionierende Spielmechaniken.
- Nachvollziehbare Wirtschaftsprozesse.
- Liebevolle Animationen.
- Komfortable Steuerung.
- Hohe kreative Freiheit.
- Langfristige Motivation.
- Keine erzwungene Spezialisierung.
- Keine unnötige Überforderung.
- Erweiterbarkeit.
- Stabile Spielstände.
- Gute Performance.
- Verständliche deutsche Benutzeroberflächen.

Verwende keine unnötigen Platzhalter als Ersatz für fertiggestellte Funktionen.

Vorläufige Grafiken und Systeme müssen klar als solche dokumentiert und später überarbeitet werden.

## 44. Definition einer erfolgreichen ersten Version

Die erste Version gilt erst dann als erfolgreich, wenn ich tatsächlich:

- Eine Bäuerin auf einem grafisch ansprechenden Hof steuern kann.
- Beete frei und diagonal anlegen kann.
- Saatgut kaufen kann.
- Unterschiedliche Pflanzen säen kann.
- Pflanzen gießen und pflegen kann.
- Mehrere Tage freiwillig abschließen kann.
- Das Pflanzenwachstum visuell beobachten kann.
- Reife Pflanzen ernten kann.
- Waren im Inventar und Lager sehen kann.
- Waren verkaufen kann.
- Geld verdienen und ausgeben kann.
- Eine funktionierende Tagesbilanz sehen kann.
- Meinen Hof gestalten kann.
- Den Spielstand speichern kann.
- Das Spiel schließen und mit demselben Spielstand fortsetzen kann.

## 45. Beginne jetzt mit der tatsächlichen Entwicklung

Analysiere zunächst die verfügbare Entwicklungsumgebung und wähle eine geeignete technische Architektur.

Erstelle die Projektstruktur und die notwendigen Dokumentationen. Beginne anschließend unmittelbar mit der Programmierung der ersten spielbaren Version.

Bleibe nicht bei der Planung stehen.

Nutze die verfügbaren Werkzeuge zur Dateierstellung, Programmierung, Grafikerstellung, Ausführung und Qualitätssicherung.

Entwickle die erste Version so weit, wie es die verfügbare Arbeitsumgebung tatsächlich ermöglicht.

Stelle mir anschließend die ausführbare beziehungsweise startbare Spielversion, den vollständigen Quellcode, eine Startanleitung und eine nachvollziehbare Übersicht der bereits implementierten und noch offenen Funktionen bereit.

Falls technische Einschränkungen auftreten, dokumentiere diese und wähle geeignete Alternativen.

Triff kleinere Entscheidungen eigenständig. Frage nur nach, wenn eine grundlegende Entscheidung nicht sinnvoll ohne meine Beteiligung getroffen werden kann.

Das übergeordnete Ziel ist ein hochwertiges, umfangreiches und langfristig weiterentwickelbares Spiel, das den gemütlichen Charme von Alice Greenfingers mit moderner Grafik und einer außergewöhnlich tiefen Farming- und Wirtschaftssimulation verbindet.

---

# Teil II · Verbindliche Erweiterung für den Desktop

# BLOOM & PROSPER
## Deine Welt, dein Hof
### Verbindliche Erweiterung des Master-Entwicklungsauftrags

# 1. Grundlegende Projektfestlegung

Der offizielle Arbeitstitel des Spiels lautet:

**Bloom & Prosper – Deine Welt, dein Hof**

Alle Anforderungen, Spielmechaniken und Inhalte des ursprünglichen Master-Prompts bleiben grundsätzlich bestehen.

Dieser ergänzende Entwicklungsauftrag erweitert das bestehende Konzept und überschreibt ausdrücklich die bisherige Vorgabe, das Spiel primär als Browserspiel zu entwickeln.

Das Ziel ist ein hochwertiges, umfangreiches, eigenständiges Windows-Computerspiel mit langfristiger Erweiterbarkeit.

Die Entwicklung soll auf folgenden fünf zentralen Säulen aufbauen:

- **Bloom Botany:** Botanik, Pflanzenvielfalt, Genetik, Züchtungen und Forschung.
- **Bloom Economy:** Tiefgehende Wirtschaftssimulation, Handel, Wertschöpfung und Unternehmensentwicklung.
- **Bloom Intelligence:** Dynamische lokale Welt-KI, eigenständige NPCs und prozedurale Ereignisse.
- **Bloom Ecology:** Biodiversität, Ökosysteme, natürliche Kreisläufe und Nachhaltigkeit.
- **Bloom Creative:** Kreative Gartengestaltung, Landschaftsbau und individuelle Hofentwicklung.

Der grundlegende Leitgedanke bleibt:

**Maximale spielerische Tiefe bei minimalem Spielzwang.**

Es soll sich nicht um ein kleines Farming-Minigame handeln, sondern um eine umfangreiche Endlos-Sandbox, die auch nach mehreren hundert Spielstunden noch neue Entwicklungen und Herausforderungen bietet.

# 2. Verbindlicher Grafikstil

Die wichtigste grafische Referenz bleibt Alice Greenfingers beziehungsweise Alice Greenfingers 2.

Die Grafik soll den Charme und das Spielgefühl dieser Spiele bewahren, jedoch deutlich modernisiert und qualitativ verbessert werden.

Verwende:

- Liebevoll gezeichnete, eigenständige 2D-Grafik.
- Leicht schräge Draufsicht entsprechend dem grundlegenden Erscheinungsbild von Alice Greenfingers.
- Freundliche, lebendige und natürliche Farben.
- Organische Formen und harmonische Landschaften.
- Detailreiche Pflanzen, Tiere und Gebäude.
- Flüssige Charakter- und Arbeitsanimationen.
- Weiche Schatten.
- Dezente moderne Beleuchtung.
- Animierte Wasserflächen.
- Jahreszeitabhängige Landschaften.
- Wetteranimationen.
- Sichtbare Pflanzenentwicklung.
- Individuelle Wachstumsformen.
- Frei bewegliche und zoombare Kamera.
- Sichtbar arbeitende Bäuerin.
- Sichtbar arbeitende Mitarbeiter.
- Lebendige Tiere und Wildtiere.

Die Spielwelt soll einladend, gemütlich und hochwertig aussehen.

Vermeide ausdrücklich:

- Grobe Pixelgrafik.
- Minecraft-artige Darstellungen.
- Fotorealistische 3D-Grafik.
- Sterile Dashboard-Optik.
- Emojis als dauerhaften Grafikersatz.
- Farbige Rechtecke als endgültige Pflanzen- oder Gebäudegrafiken.
- Eine hauptsächlich aus Tabellen bestehende Spielwelt.
- Generische, leblose Benutzeroberflächen.

Die Benutzeroberfläche muss sich harmonisch in den Grafikstil einfügen.

Erstelle eigenständige Grafiken und Animationen. Verwende keine unrechtmäßig übernommenen Originalgrafiken bestehender Spiele.

Erstelle einen verbindlichen grafischen Styleguide, damit spätere Erweiterungen optisch einheitlich bleiben.

# 3. Native Windows-Desktop-Anwendung

Bloom & Prosper soll als eigenständige native Windows-Anwendung entwickelt werden.

Die ausführbare Datei soll lauten:

**BloomAndProsper.exe**

Das Spiel muss vollständig offline spielbar sein.

Es darf für den normalen Spielbetrieb keinen Browser, keinen lokalen Webserver, keine Internetverbindung und keine kostenpflichtigen externen APIs benötigen.

Verwende vorzugsweise:

- Godot Engine 4.x mit .NET-Unterstützung.
- C# als primäre Programmiersprache.
- Native hardwarebeschleunigte 2D-Grafik.
- Windows x64 als primäre Zielplattform.
- Git zur Versionsverwaltung.
- Eine modulare und datenorientierte Architektur.
- SQLite bei Bedarf für umfangreiche historische Daten.

Eine reine Verpackung des Browserspiels mittels Electron oder Tauri ist nicht die angestrebte langfristige Architektur.

Verwende eine andere Spielengine nur, wenn dafür ein überzeugender technischer Vorteil besteht und die Entscheidung dokumentiert wird.

Eine spätere Veröffentlichung für Linux, macOS und gegebenenfalls Steam soll architektonisch möglich bleiben.

# 4. Umgang mit bereits vorhandener Entwicklung

Falls bereits ein Browserprototyp oder eine andere Spielversion existiert:

- Analysiere den gesamten vorhandenen Projektstand.
- Sichere die vorhandene funktionierende Version.
- Überprüfe sämtliche implementierten Spielmechaniken.
- Identifiziere wiederverwendbare Grafiken, Animationen, Spieldaten und Spielregeln.
- Erstelle einen strukturierten Migrationsplan.
- Übertrage vorhandene Mechaniken schrittweise in die native Architektur.
- Erhalte sämtliche bereits implementierten Funktionen.
- Entwickle bei Bedarf eine Spielstandmigration.
- Vermeide unnötige vollständige Neuentwicklungen.

Prüfe, welche Bestandteile tatsächlich portiert werden können und welche aufgrund unterschiedlicher Technologien neu implementiert werden müssen.

# 5. Professionelle Softwarearchitektur

Trenne das Spiel konsequent in unabhängige Module:

- Grafikengine.
- Benutzeroberfläche.
- Eingabesteuerung.
- Spielweltverwaltung.
- Unabhängiger Simulationskern.
- Pflanzen- und Botaniksystem.
- Genetiksystem.
- Bodensimulation.
- Tierhaltung.
- Ökosystem.
- Wirtschaftssimulation.
- Handel.
- Lagerverwaltung.
- Produktionssystem.
- Logistik.
- Mitarbeiter-KI.
- NPC-KI.
- Ereignis-KI.
- Wetter und Klima.
- Forschung.
- Aufgaben und Verträge.
- Wegfindung.
- Audio.
- Spielstandverwaltung.
- Statistik.
- Modding.
- Automatisierte Tests.

Der Simulationskern soll möglichst unabhängig von Godot ausgeführt und getestet werden können.

Biologische, wirtschaftliche und logistische Spielregeln dürfen nicht unnötig an Grafikobjekte, Animationen oder Bildraten gekoppelt sein.

Verwende datengetriebene Definitionen für Pflanzen, Tiere, Waren, Gebäude, Rezepte, NPCs, Ereignisse und weitere Spielinhalte.

Neue Inhalte sollen möglichst ohne grundlegende Änderungen an der Spielengine hinzugefügt werden können.

# 6. Performance und langfristige Skalierbarkeit

Das Spiel muss von Anfang an für eine umfangreiche und wachsende Simulation ausgelegt werden.

Berücksichtige insbesondere:

- Multithreading.
- Thread-sichere Hintergrundberechnungen.
- Datenorientierte Programmierung.
- Effiziente Speicherstrukturen.
- Chunk-basierte Weltverwaltung.
- Räumliche Indizes.
- Object Pooling.
- Sprite-Batching.
- Textur- und Sprite-Atlanten.
- Viewport Culling.
- Simulations-Level-of-Detail.
- Ereignisbasierte Berechnungen.
- Unterschiedliche Simulationsintervalle.
- Asynchrones Laden.
- Asynchrones Speichern.
- Effiziente Wegfindung.
- Inkrementelle Statistikberechnung.
- Begrenzung unnötiger Neuberechnungen.
- Effiziente Verwaltung großer Warenbestände.
- Speicherbereinigung nicht mehr benötigter Objekte.

Verwende diese Techniken gezielt und anhand tatsächlicher Leistungsmessungen.

Erstelle nicht für jede Pflanze, jede Wareneinheit oder jedes dauerhaft simulierte Objekt zwingend eine vollständige Godot-Szene.

Verwalte große Mengen simulierter Objekte in effizienten Datenstrukturen und stelle grafische Objekte abhängig von ihrer Sichtbarkeit und ihrem tatsächlichen Bedarf dar.

Nicht thread-sichere Godot-Funktionen dürfen nicht unkontrolliert aus Hintergrundthreads aufgerufen werden.

Verhindere widersprüchliche Spielzustände durch parallele Berechnungen.

# 7. Unterschiedliche Simulationsgeschwindigkeiten

Nicht sämtliche Systeme müssen bei jedem gerenderten Bild aktualisiert werden.

Verwende geeignete Aktualisierungsintervalle:

- Grafik und Animationen entsprechend der Bildrate.
- Charakterbewegungen über feste Echtzeitschritte.
- Mitarbeiter und Transport über geeignete Arbeitsintervalle.
- Tierverhalten nach Bedarf.
- Pflanzenwachstum hauptsächlich beim Tageswechsel.
- Marktpreise bei Tageswechseln und relevanten Handelsereignissen.
- Genetik bei tatsächlichen Züchtungsereignissen.
- Statistiken bei relevanten Veränderungen.
- Entfernte Regionen in vereinfachten Simulationsschritten.
- Langfristige Projekte anhand ihrer individuellen Entwicklungszeit.

Der freiwillige Tageswechsel bleibt verbindlich.

Es gibt keine erzwungene Schlafenszeit und keinen verpflichtenden Zeitdruck.

Verhindere jedoch wirtschaftliche Exploits durch unbegrenzt wiederholbare zeitabhängige Produktionszyklen innerhalb eines einzigen Spieltages.

# 8. Langfristige Belastungs- und Performanceziele

Plane automatisierte Belastungstests für folgende ambitionierte Größenordnungen:

- 100.000 Pflanzen und Anbauobjekte.
- 5.000 Nutztiere.
- 500 Mitarbeiter.
- 1.000 Gebäude.
- 10.000 Waren-, Saatgut- und Produkttypen.
- Mehr als 100 simulierte Konkurrenzbetriebe.
- Mehrere regionale Betriebsstandorte.
- Mindestens 50 simulierte Spieljahre.
- Umfangreiche historische Wirtschafts- und Ereignisdaten.

Diese Zahlen sind langfristige Testziele und keine garantierten Leistungsgrenzen oder Anforderungen an die erste Spielversion.

Teste regelmäßig:

- CPU-Auslastung.
- GPU-Auslastung.
- Arbeitsspeicherverbrauch.
- Grafikspeicherverbrauch.
- Bildrate.
- Framezeiten.
- Ladezeiten.
- Speicherdauer.
- Spielstandgröße.
- Dauer eines Tageswechsels.
- Wegfindungsleistung.
- KI-Berechnungsdauer.
- Langfristige Stabilität.
- Wirtschaftliche Konsistenz.

Erstelle ein internes Performance-Dashboard.

Ermögliche beschleunigte Langzeitsimulationen ohne grafische Darstellung.

Optimiere anhand gemessener Engpässe.

# 9. Systemanforderungen und Grafikeinstellungen

Strebe eine gute Spielbarkeit auf gewöhnlichen modernen Windows-PCs an.

Vorläufige Entwicklungsziele:

- Windows 11 x64.
- Mindestens 8 GB Arbeitsspeicher für kleinere und normale Spielstände.
- Empfohlen 16 GB Arbeitsspeicher.
- 32 GB als mögliche Ausstattung für besonders große Spielstände.
- Unterstützung moderner integrierter und dedizierter Grafikkarten.
- Unterstützung mehrerer Prozessorkerne.
- 60 FPS als angestrebtes Standardziel.
- Unterstützung hoher Bildschirmauflösungen einschließlich 4K.

Die tatsächlichen Anforderungen werden erst anhand realer Leistungstests festgelegt.

Implementiere:

- Vollbildmodus.
- Randlosen Fenstermodus.
- Fenstermodus.
- Einstellbare Bildschirmauflösung.
- VSync.
- FPS-Limit.
- Grafikeinstellungen von Niedrig bis Ultra.
- Einstellbare Schatten.
- Wetterpartikel.
- Wasserqualität.
- Pflanzenanimationen.
- Umgebungsanimationen.
- Dynamische Beleuchtung.
- Sichtbare Wildtiere.
- UI-Skalierung.
- Unterstützung von Ultrawide-Monitoren.

Grafikqualität und Simulationstiefe müssen unabhängig voneinander einstellbar sein.

# 10. Lokale Spielstandverwaltung

Verwende eine professionelle lokale Spielstandverwaltung statt Browser-Speicherung.

Implementiere:

- Mehrere unabhängige Spielprofile.
- Manuelle Speicherung.
- Automatische Speicherung.
- Rotierende Sicherungskopien.
- Spielstandversionierung.
- Migration älterer Spielstände.
- Integritätsprüfung.
- Wiederherstellungsoptionen.
- Import und Export.
- Komprimierung großer Spielstände.
- Möglichst atomare Speichervorgänge.
- Konsistente Speicherung paralleler Simulationszustände.
- Vorschaubilder.
- Informationen über Spieljahr, Hofgröße und Spielzeit.

Verwende einen geeigneten Windows-Benutzerdatenordner, beispielsweise:

%LOCALAPPDATA%\BloomAndProsper\

Updates dürfen vorhandene Spielstände nicht unbeabsichtigt löschen.

Prüfe SQLite für umfangreiche historische Wirtschaftsstatistiken und strukturierte Datenbestände.

Speichere auch sämtliche relevanten KI-Zustände, NPC-Erinnerungen, laufenden Ereignisketten und Zufallsgeneratorzustände.

# 11. Lebendige und individuelle Pflanzen

Pflanzen derselben Art und Sorte sollen nicht immer vollkommen identisch aussehen und sich identisch entwickeln.

Implementiere:

- Individuelle Wuchshöhen.
- Unterschiedliche Wuchsformen.
- Unterschiedliche Fruchtgrößen.
- Farbvariationen.
- Sichtbare Blütenbildung.
- Sichtbare Fruchtbildung.
- Sichtbare Reifung.
- Bewegung der Pflanzen im Wind.
- Sichtbare Wassermangelerscheinungen.
- Sichtbare Nährstoffmangelerscheinungen.
- Regeneration nach schlechter Pflege.
- Unterschiedliche Blühzeiten.
- Unterschiedliche Erntemengen.
- Natürliche Ausbreitung geeigneter Pflanzen.
- Verwilderung ungenutzter Gartenbereiche.
- Seltene Mutationen.
- Besondere Exemplare für Pflanzenwettbewerbe.

Die Eigenschaften ergeben sich aus Genetik, Boden, Wetter, Pflege, Pflanzenalter und kontrolliertem Zufall.

Grafische Variationen sollen ressourceneffizient erzeugt werden.

# 12. Botanischer Pflanzen- und Garteninspektor

Beim Anklicken einer Pflanze soll ein übersichtliches Informationsfenster erscheinen.

Mögliche Informationen:

- Deutscher Pflanzenname.
- Lateinischer Pflanzenname.
- Sorte.
- Pflanzenfamilie.
- Pflanzenalter.
- Generation.
- Abstammung.
- Wachstumsstadium.
- Gesundheit.
- Wasserversorgung.
- Nährstoffversorgung.
- Sonneneinstrahlung.
- Fruchtreife.
- Ertragspotenzial.
- Voraussichtliche Erntemenge.
- Voraussichtlicher Erntezeitpunkt.
- Erwartete Qualität.
- Möglichkeit der Saatgutgewinnung.
- Genetische Besonderheiten.
- Einfluss benachbarter Pflanzen.
- Einfluss von Bestäubern.
- Pflegeempfehlungen.

Ergänze verständliche Bodenanalysen und grafische Übersichtskarten für Wasserbedarf, Nährstoffe, Fruchtbarkeit, Sonneneinstrahlung und weitere relevante Eigenschaften.

Im einfachen Modus sollen wenige verständliche Werte ausreichen.

Experten können detaillierte botanische Informationen abrufen.

# 13. Individuelle Tierpersönlichkeiten

Tiere sollen eigene Charaktere und Verhaltensweisen entwickeln.

Implementiere:

- Neugierige Tiere.
- Schüchterne Tiere.
- Ruhige Tiere.
- Verspielte Tiere.
- Unterschiedliche Futtervorlieben.
- Bevorzugte Schlafplätze.
- Bevorzugte Weideplätze.
- Gewohnheiten.
- Vertrauen zur Bäuerin.
- Beziehungen zu anderen Tieren.
- Individuelle Reaktionen auf Pflege.
- Unterschiedliche Tagesabläufe.

Tierhaltung soll nicht ausschließlich aus Produktionswerten und Statusanzeigen bestehen.

Der Spieler soll eine emotionale Beziehung zu seinen Tieren entwickeln können.

# 14. Umfangreiches Gartendesign-System

Erweitere die kreative Hofgestaltung um zahlreiche Gartenstile.

Beispiele:

- Englischer Bauerngarten.
- Französischer Nutzgarten.
- Mediterraner Garten.
- Japanisch inspirierter Garten.
- Naturgarten.
- Barockgarten.
- Klostergarten.
- Botanischer Garten.
- Rosengarten.
- Tropischer Garten.
- Historischer Obstgarten.
- Moderner Landschaftsgarten.

Alle Stile lassen sich frei kombinieren.

Implementiere:

- Diagonale Beete.
- Diagonale Wege.
- Organische Beetformen.
- Unterschiedliche Rotationen.
- Symmetrische Gartenanlagen.
- Freie Landschaftsgestaltung.
- Rankbögen.
- Formschnitt.
- Rosenanlagen.
- Natursteinmauern.
- Wasserläufe.
- Teiche.
- Brücken.
- Pavillons.
- Individuelle Gartenbeschriftungen.
- Themenbereiche.
- Gestaltungsvorlagen.
- Kopierbare Gartenabschnitte.
- Rückgängig-Funktion.
- Bauvorschau.

Gestaltung soll ein eigenständiger und wirtschaftlich relevanter Spielbereich sein.

# 15. Mehrdimensionales Hofbewertungssystem

Bewerte den Hof nach unterschiedlichen, voneinander unabhängigen Kriterien:

- Gartengestaltung.
- Wirtschaftlichkeit.
- Tierwohl.
- Biodiversität.
- Innovation.
- Ansehen.
- Nachhaltigkeit.
- Produktqualität.
- Besucherzufriedenheit.
- Mitarbeiterzufriedenheit.
- Botanische Vielfalt.
- Regionale Bedeutung.

Ermögliche freiwillige Auszeichnungen, beispielsweise:

- Botanisches Paradies.
- Bienenfreundlicher Hof.
- Ausgezeichneter Garten.
- Regionale Manufaktur.
- Vorbildlicher Tierzuchtbetrieb.
- Nachhaltiger Musterbetrieb.
- Innovativer Forschungsbetrieb.

Ein Hof muss nicht alle Kategorien maximieren.

Unterschiedliche Spielweisen sollen unterschiedliche Formen des Erfolgs ermöglichen.

# 16. Simulierte Verbraucher und Kundengruppen

Erweitere die dynamische Wirtschaft um unterschiedliche Verbrauchergruppen.

Beispiele:

- Familien.
- Feinschmecker.
- Umweltbewusste Kunden.
- Hobbygärtner.
- Pflanzensammler.
- Gastronomen.
- Touristen.
- Wohlhabende Kunden.
- Großhändler.
- Botanische Fachhändler.
- Regionale Unternehmen.

Jede Kundengruppe besitzt eigene:

- Preisvorstellungen.
- Qualitätsanforderungen.
- Produktvorlieben.
- Kaufkraft.
- Kaufgewohnheiten.
- Mengenanforderungen.
- Nachhaltigkeitspräferenzen.
- Reaktionen auf neue Produkte.
- Reaktionen auf Markttrends.

Die Nachfrage soll aus diesen simulierten Bedürfnissen entstehen.

Bevölkerungsentwicklung, Tourismus, Wohlstand und gesellschaftliche Trends verändern das Kaufverhalten langfristig.

Dadurch sollen echte Marktlücken und wirtschaftliche Spezialisierungsmöglichkeiten entstehen.

# 17. Individuelle Produkteigenschaften

Ergänze die allgemeinen Qualitätsstufen durch individuelle Qualitätsprofile.

Je nach Produkt können folgende Eigenschaften relevant sein:

- Geschmack.
- Aroma.
- Frische.
- Haltbarkeit.
- Natürlichkeit.
- Optik.
- Verpackung.
- Nachhaltigkeit.
- Seltenheit.
- Kundenbewertung.
- Herkunft.
- Herstellungsverfahren.

Eigene Produkte und Rezepturen sollen sich nachvollziehbar voneinander unterscheiden.

Kundenbewertungen liefern Hinweise auf Verbesserungsmöglichkeiten.

Erfolgreiche Produkte können eine eigene Bekanntheit entwickeln, unabhängig vom allgemeinen Ansehen des Hofes.

Ermögliche langfristige Produktmarken, saisonale Editionen, individuelle Geschenkpakete und Premiumprodukte.

# 18. Dynamische Dorfzeitung, Radio und Hofcomputer

Entwickle eine regelmäßig erscheinende Dorfzeitung mit dem vorläufigen Namen:

**Der Talbote**

Die Zeitung berichtet über tatsächliche Entwicklungen innerhalb der simulierten Spielwelt.

Mögliche Inhalte:

- Marktberichte.
- Preisentwicklungen.
- Wettervorhersagen.
- Dorfgeschichten.
- Forschungsergebnisse.
- Neue Unternehmen.
- Konkurrenzbetriebe.
- Seltene Züchtungen.
- Regionale Auszeichnungen.
- Veranstaltungen.
- Wirtschaftliche Entwicklungen.
- Neue Handelsmöglichkeiten.
- Grundstücksangebote.
- Kundeninteressen.
- Stellenanzeigen.
- Historische Rückblicke.

Ergänze ein Radio mit Nachrichten, Wetterinformationen und Veranstaltungshinweisen.

Ein später verfügbarer Hofcomputer ermöglicht:

- Bestellungen.
- Kundenverwaltung.
- Betriebsstatistiken.
- Marktanalysen.
- Produktionsplanung.
- Automatisierungsregeln.
- Personalplanung.
- Verwaltung mehrerer Standorte.

Die Informationen müssen aus dem tatsächlichen Spielzustand erzeugt werden.

# 19. Restaurierung und historische Entdeckungen

Neue Grundstücke sollen nicht ausschließlich aus leeren Flächen bestehen.

Mögliche Besonderheiten:

- Verfallene Gewächshäuser.
- Historische Obstgärten.
- Alte Wirtschaftsgebäude.
- Überwucherte Gärten.
- Verschüttete Brunnen.
- Verlassene Baumschulen.
- Historische Mauern.
- Alte Werkstätten.

Beim Restaurieren können entdeckt werden:

- Vergessene Rezepte.
- Historische Baupläne.
- Botanische Aufzeichnungen.
- Seltene Saatgutsorten.
- Alte Werkzeuge.
- Historische Pflanzenzüchtungen.
- Besondere Obstbäume.
- Sammlerstücke.

Entdeckungen sollen teilweise prozedural erzeugt werden und vom jeweiligen Spielstand abhängen.

# 20. Eigener botanischer Schaugarten

Ermögliche den Aufbau eines professionellen botanischen Gartens als langfristiges Großprojekt.

Mögliche Themenbereiche:

- Heilpflanzen.
- Historische Nutzpflanzen.
- Alte Landsorten.
- Rosen.
- Exotische Pflanzen.
- Tropische Gewächshäuser.
- Schmetterlingsgärten.
- Wasserpflanzen.
- Eigene Pflanzenzüchtungen.
- Obstsortensammlungen.
- Seltene Zierpflanzen.

Besucher können:

- Eintritt bezahlen.
- Pflanzen bewundern.
- An Führungen teilnehmen.
- Saatgut kaufen.
- Pflanzen erwerben.
- Workshops besuchen.
- Das Hofcafé nutzen.

Die Attraktivität ergibt sich aus Pflanzenvielfalt, Seltenheit, Gestaltung, Pflegezustand, Infrastruktur und Bekanntheit.

Auch kleine botanische Spezialgärten sollen erfolgreich sein können.

# 21. Mehrjährige Entwicklungsprozesse

Bestimmte Spielsysteme sollen sich über mehrere Spieljahre organisch entwickeln.

Beispiele:

- Obstbäume wachsen und verändern ihren Ertrag.
- Rebstöcke entwickeln sich.
- Käse reift.
- Pflanzenzüchtungen stabilisieren sich.
- Tierzuchtlinien entwickeln besondere Merkmale.
- Naturteiche gewinnen an Artenvielfalt.
- Mitarbeiter sammeln Erfahrung.
- Böden werden langfristig verbessert.
- Hofmarken gewinnen Bekanntheit.
- Gehölze und historische Gärten wachsen heran.
- Dorfbewohner und Unternehmen verändern sich.
- Geschäftsbeziehungen entwickeln sich.

Die Entwicklung soll sichtbar und nachvollziehbar sein.

Ein alter Hof soll sich anders anfühlen als ein gerade neu gegründeter Betrieb.

# 22. Komfortable Arbeitswarteschlangen

Das direkte, komfortable Arbeiten der Bäuerin im Stil von Alice Greenfingers bleibt ein zentraler Bestandteil des Spiels.

Implementiere eine flexible Arbeitswarteschlange.

Der Spieler kann beispielsweise nacheinander folgende Aufträge vergeben:

- Beete umgraben.
- Saatgut säen.
- Pflanzen gießen.
- Pflanzen pflegen.
- Ernten.
- Waren transportieren.
- Tiere füttern.
- Produkte einsammeln.
- Werkzeuge holen.
- Ausruhen.

Die Bäuerin führt diese Aufgaben sichtbar aus.

Währenddessen kann der Spieler weitere Tätigkeiten planen, Warenpreise überprüfen, Gebäude platzieren oder den Hof gestalten.

Arbeitsaufträge müssen:

- Veränderbar sein.
- Verschiebbar sein.
- Priorisierbar sein.
- Abbrechbar sein.
- Zusammengefasst werden können.
- Auf mehrere Beete anwendbar sein.
- Auf Mitarbeiter übertragbar sein.

Ergänze intelligente Wegfindung und verständliche Hinweise, wenn eine Aufgabe nicht ausgeführt werden kann.

# 23. Sichtbare Logistik

Waren sollen, soweit es für Spielmodus und Performance sinnvoll ist, sichtbar auf dem Hof transportiert werden.

Mitarbeiter bewegen:

- Körbe.
- Kisten.
- Säcke.
- Werkzeuge.
- Futtermittel.
- Ernteprodukte.
- Produktionsmaterialien.
- Fertigprodukte.

Die Platzierung von Wegen, Lagern und Produktionsstätten beeinflusst die Transporteffizienz.

Implementiere Schubkarren, Handkarren und weitere geeignete Transportmittel.

Im vereinfachten Spielmodus darf die Logistik stärker abstrahiert werden.

Die sichtbare Darstellung muss jedoch konsistent mit den tatsächlichen Lager- und Warenbeständen bleiben.

# 24. Individuelle Startwelten

Ergänze unterschiedliche Karten und Ausgangsregionen.

Beispiele:

**Sonnental:** Fruchtbare Böden, mildes Klima und vielseitiger Gemüsebau.

**Seegarten:** Seenlandschaft, Wasserressourcen und Tourismus.

**Bergwiesen:** Tierhaltung, seltene Kräuter und Bergprodukte.

**Sonnenküste:** Mildes Klima, exotische Pflanzen und Obstbau.

**Waldlichtung:** Pilzzucht, Beeren und Baumschulen.

**Alter Gutshof:** Restaurierung, historische Gebäude und alte Pflanzensorten.

Weitere Karten können später ergänzt werden.

Die Regionen unterscheiden sich hinsichtlich:

- Geländeform.
- Bodenart.
- Bodenfruchtbarkeit.
- Klima.
- Wasserverfügbarkeit.
- Grundstückspreisen.
- Infrastruktur.
- Bevölkerung.
- Konkurrenzbetrieben.
- Handelsmöglichkeiten.
- Historischen Besonderheiten.

Plane optional prozedural generierte Startwelten mit reproduzierbaren Welt-Seeds.

# 25. Individuell einstellbarer Realismus

Die Simulationstiefe soll für jeden wichtigen Spielbereich unabhängig einstellbar sein.

Beispielsweise:

- Botanik und Genetik.
- Boden und Nährstoffe.
- Tierhaltung.
- Wirtschaft und Finanzen.
- Lager und Logistik.
- Mitarbeiterverwaltung.
- Wetter und Klima.
- Ökosystem.
- NPC-KI.
- Ereignis-KI.
- Forschung.

Biete jeweils die Stufen Einfach, Normal und Experte an, sofern sinnvoll.

Ermögliche beispielsweise anspruchsvolle Pflanzenzüchtung bei gleichzeitig vereinfachter Buchhaltung.

Spieler sollen komplexe Systeme einzeln aktivieren, deaktivieren oder vereinfachen können.

Änderungen während eines laufenden Spielstandes sollen möglich sein, soweit sie technisch konsistent umgesetzt werden können.

# 26. Atmosphäre und räumliche Geräusche

Entwickle eine lebendige, räumlich wahrnehmbare Geräuschkulisse.

Beispiele:

- Summende Bienen.
- Vogelgesang.
- Wind in Bäumen.
- Plätschernde Brunnen.
- Frösche am Teich.
- Hühner.
- Kühe.
- Schafe.
- Regen.
- Gewitter.
- Schrittgeräusche.
- Gießgeräusche.
- Erntearbeiten.
- Handwerksarbeiten.
- Maschinen.
- Marktgeschehen.
- Geräusche im Bauernhaus.

Geräusche verändern sich abhängig von Standort, Entfernung, Wetter und Jahreszeit.

Ergänze:

- Saisonale Musik.
- Morgentau.
- Glühwürmchen.
- Schmetterlinge.
- Fallende Blätter.
- Pfützen.
- Schneedecken.
- Beleuchtete Fenster.
- Dezente Nachtbeleuchtung.

Verwende ausschließlich rechtlich geeignete Audioinhalte.

# 27. Keine sinnlosen Sackgassen

Alle wichtigen Spielmechaniken sollen langfristig relevant bleiben.

Vermeide, dass ältere Pflanzen, einfache Werkzeuge, kleine Gebäude und gewöhnliche Produkte vollständig nutzlos werden.

Beispiele:

- Minderwertige Ernten können verarbeitet oder kompostiert werden.
- Alte Gebäude können restauriert oder umgenutzt werden.
- Gewöhnliche Pflanzensorten können durch Züchtungen neue Bedeutung gewinnen.
- Kleine Betriebe können über Premiumprodukte erfolgreich sein.
- Handarbeit kann neben Automatisierung bestehen bleiben.
- Historische Tierrassen können besondere Nischen bedienen.

Spielerfolg darf nicht ausschließlich an der Größe des Hofes gemessen werden.

# 28. Bloom Intelligence – lokale dynamische Welt-KI

Entwickle eine eigenständige lokale Welt-KI mit dem internen Namen:

**Bloom Intelligence**

Dieses System ist eines der wichtigsten Alleinstellungsmerkmale des gesamten Spiels.

Die Welt darf nicht hauptsächlich auf statischen Zufallsereignissen, vorgefertigten Ereignisketten und immer gleichen Aufträgen basieren.

Stattdessen soll sich die Welt durch das Zusammenspiel ihrer simulierten Systeme eigenständig entwickeln.

Jeder Spielstand soll eine individuelle Geschichte hervorbringen.

Die lokale KI muss vollständig offline funktionieren.

Sie benötigt keine verpflichtenden Cloud-Dienste, keine kostenpflichtigen KI-APIs und keine permanente Internetverbindung.

# 29. Zentraler AI Director

Implementiere einen intelligenten Ereignisregisseur, der regelmäßig den aktuellen und historischen Weltzustand analysiert.

Berücksichtige:

- Spieljahr.
- Jahreszeit.
- Wetter.
- Klima.
- Wirtschaftliche Entwicklungen.
- Angebot und Nachfrage.
- Regionale Marktpreise.
- Finanzielle Situation des Spielers.
- Hofgröße.
- Infrastruktur.
- Pflanzenarten.
- Pflanzenzüchtungen.
- Tierbestände.
- Tierzuchtlinien.
- Mitarbeiter.
- Produktionsstätten.
- Lagerbestände.
- Kundenverhalten.
- Geschäftsbeziehungen.
- Konkurrenzbetriebe.
- Dorfentwicklung.
- Tourismus.
- Biodiversität.
- Forschung.
- Historische Ereignisse.
- Spielverhalten.
- Spielereinstellungen.
- Bisherige Ereignishäufigkeit.

Der Ereignisregisseur soll mögliche Entwicklungen bewerten, kombinieren, gewichten und auslösen.

Unterscheide zwischen:

- Ereignissen, die organisch aus der Simulation entstehen.
- Prozedural generierten Gelegenheiten.
- Seltenen unabhängigen Überraschungen.
- Langfristigen Entwicklungen.
- Reaktionen auf Entscheidungen von Spielern und NPCs.

Der AI Director soll bestehende kausale Zusammenhänge nicht durch willkürliche Eingriffe zerstören.

# 30. Prozedurales Ereignissystem

Entwickle ein datengetriebenes Ereignissystem, das dynamische Ereignisse aus modularen Komponenten erzeugt.

Ein Ereignis kann folgende Bestandteile besitzen:

- Eindeutige ID.
- Kategorie.
- Ursache.
- Auslöser.
- Voraussetzungen.
- Ausschlussbedingungen.
- Beteiligte NPCs.
- Betroffene Betriebe.
- Betroffene Regionen.
- Betroffene Pflanzen.
- Betroffene Tiere.
- Betroffene Waren.
- Ressourcenbedarf.
- Eintrittswahrscheinlichkeit.
- Priorität.
- Seltenheit.
- Beginn.
- Dauer.
- Auswirkungen.
- Entscheidungsmöglichkeiten.
- Kurzfristige Konsequenzen.
- Langfristige Konsequenzen.
- Mögliche Folgeereignisse.
- Abklingzeit.
- Wiederholungsbeschränkung.
- Dynamisch erzeugte Beschreibung.

Ermögliche zahlreiche sinnvolle Kombinationen, statt für jedes Ereignis eine vollständige individuelle Geschichte fest zu programmieren.

Ereignisse sollen nicht nur unterschiedliche Texte besitzen, sondern unterschiedliche tatsächliche Ursachen, Beteiligte, Auswirkungen und Entwicklungsmöglichkeiten.

# 31. Dynamische Ereigniskategorien

Berücksichtige insbesondere folgende Ereignisbereiche:

- Landwirtschaft.
- Botanik.
- Pflanzenzucht.
- Tierhaltung.
- Tierzucht.
- Natur.
- Biodiversität.
- Wetter.
- Klima.
- Dorfleben.
- Handel.
- Wirtschaft.
- Konkurrenz.
- Forschung.
- Innovation.
- Personal.
- Tourismus.
- Infrastruktur.
- Grundstücke.
- Historische Entdeckungen.
- Kundenverhalten.
- Gesellschaftliche Trends.
- Regionale Entwicklungen.
- Persönliche Geschichten.
- Seltene Überraschungen.

Positive, neutrale und negative Ereignisse sollen ausgewogen auftreten.

Nicht jeder Spieltag benötigt ein Ereignis.

# 32. Dynamische Ereignisketten und emergente Geschichten

Ereignisse sollen sich gegenseitig beeinflussen und weitere Entwicklungen verursachen.

Beispiel:

Eine besonders aromatische Erdbeerzüchtung entsteht auf dem Hof.

Ein Restaurant entdeckt die Sorte und entwickelt daraus eine neue Nachspeise.

Die Nachspeise gewinnt an Beliebtheit.

Die Dorfzeitung berichtet darüber.

Die Nachfrage steigt.

Neue Händler interessieren sich für die Erdbeeren.

Ein Konkurrenzbetrieb passt seine Anbaustrategie an.

Eine Baumschule bietet einen Kooperationsvertrag an.

Die Gemeinde veranstaltet möglicherweise erstmals ein Erdbeerfest.

Diese Abfolge darf nicht als festes Skript implementiert werden.

Das System muss aus den tatsächlichen Entscheidungen, Bedürfnissen, Wahrscheinlichkeiten und wirtschaftlichen Entwicklungen vergleichbare Geschichten erzeugen können.

In einem anderen Spielstand kann dieselbe Züchtung vollkommen andere Entwicklungen auslösen oder unentdeckt bleiben.

Ereignisketten können sich über Tage, Jahreszeiten und mehrere Spieljahre erstrecken.

Sie können sich verzweigen, miteinander verbinden oder ohne weitere Folgen enden.

# 33. Eigenständige NPC-KI

Wichtige Dorfbewohner, Händler, Unternehmer, Kunden und Mitarbeiter erhalten eigene Entscheidungsmodelle.

NPCs besitzen je nach Typ:

- Persönlichkeit.
- Ziele.
- Bedürfnisse.
- Finanzielle Mittel.
- Ressourcen.
- Vorlieben.
- Beziehungen.
- Erfahrungen.
- Erinnerungen.
- Fähigkeiten.
- Risikobereitschaft.
- Kooperationsbereitschaft.
- Innovationsfreude.
- Wirtschaftliche Interessen.
- Kurzfristige Planungen.
- Langfristige Planungen.

Verwende geeignete Verfahren wie Utility AI, Zustandsmaschinen, zielorientierte Entscheidungsmodelle oder andere ressourceneffiziente Methoden.

NPCs sollen selbstständig Entscheidungen treffen können, ohne dass der Spieler entsprechende Aktionen auslöst.

Das Dorf soll nicht lediglich auf den Spieler reagieren, sondern mit jedem relevanten Simulationsschritt eine eigene Entwicklung durchlaufen.

# 34. Intelligente Konkurrenzbetriebe

Nachbarhöfe und andere Unternehmen sollen eigenständige simulierte Betriebe sein.

Sie besitzen:

- Namen.
- Besitzer.
- Grundstücke.
- Gebäude.
- Kapital.
- Warenbestände.
- Mitarbeiter.
- Spezialisierungen.
- Produktionskapazitäten.
- Geschäftsstrategien.
- Investitionsziele.
- Kreditverpflichtungen.
- Geschäftsbeziehungen.

Konkurrenzbetriebe können:

- Grundstücke erwerben.
- Grundstücke pachten.
- Gebäude errichten.
- Mitarbeiter einstellen.
- Mitarbeiter entlassen.
- Waren produzieren.
- Neue Produkte entwickeln.
- Preise anpassen.
- Kredite aufnehmen.
- Investieren.
- Lieferverträge abschließen.
- Kooperationen eingehen.
- Geschäftsfelder wechseln.
- Auf Nachfrageänderungen reagieren.
- Wirtschaftliche Schwierigkeiten erleben.
- Betriebsteile verkaufen.
- Sanierungsmaßnahmen durchführen.

Sämtliche Entscheidungen müssen den tatsächlich verfügbaren Ressourcen und verbindlichen Spielregeln entsprechen.

Konkurrenzbetriebe dürfen nicht beliebig Geld oder Waren aus dem Nichts erzeugen.

Entfernte Betriebe können abstrahiert simuliert werden, müssen jedoch wirtschaftlich konsistent bleiben.

# 35. Gedächtnis der Spielwelt

Implementiere ein dauerhaftes strukturiertes Weltgedächtnis.

Speichere relevante Informationen über:

- Erfolgreiche Geschäftsbeziehungen.
- Gescheiterte Geschäftsbeziehungen.
- Frühere Ernteausfälle.
- Historische Marktpreise.
- Besondere Produkte.
- Wettbewerbe.
- Beziehungen zu Dorfbewohnern.
- Spielerentscheidungen.
- NPC-Entscheidungen.
- Wetterextreme.
- Wirtschaftliche Krisen.
- Landschaftsveränderungen.
- Pflanzenzüchtungen.
- Tierzuchtlinien.
- Historische Dorfentwicklung.

NPCs sollen sich an wichtige frühere Interaktionen erinnern können.

Ein langjähriger zufriedener Geschäftspartner könnte beispielsweise bessere Vertragsbedingungen anbieten oder bei finanziellen Schwierigkeiten Unterstützung leisten.

Verwende begrenzte, gewichtete und zusammengefasste Erinnerungen, damit der Speicherbedarf nicht unbegrenzt wächst.

Relevante langfristige Erinnerungen sollen erhalten bleiben.

# 36. Dynamische regionale Wirtschaftsentwicklung

Die regionale Wirtschaft soll sich nicht ausschließlich durch zufällige Preisänderungen verändern.

Simuliere nachvollziehbare Entwicklungen wie:

- Regionale Dürre.
- Ernteausfälle.
- Überproduktion.
- Neue Unternehmen.
- Neue Supermärkte.
- Neue Molkereien.
- Tourismusboom.
- Neue Ernährungstrends.
- Steigende Energiepreise.
- Sinkende Transportkosten.
- Bevölkerungswachstum.
- Wirtschaftliche Abschwünge.
- Forschungserfolge.
- Infrastrukturprojekte.
- Neue Förderprogramme.
- Neue Absatzmärkte.
- Veränderungen der Kaufkraft.

Auswirkungen müssen möglichst aus dem tatsächlichen Wirtschaftsmodell entstehen.

Beispiel:

Eine regionale Dürre verringert Ernteerträge.

Das Warenangebot sinkt.

Bei gleichbleibender Nachfrage steigen die Marktpreise.

Andere Betriebe reagieren mit Investitionen, veränderten Anbauentscheidungen oder Importen.

Die Wirtschaft darf nicht ausschließlich aus willkürlich vergebenen Preisboni und zufälligen Multiplikatoren bestehen.

# 37. Prozedurale Aufträge und Kundenwünsche

Generiere Aufträge aus tatsächlichen Bedürfnissen von Dorfbewohnern, Unternehmen, Händlern und anderen Marktteilnehmern.

Berücksichtige:

- Warenverfügbarkeit.
- Produktionsmöglichkeiten.
- Jahreszeit.
- Qualität.
- Preisentwicklung.
- Kundenpräferenzen.
- Geschäftsbeziehungen.
- Unternehmensziele.
- Regionale Nachfrage.
- Verfügbare Budgets.
- Transportmöglichkeiten.
- Aktuelle Ereignisse.
- Frühere Lieferungen.
- Verlässlichkeit des Spielers.

Aufträge können enthalten:

- Individuelle Warenkombinationen.
- Besondere Züchtungen.
- Qualitätsanforderungen.
- Mengen.
- Individuelle Vergütungen.
- Verhandlungsmöglichkeiten.
- Mehrstufige Lieferungen.
- Optionale Folgeaufträge.
- Langfristige Geschäftsbeziehungen.

Aufträge müssen plausibel und erfüllbar sein.

Lieferfristen müssen zu den tatsächlichen Produktionsmöglichkeiten passen und konfigurierbar sein.

Aufträge bleiben grundsätzlich freiwillig.

# 38. Dynamische Kommunikation

Generiere folgende Inhalte aus dem tatsächlichen Weltzustand:

- Dorfzeitungen.
- Marktberichte.
- Wetterberichte.
- Persönliche Briefe.
- NPC-Gespräche.
- Geschäftsangebote.
- Einladungen.
- Wettbewerbsberichte.
- Forschungsergebnisse.
- Jahresrückblicke.
- Regionale Nachrichten.
- Kundenbewertungen.
- Danksagungen.
- Persönliche Geschichten.
- Warnungen.
- Gerüchte, die als solche erkennbar sind.

Entwickle zunächst ein umfangreiches prozedurales Textsystem mit kontextabhängigen Vorlagen, variablen Textbausteinen, individuellen NPC-Ausdrucksweisen und Bezug zu früheren Ereignissen.

Vermeide ständige Textwiederholungen.

Nachrichten müssen mit dem tatsächlichen Spielzustand übereinstimmen.

# 39. Seltene und außergewöhnliche Ereignisse

Einige Ereignisse sollen auch nach vielen Spieljahren noch überraschen können.

Beispiele:

- Verschollene Saatgutsorten.
- Außergewöhnliche Pflanzenmutationen.
- Seltene Tiermerkmale.
- Historische Funde.
- Reisende Botaniker.
- Besondere Händler.
- Wandernde Bienenschwärme.
- Ungewöhnliche Wetterphänomene.
- Überraschende Grundstücksangebote.
- Seltene Forschungsentdeckungen.
- Ungewöhnliche Geschäftsmöglichkeiten.
- Besondere Kunden.
- Unerwartete Kooperationen.

Nicht jeder Spieler muss jemals sämtliche Ereignisse erleben.

Vermeide einen verpflichtenden Sammlungszwang.

Seltene Ereignisse sollen nachvollziehbar in die Welt eingebunden sein.

# 40. Adaptive Spielwelt

Die lokale KI soll unterschiedliche Spielweisen erkennen und unterstützen.

Berücksichtige, ob der Spieler bevorzugt:

- Gärtnert.
- Pflanzen züchtet.
- Tiere hält.
- Den Hof gestaltet.
- Wirtschaftlich expandiert.
- Forschung betreibt.
- Produkte entwickelt.
- Handel betreibt.
- Tourismus organisiert.
- Historische Gebäude restauriert.

Erzeuge passende Gelegenheiten, ohne den Spieler dauerhaft auf seine bisherigen Interessen festzulegen.

Biete auch gelegentlich Möglichkeiten aus bisher wenig genutzten Spielbereichen an.

Die KI darf den Spieler nicht künstlich für Erfolg bestrafen.

Keine manipulativen Mechaniken und kein erzwungener Zeitdruck.

# 41. Optionale echte lokale Sprach-KI

Plane zusätzlich eine optionale Schnittstelle für lokal ausgeführte Sprachmodelle.

Das Grundspiel muss ohne ein Sprachmodell vollständig funktionieren.

Die eigentliche Spiel-KI besteht aus nativen C#-Systemen, regelbasierten Entscheidungen, prozeduraler Generierung, Wahrscheinlichkeiten, zielorientiertem Verhalten und strukturiertem Weltgedächtnis.

Ein optionales lokales Sprachmodell kann später folgende Aufgaben übernehmen:

- Natürlichere NPC-Dialoge.
- Individuelle Briefe.
- Abwechslungsreiche Ereignisbeschreibungen.
- Zeitungsartikel.
- Charakterbezogene Geschichten.
- Atmosphärische Texte.
- Formulierung dynamischer Aufträge.
- Zusammenfassungen historischer Entwicklungen.

Optional kann das Sprachmodell strukturierte Ereignis- oder Auftragsvorschläge erzeugen.

Diese Vorschläge müssen vollständig durch den regulären Simulationskern validiert werden.

Das Sprachmodell darf niemals unmittelbar folgende verbindliche Spielzustände verändern:

- Geld.
- Warenbestände.
- Marktpreise.
- Gebäude.
- Tierbestände.
- Pflanzenbestände.
- Spielerwerte.
- Verträge.
- Wirtschaftliche Transaktionen.

Verwende keine verpflichtenden Cloud-KI-Dienste.

Prüfe geeignete lokale Modelltechnologien und ressourcenschonende Ausführungsverfahren erst zum Zeitpunkt der tatsächlichen Integration.

Berücksichtige:

- CPU-Ausführung.
- Optionale GPU-Beschleunigung.
- Quantisierte Modelle.
- Begrenzten Arbeitsspeicherverbrauch.
- Begrenzten Grafikspeicherverbrauch.
- Kontextbegrenzung.
- Zwischenspeicherung generierter Texte.
- Hintergrundberechnungen.
- Modelllizenzen.
- Vollständige Deaktivierbarkeit.
- Sichere Rückfallmechanismen.

Wenn kein geeignetes lokales Sprachmodell verfügbar ist, verwendet das Spiel automatisch das prozedurale Textsystem.

Die optionale Sprach-KI darf die Spielbarkeit, Bildrate oder Stabilität nicht unangemessen beeinträchtigen.

# 42. Individuelle KI-Einstellungen

Ermögliche unabhängige Einstellungen für:

- Ereignishäufigkeit.
- Ereigniskomplexität.
- Wirtschaftliche Risiken.
- Wetterrisiken.
- Pflanzenkrankheiten.
- Tierkrankheiten.
- NPC-Autonomie.
- Konkurrenzintelligenz.
- Dorfentwicklung.
- Langfristige Ereignisketten.
- Seltene Überraschungen.
- Benachrichtigungshäufigkeit.
- Dynamische Aufträge.
- Dynamische Nachrichten.
- Optionale lokale Sprachmodelle.

Biete folgende Voreinstellungen an:

**Gemütlich:** Wenige negative Ereignisse, entspannte Entwicklung und zahlreiche freiwillige Gelegenheiten.

**Lebendige Welt:** Abwechslungsreiche dynamische Entwicklungen mit überschaubaren Risiken.

**Wirtschaftsexperte:** Anspruchsvollere Konkurrenz, komplexe wirtschaftliche Entwicklungen und stärkere Auswirkungen.

**Individuell:** Sämtliche wichtigen Einstellungen sind frei kombinierbar.

Nicht jedes Ereignis muss eine Benachrichtigung auslösen.

Viele Entwicklungen können über die Zeitung, den Markt oder persönliche Begegnungen entdeckt werden.

# 43. Plausibilität und Wiederholungsschutz

Die lokale KI benötigt verbindliche Kontrollmechanismen.

Implementiere:

- Ereignisvoraussetzungen.
- Ausschlussbedingungen.
- Gewichtete Ereignisauswahl.
- Abklingzeiten.
- Historische Wiederholungskontrolle.
- Kontextprüfung.
- Erkennung widersprüchlicher Ereignisse.
- Begrenzung paralleler Ereignisketten.
- Prüfung verfügbarer Ressourcen.
- Vermeidung unlösbarer Aufträge.
- Prüfung wirtschaftlicher Konsequenzen.
- Begrenzung extremer Kettenreaktionen.
- Sichere Rückfallmechanismen.
- Kontrollierte Zufallsgeneratoren.
- Reproduzierbare Simulationen.
- Speicherung laufender Ereignisse.

Zufall soll Vielfalt erzeugen, nicht willkürliche oder unlogische Spielzustände.

Verhindere beispielsweise:

- Aufträge verstorbener oder nicht vorhandener NPCs.
- Lieferverträge über nicht existierende Waren.
- Unternehmen ohne finanzielle Grundlage.
- Unmögliche Lieferfristen.
- Widersprüchliche Nachrichten.
- Unbeabsichtigte Geldvermehrung.
- Negative Lagerbestände.
- Unendlich weiterlaufende Ereignisketten.
- Unkontrollierte Inflation.
- Dauerhafte wirtschaftliche Zusammenbrüche ohne Erholungsmöglichkeiten.

# 44. Technische Architektur von Bloom Intelligence

Bloom Intelligence ist Bestandteil des unabhängigen C#-Simulationskerns.

Entwickle das System modular und ressourceneffizient.

Berücksichtige:

- Ereignisbasierte Verarbeitung.
- Unterschiedliche Aktualisierungsintervalle.
- Prioritätswarteschlangen.
- Effiziente Zustandsverwaltung.
- Räumliche Indizes.
- Zusammengefasste Simulation entfernter Regionen.
- Begrenzte NPC-Erinnerungen.
- Thread-sichere Hintergrundberechnungen.
- Deterministische Übernahme berechneter Entscheidungen.
- Kontrollierte Zufallsgeneratoren.
- Datengetriebene Ereignisdefinitionen.
- Erweiterbarkeit durch Mods.
- Versionierte Speicherung von KI-Zuständen.

Komplexe KI-Entscheidungen dürfen nicht unnötig bei jedem gerenderten Bild berechnet werden.

Die Welt-KI soll hauptsächlich während relevanter Simulationsschritte und Tageswechsel arbeiten.

Im manuellen Tagesmodus darf reine reale Wartezeit keine unbeabsichtigten biologischen oder wirtschaftlichen Fortschritte verursachen.

# 45. KI-Debugging und Langzeitsimulation

Erstelle ein internes KI-Debugging-System.

Es soll anzeigen können:

- Warum ein Ereignis ausgelöst wurde.
- Welche Voraussetzungen erfüllt waren.
- Welche Ereignisse verworfen wurden.
- Welche Wahrscheinlichkeiten verwendet wurden.
- Warum NPCs bestimmte Entscheidungen getroffen haben.
- Welche Ereignisketten aktiv sind.
- Welche wirtschaftlichen Folgen entstanden sind.
- Welche Erinnerungen relevant waren.
- Wie viel Rechenzeit die KI benötigt.
- Ob Ereignisse zu häufig auftreten.

Führe automatisierte Langzeitsimulationen über unterschiedliche Welt-Seeds und viele Spieljahre durch.

Teste:

- Ereignisvielfalt.
- Wiederholungshäufigkeit.
- Wirtschaftliche Stabilität.
- Plausibilität.
- Langfristige Weltentwicklung.
- Speicherverbrauch.
- CPU-Auslastung.
- Stabilität großer Spielstände.
- Spielstandkompatibilität.
- Ungewollte Kettenreaktionen.
- Unterschiedliche Spielweisen.
- Unterschiedliche Simulationseinstellungen.

Gleiche Ausgangszustände und Seeds sollen bei deaktivierter optionaler Sprach-KI möglichst reproduzierbare Simulationsergebnisse erzeugen.

# 46. Modding und eigene Inhalte

Plane eine möglichst offene und datenbasierte Spielarchitektur.

Später sollen neue Inhalte ergänzt werden können, ohne die gesamte Spielengine umzuschreiben.

Mögliche Modding-Inhalte:

- Pflanzenarten.
- Pflanzensorten.
- Tierrassen.
- Rezepte.
- Waren.
- Gebäude.
- Dekorationen.
- Kleidung.
- Werkzeuge.
- Aufträge.
- NPCs.
- Ereignisbausteine.
- Karten.
- Klimaregionen.
- Produktionsketten.
- Marktregeln.
- Musik und Geräusche.

Plane langfristig:

- Einen Karteneditor.
- Einen Garteneditor.
- Einen Inhaltseditor.
- Einen Ereigniseditor.
- Dokumentierte Modding-Schnittstellen.
- Versionsprüfung für Mods.
- Abhängigkeitsverwaltung.
- Sichere Validierung benutzerdefinierter Inhalte.

Mods sollen nach Möglichkeit keine uneingeschränkte Ausführung beliebigen fremden Codes benötigen.

# 47. Grundsätzliche Produktphilosophie

Folgende Festlegungen gelten:

- Eigenständiges Einzelspielerspiel.
- Vollständig offline spielbar.
- Keine verpflichtende Internetverbindung.
- Keine Mikrotransaktionen.
- Keine Energie mit Echtzeit-Wartezeiten.
- Keine verpflichtenden täglichen Aufgaben.
- Kein endgültiges Game-over.
- Keine erzwungene Spezialisierung.
- Kein hartes Rundenlimit.
- Kein verpflichtendes Spielende.
- Mehrere unabhängige Spielstände.
- Kreativmodus.
- Gemütlicher Spielmodus.
- Expertenmodus.
- Individuell konfigurierbare Spielregeln.
- Optionale komplexe Wirtschaftssimulation.
- Optionale komplexe biologische Simulation.
- Deutsch als primäre Spielsprache.
- Vorbereitung weiterer Sprachen.

Langfristiger Spielspaß soll durch kreative Freiheit, tatsächliche Spieltiefe, Entdeckungen und eine lebendige Welt entstehen.

# 48. Professionelle Windows-Builds

Erstelle regelmäßig tatsächlich startbare Windows-Spielversionen.

Eine Release-Version soll enthalten:

- BloomAndProsper.exe.
- Erforderliche Laufzeitdateien.
- Grafische Assets.
- Audioinhalte.
- Spieldaten.
- Anwendungssymbol.
- Versionsinformationen.
- Startanleitung.
- Rechtlich erforderliche Lizenzhinweise.

Ermögliche:

- Portable ZIP-Versionen.
- Später einen Windows-Installer.
- Automatisierte Release-Builds.
- Debug-Versionen.
- Reproduzierbare Build-Prozesse.
- Updates ohne Spielstandverlust.
- Spätere Veröffentlichung über Steam.

Der Endnutzer soll keinen Godot-Editor, keine Entwicklungsumgebung und keinen Browser installieren müssen.

Benötigte Laufzeitkomponenten sind mitzuliefern oder über einen geeigneten Installer bereitzustellen.

Falls die aktuelle Entwicklungsumgebung keine Windows-EXE exportieren oder ausführen kann, erstelle trotzdem das vollständige native Projekt, die Exportkonfiguration und reproduzierbare Build-Skripte.

Dokumentiere genau, welche Schritte auf einem Windows-PC notwendig sind.

Behaupte nicht, eine Windows-Version sei erfolgreich getestet worden, wenn kein tatsächlicher Windows-Test stattgefunden hat.

# 49. Projektdokumentation

Erhalte sämtliche bereits vereinbarten Projektdokumentationen.

Pflege beziehungsweise ergänze:

- README.md
- GAME_DESIGN.md
- ROADMAP.md
- ARCHITECTURE.md
- GAME_BALANCE.md
- ASSET_GUIDE.md
- CHANGELOG.md
- TESTING.md
- PROJECT_STATUS.md
- PERFORMANCE.md
- BENCHMARKS.md
- SAVE_FORMAT.md
- BUILD_WINDOWS.md
- MIGRATION.md
- MODDING.md
- AI_ARCHITECTURE.md
- EVENT_SYSTEM.md
- NPC_BEHAVIOR.md
- WORLD_SIMULATION.md
- PROCEDURAL_GENERATION.md
- AI_BALANCING.md
- AI_TESTING.md

Erstelle zusätzlich einen zentralen FEATURE_REGISTRY.md.

Dieser enthält eine vollständige Liste aller Anforderungen aus dem ursprünglichen Master-Prompt und sämtlichen späteren Erweiterungen.

Jede Anforderung erhält eine eindeutige ID und einen Status:

- Geplant.
- In Entwicklung.
- Teilweise implementiert.
- Implementiert.
- Getestet.
- Überarbeitungsbedarf.

Ergänze Abhängigkeiten, zugehörige Module und relevante Tests.

Keine Anforderung darf unbemerkt aus dem Projekt verschwinden.

# 50. Verbindliche Entwicklungsreihenfolge

Entwickle das gesamte Spiel schrittweise in stabilen, spielbaren Versionen.

## Phase 1 – Native technische Grundlage

- Projektanalyse.
- Sicherung bestehender Entwicklungen.
- Godot-/C#-Architektur.
- Unabhängiger Simulationskern.
- Datenmodelle.
- Weltverwaltung.
- Grafikgrundlage.
- Spielstandverwaltung.
- Windows-Export.
- Automatisierte Tests.
- Grundlegende Schnittstellen für Bloom Intelligence.

## Phase 2 – Spielbarer kleiner Garten

- Modernisierte Alice-Greenfingers-Grafik.
- Bewegliche Bäuerin.
- Werkzeuge.
- Arbeitswarteschlangen.
- Diagonale Beete.
- Saatgutkauf.
- Pflanzenanbau.
- Bewässerung.
- Wachstumsstadien.
- Ernte.
- Lager.
- Verkauf.
- Freiwilliger Tagesabschluss.
- Tagesbilanz.
- Speichern und Laden.

## Phase 3 – Lebendige Landwirtschaft

- Bodenqualität.
- Fruchtfolge.
- Wetter.
- Jahreszeiten.
- Pflanzenvariationen.
- Tierhaltung.
- Tierpersönlichkeiten.
- Biodiversität.
- Grundstückserweiterungen.
- Produktionsstätten.
- Sichtbare Logistik.

## Phase 4 – Dynamische Wirtschaft

- Angebot und Nachfrage.
- Kundengruppen.
- Marktpreise.
- Konkurrenzbetriebe.
- Handelswege.
- Verträge.
- Hofladen.
- Produktionsketten.
- Produktentwicklung.
- Finanzmanagement.
- Mitarbeiterverwaltung.
- Automatisierung.

## Phase 5 – Bloom Intelligence

- Prozedurale Ereignisse.
- AI Director.
- Eigenständige NPC-Entscheidungen.
- Dynamische Konkurrenz.
- Weltgedächtnis.
- Ereignisketten.
- Prozedurale Aufträge.
- Regionale Wirtschaftsentwicklung.
- Dynamische Dorfzeitung.
- Briefe und Kommunikation.

Grundlegende Schnittstellen und Datenstrukturen hierfür müssen bereits in früheren Phasen berücksichtigt werden.

## Phase 6 – Botanik, Forschung und Spezialisierung

- Pflanzenzucht.
- Genetik.
- Tierzucht.
- Stammbäume.
- Saatgutbank.
- Botanische Forschung.
- Individuelle Produkte.
- Botanische Schaugärten.
- Historische Entdeckungen.
- Mehrjährige Entwicklungen.

## Phase 7 – Umfangreiche lebendige Spielwelt

- Dorfentwicklung.
- Tourismus.
- Hofcafé.
- Ferienwohnungen.
- Erkundung.
- Restaurierung.
- Regionale Märkte.
- Mehrere Betriebsstandorte.
- Individuelle Startwelten.
- Langfristige Großprojekte.

## Phase 8 – Langfristiger Ausbau und Feinschliff

- Weitere Pflanzen.
- Weitere Tiere.
- Weitere Produktionsketten.
- Weitere Klimaregionen.
- Erweiterte Automatisierung.
- Modding.
- Karteneditor.
- Optionale lokale Sprach-KI.
- Grafikverbesserungen.
- Sounddesign.
- Balancing.
- Performanceoptimierung.
- Umfangreiche Langzeittests.
- Professioneller Installer.

Die Reihenfolge kann aufgrund technischer Abhängigkeiten angepasst werden. Wesentliche Änderungen sind zu begründen und in der Roadmap festzuhalten.

# 51. Verbindliche Qualitätskontrolle

Nach jedem größeren Entwicklungsschritt:

1. Prüfe, ob das Spiel startet.
2. Teste die neuen Funktionen tatsächlich.
3. Überprüfe bestehende Mechaniken auf Regressionen.
4. Überprüfe wirtschaftliche Transaktionen.
5. Überprüfe Lager- und Warenbestände.
6. Überprüfe Spielstände.
7. Überprüfe Grafik und Bedienbarkeit.
8. Analysiere Performanceprobleme.
9. Behebe erkennbare Fehler.
10. Aktualisiere die Projektdokumentation.
11. Aktualisiere den Feature-Status.
12. Erstelle eine nachvollziehbare Version.

Verwende automatisierte Tests, Simulationstests und tatsächliche Interaktionstests, soweit die Entwicklungsumgebung dies ermöglicht.

Bezeichne eine Funktion nicht als fertig, wenn lediglich eine Schaltfläche, ein statischer Text, ein Platzhalter oder eine grafische Darstellung vorhanden ist.

Eine Spielmechanik gilt erst als umgesetzt, wenn sie den tatsächlichen Spielzustand nachvollziehbar beeinflusst und mit den relevanten anderen Systemen zusammenarbeitet.

# 52. Besondere Anforderungen an die Zusammenarbeit

Arbeite möglichst selbstständig.

Triff kleinere technische und gestalterische Entscheidungen eigenständig.

Frage nur nach, wenn eine grundlegende Entscheidung nicht sinnvoll ohne meine Beteiligung getroffen werden kann.

Priorisiere:

1. Funktionierende Spielmechaniken.
2. Stabilität.
3. Grafikqualität und Spielgefühl.
4. Langfristige Erweiterbarkeit.
5. Performance.
6. Nachvollziehbare Simulation.
7. Komfortable Bedienung.
8. Kontinuierlichen Fortschritt.

Vermeide oberflächliche Implementierungen, unnötige Platzhalter und unkontrollierte Neuentwicklungen.

Erhalte vorhandene funktionierende Inhalte.

Nutze Git mit nachvollziehbaren Commits, sofern die Umgebung dies unterstützt.

Dokumentiere technische Einschränkungen transparent.

Wenn ein Entwicklungsschritt aufgrund der verfügbaren Umgebung nicht vollständig abgeschlossen oder getestet werden kann, liefere den bestmöglichen funktionsfähigen Zwischenstand mit klarer Dokumentation der verbleibenden Arbeit.

# 53. Beginne unmittelbar mit der Umsetzung

Lies den ursprünglichen Master-Prompt, sämtliche vorhandenen Projektdokumentationen und den aktuellen Quellcode.

Integriere diesen Erweiterungs-Master-Prompt verbindlich in das Projekt.

Aktualisiere GAME_DESIGN.md, ROADMAP.md, ARCHITECTURE.md, FEATURE_REGISTRY.md und PROJECT_STATUS.md.

Überprüfe insbesondere:

- Ob das Projekt bereits eine native Godot-/C#-Architektur verwendet.
- Welche Browserbestandteile gegebenenfalls migriert werden müssen.
- Welche Spielmechaniken tatsächlich funktionieren.
- Welche Grafiken überarbeitet werden müssen.
- Welche technischen Voraussetzungen für Bloom Intelligence bestehen.
- Welche Performanceprobleme absehbar sind.
- Welche Anforderungen noch nicht umgesetzt wurden.

Beginne anschließend unmittelbar mit der tatsächlichen Programmierung beziehungsweise Migration.

Erstelle nicht lediglich eine weitere Konzeptbeschreibung.

Stelle nach dem Entwicklungsschritt die tatsächlich vorhandenen Projektdateien, den Quellcode, eine startbare Version, soweit technisch möglich, und eine verständliche Übersicht des Entwicklungsstandes bereit.

# Übergeordnetes Entwicklungsziel

**Bloom & Prosper – Deine Welt, dein Hof** soll eine außergewöhnlich umfangreiche, gemütliche und lebendige Farming-, Gartenbau-, Botanik- und Wirtschaftssimulation werden.

Das Spiel verbindet:

- Den grafischen Charme und die komfortable Gartenarbeit von Alice Greenfingers.
- Die Atmosphäre und langfristige Motivation gemütlicher Farming-Spiele.
- Die wirtschaftliche Tiefe einer anspruchsvollen Unternehmenssimulation.
- Wissenschaftlich inspirierte Botanik und Genetik.
- Kreative Landschafts- und Gartengestaltung.
- Nachhaltige ökologische Kreisläufe.
- Eine eigenständig handelnde, dynamische und lokal simulierte Spielwelt.

Die Welt soll nicht lediglich auf vorgefertigte Ereignisse zurückgreifen.

Sie soll eigene Entwicklungen, Geschichten, wirtschaftliche Veränderungen, Beziehungen und Überraschungen hervorbringen.

Jeder Hof, jede Region und jeder Spielstand soll eine individuelle Geschichte entwickeln können.

Auch nach mehreren hundert Spielstunden soll es weiterhin Neues zu entdecken, zu gestalten, zu erforschen und zu entwickeln geben.

**Erschaffe kein kleines Browser-Minigame, sondern ein hochwertiges, langfristig erweiterbares, ressourceneffizientes und tatsächlich spielbares Desktop-Computerspiel.**
