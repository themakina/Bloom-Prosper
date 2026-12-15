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
# Individual assertions, not a blanket release of all controls in the same log.
UI={
 '017':('','Plan über Budget nach Laden angepasst, ausgeführt und zurückgenommen','Entwürfe auf weiteren Grundstücken prüfen'),
 '043':('','Feindosierung und Reichweite mit Vorschau geprüft','Rückmeldung bei Wartungsstau prüfen'),
 '065':('','Stückpreis bei realer Übergabe geprüft','Lange Zahlen bei großer Schrift testen'),
 '100':('','Maus, Gesten, Schnellansichten und Achsen im Client geprüft','Physisches Touchpad und Frametiming prüfen'),
 '004':('Uhr läuft über Mitternacht','Heute, morgen, Pause, Schieberegler und Neustart geprüft','Wecker mit Controller und Bildschirmlupe prüfen'),
 '056':('Durst löschen','Wecker und Brunnen über das Ruhefenster geprüft','Versorgung über mehrere Tage beurteilen'),
 '066':('Preisvergleich ohne Buchung','Warenauswahl geändert, Welt identisch','Ablesbarkeit bei 28 Tagen prüfen'),
 '067':('Übergabe buchen','Marktweg speichern und nachladen','Teillieferungen gesondert beurteilen'),
 '088':('Bestellung aus der Ernte','Käuferanfrage aus realem Vorrat','Langfristige Vielfalt prüfen'),
 '130':('Abstand per Palette','Saatdichte und Regler im 3D-Client geprüft','Zahlenpaare und Rücksetzen je Werkzeug'),
 '131':('Vorschau unverbindlich','Gelände ohne Abbuchung und Abbruch der Beetplanung geprüft','Material- und Anschlussbedarf direkt im Entwurf'),
 '132':('Profil wiederhergestellt','Andocken, Textgröße, Profile und Zurücksetzen geprüft','Freie Fenstergruppen und Favoriten'),
 '133':('Tastaturfokus','Konfliktbelegung, F6, Escape und Textschutz geprüft','Konflikte über alle Werkzeugmodi'),
 '134':('Kontext am Beet','Rechtsklick und Ernte eines reifen Beets geprüft','Besitzwechsel und nicht erreichbare Objekte'),
 '135':('Pinsel wählt drei Beete','Pinsel und abziehende Kontur geprüft','Gemischte Typen und knappe Ressourcen'),
 '136':('','Einzelne Hinweise vorhanden, Nutzerführung offen','Erstverkauf ohne Vorwissen testen'),
 '137':('Verweis auf Pumpe','Hinweis navigiert zur gekauften Station','Nach Abriss, Filter und Deduplizierung prüfen'),
 '138':('Suchergebnis','Wissenschaftlicher Teilname öffnet Saatpalette','Synonyme, Favoriten und letzte Treffer'),
 '139':('Übergabe bezahlt','Mengenwahl und Zahlung erst nach Lieferung geprüft','Kachelvergleich, Lieferkosten und große Bestände'),
 '140':('Rückgängig','Plan zurücknehmen und wiederholen geprüft','Feinere Positionen, Kopieren und Einfügen'),
 '141':('','Mittelwert fünf Frames mit Kameraöffnung, keine Latenzmessung','Eingabe bis Bildwechsel messen, große Listen protokollieren'),
 '142':('','Keine vollständige Abnahme','Acht Menüs bei unterschiedlichen Größen und auf Windows prüfen')}
def quality(rows,by):
    result=defaultdict(list)
    seen=set()
    for key,bp,objective,status in rows:
        check(key not in seen and bp in by and objective.strip() and status.strip(),'Qualitätsbezug '+key)
        seen.add(key)
        result[bp].append(key+' · '+objective+' '+status)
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
            for path in re.findall(r'A3/([\w/]+\.cs)',old):
                check('native/'+path+'\t' in inventory,'Archivpfad fehlt '+path)
        for file in re.findall(r'[\w/]+\.cs\b',('' if old.startswith('A3/') else old)+' '+now+' '+tests):
            check((root/'native'/file).is_file(),'Migrationspfad fehlt '+file)
        migrations[k]=dict(earlier=old,prior=prior,current=now,migration=state,issue=todo,case=tests)
    check(set('031 050 071 072 075 076 077 078 081 086 087 091 092 107 117'.split())<=migrations.keys(),'Schwerpunkte fehlen')
    interaction=(root/'native/Tal/InteractionChecks.cs').read_text(encoding='utf-8')
    for k,r in by.items():
        r['system']='\n'.join('SYS-'+num+' · '+text for num,(keys,text) in refs.items() if k in keys)
        r['ui']='\n'.join(name+' · '+scope for name,(keys,scope) in ui.items() if k in keys.split())
        r.update(migrations.get(k,dict(earlier='–',prior='Kein gesonderter Methodenvergleich für diese Anforderung',
            current=r['src'] or '–',migration={'Ersetzt':'Bewusst ersetzt','Vorgabe':'Dauerhafte Vorgabe','Altstand':'Anbindung offen','Geplant':'Kein Nachweis im neuen Client'}.get(r['state'],'Funktionsvergleich offen'),issue=r['accept'],case=r['check'] or '–')))
        marker,ux,next_step=UI.get(k,('','Offen',r['issue']))
        if marker:
            check(marker in interaction,'UI-Prüfstelle fehlt '+marker)
            ux+=' · Tal/InteractionChecks.cs · '+marker
        r.update(ux=ux,improve=next_step,logic='Teilprobe · '+r['proof'] if r['type'] in ('Kern','Spiel','Alt','Register') and r['line'] else 'Offen',
            integration='Teilprobe im 3D-Client unter Linux' if r['type']=='Spiel' and r['line'] else 'Offen',
            quality='Gerendert unter Linux, Detailabnahme offen' if r['type']=='Bild' else 'Offen',
            balance='Vergleichslauf, Abnahme offen' if k in ('031','061','067') else 'Offen',performance='Offen',windows='Offen',human='Offen')
        if k in ('017','043','065','100','101','102','130','133','140'):
            r['quality']='Sichtprobe Linux 1280 × 720, Detailabnahme offen'
        if k in ('015','016','017','030','131','140'):
            r['integration']='Teilprobe im 3D-Client unter Linux · Tal/SketchChecks.cs PointChecks'
        if k in ('015','030','131','140'):
            r['quality']='Sichtprobe Punktmodus, Linux 1280 × 720, weitere Größen offen'
        if k=='140':
            r['ux']='Setzen, Ziehen, Teilen, Löschen, Abbruch, Zurück und Vor · Tal/SketchChecks.cs PointChecks'
        if k in ('014','015','017','021','130','131','140'):
            check('OK Baulage' in (root/'native/Tal/BuildingChecks.cs').read_text(encoding='utf-8'),'Bauprüfung fehlt')
            probe={'014':'Gebäudedrehung und gesperrter Rand','015':'Anschluss um Beete und Erstattung',
                   '017':'Entwurf mit 19° vormerken und laden','021':'Schuppen nach Verkauf erweitern und versetzen',
                   '130':'Regler und Zahlenfeld für Winkel und Tiefe','131':'Kosten und Sperre im Randbereich','140':'Drehgriff, Abbruch und Türposition'}[k]
            r['integration']='Teilprobe unter Linux · Tal/BuildingChecks.cs BearingChecks · '+probe
            r['quality']='Bauprobe unter Linux 1280 × 720, weitere Größen offen'
            r['ux']=(r['ux']+' · ' if r['ux']!='Offen' else '')+probe
        if k in ('117','141'):
            r['performance']='Zwei kleine Höfe, 100 Frames je Hof, Linux llvmpipe. Geräte und Eingabelatenz offen.'
        if k in ('031','040','065','066','069'):
            r['balance']='Stichprobe, Langzeitläufe mit zwei Kulturen. Keine Freigabe weiterer Produkte.'
        if k in ('004','056','058','066','067','088','103'):
            r['quality']='Sichtprobe Linux 1280 × 720, Detailabnahme offen'
        if k in ('058','080','101','102','103','104'):
            r['integration']='Teilprobe im 3D-Client unter Linux · Tal/VillageChecks.cs'
        if k in ('058','080'):
            r['ux']='Ortsname, Haus und Folgen im laufenden Spiel geprüft. Spielspaß offen.'
        if k=='104':
            r['ux']='Schrittimpulse, Pause und Stummschalten geprüft. Hörprobe offen.'
        if k in ('022','024','042','100','102','131','140'):
            probe={'022':'Laufweg und Restschritt','024':'Umstellen, Verwerfen, Übernehmen','042':'Brunnen und Gießmenge',
                   '100':'Nahansicht und Rückkehr','102':'Hacke, Saat, Gießstrahl und Pause',
                   '131':'Planung ohne Zustandsänderung','140':'Alle vier Gartenziele per Kartennummer'}[k]
            check('OK GARTENROUTE' in (root/'native/Tal/WorkChecks.cs').read_text(encoding='utf-8'),'Gartenprobe fehlt')
            for field,value in [('integration','Linux · Tal/WorkChecks.cs · '+probe),('ux',probe),('quality','Sichtprobe zur Gartenarbeit bei 1280 × 720, weitere Größen offen')]:
                r[field]=(r[field]+' · ' if r[field]!='Offen' else '')+value
            if k in ('022','024'):
                r['performance']='Einzelmessung für 60 vorgemerkte Beete. Größere Betriebe offen.'
                r['balance']='Vier Beete mit zwei Laufwegen verglichen. Übertragbarkeit offen.'
        harvest={'022':'Rückwege bis zum Haus','024':'Auftragsauswahl und Pflichtlieferung',
            '061':'Handkorb, großer Korb und Karre im selben Entwurf','100':'Nahansicht mit Korb',
            '102':'Mischladung und Aufnahme am Beet','131':'Ausrüstungsvergleich ohne Kauf','140':'Einzelne Tour zeigen'}
        if k in harvest:
            check('OK ERNTEWEGE' in (root/'native/Tal/HarvestChecks.cs').read_text(encoding='utf-8'),'Ernteprobe fehlt')
            for field,value in [('integration','Linux · Tal/HarvestChecks.cs · '+harvest[k]),('ux',harvest[k]),
                                ('quality','Ernteszene bei 1280 × 720, Detailabnahme offen')]:
                r[field]=(r[field]+' · ' if r[field]!='Offen' else '')+value
        if k=='061':
            r['balance']='Zwei Grundrisse mit 18 Radieschen und eine Mischkultur. Amortisation über viele Jahre offen.'
        if k=='117':
            r['performance']+=' Zusätzlich Markt und Gegenblick bei drei Entfernungen.'
        if k=='047':
            r.update(integration='Linux · Tal/FishingChecks.cs · See, Betrieb, Teich, Küche und Markt',
                balance='32 € Handstart und zwei 112-Tage-Läufe · Mischbesatz, Dichte und Preise weiter prüfen',
                ux='Menge und Preis vor dem Auftrag, Altort mit Abbruch und Bestätigung geprüft',
                quality='Ufer und Teichinspektor bei 1280 × 720 unter Linux gesehen, Animation und Ton offen',
                improve='Nachfrage, Uferzugang und Pflegeaufwand bei mehreren Teichen vergleichen')
        if k in ('024','042'):
            r['logic']+=' · TalTests/GardenRunTests.cs · WaterPlans prüft Literbilanz, Prioritäten und gespeicherte Ziele'
            r['integration']+=' · Tal/WorkChecks.cs · Gießmenge wählen, zurücknehmen, bestätigen und beim Gießen laden'
            r['ux']+=' · Kanne und Routenentwurf. Die manuelle Windows-Abnahme ist offen.'
        if k=='042':
            r['balance']='Tests20/Wasser.jsonl · fünf Gartenprofile × drei Gießziele über fünf Jahre. Große Mischbetriebe offen.'
            r['improve']='Prioritäten bei gemischten Runden und Überversorgung untersuchen.'
        if k=='111':r['integration']='Linux · sieben verschiedene Speicherstände aus 0.2.0.14 und gezielte Altortprobe'
        if k=='117':r['performance']+=' Zusätzlich Gegenprobe mit einzeln gezeichneten Wegen und Stauden.'
        if k in ('031','032','035','036','037','040'):
            r['integration']='Linux · Tal/BotanyChecks.cs · '+{'031':'Erbse als Einzelpflanze','032':'Saatentnahme nach Laden','035':'zehn Gartenkulturen bis zur Reife','036':'Taxon und Warnung','037':'Filter, Kauf und Notiz','040':'Aufzucht mit begrenztem Brunnen'}[k]
            r['ux']='Buch, Muster und Inspektor im Ablauf. Einzelabnahme offen.'
            r['quality']='Gartensicht und Buch bei 1280 × 720, weitere Größen offen'
        if k=='035':
            r['balance']='Zehn Einzelläufe und ein Fruchtwechsel je 100 Jahre. Preise und Alternativen vertiefen.'
            r['performance']='Ein Beet, 56 Tage pro Jahr. Kein Nachweis für große Höfe.'
        if k=='037':r['improve']='Nachschlagewerk auf Sorten, Herbarium und weitere Fachbereiche ausdehnen.'
        if k=='070':r['integration']='Linux · Tal/BotanyChecks.cs · Bete verarbeitet. Alle vier neuen Rezepte im Kern bis zum Verkauf.'
        if k=='111':r['integration']+=' und sechs Spielstände aus 0.2.0.15'
        if k in ('034','063','070','073'):
            key={'034':'Pollen und Erntefenster','063':'Sortenlos, Verfall und Verarbeitung','070':'Vier Obsterzeugnisse bis zum Verkauf','073':'Rabatt, Abbruch, Verbrauch, Rückbau und Neubau'}[k]
            r['logic']='TalTests/ContentTests.cs · '+key
            r['integration']+=' · Linux · ContentChecks.cs · Discovery bis zum abgeholten Mus. Andere Ansätze im Kern.'
            r['ux']='Planung, fehlendes Glas, Regler, Rücksprung zum gewählten Herd. Weitere Eingabegeräte offen.'
            r['balance']='Vier Baumpaare, je zwei Verkaufsstrategien über 25 Jahre. Personal- und Lagerkosten offen.'
            r['quality']='1280 × 720, Linux, Einzelfreigabe offen'
        if k=='073':r['improve']='Mehrweg, Etiketten, Marken und gemischte Herkunft getrennt entwickeln.'
        if k in ('037','139'):
            r['integration']+=' · Hofatlas mit Suche, Verweisen, Gerät und Pflanzplanung im Linux-Client.'
            r['performance']='10.000 Kernabfragen über 522 Karten. Zielgröße und Endgeräte offen.'
        if k=='111':r['integration']+=' · sechs weitere Teststände aus 0.2.0.16'
        if k=='114':r.update(logic='Tools/inhalte.py · Abgleich aller Masterkataloge und acht Negativproben',integration='Tests18/Studio.txt · separate Projektkopie einer Sorte mit geändertem Preis. GUI-Editor offen.')
        lifecycle={
            '005':('ReviewTests','ÜBERBLICK','Nachtvorschau und betroffene Charge','Vorausschau auf mehrere Tage, laufende Bestandsänderungen'),
            '024':('Templates','PLANBUCH','Vorlage mit Erinnerung und Teilabbruch','Parallele Aufträge und Konflikte bei Personalausfall'),
            '041':('WasteCycle','KOMPOST','Sammelbox, Mischen und Sieben','Weitere Reststoffströme und Wirkung auf den Boden'),
            '044':('Refrigeration','FRISCHE','Stromlimit, Modus und Dach','Versorgung mehrerer Verbraucher über Leitungen'),
            '057':('Deliveries','','Bezahlte Mira mit Rücklauf','Dienstplan, Personalwechsel und längere Lieferzeiten'),
            '063':('Kitchen','FRISCHE','Mischherkunft am Beleg, Ablauf und Lagerort','Mehrstufige Herkunft und Kostenanteile'),
            '064':('TimeLimits','FRISCHE','Geladene Teilmenge, Rückweg und Wiederanlauf','Mehrere gleichzeitig laufende Touren'),
            '065':('PremiumAndPantry','GEBOTE','Eigener Preis und bestimmter Käufer','Verhandeln, Mengenstaffeln und Absatzrisiko'),
            '066':('PremiumAndPantry','GEBOTE','Etat, Vorrat, Bedarf und Frische','Ersatzprodukte sowie Haushalte ohne externes Einkommen'),
            '068':('Refrigeration','FRISCHE','Bezahlter Schuppen, aktive Kühlung und Rückbau','Kühltransport, Hygiene und Lagerklima'),
            '069':('ReviewTests','ÜBERBLICK','Tagesabschluss und offene Kasse','Längere Zeitreihen und getrennte Investitionsrechnung'),
            '070':('Kitchen','','Mischherkunft bis zum bezahlten Beleg','Zusätzliche Zutatenpfade und Nebenprodukte'),
            '071':('ReviewTests','ÜBERBLICK','Zeiträume, Summen und entfallene Konten','Vermögen, Abschreibung, Forderungen und Verbindlichkeiten'),
            '131':('Templates','PLANBUCH','Ohne Ware planen, neu prüfen, ausführen','Gemeinsame Planung von Produktion und Logistik')}
        if k in lifecycle:
            test,scene,what,todo=lifecycle[k]
            check('void '+test+'(' in (root/'native/TalTests/LogisticsTests.cs').read_text(encoding='utf-8'),'Prüfpfad '+test)
            r['logic']='Teilprobe · TalTests/LogisticsTests.cs · '+test+' · '+what
            r['improve']=todo
            if scene:
                check('OK '+scene+' ·' in (root/'native/Tal/FreightChecks.cs').read_text(encoding='utf-8'),'Spielprobe '+scene)
                r['integration']='Linux · Tal/FreightChecks.cs · '+scene+' · '+what
                r['ux']=what+' im laufenden Client. Weitere Auflösungen und Nutzungstest offen.'
                r['quality']='Linux, 1280 × 720, Teilansicht. Bewegungs-, Ton- und Hardwareabnahme offen.'
        if k in ('041','044','065','066','068','071'):
            r['balance']='Vergleich vorgegebenen Ernteguts und selbst erwirtschafteter Gartenstrategien getrennt. Regionale Preisabnahme offen.'
        if k in ('065','068','071','117','141'):
            r['performance']='Lieferprobe auf vier Beständen unter Linux. Laufzeit im Kern, keine Ende-zu-Ende-Messung auf Zielgeräten.'
        if k in ('064','065','131','141'):
            check('OK ABSATZWEGE ·' in (root/'native/Tal/FreightChecks.cs').read_text(encoding='utf-8'),'Absatzvergleich im Client')
            r['logic']+=' · TalCore/SalesRoutes.cs über TalTests/SalesPathsTests.cs · Chargen, Frist und realer Übergabeweg'
            r['integration']+=' · Linux · Tal/FreightChecks.cs · ABSATZWEGE · Zeitfilter und Mengenwechsel bis zur Bestätigung'
            r['performance']+=' · Tests18/Messung/Zielwahl · frische Suche einschließlich Wegplanung, ohne Zeichnen.'
        if k=='111':r['integration']+=' · sechs Muster aus 0.2.0.17 und laufende Lieferungen aus 0.2.0.18'
        if k in ('040','047','101','103','117','120'):
            r['performance']+=' · Tests20/Bildvergleich.txt · sechs Kameras auf llvmpipe. Keine RTX-Messung.'
        if k=='006':
            r.update(integration='F2, neuer Platz, weiterer Tag und Rücklesen in der Linux-Anwendung',logic='Tal/VisualChecks.cs mit echtem Spielstand',ux='Freier Platz und Abbruch geprüft')
        if k=='110':
            r['integration']+=' · F2-Vorschau, Sicherung, Kopie und getrennte Rückkehr unter Linux'
            r['logic']+=' · TalTests/IntegrityTests.cs · Sperre und veraltete Generation'
        if k=='132':
            r['ux']+=' · Wechsel, Speicherung und Einzelrücknahme aller zwölf Optionen unter Linux'
        # Explicit test scope of this development cycle. A client run here is headless.
        covered={
            '024':('PrecisionTests','DOSIERUNG','Routenentwurf mit gemischten Zehntellitern'),
            '039':('TrialTests','BEETVERGLEICH','Paarversuch, Kostenanteile und zwei Ernten mit Ladepunkt'),
            '040':('WaterBookTests','WASSERKARTE','Auswaschung und kumulierter Standortstress'),
            '042':('PrecisionTests','DOSIERUNG','Auftrag, Verbrauch und Bestandsabgleich bis 0,1 l'),
            '043':('WaterBookTests','WASSERBUCH','Mischungen mit Tankwasser, Proben und Aufbereitung'),
            '063':('LotChecks','PRÜFPLAN','Teilsperre, Kühlung und Freigabe über den Neustart'),
            '064':('LotChecks','PRÜFPLAN','Sperre und Transport konkurrieren um dieselbe Charge'),
            '069':('FinanceTests','HOFKASSE','Fremdkapital, Zins und Betriebsergebnis trennen'),
            '072':('FinanceTests','HOFKASSE','Raten, Stundung, Gegenkonto, Teileverkauf und Sanierung'),
            '091':('FinanceTests','HOFKASSE','Warnung bis zur Fälligkeit'),
            '106':('TrialTests','VERSUCHSKARTE','Kamerafokus, Versuchsschilder, Salzwert mit Filter'),
            '130':('PrecisionTests','DOSIERUNG','Regler, Zahlenfeld, Minus und Plus'),
            '136':('GuideTests','HOFWEGE','Einstieg über Voraussetzungen und Ziel'),
            '137':('GuideTests','HOFWEGE','Erstzugang, Postfach und Einstellungen'),
            '138':('GuideTests','HOFWEGE','Zeichenvarianten, Suchrang und direkter Einstieg')
        }
        if k in covered:
            logic,client,scope=covered[k]
            r['logic']+=' · TalTests/'+logic+'.cs · '+scope
            r['integration']+=' · Tal/QualityChecks.cs · '+client+' unter Linux ohne Bildausgabe'
            r['ux']+=' · '+scope+'. Menschliche Abnahme offen.'
            r['quality']='Neue Ansichten und visuelle Änderungen in 0.2.0.26 offen. Frühere Bildprüfungen gelten nur für den damaligen Stand.'
        if k=='039':
            r['balance']='Zwei Radieschenbeete. Tagespreis und Festpreis, Wassergebühr, Saat zum Nachkaufwert. Keine Vollkosten.'
            r['improve']='Wiederholungen, Messunsicherheit und Abgrenzung von Arbeits- und Transportkosten.'
        if k=='072':
            r['balance']='25.074 Centpläne, Rückstand mit und ohne Sanierung. Kreditlimit, regionale Ausfälle und langfristige Zinsen weiter vergleichen.'
            r['improve']='Versicherung, NPC-Betriebe und Übernahmen bleiben offen.'
        if k=='111':r['integration']+=' · Prüfung der alten Spielstände und der Marktphasen aus 0.2.0.21 im Ladevergleich.'
        station={'017':'Bedarf und Baustellenlieferung','018':'96 Kübelpflanzen aufstellen und einlagern','021':'sechs Bauten mit phasenweisem Materialverbrauch','022':'Zugang zu allen 158 Regalen in vier Ausrichtungen','023':'Spaten erst nach Ankunft wirksam','034':'Discovery aus Lieferung pflanzen','062':'Marktwagen, Abholung und Transport','065':'gemeinsamer Bestand und Kasse','139':'Regale und Verkaufsartikel'}.get(k)
        if station:
            r['logic']+=' · TalTests/HallTests.cs · '+station
            if k in ('017','021','022','062','065','139'):
                r['integration']+=' · Tal/HallChecks.cs · '+('BAUPLATZ 3D' if k in ('017','021') else 'MARKTHALLE 3D')+' unter Linux ohne Bildausgabe'
            r['quality']='0.2.0.26 · Bild, Ton, Windows und persönliche Abnahme offen.'
        if k in ('132','133','134','136','137','138','142'):
            r['logic']+=' · TalCore/Wegweiser.psv und Walkthrough.cs · Themen, Ziele und Lernschritte'
            r['integration']+=' · Tal/HallChecks.cs · HILFE 3D unter Linux. Nachweis für Rückkehr, Verweise und Einstieg am Markt, kein Volltest aller Hinweise.'
            r['ux']+=' · Weitere Sperrgründe, Hilfen für Fachwerte und individuelle Erstnutzung offen.'
        if k in ('017','062','065','131','139'):
            r['logic']+=' · TalCore/ShoppingRoute.cs und TalTests/HallTests.cs · RUNDGANG und MARKTLISTE, bestätigter Teilkauf, Wagenlimit und Restliste.'
            r['integration']+=' · Godot LISTE 3D unter Linux · zwei Regalstopps bis zur Verwendung am Beet. Projektkauf separat im Kern.'
        if k in ('065','136','139'):
            r['logic']+=' · RESTLISTE prüft den Teilkauf bei fehlender Küche und die gemeinsame Glasgrenze.'
            r['integration']+=' · REST 3D unter Linux öffnet die Küchenplanung aus der Einkaufsliste ohne Buchung.'
        if k in ('031','032','139'):
            r['logic']+=' · TalCore/SeedDemand.cs · SAATBEDARF vergleicht Packungspreise und verplante Portionen.'
            r['integration']+=' · Tal/SeedShopping.cs und HallChecks.cs · gewählte Saat aus der Lieferung verwenden.'
        if k in ('136','138','142'):
            r['logic']+=' · TalCore/Glossary.cs · BEGRIFFE und LERNFORTSCHRITT im Kern.'
            r['integration']+=' · ORIENTIERUNG 3D · Tippfehler, Verweise, Ratenplan, Nachtkosten und Lernpause. Manuelle Beurteilung offen.'
        if k=='111':
            r['logic']+=' · TalCore/SnapshotRules.cs · Reihenfolge, Entnahme, Wagenlimit und ungültiger Lernfortschritt.'
        if k in ('017','021','062','131','134','136','142'):
            r['logic']+=' · TalCore/Readiness.cs und TalTests/HallTests.cs · MATERIALPLAN prüft Rücklage, Teilkauf, Zulauf, Laden und Montage.'
            r['integration']+=' · Tal/MaterialWindow.cs und Tal/HallChecks.cs · MATERIAL 3D unter Linux.'
        if k in ('070','131','134','136','142'):
            r['logic']+=' · TalCore/Readiness.cs und TalTests/WorkshopTests.cs · REZEPTPRÜFUNG vergleicht 36 Kombinationen einschließlich Abbruch.'
            r['integration']+=' · Tal/RecipeWindow.cs und Tal/ContentChecks.cs · REZEPT 3D unter Linux, Apfelmus bis Abholung.'
        if k in ('040','134','136','142'):
            r['integration']+=' · Tal/FreightChecks.cs · KOMPOSTHILFE 3D prüft Kasse und Chargen.'
        if k in ('017','021','040','062','070','131','134','136','142'):
            r['quality']='0.2.0.26 · Sichtprüfung, Ton, Windows und persönliche Abnahme offen.'
        if k in ('044','068','131','134','136','142'):
            r['logic']+=' · TalTests/CoolingTrials.cs · KÜHLVERGLEICH prüft Betrieb, Stromlimit und Guthaben mit zwei Schuppen bis zur Nachtabrechnung.'
            r['integration']+=' · Tal/FreightChecks.cs · STROMPLAN 3D unter Linux mit F1, Rückweg und Übernahme.'
        if k in ('064','065','068','131','134','136','139','142'):
            r['logic']+=' · TalCore/DispatchAdvice.cs und TalTests/CoolingTrials.cs · TOURALTERNATIVEN prüfen Lager, Sperren, Nachfrage, Kasse und Umlagerung.'
            r['integration']+=' · Tal/FreightChecks.cs · TOURENTWURF 3D unter Linux mit voller Zelle, Mengenwahl und Rücknahme.'
        if k in ('017','040','070','131','134','136','142'):
            r['integration']+=' · Tal/DetailReturn.cs · Rückwege unter Linux. '+{'017':'BAURÜCKWEG 3D','040':'KOMPOSTHILFE 3D','070':'REZEPTRÜCKWEG 3D'}.get(k,'BAURÜCKWEG 3D und REZEPTRÜCKWEG 3D')+'.'
        if k in ('017','040','044','064','065','068','070','131','134','136','139','142'):
            r['quality']='0.2.0.26 · Teilprüfung unter Linux. Vollständige Sichtprüfung, Ton, Windows und persönliche Abnahme offen.'
        if k in ('130','131','132','133','134','136','137','138','139','141','142'):
            r['quality']='0.2.0.26 · Automatisierte Teilprüfung. Windows, Sichtprüfung, Ton und menschliche Spielbarkeit offen.'
            if k in ('131','136','137','142'):
                r['logic']+=' · TalCore/Counsel.cs und TalTests/CounselTests.cs · HOFRAT prüft Budget, Transport, Frist, Speichergrenzen und Kategorien.'
            r['integration']+=' · Tal/GuidanceChecks.cs · '+{
                '138':'WISSEN 3D mit Favoriten, Verlauf und zehn Filtern',
                '139':'WISSEN 3D mit Vergleich und Fachmarkt',
                '141':'WISSEN 3D prüft Index und Filter, Laufzeitmessung offen',
                '136':'ANLEITUNGEN 3D und EINSTIEG 3D mit Zoom und Drehung',
                '131':'ANLEITUNGEN 3D mit Kostenseite bei unverändertem Spielstand',
                '132':'ANLEITUNGEN 3D mit geometrischer Prüfung der Bedienziele',
                '142':'ANLEITUNGEN 3D und Tools/Methoden/GuideAudit.cs für Menüs und Navigationsziele'
            }.get(k,'SPERRGRÜNDE 3D mit F8, Fixieren, Objekt und Rückkehr')+' unter Linux.'
        if commitments[k]:
            r['accept']+=' '+' '.join(commitments[k])
        r['audit']=' · '.join(n+' – '+r[t] for n,t in [('Logik','logic'),('Integration','integration'),('Balance','balance'),('Bedienung','ux'),('Bild','quality'),('Performance','performance'),('Windows','windows'),('Mensch','human')])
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

Der Vergleich erfasst die Hauptlinie und die separat archivierte Alpha 3. A3/ bezeichnet den Pfad unter native/ in Git-Zweig archiv/alpha-3. [Symbole](docs/Hofgarten/Archiv/Funktionen.tsv) und [Entscheidungen](docs/Hofgarten/Archiv/Entscheidungen.tsv) sind über den fachlichen BP-Bezug mit dieser Tabelle verbunden. Eine thematische Nähe belegt keine Methodengleichheit. Die Einzelabnahme bleibt offen. Originaltexte, gegenwärtige Umsetzung und Messergebnisse haben getrennte Status.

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
