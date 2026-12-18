"""Aktuelle Arbeitssicht neben dem bytegenau erhaltenen 0.2.0-Register."""
from collections import Counter, defaultdict
from pathlib import Path
import hashlib, json, re, zuordnung
import funktionsaudit as audit
from arbeitsplan import STAND, DIR

HISTORIC = 'FEATURE_REGISTRY-0.2.0.md'
REG = 'docs/Hofgarten/'
REPORT = STAND['report']
VERSION = STAND['version']
STATUS = dict(S='Spielbarer Umfang', T='Teilumfang', G='Geplant', H='Altstand', R='Vorgabe', X='Ersetzt')
BASELINE = STAND.get('baseline', STAND)
PLATFORM = BASELINE.get('platform','Linux')
if PLATFORM not in ('Linux','Windows'):
    raise ValueError('Unbekannte Prüfplattform')
LOG = {'Windkern':'Wind-Linux', 'Marktkern':'Fachmarkt-Linux', 'Marktspiel':'Fachmarkt-Linux', 'Windkarte':'Wind-Linux', 'Lichtspiel':'Gartenlicht-Linux', 'Szenario':'Schaugarten','Spiel':'Spielablauf-'+PLATFORM, 'Kern':'Build-und-Spieltests', 'Alt':'Bloom-Core',
       'Bild':'Grafik-'+PLATFORM, 'Register':'Register', 'Paket':'Windows-Archiv', 'EXE':'Windows-Start',
       'Messung':'Messung/Vergleich', 'Morgenkern':'Natur/Kern', 'Morgenspiel':'Natur/Spiel',
       'Morgenvergleich':'Natur/Paar', 'Mobilspiel':'Natur/Mobile'}
# Independent, targeted runs keep their own logs and the same verification criteria.
PROBE_TYPES={'Windkern':'Kern','Marktkern':'Kern','Marktspiel':'Spiel','Windkarte':'Spiel','Lichtspiel':'Spiel','Morgenkern':'Kern','Morgenspiel':'Spiel','Morgenvergleich':'Messung','Mobilspiel':'Spiel'}
EVIDENCE = {'Windkern':'Ortswind im Linux-Kern','Marktkern':'Fachmarkt im Linux-Kern','Marktspiel':'Linux-Client ohne Bildausgabe','Windkarte':'Linux-Client ohne Bildausgabe','Lichtspiel':'Linux-Client ohne Bildausgabe',
            'Szenario':PLATFORM+'-Client mit Tageswechsel','Spiel':'Ablauf unter '+PLATFORM,
            'Kern':'Kernlauf unter '+PLATFORM,'Alt':'Früherer Kern unter '+PLATFORM,
            'Bild':'3D-Ansicht im '+PLATFORM+'-Client','Register':'Registertest','Paket':'Archivprüfung unter '+PLATFORM,
            'EXE':'Windows-Start und Neustart','Messung':'Bildzeiten unter '+PLATFORM,
            'Morgenkern':'Sommermorgen im Kern unter '+PLATFORM,'Morgenspiel':'Sommermorgen in der entpackten EXE',
            'Morgenvergleich':'Kurzer Paarvergleich unter '+PLATFORM,
            'Mobilspiel':'Detailprobe und Spielende mit Vulkan Mobile unter Windows',
            'Code':'Quellstelle, gesonderter Test offen'}
# Farm chronicle, distinctions, reputation, regular customers and the village show share one log with a
# full core and client run. It was written anew with the honours for breeding and staff, because they
# read the books of both systems and farm varieties take part in the show. Chronik-Linux.txt and
# Dorfschau-Linux.txt stay as the records of the earlier code.
LOG.update(Chronikkern='Schwerpunkte-Linux',Chronikspiel='Schwerpunkte-Linux')
PROBE_TYPES.update(Chronikkern='Kern',Chronikspiel='Spiel')
EVIDENCE.update(Chronikkern='Hofchronik und Dorfschau im vollständigen Linux-Kernlauf',Chronikspiel='Vollständiger Linux-Client ohne Bildausgabe')
# Guided first sale, the farm build-up after it and the daily line of the running farm: the full core
# run, the full client run and all help destinations share their own Linux log. It was written anew
# with the daily line. Einstieg-Linux.txt, Hofaufbau-Linux.txt and Kaufmenge-Linux.txt stay as the
# records of the earlier code.
LOG.update(Einstiegkern='Hofalltag-Linux',Einstiegspiel='Hofalltag-Linux')
PROBE_TYPES.update(Einstiegkern='Kern',Einstiegspiel='Spiel')
EVIDENCE.update(Einstiegkern='Einstieg, Hofaufbau und Hofalltag im Linux-Kern',Einstiegspiel='Linux-Client ohne Bildausgabe')
# Cause-effect chains drought, persistent rain and late frost: the complete core and client runs share
# their own Linux log. It was written anew with the frost chain, because all three chains share scarcity,
# prices and trust. Wirkungskette-Linux.txt and Wetterketten-Linux.txt stay as records of earlier code.
LOG.update(Kettenkern='Spaetfrost-Linux',Kettenspiel='Spaetfrost-Linux')
LOG.update(Kettenkern='Hitze-Linux',Kettenspiel='Hitze-Linux')
LOG.update(Kettenkern='Starkregen-Linux',Kettenspiel='Starkregen-Linux')
LOG.update(Kettenkern='Hagel-Linux',Kettenspiel='Hagel-Linux')
LOG.update(Kettenkern='Senken-Linux',Kettenspiel='Senken-Linux')
LOG.update(Kettenkern='Gewitterwarnung-Linux',Kettenspiel='Gewitterwarnung-Linux')
PROBE_TYPES.update(Kettenkern='Kern',Kettenspiel='Spiel')
EVIDENCE.update(Kettenkern='Vollständiger Linux-Kernlauf',Kettenspiel='Vollständiger Linux-Client ohne Bildausgabe')
# Music and soundscape: the full core run and the full client run share their own Linux log. It was
# written anew after the mixer fix. Klang-Linux.txt stays as the record of the earlier code.
LOG.update(Klangkern='Klangmessung-Linux',Klangspiel='Klangmessung-Linux')
PROBE_TYPES.update(Klangkern='Kern',Klangspiel='Spiel')
EVIDENCE.update(Klangkern='Klang und Hörmodell im Linux-Kern',Klangspiel='Linux-Client ohne Bild- und Tonausgabe')
# Direct actions at objects: catalogue in the core, world menu, markers and the break in the client.
LOG.update(Griffkern='Inspektor-Linux',Griffspiel='Inspektor-Linux')
PROBE_TYPES.update(Griffkern='Kern',Griffspiel='Spiel')
EVIDENCE.update(Griffkern='Handgriffe im Linux-Kern',Griffspiel='Linux-Client ohne Bildausgabe')
# Breeding: heredity, seed lots, crossing and the breeding book in the core, seed bank and bed panel in the client.
# The log was written anew with drought hardiness and the variety trial, as a complete core and client run.
# Zucht-Linux.txt stays as the record of the earlier code.
LOG.update(Zuchtkern='Geschmacksnachfrage-Linux',Zuchtspiel='Auslese-Linux')
PROBE_TYPES.update(Zuchtkern='Kern',Zuchtspiel='Spiel')
EVIDENCE.update(Zuchtkern='Züchtung im Linux-Kern',Zuchtspiel='Linux-Client ohne Bildausgabe')
# Buttons and interaction design: roles, states, tool bar, the briefs at the trigger and the format
# check run in the full client run of their own Linux log.
LOG.update(Schalterspiel='Inspektorordnung-Linux')
# Calmer windows: trade, graphics, atlas, chain cards and the village square changed in the client.
# Their client evidence follows the run of that package, the core evidence keeps its own run.
LOG.update(Kettenspiel='Fensterordnung-Linux',Zuchtspiel='Fensterordnung-Linux')
LOG.update(Kettenkern='Hagelnetz-Linux',Kettenspiel='Hagelnetz-Linux')
LOG.update(Kettenkern='Hitzewelle-Linux',Kettenspiel='Hitzewelle-Linux')
LOG.update(Kettenkern='Kuehlstrom-Linux',Kettenspiel='Kuehlstrom-Linux')
LOG.update(Kettenkern='Warnkette-Linux',Kettenspiel='Warnkette-Linux')
# Calm inspector: the village market, well, coop and kitchen panels changed in the client (Planner.cs).
LOG.update(Zuchtspiel='Inspektorordnung-Linux')
PROBE_TYPES.update(Schalterspiel='Spiel')
EVIDENCE.update(Schalterspiel='Linux-Client ohne Bildausgabe')
# Local wind field, plant mechanics and wind load: the complete core and client runs share their own
# Linux log, written anew with the plant mechanics. Wind-Linux.txt stays as the record of the earlier code.
LOG.update(Windkern='Pflanzenwind-Linux',Windkarte='Pflanzenwind-Linux')
EVIDENCE.update(Windkern='Ortswind und Windlast im Linux-Kern')
LOG.update(Windkern='Luftfracht-Linux',Windkarte='Luftfracht-Linux')
LOG.update(Windkern='Bodenfeuchte-Linux',Windkarte='Bodenfeuchte-Linux')
LOG.update(Windkern='Wiesenfeuchte-Linux',Windkarte='Wiesenfeuchte-Linux')
LOG.update(Windkern='Grasfeuchte-Linux',Windkarte='Grasfeuchte-Linux')
# Cost accounting: the complete core run and the complete client run share their own Linux log.
LOG.update(Betriebkern='Liefervertrag-Linux',Betriebspiel='Liefervertrag-Linux')
PROBE_TYPES.update(Betriebkern='Kern',Betriebspiel='Spiel')
EVIDENCE.update(Betriebkern='Betriebsrechnung im Linux-Kern',Betriebspiel='Linux-Client ohne Bildausgabe')
# Cross-system logic check: the complete core run with OK LOGIKPRÜFUNG has its own Linux log.
LOG.update(Logikkern='Logikszenarien-Linux')
LOG.update(Logikkern='Teilschritt-Linux')
LOG.update(Logikkern='Integritaet-Preiswege-Linux')
LOG.update(Logikkern='Warenort-Personal-Linux')
PROBE_TYPES.update(Logikkern='Kern')
EVIDENCE.update(Logikkern='Systemübergreifende Logikprüfung im Linux-Kern')
LOG.update(Preiskern='Aufschluesselung-Linux')
PROBE_TYPES.update(Preiskern='Kern')
EVIDENCE.update(Preiskern='Preiswege und Aufschlüsselungen im Linux-Kern')
LOG.update(Lagekern='Vertragslieferung-Linux',Lagespiel='Vertragslieferung-Linux')
PROBE_TYPES.update(Lagekern='Kern',Lagespiel='Spiel')
EVIDENCE.update(Lagekern='Betriebsübersicht im Linux-Kern',Lagespiel='Linux-Client ohne Bildausgabe')
LOG.update(Regelkern='Lagerregel-Linux',Regelspiel='Lagerregel-Linux')
# More crops from the plant catalogue: the complete core and client runs share their own Linux log.
LOG.update(Kulturkern='Kulturvielfalt-Linux',Kulturspiel='Kulturvielfalt-Linux')
PROBE_TYPES.update(Kulturkern='Kern',Kulturspiel='Spiel')
EVIDENCE.update(Kulturkern='Pflanzenkatalog im Linux-Kern',Kulturspiel='Linux-Client ohne Bildausgabe')
LOG.update(Balancekern='Balancevarianten-Linux',Balancespiel='Balancevarianten-Linux')
PROBE_TYPES.update(Balancekern='Kern',Balancespiel='Spiel')
EVIDENCE.update(Balancekern='Grundstückspreise im Linux-Kern',Balancespiel='Linux-Client ohne Bildausgabe')
# More fruit trees besides the apple: the complete core run shares its own Linux log.
LOG.update(Obstkern='Obstbaeume-Linux')
PROBE_TYPES.update(Obstkern='Kern')
EVIDENCE.update(Obstkern='Obstbäume im Linux-Kern')
# Resource register with integration quota: the complete core run shares its own Linux log.
LOG.update(Ressourcenkern='Ressourcenregister-Linux')
PROBE_TYPES.update(Ressourcenkern='Kern')
EVIDENCE.update(Ressourcenkern='Ressourcenregister im Linux-Kern')
# Tree fruit in the farm kitchen: the complete core run shares its own Linux log.
LOG.update(Baumobstkern='Baumobst-Linux')
PROBE_TYPES.update(Baumobstkern='Kern')
EVIDENCE.update(Baumobstkern='Baumobst in der Hofküche im Linux-Kern')
# Longer days (BP-004): clock, first sale at three speeds and the rest controls share one Linux log.
LOG.update(Tageskern='Tageslaenge-Linux',Tagesspiel='Tageslaenge-Linux')
PROBE_TYPES.update(Tageskern='Kern',Tagesspiel='Spiel')
EVIDENCE.update(Tageskern='Uhr und erster Verkauf bei drei Tempi im Linux-Kern',Tagesspiel='Linux-Client ohne Bildausgabe')
PROBE_TYPES.update(Regelkern='Kern',Regelspiel='Spiel')
EVIDENCE.update(Regelkern='Betriebsregeln im Linux-Kern',Regelspiel='Linux-Client ohne Bildausgabe')
LOG.update(Ursachkern='Ursachen-Linux',Ursachspiel='Erntereife-Linux')
PROBE_TYPES.update(Ursachkern='Kern',Ursachspiel='Spiel')
EVIDENCE.update(Ursachkern='Ursachen im Linux-Kern',Ursachspiel='Linux-Client ohne Bildausgabe')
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

# Delivery chain of the garden centre: lead times change the restock of every shelf, so the
# complete core and client runs share their own Linux log.
LOG.update(Lieferkern='Lieferkette-Linux',Lieferspiel='Lieferkette-Linux')
PROBE_TYPES.update(Lieferkern='Kern',Lieferspiel='Spiel')
EVIDENCE.update(Lieferkern='Lieferkette im vollständigen Linux-Kernlauf',Lieferspiel='Vollständiger Linux-Client ohne Bildausgabe')
LOG.update(Angebotkern='Lieferanten-Linux',Angebotspiel='Lieferanten-Linux')
PROBE_TYPES.update(Angebotkern='Kern',Angebotspiel='Spiel')
EVIDENCE.update(Angebotkern='Angebotstage im vollständigen Linux-Kernlauf',Angebotspiel='Vollständiger Linux-Client ohne Bildausgabe')
# Pre-orders share the run of the offer days: both change what the garden centre books and shows.
LOG.update(Vorbestellkern='Lieferanten-Linux',Vorbestellspiel='Lieferanten-Linux')
PROBE_TYPES.update(Vorbestellkern='Kern',Vorbestellspiel='Spiel')
EVIDENCE.update(Vorbestellkern='Vorbestellung im vollständigen Linux-Kernlauf',Vorbestellspiel='Vollständiger Linux-Client ohne Bildausgabe')
LOG.update(Markenspiel='Marken-Windows', Verbundkern='Verbund-Windows', Verbundspiel='Verbund-Windows')
PROBE_TYPES.update(Markenspiel='Spiel', Verbundkern='Kern', Verbundspiel='Spiel')
EVIDENCE.update(Markenspiel='Windows-Client mit OpenGL', Verbundkern='Verbund im Windows-Kern', Verbundspiel='Windows-Paket ohne Bildausgabe')
# Staff: contracts, shifts, wages and the work employees take on, in garden and stable, the planned sowing, the day planning and Mira's fixed days,
# have their own complete Linux run. Personal-Linux.txt stays as the record of the earlier code.
LOG.update(Personalkern='Arbeitsvorrang-Linux',Personalspiel='Arbeitsvorrang-Linux')
PROBE_TYPES.update(Personalkern='Kern',Personalspiel='Spiel')
EVIDENCE.update(Personalkern='Personal im vollständigen Linux-Kernlauf',Personalspiel='Vollständiger Linux-Client ohne Bildausgabe')
# The model choice of the Windows start script is checked with PowerShell in its own Linux run.
LOG.update(Startskript='Startskript-Linux')
PROBE_TYPES.update(Startskript='Paket')
EVIDENCE.update(Startskript='Startskript mit PowerShell 7 unter Linux')
# Bloom Intelligence: the complete Linux runs with scripted answers and the runs against real local language models keep separate logs.
LOG.update(KIkern='KI-Linux', KIspiel='KI-Linux', Modellkern='Sprachmodell-Linux', Modellspiel='Sprachmodell-Linux')
PROBE_TYPES.update(KIkern='Kern', KIspiel='Spiel', Modellkern='Kern', Modellspiel='Spiel')
EVIDENCE.update(KIkern='Vollständiger Linux-Kernlauf', KIspiel='Vollständiger Linux-Client ohne Bildausgabe',
                Modellkern='Echtes Sprachmodell im Linux-Kern', Modellspiel='Linux-Client mit echtem Sprachmodell')
# The single-line answer is measured again with real models in a log of its own.
LOG.update(Antwortkern='Modellantwort-Linux')
PROBE_TYPES.update(Antwortkern='Kern')
EVIDENCE.update(Antwortkern='Echtes Sprachmodell mit einzeiliger Antwort im Linux-Kern')
# The decision log kept with the farm is checked in the complete Linux run of the start script.
LOG.update(Protokollkern='Startskript-Linux', Protokollspiel='Startskript-Linux')
PROBE_TYPES.update(Protokollkern='Kern', Protokollspiel='Spiel')
EVIDENCE.update(Protokollkern='Entscheidungsprotokoll im vollständigen Linux-Kernlauf', Protokollspiel='Vollständiger Linux-Client ohne Bildausgabe')
# The small profile of the start script, chosen in the device window and run against the real model.
LOG.update(Kleinspiel='Kleinmodell-Linux', Kleinkern='Kleinmodell-Linux')
PROBE_TYPES.update(Kleinspiel='Spiel', Kleinkern='Kern')
EVIDENCE.update(Kleinspiel='Linux-Client mit Gemma 4 E2B aus dem Gerätefenster', Kleinkern='Gemma 4 E2B im Linux-Kern, Spielstand jeden Abend geladen')
# Dependency register with pinned versions, target framework and NuGet lock files (docs/Hofgarten/ABHAENGIGKEITEN.md). Since the tenth
# run after 1.1.0.0 every complete Linux run starts with this check, the log below is the first one with it.
LOG.update(Werkzeugkette='Werkzeugkette-Linux')
PROBE_TYPES.update(Werkzeugkette='Register')
EVIDENCE.update(Werkzeugkette='Abhängigkeitsregister und NuGet-Sperrdateien im Linux-Lauf')
# Floating values become euros the way .NET 8 to 10 did (Decimals.From, BP-069.01): the complete core run has its own log.
LOG.update(Dezimalkern='Dezimalumrechnung-Linux')
PROBE_TYPES.update(Dezimalkern='Kern')
EVIDENCE.update(Dezimalkern='Dezimalumrechnung im vollständigen Linux-Kernlauf')
# Grass and fern masks keep their alpha-test coverage per mip level (Godot 4.8, BP-101.09): complete client run has its own log.
LOG.update(Maskenspiel='Alphaabdeckung-Linux')
PROBE_TYPES.update(Maskenspiel='Spiel')
EVIDENCE.update(Maskenspiel='Vollständiger Linux-Client ohne Bildausgabe')
# BP-030.01: the geometry check runs in the full client, the saved layout,
# conversion and overnight comparison in the two dedicated garden runs.
LOG.update(Beetrahmen='Hochbeete-Linux',Beetkern='Hochbeete-Garten-Linux',Beetspiel='Hochbeete-Garten-Linux')
PROBE_TYPES.update(Beetrahmen='Spiel',Beetkern='Kern',Beetspiel='Spiel')
EVIDENCE.update(Beetrahmen='Vollständiger Linux-Client ohne Bildausgabe',
                Beetkern='Gartenprobe im Linux-Kern',Beetspiel='Gartenprobe im Linux-Client ohne Bildausgabe')

# BP-015.01: paved farm lanes and the separately batched village surface.
LOG.update(Hofplatten='Hofplatten-Linux',Dorfstein='Hofplatten-Garten-Linux')
PROBE_TYPES.update(Hofplatten='Spiel',Dorfstein='Spiel')
EVIDENCE.update(Hofplatten='Vollständiger Linux-Client ohne Bildausgabe',
                Dorfstein='Gartenprobe im Linux-Client ohne Bildausgabe')

# Garten und Beetflächen. Die drei Spielstände haben eigene Prüfläufe.
for stage, log, kind in (
        ('Gartenblatt','Gartenbluete','Spiel'), ('Blueten','Gartenbluete-Garten','Spiel'),
        ('Formkern','Beetformen','Kern'), ('Formspiel','Beetformen-Garten','Spiel'),
        ('Mischkern','Mischkulturen','Kern'), ('Mischspiel','Mischkulturen-Garten','Spiel')):
    LOG[stage] = log + '-Linux'
    PROBE_TYPES[stage] = kind
    EVIDENCE[stage] = 'Linux-Kern' if kind == 'Kern' else 'Linux-Client ohne Bildausgabe'

def proof_map(root, text, strict=False):
    result={}
    for code,src,test,kind,marker,method in rows(text):
        if kind=='Verweis':
            require(code and code not in result and marker in result and result[marker]['alias']==marker
                    and result[marker]['check'] and not test and not method,'Ungültiger Belegverweis '+code)
            path=(root/'native'/src).resolve()
            require(path.is_file() and path.is_relative_to((root/'native').resolve()),'Quellpfad '+src)
            result[code]=dict(result[marker],src='native/'+src)
            continue
        require(code and code not in result and kind in EVIDENCE,'Ungültiger Beleg '+code)
        require(kind not in ('EXE','Morgenspiel','Mobilspiel') or PLATFORM=='Windows','Windows-Start ohne Windows-Prüfstand')
        require(bool(src) and ((test!='' and marker!='') if kind!='Code' else (not test and not marker)),'Belegart '+code)
        record=dict(method=method,alias=code,src='native/'+src,check='native/'+test if test else '',type=PROBE_TYPES.get(kind,kind),proof=EVIDENCE[kind],log='',line='')
        for path in [record['src'],record['check']]:
            if path:
                require((root/path).is_file() and (root/path).resolve().is_relative_to(root.resolve()),'Quellpfad '+path)
        if kind!='Code':
            rel=REPORT+LOG[kind]+'.txt'
            if 'baseline' in STAND and kind != 'Register':
                run = next((batch for batch in (STAND, *STAND.get('archives', []))
                            if LOG[kind]+'.txt' in batch['supplement']), BASELINE)
                run = run.get('parallel', {}).get(LOG[kind]+'.txt', run)
                record['results'] = run['results']
                record['proof'] += ' · ' + run['code'][:12]
            path=root/rel
            lines=path.read_text(encoding='utf-8').splitlines() if path.exists() else []
            hits=[line for line in lines if line.startswith(marker)]
            if hits:
                require(len(hits)==1 and not any(line.startswith(('ERROR','FEHLER','Unhandled exception')) for line in lines),'Unklarer Test '+code)
                require(not any(r['log']==rel and r['line']==hits[0] for r in result.values()),'Doppelter Testmarker '+code)
                record.update(log=rel,line=hits[0],logLine=lines.index(hits[0])+1)
            else:
                require(not strict,'Testnachweis fehlt '+code)
                record.update(proof='Nachweis offen')
        result[code]=record
    return result

def catalogue(root, text, notes, proof, strict=False):
    old,clashes=source_data(root)
    evidence=proof_map(root,proof,strict)
    items={};titles=set();chapter='';used={k for row in zuordnung.records(DIR/'Funktionen.psv') for k in audit.words(row[8])}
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
        items[number]=dict(proofId=tag,id='BP-'+number,chapter=chapter,title=title,priority='P'+p,state=STATUS[state],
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
    parts=audit.parts(zuordnung.records(DIR/'Funktionen.psv'),items,evidence)
    for k,item in items.items():
        audit.parent(item,parts[k])
    return list(items.values()), list(old.values()), [(decisions[k], [old[j] for j in v]) for k,v in clashes.items()]

def inputs(root):
    return tuple((root/REG/name).read_text(encoding='utf-8') for name in ('Anforderungen.psv','Konflikte.psv','Nachweise.psv'))

def generate(root,write,strict=False):
    main,old,conflicts=catalogue(root,*inputs(root),strict)
    extra=audit.attach(main,old,proof_map(root,inputs(root)[2],strict),normal,write)
    from ki_register import connect
    connect(main,write)
    from archivschutz import register
    archive=register(main,old)
    stats=Counter(r['state'] for r in main)
    linked=sum(bool(r['ref']) for r in old)
    points=sum(r['points'] for r in main)
    head=f"""# Bloom & Prosper · Anforderungsregister {VERSION}

{STAND['day']} · [Master-Konzept](docs/Weitental2/MASTER_CONCEPT.md) · [Prüfbericht](REGISTRY_AUDIT.md) · [Durchsuchbare Ausgabe](Anforderungsregister.html) · [KI je Funktion](docs/Hofgarten/KI.tsv) · [Testumfang](docs/Weitental2/TESTING.md)

**{len(main)} Themen** mit {sum(bool(r['points']) for r in main)} aktiven Umsetzungsthemen. Alle {linked} verfügbaren G/E-Originale haben eine Zuordnung. Von 342 früheren Verknüpfungen bleiben 328 unverändert, vierzehn haben einen begründeten Themenwechsel. 1.884 weitere Texte sind erstmals einem BP-Thema zugeordnet. Zuordnung ist keine fachliche Abnahme.

**{extra['parts']} Teilfunktionen unter {extra['decomposed']} Themen** · [13 Prüfdimensionen](docs/Hofgarten/Teilfunktionen.tsv) · [Komponenten und Tests](docs/Hofgarten/Module.tsv) · [Codebasis]({STAND['repo']}/commit/{STAND['code']}). Für die übrigen Themen ist die Untergliederung offen. Die Bewertung bezieht sich auf den jeweiligen Teilumfang. Plan und Nachweis getrennt lesen.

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

Jede Probe gilt für den angegebenen Spielcode und die jeweilige Plattform. [Prüfläufe und Grenzen](docs/Weitental2/TESTING.md). Ein Bildlauf prüft weder Bewegungsqualität noch Klang. Die Windows-Spalte erfasst Teilproben am exportierten Spiel. Persönliche Abnahme und vollständiger Vergleich beider Referenzrechner bleiben offen. [Definitionen](docs/Hofgarten/Anforderungen.psv) · [Zuordnung der Belege](docs/Hofgarten/Nachweise.psv) · [Generator](native/Tools/register3d.py)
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
    head+='\n## Eigenständig prüfbare Funktionen\n\nProben gelten ausschließlich für die konkret verlinkte Zeile. Automatisierte Eingaben ersetzen keine manuelle Prüfung. Aufwand und historische Quellen liegen am Hauptthema.\n'
    for r in main:
        if not r['children']:continue
        head+=f"\n### {r['id']} · {r['title']}\n\n| Teilfunktion | Umfang und Zugang | Stand und Teilproben | Nächste Prüfung |\n| --- | --- | --- | --- |\n"
        for c in r['children']:
            proofs=[]
            for key in c['tests']:
                e=extra['evidence'][key]
                if e['log']:proofs.append(f"[{key}]({e['log']}#L{e['logLine']})")
            head+=f"| {c['id']} · {c['title']} | {c['scope']}<br>{c['access']} | {c['state']}<br>{' · '.join(proofs)} | {c['todo']} |\n"
    write('FEATURE_REGISTRY.md',head)
    zuordnung.export(root,main,old,write,VERSION)
    report=audit.summary(extra)+(root/REG/'Pruefbericht.md').read_text(encoding='utf-8')
    report+=f"\n## {len(conflicts)} gleichlautende Texte mit verschiedenem Altstatus\n\nDie Suche vereinheitlicht Großschreibung, Leerraum und Satzzeichen. Die ursprünglichen Texte bleiben im Archiv. Unterschiedliche Kontexte werden nicht automatisch vereinigt. [Entscheidungen](docs/Hofgarten/Konflikte.psv)\n\n| Wortlaut | Quelle und Altstatus | Thema | Entscheidung |\n| --- | --- | --- | --- |\n"
    for (group,note),refs in conflicts:
        origin='<br>'.join(r['id']+' · '+r['old'] for r in refs)
        targets=', '.join(sorted({entry['ref'] for entry in refs}))
        report+=f"| {refs[0]['title']} | {origin} | {targets} | {note} |\n"
    write('REGISTRY_AUDIT.md',report)
    template=(root/REG/'Register.html.in').read_text(encoding='utf-8')
    require(template.count('@@DATA@@')==1,'HTML-Datenblock')
    payload=json.dumps(dict(main=main,old=old,version=VERSION,**archive,**extra),ensure_ascii=False,separators=(',',':')).replace('<',r'\u003c')
    write('Anforderungsregister.html',template.replace('@@DATA@@',payload))
    print(len(main),'Themen,',linked,'Quellverknüpfungen,',len(conflicts),'Statusabweichungen,',points,'lokale Restpunkte',dict(stats))
