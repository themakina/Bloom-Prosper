"""Verknüpft bestehende BP-Themen, gezielte Prüfungen und offene Folgearbeiten."""
from collections import Counter, defaultdict
import re
import csv
import io
import bestand

from arbeitsplan import DIR, STAND, inspect_sources
from zuordnung import check, records, tsv

AXES = ('Anforderung','Implementierung','Spielwelt','Bedienung','Grafik','Animation und Ton',
        'Wirtschaft','Balancing','Performance','Spielstand','Automatiktests','Windows','Mensch')
STATES = dict(S='Spielbar integriert',T='Teilweise implementiert',K='Technisch implementiert',
              G='Geplant',H='Archiviert')
FLAGS = dict(E='Wirtschaft',D='Spielstand',B='Bedienung',W='Spielwelt')
OPEN = 'Ungeprüft'
PART = 'Teilprobe'
AUTO = 'Automatisiert geprüft'


def words(value):
    return [] if value=='–' else value.split()


def dimensions(state, probes, flags):
    axes=dict.fromkeys(AXES,OPEN)
    axes['Anforderung']='Archiviert' if state=='H' else 'Erfasst'
    axes['Implementierung']=STATES[state]
    check(set(flags)<=FLAGS.keys() and len(set(flags))==len(flags),'Unbekannte oder doppelte Prüfdimension')
    client=any(r['type']=='Spiel' and r['line'] for r in probes)
    check(state!='S' or client,'Spielbar ohne Clientprobe')
    check(state not in 'GH' or not (probes or flags),'Plan oder Archiv mit aktivem Nachweis')
    check(not flags or probes,'Teilprüfung ohne Probe')
    if client:
        axes['Spielwelt']=axes['Bedienung']=PART
    verified={r['type'] for r in probes if r['line']}
    if 'Bild' in verified: axes['Grafik']=PART
    if 'Messung' in verified: axes['Performance']=PART
    if 'EXE' in verified: axes['Windows']=PART
    if probes and all(r['line'] for r in probes):
        axes['Automatiktests']=AUTO
        for flag in flags: axes[FLAGS[flag]]=PART
    return axes


def parts(source,by,evidence,index=None):
    seen=set()
    titles=set()
    entries=defaultdict(list)
    for num,title,state,access,scope,todo,related,code,proof,flags,assets in source:
        bp=num[:3]
        check(re.fullmatch(r'\d{3}\.\d{2,}',num) and num not in seen and bp in by,'Ungültige Teil-ID '+num)
        owner=by[bp]
        titlekey=re.sub(r'\W+',' ',title.casefold()).strip()
        check(titlekey and titlekey not in titles and todo.strip() not in ('','–'),'Doppelte Funktion oder fehlendes Ziel '+num)
        check(state in STATES and owner['state'] not in ('Ersetzt','Vorgabe'),'Status '+num)
        check(bool(words(code))==(state!='G') and (state!='S' or access not in ('','–')),'Fehlender Zugriff oder Code '+num)
        check(bool(words(scope))==(state!='G'),'Fehlender oder widersprüchlicher Ist-Umfang '+num)
        keys=words(proof)
        deps=words(related)
        check(set(keys)<=evidence.keys() and len(set(keys))==len(keys),'Ungültige Testzuordnung '+num)
        check(set(deps)<=by.keys() and bp not in deps and len(set(deps))==len(deps),'Ungültige Abhängigkeit '+num)
        check(len(set(words(code)))==len(words(code)),'Doppelte Prüfstelle '+num)
        direct=['native/'+a for a in words(assets)]
        check(len(direct)==len(set(direct)) and (not direct or state not in 'GH'),'Datenbezug '+num)
        if index:
            for file in direct:
                index.verify(file,'')
        links=[]
        for ref in words(code):
            path,func=ref.split(':')
            path='native/'+path+('' if '.' in path else '.cs')
            check(func and '..' not in path,'Symbol fehlt '+num)
            if index:
                hits=index.verify(path,func)
                for hit in hits:
                    links.append(dict(path=path,name=hit['symbol'],line=hit['line']))
        probes=[evidence[key] for key in keys]
        check(len({p['alias'] for p in probes})==len(keys),'Test über zwei Schlüssel '+num)
        axes=dimensions(state,probes,words(flags))
        entries[bp].append(dict(id='BP-'+num,title=title,ref=owner['id'],chapter=owner['chapter'],
            priority=owner['priority'],origin=owner['origin'],state=STATES[state],axes=axes,
            scope=scope,access=access,todo=todo,deps=['BP-'+k for k in deps],code=links,tests=keys,
            estimate='Im Themenaufwand enthalten, einzeln ungeprüft',debt='Weitere Fehler ungeprüft',
            assets=direct))
        seen.add(num)
        titles.add(titlekey)
    return entries


def parent(r,children):
    # The declared scope is an upper bound. Never promote a parent through a single passing child.
    values=Counter(c['state'] for c in children)
    if children:
        if set(values)<={STATES['G'],STATES['H']}:
            r['state']='Geplant' if STATES['G'] in values else 'Altstand'
        elif len(values)>1 or STATES['S'] not in values or r['state']!='Spielbarer Umfang':
            r['state']='Teilumfang'
        r['summary']=' · '.join(f'{v} × {k}' for k,v in values.items())
    else:
        r['summary']='Themenprüfung, fachliche Zerlegung offen'
    r['children']=children
    r['deps']=sorted({n for c in children for n in c['deps']})
    axes=dict.fromkeys(AXES,OPEN)
    axes['Anforderung']='Ersetzt' if r['state']=='Ersetzt' else 'Erfasst'
    axes['Implementierung']=r['state']
    if children:
        for k in AXES[2:]:
            hits=sum(c['axes'][k]!=OPEN for c in children)
            if hits:
                axes[k]=f'{hits}/{len(children)} mit Teilnachweis'
    elif r['line']:
        axes['Automatiktests']='Historische Probe' if r['type']=='Alt' else PART
        if r['type']=='Spiel':axes['Spielwelt']=axes['Bedienung']=PART
    r.update(axes=axes,logic=axes['Automatiktests'],integration=axes['Spielwelt'],quality=axes['Grafik'],
             ux=axes['Bedienung'],performance=axes['Performance'],balance=axes['Balancing'],
             windows=axes['Windows'],human=axes['Mensch'])
    r['audit']=' · '.join(k+' – '+v for k,v in axes.items())


def textgroups(old,normal,source):
    groups=defaultdict(list)
    for o in old:groups[normal(o['title'])].append(o)
    sets={v[0]['id'][0]+str(int(v[0]['id'][-4:])):v for v in groups.values() if len(v)>1}
    choices={}
    for key,decision,comment in source:
        check(key in sets and key not in choices,'Doppelter oder veralteter Textanker '+key)
        group=sets[key]
        targets=sorted({r['ref'] for r in group})
        treatment={o['valid'] for o in group}
        expected='Querverweis' if len(targets)>1 else 'Folgeregel' if treatment!={'Gültig'} else 'Gemeinsames Thema'
        check(decision==expected and (decision=='Gemeinsames Thema' or comment not in ('','-')),'Textgruppe neu beurteilen '+key)
        notes={o['note'] for o in group if o['note']}
        check(len(notes)<=1,'Mehrdeutige Konfliktregel '+key)
        historical=len({o['old'] for o in group})>1
        check(historical==bool(notes),'Historischer Statuskonflikt '+key)
        reason=next(iter(notes),'')
        if comment!='-':reason+=' '+comment
        if not reason:reason='Eine fachliche Zuständigkeit. Alle Quellen bleiben einzeln prüfbar.'
        choices[key]=dict(id=group[0]['id'],title=group[0]['title'],state=decision,refs=[o['id'] for o in group],
                          targets=targets,reason=reason.strip(),conflict=historical)
    check(choices.keys()==sets.keys(),'Unbewertete Textgruppe')
    return list(choices.values())


def attach(main, old, evidence, normal, write):
    by={r['id'][3:]:r for r in main}
    index,files,metrics=inspect_sources(by,evidence,write)
    for k,r in by.items():
        r['files']=sorted(x for x,v in files.items() if k in v['ids'])
    entries=parts(records(DIR/'Funktionen.psv'),by,evidence,index)
    for k,r in by.items():
        parent(r,entries[k])
    groups=textgroups(old,normal,records(DIR/'Textgruppen.psv'))
    allparts=[p for r in main for p in r['children']]
    previous={r['BP']:r for r in csv.DictReader(io.StringIO(
        bestand.git('show',STAND['base']+':MECHANIKEN.tsv').decode()),delimiter='\t')}
    earlier=list(csv.DictReader(io.StringIO(
        bestand.git('show',STAND['base']+':docs/Hofgarten/Teilfunktionen.tsv').decode()),delimiter='\t'))
    check({r['ID'] for r in earlier}<={r['id'] for r in allparts},'Historische Teilfunktion fehlt')
    metrics['previousParts']=len(earlier)
    metrics['previousParents']=len({r['Hauptthema'] for r in earlier})
    metrics['previousAxes']=sum(axis in earlier[0] for axis in AXES)
    check(set(previous)<={r['id'] for r in main},'Historisches Hauptthema fehlt')
    for r in main:
        oldrow=previous.get(r['id'])
        r['was']=oldrow['Implementierung'] if oldrow else 'Neu'
        r['review']='Status geändert' if r['was']!=r['state'] else 'Status gleich'
        if oldrow and oldrow['Umfang und Zweck']!=r['scope']:r['review']+=' · Umfang geändert'
    tasks=[]
    valid={r['id']:r for r in main+allparts}
    for rank,number,text in records(DIR/'Prioritaeten.psv'):
        key='BP-'+number
        check(key in valid and int(rank)==len(tasks)+1 and text,'Ungültige Priorität '+key)
        tasks.append(dict(id=key,rank=int(rank),title=valid[key]['title'],todo=text))
    check(len(tasks)==len({t['id'] for t in tasks})==10,'Prioritäten unvollständig')
    cells=[['ID','Hauptthema','Name','Bereich','Ursprung','Priorität','Umfang und Nutzen','Voraussetzung und Zugang',
            'Abhängigkeiten','Offen und nächstes Prüfkriterium','Fehler','Restaufwand','Symbole','Daten und Assets',
            'Prüfstellen','Genaue Teilnachweise','Stand','Code','Interne Prüfung',*AXES]]
    for c in allparts:
        proof=[evidence[x] for x in c['tests']]
        cells.append([c['id'],c['ref'],c['title'],c['chapter'],c['origin'],c['priority'],c['scope'],c['access'],
           ' '.join(c['deps']),c['todo'],c['debt'],c['estimate'],
           ' / '.join(v['path']+' '+v['name'] for v in c['code']),' '.join(c['assets']),
           ' / '.join(r['check']+' '+r['method'] for r in proof),
           ' / '.join(r['log']+' '+r['line'] for r in proof),STAND['version'],STAND['code'],STAND['day'],*c['axes'].values()])
    write('docs/Hofgarten/Teilfunktionen.tsv',tsv(cells))
    return dict(stand=STAND,tasks=tasks,groups=groups,evidence=evidence,axes=AXES,metrics=metrics,
                parts=len(allparts),decomposed=sum(bool(v) for v in entries.values()))


def summary(data):
    m=data['metrics']
    g=data['groups']
    word=Counter(v['state'] for v in g)
    delta=Counter(e['kind'] for e in m['change'])
    s=STAND
    report=f"""# Registerprüfung · {s['version']} · {s['day']}

[Git-Vergleich]({s['repo']}/compare/{s['base']}...{s['code']}) · [Prüfstand]({s['repo']}/commit/{s['results']}) · [Register](FEATURE_REGISTRY.md) · [Teilfunktionen](docs/Hofgarten/Teilfunktionen.tsv) · [Dateizuordnung](docs/Hofgarten/Module.tsv) · [Methodendelta](docs/Hofgarten/Methoden-{s['version']}.tsv)

Interner Arbeitsstand. Die Zuordnung einer Datei belegt weder vollständige Spiellogik noch Bedienqualität. Die technische Zuordnung erfasst {m['codeCount']} C#-Dateien einschließlich Altbestand, Vorschau, Prüfern und Labor. Roslyn zählt auch Konstruktoren, lokale Funktionen und Zugriffsmethoden.

| Merkmal | {s['previous']} | {s['version']} |
|---|---:|---:|
| Roslyn-Einträge | {m['symbolsBefore']} | {m['symbolsNow']} |
| Eigene Unterfunktions-IDs | {m['previousParts']} | {data['parts']} |
| Themen mit eigener Untergliederung | {m['previousParents']} | {data['decomposed']} |
| Mehrdimensionale Prüfwerte je Unterfunktion | {m['previousAxes']} | {len(AXES)} |

**Änderungen an C#-Symbolen** · {', '.join(k+' '+str(v) for k,v in sorted(delta.items()))}. Eine Namensänderung bleibt bis zur fachlichen Zuordnung ein Prüfauftrag.

**Wortlautvergleich** · {len(g)} normalisierte Gruppen. {word['Gemeinsames Thema']} mit gemeinsamer Zuständigkeit, {word['Querverweis']} mit mehreren fachlichen Bezügen, {word['Folgeregel']} mit Nachfolgeregel. Davon {sum(v['conflict'] for v in g)} mit unterschiedlichen Altstatus. [Abgrenzung](docs/Hofgarten/Textgruppen.psv) und [Konfliktentscheidungen](docs/Hofgarten/Konflikte.psv) bewahren die Originale. Semantische Ähnlichkeit über verschiedene Formulierungen hinweg bleibt eine Fachprüfung.

## Architektur unter Änderungslast

| Typ | Methoden vorher / jetzt | Dateien | Höchster Verzweigungswert vorher / jetzt | Aktuelle Prüfstelle |
|---|---:|---:|---:|---|
"""
    for before,after in zip(m['risksBefore'][::3],m['risks'][::3]):
        report+=f'| {after[0]} | {before[1]} / {after[1]} | {after[2]} | {before[5]} / {after[5]} | [{after[4]}]({after[3]}) |\n'
    report+='\nGezählt werden Methodendeklarationen im aktiven Kern, Client, Szenario und Messwerkzeug. Roslyn zählt Verzweigungen und logische Operatoren nach [Structure.cs](native/Tools/Methoden/Structure.cs). Die Zuordnung der aktuellen Dateien gilt für beide Stände. Das Verfahren misst keine Entwicklungszeit.\n\n'
    report+='## Nächste zehn Prüf- und Entwicklungsschritte\n\n'
    for t in data['tasks']:
        report+=f"{t['rank']}. **{t['id']} · {t['title']}** · {t['todo']}\n"
    return report+'\n'
