"""KI-Prüfung direkt am Modulverzeichnis, je Thema und Teilfunktion."""
from pathlib import Path
import re
from zuordnung import records,check,tsv

ROOT=Path(__file__).resolve().parents[2]
CORE=ROOT/'native/TalCore'
MAP=ROOT/'docs/Hofgarten/KI.psv'
KINDS={'Aktion mit Modellwahl','Native Aktion','Teilauskunft','Technische Anbindung',
       'Kein Modellauftrag','Geplant','Historisch','Indirekter Bezug'}

def actions():
    result={k+'.inspect':k for k in re.findall(r'^\s+Add\("([a-z_]+)",Pulse\.',(CORE/'FieldAdvisor.cs').read_text(encoding='utf-8'),re.M)}
    for file in CORE.glob('*.cs'):
        text=file.read_text(encoding='utf-8')
        names=dict(re.findall(r'const string (\w+)="([a-z._]+)"',text))
        for name,module in re.findall(r'public ActionSpec Spec\s*\{get;\}\s*=new\(("?[a-zA-Z._]+"?),"([a-z_]+)"',text):
            key=names.get(name,name.strip('"'))
            check(key not in result and key.startswith(module+'.'),'Aktions-ID '+key)
            result[key]=module
    return result

def connect(main,write,source=None):
    modules={k:(sys,name) for k,sys,name,*_ in records(CORE/'BloomModules.psv')}
    functions=actions()
    targets={x['id'][3:]:x for t in main for x in [t,*t['children']]}
    seen=set()
    output=[['BP','Funktion','Modul','Bezug','KI-Prüfung','Aktions-ID']]
    for key,module,kind,action in records(MAP) if source is None else source:
        check(key in targets and key not in seen and module in modules and kind in KINDS,'KI-Zuordnung '+key)
        seen.add(key)
        x=targets[key]
        live=kind in ('Teilauskunft','Native Aktion','Aktion mit Modellwahl')
        check((action!='–')==live and (not live or functions.get(action)==module),'Unbekannte KI-Funktion '+key)
        check(not live or (action.endswith('.inspect')==(kind=='Teilauskunft') and x['state'] not in ('Geplant','Ersetzt','Archiviert')),'KI-Rechte '+key)
        check((x['state']=='Geplant')==(kind=='Geplant'),'KI-Planstatus '+key)
        system,title=modules[module]
        x['mind']=' · '.join([kind,title]+([action] if live else []))
        output.append([x['id'],x['title'],module,title,kind,action])
    check(set(targets)==seen,'KI-Abdeckung fehlt '+str(sorted(set(targets)-seen)))
    check(set(functions)=={r[-1] for r in output[1:] if r[-1]!='–'},'Aktionsverzeichnis und KI-Abdeckung weichen ab')
    if write:write('docs/Hofgarten/KI.tsv',tsv(output))
    return len(output)-1
