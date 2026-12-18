#!/usr/bin/env bash
# Unabhängiger Katalogabgleich im echten Simulationskern. Verändert keinen Spielfortschritt.
set -euo pipefail  # ↳ Legt die Fehlerbehandlung der Shell fest.
cd "$(dirname "$0")/.."  # ↳ Ergänzt den aktuellen Ausdruck um cd "$(dirname "$0")/.."
tempdir="$(mktemp -d)"  # ↳ Setzt tempdir auf "$(mktemp -d)"
trap 'rm -rf -- "$tempdir"' EXIT  # ↳ Ergänzt den aktuellen Ausdruck um trap 'rm -rf -- "$tempdir"' EXIT
cat >"$tempdir/Probe.csproj" <<'DOTNET'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="$(Hofprojekt)" />
  </ItemGroup>
</Project>
DOTNET
cat >"$tempdir/Program.cs" <<'CS'
using Bloom;
using Tal;
static void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);}
int crops=0;
foreach(var k in Data.Book.Goods.Keys.Where(Data.Book.Crop).OrderBy(k=>Data.Book.Goods[k].Water).ToArray()){
    var g=Data.Book.Goods[k];
    Valley Sample(){
        var v=Valley.Create(263);
        v.F.Seeds[k]=1;
        Check(v.Order("hoe",new(0,0)).Ok,"Boden");v.Advance(100);
        v.F.Forecast="rain";Check(v.Finish().Ok,"Regentag");
        Check(v.Order("sow",new(0,0),k).Ok,"Saat");v.Advance(100);
        return v;
    }
    var v=Sample();var b=v.F.Tiles.Single();
    Check(b.Soil.Moisture==100&&b.Crop==k&&!v.Order("water",new(0,0)).Ok,"Sättigung");
    v.F.Forecast="sun";Check(v.Finish().Ok,"Trocken");
    int left=b.Soil.Moisture;
    Check(b.Age==1&&left==100-g.Water&&v.S.Water.Total==0,"Verbrauch "+g.Name);
    bool next=v.Game.Wet(b);
    Check(next==(left>=g.Water),"Bedarf am Folgetag");
    int expected=b.Age+(next?1:0);
    v.F.Forecast="sun";Check(v.Finish().Ok&&b.Age==expected&&v.S.Water.Total==0,"Zweiter Wachstumsschritt");
    Console.WriteLine($"{g.Name,-15} {g.Water,2} Punkte verbraucht · {left,2} übrig · weiterer Wachstumsschritt ohne Wasser {(next?"ja":"nein")}");
    crops++;
}
Check(crops==8,"Katalog geändert");
Console.WriteLine("OK 8 Kulturen · Regen vor der Saat · Gießsperre · Folgetag ohne weiteres Wasser · Seed 263");
CS
dotnet build "$tempdir/Probe.csproj" -c Release -p:Hofprojekt="$PWD/native/TalCore/Tal.Core.csproj" -p:UseSharedCompilation=false -m:1 >"$tempdir/build.log" || { cat "$tempdir/build.log";exit 1; }  # ↳ Startet dotnet build "$tempdir/Probe.csproj" -c Release…
dotnet "$tempdir/bin/Release/net8.0/Probe.dll"  # ↳ Startet dotnet "$tempdir/bin/Release/net8.0/Probe.dll"
