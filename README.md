# Bloom & Prosper – Deine Welt, dein Hof

**0.2.0.28 · Bloom Intelligence · 15. Dezember 2026 · Windows x64**

[Windows-Spiel herunterladen](https://raw.githubusercontent.com/themakina/Bloom-Prosper/refs/tags/paket-0.2.0.28-windows-x64/Bloom-Prosper-0.2.0.28-Windows-x64.zip) · [Prüfsumme](https://github.com/themakina/Bloom-Prosper/blob/paket-0.2.0.28-windows-x64/SHA256SUMS.txt)

Entpacke das ZIP vollständig und starte **BloomAndProsper.exe**. Öffne mit **Esc → Bloom Intelligence → Tagesplanung** die Wege im Dorf und die Pflege deiner Beete. Die lokale Modellwahl ist freiwillig.

Wähle **Vegetation → Standort** und vergleiche ein Beet am Haus mit der offenen Wiese. Unter **Bestand** kannst du einzelne Pflanzen untersuchen. **Pflanzenverlauf** zeigt dir, wie Wasser, Licht und Pflege über die letzten zwölf Spieltage zusammenwirken. In **Spielregeln** stellst du die zusätzlichen Risiken für diesen Hof ein.

[Einstieg in die neuen Spielwege](WEITENTAL.md) · [Anforderungsregister](Anforderungsregister.html) · [Prüfbericht](docs/Weitental2/TESTING.md)

Mit **F1** öffnest du die Anleitung zum aktuellen Menü. **Strg + K** findet auch Spielobjekte, Produkte und Tasten. **F8** zeigt Sperrgründe. Unter **Hilfe → Lernwege** übst du am eigenen Hof. Der **Hofrat** erklärt aktuelle Probleme und führt zu möglichen Lösungen.

Unter **Handel → Lieferungen → Kühltechnik** vergleichst du die Stromkosten, den Zeitgewinn für deine Ware und die Folgen für andere Schuppen. **Alternativen prüfen** zeigt bei einer blockierten Tour bis zu drei mögliche Fahrten. Aus Hofkasse und Wasserbuch führt ein direkter Rückweg zur vorherigen Auswahl. [Kühlung und Touren im Detail](docs/Weitental2/FRISCHE.md)

Unter **Bauen → Eigenbau → Material prüfen** planst du den nächsten Schritt oder das gesamte Gebäude. Bestimme, wie viel Geld nach der Direktbestellung übrig bleiben soll. In der Einkochküche zeigt **Prüfen**, welche Güte du verarbeiten kannst, was fehlt und wann ein Ansatz fertig wäre. Die Kompostansicht verweist bei Engpässen auf die passende Übersicht.

[Quellcode auf GitHub](https://github.com/themakina/Bloom-Prosper) · [Originalhistorie bis 0.2.0.23](https://github.com/themakina/Bloom-Prosper/tree/archiv/git-0.2.0.23)

Die Entwicklung läuft auf **main**. [Beide Vorgängerstände und der ursprüngliche SHA-1-Verlauf](Historie/README.md) bleiben gesichert. Das fertige Windows-Paket liegt unter einem eigenen Download-Tag im selben Repository.

## Interaktive Fachmarktvorschau

Die [Vorschau](vorschau) lässt sich aus diesem Stand neu bauen. Sie nutzt den Spielkern und die Godot-Modelle für einen getrennten Probebesuch. Ihre Browseroberfläche und ihr lokaler Speicher sind vom Windows-Spiel unabhängig. Der Funktionsumfang reicht vom Marktbesuch bis zur ersten Beetpflege.

## Einstieg im Spiel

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

Unter **Saatgut** wählst du die Dichte im Beet. Achte auf Saatverbrauch, Wasser und Güte. Mit **J** öffnest du das Hofbuch. **Der Talbote** zeigt den Tagesbericht und einen Rat für deinen Hof. Mit **F10** blendest du die Oberfläche für eine Kamerafahrt aus. Mit **Esc** kehrst du zurück.

**Bei Regen** füllt sich der Boden im Freien. Die Wasseransicht zeigt die Reserve der Wiese und der einzelnen Beete. Die Gewächshauskulturen benötigen unter dem Dach weiterhin Wasser. Die [Bedarfstabelle der acht Gartenkulturen](docs/Weitental2/MASTER_CONCEPT.md#bodenfeuchte-und-wasserbedarf) erklärt die Unterschiede.

Ziehe eine Fläche auf und passe die Abstände direkt in der Vorschau an. Bestätige mit **Beete anlegen**. Ein Rechtsklick öffnet das Objektmenü. **Strg + F** durchsucht den Hof. Unter **Menü → Bedienung** kannst du Fensterposition, Schrift, Kontrast, Schnellzugriff und Kürzel für die Menüs verändern.

Öffne mit **T** die Erdarbeiten. Setze einen Hang zurück, schütte eine Terrasse auf oder glätte eine Böschung. Die Figur erledigt den Auftrag zu Fuß. Abgetragene Erde steht danach auf deinem Hof bereit. Ziehe einen Umriss, lege einen Kiesweg zum Haus und entscheide, ob du das Geld aus der ersten Ernte für mehr Saatgut, einen großen Korb oder einen Hofstand ausgibst. Alles bleibt auf einem zusammenhängenden Hof. Die Uhr läuft über Mitternacht. Unter **Ausruhen** legst du fest, wann du aufstehen möchtest.

- [Verbindliches Hauptprojekt und Git-Prüfung](BESTANDSSCHUTZ.md) · [Migration](MIGRATION_MATRIX.md) · [Mechaniken](MECHANIKEN.tsv)
- [Zum Spiel und zu den Änderungen](WEITENTAL.md)
- [Anleitung vom ersten Beet bis zur ersten Lieferung](native/TalTests/SPIELSTART.txt)
- [Bedienstandard und Prüfung der acht Referenzmenüs](docs/Weitental2/UI_STANDARD.md)
- [Master-Konzept und Roadmap](docs/Weitental2/MASTER_CONCEPT.md)
- [Anforderungen durchsuchen](Anforderungsregister.html) · [Bewertung historischer Statusangaben](REGISTRY_AUDIT.md)
- [Aktuelles Prüfregister](FEATURE_REGISTRY.md) und [Systemaufbau](docs/Weitental2/ARCHITECTURE.md)
- [Ergebnisse, Prüfschritte, Windows-Export und offene Abnahmen](docs/Weitental2/TESTING.md)

Das aktive Godot-4.5.1-.NET-Projekt liegt in [native/Tal](native/Tal/project.godot). Die Simulation nutzt [Tal.Core](native/TalCore) und [Bloom.Core](native/Core). Unter Windows die Spiel-ZIP vollständig entpacken und **BloomAndProsper.exe** starten. Der Export wurde unter Linux gebaut. Die Windows-Laufzeitprüfung steht noch aus.

Die [Dokumentation zum Sonnenhof](SONNENHOF.md) gehört zur früheren 2D-Ausgabe. Die dort genannten Münzen, Tasten, Karten, Angebotsregeln, Anforderungen und Testergebnisse gelten für den historischen Stand 0.2.0. Die frühere 3D-Grundlage ist im [Archiv](docs/Weitental/MASTER_CONCEPT.md) beschrieben. Interne Entwicklungsnamen in Verzeichnissen und Testmeldungen bezeichnen Versionen des Projekts.
