"""Nur für historische SHA-1-Quellpakete von hofgarten. Aktuelle Git-Wiederaufnahme siehe BESTANDSSCHUTZ.md."""
import argparse
import hashlib
from pathlib import Path
import re
import subprocess
import tempfile
import zipfile

BUNDLE = "Bloom-Prosper-Historie.bundle"
BRANCH = "refs/heads/hofgarten"
BASE = "34f4351c4a3ae553ccc0dbe45a62c33429d0c3b8"

def require(ok, message):
    if not ok:
        raise ValueError(message)

def version_tuple(ref):
    require(re.fullmatch(r"refs/tags/release-[0-9]+(?:[.][0-9]+){3}",ref),"Ungültige Freigabekennung")
    return tuple(map(int,ref.split("-")[-1].split(".")))

def check_refs(refs, version):
    required="refs/tags/release-"+version
    releases=[k for k in refs if k.startswith("refs/tags/release-")]
    require(required in releases and version_tuple(required)==max(map(version_tuple,releases)),
            "Paket entspricht nicht der angeforderten jüngsten Freigabe")
    require(refs.get(BRANCH)==refs[required]==refs.get("HEAD"),"Hauptlinie, HEAD und Freigabe weichen ab")
    require(refs.get("refs/tags/windows-0.2.0")==BASE,"Windows-Referenz fehlt")
    return releases

def check_files(archive, paths):
    names=archive.namelist()
    require(len(names)==len(set(names)),"Doppelte ZIP-Einträge")
    require(set(names)==set(paths)|{"START-HIER.txt",BUNDLE},"ZIP und Git haben unterschiedliche Dateilisten")
    for name,oid in paths.items():
        data=archive.read(name)
        header=("blob "+str(len(data))+"\0").encode()
        require(hashlib.sha1(header+data).hexdigest()==oid,"Abweichende Datei "+name)

def restore(package,version,destination=None,sha256=None):
    if destination:
        destination=destination.resolve()
        require(not destination.exists() and destination.parent.is_dir(),"Leeres neues Ziel neben der bisherigen Arbeit angeben")
    digest=hashlib.sha256(package.read_bytes()).hexdigest()
    if sha256:
        require(digest==sha256.lower(),"Abweichende SHA-256 des Quellpakets")
    with tempfile.TemporaryDirectory(dir=destination.parent if destination else None) as folder,zipfile.ZipFile(package) as arc:
        base=Path(folder)
        bundle=base/BUNDLE
        require(arc.testzip() is None,"CRC-Fehler")
        bundle.write_bytes(arc.read(BUNDLE))
        work=base/"Kopie"
        def git(*args):
            return subprocess.check_output(["git","-C",str(work),*args],stderr=subprocess.PIPE)
        subprocess.run(["git","init","-q","--initial-branch=aufbau",str(work)],check=True)
        git("config","core.autocrlf","false")
        git("bundle","verify",str(bundle))
        refs={k:v for v,k in (row.split() for row in git("bundle","list-heads",str(bundle)).decode().splitlines())}
        releases=check_refs(refs,version)
        git("fetch","--atomic","--no-tags",str(bundle),"refs/*:refs/*")
        installed={k:v for v,k in (row.split() for row in git("for-each-ref","--format=%(objectname) %(refname)").decode().splitlines())}
        require(installed=={k:v for k,v in refs.items() if k!="HEAD"},"Verlust von Git-Referenzen")
        git("fsck","--strict","--full")
        for ref in [BASE,*releases]:
            git("merge-base","--is-ancestor",ref,BRANCH)
        paths={}
        for entry in git("ls-tree","-rz",BRANCH).split(b"\0"):
            if not entry:continue
            meta,path=entry.split(b"\t",1)
            mode,kind,oid=meta.decode().split()
            require(kind=="blob" and mode in {"100644","100755"},"Dateityp gesondert prüfen")
            paths["Bloom-Prosper/"+path.decode()]=oid
        check_files(arc,paths)
        git("switch","hofgarten")
        require(git("status","--porcelain")==b"","Abweichungen beim Auschecken")
        if destination:
            work.rename(destination)
        print(f"OK Wiederaufnahme · {version} · {refs[BRANCH]} · {len(paths)} Dateien · {len(installed)} Refs · {digest}")

if __name__=="__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("zip",type=Path)
    parser.add_argument("--version",required=True)
    parser.add_argument("--ziel",type=Path)
    parser.add_argument("--sha256")
    args=parser.parse_args()
    restore(args.zip,args.version,args.ziel,args.sha256)
