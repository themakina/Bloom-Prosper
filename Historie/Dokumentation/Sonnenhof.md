# Sonnenhof spielen · Version 0.2.0

[Archiv](README.md) · [Heutiges Spiel](../../WEITENTAL.md) · [Regeln der damaligen Spielwelt](Dorfleben.md)

**Version 0.2.0 · Erste native Windows-Vorabfassung · 13. Dezember 2026**

In deinem Sonnenhof reifen acht Kulturen. Gestalte die Lichtung, versorge die Hennen und verarbeite deine Ernte in der Einkochküche. Im Talboten findest du Nachrichten aus deinem Hof und Angebote lokaler Käufer. Du entscheidest, wann der nächste Tag beginnt.

## Spielen

Das Windows-Paket vollständig entpacken und **BloomAndProsper.exe** öffnen. Die PCK-Datei, die Laufzeit im Unterordner und die EXE bleiben zusammen. Du brauchst weder Server noch Konto, Browser oder Godot-Editor. Die [Kurzanleitung](../../native/SPIELSTART.txt) gehört zum Paket. Die Windows-Ausgabe wurde unter Linux exportiert. Der Start auf einem Windows-PC steht noch aus.

Die vorliegende Quellfassung enthält die vollständige Godot-Lösung. So [baust du das Windows-Paket](../../BUILD_WINDOWS.md). Die frühere Einzeldatei und die [bebilderte Spielanleitung für 0.1.1](../../Bloom-Prosper-Spielanleitung.pdf) bleiben als spielbare Referenz erhalten. Die weitere Entwicklung gilt der Desktopfassung.

## Ein erster Tag

- Ernte mit der Hand die drei roten Radieschen links unten im großen Beet. Die Bäuerin erledigt die Klicks nacheinander. Mit **O** lieferst du alle drei für 51 Münzen.
- Drücke **M** und kaufe Saatgut. Ziehe mit der Hacke eine Reihe über die Wiese. **F** schaltet auf Rechtecke, **R** auf die diagonale Ausrichtung und **G** löst das Raster. **V** versetzt ganze Gruppen.
- Wähle **3** und die Sorte. Ziehe dann über die freien Beete. Die Gießkanne erreicht jedes Feld mit einem blauen Tropfen. Unter **N** kannst du ein Beet untersuchen, eine Nachfolgepflanze vormerken und später aussäen.
- Für Tomatensoße erntest du zwei reife Tomatenpflanzen links oben. Das bringt vier A-Tomaten. Öffne mit **K** die Küche und richte sie für 90 Münzen ein. Setze drei A-Tomaten mit vier Münzen an. Nach dem nächsten Abschluss kannst du das Glas abholen und am Markt verkaufen.
- Über den Stall oder das Hofbuch erreichst du Greta und Rosi. Hole ihre Eier ab und füttere sie. Mit **E** siehst du vor dem Abschluss, was noch ansteht. Wartezeit allein bringt keine Ernte. Am nächsten Morgen liest du mit **J** den Talboten.

## Steuerung

| Aktion | Eingabe |
| --- | --- |
| Gehen und unterbrechen | Klick mit der Hand auf die Wiese, WASD oder Pfeiltasten |
| Hand, Hacke, Saatgut, Wasser, Ernte, Kompost, Bau, Spaten | 1 bis 8 |
| Pflanzeninspektor | N und Beet anklicken, alternativ Umschalt + Handklick auf Pflanze |
| Gruppen wählen | V, Objekt anklicken oder Rahmen ziehen, Ziel anklicken oder mit Pfeilen und Eingabetaste bestätigen |
| Arbeitsfolge ändern, Bau zurücknehmen | Q, Strg + Z |
| Markt, Vorrat, Lager, Einkochküche | M, I, L, K |
| Hofbuch, Aufträge, Zeitung | B, O, J |
| Zeit anhalten, Tempo, Tagesabschluss | Leertaste, T, E |
| Zoom, Bildausschnitt, Ansicht zurücksetzen | Mausrad, rechts ziehen, C |
| Bild, Vollbild, Leistungsanzeige | P, F11, F3 |
| Hilfe und Abbruch | H, Esc |
| Profile, sofort speichern | F2, Strg + S |

## Einen Hof übernehmen

Öffne in der alten Version F2 und exportiere deinen Hof als JSON. Bewahre das Original getrennt auf. Unter F2 in der neuen Version klickst du bei einem **freien** Platz auf „Importieren“. Hier kannst du auch eine Desktop-Sicherung öffnen. Für übernommene Höfe sind neue regionale Anfragen zunächst aus. Bei 0.1.0 bleiben zusätzlich Restfeuchte und Nährstoffe aus. Du kannst diese Regeln später einzeln einschalten.

Die drei Plätze liegen unter `%LOCALAPPDATA%\BloomAndProsper`. Unter F2 findest du den Ordner und den Export. Offene Wege und Handgriffe werden beim Wechsel verworfen. Die Küche, Fruchtfolge und Anfragen bleiben erhalten. Öffne denselben Platz nur in einer Instanz.

## Für die Entwicklung

| Thema | Dokumente |
| --- | --- |
| Vorgaben | [Gemeinsamer Masterauftrag](../../Bloom-Prosper-Masterauftrag.md) · [Anforderungsregister](../../FEATURE_REGISTRY-0.2.0.md) |
| Meilensteine | [Projektstand](../../PROJECT_STATUS.md) · [Roadmap](../../ROADMAP.md) · [Änderungen](../../CHANGELOG.md) |
| Spielgestaltung | [Design](Spielidee.md#spielidee-im-sonnenhof) · [Balance](../../GAME_BALANCE.md) · [Grafik](../../docs/Entwicklung/Gestaltung.md) |
| Technik | [Architektur](../../ARCHITECTURE.md) · [Übertragung](Uebernahme.md) · [Speicherformat](../../docs/Entwicklung/Spielstaende.md) · [Erweiterungen](Uebernahme.md#inhaltsdaten-und-geplante-erweiterungen) |
| Bau und Nachweise | [Windows](../../BUILD_WINDOWS.md) · [Tests](../../TESTING.md) · [Leistung](Leistung.md#laufzeit-und-skalierung) · [Messwerte](Leistung.md#messprotokoll) |
| Bloom Intelligence | [Architektur](../../docs/Entwicklung/Spielwelt.md) · [Ereignisse](Dorfleben.md#ereignisse-und-ihre-folgen) · [Verhalten](Dorfleben.md#käufer-und-figuren) · [Welt](Dorfleben.md#welt-und-zeittakte) |
| Generierung und Prüfung | [Zufall](Dorfleben.md#kontrollierter-zufall-und-meldungen) · [Balance](Dorfleben.md#gewichtung-regionaler-kaufanfragen) · [KI-Tests](../../docs/Entwicklung/KI-Pruefungen.md) |

Der von Godot unabhängige Kern lässt sich im Projektordner mit `dotnet run --project native/Checks -c Release` testen. Die Referenz bleibt mit `node build.mjs` und `node --test tests/*.test.mjs` reproduzierbar.

Das Quellpaket enthält neben dem Projektordner auch die Git-Historie. Für die Weiterentwicklung mit Versionsverlauf im entpackten Verzeichnis `git clone -b main Bloom-Prosper-Historie.bundle Bloom-Prosper-Git` ausführen. Der Tag `browser-0.1.1` markiert die frühere Fassung. Der letzte Stand für das ausgelieferte Windows-Paket trägt den Tag `windows-0.2.0` und enthält die Korrektur des Erstimports nach `desktop-0.2.0`.
