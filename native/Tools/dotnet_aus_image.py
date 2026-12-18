"""Holt ein .NET-SDK aus dem offiziellen Image mcr.microsoft.com/dotnet/sdk:<tag> (linux/amd64), wenn weder die
Paketquellen noch der Downloadserver von Microsoft erreichbar sind (so in der Claude-Cloud für .NET 11). Prüft jede
Schicht gegen ihren SHA-256-Digest aus dem Manifest und entpackt nur usr/share/dotnet nach <ziel>.
Aufruf: python3 -I native/Tools/dotnet_aus_image.py 11.0 /home/user/tools/dotnet11
Danach: export DOTNET_ROOT=<ziel> PATH=<ziel>:$PATH"""
import hashlib, io, json, sys, tarfile, urllib.request
tag, ziel = sys.argv[1], sys.argv[2]
REG = 'https://mcr.microsoft.com/v2/dotnet/sdk'
def hole(url, accept=None):
    req = urllib.request.Request(url, headers={'Accept': accept} if accept else {})
    with urllib.request.urlopen(req) as r: return r.read()
index = json.loads(hole(f'{REG}/manifests/{tag}', 'application/vnd.docker.distribution.manifest.list.v2+json, application/vnd.oci.image.index.v1+json'))
digest = next(m['digest'] for m in index['manifests'] if (m['platform']['os'], m['platform']['architecture']) == ('linux', 'amd64'))
manifest = json.loads(hole(f'{REG}/manifests/{digest}', 'application/vnd.docker.distribution.manifest.v2+json, application/vnd.oci.image.manifest.v1+json'))
print('Image', tag, digest)
for layer in manifest['layers']:
    blob = hole(f"{REG}/blobs/{layer['digest']}")
    assert 'sha256:' + hashlib.sha256(blob).hexdigest() == layer['digest'], 'Prüfsumme falsch: ' + layer['digest']
    with tarfile.open(fileobj=io.BytesIO(blob)) as tar:
        teile = [m for m in tar.getmembers() if m.name.startswith('usr/share/dotnet/') and not m.name.split('/')[-1].startswith('.wh.')]
        for m in teile: m.name = m.name[len('usr/share/dotnet/'):]
        tar.extractall(ziel, members=teile, filter='data')
    print('Schicht', layer['digest'][:19], len(blob), 'Bytes geprüft,', len(teile), 'Einträge')
