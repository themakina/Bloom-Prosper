"""Archiviert eine vollständige Alpha-Historie ohne Merge. Standard ist nur die Vorprüfung."""
import argparse, json, os, re, subprocess as sp, tempfile, hashlib
from pathlib import Path
from bestand import ROOT,git
BASE='34f4351c4a3ae553ccc0dbe45a62c33429d0c3b8'
PREFIX='refs/archiv/alpha3/'
def ensure(ok,why):
    if not ok: raise ValueError(why)
def scan(data, *, headings=False):
    if not headings:
        keys=set(re.findall(r'(?<![\w-])(?:[GEMZ]\d{2}-\d{4}|(?:BE|N)-\d{3}|HF-[A-Z0-9-]+)(?![\w-])',data))
        return {p:sorted(i for i in keys if i.startswith(p)) for p in ['G','E','Z','M','BE','N','HF']}
    # Count actual source rows and definition headings, not mentions in prose.
    keys=re.findall(r'^\| ((?:[GEMZ]\d{2}-\d{4}|(?:BE|N)-\d{3})) \|', data, re.M)
    keys+=re.findall(r'^### (HF-[A-Z0-9-]+)\s*$',data,re.M)
    ensure(len(keys)==len(set(keys)), 'Doppelte Alpha-ID')
    return {p:sorted(i for i in keys if i.startswith(p)) for p in ['G','E','Z','M','BE','N','HF']}
def inspect(path,pick,install,destination=ROOT,expected=47):
    path=path.resolve(strict=True)
    ensure(path.is_file(),'Bundle-Datei erforderlich')
    with tempfile.TemporaryDirectory() as d:
        git('init','-q','--bare',d)
        def run(*a):return git(*a,repo=d).decode().strip()
        run('bundle','verify',str(path)) # Reject thin bundles, no ambient prerequisites.
        names={}
        for line in run('bundle','list-heads',str(path)).splitlines():
            obj,name=line.split(' ',1)
            ensure(name not in names and (name=='HEAD' or name.startswith('refs/')),'Unzulässige Referenz')
            ensure(re.fullmatch(r'[0-9a-f]{40}',obj),'Kein SHA-1-Bundle')
            run('check-ref-format',PREFIX+name)
            names[name]=obj
        ensure(pick in names,'Referenz fehlt. Verfügbar sind '+', '.join(names))
        run('-c','fetch.fsckObjects=true','fetch','--atomic','--no-tags','--no-write-fetch-head','--no-recurse-submodules',str(path),
            *(name+':refs/probe/'+name for name in names))
        run('fsck','--strict','--full','--no-dangling')
        tip=run('rev-parse','refs/probe/'+pick+'^{commit}')
        now=git('rev-parse','HEAD',repo=destination).decode().strip()
        ensure(git('rev-parse','windows-0.2.0^{commit}',repo=destination).decode().strip()==BASE,'Basis des Hauptprojekts stimmt nicht')
        ensure(run('merge-base',BASE,tip)==BASE,'Andere Abstammung')
        n=int(run('rev-list','--count',BASE+'..'+tip))
        ensure(n==expected,f'Abstand zu Windows 0.2.0 beträgt {n} statt {expected}. Referenz prüfen.')
        # Fetch objects into an isolated repository before allowing any permanent refs.
        paths=run('ls-tree','-r','--name-only',tip).splitlines()
        candidates=[k for k in paths if k.split('/')[-1]=='FEATURE_REGISTRY.md']
        registry=scan('\n'.join(run('show',tip+':'+p) for p in candidates),headings=True)
        if expected==47:
            ensure(candidates,'Kein Alpha-Register im gewählten Stand')
            # Reject an unrelated 47-commit branch in the same project.
            ensure(tip=='b72e3c6cce16474a82f60ddadabaef19f1da8de7','Nicht die geprüfte historische Referenz')
            ensure({k:len(rows) for k,rows in registry.items()}==dict(G=992,E=1234,Z=508,M=275,BE=62,N=53,HF=364),'Alpha-Quellfamilien abweichend')
        refs={PREFIX+k:v for k,v in names.items()}
        existing={name:obj for obj,name in (r.split() for r in git('for-each-ref','--format=%(objectname) %(refname)',PREFIX,repo=destination).decode().splitlines())}
        ensure(not any(k in existing and v!=existing[k] for k,v in refs.items()),'Abweichende Archiv-Referenz. Überschreiben gesperrt.')
        if expected==47:
            branch='refs/heads/archiv/alpha-3'
            current=git('for-each-ref','--format=%(objectname)',branch,repo=destination).decode().strip()
            ensure(not current or current==tip,'Kollision mit vorhandenem Archivzweig')
            if current: existing[branch]=current
            refs[branch]=tip
        before=git('symbolic-ref','-q','HEAD',repo=destination)
        if install:
            # No checkout, pruning or tag auto-follow. Only CAS create operations for absent names.
            git('fetch','--no-tags','--no-write-fetch-head','--no-recurse-submodules',d,*('refs/probe/'+name for name in names),repo=destination)
            commands=['start']+[('verify '+k+' '+v if k in existing else 'create '+k+' '+v) for k,v in refs.items()]+['prepare','commit']
            sp.run(['git','-C',str(destination),'update-ref','--stdin'],input=('\n'.join(commands)+'\n').encode(),check=True,stdout=sp.PIPE)
            ensure(git('symbolic-ref','-q','HEAD',repo=destination)==before and git('rev-parse','HEAD',repo=destination).decode().strip()==now,'HEAD wurde parallel verändert')
            for k,v in refs.items():ensure(git('rev-parse','--verify',k,repo=destination).decode().strip()==v,k)
        return dict(sha256=hashlib.sha256(path.read_bytes()).hexdigest(),tip=tip,commits=n,archiviert=install,refs=refs,
            anzahl={p:len(ids) for p,ids in registry.items()},kennungen=registry,
            fehlend={p:max(0,total-len(registry[p])) for p,total in dict(G=992,E=1234,Z=508,M=275,BE=62,N=53,HF=364).items()})
if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('bundle',type=Path);p.add_argument('--ref',default='HEAD')
    p.add_argument('--archivieren',action='store_true');p.add_argument('--bericht',type=Path,required=True)
    a=p.parse_args()
    ensure(not a.bericht.exists(),"Berichtsdatei bereits belegt")
    report=inspect(a.bundle,a.ref,a.archivieren)
    with a.bericht.open('x',encoding='utf-8') as f:json.dump(report,f,ensure_ascii=False,indent=2)
    print(report['tip'],report['anzahl'],'Archiviert' if a.archivieren else 'Nur geprüft')
