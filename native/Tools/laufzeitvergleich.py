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
"""  # ↳ Ergänzt den aktuellen Ausdruck um """
import argparse  # ↳ Bindet argparse ein.
import hashlib  # ↳ Bindet hashlib ein.
import io  # ↳ Bindet io ein.
import json  # ↳ Bindet json ein.
import os  # ↳ Bindet os ein.
import re  # ↳ Bindet re ein.
import statistics  # ↳ Bindet statistics ein.
import subprocess  # ↳ Bindet subprocess ein.
import sys  # ↳ Bindet sys ein.
import tarfile  # ↳ Bindet tarfile ein.
import tempfile  # ↳ Bindet tempfile ein.
import time  # ↳ Bindet time ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.

ROOT = Path(__file__).resolve().parents[2]  # ↳ Setzt ROOT auf Path(__file__).resolve().parents[2…
TEILE = ["global.json", "native/Directory.Build.props", "native/Core", "native/TalCore", "native/Tools/Langzeit"]  # ↳ Setzt TEILE auf ["global.json"…
UMGEBUNG = dict(os.environ, DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1")  # ↳ Setzt UMGEBUNG auf dict(os.environ…


def fehler(text):  # ↳ Definiert die Funktion fehler
    print(text, file=sys.stderr)  # ↳ Gibt text, file=sys.stderr aus.
    raise SystemExit(2)  # ↳ Bricht mit SystemExit(2) ab.


def auspacken(commit, ziel):  # ↳ Definiert die Funktion auspacken
    importpfad = "native/Tools/Probe.props"  # ↳ Neuere Langzeitprojekte übernehmen den Verweis auf den Spielkern aus dieser Datei.
    teile = TEILE.copy()  # ↳ Verändert die gemeinsame Pfadliste beim zweiten Entpacken nicht.
    if subprocess.run(["git", "-C", str(ROOT), "cat-file", "-e", f"{commit}:{importpfad}"], stderr=subprocess.DEVNULL).returncode == 0:  # ↳ Frühere Stände ohne gemeinsamen Import bleiben vergleichbar.
        teile.append(importpfad)  # ↳ Nimmt die Importdatei aus genau dem geprüften Stand mit.
    archiv = subprocess.run(["git", "-C", str(ROOT), "archive", "--format=tar", commit, *teile],  # ↳ Setzt archiv auf subprocess.run(["git", "-C"…
                            check=True, capture_output=True).stdout  # ↳ Setzt check auf True, capture_output=True).stdout
    with tarfile.open(fileobj=io.BytesIO(archiv)) as tar:  # ↳ Begrenzt die Lebensdauer von tarfile.open(fileobj=io.BytesIO(archiv)) as tar
        tar.extractall(ziel, filter="data")  # ↳ Ruft tar.extractall auf.


def bauen(quelle, ausgabe):  # ↳ Definiert die Funktion bauen
    r = subprocess.run(["dotnet", "build", str(quelle / "native/Tools/Langzeit/Langzeit.csproj"), "-c", "Release",  # ↳ Setzt r auf subprocess.run(["dotnet"…
                        "-o", str(ausgabe), "-nologo", "-v", "q"], capture_output=True, text=True, env=UMGEBUNG)  # ↳ Ergänzt bauen um "-o", str(ausgabe), "-nologo"…
    if r.returncode:  # ↳ Prüft die Bedingung r.returncode
        fehler("Übersetzung fehlgeschlagen in " + str(quelle) + "\n" + "\n".join(r.stdout.splitlines()[-15:]))  # ↳ Ruft fehler auf.
    return ausgabe / "Langzeit.dll"  # ↳ Liefert ausgabe / "Langzeit.dll"


def laufzeiten(wurzeln):  # ↳ Definiert die Funktion laufzeiten
    gefunden = []  # ↳ Setzt gefunden auf []
    for wurzel in wurzeln:  # ↳ Steuert die Schleife mit wurzel in wurzeln
        r = subprocess.run([str(Path(wurzel) / "dotnet"), "--list-runtimes"], capture_output=True, text=True,  # ↳ Setzt r auf subprocess.run([str(Path(wurzel)…
                           env=dict(UMGEBUNG, DOTNET_ROOT=wurzel))  # ↳ Setzt env auf dict(UMGEBUNG…
        for zeile in r.stdout.splitlines():  # ↳ Steuert die Schleife mit zeile in r.stdout.splitlines()
            m = re.match(r"Microsoft\.NETCore\.App (\d+)\.(\d+)\.(\d+) \[", zeile)  # ↳ Setzt m auf re.match(r"Microsoft\.NETCore\.App…
            if m and int(m.group(1)) >= 8:  # ↳ Prüft die Bedingung m and int(m.group(1)) >= 8
                gefunden.append((wurzel, f"{m.group(1)}.{m.group(2)}.{m.group(3)}"))  # ↳ Ruft gefunden.append auf.
    if not gefunden:  # ↳ Prüft die Bedingung not gefunden
        fehler("Keine Laufzeit ab .NET 8 unter " + ", ".join(wurzeln))  # ↳ Ruft fehler auf.
    return sorted(set(gefunden), key=lambda x: tuple(int(t) for t in x[1].split(".")))  # ↳ Liefert sorted(set(gefunden), key=lambda x:…


def lauf(wurzel, version, dll, jahre):  # ↳ Definiert die Funktion lauf
    with tempfile.TemporaryFile() as ausgabe:  # ↳ Begrenzt die Lebensdauer von tempfile.TemporaryFile() as ausgabe
        beginn = time.monotonic()  # ↳ Setzt beginn auf time.monotonic()
        prozess = subprocess.Popen([str(Path(wurzel) / "dotnet"), "exec", "--fx-version", version, str(dll), str(jahre)],  # ↳ Setzt prozess auf subprocess.Popen([str(Path(wurzel)…
                                   stdout=ausgabe, stderr=subprocess.STDOUT, env=dict(UMGEBUNG, DOTNET_ROOT=wurzel))  # ↳ Setzt stdout auf ausgabe…
        _, status, nutzung = os.wait4(prozess.pid, 0)  # ↳ Ergänzt lauf um _, status, nutzung =…
        prozess.returncode = os.waitstatus_to_exitcode(status)  # ↳ Setzt prozess.returncode auf os.waitstatus_to_exitcode(status)
        wand = time.monotonic() - beginn  # ↳ Setzt wand auf time.monotonic() - beginn
        ausgabe.seek(0)  # ↳ Ruft ausgabe.seek auf.
        text = ausgabe.read().decode("utf-8", "replace")  # ↳ Setzt text auf ausgabe.read().decode("utf-8"…
    if prozess.returncode:  # ↳ Prüft die Bedingung prozess.returncode
        fehler(f"Langzeitprobe unter {version} endete mit {prozess.returncode}\n" + "\n".join(text.splitlines()[-10:]))  # ↳ Ruft fehler auf.
    hoefe = [json.loads(z) for z in text.splitlines() if z.startswith("{")]  # ↳ Setzt hoefe auf [json.loads(z) for z in…
    if not hoefe or any("state" not in h for h in hoefe):  # ↳ Prüft die Bedingung not hoefe or any("state" not in h for h in…
        fehler("Die Langzeitprobe meldet keine Prüfsumme des Spielstands (state).")  # ↳ Ruft fehler auf.
    # ru_maxrss steht unter Linux in KiB.
    return hoefe, wand, nutzung.ru_maxrss / 1024  # ↳ Liefert hoefe, wand, nutzung.ru_maxrss / 1024


def main():  # ↳ Definiert die Funktion main
    teile = argparse.ArgumentParser(description=__doc__.split("\n")[0])  # ↳ Setzt teile auf argparse.ArgumentParser(descriptio…
    teile.add_argument("--dotnet", action="append", required=True, help="Wurzel einer .NET-Installation, mehrfach")  # ↳ Ruft teile.add_argument auf.
    teile.add_argument("--jahre", type=int, default=50)  # ↳ Ruft teile.add_argument auf.
    teile.add_argument("--wiederholungen", type=int, default=3)  # ↳ Ruft teile.add_argument auf.
    teile.add_argument("--commit", default="HEAD")  # ↳ Ruft teile.add_argument auf.
    args = teile.parse_args()  # ↳ Setzt args auf teile.parse_args()
    if not hasattr(os, "wait4"):  # ↳ Prüft die Bedingung not hasattr(os, "wait4")
        fehler("Das Werkzeug misst den Arbeitsspeicher über wait4 und läuft nur unter Linux.")  # ↳ Ruft fehler auf.
    commit = subprocess.run(["git", "-C", str(ROOT), "rev-parse", args.commit], check=True, capture_output=True,  # ↳ Setzt commit auf subprocess.run(["git", "-C"…
                            text=True).stdout.strip()  # ↳ Setzt text auf True).stdout.strip()
    with tempfile.TemporaryDirectory(prefix="laufzeitvergleich-") as tmp:  # ↳ Begrenzt die Lebensdauer von tempfile.TemporaryDirectory(prefix="laufzeitverg…
        tmp = Path(tmp)  # ↳ Setzt tmp auf Path(tmp)
        ziel, alt = tmp / "ziel", tmp / "net8"  # ↳ Ergänzt main um ziel, alt = tmp / "ziel", tmp /…
        for ordner in (ziel, alt):  # ↳ Steuert die Schleife mit ordner in (ziel, alt)
            auspacken(commit, ordner)  # ↳ Ruft auspacken auf.
        props = alt / "native/Directory.Build.props"  # ↳ Setzt props auf alt /…
        text = props.read_text(encoding="utf-8")  # ↳ Setzt text auf props.read_text(encoding="utf-8")
        m = re.search(r"<TargetFramework>net(\d+)\.0</TargetFramework>", text)  # ↳ Setzt m auf re.search(r"<TargetFramework>net(\…
        if not m:  # ↳ Prüft die Bedingung not m
            fehler("Zielframework in native/Directory.Build.props nicht gefunden.")  # ↳ Ruft fehler auf.
        haupt = int(m.group(1))  # ↳ Setzt haupt auf int(m.group(1))
        props.write_text(re.sub(r"<LangVersion>\d+</LangVersion>", "<LangVersion>12</LangVersion>",  # ↳ Ruft props.write_text auf.
                                text.replace(m.group(0), "<TargetFramework>net8.0</TargetFramework>")), encoding="utf-8")  # ↳ Ruft text.replace auf.
        dll_ziel, dll_alt = bauen(ziel, tmp / "aus-ziel"), bauen(alt, tmp / "aus-net8")  # ↳ Ergänzt main um dll_ziel, dll_alt = bauen(ziel, tmp…
        gefunden = laufzeiten(args.dotnet)  # ↳ Setzt gefunden auf laufzeiten(args.dotnet)
        varianten = [(f"net8.0 unter {v}", w, v, dll_alt) for w, v in gefunden]  # ↳ Setzt varianten auf [(f"net8.0 unter {v}", w, v…
        eigene = [x for x in gefunden if x[1].split(".")[0] == str(haupt)]  # ↳ Setzt eigene auf [x for x in gefunden if…
        if eigene:  # ↳ Prüft die Bedingung eigene
            varianten.append((f"net{haupt}.0 unter {eigene[-1][1]}", eigene[-1][0], eigene[-1][1], dll_ziel))  # ↳ Ruft varianten.append auf.
        print(f"Commit {commit[:12]} · {args.jahre} Jahre · {args.wiederholungen} Wiederholungen · "  # ↳ Gibt f"Commit {commit[:12]} · {args.jahre} Jahre ·… aus.
              f"{len(varianten)} Fassungen, abwechselnd")  # ↳ Ergänzt main um f"{len(varianten)} Fassungen…
        messung = {name: [] for name, *_ in varianten}  # ↳ Setzt messung auf {name: [] for name, *_ in…
        for _ in range(args.wiederholungen):  # ↳ Steuert die Schleife mit _ in range(args.wiederholungen)
            for name, wurzel, version, dll in varianten:  # ↳ Steuert die Schleife mit name, wurzel, version, dll in varianten
                messung[name].append(lauf(wurzel, version, dll, args.jahre))  # ↳ Ergänzt main um messung[name].append(lauf(wurzel…
        stand, dateien = {}, set()  # ↳ Ergänzt main um stand, dateien = {}, set()
        print("Fassung | Rechenzeit Median (Spanne) | Prozess | Arbeitsspeicher | Spielstand | Datei")  # ↳ Gibt "Fassung | Rechenzeit Median (Spanne) | Prozess… aus.
        for name, laeufe in messung.items():  # ↳ Steuert die Schleife mit name, laeufe in messung.items()
            rechnen = [sum(h["elapsedMs"] for h in hoefe) / 1000 for hoefe, _, _ in laeufe]  # ↳ Setzt rechnen auf [sum(h["elapsedMs"] for h in…
            zustaende = {tuple(h["state"] for h in hoefe) for hoefe, _, _ in laeufe}  # ↳ Setzt zustaende auf {tuple(h["state"] for h in hoefe)…
            datei = {tuple(h["sha256"] for h in hoefe) for hoefe, _, _ in laeufe}  # ↳ Setzt datei auf {tuple(h["sha256"] for h in…
            dateien |= {h["sha256"] for hoefe, _, _ in laeufe for h in hoefe}  # ↳ Ergänzt main um dateien |= {h["sha256"] for hoefe…
            stand[name] = zustaende  # ↳ Setzt stand[name] auf zustaende
            kurz = hashlib.sha256("".join(next(iter(zustaende))).encode()).hexdigest()[:12]  # ↳ Setzt kurz auf hashlib.sha256("".join(next(iter(z…
            kurzdatei = hashlib.sha256("".join(next(iter(datei))).encode()).hexdigest()[:12]  # ↳ Setzt kurzdatei auf hashlib.sha256("".join(next(iter(d…
            print(f"{name} | {statistics.median(rechnen):.1f} s ({min(rechnen):.1f}–{max(rechnen):.1f}) | "  # ↳ Gibt f"{name} | {statistics.median(rechnen):.1f} s… aus.
                  f"{statistics.median(w for _, w, _ in laeufe):.1f} s | {max(s for _, _, s in laeufe):.0f} MiB | "  # ↳ Ergänzt main um f"{statistics.median(w for _, w, _…
                  f"{kurz}{'' if len(zustaende) == 1 else ' · wechselnd'} | "  # ↳ Ergänzt main um f"{kurz}{'' if len(zustaende) == 1…
                  f"{kurzdatei}{'' if len(datei) == 1 else ' · wechselnd'}")  # ↳ Ergänzt main um f"{kurzdatei}{'' if len(datei) == 1…
        alle = set().union(*stand.values())  # ↳ Setzt alle auf set().union(*stand.values())
        hoefe = len(next(iter(alle)))  # ↳ Setzt hoefe auf len(next(iter(alle)))
        if len(alle) == 1:  # ↳ Prüft die Bedingung len(alle) == 1
            print(f"Gleichlauf · ja · {hoefe} Höfe je Lauf, {sum(len(x) for x in messung.values())} Läufe mit demselben "  # ↳ Gibt f"Gleichlauf · ja · {hoefe} Höfe je Lauf… aus.
                  f"Spielstand · {len(dateien)} verschiedene Dateiprüfsummen durch Brotli")  # ↳ Ergänzt main um f"Spielstand · {len(dateien)}…
            return 0  # ↳ Liefert 0
        print("Gleichlauf · nein · abweichender Spielstand in " +  # ↳ Gibt "Gleichlauf · nein · abweichender Spielstand in… aus.
              ", ".join(name for name, z in stand.items() if z != stand[varianten[0][0]]))  # ↳ Ergänzt main um ", ".join(name for name, z in…
        return 1  # ↳ Liefert 1


if __name__ == "__main__":  # ↳ Prüft die Bedingung __name__ == "__main__"
    sys.exit(main())  # ↳ Ruft sys.exit auf.
