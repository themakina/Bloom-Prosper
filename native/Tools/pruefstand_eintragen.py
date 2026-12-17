"""Trägt einen neuen Linux-Prüflauf in docs/Hofgarten/Pruefstand.json ein.

Aufruf: python3 -B native/Tools/pruefstand_eintragen.py <repo> <code> <results> <Name-Linux.txt>

Der bisherige aktuelle Lauf (platform, code, results, supplement, bei Bedarf parallel) wandert ans Ende von
"archives", oben stehen danach platform "Linux", code, results und supplement mit genau dem neuen Protokoll.
code ist der geprüfte Commit, results der Commit, der nur das neue Protokoll hinzufügt (siehe einzelnachweis.sh).
Ergänzende Proben stehen immer als Dateiname im supplement, nie als Pfad: projektstand.py setzt den Ordner
docs/Weitental2/Tests31 selbst davor. Ein versehentlich eingetragener Pfad wird hier auf den Dateinamen gekürzt.
Die Datei wird mit json.dumps(indent=2, ensure_ascii=False) geschrieben, das trifft ihr Format bytegenau.
"""
import json
import sys
from pathlib import Path

repo, code, results, log = sys.argv[1:5]
if not log.endswith('-Linux.txt') or '/' in log:
    sys.exit('Den Protokollnamen mit Endung und ohne Ordner angeben, etwa Ursachen-Linux.txt')
path = Path(repo) / 'docs/Hofgarten/Pruefstand.json'
raw = path.read_text(encoding='utf-8')
stand = json.loads(raw)
previous = {k: stand[k] for k in ('platform', 'code', 'results', 'supplement')}
if 'parallel' in stand:
    previous['parallel'] = stand.pop('parallel')
assert previous['code'] != code and log not in previous['supplement'], 'Dieser Lauf ist schon eingetragen'
assert all(log not in run['supplement'] for run in stand['archives']), 'Das Protokoll gehört schon zu einem Lauf'
stand['archives'].append(previous)
stand.update(platform='Linux', code=code, results=results, supplement=[log])
for run in [*stand['archives'], stand]:
    run['supplement'] = [name.rsplit('/', 1)[-1] for name in run.get('supplement', [])]
text = json.dumps(stand, ensure_ascii=False, indent=2) + ('\n' if raw.endswith('\n') else '')
path.write_text(text, encoding='utf-8')
print('aktuell', code[:12], results[:12], log, '· Archive', len(stand['archives']))
