"""Originale Entwicklungshistorie von Bloom & Prosper 0.2.0.23 prüfen und wiederherstellen."""
import hashlib
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory

base = Path(__file__).resolve().parent
destination = base / "Bloom-Prosper-Original"
if destination.exists():
    raise SystemExit("Das Ziel existiert bereits. Es wurde nichts überschrieben.")

def git(*args):
    return subprocess.check_output(["git", "-C", str(destination), *args])

with TemporaryDirectory(dir=base) as temp:
    bundle = Path(temp) / "Bloom-Prosper.bundle"
    digest = hashlib.sha256()
    with bundle.open("xb") as stream:
        for i in range(1, 12 + 1):
            data = (base / "Historie" / f"Bloom-Prosper.bundle.{i:03d}").read_bytes()
            digest.update(data)
            stream.write(data)
    if digest.hexdigest() != "510d62174a47e3b6093754768813f5057348e3304e18acdd5f925d8ea28badef":
        raise SystemExit("Die SHA-256-Prüfsumme weicht ab. Bitte das Archiv erneut laden.")
    destination.mkdir()
    git("init", "--object-format=sha1", "-b", "wiederherstellung")
    git("bundle", "verify", str(bundle))
    git("fetch", "--atomic", "--quiet", "--no-tags", str(bundle), "refs/*:refs/*")
    if git("show-ref").splitlines() != (base / "Referenzen.txt").read_bytes().splitlines():
        raise SystemExit("Abweichende Git-Referenzen. Bitte das Archiv prüfen.")
    git("switch", "hofgarten")
    git("fsck", "--full", "--no-dangling")
    if git("rev-parse", "HEAD").strip() != b"d8e477b08a5b0f983d7a37483bfb1ce348ec6691" or git("status", "--porcelain"):
        raise SystemExit("Der ausgecheckte Stand weicht von 0.2.0.23 ab.")
    print("Geprüft und wiederhergestellt in", destination)
