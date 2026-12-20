"""Prüft den öffentlichen Einstieg. Netzwerkzugriffe nur mit ausdrücklicher Option."""  # ↳ Ergänzt den aktuellen Ausdruck um """Prüft den öffentlichen Einstieg.…
import argparse  # ↳ Bindet argparse ein.
import hashlib  # ↳ Bindet hashlib ein.
import json  # ↳ Bindet json ein.
from functools import lru_cache  # ↳ Bindet functools import lru_cache ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
import re  # ↳ Bindet re ein.
import subprocess  # ↳ Bindet subprocess ein.
from http.client import IncompleteRead  # ↳ Erkennt eine unterwegs abgerissene Übertragung unabhängig vom Paketinhalt.
from urllib.error import HTTPError  # ↳ Unterscheidet dauerhafte Fehler von vorübergehend nicht erreichbaren Dateien.
from time import sleep  # ↳ Wartet vor einem erneuten Versuch kurz.
from urllib.parse import unquote, urlsplit  # ↳ Bindet urllib.parse import unquote, urlsplit ein.
from urllib.request import Request, urlopen  # ↳ Bindet urllib.request import Request, urlopen ein.

from zuordnung import ARCHIVE_2D  # ↳ Verwendet denselben Git-Stand wie die Migrationsprüfung.

ROOT = Path(__file__).resolve().parents[2]  # ↳ Setzt ROOT auf Path(__file__).resolve().parents[2…
REPO = "themakina/Bloom-Prosper"  # ↳ Setzt REPO auf "themakina/Bloom-Prosper"
PUBLIC = f"https://github.com/{REPO}"  # ↳ Setzt PUBLIC auf f"https://github.com/{REPO}"
PAGES = ("README.md", "WEITENTAL.md", "docs/Weitental2/SPIELTIPPS.md",  # ↳ Setzt PAGES auf ("README.md", "WEITENTAL.md"…
         "SPIELUMFANG.md", "PROJECT_STATUS.md", "ROADMAP.md",  # ↳ Prüft Spielumfang, Projektstand und nächste Ziele als öffentliche Einstiege.
         "BUILD_WINDOWS.md", "TESTING.md", "ARCHITECTURE.md", "BESTANDSSCHUTZ.md",  # ↳ Ergänzt den aktuellen Ausdruck um "BUILD_WINDOWS.md", "TESTING.md"…
         "AGENTS.md", "DEVELOPMENT_STANDARDS.md", "docs/Weitental2/GRAFIK.md",  # ↳ Ergänzt den aktuellen Ausdruck um "AGENTS.md"…
         "docs/Weitental2/TESTING.md", "docs/Weitental2/FRISCHE.md",  # ↳ Ergänzt den aktuellen Ausdruck um "docs/Weitental2/TESTING.md"…
         "docs/Weitental2/MASTER_CONCEPT.md", "docs/Weitental2/ARCHITECTURE.md",  # ↳ Ergänzt den aktuellen Ausdruck um "docs/Weitental2/MASTER_CONCEPT.md"…
         "docs/Weitental2/UI_STANDARD.md", "TECHNICAL_DEBT.md", "SECURITY.md",  # ↳ Ergänzt den aktuellen Ausdruck um "docs/Weitental2/UI_STANDARD.md"…
         "docs/README.md", "docs/BloomContent/README.md", "docs/BloomContent/Quellen.md",  # ↳ Ergänzt den aktuellen Ausdruck um "docs/README.md"…
         "Historie/Dokumentation/README.md",  # ↳ Ergänzt den aktuellen Ausdruck um "Historie/Dokumentation/README.md",
         "docs/Entwicklung/Einstieg.md",  # ↳ Prüft die Anleitung zu Dateisuche und Zeilenansicht.
         "docs/Entwicklung/Spielwelt.md", "docs/Entwicklung/KI-Pruefungen.md",  # ↳ Ergänzt den aktuellen Ausdruck um "docs/Entwicklung/Spielwelt.md"…
         "docs/Entwicklung/Kataloge.md", "docs/Entwicklung/Spielstaende.md",  # ↳ Ergänzt den aktuellen Ausdruck um "docs/Entwicklung/Kataloge.md"…
         "docs/Entwicklung/Gestaltung.md")  # ↳ Beendet die Liste bei den aktuellen Fachseiten.
LINK = re.compile(r'\]\(([^)\s]+)\)|<img\b[^>]*\bsrc="([^"]+)"')  # ↳ Setzt LINK auf re.compile(r'\]\(([^)\s]+)\)|<img\…
HEADING = re.compile(r"^(#{1,6})\s+(.+)$")  # ↳ Setzt HEADING auf re.compile(r"^(#{1,6})\s+(.+)$")


@lru_cache(maxsize=None)  # ↳ Konfiguriert die folgende Deklaration mit @lru_cache(maxsize=None)
def lines(path):  # ↳ Definiert die Funktion lines
    """Diese Seiten verwenden ATX-Überschriften und Inline-Links."""  # ↳ Ergänzt lines um """Diese Seiten verwenden…
    result = []  # ↳ Setzt result auf []
    fence = None  # ↳ Setzt fence auf None
    for number, line in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):  # ↳ Steuert die Schleife mit number, line in…
        marker = line.lstrip()[:3]  # ↳ Setzt marker auf line.lstrip()[:3]
        if marker in ("```", "~~~"):  # ↳ Prüft die Bedingung marker in ("```", "~~~")
            if not fence:  # ↳ Prüft die Bedingung not fence
                fence = marker  # ↳ Setzt fence auf marker
            elif marker == fence:  # ↳ Prüft die Bedingung marker == fence
                fence = None  # ↳ Setzt fence auf None
        elif not fence:  # ↳ Prüft die Bedingung not fence
            result.append((number, line))  # ↳ Ruft result.append auf.
    return result  # ↳ Liefert result


def anchor(title):  # ↳ Definiert die Funktion anchor
    return re.sub(r"[^\w -]", "", title.lower()).replace(" ", "-")  # ↳ Liefert re.sub(r"[^\w -]", "", title.lower()).replace("…


@lru_cache(maxsize=None)  # ↳ Konfiguriert die folgende Deklaration mit @lru_cache(maxsize=None)
def section_ids(path):  # ↳ Definiert die Funktion section_ids
    """Include explicit catalogue anchors as well as Markdown headings."""  # ↳ Ergänzt section_ids um """Include explicit catalogue…
    ids = set()  # ↳ Setzt ids auf set()
    for _, row in lines(path):  # ↳ Steuert die Schleife mit _, row in lines(path)
        if heading := HEADING.match(row):  # ↳ Prüft die Bedingung heading := HEADING.match(row)
            ids.add(anchor(heading[2]))  # ↳ Ruft ids.add auf.
        ids.update(re.findall(r'<a (?:id|name)="([^"]+)"', row))  # ↳ Ruft ids.update auf.
    return ids  # ↳ Liefert ids


def markdown_files():  # ↳ Definiert die Funktion markdown_files
    """Only inspect tracked Markdown. A source ZIP still has the public pages."""  # ↳ Ergänzt markdown_files um """Only inspect tracked Markdown. A…
    if not (ROOT / ".git").exists():  # ↳ Prüft die Bedingung not (ROOT / ".git").exists()
        return set(PAGES)  # ↳ Liefert set(PAGES)
    paths = subprocess.check_output(["git", "ls-files", "-z", "--", "*.md"], cwd=ROOT)  # ↳ Setzt paths auf subprocess.check_output(["git"…
    return set(PAGES).union(filter(None, paths.decode().split("\0")))  # ↳ Liefert set(PAGES).union(filter(None…


@lru_cache(maxsize=1)  # ↳ Liest den Archivbaum für alle Seiten zusammen nur einmal.
def archive_paths():  # ↳ Stellt vorhandene Dateien und Verzeichnisse der früheren Projektstruktur bereit.
    listing=subprocess.check_output(['git','ls-tree','-rtz','--name-only',ARCHIVE_2D],cwd=ROOT)  # ↳ Liest nur die Namen aus dem festgelegten Commit.
    return set(listing.decode().split('\0'))  # ↳ Behält Leerzeichen und Umlaute in den Pfaden bei.


def check_overview(rows, version):  # ↳ Bindet die gesamte Spielerübersicht an eine veröffentlichte Windows-Ausgabe.
    if rows[:2] != ["# Bloom & Prosper von A bis Z", ""]:  # ↳ Verlangt den festen Seitentitel mit Leerzeile.
        yield 1, "Titel der Spielerübersicht fehlt oder weicht ab"  # ↳ Zeigt die fehlerhafte Einstiegszeile.
    if (not re.fullmatch(r"\d+(?:\.\d+){3}", version) or len(rows) < 3  # ↳ Prüft die vierteilige Freigabenummer.
            or rows[2] != f"**Windows x64 · {version}**"  # ↳ Vergleicht die Ausgabe mit dem Prüfstand.
            or sum(row.startswith("**Windows x64") for row in rows) != 1):  # ↳ Verhindert widersprüchliche zweite Versionszeilen.
        yield 3, "Genau eine Windows-Ausgabe erwartet · " + version  # ↳ Nennt die erwartete Veröffentlichung.
    if len(rows) < 4 or PUBLIC + "/releases/latest" not in {md for md, _ in LINK.findall(rows[3])}:  # ↳ Prüft den Download direkt unter der Ausgabe.
        yield 4, "Link zur aktuellen Windows-Version fehlt"  # ↳ Meldet auch abweichende Linkziele.


def check_development(version):  # ↳ Verlangt die Kennzeichnung nur für eine laufende Weiterentwicklung.
    status = [row for _, row in lines(ROOT / "PROJECT_STATUS.md")]  # ↳ Ignoriert Beispiele in Codeblöcken.
    if not any(row.startswith(f"- **Prüfstand {version}.**") for row in status):  # ↳ Vergleicht die Entwicklungsversion mit dem Projektstand.
        raise ValueError("Prüfstand der Entwicklung fehlt im Projektstand")  # ↳ Meldet eine fehlende oder falsche Version.
    if not any(re.match(r"^- \*\*In Entwicklung\b", row) for row in status):  # ↳ Prüft den hervorgehobenen Eintrag zur Weiterentwicklung.
        raise ValueError("Weiterentwicklung im Projektstand nicht gekennzeichnet")  # ↳ Verhindert eine Verwechslung mit der Freigabe.


def check_page(path, *, public=True):  # ↳ Definiert die Funktion check_page
    if not path.is_file():  # ↳ Prüft die Bedingung not path.is_file()
        yield 0, "Seite fehlt"  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        return  # ↳ Beendet den Aufruf.
    seen = set()  # ↳ Setzt seen auf set()
    links = set()  # ↳ Setzt links auf set()
    level = titles = 0  # ↳ Setzt level auf titles = 0
    version = None  # ↳ Nur die Spielerübersicht beschreibt durchgehend dieselbe Freigabe.
    if path == ROOT / "SPIELUMFANG.md":  # ↳ Prüft auch den Einstieg vor dem ersten Buchstaben.
        stand = json.loads((ROOT / "docs/Hofgarten/Pruefstand.json").read_text(encoding="utf-8"))  # ↳ Funktioniert auch im Quellarchiv ohne Git.
        version = stand.get("published", stand["version"])  # ↳ Unterscheidet veröffentlichte Ausgabe und Entwicklung.
        yield from check_overview(path.read_text(encoding="utf-8").splitlines(), version)  # ↳ Prüft die tatsächlichen ersten vier Zeilen.
    for number, line in lines(path):  # ↳ Steuert die Schleife mit number, line in lines(path)
        match = HEADING.match(line)  # ↳ Setzt match auf HEADING.match(line)
        if public and match:  # ↳ Prüft die Bedingung public and match
            depth, title = len(match[1]), match[2].strip()  # ↳ Ergänzt check_page um depth, title = len(match[1])…
            if depth > level + 1:  # ↳ Prüft die Bedingung depth > level + 1
                yield number, "Überschriftenebene übersprungen"  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
            level = depth  # ↳ Setzt level auf depth
            titles += depth == 1  # ↳ Aktualisiert titles über += mit depth == 1
            if anchor(title) in seen:  # ↳ Prüft die Bedingung anchor(title) in seen
                yield number, "Doppelte Überschrift " + title  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
            seen.add(anchor(title))  # ↳ Ruft seen.add auf.
        for image in re.findall(r"<img\b[^>]+>", line, re.I):  # ↳ Steuert die Schleife mit image in re.findall(r"<img\b[^>]+>", line, re.I)
            if public and not re.search(r'\balt="[^"]*"', image):  # ↳ Prüft die Bedingung public and not re.search(r'\balt="[^"]*"'…
                yield number, "Alternativtext der Grafik fehlt"  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        for md, img in LINK.findall(line):  # ↳ Steuert die Schleife mit md, img in LINK.findall(line)
            link = md or img  # ↳ Setzt link auf md or img
            links.add(md)  # ↳ Ruft links.add auf.
            url = urlsplit(link)  # ↳ Setzt url auf urlsplit(link)
            if version:  # ↳ Bindet Links in allen Buchstaben an die Ausgabe aus dem Prüfstand.
                route = unquote(url.path)  # ↳ Prüft auch maskierte Pfadbestandteile.
                reports = re.findall(r"(?:TESTING-|/release-|/Windows-)(\d+(?:\.\d+){2,3})(?=\.md|\.txt|/|$)", route)  # ↳ Erfasst Tags, Testseiten und Paketnachweise.
                if any(numbered != version for numbered in reports):  # ↳ Prüft auch Kombinationen mehrerer Versionsangaben.
                    yield number, "Falsche Version im Nachweis " + link  # ↳ Zeigt das abweichende Ziel.
                elif url.netloc and route.endswith("/docs/Weitental2/TESTING.md") and not reports:  # ↳ Verhindert Verweise auf den veränderlichen Prüfstand über einen Zweignamen.
                    yield number, "Prüfstand der jeweiligen Version verlinken"  # ↳ Verlangt denselben Versionsbezug wie bei relativen Links.
            if (ROOT/'.git').exists() and url.netloc=='github.com':  # ↳ Überprüft feste Archivlinks ohne Netz in jedem vollständigen Klon.
                for kind in ('blob','tree'):  # ↳ Erfasst einzelne Dokumente ebenso wie frühere Unterordner.
                    prefix=f'/{REPO}/{kind}/{ARCHIVE_2D}/'  # ↳ Begrenzt die Prüfung auf das dokumentierte Archiv.
                    if url.path.startswith(prefix) and unquote(url.path[len(prefix):]) not in archive_paths():  # ↳ Prüft den Pfad ohne Abschnittsmarke.
                        yield number,'Archivziel fehlt '+link  # ↳ Meldet die fehlerhafte Quellseite mit Zeilennummer.
            if url.scheme or url.netloc:  # ↳ Prüft die Bedingung url.scheme or url.netloc
                continue  # ↳ Springt zum nächsten Durchlauf.
            target = (path.parent / unquote(url.path)).resolve() if url.path else path  # ↳ Setzt target auf (path.parent /…
            if version and target == ROOT / "docs/Weitental2/TESTING.md":  # ↳ Prüft die Bedingung version and target == ROOT /…
                yield number, "Prüfstand der jeweiligen Version verlinken"  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
            if not target.is_relative_to(ROOT) or not target.exists():  # ↳ Prüft die Bedingung not target.is_relative_to(ROOT) or not…
                yield number, "Ziel fehlt " + link  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
            elif url.fragment and target.suffix == ".md":  # ↳ Prüft die Bedingung url.fragment and target.suffix == ".md"
                if unquote(url.fragment) not in section_ids(target):  # ↳ Prüft die Bedingung unquote(url.fragment) not in section_ids(target)
                    yield number, "Abschnitt fehlt " + link  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    if path == ROOT / "README.md" and PUBLIC + "/releases/latest" not in links:  # ↳ Prüft die Bedingung path == ROOT / "README.md" and PUBLIC +…
        yield 0, "Auf der Startseite fehlt der Link zur aktuellen Windows-Version"  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
    if public and titles != 1:  # ↳ Prüft die Bedingung public and titles != 1
        yield 0, "Genau ein Seitentitel erwartet"  # ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.


def open_public(address, timeout=60):  # ↳ Die automatische Summenprüfung erhält einen kürzeren Zeitrahmen als große Downloads.
    url = urlsplit(address)  # ↳ Setzt url auf urlsplit(address)
    if url.scheme != "https" or url.hostname not in {  # ↳ Prüft die Bedingung url.scheme != "https" or url.hostname not in
        "github.com", "api.github.com", "raw.githubusercontent.com",  # ↳ Ergänzt open_public um "github.com", "api.github.com"…
        "docs.godotengine.org", "store.steampowered.com", "huggingface.co",  # ↳ Ergänzt open_public um "docs.godotengine.org"…
        "www.bibb.de", "www.bundessortenamt.de", "www.landwirtschaftskammer.de",  # ↳ Ergänzt open_public um "www.bibb.de"…
        "www.verbraucherzentrale.de", "www.usgs.gov", "www.fao.org", "www.hvv-neukirchen.de",  # ↳ Ergänzt open_public um "www.verbraucherzentrale.de"…
        "www.dorsten.de", "www.rockstargames.com"  # ↳ Ergänzt open_public um "www.dorsten.de"…
    }:  # ↳ Ende von open_public
        raise ValueError("Externes Ziel vor Abruf prüfen")  # ↳ Bricht mit ValueError("Externes Ziel vor Abruf prüfen") ab.
    return urlopen(Request(address, headers={"User-Agent": "Bloom-Prosper-Doku"}), timeout=timeout)  # ↳ Liefert urlopen(Request(address, headers={"User-Agent":…


def external_links():  # ↳ Definiert die Funktion external_links
    return sorted({url for name in PAGES for _, row in lines(ROOT / name)  # ↳ Liefert sorted({url for name in PAGES for _, row in…
                   for md, image in LINK.findall(row) if urlsplit(url := md or image).netloc})  # ↳ Steuert die Schleife mit md, image in LINK.findall(row) if urlsplit(url…


def windows_links():  # ↳ Definiert die Funktion windows_links
    """Vergleicht nur veröffentlichte Windows-Ausgaben, keine reinen Quell-Tags."""  # ↳ Ergänzt windows_links um """Vergleicht nur veröffentlichte…
    page = 1  # ↳ Setzt page auf 1
    while True:  # ↳ Steuert die Schleife mit True
        with open_public(f"https://api.github.com/repos/{REPO}/releases?per_page=100&page={page}") as response:  # ↳ Begrenzt die Lebensdauer von open_public(f"https://api.github.com/repos/{REPO…
            releases = json.load(response)  # ↳ Setzt releases auf json.load(response)
        for release in releases:  # ↳ Steuert die Schleife mit release in releases
            tag = release["tag_name"]  # ↳ Setzt tag auf release["tag_name"]
            if release["draft"] or release["prerelease"] or not tag.startswith("release-"):  # ↳ Prüft die Bedingung release["draft"] or release["prerelease"] or…
                continue  # ↳ Springt zum nächsten Durchlauf.
            version = tag.removeprefix("release-")  # ↳ Setzt version auf tag.removeprefix("release-")
            name = f"Bloom-Prosper-{version}-Windows-x64.zip"  # ↳ Setzt name auf f"Bloom-Prosper-{version}-Windows-…
            if name not in (release.get("body") or "") and not any(  # ↳ Prüft die Bedingung name not in (release.get("body") or "") and not…
                    asset["name"] == name for asset in release.get("assets", [])):  # ↳ Ergänzt windows_links um asset["name"] == name for asset in…
                continue  # ↳ Springt zum nächsten Durchlauf.
            if not re.fullmatch(r"\d+(?:\.\d+){3}", version):  # ↳ Prüft den Tag vor dem Zugriff auf den Quellbaum.
                yield tag, "Ungültige Windows-Version"  # ↳ Weist unklare Downloadnamen zurück.
                continue  # ↳ Überspringt nur die bereits beanstandete Angabe.
            if release["html_url"] != f"{PUBLIC}/releases/tag/{tag}":  # ↳ Vergleicht die echte Downloadseite aus den Versionsmetadaten.
                yield tag, "Downloadseite fehlt oder gehört zu einer anderen Ausgabe"  # ↳ Nennt den betroffenen Tag.
            try:  # ↳ Verwendet die Dateien der damaligen Ausgabe unabhängig von heutigen Einstiegsseiten.
                tree = subprocess.check_output(  # ↳ Liest den vollständigen Dateibaum des Quell-Tags.
                    ["git", "ls-tree", "-rz", "--name-only", "refs/tags/" + tag], cwd=ROOT, stderr=subprocess.PIPE)  # ↳ Schließt eine gleichnamige Arbeitsverzweigung aus.
            except subprocess.CalledProcessError:  # ↳ Ein fehlender Tag ist keine erfolgreiche Prüfung.
                yield tag, "Quell-Tag fehlt oder ist nicht lesbar"  # ↳ Meldet den Fehler je Veröffentlichung.
                continue  # ↳ Prüft die übrigen Ausgaben weiter.
            files = set(tree.decode().split("\0"))  # ↳ Vergleicht vollständige Dateinamen.
            if "docs/Weitental2/TESTING.md" not in files:  # ↳ Verlangt den Prüfstand der jeweiligen Ausgabe.
                yield tag, "Versionsgebundener Prüfstand fehlt"  # ↳ Ordnet die Lücke dem Tag zu.
            if not files.intersection({"WEITENTAL.md", "docs/Weitental2/SPIELTIPPS.md"}):  # ↳ Berücksichtigt beide bisherigen Anleitungen.
                yield tag, "Spielanleitung dieser Ausgabe fehlt"  # ↳ Markiert Ausgaben ohne Hilfe.
        if len(releases) < 100:  # ↳ Prüft die Bedingung len(releases) < 100
            break  # ↳ Beendet die Schleife oder Fallunterscheidung.
        page += 1  # ↳ Aktualisiert page über += mit 1


def archive_path(proof):  # ↳ Wählt für jede Ausgabe denselben Paketnachweis beim Tagvergleich und beim Download.
    version = proof["version"]  # ↳ Bezieht die Versionsnummer aus dem veröffentlichten Prüfstand.
    if not re.fullmatch(r"\d+(?:\.\d+){3}", version):  # ↳ Lässt nur vier numerische Bestandteile im Dateinamen zu.
        raise ValueError("Versionsnummer im Paketnachweis ungültig")  # ↳ Bricht vor jedem Dateizugriff ab.
    if version in {"1.0.0.0", "1.1.0.0", "1.2.0.0"}:  # ↳ Für diese drei Windows-Uploads gibt es im jeweiligen Quell-Tag keine passende ZIP-Summe.
        return None  # ↳ Tests31/Windows-Archiv.txt belegt ausschließlich den separaten Linux-Export von 1.0.
    if tuple(map(int, version.split("."))) < (1, 3, 0, 0):  # ↳ Ältere Tags verwenden noch die gemeinsame Archivdatei.
        return proof["report"] + "Windows-Archiv.txt"  # ↳ Bewahrt den ursprünglichen Pfad der älteren Prüfstände.
    return f"docs/Weitental2/Freigaben/Windows-{version}.txt"  # ↳ Jede neue Ausgabe besitzt einen eigenen unveränderlichen Nachweis.


def published_proof(current):  # ↳ Definiert die Funktion published_proof
    """Ein Entwicklungsstand muss die vorherige Freigabe ausdrücklich benennen."""  # ↳ Ergänzt published_proof um """Ein Entwicklungsstand muss die…
    version = current["version"]  # ↳ Setzt version auf current["version"]
    published = current.get("published", version)  # ↳ Setzt published auf current.get("published", version)
    if published == version:  # ↳ Prüft die Bedingung published == version
        return continued_proof(current)  # ↳ Liefert continued_proof(current)
    from bestand import git, rev  # ↳ Bindet bestand import git, rev ein.

    def number(value):  # ↳ Definiert die Funktion number
        if not re.fullmatch(r"\d+(?:\.\d+){3}", value):  # ↳ Prüft die Bedingung not re.fullmatch(r"\d+(?:\.\d+){3}", value)
            raise ValueError("Versionsnummer im Prüfstand ungültig")  # ↳ Bricht mit ValueError("Versionsnummer im Prüfstand… ab.
        return tuple(map(int, value.split(".")))  # ↳ Liefert tuple(map(int, value.split(".")))

    if number(published) >= number(version) or current["previous"] != published:  # ↳ Prüft die Bedingung number(published) >= number(version) or…
        raise ValueError("Der Entwicklungsstand muss auf der angegebenen Veröffentlichung aufbauen")  # ↳ Bricht mit ValueError("Der Entwicklungsstand muss auf der… ab.
    check_development(version)  # ↳ Prüft den höheren Entwicklungsstand getrennt von der Spielerübersicht.
    if git("tag", "--list", "release-" + version):  # ↳ Eine bereits veröffentlichte Ausgabe darf nicht als kommende Version gelten.
        raise ValueError("Kennzeichnung als Entwicklungsstand und Quell-Tags widersprechen sich")  # ↳ Bricht mit ValueError("Kennzeichnung als Entwicklungsstand… ab.
    release = rev("refs/tags/release-" + published)  # ↳ Setzt release auf rev("refs/tags/release-" +…
    return release_proof(current, release, published)  # ↳ Prüft die ältere Windows-Ausgabe und die Herkunft ihrer Protokolle.


def release_proof(current, release, published):
    """Prüft bei beiden Versionsfolgen denselben Quell-Tag, die Kette und das Windows-Paket."""
    from bestand import git, rev  # ↳ Die Nachweise stammen aus dem unveränderten Freigabe-Commit.

    proof = json.loads(git("show", release + ":docs/Hofgarten/Pruefstand.json"))  # ↳ Setzt proof auf json.loads(git("show", release +…
    if proof["version"] != published or proof.get("published", published) != published:  # ↳ Prüft die Bedingung proof["version"] != published or…
        raise ValueError("Prüfstand im Quell-Tag stimmt nicht mit der Veröffentlichung überein")  # ↳ Bricht mit ValueError("Prüfstand im Quell-Tag stimmt nicht… ab.
    base = rev(current["base"])  # ↳ Die Methodenbasis kann älter als die letzte Windows-Ausgabe sein.
    common = git("merge-base", release, base).decode().strip()  # ↳ Ermittelt die Reihenfolge der beiden belegten Stände.
    if published != current["version"] and common == release:
        # Eine neue Prüfkette beginnt wie bisher frühestens bei der Freigabe.
        first = current.get("baseline", current)["code"]  # ↳ Auch der erste dokumentierte Lauf muss zur neuen Basis gehören.
        if git("merge-base", base, first).decode().strip() != base:
            raise ValueError("Erster Prüflauf liegt vor der neuen Basis")
    else:
        if common != base or git("merge-base", release, current["code"]).decode().strip() != release:
            raise ValueError("Weiterentwicklung baut nicht auf der Veröffentlichung auf")
        check_history(current, proof)  # ↳ Der bisherige Vergleich bleibt nur bei lückenloser Fortführung gültig.
    archive = archive_path(proof)  # ↳ Vergleicht den zur veröffentlichten Version gehörenden Nachweis mit dem Quell-Tag.
    if archive is None:  # ↳ Hält den früheren Linux-Beleg unverändert, ohne ihn als Windows-Upload auszugeben.
        archive = proof["report"] + proof["supplement"][-1]  # ↳ Das im Tag genannte Protokoll gehört zur damals geprüften Version.
    if git("show", release + ":" + archive).decode("utf-8") != (ROOT / archive).read_text(encoding="utf-8"):  # ↳ Prüft die Bedingung git("show", release + ":" +…
        raise ValueError("Paketnachweis seit der Veröffentlichung geändert")  # ↳ Bricht mit ValueError("Paketnachweis seit der… ab.
    return proof  # ↳ Liefert proof


def check_history(current, proof):
    """Die unveränderte Folge bis einschließlich Freigabe muss am Anfang des Archivs stehen."""
    if any(current.get(key) != proof.get(key) for key in ("base", "baseline", "report")):
        raise ValueError("Ausgangspunkt der fortgeführten Prüfung geändert")
    run = {key: proof[key] for key in ("platform", "code", "results", "supplement")}  # ↳ Entspricht dem Eintrag von pruefstand_eintragen.py.
    if "parallel" in proof:
        run["parallel"] = proof["parallel"]  # ↳ Übernommene Protokolle behalten den tatsächlichen Code- und Ergebnisstand.
    expected = [*proof.get("archives", []), run]  # ↳ Schützt frühere Läufe, ihre Reihenfolge und die Freigabe selbst.
    kept = current.get("archives", [])
    if kept[:len(expected)] != expected or kept.count(run) != 1:
        raise ValueError("Freigabelauf oder frühere Nachweise im fortgeführten Prüfstand verändert")


def continued_proof(current):  # ↳ Definiert die Funktion continued_proof
    """Nach einer Freigabe ohne Versionssprung gilt der Prüfstand im Quell-Tag als veröffentlicht.

    Neue Linux-Läufe kommen in dieselbe Kette, bis ein Windows-Lauf die nächste Version eröffnet.
    Der Freigabelauf bleibt dabei im Archiv, der Paketnachweis unverändert, und der Projektstand
    kennzeichnet die Weiterentwicklung."""  # ↳ Trennt die Freigabe vom anschließenden Projektstand.
    from bestand import git, rev  # ↳ Bindet bestand import git, rev ein.

    version = current["version"]  # ↳ Setzt version auf current["version"]
    if not git("tag", "--list", "release-" + version):  # ↳ Prüft die Bedingung not git("tag", "--list", "release-" + version)
        return current  # ↳ Liefert current
    release = rev("refs/tags/release-" + version)  # ↳ Setzt release auf rev("refs/tags/release-" +…
    if git("merge-base", current["results"], release).decode().strip() == current["results"]:  # ↳ Prüft die Bedingung git("merge-base", current["results"]…
        return current  # ↳ Liefert current
    check_development(version)  # ↳ Auch ohne Versionssprung muss die Weiterentwicklung erkennbar bleiben.
    return release_proof(current, release, version)  # ↳ Herkunft und Paket bleiben unabhängig von der Versionsnummer geschützt.


def verify_package(version, local, release, sums):  # ↳ Vergleicht ausschließlich das zur Ausgabe gehörende Windows-Paket mit seinen beiden Anhängen.
    tag = "release-" + version  # ↳ Ein gleichnamiges Prüfarchiv unter einem anderen Tag ist eine andere Ausgabe.
    name = f"Bloom-Prosper-{version}-Windows-x64.zip"  # ↳ Der Dateiname enthält die vollständige Versionsnummer.
    if release["tag_name"] != tag or release["draft"] or release["prerelease"]:  # ↳ Bindet beide Anhänge an die öffentliche Freigabe.
        raise ValueError("Falsche Windows-Freigabe für " + tag)  # ↳ Schließt Entwürfe und gleich benannte Vorabpakete aus.
    rows = [line for line in local.splitlines() if line.startswith("SHA256 ")]  # ↳ Nimmt nur den eindeutigen Eintrag im versionsbezogenen Freigabenachweis.
    match = re.fullmatch(r"SHA256 ([0-9a-f]{64}) " + re.escape(name), rows[0]) if len(rows) == 1 else None  # ↳ Erkennt leere, fremde und mehrdeutige Belege.
    sizes = re.findall(r"^OK ZIP mit check_package[.]py --compare · ([1-9][0-9]*) Bytes$", local, re.M)  # ↳ Prüft auch die Länge des unter Windows geprüften Archivs.
    if not match or len(sizes) != 1:  # ↳ Die ältere Linux-Archivprüfung enthält keinen Beleg für dieses Windows-Paket.
        raise ValueError("Eindeutiger Windows-Nachweis fehlt für " + name)  # ↳ Verhindert den Vergleich mit einer anderen Version.
    digest = match[1]  # ↳ Die lokale Summe wird weder übernommen noch geändert.
    if sums != f"{digest}  {name}\n".encode("ascii"):  # ↳ Entspricht dem vom Windows-Auftrag erzeugten Einzelbeleg einschließlich Zeilenende.
        raise ValueError("SHA256SUMS.txt passt nicht zum Windows-Nachweis für " + name)  # ↳ Verwirft auch zusätzliche widersprüchliche Zeilen.
    links = {md for md, _ in LINK.findall(release.get("body") or "")}  # ↳ Beide öffentlichen Verweise müssen auf die geprüften Anhänge führen.
    for filename, size, value in [(name, int(sizes[0]), digest), ("SHA256SUMS.txt", len(sums), hashlib.sha256(sums).hexdigest())]:  # ↳ Prüft Paket und Summendatei unabhängig voneinander.
        url = f"{PUBLIC}/releases/download/{tag}/{filename}"  # ↳ Übernimmt keine beliebige URL aus der Antwort.
        files = [a for a in release["assets"] if a["name"] == filename]  # ↳ Mehrdeutige Einträge dürfen keinen gültigen Anhang verdecken.
        if len(files) != 1 or url not in links or files[0]["browser_download_url"] != url or files[0]["state"] != "uploaded":  # ↳ Sichert auch den für Spielende sichtbaren Downloadweg.
            raise ValueError("Anhang oder direkter Verweis fehlt für " + filename)  # ↳ Nennt die konkret fehlende Datei.
        if files[0].get("digest") != "sha256:" + value or files[0]["size"] != size:  # ↳ Der von GitHub über die hochgeladenen Bytes gebildete Wert muss übereinstimmen.
            raise ValueError("GitHub meldet abweichende Prüfsumme oder Größe für " + filename)  # ↳ Auch ein neues Paket gleichen Namens bleibt erkennbar.
    return digest  # ↳ Der vollständige Download prüft den Datenstrom zusätzlich gegen diesen Wert.


def release_read(address):  # ↳ Begrenzt den Netzanteil der automatischen Prüfung auf die Metadaten und die kleine Summendatei.
    for attempt in range(3):  # ↳ Vorübergehende Ausfälle erhalten zwei Wiederholungen.
        try:  # ↳ Alle Vergleiche mit dem lokalen Freigabestand erfolgen außerhalb des Netzfehlerschutzes.
            with open_public(address, timeout=8) as response:  # ↳ Hält den einzelnen Versuch kurz.
                return response.read()  # ↳ Eine unvollständige Übertragung kann erneut versucht werden.
        except (OSError, IncompleteRead) as error:  # ↳ Beschränkt die Wiederholung auf Netzwerkzugriffe.
            if isinstance(error, HTTPError) and error.code < 500 and error.code not in (408, 429) and not (error.code == 403 and error.headers.get("X-RateLimit-Remaining") == "0"):  # ↳ Ein fehlender Download ist ein echter Befund.
                raise ValueError(f"HTTP {error.code} bei {address}") from error  # ↳ Verwechselt ein fehlendes Paket nicht mit einem kurzzeitigen Ausfall.
            if attempt == 2:  # ↳ Die Pipeline muss eine ausgefallene Netzprüfung ausdrücklich anzeigen.
                raise  # ↳ Eine manuelle Prüfung bleibt bei Netzfehlern verbindlich.
            sleep(attempt + 1)  # ↳ Vermeidet unmittelbar aufeinanderfolgende Abrufe.


def check_release():  # ↳ Prüft auf main die öffentliche Ausgabe ohne erneuten Download des großen Archivs.
    from bestand import git  # ↳ Vergleicht die bereitgestellte Versionsnummer mit den vorhandenen Tags.
    proof = published_proof(json.loads((ROOT / "docs/Hofgarten/Pruefstand.json").read_text(encoding="utf-8")))  # ↳ Berücksichtigt die Weiterentwicklung nach der Freigabe.
    version = proof["version"]  # ↳ Die neueste lokale Prüfung kann bereits zu einer vorbereiteten Ausgabe gehören.
    if not git("tag", "--list", "release-" + version):  # ↳ Vor der Freigabe bleibt der vorherige Tag die gültige Referenz.
        version = proof["previous"]  # ↳ Verwendet genau den im Prüfstand genannten Vorgänger.
    path = archive_path({"version": version})  # ↳ Aktuelle Freigaben verfügen über einen eigenen Windows-Nachweis.
    if path is None:  # ↳ Ein historischer Ersatzexport ist kein Beweis für den veröffentlichten Download.
        raise ValueError("Kein versionsgebundener Windows-Nachweis für " + version)  # ↳ Verlangt eine eigenständige Freigabeprüfung.
    local = (ROOT / path).read_text(encoding="utf-8")  # ↳ Lokale Datei- oder Versionsfehler müssen den Lauf abbrechen.
    if git("show", "refs/tags/release-" + version + ":" + path).decode() != local:  # ↳ Prüft auch bei einem gerade vorbereiteten Nachfolger die unveränderte Quelle.
        raise ValueError("Windows-Nachweis weicht vom Freigabe-Tag ab")  # ↳ Kein Ersatz einer Prüfsumme im aktuellen Arbeitsbaum.
    try:  # ↳ Nur der Netzabruf darf bei technischer Nichterreichbarkeit ausgesetzt werden.
        release = json.loads(release_read(f"https://api.github.com/repos/{REPO}/releases/latest"))  # ↳ Die Downloadseite muss zur erwarteten Freigabe führen.
        sums = release_read(f"{PUBLIC}/releases/download/release-{version}/SHA256SUMS.txt")  # ↳ Der Pfad stammt aus dem geprüften Stand.
    except (OSError, IncompleteRead):  # ↳ Die übrigen Prüfaufträge bleiben bei einem kurzzeitigen Ausfall nutzbar.
        print("::warning::Netzprüfung der Windows-Prüfsummen ausstehend. Erneut mit --release prüfen.")  # ↳ Meldet keinen Erfolg ohne Abruf.
        return  # ↳ Ein abweichender Inhalt wird von dieser Ausnahmebehandlung nicht berührt.
    digest = verify_package(version, local, release, sums)  # ↳ Verbindet den lokalen Einzelbeleg mit der Summendatei und beiden GitHub-Werten.
    print(f"OK Windows-Prüfsummen · {version} · GitHub und Paketnachweis · {digest}")  # ↳ Unterscheidet die kleine Prüfung vom vollständigen Download.


def check_download():  # ↳ Definiert die Funktion check_download
    """Veröffentlichte ZIP streamen, ohne Dateien zu speichern oder auszuführen."""  # ↳ Ergänzt check_download um """Veröffentlichte ZIP streamen…
    proof = published_proof(json.loads((ROOT / "docs/Hofgarten/Pruefstand.json").read_text(encoding="utf-8")))  # ↳ Setzt proof auf published_proof(json.loads((ROOT…
    version = proof["version"]  # ↳ Setzt version auf proof["version"]
    tag = "release-" + version  # ↳ Setzt tag auf "release-" + version
    package = f"paket-{version}-windows-x64"  # ↳ Setzt package auf f"paket-{version}-windows-x64"
    name = f"Bloom-Prosper-{version}-Windows-x64.zip"  # ↳ Setzt name auf f"Bloom-Prosper-{version}-Windows-…
    with open_public(f"https://api.github.com/repos/{REPO}/releases/latest") as response:  # ↳ Begrenzt die Lebensdauer von open_public(f"https://api.github.com/repos/{REPO…
        release = json.load(response)  # ↳ Setzt release auf json.load(response)
    if release["tag_name"] != tag or release["draft"] or release["prerelease"]:  # ↳ Prüft die Bedingung release["tag_name"] != tag or release["draft"]…
        raise ValueError(f"Aktuelle Veröffentlichung weicht vom Prüfstand {tag} ab")  # ↳ Bricht mit ValueError(f"Aktuelle Veröffentlichung weicht… ab.
    notes = set(md for md, _ in LINK.findall(release["body"]))  # ↳ Setzt notes auf set(md for md, _ in…
    raw = f"https://raw.githubusercontent.com/{REPO}/refs/tags/{package}/"  # ↳ Setzt raw auf f"https://raw.githubusercontent.co…
    blob = f"https://github.com/{REPO}/blob/{package}/"  # ↳ Setzt blob auf f"https://github.com/{REPO}/blob/{…
    assets = f"https://github.com/{REPO}/releases/download/{tag}/"  # ↳ Setzt assets auf f"https://github.com/{REPO}/releas…
    # Large archives and their checksum can both live on the release.
    # Older releases point to a separate, immutable package tag.
    options = [raw + name, assets + name]  # ↳ Setzt options auf [raw + name, assets + name]
    download = next((url for url in options if url in notes), None)  # ↳ Setzt download auf next((url for url in options if…
    checksum = "SHA256SUMS.txt"  # ↳ Setzt checksum auf "SHA256SUMS.txt"
    if assets + checksum in notes:  # ↳ Prüft die Bedingung assets + checksum in notes
        source = assets + checksum  # ↳ Setzt source auf assets + checksum
        attached = {a["browser_download_url"] for a in release.get("assets", []) if a.get("state") == "uploaded"}  # ↳ Setzt attached auf {a["browser_download_url"] for a…
        if download != assets + name or not {download, source} <= attached:  # ↳ Prüft die Bedingung download != assets + name or not {download…
            raise ValueError("Windows-Archiv oder Prüfsumme fehlt am Release-Tag")  # ↳ Bricht mit ValueError("Windows-Archiv oder Prüfsumme fehlt… ab.
    elif notes.intersection({prefix + checksum for prefix in (blob, raw)}):  # ↳ Prüft die Bedingung notes.intersection({prefix + checksum for…
        source = raw + checksum  # ↳ Setzt source auf raw + checksum
    else:  # ↳ Verarbeitet den übrigen Fall.
        source = None  # ↳ Setzt source auf None
    if not download or not source:  # ↳ Prüft die Bedingung not download or not source
        raise ValueError("Windows-Link oder Prüfsummenlink fehlt in den Versionshinweisen")  # ↳ Bricht mit ValueError("Windows-Link oder Prüfsummenlink… ab.
    with open_public(source) as response:  # ↳ Begrenzt die Lebensdauer von open_public(source) as response
        checksum_bytes = response.read()  # ↳ Bewahrt die Bytes für den Vergleich mit dem GitHub-Anhang.
        checksums = checksum_bytes.decode().splitlines()  # ↳ Setzt checksums auf response.read().decode().splitline…
    path = archive_path(proof)  # ↳ Bindet den Download an einen passenden Windows-Einzelbeleg.
    if path is None:  # ↳ Bei älteren Veröffentlichungen darf der Linux-Export nicht als Ersatz dienen.
        raise ValueError("Kein versionsgebundener Windows-Nachweis für " + version)  # ↳ Vermeidet eine irreführende Meldung über abweichende Summen.
    local = (ROOT / path).read_text(encoding="utf-8")  # ↳ Liest die Prüfsumme für genau dieses Paket.
    if tuple(map(int, version.split("."))) >= (1, 3, 0, 0):  # ↳ Seit 1.3 gehört zu jeder Ausgabe der eigene Windows-Lauf.
        verify_package(version, local, release, checksum_bytes)  # ↳ Der Vollabruf verlangt dieselbe Bindung wie die kleine Hauptzweigprüfung.
    digest = hashlib.sha256()  # ↳ Setzt digest auf hashlib.sha256()
    with open_public(download) as response:  # ↳ Begrenzt die Lebensdauer von open_public(download) as response
        for block in iter(lambda: response.read(1024 * 1024), b""):  # ↳ Steuert die Schleife mit block in iter(lambda: response.read(1024 *…
            digest.update(block)  # ↳ Ruft digest.update auf.
    value = digest.hexdigest()  # ↳ Setzt value auf digest.hexdigest()
    if f"{value}  {name}" not in checksums or f"SHA256 {value} {name}" not in local.splitlines():  # ↳ Prüft die Bedingung f"{value} {name}" not in checksums or f"SHA256…
        raise ValueError("Windows-Download, Prüfsummendatei und lokaler Paketnachweis weichen ab")  # ↳ Bricht mit ValueError("Windows-Download, Prüfsummendatei… ab.
    print(f"OK · {name} · SHA-256 {value}")  # ↳ Gibt f"OK · {name} · SHA-256 {value}" aus.


def main():  # ↳ Definiert die Funktion main
    parser = argparse.ArgumentParser(description=__doc__)  # ↳ Setzt parser auf argparse.ArgumentParser(descriptio…
    parser.add_argument("--extern", action="store_true", help="Erreichbarkeit externer Seiten prüfen")  # ↳ Ruft parser.add_argument auf.
    parser.add_argument("--release", action="store_true", help="Aktuelle Windows-Prüfsummen und GitHub-Anhänge ohne ZIP-Download vergleichen")  # ↳ Die Ausgabe unterscheidet Netzfehler von Prüffehlern.
    parser.add_argument("--download", action="store_true", help="Aktuelle Windows-ZIP abrufen und SHA-256 prüfen")  # ↳ Ruft parser.add_argument auf.
    args = parser.parse_args()  # ↳ Setzt args auf parser.parse_args()
    from bestand import explain_failures, show_history_hint  # ↳ Erklärt Abbrüche durch einen flachen Klon oder abweichende Freigabe-Tags.
    explain_failures()  # ↳ Gilt für Abbrüche der Seitenprüfung, etwa beim Lesen des Archivstands.
    files = markdown_files()  # ↳ Setzt files auf markdown_files()
    errors = [(name, n, msg) for name in sorted(files)  # ↳ Setzt errors auf [(name, n, msg) for name in…
              for n, msg in check_page(ROOT / name, public=name in PAGES)]  # ↳ Steuert die Schleife mit n, msg in check_page(ROOT / name, public=name…
    for name, n, msg in errors:  # ↳ Steuert die Schleife mit name, n, msg in errors
        print(f"{name}:{n} {msg}")  # ↳ Gibt f"{name}:{n} {msg}" aus.
    if errors:  # ↳ Prüft die Bedingung errors
        return 1  # ↳ Liefert 1
    print(f"OK · Interne Links auf {len(files)} Seiten · Überschriften, Bilder und Versionsverweise auf {len(PAGES)} Einstiegsseiten")  # ↳ Gibt f"OK · Interne Links auf {len(files)} Seiten ·… aus.
    failed = False  # ↳ Setzt failed auf False
    if args.extern:  # ↳ Prüft die Bedingung args.extern
        try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            for version, reason in windows_links():  # ↳ Steuert die Schleife mit version, reason in windows_links()
                print("GitHub-Veröffentlichung ·", version, reason)  # ↳ Nennt den betroffenen Quell-Tag mit Befund.
                failed = True  # ↳ Setzt failed auf True
        except (OSError, ValueError, KeyError, TypeError) as error:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
            print("GitHub-Veröffentlichungen prüfen ·", error)  # ↳ Gibt "GitHub-Veröffentlichungen prüfen ·", error aus.
            show_history_hint()  # ↳ Nennt einen flachen Klon oder abweichende Freigabe-Tags als mögliche Ursache.
            failed = True  # ↳ Setzt failed auf True
        for address in external_links():  # ↳ Steuert die Schleife mit address in external_links()
            try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
                with open_public(address) as response:  # ↳ Begrenzt die Lebensdauer von open_public(address) as response
                    if not response.read(1):  # ↳ Prüft die Bedingung not response.read(1)
                        raise ValueError("Leere Antwort")  # ↳ Bricht mit ValueError("Leere Antwort") ab.
                    url = urlsplit(address)  # ↳ Setzt url auf urlsplit(address)
                    if url.hostname == "github.com" and url.path.endswith(".md") and url.fragment:  # ↳ Prüft die Bedingung url.hostname == "github.com" and…
                        fragment = unquote(url.fragment)  # ↳ Setzt fragment auf unquote(url.fragment)
                        if f'id="user-content-{fragment}"'.encode() not in response.read():  # ↳ Prüft die Bedingung f'id="user-content-{fragment}"'.encode() not in…
                            raise ValueError("Abschnitt auf GitHub fehlt")  # ↳ Bricht mit ValueError("Abschnitt auf GitHub fehlt") ab.
                    print(response.status, address)  # ↳ Gibt response.status, address aus.
            except (OSError, ValueError) as error:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
                failed = True  # ↳ Setzt failed auf True
                print("Prüfen ·", address, error)  # ↳ Gibt "Prüfen ·", address, error aus.
    if args.release and not args.download:  # ↳ Die vollständige Prüfung deckt die Metadaten bereits ab.
        try:  # ↳ Gibt einen lesbaren Fehler für abweichende oder unvollständige Nachweise aus.
            check_release()  # ↳ Fordert ausschließlich die kleine Summendatei und die Metadaten an.
        except (OSError, ValueError, KeyError, TypeError, subprocess.CalledProcessError) as error:  # ↳ Lokale Fehler und abweichende Inhalte sind verbindlich.
            print("Windows-Prüfsummen prüfen ·", error)  # ↳ Zeigt den konkreten Grund.
            return 1  # ↳ Bricht bei widersprüchlichen Belegen ab.
    if args.download:  # ↳ Prüft die Bedingung args.download
        try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            check_download()  # ↳ Ruft check_download auf.
        except (OSError, ValueError, KeyError, TypeError, subprocess.CalledProcessError) as error:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
            print("Download prüfen ·", error)  # ↳ Gibt "Download prüfen ·", error aus.
            show_history_hint()  # ↳ Der Prüfstand wird mit dem Quell-Tag verglichen, ein veralteter Tag zeigt sich hier.
            return 1  # ↳ Liefert 1
    return int(failed)  # ↳ Liefert int(failed)


if __name__ == "__main__":  # ↳ Prüft die Bedingung __name__ == "__main__"
    raise SystemExit(main())  # ↳ Bricht mit SystemExit(main()) ab.
