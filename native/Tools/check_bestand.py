import os,subprocess as sp,tempfile  # ↳ Bindet os,subprocess as sp,tempfile ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from bestand import git, ROOT, match, methods  # ↳ Bindet bestand import git, ROOT, match, methods ein.
from alpha_import import inspect,scan  # ↳ Bindet alpha_import import inspect,scan ein.
def check(ok):  # ↳ Definiert die Funktion check
    if not ok:raise AssertionError()  # ↳ Prüft die Bedingung not ok:raise AssertionError()
def denied(f):  # ↳ Definiert die Funktion denied
    try:f()  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
    except (ValueError,sp.CalledProcessError):return  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
    raise AssertionError('Import hätte abbrechen müssen')  # ↳ Bricht mit AssertionError('Import hätte abbrechen müssen') ab.
from projektstand import History
from bestand import rev
head = rev('HEAD')
history = History(head)
merge = next(sha for sha, parents in history.parents.items() if len(parents) > 1)
left, right = history.parents[merge][:2]
check(history.valid(head) and not history.valid(head[:12]) and not history.valid('HEAD'))
for start, end in [(head, head), (left, merge), (right, merge), (merge, left), (left, right), (merge, head)]:
    check(history.ancestor(start, end) == (git('merge-base', start, end).decode().strip() == start))
print('OK Prüfgeschichte · beide Merge-Eltern, Geschwister, Gegenrichtung, Gleichheit und Kurzkennung')

def parse(f,change='x',extra=''):  # ↳ Definiert die Funktion parse
    return methods({f:'namespace Test; class Farm { public int Get(int x)=>'+change+'; int Get(long y)=>7; '+extra+' }'})  # ↳ Liefert methods({f:'namespace Test; class Farm { public…
a=parse('A.cs');b=parse('B.cs','x+1','void Buy(){}')  # ↳ Setzt a auf parse('A.cs');b=parse('B.cs','x+1'…
check(sorted(x[0] for x in match(a,b))==['neu','verschoben','verschoben und geändert'])  # ↳ Prüft die Voraussetzung sorted(x[0] for x in…
check([x[0] for x in match(a,a[:1])].count('nicht zugeordnet')==1)  # ↳ Prüft die Voraussetzung [x[0] for x in match(a,a[:1])].count('nicht…
check(methods({'A.cs':'int a=1; int Plant(int x)=>x+a;'}).__len__()==2)  # ↳ Prüft die Voraussetzung methods({'A.cs':'int a=1; int Plant(int…
check(len(scan('BE-058 | BE-058 | Z00-0001')['BE'])==1)  # ↳ Prüft die Voraussetzung len(scan('BE-058 | BE-058 |…
testrows='### HF-NAME\n| N-001 | N-002 |\n| BE-058 | Text |'  # ↳ Setzt testrows auf '### HF-NAME\n| N-001 | N-002…
check(scan(testrows,headings=True)['N']==['N-001'] and scan(testrows)['N']==['N-001','N-002'])  # ↳ Prüft die Voraussetzung scan(testrows,headings=True)['N']==['N-001']…
check(scan(testrows,headings=True)['HF']==['HF-NAME'])  # ↳ Prüft die Voraussetzung scan(testrows,headings=True)['HF']==['HF-NAME'])
denied(lambda:scan(testrows+'\n| N-001 | Text |',headings=True))  # ↳ Ruft denied auf.
print('OK Symbole · Überladungen, Verschieben, Änderung, Zugang, Verlust, Top-Level und Dubletten')  # ↳ Gibt 'OK Symbole · Überladungen, Verschieben… aus.
from bestand import village_moves,route_moves,water_moves  # ↳ Bindet bestand import… ein.
check(len(list(water_moves()))==4)  # ↳ Prüft die Voraussetzung len(list(water_moves()))==4)
check(len(list(route_moves()))==2)  # ↳ Prüft die Voraussetzung len(list(route_moves()))==2)
for file,old,h1,new,h2 in (*village_moves(),*route_moves(),*water_moves()):  # ↳ Steuert die Schleife mit file,old,h1,new,h2 in…
    one=dict(file=file,symbol=old,hash=h1,line=1,body='')  # ↳ Setzt one auf dict(file=file,symbol=old,hash=h1…
    two=dict(file=file,symbol=new,hash=h2,line=1,body='')  # ↳ Setzt two auf dict(file=file,symbol=new,hash=h2…
    check([k for k,_,_ in match([one],[two])]==['verschoben' if h1==h2 else 'Signatur geändert'])  # ↳ Prüft die Voraussetzung [k for k,_,_ in…
    for wrong in ([],[dict(two,hash='other')],[dict(two,file='other.cs')],[two,two]):  # ↳ Steuert die Schleife mit wrong in…
        check(any(k=='nicht zugeordnet' for k,_,_ in match([one],wrong)))  # ↳ Prüft die Voraussetzung any(k=='nicht zugeordnet' for k,_,_ in…
print('OK Dorfsee · Generator mit zusätzlicher Option, drei unveränderte lokale Funktionen und Gegenproben')  # ↳ Gibt 'OK Dorfsee · Generator mit zusätzlicher… aus.
print('OK Ortswechsel · drei gleiche lokale Funktionen, fehlende, abweichende und doppelte Ziele abgelehnt')  # ↳ Gibt 'OK Ortswechsel · drei gleiche lokale… aus.
print('OK Erntewege · beide unveränderten lokalen Funktionen zugeordnet, Verlust und falsche Ziele gesperrt')  # ↳ Gibt 'OK Erntewege · beide unveränderten lokalen… aus.
from bestand import decimal_renames  # ↳ Bindet bestand import decimal_renames ein.
for file,old,h1,new,h2 in decimal_renames():  # ↳ Steuert die Schleife mit file,old,h1,new,h2 in decimal_renames()
    one=dict(file=file,symbol=old,hash=h1,line=1,body='')  # ↳ Setzt one auf dict(file=file,symbol=old,hash=h1…
    two=dict(file=file,symbol=new,hash=h2,line=1,body='')  # ↳ Setzt two auf dict(file=file,symbol=new,hash=h2…
    check([k for k,_,_ in match([one],[two])]==['Signatur geändert'])  # ↳ Prüft die Voraussetzung [k for k,_,_ in match([one],[two])]==['Signatur…
    for wrong in ([],[dict(two,hash='other')],[dict(two,file='other.cs')],[two,two]):  # ↳ Steuert die Schleife mit wrong in…
        check(any(k=='nicht zugeordnet' for k,_,_ in match([one],wrong)))  # ↳ Prüft die Voraussetzung any(k=='nicht zugeordnet' for k,_,_ in…
print('OK Dezimalwechsel · nur geprüfte Signaturpaare, Inhalte und Dateien, kein fehlendes oder doppeltes Ziel')  # ↳ Gibt 'OK Dezimalwechsel · nur geprüfte… aus.
with tempfile.TemporaryDirectory() as d:  # ↳ Begrenzt die Lebensdauer von tempfile.TemporaryDirectory() as d
    p=Path(d);src=p/'source';dest=p/'dest';bundle=p/'probe.bundle'  # ↳ Setzt p auf Path(d);src=p/'source';dest=p/'des…
    # Der historische Import erwartet einen SHA-1-Bestand. Der aktuelle Checkout verwendet SHA-256.
    # Erzeuge zwei winzige Testbestände ausschließlich im temporären Verzeichnis.
    import alpha_import
    from unittest.mock import patch
    git('init','-q','--object-format=sha1','-b','hofgarten',str(src))
    git('-c','user.name=Archivtest','-c','user.email=test@example.invalid',
        'commit','--allow-empty','-q','-m','Lokale Testbasis',repo=src)
    git('tag','windows-0.2.0',repo=src)
    git('clone','-q','--no-local',str(src),str(dest))
    old=git('rev-parse','HEAD',repo=dest)
    git('checkout','-q','-b','probe','windows-0.2.0',repo=src)  # ↳ Ruft git auf.
    git('-c','user.name=Archivtest','-c','user.email=test@example.invalid',  # ↳ Ruft git auf.
        'commit','--allow-empty','-q','-m','Lokale Archivprobe',repo=src)  # ↳ Ergänzt parse um 'commit','--allow-empty','-q','-m','…
    git('bundle','create',str(bundle),'--all',repo=src)  # ↳ Ruft git auf.
    # Die echte, festgelegte Basis muss die Testhistorie auch bei richtigem Abstand zurückweisen.
    denied(lambda:inspect(bundle,'HEAD',True,dest,expected=1))
    with patch.object(alpha_import,'BASE',old.decode().strip()):
        denied(lambda:inspect(bundle,'HEAD',True,dest))  # ↳ Ruft denied auf.
        check(not git('for-each-ref','refs/archiv/',repo=dest))  # ↳ Prüft die Voraussetzung not…
        count=int(git('rev-list','--count','windows-0.2.0..HEAD',repo=src))  # ↳ Setzt count auf int(git('rev-list','--count','wind…
        check(count==1)  # ↳ Prüft die Voraussetzung count==1)
        f=lambda install:inspect(bundle,'HEAD',install,dest,expected=count)  # ↳ Setzt f auf lambda…
        check(not f(False)['archiviert'] and not git('for-each-ref','refs/archiv/',repo=dest))  # ↳ Prüft die Voraussetzung not f(False)['archiviert'] and not…
        report=f(True);check(f(True)==report)  # ↳ Setzt report auf f(True);check(f(True)==report)
        for k,v in report['refs'].items():check(git('rev-parse',k,repo=dest).decode().strip()==v)  # ↳ Steuert die Schleife mit k,v in…
        check(old==git('rev-parse','HEAD',repo=dest) and not git('status','--porcelain',repo=dest))  # ↳ Prüft die Voraussetzung old==git('rev-parse','HEAD',repo=dest) and not…
        git('update-ref','refs/archiv/alpha3/HEAD','windows-0.2.0',repo=dest)  # ↳ Ruft git auf.
        denied(lambda:f(True))  # ↳ Ruft denied auf.
        check(git('rev-parse','refs/archiv/alpha3/HEAD',repo=dest)==git('rev-parse','windows-0.2.0',repo=dest))  # ↳ Prüft die Voraussetzung git('rev-parse','refs/archiv/alpha3/HEAD',repo=d…
    print('OK Archiv · lokales Testbundle, falscher Abstand, Vorprüfung, Tags, Zweige, Wiederholung, Kollision, HEAD und Arbeitsbaum. Isolierte Probe.')  # ↳ Gibt 'OK Archiv · lokales Testbundle, falscher… aus.

# Compare against an independently supplied target, even on a fresh machine.
import io,zipfile  # ↳ Bindet io,zipfile ein.
from wiederaufnahme import check_refs,check_files,BASE,BRANCH,BUNDLE  # ↳ Bindet wiederaufnahme import… ein.
refs={BRANCH:'new','HEAD':'new','refs/tags/windows-0.2.0':BASE,  # ↳ Setzt refs auf {BRANCH:'new','HEAD':'new','refs/t…
      'refs/tags/release-0.2.0.9':'old','refs/tags/release-0.2.0.10':'new'}  # ↳ Ergänzt parse um 'refs/tags/release-0.2.0.9':'old','r…
check_refs(refs,'0.2.0.10')  # ↳ Ruft check_refs auf.
denied(lambda:check_refs(refs,'0.2.0.9'))  # ↳ Ruft denied auf.
denied(lambda:check_refs({**refs,BRANCH:BASE},'0.2.0.10'))  # ↳ Ruft denied auf.
with zipfile.ZipFile(io.BytesIO(),'w') as archive:  # ↳ Begrenzt die Lebensdauer von zipfile.ZipFile(io.BytesIO(),'w') as archive
    for name in ['START-HIER.txt',BUNDLE,'Bloom-Prosper/Beet.cs']:archive.writestr(name,b'')  # ↳ Steuert die Schleife mit name in…
    right={'Bloom-Prosper/Beet.cs':'e69de29bb2d1d6434b8b29ae775ad8c2e48c5391'}  # ↳ Setzt right auf {'Bloom-Prosper/Beet.cs':'e69de29b…
    check_files(archive,right)  # ↳ Ruft check_files auf.
    denied(lambda:check_files(archive,{}))  # ↳ Ruft denied auf.
    denied(lambda:check_files(archive,{'Bloom-Prosper/Beet.cs':'veraltet'}))  # ↳ Ruft denied auf.
print("OK Wiederaufnahme · falsche Version, abweichender Zweig, Fremddatei und veränderter Inhalt abgelehnt")  # ↳ Gibt "OK Wiederaufnahme · falsche Version… aus.
from bestand import history_hint  # ↳ Prüft den Hinweis für flache Klone und abweichende Freigabe-Tags an echten Git-Beständen.
with tempfile.TemporaryDirectory() as d:  # ↳ Alle Probebestände entstehen nur im temporären Verzeichnis.
    p=Path(d);origin=p/'origin';full=p/'voll';flat=p/'flach';alone=p/'ohne'  # ↳ Ursprung, vollständiger Klon, flacher Klon und ein Bestand ohne origin.
    author=['-c','user.name=Tagprobe','-c','user.email=test@example.invalid']  # ↳ Neutrale Kennung nur für die Probe.
    git('init','-q','--object-format=sha256','-b','main',str(origin))  # ↳ Verwendet dasselbe Objektformat wie das Projekt.
    for text in ('Erste Freigabe','Zweite Freigabe'):  # ↳ Zwei Commits erlauben einen verschobenen Tag.
        git(*author,'commit','--allow-empty','-q','-m',text,repo=origin)  # ↳ Leere Commits genügen für die Geschichte.
    git('tag','release-9.0.0.0','HEAD~1',repo=origin)  # ↳ Einfacher Tag auf der ersten Freigabe.
    git(*author,'tag','-a','-m','Probe','release-9.1.0.0','HEAD',repo=origin)  # ↳ Annotierter Tag, verglichen wird sein aufgelöster Commit.
    git('clone','-q','--no-local',str(origin),str(full))  # ↳ Vollständiger Klon mit allen Tags.
    check(history_hint(full)=='')  # ↳ Ohne Abweichung bleibt es bei der ursprünglichen Meldung.
    git('tag','-f','release-9.0.0.0','HEAD',repo=origin)  # ↳ Verschiebt den Tag auf origin, wie es mit release-1.2.0.0 geschah.
    sp.run(['git','-C',str(full),'fetch','-q','--tags','origin'],capture_output=True)  # ↳ Ein einfacher Abruf weist den geänderten Tag ab und lässt ihn im Klon unverändert.
    stale=history_hint(full)  # ↳ Der Klon zeigt noch auf den alten Commit.
    check('release-9.0.0.0 lokal' in stale and 'release-9.1.0.0' not in stale and 'git fetch --force --tags origin' in stale)  # ↳ Nennt genau den verschobenen Tag und die Abhilfe.
    git('fetch','-q','--force','--tags','origin',repo=full)  # ↳ Wendet die genannte Abhilfe an.
    check(history_hint(full)=='')  # ↳ Danach stimmt der Klon wieder mit origin überein.
    git('clone','-q','--depth','1','file://'+str(origin),str(flat))  # ↳ Flacher Klon mit nur dem letzten Commit.
    check('git fetch --unshallow origin' in history_hint(flat))  # ↳ Der flache Klon wird vor dem Tagvergleich erkannt.
    git('init','-q','--object-format=sha256',str(alone))  # ↳ Bestand ohne origin, etwa eine entpackte Kopie.
    check(history_hint(alone)=='')  # ↳ Ohne origin entfällt der Vergleich ohne Fehler.
print('OK Git-Geschichte · flacher Klon, verschobener und annotierter Freigabe-Tag, Abhilfe und Bestand ohne origin')  # ↳ Meldet die geprüften Fälle des Hinweises.
