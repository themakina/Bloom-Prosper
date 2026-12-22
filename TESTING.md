# Tests und Freigabe

[Prüfergebnisse mit Grenzen](docs/Weitental2/TESTING.md) · [Zugehörige Commits](docs/Hofgarten/Pruefstand.json) · [Registeraudit](REGISTRY_AUDIT.md)

## Einstieg ohne Spielstart

Nach `git fetch origin --tags` zeigt `python3 -B native/Tools/projektstand.py` den Stand des lokalen Arbeitsbaums, den Abstand zu `origin/main` und Änderungen seit dem geprüften Code. Mit `--streng` führen Abweichungen zu einem Fehlerstatus. Der Standvergleich prüft auch die öffentlichen Seiten offline. Für externe Ziele und den veröffentlichten Download gelten die nachfolgenden Schritte.

Die Prüfungen lesen ältere Stände und die Freigabe-Tags aus Git. Bricht `projektstand.py`, `registry.py`, `check_registry.py` oder `dokulinks.py` mit einer Git-Meldung ab, steht darunter die Ursache, wenn sie in der Geschichte des Klons liegt. Ein flacher Klon braucht `git fetch --unshallow origin`. Zeigt ein Freigabe-Tag lokal auf einen anderen Commit als auf `origin` oder fehlt er, hilft `git fetch --force --tags origin`, denn `git fetch --tags` allein überschreibt einen geänderten Tag nicht. Den Vergleich mit `origin` stellen die Werkzeuge nur nach einem Abbruch an, ein erfolgreicher Lauf bleibt ohne Netzzugriff.

Die [Dateiprüfung](docs/Entwicklung/Einstieg.md#dateiverzeichnis-aktuell-halten) läuft mit `python3 -B native/Tools/quellblick.py --check`. Sie liest jeden Git-Pfad, meldet Formatfehler, prüft die Vollständigkeit der Leseansicht und vergleicht den versionierten Index. `python3 -B native/Tools/Betriebsvergleich/bericht.py --check` reproduziert die frühere HTML-Ausgabe und prüft ihre Rechenwege.

### Prüfgeschichte und Archivimport vergleichen

`python3 -B native/Tools/check_bestand.py` nach dem Registerlauf vergleicht auch die Abstammung an einer echten Verzweigung mit Git und prüft den Hinweis für flache Klone und verschobene Freigabe-Tags an kleinen temporären SHA-256-Beständen. Die Archivprobe verwendet zwei kleine temporäre SHA-1-Bestände. Der echte Import weist die künstliche Basis ab. Nur für die folgenden Funktionsproben gilt im Testprozess die lokale Testbasis. Das Produktionswerkzeug behält die festgelegte historische Kennung.

Im Linux-Vergleich auf `5e4a5491` enthielt der Prüfstand 130 archivierte Läufe. Fünf abwechselnde Paare mit `GIT_TRACE2_EVENT` und denselben Arbeitsdateien lieferten identische Ausgaben von `projektstand.py`. Eine gemeinsame Abfrage der Vorgänger senkte die Zahl der Git-Prozessstarts je Prüfung von 822 auf 199. Die Mediane unter wechselnder Hintergrundlast waren 6,40 und 2,34 Sekunden. Die Messung gilt nur für den Standvergleich.

## Katalogänderungen prüfen

Nach `dotnet build native/TalTests -m:1 -c Release` vergleicht `python3 -B native/Tools/inhalte.py check` alle 32 Kataloge und die erzeugten Dateien mit dem Spielkern. `python3 -B native/Tools/inhalte.py audit` prüft fehlerhafte Eingaben und eine isolierte Kopie. Beide Befehle laufen auch im Linux-Auftrag. [Daten bearbeiten und neu erzeugen](docs/Entwicklung/Kataloge.md#bloom-studio).

## Öffentliche Seiten prüfen

Vor der Freigabe `python3 -B native/Tools/dokulinks.py` ausführen. Im Git-Projekt prüft der Lauf lokale Inline-Links und Sprungziele aller versionierten Markdown-Seiten, einschließlich der Karten-IDs im Katalog. Für die in `PAGES` aufgeführten Einstiegsseiten prüft er zusätzlich Überschriften, Bildattribute und Versionsverweise. Diese Seiten lassen sich auch im entpackten Quellarchiv prüfen. Die Startseite muss zur jeweils aktuellen Veröffentlichung führen. Neue Einstiegsseiten ergänzen. Den Inhalt der Alternativtexte und die Menüwege im Spiel selbst prüfen.

Nach dem Veröffentlichen mit `python3 -B native/Tools/dokulinks.py --extern --download` die externen Seiten und den aktuellen Windows-Download prüfen. Mit `--extern` werden die öffentlichen HTTPS-Ziele und die Abschnittslinks in GitHub-Anleitungen geprüft. Jede Windows-Freigabe benötigt eine erreichbare Downloadseite sowie Anleitung und Prüfstand im jeweiligen Quell-Tag. Die [Spielerübersicht](SPIELUMFANG.md) nennt genau eine Windows-Version und führt direkt zur aktuellen Freigabe. Für einen als **In Entwicklung** gekennzeichneten Stand nennt das Feld `published` im [Prüfstand](docs/Hofgarten/Pruefstand.json) die letzte veröffentlichte Version. Das Werkzeug prüft ihren Quell-Tag, die Abstammung und den unveränderten Paketnachweis. Zur Freigabe nach erfolgreicher Paketprüfung das Feld `published` an die geprüfte Version angleichen. In PROJECT_STATUS.md bleibt die Zeile „In Entwicklung auf main“ als Einstieg für die weitere Arbeit erhalten. Die Zeile „Spielbare Ausgabe“ nennt die freigegebene Version. Mit `--download` vergleicht das Werkzeug den neuesten Release-Tag mit dieser Veröffentlichung und berechnet die SHA-256 der verlinkten ZIP. Der Wert muss zur öffentlichen Prüfsummendatei und zum lokalen Paketnachweis passen. Ab 1.3.0.0 gibt es für jede Ausgabe einen eigenen [Paketnachweis](docs/Weitental2/Freigaben). Der erste Nachweis im alten Prüfverzeichnis bleibt unverändert. Die ZIP wird weder gespeichert noch ausgeführt.

Die öffentliche GitHub-Darstellung bei breiter und schmaler Ansicht prüfen. Auf lesbare Überschriften, Tabellenbreiten, funktionierende Sprunglinks und den Download achten. [Redaktionelle Regeln](AGENTS.md#öffentliche-github-seiten-pflegen)

## Register pflegen

1. [Themen](docs/Hofgarten/Anforderungen.psv), [Teilfunktionen](docs/Hofgarten/Funktionen.psv), [Nachweise](docs/Hofgarten/Nachweise.psv), [Dateizuständigkeiten](docs/Hofgarten/Bereiche.psv) und [KI-Zuordnung](docs/Hofgarten/KI.psv) gezielt pflegen. Bestehende IDs erhalten.
2. Den betroffenen Spielablauf prüfen und Ergebnisse dem tatsächlichen Code-Commit zuordnen. [Prüfstand](docs/Hofgarten/Pruefstand.json) erst nach den zugehörigen Prüfungen aktualisieren. Spätere Änderungen am Spiel können die Nachweise absichtlich ungültig machen.
3. Bei geänderten Quellen mit `python3 -B native/Tools/registry.py --require-logs` neu erzeugen. Generierte Markdown-, HTML- und TSV-Ausgaben gemeinsam prüfen und versionieren. Keine Statuskorrekturen nur in den Ausgaben.

Im vollständigen Checkout mit Python, .NET SDK und Node.js dient `python3 -B native/Tools/projektstand.py --paket` als gemeinsamer Einstieg. Der Aufruf prüft nacheinander Register, HTML, öffentliche Links im Projekt, Dateiverzeichnis, Betriebsvergleich und Projektstand. Er hält beim ersten Befehlsfehler an. Für den sauberen Stand auf main zusätzlich `--streng` verwenden. Spielproben, Windows-Paket, neue Registerausgaben und die externe Downloadprüfung bleiben getrennte Schritte.

Für die gezielte Wiederholung der ersten drei Prüfungen stehen die Einzelbefehle zur Verfügung.

```sh
python3 -B native/Tools/registry.py --check
python3 -B native/Tools/check_registry.py
node docs/Hofgarten/register-test.cjs
```

## Prüflauf nach einer Änderung am Spiel

Jede Änderung unter `native/Tal`, `native/TalCore`, `native/Core`, `native/TalTests` oder `native/Checks` und jede geänderte `.cs`-Datei braucht einen eigenen Prüflauf mit eigenem Protokoll. Der [Prüfstand](docs/Hofgarten/Pruefstand.json) ordnet jedes Protokoll genau einem Lauf zu, `projektstand.py` prüft diese Kette. Ältere Protokolle bleiben unverändert und gelten für ihren Spielcode weiter.

**Vorbereitung** · Godot 4.8 .NET und das .NET 11 SDK bereitstellen und `GODOT` auf die ausführbare Godot-Datei setzen. `python3 -B native/Tools/godot_holen.py <Ziel>` holt Godot passend zum Godot.NET.Sdk des Projekts von den Godot-Releases, prüft SHA-512 und nennt in der letzten Zeile `GODOT=`, mit `--vorlagen` auch die Exportvorlagen. Wo die Paketquellen kein .NET 11 anbieten, holt `python3 -I native/Tools/dotnet_aus_image.py 11.0 <Ziel>` das SDK aus dem offiziellen Image von Microsoft, danach `DOTNET_ROOT` und `PATH` auf das Ziel setzen. Eine neue `.cs`-Datei unter `native/Tal` braucht ihre `.cs.uid` im selben Commit, Godot legt sie mit `"$GODOT" --headless --path native/Tal --import` an. Neue Quelldateien in den [Dateizuständigkeiten](docs/Hofgarten/Bereiche.psv) eintragen. Die Kernproben stehen in [Program.cs](native/TalTests/Program.cs), die Clientproben in [Playthrough.cs](native/Tal/Playthrough.cs). Eine einzelne Probe läuft so, hier die Betriebsregeln:

```sh
dotnet build native/TalTests -c Release
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --regeln
dotnet build native/Tal
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-regeln
```

Die Regeln für Bedienflächen (`OK SCHALTFLÄCHEN REGELN`) meldet nur der vollständige Clientlauf.

Für die Wahl der Beetart und den Umbau (BP-030.01) zusätzlich mit denselben Builds die beiden Gartenproben starten. Sie prüfen den gespeicherten Auftrag, den Umbau einer Kultur, die Wasserprognose, die Bedienung und die Auswahl im Schaugarten. Die Holzgeometrie prüft auch der vollständige Clientlauf.

```sh
dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --regen
BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-bench --tal-regen
```

Du kannst Zusatzproben direkt an den vollständigen Linux-Lauf anhängen. Der nächste Aufruf ist ein Beispiel für Garten und Spielhilfe.

```sh
bash native/Tools/einzelnachweis.sh . Gartenhilfe-Linux.txt "Garten und Hilfeziele unter Linux, Windows offen." --regen --tal-regen --wege
```

Für den Kern sind `--regen`, `--mind`, `--geraeteprobe`, `--enterprise`, `--preiswege`, `--preisschutz`, `--habitat-replay`, `--weltvergleich`, `--logik-personal`, `--regeln`, `--balance-bilanz` und `--balance-wirkung` verfügbar. Bei `--habitat-replay` müssen nach 120 Jahren alle neun Vergleiche mit der jeweils ununterbrochenen Simulation übereinstimmen. Bei `--weltvergleich` prüft [die Protokollauswertung](native/Tools/spieltest_probe.py) die Gegenkonten von Hof, vier Haushalten und Fachmarkt über 100 Jahre. Beide Zweige erhalten Testware. Der Prüflauf ist in [Dorfhandel und Teilabholung](docs/Weitental2/TESTING.md#dorfhandel-und-teilabholung) beschrieben. Die Zusatzprobe `--logik-personal` spielt auf zehn Höfen je 2.500 Schritte ab Startwert 263. Sie verlangt eine vollständige Schlusszeile ohne Befund. Für die Wirtschaft zuerst die Bilanz wiederholen. Danach vergleicht die Wirkungsprobe `paare`, `wege` und `kontrolle` je mit derselben Referenz und einer reinen Vorschau. Ein identischer Tagesstand ist getrennt vom erreichten Wirtschaftsziel zu bewerten. Die Bilanzprobe wiederholt je zwölf Höfe über 168 Spieltage und erfasst die Mengen pro Artikel und die Kassenwerte. Der Client kennt `--tal-regen`, `--tal-mind`, `--tal-kauf`, `--tal-betrieb`, `--tal-regeln`, `--tal-grafik` und `--tal-rueckwege`. `--tal-grafik` prüft Sonnenlauf, Goldton, Abendsonne, Dachhaut und Grafikprofile ohne Bildausgabe wie der Windows-Paketbau. Die Rückwege laufen separat bei 1280 × 720 und 1920 × 1080 mit 120 % Schrift. Mit `--wege` vergleichst du auch die Hilfeziele nach dem Laden. Jede Probe darf nur einmal in der Liste stehen. Das Skript prüft zuerst die Pflichtmeldungen im unveränderten Vollprotokoll. Die Hilfeprobe muss genau einmal „OK HILFEZIELE“ melden. Das Protokoll übernimmt die Erfolgsmeldungen der Zusatzläufe. Eine bereits gemeldete Kennung erhält den Zusatz „Wiederholung“. Bei mehreren Varianten im vorigen Lauf unterscheidet das nächste Feld etwa die Kultur bei „OK BEETDECKUNG“. Doppelte Kennungen innerhalb derselben Zusatzprobe bleiben für die Registerprüfung sichtbar.

Vor und nach dem Lauf müssen Arbeitsbaum und Commit zum festgehaltenen Ausgangsstand passen. Ein Fehler der Git-Abfrage stoppt den Lauf. Die Stichproben erkennen keine zwischenzeitlich geänderten und wiederhergestellten Dateien.

1. **Spielcode.** Den aktuellen Stand von `main` einarbeiten und den Spielcode committen. Dieser Commit ist der `code` des Laufs.
2. **Protokoll.** Im sauberen Arbeitsbaum `bash native/Tools/einzelnachweis.sh . <Name>-Linux.txt "<Beschreibung>"` ausführen. Das Skript prüft zuerst das [Abhängigkeitsregister](docs/Hofgarten/ABHAENGIGKEITEN.md), übersetzt frisch und schreibt den vollständigen Kernlauf, den vollständigen Clientlauf und alle Hilfeziele nach `docs/Weitental2/Tests31`. Einen vorhandenen Namen lehnt es ab. Das Protokoll allein committen, dieser Commit ist `results`.
3. **Prüfstand und Belege.** `python3 -B native/Tools/pruefstand_eintragen.py . <code> <results> <Name>-Linux.txt` verschiebt den bisherigen Lauf ins Archiv und trägt den neuen ein. In [register3d.py](native/Tools/register3d.py) unter `LOG` die Belegarten des Pakets auf das neue Protokoll stellen. Neue Belegarten kommen in `PROBE_TYPES` und `EVIDENCE`, neue Belege mit eindeutigem Schlüssel in die [Nachweise](docs/Hofgarten/Nachweise.psv).
4. **Texte.** In den [Prüfergebnissen](docs/Weitental2/TESTING.md) einen Abschnitt für den Lauf anlegen und den Absatz unter „Wo ist der aktuelle Prüflauf dokumentiert?“ auf ihn stellen. Der Abschnitt des Vorgängers nennt danach dessen Spielcode statt des aktuellen. Im [Projektstand](PROJECT_STATUS.md#welcher-stand-gilt) den Lauf anhängen und den Vorgänger mit seinem Spielcode nennen. Im [Prüfbericht](docs/Hofgarten/Pruefbericht.md) eine Zeile mit dem Link auf das Protokoll im `results`-Commit ergänzen. Bei einer Freigabe die [Spielerübersicht](SPIELUMFANG.md) aktualisieren. [Spieltipps](docs/Weitental2/SPIELTIPPS.md), [Prioritäten](ROADMAP.md) und [offene Risiken](TECHNICAL_DEBT.md) im selben Schritt pflegen.
5. **Prüfungen.** `git fetch origin --tags`, dann `python3 -B native/Tools/registry.py`, die Befehle unter [Register pflegen](#register-pflegen), `python3 -B native/Tools/dokulinks.py` und `python3 -B native/Tools/projektstand.py`. Auf einem Arbeitszweig bleibt nur der Hinweis, dass der Arbeitsstand von einem sauberen `main` abweicht.
6. **Integration.** Immer nur eine Änderung zur Zeit nach `main` zusammenführen. Bringt `main` inzwischen Spielcode eines anderen Pakets, `main` einarbeiten und ab Schritt 1 mit einem neuen Protokollnamen wiederholen. Reine Textänderungen aus `main` lassen den Lauf gültig. Bis zum nächsten Windows-Lauf bleibt die zuletzt veröffentlichte Versionsnummer bestehen. Kennzeichne im Projektstand die laufenden Arbeiten mit „In Entwicklung“. Halte die zugehörigen Bedienwege bis zur Freigabe im Entwicklungsabschnitt der Spieltipps getrennt.

### Prüft das Linux-Protokoll die Pflichtmeldungen des Pakets?

Der reguläre Linux-Lauf prüft nach `--tal-check` mit PowerShell die eindeutigen Pflichtmeldungen des [Pakettests](native/TalTests/Test-Weitental.ps1). Für ein bereits aufgezeichnetes vollständiges Protokoll genügt `pwsh -NoProfile -File native/TalTests/Test-Weitental.ps1 -Spielprotokoll PFAD`. Den zusätzlichen Hilfelauf getrennt halten. Die Prüfung startet kein Windows-Spiel. Für die Freigabe bleiben die Laufzeit aus dem Paket, das Laden des Referenzhofs und der Neustart unter Windows entscheidend.

Für eine vollständige Gegenprobe nach dem Ressourcenimport das Spiel mit `dotnet build native/Tal` bauen und unter Linux `python3 -B native/Tools/spieltest_probe.py "$GODOT"` starten. Die Probe wertet den Spielstart aus, öffnet denselben Testhof in einem zweiten Prozess und vergleicht Übergabe und Endbetrag. Für jede der sieben Meldungen muss die Auswertung bei Auslassung und Verdopplung scheitern.

## Licht und Pflaster im Schaugarten messen

Für Änderungen an Hofwegen, Beeten oder Licht den Godot-Client mit Bildausgabe starten. Der eigene Schaugarten-Auftrag führt diese Probe bei Änderungen an den im Workflow genannten Dateien in Pull Requests und bei manuellem Start aus. Auf Linux mit Xvfb und Software-OpenGL nach dem Build und Import so wiederholen.

```sh
LIBGL_ALWAYS_SOFTWARE=1 BLOOM_TAL_QA=$(mktemp -d) xvfb-run -a "$GODOT" --path native/Tal --display-driver x11 --rendering-method gl_compatibility --audio-driver Dummy --windowed --resolution 836x470 --disable-vsync --fixed-fps 60 -- --tal-bench --tal-weglicht --darstellung=5
```

- **GARTENLICHT** misst nach 16 Bildern im Schaugarten an Tag 74 um 07:38 Uhr die Helligkeit des Bildes sowie drei RGB-Bänder in der Bildmitte bei Ultra+.
- **WEGLICHT** vergleicht 451 Punkte über zwei Meter Pflaster bei 75 und 0 % Freilandfeuchte. Mindestens ein Messpunkt muss in einem Farbkanal um mehr als 8 von 255 abweichen. Die Probe ändert die Feuchte nur im isolierten Testhof.
- **WEGPROFIL** nennt die Zeichenaufrufe und Primitive der gesamten Nahansicht für jedes der sechs Profile. Für Aussagen über Bildzeit und Spielbarkeit auf einer Grafikkarte bleibt eine Messung auf dem Zielgerät erforderlich.
- **BLÜTENPROFIL** zählt je Profil Wurzeln insgesamt und im Kameraausschnitt sowie Zeichenaufrufe und Primitive. Für den Vergleich mit dem Vorgänger verwendet der Workflow die gleiche Messroutine mit `--tal-blueten`.

Mit `--headless --rendering-method forward_plus` und `-- --tal-bench --tal-regen` prüft die ergänzende Gartenprobe denselben Quellstand ohne Bildausgabe. Die Probe behält nur Zahlen. Die [Bildziele und Grenzen des Vergleichs](docs/Weitental2/MODERNISIERUNG.md#bildvergleich-und-himmelsnebel) gelten weiterhin.

## Formen und Mischkulturen gezielt prüfen

Mit `dotnet run --project native/TalTests -- --gartenform` im Projektordner die Form-, Mischkultur-, Schnitt- und Pinselproben ausführen. Für Bedienung und Darstellung zusätzlich die Gartenprobe oben starten. Das [Protokoll der drei Änderungen](docs/Weitental2/TESTING.md#blätter-beetformen-und-mischkulturen-unter-linux) trennt diese Messungen vom vollständigen Prüflauf.

## Prüfung auf GitHub

Der Workflow [Prüfung](.github/workflows/pruefung.yml) läuft bei jedem Pull Request nach `main`, nach jedem Merge und von Hand. Drei reguläre Aufträge laufen parallel.

- **Linux** prüft das [Abhängigkeitsregister](docs/Hofgarten/ABHAENGIGKEITEN.md), stellt beide NuGet-Paketmengen des Spiels im gesperrten Modus wieder her und bricht bei bekannten Schwachstellen ab mittlerer Schwere ab. Danach laufen die Befehle unter [Register pflegen](#register-pflegen), `dokulinks.py` und `projektstand.py`, der vollständige Kernlauf, die [Vergleiche mit früheren Spielständen und Messdaten](docs/Weitental2/TESTING.md#vergleich-mit-früheren-spielständen-und-messdaten) und die Clientproben ohne Bildausgabe mit allen Hilfezielen wie in `einzelnachweis.sh`.
- **Windows** holt Godot und die Exportvorlagen mit `native/Tools/godot_holen.py --vorlagen`, baut das Paket mit `Build-Weitental.ps1 -Gezielt`, prüft es mit `check_package.py --compare` und startet das entpackte Spiel mit `Spieltest.ps1` samt Altstand aus [Fixtures](native/TalTests/Fixtures). Nach einem Fehler zeigt der Lauf die Protokolle des Spielstarts.
- **Quellblick** prüft die lokale Zeilenansicht in Chromium. Die [Befehle für den lokalen Lauf](#quellblick-prüfen) prüfen auch die verwendeten npm-Pakete.

Auf `main` bricht jeder Befund von `projektstand.py` den Lauf ab, bis auf den fehlenden Tag einer Version, die auf `main` vorbereitet und noch nicht veröffentlicht ist. Er erscheint als Hinweis. Der Workflow schreibt nichts ins Repository, lädt nichts hoch und legt weder Tags noch Releases an.

**Windows-Prüfsummen auf main** · Bei einem Push prüft `python3 -B native/Tools/dokulinks.py --release` die letzte öffentliche Windows-Ausgabe. Solange der nächste Quell-Tag fehlt, gilt der im Prüfstand angegebene Vorgänger. Name, Größe und SHA-256 der ZIP müssen zum [Windows-Nachweis](docs/Weitental2/Freigaben/) im zugehörigen Tag passen. Beide direkten Downloadlinks, beide GitHub-Prüfsummen und der genaue Inhalt von `SHA256SUMS.txt` werden verglichen. Eine fehlende Datei oder eine Abweichung stoppt den Lauf. Bleibt das Netz nach drei Versuchen unerreichbar, erscheint eine Warnung. In diesem Fall den Befehl erneut ausführen. Nach der Veröffentlichung prüft `--download` zusätzlich den gesamten ZIP-Datenstrom.

**Grafikmessung** · Bei Pull Requests mit betroffenen Grafikdateien und bei manuellem Start misst ein eigener Auftrag den Schaugarten mit Software-OpenGL bei 836 × 470 Pixeln. Bei einer isolierten Pflanzenänderung misst ein zweiter Auftrag den vorherigen Stand mit derselben Messmethode. Beide prüfen das Licht und sechs Pflanzenprofile. Im aktuellen Garten kommen die Wegfeuchte und sechs Wegprofile hinzu. Die Messung dauert je nach Runner bis zu 90 Minuten. Erhalten bleiben Zahlen, keine Aufnahmen.

Vor dem Zusammenführen müssen alle einschlägigen Aufträge grün sein. Solange der Prüfstand nicht nach dem [Prüflauf nach einer Änderung am Spiel](#prüflauf-nach-einer-änderung-am-spiel) erneuert ist, meldet der Linux-Auftrag „Nachweise veraltet“. Die Läufe ersetzen weder das Protokoll im Repository noch den Start mit Grafikkarte oder die persönliche Abnahme. Ihre Protokolle stehen in GitHub Actions: `gh api repos/themakina/Bloom-Prosper/commits/<sha>/check-runs` nennt die Aufträge, `gh api repos/themakina/Bloom-Prosper/actions/jobs/<id>/logs` liefert das Protokoll.

### Quellblick prüfen

Die [lokale Zeilenansicht](docs/Entwicklung/Einstieg.md) dient der Arbeit am Quellcode. Die Prüfung kontrolliert Suche, Filter und verfügbare Lesehöhe bei 1420, 375 und 320 Pixeln Fensterbreite. Skriptfehler und Zugriffe außerhalb der lokalen Dateien führen zum Abbruch.

Starte im Projektordner mit Python und Node.js aus dem [Abhängigkeitsregister](docs/Hofgarten/ABHAENGIGKEITEN.md).

```bash
(
  set -e
  python3 -B native/Tools/quellblick.py
  cd native/Tools/Quellblick
  npm ci --ignore-scripts --no-audit --no-fund
  npm audit --audit-level=moderate
  npx playwright install --only-shell chromium
  node quellblick.mjs
)
```

Für einen eigenen lokalen Lauf mit vorhandenem Chromium kannst du `BLOOM_BROWSER` auf dessen ausführbare Datei setzen und den Installationsschritt für Chromium auslassen. In der Prüfpipeline gilt die durch Playwright festgelegte Version.

## Abhängigkeiten und Versionen ändern

Versionen von Engine, SDK, Paketen, Werkzeugen und Aktionen stehen im [Abhängigkeitsregister](docs/Hofgarten/Abhaengigkeiten.psv). Eine Version ändert sich dort und an allen Stellen, die die Zeile unter „Festlegungen im Repository“ nennt, im selben Commit. Danach `python3 -B native/Tools/abhaengigkeiten.py --schreiben` und `python3 -B native/Tools/abhaengigkeiten.py`, nach einem NuGet-Paketwechsel vorher `--sperrdateien`. Bei einem Playwright-Wechsel ändere die Version in `native/Tools/Quellblick/package.json`. Aktualisiere dort mit `npm install --ignore-scripts` die Sperrdatei `package-lock.json` und wiederhole die [Quellblick-Prüfung](#quellblick-prüfen). `--online` vergleicht mit den offiziellen Quellen. Dabei prüft es auch die Lizenzhinweise, die das Windows-Paket aus `native/Licenses` mitbringt: Bei einem Wechsel von Godot `COPYRIGHT.txt` und `LICENSE.txt` vom Tag der neuen Version übernehmen, bei einem Wechsel der .NET-Laufzeit `LICENSE.TXT` und `THIRD-PARTY-NOTICES.TXT` aus dem Laufzeitpaket `Microsoft.NETCore.App.Runtime.win-x64` derselben Version. Eine neue Abhängigkeit braucht einen belegten Nutzen und eine eigene Zeile, Vorabversionen sind ausgeschlossen. Bringt der Wechsel Spielcode mit, folgt ein eigener Prüflauf.

### Ergeben zwei .NET-Laufzeiten denselben Spielstand?

Setze unter Linux `DOTNET_ALT` und `DOTNET_NEU` auf die Installationsverzeichnisse mit der jeweiligen ausführbaren Datei `dotnet`. Für den Bau muss das zum Projekt passende SDK im Suchpfad stehen. Das Werkzeug vergleicht alle gefundenen stabilen Laufzeiten ab .NET 8 und verlangt mindestens zwei verschiedene Versionen. Für zwei Patches der Zielversion läuft dieselbe Projekt-DLL im Wechsel auf beiden.

```bash
python3 -B native/Tools/laufzeitvergleich.py --dotnet "$DOTNET_ALT" --dotnet "$DOTNET_NEU" --commit HEAD --jahre 50 --wiederholungen 3
```

Ist eine angegebene Laufzeit älter als das Projektziel, prüft das Werkzeug automatisch die Fassung für net8.0 mit C# 12 auf allen Laufzeiten und zusätzlich die Projektfassung auf dem neuesten vorhandenen Patch der Zielversion. Dafür muss diese Hauptversion installiert sein. Mit `--net8` lässt sich der [historische Vergleich](docs/Weitental2/MODERNISIERUNG.md#gleichlauf-über-net-versionen) auch auf zwei neueren Laufzeiten anfordern. Für eine kurze Probe mit einem kompatiblen lokalen Stand gilt etwa

```bash
python3 -B native/Tools/laufzeitvergleich.py --dotnet "$DOTNET_ALT" --dotnet "$DOTNET_NEU" --commit a71a50e4 --net8 --jahre 5 --wiederholungen 1
```

Der Vergleich nennt Rechenzeit und Spitzenspeicher. Exit 0 bedeutet identische unkomprimierte Spielstände, Exit 1 eine Abweichung. Unterschiede der komprimierten Datei allein sind zulässig. Exit 2 meldet einen ungültigen Aufruf oder eine fehlgeschlagene Prüfung, etwa wenn neuere APIs unter net8.0 fehlen. In diesem Fall gibt es keine Ersatzmessung.

## Unbegleiteter Einstieg und Windows-Vergleich

**Offene Proben vor Änderungen.** Für beide Reihen das [Windows-Paket](BUILD_WINDOWS.md) aus einem sauberen Stand von `d5740e75e1e45450bb2878015dd847733b712a8d6c1314ff575c1eb24d30e82a` prüfen. Quellstand und SHA256 der ZIP-Datei festhalten. Ein späterer Stand erhält eigene Zeilen. Fehlt der Ausgangsstand, bleibt der Vorhervergleich offen. Nur anonyme Notizen und technische Messdaten, keine Medien oder persönlichen Spielstände weitergeben.

### B1 · Fünf einzelne Einstiege

BP-136.07, BP-136.09 und BP-118.01. Jeweils eine neue Person beginnt allein auf einem freien Platz mit den gleichen Voreinstellungen. Nur „Verdiene Geld mit etwas, das du selbst angebaut hast.“ vorgeben. Die eingebaute Hilfe ist erlaubt. Keine Hinweise zum Weg geben. Beim ersten bedienbaren Startmenü die Zeit starten. Erst die bestätigte Gutschrift für die eigene Ernte beendet die Messung. Anschließend die freiwillige nächste Handlung abwarten. Bei Abbruch Dauer und letzten erreichbaren Schritt festhalten, ohne eine Verkaufszeit einzutragen.

| Probe | Hof, Startwert, Spieltag und Startwahl | Erste Hürde, falsches Ziel, genutzte Hilfe und Rückfrage | Erwartung, Beobachtung und Einordnung | Gutschrift, Dauer oder Abbruch | Nächste Absicht und Handlung |
|---|---|---|---|---|---|
| 1 | | | | | |
| 2 | | | | | |
| 3 | | | | | |
| 4 | | | | | |
| 5 | | | | | |

Fehlbedienung, unklare Regel und technischen Fehler auseinanderhalten. Bei ungeklärtem Grund die Beobachtung stehen lassen. Dieselbe Hürde bei mindestens zwei Personen zuerst nachstellen und beheben. Für die spätere unabhängige Abnahme andere Personen vorsehen. [Automatische Klickfolgen](native/Tal/StartChecks.cs) und `Spieltest.ps1` separat ausweisen.

### F3 · Bildzeiten und Eingabe

BP-117.02, BP-117.06 und BP-133.01. Auf dem Legion 5 mit RTX 3060 Laptop unter Windows bei 1920 × 1080 beginnen. Gerät, Treiber, Stromprofil, Spielprofil, Renderer, VSync und Modellbetrieb je Reihe festhalten. Andere Geräte getrennt auswerten. Vorher und nachher dieselben lokalen Prüfhöfe, Startwerte, Spieltage, Wetterlagen und Kamerapositionen verwenden. Pro Vergleich nur eine Einstellung ändern.

1. **Feste Ansichten.** Im Paket `./Bildvergleich.ps1 -Profile Mittel` zum Aufwärmen ausführen. Die sechs lokalen Referenzdateien aus dem Profilordner aufbewahren. Für Wiederholungen in einer eigenen PowerShell-Sitzung `$env:BLOOM_TAL_REFERENCE` auf diesen Ordner mit den sechs `.bloomtal`-Dateien setzen. Den gleichen Aufruf dreimal ausführen. Vor dem Vergleich je Szene Startprüfsumme, Kamerapose und Einstellungen auch zwischen den Messordnern prüfen. Das [Messprogramm](native/Tal/VisualBenchmark.cs) nutzt ohne Referenz den Starthof für Start und einen aufgebauten Hof für Garten, Ufer, Abend, Dorf und Region. Es misst nach sechs Aufwärmbildern 100 Bilder bei fester Kamera. Der Tiefwert beruht hier auf einem einzigen Bild.
2. **Bewegte Kamera.** Auf kleinem Hof und Lastspielstand für jeden der sechs Orte Startpunkt, Richtung, Zoom, Dauer und Rückweg vorab festlegen. Pro Strecke einmal aufwärmen, dann dreimal vom gleichen gespeicherten Zustand aus fahren. Mit geschlossenem Menü den [Monitor](docs/Weitental2/GRAFIK.md#reproduzierbarer-vergleich) vor jeder Fahrt über F3 frisch starten und unmittelbar nach der Fahrt über F7 exportieren. Das Fenster fasst 600 Bildzeiten. Längere Fahrten vorab in kürzere Messabschnitte teilen. Beim Rückwechsel jeweils denselben Fokus- und Bedienweg wiederholen. Hänger, verlorene Eingaben und Doppelaktionen getrennt von den Bildzeiten festhalten.
3. **Auswertung.** Pro Stand, Gerät, Hof und Strecke die drei Durchschnittsraten sortieren und den mittleren Wert melden. Ziele sind 60 FPS im Normalbetrieb und 30 FPS unter Last. Je Lauf die mittlere Bildzeit, den Tiefwert des langsamsten Prozents ab 100 Bildern, die längste Bildzeit und den Prozessspeicher notieren. Fehlende GPU- oder VRAM-Werte offenlassen. Bei einem Hänger den Abschnitt einzeln wiederholen und nur eine nachgewiesene Ursache benennen.

| Stand und Gerät | Hof, Ort und Messart | Profil und Renderer | FPS je Lauf und Median | Bildzeiten, Tiefwert und Speicher je Lauf | Rückwechsel, Eingabe und offene Ursache |
|---|---|---|---|---|---|
| | | | | | |

## Spielbare Freigabe

[Entwicklungsstandard](DEVELOPMENT_STANDARDS.md) befolgen. Betroffene Mechaniken, Altspielstände und Rückwege prüfen. Den [Windows-Export und die Paketprüfung](BUILD_WINDOWS.md) aus einem sauberen Checkout ausführen. Bericht und Prüfsumme beim zugehörigen Release hinterlegen. Linux-Tests, Paketinhalt, native Windows-Ausführung, Hardwaremessungen und persönliche Spielabnahme getrennt bewerten.

Die historische Prüfkette für `hofgarten` setzt den alten SHA-1-Verlauf voraus. [Archiv und Wiederaufnahme](BESTANDSSCHUTZ.md)

[Frühere Fassung im Archiv](https://github.com/themakina/Bloom-Prosper/blob/35a8d9848af2b0c293346ce62046e2ed3c89d78fda5868a9af235619848ed432/Historie/Dokumentation/TESTING.md)
