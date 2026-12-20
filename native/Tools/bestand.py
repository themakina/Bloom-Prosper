"""Vergleiche zwei eingecheckte Quellen. Roslyn parst Daten, kein Checkout des Vergleichsstands."""  # ↳ Ergänzt den aktuellen Ausdruck um """Vergleiche zwei eingecheckte…
import argparse, csv, io, json, os, re, subprocess as sp, sys  # ↳ Bindet argparse, csv, io, json, os, re, subprocess as… ein.
from collections import Counter, defaultdict  # ↳ Bindet collections import Counter, defaultdict ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
ROOT=Path(__file__).resolve().parents[2]  # ↳ Setzt ROOT auf Path(__file__).resolve().parents[2…
def git(*a,repo=ROOT):  # ↳ Definiert die Funktion git
    return sp.check_output(['git','-C',str(repo),*a])  # ↳ Liefert sp.check_output(['git','-C',str(repo),*a])
def rev(value):  # ↳ Definiert die Funktion rev
    return git('rev-parse','--verify','--end-of-options',value+'^{commit}').decode().strip()  # ↳ Liefert git('rev-parse','--verify','--end-of-options',va…
def history_hint(repo=ROOT):  # ↳ Sucht nach einem Abbruch die zwei bekannten Ursachen in der Git-Geschichte des Klons.
    """Nennt einen flachen Klon oder Freigabe-Tags, die von origin abweichen, samt Abhilfe. Sonst bleibt der Text leer."""  # ↳ Beschreibt, wann ein Hinweis entsteht.
    try:  # ↳ Ohne Git oder außerhalb eines Klons gibt es keinen zusätzlichen Hinweis.
        shallow=git('rev-parse','--is-shallow-repository',repo=repo).decode().strip()=='true'  # ↳ Ein flacher Klon kennt ältere Commits nicht, git show und merge-base scheitern dort oder antworten falsch.
    except (OSError,sp.CalledProcessError):  # ↳ Behandelt einen fehlenden Klon wie einen fehlenden Befund.
        return ''  # ↳ Die ursprüngliche Meldung bleibt dann allein stehen.
    if shallow:  # ↳ Prüft den flachen Klon zuerst, denn ohne Geschichte sagt auch ein Tagvergleich wenig.
        return 'Hinweis: Der Klon ist flach, ältere Commits fehlen. Abhilfe: git fetch --unshallow origin und git fetch --force --tags origin, dann erneut prüfen.'  # ↳ Nennt beide Befehle in der nötigen Reihenfolge.
    try:  # ↳ Der Vergleich mit origin braucht eine Verbindung.
        remote=sp.run(['git','-C',str(repo),'ls-remote','--tags','origin','refs/tags/release-*'],capture_output=True,check=True,timeout=30,env={**os.environ,'GIT_TERMINAL_PROMPT':'0'}).stdout.decode()  # ↳ Liest die Freigabe-Tags auf origin, ohne nach Zugangsdaten zu fragen.
    except (OSError,sp.SubprocessError):  # ↳ Ohne Verbindung oder ohne origin entfällt der Tagvergleich.
        return ''  # ↳ Die ursprüngliche Meldung bleibt dann allein stehen.
    wanted={}  # ↳ Sammelt je Freigabe-Tag den Commit auf origin.
    for line in remote.splitlines():  # ↳ Jede Zeile nennt Objekt und Tag, ein annotierter Tag zusätzlich seinen Commit mit ^{}.
        sha,_,ref=line.partition('\t')  # ↳ Trennt Objektkennung und Tagnamen.
        if ref.endswith('^{}'): wanted[ref[:-3]]=sha  # ↳ Beim annotierten Tag zählt der aufgelöste Commit, nicht das Tagobjekt.
        else: wanted.setdefault(ref,sha)  # ↳ Ein einfacher Tag zeigt direkt auf seinen Commit.
    local={}  # ↳ Sammelt dieselben Angaben im eigenen Klon.
    for line in git('for-each-ref','--format=%(refname) %(objectname) %(*objectname)','refs/tags/release-*',repo=repo).decode().splitlines():  # ↳ %(*objectname) ist beim annotierten Tag der aufgelöste Commit.
        ref,obj,*peeled=line.split()  # ↳ Ein einfacher Tag hat keinen aufgelösten Eintrag.
        local[ref]=peeled[0] if peeled else obj  # ↳ Verglichen werden immer Commits.
    stale=[f"{ref[10:]} lokal {local.get(ref,'fehlt')[:12]}, origin {sha[:12]}" for ref,sha in sorted(wanted.items()) if local.get(ref)!=sha]  # ↳ Nennt jeden Tag, der lokal fehlt oder auf einen anderen Commit zeigt.
    if not stale:  # ↳ Stimmen alle Freigabe-Tags überein, liegt die Ursache woanders.
        return ''  # ↳ Kein zusätzlicher Hinweis.
    return 'Hinweis: Freigabe-Tags weichen von origin ab ('+'; '.join(stale)+'). Abhilfe: git fetch --force --tags origin, dann erneut prüfen.'  # ↳ git fetch --tags allein überschreibt einen geänderten Tag nicht.
def show_history_hint():  # ↳ Gibt den Hinweis zur Git-Geschichte unter einer Fehlermeldung aus, falls es einen gibt.
    hint=history_hint()  # ↳ Fragt origin erst nach einem Fehler an, ein erfolgreicher Lauf bleibt ohne Netzzugriff.
    if hint: print(hint,file=sys.stderr)  # ↳ Steht direkt unter der ursprünglichen Meldung.
def explain_failures():  # ↳ Ergänzt einen unerwarteten Abbruch des Werkzeugs um den Hinweis zur Git-Geschichte.
    previous=sys.excepthook  # ↳ Die bisherige Ausgabe des Abbruchs bleibt erhalten.
    def hook(kind,error,trace):  # ↳ Läuft nur, wenn ein Fehler das Werkzeug beendet.
        previous(kind,error,trace)  # ↳ Zeigt zuerst die ursprüngliche Meldung samt Aufrufkette.
        if not issubclass(kind,KeyboardInterrupt): show_history_hint()  # ↳ Nach einem Abbruch von Hand bleibt origin unberührt.
    sys.excepthook=hook  # ↳ Gilt für den ganzen Prozess des Werkzeugs.
def tree(ref):  # ↳ Definiert die Funktion tree
    result={}  # ↳ Setzt result auf {}
    for s in git('ls-tree','-r','-z',ref).split(b'\0'):  # ↳ Steuert die Schleife mit s in git('ls-tree','-r','-z',ref).split(b'\0')
        if not s: continue  # ↳ Prüft die Bedingung not s: continue
        metadata,name=s.split(b'\t',1)  # ↳ Ergänzt tree um metadata,name=s.split(b'\t',1)
        result[name.decode()]=metadata.split()[2].decode()  # ↳ Setzt result[name.decode()] auf metadata.split()[2].decode()
    return result  # ↳ Liefert result
def project_references(file, content, read):  # ↳ Definiert die Funktion project_references
    """Liest direkte und gemeinsame Projektverweise ohne MSBuild auszuführen."""  # ↳ Ergänzt project_references um """Liest direkte und gemeinsame…
    from pathlib import PurePosixPath  # ↳ Bindet pathlib import PurePosixPath ein.
    import posixpath  # ↳ Bindet posixpath ein.
    from xml.etree import ElementTree  # ↳ Bindet xml.etree import ElementTree ein.
    def relative(path):  # ↳ Definiert die Funktion relative
        result=posixpath.normpath(posixpath.join(posixpath.dirname(file),path.replace(chr(92),'/')))  # ↳ Setzt result auf posixpath.normpath(posixpath.join(…
        if result.startswith('../') or PurePosixPath(result).is_absolute():  # ↳ Prüft die Bedingung result.startswith('../') or…
            raise ValueError('Projektverweis außerhalb des Bestands '+result)  # ↳ Bricht mit ValueError('Projektverweis außerhalb des… ab.
        return result  # ↳ Liefert result
    project=ElementTree.fromstring(content)  # ↳ Setzt project auf ElementTree.fromstring(content)
    nodes=[project]  # ↳ Setzt nodes auf [project]
    for node in project.iter('Import'):  # ↳ Steuert die Schleife mit node in project.iter('Import')
        if node.get('Project')=='../Probe.props':  # ↳ Prüft die Bedingung node.get('Project')=='../Probe.props'
            nodes.append(ElementTree.fromstring(read(relative(node.attrib['Project']))))  # ↳ Ruft nodes.append auf.
    return sorted(relative(ref.attrib['Include']) for root in nodes for ref in root.iter('ProjectReference'))  # ↳ Liefert sorted(relative(ref.attrib['Include']) for root…

def sources(files):  # ↳ Definiert die Funktion sources
    chosen={k:v for k,v in files.items() if k.endswith(('.cs','.json','.psv','.tsv','.csproj','.props','.tscn','.tres','FEATURE_REGISTRY.md','FEATURE_REGISTRY-0.2.0.md'))}  # ↳ Setzt chosen auf {k:v for k,v in files.items() if…
    buf=io.BytesIO(sp.check_output(['git','cat-file','--batch'],cwd=ROOT,input=''.join(v+'\n' for v in chosen.values()).encode()))  # ↳ Setzt buf auf io.BytesIO(sp.check_output(['git'…
    result={}  # ↳ Setzt result auf {}
    for name,obj in chosen.items():  # ↳ Steuert die Schleife mit name,obj in chosen.items()
        key,kind,size=buf.readline().decode().split()  # ↳ Ergänzt sources um key,kind,size=buf.readline().decode(…
        if key!=obj or kind!='blob': raise ValueError(name)  # ↳ Prüft die Bedingung key!=obj or kind!='blob': raise ValueError(name)
        result[name]=buf.read(int(size)).decode('utf-8-sig')  # ↳ Setzt result[name] auf buf.read(int(size)).decode('utf-8-…
        if buf.read(1)!=b'\n':raise ValueError(name)  # ↳ Prüft die Bedingung buf.read(1)!=b'\n':raise ValueError(name)
    return result  # ↳ Liefert result
def methods(src):  # ↳ Definiert die Funktion methods
    code={k:v for k,v in src.items() if k.endswith('.cs')}  # ↳ Setzt code auf {k:v for k,v in src.items() if…
    return json.loads(sp.check_output(['dotnet',str(ROOT/'native/Tools/Methoden/bin/Release/net11.0/Methoden.dll')],input=json.dumps(code).encode()))  # ↳ Liefert json.loads(sp.check_output(['dotnet',str(ROOT/'n…
REFERENCES=ROOT/'native/Tools/Methoden/Referenzen'  # ↳ Gemeinsamer Ort der geprüften Pfad- und Signaturwechsel.
def decimal_renames():  # ↳ Definiert die Funktion decimal_renames
    # Reviewed 0.2.0.8 → 0.2.0.9 signatures. No fuzzy mapping or wildcard matches.
    with (REFERENCES/'Dezimalwechsel-0209.tsv').open(encoding='utf-8') as f:  # ↳ Begrenzt die Lebensdauer von (REFERENCES/'Dezimalwechsel-0209.tsv').op…
        rows=list(csv.reader(f,delimiter='\t'))[1:]  # ↳ Setzt rows auf list(csv.reader(f,delimiter='\t'))…
    if len({(r[0],r[1]) for r in rows})!=len(rows) or len({(r[0],r[3]) for r in rows})!=len(rows):  # ↳ Prüft die Bedingung len({(r[0],r[1]) for r in rows})!=len(rows) or…
        raise ValueError('Mehrdeutige Zuordnung')  # ↳ Bricht mit ValueError('Mehrdeutige Zuordnung') ab.
    for file,old,ho,new,hn in rows:  # ↳ Steuert die Schleife mit file,old,ho,new,hn in rows
        if old==new or old!=new.replace('decimal','int'):  # ↳ Prüft die Bedingung old==new or old!=new.replace('decimal','int')
            raise ValueError('Keine numerische Migration')  # ↳ Bricht mit ValueError('Keine numerische Migration') ab.
        yield file,old,ho,new,hn  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.

def village_moves():  # ↳ Definiert die Funktion village_moves
    # Preserve the three local functions verbatim across the layout-version split.
    with (REFERENCES/'Ortswechsel-0210.tsv').open(encoding='utf-8') as f:  # ↳ Begrenzt die Lebensdauer von (REFERENCES/'Ortswechsel-0210.tsv').open(…
        rows=list(csv.reader(f,delimiter='\t'))[1:]  # ↳ Setzt rows auf list(csv.reader(f,delimiter='\t'))…
    names=['Draw(int)','Rotate(Cell)','Add(string,int,int,int,int)']  # ↳ Setzt names auf ['Draw(int)','Rotate(Cell)','Add(s…
    if len(rows)!=len(names):raise ValueError('Ortswechsel unvollständig')  # ↳ Prüft die Bedingung len(rows)!=len(names):raise…
    for (file,old,ho,new,hn),name in zip(rows,names):  # ↳ Steuert die Schleife mit file,old,ho,new,hn),name in zip(rows,names)
        if (file!='native/TalCore/Valley.cs' or old!='Tal.Valley.Create(uint,string,bool).'+name  # ↳ Prüft die Bedingung (file!='native/TalCore/Valley.cs' or…
            or new!='Tal.Valley.Populate(uint,string,bool,int).'+name or ho!=hn or not re.fullmatch('[0-9A-F]{64}',ho)):  # ↳ Ergänzt village_moves um or…
            raise ValueError('Verschiebung im Ortskern nicht identisch')  # ↳ Bricht mit ValueError('Verschiebung im Ortskern nicht… ab.
        yield file,old,ho,new,hn  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.

def route_moves():  # ↳ Definiert die Funktion route_moves
    # 0.2.0.13 → .14. Same local A* walk and partial step, now also used for
    # comparing equipment. Scope, path and complete token hash must all match.
    for name,digest in [  # ↳ Steuert die Schleife mit name,digest in [
        ('Append(Cell,double)','DA022B6CBCD33B472B0F90D6E5664CA0CFA7C80C6FE4A6712F93F265D3D11266'),  # ↳ Ergänzt route_moves um ('Append(Cell,double)','DA022B6CBCD3…
        ('Visit(Cell)','12ACFEF5E90A239AA48D7385A0CCB517FB49E404D9270632ABD6A48135CFDB52')  # ↳ Ergänzt route_moves um ('Visit(Cell)','12ACFEF5E90A239AA48D…
    ]:  # ↳ Ende von route_moves
        yield ('native/TalCore/GardenRun.cs','Tal.GardenRun.Trace(List < TaskOrder >,bool).'+name,digest,  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
               'Tal.GardenRun.Project(List < TaskOrder >,bool,int,int).'+name,digest)  # ↳ Ergänzt route_moves um 'Tal.GardenRun.Project(List <…

def water_moves():  # ↳ Definiert die Funktion water_moves
    # 0.2.0.14 → .15. The final parameter reserves a lake before growing woodland.
    # Loading pre-lake towns uses the earlier generation order (lake=False).
    file='native/TalCore/Valley.cs'  # ↳ Setzt file auf 'native/TalCore/Valley.cs'
    old='Tal.Valley.Populate(uint,string,bool,int)'  # ↳ Setzt old auf 'Tal.Valley.Populate(uint,string,b…
    new='Tal.Valley.Populate(uint,string,bool,int,bool)'  # ↳ Setzt new auf 'Tal.Valley.Populate(uint,string,b…
    yield (file,old,'9B0D50D9022E4A55AB8D45B61C7AACE0ED668916387C52197B3111EBB9CAA543',  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
           new,'EB22E4E5711497A56F0CB111CE802CE0A6245768A7A09FF4CC6C6D2AC9738390')  # ↳ Ergänzt water_moves um new,'EB22E4E5711497A56F0CB111CE802CE…
    for path,_,_,child,digest in village_moves():  # ↳ Steuert die Schleife mit path,_,_,child,digest in village_moves()
        if path!=file or not child.startswith(old+'.'):raise ValueError('Unbekannter Ortsgenerator')  # ↳ Prüft die Bedingung path!=file or not…
        yield file,child,digest,new+child[len(old):],digest  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.

def cultivar_moves():  # ↳ Definiert die Funktion cultivar_moves
    # 0.2.0.16 → .17. The optional profile controls crown size and fruit colour.
    # Fruit() takes the tint. Plant now receives the validated order key (empty for older saplings).
    yield ('native/Tal/OrchardTree.cs', 'Tal.OrchardTree.Model(int,int,int,int,bool).Surface(string,ArrayMesh,int)', '6524C00C713B30DB2625C5B0D4FE2FBC3F2BAE379985446DFA7ADE8289F090E8', 'Tal.OrchardTree.Model(int,int,int,int,bool,OrchardSpec ?).Surface(string,ArrayMesh,int)', '6524C00C713B30DB2625C5B0D4FE2FBC3F2BAE379985446DFA7ADE8289F090E8')  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    yield ('native/Tal/OrchardTree.cs', 'Tal.OrchardTree.Fruit()', 'A2388C4053920E9C8332CB563C7865999F9886FF46855D1A6459B6D87861B521', 'Tal.OrchardTree.Fruit(string)', '5E41220AA15DF8F79F1377D9700156041A6095DCC2EE91BAD31A853E37CF424C')  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    yield ('native/TalCore/Orchard.cs', 'Tal.Valley.Plant(Cell)', 'E9952AFA14FA052F16D9937BA7C5BD4F3B793E30428A29DBC855858A5C8309C5', 'Tal.Valley.Plant(Cell,string)', '27937FDAABD3F4E8F1647C788BF0289A8DC4030F5F78407C5DC7E1838B4BFCE2')  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.

def logistics_signatures():  # ↳ Definiert die Funktion logistics_signatures
    # 0.2.0.17 → .18. Optional recipient (0 = automatic). Cooling and
    # compost are nullable sections on the original content definition.
    yield ('native/TalCore/Activity.cs', 'Tal.Valley.PriceTrade(int,string,int,int,bool,Offer ?,decimal)', '7F9E026BEB1D6FFB18494244CA5496E97A74B68681563699A76BFDBCC3F0D29F', 'Tal.Valley.PriceTrade(int,string,int,int,bool,Offer ?,decimal,int)', '6CB6BBA3AD071A992330FE3C366CECC6E0D5CB0D67E3ECE3723B9A1C30972925')  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    yield ('native/TalCore/BloomContent.cs', 'Tal.ContentCard.ctor(string,string,string,string [  ],string,string,OrchardSpec ?,ContainerSpec ?,CookingSpec ?,MachineSpec ?,AttachmentSpec ?)', '0A8D5B609DA70E333A42687F56531494A5C1754952552B4F2CF29879E098362E', 'Tal.ContentCard.ctor(string,string,string,string [  ],string,string,OrchardSpec ?,ContainerSpec ?,CookingSpec ?,MachineSpec ?,AttachmentSpec ?,CoolingSpec ?,CompostSpec ?)', '8CEE50A42050A8842215E0B0B23EC2411FE9BB8CE7C799ADA2585F58031A7637')  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.

def reviewed_changes():  # ↳ Definiert die Funktion reviewed_changes
    yield from logistics_signatures()  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    yield from cultivar_moves()  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    yield from decimal_renames()  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    yield from village_moves()  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    yield from route_moves()  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    yield ('native/TalCore/CircularWalk.cs','Tal.CircularWalk.Middle(Cell)','EB3A0A251FFEF4110630D84CC2A59BBAF8D81C14BC61D6E02BE148396FD40B4C','Tal.CircularWalk.Position(Cell,FinePoint ?)','0A121233FB52CBB00D91F51D8B5C4AC0142BD0C661D88671B67D20FDDA1B9F7E')  # ↳ BP-015.01 ergänzt die bisherige Feldmitte um zwei optionale Zentimeterwerte. Ohne Versatz gelten unverändert 50 und 50.
    yield from water_moves()  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.

def reviewed_files():  # ↳ Definiert die Funktion reviewed_files
    for file,old,ho,new,hn in reviewed_changes():  # ↳ Steuert die Schleife mit file,old,ho,new,hn in reviewed_changes()
        yield file,old,ho,file,new,hn  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    for version,count in [('0219',5),('0221',4),('0222',1)]:  # ↳ Steuert die Schleife mit version,count in…
        with (REFERENCES/f'Pruefwechsel-{version}.tsv').open(encoding='utf-8') as src:  # ↳ Begrenzt die Lebensdauer von (REFERENCES/f'Pruefwechsel-{version}.tsv'…
            rows=list(csv.reader(src,delimiter='\t'))[1:]  # ↳ Setzt rows auf list(csv.reader(src,delimiter='\t'…
        if len(rows)!=count or any(len(row)!=6 for row in rows) or any(  # ↳ Prüft die Bedingung len(rows)!=count or any(len(row)!=6 for row in…
                len({tuple(r[i:i+2]) for r in rows})!=count for i in (0,3)):  # ↳ Ruft len auf.
            raise ValueError('Mehrdeutiger Prüfwechsel '+version)  # ↳ Bricht mit ValueError('Mehrdeutiger Prüfwechsel '+version) ab.
        for row in rows:  # ↳ Steuert die Schleife mit row in rows
            if not all(re.fullmatch('[A-F0-9]{64}',row[i]) for i in (2,5)):  # ↳ Prüft die Bedingung not all(re.fullmatch('[A-F0-9]{64}',row[i]) for…
                raise ValueError('Ungültiger Tokenhash '+version)  # ↳ Bricht mit ValueError('Ungültiger Tokenhash '+version) ab.
            yield row  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.

def match(a,b):  # ↳ Definiert die Funktion match
    # First match the full symbol within its file. Pair a move only if unambiguous in both snapshots.
    left=set(range(len(a)));right=set(range(len(b)));visits=[]  # ↳ Setzt left auf set(range(len(a)));right=set(range…
    for fields in [('file','symbol','hash'),('file','symbol'),('symbol','hash'),('symbol',)]:  # ↳ Steuert die Schleife mit fields in…
        def index(items,subset):  # ↳ Definiert die Funktion index
            r=defaultdict(list)  # ↳ Setzt r auf defaultdict(list)
            for i in sorted(subset): r[tuple(items[i][f] for f in fields)].append(i)  # ↳ Steuert die Schleife mit i in sorted(subset): r[tuple(items[i][f] for f…
            return r  # ↳ Liefert r
        x,y=index(a,left),index(b,right)  # ↳ Ergänzt index um x,y=index(a,left),index(b,right)
        for k in sorted(x.keys()&y.keys()):  # ↳ Steuert die Schleife mit k in sorted(x.keys()&y.keys())
            if len(x[k])!=len(y[k]) and len(fields)>1:continue  # ↳ Prüft die Bedingung len(x[k])!=len(y[k]) and len(fields)>1:continue
            if len(fields)<3 and len(x[k])+len(y[k])!=2:continue  # ↳ Prüft die Bedingung len(fields)<3 and…
            for i,j in zip(x[k],y[k]):  # ↳ Steuert die Schleife mit i,j in zip(x[k],y[k])
                left.remove(i);right.remove(j)  # ↳ Ruft left.remove auf.
                moved=a[i]['file']!=b[j]['file']  # ↳ Setzt moved auf a[i]['file']!=b[j]['file']
                same=a[i]['hash']==b[j]['hash']  # ↳ Setzt same auf a[i]['hash']==b[j]['hash']
                label=('verschoben' if same else 'verschoben und geändert') if moved else ('unverändert' if same else 'geändert')  # ↳ Setzt label auf ('verschoben' if same else…
                visits.append((label,a[i],b[j]))  # ↳ Ruft visits.append auf.
    for file,old,ho,dest,new,hn in reviewed_files():  # ↳ Steuert die Schleife mit file,old,ho,dest,new,hn in reviewed_files()
        src=[i for i in left if (a[i]['file'],a[i]['symbol'],a[i]['hash'])==(file,old,ho)]  # ↳ Setzt src auf [i for i in left if…
        dst=[j for j in right if (b[j]['file'],b[j]['symbol'],b[j]['hash'])==(dest,new,hn)]  # ↳ Setzt dst auf [j for j in right if…
        if len(src)==len(dst)==1:  # ↳ Prüft die Bedingung len(src)==len(dst)==1
            i,j=src[0],dst[0]  # ↳ Ergänzt index um i,j=src[0],dst[0]
            visits.append(('verschoben' if ho==hn else 'Signatur geändert',a[i],b[j]))  # ↳ Ruft visits.append auf.
            left.remove(i)  # ↳ Ruft left.remove auf.
            right.remove(j)  # ↳ Ruft right.remove auf.
    for i in sorted(left):  # ↳ Steuert die Schleife mit i in sorted(left)
        # A body with another name is a clue, never a proof of equivalence.
        near=[b[j] for j in sorted(right) if a[i]['body'] and a[i]['body']==b[j]['body']]  # ↳ Setzt near auf [b[j] for j in sorted(right) if…
        visits.append(('nicht zugeordnet',a[i],{'hint':near[0]['symbol'] if len(near)==1 else ''}))  # ↳ Ruft visits.append auf.
    visits.extend(('neu',{},b[j]) for j in sorted(right))  # ↳ Ruft visits.extend auf.
    return sorted(visits,key=lambda r:((r[1] or r[2])['file'],(r[1] or r[2])['line']))  # ↳ Liefert sorted(visits,key=lambda r:((r[1] or…
def write(path,headers,rows):  # ↳ Definiert die Funktion write
    with path.open('w',encoding='utf-8',newline='') as f:  # ↳ Begrenzt die Lebensdauer von path.open('w',encoding='utf-8',newline='') as f
        w=csv.writer(f,delimiter='\t',lineterminator='\n');w.writerow(headers)  # ↳ Setzt w auf csv.writer(f,delimiter='\t',linete…
        for row in rows:w.writerow([v if v not in ('',None) else '–' for v in row])  # ↳ Steuert die Schleife mit row in rows:w.writerow([v if v not in ('',None)…
def kind(name):  # ↳ Definiert die Funktion kind
    if re.search(r'(?:/Checks/|Tests/|Checks\.cs|Playthrough\.cs|Smoke\.cs|^tests/|/check_)',name):return 'Tests'  # ↳ Prüft die Bedingung re.search(r'(?:/Checks/|Tests/|Checks\.cs|Playth…
    if re.search(r'(?i)animat|/(Person|Wildlife|Birds|Animals)\.cs',name):return 'Animation'  # ↳ Prüft die Bedingung re.search(r'(?i)animat|/(Person|Wildlife|Birds|A…
    if re.search(r'(?i)\.(glb|gltf|jpg|webp|png|svg|tres|tscn|res|gdshader|blend|obj|material|import|woff2?)$|/Tal/(Landscape|WorldView|Crops|Buildings|Water|Meshes|Geometry|Materials)',name):return 'Grafik'  # ↳ Prüft die Bedingung re.search(r'(?i)\.(glb|gltf|jpg|webp|png|svg|tre…
    if re.search(r'(?i)catalog|buyers|content|daten|katalog|inhalte/|talcore/Flora/',name):return 'Inhalt'  # ↳ Prüft die Bedingung re.search(r'(?i)catalog|buyers|content|daten|kat…
    if re.search(r'(?i)registr|Anforder|Quellen\.tsv|Nachweise|MECHANIKEN|MIGRATION_MATRIX',name):return 'Register'  # ↳ Prüft die Bedingung re.search(r'(?i)registr|Anforder|Quellen\.tsv|Na…
    if re.search(r'(?i)save|store|profiles|fixtures|\.bloom',name):return 'Spielstand'  # ↳ Prüft die Bedingung re.search(r'(?i)save|store|profiles|fixtures|\.b…
    return 'C#' if name.endswith('.cs') else 'Sonstiges'  # ↳ Liefert 'C#' if name.endswith('.cs') else 'Sonstiges'
def changes(a,b):  # ↳ Definiert die Funktion changes
    raw=iter(git('diff','--name-status','-z','--find-renames=55%',a,b,'--').split(b'\0'))  # ↳ Setzt raw auf iter(git('diff','--name-status','-…
    for code in raw:  # ↳ Steuert die Schleife mit code in raw
        if not code:break  # ↳ Prüft die Bedingung not code:break
        op=code.decode();path=next(raw).decode()  # ↳ Setzt op auf code.decode();path=next(raw).decod…
        yield op,kind(path),'' if op=='A' else path,next(raw).decode() if op.startswith('R') else '' if op=='D' else path  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
def inventory(src):  # ↳ Definiert die Funktion inventory
    out={}  # ↳ Setzt out auf {}
    for k,data in src.items():  # ↳ Steuert die Schleife mit k,data in src.items()
        if k.startswith('native/TalCore/Inhalte/') and k.endswith('.json'):  # ↳ Prüft die Bedingung k.startswith('native/TalCore/Inhalte/') and…
            blob=json.loads(data)  # ↳ Setzt blob auf json.loads(data)
            if k.endswith('/Quellen.json'):  # ↳ Prüft die Bedingung k.endswith('/Quellen.json')
                for source,value in blob.items():out['Beleg',source]=value  # ↳ Steuert die Schleife mit source,value in…
            else:  # ↳ Verarbeitet den übrigen Fall.
                entries=blob.pop('entries')  # ↳ Setzt entries auf blob.pop('entries')
                out['Katalog',blob['id']]=json.dumps(blob,ensure_ascii=False,sort_keys=True)  # ↳ Ergänzt inventory um out['Katalog',blob['id']]=json.dumps…
                for entry in entries:  # ↳ Steuert die Schleife mit entry in entries
                    token=('Stammdaten',entry['id'])  # ↳ Setzt token auf ('Stammdaten',entry['id'])
                    if token in out:raise ValueError('Doppelte ID '+entry['id'])  # ↳ Prüft die Bedingung token in out:raise ValueError('Doppelte ID…
                    out[token]=json.dumps(entry,ensure_ascii=False,sort_keys=True)  # ↳ Setzt out[token] auf json.dumps(entry,ensure_ascii=Fals…
        if k.endswith(('/catalog.json','/buyers.json')):  # ↳ Prüft die Bedingung k.endswith(('/catalog.json','/buyers.json'))
            def flatten(obj,path):  # ↳ Definiert die Funktion flatten
                if isinstance(obj,dict) and obj:  # ↳ Prüft die Bedingung isinstance(obj,dict) and obj
                    for key,v in obj.items():flatten(v,path+'/'+key)  # ↳ Steuert die Schleife mit key,v in obj.items():flatten(v,path+'/'+key)
                else:out['Inhalt',k+path]=json.dumps(obj,ensure_ascii=False,sort_keys=True)  # ↳ Verarbeitet den übrigen Fall.
            flatten(json.loads(data),'')  # ↳ Ruft flatten auf.
        if k.endswith(('FEATURE_REGISTRY.md','FEATURE_REGISTRY-0.2.0.md')):  # ↳ Prüft die Bedingung k.endswith(('FEATURE_REGISTRY.md','FEATURE_REGIS…
            for m in re.finditer(r'(?m)^\|[ \t]*\**([A-Z]{1,5}\d{0,2}-\d{2,6})\**[ \t]*\|[ \t]*([^|\n]+)',data):  # ↳ Steuert die Schleife mit m in re.finditer(r'(?m)^\|[…
                out['Quelle',m[1]]=m[2].strip()  # ↳ Ergänzt flatten um out['Quelle',m[1]]=m[2].strip()
        if k.endswith('Anforderungen.psv'):  # ↳ Prüft die Bedingung k.endswith('Anforderungen.psv')
            for line in data.splitlines():  # ↳ Steuert die Schleife mit line in data.splitlines()
                if re.match(r'^\d{3} ',line):out['Thema','BP-'+line[:3]]=line[4:]  # ↳ Prüft die Bedingung re.match(r'^\d{3}…
        if k.endswith('Quellen.tsv'):  # ↳ Prüft die Bedingung k.endswith('Quellen.tsv')
            for row in csv.DictReader(io.StringIO(data),delimiter='\t'):out['Zuordnung',row['Original']]=row['Thema']  # ↳ Steuert die Schleife mit row in…
    return out  # ↳ Liefert out
def metrics(src,methods):  # ↳ Definiert die Funktion metrics
    cs=[v for k,v in src.items() if k.endswith('.cs')]  # ↳ Setzt cs auf [v for k,v in src.items() if…
    inv=Counter(key[0] for key in inventory(src))  # ↳ Setzt inv auf Counter(key[0] for key in…
    return dict(cs=len(cs),zeilen=sum(len(v.splitlines()) for v in cs),methoden=len(methods),  # ↳ Liefert dict(cs=len(cs),zeilen=sum(len(v.splitlines())…
        testmethoden=sum(kind(m['file'])=='Tests' for m in methods),  # ↳ Setzt testmethoden auf sum(kind(m['file'])=='Tests' for…
        pruefstellen=sum(len(re.findall(r'\b(?:Must|Assert|Check|Require|Expect|True|Equal)\s*\(',v)) for k,v in src.items() if kind(k)=='Tests'),  # ↳ Setzt pruefstellen auf sum(len(re.findall(r'\b(?:Must|Ass…
        inventar=dict(inv))  # ↳ Setzt inventar auf dict(inv))
def main():  # ↳ Definiert die Funktion main
    parser=argparse.ArgumentParser()  # ↳ Setzt parser auf argparse.ArgumentParser()
    parser.add_argument('--base',required=True);parser.add_argument('--head',default='HEAD')  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--out',type=Path,required=True)  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--compare-only',action='store_true',help='Reiner Archivvergleich, erteilt keine Freigabe')  # ↳ Ruft parser.add_argument auf.
    args=parser.parse_args();a,b=rev(args.base),rev(args.head)  # ↳ Setzt args auf parser.parse_args();a,b=rev(args.b…
    common=git('merge-base',a,b).decode().strip()  # ↳ Setzt common auf git('merge-base',a,b).decode().str…
    delta=list(map(int,git('rev-list','--left-right','--count',a+'...'+b).split()))  # ↳ Setzt delta auf list(map(int,git('rev-list','--lef…
    out=args.out;out.mkdir(exist_ok=True,parents=True)  # ↳ Setzt out auf args.out;out.mkdir(exist_ok=True,p…
    sp.run(['dotnet','build',str(ROOT/'native/Tools/Methoden'),'-c','Release','-m:1','-p:UseSharedCompilation=false','-v:q'],check=True)  # ↳ Ruft sp.run auf.
    ta,tb=map(tree,(a,b));s,t=map(sources,(ta,tb));x,y=map(methods,(s,t))  # ↳ Ergänzt main um ta,tb=map(tree,(a,b));s,t=map(source…
    diff=list(changes(a,b));visits=match(x,y)  # ↳ Setzt diff auf list(changes(a,b));visits=match(x…
    write(out/'Dateien.tsv',['Git','Bereich','Früher','Heute','Blob alt','Blob neu'],[(op,c,u,v,ta.get(u),tb.get(v)) for op,c,u,v in diff])  # ↳ Ruft write auf.
    def entry(z):return [z.get(k) for k in ('file','line','symbol','hash')]  # ↳ Definiert die Funktion entry
    write(out/'Methoden.tsv',['Befund','Quelldatei alt','Zeile alt','Symbol alt','Tokenhash alt','Quelldatei neu','Zeile neu','Symbol neu','Tokenhash neu','Kandidat ohne Nachweis'],  # ↳ Ruft write auf.
        ([k,*entry(m),*entry(n),n.get('hint')] for k,m,n in visits))  # ↳ Ergänzt entry um ([k,*entry(m),*entry(n),n.get('hint'…
    if sum(bool(m) for _,m,n in visits)!=len(x) or sum('file' in n for _,m,n in visits)!=len(y):raise ValueError('Symbolverlust')  # ↳ Prüft die Bedingung sum(bool(m) for _,m,n in visits)!=len(x) or…
    u,v=inventory(s),inventory(t)  # ↳ Ergänzt entry um u,v=inventory(s),inventory(t)
    items=[(cat,key,u.get((cat,key)),v.get((cat,key))) for cat,key in sorted(u.keys()|v.keys()) if u.get((cat,key))!=v.get((cat,key))]  # ↳ Setzt items auf [(cat,key,u.get((cat,key)),v.get((…
    write(out/'Daten.tsv',['Bereich','Schlüssel','Alt','Neu'],items)  # ↳ Ruft write auf.
    blockers=[]  # ↳ Setzt blockers auf []
    if common!=a:blockers.append('Kein Nachfolger des freigegebenen Stands')  # ↳ Prüft die Bedingung common!=a:blockers.append('Kein Nachfolger des…
    blockers.extend('Symbol fehlt '+m['file']+' '+m['symbol'] for label,m,n in visits if label=='nicht zugeordnet')  # ↳ Ruft blockers.extend auf.
    blockers.extend('Datenverlust oder Quelltextänderung '+key for cat,key,old,new in items if old and (not new or cat=='Quelle'))  # ↳ Ruft blockers.extend auf.
    blockers.extend('Bestandsdatei fehlt '+old for op,c,old,new in diff if op=='D' and (c!='Sonstiges' or old.endswith(('.cs','.csproj','.gd','.py','.ps1'))))  # ↳ Ruft blockers.extend auf.
    report=dict(basis=a,stand=b,gemeinsam=common,exklusiv=delta,alt=metrics(s,x),neu=metrics(t,y),  # ↳ Setzt report auf dict(basis=a,stand=b,gemeinsam=com…
        dateien=dict(Counter(r[0][0] for r in diff)),bereiche=dict(Counter(r[1] for r in diff)),methoden=dict(Counter(r[0] for r in visits)),  # ↳ Setzt dateien auf dict(Counter(r[0][0] for r in…
        blocker=blockers,modus='Archivvergleich' if args.compare_only else 'Freigabeprüfung',  # ↳ Setzt blocker auf blockers,modus='Archivvergleich'…
        grenzen='Symbolvergleich inklusive lokaler Funktionen, expliziter Zugriffsmethoden und Primärkonstruktoren. Testinventar misst keine Laufzeitabdeckung. Fachliche Tests, Saves und Grafik separat prüfen.')  # ↳ Setzt grenzen auf 'Symbolvergleich inklusive…
    (out/'Vergleich.json').write_text(json.dumps(report,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')  # ↳ Ergänzt entry um (out/'Vergleich.json').write_text(js…
    print(a[:9],b[:9],report['methoden'],len(blockers),'Prüfhinweise')  # ↳ Gibt a[:9],b[:9],report['methoden'],len(blockers),'Pr… aus.
    for problem in blockers[:6]:print(problem)  # ↳ Steuert die Schleife mit problem in blockers[:6]:print(problem)
    if blockers and not args.compare_only:sys.exit(2)  # ↳ Prüft die Bedingung blockers and not args.compare_only:sys.exit(2)
if __name__=='__main__':main()  # ↳ Prüft die Bedingung __name__=='__main__':main()
