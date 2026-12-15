# Zusätzliche Prüfungen zu 0.2.0.25

Alle separaten Proben verwenden Git-Stand a652568 und eine isolierte Arbeitskopie. Der reguläre Lauf steht im [Abnahmestandard](../../../DEVELOPMENT_STANDARDS.md).

- Für Kuehlprobe.cs.txt, Vergleichszeit.cs.txt und Ladeprobe.cs.txt jeweils eine eigene .NET-8-Konsolenanwendung mit impliziten Usings und einem Projektverweis auf native/TalCore/Tal.Core.csproj anlegen. Die jeweilige Datei ist Program.cs. Die Kühlprobe und die Zeitmessung laufen ohne Argumente. Der Ladeprobe alle 30 über Git erfassten Dateien mit Endung .bloomtal oder .bloomtal.bak übergeben. Vergleichsschlüssel ist die Prüfsumme der Quelldatei. Die Probe ändert die Originale nicht.
- Gegenprobe.py.txt mit Python 3 im Wurzelverzeichnis der wiederhergestellten Git-Historie ausführen. Die Änderungen erfolgen einzeln in einem temporären Verzeichnis.
- Für Spielwege.cs.txt im isolierten Client den enthaltenen Prüfzweig in Playthrough.cs nach den drei ersten Wartebildern und vor der Prüfung von --resume einsetzen. Nach dem Build und Godot-Import mit eigenem BLOOM_TAL_QA-Verzeichnis und den Parametern --headless --path native/Tal --fixed-fps 60 -- --tal-check --wege-25 ausführen. Dieser Zweig gehört ausschließlich zur Testkopie.
- Das Ausgangsmaterial zweier früher Testaufbauten war ungültig. Der Speicherschutz wies ein Glas ohne Behälter und eine zu große Radieschencharge ab. Nach Korrektur der Testdaten liefen beide Proben ohne Änderungen am Speicherschutz durch.
