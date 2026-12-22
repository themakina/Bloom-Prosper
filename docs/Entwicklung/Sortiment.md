# Was bringt der Einkauf auf dem Hof?

Im [Kartenverzeichnis](../Hofgarten/Kartenbedarf.tsv) steht für jede der 339 neuen Karten ein Zweck. Über die BP-Nummer findest du im [Anforderungsregister](../../FEATURE_REGISTRY.md) den aktuellen Stand und die Abnahme. Die [Quellenliste](../Hofgarten/Sortiment.tsv) verbindet 302 offene Anforderungen mit 301 Produktseiten. Die Rasengitterplatte dient zwei Entscheidungen, der Begrünung und der Belastbarkeit von Zufahrten.

## Was heute im Entwicklungsstand funktioniert

- **Einkaufen und arbeiten** · Die sieben [Handwerkzeuge](../Weitental2/SPIELTIPPS.md#was-bringen-die-neuen-werkzeuge) beschleunigen jeweils eine Arbeit der Spielfigur nach dem Entladen. Wer selten Bäume schneidet, kann das Geld für die Baumsäge sparen. Seit BP-023.10 gibt es für jede der fünfzehn Arbeiten mit Werkzeug mindestens eine zweite, schnellere und teurere Stufe, beim Boden lockern vier und beim Pflegen der Pflanzen drei. Es wirkt immer das schnellste vorhandene Werkzeug. Ein zweites Werkzeug derselben Arbeit bringt heute keinen Vorteil, geplant ist es als Ersatz bei Verschleiß und für eine Aushilfe.
- **Saat finden und kaufen** · 68 der 148 neuen Saatgutnamen haben die genaue Pflanzenkennung einer von 27 Beetkulturen, mit drei Paprikasorten seit BP-035.03, zwei Auberginensorten seit BP-035.55 und je einer Sorte von Lauch, Pastinake, Schwarzwurzel und Radicchio seit BP-035.56 und BP-035.57 sowie Romanesco seit BP-040.04. Seit BP-036.04 sind sie eigene Saatartikel im Fachmarkt, zum Preis der Saat ihrer Kultur. Die Lieferung legt in der Saatgutbank eine Linie mit festen Erbanlagen an. Eine Stufe weicht nur ab, wo der Kartentext sie belegt: Saxa, Meikoningin und Sugar Baby sind früh, Superschmelz ist spät. „F1“ im Namen heißt Hybride, sonst samenfest. Saatplan und Beetinspektor nennen die Sorte. Die übrigen 80 Karten führen zum Pflanzenbuch, ohne Ersatzsaat.
- **Standort wählen** · Vor der Aussaat Bodenwärme und Feuchte am Beet vergleichen. Der Tagesregen gilt fürs Freiland. Die drei Karten lesen vorhandene Werte aus. Die Simulation kennt noch keine eigenständige Boden-pH-Probe.

## Welche Entscheidungen als Nächstes zählen

Die Beispiele zeigen jeweils eine geplante Funktion. Sie folgen den bestehenden Hauptthemen und deren Prioritäten. Bei gleichem Nutzen genügt ein gemeinsamer Arbeitsgang für mehrere Handelsnamen.

| Bereich | Offene Anforderungen | Entscheidung auf dem Hof | Woran die Umsetzung erkennbar ist |
|---|---:|---|---|
| Saat und Anbau | 94 | BP-031.05 · Saatband selbst zuschneiden | Nach zwei Reihen zu zwei Metern bleibt vom Fünf-Meter-Band ein Meter übrig. Abbruch verbraucht nichts. |
| Wasser, Klima und Energie | 55 | BP-043.08 · Am Hang druckausgleichende Tropfer kaufen | Zwei geeignete Tropfer mit je vier Litern pro Stunde liefern in einer halben Stunde je zwei Liter. Quelle und Boden müssen dazu passen. |
| Bau und Ausbau | 53 | BP-017.05 · Restschindeln vor der Bestellung einsetzen | Für fünf Quadratmeter mit einem Quadratmeter Rest reichen zwei Pakete zu je zwei Quadratmetern. |
| Betrieb und Werkstatt | 49 | BP-068.11 · Kühlakkus für die nächste Tour einfrieren | Ein warmer Akku schützt die Ware noch nicht. Bis zur Entnahme kostet das Gefrieren Platz und Strom. |
| Boden, Tiere und Lebensräume | 39 | BP-048.04 · Laub für Kompost oder Winterquartier einsetzen | Nach zwei von sechs Körben unter der Hecke bleiben vier für den Kompost. |
| Pflege und Ernte | 11 | BP-023.08 · Zwiebelpflanzer mit Tiefenanschlag einsetzen | Die eingestellte Tiefe spart erneutes Messen. Die passende Pflanztiefe hängt von der Zwiebel ab. |
| Reststoffverwertung | 1 | BP-078.09 · Schnittgut vor der Häckslermiete sortieren | Zu dicke Äste bleiben erhalten. Nur verarbeitetes Holz ergibt Mulch. Die Rückgabe beendet die Miete einmal. |

## Aufnahme und Abnahme

1. **Entscheidung benennen.** Welche Arbeit, Information oder Gestaltung ermöglicht der Gegenstand? Was kostet oder begrenzt sie? Auch ein Sichtschutz hat einen Zweck, wenn er tatsächlich den Einblick vom Weg zum Sitzplatz verändert.
2. **Bestehende Funktion suchen.** Bei gleicher Wirkung die Karte mit der vorhandenen Funktion verbinden. Für Varianten nur belegbare Unterschiede modellieren. Die Preise und Arbeitsraten im Spiel sind eigene Entwurfswerte.
3. **Folgen prüfen.** Für verbrauchbare Güter Anfangsbestand, Einsatz, Rest und Verluste vergleichen. Abbruch, Doppelkauf, fremde Reservierung und erneutes Laden dürfen weder Gegenstände noch Ertrag verdoppeln. Für reine Auskünfte den Spielstand vor und nach der Abfrage vergleichen.
4. **Status belegen.** Erst nach einer Probe des echten Bedienwegs im Register als spielbar führen. Eine Karte, ein Herstellerhinweis oder eine KI-Antwort allein genügt dafür nicht. Die automatische Registerprüfung kontrolliert die Verknüpfungen und erkennt fehlende Zwecke, aber keine fachliche Eignung.

## Grenzen des Abgleichs

[Sortimentsumfang und Suchweg](Kataloge.md#sortimentsabgleich) · Gezählt wurden öffentlich auffindbare Produktadressen von OBI, toom, BAUHAUS und HORNBACH. Die Auswahl der Anforderungen beruht auf einer Prüfung der ausgewählten Beispiele. Regionale Verfügbarkeit und saisonale Vollständigkeit sind offen. Die Seiten können sich ändern. Bei Kerbel wechselt die Schreibweise derselben Artikelnummer 2309789 zwischen „Figne Krul“ und „Fijne Krul“. Bis zur Klärung bleibt es bei einer Karte. Für weitergehende botanische Aussagen sind unabhängige Fachquellen erforderlich.
