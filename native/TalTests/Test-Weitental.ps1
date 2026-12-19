# Optionaler Funktionstest für das entpackte Windows-Spiel. Keine Leistungsmessung.
[CmdletBinding()]  # ↳ Ergänzt den aktuellen Ausdruck um [CmdletBinding()]
param([ValidateRange(1,3600)][int]$TimeoutSeconds = 120, [string]$Referenz29, [switch]$Grafik, [ValidateNotNullOrEmpty()][string]$Spielprotokoll, [ValidateNotNullOrEmpty()][string]$Neustartprotokoll)  # ↳ Legt Eingabeparameter für den Aufruf fest.

Set-StrictMode -Version 2.0  # ↳ Ergänzt den aktuellen Ausdruck um Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'  # ↳ Setzt $ErrorActionPreference auf 'Stop'
$spielbeginn = 'OK WEITENTAL · Klickfolge · Handstart · Brunnen · Garten · Markt · Speicherung auf dem Weg'  # ↳ Gleiche Abschlussmeldung im Paket und beim Linux-Lauf.
$fehlermuster = '^\s*(?:FEHLER\b|(?:(?:SCRIPT|SHADER) )?ERROR:|Unhandled exception)'  # ↳ Fehler in Protokoll und Ausgabeströmen erkennen.
# Seed 263 aus Playthrough.cs. Verkauf einer Radieschenernte erhöht die Kasse von 32,00 auf 43,26 Euro.
$neustart = @(  # ↳ Ergänzt Invoke-ValleyCheck um $neustart = @(
    'OK WEITENTAL NEUSTART · Übergabe einmal · 43.26 €'  # ↳ Ergänzt Invoke-ValleyCheck um 'OK WEITENTAL NEUSTART · Übergabe…
    'OK WEITENTAL NEUSTART · Übergabe einmal · 43,26 €'  # ↳ Ergänzt Invoke-ValleyCheck um 'OK WEITENTAL NEUSTART · Übergabe…
)  # ↳ Ergänzt Invoke-ValleyCheck um ) -Resume
function Confirm-Abschluss([string]$Log, [string[]]$Expected, [string]$Prefix, [string[]]$Streams = @()) {  # ↳ Paketlauf und lokale Protokolle müssen exakt dieselbe Abschlussprüfung bestehen.
    $markers = 0  # ↳ Setzt $markers auf 0
    $observed = $null  # ↳ Setzt $observed auf $null
    foreach ($path in (@($log) + $Streams)) {  # ↳ Steuert die Schleife mit $path in @($log, $outPath, $errPath))
        foreach ($line in [IO.File]::ReadLines($path, [Text.Encoding]::UTF8)) {  # ↳ Steuert die Schleife mit $line in [IO.File]::ReadLines($path…
            if ($line -match $fehlermuster) {  # ↳ Prüft die Bedingung ($line -match…
                throw "Fehler im Protokoll. $path"  # ↳ Bricht mit "Fehler im Protokoll. $path" ab.
            }  # ↳ Ende von Invoke-ValleyCheck
            if ($path -eq $log -and $line.StartsWith($prefix, [StringComparison]::Ordinal)) {  # ↳ Prüft die Bedingung ($path -eq $log -and $line.StartsWith($prefix…
                # Die erlaubten Meldungen berücksichtigen beide lokalen Dezimalzeichen.
                if ([Array]::IndexOf($Expected, $line) -lt 0) {  # ↳ Prüft die Bedingung ([Array]::IndexOf($Expected, $line) -lt 0)
                    throw "Unerwartete Abschlussmeldung. $log"  # ↳ Bricht mit "Unerwartete Abschlussmeldung. $log" ab.
                }  # ↳ Ende von Invoke-ValleyCheck
                $markers++  # ↳ Ergänzt Invoke-ValleyCheck um $markers++
                $observed = $line  # ↳ Setzt $observed auf $line
            }  # ↳ Ende von Invoke-ValleyCheck
        }  # ↳ Ende von Invoke-ValleyCheck
    }  # ↳ Ende von Invoke-ValleyCheck
    if ($markers -ne 1) { throw "Genau eine passende Abschlussmeldung erwartet. $log" }  # ↳ Prüft die Bedingung ($markers -ne 1) { throw "Genau eine passende…
    return $observed  # ↳ Erst nach Ausschluss von Fehlern und Mehrfachmeldungen zurückgeben.
}  # ↳ Ende der Abschlussprüfung.
function Confirm-Spielproben([string]$Log) {  # ↳ Nur der reguläre Spielbeginn liefert alle Pflichtproben.
    $required = @('ABSATZWEGE', 'ÜBERBLICK', 'GEBOTE', 'KOMPOST', 'KOMPOSTWEGE', 'PLANBUCH', 'FRISCHE')  # ↳ Gemeinsame Namen für Linux und Windows.
    $lines = [IO.File]::ReadAllLines($Log, [Text.Encoding]::UTF8)  # ↳ Das Original einschließlich möglicher Fehlerzeilen lesen.
    foreach ($name in $required) {  # ↳ Jede vorgeschriebene Probe separat zählen.
        $prefix = "OK $name · "  # ↳ Der Trenner unterscheidet KOMPOST von KOMPOSTWEGE und KOMPOSTWAHL.
        $hits = 0  # ↳ Nur exakt geschriebene Marker zählen.
        foreach ($line in $lines) {  # ↳ Wiederholungen auch mit unterschiedlichem Resttext erkennen.
            if ($line.StartsWith($prefix, [StringComparison]::Ordinal)) { $hits++ }  # ↳ Großschreibung und Trennzeichen beibehalten.
        }  # ↳ Ende der Zählung.
        if ($hits -ne 1) { throw "Spielprobe $name fehlt oder ist doppelt. Treffer $hits. $Log" }  # ↳ Die fehlerhafte Probe benennen.
    }  # ↳ Ende der Pflichtproben.
    Write-Output ("{0} Spielproben bestätigt · {1}" -f $required.Count, ($required -join ', '))  # ↳ Gegenproben können die Namen direkt übernehmen.
}  # ↳ Ende der gemeinsamen Prüfung.
if ($PSBoundParameters.ContainsKey('Spielprotokoll') -or $PSBoundParameters.ContainsKey('Neustartprotokoll')) {  # ↳ Linux prüft das bestehende Protokoll ohne Windows-Start.
    if ([Environment]::OSVersion.Platform -ne [PlatformID]::Unix -or -not $IsLinux -or $PSBoundParameters.Count -ne 1) { throw 'Die Protokollvorprüfung ist nur einzeln unter Linux möglich.' }  # ↳ Den Windows-Paketlauf niemals verkürzen.
    if ($Spielprotokoll) {  # ↳ Der erste Start enthält alle Pflichtmarker.
        $log = (Resolve-Path -LiteralPath $Spielprotokoll -ErrorAction Stop).ProviderPath  # ↳ Auch relative Pfade und Leerzeichen zulassen.
        [void](Confirm-Abschluss $log $spielbeginn 'OK WEITENTAL')  # ↳ Nur einen regulär beendeten Lauf akzeptieren.
        Confirm-Spielproben $log  # ↳ Dieselbe Liste wie für das Windows-Spiel anwenden.
    } else {  # ↳ Der Neustart hat eine eigene Abschlussmeldung mit genauer Summe.
        $log = (Resolve-Path -LiteralPath $Neustartprotokoll -ErrorAction Stop).ProviderPath  # ↳ Die zweite Aufzeichnung getrennt lesen.
        Confirm-Abschluss $log $neustart 'OK WEITENTAL'  # ↳ Genau eine Übergabe und den richtigen Betrag verlangen.
    }  # ↳ Ende der Linux-Vorprüfung.
    return  # ↳ Die Vorprüfung bestätigt weder Paketlaufzeit noch Grafik oder Neustart.
}  # ↳ Im normalen Modus bleibt die Paketprüfung vollständig.
$exe = Join-Path $PSScriptRoot 'BloomAndProsper.exe'  # ↳ Setzt $exe auf Join-Path $PSScriptRoot…
if (-not [IO.File]::Exists($exe)) {  # ↳ Prüft die Bedingung (-not [IO.File]::Exists($exe))
    throw 'Spieltest.ps1 muss im Spielordner neben BloomAndProsper.exe liegen.'  # ↳ Bricht mit 'Spieltest.ps1 muss im Spielordner neben… ab.
}  # ↳ Ende von Block oder Ausdruck
$root = Join-Path ([IO.Path]::GetTempPath()) ('Weitental-' + [guid]::NewGuid().ToString('N'))  # ↳ Setzt $root auf Join-Path…
[void][IO.Directory]::CreateDirectory($root)  # ↳ Beschreibt den Parameter root)
Write-Output "Isolierter Testordner und Protokolle  $root"  # ↳ Ergänzt den aktuellen Ausdruck um Write-Output "Isolierter Testordner…

function Stop-TestGame([Diagnostics.Process]$Game) {  # ↳ Definiert die Funktion Stop-TestGame
    if ($Game.HasExited) { return }  # ↳ Prüft die Bedingung ($Game.HasExited) { return }
    # PowerShell 7 ermöglicht das Beenden des Prozessbaums. Unter Windows
    # PowerShell 5.1 steht nur die parameterlose Methode zur Verfügung.
    try {  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
        if ($Game.GetType().GetMethod('Kill', [type[]]@([bool]))) { $Game.Kill($true) }  # ↳ Prüft die Bedingung ($Game.GetType().GetMethod('Kill'…
        else { $Game.Kill() }  # ↳ Verarbeitet den übrigen Fall.
    } catch {  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
        if (-not $Game.HasExited) { $Game.Kill() }  # ↳ Prüft die Bedingung (-not $Game.HasExited) { $Game.Kill() }
    }  # ↳ Ende von Stop-TestGame
    if (-not $Game.WaitForExit(5000)) { throw "Spielprozess $($Game.Id) konnte nicht beendet werden." }  # ↳ Prüft die Bedingung (-not $Game.WaitForExit(5000)) { throw…
}  # ↳ Ende von Stop-TestGame

function Invoke-ValleyCheck([string]$Stage, [string[]]$Expected, [switch]$Resume, [switch]$Altstand, [switch]$Render) {  # ↳ Definiert die Funktion Invoke-ValleyCheck
    $log = Join-Path $root ($Stage + '.log')  # ↳ Setzt $log auf Join-Path $root ($Stage + '.log')
    $outPath = Join-Path $root ($Stage + '.stdout.txt')  # ↳ Setzt $outPath auf Join-Path $root ($Stage +…
    $errPath = Join-Path $root ($Stage + '.stderr.txt')  # ↳ Setzt $errPath auf Join-Path $root ($Stage +…
    $game = [Diagnostics.Process]::new()  # ↳ Setzt $game auf [Diagnostics.Process]::new()
    $started = $false  # ↳ Setzt $started auf $false
    $outFile = $null  # ↳ Setzt $outFile auf $null
    $errFile = $null  # ↳ Setzt $errFile auf $null
    try {  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
        $info = $game.StartInfo  # ↳ Setzt $info auf $game.StartInfo
        $info.FileName = $exe  # ↳ Setzt $info.FileName auf $exe
        $info.WorkingDirectory = $PSScriptRoot  # ↳ Setzt $info.WorkingDirectory auf $PSScriptRoot
        $info.UseShellExecute = $false  # ↳ Setzt $info.UseShellExecute auf $false
        $info.CreateNoWindow = $true  # ↳ Setzt $info.CreateNoWindow auf $true
        $info.RedirectStandardOutput = $true  # ↳ Setzt $info.RedirectStandardOutput auf $true
        $info.RedirectStandardError = $true  # ↳ Setzt $info.RedirectStandardError auf $true
        # Only the test child sees this environment. No SDK, package cache or
        # model preferences are needed to run the extracted game.
        foreach ($key in @($info.EnvironmentVariables.Keys)) {  # ↳ Steuert die Schleife mit $key in @($info.EnvironmentVariables.Keys))
            if ($key -match '^(DOTNET|MSBUILD|NUGET|CORECLR|COMPlus|GODOT|BLOOM_)') {  # ↳ Prüft die Bedingung ($key -match…
                $info.EnvironmentVariables.Remove($key)  # ↳ Ruft $info.EnvironmentVariables.Remove auf.
            }  # ↳ Ende von Invoke-ValleyCheck
        }  # ↳ Ende von Invoke-ValleyCheck
        $info.EnvironmentVariables['PATH'] = "$env:SystemRoot\System32;$env:SystemRoot"  # ↳ Setzt $info.EnvironmentVariables['PATH'] auf "$env:SystemRoot\System32;$env:Sys…
        $info.EnvironmentVariables['DOTNET_ROOT'] = Join-Path $root 'KeinSDK'  # ↳ Setzt $info.EnvironmentVariables['DOTNET_ROOT'] auf Join-Path $root 'KeinSDK'
        $info.EnvironmentVariables['DOTNET_MULTILEVEL_LOOKUP'] = '0'  # ↳ Setzt $info.EnvironmentVariables['DOTNET_MULTILEVEL_LOOKUP'] auf '0'
        $info.EnvironmentVariables['APPDATA'] = Join-Path $root 'AppData'  # ↳ Setzt $info.EnvironmentVariables['APPDATA'] auf Join-Path $root 'AppData'
        $info.EnvironmentVariables['LOCALAPPDATA'] = Join-Path $root 'LocalAppData'  # ↳ Setzt $info.EnvironmentVariables['LOCALAPPDATA'] auf Join-Path $root 'LocalAppData'
        $info.EnvironmentVariables['BLOOM_TAL_QA'] = $root  # ↳ Setzt $info.EnvironmentVariables['BLOOM_TAL_QA'] auf $root
        $info.Arguments = '--log-file "' + $log + '" --headless --fixed-fps 60 -- --tal-check --paketlaufzeit'  # ↳ Setzt $info.Arguments auf '--log-file "' + $log + '"…
        if ($Render) {  # ↳ Prüft die Bedingung ($Render)
            $info.EnvironmentVariables['BLOOM_TAL_QA'] = Join-Path $root 'Grafikdaten'  # ↳ Setzt $info.EnvironmentVariables['BLOOM_TAL_QA'] auf Join-Path $root 'Grafikdaten'
            [void][IO.Directory]::CreateDirectory($info.EnvironmentVariables['BLOOM_TAL_QA'])  # ↳ Beschreibt den Parameter info.EnvironmentVariables['BLOOM_TAL_QA'])
            $info.WindowStyle = [Diagnostics.ProcessWindowStyle]::Hidden  # ↳ Setzt $info.WindowStyle auf [Diagnostics.ProcessWindowStyle]::…
            $info.Arguments = '--log-file "' + $log + '" --windowed --resolution 1280x720 --position 4096,4096 --disable-vsync --audio-driver Dummy --rendering-method gl_compatibility --fixed-fps 60 -- --tal-check --paketlaufzeit --tal-grafik'  # ↳ Setzt $info.Arguments auf '--log-file "' + $log + '"…
        }  # ↳ Ende von Invoke-ValleyCheck
        if ($Altstand) { $info.Arguments += ' --alt29' }  # ↳ Prüft die Bedingung ($Altstand) { $info.Arguments += ' --alt29' }
        if ($Resume) { $info.Arguments += ' --resume' }  # ↳ Prüft die Bedingung ($Resume) { $info.Arguments += ' --resume' }
        $outFile = [IO.File]::Create($outPath)  # ↳ Setzt $outFile auf [IO.File]::Create($outPath)
        $errFile = [IO.File]::Create($errPath)  # ↳ Setzt $errFile auf [IO.File]::Create($errPath)
        $started = $game.Start()  # ↳ Setzt $started auf $game.Start()
        if (-not $started) { throw "Start fehlgeschlagen. $log" }  # ↳ Prüft die Bedingung (-not $started) { throw "Start fehlgeschlagen.…

        # Beide Ausgabeströme parallel ableiten. Kein unbeschränktes Warten auf ein Rohrende.
        $stdout = $game.StandardOutput.BaseStream.CopyToAsync($outFile)  # ↳ Setzt $stdout auf $game.StandardOutput.BaseStream.Co…
        $stderr = $game.StandardError.BaseStream.CopyToAsync($errFile)  # ↳ Setzt $stderr auf $game.StandardError.BaseStream.Cop…
        $timeout = -not $game.WaitForExit($TimeoutSeconds * 1000)  # ↳ Setzt $timeout auf -not…
        if ($timeout) { Stop-TestGame $game }  # ↳ Prüft die Bedingung ($timeout) { Stop-TestGame $game }
        if (-not $stdout.Wait(5000) -or -not $stderr.Wait(5000)) {  # ↳ Prüft die Bedingung (-not $stdout.Wait(5000) -or -not…
            throw "Ausgabeströme nicht abgeschlossen. $log"  # ↳ Bricht mit "Ausgabeströme nicht abgeschlossen. $log" ab.
        }  # ↳ Ende von Invoke-ValleyCheck
        if ($timeout) { throw "$Stage nach $TimeoutSeconds s abgebrochen. $log" }  # ↳ Prüft die Bedingung ($timeout) { throw "$Stage nach $TimeoutSeconds…
        if ($game.ExitCode -ne 0) { throw "$Stage endete mit Code $($game.ExitCode). $log" }  # ↳ Prüft die Bedingung ($game.ExitCode -ne 0) { throw "$Stage endete…
    } finally {  # ↳ Ergänzt Invoke-ValleyCheck um } finally {
        try {  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            if ($started -and -not $game.HasExited) { Stop-TestGame $game }  # ↳ Prüft die Bedingung ($started -and -not $game.HasExited) {…
        } finally {  # ↳ Ergänzt Invoke-ValleyCheck um } finally {
            $game.Dispose()  # ↳ Ruft $game.Dispose auf.
            if ($null -ne $outFile) { $outFile.Dispose() }  # ↳ Prüft die Bedingung ($null -ne $outFile) { $outFile.Dispose() }
            if ($null -ne $errFile) { $errFile.Dispose() }  # ↳ Prüft die Bedingung ($null -ne $errFile) { $errFile.Dispose() }
        }  # ↳ Ende von Invoke-ValleyCheck
    }  # ↳ Ende von Invoke-ValleyCheck

    if (-not [IO.File]::Exists($log)) { throw "Godot-Protokoll fehlt. $log" }  # ↳ Prüft die Bedingung (-not [IO.File]::Exists($log)) { throw…
    $prefix = if ($Render) { 'OK GRAFIK · ' } else { 'OK WEITENTAL' }  # ↳ Setzt $prefix auf if ($Render) { 'OK GRAFIK · ' }…
    $observed = Confirm-Abschluss $log $Expected $prefix @($outPath, $errPath)  # ↳ Nur die Logdatei zählt, Fehler aller drei Ausgaben brechen ab.
    $runtime = @([IO.File]::ReadAllLines($log, [Text.Encoding]::UTF8) | Where-Object { $_ -like 'OK PAKETLAUFZEIT · *' })  # ↳ Setzt $runtime auf @([IO.File]::ReadAllLines($log…
    if ($runtime.Count -ne 1) { throw "Paketlaufzeit nicht bestätigt. $log" }  # ↳ Prüft die Bedingung ($runtime.Count -ne 1) { throw "Paketlaufzeit…
    Write-Output $runtime[0]  # ↳ Ergänzt Invoke-ValleyCheck um Write-Output $runtime[0]
    if ($Render) {  # ↳ Prüft die Bedingung ($Render)
        $records = [IO.File]::ReadAllLines($log, [Text.Encoding]::UTF8)  # ↳ Setzt $records auf [IO.File]::ReadAllLines($log…
        foreach ($name in @('BLOOM ATMOSPHERE','TIEFENPUFFER','BODENKARTEN')) {  # ↳ Steuert die Schleife mit $name in @('BLOOM…
            if (@($records | Where-Object { $_ -like "OK $name · *" }).Count -ne 1) {  # ↳ Prüft die Bedingung (@($records | Where-Object { $_ -like "OK $name…
                throw "Grafiknachweis $name fehlt oder ist doppelt. $log"  # ↳ Bricht mit "Grafiknachweis $name fehlt oder ist doppelt.… ab.
            }  # ↳ Ende von Invoke-ValleyCheck
        }  # ↳ Ende von Invoke-ValleyCheck
        if (-not ($records -match 'OpenGL .*Compatibility')) { throw "Compatibility fehlt. $log" }  # ↳ Prüft die Bedingung (-not ($records -match 'OpenGL…
    }  # ↳ Ende von Invoke-ValleyCheck
    elseif (-not $Resume -and -not $Altstand) {  # ↳ Prüft die Bedingung (-not $Resume -and -not $Altstand)
        Confirm-Spielproben $log  # ↳ Dieselben Spielproben wie im Linux-Protokoll verlangen.
    }  # ↳ Ende von Invoke-ValleyCheck
    Write-Output $observed  # ↳ Ergänzt Invoke-ValleyCheck um Write-Output $observed
}  # ↳ Ende von Invoke-ValleyCheck

Invoke-ValleyCheck 'Spielbeginn' $spielbeginn  # ↳ Ergänzt Invoke-ValleyCheck um Invoke-ValleyCheck 'Spielbeginn'…
$save = Join-Path (Join-Path $root 'isolated') 'Tal-3.bloomtal'  # ↳ Setzt $save auf Join-Path (Join-Path $root…
if (-not [IO.File]::Exists($save) -or [IO.FileInfo]::new($save).Length -eq 0) {  # ↳ Prüft die Bedingung (-not [IO.File]::Exists($save) -or…
    throw "Der Spielstand unterwegs fehlt. $save"  # ↳ Bricht mit "Der Spielstand unterwegs fehlt. $save" ab.
}  # ↳ Ende von Invoke-ValleyCheck
Invoke-ValleyCheck 'Neustart' $neustart -Resume  # ↳ Beide lokalen Schreibweisen des Erlöses zulassen.
Write-Output 'Beide Funktionstests erfolgreich.'  # ↳ Ergänzt Invoke-ValleyCheck um Write-Output 'Beide Funktionstests…

if ($Grafik) {  # ↳ Prüft die Bedingung ($Grafik)
    Invoke-ValleyCheck 'Grafik' 'OK GRAFIK · 6 Profile · 30 Einzelwerte · Datei und Rücknahme · Hof unverändert · 600er Fenster · JSON' -Render  # ↳ Ergänzt Invoke-ValleyCheck um Invoke-ValleyCheck 'Grafik' 'OK…
}  # ↳ Ende von Invoke-ValleyCheck
if ($Referenz29) {  # ↳ Prüft die Bedingung ($Referenz29)
    $old = Join-Path $root 'Altstand'  # ↳ Setzt $old auf Join-Path $root 'Altstand'
    $slots = Join-Path $old 'isolated'  # ↳ Setzt $slots auf Join-Path $old 'isolated'
    [void][IO.Directory]::CreateDirectory($slots)  # ↳ Beschreibt den Parameter slots)
    $known = @(  # ↳ Setzt $known auf @(
        @('Schaugarten029.bloomtal', 'Tal-1.bloomtal', '3ed5f84a6df2b8b7bfc433eae59a4ddf8838826f40f6931f4ce2d38e3603ae9c'),  # ↳ Konfiguriert die folgende Deklaration mit @('Schaugarten029.bloomtal', 'Tal-1.bloomtal'…
        @('Markt029.bloomtal', 'Tal-2.bloomtal', '32bf57a54f89853680ea6f0a1ed6088959438f9703df4ead90abf40399b7adf3')  # ↳ Konfiguriert die folgende Deklaration mit @('Markt029.bloomtal', 'Tal-2.bloomtal'…
    )  # ↳ Ende von Invoke-ValleyCheck
    foreach ($row in $known) {  # ↳ Steuert die Schleife mit $row in $known)
        $source = Join-Path $Referenz29 $row[0]  # ↳ Setzt $source auf Join-Path $Referenz29 $row[0]
        $destination = Join-Path $slots $row[1]  # ↳ Setzt $destination auf Join-Path $slots $row[1]
        Copy-Item -LiteralPath $source -Destination $destination -ErrorAction Stop  # ↳ Ergänzt Invoke-ValleyCheck um Copy-Item -LiteralPath $source…
        if ((Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash -ne $row[2]) {  # ↳ Prüft die Bedingung ((Get-FileHash -LiteralPath $destination…
            throw "Die Kopie der Referenzdatei ist unbekannt. $destination"  # ↳ Bricht mit "Die Kopie der Referenzdatei ist unbekannt.… ab.
        }  # ↳ Ende von Invoke-ValleyCheck
    }  # ↳ Ende von Invoke-ValleyCheck
    $root = $old  # ↳ Setzt $root auf $old
    Invoke-ValleyCheck 'Altstand' 'OK WEITENTAL ALTSTAND · 0.2.0.29 · Garten gepflegt und Marktauftrag einmal abgerechnet' -Altstand  # ↳ Ergänzt Invoke-ValleyCheck um Invoke-ValleyCheck 'Altstand' 'OK…
}  # ↳ Ende von Invoke-ValleyCheck
