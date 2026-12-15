# Prüfbericht 0.2.0.18 · Vom Beet zur Haustür

14. Dezember 2026 · [Spielanleitung](FRISCHE.md) · [Betriebsvergleich](Betriebsvergleich.html) · [Vorversion](TESTING-0.2.0.17.md) · [Änderungen](Tests18/Von0217/Vergleich.json)

## Was im Spiel funktioniert

Aus dem [Handstart](Tests18/Logistik.txt) mit 32,00 € führte der erste Weg von der Radieschenernte über das Haus zur Kundschaft. 39,1 m Weg und 13,29 € tatsächlich aus der Haushaltskasse. Dafür braucht es weder Stromanschluss noch Schuppen oder Stand. Bei eigenen Standpreisen blieben ungültige 3,555 und nicht angenommene 205,90 € ohne Buchung. Das Geschäft für 3,50 € blieb nach Neuladen einmal abgerechnet. Bei der Vier-Türen-Probe wurden fünf von zwölf Stücken vor dem Abbruch verkauft. Die restliche Ware musste zurück.

| Bereich | Geprüfter Zusammenhang | Nachweis |
|---|---|---|
| Tour und Preis | 15 verschiedene Vorschläge aus demselben Zustand einzeln geladen und ausgeführt. Menge, Weg, Zeit, Frist und Zahlung verglichen. 38,38 € Höchsterlös und 28 Minuten kürzeste Dauer sind unterschiedliche Ziele. | [Versuch](../../native/TalTests/SalesPathsTests.cs) |
| Verderb | Teilmengen, Umlagerung, zwei Kühlorte, Solarstrom, Lastgrenze, leere Kasse, Abbau und Restlaufzeit. Zutaten aus zwei Apfelsorten bleiben bis zum Beleg nachvollziehbar. | [Kern](../../native/TalTests/LogisticsTests.cs) |
| Rücklauf | Nur abgelaufene Pflanzenreste am Haus sammeln. Bei einem Abbruch vor dem Mischen nichts abbuchen. Ansatz mit zwei Litern, drei Frühlingsnächte, sieben und als Dünger verwenden. | [Abläufe](Tests18/Logistik.txt) |
| Haushalt und Hofbuch | Gebote gegen die richtige Charge, Vorratsgrenzen, Verbrauch, Nachfrage und Ablauf prüfen. Vorperioden, offene Buchungen und gelöschte Zielgebäude getrennt behandeln. | [Kunden](../../native/TalCore/BuyerChoice.cs) und [Hofbuch](../../native/TalCore/FarmReview.cs) |
| Spielstand | [Sechs unterschiedliche Stände aus 0.2.0.17](Tests18/Spielstaende.txt) beim zweiten Schreiben stabil. Neue Aufträge wurden unterwegs und während der Übergabe geladen. | [Neustart](Tests18/Spielablauf-Linux.txt) |

Die [97 protokollierten Kern- und Spielprüfungen](Tests18/Build-und-Spieltests.txt) und [52 Erfolgszeilen im Linux-Client](Tests18/Spielablauf-Linux.txt) enthalten überlappende Sammeltests. Protokollzeilen sind kein Maß für fertiggestellte Funktionen. Die [Messpunktprüfung](Tests18/Messung/Abdeckung.json) erreichte 139 von 139 messbaren Methoden in Bloom.Core und 604 von 604 in TalCore. 200 Symbole ohne Messpunkt bleiben außerhalb dieser Zählung. Das misst Betreten einer Methode, keine Pfadabdeckung, grafische Qualität oder Windows-Kompatibilität.

## Eine Ernte, sechs Entscheidungen

[Versuchscode](../../native/TalTests/FarmSeasons.cs) · [Messwerte für Welt 263](Tests18/Kleingarten.jsonl) · [Weitere Laufzeiten](Tests18/Laufzeiten) · [100 Jahre](Tests18/Gartenhandel.jsonl) · [Wiederholung](Tests18/Gartenhandel-Exportkern.jsonl)

Die [interaktive Tabelle](Betriebsvergleich.html) öffnet sich offline. Die [automatische Bedienprobe](Tests18/Betriebsvergleich.txt) überprüft 728 Auswahlwechsel an simulierten Bedienelementen. Die Jahresenden 1 bis 10, 15, 25, 50 und 100 stammen aus jeweils 32 Welten und sechs Strategien. Das sind 2.688 Beobachtungen mit wiederkehrenden Startbedingungen. Immer dasselbe Beet, fünf Kulturen in acht aufeinanderfolgenden Anbauschritten und eine Figur. Alle Käufe aus eigenen Einnahmen. Im Versuch lieferten die Wochenbetriebe bis zur freiwillig gewählten Rücklage von 270 € täglich aus. Jedes Jahr umfasst 56 Tage, mit Speicherung und Laden nach dem letzten Tag. Der Test vergleicht die Mengen und die Kasse täglich.

**Welt 263 am Ende von Jahr 5.** Die Investitionen sind in den Ausgaben enthalten. Die Meter zählen alle Fußwege der Figur. Der Kompost stammt aus bereits ausgebuchter Ware.

| Strategie | Ernte | Verkauft | Verdorben | Aktionen | Meter | Erlös € | Ausgaben € | Kasse € |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Markt | 142 | 142 | 0 | 670 | 8.491,9 | 2.725,32 | 827,00 | 1.930,32 |
| Täglich | 142 | 142 | 0 | 670 | 8.395,2 | 3.215,89 | 827,00 | 2.420,89 |
| Wochentour | 142 | 91 | 51 | 600 | 5.507,1 | 2.045,96 | 827,00 | 1.250,96 |
| Reststoffe | 142 | 91 | 51 | 613 | 5.884,8 | 2.045,96 | 810,90 | 1.267,06 |
| Kühlung | 142 | 133 | 9 | 708 | 7.876,7 | 2.976,00 | 1.026,24 | 1.981,76 |
| Solar | 142 | 133 | 9 | 709 | 7.876,7 | 2.976,00 | 1.047,76 | 1.960,24 |

Die gekühlte Wochentour brachte 730,80 € mehr als die einfache Wochentour und erforderte 2.369,6 m mehr Fußweg. Solar sparte 47,98 € bei 69,50 € Kaufpreis. 12 Portionen Kompost ersetzten Einkäufe für 36,00 € und kosteten zusätzlich 24 Liter Wasser sowie 19,90 € für den Komposter. Bei täglicher Lieferung ohne Technik blieb die höchste Kasse. Das ist ein spielbarer kleiner Betrieb. Die Rechnung enthält keine eigene Arbeitsvergütung oder Abschreibung. Mehrere Beete, andere Sorten und eine bewusst begrenzte Arbeitszeit sind für die endgültige Balance noch zu prüfen.

Im [Vergleich der Jahresabschlüsse](Tests18/Frischekontrolle.txt) lagen alle 32 Höfe mit Schuppen und Kühlzelle erstmals nach zwei Jahren gegenüber der ungekühlten Wochentour vorn, mit Komposter nach vier und mit Solar gegenüber gleicher Kühlung am Netz nach acht. Die [erste Versuchskontrolle](Tests18/Gartenhandel-Kontrolle.jsonl) umfasst acht Welten. Der abschließende Kern wiederholte alle 192 hundertjährigen Betriebsverläufe.

## Belastung und Korrekturen

Die [Transportprobe](Tests18/Frische.jsonl) stellt in zehn Jahren 560 Portionen bereit. Ungekühlt wurden bei wöchentlichem Absatz 400 verkauft. Mit Kühlung waren es alle 560. Bei Mira gingen 80 bezahlte Einsätze zu 18 € ab. Der Versuch bewertet den Transport. Er berechnet keine Herstellkosten für die bereitgestellte Ware.

Die [Lieferprüfung](../../native/TalTests/LogisticsMatrix.cs) nutzt 20.000 € Versuchskapital, unterschiedliche Standorte und kontrollierte Zugänge. Sie enthält Abbrüche, Nachtwechsel, Wiederaufnahmen auf dem Weg, wechselnde Einkaufsbudgets, teilweise eigene Energie und echte Löhne. Das Geld aus Warenzugängen wird erst bei Verkauf gebucht. Die [64 kurzen Läufe](Tests18/Umland.jsonl) über fünf Jahre wurden [wiederholt](Tests18/Umland-Kontrolle.jsonl) und [mit dem späteren Kern gegengeprüft](Tests18/Umland-Exportkern.jsonl).

Die [24 hundertjährigen Durchläufe](Tests18/Dorfrunden.jsonl) begannen bei Index 64. 724.152 Zugänge ergeben 631.027 Verkäufe, 92.877 Verluste und 248 Stück im Lager. Bei den Haushalten ergeben 616.191 verbrauchte, 14.725 abgelaufene und 111 übrige Portionen exakt dieselben 631.027 Einkäufe. Es gab 402.150 Speicherproben. Die [Wiederholung](Tests18/Dorfrunden-Kontrolle.jsonl) muss einschließlich Spielstandhash übereinstimmen. Bei [gespeicherten Vorlagen](Tests18/Lieferplaene.jsonl) müssen sich die Hashes ändern, während Geld, Zeitablauf, Verluste, Energie und Waren identisch bleiben. [Einzelwerte](Tests18/Lieferplaene-Proben.jsonl) erfassen 126.502 Nachtprognosen und 19.200 Periodenvergleiche. Die [Kontrolle mit neu kompilierten Testassemblies](Tests18/Neubau.txt) wiederholt beide Serien [ohne](Tests18/Dorfrunden-Neubau.jsonl) und [mit Vorlagen](Tests18/Lieferplaene-Neubau.jsonl).

* **Mitternacht.** In Welt 739632888 wurde der Hofstandauftrag am Tag 4.795 begonnen und um 00:53 Uhr am Folgetag bezahlt. Eine frühe Prüfregel verglich den letzten geschlossenen Kassensaldo direkt mit dem aktuellen Geld. Die [Diagnose](Tests18/Tagesgrenze.json) erklärt den Unterschied von 15,99 €. Insgesamt fielen in den 24 Läufen neun offene Tagesbuchungen auf. Der Periodenabschluss bleibt unverändert. Der Prüfcode ergänzt die offenen Einnahmen und Ausgaben des neuen Tages.
* **Zeitfenster.** Bei [erster Messung](Tests18/Wege-Ohne-Reserve.jsonl) überschritten zwölf Lieferungen den gewählten Zeitraum. Mit dem Puffer für Abholung und Übergaben ergab die [Wiederholung](Tests18/Wege-Mit-Reserve.jsonl) in 32 Welten bei vier Prioritäten und drei Spieljahren 21.504 Entscheidungen, 234.329 Vorschläge und 14.236 erteilte Aufträge ohne Überschreitung. Die größte Abweichung der Zeitschätzung betrug 0,357 Minuten. Die zusätzliche [Probe in einer Welt über 100 Jahre](Tests18/Wege-Jahrhundert.jsonl) ergab 244.434 Vorschläge und 14.527 Aufträge ohne Überschreitung. Das Ende des Fensters ist die letzte Übergabe. Der Rückweg ist kein Teil dieser Zahl.
* **Pakettest.** Das übernommene optionale PowerShell-Skript erwartete noch 43 €. Es akzeptiert jetzt genau 43,26 € mit Punkt oder Komma und verlangt sechs zusätzliche Prüfmeldungen. [Linux-Probe](Tests18/Spieltest-Skript.txt) mit echtem Spielclient, getrennten fehlerhaften Protokollen und Zeitüberschreitung. Der Adapter ersetzt bei dieser Probe den Windows-Aufruf durch das Linux-Programm. Ein Start der Windows-EXE bleibt offen.

## Messung

Die [Bedienfolge](Tests18/Grafik-Linux.txt) durchlief 120 protokollierte Ansichten in Godot 4.5.1 .NET unter Linux bei 1280 × 720 und festem Zeitschritt. Vergleiche, Lager, Chargen und Kassenfenster wurden stichprobenweise gesichtet. Eine verkürzte Vorprobe mit 21 Ansichten erreichte die letzte Szene, ihr Prozess wurde beim Beenden nach 300 Sekunden vom Zeitwächter gestoppt. Der vollständige Lauf schloss regulär ab. Der [gesonderte Bildtest](Tests18/Messung/Bildkontrolle.txt) verwendet echte Bildzeiten ohne Fixed-FPS. Die virtuelle Wayland-Anzeige meldete fehlende Fensterprotokolle einschließlich FIFO. OpenGL Compatibility mit Mesa llvmpipe zeichnet auf der CPU. 1600 × 900 Pixel. Das langsamste Prozent entspricht bei hundert Bildern genau einem Bild.

| Profil | Objekte | Beete | Bilder | FPS | Langsamstes 1 % in FPS | ms je Bild | RSS MiB | Weg µs |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| [0](Tests18/Messung/Profil-0.json) | 183 | 0 | 100 | 2,74 | 1,93 | 364,53 | 761,02 | 348,55 |
| [1](Tests18/Messung/Profil-1.json) | 189 | 6 | 100 | 2,82 | 2,15 | 354,12 | 899,14 | 348,51 |

Dasselbe Programm bei gleicher Auflösung mit parallel laufenden Lieferprüfungen auf dem gemeinsamen Rechner.

| Profil | Bilder | FPS | ms je Bild | RSS MiB | Weg µs |
| --- | ---: | ---: | ---: | ---: | ---: |
| [0](Tests18/Messung/Parallel/Profil-0.json) | 100 | 1,77 | 564,14 | 801,64 | 411,33 |
| [1](Tests18/Messung/Parallel/Profil-1.json) | 100 | 1,73 | 578,64 | 957,95 | 361,96 |

Die untere Messung ist eine gesonderte Lastprobe. Es lief kein Sprachmodell. Die beiden Läufe wurden zu unterschiedlichen Zeiten aufgenommen. Unterschiede können auch aus schwankender Auslastung der virtuellen Maschine stammen. Aus diesem Vergleich folgt weder ein isolierter Leistungseffekt des Labors noch eine Hardwareempfehlung.

Bei der [Marktprobe](../../native/Tal/MarketProfile.cs) liefen zugleich unabhängige Simulationen. Jeweils 40 Bilder nach acht Anlaufbildern, gleiche Zeit im Spiel, gleicher Kamerastandpunkt im Paar. In allen sechs Fällen ergab sich derselbe serialisierte Zustand. Der Unterschied zwischen beiden Ausschnitten zeigt, dass die sichtbare Geometrie ein wichtiger Messpunkt für weitere Optimierungen bleibt. Die Blickrichtungen enthalten auch unterschiedliche Umgebungsobjekte.

| Entfernung | Marktblick · Aufrufe | Gegenblick · Aufrufe | Primitive zum Markt | Primitive vom Markt weg |
|---|---:|---:|---:|---:|
| 13 m | [751,9](Tests18/Messung/Ort-13-Markt.json) | [388,8](Tests18/Messung/Ort-13-Gegenblick.json) | 1.943.303 | 785.957 |
| 31 m | [786,3](Tests18/Messung/Ort-31-Markt.json) | [256,5](Tests18/Messung/Ort-31-Gegenblick.json) | 1.811.230 | 561.183 |
| 53 m | [773,7](Tests18/Messung/Ort-53-Markt.json) | [163,0](Tests18/Messung/Ort-53-Gegenblick.json) | 1.727.579 | 254.507 |

Im [Preisversuch](../../native/Tools/Lieferprobe/Program.cs) wurden je Kombination 250 Aufrufe gemessen. Bei 360 Portionen, acht Schuppen und vier Adressen sank der Median des Preisvergleichs im ersten Paar von 7,03 auf 1,14 ms, im zweiten von 6,66 auf 1,04 ms. Der zusätzliche Speicher pro Aufruf sank von etwa 671.420 auf 116.325 Bytes. Gleiche Eingabesignaturen und identische Ergebnisse sind Voraussetzung für diesen Vergleich. Beim Vergleich der Absatzwege werden unveränderte Gehstrecken innerhalb einer Anfrage wiederverwendet. Der Median der acht Teilmediane lag in Paar A bei 28,00 und 4,50 ms, in Paar B bei 12,92 und 4,13 ms. Die zweite Paarung lief mit umgekehrter Startreihenfolge. Gemeinsame Linux-Rechenzeit, keine garantierten Antwortzeiten. [Rohreihen](Tests18/Messung)

Der [Anbauversuch](Tests18/Messung/Skala.jsonl) benötigte bei 100.000 Positionen im Median 1,3863 ms für den Wachstumsschritt. [Katalogsuche](Tests18/Obstwiese.jsonl) mit 515 Karten und 10.000 Anfragen in 160 ms. Beide Messungen ohne Darstellung. [Studio](Tests18/Studio.txt) arbeitete in einer eigenen Kopie, die zusätzliche Karte ist nicht im Spiel. Die bisherigen [Gartenläufe](Tests18/Garten.jsonl), [Pflanzenfolgen](Tests18/Anbau.jsonl), [Obstversuche](Tests18/Obstwiese.jsonl) und [Teichprüfungen](Tests18/Teiche.jsonl) bleiben als eigenständige Regressionstests erhalten.

## Labor mit Wiederaufnahme

Das [Laborprogramm](../../native/Tools/labor.py) liest die Referenzreihen, startet die C#-Tests ohne Godot und prüft jede abgeschlossene Welt. Voraussetzung ist der Release-Build von native/TalTests. Die Angabe eines neuen Ausgabeordners schützt bestehende Ergebnisse. Ein Beispiel für einen absichtlich auf zwei Fälle begrenzten Lauf und seine spätere Fortsetzung.

~~~text
python -B native/Tools/labor.py ../Messung --profil einstieg --anzahl 2
python -B native/Tools/labor.py ../Messung --profil einstieg --fortsetzen --parallel 2
~~~

Stand.json zählt abgeschlossene und offene Fälle. Jedes fertige Teilergebnis wird vor dem Schreiben geprüft und atomar umbenannt. Ein während der Ausführung unterbrochener Fall wird neu gerechnet. Bei der Fortsetzung werden die gespeicherten Daten neu gegen die Referenz geprüft. Geänderte Testprogramme, Assemblies, Referenzen oder Profile erfordern einen neuen Ordner. Einen Ordner nicht mit zwei gleichzeitigen Laboraufrufen verwenden. Für parallele Arbeit innerhalb eines Aufrufs dient --parallel mit ein bis vier Prozessen. [Wiederaufnahme und Gegenproben](Tests18/Labor.txt)

| Profil | Was die Prüfung nachspielt |
|---|---|
| einstieg | Zehnjährige Transportreihe, Garten, Absatz und Vorlagen auf Welt 263 |
| nacht | Die Welt 739632888 mit dem Verkauf nach Mitternacht jeweils 100 Jahre mit und ohne Vorlagen |
| garten | Die 448 Gruppen zu je sechs Strategien für den Offline-Vergleich |
| absatz | Zeitfenster in 32 Welten, die lange Wegeprobe und die Transportreihe |
| umlauf | 64 kurze und 48 hundertjährige Lieferproben |
| gesamt | Garten, Absatz und Umlauf in 594 getrennten Testgruppen |

Das Labor legt keine Dateien im Spielstandverzeichnis ab. Ein Dateihash ist ein Vergleich mit einem bestimmten Datenstand, kein Nachweis der fachlichen Richtigkeit. Der eigene Produktions- und Geldfluss jedes Versuchs wird zusätzlich im Spielkern kontrolliert.

## Reproduktion und Grenzen

Die [Windows-Datei](Tests18/Windows-Archiv.txt) enthält die EXE, PCK, Laufzeit, Skript, Anleitung und Lizenzen. 198 Einträge, 71.635.588 Bytes, CRC und Vergleich mit dem Exportverzeichnis. Der Stand ba6355a enthält dieselben C#-Spielquellen wie d361ff0. Später wurden noch die Anleitung und die Prüflogik des Begleitskripts berichtigt. Die endgültigen Unterlagen und Auswertungen folgen als eigene Änderungen.

~~~text
dotnet build native/TalTests -c Release
dotnet native/TalTests/bin/Release/net8.0/Tal.Tests.dll --logistics
dotnet native/TalTests/bin/Release/net8.0/Tal.Tests.dll --farm-years 0 32 5
dotnet native/TalTests/bin/Release/net8.0/Tal.Tests.dll --sales-paths 0 32 3
dotnet native/TalTests/bin/Release/net8.0/Tal.Tests.dll --network-years 0 64 5
dotnet native/TalTests/bin/Release/net8.0/Tal.Tests.dll --network-years 64 24 100
dotnet native/TalTests/bin/Release/net8.0/Tal.Tests.dll --plan-years 64 24 100
python -B native/Tools/frische.py docs/Weitental2/Tests18
python -B native/Tools/Betriebsvergleich/bericht.py --check
python -B native/Tools/bildmessung.py docs/Weitental2/Tests18/Messung
~~~

Die drei Zahlen sind erster Index, Anzahl Welten und Spieljahre. Der Planlauf schreibt ergänzende Zähler auf den Fehlerkanal. Die Abschlussdaten samt Spielstandhash müssen stimmen. Laufzeiten und die momentane Größe des verwalteten Speichers sind eigene Messgrößen. Sie können bei anderem Arbeitstakt der Speicherbereinigung schwanken. Die [Gesamtprüfung](../../native/Tools/freigabe.py) kontrolliert das Archiv, die neuen Methoden, frühere Prüfmarken, gespeicherte Reihen und frische Kurzläufe.

Windows 11, RTX 3060 Laptop, RTX 5080, VRAM, reale Touchpad-Gesten, Hörtest und menschliche Spielabnahme sind offen. Große Unternehmen und freie Keimungs-, Maschinen- oder LLM-Szenarien wurden hier nicht geprüft. Die Simulation von vier lokalen Haushalten und begrenzter Regionalabnahme ist ein erster Ausbaustand. Eine Bilanz für die gesamte Region mit Banken, Warenproduktion und sämtlichen Haushaltsausgaben steht aus.
