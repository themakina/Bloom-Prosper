"""Reproduzierbare Einzelversuche im bestehenden C#-Kern, ohne Grafik oder Spielerprofil."""
import argparse
from concurrent.futures import ThreadPoolExecutor, as_completed
from dataclasses import dataclass
import hashlib
import json
import os
from pathlib import Path
import subprocess
import tempfile

from frische import HORIZONS, check, equal, extract
from register3d import VERSION

ROOT = Path(__file__).resolve().parents[2]
LAB = ROOT/'native/TalTests/bin/Release/net11.0'
# Die vollständigen Vergleichsreihen stammen aus 0.2.0.18, unabhängig von der getesteten Version.
TRIALS = ROOT/'docs/Weitental2/Tests18'
PROFILES = ('einstieg','nacht','garten','absatz','umlauf','gesamt')


@dataclass(frozen=True)
class Trial:
    key: str
    args: tuple
    reference: tuple
    measures: tuple=()

    def verify(self, result, details):
        ignore=('p50ms','p95ms','p99ms') if self.args[0]=='--sales-paths' else ('elapsed','ms')
        try:
            equal(self.reference, result, ignore)
            if self.measures:
                equal(self.measures, details, ('maxBytes',))
                check(all(r['maxBytes']>0 for r in details),'Speichermessung fehlt')
            else:
                check(not details,'Unerwartete Zusatzmeldungen')
        except ValueError as problem:
            raise ValueError(f'{self.key} · {problem}') from problem


def cases(profile):
    def rows(file):
        return extract(TRIALS/(file+'.jsonl'))
    def at(name, args, ref, number=0, count=1, details=()):
        data=ref[number*count:(number+1)*count]
        check(len(data)==count,'Fehlende Referenz '+name)
        return Trial(name,tuple(map(str,args)),tuple(data),tuple(details))
    if profile=='einstieg':
        yield at('transport',['--freight-years',10],rows('Frische'),count=5)
        yield at('garten',['--farm-years',0,1,5],rows('Kleingarten'),count=6)
        yield at('absatz',['--sales-paths',0,1,3],rows('Wege-Mit-Reserve'),count=4)
        yield at('vorlagen',['--plan-years',0,1,5],rows('Planprobe'),details=rows('Planprobe-Messung'))
    if profile in ('nacht','umlauf','gesamt'):
        direct=rows('Dorfrunden')
        planned=rows('Lieferplaene')
        probes=rows('Lieferplaene-Proben')
        for i in ((65,) if profile=='nacht' else range(64,88)):
            yield at(f'lieferung-{i}',['--network-years',i,1,100],direct,i-64)
            yield at(f'vorlagen-{i}',['--plan-years',i,1,100],planned,i-64,details=[probes[i-64]])
        if profile!='nacht':
            short=rows('Umland')
            for i in range(64):
                yield at(f'umland-{i}',['--network-years',i,1,5],short,i)
    if profile in ('garten','gesamt'):
        for years in HORIZONS:
            ref=rows('Gartenhandel' if years==100 else f'Laufzeiten/jahr-{years}')
            for seed in range(32):
                yield at(f'garten-{years}-{seed}', ['--farm-years',seed,1,years],ref,seed,6)
    if profile in ('absatz','gesamt'):
        ref=rows('Wege-Mit-Reserve')
        for seed in range(32):
            yield at(f'absatz-{seed}',['--sales-paths',seed,1,3],ref,seed,4)
        yield at('jahrhundert',['--sales-paths',0,1,100],rows('Wege-Jahrhundert'),count=4)
        yield at('transport',['--freight-years',10],rows('Frische'),count=5)


def signature(profile,trials):
    files=[LAB/n for n in ('Tal.Tests.dll','Tal.Core.dll','Bloom.Core.dll','Tal.Tests.runtimeconfig.json',
                           'Tal.Tests.deps.json')]
    files.extend(Path(__file__).with_name(x) for x in ('frische.py','labor.py'))
    check(all(p.is_file() for p in files),'Bitte zuerst native/TalTests als Release bauen.')
    token=hashlib.sha256()
    for trial in trials:
        token.update(repr(trial).encode('utf-8'))
    return {'schema':1,'version':VERSION,'profil':profile,'anzahl':len(trials),
            'daten':token.hexdigest(),
            'kern':{p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in files}}


def save(file,content):
    # Only commit a complete, verified result. An interrupted process can
    # leave a uniquely named .tmp. No continuation reads temporary files.
    with tempfile.NamedTemporaryFile(dir=file.parent,mode='w',encoding='utf-8',delete=False,suffix='.tmp') as tmp:
        tmp.write(content)
        tmp.flush()
        os.fsync(tmp.fileno())
    os.replace(tmp.name,file)


def execute(job,folder):
    target=folder/(job.key+'.jsonl')
    stats=folder/(job.key+'-probe.jsonl')
    with tempfile.TemporaryDirectory(dir=folder,prefix='Durchlauf-') as path:
        p=subprocess.run(['dotnet',str(LAB/'Tal.Tests.dll'),*job.args],cwd=path,
                         capture_output=True,timeout=3600,env={**os.environ,'DOTNET_PROCESSOR_COUNT':'1'})
        check(p.returncode==0,job.key+' · '+p.stderr.decode('utf-8','replace')[-900:])
        result=Path(path)/'ausgabe.jsonl'
        result.write_bytes(p.stdout)
        extra=Path(path)/'probe.jsonl'
        extra.write_bytes(p.stderr)
        job.verify(extract(result),extract(extra))
        check(not target.exists(),'Paralleler Zugriff auf '+job.key)
        if job.args[0]=='--plan-years':
            save(stats,extra.read_text('utf-8'))
        save(target,result.read_text('utf-8'))
        return job.key


def run(folder,profile,resume=False,limit=None,workers=1):
    trials=list(cases(profile))
    check(len(set(x.key for x in trials))==len(trials)>0,'Doppelte oder fehlende Versuche')
    identity=signature(profile,trials)
    meta=folder/'Versuch.json'
    report=folder/'Stand.json'
    if resume:
        check(meta.is_file() and not meta.is_symlink(),'Versuchsdaten fehlen')
        check(json.loads(meta.read_text('utf-8'))==identity,'Andere Version, Testdaten oder Assemblies. Neues Ziel anlegen.')
    else:
        folder.mkdir(parents=True,exist_ok=False)
        save(meta,json.dumps(identity,ensure_ascii=False,indent=2)+'\n')
    pending=[]
    for job in trials:
        item=folder/(job.key+'.jsonl')
        details=folder/(job.key+'-probe.jsonl')
        check(not item.is_symlink() and not details.is_symlink(),'Verknüpfung im Protokoll')
        if item.exists():
            job.verify(extract(item),extract(details) if job.args[0]=='--plan-years' else [])
        else:
            pending.append(job)
    before=finished=len(trials)-len(pending)
    def status():
        state={'profil':profile,'geprüft':finished,'gesamt':len(trials),'offen':len(trials)-finished}
        save(report,json.dumps(state,ensure_ascii=False,indent=2)+'\n')
    status()
    with ThreadPoolExecutor(max_workers=workers) as pool:
        calls=[pool.submit(execute,j,folder) for j in pending[:limit]]
        try:
            for completed in as_completed(calls):
                name=completed.result()
                finished+=1
                status()
                print(f'{finished}/{len(trials)} · {name}',flush=True)
        except BaseException:
            for call in calls:call.cancel()
            raise
    check(identity==signature(profile,list(cases(profile))),'Quelldateien im Versuch geändert')
    print(f'{"OK" if finished==len(trials) else "TEILSTAND"} {profile} · {before} wiedergeprüft · '
          f'{finished-before} neu · {len(trials)-finished} offen')
    return finished


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('ziel',type=Path,help='Neuer Ordner für diese Messreihe')
    parser.add_argument('--profil',choices=PROFILES,default='einstieg')
    parser.add_argument('--fortsetzen',action='store_true')
    parser.add_argument('--parallel',type=int,choices=range(1,5),default=1)
    parser.add_argument('--anzahl',type=int,help='Höchstens so viele weitere Fälle abschließen')
    args=parser.parse_args()
    if args.anzahl is not None and args.anzahl<=0:parser.error('Anzahl muss positiv sein.')
    run(args.ziel,args.profil,args.fortsetzen,args.anzahl,args.parallel)
