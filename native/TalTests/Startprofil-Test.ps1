# Checks how Start-Modell.ps1 picks the model profile, without network, model files or a running server.
# pwsh -NoProfile -File native/TalTests/Startprofil-Test.ps1 (also runs in Windows PowerShell 5.1)
Set-StrictMode -Version Latest  # ↳ Ergänzt den aktuellen Ausdruck um Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'  # ↳ Setzt $ErrorActionPreference auf 'Stop'
$script = Join-Path $PSScriptRoot 'Start-Modell.ps1'  # ↳ Setzt $script auf Join-Path $PSScriptRoot…
$errors = $null  # ↳ Setzt $errors auf $null
$ast = [Management.Automation.Language.Parser]::ParseFile($script, [ref]$null, [ref]$errors)  # ↳ Setzt $ast auf [Management.Automation.Language.Pa…
if ($errors) { throw "Startskript nicht lesbar: $($errors[0].Message)" }  # ↳ Prüft die Bedingung ($errors) { throw "Startskript nicht lesbar:…
# Für die Einzelproben laden wir nur die Funktionen aus dem Starter.
foreach ($name in 'Select-Profil', 'Get-Arbeitsspeicher', 'Get-VerifiedFile', 'New-ServerFolder') {  # ↳ Nur die vier isoliert prüfbaren Funktionen laden
    $definition = $ast.Find({ param($node) $node -is [Management.Automation.Language.FunctionDefinitionAst] -and $node.Name -eq $name }, $true)  # ↳ Setzt $definition auf $ast.Find({ param($node) $node…
    if (!$definition) { throw "Funktion $name fehlt im Startskript" }  # ↳ Prüft die Bedingung (!$definition) { throw "Funktion $name fehlt im…
    . ([scriptblock]::Create($definition.Extent.Text))  # ↳ Führt die Aufrufkette mit . fort.
}  # ↳ Ende von Block oder Ausdruck
function Must([bool]$Ok, [string]$What) { if (!$Ok) { throw "Startprofil · $What" } }  # ↳ Definiert die Funktion Must
function Pick([string]$Wahl, [double]$Gib, [string]$Modus = 'CPU', [bool]$Erzwingen = $false) {  # ↳ Definiert die Funktion Pick
    Select-Profil $Wahl ([long]($Gib * 1GB)) $Modus $Erzwingen  # ↳ Ergänzt Pick um Select-Profil $Wahl ([long]($Gib *…
}  # ↳ Ende von Pick

# Windows reports a little less than the installed memory: 8 GB as about 7.8 GiB, 16 GB as about 15.7 GiB, 48 GB as about 47.6 GiB.
foreach ($case in @(@(7.8, 'Klein'), @(11.9, 'Klein'), @(12, 'Gemma4'), @(15.7, 'Gemma4'), @(31.8, 'Gemma4'), @(43.9, 'Gemma4'), @(44, 'Qwen4'), @(47.6, 'Qwen4'), @(63.7, 'Qwen4'), @(0, 'Gemma4'))) {  # ↳ Steuert die Schleife mit $case in @(@(7.8, 'Klein'), @(11.9, 'Klein')…
    $profil, $text = Pick 'Auto' $case[0]  # ↳ Ergänzt Pick um $profil, $text = Pick 'Auto'…
    Must ($profil -eq $case[1] -and $text -like "Profil $($case[1]):*") "Auto bei $($case[0]) GiB ergibt $profil"  # ↳ Ergänzt Pick um Must ($profil -eq $case[1] -and…
}  # ↳ Ende von Pick
foreach ($case in @(@((12GB-1),'Klein',12287),@(12GB,'Gemma4',12288),@((44GB-1),'Gemma4',45055),@(44GB,'Qwen4',45056))) {  # ↳ Unterkante und ein Byte weniger gegenüberstellen.
    $profil,$text=Select-Profil 'Auto' $case[0] 'CPU' $false  # ↳ Die reale Auswahl ohne Starter und Download aufrufen.
    Must ($profil -eq $case[1] -and $text -like "*$($case[2]) MiB erkannt*") "Falsche Speicheranzeige bei $($case[0]) Byte"  # ↳ Der Text darf die Sperre nicht durch Aufrunden verschleiern.
}  # ↳ Beide Schwellwerte sind getrennt geprüft.
foreach ($case in @(@((12GB-1),'Klein'),@(12GB,'Gemma4'),@((44GB-1),'Gemma4'))) {  # ↳ Auch kleine Maschinen sollen direkt ein wählbares Profil erhalten.
    $stopped=$null  # ↳ Die letzte Sperre nicht weiterverwenden.
    try { $null=Select-Profil 'Qwen4' $case[0] 'CPU' $false } catch { $stopped=$_.Exception.Message }  # ↳ Den manuellen CPU-Start ohne Übersteuerung prüfen.
    Must ($stopped -like "*-Profil $($case[1]) *") "Unpassende Ausweichwahl bei $($case[0]) Byte"  # ↳ Das nächstkleinere zulässige Profil muss genannt sein.
    $profil,$text=Select-Profil $case[1] $case[0] 'CPU' $false  # ↳ Bei identischem Speicher die empfohlene Alternative prüfen.
    Must ($profil -eq $case[1]) 'Alternative blockiert'  # ↳ Keine zweite Sperre hinter dem Hinweis zulassen.
}  # ↳ Es werden nur Auswahlregeln geprüft.
$profil,$text=Pick 'Auto' 0  # ↳ Die bisherige Wahl bei unbekanntem Speicher beibehalten.
Must ($profil -eq 'Gemma4' -and $text -like '*unbekannt*kleinste Paket*' -and $text -notlike '*jeden Rechner*') 'Unbelegte Größenempfehlung'  # ↳ Keine garantierte Eignung vorspiegeln.
$profil, $text = Pick 'Gemma4' 15.7  # ↳ Die explizite Wahl oberhalb der Grenze prüfen.
Must ($profil -eq 'Gemma4') 'Gemma4 von Hand'  # ↳ Ergänzt Pick um Must ($profil -eq 'Gemma4') 'Gemma4…
$stopped = $null  # ↳ Setzt $stopped auf $null
try { $null = Pick 'Qwen4' 15.7 } catch { $stopped = $_.Exception.Message }  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
Must ($stopped -like '*44 GiB*48 GB*16076 MiB*-Profil Gemma4*-Trotzdem*') "CPU-Grenze für Qwen4 fehlt: $stopped"  # ↳ Gemeldete MiB und empfohlene Rechnergröße getrennt prüfen.
$profil, $text = Pick 'Qwen4' 15.7 'CPU' $true  # ↳ Ergänzt Pick um $profil, $text = Pick 'Qwen4' 15.7…
Must ($profil -eq 'Qwen4' -and $text -like '*Start erzwungen.') 'Qwen4 mit -Trotzdem'  # ↳ Ergänzt Pick um Must ($profil -eq 'Qwen4' -and…
$profil, $text = Pick 'Qwen4' 31.8 'Hybrid'  # ↳ Ergänzt Pick um $profil, $text = Pick 'Qwen4' 31.8…
Must ($profil -eq 'Qwen4' -and $text -like '*Hybrid*Grafikspeicher*') 'Qwen4 im Hybridbetrieb mit Hinweis'  # ↳ Ergänzt Pick um Must ($profil -eq 'Qwen4' -and…
$profil, $text = Pick 'Qwen4' 0  # ↳ Ergänzt Pick um $profil, $text = Pick 'Qwen4' 0
Must ($profil -eq 'Qwen4' -and $text -eq 'Profil Qwen4') 'Qwen4 bei unbekanntem Speicher'  # ↳ Ergänzt Pick um Must ($profil -eq 'Qwen4' -and…
# Das kleine Profil hat keine feste Startsperre.  # ↳ Die Geräteprobe bleibt zur Beurteilung nötig.
$stopped = $null  # ↳ Setzt $stopped auf $null
try { $null = Pick 'Gemma4' 7.8 } catch { $stopped = $_.Exception.Message }  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
Must ($stopped -like '*Gemma 4 12B*12 GiB*16 GB*7987 MiB*-Profil Klein*-Trotzdem*') "CPU-Grenze für Gemma4 fehlt: $stopped"  # ↳ Kein Aufrunden auf acht GiB.
$profil, $text = Pick 'Gemma4' 7.8 'CPU' $true  # ↳ Ergänzt Pick um $profil, $text = Pick 'Gemma4' 7.8…
Must ($profil -eq 'Gemma4' -and $text -like '*Start erzwungen.') 'Gemma4 mit -Trotzdem'  # ↳ Ergänzt Pick um Must ($profil -eq 'Gemma4' -and…
$profil, $text = Pick 'Gemma4' 7.8 'GPU'  # ↳ Ergänzt Pick um $profil, $text = Pick 'Gemma4' 7.8…
Must ($profil -eq 'Gemma4' -and $text -like '*GPU*Grafikspeicher*-Profil Klein*') 'Gemma4 im GPU-Betrieb mit Hinweis'  # ↳ Ergänzt Pick um Must ($profil -eq 'Gemma4' -and…
foreach ($gib in 7.8, 63.7, 0) {  # ↳ Steuert die Schleife mit $gib in 7.8, 63.7, 0)
    $profil, $text = Pick 'Klein' $gib  # ↳ Ergänzt Pick um $profil, $text = Pick 'Klein' $gib
    Must ($profil -eq 'Klein' -and $text -eq 'Profil Klein') "Klein bei $gib GiB"  # ↳ Ergänzt Pick um Must ($profil -eq 'Klein' -and…
}  # ↳ Ende von Pick

# The whole script on this machine: the choice comes first, and nothing is created or loaded without -Herunterladen.
$ram = Get-Arbeitsspeicher  # ↳ Setzt $ram auf Get-Arbeitsspeicher
Must ($ram -gt 1GB) 'Arbeitsspeicher dieses Rechners nicht lesbar'  # ↳ Ergänzt Pick um Must ($ram -gt 1GB)…
$expected = (Select-Profil 'Auto' $ram 'CPU' $false)[0]  # ↳ Setzt $expected auf (Select-Profil 'Auto' $ram 'CPU'…
$folder = Join-Path ([IO.Path]::GetTempPath()) ('startprofil-' + [guid]::NewGuid().ToString('N'))  # ↳ Setzt $folder auf Join-Path…
# Lines are gathered one by one, because the script stops with an error after printing its choice.
$lines = [Collections.Generic.List[string]]::new(); $failure = $null  # ↳ Setzt $lines auf [Collections.Generic.List[string]]…
try { & $script -Ordner $folder 6>&1 | ForEach-Object { $lines.Add("$_") } } catch { $failure = $_.Exception.Message }  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
Must ($lines.Count -ge 1 -and $lines[0] -like "Profil ${expected}:*") "Auswahl fehlt vor dem Download: $($lines -join ' / ')"  # ↳ Ergänzt Pick um Must ($lines.Count -ge 1 -and…
Must ($failure -like 'Datei fehlt: *Download nur mit -Herunterladen.') "Ohne -Herunterladen kein Abbruch vor dem Download: $failure"  # ↳ Ergänzt Pick um Must ($failure -like 'Datei fehlt:…
$lines.Clear(); $failure = $null  # ↳ Ruft $lines.Clear auf.
try { & $script -Profil Qwen4 -Ordner $folder 6>&1 | ForEach-Object { $lines.Add("$_") } } catch { $failure = $_.Exception.Message }  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
if ($ram -lt 44GB) { Must ($lines.Count -eq 0 -and $failure -like '*-Trotzdem*') "Qwen4 hält auf diesem Rechner nicht an: $failure" }  # ↳ Prüft die Bedingung ($ram -lt 44GB) { Must ($lines.Count -eq 0 -and…
else { Must ($failure -like 'Datei fehlt: *') "Qwen4 auf diesem Rechner: $failure" }  # ↳ Verarbeitet den übrigen Fall.
$lines.Clear(); $failure = $null  # ↳ Ruft $lines.Clear auf.
try { & $script -Profil Klein -Ordner $folder 6>&1 | ForEach-Object { $lines.Add("$_") } } catch { $failure = $_.Exception.Message }  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
Must ($lines.Count -ge 1 -and $lines[0] -eq 'Profil Klein' -and $failure -like 'Datei fehlt: *Download nur mit -Herunterladen.') "Klein auf diesem Rechner: $($lines -join ' / ') / $failure"  # ↳ Ergänzt Pick um Must ($lines.Count -ge 1 -and…
Must (!(Test-Path -LiteralPath $folder)) 'Ordner ohne -Herunterladen angelegt'  # ↳ Ergänzt Pick um Must (!(Test-Path -LiteralPath…
function Test-Archiv([string]$Ordner) {  # ↳ Prüft Download und Wiederverwendung mit lokalen Testdaten ohne Modell oder Netz.
    function curl.exe {  # ↳ Ersetzt den externen Downloader nur innerhalb dieser Probe.
        $index = [array]::IndexOf($args, '--output')  # ↳ Das simulierte Abrufziel aus den echten Argumenten lesen
        Must ($index -ge 0 -and $args[$index+1] -eq $part) 'Download muss zunächst in die Teildatei gehen'  # ↳ Keine ungeprüfte Zieldatei anlegen
        Must ($args[0] -eq '--disable' -and $args -contains '--continue-at' -and @($args | Where-Object { $_ -eq '=https' }).Count -eq 2) 'Abruf nur per HTTPS mit Fortsetzung'  # ↳ Erstaufruf und Weiterleitung absichern
        Must ($lines.Count -gt 0 -and $lines[0] -like 'Internet erforderlich: Probe.zip*test.invalid*') 'Internethinweis fehlt vor dem Abruf'  # ↳ Der Hinweis muss vor dem ersten Byte ankommen
        $attempts.Add($Name)  # ↳ Tatsächliche Aufrufe der Attrappe zählen
        if ($interrupted) {  # ↳ Einen abgebrochenen Download ohne Netzwerk simulieren
            [IO.File]::WriteAllText($part, 'ab')  # ↳ Zwei Bytes stehen für die spätere Fortsetzung bereit
            Set-Variable -Name LASTEXITCODE -Value 28 -Scope 1  # ↳ Zeitüberschreitung wie beim Übertragungsprogramm melden
            return  # ↳ Kein drittes Byte schreiben
        }  # ↳ Ende der Unterbrechung
        [IO.File]::WriteAllText($part, 'abc')  # ↳ Verwendet drei bekannte Testbytes unabhängig vom Betriebssystem.
        Set-Variable -Name LASTEXITCODE -Value 0 -Scope 1  # ↳ Meldet dem Aufrufer eine technisch erfolgreiche Übertragung.
    }  # ↳ Ende des simulierten Downloads.
    $Sitzung=[guid]::NewGuid().ToString('N')  # ↳ Der isolierte Funktionsaufruf erhält dieselbe Kennungsform wie ein Spielstart.
    $name = 'Probe.zip'  # ↳ Hält Testdaten von echten Archiven getrennt.
    $file = Join-Path $Ordner $name  # ↳ Legt den endgültigen Testpfad fest.
    $part = $file + '.part'  # ↳ Hält den Prüfort vor der Freigabe fest.
    $sha = 'ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad'  # ↳ Erwartete SHA-256 der drei Testbytes.
    $Herunterladen = $true  # ↳ Aktiviert ausschließlich die lokale Nachbildung des Downloads.
    [IO.Directory]::CreateDirectory($Ordner) | Out-Null  # ↳ Verwendet den zuvor als unbenutzt geprüften Testordner.
    try {  # ↳ Räumt den Testordner auch bei abgewiesenen Dateien auf.
        $failure = $null  # ↳ Erwartet eine konkrete Ablehnung der falschen Prüfsumme.
        $lines=[Collections.Generic.List[string]]::new(); $attempts=[Collections.Generic.List[string]]::new()  # ↳ Ausgaben und Abrufe getrennt erfassen
        $interrupted=$true  # ↳ Erster Anlauf mit bewusstem Abbruch
        try { Get-VerifiedFile $name 'https://test.invalid/' $sha 6>&1 | ForEach-Object { $lines.Add("$_") } } catch { $failure=$_.Exception.Message }  # ↳ Die Attrappe liefert einen Verbindungsfehler
        Must ($failure -like 'Download fehlgeschlagen*' -and [IO.File]::ReadAllText($part) -eq 'ab' -and ![IO.File]::Exists($file)) 'Unterbrochener Abruf wurde nicht bewahrt'  # ↳ Die Daten dürfen nicht als fertig gelten
        $interrupted=$false; $lines.Clear(); $failure=$null  # ↳ Zweiter Anlauf mit falscher Prüfsumme
        try { Get-VerifiedFile $name 'https://test.invalid/' ('0' * 64) 6>&1 | ForEach-Object { $lines.Add("$_") } } catch { $failure=$_.Exception.Message }  # ↳ Eine abweichende Datei bis zur Prüfung übertragen
        Must ($failure -like 'Pruefsumme falsch.*' -and [IO.File]::Exists($part) -and ![IO.File]::Exists($file)) 'Beschädigter Download freigegeben'  # ↳ Der Start bleibt gesperrt
        Must ($lines.Contains("BP-DATEI $name.part")) 'Kennung der fehlerhaften Teildatei fehlt'  # ↳ Nur der feste Dateiname darf an die Anzeige gelangen.
        $lines.Clear()  # ↳ Die vollständige Teildatei ist für die richtige Prüfsumme bereits gültig
        $verified=Get-VerifiedFile $name 'https://test.invalid/' $sha 6>&1  # ↳ Ohne weitere Verbindung zur fertigen Datei umbenennen
        Must ($verified -is [string] -and $verified -eq $file -and [IO.File]::Exists($file) -and ![IO.File]::Exists($part) -and $attempts.Count -eq 2) 'Gültige Teildatei erneut geladen oder nicht übernommen'  # ↳ Kein neuer Internetbedarf
        [IO.File]::Move($file,$part); [IO.File]::WriteAllText($part,'ab')  # ↳ Echte Fortsetzung mit einem unvollständigen Rest nachbilden
        Get-VerifiedFile $name 'https://test.invalid/' $sha 6>&1 | ForEach-Object { $lines.Add("$_") }  # ↳ Der dritte Abruf liefert die vollständige Probe
        Must ($lines[-1] -eq $file -and $attempts.Count -eq 3 -and ![IO.File]::Exists($part)) 'Fortsetzung scheitert'  # ↳ Ziel erst nach erfolgreicher Prüfung
        $lines.Clear()  # ↳ Eine bereits vorhandene Datei darf keine weitere Netzankündigung erzeugen
        $verified=Get-VerifiedFile $name 'https://test.invalid/' $sha 6>&1  # ↳ Auch mit erlaubtem Abruf die vorhandene lokale Datei bevorzugen
        Must ($verified -is [string] -and $verified -eq $file -and $attempts.Count -eq 3) 'Gültige lokale Datei erneut angefordert'  # ↳ Keine weitere Übertragung
        $Herunterladen = $false  # ↳ Abschließend wie beim gewöhnlichen Offline-Start prüfen
        Must ((Get-VerifiedFile $name 'https://test.invalid/' $sha) -eq $file) 'Offline-Prüfung gescheitert'  # ↳ Eine vorhandene Datei reicht
        $id=[guid]::NewGuid().ToString('N'); $bin=New-ServerFolder $Ordner $id  # ↳ Nur einen leeren Testordner ohne Server anlegen
        try {  # ↳ Kollision und Pfadmissbrauch abweisen
            Must ($bin -eq (Join-Path $Ordner ('cpu-'+$id))) 'Sitzungsname weicht ab'  # ↳ Erwartete Zuordnung zum Spiel
            foreach ($bad in $id,'../anders') {  # ↳ Bereits verwendete Kennung und fremdes Verzeichnis
                $rejected=$false  # ↳ Die Anlage muss mit einem Fehler abbrechen
                try { $null=New-ServerFolder $Ordner $bad } catch { $rejected=$true }  # ↳ Ohne Schreibzugriff auf bestehende Ziele
                Must ($rejected -and [IO.Directory]::Exists($bin)) 'Ungültige oder belegte Sitzung angenommen'  # ↳ Bestehendes Ziel bleibt erhalten
            }  # ↳ Ende der Gegenproben
        } finally { [IO.Directory]::Delete($bin) }  # ↳ Nur den eigenen leeren Testordner löschen
        [IO.File]::WriteAllText($file, 'abcd')  # ↳ Verändert die bereits freigegebene Datei für die Gegenprobe.
        $failure = $null  # ↳ Trennt den neuen Fehler von der ersten Ablehnung.
        $lines.Clear()  # ↳ Frühere Hinweise dürfen eine falsche Erfolgsmeldung nicht verdecken.
        try { Get-VerifiedFile $name 'https://test.invalid/' $sha 6>&1 | ForEach-Object { $lines.Add("$_") } } catch { $failure = $_.Exception.Message }  # ↳ Erfasse auch die Kennung der bereits vorhandenen Datei.
        Must ($lines.Contains("BP-DATEI $name") -and !$lines.Contains("BP-DATEI $name.part")) 'Kennung der fertigen Datei fehlt'  # ↳ Die fertige Datei darf nicht als fortsetzbar gelten.
        Must ($failure -eq "Abweichende Datei, kein Start: $name") 'Veränderte Datei beim Offline-Start akzeptiert'  # ↳ Verlangt die Ablehnung bei geänderten lokalen Bytes.
    } finally {  # ↳ Entfernt nur die eigenen Testdateien.
        [IO.File]::Delete($part)  # ↳ Beseitigt eine mögliche Teildatei.
        [IO.File]::Delete($file)  # ↳ Beseitigt das simulierte Archiv.
        [IO.Directory]::Delete($Ordner)  # ↳ Entfernt ausschließlich den leeren Testordner.
    }  # ↳ Ende der Bereinigung.
}  # ↳ Ende der Archivprüfung.
Test-Archiv $folder  # ↳ Ausgaben und Übertragung ausschließlich mit Attrappe testen
Write-Output 'OK MODELLPAKET · Internethinweis vor Abruf, Unterbrechung, Fortsetzung, fertige Teildatei ohne Netz, Sitzung getrennt'  # ↳ Zusätzlicher eigener Prüfnachweis
Write-Output 'OK MODELLARCHIV · Fehlerhafte Übertragung und veränderte lokale Datei abgewiesen, gültige Datei auch offline angenommen'  # ↳ Meldet den Umfang der netzlosen Probe.
$mib = [math]::Floor($ram / 1MB)  # ↳ Dem Starter entsprechend nur ganze MiB ausweisen.
Write-Output "OK STARTPROFIL · Auto ab 12 GiB Gemma4, ab 44 GiB Qwen4, darunter Klein und bei unbekanntem Speicher Gemma4 · CPU-Sperre vor Download, -Trotzdem, Hybrid und GPU mit Hinweis · dieser Rechner meldet $mib MiB, Auto wählt $expected, ohne -Herunterladen kein Ordner und kein Download"  # ↳ Nur die belegten Auswahlregeln protokollieren.
Write-Output 'OK RAMWAHL · 12 und 44 GiB jeweils genau und ein Byte darunter, Ausweichprofil bei gleichem Speicher ohne zweite CPU-Sperre, keine Leistungsmessung'  # ↳ Synthetische Schwellen von echter Hardware trennen.
