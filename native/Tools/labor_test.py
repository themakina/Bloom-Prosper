"""Kurzlauf, sicherer Neustart und Negativproben des Simulationslabors."""  # ↳ Ergänzt den aktuellen Ausdruck um """Kurzlauf, sicherer Neustart und…
import json  # ↳ Bindet json ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from tempfile import TemporaryDirectory  # ↳ Bindet tempfile import TemporaryDirectory ein.
from labor import cases, check, run, save  # ↳ Bindet labor import cases, check, run, save ein.
from frische import seed  # ↳ Bindet frische import seed ein.


def expect_error(call,error,reason):  # ↳ Definiert die Funktion expect_error
    try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
        call()  # ↳ Ruft call auf.
    except error as ex:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
        check(reason in str(ex),f'Falsche Fehlermeldung {ex}')  # ↳ Prüft die Voraussetzung reason in str(ex),f'Falsche Fehlermeldung {ex}')
        return  # ↳ Beendet den Aufruf.
    raise AssertionError(reason)  # ↳ Bricht mit AssertionError(reason) ab.


def test():  # ↳ Definiert die Funktion test
    for name,expected in [('einstieg',4),('nacht',2),('garten',448),('absatz',34),('umlauf',112),('gesamt',594)]:  # ↳ Steuert die Schleife mit name,expected in…
        plan=list(cases(name))  # ↳ Setzt plan auf list(cases(name))
        check(len(plan)==len({trial.key for trial in plan})==expected,'Fehlende oder doppelte Testgruppen')  # ↳ Prüft die Voraussetzung len(plan)==len({trial.key for trial in…
        for trial in plan:  # ↳ Steuert die Schleife mit trial in plan
            if trial.args[0]=='--freight-years':  # ↳ Prüft die Bedingung trial.args[0]=='--freight-years'
                continue  # ↳ Springt zum nächsten Durchlauf.
            check(all(row['seed']==seed(int(trial.args[1])) and row['years']==int(trial.args[3])  # ↳ Prüft die Voraussetzung all(row['seed']==seed(int(trial.args[1])) and…
                      for row in trial.reference),'Falsche Welt oder Dauer')  # ↳ Steuert die Schleife mit row in trial.reference),'Falsche Welt oder…
    print('OK Profile · sechs Auswahlmöglichkeiten, 594 unterschiedliche Testgruppen im Gesamtlauf')  # ↳ Gibt 'OK Profile · sechs Auswahlmöglichkeiten, 594… aus.
    with TemporaryDirectory(prefix='Tal Probe ') as d:  # ↳ Begrenzt die Lebensdauer von TemporaryDirectory(prefix='Tal Probe ') as d
        out=Path(d)/'Messung'  # ↳ Setzt out auf Path(d)/'Messung'
        def again():return run(out,'einstieg',True)  # ↳ Definiert die Funktion again
        check(run(out,'einstieg',limit=2)==2,'Zwischenstand')  # ↳ Prüft die Voraussetzung run(out,'einstieg',limit=2)==2,'Zwischenstand')
        expect_error(lambda:run(out,'einstieg'),FileExistsError,'Messung')  # ↳ Ruft expect_error auf.
        # A left-over partial file must not satisfy the remaining work.
        (out/'vorlagen.tmp').write_text('unvollständig')  # ↳ Ergänzt again um (out/'vorlagen.tmp').write_text('unv…
        check(run(out,'einstieg',True,workers=2)==4,'Fortsetzung')  # ↳ Prüft die Voraussetzung run(out,'einstieg',True,workers=2)==4,'Fortsetzu…
        check(json.loads((out/'Stand.json').read_text('utf-8'))['offen']==0,'Status')  # ↳ Prüft die Voraussetzung json.loads((out/'Stand.json').read_text('utf-8')…
        info=out/'Versuch.json'  # ↳ Setzt info auf out/'Versuch.json'
        valid=info.read_text('utf-8')  # ↳ Setzt valid auf info.read_text('utf-8')
        for k in ('kern','daten','profil'):  # ↳ Steuert die Schleife mit k in ('kern','daten','profil')
            save(info,json.dumps({**json.loads(valid),k:'geändert'}))  # ↳ Ruft save auf.
            expect_error(again,ValueError,'Andere Version')  # ↳ Ruft expect_error auf.
        save(info,valid)  # ↳ Ruft save auf.
        for name,key in (('garten','end'),('transport','Sales'),('absatz','miss'),('vorlagen-probe','templates')):  # ↳ Steuert die Schleife mit name,key in…
            dest=out/(name+'.jsonl')  # ↳ Setzt dest auf out/(name+'.jsonl')
            original=dest.read_text('utf-8')  # ↳ Setzt original auf dest.read_text('utf-8')
            rows=original.splitlines()  # ↳ Setzt rows auf original.splitlines()
            first=json.loads(rows[0])  # ↳ Setzt first auf json.loads(rows[0])
            rows[0]=json.dumps({**first,key:first[key]+1})  # ↳ Setzt rows[0] auf json.dumps({**first,key:first[key]…
            save(dest,'\n'.join(rows)+'\n')  # ↳ Ruft save auf.
            expect_error(again,ValueError,'Wiederholung weicht ab')  # ↳ Ruft expect_error auf.
            save(dest,original)  # ↳ Ruft save auf.
        check(again()==4,'Wiederholbarkeit')  # ↳ Prüft die Voraussetzung again()==4,'Wiederholbarkeit')
    print('OK Labor · bestehendes Ziel, Zwischenstand, Teilrest, anderer Kern, Daten, Profil und vier veränderte Messreihen')  # ↳ Gibt 'OK Labor · bestehendes Ziel, Zwischenstand… aus.


if __name__=='__main__':  # ↳ Prüft die Bedingung __name__=='__main__'
    test()  # ↳ Ruft test auf.
