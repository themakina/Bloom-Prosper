# Lokale Daten und Fehlergrenzen

[Master](docs/Weitental2/MASTER_CONCEPT.md) · [Spielstände](SAVE_FORMAT.md) · [Prüfbericht](CODE_QUALITY.md)

**BPTAL02** prüft Dateikennung, begrenzte Größen, SHA-256, vollständig konsumierte Brotli-Daten und eine erneut serialisierte Feldstruktur. Die Prüfsumme deckt zufällige Beschädigungen auf. Wer die Daten ändern und die Prüfsumme neu berechnen kann, ist damit nicht authentifiziert. Deshalb prüfen [SnapshotRules](native/TalCore/SnapshotRules.cs) und der Kern nach dem Lesen fachliche Invarianten. Eine ungültige Hauptdatei darf nur über eine gültige Sicherung wiederhergestellt werden. Alte Dateivarianten nur mit tatsächlich verfügbaren Referenzen freigeben.

[ValleyStore](native/TalCore/ValleyStore.cs) sperrt den Speicherplatz während der Operation. Beim Kopieren werden beide Sperren in derselben Reihenfolge erworben. Die Vorschau der Sicherung bindet den Hash. Der Schreibpfad erstellt eine neue temporäre Datei im Zielordner, schreibt und leert die Puffer vor dem Umbenennen. Für einen geladenen Platz wird der zuletzt gelesene Zustand mit dem aktuellen verglichen. Gleiche Folgestände erhalten die abweichende Sicherung. Neue Höfe über Create auf freien Plätzen erzeugen. Eine Sperre garantiert weder Schutz gegen externe Manipulation noch Ausfallsicherheit bei beliebigen Datenträgerfehlern. [Fehlerproben](native/TalTests/IntegrityTests.cs).

Grafik.cfg und Messungen liegen getrennt von den Spielständen. Auswertungen bleiben lokal. Der Bildvergleich startet eingegrenzte Prüfspiele. Fehlende Hardwaredaten bleiben leer. Es gibt keine Freigabe von Modellantworten als Code, Dateipfade oder direkte Spielzustände. Für neue Inhalte und optionale Modellvorschläge bleiben begrenzte Eingaben, typisierte Befehle und eine erneute Prüfung im aktuellen Weltzustand verbindlich.

Godot 4.5.1 .NET, passendes Godot.NET.Sdk und .NET 8 bleiben Grundlage des Clients. Die Analyse nutzt die vorhandene Roslyn-Werkzeugkette. Kein zusätzlicher Laufzeitdienst. Ein aktueller Online-Abgleich aller Abhängigkeiten und eine externe Sicherheitsprüfung stehen aus.
