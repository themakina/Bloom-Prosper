#!/usr/bin/env python3
"""Gleichlauf und Rechenzeit der Spielsimulation unter mehreren .NET-Laufzeiten (nur Linux).

Die Langzeitprobe (native/Tools/Langzeit) entsteht aus einem Commit zweimal: mit dem Zielframework
des Projekts und mit net8.0 und C# 12 aus denselben Quellen. Die net8.0-Fassung läuft unverändert
unter jeder gefundenen Laufzeit ab .NET 8 (`dotnet exec --fx-version`), die Zielfassung unter der
neuesten Laufzeit ihrer Hauptversion. Verglichen wird die Prüfsumme des Spielstands ohne Kompression
(`state`): Gleiche Eingaben müssen auf jeder Laufzeit denselben Spielstand ergeben. Die Prüfsumme der
Spielstanddatei (`sha256`, Spalte Datei) enthält den Brotli-Strom und darf je Laufzeit abweichen. Dazu
kommen Median und Spannweite der Rechenzeit (Summe der fünf Höfe), die Dauer des ganzen Prozesses und
der höchste Arbeitsspeicher je Laufzeit.

    python3 -B native/Tools/laufzeitvergleich.py --dotnet /usr/lib/dotnet --dotnet /home/user/tools/dotnet11 \\
        [--jahre 50] [--wiederholungen 3] [--commit HEAD]

Gebaut wird mit dem `dotnet` im Pfad, das zur global.json passt. Nutzt der Quellstand Sprachmittel
nach C# 12, lässt sich die net8.0-Fassung nicht übersetzen, das Werkzeug bricht dann mit Hinweis ab.
Exit 0 bei Gleichlauf, 1 bei abweichendem Spielstand, 2 bei Bau- oder Laufzeitfehlern.
"""
import argparse
import hashlib
import io
import json
import os
import re
import statistics
import subprocess
import sys
import tarfile
import tempfile
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
TEILE = ["global.json", "native/Directory.Build.props", "native/Core", "native/TalCore", "native/Tools/Langzeit"]
UMGEBUNG = dict(os.environ, DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1")


def fehler(text):
    print(text, file=sys.stderr)
    raise SystemExit(2)


def auspacken(commit, ziel):
    archiv = subprocess.run(["git", "-C", str(ROOT), "archive", "--format=tar", commit, *TEILE],
                            check=True, capture_output=True).stdout
    with tarfile.open(fileobj=io.BytesIO(archiv)) as tar:
        tar.extractall(ziel, filter="data")


def bauen(quelle, ausgabe):
    r = subprocess.run(["dotnet", "build", str(quelle / "native/Tools/Langzeit/Langzeit.csproj"), "-c", "Release",
                        "-o", str(ausgabe), "-nologo", "-v", "q"], capture_output=True, text=True, env=UMGEBUNG)
    if r.returncode:
        fehler("Übersetzung fehlgeschlagen in " + str(quelle) + "\n" + "\n".join(r.stdout.splitlines()[-15:]))
    return ausgabe / "Langzeit.dll"


def laufzeiten(wurzeln):
    gefunden = []
    for wurzel in wurzeln:
        r = subprocess.run([str(Path(wurzel) / "dotnet"), "--list-runtimes"], capture_output=True, text=True,
                           env=dict(UMGEBUNG, DOTNET_ROOT=wurzel))
        for zeile in r.stdout.splitlines():
            m = re.match(r"Microsoft\.NETCore\.App (\d+)\.(\d+)\.(\d+) \[", zeile)
            if m and int(m.group(1)) >= 8:
                gefunden.append((wurzel, f"{m.group(1)}.{m.group(2)}.{m.group(3)}"))
    if not gefunden:
        fehler("Keine Laufzeit ab .NET 8 unter " + ", ".join(wurzeln))
    return sorted(set(gefunden), key=lambda x: tuple(int(t) for t in x[1].split(".")))


def lauf(wurzel, version, dll, jahre):
    with tempfile.TemporaryFile() as ausgabe:
        beginn = time.monotonic()
        prozess = subprocess.Popen([str(Path(wurzel) / "dotnet"), "exec", "--fx-version", version, str(dll), str(jahre)],
                                   stdout=ausgabe, stderr=subprocess.STDOUT, env=dict(UMGEBUNG, DOTNET_ROOT=wurzel))
        _, status, nutzung = os.wait4(prozess.pid, 0)
        prozess.returncode = os.waitstatus_to_exitcode(status)
        wand = time.monotonic() - beginn
        ausgabe.seek(0)
        text = ausgabe.read().decode("utf-8", "replace")
    if prozess.returncode:
        fehler(f"Langzeitprobe unter {version} endete mit {prozess.returncode}\n" + "\n".join(text.splitlines()[-10:]))
    hoefe = [json.loads(z) for z in text.splitlines() if z.startswith("{")]
    if not hoefe or any("state" not in h for h in hoefe):
        fehler("Die Langzeitprobe meldet keine Prüfsumme des Spielstands (state).")
    # ru_maxrss steht unter Linux in KiB.
    return hoefe, wand, nutzung.ru_maxrss / 1024


def main():
    teile = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    teile.add_argument("--dotnet", action="append", required=True, help="Wurzel einer .NET-Installation, mehrfach")
    teile.add_argument("--jahre", type=int, default=50)
    teile.add_argument("--wiederholungen", type=int, default=3)
    teile.add_argument("--commit", default="HEAD")
    args = teile.parse_args()
    if not hasattr(os, "wait4"):
        fehler("Das Werkzeug misst den Arbeitsspeicher über wait4 und läuft nur unter Linux.")
    commit = subprocess.run(["git", "-C", str(ROOT), "rev-parse", args.commit], check=True, capture_output=True,
                            text=True).stdout.strip()
    with tempfile.TemporaryDirectory(prefix="laufzeitvergleich-") as tmp:
        tmp = Path(tmp)
        ziel, alt = tmp / "ziel", tmp / "net8"
        for ordner in (ziel, alt):
            auspacken(commit, ordner)
        props = alt / "native/Directory.Build.props"
        text = props.read_text(encoding="utf-8")
        m = re.search(r"<TargetFramework>net(\d+)\.0</TargetFramework>", text)
        if not m:
            fehler("Zielframework in native/Directory.Build.props nicht gefunden.")
        haupt = int(m.group(1))
        props.write_text(re.sub(r"<LangVersion>\d+</LangVersion>", "<LangVersion>12</LangVersion>",
                                text.replace(m.group(0), "<TargetFramework>net8.0</TargetFramework>")), encoding="utf-8")
        dll_ziel, dll_alt = bauen(ziel, tmp / "aus-ziel"), bauen(alt, tmp / "aus-net8")
        gefunden = laufzeiten(args.dotnet)
        varianten = [(f"net8.0 unter {v}", w, v, dll_alt) for w, v in gefunden]
        eigene = [x for x in gefunden if x[1].split(".")[0] == str(haupt)]
        if eigene:
            varianten.append((f"net{haupt}.0 unter {eigene[-1][1]}", eigene[-1][0], eigene[-1][1], dll_ziel))
        print(f"Commit {commit[:12]} · {args.jahre} Jahre · {args.wiederholungen} Wiederholungen · "
              f"{len(varianten)} Fassungen, abwechselnd")
        messung = {name: [] for name, *_ in varianten}
        for _ in range(args.wiederholungen):
            for name, wurzel, version, dll in varianten:
                messung[name].append(lauf(wurzel, version, dll, args.jahre))
        stand, dateien = {}, set()
        print("Fassung | Rechenzeit Median (Spanne) | Prozess | Arbeitsspeicher | Spielstand | Datei")
        for name, laeufe in messung.items():
            rechnen = [sum(h["elapsedMs"] for h in hoefe) / 1000 for hoefe, _, _ in laeufe]
            zustaende = {tuple(h["state"] for h in hoefe) for hoefe, _, _ in laeufe}
            datei = {tuple(h["sha256"] for h in hoefe) for hoefe, _, _ in laeufe}
            dateien |= {h["sha256"] for hoefe, _, _ in laeufe for h in hoefe}
            stand[name] = zustaende
            kurz = hashlib.sha256("".join(next(iter(zustaende))).encode()).hexdigest()[:12]
            kurzdatei = hashlib.sha256("".join(next(iter(datei))).encode()).hexdigest()[:12]
            print(f"{name} | {statistics.median(rechnen):.1f} s ({min(rechnen):.1f}–{max(rechnen):.1f}) | "
                  f"{statistics.median(w for _, w, _ in laeufe):.1f} s | {max(s for _, _, s in laeufe):.0f} MiB | "
                  f"{kurz}{'' if len(zustaende) == 1 else ' · wechselnd'} | "
                  f"{kurzdatei}{'' if len(datei) == 1 else ' · wechselnd'}")
        alle = set().union(*stand.values())
        hoefe = len(next(iter(alle)))
        if len(alle) == 1:
            print(f"Gleichlauf · ja · {hoefe} Höfe je Lauf, {sum(len(x) for x in messung.values())} Läufe mit demselben "
                  f"Spielstand · {len(dateien)} verschiedene Dateiprüfsummen durch Brotli")
            return 0
        print("Gleichlauf · nein · abweichender Spielstand in " +
              ", ".join(name for name, z in stand.items() if z != stand[varianten[0][0]]))
        return 1


if __name__ == "__main__":
    sys.exit(main())
