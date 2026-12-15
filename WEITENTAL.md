# Bloom & Prosper – Deine Welt, dein Hof

## 0.2.0.28 · Ein Gebot am Hofstand

1. Stelle einen Hofstand auf und bringe Ernte ins Lager. Öffne **Handel → Kundengebote → Verhandeln**. Prüfe Bedarf, Frische und Gesamtpreis. Du kannst zweimal einen anderen Stückpreis vorschlagen.
2. Bestätige die Lieferung und beobachte den Weg. Der Haushalt bezahlt bei der Übergabe. Unter **Esc → Bloom Intelligence → Gespräche** siehst du Zahlungen, Absagen und abgebrochene Wege.
3. Wähle unter **Tagesplanung** eine Pflegerunde oder ein Ziel für das Dorf. Die Bewohner kehren nachts heim. Eine laufende Abholung hat Vorrang. Mit **Bloom Dynamics → Täglich automatisch** wählt die Simulation bei Mitternacht ein neues Tagesziel.

### Optionales lokales Modell

[Start und Download](native/TalTests/SPIELSTART.txt) · [Modulverzeichnis](native/TalCore/BloomModules.psv) · [KI je Funktion](docs/Hofgarten/KI.tsv)

Im Spiel ist der lokale Dienst anfangs aus. Nach dem Start des Servers die Kennung und den Port im Reiter **Lokales Modell** abgleichen und speichern. Unter **Bereiche** bei **Bloom Market**, **Bloom Dynamics** oder **Bloom Botany** die gewünschte Freigabe wählen. Analyse zeigt eine Empfehlung. Entscheidung lässt das Modell eine geprüfte Option wählen. Die Zusage bleibt bei dir. Die Freigabegrenze am Markt gilt für ein einzelnes Gebot.

Die Software übergibt ausgewählte Fakten und erlaubte Antworten an 127.0.0.1. Ein selbst gewählter Dienst muss vertrauenswürdig sein. Bei hohen Antwortzeiten kannst du klassisch fortfahren. Du kannst alle drei Abläufe auch ohne Modell spielen.

## 0.2.0.27 · Wenn eine Tomate die Blätter hängen lässt

Öffne **Vegetation → Standort** und wähle das Beet auf der Karte. Vergleiche die Feuchte mit dem Bedarf. Steht der Boden schon unter Wasser, hilft weiteres Gießen wenig. Prüfe auch die letzte Wasserprobe, den Windschutz und die Sonnenstunden.

Unter **Pflanzenverlauf** siehst du, wann die Belastung begann. Wähle **Bestand**, um einzelne Pflanzen zu vergleichen. Nach dem Gießen kann die Haltung zurückkehren, während geschädigte Blätter sichtbar bleiben. Vergleiche am nächsten Tag die neuen Werte.

Zum Mähen wählst du eine Stelle auf der eigenen Wiese. Die Arbeit kürzt bis zu neun Quadratmeter. Lässt du einen Streifen mit Blüten neben den Beeten stehen, hilft das der Bestäubung. Nach der Ernte kannst du am Apfelbaum einen Rückschnitt beauftragen. Der Baum braucht sechs Tage für den neuen Austrieb.

## 0.2.0.26 · Vom ersten Beet zum Verkauf

Öffne **Hilfe → Lernwege → Vom Beet zur Ernte**. Klicke auf den aktuellen Schritt, um die Anleitung zu lesen. Du kannst einen Kurs pausieren oder überspringen und später wiederholen. **F1 → Unterstützung** passt die Hilfe an deinen Hof an. Preise, Zeit und Schwierigkeit bleiben gleich.

**F6** setzt den Tastaturfokus. **Tab** wechselt die Aktion. **F8** wählt gesperrte Aktionen an, **Eingabe** erklärt den Grund. Mit **Umschalt + F1** fixierst du eine Kurzinfo. **Rücktaste** führt aus einer Detailseite zurück, **Esc** schließt die Hilfe. Im Wissen kannst du auch zwei Artikel vergleichen.

Bei einer Umlagerung braucht der Schuppen eine Kühlzelle. Unter **Handel → Lieferungen** öffnet **Prüfen** die Chargenprüfung und **Absatz** den Vergleich möglicher Verkaufswege.

## 0.2.0.25 · Welche Ware bleibt bis morgen frisch?

Öffne **Handel → Lieferungen → Kühltechnik** und wähle einen Schuppen mit Kühlzelle. Über **Stufen vergleichen** siehst du, wie viele Stücke mit jeder Einstellung einen weiteren Tag gewinnen. „Davon heute fällig“ zählt die Stücke, die ohne diesen Zeitgewinn heute ablaufen würden. Mit **Bedarf einsetzen** testest du die heute nötigen Netzstromkosten als Tageslimit. Achte auf die anderen Schuppen. Sie teilen sich das Geld in der Hofkasse.

Wähle **Einstellungen übernehmen**, wenn Stufe und Limit auch für die folgenden Nächte gelten sollen. **Zur Kühltechnik** verwirft den Entwurf. Die normalen Regler in der Kühltechnik ändern die Einstellungen sofort. Bezahlt wird der Strom um Mitternacht.

Ist die Zelle voll, bereitet **Platz schaffen** eine Fahrt zum Hoflager vor. Bei einer blockierten Tour führt **Alternativen prüfen** zu weiteren Möglichkeiten. Über **Als Entwurf ansehen** kommst du zum Ladeschein. Über **Vorigen Entwurf laden** holst du die ursprüngliche Auswahl zurück. Prüfe Start, Ziel und Menge, bevor du jemanden losschickst.

Der Rückweg oben in der Hofkasse oder im Wasserbuch führt je nach Einstieg zur Baustelle, zum Rezept, zur Kühlung oder zum Komposter. Aus der Zutatencharge gelangst du zur gewählten Küche und Güte zurück. Mit dem Schließen des Menüs endet der Rückweg. [Spielregeln und Beispiele](docs/Weitental2/FRISCHE.md)

## 0.2.0.24 · Was fehlt noch?

**Bauen** · Wähle im Baumenü einen Schuppen und stecke ihn im Eigenbau ab. Öffne an der Baustelle „Material prüfen“. Wechsle zwischen „Nächster Schritt“ und „Gesamtbau“. Gib unter „Rücklage“ ein, wie viel Geld nach der Bestellung bleiben soll. Bei 32 € Guthaben und 12 € Rücklage werden höchstens 20 € verplant. Der Vorschlag folgt der Montagefolge bis zum ersten unvollständigen Schritt. Ein Teilkauf ist möglich.

Mit „Bestellung prüfen“ öffnest du den Fachmarkt. Dort lassen sich die Mengen ändern. Erst „Direkt bestellen“ bucht Geld. Die Rücklage gilt für diese Bestellung. Transport, weitere Käufe und der eigene Marktwagen haben getrennte Kosten und Grenzen. Deine persönliche Liste bleibt erhalten. Hole die Ware ab, bringe vorhandene Teile vom Hof und montiere am Bauplatz.

**Einkochküche** · Wähle bei einem Rezept „Prüfen“ oder den Hinweis an einer gesperrten Güte. Vergleiche die freien Portionen am Haus, belegte Plätze, Wartezeit, Gebinde und Geld. „Passende Charge ansehen“ wählt die Ware mit passender Güte aus. Bei fehlender Ernte kannst du den Anbau nachschlagen oder den Dorfsee besuchen. „Ansetzen“ beauftragt die Arbeit. Die Kosten fallen erst am Herd an.

**Kompost** · Öffne am Haus „Komposter am Haus“. Fehlen Geld, Reste oder Wasser, führt die Schaltfläche daneben zur passenden Übersicht. [Testumfang](docs/Weitental2/TESTING.md)

## Seit 0.2.0.23 · Vom Saatgutregal ins Beet

Öffne **Saatgut → Bedarf & Einkauf**. Wenn Saat fehlt, prüfe den Packungsvorschlag und wähle **Einkaufsliste prüfen → Liste speichern & Route ansehen**. An der Wagenstation kannst du einen Korb nehmen und die Route starten. Erst nach deiner Bestätigung an der Kasse zahlst du. Nach dem Entladen führt die Saatzeile im Beleg zur Aussaat.

**Hilfe → Lernwege → Mehrere Regale in einem Gang** begleitet dich bei einem größeren Einkauf. Über **F1 → Begriffe** kannst du Fachwörter nachschlagen.

Öffne **Hilfe → Lernwege → Erster Einkauf**. Wähle **Markt besuchen**, warte an der Wagenstation und nimm den Handkorb. Klicke ein Regal an oder nutze **Katalog & Suche → Zum Regal**. Packe z. B. eine Portion Erbsen und einen Beutel Kompost ein. An der Kasse zahlst du 13,50 €. Wähle **Ausgabe → Selbst verladen**. Nach der Entladung kannst du säen und düngen. **F1** erklärt den nächsten Schritt, **Esc** führt zurück.

**Alternativen** · Über **Handel → Fachmarkt** kannst du weiterhin direkt bestellen. Die Ware wartet dann am Dorfplatz. Für einen Kübel oder Apfeljungbaum wählst du nach der Lieferung **Am Hof → Aus Lager im Garten platzieren**. Für Baumaterialien findest du die Bedarfsliste unter **Bauen → Eigenbau**.

Unter **Bauen → Hofleuchte → Bausatz planen** kannst du mit Selbstabholung 2,80 € gegenüber dem direkten Aufbau sparen. Platziere die Leuchte nach der Rückkehr. Klicke die Leuchte an und betätige den **Leuchtenschalter**. Bei Tageslicht bleibt sie dunkel. Am Regenspeicher kannst du über **Regenzulauf** den Zufluss schließen und wieder öffnen.

**Möglichkeiten** führt dich von Voraussetzungen zur passenden Aktion. Im **Wasserbuch** mischst und prüfst du Gießwasser. Unter **Hofbuch → Beetvergleich** kannst du an zwei Beeten derselben Kultur die Ernte und anteilige Kosten vergleichen. **Handel → Lieferungen → Prüfen** hält verdächtige Ware zurück. Unter **Hofbuch → Hofkasse** kannst du freiwillig Kreditrisiken einschalten.

**Direkt einsteigen** · Starte mit 32,00 € von Hand oder öffne mit **F2 → Schaugarten testen** einen ausgebauten Hof auf einem freien Platz. Unter **Menü → Grafik und Leistung** kannst du zwischen vier Profilen wechseln und zwölf Werte einzeln ändern. **F3** blendet Messwerte ein. **F7** speichert sie lokal.

[Grafik und Schaugarten](docs/Weitental2/GRAFIK.md) · [Interne Codeprüfung](CODE_QUALITY.md) · [Entscheidungen](DESIGN_DECISIONS.md) · [Offene Aufgaben](TECHNICAL_DEBT.md)

**Die erste Lieferung** · Öffne **Handel → Lieferungen → Chargen → Vergleichen**, sobald deine erste Ernte im Haus liegt. Prüfe Menge, Zeit bis zur letzten Tür und Erlös. Mit „Nur diese Ladung“ hältst du die Chargen fest. Erst „Auftrag erteilen“ schickt die Figur los. Du kannst auch mehrere Produkte zusammen ausliefern und eine Runde für später vormerken.

**Vor der Nacht** · Öffne die Nachtvorschau beim Ausruhen. Verkaufe gefährdete Ware oder bringe sie rechtzeitig in eine bezahlte Kühlzelle. Ein Komposter gewinnt aus pflanzlichen Resten wieder Dünger. Unter **J → Zeitvergleich** siehst du die Kosten und Erlöse der abgeschlossenen Tage.

[Spielanleitung mit Beispielen](docs/Weitental2/FRISCHE.md) · [Ergebnisse aus dem Spiel](docs/Weitental2/TESTING.md) · [Suchbares Anforderungsregister](Anforderungsregister.html)

**Deine erste Obstwiese** · Öffne **Handel → Hofatlas → Obstsorten**. Wähle Discovery und plane auf freiem Boden. Die 19,95 € werden erst beim Pflanzen fällig. Halte den Baum feucht. Verkaufe im Sommer die ersten Früchte frisch oder verdiene zuerst mit Gemüse genug für einen zweiten Baum. Zwischen vier und acht Metern Abstand kann James Grieve die Ernte verbessern.

**Einkochen oder verkaufen** · Die Küche zeigt, was deine Äpfel heute wert sind und was eine Verarbeitung kosten würde. Für einen Ansatz Apfelmus brauchst du zwei Portionen, zwei Liter Wasser und ein Weithalsglas. Fehlende Gebinde kannst du im Fachmarkt einkaufen und abholen. Nach einer Nacht das Mus abholen und am Markt anbieten. Sechs Gläser kosten zusammen 5,13 €. Das Hofregal fasst 24 Gebinde.

[Sorten und Rezepte](CONTENT_LIBRARY.md) · [Kataloge und Ziele](docs/BloomContent/README.md) · [Eigene Daten erproben](BLOOM_STUDIO.md) · [Acht Obststrategien](docs/Weitental2/TESTING-0.2.0.17.md)

**Das Pflanzenbuch** · Wähle **Saatgut → Pflanzenbuch**. Suche „Mangold“, merke ihn zum Vergleich und öffne „Rote Bete“. Ändere das Pflanzmuster und wechsle zu **Kosten und Erlös**. Das Buch berücksichtigt Kosten, Güte und die heute voraussichtlich erzielbaren Preise. Über **Alle anzeigen** findest du auch die reinen Nachschlageeinträge.

**Eigene Saat** · Lass Erbsen oder Buschbohnen nach der Reife zwei Nächte stehen. Klicke das Beet an und nimm Saat für den nächsten Durchgang oder ernte die Ware. Unter **Einkochküche → Gartenernte** kannst du vier neue Rezepte ausprobieren. [Pflanzen, Quellen und Spielregeln](docs/Weitental2/BOTANIK.md) · [Prüfergebnisse](docs/Weitental2/TESTING.md)

**Angeln am Dorfsee** · Öffne **K → Am Dorfsee angeln**. In einem älteren Spielstand kannst du zuerst **Dorfsee ergänzen …** wählen und den Ausbau bestätigen. Kaufe eine Angel, wähle Karpfen oder Schleie und stelle die Menge ein. Erst am Steg bezahlst du für Karte und Köder. Nach der Rückkehr hast du bis zum Ende des Folgetags Zeit für den Verkauf über **M** oder die Verarbeitung.

**Fische züchten** · Plane mit **B → Fischteich** eine ebene Fläche auf deinem Hof. Die Breite bestimmt Preis und Zahl der Plätze. Klicke den fertigen Teich an, setze mindestens zwei Jungfische derselben Art ein und halte Platz für den Nachwuchs frei. Ein Pflanzfilter kostet Platz und spart Uferpflege. Die Zucht ist freiwillig. [Spielanleitung](native/TalTests/SPIELSTART.txt) · [Vergleich von vier Betriebsweisen](docs/Weitental2/TESTING-0.2.0.15.md#zehn-jahre-am-teich)

**Erntewege** · Markiere mit „Ernten“ mehrere reife Beete. Öffne **U → Gartenroute**. Mit den Pfeilen unter den Transportmitteln wechselst du zwischen Ladungen. Die blauen Striche führen zum Haus. Vergleiche Handkorb, großen Korb und Schubkarre. Du siehst vor dem Kauf, ob du dir einen Weg sparst. Mit **Meine Ausrüstung zeigen** kehrst du zu deiner Planung zurück.

**Wenig Platz im Lager** · Ausrufezeichen markieren Ernten, die nicht mehr vollständig hineinpassen. Wähle **Nur passende Ernten** und prüfe die Folge. Erst **Übernehmen** ändert den Auftrag. Beim Auslassen der letzten Arbeit bringt die Figur bereits gesammelte Ware zum Haus.

**Gartenroute** · Gib mehrere Gartenarbeiten in Auftrag und öffne mit **U → Gartenroute** die Karte. Die Uhr hält an. Wähle eine Nummer im Gelände. Mit „Früher“ oder „Später“ tauschst du gleichartige Arbeiten. Ein begonnenes Ziel bleibt fest. „Auslassen“ entfernt den ausgewählten Auftrag aus dem Entwurf. Die Vorschau zeigt Brunnenstopps, Liter, Weg und geschätzte Zeit. **Kürzere Route suchen** schlägt nur eine schnellere Folge vor. Du kannst sie übernehmen oder mit Esc verwerfen.

**Nahansicht** · Klicke während der Arbeit unten links auf den Namen. Drehe mit Q und E und sieh zu, wie die Figur den Boden lockert, sät oder gießt. Mit **F** kehrst du zur vorherigen Perspektive zurück. Die Belegung lässt sich unter F4 ändern.

**Schuppen planen** · Wähle **Bauen → Geräteschuppen** und klicke auf eine freie Stelle. Ziehe den goldenen Drehgriff oder tippe z. B. 19° ein. Die markierte Zelle ist der Zugang. Bei knapper Kasse kannst du den Plan **vormerken** und später öffnen. Bezahlt wird erst mit dem Auftrag.

**Mehr Platz** · Öffne den gebauten Schuppen und wähle **Lager ausbauen**. Passe Breite und Tiefe an. Mit **Tor ausrichten** legst du den Eingang an den alten Weg. Beim Wechsel von 4 × 3 auf 8 × 6 m zahlst du 255 € für 120 weitere Plätze. Eine andere Anordnung derselben Modulzahl ist kostenfrei. Abbauen kannst du erst, wenn die verbleibende Lagerfläche ausreicht.

**Zuweg planen** · Öffne am Brunnen oder einem eigenen Wirtschaftsgebäude den Wegvorschlag. Ziehe die Punkte an die gewünschte Stelle. Kies und Pflaster kosten 1 bzw. 3 € pro neuem Quadratmeter. Bereits verlegte Stücke behalten ihren Belag. Bestätige erst nach Prüfung der Kosten.

**Beete → Punkte** · Setze Ecken auf der Wiese. Ziehe einen Punkt zum Versetzen oder klicke auf ein Plus, um eine Kante zu teilen. Mit Entf entfernst du den markierten Punkt. Strg + Z und Strg + Y gehen jeweils einen Schritt zurück oder vor. Unter **Bauen** findest du denselben Modus für Wege und Zäune.

**Deine erste Skizze** · Zeichne ein Rechteck von 6 × 4 m auf einer freien, ebenen Stelle. Wähle „Metergenau“. Es passen sechs Beete hinein. Ziehst du die rechte untere Ecke 2 m nach links, bleiben 20 m² Umriss und vier ganze Beete mit zusammen 16 m². Mit „Vormerken“ sicherst du den Plan. Erst „Beete anlegen“ schickt deine Figur los. Saatgut wählst du anschließend separat.

**Am Dorfplatz** · Klicke oben links auf den Ortsnamen. Wähle **Haus Hanna** für den Gasthof oder folge einer Person. Um etwa **12:30 Uhr** treffen sich die Bewohner auf dem Vorplatz, sofern sie keinen Einkauf erledigen. Am Abend kannst du an den Fenstern sehen, wer zu Hause wach ist.

In einem neuen Spielstand ist der Dorfplatz gepflastert und bepflanzt. Ältere Spielstände behalten freie Flächen und bisherige Wege. Auch dort gibt es das neue Ortsbild, Adressen und Tagesabläufe. Dein Start bleibt manuell.

**C** öffnet die Kamera. Stell den Winkel am Regler ein oder zieh mit Alt und der linken Taste. Umschalt und Mausrad drehen den Blick, Alt und Mausrad verändern die Neigung. Unter **Steuerung & Touchpad** kannst du Achsen, Tempo und Nachgleiten anpassen.

**B → Vormerken** sichert den gezeichneten Weg oder ein Gebäude auch bei knapper Kasse. Plane mehrere Bauphasen, lade sie später wieder, verschiebe sie und passe sie an. Auch Beete kannst du vormerken. Erst die Ausführung beauftragt die Arbeit oder löst den Kauf aus.

**M** öffnet den Handel. Vergleiche die Saatgutpreise bei vier, fünf und zehn Portionen. Nach dem Bau eines Hofstands kannst du den Stückpreis selbst eintragen, etwa **3,50**. Die Zahlung kommt bei der Übergabe an. Im Beetinspektor erkennst du, wenn der Nährstoffvorrat für den Mehrertrag enger Reihen knapp wird.

**Ausruhen** öffnet die Weckzeit. Wähle **Heute** oder **Morgen** und stelle den Regler auf die gewünschte Uhrzeit. Mit − und + stellst du fünf Minuten genauer ein. Lass die Figur erst ihre Arbeit beenden. Im Haus läuft die Zeit schneller. Die Leertaste pausiert, **Esc** beendet die Ruhe vorzeitig. Ein Nickerchen am selben Tag bringt Erholung. Wachstum, Wetter und Verderb hängen vom Kalender ab. Essen kostet einen eigenen Vorrat oder 3 €, Trinken einen Liter Brunnenwasser.

**J → Dorfhandel** zeigt dir, wer an deiner Ware interessiert ist. Behalte eine frische Ernte über Mitternacht, prüfe Preis und Frist und entscheide dann zwischen direktem Verkauf und Lieferung. Mira kann eine Lieferung gegen Schichtlohn übernehmen. Bei einem neuen Hof sind Anfragen aktiv. Für einen älteren Spielstand kannst du sie im Dorfhandel einschalten. Das Angebot ist freiwillig.

Du spielst auf **einem zusammenhängenden Hof**. Mit **G** oder **K → Hof erweitern** kaufst du direkt angrenzende Flächen. Der Hof wächst von 576 m² auf bis zu 4.608 m². Unterkunft, Brunnen, Figur, Lager, Arbeitsaufträge und Kasse bleiben dieselben. Jede Erweiterung verschiebt die gemeinsame Außengrenze. Das Dorf liegt in derselben Welt und bleibt Eigentum der Gemeinde. Die drei Speicherplätze dienen getrennten Spielverläufen.

Dein Geld reicht am Anfang nur für kleine Anschaffungen. Ein eigener Verkaufsstand spart Wege. Hühner geben regelmäßig Eier, brauchen aber jeden Abend Futter und Wasser. Mit der Einkochküche machst du saisonale Ernten länger haltbar und bindest Geld und Lagerplatz. Dein Garten darf auch klein bleiben.

## Entscheide über die Dichte im Beet

Im Menü **Saatgut** unter den Arten steht die Auswahl **Weit**, **Normal** oder **Eng**. Sie betrifft neue Aufträge. Ein größeres Raster beim Beetbau verändert nur die freien Wege zwischen Beeten. Das Saatmuster im Beet verändert dagegen Verbrauch, Arbeitsdauer, Güte und Ertrag. Bei zu wenig Saat kannst du die Dichte zurücknehmen oder im Handel nachkaufen. Im Zonenwerkzeug wird dieselbe Dichte benutzt.

**J → Der Talbote** öffnet aktuelle Meldungen über Markt, Wetter und gegebenenfalls die Ernte. Der Hofrat führt zu einem passenden Beet, zum Vorrat oder zur Planung. Er führt keine Arbeiten eigenständig aus. Das erste Marktblatt erscheint nach dem ersten Tageswechsel.

**F10** schaltet die Oberfläche aus, pausiert die Simulation und lässt die Kamera frei. F10 oder Esc beendet den Modus. Er legt keine Bilddatei an.

## Regen im Garten

Mit **Wasser** siehst du die Bodenreserve. Am Regentag ist der Freilandboden voll. Auf der Wiese und in leeren Beeten bleiben am nächsten trockenen Morgen 75 %. Auch beim Anlegen eines Beets übernimmt es diese Feuchtigkeit. Auf bepflanzten Beeten wird beim Wachstum der artspezifische Bedarf abgezogen. Radieschen haben nach einem Wachstumstag aus 100 Punkten noch 55 übrig, Kürbisse nur 35.

Unter Glas fällt kein Regen auf den Boden. Prüfe hier besonders den Bedarf und gieße von Hand oder mit der gekauften Station. Weder bei Regen noch beim Gießen entstehen in dieser Version Schäden durch Staunässe. Ohne zusätzliches Wasser pausiert eine zu trockene Kultur ihr Wachstum.

## Deine Oberfläche

Mit **F4** stellst du Schrift, Bewegung, Seitenfenster, Kontrast, Kartenflächen, Hinweislaut und Schnellzugriff ein. Zwei Profile lassen sich umschalten und einzeln zurücksetzen. Ziehe Fenster am Titel, docke am linken oder rechten Rand an und ändere die Größe an der Ecke. „Halten“ fixiert die Anordnung. **F6** und Pfeile wählen Schaltflächen, Eingabe aktiviert sie.

**Strg + F** durchsucht den Hof. Probiere „Raphanus“ für Radieschen. Rechtsklick auf ein Objekt öffnet seine Aktionen, Doppelklick zentriert es. **I** zeigt das Lager. Mit **U** prüfst du Aufträge, mit **N** Hinweise und Fehler. **V** zeigt das Bewässerungsprogramm der gekauften Station oder führt zur Standortwahl. Alle genannten Buchstabenkürzel beziehen sich auf das Standardprofil.

Entwürfe bleiben nach dem Loslassen bearbeitbar. Bei einem Menüwechsel lässt sich eine unterbrochene Planung mit **Strg + Y** fortsetzen. Vor dem Kauf prüft der Hof den aktuellen Bestand noch einmal. **Esc** löst im Werkzeug zuerst den Entwurf. Neue Straßen und Zäune lassen sich unter den im Spiel genannten Bedingungen unmittelbar zurücknehmen.

## Gelände gestalten

Wähle **Bauen → Gelände** oder drücke **T**. Mit Radius null ziehst du ein Rechteck. Wähle 1 bis 5 m für den Pinsel. Stelle Stärke oder Zielhöhe ein. Die Vorschau zeigt die spätere Geländehöhe, die betroffenen Quadratmeter samt Böschung, den Zeitbedarf und die Kosten. Bei „Einebnen“ legt der erste Punkt die Zielhöhe fest. „Glätten“ mildert Übergänge. „Nullhöhe“ setzt nur die gewählte Fläche auf die Ausgangshöhe.

**Ein erster Versuch** gelingt auf einer freien Fläche von 2 × 2 m. Mit 40 cm Höhe brauchst du einschließlich Böschung 4,8 m³ Erde. Ohne Vorrat kosten 5 m³ insgesamt 20 €. 0,2 m³ bleiben übrig. Wer vorher anderswo Boden abträgt, spart den entsprechenden Zukauf. Bestehende Wege, Eingänge, Brunnen, Bauten, Beete und die Grundstücksgrenze brauchen Abstand.

Erst **Auftrag** schickt deine Figur los. Bis zum Abschluss ist **Stopp** kostenlos. Auf der ebenen Terrasse kannst du ein Beet anlegen und einen Kiesweg den Hang hinaufführen. Am Hang kosten die Wege mehr Zeit. Erdarbeiten sind freiwillig. Der flache Startgarten bleibt vollständig nutzbar.

## Weitere Werkzeuge

- **Gärten zeichnen.** Wähle unter Beete das Rechteck, den Pinsel oder den Umriss. Grün markiert die geplante Arbeit, Rot ausgelassene Stellen. Verändere Beet- und Reihenlücken. Nach „Beete anlegen“ arbeitet die Figur die Reihe ab. Mit „Metergenau“ setzt du die erste Ecke auch zwischen die üblichen Rasterpositionen.
- **Wege und Zäune.** Bei einer Kurve zunächst von Anfang bis Ende ziehen, loslassen, den Bogen mit der Maus formen und klicken. Bereits vorhandene Anschlüsse bleiben bei der Abrechnung frei. Wähle Breite und Belag und prüfe den Gesamtpreis vor „Strecke bauen“. Mit Strg + Z nimmst du im Werkzeug die letzte unveränderte Strecke zurück.
- **Ernte einlagern.** Der kleine Korb fasst 6 Stück. Im Handel gibt es den großen Korb für 45 € mit 14 Plätzen und die Schubkarre für 135 € mit 24 Plätzen. Die Schubkarre lässt sich direkt kaufen. Für Mira gilt die Korbgröße.
- **Lieferungen verfolgen.** Wähle im Handel Ware, Menge, Person und Stand. Die Lieferung beginnt mit der Abholung am Wohnhaus. Ein Klick auf eine Auftragskarte folgt der Person. Nach einem Abbruch unterwegs wird die Ware zurückgebracht. Umsatz entsteht erst bei der Übergabe.
- **Bessere Sicht.** Der Zoom hält den Bodenpunkt unter dem Mauszeiger. Beim Folgen werden verdeckende Gebäude durchsichtig. Haus, Brunnen, Wiesenbewuchs, Wege, Zäune und Figur sind überarbeitet.

## Spielen

Die Windows-ZIP vollständig in einen eigenen Ordner entpacken und **BloomAndProsper.exe** neben der PCK-Datei und dem Datenordner starten. Der erste Hof hat 32 €, Haus, Brunnen und Saatgut. Beginne mit **Beete**, **Saatgut** und **Gießen**. Oben rechts öffnest du **Ausruhen**.

**K** öffnet die Betriebsübersicht. Hier siehst du trockene Beete, reife Pflanzen, fehlende Versorgung und abholbare Waren. Du kannst direkt einen neuen Stall oder eine Küche planen und später zu jedem Gebäude springen. **M** öffnet den Handel, **J** das Hofbuch, **F1** die Hilfe und **F2** die Spielstände. Die [Kurzanleitung](native/TalTests/SPIELSTART.txt) erklärt den Weg zum ersten Verkauf, zur Nachzucht und zum ersten Glas Konfitüre.

## Spielstände während der Entwicklung

Speichern und Laden müssen im selben Entwicklungsstand funktionieren. Künftige Vorabversionen dürfen bei Formatwechseln ein neues Spiel erfordern. In diesem Fall informiert der Änderungshinweis darüber. 0.2.0.4 verwendet denselben Profilordner und dasselbe Speicherformat wie 0.2.0.3. Geländedaten sind zusätzliche Felder. Für eine Rückkehr zur vorherigen Version den früheren Spielstand verwenden. Vor dem Ausprobieren einer neuen Version empfiehlt sich eine Kopie des Ordners. Der erste Start mit leerem Zielprofil kann Spielstände aus der früheren Fassung mit BPTAL01 übernehmen. Die Originale bleiben dort. Später gelöschte Kopien werden beim Neustart nicht erneut importiert. F5 speichert. Vor dem Neuladen des aktiven Hofs fragt das Spiel auch bei F9 nach.

Der frühere interne Arbeitsname „Weitental 1“ bezeichnet den Vorgänger (d0af0a2) auf dem verfügbaren Stand 0.2.0 (34f4351). Die späteren Alpha-Quellen, ihr vollständiges Register und ihre Referenzspielstände lagen für diesen Abgleich nicht vor. Ein Spielstandimport aus der Alpha-Reihe oder aus dem früheren 2D-Spiel wird nicht angeboten. Die Versionsressource des Windows-Exports lautet 0.2.0.4. Die Spieltests liefen unter Linux, der Windows-Spieltest steht aus.

## Am Projekt weiterarbeiten

Einstieg über **native/Tal/project.godot**. Das Archiv enthält die aktiven Quellen, Inhalte, Tests, Exportvorgaben und die Git-Historie. Die 2D-Vorgänger in native/Client und src sowie die Unterlagen der Version 0.2.0 im Hauptverzeichnis bleiben historische Referenzen.

- [Bedienstandard und Mechanikprüfung](docs/Weitental2/UI_STANDARD.md)
- [Master-Konzept und Roadmap](docs/Weitental2/MASTER_CONCEPT.md)
- [Anforderungsregister](FEATURE_REGISTRY.md) · [Durchsuchen](Anforderungsregister.html) · [Prüfbericht](REGISTRY_AUDIT.md)
- [Aktuelle Migrationsprüfung](MIGRATION_MATRIX.md) · [Git und Arbeitsweise](BESTANDSSCHUTZ.md) · [Prüftabelle](MECHANIKEN.tsv)
- [Bisherige Migrationsprüfung](docs/Weitental2/FEATURE_REGISTRY.md)
- [Architektur, Spielbalance, Grafik und Speicherformat](docs/Weitental2/ARCHITECTURE.md)
- [Testnachweise, Build-Anleitung und offene Prüfungen](docs/Weitental2/TESTING.md)
