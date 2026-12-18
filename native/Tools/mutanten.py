"""Gezielte fachliche Gegenproben in Wegwerfkopien des aktuellen Kerncodes."""
from pathlib import Path
from tempfile import TemporaryDirectory
from subprocess import run,PIPE,STDOUT
from shutil import copytree,copy2,ignore_patterns
import os
from bestand import ROOT

PROBES=[
    ('TalCore/ValleyStore.cs','current.Version != expected','current.Version.Digest.Length < 0','Überholter Stand'),
    ('TalCore/ValleyStore.cs','current.Bytes.AsSpan().SequenceEqual(next)','current.Bytes.Length < 0','Identische Folgespeicherung'),
    ('TalCore/SnapshotRules.cs','r.Day == day++','r.Day > 0 && day++ > 0','Vertauschte Tage'),
    ('Core/Trading.cs','Euro.Valid(S.Stats["revenue"] + value) && Euro.Valid(S.Stats["sold"] + units)','Euro.Valid(S.Stats["sold"] + units)','Umsatzlimit vor Übergabe')
]

def run_probes():
    with TemporaryDirectory() as directory:
        dest=Path(directory)/'native'
        for area in ['Core','TalCore','TalTests']:
            copytree(ROOT/'native'/area,dest/area,ignore=ignore_patterns('bin','obj'))
        copy2(ROOT/'native/Directory.Build.props',dest)
        def invoke(*args):
            return run(['dotnet',*args],cwd=dest,text=True,stdout=PIPE,stderr=STDOUT,timeout=175,
                       env={**os.environ,'DOTNET_PROCESSOR_COUNT':'1','DOTNET_DbgEnableMiniDump':'0'})
        def check(expected):
            build=invoke('build','TalTests','-m:1','-c','Release','-p:UseSharedCompilation=false','-v:q')
            if build.returncode:raise ValueError('Kein Testnachweis bei Buildfehler. '+build.stdout[-1200:])
            result=invoke('TalTests/bin/Release/net11.0/Tal.Tests.dll','--integrity')
            if expected:
                if result.returncode==0 or expected not in result.stdout or 'IntegrityTests' not in result.stdout:
                    raise ValueError('Mutation nicht gezielt erkannt. '+expected+' '+result.stdout[:600])
            elif result.returncode or 'OK Hofschutz' not in result.stdout:
                raise ValueError('Unveränderte Kopie fehlerhaft. '+result.stdout[:600])
            print('OK',expected or 'Unveränderte Referenz',flush=True)
        check(None)
        for filename,old,new,expected in PROBES:
            path=dest/filename
            text=path.read_text(encoding='utf-8')
            if text.count(old)!=1:raise ValueError('Prüfstelle nachführen. '+old)
            path.write_text(text.replace(old,new),encoding='utf-8')
            try:check(expected)
            finally:path.write_text(text,encoding='utf-8')

if __name__=='__main__':run_probes()
