# Anschluss an das Originalarchiv

Die 19 Stände zwischen 0.2.0.23 und 0.2.0.26 sind in der Geschichte von main enthalten. Die zweite Spalte in Quellstaende.tsv ordnet jedem ursprünglichen SHA-1-Commit den SHA-256-Commit mit gleichem Dateibaum zu. Die Fassung mit Morgenrunde, Browservorschau und Registerbereinigung bleibt über a03e77a erreichbar.

Um die ursprünglichen Git-Objekte zusätzlich wiederherzustellen, zuerst das Original über den Archivzweig archiv/git-0.2.0.23 wie dort beschrieben entpacken. Im neuen Verzeichnis Bloom-Prosper-Original den Pfad zum Anschluss-Bundle anpassen und die folgenden Befehle ausführen. Die historischen Marken bleiben dabei erhalten.

```sh
git bundle verify /Pfad/Historie/Anschluss26.bundle
git fetch /Pfad/Historie/Anschluss26.bundle 'refs/tags/*:refs/tags/*'
git switch --detach release-0.2.0.26
git fsck --full
```
