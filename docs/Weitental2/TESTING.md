# 0.2.0.31 · Hofansicht und Gartenlicht

**In Entwicklung** · 16.12.2026 · [Windows-Spielcode](https://github.com/themakina/Bloom-Prosper/commit/770a04324a9e741a8fe4e5e516e7c18d770cf50efb14be463f2f97e25ae2f1eb) · [Prüfstand](../Hofgarten/Pruefstand.json) · [Freigabe 0.2.0.30](TESTING-0.2.0.30.md)

## Windkarte und Ortsvergleich unter Linux

Die [zusätzliche Prüfung](Tests31/Wind-Linux.txt) gehört zum Linux-Spielcode im [Prüfstand](../Hofgarten/Pruefstand.json). Die zweite Zeile des Protokolls nennt den Commit. Der Kern prüft die acht Himmelsrichtungen, Abschirmung, Böen, Glas, den Tageswert und erneutes Laden. Für das örtliche Windfeld prüft er die Düse zwischen zwei Schuppen, den Stau vor der Wand, die Umlenkung an beiden Ecken, Rückströmung und Nachlauf, Innenraum und Dach, das Höhenprofil, eine Laubkrone im Sommer und im Winter, eine Kuppe, den Wertebereich aller Felder in 16 Richtungen und gleiche Werte nach dem Laden ohne Änderung des Spielstands. Der Godot-Client prüft ohne Bildausgabe die Navigation, den Wechsel der Fläche, den Vergleich und das Lösen. Dazu kommen gedrehte Pfeile und Wirbel auf der Karte, die Werte in drei Höhen und der Abgleich, dass das Feld für die Pflanzenbewegung dieselben Wirbel zählt wie das Kartenmodell. Der Kartenversatz wird rechnerisch geprüft. Der Windows-Export, eine echte Maus und die Sichtprüfung der neuen Karte stehen aus.

## Fachmarkt, Saisonsortiment und Dorfeinkauf unter Linux

Die [zusätzliche Prüfung](Tests31/Fachmarkt-Linux.txt) gehört zum selben Spielcode. Der Kern prüft das Sortiment je Jahreszeit sowie bezahlte Ware und Wageninhalt über den Saisonwechsel. Beim Dorfeinkauf geht ein Haushalt zum Regal, nimmt die letzte Packung vor der Hofperson, bezahlt an der Kasse aus der Haushaltskasse und trägt den Einkauf heim. Geprüft sind auch die Rücklage von 80 €, der Vorrang einer Übergabe am Hof, das Tagesende mit vollem Korb und der Nachschub am Morgen.

Für die Kassenschlange prüft der Kern das Anstellen mit und ohne Ware, drei Wartende, das Aufrücken, das Verlassen der Reihe, die Geduld der Haushalte und die Bedienung am Band, wenn die Hofperson am Terminal stehen bleibt. Jeder Zwischenstand wird gespeichert und geladen. Ein Dauerlauf über 28 Tage mit zufälligen Rundgängen, Wartezeiten und häufigem Laden zählt Käufe, überholte Regalwege, Wartefälle und aufgegebene Einkäufe.

Der Godot-Client prüft ohne Bildausgabe das leere Winterregal, den Saisongrund am Regal, den Korb mit der Packung in der Hand des Dorfkunden, den Rundgang ohne den genommenen Artikel, die Schiebetür für Dorfkunden, den Platz in der Schlange im Kassenfenster, **Schlange verlassen**, das Laden in der Schlange und die Zahlung nach dem Aufrücken. Eine Sichtprobe mit OpenGL-Softwaredarstellung zeigte den Kunden mit Korb im Gang und drei Wartende an den Bodenmarken. Sie ist nicht Teil des Protokolls. Der Windows-Export, eine echte Maus und die Sichtprüfung von Kundschaft, Schlange und Winterregal stehen aus.

## Einstieg bis zum ersten Verkauf unter Linux

Die [zusätzliche Prüfung](Tests31/Einstieg-Linux.txt) gehört zum selben Spielcode. Der Kern lässt 24 neue Höfe in allen vier Dorflagen ausschließlich dem jeweils nächsten Schritt folgen. Jeder erreicht den ersten Erlös spätestens am dritten Tag mit höchstens sieben Handgriffen. Geprüft sind auch laufende Arbeit, leerer Brunnen, fehlendes Saatgut, Ablehnungen ohne Änderung am Spielstand, der Lernweg ohne Eingriff, das Wiederholen nach dem Laden und der Gelesen-Status eigener Rückmeldungen.

Der Godot-Client prüft ohne Bildausgabe die Begrüßung, das freie Spielen mit der Zeile **Nächster Schritt**, Sperrgründe, Kurzinfos der Saatliste, den Hausinspektor, entfallende Hinweiskarten und die Erfolgskarte. Im geführten Teil klickt die Probe nur, was das Spiel selbst markiert, und erreicht so den ersten Verkauf. Die Bedienflächen von Begrüßung, Hausinspektor, Hinweiszeile, Hinweiskarte und Erfolgskarte werden auf Überlagerung geprüft, die Saatliste nicht. Eine Sichtprobe mit OpenGL-Softwaredarstellung in drei Schriftgrößen lief auf einem Zwischenstand und ist nicht Teil des Protokolls. Der Windows-Export, eine echte Maus und vor allem die Probe mit einer Person ohne Vorwissen stehen aus. Die Probe klickt Bildschirmpunkte an, sie belegt nicht, dass ein Mensch die Markierung bemerkt und versteht.

## Musik und Geräuschkulisse unter Linux

Die [zusätzliche Prüfung](Tests31/Klang-Linux.txt) gehört zum selben Spielcode. Sie enthält den vollständigen Kernlauf und den vollständigen Clientlauf ohne Bild- und Tonausgabe. Der Kern prüft alle acht Stücke auf Tonart, Taktlängen und Akkordtöne und findet 55 Stichprobennoten im berechneten Klang wieder. Alle 33 Geräusche werden zweimal berechnet und verglichen. Geprüft sind auch Spitzenpegel, die Nähte der zehn Schleifen und die Tonlagen. Das Hörmodell wird im Schaugarten zu festen Zeiten abgefragt: Morgenchor, vier Jahreszeiten, Regen an Dach, Glas und Regentonne, geschlossener Regenzulauf, Windschatten, Sommernacht, Schnee, Abstand zum Wasser, Hahn und Stimmen. Der Spielstand bleibt dabei Byte für Byte gleich.

Der Godot-Client prüft die fünf Regler mit Hörbeispiel, den Musik- und den Tonschalter, die Standardwerte, die gespeicherte und begrenzte Auswahl und den Weg über die Hofsuche. Er hört am Teich, am Gewächshaus, an der Regenstation und an der Blumenrabatte, zählt die Vogelrufe aus fünf Minuten Morgendämmerung gegen einen verschneiten Wintermittag und prüft Donner, Pause, Stummschaltung, Sensenschwünge, Münze und Hinweistöne. Zwei Stücke werden berechnet und abgespielt.

Die Proben stellen fest, was gestartet wird, wo und wie laut. Niemand hat Musik und Geräusche bisher angehört. Die Lautstärken sind gegen die vorhandene Abmischung eingemessen. Ob es gut klingt, entscheidet erst die Hörprobe unter Windows mit Lautsprechern und Kopfhörern. Ebenso offen sind eine echte Tonausgabe und die Rechenzeit der Stücke auf dem Zielrechner.

## Goldlicht und Schieferdächer unter Linux

Die [zusätzliche Prüfung](Tests31/Gartenlicht-Linux.txt) gehört ebenfalls zum Linux-Spielcode im [Prüfstand](../Hofgarten/Pruefstand.json). Der Godot-Client prüft ohne Bildausgabe den Goldanteil über 9.600 Zeiten in vier Jahreszeiten und fünf Kalenderlängen sowie im Schaugarten am Morgen, zum Tageshöchststand, am späten Nachmittag, in der Dämmerung und bei Regen. Dachhaut, Materialkatalog und die sechs Grafikprofile laufen im selben Lauf. Die Dachhautprobe belegt den Aufbau der Schieferdeckung, nicht ihr Erscheinungsbild. Eine Darstellungsprobe mit OpenGL-Softwaredarstellung ohne Grafikkarte durchläuft Sonne, Regen, Schnee und sechs Gartenansichten ohne Fehlermeldung der Grafikschnittstelle. Sie belegt keine Bildqualität. Für das Protokoll werden beide Projekte ohne Zwischenstände neu übersetzt, die Warnungen des Übersetzers stehen darin. Der Vergleich mit dem [Bildziel](GRAFIK.md#verbindliches-bildziel) lief am Referenzmotiv in derselben Softwaredarstellung und ist nicht Teil des Protokolls. Der Windows-Export, eine Grafikkarte und die persönliche Sichtprüfung von Goldton, Pfützen und Schieferdächern stehen aus.

## Paket und Spielablauf unter Windows vor der Windkarte

Der gezielte Export mit Godot 4.5.1 .NET aus einem frischen Checkout ergab ein [bytegleich geprüftes Archiv](Tests31/Windows-Archiv.txt). Die [entpackte EXE](Tests31/Windows-Start.txt) startete mit eigener Laufzeit, setzte den Marktauftrag genau einmal fort und lud die beiden Referenzstände aus 0.2.0.29. Die [Clientprobe](Tests31/Spielablauf-Windows.txt) deckt sechs Grafikprofile, 30 Einstellungen, alle vier Grasstufen, Mähstopp und die 20 Blender-Formen ab. Die [Kernprobe](Tests31/Build-und-Spieltests.txt) lief mit demselben Spielkern vor den abschließenden Darstellungsänderungen.

Im [Schaugarten](Tests31/Schaugarten.txt) und auf dem eigenen Hof wurden unter anderem Abbruch, Teilgabe, Vorrat und Wiederaufnahme [im Spiel](Tests31/Natur/Spiel.txt) geprüft. Der [lokale Prüfdienst](Tests31/Natur/Kern.txt) deckt Ausfälle der Beratung ab. Ein echtes Sprachmodell war nicht installiert.

## Hofansicht und Grafik unter Windows vor der Windkarte

Die [Oberflächenprobe](Tests31/Hofansicht.txt) erfasste Full HD, QHD, Ultrawide und 4K. Nach der Ergänzung des Gießvergleichs erreichte der Test mit der entpackten EXE bei 3440 × 1440 alle 404 Ziele. Die Sichtprüfung umfasste das Hauptbild, Schaugarten und eigenen Hof. Eine vollständige visuelle Abnahme aller Dialoge und Eingabegeräte bleibt offen.

[Compatibility](Tests31/Grafik-Windows.txt) und [Vulkan Mobile](Tests31/Natur/Mobile.txt) durchliefen die Detailprüfung. Der [Kurzvergleich](Tests31/Natur/Paar.txt) auf der RTX 3060 Laptop mit 1920 × 1080 und Profil Mittel nutzt dieselben sechs Kameras und Zustände wie 0.2.0.30. Bei zwölf Bildern je Kamera lag das Mittel bei 6,0 statt 6,6 ms, das 95. Perzentil bei 8,5 statt 8,6 ms. Der Spitzenwert des Prozessspeichers stieg von 777 auf 818 MiB. Diese Stichprobe belegt keine allgemeine Leistungssteigerung.

Die Langzeitprobe zum Bewuchs, die ältere Kernprobe und die [lange Messreihe](Tests31/Messung/Vergleich.txt) sind als historische Belege gekennzeichnet. Die vollständige Freigabeprüfung für 0.2.0.31 steht aus. Öffentlich verfügbar bleibt [0.2.0.30](https://github.com/themakina/Bloom-Prosper/releases/tag/release-0.2.0.30).
