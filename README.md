# Bloom & Prosper · Originalhistorie 0.2.0.23

Der aktive [Quellcode steht auf main](https://github.com/themakina/Bloom-Prosper/tree/main). Dieser Zweig bewahrt die unveränderten SHA-1-Objekte der bisherigen Entwicklung. Im Original war **hofgarten** der aktive Zweig. Das dortige historische main ist älter. Alpha 3 bleibt ein separater Archivstand.

## Wiederherstellung

Lade diesen Zweig über **Code → Download ZIP** und entpacke ihn vollständig. Alternativ kannst du ihn mit einer Git-Version mit SHA-256-Unterstützung klonen.

```sh
git clone --single-branch --branch archiv/git-0.2.0.23 https://github.com/themakina/Bloom-Prosper.git Archiv
cd Archiv
```

Starte im entpackten Verzeichnis mit Python 3 und Git den Befehl `python wiederherstellen.py`. Das Skript setzt 12 Teile in numerischer Reihenfolge zusammen, prüft das vollständige Bundle und stellt den Stand in einem neuen Ordner **Bloom-Prosper-Original** her. Ein bestehender Zielordner bleibt unangetastet.

- Version 0.2.0.23 auf `hofgarten` und Tag `release-0.2.0.23` bei `d8e477b08a5b0f983d7a37483bfb1ce348ec6691`
- 194 Commits, 9 Zweige, 21 Tags und 12 zusätzliche Archivreferenzen. Die vollständige Liste steht in [Referenzen.txt](Referenzen.txt).
- SHA-256 des zusammengesetzten Git-Bundles mit 57040945 Bytes ist `510d62174a47e3b6093754768813f5057348e3304e18acdd5f925d8ea28badef`.

Nach dem Import vergleicht das Skript alle 42 Referenzen und führt `git fsck --full` aus. Zur Weiterentwicklung dient der aktuelle GitHub-Hauptzweig. Das Originalarchiv bleibt als reproduzierbarer Bezug für ältere Stände erhalten.
