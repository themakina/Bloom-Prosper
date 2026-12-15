"""Aktuelle Arbeitssicht neben dem bytegenau erhaltenen 0.2.0-Register."""
from collections import Counter, defaultdict
from pathlib import Path
import hashlib, json, re, zuordnung

HISTORIC = 'FEATURE_REGISTRY-0.2.0.md'
REG = 'docs/Hofgarten/'
REPORT = 'docs/Weitental2/Tests23/'
VERSION = '0.2.0.23'
STATUS = dict(S='Spielbarer Umfang', T='Teilumfang', G='Geplant', H='Altstand', R='Vorgabe', X='Ersetzt')
LOG = {'Szenario':'Schaugarten','Spiel': 'Spielablauf-Linux', 'Kern':'Build-und-Spieltests', 'Alt':'Bloom-Core',
       'Bild':'Grafik-Linux', 'Register':'Register', 'Paket':'Windows-Archiv'}
EVIDENCE = {'Szenario':'Linux-Client mit Tageswechsel','Spiel':'Ablauf unter Linux','Kern':'Kernlauf unter Linux','Alt':'Früherer Kern unter Linux',
            'Bild':'3D-Ansicht im Linux-Client','Register':'Registertest','Paket':'Archivprüfung unter Linux',
            'Code':'Quellstelle, gesonderter Test offen'}
ROOT = Path(__file__).resolve().parents[2]

def require(ok, message):
    if not ok:
        raise ValueError(message)

def normal(text):
    return re.sub(r'[^\w]+',' ',text.casefold()).strip()

def source_data(root):
    data=(root/HISTORIC).read_text(encoding='utf-8')
    require(hashlib.sha256(data.encode()).hexdigest()=='bdf8ec8777e2ac6257ca1aa2da06a085aca4285227aca617f2df89d37188f2b3',
            'Historischer Stand geändert')
    items={}
    by_text=defaultdict(list)
    for line in data.splitlines():
        if not re.match(r'^\| [EG]\d{2}-\d{4} \|',line):
            continue
        key,text,state,module,dependency,check=line[2:-2].split(' | ')
        code=key[0]+str(int(key[-4:]))
        require(code not in items and text, 'Doppelte oder leere Quelle '+key)
        items[code]=dict(id=key,title=text,old=state,part=module,dependency=dependency,test=check,ref='',note='')
        by_text[normal(text)].append(code)
    require(Counter(code[0] for code in items)=={'G':992,'E':1234},'Quellumfang')
    return items,{refs[0]:refs for refs in by_text.values() if len({items[c]['old'] for c in refs})>1}

def rows(text):
    for line in text.splitlines():
        if line.strip() and not line.startswith('#'):
            yield line.split('|')

def proof_map(root, text, strict=False):
    result={}
    for code,src,test,kind,marker in rows(text):
        require(code and code not in result and kind in EVIDENCE,'Ungültiger Beleg '+code)
        require(bool(src) and ((test!='' and marker!='') if kind!='Code' else (not test and not marker)),'Belegart '+code)
        record=dict(src='native/'+src,check='native/'+test if test else '',type=kind,proof=EVIDENCE[kind],log='',line='')
        for path in [record['src'],record['check']]:
            if path:
                require((root/path).is_file() and (root/path).resolve().is_relative_to(root.resolve()),'Quellpfad '+path)
        if kind!='Code':
            rel=REPORT+LOG[kind]+'.txt'
            path=root/rel
            lines=path.read_text(encoding='utf-8').splitlines() if path.exists() else []
            hits=[line for line in lines if line.startswith(marker)]
            if hits:
                require(len(hits)==1 and not any(line.startswith(('ERROR','FEHLER','Unhandled exception')) for line in lines),'Unklarer Test '+code)
                record.update(log=rel,line=hits[0])
            else:
                require(not strict,'Testnachweis fehlt '+code)
                record.update(proof='Nachweis offen')
        result[code]=record
    return result

def catalogue(root, text, notes, proof, strict=False):
    old,clashes=source_data(root)
    evidence=proof_map(root,proof,strict)
    items={};titles=set();chapter='';used=set()
    for line in text.splitlines():
        if not line.strip():continue
        if line.startswith('# '):
            chapter=line[2:].strip();continue
        meta,title,codes,tag,scope,accept=line.split('|')
        m=re.fullmatch(r'(\d{3}) ([012])([STGHRX])(0|1|2|3|5|8|13) (\S+)',meta)
        require(m and chapter and normal(title) and scope and accept,'Unvollständige Definition '+meta)
        number,p,state,points,origin=m.groups()
        require(number not in items and normal(title) not in titles,'Doppeltes Thema '+title)
        require((points=='0')==(state in 'RX'),'Vorgaben ohne Aufwand, aktive Themen mit Schätzung')
        require((tag in evidence if state in 'STH' else not tag),'Fehlender oder widersprüchlicher Beleg '+meta)
        info=evidence[tag].copy() if tag else dict(proof='Offen',src='',check='',log='',line='',type='')
        if tag:
            used.add(tag)
            require(state!='H' or info['type']=='Alt','Altstand ohne historischen Nachweis')
            require(state!='S' or info['type'] in ('Spiel','Kern'),'Spielbarer Umfang ohne Funktionsprüfung')
        if state=='X': info['proof']='Historische Entscheidung'
        titles.add(normal(title))
        items[number]=dict(id='BP-'+number,chapter=chapter,title=title,priority='P'+p,state=STATUS[state],
            points=int(points),origin=origin,scope=scope,accept=accept,refs=[],**info)
        for key in codes.split():
            require(key in old and not old[key]['ref'],'Unbekannte oder mehrfach gebundene Quelle '+key)
            old[key]['ref']='BP-'+number
    require(used==set(evidence),'Unbenutzter Beleg '+str(set(evidence)-used))
    decisions={}
    for anchor,group,note in rows(notes):
        require(anchor in clashes and anchor not in decisions and note,'Ungültiger Konflikt '+anchor)
        require(group=='-' or group in items,'Ziel fehlt '+group)
        for key in clashes[anchor]:
            if group!='-':
                require(old[key]['ref'] in ('','BP-'+group),'Widersprüchliche Zuordnung '+key)
                old[key]['ref']='BP-'+group
            old[key]['note']=note
        decisions[anchor]=(group,note)
    require(decisions.keys()==clashes.keys(),'Ungeklärte gleichlautende Statusabweichungen '+str(clashes.keys()-decisions.keys()))
    zuordnung.bind(old,items,(root/REG/'Quellen.tsv').read_text(encoding='utf-8'))
    zuordnung.enrich(root,list(items.values()))
    linked=sum(bool(r['ref']) for r in old.values())
    require(sum(len(r['refs']) for r in items.values())==linked,'Referenzverlust')
    return list(items.values()), list(old.values()), [(decisions[k], [old[j] for j in v]) for k,v in clashes.items()]

def inputs(root):
    return tuple((root/REG/name).read_text(encoding='utf-8') for name in ('Anforderungen.psv','Konflikte.psv','Nachweise.psv'))

def generate(root,write,strict=False):
    main,old,conflicts=catalogue(root,*inputs(root),strict)
    from archivschutz import register
    archive=register(main,old)
    stats=Counter(r['state'] for r in main)
    linked=sum(bool(r['ref']) for r in old)
    points=sum(r['points'] for r in main)
    head=f"""# Bloom & Prosper · Anforderungsregister {VERSION}

15. Dezember 2026 · [Master-Konzept](docs/Weitental2/MASTER_CONCEPT.md) · [Prüfbericht](REGISTRY_AUDIT.md) · [Durchsuchbare Ausgabe](Anforderungsregister.html) · [Testumfang](docs/Weitental2/TESTING.md)

**{len(main)} Themen** mit {sum(bool(r['points']) for r in main)} aktiven Umsetzungsthemen. Alle {linked} verfügbaren G/E-Originale haben eine Zuordnung. Von 342 früheren Verknüpfungen bleiben 328 unverändert, vierzehn haben einen begründeten Themenwechsel. 1.884 weitere Texte sind erstmals einem BP-Thema zugeordnet. Zuordnung ist keine fachliche Abnahme.

**Technik und Grafik** · [71 verbindliche Prüfabschnitte](docs/Hofgarten/Qualitaet.psv) sind den bestehenden BP-Themen zugeordnet. Sie erhöhen weder Themenzahl noch Fortschritt. [Interne Prüfung](CODE_QUALITY.md) · [Grafik und Leistungsmessung](docs/Weitental2/GRAFIK.md)

**Universelle Simulation** · [Vollständiger Entwurf](docs/Hofgarten/Systemauftrag-45.txt) · [Bezüge der 45 Abschnitte](docs/Hofgarten/Systembezug-45.psv) · [Erhaltene Teilfassung](docs/Hofgarten/Systemauftrag.txt). Das Register trennt Auftragsumfang und nachgewiesene Umsetzung.

**Entscheidungshistorie vom 14. Dezember 2026** · [Originale und Hauptdefinitionen](docs/Hofgarten/Archiv/Entscheidungen.tsv) · [Funktionsvergleich](docs/Hofgarten/Archiv/Funktionen.tsv) · [Regeln und Gründe](docs/Hofgarten/Archiv/README.md)

Im gesonderten Archiv liegen 3.124 Texte, einschließlich der 2.226 zeichenidentischen G/E-Texte und 898 weiteren Quellen, sowie 364 historische Hauptdefinitionen. Ein BP-Bezug bezeichnet die fachliche Prüfstelle. Keine automatische Übernahme von Inhalt, Abnahmestatus oder Aufwand. Gültig ist ausschließlich die heutige Entscheidung im Hauptzweig. Neuere ausdrückliche Aufträge haben Vorrang. Ungeklärte Fälle bleiben aus. M01 bis M42 sind Kapitel des aktuellen Master-Auftrags. Historische Gesamtpunkte und heutige Restpunkte haben verschiedene Bezugswerte.

[Unveränderte Originale]({HISTORIC}) · [Einzelzuordnung](docs/Hofgarten/Rueckverfolgung.tsv) · [Mechanikprüfung](MECHANIKEN.tsv) · [Migration](MIGRATION_MATRIX.md) · [30 UI-Abschnitte](docs/Hofgarten/UI-Auftraege.psv) · [Git-Bestand](BESTANDSSCHUTZ.md)

| Einordnung | Themen | Aussage |
| --- | ---: | --- |
"""
    for key,description in [('S','Der beschriebene Ablauf funktioniert im geprüften Teilbereich.'),('T','Ein Teil ist vorhanden. Weitere Integration oder Qualität bleibt offen.'),('G','Für das Ziel fehlt ein hinreichender Nachweis im 3D-Spiel.'),('H','Frühere Umsetzung vorhanden. Gleichwertige 3D-Bedienung offen.'),('R','Verbindlicher Qualitätsmaßstab ohne Fortschrittspunkte.'),('X','Durch spätere Entscheidungen ersetzt.')]:
        head+=f"| {STATUS[key]} | {stats[STATUS[key]]} | {description} |\n"
    head+=f"""
P0 sichert den Spielablauf, P1 bereitet den nächsten Ausbau vor, P2 steht für den langfristigen Ausbau. Die {points} lokalen Restaufwandspunkte dienen dem relativen Vergleich. 1–2 bedeuten eine kleine Korrektur oder Prüfung, 3–5 einen zusammenhängenden Ausbau, 8 mehrere Systeme, 13 eine vor der Umsetzung zu teilende Aufgabe. Die Schätzung umfasst offene Qualitätstests. Eine Prozentzahl für das Gesamtprojekt lässt sich daraus nicht ableiten.

Die Nachweise gelten ausschließlich für die konkret verlinkte Probe. Ein Bildlauf prüft weder Bewegungsqualität noch Klang. Ein Kernlauf ersetzt keinen Spieltest. Windows-Spieltest, Messung auf beiden Referenzrechnern sowie menschliche Abnahme sind offen. [Definitionen](docs/Hofgarten/Anforderungen.psv) · [Zuordnung der Belege](docs/Hofgarten/Nachweise.psv) · [Generator](native/Tools/register3d.py)
"""
    section=''
    for r in main:
        if section!=r['chapter']:
            section=r['chapter']
            head+='\n## '+section+'\n\n| Thema und Ursprung | Umfang und Prüfkriterium | Einordnung | Belege |\n| --- | --- | --- | --- |\n'
        src,test,log=(r[s] for s in ('src','check','log'))
        evidence=(f"[Code]({src}) " if src else '')+(f"[Test]({test}) " if test else '')
        evidence+=f"[{r['proof']}]({log})" if log else r['proof']
        ids=', '.join(r['refs'])
        if r['system']:
            ids+=' · '+', '.join(x.split(' · ')[0] for x in r['system'].splitlines())
        head+=f"| **{r['id']} · {r['title']}**<br>{r['origin']} {ids} | {r['scope']}<br>**Prüfen** · {r['accept']} | {r['state']}<br>{r['priority']} · {r['points'] or '–'} | {evidence} |\n"
    write('FEATURE_REGISTRY.md',head)
    zuordnung.export(root,main,old,write,VERSION)
    report=(root/REG/'Pruefbericht.md').read_text(encoding='utf-8')
    report+=f"\n## {len(conflicts)} gleichlautende Texte mit verschiedenem Altstatus\n\nDie Suche vereinheitlicht Großschreibung, Leerraum und Satzzeichen. Die ursprünglichen Texte bleiben im Archiv. Unterschiedliche Kontexte werden nicht automatisch vereinigt. [Entscheidungen](docs/Hofgarten/Konflikte.psv)\n\n| Wortlaut | Quelle und Altstatus | Thema | Entscheidung |\n| --- | --- | --- | --- |\n"
    for (group,note),refs in conflicts:
        origin='<br>'.join(r['id']+' · '+r['old'] for r in refs)
        targets=', '.join(sorted({entry['ref'] for entry in refs}))
        if targets=='BP-030' and group=='031':note='Diagonale Anordnung und tatsächliche Drehung unterscheiden. Eine freie Kontur dreht das einzelne Beet bisher nicht.'
        report+=f"| {refs[0]['title']} | {origin} | {targets} | {note} |\n"
    write('REGISTRY_AUDIT.md',report)
    template=(root/REG/'Register.html.in').read_text(encoding='utf-8')
    require(template.count('@@DATA@@')==1,'HTML-Datenblock')
    payload=json.dumps(dict(main=main,old=old,version=VERSION,**archive),ensure_ascii=False,separators=(',',':')).replace('<',r'\u003c')
    write('Anforderungsregister.html',template.replace('@@DATA@@',payload))
    print(len(main),'Themen,',linked,'Quellverknüpfungen,',len(conflicts),'Statusabweichungen,',points,'lokale Restpunkte',dict(stats))
