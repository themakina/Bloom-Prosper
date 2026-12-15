"""Check the packed Windows export without starting it. Python 3, no dependencies."""
from hashlib import sha256
from pathlib import Path, PurePosixPath
import struct
import sys
import zipfile


def require(value, detail):
    if not value:
        raise ValueError(detail)


def verify(file, compare=False):
    base = "Bloom-Prosper-0.2.0.28-Windows-x64/"
    runtime = "data_BloomAndProsper_windows_x86_64/"
    with zipfile.ZipFile(file) as package:
        members = package.infolist()
        names = [entry.filename for entry in members]
        require(len(names) == len(set(name.casefold() for name in names)), "Namenskonflikt")
        for entry in members:
            name = entry.filename
            require(name.startswith(base) and "\\" not in name and ":" not in name
                    and ".." not in PurePosixPath(name).parts, name)
            if entry.is_dir():
                continue
            data = package.read(entry)
            require(data, name)
            if compare:
                require(data == (file.parent / name).read_bytes(), "Abweichung " + name)
        expected = ["BloomAndProsper.exe", "BloomAndProsper.pck", "SPIELSTART.txt", "Spieltest.ps1", "Start-Modell.ps1",
                    "Licenses/Dotnet-LICENSE.txt", "Licenses/Godot-LICENSE.txt",
                    "Licenses/Poly-Haven.txt", "Licenses/Nunito-Lizenz.txt", "Licenses/Fraunces-Lizenz.txt"]
        expected += [runtime + dll + ".dll" for dll in
                     ("BloomAndProsper", "Tal.Core", "Bloom.Core", "GodotSharp", "hostfxr", "coreclr")]
        for item in expected:
            require(base + item in names, item)
        for source, entry in (("Start-Modell.ps1","Start-Modell.ps1"),("Bildvergleich.ps1","Bildvergleich.ps1"),("Test-Weitental.ps1","Spieltest.ps1"),("SPIELSTART.txt","SPIELSTART.txt")):
            require(package.read(base+entry)==Path(__file__).with_name(source).read_bytes(),
                    "Abweichende Begleitdatei "+entry)
        exe = package.read(base + "BloomAndProsper.exe")
        start = struct.unpack_from("<I", exe, 60)[0]
        require(exe[:2] == b"MZ" and exe[start:start+4] == b"PE\0\0", "Kein PE")
        require(struct.unpack_from("<H", exe, start + 4)[0] == 0x8664, "Kein AMD64")
        require(struct.unpack_from("<H", exe, start + 24)[0] == 0x20b, "Kein PE32+")
        for text in ("Bloom & Prosper", "0.2.0.28"):
            require(text.encode("utf-16le") in exe, "Versionsressource fehlt " + text)
        pck = package.read(base+"BloomAndProsper.pck")
        require(pck.startswith(b"GDPC"), "Godot Pack")
        textures = sorted((Path(__file__).parents[1]/"Tal/Surfaces").glob("*.jpg"))
        require(len(textures) >= 32, "Unvollständiger Satz Oberflächen")
        for texture in textures:
            settings = texture.with_suffix(".jpg.import").read_text(encoding="utf-8").splitlines()
            path = next((line.split('"')[1] for line in settings if line.startswith("path.s3tc=")), "")
            require(path.endswith(".ctex") and PurePosixPath(path).name.encode() in pck
                    and ("Surfaces/"+texture.name).encode() in pck, "Fehlende Oberfläche " + texture.name)
        print("OK Oberflächen ·", len(textures), "Texturen samt S3TC-Import im Windows-Paket")
        require(b"Tal.Core" in package.read(base + runtime + "BloomAndProsper.dll"), "Tal-Anbindung")
        require((Path(__file__).parents[1]/"Tal/Schaugarten.bloomtal").read_bytes() in package.read(base+runtime+"BloomAndProsper.dll"),"Schaugarten fehlt")
        require(b"Bloom.Core" in package.read(base + runtime + "Tal.Core.dll"), "Kern-Anbindung")
    print("OK Windows x64 · PE32+ · PCK · drei Spielassemblies · .NET · Lizenzen")
    print("OK ZIP ·", len(names), "Einträge · CRC ·", file.stat().st_size, "Bytes")
    if compare:
        print("OK Inhalt bytegleich mit Exportverzeichnis")
    print("SHA256", sha256(file.read_bytes()).hexdigest(), file.name)


if __name__ == "__main__":
    verify(Path(sys.argv[1]), "--compare" in sys.argv[2:])
