"""Roslyn inventory of tracked sources. Never execute a historical project."""
from collections import Counter,defaultdict
from pathlib import Path
from xml.etree import ElementTree
from argparse import ArgumentParser
import subprocess as sp,json,posixpath,re,statistics,math,os
from bestand import ROOT,rev,tree,sources,methods,write
CLI=ROOT/'native/Tools/Methoden'
MODULES=('Tal','Core','TalCore','TalTests','Checks')
def dependencies(data):
    edges={}
    for file,src in data.items():
        if not file.startswith('native/') or not file.endswith('.csproj'):continue
        edges[file]=sorted(posixpath.normpath(posixpath.join(posixpath.dirname(file),r.attrib['Include'].replace('\\','/')))
                 for r in ElementTree.fromstring(src).iter('ProjectReference'))
    done=set()
    def walk(name,path):
        if name in path:raise ValueError('Kreis in Projektverweisen '+' → '.join([*path,name]))
        if name in done:return
        for key in edges[name]:walk(key,[*path,name])
        done.add(name)
    for name in edges:walk(name,[])
    return edges

def metrics(version,folder):
    commit=rev(version)
    src=sources(tree(commit))
    edges=dependencies(src)
    code={k:v for k,v in src.items() if k.endswith('.cs') and k.startswith('native/')}
    types=json.loads(sp.check_output(['dotnet',CLI/'bin/Release/net11.0/Methoden.dll','--types'],input=json.dumps(code).encode()))
    labels=Counter(t['name'].split('.')[-1] for t in types)
    lines=Counter()
    coupling=defaultdict(set)
    for t in types:
        key=t['file'].split('/')[1],t['space']+'.'+t['name']
        lines[key]+=t['lines']
        coupling[key].update({r for r in t['refs'] if r in labels and r!=t['name'].split('.')[-1]})
    write(folder/'Typen.tsv',['Teil','Typ','Deklarationszeilen','Verwendete Typnamen (Näherung)'],
          ([*k,lines[k],len(coupling[k])] for k in sorted(lines,key=lambda t:(-lines[t],t))))
    rows=[]
    duplicates=defaultdict(list)
    for r in methods(code):
        f=r['file']
        if 'shape' not in r or not r['body']:continue
        m=r['shape']
        rows.append([f,r['line'],r['symbol'],m['lines'],m['cc'],m['depth'],m['weight']])
        if m['tokens']>=50:duplicates[r['body']].append(f+' · '+r['symbol'])
    rows.sort(key=lambda r:(-r[4],r[0],r[1]))
    write(folder/'Methoden.tsv',['Datei','Zeile','Symbol','Länge','CC-Näherung','Tiefe','Gewicht'],rows)
    groups=[names for key,names in sorted(duplicates.items()) if len(names)>1]
    report=dict(basis=commit,graph=edges,duplicateGroups=groups,parts={})
    for module in (*MODULES,'Tools','alle'):
        def matches(f):return module=='alle' or f.startswith('native/'+module+'/')
        relevant=[r for r in rows if matches(r[0])]
        if not relevant:continue
        cc=sorted(r[4] for r in relevant)
        report['parts'][module]=dict(files=sum(matches(f) for f in code),
            types=sum(module=='alle' or k[0]==module for k in lines),
            bodies=len(cc),median=statistics.median(cc),p95=cc[math.ceil(len(cc)*.95)-1],
            maximum=cc[-1],maxDepth=max(r[5] for r in relevant),heaviest=relevant[0][2])
    (folder/'Kennzahlen.json').write_text(json.dumps(report,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print('OK Roslyn',version,len(code),'Dateien',len(rows),'Routinen mit Rumpf',len(lines),'Typen',len(groups),'Duplikatgruppen',len(edges),'Projekte ohne Kreis')
    return report

def diagnostics(logs,folder):
    hits=set()
    for module in ('Tal','Core','TalCore','TalTests'):
        content=(logs/(module+'.log')).read_text(encoding='utf-8')
        if '0 Error(s)' not in content:raise ValueError('Build unvollständig '+module)
        for match in re.finditer(r'(native/[^\n()]+?\.cs)\((\d+),(\d+)\): warning (\w+): ([^\n]+)',content):
            path,line,col,code,msg=match.groups()
            hits.add((path,int(line),int(col),code,msg.split(' [')[0]))
    write(folder/'Diagnosen.tsv',['Pfad','Zeile','Spalte','Regel','Befund'],sorted(hits))
    print('Analysator',len(hits),'eindeutige Befunde',Counter(row[3] for row in hits).most_common(5))
def main():
    p=ArgumentParser()
    p.add_argument('--base',required=True)
    p.add_argument('--head',default='HEAD')
    p.add_argument('--out',required=True,type=Path)
    p.add_argument('--logs',type=Path)
    p.add_argument('--analyse',action='store_true',help='Lokal empfohlenes SDK-Regelwerk für den aktuellen Stand')
    a=p.parse_args()
    sp.run(['dotnet','build',CLI,'-m:1','-c','Release','-v:q'],check=True)
    for name,v in [('before',a.base),('after',a.head)]:
        folder=a.out/name
        folder.mkdir(parents=True,exist_ok=True)
        metrics(v,folder)
        if a.logs:diagnostics(a.logs/name,folder)
        if a.analyse and name=='after':
            if a.head!='HEAD' or a.logs:
                raise ValueError('Liveanalyse nur für den aktuellen Arbeitsstand')
            for module in ('Core','TalCore','TalTests','Tal'):
                with (folder/(module+'.log')).open('wb') as stream:
                    sp.run(['dotnet','build',ROOT/'native'/module,'-c','Release','-m:1','--no-incremental',
                        '-p:EnableNETAnalyzers=true','-p:AnalysisLevel=8.0-recommended','-v:q'],cwd=ROOT,
                        stdout=stream,stderr=sp.STDOUT,check=True,
                        env={**os.environ,'DOTNET_CLI_UI_LANGUAGE':'en-US'})
            diagnostics(folder,folder)
if __name__=='__main__':main()
