"""Lesender Vergleich nach git fetch origin --tags. Kein Checkout oder Netzaufruf."""  # ↳ Ergänzt den aktuellen Ausdruck um """Lesender Vergleich nach git…
import argparse  # ↳ Bindet argparse ein.
import re  # ↳ Bindet re ein.
import subprocess  # ↳ Bindet subprocess ein.
import sys  # ↳ Bindet sys ein.

from bestand import ROOT, git, rev  # ↳ Bindet bestand import ROOT, git, rev ein.


def read(path):  # ↳ Definiert die Funktion read
    return (ROOT / path).read_text(encoding="utf-8-sig")  # ↳ Liefert (ROOT / path).read_text(encoding="utf-8-sig")


class History:
    """Ein lesender Durchlauf für alle Vorgänger des geprüften Stands, einschließlich beider Eltern bei Merges."""
    def __init__(self, head):
        self.parents = {}
        for line in git("rev-list", "--parents", head).decode().splitlines():
            commit, *parents = line.split()
            self.parents[commit] = parents

    def valid(self, ref):
        # Fremde oder abgetrennte Zweige wie bisher einzeln gegen Git prüfen.
        return bool(re.fullmatch(r"[a-f0-9]{40}|[a-f0-9]{64}", ref)) and (ref in self.parents or rev(ref) == ref)

    def ancestor(self, start, end):
        if start not in self.parents or end not in self.parents:
            return git("merge-base", start, end).decode().strip() == start
        todo, seen = [end], set()
        while todo:
            current = todo.pop()
            if current == start:
                return True
            if current not in seen:
                seen.add(current)
                todo.extend(self.parents[current])
        return False


def inspect():  # ↳ Definiert die Funktion inspect
    from arbeitsplan import RUNTIME, STAND, changed  # ↳ Bindet arbeitsplan import RUNTIME, STAND, changed ein.
    from dokulinks import PAGES, check_page, published_proof  # ↳ Bindet dokulinks import PAGES, check_page… ein.

    head = rev("HEAD")  # ↳ Setzt head auf rev("HEAD")
    history = History(head)
    remote = rev("refs/remotes/origin/main")  # ↳ Setzt remote auf rev("refs/remotes/origin/main")
    branch = git("branch", "--show-current").decode().strip() or "HEAD ohne Zweig"  # ↳ Setzt branch auf git("branch"…
    ahead, behind = git("rev-list", "--left-right", "--count", head + "..." + remote).split()  # ↳ Ergänzt inspect um ahead, behind = git("rev-list"…
    dirty = bool(git("status", "--porcelain", "--untracked-files=normal"))  # ↳ Setzt dirty auf bool(git("status", "--porcelain"…
    print(f"{branch} {head[:12]} · origin/main {remote[:12]}")  # ↳ Gibt f"{branch} {head[:12]} · origin/main… aus.
    print(f"{int(ahead)} voraus · {int(behind)} zurück · Arbeitsbaum",  # ↳ Gibt f"{int(ahead)} voraus · {int(behind)} zurück ·… aus.
          "geändert" if dirty else "sauber")  # ↳ Ergänzt inspect um "geändert" if dirty else "sauber")
    issues = []  # ↳ Setzt issues auf []
    if branch != "main" or head != remote or dirty:  # ↳ Prüft die Bedingung branch != "main" or head != remote or dirty
        issues.append("Arbeitsstand weicht von einem sauberen main ab")  # ↳ Ruft issues.append auf.

    version = STAND["version"]  # ↳ Setzt version auf STAND["version"]
    if not re.fullmatch(r"\d+(?:\.\d+){3}", version):  # ↳ Prüft die Bedingung not re.fullmatch(r"\d+(?:\.\d+){3}", version)
        raise ValueError("Versionsnummer im Prüfstand ungültig")  # ↳ Bricht mit ValueError("Versionsnummer im Prüfstand… ab.
    print("Dokumentierter Prüfstand", version)  # ↳ Gibt "Dokumentierter Prüfstand", version aus.
    for path, pattern in (  # ↳ Steuert die Schleife mit path, pattern in
        ("native/Tal/project.godot", r'^config/version="([^"]+)"'),  # ↳ Ergänzt inspect um ("native/Tal/project.godot"…
        ("native/TalTests/Build-Weitental.ps1", r"^\$release='Bloom-Prosper-([\d.]+)-Windows-x64'"),  # ↳ Ergänzt inspect um ("native/TalTests/Build-Weitental.ps…
        ("FEATURE_REGISTRY.md", r"^# .*Anforderungsregister ([\d.]+)"),  # ↳ Ergänzt inspect um ("FEATURE_REGISTRY.md", r"^#…
        ("docs/Weitental2/TESTING.md", r"^# ([\d.]+) "),  # ↳ Ergänzt inspect um ("docs/Weitental2/TESTING.md", r"^#…
        ("PROJECT_STATUS.md", r"^- \*\*Prüfstand (\d+(?:\.\d+){3})\.\*\*"),  # ↳ Ergänzt inspect um ("PROJECT_STATUS.md", r"^-…
        ("CHANGELOG.md", r"^## ([\d.]+) "),  # ↳ Ergänzt inspect um ("CHANGELOG.md", r"^## ([\d.]+) "),
    ):  # ↳ Ende von inspect
        match = re.search(pattern, read(path), re.MULTILINE)  # ↳ Setzt match auf re.search(pattern, read(path)…
        if not match or match[1] != version:  # ↳ Prüft die Bedingung not match or match[1] != version
            issues.append(path + " · " + (match[1] if match else "Version fehlt"))  # ↳ Ruft issues.append auf.

    base, code, results = (STAND[key] for key in ("base", "code", "results"))  # ↳ Ergänzt inspect um base, code, results = (STAND[key]…
    chain = [base, code, results, head]  # ↳ Setzt chain auf [base, code, results, head]
    earlier = [STAND["baseline"], *STAND.get("archives", [])] if "baseline" in STAND else []  # ↳ Setzt earlier auf [STAND["baseline"]…
    chain[1:1] = [run[key] for run in earlier for key in ("code", "results")]  # ↳ Setzt chain[1:1] auf [run[key] for run in earlier for…
    for ref in chain[:-1]:  # ↳ Steuert die Schleife mit ref in chain[:-1]
        if not history.valid(ref):  # ↳ Prüft die Bedingung not re.fullmatch(r"[a-f0-9]{40}|[a-f0-9]{64}"…
            raise ValueError("Ungültiger Commit im Prüfstand")  # ↳ Bricht mit ValueError("Ungültiger Commit im Prüfstand") ab.
    print(f"Spielcode {code[:12]} · Ergebnisse {results[:12]} · {STAND['report']}")  # ↳ Gibt f"Spielcode {code[:12]} · Ergebnisse… aus.
    for start, end in zip(chain, chain[1:]):  # ↳ Steuert die Schleife mit start, end in zip(chain, chain[1:])
        if not history.ancestor(start, end):  # ↳ Prüft die Bedingung git("merge-base", start, end).decode().strip()…
            issues.append(f"{start[:12]} ist kein Vorfahr von {end[:12]}")  # ↳ Ruft issues.append auf.
    public = published_proof(STAND)  # ↳ Setzt public auf published_proof(STAND)
    published = public["version"]  # ↳ Setzt published auf public["version"]
    if published != version:  # ↳ Prüft die Bedingung published != version
        print(f"In Entwicklung · {version} · veröffentlichte Windows-Ausgabe {published}")  # ↳ Gibt f"In Entwicklung · {version} · veröffentlichte… aus.
    elif public is not STAND:  # ↳ Prüft die Bedingung public is not STAND
        print(f"In Entwicklung über {published} · Freigabelauf {public['code'][:12]} im Archiv · Versionssprung mit dem nächsten Windows-Lauf")  # ↳ Gibt f"In Entwicklung über {published} ·… aus.
    tag = "refs/tags/release-" + published  # ↳ Setzt tag auf "refs/tags/release-" + published
    if git("tag", "--list", "release-" + published):  # ↳ Prüft die Bedingung git("tag", "--list", "release-" + published)
        release = rev(tag)  # ↳ Setzt release auf rev(tag)
        print("Quell-Tag", tag, release[:12])  # ↳ Gibt "Quell-Tag", tag, release[:12] aus.
        if not history.ancestor(public["results"], release):  # ↳ Prüft die Bedingung git("merge-base", public["results"]…
            issues.append("Quell-Tag enthält den Ergebnisstand nicht")  # ↳ Ruft issues.append auf.
        if not history.ancestor(release, head):  # ↳ Prüft die Bedingung git("merge-base", release…
            issues.append("Quell-Tag liegt außerhalb der aktuellen Entwicklungslinie")  # ↳ Ruft issues.append auf.
        elif release != head:  # ↳ Prüft die Bedingung release != head
            count = git("rev-list", "--count", release + ".." + head).decode().strip()  # ↳ Setzt count auf git("rev-list", "--count"…
            print(f"Weitere Commits seit dem Quell-Tag · {count} · git diff --stat {tag}..HEAD")  # ↳ Gibt f"Weitere Commits seit dem Quell-Tag · {count}… aus.
    else:  # ↳ Verarbeitet den übrigen Fall.
        issues.append("Quell-Tag fehlt lokal · " + tag)  # ↳ Ruft issues.append auf.

    delta = sorted(p for p in changed(code) if p.startswith(RUNTIME) or p.endswith(".cs"))  # ↳ Setzt delta auf sorted(p for p in changed(code)…
    if delta:  # ↳ Prüft die Bedingung delta
        issues.append(f"{len(delta)} Spiel- oder Testdateien seit {code[:12]} geändert")  # ↳ Ruft issues.append auf.
        for path in delta[:8]:  # ↳ Steuert die Schleife mit path in delta[:8]
            print("  ", path)  # ↳ Gibt " ", path aus.
    report = STAND["report"].rstrip("/") + "/"  # ↳ Setzt report auf STAND["report"].rstrip("/") + "/"
    used = set()  # ↳ Setzt used auf set()
    for prior, run in zip(earlier, [*earlier[1:], STAND]):  # ↳ Steuert die Schleife mit prior, run in zip(earlier, [*earlier[1:]…
        extra = {report + name for name in run["supplement"]}  # ↳ Setzt extra auf {report + name for name in…
        if used.intersection(extra) or len(extra) != len(run["supplement"]):  # ↳ Prüft die Bedingung used.intersection(extra) or len(extra) !=…
            issues.append("Nachweis mehr als einem Prüflauf zugeordnet")  # ↳ Ruft issues.append auf.
        if set(run.get("parallel", {})).difference(run["supplement"]):  # ↳ Prüft die Bedingung set(run.get("parallel"…
            issues.append("Fremder Nachweis ohne Zuordnung zum Prüflauf")  # ↳ Ruft issues.append auf.
        used.update(extra)  # ↳ Ruft used.update auf.
        delta = set(git("diff", "--name-only", prior["results"], run["results"], "--", report).decode().splitlines())  # ↳ Setzt delta auf set(git("diff", "--name-only"…
        if delta != extra or not extra:  # ↳ Prüft die Bedingung delta != extra or not extra
            issues.append("Abweichung zwischen ergänzenden Proben und ursprünglichen Nachweisen")  # ↳ Ruft issues.append auf.
        for path in extra & delta:  # ↳ Steuert die Schleife mit path in extra & delta
            origin = run.get("parallel", {}).get(path[len(report):], run)  # ↳ Setzt origin auf run.get("parallel"…
            if origin is not run:  # ↳ Prüft die Bedingung origin is not run
                # A sibling branch has no ordering relative to the earlier batch.
                # Require the actual log and both commits to belong to the joint history.
                for start, end in [(origin["code"], origin["results"]), (origin["results"], run["results"])]:  # ↳ Steuert die Schleife mit start, end in [(origin["code"]…
                    if (not history.valid(start)  # ↳ Prüft die Bedingung (not re.fullmatch(r"[a-f0-9]{40}|[a-f0-9]{64}"…
                            or not history.ancestor(start, end)):  # ↳ Ergänzt inspect um or git("merge-base", start…
                        issues.append("Abweichende Herkunft · " + path)  # ↳ Ruft issues.append auf.
                if git("rev-parse", origin["results"] + ":" + path) != git("rev-parse", run["results"] + ":" + path):  # ↳ Prüft die Bedingung git("rev-parse", origin["results"] + ":" +…
                    issues.append("Abweichender Inhalt · " + path)  # ↳ Ruft issues.append auf.
            if not (ROOT / path).is_file() or "Spielcode " + origin["code"] not in read(path).splitlines():  # ↳ Prüft die Bedingung not (ROOT / path).is_file() or "Spielcode " +…
                issues.append("Spielcode im ergänzenden Nachweis fehlt · " + path)  # ↳ Ruft issues.append auf.
    if not (ROOT / report / "Windows-Archiv.txt").is_file():  # ↳ Prüft die Bedingung not (ROOT / report /…
        issues.append("Paketnachweis fehlt · " + report)  # ↳ Ruft issues.append auf.
    if any(p.startswith(report) for p in changed(results)):  # ↳ Prüft die Bedingung any(p.startswith(report) for p in…
        issues.append("Nachweise seit dem Ergebnis-Commit geändert · " + report)  # ↳ Ruft issues.append auf.
    for name in PAGES:  # ↳ Steuert die Schleife mit name in PAGES
        issues.extend(f"{name}:{line} {msg}" for line, msg in check_page(ROOT / name))  # ↳ Ruft issues.extend auf.
    for issue in issues:  # ↳ Steuert die Schleife mit issue in issues
        print("Prüfen ·", issue)  # ↳ Gibt "Prüfen ·", issue aus.
    if not issues:  # ↳ Prüft die Bedingung not issues
        print("Standvergleich ohne Abweichung. Spieltests und Paketprüfung separat ausführen.")  # ↳ Gibt "Standvergleich ohne Abweichung. Spieltests und… aus.
    return issues  # ↳ Liefert issues


def package_checks():
    """Sechs unverändernde Prüfungen aus dem Projektstamm. Der erste Fehler stoppt die Folge."""
    python = [sys.executable, "-B"]
    for command in (
        [*python, "native/Tools/registry.py", "--check"],
        [*python, "native/Tools/check_registry.py"],
        ["node", "docs/Hofgarten/register-test.cjs"],
        [*python, "native/Tools/dokulinks.py"],
        [*python, "native/Tools/quellblick.py", "--check"],
        [*python, "native/Tools/Betriebsvergleich/bericht.py", "--check"],
    ):
        print("Prüfe ·", *command, flush=True)
        subprocess.run(command, cwd=ROOT, check=True)


def main():  # ↳ Definiert die Funktion main
    parser = argparse.ArgumentParser(description=__doc__)  # ↳ Setzt parser auf argparse.ArgumentParser(descriptio…
    parser.add_argument("--streng", action="store_true", help="Bei Abweichungen mit Status 1 enden")  # ↳ Ruft parser.add_argument auf.
    parser.add_argument("--paket", action="store_true", help="Zuerst Register, HTML, Links, Dateiverzeichnis und Betriebsvergleich prüfen")
    args = parser.parse_args()  # ↳ Setzt args auf parser.parse_args()
    try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
        if args.paket:
            package_checks()
        issues = inspect()  # ↳ Setzt issues auf inspect()
    except (OSError, KeyError, ValueError, TypeError, subprocess.CalledProcessError) as error:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
        print("Standvergleich unvollständig ·", error, file=sys.stderr)  # ↳ Gibt "Standvergleich unvollständig ·", error… aus.
        return 2  # ↳ Liefert 2
    return int(args.streng and bool(issues))  # ↳ Liefert int(args.streng and bool(issues))


if __name__ == "__main__":  # ↳ Prüft die Bedingung __name__ == "__main__"
    sys.exit(main())  # ↳ Ruft sys.exit auf.
