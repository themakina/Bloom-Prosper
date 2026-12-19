#!/usr/bin/env python3
"""Gleichlauf und Rechenzeit der Spielsimulation unter mehreren .NET-Laufzeiten (nur Linux).

Die Langzeitprobe (native/Tools/Langzeit) läuft aus demselben Commit über `dotnet exec --fx-version`
auf allen angegebenen stabilen Laufzeiten ab .NET 8. Erreichen alle das Projektziel, genügt eine DLL.
Für ältere Laufzeiten oder mit --net8 entsteht zusätzlich die historische Fassung für net8.0 mit C# 12.
Sie läuft auf allen Versionen, die Projektfassung zusätzlich auf dem neuesten Patch ihrer Hauptversion.
Verglichen wird die Prüfsumme des Spielstands ohne Kompression
(`state`): Gleiche Eingaben müssen auf jeder Laufzeit denselben Spielstand ergeben. Die Prüfsumme der
Spielstanddatei (`sha256`, Spalte Datei) enthält den Brotli-Strom und darf je Laufzeit abweichen. Dazu
kommen Median und Spannweite der Rechenzeit (Summe der fünf Höfe), die Dauer des ganzen Prozesses und
der höchste Arbeitsspeicher je Laufzeit.

    python3 -B native/Tools/laufzeitvergleich.py --dotnet /usr/lib/dotnet --dotnet /home/user/tools/dotnet11 \\
        [--jahre 50] [--wiederholungen 3] [--commit HEAD] [--net8]

Gebaut wird mit dem `dotnet` im Pfad, das zur global.json passt. Benötigt der Quellstand neuere
Sprachmittel oder APIs, bricht ein angeforderter net8.0-Vergleich ohne Ersatzmessung ab.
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
    for wurzel in dict.fromkeys(str(Path(w).resolve()) for w in wurzeln):  # ↳ Zählt doppelte Pfade und symbolische Verweise nur einmal.
        vorher = len(gefunden)  # ↳ Jeder angegebene Ort muss selbst eine brauchbare Laufzeit enthalten.
        r = subprocess.run([str(Path(wurzel) / "dotnet"), "--list-runtimes"], capture_output=True, text=True,  # ↳ Fragt ausschließlich diese Installation ab.
                           env=dict(UMGEBUNG, DOTNET_ROOT=wurzel))  # ↳ Bindet die Anfrage an die angegebene Wurzel.
        if r.returncode:  # ↳ Verwirft unvollständige Ausgaben des Hosts.
            fehler(f"Laufzeiten unter {wurzel} nicht lesbar · {r.stderr.strip()}")  # ↳ Meldet die betroffene Installation.
        for zeile in r.stdout.splitlines():  # ↳ Steuert die Schleife mit zeile in r.stdout.splitlines()
            m = re.match(r"Microsoft\.NETCore\.App (\d+)\.(\d+)\.(\d+) \[", zeile)  # ↳ Setzt m auf re.match(r"Microsoft\.NETCore\.App…
            if m and int(m.group(1)) >= 8:  # ↳ Prüft die Bedingung m and int(m.group(1)) >= 8
                gefunden.append((wurzel, f"{m.group(1)}.{m.group(2)}.{m.group(3)}"))  # ↳ Ruft gefunden.append auf.
        if len(gefunden) == vorher:  # ↳ Eine zweite gültige Wurzel darf fehlende Versionen hier nicht verdecken.
            fehler(f"Keine stabile Laufzeit ab .NET 8 unter {wurzel}")  # ↳ Verhindert einen unvollständigen Vergleich.
    if len({v for _, v in gefunden}) < 2:  # ↳ Verschiedene Verzeichnisse derselben Version sind kein Laufzeitvergleich.
        fehler("Mindestens zwei verschiedene stabile Laufzeitversionen ab .NET 8 erforderlich.")  # ↳ Verhindert einen Scheinerfolg.
    return sorted(gefunden, key=lambda x: tuple(int(t) for t in x[1].split(".")))  # ↳ Ordnet Hauptversionen und Patchstände numerisch.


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
    if len(hoefe) != 5 or any(h.get("years") != jahre or h.get("loads") != jahre for h in hoefe):  # ↳ Jeder Hof muss alle Jahreswechsel samt Laden abschließen.
        fehler(f"Unvollständige Langzeitprobe unter {version} · fünf Höfe mit je {jahre} Ladeproben erwartet.")  # ↳ Auch zwei gleich kurze Ausgaben gelten nicht als Gleichlauf.
    for hof in hoefe:  # ↳ Prüft die Eingaben für Zeitmessung und Prüfsummenvergleich.
        if type(hof.get("elapsedMs")) is not int or hof["elapsedMs"] < 0:  # ↳ Die Probe misst ganze Millisekunden.
            fehler(f"Ungültige Rechenzeit unter {version}.")  # ↳ Berechnet keine Kennzahlen aus fehlenden Zeiten.
        for wert in (hof.get("state"), hof.get("sha256")):  # ↳ Prüft Zustand und Datei getrennt.
            if not isinstance(wert, str) or not re.fullmatch(r"[a-fA-F0-9]{64}", wert):  # ↳ Beide Prüfsummen müssen vollständig vorliegen.
                fehler(f"Fehlende oder ungültige Prüfsumme unter {version}.")  # ↳ Verwirft beschädigte Protokolle vor dem Vergleich.
    # ru_maxrss steht unter Linux in KiB.
    return hoefe, wand, nutzung.ru_maxrss / 1024  # ↳ Liefert hoefe, wand, nutzung.ru_maxrss / 1024


def main():  # ↳ Definiert die Funktion main
    teile = argparse.ArgumentParser(description=__doc__.split("\n")[0], allow_abbrev=False)  # ↳ Verlangt vollständige Schalter für die Wahl des Vergleichs.
    teile.add_argument("--dotnet", action="append", required=True, help="Wurzel einer .NET-Installation, mehrfach")  # ↳ Ruft teile.add_argument auf.
    teile.add_argument("--jahre", type=int, default=50)  # ↳ Ruft teile.add_argument auf.
    teile.add_argument("--wiederholungen", type=int, default=3)  # ↳ Ruft teile.add_argument auf.
    teile.add_argument("--net8", action="store_true", help="Zusätzlich die historische net8.0-Fassung prüfen")  # ↳ Verlangt den alten Vergleich auch auf neueren Laufzeiten.
    teile.add_argument("--commit", default="HEAD")  # ↳ Ruft teile.add_argument auf.
    args = teile.parse_args()  # ↳ Setzt args auf teile.parse_args()
    if not hasattr(os, "wait4"):  # ↳ Prüft die Bedingung not hasattr(os, "wait4")
        fehler("Das Werkzeug misst den Arbeitsspeicher über wait4 und läuft nur unter Linux.")  # ↳ Ruft fehler auf.
    if not 1 <= args.jahre <= 100 or args.wiederholungen < 1:  # ↳ Übernimmt die Jahrgrenzen der Langzeitprobe und verlangt eine Messung.
        fehler("Erwartet werden 1 bis 100 Jahre und mindestens eine Wiederholung.")  # ↳ Stoppt vor dem Bauen.
    revision = subprocess.run(["git", "-C", str(ROOT), "rev-parse", "--verify", "--end-of-options",  # ↳ Prüft eine einzige Revision ohne weitere Git-Optionen.
                               args.commit + "^{commit}"], capture_output=True, text=True)  # ↳ Löst auch beschriftete Tags zum Commit auf.
    if revision.returncode:  # ↳ Zweige und Tags müssen lokal vorhanden sein.
        fehler("Kein gültiger lokaler Commit für " + args.commit)  # ↳ Meldet den eingegebenen Stand.
    commit = revision.stdout.strip()  # ↳ Verwendet dieselbe Kennung für beide Auszüge.
    gefunden = laufzeiten(args.dotnet)  # ↳ Prüft die Laufzeiten vor dem ersten Bau.
    with tempfile.TemporaryDirectory(prefix="laufzeitvergleich-") as tmp:  # ↳ Entfernt alle Vergleichsausgaben beim Verlassen.
        tmp = Path(tmp)  # ↳ Begrenzt die Ausgaben auf den temporären Ordner.
        ziel = tmp / "ziel"  # ↳ Bewahrt die unveränderten Quellen des Projektziels.
        auspacken(commit, ziel)  # ↳ Entnimmt nur die für die Langzeitprobe benötigten Dateien.
        props = Path("native/Directory.Build.props")  # ↳ Beide Auszüge haben denselben relativen Pfad.
        text = (ziel / props).read_text(encoding="utf-8")  # ↳ Liest die Einstellungen ohne Änderung am Arbeitsbaum.
        m = re.search(r"<TargetFramework>net(\d+)\.0</TargetFramework>", text)  # ↳ Setzt m auf re.search(r"<TargetFramework>net(\…
        if not m:  # ↳ Prüft die Bedingung not m
            fehler("Zielframework in native/Directory.Build.props nicht gefunden.")  # ↳ Ruft fehler auf.
        haupt = int(m.group(1))  # ↳ Setzt haupt auf int(m.group(1))
        net8 = args.net8 or int(gefunden[0][1].split(".")[0]) < haupt  # ↳ Sobald eine ältere Laufzeit mitläuft, brauchen alle dieselbe ältere DLL.
        referenz = "net8.0" if net8 else f"net{haupt}.0"  # ↳ Nennt die tatsächlich verwendete Fassung.
        print(f"Vergleich mit {referenz} auf allen Laufzeiten" + (" und zusätzlicher Projektfassung" if net8 else ""), flush=True)  # ↳ Legt die Auswahl schon vor dem Bau offen.
        dll = bauen(ziel, tmp / "aus-ziel")  # ↳ Ohne ältere Laufzeit reicht die unveränderte Projektfassung für alle Messungen.
        gegenprobe = []  # ↳ Merkt die zusätzliche Projektmessung für den historischen Vergleich vor.
        if net8:  # ↳ Erhält den historischen Vergleich ohne stillen Wechsel nach einem Baufehler.
            eigene = [(w, v) for w, v in gefunden if v.startswith(f"{haupt}.")]  # ↳ Sucht die Zielversion für die zusätzliche Gegenprobe.
            if not eigene:  # ↳ Kein Erfolg ohne die angekündigte Projektmessung.
                fehler(f"Die zusätzliche Projektfassung verlangt eine Laufzeit der Hauptversion {haupt}.")  # ↳ Benennt die fehlende Laufzeit.
            wurzel, version = eigene[-1]  # ↳ Nimmt wie bisher den neuesten Patch der Zielversion.
            gegenprobe.append((f"Projekt net{haupt}.0 unter {version}", wurzel, version, dll))  # ↳ Hält die Zielmessung selbst bei gleichem Framework getrennt.
            alt = tmp / "net8"  # ↳ Ändert nur den zweiten temporären Auszug.
            auspacken(commit, alt)  # ↳ Nutzt denselben Stand ohne Ausgaben des ersten Baus.
            acht = text.replace(m.group(0), "<TargetFramework>net8.0</TargetFramework>")  # ↳ Stellt die frühere Referenz her.
            acht, ersetzt = re.subn(r"<LangVersion>\d+</LangVersion>", "<LangVersion>12</LangVersion>", acht)  # ↳ Verlangt C# 12 in der Vergleichskopie.
            if ersetzt != 1:  # ↳ Verhindert eine unbemerkte Abweichung von der historischen Sprachfassung.
                fehler("Sprachversion in native/Directory.Build.props nicht eindeutig.")  # ↳ Die Referenz muss reproduzierbar bleiben.
            (alt / props).write_text(acht, encoding="utf-8")  # ↳ Behält alle übrigen Einstellungen bei.
            dll = bauen(alt, tmp / "aus-net8")  # ↳ Scheitert bei fehlenden APIs oder neuerer Syntax.
        varianten = [(f"{referenz} unter {v} · Laufzeit {i}", w, v, dll)  # ↳ Trennt auch gleichlautende Versionen an mehreren Installationsorten.
                     for i, (w, v) in enumerate(gefunden, 1)] + gegenprobe  # ↳ Misst die Projektgegenprobe zuletzt.
        print(f"Commit {commit[:12]} · {args.jahre} {'Jahr' if args.jahre == 1 else 'Jahre'} · "  # ↳ Nennt Commit und Dauer je Hof.
              f"{args.wiederholungen} {'Wiederholung' if args.wiederholungen == 1 else 'Wiederholungen'} · "  # ↳ Nennt die tatsächlich geplanten Durchgänge.
              f"{len(varianten)} Varianten, abwechselnd")  # ↳ Zählt die gemessenen Paare aus DLL und Laufzeit.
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
                  f"Spielstand · {len(dateien)} verschiedene Dateiprüfsummen einschließlich Brotli")  # ↳ Die Dateiprüfsummen zählen auch Unterschiede in der Kompression.
            return 0  # ↳ Liefert 0
        print("Gleichlauf · nein · abweichender Spielstand in " +  # ↳ Gibt "Gleichlauf · nein · abweichender Spielstand in… aus.
              ", ".join(name for name, z in stand.items() if z != stand[varianten[0][0]]))  # ↳ Ergänzt main um ", ".join(name for name, z in…
        return 1  # ↳ Liefert 1


if __name__ == "__main__":  # ↳ Prüft die Bedingung __name__ == "__main__"
    try:  # ↳ Übersetzt fehlende Programme und unvollständige Archive in den dokumentierten Fehlercode.
        sys.exit(main())  # ↳ Bewahrt Gleichlauf und fachliche Abweichungen als eigene Ergebnisse.
    except (OSError, subprocess.CalledProcessError, json.JSONDecodeError) as exc:  # ↳ Erfasst fehlende Programme, Git-Pfade und beschädigte Protokolle.
        fehler(f"Vergleich nicht möglich · {exc}")  # ↳ Meldet den Auslöser ohne eine leere Messreihe zu werten.
