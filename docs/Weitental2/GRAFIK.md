# Schaugarten und Leistungsmessung · 0.2.0.20

[Master](MASTER_CONCEPT.md) · [71 Prüfaufträge](../Hofgarten/Qualitaet.psv) · [Messwerte](Tests20/Messung/Bildvergleich.jsonl)

## Zwei Einstiege

Mit **Neues Spiel** gehören dir 576 m², eine einfache Unterkunft, ein Brunnen, Handwerkzeug, vier Radieschen- und zwei Möhrensamen sowie 32,00 €. Weitere Gebäude sind kostenpflichtig. Der Maschinenmarkt bleibt ein Ausbauziel. Auf einem kleinen Hof bleibt Handarbeit möglich.

Über **F2 → Schaugarten testen** lässt sich auf einem freien Platz ein alternativer Spielstand öffnen. Er entstand in Welt 263 mit regulären Aufträgen, Handarbeit und Ernteverkäufen. Er enthält Beete mit Möhren, Salat und Radieschen, einen Apfelbaum, einen Schuppen, ein Gewächshaus, einen Teich, Licht, Kies und Pflaster. Für den Vergleich wurden Uhrzeit und Wetter im isolierten Prüfstand gesetzt. Die eingebaute Variante entspricht dem Garten am Nachmittag. Du kannst alles normal weiter bewirtschaften. Ein belegter Platz ist als Ziel gesperrt. Beim Wechsel wird der bisherige Hof gespeichert. Bei Schreibfehlern bleibt der Wechsel blockiert.

## Eigene Messung

**Menü → Grafik und Leistung** wechselt die Voreinstellung sofort. Die rechte Schaltfläche jedes Felds setzt nur diesen Wert zurück. Das Profil lässt sich ganz zurücksetzen. Der Zusatz „angepasst“ kennzeichnet Abweichungen. Die Einstellungen liegen lokal in Grafik.cfg außerhalb der Spielstände. F11 wechselt den Fenstermodus.

| Vorgabe | Wiesengruppen je Sektor | Ausblenden ab | Schattenatlas und Reichweite | Wasser | 3D-Auflösung und MSAA |
|---|---:|---:|---|---|---|
| Niedrig | 11 % | 26 m | 1.024 / 38 m | einfache Welle | 85 % / aus |
| Mittel | 37 % | 40 m | 2.048 / 72 m | überlagerte Wellen | 100 % / 2× |
| Hoch | 71 % | 52 m | 4.096 / 105 m | Regenringe | 100 % / 2× |
| Ultra | 100 % | 68 m | 8.192 / 145 m | zusätzliche Feinwellen | 100 % / 4× |

Die Dichte ist ein Budget nach den Geländemasken. Die konkreten Werte sind einstellbare Ausgangspunkte. Die Richtung der Schatten folgt der Uhr. Am Abend sinkt die direkte Lichtenergie. Wolken dämpfen das Licht. Die Erde nutzt elf Stufen aus dem Feuchtezustand des Beets. Die artspezifische Gießentscheidung bleibt unabhängig von Farbe und Rauheit. Flächen für Wege und Bauten verdrängen dekorative Grasbüschel. Ufersteine, Wellen und flache Zonen liegen an der tatsächlichen Uferkontur. Die Tiefenwirkung ist eine Annäherung. Die Spiegelung des gesamten Dorfes wird nicht berechnet.

**F3** aktiviert oder beendet die Aufzeichnung. Mit **F7** speicherst du die jüngsten bis zu 600 Bildzeiten im lokalen Ordner „Messungen“. Öffne den Ordner über das Grafikmenü. Die sechs wichtigsten Livewerte sind Bildrate, aktuelle und mittlere Bildzeit, langsames Prozent, Renderaufrufe und belegter Prozessspeicher. Die JSON-Datei enthält zudem Kamera, Wetter, Uhrzeit, Einstellungen, Primitiven- und Ressourcenzähler. Ein Renderobjekt kann viele Instanzen enthalten. Die Besuchszahl des Dorfes lässt sich daraus nicht ableiten. GPU-Last und VRAM bleiben ohne verlässlichen Zähler leer.

Bei einem Profilwechsel beginnt die Probe neu. Für eine manuelle Vergleichsprobe nach dem Wechsel F3 aus- und einschalten und das Menü schließen. Bei geöffnetem Menü misst der laufende Zähler auch dessen Bildaufbau. Der Tiefwert ist 1.000 geteilt durch den Mittelwert der langsamsten aufgerundeten 1 % der Bilder und erscheint erst ab 100 Bildern.

## Reproduzierbarer Vergleich

Die mitgelieferte **Bildvergleich.ps1** startet standardmäßig Mittel und Hoch in getrennten Prozessen mit 1920 × 1080 und deaktivierter VSync. Auf Wunsch alle vier über `./Bildvergleich.ps1 -Profile Niedrig,Mittel,Hoch,Ultra`. Die sechs Prüfstände werden je 100 Bilder ohne feste Bildrate vermessen. Das Skript nutzt einen neuen Ordner unter Dokumente, prüft Profil, Auflösung, Renderverfahren, Kamerapose und Spieldaten und speichert JSON und CSV. Die regulären Läufe erstellen keine Bilddateien. Kein Hochladen. Das Skript ist unter Windows noch zu erproben. Ein abweichender Renderer wird abgewiesen. Das normale Spiel behält Compatibility.

Die [Messreihe](Tests20/Bildvergleich.txt) umfasst sechs Kamerapositionen je Profil mit je zwölf Bildzeiten nach sechs Aufwärmbildern. Die [Wechselprobe](Tests20/Messung/Wechsel.jsonl) beobachtet den Prozessspeicher, Nodes und Ressourcen über vier Runden. Sie dient der Stabilitätsprüfung. Die visuelle Abnahme erfolgt im spielbaren Windows-Client. Der Befehl für eine gezielte interne Einzelbilddiagnose erfordert zusätzlich zu --tal-view einen bekannten Prüfpunkt über --tal-diagnose=Name.



## Rendererentscheidung

Beim Start mit Forward+ und Mobile fehlte dieser Umgebung VK_KHR_surface. Beide Versuche meldeten den Rückfall auf OpenGL. Deshalb gibt es keine gültige Vergleichsmessung dieser beiden Renderer und keinen automatischen Wechsel. Ein virtueller Wayland-Start scheiterte zudem beim Einrichten der Anzeige. Für die Messungen wurden nur vollständig initialisierte Läufe gewertet. Die [Godot-Übersicht für 4.5](https://docs.godotengine.org/en/4.5/tutorials/rendering/renderers.html) dient als Prüfliste. SSAO, SSR, SDFGI und volumetrischer Nebel werden im Standardprofil nicht als funktionierende Schalter angeboten.

Für die Abnahme auf dem Lenovo Legion 5 82JU mit Ryzen 5 5600H, RTX 3060 Laptop 6 GB, 16 GB RAM und Windows 11 sind 60 FPS im normalen Betrieb und 30 FPS im Lastfall Ziele. 120 Hz ist die Bildwiederholrate des Monitors. Auf der geplanten RTX 5080 mit 16 GB VRAM zusätzlich Speicherreserven mit und ohne lokales Modell prüfen. Große Szenarien, aktive Animationen, Threadlaufzeiten, Eingabelatenzen und Gerätemessungen bleiben offen.

