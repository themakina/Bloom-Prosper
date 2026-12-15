# Bloom & Prosper 0.2.0.27 · Lebendige Gärten

15. Dezember 2026 · Godot 4.5.1 .NET · [Spielcode 2a85e7a](https://github.com/themakina/Bloom-Prosper/commit/2a85e7a46d5850e3bcee012366b04000a4067a7ceedac767f89bf3e32411ba94) · [Messwerte](Tests27/Messung/) · [Register](../../FEATURE_REGISTRY.md)

**Ausprobieren.** Öffne **Vegetation → Standort** und vergleiche Sonne und Schatten. Prüfe bei hängenden Blättern Feuchte und letzte Wassergabe. Beobachte nach der Pflege **Pflanzenverlauf** und **Bestand**. Zusätzliche Schäden und Klimakosten sind zunächst aus. In der Vergleichsprobe mit denselben Tomatensamen blieben nach vier trockenen Tagen ein statt zwei Stück und 11,23 € statt 37,30 € als Preisprognose. Die Ernte bestätigte die Stückzahl.

**Automatisch geprüft.** Frischer Checkout, [149 Kernmeldungen](Tests27/Build-und-Spieltests.txt), [97 Clientmeldungen](Tests27/Spielablauf-Linux.txt), [Schaugarten](Tests27/Schaugarten.txt), elf ältere Kerntestgruppen und Browser-Vorschau bis Aussaat und Düngung. 20 Spieljahre mit 106 Beeten, 1.120 Tagen und 22.846 Byte Spielstand. Geometrieproben für 18 Kulturen, 96 Einzelpflanzenplätze, 392 beidhändige Werkzeughaltungen und 175 Trogkontakte. Die Bedienprüfung erfasst 36 Menüfälle, 60 Navigationsziele und 216 bedingte Schaltflächenaufrufe. 143 Teilfunktionen, alle 45 Systemabschnitte und 2.226 ursprünglichen IDs geprüft. Abnahme durch Spieler offen.

## Messung ohne Bildaufnahmen

Linux, Mesa llvmpipe, OpenGL, 1.280 × 720. Je Profil sechs Orte mit je 100 Bildzeiten, gleiche Hof- und Endprüfsummen, Wetter und Kameras. Links der vereinte Vorgänger bfc1df1, rechts der Grafikstand 8bde44f vor den letzten Detail- und Cacheänderungen. Auf dem gemeinsam genutzten Rechner liefen zeitweise weitere Prüfungen mit niedriger Priorität. Die Zahlen beschreiben die Softwaredarstellung. GPU und VRAM waren nicht separat messbar.

| Profil | Mittel ms | 95. Perzentil ms | Zeichenaufrufe pro Bild | Größter RSS-Messwert MiB | CPU-Kerne im Mittel |
|---|---:|---:|---:|---:|---:|
| Niedrig | 227 → 260 | 328 → 358 | 330 → 334 | 1427 → 1500 | 2,27 → 2,36 |
| Mittel | 794 → 1049 | 1456 → 1737 | 457 → 623 | 1514 → 1583 | 2,66 → 2,71 |
| Hoch | 947 → 1310 | 1727 → 2155 | 548 → 726 | 1588 → 2027 | 2,66 → 2,80 |
| Ultra | 1255 → 1723 | 2191 → 2563 | 627 → 784 | 1926 → 2142 | 2,72 → 2,81 |

Nachprüfen mit `python3 -B native/Tools/bildvergleich.py docs/Weitental2/Tests27/Messung/Szenen27.jsonl --gegen docs/Weitental2/Tests27/Messung/Szenen26.jsonl`.

**Endprobe.** Je zwölf Bildzeiten in denselben sechs Ansichten mit Profil Mittel, Vorgänger und ausgelieferter Code. Die mittlere Bildzeit betrug 683 → 1006 ms, die Zeichenaufrufe 444 → 602 pro Bild. Der zusätzliche Detailaufwand bleibt messbar. Im gesonderten Test ohne Bildausgabe sank der Median des Szenenaufbaus durch Wiederverwendung von Geländegeometrie von 338 auf 152 ms.

**Speicher.** 24 Ortswechsel je Fassung, stabile Knotenzahl pro Ort, keine verwaisten Knoten. Prozessspeicher bei Rückkehr zum Start in MiB, vorher 959 → 1577 → 1608 → 1641, Grafikstand 1011 → 1752 → 1789 → 1961. Der Anstieg auch nach der ersten Runde bleibt offen. Die Messung trennt Treiberpuffer und Speicherlecks nicht zuverlässig. Im getrennten Lesetest mit je 800 Ladevorgängen blieb der verwaltete Speicher nach Bereinigung am 112-Tage-Hof stabil bei 5,15 bzw. 5,69 MiB. Die Datei wuchs von 14.314 auf 15.803 Byte.

**Grenzen.** OpenGL bleibt Standard. Der Vulkan-Versuch erreichte die Detailprüfung. Mehrere Läufe hingen beim Beenden, ein instrumentierter Lauf endete sauber. Forward+ bleibt experimentell. Keine Windows-, Legion-5-, RTX-5080-, Sicht-, Ton- oder menschliche Spielabnahme. 60 FPS sind unbestätigt. Windschutz, Samenverbreitung und Bestäubung sind Näherungen. Vollständige Astphysik, alle Modellersetzungen und eine autonome Wildtierpopulation bleiben offen.

[Windows-Paketprüfung](Tests27/Windows-Archiv.txt) · PE32+, 200 Einträge, alle 24 Texturen, bytegleich mit Export und Rückdownload. Der Download liegt wegen HTTP 401 beim separaten Upload-Dienst im Paket-Tag desselben Repositorys.

SHA-256 `ed1d2042089a457c47a6421cdcf8777ee8e7eb2292ab91cdf71cd1cbbd4cbfb3`
