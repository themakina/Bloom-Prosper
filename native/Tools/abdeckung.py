"""Measure routine entry coverage of the local test executables on a disposable source copy."""  # ↳ Ergänzt den aktuellen Ausdruck um """Measure routine entry coverage…
import argparse, csv, io, json, os, sys, tempfile, subprocess as sp  # ↳ Bindet argparse, csv, io, json, os, sys, tempfile… ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from bestand import reviewed_files,ROOT,git,rev,write,methods  # ↳ Bindet bestand import… ein.
SENSOR="""internal static class Eintrittsprobe{
    static bool[] status=new bool[COUNT];
    static Eintrittsprobe(){
        AppDomain.CurrentDomain.ProcessExit+=(_,_)=>File.WriteAllLines(
            Path.Combine(Environment.GetEnvironmentVariable("BLOOM_HITS")!,typeof(Eintrittsprobe).Assembly.GetName().Name+".txt"),
            Enumerable.Range(0,status.Length).Where(i=>status[i]).Select(i=>i.ToString()));
    }
    public static void Mark(int i){status[i]=true;}
}
"""  # ↳ Ergänzt den aktuellen Ausdruck um """
HEADERS=['Pfad','Symbol','Zeile','Checks','TalTests','Mindestens einmal']  # ↳ Setzt HEADERS auf ['Pfad','Symbol','Zeile','Checks'…

def checked_table(path):  # ↳ Definiert die Funktion checked_table
    """Use physical rows, preserving all six values. Reject duplicates before indexing."""  # ↳ Ergänzt checked_table um """Use physical rows, preserving…
    with path.open(encoding='utf-8',newline='') as stream:  # ↳ Begrenzt die Lebensdauer von path.open(encoding='utf-8',newline='') as stream
        lines=csv.reader(stream,delimiter='\t',strict=True)  # ↳ Setzt lines auf csv.reader(stream,delimiter='\t',s…
        if next(lines,None)!=HEADERS: raise ValueError(f'Abdeckung: falsche Kopfzeile in {path.name}')  # ↳ Prüft die Bedingung next(lines,None)!=HEADERS: raise…
        table={}  # ↳ Setzt table auf {}
        for number,row in enumerate(lines,2):  # ↳ Steuert die Schleife mit number,row in enumerate(lines,2)
            valid=(len(row)==6 and row[0] and row[1] and row[2].isdecimal() and int(row[2])>0  # ↳ Setzt valid auf (len(row)==6 and row[0] and…
                and all(v in {'0','1'} for v in row[3:]) and row[5]==max(row[3:5]))  # ↳ Ergänzt checked_table um and all(v in {'0','1'} for v in…
            if not valid: raise ValueError(f'Abdeckung: ungültige Zeile {number} in {path.name}')  # ↳ Prüft die Bedingung not valid: raise ValueError(f'Abdeckung:…
            key=tuple(row[:2])  # ↳ Setzt key auf tuple(row[:2])
            if key in table: raise ValueError(f'Abdeckung: doppeltes Symbol {key}')  # ↳ Prüft die Bedingung key in table: raise ValueError(f'Abdeckung:…
            table[key]=row  # ↳ Setzt table[key] auf row
        if not table: raise ValueError('Leere Abdeckungsmessung')  # ↳ Prüft die Bedingung not table: raise ValueError('Leere…
        return table  # ↳ Liefert table

def compare_reports(expected,actual):  # ↳ Definiert die Funktion compare_reports
    before,after=checked_table(expected),checked_table(actual)  # ↳ Ergänzt compare_reports um before,after=checked_table(expected)…
    if before!=after:  # ↳ Prüft die Bedingung before!=after
        key=next(k for k in sorted(before.keys()|after.keys()) if before.get(k)!=after.get(k))  # ↳ Setzt key auf next(k for k in…
        raise ValueError(f'Abdeckung geändert für {key}: {before.get(key)} → {after.get(key)}')  # ↳ Bricht mit ValueError(f'Abdeckung geändert für {key}:… ab.

def measure(root,details):  # ↳ Definiert die Funktion measure
    paths={str(p.relative_to(root).as_posix()):p.read_text(encoding='utf-8-sig') for name in ('Core','TalCore') for p in sorted((root/'native'/name).glob('*.cs'))}  # ↳ Setzt paths auf {str(p.relative_to(root).as_posix(…
    info=methods(paths)  # ↳ Setzt info auf methods(paths)
    stamps=[(i,r) for i,r in enumerate(info) if r.get('insert') is not None]  # ↳ Setzt stamps auf [(i,r) for i,r in enumerate(info)…
    for name in ('Core','TalCore'):  # ↳ Steuert die Schleife mit name in ('Core','TalCore')
        (root/'native'/name/'Messung.cs').write_text(SENSOR.replace('COUNT',str(len(info))).replace('Eintrittsprobe',name+'Eintrittsprobe'),encoding='utf-8')  # ↳ Ergänzt measure um (root/'native'/name/'Messung.cs').wr…
    for file,raw in paths.items():  # ↳ Steuert die Schleife mit file,raw in paths.items()
        # Roslyn offsets count UTF-16 units. Reverse edits preserve the original positions.
        edits=[]  # ↳ Setzt edits auf []
        for i,r in stamps:  # ↳ Steuert die Schleife mit i,r in stamps
            if r['file']!=file:continue  # ↳ Prüft die Bedingung r['file']!=file:continue
            call='global::'+Path(file).parent.name+'Eintrittsprobe.Mark('+str(i)+');'  # ↳ Setzt call auf 'global::'+Path(file).parent.name+…
            pos,rhs=r['insert'],r['expression']  # ↳ Ergänzt measure um pos,rhs=r['insert'],r['expression']
            if rhs is None:edits.append((pos,pos,call))  # ↳ Prüft die Bedingung rhs is None:edits.append((pos,pos,call))
            else:  # ↳ Verarbeitet den übrigen Fall.
                statement=call+('' if r['skipReturn'] else 'return ')+rhs+';'  # ↳ Setzt statement auf call+('' if r['skipReturn'] else…
                if r['property']:statement='get{'+statement+'}'  # ↳ Prüft die Bedingung r['property']:statement='get{'+statement+'}'
                edits.append((pos,r['end'],'{'+statement+'}'))  # ↳ Ruft edits.append auf.
        b=raw.encode('utf-16-le')  # ↳ Setzt b auf raw.encode('utf-16-le')
        for start,end,text in sorted(edits,reverse=True):b=b[:2*start]+text.encode('utf-16-le')+b[2*end:]  # ↳ Steuert die Schleife mit start,end,text in…
        (root/file).write_text(b.decode('utf-16-le'),encoding='utf-8')  # ↳ Ergänzt measure um (root/file).write_text(b.decode('utf…
    results=[]  # ↳ Setzt results auf []
    for tests,assembly in [('Checks','Bloom.Checks'),('TalTests','Tal.Tests')]:  # ↳ Steuert die Schleife mit tests,assembly in…
        project=root/'native'/tests  # ↳ Setzt project auf root/'native'/tests
        hits=root/('hits-'+assembly);hits.mkdir()  # ↳ Setzt hits auf root/('hits-'+assembly);hits.mkdir…
        with (details/(assembly+'.txt')).open('wb') as log:  # ↳ Begrenzt die Lebensdauer von (details/(assembly+'.txt')).open('wb') as log
            sp.run(['dotnet','build',project,'-m:1','-c','Release','-p:UseSharedCompilation=false','-v:q'],check=True,cwd=root,stdout=log,stderr=sp.STDOUT)  # ↳ Ruft sp.run auf.
            sp.run(['dotnet',project/('bin/Release/net11.0/'+assembly+'.dll')],cwd=root,check=True,env={**os.environ,'BLOOM_HITS':str(hits)},stdout=log,stderr=sp.STDOUT)  # ↳ Ruft sp.run auf.
        expected=['Bloom.Core']+(['Tal.Core'] if tests=='TalTests' else [])  # ↳ Setzt expected auf ['Bloom.Core']+(['Tal.Core'] if…
        results.append(set(int(n) for lib in expected for n in (hits/(lib+'.txt')).read_text().splitlines()))  # ↳ Ruft results.append auf.
    rows=[(r['file'],r['symbol'],r['line'],int(i in results[0]),int(i in results[1]),int(i in set.union(*results))) for i,r in stamps]  # ↳ Setzt rows auf [(r['file'],r['symbol'],r['line']…
    if len(set((row[0],row[1]) for row in rows))!=len(rows):raise ValueError('Mehrdeutige Symbole')  # ↳ Prüft die Bedingung len(set((row[0],row[1]) for row in…
    return rows,len(info)-len(rows)  # ↳ Liefert rows,len(info)-len(rows)
def main():  # ↳ Definiert die Funktion main
    p=argparse.ArgumentParser()  # ↳ Setzt p auf argparse.ArgumentParser()
    p.add_argument('--out',required=True,type=Path)  # ↳ Ruft p.add_argument auf.
    p.add_argument('--baseline',type=Path)  # ↳ Ruft p.add_argument auf.
    a=p.parse_args()  # ↳ Setzt a auf p.parse_args()
    out=a.out.resolve();out.mkdir(parents=True,exist_ok=True)  # ↳ Setzt out auf a.out.resolve();out.mkdir(parents=…
    env=os.environ  # ↳ Setzt env auf os.environ
    env.setdefault('DOTNET_PROCESSOR_COUNT','1')  # ↳ Ruft env.setdefault auf.
    sp.run(['dotnet','build',ROOT/'native/Tools/Methoden','-c','Release','-m:1','-p:UseSharedCompilation=false','-v:q'],check=True)  # ↳ Ruft sp.run auf.
    # Only the trusted, checked-out project is executed. No automatic execution of a new archive.
    with tempfile.TemporaryDirectory() as d:  # ↳ Begrenzt die Lebensdauer von tempfile.TemporaryDirectory() as d
        import shutil  # ↳ Bindet shutil ein.
        work=Path(d);src=Path.cwd()  # ↳ Setzt work auf Path(d);src=Path.cwd()
        for folder in ('native/Core','native/TalCore','native/Checks','native/TalTests','tests/fixtures'):  # ↳ Steuert die Schleife mit folder in…
            shutil.copytree(src/folder,work/folder,ignore=shutil.ignore_patterns('obj','bin'))  # ↳ Ruft shutil.copytree auf.
        shutil.copy2(src/'native/Directory.Build.props',work/'native')  # ↳ Ruft shutil.copy2 auf.
        rows,skipped=measure(work,out)  # ↳ Ergänzt main um rows,skipped=measure(work,out)
    write(out/'Abdeckung.tsv',HEADERS,sorted(rows))  # ↳ Ruft write auf.
    summary={name:{'betreten':sum(r[-1] for r in rows if r[0].startswith('native/'+name+'/')),  # ↳ Setzt summary auf {name:{'betreten':sum(r[-1] for r…
        'messbar':sum(r[0].startswith('native/'+name+'/') for r in rows)} for name in ('Core','TalCore')}  # ↳ Legt den Eintrag messbar fest.
    summary['ohne_Messpunkt']=skipped  # ↳ Setzt summary['ohne_Messpunkt'] auf skipped
    lost=[]  # ↳ Setzt lost auf []
    if a.baseline:  # ↳ Prüft die Bedingung a.baseline
        prev=checked_table(a.baseline)  # ↳ Setzt prev auf checked_table(a.baseline)
        now={r[:2]:r for r in rows}  # ↳ Setzt now auf {r[:2]:r for r in rows}
        # Compare actual calls at both ends of a reviewed signature change or move.
        # bestand.match additionally pins the source and destination token hashes.
        for file,old,_,dest,new,_ in reviewed_files():  # ↳ Steuert die Schleife mit file,old,_,dest,new,_ in reviewed_files()
            left,right=(file,old),(dest,new)  # ↳ Ergänzt main um left,right=(file,old),(dest,new)
            if left in prev and left not in now and right in now and right not in prev:  # ↳ Prüft die Bedingung left in prev and left not in now and right in…
                prev[right]=prev.pop(left)  # ↳ Setzt prev[right] auf prev.pop(left)
        diff=[]  # ↳ Setzt diff auf []
        for key in sorted(set(prev)|set(now)):  # ↳ Steuert die Schleife mit key in sorted(set(prev)|set(now))
            before=prev.get(key);after=now.get(key)  # ↳ Setzt before auf prev.get(key);after=now.get(key)
            if before and before[-1]=='1' and (not after or not after[-1]):lost.append(key)  # ↳ Prüft die Bedingung before and before[-1]=='1' and (not after or…
            if not before or not after or list(map(str,after[3:]))!=before[3:]:  # ↳ Prüft die Bedingung not before or not after or…
                diff.append([*key,*(before[3:] if before else ['–']*3),*(after[3:] if after else ['–']*3)])  # ↳ Ruft diff.append auf.
        write(out/'Abdeckungsdelta.tsv',['Pfad','Symbol','Checks alt','TalTests alt','Vereinigung alt','Checks neu','TalTests neu','Vereinigung neu'],diff)  # ↳ Ruft write auf.
        summary['verlorene_Aufrufe']=lost  # ↳ Setzt summary['verlorene_Aufrufe'] auf lost
    print(summary)  # ↳ Gibt summary aus.
    (out/'Abdeckung.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')  # ↳ Ergänzt main um (out/'Abdeckung.json').write_text(js…
    if lost:raise SystemExit('Früher geprüfte Methoden ohne Aufruf')  # ↳ Prüft die Bedingung lost:raise SystemExit('Früher geprüfte Methoden…
if __name__=='__main__':main()  # ↳ Prüft die Bedingung __name__=='__main__':main()
