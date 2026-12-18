"""Roslyn inventory of tracked sources. Never execute a historical project."""  # ↳ Ergänzt den aktuellen Ausdruck um """Roslyn inventory of tracked…
from collections import Counter,defaultdict  # ↳ Bindet collections import Counter,defaultdict ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from bestand import project_references  # ↳ Bindet bestand import project_references ein.
from argparse import ArgumentParser  # ↳ Bindet argparse import ArgumentParser ein.
import subprocess as sp,json,re,statistics,math,os  # ↳ Bindet subprocess as sp,json,re,statistics,math,os ein.
from bestand import ROOT,rev,tree,sources,methods,write  # ↳ Bindet bestand import… ein.
CLI=ROOT/'native/Tools/Methoden'  # ↳ Setzt CLI auf ROOT/'native/Tools/Methoden'
MODULES=('Tal','Core','TalCore','TalTests','Checks')  # ↳ Setzt MODULES auf ('Tal','Core','TalCore','TalTests'…
def dependencies(data):  # ↳ Definiert die Funktion dependencies
    edges={}  # ↳ Setzt edges auf {}
    for file,src in data.items():  # ↳ Steuert die Schleife mit file,src in data.items()
        if not file.startswith('native/') or not file.endswith('.csproj'):continue  # ↳ Prüft die Bedingung not file.startswith('native/') or not…
        edges[file]=project_references(file,src,data.__getitem__)  # ↳ Setzt edges[file] auf project_references(file,src,data._…
    done=set()  # ↳ Setzt done auf set()
    def walk(name,path):  # ↳ Definiert die Funktion walk
        if name in path:raise ValueError('Kreis in Projektverweisen '+' → '.join([*path,name]))  # ↳ Prüft die Bedingung name in path:raise ValueError('Kreis in…
        if name in done:return  # ↳ Prüft die Bedingung name in done:return
        for key in edges[name]:walk(key,[*path,name])  # ↳ Steuert die Schleife mit key in edges[name]:walk(key,[*path,name])
        done.add(name)  # ↳ Ruft done.add auf.
    for name in edges:walk(name,[])  # ↳ Steuert die Schleife mit name in edges:walk(name,[])
    return edges  # ↳ Liefert edges

def metrics(version,folder):  # ↳ Definiert die Funktion metrics
    commit=rev(version)  # ↳ Setzt commit auf rev(version)
    src=sources(tree(commit))  # ↳ Setzt src auf sources(tree(commit))
    edges=dependencies(src)  # ↳ Setzt edges auf dependencies(src)
    code={k:v for k,v in src.items() if k.endswith('.cs') and k.startswith('native/')}  # ↳ Setzt code auf {k:v for k,v in src.items() if…
    types=json.loads(sp.check_output(['dotnet',CLI/'bin/Release/net11.0/Methoden.dll','--types'],input=json.dumps(code).encode()))  # ↳ Setzt types auf json.loads(sp.check_output(['dotne…
    labels=Counter(t['name'].split('.')[-1] for t in types)  # ↳ Setzt labels auf Counter(t['name'].split('.')[-1]…
    lines=Counter()  # ↳ Setzt lines auf Counter()
    coupling=defaultdict(set)  # ↳ Setzt coupling auf defaultdict(set)
    for t in types:  # ↳ Steuert die Schleife mit t in types
        key=t['file'].split('/')[1],t['space']+'.'+t['name']  # ↳ Setzt key auf t['file'].split('/')[1],t['space']…
        lines[key]+=t['lines']  # ↳ Aktualisiert lines[key] über += mit t['lines']
        coupling[key].update({r for r in t['refs'] if r in labels and r!=t['name'].split('.')[-1]})  # ↳ Ergänzt metrics um coupling[key].update({r for r in…
    write(folder/'Typen.tsv',['Teil','Typ','Deklarationszeilen','Verwendete Typnamen (Näherung)'],  # ↳ Ruft write auf.
          ([*k,lines[k],len(coupling[k])] for k in sorted(lines,key=lambda t:(-lines[t],t))))  # ↳ Ergänzt metrics um ([*k,lines[k],len(coupling[k])] for…
    rows=[]  # ↳ Setzt rows auf []
    duplicates=defaultdict(list)  # ↳ Setzt duplicates auf defaultdict(list)
    for r in methods(code):  # ↳ Steuert die Schleife mit r in methods(code)
        f=r['file']  # ↳ Setzt f auf r['file']
        if 'shape' not in r or not r['body']:continue  # ↳ Prüft die Bedingung 'shape' not in r or not r['body']:continue
        m=r['shape']  # ↳ Setzt m auf r['shape']
        rows.append([f,r['line'],r['symbol'],m['lines'],m['cc'],m['depth'],m['weight']])  # ↳ Ruft rows.append auf.
        if m['tokens']>=50:duplicates[r['body']].append(f+' · '+r['symbol'])  # ↳ Prüft die Bedingung m['tokens']>=50:duplicates[r['body']].append(f+'…
    rows.sort(key=lambda r:(-r[4],r[0],r[1]))  # ↳ Ruft rows.sort auf.
    write(folder/'Methoden.tsv',['Datei','Zeile','Symbol','Länge','CC-Näherung','Tiefe','Gewicht'],rows)  # ↳ Ruft write auf.
    groups=[names for key,names in sorted(duplicates.items()) if len(names)>1]  # ↳ Setzt groups auf [names for key,names in…
    report=dict(basis=commit,graph=edges,duplicateGroups=groups,parts={})  # ↳ Setzt report auf dict(basis=commit,graph=edges,dupl…
    for module in (*MODULES,'Tools','alle'):  # ↳ Steuert die Schleife mit module in (*MODULES,'Tools','alle')
        def matches(f):return module=='alle' or f.startswith('native/'+module+'/')  # ↳ Definiert die Funktion matches
        relevant=[r for r in rows if matches(r[0])]  # ↳ Setzt relevant auf [r for r in rows if matches(r[0])]
        if not relevant:continue  # ↳ Prüft die Bedingung not relevant:continue
        cc=sorted(r[4] for r in relevant)  # ↳ Setzt cc auf sorted(r[4] for r in relevant)
        report['parts'][module]=dict(files=sum(matches(f) for f in code),  # ↳ Ergänzt matches um report['parts'][module]=dict(files=s…
            types=sum(module=='alle' or k[0]==module for k in lines),  # ↳ Setzt types auf sum(module=='alle' or…
            bodies=len(cc),median=statistics.median(cc),p95=cc[math.ceil(len(cc)*.95)-1],  # ↳ Setzt bodies auf len(cc),median=statistics.median(c…
            maximum=cc[-1],maxDepth=max(r[5] for r in relevant),heaviest=relevant[0][2])  # ↳ Setzt maximum auf cc[-1],maxDepth=max(r[5] for r in…
    (folder/'Kennzahlen.json').write_text(json.dumps(report,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')  # ↳ Ergänzt matches um (folder/'Kennzahlen.json').write_tex…
    print('OK Roslyn',version,len(code),'Dateien',len(rows),'Routinen mit Rumpf',len(lines),'Typen',len(groups),'Duplikatgruppen',len(edges),'Projekte ohne Kreis')  # ↳ Gibt 'OK… aus.
    return report  # ↳ Liefert report

def diagnostics(logs,folder):  # ↳ Definiert die Funktion diagnostics
    hits=set()  # ↳ Setzt hits auf set()
    for module in ('Tal','Core','TalCore','TalTests'):  # ↳ Steuert die Schleife mit module in ('Tal','Core','TalCore','TalTests')
        content=(logs/(module+'.log')).read_text(encoding='utf-8')  # ↳ Setzt content auf (logs/(module+'.log')).read_text(e…
        if '0 Error(s)' not in content:raise ValueError('Build unvollständig '+module)  # ↳ Prüft die Bedingung '0 Error(s)' not in content:raise…
        for match in re.finditer(r'(native/[^\n()]+?\.cs)\((\d+),(\d+)\): warning (\w+): ([^\n]+)',content):  # ↳ Steuert die Schleife mit match in…
            path,line,col,code,msg=match.groups()  # ↳ Ergänzt diagnostics um path,line,col,code,msg=match.groups(…
            hits.add((path,int(line),int(col),code,msg.split(' [')[0]))  # ↳ Ruft hits.add auf.
    write(folder/'Diagnosen.tsv',['Pfad','Zeile','Spalte','Regel','Befund'],sorted(hits))  # ↳ Ruft write auf.
    print('Analysator',len(hits),'eindeutige Befunde',Counter(row[3] for row in hits).most_common(5))  # ↳ Gibt 'Analysator',len(hits),'eindeutige… aus.
def main():  # ↳ Definiert die Funktion main
    p=ArgumentParser()  # ↳ Setzt p auf ArgumentParser()
    p.add_argument('--base',required=True)  # ↳ Ruft p.add_argument auf.
    p.add_argument('--head',default='HEAD')  # ↳ Ruft p.add_argument auf.
    p.add_argument('--out',required=True,type=Path)  # ↳ Ruft p.add_argument auf.
    p.add_argument('--logs',type=Path)  # ↳ Ruft p.add_argument auf.
    p.add_argument('--analyse',action='store_true',help='Lokal empfohlenes SDK-Regelwerk für den aktuellen Stand')  # ↳ Ruft p.add_argument auf.
    a=p.parse_args()  # ↳ Setzt a auf p.parse_args()
    sp.run(['dotnet','build',CLI,'-m:1','-c','Release','-v:q'],check=True)  # ↳ Ruft sp.run auf.
    for name,v in [('before',a.base),('after',a.head)]:  # ↳ Steuert die Schleife mit name,v in [('before',a.base),('after',a.head)]
        folder=a.out/name  # ↳ Setzt folder auf a.out/name
        folder.mkdir(parents=True,exist_ok=True)  # ↳ Ruft folder.mkdir auf.
        metrics(v,folder)  # ↳ Ruft metrics auf.
        if a.logs:diagnostics(a.logs/name,folder)  # ↳ Prüft die Bedingung a.logs:diagnostics(a.logs/name,folder)
        if a.analyse and name=='after':  # ↳ Prüft die Bedingung a.analyse and name=='after'
            if a.head!='HEAD' or a.logs:  # ↳ Prüft die Bedingung a.head!='HEAD' or a.logs
                raise ValueError('Liveanalyse nur für den aktuellen Arbeitsstand')  # ↳ Bricht mit ValueError('Liveanalyse nur für den aktuellen… ab.
            for module in ('Core','TalCore','TalTests','Tal'):  # ↳ Steuert die Schleife mit module in ('Core','TalCore','TalTests','Tal')
                with (folder/(module+'.log')).open('wb') as stream:  # ↳ Begrenzt die Lebensdauer von (folder/(module+'.log')).open('wb') as stream
                    sp.run(['dotnet','build',ROOT/'native'/module,'-c','Release','-m:1','--no-incremental',  # ↳ Ruft sp.run auf.
                        '-p:EnableNETAnalyzers=true','-p:AnalysisLevel=8.0-recommended','-v:q'],cwd=ROOT,  # ↳ Legt den Eintrag -p fest.
                        stdout=stream,stderr=sp.STDOUT,check=True,  # ↳ Setzt stdout auf stream,stderr=sp.STDOUT,check=True…
                        env={**os.environ,'DOTNET_CLI_UI_LANGUAGE':'en-US'})  # ↳ Setzt env auf {**os.environ,'DOTNET_CLI_UI_LANGU…
            diagnostics(folder,folder)  # ↳ Ruft diagnostics auf.
if __name__=='__main__':main()  # ↳ Prüft die Bedingung __name__=='__main__':main()
