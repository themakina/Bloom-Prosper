# Optionaler Funktionstest für das entpackte Windows-Spiel. Keine Leistungsmessung.
[CmdletBinding()]
param([ValidateRange(1,3600)][int]$TimeoutSeconds = 120)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
$exe = Join-Path $PSScriptRoot 'BloomAndProsper.exe'
if (-not [IO.File]::Exists($exe)) {
    throw 'Spieltest.ps1 muss im Spielordner neben BloomAndProsper.exe liegen.'
}
$root = Join-Path ([IO.Path]::GetTempPath()) ('Weitental-' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($root)
Write-Output "Isolierter Testordner und Protokolle  $root"

function Stop-TestGame([Diagnostics.Process]$Game) {
    if ($Game.HasExited) { return }
    # PowerShell 7 ermöglicht das Beenden des Prozessbaums. Unter Windows
    # PowerShell 5.1 steht nur die parameterlose Methode zur Verfügung.
    try {
        if ($Game.GetType().GetMethod('Kill', [type[]]@([bool]))) { $Game.Kill($true) }
        else { $Game.Kill() }
    } catch {
        if (-not $Game.HasExited) { $Game.Kill() }
    }
    if (-not $Game.WaitForExit(5000)) { throw "Spielprozess $($Game.Id) konnte nicht beendet werden." }
}

function Invoke-ValleyCheck([string]$Stage, [string[]]$Expected, [switch]$Resume) {
    $log = Join-Path $root ($Stage + '.log')
    $outPath = Join-Path $root ($Stage + '.stdout.txt')
    $errPath = Join-Path $root ($Stage + '.stderr.txt')
    $game = [Diagnostics.Process]::new()
    $started = $false
    $outFile = $null
    $errFile = $null
    try {
        $info = $game.StartInfo
        $info.FileName = $exe
        $info.WorkingDirectory = $PSScriptRoot
        $info.UseShellExecute = $false
        $info.CreateNoWindow = $true
        $info.RedirectStandardOutput = $true
        $info.RedirectStandardError = $true
        $info.EnvironmentVariables['BLOOM_TAL_QA'] = $root
        $info.Arguments = '--log-file "' + $log + '" --headless --fixed-fps 60 -- --tal-check'
        if ($Resume) { $info.Arguments += ' --resume' }
        $outFile = [IO.File]::Create($outPath)
        $errFile = [IO.File]::Create($errPath)
        $started = $game.Start()
        if (-not $started) { throw "Start fehlgeschlagen. $log" }

        # Beide Ausgabeströme parallel ableiten. Kein unbeschränktes Warten auf ein Rohrende.
        $stdout = $game.StandardOutput.BaseStream.CopyToAsync($outFile)
        $stderr = $game.StandardError.BaseStream.CopyToAsync($errFile)
        $timeout = -not $game.WaitForExit($TimeoutSeconds * 1000)
        if ($timeout) { Stop-TestGame $game }
        if (-not $stdout.Wait(5000) -or -not $stderr.Wait(5000)) {
            throw "Ausgabeströme nicht abgeschlossen. $log"
        }
        if ($timeout) { throw "$Stage nach $TimeoutSeconds s abgebrochen. $log" }
        if ($game.ExitCode -ne 0) { throw "$Stage endete mit Code $($game.ExitCode). $log" }
    } finally {
        try {
            if ($started -and -not $game.HasExited) { Stop-TestGame $game }
        } finally {
            $game.Dispose()
            if ($null -ne $outFile) { $outFile.Dispose() }
            if ($null -ne $errFile) { $errFile.Dispose() }
        }
    }

    if (-not [IO.File]::Exists($log)) { throw "Godot-Protokoll fehlt. $log" }
    $markers = 0
    $observed = $null
    foreach ($path in @($log, $outPath, $errPath)) {
        foreach ($line in [IO.File]::ReadLines($path, [Text.Encoding]::UTF8)) {
            if ($line -match '^\s*(?:FEHLER\b|(?:SCRIPT )?ERROR:|Unhandled exception)') {
                throw "Fehler im Protokoll. $path"
            }
            if ($path -eq $log -and $line.StartsWith('OK WEITENTAL', [StringComparison]::Ordinal)) {
                # Godot uses the local decimal separator when printing the amount.
                if ([Array]::IndexOf($Expected, $line) -lt 0) {
                    throw "Unerwartete Abschlussmeldung. $log"
                }
                $markers++
                $observed = $line
            }
        }
    }
    if ($markers -ne 1) { throw "Genau eine passende Abschlussmeldung erwartet. $log" }
    if (-not $Resume) {
        $required = @('ABSATZWEGE', 'ÜBERBLICK', 'GEBOTE', 'KOMPOST', 'PLANBUCH', 'FRISCHE')
        $lines = [IO.File]::ReadAllLines($log, [Text.Encoding]::UTF8)
        foreach ($name in $required) {
            $prefix = "OK $name · "
            $hits = 0
            foreach ($line in $lines) {
                if ($line.StartsWith($prefix, [StringComparison]::Ordinal)) { $hits++ }
            }
            if ($hits -ne 1) { throw "Spielprobe $name fehlt oder ist doppelt. $log" }
        }
        Write-Output 'Sechs Liefer- und Lagertests erfolgreich.'
    }
    Write-Output $observed
}

Invoke-ValleyCheck 'Spielbeginn' 'OK WEITENTAL · Klickfolge · Handstart · Brunnen · Garten · Markt · Speicherung auf dem Weg'
$save = Join-Path (Join-Path $root 'isolated') 'Tal-3.bloomtal'
if (-not [IO.File]::Exists($save) -or [IO.FileInfo]::new($save).Length -eq 0) {
    throw "Der Spielstand unterwegs fehlt. $save"
}
# Seed 263 aus Playthrough.cs. Verkauf einer Radieschenernte erhöht die Kasse von 32,00 auf 43,26 Euro.
Invoke-ValleyCheck 'Neustart' @(
    'OK WEITENTAL NEUSTART · Übergabe einmal · 43.26 €'
    'OK WEITENTAL NEUSTART · Übergabe einmal · 43,26 €'
) -Resume
Write-Output 'Beide Funktionstests erfolgreich.'
