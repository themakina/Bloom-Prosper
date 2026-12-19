"""Gezielte Einstiege für Entwicklung und Review. Referenzen haben keine Ausführungsrechte."""  # ↳ Ergänzt den aktuellen Ausdruck um """Gezielte Einstiege für…
from collections import Counter, defaultdict  # ↳ Bindet collections import Counter, defaultdict ein.
from functools import lru_cache  # ↳ Bindet functools import lru_cache ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
import argparse  # ↳ Bindet argparse ein.
import ast  # ↳ Bindet ast ein.
import json  # ↳ Bindet json ein.
import re  # ↳ Bindet re ein.
import subprocess as sp  # ↳ Bindet subprocess as sp ein.
import sys  # ↳ Bindet sys ein.

import bestand  # ↳ Bindet bestand ein.
from zuordnung import check, records, tsv  # ↳ Bindet zuordnung import check, records, tsv ein.

ROOT = bestand.ROOT  # ↳ Setzt ROOT auf bestand.ROOT
DIR = ROOT / 'docs/Hofgarten'  # ↳ Setzt DIR auf ROOT / 'docs/Hofgarten'
STAND = json.loads((DIR/'Pruefstand.json').read_text(encoding='utf-8'))  # ↳ Setzt STAND auf json.loads((DIR/'Pruefstand.json')…
EXCLUDED = {'.godot', 'bin', 'obj', '.git', 'node_modules'}  # ↳ Setzt EXCLUDED auf {'.godot', 'bin', 'obj', '.git'…
RUNTIME = ('native/Tal/', 'native/TalCore/', 'native/Core/', 'native/TalTests/', 'native/Checks/')  # ↳ Setzt RUNTIME auf ('native/Tal/'…


def areas(directory=DIR, root=ROOT):  # ↳ Definiert die Funktion areas
    files = {}  # ↳ Setzt files auf {}
    for ids, role, folder, patterns in records(directory/'Bereiche.psv'):  # ↳ Steuert die Schleife mit ids, role, folder, patterns in…
        for pattern in patterns.split():  # ↳ Steuert die Schleife mit pattern in patterns.split()
            group = []  # ↳ Setzt group auf []
            for p in sorted((root/folder).glob(pattern if '.' in pattern else pattern+'.cs')):  # ↳ Steuert die Schleife mit p in sorted((root/folder).glob(pattern if '.'…
                f = p.relative_to(root)  # ↳ Setzt f auf p.relative_to(root)
                if EXCLUDED.intersection(f.parts):  # ↳ Prüft die Bedingung EXCLUDED.intersection(f.parts)
                    continue  # ↳ Springt zum nächsten Durchlauf.
                check(p.is_file() and p.resolve().is_relative_to(root.resolve()), 'Ungültiges Modul '+str(f))  # ↳ Prüft die Voraussetzung p.is_file() and…
                name = f.as_posix()  # ↳ Setzt name auf f.as_posix()
                check(name not in files, 'Doppelte Dateizuständigkeit '+name)  # ↳ Prüft die Voraussetzung name not in files, 'Doppelte Dateizuständigkeit…
                files[name] = dict(role=role, ids=ids.split())  # ↳ Setzt files[name] auf dict(role=role, ids=ids.split())
                group.append(name)  # ↳ Ruft group.append auf.
            check(group, 'Moduldatei fehlt '+folder+'/'+pattern)  # ↳ Prüft die Voraussetzung group, 'Moduldatei fehlt '+folder+'/'+pattern)
    return files  # ↳ Liefert files


def code_paths():  # ↳ Definiert die Funktion code_paths
    return {f.relative_to(ROOT).as_posix() for part in ('native','vorschau')  # ↳ Erkennt auch versehentlich wiederhergestellte Vorschauquellen.
            for f in (ROOT/part).rglob('*.cs') if not EXCLUDED.intersection(f.relative_to(ROOT).parts)}  # ↳ Steuert die Schleife mit f in (ROOT/part).rglob('*.cs') if not…


def changed(base):  # ↳ Definiert die Funktion changed
    """Include renames as both paths so both sets of owners need review."""  # ↳ Ergänzt changed um """Include renames as both paths so…
    tip = bestand.rev(base)  # ↳ Setzt tip auf bestand.rev(base)
    dirty = bestand.git('diff','--no-renames','--name-only','-z',tip).split(b'\0')  # ↳ Setzt dirty auf bestand.git('diff','--no-renames'…
    dirty += bestand.git('ls-files','--others','--exclude-standard','-z').split(b'\0')  # ↳ Aktualisiert dirty über += mit bestand.git('ls-files','--others','--exclude-sta…
    return {p.decode() for p in dirty if p}  # ↳ Liefert {p.decode() for p in dirty if p}


ARCHIVES = {  # ↳ Bindet jedes frühere Verzeichnis an sein Thema und die geprüften Git-Bäume.
    'native/Client': ('008', '2D-Archiv', {  # ↳ Bewahrt die Herkunft der früheren 2D-Darstellung.
        b'0a8a06e0844a68999a746e1d3372e86c0bd2b8cf90f6bf09599ad1e4ebd8cc01',  # ↳ Eingefrorener 2D-Stand vor der Kommentierung.
        b'287ecc564441a7bd4ad1b5cf8d96f0c19bd776aa0610bb1b779ba079770f6900'}),  # ↳ Derselbe geprüfte Bestand mit Zeilenerklärungen.
    'vorschau': ('065', 'Vorschau-Archiv', {  # ↳ Unterscheidet die entfernte Fachmarktansicht vom spielbaren Markt.
        b'f25978575225a6a68fc8756335ab122c0d444721ef5cfc6b03e7e540253a7496',  # ↳ Vergleichsbasis des Prüfstands 1.4.
        b'b98d67b44c0166cd2460ee3ea4a238d6614d0ec074d943f53c43239d2a22116e',  # ↳ Veröffentlichung 1.3 mit älteren JavaScript-Proben.
        b'4aac99e1487590052c2ee7bd37da07d6f1f31f45d8d0090902148d0343d973c5'}),  # ↳ Letzter geprüfter Bestand vor der Entfernung.
}  # ↳ Andere Baumstände benötigen eine eigene Prüfung.


def archived_sources(base):  # ↳ Liefert Thema und Archiv je bestätigtem Abgang.
    retired = {}  # ↳ Ohne geprüfte Herkunft gibt es keine Ausnahme.
    if not base:  # ↳ Der Arbeitsplan kann auch ohne Vergleich aufgerufen werden.
        return retired  # ↳ Beschränkt den Arbeitsplan auf die aktiven Quellen.
    tip = bestand.rev(base)  # ↳ Verwendet nur einen durch Git bestätigten Commit.
    for folder, (topic, label, known) in ARCHIVES.items():  # ↳ Prüft jeden Archivbereich unabhängig.
        entry = bestand.git('ls-tree',tip,'--',folder).split()  # ↳ Liest die Objektkennung des damaligen Verzeichnisses.
        if len(entry)!=4 or entry[1]!=b'tree' or entry[2] not in known:  # ↳ Erkennt ausschließlich den vollständigen geprüften Baum an.
            continue  # ↳ Unbekannte Fassungen bleiben prüfpflichtig.
        paths = bestand.git('ls-tree','-rz','--name-only',tip,'--',folder).decode().split('\0')  # ↳ Liest nur die Namen aus dem bestätigten Bestand.
        for path in paths:  # ↳ Ordnet einzelne Abgänge ihrem früheren Thema zu.
            if path.endswith('.cs') and not (ROOT/path).exists():  # ↳ Reaktivierte Dateien bleiben vollständig prüfpflichtig.
                retired[path] = (topic, label)  # ↳ Behält Thema und Archivname für den Methodenbericht.
    return retired  # ↳ Verwendet dieselbe Zuordnung für Bericht und Arbeitsplan.


def neighbours():  # ↳ Definiert die Funktion neighbours
    graph = defaultdict(set)  # ↳ Setzt graph auf defaultdict(set)
    for code, _, _, _, _, _, links, *_ in records(DIR/'Funktionen.psv'):  # ↳ Steuert die Schleife mit code, _, _, _, _, _, links, *_ in…
        for link in links.split():  # ↳ Steuert die Schleife mit link in links.split()
            if link == '–':  # ↳ Prüft die Bedingung link == '–'
                continue  # ↳ Springt zum nächsten Durchlauf.
            node = code.split('.')[0]  # ↳ Startet node = code.split('.')[0]
            graph[node].add(link)  # ↳ Ergänzt neighbours um graph[node].add(link)
            graph[link].add(node)  # ↳ Ergänzt neighbours um graph[link].add(node)
    return graph  # ↳ Liefert graph


def projects():  # ↳ Definiert die Funktion projects
    result={}  # ↳ Setzt result auf {}
    for file in sorted((ROOT/'native').rglob('*.csproj')):  # ↳ Steuert die Schleife mit file in…
        if EXCLUDED.intersection(file.relative_to(ROOT).parts):  # ↳ Prüft die Bedingung EXCLUDED.intersection(file.relative_to(ROOT).par…
            continue  # ↳ Springt zum nächsten Durchlauf.
        name=file.relative_to(ROOT).as_posix()  # ↳ Setzt name auf file.relative_to(ROOT).as_posix()
        def source(relative):  # ↳ Definiert die Funktion source
            path=(ROOT/relative).resolve()  # ↳ Setzt path auf (ROOT/relative).resolve()
            check(path.is_file() and path.is_relative_to(ROOT),'Projektverweis '+relative)  # ↳ Prüft die Voraussetzung path.is_file() and…
            return path.read_text(encoding="utf-8")  # ↳ Liefert path.read_text(encoding="utf-8")
        targets=bestand.project_references(name,source(name),source)  # ↳ Setzt targets auf bestand.project_references(name,so…
        for target in targets:  # ↳ Steuert die Schleife mit target in targets
            source(target)  # ↳ Ruft source auf.
        result[name]=targets  # ↳ Setzt result[name] auf targets
    return result  # ↳ Liefert result


@lru_cache(maxsize=1)  # ↳ Konfiguriert die folgende Deklaration mit @lru_cache(maxsize=1)
def comparison():  # ↳ Definiert die Funktion comparison
    # Retain no cross-run analysis cache. The SDK performs its own incremental build.
    sp.run(['dotnet','build',str(ROOT/'native/Tools/Methoden'),'-c','Release','-m:1',  # ↳ Ruft sp.run auf.
            '-p:UseSharedCompilation=false','-v:q'],check=True,stdout=sys.stderr)  # ↳ Legt den Eintrag -p fest.
    commits=[STAND[k] for k in ('base','code','results')]  # ↳ Setzt commits auf [STAND[k] for k in…
    for ref in commits:  # ↳ Steuert die Schleife mit ref in commits
        check(re.fullmatch(r'[0-9a-f]{40}|[0-9a-f]{64}',ref) and bestand.rev(ref)==ref,'Prüfstand unbekannt')  # ↳ Prüft die Voraussetzung re.fullmatch(r'[0-9a-f]{40}|[0-9a-f]{64}',ref)…
    for a,b in zip(commits,commits[1:]):  # ↳ Steuert die Schleife mit a,b in zip(commits,commits[1:])
        check(sp.run(['git','merge-base','--is-ancestor',a,b],cwd=ROOT).returncode==0,'Falsche Prüfreihenfolge')  # ↳ Prüft die Voraussetzung sp.run(['git','merge-base','--is-ancestor',a,b]…
    snapshots=[]  # ↳ Setzt snapshots auf []
    for ref in commits[:2]:  # ↳ Steuert die Schleife mit ref in commits[:2]
        inputs={k:v for k,v in bestand.tree(ref).items() if k.endswith('.cs')}  # ↳ Setzt inputs auf {k:v for k,v in…
        snapshots.append(bestand.methods(bestand.sources(inputs)))  # ↳ Ruft snapshots.append auf.
    return snapshots  # ↳ Liefert snapshots


def symbol_names(row):  # ↳ Definiert die Funktion symbol_names
    # Records, auto-properties and accessors are not all methods.
    path=row['symbol'].split('(')[0].split('.')  # ↳ Setzt path auf row['symbol'].split('(')[0].split(…
    if path[-1] in ('get','set','init','ctor'):  # ↳ Prüft die Bedingung path[-1] in ('get','set','init','ctor')
        path=path[:-1]  # ↳ Setzt path auf path[:-1]
    def names(parts):  # ↳ Erhält den kurzen, typbezogenen und vollständig qualifizierten Zugriff.
        return {parts[-1],'.'.join(parts[-2:]),'.'.join(parts)}  # ↳ Dieselbe Auswahl gilt mit und ohne Typparameter.
    found=names(path)  # ↳ Bewahrt die exakte Schreibweise aus dem Roslyn-Verzeichnis.
    member=re.sub(r'(?<=\w)<\s*@?\w+(?:\s*,\s*@?\w+)*\s*>$', '', path[-1])  # ↳ Entfernt nur die abschließende Typparameterliste eines generischen Mitglieds.
    if member!=path[-1]:  # ↳ Belässt den umgebenden Typ und alle konkreten Parameter unverändert.
        found.update(names([*path[:-1],member]))  # ↳ So bleibt auch Place<TState> über den Fachbezug Place erreichbar.
    return found  # ↳ Andere Mitglieder oder Dateien erhalten keinen Treffer.


class Index:  # ↳ Definiert die Klasse Index
    def __init__(self, rows):  # ↳ Definiert die Funktion __init__
        self.by_name=defaultdict(list)  # ↳ Setzt self.by_name auf defaultdict(list)
        for row in rows:  # ↳ Steuert die Schleife mit row in rows
            for name in symbol_names(row):  # ↳ Steuert die Schleife mit name in symbol_names(row)
                self.by_name[row['file'],name].append(row)  # ↳ Ergänzt __init__ um self.by_name[row['file'],name].appen…

    def verify(self, path, name):  # ↳ Definiert die Funktion verify
        file=ROOT/path  # ↳ Setzt file auf ROOT/path
        check(file.is_file() and file.resolve().is_relative_to(ROOT),'Datei fehlt '+path)  # ↳ Prüft die Voraussetzung file.is_file() and…
        if not name:  # ↳ Prüft die Bedingung not name
            return []  # ↳ Liefert []
        if path.endswith('.py'):  # ↳ Prüft die Bedingung path.endswith('.py')
            nodes=[n for n in ast.walk(ast.parse(file.read_text(encoding='utf-8')))  # ↳ Setzt nodes auf [n for n in…
                   if isinstance(n, (ast.FunctionDef,ast.ClassDef)) and n.name==name]  # ↳ Prüft die Bedingung isinstance(n, (ast.FunctionDef,ast.ClassDef))…
            check(nodes,'Python-Symbol fehlt '+name)  # ↳ Prüft die Voraussetzung nodes,'Python-Symbol fehlt '+name)
            return [dict(symbol=name,line=n.lineno) for n in nodes]  # ↳ Liefert [dict(symbol=name,line=n.lineno) for n in nodes]
        hits=self.by_name.get((path,name),[])  # ↳ Setzt hits auf self.by_name.get((path,name),[])
        check(hits, 'Symbol fehlt oder verschoben · '+path+' '+name)  # ↳ Prüft die Voraussetzung hits, 'Symbol fehlt oder verschoben · '+path+'…
        return hits  # ↳ Liefert hits

    def migration(self, text, tests=False):  # ↳ Definiert die Funktion migration
        if text=='–':return  # ↳ Prüft die Bedingung text=='–':return
        path=''  # ↳ Setzt path auf ''
        seen=set()  # ↳ Setzt seen auf set()
        for token in re.split(r', | und ',text):  # ↳ Steuert die Schleife mit token in re.split(r', | und ',text)
            if re.match(r'[A-Za-z0-9_./]+\.(cs|json|py|psv)\b',token):  # ↳ Prüft die Bedingung re.match(r'[A-Za-z0-9_./]+\.(cs|json|py|psv)\b'…
                path,_,name=token.partition(' ')  # ↳ Ergänzt migration um path,_,name=token.partition(' ')
                path='native/'+path  # ↳ Setzt path auf 'native/'+path
            else:  # ↳ Verarbeitet den übrigen Fall.
                name=token  # ↳ Setzt name auf token
            check(path and (path,name) not in seen,'Doppelter oder unklarer Bezug '+token)  # ↳ Prüft die Voraussetzung path and (path,name) not in seen,'Doppelter…
            seen.add((path,name))  # ↳ Ruft seen.add auf.
            if tests and name and (path,name) not in self.by_name and path.endswith('.cs'):  # ↳ Prüft die Bedingung tests and name and (path,name) not in…
                check(name in (ROOT/path).read_text(encoding='utf-8'),'Unbelegte Teststelle '+path+' '+name)  # ↳ Prüft die Voraussetzung name in…
            else:  # ↳ Verarbeitet den übrigen Fall.
                self.verify(path,name)  # ↳ Ruft self.verify auf.


def risks(rows, files):  # ↳ Definiert die Funktion risks
    result=[]  # ↳ Setzt result auf []
    for t in ('Hud','Valley','Main'):  # ↳ Steuert die Schleife mit t in ('Hud','Valley','Main')
        found=[m for m in rows if m['kind']=='MethodDeclaration' and m['symbol'].startswith('Tal.'+t+'.')  # ↳ Setzt found auf [m for m in rows if…
               and files.get(m['file'],{}).get('role') in ('Client','Kern','Messwerkzeug','Szenario')]  # ↳ Ergänzt risks um and…
        for r in sorted(found,key=lambda r:-r['shape']['cc'])[:3]:  # ↳ Steuert die Schleife mit r in sorted(found,key=lambda…
            result.append([t,len(found),len({m['file'] for m in found}),r['file'],r['symbol'],r['shape']['cc'],r['shape']['depth'],r['shape']['lines']])  # ↳ Ruft result.append auf.
    return result  # ↳ Liefert result


def paired_changes(before,now,pairs):  # ↳ Definiert die Funktion paired_changes
    found=bestand.match(before,now)  # ↳ Setzt found auf bestand.match(before,now)
    keys=lambda row:(row['file'],row['symbol'],row['hash'])  # ↳ Setzt keys auf lambda…
    missing={keys(a):a for kind,a,b in found if kind=='nicht zugeordnet'}  # ↳ Setzt missing auf {keys(a):a for kind,a,b in found…
    added={keys(b):b for kind,a,b in found if kind=='neu'}  # ↳ Setzt added auf {keys(b):b for kind,a,b in found…
    reviewed=[]  # ↳ Sammelt die mit Pfad, Symbol, Tokenhash und Begründung bestätigten Änderungen.
    groups=defaultdict(list)  # ↳ Gruppiert bewusst zusammengeführte Kopien unter ihrem neuen Ziel.
    for *old,new_path,new_name,new_hash,reason in pairs:  # ↳ Liest jede einzelne Entscheidung aus Signaturen.psv.
        groups[new_path,new_name,new_hash].append((tuple(old),reason))  # ↳ Bewahrt jeden früheren Pfad mit seiner Begründung auf.
    for target,origins in groups.items():  # ↳ Ordnet jedes neue Ziel nur einmal zu.
        right=added.pop(target,None)  # ↳ Verlangt ein bisher unzugeordnetes neues Symbol mit genau diesem Tokenhash.
        check(right,'Unbekanntes Signaturziel '+target[1])  # ↳ Erkennt spätere Änderungen am neuen Ziel.
        for origin,reason in origins:  # ↳ Prüft jede Herkunft einzeln, auch bei vielen gleichen Hilfsmethoden.
            left=missing.pop(origin,None)  # ↳ Verhindert die mehrfache Verwendung desselben alten Symbols.
            check(left and reason.strip(),'Signaturprüfung ungültig '+origin[1])  # ↳ Lehnt veraltete Hashes und fehlende Begründungen ab.
            if len(origins)>1:  # ↳ Mehrere Vorgänger dürfen nur bei unverändertem Methodenrumpf zusammenlaufen.
                check(left['body'] and left['body']==right['body'],'Abweichender Methodenrumpf '+origin[1])  # ↳ Vergleicht die Roslyn-Token des Rumpfs einschließlich aller Literale.
                change='Zusammengeführt'  # ↳ Hält den früheren Pfad im Bericht sichtbar.
            else:  # ↳ Normale Signaturwechsel bleiben einzeln nachvollziehbar.
                change='Verschiebung' if left['hash']==right['hash'] else 'Überarbeitet'  # ↳ Unterscheidet reine Ortswechsel und geänderte Deklarationen.
            reviewed.append((change,left,right,reason))  # ↳ Schreibt eine nachvollziehbare Beziehung je Vorgänger.
    for kind,a,b in found:  # ↳ Steuert die Schleife mit kind,a,b in found
        if kind=='neu' and keys(b) not in added:continue  # ↳ Prüft die Bedingung kind=='neu' and keys(b) not in added:continue
        if kind=='nicht zugeordnet' and keys(a) not in missing:continue  # ↳ Prüft die Bedingung kind=='nicht zugeordnet' and keys(a) not in…
        yield kind,a,b,'Fachvergleich offen'  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    yield from reviewed  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.


def inspect_sources(by, evidence, write):  # ↳ Definiert die Funktion inspect_sources
    files=areas()  # ↳ Setzt files auf areas()
    for f,info in files.items():  # ↳ Steuert die Schleife mit f,info in files.items()
        check(set(info['ids'])<=set(by) and len(info['ids'])==len(set(info['ids'])), 'Modulbezug '+f)  # ↳ Prüft die Voraussetzung set(info['ids'])<=set(by) and…
    missing=code_paths()-set(files)  # ↳ Setzt missing auf code_paths()-set(files)
    check(not missing,'Nicht registrierte C#-Dateien '+', '.join(sorted(missing)))  # ↳ Prüft die Voraussetzung not missing,'Nicht registrierte C#-Dateien '+'…
    outstanding=changed(STAND['code'])  # ↳ Setzt outstanding auf changed(STAND['code'])
    stale=sorted(p for p in outstanding if p.startswith(RUNTIME) or p.endswith('.cs'))  # ↳ Setzt stale auf sorted(p for p in outstanding if…
    check(not stale,'Nachweise veraltet. Erst prüfen und Prüfstand erneuern · '+', '.join(stale[:8]))  # ↳ Prüft die Voraussetzung not stale,'Nachweise veraltet. Erst prüfen und…
    proof_changes=changed(STAND['results'])  # ↳ Setzt proof_changes auf changed(STAND['results'])
    for k,r in evidence.items():  # ↳ Steuert die Schleife mit k,r in evidence.items()
        if r['type']!='Register':  # ↳ Prüft die Bedingung r['type']!='Register'
            check(r['log'] not in proof_changes,'Nachweis nachträglich verändert '+k)  # ↳ Prüft die Voraussetzung r['log'] not in proof_changes,'Nachweis…
    before,now=comparison()  # ↳ Ergänzt inspect_sources um before,now=comparison()
    index=Index(now)  # ↳ Setzt index auf Index(now)
    for k,r in evidence.items():  # ↳ Steuert die Schleife mit k,r in evidence.items()
        if r['check']:  # ↳ Prüft die Bedingung r['check']
            check(not r['check'].endswith('.cs') or r['method'],'Testmethode fehlt '+k)  # ↳ Prüft die Voraussetzung not r['check'].endswith('.cs') or…
            hits=index.verify(r['check'],r['method'])  # ↳ Setzt hits auf index.verify(r['check'],r['method'…
            r['testLine']=min((h['line'] for h in hits),default=1)  # ↳ Setzt r['testLine'] auf min((h['line'] for h in…
    for item in by.values():  # ↳ Steuert die Schleife mit item in by.values()
        if item['explicitMigration']:  # ↳ Prüft die Bedingung item['explicitMigration']
            index.migration(item['current'])  # ↳ Ruft index.migration auf.
            index.migration(item['case'],tests=True)  # ↳ Ruft index.migration auf.
    symbols=Counter(r['file'] for r in now)  # ↳ Setzt symbols auf Counter(r['file'] for r in now)
    modules=[['Datei','Rolle','BP','Roslyn-Einträge','Projektverweise']]  # ↳ Setzt modules auf [['Datei','Rolle','BP','Roslyn-Ein…
    dependencies=projects()  # ↳ Setzt dependencies auf projects()
    for f,info in sorted(files.items()):  # ↳ Steuert die Schleife mit f,info in sorted(files.items())
        modules.append([f,info['role'],' '.join('BP-'+x for x in info['ids']),str(symbols[f]),''])  # ↳ Ruft modules.append auf.
    modules.extend([f,'Projekt','', '', ' '.join(v)] for f,v in dependencies.items())  # ↳ Ruft modules.extend auf.
    write('docs/Hofgarten/Module.tsv',tsv(modules))  # ↳ Ruft write auf.
    retired=archived_sources(STAND['base'])  # ↳ Nutzt denselben Archivnachweis für Arbeitsplan und Methodenbericht.
    changes=[]  # ↳ Setzt changes auf []
    for kind,a,b,action in paired_changes(before,now,records(DIR/'Signaturen.psv')):  # ↳ Steuert die Schleife mit kind,a,b,action in…
        if kind=='unverändert':continue  # ↳ Prüft die Bedingung kind=='unverändert':continue
        path=b.get('file') or a['file']  # ↳ Setzt path auf b.get('file') or a['file']
        entry=files.get(path)  # ↳ Verwendet für aktive Quellen die aktuelle Modulzuordnung.
        if kind=='nicht zugeordnet' and path in retired:  # ↳ Kennzeichnet ausschließlich belegte Abgänge.
            topic,kind=retired[path]  # ↳ Übernimmt Thema und Archiv des geprüften Baums.
            action=f"BP-{topic} · {kind} im Git-Stand {STAND['base'][:12]} · {path}"  # ↳ Hält den genauen früheren Pfad im Bericht sichtbar.
            entry={'ids':[topic]}  # ↳ Behält den Bezug zum ursprünglichen Thema.
        # Removal remains visible, even if the corresponding file has disappeared.
        changes.append(dict(kind=kind,oldFile=a.get('file',''),file=b.get('file',''),before=a.get('symbol',''),  # ↳ Ruft changes.append auf.
                            after=b.get('symbol',''),hint=b.get('hint',''),line=b.get('line',a.get('line')),  # ↳ Setzt after auf b.get('symbol',''),hint=b.get('hin…
                            refs=['BP-'+n for n in (entry or {}).get('ids',[])],action=action))  # ↳ Setzt refs auf ['BP-'+n for n in (entry or…
    keys='kind oldFile before file after line hint refs action'.split()  # ↳ Setzt keys auf 'kind oldFile before file after…
    write('docs/Hofgarten/Methoden-'+STAND['version']+'.tsv',tsv([  # ↳ Ruft write auf.
        ['Befund','Quelldatei alt','Symbol alt','Quelldatei neu','Symbol neu','Zeile','Umbenennungskandidat','BP','Prüfauftrag'],  # ↳ Ergänzt inspect_sources um ['Befund','Quelldatei alt','Symbol…
        *[[(' '.join(d[k]) if k=='refs' else d[k]) for k in keys] for d in changes]]))  # ↳ Ergänzt inspect_sources um *[[(' '.join(d[k]) if k=='refs'…
    return index,files,dict(codeCount=len(symbols),symbolsBefore=len(before),symbolsNow=len(now),  # ↳ Liefert index,files,dict(codeCount=len(symbols),symbolsB…
                            change=changes,risks=risks(now,files),risksBefore=risks(before,files),projects=dependencies)  # ↳ Setzt change auf changes,risks=risks(now,files),ris…


def focus(number):
    """Führt von genau einer Teilfunktion zu ihren belegten Quellen und Proben."""
    number = number.removeprefix('BP-')
    tasks = records(DIR/'Funktionen.psv')
    row = next((entry for entry in tasks if entry[0] == number), None)
    if row is None:
        raise ValueError('Unbekannte Teilfunktion BP-'+number)
    _, title, state, access, scope, todo, related, code, proof, _, assets = row
    print('BP-'+number, title, '·', state)
    for label, value in [('Zugang',access),('Heute',scope),('Offen',todo),('Bezüge',related)]:
        if value != '–':
            print(label, '·', value)
    if code != '–':
        for ref in code.split():
            path, symbol = ref.split(':')
            print('Quelle · native/'+path+('' if '.' in path else '.cs'), '·', symbol)
    if assets != '–':
        for path in assets.split():
            print('Daten · native/'+path)
    if proof != '–':
        tests = {key:fields for key,*fields in records(DIR/'Nachweise.psv')}
        for key in proof.split():
            _, path, kind, marker, method = tests[key]
            print(kind, '· native/'+path, '·', method, '·', marker)


def main():  # ↳ Definiert die Funktion main
    parser=argparse.ArgumentParser(description=__doc__)  # ↳ Setzt parser auf argparse.ArgumentParser(descriptio…
    parser.add_argument('bp',nargs='*')  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--diff',metavar='COMMIT',help='Arbeitsbaum gegen Commit einschließlich neuer Dateien')  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--json',action='store_true')  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--fokus',metavar='BP-NNN.NN',help='Zugang, Restarbeit, Dateien und Prüfpunkte einer Teilfunktion')
    args=parser.parse_args()
    if args.fokus is not None:
        if args.bp or args.diff or args.json:
            parser.error('--fokus einzeln aufrufen')
        try:
            focus(args.fokus)
        except (ValueError, KeyError) as error:
            parser.error(str(error))
        return 0  # ↳ Setzt args auf parser.parse_args()
    files=areas()  # ↳ Setzt files auf areas()
    direct={s.removeprefix('BP-').split('.')[0] for s in args.bp}  # ↳ Setzt direct auf {s.removeprefix('BP-').split('.')[…
    diff=changed(args.diff) if args.diff else set()  # ↳ Setzt diff auf changed(args.diff) if args.diff…
    for path in diff:  # ↳ Steuert die Schleife mit path in diff
        direct.update(files.get(path,{}).get('ids',[]))  # ↳ Ruft direct.update auf.
    retired=archived_sources(args.diff)  # ↳ Prüft die früheren Verzeichnisse am gewählten Vergleichsstand.
    archived=diff & retired.keys()  # ↳ Markiert nur tatsächlich entfernte Archivpfade.
    direct.update(retired[path][0] for path in archived)  # ↳ Ordnet jede archivierte Quelle ihrem eigenen Thema zu.
    missing=sorted((code_paths()-files.keys()) | {f for f in diff-archived if f.endswith('.cs') and f not in files})  # ↳ Meldet weiterhin jede andere unzugeordnete Quelle.
    graph=neighbours()  # ↳ Setzt graph auf neighbours()
    related=set().union(*(graph[k] for k in direct))-direct  # ↳ Setzt related auf set().union(*(graph[k] for k in…
    topics={}  # ↳ Setzt topics auf {}
    for meta,title,_,_,_,accept in records(DIR/'Anforderungen.psv'):  # ↳ Steuert die Schleife mit meta,title,_,_,_,accept in…
        k=meta[:3]  # ↳ Setzt k auf meta[:3]
        if k in direct|related:  # ↳ Prüft die Bedingung k in direct|related
            topics[k]=dict(name=title,direct=k in direct,priority=meta[4],check=accept,  # ↳ Setzt topics[k] auf dict(name=title,direct=k in…
                files=[p for p,r in files.items() if k in r['ids']])  # ↳ Setzt files auf [p for p,r in files.items() if k…
    check(direct<=topics.keys(),'Unbekanntes Thema')  # ↳ Prüft die Voraussetzung direct<=topics.keys(),'Unbekanntes Thema')
    tasks=[dict(id=k,title=t,access=a,scope=s,todo=n,refs=b,code=m,proof=p,data=assets) for k,t,_,a,s,n,b,m,p,_,assets in records(DIR/'Funktionen.psv') if k[:3] in direct]  # ↳ Setzt tasks auf [dict(id=k,title=t,access=a,scope=…
    result=dict(stand=STAND,changed=sorted(diff),archived=sorted(archived),unmapped=missing,topics=topics,tasks=tasks,  # ↳ Setzt result auf dict(stand=STAND,changed=sorted(di…
                review=sorted(p for p in diff-archived if p not in files),projects=projects())  # ↳ Setzt review auf sorted(p for p in diff if p not…
    if args.json:print(json.dumps(result,ensure_ascii=False,indent=2))  # ↳ Prüft die Bedingung args.json:print(json.dumps(result,ensure_ascii=F…
    else:  # ↳ Verarbeitet den übrigen Fall.
        print('Direkt',*sorted(direct),'· Fachbezüge',*sorted(related))  # ↳ Gibt 'Direkt',*sorted(direct),'·… aus.
        for k,r in topics.items():  # ↳ Steuert die Schleife mit k,r in topics.items()
            if r['direct']:  # ↳ Prüft die Bedingung r['direct']
                print('BP-'+k,r['name'],'· P'+r['priority'])  # ↳ Gibt 'BP-'+k,r['name'],'· P'+r['priority'] aus.
                print(' '.join(r['files']))  # ↳ Gibt ' '.join(r['files'] aus.
        for t in tasks:print(t['id'],t['title'],'·',t['todo'],'·',t['proof'])  # ↳ Steuert die Schleife mit t in…
        for path in sorted(archived):  # ↳ Weist jeden archivierten C#-Pfad einzeln aus.
            topic,label=retired[path]  # ↳ Nutzt denselben Bezug wie der Methodenbericht.
            print(f'BP-{topic} im {label}',path)  # ↳ Hält 2D-Darstellung und Marktansicht unterscheidbar.
        if result['review']:print('Weitere Änderungen prüfen',*result['review'])  # ↳ Prüft die Bedingung result['review']:print('Weitere Änderungen…
        if missing:print('Fehlende Quellzuordnung',*missing)  # ↳ Prüft die Bedingung missing:print('Fehlende…
    return 1 if missing else 0  # ↳ Liefert 1 if missing else 0


if __name__=='__main__':  # ↳ Prüft die Bedingung __name__=='__main__'
    sys.exit(main())  # ↳ Ruft sys.exit auf.
