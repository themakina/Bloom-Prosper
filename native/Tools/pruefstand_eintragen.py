"""Trägt einen neuen Linux-Prüflauf in docs/Hofgarten/Pruefstand.json ein.

Aufruf: python3 -B native/Tools/pruefstand_eintragen.py <repo> <code> <results> <Name-Linux.txt>

Der bisherige aktuelle Lauf (platform, code, results, supplement, bei Bedarf parallel) wandert ans Ende von
"archives", oben stehen danach platform "Linux", code, results und supplement mit genau dem neuen Protokoll.
code ist der geprüfte Commit, results der Commit, der nur das neue Protokoll hinzufügt (siehe einzelnachweis.sh).
Ergänzende Proben stehen immer als Dateiname im supplement, nie als Pfad: projektstand.py setzt den Ordner
docs/Weitental2/Tests31 selbst davor. Ein versehentlich eingetragener Pfad wird hier auf den Dateinamen gekürzt.
Die Datei wird mit json.dumps(indent=2, ensure_ascii=False) geschrieben, das trifft ihr Format bytegenau.
"""  # ↳ Ergänzt den aktuellen Ausdruck um """
import json  # ↳ Bindet json ein.
import sys  # ↳ Bindet sys ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.

repo, code, results, log = sys.argv[1:5]  # ↳ Ergänzt den aktuellen Ausdruck um repo, code, results, log =…
if not log.endswith('-Linux.txt') or '/' in log:  # ↳ Prüft die Bedingung not log.endswith('-Linux.txt') or '/' in log
    sys.exit('Den Protokollnamen mit Endung und ohne Ordner angeben, etwa Ursachen-Linux.txt')  # ↳ Ruft sys.exit auf.
path = Path(repo) / 'docs/Hofgarten/Pruefstand.json'  # ↳ Setzt path auf Path(repo) /…
raw = path.read_text(encoding='utf-8')  # ↳ Setzt raw auf path.read_text(encoding='utf-8')
stand = json.loads(raw)  # ↳ Setzt stand auf json.loads(raw)
previous = {k: stand[k] for k in ('platform', 'code', 'results', 'supplement')}  # ↳ Setzt previous auf {k: stand[k] for k in…
if 'parallel' in stand:  # ↳ Prüft die Bedingung 'parallel' in stand
    previous['parallel'] = stand.pop('parallel')  # ↳ Setzt previous['parallel'] auf stand.pop('parallel')
assert previous['code'] != code and log not in previous['supplement'], 'Dieser Lauf ist schon eingetragen'  # ↳ Prüft die Voraussetzung previous['code'] != code and log not in…
assert all(log not in run['supplement'] for run in stand['archives']), 'Das Protokoll gehört schon zu einem Lauf'  # ↳ Prüft die Voraussetzung log not in run['supplement'] for run in…
stand['archives'].append(previous)  # ↳ Ergänzt den aktuellen Ausdruck um stand['archives'].append(previous)
stand.update(platform='Linux', code=code, results=results, supplement=[log])  # ↳ Ruft stand.update auf.
for run in [*stand['archives'], stand]:  # ↳ Steuert die Schleife mit run in [*stand['archives'], stand]
    run['supplement'] = [name.rsplit('/', 1)[-1] for name in run.get('supplement', [])]  # ↳ Setzt run['supplement'] auf [name.rsplit('/', 1)[-1] for name…
text = json.dumps(stand, ensure_ascii=False, indent=2) + ('\n' if raw.endswith('\n') else '')  # ↳ Setzt text auf json.dumps(stand…
path.write_text(text, encoding='utf-8')  # ↳ Ruft path.write_text auf.
print('aktuell', code[:12], results[:12], log, '· Archive', len(stand['archives']))  # ↳ Gibt 'aktuell', code[:12], results[:12], log, '·… aus.
