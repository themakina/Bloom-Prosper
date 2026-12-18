"""Gezielte fachliche Gegenproben in Wegwerfkopien des aktuellen Kerncodes."""  # ↳ Ergänzt den aktuellen Ausdruck um """Gezielte fachliche Gegenproben…
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from tempfile import TemporaryDirectory  # ↳ Bindet tempfile import TemporaryDirectory ein.
from subprocess import run,PIPE,STDOUT  # ↳ Bindet subprocess import run,PIPE,STDOUT ein.
from shutil import copytree,copy2,ignore_patterns  # ↳ Bindet shutil import copytree,copy2,ignore_patterns ein.
import os  # ↳ Bindet os ein.
from bestand import ROOT  # ↳ Bindet bestand import ROOT ein.

PROBES=[  # ↳ Setzt PROBES auf [
    ('TalCore/ValleyStore.cs','current.Version != expected','current.Version.Digest.Length < 0','Überholter Stand'),  # ↳ Ergänzt den aktuellen Ausdruck um ('TalCore/ValleyStore.cs','current.V…
    ('TalCore/ValleyStore.cs','current.Bytes.AsSpan().SequenceEqual(next)','current.Bytes.Length < 0','Identische Folgespeicherung'),  # ↳ Ergänzt den aktuellen Ausdruck um ('TalCore/ValleyStore.cs','current.B…
    ('TalCore/SnapshotRules.cs','r.Day == day++','r.Day > 0 && day++ > 0','Vertauschte Tage'),  # ↳ Ergänzt den aktuellen Ausdruck um ('TalCore/SnapshotRules.cs','r.Day…
    ('Core/Trading.cs','Euro.Valid(S.Stats["revenue"] + value) && Euro.Valid(S.Stats["sold"] + units)','Euro.Valid(S.Stats["sold"] + units)','Umsatzlimit vor Übergabe')  # ↳ Ergänzt den aktuellen Ausdruck um ('Core/Trading.cs','Euro.Valid(S.Sta…
]  # ↳ Ende von Block oder Ausdruck

def run_probes():  # ↳ Definiert die Funktion run_probes
    with TemporaryDirectory() as directory:  # ↳ Begrenzt die Lebensdauer von TemporaryDirectory() as directory
        dest=Path(directory)/'native'  # ↳ Setzt dest auf Path(directory)/'native'
        for area in ['Core','TalCore','TalTests']:  # ↳ Steuert die Schleife mit area in ['Core','TalCore','TalTests']
            copytree(ROOT/'native'/area,dest/area,ignore=ignore_patterns('bin','obj'))  # ↳ Ruft copytree auf.
        copy2(ROOT/'native/Directory.Build.props',dest)  # ↳ Ruft copy2 auf.
        def invoke(*args):  # ↳ Definiert die Funktion invoke
            return run(['dotnet',*args],cwd=dest,text=True,stdout=PIPE,stderr=STDOUT,timeout=175,  # ↳ Liefert run(['dotnet',*args],cwd=dest,text=True,stdout=P…
                       env={**os.environ,'DOTNET_PROCESSOR_COUNT':'1','DOTNET_DbgEnableMiniDump':'0'})  # ↳ Setzt env auf {**os.environ,'DOTNET_PROCESSOR_CO…
        def check(expected):  # ↳ Definiert die Funktion check
            build=invoke('build','TalTests','-m:1','-c','Release','-p:UseSharedCompilation=false','-v:q')  # ↳ Setzt build auf invoke('build','TalTests','-m:1','…
            if build.returncode:raise ValueError('Kein Testnachweis bei Buildfehler. '+build.stdout[-1200:])  # ↳ Prüft die Bedingung build.returncode:raise ValueError('Kein…
            result=invoke('TalTests/bin/Release/net11.0/Tal.Tests.dll','--integrity')  # ↳ Setzt result auf invoke('TalTests/bin/Release/net11…
            if expected:  # ↳ Prüft die Bedingung expected
                if result.returncode==0 or expected not in result.stdout or 'IntegrityTests' not in result.stdout:  # ↳ Prüft die Bedingung result.returncode==0 or expected not in…
                    raise ValueError('Mutation nicht gezielt erkannt. '+expected+' '+result.stdout[:600])  # ↳ Bricht mit ValueError('Mutation nicht gezielt erkannt.… ab.
            elif result.returncode or 'OK Hofschutz' not in result.stdout:  # ↳ Prüft die Bedingung result.returncode or 'OK Hofschutz' not in…
                raise ValueError('Unveränderte Kopie fehlerhaft. '+result.stdout[:600])  # ↳ Bricht mit ValueError('Unveränderte Kopie fehlerhaft.… ab.
            print('OK',expected or 'Unveränderte Referenz',flush=True)  # ↳ Gibt 'OK',expected or 'Unveränderte… aus.
        check(None)  # ↳ Prüft die Voraussetzung None)
        for filename,old,new,expected in PROBES:  # ↳ Steuert die Schleife mit filename,old,new,expected in PROBES
            path=dest/filename  # ↳ Setzt path auf dest/filename
            text=path.read_text(encoding='utf-8')  # ↳ Setzt text auf path.read_text(encoding='utf-8')
            if text.count(old)!=1:raise ValueError('Prüfstelle nachführen. '+old)  # ↳ Prüft die Bedingung text.count(old)!=1:raise ValueError('Prüfstelle…
            path.write_text(text.replace(old,new),encoding='utf-8')  # ↳ Ruft path.write_text auf.
            try:check(expected)  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            finally:path.write_text(text,encoding='utf-8')  # ↳ Führt die Abschlussarbeiten auch nach einem Fehler aus.

if __name__=='__main__':run_probes()  # ↳ Prüft die Bedingung __name__=='__main__':run_probes()
