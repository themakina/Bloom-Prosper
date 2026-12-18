"""Nur für historische SHA-1-Quellpakete von hofgarten. Aktuelle Git-Wiederaufnahme siehe BESTANDSSCHUTZ.md."""  # ↳ Ergänzt den aktuellen Ausdruck um """Nur für historische…
import argparse  # ↳ Bindet argparse ein.
import hashlib  # ↳ Bindet hashlib ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
import re  # ↳ Bindet re ein.
import subprocess  # ↳ Bindet subprocess ein.
import tempfile  # ↳ Bindet tempfile ein.
import zipfile  # ↳ Bindet zipfile ein.

BUNDLE = "Bloom-Prosper-Historie.bundle"  # ↳ Setzt BUNDLE auf "Bloom-Prosper-Historie.bundle"
BRANCH = "refs/heads/hofgarten"  # ↳ Setzt BRANCH auf "refs/heads/hofgarten"
BASE = "34f4351c4a3ae553ccc0dbe45a62c33429d0c3b8"  # ↳ Setzt BASE auf "34f4351c4a3ae553ccc0dbe45a62c3342…

def require(ok, message):  # ↳ Definiert die Funktion require
    if not ok:  # ↳ Prüft die Bedingung not ok
        raise ValueError(message)  # ↳ Bricht mit ValueError(message) ab.

def version_tuple(ref):  # ↳ Definiert die Funktion version_tuple
    require(re.fullmatch(r"refs/tags/release-[0-9]+(?:[.][0-9]+){3}",ref),"Ungültige Freigabekennung")  # ↳ Prüft die Voraussetzung re.fullmatch(r"refs/tags/release-[0-9]+(?:[.][0-…
    return tuple(map(int,ref.split("-")[-1].split(".")))  # ↳ Liefert tuple(map(int,ref.split("-")[-1].split(".")))

def check_refs(refs, version):  # ↳ Definiert die Funktion check_refs
    required="refs/tags/release-"+version  # ↳ Setzt required auf "refs/tags/release-"+version
    releases=[k for k in refs if k.startswith("refs/tags/release-")]  # ↳ Setzt releases auf [k for k in refs if…
    require(required in releases and version_tuple(required)==max(map(version_tuple,releases)),  # ↳ Prüft die Voraussetzung required in releases and…
            "Paket entspricht nicht der angeforderten jüngsten Freigabe")  # ↳ Ergänzt check_refs um "Paket entspricht nicht der…
    require(refs.get(BRANCH)==refs[required]==refs.get("HEAD"),"Hauptlinie, HEAD und Freigabe weichen ab")  # ↳ Prüft die Voraussetzung refs.get(BRANCH)==refs[required]==refs.get("HEAD…
    require(refs.get("refs/tags/windows-0.2.0")==BASE,"Windows-Referenz fehlt")  # ↳ Prüft die Voraussetzung refs.get("refs/tags/windows-0.2.0")==BASE,"Windo…
    return releases  # ↳ Liefert releases

def check_files(archive, paths):  # ↳ Definiert die Funktion check_files
    names=archive.namelist()  # ↳ Setzt names auf archive.namelist()
    require(len(names)==len(set(names)),"Doppelte ZIP-Einträge")  # ↳ Prüft die Voraussetzung len(names)==len(set(names)),"Doppelte…
    require(set(names)==set(paths)|{"START-HIER.txt",BUNDLE},"ZIP und Git haben unterschiedliche Dateilisten")  # ↳ Prüft die Voraussetzung set(names)==set(paths)|{"START-HIER.txt",BUNDLE}…
    for name,oid in paths.items():  # ↳ Steuert die Schleife mit name,oid in paths.items()
        data=archive.read(name)  # ↳ Setzt data auf archive.read(name)
        header=("blob "+str(len(data))+"\0").encode()  # ↳ Setzt header auf ("blob…
        require(hashlib.sha1(header+data).hexdigest()==oid,"Abweichende Datei "+name)  # ↳ Prüft die Voraussetzung hashlib.sha1(header+data).hexdigest()==oid,"Abwe…

def restore(package,version,destination=None,sha256=None):  # ↳ Definiert die Funktion restore
    if destination:  # ↳ Prüft die Bedingung destination
        destination=destination.resolve()  # ↳ Setzt destination auf destination.resolve()
        require(not destination.exists() and destination.parent.is_dir(),"Leeres neues Ziel neben der bisherigen Arbeit angeben")  # ↳ Prüft die Voraussetzung not destination.exists() and…
    digest=hashlib.sha256(package.read_bytes()).hexdigest()  # ↳ Setzt digest auf hashlib.sha256(package.read_bytes(…
    if sha256:  # ↳ Prüft die Bedingung sha256
        require(digest==sha256.lower(),"Abweichende SHA-256 des Quellpakets")  # ↳ Prüft die Voraussetzung digest==sha256.lower(),"Abweichende SHA-256 des…
    with tempfile.TemporaryDirectory(dir=destination.parent if destination else None) as folder,zipfile.ZipFile(package) as arc:  # ↳ Begrenzt die Lebensdauer von tempfile.TemporaryDirectory(dir=destination.pare…
        base=Path(folder)  # ↳ Setzt base auf Path(folder)
        bundle=base/BUNDLE  # ↳ Setzt bundle auf base/BUNDLE
        require(arc.testzip() is None,"CRC-Fehler")  # ↳ Prüft die Voraussetzung arc.testzip() is None,"CRC-Fehler")
        bundle.write_bytes(arc.read(BUNDLE))  # ↳ Ruft bundle.write_bytes auf.
        work=base/"Kopie"  # ↳ Setzt work auf base/"Kopie"
        def git(*args):  # ↳ Definiert die Funktion git
            return subprocess.check_output(["git","-C",str(work),*args],stderr=subprocess.PIPE)  # ↳ Liefert subprocess.check_output(["git","-C",str(work),*a…
        subprocess.run(["git","init","-q","--initial-branch=aufbau",str(work)],check=True)  # ↳ Ruft subprocess.run auf.
        git("config","core.autocrlf","false")  # ↳ Ruft git auf.
        git("bundle","verify",str(bundle))  # ↳ Ruft git auf.
        refs={k:v for v,k in (row.split() for row in git("bundle","list-heads",str(bundle)).decode().splitlines())}  # ↳ Setzt refs auf {k:v for v,k in (row.split() for…
        releases=check_refs(refs,version)  # ↳ Setzt releases auf check_refs(refs,version)
        git("fetch","--atomic","--no-tags",str(bundle),"refs/*:refs/*")  # ↳ Ruft git auf.
        installed={k:v for v,k in (row.split() for row in git("for-each-ref","--format=%(objectname) %(refname)").decode().splitlines())}  # ↳ Setzt installed auf {k:v for v,k in (row.split() for…
        require(installed=={k:v for k,v in refs.items() if k!="HEAD"},"Verlust von Git-Referenzen")  # ↳ Prüft die Voraussetzung installed=={k:v for k,v in refs.items() if…
        git("fsck","--strict","--full")  # ↳ Ruft git auf.
        for ref in [BASE,*releases]:  # ↳ Steuert die Schleife mit ref in [BASE,*releases]
            git("merge-base","--is-ancestor",ref,BRANCH)  # ↳ Ruft git auf.
        paths={}  # ↳ Setzt paths auf {}
        for entry in git("ls-tree","-rz",BRANCH).split(b"\0"):  # ↳ Steuert die Schleife mit entry in…
            if not entry:continue  # ↳ Prüft die Bedingung not entry:continue
            meta,path=entry.split(b"\t",1)  # ↳ Ergänzt git um meta,path=entry.split(b"\t",1)
            mode,kind,oid=meta.decode().split()  # ↳ Ergänzt git um mode,kind,oid=meta.decode().split()
            require(kind=="blob" and mode in {"100644","100755"},"Dateityp gesondert prüfen")  # ↳ Prüft die Voraussetzung kind=="blob" and mode in…
            paths["Bloom-Prosper/"+path.decode()]=oid  # ↳ Setzt paths["Bloom-Prosper/"+path.decode()] auf oid
        check_files(arc,paths)  # ↳ Ruft check_files auf.
        git("switch","hofgarten")  # ↳ Ruft git auf.
        require(git("status","--porcelain")==b"","Abweichungen beim Auschecken")  # ↳ Prüft die Voraussetzung git("status","--porcelain")==b"","Abweichungen…
        if destination:  # ↳ Prüft die Bedingung destination
            work.rename(destination)  # ↳ Ruft work.rename auf.
        print(f"OK Wiederaufnahme · {version} · {refs[BRANCH]} · {len(paths)} Dateien · {len(installed)} Refs · {digest}")  # ↳ Gibt f"OK Wiederaufnahme · {version} ·… aus.

if __name__=="__main__":  # ↳ Prüft die Bedingung __name__=="__main__"
    parser=argparse.ArgumentParser(description=__doc__)  # ↳ Setzt parser auf argparse.ArgumentParser(descriptio…
    parser.add_argument("zip",type=Path)  # ↳ Ruft parser.add_argument auf.
    parser.add_argument("--version",required=True)  # ↳ Ruft parser.add_argument auf.
    parser.add_argument("--ziel",type=Path)  # ↳ Ruft parser.add_argument auf.
    parser.add_argument("--sha256")  # ↳ Ruft parser.add_argument auf.
    args=parser.parse_args()  # ↳ Setzt args auf parser.parse_args()
    restore(args.zip,args.version,args.ziel,args.sha256)  # ↳ Ruft restore auf.
