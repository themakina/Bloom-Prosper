"""Bloom Studio für Bloom Content. Kandidaten verändern nie eingebettete Spieldaten."""
import argparse, difflib, json, re, subprocess, sys, tempfile
from pathlib import Path
from archivschutz import subject

ROOT=Path(__file__).resolve().parents[2]
SRC=ROOT/'native/TalCore/Inhalte'
DLL=ROOT/'native/TalTests/bin/Release/net11.0/Tal.Tests.dll'
DOC=ROOT/'docs/BloomContent'
COUNT=32

def check(ok,note):
    if not ok: raise ValueError(note)
def unique(items):
    result={}
    for k,v in items:
        check(k not in result,'Doppeltes Feld '+k)
        result[k]=v
    return result
def load(path):
    check(not path.is_symlink() and path.is_file() and 0<path.stat().st_size<32000000,str(path))
    data=json.loads(path.read_text(encoding='utf-8-sig'),object_pairs_hook=unique)
    subject(json.dumps(data,ensure_ascii=False))
    return data
def text(data):return json.dumps(data,ensure_ascii=False,indent=2,allow_nan=False)+'\n'
def source(folder):
    expected={f.name for f in SRC.glob('*.json')}
    check(not folder.is_symlink() and {f.name for f in folder.glob('*.json')}==expected,'Unvollständiges Paket')
    return {k:load(folder/k) for k in sorted(expected)}
def write(folder,files):
    folder.mkdir(parents=True,exist_ok=False)
    for k,v in files.items():(folder/k).write_text(text(v),encoding='utf-8')
def trial(files=None,quiet=False):
    check(DLL.exists(),'Vorher TalTests in Release bauen.')
    with tempfile.TemporaryDirectory() as tmp:
        target=Path(tmp)/'ergebnis.json'
        args=['dotnet',str(DLL),'--catalog',str(target)]
        if files is not None:
            folder=Path(tmp)/'Kandidat'
            write(folder,files)
            args.append(str(folder))
        result=subprocess.run(args,cwd=tmp,capture_output=True,encoding='utf-8',errors='replace',timeout=120)
        if result.returncode:
            raise ValueError('Kernprüfung fehlgeschlagen · '+' '.join(result.stderr.splitlines()[:2])[:500])
        if not quiet: print(result.stdout.strip())
        return load(target)
def validate(data):
    groups=data['groups']
    check(len(groups)==COUNT and len(data['stages'])==len(set(data['stages']))==10,'Schema oder Umfang')
    topics={'BP-'+s[:3] for s in (ROOT/'docs/Hofgarten/Anforderungen.psv').read_text(encoding='utf-8').splitlines() if s[:3].isdigit()}
    flat=[e for g in groups.values() for e in g['entries']]
    keys={e['id'] for e in flat}
    check(len(keys)==len(flat) and all(g['schema']==1 and g['topic'] in topics for g in groups.values()),'Thema, Schema oder eindeutige ID')
    for e in flat:
        check(e['category'] in groups and e['licence'] and set(e['links']+e['dependencies'])<=keys and
            set(e['source'].split(','))<=data['sources'].keys() and set(e['status'])<=set(data['stages']) and
            (not e['playable'] or 'Simulationslogik integriert' in e['status']) and
            ('Getestet' not in e['status'] or e['evidence']),e['id'])
    check({f'FL-{i:03}' for i in range(1,232)}<=keys and len(groups['flora']['entries'])>=222,'Pflanzenbestand')
    return flat
def source_fields(entry):
    """Match the default in OrchardSpec for legacy apple varieties only."""
    if 'orchard' in entry and 'fruit' not in entry['orchard']:
        return {**entry, 'orchard': {**entry['orchard'], 'fruit': 'apple'}}
    return entry

def documents(data,update):
    flat=validate(data)
    local=source(SRC)
    def sync(name,s):
        p=DOC/name
        if update:
            DOC.mkdir(exist_ok=True,parents=True)
            p.write_text(s,encoding='utf-8',newline='\n')
        check(p.read_text(encoding='utf-8')==s,'Abweichung '+name)
    def counts(rows):
        return [len(rows),sum(e['playable'] for e in rows),sum('Getestet' in e['status'] for e in rows),sum(set(data['stages'][1:])<=set(e['status']) for e in rows)]
    index=['# Bloom Content · Masterkataloge','','[Master-Konzept](../Weitental2/MASTER_CONCEPT.md) · [Studio](../Entwicklung/Kataloge.md#bloom-studio) · [Maschinenlesbarer Stand](Katalog.json) · [Quellen](Quellen.md)','',
        'Eine Karte bezeichnet einen Begriff, eine Sorte, eine Form oder einen Datensatz. Dieselbe Art kann in mehreren Kontexten vorkommen. Zielwerte sind langfristig. Vollprüfung verlangt alle fachlichen, technischen, gestalterischen und spielerischen Nachweise einschließlich Freigabe. Die Spalte Test zählt Karten mit zugeordneter Einzelprobe. [Spielintegration und Freigabe](../Entwicklung/Kataloge.md#status-und-herkunft) sind getrennte Bewertungen.','',
        '| Katalog | Thema | Ziel | Karten | Spielbezug | Test | Vollprüfung |','|---|---|---:|---:|---:|---:|---:|']
    by={e['id']:e for e in flat}
    reverse={i:[] for i in by}
    for e in flat:
        for i in e['links']:reverse[i].append(e['id'])
    plans={}
    for line in (DOC/'Fachrahmen.psv').read_text(encoding='utf-8').splitlines():
        if line.startswith('#'):continue
        ident,scope,accept=line.split('|')
        check(ident not in plans and scope and accept,ident)
        plans[ident]=[scope,accept]
    check(plans.keys()==data['groups'].keys(),'Fachrahmen')
    # Validate the entire source before overwriting any generated page.
    for k,g in data['groups'].items():
        raw=local[k+'.json']
        check(all(raw[a]==g[a] for a in ('id','name','topic','minimum','maximum','schema')),k)
        check(all(all(by[e['id']][a]==b for a,b in source_fields(e).items()) for e in raw['entries']),'Neu bauen · '+k)
    for k,g in data['groups'].items():
        target=f"{g['minimum']:,}–{g['maximum']:,}".replace(',','.') if g['minimum'] else 'offen'
        name=g['name']
        index.append(f"| [{name}]({k}.md) | {g['topic']} | {target} | "+' | '.join(map(str,counts(g['entries'])))+' |')
        lines=['# '+name,'',f"[Gesamtbestand](README.md) · {g['topic']} · Schema 1 · Langfristiges Ziel {target}",'']
        lines.extend(['**Ausbauziel** '+plans[k][0],'','**Abnahme** '+plans[k][1],''])
        for e in g['entries']:
            eid=e['id']
            lines.extend([f'<a id="{eid.lower()}"></a>',f"## {e['name']}",'',f"{eid} · {e['section']} · "+' · '.join(e['status']),'',e['description'].rstrip(),''])
            for spec in ['orchard','container','cooking','machine','attachment','cooling','recycling','component','implement']:
                if spec in e:
                    lines.extend([' · '.join(str(a)+' = '+str(b) for a,b in e[spec].items()),''])
            def refs(ids):
                return ' · '.join(f"[{by[i]['name']}]({by[i]['category']}.md#{i.lower()})" for i in dict.fromkeys(ids))
            if e['dependencies']:lines.extend(['**Datenbezüge** '+refs(e['dependencies']),''])
            links=list(dict.fromkeys(e['links']+reverse[eid]))
            if links:lines.extend(['**Siehe auch** '+refs(links),''])
            lines.extend(['**Belege** '+' · '.join(f"[{i}](Quellen.md#{i.replace(':','-').lower()})" for i in e['source'].split(','))+
                (' · '+e['visual'] if e['visual'] else '')+(' · '+e['evidence'] if e['evidence'] else ''),''])
        sync(k+'.md','\n'.join(lines))
    index.extend(['| **Gesamt** | | | '+' | '.join(map(str,counts(flat)))+' |','',
        'Die Tiersortierung trennt Nutzung und Wildvorkommen. Saatgut, Ware und Anbauprofil zählen getrennt. Das Spiel führt die 231 Namen des Pflanzenauftrags weiter. Sammelbezeichnungen sind keine zusätzlichen Arten. Der Hofatlas lädt bei der Suche keine 3D-Modelle.',''])
    sync('README.md','\n'.join(index));sync('Katalog.json',text(data))
    sources=['# Quellen und Nutzung','','[Kataloge](README.md) · [Status und Herkunft](../Entwicklung/Kataloge.md#status-und-herkunft)','','Externe Seiten belegen ausgewählte Merkmale oder liefern eine fachliche Orientierung. Geld, Wachstumstage und Kapazitäten sind abgestimmte Modellgrößen, keine Hersteller- oder Anbauempfehlungen. Verlinkung begründet keine Rechte an fremden Assets.','']
    for k,value in data['sources'].items():
        sources.extend([f'<a id="{k.replace(":","-").lower()}"></a>',f'**{k}** · '+('<'+value+'>' if value.startswith('https://') else value),''])
    sync('Quellen.md','\n'.join(sources))
    check({p.stem for p in DOC.glob('*.md')}==set(data['groups'])|{'README','Quellen'},'Zusätzliche oder fehlende Katalogdatei')
    print('OK Katalogabgleich ·',len(data['groups']),'Kataloge ·',*counts(flat))
def mutate(pack,op,key,values):
    check(re.fullmatch('[a-z]+[.][a-z][a-z0-9]{1,23}',key),'Format der ID')
    rows=pack[key.split('.')[0]+'.json']['entries']
    old=next((x for x in rows if x['id']==key),None)
    if op=='create':
        item=load(Path(values[0]))
        check(not old and item['id']==key,'ID fehlt oder doppelt')
        rows.append(item)
    elif op=='copy':
        check(old is not None and key.split('.')[0]==values[0].split('.')[0],'Quelle oder Kategorie')
        rows.append(dict(old,id=values[0],name=values[1]))
    else:
        check(old and values[0]!='id','Unbekannte oder nicht editierbare ID')
        path=values[0].split('.')
        for part in path[:-1]:old=old[part]
        check(path[-1] in old,'Unbekanntes Feld')
        old[path[-1]]=json.loads(values[1],object_pairs_hook=unique)
    subject(text(rows))
def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('mode',choices=['build','check','audit','export','import','create','copy','edit','compare','test'])
    parser.add_argument('values',nargs='*')
    parser.add_argument('--input',type=Path,default=SRC)
    parser.add_argument('--out',type=Path)
    a=parser.parse_args()
    if a.mode in ('build','check'):
        check(a.input==SRC,'Nur der eingebettete Stand erzeugt verbindliche Kataloge.')
        documents(trial(),a.mode=='build');return
    pack=source(a.input)
    if a.mode=='compare':
        target=source(Path(a.values[0]))
        for k in pack:sys.stdout.writelines(difflib.unified_diff(text(pack[k]).splitlines(True),text(target[k]).splitlines(True),k,k))
        return
    if a.mode=='audit':
        import copy
        apple={'orchard':{'first':7}}
        pear={'orchard':{'first':7,'fruit':'pear'}}
        check(source_fields(apple)=={'orchard':{'first':7,'fruit':'apple'}} and
              'fruit' not in apple['orchard'] and source_fields(pear)==pear and
              source_fields(apple)!=pear,'Standardfrucht verändert die Ausgangsdaten')
        baseline=text(pack)
        for key,path,s in [('sort.cox','orchard.price','0.005'),('sort.cox','links','["ware.unknown","saat.jungapfel","FL-004"]'),
            ('motor.e32','machine.capacity','0'),('pack.klein','container.ml','-1'),('rezept.apfelmus','cooking.preferred','"sort.fehlt"'),
            ('wild.wurm','source','"keinbeleg"'),('mittel.stab','name','"Schweineprodukt"'),('motor.a24','machine.hitch','"?"')]:
            copy1=copy.deepcopy(pack)
            try:
                mutate(copy1,'edit',key,[path,s]);trial(copy1,True)
            except ValueError:print('OK abgelehnt ·',key,path)
            else:raise ValueError('Ungültiger Import angenommen · '+key)
        mutate(pack,'copy','sort.grieve',['sort.probe','Temporäre Testvariante'])
        mutate(pack,'edit','sort.probe',['orchard.price','12.75'])
        cards=validate(trial(pack))
        check(any(e['id']=='sort.probe' and e['orchard']['price']==12.75 for e in cards) and text(source(a.input))==baseline,'Isolation')
        print('OK isolierte Kopie · 12,75 EUR · Quelle unverändert');return
    if a.mode in ('edit','copy','create'):
        check(len(a.values)==(2 if a.mode=='create' else 3),'Fehlende Parameter')
        mutate(pack,a.mode,a.values[0],a.values[1:])
    validate(trial(pack))
    if a.mode=='test':return
    check(a.out and not a.out.exists(),'Neuen Zielordner mit --out angeben')
    write(a.out,pack)
    print('OK geprüfter Entwurf ·',a.out)
if __name__=='__main__':
    try:main()
    except (ValueError,TypeError,KeyError,IndexError,OSError) as exc:sys.exit(str(exc))
