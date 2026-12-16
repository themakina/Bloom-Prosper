# Optionaler Funktionstest für das entpackte Windows-Spiel. Keine Leistungsmessung.
[CmdletBinding()]
param([ValidateRange(1,3600)][int]$TimeoutSeconds = 120, [string]$Referenz29, [switch]$Grafik)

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

function Invoke-ValleyCheck([string]$Stage, [string[]]$Expected, [switch]$Resume, [switch]$Altstand, [switch]$Render) {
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
        # Only the test child sees this environment. No SDK, package cache or
        # model preferences are needed to run the extracted game.
        foreach ($key in @($info.EnvironmentVariables.Keys)) {
            if ($key -match '^(DOTNET|MSBUILD|NUGET|CORECLR|COMPlus|GODOT|BLOOM_)') {
                $info.EnvironmentVariables.Remove($key)
            }
        }
        $info.EnvironmentVariables['PATH'] = "$env:SystemRoot\System32;$env:SystemRoot"
        $info.EnvironmentVariables['DOTNET_ROOT'] = Join-Path $root 'KeinSDK'
        $info.EnvironmentVariables['DOTNET_MULTILEVEL_LOOKUP'] = '0'
        $info.EnvironmentVariables['APPDATA'] = Join-Path $root 'AppData'
        $info.EnvironmentVariables['LOCALAPPDATA'] = Join-Path $root 'LocalAppData'
        $info.EnvironmentVariables['BLOOM_TAL_QA'] = $root
        $info.Arguments = '--log-file "' + $log + '" --headless --fixed-fps 60 -- --tal-check --paketlaufzeit'
        if ($Render) {
            $info.EnvironmentVariables['BLOOM_TAL_QA'] = Join-Path $root 'Grafikdaten'
            [void][IO.Directory]::CreateDirectory($info.EnvironmentVariables['BLOOM_TAL_QA'])
            $info.WindowStyle = [Diagnostics.ProcessWindowStyle]::Hidden
            $info.Arguments = '--log-file "' + $log + '" --windowed --resolution 1280x720 --position 4096,4096 --disable-vsync --audio-driver Dummy --rendering-method gl_compatibility --fixed-fps 60 -- --tal-check --paketlaufzeit --tal-grafik'
        }
        if ($Altstand) { $info.Arguments += ' --alt29' }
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
    $prefix = if ($Render) { 'OK GRAFIK · ' } else { 'OK WEITENTAL' }
    $markers = 0
    $observed = $null
    foreach ($path in @($log, $outPath, $errPath)) {
        foreach ($line in [IO.File]::ReadLines($path, [Text.Encoding]::UTF8)) {
            if ($line -match '^\s*(?:FEHLER\b|(?:(?:SCRIPT|SHADER) )?ERROR:|Unhandled exception)') {
                throw "Fehler im Protokoll. $path"
            }
            if ($path -eq $log -and $line.StartsWith($prefix, [StringComparison]::Ordinal)) {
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
    $runtime = @([IO.File]::ReadAllLines($log, [Text.Encoding]::UTF8) | Where-Object { $_ -like 'OK PAKETLAUFZEIT · *' })
    if ($runtime.Count -ne 1) { throw "Paketlaufzeit nicht bestätigt. $log" }
    Write-Output $runtime[0]
    if ($Render) {
        $records = [IO.File]::ReadAllLines($log, [Text.Encoding]::UTF8)
        foreach ($name in @('BLOOM ATMOSPHERE','TIEFENPUFFER','BODENKARTEN')) {
            if (@($records | Where-Object { $_ -like "OK $name · *" }).Count -ne 1) {
                throw "Grafiknachweis $name fehlt oder ist doppelt. $log"
            }
        }
        if (-not ($records -match 'OpenGL .*Compatibility')) { throw "Compatibility fehlt. $log" }
    }
    elseif (-not $Resume -and -not $Altstand) {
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

if ($Grafik) {
    Invoke-ValleyCheck 'Grafik' 'OK GRAFIK · 6 Profile · 30 Einzelwerte · Datei und Rücknahme · Hof unverändert · 600er Fenster · JSON' -Render
}
if ($Referenz29) {
    $old = Join-Path $root 'Altstand'
    $slots = Join-Path $old 'isolated'
    [void][IO.Directory]::CreateDirectory($slots)
    $known = @(
        @('Schaugarten029.bloomtal', 'Tal-1.bloomtal', '3ed5f84a6df2b8b7bfc433eae59a4ddf8838826f40f6931f4ce2d38e3603ae9c'),
        @('Markt029.bloomtal', 'Tal-2.bloomtal', '32bf57a54f89853680ea6f0a1ed6088959438f9703df4ead90abf40399b7adf3')
    )
    foreach ($row in $known) {
        $source = Join-Path $Referenz29 $row[0]
        $destination = Join-Path $slots $row[1]
        Copy-Item -LiteralPath $source -Destination $destination -ErrorAction Stop
        if ((Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash -ne $row[2]) {
            throw "Die Kopie der Referenzdatei ist unbekannt. $destination"
        }
    }
    $root = $old
    Invoke-ValleyCheck 'Altstand' 'OK WEITENTAL ALTSTAND · 0.2.0.29 · Garten gepflegt und Marktauftrag einmal abgerechnet' -Altstand
}
