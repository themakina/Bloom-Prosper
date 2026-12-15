"""Verknüpfungen, Abnahmen und Migrationssicht. Die Ausgaben haben keine eigenen Statusquellen."""
import csv, hashlib, io, re
from collections import Counter, defaultdict
from pathlib import Path
def check(ok,why):
    if not ok: raise ValueError(why)
def bind(old,items,source):
    known={d['id']:d for d in old.values()};seen=set()
    for r in csv.DictReader(io.StringIO(source),delimiter='\t'):
        name=r['Original'];topic=r['Thema']
        check(name in known and name not in seen,'Fehlende oder doppelte Original-ID '+name);seen.add(name)
        entry=known[name];prev=entry['ref'] or '–'
        check(re.fullmatch('BP-[0-9]{3}',topic) and topic[3:] in items,'Unbekanntes Ziel '+topic)
        check(prev==r['Vorher'],'Bezug 0.2.0.6 geändert '+name)
        check(r['Art'] in ('Anforderung','Beispiel','Verbot','Qualitätsstandard','Entwicklungsauftrag','Dokumentation'),'Art '+name)
        check(r['Geltung'] in ('Gültig','Ersetzt','Angepasst','Zurückgestellt'),'Geltung '+name)
        if prev not in ('–',topic) or r['Geltung']!='Gültig':
            check(r['Entscheidung'] and len(r['Entscheidung'])>5,'Begründung fehlt '+name)
        entry.update(ref=topic,prev=prev,kind=r['Art'],valid=r['Geltung'],reason=r['Entscheidung'])
    check(known.keys()==seen,'Unverknüpfte Originale '+str(sorted(known.keys()-seen)[:8]))
    check(sum(v['prev']!='–' for v in known.values())==342,'Alter Bezug beschädigt')
    for v in known.values():items[v['ref'][3:]]['refs'].append(v['id'])
def records(file):
    for line in file.read_text(encoding='utf-8').splitlines():
        if line and not line.startswith('#'):yield line.split('|')
def tsv(rows):
    buf=io.StringIO();w=csv.writer(buf,delimiter='\t',lineterminator='\n')
    for row in rows:w.writerow([x or '–' for x in row])
    return buf.getvalue()
def quality(rows,by):
    result=defaultdict(list)
    seen=set()
    for key,bp,objective,status in rows:
        check(key not in seen and bp in by and objective.strip() and status.strip(),'Qualitätsbezug '+key)
        seen.add(key)
        result[bp].append(key+' · '+objective)
    check(seen=={f'{k}-{i:02}' for k,n in [('TQ',30),('GQ',41)] for i in range(1,n+1)},'Qualitätsauftrag unvollständig')
    return result

def enrich(root,main):
    by={r['id'][3:]:r for r in main};path=root/'docs/Hofgarten'
    commitments=quality(records(path/'Qualitaet.psv'),by)
    refs={}
    original=(path/'Systemauftrag.txt').read_bytes()
    check(hashlib.sha256(original).hexdigest()=='0bfafaf89d167e5279ba03eedb1728af8ccf3f69176b58d973db20c3ac321e1a','Original des Systemauftrags geändert')
    old_map=path/'Systembezug.psv'
    check(hashlib.sha256(old_map.read_bytes()).hexdigest()=='afb10d4d9108e5493a1fded33f6ddd89e2d12bc26a7a9df31838de6e18ecdfd1','Ursprüngliche Bezüge geändert')
    full=(path/'Systemauftrag-45.txt').read_bytes()
    check(full.startswith(original+'vermögen.'.encode()) and hashlib.sha256(full).hexdigest()=='c0ecde29b5b284ff6645bb870cae504583aad139c25a047654abdce982d154dd','Entwurf weicht von der bestätigten Ergänzung ab')
    chapters=[f'{int(n):02}' for n in re.findall(r'^## (\d+)\. ',full.decode('utf-8'),re.M)]
    for key,codes,description in records(path/'Systembezug-45.psv'):
        targets=codes.split()
        check(key not in refs and targets and len(targets)==len(set(targets)) and set(targets)<=by.keys() and description,'Zuordnung Systemauftrag '+key)
        refs[key]=(targets,description)
    check(chapters==list(refs)==[f'{n:02}' for n in range(1,46)],'Systemauftrag unvollständig')
    for key,codes,description in records(old_map):
        check(set(codes.split())<=set(refs[key][0]) and (key=='17' or refs[key][1]==description),'Ursprüngliche Zuordnung verloren '+key)
    ui={};migrations={}
    for key,codes,scope in records(path/'UI-Auftraege.psv'):
        check(key not in ui and scope and codes and set(codes.split())<=by.keys(),'UI-Abschnitt '+key)
        ui[key]=(codes,scope)
    check(set(ui)=={f'{k}{i:02}' for k,n in [('D',13),('A',17)] for i in range(1,n+1)},'UI-Aufträge unvollständig')
    for k,old,prior,now,state,todo,tests in records(path/'Migration.psv'):
        check(k in by and k not in migrations and all((old,prior,now,state,todo,tests)),'Migrationssatz '+k)
        from archivschutz import read
        if old.startswith('A3/'):
            # No checkout or loading source code into the client.
            inventory=read('Funktionen.tsv')
            for archive_path in re.findall(r'A3/([\w/]+\.cs)',old):
                check('native/'+archive_path+'\t' in inventory,'Archivpfad fehlt '+archive_path)
        for file in re.findall(r'[\w/]+\.cs\b',('' if old.startswith('A3/') else old)+' '+now+' '+tests):
            check((root/'native'/file).is_file(),'Migrationspfad fehlt '+file)
        migrations[k]=dict(earlier=old,prior=prior,current=now,migration=state,issue=todo,case=tests)
    check(set('031 050 071 072 075 076 077 078 081 086 087 091 092 107 117'.split())<=migrations.keys(),'Schwerpunkte fehlen')
    ui_notes={}
    for key,marker,comment,step in records(path/'Bedienproben.psv'):
        check(key in by and key not in ui_notes and comment and step,'Bediennotiz '+key)
        if marker:
            check(marker in (root/'native/Tal/InteractionChecks.cs').read_text(encoding='utf-8'),'UI-Prüfstelle fehlt '+marker)
        ui_notes[key]=(comment,step)
    for k,r in by.items():
        r['system']='\n'.join('SYS-'+num+' · '+text for num,(keys,text) in refs.items() if k in keys)
        r['ui']='\n'.join(name+' · '+scope for name,(keys,scope) in ui.items() if k in keys.split())
        r.update(migrations.get(k,dict(earlier='–',prior='Kein gesonderter Methodenvergleich für diese Anforderung',
            current=r['src'] or '–',migration={'Ersetzt':'Bewusst ersetzt','Vorgabe':'Dauerhafte Vorgabe','Altstand':'Anbindung offen','Geplant':'Kein Nachweis im neuen Client'}.get(r['state'],'Funktionsvergleich offen'),issue=r['accept'],case=r['check'] or '–')))
        comment,step=ui_notes.get(k,('',r['issue']))
        r['improve']=step
        r['earlierUx']=comment
        r['accept']+=''.join(' '+x for x in commitments[k])
        r['explicitMigration']=k in migrations
    return ui

def export(root,main,old,write,version):
    by={r['id']:r for r in main}
    header='BP|Thema|Ursprung|Priorität|Restpunkte|Umfang und Zweck|Abnahmekriterium|Implementierung|Migration|Logik|Integration|Balancing|UI/UX|Bildqualität|Performance|Windows-Spieltest|Menschliche Abnahme|Schwachstelle oder Prüfbedarf|Nächster Schritt|Code|Testbezug|Protokoll|Teilnachweis|UI-Abschnitte|Quellen|Systemauftrag'.split('|')
    cols='id title origin priority points scope accept state migration logic integration balance ux quality performance windows human issue improve src case log line'.split()
    write('MECHANIKEN.tsv',tsv([header]+[[*(str(r[k]) for k in cols),r['ui'].replace('\n',' / '),', '.join(r['refs']),r['system'].replace('\n',' / ')] for r in main]))
    body=['Original|Originalwortlaut|Altstatus|Art|Geltung|BP 0.2.0.6|BP aktuell|Entscheidung|Historische HF|Masterbezug des Themas|Frühere Quellstelle des Themas|Früherer Umfang|Aktueller Bezug des Themas|Themenumfang heute|Themenstatus|Migrationsstand Thema|Risiko oder Anpassung|Thementest|Teilnachweis|Einzelabnahme'.split('|')]
    for o in old:
        r=by[o['ref']]
        body.append([*(o[k] for k in 'id title old kind valid prev ref reason'.split()),o['hf'],
             *(r[k] for k in 'origin earlier prior current scope state migration issue case log'.split()),'Offen'])
    write('docs/Hofgarten/Rueckverfolgung.tsv',tsv(body))
    text=f"""# Migrationsmatrix · {version}

[Master](docs/Weitental2/MASTER_CONCEPT.md) · [Einzelbezüge](docs/Hofgarten/Rueckverfolgung.tsv) · [Audit](MECHANIKEN.tsv) · [Git-Prüfung](BESTANDSSCHUTZ.md)

Der Vergleich erfasst die Hauptlinie und die separat archivierte Alpha 3. A3/ bezeichnet den Pfad unter native/ in der originalen Alpha-3-Historie im Archivzweig archiv/git-0.2.0.23. [Symbole](docs/Hofgarten/Archiv/Funktionen.tsv) und [Entscheidungen](docs/Hofgarten/Archiv/Entscheidungen.tsv) sind über den fachlichen BP-Bezug mit dieser Tabelle verbunden. Eine thematische Nähe belegt keine Methodengleichheit. Die Einzelabnahme bleibt offen. Originaltexte, gegenwärtige Umsetzung und Messergebnisse haben getrennte Status.

## Geprüfte Übergänge und gezielte offene Vergleiche

| Thema | Früher | Heute | Integrationsbefund | Regression oder Prüfauftrag | Testbezug |
| --- | --- | --- | --- | --- | --- |
"""
    for r in main:
        if r['prior'].startswith('Kein gesonderter'):continue
        text+=f"| {r['id']} · {r['title']} | {r['earlier']}<br>{r['prior']} | {r['current']}<br>{r['scope']} | {r['migration']} | {r['issue']} | {r['case']} |\n"
    text+="""
## Lücken und Freigabe

Die ergänzende Tabelle enthält 2.226 ursprüngliche G/E-Bezüge und ihre historischen HF-IDs. Weitere 898 Texte und 364 Definitionen bleiben gesonderte Archivdatensätze. Bei Referenzen ohne exakte Quellentsprechung ist die fachliche Gleichwertigkeit offen. Die [Entscheidungsregeln](docs/Hofgarten/Archiv/README.md) und die Sperre gegen unkontrollierte Wiederaufnahme gelten vor jeder Freigabe.
"""
    write('MIGRATION_MATRIX.md',text)
