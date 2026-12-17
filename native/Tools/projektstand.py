"""Lesender Vergleich nach git fetch origin --tags. Kein Checkout oder Netzaufruf."""
import argparse
import re
import subprocess
import sys

from bestand import ROOT, git, rev


def read(path):
    return (ROOT / path).read_text(encoding="utf-8-sig")


def inspect():
    from arbeitsplan import RUNTIME, STAND, changed
    from dokulinks import PAGES, check_page, published_proof

    head = rev("HEAD")
    remote = rev("refs/remotes/origin/main")
    branch = git("branch", "--show-current").decode().strip() or "HEAD ohne Zweig"
    ahead, behind = git("rev-list", "--left-right", "--count", head + "..." + remote).split()
    dirty = bool(git("status", "--porcelain", "--untracked-files=normal"))
    print(f"{branch} {head[:12]} · origin/main {remote[:12]}")
    print(f"{int(ahead)} voraus · {int(behind)} zurück · Arbeitsbaum",
          "geändert" if dirty else "sauber")
    issues = []
    if branch != "main" or head != remote or dirty:
        issues.append("Arbeitsstand weicht von einem sauberen main ab")

    version = STAND["version"]
    if not re.fullmatch(r"\d+(?:\.\d+){3}", version):
        raise ValueError("Versionsnummer im Prüfstand ungültig")
    print("Dokumentierter Prüfstand", version)
    for path, pattern in (
        ("native/Tal/project.godot", r'^config/version="([^"]+)"'),
        ("native/TalTests/Build-Weitental.ps1", r"^\$release='Bloom-Prosper-([\d.]+)-Windows-x64'"),
        ("FEATURE_REGISTRY.md", r"^# .*Anforderungsregister ([\d.]+)"),
        ("docs/Weitental2/TESTING.md", r"^# ([\d.]+) "),
        ("PROJECT_STATUS.md", r"^- \*\*Prüfstand (\d+(?:\.\d+){3})\.\*\*"),
        ("CHANGELOG.md", r"^## ([\d.]+) "),
    ):
        match = re.search(pattern, read(path), re.MULTILINE)
        if not match or match[1] != version:
            issues.append(path + " · " + (match[1] if match else "Version fehlt"))

    base, code, results = (STAND[key] for key in ("base", "code", "results"))
    chain = [base, code, results, head]
    earlier = [STAND["baseline"], *STAND.get("archives", [])] if "baseline" in STAND else []
    chain[1:1] = [run[key] for run in earlier for key in ("code", "results")]
    for ref in chain[:-1]:
        if not re.fullmatch(r"[a-f0-9]{40}|[a-f0-9]{64}", ref) or rev(ref) != ref:
            raise ValueError("Ungültiger Commit im Prüfstand")
    print(f"Spielcode {code[:12]} · Ergebnisse {results[:12]} · {STAND['report']}")
    for start, end in zip(chain, chain[1:]):
        if git("merge-base", start, end).decode().strip() != start:
            issues.append(f"{start[:12]} ist kein Vorfahr von {end[:12]}")
    public = published_proof(STAND)
    published = public["version"]
    if published != version:
        print(f"In Entwicklung · {version} · veröffentlichte Windows-Ausgabe {published}")
    elif public is not STAND:
        print(f"In Entwicklung über {published} · Freigabelauf {public['code'][:12]} im Archiv · Versionssprung mit dem nächsten Windows-Lauf")
    tag = "refs/tags/release-" + published
    if git("tag", "--list", "release-" + published):
        release = rev(tag)
        print("Quell-Tag", tag, release[:12])
        if git("merge-base", public["results"], release).decode().strip() != public["results"]:
            issues.append("Quell-Tag enthält den Ergebnisstand nicht")
        if git("merge-base", release, head).decode().strip() != release:
            issues.append("Quell-Tag liegt außerhalb der aktuellen Entwicklungslinie")
        elif release != head:
            count = git("rev-list", "--count", release + ".." + head).decode().strip()
            print(f"Weitere Commits seit dem Quell-Tag · {count} · git diff --stat {tag}..HEAD")
    else:
        issues.append("Quell-Tag fehlt lokal · " + tag)

    delta = sorted(p for p in changed(code) if p.startswith(RUNTIME) or p.endswith(".cs"))
    if delta:
        issues.append(f"{len(delta)} Spiel- oder Testdateien seit {code[:12]} geändert")
        for path in delta[:8]:
            print("  ", path)
    report = STAND["report"].rstrip("/") + "/"
    used = set()
    for prior, run in zip(earlier, [*earlier[1:], STAND]):
        extra = {report + name for name in run["supplement"]}
        if used.intersection(extra) or len(extra) != len(run["supplement"]):
            issues.append("Nachweis mehr als einem Prüflauf zugeordnet")
        if set(run.get("parallel", {})).difference(run["supplement"]):
            issues.append("Fremder Nachweis ohne Zuordnung zum Prüflauf")
        used.update(extra)
        delta = set(git("diff", "--name-only", prior["results"], run["results"], "--", report).decode().splitlines())
        if delta != extra or not extra:
            issues.append("Abweichung zwischen ergänzenden Proben und ursprünglichen Nachweisen")
        for path in extra & delta:
            origin = run.get("parallel", {}).get(path[len(report):], run)
            if origin is not run:
                # A sibling branch has no ordering relative to the earlier batch.
                # Require the actual log and both commits to belong to the joint history.
                for start, end in [(origin["code"], origin["results"]), (origin["results"], run["results"])]:
                    if (not re.fullmatch(r"[a-f0-9]{40}|[a-f0-9]{64}", start) or rev(start) != start
                            or git("merge-base", start, end).decode().strip() != start):
                        issues.append("Abweichende Herkunft · " + path)
                if git("rev-parse", origin["results"] + ":" + path) != git("rev-parse", run["results"] + ":" + path):
                    issues.append("Abweichender Inhalt · " + path)
            if not (ROOT / path).is_file() or "Spielcode " + origin["code"] not in read(path).splitlines():
                issues.append("Spielcode im ergänzenden Nachweis fehlt · " + path)
    if not (ROOT / report / "Windows-Archiv.txt").is_file():
        issues.append("Paketnachweis fehlt · " + report)
    if any(p.startswith(report) for p in changed(results)):
        issues.append("Nachweise seit dem Ergebnis-Commit geändert · " + report)
    for name in PAGES:
        issues.extend(f"{name}:{line} {msg}" for line, msg in check_page(ROOT / name))
    for issue in issues:
        print("Prüfen ·", issue)
    if not issues:
        print("Standvergleich ohne Abweichung. Spieltests und Paketprüfung separat ausführen.")
    return issues


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--streng", action="store_true", help="Bei Abweichungen mit Status 1 enden")
    args = parser.parse_args()
    try:
        issues = inspect()
    except (OSError, KeyError, ValueError, TypeError, subprocess.CalledProcessError) as error:
        print("Standvergleich unvollständig ·", error, file=sys.stderr)
        return 2
    return int(args.streng and bool(issues))


if __name__ == "__main__":
    sys.exit(main())
