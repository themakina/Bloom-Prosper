"""Prüft den öffentlichen Einstieg. Netzwerkzugriffe nur mit ausdrücklicher Option."""
import argparse
import hashlib
import json
from functools import lru_cache
from pathlib import Path
import re
import subprocess
from urllib.parse import unquote, urlsplit
from urllib.request import Request, urlopen

ROOT = Path(__file__).resolve().parents[2]
REPO = "themakina/Bloom-Prosper"
PUBLIC = f"https://github.com/{REPO}"
PAGES = ("README.md", "WEITENTAL.md", "docs/Weitental2/SPIELTIPPS.md",
         "vorschau/README.md", "CHANGELOG.md", "PROJECT_STATUS.md", "ROADMAP.md",
         "BUILD_WINDOWS.md", "TESTING.md", "ARCHITECTURE.md", "BESTANDSSCHUTZ.md",
         "AGENTS.md", "DEVELOPMENT_STANDARDS.md", "docs/Weitental2/GRAFIK.md",
         "docs/Weitental2/TESTING.md", "docs/Weitental2/FRISCHE.md",
         "docs/Weitental2/MASTER_CONCEPT.md", "docs/Weitental2/ARCHITECTURE.md",
         "docs/Weitental2/UI_STANDARD.md", "TECHNICAL_DEBT.md", "SECURITY.md",
         "docs/README.md", "docs/BloomContent/README.md", "docs/BloomContent/Quellen.md",
         "Historie/Dokumentation/README.md",
         "docs/Entwicklung/Spielwelt.md", "docs/Entwicklung/KI-Pruefungen.md",
         "docs/Entwicklung/Kataloge.md", "docs/Entwicklung/Spielstaende.md",
         "docs/Entwicklung/Gestaltung.md", "Historie/Dokumentation/Dorfleben.md",
         "Historie/Dokumentation/Leistung.md", "Historie/Dokumentation/Spielidee.md",
         "Historie/Dokumentation/Sonnenhof.md", "Historie/Dokumentation/Uebernahme.md")
LINK = re.compile(r'\]\(([^)\s]+)\)|<img\b[^>]*\bsrc="([^"]+)"')
HEADING = re.compile(r"^(#{1,6})\s+(.+)$")


@lru_cache(maxsize=None)
def lines(path):
    """Diese Seiten verwenden ATX-Überschriften und Inline-Links."""
    result = []
    fence = None
    for number, line in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):
        marker = line.lstrip()[:3]
        if marker in ("```", "~~~"):
            if not fence:
                fence = marker
            elif marker == fence:
                fence = None
        elif not fence:
            result.append((number, line))
    return result


def anchor(title):
    return re.sub(r"[^\w -]", "", title.lower()).replace(" ", "-")


@lru_cache(maxsize=None)
def section_ids(path):
    """Include explicit catalogue anchors as well as Markdown headings."""
    ids = set()
    for _, row in lines(path):
        if heading := HEADING.match(row):
            ids.add(anchor(heading[2]))
        ids.update(re.findall(r'<a (?:id|name)="([^"]+)"', row))
    return ids


def markdown_files():
    """Only inspect tracked Markdown. A source ZIP still has the public pages."""
    if not (ROOT / ".git").exists():
        return set(PAGES)
    paths = subprocess.check_output(["git", "ls-files", "-z", "--", "*.md"], cwd=ROOT)
    return set(PAGES).union(filter(None, paths.decode().split("\0")))


def check_page(path, *, public=True):
    if not path.is_file():
        yield 0, "Seite fehlt"
        return
    seen = set()
    links = set()
    level = titles = 0
    version = None
    for number, line in lines(path):
        match = HEADING.match(line)
        if public and match:
            depth, title = len(match[1]), match[2].strip()
            if depth > level + 1:
                yield number, "Überschriftenebene übersprungen"
            level = depth
            titles += depth == 1
            if anchor(title) in seen:
                yield number, "Doppelte Überschrift " + title
            seen.add(anchor(title))
            if path.name == "CHANGELOG.md" and depth == 2:
                version = title.split(" ")[0]
        for image in re.findall(r"<img\b[^>]+>", line, re.I):
            if public and not re.search(r'\balt="[^"]*"', image):
                yield number, "Alternativtext der Grafik fehlt"
        for md, img in LINK.findall(line):
            link = md or img
            links.add(md)
            url = urlsplit(link)
            report = re.search(r"(?:TESTING-|/release-)(\d+(?:\.\d+){2,3})(?:\.md|/|$)", url.path)
            if version and report and version != report[1]:
                yield number, "Falsche Version im Nachweis " + link
            if url.scheme or url.netloc:
                continue
            target = (path.parent / unquote(url.path)).resolve() if url.path else path
            if version and target == ROOT / "docs/Weitental2/TESTING.md":
                yield number, "Prüfstand der jeweiligen Version verlinken"
            if not target.is_relative_to(ROOT) or not target.exists():
                yield number, "Ziel fehlt " + link
            elif url.fragment and target.suffix == ".md":
                if unquote(url.fragment) not in section_ids(target):
                    yield number, "Abschnitt fehlt " + link
    if path == ROOT / "README.md" and PUBLIC + "/releases/latest" not in links:
        yield 0, "Auf der Startseite fehlt der Link zur aktuellen Windows-Version"
    if public and titles != 1:
        yield 0, "Genau ein Seitentitel erwartet"


def open_public(address):
    url = urlsplit(address)
    if url.scheme != "https" or url.hostname not in {
        "github.com", "api.github.com", "raw.githubusercontent.com",
        "docs.godotengine.org", "store.steampowered.com", "huggingface.co",
        "www.bibb.de", "www.bundessortenamt.de", "www.landwirtschaftskammer.de",
        "www.verbraucherzentrale.de", "www.usgs.gov", "www.fao.org", "www.hvv-neukirchen.de",
        "www.dorsten.de", "www.rockstargames.com"
    }:
        raise ValueError("Externes Ziel vor Abruf prüfen")
    return urlopen(Request(address, headers={"User-Agent": "Bloom-Prosper-Doku"}), timeout=60)


def external_links():
    return sorted({url for name in PAGES for _, row in lines(ROOT / name)
                   for md, image in LINK.findall(row) if urlsplit(url := md or image).netloc})


def windows_links():
    """Vergleicht nur veröffentlichte Windows-Ausgaben, keine reinen Quell-Tags."""
    sections = {}
    links = set()
    for _, row in lines(ROOT / "CHANGELOG.md"):
        heading = HEADING.match(row)
        if heading and heading[1] == "##":
            links = sections.setdefault(heading[2].split()[0], set())
        links.update(md.split("#", 1)[0] for md, _ in LINK.findall(row) if md)

    page = 1
    while True:
        with open_public(f"https://api.github.com/repos/{REPO}/releases?per_page=100&page={page}") as response:
            releases = json.load(response)
        for release in releases:
            tag = release["tag_name"]
            if release["draft"] or release["prerelease"] or not tag.startswith("release-"):
                continue
            version = tag.removeprefix("release-")
            name = f"Bloom-Prosper-{version}-Windows-x64.zip"
            if name not in (release.get("body") or "") and not any(
                    asset["name"] == name for asset in release.get("assets", [])):
                continue
            links = sections.get(version, set())
            base = f"{PUBLIC}/blob/{tag}/"
            if f"{PUBLIC}/releases/tag/{tag}" not in links:
                yield version, "Downloadseite fehlt"
            if base + "docs/Weitental2/TESTING.md" not in links:
                yield version, "Versionsgebundener Prüfstand fehlt"
            if not links.intersection({base + "WEITENTAL.md", base + "docs/Weitental2/SPIELTIPPS.md"}):
                yield version, "Spielanleitung dieser Ausgabe fehlt"
        if len(releases) < 100:
            break
        page += 1


def published_proof(current):
    """Ein Entwicklungsstand muss die vorherige Freigabe ausdrücklich benennen."""
    version = current["version"]
    published = current.get("published", version)
    if published == version:
        return continued_proof(current)
    from bestand import git, rev

    def number(value):
        if not re.fullmatch(r"\d+(?:\.\d+){3}", value):
            raise ValueError("Versionsnummer im Prüfstand ungültig")
        return tuple(map(int, value.split(".")))

    if number(published) >= number(version) or current["previous"] != published:
        raise ValueError("Der Entwicklungsstand muss auf der angegebenen Veröffentlichung aufbauen")
    changes = (ROOT / "CHANGELOG.md").read_text(encoding="utf-8").split("\n## ", 2)
    if (len(changes) < 2 or not changes[1].startswith(version + " ")
            or "\n**In Entwicklung**" not in changes[1] or git("tag", "--list", "release-" + version)):
        raise ValueError("Kennzeichnung als Entwicklungsstand und Quell-Tags widersprechen sich")
    release = rev("refs/tags/release-" + published)
    if git("merge-base", release, rev(current["base"])).decode().strip() != release:
        raise ValueError("Veröffentlichung fehlt im Ausgangsstand")
    proof = json.loads(git("show", release + ":docs/Hofgarten/Pruefstand.json"))
    if proof["version"] != published or proof.get("published", published) != published:
        raise ValueError("Prüfstand im Quell-Tag stimmt nicht mit der Veröffentlichung überein")
    archive = proof["report"] + "Windows-Archiv.txt"
    if git("show", release + ":" + archive).decode("utf-8") != (ROOT / archive).read_text(encoding="utf-8"):
        raise ValueError("Paketnachweis seit der Veröffentlichung geändert")
    return proof


def continued_proof(current):
    """Nach einer Freigabe ohne Versionssprung gilt der Prüfstand im Quell-Tag als veröffentlicht.

    Neue Linux-Läufe kommen in dieselbe Kette, bis ein Windows-Lauf die nächste Version eröffnet.
    Der Freigabelauf bleibt dabei im Archiv, der Paketnachweis unverändert, und der Änderungsverlauf
    nennt die Weiterentwicklung über der veröffentlichten Version."""
    from bestand import git, rev

    version = current["version"]
    if not git("tag", "--list", "release-" + version):
        return current
    release = rev("refs/tags/release-" + version)
    if git("merge-base", current["results"], release).decode().strip() == current["results"]:
        return current
    if git("merge-base", release, current["code"]).decode().strip() != release:
        raise ValueError("Weiterentwicklung baut nicht auf der Veröffentlichung auf")
    proof = json.loads(git("show", release + ":docs/Hofgarten/Pruefstand.json"))
    if proof["version"] != version or proof.get("published", version) != version:
        raise ValueError("Prüfstand im Quell-Tag stimmt nicht mit der Veröffentlichung überein")
    keys = ("platform", "code", "results", "supplement")
    run = {key: proof[key] for key in keys}
    if (proof["base"] != current["base"] or proof.get("baseline") != current.get("baseline")
            or run not in [{key: kept.get(key) for key in keys} for kept in current.get("archives", [])]):
        raise ValueError("Freigabelauf fehlt im fortgeführten Prüfstand")
    changes = (ROOT / "CHANGELOG.md").read_text(encoding="utf-8").split("\n## ", 2)
    if (len(changes) < 3 or re.match(r"\d+(?:\.\d+){3} ", changes[1])
            or "In Entwicklung" not in changes[1] or not changes[2].startswith(version + " ")):
        raise ValueError("Weiterentwicklung nach der Freigabe ist im Änderungsverlauf nicht gekennzeichnet")
    archive = proof["report"] + "Windows-Archiv.txt"
    if git("show", release + ":" + archive).decode("utf-8") != (ROOT / archive).read_text(encoding="utf-8"):
        raise ValueError("Paketnachweis seit der Veröffentlichung geändert")
    return proof


def check_download():
    """Veröffentlichte ZIP streamen, ohne Dateien zu speichern oder auszuführen."""
    proof = published_proof(json.loads((ROOT / "docs/Hofgarten/Pruefstand.json").read_text(encoding="utf-8")))
    version = proof["version"]
    tag = "release-" + version
    package = f"paket-{version}-windows-x64"
    name = f"Bloom-Prosper-{version}-Windows-x64.zip"
    with open_public(f"https://api.github.com/repos/{REPO}/releases/latest") as response:
        release = json.load(response)
    if release["tag_name"] != tag or release["draft"] or release["prerelease"]:
        raise ValueError(f"Aktuelle Veröffentlichung weicht vom Prüfstand {tag} ab")
    notes = set(md for md, _ in LINK.findall(release["body"]))
    raw = f"https://raw.githubusercontent.com/{REPO}/refs/tags/{package}/"
    blob = f"https://github.com/{REPO}/blob/{package}/"
    assets = f"https://github.com/{REPO}/releases/download/{tag}/"
    # Large archives and their checksum can both live on the release.
    # Older releases point to a separate, immutable package tag.
    options = [raw + name, assets + name]
    download = next((url for url in options if url in notes), None)
    checksum = "SHA256SUMS.txt"
    if assets + checksum in notes:
        source = assets + checksum
        attached = {a["browser_download_url"] for a in release.get("assets", []) if a.get("state") == "uploaded"}
        if download != assets + name or not {download, source} <= attached:
            raise ValueError("Windows-Archiv oder Prüfsumme fehlt am Release-Tag")
    elif notes.intersection({prefix + checksum for prefix in (blob, raw)}):
        source = raw + checksum
    else:
        source = None
    if not download or not source:
        raise ValueError("Windows-Link oder Prüfsummenlink fehlt in den Versionshinweisen")
    with open_public(source) as response:
        checksums = response.read().decode().splitlines()
    local = (ROOT / proof["report"] / "Windows-Archiv.txt").read_text(encoding="utf-8")
    digest = hashlib.sha256()
    with open_public(download) as response:
        for block in iter(lambda: response.read(1024 * 1024), b""):
            digest.update(block)
    value = digest.hexdigest()
    if f"{value}  {name}" not in checksums or f"SHA256 {value} {name}" not in local.splitlines():
        raise ValueError("Windows-Download, Prüfsummendatei und lokaler Paketnachweis weichen ab")
    print(f"OK · {name} · SHA-256 {value}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--extern", action="store_true", help="Erreichbarkeit externer Seiten prüfen")
    parser.add_argument("--download", action="store_true", help="Aktuelle Windows-ZIP abrufen und SHA-256 prüfen")
    args = parser.parse_args()
    files = markdown_files()
    errors = [(name, n, msg) for name in sorted(files)
              for n, msg in check_page(ROOT / name, public=name in PAGES)]
    for name, n, msg in errors:
        print(f"{name}:{n} {msg}")
    if errors:
        return 1
    print(f"OK · Interne Links auf {len(files)} Seiten · Überschriften, Bilder und Versionsverweise auf {len(PAGES)} Einstiegsseiten")
    failed = False
    if args.extern:
        try:
            for version, reason in windows_links():
                print("CHANGELOG.md ·", version, reason)
                failed = True
        except (OSError, ValueError, KeyError, TypeError) as error:
            print("GitHub-Veröffentlichungen prüfen ·", error)
            failed = True
        for address in external_links():
            try:
                with open_public(address) as response:
                    if not response.read(1):
                        raise ValueError("Leere Antwort")
                    url = urlsplit(address)
                    if url.hostname == "github.com" and url.path.endswith(".md") and url.fragment:
                        fragment = unquote(url.fragment)
                        if f'id="user-content-{fragment}"'.encode() not in response.read():
                            raise ValueError("Abschnitt auf GitHub fehlt")
                    print(response.status, address)
            except (OSError, ValueError) as error:
                failed = True
                print("Prüfen ·", address, error)
    if args.download:
        try:
            check_download()
        except (OSError, ValueError, KeyError, TypeError, subprocess.CalledProcessError) as error:
            print("Download prüfen ·", error)
            return 1
    return int(failed)


if __name__ == "__main__":
    raise SystemExit(main())
