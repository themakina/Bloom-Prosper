"""Reproduce the two independent water checks with restored Git history, Python 3.12 and .NET 8."""
import hashlib
import io
from pathlib import Path
import subprocess as sp
import tarfile
import tempfile

OLD = 'aa5989488d73f8a1066b9d9dc48eeb7d7639f5bf'
NEW = 'd89ae41d838ecc9006c12d5909529b578a71950e'

def probe(root, commit, body, generate=False):
    base = root / ('fixture' if generate else 'test') / commit
    archive = sp.check_output(['git', 'archive', commit, 'native/Directory.Build.props',
                               'native/Core', 'native/TalCore'])
    with tarfile.open(fileobj=io.BytesIO(archive)) as files:
        files.extractall(base, filter='data')
    project = base / 'native/Probe'
    project.mkdir()
    (project / 'Probe.csproj').write_text("""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType></PropertyGroup>
  <ItemGroup><ProjectReference Include="../TalCore/Tal.Core.csproj"/></ItemGroup>
</Project>""", encoding='utf-8')
    (project / 'Program.cs').write_text(body, encoding='utf-8')
    sp.run(['dotnet', 'build', str(project), '-c', 'Release', '-m:1', '-v:q',
            '-p:UseSharedCompilation=false'], check=True, cwd=root)
    args = ['generate'] if generate else []
    return sp.check_output(['dotnet', str(project / 'bin/Release/net8.0/Probe.dll'), *args],
                           cwd=root, text=True, encoding='utf-8')

REPLAY = r"""using Tal;
using Bloom;
using System.Security.Cryptography;

static void Test(bool ok,string detail){if(!ok)throw new InvalidOperationException(detail);}
static void Do(Result r)=>Test(r.Ok,r.Message);
static void Drain(Valley v){
    for(int i=0;v.Busy&&i<16000;i++)v.Advance(.05);
    Test(!v.Busy,"Arbeit blockiert");
}
if(args.Length>0){
    var v=Valley.Create(263);
    Cell[] beds=[new(0,0),new(-8,4),new(2,8),new(6,0),new(4,4),new(0,6)];
    foreach(var c in beds)Do(v.Order("hoe",c));
    Drain(v);
    foreach(var c in beds)Do(v.Order("sow",c,c.Z==4?"carrot":"radish"));
    Drain(v);
    foreach(var c in beds)Do(v.Order("water",c));
    for(int i=0;i<2000&&!(v.Player.Work>0&&v.Player.Action=="water");i++)v.Advance(.05);
    Test(v.Player.Work>0&&v.Player.Action=="water","Keine laufende Gabe");
    File.WriteAllBytes("Alt019.bloomtal",ValleyStore.Encode(v));
}
var raw=File.ReadAllBytes("Alt019.bloomtal");
var live=ValleyStore.Decode(raw);
Test(raw.SequenceEqual(ValleyStore.Encode(live)),"Rundlauf");
Console.WriteLine($"Ausgang {Convert.ToHexString(SHA256.HashData(raw))} · {live.Player.Jobs.Count} Aufträge · {live.S.Water.Can} l Kanne · {live.S.Water.Well} l Brunnen");
Drain(live);
Test(live.S.Water.Total==60&&live.F.Tiles.Count(t=>t.Soil.Moisture==100)==6,"Wasserverlust");
Do(live.Finish());
Console.WriteLine($"Folgetag {Convert.ToHexString(SHA256.HashData(ValleyStore.Encode(live)))} · {live.S.Water.Total} l verbraucht · Tag {live.F.Day} · {live.F.Money} EUR");
"""

SEARCH = r"""using Tal;
using Bloom;
using System.Diagnostics;
static void Test(bool ok,string detail){if(!ok)throw new InvalidOperationException(detail);}
static void Do(Result r)=>Test(r.Ok,r.Message);
static void Drain(Valley v){
    for(int i=0;v.Busy&&i<16000;i++)v.Advance(.05);
    Test(!v.Busy,"Arbeit blockiert");
}
var v=Valley.Create(263);
Do(v.Buy("radish",2));Drain(v);
Cell[] beds=[new(0,0),new(-8,4),new(2,8),new(6,0),new(4,4),new(0,6)];
foreach(var c in beds)Do(v.Order("hoe",c));Drain(v);
foreach(var c in beds)Do(v.Order("sow",c,"radish",c.Z==4?-2:0));Drain(v);
var template=ValleyStore.Encode(v);
var rng=new Random(220);
int skip=0,all=0,best=0,competitors=0,cases=0;
List<double> timings=[];
for(int n=0;n<240;n++){
    v=ValleyStore.Decode(template);
    int available=1+n%40;
    v.S.Water.Can=rng.Next(Math.Min(available,12)+1);
    v.S.Water.Well=available-v.S.Water.Can;
    var requirements=new int[6];
    var start=new int[6];
    for(int i=0;i<6;i++){
        var c=beds[i];var tile=v.F.Find(v.At(c)!.Id)!;
        int goal=c.Z==4?23:45;
        int moisture=rng.Next(goal);
        if(n%80==0)moisture=0;
        tile.Soil.Moisture=start[i]=moisture;
        int d=0;
        while(moisture+10*d<goal)d++;
        requirements[i]=d;
        Do(v.Order("water",c));
    }
    var q=GardenRun.Begin(v)!;
    Test(q.CanRation&&!q.CrossesNight,"Kein Vorschlag");
    var bytes=ValleyStore.Encode(v);
    int max=0;
    for(int bits=0;bits<64;bits++){
        int water=0,count=0;
        for(int i=0;i<6;i++)if((bits&(1<<i))!=0){water+=requirements[i];count++;}
        if(water<=available)max=Math.Max(max,count);
        competitors++;
    }
    var timer=Stopwatch.StartNew();
    bool plan=q.Ration();
    timings.Add(timer.Elapsed.TotalMilliseconds);
    Test(ValleyStore.Encode(v).SequenceEqual(bytes),"Zustand vor Bestätigung verändert");
    Test(plan==(max!=0),"Falsche Lösbarkeit "+n);
    cases++;
    if(max==0){skip++;continue;}
    if(max==6)all++;
    Test(q.Stops.Count==max&&q.Missing==0,"Teilmenge "+n);
    Do(q.Apply(v));
    v=ValleyStore.Decode(ValleyStore.Encode(v));Drain(v);
    int got=0,total=0;
    for(int i=0;i<6;i++){
        var t=v.F.Find(v.At(beds[i])!.Id)!;
        if(t.Soil.Moisture!=start[i]){
            got++;total+=requirements[i];
            Test(t.Soil.Moisture==start[i]+10*requirements[i]&&v.Game.Wet(t),"Falsche Menge "+n);
        }
    }
    Test(got==max&&total==v.S.Water.Total&&available==total+v.S.Water.Well+v.S.Water.Can,"Verbrauch "+n);
    best+=got;
}
timings.Sort();
Console.WriteLine($"OK Sparrunde · Zufallsfolge 220 · {cases} Vergleiche · {competitors} Teilmengen · {all} mal alle Beete · {skip} mal keine vollständige Gabe · {best} ausgeführte Gaben");
Console.WriteLine(FormattableString.Invariant($"Nur Ration(), sechs Aufträge, Linux, {timings.Count} Stichproben · Median {timings[119]:F4} ms · P95 {timings[227]:F4} ms"));
"""

if __name__ == '__main__':
    with tempfile.TemporaryDirectory() as work:
        root = Path(work)
        earlier = probe(root, OLD, REPLAY, True)
        current = probe(root, NEW, REPLAY)
        fixture = root / 'Alt019.bloomtal'
        sample = Path(__file__).with_name(fixture.name)
        if earlier != current or hashlib.sha256(fixture.read_bytes()).digest() != hashlib.sha256(sample.read_bytes()).digest():
            raise ValueError('Abweichender Spielstand oder Folgetag')
        print('OK 0.2.0.19 → 0.2.0.20 · identisches Ergebnis')
        print(current, end='')
    with tempfile.TemporaryDirectory() as work:
        print(probe(Path(work), NEW, SEARCH), end='')
