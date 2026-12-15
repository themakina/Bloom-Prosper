"""Prüft das unveränderte PowerShell-Skript unter Linux. Keine Windows-Abnahme."""
import argparse
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile

ROOT = Path(__file__).resolve().parents[2]
CLIENT = ROOT / "native/Tal"
RUNNER = ROOT / "native/TalTests/Test-Weitental.ps1"

# The child is either the real Linux Godot process or a controlled emitter.
# Only recorded messages are replayed. Malformed messages must be rejected.
ADAPTER = r'''#!/usr/bin/env python3
from pathlib import Path
import sys, os, time
args=sys.argv[1:]
log=Path(args[args.index('--log-file')+1])
mode=os.environ['PROBE_CASE']
resume='--resume' in args
assert log.parent==Path(os.environ['BLOOM_TAL_QA'])
assert '--headless' in args and '--tal-check' in args and '--fixed-fps' in args
if mode=='client':
    os.execl(os.environ['PROBE_GAME'],os.environ['PROBE_GAME'],'--path',os.environ['PROBE_PROJECT'],*args)
elif mode=='timeout':
    Path('child.pid').write_text(str(os.getpid()))
    time.sleep(45)
    sys.exit(2)
elif not resume:
    save=log.parent/'isolated/Tal-3.bloomtal'
    save.parent.mkdir()
    if mode!='missing':save.write_bytes(b'fixture')
    markers=Path('start.log').read_text()
    if mode=='skip':markers=markers.replace('OK ABSATZWEGE · ','AUSGELASSEN · ')
    log.write_text(markers)
else:
    marker=Path('finish.log').read_text().replace('43,26','43.26')
    assert '43.26 €' in marker
    if mode=='comma':marker=marker.replace('43.26','43,26')
    if mode=='wrong':marker=marker.replace('43.26','43.25')
    if mode=='old':marker=marker.replace('43.26','43')
    if mode=='error':print('ERROR: Testfall',file=sys.stderr)
    if mode=='twice':marker+=marker
    log.write_text(marker)
'''


def check(ok, message):
    if not ok:
        raise RuntimeError(message)


def verify(engine):
    if not sys.platform.startswith('linux'):
        raise RuntimeError('Für die Linux-Probe ist Linux erforderlich. Unter Windows Spieltest.ps1 neben der EXE ausführen.')
    with tempfile.TemporaryDirectory(prefix='Hof Probe ') as temp:
        folder=Path(temp)
        tool=folder/'Spieltest.ps1'
        shutil.copyfile(RUNNER,tool)
        adapter=folder/'BloomAndProsper.exe'
        adapter.write_text(ADAPTER, encoding='utf-8')
        adapter.chmod(0o700)
        def case(name, should_work=False, expected=''):
            seconds=2 if name=='timeout' else 180
            env=dict(os.environ,PROBE_CASE=name,PROBE_GAME=str(engine),PROBE_PROJECT=str(CLIENT),
                     TMPDIR=temp,NO_COLOR='1',PYTHONUTF8='1')
            p=subprocess.run(['pwsh','-NoLogo','-NoProfile','-File',str(tool),'-TimeoutSeconds',str(seconds)],
                             env=env,cwd=folder,timeout=seconds*2+30,capture_output=True,
                             encoding='utf-8',errors='replace')
            msg=p.stdout+p.stderr
            check((p.returncode==0)==should_work and expected in msg, name+' · '+msg[-1500:])
            return msg
        msg=case('client',True,'Beide Funktionstests erfolgreich.')
        markers=[x for x in msg.splitlines() if x.startswith('OK WEITENTAL')]
        check(len(markers)==2 and 'NEUSTART' in markers[1], 'Abschlussmeldungen')
        first,=folder.rglob('Spielbeginn.log')
        (folder/'start.log').write_bytes(first.read_bytes())
        (folder/'finish.log').write_text(markers[1]+'\n',encoding='utf-8')
        check('Sechs Liefer- und Lagertests erfolgreich.' in msg, 'Liefer- und Lagertests')
        print('OK Linux · PowerShell startet den echten Godot-.NET-Client zweimal · '+markers[1])
        case('comma',True,'43,26 €')
        for name in ('wrong','old'):
            case(name,False,'Unerwartete Abschlussmeldung')
        case('skip',False,'Spielprobe ABSATZWEGE fehlt')
        case('twice',False,'Genau eine passende Abschlussmeldung')
        case('error',False,'Fehler im Protokoll')
        case('missing',False,'Der Spielstand unterwegs fehlt')
        print('OK Protokollwiedergabe · Komma akzeptiert, falscher Cent, 43 €, übersprungener Absatzvergleich, Doppelmeldung, Fehlerstrom und fehlender Spielstand abgelehnt')
        case('timeout',False,'abgebrochen')
        pid=int((folder/'child.pid').read_text())
        check(not Path(f'/proc/{pid}').exists(),'Kindprozess nach Zeitüberschreitung noch vorhanden')
        print('OK Zeitgrenze · hängenden Prüfprozess nach zwei Sekunden beendet · Windows-Lauf offen')


if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('godot',type=Path)
    verify(parser.parse_args().godot.resolve(strict=True))
