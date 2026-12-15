"""Gezielte Fehlerproben der technischen Messdaten, ohne Medien zu erzeugen."""
from contextlib import redirect_stdout
from copy import deepcopy
from io import StringIO
from pathlib import Path
from tempfile import TemporaryDirectory
import json
import subprocess

from bildvergleich import check, check_cycles, check_single, compare_runs, media_free, read_measurement, verify_times

ROOT = Path(__file__).resolve().parents[2]
REFERENCE = ROOT / 'docs/Weitental2/Tests19/Messung'


def rejected(action, reason):
    try:
        action()
    except ValueError as ex:
        if reason in str(ex):
            return
        raise
    raise AssertionError('Fehler nicht erkannt · ' + reason)


def rows(name):
    return [json.loads(line) for line in (REFERENCE / name).read_text(encoding='utf-8').splitlines()]


def check_profiles():
    # Earlier data without the profile field stay archived. For the negative
    # tests use only the four correctly identified groups, without image hashes.
    sample = []
    for row in rows('Bildvergleich.jsonl'):
        if row['series'] == 'Vorher':
            continue
        row.pop('png')
        row['profile'] = row['series']
        sample.append(row)
    with redirect_stdout(StringIO()):
        check(sample)
    rejected(lambda: check(sample[:-1]), 'Fehlende')
    rejected(lambda: check(sample[:-1]+[sample[0]]), 'doppelte')
    for key, value, reason in [
        ('end', '0'*64, 'Abweichende Szene'), ('pos', [0]*6, 'Abweichende Szene'),
        ('time', -1, 'Abweichende Szene'), ('weather', 'fog', 'Abweichende Szene'),
        ('profile', 'Mittel', 'Falsches Profil'), ('durations', [0]*12, 'Bildzeiten'),
        ('durations', [float('nan')]*12, 'Bildzeiten'), ('fps', 0, 'Mittel'),
        ('low', 1, '1 % Low'), ('draws', 0, 'Rendererdaten'),
        ('primitives', 10**12, 'Detailstufen')]:
        changed = deepcopy(sample)
        changed[0][key] = value
        rejected(lambda: check(changed), reason)
    long_run = json.loads((REFERENCE / 'Mittel100/Start.json').read_text(encoding='utf-8'))
    verify_times(long_run, (100,))
    rejected(lambda: verify_times(dict(long_run,low=long_run['low']+1), (100,)), '1 % Low')


def check_pairs():
    sample = rows('Wechsel.jsonl')[:6]
    probe = [dict(r, round=1, frames=12, durations=r['durations']*4, profile='Mittel') for r in sample]
    check_single(probe)
    with redirect_stdout(StringIO()):
        compare_runs(probe, deepcopy(probe))
    rejected(lambda: check_single(probe[::-1]), 'Reihenfolge')
    rejected(lambda: compare_runs(probe, probe[:-1]), 'Anzahl')
    for key, value in [('end', '0'*64), ('pos', [0]*6), ('profile', 'Hoch'), ('renderer', 'Anderer Treiber')]:
        changed = deepcopy(probe)
        changed[0][key] = value
        rejected(lambda: compare_runs(probe, changed), 'Abweichung')


def check_return():
    sample = rows('Wechsel.jsonl')
    with redirect_stdout(StringIO()):
        check_cycles(sample)
    rejected(lambda: check_cycles(sample[::-1]), 'Wechselfolge')
    for key, value, reason in [('nodes', 12345, 'Rückkehr'), ('orphans', 1, 'Verwaiste')]:
        changed = deepcopy(sample)
        changed[-1][key] = value
        rejected(lambda: check_cycles(changed), reason)
    with TemporaryDirectory() as temp:
        path = Path(temp)
        (path/'Start.json').write_text(json.dumps(sample[0]),encoding='utf-8')
        (path/'Start.bloomtal').write_bytes(b'wrong slot')
        rejected(lambda: read_measurement(path, 'Start'), 'Abweichender Hof')
        media_free(path)
        # Empty invalid sentinel, no content or capture.
        (path/'isolated').mkdir()
        (path/'isolated/Probe.PNG').touch()
        rejected(lambda: media_free(path), 'Unerwartete Medien')


def check_powershell():
    # Exercise the shipped validation function against an independent synthetic
    # timing sequence. Do not start the Windows game or access player files.
    path = ROOT/'native/TalTests/Bildvergleich.ps1'
    source = path.read_text(encoding='utf-8-sig')
    block = source[source.index('function Test-BloomMeasurement'):source.index('$reference=@{}')]
    test = r"""
$ErrorActionPreference='Stop'
$tokens=$null
$errors=$null
$null=[System.Management.Automation.Language.Parser]::ParseFile($args[0],[ref]$tokens,[ref]$errors)
if ($errors.Count -ne 0) {throw $errors[0]}
$r=[pscustomobject]@{
  frames=100;round=1;durations=@(10.0)*99+@(50.0);pos=@(1,2,3,4,5,6);end=('A'*64);
  draws=100;objects=1;primitives=20;rss=100;nodes=20;orphans=0;frameMs=10.4;fps=96.15384615;low=20
}
if (!(Test-BloomMeasurement $r)) {throw 'Referenz'}
foreach ($key in @('frameMs','fps','low','draws','nodes','rss')) {
    $old=$r.$key
    $r.$key=0
    if (Test-BloomMeasurement $r) {throw $key}
    $r.$key=$old
}
$r.durations[50]=[double]::NaN
if (Test-BloomMeasurement $r) {throw 'NaN'}
"""
    with TemporaryDirectory() as temp:
        file = Path(temp)/'Messprobe.ps1'
        file.write_text('Set-StrictMode -Version 2.0\n'+block+test,encoding='utf-8-sig')
        subprocess.run(['pwsh','-NoProfile','-File',str(file),str(path)],check=True,timeout=30)


if __name__ == '__main__':
    check_profiles()
    check_return()
    check_pairs()
    print('OK Paarvergleich · verwechselt, unvollständig, falsche Position, Prüfsumme, Gerät oder Profil erkannt')
    print('OK Messdaten · vier Profile, 24 Szenenwechsel, Zeitwerte, Rückkehr, Eingangsdatei und Mediensperre')
    check_powershell()
    print('OK PowerShell · Syntax und synthetische Bildzeiten einschließlich Tiefwert und ungültiger Daten')
