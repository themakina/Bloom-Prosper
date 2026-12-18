"""Build the isolated market preview from committed game sources. Python 3.10+."""

import argparse
import hashlib
import io
import json
import os
import re
from pathlib import Path
import shutil
import subprocess
import tarfile
import tempfile
import urllib.request

SOURCE = Path(__file__).resolve().parent
PROJECT = SOURCE.parent
THREE_URL = 'https://registry.npmjs.org/three/-/three-0.187.0.tgz'
THREE_SHA = 'ff540832ded0cfe919764d24a3d88f3e2a05f23303f876423e4f893841e90728'


def tracked(path, target):
    """Exclude build outputs, user saves and unrelated local content."""
    names = subprocess.check_output(
        ['git', 'ls-files', '-z', '--', path], cwd=PROJECT
    ).decode().split(chr(0))
    for name in filter(None, names):
        dest = target / name
        dest.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(PROJECT / name, dest)


def three(dist, archive):
    if archive:
        data = archive.read_bytes()
    else:
        with urllib.request.urlopen(THREE_URL, timeout=60) as response:
            data = response.read(10_000_000)
    if hashlib.sha256(data).hexdigest() != THREE_SHA:
        raise ValueError('Three.js · Die Prüfsumme stimmt nicht.')
    with tarfile.open(fileobj=io.BytesIO(data), mode='r:gz') as package:
        for name in ['build/three.module.js', 'build/three.core.js', 'LICENSE']:
            dest = 'Three-LICENSE.txt' if name == 'LICENSE' else Path(name).name
            with package.extractfile('package/' + name) as f:
                (dist / dest).write_bytes(f.read())


def edit_once(file, old, new):
    text = file.read_text(encoding='utf-8')
    if text.count(old) != 1:
        raise ValueError(f'Abgleich mit dem Hauptprojekt erforderlich · {file.name} · {old}')
    file.write_text(text.replace(old, new), encoding='utf-8')


def browser_platform(core):
    """Patch the private staging copy only. Never change the native save contract."""
    shutil.copyfile(SOURCE/'export/WebText.cs', core/'WebText.cs')
    edit_once(core/'Tal.Core.csproj', '<PropertyGroup>',
              '<PropertyGroup><AllowUnsafeBlocks>true</AllowUnsafeBlocks>')
    edit_once(core/'BloomContent.cs', 's.Normalize(NormalizationForm.FormKC)', 'WebText.Nfkc(s)')
    store = core/'ValleyStore.cs'
    # Brotli is unavailable on browser-wasm (still so in .NET 11). Leave checksum, bounds,
    # world validation and active routes intact. Never accept native slots.
    edit_once(store, 'Magic => "BPTAL02', 'Magic => "BPLIV23')
    edit_once(store, 'BrotliEncoder.GetMaxCompressedLength(MaxRaw)', 'MaxRaw')
    edit_once(store, 'BrotliEncoder.GetMaxCompressedLength(raw.Length)', 'raw.Length')
    edit_once(store, 'Require(BrotliEncoder.TryCompress(raw, buffer.AsSpan(Header), out int n, 3, 22), "Komprimierung");',
              'raw.CopyTo(buffer, Header); int n = raw.Length;')
    edit_once(store, 'bool legacy = file.AsSpan().StartsWith(LegacyMagic);', 'bool legacy = false;')
    edit_once(store, '''using var decoder = new BrotliDecoder();
            var result = decoder.Decompress(file.AsSpan(Header, end - Header), raw, out int used, out int written);
            Require(result == OperationStatus.Done && used == end - Header && written == size, "Komprimierung");''',
              '''Require(end - Header == size, "Länge");
            file.AsSpan(Header, size).CopyTo(raw);''')


def build(root, args):
    dist = root/'dist'
    engine = root/'engine'
    tal = engine/'native/Tal'
    for name in ['Directory.Build.props', 'Core', 'TalCore', 'Tal']:
        tracked('native/' + name, engine)
    shutil.copytree(SOURCE/'web', dist)
    # The page shows the game version of the same source state.
    version = re.search(r'^config/version="([^"]+)"$', (tal/'project.godot').read_text(encoding='utf-8'), re.M)[1]
    page = dist/'index.html'
    page.write_text(page.read_text(encoding='utf-8').replace('@VERSION@', version), encoding='utf-8')
    shutil.copytree(SOURCE/'app', root/'app', ignore=shutil.ignore_patterns('obj','bin'))
    for filename in ['Fraunces.woff','Fraunces-Lizenz.txt','Nunito.woff','Nunito-Lizenz.txt']:
        shutil.copyfile(PROJECT/'assets'/filename, dist/filename)
    three(dist, args.three)
    shutil.copyfile(SOURCE/'export/PreviewModel.cs', tal/'PreviewModel.cs')
    shutil.copyfile(tal/'Main.tscn', tal/'Preview.tscn')
    edit_once(tal/'Preview.tscn','res://Main.cs','res://PreviewModel.cs')
    env = dict(os.environ, LIVEOUT=str(dist), W=str(dist), DOTNET_PROCESSOR_COUNT='1',
               UseSharedCompilation='false', DOTNET_CLI_TELEMETRY_OPTOUT='1')
    def run(*cmd, cwd=root):
        subprocess.run(cmd, check=True, env=env, cwd=cwd)
    run('dotnet','build','-m:1','-v:q', cwd=tal)
    # Model export loads the same compressed textures as the native project.
    run(args.godot,'--headless','--path',str(tal),'--import',cwd=tal)
    run(args.godot,'--headless','--path',str(tal),'res://Preview.tscn','--quit-after','12', cwd=tal)
    for name in ['world.bin','models.json']:
        if (dist/name).stat().st_size==0:
            raise ValueError(name)
    browser_platform(engine/'native/TalCore')
    run('dotnet','publish','app/Live.csproj','-m:1','-c','Release','-o','published')
    shutil.copytree(root/'published/wwwroot/_framework', dist/'_framework')
    packages = Path(subprocess.check_output(
        ['dotnet','nuget','locals','global-packages','--list'],cwd=root,env=env
    ).decode().strip().split(': ',1)[1])
    # Since .NET 9 the framework file names carry a fingerprint instead of the
    # version, so take the runtime pack version from the restore result.
    if len(list((dist/'_framework').glob('dotnet.runtime.*.js')))!=1:
        raise ValueError('Unerwartete .NET-Laufzeit')
    assets=json.loads((root/'app/obj/project.assets.json').read_text(encoding='utf-8'))
    packs=[d['version'].strip('[]').split(',')[0].strip()
           for f in assets['project']['frameworks'].values() for d in f.get('downloadDependencies',[])
           if d['name'].lower()=='microsoft.netcore.app.runtime.mono.browser-wasm']
    if len(packs)!=1:
        raise ValueError('Unerwartete .NET-Laufzeit')
    mono=packages/'microsoft.netcore.app.runtime.mono.browser-wasm'/packs[0]
    shutil.copyfile(mono/'LICENSE.TXT', dist/'dotnet-LICENSE.txt')
    shutil.copyfile(mono/'THIRD-PARTY-NOTICES.TXT', dist/'dotnet-NOTICES.txt')
    (root/'package.json').write_text('{"type":"module"}')
    for test in sorted((SOURCE/'tests').glob('*.mjs')):
        shutil.copyfile(test, root/test.name)
        run('node',test.name)
    shutil.copytree(dist,args.output)


if __name__ == '__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--godot', type=Path, required=True)
    parser.add_argument('--three', type=Path, help='Lokales npm-Archiv three-<Version>.tgz zu THREE_URL')
    parser.add_argument('--output', type=Path, required=True)
    args=parser.parse_args()
    args.godot=args.godot.resolve(strict=True)
    if args.output.exists():
        parser.error('Neues Zielverzeichnis angeben.')
    with tempfile.TemporaryDirectory() as work:
        build(Path(work),args)
    print('OK ·',args.output)
