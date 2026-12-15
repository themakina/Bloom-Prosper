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