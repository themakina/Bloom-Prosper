[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Godot,
    [switch]$DebugGame,
    [string]$Output
)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$engine=(Resolve-Path -LiteralPath $Godot).Path
if (-not $Output) { $Output=Join-Path $root 'dist' }
$Output=[IO.Path]::GetFullPath($Output)
$release='Bloom-Prosper-0.2.0-Windows-x64'
$mode='--export-release'
if ($DebugGame) { $mode='--export-debug'; $release+='-Debug' }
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
    $version=(& $engine --version | Out-String)
    if ($version -notmatch '4\.5\.1\.stable\.mono') { throw 'Godot 4.5.1 .NET required' }
    Invoke-Verified 'dotnet' @('run','--project','native/Checks','-c','Release','-p:UseSharedCompilation=false')
    Invoke-Verified 'dotnet' @('build','native/Client/BloomAndProsper.csproj','-p:UseSharedCompilation=false')
    $client=Join-Path $root 'native/Client'
    Invoke-Verified $engine @('--headless','--path',$client,'--import')
    $prev=$env:BLOOM_QA
    try {
        $env:BLOOM_QA=Join-Path $stage 'QA'
        Invoke-Verified $engine @('--headless','--path',$client,'--fixed-fps','60','--','--test-garden')
        Invoke-Verified $engine @('--headless','--path',$client,'--fixed-fps','60','--','--test-garden','--resume')
    } finally { $env:BLOOM_QA=$prev }
    $exe=Join-Path $folder 'BloomAndProsper.exe'
    Invoke-Verified $engine @('--headless','--path',$client,$mode,'Windows Desktop',$exe)
    $runtime=Join-Path $folder 'data_BloomAndProsper_windows_x86_64'
    foreach ($path in @($exe,(Join-Path $folder 'BloomAndProsper.pck'),(Join-Path $runtime 'Bloom.Core.dll'),
        (Join-Path $runtime 'BloomAndProsper.dll'),(Join-Path $runtime 'coreclr.dll'),(Join-Path $runtime 'hostfxr.dll'))) {
        if (-not (Test-Path -LiteralPath $path -PathType Leaf) -or (Get-Item -LiteralPath $path).Length -eq 0) {
            throw "Export incomplete: $path"
        }
    }
    Copy-Item -LiteralPath 'native/Licenses' -Destination $folder -Recurse
    Copy-Item -LiteralPath 'native/SPIELSTART.txt' -Destination $folder
    Copy-Item -LiteralPath 'native/Tools/Windows-Test.ps1' -Destination $folder
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory($folder,$zip,[IO.Compression.CompressionLevel]::Optimal,$true)
    Get-FileHash -LiteralPath $zip -Algorithm SHA256
    Write-Output "ZIP=$zip"
} finally { Pop-Location }
