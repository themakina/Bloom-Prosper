"""Check the packed Windows export without starting it. Python 3, no dependencies."""
from hashlib import sha256
from pathlib import Path, PurePosixPath
import re
import json
import struct
import sys
import zipfile


def require(value, detail):
    if not value:
        raise ValueError(detail)


def catalogue():
    root = Path(__file__).parents[1]
    raw = (root/"Tal/Haven/Katalog.psv").read_text(encoding="utf-8").splitlines()
    rules, ids = set(), {}
    for row in raw[1:]:
        kind, material, use, setting, key, maps, site, licence, url = row.split("|")
        rule = (kind, material, use, setting)
        require(key not in ids and rule not in rules and all(rule) and site and maps, "Mehrdeutige Zuordnung "+key)
        require(licence=="CC0-1.0" and url=="https://polyhaven.com/a/"+key, "Herkunft "+key)
        rules.add(rule)
        ids[key]=(kind,maps.split())
    licence = (root/"Licenses/Poly-Haven.txt").read_text(encoding="utf-8")
    keys = re.findall(r"^https://polyhaven.com/a/(\w+)$", licence, re.M)
    require(sorted(keys)==sorted(ids) and "CC0 1.0" in licence, "Materialkatalog und Lizenzangaben")
    return ids


def surface_inventory():
    root = Path(__file__).parents[1]
    ids = {key:maps for key,(kind,maps) in catalogue().items() if kind=="Textur"}
    require(len(ids)>=30, "Oberflächenquellen")
    expected = set()
    for key,maps in ids.items():
        roles = {m.rsplit("_",1)[0] for m in maps}
        require({"col" if key=="fine_grained_wood" else "diff","nor_gl","rough"}<=roles, "PBR-Kanäle "+key)
        if key in {"mixed_stone_tiles","farm_soil","red_bricks_04","cobblestone_floor_05",
                   "hangar_concrete_floor","roof_slates_02","weathered_plank_siding","gravel_road","mud_forest"}:
            require({"ao","disp"}<=roles, "Höhe und Umgebungsverdeckung "+key)
        for channel in maps:
            require(re.fullmatch(r"(diff|col|nor_gl|rough|ao|disp|alpha)_[1248]k", channel), "Kanal "+key)
            expected.add(f"{key}_{channel}.jpg")
    require({"grass_bermuda_01_alpha_1k.jpg", "farm_soil_diff_2k.jpg", "farm_soil_nor_gl_2k.jpg",
             "farm_soil_disp_4k.jpg", "gravel_road_diff_2k.jpg", "gravel_road_nor_gl_2k.jpg"}<=expected, "Feine Karten")
    folder = root/"Tal/Surfaces"
    textures = sorted(folder.glob("*.jpg"))
    require({p.name for p in textures} == expected, "Fehlende oder verwaiste Oberflächen")
    require({p.stem for p in folder.glob("*.jpg.import")} == expected, "Importzuordnung")
    require(len({sha256(t.read_bytes()).digest() for t in textures}) == len(expected), "Doppelte Karte")
    for texture in textures:
        params = texture.with_suffix(".jpg.import").read_text(encoding="utf-8").splitlines()
        normal = "_nor_gl_" in texture.name
        require("mipmaps/generate=true" in params and "compress/mode=2" in params
                and f"compress/normal_map={int(normal)}" in params, "Importparameter "+texture.name)
    for key in ("mud_forest", "rough_wood", "leafy_grass"):
        require({"diff_1k","diff_2k","nor_gl_1k","nor_gl_2k"}<=set(ids[key]), "Nahstufen "+key)
    print("OK Materialquellen ·", len(ids), "CC0-Sätze mit Import, Kanalbelegung und eindeutigen Daten")
    return textures


def haven_inventory(pck=None):
    root = Path(__file__).parents[1]
    terrain, more = (root/"Licenses/Poly-Haven.txt").read_text(encoding="utf-8").split("\nHimmelslicht\n")
    sky, models = more.split("\nModelle\n")
    folder = root/"Tal/Haven"
    def ids(text):
        return re.findall(r"^https://polyhaven.com/a/(\w+)$", text, re.M)

    def packed(asset, remap):
        settings = Path(str(asset)+".import").read_text(encoding="utf-8").splitlines()
        coded = next((line.split('"')[1] for line in settings if line.startswith(remap+"=")), "")
        require(coded and (pck is None or (PurePosixPath(coded).name.encode() in pck
                and asset.relative_to(root/"Tal").as_posix().encode() in pck)), "Packdatei fehlt "+asset.name)
        return settings

    require(len(ids(sky)) >= 3 and len(ids(models)) >= 7, "Modell- und Lichtquellen")
    require(len(set(ids(terrain)+ids(more))) == len(ids(terrain)+ids(more)), "Doppelte Quelle")
    entries = catalogue()
    hdr = list((folder/"Sky").glob("*.hdr"))
    require(sorted(p.stem[:-3] for p in hdr)==sorted(ids(sky)), "Zuordnung HDR")
    for p in hdr:
        require(entries[p.stem[:-3]]==("Licht",[p.stem[-2:]]), "Lichtkarte "+p.name)
        require("mipmaps/generate=true" in packed(p, "path.bptc"), "Mipmap "+p.name)
    files = sorted(folder.rglob("*.gltf"))
    require([p.stem for p in files]==sorted(ids(models)), "Zuordnung Modelle")
    for p in files:
        desc = json.loads(p.read_bytes())
        require("meshes/generate_lods=true" in packed(p, "path"), "LOD "+p.name)
        for block in desc["buffers"]:
            require((p.parent/block["uri"]).stat().st_size==block["byteLength"], "Geometrie "+p.name)
        textures = [p.parent/item["uri"] for item in desc["images"]]
        if p.stem=="fern_02":
            textures.append(p.parent/"textures/fern_02_alpha_1k.jpg")
        require(set(p.parent.rglob("*.jpg")) == set(textures), "Material "+p.name)
        require(entries[p.stem]==("Modell",["gltf"]+sorted(t.stem[len(p.stem)+1:] for t in textures)), "Modellkarten "+p.name)
        for tex in textures:
            settings = packed(tex, "path.s3tc")
            require("mipmaps/generate=true" in settings and "compress/mode=2" in settings,
                    "Texturimport "+tex.name)
    print("OK Poly Haven ·", len(files), "glTF-Modelle mit LOD und", len(hdr), "HDR-Panoramen")


def verify(file, compare=False):
    base = "Bloom-Prosper-0.2.0.31-Windows-x64/"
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
        for source, entry in (("Start-Modell.ps1","Start-Modell.ps1"),("Forward-Plus.cmd","Forward-Plus.cmd"),("Bildvergleich.ps1","Bildvergleich.ps1"),("Test-Weitental.ps1","Spieltest.ps1"),("SPIELSTART.txt","SPIELSTART.txt")):
            require(package.read(base+entry)==Path(__file__).with_name(source).read_bytes(),
                    "Abweichende Begleitdatei "+entry)
        exe = package.read(base + "BloomAndProsper.exe")
        start = struct.unpack_from("<I", exe, 60)[0]
        require(exe[:2] == b"MZ" and exe[start:start+4] == b"PE\0\0", "Kein PE")
        require(struct.unpack_from("<H", exe, start + 4)[0] == 0x8664, "Kein AMD64")
        require(struct.unpack_from("<H", exe, start + 24)[0] == 0x20b, "Kein PE32+")
        for text in ("Bloom & Prosper", "0.2.0.31"):
            require(text.encode("utf-16le") in exe, "Versionsressource fehlt " + text)
        pck = package.read(base+"BloomAndProsper.pck")
        require(pck.startswith(b"GDPC"), "Godot Pack")
        textures = surface_inventory()
        haven_inventory(pck)
        require(package.read(base+"Licenses/Poly-Haven.txt") ==
                (Path(__file__).parents[1]/"Licenses/Poly-Haven.txt").read_bytes(), "Lizenzstand")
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
