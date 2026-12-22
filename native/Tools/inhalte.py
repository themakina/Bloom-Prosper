"""Bloom Studio für Bloom Content. Kandidaten verändern nie eingebettete Spieldaten."""  # ↳ Ergänzt den aktuellen Ausdruck um """Bloom Studio für Bloom Content.…
import argparse, difflib, json, re, subprocess, sys, tempfile  # ↳ Bindet argparse, difflib, json, re, subprocess, sys… ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from archivschutz import subject  # ↳ Bindet archivschutz import subject ein.

ROOT=Path(__file__).resolve().parents[2]  # ↳ Setzt ROOT auf Path(__file__).resolve().parents[2…
SRC=ROOT/'native/TalCore/Inhalte'  # ↳ Setzt SRC auf ROOT/'native/TalCore/Inhalte'
DLL=ROOT/'native/TalTests/bin/Release/net11.0/Tal.Tests.dll'  # ↳ Setzt DLL auf ROOT/'native/TalTests/bin/Release/…
DOC=ROOT/'docs/BloomContent'  # ↳ Setzt DOC auf ROOT/'docs/BloomContent'
COUNT=32  # ↳ Setzt COUNT auf 32

def check(ok,note):  # ↳ Definiert die Funktion check
    if not ok: raise ValueError(note)  # ↳ Prüft die Bedingung not ok: raise ValueError(note)
def unique(items):  # ↳ Definiert die Funktion unique
    result={}  # ↳ Setzt result auf {}
    for k,v in items:  # ↳ Steuert die Schleife mit k,v in items
        check(k not in result,'Doppeltes Feld '+k)  # ↳ Prüft die Voraussetzung k not in result,'Doppeltes Feld '+k)
        result[k]=v  # ↳ Setzt result[k] auf v
    return result  # ↳ Liefert result
def load(path):  # ↳ Definiert die Funktion load
    check(not path.is_symlink() and path.is_file() and 0<path.stat().st_size<32000000,str(path))  # ↳ Prüft die Voraussetzung not path.is_symlink() and path.is_file() and…
    data=json.loads(path.read_text(encoding='utf-8-sig'),object_pairs_hook=unique)  # ↳ Setzt data auf json.loads(path.read_text(encoding…
    subject(json.dumps(data,ensure_ascii=False))  # ↳ Ruft subject auf.
    return data  # ↳ Liefert data
def text(data):return json.dumps(data,ensure_ascii=False,indent=2,allow_nan=False)+'\n'  # ↳ Definiert die Funktion text
def source(folder):  # ↳ Definiert die Funktion source
    expected={f.name for f in SRC.glob('*.json')}  # ↳ Setzt expected auf {f.name for f in…
    check(not folder.is_symlink() and {f.name for f in folder.glob('*.json')}==expected,'Unvollständiges Paket')  # ↳ Prüft die Voraussetzung not folder.is_symlink() and {f.name for f in…
    return {k:load(folder/k) for k in sorted(expected)}  # ↳ Liefert {k:load(folder/k) for k in sorted(expected)}
def write(folder,files):  # ↳ Definiert die Funktion write
    folder.mkdir(parents=True,exist_ok=False)  # ↳ Ruft folder.mkdir auf.
    for k,v in files.items():(folder/k).write_text(text(v),encoding='utf-8')  # ↳ Steuert die Schleife mit k,v in…
def trial(files=None,quiet=False):  # ↳ Definiert die Funktion trial
    check(DLL.exists(),'Vorher TalTests in Release bauen.')  # ↳ Prüft die Voraussetzung DLL.exists(),'Vorher TalTests in Release…
    with tempfile.TemporaryDirectory() as tmp:  # ↳ Begrenzt die Lebensdauer von tempfile.TemporaryDirectory() as tmp
        target=Path(tmp)/'ergebnis.json'  # ↳ Setzt target auf Path(tmp)/'ergebnis.json'
        args=['dotnet',str(DLL),'--catalog',str(target)]  # ↳ Setzt args auf ['dotnet',str(DLL),'--catalog',str…
        if files is not None:  # ↳ Prüft die Bedingung files is not None
            folder=Path(tmp)/'Kandidat'  # ↳ Setzt folder auf Path(tmp)/'Kandidat'
            write(folder,files)  # ↳ Ruft write auf.
            args.append(str(folder))  # ↳ Ruft args.append auf.
        result=subprocess.run(args,cwd=tmp,capture_output=True,encoding='utf-8',errors='replace',timeout=120)  # ↳ Setzt result auf subprocess.run(args,cwd=tmp,captur…
        if result.returncode:  # ↳ Prüft die Bedingung result.returncode
            raise ValueError('Kernprüfung fehlgeschlagen · '+' '.join(result.stderr.splitlines()[:2])[:500])  # ↳ Bricht mit ValueError('Kernprüfung fehlgeschlagen · '+'… ab.
        if not quiet: print(result.stdout.strip())  # ↳ Prüft die Bedingung not quiet: print(result.stdout.strip())
        return load(target)  # ↳ Liefert load(target)
def validate(data):  # ↳ Definiert die Funktion validate
    groups=data['groups']  # ↳ Setzt groups auf data['groups']
    check(len(groups)==COUNT and len(data['stages'])==len(set(data['stages']))==10,'Schema oder Umfang')  # ↳ Prüft die Voraussetzung len(groups)==COUNT and…
    topics={'BP-'+s[:3] for s in (ROOT/'docs/Hofgarten/Anforderungen.psv').read_text(encoding='utf-8').splitlines() if s[:3].isdigit()}  # ↳ Setzt topics auf {'BP-'+s[:3] for s in…
    flat=[e for g in groups.values() for e in g['entries']]  # ↳ Setzt flat auf [e for g in groups.values() for e…
    keys={e['id'] for e in flat}  # ↳ Setzt keys auf {e['id'] for e in flat}
    check(len(keys)==len(flat) and all(g['schema']==1 and g['topic'] in topics for g in groups.values()),'Thema, Schema oder eindeutige ID')  # ↳ Prüft die Voraussetzung len(keys)==len(flat) and all(g['schema']==1 and…
    for e in flat:  # ↳ Steuert die Schleife mit e in flat
        check(e['category'] in groups and e['licence'] and set(e['links']+e['dependencies'])<=keys and  # ↳ Prüft die Voraussetzung e['category'] in groups and e['licence'] and…
            set(e['source'].split(','))<=data['sources'].keys() and set(e['status'])<=set(data['stages']) and  # ↳ Ruft set auf.
            (not e['playable'] or 'Simulationslogik integriert' in e['status']) and  # ↳ Ergänzt validate um (not e['playable'] or…
            ('Getestet' not in e['status'] or e['evidence']),e['id'])  # ↳ Ergänzt validate um ('Getestet' not in e['status'] or…
    check({f'FL-{i:03}' for i in range(1,232)}<=keys and len(groups['flora']['entries'])>=222,'Pflanzenbestand')  # ↳ Prüft die Voraussetzung {f'FL-{i:03}' for i in range(1,232)}<=keys and…
    return flat  # ↳ Liefert flat
def source_fields(entry):  # ↳ Definiert die Funktion source_fields
    """Match the default in OrchardSpec for legacy apple varieties only."""  # ↳ Ergänzt source_fields um """Match the default in OrchardSpec…
    if 'orchard' in entry and 'fruit' not in entry['orchard']:  # ↳ Prüft die Bedingung 'orchard' in entry and 'fruit' not in…
        return {**entry, 'orchard': {**entry['orchard'], 'fruit': 'apple'}}  # ↳ Liefert {**entry, 'orchard': {**entry['orchard']…
    return entry  # ↳ Liefert entry

def documents(data,update):  # ↳ Definiert die Funktion documents
    flat=validate(data)  # ↳ Setzt flat auf validate(data)
    local=source(SRC)  # ↳ Setzt local auf source(SRC)
    def sync(name,s):  # ↳ Definiert die Funktion sync
        p=DOC/name  # ↳ Setzt p auf DOC/name
        if update:  # ↳ Prüft die Bedingung update
            DOC.mkdir(exist_ok=True,parents=True)  # ↳ Ruft DOC.mkdir auf.
            p.write_text(s,encoding='utf-8',newline='\n')  # ↳ Ruft p.write_text auf.
        check(p.read_text(encoding='utf-8')==s,'Abweichung '+name)  # ↳ Prüft die Voraussetzung p.read_text(encoding='utf-8')==s,'Abweichung…
    def counts(rows):  # ↳ Definiert die Funktion counts
        return [len(rows),sum(e['playable'] for e in rows),sum('Getestet' in e['status'] for e in rows),sum(set(data['stages'][1:])<=set(e['status']) for e in rows)]  # ↳ Liefert [len(rows),sum(e['playable'] for e in…
    index=['# Bloom Content · Masterkataloge','','[Master-Konzept](../Weitental2/MASTER_CONCEPT.md) · [Studio](../Entwicklung/Kataloge.md#bloom-studio) · [Maschinenlesbarer Stand](Katalog.json) · [Quellen](Quellen.md)','',  # ↳ Setzt index auf ['# Bloom Content ·…
        'Eine Karte bezeichnet einen Begriff, eine Sorte, eine Form oder einen Datensatz. Dieselbe Art kann in mehreren Kontexten vorkommen. Zielwerte sind langfristig. Vollprüfung verlangt alle fachlichen, technischen, gestalterischen und spielerischen Nachweise einschließlich Freigabe. Die Spalte Test zählt Karten mit zugeordneter Einzelprobe. [Spielintegration und Freigabe](../Entwicklung/Kataloge.md#status-und-herkunft) sind getrennte Bewertungen.','',  # ↳ Ergänzt counts um 'Eine Karte bezeichnet einen…
        '| Katalog | Thema | Ziel | Karten | Spielbezug | Test | Vollprüfung |','|---|---|---:|---:|---:|---:|---:|']  # ↳ Ergänzt counts um '| Katalog | Thema | Ziel | Karten…
    by={e['id']:e for e in flat}  # ↳ Setzt by auf {e['id']:e for e in flat}
    reverse={i:[] for i in by}  # ↳ Setzt reverse auf {i:[] for i in by}
    for e in flat:  # ↳ Steuert die Schleife mit e in flat
        for i in e['links']:reverse[i].append(e['id'])  # ↳ Steuert die Schleife mit i in e['links']:reverse[i].append(e['id'])
    plans={}  # ↳ Setzt plans auf {}
    for line in (DOC/'Fachrahmen.psv').read_text(encoding='utf-8').splitlines():  # ↳ Steuert die Schleife mit line in…
        if line.startswith('#'):continue  # ↳ Prüft die Bedingung line.startswith('#'):continue
        ident,scope,accept=line.split('|')  # ↳ Ergänzt counts um ident,scope,accept=line.split('|')
        check(ident not in plans and scope and accept,ident)  # ↳ Prüft die Voraussetzung ident not in plans and scope and accept,ident)
        plans[ident]=[scope,accept]  # ↳ Setzt plans[ident] auf [scope,accept]
    check(plans.keys()==data['groups'].keys(),'Fachrahmen')  # ↳ Prüft die Voraussetzung plans.keys()==data['groups'].keys(),'Fachrahmen'…
    # Validate the entire source before overwriting any generated page.
    for k,g in data['groups'].items():  # ↳ Steuert die Schleife mit k,g in data['groups'].items()
        raw=local[k+'.json']  # ↳ Setzt raw auf local[k+'.json']
        check(all(raw[a]==g[a] for a in ('id','name','topic','minimum','maximum','schema')),k)  # ↳ Prüft die Voraussetzung all(raw[a]==g[a] for a in…
        check(all(all(by[e['id']][a]==b for a,b in source_fields(e).items()) for e in raw['entries']),'Neu bauen · '+k)  # ↳ Prüft die Voraussetzung all(all(by[e['id']][a]==b for a,b in…
    for k,g in data['groups'].items():  # ↳ Steuert die Schleife mit k,g in data['groups'].items()
        target=f"{g['minimum']:,}–{g['maximum']:,}".replace(',','.') if g['minimum'] else 'offen'  # ↳ Setzt target auf f"{g['minimum']:,}–{g['maximum']:…
        name=g['name']  # ↳ Setzt name auf g['name']
        index.append(f"| [{name}]({k}.md) | {g['topic']} | {target} | "+' | '.join(map(str,counts(g['entries'])))+' |')  # ↳ Ruft index.append auf.
        lines=['# '+name,'',f"[Gesamtbestand](README.md) · {g['topic']} · Schema 1 · Langfristiges Ziel {target}",'']  # ↳ Setzt lines auf ['#…
        lines.extend(['**Ausbauziel** '+plans[k][0],'','**Abnahme** '+plans[k][1],''])  # ↳ Ruft lines.extend auf.
        for e in g['entries']:  # ↳ Steuert die Schleife mit e in g['entries']
            eid=e['id']  # ↳ Setzt eid auf e['id']
            lines.extend([f'<a id="{eid.lower()}"></a>',f"## {e['name']}",'',f"{eid} · {e['section']} · "+' · '.join(e['status']),'',e['description'].rstrip(),''])  # ↳ Ruft lines.extend auf.
            for spec in ['orchard','container','cooking','machine','attachment','cooling','recycling','component','implement','sieve','worms','seed']:  # ↳ Zeigt jedes Spielprofil der Karte, auch Sieb, Wurmkiste und die Erbanlagen der Handelssorten (BP-036.04).
                if spec in e:  # ↳ Prüft die Bedingung spec in e
                    lines.extend([' · '.join(str(a)+' = '+str(b) for a,b in e[spec].items()),''])  # ↳ Ruft lines.extend auf.
            def refs(ids):  # ↳ Definiert die Funktion refs
                return ' · '.join(f"[{by[i]['name']}]({by[i]['category']}.md#{i.lower()})" for i in dict.fromkeys(ids))  # ↳ Liefert ' ·…
            if e['dependencies']:lines.extend(['**Datenbezüge** '+refs(e['dependencies']),''])  # ↳ Prüft die Bedingung e['dependencies']:lines.extend(['**Datenbezüge**…
            links=list(dict.fromkeys(e['links']+reverse[eid]))  # ↳ Setzt links auf list(dict.fromkeys(e['links']+reve…
            if links:lines.extend(['**Siehe auch** '+refs(links),''])  # ↳ Prüft die Bedingung links:lines.extend(['**Siehe auch**…
            lines.extend(['**Belege** '+' · '.join(f"[{i}](Quellen.md#{i.replace(':','-').lower()})" for i in e['source'].split(','))+  # ↳ Ruft lines.extend auf.
                (' · '+e['visual'] if e['visual'] else '')+(' · '+e['evidence'] if e['evidence'] else ''),''])  # ↳ Ergänzt refs um (' · '+e['visual'] if e['visual']…
        sync(k+'.md','\n'.join(lines))  # ↳ Ruft sync auf.
    index.extend(['| **Gesamt** | | | '+' | '.join(map(str,counts(flat)))+' |','',  # ↳ Ruft index.extend auf.
        'Die Tiersortierung trennt Nutzung und Wildvorkommen. Saatgut, Ware und Anbauprofil zählen getrennt. Das Spiel führt die 231 Namen des Pflanzenauftrags weiter. Sammelbezeichnungen sind keine zusätzlichen Arten. Der Hofatlas lädt bei der Suche keine 3D-Modelle.',''])  # ↳ Ergänzt refs um 'Die Tiersortierung trennt Nutzung…
    sync('README.md','\n'.join(index));sync('Katalog.json',text(data))  # ↳ Ruft sync auf.
    sources=['# Quellen und Nutzung','','[Kataloge](README.md) · [Status und Herkunft](../Entwicklung/Kataloge.md#status-und-herkunft)','','Externe Seiten belegen ausgewählte Merkmale oder liefern eine fachliche Orientierung. Geld, Wachstumstage und Kapazitäten sind abgestimmte Modellgrößen, keine Hersteller- oder Anbauempfehlungen. Verlinkung begründet keine Rechte an fremden Assets.','']  # ↳ Setzt sources auf ['# Quellen und…
    for k,value in data['sources'].items():  # ↳ Steuert die Schleife mit k,value in data['sources'].items()
        sources.extend([f'<a id="{k.replace(":","-").lower()}"></a>',f'**{k}** · '+('<'+value+'>' if value.startswith('https://') else value),''])  # ↳ Ruft sources.extend auf.
    sync('Quellen.md','\n'.join(sources))  # ↳ Ruft sync auf.
    check({p.stem for p in DOC.glob('*.md')}==set(data['groups'])|{'README','Quellen'},'Zusätzliche oder fehlende Katalogdatei')  # ↳ Prüft die Voraussetzung {p.stem for p in…
    print('OK Katalogabgleich ·',len(data['groups']),'Kataloge ·',*counts(flat))  # ↳ Gibt 'OK Katalogabgleich… aus.
def mutate(pack,op,key,values):  # ↳ Definiert die Funktion mutate
    check(re.fullmatch('[a-z]+[.][a-z][a-z0-9]{1,23}',key),'Format der ID')  # ↳ Prüft die Voraussetzung re.fullmatch('[a-z]+[.][a-z][a-z0-9]{1,23}',key)…
    rows=pack[key.split('.')[0]+'.json']['entries']  # ↳ Setzt rows auf pack[key.split('.')[0]+'.json']['e…
    old=next((x for x in rows if x['id']==key),None)  # ↳ Setzt old auf next((x for x in rows if…
    if op=='create':  # ↳ Prüft die Bedingung op=='create'
        item=load(Path(values[0]))  # ↳ Setzt item auf load(Path(values[0]))
        check(not old and item['id']==key,'ID fehlt oder doppelt')  # ↳ Prüft die Voraussetzung not old and item['id']==key,'ID fehlt oder…
        rows.append(item)  # ↳ Ruft rows.append auf.
    elif op=='copy':  # ↳ Prüft die Bedingung op=='copy'
        check(old is not None and key.split('.')[0]==values[0].split('.')[0],'Quelle oder Kategorie')  # ↳ Prüft die Voraussetzung old is not None and…
        rows.append(dict(old,id=values[0],name=values[1]))  # ↳ Ruft rows.append auf.
    else:  # ↳ Verarbeitet den übrigen Fall.
        check(old and values[0]!='id','Unbekannte oder nicht editierbare ID')  # ↳ Prüft die Voraussetzung old and values[0]!='id','Unbekannte oder nicht…
        path=values[0].split('.')  # ↳ Setzt path auf values[0].split('.')
        for part in path[:-1]:old=old[part]  # ↳ Steuert die Schleife mit part in path[:-1]:old=old[part]
        check(path[-1] in old,'Unbekanntes Feld')  # ↳ Prüft die Voraussetzung path[-1] in old,'Unbekanntes Feld')
        old[path[-1]]=json.loads(values[1],object_pairs_hook=unique)  # ↳ Ergänzt mutate um old[path[-1]]=json.loads(values[1],o…
    subject(text(rows))  # ↳ Ruft subject auf.
def cooling_cards(pack):  # ↳ Die beiden bisherigen Karten müssen unter ihren eindeutigen IDs in Schema 1 vorliegen.
    def card(group,key):  # ↳ Fehlende und doppelte Karten verhindern jede Ergänzung.
        g=pack[group+'.json']  # ↳ Die Paketprüfung verlangt bereits die vollständige Dateiliste.
        check(g['schema']==1 and g['id']==group,'Kataloggruppe prüfen · '+group)  # ↳ Nur die bekannte Gruppenzuordnung verwenden.
        hits=[e for e in g['entries'] if e['id']==key]  # ↳ Die Reihenfolge der redaktionellen Einträge spielt keine Rolle.
        check(len(hits)==1,'Eindeutige Karte erforderlich · '+key)  # ↳ Eine unklare Zuordnung darf keine fremde Karte ändern.
        return hits[0]  # ↳ Gibt die geprüfte Karte im übergebenen Paket zurück.
    card('netz','netz.akku')  # ↳ Das Ziel der beiden Verweise muss bereits im Altbestand liegen.
    return card('modul','modul.kalt'),card('netz','netz.pv')  # ↳ Nur diese zwei Karten erhalten neue Felder oder Verweise.

def upgrade_cooling(pack):  # ↳ Nur ein ausdrücklich gewählter Import darf ein altes Studio-Profil ergänzen.
    cold,pv=cooling_cards(pack)  # ↳ Prüft die betroffenen Karten vor jeder Änderung.
    profile=cold['cooling']  # ↳ Alle sieben ursprünglichen Werte bleiben erhalten.
    check(isinstance(profile,dict) and set(profile)=={'price','slots','solar','tariff','idle','load','peak'},  # ↳ Auch ein vorhandenes Nullfeld oder ein halbes Speicherprofil sperrt die Übernahme.
          'Das Kühlprofil muss genau die sieben bisherigen Felder enthalten.')  # ↳ Vollständige neue Profile brauchen keinen Sonderimport.
    for entry in (cold,pv):  # ↳ Bei einem vorhandenen Verweis ist der Stand nicht eindeutig alt.
        links=entry['links']  # ↳ Auch beim alten Solarmodul war mindestens ein eigener Verweis Pflicht.
        check(isinstance(links,list) and links and 'netz.akku' not in links,'Alte Verweise prüfen · '+entry['id'])  # ↳ Keine fehlende Verweisliste durch den neuen Link heilen.
    defaults=cooling_cards(source(SRC))[0]['cooling']  # ↳ Preis und Kapazität stammen gemeinsam aus dem aktuellen Kühlprofil.
    profile.update(battery=defaults['battery'],capacity=defaults['capacity'])  # ↳ Ergänzt ausschließlich beide fehlenden Werte im eingelesenen Arbeitsstand.
    for entry in (cold,pv):entry['links'].append('netz.akku')  # ↳ Die bisherigen Querverweise bleiben in ihrer Reihenfolge erhalten.

def audit_cooling(pack):  # ↳ Prüft alte Entwürfe getrennt vom Import aktueller Daten.
    import copy  # ↳ Die Teständerungen betreffen nur Kopien der Eingabe.
    legacy=copy.deepcopy(pack)  # ↳ Ein eigener Tarif und Kartentext machen ein Überschreiben erkennbar.
    cold,pv=cooling_cards(legacy)  # ↳ Stellt die vorherige Feld- und Verweisstruktur nach.
    cold['cooling']['tariff']=0.43  # ↳ Der bisherige eigene Tarif soll den Import unverändert überstehen.
    pv['description']='Solardach auf dem eigenen Geräteschuppen.'  # ↳ Auch eigene Texte dürfen nicht durch die mitgelieferte Karte ersetzt werden.
    for key in ('battery','capacity'):del cold['cooling'][key]  # ↳ Im alten Schema fehlen die beiden Speicherwerte.
    for card in (cold,pv):card['links'].remove('netz.akku')  # ↳ Entfernt nur die neuen Verweise.
    try:trial(legacy,True)  # ↳ Der normale Prüflauf bleibt streng, auch wenn alle vier Ergänzungen fehlen.
    except ValueError:pass  # ↳ Der unveränderte alte Stand ist kein zulässiges neues Profil.
    else:raise ValueError('Altes Kühlprofil ohne bewussten Import angenommen')  # ↳ Nur die Importgrenze darf die Lücke schließen.
    for mask in range(1,16):  # ↳ Alle vierzehn Teilstände und das vollständige neue Profil verweigern den Sonderimport.
        part={k:copy.deepcopy(legacy[k]) for k in ('modul.json','netz.json')}  # ↳ Nur die beiden geprüften Gruppen sind für die Feldauswahl nötig.
        unit,roof=cooling_cards(part)  # ↳ Gültige Teilwerte dürfen ebenfalls nicht überschrieben werden.
        if mask&1:unit['cooling']['battery']=12.34  # ↳ Ein schon gesetzter Preis ist keine Vorgabe für die fehlende Kapazität.
        if mask&2:unit['cooling']['capacity']=1.23  # ↳ Ein vorhandener Speicherinhalt schließt das alte Profil aus.
        if mask&4:unit['links'].append('netz.akku')  # ↳ Prüft den ersten Kartenbezug unabhängig vom zweiten.
        if mask&8:roof['links'].append('netz.akku')  # ↳ Auch das Solardach kann bereits umgestellt worden sein.
        before=text(part)  # ↳ Eine Ablehnung darf keine Teiländerung hinterlassen.
        try:upgrade_cooling(part)  # ↳ Prüft dieselbe Importgrenze wie beim eingelesenen Arbeitsordner.
        except ValueError:check(text(part)==before,'Teilprofil verändert')  # ↳ Auch eigene numerische Werte bleiben unberührt.
        else:raise ValueError('Kein Altprofil · Kombination '+str(mask))  # ↳ Die vier Ergänzungen müssen gemeinsam fehlen.
    before=text(legacy)  # ↳ Nach Entfernen der Ergänzungen muss die vollständige Eingabe wiederherstellbar sein.
    upgrade_cooling(legacy)  # ↳ Wendet die vier erlaubten Ergänzungen an.
    validate(trial(legacy,True))  # ↳ Der reguläre isolierte Kern prüft alle Gruppen und die neuen Daten.
    defaults=cooling_cards(source(SRC))[0]['cooling']  # ↳ Verwendet den Stand der mitgelieferten Kühltechnik.
    for key in ('battery','capacity'):check(cold['cooling'].pop(key)==defaults[key],key)  # ↳ Gegenprobe für beide eingefügten Zahlen.
    for card in (cold,pv):check(card['links'].pop()=='netz.akku',card['id'])  # ↳ Beide neuen Links stehen hinter den bisherigen.
    check(text(legacy)==before,'Eigene Katalogwerte beim Import verändert')  # ↳ Der Vergleich erfasst alle übrigen Daten einschließlich eigener Texte.
    print('OK AKKUIMPORT · Altprofil, eigener Tarif und Text, 14 Teilstände und vollständiges Profil')  # ↳ Der Marker gehört zum Studio und belegt keine Änderung am Spielstand.

def main():  # ↳ Definiert die Funktion main
    parser=argparse.ArgumentParser(description=__doc__)  # ↳ Setzt parser auf argparse.ArgumentParser(descriptio…
    parser.add_argument('mode',choices=['build','check','audit','export','import','create','copy','edit','compare','test'])  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('values',nargs='*')  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--input',type=Path,default=SRC)  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--out',type=Path)  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--altkuehlung',action='store_true',help='Bei import das vollständige alte Kühlprofil um Speicherwerte und beide Verweise ergänzen.')  # ↳ Ohne diesen Schalter bleibt der Import unverändert streng.
    a=parser.parse_args()  # ↳ Setzt a auf parser.parse_args()
    if a.altkuehlung:  # ↳ Der Sonderweg ist nur für eine eigene Arbeitskopie und einen neuen Ausgabeordner bestimmt.
        check(a.mode=='import' and a.input.resolve()!=SRC.resolve() and a.out and not a.out.exists(),  # ↳ Keine Vorschau oder Prüfung darf still Daten ergänzen.
              'Nur import --altkuehlung mit eigenem --input und neuem --out verwenden.')  # ↳ Die eingebetteten Daten bleiben vollständig ausgeschlossen.
    if a.mode in ('build','check'):  # ↳ Prüft die Bedingung a.mode in ('build','check')
        check(a.input==SRC,'Nur der eingebettete Stand erzeugt verbindliche Kataloge.')  # ↳ Prüft die Voraussetzung a.input==SRC,'Nur der eingebettete Stand…
        documents(trial(),a.mode=='build')  # ↳ Prüft zuerst alle Kataloge gegen den eingebetteten Spielstand.
        flags=[] if a.mode=='build' else ['--check']  # ↳ Im Prüfmodus darf auch die Tabelle unverändert bleiben.
        subprocess.run(['dotnet',str(DLL),'--ressourcen',*flags],cwd=ROOT,check=True)  # ↳ Erzeugt oder vergleicht dieselben Einträge wie im Hofatlas.
        return  # ↳ Beendet den Vergleich ohne Import oder Bearbeitung.
    pack=source(a.input)  # ↳ Setzt pack auf source(a.input)
    if a.altkuehlung:upgrade_cooling(pack)  # ↳ Erst nach der regulären Paketprüfung und vor dem unveränderten Kerntest ergänzen.
    if a.mode=='compare':  # ↳ Prüft die Bedingung a.mode=='compare'
        target=source(Path(a.values[0]))  # ↳ Setzt target auf source(Path(a.values[0]))
        for k in pack:sys.stdout.writelines(difflib.unified_diff(text(pack[k]).splitlines(True),text(target[k]).splitlines(True),k,k))  # ↳ Steuert die Schleife mit k in…
        return  # ↳ Beendet den Aufruf.
    if a.mode=='audit':  # ↳ Prüft die Bedingung a.mode=='audit'
        import copy  # ↳ Bindet copy ein.
        apple={'orchard':{'first':7}}  # ↳ Setzt apple auf {'orchard':{'first':7}}
        pear={'orchard':{'first':7,'fruit':'pear'}}  # ↳ Setzt pear auf {'orchard':{'first':7,'fruit':'pea…
        check(source_fields(apple)=={'orchard':{'first':7,'fruit':'apple'}} and  # ↳ Prüft die Voraussetzung source_fields(apple)=={'orchard':{'first':7,'fru…
              'fruit' not in apple['orchard'] and source_fields(pear)==pear and  # ↳ Ergänzt main um 'fruit' not in apple['orchard'] and…
              source_fields(apple)!=pear,'Standardfrucht verändert die Ausgangsdaten')  # ↳ Ruft source_fields auf.
        audit_cooling(pack)  # ↳ Prüft den einmaligen Altimport im selben isolierten Studio-Ablauf.
        baseline=text(pack)  # ↳ Setzt baseline auf text(pack)
        for key,path,s in [('sort.cox','orchard.price','0.005'),('sort.cox','links','["ware.unknown","saat.jungapfel","FL-004"]'),  # ↳ Steuert die Schleife mit key,path,s in…
            ('motor.e32','machine.capacity','0'),('pack.klein','container.ml','-1'),('rezept.apfelmus','cooking.preferred','"sort.fehlt"'),  # ↳ Ergänzt main um ('motor.e32','machine.capacity','0')…
            ('wild.wurm','source','"keinbeleg"'),('mittel.stab','name','"Schweineprodukt"'),('motor.a24','machine.hitch','"?"')]:  # ↳ Ergänzt main um ('wild.wurm','source','"keinbeleg"')…
            copy1=copy.deepcopy(pack)  # ↳ Setzt copy1 auf copy.deepcopy(pack)
            try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
                mutate(copy1,'edit',key,[path,s]);trial(copy1,True)  # ↳ Ruft mutate auf.
            except ValueError:print('OK abgelehnt ·',key,path)  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
            else:raise ValueError('Ungültiger Import angenommen · '+key)  # ↳ Verarbeitet den übrigen Fall.
        mutate(pack,'copy','sort.grieve',['sort.probe','Temporäre Testvariante'])  # ↳ Ruft mutate auf.
        mutate(pack,'edit','sort.probe',['orchard.price','12.75'])  # ↳ Ruft mutate auf.
        cards=validate(trial(pack))  # ↳ Setzt cards auf validate(trial(pack))
        check(any(e['id']=='sort.probe' and e['orchard']['price']==12.75 for e in cards) and text(source(a.input))==baseline,'Isolation')  # ↳ Prüft die Voraussetzung any(e['id']=='sort.probe' and…
        print('OK isolierte Kopie · 12,75 EUR · Quelle unverändert');return  # ↳ Gibt 'OK isolierte Kopie · 12,75 EUR · Quelle… aus.
    if a.mode in ('edit','copy','create'):  # ↳ Prüft die Bedingung a.mode in ('edit','copy','create')
        check(len(a.values)==(2 if a.mode=='create' else 3),'Fehlende Parameter')  # ↳ Prüft die Voraussetzung len(a.values)==(2 if a.mode=='create' else…
        mutate(pack,a.mode,a.values[0],a.values[1:])  # ↳ Ruft mutate auf.
    validate(trial(pack))  # ↳ Ruft validate auf.
    if a.mode=='test':return  # ↳ Prüft die Bedingung a.mode=='test':return
    check(a.out and not a.out.exists(),'Neuen Zielordner mit --out angeben')  # ↳ Prüft die Voraussetzung a.out and not a.out.exists(),'Neuen Zielordner…
    write(a.out,pack)  # ↳ Ruft write auf.
    if a.altkuehlung:print('Ergänzt · modul.kalt mit battery und capacity sowie Verweise auf netz.akku in modul.kalt und netz.pv')  # ↳ Nur nach erfolgreich geprüftem und geschriebenem Import bestätigen.
    print('OK geprüfter Entwurf ·',a.out)  # ↳ Gibt 'OK geprüfter Entwurf ·',a.out aus.
if __name__=='__main__':  # ↳ Prüft die Bedingung __name__=='__main__'
    try:main()  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
    except (ValueError,TypeError,KeyError,IndexError,OSError) as exc:sys.exit(str(exc))  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
