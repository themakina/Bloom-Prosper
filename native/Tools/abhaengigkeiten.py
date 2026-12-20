"""Abhängigkeitsregister von Bloom & Prosper prüfen, Übersicht schreiben und mit offiziellen Quellen vergleichen.

Quelle: docs/Hofgarten/Abhaengigkeiten.psv. Erzeugte Übersicht: docs/Hofgarten/ABHAENGIGKEITEN.md.

  python3 -B native/Tools/abhaengigkeiten.py                 Register, Festlegungen im Repository, Zielframework,
                                                             NuGet-Sperrdateien und Übersicht prüfen (ohne Netz,
                                                             Rückgabe 1 bei jeder Abweichung)
  python3 -B native/Tools/abhaengigkeiten.py --schreiben     Übersicht aus der Quelle neu schreiben, danach prüfen
  python3 -B native/Tools/abhaengigkeiten.py --online        neueste stabile Versionen an den offiziellen Quellen
                                                             abfragen und mit dem Register vergleichen, dazu die
                                                             mitgelieferten Lizenzhinweise von Godot und .NET; nur
                                                             Bericht, mit --streng Rückgabe 1 bei einer Abweichung
  python3 -B native/Tools/abhaengigkeiten.py --sperrdateien  NuGet-Sperrdateien nach einem Paketwechsel neu erzeugen
                                                             (braucht das .NET SDK aus global.json im PATH)
  python3 -B native/Tools/abhaengigkeiten.py --wert godot    festgelegte Version einer Zeile ausgeben

Nur die Standardbibliothek. Ablauf bei einem Versionswechsel: Abschnitt „Prüfen und ändern“ der Übersicht.
"""  # ↳ Ergänzt den aktuellen Ausdruck um """
import argparse  # ↳ Bindet argparse ein.
import json  # ↳ Bindet json ein.
import re  # ↳ Bindet re ein.
import subprocess  # ↳ Bindet subprocess ein.
import sys  # ↳ Bindet sys ein.
import urllib.parse  # ↳ Bindet urllib.parse ein.
import urllib.request  # ↳ Bindet urllib.request ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.

ROOT = Path(__file__).resolve().parents[2]  # ↳ Setzt ROOT auf Path(__file__).resolve().parents[2…
SOURCE = ROOT / 'docs/Hofgarten/Abhaengigkeiten.psv'  # ↳ Setzt SOURCE auf ROOT /…
PAGE = ROOT / 'docs/Hofgarten/ABHAENGIGKEITEN.md'  # ↳ Setzt PAGE auf ROOT /…
FIELDS = ('key', 'name', 'use', 'before', 'pinned', 'newest', 'checked', 'target', 'state', 'source', 'query',  # ↳ Setzt FIELDS auf ('key', 'name', 'use', 'before'…
          'license', 'support', 'security', 'deps', 'compat', 'benefit', 'tests', 'limits', 'pins')  # ↳ Ergänzt den aktuellen Ausdruck um 'license', 'support', 'security'…
STATES = ('umgesetzt', 'teilweise', 'offen', 'historisch', 'nicht benötigt', 'extern')  # ↳ Setzt STATES auf ('umgesetzt', 'teilweise'…
# Historische Prüfdaten und frühere Versionshinweise sind keine aktiven Versionsvorgaben.
HISTORIC = ('Historie/', 'docs/Hofgarten/Archiv/', 'tests/fixtures/')  # ↳ Beschränkt den Ausschluss auf aufbewahrte Referenzen.
HISTORIC_RE = re.compile(r'^docs/Weitental2/Tests\d+/')  # ↳ Trennt die Nachweise der einzelnen Spielversionen ab.
SCANNED = ('.py', '.sh', '.ps1', '.cmd', '.yml', '.md', '.mjs', '.cjs', '.cs', '.csproj', '.props')  # ↳ Setzt SCANNED auf ('.py', '.sh', '.ps1', '.cmd'…
BIN_PATH = re.compile(r'bin/(?:Release|Debug)/(net\d+\.\d+)/')  # ↳ Setzt BIN_PATH auf re.compile(r'bin/(?:Release|Debug)…
GODOT_PACKAGES = ('GodotSharp', 'GodotSharpEditor', 'Godot.SourceGenerators')  # ↳ Setzt GODOT_PACKAGES auf ('GodotSharp'…
EXPORT_RID = 'win-x64'  # ↳ Setzt EXPORT_RID auf 'win-x64'
AGENT = {'User-Agent': 'Bloom-Prosper-Abhaengigkeiten'}  # ↳ Setzt AGENT auf {'User-Agent':…
# Lizenzhinweise, die Build-Weitental.ps1 aus native/Licenses ins Windows-Paket legt, je Registerzeile mit der
# offiziellen Quelle zur festgelegten Version. Das Laufzeitpaket von .NET liefert dieselben Texte mit CRLF.
NOTICES = {  # ↳ Ordnet jeder ausgelieferten Komponente ihre Hinweisdateien und deren Quelle zu.
    'godot': (('native/Licenses/Godot-COPYRIGHT.txt', 'https://raw.githubusercontent.com/godotengine/godot/{v}-stable/COPYRIGHT.txt'),  # ↳ Drittanbieter der Engine im Exportvorlagen-Stand.
              ('native/Licenses/Godot-LICENSE.txt', 'https://raw.githubusercontent.com/godotengine/godot/{v}-stable/LICENSE.txt')),  # ↳ MIT-Lizenz der Engine.
    'dotnet-laufzeit': (('native/Licenses/Dotnet-THIRD-PARTY-NOTICES.txt', 'https://raw.githubusercontent.com/dotnet/runtime/v{v}/THIRD-PARTY-NOTICES.TXT'),  # ↳ Drittanbieter der mitgelieferten Laufzeit.
                        ('native/Licenses/Dotnet-LICENSE.txt', 'https://raw.githubusercontent.com/dotnet/runtime/v{v}/LICENSE.TXT')),  # ↳ MIT-Lizenz der Laufzeit.
}  # ↳ Schließt die Zuordnung der Lizenzhinweise.


def anchor(title):  # ↳ Definiert die Funktion anchor
    """Wie docs/Weitental2-Seiten und GitHub: Kleinbuchstaben, Satzzeichen weg, Leerzeichen zu Bindestrichen."""  # ↳ Ergänzt anchor um """Wie docs/Weitental2-Seiten und…
    return re.sub(r'[^\w -]', '', title.lower()).replace(' ', '-')  # ↳ Liefert re.sub(r'[^\w -]', '', title.lower()).replace('…


def load(errors):  # ↳ Definiert die Funktion load
    rows, keys, names = [], set(), set()  # ↳ Ergänzt load um rows, keys, names = [], set(), set()
    for number, line in enumerate(SOURCE.read_text(encoding='utf-8').splitlines(), 1):  # ↳ Steuert die Schleife mit number, line in…
        if not line.strip() or line.startswith('#'):  # ↳ Prüft die Bedingung not line.strip() or line.startswith('#')
            continue  # ↳ Springt zum nächsten Durchlauf.
        parts = line.split('|')  # ↳ Setzt parts auf line.split('|')
        if len(parts) != len(FIELDS):  # ↳ Prüft die Bedingung len(parts) != len(FIELDS)
            errors.append(f'{SOURCE.name}:{number}: {len(parts)} statt {len(FIELDS)} Felder')  # ↳ Ruft errors.append auf.
            continue  # ↳ Springt zum nächsten Durchlauf.
        row = dict(zip(FIELDS, (p.strip() for p in parts)), line=number)  # ↳ Setzt row auf dict(zip(FIELDS, (p.strip() for p…
        where = f"{SOURCE.name}:{number} ({row['key']})"  # ↳ Setzt where auf f"{SOURCE.name}:{number}…
        if not re.fullmatch(r'[a-z0-9-]+', row['key']) or row['key'] in keys:  # ↳ Prüft die Bedingung not re.fullmatch(r'[a-z0-9-]+', row['key']) or…
            errors.append(f'{where}: Schlüssel ungültig oder doppelt')  # ↳ Ruft errors.append auf.
        if row['name'] in names:  # ↳ Prüft die Bedingung row['name'] in names
            errors.append(f'{where}: Komponente doppelt')  # ↳ Ruft errors.append auf.
        keys.add(row['key'])  # ↳ Ruft keys.add auf.
        names.add(row['name'])  # ↳ Ruft names.add auf.
        for field in FIELDS:  # ↳ Steuert die Schleife mit field in FIELDS
            if not row[field]:  # ↳ Prüft die Bedingung not row[field]
                errors.append(f'{where}: Feld {field} leer, „–“ eintragen, wenn nichts zutrifft')  # ↳ Ruft errors.append auf.
        if row['state'] not in STATES:  # ↳ Prüft die Bedingung row['state'] not in STATES
            errors.append(f"{where}: Stand „{row['state']}“ nicht in {', '.join(STATES)}")  # ↳ Ruft errors.append auf.
        if row['checked'] != '–' and not re.fullmatch(r'\d{4}-\d\d-\d\d', row['checked']):  # ↳ Prüft die Bedingung row['checked'] != '–' and not…
            errors.append(f'{where}: Geprüft am als JJJJ-MM-TT oder „–“')  # ↳ Ruft errors.append auf.
        if row['source'] != '–' and not row['source'].startswith('https://'):  # ↳ Prüft die Bedingung row['source'] != '–' and not…
            errors.append(f'{where}: Quelle muss eine https-Adresse sein')  # ↳ Ruft errors.append auf.
        if row['query'] != '–' and row['query'].split()[0] not in ('git', 'nuget', 'npm', 'node', 'dotnet'):  # ↳ Prüft die Bedingung row['query'] != '–' and row['query'].split()[0]…
            errors.append(f'{where}: Abfrage unbekannt')  # ↳ Ruft errors.append auf.
        rows.append(row)  # ↳ Ruft rows.append auf.
    return rows  # ↳ Liefert rows


def version_of(row):  # ↳ Definiert die Funktion version_of
    return row['pinned'].partition(' @ ')[0]  # ↳ Liefert row['pinned'].partition(' @ ')[0]


def pins(row):  # ↳ Definiert die Funktion pins
    return [] if row['pins'] == '–' else [p.split(' ~ ', 1) for p in row['pins'].split(' ; ')]  # ↳ Liefert [] if row['pins'] == '–' else [p.split(' ~ '…


def expand(text, row):  # ↳ Definiert die Funktion expand
    version, _, commit = row['pinned'].partition(' @ ')  # ↳ Ergänzt expand um version, _, commit =…
    minor = '.'.join(version.split('.')[:2])  # ↳ Setzt minor auf '.'.join(version.split('.')[:2])
    return (text.replace('{v_re}', re.escape(version)).replace('{v}', version)  # ↳ Liefert (text.replace('{v_re}'…
            .replace('{minor}', minor).replace('{x}', commit))  # ↳ Ruft .replace auf.


def tracked():  # ↳ Definiert die Funktion tracked
    out = subprocess.run(['git', 'ls-files', '-z'], cwd=ROOT, capture_output=True, check=True).stdout  # ↳ Setzt out auf subprocess.run(['git'…
    return [p for p in out.decode('utf-8').split('\0') if p]  # ↳ Liefert [p for p in out.decode('utf-8').split('\0') if…


def historic(path):  # ↳ Definiert die Funktion historic
    return path.startswith(HISTORIC) or bool(HISTORIC_RE.match(path))  # ↳ Liefert path.startswith(HISTORIC) or…


def check_pins(rows, errors):  # ↳ Definiert die Funktion check_pins
    count = 0  # ↳ Setzt count auf 0
    for row in rows:  # ↳ Steuert die Schleife mit row in rows
        for pin in pins(row):  # ↳ Steuert die Schleife mit pin in pins(row)
            where = f"{row['key']}: Festlegung „{' ~ '.join(pin)}“"  # ↳ Setzt where auf f"{row['key']}: Festlegung „{' ~…
            if len(pin) != 2:  # ↳ Prüft die Bedingung len(pin) != 2
                errors.append(where + ' ohne „ ~ “')  # ↳ Ruft errors.append auf.
                continue  # ↳ Springt zum nächsten Durchlauf.
            path, text = pin  # ↳ Ergänzt check_pins um path, text = pin
            if row['pinned'] == '–' and re.search(r'\{(v|v_re|minor)\}', text):  # ↳ Prüft die Bedingung row['pinned'] == '–' and…
                errors.append(where + ' braucht eine festgelegte Version')  # ↳ Ruft errors.append auf.
                continue  # ↳ Springt zum nächsten Durchlauf.
            if '{x}' in text and ' @ ' not in row['pinned']:  # ↳ Prüft die Bedingung '{x}' in text and ' @ ' not in row['pinned']
                errors.append(where + ' braucht einen Commit hinter „ @ “')  # ↳ Ruft errors.append auf.
                continue  # ↳ Springt zum nächsten Durchlauf.
            file = ROOT / path  # ↳ Setzt file auf ROOT / path
            if not file.is_file():  # ↳ Prüft die Bedingung not file.is_file()
                errors.append(f'{where}: Datei fehlt')  # ↳ Ruft errors.append auf.
            elif expand(text, row) not in file.read_text(encoding='utf-8'):  # ↳ Prüft die Bedingung expand(text, row) not in…
                errors.append(f'{where}: „{expand(text, row)}“ steht nicht in {path}')  # ↳ Ruft errors.append auf.
            count += 1  # ↳ Aktualisiert count über += mit 1
    return count  # ↳ Liefert count


def check_framework(rows, files, errors):  # ↳ Definiert die Funktion check_framework
    """Alle aktiven Projekte und jede Pfadangabe bin/<Konfiguration>/<Zielframework> folgen der Registerzeile."""  # ↳ Ergänzt check_framework um """Alle aktiven Projekte und jede…
    tfm = version_of(next(r for r in rows if r['key'] == 'zielframework'))  # ↳ Setzt tfm auf version_of(next(r for r in rows…
    paths = 0  # ↳ Setzt paths auf 0
    for path in files:  # ↳ Steuert die Schleife mit path in files
        if historic(path) or not path.endswith(SCANNED):  # ↳ Prüft Pfade in allen aktiven Skripten, Quellen und Anleitungen.
            continue  # ↳ Springt zum nächsten Durchlauf.
        text = (ROOT / path).read_text(encoding='utf-8', errors='replace')  # ↳ Setzt text auf (ROOT /…
        for match in BIN_PATH.finditer(text):  # ↳ Steuert die Schleife mit match in BIN_PATH.finditer(text)
            paths += 1  # ↳ Aktualisiert paths über += mit 1
            if match[1] != tfm:  # ↳ Prüft die Bedingung match[1] != tfm
                errors.append(f'{path}: Pfad {match[0]} nennt {match[1]} statt {tfm}')  # ↳ Ruft errors.append auf.
        if path.startswith('native/') and path.endswith('.csproj'):  # ↳ Prüft die Bedingung path.startswith('native/') and…
            own = re.search(r'<TargetFrameworks?>([^<]+)</TargetFrameworks?>', text)  # ↳ Setzt own auf re.search(r'<TargetFrameworks?>([^…
            if own and own[1] != tfm:  # ↳ Prüft die Bedingung own and own[1] != tfm
                errors.append(f'{path}: Zielframework {own[1]} statt {tfm}')  # ↳ Ruft errors.append auf.
    return tfm, paths  # ↳ Liefert tfm, paths


def package_projects(files):  # ↳ Definiert die Funktion package_projects
    for path in files:  # ↳ Steuert die Schleife mit path in files
        if not path.endswith('.csproj') or historic(path):  # ↳ Prüft die Bedingung not path.endswith('.csproj') or historic(path)
            continue  # ↳ Springt zum nächsten Durchlauf.
        text = (ROOT / path).read_text(encoding='utf-8')  # ↳ Setzt text auf (ROOT /…
        godot = 'Godot.NET.Sdk/' in text  # ↳ Setzt godot auf 'Godot.NET.Sdk/' in text
        if godot or '<PackageReference' in text:  # ↳ Prüft die Bedingung godot or '<PackageReference' in text
            yield ROOT / path, text, godot  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.


def check_locks(rows, files, errors):  # ↳ Definiert die Funktion check_locks
    """Jedes aktive Projekt mit NuGet-Paketen hat Sperrdateien, die Godot-Pakete folgen der Registerzeile."""  # ↳ Ergänzt check_locks um """Jedes aktive Projekt mit…
    sdk = version_of(next(r for r in rows if r['key'] == 'godot-net-sdk'))  # ↳ Setzt sdk auf version_of(next(r for r in rows…
    tfm = version_of(next(r for r in rows if r['key'] == 'zielframework'))  # ↳ Setzt tfm auf version_of(next(r for r in rows…
    count = 0  # ↳ Setzt count auf 0
    for project, text, godot in package_projects(files):  # ↳ Steuert die Schleife mit project, text, godot in package_projects(files)
        name = project.relative_to(ROOT).as_posix()  # ↳ Setzt name auf project.relative_to(ROOT).as_posix…
        for setting in ('<RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>',  # ↳ Steuert die Schleife mit setting in…
                        '<RestoreLockedMode>true</RestoreLockedMode>'):  # ↳ Ergänzt check_locks um '<RestoreLockedMode>true</RestoreLoc…
            if setting not in text:  # ↳ Prüft die Bedingung setting not in text
                errors.append(f'{name}: {setting} fehlt')  # ↳ Ruft errors.append auf.
        # GodotSharpEditor gibt es nur in Debug, der Export bekommt deshalb eine eigene Sperrdatei mit win-x64.
        locks = {'packages.lock.json': [tfm]}  # ↳ Setzt locks auf {'packages.lock.json': [tfm]}
        if godot:  # ↳ Prüft die Bedingung godot
            locks['packages.export.lock.json'] = [tfm, f'{tfm}/{EXPORT_RID}']  # ↳ Setzt locks['packages.export.lock.json'] auf [tfm, f'{tfm}/{EXPORT_RID}']
            if 'packages.export.lock.json' not in text:  # ↳ Prüft die Bedingung 'packages.export.lock.json' not in text
                errors.append(f'{name}: NuGetLockFilePath für die Exportkonfigurationen fehlt')  # ↳ Ruft errors.append auf.
        for lock, targets in locks.items():  # ↳ Steuert die Schleife mit lock, targets in locks.items()
            path = project.parent / lock  # ↳ Setzt path auf project.parent / lock
            label = path.relative_to(ROOT).as_posix()  # ↳ Setzt label auf path.relative_to(ROOT).as_posix()
            if label not in files:  # ↳ Prüft die Bedingung label not in files
                errors.append(f'{label} fehlt oder ist nicht versioniert, --sperrdateien ausführen')  # ↳ Ruft errors.append auf.
                continue  # ↳ Springt zum nächsten Durchlauf.
            count += 1  # ↳ Aktualisiert count über += mit 1
            data = json.loads(path.read_text(encoding='utf-8'))  # ↳ Setzt data auf json.loads(path.read_text(encoding…
            deps = data.get('dependencies', {})  # ↳ Setzt deps auf data.get('dependencies', {})
            if data.get('version') != 1 or sorted(deps) != sorted(targets):  # ↳ Prüft die Bedingung data.get('version') != 1 or sorted(deps) !=…
                errors.append(f'{label}: Format oder Ziele {sorted(deps)} statt {targets}')  # ↳ Ruft errors.append auf.
                continue  # ↳ Springt zum nächsten Durchlauf.
            packages = deps[tfm]  # ↳ Setzt packages auf deps[tfm]
            for package, info in packages.items():  # ↳ Steuert die Schleife mit package, info in packages.items()
                if info.get('type') != 'Project' and not (info.get('resolved') and info.get('contentHash')):  # ↳ Prüft die Bedingung info.get('type') != 'Project' and not…
                    errors.append(f'{label}: {package} ohne Version oder Prüfsumme')  # ↳ Ruft errors.append auf.
                if package in GODOT_PACKAGES and info.get('resolved') != sdk:  # ↳ Prüft die Bedingung package in GODOT_PACKAGES and…
                    errors.append(f"{label}: {package} {info.get('resolved')} statt {sdk}")  # ↳ Ruft errors.append auf.
            if godot:  # ↳ Prüft die Bedingung godot
                want = {'GodotSharp', 'Godot.SourceGenerators'} | ({'GodotSharpEditor'} if lock == 'packages.lock.json' else set())  # ↳ Setzt want auf {'GodotSharp'…
                have = {p for p in packages if p in GODOT_PACKAGES}  # ↳ Setzt have auf {p for p in packages if p in…
                if have != want:  # ↳ Prüft die Bedingung have != want
                    errors.append(f'{label}: Godot-Pakete {sorted(have)} statt {sorted(want)}')  # ↳ Ruft errors.append auf.
    return sdk, count  # ↳ Liefert sdk, count


def cell(text):  # ↳ Definiert die Funktion cell
    return text.replace('<', '&lt;').replace('>', '&gt;').replace('*', '\\*')  # ↳ Liefert text.replace('<', '&lt;').replace('>'…


def date(text):  # ↳ Definiert die Funktion date
    return text if text == '–' else '.'.join(reversed(text.split('-')))  # ↳ Liefert text if text == '–' else…


def render(rows):  # ↳ Definiert die Funktion render
    out = ['# Abhängigkeiten und Werkzeugversionen', '',  # ↳ Setzt out auf ['# Abhängigkeiten und…
           'Diese Seite entsteht aus [Abhaengigkeiten.psv](Abhaengigkeiten.psv) mit '  # ↳ Ergänzt render um 'Diese Seite entsteht aus…
           '`python3 -B native/Tools/abhaengigkeiten.py --schreiben`. Änderungen gehören in die Quelle. Der Plan '  # ↳ Ergänzt render um '`python3 -B…
           'der Modernisierung steht in [MODERNISIERUNG.md](../Weitental2/MODERNISIERUNG.md), die Prüfläufe in '  # ↳ Ergänzt render um 'der Modernisierung steht in…
           '[TESTING.md](../../TESTING.md#prüflauf-nach-einer-änderung-am-spiel).', '',  # ↳ Ergänzt render um '[TESTING.md](../../TESTING.md#prüfl…
           '[Übersicht](#übersicht) · [Einzelheiten](#einzelheiten) · [Prüfen und ändern](#prüfen-und-ändern)', '',  # ↳ Ergänzt render um '[Übersicht](#übersicht) ·…
           '## Übersicht', '',  # ↳ Ergänzt render um '## Übersicht', '',
           '„Festgelegt“ ist die Version, die das Repository vorgibt. „Neueste stabile Version“ stammt aus der '  # ↳ Ergänzt render um '„Festgelegt“ ist die Version, die…
           'offiziellen Quelle am genannten Tag, Vorabversionen zählen nicht. „Historisch“ heißt: Das Werkzeug gehört '  # ↳ Ergänzt render um 'offiziellen Quelle am genannten…
           'zu einer früheren Fassung und bleibt unverändert.', '',  # ↳ Ergänzt render um 'zu einer früheren Fassung und…
           '| Komponente | Bisher | Festgelegt | Neueste stabile Version | Ziel | Stand |',  # ↳ Ergänzt render um '| Komponente | Bisher | Festgelegt…
           '|---|---|---|---|---|---|']  # ↳ Ergänzt render um '|---|---|---|---|---|---|']
    for r in rows:  # ↳ Steuert die Schleife mit r in rows
        out.append(f"| [{cell(r['name'])}](#{anchor(r['name'])}) | {cell(r['before'])} | {cell(version_of(r))} | "  # ↳ Ruft out.append auf.
                   f"{cell(r['newest'])} ({date(r['checked'])}) | {cell(r['target'])} | {r['state']} |")  # ↳ Ergänzt render um f"{cell(r['newest'])}…
    out += ['', '## Einzelheiten', '']  # ↳ Aktualisiert out über += mit ['', '## Einzelheiten', '']
    for r in rows:  # ↳ Steuert die Schleife mit r in rows
        version, _, commit = r['pinned'].partition(' @ ')  # ↳ Ergänzt render um version, _, commit =…
        places = ', '.join(sorted({f'`{p[0]}`' for p in pins(r)})) or '–'  # ↳ Setzt places auf ', '.join(sorted({f'`{p[0]}`' for…
        source = f"[{r['source'].split('://', 1)[1].rstrip('/')}]({r['source']})" if r['source'] != '–' else '–'  # ↳ Setzt source auf f"[{r['source'].split('://'…
        query = f"`{r['query']}`" if r['query'] != '–' else 'keine'  # ↳ Setzt query auf f"`{r['query']}`" if r['query']…
        out += [f"### {r['name']}", '',  # ↳ Aktualisiert out über += mit [f"### {r['name']}", '',
                f"- **Zweck und Einsatz:** {cell(r['use'])}",  # ↳ Ergänzt render um f"- **Zweck und Einsatz:**…
                f"- **Versionen:** bisher {cell(r['before'])}, festgelegt {cell(version)}"  # ↳ Ergänzt render um f"- **Versionen:** bisher…
                + (f" auf Commit `{commit}`" if commit else '')  # ↳ Ergänzt render um + (f" auf Commit `{commit}`" if…
                + f", neueste stabile {cell(r['newest'])} (geprüft am {date(r['checked'])}), Ziel {cell(r['target'])}",  # ↳ Ergänzt render um + f", neueste stabile…
                f"- **Stand:** {r['state']}",  # ↳ Ergänzt render um f"- **Stand:** {r['state']}",
                f'- **Quelle:** {source}, Abfrage {query}',  # ↳ Ergänzt render um f'- **Quelle:** {source}, Abfrage…
                f"- **Lizenz:** {cell(r['license'])}",  # ↳ Ergänzt render um f"- **Lizenz:**…
                f"- **Support:** {cell(r['support'])}",  # ↳ Ergänzt render um f"- **Support:**…
                f"- **Sicherheit:** {cell(r['security'])}",  # ↳ Ergänzt render um f"- **Sicherheit:**…
                f"- **Abhängigkeiten:** {cell(r['deps'])}",  # ↳ Ergänzt render um f"- **Abhängigkeiten:**…
                f"- **Kompatibilität:** {cell(r['compat'])}",  # ↳ Ergänzt render um f"- **Kompatibilität:**…
                f"- **Nutzen:** {cell(r['benefit'])}",  # ↳ Ergänzt render um f"- **Nutzen:**…
                f"- **Prüfung:** {cell(r['tests'])}",  # ↳ Ergänzt render um f"- **Prüfung:**…
                f"- **Grenzen:** {cell(r['limits'])}",  # ↳ Ergänzt render um f"- **Grenzen:**…
                f'- **Festgelegt in:** {places}', '']  # ↳ Ergänzt render um f'- **Festgelegt in:** {places}'…
    out += ['## Prüfen und ändern', '',  # ↳ Aktualisiert out über += mit ['## Prüfen und ändern', '',
            '- `python3 -B native/Tools/abhaengigkeiten.py` prüft ohne Netz, ob jede Festlegung im Repository der '  # ↳ Ergänzt render um '- `python3 -B…
            'Registerzeile entspricht, ob alle aktiven Projekte, Skripte und Anleitungen dasselbe Zielframework nennen, '  # ↳ Ergänzt render um 'Registerzeile entspricht, ob alle…
            'ob jedes Projekt mit NuGet-Paketen seine Sperrdateien mit Prüfsummen hat und ob diese Seite aktuell ist. '  # ↳ Ergänzt render um 'ob jedes Projekt mit NuGet-Paketen…
            'Der Prüflauf (einzelnachweis.sh) und die Prüfpipeline auf GitHub rufen es auf.',  # ↳ Ergänzt render um 'Der Prüflauf (einzelnachweis.sh)…
            '- `--online` fragt die offiziellen Quellen ab (NuGet, npm, nodejs.org, Releaseindex von .NET, Git-Tags '  # ↳ Ergänzt render um '- `--online` fragt die offiziellen…
            'der Projekte) und meldet neuere stabile Versionen. Bei GitHub-Aktionen prüft es zusätzlich, ob der Tag '  # ↳ Ergänzt render um 'der Projekte) und meldet neuere…
            'noch auf den festgelegten Commit zeigt. Für Godot und die .NET-Laufzeit vergleicht es die Lizenzhinweise '  # ↳ Beschreibt den Abgleich der ausgelieferten Hinweise.
            'unter native/Licenses, die ins Windows-Paket kommen, mit den Dateien der festgelegten Version. Es ändert '  # ↳ Nennt Ort und Maßstab des Vergleichs.
            'nichts.',  # ↳ Hält fest, dass der Abgleich nur berichtet.
            '- Versionswechsel: neue Version an der offiziellen Quelle prüfen, keine Vorab-, Beta- oder '  # ↳ Ergänzt render um '- Versionswechsel: neue Version an…
            'Nightly-Versionen. Dann alle Stellen unter „Festgelegt in“ ändern, die Registerzeile anpassen '  # ↳ Ergänzt render um 'Nightly-Versionen. Dann alle…
            '(Festgelegt, Neueste stabile Version, Geprüft am, Stand), bei NuGet-Paketen `--sperrdateien` und zuletzt '  # ↳ Ergänzt render um '(Festgelegt, Neueste stabile…
            '`--schreiben`. Bei Godot und der .NET-Laufzeit die Lizenzhinweise unter native/Licenses aus der neuen '  # ↳ Verlangt neue Hinweise mit jedem Wechsel der ausgelieferten Komponenten.
            'Version übernehmen, bei .NET aus dem Laufzeitpaket Microsoft.NETCore.App.Runtime.win-x64. Betrifft der '  # ↳ Nennt die Quelle der .NET-Hinweise im Paket.
            'Wechsel das Spiel, folgt ein eigener Prüflauf.',  # ↳ Verweist auf den Prüflauf bei Spieländerungen.
            '- Neue Abhängigkeit nur mit tatsächlichem Nutzen und mit vollständiger Zeile. NuGet-Pakete bekommen '  # ↳ Ergänzt render um '- Neue Abhängigkeit nur mit…
            'Sperrdateien, npm-Pakete ein package.json mit package-lock.json. Die Python-Werkzeuge bleiben bei der '  # ↳ Ergänzt render um 'Sperrdateien, npm-Pakete ein…
            'Standardbibliothek, solange kein externes Paket nötig ist.',  # ↳ Ergänzt render um 'Standardbibliothek, solange kein…
            '- Historische Fassungen, Tags und Releases werden nicht nachträglich modernisiert. Ältere Releases baut der '  # ↳ Ergänzt render um '- Historische Fassungen, Tags und…
            'Workflow Windows-Paket weiter mit ihrer eigenen Werkzeugkette.', '']  # ↳ Ergänzt render um 'Workflow Windows-Paket weiter mit…
    return '\n'.join(out)  # ↳ Liefert '\n'.join(out)


def check():  # ↳ Definiert die Funktion check
    errors = []  # ↳ Setzt errors auf []
    rows = load(errors)  # ↳ Setzt rows auf load(errors)
    if errors:  # ↳ Prüft die Bedingung errors
        print('\n'.join('FEHLER ' + e for e in errors))  # ↳ Gibt '\n'.join('FEHLER ' + e for e in errors aus.
        return 1  # ↳ Liefert 1
    files = tracked()  # ↳ Setzt files auf tracked()
    places = check_pins(rows, errors)  # ↳ Setzt places auf check_pins(rows, errors)
    tfm, paths = check_framework(rows, files, errors)  # ↳ Ergänzt check um tfm, paths = check_framework(rows…
    sdk, locks = check_locks(rows, files, errors)  # ↳ Ergänzt check um sdk, locks = check_locks(rows…
    if not PAGE.is_file() or PAGE.read_text(encoding='utf-8') != render(rows):  # ↳ Prüft die Bedingung not PAGE.is_file() or…
        errors.append(f'{PAGE.relative_to(ROOT)} ist nicht aktuell, --schreiben ausführen')  # ↳ Ruft errors.append auf.
    if errors:  # ↳ Prüft die Bedingung errors
        print('\n'.join('FEHLER ' + e for e in errors))  # ↳ Gibt '\n'.join('FEHLER ' + e for e in errors aus.
        return 1  # ↳ Liefert 1
    print(f'OK Abhängigkeiten · {len(rows)} Einträge · {places} Festlegungen · Zielframework {tfm} in {paths} '  # ↳ Gibt f'OK Abhängigkeiten · {len(rows)} Einträge ·… aus.
          f'Pfadangaben · {locks} NuGet-Sperrdateien mit Godot.NET.Sdk {sdk} und Prüfsummen')  # ↳ Ergänzt check um f'Pfadangaben · {locks}…
    return 0  # ↳ Liefert 0


def fetch(url):  # ↳ Definiert die Funktion fetch
    return json.loads(fetch_raw(url))  # ↳ Liest die Antwort als JSON.


def fetch_raw(url):  # ↳ Lädt eine Datei unverändert, etwa einen Lizenzhinweis.
    with urllib.request.urlopen(urllib.request.Request(url, headers=AGENT), timeout=60) as response:  # ↳ Begrenzt die Lebensdauer von urllib.request.urlopen(urllib.request.Request(ur…
        return response.read()  # ↳ Liefert die Bytes der Antwort.


def notices(row):  # ↳ Vergleicht die ausgelieferten Lizenzhinweise einer Zeile mit ihrer Quelle.
    """Ausgelieferte Lizenzhinweise einer Registerzeile gegen die Quelle zur festgelegten Version, Rückgabe: Abweichungen."""  # ↳ Erklärt Zweck und Rückgabe.
    differences = 0  # ↳ Zählt fehlende Quellen und abweichende Texte.
    for path, url in NOTICES.get(row['key'], ()):  # ↳ Prüft jede Hinweisdatei der Komponente.
        source = expand(url, row)  # ↳ Setzt die festgelegte Version in die Adresse ein.
        try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            # Zeilenenden zählen nicht: Das Repository von .NET speichert LF, das Laufzeitpaket CRLF.
            same = fetch_raw(source).replace(b'\r\n', b'\n') == (ROOT / path).read_bytes().replace(b'\r\n', b'\n')  # ↳ Vergleicht den Text ohne Zeilenenden.
        except OSError as error:  # ↳ Behandelt fehlende Datei oder Quelle als Abweichung.
            print(f"{'':16} Lizenzhinweis {path} nicht prüfbar: {error}")  # ↳ Nennt Datei und Fehler.
            differences += 1  # ↳ Zählt die ungeprüfte Datei mit.
            continue  # ↳ Springt zum nächsten Durchlauf.
        if same:  # ↳ Prüft die Bedingung same
            print(f"{'':16} Lizenzhinweis {path} wie in {version_of(row)}")  # ↳ Bestätigt den Stand der festgelegten Version.
        else:  # ↳ Verarbeitet den übrigen Fall.
            print(f"{'':16} Lizenzhinweis {path} weicht von {source} ab, Text von dort übernehmen")  # ↳ Nennt die Quelle für die Aktualisierung.
            differences += 1  # ↳ Zählt den veralteten Hinweis.
    return differences  # ↳ Liefert die Zahl der Abweichungen.


def key(version):  # ↳ Definiert die Funktion key
    return tuple(int(part) for part in re.findall(r'\d+', version))  # ↳ Liefert tuple(int(part) for part in re.findall(r'\d+'…


def git_tags(url):  # ↳ Definiert die Funktion git_tags
    out = subprocess.run(['git', 'ls-remote', '--tags', url], capture_output=True, text=True, timeout=600,  # ↳ Setzt out auf subprocess.run(['git'…
                         check=True).stdout  # ↳ Setzt check auf True).stdout
    tags = {}  # ↳ Setzt tags auf {}
    for line in out.splitlines():  # ↳ Steuert die Schleife mit line in out.splitlines()
        sha, ref = line.split('\t')  # ↳ Ergänzt git_tags um sha, ref = line.split('\t')
        name = ref.removeprefix('refs/tags/')  # ↳ Setzt name auf ref.removeprefix('refs/tags/')
        if name.endswith('^{}'):  # ↳ Prüft die Bedingung name.endswith('^{}')
            tags[name[:-3]] = sha  # ↳ Ergänzt git_tags um tags[name[:-3]] = sha
        else:  # ↳ Verarbeitet den übrigen Fall.
            tags.setdefault(name, sha)  # ↳ Ruft tags.setdefault auf.
    return tags  # ↳ Liefert tags


def newest(query):  # ↳ Definiert die Funktion newest
    kind, *args = query.split()  # ↳ Ergänzt newest um kind, *args = query.split()
    if kind == 'nuget':  # ↳ Prüft die Bedingung kind == 'nuget'
        versions = fetch(f'https://api.nuget.org/v3-flatcontainer/{args[0].lower()}/index.json')['versions']  # ↳ Setzt versions auf fetch(f'https://api.nuget.org/v3-f…
        return max((v for v in versions if '-' not in v), key=key), {}  # ↳ Liefert max((v for v in versions if '-' not in v)…
    if kind == 'npm':  # ↳ Prüft die Bedingung kind == 'npm'
        return fetch('https://registry.npmjs.org/' + urllib.parse.quote(args[0], safe='@'))['dist-tags']['latest'], {}  # ↳ Liefert fetch('https://registry.npmjs.org/' +…
    if kind == 'node':  # ↳ Prüft die Bedingung kind == 'node'
        return next(r['version'][1:] for r in fetch('https://nodejs.org/dist/index.json')  # ↳ Liefert next(r['version'][1:] for r in…
                    if r['lts'] and '-' not in r['version']), {}  # ↳ Prüft die Bedingung r['lts'] and '-' not in r['version']), {}
    if kind == 'dotnet':  # ↳ Prüft die Bedingung kind == 'dotnet'
        index = None  # ↳ Setzt index auf None
        for url in ('https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json',  # ↳ Steuert die Schleife mit url in…
                    'https://raw.githubusercontent.com/dotnet/core/main/release-notes/releases-index.json'):  # ↳ Legt den Eintrag https fest.
            try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
                index = fetch(url)['releases-index']  # ↳ Setzt index auf fetch(url)['releases-index']
                break  # ↳ Beendet die Schleife oder Fallunterscheidung.
            except OSError:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
                continue  # ↳ Springt zum nächsten Durchlauf.
        if index is None:  # ↳ Prüft die Bedingung index is None
            raise OSError('Releaseindex von .NET nicht erreichbar')  # ↳ Bricht mit OSError('Releaseindex von .NET nicht… ab.
        stable = [c for c in index if c['support-phase'] in ('active', 'maintenance')]  # ↳ Setzt stable auf [c for c in index if…
        channel = max(stable, key=lambda c: key(c['channel-version']))  # ↳ Setzt channel auf max(stable, key=lambda c:…
        return channel['latest-sdk' if args[0] == 'sdk' else 'latest-release'], {}  # ↳ Liefert channel['latest-sdk' if args[0] == 'sdk' else…
    if kind == 'git':  # ↳ Prüft die Bedingung kind == 'git'
        tags = git_tags(args[0])  # ↳ Setzt tags auf git_tags(args[0])
        found = [(m[1], tag) for tag in tags if (m := re.fullmatch(args[1], tag))]  # ↳ Setzt found auf [(m[1], tag) for tag in tags if…
        return max(found, key=lambda f: key(f[0]))[0], tags  # ↳ Liefert max(found, key=lambda f: key(f[0]))[0], tags
    raise ValueError(query)  # ↳ Bricht mit ValueError(query) ab.


def online(strict):  # ↳ Definiert die Funktion online
    errors = []  # ↳ Setzt errors auf []
    rows = load(errors)  # ↳ Setzt rows auf load(errors)
    if errors:  # ↳ Prüft die Bedingung errors
        print('\n'.join('FEHLER ' + e for e in errors))  # ↳ Gibt '\n'.join('FEHLER ' + e for e in errors aus.
        return 1  # ↳ Liefert 1
    differences = 0  # ↳ Setzt differences auf 0
    for r in rows:  # ↳ Steuert die Schleife mit r in rows
        if r['query'] == '–':  # ↳ Prüft die Bedingung r['query'] == '–'
            print(f"{r['key']:16} keine Abfrage ({r['source']})")  # ↳ Gibt f"{r['key']:16} keine Abfrage ({r['source']})" aus.
            continue  # ↳ Springt zum nächsten Durchlauf.
        try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            found, tags = newest(r['query'])  # ↳ Ergänzt online um found, tags = newest(r['query'])
        except (OSError, subprocess.SubprocessError, ValueError, KeyError) as error:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
            print(f"{r['key']:16} nicht erreichbar: {error}")  # ↳ Gibt f"{r['key']:16} nicht erreichbar: {error}" aus.
            differences += 1  # ↳ Aktualisiert differences über += mit 1
            continue  # ↳ Springt zum nächsten Durchlauf.
        listed = re.match(r'[\w.]*', r['newest'])[0]  # ↳ Setzt listed auf re.match(r'[\w.]*'…
        verdict = 'wie im Register' if found == listed else f"Register nennt {r['newest']}, bitte prüfen"  # ↳ Setzt verdict auf 'wie im Register' if found ==…
        differences += found != listed  # ↳ Aktualisiert differences über += mit found != listed
        version, _, commit = r['pinned'].partition(' @ ')  # ↳ Ergänzt online um version, _, commit =…
        if commit:  # ↳ Prüft die Bedingung commit
            sha = tags.get('v' + version)  # ↳ Setzt sha auf tags.get('v' + version)
            if sha != commit:  # ↳ Prüft die Bedingung sha != commit
                verdict += f' · Tag v{version} zeigt auf {sha} statt auf den festgelegten Commit'  # ↳ Aktualisiert verdict über += mit f' · Tag v{version} zeigt auf {sha} statt auf…
                differences += 1  # ↳ Aktualisiert differences über += mit 1
            else:  # ↳ Verarbeitet den übrigen Fall.
                verdict += f' · Tag v{version} zeigt auf den festgelegten Commit'  # ↳ Aktualisiert verdict über += mit f' · Tag v{version} zeigt auf den festgelegten…
        print(f"{r['key']:16} festgelegt {version:10} neueste {found:12} {verdict}")  # ↳ Gibt f"{r['key']:16} festgelegt {version:10} neueste… aus.
        differences += notices(r)  # ↳ Prüft die ausgelieferten Lizenzhinweise der festgelegten Version.
    print(('ABWEICHUNG' if differences else 'OK') + f' Online-Abgleich · {len(rows)} Einträge · {differences} Abweichungen')  # ↳ Gibt 'ABWEICHUNG' if differences else 'OK') + f'… aus.
    return 1 if strict and differences else 0  # ↳ Liefert 1 if strict and differences else 0


def lockfiles():  # ↳ Definiert die Funktion lockfiles
    for project, _, godot in package_projects(tracked()):  # ↳ Steuert die Schleife mit project, _, godot in package_projects(tracked())
        runs = [[]] + ([['-p:Configuration=ExportRelease', f'-p:RuntimeIdentifier={EXPORT_RID}']] if godot else [])  # ↳ Setzt runs auf [[]] +…
        for extra in runs:  # ↳ Steuert die Schleife mit extra in runs
            command = ['dotnet', 'restore', str(project), '--force-evaluate', '-p:RestoreLockedMode=false', *extra]  # ↳ Setzt command auf ['dotnet', 'restore'…
            print(' '.join(command[:3] + command[4:]))  # ↳ Gibt ' '.join(command[:3] + command[4:] aus.
            subprocess.run(command, cwd=ROOT, check=True)  # ↳ Ruft subprocess.run auf.
    return check()  # ↳ Liefert check()


def main():  # ↳ Definiert die Funktion main
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)  # ↳ Setzt parser auf argparse.ArgumentParser(descriptio…
    group = parser.add_mutually_exclusive_group()  # ↳ Setzt group auf parser.add_mutually_exclusive_grou…
    group.add_argument('--schreiben', action='store_true', help='Übersicht neu schreiben, danach prüfen')  # ↳ Ruft group.add_argument auf.
    group.add_argument('--online', action='store_true', help='mit den offiziellen Quellen vergleichen')  # ↳ Ruft group.add_argument auf.
    group.add_argument('--sperrdateien', action='store_true', help='NuGet-Sperrdateien neu erzeugen')  # ↳ Ruft group.add_argument auf.
    group.add_argument('--wert', metavar='SCHLÜSSEL', help='festgelegte Version einer Zeile ausgeben')  # ↳ Ruft group.add_argument auf.
    parser.add_argument('--streng', action='store_true', help='mit --online: Rückgabe 1 bei einer Abweichung')  # ↳ Ruft parser.add_argument auf.
    args = parser.parse_args()  # ↳ Setzt args auf parser.parse_args()
    if args.wert:  # ↳ Prüft die Bedingung args.wert
        errors = []  # ↳ Setzt errors auf []
        row = next((r for r in load(errors) if r['key'] == args.wert), None)  # ↳ Setzt row auf next((r for r in load(errors) if…
        if row is None or row['pinned'] == '–':  # ↳ Prüft die Bedingung row is None or row['pinned'] == '–'
            sys.exit(f'Keine festgelegte Version für {args.wert}')  # ↳ Ruft sys.exit auf.
        print(version_of(row))  # ↳ Gibt version_of(row aus.
        return 0  # ↳ Liefert 0
    if args.schreiben:  # ↳ Prüft die Bedingung args.schreiben
        errors = []  # ↳ Setzt errors auf []
        rows = load(errors)  # ↳ Setzt rows auf load(errors)
        if errors:  # ↳ Prüft die Bedingung errors
            print('\n'.join('FEHLER ' + e for e in errors))  # ↳ Gibt '\n'.join('FEHLER ' + e for e in errors aus.
            return 1  # ↳ Liefert 1
        PAGE.write_text(render(rows), encoding='utf-8')  # ↳ Ruft PAGE.write_text auf.
        return check()  # ↳ Liefert check()
    if args.online:  # ↳ Prüft die Bedingung args.online
        return online(args.streng)  # ↳ Liefert online(args.streng)
    if args.sperrdateien:  # ↳ Prüft die Bedingung args.sperrdateien
        return lockfiles()  # ↳ Liefert lockfiles()
    return check()  # ↳ Liefert check()


if __name__ == '__main__':  # ↳ Prüft die Bedingung __name__ == '__main__'
    sys.exit(main())  # ↳ Ruft sys.exit auf.
