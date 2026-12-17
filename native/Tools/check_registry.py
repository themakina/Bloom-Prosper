"""Prüfe Zuordnungen unabhängig vom fertigen Bericht. Keine Änderung an Projektdateien."""
from register3d import ROOT, catalogue, inputs, require

data,notes,proof=inputs(ROOT)
main,old,conflicts=catalogue(ROOT,data,notes,proof)
refs={r['id']:r for r in old}
require(len(refs)==2226 and len(conflicts)==47,'Bestand')
for original,local in [('G07-0167','032'),('E22-0690','032'),('G11-0335','013'),('G07-0187','030'),('G11-0315','140'),
                       ('E12-0365','036'),('G26-0788','069'),('G36-1082','069'),
                       ('G12-0347','050'),('E26-0810','104'),('E38-1213','087')]:
    require(refs[original]['ref']=='BP-'+local,original)
for row in main:
    for source in row['refs']:
        require(refs[source]['ref']==row['id'],'Umkehrbezug '+source)
first=data.splitlines()[1]
cases=[
    (data+'\n'+first,notes,proof),
    (data+'\n'+first.replace('001 ','991 ').replace('|G3|','||'),notes,proof),
    (data.replace('|G3|','|G3 G3|'),notes,proof),
    (data.replace('|G3|','|Z575|'),notes,proof),
    (data.replace('|start|','||'),notes,proof),
    (data.replace('0S2 Start','0G2 Start'),notes,proof),
    (data.replace('0R0 M04','0R5 M04'),notes,proof),
    (data,notes.replace('G167|032','G167|010'),proof),
    (data,notes.replace('G167|032','#G167|032'),proof),
    (data,notes,proof.replace('TalCore/Valley.cs','unbekannt.cs')),
    (data,notes,proof.replace('start|','clock|')),
    (data,notes,proof.replace('|Kern|OK Wege','|Kern|')),
]
for i,args in enumerate(cases,1):
    try:
        catalogue(ROOT,*args)
    except ValueError:
        continue
    raise AssertionError(f'Fall {i} blieb unentdeckt')
print('OK Register ·',len(old),'Original-IDs ·',len(main),'Themen ·',len(conflicts),'Statusabweichungen ·',len(cases),'Fehlerfälle erkannt')
from register3d import source_data
from zuordnung import bind
table=(ROOT/'docs/Hofgarten/Quellen.tsv').read_text(encoding='utf-8')
def trial(txt):
    original=source_data(ROOT)[0]
    for v in original.values():v['ref']=refs[v['id']]['prev'].replace('–','')
    bind(original,{r['id'][3:]:{'refs':[]} for r in main},txt)
trial(table)
broken=['\n'.join(table.splitlines()[:-1]),table+table.splitlines()[1]+'\n',
        table.replace('BP-001','BP-999',1),table.replace('Anforderung','Unklar',1),
        table.replace('Gültig','Unklar',1),table.replace('BP-001\t–','BP-002\t–',1),
        table.replace('Haltbarkeit als Zuchtmerkmal, Warenfrist unter BP-063','–')]
for txt in broken:
    try:trial(txt)
    except ValueError:continue
    raise AssertionError('Beschädigte Quellen nicht erkannt')
require(sum(r['prev']!='–' and r['prev']!=r['ref'] for r in old)==14,'Themenwechsel')
require(len(main)==124 and sum(bool(r['points']) for r in main)==114,'Themenumfang')
print('OK Beziehungen · 342 Vorbezüge, 14 Wechsel, 1884 neue Zuordnungen, 30 UI-Abschnitte,',len(broken),'Fehlerfälle erkannt')

# Simulate unapproved imports in memory. An archived label never grants a release.
from copy import deepcopy
import archivschutz as guard
def rejects(fn):
    try:fn()
    except ValueError:return
    raise AssertionError('Archivschutz umgangen')
archive=guard.register(main,old)
assert len(archive['archive'])==3488 and len(archive['symbols'])==1627
for item in ['schwein','Pork','pig','Ferkel','Schweinefleisch','Feierabend']:
    rejects(lambda:guard.subject(item))
for key in ('008','009','052','054','003'):
    def promoted():
        changed=deepcopy(main)
        r=next(r for r in changed if r['id']=='BP-'+key)
        if key=='003': r['refs'].append('Z07-0293')
        elif key in ('052','054'):r['accept']='Kein weiterer Ausschluss'
        else:r['state']='Spielbarer Umfang'
        guard.validate(changed,old)
    rejects(promoted)
for key in ('G41-1310','G06-0148','E07-0214','G04-0086'):
    def reactivated():
        adjusted=[dict(r,valid='Gültig') if r['id']==key else r for r in old]
        guard.validate(main,adjusted)
    rejects(reactivated)
for name in guard.DIGEST:
    rejects(lambda:guard.locked(name,(guard.ARCHIVE/name).read_bytes()+b'x'))
rejects(lambda:guard.ancestry(guard.TIP,'windows-0.2.0'))
functions=guard.rows(guard.read('Funktionen.tsv'))
for selected in ('FuelQuote','ToggleLegacy','OpenValley','Choose','PayRate'):
    row=next(x for x in functions if selected+'(' in x['Symbol'] and x['Vergleich']!='unverändert')
    rejects(lambda:guard.reject_copies(functions,[{'Symbol neu':row['Symbol'],'Tokenhash neu':row['Hash']}]))
print('OK Archivschutz · 25 Negativproben für Inhalte, Zeit, Standorte, Darstellung, Referenz, Datenänderung und Codeübernahme')

from zuordnung import quality,records
rules=list(records(ROOT/'docs/Hofgarten/Qualitaet.psv'))
targets={r['id'][3:] for r in main}
for bad in [rules[:-1],rules+[rules[0]],[(rules[0][0],'999','a','b')]+rules[1:]]:
    rejects(lambda:quality(bad,targets))
require(all(key in next(t for t in main if t['id']=='BP-'+bp)['accept'] for key,bp,*_ in rules),'Fehlender Auftrag')
print('OK Qualität · 30 technische und 41 grafische Abschnitte · 3 Fehlerfälle')

# Fehlerproben bleiben im Speicher. Keine Schreibzugriffe auf Originaldaten.
from funktionsaudit import parts, textgroups
from register3d import normal, proof_map
from arbeitsplan import DIR, Index, areas, code_paths
sub=list(records(DIR/'Funktionen.psv'))
ev=proof_map(ROOT,proof)
by={r['id'][3:]:r for r in main}
def probe(field,value):
    rows=deepcopy(sub)
    rows[0][field]=value
    rejects(lambda:parts(rows,by,ev))
for field,value in [(0,sub[1][0]),(0,'999.01'),(1,sub[1][1]),(2,'G'),(2,'!'),(3,'–'),(5,''),(6,'999'),
                    (6,'007'),(7,'–'),(7,sub[0][7]+' '+sub[0][7].split()[0]),(8,'unbekannt'),(8,'credit'),(9,'Windows')]:
    probe(field,value)
words=list(records(DIR/'Textgruppen.psv'))
rejects(lambda:textgroups(old,normal,words[:-1]))
rejects(lambda:textgroups(old,normal,words+words[:1]))
rejects(lambda:proof_map(ROOT,proof.replace('Verweis|staff','Verweis|fehlt')))
i=Index([dict(file='native/TalCore/SnapshotRules.cs',symbol='Tal.ValleyStore.ValidateFarm()')])
rejects(lambda:i.verify('native/TalCore/ValleyStore.cs','ValidateFarm'))
rejects(lambda:i.verify('native/TalCore/SnapshotRules.cs','WrongType.ValidateFarm'))
rejects(lambda:i.migration('TalCore/SnapshotRules.cs ValidateFarm, ValidateFarm'))
require(code_paths()<=areas().keys(),'Rückbezug fehlt')
for key,expected in [('007','Teilumfang'),('062','Teilumfang'),('065','Teilumfang'),('083','Teilumfang')]:
    require(by[key]['state']==expected,'Fachstatus '+key)
for key in ('010','050','060','062'):
    require(by[key]['type']=='Spiel' and by[key]['line'] and 'Offen' not in by[key]['integration'],'Clientprobe '+key)
for key in ('062.04','117.04'):
    leaf=next(c for c in by[key[:3]]['children'] if c['id']=='BP-'+key)
    require(leaf['state']=='Geplant' and not leaf['tests'],'Keine Freigabe über Elternstatus')
# Lieferkette, Saisonsortiment, Dorfeinkauf, Kassenschlange, Angebotstage, Vorbestellung und Rückgabe nur mit eigenem Kernnachweis und Markthallenprobe.
for key in ('065.03','065.10','065.11','065.12','065.21','065.22','065.23'):
    leaf=next(c for c in by[key[:3]]['children'] if c['id']=='BP-'+key)
    require(leaf['state']!='Geplant' and leaf['tests'],'Nachweis fehlt '+key)
children=[c for t in main for c in t['children']]
require(all(c['axes']['Mensch']=='Ungeprüft' for c in children),'Keine automatische menschliche Abnahme')
for axis,expected in [('Windows',{'BP-118.01'}),('Grafik',{'BP-006.01','BP-035.01'}),('Performance',{'BP-117.06'})]:
    require({c['id'] for c in children if c['axes'][axis]!='Ungeprüft'}==expected and
            all(c['axes'][axis]=='Teilprobe' for c in children if c['id'] in expected),'Abgrenzung '+axis)
print('OK Fachaudit ·',len(sub),'Teilfunktionen · 13 Prüfdimensionen ·',len(words),'Textgruppen · 20 Gegenproben')
from ki_register import connect,MAP
coverage=list(records(MAP))
total=connect(main,None)
rejects(lambda:connect(main,None,coverage[:-1]))
rejects(lambda:connect(main,None,coverage+coverage[:1]))
rejects(lambda:connect(main,None,[r[:3]+['unknown.action'] if r[3]=='botany.route' else r for r in coverage]))
print(f'OK KI-REGISTER · {total} Einzelzuordnungen, neue BP, Dubletten und unbekannte Aktionen geprüft')

from arbeitsplan import STAND
from dokulinks import published_proof
public=published_proof(STAND)
require(public['version']==STAND.get('published',STAND['version']),'Öffentlicher Prüfstand')
require(published_proof(public)==public,'Freigegebener Prüfstand')
invalid=[dict(STAND,published='falsch'),dict(STAND,published='999.0.0.0',previous='999.0.0.0'),
         dict(STAND,published='0.0.0.1',previous='0.0.0.2')]
# Weiterentwicklung nach einer Freigabe ohne Versionssprung: Der Freigabelauf bleibt in derselben Kette.
if public is not STAND and public['version']==STAND['version']:
    invalid+=[dict(STAND,archives=[run for run in STAND['archives'] if run['results']!=public['results']]),
              dict(STAND,base=STAND['code'])]
for case in invalid:
    rejects(lambda:published_proof(case))
print('OK Veröffentlichung ·',public['version'],f'· Zuordnung und {len(invalid)} Gegenproben')
