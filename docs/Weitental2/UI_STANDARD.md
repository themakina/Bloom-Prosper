# Bedienstandard und Mechanikprüfung für Bloom & Prosper

## Schaltflächen · Rollen, Zustände und Prüfung

Seit 1.0.0.0. Alle Schaltflächen des 3D-Spiels entstehen in `native/Tal/Faces.cs`. Farben, Maße, Abstände, Schriftgrade und Zeiten stehen in `native/Tal/Botanical.cs`. Ein Fenster wählt eine Rolle und zeichnet keine eigene Fläche. Alle Aufrufe tragen dieselben Parameter wie `Button`, der Name unter `control` bleibt das Ziel für Proben und Lernwege.

| Rolle | Aufruf | Verwendung | Erkennbar an |
| --- | --- | --- | --- |
| Haupthandlung | `Button(…, primary:true)` | Der naheliegende nächste Schritt. Höchstens eine je Karte | Salbeifläche mit dunkler Schrift |
| Nebenhandlung | `Button(…)` | Alles Weitere | Petrolfläche mit Elfenbeinschrift |
| Bestätigen | `ConfirmButton` | Buchen, kaufen, Auftrag erteilen. Zählt als Haupthandlung | Salbeifläche mit Haken |
| Abbrechen | `CancelButton` | Zurück ohne Folgen | Rahmen ohne Fläche |
| Kritisch | `RiskButton(…, armed)` | Löschen, abbauen, vergessen. `armed` ist die zweite Stufe der Rückfrage | Terrakotta mit Warnzeichen |
| Werkzeug | Werkzeugleiste | Das dauerhaft gewählte Werkzeug | Goldfläche mit Marke |
| Auswahl | `ChoiceButton(…, selected)` | Eine von mehreren Möglichkeiten, etwa Regelstufe oder Profil | Messingrahmen und Marke unter dem Text |
| Umschalter | `SwitchButton(…, on)`, im engen Raster `ToggleButton(…, on)` | An oder aus. Mehrere gleich große Umschalter nebeneinander, etwa Wochentage, nutzen `ToggleButton` | Schieber links, Messing bei an. Im Raster ohne Schieber mit Messingrahmen und Marke |
| Reiter | `TabButton`, `TabStrip` | Seiten eines Fensters | Hellere Fläche und Messinglinie |
| Blättern | `PageButton` | Seiten einer Liste, Zoom und Steuerkreuz der Landkarte | Am Anschlag matt ohne Schloss, der Grund steht im Hinweis |
| Hinweis | `NoticeButton(…, due)` | Ziel, bei dem gerade etwas ansteht | Ruhige Hervorhebung, solange `due` gilt |
| Verweis | `LinkButton`, `NoticeLink(…, due)` | Weg in ein anderes Fenster oder zurück, vor allem im Fensterkopf | Ohne Fläche, leise wie ein Reiter, Pfeil ↗ hinüber oder ← zurück |
| Zeile | `RowCard`, `RowFace` | Listenzeile als Auswahl. Der Inhalt folgt vom Aufrufer | Hellere Fläche und Messingbalken links |
| Kachel | `ChoiceCard` | Auswahl mit eigenem Inhalt, etwa Wertungen und Schauklassen der Hofchronik | Messingrahmen ohne Marke, der Inhalt folgt vom Aufrufer |
| Kontext | `ContextButton` | Handlung an einem Objekt der Welt | Wie die Nebenhandlung |
| Symbol und Menge | `Button(…, "×")`, `"+"`, `"−"`, `"‹"`, `"›"`, `SymbolButton` | Schließen und schrittweise ändern | Eigenes Zeichen statt Text |

**Reiter und Platz für die Karte.** In einem Fenster bleibt nur der gewählte Inhalt sichtbar und bedienbar. Unterseiten eines Fachbereichs teilen sich Auswahl, Filter und noch gültige Eingaben. Ein Reiterwechsel löst keinen Kauf und keinen Auftrag aus. Eine gesperrte Aktion erklärt den Grund auf der sichtbaren Seite. In einem Dialog behält ein per Eingabe oder Leertaste gewählter Reiter seinen Fokus anhand der Kennung. Im Kartenmenü springt der Fokus in die gewählte Liste. Prüfe die Wege mit F6, Pfeilen, Tab und Esc sowie nach erneuter Auswahl des aktiven Reiters.

**Zustände.** Zeiger, gedrückt, ausgewählt, Tastaturfokus, deaktiviert, gesperrt, Verarbeitung, Erfolg, Fehler, neu und Aufmerksamkeit entstehen zentral. Der Fokus ist ein äußerer Elfenbeinring und bleibt neben einer Auswahl sichtbar. Jeder Zustand trägt zusätzlich zur Farbe eine Form, einen Rahmen oder ein Zeichen.

- **Gesperrt** · `blocked:"Grund"` übergeben. Die Schaltfläche zeigt ein Schloss, der Klick nennt den Grund und F8 springt zu ihr. Sie zählt nicht als ausführbare Handlung. Passt das Schloss nicht vor die Beschriftung, steht es in der rechten oberen Ecke. Würde es dort die Beschriftung berühren, sitzt es als kleine Marke auf der Oberkante. Ist auch dort kein Platz, steht es doch vor der Beschriftung, die dafür kleiner wird. Warnzeichen, Haken und Verarbeitung folgen derselben Regel (*in Entwicklung auf main*).
- **Deaktiviert** · `enabled:false` ohne Grund, nur wenn es nichts zu erklären gibt. Die Regelprüfung meldet eine solche Schaltfläche als „Gesperrt ohne Grund“, außer beim Blättern, an Reitern und an Symbolen (*in Entwicklung auf main*).
- **Erledigt** · `DoneButton(…, title, note)` für bereits Getanes. Matt und ohne Schloss.
- **Aufmerksamkeit, neu, Verarbeitung** · `Attend(name)`, `Fresh(name)` und `Busy(name)` je Bild aufrufen, solange der Zustand gilt. Während der Verarbeitung nimmt die Schaltfläche keine Eingabe an. Eine laufende Anfrage im Hintergrund zeigt Verarbeitung statt einer Sperre, so an **Lokalen Rat fragen**, **Wunsch prüfen** und **Lokale Empfehlung für Schritt 1** (*in Entwicklung auf main*). Wie jede Marke gilt sie ein Bild nach, Proben warten nach dem Ende zwei Bilder.
- **Erfolg und Fehler** · entstehen aus dem Ergebnis des Klicks und klingen von selbst ab.

**Am Auslöser.** `Brief(name, …)` hinterlegt, wofür und wo eine Handlung gilt, Kosten, Wirkung, Voraussetzung, Sperre und Ausweg. `BriefLines` zeichnet die Angaben neben die Schaltfläche. Es stehen nur Werte aus dem Spielkern darin. Vorbilder sind `PourBrief` am Beet und `PayBrief` im Fachmarkt. Die Werkzeuge der Leiste holen ihre Angaben aus `GardenBrief(id)`: Bedarf aus dem Spielstand, Grundzeit je Beet, Teilgabe, Sperre und Ausweg, bei Bauen, Land und Handel Grundpreise, Grundstückspreise, Kasse und wartende Abholung. Käufe nennen die festen Zahlungen aus `Forecast()` und warnen, wenn der günstigste Kauf sie nicht mehr deckt. Jede Angabe passt bei größter Schrift in höchstens zwei Zeilen; die Werkzeugprobe misst das mit `BriefOverflow`. Der Hinweis steht über oder unter der Schaltfläche und lässt Fokusring und Auswahl frei (*in Entwicklung auf main*).

**Regeln.** Eine Auswahl ist nie eine Haupthandlung: Reiter, Stufen, Profile und Filter nutzen `TabButton`, `ChoiceButton` oder `SwitchButton` und nicht `primary`. Beschriftungen werden nicht gekürzt. Bei Enge werden erst die Abstände schmaler, dann der Schriftgrad kleiner, dann zwei Zeilen genutzt. Ein Tastenkürzel am Ende der Beschriftung steht nach drei Leerzeichen, etwa `"Speichern   F5"`, und wird leichter gesetzt. Braucht die Beschriftung zwei Zeilen, steht die Handlung oben und das Kürzel abgesetzt darunter. Eine Teilung fällt nie in das Kürzel. Trefferflächen sind mindestens 20 Pixel hoch und breit und überlagern einander nicht. Buchende und umschaltende Rollen lösen bei einem Doppelklick einmal aus, Mengentasten zweimal. Eigene Flächen mit `Box` und `hits.Add` sind keine Schaltflächen im Sinn dieses Standards und werden durch `RowCard`, `RowFace` oder eine Rolle ersetzt. Ausgenommen sind Zeigerflächen, die den Ort des Klicks lesen: Minikarte, Naturkarte und die Halte der Gartenroute.

**Reihen.** *In Entwicklung auf main.* Platten nebeneinander, mit gleicher Ober- und Unterkante und höchstens 24 Punkten Abstand, bilden eine Reihe. Ihre einzeiligen Beschriftungen stehen im kleinsten Grad, den eine von ihnen für sich braucht. `SettleRows` in [Faces.cs](../../native/Tal/Faces.cs) fasst die Reihen eines Bildes zusammen, im nächsten Bild gilt der gemeinsame Grad. Reiter, Verweise, Werkzeuge und Mengentasten bilden keine Reihe. Zieht eine enge Platte ihre Reihe unter 16 Punkte, die Platte verbreitern oder kürzer benennen, wie „Zurücksetzen“ an der Regenstation und „Gruppe auflösen“ im Zonenfenster. Auch ihre Zustandszeichen stehen an einer Stelle: Steht eines in der Ecke, weil daneben kein Platz ist, rücken die übrigen der Reihe ein Bild später auch dorthin.

**Prüfung.** `--tal-check --tal-schalter` zeigt den Musterbogen mit allen Rollen und Zuständen, spielt Werkzeugwechsel, Gießen, die Angaben der Gartenwerkzeuge, Kauf und Abbruch, prüft Spielmenü und Hofbuch (`OK RUHIGE MENÜS`) und öffnet die Fenster in 1280 × 720, 1920 × 1080 und 2560 × 1080 mit je drei Skalierungen. Die Regeln laufen außerdem in jeder Clientprobe mit. Ein Befund nennt Regel, Ansicht und Schaltfläche:

| Befund | Bedeutung | Abhilfe |
| --- | --- | --- |
| Mehrere Haupthandlungen | Zwei ausführbare Salbeiflächen in einer Karte | Auswahl, Reiter und Hinweise auf ihre Rolle umstellen, nur den nächsten Schritt mit `primary` lassen |
| Gekürzt | Die Beschriftung passt auch zweizeilig nicht | Kürzer benennen oder die Fläche verbreitern |
| Kleine Trefferfläche | Kante unter 20 Pixeln | Fläche vergrößern |
| Kontrast | Schrift zu Fläche unter 4,5 zu 1, matt unter 3 zu 1 | Keine eigenen Farben setzen |
| Außerhalb, Überlagerung | Ziel ragt aus dem Bild oder liegt auf einem anderen | Lage im Fenster korrigieren |
| Meldung verdeckt, Meldung außerhalb | Die Meldung über einem großen Fenster liegt auf einer Schaltfläche oder ragt aus dem Bild | Das Fenster lässt oben oder unten mindestens 44 Pixel frei |
| Platte in der Kopfzeile | Eine Haupt- oder Nebenhandlung liegt in den oberen 104 Pixeln eines großen Fensters oder im Kopf eines Seitenfensters bis zur Linie unter dem Titel (*im Seitenfenster in Entwicklung auf main*) | Als `LinkButton` führen oder in den Inhalt zu dem verschieben, was sie ändert |
| Text in Fläche | Eine Zeile im Fenster ragt teilweise in eine Schaltfläche, meist die letzte Zeile eines Absatzes, der mehr Zeilen braucht als vorgesehen. *In Entwicklung auf main* | Zeilen des Absatzes mit `Rows` zählen und die Flächen darunter um ganze Zeilen verschieben, wie in den Betriebsregeln und am Offenstall |
| Text über Text | Zwei Zeilen im Fenster liegen übereinander. *In Entwicklung auf main* | Wie bei Text in Fläche, oder den längeren Text kürzer fassen |
| Verweis ohne Pfeil | Ein `LinkButton` ist zu schmal für Pfeil und Beschriftung und zeigt nur Text. *In Entwicklung auf main* | Breite mit `LinkFit(Titel, Schriftgrad)` setzen |
| Zeile gekürzt | Eine Zeile im Fenster oder in seiner Meldung passt auch in 13 Punkten nicht und endet mit „…“. *In Entwicklung auf main* | Abstände und Text kürzen, sonst `Twofold` für zwei Zeilen, `Listed` für Namenslisten mit gezähltem Rest oder `Gist` für eine Kurzfassung am Satzende mit vollem Text am Zeiger |
| Kleinstschrift | Eine Zeile im Fenster oder in seiner Meldung soll in 16 Punkten oder größer stehen und passt bei Textgröße 100 erst in 13 Punkten. *In Entwicklung auf main* | Eine eigene Zeile je Angabe oder `Twofold` für zwei Zeilen zu 15 Punkten, wie im Kamerafenster und am Offenstall |
| Leerer Fensterboden | Ein offenes Seitenfenster endet mehr als 90 Punkte unter seinem untersten Inhalt, gemessen an Zeilen, Flächen und Kästen. *In Entwicklung auf main* | Die Höhe in `Side` nach dem Zustand wählen, rund 30 Punkte unter dem untersten Inhalt |
| Zeichen verdeckt | Das Zustandszeichen einer Schaltfläche, etwa ein Schloss, berührt in der Ecke oder auf der Oberkante eine Zeile oder eine andere Fläche im Fenster. *In Entwicklung auf main* | Über der Platte Platz für die Marke lassen oder die Platte verbreitern, Blättertasten als `PageButton` führen, sie sind am Anschlag matt ohne Schloss |
| Gesperrt ohne Grund | Eine gesperrte Schaltfläche nennt am Zeiger und über F8 keinen Grund. Blättern, Reiter und Symbole am Anschlag sind ausgenommen. *In Entwicklung auf main* | `blocked:"Grund"` statt `enabled:false` übergeben, am Anfang und Ende einer Liste `PageButton` mit Grund im Hinweis, wie im Ernteplan und in der Morgenrunde |

**Textregeln.** *In Entwicklung auf main.* Text in Fläche und Text über Text messen den Schriftkörper einer Zeile ohne den Freiraum für Ober- und Unterlängen. Sie gelten in Seitenfenstern und großen Fenstern. Marken und Schilder der Hofansicht unter einem Seitenfenster, das Weltmenü und die Zeigerschicht mit Hinweis und Fokusring zählen nicht. Die Hilfeprobe (`--tal-check --tal-hilfeziele`) misst außerdem jede Anleitung aus `Wegweiser.psv` an ihren Feldern im Hilfefenster: höchstens fünf Zeilen „So geht’s“ und vier Zeilen „Folgen und Alternativen“. „Zeile gekürzt“ zählt jede Zeile von `T`, die `WriteSized` mit „…“ beendet, im Fenster und in seiner Meldung. „Kleinstschrift“ zählt nur bei Textgröße 100 und nur Zeilen ab 16 Punkten. Kleinere Zeilen wie die Kopfzeile eines Seitenfensters und Zeilen bei größerer Textgröße dürfen bis 13 Punkte nachgeben. Absätze mit Höchstzahl an Zeilen (`Paragraph`) enden bewusst mit „ …“ und zählen nicht.

**Schilder der Hofansicht.** *In Entwicklung auf main.* Namensschilder, das Marktschild und die Marken der Handgriffe überdecken einander nicht. Ein späteres Namensschild rückt auf gleicher Höhe neben ein früheres, seine Linie zur Figur setzt über fremden Schildern aus. Ortsschilder wie „Mein Hof“ und Bodenpreise kommen zuletzt und stehen bei Bedarf unter ihrem Anker oder fehlen in diesem Bild. Außerhalb des Landkaufs nennt nur das Marktschild das Dorf. Die Weltprobe (`--tal-check --tal-welt`) prüft das in der Karte.

**Fensterkopf, Menüs und Hinweisband.** Der Kopf eines Fensters trägt Ort, Titel, Reiter und Verweise, aber keine Platte. Der Titel eines Seitenfensters wird höchstens bis 20 Punkte verkleinert, ein längerer Name wie „Konstantinopeler Apfelquitte“ steht in zwei Zeilen, getrennt an einem Leerzeichen oder nach einem Bindestrich (*in Entwicklung auf main*). Wege in ein anderes Fenster sind Verweise mit Pfeil ↗, Rückwege wie „Zum Hofbuch“ oder „Zurück zum Handel“ zeigen ←. **Zeigen**, das nur die Kamera lenkt und das Fenster offen lässt, ist eine Platte wie **Vorige** und **Nächste** (*in Entwicklung auf main*). Den Pfeil wählt `LinkButton` nach dem Anfang der Beschriftung: „Zum“, „Zur“ und „Zurück“ zeigen ←. Ein Weg hinüber heißt deshalb ohne „Zum“, etwa **Dorfsee** in der Bauplanung (*in Entwicklung auf main*). Trägt ein Weg hinüber einen eingeführten Namen mit „Zum“ oder „Zur“, etwa **Zum Regal** im Fachmarkt, setzt der Aufruf `across: true` und der Verweis zeigt ↗. Ein Rückweg ohne „Zum“, etwa **Handel & Vorräte** im Fachmarkt, setzt `back: true` und zeigt ← (*in Entwicklung auf main*). Handlungen stehen im Inhalt bei dem, was sie ändern, etwa „Kundengebote“ in der Zeile des Hofstands. Das Spielmenü ist eine Liste in zwei Gruppen (Spiel, Einstellungen) mit **Weiterspielen** als einziger Haupthandlung, Vollbild und Kamera sind Umschalter. Hof durchsuchen, Regenstation, die Lichtautomatik und der Hauptschalter für den Ton stehen nur an ihrem Ort (Mehr, Hoflaterne, Ton und Musik). Das Hofbuch führt links über seine zehn Seiten in drei Gruppen (Lage, Geld, Hof und Dorf). Das Hinweisband unter einem Fenster ist ein Streifen mit Hilfe, Lernschritt, Wissen und Hofrat als Verweisen. Eine dichte Seite zeigt ihre Bereiche als Reiter und davon einen zur Zeit, etwa Personal → Team mit Schicht, Zuständigkeit sowie Lohn und Entwicklung. Listen von Waren, Einträgen oder Gliedern sind Zeilen oder ruhige Karten (`RowFace`, `RowCard`), der Preis steht als Text in der Zeile. Gekauftes und Erledigtes steht als Zeile da, nicht als gesperrte Platte. Zurücksetzen erscheint nur an Werten, die vom Standard abweichen. Was nur die Kamera lenkt, etwa Folgen oder Zentrieren, steht ohne Platte. *Seit 1.1.0.0.* Erklärungen zu Auswahlknöpfen, Reglern und Feldern stehen im Hinweis beim Zeigen, nicht als Fußzeile darunter. Sichtbar bleibt nur eine ungültige Eingabe (*in Entwicklung auf main*, zuerst an der Gießkanne). Ob ein Fenster groß ist, folgt aus der Liste der Seitenfenster `IsSide`: Jedes offene Fenster außer den Seitenfenstern und dem Weltmenü hat unten den Streifen mit Hilfe, Wissen und Hofrat, auch die Landkarte (*in Entwicklung auf main*). Ein Fenster in der Form eines Seitenfensters steht in dieser Liste, damit Kopf- und Werkzeugleiste bleiben und es Lage und Größe der Seitenfenster übernimmt, so auch die Mischkultur. Marken in der Welt wie die Vorschau einer Teilung zeichnet der Weltdurchgang, damit sie unter dem Fenster liegen. Ein Seitenfenster meldet einen Umriss auf dem Boden mit `PanelForm` an, statt ihn selbst zu zeichnen. Die Regel „Weltmarke im Fenster“ meldet jeden Umriss, den ein Seitenfenster selbst zeichnet. Neben einem links angedockten Seitenfenster beginnt das Hinweisband hinter der Navigation (*in Entwicklung auf main*). Ortszeile und Kopfzeile stehen über `Caps` in Großbuchstaben, Einheitenzeichen hinter einer Zahl behalten ihre Schreibweise, etwa „4 m²“ und „72 × 72 m“.

**Meldungen.** Die Meldung zu einem großen Fenster steht im freien Streifen darunter, sonst darüber, und wird bei schmalem Streifen flacher. Sie verdeckt so keine Schaltfläche am Fensterrand. Die Formatprüfung zeigt dafür in jeder Fensteransicht einmal eine Meldung. *Seit 1.1.0.0.* Eine lange Meldung steht in zwei Zeilen statt mit „…“. Sie wird höchstens bis zur Größe der zweiten Zeile verkleinert und bevorzugt an einem Trenner nahe der Mitte geteilt (*in Entwicklung auf main*).

**Speicher je Bild.** Texte, die in jedem Bild stehen, entstehen nur bei neuem Wert, etwa mit `Held`. Keine Arrays, LINQ-Abfragen mit Variablen aus der Umgebung oder Methodengruppen als Delegat im Zeichenweg. Der Musterbogen bleibt unter 2 kB je Bild. *Seit 1.1.0.0.*

Felder, Regler, Listen und Umschalter aus Godot erhalten ihr Aussehen in `Controls.cs` aus denselben Werten. Die Pfeile der Zahlenfelder sind Platten der Mengentaste mit eigenen Winkeln und werden am Ende des Bereichs matt (*in Entwicklung auf main*). Die Sichtprüfung unter Windows mit echter Grafikkarte steht aus und ist kein Teil der Linux-Proben.

## 0.2.0.26 · Abnahme neuer Tätigkeiten

Prüfe für jede Funktion Auffindbarkeit, Zugang, Nutzen, Bedienung, Voraussetzungen, Sperrgrund, Folgen und Querverweise. Pflege den Einstieg in Opportunities.cs, die Anleitung in Wegweiser.psv und das Ziel in Journey.cs. Kosten und Zeiten kommen aus derselben Vorschau wie der Auftrag. Geplante Inhalte bleiben erkennbar.

Die Freigabe prüft mit Methoden.dll --hilfe native die Menüfälle, Sperrgründe und Ziele. Der Client prüft Anleitungen und Rückwege mit --tal-check --tal-ux sowie alle Einstiege mit --tal-check --tal-hilfeziele. Eine menschliche Abnahme erfordert einen tatsächlichen Spieltest.

## 0.2.0.25 · Entwürfe und Rückwege

Die Tabelle „Stufen vergleichen“ trennt Netzbedarf und Kosten je Anlage von den tatsächlich erwarteten Ausgaben aller Anlagen. Grenzen werden in Cent eingegeben. Die gewählte Stufe und das Limit wirken in dieser Ansicht erst nach Bestätigung. Das Verlassen des Vergleichs ohne Übernahme behält die bisherigen Einstellungen bei.

Bei einem gesperrten Transport muss die Ansicht den Grund nennen. Eine angebotene Alternative zeigt Start, Ziel, Umfang und Zeit. Der Spieler kann zur alten Auswahl zurückkehren. Die Übernahme als Entwurf darf keinen Auftrag auslösen. Über den Rückweg einer direkt geöffneten Detailansicht bleiben Ort und Auswahl erhalten. Nach Schließen und Laden eines anderen Hofes darf keine alte Rückkehraktion wirksam sein.

## 0.2.0.24 · Bezugsquellen und Reserven

Materialbedarf, gebundener Zulauf und unverbindlicher Kaufentwurf stehen getrennt. Der erste unvollständige Schritt begrenzt den Vorschlag. Bei ungültiger Rücklage muss die Bestätigung gesperrt bleiben. Bei einer Mengenänderung gilt dieselbe Rücklage. Das Wagenlimit ist separat.

Eine gesperrte Kochaktion öffnet die Prüfung für genau diese Güte. Erst ein eigener, gültiger Kochauftrag startet die Arbeit. Die Chargenauswahl zeigt bei ausgelagerter Ware zuerst den relevanten Lagerort. Ersatzwege müssen ohne Kredit, Kauf oder Verbrauch erreichbar sein.

## 0.2.0.21 · Von der Frage zur Handlung

Über **Möglichkeiten** und die Suche sind Einstieg, Sperrgrund und Anschlussaktion gemeinsam erreichbar. Eine gesperrte Handlung darf zu einer Voraussetzung führen. Geplante Inhalte bleiben als solche kenntlich. Die Hofpost fasst ähnliche Hinweise zusammen. Ungültige Eingaben erzeugen keinen dauerhaften Spielzustand. Ein direkter Sprung aus der Hilfe führt zur Auswahl oder Planung. Kosten und Aufträge brauchen eine ausdrückliche Aktion.

Bei Gegenständen müssen Zustand und Wirkung sichtbar zusammenpassen. „Bezahlt“, „unterwegs“ und „nutzbar“ sind verschiedene Zustände. Schalter zeigen die Stellung am Objekt. Einschalten eines Anschlusses bedeutet noch keinen Verbrauch. Eingabe und Regler verwenden denselben Einheitenbereich. Bei einer Teilmenge werden Komma und Punkt unterstützt. Geschlossene Packungen bleiben ganz.

Zur Prüfung gehören ein neuer manueller Hof, eine fehlende Voraussetzung, die erste Sammelaktion, ein Abbruch, erneutes Laden während der Arbeit und die tatsächliche Weiterverwendung. Die [konkreten Prüfungen](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.21.md) trennen automatisierte Abläufe von der persönlichen Abnahme.

## 0.2.0.19 · Grafik und Sicherungsvorschau

Grafikprofile beschreiben die effektiven Einstellungen. Abweichungen markieren, einzeln zurücksetzen und lokale Speicherfehler anzeigen. Beim Profilwechsel veraltete Messwerte verwerfen. F3 und F7 dürfen keinen Spielauftrag auslösen. Erst ab hundert Bildern einen Tiefwert anzeigen. Ohne verlässliche Gerätedaten bleibt der betreffende Wert unbekannt.

Bei Sicherungen Vorschau und Aktion trennen. Name, Ort, Tag, Kasse und Aufträge prüfen, bevor die Kopie auf einem freien Platz entsteht. Die Quelle bleibt bestehen. Das Angebot für den Schaugarten vom normalen Neustart absetzen. Fehlermeldungen müssen den nächsten sicheren Schritt nennen. [Bedienung und Nachweise](GRAFIK.md)

Grundregeln aus 0.2.0.18 · 14. Dezember 2026 · [Master und Roadmap](MASTER_CONCEPT.md) · [Architektur](ARCHITECTURE.md) · [Register](../../FEATURE_REGISTRY.md) · [Prüfprotokolle](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/TESTING-0.2.0.18.md)

## Absatzwege und Rückmeldung bei Grenzen

Die [Bedienfolge](FRISCHE.md) funktioniert ohne bezahlten Ausbau. Über Nachtvorschau, Charge und Tourplanung kann dieselbe Ware gewählt werden. Die Angebote erscheinen mit Käufer, Ort, Menge, davon heute fällig, Strecke, Zeitbedarf und Erlös. Ein Signal für die Auswahl ergänzt die Farbe. Die Detailkarte zeigt die ursprüngliche Losnummer und Frist. Das Zeitfenster endet an der letzten Übergabe. Ohne passende Auswahl darf die Schaltfläche zur Ausführung nicht anklickbar sein.

Die Regel „Nur diese Ladung“ vergleicht identische Warenpositionen. Zeit und Mindestmenge erlauben Regler und Zahlenangabe. Fehlt ein Ergebnis, eine konkrete passende Grenze anbieten, sofern die andere Bedingung erfüllbar bleibt. Erst eine Aktion des Spielers verändert die Grenze. Filtern, Blättern und Ansehen lösen keine Anfahrt aus. Ein bereits erfolgter Teilverkauf bleibt auch nach Abbruch im Verlauf. Ein roter Betrag allein ist keine ausreichende Verlustmeldung.

Prüfe in der [Clientfolge](../../native/Tal/FreightChecks.cs) den Erststart, die physische Übergabe, eine unpassende Minute, die verkürzte Auswahl, vollständiges Zurücksetzen und Laden nach Auftrag. In der Gebotsansicht 3,555 ablehnen, 205,90 als zulässigen Preis ohne Käufer behandeln und 3,50 bei passender Nachfrage genau einmal buchen. Jede weitere Eingabe muss zu den angezeigten Kosten und Empfängern passen. Der Betrieb des Kühlraums hängt vom Schuppen ab. Leistung und Kostenlimit sind je Standort einstellbar. Prüfen, ob Besetzung und physische Darstellung zusammenpassen.

## Hofatlas und Verarbeitung

Der Hofatlas öffnet sich aus dem Handel. Suche, Fachbereich, Spielbezug, Verweise und Rückverweise trennen Planung und spielbare Aktionen. Die Detailkarte darf einen Auftrag nur bei vorhandener Funktion anbieten. Beim Maschinenvergleich Energiepreis und passenden Anschluss ändern und auf die Abhängigkeit von Leistung, Stunden und Verbrauch achten. Ein Vergleich erzeugt weder Eigentum noch Kosten.

Bei der Gemüse- und Obstverarbeitung fehlende Ware, Hülle und Wasser getrennt erklären. Beim Einkauf den tatsächlichen Gesamtpreis und Regalplatz prüfen. Nach dem Wechsel zur Beschaffung den Rückweg zur Küche erhalten. Eine Herkunftsangabe für eine Sorte setzt ein sortenreines Los voraus. Vor der Abnahme hohe Skalierung, lange Namen, Fokus, Touchpad und Lesbarkeit in heller Umgebung mit Spielern prüfen.

Der Standard gilt für neue und überarbeitete Funktionen des 3D-Spiels. Die BP-Kennungen verweisen direkt auf das gemeinsame Register. **Geprüft** bedeutet hier, dass der genannte Ablauf unter Linux reproduziert wurde. Eine spielerische Abnahme durch Menschen, ein Windows-Spieltest sowie Zeit- und Lastmessungen auf den Referenzgeräten stehen aus.

## Pflanzenbuch und Anbauvergleich

Über Saatgut, Handel, Beetinspektor und Hofsuche gelangt man zum Buch. Im Buch pausiert die Welt. Filter grenzen die Liste ein, „Alle anzeigen“ entfernt auch den Suchtext. Nur auswählbare Kulturen dürfen zur Saat oder zum Baum führen. Die drei Saatseiten verwenden dieselben Schlüssel und dieselbe Dichte wie das Buch.

Ein Vergleich muss zur gewählten Dichte passen. Preisverlauf und Ersternte verwenden vorhandene Marktdaten. Fehlende Vortage bleiben leer. Eigene Notizen und Favoriten gehören zum Hof. Beim Wechsel des Hofes werden Ansicht und Vergleich zurückgesetzt. Der [Bedienversuch](../../native/Tal/BotanyChecks.cs) deckt Suche, Warnung, Einzelexemplar, Kauf, Ernteverzicht und Küchenrezept ab. Tastaturnavigation, lange Texte bei maximaler Schrift und Touchpad auf dem Referenzgerät sind separat abzunehmen.

## Aktuelle Prüfstellen

Die [30 Auftragsabschnitte](../Hofgarten/UI-Auftraege.psv) und das [Prüfregister](../../MECHANIKEN.tsv) gehören zur selben Datenbasis. Das Testprogramm protokolliert mehrere Teilabläufe zusammen. Der konkrete Prüfpunkt in InteractionChecks ist maßgeblich. Eine bestandene Sammelmeldung erteilt keine pauschale Abnahme für alle acht Menüs. Für den Fuhrpark fehlt der fahrzeugspezifische Ablauf. Die historischen Bildnamen bleiben erhalten. Aktuelle Laufproben sind im [Grafikprotokoll](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/docs/Weitental2/Tests9/Grafik-Linux.txt) einzeln aufgeführt.

Die Saatpalette bindet Auswahl, Vorschau, Bodenbedarf und echten Verbrauch an dasselbe Modell. Bei Saatmangel muss der Auftrag ohne Buchung abgewiesen werden. J führt zum Hofbuch und zur Tagesausgabe. Im Fotomodus muss die Kamera bedienbar bleiben, während Weltklicks, Arbeitsaufträge und Zeitsteuerung gesperrt sind. Ein Klick auf eine Empfehlung darf nur navigieren. Freie Abstandsmaße, drehbare Gebäudegrundrisse und kombinierbare Netzebenen sind noch nicht abgenommen.

## Arbeitsplan, Karte und Nahansicht

U öffnet den laufenden Arbeitsplan. Bei einer reinen Folge aus Bodenlockern, Aussaat, Jäten, Kompost, Handbewässerung, Wasserholen, Ernten, Pflücken und Einlagern öffnet „Gartenroute“ eine pausierte Bearbeitung. Kartennummern und Vor- und Zurückschalten wählen denselben Eintrag. Klicks neben den Nummern erzeugen keinen Gehen-Auftrag. Wartepositionen lassen sich innerhalb gleicher Arbeiten tauschen. Gelb markiert die Auswahl, die Nummer und die Detailzeile bleiben unabhängig von der Farbe lesbar. Das Fenster zeigt auch fehlende Liter, die Anzahl der Brunnenstopps und bei Tageswechsel einen Zeitvorbehalt. Zeitersparnis und entfallene Arbeit sind beim Auslassen gemeinsam zu beurteilen.

Esc, Schließen und „Verwerfen“ lassen die bestätigte Liste bestehen. Das Verlassen der Vorschau verwirft den temporären Entwurf. „Übernehmen“ ersetzt nur die offene Folge. „Zurücksetzen“ stellt die Vorschau aus dem aktuellen Bestand wieder her. Bei knappen Wasservorräten oder über Mitternacht wird kein automatischer Vorschlag berechnet.

Der Klick auf den Namen im Arbeitsstatus oder „Nahansicht“ im geöffneten Arbeitsplan bindet die Kamera an die aktive Person. Die belegbare Folgetaste stellt den vorherigen Blick wieder her. Manuelle Ortsbewegung übernimmt die Kamera. Freie Drehung und Zoom bleiben möglich. Der Fortschrittsbalken zeigt die Tätigkeit am Ziel, die Wegzeit steht getrennt in der Karte.

## Angeln, Besatz und Pflege

K öffnet den Betrieb. Erst in einer Welt ohne See erscheint „Dorfsee ergänzen …“. Zurück und Schließen bewahren den alten Ort. Die Bestätigung beschreibt Fläche, Besitz und Dauer. Der reguläre Einstieg bleibt frei von Käufen.

Im Gewässerfenster stehen Bestände und Nachwuchs neben der Handlung. Die Bezahlung der Angel ist ein eigener Kauf. Der spätere Auftrag zeigt Mengenwahl, Kosten, verfügbare Plätze, Weg und ungefähre Arbeit. Ein Marktwert ist eine Orientierung. Eine Sperre erklärt den Grund. Die Entnahme zeigt die reale Ladung bis zum Heimweg. Besatzabgabe vor dem Rückbau verlangt eine eigene Entscheidung. Bei sehr großen Schriftgraden, kleinem Touchpad und mehreren Betrieben bleibt eine Bedienprobe offen.

## Touren und Transportmittel

Bei Ernteaufträgen erscheint gegenüber dem Arbeitsplan der Vergleich der Transportmittel. Die hervorgehobene Zeile zeigt die betrachtete Variante. „Dein Hof“ bezeichnet die tatsächliche Ausrüstung. Die Karte kennzeichnet den Rückweg durch Striche und Richtungspfeile. Eine Tour lässt sich herausgreifen, ohne andere Aufträge abzubrechen. Ein Ausrufezeichen und eine Textmeldung kennzeichnen Engpässe.

Der Kaufpreis dient der Entscheidung. „Nur Vergleich“ deaktiviert Auftragsänderungen und Übernahme. „Meine Ausrüstung zeigen“ kehrt zur eigenen Folge zurück. „Nur passende Ernten“ lässt unpassende Aufträge bis zur Bestätigung nur im Entwurf aus. Die Reihenfolge darf entscheiden, welche Ware noch hineinpasst. Ein früherer Termin soll keine Empfehlung suggerieren, wenn die Alternative weniger Ertrag umfasst.

Bei der Abnahme eine Mischkultur mit Handkorb, großem Korb und Karre ansehen, die Kasse vor und nach dem Vergleich abgleichen und die nachfolgende Lieferung auf dem Weg speichern. Nahansicht am Beet und am Hauseingang prüfen. Weitere Abnahme bei angedocktem Fenster links, großem Text, kontrastreicher Darstellung und dichtem Bewuchs vorsehen.

## Eigene Karte für jedes Objekt

Jeder Gegenstand und jedes einzeln nutzbare Teil erhält eine eigene wählbare Karte (BP-014.05 und BP-134.05). Ein Klick auf das Stück im Hof öffnet seine Karte. Die Auswahl innerhalb einer Gruppe erfolgt ohne Nummernreiter. Fachliche Reiter für Eigenschaften wie Stoff und Muster bleiben möglich. Auch ohne Namen müssen Lage, Kennung und Zuordnung zum Eigentümer zwei gleiche Stücke unterscheidbar machen. Bei fehlendem Zugang die Ursache erklären. Eine Sperre darf die Auswahl nie auf ein anderes Ziel umlenken.

Im Entwicklungsstand zeigen die Karten der Stühle und des Schirms **Gestalten**, **Kennzeichen** und **Zur Terrasse**. Beide Karten bieten **Frei stellen**. Im Garten führt **Zum Tisch** zurück an den reservierten Platz. Die Stuhlkarte bietet am Tisch **Stuhl stellen**, an beiden Orten **Hier sitzen** für die aktuelle Pause und **Als Pausenplatz** für die dauerhafte Wahl. Die Schirmkarte zeigt je nach Stellung **Aufspannen** oder **Zuklappen**, die örtliche Böe und die geschätzte Windlast mit Einheiten. Hinweise zur Windlast lösen keine Handlung aus. Die Belegung muss dem tatsächlich genutzten Stuhl folgen. Bei weiteren Karten mit Maus und Tastatur dieselbe Auswahl, gesperrte Handlungen mit Grund, Abbruch und Rückkehr zur Gruppe prüfen. Ein Klick auf der Karte darf kein anderes Stück im Hof auswählen.

## Baukörper ausrichten

Standort mit Linksklick setzen. Den Winkel auf volle Grad ziehen oder eingeben. Die Zahl ist auch ohne Maus erreichbar. R addiert 90° zum aktuellen Winkel. Der goldene Griff verändert die Ausrichtung um die Ankerzelle. Esc oder Rechtsklick während der Drehung verwirft nur diese Bewegung. Beim Loslassen über der Oberfläche gilt wieder der Winkel vor dem Ziehen. Der Zugang ist ein markiertes Quadrat. Bei ungültigem Grundriss gibt es eine Textbegründung und keine Abbuchung.

Im Umbau ersetzt die Übersicht von Bestand und Zubau die Auswahl anderer Gebäude. Das Plus im Modulbild kennzeichnet die zusätzlich zu bezahlenden Felder. Eine Änderung der Breite kann das erste Tor versetzen. **Tor ausrichten** verschiebt den Entwurf zur bisherigen Türzelle und lässt erneut Platz und Zugang prüfen. **Zurücksetzen** lädt den aktuellen Bestand in die Vorschau. Die Türzelle wird in der Detailansicht des fertigen Gebäudes hervorgehoben.

**Zuweg planen** öffnet den gewohnten Punktmodus. Ändert man Breite, Belag oder Verlauf, wird der Entwurf erneut geprüft. Bei bereits befestigter Verbindung oder unerreichbarem Ziel erklärt ein Hinweis, warum kein neuer Entwurf entsteht.

## Gemeinsame Punktbearbeitung

Die Palette behält die bisherigen drei Zeichenarten. In **Punkte** löst das Setzen eines Ankers keine Arbeit aus. Der markierte Punkt hat einen Innenkreis und einen größeren Rand. Das Plus teilt eine Kante an einer freien Gitterposition ohne Geometriesprung. Bei einer sehr kurzen Kante oder fehlendem Zwischenpunkt entfällt es. Bei großer Entfernung näher heranzoomen. Das Fenster darf keinen Mausklick an die Welt weitergeben.

- **Entf** entfernt die Auswahl. **Strg + Z** und **Strg + Y** ändern innerhalb der Bearbeitung einen Schritt. Der Verlauf hält die letzten 64 Änderungen. Bei einer neuen Änderung endet der Vorwärtsverlauf.
- **Esc** während eines Zugs, Rechtsklick während eines Zugs oder Loslassen über der Oberfläche nehmen nur den Zug zurück. Esc außerhalb des Zugs verwirft den Entwurf. Die bestehende Sitzungsfunktion zum Wiederholen bleibt verfügbar.
- **Vormerken** speichert die Geometrie, auch wenn das Geld fehlt. Ungültige Beetkonturen zeigen einen schriftlichen Hinweis. Das Werkzeug bleibt offen, sodass sich eine Ecke korrigieren lässt. Bei Grundstückskonflikten zählt die Vorschau die ausgelassenen Beete. Wege und Zäune werden als ganze Strecke geprüft.

Die [Bedienprobe](../../native/Tal/SketchChecks.cs) deckt ein Trapez, eine ungültige Form, einen veränderten Kiesweg und einen Holzzaun ab. Zu prüfen bleiben das verdeckungsfreie Ziehen bei sehr kleinen Fenstergrößen, eine reine Tastaturbedienung der Geometrie und die Präzision auf dem Laptop.

## Kamera, Preise und Planung

- **Ortsname** öffnet den Dorfplatz. Ein Haus zeigt Adresse, Bauart, Jahr und Haushalt. Die Personenverfolgung bewegt ausschließlich die Kamera. Ortsbesuch, Treffen und Blickwechsel dürfen keine Zahlung auslösen. Auch ein leerer Weg oder eine Person zu Hause muss verständlich bleiben.
- **C oder Kompass** öffnet die Kamera. Drei Ansichten stellen 18°, 40° oder 86° ein. Der Regler reicht von 11° bis 87°. Die Anzeige zeigt den aktuellen Blick nach der Geländekorrektur. Alt und linke Taste ziehen, Mitteltaste ziehen, Alt mit Rad neigen oder Umschalt mit Rad drehen. Zwei-Finger-Scrollen, horizontale Impulse und Spreizen werden verarbeitet, soweit sie der Treiber übermittelt.
- **F4** führt zu den 27 Tastenbelegungen. Bewegung, Blickrichtung, Zoom und Fokus sind auch per Tastatur erreichbar. Achsenumkehr, Zoomtempo und Nachgleiten am Laptop prüfen. Eingaben in Preisfeld, Scrollfläche, Regler oder Fenster dürfen weder die Welt bearbeiten noch die Kamera versetzen. F10 bleibt ein eigener Modus.
- **Hofstand** zeigt den maximalen Stückpreis. Komma oder Punkt, Auto zum Zurücksetzen. Bei unzulässigen Werten keinen Verkauf starten. Beim Saatkauf Preis und Menge gemeinsam vor der Bestätigung aktualisieren.
- **Vormerken** trennt entworfene, beauftragte und ausgeführte Handlungen. Die Planung bleibt bei fehlendem Geld verfügbar. Ein Entwurf nimmt keinen Platz in der Welt ein. Löschen erfordert Bestätigung. Für die spätere Ausführung aktuelle Kosten, Ausrichtung, Zugänge und Platz erneut zeigen.
- **Visuelle Prüfung** umfasst Weltfläche neben dem Fenster, erkennbare Fokuszustände, Ablesbarkeit in Sonne und Regen und die ungestörte Rückkehr in den vorherigen Modus. Das klare Petrol der Werkzeugleisten, helle Leseflächen und goldene Auswahl bleiben erhalten. Kontrast und reduzierte Bewegung am Gerät abnehmen.

## Entscheidung, Entwurf und Ausführung

1. **Orientieren.** Ein neuer Hof zeigt Handwerkzeuge und den nächsten sinnvollen Schritt. Arbeit, Vorrat und Geld lassen sich von der Welt aus prüfen. Aufträge sollen direkt zum richtigen Ort führen.
2. **Auswählen.** Jede Geste erhält einen Empfänger. Ein Klick in eine Zahleneingabe, das Verschieben eines Fensters oder das Schließen eines Menüs darf weder die Figur bewegen noch ein Objekt kaufen. Auswahl und Verarbeitung nutzen Objekt-IDs. Eigentum, Zustand und Erreichbarkeit bestimmen die angebotenen Aktionen.
3. **Planen.** Nur veränderbare Parameter erhalten ein Eingabefeld. Mengen tragen Einheit, Grenzen, Standardwert und einen präzisen Eingabeweg. Ein Preis ist eine Vorschau. Ein Wegentwurf oder ein Stationsprogramm bindet noch keine Mittel. Bei einfachen direkten Handgriffen ersetzt der klar benannte Arbeitsbefehl eine zusätzliche Bestätigung.
4. **Prüfen.** Vor dem Ausführen prüft der Kern den aktuellen Zustand erneut. Ressourcen, Kosten, Aufträge, Flächen, Zugänge und technische Voraussetzungen gehören in diese Prüfung. Ablehnungen müssen die Ursache und eine mögliche Abhilfe nennen. Konten, Zeit und Waren dürfen sich durch einen ungültigen Versuch nicht verändern.
5. **Begleiten.** Ein geplanter Auftrag, sein tatsächlicher Beginn und das Ergebnis sind getrennt darzustellen. Nachrichten haben Kategorie, Zeitpunkt, Priorität und möglichst einen noch gültigen Objektbezug. Wiederholungen werden gebündelt. Eine Rücknahme muss fachlich zulässig sein. Bereits verkaufte Ware darf durch eine alte Vorschau nicht zurückkehren.
6. **Abschließen.** Gespeichert werden die angenommenen Spielzustände und laufenden Arbeiten. Ausdrücklich vorgemerkte Vorlagen bleiben im Spielstand. Die übrigen Skizzen sind innerhalb der Sitzung wiederaufnehmbar. Vor dem Laden und Löschen muss deutlich sein, was verloren geht. Eine laufende lokale Modellanfrage darf den Fokus nicht stehlen. Spätere Antwortübernahme erfordert eine frische Kernprüfung.

## Referenzmenüs im Spiel

Die Interaktionszahlen sind konkrete Bedienwege ab freier Welt bei Standardprofil. Eine zusammenhängende Ziehgeste zählt einmal. Kamerafahrten, Wartezeiten und Texteingaben sind getrennt zu bewerten. Die Angaben sind keine mittleren Zeiten aus Nutzertests.

| Menü und BP-Bezug | Spielerentscheidung und Mindestweg | Kosten, Ergebnis und Fehlerprobe | Beleg und Restarbeit |
| --- | --- | --- | --- |
| Gelände BP-013, 130, 131 | T, Startfläche ziehen, Pinsel einstellen, Stärke eingeben, Auftrag prüfen. Fünf Schritte bis zur Bestätigung einschließlich Auftrag | Im Beispiel mit 2 m Radius und 30 cm Stärke erfordert der Auftrag 44 € bei nur 32 €. Bau bleibt gesperrt. Lager aufrufen und Plan fortsetzen | brush, earthquote, terrace. Geprüft sind auch Abbruch, laufende Arbeit beim Neustart und Neigung. Böschungsprofile und Feinanpassung offen |
| Wege BP-015, 016, 022, 140 | B, Weg, Linie ziehen, Breite, Belag und Bau. Die Kurve hat einen zusätzlichen Kontrollpunkt | 20 neue Zellen mit Pflaster kosten 60 €. Eine vorherige Kreuzung wird nicht doppelt gebucht. Tempo 2,85 m/s auf Pflaster und 2,45 auf Kies | plan-road, bend, punktweg. Rücknahme und Material nach Neustart geprüft. Freie Radien, numerische Neigung, magnetische Anschlüsse und Leitungsnetze ausbauen |
| Beet und Saat BP-030 bis 033, 135 | Beete, Fläche, Reihenlücke, Beetlücke, anlegen. Unter Saatgut Dichte und Art wählen. Die Vorschau zeigt Anzahl und Bedarf. Im Zonenwerkzeug auf vorhandenen Beeten zeichnen | Acht geplante Beete bei 1 m Lücken betreffen 32 m². Ein Entwurf nimmt weder Saat noch Arbeitszeit. Im Auswahltest bleiben nach Pinsel und Kontur 1 von 3 Beeten markiert | plan-beds, selection, finder, punktbeet, punktfehler. Abstand zwischen 2 × 2 m großen Beeten. Konkurrenz pro Pflanze, Sorten und exakte Einzelpositionen offen |
| Bau BP-014, 021 | Standort, Griff oder Zahl, Breite, Tiefe, Tor und Bestätigung | 1 × 1 auf 2 × 2 erweitert für 255 € um 120 Plätze. Tor bleibt auf Wunsch an der alten Wegzelle | winkel, ausbau, halle, zuweg. Physisches Touchpad und weitere Größen offen |
| Objekt BP-134 | Rechtsklick und Handgriff, Details oder Objekthilfe. Marke oder Figur anklicken. Doppelklick für Fokus | Reifes Beet zeigt Feuchte, Nährstoffe, Fortschritt und Ernte. Jeder Handgriff nennt Dauer mit Weg, Kosten und Wirkung, gesperrte Zeilen den Grund. Auf einem fremden Grundstück bleibt nur der Weg dorthin | context, inspector, weltmenue31. Eigentümerangabe für Gebäude vorhanden. Schaltflächen des Inspektors auf den Katalog umstellen. Aktionen und Sperrgründe aller künftigen Tiere, Fahrzeuge, Firmen und Netze einzeln prüfen |
| Waren BP-063 bis 065, 068, 139 | I, Ware wählen, Menge ändern, Verkaufsort bestätigen | Bei drei Radieschen nur zwei ausliefern. Vor Übergabe kein Geldeingang. Ein Stück bleibt. Bei nur einer verfügbaren Einheit entfällt der Regler | inventory, dispatch, sale. Vorrat ist nach Güte gruppiert. Gebundene Bestände sichtbar. Einzelchargenvergleich und Kühllager fehlen |
| Gekaufte Technik BP-043, 130 | V, Radius, Schwelle und Tagesmenge einstellen, Programm übernehmen | Der Start erlaubt nur Standortplanung. Der gekaufte Tank fasst 60 l. 5 m, 65 % und 19 l erreichen im Beispiel zwei Beete. Regen lässt den Lauf ausfallen. Wechsel nach 240 l für 8 € | pumpdesk. Invalides Programm, Filter und Neustart separat geprüft. Mehrere Pumpen, Durchflussnetze, Fahrzeugtechnik und autonome Wartung offen |
| Wirtschaft und Arbeit BP-057, 064, 069, 137 | U, Person verfolgen oder Gruppe planen. J zeigt den Saldo. Im Handel kann eine gebuchte Aushilfe übernehmen | Arbeitsweg und Übergabe bestimmen die bezahlte Lieferung. Geld, Lohn und Reservierung bleiben im Kern. Beim Abbruch bleibt die Rückgabe verpflichtend | jobs, ledger, notices. Fortgeschrittener Hof mit Personal, Stand, Stall und Küche separat geprüft. Schichtkalender, Budgets, Preise, Verträge und Prioritäten ausbauen |

Die Namen in der letzten Spalte beziehen sich auf frühere Bildproben. [Interaktionstest](../../native/Tal/InteractionChecks.cs), [Ausbau](../../native/Tal/FarmPlaythrough.cs), [Weg- und Beetprobe](../../native/Tal/SketchChecks.cs) und [Grenzwerte](../../native/TalTests/PaletteTests.cs) behandeln unterschiedliche Risiken. Für isolierte Grenzwerte werden teils gezielte Testzustände eingerichtet. Die beiden Höfe der Bedienaufnahme erarbeiten ihr Geld im Spiel.

## Wasseransicht und Beetprüfung

Am natürlich eingetretenen Regentag 37 zeigt die Anzeige „Wasser“ sowohl auf der freien Wiese als auch an sechs leeren Gartenbeeten 100 %. Der Inspektor erklärt die Ursache und zeigt den Füllstand. Am darauffolgenden Morgen nennt dieselbe Ansicht 75 %. Der Test prüft die Werte des Simulationskerns, während die Aufnahmen rain und after-rain ihre Darstellung belegen. Bei engem Bildausschnitt kann eine Auswahlkante ein Prozentetikett berühren. Dessen Abstand und die Lesbarkeit im Dunkeln sind bei der nächsten visuellen Prüfung zu berücksichtigen. Der Wasserbedarf aller acht Kulturen steht in der [Bedarfstabelle](MASTER_CONCEPT.md#bodenfeuchte-und-wasserbedarf). Ein vollständiger Vergleich der Arten im Saatgutmenü steht aus.

## Prüfung der übrigen Oberflächen

| Bereich | Aktueller Zusammenhang | Offene Abnahme |
| --- | --- | --- |
| Kopfzeile, Kamera, Minikarte und Informationsansichten | Kasse, Bestand, Handwasser und Brunnen zeigen den Hofzustand in gleicher Schriftgröße, auch bei fünfstelliger Kasse (*in Entwicklung auf main*). Wasser und Reife mit Legende, Einzelwerten und Deckkraft. Karte und Verfolgung teilen die Kamera | Darstellung bei Dunkelheit, Objektüberdeckung und größerer Schrift testen. Ebenen kombinieren, Filter und Muster ergänzen |
| Menü, Hilfe und UI-Profile | F4 oder Menü öffnet Einstellungen. Zwei getrennte Profile, Fenstergröße 80–113 %, Schrift 90–120 %, Deckkraft 75–100 %, Kontrast, reduzierte Bewegung, Hinweislaut, eine bevorzugte Funktion und 13 neu belegbare Funktionskürzel | Alle Dialoge skalieren, überlange deutsche Texte, ultrabreite Anzeige, mehrere unabhängige Fenster, Fokusreihenfolge und vollständige Tastatursteuerung mit Menschen prüfen |
| Figuren und Spielstände | Name und Erscheinung im Profil. Eigene Rückfragen für Neuladen und dauerhafte Löschung. Drei Plätze sind unabhängige Spiele mit je einem Hof | Fortschritt und Fehler beim Laden großer Daten sichtbar machen. Wiederherstellung und defekte Datensätze getrennt testen |
| Kataster, Betrieb und Ausruhen | Eigentum und Kosten prüfen. Erst Arbeitsende, dann Heute oder Morgen und Wecker wählen. Heimweg, Ruhe und Körperwerte vorab anzeigen. |
| Stall und Küche | Tierzustand, Versorgung, Nachzucht, Verarbeitung, Gläser und Haltbarkeit hängen an echten Beständen | Liquiditätswarnung für erste Nacht, Auftragsvorschau und spätere Verbrauchsprognosen erweitern. Tastenwege und Druckzustände nachprüfen |
| Hofsuche und Nachrichten | Suche nach Werkzeugen, einzelnen Synonymen, Wissenschaftsnamen, Personen, Anlagen und eigenen Kennzeichen. Gleiche Namen anhand von Objektnummer und Teil unterscheiden. Treffer führen zum Kennzeichen, Inspektor oder Werkzeug. Meldungen nach Art, Zeitpunkt und Objekt | Volltexte, Mehrfachfavoriten, zuletzt benutzt, Kategorien für Grundstücke und zukünftige Inhalte, übergreifende Wissenssuche, Langzeitverlauf und mehrstufige Priorität fehlen |

## Verbindliche Erweiterungsregeln

### Bedienfolge je Spielentscheidung

- Beim Entwurf festlegen, was der Spieler entscheiden will. Im ersten Blick Ziel, aktuellen Zustand, wichtigste Folge und nächste Handlung zeigen. Vergleichbare Seiten im selben Fenster mit benannten Reitern gruppieren. Details über den passenden Gegenstand oder eine Unterseite öffnen. Die nutzbare Spielfläche und die betroffene Stelle sichtbar halten.
- In der Vorschau dieselben Fachregeln wie bei der Ausführung verwenden. Preis, Menge, Einheit, Zeitpunkt und Reichweite nur dort ausweisen, wo sie für die Entscheidung zählen. Gebuchte Werte, feste Zusagen, Schätzung und fehlende Messung sichtbar unterscheiden. Bei einer Sperre die Ursache und eine ausführbare Abhilfe zeigen.
- Die Freigabe mit dem aktuellen Spielstand vergleichen. Veraltete Angebote erklären. Abbruch, Doppelklick und Rückkehr dürfen keine zweite Buchung oder verdeckte Aktion auslösen. Nach der Ausführung die tatsächliche Wirkung am Ziel kontrollieren. Gültige Auswahl, Filter, Scrollposition, Fokus, Kamera und Spieltempo beim Rückweg erhalten. Bei einem inzwischen entfernten Ziel den Weg erklären.
- Maus und Tastatur, vergrößerte Schrift, enge und breite Ansichten am selben Fall vergleichen. Die vollständige Folge einschließlich einer gesperrten Aktion und der Rückkehr spielen. Verdeckungen, nötige Wechsel und Neuberechnungen mit vielen Einträgen untersuchen und im selben Paket verbessern. Offene Geräteproben, Spielerbeobachtungen und Messgrenzen klar kennzeichnen.

### Texte, Einheiten und Zähltexte

- Fließtexte mit `Hint`, `Paragraph` oder `Rows` aus [TextFlow.cs](../../native/Tal/TextFlow.cs) umbrechen und keinen eigenen Umbruch schreiben. Zahl und Einheit bleiben dort zusammen, „21 °C“ oder „12,50 €“ stehen nie getrennt auf zwei Zeilen. Steht in der letzten Zeile nur ein Wort, rückt ein Stück der vorigen Zeile mit hinab, bei gleicher Zahl der Zeilen. *In Entwicklung auf main* Eine neue Einheit gehört in `UnitWord`. Wer Zeilen zählt, um eine Karte zu bemessen, zählt mit derselben Funktion. Bricht der Text an einem Trenner „·“ oder an einem Schrägstrich zwischen mehreren Leerzeichen um, entfällt der Trenner, keine Zeile beginnt oder endet mit ihm (*in Entwicklung auf main*).
- Wer die Zeilen eines Absatzes selbst zeichnet, holt sie mit `Flow` aus [Hud.cs](../../native/Tal/Hud.cs) und zeichnet jede mit `T(…, exact:true)` im gemeinsamen Grad. Sonst stehen bei großer Schrift große und kleine Zeilen untereinander. Ein Absatz behält dabei seine Zeilenzahl, weil Fenster sich nach `Rows(…).Count` richten. Was zusammenbleiben muss, etwa Ware und Menge, mit einem geschützten Leerzeichen `\u00A0` verbinden. *In Entwicklung auf main* Hält ein Fenster mehr Zeilen frei, als ein Absatz in der Grundgröße braucht, wie der Talbote zwei je Meldung, gibt es sie `Hint` als `rows` mit. Dann nutzt ein kurzer Absatz sie bei großer Schrift im größeren Grad, statt allein kleiner zu stehen. *In Entwicklung auf main*
- Zeichen auf dem Fensterpapier, etwa die Markise vor einem Ortsnamen oder das Fähnchen vor „Land zu kaufen“, in der Farbe der Schrift an ihrer Stelle zeichnen (`TextOn`, wie `PaperSign` in [TownView.cs](../../native/Tal/TownView.cs)). Eine feste dunkle Farbe ist auf dem dunklen Fenster der Landkarte kaum zu sehen. *In Entwicklung auf main*
- Zahlen ohne eigene Kultur schreiben deutsch, denn Spiel und Kernproben stellen beim Start mit `Measures.UseGerman` aus [Measures.cs](../../native/Core/Measures.cs) das Zahlenformat auf Deutsch, unabhängig von der Spracheinstellung des Rechners. Summen, die über Jahre wachsen, etwa verkaufte Stück oder Meter zu Fuß, mit `Measures.Count` und Tausenderpunkt zeigen. Gespeichert und eingelesen wird weiter mit `InvariantCulture` (BP-105.06).
- Zähltexte im Client mit `Many(n,"Beet","Beete")` bilden, im Kern mit einer Bedingung wie `n==1?"1 Beet":$"{n} Beete"`. Bei eins steht die Einzahl, auch in Meldungen, Hinweisen und Kurzangaben.
- Jede Angabe steht in einer Karte einmal. Rechts im Kopf steht, was die Zeilen darunter nicht schon nennen, etwa der Stand eines Möbelstücks statt seines Maßes (`PieceState` in [FurnishTool.cs](../../native/Tal/FurnishTool.cs)). Eine Unterzeile wiederholt nicht den Namen ihrer Zeile, unter dem Merinolandschaf steht der Rufname „Mutterschaf“ (`GrazerLine` in [BreedPage.cs](../../native/Tal/BreedPage.cs)). Braucht eine Unterzeile zwei Zeilen, rückt der Titel höher, statt dass die Unterzeile an ihn heranrückt (`CareRows` in [PastureWindow.cs](../../native/Tal/PastureWindow.cs)). *In Entwicklung auf main*
- Jeder Eintrag in der Navigation, unter „Mehr“ und in der Karte erklärt beim Zeigen seinen Zweck mit einem eigenen Satz (`help` in `Link`). Ohne ihn erscheint der allgemeine Satz zur Auswahl eines Beets, und die Clientprobe `--tal-lesbar` schlägt fehl.
- Texte über `T`, `Hint` oder `Paragraph` zeichnen und nicht direkt mit `DrawString`. Nur so kennt die Sprechblase des Lernwegs die beschriftete Fläche und legt sich nicht darüber (BP-136.07).

### Zuordnung der Bedienaufträge

Der erste Bedienauftrag wird mit D01–D13, die Ergänzung mit A01–A17 bezeichnet. Diese Kürzel sind Quellabschnitte. Der Status steht ausschließlich bei den BP-Kennungen im [Register](../../FEATURE_REGISTRY.md).

| Quellabschnitte | Entscheidung und Abnahmepflicht | Zuständige Gruppen |
| --- | --- | --- |
| D01–03, D09, D11 und A04, A13 | Fortschritt bestimmt Sichtbarkeit. Wiederverwendbare Felder, aufklappbare Gruppen, Schalter, Segmente, Tabs, Auswahlfelder, Profile und Zurücksetzen je Einstellung. Drehregler, Doppelschieber, Farben und Materialmuster nur für sinnvolle Parameter. | BP-105, 130, 132, 139 |
| D04–07 und A02–06 | Vorschau für Bau, Kauf, Platzierung, Arbeit und Produktion. Größenänderung am Objekt, Polygonpunkte, Kopieren, Drag-and-drop, Raster, Einrasten und Wiederholen mit denselben Regeln wie bei Tasteneingabe. | BP-013–016, 030–031, 043, 131–135, 140 |
| D08 und A01, A07–12 | Eigene Icons und Schrift, gemeinsame Abstände und Rückmeldungen. Normal-, Fokus-, Hover-, gedrückter, gewählter und gesperrter Zustand. Text oder Form zusätzlich zur Farbe. Suchbare Hilfe, optionale Einführung und optionaler Hofberater. Suche, Karten, Kataloge, Tabellen, Vergleich, Sortierung, Diagramme, Fortschrittsanzeigen und Zeitachsen mit echten Daten. | BP-037, 104–106, 132–139 |
| D10, D12–13 und A14–17 | Vor Freigabe alle Pfade mit Fehlern und Abbruch prüfen. Zeitverlauf, Benachrichtigung, Tastaturfokus, Auffindbarkeit, Anzahl der Schritte, Fensterreihenfolge und Weltfläche erfassen. Listen nur für sichtbare Einträge zeichnen. Last mit CPU, GPU, Speicher und Latenz getrennt vom Simulationsdurchsatz messen. | BP-115, 119–122, 141–142 |

### Nächste Qualitätsprüfung

Priorität P0 haben die vollständige Tastaturbedienung, die visuellen Alternativen für ausgelassene Flächen, verlässliche Rückfragen und Kontrast bei großen Schriften. Einen kleinen Garten, einen ausgebauten Hof mit vielen Aufträgen und einen Lastbestand getrennt prüfen. Für jeden Lauf Auflösung, Seitenverhältnis, Schrift, Bediengerät, Bildrate, Verzögerung bis zum Ergebnis, Fehler und Zahl der Eingaben protokollieren. Die virtuelle Aufnahme mit festem Zeitschritt eignet sich zur Reproduktion. Die Leistung ist mit freier Bildrate und realem Eingabegerät zu messen.

Als Nächstes sollen lange Vorrats- und Ergebnislisten, dauerhafte Meldungen, Arbeits- und Rezeptparameter sowie Materialvergleich zur Abnahme kommen. Zusätzliche Maschinen-, Unternehmens- und Personalmenüs folgen ihren simulierten Gegenstücken. Die Qualität der Modelle, Animationen und Bedienung bleibt vor weiterer Vergrößerung der Welt ein Freigabekriterium.

## Standort und Auswahl beim Wechsel

Wechselt der Spieler den Schuppen, den Reiter oder den Hof, dürfen die bisherigen Regler und Tasten schon vor dem nächsten Bild keine Werte mehr ändern. Der gewählte Standort bleibt am Inhalt ablesbar. Beim Rückweg aus dem Dorfhandel die gewählte Kultur auch bei fehlender Ware erhalten. Nur die tatsächlich freie und transportierbare Menge anbieten. Einen Wechsel des Artikels entscheidet der Spieler.

## Kalender und Dorfhandel

Die Anzeige trennt Weckzeit, Heimweg und verbleibende Ruhe. Ohne erreichbares Haus oder bei zu kurzer Ruhe darf keine Zeit abgebucht werden. Schlafen erlaubt Pause, Aufstehen und Speichern, der Morgenhinweis kann ohne Zeitverlust ignoriert werden. Die Klingel ergänzt den lesbaren Hinweis. Der Dorfhandel zeigt die Frist, den Preisvergleich und die gewählte Verkaufsperson. Eine unverbindliche Vorschau darf weder Bestand noch Kasse verändern. Die Linux-Probe deckt Schieber, Aufwachen, Navigation, Preisansicht und Übergabe ab. Die Prüfung per Tastatur, mit Screenreader und auf Referenzhardware bleibt offen.
