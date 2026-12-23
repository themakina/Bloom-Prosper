"""Aktuelle Arbeitssicht neben dem bytegenau erhaltenen 0.2.0-Register."""  # ↳ Ergänzt den aktuellen Ausdruck um """Aktuelle Arbeitssicht neben dem…
from collections import Counter, defaultdict  # ↳ Bindet collections import Counter, defaultdict ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
import hashlib, json, re, zuordnung  # ↳ Bindet hashlib, json, re, zuordnung ein.
import funktionsaudit as audit  # ↳ Bindet funktionsaudit as audit ein.
from arbeitsplan import STAND, DIR  # ↳ Bindet arbeitsplan import STAND, DIR ein.

from registry import historic_register  # ↳ Rekonstruiert den historischen Quellstand aus den beiden Originalaufträgen.
REG = 'docs/Hofgarten/'  # ↳ Setzt REG auf 'docs/Hofgarten/'
REPORT = STAND['report']  # ↳ Setzt REPORT auf STAND['report']
VERSION = STAND['version']  # ↳ Setzt VERSION auf STAND['version']
STATUS = dict(S='Spielbarer Umfang', T='Teilumfang', G='Geplant', H='Altstand', R='Vorgabe', X='Ersetzt')  # ↳ Setzt STATUS auf dict(S='Spielbarer Umfang'…
BASELINE = STAND.get('baseline', STAND)  # ↳ Setzt BASELINE auf STAND.get('baseline', STAND)
PLATFORM = BASELINE.get('platform','Linux')  # ↳ Setzt PLATFORM auf BASELINE.get('platform','Linux')
if PLATFORM not in ('Linux','Windows'):  # ↳ Prüft die Bedingung PLATFORM not in ('Linux','Windows')
    raise ValueError('Unbekannte Prüfplattform')  # ↳ Bricht mit ValueError('Unbekannte Prüfplattform') ab.
LOG = {'Windkern':'Wind-Linux', 'Marktkern':'Fachmarkt-Linux', 'Marktspiel':'Fachmarkt-Linux', 'Windkarte':'Wind-Linux', 'Lichtspiel':'Gartenlicht-Linux', 'Szenario':'Schaugarten','Spiel':'Spielablauf-'+PLATFORM, 'Kern':'Build-und-Spieltests', 'Alt':'Bloom-Core',  # ↳ Setzt LOG auf {'Windkern':'Wind-Linux'…
       'Bild':'Grafik-'+PLATFORM, 'Register':'Register', 'Paket':'Windows-Archiv', 'EXE':'Windows-Start',  # ↳ Legt den Eintrag Bild fest.
       'Messung':'Messung/Vergleich', 'Morgenkern':'Natur/Kern', 'Morgenspiel':'Natur/Spiel',  # ↳ Legt den Eintrag Messung fest.
       'Morgenvergleich':'Natur/Paar', 'Mobilspiel':'Natur/Mobile'}  # ↳ Legt den Eintrag Morgenvergleich fest.
# Independent, targeted runs keep their own logs and the same verification criteria.
PROBE_TYPES={'Windkern':'Kern','Marktkern':'Kern','Marktspiel':'Spiel','Windkarte':'Spiel','Lichtspiel':'Spiel','Morgenkern':'Kern','Morgenspiel':'Spiel','Morgenvergleich':'Messung','Mobilspiel':'Spiel'}  # ↳ Setzt PROBE_TYPES auf {'Windkern':'Kern','Marktkern':'Ke…
EVIDENCE = {'Windkern':'Ortswind im Linux-Kern','Marktkern':'Fachmarkt im Linux-Kern','Marktspiel':'Linux-Client ohne Bildausgabe','Windkarte':'Linux-Client ohne Bildausgabe','Lichtspiel':'Linux-Client ohne Bildausgabe',  # ↳ Setzt EVIDENCE auf {'Windkern':'Ortswind im…
            'Szenario':PLATFORM+'-Client mit Tageswechsel','Spiel':'Ablauf unter '+PLATFORM,  # ↳ Legt den Eintrag Szenario fest.
            'Kern':'Kernlauf unter '+PLATFORM,'Alt':'Früherer Kern unter '+PLATFORM,  # ↳ Legt den Eintrag Kern fest.
            'Bild':'3D-Ansicht im '+PLATFORM+'-Client','Register':'Registertest','Paket':'Archivprüfung unter '+PLATFORM,  # ↳ Legt den Eintrag Bild fest.
            'EXE':'Windows-Start und Neustart','Messung':'Bildzeiten unter '+PLATFORM,  # ↳ Legt den Eintrag EXE fest.
            'Morgenkern':'Sommermorgen im Kern unter '+PLATFORM,'Morgenspiel':'Sommermorgen in der entpackten EXE',  # ↳ Legt den Eintrag Morgenkern fest.
            'Morgenvergleich':'Kurzer Paarvergleich unter '+PLATFORM,  # ↳ Legt den Eintrag Morgenvergleich fest.
            'Mobilspiel':'Detailprobe und Spielende mit Vulkan Mobile unter Windows',  # ↳ Legt den Eintrag Mobilspiel fest.
            'Code':'Quellstelle, gesonderter Test offen'}  # ↳ Legt den Eintrag Code fest.
# Farm chronicle, distinctions, reputation, regular customers and the village show share one log with a
# full core and client run. It was written anew with the honours for breeding and staff, because they
# read the books of both systems and farm varieties take part in the show. Chronik-Linux.txt and
# Dorfschau-Linux.txt stay as the records of the earlier code.
LOG.update(Chronikkern='Sammlung6-Linux',Chronikspiel='Schwerpunkte-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Chronikkern='Kern',Chronikspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Chronikkern='Hofchronik und Dorfschau im vollständigen Linux-Kernlauf',Chronikspiel='Vollständiger Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# Guided first sale, the farm build-up after it and the daily line of the running farm: the full core
# run, the full client run and all help destinations share their own Linux log. It was written anew
# with the daily line. Einstieg-Linux.txt, Hofaufbau-Linux.txt and Kaufmenge-Linux.txt stay as the
# records of the earlier code.
LOG.update(Einstiegkern='Hofalltag-Linux',Einstiegspiel='Hofalltag-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Einstiegkern='Kern',Einstiegspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Einstiegkern='Einstieg, Hofaufbau und Hofalltag im Linux-Kern',Einstiegspiel='Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# Cause-effect chains drought, persistent rain and late frost: the complete core and client runs share
# their own Linux log. It was written anew with the frost chain, because all three chains share scarcity,
# prices and trust. Wirkungskette-Linux.txt and Wetterketten-Linux.txt stay as records of earlier code.
LOG.update(Kettenkern='Spaetfrost-Linux',Kettenspiel='Spaetfrost-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Kettenkern='Hitze-Linux',Kettenspiel='Hitze-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Kettenkern='Starkregen-Linux',Kettenspiel='Starkregen-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Kettenkern='Hagel-Linux',Kettenspiel='Hagel-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Kettenkern='Senken-Linux',Kettenspiel='Senken-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Kettenkern='Gewitterwarnung-Linux',Kettenspiel='Gewitterwarnung-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Kettenkern='Kern',Kettenspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Kettenkern='Vollständiger Linux-Kernlauf',Kettenspiel='Vollständiger Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# Music and soundscape: the full core run and the full client run share their own Linux log. It was
# written anew after the mixer fix. Klang-Linux.txt stays as the record of the earlier code.
LOG.update(Klangkern='Klangmessung-Linux',Klangspiel='Klangmessung-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Klangkern='Kern',Klangspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Klangkern='Klang und Hörmodell im Linux-Kern',Klangspiel='Linux-Client ohne Bild- und Tonausgabe')  # ↳ Ruft EVIDENCE.update auf.
# Direct actions at objects: catalogue in the core, world menu, markers and the break in the client.
LOG.update(Griffkern='Inspektor-Linux',Griffspiel='Inspektor-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Griffkern='Kern',Griffspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Griffkern='Handgriffe im Linux-Kern',Griffspiel='Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# Breeding: heredity, seed lots, crossing and the breeding book in the core, seed bank and bed panel in the client.
# The log was written anew with drought hardiness and the variety trial, as a complete core and client run.
# Zucht-Linux.txt stays as the record of the earlier code.
LOG.update(Zuchtkern='Geschmacksnachfrage-Linux',Zuchtspiel='Auslese-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Zuchtkern='Kern',Zuchtspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Zuchtkern='Züchtung im Linux-Kern',Zuchtspiel='Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# Buttons and interaction design: roles, states, tool bar, the briefs at the trigger and the format
# check run in the full client run of their own Linux log.
LOG.update(Schalterspiel="Sammlung8-Linux")  # ↳ Ruft LOG.update auf.
# Calmer windows: trade, graphics, atlas, chain cards and the village square changed in the client.
# Their client evidence follows the run of that package, the core evidence keeps its own run.
LOG.update(Kettenspiel='Fensterordnung-Linux',Zuchtspiel='Fensterordnung-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Kettenkern='Hagelnetz-Linux',Kettenspiel='Hagelnetz-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Kettenkern='Hitzewelle-Linux',Kettenspiel='Hitzewelle-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Kettenkern='Kuehlstrom-Linux',Kettenspiel='Kuehlstrom-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Kettenkern='Warnkette-Linux',Kettenspiel='Warnkette-Linux')  # ↳ Ruft LOG.update auf.
# Calm inspector: the village market, well, coop and kitchen panels changed in the client (Planner.cs).
LOG.update(Zuchtspiel='Inspektorordnung-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Schalterspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Schalterspiel='Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# Local wind field, plant mechanics and wind load: the complete core and client runs share their own
# Linux log, written anew with the plant mechanics. Wind-Linux.txt stays as the record of the earlier code.
LOG.update(Windkern='Pflanzenwind-Linux',Windkarte='Pflanzenwind-Linux')  # ↳ Ruft LOG.update auf.
EVIDENCE.update(Windkern='Ortswind und Windlast im Linux-Kern')  # ↳ Ruft EVIDENCE.update auf.
LOG.update(Windkern='Luftfracht-Linux',Windkarte='Luftfracht-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Windkern='Bodenfeuchte-Linux',Windkarte='Bodenfeuchte-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Windkern='Wiesenfeuchte-Linux',Windkarte='Wiesenfeuchte-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Windkern='Grasfeuchte-Linux',Windkarte='Grasfeuchte-Linux')  # ↳ Ruft LOG.update auf.
# Cost accounting: the complete core run and the complete client run share their own Linux log.
LOG.update(Betriebkern='Sammlung1-Linux',Betriebspiel='Liefervertrag-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Betriebkern='Kern',Betriebspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Betriebkern='Betriebsrechnung im Linux-Kern',Betriebspiel='Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# Cross-system logic check: the complete core run with OK LOGIKPRÜFUNG has its own Linux log.
LOG.update(Logikkern='Logikszenarien-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Logikkern='Teilschritt-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Logikkern='Integritaet-Preiswege-Linux')  # ↳ Ruft LOG.update auf.
LOG.update(Logikkern='Sammlung6-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Logikkern='Kern')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Logikkern='Systemübergreifende Logikprüfung im Linux-Kern')  # ↳ Ruft EVIDENCE.update auf.
LOG.update(Preiskern='Preisbindung-Dienst-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Preiskern='Kern')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Preiskern='Preiswege und Aufschlüsselungen im Linux-Kern')  # ↳ Ruft EVIDENCE.update auf.
LOG.update(Lagekern='Vertragslieferung-Linux',Lagespiel='Vertragslieferung-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Lagekern='Kern',Lagespiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Lagekern='Betriebsübersicht im Linux-Kern',Lagespiel='Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
LOG.update(Regelkern='Lagerregel-Linux',Regelspiel='Lagerregel-Linux')  # ↳ Ruft LOG.update auf.
# More crops from the plant catalogue: the complete core and client runs share their own Linux log.
LOG.update(Kulturkern='Kulturvielfalt-Linux',Kulturspiel='Kulturvielfalt-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Kulturkern='Kern',Kulturspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Kulturkern='Pflanzenkatalog im Linux-Kern',Kulturspiel='Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
LOG.update(Balancekern='Balancevarianten-Linux',Balancespiel='Balancevarianten-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Balancekern='Kern',Balancespiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Balancekern='Grundstückspreise im Linux-Kern',Balancespiel='Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# More fruit trees besides the apple: the complete core run shares its own Linux log.
LOG.update(Obstkern='Obstbaeume-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Obstkern='Kern')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Obstkern='Obstbäume im Linux-Kern')  # ↳ Ruft EVIDENCE.update auf.
# Resource register with integration quota: the complete core run shares its own Linux log.
LOG.update(Ressourcenkern='Ressourcenregister-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Ressourcenkern='Kern')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Ressourcenkern='Ressourcenregister im Linux-Kern')  # ↳ Ruft EVIDENCE.update auf.
# Tree fruit in the farm kitchen: the complete core run shares its own Linux log.
LOG.update(Baumobstkern='Baumobst-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Baumobstkern='Kern')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Baumobstkern='Baumobst in der Hofküche im Linux-Kern')  # ↳ Ruft EVIDENCE.update auf.
# Longer days (BP-004): clock, first sale at three speeds and the rest controls share one Linux log.
LOG.update(Tageskern='Tageslaenge-Linux',Tagesspiel='Sammlung4-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Tageskern='Kern',Tagesspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Tageskern='Uhr und erster Verkauf bei drei Tempi im Linux-Kern',Tagesspiel='Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
PROBE_TYPES.update(Regelkern='Kern',Regelspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Regelkern='Betriebsregeln im Linux-Kern',Regelspiel='Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
LOG.update(Ursachkern='Warumfragen-Linux',Ursachspiel='Warumfragen-Linux')  # ↳ Die Ursachen laufen im Lauf der Warum-Fragen mit, der die Seite Ursachen geändert hat.
PROBE_TYPES.update(Ursachkern='Kern',Ursachspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Ursachkern='Ursachen im Linux-Kern',Ursachspiel='Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
LOG.update(Warumkern='Warumfragen-Linux',Warumspiel='Warumfragen-Linux')  # ↳ Belegt die Warum-Fragen im Kern und im Hofbuch mit demselben Lauf.
PROBE_TYPES.update(Warumkern='Kern',Warumspiel='Spiel')  # ↳ Trennt die Rechnung der Antworten von der Bedienung im Hofbuch.
EVIDENCE.update(Warumkern='Acht Fragen auf zehn Höfen, jede Summe auf den Cent wie die Rechnung des Kerns, Spielstand unverändert und nach dem Laden gleich',Warumspiel='Reiter Betrieb, Antworten wie im Kern, Sprünge mit Rückweg, gemerkte Frage und Bedienflächen')  # ↳ Beschreibt den Umfang beider Belege.
ROOT = Path(__file__).resolve().parents[2]  # ↳ Setzt ROOT auf Path(__file__).resolve().parents[2…

def require(ok, message):  # ↳ Definiert die Funktion require
    if not ok:  # ↳ Prüft die Bedingung not ok
        raise ValueError(message)  # ↳ Bricht mit ValueError(message) ab.

def normal(text):  # ↳ Definiert die Funktion normal
    return re.sub(r'[^\w]+',' ',text.casefold()).strip()  # ↳ Liefert re.sub(r'[^\w]+',' ',text.casefold()).strip()

def source_data(root):  # ↳ Definiert die Funktion source_data
    data,_,_=historic_register(root)  # ↳ Die feste Prüfsumme gilt weiterhin für den vollständigen ursprünglichen Text.
    require(hashlib.sha256(data.encode()).hexdigest()=='bdf8ec8777e2ac6257ca1aa2da06a085aca4285227aca617f2df89d37188f2b3',  # ↳ Prüft die Voraussetzung hashlib.sha256(data.encode()).hexdigest()=='bdf8…
            'Historischer Stand geändert')  # ↳ Ergänzt source_data um 'Historischer Stand geändert')
    items={}  # ↳ Setzt items auf {}
    by_text=defaultdict(list)  # ↳ Setzt by_text auf defaultdict(list)
    for line in data.splitlines():  # ↳ Steuert die Schleife mit line in data.splitlines()
        if not re.match(r'^\| [EG]\d{2}-\d{4} \|',line):  # ↳ Prüft die Bedingung not re.match(r'^\| [EG]\d{2}-\d{4} \|',line)
            continue  # ↳ Springt zum nächsten Durchlauf.
        key,text,state,module,dependency,check=line[2:-2].split(' | ')  # ↳ Ergänzt source_data um key,text,state,module,dependency,che…
        code=key[0]+str(int(key[-4:]))  # ↳ Setzt code auf key[0]+str(int(key[-4:]))
        require(code not in items and text, 'Doppelte oder leere Quelle '+key)  # ↳ Prüft die Voraussetzung code not in items and text, 'Doppelte oder…
        items[code]=dict(id=key,title=text,old=state,part=module,dependency=dependency,test=check,ref='',note='')  # ↳ Setzt items[code] auf dict(id=key,title=text,old=state,p…
        by_text[normal(text)].append(code)  # ↳ Ergänzt source_data um by_text[normal(text)].append(code)
    require(Counter(code[0] for code in items)=={'G':992,'E':1234},'Quellumfang')  # ↳ Prüft die Voraussetzung Counter(code[0] for code in…
    return items,{refs[0]:refs for refs in by_text.values() if len({items[c]['old'] for c in refs})>1}  # ↳ Liefert items,{refs[0]:refs for refs in…

def rows(text):  # ↳ Definiert die Funktion rows
    for line in text.splitlines():  # ↳ Steuert die Schleife mit line in text.splitlines()
        if line.strip() and not line.startswith('#'):  # ↳ Prüft die Bedingung line.strip() and not line.startswith('#')
            yield line.split('|')  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.

# Delivery chain of the garden centre: lead times change the restock of every shelf, so the
# complete core and client runs share their own Linux log.
LOG.update(Lieferkern='Lieferkette-Linux',Lieferspiel='Lieferkette-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Lieferkern='Kern',Lieferspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Lieferkern='Lieferkette im vollständigen Linux-Kernlauf',Lieferspiel='Vollständiger Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
LOG.update(Angebotkern='Lieferanten-Linux',Angebotspiel='Lieferanten-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Angebotkern='Kern',Angebotspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Angebotkern='Angebotstage im vollständigen Linux-Kernlauf',Angebotspiel='Vollständiger Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# Pre-orders share the run of the offer days: both change what the garden centre books and shows.
LOG.update(Vorbestellkern='Lieferanten-Linux',Vorbestellspiel='Lieferanten-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Vorbestellkern='Kern',Vorbestellspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Vorbestellkern='Vorbestellung im vollständigen Linux-Kernlauf',Vorbestellspiel='Vollständiger Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
LOG.update(Markenspiel='Marken-Windows', Verbundkern='Verbund-Windows', Verbundspiel='Verbund-Windows')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Markenspiel='Spiel', Verbundkern='Kern', Verbundspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Markenspiel='Windows-Client mit OpenGL', Verbundkern='Verbund im Windows-Kern', Verbundspiel='Windows-Paket ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# Staff: contracts, shifts, wages and the work employees take on, in garden and stable, the planned sowing, the day planning and Mira's fixed days,
# have their own complete Linux run. Personal-Linux.txt stays as the record of the earlier code.
LOG.update(Personalkern='Arbeitsvorrang-Linux',Personalspiel='Arbeitsvorrang-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Personalkern='Kern',Personalspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Personalkern='Personal im vollständigen Linux-Kernlauf',Personalspiel='Vollständiger Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# The model choice of the Windows start script is checked with PowerShell in its own Linux run.
LOG.update(Startskript='Startskript-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Startskript='Paket')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Startskript='Startskript mit PowerShell 7 unter Linux')  # ↳ Ruft EVIDENCE.update auf.
# Bloom Intelligence: the complete Linux runs with scripted answers and the runs against real local language models keep separate logs.
LOG.update(KIkern='KI-Linux', KIspiel='KI-Linux', Modellkern='Sprachmodell-Linux', Modellspiel='Sprachmodell-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(KIkern='Kern', KIspiel='Spiel', Modellkern='Kern', Modellspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(KIkern='Vollständiger Linux-Kernlauf', KIspiel='Vollständiger Linux-Client ohne Bildausgabe',  # ↳ Ruft EVIDENCE.update auf.
                Modellkern='Echtes Sprachmodell im Linux-Kern', Modellspiel='Linux-Client mit echtem Sprachmodell')  # ↳ Setzt Modellkern auf 'Echtes Sprachmodell im…
# The single-line answer is measured again with real models in a log of its own.
LOG.update(Antwortkern='Modellantwort-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Antwortkern='Kern')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Antwortkern='Echtes Sprachmodell mit einzeiliger Antwort im Linux-Kern')  # ↳ Ruft EVIDENCE.update auf.
# The decision log kept with the farm is checked in the complete Linux run of the start script.
LOG.update(Protokollkern='Startskript-Linux', Protokollspiel='Startskript-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Protokollkern='Kern', Protokollspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Protokollkern='Entscheidungsprotokoll im vollständigen Linux-Kernlauf', Protokollspiel='Vollständiger Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# The small profile of the start script, chosen in the device window and run against the real model.
LOG.update(Kleinspiel='Kleinmodell-Linux', Kleinkern='Kleinmodell-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Kleinspiel='Spiel', Kleinkern='Kern')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Kleinspiel='Linux-Client mit Gemma 4 E2B aus dem Gerätefenster', Kleinkern='Gemma 4 E2B im Linux-Kern, Spielstand jeden Abend geladen')  # ↳ Ruft EVIDENCE.update auf.
# Dependency register with pinned versions, target framework and NuGet lock files (docs/Hofgarten/ABHAENGIGKEITEN.md). Since the tenth
# run after 1.1.0.0 every complete Linux run starts with this check, the log below is the first one with it.
LOG.update(Werkzeugkette='Werkzeugkette-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Werkzeugkette='Register')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Werkzeugkette='Abhängigkeitsregister und NuGet-Sperrdateien im Linux-Lauf')  # ↳ Ruft EVIDENCE.update auf.
# Floating values become euros the way .NET 8 to 10 did (Decimals.From, BP-069.01): the complete core run has its own log.
LOG.update(Dezimalkern='Dezimalumrechnung-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Dezimalkern='Kern')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Dezimalkern='Dezimalumrechnung im vollständigen Linux-Kernlauf')  # ↳ Ruft EVIDENCE.update auf.
# Grass and fern masks keep their alpha-test coverage per mip level (Godot 4.8, BP-101.09): complete client run has its own log.
LOG.update(Maskenspiel='Alphaabdeckung-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Maskenspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Maskenspiel='Vollständiger Linux-Client ohne Bildausgabe')  # ↳ Ruft EVIDENCE.update auf.
# BP-030.01: the geometry check runs in the full client, the saved layout,
# conversion and overnight comparison in the two dedicated garden runs.
LOG.update(Beetrahmen='Hochbeete-Linux',Beetkern='Hochbeete-Garten-Linux',Beetspiel='Hochbeete-Garten-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Beetrahmen='Spiel',Beetkern='Kern',Beetspiel='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Beetrahmen='Vollständiger Linux-Client ohne Bildausgabe',  # ↳ Ruft EVIDENCE.update auf.
                Beetkern='Gartenprobe im Linux-Kern',Beetspiel='Gartenprobe im Linux-Client ohne Bildausgabe')  # ↳ Setzt Beetkern auf 'Gartenprobe im…

# BP-015.01: paved farm lanes and the separately batched village surface.
LOG.update(Hofplatten='Hofplatten-Linux',Dorfstein='Hofplatten-Garten-Linux')  # ↳ Ruft LOG.update auf.
PROBE_TYPES.update(Hofplatten='Spiel',Dorfstein='Spiel')  # ↳ Ruft PROBE_TYPES.update auf.
EVIDENCE.update(Hofplatten='Vollständiger Linux-Client ohne Bildausgabe',  # ↳ Ruft EVIDENCE.update auf.
                Dorfstein='Gartenprobe im Linux-Client ohne Bildausgabe')  # ↳ Setzt Dorfstein auf 'Gartenprobe im Linux-Client ohne…

# Garten und Beetflächen. Die drei Spielstände haben eigene Prüfläufe.
for stage, log, kind in (  # ↳ Steuert die Schleife mit stage, log, kind in
        ('Gartenblatt','Gartenbluete','Spiel'), ('Blueten','Gartenbluete-Garten','Spiel'),  # ↳ Ergänzt rows um ('Gartenblatt','Gartenbluete','Spiel…
        ('Formkern','Beetformen','Kern'), ('Formspiel','Beetformen-Garten','Spiel'),  # ↳ Ergänzt rows um ('Formkern','Beetformen','Kern')…
        ('Mischkern','Mischkulturen','Kern'), ('Mischspiel','Mischkulturen-Garten','Spiel')):  # ↳ Ergänzt rows um ('Mischkern','Mischkulturen','Kern')…
    LOG[stage] = log + '-Linux'  # ↳ Setzt LOG[stage] auf log + '-Linux'
    PROBE_TYPES[stage] = kind  # ↳ Setzt PROBE_TYPES[stage] auf kind
    EVIDENCE[stage] = 'Linux-Kern' if kind == 'Kern' else 'Linux-Client ohne Bildausgabe'  # ↳ Setzt EVIDENCE[stage] auf 'Linux-Kern' if kind == 'Kern'…

LOG.update(Personalkern='Sammlung6-Linux',Personalspiel='Schichtende-Linux')  # ↳ Verknüpft die Proben für Überstunden vor Dienstschluss mit dem zugehörigen Linux-Lauf.

LOG.update(Griffkern='Beetgriff-Linux',Griffspiel='Beetgriff-Linux')  # ↳ Verknüpft die Proben für Gießen und Saatgewinnung am Beet mit dem zugehörigen Linux-Lauf.

LOG.update(Zuchtkern='Sammlung6-Linux',Zuchtspiel='Saatwahl-Linux')  # ↳ Verknüpft die Proben für Mehr Auswahl in der Saatgutbank mit dem zugehörigen Linux-Lauf.

LOG.update(Kettenkern='Frosthinweis-Linux',Kettenspiel='Frosthinweis-Linux',Einstiegkern='Frosthinweis-Linux',Einstiegspiel='Frosthinweis-Linux')  # ↳ Verknüpft die Proben für Frostwarnung in „Heute am Hof“ mit dem zugehörigen Linux-Lauf.

LOG.update(Rueckgabekern='Marktrueckgabe-Linux',Rueckgabespiel='Marktrueckgabe-Linux')  # ↳ Verknüpft die Proben für Unbenutzte Ware zurückbringen mit dem zugehörigen Linux-Lauf.
PROBE_TYPES.update(Rueckgabekern='Kern',Rueckgabespiel='Spiel')  # ↳ Trennt die Belegprüfung von der Bedienung am Schalter.
EVIDENCE.update(Rueckgabekern='Erstattung und Bestand im Linux-Kernlauf',Rueckgabespiel='Rückgabe im Linux-Client ohne Bildausgabe')  # ↳ Beschreibt die beiden automatisierten Rückgabeproben.

LOG.update(Luftspiel='WieseOhnePollendreiecke-Linux')  # ↳ Verknüpft die Windprobe und die zusätzliche Grafikprobe mit demselben Spielstand.
PROBE_TYPES.update(Luftspiel='Spiel')  # ↳ Die Proben prüfen den Godot-Client auf Linux.
EVIDENCE.update(Luftspiel='Umgebungsdetails im Linux-Client ohne Bildausgabe')  # ↳ Trennt die automatisierte Prüfung der Szene von einer Sichtprüfung.
# Sperlinge sitzen aufrecht (BP-103.05): Haltungsprobe aus jeder Klickfolge im Sammellauf 28.
LOG.update(Sperlingshaltung="Sammlung28-Linux")  # ↳ Die Haltungsprobe steht auf diesem Lauf.
PROBE_TYPES.update(Sperlingshaltung="Spiel")  # ↳ Sie läuft im Client am Ende der Grafikprüfung jeder Klickfolge.
EVIDENCE.update(Sperlingshaltung="Haltung der Sperlinge im Shader und ihre Nachrechnung an jedem Punkt des Modells, kein Punkt unter dem First, waagerecht im Flug, im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Haltungsprobe.

# Klares Glas wie im Zielbild (BP-021.04): Glasprobe aus der Grafikprobe im Sammellauf 32.
LOG.update(Klarglas="Sammlung32-Linux")  # ↳ Die Glasprobe steht auf dem Sammellauf 32 mit angehängter Grafikprobe.
PROBE_TYPES.update(Klarglas="Spiel")  # ↳ Sie läuft im Client in der Grafikprobe nach dem Pfützenhimmel.
EVIDENCE.update(Klarglas="Perlenregel und Deckkraft im Shader von Klarglas und Fensterglas, Nachrechnung der Perlengröße mit der echten Kamera auf jedem Glasdreieck des Gewächshauses in Start- und Nahansicht, im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Glasprobe.

# Klare Morgenluft wie im Zielbild (BP-103.03): Luftprobe aus der Grafikprobe im eigenen Lauf.
LOG.update(Klareluft="Klareluft-Linux")  # ↳ Die Luftprobe steht auf diesem Lauf mit angehängter Grafikprobe.
PROBE_TYPES.update(Klareluft="Spiel")  # ↳ Sie läuft im Client in der Grafikprobe nach dem Klarglas.
EVIDENCE.update(Klareluft="Tiefennebel mit klarer Nahzone, Nachrechnung des Nebelanteils wie im Godot-Shader mit der echten Kamera für jedes bepflanzte Beet der Startansicht, Vergleich mit dem früheren exponentiellen Nebel am Talrand, bei Nebel, Regen und Abenddunst, im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Luftprobe.

LOG.update(Pinselspiel='GartenpinselOval-Linux')  # ↳ Bindet die Pinselproben an den geprüften Spielcode.
PROBE_TYPES.update(Pinselspiel='Spiel')  # ↳ Kennzeichnet die Proben über die Eingabe des Clients.
EVIDENCE.update(Pinselspiel='Gartenpinsel und Anleitung im Linux-Client ohne Bildausgabe')  # ↳ Trennt die Eingabeprobe von der Sichtprüfung.

LOG.update(Bauspiel='Bauplanung-Linux')  # ↳ Bindet die neuen Bedienproben an den geprüften Spielcode.
PROBE_TYPES.update(Bauspiel='Spiel')  # ↳ Die Proben verwenden das tatsächliche Baumenü des Spiels.
EVIDENCE.update(Bauspiel='Kreisbogen, Drehpunkt und Kontexthilfe im Linux-Spiel')  # ↳ Kennzeichnet die neu geprüften Bauwerkzeuge.

LOG.update(Hoflebenspiel='Gartenleben-Linux')  # ↳ Bindet das Tierverhalten und die Kreditregeln an denselben geprüften Hof.
PROBE_TYPES.update(Hoflebenspiel='Spiel')  # ↳ Kennzeichnet die tatsächlich im Client nachgespielten Abläufe.
EVIDENCE.update(Hoflebenspiel='Wildbienen und Kreditregeln im Linux-Spiel')  # ↳ Nennt die im Protokoll geprüften Entscheidungen.

LOG.update(Kochspiel='Abfuellen-Linux')  # ↳ Herd, Rezeptprüfung und Kochplan wurden mit dem Abfüllen geändert und im selben Lauf erneut geprüft.
PROBE_TYPES.update(Kochspiel='Spiel')  # ↳ Verweist auf die im Client ausgeführten Arbeitsschritte.
EVIDENCE.update(Kochspiel='Gemeinsame Zutaten und eigene Obsternte im Linux-Spiel')  # ↳ Beschreibt die beiden neuen Abläufe am Herd.
LOG.update(Abfuellkern='Abfuellen-Linux', Abfuellspiel='Abfuellen-Linux')  # ↳ Kern und Bedienwege des Abfüllens im selben Linux-Lauf.
PROBE_TYPES.update(Abfuellkern='Kern', Abfuellspiel='Spiel')  # ↳ Trennt die Kernproben von der Bedienprobe in der Küche.
EVIDENCE.update(Abfuellkern='Glasheber, Einmachtrichter, Flaschenbürste und Preisschutz im Spielkern', Abfuellspiel='Zubehörkauf, Abkühlfläche, Restglas und Bürstgang über die Küchenansicht')  # ↳ Beschreibt die belegten Teilfunktionen BP-070.04 bis 070.06.

LOG.update(Pflanzspiel='Pflanzplatz-Linux')  # ↳ Bindet die Bedienprobe an den geprüften Hof.
PROBE_TYPES.update(Pflanzspiel='Spiel')  # ↳ Kennzeichnet den Weg über die Beetkarte im Client.
EVIDENCE.update(Pflanzspiel='Pflanzplätze und zwei Ernten im Linux-Spiel')  # ↳ Beschreibt die Probe zum freien Pflanzplatz.

LOG.update(Bauhilfe='Bauvergleich-Linux')  # ↳ Bindet den Vergleich von Auftrag und Eigenbau an den geprüften Baulauf.
PROBE_TYPES.update(Bauhilfe='Spiel')  # ↳ Ordnet Materialprüfung und Soforteinbau der Spielprobe zu.
EVIDENCE.update(Bauhilfe='Bauplanung und Kühltechnik im Linux-Spiel')  # ↳ Bezeichnet den Umfang des Baulaufs.

LOG.update(Flugprobe='Flugraum-Linux')  # ↳ Bindet den Abstand von Blüten zu Bauflächen an den Lauf mit Zaunbau und Rückbau.
PROBE_TYPES.update(Flugprobe='Spiel')  # ↳ Ordnet den Vergleich am bepflanzten Beet dem Spielablauf zu.
EVIDENCE.update(Flugprobe='Flugraum am Beet im Linux-Spiel')  # ↳ Kennzeichnet die Prüfung von Baukanten und Bestäubung.

LOG.update(Erntekalender='Ernteplan-Linux')  # ↳ Bindet alle Erntetage an die Probe mit zwölf Beeten.
PROBE_TYPES.update(Erntekalender='Spiel')  # ↳ Ordnet die Sprünge aus dem Ernteplan der Spielprobe zu.
EVIDENCE.update(Erntekalender='Erntetage im Hofbuch unter Linux')  # ↳ Kennzeichnet die Probe der Tagesmengen und der Bedienwege.

LOG.update(Wurzelraum='Wurzelraum-Linux')  # ↳ Bindet die Wurzelprobe an den Spielstand mit der neuen Standortsuche.
PROBE_TYPES.update(Wurzelraum='Spiel')  # ↳ Die Probe versetzt eine Pflanze in der geöffneten Spielwelt.
EVIDENCE.update(Wurzelraum='Wurzelraum, Platzsuche und Wuchs bei Nährstoffmangel unter Linux')  # ↳ Unterscheidet den Vergleich der Paare von der bisherigen Positionsprobe.

LOG.update(Sortimentkern="Sortiment-Linux",Sortimentspiel="Sortiment-Linux")  # ↳ Ordnet Sortiment, Kauf und Tagesabschluss dem gemeinsamen Lauf zu.
PROBE_TYPES.update(Sortimentkern="Kern",Sortimentspiel="Spiel")  # ↳ Trennt den Katalogtest vom geöffneten Hofatlas.
EVIDENCE.update(Sortimentkern="Kataloge, Werkzeuge, Regalorte und Tagesabschluss im Linux-Kern",Sortimentspiel="Hofatlas und Pflanzenbuch im Linux-Spiel")  # ↳ Unterscheidet die beiden Prüfebenen.
LOG.update(Frostplankern="Frostregel-Linux",Frostplanspiel="Frostregel-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Frostplankern="Kern",Frostplanspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Frostplankern="Frostschutz, Restfristen, Belegung, Preisgrundlage und Pflege",Frostplanspiel="Vlies, Vertragswochen und Düngung")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Hofausbaukern="Sammlung1-Linux",Hofausbauspiel="Hofausbau-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Hofausbaukern="Kern",Hofausbauspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Hofausbaukern="Kaufpreis, Kundengebot, gemischte Abholung und Vertragsbedarf",Hofausbauspiel="Mengen, Rampe, Morgenrunde, Hofbuch und Gebotsrechnung")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Vertragsbelegkern="Vertragsbeleg-Linux",Vertragsbelegspiel="Vertragsbeleg-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Vertragsbelegkern="Kern",Vertragsbelegspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Vertragsbelegkern="Vertragsbindung, Gebot, Warenabgang und Eigenkapital",Vertragsbelegspiel="Ladeschein, Kalender, Mischbeet und Beratung")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Regalgruppenkern="Regalgruppen-Linux",Regalgruppenspiel="Regalgruppen-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Regalgruppenkern="Kern",Regalgruppenspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Regalgruppenkern="Fachmarkt und Warenbestand beim Hofwechsel",Regalgruppenspiel="Regale mit ihren Sichtgrenzen vor und nach dem Laden")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Betriebsplanungkern="Sammlung1-Linux",Betriebsplanungspiel="Betriebsplanung-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Betriebsplanungkern="Kern",Betriebsplanungspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Betriebsplanungkern="Aufträge, Abholfolgen, Handel, Dorfbesuche und Modellzeiten",Betriebsplanungspiel="Bedienwege für Verträge, Preise, Haushalt, Saat und Modellgrenzen")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Kompostwegekern="Kompostwege-Linux",Kompostwegespiel="Kompostwege-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Kompostwegekern="Kern",Kompostwegespiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Kompostwegekern="Komposter und Düngung nach Tageswechsel",Kompostwegespiel="Herstellung getrennt von Werkzeug, Rechtsklick und Inspektor")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Gartentischkern="Sammlung6-Linux",Gartentischspiel="Gartenwahl-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Gartentischkern="Kern",Gartentischspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Gartentischkern="Lasur, Chargenbindung, Vase und Weg vom Haus zum Tisch",Gartentischspiel="Gestalten am Haus, Floristik, Tisch, Rückweg und Saatabholung")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Stuhlkern="Stuhlfarben-Linux",Stuhlspiel="Stuhlfarben-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Stuhlkern="Kern",Stuhlspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Stuhlkern="Stuhlanstrich, Teilabholung und Haltbarkeit am Abholabend",Stuhlspiel="Stuhlwahl, Pipette, Vertragswahl und Sprung zum Abendplan")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Feldkern="Feldpflege-Linux",Feldspiel="Feldpflege-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Feldkern="Kern",Feldspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Feldkern="Beetrahmen, Erntefahrt, Gießsperre, Hofrat, Kassenbeleg und Vertragsgüte",Feldspiel="Mindestgüte, Preisvergleich, Lieferlücke und Teilernte")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Farbkern="Sammlung6-Linux",Farbspiel="Farbwahl-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Farbkern="Kern",Farbspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Farbkern="Erntefrist nach Bewässerung, Schichtende, Verkaufsbelege und Vortagespreis",Farbspiel="Bezahlte Farben an Wand und Stuhl sowie erneute Sitzplatzprüfung")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Bedarfkern="Sammlung1-Linux",Bedarfspiel="Hofbedarf-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Bedarfkern="Kern",Bedarfspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Bedarfkern="Hoffläche, Vorrat zum nächsten Abholabend, Dienstfrist und Median.",Bedarfspiel="Ergebnisfenster, Verkaufsmenge, Rückweg zur Saat und F1 zur Geräteprobe.")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Marktzusagekern="Marktzusage-Linux")  # ↳ Bindet den gemeinsamen Fall an den vollständigen Linux-Lauf.
PROBE_TYPES.update(Marktzusagekern="Kern")  # ↳ Ordnet die Beratung mit Prüfdienst dem Kern zu.
EVIDENCE.update(Marktzusagekern="Widerruf der Marktberatung während einer manuell zugesagten Lieferung")  # ↳ Trennt die Modellfreigabe von der bereits bestätigten Lieferung.

LOG.update(Reiterspiel="Freigabe-1.4-Linux",Reiterkern="Freigabe-1.4-Linux")  # ↳ Bindet die neuen Nachweise an die vollständige Freigabeprüfung.
PROBE_TYPES.update(Reiterspiel="Spiel",Reiterkern="Kern")  # ↳ Trennt die Sitzplatzregel von der Bedienung im Spiel.
EVIDENCE.update(Reiterspiel="Reiter für Karte, Fachmarkt, Hofkasse und Gerät, Tastaturfokus und Sitzwahl",Reiterkern="Pausenplatz an zwei Terrassen und Schutz während der Pause")  # ↳ Beschreibt die belegten Fälle.

LOG.update(Schirmkern="Gartenschirm-Linux",Schirmspiel="Gartenschirm-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Schirmkern="Kern",Schirmspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Schirmkern="Schirmfarben, Gießkanne, abgebrochenes Gebot und Widerruf einer Gartenberatung",Schirmspiel="Stoff und Mast an zwei Terrassen sowie Wunschpreis, Gebot und Erlös je Gespräch")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Nachpruefungkern="Sammlung6-Linux",Nachpruefungspiel="Freigabe-1.4b-Linux")  # ↳ Bindet neue Nachweise an diesen Lauf.
PROBE_TYPES.update(Nachpruefungkern="Kern",Nachpruefungspiel="Spiel")  # ↳ Trennt Fachregeln und Bedienung.
EVIDENCE.update(Nachpruefungkern="Spielstände, Schicht, Versicherung, Vertragsstrafe, Rückgabe und Modellgrenzen",Nachpruefungspiel="Kassenstand, Stornierung, Gerätewechsel und Tastaturfokus")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Schutzkern="Hofschutz-Linux",Schutzspiel="Hofschutz-Linux")  # ↳ Bindet die ergänzenden Gegenproben an den vollständigen Lauf.
PROBE_TYPES.update(Schutzkern="Kern",Schutzspiel="Spiel")  # ↳ Trennt Berechnung und Anzeige.
EVIDENCE.update(Schutzkern="Dienstende, Überangebot, Lieferware, Saatplan und Hofrat",Schutzspiel="Pflanzenakte ohne Messwerte")  # ↳ Benennt die geprüften Abläufe.
LOG.update(Hofkern="Hofplanung-Linux",Hofspiel="Hofplanung-Linux")  # ↳ Bindet neue Nachweise zu Garten und Handel an denselben Spielstand.
PROBE_TYPES.update(Hofkern="Kern",Hofspiel="Spiel")  # ↳ Unterscheidet fachliche Gegenproben von den Bedienabläufen.
EVIDENCE.update(Hofkern="Belegungen, Preise, Fristen, Aussaat, Blattbefund und freie Ernte",Hofspiel="Pinsel, Saatplan, Beetverkauf und Wochenvorschau")  # ↳ Zeigt den Umfang der gemeinsamen Linux-Prüfung.
LOG.update(Nutzenkern="Sortimentsnutzen-Linux",Nutzenspiel="Sortimentsnutzen-Linux")  # ↳ Sichert den gemeinsamen Stand von Geräten, Saatzugang und Messwerten.
PROBE_TYPES.update(Nutzenkern="Kern",Nutzenspiel="Spiel")  # ↳ Trennt die Arbeitsraten von den Bedienwegen.
EVIDENCE.update(Nutzenkern="Fünf Feldwerkzeuge, feste Regalorte und Saatzugänge",Nutzenspiel="Hofatlas mit Standortwerten und Saatkauf im Fachmarkt")  # ↳ Benennt die Reichweite der beiden Proben.
LOG.update(Werkzeugstufenkern="Sammlung5-Linux")  # ↳ Bindet die Werkzeugstufen je Handgriff an ihren eigenen Linux-Lauf (BP-023.10).
PROBE_TYPES.update(Werkzeugstufenkern="Kern")  # ↳ Kauf, Abholung, Arbeitsrate und Aushilfe prüft der Spielkern.
EVIDENCE.update(Werkzeugstufenkern="Vierunddreißig Werkzeuge in bis zu vier Stufen, schnellstes Werkzeug ohne Doppelbonus, Laden, Doppelkauf und Aushilfe")  # ↳ Beschreibt den Umfang der Stufenprobe.
LOG.update(Geraetekern="Geraeteprofil-Linux",Geraetespiel="Geraeteprofil-Linux")  # ↳ Ordnet beide Geräteproben demselben Linux-Lauf zu.
PROBE_TYPES.update(Geraetekern="Kern",Geraetespiel="Spiel")  # ↳ Trennt die Grenzwerte von der Bedienung.
EVIDENCE.update(Geraetekern="Zeitgrenze, Dienstfehler und Speicherreserve mit Prüfuhr",Geraetespiel="Benchmark im Gerätefenster mit kontrollierten Antworten")  # ↳ Beschreibt die Messungen ohne echten Server.
LOG.update(Modellfreigabe='Modellfreigabe-Linux')  # ↳ Ordnet die kontrollierte Spielprobe dem Linux-Lauf zu.
PROBE_TYPES.update(Modellfreigabe='Spiel')  # ↳ Die Klicks durchlaufen das geöffnete Beratungsfenster.
EVIDENCE.update(Modellfreigabe='Pflanzenrat mit kontrollierten Antworten unter Linux und Softwaregrafik')  # ↳ Grenzt die Probe von einer echten Modellmessung ab.
LOG.update(Freibau='Freibau-Linux',Baukanten='Freibau-Linux')  # ↳ Ordnet Mausbedienung und geometrische Grenzproben demselben Spielstand zu.
PROBE_TYPES.update(Freibau='Spiel',Baukanten='Kern')  # ↳ Unterscheidet den Durchlauf im Spiel von der Kernprüfung.
EVIDENCE.update(Freibau='Bauen und Wege mit freien Mauspunkten im Linux-Spiel',Baukanten='Konturen, Zugang und Laden im Linux-Kern')  # ↳ Zeigt die Reichweite der beiden Belege im Register.

LOG.update(Feinpinselkern="Feinpinsel-Linux",Feinpinselspiel="Sammlung4-Linux")  # ↳ Bindet alle sechs Pinselproben an denselben Linux-Lauf.
PROBE_TYPES.update(Feinpinselkern="Kern",Feinpinselspiel="Spiel")  # ↳ Unterscheidet die Fachregeln von den Eingaben im Spiel.
EVIDENCE.update(Feinpinselkern="Pixelgrenzen, Belegung, Geländekosten und Laden",Feinpinselspiel="Strichbreite, Fensterwechsel, Beetauftrag und freie Geländespur")  # ↳ Benennt den geprüften Umfang beider Wege.
LOG.update(Freizeichnenkern="FreiesZeichnen-Linux",Freizeichnenspiel="Sammlung4-Linux")  # ↳ Belegt Fachregeln und Bedienung im selben Prüflauf.
PROBE_TYPES.update(Freizeichnenkern="Kern",Freizeichnenspiel="Spiel")  # ↳ Trennt die Berechnung von der tatsächlichen Bedienung.
EVIDENCE.update(Freizeichnenkern="Freie Konturen, Flächen und Baukosten",Freizeichnenspiel="Pinsel, Radierer und genaue Positionen")  # ↳ Benennt die geprüften Teile.

LOG.update(Wiesenbluetenspiel="Wiesenblueten-Linux", Wiesenbluetenkern="Wiesenblueten-Linux")  # ↳ Verknüpft Wiese, Saat, Pinsel und Boden mit dem gemeinsamen Linux-Lauf.
PROBE_TYPES.update(Wiesenbluetenspiel="Spiel", Wiesenbluetenkern="Kern")  # ↳ Trennt die Fachregeln für Saat, Beetvergleich und Wildsalat von den Proben im Spiel.
EVIDENCE.update(Wiesenbluetenkern="Wildsalat, Punktsaat mit anteiliger Ernte und Beetvergleich", Wiesenbluetenspiel="Wiesenblüten, Löwenzahn, Pinselfüllung, Saatpunkte, Dichte und Bodenkarten")  # ↳ Benennt die Probe im Spiel ohne persönliche Bildabnahme.
# Wiesenblumen in Horsten und Flecken (BP-101.02): Gartenproben, Mahd, Löwenzahn und Saatproben aus der Gartenprobe des Sammellaufs 28.
LOG.update(Blueten="Sammlung28-Linux", Wiesenbluetenspiel="Sammlung28-Linux")  # ↳ Die geänderten Blütenformen und Flecken stehen auf diesem Lauf.
EVIDENCE.update(Blueten="Horste und Flecken gleicher Art, vier Dichten, Wegbau und Mahd im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Gartenprobe.

LOG.update(Hofblickabstand="Hofblick-Linux")  # ↳ Belegt den Pflanzabstand in geteilten Beeten mit dem gesicherten Hofblick-Lauf.
PROBE_TYPES.update(Hofblickabstand="Kern")  # ↳ Die Probe vergleicht die Arbeitsaufträge vor und nach dem Laden.
EVIDENCE.update(Hofblickabstand="Punktsaat und Versetzen neben gesetzten Punkten und Reihen an beiden Teilungsachsen, einschließlich vorgemerkter Reihensaat, Übergabe und Laden")  # ↳ Bezieht den Nachbarbereich desselben Beetrahmens ein.

LOG.update(Mischpunktekern="Mischpunkte-Linux", Mischpunktespiel="Mischpunkte-Linux")  # ↳ Bindet die Mischsaat und die Auswahl der Pflegebereiche an den gemeinsamen Lauf.
PROBE_TYPES.update(Mischpunktekern="Kern", Mischpunktespiel="Spiel")  # ↳ Trennt die Regeln für Teilbeete von den Bedienproben.
EVIDENCE.update(Mischpunktekern="Gemeinsame Saatplanung mit getrennter Belegung und Ernte", Mischpunktespiel="Punktsaat mit zwei Kulturen und Auswahl ganzer Pflegebereiche")  # ↳ Beschreibt die Linux-Proben im Spiel ohne persönliche Bildabnahme.

LOG.update(Marktviertelkern="Marktviertel-Linux", Marktviertelspiel="Marktviertel-Linux")  # ↳ Bindet Ortswachstum und Marktbesuche an den gemeinsamen Linux-Lauf.
PROBE_TYPES.update(Marktviertelkern="Kern", Marktviertelspiel="Spiel")  # ↳ Trennt die Regeln für Wohnplätze von der Szene im Fachmarkt.
EVIDENCE.update(Marktviertelkern="Marktlagen, Ortsentwicklung und Spielstand", Marktviertelspiel="Weltstart, Minikarte, Wohnhäuser, Wege zum Fachmarkt und Kassenanzeige")  # ↳ Beschreibt die automatische Prüfung ohne persönliche Grafikabnahme.

LOG.update(Ratzugangspiel="GrasUndModell-Linux", Modelleinrichtungsspiel="GrasUndModell-Linux")  # ↳ Beide Fensterproben gehören zum selben Linux-Lauf.
PROBE_TYPES.update(Ratzugangspiel="Spiel", Modelleinrichtungsspiel="Spiel")  # ↳ Kennzeichnet ausschließlich die Bedienproben des Clients.
EVIDENCE.update(Ratzugangspiel="Freigabe und Entzug des Pflanzenrats", Modelleinrichtungsspiel="Einrichtungslogik ohne Windows-Installation oder Modellantwort")  # ↳ Begrenzt die Aussage der Proben auf den geprüften Weg.

LOG.update(Graskantenspiel="GrasUndModell-Linux", Ortsalltagkern="GrasUndModell-Linux", Namensfenster="GrasUndModell-Linux")  # ↳ Belegt Kontur und Ortsleben im gemeinsamen Lauf.
PROBE_TYPES.update(Graskantenspiel="Spiel", Ortsalltagkern="Kern", Namensfenster="Spiel")  # ↳ Hält Ortsregeln und Bedienprobe auseinander.
EVIDENCE.update(Graskantenspiel="Grasnarbe und Erde am freien Beet", Ortsalltagkern="Wege bei Wetterwechsel und gespeicherte Namen", Namensfenster="Namenswahl mit kontrollierter Antwort")  # ↳ Die Fensterprobe benötigt kein laufendes Sprachmodell.

LOG.update(Punktwahlkern="Punktwahl-Linux", Punktwahlspiel="Punktwahl-Linux")  # ↳ Bindet neue und wiederholte Prüfungen an diesen Stand.
PROBE_TYPES.update(Punktwahlkern="Kern", Punktwahlspiel="Spiel")  # ↳ Unterscheidet Namensvorgaben und Bedienwege.
EVIDENCE.update(Punktwahlkern="Ortsbedarf und Vorgaben für Ortsnamen und Vornamen", Punktwahlspiel="Objektauswahl, Messpunkt, Erdsaum und Ortsanzeige")  # ↳ Die Fensterprobe verwendet kontrollierte Antworten.

LOG.update(Sockelgras="Sockelgras-Linux")  # ↳ Bindet die Maskenprüfung an den zugehörigen Spielcode.
PROBE_TYPES.update(Sockelgras="Spiel")  # ↳ Die Probe nutzt die Weltanzeige ohne Bildausgabe.
EVIDENCE.update(Sockelgras="Grasnarbe am Lampenfuß und Beetrand")  # ↳ Geprüft sind Lage und freie Zwischenfläche.

LOG.update(Hofhilfekern="Hofhilfe-Linux", Hofhilfespiel="Hofhilfe-Linux")  # ↳ Bindet alle Proben der Hofhilfe an den gemeinsamen Stand.
PROBE_TYPES.update(Hofhilfekern="Kern", Hofhilfespiel="Spiel")  # ↳ Trennt die fachliche Gegenprobe vom tatsächlichen Bedienweg.
EVIDENCE.update(Hofhilfekern="Testhöfe, Hofhilfe und Übergaben", Hofhilfespiel="Kreuzung schützen, Saat prüfen und Kühlcharge finden")  # ↳ Nennt die getrennt geprüften Änderungen.

LOG.update(Bewuchsvergleichkern="Spielgefuehl-Linux")  # ↳ Der Saisonvergleich gehört zum selben Prüfpaket.
PROBE_TYPES.update(Bewuchsvergleichkern="Kern")  # ↳ Die Höfe laufen ohne Spieloberfläche.
EVIDENCE.update(Bewuchsvergleichkern="Bewuchs und bytegleiche Spielstände an den Saisonwechseln")  # ↳ Die Prüfung vergleicht den durchlaufenden Hof mit der neu geladenen Kopie.

LOG.update(Abholplankern="Hofpreise-Linux", Abholplanspiel="Hofpreise-Linux")  # ↳ Beide Abholproben stammen aus dem Hofpreislauf.
PROBE_TYPES.update(Abholplankern="Kern", Abholplanspiel="Spiel")  # ↳ Vertragsrechnung und Bedienweg getrennt prüfen.
EVIDENCE.update(Abholplankern="Abholmenge und Rest am Folgeabend nach Laden", Abholplanspiel="Drei Abholabende im Saatplan bei 120 % Schrift")  # ↳ Die Vorschau liefert keine Ware aus.

LOG.update(Sortenanzeigespiel="Gasthauswahl-Linux")  # ↳ Beide Sortenproben gehören zur Prüffassung der Gasthauswahl.
PROBE_TYPES.update(Sortenanzeigespiel="Spiel")  # ↳ Die Anzeigen werden über die Bedienelemente im Spiel geprüft.
EVIDENCE.update(Sortenanzeigespiel="Herkunft der Ware am Hofstand und Sortenanzeige im Ladeschein")  # ↳ Der bloße Vergleich reserviert keine Ware.

LOG.update(Versetzenkern="Gasthauswahl-Linux")  # ↳ Der Personaltest gehört zum selben gesicherten Lauf wie die Gasthauswahl.
PROBE_TYPES.update(Versetzenkern="Kern")  # ↳ Die Probe vergleicht Bauvorschau und Bau direkt im Spielkern.
EVIDENCE.update(Versetzenkern="Gewächshaus bei übergebener Aussaat, alter Eingang und Freigabe nach Auftragsstopp")  # ↳ Der Vergleich umfasst zwei Phasen und einen geladenen Hof.

LOG.update(Hofblickhandel="Hofblick-Linux", Hofblickverkauf="Hofblick-Linux")  # ↳ Alle vier Prüfungen verwenden denselben gesicherten Quellstand.
PROBE_TYPES.update(Hofblickhandel="Kern", Hofblickverkauf="Spiel")  # ↳ Die Preisbindung wird im Kern und der Terminhinweis im Handelsfenster geprüft.
EVIDENCE.update(Hofblickhandel="Preisbindung über Mitternacht bei gleichzeitiger Vertragsabholung derselben Ware", Hofblickverkauf="Markt und Hofstand, Voll- und Teilabholung, erneute Prüfung von Kürzung und Vertragslücke")  # ↳ Die Vorschau bucht keinen Verkauf.

LOG.update(Hofblicksaat="Hofblick-Linux", Hofblicksaatspiel="Sammlung4-Linux")  # ↳ Die Kernprobe bleibt im Hofblick-Lauf, die Clientprobe gießt seit Kreuzungsrang-Vlies zuerst den Spender.
PROBE_TYPES.update(Hofblicksaat="Kern", Hofblicksaatspiel="Spiel")  # ↳ Die Zielauswahl im Kern und die Tastatureingaben im Spiel sind getrennte Nachweise.
EVIDENCE.update(Hofblicksaat="Bestäubte Erbse nach Laden mit einer Restnacht, freier Saatwahl ohne Buchung, vollem Saatlager und vorgemerktem Auftrag")  # ↳ Der Ladevergleich gilt für die reife Mutter und den Auftrag.
EVIDENCE.update(Hofblicksaatspiel="SeedHintKeys prüft bei 120 % Schrift, dass der trockene nachwachsende Spender der Saatreife vorgeht, dann den Hofhinweis, eine überholte Wahl, die Lagersperre ohne Schlafpfeil und den Weg mit F6, Tab und Eingabe zum Mutterbeet ohne Auftrag")  # ↳ Das Öffnen der Beetansicht löst keine Saatgewinnung aus.

LOG.update(Hofblickschicht="Sammlung6-Linux")  # ↳ Die Prüfung nutzt den gesicherten Hofblick-Lauf.
PROBE_TYPES.update(Hofblickschicht="Kern")  # ↳ Die Zuteilung läuft über reguläre Befehle im Spielkern.
EVIDENCE.update(Hofblickschicht="Volle Auftragsliste, Brunnenweg und einmalige Einlagerung nach vorzeitigem Schichtende")  # ↳ Der Füllweg ist keine weitere zugeteilte Arbeit.

LOG.update(Hofblickpunkt="Hofblick-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Hofblick zu.
PROBE_TYPES.update(Hofblickpunkt="Spiel")  # ↳ Prüft die Bedarfsanzeige und den Rückweg zum eigenen Beet im Spiel.
EVIDENCE.update(Hofblickpunkt="Saatbedarf je Kultur, Einkauf und Rückweg zum gemerkten Entwurf in derselben Sitzung")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Hofblickposten="Hofblick-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Hofblick zu.
PROBE_TYPES.update(Hofblickposten="Kern")  # ↳ Prüft die tatsächlich verfügbare Saat je Posten.
EVIDENCE.update(Hofblickposten="Postenwahl und gebundene Portionen bei der Punktsaat vor und nach Laden und Storno")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Solarspeicher="Solarhof-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Solarhof zu.
PROBE_TYPES.update(Solarspeicher="Kern")  # ↳ Prüft die Energiebilanz des Schuppens.
EVIDENCE.update(Solarspeicher="Anschaffung, Tagesabschluss, wirksame Ladung und Stromlimit bei zwei Regentagen")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Solarkasse="Sammlung1-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Solarhof zu.
PROBE_TYPES.update(Solarkasse="Kern")  # ↳ Prüft die zugehörigen Anlagen an zwei Standorten.
EVIDENCE.update(Solarkasse="Kauf, Restwert und Neueinbau am selben Tag, Übernahme und Zuordnung der Anlagen")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Solarkarte="Solarhof-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Solarhof zu.
PROBE_TYPES.update(Solarkarte="Kern")  # ↳ Prüft den Eintrag mit eigenen Voraussetzungen.
EVIDENCE.update(Solarkarte="Karte und gültige Werte für Preis und Kapazität des Speichers")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Solarspiel="Solarhof-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Solarhof zu.
PROBE_TYPES.update(Solarspiel="Spiel")  # ↳ Prüft die Bedienung im Kühlfenster mit großer Schrift.
EVIDENCE.update(Solarspiel="Speicher am eigenen Solardach kaufen, Strom aufheben oder zum Kühlen verwenden und wieder laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Reihenabstand="ReihenUndAbholung-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf ReihenUndAbholung zu.
PROBE_TYPES.update(Reihenabstand="Kern")  # ↳ Prüft die Reihenfolge der beiden Saatwege.
EVIDENCE.update(Reihenabstand="Manueller Einzelpunkt vor der Reihensaat mit Vormerkung, Abbruch, Laden und Freigabe am Mindestabstand")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Saatabstand="ReihenUndAbholung-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf ReihenUndAbholung zu.
PROBE_TYPES.update(Saatabstand="Kern")  # ↳ Prüft den Rückweg zur Saat nach einer Änderung am Nachbarbeet.
EVIDENCE.update(Saatabstand="Tageshilfe, Absatz und Entwurf an der Abstandsgrenze mit freier Punktsaat")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Hausmenge="ReihenUndAbholung-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf ReihenUndAbholung zu.
PROBE_TYPES.update(Hausmenge="Kern")  # ↳ Prüft die Zuordnung vor dem Laden eines Vertrags.
EVIDENCE.update(Hausmenge="Abnehmer, Menge, Ware, Güte und genau ein Hausbeleg am zugehörigen Abend")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Nachbarwirkung="ReihenUndAbholung-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf ReihenUndAbholung zu.
PROBE_TYPES.update(Nachbarwirkung="Kern")  # ↳ Prüft Preis und Nachricht gemeinsam.
EVIDENCE.update(Nachbarwirkung="Nachbarlieferung auf einem freien Markt, an der Preisgrenze und bei Festpreis")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Marktfrist="ReihenUndAbholung-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf ReihenUndAbholung zu.
PROBE_TYPES.update(Marktfrist="Spiel")  # ↳ Prüft die Entscheidung im Fenster Kaufanfragen.
EVIDENCE.update(Marktfrist="Anzeige der Vertragslücke vor der Freigabe und getrennte Buchung von Marktanfrage und Hausabholung")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Pumpenstrom="Solarpumpe-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Solarpumpe zu.
PROBE_TYPES.update(Pumpenstrom="Kern")  # ↳ Prüft die Reichweite und beide Verbrauchszähler.
EVIDENCE.update(Pumpenstrom="Druckaufbau, Mindestreserve und Ladung nach der Kühlung bei drei Radieschenbeeten und zwei Kannen Wasser")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Pumpenschutz="Sammlung6-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Solarpumpe zu.
PROBE_TYPES.update(Pumpenschutz="Kern")  # ↳ Prüft Stationsprogramm und Rückbau.
EVIDENCE.update(Pumpenschutz="Ungültige Anschlüsse, Grenzwerte und Tageszähler, Abriss beider Anlagenteile und erneute Installation")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Pumpenspiel="Solarpumpe-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Solarpumpe zu.
PROBE_TYPES.update(Pumpenspiel="Spiel")  # ↳ Prüft den Weg vom Stationsentwurf in die Kühltechnik und zurück.
EVIDENCE.update(Pumpenspiel="Zwei Reiter bei großer Schrift, freie Restladung, Stufenvergleich, Übernahme, Laden, Versetzen und fünf Liter auf acht Meter")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Abholstartkern="Abholbeginn-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Abholbeginn zu.
PROBE_TYPES.update(Abholstartkern="Kern")  # ↳ Prüft die fünf Vorlaufzeiten.
EVIDENCE.update(Abholstartkern="Vier zusätzliche Vorläufe mit je 22 Folgen, Verderb, Teilmenge und wöchentlicher Abschluss mit Bonus")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Abholkasse="Abholbeginn-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Abholbeginn zu.
PROBE_TYPES.update(Abholkasse="Kern")  # ↳ Prüft die erste wirksame Strafe und den offenen Kredit.
EVIDENCE.update(Abholkasse="Eine Warnung je Tag ab Tag fünf, Ausfall am siebten und achten Abend vor der Kreditrate")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Abholbindung="Sammlung1-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Abholbeginn zu.
PROBE_TYPES.update(Abholbindung="Kern")  # ↳ Vergleicht Preisbeleg, Vertragsbeginn und Teilzahlungen.
EVIDENCE.update(Abholbindung="Vorlauf, alte Zusage, Gefahr in der Übersicht und geänderter Teilbeleg beim Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Abholwahl="Abholbeginn-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Abholbeginn zu.
PROBE_TYPES.update(Abholwahl="Spiel")  # ↳ Prüft das Einstellen der ersten Abholung im Dorfhandel.
EVIDENCE.update(Abholwahl="Radieschen an Tag sechs oder sieben, erneute Freigabe und nächster Termin nach Laden bei 120 Prozent Schrift")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Weltwetterkern="Weltwetter-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Weltwetter zu.
PROBE_TYPES.update(Weltwetterkern="Kern")  # ↳ Vergleicht die tatsächlichen Wetterfolgen der Höfe.
EVIDENCE.update(Weltwetterkern="Welt 263 mit und ohne Gießen, Vergleichswelt 9331, Vorhersage, Jahreszeiten, Laden und bisherige Regel")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Weltwetterspiel="Weltwetter-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Weltwetter zu.
PROBE_TYPES.update(Weltwetterspiel="Spiel")  # ↳ Prüft die aktive Wahl beim Neustart und nach dem Laden.
EVIDENCE.update(Weltwetterspiel="Abbruch und Neuöffnung, neue Zahl, Wahl auf zwei Speicherplätzen und beide Regeln beim Laden mit großer Schrift")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Sortenwunschkern="Sortenwunsch-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Sortenwunsch zu.
PROBE_TYPES.update(Sortenwunschkern="Kern")  # ↳ Prüft die Ernte im Folgejahr am Gasthaus.
EVIDENCE.update(Sortenwunschkern="Wiederanbau einer umbenannten Erbsensorte, Angebot bis Tag 42, belegte Zahlungen und Rückfahrt")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Sortenwunschspiel="Sortenwunsch-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Sortenwunsch zu.
PROBE_TYPES.update(Sortenwunschspiel="Spiel")  # ↳ Prüft die Speisekarte im Folgejahr.
EVIDENCE.update(Sortenwunschspiel="Frist, fehlende Ware, Chargenwechsel, Vertragswarnung und bestätigte Fahrt mit 120 Prozent Schrift")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Linienbeleg="Sortenwunsch-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Sortenwunsch zu.
PROBE_TYPES.update(Linienbeleg="Kern")  # ↳ Prüft die Zuordnung zur tatsächlich verladenen Erbse.
EVIDENCE.update(Linienbeleg="Zwei Linien mit gleichem Preis, Austausch vor Versand und Übergabe, Rückkehr und alte Ladescheine ohne Sortenangabe")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Schirmmusterkern="Terrassendetails-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Terrassendetails zu.
PROBE_TYPES.update(Schirmmusterkern="Kern")  # ↳ Prüft die geänderte Stofffläche je Entwurf.
EVIDENCE.update(Schirmmusterkern="Drei Muster und vier Farben in 2304 Vergleichen, Kosten, Vorlage, zwei Schirme und Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Schirmmusterspiel="Terrassendetails-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Terrassendetails zu.
PROBE_TYPES.update(Schirmmusterspiel="Spiel")  # ↳ Prüft die drei Aufteilungen im Terrassenmodell.
EVIDENCE.update(Schirmmusterspiel="Farbe und Kontrast, Wechsel, Paare, Hälften und Volant an zwei Tischen, Abbruch, Übernahme und Laden bei 120 Prozent Schrift")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Kennzeichenkern="Terrassendetails-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Terrassendetails zu.
PROBE_TYPES.update(Kennzeichenkern="Kern")  # ↳ Prüft die getrennte Benennung eigener Stücke.
EVIDENCE.update(Kennzeichenkern="Eigene und fremde Objekte, Namen, Farbe, Zeichen, Versetzen, Abbau, Laden und ungültige Einträge")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Kennzeichenspiel="Terrassendetails-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Terrassendetails zu.
PROBE_TYPES.update(Kennzeichenspiel="Spiel")  # ↳ Prüft die Wahl gleich benannter Einzelteile im Spiel.
EVIDENCE.update(Kennzeichenspiel="Inspektor, Objektkarte und Suche bei 120 Prozent Schrift, Teilwechsel, Abbruch, Fokus, Entfernen und Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Kennzeichenbeet="Terrassendetails-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Terrassendetails zu.
PROBE_TYPES.update(Kennzeichenbeet="Kern")  # ↳ Verfolgt beide Teile eines Beets.
EVIDENCE.update(Kennzeichenbeet="Zwei Namen auf geteilten 16 m² und der ursprüngliche Name nach dem Zusammenlegen")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Kennzeichenweg="Terrassendetails-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Terrassendetails zu.
PROBE_TYPES.update(Kennzeichenweg="Kern")  # ↳ Unterscheidet die Wegstücke bei der Rücknahme.
EVIDENCE.update(Kennzeichenweg="Gleich benannte Anschlüsse auf Erde und Pflaster, Rücknahme und Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Stuhllagekern="Terrassendetails-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Terrassendetails zu.
PROBE_TYPES.update(Stuhllagekern="Kern")  # ↳ Prüft die unabhängige Stellung beider Terrassenstühle.
EVIDENCE.update(Stuhllagekern="Freier Platz an beiden Tischseiten, Sperre am Kübel, Fußraum und Zugang, Versetzen der Gruppe, Kennzeichen, Laden und Einzelrückstellung")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Stuhllagespiel="Terrassendetails-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Terrassendetails zu.
PROBE_TYPES.update(Stuhllagespiel="Spiel")  # ↳ Verfolgt das gewählte Möbelstück bis zur Sitzpause.
EVIDENCE.update(Stuhllagespiel="Millimeter und Drehwinkel am Tisch, Vorschau, Antritt, Abbruch, Übernahme, Sperre, Laden und Aufstehen bei 120 Prozent Schrift")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Stuhlpunkttest="Terrassendetails-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Terrassendetails zu.
PROBE_TYPES.update(Stuhlpunkttest="Spiel")  # ↳ Prüft die direkte Platzwahl für den einzelnen Stuhl.
EVIDENCE.update(Stuhlpunkttest="Klick auf gedrehte Terrasse, Millimeterposition, Zahlenfeld, unzulässiger Platz, Rücknahme, Übernahme und Pause")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Saatmarktkern="SaatundErnte-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf SaatundErnte zu.
PROBE_TYPES.update(Saatmarktkern="Kern")  # ↳ Prüft die freien Bestände, den Kurs und die Ortsvorräte.
EVIDENCE.update(Saatmarktkern="Zwei Güten, erste Marktpreise vor und nach Verkauf, Kühlware und unverbindliche Anfrage vor und nach dem Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Saatmarktspiel="SaatundErnte-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf SaatundErnte zu.
PROBE_TYPES.update(Saatmarktspiel="Spiel")  # ↳ Prüft die unverbindliche Absatzvorschau und den Rückweg.
EVIDENCE.update(Saatmarktspiel="Sechs Erbsen, zwei offen, dann keine offen und nach Abbruch wieder zwei bei großer Schrift")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Saatmengenspiel="SaatundErnte-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf SaatundErnte zu.
PROBE_TYPES.update(Saatmengenspiel="Spiel")  # ↳ Prüft eine zu geringe Planmenge bei passender Frist und Güte.
EVIDENCE.update(Saatmengenspiel="Ein Radieschen zur Anfrage über zwei, freie Ware, Marktverkauf und Vertragsbedarf bei 120 Prozent")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Kreuzungsrestkern="Sammlung1-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf SaatundErnte zu.
PROBE_TYPES.update(Kreuzungsrestkern="Kern")  # ↳ Verfolgt den Abbruch vor und nach dem ersten Korb.
EVIDENCE.update(Kreuzungsrestkern="Vier von zehn Erbsen, bestätigte Ernte, Abbruch, Laden, Tageshinweis und Morgenrunde")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Kreuzungsrestspiel="SaatundErnte-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf SaatundErnte zu.
PROBE_TYPES.update(Kreuzungsrestspiel="Spiel")  # ↳ Prüft die Bedienung am teilweise abgeernteten Beet.
EVIDENCE.update(Kreuzungsrestspiel="Zwei Nächte warten, Laden und Ernten ohne irreführendes Saatangebot bei großer Schrift")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Kuehlwechselschutz="SaatundErnte-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf SaatundErnte zu.
PROBE_TYPES.update(Kuehlwechselschutz="Spiel")  # ↳ Prüft die Freigabe vom sichtbaren Standort bis zur Eingabe.
EVIDENCE.update(Kuehlwechselschutz="Alte Kühlgrenze, Stufe, Vergleich und Dachkauf nach Schuppen-, Reiter- oder Hofwechsel gesperrt")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Kuehlreiterfenster="SaatundErnte-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf SaatundErnte zu.
PROBE_TYPES.update(Kuehlreiterfenster="Spiel")  # ↳ Prüft die getrennten Wege im Kühlraum.
EVIDENCE.update(Kuehlreiterfenster="Zwei Schuppen, drei Reiter, Rückbauabbruch und Rückkehr ohne Buchung")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Anfragerueckkehr="SaatundErnte-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf SaatundErnte zu.
PROBE_TYPES.update(Anfragerueckkehr="Spiel")  # ↳ Prüft das Handelsangebot nach der Dorfansicht.
EVIDENCE.update(Anfragerueckkehr="Preis, Ziel, Anfrage, Saatmenge, Tragkraft und erneute Sperre am Hofstand")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Leererntefenster="SaatundErnte-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf SaatundErnte zu.
PROBE_TYPES.update(Leererntefenster="Spiel")  # ↳ Hält die Kultur beim Wechsel zur Preiskurve fest.
EVIDENCE.update(Leererntefenster="Erbsenbeet ohne freie Ware, Preise, Liefervertrag und ausdrückliche Wahl einer anderen Charge")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Einzelstuhl="Greifpunkt-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(Einzelstuhl="Spiel")  # ↳ Belegt den direkten Weg vom getroffenen Möbel zur eigenen Karte.
EVIDENCE.update(Einzelstuhl="Sitzfläche, Lehne, Schirm und Kennzeichen, Übertragung per Pipette und Rückweg bei 120 Prozent Schrift")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Direktsitz="Greifpunkt-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(Direktsitz="Kern")  # ↳ Prüft die getrennte Belegung ohne Wechsel der Vorgabe.
EVIDENCE.update(Direktsitz="Einmalige Wahl, Unterbrechung, Zugang, Erholung, Tischzuordnung und alte Pause vor und nach Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Sitzklick="Greifpunkt-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(Sitzklick="Spiel")  # ↳ Verbindet Sitzkarte und tatsächliche Pose der Figur.
EVIDENCE.update(Sitzklick="Weltklick bei Regen und freiem Himmel, Sperre, Doppelklick, Sitzhaltung, Laden und nächste reguläre Pause")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Platzvergleich="Greifpunkt-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(Platzvergleich="Kern")  # ↳ Prüft die freien Bauarten an vorgegebenen Koordinaten.
EVIDENCE.update(Platzvergleich="Elf Einzeltypen an je sechs Positionen, Haus, Leuchtenkante, 1 cm Überschneidung, neun Strecken und Buchungen vor und nach Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Fokusgriff="Sammlung4-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(Fokusgriff="Spiel")  # ↳ Prüft bei einem simulierten Fokusverlust den Entwurf und die Pause.
EVIDENCE.update(Fokusgriff="Fokusverlust nach und während des Ziehens am gedrehten Schuppen, eine bewusste Freigabe")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Terrassenziel="Greifpunkt-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(Terrassenziel="Spiel")  # ↳ Kehrt aus der Sitzplatzgestaltung zum ursprünglichen Entwurf zurück.
EVIDENCE.update(Terrassenziel="Abbruch mit und ohne Vorschlag, Escape, 17 Grad, Lage, Kamera und unveränderter Hof")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Kuehlhinweis="Greifpunkt-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(Kuehlhinweis="Spiel")  # ↳ Vergleicht die Kurzhilfe mit dem gewählten Schuppen.
EVIDENCE.update(Kuehlhinweis="Zwei Ausbaustände, Betrieb, Solardach, Verschleiß und Rückbau")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(FreierGriff="Greifpunkt-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(FreierGriff="Spiel")  # ↳ Prüft die gegriffene Stelle beim Ziehen über Zellgrenzen.
EVIDENCE.update(FreierGriff="Hofstand vor dem Bau und beim Versetzen, Zentimeterkorrektur, Kollision, Escape, Leiste, Prüfung nach Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Leuchtengriff="Greifpunkt-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(Leuchtengriff="Spiel")  # ↳ Prüft Gelände, Kamera und Ladevorgang während des Ziehens.
EVIDENCE.update(Leuchtengriff="Leuchte auf 40 cm Plateau, zwei Blickwinkel und Entfernungen, Rechtsklick und Laden während der Bewegung")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Abbruchgriff="Greifpunkt-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(Abbruchgriff="Spiel")  # ↳ Verwirft ausstehende Bestätigungen nach dem Abbruch.
EVIDENCE.update(Abbruchgriff="Eigenbau, Auftrag, Versetzen und Eingabetaste warten auf die neue Vorschau")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Schuppengriff="Greifpunkt-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(Schuppengriff="Spiel")  # ↳ Prüft die freie Lage beim Einstieg aus der Kühltechnik.
EVIDENCE.update(Schuppengriff="Schuppen um zwölf Grad gedreht, versetzter Griff, Abbruch, Übernahme, einmaliger Baupreis und Lager nach Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Zaunformkern="Greifpunkt-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Greifpunkt zu.
PROBE_TYPES.update(Zaunformkern="Kern")  # ↳ Sichert das anteilig bezahlte Stück einer freien Zaunlinie.
EVIDENCE.update(Zaunformkern="Freie Strebe, Wegsperre, anteiliger Preis, Rücknahme, Laden und Versetzen im Raster")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Sitzpaar="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Sitzpaar="Spiel")  # ↳ Prüft zwei gleich benannte Stühle mit gemeinsamem Antritt.
EVIDENCE.update(Sitzpaar="Eigene Karten, Linksklick, Rechtsklick, Doppelklick, Abbruch, Schirm und Sitzkennung bei 100 und 120 Prozent Schrift")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Stuhlwiese="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Stuhlwiese="Kern")  # ↳ Prüft die getrennten Standorte und die Rückkehr.
EVIDENCE.update(Stuhlwiese="Zwei Stühle, Zugang, Sperren, Abbruch, alter Hof, keine weitere Anschaffung und Laden während der Pause")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Stuhlbindung="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Stuhlbindung="Kern")  # ↳ Bindet den Sitzauftrag an seinen aktuellen Gartenplatz.
EVIDENCE.update(Stuhlbindung="Zwei Stühle mit gemeinsamem Zugang, Einzelwahl, bevorzugter Platz, Standortbindung, Abbruch und Platztausch nach dem Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Stuhlwert="Sammlung6-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Stuhlwert="Kern")  # ↳ Prüft die Restwertbuchung am Tagesende.
EVIDENCE.update(Stuhlwert="Abgebauter Hofstand, fremde Anlagenkennung am Stuhl gesperrt und Restwert nach dem Laden genau einmal ausgebucht")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Wiesensitz="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Wiesensitz="Spiel")  # ↳ Verfolgt den tatsächlich angeklickten Gartenstuhl.
EVIDENCE.update(Wiesensitz="Weltklick, Ziehen, Drehung, freie Position, Kamera, Kennzeichen, Suche, Sitzen und Rückkehr")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Wiesenlasur="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Wiesenlasur="Spiel")  # ↳ Überträgt die Probe von der Terrasse zur Wiese.
EVIDENCE.update(Wiesenlasur="Am anderen Stuhl denselben Teil auswählen, Vorschau, Abbruch und unveränderte Hofdaten")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Schirmwiese="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Schirmwiese="Kern")  # ↳ Prüft den Platzbedarf von Sockel und Dach in beiden Baurichtungen.
EVIDENCE.update(Schirmwiese="Abstand zwischen zwei Schirmen, hohe Hindernisse, nutzbarer Sitz, Rückkehr und Ladeprüfung")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Dachwahl="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Dachwahl="Spiel")  # ↳ Prüft den frei stehenden Schirm am Mast und am äußeren Dachrand.
EVIDENCE.update(Dachwahl="Drehung, Namenssuche, Vorschau, fünf Bahnen für 3,78 Euro und Rückkehr nach Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Bodennachbar="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Bodennachbar="Kern")  # ↳ Prüft die gemeinsame Meterzelle neben einem Baum.
EVIDENCE.update(Bodennachbar="Windschutz und Schatten bei angrenzendem Stuhl, Leuchte, Pflaster und Teich bei gleichzeitiger Bodenwirkung")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Dachschatten="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Dachschatten="Kern")  # ↳ Vergleicht die direkte Sonne an zwei Beeten.
EVIDENCE.update(Dachschatten="Wandernder Schirmschatten, tiefe Sonne unter dem Saum, Drehung und Rückkehr nach Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Faltschatten="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Faltschatten="Kern")  # ↳ Prüft die gefaltete Dachform an Tisch und Gartenplatz.
EVIDENCE.update(Faltschatten="Bodenlicht, Öffnungsraum, 16 Windrichtungen, Bewegung und Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Mastboee="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Mastboee="Kern")  # ↳ Misst im Freien neben einem schrägen Schuppen.
EVIDENCE.update(Mastboee="Innenraum und Außenluft in gemeinsamer Meterzelle, Schutz in Windrichtung und Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Boeenmoment="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Boeenmoment="Kern")  # ↳ Prüft die Lastschätzung und die einmalige Betätigung.
EVIDENCE.update(Boeenmoment="Quadratischer Druck, Vergleich bei 10,60 und 10,61 Metern je Sekunde, Schließen, Wind nach Laden und Doppelwahl")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Schirmgriff="Gartenwind-Linux")  # ↳ Ordnet die Probe dem vollständigen Lauf Gartenwind zu.
PROBE_TYPES.update(Schirmgriff="Spiel")  # ↳ Faltet das tatsächliche Modell über die Schirmkarte.
EVIDENCE.update(Schirmgriff="Stellung, Kennzeichen, Windwerte, Hilfen, Stoffe, Treffer am Mast und freier Rand nach Laden")  # ↳ Beschreibt die belegte Teilfunktion.

LOG.update(Hauswertkern="Hauswert-Linux")  # ↳ Die beiden Änderungen an derselben Teilabholung werden im Lauf Hauswert geprüft.
PROBE_TYPES.update(Hauswertkern="Kern")  # ↳ Die Probe lädt gezielt geänderte Belege im Spielkern.
EVIDENCE.update(Hauswertkern="Teilabholung am Haus mit unabhängig veränderter Zahlung oder Stückzahl")  # ↳ Preis und Menge werden getrennt mit dem Vertrag verglichen.

LOG.update(Kassenwegspiel="Kassenweg-Linux")  # ↳ Die Bedienprobe ergänzt die Chargenprüfung im Kern.
PROBE_TYPES.update(Kassenwegspiel="Spiel")  # ↳ Die Probe bedient ein offenes Kundengebot im Handel.
EVIDENCE.update(Kassenwegspiel="Rückkehr zu Meine Ware bei geänderter Entnahme, erneute Zusage und eine Zahlung nach Laden")  # ↳ Geprüft ist die Zusage über die Gebotsliste.

LOG.update(Hausbelegkern="Kassenweg-Linux")  # ↳ Die Vertragsprobe gehört zum gesicherten Kassenweg.
PROBE_TYPES.update(Hausbelegkern="Kern")  # ↳ Der Spielkern prüft die Abholung beim Laden.
EVIDENCE.update(Hausbelegkern="Bezahlte Abholung, Kaufanfrage am selben Tag und Laden ohne Einzelbelege")  # ↳ Beide Zahlungen stammen vom selben Betrieb.

LOG.update(Kassenwegkern="Kassenweg-Linux")  # ↳ Die Entnahmeprobe gehört zum gesicherten Kassenweg.
PROBE_TYPES.update(Kassenwegkern="Kern")  # ↳ Die Probe bestätigt den Verkauf direkt im Spielkern.
EVIDENCE.update(Kassenwegkern="Geänderte Entnahme am Hofstand bei gleichem Preis, erneute Bestätigung und eine Zahlung nach Laden")  # ↳ Nach dem Lösen des Straußes wechseln die ausgewählten Chargen.

LOG.update(Teamplanungspiel="Gartenfrist-Linux")  # ↳ Die morgigen Schichten werden im Personalfenster geprüft.
PROBE_TYPES.update(Teamplanungspiel="Spiel")  # ↳ Die Probe bedient die vorhandenen Buchungswege.
EVIDENCE.update(Teamplanungspiel="Teamvorschau, Einzelbuchungen im Dienst und Lohnsumme nach Laden")  # ↳ Vorschläge sind keine bereits fälligen Löhne.

LOG.update(Gartenfristspiel="Gartenfrist-Linux")  # ↳ Trennt die Bedienprobe von den Messreihen mit Modellgewichten.
PROBE_TYPES.update(Gartenfristspiel="Spiel")  # ↳ Die drei Hilfen bleiben bestehende Modellwege.
EVIDENCE.update(Gartenfristspiel="Zweizeiliger Fristvermerk im aktuellen Hof, erfolgreicher Kurztest und simuliertes Dienstzeitlimit mit F1")  # ↳ Der Prüfdienst belegt keine Modellleistung.

LOG.update(Gasthauswahlkern="Gasthauswahl-Linux", Gasthauswahlspiel="Gasthauswahl-Linux")  # ↳ Beide Prüfungen betreffen die manuelle Chargenwahl im Brief.
PROBE_TYPES.update(Gasthauswahlkern="Kern", Gasthauswahlspiel="Spiel")  # ↳ Kern und Spiel prüfen unterschiedliche Lagerorte.
EVIDENCE.update(Gasthauswahlkern="Kühlfahrt mit erhaltener Vertragsmenge und beiden Kassen", Gasthauswahlspiel="Chargenwahl, Vertragswarnung, Zahlung nach Laden, Fahrerwechsel und Brief am Gebäude")  # ↳ Die Wahl reserviert keine Ware.

LOG.update(Pflanzpunktekern="Pflanzpunkte-Linux", Pflanzpunktespiel="Pflanzpunkte-Linux")  # ↳ Beide Nachweise stammen aus demselben Prüfpaket.
PROBE_TYPES.update(Pflanzpunktekern="Kern", Pflanzpunktespiel="Spiel")  # ↳ Die Bedienprobe prüft die Punktvorschau im Spiel.
EVIDENCE.update(Pflanzpunktekern="Wurzelabstand, Konturdrehung, Rückschnitt und Abbausperre bei Aussaat", Pflanzpunktespiel="Vorschau des Wurzelraums und Saatnummern der Mischkultur")  # ↳ Die Drehprobe bezieht sich auf die freie Kontur.

LOG.update(Hofpreisekern="Hofpreise-Linux", Hofpreisespiel="Hofpreise-Linux")  # ↳ Beide Nachweise stammen aus derselben Prüffassung.
PROBE_TYPES.update(Hofpreisekern="Kern", Hofpreisespiel="Spiel")  # ↳ Chargenbindung und Bedienweg getrennt belegen.
EVIDENCE.update(Hofpreisekern="Reservierte Charge, Heimweg und Gegenbuchung", Hofpreisespiel="Preisvergleich am Hofstand und Wagenbeträge am Regal nach Laden")  # ↳ Die Preisprobe trifft keine automatische Anbieterentscheidung.

LOG.update(Weltvergleichkern="Weltvergleich-Linux", Weltvergleichspiel="Weltvergleich-Linux")  # ↳ Der Weltvergleich läuft getrennt vom Bewuchsvergleich.
PROBE_TYPES.update(Weltvergleichkern="Kern", Weltvergleichspiel="Spiel")  # ↳ Geprüft ist ein Teilversuch im Labor.
EVIDENCE.update(Weltvergleichkern="100 Jahre mit Testware, vier Haushalten, Fachmarkt und Nachbarlieferungen sowie getrennte Kassenprobe zur Lebensmittelreserve", Weltvergleichspiel="Einzelfahrt an der Rampe und Restabholung nach Laden")  # ↳ Eine vollständige Betriebsbilanz der Nachbarn bleibt offen.

LOG.update(Rueckhaltkern="Rueckhalt-Linux", Rueckhaltspiel="Rueckhalt-Linux")  # ↳ Beide Prüfarten gehören zum selben Durchlauf.
PROBE_TYPES.update(Rueckhaltkern="Kern", Rueckhaltspiel="Spiel")  # ↳ Die Ortsauskunft wird im Kern geprüft.
EVIDENCE.update(Rueckhaltkern="Starthäuser, Zuzug und simulierte Antwortzeiten", Rueckhaltspiel="Gerätewahl, Pflanzenrat bei Ausfall, Ortsentwicklung und Speisekarte")  # ↳ Keine Einrichtung oder Antwort eines echten Modells voraussetzen.

LOG.update(Spielgefuehlkern="Sammlung6-Linux", Spielgefuehlspiel="Spielgefuehl-Linux")  # ↳ Die fünf Prüfungen beziehen sich auf denselben Spielstand.
PROBE_TYPES.update(Spielgefuehlkern="Kern", Spielgefuehlspiel="Spiel")  # ↳ Die Bedienprobe läuft getrennt vom fachlichen Vergleich.
EVIDENCE.update(Spielgefuehlkern="Kreuzung und Pflege mit zwei Schichten", Spielgefuehlspiel="Beetzeichen und simulierte Pflegewege")  # ↳ Keine persönliche Hörprobe oder Bildmessung ableiten.

LOG.update(Dorfkartekern="Sammlung6-Linux", Dorfkartespiel="Dorfkarte-Linux")  # ↳ Verbindet die Dorfschau und die Speisekarte mit dem gemeinsamen Lauf.
PROBE_TYPES.update(Dorfkartekern="Kern", Dorfkartespiel="Spiel")  # ↳ Trennt die fachlichen Prüfungen von den tatsächlichen Bedienwegen.
EVIDENCE.update(Dorfkartekern="Dorfschau, Speisekarte, Tragkraft und Preisbindung", Dorfkartespiel="Dorfschau, Gasthausbrief, Dorfrunde und Speisekarte")  # ↳ Benennt die belegten Schritte des Dorfpakets.

LOG.update(Erntewegkern="Erntevorrat-Linux", Erntewegspiel="Erntevorrat-Linux")  # ↳ Verknüpft nur die Prüfungen der Erntewege mit diesem Lauf.
PROBE_TYPES.update(Erntewegkern="Kern", Erntewegspiel="Spiel")  # ↳ Trennt die fachliche Berechnung von der Bedienprobe.
EVIDENCE.update(Erntewegkern="Abnahme der ersten Ernte und Verwertung einer Charge", Erntewegspiel="Absatz im Saatplan prüfen und Chargen vergleichen")  # ↳ Beschreibt den Umfang der beiden Prüfarten.

LOG.update(Hofzielkern="HofzieleSpiel-Linux", Hofzielspiel="Sammlung4-Linux")  # ↳ Bindet Kern und Bedienwege an denselben Linux-Lauf.
PROBE_TYPES.update(Hofzielkern="Kern", Hofzielspiel="Spiel")  # ↳ Hält die Hofbilanz von einer Spielprüfung getrennt.
EVIDENCE.update(Hofzielkern="Übergaben, Vorhaben, Erbsen und Hofbilanz", Hofzielspiel="Beetwahl, Chargen, Vorhaben und Erbsengarten")  # ↳ Nennt die getrennten Nachweise dieses Pakets.

# BP-038.20 und 038.22: Kürbissaat je Frucht und Blühplan. Nur Kernproben, ein Bedienweg fehlt noch.
LOG.update(Bestaeubungskern="Sammlung1-Linux")  # ↳ Beide Belege stammen aus dem Prüflauf zu Kürbissaat und Blühplan.
PROBE_TYPES.update(Bestaeubungskern="Kern")  # ↳ Ohne Clientprobe bleibt der Stand technisch.
EVIDENCE.update(Bestaeubungskern="Etiketten, Nachreife, Saatposten je Frucht, Blühplan mit Korrektur nach dem Aufgang, Laden und Gegenproben im Linux-Kern ohne Bedienweg")  # ↳ Nennt den Umfang der Kernprobe.

# BP-103.17: Talprognose und Wetterstation. Kern und Fenster stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Wetterstationkern="Wetterstation-Linux", Wetterstationspiel="Wetterstation-Linux")  # ↳ Beide Belege gehören zum Lauf der Wetterstation.
PROBE_TYPES.update(Wetterstationkern="Kern", Wetterstationspiel="Spiel")  # ↳ Trennt Ansage, Messung und Buchung von der Bedienprobe.
EVIDENCE.update(Wetterstationkern="Talprognose, Kauf, Messung, Umstellen, Laden und Gegenproben im Linux-Kern", Wetterstationspiel="Hofübersicht, Fenster, Kauf, Standortwahl, Talbote und Hofsuche im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.
# BP-045.06, BP-045.07, BP-045.01: Fensteröffner und Schattiergewebe im Gewächshaus. Kern und Spiel stammen aus demselben Linux-Lauf.
LOG.update(Glaslueftungkern="Glaslueftung-Linux", Glaslueftungspiel="Glaslueftung-Linux")  # ↳ Beide Belege gehören zum Lauf mit Lüftung und Gewebe.
PROBE_TYPES.update(Glaslueftungkern="Kern", Glaslueftungspiel="Spiel")  # ↳ Trennt Tagesverlauf, Buchung und Laden von der Bedienprobe.
EVIDENCE.update(Glaslueftungkern="Tagesverlauf, Kauf, Vorschau, Nachtkälte, Reihenlicht, Jahreszeitvergleich und Speicherteile im Linux-Kern", Glaslueftungspiel="Rechtsklickmenü, Kauf, Dachflügel, Gewebebahn und Laden im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

# BP-047.06, 047.09, 047.10 und 047.11: Teichpflege. Kern und Teichfenster stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Teichdosis="Teichpflege-Linux", Teichluft="Teichpflege-Linux", Teicheis="Teichpflege-Linux", Teichlaub="Teichpflege-Linux", Teichpflegespiel="Teichpflege-Linux")  # ↳ Alle fünf Belege gehören zum Lauf der Teichpflege.
PROBE_TYPES.update(Teichdosis="Kern", Teichluft="Kern", Teicheis="Kern", Teichlaub="Kern", Teichpflegespiel="Spiel")  # ↳ Trennt die Teichrechnung im Kern von der Bedienprobe im Teichfenster.
EVIDENCE.update(Teichdosis="Messung, empfohlene Gabe, Reste und Wasserqualität bei 10 und 22 Grad, Sperren, Angebot und Laden im Linux-Kern", Teichluft="Zwei warme Nächte mit und ohne Belüfter, Teichstrom in der Kostenstelle, Verlust ohne Belüftung, leere Kasse und Laden im Linux-Kern", Teicheis="Erste Eisnacht, Winterstrom, offene Stelle, Zufrieren ohne Strom und Laden im Linux-Kern", Teichlaub="Laub aus dem Wind, Reichweite des Keschers, Ablage am Ufer, Schlamm nach dem Absinken, Gegenproben und Laden im Linux-Kern", Teichpflegespiel="Pflege und Technik im Teichfenster mit Messung, Regler, Laub am Steg, Gerätekauf, Sperre ohne Geld, Nacht mit Belüfter und Laden bei 120 Prozent Schrift im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der fünf Prüfarten.
LOG.update(Imkereikern="Sammlung3-Linux", Imkereispiel="Sammlung3-Linux")  # ↳ Kern und Fenster der Imkerei stammen aus demselben Lauf (BP-052.01).
PROBE_TYPES.update(Imkereikern="Kern", Imkereispiel="Spiel")  # ↳ Trennt Volk, Tracht, Ernte und Preisschutz im Kern von der Bedienung am Bienenstand.
EVIDENCE.update(Imkereikern="Bau, Volkskauf am Stand, Durchsicht, Ernte mit Glaskosten, geteilte Tracht, Winterhunger und Futter, Abgabe, 20 manipulierte Spielstände, Karten, zwei Bienenjahre, Weltmenü, Kerzen aus eigenem Wachs und Preisschutz im Linux-Kern", Imkereispiel="Hofübersicht, Bau, Fenster am Bienenstand, Weltmenü, Hofsuche, Hilfe, Ernte, Kerzen ziehen, Speichern und Laden und Abgabe mit Rückfrage")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme ableiten.

LOG.update(Klangkern="Arbeitstoene-Linux", Klangspiel="Sammlung4-Linux")  # ↳ Bindet Hörmodell, Klangerzeugung und die Klangproben im Client an den Lauf mit Arbeitstönen, Brunnen und Windpfeifen.
LOG.update(Klangkern="Sammlung22-Linux", Klangspiel="Sammlung22-Linux")  # ↳ Wald, Bach und Tierstimmen am Hofrand und die Musik im Wechsel kamen mit #264 dazu und stehen auf dem Sammellauf 22 (BP-104.06, BP-104.01).

LOG.update(Hofuebergabekern="Hofuebergabe-Linux", Hofuebergabespiel="Hofuebergabe-Linux")  # ↳ Kern und Hofkasse der Hofübergabe stammen aus demselben Lauf.
PROBE_TYPES.update(Hofuebergabekern="Kern", Hofuebergabespiel="Spiel")  # ↳ Trennt die Übergabebilanz im Kern von der Bedienung in der Hofkasse.
EVIDENCE.update(Hofuebergabekern="Sperren ohne Wirkung, bytegleiche Vorschau, Bestätigung mit Übergabebilanz und Chronik, elf manipulierte Spielstände und ausgebauter Hof mit Zwilling", Hofuebergabespiel="Hofkasse → Kassenstand → Hofübergabe und Hofsuche mit Sperren, Abbruch, Laden vor der Bestätigung, Bestätigung, Chronik und langem Namen ohne Kürzung")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme ableiten.
LOG.update(Giessbereichkern="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Giessbereichkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Giessbereichkern="Teilmenge für direkt markierte Ziele mit Rücklage, Hofwechsel, Doppelstart und Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Giessbereichspiel="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Giessbereichspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Giessbereichspiel="Freie Gießauswahl mit Abbruch und Teilmenge von 19 Litern nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Sammellohnkern="Sammlung6-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Sammellohnkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Sammellohnkern="Zwei Ernten mit zwei Aushilfen auf zwei Höfen, Centverteilung, Ehrung, vier Bildtakte, Laden und Tageswechsel")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Sammellohnspiel="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Sammellohnspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Sammellohnspiel="Bestandslohn im Hofbuch nach Sammelernte, Laden und Zeitraumwechsel")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Zonenrangkern="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Zonenrangkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Zonenrangkern="Überlappende Zonen, persönliche Stufen, Einzelziel, Wartezeit und Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Zonenrangspiel="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Zonenrangspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Zonenrangspiel="Fünf Zonen, zwei Seiten, Rücknahme und erste Gießarbeit der Schicht nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Regelrangkern="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Regelrangkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Regelrangkern="Sechs Stufen für Betriebsregeln, offener Vorschlag, zwei Feuchteregeln für ein Beet und eine Freigabe")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Regelrangspiel="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Regelrangspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Regelrangspiel="Bei zwei Brunnenregeln zuerst 15 Liter zum Preis von 4,50 Euro nach Laden ohne doppelten Vorschlag")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Namensrechte="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Namensrechte="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Namensrechte="Eine verspätete gültige Antwort bleibt nach Zielwechsel sowie nach Rechteentzug und erneuter Freigabe unverfügbar.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Betriebsgedaechtnis="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Betriebsgedaechtnis="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Betriebsgedaechtnis="Zwei Betriebe, Teilmenge, Ausfall und Bonus, frühere Einzelbelege, Suchbegriffe, Lesesperre und selektives Vergessen nach Laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholrueckblick="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholrueckblick="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholrueckblick="Eine bezahlte Teilmenge nach dem Vertragsende finden, bei offener Löschbestätigung den Betrieb wechseln und getrennt vergessen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wagenrollen="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wagenrollen="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wagenrollen="Schwenkrollen, Handkorb und volle Mischladung mit Gewichtsgrenze nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Pavillon="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Pavillon="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Pavillon="Obstbäume vom Außengang über die Rampe zum Hof und gestaffelter Nachschub nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Saatbilder="Sammlung9-Linux")  # ↳ Bindet die Prüfung an den Lauf, der seit BP-036.04 auch die Handelssorten mit dem Motiv ihrer Kultur prüft.
PROBE_TYPES.update(Saatbilder="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Saatbilder="Eigene Kulturmotive auf Einzel- und Großpackungen, Handelssorten mit dem Motiv ihrer Kultur, drehbare Produktansicht und Laden ohne Kauf")  # ↳ Beschreibt die belegte Wirkung, seit BP-036.04 mit den Handelssorten.
LOG.update(Buchcharge="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Buchcharge="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Buchcharge="Erster Stückpreis, fehlende oder gebundene Ware, Kühlcharge und beide Kassen nach dem Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Ressourcenliste="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Ressourcenliste="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Ressourcenliste="Stufen, Quoten, Einzelbelege und offene Punkte je Karte sowie sechs Bezugsarten")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Ressourcenwege="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Ressourcenwege="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Ressourcenwege="Einzelaktionen im Hofatlas nach dem Laden, Suche, Blütenfrost und Kataloggrenze ohne Buchung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Vorhabenpause="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Vorhabenpause="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Vorhabenpause="Vorhaben pausieren, Fälligkeit und Betrieb aufrufen, nach Laden wieder anheften ohne Buchung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Bodenkern="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Bodenkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Bodenkern="Schichten, Feuchte neuer Beete, Übertragung von Befall und Lagerzeit der eigenen Saat im Spielkern")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Bodenspiel="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Bodenspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Bodenspiel="Schichten, Feuchte neuer Beete, Übertragung von Befall und Lagerzeit der eigenen Saat im Spiel")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholmengekern="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholmengekern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholmengekern="Vertragsmenge, Preis, Frist und Teilabholung nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholmengespiel="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholmengespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholmengespiel="Kleinere Menge wählen, bestätigen und beide Zahlungen prüfen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Saatfrostkern="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Saatfrostkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Saatfrostkern="Vier Abende mit und ohne Güteverlust durch Frost")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Saatfrostspiel="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Saatfrostspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Saatfrostspiel="Vier Abholungen im Saatplan nach Frost und Laden vergleichen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Saatanfragespiel="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Saatanfragespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Saatanfragespiel="Frist und Güte derselben Kultur vor und nach Abverkauf lesen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Lieferfensterkern="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Lieferfensterkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Lieferfensterkern="Zeitgenaue Teilzustellung nach Laden und eigener Restweg")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Lieferfensterspiel="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Lieferfensterspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Lieferfensterspiel="Menge und Lieferfenster wählen und zwei Wareneingänge prüfen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Restetatspiel="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Restetatspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Restetatspiel="Erste Zahlung und zweites Kundengebot aus dem Restetat nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Teilgrenzekern="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Teilgrenzekern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Teilgrenzekern="Abholgrenze, belegte Ausfälle und Geld nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Teilgrenzespiel="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Teilgrenzespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Teilgrenzespiel="Mindestmenge wählen, zurücksetzen und bezahlt abholen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Gebotsgrenzen="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Gebotsgrenzen="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Gebotsgrenzen="Geprüfte Preisvarianten, zwei Haushalte, freie Ware, Kasse, Preisabweichung, Tages- und Wochenbeträge, Widerruf, Abbruch und Laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Preisempfehlung="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Preisempfehlung="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Preisempfehlung="Hofgrenzen bearbeiten und bestätigen, empfohlenen Preis einsetzen und Gegenangebot ohne Reservierung, Zahlung oder Absage öffnen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Tischteile="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Tischteile="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Tischteile="Tisch und drei bepflanzte Kübel unabhängig färben, versetzen und nach dem Laden wiederfinden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Tischvase="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Tischvase="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Tischvase="Wege zum versetzten Tisch und Sperre während des Blumenwegs")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kuebelwahl="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kuebelwahl="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kuebelwahl="Karte je Stück, Auswahl per Weltklick, Abbruch, freie Drehung und Rückkehr nach erneutem Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Mustermass="Hofwege-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Mustermass="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Mustermass="Farbwahl an vier Sitzen, gesperrtes Metall und gedrehte Vorlage am zweiten Schirm")  # ↳ Beschreibt die belegte Wirkung.

LOG.update(Mittelgangkern="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Mittelgangkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Mittelgangkern="Tatsächliche Wege im Gewächshaus, freier Halt, Rückweg und Ladekontrolle")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Mittelgangspiel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Mittelgangspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Mittelgangspiel="Im bepflanzten Haus anhalten, laden, den Zielpunkt verschieben und hinausgehen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Fristarbeitkern="Sammlung6-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Fristarbeitkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Fristarbeitkern="Feste Wunschzeit, zwei Anhebungen, persönliche Vorgabe, Gleichstand, Handarbeit, Laden und Tagesgrenze.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Fristarbeitspiel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Fristarbeitspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Fristarbeitspiel="Frist setzen und entfernen, nach Laden das vorgemerkte Beet zuerst versorgen und einmal bezahlen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Werkzeugpflegekern="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Werkzeugpflegekern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Werkzeugpflegekern="Zwei Kulturen, gebundene Brause, Jäter, Ausfall und je eine Wartung und Reparatur.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Werkzeugpflegespiel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Werkzeugpflegespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Werkzeugpflegespiel="Hofbuch zeigt sechs Geräte, Zustand nach Laden, gemeinsamer Schalter mit Kühlraum und eine Zahlung.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Pflegeverkehrkern="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Pflegeverkehrkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Pflegeverkehrkern="Fracht und Pflegeweg ab Ausgabe, veraltete Auswahl, eine Lieferung neben einem gewählten Beet, gesperrte Teamwege.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Pflegeverkehrspiel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Pflegeverkehrspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Pflegeverkehrspiel="Tagesplanung wählen und starten, gemeinsame Felder, Lieferung und ein Beet nach Laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Jahresrueckblick="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Jahresrueckblick="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Jahresrueckblick="Nach zehn Jahren einen alten Hofverkauf, Teilzahlung und Ausfall getrennt von zehn geladenen Folgeaufträgen und Boni finden. Lesesperre, Doppelbeleg und Löschen prüfen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Gespraechssuche="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Gespraechssuche="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Gespraechssuche="Bezahlte Äpfel und eigene Absage getrennt suchen, beim Haushaltswechsel Suchtext leeren, ohne Speicherung der Frage.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kundenwechsel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kundenwechsel="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kundenwechsel="Vergleich mit Einzelgeboten aus echter Handelsprüfung, fremder Hof, veränderte Preisgrenze, Zahlung des gewählten Haushalts nach Laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Gebotsvergleich="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Gebotsvergleich="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Gebotsvergleich="Entwurf beim Vergleich erhalten, Haushalt wechseln und Gesamtgebot in der Preisaufschlüsselung ohne Buchung nachvollziehen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Parallelrueckblick="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Parallelrueckblick="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Parallelrueckblick="Gasthaus und Mühle holen je zwei Kürbisse als vereinbarte Vollmenge ab. Nach Laden und Übernahme beider Altbelege nur einen Betrieb vergessen, beschädigte Sollmenge ablehnen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Rundenerloes="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Rundenerloes="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Rundenerloes="Vorige vier Euro und letzte drei Euro für zwei Äpfel auseinanderhalten. Abbruch, ungültige Centbeträge und fehlenden Altbeleg prüfen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Rundenvergleich="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Rundenvergleich="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Rundenvergleich="Differenz für zwei Stück nur als Angebot, nach bestätigter Übergabe Vergleich bezahlt gegen voriges Gebot für ein Stück. Keine Zahlung für Absagen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Winterbummel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Winterbummel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Winterbummel="16 Wohnplätze im Schnee mit Kamerasprung, Rückkehr, Laden und vier Haushaltskassen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Saisonvorlauf="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Saisonvorlauf="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Saisonvorlauf="Winterpause, zwei Lieferungen ab Frühling, Laden, Händlerkapital und bestätigter Abholpreis")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Saisonpause="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Saisonpause="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Saisonpause="Strauch am letzten Frühlingstag, Preis, verbleibender Bestand und erste Nachbestellung zum Herbst")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Restposten="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Restposten="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Restposten="Volles und angebrochenes Regal, Nachlass je Artikel, bestätigte Vorbestellung, alter Hof und Centbeträge nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Restpostenspiel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Restpostenspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Restpostenspiel="Marktpostfach, Suche, Regalmenge, Einzelpreis, zweimal kaufen, abholen und beide Kassen nach jedem Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Arbeitsliste="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Arbeitsliste="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Arbeitsliste="Profil über F4 speichern, mit U vier Arbeitsziele, Rückweg und Zielblick prüfen, Möglichkeiten filtern")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Hofpostgruppe="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Hofpostgruppe="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Hofpostgruppe="Wartende und offene Hinweise pro Ziel zählen, anderes Ziel getrennt, nach Später und Laden keine Wiederholung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kaufwoche="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kaufwoche="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kaufwoche="Gesamtbedarf, fehlender Cent am Folgetag, kleinerer Einkauf, Sofortpreis in F1, Tempo und Pause")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Ausgabenwahl="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Ausgabenwahl="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Ausgabenwahl="Eigener Betrag bei belegter Schicht, Doppelbuchung gesperrt, Centgrenze und Korrektur ohne Zahlung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Technikweg="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Technikweg="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Technikweg="Schuppen in F1, Ausbau, Preisvergleich und Reparatur einmal, richtige Solaransicht und gesperrter Speicher")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Bodenweg="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Bodenweg="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Bodenweg="Radieschen und Erbsen bei 15 und 96 Prozent, echte Staunässe, Standort und Drainageliste ohne Auftrag")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Totholzkern="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Totholzkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Totholzkern="Je 18 Einheiten Totholz aus echter Quelle bei gleicher Nässe über zehn Nächte, getrennte Bilanz und Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Holzkartespiel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Holzkartespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Holzkartespiel="Gefallene Obstzweige nach Laden und auf der Standortkarte nach Regen mit getrennter Streu")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Mindestertragkern="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Mindestertragkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Mindestertragkern="Dürre, Erholung, Rücknahme, nachträglicher zweiter Liefervertrag, Ernteversicherung, Laden und Wiedersaat")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Ausfallwahlspiel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Ausfallwahlspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Ausfallwahlspiel="Bestand öffnen, getrennt bestätigen, abbrechen, widerrufen und zweiten Vertrag im Fenster prüfen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Blattzeichenspiel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Blattzeichenspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Blattzeichenspiel="Geschädigte Tomate bei niedriger Grafik, drei Abständen und drei Lichtsituationen, Inspektor und Hofvergleich")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Langfristkern="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Langfristkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Langfristkern="Alle 2.380 Terminfolgen und Festpreiszahlungen bis Tag 113 nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Langfristspiel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Langfristspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Langfristspiel="Vorlauf ab morgen, langer Abstand, Verfall und tatsächliche Rückwahl")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Parallelabholungkern="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Parallelabholungkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Parallelabholungkern="Belegte Hausabende, Konkurrenz um Kürbisse und getrennte Zahlungen nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Parallelabholungspiel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Parallelabholungspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Parallelabholungspiel="Abnehmer und Termine wählen, erste Zusatzlücke bestätigen und beide Verträge wechseln")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Vertragsendekern="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Vertragsendekern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Vertragsendekern="Kündigung nach nächster Pflicht ohne Rückzahlung oder Bonus und getrennte Abnehmer")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Vertragsendespiel="Gartenbetrieb-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Vertragsendespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Vertragsendespiel="Laufzeit vor und nach Kündigung, Abbruch, Bestätigung, Laden und letzte Fehlmenge")  # ↳ Beschreibt die belegte Wirkung.

LOG.update(Hausbelagkern="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Hausbelagkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Hausbelagkern="Wand- und Rahmenflächen, Bezahlung, alter Entwurf und getrenntes Zurücksetzen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Hausbelagspiel="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Hausbelagspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Hausbelagspiel="Nur die Fensterrahmen der gewählten Wand ändern ihre Farbe. Salbeiputz und Fjordlack bleiben nach Laden erhalten.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abendvorrangkern="Sammlung6-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abendvorrangkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abendvorrangkern="Vorrang nur auf Wunsch, Station, Trockenstress bei Tageswechsel, Abholung und laufende Aufgabe nach Laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abendvorrangspiel="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abendvorrangspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abendvorrangspiel="Fristen im Personalfenster, an und aus, erste Vergabe nach Laden und ein Lohnzettel.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Nachtverkaufkern="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Nachtverkaufkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Nachtverkaufkern="Miras Weg über Mitternacht mit und ohne früheren Verkauf, Lohn anteilig auf die bezahlte Schicht, Folgebuchung separat.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Nachtverkaufspiel="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Nachtverkaufspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Nachtverkaufspiel="Unterwegs laden, Umsatz heute und Schichtlohn im Wochenvergleich mit unveränderter Bilanz.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Hofverbrauchkern="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Hofverbrauchkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Hofverbrauchkern="Verbrauch des ganzen Hofes, Rücklage und volle Gabe bei Vorschlag und Selbst, Abbruch, Übergabe, Laden und Handarbeit.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Hofverbrauchspiel="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Hofverbrauchspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Hofverbrauchspiel="Hofbuch mit Feuchteregel, 5 l ohne Teilgabe, freie Rückwahl und nach Laden 1 l von Hand plus 9 l aus dem Vorschlag.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Belegfragen="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Belegfragen="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Belegfragen="Nach 280 Tagen Vollmenge mit und ohne Bonus, Teilzahlung und Ausfall, Verneinung, konkrete Spieltage, ähnlich bezeichnete Ware und verwechselte Käufer prüfen. Belegzahl und selektives Vergessen nach Laden vergleichen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Suchmerkmale="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Suchmerkmale="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Suchmerkmale="Verneinte Absage im Haushalt mit einer Zahlung und zwei Vertragsabholungen mit und ohne Strafe über die Bedienfelder prüfen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Haushaltsfreigabe="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Haushaltsfreigabe="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Haushaltsfreigabe="Kein Versand bei gesperrter Person oder unzulässigem Preis. Preisoptionen vor dem Versand filtern, doppelte und erneute Antwort abweisen und bestätigten Preis nach Laden zahlen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kundenfreigabe="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kundenfreigabe="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kundenfreigabe="Einzelne Verhandlung am Stand sperren, Rücksetzen abbrechen, direktes Gebot und Gespräch mit einem anderen Haushalt zugänglich halten.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Mitbewerber="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Mitbewerber="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Mitbewerber="Zwei erreichbare Haushalte gegen unabhängige Einzelgebote prüfen. Vergleich abbrechen, Laden, geänderte Freigaben, konkurrierende Zusage, Rückgabe und eine bezahlte Übergabe testen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Mitbewerberblick="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Mitbewerberblick="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Mitbewerberblick="Mitbietenden Haushalt aus den Erstgeboten wählen, ungültige Centbeträge ablehnen, Rückkehr, Gesprächswahl und Preisaufschlüsselung ohne Zusage prüfen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Bietwege="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Bietwege="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Bietwege="Dieselbe Verhandlung mit deaktiviertem Gerät und einem Prüfdienst führen. Nach dem ersten Gebot den klassischen Preisvergleich und nach Laden Guthaben, Erinnerung und Übergabemeldung prüfen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Warenformen="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Warenformen="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Warenformen="20 eigenständige Warenformen, Regalpreis, Drehen und Vergrößern im Fachmarkt")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wareneingang="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wareneingang="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wareneingang="Zwei echte Lieferanten, Einräumgänge, Ende der Schicht und Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Saatnachbarn="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Saatnachbarn="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Saatnachbarn="Nachbarplan und eigene Haltbarkeit, Freigabe, Festpreis, Laden und tatsächliche Ankunft am Regionalmarkt")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Objektiv="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Objektiv="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Objektiv="Dachabstand, 58 Zoomlagen mit Mausrad und Touchpad, Fotomodus, Schwenk und Kameraschnitt")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Zaunumzug="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Zaunumzug="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Zaunumzug="Feldwechsel mit und ohne Lücke, Preisanteile, Pfosten, alte und neue Wege, Teilversatz abgelehnt, Laden und Rückkehr")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Zaungriff="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Zaungriff="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Zaungriff="Kurve und Punktfolge beidseitig angelaufen, mittleres Stück abgebaut, Griff, Esc, Klick und Laden mit Durchgang")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Pflegedienstkern="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Pflegedienstkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Pflegedienstkern="Drei Schichten mit Laden, Urlaub, Gießsperre, selbstständiger Beetpflege und Lohnfortzahlung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Pflegekalenderspiel="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Pflegekalenderspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Pflegekalenderspiel="Tagesplanung ohne Personal und mit drei Personen, direkte Aufgabenwahl ohne Vorabzahlung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Samenflugkern="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Samenflugkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Samenflugkern="Frühtracht, Graswachstum, Samenflug mit und ohne Mahd, Regen, Unkraut im Beet und Jäten nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Pusteblumespiel="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Pusteblumespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Pusteblumespiel="Mittel einschalten, Samenstand im Instanzpuffer und auf der Karte prüfen, Laden und Mähen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kuechenblattkern="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kuechenblattkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kuechenblattkern="Küchenweg, Abbruch, Kosten, Lager, Hunger, ungültige Datierung, Mitternacht und Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wildkuechespiel="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wildkuechespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wildkuechespiel="Satt sammeln und nach Laden die Portion am Standort der Küche einmal zubereiten und essen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Folgevertragspiel="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Folgevertragspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Folgevertragspiel="Folgeangebot prüfen, gesperrter Abend, Abbruch und neue Zusage mit gleicher Teilgrenze nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholkurskern="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholkurskern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholkurskern="Marktgrundlage je Abend mit drei Güten und Teilzahlungen sowie unabhängiger Ladeprüfung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholkursspiel="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholkursspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholkursspiel="Marktpreis wählen und nach Laden tatsächlichen Vorabend mit heutiger Vorschau vergleichen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholjahrkern="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholjahrkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholjahrkern="112 echte Übergaben bei zwei Abnehmern, vier gespeicherte Zwischenstände und je ein Bonus")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholjahrspiel="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholjahrspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholjahrspiel="28 Seiten mit täglich möglichen Terminen und fünf Wochen mit letzter Abholung nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholanteilkern="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholanteilkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholanteilkern="Alle fünf Stufen in Cent bei erfüllten und unvollständigen Lieferungen sowie Altstand")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholanteilspiel="Gestaltung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholanteilspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholanteilspiel="Drei Stufen vor der Zusage prüfen und bei einem Fehltermin den vereinbarten Betrag zahlen")  # ↳ Beschreibt die belegte Wirkung.

# BP-050.04, 051.02, 053.01 und 053.03: Ausstattung des Hühnerstalls. Kern und Stallfenster stammen aus demselben Linux-Lauf.
LOG.update(Stallkern="Stallpflege-Linux", Stallspiel="Stallpflege-Linux")  # ↳ Futterautomat, Tanktränke, Einstreu und Brutnest stammen aus demselben Lauf.
PROBE_TYPES.update(Stallkern="Kern", Stallspiel="Spiel")  # ↳ Trennt die Stallrechnung im Kern von der Bedienung im Stallfenster.
EVIDENCE.update(Stallkern="Futterautomat, Tanktränke, Einstreu je Feld, Brutnest und abgewiesene Manipulationen mit Laden", Stallspiel="Seite Ausstattung im Hühnerstall mit Klicks, Speichern und Laden")  # ↳ Nennt die belegten Teile der Stallpflege.
# BP-048.03 und BP-048.05: Wurmkiste und Sieb über der Schubkarre. Kern und Kompostecke stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Kompostkern="Sammlung1-Linux", Kompostspiel="Sammlung1-Linux")  # ↳ Beide Belege gehören zum Lauf der Kompostecke.
PROBE_TYPES.update(Kompostkern="Kern", Kompostspiel="Spiel")  # ↳ Trennt Siebrechnung, Wurmnächte und Buchung von der Bedienprobe.
EVIDENCE.update(Kompostkern="Registerbeispiel, volle Karre, Überfütterung, Futterpause, Laden und Gegenproben im Linux-Kern", Kompostspiel="Kompostecke, Käufe, Siebgang, Kontrolle, Karton, Humusernte, Hausmodell und Hofsuche im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.
LOG.update(Moebellagerkern="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Moebellagerkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Moebellagerkern="Sieben Lagerplätze, abgewiesene Doppelbelegung, Farben, Name und Rückkehr nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Moebellagerspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Moebellagerspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Moebellagerspiel="Sieben Karten bei großer Schrift, Hofsuche, Hilfe und Abbruch. Nach Laden bleiben nur die erwarteten Hofmeldungen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Schlussbilanzkern="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Schlussbilanzkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Schlussbilanzkern="Sieben letzte Abende, Mindestzahlung, Rücknahme, neue Frist und Bilanz am Aufgabetag nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Schlussbilanzspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Schlussbilanzspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Schlussbilanzspiel="Vergleich des Bauteilverkaufs, Bilanz, Chronik und beide Rückwege ohne Zahlung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Grenzroutekern="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Grenzroutekern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Grenzroutekern="Tausch vor einer begrenzten Regel, Rücklage, bewusste Mengenwahl und Laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Grenzroutenspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Grenzroutenspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Grenzroutenspiel="Gartenroute und Dosierung vor Übernahme, Korrektur beider Gaben und Laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Filterstromkern="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Filterstromkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Filterstromkern="Mobile Umkehrosmose am Hofakku, Netzrest, Sperre, wiederholte Entnahme, Kühlkosten und Laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Filterstromspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Filterstromspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Filterstromspiel="Wasserbuch mit freiwilliger Stromwahl, Untergrenze, Rückwahl, Laden und nächster Kühlung.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(TourfreigabeKI="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(TourfreigabeKI="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(TourfreigabeKI="Vor Modellauswahl und Versand Empfänger, Menge, Zeitreserve und Mindesterlös prüfen. Auftragssperre bei Pflege, direkte Behandlung, konkurrierende Zusage, Tageswechsel und Laden belegen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Tourrechte="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Tourrechte="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Tourrechte="Freigabe der Aussprache bedienen, Grenzen speichern, Rücknahme abbrechen, sichtbare Sperre und erneute Wahl der zulässigen Tour ohne Buchung prüfen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Preisreaktion="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Preisreaktion="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Preisreaktion="Dieselbe Ernte unbeeinflusst, mit Überangebot und nach fünf Konkurrenzfahrten vergleichen. Lager, geglättete Preisgrenze, Ablehnung, einmalige Abnahme und Laden kontrollieren.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Preiskarten="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Preiskarten="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Preiskarten="Neue Pläne in Bloom World auf eigene Mindestpreise stellen und unter Talgeschehen nach Laden dieselbe Ablehnung und den zurückgehaltenen Lagerbestand ohne erneute Buchung anzeigen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Auftragsgrenzen="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Auftragsgrenzen="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Auftragsgrenzen="Elf Entscheidungen bei Widerruf, Lesen, Vorschlagen, Tageswechsel, Laden sowie konkurrierender Zustimmung ohne Gerät prüfen. Die Handwahl der Tour gegen eine verspätete Antwort schützen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wahlrechte="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wahlrechte="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wahlrechte="Morgenrunde auf Lesen und Vorschläge stellen, Öffnen eines Hofhinweises sperren und über die Tagesplanung freigeben. Beide Rechte nach Laden prüfen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Standgeschmack="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Standgeschmack="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Standgeschmack="Herkunft, Mischanteil, Preisbeleg, manipulierter Faktor, Obergrenze und beide Kassen nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Standgeschmackspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Standgeschmackspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Standgeschmackspiel="Kundengebot aus Hofsorte und Handelssaat, Einzelpreis, Rückweg und Laden bei 120 %")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Rangauslese="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Rangauslese="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Rangauslese="Ansehen und Saatgutbank für neuen und geladenen Hof, drei und vier Nachkommen bei 120 %")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Sortenpreis="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Sortenpreis="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Sortenpreis="Preis und Lagerort der gewählten Erbse, falsche Nummer, andere Ware, gebundener Posten und beide Kassen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Sortenpreisspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Sortenpreisspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Sortenpreisspiel="Haushaltswechsel, Vergleich von Erbsenlinien, Kühlware, Sortenwunsch und Ladeschein ohne Buchung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Fingergriff="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Fingergriff="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Fingergriff="Zehn Tätigkeiten mit beiden Schulterbreiten, acht Handschuhformen, Schaftabstand, Achsen, Ellbogen und Ablegen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Hangschritt="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Hangschritt="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Hangschritt="Geladene Böschung, fünf Lastfälle in acht Richtungen, alle unteren Sohlenpunkte und Abstand zum Knöchel")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kleiderwahl="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kleiderwahl="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kleiderwahl="Garderobe aus F2, Abbruch und Umziehen, Altstand, Regen, beide Fächer mit Erde, Laden und Tageswechsel")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kragenprobe="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kragenprobe="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kragenprobe="Drei Frisuren unter Kappe und Mütze sowie ohne Kopfbedeckung, Abstand zum Kragen beim Gehen, Bücken, Tragen und Sitzen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kleidertransport="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kleidertransport="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kleidertransport="Nach dem Laden mit gemischter Ernte im Korb und auf der Karre wechseln, Aufträge und Bestand am Haus prüfen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wiesensamenkern="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wiesensamenkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wiesensamenkern="Veilchen per Ameise, verdichteter Sammelplatz, Breitwegerich hangabwärts und ebene Gegenprobe, keine Doppelbuchung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Samenkartespiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Samenkartespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Samenkartespiel="Leere Karte vor der ersten Nacht, Ziel auf der zweiten Seite nach Laden ohne Änderung am Hof")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Grabegabelkern="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Grabegabelkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Grabegabelkern="Werkzeug abholen, freie Kontur, Personal in beiden Reihenfolgen, Bodenwirkung, Laden und Abbruch")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Bodenarbeitspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Bodenarbeitspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Bodenarbeitspiel="Kauf und Abholung der Grabegabel, Fußwege, Standortwahl und gezielte Lockerung nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wildholzkern="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wildholzkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wildholzkern="Heckenschluss, Einzelkrone, Laubfall, Humus, Schatten, Mähschutz, Baumsäge, Abbruch und Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wildwuchsspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wildwuchsspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wildwuchsspiel="Hochgeladene Baumkrone und Heckenmeter, Baumsäge, Rodung auf der Standortkarte, Laden und verbleibender Einzelstamm")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholbudgetkern="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholbudgetkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholbudgetkern="Erlöse und Strafgrenzen für zwei Betriebe über vier Abende und geänderte Verpflichtungen nach Kündigung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholbudgetspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholbudgetspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholbudgetspiel="Betriebsrechnung und Rückweg zu den ausgewählten Abholungen zweier Verträge nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholvorrangspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholvorrangspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholvorrangspiel="Den betroffenen von zwei Verträgen öffnen, Gebot abbrechen und nach Bestätigung nur einen Käufer aus dem Rest beliefern")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Vertragsgebotspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Vertragsgebotspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Vertragsgebotspiel="Mitgebot vor geschützter Abholmenge prüfen und bewusst verkaufen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Chargenvorrangspiel="Einrichtung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Chargenvorrangspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Chargenvorrangspiel="Zwei Erbsen für den Abholabend behalten, Küche und Kühlung prüfen und nach Laden genau eine Dorfrunde abrechnen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholvorrangpersonalkern="Sammlung6-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholvorrangpersonalkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholvorrangpersonalkern="Sechs Stück ohne Vorrang, sieben nach Laden vorgezogen und mit einer Strafe tatsächlich übergeben")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholarbeitspiel="Sammlung8-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholarbeitspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholarbeitspiel="Arbeitsliste, Arbeitsplan und Personal mit Rückkehr und eindeutiger Ernte bei 120 Prozent Schrift, mit Liefervertrag bei 1280 × 720 und 113 % Seitenfenster über der Werkzeugleiste")  # ↳ Beschreibt die belegte Wirkung.

LOG.update(Astlastkern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Astlastkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Astlastkern="Zwei tragende und zwei freie Zweige desselben Baums, Althof, Ernte, Laden, Erholung und ungültiger siebter Zweig.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Astlastbild="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Astlastbild="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Astlastbild="Sechs Ansatzpunkte, Last am Stiel, unbelasteter Stamm und unabhängige Verformung zweier Äste.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Persoenlichefolgekern="Sammlung6-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Persoenlichefolgekern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Persoenlichefolgekern="Persönliche Vergabe mit blockierter Kanne, Jäten, Freigabe, Laden und laufender Aufgabe.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Persoenlichefolgespiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Persoenlichefolgespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Persoenlichefolgespiel="Person wählen, erste Sperre, Wechsel zur Zuständigkeit und richtige Vergabe nach Laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Folgewegekern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Folgewegekern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Folgewegekern="Bestätigte Wege von Personal und Fracht vor dem ersten Schritt, spätere Zustellung ohne Zeitzuschlag und ohne Doppelzählung.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Folgewegespiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Folgewegespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Folgewegespiel="Lieferung beim Beladen im Vergleich zeigen, schließen und nach Fahrtbeginn neu prüfen, eine Zustellung nach Laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wegeckekern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wegeckekern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wegeckekern="Eckanschluss auf Kies und Pflaster, Preis, Wiederholung, Punktlinie, Laden und Rücknahme.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wegeckespiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wegeckespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wegeckespiel="Freie Gerade und Punktlinie, Anschlussvorschau, Verwerfen, Freigabe, Laden und Rücknahme.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Baurueckkehrspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Baurueckkehrspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Baurueckkehrspiel="Neuer Schuppen und alter Vierfelderplan, Sortenbaum vom Markt, Pflanzenbuch, Kübel, Laden und einmaliger Verbrauch.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Montageplanspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Montageplanspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Montageplanspiel="Sechs Rezepte und neun Schuppengrößen, Schild und Vorräte, Drehung und Lage nach Laden, Hofstand lösen und neu montieren ohne zweite Zahlung.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kuebelfreikern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kuebelfreikern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kuebelfreikern="Drehung, Einlagern und Gartenstandort, freie und blockierte Stelle, Rückkehr, Laderegel und Kassenvergleich.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kuebelfreispiel="Sammlung4-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kuebelfreispiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kuebelfreispiel="Zwei gleichnamige Hortensien im Lager, Stuhl versetzen, Laden, gesperrter Zugang und Rückkehr genau eines Kübels.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Vasenplatzkern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Vasenplatzkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Vasenplatzkern="Gebundene Stiele, Mast, Geschirr, Tischrand, Faltung und Rückkehr, Teilverderb, Abbruch, Ladeprüfung und Ende der Tischbindung.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Vasenplatzspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Vasenplatzspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Vasenplatzspiel="Weltklick und Tischkarte, tatsächliche Tischhöhe, Sperre am Geschirr, Vorschau und Escape, Faltung, freier Tisch und Rückstellung nach Laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Tassenplatzkern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Tassenplatzkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Tassenplatzkern="Beide Gedecke, Auflage und Abstände, unbenutzter Vasenplatz, gesperrte Anlieferung, freier Tisch, Laden und Rückstellung ohne Kauf.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Tassenplatzspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Tassenplatzspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Tassenplatzspiel="Beide Tassenkarten, Klick auf Tischplatte, Becher und Henkel, Abbruch, Weltklick nach Laden und Rückkehr über die Tischkarte.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Dienstherkunft="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Dienstherkunft="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Dienstherkunft="Bei übereinstimmender Kennung und Port dürfen simulierte Meldungen eines vorhandenen Dienstes weder die Grafiksperre von GPU und Hybrid aufheben noch eine ausgeschaltete Verbindung einschalten.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Diagnoserecht="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Diagnoserecht="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Diagnoserecht="Kurzpflege und Sprechstunde bei abgeschalteter Pflanzengesundheit sperren. Nach Laden vollständige Anfragen des Einzelrats mit und ohne Befall vergleichen. Alte Auswahl und manuelle Pflege prüfen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Diagnosezugang="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Diagnosezugang="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Diagnosezugang="Im Botanikfenster den Kurzweg nach Widerruf prüfen, im offenen Pflanzenrat die Empfehlung mit und ohne Diagnose vergleichen und nach erneuter Vorschau einmal von Hand behandeln.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wetterbelege="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wetterbelege="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wetterbelege="Hagelverlust auf dicht gesätem Beet, vier gleichzeitige Wetterfolgen, stärkere Pflanzenschäden und ausgeschaltete Regeln gegen die Ernte und den geladenen Zustand prüfen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wetterbilanz="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wetterbilanz="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wetterbilanz="Im Hofbuch bei 120 % Schrift vier Wetterfolgen mit der angerechneten Wirkung vergleichen und über Rechnung oder Beetwahl ohne Änderung am Hof zurückkehren.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Startentwurf="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Startentwurf="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Startentwurf="Geänderten Port bei 120 % Schrift prüfen und verwerfen. Nach Rücknahme der Freigabe und nach Hardwarewahl darf eine simulierte verspätete Erfolgsmeldung das Profil nicht übernehmen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Starterkopie="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Starterkopie="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Starterkopie="Die eingebettete Skriptkopie im Speicher vergleichen und nach Kürzung, angehängtem Byte und einzelner Bitänderung abweisen. Kein Windows-Start.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Dorffreigabe="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Dorffreigabe="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Dorffreigabe="Automatische Dorfplanung mit gültiger Freigabe einmal dem Prüfdienst übergeben. Altstand ohne Vormerkung, Laden vor und nach Antwort, Budget, Ausfall, Widerruf und neuer Tag.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Dorfziel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Dorfziel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Dorfziel="Im Bereich Bloom Dynamics Leserecht und Tagesfreigabe prüfen, das Ziel bestätigen und nach Laden mit Prüfdienst nur auf ausdrücklichen Wunsch erneut planen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Regionalbelege="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Regionalbelege="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Regionalbelege="Drei Betriebskonten über 72 Tage mit eigenen Zahlungen, Zurückstellungen und veränderter Nachfrage vergleichen. Fremde, doppelte und falsch bewertete Belege abweisen. Altstand und Festpreise laden.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Regionalwahl="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Regionalwahl="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Regionalwahl="Mit 120 Prozent Schrift sechs Abnahmen nach Laden prüfen, Betrieb wechseln, Anbauvergleich öffnen und ab nächster Aussaat erlauben. Laufende Pläne erhalten und nach Widerruf nur lesen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(PflegewegKI="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(PflegewegKI="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(PflegewegKI="Pflegewege vor der Modellfrage nach Litern und Zeit eingrenzen. Nach Widerruf, erneuter Erlaubnis, Laden, gestiegenem und gesunkenem Bedarf sowie manueller Umplanung nachprüfen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Bedarfsgrenze="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Bedarfsgrenze="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Bedarfsgrenze="Begrenzte sechs Liter an eine Gartenkraft übertragen und nach Laden abrechnen. Bei zwei Kannen nach der ersten laden, für die zweite nur die noch nötigen zwei Liter gießen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Pflegewegrecht="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Pflegewegrecht="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Pflegewegrecht="Bei 120 Prozent Schrift Wasser und Zeit begrenzen, ungültige Eingabe sperren, Null und Abbruch erhalten, über Tagesplanung ändern, nach Laden ein Beet versorgen und die übrigen von Hand pflegen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Obstjahr="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Obstjahr="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Obstjahr="Fünf Rezepte an 56 Tagen, Stückpreise, Mengenabschlag der Rohware, Gebinde, Kosten, Jahreswechsel und Laden ohne Buchung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Obstglaeser="Sammlung8-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Obstglaeser="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Obstglaeser="Alle fünf Karten, Granatapfelernte, Gebindekauf, Abholung, zwei Nächte mit Laden und bezahlter Marktverkauf bei 120 %, Baumfenster mit reifen Früchten ohne Überlagerung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Produktzeit="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Produktzeit="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Produktzeit="Verkaufslohn, Eigenverkauf, Verderb älterer Ware, Zeitfenster, fehlender Bericht und Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Produktzeitspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Produktzeitspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Produktzeitspiel="Vergleich von heute und gestern, Lohn, unvollständiges Archiv und unveränderte Rückkehr zur Produktliste bei 120 %")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Fruchtformen="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Fruchtformen="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Fruchtformen="Fünf Baumfrüchte, Preis, Reife, Laden, eigene Fruchtkontur, Sorte und abgepflückte Krone")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Staudenstufen="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Staudenstufen="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Staudenstufen="Vier Jahreszeiten, drei Blattstufen, echtes Terrassenbeet, freier Kamerablick zum Talrand mit F10 und unveränderte Rückkehr")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Hausanschlag="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Hausanschlag="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Hausanschlag="Landhaus mit Türanschlag und Schließblech, acht vorderen Ladenstiften, Nummer am Vordach und Laternenlicht bei Tag und Abend")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Radspur="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Radspur="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Radspur="Acht Richtungen mit leerer, halber und voller Karre, Reifenkontakt nach Ausweichen am Haus, Pause und Rückstellung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Karrenlast="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Karrenlast="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Karrenlast="Schwere und leichte Ware bei gleicher Zahl, zwei Teilfahrten, Haltung und Beladung nach Laden bis zum Entladen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Zweigkontakt="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Zweigkontakt="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Zweigkontakt="Wildhecke mit örtlichem Kontakt, Pause, Erholung, gebaute Wand nach Laden und Rückstellung nach Abbau mit echtem Hinweg und Rückkehr")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Moebelmaserung="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Moebelmaserung="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Moebelmaserung="Messingstifte und Auflagen, Lasur am Sitz, unveränderter Nachbarstuhl, Maserung beim Umstellen von Stuhl und Tisch um 23°, Laden, Nahsicht und Rückkehr")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Blattbildspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Blattbildspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Blattbildspiel="Acht Formen und Schadenstexte am geteilten Beet bei 120 %, 15 und 96 % Bodenfeuchte, alte Spuren nach Laden, Nachbarbereich, Bestand und Nahaufnahme ohne Buchung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Fugenmooskern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Fugenmooskern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Fugenmooskern="Ausbreitung an Kanten, freie Strecke, Schnee, Trockenheit, Abrieb ohne Verdichtung und Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Fugenkartespiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Fugenkartespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Fugenkartespiel="Plattenmodell und Bodenkarte, Anzeige vor und nach einem Fußweg von 132 auf 126 Punkte, Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Bodenlagenspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Bodenlagenspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Bodenlagenspiel="Drei Weltaufrufe, vier Bodenarten, alle 101 Feuchtestufen, Streu, freie Kontur, Gießen und Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kronenboespiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kronenboespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kronenboespiel="Radieschen auf beiden Seiten einer Hecke im Modell, Böenkanal, Bodenvergleich, 14 und 15 Uhr, Lösen und Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wegfilmkern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wegfilmkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wegfilmkern="Wasserfilm in Mulde und auf Kuppe, Pflaster und Kies, Gefrieren über Nacht, Tauwetter, Altstand und ungültige Werte")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wegeisspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wegeisspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wegeisspiel="Karte und Materialkanäle für Flüssigkeit und Eis in zwei Höhenlagen, Zeitfortschritt, Laden und Hofwechsel")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Ernteschichtkern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Ernteschichtkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Ernteschichtkern="Krankheit und Urlaub bei der Abholung ausklammern, gebuchte Vertretung nach Laden einmal berücksichtigen")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Ernteersatzkern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Ernteersatzkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Ernteersatzkern="Szenario D mit und ohne Ersatz, echte Ernte und Abholung, Lohnfortzahlung, Zusatzlohn, Ausfall oder Erlös und Bonus")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholdienstespiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholdienstespiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholdienstespiel="Vor der Zusage zwei Abholabende prüfen, vorgeschlagene Vertretung buchen und ohne Unterschrift zum selben Angebot zurückkehren")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholkuehlungkern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholkuehlungkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholkuehlungkern="Heimfahrt, Güte, Verfall, Traglast, Zeit bis Mitternacht und frühere Abholung bei zwei Zusagen nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholkuehlungspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholkuehlungspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholkuehlungspiel="Kühlware vor Zusage mit zwei Terminen, Schichtsperre, Rückweg und bestätigte Umlagerung zum Haus")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Lieferfokuskern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Lieferfokuskern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Lieferfokuskern="Zwei Lieferanten, früherer Wareneingang und verschobene Leuchte vor und nach Beginn des Engpasses sowie nach Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Lieferfokusspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Lieferfokusspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Lieferfokusspiel="Lieferzeile bei großer Schrift zur betroffenen Sendung und zum Regal, Rückkehr ohne Kauf, parallele Vertragslücke und Hofwechsel")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wartungsplankern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wartungsplankern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wartungsplankern="Fällige Kosten beider Wege, Kühlbetrieb, Brause, Rechnungen und drei Buchungsgrenzen mit Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wartungsplanspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Wartungsplanspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wartungsplanspiel="Beide vorhandenen Aufträge aus der Prognose erreichen und nach Zahlung mit gleichem Gerät und Restbetrag zurückkehren")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kuehlfristkern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kuehlfristkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kuehlfristkern="Drei Nächte bis zur späteren Heimfahrt, Laden, Stromlimit, echter Verderb nach Ausfall und bezahlte Abholung am letzten haltbaren Abend")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kuehlhitzekern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kuehlhitzekern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kuehlhitzekern="Drei Nächte bei heutigem Hitzebedarf ohne zweiten Zuschlag und erste Stromzahlung am heißen Abend")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Kuehlfristspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Kuehlfristspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kuehlfristspiel="Schuppen aus dem Vertrag erreichen, drei Betriebsarten vergleichen und zum selben Abholabend ohne Fahrt zurückkehren")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Heimladungskern="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Heimladungskern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Heimladungskern="Drei Chargen, zwei Güten und konkurrierende Abholungen mit eigener Fahrt oder Mira, Restzeit nach Laden, Abbruch und wirklicher Hauszugang")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Heimladungsspiel="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Heimladungsspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Heimladungsspiel="Heimfahrt aus dem Vertragsentwurf starten, unterwegs laden, Rücktransport im Handel und Teilmenge am zweiten Abend erst nach Entladung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Absatzblick="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Absatzblick="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Absatzblick="Erwartete Ernte je Güte und Preis, Rückkehr und leere Liste im Hofbuch")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Absatzsprung="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Absatzsprung="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Absatzsprung="Derselbe Saatentwurf, Preis und Absatz für sechs Erbsen im Hofbuch und im Saatplan")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Frostversicherungswahl="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Frostversicherungswahl="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Frostversicherungswahl="Hofkasse, Wahl bei großer Schrift, Kündigung vor dem ersten Beitrag und Grunddeckung")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Frostversicherung="Obstgarten-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Frostversicherung="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Frostversicherung="Jahreswechsel, gedeckter Spätfrost und stärkerer Hagel, Abrechnung nach Laden und Tarifwechsel")  # ↳ Beschreibt die belegte Wirkung.

LOG.update(Spuelwasser="Topfreste-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Spuelwasser="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Spuelwasser="Gemeinsamer Wasservorrat für mehrere Ansätze, mit und ohne Trichter, Verbrauch und Topfrest nach dem Laden")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Topfrestseiten="Topfreste-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Topfrestseiten="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Topfrestseiten="Vollständiges Geleeglas und drei größere Teilreste auf zwei Seiten, Verbrauch eines Glases und Rückkehr nach dem Laden")  # ↳ Beschreibt die belegte Wirkung.

# BP-102.04 bis 102.10: Körpersprache der Figuren und Alltag der Hühner. Die Clientproben laufen im vollständigen Linux-Lauf des Pakets.
LOG.update(Figurenspiel="Sammlung3-Linux")  # ↳ Standbein, Gesten, Blicke, Gespräch, Wegbögen, Haltungen und der Hühneralltag stammen aus demselben Lauf.
PROBE_TYPES.update(Figurenspiel="Spiel")  # ↳ Eine Clientprobe der Darstellung, ohne eigene Kernprobe.
EVIDENCE.update(Figurenspiel="Standbein, Gesten nach Wetter und Arbeit, Begegnung mit Blick und Nicken, Gespräch, Wegbögen, Haltungen ohne eigene Pose, Ausweichen auf dem Weg, Scharren, Putzen, Kopfnicken und Wetterhaltung der Hühner sowie Pause im Linux-Client ohne Bildausgabe")  # ↳ Nennt die belegten Teile der Körpersprache von Menschen und Hühnern.

# BP-035.03: Paprika und Cayenne-Chili als Kulturformen einer Art. Kern, Pflanzenbuch und Beetdeckung stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Paprikakern="Capsicum-Linux", Paprikaspiel="Capsicum-Linux")  # ↳ Beide Belege gehören zum Lauf mit Paprika und Cayenne-Chili.
PROBE_TYPES.update(Paprikakern="Kern", Paprikaspiel="Spiel")  # ↳ Trennt Namen, Klima, Fruchtwechsel und Hofküche von Pflanzenbuch und Beetbild.
EVIDENCE.update(Paprikakern="Art und Kulturformen, Suche, Frostgrenze, Fruchtwechsel, Hofküche, Beetrat, ältere Spielstände und Regalplätze im Linux-Kern", Paprikaspiel="Pflanzenbuch mit Peperoni und Chili sowie Beetdeckung von Paprika und Chili im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.
# BP-094.14: Talgeschichte mit Kapiteln, Briefen und Anliegen. Kern und Fenster stammen aus demselben Linux-Lauf.
LOG.update(Geschichtekern="Sammlung8-Linux", Geschichtespiel="Sammlung8-Linux")  # ↳ Katalog, Ablauf, Schutz und Fenster stammen aus demselben Lauf.
PROBE_TYPES.update(Geschichtekern="Kern", Geschichtespiel="Spiel")  # ↳ Trennt Regeln und Ladeprüfung im Kern von der Bedienung im Fenster.
EVIDENCE.update(Geschichtekern="Katalog mit zwölf Kapiteln und 36 Anliegen, Ablauf mit Dank, Überspringen, Verfall und Abschluss, Jahreszeitlänge, älterer Hof, 21 abgewiesene veränderte Spielstände, zwei gespielte Höfe und ein Weg zu jedem Anliegen", Geschichtespiel="Fenster, Hofpost, Hofchronik, Vorhaben und Hofsuche mit allen Texten ungekürzt, Zeigen zu Verkauf, Ernte, Dorfanfragen und Dorfschau, Überspringen ohne Buchung und Kapitelende nach einer Jahreszeit, Kapitel bei 1280 × 720 und 113 % Seitenfenster über der Werkzeugleiste")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.
# BP-094.15: Meisterbrief des Tals als Ziel nach drei Jahren. Kern und Seite stammen aus demselben Linux-Lauf.
LOG.update(Meisterkern="Sammlung6-Linux", Meisterspiel="Sammlung6-Linux")  # ↳ Regeln, Ablauf, Schutz und Seite stammen aus demselben Lauf.
PROBE_TYPES.update(Meisterkern="Kern", Meisterspiel="Spiel")  # ↳ Trennt Regeln und Ladeprüfung im Kern von der Bedienung auf der Seite.
EVIDENCE.update(Meisterkern="Schwellen und Texte, Frist ohne Buchung, Wege der Bedingungen, drei Jahre je Frist mit Zwischenzeugnis, Prüfung und verdientem Brief, Hofchronik, Speichern und 24 abgewiesene veränderte Spielstände", Meisterspiel="Seite Meisterbrief mit drei Fristen und sechs Bedingungen, Ankündigung auf der Hofpostkarte, Wege aus Hofpost und Übersicht, Zeigen zu Kapitel, Dorfschau, Verkauf und fehlender Anlage und Wahl ohne Buchung im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

# BP-103.18, BP-118.02, BP-006.03, BP-105.06 und BP-136.07: Jahreszeitenwechsel in Hofpost und Talbote, Startbild und Titelbild beim Programmstart, lesbare Texte, freie Sprechblase und erstes Beet aus der Nähe im Lernweg. Ein Lauf für alle sieben Belege.
LOG.update(Jahreszeitkern="Sammlung1-Linux", Jahreszeitspiel="Sammlung1-Linux", Startbildspiel="Sammlung1-Linux", Titelspiel="Sammlung1-Linux", Lesbarspiel="Sammlung1-Linux", Sprechblasespiel="Sammlung1-Linux", Erstesbeetspiel="Sammlung1-Linux")  # ↳ Kern, Karte, Startbild, Titelbild, Lesbarkeit und Sprechblase gehören zum selben Lauf.
PROBE_TYPES.update(Jahreszeitkern="Kern", Jahreszeitspiel="Spiel", Startbildspiel="Spiel", Titelspiel="Spiel", Lesbarspiel="Spiel", Sprechblasespiel="Spiel", Erstesbeetspiel="Spiel")  # ↳ Trennt Meldung und Talbote im Kern von Karte, Projekteinstellung, Titelbild, Texten und Sprechblase im Client.
EVIDENCE.update(Jahreszeitkern="Vier Wechsel im ersten Jahr mit Saisonware, Aufschlag, Fachmarkt und Talbote, ohne Buchung, nach dem Laden ohne Wiederholung, mit Gegenproben ohne Markt und bei abgeschalteter Hofpost", Jahreszeitspiel="Karte am ersten Sommermorgen, Ansehen öffnet den Talboten, Zeilen aller vier Jahreszeiten und Laden ohne zweite Karte im Linux-Client ohne Bildausgabe", Startbildspiel="Projekteinstellung und Bilddatei des Startbilds im Linux-Client, ohne Ansicht unter Windows", Titelspiel="Titelbild vor dem Hof mit stehender Zeit, eine Haupthandlung, Wege zu Spielständen, Spielmenü und Spielhilfe, Enter, Esc und Tastaturfokus, neuer Hof mit „Spiel beginnen“, nicht über Platzwahl und Nachtruhe, drei Formate und drei Skalierungen im Linux-Client ohne Bildausgabe", Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung und Zähltext in der Einzahl im Linux-Client ohne Bildausgabe", Sprechblasespiel="Sprechblase an jeder markierten Schaltfläche im geführten ersten Verkauf ohne verdeckte Schaltfläche oder Beschriftung, Ausruhen mit offenem Seitenfenster und Zum Markt bringen neben Hofstand, kein Schließen-Kreuz verdeckt, im Linux-Client ohne Bildausgabe", Erstesbeetspiel="Im Lernweg fährt die Kamera nach „Beete anlegen“ an das erste Beet heran, ohne Lernweg bleibt sie stehen")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme ableiten.

# BP-006.04 und BP-105.07: Seiten des Hauptmenüs für neues Spiel, Laden, Einstellungen und Mitwirkende sowie die Tastenbelegung als Übersicht. Das Titelbild (BP-006.03) bekam dafür neue Zeilen und wird im selben Linux-Lauf neu belegt.
LOG.update(Titelspiel="Sammlung4-Linux", Hauptmenuespiel="Sammlung17-Linux", Tastenspiel="Sammlung25-Linux")  # ↳ Titelbild und Tastenübersicht aus dem Sammellauf, das Hauptmenü samt Kopie in den Spielständen aus dem Sammellauf 17.
PROBE_TYPES.update(Hauptmenuespiel="Spiel", Tastenspiel="Spiel")  # ↳ Beide sind Bedienproben im Client.
EVIDENCE.update(Titelspiel="Titelbild vor dem Hof mit stehender Zeit, einer Haupthandlung, sechs Wegen, vier Seiten neben der Spalte, Enter, Esc, F6 und Tab, Begrüßung danach, nicht über Platzwahl und Nachtruhe, drei Formate und drei Skalierungen mit jeder Seite und der Tastenübersicht im Linux-Client ohne Bildausgabe", Hauptmenuespiel="Laden mit Sicherung des geöffneten Hofs, Gründung nur auf freiem Platz, volle Plätze ohne Überschreiben, „Hier weiterspielen“ mit Erklärung der Kopie, ohne geöffneten Hof ausgeblendet und mit Wiederanlage der fehlenden Datei des laufenden Hofs, Lautstärke, Musik und Grafikstufe sowie Rückwege aus Ton, Grafik, Bedienung und Spielständen im Linux-Client ohne Bildausgabe", Tastenspiel="Alle belegbaren Tasten in zwei Spalten, belegte Taste mit Funktion, R und Ziffern mit Grund, Esc und zweiter Klick, Standardtasten ohne Einfluss auf Fenster und Schrift, Wege aus Hauptmenü und Bedienung, Anleitung, Möglichkeiten, Spielhilfe und Meldung der Ego-Ansicht mit den belegten Tasten im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der drei Belege.

# BP-103.04 und BP-034.13: Winterruhe der Obstbäume und Fallobst. Kern und Client stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Obstruhekern="Sammlung6-Linux", Obstruhespiel="Sammlung6-Linux", Fallobstkern="Sammlung6-Linux", Fallobstspiel="Sammlung6-Linux")  # ↳ Alle vier Belege gehören zum Lauf Waldaustrieb.
PROBE_TYPES.update(Obstruhekern="Kern", Obstruhespiel="Spiel", Fallobstkern="Kern", Fallobstspiel="Spiel")  # ↳ Trennt Rechnung und Speicherstand von der Bedienprobe.
EVIDENCE.update(Obstruhekern="Kältestunden, Ende der Ruhe und Austrieb zweier Winter, spätester Austrieb, Laden und unzulässige Stände im Linux-Kern", Obstruhespiel="Kronenkarte gleich dem Kern, Standortfenster und Laden im Linux-Client ohne Bildausgabe",  # ↳ Nennt den Umfang der Prüfarten zur Winterruhe.
                Fallobstkern="Fallen, Faulen, Auflesen, Sichten, Küche, Rollsammler, Laden und unzulässige Stände im Linux-Kern", Fallobstspiel="Liegendes Obst im Baummodell, Standortfenster, Weltmenü an Baum und Haus und Laden im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Prüfarten zum Fallobst.
# BP-056.08 und 094.07: Fertigkeiten der Hofleitung und Freischaltungen. Kern und Reiter der Hofchronik stammen aus demselben Linux-Lauf.
LOG.update(Fertigkeitskern="Sammlung4-Linux", Fertigkeitsspiel="Sammlung4-Linux")  # ↳ Fächer, Stufen, Kniffe und der Reiter Fertigkeiten stammen aus demselben Lauf.
PROBE_TYPES.update(Fertigkeitskern="Kern", Fertigkeitsspiel="Spiel")  # ↳ Trennt Erfahrung und Freischaltungen im Kern von der Bedienung in der Hofchronik.
EVIDENCE.update(Fertigkeitskern="Katalog, Wachstum durch eigene Arbeit, Kniffe, Hausrezepte, Freischaltung über den Rang und zwölf abgewiesene Manipulationen mit Laden", Fertigkeitsspiel="Reiter Fertigkeiten über Hofbuch, Meldekarte, Hofpost und Hofsuche, eine Stufe durch eigene Arbeit, Hausrezept in der Hofküche, Speichern und Laden ohne neue Meldung")  # ↳ Nennt die belegten Teile der Fertigkeiten.

# BP-103.15: Bodentemperatur in Saattiefe. Kern und Saatplan stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Saattiefekern="Saattiefe-Linux", Saattiefespiel="Saattiefe-Linux")  # ↳ Beide Belege gehören zum Lauf der Bodentemperatur.
PROBE_TYPES.update(Saattiefekern="Kern", Saattiefespiel="Spiel")  # ↳ Trennt Bodenwelle, Messung und Kälte von der Bedienprobe.
EVIDENCE.update(Saattiefekern="Keimwerte, Bodenwelle, Messung, Saatplan, Kälte nach der Aussaat, Laden und Gegenproben im Linux-Kern", Saattiefespiel="Weltmenü, Saatplan mit Messen, Warnung an der Freigabe und Aussaat trotz Warnung im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

# BP-040.04 und BP-040.05: Kohlpause mit Romanesco, Ölrettich und Phacelia. Kern und Spiel stammen aus demselben Linux-Lauf.
LOG.update(Kohlpausekern="Sammlung1-Linux", Kohlpausespiel="Sammlung1-Linux")  # ↳ Beide Belege gehören zum Lauf der Kohlpause.
PROBE_TYPES.update(Kohlpausekern="Kern", Kohlpausespiel="Spiel")  # ↳ Trennt Regeln, Güte und Speicherstand von der Bedienprobe.
EVIDENCE.update(Kohlpausekern="Romanesco und Brokkoli, Ölrettich und Phacelia, Radieschen, Pausenende, Laden und Gegenproben im Linux-Kern", Kohlpausespiel="Beetfenster mit Hinweis und Ausweichbeet, Zwischenfrüchte, Ursachen-Seite, Textbreiten und Laden im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

# BP-094.13: Gäste im Tal. Kern und Seiten stammen aus demselben Linux-Lauf.
LOG.update(Gaestekern="Sammlung1-Linux", Gaestespiel="Sammlung1-Linux")  # ↳ Kern und Seiten der Gäste im Tal stammen aus demselben Lauf.
PROBE_TYPES.update(Gaestekern="Kern", Gaestespiel="Spiel")  # ↳ Trennt Lohn, Gästetag und Ladeprüfung von den Texten in Hofchronik und Haushaltsbuch.
EVIDENCE.update(Gaestekern="Anteil je Rang, unveränderter Lohn ohne Gäste, Ruhetage, Etat, Gästetag für einen Abend, Meldung, Haushaltsbuch, ältere Lohnzettel und abgewiesene veränderte Spielstände", Gaestespiel="Satz der Hofchronik und Meldung zu allen sieben Rängen sowie Erklärung im Haushaltsbuch mit Gästetag ohne gekürzten Text")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.

# BP-014.06: Baugebühr für weitere Gewächshäuser und Schuppen. Kern und Bauplan stammen aus demselben Linux-Lauf.
LOG.update(Baugebuehrkern="Sammlung1-Linux", Baugebuehrspiel="Sammlung1-Linux")  # ↳ Kern und Bauplan der Baugebühr stammen aus demselben Lauf.
PROBE_TYPES.update(Baugebuehrkern="Kern", Baugebuehrspiel="Spiel")  # ↳ Trennt Rechenweg und Buchung von Bauplan, Bauvergleich und Schaltflächen.
EVIDENCE.update(Baugebuehrkern="Gebühr je vorhandenem Haus, Direktbau, Eigenbau beim Abstecken, Baustelle zählt mit, Versetzen, Erweiterung, Rückkauf, verworfene Baustelle, fehlender Cent, andere Bauten, Anlagenbuch und Laden", Baugebuehrspiel="Bauplan, Bauvergleich und Schaltflächen nennen die Gebühr, Eigenbau gesperrt bis zur Gebühr, Abstecken und Auftrag gebucht, vierstellige Beträge ohne gekürzten Text, Laden")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.

LOG.update(Fallobstschutzkern="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Fallobstschutzkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Fallobstschutzkern="Fünf Äpfel bleiben nach Baumabbau und Laden einmal verwertbar. Eine Sichtung für zwei Apfelbäume zählt einmal. Falsche Herkunft und eine zu große Menge werden abgewiesen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Tassengriffspiel="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Tassengriffspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Tassengriffspiel="Becher, Henkel und Untertasse öffnen die richtige Karte am gedrehten Tisch. Auf der Terrasse und im Garten bleiben beide Gedecke getrennt.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Topfgewinn="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Topfgewinn="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Topfgewinn="Am fast vollen Geleetopf stimmen tatsächlicher Zuwachs, verschüttete Menge und Überhang. Bei vollem Topf bleibt der Zuwachs null.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Topfvorschau="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Topfvorschau="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Topfvorschau="Die Rezeptprüfung zeigt für Granatapfelgelee die verbleibende Füllmenge und den Verlust vor der Bestätigung.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Ratdienstspiel="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Ratdienstspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Ratdienstspiel="Die simulierte Fehlwahl lässt den Rat offen. Ein Dienstfehler führt zur manuellen Pflege am selben Beet. Erst nach erneuter Prüfung ist lokaler Rat ohne Wasserbuchung verfügbar.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Topfverlustkern="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Topfverlustkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Topfverlustkern="Abbau und Bauteilverkauf binden die Topfreste an die bestätigte Küche. Geänderte Reste erzwingen eine neue Entscheidung. Die Hofkasse erhält den Erlös genau einmal.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Topfverlustspiel="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Topfverlustspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Topfverlustspiel="Der Inspektor und die Hofkasse warnen vor dem Verlust der Topfreste. Behalten, Abbau und Verkauf werden getrennt geprüft.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Modellordnerspiel="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Modellordnerspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Modellordnerspiel="Fester Modellordner und Offline-Hinweis für drei CPU-Profile. Die Probe prüft Startargumente mit und ohne Downloadfreigabe ohne Netzabruf oder Prozessstart.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Zuchtfolge="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Zuchtfolge="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Zuchtfolge="Vier Runden Buschbohnen bis zur vierten Generation mit vier Kreuzungen und sechs Hofsorten. Der erste Rangwechsel der Auslese bleibt nach Laden wirksam. Vergleich der Widerstandskraft bei Erbsen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Giessfortsetzungkern="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Giessfortsetzungkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Giessfortsetzungkern="Erneute Flächenwahl nach Abbruch auf dem Hinweg. Der Restschritt, der vorgemerkte Bedarf und die Rücklage bleiben berücksichtigt.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Giessfortsetzungspiel="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Giessfortsetzungspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Giessfortsetzungspiel="Laufende Aufträge prüfen, nach dem Abbruch erneut ziehen und fünf Ziele mit 19 l nach Laden bestätigen.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholnachtkern="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholnachtkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholnachtkern="Volle und teilweise Abholung, Mindestmenge und Kassengrenze mit Bonus. Verkauf, Abbruch, Laden und Rückgewinnung nur aus der Restmenge.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Abholnachtspiel="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Abholnachtspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Abholnachtspiel="Die Nachtvorschau zeigt bei heute ablaufender Ware den Vertragsabruf getrennt von der Kühlung. Der Aufruf bucht nichts.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Vasengriffspiel="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Vasengriffspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Vasengriffspiel="Die Keramik am versetzten Tisch bleibt nach Laden aus schräger Sicht erreichbar. Der Raum neben dem Hals bleibt frei und die davorstehende Tasse hat Vorrang.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Saatrampe="Hofgriffe-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Saatrampe="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Saatrampe="Fünfter Posten nach Teilabholung und Laden, geänderter Saatwunsch, Rückkehr zum gespeicherten Saatplan und Aussaat nach der Restabholung.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Glasbelegungkern="Glasbelegung-Linux")  # ↳ Bindet die Prüfung an den gemeinsamen Lauf.
PROBE_TYPES.update(Glasbelegungkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Glasbelegungkern="Personalpflege sperrt Einbau und Bedienung von Dachfenster und Schattierung am selben Gewächshaus. Gegenrichtung, Abbruch und Laden prüfen die eindeutige Belegung.")  # ↳ Beschreibt die belegte Wirkung.
# BP-034.03 und 034.04: Birne, Kirsche, eigene Fruchtformen und Obstgläser. Kern und Client stammen aus demselben Linux-Lauf.
LOG.update(Fruchtformkern="Sammlung2-Linux", Fruchtformspiel="Sammlung2-Linux")  # ↳ Bindet Obstbaumkern, Obstgläser, Fruchtformen und Hofatlas an denselben Lauf.
PROBE_TYPES.update(Fruchtformkern="Kern", Fruchtformspiel="Spiel")  # ↳ Trennt Ernte, Lager und Küche im Kern von Bild und Bedienung im Client.
EVIDENCE.update(Fruchtformkern="Birne und Kirsche mit Kauf, Ernte, Lager, Pollen und Verkauf sowie fünf neue Gläser aus Baumobst", Fruchtformspiel="Fruchtformen aller Baumfrüchte am Baum, Birne und Kirsche im Hofatlas und Kirschkonfitüre ohne eigene Ernte bis zur Sorte")  # ↳ Nennt die belegten Teile, ohne Windows oder persönliche Abnahme abzuleiten.

# BP-035.04: Rose und Lilie als Schnittblumen mit eigenen Blütenformen. Kern und Client stammen aus demselben Linux-Lauf.
LOG.update(Schnittblumenkern="Sammlung2-Linux", Schnittblumenspiel="Sammlung2-Linux")  # ↳ Bindet Beet, Strauß, Vase und Blütenformen an denselben Lauf.
PROBE_TYPES.update(Schnittblumenkern="Kern", Schnittblumenspiel="Spiel")  # ↳ Trennt Anbau und Verkauf im Kern von Bild und Bedienung im Client.
EVIDENCE.update(Schnittblumenkern="Rose und Lilie mit Art, Nachfrage, Dorfschau, Kühlung, Beet, Kompost, drei Schnitten in Premium, Strauß am Hofstand und Lilienvase, Wiesenblumen aus der eigenen Wiese bis zum verkauften Wiesenstrauß, Zinnien und Schmuckkörbchen aus Saat mit drei und vier Schnitten bis zum verkauften Zinnienstrauß", Schnittblumenspiel="Blütenformen in vier Beetvarianten, Vase und Auslage je Blumenart, Rosenstrauß über Handel und Floristik verkauft, Lilienvase über das Weltmenü, Wiesenstrauß über die Standortansicht der Wiese")  # ↳ Nennt die belegten Teile, ohne Windows oder persönliche Abnahme abzuleiten.

# BP-035.05: Grasnarbe abtragen und Rasen ansäen. Kern und Client stammen aus demselben Linux-Lauf.
LOG.update(Rasenkern="Sammlung2-Linux", Rasenspiel="Sammlung2-Linux")  # ↳ Bindet Abtragen, Ansaat und Pinsel an denselben Lauf.
PROBE_TYPES.update(Rasenkern="Kern", Rasenspiel="Spiel")  # ↳ Trennt Wiesenraster und Kasse im Kern von der Bedienung im Client.
EVIDENCE.update(Rasenkern="Grasnarbe abgetragen und nach sechs Nächten kahl, Spielrasen nur auf kahle Erde gesät, geschlossene Narbe und zweiter Strich ohne Saat, Keimen bis zur geschlossenen Narbe, Tritt, Licht und dunkle Stellen", Rasenspiel="Wiesenpinsel mit Abtragen und Spielrasen über Mehr → Rasen mähen, Preis vor dem Klick, nach Laden gleich")  # ↳ Nennt die belegten Teile, ohne Windows oder persönliche Abnahme abzuleiten.


# BP-035.55: Aubergine als Beetkultur. Kern und Beetdeckung stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Auberginekern="Sammlung2-Linux", Auberginespiel="Sammlung2-Linux")  # ↳ Beide Belege gehören zum Lauf mit der Aubergine.
PROBE_TYPES.update(Auberginekern="Kern", Auberginespiel="Spiel")  # ↳ Trennt Namen, Klima, Fruchtwechsel und Hofküche vom Beetbild.
EVIDENCE.update(Auberginekern="Art, Suche, Grundsaat, Frostgrenze, Fruchtwechsel, Hofküche, Beetrat, ältere Spielstände und Regalplätze im Linux-Kern", Auberginespiel="Beetdeckung der Aubergine im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

# BP-035.56: Lauch und Pastinake als Wintergemüse. Kern und Beetdeckung stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Wintergemuesekern="Sammlung2-Linux", Wintergemuesespiel="Sammlung2-Linux")  # ↳ Beide Belege gehören zum Lauf mit Lauch und Pastinake.
PROBE_TYPES.update(Wintergemuesekern="Kern", Wintergemuesespiel="Spiel")  # ↳ Trennt Namen, Klima, Fruchtwechsel und Handel vom Beetbild.
EVIDENCE.update(Wintergemuesekern="Arten mit Saatgutbeleg, Suche, Grundsaat, Frostgrenze, Fruchtwechsel, Abnehmer, Beetrat, ältere Spielstände und Regalplätze im Linux-Kern", Wintergemuesespiel="Beetdeckung von Lauch und Pastinake im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

# BP-035.57: Schwarzwurzel und Radicchio. Kern und Beetdeckung stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Schwarzwurzelkern="Sammlung2-Linux", Schwarzwurzelspiel="Sammlung2-Linux")  # ↳ Beide Belege gehören zum Lauf mit Schwarzwurzel und Radicchio.
PROBE_TYPES.update(Schwarzwurzelkern="Kern", Schwarzwurzelspiel="Spiel")  # ↳ Trennt Namen, Klima, Fruchtwechsel und Handel vom Beetbild.
EVIDENCE.update(Schwarzwurzelkern="Arten, Suche, Grundsaat, Frostgrenze, Fruchtwechsel, Abnehmer, Beetrat, ältere Spielstände und Regalplätze im Linux-Kern", Schwarzwurzelspiel="Beetdeckung von Schwarzwurzel und Radicchio im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

# BP-100.03: Ego-Ansicht der Hofperson. Kern und Client stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Egokern="Sammlung2-Linux", Egospiel="Sammlung2-Linux")  # ↳ Beide Belege gehören zum Lauf Egoansicht.
PROBE_TYPES.update(Egokern="Kern", Egospiel="Spiel")  # ↳ Trennt den Gehbefehl im Kern von Kamera und Bedienung im Client.
EVIDENCE.update(Egokern="Schritte in Blickrichtung über den Gehbefehl, gleiches Ziel, Richtungswechsel, Ablehnung, Laden und laufende Arbeit im Linux-Kern", Egospiel="Taste und Kameramenü, Auge im Kopf, Blick, Gehen, Anhalten, Rückkehr und unveränderter Spielstand im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

# BP-071.10: Steuern auf den Hofgewinn. Kern und Hofkasse stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Steuerkern="Sammlung3-Linux", Steuerspiel="Sammlung3-Linux")  # ↳ Beide Belege gehören zum Lauf der Steuern.
PROBE_TYPES.update(Steuerkern="Kern", Steuerspiel="Spiel")  # ↳ Trennt Tarif, Bescheid und Buchung von der Bedienprobe.
EVIDENCE.update(Steuerkern="Tarif 2026, Bescheid mit Freibetrag, Vortrag und Schätzung, drei Steuerjahre mit Zahlungen und Zuschlägen, manipulierte Spielstände und gespielter Hof über zwei Jahre im Linux-Kern", Steuerspiel="Hofkasse → Kassenstand → Steuern, Hofsuche, Erklärung, Bescheid, Kassenstand und Ergebnisrechnung im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der beiden Prüfarten.

# BP-101.10: Laub als Bildrahmen. Lage, Jahreszeit und Zurückziehen prüft der vollständige Linux-Client ohne Bildausgabe.
LOG.update(Rahmenspiel="Sammlung3-Linux")  # ↳ Bindet die Clientprobe des Laubrahmens an seinen Lauf.
PROBE_TYPES.update(Rahmenspiel="Spiel")  # ↳ Eine Probe im Client.
EVIDENCE.update(Rahmenspiel="Lage an beiden oberen Bildecken, freie Bildmitte bei 4:3, 16:9 und 21:9, Jahreszeiten, Zurückziehen und unveränderter Spielstand im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# BP-101.02: Schollen, Krümel und Stechkante an frei gemalten Flachbeeten. Die Modellprobe läuft im Linux-Client ohne Bildausgabe.
LOG.update(Schollenspiel="Sammlung3-Linux")  # ↳ Bindet die Probe der umgegrabenen Erde an den gemeinsamen Lauf mit Laubrahmen und Hüttentür.
PROBE_TYPES.update(Schollenspiel="Spiel")  # ↳ Eine Probe im Client.
EVIDENCE.update(Schollenspiel="Schollen nach dem Umgraben, feine Krümel nach der Saat, Füße in der Krume, dunkle Stechkante, Schollen im Hochbeet mit Abstand zu den Brettern, gleiche Variante, Obergrenze im Großbeet und Feuchteanzeige am geladenen Beet")  # ↳ Nennt den Umfang ohne Bildvergleich.

# BP-101.05: Gießkanne, Holzeimer und Weidenkorb von Poly Haven vor der Tür der eigenen Hütte. Die Lageprobe läuft im Linux-Client ohne Bildausgabe.
LOG.update(Tuerspiel="Sammlung3-Linux")  # ↳ Stammt aus demselben Lauf wie die Schollen.
PROBE_TYPES.update(Tuerspiel="Spiel")  # ↳ Eine Probe im Client.
EVIDENCE.update(Tuerspiel="Gießkanne und Holzeimer am Boden rechts der Tür, Weidenkorb links, frei von Stufe, Blumenkästen, Blumentopf und Kletterpflanze, getrennt, in der Grundfläche und nur an der eigenen Hütte")  # ↳ Nennt die geprüften Lageregeln.

# BP-066.11: Börse im Tal. Kern und Fenster stammen aus demselben Linux-Lauf.
LOG.update(Boersekern="Sammlung3-Linux", Boersespiel="Sammlung3-Linux")  # ↳ Kurse, Meldungen und Fenster der Börse stammen aus demselben Lauf.
PROBE_TYPES.update(Boersekern="Kern", Boersespiel="Spiel")  # ↳ Trennt die Kursrechnung im Kern von der Bedienung im Fenster.
EVIDENCE.update(Boersekern="Vier Höfe über 120 Tage mit Kurs, Wochenmarkt, Band, Meldungen, Modellwahl samt Rückfall, Anhalten, Laden und 30 beschädigten Spielständen", Boersespiel="Talbote, Fenster mit Wochenmarkt und Meldungen, Anhalten, Fortsetzen, Hofsuche und Einschalten auf einem älteren Hof")  # ↳ Beschreibt den Umfang beider Belege.
# BP-066.12: Weltmarkt-Modul der Börse. Kern und Fenster stammen aus dem Linux-Lauf der Sammellandung 8.
LOG.update(Weltmarktkern="Sammlung8-Linux", Weltmarktspiel="Sammlung8-Linux")  # ↳ Beide Belege des Weltmarkts gehören zum selben Lauf.
PROBE_TYPES.update(Weltmarktkern="Kern", Weltmarktspiel="Spiel")  # ↳ Trennt Lesung und Grundstimmung im Kern von Abruf und Fenster im Client.
EVIDENCE.update(Weltmarktkern="Sieben Formen einer Eurostat-Antwort, zwölf Ablehnungen ohne Absturz, Schalter, Hofpost je Monat, sechs Zwillingspaare über 112 Tage, Ausschalten und beschädigte Spielstände", Weltmarktspiel="Verweis in der Börse, Hofsuche, Einschalten mit Ersatzquelle, Zwischenspeicher ohne Hofdaten, Abruf von Hand, Fehler und neuer Versuch, Breiten aller Texte und Bedienregeln")  # ↳ Was die beiden Proben belegen.
LOG.update(Konkurrenzkern="Sammlung6-Linux", Konkurrenzspiel="Sammlung6-Linux")  # ↳ Kernregel, Kassen und Fenster der Nachbarhöfe am Markt stammen aus demselben Lauf.
PROBE_TYPES.update(Konkurrenzkern="Kern", Konkurrenzspiel="Spiel")  # ↳ Trennt die Wirtschaft der Betriebe im Kern von der Bedienung im Fenster.
EVIDENCE.update(Konkurrenzkern="Drei Welten über 120 Tage mit Zwilling ohne Nachbarhöfe, Saatgut aus eigener Kasse, Lieferungen ins Marktangebot, Ausweichen, Lagern, Schalter, Bloom World und beschädigte Kassen", Konkurrenzspiel="Gründungstag, Verweis aus der Börse, drei Karten mit Kasse, Feld und Preiswirkung, Breite aller Waren, Anhalten, Zulassen, Rückwege, Hofsuche und älterer Hof ohne Börse")  # ↳ Beschreibt den Umfang beider Belege.
# BP-086.03: Betriebsbuch, Reaktion und Marktanteile der Nachbarhöfe. Kernregel, Betriebsbuch und Fenster stammen aus demselben Lauf.
LOG.update(Konkurrenzkern="Sammlung25-Linux", Konkurrenzspiel="Sammlung25-Linux", Betriebskern="Sammlung25-Linux")  # ↳ Alle drei Belege der Nachbarhöfe gehören zum Lauf dieses Pakets.
PROBE_TYPES.update(Betriebskern="Kern")  # ↳ Das Betriebsbuch läuft im vollständigen Kernlauf.
EVIDENCE.update(Betriebskern="Zwei Welten über 168 Tage mit Zwilling ohne Nachbarhöfe: Bilanz je Hof an jedem Morgen mit Pacht, Löhnen, Lager, Zinsen, Einrichtung, Saatgut, Erlös, Kredit und Tilgung, Wachsen und Schrumpfen, Kredit mit Abverkauf, Aufgabe und Nachfolge, Reaktionen der drei Höfe, Ernteausfall, Marktanteile, ältere Spielstände, Anhalten und 19 beschädigte Betriebsbücher",  # ↳ Umfang des Betriebsbuchs.
    Konkurrenzspiel="Gründungstag, Verweis aus der Börse, drei Karten mit Kasse, Reaktion oder Kredit, Betriebszahlen, Feld und Preiswirkung, dein Marktanteil, Breite aller Waren und Zeilenformen, Anhalten, Zulassen, Rückwege, Hofsuche und älterer Hof ohne Börse")  # ↳ Das Fenster mit den Zeilen aus BP-086.03.
# BP-086.03 zweite Stufe: Hoftor der Nachbarhöfe. Kernregel, Betriebsbuch, Hoftor und Fenster stammen aus demselben Lauf.
LOG.update(Konkurrenzkern="Sammlung25-Linux", Konkurrenzspiel="Sammlung25-Linux", Betriebskern="Sammlung25-Linux", Hoftorkern="Sammlung25-Linux")  # ↳ Alle vier Belege der Nachbarhöfe gehören zum Lauf dieses Pakets.
PROBE_TYPES.update(Hoftorkern="Kern")  # ↳ Das Hoftor läuft im vollständigen Kernlauf.
EVIDENCE.update(Hoftorkern="Vier Haushalte mit unabhängig nachgerechnetem Zug und Bindung, Verkauf zweier Höfe am selben Morgen mit Geldbörse, Haushaltsbuch, Vorrat, Tagesbedarf und Kasse des Hofs auf den Cent, unberührte Hofkasse mit Lager und Kundenbuch, treuer Haushalt, Kundenwechsel mit Grund in der Hofpost und keine zweite Meldung in derselben Woche, Mahlzeiten mit Ware vom Hoftor, Hofbuch Kundschaft und Haushaltsbuch, Grenzen, Speichern und Laden und 13 beschädigte Spielstände",  # ↳ Umfang der Probe des Hoftors.
    Konkurrenzspiel="Gründungstag, Verweis aus der Börse, drei Karten mit Kasse, Reaktion oder Kredit, Betriebszahlen, Feld und Preiswirkung, dein Marktanteil, Breite aller Waren und Zeilenformen, Haushalte, Haushaltsbuch, Wochenvergleich und Kundschaft nach einem Einkauf am Hoftor, Anhalten, Zulassen, Rückwege, Hofsuche und älterer Hof ohne Börse")  # ↳ Das Fenster mit den Zeilen aus BP-086.03 und dem Hoftor.

LOG.update(Dauerlaufkern="Sammlung12-Linux")  # ↳ Bindet Dauerlauf und Freigabestände an ihren Linux-Lauf.
PROBE_TYPES.update(Dauerlaufkern="Kern")  # ↳ Beide Proben laufen im vollständigen Kernlauf.
EVIDENCE.update(Dauerlaufkern="Ein wachsender neuer Hof mit Dorfleben, Talgeschichte, Hofpost und Bienenstand über ein Spieljahr mit Speichern und Laden an jedem Tag und einer Speicherprobe nach den Zufallsgriffen, eine erfahrene Kraft an der Erfahrungsgrenze, das Ortsklima eines Nachbarbeets nach einer Ernte und drei echte Spielstände aus 1.3.0.0 mit Küchen-, Kompost- und Wassergang neben dem Gießauftrag einer Hilfskraft.")  # ↳ Beschreibt die belegten Fälle.
LOG.update(Tagesablaufkern="Sammlung22-Linux", Tagesablaufspiel="Sammlung22-Linux")  # ↳ Eigener Tagesablauf je Person aus dem Sammellauf 22 (BP-058.18).
PROBE_TYPES.update(Tagesablaufkern="Kern", Tagesablaufspiel="Spiel")  # ↳ Trennt Pläne, Auskunft und Speicherstände im Kern von Stand, Korb und Fensterzeilen im Client.
EVIDENCE.update(Tagesablaufkern="Vier Dörfer mit eigenem Plan je Person, Leon am Stand mit Hanna als Kundin, Mehlrunde mit Korb, Café mit Bedienung vor der Tür, Auskunft der Figuren gleich dem angezeigten Plan, Regen, Schnee, Winter, Ruhetag, Markttag und Wanderhändler mit eigener Zeile, Vorrang der Dorfplanung, ältere Dörfer ohne Plan, Speichern alle zehn Minuten und gleiche Pläne nach dem Laden",
                Tagesablaufspiel="Leons Stand im Bild und nach Ladenschluss abgebaut, Jonas mit Korb, Zeile Jetzt in Freunde im Dorf, Tagesablauf in drei Hausansichten, nächster Weg auf der Personenkarte, Ruhetag ohne Stand, Flächen ohne Überlagerung und Ansehen ohne Änderung am Spielstand")  # ↳ Was die beiden Proben belegen.
LOG.update(Kreuzungsrangkern="Sammlung4-Linux")  # ↳ Bindet die Rangfolgeprobe an den Lauf mit der Korrektur.
PROBE_TYPES.update(Kreuzungsrangkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kreuzungsrangkern="Verderb, Gießen und Stall gehen dem Warten auf die Kreuzung vor, die Saatreife folgt nach dem Gießen. Vor dem ersten Verkauf wartet die Kreuzung nur hinter trockenen Beeten.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Froststrengkern="Sammlung4-Linux")  # ↳ Bindet die strenge Frostnacht an den Lauf mit der Korrektur.
PROBE_TYPES.update(Froststrengkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Froststrengkern="Bei −6 °C sind vier Beete gefährdet, Vlies rettet eines. Vorschlag und Selbstmodus legen 3 € Vlies statt 12 €, nach Laden gleich.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Zahlenkern="Sammlung4-Linux", Zahlenspiel="Sammlung4-Linux")  # ↳ Kern- und Spielprobe zum deutschen Zahlenformat gehören zum selben Lauf.
PROBE_TYPES.update(Zahlenkern="Kern", Zahlenspiel="Spiel")  # ↳ Trennt Rechenkern mit simuliertem englischem Rechner und laufendes Spiel.
EVIDENCE.update(Zahlenkern="Ein englisch eingestellter Rechner schreibt nach dem Start 9,8 h und 1,07 m/s, auch in Hintergrundaufgaben, Summen stehen mit Tausenderpunkt wie 10.777 m und 12.345 Stück geerntet, Gegenprobe ohne Umstellung 9.8 h.", Zahlenspiel="Das laufende Spiel rechnet mit deutschem Zahlenformat, die Hofübersicht zeigt 1.234 verkauft und 10.777 m zu Fuß.")  # ↳ Beschreibt die belegte Wirkung.

# BP-088.01 und 088.02: Dorfkalender mit Festen, Markttag, Wanderhändler und Aufbau im Bild. Kern und Kalenderfenster stammen aus demselben Linux-Lauf.
LOG.update(Dorflebenkern="Sammlung10-Linux", Dorflebenspiel="Sammlung10-Linux")  # ↳ Beide Belege des Dorflebens gehören zum selben Lauf.
PROBE_TYPES.update(Dorflebenkern="Kern", Dorflebenspiel="Spiel")  # ↳ Trennt Kalender, Nachfrage und Stellplätze im Kern von der Bedienprobe mit Kalender und Festschmuck.
EVIDENCE.update(Dorflebenkern="Katalog, Feste am Schautag, Planung der Spielleitung mit Ablehnungsgründen, Nachfrage am Termintag, Hofpost, Talbote, Gästetag, Haushalte auf eigenen Zellen, Speichern und Laden auf dem Weg zum Platz, Dorfrat über vier Wochen, Aufbau auf drei Dorfplänen, Markttag bei Regen einmal verlegt mit denselben Waren, Laden bytegenau und abgewiesene Kalender im Linux-Kern", Dorflebenspiel="Dorfkalender mit Hofpost, Posteingang, Talbote und Hofsuche als Zugang, Zeigen am Termin, Stände und Planwagen nach Uhrzeit, Festschmuck mit Mittelstück, verlegter Markttag in Hofpost und Kalender und Texte ohne Kürzung im Linux-Client")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.
# BP-088.03: KI-Spielleitung für Markttage und Wanderhändler. Kern und Kalender stammen aus dem Linux-Lauf der Sammellandung 8.
LOG.update(Spielleitungkern="Sammlung8-Linux", Spielleitungspiel="Sammlung8-Linux")  # ↳ Beide Belege der Spielleitung gehören zum selben Lauf.
PROBE_TYPES.update(Spielleitungkern="Kern", Spielleitungspiel="Spiel")  # ↳ Trennt Planung und Modellwahl im Kern von Fußzeile und Anlass im Kalender.
EVIDENCE.update(Spielleitungkern="120 Tage mit Bloom Dynamics täglich automatisch, Termine mit Abstand zu Festen, Modellwahl samt Rückfall, Rückgabe an den Dorfrat, Laden und beschädigte Spielstände", Spielleitungspiel="Fußzeile im Dorfkalender, Anlass am Termintag, Rückgabe an den Dorfrat, Breiten aller Texte und Bedienregeln")  # ↳ Was die beiden Proben belegen.

LOG.update(Teilerntekern="Sammlung4-Linux")  # ↳ Bindet die Rodungsprobe der Ernteversicherung an den Lauf mit der Korrektur.
PROBE_TYPES.update(Teilerntekern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Teilerntekern="32 m² Radieschen nach drei trockenen Nächten: volle Ernte 18,48 €, Rest nach zwei Stück gerodet 3,08 €, nach vier Stück 6,16 €, Roden ohne Ernte ohne Erstattung, nach Laden keine zweite Zahlung.")  # ↳ Beschreibt die belegte Wirkung.

# BP-052.02, 052.04, 054.01 und 048.02: Weidetiere im Offenstall. Kern, Preisschutz und Fenster stammen aus demselben Linux-Lauf.
LOG.update(Weidekern="Sammlung5-Linux", Weidespiel="Sammlung5-Linux")  # ↳ Kernproben, Preisschutz und Bedienprobe der Weidetiere gehören zu einem Lauf.
PROBE_TYPES.update(Weidekern="Kern", Weidespiel="Spiel")  # ↳ Trennt Weide, Heu, Mist und Erzeugnisse im Kern von der Bedienung am Offenstall.
EVIDENCE.update(Weidekern="Offenstall, Kauf bei Ankunft, Weide vor Heu, Heuboden mit Haltbarkeit, Tränke, Wohlbefinden, Schur, Melken, Garn, Frischkäse, Misthaufen, Kompost, Hunger, manipulierte Spielstände und Preisschutz im Linux-Kern", Weidespiel="Hofübersicht, Bau, Fenster am Offenstall mit genau einer Haupthandlung, Heu, Tränke, Pflege, Schur, Melken, Verarbeitung, Hilfe, Weltmenü, Hofsuche, Speichern und Laden, Ausmisten und Abgabe im Linux-Client ohne Bildausgabe")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme ableiten.

# BP-115.07 und BP-036.03: Testnachweise je Katalogkarte und Kübelkarten im Hofatlas. Kern und Hofatlas aus demselben Linux-Lauf.
LOG.update(Inhaltsnachweis="Sammlung5-Linux", Kuebelspiel="Sammlung5-Linux")  # ↳ Pflanzen-, Inhalts- und Gartencenterprobe sowie die Kübelprobe im Hofatlas stammen aus demselben Lauf.
PROBE_TYPES.update(Inhaltsnachweis="Kern", Kuebelspiel="Spiel")  # ↳ Trennt die Rückmeldung der Kernproben von der Bedienung im Hofatlas.
EVIDENCE.update(Inhaltsnachweis="Grundkulturen im Beet, Testnachweise aus Pflanzen-, Obst-, Gartencenter-, Stellplatz-, Teich-, Hühner-, Küchen-, Anfrage-, Hof-, Dorf-, Gieß- und Spätfrostprobe in beiden Richtungen verglichen", Kuebelspiel="Kübelkarte im Hofatlas mit Pflanzenbuch, Gartencenter ohne Kauf, Produktansicht und Aufstellen nach dem Abladen")  # ↳ Nennt den Umfang beider Prüfarten ohne Windows-Lauf oder persönliche Abnahme.

# BP-021.32: Einbauten am Geräteschuppen (Kistenregal, Traufrinne) und an der Regenstation (Regenzisterne). Kern, Preisschutz und Weltmenü stammen aus demselben Linux-Lauf.
LOG.update(Einbaukern="Sammlung5-Linux", Einbauspiel="Sammlung5-Linux")  # ↳ Beide Belege gehören zum Lauf der Einbauten.
PROBE_TYPES.update(Einbaukern="Kern", Einbauspiel="Spiel")  # ↳ Trennt Einbauregeln und Preisschutz im Kern von der Bedienung über das Weltmenü.
EVIDENCE.update(Einbaukern="Teile aus dem Fachmarkt, Menüzeilen mit Sperrgrund, Dauer, Reservierung, Lagerplätze, Regenwasser bis zur vollen Tonne, Regenzisterne mit größerer Tonne und Ausbausperre bei voller Tonne, Ausbau, Abbausperre, Versetzen, zehn gefälschte Spielstände und Preisschutz im Linux-Kern", Einbauspiel="Rechtsklick auf den Schuppen, gesperrte Zeile mit Erklärung, Einbau und Ausbau per Menüklick, Regal und Rinne im Modell, Regenzisterne an der Regenstation, Laden im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

LOG.update(Kuehllohnkern="Sammlung4-Linux")  # ↳ Bindet die Probe zur Kühlung nach den Morgenlöhnen an den Lauf mit der Korrektur.
PROBE_TYPES.update(Kuehllohnkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kuehllohnkern="Schicht 13,60 € am Mittwochmorgen, danach fehlt 1 Cent für 0,30 € Kühlstrom: Die Prognose nennt Kühlausfall und Verderb an Tag 3, auch am Morgen vor Schichtbeginn. Ohne Geld für den Lohn fällt die Schicht aus und die Kühlung läuft weiter. Gegenprobe ohne Korrektur: Tag 4.")  # ↳ Beschreibt die belegte Wirkung.
# BP-105.06: Zähltexte in Arbeitsplan, Handel, Betriebsfenster und Spielmenü stehen bei eins in der Einzahl. Die Lesbarkeitsprobe prüft dazu Miras letzten Weg im Handel.
LOG.update(Zaehlbetriebkern="Sammlung5-Linux", Lesbarspiel="Sammlung5-Linux")  # ↳ Bindet die neue Kernprobe und die erweiterte Lesbarkeitsprobe an den Lauf mit den Zähltexten.
PROBE_TYPES.update(Zaehlbetriebkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Zaehlbetriebkern="4 m² Radieschen ohne Saat: Die Aussaat nennt „Für 4 m² brauchst du 1 Portion, 0 frei.“, mit genau einer Portion gelingt sie. Gegenprobe ohne Korrektur: „1 Portionen“.", Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, im Linux-Client ohne Bildausgabe")  # ↳ Beschreibt, was die Proben belegen.
# BP-058.01, 058.15, 058.16 und 058.17: Freundschaft im Dorf. Kern und Seitenfenster stammen aus demselben Linux-Lauf,
# seit der Vorschau für „Hingehen“ aus deren eigenem Lauf.
LOG.update(Freundschaftkern="Sammlung16-Linux", Freundschaftspiel="Sammlung16-Linux")  # ↳ Plaudern, Geschenke, Briefe je Stufe und die Vorschau für Hingehen stammen aus demselben Lauf.
PROBE_TYPES.update(Freundschaftkern="Kern", Freundschaftspiel="Spiel")  # ↳ Trennt Punkte, Buchung und Modellwahl im Kern von der Bedienung im Seitenfenster.
EVIDENCE.update(Freundschaftkern="Begegnung, Vorschau für Hingehen gleich der späteren Antwort ohne Buchung, Plaudern, Modellwahl unter erlaubten Zeilen, Geschenke als Eigenverbrauch, Briefe je Stufe, Nachlassen und Laden im Linux-Kern", Freundschaftspiel="Hofsuche, Personenkarte, Hofpost, Hingehen samt Sperre mit dem Grund des Kerns während des Mähens, Plaudern, Geschenk und Modellwahl im Seitenfenster Freunde im Dorf ohne Bildausgabe")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme ableiten.

# BP-100.04 und BP-136.01: Mausblick mit Fadenkreuz in der Ego-Ansicht. Seit Paket 12 der Bedienung prüft die Probe auch F1 und das Hinweisband für Einsteiger, der Clientbeleg stammt aus diesem Lauf.
LOG.update(Egomaus="Sammlung21-Linux")  # ↳ Lauf mit dem Mausblick und der Hilfe in der Ego-Ansicht.
PROBE_TYPES.update(Egomaus="Spiel")  # ↳ Reine Bedienung im Client, der Kern bleibt unberührt.
EVIDENCE.update(Egomaus="Gefangener Zeiger, Mausweg, Alt, Klicks am Fadenkreuz, freigebende Fenster, Kameramenü mit Schalter im Fensterprofil, unveränderter Spielstand, F1 mit eigenem Thema und Hinweisband für Einsteiger mit Rat statt Anleitung im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# BP-100.05: Hände und Werkzeug im Bild der Ego-Ansicht. Der Clientbeleg stammt aus dem Lauf der Sammellandung 7.
LOG.update(Egohaende="Sammlung7-Linux")  # ↳ Gleicher Lauf wie der Mausblick.
PROBE_TYPES.update(Egohaende="Spiel")  # ↳ Reine Darstellung und Blickführung im Client.
EVIDENCE.update(Egohaende="Schattenteile und sichtbare Unterarme der eigenen Figur, Drehen mit dem Blick, Hände und Gerät im Sichtfeld bei der Arbeit, gesenkter und zurückkehrender Blick, Vorrang des eigenen Blicks und unveränderter Spielstand im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# BP-071.08: Die Kassenprognose rechnet für spätere Nächte nur Ware, die dann noch Kühlung aufnimmt. Die Engpassprobe verlangt Kühlstrom in drei von vier Nächten.
LOG.update(Kuehldauerkern="Sammlung7-Linux")  # ↳ Bindet die verschärfte Engpassprobe an den Lauf mit der Korrektur.
PROBE_TYPES.update(Kuehldauerkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kuehldauerkern="Karpfen in der Kühlzelle, Schleie ungekühlt: Kühlstrom 0,30 € in drei von vier Nächten, in der vierten hat der Karpfen seine höchste Kühldauer erreicht. Verderb an Tag 2 und Tag 4, der gebuchte Kühlstrom entspricht der Vorhersage vom ersten Morgen. Dazu Engpass einer Schicht an Tag 3 und Sanierung auf den Cent. Gegenprobe ohne Korrektur: Kühlstrom in allen vier Nächten.")  # ↳ Beschreibt die belegte Wirkung.
# BP-015.01: Abzweig und Kreuzung an gezeichneten Wegen nur über die ausdrückliche Wahl Einmünden, das gemeinsame Meterfeld wird ganz belegt und in der Vorschau eingerahmt.
LOG.update(Wegeinmuendungkern="Sammlung7-Linux")  # ↳ Bindet die Kernprobe an den Lauf mit dem Einmünden.
PROBE_TYPES.update(Wegeinmuendungkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wegeinmuendungkern="Abzweig und Kreuzung an einer freien Geraden in Kies und Pflaster, Kreuzung mit einem Kreisbogen, Ablehnung ohne Wahl, Kiesabzweig am Pflasterweg mit gemeinsamem Feld im vorhandenen Pflaster, Vorschau ohne Buchung mit genau den gemeinsamen Feldern, Laden und Rücknahme.")  # ↳ Beschreibt die belegte Wirkung.
LOG.update(Wegeinmuendungspiel="Sammlung7-Linux")  # ↳ Bindet die Clientprobe an denselben Lauf.
PROBE_TYPES.update(Wegeinmuendungspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Wegeinmuendungspiel="Bauleiste mit Einmünden statt Strecke bauen, Vorschau mit eingerahmtem gemeinsamem Feld und Mehrkosten, Wahl bleibt beim Griff zur Bauleiste, Bau, Laden und Rücknahme.")  # ↳ Beschreibt die belegte Wirkung.

# BP-103.14: Regenschatten am Gebäude. Kern und Fenster stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Regenschattenkern="Sammlung7-Linux", Regenschattenspiel="Sammlung7-Linux")  # ↳ Beide Belege gehören zum Lauf des Regenschattens.
PROBE_TYPES.update(Regenschattenkern="Kern", Regenschattenspiel="Spiel")  # ↳ Trennt Dachrechnung, Beete und Regenmesser von der Bedienprobe.
EVIDENCE.update(Regenschattenkern="Dachformen, Tropfenbahn, gedrehte Gebäude, Beete im Regenschatten, Regenmesser, Laden und Gegenproben im Linux-Kern", Regenschattenspiel="Dachmaße der Modelle, Fenster, Kauf, Platzwahl, Tauschen, Ablesen, Hofatlas und Hofsuche im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

# BP-042.09: Schlauchwagen am Brunnen. Kern und Fenster stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Schlauchwagenkern="Sammlung7-Linux", Schlauchwagenspiel="Sammlung7-Linux")  # ↳ Beide Belege gehören zum Lauf des Schlauchwagens.
PROBE_TYPES.update(Schlauchwagenkern="Kern", Schlauchwagenspiel="Spiel")  # ↳ Trennt Schlauchweg, Füllung und Speicherstand von der Bedienprobe.
EVIDENCE.update(Schlauchwagenkern="Schlauchweg, Kauf, Reichweite am Hof, Füllung am Beet, Garten- und Morgenrunde, Frost, Laden und Gegenproben im Linux-Kern", Schlauchwagenspiel="Brunnenkarte, Fenster, Liste, Kauf, Füllung am Beet, Hofsuche und Frosttag im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

# BP-093.01: Streifzug ins Umland. Kern, Preisschutz und Fenster stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Umlandkern="Sammlung11-Linux", Umlandspiel="Sammlung11-Linux")  # ↳ Beide Belegarten gehören zum Lauf des Umlands.
PROBE_TYPES.update(Umlandkern="Kern", Umlandspiel="Spiel")  # ↳ Trennt Funde, Abrechnung, Preisschutz und Speicherstand von der Bedienprobe.
EVIDENCE.update(Umlandkern="Katalog, Wanderweg, Talwald und Talbach mit Speichern unterwegs, Tageskarte im Haushaltsbuch, Verkauf am Dorfmarkt, vier Jahreszeiten, Sperren, Altstand, Preisschutz und Gegenproben im Linux-Kern", Umlandspiel="Hofsuche, Fenster, Sperre ohne Angel, Textbreiten, Wanderweg zeigen, Wegweiser, Start, Figur unterwegs, Laden im Wald, Lager, Talbach mit Tageskarte im Linux-Client")  # ↳ Beschreibt die belegte Wirkung.

# BP-040.07: Bentonit auf sandigen Teilflächen. Kern und Fenster stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Bentonitkern="Sammlung7-Linux", Bentonitspiel="Sammlung7-Linux")  # ↳ Beide Belege gehören zum Lauf des Bentonits.
PROBE_TYPES.update(Bentonitkern="Kern", Bentonitspiel="Spiel")  # ↳ Trennt Bodenrechnung und Speicherstand von der Bedienprobe.
EVIDENCE.update(Bentonitkern="Teilung an der Bodengrenze, Sperren, Gabe, Verdunstung gegen einen Hof ohne Gabe, Feuchte nach gleicher Wassergabe, Laden und Gegenproben im Linux-Kern", Bentonitspiel="Fenster Bodenarten, Sperren, Gabe, Verweis zu den Naturregeln und Hofsuche im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.

# BP-100.06: Gleiten an Kanten beim Gehen in der Ego-Ansicht. Der Clientbeleg stammt aus dem Lauf der Sammellandung 8.
LOG.update(Egogleiten="Sammlung8-Linux")  # ↳ Protokoll des Laufs mit dem Gleiten.
PROBE_TYPES.update(Egogleiten="Spiel")  # ↳ Schrittwahl im Client, der Gehbefehl des Kerns bleibt unverändert.
EVIDENCE.update(Egogleiten="Gleiten schräg gegen eine dünne Kante in beide Richtungen, Halt gerade und flach dagegen ohne Umweg, schräger Schritt weg von der Kante, Halt vor einer Hauswand ohne nahe Tür und Anhalten beim Loslassen im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# BP-100.07: Fachmarkt und Fensteraufträge in der Ego-Ansicht. Der Clientbeleg stammt aus dem Lauf der Sammellandung 8.
LOG.update(Egohalle="Sammlung8-Linux")  # ↳ Gleicher Lauf wie das Gleiten.
PROBE_TYPES.update(Egohalle="Spiel")  # ↳ Kameraführung im Client, Einkauf und Kasse bleiben unverändert.
EVIDENCE.update(Egohalle="Weg zur Wagenstation mit Blick in Laufrichtung, Kasse und Wareneingang ohne Kamerasprung, Wagen und Einpacken am Regal in der Ego-Ansicht, ausgeblendete Schilder vor dem Auge, Folgen der eigenen Figur bleibt, Folgen von Mira und Nahansicht verlassen die Ansicht, unveränderter Marktweg der Hofansicht im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# BP-100.03: Hoftag aus der Ego-Ansicht als Verhaltensprobe. Der Clientbeleg stammt aus dem Lauf der Sammellandung 8.
LOG.update(Egohof="Sammlung8-Linux")  # ↳ Gleicher Lauf wie das Gleiten.
PROBE_TYPES.update(Egohof="Spiel")  # ↳ Bedienung über Werkzeuge, Fenster und Fadenkreuz im Client.
EVIDENCE.update(Egohof="Schritte mit W weg und zurück, Beet anlegen, säen und gießen mit freiem Zeiger im Werkzeugfenster, Ruhe bis zur Reife, Ernten am Fadenkreuz und Verkauf auf dem Marktweg, durchgehend in der Ego-Ansicht im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# BP-100.08: Gamepad in Hofansicht und Ego-Ansicht. Seit den Sticks in der Hofansicht stammt der Clientbeleg aus dem eigenen Lauf.
LOG.update(Egopad="Sammlung25-Linux")  # ↳ Lauf mit Sticks, Triggern, Gamepadseite und dem Beetwerkzeug nur mit dem Gamepad, samt Rücknahme mit X.
PROBE_TYPES.update(Egopad="Spiel")  # ↳ Eingabe über Sticks, Trigger und Knöpfe im Client.
EVIDENCE.update(Egopad="Hofansicht: linker Stick schiebt wie W und halber Ausschlag halb so weit, rechter Stick dreht und neigt steiler, RT und LT zoomen, Spielstand unverändert, Fadenkreuz nach dem Stick, X öffnet die Handgriffe am Wohnhaus, A wirkt wie ein Linksklick, ohne Fadenkreuz wählt A die Leiste, Y wechselt die Ansicht, Zurück führt zum Hof, Stick-Tempo und Gamepadseite im Fensterprofil. Ego-Ansicht: Totzone, Gehen, Drehen und Neigen samt Neigen umkehren, A und X am Fadenkreuz, B schließt das Menü, Fadenkreuz ohne Mausblick und die Maus nimmt es weg. Werkzeuge: Start und Steuerkreuz bis „Beete“, Fadenkreuz neben dem Fenster, gehaltenes A malt mit bewegter Kamera ein Beet, RB legt es an, X nimmt einen weiteren Strich zurück und der Hinweis mit X bleibt ohne Regelbefund, B verwirft einen neuen Entwurf, Fadenkreuz auch neben Saatgut, Gießen und Bauen, LB dreht den Bauentwurf, neben dem Talboten wählt A die Schaltflächen, im Linux-Client ohne Gamepad und Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# BP-100.09: Zeigen aus der Ego-Ansicht. Der Clientbeleg stammt aus dem Lauf der Sammellandung 8.
LOG.update(Egozeigen="Sammlung8-Linux")  # ↳ Gleicher Lauf wie das Gleiten.
PROBE_TYPES.update(Egozeigen="Spiel")  # ↳ Bedienwege über Objektfenster, Taste und Minikarte im Client.
EVIDENCE.update(Egozeigen="Zentrieren im Objektfenster dreht den Blick zum nahen Brunnen und wählt ihn aus, der Blick bleibt ohne Auftrag stehen, die Taste vor führt danach näher heran, die Taste für den Hof dreht zum Wohnhaus, der ferne Fachmarkt auf der Minikarte und ein ferner Ort springen in die Hofansicht, die Hofansicht zentriert wie bisher, im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# BP-040.04, BP-040.06: Beim Vereinen geteilter Beete gilt der späteste Räumungstag eines Teils für das ganze Beet, Teilen gibt ihn an beide Teile weiter.
LOG.update(Kohlpauseumbaukern="Sammlung8-Linux")  # ↳ Bindet die Kernprobe an den Lauf mit dem Beetumbau.
PROBE_TYPES.update(Kohlpauseumbaukern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kohlpauseumbaukern="Romanesco auf einer abgeteilten Fläche, Vereinen unter der ursprünglichen Nummer mit Pause im ganzen Beet und Resttagen in der Meldung, Hinweis vor der Kohlsaat, erneutes Teilen mit Pause in beiden Teilen, Laden.")  # ↳ Beschreibt die belegte Wirkung.

# BP-040.04: Das Zonenwerkzeug nennt nach dem Säen-Auftrag die Beete, auf denen Kohl in eine laufende Kohlpause fällt.
LOG.update(Kohlpausezonenkern="Sammlung8-Linux")  # ↳ Bindet die Kernprobe an den Lauf mit der Zonenwarnung.
PROBE_TYPES.update(Kohlpausezonenkern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kohlpausezonenkern="Brokkoli über eine gespeicherte Zone auf ein Beet mit und ein Beet ohne Kohlpause gesät, Meldung nennt nur das Beet mit Pause, Abzug nur dort, Laden.")  # ↳ Beschreibt die belegte Wirkung.

# BP-036.02, 036.04, 038.01 und 038.13: Handelssorten aus sort.json im Fachmarkt, in der Saatgutbank und im Hofatlas. Kern und Client stammen aus dem Linux-Lauf der Sammellandung 9.
LOG.update(Handelssortenkern="Sammlung9-Linux", Handelssortenspiel="Sammlung9-Linux")  # ↳ Beide neuen Belegarten gehören zum Lauf der Handelssorten.
PROBE_TYPES.update(Handelssortenkern="Kern", Handelssortenspiel="Spiel")  # ↳ Trennt Kauf, Lieferung und Aussaat im Kern von der Bedienprobe in der Saatgutbank.
EVIDENCE.update(Handelssortenkern="Katalog, Kauf, Lieferung, Aussaat, Rückgabe, Vorbestellung, Sortenversuch und beschädigte Spielstände im Linux-Kern", Handelssortenspiel="Saatgutbank mit gekauften Sorten, Kulturwahl, Sperren für Benennen, Auslese und Kreuzen im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Prüfarten.
LOG.update(Nutzenkern="Sammlung9-Linux", Nutzenspiel="Sammlung9-Linux", Zuchtkern="Sammlung9-Linux")  # ↳ Grundkulturen, Sortenkarte und Sortenversuch tragen seit den Handelssorten neue Meldungen. Sortimentkern bleibt beim Lauf Sortiment-Linux, weil „OK ANBAU“ sonst zweimal aus demselben Protokoll käme.

# BP-105.05 und BP-105.06: Ruhigere Fenster für Garten und Gießen. Die Gießkanne erklärt ihre vier Gießmengen beim Zeigen,
# Wege in andere Fenster sind Verweise, Maße mit Malzeichen brechen nicht um. Die Lesbarkeitsprobe prüft das Maß mit.
LOG.update(Gartenfensterspiel="Sammlung10-Linux", Lesbarspiel="Sammlung10-Linux")  # ↳ Bindet die neuen Fensterproben und die erweiterte Lesbarkeitsprobe an den Lauf.
PROBE_TYPES.update(Gartenfensterspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Gartenfensterspiel="Gießkanne mit Erklärung je Gießmenge beim Zeigen, Rundung und Teilmengen im Hinweis von Regler und Mengenfeld, nur Morgenrunde oder Gartenroute und Punkte wählen als Platten, Wasserbuch als Verweis. Pflanzenbuch und Blattbild im Beetfenster, Sorten im Hofatlas und Krone & Standort am Obstbaum als Verweise. Gegenproben ohne Änderung scheitern, im Linux-Client ohne Bildausgabe", Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, im Linux-Client ohne Bildausgabe")  # ↳ Beschreibt, was die Proben belegen.

# BP-046.03, BP-035.05 und BP-035.18: Runder Pinsel für Mähen, Abtragen und Rasensaat im Zehn-Zentimeter-Raster.
# Kern, Pinselproben und die Zusatzprobe Regenmorgen stammen aus demselben vollständigen Linux-Lauf.
LOG.update(Maehspurkern="Sammlung11-Linux", Maehspurspiel="Sammlung11-Linux")  # ↳ Beide Belege gehören zum Lauf des runden Pinsels.
LOG.update(Rasenkern="Sammlung11-Linux", Rasenspiel="Sammlung11-Linux")  # ↳ Abtragen und Ansaat malen seit diesem Lauf mit derselben runden Spitze.
PROBE_TYPES.update(Maehspurkern="Kern", Maehspurspiel="Spiel")  # ↳ Trennt Flächenrechnung und Speicherstand von der Bedienprobe.
EVIDENCE.update(Maehspurkern="Kreisflächen Ø 1 bis 9 m in Zehntelmetern, gleiche Spur in beide Richtungen, Vorschau gleich Auftrag, Anteile je Meter, Arbeitszeit aus der Fläche, ungültiger Anteil, Laden, anteiliger Schnitt und ganze Meter wie bisher im Linux-Kern", Maehspurspiel="Runder Pinsel mit Fläche neben der Pinselgröße, Radierer, Blühsaum, getrennte Striche über echte Mausereignisse, Rücknahme, Auftrag mit gleicher Fläche und Laden im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Proben.
EVIDENCE.update(Rasenkern="Grasnarbe abgetragen und nach sechs Nächten kahl, Spielrasen nur auf kahle Erde gesät, geschlossene Narbe und zweiter Strich ohne Saat, Keimen bis zur geschlossenen Narbe, Tritt, Licht und dunkle Stellen, runde Spur Ø 3 m mit Mehrheit je Meter, Grenze 1.024 m² im Linux-Kern", Rasenspiel="Runder Wiesenpinsel mit Abtragen und Spielrasen über Mehr → Rasen mähen, Spur beim Wechsel der Betriebsart, Preis vor dem Klick, nach Laden gleich im Linux-Client ohne Bildausgabe")  # ↳ Nennt die belegten Teile, ohne Windows oder persönliche Abnahme abzuleiten.

# BP-136.01: F1 und Hilfeband erklären Talgeschichte, Dorfkalender, Freunde im Dorf, Börse, Nachbarhöfe, Umland, Mischkultur, Sitzplatzberatung, Wetterstation, Regenmesser, Bodenarten, Ortsentwicklung, Betrieb und Landkarte mit eigenem Thema. In der Ego-Ansicht erklärt F1 die Ansicht selbst.
LOG.update(Fensterhilfekern="Sammlung20-Linux", Fensterhilfespiel="Sammlung20-Linux")  # ↳ Kern und Client der Fensterhilfe aus dem Sammellauf 20, die Läufe der Bedienung und der Landkarte sind parallel.
PROBE_TYPES.update(Fensterhilfekern="Kern", Fensterhilfespiel="Spiel")  # ↳ Trennt Einträge und Voraussetzungen im Kern von F1 im Fenster.
EVIDENCE.update(Fensterhilfekern="Dreizehn Hilfethemen mit eigenem Ziel, Talgeschichte ab Kapitel 1, Dorfkalender nur mit Dorfplatz, Mischkultur nur mit leerem Beet, Bodenarten nur mit Freilandbeet, dazu die Ego-Ansicht mit eigenem Thema auf beiden Höfen, Lesen ohne Wirkung auf den Hof im Linux-Kern", Fensterhilfespiel="F1 in Talgeschichte, Dorfkalender, Freunde im Dorf, Börse, Nachbarhöfe, Umland, Mischkultur, Sitzplatzberatung, Wetterstation, Regenmesser, Bodenarten, Ortsentwicklung und Betrieb nach dem Sprung aus der Hilfe auf zwei Höfen mit zwei Schrift- und Fenstergrößen, an einem frischen Beet und im Betrieb über seine Taste, Sprung aus der Hilfe in die Ego-Ansicht mit eigenem Thema auf beiden Höfen im Linux-Client ohne Bildausgabe")  # ↳ Beschreibt die belegte Wirkung.

# BP-136.09: Der Lernweg Dein Hof wächst zählt bestellte Beete wie die Zeile und geht mit dem Zeiger zur Aussaat.
LOG.update(Einstiegkern="Sammlung25-Linux", Einstiegspiel="Sammlung25-Linux")  # ↳ Einstieg, Hofaufbau und Hofalltag aus dem Lauf mit dem Abbruch der bestellten Beete.
EVIDENCE.update(Einstiegspiel="Erster Verkauf, Hofaufbau mit Lernweg samt „Stopp“ während der Beetarbeit und Hofalltag über markierte Ziele im Linux-Client ohne Bildausgabe")  # ↳ Die drei Clientproben des Einstiegs tragen jetzt diese Art statt der Pinselprobe.

# BP-046.03 und BP-035.05: Kahle Erde und Saat auf den Zehntelmeter genau mit Teilmetern im Spielstand und Bodenmaske im Bild.
LOG.update(Rasenkern="Sammlung17-Linux", Rasenspiel="Sammlung17-Linux")  # ↳ Kern und Bedienprobe der Ansaat stammen aus dem Sammellauf 17 mit den Teilmetern.
EVIDENCE.update(Rasenkern="Grasnarbe abgetragen und nach sechs Nächten kahl, Spielrasen nur auf kahle Erde gesät, geschlossene Narbe und zweiter Strich ohne Saat, Keimen bis zur geschlossenen Narbe, Tritt, Licht und dunkle Stellen, runde Spur Ø 3 m auf den Zehntelmeter mit Teilmetern, Preis aus Zehntelmetern, Keimen und Mahd im Teilmeter, Rasenrand, Löwenzahn in der Metermitte, abgewiesene Teilmeter, Grenze 1.024 m² im Linux-Kern", Rasenspiel="Runder Wiesenpinsel mit Abtragen und Spielrasen über Mehr → Rasen mähen, Fläche auf Hundertstel, Spur beim Wechsel der Betriebsart, Bodenmaske je Zehntelmeter ohne Meterquadrate, Preis vor dem Klick, nach Laden gleich im Linux-Client ohne Bildausgabe")  # ↳ Nennt die belegten Teile, ohne Windows oder persönliche Abnahme abzuleiten.

# BP-040.04: Das Zonenfenster warnt vor dem Säen, wenn Kohl auf Beeten der Auswahl in eine laufende Kohlpause fiele.
# Die Spielprobe der Kohlpause prüft das Zonenfenster mit, die Kernprobe der Zone die gemeinsame Warnung vor und nach dem Auftrag.
LOG.update(Kohlpausespiel="Sammlung11-Linux", Kohlpausezonenkern="Sammlung11-Linux")  # ↳ Bindet beide erweiterten Proben an den Lauf mit der Warnung im Zonenfenster.
EVIDENCE.update(Kohlpausespiel="Beetfenster mit Hinweis und Ausweichbeet, Zwischenfrüchte, Zonenfenster mit Warnung unter der Saatwahl nur für das Beet in der Pause, tiefer gerückter Speichertaste und demselben Hinweis an Aussäen, Radieschen ohne Warnung, Ursachen-Seite, Textbreiten und Laden im Linux-Client ohne Bildausgabe", Kohlpausezonenkern="Brokkoli über eine gespeicherte Zone auf ein Beet mit und ein Beet ohne Kohlpause gesät. Die Warnung vor dem Auftrag und die Meldung danach nennen nur das Beet mit Pause, Salat und besäte Beete bleiben ohne Warnung, Abzug nur dort, Laden.")  # ↳ Beschreibt, was die Proben belegen.

# BP-040.07: Das Weltmenü eines bepflanzten Beets mit Sand in der Mitte führt zu den Bodenarten. Die Spielprobe des Bentonits prüft den Weg mit.
LOG.update(Bentonitspiel="Sammlung12-Linux")  # ↳ Bindet die erweiterte Spielprobe an den Lauf mit dem Weg aus dem Weltmenü.
EVIDENCE.update(Bentonitspiel="Fenster Bodenarten, Weg aus dem Weltmenü der bepflanzten Sandfläche mit gewählter Fläche, kein Weg an der Lehmfläche, Sperren, Gabe, Verweis zu den Naturregeln und Hofsuche im Linux-Client ohne Bildausgabe")  # ↳ Beschreibt, was die Probe belegt.

# BP-040.04: Der gemerkte Saatplan nennt die Kohlpause vor der Freigabe. Neue Kernprobe, die Spielprobe der Kohlpause prüft das Fenster mit.
LOG.update(Kohlpausespiel="Sammlung13-Linux", Kohlpausesaatplankern="Sammlung13-Linux")  # ↳ Bindet die erweiterte Spielprobe und die neue Kernprobe an den Lauf mit der Warnung im Saatplan.
PROBE_TYPES.update(Kohlpausesaatplankern="Kern")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Kohlpausespiel="Beetfenster mit Hinweis und Ausweichbeet, Zwischenfrüchte, Zonenfenster mit Warnung unter der Saatwahl nur für das Beet in der Pause, gemerkter Saatplan mit Warnung über der Freigabe und demselben Hinweis an Aussaat freigeben, Radieschen ohne Warnung, tiefer gerückte Schaltflächen ohne Überlagerung, Ursachen-Seite, Textbreiten und Laden im Linux-Client ohne Bildausgabe", Kohlpausesaatplankern="Brokkoli im gemerkten Saatplan eines Beets in der Kohlpause nennt Restdauer, Gütestufe und Ausweichbeet. Radieschen, Salat und das Beet ohne Pause bleiben ohne Warnung, die Warnung übersteht das Laden, ein inzwischen belegter Bereich bleibt ohne Warnung.")  # ↳ Beschreibt, was die Proben belegen.

# BP-093.02: Wildküche. Vier Gläser aus den Funden des Talwalds in der Hofküche mit Reiter „Umland“ und Wegen zwischen Umland und Küche.
# Kern- und Spielprobe des Umlands prüfen die Gläser mit, darum stehen beide Umlandarten zusammen mit der neuen Art auf demselben Lauf.
LOG.update(Wildkuechekern="Sammlung14-Linux", Umlandkern="Sammlung14-Linux", Umlandspiel="Sammlung14-Linux")  # ↳ Funde, Gläser und Fenster gehören zum Sammellauf 14 mit der Wildküche.
PROBE_TYPES.update(Wildkuechekern="Kern")  # ↳ Die Gläser belegt der Kernlauf, die Bedienung die erweiterte Spielprobe des Umlands.
EVIDENCE.update(Wildkuechekern="Bärlauchpesto, Heidelbeerkonfitüre, Trockenpilze und Schlehengelee aus den Funden der vier Jahreszeiten angesetzt, nach Laden abgeholt und am Dorfmarkt verkauft, Zutat, Kosten, Wasser und Frist je Glas, Katalog, Schauklasse, Ressourcenregister, Altstand mit Tagespreisen und Testnachweis je Katalogkarte im Linux-Kern",  # ↳ Beschreibt die belegte Wirkung der Kernprobe.
                Umlandspiel="Hofsuche, Fenster, Sperre ohne Angel, Textbreiten, Wanderweg zeigen, Wegweiser, Start, Figur unterwegs, Laden im Wald, Lager, Talbach mit Tageskarte, Hofküche planen, Reiter Umland mit zwei Seiten, Rezept ohne Fund zurück ins Umland und Bärlauchpesto am Herd nach Laden im Linux-Client")  # ↳ Die Spielprobe des Umlands prüft jetzt auch die Wege zur Wildküche.

# Spiellogik beim Durchspielen (22.12.): Weidetränke mit der Gießkanne des Personals (BP-052.02), Erfahrung an Offenstall
# und Bienenstand (BP-056.08), Bienenstand und Offenstall im Hofausbau (BP-094.01, BP-094.15), Bachfische in der Fischerei
# (BP-093.01) und eigene Griffe der jüngeren Systeme im Dauerlauf (BP-115.02). Kern- und Spielproben kommen aus einem Lauf.
LOG.update(Weidekern="Sammlung15-Linux", Weidespiel="Sammlung15-Linux", Imkereikern="Sammlung15-Linux", Imkereispiel="Sammlung15-Linux")  # ↳ Weidetiere und Imkerei mit Gießkanne und Erfahrung.
LOG.update(Fertigkeitskern="Sammlung15-Linux", Fertigkeitsspiel="Sammlung15-Linux", Chronikkern="Sammlung15-Linux")  # ↳ Fächer der neuen Arbeiten, kürzere Meldekarte, Hofausbau und Fischerei.
LOG.update(Umlandkern="Sammlung15-Linux", Umlandspiel="Sammlung15-Linux", Dauerlaufkern="Sammlung15-Linux")  # ↳ Bachfische in der Wertung und der Dauerlauf mit den jüngeren Systemen.
EVIDENCE.update(Weidekern="Offenstall, Kauf bei Ankunft, Weide vor Heu, Heuboden mit Haltbarkeit, Tränke, Gießkanne beim Personal mit Altstand, Wohlbefinden, Schur, Melken, Garn, Frischkäse, Misthaufen, Kompost, Erfahrung, Hunger, manipulierte Spielstände und Preisschutz im Linux-Kern")  # ↳ Ergänzt die Gießkanne und die Erfahrung.
EVIDENCE.update(Imkereikern="Bau, Volkskauf am Stand, Durchsicht mit Erfahrung in der Tierhaltung, Ernte mit Glaskosten, geteilte Tracht, Winterhunger und Futter, Abgabe, 20 manipulierte Spielstände, Karten, zwei Bienenjahre, Weltmenü, Kerzen aus eigenem Wachs und Preisschutz im Linux-Kern")  # ↳ Ergänzt die Erfahrung der Durchsicht.
EVIDENCE.update(Fertigkeitskern="Katalog mit allen Arbeiten an Offenstall und Bienenstand, Wachstum durch eigene Arbeit, Kniffe, Hausrezepte, Freischaltung über den Rang und zwölf abgewiesene Manipulationen mit Laden")  # ↳ Ergänzt die Einordnung der jüngeren Arbeiten.
EVIDENCE.update(Chronikkern="Hofchronik und Dorfschau im vollständigen Linux-Kernlauf, Hofausbau mit Bienenstand und Offenstall")  # ↳ Ergänzt die elf Anlagen des Hofausbaus.
EVIDENCE.update(Umlandkern="Katalog, Wanderweg, Talwald und Talbach mit Speichern unterwegs, Tageskarte im Haushaltsbuch, Bachfische in der Wertung Fischerei, Verkauf am Dorfmarkt, vier Jahreszeiten, Sperren, Altstand, Preisschutz und Gegenproben im Linux-Kern")  # ↳ Ergänzt die Fischerei.
EVIDENCE.update(Dauerlaufkern="Ein wachsender neuer Hof mit Dorfleben, Talgeschichte, Hofpost, Bienenstand, Weidetieren, Streifzügen, Handelssorten, Wiesenpinsel, Gesprächen, Geschenken, Dorfanfragen und Frist des Meisterbriefs über ein Spieljahr mit Speichern und Laden an jedem Tag, mitten in Arbeiten und nach den Zufallsgriffen, eine erfahrene Kraft an der Erfahrungsgrenze, das Ortsklima eines Nachbarbeets nach einer Ernte und drei echte Spielstände aus 1.3.0.0 mit Küchen-, Kompost- und Wassergang neben dem Gießauftrag einer Hilfskraft.")  # ↳ Ergänzt die jüngeren Systeme.

# BP-137.01: Börse, Nachbarhöfe und Tagesnachfrage zählen nur zu eigener Ware als neu. Die Kernprobe prüft die Regel und zwölf Nächte
# eines neuen Hofs, die erweiterte Spielprobe der Hofpost den erklärenden Filter im Posteingang.
LOG.update(Hofpostkern="Sammlung15-Linux", Hofpostgruppe="Sammlung15-Linux")  # ↳ Bindet die neue Kernprobe und die erweiterte Spielprobe an den Sammellauf 15 mit der Hofpost.
PROBE_TYPES.update(Hofpostkern="Kern")  # ↳ Ordnet die Regel der eigenen Ware dem Kern zu.
EVIDENCE.update(Hofpostkern="Eigene Ware aus Saat, Beetplan, Beet, Lager, Obstbaum, heutigem Tag und 14 Tagen Tagesbericht, zwölf Nächte eines neuen Hofs mit Lesestand je Marktmeldung, gleiche Meldung mit eigener Saat neu, Tagesnachfrage und Laden im Linux-Kern", Hofpostgruppe="Wartende und offene Hinweise pro Ziel zählen, anderes Ziel getrennt, nach Später und Laden keine Wiederholung, Filter der Hofpost erklärt gelesene Marktmeldungen im Linux-Client")  # ↳ Nennt die belegten Teile, ohne Windows oder persönliche Abnahme abzuleiten.

# BP-105.04 bis BP-105.06: Fenster ohne überlappende Zeilen und Verweise mit Pfeil. Drei neue Regeln laufen in jeder Clientprobe mit, Schlauchwagen und Bodenarten zeigen ruhige Zeilen, die Hilfeprobe misst alle Anleitungen.
LOG.update(Schalterspiel="Sammlung16-Linux", Schlauchwagenspiel="Sammlung16-Linux", Bentonitspiel="Sammlung16-Linux", Fertigkeitsspiel="Sammlung16-Linux", Fensteroptikspiel="Sammlung16-Linux")  # ↳ Bindet die Regel-, Listen- und Fensterproben an den Lauf mit den neuen Regeln.
PROBE_TYPES.update(Fensteroptikspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
EVIDENCE.update(Fensteroptikspiel="Alle Anleitungen aus Wegweiser.psv passen in ihre Felder im Hilfefenster, alle Hilfeansichten in zwei Schrift- und Fenstergrößen ohne Regelbefund, auch ohne Zeile in einer Schaltfläche oder über einer anderen Zeile, im Linux-Client ohne Bildausgabe", Schlauchwagenspiel="Brunnenkarte, Fenster mit Erklärung in höchstens vier Zeilen vor und nach dem Kauf und am Frosttag, Liste mit Name und Schlauchweg in ihren Spalten, Kauf, Füllung am Beet, Hofsuche und Frosttag im Linux-Client ohne Bildausgabe", Bentonitspiel="Fenster Bodenarten mit Name und Bodenzeile in den Spalten der Listenzeile, Weg aus dem Weltmenü der bepflanzten Sandfläche mit gewählter Fläche, kein Weg an der Lehmfläche, Sperren, Gabe, Verweis zu den Naturregeln und Hofsuche im Linux-Client ohne Bildausgabe", Fertigkeitsspiel="Reiter Fertigkeiten über Hofbuch, Meldekarte, Hofpost und Hofsuche, letzte Freischaltung über der Fußzeile, eine Stufe durch eigene Arbeit, Hausrezept in der Hofküche, Speichern und Laden ohne neue Meldung")  # ↳ Beschreibt, was die Proben belegen.

# BP-093.03: Geschichte der Region. Acht Orte im Talwald und am Talbach, je Streifzug höchstens einer, mit Hofpost, Hofchronik und Wertung Heimatkunde.
# Die erweiterte Spielprobe des Umlands prüft auch den Reiter „Geschichte“, darum steht die Spielart des Umlands mit der neuen Kernart auf demselben Lauf.
LOG.update(Regionkern="Sammlung16-Linux", Umlandspiel="Sammlung16-Linux")  # ↳ Orte, Chronik und Fenster gehören zum Sammellauf 16 mit der Heimatkunde.
PROBE_TYPES.update(Regionkern="Kern")  # ↳ Die Orte belegt der Kernlauf, die Bedienung die erweiterte Spielprobe des Umlands.
EVIDENCE.update(Regionkern="Acht Orte mit Startprüfung und Hinweisen, feste Folge von vierzehn Streifzügen über Frühling, Sommer und Herbst mit höchstens einem Ort je Gang, Hofpost und Hofchronik je Ort, Spurensuche, Heimatforschung und Chronik des Tals, Laden nach jedem Gang ohne doppelte Belohnung, Altstand und acht Gegenproben im Linux-Kern",  # ↳ Beschreibt die belegte Wirkung der Kernprobe.
                Umlandspiel="Hofsuche, Fenster, Sperre ohne Angel, Textbreiten, Wanderweg zeigen, Wegweiser, Start, Figur unterwegs, Laden im Wald, Lager, Talbach mit Tageskarte, Reiter Geschichte vor und nach zwei Orten mit Wahl, Hofchronik mit Filter Heimatkunde, Hofpost und Hofsuche, Hofküche planen, Reiter Umland mit zwei Seiten, Rezept ohne Fund zurück ins Umland und Bärlauchpesto am Herd nach Laden im Linux-Client")  # ↳ Die Spielprobe des Umlands prüft jetzt auch die Geschichte der Region.

# Spiellogik beim Durchspielen, Paket 2: Ein fremder Geburtstag zeigt sich erst bei der Person (BP-058.01), Eingemachtes aus einer
# Abneigung und Bachfische passen zu den Gründen der Personen (BP-058.16), jeder planbare Bau zählt im Hofausbau (BP-094.01),
# Streifzüge ins Umland zählen Erfahrung im Fach ihres Orts (BP-056.08, BP-093.01).
LOG.update(Freundschaftkern="Sammlung17-Linux", Chronikkern="Sammlung17-Linux")  # ↳ Freundschaft und Hofchronik aus dem Lauf mit beiden Proben.
LOG.update(Fertigkeitskern="Sammlung17-Linux", Fertigkeitsspiel="Sammlung17-Linux")  # ↳ Erfahrung im Umland, Kern und Reiter Fertigkeiten aus demselben Lauf.
EVIDENCE.update(Freundschaftkern="Begegnung, Plaudern, Modellwahl unter erlaubten Zeilen, Geschenke als Eigenverbrauch, fremder Geburtstag erst bei der Person, Eingemachtes aus einer Abneigung, Briefe je Stufe, Nachlassen und Laden im Linux-Kern")  # ↳ Ergänzt Geburtstag und Abneigungen.
EVIDENCE.update(Fertigkeitskern="Katalog mit allen Arbeiten an Offenstall und Bienenstand und Streifzügen im Fach ihres Orts, Wachstum durch eigene Arbeit, Talwald und Talbach mit Tempo ohne Teichkunde, Kniffe, Hausrezepte, Freischaltung über den Rang und zwölf abgewiesene Manipulationen mit Laden")  # ↳ Ergänzt die Erfahrung im Umland.
EVIDENCE.update(Chronikkern="Hofchronik und Dorfschau im vollständigen Linux-Kernlauf, Hofausbau mit Bienenstand und Offenstall, jeder planbare Bau in der Wertung")  # ↳ Ergänzt die Umkehrprobe der Anlagen.

# BP-105.04 bis BP-105.06, BP-036.04 und BP-052.01: Ruhige Fensterköpfe und Verweise mit Wegrichtung. Die Regel „Platte in der Kopfzeile“ gilt auch im Seitenfenster,
# Verweise zeigen ↗ hinüber und ← zurück, Handelssorten stehen ungekürzt im Fachmarkt, Imkerei und Freunde im Dorf mit richtigen und kurzen Zeilen.
LOG.update(Schalterspiel="Sammlung18-Linux", Fensteroptikspiel="Sammlung18-Linux", Handelssortenspiel="Sammlung18-Linux", Imkereispiel="Sammlung18-Linux", Freundschaftspiel="Sammlung18-Linux")  # ↳ Bindet Regel-, Fenster-, Fachmarkt-, Imkerei- und Freundschaftsproben an den Sammellauf 18 mit Paket 2.
EVIDENCE.update(Handelssortenspiel="Saatgutbank mit gekauften Sorten, Kulturwahl, Sperren für Benennen, Auslese und Kreuzen, jede Sorte mit Kultur und Sortennamen ungekürzt in der Artikelliste des Fachmarkts im Linux-Client ohne Bildausgabe",  # ↳ Ergänzt die Artikelliste.
                Imkereispiel="Hofübersicht, Bau, Fenster am Bienenstand, Weltmenü, Hofsuche, Hilfe, Ernte mit Glas und Wachsplatte in der Einzahl, Kerzen ziehen, Speichern und Laden und Abgabe mit Rückfrage",  # ↳ Ergänzt die Einzahl.
                Freundschaftspiel="Hofsuche, Personenkarte, Hofpost, Hingehen samt Sperre mit dem Grund des Kerns während des Mähens, Plaudern, Geschenk, Modellwahl und kurze Platzhalter auf Stufe Fremd im Seitenfenster Freunde im Dorf ohne Bildausgabe")  # ↳ Ergänzt die Platzhalter.

# BP-093.04: Talhang als dritter Ort im Umland mit vier Funden, vier Gläsern der Hofküche und drei Orten der Geschichte.
# Kern, Wildküche, Geschichte und Spielprobe des Umlands prüfen den Hang mit, darum stehen alle vier Arten auf dem Sammellauf 18.
LOG.update(Umlandkern="Sammlung18-Linux", Wildkuechekern="Sammlung18-Linux", Regionkern="Sammlung18-Linux", Umlandspiel="Sammlung18-Linux")  # ↳ Ein Lauf für Funde, Gläser, Orte und Fenster.
# Beim Zusammenführen mit der Spiellogik aus PR 243 zählt auch der Talhang im Gärtnern (BP-056.08).
LOG.update(Fertigkeitskern="Sammlung18-Linux")  # ↳ Katalog und Streifzüge an alle drei Orte aus dem Sammellauf 18.
EVIDENCE.update(Fertigkeitskern="Katalog mit allen Arbeiten an Offenstall und Bienenstand und Streifzügen im Fach ihres Orts, Wachstum durch eigene Arbeit, Talwald, Talbach und Talhang mit Tempo ohne Teichkunde, Kniffe, Hausrezepte, Freischaltung über den Rang und zwölf abgewiesene Manipulationen mit Laden")  # ↳ Nennt den Talhang.
EVIDENCE.update(Umlandkern="Katalog mit zehn Waren, Wanderweg, Talwald, Talbach und Talhang mit Speichern unterwegs, Tageskarte im Haushaltsbuch, Verkauf am Dorfmarkt, vier Jahreszeiten an Wald und Hang, Sperren, Altstand, Preisschutz mit drei Orten und Gegenproben im Linux-Kern",  # ↳ Der Kern prüft jetzt drei Orte.
                Wildkuechekern="Acht Gläser aus den Funden von Talwald und Talhang in vier Jahreszeiten angesetzt, nach Laden abgeholt und am Dorfmarkt verkauft, Zutat, Kosten, Wasser und Frist je Glas, Katalog, Schauklasse, Ressourcenregister, Altstand mit Tagespreisen und Testnachweis je Katalogkarte im Linux-Kern",  # ↳ Vier Gläser vom Hang kommen hinzu.
                Regionkern="Elf Orte mit Startprüfung und Hinweisen, feste Folge von Streifzügen über alle vier Jahreszeiten mit höchstens einem Ort je Gang, Hofpost und Hofchronik je Ort, vier Stufen der Heimatkunde, Laden nach jedem Gang ohne doppelte Belohnung, Altstand und acht Gegenproben im Linux-Kern",  # ↳ Drei Orte am Hang kommen hinzu.
                Umlandspiel="Hofsuche, Fenster mit drei Orten, Sperre ohne Angel, Textbreiten, Wanderweg zeigen, Wegweiser, Start, Figur unterwegs, Laden im Wald, Lager, Talbach mit Tageskarte, Talhang mit Löwenzahn, Reiter Geschichte vor und nach drei Orten mit Wahl, Hofchronik mit Filter Heimatkunde, Hofpost und Hofsuche, Hofküche planen, Reiter Umland mit vier Seiten, Rezept ohne Fund zurück ins Umland und Bärlauchpesto am Herd nach Laden im Linux-Client")  # ↳ Die Spielprobe des Umlands prüft jetzt auch den Hang.

# BP-105.05, BP-105.06 und BP-052.01: Wege aus Arbeitsplan, Lager und Regenstation als Verweise, die fünf Baupläne der Hofübersicht
# gleich in zwei Zeilen und Gewichte der Imkerei auf 10 g und 100 g abgerundet.
LOG.update(Schalterspiel="Sammlung18-Linux", Imkereikern="Sammlung18-Linux", Imkereispiel="Sammlung18-Linux")  # ↳ Bindet Fenster-, Imkereikern- und Imkereiproben an den Sammellauf 18 mit den abgerundeten Gewichten.
EVIDENCE.update(Imkereikern="Bau, Volkskauf am Stand, Durchsicht mit Erfahrung in der Tierhaltung, Ernte mit Glaskosten, geteilte Tracht, Gewichte auf 10 g und 100 g abgerundet, Winterhunger und Futter, Abgabe, 20 manipulierte Spielstände, Karten, zwei Bienenjahre, Weltmenü, Kerzen aus eigenem Wachs und Preisschutz im Linux-Kern")  # ↳ Ergänzt die Gewichte.

# BP-115.07: Testnachweis für die letzten vier spielbaren Karten. Imkerei-, Schnittblumen- und Teichprobe melden Bienenstand,
# Wiesenblumen, Wiesenstrauß und Angel an den Katalog zurück. Die Teichprobe zählt seitdem zehn Karten und steht darum mit den beiden neuen Proben auf demselben Lauf.
LOG.update(Katalognachweis="Sammlung19-Linux")  # ↳ Imkerei, Wiese und Teich melden ihre Karten im Sammellauf 19.
PROBE_TYPES.update(Katalognachweis="Kern")  # ↳ Die Rückmeldung an den Katalog belegt der Kernlauf.
EVIDENCE.update(Katalognachweis="Bienenstand und Bienenvolk nach Bau, Kauf und Laden, Honig und Wachs nach Ernte, Heimweg mit Laden und Angebot am Dorfmarkt, Stabkerze und Kerzenrezept nach Ziehen, Laden und Verkauf, Wiesenblumen und Wiesenstrauß vom Schnitt bis zum Verkauf am Hofstand, Angel mit Einmalkauf und Fang am Dorfsee, alle Karten der drei Proben in beiden Richtungen verglichen",
                Inhaltsnachweis="Grundkulturen im Beet, Testnachweise aus Pflanzen-, Obst-, Gartencenter-, Stellplatz-, Hühner-, Küchen-, Anfrage-, Hof-, Dorf-, Gieß- und Spätfrostprobe in beiden Richtungen verglichen")  # ↳ Die Teichprobe steht seit dem Katalognachweis bei der neuen Art, die übrigen Proben bleiben beim Sammellauf 5.

# BP-093.02: Gläser aus den Fischen vom Talbach. Forellencreme und saurer Barsch laufen über die Wildküche, die Kern- und
# die Spielprobe des Umlands prüfen sie mit, darum stehen alle drei Umlandarten auf dem Sammellauf 19.
LOG.update(Wildkuechekern="Sammlung19-Linux", Umlandkern="Sammlung19-Linux", Umlandspiel="Sammlung19-Linux")  # ↳ Funde, Gläser vom Bach und Fenster gehören zum Sammellauf 19.
EVIDENCE.update(Wildkuechekern="Zehn Gläser aus den Funden von Talwald, Talhang und Talbach, je Jahreszeit eines aus Wald und Hang, Forellencreme im Sommer und saurer Barsch im Herbst mit Angel und Tageskarte, jedes angesetzt, nach Laden abgeholt und am Dorfmarkt verkauft, Zutat, Kosten, Wasser und Frist je Glas, Testnachweis der Umlandkarten in beiden Richtungen")  # ↳ Umfang der Wildküche mit den Gläsern vom Bach.

# BP-105.05, BP-105.06, BP-052.02 und BP-053.01: eine gemeinsame ruhige Gewichtsschreibweise für Bienenstand, Weidetiere und
# Hühnerstall, gleiche Warnung am Offenstall, das Zonenfenster ohne Auswahl mit einem Absatz statt gesperrter Platten.
LOG.update(Schalterspiel="Sammlung19-Linux", Weidekern="Sammlung19-Linux", Weidespiel="Sammlung19-Linux", Stallspiel="Sammlung19-Linux", Imkereikern="Sammlung19-Linux", Imkereispiel="Sammlung19-Linux")  # ↳ Bindet Fenster-, Weide-, Stall- und Imkereiproben an den Sammellauf 19 mit Measures.Weight.
EVIDENCE.update(Weidekern="Offenstall, Kauf bei Ankunft, Weide vor Heu, Heuboden mit Haltbarkeit, Tränke, Gießkanne beim Personal mit Altstand, Wohlbefinden, Schur, Melken, Garn, Frischkäse, Misthaufen, Kompost, Erfahrung, Hunger, Gewichte auf 10 g und 100 g abgerundet, manipulierte Spielstände und Preisschutz im Linux-Kern", Weidespiel="Hofübersicht, Bau, Fenster am Offenstall mit genau einer Haupthandlung, Heu, Tränke, Pflege, Schur, Melken, Verarbeitung, Hilfe, Weltmenü, Hofsuche, Speichern und Laden, Ausmisten, Warnung wie in der Hofübersicht, leerer Misthaufen und Abgabe im Linux-Client ohne Bildausgabe")  # ↳ Ergänzt Gewichte, Warnung und Misthaufen.

# Spiellogik beim Durchspielen, Paket 3: „Heute am Hof“, Stallhinweis und Ruhefenster nennen einen Offenstall ohne Wasser für die Nacht
# vor den Beeten (BP-052.02, BP-136.10), Personal und Feuchteregeln lassen das Tränkenwasser (BP-025.02, BP-079.01), der Gang zum
# Offenstall ist ein Einzelbesuch, der Dauerlauf füllt die Tränken morgens (BP-115.02).
LOG.update(Weidekern="Sammlung19-Linux", Weidespiel="Sammlung19-Linux", Dauerlaufkern="Sammlung19-Linux")  # ↳ Tränke vor den Beeten in Kern, Client und Dauerlauf aus einem Lauf.
EVIDENCE.update(Weidekern="Offenstall, Kauf bei Ankunft, Weide vor Heu, Heuboden mit Haltbarkeit, Tränke, Gießkanne beim Personal mit Altstand, Tränke vor den Beeten mit Personal, Feuchteregel, Zuteilung und Stallgang als Einzelbesuch, Wohlbefinden, Schur, Melken, Garn, Frischkäse, Misthaufen, Kompost, Erfahrung, Hunger, Gewichte auf 10 g und 100 g abgerundet, manipulierte Spielstände und Preisschutz im Linux-Kern")  # ↳ Ergänzt die Tränke vor den Beeten, die Gewichte aus der Fensteroptik bleiben.
EVIDENCE.update(Weidespiel="Hofübersicht, Bau, Fenster am Offenstall mit genau einer Haupthandlung, Heu, Tränke, leere Tränke im Stallhinweis, Wasser bei Sommerhitze und Regen in Fenster und Hofübersicht wie im Stallhinweis, Pflege, Schur, Melken, Verarbeitung, Hilfe, Weltmenü, Hofsuche, Speichern und Laden, Ausmisten, Warnung wie in der Hofübersicht, leerer Misthaufen und Abgabe im Linux-Client ohne Bildausgabe")  # ↳ Ergänzt den Stallhinweis, Warnung und Misthaufen aus der Fensteroptik bleiben.
EVIDENCE.update(Dauerlaufkern="Ein wachsender neuer Hof mit Dorfleben, Talgeschichte, Hofpost, Bienenstand, Weidetieren mit Tränken am Morgen, Streifzügen, Handelssorten, Wiesenpinsel, Gesprächen, Geschenken, Dorfanfragen und Frist des Meisterbriefs über ein Spieljahr mit Speichern und Laden an jedem Tag, mitten in Arbeiten und nach den Zufallsgriffen, eine erfahrene Kraft an der Erfahrungsgrenze, das Ortsklima eines Nachbarbeets nach einer Ernte und drei echte Spielstände aus 1.3.0.0 mit Küchen-, Kompost- und Wassergang neben dem Gießauftrag einer Hilfskraft.")  # ↳ Ergänzt die Tränken am Morgen.

# BP-105.05, BP-105.06 und BP-047.06: Keine Zeile im Fenster oder in seiner Meldung endet mit „…“, Hilfen für zwei Zeilen,
# gezählte Listen und Kurzfassungen mit vollem Text am Zeiger, Laub am Teich ruhig abgerundet wie in den Ställen.
LOG.update(Schalterspiel="Sammlung20-Linux", Fensteroptikspiel="Sammlung20-Linux", Lesbarspiel="Sammlung20-Linux", Teichlaub="Sammlung20-Linux")  # ↳ Bindet Regel-, Hilfe-, Lesbarkeits- und Teichlaubprobe an den Lauf ohne gekürzte Zeilen.
EVIDENCE.update(Fensteroptikspiel="Alle Anleitungen aus Wegweiser.psv passen in ihre Felder im Hilfefenster, alle Hilfeansichten in zwei Schrift- und Fenstergrößen ohne Regelbefund, auch ohne Zeile in einer Schaltfläche, über einer anderen Zeile oder mit „…“ am Ende, im Linux-Client ohne Bildausgabe", Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, Kurzfassung am Satzende und vor dem Trenner, Namensliste mit gezähltem Rest, im Linux-Client ohne Bildausgabe", Teichlaub="Laub aus dem Wind, Reichweite des Keschers, Ablage am Ufer, Schlamm nach dem Absinken, Gewichte auf 10 g und 100 g abgerundet, Gegenproben und Laden im Linux-Kern")  # ↳ Nennt die neue Regel, die Hilfen und die ruhigen Laubgewichte.

# BP-047.13: Räucherkammer. Ein eigenes Gebäude räuchert bis zu sechs frische Fische einer Art und Güte zu zehn Tage
# haltbarem Räucherfisch. Kern, Preisschutz und Spielprobe stehen auf dem Sammellauf 20.
LOG.update(Raeucherkammerkern="Sammlung20-Linux", Raeucherkammerspiel="Sammlung20-Linux")  # ↳ Kern und Fenster der Räucherkammer stammen aus demselben Lauf.
PROBE_TYPES.update(Raeucherkammerkern="Kern", Raeucherkammerspiel="Spiel")  # ↳ Trennt Buchung, Fristen und Preisschutz im Kern von der Bedienung an der Kammer.
EVIDENCE.update(Raeucherkammerkern="Bau neben dem Baumenü, sechs Sperren in Vorschau und Auftrag, Karpfen vom Dorfsee mit Späne erst an der Kammer, Kosten des Fangs auf dem Räucherfisch, Schleie, Forelle und Barsch über das Weltmenü, Verkauf aller vier Waren, Fristen über zehn Nächte, zehn manipulierte Spielstände, Abbau erst nach dem Gang, Zeit und Geld bis zum Cent, Hofrat, Hofausbau, Wegweiser, Altstand, Testnachweis der fünf Karten und Preisschutz im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Raeucherkammerspiel="Modell im Bauplatz, Auslage der vier Räucherfische, Planung über den Hofrat, Sperre ohne Fisch mit Weg zum Dorfsee, Karpfen im Fenster geräuchert, Bachforelle über das Weltmenü, F1, Objekthilfe, Hofübersicht, Hofsuche, Speichern und Laden im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.

# BP-134.04, BP-065.17, BP-103.14, BP-103.17 und BP-088.01: Schilder der Hofansicht überdecken sich nicht, die Packungsangabe
# im Fachmarkt nennt Gramm und Milliliter, Zeigen ohne Fensterwechsel ist eine Platte.
LOG.update(Griffspiel="Sammlung20-Linux", Lesbarspiel="Sammlung20-Linux", Regenschattenspiel="Sammlung20-Linux", Wetterstationspiel="Sammlung20-Linux", Dorflebenspiel="Sammlung20-Linux")  # ↳ Bindet Welt-, Lesbarkeits-, Regenmesser-, Wetterstations- und Dorffestprobe an den Lauf mit ausweichenden Schildern.
EVIDENCE.update(Griffspiel="Handgriffe, Namensschilder am Fachmarkt und Schilder in der Karte ohne Überdeckung im Linux-Client ohne Bildausgabe", Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, Kurzfassung am Satzende und vor dem Trenner, Namensliste mit gezähltem Rest, Packungsangabe in Gramm und Millilitern, im Linux-Client ohne Bildausgabe", Regenschattenspiel="Dachmaße der Modelle, Fenster, Kauf, Platzwahl, Zeigen als Platte, Tauschen, Ablesen, Hofatlas und Hofsuche im Linux-Client ohne Bildausgabe", Wetterstationspiel="Hofübersicht, Fenster, Kauf, Standortwahl, Zeigen als Platte, Talbote und Hofsuche im Linux-Client ohne Bildausgabe", Dorflebenspiel="Dorfkalender mit Hofpost, Posteingang, Talbote und Hofsuche als Zugang, Zeigen am Termin als Platte, Stände und Planwagen nach Uhrzeit, Festschmuck mit Mittelstück, verlegter Markttag in Hofpost und Kalender und Texte ohne Kürzung im Linux-Client")  # ↳ Nennt Schilder, Packungsangabe und Zeigen als Platte.

# BP-094.16: Wertungen für Imkerei, Schäferei, Ziegenhaltung und Streifzüge. Vier Wertungen am Ende der Hofchronik
# lesen lebenslange Zähler. Kern und Spielprobe stehen auf dem Sammellauf 20.
LOG.update(Tierwertungkern="Sammlung20-Linux", Tierwertungspiel="Sammlung20-Linux")  # ↳ Kern und Hofchronik der vier Wertungen stammen aus demselben Lauf.
PROBE_TYPES.update(Tierwertungkern="Kern", Tierwertungspiel="Spiel")  # ↳ Trennt Zähler, Stufen und Nachtrag im Kern von der Bedienung der Hofchronik.
EVIDENCE.update(Tierwertungkern="Vier Wertungen am Ende des Katalogs mit je drei Stufen, erste Stufen aus echter Honigernte, Schur, Melkgang und Streifzug mit Tag, Beleg und Hofpost, Zeile der Hofchronik, Abgabe und Abbau ohne Rücknahme, Speichern und Laden, stiller Nachtrag für einen Stand der Fassung davor",  # ↳ Umfang der Kernprobe.
                Tierwertungspiel="Erster Honig nach der Ernte im Linux-Client, Karte der Hofpost öffnet die Imkerei auf der zweiten Seite der Wertungen, dritte Seite mit Schäferei, Ziegenhaltung und Streifzügen, Regeln der Bedienung ohne Befund")  # ↳ Umfang der Spielprobe.

# BP-052.05: Heu aus der eigenen Mahd. Mit Offenstall kommt gemähtes Gras an trockenen Tagen als Heu auf den Heuboden, Regen,
# Schnee und ein voller Heuboden lassen es als Mulch liegen. Weidekern und Weidespiel ziehen mit auf diesen Lauf, weil StoreHay
# jetzt die Zahl der Heupartien begrenzt und die Spielprobe am Offenstall vor der Tränke mäht.
LOG.update(Heumahdkern="Sammlung21-Linux", Heumahdspiel="Sammlung21-Linux", Weidekern="Sammlung21-Linux", Weidespiel="Sammlung21-Linux")  # ↳ Mahd, Heuboden und Offenstall aus demselben Lauf.
PROBE_TYPES.update(Heumahdkern="Kern", Heumahdspiel="Spiel")  # ↳ Trennt Menge, Mulch, Wetter und Preisschutz im Kern von der Bedienung über die Leiste.
EVIDENCE.update(Heumahdkern="5,2 kg Heu von neun vollen Wiesenmetern an einem trockenen Tag über den regulären Mähauftrag, Standort der Vegetationskarte und Pinselvorschau mit derselben Menge, Gras im Heu fehlt dem Mulch, Regen und voller Heuboden lassen Mulch, bei knappem Platz bleibt der Rest liegen, Morgennebel trocknet, ohne Offenstall alter Wortlaut und alte Mulchregel, höchstens 256 Heupartien mit Zusammenfassen der beiden ältesten, Preisschutz mit drei Vorschauen ohne Wirkung, Mähen und Wiesenpinsel nach Laden gleich, Heu nur an trockenen Tagen in der angekündigten Menge ohne Geld und Ware",  # ↳ Umfang der Kernprobe.
                Heumahdspiel="Mährechteck über Mehr und Rasen mähen mit Hinweis auf das Heu in zwei Zeilen, Rückmeldung mit etwa 5,2 kg Heu, die Figur mäht, der Heuboden wächst um dieselbe Menge, Esc beendet das Werkzeug, Regeln der Bedienung ohne Befund")  # ↳ Umfang der Spielprobe.

# BP-012.01: Landkarte mit Nebel rings um den Hof. Gebiete zu 72 m mit fester Landschaft, Ort und Funden je Startwert, erkundet per
# Streifzug am Rand des Bekannten. Die Fensterhilfe kennt mit der Landkarte vierzehn Fenster, Kern und Spielprobe des Umlands prüfen
# den Wanderweg am Nordrand, das Schild am Hofrand und den Verweis zur Landkarte mit, darum stehen sie auf demselben Lauf.
LOG.update(Landkartekern="Sammlung20-Linux", Landkartespiel="Sammlung20-Linux", Fensterhilfekern="Sammlung20-Linux", Fensterhilfespiel="Sammlung20-Linux", Umlandkern="Sammlung20-Linux", Umlandspiel="Sammlung20-Linux")  # ↳ Ein Lauf für Landkarte, Hilfe und Umland.
PROBE_TYPES.update(Landkartekern="Kern", Landkartespiel="Spiel")  # ↳ Trennt Gegend, Erkunden, Spielstand und Preisschutz von der Bedienprobe.
EVIDENCE.update(Landkartekern="Acht Landschaften und 16 Orte fest je Startwert, Hof, Dorf und Umland bekannt, Nebel dahinter, Gebiete am Rand mit Speichern unterwegs erkundet, ein Gang je Gebiet und Tag, Weg nach Abstand, Wiederkehr bis zum Vorrat, Tagesreichweite bis zur Dämmerung, Aussichtspunkt, neuer Vorrat je Jahreszeit, Aufträge unterwegs abgewiesen, Altstand, falsche Speicherteile und Preisschutz ohne Kosten im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Landkartespiel="Kartenmenü, Hofsuche und Umland ins Fenster, Vorschlag am Nebelrand, Zoom über sechs Stufen und Mausrad, Verschieben und Hof, Wege zu Hof, Talwald und Dorf, Nebel gesperrt, Start im Fenster, Schild am Ausgang, Figur unterwegs, Laden unterwegs, Funde zurück, Texte je Jahreszeit und Bedienflächen ohne Überlagerung im Linux-Client ohne Bildausgabe",  # ↳ Umfang der Bedienprobe.
                Fensterhilfekern="Vierzehn Hilfethemen mit eigenem Ziel, Talgeschichte ab Kapitel 1, Dorfkalender nur mit Dorfplatz, Mischkultur nur mit leerem Beet, Bodenarten nur mit Freilandbeet, dazu die Ego-Ansicht mit eigenem Thema auf beiden Höfen, Lesen ohne Wirkung auf den Hof im Linux-Kern",  # ↳ Die Landkarte ist das vierzehnte Thema, die Ego-Ansicht hat ein eigenes ohne Fenster.
                Fensterhilfespiel="F1 in Talgeschichte, Dorfkalender, Freunde im Dorf, Börse, Nachbarhöfe, Umland, Mischkultur, Sitzplatzberatung, Wetterstation, Regenmesser, Bodenarten, Ortsentwicklung, Betrieb und Landkarte nach dem Sprung aus der Hilfe auf zwei Höfen mit zwei Schrift- und Fenstergrößen, an einem frischen Beet und im Betrieb über seine Taste, Sprung aus der Hilfe in die Ego-Ansicht mit eigenem Thema auf beiden Höfen im Linux-Client ohne Bildausgabe")  # ↳ F1 auch auf der Landkarte und in der Ego-Ansicht.

# Spiellogik beim Durchspielen, Paket 4: „Heute am Hof“, Ruhefenster, Fenster und Weltmenü warnen vor einem Bienenvolk, dessen
# Vorrat mit der Tracht des Tages nicht für die Nacht reicht, Winterfutter geht dann auch mit Honig (BP-052.01, BP-136.10).
LOG.update(Imkereikern="Sammlung21-Linux", Imkereispiel="Sammlung21-Linux")  # ↳ Bienenhunger in Kern und Client aus einem Lauf.
EVIDENCE.update(Imkereikern="Bau, Volkskauf am Stand, Durchsicht mit Erfahrung in der Tierhaltung, Ernte mit Glaskosten, geteilte Tracht, Gewichte auf 10 g und 100 g abgerundet, Winterhunger und Futter, Abgabe, 20 manipulierte Spielstände, Karten, zwei Bienenjahre, Weltmenü, Kerzen aus eigenem Wachs und Preisschutz, Warnung vor knappem Futter in Heute am Hof mit Tracht des Tages und Notfütterung trotz Honig im Linux-Kern")  # ↳ Ergänzt den Nachweis um Paket 4 der Spiellogik.
EVIDENCE.update(Imkereispiel="Hofübersicht, Bau, Fenster am Bienenstand, Weltmenü, Hofsuche, Hilfe, Ernte mit Glas und Wachsplatte in der Einzahl, Kerzen ziehen, Speichern und Laden und Abgabe mit Rückfrage, knappes Futter über Heute am Hof und Ruhefenster bis zur Gabe")  # ↳ Ergänzt den Nachweis um Paket 4 der Spiellogik.

# Spiellogik beim Durchspielen, Paket 5: Morgenrunde, Pflegeweg der Tagesplanung und Flächengießen lassen das Wasser, das den
# Tränken der Offenställe für die Nacht fehlt, im Brunnen (BP-052.02, BP-024.02, BP-042.02).
LOG.update(Weidekern="Sammlung21-Linux", Weidespiel="Sammlung21-Linux")  # ↳ Tränkenwasser der Morgenrunde in Kern und Client aus einem Lauf.
EVIDENCE.update(Weidekern="Offenstall, Kauf bei Ankunft, Weide vor Heu, Heuboden mit Haltbarkeit, Tränke, Gießkanne beim Personal mit Altstand, Tränke vor den Beeten mit Personal, Feuchteregel, Zuteilung und Stallgang als Einzelbesuch, Wohlbefinden, Schur, Melken, Garn, Frischkäse, Misthaufen, Kompost, Erfahrung, Hunger, Gewichte auf 10 g und 100 g abgerundet, manipulierte Spielstände und Preisschutz, Morgenrunde, Ideen und Flächengießen lassen das Tränkenwasser im Linux-Kern")  # ↳ Ergänzt den Nachweis um Paket 5 der Spiellogik.
EVIDENCE.update(Weidespiel="Hofübersicht, Bau, Fenster am Offenstall mit genau einer Haupthandlung, Heu, Tränke, leere Tränke im Stallhinweis, Wasser bei Sommerhitze und Regen in Fenster und Hofübersicht wie im Stallhinweis, Pflege, Schur, Melken, Verarbeitung, Hilfe, Weltmenü, Hofsuche, Speichern und Laden, Ausmisten, Warnung wie in der Hofübersicht, leerer Misthaufen und Abgabe, Morgenrunde und Flächengießen mit leerer Tränke im Linux-Client ohne Bildausgabe")  # ↳ Ergänzt den Nachweis um Paket 5 der Spiellogik.

# Spiellogik beim Durchspielen, Paket 6: Die Siebentageprognose rechnet Vorauszahlung, Nachzahlung und Zuschläge des Finanzamts
# an ihrem Abend ein wie die Hofkasse (BP-071.10, BP-071.08, BP-131.01).
LOG.update(Steuerkern="Sammlung21-Linux", Steuerspiel="Sammlung21-Linux")  # ↳ Steuern in der Kassenprognose in Kern und Client aus einem Lauf.
EVIDENCE.update(Steuerkern="Tarif 2026, Bescheid mit Freibetrag, Vortrag und Schätzung, drei Steuerjahre mit Zahlungen und Zuschlägen, manipulierte Spielstände und gespielter Hof über zwei Jahre, Steuern in der Kassenprognose im Linux-Kern")  # ↳ Ergänzt den Nachweis um Paket 6 der Spiellogik.
EVIDENCE.update(Steuerspiel="Hofkasse → Kassenstand → Steuern, Hofsuche, Erklärung, Bescheid, Kassenstand und Ergebnisrechnung, Prognose mit Steuern im Linux-Client ohne Bildausgabe")  # ↳ Ergänzt den Nachweis um Paket 6 der Spiellogik.

# Spiellogik beim Durchspielen, Paket 7: „Heute am Hof“ nennt Steuern ohne Deckung und die Frist der Steuererklärung und
# öffnet die Seite Steuern der Hofkasse (BP-071.10, BP-136.10).
LOG.update(Steuerkern="Sammlung21-Linux", Steuerspiel="Sammlung21-Linux")  # ↳ Steuern in Heute am Hof in Kern und Client aus einem Lauf.
EVIDENCE.update(Steuerkern="Tarif 2026, Bescheid mit Freibetrag, Vortrag und Schätzung, drei Steuerjahre mit Zahlungen und Zuschlägen, manipulierte Spielstände und gespielter Hof über zwei Jahre, Steuern in der Kassenprognose, Steuern in Heute am Hof im Linux-Kern")  # ↳ Ergänzt den Nachweis um Paket 7 der Spiellogik.
EVIDENCE.update(Steuerspiel="Hofkasse → Kassenstand → Steuern, Hofsuche, Erklärung, Bescheid, Kassenstand und Ergebnisrechnung, Prognose mit Steuern, Heute am Hof führt zu den Steuern im Linux-Client ohne Bildausgabe")  # ↳ Ergänzt den Nachweis um Paket 7 der Spiellogik.

# BP-105.05, BP-105.06 und BP-010.01: Seitenfenster enden höchstens 90 Punkte unter ihrem untersten Inhalt, die Regelprüfung
# meldet sonst „Leerer Fensterboden“. Das Beetfenster nennt die Bodenreserve auch unter Glas und bei Regen.
LOG.update(Schalterspiel="Sammlung21-Linux", Lesbarspiel="Sammlung21-Linux")  # ↳ Bindet Regel- und Lesbarkeitsprobe an den Lauf mit der neuen Regel.
EVIDENCE.update(Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, Kurzfassung am Satzende und vor dem Trenner, Namensliste mit gezähltem Rest, Packungsangabe in Gramm und Millilitern, Bodenreserve auch unter Glas und bei Regen mit Wert, im Linux-Client ohne Bildausgabe")  # ↳ Nennt die Bodenreserve unter Glas und bei Regen.

# Sammellandung 21: Mit der Ego-Ansicht aus Paket 12 der Bedienung erklärt F1 vierzehn Fenster und die Ego-Ansicht.
# Kern und Client der Fensterhilfe stehen darum auf dem Sammellauf 21, die Läufe der Landkarte und der Bedienung
# sind parallel.
LOG.update(Fensterhilfekern="Sammlung21-Linux", Fensterhilfespiel="Sammlung21-Linux")  # ↳ Fensterhilfe mit Landkarte und Ego-Ansicht aus einem Lauf.

# BP-088.07: Festformen der Jahreszeitenfeste. Am Vorabend legt der Morgen fest, ob das Fest groß, still oder wie gewohnt mit
# Dank gefeiert wird. Die Proben des Dorflebens prüfen die Formen mit, die Belege festformen und festformspiel verweisen in
# Nachweise.psv auf deren Zeilen. Darum ziehen beide Arten auf den Lauf und ihre Texte nennen die Formen.
LOG.update(Dorflebenkern="Sammlung23-Linux", Dorflebenspiel="Sammlung23-Linux")  # ↳ Dorfleben mit Festformen aus einem Lauf.
EVIDENCE.update(Dorflebenkern="Katalog, Feste am Schautag, Planung der Spielleitung mit Ablehnungsgründen, Nachfrage am Termintag, Hofpost, Talbote, Gästetag, "
                "Haushalte auf eigenen Zellen, Speichern und Laden auf dem Weg zum Platz, Dorfrat über vier Wochen, Aufbau auf drei Dorfplänen, Markttag bei Regen "
                "einmal verlegt mit denselben Waren, großes Fest nach 60 verkauften Stück mit Festtafel und dritter Ware, stilles nach Dürre ohne Girlanden, "
                "Dank bei 30 Stück wie gewohnt, Laden bytegenau und abgewiesene Kalender und Festformen im Linux-Kern",  # ↳ Umfang der Kernprobe mit Festformen.
                Dorflebenspiel="Dorfkalender mit Hofpost, Posteingang, Talbote und Hofsuche als Zugang, Zeigen am Termin als Platte, Stände und Planwagen nach Uhrzeit, "
                "Festschmuck mit Mittelstück, verlegter Markttag in Hofpost und Kalender, Ausblick auf das nächste Fest, großes Fest mit Festtafel und stilles ohne "
                "Girlanden mit Anlass im Kalender und Texte ohne Kürzung im Linux-Client")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.


# BP-105.06: Steht in der letzten Zeile eines Absatzes nur ein Wort, rückt der gemeinsame Umbruch ein Stück der vorigen Zeile nach.
LOG.update(Lesbarspiel="Sammlung22-Linux")  # ↳ Bindet die Lesbarkeitsprobe an den Lauf mit der Witwenregel.
EVIDENCE.update(Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, Kurzfassung am Satzende und vor dem Trenner, Namensliste mit gezähltem Rest, Packungsangabe in Gramm und Millilitern, Bodenreserve auch unter Glas und bei Regen mit Wert, letzte Zeile eines Absatzes ohne einzelnes Wort, im Linux-Client ohne Bildausgabe")  # ↳ Nennt die letzte Zeile ohne einzelnes Wort.

# BP-094.17: Das vierte Jahr der Talgeschichte. Nach Kapitel 12 vier Kapitel mit Anliegen zu Bienenstand, Offenstall, Räucherkammer,
# Streifzügen, Honig, Milch und Wolle. Katalog, Ablauf, Fenster und Meisterbrief ändern sich mit, darum ziehen Geschichtekern,
# Geschichtespiel, Meisterkern und Meisterspiel auf denselben Lauf.
LOG.update(Viertesjahrkern="Sammlung22-Linux", Viertesjahrspiel="Sammlung22-Linux", Geschichtekern="Sammlung22-Linux", Geschichtespiel="Sammlung22-Linux",  # ↳ Neue Arten und die Arten der Talgeschichte.
           Meisterkern="Sammlung22-Linux", Meisterspiel="Sammlung22-Linux")  # ↳ Der Meisterbrief prüft weiter nach Kapitel 12, aus demselben Lauf.
PROBE_TYPES.update(Viertesjahrkern="Kern", Viertesjahrspiel="Spiel")  # ↳ Trennt Kapitel, Zähler und Meisterbrief im Kern von der Übersicht im Fenster.
EVIDENCE.update(Viertesjahrkern="Meldung nach Kapitel 12 mit dem Beginn von Kapitel 13, Bienenstand, Offenstall und Räucherkammer über den regulären Bau, Streifzüge, Honig, Milch und Wolle über die Zähler der Wertungen, "
                "acht Anliegen im vierten Jahr, Schluss nach Kapitel 16 und Meisterbrief unverändert nach Kapitel 12 im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Viertesjahrspiel="Übersicht in zwei Abschnitten mit Pfeilen und Sperrgrund am Rand, Überschriften und Texte des vierten Jahres ungekürzt, Zeigen beim Streifzug ins Umland im Linux-Client ohne Bildausgabe",  # ↳ Umfang der Spielprobe.
                Geschichtekern="Katalog mit sechzehn Kapiteln und 48 Anliegen, Ablauf mit Dank, Überspringen, Verfall und Abschluss nach dem vierten Jahr, Jahreszeitlänge, älterer Hof, 21 abgewiesene veränderte Spielstände, zwei gespielte Höfe und ein Weg zu jedem Anliegen")  # ↳ Nennt den neuen Umfang des Katalogs.

# Abendsonne im Gegenlicht: Goldton, Abenddunst und Belichtung bis zum Untergang (BP-103.06, BP-103.03).
LOG.update(Lichtspiel="Sammlung22-Linux")  # ↳ Goldlicht, Dachhaut und Abendsonne aus der Grafikprobe, die der Sammellauf 22 als Zusatzlauf anhängt.
EVIDENCE.update(Lichtspiel="Goldton im Tages- und Jahreslauf, Abendsonne mit Abenddunst und geöffneter Belichtung im Gegenlicht sowie Dachhaut im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Grafikprobe.

# BP-058.19: Geschichten der Dorfbewohner in 15 Kapiteln je Person, mit Fassungen nach den Entscheidungen des Hofs und Bitten.
# Freundschaft und Freunde im Dorf prüfen die Kapitelzeile beim Plaudern und den Umschalter mit, darum stehen sie auf demselben Lauf.
LOG.update(Dorfgeschichtenkern="Sammlung24-Linux", Dorfgeschichtenspiel="Sammlung24-Linux", Freundschaftkern="Sammlung24-Linux", Freundschaftspiel="Sammlung24-Linux")  # ↳ Geschichten, Gespräch und Fenster aus einem Lauf.
PROBE_TYPES.update(Dorfgeschichtenkern="Kern", Dorfgeschichtenspiel="Spiel")  # ↳ Trennt Tabelle, Bedingungen und Speicherstand im Kern von der Seite Geschichte im Client.
EVIDENCE.update(Dorfgeschichtenkern="Vier Personen mit je 15 Kapiteln in 137 Fassungen und 44 Bitten, Kapitel ab ihrer Stufe mit drei Tagen und ab Kapitel 11 mit einer Woche Abstand, Tomaten und Verkauf ändern die Kapitel 3 und 5, 16 Bedingungen aus dem Spielstand, Kapitel auch bei einer anderen Zeile des Modells, nichts gebucht, falsche Zeilen und Speicherteile abgewiesen, 60 Kapitel auf einem Hof ohne Entscheidungen",  # ↳ Kernprobe.
                Dorfgeschichtenspiel="Alle Titel, Bitten und Ankündigungen in einer Zeile, alle Kapiteltexte in drei Zeilen, Umschalter Geschichte mit Marke bei fälligem Kapitel, Plaudern öffnet die Seite, Bitte Tomaten schenken offen und nach dem Geschenk erfüllt, Blättern ohne Änderung am Hof, Wechsel der Person bei offener Seite, Flächen ohne Überlagerung")  # ↳ Clientprobe.

# BP-088.05: Dorfprojekte mit Beitrag des Hofs. Sieben Vorhaben des Dorfrats über drei Jahre, Gaben aus Hofkasse und Hoflager,
# Bau, Einweihung und dauerhafte Wirkung über Markttag, Feste, Gäste, Angeln, Wanderhändler und Freundschaft.
LOG.update(Dorfprojektkern="Sammlung32-Linux", Dorfprojektspiel="Sammlung32-Linux")  # ↳ Kern, Preisschutz und Fenster der Dorfprojekte aus dem Sammellauf 32.
PROBE_TYPES.update(Dorfprojektkern="Kern", Dorfprojektspiel="Spiel")  # ↳ Trennt Katalog, Buchung, Bau und Wirkungen im Kern von Fenster, Wegen und Bauten im Client.
EVIDENCE.update(Dorfprojektkern="Katalog mit sieben Vorhaben, Aufruf mit Hofpost und Talbote, Teilgaben aus Hofkasse und Hoflager mit kürzester Frist zuerst, acht Sperren mit Grund, Bau und Einweihung mit Freundschaft und Gästen, Markttag bei Regen unter den Markthütten, drei Markthütten mit Abstand, Leon an Arbeitstagen in einer davon und die Festtafel großer Feste neben den Hütten in sechs Dörfern, Wirkungen aller sieben Vorhaben, Hofchronik, manipulierte Spielstände, Probenhof ohne Dorfleben und Preisschutz mit Vorschauen und Gaben nach dem Laden im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Dorfprojektspiel="Fenster vor dem Aufruf, Hofpost-Karte, Posteingang, Talbote, Dorfkalender und Hofsuche, Gaben mit Sperrgrund und Rest, Leon in einer Markthütte ohne eigenen Stand, Markthütten am Markttag statt Ständen, Kübel, Tränke, Lichterketten, Terrasse und Gästezimmer im Dorf, Zeilenbreiten aller Vorhaben und Bedienregeln im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.

# BP-105.06: Kopfleiste in 22 Punkten, lange Meldungen höchstens bis zur Größe der zweiten Zeile verkleinert und ausgewogen geteilt.
LOG.update(Lesbarspiel="Sammlung23-Linux")  # ↳ Bindet die Lesbarkeitsprobe an den Lauf mit Kopfleiste und Meldungen.
EVIDENCE.update(Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, Kurzfassung am Satzende und vor dem Trenner, Namensliste mit gezähltem Rest, Packungsangabe in Gramm und Millilitern, Bodenreserve auch unter Glas und bei Regen mit Wert, letzte Zeile eines Absatzes ohne einzelnes Wort, Kopfleiste und lange Meldungen in gleichbleibender Größe, im Linux-Client ohne Bildausgabe")  # ↳ Nennt Kopfleiste und Meldungen in gleichbleibender Größe.

# BP-094.18: Das fünfte Jahr der Talgeschichte. Nach Kapitel 16 vier Kapitel mit je einem Ort der Region und einer Freundschaft
# im Dorf. Katalog, Ablauf, Fenster, das Ende des vierten Jahres und der Meisterbrief nach Jahr 4 ändern sich mit, darum ziehen
# die Arten der Talgeschichte, des vierten Jahres und des Meisterbriefs auf denselben Lauf.
LOG.update(Fuenftesjahrkern="Sammlung23-Linux", Fuenftesjahrspiel="Sammlung23-Linux", Viertesjahrkern="Sammlung23-Linux", Viertesjahrspiel="Sammlung23-Linux",  # ↳ Neue Arten und die Arten des vierten Jahres.
           Geschichtekern="Sammlung23-Linux", Geschichtespiel="Sammlung23-Linux", Meisterkern="Sammlung23-Linux", Meisterspiel="Sammlung23-Linux")  # ↳ Talgeschichte und Meisterbrief aus demselben Lauf.
PROBE_TYPES.update(Fuenftesjahrkern="Kern", Fuenftesjahrspiel="Spiel")  # ↳ Trennt Kapitel, Orte und Freundschaften im Kern von der Übersicht im Fenster.
EVIDENCE.update(Fuenftesjahrkern="Meldung nach Kapitel 16 mit acht von zwölf Anliegen des vierten Jahres und dem Beginn von Kapitel 17, alte Mühlenstelle, Weinbergmauern und Fischerhütte über reguläre Streifzüge, "
                "Köhlerplatz aus dem vierten Jahr mit dem Brief erfüllt, vier Freundschaften über echte Gespräche mit der Stufe im Stand, acht Anliegen im fünften Jahr und Schluss nach Kapitel 20 im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Fuenftesjahrspiel="Übersicht in drei Abschnitten mit Pfeilen, die ihr Ziel nennen, und Sperre am Rand, Briefe, Titel und Aufgaben des fünften Jahres und Wartetext vor Kapitel 17 ungekürzt, "
                "Zeigen bei einem Ort ins Umland und bei einer Freundschaft zu den Freunden im Dorf im Linux-Client ohne Bildausgabe",  # ↳ Umfang der Spielprobe.
                Viertesjahrkern="Meldung nach Kapitel 12 mit dem Beginn von Kapitel 13, Bienenstand, Offenstall und Räucherkammer über den regulären Bau, Streifzüge, Honig, Milch und Wolle über die Zähler der Wertungen, "
                "acht Anliegen im vierten Jahr, Meldung nach Kapitel 16 mit dem Beginn von Kapitel 17 und Meisterbrief unverändert nach Kapitel 12 im Linux-Kern",  # ↳ Das vierte Jahr endet nicht mehr mit dem Schluss der Geschichte.
                Viertesjahrspiel="Übersicht in drei Abschnitten mit Pfeilen und Sperrgrund am Rand, Überschriften und Texte des vierten Jahres ungekürzt, Zeigen beim Streifzug ins Umland im Linux-Client ohne Bildausgabe",  # ↳ Die Übersicht hat seit BP-094.18 drei Abschnitte.
                Geschichtekern="Katalog mit zwanzig Kapiteln und 60 Anliegen, Ablauf mit Dank, Überspringen, Verfall und Abschluss nach dem fünften Jahr, Jahreszeitlänge, älterer Hof, 21 abgewiesene veränderte Spielstände, zwei gespielte Höfe und ein Weg zu jedem Anliegen")  # ↳ Nennt den neuen Umfang des Katalogs.

# BP-012.02: Fundstellen mit Beute in verlassenen Orten der Landkarte. Sechzehn Arten mit je drei Fassungen ihrer
# Geschichte, 70 Fundstücke in drei Seltenheiten, elf Sammlungen und vier Teile Ausrüstung. Die Fundstellen ändern Rückmeldung, Gehzeit, Dämmerung und Aussicht der Landkarte, die
# Gehzeit des gemeinsamen Auftrags im Umland und die Probe der Tierwertungen, die ihre vier Wertungen jetzt über den Schlüssel
# findet. Darum stehen Landkarte, Umland und Tierwertungen auf demselben Lauf. Der Preisschutz der Fundstellen verweist auf den
# Schritt der Landkarte, der beide prüft.
LOG.update(Fundstellenkern="Sammlung23-Linux", Fundstellenspiel="Sammlung23-Linux", Landkartekern="Sammlung23-Linux", Landkartespiel="Sammlung23-Linux",  # ↳ Ein Lauf für Fundstellen und Landkarte,
           Umlandkern="Sammlung23-Linux", Umlandspiel="Sammlung23-Linux", Tierwertungkern="Sammlung23-Linux", Tierwertungspiel="Sammlung23-Linux")  # ↳ für das Umland und die Tierwertungen.
PROBE_TYPES.update(Fundstellenkern="Kern", Fundstellenspiel="Spiel")  # ↳ Trennt Katalog, Lage, Seltenheit, Gänge, Spielstand und Preisschutz von der Bedienprobe.
EVIDENCE.update(Fundstellenkern="Sechzehn Arten verlassener Orte mit je drei Fassungen ihrer Geschichte und 70 Fundstücke in elf Sammlungen und vier Teilen Ausrüstung, Lage fest je Startwert auch nach einer neuen Art, Kleinkram und Seltenheit nach Abstand, echter Gang mit vollem Rucksack und Rest am nächsten Tag, letzte Sammlung mit sieben Stufen der Hofchronik, Wirkung von Laterne, Stiefeln, Kraxe und Fernglas, Altstand, falsche Speicherteile und Preisschutz ohne Geld und Ware im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Fundstellenspiel="Texte von Orten samt jeder Fassung ihrer Geschichte, Sammlungen und Ausrüstung, Ort erst nach dem Gang, Gang über das Fenster mit Fundstücken vorn in der Meldung, Behältnisse am Zeiger, Übersicht über Kopf und Hofsuche mit Blättern über alle Seiten und Orten je Sammlung, Rest am nächsten Tag, Laden und Bedienflächen ohne Überlagerung im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.

# BP-065.30: Anlässe der Anfragen. Jede Anfrage aus dem Dorf nennt einen Anlass nach Betrieb, Ware, Jahreszeit und Spieljahr aus
# TalCore/Anfragen.psv. Kern und Fenster laufen auf dem Sammellauf 30 mit Anlässen bis ins fünfte Jahr und der Kuhmilch, nach der
# Erweiterung für das erste Jahr mit der strengeren Probe für Auswahl, Anteil und gesperrte Namen.
LOG.update(Anlasskern="Sammlung30-Linux", Anlassspiel="Sammlung30-Linux")  # ↳ Beide Arten aus dem Sammellauf 30 mit den Anlässen bis ins fünfte Jahr und der Kuhmilch.
PROBE_TYPES.update(Anlasskern="Kern", Anlassspiel="Spiel")  # ↳ Trennt Tabelle und Wahl im Kern von der Anzeige im Fenster.
EVIDENCE.update(Anlasskern="376 Anlässe für vier Betriebe, neue bis ins fünfte Jahr, jede Zeile erreichbar, je Ware, Jahreszeit und Jahr mindestens zehn Sätze, der häufigste bei höchstens 29 %, ein genauer, zwei allgemeine und ein Anlass des laufenden Jahres, Kuhmilch mit vier Anlässen im Café und vier im Gasthof, keine Namen, Termine und Zahlen, "
                "Verteilung genau nach Gewicht, erste Ernte ohne Zufallszug und Buchung, gleich nach dem Laden, Sommeranlass nach dem Wechsel in den Herbst und neue Anlässe im zweiten Jahr im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Anlassspiel="Anlass der ersten Anfrage der Mühle unter der Anfrage im Dorfhandel und mit Betrieb am Verweis im Talboten, nach dem Laden gleich, "
                "alle Anlässe in einer Zeile der Karte im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.
# BP-025.18: Neue Bewerbungen über die Jahre, Kern und Fenster Personal aus einem Lauf.
LOG.update(Bewerbungskern="Sammlung24-Linux", Bewerbungsspiel="Sammlung24-Linux")  # ↳ Beide Proben stehen im Sammellauf 24.
PROBE_TYPES.update(Bewerbungskern="Kern", Bewerbungsspiel="Spiel")  # ↳ Trennt die Regeln der Ankunft von der Bedienung im Fenster.
EVIDENCE.update(Bewerbungskern="Ankunft, Saison, Rückkehr und Wegzug in zehn Jahreszeiten, Hofpost je Ankunft einmal, Anlass im Urlaubswunsch, Laden und älterer Spielstand", Bewerbungsspiel="Fenster Personal in drei Jahreszeiten mit allen Seiten in normaler und großer Schrift, 26 Lebensläufe mit Aufenthalt und eine Einstellung")  # ↳ Beschreibt die belegten Fälle.

# Pfützen spiegeln den Himmel: Wiesenwasser blau mit der Sonne im Rücken, Gold nur zur tiefen Sonne (BP-103.03).
LOG.update(Lichtspiel="Sammlung32-Linux")  # ↳ Goldlicht, Dachhaut, Abendsonne und Pfützenhimmel aus der Grafikprobe, die der Sammellauf 32 mit dem klaren Glas als Zusatzlauf anhängt.
EVIDENCE.update(Lichtspiel="Goldton im Tages- und Jahreslauf, Abendsonne mit Abenddunst und geöffneter Belichtung im Gegenlicht, Pfützenhimmel nach Sonnenrichtung und Spiegelungsstufe sowie Dachhaut im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Grafikprobe.

# Schiefer mit Flechten wie im Zielbild (BP-021.03): Schieferprobe aus jeder Klickfolge im Sammellauf 31.
LOG.update(Schieferflechten="Sammlung31-Linux")  # ↳ Die Schieferprobe steht auf dem Sammellauf 31.
PROBE_TYPES.update(Schieferflechten="Spiel")  # ↳ Sie läuft im Client nach der Dachhaut in jeder Klickfolge.
EVIDENCE.update(Schieferflechten="Plattengröße, Schieferfarbe und Oberkante am Modell des Hühnerstalls, Regeln für Flechten und Moos im Shader und ihre Nachrechnung auf allen Schieferflächen, im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Schieferprobe.


# BP-105.06: Titel im Seitenfenster höchstens bis 20 Punkte verkleinert, längere in zwei Zeilen.
LOG.update(Lesbarspiel="Sammlung24-Linux")  # ↳ Bindet die Lesbarkeitsprobe an den Lauf mit den Titeln im Inspektor.
EVIDENCE.update(Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, Kurzfassung am Satzende und vor dem Trenner, Namensliste mit gezähltem Rest, Packungsangabe in Gramm und Millilitern, Bodenreserve auch unter Glas und bei Regen mit Wert, letzte Zeile eines Absatzes ohne einzelnes Wort, Kopfleiste und lange Meldungen in gleichbleibender Größe, lange Titel im Inspektor in zwei Zeilen, im Linux-Client ohne Bildausgabe")  # ↳ Nennt die langen Titel im Inspektor.
# Gedächtnis der Menschen im Tal (BP-083.05): Kern und Anzeige aus dem Sammellauf 25.
LOG.update(Gedaechtniskern="Sammlung25-Linux", Gedaechtnisspiel="Sammlung25-Linux")  # ↳ Kern und Anzeige der Erinnerungen im Tal stammen aus demselben Lauf.
PROBE_TYPES.update(Gedaechtniskern="Kern", Gedaechtnisspiel="Spiel")  # ↳ Trennt Verfall, Anlässe und Wirkung im Kern von der Bedienung in Hofchronik, Hofpost, Freunden, Personal und Gesprächen.
EVIDENCE.update(Gedaechtniskern="18 Arten in drei Kreisen mit Verfall in Tausendstel Punkten, Höfe ohne Dorfleben unverändert, Gegenproben beim Laden, sechs neue Erinnerungen je Person und Tag, Wirkung ab dem nächsten Morgen auf Gebot, Aufschlüsselung und Haustür, frischer gegen alten Vorfall, echte Anlässe an Hofstand, Vorrat, Absage, Lieferverträgen und Angestellten, Lieferbeschwerde in relations.talk und market.counter bis zur nächsten Übergabe, Aussprache, getrenntes Löschen und zehn Spieljahre Speicherbedarf je Person", Gedaechtnisspiel="Hofpost nach der Nacht, Umschalter im Reiter Stammkunden, acht Karten aus dem Kern, Breite aller Zeilen für jede Art und Ware, Nachrichten, Hofsuche, Haltung bei den Freunden, Abschnitt im Personal, Löschen je Haushalt und Betrieb unter Gespräche und ein bestehender Hof ohne Umschalter")  # ↳ Was die beiden Proben belegen.

# Sprung aus der Hilfe ins offene Fenster (BP-136.03). Die Hilfeziele hatten bisher die allgemeine Belegart Spiel. Mit dem
# Vergleich vor und nach der Hilfe in 42 Fenstern und sieben offenen Zielen stehen sie auf dem Lauf dieses Pakets.
LOG.update(Hilfezielspiel="Sammlung25-Linux")  # ↳ Einstiege, Sperrgründe und Rückwege der Hilfe aus dem Lauf mit dem Sprung ins offene Ziel.
PROBE_TYPES.update(Hilfezielspiel="Spiel")  # ↳ Clientprobe ohne Bildausgabe.
EVIDENCE.update(Hilfezielspiel="Alle Einstiege der Hilfe mit Sperrgrund, F1, Querverweis, Voriges Thema und Esc in 42 Fenstern ohne Änderung an Auswahl, Seite, Filter, Kamera und Hof, der Sprung in Pflanzenbuch, Hofatlas, Grundstücke, Beetwerkzeug, Bauplanung, Zonen und Saatplan schließt dort nur die Hilfe, im Linux-Client ohne Bildausgabe")  # ↳ Text im Register.

# Bedienung, Pakete 13 bis 16 auf dem Stand nach Sammlung 21: Gamepad mit X im Werkzeug, Lernweg nach „Stopp“, Sprung aus der
# Hilfe ins offene Ziel und Tastenübersicht mit belegten Tasten in der Hilfe aus einem Lauf. Die Einzelläufe sind parallel.
LOG.update(Egopad="Sammlung25-Linux", Einstiegkern="Sammlung25-Linux", Einstiegspiel="Sammlung25-Linux", Hilfezielspiel="Sammlung25-Linux", Tastenspiel="Sammlung25-Linux")  # ↳ Fünf Arten der Pakete 13 bis 16 auf dem Lauf nach Sammlung 21.

# Bedienung, Pakete 17, 18 und 20: Im offenen Fenster und im gewählten Werkzeug nennen Hinweisband und Kurzhilfe den
# Schritt dort statt des Wegs dorthin (BP-136.01). Die Hilfeprobe prüft das in fünfzehn Fenstern samt Wasserbuch und in
# Saatgut und Gießen, die Hilfeziele stehen darum auf diesem Lauf.
LOG.update(Hilfezielspiel="Sammlung27-Linux")  # ↳ Hilfeziele samt Kurzhilfe im offenen Fenster und Werkzeug aus einem Lauf.
EVIDENCE.update(Hilfezielspiel="Alle Einstiege der Hilfe mit Sperrgrund, F1, Querverweis, Voriges Thema und Esc in 42 Fenstern ohne Änderung an Auswahl, Seite, Filter, Kamera und Hof, der Sprung in Pflanzenbuch, Hofatlas, Grundstücke, Beetwerkzeug, Bauplanung, Zonen und Saatplan schließt dort nur die Hilfe, in siebzehn offenen Fenstern und Werkzeugen samt Wasserbuch nennt die Kurzhilfe den Schritt dort statt des Wegs, unter Möglichkeiten am Hof, in der Objekthilfe eines leeren Beets und am Schlauchwagen den Weg, im Linux-Client ohne Bildausgabe")  # ↳ Text im Register.

# BP-021.25 bis 021.27 mit 014.03, 017.07, 100.02 und 140.01: Eigenheim nach eigenem Grundriss neben dem Landhaus. Räume, Wände,
# Türen und Fenster, Beläge aus dem Katalog nach Art und Farbton, Kostenvoranschlag und Bau in einem Zug. Der Hausbau ist das
# fünfzehnte Fenster mit eigenem Hilfethema, darum stehen Fensterhilfe und Hausbau auf demselben Lauf.
LOG.update(Hausbaukern="Sammlung25-Linux", Hausbauspiel="Sammlung25-Linux", Fensterhilfekern="Sammlung25-Linux", Fensterhilfespiel="Sammlung25-Linux")  # ↳ Ein Lauf für Hausbau und Hilfe auf dem Stand nach Sammellandung 22.
PROBE_TYPES.update(Hausbaukern="Kern", Hausbauspiel="Spiel")  # ↳ Trennt Grundriss, Kosten, Wegnetz, Spielstand und Preisschutz von der Bedienprobe.
EVIDENCE.update(Hausbaukern="Räume aus geschlossenen Umrissen mit gemeinsamer Wand, Winkelraum, offener Umriss, freistehende Wand, zu große und getrennte Räume und Raum ohne Tür abgelehnt, Kosten für Neubau, Anbau und Umbau nur für Neues, Katalog mit 85 Belägen in 16 Arten, Wegnetz durch Haus- und Innentür, Bau, Umbau und Laden, ungültige Grundrisse und Spielstände abgelehnt, Preisschutz auf drei Höfen im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Hausbauspiel="Verweis am Landhaus auch bei 120 % Schrift, Raum, Tür und Fenster mit der Maus, Esc im Zug, Strg + Z und Wiederholen, Beläge nach Art und Farbton für Raum und Fassade, falsche Seite ohne Wirkung, Vorschau offen, mit Dach und mit tiefen Wänden, Bau mit Buchung und Treffer in der Welt, Umbau am Eigenheim, Entwurf behalten und verworfen, Laden, Hofsuche, F1 und Bedienflächen ohne Überlagerung im Linux-Client ohne Bildausgabe",  # ↳ Umfang der Spielprobe.
                Fensterhilfekern="Fünfzehn Hilfethemen mit eigenem Ziel, Talgeschichte ab Kapitel 1, Dorfkalender nur mit Dorfplatz, Mischkultur nur mit leerem Beet, Bodenarten nur mit Freilandbeet, dazu die Ego-Ansicht mit eigenem Thema auf beiden Höfen, Lesen ohne Wirkung auf den Hof im Linux-Kern",  # ↳ Der Hausbau ist das fünfzehnte Thema mit Fenster, die Ego-Ansicht behält ihr eigenes ohne Fenster.
                Fensterhilfespiel="F1 in Talgeschichte, Dorfkalender, Freunde im Dorf, Börse, Nachbarhöfe, Umland, Mischkultur, Sitzplatzberatung, Wetterstation, Regenmesser, Bodenarten, Ortsentwicklung, Betrieb, Landkarte und Hausbau nach dem Sprung aus der Hilfe auf zwei Höfen mit zwei Schrift- und Fenstergrößen, an einem frischen Beet und im Betrieb über seine Taste, Sprung aus der Hilfe in die Ego-Ansicht mit eigenem Thema auf beiden Höfen im Linux-Client ohne Bildausgabe")  # ↳ Fünfzehn Fenster mit eigenem Thema, dazu die Ego-Ansicht.
# BP-086.03 mit 083.05: Die Erinnerungen eines Haushalts an deinen Hof stärken oder lockern seine Bindung gegen das Hoftor
# der Nachbarhöfe, Beleg und Hofpost nennen die stärkste schlechte Erinnerung als Grund. Belegt im Sammellauf 29.
LOG.update(Hoftorkern="Sammlung29-Linux")  # ↳ Das Hoftor mit Erinnerungen in der Bindung steht auf dem Sammellauf 29.
EVIDENCE.update(Hoftorkern="Vier Haushalte mit unabhängig nachgerechnetem Zug und Bindung, Verkauf zweier Höfe am selben Morgen mit Geldbörse, Haushaltsbuch, Vorrat, Tagesbedarf und Kasse des Hofs auf den Cent, unberührte Hofkasse mit Lager und Kundenbuch, treuer Haushalt, Kundenwechsel mit Grund in der Hofpost und keine zweite Meldung in derselben Woche, Mahlzeiten mit Ware vom Hoftor, Hofbuch Kundschaft und Haushaltsbuch, Grenzen, Speichern und Laden und 13 beschädigte Spielstände, dazu auf einem Hof mit Dorfleben Erinnerungen in der Bindung: Wechsel nur wegen schlechter Erinnerung mit der stärksten schlechten Erinnerung als Grund, Bleiben nur wegen guter Erinnerung, kleiner Ärger ohne Vorrang vor dem größeren Grund und alle Gründe höchstens 80 Zeichen")  # ↳ Umfang der Probe des Hoftors mit Erinnerungen.


# BP-094.20: Urteile der Jury bei der Dorfschau. Zu jeder Wertung ein Befund und ein Urteil aus TalCore/Jury.psv, fest je Hof,
# Schautag und Klasse. Kern und Schauseite sind neue Arten auf dem eigenen Lauf.
LOG.update(Jurykern="Sammlung26-Linux", Juryspiel="Sammlung26-Linux")  # ↳ Beide Arten aus dem Lauf des Pakets.
PROBE_TYPES.update(Jurykern="Kern", Juryspiel="Spiel")  # ↳ Trennt Tabelle und Wahl im Kern von der Anzeige auf der Schauseite.
EVIDENCE.update(Jurykern="262 Sätze, je Ware und erreichbarer Wertung mindestens drei Befunde und drei Urteile, jede Zeile erreichbar, Versprechen mit Medaille und Hebel nachgerechnet, "
                "Verteilung genau nach Gewicht, erste Wertung ohne Zufallszug und Buchung und gleich nach dem Laden im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Juryspiel="Einreichen in allen sieben Klassen über die Schauseite mit dem Absatz des Kerns unter der Wertung, Blättern ohne Buchung, nach dem Laden gleich, "
                "alle möglichen Absätze in drei Zeilen im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.

# BP-087.01: Nachrichten aus dem Dorf im Talboten. 304 Sätze aus TalCore/Dorfnachrichten.psv nach Ort, Jahreszeit, Spieljahr
# und Wetter, fest je Hof und Tag, in einer freien Zeile oder seit BP-087.02 an Stelle der Erntezeile. Kern und Talbote
# laufen auf dem jüngsten Lauf, der Dorfnachrichten.psv oder VillageNews.cs ändert, zuletzt mit dem Umland im zweiten bis
# fünften Jahr.
LOG.update(Dorfnachrichtenkern="Sammlung29-Linux", Dorfnachrichtenspiel="Sammlung29-Linux")  # ↳ Beide Arten aus dem jüngsten Lauf der Dorfnachrichten.
PROBE_TYPES.update(Dorfnachrichtenkern="Kern", Dorfnachrichtenspiel="Spiel")  # ↳ Trennt Tabelle und Folge im Kern von der Zeile im Talboten.
EVIDENCE.update(Dorfnachrichtenkern="360 Sätze an acht Orten, an jedem Ort neue bis ins fünfte Jahr, je Jahreszeit und Jahr mindestens 31 ohne Wetter, jede Zeile erreichbar, keine Wiederholung in einer Jahreszeit, "
                "Wetternachrichten an etwa jedem zweiten Tag mit Regen, Nebel oder Schnee, 80 Morgen im Talboten ohne verdrängte Meldung, ohne Zufallszug und Buchung und gleich nach dem Laden im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Dorfnachrichtenspiel="Nachricht des Kerns im Talboten in zwei Zeilen ohne Überlagerung, Anzeige ohne Buchung, nach dem Laden gleich, "
                "alle 360 Sätze in zwei Zeilen der Spalte im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.

# BP-087.02: Nachrichten zur Wetterlage im Talboten. 56 Sätze zu Gewitterguss, angesagtem Gewitter, Frost in der Nacht,
# Dauerregen, Hitzewelle und Trockenperiode, an etwa zwei von drei Tagen einer Lage, an Stelle der Erntezeile, wenn keine
# Zeile frei ist. Kern und Talbote laufen auf dem jüngsten Lauf, der VillageNews.cs ändert, zuletzt mit dem fünften Jahr.
LOG.update(Wetterlagekern="Sammlung29-Linux", Wetterlagespiel="Sammlung29-Linux")  # ↳ Beide Arten aus dem jüngsten Lauf der Dorfnachrichten.
PROBE_TYPES.update(Wetterlagekern="Kern", Wetterlagespiel="Spiel")  # ↳ Trennt Auswahl und Platz im Kern von der Zeile im Talboten.
EVIDENCE.update(Wetterlagekern="56 Sätze zu sechs Wetterlagen, je Lage und möglicher Jahreszeit mindestens fünf, an 67 % der Lagetage ein Satz zur Lage, "
                "nie zwei Tage nacheinander derselbe, an 80 Morgen mit Preis, Hofküche, Ernte und Wetter weicht nur die Erntezeile, echte Ernte mit Erntezeile in der Einzahl, "
                "ohne Zufallszug und Buchung im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Wetterlagespiel="Nachricht zur Frostnacht im Talboten in zwei Zeilen, mit Preis, Hofküche, Ernte und Wetter vier Meldungen ohne Erntezeile und ohne Überlagerung, "
                "Spielstand unverändert im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.

# BP-094.19: Die Talgeschichte folgt dem Hof. Kapitel 2 bis 11 rücken in festen Fenstern vor, wenn der Hof ihr Thema schon
# begonnen hat, und ihre Briefe nennen ein besonderes Jahreszeitenfest oder die beste Medaille. Katalog, Ablauf, Fenster,
# viertes und fünftes Jahr und Meisterbrief lesen die Kapitel über dieselbe Wahl, das Dorfleben mit den Festformen liefert den Bezug.
# Darum ziehen ihre Arten mit den neuen auf denselben Lauf.
LOG.update(Geschichtefolgekern="Sammlung26-Linux", Geschichtefolgespiel="Sammlung26-Linux",  # ↳ Neue Arten der Kapitelfolge.
           Geschichtekern="Sammlung26-Linux", Geschichtespiel="Sammlung26-Linux",  # ↳ Katalog, Ablauf und Fenster mit der neuen Wahl.
           Viertesjahrkern="Sammlung26-Linux", Viertesjahrspiel="Sammlung26-Linux",  # ↳ Das vierte Jahr bleibt an seiner Stelle, aus demselben Lauf.
           Fuenftesjahrkern="Sammlung26-Linux", Fuenftesjahrspiel="Sammlung26-Linux",  # ↳ Das fünfte Jahr folgt nach Kapitel 16 auf derselben Wahl.
           Meisterkern="Sammlung26-Linux", Meisterspiel="Sammlung26-Linux",  # ↳ Der Meisterbrief prüft weiter nach Kapitel 12.
           Dorflebenkern="Sammlung26-Linux", Dorflebenspiel="Sammlung26-Linux")  # ↳ Festformen und Dorfleben auf dem eingemischten Stand.
PROBE_TYPES.update(Geschichtefolgekern="Kern", Geschichtefolgespiel="Spiel")  # ↳ Trennt Wahl, Spielstand und Briefe im Kern von Übersicht, Hofpost und Blättern im Fenster.
EVIDENCE.update(Geschichtefolgekern="Zehn bewegliche Kapitel in festen Fenstern, 1610 verschiedene Folgen aus 1024 Signalmengen und 3000 wechselnden, jede vollständig, "
                "Hühnerstall bringt Kapitel 6 an Stelle 4 mit eigener Fassung, erste Dorfschau bringt Kapitel 3 an Stelle 2, Medaille und stilles Fest im nächsten Brief, "
                "Laden bytegenau und 15 abgewiesene veränderte Spielstände im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Geschichtefolgespiel="1120 Briefe mit Fassung und Bezug in höchstens sieben Zeilen, Übersicht mit Kapitel 6 an Stelle 4 nach dem Hühnerstall, "
                "Hofpostkarte mit der Stelle, Brief, Dank und Übersicht führen zur Stelle, Blättern nach Stellen, Bedienflächen ohne Überlagerung und Ansehen ohne Wirkung "
                "im Linux-Client ohne Bildausgabe")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.



# Bedienung, Paket 19: Nach dem Umgraben tritt eine Figur ohne Auftrag hinter ein kleines Beet (BP-136.07). Die Lernwegprobe
# misst das am ersten Beet, ihre Art steht darum auf diesem Lauf.
LOG.update(Erstesbeetspiel="Sammlung26-Linux")  # ↳ Lernwegprobe samt Schritt der Figur.
EVIDENCE.update(Erstesbeetspiel="Im Lernweg fährt die Kamera nach „Beete anlegen“ an das erste Beet heran, ohne Lernweg bleibt sie stehen, "
                "nach dem Umgraben steht die Figur außerhalb der Erde hinter dem Beet, im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.

# BP-087.03: Echo der Lieferungen im Talboten. 251 Sätze aus TalCore/Lieferechos.psv nach Betrieb, Ware oder Klasse,
# Jahreszeit und Spieljahr des Liefertags, am Morgen nach einer gelieferten Anfrage oder Abholung an Stelle der Nachricht
# aus dem Dorf. Kein Echo wiederholt einen Anlass. Kern und Talbote laufen auf dem Sammellauf 30 mit den Echos des
# vierten und fünften Jahres und der Kuhmilch.
LOG.update(Echokern="Sammlung30-Linux", Echospiel="Sammlung30-Linux")  # ↳ Beide Arten aus dem Sammellauf 30 mit den Echos bis ins fünfte Jahr und der Kuhmilch.
PROBE_TYPES.update(Echokern="Kern", Echospiel="Spiel")  # ↳ Trennt Tabelle, Wahl und Belege im Kern von der Zeile im Talboten.
EVIDENCE.update(Echokern="251 Sätze für vier Betriebe, neue bis ins fünfte Jahr, je gefragter Ware, Jahreszeit und Jahr mindestens acht, auch für die Kuhmilch in Café und Gasthof, jede Zeile erreichbar, kein Satz wie ein Anlass, Verteilung genau nach Gewicht, "
                "sechs Einzelabholungen der Mühle mit Echo am Morgen danach und Jahreszeit vom Liefertag, eine gelieferte Anfrage, fremde und ältere Belege ohne Echo, "
                "ohne Zufallszug und Buchung, gleich nach dem Laden im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Echospiel="Echo nach einer Einzelabholung der Mühle im Talboten in zwei Zeilen ohne Überlagerung, Anzeige ohne Buchung, nach dem Laden gleich, "
                "alle 251 Sätze mit Ort in zwei Zeilen der Spalte im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.

# Erinnerung im Plaudern (BP-058.15 mit BP-083.05). Die stärkste wirksame Erinnerung eines Haushalts ist eine eigene
# Gesprächszeile. Kern und Fenster der Freundschaft stehen auf dem Lauf dieses Pakets.
LOG.update(Freundschaftkern="Sammlung27-Linux", Freundschaftspiel="Sammlung27-Linux")  # ↳ Plaudern samt Erinnerung und das Fenster der Freundschaft aus einem Lauf.
EVIDENCE.update(Freundschaftkern="Begegnung, Plaudern, Modellwahl unter erlaubten Zeilen, Erinnerung eines Haushalts als eigene Zeile ab dem Morgen danach mit gleichen Punkten und ohne Dorfleben keine, Geschenke als Eigenverbrauch, fremder Geburtstag erst bei der Person, Eingemachtes aus einer Abneigung, Briefe je Stufe, Nachlassen und Laden im Linux-Kern")  # ↳ Ergänzt die Erinnerung im Gespräch.

# BP-012.03 und BP-012.04: Nachbardörfer und Kleinstadt auf der Landkarte mit dem Wunsch der Woche. Zwölf Dorfarten und eine
# Kleinstadt fest je Startwert, Handelsgang mit bis zu drei Waren, die bis zur Rückkehr gebunden bleiben, Buchung über den
# gemeinsamen Verkaufsweg ohne Talmarkt, ein Viertel mehr für die gewünschte Menge einer Woche. Die Pakete ändern Zeichen,
# Zeiger und Auswahl der Landkarte, die Meldung nach dem Erkunden, das Schild am Hofrand, die Hilfe zur Landkarte und die
# Erfahrung im Handel. Darum stehen Landkarte, Fundstellen, Umland, Fensterhilfe und Fertigkeiten auf demselben Lauf.
LOG.update(Nachbardorfkern="Sammlung27-Linux", Nachbardorfspiel="Sammlung27-Linux", Dorfwunschkern="Sammlung27-Linux",  # ↳ Ein Lauf für Dörfer und Wünsche,
           Dorfwunschspiel="Sammlung27-Linux", Landkartekern="Sammlung27-Linux", Landkartespiel="Sammlung27-Linux",  # ↳ für die Landkarte,
           Fundstellenspiel="Sammlung27-Linux", Umlandkern="Sammlung27-Linux", Umlandspiel="Sammlung27-Linux",  # ↳ die Fundstellen und das Umland,
           Fensterhilfekern="Sammlung27-Linux", Fensterhilfespiel="Sammlung27-Linux", Fertigkeitskern="Sammlung27-Linux")  # ↳ die Hilfe und die Erfahrung im Handel.
PROBE_TYPES.update(Nachbardorfkern="Kern", Nachbardorfspiel="Spiel", Dorfwunschkern="Kern", Dorfwunschspiel="Spiel")  # ↳ Trennt Erzeugung, Handel, Spielstand und Preisschutz von den Bedienproben.
EVIDENCE.update(Nachbardorfkern="Zwölf Dorfarten mit je drei Geschichten, 22 Läden und zehn Warengruppen, Dörfer und genau eine Kleinstadt fest je Startwert in fünf Gegenden mit Abständen und Reichweite, Gang mit Speichern unterwegs, gebundener Ware und Erlös erst nach der Rückkehr ohne Talmarkt, Beleg, Tagebuch und Erfahrung, Nachwirkung über vier Tage, ein Gang je Ort und Tag, Abbruch gibt frei, Kleinstadt mit langem Weg, Aufträge unterwegs abgewiesen, elf manipulierte Spielstände, Preisschutz mit Vorschau ohne Wirkung und genauem Erlös im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Nachbardorfspiel="Texte aller Orte aus 30 Gegenden, Kleinstadt als Gerücht im Nebel, Dorf erst als Dächer und nach dem Gang entdeckt, Dorfansicht mit Läden und Leuten am Zeiger, Waren auf zwei Seiten, Plus mit Traglast aus dem Kern, Minus und Mengenzahl, Losgehen mit Speichern unterwegs und genauem Erlös, danach bis morgen gesperrt, Hofsuche und Bedienflächen ohne Überlagerung im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.
EVIDENCE.update(Dorfwunschkern="Vier Anlässe je Warengruppe, Wünsche fest je Startwert, Ort und Woche über ein Jahr in drei Gegenden mit Anteil, Menge, Person und Anlass, ein Stück zu wenig ohne Aufschlag, die volle Menge mit einem Viertel mehr, mehr Stück nur mit der gewünschten Menge im Aufschlag, Speichern unterwegs, Geld wie angekündigt, Woche im Buch, Dank im Tagebuch, kein zweiter Aufschlag in derselben Woche, falsche Wochen im Spielstand abgelehnt, im Preisschutz Vorschauen ohne Wirkung und derselbe Gang nach Laden gleich",  # ↳ Kernprobe und Preisschutz.
                Dorfwunschspiel="Wunschtexte aller Orte aus 30 Gegenden über ein Jahr, Hinweis auf der Karte, Person und Anlass am Zeiger, Auswahl ein Stück unter und genau auf der gewünschten Menge, Gang über Losgehen mit genauem Erlös samt Aufschlag, Dank im Tagebuch, danach erfüllt ohne Hinweis und Bedienflächen ohne Überlagerung")  # ↳ Bedienprobe.

# Spiellogik beim Durchspielen, Paket 8: Ein Kauf hält die Steuern des Abends frei, „Heute am Hof“ und Ruhefenster rechnen die
# Kreditrate vor den Steuern (BP-071.10, BP-091.01, BP-131.01, BP-136.10).
LOG.update(Steuerkern="Sammlung27-Linux", Steuerspiel="Sammlung27-Linux")  # ↳ Rate und Steuern des Abends in Kern und Client aus einem Lauf.
EVIDENCE.update(Steuerkern="Tarif 2026, Bescheid mit Freibetrag, Vortrag und Schätzung, drei Steuerjahre mit Zahlungen und Zuschlägen, manipulierte Spielstände und gespielter Hof über zwei Jahre, Steuern in der Kassenprognose, Steuern in Heute am Hof, Steuern des Abends vor einem Kauf, Rate vor den Steuern in Heute am Hof und im Ruhefenster im Linux-Kern")  # ↳ Ergänzt den Nachweis aus Spiellogik8-Linux.
EVIDENCE.update(Steuerspiel="Hofkasse → Kassenstand → Steuern, Hofsuche, Erklärung, Bescheid, Kassenstand und Ergebnisrechnung, Prognose mit Steuern, Heute am Hof führt zu den Steuern, Kostenhinweis, Nachtvorschau und Ruhefenster mit den Steuern des Abends im Linux-Client ohne Bildausgabe")  # ↳ Ergänzt den Nachweis aus Spiellogik8-Linux.

# Spiellogik beim Durchspielen, Paket 9: Die Hofübergabe nennt Weidetiere, Bienenvölker und die Steuern beim Finanzamt
# (BP-072.04, BP-071.10, BP-052.01, BP-052.02).
LOG.update(Hofuebergabekern="Sammlung27-Linux", Hofuebergabespiel="Sammlung27-Linux")  # ↳ Tiere und Steuern in der Hofübergabe in Kern und Client aus einem Lauf.
EVIDENCE.update(Hofuebergabekern="Sperren ohne Wirkung, bytegleiche Vorschau, Bestätigung mit Übergabebilanz und Chronik, elf manipulierte Spielstände und ausgebauter Hof mit Zwilling, Weidetiere, Bienenvölker und Steuern in der Gegenüberstellung")  # ↳ Ergänzt den Nachweis aus Spiellogik9-Linux.
EVIDENCE.update(Hofuebergabespiel="Hofkasse → Kassenstand → Hofübergabe und Hofsuche mit Sperren, Abbruch, Laden vor der Bestätigung, Bestätigung, Chronik und langem Namen ohne Kürzung, volle Gegenüberstellung mit Steuern und Tieren ohne Kürzung")  # ↳ Ergänzt den Nachweis aus Spiellogik9-Linux.

# Spiellogik beim Durchspielen, Paket 10: Futter, Heu, Gläser, Dochte, Lab, Kultur und Späne gehen in die Kosten von Honig, Kerzen,
# Wolle, Milch, Garn, Käse, Joghurt und Räucherfisch (BP-071.01, BP-052.01, BP-052.02, BP-052.04, BP-054.01, BP-047.13).
LOG.update(Weidekern="Sammlung27-Linux", Betriebkern="Sammlung27-Linux", Raeucherkammerkern="Sammlung27-Linux")  # ↳ Kosten von Bienenstand, Offenstall und Räucherkammer in der Betriebsrechnung aus einem Lauf.
EVIDENCE.update(Weidekern="Offenstall, Kauf bei Ankunft, Weide vor Heu, Heuboden mit Haltbarkeit, Tränke, Gießkanne beim Personal mit Altstand, Tränke vor den Beeten mit Personal, Feuchteregel, Zuteilung und Stallgang als Einzelbesuch, Wohlbefinden, Schur, Melken, Garn, Frischkäse, Misthaufen, Kompost, Erfahrung, Hunger, Gewichte auf 10 g und 100 g abgerundet, manipulierte Spielstände und Preisschutz, Morgenrunde, Ideen und Flächengießen lassen das Tränkenwasser, Heu als Vorrat der Betriebsrechnung und aussortierter Ballen mit Buchwert unter Verderb im Linux-Kern")  # ↳ Ergänzt den Nachweis aus Spiellogik10-Linux.
EVIDENCE.update(Betriebkern="Betriebsrechnung mit Kosten von Bienenstand, Offenstall und Räucherkammer in Honig, Kerzen, Wolle, Milch, Garn, Käse, Joghurt und Räucherfisch im Linux-Kern")  # ↳ Nennt den Nachweis aus Spiellogik10-Linux vollständig.
EVIDENCE.update(Raeucherkammerkern="Bau neben dem Baumenü, sechs Sperren in Vorschau und Auftrag, Karpfen vom Dorfsee mit Späne erst an der Kammer, Kosten von Fang und Spänen auf dem Räucherfisch, Schleie, Forelle und Barsch über das Weltmenü, Verkauf aller vier Waren, Fristen über zehn Nächte, zehn manipulierte Spielstände, Abbau erst nach dem Gang, Zeit und Geld bis zum Cent, Hofrat, Hofausbau, Wegweiser, Altstand, Testnachweis der fünf Karten und Preisschutz im Linux-Kern")  # ↳ Berichtigt den Nachweis aus Spiellogik10-Linux.

# Spiellogik beim Durchspielen, Paket 11: Betriebsregeln, die selbst handeln, lassen Löhne, Kühlstrom, Police, Rate und Steuern
# des Abends in der Kasse, sonst wird der Auftrag ein Vorschlag (BP-079.01, BP-071.10).
LOG.update(Regelkern="Sammlung27-Linux")  # ↳ Betriebsregeln mit dem Geld des Abends aus einem Lauf.
EVIDENCE.update(Regelkern="Betriebsregeln, die das Geld des Abends in der Kasse lassen, im Linux-Kern")  # ↳ Nennt den Nachweis aus Spiellogik11-Linux vollständig.

# Spiellogik beim Durchspielen, Paket 12: „Heute am Hof“ und Kreditwarnung rechnen Löhne, Kühlstrom und Police des Abends
# vor Rate und Steuern ein wie das Ruhefenster (BP-071.10, BP-136.10).
LOG.update(Steuerkern="Sammlung27-Linux")  # ↳ Geld des Abends vor Rate und Steuern aus einem Lauf.
EVIDENCE.update(Steuerkern="Tarif 2026, Bescheid mit Freibetrag, Vortrag und Schätzung, drei Steuerjahre mit Zahlungen und Zuschlägen, manipulierte Spielstände und gespielter Hof über zwei Jahre, Steuern in der Kassenprognose, Steuern in Heute am Hof, Steuern des Abends vor einem Kauf, Rate vor den Steuern in Heute am Hof und im Ruhefenster, Löhne, Kühlstrom und Police des Abends vor Rate und Steuern in Heute am Hof und in der Kreditwarnung im Linux-Kern")  # ↳ Ergänzt den Nachweis aus Spiellogik12-Linux.

# Spiellogik beim Durchspielen, Paket 13: Hofkasse, „Heute am Hof“, Kreditwarnung, Ruhefenster, Betriebsregeln, Kostenhinweis,
# Hofrat und Nachtvorschau rechnen Löhne, Kühlstrom, Vertragsstrafe und Police des Abends gleich (BP-071.10, BP-131.01, BP-079.01, BP-072.01).
LOG.update(Steuerkern="Sammlung27-Linux", Steuerspiel="Sammlung27-Linux", Regelkern="Sammlung27-Linux")  # ↳ Vertragsstrafe und Löhne im Geld des Abends aus einem Lauf.
EVIDENCE.update(Steuerkern="Tarif 2026, Bescheid mit Freibetrag, Vortrag und Schätzung, drei Steuerjahre mit Zahlungen und Zuschlägen, manipulierte Spielstände und gespielter Hof über zwei Jahre, Steuern in der Kassenprognose, Steuern in Heute am Hof, Steuern des Abends vor einem Kauf, Rate vor den Steuern in Heute am Hof und im Ruhefenster, Löhne, Kühlstrom und Police des Abends vor Rate und Steuern in Heute am Hof und in der Kreditwarnung, Vertragsstrafe vor der Rate, offene Löhne im Kostenhinweis, Hofrat und Nachtvorschau im Linux-Kern")  # ↳ Ergänzt den Nachweis aus Spiellogik13-Linux.
EVIDENCE.update(Steuerspiel="Hofkasse → Kassenstand → Steuern, Hofsuche, Erklärung, Bescheid, Kassenstand und Ergebnisrechnung, Prognose mit Steuern, Heute am Hof führt zu den Steuern, Kostenhinweis, Nachtvorschau und Ruhefenster mit den Steuern des Abends, Kassenkopf und Kassenstand mit Lohn, Kostenhinweis zuerst vor dem Lohn im Linux-Client ohne Bildausgabe")  # ↳ Ergänzt den Nachweis aus Spiellogik13-Linux.
EVIDENCE.update(Regelkern="Betriebsregeln, die das Geld des Abends samt Vertragsstrafe in der Kasse lassen, im Linux-Kern")  # ↳ Nennt den Nachweis aus Spiellogik13-Linux vollständig.

# Spiellogik beim Durchspielen, Paket 14: Marktmeldungen der Börse und Anlässe der Spielleitung passen zu Waren in Einzahl und
# Mehrzahl, der Preis folgt aus Kurs, Liefermenge und Knappheit genau einmal (BP-066.11, BP-088.03).
LOG.update(Boersekern="Sammlung27-Linux", Spielleitungkern="Sammlung27-Linux", Spielleitungspiel="Sammlung27-Linux")  # ↳ Börse und Spielleitung aus einem Lauf.
EVIDENCE.update(Boersekern="Vier Höfe über 120 Tage mit Kurs, Wochenmarkt, Band, Meldungen im Wortlaut für Waren in Einzahl und Mehrzahl, Preis aus Kurs, Liefermenge und Knappheit, Modellwahl samt Rückfall, Anhalten, Laden und 30 beschädigten Spielständen")  # ↳ Nennt den Nachweis aus Spiellogik14-Linux vollständig.
EVIDENCE.update(Spielleitungkern="120 Tage mit Bloom Dynamics täglich automatisch, Termine mit Abstand zu Festen, Anlässe für Waren in Einzahl und Mehrzahl, tiefer Kurs, Vorrat und Überangebot als Anlass, Modellwahl samt Rückfall, Rückgabe an den Dorfrat, Laden und beschädigte Spielstände")  # ↳ Nennt den Nachweis aus Spiellogik14-Linux vollständig.
EVIDENCE.update(Spielleitungspiel="Fußzeile im Dorfkalender, Anlass am Termintag im neuen Wortlaut, Rückgabe an den Dorfrat, Breiten aller Texte und Bedienregeln")  # ↳ Nennt den Nachweis aus Spiellogik14-Linux vollständig.

# Spiellogik beim Durchspielen, Paket 15: Die Tageskarte am Talbach liegt wie am Dorfsee auf dem Fang, zwei Gründe im Fachmarkt
# passen zu Werkzeugnamen in der Mehrzahl (BP-093.01, BP-071.01, BP-065.23).
LOG.update(Umlandkern="Sammlung27-Linux", Rueckgabekern="Sammlung27-Linux", Sortimentkern="Sammlung27-Linux", Betriebkern="Sammlung27-Linux")  # ↳ Umland, Betriebsrechnung, Rückgabe und Werkzeugkauf aus einem Lauf.
EVIDENCE.update(Umlandkern="Katalog mit zehn Waren, Wanderweg, Talwald, Talbach und Talhang mit Speichern unterwegs, Tageskarte im Haushaltsbuch und als Kosten auf dem Fang, Wintertag ohne Fang, Verkauf am Dorfmarkt, vier Jahreszeiten an Wald und Hang, Sperren, Altstand, Preisschutz mit drei Orten und Gegenproben im Linux-Kern")  # ↳ Nennt den Nachweis aus Spiellogik15-Linux vollständig.
EVIDENCE.update(Rueckgabekern="Erstattung und Bestand im Linux-Kernlauf, Werkzeuge mit Grund vom Umtausch ausgeschlossen")  # ↳ Nennt den Nachweis aus Spiellogik15-Linux vollständig.
EVIDENCE.update(Sortimentkern="Kataloge, Werkzeuge, Regalorte und Tagesabschluss, Doppelkauf eines Werkzeugs mit Grund im Linux-Kern")  # ↳ Nennt den Nachweis aus Spiellogik15-Linux vollständig.

# Spiellogik beim Durchspielen, Paket 16: Spätfrostkette, Hofchronik, Baumschnitt und Pflücken sprechen von jedem Obstbaum, Stufen,
# die alles versprechen, verlangen alles (BP-032.17, BP-094.01, BP-034.01, BP-034.03).
# Der Blütenfrost an Apfel und Aprikose belegt 034.03 seither über einen Verweis von obstfrost31 auf frostbluete31, weil beide
# Arten jetzt auf denselben Lauf zeigen und eine OK-Zeile nur einen Nachweis trägt.
LOG.update(Chronikkern="Sammlung27-Linux", Kettenkern="Sammlung27-Linux", Obstkern="Sammlung27-Linux")  # ↳ Spätfrost, Hofchronik und Obstschnitt aus einem Lauf.
EVIDENCE.update(Chronikkern="Hofchronik und Dorfschau im vollständigen Linux-Kernlauf, Hofausbau mit Bienenstand und Offenstall, jeder planbare Bau in der Wertung, Stufen, die alles versprechen, verlangen alles, Streuobst ohne einzelne Obstart")  # ↳ Ergänzt den Nachweis aus Spiellogik16-Linux.
EVIDENCE.update(Kettenkern="Vollständiger Linux-Kernlauf mit allen Wirkungsketten, Blütenfrost mit Zahl und Fruchtwort jeder Obstart und Rat nach Sorte")  # ↳ Nennt den Nachweis aus Spiellogik16-Linux vollständig.
EVIDENCE.update(Obstkern="Obstbäume im Linux-Kern, Schnitt am Kirschbaum mit Meldung nach der Frucht und Gründen für jeden Obstbaum")  # ↳ Nennt den Nachweis aus Spiellogik16-Linux vollständig.

# Laub behält im Morgenlicht sein Grün (BP-103.06): Probe der Farbabstimmung aus der Grafikprüfung im Sammellauf 28.
LOG.update(Laubgruen="Sammlung28-Linux")  # ↳ Die Laubprobe steht auf diesem Lauf.
PROBE_TYPES.update(Laubgruen="Spiel")  # ↳ Sie läuft im Client zu Beginn der Grafikprobe.
EVIDENCE.update(Laubgruen="Blauanteil sonnigen Grüns nach der Farbabstimmung, Lage im Shader, Gelb, Grau, Heu, Nacht und Wolken im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Laubprobe.

# BP-105.06: Zeilen ab 16 Punkten schrumpfen in Fenstern nicht auf 13, Regel „Kleinstschrift“.
LOG.update(Lesbarspiel="Sammlung28-Linux")  # ↳ Bindet die Lesbarkeitsprobe an den Lauf mit den Hinweisen im Kamerafenster.
EVIDENCE.update(Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, Kurzfassung am Satzende und vor dem Trenner, Namensliste mit gezähltem Rest, Packungsangabe in Gramm und Millilitern, Bodenreserve auch unter Glas und bei Regen mit Wert, letzte Zeile eines Absatzes ohne einzelnes Wort, Kopfleiste und lange Meldungen in gleichbleibender Größe, lange Titel im Inspektor in zwei Zeilen, Zeilen in Fenstern ohne Kleinstschrift, im Linux-Client ohne Bildausgabe")  # ↳ Nennt die Zeilen in Fenstern ohne Kleinstschrift.

# BP-105.05 und BP-105.06: Landkarte mit Hilfestreifen, Mischkultur als Seitenfenster, Einheiten in Versalzeilen.
LOG.update(Lesbarspiel="Sammlung28-Linux", Landkartespiel="Sammlung28-Linux", Mischspiel="Sammlung28-Linux")  # ↳ Bindet die drei Spielproben an den Sammellauf 28 mit Paket 12, die Mischkultur aus seiner Gartenprobe.
EVIDENCE.update(Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, Kurzfassung am Satzende und vor dem Trenner, Namensliste mit gezähltem Rest, Packungsangabe in Gramm und Millilitern, Bodenreserve auch unter Glas und bei Regen mit Wert, letzte Zeile eines Absatzes ohne einzelnes Wort, Kopfleiste und lange Meldungen in gleichbleibender Größe, lange Titel im Inspektor in zwei Zeilen, Zeilen in Fenstern ohne Kleinstschrift, Einheiten in Versalzeilen, im Linux-Client ohne Bildausgabe",  # ↳ Versalzeilen in der Lesbarkeitsprobe.
                Landkartespiel="Kartenmenü, Hofsuche und Umland ins Fenster, Vorschlag am Nebelrand, Zoom über sechs Stufen und Mausrad, Verschieben und Hof, Wege zu Hof, Talwald und Dorf, Nebel gesperrt, Start im Fenster, Schild am Ausgang, Figur unterwegs, Laden unterwegs, Funde zurück, Texte je Jahreszeit, Hilfestreifen unter der Karte und Bedienflächen ohne Überlagerung im Linux-Client ohne Bildausgabe",  # ↳ Hilfestreifen unter der Landkarte.
                Mischspiel="Kreis in zwei Halbkreise teilen, Flächen, ein Außenrand, Radieschen und Schnittlauch, laden, getrennt räumen und vereinen, Mischkultur als Seitenfenster mit Kopfleiste und Vorschau genau auf dem Beet in Grundgröße, vergrößert und links angedockt im Linux-Client ohne Bildausgabe")  # ↳ Mischkultur als Seitenfenster.

# BP-105.05: Seitenfenster melden Umrisse auf dem Boden an, Regel „Weltmarke im Fenster“, zuerst die Teilfläche im Saatplan. Hinweisband neben links angedocktem Fenster.
PROBE_TYPES.update(Saatflaechenspiel="Spiel")  # ↳ Ordnet die geprüfte Ebene zu.
LOG.update(Saatflaechenspiel="Sammlung28-Linux")  # ↳ Bindet die Probe an den Sammellauf 28 mit Paket 13.
EVIDENCE.update(Saatflaechenspiel="Teilfläche im Saatplan eines geteilten Beets in Grundgröße, vergrößert und links angedockt genau auf dem Beet, Regel „Weltmarke im Fenster“ ohne Befund, links angedockt Hinweisband und Navigation ohne Überlagerung im Linux-Client ohne Bildausgabe")  # ↳ Beschreibt den Nachweis.

# BP-021.28, BP-021.36 und BP-021.37: Einrichten des Eigenheims als Stufe 2 des Hausbaus. Möbelkatalog mit Suche, Filtern und Farbvarianten,
# Aufstellen mit Bedienseite, Drehen, Umsetzen, Umfärben, Benennen, Hingehen, Möbellager und Rückkauf. Gebucht wird über den Voranschlag des Hausbaus.
LOG.update(Einrichtungskern="Sammlung29-Linux", Einrichtungsspiel="Sammlung31-Linux")  # ↳ Kernprobe aus dem Sammellauf 29, Spielprobe mit dem Abstand der Handgriffe im Möbellager aus dem Sammellauf 31.
PROBE_TYPES.update(Einrichtungskern="Kern", Einrichtungsspiel="Spiel")  # ↳ Trennt Katalog, Regeln, Kosten, Wegnetz und Spielstand von der Bedienprobe.
EVIDENCE.update(Einrichtungskern="Katalog mit 143 Stücken in zehn Gruppen und 1052 Varianten, Suche auch ohne Umlaut, Filter und Preisfolge, Regeln für Wand, Wasser, Abzug, Türplätze, Ablage, Wand-, Fenster- und Deckenstücke, zur Wand gedrehte Werkbank nicht erreichbar und nach dem Drehen erreichbar, von zwei gleichen nur eine umbenannt, Kauf und Umfärben zum Katalogpreis, Möbel als eigene Anlage am Haus, Umstellen und Einlagern kostenlos, Möbellager im Spielstand, Aufstellen in einem anderen Raum, Rückkauf zum halben Preis mit anteiligem Anlagenabgang und volle Kasse gesperrt, Abbau mit Rückkauf aller Möbel, Möbelzellen im Wegnetz, Hingehen zur richtigen Werkbank, ungültige Einträge und Spielstände abgelehnt, Preisschutz auf drei Höfen im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Einrichtungsspiel="Reiter Einrichten am Eigenheim auch bei 120 % Schrift, Katalog mit Seiten, Preisfolge, Raum- und Zweckfilter, Spüle gesucht, ohne Wand abgelehnt, in Salbei aufgestellt, gebucht und nach dem Laden gleich, zwei Werkbänke mit Drehen, Namen und Hingehen, Dach über der Figur abgehoben, Umsetzen, Umfärben, Einlagern mit Entf, Name mit der Eingabetaste und Strg + Z, Wandbild mit Umschalt, Rechtsklick und Esc, Hobelplatz eingelagert, in der Lagerliste gefunden, in der Küche aufgestellt und verkauft, Hofsuche nach Einrichten und Möbellager, F1 und 143 Modelle in ihrer Standfläche im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.

# Bedienung, Paket 21: Gamepad mit Pinselbreite am Steuerkreuz, Wiederholen mit dem rechten Stick und Rücknahme mit X
# auch im Mähpinsel (BP-100.08). Die Gamepadprobe prüft das im Beetwerkzeug, im Feinraster, im Meterpinsel und im
# Mähpinsel, die Belegart steht darum auf diesem Lauf.
LOG.update(Egopad="Sammlung29-Linux")  # ↳ Gamepadprobe samt Breite, Wiederholen und Mähpinsel aus einem Lauf.
EVIDENCE.update(Egopad="Hofansicht: linker Stick schiebt wie W und halber Ausschlag halb so weit, rechter Stick dreht und neigt steiler, RT und LT zoomen, Spielstand unverändert, Fadenkreuz nach dem Stick, X öffnet die Handgriffe am Wohnhaus, A wirkt wie ein Linksklick, ohne Fadenkreuz wählt A die Leiste, Y wechselt die Ansicht, Zurück führt zum Hof, Stick-Tempo im Fensterprofil und Gamepadseite mit zwölf Zeilen. Ego-Ansicht: Totzone, Gehen, Drehen und Neigen samt Neigen umkehren, A und X am Fadenkreuz, B schließt das Menü, Fadenkreuz ohne Mausblick und die Maus nimmt es weg. Werkzeuge: Start und Steuerkreuz bis „Beete“, Fadenkreuz neben dem Fenster, Steuerkreuz hoch und runter wählen die Breite der Spitze von Vorgabe zu Vorgabe, auch von einem Zwischenwert, im Feinraster und im Meterpinsel, gehaltenes A malt mit bewegter Kamera ein Beet, RB legt es an, X nimmt einen weiteren Strich zurück, der gedrückte rechte Stick stellt ihn wieder her, Beetfenster und untere Leiste nennen die Knöpfe ohne Regelbefund, B verwirft einen neuen Entwurf und der rechte Stick holt ihn zurück, Fadenkreuz auch neben Saatgut, Gießen und Bauen, neben dem Saatgut wählt das Steuerkreuz die Leiste, LB dreht den Bauentwurf. Mähpinsel: Steuerkreuz bis zur größten Spitze, X nimmt nur den letzten Strich zurück, der rechte Stick stellt ihn wieder her, B verwirft den Entwurf. Neben dem Talboten wählt A die Schaltflächen, im Linux-Client ohne Gamepad und Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# Geschichten nach der Haltung (BP-058.19 mit BP-083.05). Je Person drei Kapitel mit Fassungen für zufriedene und
# skeptische Haushalte. Kern und Fenster der Geschichten stehen auf dem Sammellauf 29.
LOG.update(Dorfgeschichtenkern="Sammlung29-Linux", Dorfgeschichtenspiel="Sammlung29-Linux")  # ↳ Tabelle, Haltung und Seite Geschichte aus einem Lauf.
EVIDENCE.update(Dorfgeschichtenkern="Vier Personen mit je 15 Kapiteln in 161 Fassungen und 46 Bitten, Kapitel ab ihrer Stufe mit drei Tagen und ab Kapitel 11 mit einer Woche Abstand, Tomaten und Verkauf ändern die Kapitel 3 und 5, 16 Bedingungen aus dem Spielstand, 24 Fassungen nach der Haltung nur vor der Grundfassung, zufrieden, skeptisch und neutral erzählen das erste Kapitel verschieden ab dem Morgen danach, ohne Dorfleben die Grundfassung, Kapitel auch bei einer anderen Zeile des Modells, nichts gebucht, falsche Zeilen und Speicherteile abgewiesen, 60 Kapitel auf einem Hof ohne Entscheidungen",  # ↳ Kernprobe mit Haltung.
                Dorfgeschichtenspiel="Alle Titel, Bitten und Ankündigungen in einer Zeile, alle 161 Kapiteltexte in drei Zeilen, Umschalter Geschichte mit Marke bei fälligem Kapitel, Plaudern öffnet die Seite, Bitte Tomaten schenken offen und nach dem Geschenk erfüllt, Blättern ohne Änderung am Hof, Wechsel der Person bei offener Seite, Flächen ohne Überlagerung")  # ↳ Clientprobe mit den neuen Texten.

# Spiellogik beim Durchspielen, Paket 17: Markttipp, Schwerpunkt, Arbeitsvorrang, Glas und Nachbarbetrieb in passender Zahl und
# passendem Fall (BP-058.15, BP-094.05, BP-024.07, BP-034.04, BP-086.02).
LOG.update(Chronikkern="Sammlung30-Linux", Freundschaftkern="Sammlung30-Linux", Konkurrenzkern="Sammlung30-Linux", Personalkern="Sammlung30-Linux", Baumobstkern="Sammlung30-Linux")  # ↳ Freundschaft, Hofchronik, Personal, Baumobst in der Hofküche und Nachbarhöfe am Markt aus einem Lauf.
EVIDENCE.update(Chronikkern="Hofchronik und Dorfschau im vollständigen Linux-Kernlauf, Hofausbau mit Bienenstand und Offenstall, jeder planbare Bau in der Wertung, Stufen, die alles versprechen, verlangen alles, Streuobst ohne einzelne Obstart, Schwerpunkt ohne Lauf mit „Für Wurzeln und Knollen läuft kein Schwerpunkt.“")  # ↳ Ergänzt den Nachweis aus Spiellogik17-Linux.
EVIDENCE.update(Freundschaftkern="Begegnung, Plaudern, Modellwahl unter erlaubten Zeilen, Erinnerung eines Haushalts als eigene Zeile ab dem Morgen danach mit gleichen Punkten und ohne Dorfleben keine, Geschenke als Eigenverbrauch, fremder Geburtstag erst bei der Person, Eingemachtes aus einer Abneigung, Briefe je Stufe, Nachlassen und Laden, Tipp vom Wochenmarkt ohne Verb für Möhre und Heidelbeeren im Linux-Kern")  # ↳ Ergänzt den Nachweis aus Spiellogik17-Linux.
EVIDENCE.update(Konkurrenzkern="Drei Welten über 120 Tage mit Zwilling ohne Nachbarhöfe, Saatgut aus eigener Kasse, Lieferungen ins Marktangebot, Ausweichen, Lagern, Schalter, Bloom World und beschädigte Kassen, leere Kasse mit „Gärtnerei Sonnenhang · kein Geld für das Saatgut.“")  # ↳ Ergänzt den Nachweis aus Spiellogik17-Linux.
EVIDENCE.update(Personalkern="Personal im vollständigen Linux-Kernlauf, gleiche Stufe eines Bereichs mit „Der Bereich Tiere hat bereits die Stufe Normal.“")  # ↳ Nennt den Nachweis aus Paket 17 vollständig.
EVIDENCE.update(Baumobstkern="Baumobst in der Hofküche im Linux-Kern mit „Ein Glas … wird abgeholt.“ für jedes Rezept aus eigener Baumfrucht")  # ↳ Nennt den Nachweis aus Paket 17 vollständig.

# Spiellogik beim Durchspielen, Paket 18: eigenes Hilfethema für die Seite Steuern der Hofkasse mit Weg, Folgen nach dem
# Steuerbuch und Eintrag unter „Möglichkeiten am Hof“ (BP-071.10, BP-136.01). Beide Pakete stehen auf dem Sammellauf 30.
LOG.update(Steuerkern="Sammlung30-Linux", Steuerspiel="Sammlung30-Linux", Hilfezielspiel="Sammlung30-Linux", Chronikkern="Sammlung30-Linux", Freundschaftkern="Sammlung30-Linux", Konkurrenzkern="Sammlung30-Linux", Personalkern="Sammlung30-Linux", Baumobstkern="Sammlung30-Linux")  # ↳ Steuern, Hilfeziele und die Arten aus Paket 17 aus einem Lauf auf main mit Paket 17.
EVIDENCE.update(Steuerkern="Tarif 2026, Bescheid mit Freibetrag, Vortrag und Schätzung, drei Steuerjahre mit Zahlungen und Zuschlägen, manipulierte Spielstände und gespielter Hof über zwei Jahre, Steuern in der Kassenprognose, Steuern in Heute am Hof, Steuern des Abends vor einem Kauf, Rate vor den Steuern in Heute am Hof und im Ruhefenster, Löhne, Kühlstrom und Police des Abends vor Rate und Steuern in Heute am Hof und in der Kreditwarnung, Vertragsstrafe vor der Rate, offene Löhne im Kostenhinweis, Hofrat und Nachtvorschau, Hilfethema mit Weg in die Hofkasse, Folgen nach dem Steuerbuch und Eintrag unter Möglichkeiten am Hof im Linux-Kern")  # ↳ Ergänzt den Nachweis aus Spiellogik18-Linux.
EVIDENCE.update(Steuerspiel="Hofkasse → Kassenstand → Steuern, Hofsuche, Erklärung, Bescheid, Kassenstand und Ergebnisrechnung, Prognose mit Steuern, Heute am Hof führt zu den Steuern, Kostenhinweis, Nachtvorschau und Ruhefenster mit den Steuern des Abends, Kassenkopf und Kassenstand mit Lohn, Kostenhinweis zuerst vor dem Lohn, F1 und Kurzhilfe auf der Seite Steuern, im Kassenstand die Hofkasse im Linux-Client ohne Bildausgabe")  # ↳ Ergänzt den Nachweis aus Spiellogik18-Linux.
EVIDENCE.update(Hilfezielspiel="Alle Einstiege der Hilfe mit Sperrgrund, F1, Querverweis, Voriges Thema und Esc in 42 Fenstern ohne Änderung an Auswahl, Seite, Filter, Kamera und Hof, der Sprung in Pflanzenbuch, Hofatlas, Grundstücke, Beetwerkzeug, Bauplanung, Zonen und Saatplan schließt dort nur die Hilfe, in achtzehn offenen Fenstern und Werkzeugen samt Wasserbuch nennt die Kurzhilfe den Schritt dort statt des Wegs, unter Möglichkeiten am Hof, in der Objekthilfe eines leeren Beets und am Schlauchwagen den Weg, im Linux-Client ohne Bildausgabe")  # ↳ Berichtigt den Nachweis aus Spiellogik18-Linux.

# BP-051.03: Tierrassen aus rasse.json. Vorwerkhuhn, Sundheimer, Bielefelder Kennhuhn und Westfälischer Totleger im Hühnerstall,
# Merinolandschaf, Rhönschaf, Graue Gehörnte Heidschnucke, Thüringer Waldziege, Bunte Deutsche Edelziege und Rotes Höhenvieh im
# Offenstall, Seite „Rassen“ in beiden Ställen mit Reitern für Schafe, Ziegen und Rinder und der Weg aus dem Hofatlas. Paket 3 bringt
# das Hausrind mit Weidetränke und Kuhmilch. Hühnerstall, Brutnest, Offenstall, Fertigkeiten, Anfragen und Ressourcenregister ändern
# sich mit, darum ziehen ihre Nachweise auf den Sammellauf 30.
LOG.update(Rassenkern="Sammlung30-Linux", Rassenspiel="Sammlung30-Linux")  # ↳ Kern, Preisschutz und Bedienung der Rassen aus einem Lauf.
LOG.update(Stallkern="Sammlung30-Linux", Stallspiel="Sammlung30-Linux", Weidekern="Sammlung30-Linux", Weidespiel="Sammlung30-Linux")  # ↳ Ställe mit Rassen und Rindern im selben Lauf.
LOG.update(Ressourcenkern="Sammlung30-Linux", Ressourcenliste="Sammlung30-Linux", Ressourcenwege="Sammlung30-Linux")  # ↳ Das Register zählt alle zehn Rassen als vollständig integriert.
LOG.update(Fertigkeitskern="Sammlung30-Linux")  # ↳ Weidetränke im Katalog der Tierhaltung. Die Anlässe der Kuhmilch belegt die Art Anlasskern im Block der Anlässe.
PROBE_TYPES.update(Rassenkern="Kern", Rassenspiel="Spiel")  # ↳ Trennt Profile, Kauf, Nachzucht und Gegenproben im Kern von der Seite „Rassen“ im Stall.
EVIDENCE.update(Rassenkern="Profile aus rasse.json, Kauf zum Preis der Rasse, Futter nach Gewicht, Legetakt, Ruhe, Härte und Nässe, reinrassige Küken auch aus dem Brutnest, "
                "Wolle der Schafrassen mit Schur, Wintermilch von Waldziege und Edelziege, Tränke für vier Tiere, Weidetränke mit Ventil am Brunnen, "
                "Hausrind und Rotes Höhenvieh auf je zwei Plätzen, Melken von Ziegen- und Kuhmilch, alte Spielstände ohne neue Felder, "
                "verfälschte Rassen und Preisschutz für alle Tierkäufe und die Weidetränke im Linux-Kern",  # ↳ Umfang der Kernproben.
                Rassenspiel="Seite Rassen in Hühnerstall und Offenstall mit Vergleich in fünf Zeilen, Reitern Schafe, Ziegen und Rinder, Steckbrief und Kauf, "
                "Rasse auf der Seite Hühner, Weidetränke und Rind über die Seite Tiere, Melken mit Kuhmilch, Rind im Modell, Hofsuche nach Rindern, "
                "Speichern und Laden, Weg aus dem Hofatlas ohne Buchung im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Bedienprobe.

# Bedienung, Paket 22: Der laufende Hof bleibt laufend, wenn ein Beet wegfällt, Teilflächen vereint werden, neu eingekauft
# wird oder Ware zurückgeht (BP-136.09). Kern- und Clientprobe des Einstiegs prüfen den Abbau, die Belegarten stehen darum
# auf dem Sammellauf 30.
LOG.update(Einstiegkern="Sammlung30-Linux", Einstiegspiel="Sammlung30-Linux")  # ↳ Einstieg, Hofaufbau und Hofalltag samt Abbau eines Beets aus einem Lauf.
EVIDENCE.update(Einstiegkern="Einstieg, Hofaufbau und Hofalltag im Linux-Kern, dazu der laufende Hof nach Abbau eines Beets, Vereinen von Teilflächen und neuem Einkauf samt Laden und abgelehnten Tagen", Einstiegspiel="Erster Verkauf, Hofaufbau mit Lernweg samt „Stopp“ während der Beetarbeit, Abbau eines Beets auf dem laufenden Hof und Hofalltag über markierte Ziele im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang beider Proben.

# Bedienung, Paket 23: Verfolgen im Arbeitsplan, Treffer in der Hofsuche und Folgen auf der Personenkarte der eigenen
# Figur verlassen die Ego-Ansicht wie die Taste F (BP-100.07). Die Hallenprobe prüft das, die Belegart steht darum auf
# dem Sammellauf 30.
LOG.update(Egohalle="Sammlung30-Linux")  # ↳ Hallenprobe samt Folgen der eigenen Figur aus einem Lauf.
EVIDENCE.update(Egohalle="Weg zur Wagenstation mit Blick in Laufrichtung, Kasse und Wareneingang ohne Kamerasprung, Wagen und Einpacken am Regal in der Ego-Ansicht, ausgeblendete Schilder vor dem Auge, Folgen der eigenen Figur nach einem Auftrag bleibt, Verfolgen im Arbeitsplan, Treffer in der Hofsuche und Folgen auf der eigenen Personenkarte verlassen die Ansicht wie F, Folgen von Mira und Nahansicht verlassen die Ansicht, unveränderter Marktweg der Hofansicht im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# Bedienung, Paket 24: Ring am gezeigten Ziel in der Ego-Ansicht, auch hinter Wänden und Hecken (BP-100.09). Die Zeigeprobe
# prüft Ring, Dauer und Hofansicht, die Belegart steht darum auf dem Sammellauf 30.
LOG.update(Egozeigen="Sammlung30-Linux")  # ↳ Zeigeprobe samt Ring aus einem Lauf.
EVIDENCE.update(Egozeigen="Zentrieren im Objektfenster dreht den Blick zum nahen Brunnen und wählt ihn aus, ein Ring markiert ihn in der Bildmitte und verschwindet nach vier Sekunden, der Blick bleibt ohne Auftrag stehen, die Taste vor führt danach näher heran, die Taste für den Hof dreht zum Wohnhaus und setzt den Ring dort, der ferne Fachmarkt auf der Minikarte und ein ferner Ort springen in die Hofansicht ohne Ring, die Hofansicht zentriert wie bisher, im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# BP-105.02 und BP-012.01: Zustandszeichen schmaler Schaltflächen rücken auf die Oberkante oder vor die Beschriftung, Regel
# „Zeichen verdeckt“ in jedem Fenster. Das Steuerkreuz der Landkarte blättert wie die Zoomtasten und ist am Rand nur matt.
LOG.update(Schalterspiel="Sammlung31-Linux", Landkartespiel="Sammlung31-Linux")  # ↳ Musterbogen, Regeln und Landkarte aus dem Sammellauf 31 mit Paket 14.

# Bedienung, Paket 25: Mausrad, Zoomtasten und Trigger nennen in der Ego-Ansicht einmal je Besuch den Weg zur Hofansicht
# (BP-100.03). Die Egoprobe prüft das, die Belegart steht darum auf dem Sammellauf 31.
LOG.update(Egospiel="Sammlung31-Linux")  # ↳ Egoprobe samt Zoomhinweis aus einem Lauf.
EVIDENCE.update(Egospiel="Taste und Kameramenü, Auge im Kopf, Blick, Mausrad mit und ohne Mausblick, Zoomtasten und RT ohne Zoom mit einem Hinweis zur Hofansicht je Besuch, Gehen, Anhalten, Rückkehr und unveränderter Spielstand im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der Probe.

# BP-012.05: Außenflächen weit draußen kaufen und nutzen. Heuwiese, Streuobstwiese, Waldstück und Fischweiher zum
# Selbstbewirtschaften, Schafweide und Acker in Pacht, fest je Startwert in erkundeten Gebieten, Kauf über den gemeinsamen
# Buchungsweg, Weg herrichten, Gang mit Ertrag nach Jahreszeit und Pacht am ersten Morgen. Das Paket ändert Zeichen, Zeiger,
# Legende und Auswahl der Landkarte, die Meldung nach dem Erkunden, Seitenleiste und Schild am Hofrand, die Hofsuche und die
# Hilfe zu Landkarte und Grundstücken. Darum stehen Landkarte, Fundstellen, Dörfer, Umland und Fensterhilfe auf demselben Lauf.
LOG.update(Aussenflaechekern="Sammlung32-Linux", Aussenflaechespiel="Sammlung32-Linux",  # ↳ Ein Lauf für die Außenflächen,
           Landkartekern="Sammlung32-Linux", Landkartespiel="Sammlung32-Linux", Fundstellenspiel="Sammlung32-Linux",  # ↳ für Landkarte und Fundstellen,
           Nachbardorfspiel="Sammlung32-Linux", Dorfwunschspiel="Sammlung32-Linux",  # ↳ die Dörfer auf derselben Karte,
           Umlandkern="Sammlung32-Linux", Umlandspiel="Sammlung32-Linux",  # ↳ das Umland mit Seitenleiste und Schild am Hofrand
           Fensterhilfekern="Sammlung32-Linux", Fensterhilfespiel="Sammlung32-Linux")  # ↳ und die Hilfe.
PROBE_TYPES.update(Aussenflaechekern="Kern", Aussenflaechespiel="Spiel")  # ↳ Trennt Erzeugung, Kauf, Ertrag, Pacht, Spielstand und Preisschutz von der Bedienprobe.
EVIDENCE.update(Aussenflaechekern="Sechs Nutzungen, zwölf Lagen und 14 Verkäufer, Flächen fest je Startwert in fünf Gegenden nur in freien Gebieten, Kauf erst nach dem Erkunden als Grundstück ohne Hoffläche, jede weitere ein Viertel teurer bis acht, Weg mit kürzerem Gang, Heu im späten Frühling auf den Heuboden und an den Nachbarhof, Obst je Baum, Weiher mit Angel, Abfischen und Winter, Pacht am ersten Herbstmorgen, Aufträge unterwegs abgewiesen, falsche Speicherteile abgelehnt, im Preisschutz sieben Vorschauen ohne Wirkung, Kauf, Gänge und Pachtmorgen nach Laden gleich im Linux-Kern",  # ↳ Kernprobe und Preisschutz.
                Aussenflaechespiel="Texte aller Flächen aus 30 Gegenden in Ansicht und Zeiger, Fähnchen erst nach dem Gang mit Lage am Zeiger und „Zur Fläche“, Kauf, Weg und Laden, Hingehen mit Schild am Ausgang und Speichern unterwegs, Heu für genau den angekündigten Erlös, danach bis morgen gesperrt, verpachtete Fläche ohne Gang mit nächster Pacht, Hofsuche und Bedienflächen ohne Überlagerung im Linux-Client ohne Bildausgabe")  # ↳ Bedienprobe.

# Eigene Stimme beim Plaudern (BP-058.15). Geburtstag, Fest, Wetter, Jahreszeit, Hof, Einkauf und Dorfschau mit eigenen
# Sätzen je Person. Kern und Fenster der Freundschaft stehen auf dem Sammellauf 32, der auch den Markttipp ohne Verb
# prüft. Das Paket selbst lief als Stimme-Plaudern-Linux, nach der Sammellandung 30 als Dorfbewohner-S30-Linux.
LOG.update(Freundschaftkern="Sammlung32-Linux", Freundschaftspiel="Sammlung32-Linux")  # ↳ Eigene Stimme, Markttipp und das Fenster der Freundschaft aus dem Sammellauf 32.
EVIDENCE.update(Freundschaftkern="Begegnung, Plaudern, Modellwahl unter erlaubten Zeilen, eigene Stimme mit 168 Sätzen in 18 Anlässen, je Person und Anlass mindestens zwei im Wechsel von Tag zu Tag und kein Satz bei zwei Personen, "
                "ein Beet in der Einzahl, Erinnerung eines Haushalts als eigene Zeile ab dem Morgen danach mit gleichen Punkten und ohne Dorfleben keine, Geschenke als Eigenverbrauch, fremder Geburtstag erst bei der Person, "
                "Eingemachtes aus einer Abneigung, Briefe je Stufe, Nachlassen und Laden, Tipp vom Wochenmarkt ohne Verb für Möhre und Heidelbeeren im Linux-Kern",  # ↳ Umfang der Kernprobe samt Markttipp aus der Sammellandung 30.
                Freundschaftspiel="Hofsuche, Personenkarte, Hofpost, Hingehen samt Sperre mit dem Grund des Kerns während des Mähens, Plaudern, Geschenk, Modellwahl, kurze Platzhalter auf Stufe Fremd "
                "und alle 168 eigenen Sätze samt Punkten in drei Zeilen im Seitenfenster Freunde im Dorf ohne Bildausgabe")  # ↳ Umfang der Spielprobe.

# Vierter Bogen der Geschichten (BP-058.19). Kapitel 16 bis 20 je Person im Wochenabstand nach dem dritten Bogen.
# Kern und Fenster der Geschichten stehen auf dem Sammellauf 32, das Paket selbst lief als Vierter-Bogen-Linux.
LOG.update(Dorfgeschichtenkern="Sammlung32-Linux", Dorfgeschichtenspiel="Sammlung32-Linux")  # ↳ Tabelle, vierter Bogen und Seite Geschichte aus demselben Lauf wie die Freundschaft.
EVIDENCE.update(Dorfgeschichtenkern="Vier Personen mit je 20 Kapiteln in 208 Fassungen und 64 Bitten, Kapitel ab ihrer Stufe mit drei Tagen und ab Kapitel 11 mit einer Woche Abstand, der vierte Bogen eine Woche nach Kapitel 15, "
                "Tomaten und Verkauf ändern die Kapitel 3 und 5, Lauch das Kapitel 18, 16 Bedingungen aus dem Spielstand, 32 Fassungen nach der Haltung nur vor der Grundfassung, zufrieden, skeptisch und neutral erzählen das erste Kapitel verschieden ab dem Morgen danach, "
                "ohne Dorfleben die Grundfassung, Kapitel auch bei einer anderen Zeile des Modells, nichts gebucht, falsche Zeilen und Speicherteile abgewiesen, 80 Kapitel auf einem Hof ohne Entscheidungen",  # ↳ Kernprobe mit dem vierten Bogen.
                Dorfgeschichtenspiel="Alle Titel, Bitten und Ankündigungen in einer Zeile, alle 208 Kapiteltexte in drei Zeilen, Umschalter Geschichte mit Marke bei fälligem Kapitel, Plaudern öffnet die Seite, "
                "Bitte Tomaten schenken offen und nach dem Geschenk erfüllt, Blättern ohne Änderung am Hof, Wechsel der Person bei offener Seite, Flächen ohne Überlagerung")  # ↳ Clientprobe mit den neuen Texten.

# BP-047.14: Fischarten nach Jahreszeit, Tageszeit und Wetter. Fünf neue Arten an Talbach und Auensee mit Beißzeit, Räucherware,
# Anlässen und der Wertung Fischarten. Umland, Räucherkammer, Heimatkunde, Anlässe, Freundschaft, Dorfschau und Hofchronik
# zählen oder zeigen die neuen Arten mit, darum stehen ihre Arten auf demselben Lauf. Seit der Sammellandung 29 teilen
# die neuen Fische die Echos der Lieferungen über Fisch und Räucherfisch vom Hof, auch das Echo steht auf diesem Lauf.
# Seit der Sammellandung 30 zählen Anlässe und Echos dazu die Kuhmilch, die Texte nennen beides.
LOG.update(Fischartenkern="Sammlung32-Linux", Fischartenspiel="Sammlung32-Linux", Umlandkern="Sammlung32-Linux", Umlandspiel="Sammlung32-Linux",  # ↳ Neue Arten und das Umland,
           Raeucherkammerkern="Sammlung32-Linux", Raeucherkammerspiel="Sammlung32-Linux", Regionkern="Sammlung32-Linux", Anlasskern="Sammlung32-Linux",  # ↳ Räucherkammer, Heimatkunde und Anlässe,
           Chronikkern="Sammlung32-Linux", Freundschaftkern="Sammlung32-Linux", Echokern="Sammlung32-Linux")  # ↳ Hofchronik mit Dorfschau, Freundschaft und Echos aus demselben Lauf.
PROBE_TYPES.update(Fischartenkern="Kern", Fischartenspiel="Spiel")  # ↳ Trennt Katalog, Beißregeln, Auftrag und Fang im Kern vom Fenster im Client.
EVIDENCE.update(Fischartenkern="Katalog der fünf Arten mit Schonzeit, Preis, Käufer, Tierkarte, Räucherware, Dorfschau und Weltmarkt, 75 Beißregeln für drei Tageszeiten und fünf Wetterlagen, "
                "Tageszeit im Auftrag auch nach dem Laden, drei falsche Aufträge abgelehnt, Arten mit Beißzeit vor Forelle und Barsch an jedem Tag, jede Art über echte Gänge und Tageswechsel gefangen, "
                "Wels selten, Wertung Fischarten und Abneigung der Marktfrau im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Fischartenspiel="Zeilenbreiten des Talbachs für jede Jahreszeit, Tageszeit und jedes Wetter, Sommermorgen mit Saibling und Ausblick auf den Wels, Beißzeiten im Hinweis, "
                "Abendfang über das Fenster mit dem Wels im Lager, Räucherkammer mit neun Arten, Hecht ohne Fang gesperrt mit Weg ins Umland, Räucherwels und Laden im Linux-Client ohne Bildausgabe",  # ↳ Umfang der Spielprobe.
                Raeucherkammerkern="Bau neben dem Baumenü, sechs Sperren in Vorschau und Auftrag, Karpfen vom Dorfsee mit Späne erst an der Kammer, Kosten des Fangs auf dem Räucherfisch, "
                "Schleie, Forelle, Barsch, Saibling, Äsche, Hecht, Zander und Wels über das Weltmenü, Verkauf aller neun Waren, Fristen über zehn Nächte, zehn manipulierte Spielstände, "
                "Abbau erst nach dem Gang, Zeit und Geld bis zum Cent, Hofrat, Hofausbau, Wegweiser, Altstand, Testnachweis der zehn Karten und Preisschutz im Linux-Kern",  # ↳ Neun Räucherwaren seit BP-047.14.
                Raeucherkammerspiel="Modell im Bauplatz, Auslage der neun Räucherfische, Planung über den Hofrat, Sperre ohne Fisch mit Weg zum Dorfsee, Karpfen im Fenster geräuchert, "
                "Bachforelle über das Weltmenü, F1, Objekthilfe, Hofübersicht, Hofsuche, Speichern und Laden im Linux-Client ohne Bildausgabe",  # ↳ Auslage aller neun Räucherfische.
                Anlasskern="384 Anlässe für vier Betriebe, neue bis ins fünfte Jahr, jede Zeile erreichbar, je Ware, Jahreszeit und Jahr mindestens zehn Sätze, "
                "auch für die fünf neuen Fische und ihre Räucherwaren mit je zwei eigenen Anlässen je Jahreszeit im ersten Jahr, der häufigste bei höchstens 29 %, "
                "ein genauer, zwei allgemeine und ein Anlass des laufenden Jahres, Kuhmilch mit vier Anlässen im Café und vier im Gasthof, keine Namen, Termine und Zahlen, "
                "Verteilung genau nach Gewicht, erste Ernte ohne Zufallszug und Buchung, gleich nach dem Laden, Sommeranlass nach dem Wechsel in den Herbst "
                "und neue Anlässe im zweiten Jahr im Linux-Kern",  # ↳ Anlässe samt neuen Fischen und Kuhmilch.
                Echokern="251 Sätze für vier Betriebe, neue bis ins fünfte Jahr, je gefragter Ware, Jahreszeit und Jahr mindestens acht, auch für die Kuhmilch in Café und Gasthof "
                "und für die fünf neuen Fische und ihre Räucherwaren über die Sätze zu Fisch und Räucherfisch vom Hof, jede Zeile erreichbar, kein Satz wie ein Anlass, "
                "Verteilung genau nach Gewicht, sechs Einzelabholungen der Mühle mit Echo am Morgen danach und Jahreszeit vom Liefertag, eine gelieferte Anfrage, "
                "fremde und ältere Belege ohne Echo, ohne Zufallszug und Buchung, gleich nach dem Laden im Linux-Kern")  # ↳ Echos samt neuen Fischen und Kuhmilch.

# BP-086.04: Höfe des Tals im Jahresvergleich. Jahresstände, Vergleich, Zeile im Talboten und Seite stammen aus einem Lauf.
# Die Kernproben der Dorfnachrichten zählen seither die freie Kopfzeile des Jahresvergleichs mit, darum ziehen sie mit.
LOG.update(Jahresvergleichkern="Sammlung32-Linux", Jahresvergleichspiel="Sammlung32-Linux", Dorfnachrichtenkern="Sammlung32-Linux", Wetterlagekern="Sammlung32-Linux")  # ↳ Jahresvergleich und Dorfnachrichten mit seiner Kopfzeile aus einem Lauf.
PROBE_TYPES.update(Jahresvergleichkern="Kern", Jahresvergleichspiel="Spiel")  # ↳ Trennt Jahresstände und Vergleich im Kern von der Seite im Talboten.
EVIDENCE.update(Jahresvergleichkern="Gespielter Hof über vier Jahre mit Börse und drei Nachbarhöfen, jeder Jahresstand deines Hofs unabhängig aus den Tagesberichten nachgerechnet, Rangfolge, Anteile, Medaillen und Ansehen, erste Woche mit Zeile im Talboten und einer Meldung, Honig im Umsatz und Bauteile nur im Ergebnis, angehaltene Nachbarhöfe, Börse mitten im Jahr und nach Lieferungen unter Bloom World, ältere Spielstände mit 14 und 28 Tagen je Jahreszeit, Hof ohne Börse und 17 beschädigte Jahresstände im Linux-Kern",
                Jahresvergleichspiel="Hofsuche ohne vollständiges Jahr mit Erklärung, Zeile im Talboten mit Verweis zur Seite, gezeichnete Werte gleich dem Kern, Breite aller Zeilen mit längsten Namen und größten Beträgen, Reiter zwischen zwei Jahren, Rückwege, Fensterwechsel, Hofsuche nach der ersten Woche, Bedienregeln und Ansehen ohne Wirkung im Linux-Client")  # ↳ Was die beiden Proben belegen.
EVIDENCE.update(Dorfnachrichtenkern=EVIDENCE["Dorfnachrichtenkern"].removesuffix(" im Linux-Kern")+", Jahresvergleich nur in einer freien Kopfzeile unter Wetterlage und Jahreszeit im Linux-Kern")  # ↳ Ergänzt den Umfang um den Platz des Jahresvergleichs.

# BP-105.05, BP-051.03 und BP-021.28: Die Wirkung von „Pflege und Einstreu“ hält auch in zwei Zeilen Abstand zum Titel, „Schur und
# Melken“ steht bündig. Weidetiere, die wie ihre Rasse heißen, tragen darunter den Rufnamen der Hofform. Das gewählte Möbelstück nennt
# rechts im Kopf seiner Karte seinen Stand statt des Maßes.
LOG.update(Weidespiel="Sammlung33-Linux", Rassenspiel="Sammlung33-Linux", Einrichtungsspiel="Sammlung33-Linux")  # ↳ Weide-, Rassen- und Einrichtungsprobe aus dem Sammellauf 33, das Paket selbst lief als Fensteroptik16-Linux.
EVIDENCE.update(Weidespiel="Hofübersicht, Bau, Fenster am Offenstall mit genau einer Haupthandlung, Heu, Tränke, leere Tränke im Stallhinweis, Wasser bei Sommerhitze und Regen in Fenster und Hofübersicht wie im Stallhinweis, Pflege, Schur, Melken, Verarbeitung, Hilfe, Weltmenü, Hofsuche, Speichern und Laden, Ausmisten, Warnung wie in der Hofübersicht, leerer Misthaufen und Abgabe, Morgenrunde und Flächengießen mit leerer Tränke, Pflegezeile auch in zwei Zeilen mit Abstand zum Titel im Linux-Client ohne Bildausgabe",  # ↳ Pflegezeile in der Weidetierprobe.
                Rassenspiel="Seite Rassen in Hühnerstall und Offenstall mit Vergleich in fünf Zeilen, Reitern Schafe, Ziegen und Rinder, Steckbrief und Kauf, Rasse auf der Seite Hühner, Weidetränke und Rind über die Seite Tiere, Melken mit Kuhmilch, Rind im Modell, Hofsuche nach Rindern, Speichern und Laden, Weg aus dem Hofatlas ohne Buchung, Unterzeilen der Weidetiere ohne doppelten Rassenamen im Linux-Client ohne Bildausgabe",  # ↳ Unterzeilen in der Rassenprobe.
                Einrichtungsspiel="Reiter Einrichten am Eigenheim auch bei 120 % Schrift, Katalog mit Seiten, Preisfolge, Raum- und Zweckfilter, Spüle gesucht, ohne Wand abgelehnt, in Salbei aufgestellt, gebucht und nach dem Laden gleich, zwei Werkbänke mit Drehen, Namen und Hingehen, Dach über der Figur abgehoben, Umsetzen, Umfärben, Einlagern mit Entf, Name mit der Eingabetaste und Strg + Z, Stand des gewählten Stücks neu, im Haus, geändert und aus dem Lager, Wandbild mit Umschalt, Rechtsklick und Esc, Hobelplatz eingelagert, in der Lagerliste gefunden, in der Küche aufgestellt und verkauft, Hofsuche nach Einrichten und Möbellager, F1 und 143 Modelle in ihrer Standfläche im Linux-Client ohne Bildausgabe")  # ↳ Stand des Stücks in der Einrichtungsprobe.

# BP-105.06 und BP-012.03: Ein Trenner steht nie am Rand einer umbrochenen Zeile. Die Markise der Nachbardörfer hat in Legende
# und Auswahl die Farbe der Schrift daneben, hell auf dem dunklen Fenster der Landkarte.
LOG.update(Lesbarspiel="Sammlung33-Linux", Nachbardorfspiel="Sammlung33-Linux")  # ↳ Lesbarkeits- und Dorfprobe aus dem Sammellauf 33, das Paket selbst lief als Fensteroptik15-Linux.
EVIDENCE.update(Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, Kurzfassung am Satzende und vor dem Trenner, Namensliste mit gezähltem Rest, Packungsangabe in Gramm und Millilitern, Bodenreserve auch unter Glas und bei Regen mit Wert, letzte Zeile eines Absatzes ohne einzelnes Wort, Kopfleiste und lange Meldungen in gleichbleibender Größe, lange Titel im Inspektor in zwei Zeilen, Zeilen in Fenstern ohne Kleinstschrift, Einheiten in Versalzeilen, Trenner „·“ und „/“ nie am Rand einer umbrochenen Zeile, im Linux-Client ohne Bildausgabe",  # ↳ Trenner am Zeilenrand in der Lesbarkeitsprobe.
                Nachbardorfspiel="Texte aller Orte aus 30 Gegenden, Kleinstadt als Gerücht im Nebel, Dorf erst als Dächer und nach dem Gang entdeckt, Dorfansicht mit Läden und Leuten am Zeiger, Waren auf zwei Seiten, Plus mit Traglast aus dem Kern, Minus und Mengenzahl, Losgehen mit Speichern unterwegs und genauem Erlös, danach bis morgen gesperrt, Hofsuche und Bedienflächen ohne Überlagerung, Markise in Legende und Auswahl hell auf dem dunklen Fenster, kein Trenner am Rand einer Zeile im Linux-Client ohne Bildausgabe")  # ↳ Markise und Trenner in der Dorfprobe.

# BP-021.33: Dachformen als Stufe 3 des Hausbaus. Acht Formen in drei Neigungen, Firstrichtung oder hohe Seite, Giebelwände
# im Fassadenbelag und Flachdach mit Attika. Grundriss, Beläge und Dach stehen darum auf einem gemeinsamen Lauf.
LOG.update(Hausbaukern="Sammlung33-Linux", Hausbauspiel="Sammlung33-Linux")  # ↳ Kern- und Spielprobe des Hausbaus samt Dachformen aus einem Lauf.
EVIDENCE.update(Hausbaukern="Räume aus geschlossenen Umrissen mit gemeinsamer Wand, Winkelraum, offener Umriss, freistehende Wand, zu große und getrennte Räume und Raum ohne Tür abgelehnt, Kosten für Neubau, Anbau und Umbau nur für Neues, Katalog mit 91 Belägen in 19 Arten, acht Dachformen in drei Neigungen mit Firstrichtung oder hoher Seite, Giebelflächen am Rechteck- und Winkelhaus, Kehle ohne Sprung und Mulde, Neudeckung bei Formwechsel ohne doppelte Giebel, 12 ungültige Dachangaben abgelehnt, Regenschatten an Traufe, Ortgang, Giebel und Attika, Wegnetz durch Haus- und Innentür, Bau, Umbau und Laden, ungültige Grundrisse und Spielstände abgelehnt, Preisschutz auf drei Höfen samt Satteldach mit 45° im Linux-Kern",  # ↳ Umfang der Kernprobe samt Dachformen.
                Hausbauspiel="Verweis am Landhaus auch bei 120 % Schrift, Raum, Tür und Fenster mit der Maus, Esc im Zug, Strg + Z und Wiederholen, Beläge nach Art und Farbton für Raum und Fassade, falsche Seite ohne Wirkung, Vorschau offen, mit Dach und mit tiefen Wänden, Bau mit Buchung und Treffer in der Welt, Umbau am Eigenheim, Entwurf behalten und verworfen, Laden, Hofsuche, F1, Werkzeug Dach mit acht Formen, Neigung und Richtung, Walmdach ohne Giebel, Satteldach mit 45° und Klinkergiebeln bis unter das Dach, First Nord–Süd mit Strg + Z, Pultdach nach Westen, Mansarde, Flachdach mit Gründach hinter der Attika, Bau mit Giebelzeile und Dach nach dem Laden, Bedienflächen ohne Überlagerung im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe samt Dachwerkzeug.

# Spiellogik beim Durchspielen, Paket 19: Sanierung am letzten Abend und Steuern in der Krise mit dem Abend, wie die Bank
# ihn bucht (BP-072.06, BP-071.10, BP-091.01, BP-131.01, BP-136.10, BP-079.01).
LOG.update(Steuerkern="Sammlung33-Linux", Betriebspiel="Sammlung33-Linux", Steuerspiel="Sammlung33-Linux", Betriebkern="Sammlung33-Linux", Schlussbilanzkern="Sammlung33-Linux", Schlussbilanzspiel="Sammlung33-Linux", Regelkern="Sammlung33-Linux")  # ↳ Steuern, Betriebsrechnung, Betriebsaufgabe, Schlussbilanz und Betriebsregeln aus einem Lauf.
EVIDENCE.update(Steuerkern="Tarif 2026, Bescheid mit Freibetrag, Vortrag und Schätzung, drei Steuerjahre mit Zahlungen und Zuschlägen, manipulierte Spielstände und gespielter Hof über zwei Jahre, Steuern in der Kassenprognose, Steuern in Heute am Hof, Steuern des Abends vor einem Kauf, Rate vor den Steuern in Heute am Hof und im Ruhefenster, Löhne, Kühlstrom und Police des Abends vor Rate und Steuern in Heute am Hof und in der Kreditwarnung, Vertragsstrafe vor der Rate, offene Löhne im Kostenhinweis, Hofrat und Nachtvorschau, Hilfethema mit Weg in die Hofkasse, Folgen nach dem Steuerbuch und Eintrag unter Möglichkeiten am Hof, Sanierung am letzten Abend und Steuern in der Krise mit dem Bedarf nach der Rate der Bank im Linux-Kern")  # ↳ Ergänzt den Nachweis aus Spiellogik19-Linux.
EVIDENCE.update(Betriebspiel="Betriebsrechnung, Ernteversicherung, Haushaltsbuch, Betriebsaufgabe, Wartung und Lieferverträge im Linux-Client ohne Bildausgabe, dazu der letzte Abend der Sanierung mit Fehlbetrag in der Hofkasse, Satz im Ruhefenster und Weg zum Ratenplan")  # ↳ Nennt den Nachweis aus Spiellogik19-Linux vollständig.

# Spiellogik beim Durchspielen, Paket 20: Siebentageprognose in der Sanierung wie der Abend, mit dem Ende des Hofs
# und einem Stück im Lager in der Einzahl (BP-071.08, BP-072.06, BP-071.10, BP-106.02, BP-105.06, BP-091.08).
LOG.update(Steuerkern="Sammlung33-Linux", Betriebspiel="Sammlung33-Linux", Steuerspiel="Sammlung33-Linux", Betriebkern="Sammlung33-Linux", Warumkern="Sammlung33-Linux")  # ↳ Steuern, Betriebsrechnung, Betriebsaufgabe, Warum-Fragen und Prognose aus einem Lauf.
EVIDENCE.update(Steuerkern="Tarif 2026, Bescheid mit Freibetrag, Vortrag und Schätzung, drei Steuerjahre mit Zahlungen und Zuschlägen, manipulierte Spielstände und gespielter Hof über zwei Jahre, Steuern in der Kassenprognose, Steuern in Heute am Hof, Steuern des Abends vor einem Kauf, Rate vor den Steuern in Heute am Hof und im Ruhefenster, Löhne, Kühlstrom und Police des Abends vor Rate und Steuern in Heute am Hof und in der Kreditwarnung, Vertragsstrafe vor der Rate, offene Löhne im Kostenhinweis, Hofrat und Nachtvorschau, Hilfethema mit Weg in die Hofkasse, Folgen nach dem Steuerbuch und Eintrag unter Möglichkeiten am Hof, Sanierung am letzten Abend und Steuern in der Krise mit dem Bedarf nach der Rate der Bank, dazu die Siebentageprognose in der Sanierung mit Steuern über dem geschützten Betrag und dem Abend, an dem der Hof endet im Linux-Kern")  # ↳ Ergänzt den Nachweis aus Spiellogik20-Linux.
EVIDENCE.update(Betriebspiel="Betriebsrechnung, Ernteversicherung, Haushaltsbuch, Betriebsaufgabe, Wartung und Lieferverträge im Linux-Client ohne Bildausgabe, dazu der letzte Abend der Sanierung mit Fehlbetrag in der Hofkasse, Satz im Ruhefenster und Weg zum Ratenplan und die letzte Woche mit dem Ende des Hofs auf der Prognoseseite und im Hofrat")  # ↳ Nennt den Nachweis aus Spiellogik20-Linux vollständig.

# BP-088.08: Anlass und Festprogramm im Dorfkalender. 88 Sätze aus TalCore/Dorfkalender.psv: ein Anlass für Markttag und
# Wanderhändler nach Jahreszeit und Spieljahr, je Fest zwei Programmpunkte im Jahr für Vorabend und Schautag. Die Proben des
# Dorflebens prüfen Hofpost und Fenster „Meldung“ mit, und VillageNews.cs mischt seither auch die Sätze des Dorfkalenders.
# Darum stehen Dorfleben, Dorfnachrichten und Wetterlage mit dem Dorfkalender auf dem Sammellauf 33.
LOG.update(Dorfkalenderkern="Sammlung33-Linux", Dorflebenkern="Sammlung33-Linux", Dorflebenspiel="Sammlung33-Linux",  # ↳ Neue Kernprobe und das Dorfleben aus einem Lauf.
           Dorfnachrichtenkern="Sammlung33-Linux", Dorfnachrichtenspiel="Sammlung33-Linux",  # ↳ Jüngster Lauf, der VillageNews.cs ändert.
           Wetterlagekern="Sammlung33-Linux", Wetterlagespiel="Sammlung33-Linux")  # ↳ Die Wetterlage liegt in derselben Datei.
PROBE_TYPES.update(Dorfkalenderkern="Kern")  # ↳ Tabelle und Wahl im Kern, die Anzeige prüft die Spielprobe des Dorflebens.
EVIDENCE.update(Dorfkalenderkern="88 Sätze, 48 Anlässe für Markttag und Wanderhändler und 40 Programmpunkte für vier Feste, jede Art in jeder ihrer Jahreszeiten und jedem Jahr bis zum fünften "
                "mit eigenen Sätzen, alle Sätze erreichbar, Anlässe des laufenden Jahres mit Vorrang, keine Wiederholung in Jahreszeiten von 7 und 14 Tagen, verschiedene Programmpunkte "
                "am Vorabend und am Schautag, gleich nach dem Laden, ohne Zufallszug und Buchung im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Dorflebenspiel="Dorfkalender mit Hofpost, Posteingang, Talbote und Hofsuche als Zugang, Zeigen am Termin als Platte, Stände und Planwagen nach Uhrzeit, "
                "Festschmuck mit Mittelstück, verlegter Markttag in Hofpost und Kalender, Ausblick auf das nächste Fest, großes Fest mit Festtafel und stilles ohne "
                "Girlanden mit Anlass im Kalender, Anlass des Markttags und Programmpunkt des Fests aus dem Dorfkalender ungekürzt in der Hofpost, alle 88 Sätze auch "
                "in der längsten Meldung und Texte ohne Kürzung im Linux-Client")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.

# BP-094.21: Mitbewerber und Sonderpreise der Dorfschau. 27 Leute aus TalCore/Mitbewerber.psv melden je Klasse und Schau zwei
# bis vier Stücke an, 40 Preise aus TalCore/Sonderpreise.psv wechseln je Schau. Sie bestimmen Platz und Sonderpreis, nie die
# Medaille. Die Meldung zur Wertung trägt Platz und Vergabe, darum steht die Dorfschau im Kern mit auf dem
# Sammellauf 33.
LOG.update(Mitbewerberkern="Sammlung33-Linux", Mitbewerberspiel="Sammlung33-Linux", Chronikkern="Sammlung33-Linux")  # ↳ Neue Arten und die Proben der Dorfschau aus einem Lauf.
PROBE_TYPES.update(Mitbewerberkern="Kern", Mitbewerberspiel="Spiel")  # ↳ Trennt Tabellen, Felder und Vergabe im Kern von Hofpost und Unterseite im Fenster.
EVIDENCE.update(Mitbewerberkern="27 Leute und 40 Sonderpreise ohne doppelten Namen im Spiel, 33600 Felder über 200 Höfe mit zwei bis vier Leuten, jede Person und jeder Preis erreichbar, "
                "Stücke im ersten Jahr im Schnitt 69,6 Punkte mit 9 % Gold, ab dem fünften 79,8 Punkte mit 31 % Gold, Gleichstand für den Hof, Hofpost am Vorabend, Platz und Vergabe "
                "nach der Einreichung, Rückmeldung wie bisher, gleich nach dem Laden, ohne Zufallszug, Buchung und Spielstandsfeld im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Mitbewerberspiel="Karte am Vorabend und alle 40 Karten in der Meldung, Unterseite Mitbewerber vor und nach der Einreichung mit Platz und Vergabe, Rückmeldung wie bisher, andere Klasse nennt "
                "die Preisklasse, Lesen ohne Buchung und Zufallszug, nach dem Laden gleich, alle Zeilen der Unterseite ohne Kürzung im Linux-Client ohne Bildausgabe")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.

# BP-137.02: Wechselnde Einleitungen der Warnungen. 52 Einleitungen aus TalCore/Warnungen.psv für fünf Warnungen der Hofpost,
# Kopf und Handlungsanweisung bleiben wörtlich. Die Probe der Lieferkette erwartet den Lieferwagen bei Schnee mit der Einleitung
# des Tages, darum steht Lieferkern mit auf dem Sammellauf 33.
LOG.update(Warnungenkern="Sammlung33-Linux", Warnungenspiel="Sammlung33-Linux", Lieferkern="Sammlung33-Linux")  # ↳ Neue Arten und die geänderte Lieferprobe aus einem Lauf.
PROBE_TYPES.update(Warnungenkern="Kern", Warnungenspiel="Spiel")  # ↳ Trennt Tabelle, Folge und Hofpost im Kern von Karte und Posteingang im Fenster.
EVIDENCE.update(Warnungenkern="52 Einleitungen für fünf Warnungen mit Wortregeln je Warnung, Kopf und Handlungsanweisung wörtlich wie bisher, jede Einleitung an erster Stelle erreichbar, "
                "200 verschiedene Folgen auf 200 Höfen, Regen über dem Gewächshaus, drei Schneetage mit drei Einleitungen, Trockene und Nasse Tage, derselbe Text über den Tag, "
                "gleich nach dem Laden, ohne Zufallszug und Buchung im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Warnungenspiel="Alle 52 Einleitungen mit Kopf und Handlungsanweisung in zwei Zeilen der Karte und des Posteingangs, Gegenprobe mit dem dreizeiligen Satz zu den Lieferwagen, "
                "Schneetag mit Karte, Meldung ansehen und Posteingang, zweiter Schneetag mit anderer Einleitung im Linux-Client ohne Bildausgabe")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.

# Bedienung, Paket 26: Die Regelprüfung meldet gesperrte Schaltflächen ohne Grund am Zeiger (BP-105.04, BP-136.01).
# Die Regel- und Formatproben prüfen das in jedem Bild, die Belegart steht darum auf dem Sammellauf 34.
LOG.update(Schalterspiel="Sammlung34-Linux")  # ↳ Regel-, Format- und Musterproben aus dem Sammellauf 34, das Paket selbst lief als Bedienung-Sperrgrund-Linux.

# Bedienung, Paket 27: „Wunsch prüfen“ und „Lokale Empfehlung für Schritt 1“ zeigen während der lokalen Anfrage
# Verarbeitung, die Empfehlung, der Start in „Heute“ und die veraltete Wasserlieferung nennen ihren Sperrgrund
# (BP-021.08, BP-024.05, BP-042.04, BP-136.01). Die Belegarten der geänderten Proben stehen darum auf dem
# Sammellauf 34, das Paket selbst lief als Bedienung-Empfehlung-Linux.
LOG.update(Kettenspiel="Sammlung34-Linux", Farbspiel="Sammlung34-Linux", Gartenfristspiel="Sammlung34-Linux", Heutegrundspiel="Sammlung34-Linux")  # ↳ Ketten-, Sitzplatz-, Gartenfrist- und Morgenprobe aus dem Lauf mit den neuen Gründen.
PROBE_TYPES.update(Heutegrundspiel="Spiel")  # ↳ Die Sperrgründe der Liste „Heute“ prüft der Client.
EVIDENCE.update(Farbspiel="Bezahlte Farben an Wand und Stuhl sowie erneute Sitzplatzprüfung mit sichtbarer Verarbeitung", Gartenfristspiel="Zweizeiliger Fristvermerk im aktuellen Hof, wartende Empfehlung der Morgenrunde mit Verarbeitung, erfolgreicher Kurztest und simuliertes Dienstzeitlimit mit F1", Heutegrundspiel="Sperrgründe der Empfehlung bei ausgelassenem Beet, geänderter Pflege, eigener Auswahl und einem Schritt samt Rückweg über Beete und Profil, leere Liste sperrt den Start mit Grund, im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der geänderten Proben.

# Bedienung, Paket 28: Rechts ziehen mit freiem Zeiger nennt in der Ego-Ansicht nach einem echten Zug einmal je Besuch
# den Weg zur Hofansicht (BP-100.03). Die Belegart der geänderten Egoprobe steht darum auf dem Sammellauf 34.
LOG.update(Egospiel="Sammlung34-Linux")  # ↳ Egoprobe samt Zoom- und Verschiebehinweis aus einem Lauf.
EVIDENCE.update(Egospiel="Taste und Kameramenü, Auge im Kopf, Blick, Mausrad mit und ohne Mausblick, Zoomtasten und RT ohne Zoom mit einem Hinweis zur Hofansicht je Besuch, Rechts ziehen ohne Verschieben mit einem Hinweis je Besuch erst nach einem echten Zug, Gehen, Anhalten, Rückkehr und unveränderter Spielstand im Linux-Client ohne Bildausgabe")  # ↳ Nennt den Umfang der geänderten Probe.

# Geschichten erzählen von Dorfprojekten (BP-058.19 mit BP-088.05). Sieben Fassungen zu sechs eingeweihten Vorhaben.
# Kern und Fenster der Geschichten stehen auf dem Sammellauf 34, die Dorfprojekte selbst weiter auf dem Sammellauf 32.
LOG.update(Dorfgeschichtenkern="Sammlung34-Linux", Dorfgeschichtenspiel="Sammlung34-Linux")  # ↳ Tabelle, Dorfprojekte und Seite Geschichte aus einem Lauf.
EVIDENCE.update(Dorfgeschichtenkern="Vier Personen mit je 20 Kapiteln in 215 Fassungen und 66 Bitten, Kapitel ab ihrer Stufe mit drei Tagen und ab Kapitel 11 mit einer Woche Abstand, der vierte Bogen eine Woche nach Kapitel 15, "
                "Tomaten und Verkauf ändern die Kapitel 3 und 5, Lauch das Kapitel 18, 16 Bedingungen aus dem Spielstand, 32 Fassungen nach der Haltung nur vor der Grundfassung, zufrieden, skeptisch und neutral erzählen das erste Kapitel verschieden ab dem Morgen danach, "
                "7 Fassungen zu 6 Dorfprojekten hinter den Rückbezügen und mit der Bitte der Grundfassung, Leons Kapitel 6 vor der Einweihung der Markthütten in der Grundfassung und danach von den Hütten ohne Buchung, "
                "ohne Dorfleben die Grundfassung, Kapitel auch bei einer anderen Zeile des Modells, nichts gebucht, falsche Zeilen samt unbekanntem Vorhaben und Bitte nach einem Dorfprojekt abgewiesen, falsche Speicherteile abgewiesen, 80 Kapitel auf einem Hof ohne Entscheidungen",  # ↳ Kernprobe mit den Dorfprojekten.
                Dorfgeschichtenspiel="Alle 522 Titel, Bitten und Ankündigungen in einer Zeile, alle 215 Kapiteltexte in drei Zeilen, Umschalter Geschichte mit Marke bei fälligem Kapitel, Plaudern öffnet die Seite, "
                "Bitte Tomaten schenken offen und nach dem Geschenk erfüllt, Blättern ohne Änderung am Hof, Wechsel der Person bei offener Seite, Flächen ohne Überlagerung")  # ↳ Clientprobe mit den neuen Texten.

# BP-021.41, BP-021.29 und BP-021.38: Wohnen im Eigenheim als Stufe 4 des Hausbaus. Umzug ins Eigenheim, Schlaf am Bett,
# Kochen, Trinken und Pausen an den Möbeln, Raumnutzung aus der erreichbaren Einrichtung und Raumwirkung auf die Erholung.
LOG.update(Wohnkern="Sammlung35-Linux", Wohnspiel="Sammlung35-Linux")  # ↳ Kern- und Spielprobe des Wohnens aus einem Lauf.
PROBE_TYPES.update(Wohnkern="Kern", Wohnspiel="Spiel")  # ↳ Trennt Regeln, Buchung, Spielstand und Preisschutz von der Bedienprobe.
EVIDENCE.update(Wohnkern="Raumnutzung aus der erreichbaren Einrichtung in vier Räumen mit Wanne vor Dusche, fehlender Kühlschrank, Arbeitsfläche, Herd, Spüle, Stuhl, Bücherregal, Dusche und Wanne je mit Grund und Anschluss, Trinken am Waschbecken und Lesen ohne Spüle, zur Wand gedrehter Sessel nicht erreichbar, Raumnamen mit Nummer für gleiche und leere Räume, Raumwirkung in sechs Stufen von trist mit −12 % bis prächtig mit +18 % aus Größe, Licht, Belägen und Wohnschmuck samt Tipps, Umzug erst mit Bett, Schlaf am Bett mit +8 % statt vor dem Landhaus, Laden im Schlaf, Morgen am Bett, Kochen für 3,00 € über Verpflegung mit Essen am Tisch, Trinken an der Spüle ohne Brunnenwasser, Lesen, Duschen, Baden und Wäsche, Weltmenü am Eigenheim, Umbau ohne Bett und Abbau gesperrt, vier verdorbene Spielstände abgelehnt und Preisschutz auf drei Höfen ohne Gewinn im Linux-Kern",
                Wohnspiel="Hofsuche „Wohnen“ ohne Haus, Rohbau mit Grund je Handgriff und gesperrtem Umzug, Reiter „Wohnen“ am Eigenheim auch bei 120 % Schrift, Räume mit Wirkung auf zwei Seiten, Wahl in Liste und Karte, Esc, Hier wohnen mit Doppelbett +8 %, Ruhefenster mit Weg zum Bett und Leitungswasser bei leerem Brunnen, Kochen am Herd, Essen auf dem Stuhl und Lesen im Ohrensessel mit Sitzhöhe vor und nach dem Laden, Dusche ohne sichtbare Figur, Wäsche, F1 und Auszug zurück zu Landhaus und Brunnen im Linux-Client ohne Bildausgabe")  # ↳ Beschreibt beide Nachweise.

# BP-086.05: Meldungen der Nachbarhöfe mit wechselndem Wortlaut. 64 Sätze aus TalCore/Nachbarmeldungen.psv in acht Arten,
# Partie k eines Betriebs nimmt die Stelle k seiner Folge je Art. Die Proben der Preiswirkung, der Nachbarhöfe am Markt und
# des Betriebsbuchs erkennen eine Meldung seither an Betrieb und Partie, darum stehen sie mit auf dem Sammellauf 35.
# Die Ankündigung in den Weltentscheidungen gehört zum Verbund unter Windows und bleibt dort.
LOG.update(Nachbarmeldungenkern="Sammlung35-Linux", Nachbarmeldungenspiel="Sammlung35-Linux",  # ↳ Neue Arten aus einem Lauf.
           Nachbarwirkung="Sammlung35-Linux", Konkurrenzkern="Sammlung35-Linux", Betriebskern="Sammlung35-Linux")  # ↳ Proben mit geänderter Erkennung der Meldungen.
PROBE_TYPES.update(Nachbarmeldungenkern="Kern", Nachbarmeldungenspiel="Spiel")  # ↳ Trennt Tabelle, Folge und Angaben im Kern von der Liste unter Meldungen im Fenster.
EVIDENCE.update(Nachbarmeldungenkern="64 Sätze in acht Arten mit dem bisherigen Satz an erster Stelle, 15 fehlerhafte Tabellen abgewiesen, fünf Höfe mit Börse über zwei Jahre "
                "und Bloom World mit beweglichen und festen Preisen, 897 Meldungen mit Betrieb, Menge, Ware, Ort, Preisgrenze und Stückpreisen wie gebucht, jede genau ein Satz "
                "der Folge ihres Betriebs, keine Wiederholung vor dem Ende der Folge, häufigster Satz im ersten Jahr 17-mal statt 120-mal, gleich nach dem Laden, "
                "ohne Zufallszug, Buchung und Spielstandsfeld im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Nachbarmeldungenspiel="Alle 64 Sätze mit breitestem Betrieb und breitester Ware unter Meldungen in höchstens so vielen Zeilen wie der bisherige Satz ihrer Art, "
                "längste Meldung ungekürzt im Fenster „Meldung“, zwei Lieferungen eines Nachbarhofs mit verschiedenen Sätzen im Filter Handel, gleich nach dem Laden, "
                "Bedienregeln im Linux-Client ohne Bildausgabe")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.

# BP-105.06 und BP-012.05: Bei großer Schrift stehen alle Zeilen eines Absatzes in einem Grad, Ware und Menge im Bedarf der
# Dorfansicht bleiben zusammen. Das Fähnchen „Land zu kaufen“ steht auf dem Fensterpapier hell.
LOG.update(Absatzspiel="Sammlung35-Linux", Aussenflaechespiel="Sammlung35-Linux")  # ↳ Absatz- und Außenflächenprobe aus dem Sammellauf 35, Paket 17 lief als Fensteroptik17-Linux.
PROBE_TYPES.update(Absatzspiel="Spiel")  # ↳ Prüft Absätze im laufenden Spiel.
EVIDENCE.update(Absatzspiel="Bei 120 % Textgröße stehen Hinweis im Regenmesser und Hinweis der ausgeschalteten Börse in einem Grad und in so vielen Zeilen wie bei 100 %, bei 100 % bricht ein Absatz um wie Rows, der Brief der Talgeschichte wird größer und lässt die letzte seiner sieben Zeilen frei, ein Absatz in zwei von drei Zeilen bleibt zweizeilig, Ware und Menge im Bedarf der Dorfansicht bleiben zusammen im Linux-Client ohne Bildausgabe",  # ↳ Absätze in der Lesbarkeitsprobe.
                Aussenflaechespiel="Texte aller Flächen aus 30 Gegenden in Ansicht und Zeiger, Fähnchen erst nach dem Gang mit Lage am Zeiger und „Zur Fläche“, Kauf, Weg und Laden, Hingehen mit Schild am Ausgang und Speichern unterwegs, Heu für genau den angekündigten Erlös, danach bis morgen gesperrt, verpachtete Fläche ohne Gang mit nächster Pacht, Hofsuche und Bedienflächen ohne Überlagerung, Fähnchen zum Kauf in Legende, Auswahl und Kopf der Flächenansicht hell auf dem Fenster im Linux-Client ohne Bildausgabe")  # ↳ Fähnchen in der Außenflächenprobe.

# Bedienung, Paket 29: Versicherung und Hofübergabe der Hofkasse haben eigene Hilfethemen. F1 und Kurzhilfe erklären
# dort Police und Übergabe statt des Kredits (BP-136.01). Die neue Kernprobe und die erweiterten Clientproben stehen
# darum auf dem Sammellauf 35, das Paket selbst lief als Bedienung-Kassenhilfe-Linux.
LOG.update(Kassenhilfekern="Sammlung35-Linux", Hofuebergabespiel="Sammlung35-Linux", Frostversicherungswahl="Sammlung35-Linux")  # ↳ Kernprobe der Themen und beide Clientproben mit F1 aus einem Lauf.
PROBE_TYPES.update(Kassenhilfekern="Kern")  # ↳ Themen, Folgen und Einträge prüft der Kern.
EVIDENCE.update(Kassenhilfekern="Versicherung und Hofübergabe mit eigenem Thema, Weg in die Hofkasse und erstem Schritt auf der Seite, Folgen mit dem Anteil der Police ohne Hagel und den Grenzen der Übergabe, Suchwörter und Einträge unter Möglichkeiten auf drei Höfen ohne Änderung am Spielstand im Linux-Kern",  # ↳ Nennt den Umfang der neuen Probe.
                Hofuebergabespiel="Hofkasse → Kassenstand → Hofübergabe und Hofsuche mit Kurzhilfe, F1 und Esc auf der Seite, Sperren, Abbruch, Laden vor der Bestätigung, Bestätigung, Chronik und langem Namen ohne Kürzung, volle Gegenüberstellung mit Steuern und Tieren ohne Kürzung",  # ↳ Die Übergabeprobe prüft jetzt auch die Hilfe der Seite.
                Frostversicherungswahl="Hofkasse mit Kurzhilfe, F1 und Esc auf der Seite Versicherung, Wahl bei großer Schrift, Kündigung vor dem ersten Beitrag und Grunddeckung")  # ↳ Die Versicherungsprobe prüft jetzt auch die Hilfe der Seite.

# BP-088.06: Mitmachen beim Jahreszeitenfest. Je Fest eine Aufgabe aus TalCore/Festbeitraege.psv, Gang zum Festplatz mit
# Ware aus dem Hoflager, Freundschaft ohne Geld, Festbuch in der Hofchronik und eigenes Fenster. Dorfleben, Hilfe und
# Fensterhilfe nennen die Aufgabe oder das Fenster mit, darum stehen ihre Arten auf demselben Lauf. Nach der Sammellandung 33
# folgt die Aufgabe in der Hofpost dem Programmpunkt des Dorfkalenders (BP-088.08), der Sammellauf 35 prüft beides.
LOG.update(Mitmachenkern="Sammlung35-Linux", Mitmachenspiel="Sammlung35-Linux",  # ↳ Aufgabe und Fenster aus dem Sammellauf 35,
           Dorflebenkern="Sammlung35-Linux", Dorflebenspiel="Sammlung35-Linux",  # ↳ Hofpost am Vorabend mit Programmpunkt und Aufgabe, Verweis im Dorfkalender,
           Fensterhilfespiel="Sammlung35-Linux", Hilfezielspiel="Sammlung35-Linux")  # ↳ F1 im Fenster und das neue Hilfethema aus demselben Lauf. Fensteroptikspiel liest dieselbe Zeile „OK HILFEZIELE“ und bleibt darum auf seinem älteren Lauf.
PROBE_TYPES.update(Mitmachenkern="Kern", Mitmachenspiel="Spiel")  # ↳ Trennt Tabelle, Sperren, Buchung und Festbuch im Kern vom Fenster und den Einstiegen im Client.
EVIDENCE.update(Mitmachenkern="Tabelle mit vier Aufgaben, Probenhof ohne Dorfplatz, Hofpost am Vorabend, Sperren vor Beginn, ohne Ware, am Rand mit Weg und nach dem Ende, "
                "Wahl der besten Güte, Speichern und Laden mitten im Gang, Ware wie ein Geschenk ohne Geld, Freundschaft für alle vier Haushalte, Hofchronik, "
                "kein zweites Mitmachen auch nach dem Laden, Fest ohne Teilnahme ohne Spur, Kürbiswiegen mit Gewicht und Platz, acht abgewiesene Festbücher "
                "und der Preisschutz mit Vorschau, Gang nach Laden, Buchung erst am Festplatz und drei ungültigen Gängen im Linux-Kern",  # ↳ Umfang von Kernprobe und Preisschutz.
                Mitmachenspiel="Zeilen aller vier Aufgaben mit der längsten Gabe, Hofpost am Vorabend, Fenster mit Sperrgrund vor dem Fest, leeres Festbuch, Zeigen, F1 und "
                "Weg zur Freundschaft, Sperre bis 14 Uhr und ohne Ware, Wahl des Kerns vor dem Klick, Gang zum Festplatz mit Ware und Freundschaft ohne Geld, Mitgemacht, "
                "Festbuch, Dorfkalender, Hofsuche und Hofrat als Einstiege im Linux-Client ohne Bildausgabe",  # ↳ Umfang der Spielprobe.
                Fensterhilfespiel="F1 in Talgeschichte, Dorfkalender, Dorfprojekt, Beim Fest mitmachen, Freunde im Dorf, Börse, Nachbarhöfe, Umland, Mischkultur, Sitzplatzberatung, "
                "Wetterstation, Regenmesser, Bodenarten, Ortsentwicklung, Betrieb, Landkarte und Hausbau nach dem Sprung aus der Hilfe auf zwei Höfen mit zwei Schrift- und "
                "Fenstergrößen, an einem frischen Beet und im Betrieb über seine Taste, Sprung aus der Hilfe in die Ego-Ansicht mit eigenem Thema auf beiden Höfen im Linux-Client ohne Bildausgabe",  # ↳ Mit Dorfprojekt und Mitmachen.
                Dorflebenkern="Katalog, Feste am Schautag, Planung der Spielleitung mit Ablehnungsgründen, Nachfrage am Termintag, Hofpost mit der Festaufgabe am Vorabend, Talbote, Gästetag, "
                "Haushalte auf eigenen Zellen, Speichern und Laden auf dem Weg zum Platz, Dorfrat über vier Wochen, Aufbau auf drei Dorfplänen, Markttag bei Regen "
                "einmal verlegt mit denselben Waren, großes Fest nach 60 verkauften Stück mit Festtafel und dritter Ware, stilles nach Dürre ohne Girlanden, "
                "Dank bei 30 Stück wie gewohnt, Laden bytegenau und abgewiesene Kalender und Festformen im Linux-Kern")  # ↳ Die Hofpost am Vorabend nennt die Festaufgabe.

# BP-012.06: Nachbarorte erinnern sich an den Hof. Ein vierter Kreis „dorf“ im gemeinsamen Gedächtnis mit acht Anlässen aus
# den Handelsgängen, der Preis im Ort höchstens 6 % anders, Stimmung und Satz in Auswahl und Dorfansicht. Das Paket ändert
# Preis und Abrechnung der Handelsgänge, Katalog und Kreise des Gedächtnisses, Auswahl und Dorfansicht samt Zeiger der Läden.
# Darum stehen Dörfer, Wünsche und das Gedächtnis der Menschen im Tal auf demselben Lauf wie der Fuhrmann (BP-012.07).
LOG.update(Dorfgedaechtniskern="Sammlung36-Linux", Dorfgedaechtnisspiel="Sammlung36-Linux",  # ↳ Ein Lauf für das Gedächtnis der Orte,
           Nachbardorfkern="Sammlung36-Linux", Nachbardorfspiel="Sammlung36-Linux",  # ↳ für Handel und Dorfansicht,
           Dorfwunschkern="Sammlung36-Linux", Dorfwunschspiel="Sammlung36-Linux",  # ↳ den Wunsch der Woche
           Gedaechtniskern="Sammlung36-Linux", Gedaechtnisspiel="Sammlung36-Linux")  # ↳ und das Gedächtnis mit vier Kreisen.
PROBE_TYPES.update(Dorfgedaechtniskern="Kern", Dorfgedaechtnisspiel="Spiel")  # ↳ Trennt Anlässe, Wirkung, Spielstand und Preisschutz von der Bedienprobe.
EVIDENCE.update(Dorfgedaechtniskern="Acht Arten im Kreis dorf, Höfe ohne Dorfleben unverändert, drei Gänge in dasselbe Dorf mit erstem Besuch, Premiumware, Ware kurz vor dem Verderb, Stammgast, drei Waren, Markttag und vier Wochen Pause, Wirkung erst ab dem nächsten Morgen mit genau den Prozentpunkten im Stückpreis, Geld wie angekündigt, Stimme des Orts, Wunsch der Woche hebt die Haltung, Speicherbedarf und fünf falsche Speicherteile abgelehnt, im Preisschutz fünf Vorschauen ohne Wirkung, derselbe Gang nach Laden gleich und höchstens 6 % Abstand im Linux-Kern",  # ↳ Kernprobe und Preisschutz.
                Dorfgedaechtnisspiel="Texte aller Orte aus 30 Gegenden mit jeder Stimmung, jedem Satz und jeder Ware, Laden ohne Warengruppe, ohne Dorfleben nach dem Gang nichts, Gang über „Losgehen“ mit genauem Erlös, am selben Tag nur der Hinweis, am nächsten Morgen Stimmung in der Auswahl und neben dem Namen, Satz und Erinnerungen im Streifen, Preis in der Liste wie im Kern und Bedienflächen ohne Überlagerung im Linux-Client ohne Bildausgabe",  # ↳ Bedienprobe.
                Gedaechtniskern="26 Arten in vier Kreisen mit Verfall in Tausendstel Punkten, Höfe ohne Dorfleben unverändert, Gegenproben beim Laden, sechs neue Erinnerungen je Person und Tag, Wirkung ab dem nächsten Morgen auf Gebot, Aufschlüsselung und Haustür, frischer gegen alten Vorfall, echte Anlässe an Hofstand, Vorrat, Absage, Lieferverträgen und Angestellten, Lieferbeschwerde in relations.talk und market.counter bis zur nächsten Übergabe, Aussprache, getrenntes Löschen und zehn Spieljahre Speicherbedarf je Person")  # ↳ Seit BP-012.06 mit dem Kreis der Orte.

# BP-012.07: Der Fuhrmann bringt Ware in die Orte. Bis zu 48 Stück gegen Fuhrlohn, einmal am Werktag, Abrechnung über
# dieselbe SettleTown wie der Gang, Rückkehr als Karte der Hofpost mit einem Satz aus Fuhrmann.psv. Das Paket ändert
# Abrechnung und Sperren der Handelsgänge, Dorfansicht, Karte und Liste der Hofpost und die Hilfe zur Landkarte. Dörfer,
# Wünsche und Gedächtnis der Orte stehen mit BP-012.06 schon auf diesem Lauf, dazu kommen die Liste der Hofpost und die Fensterhilfe.
LOG.update(Fuhrmannkern="Sammlung36-Linux", Fuhrmannspiel="Sammlung36-Linux",  # ↳ Ein Lauf mit dem Gedächtnis der Orte für den Fuhrmann,
           Hofpostgruppe="Sammlung36-Linux",  # ↳ die Liste der Hofpost
           Fensterhilfekern="Sammlung36-Linux", Fensterhilfespiel="Sammlung36-Linux")  # ↳ und die Hilfe zur Landkarte.
PROBE_TYPES.update(Fuhrmannkern="Kern", Fuhrmannspiel="Spiel")  # ↳ Trennt Regeln, Abrechnung, Spielstand und Preisschutz von der Bedienprobe.
EVIDENCE.update(Fuhrmannkern="46 Sätze in elf Anlässen, Fuhrmann oder Fuhrfrau je Startwert fest, volle Fuhre mit 48 Stück in die Kleinstadt mit Fuhrlohn nach Stunden und Stück vorab als laufende Kosten, Preise und Dauer wie zu Fuß, zugleich ein Gang in ein anderes Dorf, Rückkehr zur angekündigten Minute mit genau dem Erlös der Vorschau, Meldung mit Satz zum Anlass nur am Fahrtag als Karte, danach kein Gang mehr in diesen Ort, Erinnerung des Orts am nächsten Morgen, Sperren für Dämmerung, Rückkehr nach Mitternacht, Kasse, Sonntag und zweite Fahrt, Tagesende vor der Rückkehr, neun falsche Speicherteile abgelehnt, im Preisschutz eine Vorschau ohne Wirkung und dieselbe Fuhre nach dem Laden gleich im Linux-Kern",  # ↳ Kernprobe und Preisschutz.
                Fuhrmannspiel="Texte aller Orte aus 30 Gegenden mit Fuhrmann und Fuhrfrau, jedem Satz, spätester Rückkehr und größten Beträgen in Schaltflächen, Hinweisen, Zeigern, Meldungen und Karte der Hofpost, Wechsel zur Fuhre und zurück zu Fuß mit bleibender Auswahl, voller Wagen über die Mengenzahl, Fuhre schicken mit genau dem gezeigten Fuhrlohn, danach Gang dorthin gesperrt, Fuhre am Zeiger der Karte, Rückkehr mit genauem Erlös, Karte der Hofpost mit Satz nach früheren Karten, Ansehen und Verweis der Hofpost öffnen den Ort, Bedienflächen ohne Überlagerung im Linux-Client ohne Bildausgabe")  # ↳ Bedienprobe.

# Tagessätze im Wechsel mit dem Tagesplan (BP-058.18 mit BP-058.15). 44 eigene Sätze zu Arbeit, Winter und Ruhetag.
# Kern und Fenster von Tagesablauf und Freundschaft stehen auf dem Sammellauf 36, das Paket lief als Tagessaetze-Linux.
LOG.update(Tagesablaufkern="Sammlung36-Linux", Tagesablaufspiel="Sammlung36-Linux", Freundschaftkern="Sammlung36-Linux", Freundschaftspiel="Sammlung36-Linux")  # ↳ Tagesplan, eigene Sätze und Fenster aus einem Lauf.
EVIDENCE.update(Tagesablaufkern="Vier Dörfer mit eigenem Plan je Person, Leon am Stand mit Hanna als Kundin, Mehlrunde mit Korb, Café mit Bedienung vor der Tür, Auskunft der Figuren gleich dem angezeigten Plan, Regen, Schnee, Winter, Ruhetag, "
                "Markttag und Wanderhändler mit eigener Zeile, Vorrang der Dorfplanung, ältere Dörfer ohne Plan, Speichern alle zehn Minuten und gleiche Pläne nach dem Laden, "
                "sechs Wochen Plan und eigene Sätze im Wechsel mit allen Sätzen zu Arbeit und Ruhetag, gleich nach dem Laden, mit Kurze Wege der Plan, zwei Winterwochen ohne Satz aus dem übrigen Jahr",  # ↳ Kernprobe mit den Tagessätzen.
                Tagesablaufspiel="Leons Stand im Bild und nach Ladenschluss abgebaut, Jonas mit Korb, Zeile Jetzt in Freunde im Dorf, Tagesablauf in drei Hausansichten, nächster Weg auf der Personenkarte, Ruhetag ohne Stand, "
                "Flächen ohne Überlagerung und Ansehen ohne Änderung am Spielstand",  # ↳ Clientprobe unverändert auf dem neuen Lauf.
                Freundschaftkern="Begegnung, Plaudern, Modellwahl unter erlaubten Zeilen, eigene Stimme mit 212 Sätzen in 21 Anlässen samt dem eigenen Tag, je Person und Anlass mindestens zwei im Wechsel und kein Satz bei zwei Personen, "
                "ein Beet in der Einzahl, Erinnerung eines Haushalts als eigene Zeile ab dem Morgen danach mit gleichen Punkten und ohne Dorfleben keine, Geschenke als Eigenverbrauch, fremder Geburtstag erst bei der Person, "
                "Eingemachtes aus einer Abneigung, Briefe je Stufe, Nachlassen und Laden, Tipp vom Wochenmarkt ohne Verb für Möhre und Heidelbeeren im Linux-Kern",  # ↳ Kernprobe mit den neuen Sätzen.
                Freundschaftspiel="Hofsuche, Personenkarte, Hofpost, Hingehen samt Sperre mit dem Grund des Kerns während des Mähens, Plaudern, Geschenk, Modellwahl, kurze Platzhalter auf Stufe Fremd "
                "und alle 212 eigenen Sätze samt Punkten in drei Zeilen im Seitenfenster Freunde im Dorf ohne Bildausgabe")  # ↳ Fenstermessung mit den Sätzen zum eigenen Tag.

# Mehr eigene Sätze beim Plaudern (BP-058.15). 104 neue Sätze für Wetter, Jahreszeit, Hof und Einkauf, zusammen 316.
# Kern und Fenster der Freundschaft stehen wie der Tagesablauf auf dem Sammellauf 36, das Paket lief als Plaudersaetze-Linux.
LOG.update(Freundschaftkern="Sammlung36-Linux", Freundschaftspiel="Sammlung36-Linux")  # ↳ Zählung und Fenstermessung der Sätze aus einem Lauf.
EVIDENCE.update(Freundschaftkern="Begegnung, Plaudern, Modellwahl unter erlaubten Zeilen, eigene Stimme mit 316 Sätzen in 21 Anlässen samt dem eigenen Tag, je Person und Anlass mindestens zwei im Wechsel und kein Satz bei zwei Personen, "
                "alle Regensätze der Mühle an ebenso vielen Regentagen, ein Beet in der Einzahl, Erinnerung eines Haushalts als eigene Zeile ab dem Morgen danach mit gleichen Punkten und ohne Dorfleben keine, "
                "Geschenke als Eigenverbrauch, fremder Geburtstag erst bei der Person, Eingemachtes aus einer Abneigung, Briefe je Stufe, Nachlassen und Laden, Tipp vom Wochenmarkt ohne Verb für Möhre und Heidelbeeren im Linux-Kern",  # ↳ Kernprobe mit den neuen Sätzen.
                Freundschaftspiel="Hofsuche, Personenkarte, Hofpost, Hingehen samt Sperre mit dem Grund des Kerns während des Mähens, Plaudern, Geschenk, Modellwahl, kurze Platzhalter auf Stufe Fremd "
                "und alle 316 eigenen Sätze samt Punkten in drei Zeilen im Seitenfenster Freunde im Dorf ohne Bildausgabe")  # ↳ Fenstermessung mit allen Sätzen.

# BP-105.02: Platten nebeneinander stehen in einem Grad, Regenstation und Zonenfenster bei 100 % in 16 Punkten.
LOG.update(Reihenspiel="Sammlung36-Linux")  # ↳ Reihenprobe aus dem Sammellauf 36, Paket 18 lief als Fensteroptik18-Linux.
PROBE_TYPES.update(Reihenspiel="Spiel")  # ↳ Prüft Reihen im laufenden Spiel.
EVIDENCE.update(Reihenspiel="In 24 Seitenfenstern stehen bei 100 und 120 % Textgröße alle einzeiligen Platten einer Reihe im kleinsten eigenen Grad der Reihe, auch in Reihen, deren Platten für sich zwei Grade hätten, Regenstation und Zonenfenster stehen bei 100 % in 16 Punkten, die Regelprüfung meldet dabei nichts Neues im Linux-Client ohne Bildausgabe")  # ↳ Reihen in der Lesbarkeitsprobe.

# Bedienung, Paket 30: Übersicht, Betriebsregeln und Ursachen im Hofbuch haben eigene Hilfethemen. F1 und Kurzhilfe
# erklären dort die Seite statt des Zeitvergleichs, die Hofsuche findet alle drei (BP-136.01). Die neue Kernprobe und
# die erweiterten Clientproben stehen darum auf dem Sammellauf 36, das Paket selbst lief als Bedienung-Hofbuchhilfe-Linux.
LOG.update(Hofbuchhilfekern="Sammlung36-Linux", Lagespiel="Sammlung36-Linux", Absatzblick="Sammlung36-Linux", Regelspiel="Sammlung36-Linux", Ursachspiel="Sammlung36-Linux", Warumspiel="Sammlung36-Linux")  # ↳ Kernprobe der Themen und die Clientproben mit F1 und Kurzhilfe aus einem Lauf.
PROBE_TYPES.update(Hofbuchhilfekern="Kern")  # ↳ Themen, Folgen und Einträge prüft der Kern.
EVIDENCE.update(Hofbuchhilfekern="Übersicht, Betriebsregeln und Ursachen mit eigenem Thema, Weg über die Übersicht und erstem Schritt auf der Seite, neun Zeilen der Übersicht, höchstens zwölf Regeln, Kasse und Vertrag nur mit Meldung und acht Warum-Fragen wie im Kern, Suchwörter und Einträge unter Möglichkeiten auf drei Höfen ohne Änderung am Spielstand im Linux-Kern",  # ↳ Nennt den Umfang der neuen Probe.
                Lagespiel="Hofbuch → Übersicht mit Kurzhilfe, F1 und Esc auf der Seite und im leeren Absatz, Hofsuche öffnet Übersicht, Regeln und Ursachen, neun Zeilen mit ihren Zielen, Sprünge zu Beet, Person, Lieferplan und Liefervertrag, Lesen ohne Wirkung im Linux-Client ohne Bildausgabe",  # ↳ Die Übersichtsprobe prüft jetzt auch Hilfe und Hofsuche.
                Absatzblick="Erwartete Ernte je Güte und Preis mit Kurzhilfe zum Vergleich, Rückkehr und leere Liste im Hofbuch",  # ↳ Der Absatz mit Ernte nennt in der Kurzhilfe den Vergleich.
                Regelspiel="Kurzhilfe, F1 und Esc auf der leeren Regelseite und Kurzhilfe unter Vorschläge, Anlegen, Meldung, Vorschläge, Kostenlimit und Laden im Linux-Client ohne Bildausgabe",  # ↳ Die Regelprobe prüft jetzt auch die Hilfe.
                Ursachspiel="Kurzhilfe, F1 und Esc auf der leeren Ursachenseite, Beete wie im Kern, Pflanzenverlauf und Rückweg im Linux-Client ohne Bildausgabe",  # ↳ Die Ursachenprobe prüft jetzt auch die Hilfe.
                Warumspiel="Reiter Betrieb mit eigener Kurzhilfe, Antworten wie im Kern, Sprünge mit Rückweg, gemerkte Frage und Bedienflächen")  # ↳ Die Warum-Fragen nennen in der Kurzhilfe den Schritt dort.

# BP-094.22: Das sechste Jahr der Talgeschichte. Nach Kapitel 20 vier Kapitel mit zwölf verschiedenen Maßen, darunter die
# Gartenterrasse, zwei Medaillen an einem Schautag und die Herzensfreundschaft. Katalog, Ablauf, Fenster, Kapitelfolge und das
# Ende des fünften Jahres ändern sich mit, darum ziehen ihre Arten auf denselben Lauf.
LOG.update(Sechstesjahrkern="Sechstesjahr-Linux", Sechstesjahrspiel="Sechstesjahr-Linux",  # ↳ Neue Arten des sechsten Jahres.
           Fuenftesjahrkern="Sechstesjahr-Linux", Fuenftesjahrspiel="Sechstesjahr-Linux", Viertesjahrspiel="Sechstesjahr-Linux",  # ↳ Das fünfte Jahr endet mit der Meldung zu Kapitel 21, die Übersicht hat vier Abschnitte.
           Geschichtekern="Sechstesjahr-Linux", Geschichtespiel="Sechstesjahr-Linux", Geschichtefolgespiel="Sechstesjahr-Linux")  # ↳ Katalog, Ablauf, Fenster und Kapitelfolge mit 24 Kapiteln.
PROBE_TYPES.update(Sechstesjahrkern="Kern", Sechstesjahrspiel="Spiel")  # ↳ Trennt Kapitel und Maße im Kern von Übersicht, Texten und Bauweg im Fenster.
EVIDENCE.update(Sechstesjahrkern="Meldung nach Kapitel 20 mit acht von zwölf Anliegen des fünften Jahres und dem Beginn von Kapitel 21, 45 verkaufte Stück, Gartenterrasse über den regulären Bau, "
                "zwei Medaillen an einem Schautag, Honig, Wolle und Milch über die Tiere des vierten Jahres, Herzensfreundschaft mit Hanna über ein echtes Gespräch, vier Streifzüge, "
                "acht Anliegen im sechsten Jahr und Schluss nach Kapitel 24 im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Sechstesjahrspiel="Übersicht in vier Abschnitten mit Sperre am Rand, Briefe, Titel und Aufgaben des sechsten Jahres und Wartetext vor Kapitel 21 ungekürzt, "
                "Zeigen bei der Gartenterrasse zur Bauplanung ohne Kauf im Linux-Client ohne Bildausgabe",  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.
                Fuenftesjahrkern="Meldung nach Kapitel 16 mit acht von zwölf Anliegen des vierten Jahres und dem Beginn von Kapitel 17, alte Mühlenstelle, Weinbergmauern und Fischerhütte über reguläre Streifzüge, "
                "Köhlerplatz aus dem vierten Jahr mit dem Brief erfüllt, vier Freundschaften über echte Gespräche mit der Stufe im Stand, acht Anliegen im fünften Jahr "
                "und Meldung nach Kapitel 20 mit dem Beginn von Kapitel 21 im Linux-Kern",  # ↳ Das fünfte Jahr endet nicht mehr mit dem Schluss der Geschichte.
                Fuenftesjahrspiel="Dritter von vier Abschnitten der Übersicht mit Pfeilen zu beiden Nachbarn, Briefe, Titel und Aufgaben des fünften Jahres und Wartetext vor Kapitel 17 ungekürzt, "
                "Zeigen bei einem Ort ins Umland und bei einer Freundschaft zu den Freunden im Dorf im Linux-Client ohne Bildausgabe",  # ↳ Die Übersicht hat seit BP-094.22 vier Abschnitte.
                Viertesjahrspiel="Übersicht in vier Abschnitten mit Pfeilen und Sperrgrund am Rand, Überschriften und Texte des vierten Jahres ungekürzt, Zeigen beim Streifzug ins Umland im Linux-Client ohne Bildausgabe",  # ↳ Die Übersicht hat seit BP-094.22 vier Abschnitte.
                Geschichtekern="Katalog mit vierundzwanzig Kapiteln und 72 Anliegen, Ablauf mit Dank, Überspringen, Verfall und Abschluss nach dem sechsten Jahr, Jahreszeitlänge, älterer Hof, "
                "21 abgewiesene veränderte Spielstände, zwei gespielte Höfe und ein Weg zu jedem Anliegen")  # ↳ Nennt den neuen Umfang des Katalogs.

# BP-137.03: Wechselnde Sätze der täglichen Hinweise. 72 Zeilen aus TalCore/Warnungen.psv für die sechs häufigsten Hinweise der
# Hofpost. Die Proben der Warnungen lesen nur noch die fünf Warnungen, der Einstieg, das Personal mit Ernte und Schichtende
# und die Schichtzeit erwarten den Satz des Tages, darum ziehen ihre Arten mit auf den Lauf.
LOG.update(Hinweisekern="Hinweise-Linux", Hinweisespiel="Hinweise-Linux", Warnungenkern="Hinweise-Linux", Warnungenspiel="Hinweise-Linux",
           Einstiegkern="Hinweise-Linux", Personalkern="Hinweise-Linux", Dorfkartekern="Hinweise-Linux", Gartentischkern="Hinweise-Linux")  # ↳ Neue Arten und die geänderten Proben aus einem Lauf.
PROBE_TYPES.update(Hinweisekern="Kern", Hinweisespiel="Spiel")  # ↳ Trennt Tabelle, Folge und Hofpost im Kern von Karte und Posteingang im Fenster.
EVIDENCE.update(Hinweisekern="72 Zeilen für sechs Hinweise mit Wortregeln je Hinweis, Einzahl neben Mehrzahl, erster Satz wie bisher, jede Zeile an erster Stelle erreichbar, "
                "200 verschiedene Folgen auf 200 Höfen, Wasser an drei Morgen erst zu einem, dann zu zwei Beeten, Erntereife, letzter Tag und Verderb, zwei Schichten am selben Morgen "
                "mit verschiedenen Sätzen und Schichtende, derselbe Text über den Tag, gleich nach dem Laden, ohne Zufallszug und Buchung im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Hinweisespiel="Alle 72 Zeilen in Mehrzahl und Einzahl und die Schichtsätze mit jedem Namen aus Personal.psv in zwei Zeilen der Karte und des Posteingangs, Gegenprobe mit "
                "doppeltem Hinweis, Erntereife mit Karte und Posteingang, Schichtbeginn im Posteingang im Linux-Client ohne Bildausgabe")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.

# Neues im sechsten Jahr (BP-065.30, BP-087.01, BP-087.03, BP-088.08, BP-094.21): eigene Anlässe, Echos, Nachrichten, Sätze
# des Dorfkalenders, Sonderpreise und Leute der Dorfschau für das sechste Jahr der Talgeschichte. Tabellen, Wahl und Anzeige
# ändern sich mit, Wetterlage und Dorfleben liegen in denselben Dateien, die Dorfschau im Kern liest dieselben Felder.
LOG.update(Anlasskern="Sechstesjahr-Inhalte-Linux", Anlassspiel="Sechstesjahr-Inhalte-Linux", Echokern="Sechstesjahr-Inhalte-Linux", Echospiel="Sechstesjahr-Inhalte-Linux",  # ↳ Anlässe und Echos aus einem Lauf.
           Dorfnachrichtenkern="Sechstesjahr-Inhalte-Linux", Dorfnachrichtenspiel="Sechstesjahr-Inhalte-Linux", Wetterlagekern="Sechstesjahr-Inhalte-Linux", Wetterlagespiel="Sechstesjahr-Inhalte-Linux",  # ↳ Jüngster Lauf, der VillageNews.cs ändert.
           Dorfkalenderkern="Sechstesjahr-Inhalte-Linux", Dorflebenkern="Sechstesjahr-Inhalte-Linux", Dorflebenspiel="Sechstesjahr-Inhalte-Linux",  # ↳ Dorfkalender mit der Spielprobe des Dorflebens.
           Mitbewerberkern="Sechstesjahr-Inhalte-Linux", Mitbewerberspiel="Sechstesjahr-Inhalte-Linux", Chronikkern="Sechstesjahr-Inhalte-Linux",  # ↳ Mitbewerber, Sonderpreise und die Dorfschau im Kern.
           Warnungenspiel="Sechstesjahr-Inhalte-Linux", Hinweisespiel="Sechstesjahr-Inhalte-Linux")  # ↳ Erster Lauf nach der Korrektur der beiden Clientproben ohne Nullwarnungen.


def neuer_beleg(kind, old, new):  # ↳ Ersetzt einen Teil eines Belegtexts und bricht ab, wenn er fehlt.
    require(EVIDENCE[kind].count(old) == 1, 'Belegtext ' + kind)  # ↳ Ein veralteter Text fällt sofort auf.
    EVIDENCE[kind] = EVIDENCE[kind].replace(old, new)  # ↳ Nur die genannten Zahlen und Jahre ändern sich.


neuer_beleg("Anlasskern", "384 Anlässe für vier Betriebe, neue bis ins fünfte Jahr", "416 Anlässe für vier Betriebe, neue bis ins sechste Jahr")  # ↳ 32 Anlässe des sechsten Jahres.
neuer_beleg("Echokern", "251 Sätze für vier Betriebe, neue bis ins fünfte Jahr", "264 Sätze für vier Betriebe, neue bis ins sechste Jahr")  # ↳ 13 Echos des sechsten Jahres.
neuer_beleg("Echospiel", "alle 251 Sätze mit Ort", "alle 264 Sätze mit Ort")  # ↳ Jedes Echo in zwei Zeilen der Spalte.
neuer_beleg("Dorfnachrichtenkern", "360 Sätze an acht Orten, an jedem Ort neue bis ins fünfte Jahr", "409 Sätze an acht Orten, an jedem Ort neue bis ins sechste Jahr")  # ↳ 49 Nachrichten des sechsten Jahres.
neuer_beleg("Dorfnachrichtenspiel", "alle 360 Sätze", "alle 409 Sätze")  # ↳ Jede Nachricht in zwei Zeilen der Spalte.
neuer_beleg("Dorfkalenderkern", "88 Sätze, 48 Anlässe für Markttag und Wanderhändler und 40 Programmpunkte für vier Feste, jede Art in jeder ihrer Jahreszeiten und jedem Jahr bis zum fünften",
            "105 Sätze, 57 Anlässe für Markttag und Wanderhändler und 48 Programmpunkte für vier Feste, jede Art in jeder ihrer Jahreszeiten und jedem Jahr bis zum sechsten")  # ↳ 17 Sätze des sechsten Jahres.
neuer_beleg("Dorflebenspiel", "alle 88 Sätze", "alle 105 Sätze")  # ↳ Jeder Satz auch in der längsten Meldung.
neuer_beleg("Mitbewerberkern", "27 Leute und 40 Sonderpreise", "30 Leute und 48 Sonderpreise")  # ↳ Drei Leute und acht Preise des sechsten Jahres.
neuer_beleg("Mitbewerberkern", "ab dem fünften 79,8 Punkte mit 31 % Gold,", "ab dem fünften 79,9 Punkte mit 32 % Gold, im siebten Jahr dieselben Stücke wie im fünften,")  # ↳ Die Stärke wächst nur bis zum fünften Jahr.
neuer_beleg("Mitbewerberspiel", "alle 40 Karten", "alle 48 Karten")  # ↳ Jede Karte am Vorabend im Fenster „Meldung“.

# Spiellogik beim Durchspielen, Paket 21: Zähltexte bei einem Stück in Imkerei, Teich, Hofrat, Zuchtbuch, Obstbau,
# Kompostecke, Tierställen, Morgenrunde, Saatbedarf, Routenplanung, Betriebsübersicht und Hofküche (BP-105.06).
LOG.update(Zaehlbetriebkern="Spiellogik21-Linux", Lesbarspiel="Spiellogik21-Linux", Abfuellkern="Spiellogik21-Linux", Stallkern="Spiellogik21-Linux", Lagekern="Spiellogik21-Linux", Baumobstkern="Spiellogik21-Linux")  # ↳ Zähltexte am Hof, Lesbarkeit, Abfüllen, Stall, Betriebsübersicht und Baumobst aus einem Lauf.
EVIDENCE.update(Zaehlbetriebkern="4 m² Radieschen ohne Saat: Die Aussaat nennt „Für 4 m² brauchst du 1 Portion, 0 frei.“, mit genau einer Portion gelingt sie. Gegenprobe ohne Korrektur: „1 Portionen“. Am Hof stehen ein Beet, ein Lagerplatz, eine Ladung, ein Glas, eine Wachsplatte, eine Kerze, ein Fisch, eine Linie, eine Hofsorte, eine Saatportion, eine Frucht, ein gefallener Apfel und eine Portion Kompost in der Einzahl.")  # ↳ Ergänzt den Nachweis aus Spiellogik21-Linux.
EVIDENCE.update(Lesbarspiel="Zahl und Einheit in Wörtern, Zeilen der Spielschrift und Kurzangaben, Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe, eigene Erklärungen unter Mehr und in der Kartenansicht für alle Einträge, Kompass in Worten mit Drehung, Zähltexte in der Einzahl mit „1 Beet“ und „Mira · 1 Weg“ im Handel, Kurzfassung am Satzende und vor dem Trenner, Namensliste mit gezähltem Rest, Packungsangabe in Gramm und Millilitern, Bodenreserve auch unter Glas und bei Regen mit Wert, letzte Zeile eines Absatzes ohne einzelnes Wort, Kopfleiste und lange Meldungen in gleichbleibender Größe, lange Titel im Inspektor in zwei Zeilen, Zeilen in Fenstern ohne Kleinstschrift, Einheiten in Versalzeilen, Trenner „·“ und „/“ nie am Rand einer umbrochenen Zeile, Zähltexte von Kompostecke, Hühnerstall, Offenstall, Teich, Zuchtbuch, Hofrat, Morgenrunde, Saatbedarf, Katalog und Routenplanung bei einem Stück in der Einzahl, im Linux-Client ohne Bildausgabe")  # ↳ Ergänzt den Nachweis aus Spiellogik21-Linux.

# BP-066.13: Stimmen der Kundschaft. Am Hofstand und an der Haustür sagt jeder Haushalt in einem Satz aus TalCore/Kundenstimmen.psv,
# wie er den Preis findet. Stimmung und Grund folgen aus derselben Rechnung wie Gebot und Haustürpreis, das Stimmenbuch hält zwei Wochen.
# Die Hilfe zum Dorfhandel nennt den neuen Reiter, darum stehen auch die Hilfeziele auf demselben Lauf. Fensteroptikspiel liest dieselbe
# Zeile „OK HILFEZIELE“ und bleibt deshalb auf seinem Lauf.
LOG.update(Kundenstimmenkern="Kundenstimmen-Sammlung35-Linux", Kundenstimmenspiel="Kundenstimmen-Sammlung35-Linux", Hilfezielspiel="Kundenstimmen-Sammlung35-Linux")  # ↳ Kern, Preisschutz, Client und Hilfe aus einem Lauf.
PROBE_TYPES.update(Kundenstimmenkern="Kern", Kundenstimmenspiel="Spiel")  # ↳ Trennt Tabelle, Regeln, Stimmenbuch und Preisschutz im Kern von Karten, Haustür und Dorfhandel im Client.
EVIDENCE.update(Kundenstimmenkern="Tabelle mit 141 Sätzen nach Ort, Stimmung, Grund und Haus, 13 Lagen und 13 Gründe ohne Zufall, Haustür nach Aufschlag, "
                "480 Preise über, an und unter dem Gebot ohne zufriedenen Satz über der Zahlungsbereitschaft, Schwellen wie im Gedächtnis, Spielstand unverändert, "
                "Zusage und Übergabe an der Haustür mit Satz in Meldung und Stimmenbuch, Wochenblick über zwei Wochen, elf abgewiesene Stimmenbücher "
                "und der Preisschutz mit vier Vorschauen ohne Wirkung, Zusage nach Laden und Geboten, Nachfrage, Haustürpreis und Kasse mit und ohne Stimmenbuch im Linux-Kern",  # ↳ Umfang von Kernprobe und Preisschutz.
                Kundenstimmenspiel="Alle Sätze an Karte, Haustür und Dorfhandel ohne Kürzung, Karten ohne Vorgabe und über der Zahlungsbereitschaft wie im Kern, "
                "Satz an der Haustür im Haushaltsbuch, Zusage mit dem Satz der Karte in Meldung und Stimmenbuch, Hofsuche, Reiter „Stimmen zum Preis“ und Wochenblick vor "
                "und nach dem Laden, große Schrift und Ansehen ohne Wirkung im Linux-Client ohne Bildausgabe")  # ↳ Umfang der Spielprobe.

# BP-066.14: Wechselnde Anlässe der Marktmeldungen. 134 Sätze aus TalCore/Boersenanlaesse.psv in 14 Arten. Die Probe der Börse
# vergleicht mit dem Satz des Zieltags, die Hofpost nennt Anlass und Kurs, darum ziehen Börse und Hofpost mit auf den Lauf.
LOG.update(Boersenanlaessekern="Boersenanlaesse-Linux", Boersenanlaessespiel="Boersenanlaesse-Linux", Boersekern="Boersenanlaesse-Linux",
           Boersespiel="Boersenanlaesse-Linux", Hofpostkern="Boersenanlaesse-Linux")  # ↳ Neue Arten und die geänderten Proben aus einem Lauf.
PROBE_TYPES.update(Boersenanlaessekern="Kern", Boersenanlaessespiel="Spiel")  # ↳ Trennt Tabelle, Folge und Hofpost im Kern von Talbote, Fenster und Meldungen im Client.
EVIDENCE.update(Boersenanlaessekern="134 Sätze in 14 Arten mit Wortregeln, eigene Sätze je Betrieb, jeder Satz mit Ware in Einzahl und Mehrzahl stimmig, ohne Namen und "
                "gesperrte Wörter, bisherige Sätze vorn, jeder Satz an erster Stelle erreichbar, 198 verschiedene Folgen auf 200 Höfen, zwei Höfe je 120 Tage mit dem Satz des "
                "Zieltags in jeder Auswahl und Hofpost mit Anlass und Kurs, Lesen ohne Zufallszug, gleich nach dem Laden, alte Spielstände laden im Linux-Kern",  # ↳ Umfang der Kernprobe.
                Boersenanlaessespiel="Alle 134 Sätze mit jeder Ware ihrer Art in einer Zeile des Talboten ohne Kürzung, in zwei Zeilen des Fensters und als Hofpost mit "
                "breitestem Kurs in zwei Zeilen unter Meldungen, Gegenprobe mit bisheriger Hofpost und bisherigem Satz des Wochenmarkts, neuer Hof bis zur ersten Meldung mit "
                "Meldungen, Talbote und Fenster ohne neue Befunde im Linux-Client ohne Bildausgabe")  # ↳ Keine Windows-Bedienung und keine persönliche Abnahme.

def proof_map(root, text, strict=False):  # ↳ Definiert die Funktion proof_map
    result={}  # ↳ Setzt result auf {}
    for code,src,test,kind,marker,method in rows(text):  # ↳ Steuert die Schleife mit code,src,test,kind,marker,method in rows(text)
        if kind=='Verweis':  # ↳ Prüft die Bedingung kind=='Verweis'
            require(code and code not in result and marker in result and result[marker]['alias']==marker  # ↳ Prüft die Voraussetzung code and code not in result and marker in…
                    and result[marker]['check'] and not test and not method,'Ungültiger Belegverweis '+code)  # ↳ Ergänzt proof_map um and result[marker]['check'] and not…
            path=(root/'native'/src).resolve()  # ↳ Setzt path auf (root/'native'/src).resolve()
            require(path.is_file() and path.is_relative_to((root/'native').resolve()),'Quellpfad '+src)  # ↳ Prüft die Voraussetzung path.is_file() and…
            result[code]=dict(result[marker],src='native/'+src)  # ↳ Setzt result[code] auf dict(result[marker],src='native/'+…
            continue  # ↳ Springt zum nächsten Durchlauf.
        require(code and code not in result and kind in EVIDENCE,'Ungültiger Beleg '+code)  # ↳ Prüft die Voraussetzung code and code not in result and kind in…
        require(kind not in ('EXE','Morgenspiel','Mobilspiel') or PLATFORM=='Windows','Windows-Start ohne Windows-Prüfstand')  # ↳ Prüft die Voraussetzung kind not in ('EXE','Morgenspiel','Mobilspiel')…
        require(bool(src) and ((test!='' and marker!='') if kind!='Code' else (not test and not marker)),'Belegart '+code)  # ↳ Prüft die Voraussetzung bool(src) and ((test!='' and marker!='') if…
        record=dict(method=method,alias=code,src='native/'+src,check='native/'+test if test else '',type=PROBE_TYPES.get(kind,kind),proof=EVIDENCE[kind],log='',line='')  # ↳ Setzt record auf dict(method=method,alias=code,src=…
        for path in [record['src'],record['check']]:  # ↳ Steuert die Schleife mit path in [record['src'],record['check']]
            if path:  # ↳ Prüft die Bedingung path
                require((root/path).is_file() and (root/path).resolve().is_relative_to(root.resolve()),'Quellpfad '+path)  # ↳ Prüft die Voraussetzung (root/path).is_file() and…
        if kind!='Code':  # ↳ Prüft die Bedingung kind!='Code'
            rel=REPORT+LOG[kind]+'.txt'  # ↳ Setzt rel auf REPORT+LOG[kind]+'.txt'
            if 'baseline' in STAND and kind != 'Register':  # ↳ Prüft die Bedingung 'baseline' in STAND and kind != 'Register'
                run = next((batch for batch in (STAND, *STAND.get('archives', []))  # ↳ Setzt run auf next((batch for batch in (STAND…
                            if LOG[kind]+'.txt' in batch['supplement']), BASELINE)  # ↳ Prüft die Bedingung LOG[kind]+'.txt' in batch['supplement'])…
                run = run.get('parallel', {}).get(LOG[kind]+'.txt', run)  # ↳ Setzt run auf run.get('parallel'…
                record['results'] = run['results']  # ↳ Setzt record['results'] auf run['results']
                record['proof'] += ' · ' + run['code'][:12]  # ↳ Aktualisiert record['proof'] über += mit ' · ' + run['code'][:12]
            path=root/rel  # ↳ Setzt path auf root/rel
            lines=path.read_text(encoding='utf-8').splitlines() if path.exists() else []  # ↳ Setzt lines auf path.read_text(encoding='utf-8').s…
            hits=[line for line in lines if line.startswith(marker)]  # ↳ Setzt hits auf [line for line in lines if…
            if hits:  # ↳ Prüft die Bedingung hits
                require(len(hits)==1 and not any(line.startswith(('ERROR','FEHLER','Unhandled exception')) for line in lines),'Unklarer Test '+code)  # ↳ Prüft die Voraussetzung len(hits)==1 and not…
                require(not any(r['log']==rel and r['line']==hits[0] for r in result.values()),'Doppelter Testmarker '+code)  # ↳ Prüft die Voraussetzung not any(r['log']==rel and r['line']==hits[0]…
                record.update(log=rel,line=hits[0],logLine=lines.index(hits[0])+1)  # ↳ Ruft record.update auf.
            else:  # ↳ Verarbeitet den übrigen Fall.
                require(not strict,'Testnachweis fehlt '+code)  # ↳ Prüft die Voraussetzung not strict,'Testnachweis fehlt '+code)
                record.update(proof='Nachweis offen')  # ↳ Ruft record.update auf.
        result[code]=record  # ↳ Setzt result[code] auf record
    return result  # ↳ Liefert result

def check_evidence_keys(used, available):  # ↳ Vergleicht die Belegschlüssel aus Themen und Teilfunktionen mit dem Nachweisverzeichnis.
    if used==available:return  # ↳ Bei vollständiger Zuordnung ist keine Diagnose nötig.
    missing=sorted(used-available)  # ↳ Ermittelt fehlende Nachweise in fester Reihenfolge.
    unused=sorted(available-used)  # ↳ Ermittelt verwaiste Einträge unabhängig von fehlenden Nachweisen.
    details=[]  # ↳ Meldet beide Fehlerarten gemeinsam, wenn eine Kennung umbenannt wurde.
    if missing:details.append('Fehlende Belege · '+', '.join(missing))  # ↳ Nennt die noch aufzulösenden Verweise.
    if unused:details.append('Unbenutzte Belege · '+', '.join(unused))  # ↳ Nennt die nicht mehr verwendeten Schlüssel.
    raise ValueError(' / '.join(details))  # ↳ Bricht bei jeder Abweichung vor dem Schreiben des Registers ab.

def catalogue(root, text, notes, proof, strict=False):  # ↳ Definiert die Funktion catalogue
    old,clashes=source_data(root)  # ↳ Ergänzt catalogue um old,clashes=source_data(root)
    evidence=proof_map(root,proof,strict)  # ↳ Setzt evidence auf proof_map(root,proof,strict)
    items={};titles=set();chapter='';used={k for row in zuordnung.records(DIR/'Funktionen.psv') for k in audit.words(row[8])}  # ↳ Setzt items auf {};titles=set();chapter='';used={k…
    for line in text.splitlines():  # ↳ Steuert die Schleife mit line in text.splitlines()
        if not line.strip():continue  # ↳ Prüft die Bedingung not line.strip():continue
        if line.startswith('# '):  # ↳ Prüft die Bedingung line.startswith('# ')
            chapter=line[2:].strip();continue  # ↳ Setzt chapter auf line[2:].strip();continue
        meta,title,codes,tag,scope,accept=line.split('|')  # ↳ Ergänzt catalogue um meta,title,codes,tag,scope,accept=li…
        m=re.fullmatch(r'(\d{3}) ([012])([STGHRX])(0|1|2|3|5|8|13) (\S+)',meta)  # ↳ Setzt m auf re.fullmatch(r'(\d{3})…
        require(m and chapter and normal(title) and scope and accept,'Unvollständige Definition '+meta)  # ↳ Prüft die Voraussetzung m and chapter and normal(title) and scope and…
        number,p,state,points,origin=m.groups()  # ↳ Ergänzt catalogue um number,p,state,points,origin=m.group…
        require(number not in items and normal(title) not in titles,'Doppeltes Thema '+title)  # ↳ Prüft die Voraussetzung number not in items and normal(title) not in…
        require((points=='0')==(state in 'RX'),'Vorgaben ohne Aufwand, aktive Themen mit Schätzung')  # ↳ Prüft die Voraussetzung (points=='0')==(state in 'RX'),'Vorgaben ohne…
        require((tag in evidence if state in 'STH' else not tag),'Fehlender oder widersprüchlicher Beleg '+meta)  # ↳ Prüft die Voraussetzung (tag in evidence if state in 'STH' else not…
        info=evidence[tag].copy() if tag else dict(proof='Offen',src='',check='',log='',line='',type='')  # ↳ Setzt info auf evidence[tag].copy() if tag else…
        if tag:  # ↳ Prüft die Bedingung tag
            used.add(tag)  # ↳ Ruft used.add auf.
            require(state!='H' or info['type']=='Alt','Altstand ohne historischen Nachweis')  # ↳ Prüft die Voraussetzung state!='H' or info['type']=='Alt','Altstand…
            require(state!='S' or info['type'] in ('Spiel','Kern'),'Spielbarer Umfang ohne Funktionsprüfung')  # ↳ Prüft die Voraussetzung state!='S' or info['type'] in…
        if state=='X': info['proof']='Historische Entscheidung'  # ↳ Prüft die Bedingung state=='X': info['proof']='Historische…
        titles.add(normal(title))  # ↳ Ruft titles.add auf.
        items[number]=dict(proofId=tag,id='BP-'+number,chapter=chapter,title=title,priority='P'+p,state=STATUS[state],  # ↳ Setzt items[number] auf dict(proofId=tag,id='BP-'+number,c…
            points=int(points),origin=origin,scope=scope,accept=accept,refs=[],**info)  # ↳ Setzt points auf int(points),origin=origin,scope=sc…
        for key in codes.split():  # ↳ Steuert die Schleife mit key in codes.split()
            require(key in old and not old[key]['ref'],'Unbekannte oder mehrfach gebundene Quelle '+key)  # ↳ Prüft die Voraussetzung key in old and not old[key]['ref'],'Unbekannte…
            old[key]['ref']='BP-'+number  # ↳ Ergänzt catalogue um old[key]['ref']='BP-'+number
    check_evidence_keys(used,set(evidence))  # ↳ Prüft die Zuordnung in beiden Richtungen.
    decisions={}  # ↳ Setzt decisions auf {}
    for anchor,group,note in rows(notes):  # ↳ Steuert die Schleife mit anchor,group,note in rows(notes)
        require(anchor in clashes and anchor not in decisions and note,'Ungültiger Konflikt '+anchor)  # ↳ Prüft die Voraussetzung anchor in clashes and anchor not in decisions…
        require(group=='-' or group in items,'Ziel fehlt '+group)  # ↳ Prüft die Voraussetzung group=='-' or group in items,'Ziel fehlt…
        for key in clashes[anchor]:  # ↳ Steuert die Schleife mit key in clashes[anchor]
            if group!='-':  # ↳ Prüft die Bedingung group!='-'
                require(old[key]['ref'] in ('','BP-'+group),'Widersprüchliche Zuordnung '+key)  # ↳ Prüft die Voraussetzung old[key]['ref'] in…
                old[key]['ref']='BP-'+group  # ↳ Ergänzt catalogue um old[key]['ref']='BP-'+group
            old[key]['note']=note  # ↳ Ergänzt catalogue um old[key]['note']=note
        decisions[anchor]=(group,note)  # ↳ Setzt decisions[anchor] auf (group,note)
    require(decisions.keys()==clashes.keys(),'Ungeklärte gleichlautende Statusabweichungen '+str(clashes.keys()-decisions.keys()))  # ↳ Prüft die Voraussetzung decisions.keys()==clashes.keys(),'Ungeklärte…
    zuordnung.bind(old,items,(root/REG/'Quellen.tsv').read_text(encoding='utf-8'))  # ↳ Ruft zuordnung.bind auf.
    zuordnung.enrich(root,list(items.values()))  # ↳ Ruft zuordnung.enrich auf.
    linked=sum(bool(r['ref']) for r in old.values())  # ↳ Setzt linked auf sum(bool(r['ref']) for r in…
    require(sum(len(r['refs']) for r in items.values())==linked,'Referenzverlust')  # ↳ Prüft die Voraussetzung sum(len(r['refs']) for r in…
    parts=audit.parts(zuordnung.records(DIR/'Funktionen.psv'),items,evidence)  # ↳ Setzt parts auf audit.parts(zuordnung.records(DIR/…
    for k,item in items.items():  # ↳ Steuert die Schleife mit k,item in items.items()
        audit.parent(item,parts[k])  # ↳ Ruft audit.parent auf.
    return list(items.values()), list(old.values()), [(decisions[k], [old[j] for j in v]) for k,v in clashes.items()]  # ↳ Liefert list(items.values()), list(old.values())…

def inputs(root):  # ↳ Definiert die Funktion inputs
    return tuple((root/REG/name).read_text(encoding='utf-8') for name in ('Anforderungen.psv','Konflikte.psv','Nachweise.psv'))  # ↳ Liefert tuple((root/REG/name).read_text(encoding='utf-8'…

def generate(root,write,strict=False):  # ↳ Definiert die Funktion generate
    main,old,conflicts=catalogue(root,*inputs(root),strict)  # ↳ Ergänzt generate um main,old,conflicts=catalogue(root,*i…
    extra=audit.attach(main,old,proof_map(root,inputs(root)[2],strict),normal,write)  # ↳ Setzt extra auf audit.attach(main,old,proof_map(ro…
    from ki_register import connect  # ↳ Bindet ki_register import connect ein.
    connect(main,write)  # ↳ Ruft connect auf.
    from archivschutz import register  # ↳ Bindet archivschutz import register ein.
    archive=register(main,old)  # ↳ Setzt archive auf register(main,old)
    stats=Counter(r['state'] for r in main)  # ↳ Setzt stats auf Counter(r['state'] for r in main)
    linked=sum(bool(r['ref']) for r in old)  # ↳ Setzt linked auf sum(bool(r['ref']) for r in old)
    points=sum(r['points'] for r in main)  # ↳ Setzt points auf sum(r['points'] for r in main)
    head=f"""# Bloom & Prosper · Anforderungsregister {VERSION}

{STAND['day']} · [Master-Konzept](docs/Weitental2/MASTER_CONCEPT.md) · [Prüfbericht](REGISTRY_AUDIT.md) · [Durchsuchbare Ausgabe](Anforderungsregister.html) · [KI je Funktion](docs/Hofgarten/KI.tsv) · [Testumfang](docs/Weitental2/TESTING.md)

**{len(main)} Themen** mit {sum(bool(r['points']) for r in main)} aktiven Umsetzungsthemen. Alle {linked} verfügbaren G/E-Originale haben eine Zuordnung. Von 342 früheren Verknüpfungen bleiben 328 unverändert, vierzehn haben einen begründeten Themenwechsel. 1.884 weitere Texte sind erstmals einem BP-Thema zugeordnet. Zuordnung ist keine fachliche Abnahme.

**{extra['parts']} Teilfunktionen unter {extra['decomposed']} Themen** · [13 Prüfdimensionen](docs/Hofgarten/Teilfunktionen.tsv) · [Komponenten und Tests](docs/Hofgarten/Module.tsv) · [Codebasis]({STAND['repo']}/commit/{STAND['code']}). Für die übrigen Themen ist die Untergliederung offen. Die Bewertung bezieht sich auf den jeweiligen Teilumfang. Plan und Nachweis getrennt lesen.

**Technik und Grafik** · [71 verbindliche Prüfabschnitte](docs/Hofgarten/Qualitaet.psv) sind den bestehenden BP-Themen zugeordnet. Sie erhöhen weder Themenzahl noch Fortschritt. [Interne Prüfung](CODE_QUALITY.md) · [Grafik und Leistungsmessung](docs/Weitental2/GRAFIK.md)

**Universelle Simulation** · [Vollständiger Entwurf](docs/Hofgarten/Systemauftrag-45.txt) · [Bezüge der 45 Abschnitte](docs/Hofgarten/Systembezug-45.psv) · [Erhaltene Teilfassung](docs/Hofgarten/Systemauftrag.txt). Das Register trennt Auftragsumfang und nachgewiesene Umsetzung.

**Entscheidungshistorie vom 14. Dezember 2026** · [Originale und Hauptdefinitionen](docs/Hofgarten/Archiv/Entscheidungen.tsv) · [Funktionsvergleich](docs/Hofgarten/Archiv/Funktionen.tsv) · [Regeln und Gründe](docs/Hofgarten/Archiv/README.md)

Im gesonderten Archiv liegen 3.124 Texte, einschließlich der 2.226 zeichenidentischen G/E-Texte und 898 weiteren Quellen, sowie 364 historische Hauptdefinitionen. Ein BP-Bezug bezeichnet die fachliche Prüfstelle. Keine automatische Übernahme von Inhalt, Abnahmestatus oder Aufwand. Gültig ist ausschließlich die heutige Entscheidung im Hauptzweig. Neuere ausdrückliche Aufträge haben Vorrang. Ungeklärte Fälle bleiben aus. M01 bis M42 sind Kapitel des aktuellen Master-Auftrags. Historische Gesamtpunkte und heutige Restpunkte haben verschiedene Bezugswerte.

[Grundauftrag](docs/ENTWICKLUNGSAUFTRAG.md) · [Windows-Erweiterung](docs/ERWEITERUNG_WINDOWS.md) · [Einzelzuordnung](docs/Hofgarten/Rueckverfolgung.tsv) · [Mechanikprüfung](MECHANIKEN.tsv) · [Migration](MIGRATION_MATRIX.md) · [30 UI-Abschnitte](docs/Hofgarten/UI-Auftraege.psv) · [Git-Bestand](BESTANDSSCHUTZ.md)

| Einordnung | Themen | Aussage |
| --- | ---: | --- |
"""  # ↳ Ergänzt generate um """
    for key,description in [('S','Der beschriebene Ablauf funktioniert im geprüften Teilbereich.'),('T','Ein Teil ist vorhanden. Weitere Integration oder Qualität bleibt offen.'),('G','Für das Ziel fehlt ein hinreichender Nachweis im 3D-Spiel.'),('H','Frühere Umsetzung vorhanden. Gleichwertige 3D-Bedienung offen.'),('R','Verbindlicher Qualitätsmaßstab ohne Fortschrittspunkte.'),('X','Durch spätere Entscheidungen ersetzt.')]:  # ↳ Steuert die Schleife mit key,description in [('S','Der beschriebene…
        head+=f"| {STATUS[key]} | {stats[STATUS[key]]} | {description} |\n"  # ↳ Aktualisiert head über += mit f"| {STATUS[key]} | {stats[STATUS[key]]} |…
    head+=f"""
P0 sichert den Spielablauf, P1 bereitet den nächsten Ausbau vor, P2 steht für den langfristigen Ausbau. Die {points} lokalen Restaufwandspunkte dienen dem relativen Vergleich. 1–2 bedeuten eine kleine Korrektur oder Prüfung, 3–5 einen zusammenhängenden Ausbau, 8 mehrere Systeme, 13 eine vor der Umsetzung zu teilende Aufgabe. Die Schätzung umfasst offene Qualitätstests. Eine Prozentzahl für das Gesamtprojekt lässt sich daraus nicht ableiten.

Jede Probe gilt für den angegebenen Spielcode und die jeweilige Plattform. [Prüfläufe und Grenzen](docs/Weitental2/TESTING.md). Ein Bildlauf prüft weder Bewegungsqualität noch Klang. Die Windows-Spalte erfasst Teilproben am exportierten Spiel. Persönliche Abnahme und vollständiger Vergleich beider Referenzrechner bleiben offen. [Definitionen](docs/Hofgarten/Anforderungen.psv) · [Zuordnung der Belege](docs/Hofgarten/Nachweise.psv) · [Generator](native/Tools/register3d.py)
"""  # ↳ Ergänzt generate um """
    section=''  # ↳ Setzt section auf ''
    for r in main:  # ↳ Steuert die Schleife mit r in main
        if section!=r['chapter']:  # ↳ Prüft die Bedingung section!=r['chapter']
            section=r['chapter']  # ↳ Setzt section auf r['chapter']
            head+='\n## '+section+'\n\n| Thema und Ursprung | Umfang und Prüfkriterium | Einordnung | Belege |\n| --- | --- | --- | --- |\n'  # ↳ Aktualisiert head über += mit '\n## '+section+'\n\n| Thema und Ursprung |…
        src,test,log=(r[s] for s in ('src','check','log'))  # ↳ Ergänzt generate um src,test,log=(r[s] for s in…
        evidence=(f"[Code]({src}) " if src else '')+(f"[Test]({test}) " if test else '')  # ↳ Setzt evidence auf (f"[Code]({src}) " if src else…
        evidence+=f"[{r['proof']}]({log})" if log else r['proof']  # ↳ Aktualisiert evidence über += mit f"[{r['proof']}]({log})" if log else r['proof']
        ids=', '.join(r['refs'])  # ↳ Setzt ids auf ', '.join(r['refs'])
        if r['system']:  # ↳ Prüft die Bedingung r['system']
            ids+=' · '+', '.join(x.split(' · ')[0] for x in r['system'].splitlines())  # ↳ Aktualisiert ids über += mit ' · '+', '.join(x.split(' · ')[0] for x in…
        head+=f"| **{r['id']} · {r['title']}**<br>{r['origin']} {ids} | {r['scope']}<br>**Prüfen** · {r['accept']} | {r['state']}<br>{r['priority']} · {r['points'] or '–'} | {evidence} |\n"  # ↳ Aktualisiert head über += mit f"| **{r['id']} ·…
    head+='\n## Eigenständig prüfbare Funktionen\n\nProben gelten ausschließlich für die konkret verlinkte Zeile. Automatisierte Eingaben ersetzen keine manuelle Prüfung. Aufwand und historische Quellen liegen am Hauptthema.\n'  # ↳ Aktualisiert head über += mit '\n## Eigenständig prüfbare…
    for r in main:  # ↳ Steuert die Schleife mit r in main
        if not r['children']:continue  # ↳ Prüft die Bedingung not r['children']:continue
        head+=f"\n### {r['id']} · {r['title']}\n\n| Teilfunktion | Umfang und Zugang | Stand und Teilproben | Nächste Prüfung |\n| --- | --- | --- | --- |\n"  # ↳ Aktualisiert head über += mit f"\n### {r['id']} · {r['title']}\n\n|…
        for c in r['children']:  # ↳ Steuert die Schleife mit c in r['children']
            proofs=[]  # ↳ Setzt proofs auf []
            for key in c['tests']:  # ↳ Steuert die Schleife mit key in c['tests']
                e=extra['evidence'][key]  # ↳ Setzt e auf extra['evidence'][key]
                if e['log']:proofs.append(f"[{key}]({e['log']}#L{e['logLine']})")  # ↳ Prüft die Bedingung e['log']:proofs.append(f"[{key}]({e['log']}#L{e[…
            head+=f"| {c['id']} · {c['title']} | {c['scope']}<br>{c['access']} | {c['state']}<br>{' · '.join(proofs)} | {c['todo']} |\n"  # ↳ Aktualisiert head über += mit f"| {c['id']} · {c['title']} |…
    write('FEATURE_REGISTRY.md',head)  # ↳ Ruft write auf.
    zuordnung.export(root,main,old,write,VERSION)  # ↳ Ruft zuordnung.export auf.
    report=audit.summary(extra)+(root/REG/'Pruefbericht.md').read_text(encoding='utf-8')  # ↳ Setzt report auf audit.summary(extra)+(root/REG/'Pr…
    report+=f"\n## {len(conflicts)} gleichlautende Texte mit verschiedenem Altstatus\n\nDie Suche vereinheitlicht Großschreibung, Leerraum und Satzzeichen. Die ursprünglichen Texte bleiben im Archiv. Unterschiedliche Kontexte werden nicht automatisch vereinigt. [Entscheidungen](docs/Hofgarten/Konflikte.psv)\n\n| Wortlaut | Quelle und Altstatus | Thema | Entscheidung |\n| --- | --- | --- | --- |\n"  # ↳ Aktualisiert report über += mit f"\n## {len(conflicts)} gleichlautende Texte…
    for (group,note),refs in conflicts:  # ↳ Steuert die Schleife mit group,note),refs in conflicts
        origin='<br>'.join(r['id']+' · '+r['old'] for r in refs)  # ↳ Setzt origin auf '<br>'.join(r['id']+' ·…
        targets=', '.join(sorted({entry['ref'] for entry in refs}))  # ↳ Setzt targets auf ', '.join(sorted({entry['ref']…
        report+=f"| {refs[0]['title']} | {origin} | {targets} | {note} |\n"  # ↳ Aktualisiert report über += mit f"| {refs[0]['title']} | {origin} | {targets} |…
    write('REGISTRY_AUDIT.md',report)  # ↳ Ruft write auf.
    template=(root/REG/'Register.html.in').read_text(encoding='utf-8')  # ↳ Setzt template auf (root/REG/'Register.html.in').read…
    require(template.count('@@DATA@@')==1,'HTML-Datenblock')  # ↳ Prüft die Voraussetzung template.count('@@DATA@@')==1,'HTML-Datenblock')
    payload=json.dumps(dict(main=main,old=old,version=VERSION,**archive,**extra),ensure_ascii=False,separators=(',',':')).replace('<',r'\u003c')  # ↳ Setzt payload auf json.dumps(dict(main=main,old=old…
    write('Anforderungsregister.html',template.replace('@@DATA@@',payload))  # ↳ Ruft write auf.
    print(len(main),'Themen,',linked,'Quellverknüpfungen,',len(conflicts),'Statusabweichungen,',points,'lokale Restpunkte',dict(stats))  # ↳ Gibt len(main),'Themen,',linked,'Quellverknüpfungen,'… aus.
