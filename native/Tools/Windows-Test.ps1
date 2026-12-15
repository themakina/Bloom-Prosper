# Optionaler Windows-Test. Verwendet ausschliesslich einen neuen Testordner.
[CmdletBinding()]
param()
$ErrorActionPreference='Stop'
$exe=Join-Path $PSScriptRoot 'BloomAndProsper.exe'
if (-not (Test-Path -LiteralPath $exe)) { throw 'Please run the copy shipped beside BloomAndProsper.exe' }
$previous=$env:BLOOM_QA
try {
    $env:BLOOM_QA=Join-Path ([IO.Path]::GetTempPath()) ('Bloom-Test-'+[guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $env:BLOOM_QA | Out-Null
    foreach ($test in @('garden','restart')) {
        $log=Join-Path $env:BLOOM_QA ($test+'.log')
        $arguments='--log-file "'+$log+'" --fixed-fps 60 -- --test-garden'
        if($test -eq 'restart') { $arguments+=' --resume' }
        $app=Start-Process -FilePath $exe -WorkingDirectory $PSScriptRoot -ArgumentList $arguments -PassThru
        if(-not $app.WaitForExit(120000)) { throw "Timeout: $log" }
        $message=if ($test -eq 'restart') {'OK RESTART'} else {'OK SPIELTEST'}
        if ($app.ExitCode -ne 0 -or -not (Select-String -LiteralPath $log -Pattern $message -SimpleMatch)) { throw "Check failed: $log" }
    }
    Write-Output "OK. Logs and screenshots: $env:BLOOM_QA"
} finally { $env:BLOOM_QA=$previous }
