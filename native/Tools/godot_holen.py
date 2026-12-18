"""Lädt Godot .NET passend zum Godot.NET.Sdk in native/Tal/BloomAndProsper.csproj von den offiziellen
GitHub-Releases, prüft jede Datei gegen SHA512-SUMS.txt desselben Releases und entpackt sie.

Aufruf: python3 -B native/Tools/godot_holen.py <neuer Zielordner> [--vorlagen]

Gibt am Ende GODOT=<ausführbare Datei> aus, unter Windows die Konsolenfassung. Mit --vorlagen kommen die
Exportvorlagen in den Godot-Datenordner des Benutzers (export_templates/<Version>.stable.mono). Genutzt von der
Prüfpipeline (.github/workflows/pruefung.yml) und für die Werkzeugkette in einer frischen Umgebung. Nur Linux x86_64
und Windows x64. Nur die Standardbibliothek.
"""
import argparse
import hashlib
import os
import platform
import re
import shutil
import stat
import sys
import urllib.request
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
AGENT = {'User-Agent': 'Bloom-Prosper-Werkzeugkette'}


def download(url, target):
    with urllib.request.urlopen(urllib.request.Request(url, headers=AGENT), timeout=600) as response, \
            open(target, 'wb') as out:
        shutil.copyfileobj(response, out, 1 << 20)


def sha512(path):
    digest = hashlib.sha512()
    with open(path, 'rb') as stream:
        for block in iter(lambda: stream.read(1 << 20), b''):
            digest.update(block)
    return digest.hexdigest()


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('ziel', type=Path, help='neuer, leerer Ordner für Downloads und Engine')
    parser.add_argument('--vorlagen', action='store_true', help='auch die Exportvorlagen einrichten')
    args = parser.parse_args()
    project = (ROOT / 'native/Tal/BloomAndProsper.csproj').read_text(encoding='utf-8')
    sdk = re.search(r'Godot\.NET\.Sdk/(\d+\.\d+(?:\.\d+)?)', project)[1]
    version = sdk[:-2] if sdk.endswith('.0') else sdk  # 4.8.0 heißt bei den Releases 4.8-stable
    windows = sys.platform == 'win32'
    if platform.machine().lower() not in ('x86_64', 'amd64'):
        sys.exit('Nur x86_64 wird unterstützt')
    editor = f'Godot_v{version}-stable_mono_' + ('win64.zip' if windows else 'linux_x86_64.zip')
    names = [editor] + ([f'Godot_v{version}-stable_mono_export_templates.tpz'] if args.vorlagen else [])
    target = args.ziel.resolve()
    target.mkdir(parents=True, exist_ok=False)
    base = f'https://github.com/godotengine/godot/releases/download/{version}-stable'
    download(f'{base}/SHA512-SUMS.txt', target / 'SHA512-SUMS.txt')
    sums = {}
    for line in (target / 'SHA512-SUMS.txt').read_text(encoding='utf-8').splitlines():
        if line.strip():
            digest, name = line.split(maxsplit=1)
            sums[name.strip().lstrip('*')] = digest.lower()
    for name in names:
        if name not in sums:
            sys.exit(f'Keine Prüfsumme für {name} in SHA512-SUMS.txt')
        download(f'{base}/{name}', target / name)
        if sha512(target / name) != sums[name]:
            sys.exit(f'Prüfsumme stimmt nicht: {name}')
        print('SHA512 geprüft:', name)
    engine_dir = target / 'engine'
    with zipfile.ZipFile(target / editor) as archive:
        archive.extractall(engine_dir)
    if windows:
        engine = next(engine_dir.rglob('*_console.exe'))
    else:
        engine = next(p for p in engine_dir.rglob(f'Godot_v{version}-stable_mono_linux.x86_64') if p.is_file())
        engine.chmod(engine.stat().st_mode | stat.S_IXUSR | stat.S_IXGRP | stat.S_IXOTH)
    if args.vorlagen:
        data = Path(os.environ['APPDATA']) / 'Godot' if windows else \
            Path(os.environ.get('XDG_DATA_HOME', Path.home() / '.local/share')) / 'godot'
        templates = data / 'export_templates' / f'{version}.stable.mono'
        templates.mkdir(parents=True, exist_ok=True)
        with zipfile.ZipFile(target / names[1]) as archive:
            for member in archive.infolist():
                if member.filename.startswith('templates/') and not member.is_dir():
                    out = templates / member.filename[len('templates/'):]
                    out.parent.mkdir(parents=True, exist_ok=True)
                    with archive.open(member) as source, open(out, 'wb') as sink:
                        shutil.copyfileobj(source, sink)
        print('Exportvorlagen:', templates)
    print(f'GODOT={engine}')
    return 0


if __name__ == '__main__':
    sys.exit(main())
