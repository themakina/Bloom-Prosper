"""Vergleiche zwei eingecheckte Quellen. Roslyn parst Daten, kein Checkout des Vergleichsstands."""
import argparse, csv, io, json, os, re, subprocess as sp, sys
from collections import Counter, defaultdict
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def git(*a,repo=ROOT):
    return sp.check_output(['git','-C',str(repo),*a])
def rev(value):
    return git('rev-parse','--verify','--end-of-options',value+'^{commit}').decode().strip()
def tree(ref):
    result={}
    for s in git('ls-tree','-r','-z',ref).split(b'\0'):
        if not s: continue
        metadata,name=s.split(b'\t',1)
        result[name.decode()]=metadata.split()[2].decode()
    return result
def sources(files):
    chosen={k:v for k,v in files.items() if k.endswith(('.cs','.json','.psv','.tsv','.csproj','.tscn','.tres','FEATURE_REGISTRY.md','FEATURE_REGISTRY-0.2.0.md'))}
    buf=io.BytesIO(sp.check_output(['git','cat-file','--batch'],cwd=ROOT,input=''.join(v+'\n' for v in chosen.values()).encode()))
    result={}
    for name,obj in chosen.items():
        key,kind,size=buf.readline().decode().split()
        if key!=obj or kind!='blob': raise ValueError(name)
        result[name]=buf.read(int(size)).decode('utf-8-sig')
        if buf.read(1)!=b'\n':raise ValueError(name)
    return result
def methods(src):
    code={k:v for k,v in src.items() if k.endswith('.cs')}
    return json.loads(sp.check_output(['dotnet',str(ROOT/'native/Tools/Methoden/bin/Release/net11.0/Methoden.dll')],input=json.dumps(code).encode()))
def decimal_renames():
    # Reviewed 0.2.0.8 → 0.2.0.9 signatures. No fuzzy mapping or wildcard matches.
    with (ROOT/'native/Tools/Dezimalwechsel-0209.tsv').open(encoding='utf-8') as f:
        rows=list(csv.reader(f,delimiter='\t'))[1:]
    if len({(r[0],r[1]) for r in rows})!=len(rows) or len({(r[0],r[3]) for r in rows})!=len(rows):
        raise ValueError('Mehrdeutige Zuordnung')
    for file,old,ho,new,hn in rows:
        if old==new or old!=new.replace('decimal','int'):
            raise ValueError('Keine numerische Migration')
        yield file,old,ho,new,hn

def village_moves():
    # Preserve the three local functions verbatim across the layout-version split.
    with (ROOT/'native/Tools/Ortswechsel-0210.tsv').open(encoding='utf-8') as f:
        rows=list(csv.reader(f,delimiter='\t'))[1:]
    names=['Draw(int)','Rotate(Cell)','Add(string,int,int,int,int)']
    if len(rows)!=len(names):raise ValueError('Ortswechsel unvollständig')
    for (file,old,ho,new,hn),name in zip(rows,names):
        if (file!='native/TalCore/Valley.cs' or old!='Tal.Valley.Create(uint,string,bool).'+name
            or new!='Tal.Valley.Populate(uint,string,bool,int).'+name or ho!=hn or not re.fullmatch('[0-9A-F]{64}',ho)):
            raise ValueError('Verschiebung im Ortskern nicht identisch')
        yield file,old,ho,new,hn

def route_moves():
    # 0.2.0.13 → .14. Same local A* walk and partial step, now also used for
    # comparing equipment. Scope, path and complete token hash must all match.
    for name,digest in [
        ('Append(Cell,double)','DA022B6CBCD33B472B0F90D6E5664CA0CFA7C80C6FE4A6712F93F265D3D11266'),
        ('Visit(Cell)','12ACFEF5E90A239AA48D7385A0CCB517FB49E404D9270632ABD6A48135CFDB52')
    ]:
        yield ('native/TalCore/GardenRun.cs','Tal.GardenRun.Trace(List < TaskOrder >,bool).'+name,digest,
               'Tal.GardenRun.Project(List < TaskOrder >,bool,int,int).'+name,digest)

def water_moves():
    # 0.2.0.14 → .15. The final parameter reserves a lake before growing woodland.
    # Loading pre-lake towns uses the earlier generation order (lake=False).
    file='native/TalCore/Valley.cs'
    old='Tal.Valley.Populate(uint,string,bool,int)'
    new='Tal.Valley.Populate(uint,string,bool,int,bool)'
    yield (file,old,'9B0D50D9022E4A55AB8D45B61C7AACE0ED668916387C52197B3111EBB9CAA543',
           new,'EB22E4E5711497A56F0CB111CE802CE0A6245768A7A09FF4CC6C6D2AC9738390')
    for path,_,_,child,digest in village_moves():
        if path!=file or not child.startswith(old+'.'):raise ValueError('Unbekannter Ortsgenerator')
        yield file,child,digest,new+child[len(old):],digest

def cultivar_moves():
    # 0.2.0.16 → .17. The optional profile controls crown size and fruit colour.
    # Fruit() takes the tint. Plant now receives the validated order key (empty for older saplings).
    yield ('native/Tal/OrchardTree.cs', 'Tal.OrchardTree.Model(int,int,int,int,bool).Surface(string,ArrayMesh,int)', '6524C00C713B30DB2625C5B0D4FE2FBC3F2BAE379985446DFA7ADE8289F090E8', 'Tal.OrchardTree.Model(int,int,int,int,bool,OrchardSpec ?).Surface(string,ArrayMesh,int)', '6524C00C713B30DB2625C5B0D4FE2FBC3F2BAE379985446DFA7ADE8289F090E8')
    yield ('native/Tal/OrchardTree.cs', 'Tal.OrchardTree.Fruit()', 'A2388C4053920E9C8332CB563C7865999F9886FF46855D1A6459B6D87861B521', 'Tal.OrchardTree.Fruit(string)', '5E41220AA15DF8F79F1377D9700156041A6095DCC2EE91BAD31A853E37CF424C')
    yield ('native/TalCore/Orchard.cs', 'Tal.Valley.Plant(Cell)', 'E9952AFA14FA052F16D9937BA7C5BD4F3B793E30428A29DBC855858A5C8309C5', 'Tal.Valley.Plant(Cell,string)', '27937FDAABD3F4E8F1647C788BF0289A8DC4030F5F78407C5DC7E1838B4BFCE2')

def logistics_signatures():
    # 0.2.0.17 → .18. Optional recipient (0 = automatic). Cooling and
    # compost are nullable sections on the original content definition.
    yield ('native/TalCore/Activity.cs', 'Tal.Valley.PriceTrade(int,string,int,int,bool,Offer ?,decimal)', '7F9E026BEB1D6FFB18494244CA5496E97A74B68681563699A76BFDBCC3F0D29F', 'Tal.Valley.PriceTrade(int,string,int,int,bool,Offer ?,decimal,int)', '6CB6BBA3AD071A992330FE3C366CECC6E0D5CB0D67E3ECE3723B9A1C30972925')
    yield ('native/TalCore/BloomContent.cs', 'Tal.ContentCard.ctor(string,string,string,string [  ],string,string,OrchardSpec ?,ContainerSpec ?,CookingSpec ?,MachineSpec ?,AttachmentSpec ?)', '0A8D5B609DA70E333A42687F56531494A5C1754952552B4F2CF29879E098362E', 'Tal.ContentCard.ctor(string,string,string,string [  ],string,string,OrchardSpec ?,ContainerSpec ?,CookingSpec ?,MachineSpec ?,AttachmentSpec ?,CoolingSpec ?,CompostSpec ?)', '8CEE50A42050A8842215E0B0B23EC2411FE9BB8CE7C799ADA2585F58031A7637')

def reviewed_changes():
    yield from logistics_signatures()
    yield from cultivar_moves()
    yield from decimal_renames()
    yield from village_moves()
    yield from route_moves()
    yield from water_moves()

def reviewed_files():
    for file,old,ho,new,hn in reviewed_changes():
        yield file,old,ho,file,new,hn
    for version,count in [('0219',5),('0221',4),('0222',1)]:
        with (ROOT/f'native/Tools/Pruefwechsel-{version}.tsv').open(encoding='utf-8') as src:
            rows=list(csv.reader(src,delimiter='\t'))[1:]
        if len(rows)!=count or any(len(row)!=6 for row in rows) or any(
                len({tuple(r[i:i+2]) for r in rows})!=count for i in (0,3)):
            raise ValueError('Mehrdeutiger Prüfwechsel '+version)
        for row in rows:
            if not all(re.fullmatch('[A-F0-9]{64}',row[i]) for i in (2,5)):
                raise ValueError('Ungültiger Tokenhash '+version)
            yield row

def match(a,b):
    # First match the full symbol within its file. Pair a move only if unambiguous in both snapshots.
    left=set(range(len(a)));right=set(range(len(b)));visits=[]
    for fields in [('file','symbol','hash'),('file','symbol'),('symbol','hash'),('symbol',)]:
        def index(items,subset):
            r=defaultdict(list)
            for i in sorted(subset): r[tuple(items[i][f] for f in fields)].append(i)
            return r
        x,y=index(a,left),index(b,right)
        for k in sorted(x.keys()&y.keys()):
            if len(x[k])!=len(y[k]) and len(fields)>1:continue
            if len(fields)<3 and len(x[k])+len(y[k])!=2:continue
            for i,j in zip(x[k],y[k]):
                left.remove(i);right.remove(j)
                moved=a[i]['file']!=b[j]['file']
                same=a[i]['hash']==b[j]['hash']
                label=('verschoben' if same else 'verschoben und geändert') if moved else ('unverändert' if same else 'geändert')
                visits.append((label,a[i],b[j]))
    for file,old,ho,dest,new,hn in reviewed_files():
        src=[i for i in left if (a[i]['file'],a[i]['symbol'],a[i]['hash'])==(file,old,ho)]
        dst=[j for j in right if (b[j]['file'],b[j]['symbol'],b[j]['hash'])==(dest,new,hn)]
        if len(src)==len(dst)==1:
            i,j=src[0],dst[0]
            visits.append(('verschoben' if ho==hn else 'Signatur geändert',a[i],b[j]))
            left.remove(i)
            right.remove(j)
    for i in sorted(left):
        # A body with another name is a clue, never a proof of equivalence.
        near=[b[j] for j in sorted(right) if a[i]['body'] and a[i]['body']==b[j]['body']]
        visits.append(('nicht zugeordnet',a[i],{'hint':near[0]['symbol'] if len(near)==1 else ''}))
    visits.extend(('neu',{},b[j]) for j in sorted(right))
    return sorted(visits,key=lambda r:((r[1] or r[2])['file'],(r[1] or r[2])['line']))
def write(path,headers,rows):
    with path.open('w',encoding='utf-8',newline='') as f:
        w=csv.writer(f,delimiter='\t',lineterminator='\n');w.writerow(headers)
        for row in rows:w.writerow([v if v not in ('',None) else '–' for v in row])
def kind(name):
    if re.search(r'(?:/Checks/|Tests/|Checks\.cs|Playthrough\.cs|Smoke\.cs|^tests/|/check_)',name):return 'Tests'
    if re.search(r'(?i)animat|/(Person|Wildlife|Birds|Animals)\.cs',name):return 'Animation'
    if re.search(r'(?i)\.(glb|gltf|jpg|webp|png|svg|tres|tscn|res|gdshader|blend|obj|material|import|woff2?)$|/Tal/(Landscape|WorldView|Crops|Buildings|Water|Meshes|Geometry|Materials)',name):return 'Grafik'
    if re.search(r'(?i)catalog|buyers|content|daten|katalog|inhalte/|talcore/Flora/',name):return 'Inhalt'
    if re.search(r'(?i)registr|Anforder|Quellen\.tsv|Nachweise|MECHANIKEN|MIGRATION_MATRIX',name):return 'Register'
    if re.search(r'(?i)save|store|profiles|fixtures|\.bloom',name):return 'Spielstand'
    return 'C#' if name.endswith('.cs') else 'Sonstiges'
def changes(a,b):
    raw=iter(git('diff','--name-status','-z','--find-renames=55%',a,b,'--').split(b'\0'))
    for code in raw:
        if not code:break
        op=code.decode();path=next(raw).decode()
        yield op,kind(path),'' if op=='A' else path,next(raw).decode() if op.startswith('R') else '' if op=='D' else path
def inventory(src):
    out={}
    for k,data in src.items():
        if k.startswith('native/TalCore/Inhalte/') and k.endswith('.json'):
            blob=json.loads(data)
            if k.endswith('/Quellen.json'):
                for source,value in blob.items():out['Beleg',source]=value
            else:
                entries=blob.pop('entries')
                out['Katalog',blob['id']]=json.dumps(blob,ensure_ascii=False,sort_keys=True)
                for entry in entries:
                    token=('Stammdaten',entry['id'])
                    if token in out:raise ValueError('Doppelte ID '+entry['id'])
                    out[token]=json.dumps(entry,ensure_ascii=False,sort_keys=True)
        if k.endswith(('/catalog.json','/buyers.json')):
            def flatten(obj,path):
                if isinstance(obj,dict) and obj:
                    for key,v in obj.items():flatten(v,path+'/'+key)
                else:out['Inhalt',k+path]=json.dumps(obj,ensure_ascii=False,sort_keys=True)
            flatten(json.loads(data),'')
        if k.endswith(('FEATURE_REGISTRY.md','FEATURE_REGISTRY-0.2.0.md')):
            for m in re.finditer(r'(?m)^\|[ \t]*\**([A-Z]{1,5}\d{0,2}-\d{2,6})\**[ \t]*\|[ \t]*([^|\n]+)',data):
                out['Quelle',m[1]]=m[2].strip()
        if k.endswith('Anforderungen.psv'):
            for line in data.splitlines():
                if re.match(r'^\d{3} ',line):out['Thema','BP-'+line[:3]]=line[4:]
        if k.endswith('Quellen.tsv'):
            for row in csv.DictReader(io.StringIO(data),delimiter='\t'):out['Zuordnung',row['Original']]=row['Thema']
    return out
def metrics(src,methods):
    cs=[v for k,v in src.items() if k.endswith('.cs')]
    inv=Counter(key[0] for key in inventory(src))
    return dict(cs=len(cs),zeilen=sum(len(v.splitlines()) for v in cs),methoden=len(methods),
        testmethoden=sum(kind(m['file'])=='Tests' for m in methods),
        pruefstellen=sum(len(re.findall(r'\b(?:Must|Assert|Check|Require|Expect|True|Equal)\s*\(',v)) for k,v in src.items() if kind(k)=='Tests'),
        inventar=dict(inv))
def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--base',required=True);parser.add_argument('--head',default='HEAD')
    parser.add_argument('--out',type=Path,required=True)
    parser.add_argument('--compare-only',action='store_true',help='Reiner Archivvergleich, erteilt keine Freigabe')
    args=parser.parse_args();a,b=rev(args.base),rev(args.head)
    common=git('merge-base',a,b).decode().strip()
    delta=list(map(int,git('rev-list','--left-right','--count',a+'...'+b).split()))
    out=args.out;out.mkdir(exist_ok=True,parents=True)
    sp.run(['dotnet','build',str(ROOT/'native/Tools/Methoden'),'-c','Release','-m:1','-p:UseSharedCompilation=false','-v:q'],check=True)
    ta,tb=map(tree,(a,b));s,t=map(sources,(ta,tb));x,y=map(methods,(s,t))
    diff=list(changes(a,b));visits=match(x,y)
    write(out/'Dateien.tsv',['Git','Bereich','Früher','Heute','Blob alt','Blob neu'],[(op,c,u,v,ta.get(u),tb.get(v)) for op,c,u,v in diff])
    def entry(z):return [z.get(k) for k in ('file','line','symbol','hash')]
    write(out/'Methoden.tsv',['Befund','Quelldatei alt','Zeile alt','Symbol alt','Tokenhash alt','Quelldatei neu','Zeile neu','Symbol neu','Tokenhash neu','Kandidat ohne Nachweis'],
        ([k,*entry(m),*entry(n),n.get('hint')] for k,m,n in visits))
    if sum(bool(m) for _,m,n in visits)!=len(x) or sum('file' in n for _,m,n in visits)!=len(y):raise ValueError('Symbolverlust')
    u,v=inventory(s),inventory(t)
    items=[(cat,key,u.get((cat,key)),v.get((cat,key))) for cat,key in sorted(u.keys()|v.keys()) if u.get((cat,key))!=v.get((cat,key))]
    write(out/'Daten.tsv',['Bereich','Schlüssel','Alt','Neu'],items)
    blockers=[]
    if common!=a:blockers.append('Kein Nachfolger des freigegebenen Stands')
    blockers.extend('Symbol fehlt '+m['file']+' '+m['symbol'] for label,m,n in visits if label=='nicht zugeordnet')
    blockers.extend('Datenverlust oder Quelltextänderung '+key for cat,key,old,new in items if old and (not new or cat=='Quelle'))
    blockers.extend('Bestandsdatei fehlt '+old for op,c,old,new in diff if op=='D' and (c!='Sonstiges' or old.endswith(('.cs','.csproj','.gd','.py','.ps1'))))
    report=dict(basis=a,stand=b,gemeinsam=common,exklusiv=delta,alt=metrics(s,x),neu=metrics(t,y),
        dateien=dict(Counter(r[0][0] for r in diff)),bereiche=dict(Counter(r[1] for r in diff)),methoden=dict(Counter(r[0] for r in visits)),
        blocker=blockers,modus='Archivvergleich' if args.compare_only else 'Freigabeprüfung',
        grenzen='Symbolvergleich inklusive lokaler Funktionen, expliziter Zugriffsmethoden und Primärkonstruktoren. Testinventar misst keine Laufzeitabdeckung. Fachliche Tests, Saves und Grafik separat prüfen.')
    (out/'Vergleich.json').write_text(json.dumps(report,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(a[:9],b[:9],report['methoden'],len(blockers),'Prüfhinweise')
    for problem in blockers[:6]:print(problem)
    if blockers and not args.compare_only:sys.exit(2)
if __name__=='__main__':main()
