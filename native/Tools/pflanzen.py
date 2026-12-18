"""Bloom Studio. Audit the source names, edit a copy and run the real simulator in isolation."""
import argparse, csv, io, json, re, shutil, subprocess as sp, tempfile
from pathlib import Path
from decimal import Decimal
ROOT = Path(__file__).resolve().parents[2]
DOC = ROOT / 'docs/Weitental2'
SRC = ROOT / 'native/TalCore/Flora'
OUT = DOC / 'Pflanzenbestand.tsv'

def require(cond, msg):
    if not cond:
        raise ValueError(msg)

def records(name):
    with (SRC/(name+'.psv')).open(encoding='utf-8') as f:
        rows = list(csv.reader(f, delimiter='|'))
    items = {r[0]:r[1:] for r in rows[1:]}
    require(all(len(r)==len(rows[0]) and r[0] for r in rows) and len(items)==len(rows)-1, name)
    return items

def table():
    raw = (DOC/'BOTANIK_AUFTRAG.md').read_text(encoding='utf-8').split('\n## 2.')[0]
    groups = re.findall(r'^### [A-Z]\s*\n(.+)\.$',raw,re.M)
    requested = [label for g in groups for label in g.split(', ')] + re.findall(r'^- (.+)$',raw,re.M)
    names, taxa, sources = map(records,['Namen','Taxa','Belege'])
    require(len(names)==len(requested)==231 and all(names[f'FL-{i:03d}'][0]==label for i,label in enumerate(requested,1)), 'Originalwortlaut oder ID abweichend')
    catalog = json.loads((SRC/'Kulturen.json').read_text(encoding='utf-8'))
    crops = {p['ref']:p for p in catalog['crops']}
    require(len(crops)==len(catalog['crops']) and crops.keys()<=names.keys(),'Profilbezug')
    stream=io.StringIO()
    write=csv.writer(stream,delimiter='\t',lineterminator='\n').writerow
    write('ID|Originalname|Gruppe|Taxon|Familie|Wissenschaftlicher Name|Rang|Suchnamen|Hinweis|Warnung|Stand der Quellen|Referenzen|Schema|Ausgabe|Spielprofil|Grafik|Prüfung|Produkt|Änderungspfad'.split('|'))
    for code,(name,taxon,rank,alt,note,danger,evidence) in names.items():
        group,family,latin=taxa[taxon]
        p=crops.get(code,{})
        new=bool(p.get('good'))
        links=[sources[k][0] for k in evidence.split(',')]
        require(not p or (evidence!='auftrag' and group=='Pflanze' and (not danger or code=='FL-025')), 'Sperre '+code)
        state='Zuordnung vorläufig' if evidence=='auftrag' else 'Quellenbezug zum Namen oder Hinweis, fachliche Detailprüfung offen'
        visual=p.get('model','Bestand' if p else 'Kein Anbaumodell')
        test='Kulturfolge und Spielprobe' if new else 'Bestandsprofil' if p else 'Index und Anbausperre'
        write([code,name,group,taxon,family,latin,rank,alt,note,danger,state,' · '.join(links),catalog['schema'],catalog['edition'],
               p.get('key','Nur Lexikon'),visual,test,p.get('process',{}).get('name',''),'git log -S '+code+' -- native/TalCore/Flora'])
    return stream.getvalue()

def draft(doc, edits):
    bounds={'good.seed':(Decimal('0.01'),200),'good.base':(Decimal('0.01'),200),
            'good.across':(2,6),'good.rows':(2,6),'good.days':(2,40),'good.water':(1,80),
            'good.yield':(1,4),'good.n':(1,60),'good.p':(1,60),'good.k':(1,60),
            'height':(5,1000),'root':(1,3),'peak':(1,80),'emergence':(1,80),'keep':(1,90)}
    profiles = {p['key']:p for p in doc['crops'] if 'good' in p}
    for key,field,text in edits:
        require(key in profiles and field in bounds, 'Unbekannte Kultur oder Feld')
        number=Decimal(text.replace(',','.'))
        lo,hi=bounds[field]
        money=field in ('good.seed','good.base')
        require(number.is_finite() and lo<=number<=hi and number==number.quantize(Decimal('.01') if money else Decimal('1')),field+' außerhalb des Bereichs oder zu viele Stellen')
        p=profiles[key]
        target=p['good'] if field.startswith('good.') else p
        target[field.split('.')[-1]]=float(number) if money else int(number)
    for p in profiles.values():
        g=p['good']
        require(p['emergence']<=g['water']<=p['peak'] and g['regrow']<g['days'],'Wachstumsfolge '+p['key'])
    return doc

def trial(doc):
    # No edits to the live content, .NET build products or save files.
    with tempfile.TemporaryDirectory() as d:
        path=Path(d)
        shutil.copy(ROOT/'native/Directory.Build.props',path)
        for folder in ('Core','TalCore','TalTests'):
            shutil.copytree(ROOT/'native'/folder,path/folder,ignore=shutil.ignore_patterns('bin','obj'))
        (path/'TalCore/Flora/Kulturen.json').write_text(json.dumps(doc,ensure_ascii=False,indent=2),encoding='utf-8')
        sp.run(['dotnet','build','TalTests','-c','Release','-m:1','-v:q','-p:UseSharedCompilation=false'],cwd=path,check=True)
        log=sp.check_output(['dotnet','TalTests/bin/Release/net11.0/Tal.Tests.dll','--flora-years','1'],cwd=path,text=True)
        results=[json.loads(line) for line in log.splitlines()]
        require(len(results)==11 and all(r['loads']==1 for r in results),'Jahresprobe')
        for r in results:
            print(r['crop'],r['units'],'Stück',r['litres'],'l',f"{r['balance']:.2f}",'EUR')

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check',action='store_true',help='Daten und TSV vergleichen')
    parser.add_argument('--export',action='store_true',help='Prüftabelle neu erzeugen')
    parser.add_argument('--set',nargs=3,action='append',metavar=('KULTUR','FELD','WERT'))
    parser.add_argument('--draft',type=Path,help='Neue JSON-Datei nach erfolgreichem Probelauf')
    args=parser.parse_args()
    require(bool(args.set)==bool(args.draft),'--set benötigt --draft und umgekehrt')
    require(not (args.export and args.check),'Getrennt exportieren und prüfen')
    lines=table()
    if args.export:
        OUT.write_bytes(lines.encode('utf-8'))
    else:
        require(OUT.read_text(encoding='utf-8')==lines,'Prüftabelle neu erzeugen')
    print('OK Botanik · alle 231 Originalnamen, Quellbezüge, Freigaben und Taxonverweise')
    raw=(SRC/'Kulturen.json').read_text(encoding='utf-8')
    for edit in [('bean','good.seed','0,001'),('bean','good.across','3.5'),('pea','good.water','1'),('FL-230','root','1')]:
        try:
            draft(json.loads(raw),[edit])
        except ValueError:
            continue
        raise RuntimeError('Unzulässige Änderung akzeptiert')
    if args.draft:
        require(not args.draft.exists() and not args.draft.resolve().is_relative_to(SRC.resolve()),'Neue Datei außerhalb Flora angeben')
        doc=draft(json.loads(raw),args.set)
        trial(doc)
        with args.draft.open('x',encoding='utf-8') as target:
            json.dump(doc,target,ensure_ascii=False,indent=2)
            target.write('\n')

if __name__=='__main__':
    main()
