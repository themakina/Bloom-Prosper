"""Historischer SHA-1-Prüflauf für hofgarten. Für main siehe TESTING.md und BUILD_WINDOWS.md."""
import argparse, csv, hashlib, json, os, re, subprocess as sp, sys, tempfile
from pathlib import Path
from bestand import ROOT,git,rev
from register3d import VERSION
from abdeckung import compare_reports
def check(ok,why):
    if not ok: raise RuntimeError(why)
def links(file):
    with file.open(encoding='utf-8') as f:
        return list(csv.DictReader(f,delimiter='\t'))
def review(out,base,version):
    changes=links(out/'Methoden.tsv')
    key=lambda r:(r['Quelldatei neu'],r['Symbol neu'],r['Tokenhash neu'])
    inspected=links(ROOT/'docs/Hofgarten'/('Methoden-'+version+'.tsv'))
    required={key(r) for r in changes if r['Befund']!='unverändert'}
    check(len(required)==len(inspected) and {key(r) for r in inspected}==required,'Prüfentscheidungen und Signaturen stimmen nicht überein')
    topics={r['BP'] for r in links(ROOT/'MECHANIKEN.tsv')}
    for r in inspected:
        check(r['Basis']==base and r['Thema'] in topics and r['Befund'] and r['Abnahme'],'Basis, Thema oder Entscheidung fehlt')
        file=ROOT/r['Test']
        check(file.is_file() and r['Prüfstelle'] and r['Prüfstelle'] in file.read_text(encoding='utf-8'),'Teststelle fehlt '+r['Symbol neu'])
    print('OK Einzelfreigabe ·',len(inspected),'Änderungen an Symbole und Teststellen gebunden')
def run(*args,log=None):
    if not log:sp.run(args,cwd=ROOT,check=True)
    else:
        with log.open('wb') as f: sp.run(args,cwd=ROOT,check=True,stdout=f,stderr=sp.STDOUT)
def main():
    p=argparse.ArgumentParser()
    p.add_argument('--out',required=True,type=Path);p.add_argument('--godot',type=Path)
    p.add_argument('--nur-quellen',action='store_true')
    p.add_argument('--ohne-neue-bildmessung',action='store_true',
        help='Headless-Entwicklungsprüfung. Historische Messdaten getrennt prüfen, Bildabnahme offen lassen.')
    a=p.parse_args()
    check(a.nur_quellen or a.godot and a.godot.is_file(),'Godot .NET oder --nur-quellen angeben')
    os.environ.setdefault('DOTNET_PROCESSOR_COUNT','1')
    os.environ.update(POWERSHELL_TELEMETRY_OPTOUT='1',POWERSHELL_UPDATECHECK='Off',
        DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='1')
    os.environ['UseSharedCompilation']='false'
    os.environ['MSBUILDDISABLENODEREUSE']='1'
    branch=git('branch','--show-current').decode().strip()
    check(branch=='hofgarten','Archivprüfung für hofgarten. Auf main siehe TESTING.md und BUILD_WINDOWS.md. Aktueller Zweig '+branch)
    check(not git('status','--porcelain'),'Nur aus einem sauberen Git-Arbeitsbaum bauen')
    tags=git('tag','--list','release-*','--sort=-v:refname').decode().splitlines()
    current='release-'+VERSION
    check(tags and (current not in tags or tags[0]==current),'Neuere Freigabe vorhanden')
    if current in tags:
        check(rev(current)==rev('HEAD'),'Bereits verwendete Versionsnummer')
        tags.remove(current)
    check(tags,'Vorgänger nicht verfügbar')
    base=tags[0]
    def ver(t):return tuple(map(int,t.split('-',1)[1].split('.')))
    check(ver(current)>ver(base),'Versionsnummer nicht erhöht')
    check(rev('HEAD')!=rev(base),'Kein Entwicklungsschritt')
    check(rev('windows-0.2.0')=='34f4351c4a3ae553ccc0dbe45a62c33429d0c3b8','Unbekannte Git-Basis')
    check(git('merge-base',base,'windows-0.2.0').decode().strip()==rev('windows-0.2.0'),'Falscher Vorgänger')
    out=a.out.resolve();out.mkdir(parents=True,exist_ok=False)
    py=sys.executable
    run(py,'-B','native/Tools/bestand.py','--base',base,'--out',out)
    review(out,rev(base),VERSION)
    run('dotnet','native/Tools/Methoden/bin/Release/net11.0/Methoden.dll','--hilfe','native')
    import archivschutz
    archivschutz.gate(out/"Methoden.tsv")
    run(py,'-B','native/Tools/check_bestand.py',log=out/'Archivtest.log')
    run(py,'-B','native/Tools/check_registry.py')
    run(py,'-B','native/Tools/qualitaet.py','--base',base,'--out',out/'Technik','--analyse')
    images=ROOT/'docs/Weitental2'/('Tests'+VERSION.split('.')[-1])/'Messung'
    if a.ohne_neue_bildmessung:
        print('OFFEN · kein neuer Renderlauf. Nur das Messwerkzeug gegen die archivierten Daten von 0.2.0.20 prüfen.')
        images=out/'Archivmessung-0.2.0.20'
        images.mkdir()
        for name in ('Bildvergleich.jsonl','Wechsel.jsonl'):
            (images/name).write_bytes(git('show','release-0.2.0.20:docs/Weitental2/Tests20/Messung/'+name))
    run(py,'-B','native/Tools/bildvergleich.py',images/'Bildvergleich.jsonl')
    run(py,'-B','native/Tools/bildvergleich.py',images/'Wechsel.jsonl','--wechsel')
    run(py,'-B','native/Tools/messprobe.py')
    run(py,'-B','native/Tools/mutanten.py',log=out/'Mutationen.log')
    print('OK vier kontrollierte Fehlereinbauten')
    run(py,'-B','native/Tools/registry.py','--check')
    run(py,'-B','native/Tools/pflanzen.py','--check')
    run('node','docs/Hofgarten/register-test.cjs')
    run('dotnet','build','native/Checks','-c','Release','-m:1','-v:q')
    run('dotnet','native/Checks/bin/Release/net11.0/Bloom.Checks.dll',log=out/'Kern.log')
    run('dotnet','build','native/TalTests','-c','Release','-m:1','-v:q')
    run('dotnet','native/TalTests/bin/Release/net11.0/Tal.Tests.dll',log=out/'Simulation.log')
    run(py,'-B','native/Tools/inhalte.py','check')
    run(py,'-B','native/Tools/inhalte.py','audit',log=out/'Studio.log')
    run('dotnet','native/TalTests/bin/Release/net11.0/Tal.Tests.dll','--orchard-years','25',log=out/'Obstwiese.jsonl')
    def orchard(file):
        runs=[json.loads(line) for line in file.read_text(encoding='utf-8').splitlines()]
        for row in runs:
            row.pop('elapsedMs');row.pop('allocatedBytes',None)
        check(len({(r['variant'],r['market']) for r in runs[:-1]})==8 and runs[-1]['queries']==10000,'Obstversuch fehlt')
        return runs
    # Frozen inputs to comparisons, never relabel old long runs as new measurements.
    reference=ROOT/'docs/Weitental2/Tests18'
    # Search has a changing input catalogue. Validate the four cohorts independently.
    actual_orchard=orchard(out/'Obstwiese.jsonl')
    check(actual_orchard[:-1]==orchard(reference/'Obstwiese.jsonl')[:-1],'Abweichender Bestand oder Verkauf in der Obstwiese')
    groups=json.loads((ROOT/'docs/BloomContent/Katalog.json').read_text(encoding='utf-8'))['groups']
    entries=[(e['playable'],' '.join([e['id'],g['name'],e['section'],e['name'],e['description']]).lower()) for g in groups.values() for e in g['entries']]
    counts={(word,active):sum(word in text and (playable or not active) for playable,text in entries)
            for word in ('apfel','beet') for active in (True,False)}
    hits=sum(counts['beet' if i%2 else 'apfel',i%3==0] for i in range(10000))
    check(actual_orchard[-1]==dict(queries=10000,entries=len(entries),hits=hits),'Katalogeinträge oder Suchtreffer falsch')
    print('OK Katalogsuche ·',len(entries),'Karten und',hits,'Treffer')
    print('OK Bloom Content · Studio, Kataloge und acht Obstversuche über je 25 Jahre')
    # Reconcile stored long runs and re-run a bounded sample from the release DLL.
    lab='native/TalTests/bin/Release/net11.0/Tal.Tests.dll'
    run('dotnet',lab,'--sales-paths','0','1','3',log=out/'Wege-Mit-Reserve.jsonl')
    run('dotnet',lab,'--freight-years','10',log=out/'Frische.jsonl')
    run('dotnet',lab,'--farm-years','0','1','5',log=out/'Kleingarten.jsonl')
    with (out/'Planprobe.jsonl').open('wb') as f,(out/'Planstatistik.log').open('wb') as stats:
        sp.run(['dotnet',lab,'--plan-years','0','1','5'],cwd=ROOT,stdout=f,stderr=stats,check=True)
    run(py,'-B','native/Tools/labor_test.py',log=out/'Labor.log')
    print('OK Simulation Lab · Fortsetzen und Manipulationsproben')
    run(py,'-B','native/Tools/Betriebsvergleich/bericht.py','--check')
    run(py,'-B','native/Tools/bildmessung.py',reference/'Messung')
    run(py,'-B','native/Tools/frische.py',reference,'--neu',out)
    run('dotnet','build','native/Tools/Langzeit','-c','Release','-m:1','-v:q')
    run('dotnet','native/Tools/Langzeit/bin/Release/net11.0/Langzeit.dll','100',log=out/'Garten.jsonl')
    def profiles(path):
        result=[json.loads(line) for line in path.read_text(encoding='utf-8').splitlines()]
        for row in result:row.pop('elapsedMs')
        return result
    run('dotnet','native/Tools/Langzeit/bin/Release/net11.0/Langzeit.dll','5','--wasser',log=out/'Wasser.jsonl')
    water=[json.loads(line) for line in (out/'Wasser.jsonl').read_text(encoding='utf-8').splitlines()]
    groups={}
    for entry in water:
        key=entry['seed'],entry['density'],entry['feed']
        goals=groups.setdefault(key,{})
        check(entry['target'] not in goals and entry['years']==entry['loads']==5,'Gießprobe fehlt oder doppelt')
        goals[entry['target']]=entry
    check(len(groups)==5,'Gartentyp fehlt')
    for goals in groups.values():
        check(set(goals)=={0,70,100},'Ziel fehlt')
        check(len({(g['sold'],g['cash']) for g in goals.values()})==1,'Unerklärter Unterschied beim Verkauf')
        check(0<goals[0]['water']<=goals[70]['water']<=goals[100]['water'] and
              goals[100]['rounds']<=goals[0]['rounds'],'Gießstrategie prüfen')
    print('OK Gießvergleich · 15 Fünfjahresläufe, 75 Wiederaufnahmen, Geld und Absatz je Gartentyp gleich')
    actual=profiles(out/'Garten.jsonl')
    check(len(actual)==5 and all(r['years']==100 and r['loads']==100 for r in actual),'Gartenlauf fehlt')
    expected=reference/'Garten.jsonl'
    check(actual==profiles(expected),'Abweichende Gartenbilanz oder geänderter Spielstand')
    print('OK Gartenbetriebe · fünf Zeitreihen über je 100 Jahre mit laufendem Verkauf')
    run('dotnet','native/TalTests/bin/Release/net11.0/Tal.Tests.dll','--flora-years','100',log=out/'Anbau.jsonl')
    gardens=profiles(out/'Anbau.jsonl')
    check(len(gardens)==len({r['crop'] for r in gardens})==11 and all(r['years']==100 and r['loads']==100 and r['units']>0 for r in gardens),'Anbauvergleich unvollständig')
    check(gardens==profiles(expected.with_name('Anbau.jsonl')),'Abweichung bei Ernte, Wasser, Verkauf oder Wiedereinstieg')
    print('OK Pflanzenbuch · zehn Kulturen und Fruchtwechsel über je 100 Jahre, 1.100 Neustarts')
    run('dotnet','build','native/Tools/Anbauprobe','-c','Release','-m:1','-v:q')
    run('dotnet','native/Tools/Anbauprobe/bin/Release/net11.0/Anbauprobe.dll',log=out/'Skala.jsonl')
    scale=[json.loads(line) for line in (out/'Skala.jsonl').read_text(encoding='utf-8').splitlines()]
    check([r['positions'] for r in scale]==[100,1000,10000,50000,100000] and
        all(0<r['beds']<=r['positions'] and len(r['sites'])==len(r['samples'])==5 and
            r['siteMedianMs']==sorted(r['sites'])[2] and r['growthMedianMs']==sorted(r['samples'])[2]
            for r in scale),'Unvollständige Messreihe für Anbau')
    print('OK Wachstum · fünf Bestandsgrößen bis',scale[-1]['beds'],'Beete, jeweils fünf Messungen ohne Rendering')
    run('dotnet','build','native/Tools/Teichlabor','-c','Release','-m:1','-v:q')
    run('dotnet','native/Tools/Teichlabor/bin/Release/net11.0/Teichlabor.dll','10',log=out/'Teiche.jsonl')
    trials=profiles(out/'Teiche.jsonl')
    keys={(r['seed'],r['layout']) for r in trials}
    check(len(trials)==len(keys)==12 and all(r['years']==10 and r['loads']==20 for r in trials),'Teichvergleich unvollständig')
    check(trials==profiles(expected.with_name('Teiche.jsonl')),'Fischerei, Geld, Fangmenge, Weg oder Speicherstand verändert')
    print('OK Teichbetriebe · zwölf Zehnjahresläufe mit Fang, Pflege, Marktverkauf und 240 Neustarts der Simulation')
    # Previous named probes must still run. New probes are additive, changed numbers are allowed.
    prev=git('show',base+':docs/Weitental2/Tests'+base.split('.')[-1]+'/Build-und-Spieltests.txt').decode()
    def cases(lines):return {s.split(' · ')[0] for s in lines.splitlines() if s.startswith('OK ')}
    now=cases((out/'Simulation.log').read_text(encoding='utf-8'))
    previous_scenes=git('show',base+':docs/Weitental2/Tests'+base.split('.')[-1]+'/Spielablauf-Linux.txt').decode()
    lost=cases(prev)-cases(previous_scenes)-now
    check(not lost,'Prüfgruppe verloren '+str(lost))
    print('OK Spieltests ·',len(now),'Kennungen, darunter der Bestand der Vorversion')
    previous=base.removeprefix('release-')
    if previous=='0.2.0.6':
        # The predecessor did not yet measure coverage. Its first independent measurement is frozen here.
        baseline=ROOT/'docs/Weitental2/Tests7/Basis/Abdeckung.tsv'
        check(hashlib.sha256(baseline.read_bytes()).hexdigest()=='8b8f88762606956171d850352571c2aca0e7e16e30287fa55f63e76cd978105e','Referenzmessung verändert')
    else:
        raw=git('show',base+':docs/Weitental2/Tests'+base.split('.')[-1]+'/Messung/Abdeckung.tsv')
        baseline=out/'Bisher.tsv';baseline.write_bytes(raw)
    run(py,'-B','native/Tools/abdeckungsprobe.py')
    run(py,'-B','native/Tools/abdeckung.py','--out',out/'Messung','--baseline',baseline)
    published=ROOT/('docs/Weitental2/Tests'+VERSION.split('.')[-1]+'/Messung/Abdeckung.tsv')
    if published.exists():
        compare_reports(published,out/'Messung/Abdeckung.tsv')
        print('OK Messbericht · sämtliche Symbole, Zeilen und Aufrufe stimmen überein')
    if a.nur_quellen:
        print('Nur Quellen und Simulation. Kein geprüfter Spieleexport.');return
    run('pwsh','-NoProfile','-File','native/TalTests/Build-Weitental.ps1','-Godot',a.godot.resolve(),'-Output',out,log=out/'Export.log')
    zips=list(out.glob('*/Bloom-Prosper-'+VERSION+'-Windows-x64.zip'))
    check(len(zips)==1,'Falsche Exportversion oder kein ZIP')
    run(py,'-B','native/TalTests/check_package.py',zips[0],'--compare',log=out/'Paket.log')
    if sys.platform.startswith('linux'):
        run(py,'-B','native/Tools/spieltest_probe.py',a.godot.resolve(),log=out/'PowerShell.log')
        print('OK PowerShell · Linux-Client mit Neuladen, Centbeträge, Fehlersperren und Zeitgrenze')
    log=(out/'Export.log').read_text(encoding='utf-8')
    prev=previous_scenes
    check(cases(prev)<=cases(log),'Szenenproben fehlen '+str(cases(prev)-cases(log)))
    check(not re.search('^(ERROR|FEHLER|Unhandled exception)',log,re.M),'Fehler im Export')
    check(not git('status','--porcelain'),'Arbeitsbaum hat sich während des Builds geändert')
    if a.ohne_neue_bildmessung:
        print('Teilabnahme · aktuelle Renderzeiten, Bildqualität und Hardwarevergleich bleiben offen.')
    print('OK Spieleexport',rev('HEAD'),hashlib.sha256(zips[0].read_bytes()).hexdigest(),'Windows-Ausführung bleibt offen.')
if __name__=='__main__':main()
