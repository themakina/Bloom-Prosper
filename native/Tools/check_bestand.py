import os,subprocess as sp,tempfile
from pathlib import Path
from bestand import git, ROOT, match, methods
from alpha_import import inspect,scan
def check(ok):
    if not ok:raise AssertionError()
def denied(f):
    try:f()
    except (ValueError,sp.CalledProcessError):return
    raise AssertionError('Import hätte abbrechen müssen')
def parse(f,change='x',extra=''):
    return methods({f:'namespace Test; class Farm { public int Get(int x)=>'+change+'; int Get(long y)=>7; '+extra+' }'})
a=parse('A.cs');b=parse('B.cs','x+1','void Buy(){}')
check(sorted(x[0] for x in match(a,b))==['neu','verschoben','verschoben und geändert'])
check([x[0] for x in match(a,a[:1])].count('nicht zugeordnet')==1)
check(methods({'A.cs':'int a=1; int Plant(int x)=>x+a;'}).__len__()==2)
check(len(scan('BE-058 | BE-058 | Z00-0001')['BE'])==1)
testrows='### HF-NAME\n| N-001 | N-002 |\n| BE-058 | Text |'
check(scan(testrows,headings=True)['N']==['N-001'] and scan(testrows)['N']==['N-001','N-002'])
check(scan(testrows,headings=True)['HF']==['HF-NAME'])
denied(lambda:scan(testrows+'\n| N-001 | Text |',headings=True))
print('OK Symbole · Überladungen, Verschieben, Änderung, Zugang, Verlust, Top-Level und Dubletten')
from bestand import village_moves,route_moves,water_moves
check(len(list(water_moves()))==4)
check(len(list(route_moves()))==2)
for file,old,h1,new,h2 in (*village_moves(),*route_moves(),*water_moves()):
    one=dict(file=file,symbol=old,hash=h1,line=1,body='')
    two=dict(file=file,symbol=new,hash=h2,line=1,body='')
    check([k for k,_,_ in match([one],[two])]==['verschoben' if h1==h2 else 'Signatur geändert'])
    for wrong in ([],[dict(two,hash='other')],[dict(two,file='other.cs')],[two,two]):
        check(any(k=='nicht zugeordnet' for k,_,_ in match([one],wrong)))
print('OK Dorfsee · Generator mit zusätzlicher Option, drei unveränderte lokale Funktionen und Gegenproben')
print('OK Ortswechsel · drei gleiche lokale Funktionen, fehlende, abweichende und doppelte Ziele abgelehnt')
print('OK Erntewege · beide unveränderten lokalen Funktionen zugeordnet, Verlust und falsche Ziele gesperrt')
from bestand import decimal_renames
for file,old,h1,new,h2 in decimal_renames():
    one=dict(file=file,symbol=old,hash=h1,line=1,body='')
    two=dict(file=file,symbol=new,hash=h2,line=1,body='')
    check([k for k,_,_ in match([one],[two])]==['Signatur geändert'])
    for wrong in ([],[dict(two,hash='other')],[dict(two,file='other.cs')],[two,two]):
        check(any(k=='nicht zugeordnet' for k,_,_ in match([one],wrong)))
print('OK Dezimalwechsel · nur geprüfte Signaturpaare, Inhalte und Dateien, kein fehlendes oder doppeltes Ziel')
with tempfile.TemporaryDirectory() as d:
    p=Path(d);src=p/'source';dest=p/'dest';bundle=p/'probe.bundle'
    git('clone','-q','--no-local',str(ROOT),str(src))
    git('clone','-q','--no-local',str(ROOT),str(dest))
    old=git('rev-parse','HEAD',repo=dest)
    # A fixture cannot depend on the ever-growing length of hofgarten. At 47 commits
    # the real importer correctly requires Alpha-specific source families.
    git('checkout','-q','-b','probe','windows-0.2.0',repo=src)
    git('-c','user.name=Archivtest','-c','user.email=test@example.invalid',
        'commit','--allow-empty','-q','-m','Lokale Archivprobe',repo=src)
    git('bundle','create',str(bundle),'--all',repo=src)
    denied(lambda:inspect(bundle,'HEAD',True,dest))
    check(not git('for-each-ref','refs/archiv/',repo=dest))
    count=int(git('rev-list','--count','windows-0.2.0..HEAD',repo=src))
    check(count==1)
    f=lambda install:inspect(bundle,'HEAD',install,dest,expected=count)
    check(not f(False)['archiviert'] and not git('for-each-ref','refs/archiv/',repo=dest))
    report=f(True);check(f(True)==report)
    for k,v in report['refs'].items():check(git('rev-parse',k,repo=dest).decode().strip()==v)
    check(old==git('rev-parse','HEAD',repo=dest) and not git('status','--porcelain',repo=dest))
    git('update-ref','refs/archiv/alpha3/HEAD','windows-0.2.0',repo=dest)
    denied(lambda:f(True))
    check(git('rev-parse','refs/archiv/alpha3/HEAD',repo=dest)==git('rev-parse','windows-0.2.0',repo=dest))
    print('OK Archiv · lokales Testbundle, falscher Abstand, Vorprüfung, Tags, Zweige, Wiederholung, Kollision, HEAD und Arbeitsbaum. Isolierte Probe.')

# Compare against an independently supplied target, even on a fresh machine.
import io,zipfile
from wiederaufnahme import check_refs,check_files,BASE,BRANCH,BUNDLE
refs={BRANCH:'new','HEAD':'new','refs/tags/windows-0.2.0':BASE,
      'refs/tags/release-0.2.0.9':'old','refs/tags/release-0.2.0.10':'new'}
check_refs(refs,'0.2.0.10')
denied(lambda:check_refs(refs,'0.2.0.9'))
denied(lambda:check_refs({**refs,BRANCH:BASE},'0.2.0.10'))
with zipfile.ZipFile(io.BytesIO(),'w') as archive:
    for name in ['START-HIER.txt',BUNDLE,'Bloom-Prosper/Beet.cs']:archive.writestr(name,b'')
    right={'Bloom-Prosper/Beet.cs':'e69de29bb2d1d6434b8b29ae775ad8c2e48c5391'}
    check_files(archive,right)
    denied(lambda:check_files(archive,{}))
    denied(lambda:check_files(archive,{'Bloom-Prosper/Beet.cs':'veraltet'}))
print("OK Wiederaufnahme · falsche Version, abweichender Zweig, Fremddatei und veränderter Inhalt abgelehnt")
