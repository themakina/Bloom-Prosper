"""Build the isolated market preview from committed game sources. Python 3.10+."""  # ↳ Ergänzt den aktuellen Ausdruck um """Build the isolated market…

import argparse  # ↳ Bindet argparse ein.
import hashlib  # ↳ Bindet hashlib ein.
import io  # ↳ Bindet io ein.
import json  # ↳ Bindet json ein.
import os  # ↳ Bindet os ein.
import re  # ↳ Bindet re ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
import shutil  # ↳ Bindet shutil ein.
import subprocess  # ↳ Bindet subprocess ein.
import tarfile  # ↳ Bindet tarfile ein.
import tempfile  # ↳ Bindet tempfile ein.
import urllib.request  # ↳ Bindet urllib.request ein.

SOURCE = Path(__file__).resolve().parent  # ↳ Setzt SOURCE auf Path(__file__).resolve().parent
PROJECT = SOURCE.parent  # ↳ Setzt PROJECT auf SOURCE.parent
THREE_URL = 'https://registry.npmjs.org/three/-/three-0.187.0.tgz'  # ↳ Setzt THREE_URL auf 'https://registry.npmjs.org/three/…
THREE_SHA = 'ff540832ded0cfe919764d24a3d88f3e2a05f23303f876423e4f893841e90728'  # ↳ Setzt THREE_SHA auf 'ff540832ded0cfe919764d24a3d88f3e2…


def tracked(path, target):  # ↳ Definiert die Funktion tracked
    """Exclude build outputs, user saves and unrelated local content."""  # ↳ Ergänzt tracked um """Exclude build outputs, user…
    names = subprocess.check_output(  # ↳ Setzt names auf subprocess.check_output(
        ['git', 'ls-files', '-z', '--', path], cwd=PROJECT  # ↳ Ergänzt tracked um ['git', 'ls-files', '-z', '--'…
    ).decode().split(chr(0))  # ↳ Ergänzt tracked um ).decode().split(chr(0))
    for name in filter(None, names):  # ↳ Steuert die Schleife mit name in filter(None, names)
        dest = target / name  # ↳ Setzt dest auf target / name
        dest.parent.mkdir(parents=True, exist_ok=True)  # ↳ Ruft dest.parent.mkdir auf.
        shutil.copyfile(PROJECT / name, dest)  # ↳ Ruft shutil.copyfile auf.


def three(dist, archive):  # ↳ Definiert die Funktion three
    if archive:  # ↳ Prüft die Bedingung archive
        data = archive.read_bytes()  # ↳ Setzt data auf archive.read_bytes()
    else:  # ↳ Verarbeitet den übrigen Fall.
        with urllib.request.urlopen(THREE_URL, timeout=60) as response:  # ↳ Begrenzt die Lebensdauer von urllib.request.urlopen(THREE_URL, timeout=60)…
            data = response.read(10_000_000)  # ↳ Setzt data auf response.read(10_000_000)
    if hashlib.sha256(data).hexdigest() != THREE_SHA:  # ↳ Prüft die Bedingung hashlib.sha256(data).hexdigest() != THREE_SHA
        raise ValueError('Three.js · Die Prüfsumme stimmt nicht.')  # ↳ Bricht mit ValueError('Three.js · Die Prüfsumme stimmt… ab.
    with tarfile.open(fileobj=io.BytesIO(data), mode='r:gz') as package:  # ↳ Begrenzt die Lebensdauer von tarfile.open(fileobj=io.BytesIO(data)…
        for name in ['build/three.module.js', 'build/three.core.js', 'LICENSE']:  # ↳ Steuert die Schleife mit name in ['build/three.module.js'…
            dest = 'Three-LICENSE.txt' if name == 'LICENSE' else Path(name).name  # ↳ Setzt dest auf 'Three-LICENSE.txt' if name ==…
            with package.extractfile('package/' + name) as f:  # ↳ Begrenzt die Lebensdauer von package.extractfile('package/' + name) as f
                (dist / dest).write_bytes(f.read())  # ↳ Ergänzt three um (dist / dest).write_bytes(f.read())


def edit_once(file, old, new):  # ↳ Definiert die Funktion edit_once
    text = file.read_text(encoding='utf-8')  # ↳ Setzt text auf file.read_text(encoding='utf-8')
    between = r'(?:  // \u21b3 [^\r\n]*)?\n'  # ↳ Erlaubt an einem Zeilenwechsel nur einen optionalen deutschen Randkommentar.
    pattern = between.join(re.escape(line) for line in old.split('\n'))  # ↳ Verlangt den ursprünglichen Code samt Reihenfolge und Einrückung.
    changed, hits = re.subn(pattern, lambda _: new, text)  # ↳ Ersetzt den vollständigen Abschnitt in der privaten Vorschaukopie.
    if hits != 1:  # ↳ Bricht bei fehlender oder mehrfach vorhandener Vorlage vor dem Schreiben ab.
        raise ValueError(f'Abgleich mit dem Hauptprojekt erforderlich · {file.name} · {old}')  # ↳ Nennt die zu prüfende Textstelle.
    file.write_text(changed, encoding='utf-8')  # ↳ Schreibt ausschließlich die geprüfte Fassung.


def browser_platform(core):  # ↳ Definiert die Funktion browser_platform
    """Patch the private staging copy only. Never change the native save contract."""  # ↳ Ergänzt browser_platform um """Patch the private staging copy…
    shutil.copyfile(SOURCE/'export/WebText.cs', core/'WebText.cs')  # ↳ Ruft shutil.copyfile auf.
    edit_once(core/'Tal.Core.csproj', '<PropertyGroup>',  # ↳ Ruft edit_once auf.
              '<PropertyGroup><AllowUnsafeBlocks>true</AllowUnsafeBlocks>')  # ↳ Ergänzt browser_platform um '<PropertyGroup><AllowUnsafeBlocks>t…
    edit_once(core/'BloomContent.cs', 's.Normalize(NormalizationForm.FormKC)', 'WebText.Nfkc(s)')  # ↳ Ruft edit_once auf.
    store = core/'ValleyStore.cs'  # ↳ Setzt store auf core/'ValleyStore.cs'
    # Brotli is unavailable on browser-wasm (still so in .NET 11). Leave checksum, bounds,
    # world validation and active routes intact. Never accept native slots.
    edit_once(store, 'Magic => "BPTAL02', 'Magic => "BPLIV23')  # ↳ Ruft edit_once auf.
    edit_once(store, 'BrotliEncoder.GetMaxCompressedLength(MaxRaw)', 'MaxRaw')  # ↳ Ruft edit_once auf.
    edit_once(store, 'BrotliEncoder.GetMaxCompressedLength(raw.Length)', 'raw.Length')  # ↳ Ruft edit_once auf.
    edit_once(store, 'Require(BrotliEncoder.TryCompress(raw, buffer.AsSpan(Header), out int n, 3, 22), "Komprimierung");',  # ↳ Ruft edit_once auf.
              'raw.CopyTo(buffer, Header); int n = raw.Length;')  # ↳ Ergänzt browser_platform um 'raw.CopyTo(buffer, Header); int n…
    edit_once(store, 'bool legacy = file.AsSpan().StartsWith(LegacyMagic);', 'bool legacy = false;')  # ↳ Ruft edit_once auf.
    edit_once(store, '''using var decoder = new BrotliDecoder();
            var result = decoder.Decompress(file.AsSpan(Header, end - Header), raw, out int used, out int written);
            Require(result == OperationStatus.Done && used == end - Header && written == size, "Komprimierung");''',  # ↳ Ruft Require auf.
              '''Require(end - Header == size, "Länge");
            file.AsSpan(Header, size).CopyTo(raw);''')  # ↳ Ruft file.AsSpan auf.


def build(root, args):  # ↳ Definiert die Funktion build
    dist = root/'dist'  # ↳ Setzt dist auf root/'dist'
    engine = root/'engine'  # ↳ Setzt engine auf root/'engine'
    tal = engine/'native/Tal'  # ↳ Setzt tal auf engine/'native/Tal'
    for name in ['Directory.Build.props', 'Core', 'TalCore', 'Tal']:  # ↳ Steuert die Schleife mit name in ['Directory.Build.props', 'Core'…
        tracked('native/' + name, engine)  # ↳ Ruft tracked auf.
    shutil.copytree(SOURCE/'web', dist)  # ↳ Ruft shutil.copytree auf.
    # The page shows the game version of the same source state.
    version = re.search(r'^config/version="([^"]+)"$', (tal/'project.godot').read_text(encoding='utf-8'), re.M)[1]  # ↳ Setzt version auf re.search(r'^config/version="([^"]…
    page = dist/'index.html'  # ↳ Setzt page auf dist/'index.html'
    page.write_text(page.read_text(encoding='utf-8').replace('@VERSION@', version), encoding='utf-8')  # ↳ Ruft page.write_text auf.
    shutil.copytree(SOURCE/'app', root/'app', ignore=shutil.ignore_patterns('obj','bin'))  # ↳ Ruft shutil.copytree auf.
    for font in ['Fraunces', 'Nunito']:  # ↳ Die WOFF-Dateien liegen direkt neben dem Stylesheet der aktiven Vorschau.
        if not (dist/f'{font}.woff').read_bytes().startswith(b'wOFF'):  # ↳ Verlangt für jede verwendete Schrift eine gültige WOFF-Kennung.
            raise ValueError(f'Ungültige Webschrift · {font}')  # ↳ Zeigt die betroffene Schrift beim Erstellen an.
        license_name = f'{font}-Lizenz.txt'  # ↳ Behält die bereits verlinkten Namen der Lizenztexte bei.
        shutil.copyfile(PROJECT/'native'/'Licenses'/license_name, dist/license_name)  # ↳ Verwendet dieselbe Lizenzquelle wie der Windows-Export.
    three(dist, args.three)  # ↳ Ruft three auf.
    shutil.copyfile(SOURCE/'export/PreviewModel.cs', tal/'PreviewModel.cs')  # ↳ Ruft shutil.copyfile auf.
    shutil.copyfile(tal/'Main.tscn', tal/'Preview.tscn')  # ↳ Ruft shutil.copyfile auf.
    edit_once(tal/'Preview.tscn','res://Main.cs','res://PreviewModel.cs')  # ↳ Ruft edit_once auf.
    env = dict(os.environ, LIVEOUT=str(dist), W=str(dist), DOTNET_PROCESSOR_COUNT='1',  # ↳ Setzt env auf dict(os.environ…
               UseSharedCompilation='false', DOTNET_CLI_TELEMETRY_OPTOUT='1')  # ↳ Setzt UseSharedCompilation auf 'false'…
    def run(*cmd, cwd=root):  # ↳ Definiert die Funktion run
        subprocess.run(cmd, check=True, env=env, cwd=cwd)  # ↳ Ruft subprocess.run auf.
    run('dotnet','build','-m:1','-v:q', cwd=tal)  # ↳ Ruft run auf.
    # Model export loads the same compressed textures as the native project.
    run(args.godot,'--headless','--path',str(tal),'--import',cwd=tal)  # ↳ Ruft run auf.
    run(args.godot,'--headless','--path',str(tal),'res://Preview.tscn','--quit-after','12', cwd=tal)  # ↳ Ruft run auf.
    for name in ['world.bin','models.json']:  # ↳ Steuert die Schleife mit name in ['world.bin','models.json']
        if (dist/name).stat().st_size==0:  # ↳ Prüft die Bedingung (dist/name).stat().st_size==0
            raise ValueError(name)  # ↳ Bricht mit ValueError(name) ab.
    browser_platform(engine/'native/TalCore')  # ↳ Ruft browser_platform auf.
    run('dotnet','publish','app/Live.csproj','-m:1','-c','Release','-o','published')  # ↳ Ruft run auf.
    shutil.copytree(root/'published/wwwroot/_framework', dist/'_framework')  # ↳ Ruft shutil.copytree auf.
    packages = Path(subprocess.check_output(  # ↳ Setzt packages auf Path(subprocess.check_output(
        ['dotnet','nuget','locals','global-packages','--list'],cwd=root,env=env  # ↳ Ergänzt run um ['dotnet','nuget','locals','global-p…
    ).decode().strip().split(': ',1)[1])  # ↳ Ergänzt run um ).decode().strip().split(': ',1)[1])
    # Since .NET 9 the framework file names carry a fingerprint instead of the
    # version, so take the runtime pack version from the restore result.
    if len(list((dist/'_framework').glob('dotnet.runtime.*.js')))!=1:  # ↳ Prüft die Bedingung len(list((dist/'_framework').glob('dotnet.runtim…
        raise ValueError('Unerwartete .NET-Laufzeit')  # ↳ Bricht mit ValueError('Unerwartete .NET-Laufzeit') ab.
    assets=json.loads((root/'app/obj/project.assets.json').read_text(encoding='utf-8'))  # ↳ Setzt assets auf json.loads((root/'app/obj/project.…
    packs=[d['version'].strip('[]').split(',')[0].strip()  # ↳ Setzt packs auf [d['version'].strip('[]').split('…
           for f in assets['project']['frameworks'].values() for d in f.get('downloadDependencies',[])  # ↳ Steuert die Schleife mit f in assets['project']['frameworks'].values()…
           if d['name'].lower()=='microsoft.netcore.app.runtime.mono.browser-wasm']  # ↳ Prüft die Bedingung d['name'].lower()=='microsoft.netcore.app.runtim…
    if len(packs)!=1:  # ↳ Prüft die Bedingung len(packs)!=1
        raise ValueError('Unerwartete .NET-Laufzeit')  # ↳ Bricht mit ValueError('Unerwartete .NET-Laufzeit') ab.
    mono=packages/'microsoft.netcore.app.runtime.mono.browser-wasm'/packs[0]  # ↳ Setzt mono auf packages/'microsoft.netcore.app.ru…
    shutil.copyfile(mono/'LICENSE.TXT', dist/'dotnet-LICENSE.txt')  # ↳ Ruft shutil.copyfile auf.
    shutil.copyfile(mono/'THIRD-PARTY-NOTICES.TXT', dist/'dotnet-NOTICES.txt')  # ↳ Ruft shutil.copyfile auf.
    (root/'package.json').write_text('{"type":"module"}')  # ↳ Ergänzt run um (root/'package.json').write_text('{"…
    for test in sorted((SOURCE/'tests').glob('*.mjs')):  # ↳ Steuert die Schleife mit test in sorted((SOURCE/'tests').glob('*.mjs'))
        shutil.copyfile(test, root/test.name)  # ↳ Ruft shutil.copyfile auf.
        run('node',test.name)  # ↳ Ruft run auf.
    shutil.copytree(dist,args.output)  # ↳ Ruft shutil.copytree auf.


if __name__ == '__main__':  # ↳ Prüft die Bedingung __name__ == '__main__'
    parser=argparse.ArgumentParser(description=__doc__)  # ↳ Setzt parser auf argparse.ArgumentParser(descriptio…
    parser.add_argument('--godot', type=Path, required=True)  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--three', type=Path, help='Lokales npm-Archiv three-<Version>.tgz zu THREE_URL')  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--output', type=Path, required=True)  # ↳ Ruft parser.add_argument auf.
    args=parser.parse_args()  # ↳ Setzt args auf parser.parse_args()
    args.godot=args.godot.resolve(strict=True)  # ↳ Setzt args.godot auf args.godot.resolve(strict=True)
    if args.output.exists():  # ↳ Prüft die Bedingung args.output.exists()
        parser.error('Neues Zielverzeichnis angeben.')  # ↳ Ruft parser.error auf.
    with tempfile.TemporaryDirectory() as work:  # ↳ Begrenzt die Lebensdauer von tempfile.TemporaryDirectory() as work
        build(Path(work),args)  # ↳ Ruft build auf.
    print('OK ·',args.output)  # ↳ Gibt 'OK ·',args.output aus.
