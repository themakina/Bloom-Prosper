"""Prüft die gemeinsamen Spielproben unter Linux. Der Windows-Paketlauf bleibt separat."""
from collections import Counter  # ↳ Unterscheidet einzelne Wiederholungen von Dubletten im selben Lauf.
import argparse  # ↳ Vorhandenes Protokoll oder echten Linux-Client wählen.
import os  # ↳ Nur dem Testprozess ein eigenes Hofverzeichnis geben.
from pathlib import Path  # ↳ Pfade unabhängig vom Aufrufort bestimmen.
import shutil  # ↳ Den Paketprüfer für echte Abbruchproben isoliert kopieren.
import subprocess  # ↳ Prozesse mit Zeitgrenze starten.
import sys  # ↳ Die Linux-Vorprüfung klar vom Paketlauf abgrenzen.
import tempfile  # ↳ Probedaten nach dem Lauf entfernen.

ROOT = Path(__file__).resolve().parents[2]  # ↳ Projektwurzel dieses Arbeitsbaums.
RUNNER = ROOT / 'native/TalTests/Test-Weitental.ps1'  # ↳ Die verbindlichen Spielproben stehen ausschließlich hier.


def check(ok, message):  # ↳ Auch mit optimiertem Python müssen Fehlfälle abbrechen.
    if not ok:  # ↳ Bei widersprüchlichem Ergebnis die betreffende Probe melden.
        raise RuntimeError(message)  # ↳ Kein falscher Erfolg bei Prozess- oder Protokollfehlern.


def run(path, option='-Spielprotokoll'):  # ↳ Denselben Einstieg wie im vollständigen Linux-Nachweis verwenden.
    return subprocess.run(['pwsh', '-NoLogo', '-NoProfile', '-File', str(RUNNER), option, str(path)],  # ↳ Keine Paketlaufzeit vortäuschen.
                          env=dict(os.environ, NO_COLOR='1'), timeout=30, capture_output=True, encoding='utf-8')  # ↳ Fehler und Erfolg getrennt aufzeichnen.


def verify(log, folder):  # ↳ Ein vorhandenes Protokoll nur lesen und Änderungen in separaten Kopien prüfen.
    result = run(log)  # ↳ Das echte Protokoll muss zuerst unverändert bestehen.
    check(result.returncode == 0, result.stderr)  # ↳ Fehlende Pflichtmarker sofort melden.
    count, sep, names = result.stdout.strip().partition(' Spielproben bestätigt · ')  # ↳ Die vom PowerShell-Skript tatsächlich geprüften Namen übernehmen.
    required = names.split(', ')  # ↳ Keine zweite Liste und keine feste Anzahl pflegen.
    check(sep and count.isdecimal() and int(count) == len(set(required)) == len(required) and all(required), 'Unklare Bestätigung der Spielproben')  # ↳ Doppelte Vorgaben im Skript ebenfalls erkennen.
    lines = log.read_text(encoding='utf-8-sig').splitlines()  # ↳ Ausschließlich echte Meldungen als Grundlage verwenden.
    copy = folder / 'Gegenprobe mit Leerzeichen.log'  # ↳ Den Originalnachweis niemals überschreiben.

    def reject(changed, reason):  # ↳ Auch ein Abbruch aus falschem Grund ist ein fehlgeschlagener Test.
        copy.write_text('\n'.join(changed) + '\n', encoding='utf-8')  # ↳ Jede Mutation geht vom unveränderten Lauf aus.
        p = run(copy)  # ↳ Keine Marker selbst für gültig erklären.
        check(p.returncode != 0 and reason in p.stderr and not p.stdout.strip(), reason + ' unerwartet · ' + p.stdout + p.stderr)  # ↳ Bei Ablehnung darf keine Erfolgsmeldung erscheinen.

    for name in required:  # ↳ Jede Pflichtprobe einmal auslassen und einmal verdoppeln.
        index, = (i for i, line in enumerate(lines) if line.startswith(f'OK {name} · '))  # ↳ Ähnliche Präfixe bewusst stehen lassen.
        reason = f'Spielprobe {name} fehlt oder ist doppelt. Treffer '  # ↳ Die korrekte Meldung und Trefferzahl verlangen.
        reject(lines[:index] + lines[index + 1:], reason + '0')  # ↳ Die übrigen Marker müssen allein unzureichend sein.
        reject(lines + [lines[index]], reason + '2')  # ↳ Auch eine zusätzliche Meldung nach dem Abschluss ist ein Fehler.
    end, = (line for line in lines if line.startswith('OK WEITENTAL'))  # ↳ Nur den tatsächlichen Abschluss wiederverwenden.
    reject([line for line in lines if line != end], 'Genau eine passende Abschlussmeldung')  # ↳ Einen abgebrochenen Lauf erkennen.
    reject(lines + [end], 'Genau eine passende Abschlussmeldung')  # ↳ Doppelte Schlusszeile erkennen.
    reject(lines + ['   SCRIPT ERROR: Gegenprobe'], 'Fehler im Protokoll')  # ↳ Auch nach dem Abschluss aufgetretene Fehler erkennen.
    return result.stdout.strip(), len(required) * 2, end  # ↳ Erfolg erst nach sämtlichen Prüfungen des gewählten Modus melden.


def supplemental(regular, additional):
    """Erhalte die komplette Ausgabe. Markiere nur Wiederholungen aus einem früheren Lauf."""
    previous = [line for line in regular if line.startswith('OK ')]  # ↳ Zählt ausschließlich die unmarkierten Originale.
    groups = Counter(line.partition(' · ')[0] for line in previous)  # ↳ Dieselbe Messung kann etwa für mehrere Kulturen vorliegen.

    def marker(line):  # ↳ Bei mehrfacher Kennung gehört die Variante zum Vergleich.
        name, sep, detail = line.partition(' · ')  # ↳ Trennt etwa BEETDECKUNG von der geprüften Kultur.
        return name + sep + detail.partition(' · ')[0] if groups[name] > 1 else name  # ↳ Einzelmeldungen behalten ihre bisherige Kennung.

    names = {marker(line) for line in previous}  # ↳ Die Hauptprobe bleibt unverändert.
    counts = Counter(marker(line) for line in additional if line.startswith('OK '))  # ↳ Zählt im Zusatzlauf unabhängig vom bisherigen Protokoll.
    check(counts, 'Zusatzlauf ohne Erfolgsmeldung')  # ↳ Verwirft Zusatzläufe ohne Bestätigung.
    names.difference_update(key for key, count in counts.items() if count > 1)  # ↳ Mehrfach gemeldete Kennungen bleiben für die Registerprüfung sichtbar.
    check(not any(line.lstrip().startswith(('ERROR', 'SCRIPT ERROR', 'FEHLER', 'Unhandled exception')) for line in additional),
          'Fehler im Zusatzlauf')
    return [('Wiederholung · ' if line.startswith('OK ') and marker(line) in names else '') + line
            for line in additional]


def supplemental_checks():
    primary = ['OK GARTEN · 2 Beete', 'OK HOF · fertig']
    extra = ['Aufruf', 'OK GARTEN · 3 Beete', 'OK GARTEN 3D · sichtbar', 'OK NEU · a', 'OK NEU · b']
    check(supplemental(primary, extra) == ['Aufruf', 'Wiederholung · OK GARTEN · 3 Beete', *extra[2:]],
          'Wiederholung, ähnliche Meldung oder Dublette innerhalb eines Laufs falsch zugeordnet')
    repeated = ['OK GARTEN · links', 'OK GARTEN · rechts']  # ↳ Beide Meldungen haben auch im Hauptlauf einen gleichnamigen Vorgänger.
    check(supplemental(primary, repeated) == repeated, 'Dublette aus einem Zusatzlauf verdeckt')  # ↳ Schließt eine fälschliche Einzelbestätigung aus.
    crops = ['OK BEETDECKUNG · tomato · 16', 'OK BEETDECKUNG · lettuce · 64']  # ↳ Zwei echte Varianten dürfen getrennt wiederkehren.
    check(supplemental(crops, crops) == ['Wiederholung · ' + line for line in crops], 'Varianten als Dublette gewertet')  # ↳ Ordnet jede Kultur einzeln zu.
    duplicate = [crops[0], crops[0]]  # ↳ Dieselbe Kultur wurde versehentlich zweimal geprüft.
    check(supplemental(crops, duplicate) == duplicate, 'Doppelte Kultur verdeckt')  # ↳ Eine fehlende Variante darf den Fehler nicht ausgleichen.
    for bad in (['Nur Aufruf'], ['OK GARTEN · 4 Beete', '  SCRIPT ERROR: Gegenprobe']):
        try:
            supplemental(primary, bad)
        except RuntimeError:
            continue
        raise RuntimeError('Ungültiger Zusatzlauf akzeptiert')


def require_save(path):  # ↳ Nur eine wirklich gespeicherte Datei darf für die Wiederaufnahme zählen.
    check(path.is_file() and not path.is_symlink() and path.stat().st_size > 0, 'Der Spielstand unterwegs fehlt')  # ↳ Keine künstliche Ersatzdatei anlegen.


def negative_cases(folder, closing):  # ↳ Fehlende Spielstände und echte Fehlerwege des unveränderten Paketprüfers abdecken.
    missing = folder / 'fehlend.bloomtal'  # ↳ Die tatsächliche Ladedatei bleibt unangetastet.
    for empty in (False, True):  # ↳ Sowohl fehlende als auch leere Dateien zurückweisen.
        if empty:  # ↳ Erst im zweiten Durchgang eine leere Datei vorlegen.
            missing.touch()  # ↳ Kein gültiger Spielstand und keine Kopie eines Spielers.
        try:  # ↳ Dieselbe Prüfung wie beim echten Neustart verwenden.
            require_save(missing)  # ↳ Beide Fälle müssen scheitern.
        except RuntimeError as error:  # ↳ Nur die erwartete Ablehnung zählt.
            check(str(error) == 'Der Spielstand unterwegs fehlt', str(error))  # ↳ Unerwartete Ablehnungen weitergeben.
        else:  # ↳ Ein akzeptierter leerer oder fehlender Spielstand ist ein Fehler.
            raise RuntimeError('Ungültiger Spielstand angenommen')  # ↳ Keine Erfolgsmeldung ausgeben.

    tool = folder / 'Spieltest.ps1'  # ↳ Das echte Skript außerhalb des Projektbaums testen.
    shutil.copyfile(RUNNER, tool)  # ↳ Keine Paketprüfung abschalten oder verändern.
    adapter = folder / 'BloomAndProsper.exe'  # ↳ Dieser Prozess dient ausschließlich negativen Fällen.
    adapter.write_text(ADAPTER, encoding='utf-8')  # ↳ Ohne simulierte Laufzeitbestätigung.
    adapter.chmod(0o700)  # ↳ Nur für die aktuelle Person ausführen.
    for mode, expected in [('runtime', 'Paketlaufzeit nicht bestätigt'), ('error', 'Fehler im Protokoll'), ('timeout', 'abgebrochen')]:  # ↳ Jede Ablehnung muss den richtigen Grund haben.
        env = dict(os.environ, PROBE_CASE=mode, PROBE_END=closing, TMPDIR=str(folder), NO_COLOR='1')  # ↳ Nur der Testprozess erhält diese Umgebung.
        p = subprocess.run(['pwsh', '-NoLogo', '-NoProfile', '-File', str(tool), '-TimeoutSeconds', '2'],  # ↳ Den echten Prozesswächter mit kurzer Wartezeit aufrufen.
                           env=env, cwd=folder, timeout=30, capture_output=True, encoding='utf-8')  # ↳ Keine unbeschränkte Wartezeit.
        check(p.returncode != 0 and expected in p.stderr, mode + ' · ' + p.stdout + p.stderr)  # ↳ Versehentliche Paketfreigabe verhindern.
    pid = int((folder / 'child.pid').read_text())  # ↳ Die Prozessnummer des tatsächlich gestarteten Kindes lesen.
    check(not Path(f'/proc/{pid}').exists(), 'Kindprozess nach Zeitüberschreitung noch vorhanden')  # ↳ Ein Abbruch allein ist unzureichend.


ADAPTER = r"""#!/bin/sh
set -eu
if [ "$PROBE_CASE" = timeout ]; then
    echo "$$" > child.pid
    exec /bin/sleep 45
fi
test "$1" = --log-file
printf '%s\n' "$PROBE_END" > "$2"
if [ "$PROBE_CASE" = error ]; then
    echo 'ERROR: Gegenprobe' >&2
fi
"""


def check_restart(restart):  # ↳ Nur echte oder aufgezeichnete Neustartmeldungen als Grundlage verwenden.
    result = run(restart, '-Neustartprotokoll')  # ↳ Betrag und Fehlerausgabe nach den Paketregeln prüfen.
    check(result.returncode == 0, result.stderr)  # ↳ Keine eigene Liste zulässiger Abschlussmeldungen führen.
    closing = result.stdout.strip().replace('43,26', '43.26')  # ↳ Den tatsächlichen Neustart als Grundlage der Gegenproben verwenden.
    for amount in ('43,26', '43.25', '43'):  # ↳ Komma zulassen, falschen Cent und alte Ganzzahl ablehnen.
        restart.write_text(closing.replace('43.26', amount) + '\n', encoding='utf-8')  # ↳ Nur den Betrag in der temporären Kopie verändern.
        p = run(restart, '-Neustartprotokoll')  # ↳ Die gemeinsame Prüfung auch für abweichende Beträge anwenden.
        check(p.returncode == 0 if amount == '43,26' else p.returncode != 0 and 'Unerwartete Abschlussmeldung' in p.stderr, 'Neustart mit ' + amount)  # ↳ Falsche Ablehnungsgründe nicht als Erfolg werten.
    for changed, reason in [(closing + '\n' + closing, 'Genau eine passende Abschlussmeldung'), (closing + '\nERROR: Gegenprobe', 'Fehler im Protokoll')]:  # ↳ Keine Doppelübergabe und keine nachträgliche Fehlermeldung zulassen.
        restart.write_text(changed + '\n', encoding='utf-8')  # ↳ Nur die temporäre Aufzeichnung ändern.
        p = run(restart, '-Neustartprotokoll')  # ↳ Dieselben Prüfungen wie beim realen Neustart verlangen.
        check(p.returncode != 0 and reason in p.stderr, reason)  # ↳ Ablehnungsgrund belegen.
    return closing  # ↳ Bestätigte Neustartmeldung zurückgeben.


def play(engine, folder):  # ↳ Den echten Linux-Client ohne Paketargumente zweimal starten.
    def stage(*args):  # ↳ Beide Prozesse teilen ausschließlich das temporäre Testverzeichnis.
        p = subprocess.run([str(engine), '--headless', '--path', str(ROOT / 'native/Tal'), '--fixed-fps', '60', '--', '--tal-check', *args],  # ↳ Reguläre Clientprobe oder Wiederaufnahme.
                           env=dict(os.environ, BLOOM_TAL_QA=str(folder)), timeout=900, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, encoding='utf-8')  # ↳ Fehlerstrom im Protokoll behalten.
        check(p.returncode == 0, p.stdout[-1500:])  # ↳ Fehlercode auch bei vollständigen Markern beachten.
        return p.stdout  # ↳ Den vollständigen Text ohne Filter prüfen.

    first = folder / 'Spielbeginn.log'  # ↳ Das reguläre Protokoll getrennt vom Neustart halten.
    first.write_text(stage(), encoding='utf-8')  # ↳ Den echten Spielbeginn protokollieren.
    save = folder / 'isolated/Tal-3.bloomtal'  # ↳ Exakt den vom ersten Start erzeugten Speicherplatz verlangen.
    require_save(save)  # ↳ Ohne diese Datei keine Wiederaufnahme und keine Erfolgsmeldung.
    summary = verify(first, folder)  # ↳ Die Pflichtmarker und alle Gegenproben durchführen.
    restart = folder / 'Neustart.log'  # ↳ Den zweiten Prozess getrennt aufzeichnen.
    restart.write_text(stage('--resume'), encoding='utf-8')  # ↳ Den echten Spielstand fortsetzen.
    return summary, check_restart(restart)  # ↳ Beide echten Läufe müssen bestehen.


if __name__ == '__main__':  # ↳ Bestehende Logdatei oder echten Godot-Lauf wählen.
    parser = argparse.ArgumentParser(description=__doc__)  # ↳ Den Unterschied zur Paketprüfung erklären.
    source = parser.add_mutually_exclusive_group(required=True)  # ↳ Genau eine Datenquelle zulassen.
    source.add_argument('godot', type=Path, nargs='?')  # ↳ Bisherigen Aufruf mit dem Linux-Programm erhalten.
    source.add_argument('--protokoll', type=Path)  # ↳ Bereits aufgezeichnete Spielproben ohne Neubau prüfen.
    source.add_argument('--zusatzlauf', nargs=2, type=Path, metavar=('BISHER', 'ZUSATZ'))  # ↳ Ergänzt das unveränderte Vollprotokoll nach der Pflichtprüfung.
    args = parser.parse_args()
    supplemental_checks()
    if args.zusatzlauf:
        data = [path.read_text(encoding='utf-8-sig').splitlines() for path in args.zusatzlauf]
        print(*supplemental(*data), sep='\n')
        sys.exit(0)  # ↳ Nur gültige Aufrufvarianten ausführen.
    check(sys.platform.startswith('linux'), 'Unter Windows Spieltest.ps1 neben der EXE ausführen.')  # ↳ Die echte Paketprüfung bleibt verbindlich.
    with tempfile.TemporaryDirectory(prefix='Hof Probe ') as temp:  # ↳ Keine gespeicherten Höfe des Spielers verwenden.
        if args.protokoll:  # ↳ Gegenproben auf Basis vorhandener Nachweise.
            summary = verify(args.protokoll.resolve(strict=True), Path(temp))  # ↳ Nur die abgeleiteten Kopien verändern.
            mode = 'Nur Protokoll, kein Spielstart oder Laden'  # ↳ Dies ist kein Nachweis einer tatsächlichen Wiederaufnahme.
        else:  # ↳ Eine echte Doppelprobe mit dem installierten Linux-Client.
            summary, mode = play(args.godot.resolve(strict=True), Path(temp))  # ↳ Der Neustart muss auf den gespeicherten Hof zugreifen.
        names, count, end = summary  # ↳ Den Umfang aus dem Prüfergebnis ableiten.
        negative_cases(Path(temp), end)  # ↳ Den Paketprüfer ausschließlich mit zwingend abzulehnenden Eingaben starten.
        print(names)  # ↳ Erst jetzt alle Pflichtmarker bestätigen.
        print(f'OK Linux · {count} fehlende oder doppelte Pflichtmarker, zwei Abschlussfehler und eine Fehlerzeile abgewiesen')  # ↳ Die tatsächlich geprüfte Zahl ausgeben.
        print(f'OK Linux · fehlende und leere Datei, fehlende Paketlaufzeit, Fehlerstrom und Zeitgrenze mit beendetem Kindprozess · {mode} · Windows-Paketlauf separat')  # ↳ Den Nachweis auf die gewählte Prüfung begrenzen.
