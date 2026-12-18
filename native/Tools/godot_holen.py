"""Lädt Godot .NET passend zum Godot.NET.Sdk in native/Tal/BloomAndProsper.csproj von den offiziellen
GitHub-Releases, prüft jede Datei gegen SHA512-SUMS.txt desselben Releases und entpackt sie.

Aufruf: python3 -B native/Tools/godot_holen.py <neuer Zielordner> [--vorlagen]

Gibt am Ende GODOT=<ausführbare Datei> aus, unter Windows die Konsolenfassung. Mit --vorlagen kommen die
Exportvorlagen in den Godot-Datenordner des Benutzers (export_templates/<Version>.stable.mono). Genutzt von der
Prüfpipeline (.github/workflows/pruefung.yml) und für die Werkzeugkette in einer frischen Umgebung. Nur Linux x86_64
und Windows x64. Nur die Standardbibliothek.
"""  # ↳ Ergänzt den aktuellen Ausdruck um """
import argparse  # ↳ Bindet argparse ein.
import hashlib  # ↳ Bindet hashlib ein.
import os  # ↳ Bindet os ein.
import platform  # ↳ Bindet platform ein.
import re  # ↳ Bindet re ein.
import shutil  # ↳ Bindet shutil ein.
import stat  # ↳ Bindet stat ein.
import sys  # ↳ Bindet sys ein.
import urllib.request  # ↳ Bindet urllib.request ein.
import zipfile  # ↳ Bindet zipfile ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.

ROOT = Path(__file__).resolve().parents[2]  # ↳ Setzt ROOT auf Path(__file__).resolve().parents[2…
AGENT = {'User-Agent': 'Bloom-Prosper-Werkzeugkette'}  # ↳ Setzt AGENT auf {'User-Agent':…


def download(url, target):  # ↳ Definiert die Funktion download
    with urllib.request.urlopen(urllib.request.Request(url, headers=AGENT), timeout=600) as response, \
            open(target, 'wb') as out:  # ↳ Ruft open auf.
        shutil.copyfileobj(response, out, 1 << 20)  # ↳ Ruft shutil.copyfileobj auf.


def sha512(path):  # ↳ Definiert die Funktion sha512
    digest = hashlib.sha512()  # ↳ Setzt digest auf hashlib.sha512()
    with open(path, 'rb') as stream:  # ↳ Begrenzt die Lebensdauer von open(path, 'rb') as stream
        for block in iter(lambda: stream.read(1 << 20), b''):  # ↳ Steuert die Schleife mit block in iter(lambda: stream.read(1 << 20), b'')
            digest.update(block)  # ↳ Ruft digest.update auf.
    return digest.hexdigest()  # ↳ Liefert digest.hexdigest()


def main():  # ↳ Definiert die Funktion main
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)  # ↳ Setzt parser auf argparse.ArgumentParser(descriptio…
    parser.add_argument('ziel', type=Path, help='neuer, leerer Ordner für Downloads und Engine')  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--vorlagen', action='store_true', help='auch die Exportvorlagen einrichten')  # ↳ Ruft parser.add_argument auf.
    args = parser.parse_args()  # ↳ Setzt args auf parser.parse_args()
    project = (ROOT / 'native/Tal/BloomAndProsper.csproj').read_text(encoding='utf-8')  # ↳ Setzt project auf (ROOT /…
    sdk = re.search(r'Godot\.NET\.Sdk/(\d+\.\d+(?:\.\d+)?)', project)[1]  # ↳ Setzt sdk auf re.search(r'Godot\.NET\.Sdk/(\d+\.…
    version = sdk[:-2] if sdk.endswith('.0') else sdk  # 4.8.0 heißt bei den Releases 4.8-stable  # ↳ Setzt version auf sdk[:-2] if sdk.endswith('.0')…
    windows = sys.platform == 'win32'  # ↳ Setzt windows auf sys.platform == 'win32'
    if platform.machine().lower() not in ('x86_64', 'amd64'):  # ↳ Prüft die Bedingung platform.machine().lower() not in ('x86_64'…
        sys.exit('Nur x86_64 wird unterstützt')  # ↳ Ruft sys.exit auf.
    editor = f'Godot_v{version}-stable_mono_' + ('win64.zip' if windows else 'linux_x86_64.zip')  # ↳ Setzt editor auf f'Godot_v{version}-stable_mono_'…
    names = [editor] + ([f'Godot_v{version}-stable_mono_export_templates.tpz'] if args.vorlagen else [])  # ↳ Setzt names auf [editor] +…
    target = args.ziel.resolve()  # ↳ Setzt target auf args.ziel.resolve()
    target.mkdir(parents=True, exist_ok=False)  # ↳ Ruft target.mkdir auf.
    base = f'https://github.com/godotengine/godot/releases/download/{version}-stable'  # ↳ Setzt base auf f'https://github.com/godotengine/g…
    download(f'{base}/SHA512-SUMS.txt', target / 'SHA512-SUMS.txt')  # ↳ Ruft download auf.
    sums = {}  # ↳ Setzt sums auf {}
    for line in (target / 'SHA512-SUMS.txt').read_text(encoding='utf-8').splitlines():  # ↳ Steuert die Schleife mit line in (target /…
        if line.strip():  # ↳ Prüft die Bedingung line.strip()
            digest, name = line.split(maxsplit=1)  # ↳ Ergänzt main um digest, name =…
            sums[name.strip().lstrip('*')] = digest.lower()  # ↳ Setzt sums[name.strip().lstrip('*')] auf digest.lower()
    for name in names:  # ↳ Steuert die Schleife mit name in names
        if name not in sums:  # ↳ Prüft die Bedingung name not in sums
            sys.exit(f'Keine Prüfsumme für {name} in SHA512-SUMS.txt')  # ↳ Ruft sys.exit auf.
        download(f'{base}/{name}', target / name)  # ↳ Ruft download auf.
        if sha512(target / name) != sums[name]:  # ↳ Prüft die Bedingung sha512(target / name) != sums[name]
            sys.exit(f'Prüfsumme stimmt nicht: {name}')  # ↳ Ruft sys.exit auf.
        print('SHA512 geprüft:', name)  # ↳ Gibt 'SHA512 geprüft:', name aus.
    engine_dir = target / 'engine'  # ↳ Setzt engine_dir auf target / 'engine'
    with zipfile.ZipFile(target / editor) as archive:  # ↳ Begrenzt die Lebensdauer von zipfile.ZipFile(target / editor) as archive
        archive.extractall(engine_dir)  # ↳ Ruft archive.extractall auf.
    if windows:  # ↳ Prüft die Bedingung windows
        engine = next(engine_dir.rglob('*_console.exe'))  # ↳ Setzt engine auf next(engine_dir.rglob('*_console.e…
    else:  # ↳ Verarbeitet den übrigen Fall.
        engine = next(p for p in engine_dir.rglob(f'Godot_v{version}-stable_mono_linux.x86_64') if p.is_file())  # ↳ Setzt engine auf next(p for p in…
        engine.chmod(engine.stat().st_mode | stat.S_IXUSR | stat.S_IXGRP | stat.S_IXOTH)  # ↳ Ruft engine.chmod auf.
    if args.vorlagen:  # ↳ Prüft die Bedingung args.vorlagen
        data = Path(os.environ['APPDATA']) / 'Godot' if windows else \
            Path(os.environ.get('XDG_DATA_HOME', Path.home() / '.local/share')) / 'godot'  # ↳ Ruft Path auf.
        templates = data / 'export_templates' / f'{version}.stable.mono'  # ↳ Setzt templates auf data / 'export_templates' /…
        templates.mkdir(parents=True, exist_ok=True)  # ↳ Ruft templates.mkdir auf.
        with zipfile.ZipFile(target / names[1]) as archive:  # ↳ Begrenzt die Lebensdauer von zipfile.ZipFile(target / names[1]) as archive
            for member in archive.infolist():  # ↳ Steuert die Schleife mit member in archive.infolist()
                if member.filename.startswith('templates/') and not member.is_dir():  # ↳ Prüft die Bedingung member.filename.startswith('templates/') and…
                    out = templates / member.filename[len('templates/'):]  # ↳ Setzt out auf templates /…
                    out.parent.mkdir(parents=True, exist_ok=True)  # ↳ Ruft out.parent.mkdir auf.
                    with archive.open(member) as source, open(out, 'wb') as sink:  # ↳ Begrenzt die Lebensdauer von archive.open(member) as source, open(out, 'wb')…
                        shutil.copyfileobj(source, sink)  # ↳ Ruft shutil.copyfileobj auf.
        print('Exportvorlagen:', templates)  # ↳ Gibt 'Exportvorlagen:', templates aus.
    print(f'GODOT={engine}')  # ↳ Gibt f'GODOT={engine}' aus.
    return 0  # ↳ Liefert 0


if __name__ == '__main__':  # ↳ Prüft die Bedingung __name__ == '__main__'
    sys.exit(main())  # ↳ Ruft sys.exit auf.
