# Local only. Download is opt-in. No weights, keys, or game saves in the game package.
[CmdletBinding()]
param(
    [ValidateSet('Auto','Qwen4','Gemma4','Klein')][string]$Profil = 'Auto',
    [ValidateSet('CPU','Hybrid','GPU')][string]$Betrieb = 'CPU',
    [ValidateRange(1024,65535)][int]$Port = 8080,
    [ValidateRange(1,150)][int]$Schichten = 10,
    [string]$Server, [string]$Ordner, [switch]$Herunterladen, [switch]$Pruefen, [switch]$Trotzdem
)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
# Installed memory in bytes, 0 if unknown. Windows PowerShell 5.1 and PowerShell 7 read it through CIM.
function Get-Arbeitsspeicher {
    try { return [long](Get-CimInstance -ClassName Win32_ComputerSystem -ErrorAction Stop).TotalPhysicalMemory } catch { }
    try { return 1KB*[long]((Get-Content -LiteralPath '/proc/meminfo' -TotalCount 1 -ErrorAction Stop) -replace '\D','') } catch { }
    return 0L
}
# Picks the profile for this machine and returns it with a line for the player.
# Each profile needs a machine of a certain size next to the game and the system. Windows reports a little
# less than the installed memory, hence limits below the installed sizes:
# Qwen4-35B-A3B maps 32.8 GiB of weights and needs 48 GB (limit 44 GiB), Gemma 4 12B about 7 GiB and needs
# 16 GB (limit 12 GiB). Klein, Gemma 4 E2B with about 3 GiB, fits every machine and answers within seconds.
# On a smaller machine the game would refuse every request, so a CPU start stops here, before any download,
# unless -Trotzdem is given. A GPU or hybrid start only gets a note, because video memory carries part of the model.
function Select-Profil([string]$Wahl,[long]$Speicher,[string]$Modus,[bool]$Erzwingen) {
    $gb=[math]::Round($Speicher/1GB)
    if ($Wahl -eq 'Auto') {
        if ($Speicher -ge 44GB) { return 'Qwen4',"Profil Qwen4: $gb GB Arbeitsspeicher. Mit -Profil Gemma4 oder -Profil Klein startet ein kleineres Modell." }
        if ($Speicher -le 0) { return 'Gemma4','Profil Gemma4: Arbeitsspeicher unbekannt. Qwen4 braucht 48 GB und startet mit -Profil Qwen4, -Profil Klein passt auf jeden Rechner.' }
        if ($Speicher -ge 12GB) { return 'Gemma4',"Profil Gemma4: $gb GB Arbeitsspeicher. Qwen4 braucht einen Rechner mit 48 GB. Schneller, aber einfacher antwortet -Profil Klein." }
        return 'Klein',"Profil Klein: $gb GB Arbeitsspeicher. Gemma 4 12B braucht einen Rechner mit 16 GB."
    }
    $bedarf=@{ Qwen4=@(44GB,'Qwen4-35B-A3B',48,'-Profil Gemma4'); Gemma4=@(12GB,'Gemma 4 12B',16,'-Profil Klein') }
    if ($bedarf.ContainsKey($Wahl) -and $Speicher -gt 0 -and $Speicher -lt $bedarf[$Wahl][0]) {
        $null,$modell,$noetig,$kleiner=$bedarf[$Wahl]
        $knapp="$modell braucht neben dem Spiel einen Rechner mit $noetig GB Arbeitsspeicher, dieser hat $gb GB."
        if ($Modus -ne 'CPU') { return $Wahl,"$knapp Im Betrieb $Modus traegt der Grafikspeicher einen Teil des Modells. Sperrt das Spiel Anfragen, mit $kleiner starten." }
        if (!$Erzwingen) { throw "$knapp Das Spiel wuerde jede Anfrage sperren. Starte mit $kleiner oder erzwinge den Start mit -Trotzdem." }
        return $Wahl,"$knapp Das Spiel wird Anfragen voraussichtlich sperren. Start erzwungen."
    }
    return $Wahl,"Profil $Wahl"
}
$Profil,$hinweis=Select-Profil $Profil (Get-Arbeitsspeicher) $Betrieb $Trotzdem.IsPresent
Write-Host $hinweis
if (!$Ordner) { $Ordner = Join-Path $PSScriptRoot 'Lokale-Modelle' }
$Ordner = [IO.Path]::GetFullPath($Ordner)
if ($Herunterladen) { [IO.Directory]::CreateDirectory($Ordner) | Out-Null }
function Get-VerifiedFile([string]$Name,[string]$Address,[string]$Sha) {
    $path=Join-Path $Ordner $Name
    if (!(Test-Path -LiteralPath $path -PathType Leaf)) {
        if (!$Herunterladen) { throw "Datei fehlt: $Name. Download nur mit -Herunterladen." }
        $temp=$path+'.part'
        Write-Host "Lade $Name. Bei Unterbrechung denselben Befehl wiederholen."
        & curl.exe --fail --location --proto '=https' --proto-redir '=https' --retry 3 --continue-at - --output $temp $Address
        if ($LASTEXITCODE -ne 0) { throw "Download fehlgeschlagen: $Name" }
        if ((Get-FileHash -LiteralPath $temp -Algorithm SHA256).Hash -ne $Sha) { throw "Pruefsumme falsch. Teildatei pruefen: $temp" }
        [IO.File]::Move($temp,$path)
    } elseif ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $Sha) {
        throw "Abweichende Datei, kein Start: $Name"
    }
    return $path
}
if (!$Server) {
    if ($Betrieb -ne 'CPU') { throw 'Fuer GPU oder Hybrid den passenden eigenen llama-server.exe mit -Server angeben.' }
    $zip='llama-b13346-bin-win-cpu-x64.zip'
    $archive=Get-VerifiedFile $zip "https://github.com/ggml-org/llama.cpp/releases/download/b13346/$zip" '83588e0f87aacc5664da812e18118e16ff45930b1a1b459b58a5d946ea55b4dc'
}
if ($Profil -eq 'Qwen4') {
    $name='qwen4-35b-a3b'
    $label='Qwen4-35B-A3B'
    $base='https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/resolve/3260a77d6f04ad2a5b227b1915b6a1d148140fad/UD-Q4_K_M'
    $file1='Qwen4-35B-A3B-UD-Q4_K_M-00001-of-00002.gguf'
    $file2='Qwen4-35B-A3B-UD-Q4_K_M-00002-of-00002.gguf'
    $model=Get-VerifiedFile $file1 "$base/$file1" 'd37d19099ff3c2eebc58c0bea9e0919fb4a1a4697d61e6081660762489b5f433'
    $null=Get-VerifiedFile $file2 "$base/$file2" '419b93856e79a6f2338160d98d3b6b75042c57786af92c3010405b7b808dc4b4'
} elseif ($Profil -eq 'Klein') {
    $name='gemma-4-e2b-it'
    $label='Gemma 4 E2B IT'
    $file1='gemma-4-E2B-it-UD-Q4_K_XL.gguf'
    $model=Get-VerifiedFile $file1 "https://huggingface.co/unsloth/gemma-4-E2B-it-GGUF/resolve/0314792d7f1f7e229411f620751375812bb9faf2/$file1" 'b52f438017efaec5debf1c0d8be690571e212a07c312f1102bbce927258cfc32'
} else {
    $name='gemma-4-12b-it'
    $label='Gemma 4 12B IT'
    $file1='gemma-4-12b-it-qat-q4_0.gguf'
    $model=Get-VerifiedFile $file1 "https://huggingface.co/google/gemma-4-12B-it-qat-q4_0-gguf/resolve/29d097773436b69ff9feafd636ab4cf873786537/$file1" '93567e57a8fe10b23569b9d9ec38cd005deedf71e29477c421a4b83f418a538b'
}
if ($Server) { $Server=(Resolve-Path -LiteralPath $Server).Path }
Write-Host "OK SHA256 $Profil"
if ($Pruefen) { return }
$bin=$null
if (!$Server) {
    $bin=Join-Path $Ordner ('cpu-'+[guid]::NewGuid().ToString('N'))
    Expand-Archive -LiteralPath $archive -DestinationPath $bin
    $Server=(Get-ChildItem -LiteralPath $bin -Recurse -File -Filter 'llama-server.exe' | Select-Object -First 1).FullName
}
$layers=switch($Betrieb) { CPU { 0 } Hybrid { $Schichten } GPU { 999 } }
Write-Host "Bloom Intelligence: $name auf 127.0.0.1 Port $Port. Schliessen mit Strg+C."
Write-Host "Im Spiel unter Esc > Bloom Intelligence > Lokales Modell '$label' und Port $Port waehlen, Anfragen zulassen, speichern."
try {
    # Without --cache-ram 0 the server keeps every request in a prompt cache of up to 8 GiB of host memory.
    # The game sends short, differing requests, so the cache only costs memory until the game's reserve blocks them.
    & $Server --host 127.0.0.1 --port $Port --alias $name --model $model --ctx-size 4096 --parallel 1 --no-repack --poll 0 --n-gpu-layers $layers --no-webui --jinja --reasoning off --cache-ram 0
    if ($LASTEXITCODE -ne 0) { throw "Der Modelldienst wurde mit Fehler $LASTEXITCODE beendet." }
} finally {
    if ($bin) { [IO.Directory]::Delete($bin,$true) }
}
