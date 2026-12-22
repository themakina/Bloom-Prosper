#!/usr/bin/env bash
# Schreibt EIN neues Linux-Prüfprotokoll: frisch übersetzt, vollständiger Kernlauf, vollständiger Clientlauf ohne
# Bildausgabe und alle Hilfeziele auf dem aktuellen Commit. Jedes Protokoll unter docs/Weitental2/Tests31 gehört zu
# genau einem Lauf in docs/Hofgarten/Pruefstand.json. Ein vorhandenes Protokoll wird nie neu geschrieben, jeder Lauf
# bekommt einen neuen Namen. Ablauf und Regeln: TESTING.md, Abschnitt "Prüflauf nach einer Änderung am Spiel".
#
# Aufruf: GODOT=/pfad/zu/Godot_v4.8-stable_mono_linux.x86_64 \
#         bash native/Tools/einzelnachweis.sh . <Name-Linux.txt> "<eine Zeile mit Ergebnis und Grenzen>" [Zusatzproben]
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
CODE=$(git rev-parse --verify HEAD)  # ↳ Bindet den Lauf schon vor der ersten Statusprüfung an den ausgewählten Commit.
unveraendert(){  # ↳ Gilt vor dem Neubau und unmittelbar vor der Ausgabe.
  local zustand  # ↳ Die Zuweisung getrennt prüfen, damit ein Git-Fehler nicht als leerer Status gilt.
  zustand=$(git status --porcelain --untracked-files=normal) || return 1  # ↳ Neue Dateien zählen auch bei ausgeblendeter Statusanzeige.
  [[ -z "$zustand" && "$(git rev-parse --verify HEAD)" == "$CODE" ]]  # ↳ Erfasst auch einen Wechsel von HEAD während der Statusabfrage.
}  # ↳ Ende des Standvergleichs.
unveraendert || { echo "Arbeitsbaum nicht sauber oder Git-Stand nicht bestätigt"; exit 1; }  # ↳ Ohne geprüfte Basis keine Build-Ausgaben anfassen.
OUT=docs/Weitental2/Tests31  # ↳ Setzt OUT auf docs/Weitental2/Tests31
[[ "$NAME" =~ ^[[:alnum:]][[:alnum:]_.-]*-Linux[.]txt$ ]] || { echo "Nur einen Dateinamen mit Endung -Linux.txt angeben."; exit 1; }
[[ "$NOTE" != *$'\n'* && "$NOTE" != *$'\r'* ]] || { echo "Beschreibung auf eine Zeile begrenzen."; exit 1; }
shift 3
declare -A requested=()
for probe in "$@"; do
  case "$probe" in
    --regen|--mind|--geraeteprobe|--enterprise|--preiswege|--preisschutz|--habitat-replay|--weltvergleich|--logik-personal|--regeln|--tal-regen|--tal-mind|--tal-kauf|--tal-betrieb|--tal-regeln|--tal-rueckwege|--tal-grafik|--balance-bilanz|--balance-wirkung|--wege) ;;  # ↳ Bekannte Zusatzproben. --tal-grafik prüft Licht, Dächer und Grafikprofile ohne Bildausgabe wie der Windows-Paketbau.
    *) echo "Unbekannte Zusatzprobe $probe"; exit 1 ;;
  esac
  [[ ! -v requested[$probe] ]] || { echo "Doppelte Zusatzprobe $probe"; exit 1; }
  requested[$probe]=1
done
test ! -e "$OUT/$NAME" || { echo "$OUT/$NAME gibt es schon. Ein vorhandenes Protokoll darf nicht neu geschrieben werden, wähle einen neuen Namen."; exit 1; }  # ↳ Ergänzt den aktuellen Ausdruck um test ! -e "$OUT/$NAME" || { echo…
HEAD1="Bloom & Prosper $(python3 -c "import json;print(json.load(open('docs/Hofgarten/Pruefstand.json'))['version'])") · $(date -u +%d.%m.%Y) · Linux x64 · .NET SDK $(dotnet --version)"  # ↳ Setzt HEAD1 auf "Bloom & Prosper $(python3 -c…
W=$(mktemp -d)  # ↳ Setzt W auf $(mktemp -d)
fail(){ echo "ABBRUCH: $*" >&2; exit 1; }  # ↳ Ruft fail auf.
clean(){ ! grep -E '^[[:space:]]*(ERROR|FEHLER|Unhandled exception|SCRIPT ERROR)' "$1" >/dev/null || fail "Fehlerzeile in $1"; }  # ↳ Ruft clean auf.
build(){ dotnet build "$@" > "$W/build.txt" 2>&1 || { cat "$W/build.txt"; fail "Build $*"; }; grep -E '^\s+[0-9]+ (Warning|Error)\(s\)' "$W/build.txt"; }  # ↳ Ruft build auf.
kern(){ dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll "$@" > "$W/kern.txt" 2>&1 || { tail -20 "$W/kern.txt"; fail "Kern $*"; }; clean "$W/kern.txt"; grep '^OK ' "$W/kern.txt"; }  # ↳ Ruft kern auf.
abhaengig(){ python3 -B native/Tools/abhaengigkeiten.py > "$W/abh.txt" 2>&1 || { cat "$W/abh.txt" >&2; fail "Abhängigkeiten"; }; cat "$W/abh.txt"; }  # ↳ Ruft abhaengig auf.
spiel(){ BLOOM_TAL_QA=$(mktemp -d "$W/hof.XXXXXX") timeout 1800 "$GODOT" --headless --path native/Tal --fixed-fps 60 -- "$@" > "$W/spiel.txt" 2>&1 || { tail -20 "$W/spiel.txt"; fail "Spiel $*"; }; clean "$W/spiel.txt"; grep -E '^(Godot Engine|OK )' "$W/spiel.txt"; }  # ↳ Startet den Client mit 30 Minuten Grenze: Der volle Clientlauf braucht auf vier Kernen inzwischen knapp 15 Minuten, die Pipeline auf GitHub behält ihre 900 Sekunden.
# Jede Zusatzprobe nutzt denselben Build und muss für sich fehlerfrei sein.
extra(){
  local task="$1"
  case "$task" in
    --habitat-replay)  # ↳ Die Mahd und den freien Bewuchs nach jeder Saison mit einem durchgängigen Hof vergleichen.
      echo 'dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --habitat-replay 120'  # ↳ Dieselbe Höchstdauer wie im gesonderten Bewuchslauf verwenden.
      kern "$task" 120  # ↳ Die erste Abweichung von der ununterbrochenen Simulation beendet den Versuch.
      [[ "$(grep -c '^BEWUCHS · .* · Mahden 120 · ' "$W/kern.txt")" == 9 ]] || fail "Fehlender Schlussstand im Bewuchsvergleich"  # ↳ Alle drei Kalender mit je drei Höfen verlangen.
      grep '^BEWUCHS · .* · Mahden 120 · ' "$W/kern.txt" ;;  # ↳ Die acht Bewuchsschichten und die Größe je Hof am Ende festhalten.
    --weltvergleich)  # ↳ Den gesonderten Vergleich über genau hundert Jahre im regulären Nachweis ausführen.
      echo 'dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --plan-years 88 1 100 --welt'  # ↳ Index und Horizont im Prüfprotokoll festhalten.
      dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --plan-years 88 1 100 --welt > "$W/welt.jsonl" 2> "$W/messung.jsonl" || { tail -10 "$W/messung.jsonl" >&2; fail "Weltvergleich"; }  # ↳ Beide JSON-Ausgaben ohne Umformung einlesen.
      clean "$W/welt.jsonl"  # ↳ Keine Fehlerzeilen im Ergebnis zulassen.
      clean "$W/messung.jsonl"  # ↳ Auch den Messstrom prüfen.
      python3 -B native/Tools/spieltest_probe.py --weltvergleich "$W/welt.jsonl" "$W/messung.jsonl" ;;  # ↳ Erst nach der gemeinsamen Prüfung aller Jahresstände und Gegenkonten melden.
    --logik-personal)  # ↳ Zehn Höfe in derselben Personalvariante mit Zwischenständen und Fortsetzungen prüfen.
      echo 'dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --logik-personal 10 2500 263'  # ↳ Die Zufallsfolge muss unabhängig vom Protokoll wiederholbar bleiben.
      kern "$task" 10 2500 263  # ↳ Die regulären Gegenproben und Fehler des Kerns ebenfalls erfassen.
      if grep -q '^BEFUND ' "$W/kern.txt"; then grep '^BEFUND ' "$W/kern.txt"; fail "Auffälligkeit im Personallauf"; fi  # ↳ Die ausführliche Logikprüfung kann Hinweise trotz erfolgreichem Prozess melden.
      grep -E '^Logikprüfung · 10 Zufallshöfe · 25000 Schritte · .* · 0 Befunde$' "$W/kern.txt" || fail "Personallauf unvollständig" ;;  # ↳ Nur einen abgeschlossenen Lauf mit dem erwarteten Umfang übernehmen.
    --balance-wirkung)  # ↳ Bei gleicher Ausgangslage Küchenwahl, gebündelte Wege und die Kontrolle ohne Küche getrennt messen.
      local rule  # ↳ Keine andere Zusatzprobe übernimmt die letzte Regel.
      for rule in paare wege kontrolle; do  # ↳ Auch die entlastende oder ungünstige Wirkung einzelner Änderungen sichtbar lassen.
        echo 'dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --balance-wirkung 12 168' "$rule"  # ↳ Jede Variante muss gesondert wiederholbar bleiben.
        kern "$task" 12 168 "$rule"  # ↳ Eine Abweichung im Tageszustand stoppt den gesamten Lauf.
        grep -E '^(PRÜFREGEL|WIRKUNG |VERGLEICH |SUMME |ZIELE |OFFEN |KONTROLLE )' "$W/kern.txt"  # ↳ Auch bei nicht erreichten Spielzielen jeden Ausgang berichten.
      done ;;  # ↳ Ende der Versuchsvarianten.
    --balance-bilanz)  # ↳ Dieselbe Bilanz bei zwölf Ausgangshöfen über jeweils 168 Spieltage wiederholen.
      echo 'dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --balance-bilanz 12 168'  # ↳ Die Größe der Messung gehört in den Nachweis.
      kern "$task" 12 168  # ↳ Wachstum und Ausbau je zweimal aus denselben Startkopien prüfen.
      grep -E '^(ARTIKEL|MENGEN|KASSE) ' "$W/kern.txt" ;;  # ↳ Die Rohdaten der gebuchten Posten für die Gegenrechnung behalten.
    --wege)
      echo 'dotnet run --project native/Tools/Wegprobe -c Release'
      dotnet run --project native/Tools/Wegprobe -c Release > "$W/wege.txt" 2>&1 || { tail -20 "$W/wege.txt"; fail "Wegprobe"; }
      clean "$W/wege.txt"
      grep '^OK Wegprobe ' "$W/wege.txt" ;;
    --tal-rueckwege)  # ↳ In einem frischen Hof pro Format die tatsächliche Fenstergröße prüfen.
      echo 'BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 -- --tal-check' "$task" "--tal-format=$2"  # ↳ Den vollständigen Startbefehl festhalten.
      spiel --tal-check "$task" "--tal-format=$2"  # ↳ Den gewählten Rückweg bis zur Freigabe durchspielen.
      grep -q '^OK RÜCKWEGE ' "$W/spiel.txt" || fail "Rückwege bei $2 nicht vollständig" ;;  # ↳ Erst die Meldung am Ende bestätigt alle Teilschritte.
    --tal-*)
      local mode=--tal-check
      if [[ "$task" == --tal-regen ]]; then mode=--tal-bench; fi
      echo 'BLOOM_TAL_QA=$(mktemp -d) "$GODOT" --headless --path native/Tal --fixed-fps 60 --' "$mode" "$task"
      spiel "$mode" "$task"
      grep -q '^OK ' "$W/spiel.txt" || fail "Keine Erfolgsmeldung für $task" ;;
    *)
      echo 'dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll' "$task"
      kern "$task" ;;
  esac
}
# Frischer Build für den geprüften Commit.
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
  # Derselbe Hofzustand darf auf beiden Schriftgrößen keine Hilfefehler erzeugen.
  spiel --tal-check --tal-hilfeziele  # ↳ Ergänzt den aktuellen Ausdruck um spiel --tal-check --tal-hilfeziele
  [[ "$(grep -c '^OK HILFEZIELE · ' "$W/spiel.txt")" == 1 ]] || fail "Hilfeziele fehlen oder sind doppelt"  # ↳ Die Startzeile der Engine allein belegt keinen Durchlauf.
} > "$W/$NAME"  # ↳ Ergänzt den aktuellen Ausdruck um } > "$W/$NAME"
append_probe(){  # ↳ Bereits bestätigte Teilschritte je einzelnem Lauf als Wiederholung kennzeichnen.
  extra "$@" > "$W/zusatz.txt"  # ↳ Ein Zusatzlauf je Datei verhindert mehrdeutige Erfolgsmeldungen.
  python3 -B native/Tools/spieltest_probe.py --zusatzlauf "$W/$NAME" "$W/zusatz.txt" >> "$W/$NAME"  # ↳ Erst nach der Auswertung an das Hauptprotokoll anhängen.
}  # ↳ Das Vollprotokoll bleibt dabei erhalten.
for probe in "$@"; do
  if [[ "$probe" == --tal-rueckwege ]]; then  # ↳ Je Fenstergröße einen eigenen Prozess und eine eigene Auswertung verwenden.
    append_probe "$probe" 1280x720  # ↳ Das kleinste unterstützte Format.
    append_probe "$probe" 1920x1080  # ↳ Die gleiche Probe in Full HD.
  else  # ↳ Alle anderen Zusatzläufe behalten ihren einzelnen Aufruf.
    append_probe "$probe"  # ↳ Den ursprünglich gewählten Test verwenden.
  fi  # ↳ Erst nach beiden Größen zur nächsten Prüfung gehen.
done
unveraendert || fail "Git-Stand geändert oder nicht prüfbar"  # ↳ Veröffentlicht nur einen Nachweis zum geprüften Commit.
# Niemals einen anderen, inzwischen beendeten Lauf überschreiben.
(set -o noclobber; cat "$W/$NAME" > "$OUT/$NAME")
rm -rf -- "$W"
echo "Nachweis geschrieben für $CODE"; wc -l "$OUT/$NAME"  # ↳ Gibt "Nachweis geschrieben für $CODE"; wc -l… aus.
