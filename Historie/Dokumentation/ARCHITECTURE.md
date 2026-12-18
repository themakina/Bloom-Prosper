> **Historische Fassung** · [Aktuelle Seite](../../ARCHITECTURE.md) · [Archivübersicht](README.md)
>
> Angaben zu Zweigen, Befehlen, Downloads und Prüfergebnissen gelten für die damaligen Stände.

# Architektur · Windows und unabhängiger Simulationskern

> 0.2.0.23 · [Bedarf, Wege, Buchung und Lernfortschritt](../../docs/Weitental2/ARCHITECTURE.md)

> 3D · 0.2.0.19 · [Grafik und Dateigrenzen](../../docs/Weitental2/ARCHITECTURE.md) verbinden gespeicherte Profile, Bildaufbau und schreibgeschützte Vorschau. [Codeprüfung](../../CODE_QUALITY.md).

> 3D · 0.2.0.18 · Die [gemeinsame Simulation](../../docs/Weitental2/ARCHITECTURE.md) verbindet Herkunft, chargengenaue Reservierung, Tagesgrenze, Kühlkosten, Kundenetat, privaten Verbrauch und Hofbuch. Jede Vorschau bleibt bis zum geprüften Auftrag unverbindlich.

> Aktueller Stand 0.2.0.18 · [Entwicklungsgrundlage](../../docs/Weitental2/MASTER_CONCEPT.md) · [Migrationsmatrix](../../MIGRATION_MATRIX.md) · [Bestandsschutz](../../BESTANDSSCHUTZ.md)
>
> Für 0.2.0.18 gelten der [Bedienstandard](../../docs/Weitental2/UI_STANDARD.md) und die [Abnahmeliste](../../docs/Weitental2/TESTING.md).

> Historischer Stand 0.2.0. Für die laufende 3D-Entwicklung gelten die [aktuellen Unterlagen](../../docs/Weitental2/ARCHITECTURE.md) und das [Prüfregister](../../FEATURE_REGISTRY.md).

`native/BloomAndProsper.sln` vereint Kern, Prüfprogramm und Client. Die zweite Lösung `native/Client/BloomAndProsper.sln` liegt neben `project.godot` und dient dem .NET-Export des Editors. Der Client verweist auf den Kern. Der Kern hat keine Godot-, Browser- oder Netzwerkabhängigkeit.

## Module und Eigentum

| Quelle | Aufgabe |
| --- | --- |
| [Models.cs](../../native/Core/Models.cs) | Typen des Hofes, Datum, Boden, Konten, Angebot und Weltgedächtnis |
| [catalog.json](../../native/Core/catalog.json) | Eingebettete Tabellen für Pflanzen, Produkte, Preise, Ausbauten, Gebäude, Käufer und Startzustand |
| [Cultivation.cs](../../native/Core/Cultivation.cs) | Feldaufträge, Pflege, Mehrfachernte, Qualität und Tagesabschluss |
| [Trading.cs](../../native/Core/Trading.cs) | Buchungen, Lager, Verkauf, Produktion, Aufträge, Hennen und Ziele |
| [Geometry.cs](../../native/Core/Geometry.cs) | Weltflächen, lokales Raster, Kollisionsregeln, A*, Versetzen und Rücknahme |
| [Work.cs](../../native/Core/Work.cs) | Arbeitsfolge, Richtung, feste Bewegungsschritte und Ausführung am Ziel |
| [Director.cs](../../native/Core/Director.cs) | Schnittstelle IWorldDirector, Kandidaten, Käuferbudget, Chronik und Berichte |
| [Profiles.cs](../../native/Core/Profiles.cs) | Import, Validierung, Kompression, Austausch der Datei und Rückfall |
| [Garden.cs](../../native/Client/Garden.cs) | Lebenszyklus, Eingabe, Kamera, Profile und Zeitsteuerung |
| [View.cs](../../native/Client/View.cs) | Darstellung, Texturen, Hof, HUD und Foto |
| [Menus.cs](../../native/Client/Menus.cs) und [Almanac.cs](../../native/Client/Almanac.cs) | Dialoge für Handel, Pflege, Berichte, Profile, Regeln und Hilfen |
| [Music.cs](../../native/Client/Music.cs) | Saisonabhängiger lokaler Musikpuffer |
| [Checks](../../native/Checks/Program.cs) und [Smoke.cs](../../native/Client/Smoke.cs) | Konsolenprüfungen und Eingabefolge in der Szene |

## Ein Zustand je Profil

Der Kern arbeitet auf einer eigenen Kopie der Startdaten. Eine Aktion liefert Erfolg und einen verständlichen Hinweis. Der Arbeitsschritt prüft das aktuelle Ziel nach der Wegsuche erneut. Bestände und Zahlungen werden direkt in der Simulation gebucht. Die Oberfläche entnimmt ihre Anzeigen diesem Zustand. Ein Klick auf eine gezeichnete Ware allein verändert weder den Preis noch den Bestand.

Godot liefert die festen Physikschritte. Die Darstellung verwendet eine Node2D-Szene und vorbereitete Texturen. Positionen liegen im 1600 × 1000 großen Koordinatensystem des Ausgangshofs. Die Kamera rechnet Bildpunkte vor jeder Interaktion zurück. Spielobjekte bleiben C#-Daten. Gerenderte Einzelbilder setzen keine Produktion fort.

Der Tageswechsel verarbeitet Boden, Wachstum, Hennen, den ersten offenen Küchenauftrag und Preise. Anschließend wechselt der Kalender, und die Simulation schließt das Journal ab. Erst dann liest der Direktor den neuen Vorrat und den vergangenen Bericht. Für das Tal und den bisherigen Markt existieren getrennte Zufallszustände.

## Grenzen und Ausbau

Derzeit schreibt ausschließlich der Hauptthread. Kurze synchron geschriebene Sicherungen verhindern einen Mischzustand. Für künftige Hintergrundarbeit erst unveränderliche Kopien mit Tages- und Revisionsnummer anlegen. Ergebnisse in stabiler Reihenfolge auf dem Hauptthread validieren. Bei veralteter Revision verwerfen. Ausschließlich dieser Thread verändert Godot-Objekte.

Die [Übertragungstabelle](Uebernahme.md) hält die Zuordnung zum alten Quellbaum fest. [Speicherformat](../../docs/Entwicklung/Spielstaende.md), [Weltmodell](Dorfleben.md#welt-und-zeittakte), [Ereignisse](Dorfleben.md#ereignisse-und-ihre-folgen) und [Leistung](Leistung.md#laufzeit-und-skalierung) beschreiben die Grenzen genauer.
