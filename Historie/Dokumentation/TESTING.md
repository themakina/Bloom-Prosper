> **Historische Fassung** · [Aktuelle Seite](../../TESTING.md) · [Archivübersicht](README.md)
>
> Angaben zu Zweigen, Befehlen, Downloads und Prüfergebnissen gelten für die damaligen Stände.

# Abnahmeprotokoll

> 3D · 0.2.0.19 · [Aktueller Prüfbericht](../../docs/Weitental2/TESTING.md) · [Qualitätsstandard](../../DEVELOPMENT_STANDARDS.md) · [Interne Analyse](../../CODE_QUALITY.md) · [Offene Risiken](../../TECHNICAL_DEBT.md).

> 3D · 0.2.0.18 · [Prüfprotokoll](../../docs/Weitental2/TESTING-0.2.0.18.md) mit Leistungsdaten und [automatischem Bilanzvergleich](../../native/Tools/frische.py). Eingangsware des Prüflabors getrennt von Erträgen regulärer Spielstarts messen.

> Aktueller Stand 0.2.0.18 · [Entwicklungsgrundlage](../../docs/Weitental2/MASTER_CONCEPT.md) · [Migrationsmatrix](../../MIGRATION_MATRIX.md) · [Bestandsschutz](../../BESTANDSSCHUTZ.md)
>
> Für 0.2.0.18 gelten der [Bedienstandard](../../docs/Weitental2/UI_STANDARD.md) und die [Abnahmeliste](../../docs/Weitental2/TESTING-0.2.0.18.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](../../docs/Weitental2/TESTING-0.2.0.18.md) und das [Prüfregister](../../FEATURE_REGISTRY.md).

## Ausgeführt

| Prüfung | Ergebnis |
| --- | --- |
| Kern ohne Godot | 11 von 11 Testgruppen erfolgreich |
| Vergleich der beiden alten Exporte | Je 365 Tagesabschlüsse ohne Abweichung in den verglichenen Werten |
| Langzeitläufe | Drei Startwerte, je zwei Höfe über 50 Jahre, identische Endstände |
| Bisherige Tests | 41 von 41 mit virtueller Eingabe und nochmals 41 von 41 mit Canvas |
| Godot 4.5.1 .NET | Erfolgreicher Build, isolierte Eingabefolge und zweiter Prozess |
| Exportierte Linux-Fassung | Spielablauf und Neustart unter Wayland mit Software-OpenGL erfolgreich. Sieben gerenderte Kontrollbilder |
| Windows-Export | Aus frischem Quellbaum mit PowerShell erzeugt. ZIP mit 197 Dateien, CRC-Prüfung, x64-PE-Kopf, Produktname, Version, PCK, Bibliotheken und Lizenzen geprüft |
| Tatsächliches Windows, Dialoge, Hardware und Audioausgabe | Ausstehend. [Anleitung und Testskript](../../BUILD_WINDOWS.md) |

## Prüfungen wiederholen

Im entpackten Projektstamm ausführen. Die ersten beiden Aufrufe verwenden ausschließlich .NET. Für die Vergleichsläufe wird zusätzlich Node.js ab 20 benötigt.

```sh
dotnet run --project native/Checks -c Release
dotnet run --project native/Checks -c Release -- --metrics
node native/Tools/compare.mjs
node build.mjs
node --test tests/*.test.mjs
RENDER_TEST=1 node --test tests/*.test.mjs
python3 native/Tools/registry.py --check
```

Die Canvas-Variante benötigt `@napi-rs/canvas` und die angegebene Umgebungsvariable unter Bash. Der Kern benötigt keine externen Testbibliotheken. Der [Build](../../native/Tools/Build-Windows.ps1) führt die Konsolenprüfungen, die Szene und den Neustart selbst aus.

## Zuordnung der Testgruppen

| Kürzel | Gegenstand im [Konsolenprogramm](../../native/Checks/Program.cs) |
| --- | --- |
| K1 | Originale 0.1.0 und 0.1.1, entfernte Beete, laufende Konfitüre |
| K2 | Vier Tomaten, 90 Münzen Einrichtung, 4 Münzen Rezeptkosten, nach Verkauf 217 Münzen |
| K3 | Zu wenig Geld, Lagergrenzen, Transfer, gleiche Qualität und einmalige Abholung |
| K4 | Alle acht Kulturen mit allen Nacherntezyklen, Wassermangel und Bodenentzug |
| K5 | Kollisionsschutz, Verschieben, Ernte, Speichern und positionsgenaue Rücknahme |
| K6 | Wege, Hindernis, Priorisierung und Abbruch bei manueller Bewegung |
| K7 | Zwei Reservegenerationen, Prüfsummenfehler, getrennte Plätze und ungültiger Zustand |
| K8 | Lokale Anfrage, Sperrfrist, Warenentnahme, Gegenbuchung, Zeitung und Doppelklick |
| K9 | Hühner, Saatgutgeschenk, Lieferungen und einmalige Meilensteine |
| K10 | Drei Startwerte und kontrollierter Neustart über je 50 Jahre |
| K11 | Tatsächliche Desktopdatei an Tag 2, vorgemerkte und gesäte Möhre, offene Emilanfrage und einmaliger Erlös |

## Direkter Vergleich mit dem Vorgänger

[compare.mjs](../../native/Tools/compare.mjs) und [Parity.cs](../../native/Checks/Parity.cs) laden je dieselbe unveränderte Ausgangsdatei und steuern die jeweilige Simulation über öffentliche Aktionen. Die Auswertung vergleicht jeden Tag Wetter, Vorhersage, Zufallszustand, Käufe und Bestände, Beete, Nährstoffe, Pflege, Küche, Aufträge, Hennen, Tagesgewinn, Kontostand, Preise und Zähler. Die neuen Anfragen bleiben bei der Übernahme ausgeschaltet. Die Tests vergleichen keine Bildpunkte oder Texte der beiden Oberflächen.

| Ausgang | Tage | Ernten | Münzen am Ende |
| --- | ---: | ---: | ---: |
| 0.1.0, Apfelhain | 365 | 2.772 | 44.578 |
| 0.1.1, Sonnenhof | 365 | 2.972 | 37.845 |

## Interaktion und Sichtprüfung

[Smoke.cs](../../native/Client/Smoke.cs) sendet Godot-Zeiger- und Tastaturereignisse an den Eingabehandler. Die gezeichneten Schaltflächen liefern die Trefferflächen. Eine eigene absolute Testablage in `BLOOM_QA` und der Spielparameter `--test-garden` trennen Testdaten vom normalen Profil. Der zweite Aufruf erhält zusätzlich `--resume`. Der erste Prozess erntet, kauft, kocht, merkt eine Sorte vor, schließt den Tag ab und verkauft. Danach baut er vier Beete, verschiebt sie per Tastatur, nimmt die Bewegung zurück, sät und gießt. Der nächste Prozess prüft Tag, Kasse, Bilanz, Waren und das gegossene Beet.

Im Export wurden Hof, Küche, Inspektor, Tagesbilanz, Zeitung, Profile und Pflanzenseite bei 1280 × 800 gezeichnet. Die Bilder von [Hof](../../docs/Sonnenhof-0.2.0.png) und [Zeitung](../../docs/Talbote-0.2.0.png) liegen bei. Eingaben erfolgten programmgesteuert. Die virtuelle Anzeige verfügte über keine Fensterdekoration, Aktivierung oder FIFO-Synchronisierung. Die automatische GPU-Erkennung scheiterte zunächst an dieser Anzeige. Mit fest gewähltem Softwaregerät und deaktiviertem VSync liefen beide Exportprozesse erfolgreich. Eine anfangs verbliebene Toninstanz wird vor Testende gestoppt und freigegeben. Drei Wiederholungen und der frische Build liefen ohne diese Warnung. Keine Hörprüfung.

## Erstimport und erneuter Export

Bei zwei sauberen Arbeitskopien stürzte der Linux-Editor während oder unmittelbar nach dem parallelen Erstimport ab. Ein Protokoll enthielt einen Aufruf aus einem unzulässigen Thread beim Schriftimport. Die genaue Ursache innerhalb des Editors ist offen. Der Projektstand `windows-0.2.0` importiert deshalb die Ressourcen nacheinander. Der vollständige PowerShell-Build aus einem sauberen Ordner mit Leerzeichen sowie drei weitere Erstimporte mit jeweils 79 Ressourcen liefen danach ohne Fehler.

Im neuen Windows-Paket änderte sich nur der PCK-Inhalt. Die EXE und sämtliche Bibliotheken stimmen bytegenau mit dem vorherigen Export überein. Nach erneutem Linux-Export, Spielablauf und Neustart waren die beiden beigelegten Bildschirmfotos und der Spielstand aus K11 ebenfalls bytegleich. Die Prüfung umfasst keine Ausführung der Windows-EXE.

## Referenz und offene Prüfungen

Der bisherige Test `tests/compatibility.mjs` vergleicht zusätzlich 0.1.0 und 0.1.1 mit einem separaten Originalquellbaum. 17.194 Aufrufe über 365 Tage stimmten erneut überein. `tests/browser.cjs` und `tests/webkitgtk/run.py` bleiben für die alte Fassung im Projekt. Frühere WebKitGTK-Prüfungen deckten lokale Profile, PNG, JSON und sechs Fenstergrößen ab. Die Prüfung in Chromium, Firefox, Safari und auf Touchgeräten steht aus. Diese Ergebnisse lassen keine Aussage über native Windows-Dialoge zu.
