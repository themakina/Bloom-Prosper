[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Godot,
    [string]$Output,
    [switch]$Gezielt
)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$engine=(Resolve-Path -LiteralPath $Godot).Path
if (-not $Output) { $Output=Join-Path $root 'dist' }
$Output=[IO.Path]::GetFullPath($Output)
$release='Bloom-Prosper-0.2.0.30-Windows-x64'
$stage=Join-Path $Output ($release+'-'+[guid]::NewGuid().ToString('N').Substring(0,8))
$folder=Join-Path $stage $release
$zip=Join-Path $stage ($release+'.zip')
New-Item -ItemType Directory -Path $folder -Force | Out-Null
function Invoke-Verified {
    param([string]$Program,[string[]]$Arguments)
    & $Program @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Program failed ($LASTEXITCODE)" }
}
Push-Location $root
try {
    if ((& $engine --version | Out-String) -notmatch '4\.5\.1\.stable\.mono') { throw 'Godot 4.5.1 .NET required' }
    Invoke-Verified 'dotnet' @('build','native/TalTests','-c','Release','-m:1','-p:UseSharedCompilation=false')
    # The default test runner does not include the separate garden checks.
    Invoke-Verified 'dotnet' @('native/TalTests/bin/Release/net8.0/Tal.Tests.dll','--regen')
    if (!$Gezielt) {
        Invoke-Verified 'dotnet' @('native/TalTests/bin/Release/net8.0/Tal.Tests.dll')
        Invoke-Verified 'dotnet' @('native/TalTests/bin/Release/net8.0/Tal.Tests.dll','--habitat-years','20')
    }
    Invoke-Verified 'dotnet' @('build','native/Tal/BloomAndProsper.csproj','-m:1','-p:UseSharedCompilation=false')
    $client=Join-Path $root 'native/Tal'
    Invoke-Verified $engine @('--headless','--path',$client,'--import')
    $old=$env:BLOOM_TAL_QA
    $launch=@('--headless','--path',$client,'--fixed-fps','60','--','--tal-check')
    try {
        $env:BLOOM_TAL_QA=Join-Path $stage 'Sommermorgen'
        Invoke-Verified $engine @('--headless','--path',$client,'--fixed-fps','60','--','--tal-bench','--tal-regen')
        if (!$Gezielt) {
            $env:BLOOM_TAL_QA=Join-Path $stage 'Probe'
            Invoke-Verified $engine $launch
            Invoke-Verified $engine ($launch + @('--resume'))
            $env:BLOOM_TAL_QA=Join-Path $stage 'Hilfeziele'
            Invoke-Verified $engine ($launch + @('--tal-hilfeziele'))
            $env:BLOOM_TAL_QA=Join-Path $stage 'Vegetation'
            Invoke-Verified $engine ($launch + @('--tal-grafik'))
        }
    } finally { $env:BLOOM_TAL_QA=$old }
    $exe=Join-Path $folder 'BloomAndProsper.exe'
    # Godot runs dotnet publish itself. Persistent build workers can inherit
    # the Windows console wrapper's pipes and keep the export waiting at exit.
    $reuse=$env:MSBUILDDISABLENODEREUSE
    $shared=$env:UseSharedCompilation
    try {
        $env:MSBUILDDISABLENODEREUSE='1'
        $env:UseSharedCompilation='false'
        Invoke-Verified $engine @('--headless','--path',$client,'--export-release','Windows Desktop',$exe)
    } finally {
        $env:MSBUILDDISABLENODEREUSE=$reuse
        $env:UseSharedCompilation=$shared
    }
    $runtime=Join-Path $folder 'data_BloomAndProsper_windows_x86_64'
    foreach ($path in @($exe,(Join-Path $folder 'BloomAndProsper.pck'),(Join-Path $runtime 'Bloom.Core.dll'),
        (Join-Path $runtime 'Tal.Core.dll'),(Join-Path $runtime 'GodotSharp.dll'),(Join-Path $runtime 'BloomAndProsper.dll'),
        (Join-Path $runtime 'coreclr.dll'),(Join-Path $runtime 'hostfxr.dll'))) {
        if (-not (Test-Path -LiteralPath $path) -or (Get-Item -LiteralPath $path).Length -eq 0) {
            throw "Export incomplete: $path"
        }
    }
    Copy-Item -LiteralPath 'native/Licenses' -Destination $folder -Recurse
    Copy-Item -LiteralPath 'native/TalTests/Start-Modell.ps1' -Destination $folder
    Copy-Item -LiteralPath 'native/TalTests/Forward-Plus.cmd' -Destination $folder
    Copy-Item -LiteralPath 'native/TalTests/SPIELSTART.txt' -Destination $folder
    Copy-Item -LiteralPath 'native/TalTests/Test-Weitental.ps1' -Destination (Join-Path $folder 'Spieltest.ps1')
    Copy-Item -LiteralPath 'native/TalTests/Bildvergleich.ps1' -Destination $folder
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory($folder,$zip,[IO.Compression.CompressionLevel]::Optimal,$true)
    Get-FileHash -LiteralPath $zip -Algorithm SHA256
    Write-Output "ZIP=$zip"
} finally { Pop-Location }
