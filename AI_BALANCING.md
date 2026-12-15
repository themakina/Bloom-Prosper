# Gewichtung regionaler Kaufanfragen

Die folgenden Regeln dokumentieren die ursprünglichen Anfragen aus 0.2.0. Für heutige Verhandlungen gelten die [Angebotslogik](native/TalCore/NeighbourBid.cs) und die [Architektur der Spielwelt](AI_ARCHITECTURE.md).

Solange eine Anfrage offen ist, geht keine weitere ein. Pro Tag kann höchstens eine neue Anfrage entstehen. Die Menge ist das Minimum aus verfügbarem Vorrat und persönlicher Höchstmenge. Liegt die Auszahlung über dem Budget, fällt der Kandidat für diesen Tag weg.

- **Mila** · Grundgewicht 4 · Preisaufschlag 28 %
- **Johann** · Grundgewicht 5 · Preisaufschlag 23 %
- **Emil** · Grundgewicht 3 · Preisaufschlag 32 %
- **Lotte** · Grundgewicht 3 · Preisaufschlag 35 %

Pro Kandidat erhöhen bis zu drei gerade geerntete Einheiten derselben Ware und bis zu drei erfolgreiche frühere Lieferungen das Gewicht. Vier zusätzliche Lose lassen den Morgen ohne neue Anfrage vergehen. Ohne Kandidaten wird kein Los gezogen. Der Preis ist der aufgerundete aktuelle A-Stückpreis mal Menge mal Aufschlagsfaktor. Jeder erfolgreiche frühere Kontakt mit diesem Käufer erhöht den Aufschlag um einen Prozentpunkt bis maximal zehn zusätzliche Punkte.

Jeder Käufer startet mit seinem definierten Budget. Bei Erfüllung wird der volle Betrag abgezogen. Am Tagesabschluss erhält jeder Käufer höchstens ein Viertel der abgerundeten gemeinsamen Ausgaben für Saatgut und Hofbedarf zurück, begrenzt auf sein Ausgangsbudget. Die Summe der Rückflüsse übersteigt die entsprechenden Hofausgaben nicht. Dieses vereinfachte Modell ist auf Sonderanfragen beschränkt. Regulärer Markt und Auftragsbrett verfügen noch über keine vollständigen Gegenkonten.

Weitere Prüfgrößen sind die Verteilung der Kontakte über Käufer, Leerwochen, Budgeterschöpfung und Erlösunterschiede je Spielweise. Bei dauerhaft einseitigen Ergebnissen zuerst die erreichbaren Kandidaten untersuchen und erst danach Gewichte verändern.
