"""Gezielte Einstiege für Entwicklung und Review. Referenzen haben keine Ausführungsrechte."""
from collections import Counter, defaultdict
from functools import lru_cache
from pathlib import Path
import argparse
import ast
import json
import re
import subprocess as sp
import sys
import xml.etree.ElementTree as ET

import bestand
from zuordnung import check, records, tsv

ROOT = bestand.ROOT
DIR = ROOT / 'docs/Hofgarten'
STAND = json.loads((DIR/'Pruefstand.json').read_text(encoding='utf-8'))
EXCLUDED = {'.godot', 'bin', 'obj', '.git', 'node_modules'}
RUNTIME = ('native/Tal/', 'native/TalCore/', 'native/Core/', 'native/TalTests/', 'native/Checks/')


def areas(directory=DIR, root=ROOT):
    files = {}
    for ids, role, folder, patterns in records(directory/'Bereiche.psv'):
        for pattern in patterns.split():
            group = []
            for p in sorted((root/folder).glob(pattern if '.' in pattern else pattern+'.cs')):
                f = p.relative_to(root)
                if EXCLUDED.intersection(f.parts):
                    continue
                check(p.is_file() and p.resolve().is_relative_to(root.resolve()), 'Ungültiges Modul '+str(f))
                name = f.as_posix()
                check(name not in files, 'Doppelte Dateizuständigkeit '+name)
                files[name] = dict(role=role, ids=ids.split())
                group.append(name)
            check(group, 'Moduldatei fehlt '+folder+'/'+pattern)
    return files


def code_paths():
    return {f.relative_to(ROOT).as_posix() for part in ('native','vorschau')
            for f in (ROOT/part).rglob('*.cs') if not EXCLUDED.intersection(f.relative_to(ROOT).parts)}


def changed(base):
    """Include renames as both paths so both sets of owners need review."""
    tip = bestand.rev(base)
    dirty = bestand.git('diff','--no-renames','--name-only','-z',tip).split(b'\0')
    dirty += bestand.git('ls-files','--others','--exclude-standard','-z').split(b'\0')
    return {p.decode() for p in dirty if p}


def neighbours():
    graph = defaultdict(set)
    for code, _, _, _, _, _, links, *_ in records(DIR/'Funktionen.psv'):
        for link in links.split():
            if link == '–':
                continue
            node = code.split('.')[0]
            graph[node].add(link)
            graph[link].add(node)
    return graph


def projects():
    result={}
    for file in sorted((ROOT/'native').rglob('*.csproj')):
        if EXCLUDED.intersection(file.relative_to(ROOT).parts):
            continue
        targets=[]
        for ref in ET.parse(file).iter('ProjectReference'):
            path=(file.parent/ref.attrib['Include'].replace('\\','/')).resolve()
            check(path.is_file() and path.is_relative_to(ROOT),'Projektverweis '+str(file))
            targets.append(path.relative_to(ROOT).as_posix())
        result[file.relative_to(ROOT).as_posix()]=sorted(targets)
    return result


@lru_cache(maxsize=1)
def comparison():
    # Retain no cross-run analysis cache. The SDK performs its own incremental build.
    sp.run(['dotnet','build',str(ROOT/'native/Tools/Methoden'),'-c','Release','-m:1',
            '-p:UseSharedCompilation=false','-v:q'],check=True,stdout=sys.stderr)
    commits=[STAND[k] for k in ('base','code','results')]
    for ref in commits:
        check(re.fullmatch(r'[0-9a-f]{40}|[0-9a-f]{64}',ref) and bestand.rev(ref)==ref,'Prüfstand unbekannt')
    for a,b in zip(commits,commits[1:]):
        check(sp.run(['git','merge-base','--is-ancestor',a,b],cwd=ROOT).returncode==0,'Falsche Prüfreihenfolge')
    snapshots=[]
    for ref in commits[:2]:
        inputs={k:v for k,v in bestand.tree(ref).items() if k.endswith('.cs')}
        snapshots.append(bestand.methods(bestand.sources(inputs)))
    return snapshots


def symbol_names(row):
    # Records, auto-properties and accessors are not all methods.
    path=row['symbol'].split('(')[0].split('.')
    if path[-1] in ('get','set','init','ctor'):
        path=path[:-1]
    return {path[-1],'.'.join(path[-2:]),'.'.join(path)}


class Index:
    def __init__(self, rows):
        self.by_name=defaultdict(list)
        for row in rows:
            for name in symbol_names(row):
                self.by_name[row['file'],name].append(row)

    def verify(self, path, name):
        file=ROOT/path
        check(file.is_file() and file.resolve().is_relative_to(ROOT),'Datei fehlt '+path)
        if not name:
            return []
        if path.endswith('.py'):
            nodes=[n for n in ast.walk(ast.parse(file.read_text(encoding='utf-8')))
                   if isinstance(n, (ast.FunctionDef,ast.ClassDef)) and n.name==name]
            check(nodes,'Python-Symbol fehlt '+name)
            return [dict(symbol=name,line=n.lineno) for n in nodes]
        hits=self.by_name.get((path,name),[])
        check(hits, 'Symbol fehlt oder verschoben · '+path+' '+name)
        return hits

    def migration(self, text, tests=False):
        if text=='–':return
        path=''
        seen=set()
        for token in re.split(r', | und ',text):
            if re.match(r'[A-Za-z0-9_./]+\.(cs|json|py|psv)\b',token):
                path,_,name=token.partition(' ')
                path='native/'+path
            else:
                name=token
            check(path and (path,name) not in seen,'Doppelter oder unklarer Bezug '+token)
            seen.add((path,name))
            if tests and name and (path,name) not in self.by_name and path.endswith('.cs'):
                check(name in (ROOT/path).read_text(encoding='utf-8'),'Unbelegte Teststelle '+path+' '+name)
            else:
                self.verify(path,name)


def risks(rows, files):
    result=[]
    for t in ('Hud','Valley','Main'):
        found=[m for m in rows if m['kind']=='MethodDeclaration' and m['symbol'].startswith('Tal.'+t+'.')
               and files.get(m['file'],{}).get('role') in ('Client','Kern','Messwerkzeug','Szenario')]
        for r in sorted(found,key=lambda r:-r['shape']['cc'])[:3]:
            result.append([t,len(found),len({m['file'] for m in found}),r['file'],r['symbol'],r['shape']['cc'],r['shape']['depth'],r['shape']['lines']])
    return result


def paired_changes(before,now,pairs):
    found=bestand.match(before,now)
    keys=lambda row:(row['file'],row['symbol'],row['hash'])
    missing={keys(a):a for kind,a,b in found if kind=='nicht zugeordnet'}
    added={keys(b):b for kind,a,b in found if kind=='neu'}
    reviewed=[]
    for *old,new_path,new_name,new_hash,reason in pairs:
        left=missing.pop(tuple(old),None)
        right=added.pop((new_path,new_name,new_hash),None)
        check(left and right and reason,'Signaturprüfung ungültig '+new_name)
        reviewed.append(('Verschiebung' if left['hash']==right['hash'] else 'Überarbeitet',left,right,reason))
    for kind,a,b in found:
        if kind=='neu' and keys(b) not in added:continue
        if kind=='nicht zugeordnet' and keys(a) not in missing:continue
        yield kind,a,b,'Fachvergleich offen'
    yield from reviewed


def inspect_sources(by, evidence, write):
    files=areas()
    for f,info in files.items():
        check(set(info['ids'])<=set(by) and len(info['ids'])==len(set(info['ids'])), 'Modulbezug '+f)
    missing=code_paths()-set(files)
    check(not missing,'Nicht registrierte C#-Dateien '+', '.join(sorted(missing)))
    outstanding=changed(STAND['code'])
    stale=sorted(p for p in outstanding if p.startswith(RUNTIME) or p.endswith('.cs'))
    check(not stale,'Nachweise veraltet. Erst prüfen und Prüfstand erneuern · '+', '.join(stale[:8]))
    proof_changes=changed(STAND['results'])
    for k,r in evidence.items():
        if r['type']!='Register':
            check(r['log'] not in proof_changes,'Nachweis nachträglich verändert '+k)
    before,now=comparison()
    index=Index(now)
    for k,r in evidence.items():
        if r['check']:
            check(not r['check'].endswith('.cs') or r['method'],'Testmethode fehlt '+k)
            hits=index.verify(r['check'],r['method'])
            r['testLine']=min((h['line'] for h in hits),default=1)
    for item in by.values():
        if item['explicitMigration']:
            index.migration(item['current'])
            index.migration(item['case'],tests=True)
    symbols=Counter(r['file'] for r in now)
    modules=[['Datei','Rolle','BP','Roslyn-Einträge','Projektverweise']]
    dependencies=projects()
    for f,info in sorted(files.items()):
        modules.append([f,info['role'],' '.join('BP-'+x for x in info['ids']),str(symbols[f]),''])
    modules.extend([f,'Projekt','', '', ' '.join(v)] for f,v in dependencies.items())
    write('docs/Hofgarten/Module.tsv',tsv(modules))
    changes=[]
    for kind,a,b,action in paired_changes(before,now,records(DIR/'Signaturen.psv')):
        if kind=='unverändert':continue
        path=b.get('file') or a['file']
        entry=files.get(path)
        # Removal remains visible, even if the corresponding file has disappeared.
        changes.append(dict(kind=kind,oldFile=a.get('file',''),file=b.get('file',''),before=a.get('symbol',''),
                            after=b.get('symbol',''),hint=b.get('hint',''),line=b.get('line',a.get('line')),
                            refs=['BP-'+n for n in (entry or {}).get('ids',[])],action=action))
    keys='kind oldFile before file after line hint refs action'.split()
    write('docs/Hofgarten/Methoden-'+STAND['version']+'.tsv',tsv([
        ['Befund','Quelldatei alt','Symbol alt','Quelldatei neu','Symbol neu','Zeile','Umbenennungskandidat','BP','Prüfauftrag'],
        *[[(' '.join(d[k]) if k=='refs' else d[k]) for k in keys] for d in changes]]))
    return index,files,dict(codeCount=len(symbols),symbolsBefore=len(before),symbolsNow=len(now),
                            change=changes,risks=risks(now,files),risksBefore=risks(before,files),projects=dependencies)


def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('bp',nargs='*')
    parser.add_argument('--diff',metavar='COMMIT',help='Arbeitsbaum gegen Commit einschließlich neuer Dateien')
    parser.add_argument('--json',action='store_true')
    args=parser.parse_args()
    files=areas()
    direct={s.removeprefix('BP-').split('.')[0] for s in args.bp}
    diff=changed(args.diff) if args.diff else set()
    for path in diff:
        direct.update(files.get(path,{}).get('ids',[]))
    missing=sorted((code_paths()-files.keys()) | {f for f in diff if f.endswith('.cs') and f not in files})
    graph=neighbours()
    related=set().union(*(graph[k] for k in direct))-direct
    topics={}
    for meta,title,_,_,_,accept in records(DIR/'Anforderungen.psv'):
        k=meta[:3]
        if k in direct|related:
            topics[k]=dict(name=title,direct=k in direct,priority=meta[4],check=accept,
                files=[p for p,r in files.items() if k in r['ids']])
    check(direct<=topics.keys(),'Unbekanntes Thema')
    tasks=[dict(id=k,title=t,access=a,scope=s,todo=n,refs=b,code=m,proof=p,data=assets) for k,t,_,a,s,n,b,m,p,_,assets in records(DIR/'Funktionen.psv') if k[:3] in direct]
    result=dict(stand=STAND,changed=sorted(diff),unmapped=missing,topics=topics,tasks=tasks,
                review=sorted(p for p in diff if p not in files),projects=projects())
    if args.json:print(json.dumps(result,ensure_ascii=False,indent=2))
    else:
        print('Direkt',*sorted(direct),'· Fachbezüge',*sorted(related))
        for k,r in topics.items():
            if r['direct']:
                print('BP-'+k,r['name'],'· P'+r['priority'])
                print(' '.join(r['files']))
        for t in tasks:print(t['id'],t['title'],'·',t['todo'],'·',t['proof'])
        if result['review']:print('Weitere Änderungen prüfen',*result['review'])
        if missing:print('Fehlende Quellzuordnung',*missing)
    return 1 if missing else 0


if __name__=='__main__':
    sys.exit(main())
