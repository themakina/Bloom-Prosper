# Checks how Start-Modell.ps1 picks the model profile, without network, model files or a running server.
# pwsh -NoProfile -File native/TalTests/Startprofil-Test.ps1 (also runs in Windows PowerShell 5.1)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$script = Join-Path $PSScriptRoot 'Start-Modell.ps1'
$errors = $null
$ast = [Management.Automation.Language.Parser]::ParseFile($script, [ref]$null, [ref]$errors)
if ($errors) { throw "Startskript nicht lesbar: $($errors[0].Message)" }
# Load only the two functions. Running the script itself would start the download path.
foreach ($name in 'Select-Profil', 'Get-Arbeitsspeicher') {
    $definition = $ast.Find({ param($node) $node -is [Management.Automation.Language.FunctionDefinitionAst] -and $node.Name -eq $name }, $true)
    if (!$definition) { throw "Funktion $name fehlt im Startskript" }
    . ([scriptblock]::Create($definition.Extent.Text))
}
function Must([bool]$Ok, [string]$What) { if (!$Ok) { throw "Startprofil · $What" } }
function Pick([string]$Wahl, [double]$Gib, [string]$Modus = 'CPU', [bool]$Erzwingen = $false) {
    Select-Profil $Wahl ([long]($Gib * 1GB)) $Modus $Erzwingen
}

# Windows reports a little less than the installed memory: 8 GB as about 7.8 GiB, 16 GB as about 15.7 GiB, 48 GB as about 47.6 GiB.
foreach ($case in @(@(7.8, 'Klein'), @(11.9, 'Klein'), @(12, 'Gemma4'), @(15.7, 'Gemma4'), @(31.8, 'Gemma4'), @(43.9, 'Gemma4'), @(44, 'Qwen4'), @(47.6, 'Qwen4'), @(63.7, 'Qwen4'), @(0, 'Gemma4'))) {
    $profil, $text = Pick 'Auto' $case[0]
    Must ($profil -eq $case[1] -and $text -like "Profil $($case[1]):*") "Auto bei $($case[0]) GiB ergibt $profil"
}
$profil, $text = Pick 'Gemma4' 15.7
Must ($profil -eq 'Gemma4') 'Gemma4 von Hand'
$stopped = $null
try { $null = Pick 'Qwen4' 15.7 } catch { $stopped = $_.Exception.Message }
Must ($stopped -like '*dieser hat 16 GB*-Profil Gemma4*-Trotzdem*') "Qwen4 auf 16 GB im CPU-Betrieb hält nicht an: $stopped"
$profil, $text = Pick 'Qwen4' 15.7 'CPU' $true
Must ($profil -eq 'Qwen4' -and $text -like '*Start erzwungen.') 'Qwen4 mit -Trotzdem'
$profil, $text = Pick 'Qwen4' 31.8 'Hybrid'
Must ($profil -eq 'Qwen4' -and $text -like '*Hybrid*Grafikspeicher*') 'Qwen4 im Hybridbetrieb mit Hinweis'
$profil, $text = Pick 'Qwen4' 0
Must ($profil -eq 'Qwen4' -and $text -eq 'Profil Qwen4') 'Qwen4 bei unbekanntem Speicher'
# Gemma 4 12B on 8 GB behaves like Qwen4 on 16 GB. The small model fits every machine.
$stopped = $null
try { $null = Pick 'Gemma4' 7.8 } catch { $stopped = $_.Exception.Message }
Must ($stopped -like '*Gemma 4 12B*16 GB*dieser hat 8 GB*-Profil Klein*-Trotzdem*') "Gemma4 auf 8 GB im CPU-Betrieb hält nicht an: $stopped"
$profil, $text = Pick 'Gemma4' 7.8 'CPU' $true
Must ($profil -eq 'Gemma4' -and $text -like '*Start erzwungen.') 'Gemma4 mit -Trotzdem'
$profil, $text = Pick 'Gemma4' 7.8 'GPU'
Must ($profil -eq 'Gemma4' -and $text -like '*GPU*Grafikspeicher*-Profil Klein*') 'Gemma4 im GPU-Betrieb mit Hinweis'
foreach ($gib in 7.8, 63.7, 0) {
    $profil, $text = Pick 'Klein' $gib
    Must ($profil -eq 'Klein' -and $text -eq 'Profil Klein') "Klein bei $gib GiB"
}

# The whole script on this machine: the choice comes first, and nothing is created or loaded without -Herunterladen.
$ram = Get-Arbeitsspeicher
Must ($ram -gt 1GB) 'Arbeitsspeicher dieses Rechners nicht lesbar'
$expected = (Select-Profil 'Auto' $ram 'CPU' $false)[0]
$folder = Join-Path ([IO.Path]::GetTempPath()) ('startprofil-' + [guid]::NewGuid().ToString('N'))
# Lines are gathered one by one, because the script stops with an error after printing its choice.
$lines = [Collections.Generic.List[string]]::new(); $failure = $null
try { & $script -Ordner $folder 6>&1 | ForEach-Object { $lines.Add("$_") } } catch { $failure = $_.Exception.Message }
Must ($lines.Count -ge 1 -and $lines[0] -like "Profil ${expected}:*") "Auswahl fehlt vor dem Download: $($lines -join ' / ')"
Must ($failure -like 'Datei fehlt: *Download nur mit -Herunterladen.') "Ohne -Herunterladen kein Abbruch vor dem Download: $failure"
$lines.Clear(); $failure = $null
try { & $script -Profil Qwen4 -Ordner $folder 6>&1 | ForEach-Object { $lines.Add("$_") } } catch { $failure = $_.Exception.Message }
if ($ram -lt 44GB) { Must ($lines.Count -eq 0 -and $failure -like '*-Trotzdem*') "Qwen4 hält auf diesem Rechner nicht an: $failure" }
else { Must ($failure -like 'Datei fehlt: *') "Qwen4 auf diesem Rechner: $failure" }
$lines.Clear(); $failure = $null
try { & $script -Profil Klein -Ordner $folder 6>&1 | ForEach-Object { $lines.Add("$_") } } catch { $failure = $_.Exception.Message }
Must ($lines.Count -ge 1 -and $lines[0] -eq 'Profil Klein' -and $failure -like 'Datei fehlt: *Download nur mit -Herunterladen.') "Klein auf diesem Rechner: $($lines -join ' / ') / $failure"
Must (!(Test-Path -LiteralPath $folder)) 'Ordner ohne -Herunterladen angelegt'
$gb = [math]::Round($ram / 1GB)
Write-Output "OK STARTPROFIL · Auto wählt Klein unter 12 GiB, Gemma4 bei 16 und 32 GB und bei unbekanntem Speicher, Qwen4 ab 48 GB · Qwen4 auf 16 GB und Gemma4 auf 8 GB halten im CPU-Betrieb vor jedem Download an und starten nur mit -Trotzdem, im Hybrid- und GPU-Betrieb mit Hinweis · Klein auf jedem Rechner · dieser Rechner $gb GB, Auto wählt $expected, ohne -Herunterladen kein Ordner und kein Download"
