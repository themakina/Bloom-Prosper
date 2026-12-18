"""Reproduzierbare Einzelversuche im bestehenden C#-Kern, ohne Grafik oder Spielerprofil."""  # ↳ Ergänzt den aktuellen Ausdruck um """Reproduzierbare Einzelversuche…
import argparse  # ↳ Bindet argparse ein.
from concurrent.futures import ThreadPoolExecutor, as_completed  # ↳ Bindet concurrent.futures import ThreadPoolExecutor… ein.
from dataclasses import dataclass  # ↳ Bindet dataclasses import dataclass ein.
import hashlib  # ↳ Bindet hashlib ein.
import json  # ↳ Bindet json ein.
import os  # ↳ Bindet os ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
import subprocess  # ↳ Bindet subprocess ein.
import tempfile  # ↳ Bindet tempfile ein.

from frische import HORIZONS, check, equal, extract  # ↳ Bindet frische import HORIZONS, check, equal, extract ein.
from register3d import VERSION  # ↳ Bindet register3d import VERSION ein.

ROOT = Path(__file__).resolve().parents[2]  # ↳ Setzt ROOT auf Path(__file__).resolve().parents[2…
LAB = ROOT/'native/TalTests/bin/Release/net11.0'  # ↳ Setzt LAB auf ROOT/'native/TalTests/bin/Release/…
# Die vollständigen Vergleichsreihen stammen aus 0.2.0.18, unabhängig von der getesteten Version.
TRIALS = ROOT/'docs/Weitental2/Tests18'  # ↳ Setzt TRIALS auf ROOT/'docs/Weitental2/Tests18'
PROFILES = ('einstieg','nacht','garten','absatz','umlauf','gesamt')  # ↳ Setzt PROFILES auf ('einstieg','nacht','garten','absa…


@dataclass(frozen=True)  # ↳ Konfiguriert die folgende Deklaration mit @dataclass(frozen=True)
class Trial:  # ↳ Definiert die Klasse Trial
    key: str  # ↳ Legt den Eintrag key fest.
    args: tuple  # ↳ Legt den Eintrag args fest.
    reference: tuple  # ↳ Legt den Eintrag reference fest.
    measures: tuple=()  # ↳ Legt den Eintrag measures fest.

    def verify(self, result, details):  # ↳ Definiert die Funktion verify
        ignore=('p50ms','p95ms','p99ms') if self.args[0]=='--sales-paths' else ('elapsed','ms')  # ↳ Setzt ignore auf ('p50ms','p95ms','p99ms') if…
        try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            equal(self.reference, result, ignore)  # ↳ Ruft equal auf.
            if self.measures:  # ↳ Prüft die Bedingung self.measures
                equal(self.measures, details, ('maxBytes',))  # ↳ Ruft equal auf.
                check(all(r['maxBytes']>0 for r in details),'Speichermessung fehlt')  # ↳ Prüft die Voraussetzung all(r['maxBytes']>0 for r in…
            else:  # ↳ Verarbeitet den übrigen Fall.
                check(not details,'Unerwartete Zusatzmeldungen')  # ↳ Prüft die Voraussetzung not details,'Unerwartete Zusatzmeldungen')
        except ValueError as problem:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
            raise ValueError(f'{self.key} · {problem}') from problem  # ↳ Bricht mit ValueError(f'{self.key} · {problem}') from… ab.


def cases(profile):  # ↳ Definiert die Funktion cases
    def rows(file):  # ↳ Definiert die Funktion rows
        return extract(TRIALS/(file+'.jsonl'))  # ↳ Liefert extract(TRIALS/(file+'.jsonl'))
    def at(name, args, ref, number=0, count=1, details=()):  # ↳ Definiert die Funktion at
        data=ref[number*count:(number+1)*count]  # ↳ Setzt data auf ref[number*count:(number+1)*count]
        check(len(data)==count,'Fehlende Referenz '+name)  # ↳ Prüft die Voraussetzung len(data)==count,'Fehlende Referenz '+name)
        return Trial(name,tuple(map(str,args)),tuple(data),tuple(details))  # ↳ Liefert Trial(name,tuple(map(str,args)),tuple(data),tupl…
    if profile=='einstieg':  # ↳ Prüft die Bedingung profile=='einstieg'
        yield at('transport',['--freight-years',10],rows('Frische'),count=5)  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        yield at('garten',['--farm-years',0,1,5],rows('Kleingarten'),count=6)  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        yield at('absatz',['--sales-paths',0,1,3],rows('Wege-Mit-Reserve'),count=4)  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        yield at('vorlagen',['--plan-years',0,1,5],rows('Planprobe'),details=rows('Planprobe-Messung'))  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    if profile in ('nacht','umlauf','gesamt'):  # ↳ Prüft die Bedingung profile in ('nacht','umlauf','gesamt')
        direct=rows('Dorfrunden')  # ↳ Setzt direct auf rows('Dorfrunden')
        planned=rows('Lieferplaene')  # ↳ Setzt planned auf rows('Lieferplaene')
        probes=rows('Lieferplaene-Proben')  # ↳ Setzt probes auf rows('Lieferplaene-Proben')
        for i in ((65,) if profile=='nacht' else range(64,88)):  # ↳ Steuert die Schleife mit i in ((65,) if profile=='nacht' else…
            yield at(f'lieferung-{i}',['--network-years',i,1,100],direct,i-64)  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
            yield at(f'vorlagen-{i}',['--plan-years',i,1,100],planned,i-64,details=[probes[i-64]])  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        if profile!='nacht':  # ↳ Prüft die Bedingung profile!='nacht'
            short=rows('Umland')  # ↳ Setzt short auf rows('Umland')
            for i in range(64):  # ↳ Steuert die Schleife mit i in range(64)
                yield at(f'umland-{i}',['--network-years',i,1,5],short,i)  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    if profile in ('garten','gesamt'):  # ↳ Prüft die Bedingung profile in ('garten','gesamt')
        for years in HORIZONS:  # ↳ Steuert die Schleife mit years in HORIZONS
            ref=rows('Gartenhandel' if years==100 else f'Laufzeiten/jahr-{years}')  # ↳ Setzt ref auf rows('Gartenhandel' if years==100…
            for seed in range(32):  # ↳ Steuert die Schleife mit seed in range(32)
                yield at(f'garten-{years}-{seed}', ['--farm-years',seed,1,years],ref,seed,6)  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    if profile in ('absatz','gesamt'):  # ↳ Prüft die Bedingung profile in ('absatz','gesamt')
        ref=rows('Wege-Mit-Reserve')  # ↳ Setzt ref auf rows('Wege-Mit-Reserve')
        for seed in range(32):  # ↳ Steuert die Schleife mit seed in range(32)
            yield at(f'absatz-{seed}',['--sales-paths',seed,1,3],ref,seed,4)  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        yield at('jahrhundert',['--sales-paths',0,1,100],rows('Wege-Jahrhundert'),count=4)  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        yield at('transport',['--freight-years',10],rows('Frische'),count=5)  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.


def signature(profile,trials):  # ↳ Definiert die Funktion signature
    files=[LAB/n for n in ('Tal.Tests.dll','Tal.Core.dll','Bloom.Core.dll','Tal.Tests.runtimeconfig.json',  # ↳ Setzt files auf [LAB/n for n in…
                           'Tal.Tests.deps.json')]  # ↳ Ergänzt signature um 'Tal.Tests.deps.json')]
    files.extend(Path(__file__).with_name(x) for x in ('frische.py','labor.py'))  # ↳ Ruft files.extend auf.
    check(all(p.is_file() for p in files),'Bitte zuerst native/TalTests als Release bauen.')  # ↳ Prüft die Voraussetzung all(p.is_file() for p in files),'Bitte zuerst…
    token=hashlib.sha256()  # ↳ Setzt token auf hashlib.sha256()
    for trial in trials:  # ↳ Steuert die Schleife mit trial in trials
        token.update(repr(trial).encode('utf-8'))  # ↳ Ruft token.update auf.
    return {'schema':1,'version':VERSION,'profil':profile,'anzahl':len(trials),  # ↳ Liefert {'schema':1,'version':VERSION,'profil':profile,'…
            'daten':token.hexdigest(),  # ↳ Legt den Eintrag daten fest.
            'kern':{p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in files}}  # ↳ Legt den Eintrag kern fest.


def save(file,content):  # ↳ Definiert die Funktion save
    # Only commit a complete, verified result. An interrupted process can
    # leave a uniquely named .tmp. No continuation reads temporary files.
    with tempfile.NamedTemporaryFile(dir=file.parent,mode='w',encoding='utf-8',delete=False,suffix='.tmp') as tmp:  # ↳ Begrenzt die Lebensdauer von tempfile.NamedTemporaryFile(dir=file.parent,mode…
        tmp.write(content)  # ↳ Ruft tmp.write auf.
        tmp.flush()  # ↳ Ruft tmp.flush auf.
        os.fsync(tmp.fileno())  # ↳ Ruft os.fsync auf.
    os.replace(tmp.name,file)  # ↳ Ruft os.replace auf.


def execute(job,folder):  # ↳ Definiert die Funktion execute
    target=folder/(job.key+'.jsonl')  # ↳ Setzt target auf folder/(job.key+'.jsonl')
    stats=folder/(job.key+'-probe.jsonl')  # ↳ Setzt stats auf folder/(job.key+'-probe.jsonl')
    with tempfile.TemporaryDirectory(dir=folder,prefix='Durchlauf-') as path:  # ↳ Begrenzt die Lebensdauer von tempfile.TemporaryDirectory(dir=folder,prefix='D…
        p=subprocess.run(['dotnet',str(LAB/'Tal.Tests.dll'),*job.args],cwd=path,  # ↳ Setzt p auf subprocess.run(['dotnet',str(LAB/'…
                         capture_output=True,timeout=3600,env={**os.environ,'DOTNET_PROCESSOR_COUNT':'1'})  # ↳ Setzt capture_output auf True,timeout=3600,env={**os.enviro…
        check(p.returncode==0,job.key+' · '+p.stderr.decode('utf-8','replace')[-900:])  # ↳ Prüft die Voraussetzung p.returncode==0,job.key+' ·…
        result=Path(path)/'ausgabe.jsonl'  # ↳ Setzt result auf Path(path)/'ausgabe.jsonl'
        result.write_bytes(p.stdout)  # ↳ Ruft result.write_bytes auf.
        extra=Path(path)/'probe.jsonl'  # ↳ Setzt extra auf Path(path)/'probe.jsonl'
        extra.write_bytes(p.stderr)  # ↳ Ruft extra.write_bytes auf.
        job.verify(extract(result),extract(extra))  # ↳ Ruft job.verify auf.
        check(not target.exists(),'Paralleler Zugriff auf '+job.key)  # ↳ Prüft die Voraussetzung not target.exists(),'Paralleler Zugriff auf…
        if job.args[0]=='--plan-years':  # ↳ Prüft die Bedingung job.args[0]=='--plan-years'
            save(stats,extra.read_text('utf-8'))  # ↳ Ruft save auf.
        save(target,result.read_text('utf-8'))  # ↳ Ruft save auf.
        return job.key  # ↳ Liefert job.key


def run(folder,profile,resume=False,limit=None,workers=1):  # ↳ Definiert die Funktion run
    trials=list(cases(profile))  # ↳ Setzt trials auf list(cases(profile))
    check(len(set(x.key for x in trials))==len(trials)>0,'Doppelte oder fehlende Versuche')  # ↳ Prüft die Voraussetzung len(set(x.key for x in…
    identity=signature(profile,trials)  # ↳ Setzt identity auf signature(profile,trials)
    meta=folder/'Versuch.json'  # ↳ Setzt meta auf folder/'Versuch.json'
    report=folder/'Stand.json'  # ↳ Setzt report auf folder/'Stand.json'
    if resume:  # ↳ Prüft die Bedingung resume
        check(meta.is_file() and not meta.is_symlink(),'Versuchsdaten fehlen')  # ↳ Prüft die Voraussetzung meta.is_file() and not…
        check(json.loads(meta.read_text('utf-8'))==identity,'Andere Version, Testdaten oder Assemblies. Neues Ziel anlegen.')  # ↳ Prüft die Voraussetzung json.loads(meta.read_text('utf-8'))==identity,'A…
    else:  # ↳ Verarbeitet den übrigen Fall.
        folder.mkdir(parents=True,exist_ok=False)  # ↳ Ruft folder.mkdir auf.
        save(meta,json.dumps(identity,ensure_ascii=False,indent=2)+'\n')  # ↳ Ruft save auf.
    pending=[]  # ↳ Setzt pending auf []
    for job in trials:  # ↳ Steuert die Schleife mit job in trials
        item=folder/(job.key+'.jsonl')  # ↳ Setzt item auf folder/(job.key+'.jsonl')
        details=folder/(job.key+'-probe.jsonl')  # ↳ Setzt details auf folder/(job.key+'-probe.jsonl')
        check(not item.is_symlink() and not details.is_symlink(),'Verknüpfung im Protokoll')  # ↳ Prüft die Voraussetzung not item.is_symlink() and not…
        if item.exists():  # ↳ Prüft die Bedingung item.exists()
            job.verify(extract(item),extract(details) if job.args[0]=='--plan-years' else [])  # ↳ Ruft job.verify auf.
        else:  # ↳ Verarbeitet den übrigen Fall.
            pending.append(job)  # ↳ Ruft pending.append auf.
    before=finished=len(trials)-len(pending)  # ↳ Setzt before auf finished=len(trials)-len(pending)
    def status():  # ↳ Definiert die Funktion status
        state={'profil':profile,'geprüft':finished,'gesamt':len(trials),'offen':len(trials)-finished}  # ↳ Setzt state auf {'profil':profile,'geprüft':finish…
        save(report,json.dumps(state,ensure_ascii=False,indent=2)+'\n')  # ↳ Ruft save auf.
    status()  # ↳ Ruft status auf.
    with ThreadPoolExecutor(max_workers=workers) as pool:  # ↳ Begrenzt die Lebensdauer von ThreadPoolExecutor(max_workers=workers) as pool
        calls=[pool.submit(execute,j,folder) for j in pending[:limit]]  # ↳ Setzt calls auf [pool.submit(execute,j,folder)…
        try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            for completed in as_completed(calls):  # ↳ Steuert die Schleife mit completed in as_completed(calls)
                name=completed.result()  # ↳ Setzt name auf completed.result()
                finished+=1  # ↳ Aktualisiert finished über += mit 1
                status()  # ↳ Ruft status auf.
                print(f'{finished}/{len(trials)} · {name}',flush=True)  # ↳ Gibt f'{finished}/{len(trials)} · {name}',flush=True aus.
        except BaseException:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
            for call in calls:call.cancel()  # ↳ Steuert die Schleife mit call in calls:call.cancel()
            raise  # ↳ Ergänzt status um raise
    check(identity==signature(profile,list(cases(profile))),'Quelldateien im Versuch geändert')  # ↳ Prüft die Voraussetzung identity==signature(profile,list(cases(profile))…
    print(f'{"OK" if finished==len(trials) else "TEILSTAND"} {profile} · {before} wiedergeprüft · '  # ↳ Gibt f'{"OK" if finished==len(trials) else… aus.
          f'{finished-before} neu · {len(trials)-finished} offen')  # ↳ Ergänzt status um f'{finished-before} neu ·…
    return finished  # ↳ Liefert finished


if __name__=='__main__':  # ↳ Prüft die Bedingung __name__=='__main__'
    parser=argparse.ArgumentParser(description=__doc__)  # ↳ Setzt parser auf argparse.ArgumentParser(descriptio…
    parser.add_argument('ziel',type=Path,help='Neuer Ordner für diese Messreihe')  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--profil',choices=PROFILES,default='einstieg')  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--fortsetzen',action='store_true')  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--parallel',type=int,choices=range(1,5),default=1)  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--anzahl',type=int,help='Höchstens so viele weitere Fälle abschließen')  # ↳ Ruft parser.add_argument auf.
    args=parser.parse_args()  # ↳ Setzt args auf parser.parse_args()
    if args.anzahl is not None and args.anzahl<=0:parser.error('Anzahl muss positiv sein.')  # ↳ Prüft die Bedingung args.anzahl is not None and…
    run(args.ziel,args.profil,args.fortsetzen,args.anzahl,args.parallel)  # ↳ Ruft run auf.
