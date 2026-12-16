# Isolated, uncapped real-time scene measurement. No personal save directory is used.
[CmdletBinding()]
param(
    [ValidateSet('Niedrig','Mittel','Hoch','Ultra','Sehr hoch','Ultra+')][string[]]$Profile=@('Mittel','Hoch'),
    [ValidateSet('gl_compatibility','forward_plus','mobile')][string]$Renderer='gl_compatibility',
    [ValidateRange(30,3600)][int]$TimeoutSeconds=600
)
Set-StrictMode -Version 2.0
$ErrorActionPreference='Stop'
$exe=Join-Path $PSScriptRoot 'BloomAndProsper.exe'
if (-not [IO.File]::Exists($exe)) {throw 'Bildvergleich.ps1 neben BloomAndProsper.exe ausführen.'}
$root=Join-Path ([Environment]::GetFolderPath('MyDocuments')) ('Bloom-Messung-'+[guid]::NewGuid().ToString('N'))
Write-Output "Lokale Messwerte  $root"
$names=@('Niedrig','Mittel','Hoch','Ultra','Sehr hoch','Ultra+')
$poses=@('Start','Garten','Ufer','Abend','Dorf','Region')
# Separate the timing proof from visual acceptance. No image readback.
function Test-BloomMeasurement($Row) {
    if ($Row.frames -ne 100 -or $Row.durations.Count -ne 100 -or $Row.round -ne 1 -or
        $Row.end -cnotmatch '^[A-F0-9]{64}$' -or $Row.pos.Count -ne 6 -or
        $Row.draws -le 0 -or $Row.objects -le 0 -or $Row.primitives -le 0 -or
        $Row.rss -le 0 -or $Row.nodes -le 0 -or $Row.orphans -ne 0) {return $false}
    $total=0.0
    $worst=0.0
    foreach ($t in $Row.durations) {
        if ($t -le 0 -or [double]::IsInfinity($t) -or [double]::IsNaN($t)) {return $false}
        $total+=[double]$t
        $worst=[math]::Max($worst,[double]$t)
    }
    # Exactly 100 samples here, so one percent is the single slowest frame.
    return ([math]::Abs($Row.frameMs - $total/100) -lt 0.00001 -and
            [math]::Abs($Row.fps - 100000/$total) -lt 0.00001 -and
            [math]::Abs($Row.low - 1000/$worst) -lt 0.00001)
}
$reference=@{}
$rows=@()
foreach ($name in ($Profile | Select-Object -Unique)) {
    $level=[array]::IndexOf($names,$name)
    if ($level -lt 0) {throw 'Profil mit angegebener Schreibweise verwenden.'}
    $dest=Join-Path $root $name
    [void][IO.Directory]::CreateDirectory($dest)
    $game=[Diagnostics.Process]::new()
    $started=$false
    try {
        $info=$game.StartInfo
        $info.FileName=$exe
        $info.WorkingDirectory=$PSScriptRoot
        $info.UseShellExecute=$false
        $info.EnvironmentVariables['BLOOM_TAL_QA']=$dest
        $log=Join-Path $dest 'Godot.log'
        $info.Arguments='--log-file "'+$log+'" --windowed --resolution 1920x1080 --disable-vsync --rendering-method '+$Renderer+' -- --tal-bench --tal-licht --tal-1080p --darstellung='+$level
        $started=$game.Start()
        if (!$started -or !$game.WaitForExit(1000*$TimeoutSeconds)) {throw "Zeitlimit oder Startfehler. $dest"}
        if ($game.ExitCode -ne 0) {throw "Spiel abgebrochen. $log"}
    } finally {
        try {
            if ($started -and !$game.HasExited) {
                if ($game.GetType().GetMethod('Kill',[type[]]@([bool]))) {$game.Kill($true)} else {$game.Kill()}
                if (!$game.WaitForExit(5000)) {throw 'Spielprozess konnte nicht beendet werden.'}
            }
        } finally {$game.Dispose()}
    }
    if (Get-ChildItem -LiteralPath $dest -Recurse -File | Where-Object { $_.Extension -in @('.png','.jpg','.jpeg','.webp','.mp4','.webm','.mov','.avi','.gif') }) {
        throw "Unerwartete Medien im technischen Messlauf. $dest"
    }
    foreach ($scene in $poses) {
        $r=Get-Content -LiteralPath (Join-Path $dest ($scene+'.json')) -Raw -Encoding UTF8 | ConvertFrom-Json
        $file=Join-Path $dest ($scene+'.bloomtal')
        $sha=(Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash
        if ($r.method -ne $Renderer -or [string]::IsNullOrWhiteSpace($r.renderer) -or $r.name -ne $scene -or
            $r.start -ne $sha -or $r.width -ne 1920 -or $r.height -ne 1080 -or $r.profile -ne $name -or
            !(Test-BloomMeasurement $r)) { throw "Kein gültiger Vergleich. $dest / $scene / $($r.method)" }
        $key=@($r.start,$r.end,$r.weather,$r.time,$r.distance,$r.pitch,$r.yaw,($r.pos -join ','),$r.renderer) -join '|'
        if($reference.ContainsKey($scene) -and $reference[$scene] -ne $key) {throw "Ungleicher Spielstand, Gerät oder Perspektive. $scene"}
        $reference[$scene]=$key
        $rows += [pscustomobject]@{Szene=$scene;Profil=$name;FPS=$r.fps;Tiefwert=$r.low;Bildzeit_ms=$r.frameMs;Aufrufe=$r.draws;RAM_Bytes=$r.rss;Ladezeit_ms=$r.buildMs;Knoten=$r.nodes;Ressourcen=$r.resources;Renderer=$r.method;Gerät=$r.renderer}
    }
}
$rows | Export-Csv -LiteralPath (Join-Path $root 'Vergleich.csv') -UseCulture -NoTypeInformation -Encoding UTF8
$rows | Format-Table Szene,Profil,FPS,Tiefwert,Bildzeit_ms,Aufrufe
