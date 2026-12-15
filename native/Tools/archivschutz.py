"""Read-only decisions. The archive has no route into the game or its active backlog."""
import csv, hashlib, io, json, re
from collections import Counter
from pathlib import Path
from bestand import ROOT,git,rev,tree

ARCHIVE=ROOT/'docs/Hofgarten/Archiv'
TIP='b72e3c6cce16474a82f60ddadabaef19f1da8de7'
# Immutable first review, 0.2.0.10. A subsequent change needs a separate reviewed decision.
DIGEST={
    'Referenz.json':'64ac95f4d1f8aca1ecfb015f0bacd41ab0575c2daa10e987ddb8f5987b915db7',
    'Entscheidungen.tsv':'c65e49ddaf1ba2d21defe7a226b54a82641592ba088c91e3cc6c83c35d0647b6',
    'Funktionen.tsv':'9c23f40b442fce8da9010cff56cb95000b9b0035f27ebfd08b4eb7d3e8ff7209',
    'Themen.psv':'430ff44ef98f3ed9ce801a9742fd597850fe08ccd06d6ba986348e1a84ab66e8'}
def ensure(ok,why):
    if not ok: raise ValueError(why)
def locked(name,data):
    data=data.replace(b'\r\n',b'\n')
    ensure(hashlib.sha256(data).hexdigest()==DIGEST[name],'Archiventscheidung verändert · '+name)
    return data.decode()
def read(name):return locked(name,(ARCHIVE/name).read_bytes())
def rows(s):return list(csv.DictReader(io.StringIO(s),delimiter='\t'))
def subject(text):
    # A prohibition in an audit document is fine. A species or a product in live content is not.
    ensure(not re.search((ROOT/'native/TalCore/Ausschluss.regex').read_text().strip(),text,re.I),
        'Ausgeschlossener Inhalt in aktiven Spieldaten oder Programmcode')
def validate(main,old):
    topics={r['id']:r for r in main}
    ensure(all(topics['BP-'+n]['state']=='Ersetzt' for n in ('008','009')),'Abgelöster Darstellungs- oder Hardwarestandard')
    ensure('Schweine sind ausgeschlossen' in topics['BP-052']['accept'] and 'oder Schweineprodukte' in topics['BP-054']['accept'],'Ausschluss der Tierart oder ihrer Erzeugnisse fehlt')
    for t in main:
        ensure(not any(re.match('(?:HF-|[ZM]\\d|BE-|N-)',k) for k in t['refs']),'Archivbezug als aktive Quelle')
        if t['state']!='Ersetzt':
            subject(t['title']+' '+t['scope'])
    q={r['id']:r for r in old}
    for key in ('G33-1007','G33-1009','E08-0230','E18-0592','G41-1310','E50-1728','G06-0148'):
        ensure(q[key]['valid']=='Zurückgestellt','Einzelentscheidung erforderlich · '+key)
    for k in ('G05-0130','E07-0214','G41-1245','E50-1658','E03-0092','G04-0086'):
        ensure(q[k]['valid']=='Ersetzt','Ersetzte Vorgabe reaktiviert · '+k)

def register(main,old):
    validate(main,old)
    topics={r['id'] for r in main}
    original={r['id']:r for r in old}
    cases=rows(read('Entscheidungen.tsv'))
    funcs=rows(read('Funktionen.tsv'))
    keys={r['ID']:r for r in cases}
    ensure(len(keys)==len(cases)==3488 and original.keys()<=keys.keys(),'Entscheidungen unvollständig')
    groups={r['ID'] for r in cases if r['ID'].startswith('HF-')}
    ensure(len(groups)==364 and all(r['Historische HF'] in groups for r in cases),'HF-Beziehung fehlt')
    ensure(all(r['Grund'] and r['Prüfbezug'] in topics and r['Entscheidung'] for r in cases+funcs),'BP-Bezug oder Begründung fehlt')
    for key,o in original.items():
        r=keys[key]
        ensure(r['Original']==o['title'],'Abweichender Wortlaut '+key)
        o['hf']=r['Historische HF']
    # Each entry in the presentation stays in a separate namespace, even for equal G/E IDs.
    archive=[dict(id=r['ID'],title=r['Original'],part='HF-Definition' if r['ID'] in groups else 'Einzelanforderung',
        old=r['Entscheidung'],ref=r['Prüfbezug'],reason=r['Grund'],kind=r['Art Alpha'],hf=r['Historische HF'],
        weight=r['HF-Punkte alt']) for r in cases]
    symbols=[dict(id='A3-'+str(i).zfill(4),title=r['Symbol'],part=r['Pfad'],old=r['Entscheidung'],kind=r['Sprache'],
        ref=r['Prüfbezug'],reason=r['Grund'],line=r['Zeile'],target=r['Vergleich']+' · '+r['Aktueller Pfad']+' · '+r['Aktuelles Symbol'])
        for i,r in enumerate(funcs,1)]
    return dict(archive=archive,symbols=symbols)

def ancestry(merge,base):
    ensure(merge==base,'Vermischung der Historien nach Windows 0.2.0')
def check_git():
    from alpha_import import scan
    ref=json.loads(read('Referenz.json'))
    ensure(ref['tip']==TIP and rev('archiv/alpha-3')==TIP,'Archivzweig stimmt nicht')
    ancestry(git('merge-base',TIP,'HEAD').decode().strip(),ref['basis'])
    ensure(git('merge-base',ref['vergleich'],'HEAD').decode().strip()==ref['vergleich'],'Aktueller Hauptzweig fehlt')
    for name,value in ref['refs'].items():ensure(git('rev-parse',name).decode().strip()==value,name)
    def source(name):return git('show',TIP+':'+name).decode('utf-8-sig')
    a=rows(source('docs/REGISTRY_DATA.tsv'))
    h=rows(source('docs/MECHANIKEN.tsv'))
    data={x['ID']:x for x in rows(read('Entscheidungen.tsv'))}
    ensure({k for ids in scan(source('FEATURE_REGISTRY.md'),headings=True).values() for k in ids}==set(data),'Register weicht vom Archiv ab')
    ensure(len(a)==3124 and len(h)==364,'Originaltabellen')
    for x in a+h:
        key=x.get('ID',x['Haupt-ID'])
        ensure(data[key]['Historische HF']==x['Haupt-ID'] and data[key]['Original']==x.get('Wortlaut',x.get('Zweck'))
            and data[key]['HF-Punkte alt']==x.get('Punkte','–'),'Quellbezug beschädigt '+key)
    fm=rows(read('Funktionen.tsv'))
    files=tree(TIP)
    ensure({k for k in files if k.endswith('.cs')}=={r['Pfad'] for r in fm if r['Sprache']=='C#'},'C#-Datei fehlt')
    for k in {r['Pfad'] for r in fm if r['Sprache']!='C#'}:
        sha=hashlib.sha256(git('show',TIP+':'+k)).hexdigest()
        ensure(all(r['Hash']==sha for r in fm if r['Pfad']==k),'Skriptversion '+k)
    return fm

def reject_copies(history,now):
    # Reject exact historical code returning under a different file name, while
    # allowing the 101 symbols that pre-existed the comparison on the current line.
    blocked={(r['Symbol'],r['Hash']) for r in history if r['Sprache']=='C#' and r['Vergleich']!='unverändert'}
    for r in now:
        ensure((r['Symbol neu'],r['Tokenhash neu']) not in blocked,'Ungeprüfte Alpha-Kopie '+r['Symbol neu'])

def gate(table):
    fm=check_git()
    reject_copies(fm,rows(table.read_text(encoding='utf-8')))
    for name in tree('HEAD'):
        if name.startswith(('native/Tal/','native/Core/','native/TalCore/')) and name.endswith(('.cs','.json','.tscn','.tres','.gd','.godot','.csproj')):
            txt=(ROOT/name).read_text(encoding='utf-8')
            subject(txt)
            ensure(not re.search(r'\.\.[/\\]Client[/\\]|archiv/alpha-3|archiv/alpha3|Bloom-Prosper\.html',txt,re.I),'Aktiver Altverweis '+name)
    print('OK Archiv · Abstammung, unveränderte Referenzen, 3124 Wortlaute, 364 Definitionen, 935 C#-Symbole und Skripte')
if __name__=='__main__':
    import sys
    gate(Path(sys.argv[1]))
