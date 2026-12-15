"""Prüft die gepflegten GitHub-Einstiegsseiten offline. Externe Ziele separat prüfen."""
from functools import lru_cache
from pathlib import Path
import re
from urllib.parse import unquote, urlsplit

ROOT = Path(__file__).resolve().parents[2]
PAGES = ("README.md", "WEITENTAL.md", "docs/Weitental2/SPIELTIPPS.md",
         "vorschau/README.md", "CHANGELOG.md", "PROJECT_STATUS.md", "ROADMAP.md",
         "BUILD_WINDOWS.md", "TESTING.md", "ARCHITECTURE.md", "BESTANDSSCHUTZ.md",
         "AGENTS.md", "DEVELOPMENT_STANDARDS.md")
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


def check_page(path):
    if not path.is_file():
        yield 0, "Seite fehlt"
        return
    seen = set()
    level = titles = 0
    version = None
    for number, line in lines(path):
        match = HEADING.match(line)
        if match:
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
        for md, img in LINK.findall(line):
            link = md or img
            url = urlsplit(link)
            report = re.search(r"(?:TESTING-|/release-)(\d+(?:\.\d+){2,3})(?:\.md|/)", url.path)
            if version and report and version != report[1]:
                yield number, "Falsche Version im Nachweis " + link
            if url.scheme or url.netloc:
                continue
            target = (path.parent / unquote(url.path)).resolve() if url.path else path
            if not target.is_relative_to(ROOT) or not target.exists():
                yield number, "Ziel fehlt " + link
            elif url.fragment and target.suffix == ".md":
                ids = {anchor(h[2]) for _, row in lines(target) if (h := HEADING.match(row))}
                if unquote(url.fragment) not in ids:
                    yield number, "Abschnitt fehlt " + link
    if titles != 1:
        yield 0, "Genau ein Seitentitel erwartet"


if __name__ == "__main__":
    errors = [(name, n, msg) for name in PAGES for n, msg in check_page(ROOT / name)]
    for name, n, msg in errors:
        print(f"{name}:{n} {msg}")
    if not errors:
        print(f"OK · {len(PAGES)} Seiten · Überschriften, interne Links und Versionsverweise")
    raise SystemExit(int(bool(errors)))
