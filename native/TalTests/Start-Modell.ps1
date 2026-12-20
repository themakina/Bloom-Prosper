# Local only. Download is opt-in. No weights, keys, or game saves in the game package.
[CmdletBinding()]  # ↳ Ergänzt den aktuellen Ausdruck um [CmdletBinding()]
param(  # ↳ Legt Eingabeparameter für den Aufruf fest.
    [ValidateSet('Auto','Qwen4','Gemma4','Klein')][string]$Profil = 'Auto',  # ↳ Beschreibt den Parameter Profil = 'Auto'
    [ValidateSet('CPU','Hybrid','GPU')][string]$Betrieb = 'CPU',  # ↳ Beschreibt den Parameter Betrieb = 'CPU'
    [ValidateRange(1024,65535)][int]$Port = 8080,  # ↳ Beschreibt den Parameter Port = 8080
    [ValidateRange(1,150)][int]$Schichten = 10,  # ↳ Beschreibt den Parameter Schichten = 10
    [string]$Server, [string]$Ordner, [switch]$Herunterladen, [switch]$Pruefen, [switch]$Trotzdem,  # ↳ Bestehende Aufrufe ohne Spielprozess weiterhin erlauben
    [ValidatePattern('^[0-9a-f]{32}\z')][string]$Sitzung  # ↳ Optionaler Ordnername des Spiels ohne freie Pfadbestandteile
)  # ↳ Ende von Block oder Ausdruck
Set-StrictMode -Version Latest  # ↳ Ergänzt den aktuellen Ausdruck um Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'  # ↳ Setzt $ErrorActionPreference auf 'Stop'
# Installed memory in bytes, 0 if unknown. Windows PowerShell 5.1 and PowerShell 7 read it through CIM.
function Get-Arbeitsspeicher {  # ↳ Definiert die Funktion Get-Arbeitsspeicher
    try { return [long](Get-CimInstance -ClassName Win32_ComputerSystem -ErrorAction Stop).TotalPhysicalMemory } catch { }  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
    try { return 1KB*[long]((Get-Content -LiteralPath '/proc/meminfo' -TotalCount 1 -ErrorAction Stop) -replace '\D','') } catch { }  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
    return 0L  # ↳ Liefert 0L
}  # ↳ Ende von Get-Arbeitsspeicher
# Picks the profile for this machine and returns it with a line for the player.
# Each profile needs a machine of a certain size next to the game and the system. Windows reports a little
# less than the installed memory, hence limits below the installed sizes:
# Qwen4-35B-A3B maps 32.8 GiB of weights and needs 48 GB (limit 44 GiB), Gemma 4 12B about 7 GiB and needs
# 16 GB (limit 12 GiB). Klein, Gemma 4 E2B with about 3 GiB, fits every machine and answers within seconds.
# On a smaller machine the game would refuse every request, so a CPU start stops here, before any download,
# unless -Trotzdem is given. A GPU or hybrid start only gets a note, because video memory carries part of the model.
function Select-Profil([string]$Wahl,[long]$Speicher,[string]$Modus,[bool]$Erzwingen) {  # ↳ Definiert die Funktion Select-Profil
    $gb=[math]::Round($Speicher/1GB)  # ↳ Setzt $gb auf [math]::Round($Speicher/1GB)
    if ($Wahl -eq 'Auto') {  # ↳ Prüft die Bedingung ($Wahl -eq 'Auto')
        if ($Speicher -ge 44GB) { return 'Qwen4',"Profil Qwen4: $gb GB Arbeitsspeicher. Mit -Profil Gemma4 oder -Profil Klein startet ein kleineres Modell." }  # ↳ Prüft die Bedingung ($Speicher -ge 44GB) { return 'Qwen4',"Profil…
        if ($Speicher -le 0) { return 'Gemma4','Profil Gemma4: Arbeitsspeicher unbekannt. Qwen4 braucht 48 GB und startet mit -Profil Qwen4, -Profil Klein passt auf jeden Rechner.' }  # ↳ Prüft die Bedingung ($Speicher -le 0) { return 'Gemma4','Profil…
        if ($Speicher -ge 12GB) { return 'Gemma4',"Profil Gemma4: $gb GB Arbeitsspeicher. Qwen4 braucht einen Rechner mit 48 GB. Schneller, aber einfacher antwortet -Profil Klein." }  # ↳ Prüft die Bedingung ($Speicher -ge 12GB) { return 'Gemma4',"Profil…
        return 'Klein',"Profil Klein: $gb GB Arbeitsspeicher. Gemma 4 12B braucht einen Rechner mit 16 GB."  # ↳ Liefert 'Klein',"Profil Klein: $gb GB Arbeitsspeicher.…
    }  # ↳ Ende von Select-Profil
    $bedarf=@{ Qwen4=@(44GB,'Qwen4-35B-A3B',48,'-Profil Gemma4'); Gemma4=@(12GB,'Gemma 4 12B',16,'-Profil Klein') }  # ↳ Setzt $bedarf auf @{…
    if ($bedarf.ContainsKey($Wahl) -and $Speicher -gt 0 -and $Speicher -lt $bedarf[$Wahl][0]) {  # ↳ Prüft die Bedingung ($bedarf.ContainsKey($Wahl) -and $Speicher -gt…
        $null,$modell,$noetig,$kleiner=$bedarf[$Wahl]  # ↳ Ergänzt Select-Profil um $null,$modell,$noetig,$kleiner=$beda…
        $knapp="$modell braucht neben dem Spiel einen Rechner mit $noetig GB Arbeitsspeicher, dieser hat $gb GB."  # ↳ Setzt $knapp auf "$modell braucht neben dem Spiel…
        if ($Modus -ne 'CPU') { return $Wahl,"$knapp Im Betrieb $Modus traegt der Grafikspeicher einen Teil des Modells. Sperrt das Spiel Anfragen, mit $kleiner starten." }  # ↳ Prüft die Bedingung ($Modus -ne 'CPU') { return $Wahl,"$knapp Im…
        if (!$Erzwingen) { throw "$knapp Das Spiel wuerde jede Anfrage sperren. Starte mit $kleiner oder erzwinge den Start mit -Trotzdem." }  # ↳ Prüft die Bedingung (!$Erzwingen) { throw "$knapp Das Spiel wuerde…
        return $Wahl,"$knapp Das Spiel wird Anfragen voraussichtlich sperren. Start erzwungen."  # ↳ Liefert $Wahl,"$knapp Das Spiel wird Anfragen…
    }  # ↳ Ende von Select-Profil
    return $Wahl,"Profil $Wahl"  # ↳ Liefert $Wahl,"Profil $Wahl"
}  # ↳ Ende von Select-Profil
$Profil,$hinweis=Select-Profil $Profil (Get-Arbeitsspeicher) $Betrieb $Trotzdem.IsPresent  # ↳ Ergänzt Select-Profil um $Profil,$hinweis=Select-Profil…
Write-Host $hinweis  # ↳ Gibt $hinweis aus.
if (!$Ordner) { $Ordner = Join-Path $PSScriptRoot 'Lokale-Modelle' }  # ↳ Prüft die Bedingung (!$Ordner) { $Ordner = Join-Path $PSScriptRoot…
$Ordner = [IO.Path]::GetFullPath($Ordner)  # ↳ Setzt $Ordner auf [IO.Path]::GetFullPath($Ordner)
if ($Herunterladen) { [IO.Directory]::CreateDirectory($Ordner) | Out-Null }  # ↳ Prüft die Bedingung ($Herunterladen) {…
function Get-VerifiedFile([string]$Name,[string]$Address,[string]$Sha) {  # ↳ Definiert die Funktion Get-VerifiedFile
    $path=Join-Path $Ordner $Name  # ↳ Setzt $path auf Join-Path $Ordner $Name
    if (!(Test-Path -LiteralPath $path -PathType Leaf)) {  # ↳ Prüft die Bedingung (!(Test-Path -LiteralPath $path -PathType Leaf))
        if (!$Herunterladen) { throw "Datei fehlt: $Name. Download nur mit -Herunterladen." }  # ↳ Prüft die Bedingung (!$Herunterladen) { throw "Datei fehlt: $Name.…
        $temp=$path+'.part'  # ↳ Setzt $temp auf $path+'.part'
        if (!(Test-Path -LiteralPath $temp -PathType Leaf) -or (Get-FileHash -LiteralPath $temp -Algorithm SHA256).Hash -ne $Sha) {  # ↳ Auch einen Abbruch nach dem letzten Byte ohne erneuten Abruf auffangen
            Write-Host "Internet erforderlich: $Name wird von $(([uri]$Address).Host) geladen. Danach ist die Nutzung offline moeglich."  # ↳ Ziel und Internetbedarf unmittelbar vor jedem echten Abruf nennen
            Write-Host "Lade $Name. Bei Unterbrechung denselben Befehl wiederholen."  # ↳ Die vorhandene Teildatei beim erneuten Start fortsetzen
            & curl.exe --disable --fail --location --proto '=https' --proto-redir '=https' --connect-timeout 20 --speed-limit 1024 --speed-time 90 --retry 3 --continue-at - --output $temp $Address  # ↳ Nur HTTPS ohne fremde curl-Vorgaben, Verbindungsfehler und Stillstand begrenzen
            if ($LASTEXITCODE -ne 0) { throw "Download fehlgeschlagen: $Name. Internetverbindung pruefen und erneut starten. Die Teildatei bleibt erhalten." }  # ↳ Einen unterbrochenen Abruf nie zum Start freigeben
            if ((Get-FileHash -LiteralPath $temp -Algorithm SHA256).Hash -ne $Sha) {  # ↳ Unbestätigte Daten bleiben am bisherigen Ort.
                if ($Sitzung) { Write-Host "BP-DATEI $Name.part" }  # ↳ Das Spiel erhält nur den Namen der beanstandeten Teildatei.
                throw "Pruefsumme falsch. Kein Start. Vor einem neuen Download bitte $Name.part im Modellordner umbenennen."  # ↳ Der manuelle Hinweis bleibt erhalten.
            }  # ↳ Ende der Prüfsummenkontrolle.
        }  # ↳ Nur die vollständig geprüfte Datei darf den endgültigen Namen erhalten
        [IO.File]::Move($temp,$path)  # ↳ Beschreibt den Parameter path)
    } elseif ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $Sha) {  # ↳ Wechselt zum Alternativzweig.
        if ($Sitzung) { Write-Host "BP-DATEI $Name" }  # ↳ Die bereits vorhandene Zieldatei ist betroffen, nicht der Teilabruf.
        throw "Abweichende Datei, kein Start: $Name"  # ↳ Bricht mit "Abweichende Datei, kein Start: $Name" ab.
    }  # ↳ Ende von Get-VerifiedFile
    return $path  # ↳ Liefert $path
}  # ↳ Ende von Get-VerifiedFile
if (!$Server) {  # ↳ Prüft die Bedingung (!$Server)
    if ($Betrieb -ne 'CPU') { throw 'Fuer GPU oder Hybrid den passenden eigenen llama-server.exe mit -Server angeben.' }  # ↳ Prüft die Bedingung ($Betrieb -ne 'CPU') { throw 'Fuer GPU oder…
    # Der stabile Tag v1.2.0 verweist in nightly-tag.txt auf Build b13368 mit demselben Quellstand.
    $zip='llama-b13368-bin-win-cpu-x64.zip'  # ↳ Trennt die geprüfte CPU-Fassung von früheren Downloads.
    $archive=Get-VerifiedFile $zip "https://github.com/ggml-org/llama.cpp/releases/download/b13368/$zip" '6ddc1b22f4d41c191097cb1474e6ccc64d76f006c2b178cb04c61e64cddc103f'  # ↳ Prüft das offizielle Windows-Archiv vor dem Entpacken, auch beim Offline-Start.
}  # ↳ Ende von Get-VerifiedFile
if ($Profil -eq 'Qwen4') {  # ↳ Prüft die Bedingung ($Profil -eq 'Qwen4')
    $name='qwen4-35b-a3b'  # ↳ Setzt $name auf 'qwen4-35b-a3b'
    $label='Qwen4-35B-A3B'  # ↳ Setzt $label auf 'Qwen4-35B-A3B'
    $base='https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/resolve/3260a77d6f04ad2a5b227b1915b6a1d148140fad/UD-Q4_K_M'  # ↳ Setzt $base auf 'https://huggingface.co/unsloth/Qw…
    $file1='Qwen4-35B-A3B-UD-Q4_K_M-00001-of-00002.gguf'  # ↳ Setzt $file1 auf 'Qwen4-35B-A3B-UD-Q4_K_M-00001-of-…
    $file2='Qwen4-35B-A3B-UD-Q4_K_M-00002-of-00002.gguf'  # ↳ Setzt $file2 auf 'Qwen4-35B-A3B-UD-Q4_K_M-00002-of-…
    $model=Get-VerifiedFile $file1 "$base/$file1" 'd37d19099ff3c2eebc58c0bea9e0919fb4a1a4697d61e6081660762489b5f433'  # ↳ Setzt $model auf Get-VerifiedFile $file1…
    $null=Get-VerifiedFile $file2 "$base/$file2" '419b93856e79a6f2338160d98d3b6b75042c57786af92c3010405b7b808dc4b4'  # ↳ Setzt $null auf Get-VerifiedFile $file2…
} elseif ($Profil -eq 'Klein') {  # ↳ Wechselt zum Alternativzweig.
    $name='gemma-4-e2b-it'  # ↳ Setzt $name auf 'gemma-4-e2b-it'
    $label='Gemma 4 E2B IT'  # ↳ Setzt $label auf 'Gemma 4 E2B IT'
    $file1='gemma-4-E2B-it-UD-Q4_K_XL.gguf'  # ↳ Setzt $file1 auf 'gemma-4-E2B-it-UD-Q4_K_XL.gguf'
    $model=Get-VerifiedFile $file1 "https://huggingface.co/unsloth/gemma-4-E2B-it-GGUF/resolve/0314792d7f1f7e229411f620751375812bb9faf2/$file1" 'b52f438017efaec5debf1c0d8be690571e212a07c312f1102bbce927258cfc32'  # ↳ Setzt $model auf Get-VerifiedFile $file1…
} else {  # ↳ Wechselt zum Alternativzweig.
    $name='gemma-4-12b-it'  # ↳ Setzt $name auf 'gemma-4-12b-it'
    $label='Gemma 4 12B IT'  # ↳ Setzt $label auf 'Gemma 4 12B IT'
    $file1='gemma-4-12b-it-qat-q4_0.gguf'  # ↳ Setzt $file1 auf 'gemma-4-12b-it-qat-q4_0.gguf'
    $model=Get-VerifiedFile $file1 "https://huggingface.co/google/gemma-4-12B-it-qat-q4_0-gguf/resolve/29d097773436b69ff9feafd636ab4cf873786537/$file1" '93567e57a8fe10b23569b9d9ec38cd005deedf71e29477c421a4b83f418a538b'  # ↳ Setzt $model auf Get-VerifiedFile $file1…
}  # ↳ Ende von Get-VerifiedFile
if ($Server) { $Server=(Resolve-Path -LiteralPath $Server).Path }  # ↳ Prüft die Bedingung ($Server) { $Server=(Resolve-Path -LiteralPath…
Write-Host "OK SHA256 $Profil"  # ↳ Gibt "OK SHA256 $Profil" aus.
if ($Pruefen) { return }  # ↳ Prüft die Bedingung ($Pruefen) { return }
function New-ServerFolder([string]$Root,[string]$Id) {  # ↳ Nur selbst erzeugte Serverordner zum späteren Aufräumen freigeben
    if (!$Id) { $Id=[guid]::NewGuid().ToString('N') }  # ↳ Bei manueller Bedienung die Sitzungskennung selbst wählen
    if ($Id -cnotmatch '^[0-9a-f]{32}\z') { throw 'Ungueltige Modellsitzung.' }  # ↳ Ausschließlich eine kurze hexadezimale Kennung zulassen
    $target=Join-Path $Root ('cpu-'+$Id)  # ↳ Pro Start einen eigenen Unterordner im festgelegten Modellordner verwenden
    New-Item -Path $target -ItemType Directory -ErrorAction Stop | Out-Null  # ↳ Ohne Überschreiben abbrechen, falls der Name schon belegt ist
    return $target  # ↳ Erst nach erfolgreicher Neuanlage den Pfad an den Aufrufer geben
}  # ↳ Ende der Sitzungsanlage
$bin=$null  # ↳ Vor dem eigenen Entpacken ist kein Verzeichnis zum Löschen freigegeben
try {  # ↳ Auch bei einem Fehler während des Entpackens nur den eigenen Ordner entfernen
    if (!$Server) {  # ↳ Eigene vorinstallierte Server unverändert lassen
        $bin=New-ServerFolder $Ordner $Sitzung  # ↳ Der Prozess besitzt nur den gerade neu angelegten Sitzungsordner
        if ($Sitzung) { Write-Host "OK SITZUNG $Sitzung" }  # ↳ Bei Abbruch darf das Spiel genau diesen Ordner aufräumen
        Expand-Archive -LiteralPath $archive -DestinationPath $bin  # ↳ Das zuvor geprüfte Archiv in das leere Ziel entpacken
        $Server=(Get-ChildItem -LiteralPath $bin -Recurse -File -Filter 'llama-server.exe' | Select-Object -First 1).FullName  # ↳ Nur den entpackten Server dieser Sitzung verwenden
    }  # ↳ Ende der Paketvorbereitung
    $layers=switch($Betrieb) { CPU { 0 } Hybrid { $Schichten } GPU { 999 } }  # ↳ Die bisherige Gerätewahl beibehalten
    Write-Host "Bloom Intelligence: $name auf 127.0.0.1 Port $Port. Schliessen mit Strg+C."  # ↳ Ausschließlich den lokalen Dienst ankündigen
    if (!$Sitzung) { Write-Host "Im Spiel unter Esc > Bloom Intelligence > Lokales Modell '$label' und Port $Port waehlen, Anfragen zulassen, speichern." }  # ↳ Manuelle Einrichtung nur beim eigenständigen Start erklären
    # Without --cache-ram 0 the server keeps every request in a prompt cache of up to 8 GiB of host memory.
    # The game sends short, differing requests, so the cache only costs memory until the game's reserve blocks them.
    $localOptions = @('--no-webui')  # ↳ Behält für einen eigenen Server die bisher unterstützte Option bei.
    if ($bin) { $localOptions = @('--no-ui', '--offline', '--cors-origins', 'localhost') }  # ↳ Das geprüfte CPU-Paket arbeitet ohne Netzabrufe oder Weboberfläche und beschränkt Browserzugriffe auf denselben Ursprung.
    & $Server --host 127.0.0.1 --port $Port --alias $name --model $model --ctx-size 4096 --parallel 1 --no-repack --poll 0 --n-gpu-layers $layers @localOptions --jinja --reasoning off --cache-ram 0  # ↳ Startet den Dienst für jeweils eine lokale Anfrage und deaktiviert den zusätzlichen Kontextspeicher.
    if ($LASTEXITCODE -ne 0) { throw "Der Modelldienst wurde mit Fehler $LASTEXITCODE beendet." }  # ↳ Prüft die Bedingung ($LASTEXITCODE -ne 0) { throw "Der Modelldienst…
} finally {  # ↳ Ergänzt Get-VerifiedFile um } finally {
    if ($bin) { [IO.Directory]::Delete($bin,$true) }  # ↳ Prüft die Bedingung ($bin) { [IO.Directory]::Delete($bin,$true) }
}  # ↳ Ende von Get-VerifiedFile
