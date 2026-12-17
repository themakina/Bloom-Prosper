"""Measure routine entry coverage of the local test executables on a disposable source copy."""
import argparse, csv, io, json, os, sys, tempfile, subprocess as sp
from pathlib import Path
from bestand import reviewed_files,ROOT,git,rev,write,methods
SENSOR="""internal static class Eintrittsprobe{
    static bool[] status=new bool[COUNT];
    static Eintrittsprobe(){
        AppDomain.CurrentDomain.ProcessExit+=(_,_)=>File.WriteAllLines(
            Path.Combine(Environment.GetEnvironmentVariable("BLOOM_HITS")!,typeof(Eintrittsprobe).Assembly.GetName().Name+".txt"),
            Enumerable.Range(0,status.Length).Where(i=>status[i]).Select(i=>i.ToString()));
    }
    public static void Mark(int i){status[i]=true;}
}
"""
HEADERS=['Pfad','Symbol','Zeile','Checks','TalTests','Mindestens einmal']

def checked_table(path):
    """Use physical rows, preserving all six values. Reject duplicates before indexing."""
    with path.open(encoding='utf-8',newline='') as stream:
        lines=csv.reader(stream,delimiter='\t',strict=True)
        if next(lines,None)!=HEADERS: raise ValueError(f'Abdeckung: falsche Kopfzeile in {path.name}')
        table={}
        for number,row in enumerate(lines,2):
            valid=(len(row)==6 and row[0] and row[1] and row[2].isdecimal() and int(row[2])>0
                and all(v in {'0','1'} for v in row[3:]) and row[5]==max(row[3:5]))
            if not valid: raise ValueError(f'Abdeckung: ungültige Zeile {number} in {path.name}')
            key=tuple(row[:2])
            if key in table: raise ValueError(f'Abdeckung: doppeltes Symbol {key}')
            table[key]=row
        if not table: raise ValueError('Leere Abdeckungsmessung')
        return table

def compare_reports(expected,actual):
    before,after=checked_table(expected),checked_table(actual)
    if before!=after:
        key=next(k for k in sorted(before.keys()|after.keys()) if before.get(k)!=after.get(k))
        raise ValueError(f'Abdeckung geändert für {key}: {before.get(key)} → {after.get(key)}')

def measure(root,details):
    paths={str(p.relative_to(root).as_posix()):p.read_text(encoding='utf-8-sig') for name in ('Core','TalCore') for p in sorted((root/'native'/name).glob('*.cs'))}
    info=methods(paths)
    stamps=[(i,r) for i,r in enumerate(info) if r.get('insert') is not None]
    for name in ('Core','TalCore'):
        (root/'native'/name/'Messung.cs').write_text(SENSOR.replace('COUNT',str(len(info))).replace('Eintrittsprobe',name+'Eintrittsprobe'),encoding='utf-8')
    for file,raw in paths.items():
        # Roslyn offsets count UTF-16 units. Reverse edits preserve the original positions.
        edits=[]
        for i,r in stamps:
            if r['file']!=file:continue
            call='global::'+Path(file).parent.name+'Eintrittsprobe.Mark('+str(i)+');'
            pos,rhs=r['insert'],r['expression']
            if rhs is None:edits.append((pos,pos,call))
            else:
                statement=call+('' if r['skipReturn'] else 'return ')+rhs+';'
                if r['property']:statement='get{'+statement+'}'
                edits.append((pos,r['end'],'{'+statement+'}'))
        b=raw.encode('utf-16-le')
        for start,end,text in sorted(edits,reverse=True):b=b[:2*start]+text.encode('utf-16-le')+b[2*end:]
        (root/file).write_text(b.decode('utf-16-le'),encoding='utf-8')
    results=[]
    for tests,assembly in [('Checks','Bloom.Checks'),('TalTests','Tal.Tests')]:
        project=root/'native'/tests
        hits=root/('hits-'+assembly);hits.mkdir()
        with (details/(assembly+'.txt')).open('wb') as log:
            sp.run(['dotnet','build',project,'-m:1','-c','Release','-p:UseSharedCompilation=false','-v:q'],check=True,cwd=root,stdout=log,stderr=sp.STDOUT)
            sp.run(['dotnet',project/('bin/Release/net10.0/'+assembly+'.dll')],cwd=root,check=True,env={**os.environ,'BLOOM_HITS':str(hits)},stdout=log,stderr=sp.STDOUT)
        expected=['Bloom.Core']+(['Tal.Core'] if tests=='TalTests' else [])
        results.append(set(int(n) for lib in expected for n in (hits/(lib+'.txt')).read_text().splitlines()))
    rows=[(r['file'],r['symbol'],r['line'],int(i in results[0]),int(i in results[1]),int(i in set.union(*results))) for i,r in stamps]
    if len(set((row[0],row[1]) for row in rows))!=len(rows):raise ValueError('Mehrdeutige Symbole')
    return rows,len(info)-len(rows)
def main():
    p=argparse.ArgumentParser()
    p.add_argument('--out',required=True,type=Path)
    p.add_argument('--baseline',type=Path)
    a=p.parse_args()
    out=a.out.resolve();out.mkdir(parents=True,exist_ok=True)
    env=os.environ
    env.setdefault('DOTNET_PROCESSOR_COUNT','1')
    sp.run(['dotnet','build',ROOT/'native/Tools/Methoden','-c','Release','-m:1','-p:UseSharedCompilation=false','-v:q'],check=True)
    # Only the trusted, checked-out project is executed. No automatic execution of a new archive.
    with tempfile.TemporaryDirectory() as d:
        import shutil
        work=Path(d);src=Path.cwd()
        for folder in ('native/Core','native/TalCore','native/Checks','native/TalTests','tests/fixtures'):
            shutil.copytree(src/folder,work/folder,ignore=shutil.ignore_patterns('obj','bin'))
        shutil.copy2(src/'native/Directory.Build.props',work/'native')
        rows,skipped=measure(work,out)
    write(out/'Abdeckung.tsv',HEADERS,sorted(rows))
    summary={name:{'betreten':sum(r[-1] for r in rows if r[0].startswith('native/'+name+'/')),
        'messbar':sum(r[0].startswith('native/'+name+'/') for r in rows)} for name in ('Core','TalCore')}
    summary['ohne_Messpunkt']=skipped
    lost=[]
    if a.baseline:
        prev=checked_table(a.baseline)
        now={r[:2]:r for r in rows}
        # Compare actual calls at both ends of a reviewed signature change or move.
        # bestand.match additionally pins the source and destination token hashes.
        for file,old,_,dest,new,_ in reviewed_files():
            left,right=(file,old),(dest,new)
            if left in prev and left not in now and right in now and right not in prev:
                prev[right]=prev.pop(left)
        diff=[]
        for key in sorted(set(prev)|set(now)):
            before=prev.get(key);after=now.get(key)
            if before and before[-1]=='1' and (not after or not after[-1]):lost.append(key)
            if not before or not after or list(map(str,after[3:]))!=before[3:]:
                diff.append([*key,*(before[3:] if before else ['–']*3),*(after[3:] if after else ['–']*3)])
        write(out/'Abdeckungsdelta.tsv',['Pfad','Symbol','Checks alt','TalTests alt','Vereinigung alt','Checks neu','TalTests neu','Vereinigung neu'],diff)
        summary['verlorene_Aufrufe']=lost
    print(summary)
    (out/'Abdeckung.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    if lost:raise SystemExit('Früher geprüfte Methoden ohne Aufruf')
if __name__=='__main__':main()
