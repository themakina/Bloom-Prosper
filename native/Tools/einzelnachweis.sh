#!/usr/bin/env bash
# Schreibt EIN neues Linux-Prüfprotokoll: frisch übersetzt, vollständiger Kernlauf, vollständiger Clientlauf ohne
# Bildausgabe und alle Hilfeziele auf dem aktuellen Commit. Jedes Protokoll unter docs/Weitental2/Tests31 gehört zu
# genau einem Lauf in docs/Hofgarten/Pruefstand.json. Ein vorhandenes Protokoll wird nie neu geschrieben, jeder Lauf
# bekommt einen neuen Namen. Ablauf und Regeln: TESTING.md, Abschnitt "Prüflauf nach einer Änderung am Spiel".
#
# Aufruf: GODOT=/pfad/zu/Godot_v4.8-stable_mono_linux.x86_64 \
#         bash native/Tools/einzelnachweis.sh . <Name-Linux.txt> "<eine Zeile: was der Lauf zeigt und was offen ist>"
#         (sauberer Arbeitsbaum, .NET 11 SDK, Godot 4.8 .NET mit importiertem Projekt native/Tal, PowerShell 7)
#
# Danach in dieser Reihenfolge:
#   1. Nur das neue Protokoll committen. Dieser Commit ist "results", der geprüfte Commit ist "code".
#   2. python3 -B native/Tools/pruefstand_eintragen.py . <code> <results> <Name-Linux.txt>
#   3. native/Tools/register3d.py: LOG der eigenen Nachweisarten auf den neuen Namen stellen.
#   4. Texte (docs/Weitental2/TESTING.md, docs/Hofgarten/Pruefbericht.md, PROJECT_STATUS.md), dann
#      git fetch --tags origin, python3 -B native/Tools/registry.py, registry.py --check, check_registry.py,
#      node docs/Hofgarten/register-test.cjs, dokulinks.py und projektstand.py.
set -euo pipefail  # ↳ Legt die Fehlerbehandlung der Shell fest.
REPO="$1"; NAME="$2"; NOTE="$3"; cd "$REPO"  # ↳ Setzt REPO auf "$1"; NAME="$2"; NOTE="$3"; cd…
GODOT="${GODOT:-}"  # ↳ Setzt GODOT auf "${GODOT:-}"
test -n "$GODOT" && test -x "$GODOT" || { echo "GODOT auf die ausführbare Datei von Godot 4.8 .NET setzen (jetzt: '${GODOT}')"; exit 1; }  # ↳ Ergänzt den aktuellen Ausdruck um test -n "$GODOT" && test -x…
command -v pwsh >/dev/null || { echo "PowerShell 7 für die Spielproben fehlt"; exit 1; }  # ↳ Vor den langen Prüfläufen auf die benötigte PowerShell hinweisen.
test -z "$(git status --porcelain)" || { echo "Arbeitsbaum nicht sauber"; exit 1; }  # ↳ Ergänzt den aktuellen Ausdruck um test -z "$(git status --porcelain)"…
OUT=docs/Weitental2/Tests31  # ↳ Setzt OUT auf docs/Weitental2/Tests31
case "$NAME" in *-Linux.txt) ;; *) echo "Name muss auf -Linux.txt enden"; exit 1;; esac  # ↳ Ergänzt den aktuellen Ausdruck um case "$NAME" in *-Linux.txt) ;; *)…
test ! -e "$OUT/$NAME" || { echo "$OUT/$NAME gibt es schon. Ein vorhandenes Protokoll darf nicht neu geschrieben werden, wähle einen neuen Namen."; exit 1; }  # ↳ Ergänzt den aktuellen Ausdruck um test ! -e "$OUT/$NAME" || { echo…
CODE=$(git rev-parse HEAD)  # ↳ Setzt CODE auf $(git rev-parse HEAD)
HEAD1="Bloom & Prosper $(python3 -c "import json;print(json.load(open('docs/Hofgarten/Pruefstand.json'))['version'])") · $(date -u +%d.%m.%Y) · Linux x64 · .NET SDK $(dotnet --version)"  # ↳ Setzt HEAD1 auf "Bloom & Prosper $(python3 -c…
W=$(mktemp -d)  # ↳ Setzt W auf $(mktemp -d)
fail(){ echo "ABBRUCH: $*" >&2; exit 1; }  # ↳ Ruft fail auf.
clean(){ ! grep -E '^(ERROR|FEHLER|Unhandled exception|SCRIPT ERROR)' "$1" >/dev/null || fail "Fehlerzeile in $1"; }  # ↳ Ruft clean auf.
build(){ dotnet build "$@" > "$W/build.txt" 2>&1 || { cat "$W/build.txt"; fail "Build $*"; }; grep -E '^\s+[0-9]+ (Warning|Error)\(s\)' "$W/build.txt"; }  # ↳ Ruft build auf.
kern(){ dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll "$@" > "$W/kern.txt" 2>&1 || { tail -20 "$W/kern.txt"; fail "Kern $*"; }; clean "$W/kern.txt"; grep '^OK ' "$W/kern.txt"; }  # ↳ Ruft kern auf.
abhaengig(){ python3 -B native/Tools/abhaengigkeiten.py > "$W/abh.txt" 2>&1 || { cat "$W/abh.txt" >&2; fail "Abhängigkeiten"; }; cat "$W/abh.txt"; }  # ↳ Ruft abhaengig auf.
spiel(){ BLOOM_TAL_QA=$(mktemp -d) timeout 900 "$GODOT" --headless --path native/Tal --fixed-fps 60 -- "$@" > "$W/spiel.txt" 2>&1 || { tail -20 "$W/spiel.txt"; fail "Spiel $*"; }; clean "$W/spiel.txt"; grep -E '^(Godot Engine|OK )' "$W/spiel.txt"; }  # ↳ Ruft spiel auf.
# Fresh compile of both projects so that the log belongs to this commit.
rm -rf native/TalTests/bin native/TalTests/obj native/TalCore/bin native/TalCore/obj native/Tal/.godot/mono/temp  # ↳ Ergänzt den aktuellen Ausdruck um rm -rf native/TalTests/bin…
{  # ↳ Beginn von Block oder Ausdruck
  echo "$HEAD1"; echo "Spielcode $CODE"  # ↳ Gibt "$HEAD1"; echo "Spielcode $CODE" aus.
  echo 'python3 -B native/Tools/abhaengigkeiten.py'  # ↳ Gibt 'python3 -B native/Tools/abhaengigkeiten.py' aus.
  echo 'dotnet build native/TalTests -m:1 -c Release -v:q'  # ↳ Gibt 'dotnet build native/TalTests -m:1 -c Release… aus.
  echo 'dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll'  # ↳ Gibt 'dotnet… aus.
  echo 'dotnet build native/Tal -m:1 -v:q'  # ↳ Gibt 'dotnet build native/Tal -m:1 -v:q' aus.
  echo 'BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check'  # ↳ Gibt 'BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless… aus.
  echo 'pwsh -NoProfile -File native/TalTests/Test-Weitental.ps1 -Spielprotokoll "$W/spiel.txt"'  # ↳ Die Vorprüfung des vollständigen Spielprotokolls dokumentieren.
  echo 'BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check --tal-hilfeziele'  # ↳ Gibt 'BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless… aus.
  echo "$NOTE"  # ↳ Gibt "$NOTE" aus.
  # Dependency register, pinned versions, target framework and NuGet lock files, about 1 s (docs/Hofgarten/ABHAENGIGKEITEN.md).
  abhaengig  # ↳ Ergänzt den aktuellen Ausdruck um abhaengig
  build native/TalTests -m:1 -c Release -v:q  # ↳ Ergänzt den aktuellen Ausdruck um build native/TalTests -m:1 -c…
  kern  # ↳ Ergänzt den aktuellen Ausdruck um kern
  build native/Tal -m:1 -v:q  # ↳ Ergänzt den aktuellen Ausdruck um build native/Tal -m:1 -v:q
  spiel --tal-check  # ↳ Ergänzt den aktuellen Ausdruck um spiel --tal-check
  pwsh -NoProfile -File native/TalTests/Test-Weitental.ps1 -Spielprotokoll "$W/spiel.txt" || fail "Pflichtproben beim Spielbeginn"  # ↳ Vor dem Überschreiben des Protokolls die gemeinsamen Paketmarker prüfen.
  # Third run since PR 10 (Zucht-Linux.txt): all help targets, one OK line, about 15 s.
  spiel --tal-check --tal-hilfeziele  # ↳ Ergänzt den aktuellen Ausdruck um spiel --tal-check --tal-hilfeziele
} > "$W/$NAME"  # ↳ Ergänzt den aktuellen Ausdruck um } > "$W/$NAME"
cp "$W/$NAME" "$OUT/$NAME"  # ↳ Ergänzt den aktuellen Ausdruck um cp "$W/$NAME" "$OUT/$NAME"
echo "Nachweis geschrieben für $CODE"; wc -l "$OUT/$NAME"  # ↳ Gibt "Nachweis geschrieben für $CODE"; wc -l… aus.
