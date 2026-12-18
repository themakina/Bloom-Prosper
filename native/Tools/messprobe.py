"""Gezielte Fehlerproben der technischen Messdaten, ohne Medien zu erzeugen."""  # ↳ Ergänzt den aktuellen Ausdruck um """Gezielte Fehlerproben der…
from contextlib import redirect_stdout  # ↳ Bindet contextlib import redirect_stdout ein.
from copy import deepcopy  # ↳ Bindet copy import deepcopy ein.
from io import StringIO  # ↳ Bindet io import StringIO ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from tempfile import TemporaryDirectory  # ↳ Bindet tempfile import TemporaryDirectory ein.
import json  # ↳ Bindet json ein.
import subprocess  # ↳ Bindet subprocess ein.

from bildvergleich import check, check_cycles, check_single, compare_runs, media_free, read_measurement, verify_times  # ↳ Bindet bildvergleich import check, check_cycles… ein.

ROOT = Path(__file__).resolve().parents[2]  # ↳ Setzt ROOT auf Path(__file__).resolve().parents[2…
REFERENCE = ROOT / 'docs/Weitental2/Tests19/Messung'  # ↳ Setzt REFERENCE auf ROOT /…


def rejected(action, reason):  # ↳ Definiert die Funktion rejected
    try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
        action()  # ↳ Ruft action auf.
    except ValueError as ex:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
        if reason in str(ex):  # ↳ Prüft die Bedingung reason in str(ex)
            return  # ↳ Beendet den Aufruf.
        raise  # ↳ Ergänzt rejected um raise
    raise AssertionError('Fehler nicht erkannt · ' + reason)  # ↳ Bricht mit AssertionError('Fehler nicht erkannt · ' +… ab.


def rows(name):  # ↳ Definiert die Funktion rows
    return [json.loads(line) for line in (REFERENCE / name).read_text(encoding='utf-8').splitlines()]  # ↳ Liefert [json.loads(line) for line in (REFERENCE /…


def check_profiles():  # ↳ Definiert die Funktion check_profiles
    # Earlier data without the profile field stay archived. For the negative
    # tests use only the four correctly identified groups, without image hashes.
    sample = []  # ↳ Setzt sample auf []
    for row in rows('Bildvergleich.jsonl'):  # ↳ Steuert die Schleife mit row in rows('Bildvergleich.jsonl')
        if row['series'] == 'Vorher':  # ↳ Prüft die Bedingung row['series'] == 'Vorher'
            continue  # ↳ Springt zum nächsten Durchlauf.
        row.pop('png')  # ↳ Ruft row.pop auf.
        row['profile'] = row['series']  # ↳ Setzt row['profile'] auf row['series']
        sample.append(row)  # ↳ Ruft sample.append auf.
    with redirect_stdout(StringIO()):  # ↳ Begrenzt die Lebensdauer von redirect_stdout(StringIO())
        check(sample)  # ↳ Prüft die Voraussetzung sample)
    rejected(lambda: check(sample[:-1]), 'Fehlende')  # ↳ Ruft rejected auf.
    rejected(lambda: check(sample[:-1]+[sample[0]]), 'doppelte')  # ↳ Ruft rejected auf.
    for key, value, reason in [  # ↳ Steuert die Schleife mit key, value, reason in [
        ('end', '0'*64, 'Abweichende Szene'), ('pos', [0]*6, 'Abweichende Szene'),  # ↳ Ergänzt check_profiles um ('end', '0'*64, 'Abweichende…
        ('time', -1, 'Abweichende Szene'), ('weather', 'fog', 'Abweichende Szene'),  # ↳ Ergänzt check_profiles um ('time', -1, 'Abweichende Szene')…
        ('profile', 'Mittel', 'Falsches Profil'), ('durations', [0]*12, 'Bildzeiten'),  # ↳ Ergänzt check_profiles um ('profile', 'Mittel', 'Falsches…
        ('durations', [float('nan')]*12, 'Bildzeiten'), ('fps', 0, 'Mittel'),  # ↳ Ergänzt check_profiles um ('durations', [float('nan')]*12…
        ('low', 1, '1 % Low'), ('draws', 0, 'Rendererdaten'),  # ↳ Ergänzt check_profiles um ('low', 1, '1 % Low'), ('draws', 0…
        ('primitives', 10**12, 'Detailstufen')]:  # ↳ Ergänzt check_profiles um ('primitives', 10**12…
        changed = deepcopy(sample)  # ↳ Setzt changed auf deepcopy(sample)
        changed[0][key] = value  # ↳ Ergänzt check_profiles um changed[0][key] = value
        rejected(lambda: check(changed), reason)  # ↳ Ruft rejected auf.
    long_run = json.loads((REFERENCE / 'Mittel100/Start.json').read_text(encoding='utf-8'))  # ↳ Setzt long_run auf json.loads((REFERENCE /…
    verify_times(long_run, (100,))  # ↳ Ruft verify_times auf.
    rejected(lambda: verify_times(dict(long_run,low=long_run['low']+1), (100,)), '1 % Low')  # ↳ Ruft rejected auf.


def check_pairs():  # ↳ Definiert die Funktion check_pairs
    sample = rows('Wechsel.jsonl')[:6]  # ↳ Setzt sample auf rows('Wechsel.jsonl')[:6]
    probe = [dict(r, round=1, frames=12, durations=r['durations']*4, profile='Mittel') for r in sample]  # ↳ Setzt probe auf [dict(r, round=1, frames=12…
    check_single(probe)  # ↳ Ruft check_single auf.
    with redirect_stdout(StringIO()):  # ↳ Begrenzt die Lebensdauer von redirect_stdout(StringIO())
        compare_runs(probe, deepcopy(probe))  # ↳ Ruft compare_runs auf.
    rejected(lambda: check_single(probe[::-1]), 'Reihenfolge')  # ↳ Ruft rejected auf.
    rejected(lambda: compare_runs(probe, probe[:-1]), 'Anzahl')  # ↳ Ruft rejected auf.
    for key, value in [('end', '0'*64), ('pos', [0]*6), ('profile', 'Hoch'), ('renderer', 'Anderer Treiber')]:  # ↳ Steuert die Schleife mit key, value in [('end', '0'*64), ('pos', [0]*6)…
        changed = deepcopy(probe)  # ↳ Setzt changed auf deepcopy(probe)
        changed[0][key] = value  # ↳ Ergänzt check_pairs um changed[0][key] = value
        rejected(lambda: compare_runs(probe, changed), 'Abweichung')  # ↳ Ruft rejected auf.


def check_return():  # ↳ Definiert die Funktion check_return
    sample = rows('Wechsel.jsonl')  # ↳ Setzt sample auf rows('Wechsel.jsonl')
    with redirect_stdout(StringIO()):  # ↳ Begrenzt die Lebensdauer von redirect_stdout(StringIO())
        check_cycles(sample)  # ↳ Ruft check_cycles auf.
    rejected(lambda: check_cycles(sample[::-1]), 'Wechselfolge')  # ↳ Ruft rejected auf.
    for key, value, reason in [('nodes', 12345, 'Rückkehr'), ('orphans', 1, 'Verwaiste')]:  # ↳ Steuert die Schleife mit key, value, reason in [('nodes', 12345…
        changed = deepcopy(sample)  # ↳ Setzt changed auf deepcopy(sample)
        changed[-1][key] = value  # ↳ Ergänzt check_return um changed[-1][key] = value
        rejected(lambda: check_cycles(changed), reason)  # ↳ Ruft rejected auf.
    with TemporaryDirectory() as temp:  # ↳ Begrenzt die Lebensdauer von TemporaryDirectory() as temp
        path = Path(temp)  # ↳ Setzt path auf Path(temp)
        (path/'Start.json').write_text(json.dumps(sample[0]),encoding='utf-8')  # ↳ Ergänzt check_return um (path/'Start.json').write_text(json.…
        (path/'Start.bloomtal').write_bytes(b'wrong slot')  # ↳ Ergänzt check_return um (path/'Start.bloomtal').write_bytes(…
        rejected(lambda: read_measurement(path, 'Start'), 'Abweichender Hof')  # ↳ Ruft rejected auf.
        media_free(path)  # ↳ Ruft media_free auf.
        # Empty invalid sentinel, no content or capture.
        (path/'isolated').mkdir()  # ↳ Ergänzt check_return um (path/'isolated').mkdir()
        (path/'isolated/Probe.PNG').touch()  # ↳ Ergänzt check_return um (path/'isolated/Probe.PNG').touch()
        rejected(lambda: media_free(path), 'Unerwartete Medien')  # ↳ Ruft rejected auf.


def check_powershell():  # ↳ Definiert die Funktion check_powershell
    # Exercise the shipped validation function against an independent synthetic
    # timing sequence. Do not start the Windows game or access player files.
    path = ROOT/'native/TalTests/Bildvergleich.ps1'  # ↳ Setzt path auf ROOT/'native/TalTests/Bildvergleic…
    source = path.read_text(encoding='utf-8-sig')  # ↳ Setzt source auf path.read_text(encoding='utf-8-sig…
    block = source[source.index('function Test-BloomMeasurement'):source.index('$reference=@{}')]  # ↳ Setzt block auf source[source.index('function…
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
"""  # ↳ Ergänzt check_powershell um """
    with TemporaryDirectory() as temp:  # ↳ Begrenzt die Lebensdauer von TemporaryDirectory() as temp
        file = Path(temp)/'Messprobe.ps1'  # ↳ Setzt file auf Path(temp)/'Messprobe.ps1'
        file.write_text('Set-StrictMode -Version 2.0\n'+block+test,encoding='utf-8-sig')  # ↳ Ruft file.write_text auf.
        subprocess.run(['pwsh','-NoProfile','-File',str(file),str(path)],check=True,timeout=30)  # ↳ Ruft subprocess.run auf.


if __name__ == '__main__':  # ↳ Prüft die Bedingung __name__ == '__main__'
    check_profiles()  # ↳ Ruft check_profiles auf.
    check_return()  # ↳ Ruft check_return auf.
    check_pairs()  # ↳ Ruft check_pairs auf.
    print('OK Paarvergleich · verwechselt, unvollständig, falsche Position, Prüfsumme, Gerät oder Profil erkannt')  # ↳ Gibt 'OK Paarvergleich · verwechselt, unvollständig… aus.
    print('OK Messdaten · vier Profile, 24 Szenenwechsel, Zeitwerte, Rückkehr, Eingangsdatei und Mediensperre')  # ↳ Gibt 'OK Messdaten · vier Profile, 24 Szenenwechsel… aus.
    check_powershell()  # ↳ Ruft check_powershell auf.
    print('OK PowerShell · Syntax und synthetische Bildzeiten einschließlich Tiefwert und ungültiger Daten')  # ↳ Gibt 'OK PowerShell · Syntax und synthetische… aus.
