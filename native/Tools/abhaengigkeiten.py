"""Abhängigkeitsregister von Bloom & Prosper prüfen, Übersicht schreiben und mit offiziellen Quellen vergleichen.

Quelle: docs/Hofgarten/Abhaengigkeiten.psv. Erzeugte Übersicht: docs/Hofgarten/ABHAENGIGKEITEN.md.

  python3 -B native/Tools/abhaengigkeiten.py                 Register, Festlegungen im Repository, Zielframework,
                                                             NuGet-Sperrdateien und Übersicht prüfen (ohne Netz,
                                                             Rückgabe 1 bei jeder Abweichung)
  python3 -B native/Tools/abhaengigkeiten.py --schreiben     Übersicht aus der Quelle neu schreiben, danach prüfen
  python3 -B native/Tools/abhaengigkeiten.py --online        neueste stabile Versionen an den offiziellen Quellen
                                                             abfragen und mit dem Register vergleichen; nur Bericht,
                                                             mit --streng Rückgabe 1 bei einer Abweichung
  python3 -B native/Tools/abhaengigkeiten.py --sperrdateien  NuGet-Sperrdateien nach einem Paketwechsel neu erzeugen
                                                             (braucht das .NET SDK aus global.json im PATH)
  python3 -B native/Tools/abhaengigkeiten.py --wert godot    festgelegte Version einer Zeile ausgeben

Nur die Standardbibliothek. Ablauf bei einem Versionswechsel: Abschnitt „Prüfen und ändern“ der Übersicht.
"""
import argparse
import json
import re
import subprocess
import sys
import urllib.parse
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / 'docs/Hofgarten/Abhaengigkeiten.psv'
PAGE = ROOT / 'docs/Hofgarten/ABHAENGIGKEITEN.md'
FIELDS = ('key', 'name', 'use', 'before', 'pinned', 'newest', 'checked', 'target', 'state', 'source', 'query',
          'license', 'support', 'security', 'deps', 'compat', 'benefit', 'tests', 'limits', 'pins')
STATES = ('umgesetzt', 'teilweise', 'offen', 'historisch', 'nicht benötigt', 'extern')
# Bestandteile, die bewusst bei ihrer damaligen Werkzeugkette bleiben: Archive und alte Prüfstände, der eingefrorene
# 2D-Client (ARCHITECTURE.md) sowie Prüfungen und Vergleiche der HTML-Fassung 0.1.1 (Historie/Dokumentation/Uebernahme.md).
HISTORIC = ('Historie/', 'docs/Weitental/', 'docs/Hofgarten/Archiv/', 'native/Client/', 'tests/',
            'native/Tools/compare.mjs', 'CHANGELOG.md')
HISTORIC_RE = re.compile(r'^docs/Weitental2/(Tests\d+/|TESTING-\d)')
SCANNED = ('.py', '.sh', '.ps1', '.cmd', '.yml', '.md', '.mjs', '.cjs', '.cs', '.csproj', '.props')
BIN_PATH = re.compile(r'bin/(?:Release|Debug)/(net\d+\.\d+)/')
GODOT_PACKAGES = ('GodotSharp', 'GodotSharpEditor', 'Godot.SourceGenerators')
EXPORT_RID = 'win-x64'
AGENT = {'User-Agent': 'Bloom-Prosper-Abhaengigkeiten'}


def anchor(title):
    """Wie docs/Weitental2-Seiten und GitHub: Kleinbuchstaben, Satzzeichen weg, Leerzeichen zu Bindestrichen."""
    return re.sub(r'[^\w -]', '', title.lower()).replace(' ', '-')


def load(errors):
    rows, keys, names = [], set(), set()
    for number, line in enumerate(SOURCE.read_text(encoding='utf-8').splitlines(), 1):
        if not line.strip() or line.startswith('#'):
            continue
        parts = line.split('|')
        if len(parts) != len(FIELDS):
            errors.append(f'{SOURCE.name}:{number}: {len(parts)} statt {len(FIELDS)} Felder')
            continue
        row = dict(zip(FIELDS, (p.strip() for p in parts)), line=number)
        where = f"{SOURCE.name}:{number} ({row['key']})"
        if not re.fullmatch(r'[a-z0-9-]+', row['key']) or row['key'] in keys:
            errors.append(f'{where}: Schlüssel ungültig oder doppelt')
        if row['name'] in names:
            errors.append(f'{where}: Komponente doppelt')
        keys.add(row['key'])
        names.add(row['name'])
        for field in FIELDS:
            if not row[field]:
                errors.append(f'{where}: Feld {field} leer, „–“ eintragen, wenn nichts zutrifft')
        if row['state'] not in STATES:
            errors.append(f"{where}: Stand „{row['state']}“ nicht in {', '.join(STATES)}")
        if row['checked'] != '–' and not re.fullmatch(r'\d{4}-\d\d-\d\d', row['checked']):
            errors.append(f'{where}: Geprüft am als JJJJ-MM-TT oder „–“')
        if row['source'] != '–' and not row['source'].startswith('https://'):
            errors.append(f'{where}: Quelle muss eine https-Adresse sein')
        if row['query'] != '–' and row['query'].split()[0] not in ('git', 'nuget', 'npm', 'node', 'dotnet'):
            errors.append(f'{where}: Abfrage unbekannt')
        rows.append(row)
    return rows


def version_of(row):
    return row['pinned'].partition(' @ ')[0]


def pins(row):
    return [] if row['pins'] == '–' else [p.split(' ~ ', 1) for p in row['pins'].split(' ; ')]


def expand(text, row):
    version, _, commit = row['pinned'].partition(' @ ')
    minor = '.'.join(version.split('.')[:2])
    return (text.replace('{v_re}', re.escape(version)).replace('{v}', version)
            .replace('{minor}', minor).replace('{x}', commit))


def tracked():
    out = subprocess.run(['git', 'ls-files', '-z'], cwd=ROOT, capture_output=True, check=True).stdout
    return [p for p in out.decode('utf-8').split('\0') if p]


def historic(path):
    return path.startswith(HISTORIC) or bool(HISTORIC_RE.match(path))


def check_pins(rows, errors):
    count = 0
    for row in rows:
        for pin in pins(row):
            where = f"{row['key']}: Festlegung „{' ~ '.join(pin)}“"
            if len(pin) != 2:
                errors.append(where + ' ohne „ ~ “')
                continue
            path, text = pin
            if row['pinned'] == '–' and re.search(r'\{(v|v_re|minor)\}', text):
                errors.append(where + ' braucht eine festgelegte Version')
                continue
            if '{x}' in text and ' @ ' not in row['pinned']:
                errors.append(where + ' braucht einen Commit hinter „ @ “')
                continue
            file = ROOT / path
            if not file.is_file():
                errors.append(f'{where}: Datei fehlt')
            elif expand(text, row) not in file.read_text(encoding='utf-8'):
                errors.append(f'{where}: „{expand(text, row)}“ steht nicht in {path}')
            count += 1
    return count


def check_framework(rows, files, errors):
    """Alle aktiven Projekte und jede Pfadangabe bin/<Konfiguration>/<Zielframework> folgen der Registerzeile."""
    tfm = version_of(next(r for r in rows if r['key'] == 'zielframework'))
    paths = 0
    for path in files:
        if historic(path) or not path.endswith(SCANNED) or path.startswith('vorschau/'):
            continue
        text = (ROOT / path).read_text(encoding='utf-8', errors='replace')
        for match in BIN_PATH.finditer(text):
            paths += 1
            if match[1] != tfm:
                errors.append(f'{path}: Pfad {match[0]} nennt {match[1]} statt {tfm}')
        if path.startswith('native/') and path.endswith('.csproj'):
            own = re.search(r'<TargetFrameworks?>([^<]+)</TargetFrameworks?>', text)
            if own and own[1] != tfm:
                errors.append(f'{path}: Zielframework {own[1]} statt {tfm}')
    return tfm, paths


def package_projects(files):
    for path in files:
        if not path.endswith('.csproj') or historic(path):
            continue
        text = (ROOT / path).read_text(encoding='utf-8')
        godot = 'Godot.NET.Sdk/' in text
        if godot or '<PackageReference' in text:
            yield ROOT / path, text, godot


def check_locks(rows, files, errors):
    """Jedes aktive Projekt mit NuGet-Paketen hat Sperrdateien, die Godot-Pakete folgen der Registerzeile."""
    sdk = version_of(next(r for r in rows if r['key'] == 'godot-net-sdk'))
    tfm = version_of(next(r for r in rows if r['key'] == 'zielframework'))
    count = 0
    for project, text, godot in package_projects(files):
        name = project.relative_to(ROOT).as_posix()
        for setting in ('<RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>',
                        '<RestoreLockedMode>true</RestoreLockedMode>'):
            if setting not in text:
                errors.append(f'{name}: {setting} fehlt')
        # GodotSharpEditor gibt es nur in Debug, der Export bekommt deshalb eine eigene Sperrdatei mit win-x64.
        locks = {'packages.lock.json': [tfm]}
        if godot:
            locks['packages.export.lock.json'] = [tfm, f'{tfm}/{EXPORT_RID}']
            if 'packages.export.lock.json' not in text:
                errors.append(f'{name}: NuGetLockFilePath für die Exportkonfigurationen fehlt')
        for lock, targets in locks.items():
            path = project.parent / lock
            label = path.relative_to(ROOT).as_posix()
            if label not in files:
                errors.append(f'{label} fehlt oder ist nicht versioniert, --sperrdateien ausführen')
                continue
            count += 1
            data = json.loads(path.read_text(encoding='utf-8'))
            deps = data.get('dependencies', {})
            if data.get('version') != 1 or sorted(deps) != sorted(targets):
                errors.append(f'{label}: Format oder Ziele {sorted(deps)} statt {targets}')
                continue
            packages = deps[tfm]
            for package, info in packages.items():
                if info.get('type') != 'Project' and not (info.get('resolved') and info.get('contentHash')):
                    errors.append(f'{label}: {package} ohne Version oder Prüfsumme')
                if package in GODOT_PACKAGES and info.get('resolved') != sdk:
                    errors.append(f"{label}: {package} {info.get('resolved')} statt {sdk}")
            if godot:
                want = {'GodotSharp', 'Godot.SourceGenerators'} | ({'GodotSharpEditor'} if lock == 'packages.lock.json' else set())
                have = {p for p in packages if p in GODOT_PACKAGES}
                if have != want:
                    errors.append(f'{label}: Godot-Pakete {sorted(have)} statt {sorted(want)}')
    return sdk, count


def cell(text):
    return text.replace('<', '&lt;').replace('>', '&gt;').replace('*', '\\*')


def date(text):
    return text if text == '–' else '.'.join(reversed(text.split('-')))


def render(rows):
    out = ['# Abhängigkeiten und Werkzeugversionen', '',
           'Diese Seite entsteht aus [Abhaengigkeiten.psv](Abhaengigkeiten.psv) mit '
           '`python3 -B native/Tools/abhaengigkeiten.py --schreiben`. Änderungen gehören in die Quelle. Der Plan '
           'der Modernisierung steht in [MODERNISIERUNG.md](../Weitental2/MODERNISIERUNG.md), die Prüfläufe in '
           '[TESTING.md](../../TESTING.md#prüflauf-nach-einer-änderung-am-spiel).', '',
           '[Übersicht](#übersicht) · [Einzelheiten](#einzelheiten) · [Prüfen und ändern](#prüfen-und-ändern)', '',
           '## Übersicht', '',
           '„Festgelegt“ ist die Version, die das Repository vorgibt. „Neueste stabile Version“ stammt aus der '
           'offiziellen Quelle am genannten Tag, Vorabversionen zählen nicht. „Historisch“ heißt: Das Werkzeug gehört '
           'zu einer früheren Fassung und bleibt unverändert.', '',
           '| Komponente | Bisher | Festgelegt | Neueste stabile Version | Ziel | Stand |',
           '|---|---|---|---|---|---|']
    for r in rows:
        out.append(f"| [{cell(r['name'])}](#{anchor(r['name'])}) | {cell(r['before'])} | {cell(version_of(r))} | "
                   f"{cell(r['newest'])} ({date(r['checked'])}) | {cell(r['target'])} | {r['state']} |")
    out += ['', '## Einzelheiten', '']
    for r in rows:
        version, _, commit = r['pinned'].partition(' @ ')
        places = ', '.join(sorted({f'`{p[0]}`' for p in pins(r)})) or '–'
        source = f"[{r['source'].split('://', 1)[1].rstrip('/')}]({r['source']})" if r['source'] != '–' else '–'
        query = f"`{r['query']}`" if r['query'] != '–' else 'keine'
        out += [f"### {r['name']}", '',
                f"- **Zweck und Einsatz:** {cell(r['use'])}",
                f"- **Versionen:** bisher {cell(r['before'])}, festgelegt {cell(version)}"
                + (f" auf Commit `{commit}`" if commit else '')
                + f", neueste stabile {cell(r['newest'])} (geprüft am {date(r['checked'])}), Ziel {cell(r['target'])}",
                f"- **Stand:** {r['state']}",
                f'- **Quelle:** {source}, Abfrage {query}',
                f"- **Lizenz:** {cell(r['license'])}",
                f"- **Support:** {cell(r['support'])}",
                f"- **Sicherheit:** {cell(r['security'])}",
                f"- **Abhängigkeiten:** {cell(r['deps'])}",
                f"- **Kompatibilität:** {cell(r['compat'])}",
                f"- **Nutzen:** {cell(r['benefit'])}",
                f"- **Prüfung:** {cell(r['tests'])}",
                f"- **Grenzen:** {cell(r['limits'])}",
                f'- **Festgelegt in:** {places}', '']
    out += ['## Prüfen und ändern', '',
            '- `python3 -B native/Tools/abhaengigkeiten.py` prüft ohne Netz, ob jede Festlegung im Repository der '
            'Registerzeile entspricht, ob alle aktiven Projekte, Skripte und Anleitungen dasselbe Zielframework nennen, '
            'ob jedes Projekt mit NuGet-Paketen seine Sperrdateien mit Prüfsummen hat und ob diese Seite aktuell ist. '
            'Der Prüflauf (einzelnachweis.sh) und die Prüfpipeline auf GitHub rufen es auf.',
            '- `--online` fragt die offiziellen Quellen ab (NuGet, npm, nodejs.org, Releaseindex von .NET, Git-Tags '
            'der Projekte) und meldet neuere stabile Versionen. Bei GitHub-Aktionen prüft es zusätzlich, ob der Tag '
            'noch auf den festgelegten Commit zeigt. Es ändert nichts.',
            '- Versionswechsel: neue Version an der offiziellen Quelle prüfen, keine Vorab-, Beta- oder '
            'Nightly-Versionen. Dann alle Stellen unter „Festgelegt in“ ändern, die Registerzeile anpassen '
            '(Festgelegt, Neueste stabile Version, Geprüft am, Stand), bei NuGet-Paketen `--sperrdateien` und zuletzt '
            '`--schreiben`. Betrifft der Wechsel das Spiel, folgt ein eigener Prüflauf.',
            '- Neue Abhängigkeit nur mit tatsächlichem Nutzen und mit vollständiger Zeile. NuGet-Pakete bekommen '
            'Sperrdateien, npm-Pakete ein package.json mit package-lock.json. Die Python-Werkzeuge bleiben bei der '
            'Standardbibliothek, solange kein externes Paket nötig ist.',
            '- Historische Fassungen, Tags und Releases werden nicht nachträglich modernisiert. Ältere Releases baut der '
            'Workflow Windows-Paket weiter mit ihrer eigenen Werkzeugkette.', '']
    return '\n'.join(out)


def check():
    errors = []
    rows = load(errors)
    if errors:
        print('\n'.join('FEHLER ' + e for e in errors))
        return 1
    files = tracked()
    places = check_pins(rows, errors)
    tfm, paths = check_framework(rows, files, errors)
    sdk, locks = check_locks(rows, files, errors)
    if not PAGE.is_file() or PAGE.read_text(encoding='utf-8') != render(rows):
        errors.append(f'{PAGE.relative_to(ROOT)} ist nicht aktuell, --schreiben ausführen')
    if errors:
        print('\n'.join('FEHLER ' + e for e in errors))
        return 1
    print(f'OK Abhängigkeiten · {len(rows)} Einträge · {places} Festlegungen · Zielframework {tfm} in {paths} '
          f'Pfadangaben · {locks} NuGet-Sperrdateien mit Godot.NET.Sdk {sdk} und Prüfsummen')
    return 0


def fetch(url):
    with urllib.request.urlopen(urllib.request.Request(url, headers=AGENT), timeout=60) as response:
        return json.loads(response.read())


def key(version):
    return tuple(int(part) for part in re.findall(r'\d+', version))


def git_tags(url):
    out = subprocess.run(['git', 'ls-remote', '--tags', url], capture_output=True, text=True, timeout=600,
                         check=True).stdout
    tags = {}
    for line in out.splitlines():
        sha, ref = line.split('\t')
        name = ref.removeprefix('refs/tags/')
        if name.endswith('^{}'):
            tags[name[:-3]] = sha
        else:
            tags.setdefault(name, sha)
    return tags


def newest(query):
    kind, *args = query.split()
    if kind == 'nuget':
        versions = fetch(f'https://api.nuget.org/v3-flatcontainer/{args[0].lower()}/index.json')['versions']
        return max((v for v in versions if '-' not in v), key=key), {}
    if kind == 'npm':
        return fetch('https://registry.npmjs.org/' + urllib.parse.quote(args[0], safe='@'))['dist-tags']['latest'], {}
    if kind == 'node':
        return next(r['version'][1:] for r in fetch('https://nodejs.org/dist/index.json')
                    if r['lts'] and '-' not in r['version']), {}
    if kind == 'dotnet':
        index = None
        for url in ('https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json',
                    'https://raw.githubusercontent.com/dotnet/core/main/release-notes/releases-index.json'):
            try:
                index = fetch(url)['releases-index']
                break
            except OSError:
                continue
        if index is None:
            raise OSError('Releaseindex von .NET nicht erreichbar')
        stable = [c for c in index if c['support-phase'] in ('active', 'maintenance')]
        channel = max(stable, key=lambda c: key(c['channel-version']))
        return channel['latest-sdk' if args[0] == 'sdk' else 'latest-release'], {}
    if kind == 'git':
        tags = git_tags(args[0])
        found = [(m[1], tag) for tag in tags if (m := re.fullmatch(args[1], tag))]
        return max(found, key=lambda f: key(f[0]))[0], tags
    raise ValueError(query)


def online(strict):
    errors = []
    rows = load(errors)
    if errors:
        print('\n'.join('FEHLER ' + e for e in errors))
        return 1
    differences = 0
    for r in rows:
        if r['query'] == '–':
            print(f"{r['key']:16} keine Abfrage ({r['source']})")
            continue
        try:
            found, tags = newest(r['query'])
        except (OSError, subprocess.SubprocessError, ValueError, KeyError) as error:
            print(f"{r['key']:16} nicht erreichbar: {error}")
            differences += 1
            continue
        listed = re.match(r'[\w.]*', r['newest'])[0]
        verdict = 'wie im Register' if found == listed else f"Register nennt {r['newest']}, bitte prüfen"
        differences += found != listed
        version, _, commit = r['pinned'].partition(' @ ')
        if commit:
            sha = tags.get('v' + version)
            if sha != commit:
                verdict += f' · Tag v{version} zeigt auf {sha} statt auf den festgelegten Commit'
                differences += 1
            else:
                verdict += f' · Tag v{version} zeigt auf den festgelegten Commit'
        print(f"{r['key']:16} festgelegt {version:10} neueste {found:12} {verdict}")
    print(('ABWEICHUNG' if differences else 'OK') + f' Online-Abgleich · {len(rows)} Einträge · {differences} Abweichungen')
    return 1 if strict and differences else 0


def lockfiles():
    for project, _, godot in package_projects(tracked()):
        runs = [[]] + ([['-p:Configuration=ExportRelease', f'-p:RuntimeIdentifier={EXPORT_RID}']] if godot else [])
        for extra in runs:
            command = ['dotnet', 'restore', str(project), '--force-evaluate', '-p:RestoreLockedMode=false', *extra]
            print(' '.join(command[:3] + command[4:]))
            subprocess.run(command, cwd=ROOT, check=True)
    return check()


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    group = parser.add_mutually_exclusive_group()
    group.add_argument('--schreiben', action='store_true', help='Übersicht neu schreiben, danach prüfen')
    group.add_argument('--online', action='store_true', help='mit den offiziellen Quellen vergleichen')
    group.add_argument('--sperrdateien', action='store_true', help='NuGet-Sperrdateien neu erzeugen')
    group.add_argument('--wert', metavar='SCHLÜSSEL', help='festgelegte Version einer Zeile ausgeben')
    parser.add_argument('--streng', action='store_true', help='mit --online: Rückgabe 1 bei einer Abweichung')
    args = parser.parse_args()
    if args.wert:
        errors = []
        row = next((r for r in load(errors) if r['key'] == args.wert), None)
        if row is None or row['pinned'] == '–':
            sys.exit(f'Keine festgelegte Version für {args.wert}')
        print(version_of(row))
        return 0
    if args.schreiben:
        errors = []
        rows = load(errors)
        if errors:
            print('\n'.join('FEHLER ' + e for e in errors))
            return 1
        PAGE.write_text(render(rows), encoding='utf-8')
        return check()
    if args.online:
        return online(args.streng)
    if args.sperrdateien:
        return lockfiles()
    return check()


if __name__ == '__main__':
    sys.exit(main())
