# Gewichtung regionaler Kaufanfragen

Die folgenden Regeln dokumentieren die ursprünglichen Anfragen aus 0.2.0. Für heutige Verhandlungen gelten die [Angebotslogik](native/TalCore/NeighbourBid.cs) und die [Architektur der Spielwelt](AI_ARCHITECTURE.md).

Eine Person stellt höchstens eine Anfrage gleichzeitig mit allen anderen zusammen. Die Menge ist das Minimum aus verfügbarem Vorrat und persönlicher Höchstmenge. Liegt die Auszahlung über dem Budget, fällt der Kandidat für diesen Tag weg.

| Käufer | Grundgewicht | Preisaufschlag |
| --- | ---: | ---: |
| Mila | 4 | 28 % |
| Johann | 5 | 23 % |
| Emil | 3 | 32 % |
| Lotte | 3 | 35 % |

Pro Kandidat erhöhen bis zu drei gerade geerntete Einheiten derselben Ware und bis zu drei erfolgreiche frühere Lieferungen das Gewicht. Vier zusätzliche Lose lassen den Morgen ohne neue Anfrage vergehen. Ohne Kandidaten wird kein Los gezogen. Der Preis ist der aufgerundete aktuelle A-Stückpreis mal Menge mal Aufschlagsfaktor. Jeder erfolgreiche frühere Kontakt mit diesem Käufer erhöht den Aufschlag um einen Prozentpunkt bis maximal zehn zusätzliche Punkte.

Jeder Käufer startet mit seinem definierten Budget. Bei Erfüllung wird der volle Betrag abgezogen. Am Tagesabschluss erhält jeder Käufer höchstens ein Viertel der abgerundeten gemeinsamen Ausgaben für Saatgut und Hofbedarf zurück, begrenzt auf sein Ausgangsbudget. Die Summe der Rückflüsse übersteigt die entsprechenden Hofausgaben nicht. Dieses vereinfachte Modell ist auf Sonderanfragen beschränkt. Regulärer Markt und Auftragsbrett verfügen noch über keine vollständigen Gegenkonten.

Weitere Prüfgrößen sind die Verteilung der Kontakte über Käufer, Leerwochen, Budgeterschöpfung und Erlösunterschiede je Spielweise. Bei dauerhaft einseitigen Ergebnissen zuerst die erreichbaren Kandidaten untersuchen und erst danach Gewichte verändern.
