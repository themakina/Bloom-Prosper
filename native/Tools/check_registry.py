"""Prüfe Zuordnungen unabhängig vom fertigen Bericht. Keine Änderung an Projektdateien."""  # ↳ Ergänzt den aktuellen Ausdruck um """Prüfe Zuordnungen unabhängig vom…
from bestand import explain_failures  # ↳ Nennt bei einem Abbruch einen flachen Klon oder abweichende Freigabe-Tags als Ursache.
explain_failures()  # ↳ Gilt für alle folgenden Prüfungen, auch für die Freigabekette.
from register3d import ROOT, catalogue, inputs, require, check_evidence_keys  # ↳ Bindet register3d import ROOT, catalogue, inputs… ein.

for used,available,message in (  # ↳ Prüft auch die Diagnose, wenn nur die Quelle eines Verweises fehlt.
    ({"b","a"},set(),"Fehlende Belege · a, b"),  # ↳ Fehlende Schlüssel müssen auch ohne überzähligen Beleg sichtbar sein.
    (set(),{"c"},"Unbenutzte Belege · c"),  # ↳ Erfasst das Gegenstück ohne fehlenden Schlüssel.
    ({"a","b"},{"b","c"},"Fehlende Belege · a / Unbenutzte Belege · c"),  # ↳ Eine Umbenennung meldet beide Seiten.
):  # ↳ Ende der drei Gegenproben
    try:check_evidence_keys(used,available)  # ↳ Verwendet dieselbe Prüfung wie die Registererzeugung.
    except ValueError as exc:require(str(exc)==message,"Belegschlüssel falsch ausgewiesen · "+str(exc))  # ↳ Kontrolliert die konkreten Schlüssel.
    else:raise AssertionError("Ungültige Belegzuordnung angenommen")  # ↳ Keine unvollständige Zuordnung zulassen.

data,notes,proof=inputs(ROOT)  # ↳ Liest die Registerquellen für die fachlichen Gegenproben.
main,old,conflicts=catalogue(ROOT,data,notes,proof)  # ↳ Ergänzt den aktuellen Ausdruck um main,old,conflicts=catalogue(ROOT,da…
refs={r['id']:r for r in old}  # ↳ Setzt refs auf {r['id']:r for r in old}
require(len(refs)==2226 and len(conflicts)==47,'Bestand')  # ↳ Prüft die Voraussetzung len(refs)==2226 and…
for original,local in [('G07-0167','032'),('E22-0690','032'),('G11-0335','013'),('G07-0187','030'),('G11-0315','140'),  # ↳ Steuert die Schleife mit original,local in…
                       ('E12-0365','036'),('G26-0788','069'),('G36-1082','069'),  # ↳ Ergänzt den aktuellen Ausdruck um ('E12-0365','036'),('G26-0788','069'…
                       ('G12-0347','050'),('E26-0810','104'),('E38-1213','087')]:  # ↳ Ergänzt den aktuellen Ausdruck um ('G12-0347','050'),('E26-0810','104'…
    require(refs[original]['ref']=='BP-'+local,original)  # ↳ Prüft die Voraussetzung refs[original]['ref']=='BP-'+local,original)
for row in main:  # ↳ Steuert die Schleife mit row in main
    for source in row['refs']:  # ↳ Steuert die Schleife mit source in row['refs']
        require(refs[source]['ref']==row['id'],'Umkehrbezug '+source)  # ↳ Prüft die Voraussetzung refs[source]['ref']==row['id'],'Umkehrbezug…
first=data.splitlines()[1]  # ↳ Setzt first auf data.splitlines()[1]
cases=[  # ↳ Setzt cases auf [
    (data+'\n'+first,notes,proof),  # ↳ Ergänzt den aktuellen Ausdruck um (data+'\n'+first,notes,proof),
    (data+'\n'+first.replace('001 ','991 ').replace('|G3|','||'),notes,proof),  # ↳ Ergänzt den aktuellen Ausdruck um (data+'\n'+first.replace('001…
    (data.replace('|G3|','|G3 G3|'),notes,proof),  # ↳ Ergänzt den aktuellen Ausdruck um (data.replace('|G3|','|G3…
    (data.replace('|G3|','|Z575|'),notes,proof),  # ↳ Ergänzt den aktuellen Ausdruck um (data.replace('|G3|','|Z575|'),notes…
    (data.replace('|start|','||'),notes,proof),  # ↳ Ergänzt den aktuellen Ausdruck um (data.replace('|start|','||'),notes…
    (data.replace('0S2 Start','0G2 Start'),notes,proof),  # ↳ Ergänzt den aktuellen Ausdruck um (data.replace('0S2 Start','0G2…
    (data.replace('0R0 M04','0R5 M04'),notes,proof),  # ↳ Ergänzt den aktuellen Ausdruck um (data.replace('0R0 M04','0R5…
    (data,notes.replace('G167|032','G167|010'),proof),  # ↳ Ergänzt den aktuellen Ausdruck um (data,notes.replace('G167|032','G167…
    (data,notes.replace('G167|032','#G167|032'),proof),  # ↳ Ergänzt den aktuellen Ausdruck um (data,notes.replace('G167|032','#G16…
    (data,notes,proof.replace('TalCore/Valley.cs','unbekannt.cs')),  # ↳ Ergänzt den aktuellen Ausdruck um (data,notes,proof.replace('TalCore/V…
    (data,notes,proof.replace('start|','clock|')),  # ↳ Ergänzt den aktuellen Ausdruck um (data,notes,proof.replace('start|','…
    (data,notes,proof.replace('|Kern|OK Wege','|Kern|')),  # ↳ Ergänzt den aktuellen Ausdruck um (data,notes,proof.replace('|Kern|OK…
]  # ↳ Ende von Block oder Ausdruck
for i,args in enumerate(cases,1):  # ↳ Steuert die Schleife mit i,args in enumerate(cases,1)
    try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
        catalogue(ROOT,*args)  # ↳ Ruft catalogue auf.
    except ValueError:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
        continue  # ↳ Springt zum nächsten Durchlauf.
    raise AssertionError(f'Fall {i} blieb unentdeckt')  # ↳ Bricht mit AssertionError(f'Fall {i} blieb unentdeckt') ab.
print('OK Register ·',len(old),'Original-IDs ·',len(main),'Themen ·',len(conflicts),'Statusabweichungen ·',len(cases),'Fehlerfälle erkannt')  # ↳ Gibt 'OK Register ·',len(old),'Original-IDs… aus.
from register3d import source_data  # ↳ Bindet register3d import source_data ein.
from zuordnung import bind  # ↳ Bindet zuordnung import bind ein.
table=(ROOT/'docs/Hofgarten/Quellen.tsv').read_text(encoding='utf-8')  # ↳ Setzt table auf (ROOT/'docs/Hofgarten/Quellen.tsv'…
def trial(txt):  # ↳ Definiert die Funktion trial
    original=source_data(ROOT)[0]  # ↳ Setzt original auf source_data(ROOT)[0]
    for v in original.values():v['ref']=refs[v['id']]['prev'].replace('–','')  # ↳ Steuert die Schleife mit v in…
    bind(original,{r['id'][3:]:{'refs':[]} for r in main},txt)  # ↳ Ruft bind auf.
trial(table)  # ↳ Ruft trial auf.
broken=['\n'.join(table.splitlines()[:-1]),table+table.splitlines()[1]+'\n',  # ↳ Setzt broken auf ['\n'.join(table.splitlines()[:-1]…
        table.replace('BP-001','BP-999',1),table.replace('Anforderung','Unklar',1),  # ↳ Ruft table.replace auf.
        table.replace('Gültig','Unklar',1),table.replace('BP-001\t–','BP-002\t–',1),  # ↳ Ruft table.replace auf.
        table.replace('Haltbarkeit als Zuchtmerkmal, Warenfrist unter BP-063','–')]  # ↳ Ruft table.replace auf.
for txt in broken:  # ↳ Steuert die Schleife mit txt in broken
    try:trial(txt)  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
    except ValueError:continue  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
    raise AssertionError('Beschädigte Quellen nicht erkannt')  # ↳ Bricht mit AssertionError('Beschädigte Quellen nicht… ab.
require(sum(r['prev']!='–' and r['prev']!=r['ref'] for r in old)==14,'Themenwechsel')  # ↳ Prüft die Voraussetzung sum(r['prev']!='–' and r['prev']!=r['ref'] for…
require(len(main)==124 and sum(bool(r['points']) for r in main)==114,'Themenumfang')  # ↳ Prüft die Voraussetzung len(main)==124 and sum(bool(r['points']) for r…
print('OK Beziehungen · 342 Vorbezüge, 14 Wechsel, 1884 neue Zuordnungen, 30 UI-Abschnitte,',len(broken),'Fehlerfälle erkannt')  # ↳ Gibt 'OK Beziehungen · 342 Vorbezüge, 14 Wechsel… aus.

# Simulate unapproved imports in memory. An archived label never grants a release.
from copy import deepcopy  # ↳ Bindet copy import deepcopy ein.
import archivschutz as guard  # ↳ Bindet archivschutz as guard ein.
def rejects(fn):  # ↳ Definiert die Funktion rejects
    try:fn()  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
    except ValueError:return  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
    raise AssertionError('Archivschutz umgangen')  # ↳ Bricht mit AssertionError('Archivschutz umgangen') ab.
archive=guard.register(main,old)  # ↳ Setzt archive auf guard.register(main,old)
assert len(archive['archive'])==3488 and len(archive['symbols'])==1627  # ↳ Prüft die Voraussetzung archive['archive'])==3488 and…
for item in ['schwein','Pork','pig','Ferkel','Schweinefleisch','Feierabend']:  # ↳ Steuert die Schleife mit item in…
    rejects(lambda:guard.subject(item))  # ↳ Ruft rejects auf.
for key in ('008','009','052','054','003'):  # ↳ Steuert die Schleife mit key in ('008','009','052','054','003')
    def promoted():  # ↳ Definiert die Funktion promoted
        changed=deepcopy(main)  # ↳ Setzt changed auf deepcopy(main)
        r=next(r for r in changed if r['id']=='BP-'+key)  # ↳ Setzt r auf next(r for r in changed if…
        if key=='003': r['refs'].append('Z07-0293')  # ↳ Prüft die Bedingung key=='003': r['refs'].append('Z07-0293')
        elif key in ('052','054'):r['accept']='Kein weiterer Ausschluss'  # ↳ Prüft die Bedingung key in ('052','054'):r['accept']='Kein weiterer…
        else:r['state']='Spielbarer Umfang'  # ↳ Verarbeitet den übrigen Fall.
        guard.validate(changed,old)  # ↳ Ruft guard.validate auf.
    rejects(promoted)  # ↳ Ruft rejects auf.
for key in ('G41-1310','G06-0148','E07-0214','G04-0086'):  # ↳ Steuert die Schleife mit key in…
    def reactivated():  # ↳ Definiert die Funktion reactivated
        adjusted=[dict(r,valid='Gültig') if r['id']==key else r for r in old]  # ↳ Setzt adjusted auf [dict(r,valid='Gültig') if…
        guard.validate(main,adjusted)  # ↳ Ruft guard.validate auf.
    rejects(reactivated)  # ↳ Ruft rejects auf.
for name in guard.DIGEST:  # ↳ Steuert die Schleife mit name in guard.DIGEST
    rejects(lambda:guard.locked(name,(guard.ARCHIVE/name).read_bytes()+b'x'))  # ↳ Ruft rejects auf.
rejects(lambda:guard.ancestry(guard.TIP,'windows-0.2.0'))  # ↳ Ruft rejects auf.
functions=guard.rows(guard.read('Funktionen.tsv'))  # ↳ Setzt functions auf guard.rows(guard.read('Funktionen.…
for selected in ('FuelQuote','ToggleLegacy','OpenValley','Choose','PayRate'):  # ↳ Steuert die Schleife mit selected in…
    row=next(x for x in functions if selected+'(' in x['Symbol'] and x['Vergleich']!='unverändert')  # ↳ Setzt row auf next(x for x in functions if…
    rejects(lambda:guard.reject_copies(functions,[{'Symbol neu':row['Symbol'],'Tokenhash neu':row['Hash']}]))  # ↳ Ruft rejects auf.
print('OK Archivschutz · 25 Negativproben für Inhalte, Zeit, Standorte, Darstellung, Referenz, Datenänderung und Codeübernahme')  # ↳ Gibt 'OK Archivschutz · 25 Negativproben für… aus.

from zuordnung import quality,records  # ↳ Bindet zuordnung import quality,records ein.
rules=list(records(ROOT/'docs/Hofgarten/Qualitaet.psv'))  # ↳ Setzt rules auf list(records(ROOT/'docs/Hofgarten/…
targets={r['id'][3:] for r in main}  # ↳ Setzt targets auf {r['id'][3:] for r in main}
for bad in [rules[:-1],rules+[rules[0]],[(rules[0][0],'999','a','b')]+rules[1:]]:  # ↳ Steuert die Schleife mit bad in…
    rejects(lambda:quality(bad,targets))  # ↳ Ruft rejects auf.
require(all(key in next(t for t in main if t['id']=='BP-'+bp)['accept'] for key,bp,*_ in rules),'Fehlender Auftrag')  # ↳ Prüft die Voraussetzung all(key in next(t for t in main if…
print('OK Qualität · 30 technische und 41 grafische Abschnitte · 3 Fehlerfälle')  # ↳ Gibt 'OK Qualität · 30 technische und 41 grafische… aus.

# Fehlerproben bleiben im Speicher. Keine Schreibzugriffe auf Originaldaten.
from funktionsaudit import parts, textgroups  # ↳ Bindet funktionsaudit import parts, textgroups ein.
from register3d import normal, proof_map  # ↳ Bindet register3d import normal, proof_map ein.
from arbeitsplan import DIR, Index, areas, code_paths, focus  # ↳ Bindet arbeitsplan import DIR, Index, areas, code_paths ein.
sub=list(records(DIR/'Funktionen.psv'))  # ↳ Setzt sub auf list(records(DIR/'Funktionen.psv')…
# Der Kurzweg soll keine Prüfungen des übergeordneten Bereichs als eigenen Beleg ausgeben.
from contextlib import redirect_stdout
from io import StringIO
for status in ('G','S','T'):
    task=next(row for row in sub if row[2]==status)
    with redirect_stdout(StringIO()) as buffer:
        focus('BP-'+task[0])
    result=buffer.getvalue()
    require(task[1] in result and task[5] in result and ('Quelle · native/' in result)==(task[7]!='–')
            and (' · native/' in result)==(task[7]!='–' or task[8]!='–' or task[10]!='–'),'Fokus '+task[0])
rejects(lambda:focus('999.999'))
print('OK Fokus · geplante, spielbare, teilweise und unbekannte Teilfunktion')
ev=proof_map(ROOT,proof)  # ↳ Setzt ev auf proof_map(ROOT,proof)
by={r['id'][3:]:r for r in main}  # ↳ Setzt by auf {r['id'][3:]:r for r in main}
def probe(field,value):  # ↳ Definiert die Funktion probe
    rows=deepcopy(sub)  # ↳ Setzt rows auf deepcopy(sub)
    rows[0][field]=value  # ↳ Ergänzt probe um rows[0][field]=value
    rejects(lambda:parts(rows,by,ev))  # ↳ Ruft rejects auf.
for field,value in [(0,sub[1][0]),(0,'999.01'),(1,sub[1][1]),(2,'G'),(2,'!'),(3,'–'),(5,''),(6,'999'),  # ↳ Steuert die Schleife mit field,value in…
                    (6,'007'),(7,'–'),(7,sub[0][7]+' '+sub[0][7].split()[0]),(8,'unbekannt'),(8,'credit'),(9,'Windows')]:  # ↳ Ergänzt probe um (6,'007'),(7,'–'),(7,sub[0][7]+'…
    probe(field,value)  # ↳ Ruft probe auf.
words=list(records(DIR/'Textgruppen.psv'))  # ↳ Setzt words auf list(records(DIR/'Textgruppen.psv'…
rejects(lambda:textgroups(old,normal,words[:-1]))  # ↳ Ruft rejects auf.
rejects(lambda:textgroups(old,normal,words+words[:1]))  # ↳ Ruft rejects auf.
rejects(lambda:proof_map(ROOT,proof.replace('Verweis|staff','Verweis|fehlt')))  # ↳ Ruft rejects auf.
i=Index([dict(file='native/TalCore/SnapshotRules.cs',symbol='Tal.ValleyStore.ValidateFarm()')])  # ↳ Setzt i auf Index([dict(file='native/TalCore/S…
rejects(lambda:i.verify('native/TalCore/ValleyStore.cs','ValidateFarm'))  # ↳ Ruft rejects auf.
rejects(lambda:i.verify('native/TalCore/SnapshotRules.cs','WrongType.ValidateFarm'))  # ↳ Ruft rejects auf.
rejects(lambda:i.migration('TalCore/SnapshotRules.cs ValidateFarm, ValidateFarm'))  # ↳ Ruft rejects auf.
require(code_paths()<=areas().keys(),'Rückbezug fehlt')  # ↳ Prüft die Voraussetzung code_paths()<=areas().keys(),'Rückbezug fehlt')
for key,expected in [('007','Teilumfang'),('062','Teilumfang'),('065','Teilumfang'),('083','Teilumfang')]:  # ↳ Steuert die Schleife mit key,expected in…
    require(by[key]['state']==expected,'Fachstatus '+key)  # ↳ Prüft die Voraussetzung by[key]['state']==expected,'Fachstatus '+key)
for key in ('010','050','060','062'):  # ↳ Steuert die Schleife mit key in ('010','050','060','062')
    require(by[key]['type']=='Spiel' and by[key]['line'] and 'Offen' not in by[key]['integration'],'Clientprobe '+key)  # ↳ Prüft die Voraussetzung by[key]['type']=='Spiel' and by[key]['line']…
for key in ('062.04','117.04'):  # ↳ Steuert die Schleife mit key in ('062.04','117.04')
    leaf=next(c for c in by[key[:3]]['children'] if c['id']=='BP-'+key)  # ↳ Setzt leaf auf next(c for c in…
    require(leaf['state']=='Geplant' and not leaf['tests'],'Keine Freigabe über Elternstatus')  # ↳ Prüft die Voraussetzung leaf['state']=='Geplant' and not…
# Lieferkette, Saisonsortiment, Dorfeinkauf, Kassenschlange, Angebotstage, Vorbestellung und Rückgabe nur mit eigenem Kernnachweis und Markthallenprobe.
for key in ('065.03','065.10','065.11','065.12','065.21','065.22','065.23'):  # ↳ Steuert die Schleife mit key in…
    leaf=next(c for c in by[key[:3]]['children'] if c['id']=='BP-'+key)  # ↳ Setzt leaf auf next(c for c in…
    require(leaf['state']!='Geplant' and leaf['tests'],'Nachweis fehlt '+key)  # ↳ Prüft die Voraussetzung leaf['state']!='Geplant' and…
children=[c for t in main for c in t['children']]  # ↳ Setzt children auf [c for t in main for c in…
require(all(c['axes']['Mensch']=='Ungeprüft' for c in children),'Keine automatische menschliche Abnahme')  # ↳ Prüft die Voraussetzung all(c['axes']['Mensch']=='Ungeprüft' for c in…
for axis,expected in [('Windows',{'BP-118.01'}),('Grafik',{'BP-006.01','BP-035.01'}),('Performance',{'BP-117.06'})]:  # ↳ Steuert die Schleife mit axis,expected in…
    require({c['id'] for c in children if c['axes'][axis]!='Ungeprüft'}==expected and  # ↳ Prüft die Voraussetzung {c['id'] for c in children if…
            all(c['axes'][axis]=='Teilprobe' for c in children if c['id'] in expected),'Abgrenzung '+axis)  # ↳ Ruft all auf.
print('OK Fachaudit ·',len(sub),'Teilfunktionen · 13 Prüfdimensionen ·',len(words),'Textgruppen · 20 Gegenproben')  # ↳ Gibt 'OK Fachaudit ·',len(sub),'Teilfunktionen · 13… aus.
from ki_register import connect,MAP  # ↳ Bindet ki_register import connect,MAP ein.
coverage=list(records(MAP))  # ↳ Setzt coverage auf list(records(MAP))
total=connect(main,None)  # ↳ Setzt total auf connect(main,None)
rejects(lambda:connect(main,None,coverage[:-1]))  # ↳ Ruft rejects auf.
rejects(lambda:connect(main,None,coverage+coverage[:1]))  # ↳ Ruft rejects auf.
rejects(lambda:connect(main,None,[r[:3]+['unknown.action'] if r[3]=='botany.route' else r for r in coverage]))  # ↳ Ruft rejects auf.
print(f'OK KI-REGISTER · {total} Einzelzuordnungen, neue BP, Dubletten und unbekannte Aktionen geprüft')  # ↳ Gibt f'OK KI-REGISTER · {total} Einzelzuordnungen… aus.

from arbeitsplan import STAND  # ↳ Bindet arbeitsplan import STAND ein.
from dokulinks import PUBLIC, archive_path, check_overview, published_proof  # ↳ Prüft die Zuordnung zwischen Freigabe und Paketnachweis.
require(all(archive_path(dict(version=v,report='Tests31/')) is None for v in ('1.0.0.0','1.1.0.0','1.2.0.0')),'Linux-Export ist kein Windows-Anhang')  # ↳ Hält den Linux-Export von der Prüfung veröffentlichter Windows-Pakete getrennt.
require(archive_path(dict(version='1.3.0.0'))=='docs/Weitental2/Freigaben/Windows-1.3.0.0.txt','Paket je Version')  # ↳ Verlangt einen eigenen Nachweis ab 1.3.
rejects(lambda:archive_path(dict(version='../falsch')))  # ↳ Ungültige Versionsangaben dürfen keinen Dateipfad ergeben.

def check_windows_assets():  # ↳ Prüft die Veröffentlichung mit kleinen lokalen Prüfdaten ohne Internet oder Upload.
    import hashlib  # ↳ Berechnet beide Summen aus unterschiedlichen Prüfinhalten.
    from unittest.mock import patch  # ↳ Stellt vorübergehende Abbrüche und fehlende Downloads nach.
    from urllib.error import HTTPError  # ↳ Unterscheidet dauerhafte HTTP-Fehler von unterbrochenen Übertragungen.
    from dokulinks import release_read, verify_package  # ↳ Prüft dieselben Funktionen wie der Hauptzweig.
    version = '9.9.9.9'  # ↳ Der Probelauf gehört zu keiner bestehenden Freigabe.
    tag = 'release-' + version  # ↳ Die erwartete Ausgabe muss zu beiden Dateinamen passen.
    name = f'Bloom-Prosper-{version}-Windows-x64.zip'  # ↳ Der Archivname folgt der Windows-Konvention.
    data = b'Archiv'  # ↳ Verwendet wenige Bytes anstelle eines neuen Exports.
    digest = hashlib.sha256(data).hexdigest()  # ↳ Die Windows-Prüfung und der Upload müssen denselben Inhalt meinen.
    sums = f'{digest}  {name}\n'.encode()  # ↳ Bildet die kanonische Summendatei des Workflows.
    local = f'OK ZIP mit check_package.py --compare · {len(data)} Bytes\nSHA256 {digest} {name}\n'  # ↳ Bindet die Größe und den Namen an den lokalen Beleg.
    def asset(file, content):  # ↳ Erstellt einen einzelnen Anhang entsprechend der öffentlichen GitHub-Antwort.
        return dict(name=file, size=len(content), digest='sha256:' + hashlib.sha256(content).hexdigest(),  # ↳ Getrennte Werte für Paket und Summendatei.
                    browser_download_url=f'{PUBLIC}/releases/download/{tag}/{file}', state='uploaded')  # ↳ Verlangt einen erreichbaren, vollständig hochgeladenen Anhang.
    package, checksum = asset(name, data), asset('SHA256SUMS.txt', sums)  # ↳ Das Prüfpaar hat voneinander unabhängige Namen und Summen.
    notes = ' '.join('[Datei](' + a['browser_download_url'] + ')' for a in (package, checksum))  # ↳ Die Hinweise verlinken beide Anhänge direkt.
    release = dict(tag_name=tag, draft=False, prerelease=False, assets=[package, checksum], body=notes)  # ↳ Erzeugt eine in sich stimmige Probe.
    require(verify_package(version, local, release, sums) == digest, 'Windows-Prüfsummen')  # ↳ Der Sollfall liefert die erwartete Prüfsumme des Archivs.
    for wrong in (dict(tag_name='pruefarchiv'), dict(draft=True), dict(prerelease=True), dict(body=''),  # ↳ Eine Kopie unter anderem Tag ist auch bei gleichem Inhalt keine Freigabe.
                  dict(assets=[package]), dict(assets=[package, checksum, checksum]), dict(assets=[asset(name, b'Neubau'), checksum]),  # ↳ Prüft einen fehlenden, doppelten und neu gebauten Anhang.
                  dict(assets=[dict(package, size=7), checksum]), dict(assets=[package, asset('SHA256SUMS.txt', b'falsch')])):  # ↳ Prüft beide Metadaten auch bei sonst richtigen Belegen.
        rejects(lambda: verify_package(version, local, {**release, **wrong}, sums))  # ↳ Eine Abweichung muss den Lauf abbrechen.
    rejects(lambda: verify_package(version, local + local, release, sums))  # ↳ Verhindert die Auswahl der günstigeren von mehreren Summen.
    rejects(lambda: verify_package(version, local.replace(version, '1.0.0.0'), release, sums))  # ↳ Das Archiv einer früheren Version darf nicht herangezogen werden.
    rejects(lambda: verify_package(version, local, release, sums + sums))  # ↳ Die Summendatei muss genau eine Zeile enthalten.
    with patch('dokulinks.sleep'), patch('dokulinks.open_public', side_effect=[TimeoutError(), TimeoutError(), FileNotFoundError()]) as request:  # ↳ Simuliert drei Übertragungsfehler ohne echte Wartezeit.
        try:  # ↳ Nur der Aufrufer kann aus dem letzten Netzfehler einen sichtbaren Warnhinweis machen.
            release_read('Probe')  # ↳ Eine unerreichbare Ausgabe darf niemals einen leeren Erfolg zurückgeben.
        except FileNotFoundError:  # ↳ Die dritte Störung muss unverändert zurückkommen.
            require(request.call_count == 3, 'Wiederholungsgrenze')  # ↳ Hält die Automatikkosten begrenzt.
        else:  # ↳ Eine verschluckte Störung würde eine Prüfung vortäuschen.
            raise AssertionError('Netzfehler unterdrückt')  # ↳ Verhindert einen falschen Erfolg auf main.
    with patch('dokulinks.open_public', side_effect=HTTPError('Probe', 404, 'fehlt', {}, None)):  # ↳ Ein fehlender Anhang ist kein vorübergehendes Zeitproblem.
        rejects(lambda: release_read('Probe'))  # ↳ Auch im kurzen Hauptzweiglauf muss die Prüfung abbrechen.
    print('OK Windows-Anhänge · Paket, Größe, Tag, zwei Summen, Neuausgabe, Mehrdeutigkeit und Netzfehler')  # ↳ Nennt die tatsächlich geprüften Merkmale.

check_windows_assets()  # ↳ Ergänzt die bestehende Offline-Prüfung der Freigabekette.


public=published_proof(STAND)  # ↳ Setzt public auf published_proof(STAND)
require(public['version']==STAND.get('published',STAND['version']),'Öffentlicher Prüfstand')  # ↳ Prüft die Voraussetzung public['version']==STAND.get('published',STAND['…
require(published_proof(public)==public,'Freigegebener Prüfstand')  # ↳ Prüft die Voraussetzung published_proof(public)==public,'Freigegebener…
overview=['# Bloom & Prosper von A bis Z','',f"**Windows x64 · {public['version']}**",  # ↳ Beschreibt die freigegebene Ausgabe auch bei höherer Entwicklungsversion.
          f'[Windows]({PUBLIC}/releases/latest)']  # ↳ Bindet den Einstieg an die jeweils aktuelle Downloadseite.
require(not list(check_overview(overview,public['version'])),'Einstieg der Spielerübersicht')  # ↳ Prüft die gültige Kombination.
for broken in [overview[1:],overview[:2]+['**Windows x64 · falsch**',overview[3]],  # ↳ Entfernt den Titel oder verfälscht die Versionszeile.
               overview[:3],overview+[overview[2]],overview[:3]+[f'[Windows]({PUBLIC}/releases)']]:  # ↳ Prüft fehlenden Download, doppelte Ausgabe und falsches Ziel.
    require(list(check_overview(broken,public['version'])),'Ungültige Spielerübersicht akzeptiert')  # ↳ Erwartet für jeden Fehler einen Befund.
invalid=[dict(STAND,published='falsch'),dict(STAND,published='999.0.0.0',previous='999.0.0.0'),  # ↳ Setzt invalid auf [dict(STAND,published='falsch'),di…
         dict(STAND,published='0.0.0.1',previous='0.0.0.2')]  # ↳ Ruft dict auf.
# Weiterentwicklung nach einer Freigabe ohne Versionssprung: Der Freigabelauf bleibt in derselben Kette.
if public is not STAND and public['version']==STAND['version']:  # ↳ Prüft die Bedingung public is not STAND and…
    invalid+=[dict(STAND,archives=[run for run in STAND['archives'] if run['results']!=public['results']]),  # ↳ Aktualisiert invalid über += mit [dict(STAND,archives=[run for run in…
              dict(STAND,base=STAND['code'])]  # ↳ Ruft dict auf.
for case in invalid:  # ↳ Steuert die Schleife mit case in invalid
    rejects(lambda:published_proof(case))  # ↳ Ruft rejects auf.
print('OK Veröffentlichung ·',public['version'],f'· Zuordnung und {len(invalid)} Gegenproben')  # ↳ Gibt 'OK Veröffentlichung ·',public['version'],f'·… aus.

def check_release_history():
    """Prüft am echten Übergang 1.2 → 1.3 beide Formen der Weiterentwicklung ohne neue Tags."""
    import json
    from unittest.mock import patch
    from bestand import git, rev  # ↳ Beide Freigaben müssen im vollständigen Git-Stand vorhanden sein.

    origin = rev('refs/tags/release-1.2.0.0')
    source = ':docs/Hofgarten/Pruefstand.json'
    proof = json.loads(git('show', origin + source))  # ↳ Der archivierte Freigabelauf wird unmittelbar aus dem Tag gelesen.
    later = json.loads(git('show', 'refs/tags/release-1.3.0.0' + source))
    old = proof['version']
    for version in (old, '999.0.0.1'):
        case = dict(later, version=version, published=old)  # ↳ Nur die Entwicklungsnummer wechselt, die Prüfkette bleibt gleich.
        status = [(1, f'- **Prüfstand {version}.**'), (2, '- **In Entwicklung auf main.**')]
        with patch('dokulinks.lines', return_value=status):  # ↳ Nur die zwei Statuszeilen simulieren, alle Git- und Paketprüfungen bleiben echt.
            require(published_proof(case) == proof, 'Freigabe vor der Fortsetzung')
            kept = case['archives']
            cutoff = len(proof['archives'])  # ↳ Hinter dem letzten Altlauf muss exakt die veröffentlichte Prüfung folgen.
            wrong = deepcopy(kept)
            entry = next(r for r in wrong[:cutoff] if r.get('parallel'))
            entry.pop('parallel')  # ↳ Selbst bei unveränderten Protokollnamen muss die parallele Herkunft erhalten bleiben.
            broken = [
                dict(case, archives=kept[:cutoff] + kept[cutoff+1:]),
                dict(case, archives=[kept[1], kept[0], *kept[2:]]),
                dict(case, archives=kept + [kept[cutoff]]),
                dict(case, archives=wrong),
                dict(case, baseline=dict(case['baseline'], code=case['code'])),
                dict(case, report='anderer/'),
                dict(case, base=case['code']),
                dict(case, code=proof['code']),
            ]
            for damaged in broken:
                rejects(lambda: published_proof(damaged))  # ↳ Kein beschädigter Übergang darf die öffentliche Freigabe bestätigen.
            if version != old:
                new = dict(case, base=origin, archives=[])  # ↳ Eine neue Kette darf direkt beim Vorgänger beginnen.
                new.pop('baseline')
                require(published_proof(new) == proof, 'Eigene Kette nach Freigabe')
    print('OK Freigabekette · Fortsetzung mit und ohne Versionssprung, neue Basis und 16 Gegenproben')


check_release_history()

from arbeitsplan import paired_changes  # ↳ Prüft explizit dokumentierte Zusammenführungen ohne das Spiel zu starten.

def check_shared_methods():  # ↳ Stellt zwei gleichartige Proben einer gemeinsamen Nachfolgerin gegenüber.
    def method(name):  # ↳ Verwendet dieselben Schlüsselfelder wie die Roslyn-Ausgabe.
        return dict(file=name+'.cs',symbol=name+'.Run()',hash=name,body='identisch',line=1)  # ↳ Trennt den Hash der Deklaration vom Rumpf.
    before=[method('Erste'),method('Zweite')]  # ↳ Ausgangspunkt sind zwei unabhängige Hilfsfunktionen.
    after=method('Gemeinsam')  # ↳ Beide dürfen genau diesen neuen Rumpf teilen.
    def key(m):  # ↳ Bildet den Dreierschlüssel der Registerquelle.
        return [m['file'],m['symbol'],m['hash']]  # ↳ Berücksichtigt den Pfad, die Signatur und den Tokenhash.
    pairs=[key(m)+key(after)+['Gleicher Testaufbau'] for m in before]  # ↳ Belegt jede frühere Methode mit einer eigenen Entscheidung.
    changes=list(paired_changes(before,[after],pairs))  # ↳ Durchläuft die echte Auflösung des Registers.
    require([row[0] for row in changes]==['Zusammengeführt']*2,'Herkunft der gemeinsamen Methode')  # ↳ Verlangt die Rückverfolgung beider Kopien.
    rejects(lambda:list(paired_changes(before,[dict(after,body='abweichend')],pairs)))  # ↳ Lehnt einen veränderten Zielrumpf ab.
    rejects(lambda:list(paired_changes(before,[after],pairs+[pairs[0]])))  # ↳ Lehnt eine doppelt vergebene Quelle ab.
    rejects(lambda:list(paired_changes(before,[dict(after,hash='veraltet')],pairs)))  # ↳ Lehnt ein Ziel mit anderer Signatur ab.
    print('OK Zusammenführung · zwei Herkünfte, drei Gegenproben')  # ↳ Meldet die geprüften Grenzen.

check_shared_methods()  # ↳ Führt die Gegenproben bei jeder Registerprüfung aus.

# Jede Ergänzung aus dem Sortimentsabgleich braucht eine konkrete Handlung mit eigener BP-Zuordnung.
import json  # ↳ Liest den exportierten Katalog ohne laufendes Spiel.
from urllib.parse import urlsplit  # ↳ Trennt die Adresse des Produktbelegs vom Produktpfad.
def sortiment(quellen,nutzen):  # ↳ Vergleicht Register, Belege und Verwendungszweck der Erweiterung.
    gruppen=json.loads((DIR.parent/'BloomContent/Katalog.json').read_text(encoding='utf-8'))['groups']  # ↳ Verwendet dieselben Karten wie der Hofatlas.
    namen={e['id']:e['name'] for g in gruppen.values() for e in g['entries']}  # ↳ Verknüpft Karten nur über die stabile Kennung.
    ziele={'BP-'+r[0]:r for r in sub}  # ↳ Bindet jede Handlung an eine einzelne Teilfunktion.
    belegt=set()  # ↳ Erfasst Produktbelege getrennt von bereits spielbaren Werkzeugen.
    for bp,bereich,titel,karte,url in quellen:  # ↳ Ein Produkt darf verschiedene Entscheidungen begründen.
        require(bp not in belegt and bp in ziele and ziele[bp][1]==titel and bereich,'Zuordnung Sortiment '+bp)  # ↳ Verhindert doppelte oder veraltete Titel.
        require(karte=='–' or karte in namen,'Unbekannte Katalogkarte '+karte)  # ↳ Erlaubt neue Ideen ohne vorhandene Karte.
        link=urlsplit(url)  # ↳ Berücksichtigt auch die Mietangebote der Händler.
        require(link.scheme=='https' and link.netloc in {'www.obi.de','toom.de','www.bauhaus.info','www.hornbach.de'} and len(link.path)>1,'Produktquelle '+bp)  # ↳ Prüft die Herkunft ohne Netzzugriff.
        belegt.add(bp)  # ↳ Markiert die Teilfunktion für den Kartenabgleich.
    gesehen=set()  # ↳ Mehrere Karten dürfen denselben Arbeitsgang verwenden.
    for karte,name,bp,zweck in nutzen:  # ↳ Jede neue Karte hat genau einen vorrangigen Zweck.
        require(karte not in gesehen and namen.get(karte)==name and zweck.strip() not in ('','–'),'Nutzen fehlt oder doppelt '+karte)  # ↳ Erkennt fehlende, doppelte und umbenannte Karten.
        require(bp in ziele and (bp in belegt or ziele[bp][8]!='–'),'Unbelegte Verwendung '+bp)  # ↳ Akzeptiert Produktanforderungen oder durch Proben belegte Arbeit.
        gesehen.add(karte)  # ↳ Zählt verschiedene Karten statt der Tabellenzeilen.
    require(len(gesehen)==339 and len(belegt)==302,'Umfang Sortimentsabgleich')  # ↳ Sichert die vollständige Zuordnung dieses Entwicklungspakets.
def tabelle(datei):  # ↳ Liest die sortierbaren Zuordnungen ohne Kopfzeile.
    return [zeile.split('\t') for zeile in (DIR/datei).read_text(encoding='utf-8').splitlines()[1:]]  # ↳ Behandelt Produktadressen als Text.
quellen,nutzen=tabelle('Sortiment.tsv'),tabelle('Kartenbedarf.tsv')  # ↳ Übergibt die unveränderten Zeilen an die Prüfung.
sortiment(quellen,nutzen)  # ↳ Prüft die beiden vollständigen Listen.
rejects(lambda:sortiment(quellen,nutzen[:-1]))  # ↳ Erkennt einen verlorenen Kartenzweck.
rejects(lambda:sortiment(quellen[:-1]+quellen[:1],nutzen))  # ↳ Erkennt einen durch eine Dublette ersetzten Beleg.
rejects(lambda:sortiment(quellen,[nutzen[0][:3]+['–']]+nutzen[1:]))  # ↳ Auch ein Platzhalter darf keinen Zweck vortäuschen.
print('OK Sortimentsabgleich ·',len(nutzen),'Kartenzwecke ·',len(quellen),'Anforderungen · 3 Gegenproben')  # ↳ Meldet Abdeckung und Fehlerfälle getrennt.
require(by['014']['state']=='Teilumfang' and by['014']['line'],'Beleg für vorhandene Bauten verloren')  # ↳ Ein neues Tor als Plan darf bestehende Zugänge nicht herabstufen.
require(by['075']['state']=='Geplant','Fuhrpark ohne Prüfung freigegeben')  # ↳ Neue Aufgaben dürfen einen reinen Plan nicht zum geprüften Umfang machen.
