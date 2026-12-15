"""Kurzlauf, sicherer Neustart und Negativproben des Simulationslabors."""
import json
from pathlib import Path
from tempfile import TemporaryDirectory
from labor import cases, check, run, save
from frische import seed


def expect_error(call,error,reason):
    try:
        call()
    except error as ex:
        check(reason in str(ex),f'Falsche Fehlermeldung {ex}')
        return
    raise AssertionError(reason)


def test():
    for name,expected in [('einstieg',4),('nacht',2),('garten',448),('absatz',34),('umlauf',112),('gesamt',594)]:
        plan=list(cases(name))
        check(len(plan)==len({trial.key for trial in plan})==expected,'Fehlende oder doppelte Testgruppen')
        for trial in plan:
            if trial.args[0]=='--freight-years':
                continue
            check(all(row['seed']==seed(int(trial.args[1])) and row['years']==int(trial.args[3])
                      for row in trial.reference),'Falsche Welt oder Dauer')
    print('OK Profile · sechs Auswahlmöglichkeiten, 594 unterschiedliche Testgruppen im Gesamtlauf')
    with TemporaryDirectory(prefix='Tal Probe ') as d:
        out=Path(d)/'Messung'
        def again():return run(out,'einstieg',True)
        check(run(out,'einstieg',limit=2)==2,'Zwischenstand')
        expect_error(lambda:run(out,'einstieg'),FileExistsError,'Messung')
        # A left-over partial file must not satisfy the remaining work.
        (out/'vorlagen.tmp').write_text('unvollständig')
        check(run(out,'einstieg',True,workers=2)==4,'Fortsetzung')
        check(json.loads((out/'Stand.json').read_text('utf-8'))['offen']==0,'Status')
        info=out/'Versuch.json'
        valid=info.read_text('utf-8')
        for k in ('kern','daten','profil'):
            save(info,json.dumps({**json.loads(valid),k:'geändert'}))
            expect_error(again,ValueError,'Andere Version')
        save(info,valid)
        for name,key in (('garten','end'),('transport','Sales'),('absatz','miss'),('vorlagen-probe','templates')):
            dest=out/(name+'.jsonl')
            original=dest.read_text('utf-8')
            rows=original.splitlines()
            first=json.loads(rows[0])
            rows[0]=json.dumps({**first,key:first[key]+1})
            save(dest,'\n'.join(rows)+'\n')
            expect_error(again,ValueError,'Wiederholung weicht ab')
            save(dest,original)
        check(again()==4,'Wiederholbarkeit')
    print('OK Labor · bestehendes Ziel, Zwischenstand, Teilrest, anderer Kern, Daten, Profil und vier veränderte Messreihen')


if __name__=='__main__':
    test()
