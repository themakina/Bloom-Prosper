using System.Diagnostics;  // ↳ Startet den geprüften Paketstarter und überwacht dessen Lebensdauer.
using System.Globalization;  // ↳ Übergibt die Portnummer unabhängig von der Spracheinstellung.
using System.Net;  // ↳ Beschränkt den Porttest auf den eigenen Rechner.
using System.Net.Sockets;  // ↳ Erkennt belegte Ports vor dem ersten Download.
using System.Runtime.InteropServices;  // ↳ Verwendet die Windows-Prozessgruppe mit automatischem Ende beim Schließen.
using Microsoft.Win32.SafeHandles;  // ↳ Begrenzt die Lebensdauer des Gruppenhandles auch bei Ausnahmen.
namespace Tal;  // ↳ Die Einrichtung bleibt außerhalb von Hof und Spielstand.

internal sealed class ModelSetup : IDisposable  // ↳ Besitzt höchstens einen selbst gestarteten CPU-Dienst pro Spielsitzung.
{  // ↳ Beginn von ModelSetup
    readonly object gate=new();  // ↳ Schützt Status und Abbruch zwischen Spiel und Hintergrundauftrag.
    CancellationTokenSource? active;  // ↳ Eine Freigabe gilt nur für den angenommenen Startversuch.
    Task? work;  // ↳ Ermöglicht einen begrenzten Abschluss beim Beenden des Spiels.
    bool disposed,busy,ready,owned;  // ↳ Unterscheidet Einrichtung, Erreichbarkeit und Eigentum.
    string status="Noch nicht gestartet.";  // ↳ Gibt ausschließlich feste Hinweise ohne lokale Pfade oder Prozessausgaben aus.
    ModelEndpoint? endpoint;  // ↳ Behält das tatsächlich geprüfte Geräteprofil.
    internal string Status {get{lock(gate)return status;}}  // ↳ Liefert den letzten verständlichen Hinweis.
    internal bool Busy {get{lock(gate)return busy;}}  // ↳ Sperrt weitere Startversuche während Einrichtung und Stopp.
    internal bool Ready {get{lock(gate)return ready;}}  // ↳ Ist erst nach einer passenden Antwort der lokalen Modellliste wahr.
    internal bool Owned {get{lock(gate)return owned;}}  // ↳ Kennzeichnet ausschließlich Prozesse der eigenen Gruppe.
    internal ModelEndpoint? Endpoint {get{lock(gate)return endpoint;}}  // ↳ Verhindert eine Verwechslung mit einem geänderten Geräteprofil.
    internal (bool Busy,ModelEndpoint? Ready,bool Owned) Completion{get{lock(gate)return (busy,ready?endpoint:null,owned);}}  // ↳ Kennung und Prozesszugehörigkeit unter derselben Sperre übernehmen.

    static string? Profile(ModelEndpoint e)=>!e.Enabled||!e.Valid()||e.Profile!=InferenceProfile.Cpu?null:e.Name switch{  // ↳ Akzeptiert ausschließlich freigegebene CPU-Profile des Pakets.
        "gemma-4-e2b-it"=>"Klein","gemma-4-12b-it"=>"Gemma4","qwen4-35b-a3b"=>"Qwen4",  // ↳ Ordnet jeder bekannten Modellkennung genau einen geprüften Satz Dateien zu.
        _=>null  // ↳ Keine eigenen Argumente, Serverpfade oder automatischen Modellwechsel.
    };  // ↳ Ende der Profilauswahl

    static bool PlatformReady(bool windows,System.Runtime.InteropServices.Architecture architecture)=>windows&&architecture==System.Runtime.InteropServices.Architecture.X64;  // ↳ Nur der Windows-Prozess für x64 kann den mitgelieferten CPU-Dienst einrichten.
    internal static bool Supported=>PlatformReady(OperatingSystem.IsWindows(),RuntimeInformation.ProcessArchitecture);  // ↳ Oberfläche und Start verwenden dieselbe Plattformbedingung.
    static readonly string[] files=["llama-b13368-bin-win-cpu-x64.zip","gemma-4-E2B-it-UD-Q4_K_XL.gguf","gemma-4-12b-it-qat-q4_0.gguf",  // ↳ Nur diese öffentlich bekannten Quelldateien dürfen in der Fehlermeldung stehen.
        "Qwen4-35B-A3B-UD-Q4_K_M-00001-of-00002.gguf","Qwen4-35B-A3B-UD-Q4_K_M-00002-of-00002.gguf"];  // ↳ Die beiden Modellteile sind getrennt geprüft.
    static string ModelFolder(string local)=>Path.Combine(local,"Bloom-Prosper","Lokale-Modelle");  // ↳ Die Einrichtung liest nur den eigenen Modellordner des Windows-Kontos.
    const string FolderHint=@"%LOCALAPPDATA%\Bloom-Prosper\Lokale-Modelle";  // ↳ Der Explorer löst den Platzhalter auf, ohne dass ein persönlicher Pfad in der Meldung steht.
    const string MissingFiles="Dateien fehlen. Kopiere das CPU-Archiv und die Modelldateien nach "+FolderHint+" und wähle „Offline starten“. Oder bestätige den Download.";  // ↳ Ein vorhandenes Paket vom manuellen Start lässt sich ohne erneuten Abruf verwenden.
    static string? PackageProblem(string text){  // ↳ Nur exakte Kennungen übernehmen, keine Konsolenzeilen, Verzeichnisnamen oder beliebigen Dateien.
        if(!text.StartsWith("BP-DATEI ",StringComparison.Ordinal))return null;  // ↳ Ignoriert fremde Meldungen und umgebrochene Fehlertexte.
        foreach(var file in files){  // ↳ Alle zulässigen Namen stammen aus dem geprüften Startskript.
            bool partialFile=text=="BP-DATEI "+file+".part";  // ↳ Eine fehlerhafte Teildatei kann nicht durch Fortsetzung repariert werden.
            if(!partialFile&&text!="BP-DATEI "+file)continue;  // ↳ Auch vorangestellte Pfade und angehängte Zusätze sind verboten.
            string name=partialFile?file+".part":file;  // ↳ Der sichtbare Name wird ausschließlich aus den festen Angaben zusammengesetzt.
            string reason=partialFile?"Prüfsumme der Teildatei falsch.":"Vorhandene Datei weicht ab.";  // ↳ Die vollständige Datei nicht mit einer unterbrochenen Übertragung verwechseln.
            return reason+" Öffne "+FolderHint+" im Explorer. Benenne "+name+" um und bestätige den Download erneut.";  // ↳ Der Spieler entscheidet über Umbenennung und weiteren Netzabruf.
        }  // ↳ Ende der zulässigen Paketnamen.
        return null;  // ↳ Keine Eingabe des Prozesses als Ersatztext anzeigen.
    }  // ↳ Ende der sicheren Fehlerzuordnung.
    const string Interrupted="Download unterbrochen. Teildatei behalten. Internet prüfen und den Download erneut bestätigen, um fortzusetzen.";  // ↳ Nur einen abgebrochenen Abruf fortsetzen.
    internal bool Start(ModelEndpoint device,bool allowDownload){  // ↳ Nur die ausdrückliche Bestätigung für diesen Versuch darf Netzabrufe zulassen.
        lock(gate){  // ↳ Nimmt keine parallele Einrichtung und keine zweite Freigabe für einen laufenden Versuch an.
            if(disposed||active!=null)return false;  // ↳ Auch ein bereits erreichbarer Dienst bleibt bis zum Stopp gebunden.
            if(Profile(device)==null){status="Lokale Anfragen erlauben und ein CPU-Modell des Pakets wählen.";return false;}  // ↳ Keine Verbindung ohne gültige Auswahl.
            if(!Supported){  // ↳ Auch direkte Aufrufe auf anderen Architekturen ablehnen.
                status="Automatische Einrichtung nur unter Windows x64.";return false;  // ↳ Manuell gestartete Dienste bleiben über die Gerätewahl erreichbar.
            }  // ↳ Ende der Plattformprüfung
            var stop=new CancellationTokenSource();active=stop;endpoint=device;busy=true;  // ↳ Übernimmt genau die angezeigte Auswahl.
            status="Prüfe den lokalen Dienst …";  // ↳ Vor dem Porttest werden keine Dateien verändert.
            work=Task.Run(()=>Run(device,allowDownload,stop));return true;  // ↳ Auch Dateiprüfung und Prozessstart blockieren das Spiel nicht.
        }  // ↳ Ende der Aufnahme
    }  // ↳ Ende von Start

    internal void Stop(){  // ↳ Gibt den Dienst frei, ohne auf das Ende des Prozesses im Spielbild zu warten.
        lock(gate){  // ↳ Verhindert ein verspätetes Bereit während des Abbruchs.
            if(active==null||active.IsCancellationRequested)return;  // ↳ Ein wiederholter Stopp bleibt folgenlos.
            busy=true;ready=false;status=owned?"Beende den eigenen Dienst …":"Beende die Prüfung …";  // ↳ Fremde Dienste werden nur aus der Anzeige gelöst.
            _=active.CancelAsync();  // ↳ Unterbricht Portprüfung, Wartezeiten oder laufende Einrichtung.
        }  // ↳ Ende der Sperre
    }  // ↳ Ende von Stop

    public void Dispose(){  // ↳ Beendet beim Schließen ausschließlich die eigene Prozessgruppe.
        Task? pending;lock(gate){disposed=true;pending=work;}  // ↳ Verhindert einen neuen Start während der Freigabe.
        Stop();pending?.Wait(TimeSpan.FromSeconds(3));  // ↳ Der Betriebssystemschutz greift auch bei einem späteren Programmende.
    }  // ↳ Ende von Dispose

    static ProcessStartInfo Command(ModelEndpoint device,bool download,string script,string folder,string session){  // ↳ Baut die Argumentliste ohne eine auswertbare Befehlszeichenfolge auf.
        var profile=Profile(device)??throw new ArgumentException("Unzulässiges Profil");  // ↳ Auch ein interner Aufruf kann kein anderes Programm auswählen.
        string system=Environment.SystemDirectory,ps=Path.Combine(system,"WindowsPowerShell","v1.0");  // ↳ Vermeidet die Programmsuche in veränderbaren Spielordnern.
        var info=new ProcessStartInfo(Path.Combine(ps,"powershell.exe")){  // ↳ Verwendet die mit Windows gelieferte PowerShell.
            WorkingDirectory=system,UseShellExecute=false,CreateNoWindow=true,  // ↳ Kein Konsolenfenster und keine Auswertung durch eine zusätzliche Shell.
            RedirectStandardOutput=true,RedirectStandardError=true  // ↳ Beide Ausgabekanäle werden bis zum Ende asynchron geleert.
        };  // ↳ Ende der Startparameter
        info.Environment["PATH"]=string.Join(';',system,ps,Environment.GetFolderPath(Environment.SpecialFolder.Windows));  // ↳ curl.exe stammt aus dem Windows-Systemverzeichnis.
        info.Environment["PSModulePath"]=Path.Combine(ps,"Modules");  // ↳ Beschränkt automatisch geladene Module auf die Windows-Installation.
        foreach(string value in new[]{"-NoLogo","-NoProfile","-NonInteractive","-File",script,"-Profil",profile,"-Betrieb","CPU",  // ↳ Belässt die geltende PowerShell-Ausführungsrichtlinie unverändert.
            "-Port",device.Port.ToString(CultureInfo.InvariantCulture),"-Ordner",folder,"-Sitzung",session})info.ArgumentList.Add(value);  // ↳ Übergibt jeden Pfad und Wert als einzelnes Argument.
        if(download)info.ArgumentList.Add("-Herunterladen");  // ↳ Auch beim Fehlen einzelner Dateien erfolgt offline kein automatischer Netzversuch.
        return info;  // ↳ Erst Run startet den geprüften Aufruf.
    }  // ↳ Ende von Command

    internal static bool Package(Stream file){  // ↳ Den geöffneten Starter oder eine Prüfkopie bytegenau mit dem eingebetteten Skript vergleichen.
        using var source=typeof(ModelSetup).Assembly.GetManifestResourceStream("Tal.Start-Modell.ps1");  // ↳ Vertraut keinem Hash aus demselben entpackten Ordner.
        if(source==null||source.Length is <=0 or >262144||file.Length!=source.Length)return false;  // ↳ Verwirft fehlende, verkürzte und erweiterte Fassungen.
        byte[] reference=new byte[(int)source.Length],actual=new byte[reference.Length];  // ↳ Liest nur die begrenzte Skriptgröße und niemals Modellgewichte.
        source.ReadExactly(reference);file.ReadExactly(actual);return actual.AsSpan().SequenceEqual(reference);  // ↳ Auch veränderte Parameter oder zusätzliche Befehle sperren den Start.
    }  // ↳ Ende von Package

    static bool Free(int port){  // ↳ Erstellt keinen Dienst auf einem bereits belegten Anschluss.
        using var socket=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp){ExclusiveAddressUse=true};  // ↳ Schließt eine Mitbenutzung des Anschlusses aus.
        try{socket.Bind(new IPEndPoint(IPAddress.Loopback,port));return true;}catch(SocketException){return false;}  // ↳ Ein fremder Dienst bleibt unter allen Umständen unangetastet.
    }  // ↳ Ende von Free

    void Report(CancellationTokenSource stop,string message,bool online=false){  // ↳ Nimmt ausschließlich Hinweise des aktuellen Versuchs an.
        lock(gate)if(active==stop&&!stop.IsCancellationRequested){status=message;ready=online;busy=!online;}  // ↳ Ignoriert verspätete Rückmeldungen eines abgebrochenen Starts.
    }  // ↳ Ende von Report

    async Task Run(ModelEndpoint device,bool download,CancellationTokenSource stop){  // ↳ Prüft die lokale Modellliste ohne Eingaben oder Daten des Hofs.
        string result="Lokaler Dienst nicht erreichbar.";  // ↳ Verwendet bei unerwartetem Ende keine fremden Prozessmeldungen.
        try{  // ↳ Alle erwartbaren Fehler führen zurück zu einer nutzbaren Schaltfläche.
            if(await BedService.Ready(device,stop.Token).ConfigureAwait(false)){  // ↳ Einen passenden externen Dienst nur beobachten.
                Report(stop,"Vorhandener lokaler Dienst bereit.",true);  // ↳ Der fremde Dienst wird weder ersetzt noch vom Spiel beendet.
                while(!stop.IsCancellationRequested){  // ↳ Die Anzeige verfällt bei einem Dienstende.
                    await Task.Delay(5000,stop.Token).ConfigureAwait(false);  // ↳ Keine Anfrage pro Spielbild.
                    if(!await BedService.Ready(device,stop.Token).ConfigureAwait(false))break;  // ↳ Verlangt weiterhin genau die freigegebene Modellkennung.
                }  // ↳ Ende der externen Beobachtung
            }else if(!Free(device.Port))result="Port belegt oder gesperrt. Modell und Port prüfen.";  // ↳ Kein Start auf Kosten eines fremden Dienstes.
            else result=await Launch(device,download,stop).ConfigureAwait(false);  // ↳ Lädt nur nach der Zustimmung für diesen Auftrag.
        }catch(OperationCanceledException){result="Einrichtung beendet.";}  // ↳ Ein Abbruch hat keinen automatischen Neustart zur Folge.
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception or InvalidOperationException or ArgumentException or NotSupportedException or System.Security.SecurityException){  // ↳ Behandelt fehlende Rechte und unvollständige Pakete.
            result="Start fehlgeschlagen. Paket, Schreibrechte und Windows-Richtlinien prüfen.";  // ↳ Gibt weder Pfade noch Protokolle an die Anzeige weiter.
        }finally{  // ↳ Gibt alle Sitzungsschalter auch nach einem fehlgeschlagenen Start frei.
            lock(gate){  // ↳ Ein neuer Versuch beginnt erst nach abgeschlossener Bereinigung.
                status=stop.IsCancellationRequested?"Verbindung beendet. Eigene Dienste gestoppt.":result;  // ↳ Trennt Abbruch und erkannten Fehler.
                busy=ready=owned=false;endpoint=null;active=null;  // ↳ Keine Freigabe und kein Startstatus gelangen in die nächste Sitzung.
            }  // ↳ Ende der Zustandsfreigabe
            stop.Dispose();  // ↳ Entfernt alle Abbruchregistrierungen des Versuchs.
        }  // ↳ Ende der Abschlussbehandlung
    }  // ↳ Ende von Run

    async Task<string> Launch(ModelEndpoint device,bool download,CancellationTokenSource stop){  // ↳ Startet den mitgelieferten Dienst erst nach erfolgreicher Prüfung des Anschlusses.
        var token=stop.Token;token.ThrowIfCancellationRequested();  // ↳ Ein während der Vorprüfung zurückgezogener Auftrag endet hier.
        string? root=Path.GetDirectoryName(Environment.ProcessPath);  // ↳ Der Starter muss neben der laufenden Spielanwendung liegen.
        string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);  // ↳ Modellgewichte gehören weder ins Spielverzeichnis noch in einen Hof.
        if(string.IsNullOrEmpty(root)||string.IsNullOrEmpty(local)||root.StartsWith(@"\\")||local.StartsWith(@"\\"))return "Bitte das Windows-Paket auf diesem Rechner entpacken.";  // ↳ Keine Ausführung über UNC-Pfade.
        string script=Path.Combine(root,"Start-Modell.ps1"),folder=ModelFolder(local);  // ↳ Hält den Bestand über Neustarts und Paketwechsel hinweg verfügbar.
        if(!File.Exists(script))return "Start-Modell.ps1 fehlt neben der Spielanwendung. Paket vollständig entpacken.";  // ↳ Kein Nachladen eines fremden Startskripts.
        using var locked=new FileStream(script,FileMode.Open,FileAccess.Read,FileShare.Read);  // ↳ Verhindert einen Austausch zwischen Prüfung und Ausführung.
        if(!Package(locked))return "Startskript passt nicht zum Spiel. Originalpaket erneut entpacken.";  // ↳ Benötigt exakt die Fassung dieser Spielversion.
        if(!download&&!Directory.Exists(folder))return MissingFiles;  // ↳ Ein fehlender Bestand gibt keine Netzfreigabe.
        string session=Guid.NewGuid().ToString("N");  // ↳ Reserviert einen nicht wiederverwendeten Namen für die entpackten Werkzeuge.
        using var group=OwnGroup();  // ↳ Erstellt die Windows-Prozessgruppe vor jedem Startversuch.
        using var process=new Process{StartInfo=Command(device,download,script,folder,session)};  // ↳ Behält nur den eigenen Starter im Besitz.
        int extracted=0,problem=0;  // ↳ Übernimmt aus den beiden Ausgabeströmen nur bekannte Statuskennungen.
        string? damaged=null;  // ↳ Nur ein aus festen Paketnamen gebildeter Hinweis wird zwischen den Lesern geteilt.
        void Read(object sender,DataReceivedEventArgs line){  // ↳ Leert Ausgabekanäle auch während großer Downloads ohne Protokolldatei.
            if(line.Data is not {} text)return;  // ↳ Am Ende eines Kanals gibt es keinen neuen Stand.
            if(PackageProblem(text) is {} issue){Interlocked.Exchange(ref damaged,issue);return;}  // ↳ Eine getrennte Kennung bleibt trotz umgebrochener PowerShell-Meldung lesbar.
            if(text=="OK SITZUNG "+session){Interlocked.Exchange(ref extracted,1);Report(stop,"Entpacke den geprüften CPU-Dienst …");}  // ↳ Nur eine vom Skript neu angelegte Sitzung darf später entfernt werden.
            else if(text.StartsWith("OK SHA256 ",StringComparison.Ordinal))Report(stop,"Dateien geprüft. Lokales Modell startet …");  // ↳ Eine Prüfsumme allein ist noch kein betriebsbereiter Dienst.
            else if(download&&text.StartsWith("Lade ",StringComparison.Ordinal))Report(stop,"Lade die bestätigten Dateien herunter …");  // ↳ Veröffentlicht keine Dateinamen oder persönlichen Pfade.
            else if(text.Contains("Datei fehlt",StringComparison.Ordinal))Interlocked.Exchange(ref problem,1);  // ↳ Signalisiert eine fehlende Datei beim Offline-Start.
            else if(text.Contains("Pruefsumme falsch",StringComparison.Ordinal)||text.Contains("Abweichende Datei",StringComparison.Ordinal))Interlocked.Exchange(ref problem,2);  // ↳ Keine Wiederholung mit ungeprüften Dateien.
            else if(text.Contains("Arbeitsspeicher, dieser",StringComparison.Ordinal))Interlocked.Exchange(ref problem,3);  // ↳ Belässt die Speichergrenze des Skripts unverändert.
            else if(text.Contains("Download fehlgeschlagen",StringComparison.Ordinal))Interlocked.Exchange(ref problem,4);  // ↳ Unterbrochene Dateien können nach erneuter Zustimmung fortgesetzt werden.
        }  // ↳ Ende von Read
        process.OutputDataReceived+=Read;process.ErrorDataReceived+=Read;  // ↳ Beide Kanäle bleiben unabhängig voneinander lesbar.
        Report(stop,"Prüfe die lokalen Dateien …");token.ThrowIfCancellationRequested();  // ↳ Prüft die Freigabe unmittelbar vor der Prozessanlage.
        if(!process.Start())return "Windows konnte den Modellstarter nicht öffnen.";  // ↳ Kein fremdes Programm als Ersatz.
        bool attached=false;  // ↳ Bis zur Zuordnung muss der gerade gestartete Prozess selbst beendet werden.
        try{  // ↳ Räumt auch nach Startfehler oder Abbruch auf.
            attached=AssignProcessToJobObject(group,process.SafeHandle);  // ↳ Alle gestarteten Hilfsprogramme erben dieselbe Gruppe.
            if(!attached)return "Windows konnte den Modellstart nicht absichern.";  // ↳ Ohne garantierte Zuordnung bleibt der Dienst aus.
            lock(gate)owned=true;  // ↳ Bezieht sich ausschließlich auf den eigenen Starter.
            process.BeginOutputReadLine();process.BeginErrorReadLine();  // ↳ Leert beide Pipes, bevor Ausgaben den Start aufhalten können.
            var elapsed=Stopwatch.StartNew();  // ↳ Die Wartezeit läuft unabhängig von Spieltempo und Pausen.
            var limit=TimeSpan.FromMinutes(download?120:5);  // ↳ Erlaubt einen begrenzten Erstbezug oder eine kürzere lokale Prüfung.
            bool running=false;int missed=0;  // ↳ Die erste passende Modellliste beendet die Startphase.
            while(!process.HasExited){  // ↳ Bleibt an die Lebensdauer des eigenen Prozesses gebunden.
                token.ThrowIfCancellationRequested();  // ↳ Stoppt auch Downloads oder laufendes Entpacken.
                if(!running&&elapsed.Elapsed>=limit)return "Zeitlimit beim Modellstart. Dateien und Verbindung prüfen.";  // ↳ Kein unbegrenztes Warten auf einen gestörten Abruf.
                if(Volatile.Read(ref extracted)==1&&await BedService.Ready(device,token).ConfigureAwait(false)){  // ↳ Ein vorher antwortender Fremddienst gilt nie als eigener Erfolg.
                    if(!OwnsPort(group,device.Port))return "Ein anderer Prozess belegt den Modellport.";  // ↳ Erkennt einen zwischenzeitlichen Besitzerwechsel auch bei gleichem Modellnamen.
                    running=true;missed=0;Report(stop,"Lokales Modell bereit.",true);  // ↳ Erst Modellkennung und Prozesszuordnung gemeinsam bestätigen den Start.
                }else if(running){  // ↳ Eine ausgelastete CPU kann die Antwort auf eine einzelne Prüfung verzögern.
                    Report(stop,"Prüfe den lokalen Dienst erneut …");  // ↳ Eine veraltete Bereitschaft gilt nicht für spätere Fenster.
                    if(++missed>=3)return "Der lokale Dienst antwortet nicht mehr.";  // ↳ Beendet den eigenen Dienst erst bei wiederholtem Ausfall.
                }  // ↳ Ende der Wiederholungsprüfung
                await Task.Delay(running?5000:450,token).ConfigureAwait(false);  // ↳ Prüft beim Laden häufiger und später nur gelegentlich.
            }  // ↳ Ende der Dienstbeobachtung
            process.WaitForExit(300);  // ↳ Gibt bereits gepufferten Fehlerhinweisen kurz Zeit zum Eintreffen.
            if(Volatile.Read(ref damaged) is {} detail)return detail;  // ↳ Ein belegter Dateifehler hat Vorrang vor allgemeinen Meldungen.
            return Volatile.Read(ref problem) switch{  // ↳ Nennt hilfreiche Ursachen ohne die rohe Konsolenausgabe zu übernehmen.
                1=>MissingFiles,2=>"Dateiprüfung fehlgeschlagen. Kein Modell gestartet.",  // ↳ Trennt fehlende von veränderten Dateien.
                3=>"Zu wenig Arbeitsspeicher. Kleineres Modell wählen.",4=>Interrupted,  // ↳ Eine Unterbrechung erfordert keine Umbenennung der Teildatei.
                _=>running?"Lokaler Dienst wurde beendet.":"Start fehlgeschlagen. Dateien und Windows-Richtlinien prüfen."  // ↳ Deckt auch lokale Richtlinien und Serverfehler ab.
            };  // ↳ Ende der Statuswahl
        }finally{  // ↳ Beendet nur Startskript, Abruf und Server dieser Sitzung.
            group.Dispose();  // ↳ Das letzte Gruppenhandle beendet auch Nachkommen eines bereits verschwundenen Starters.
            if(!attached&&!process.HasExited)process.Kill(entireProcessTree:true);  // ↳ Entfernt den eigenen Starter auch bei verweigerter Gruppenzuordnung.
            process.WaitForExit(1000);  // ↳ Wartet begrenzt auf die Freigabe geöffneter Programmdateien.
            if(Volatile.Read(ref extracted)!=0)Clean(folder,session);  // ↳ Die Gewichte und fortsetzbaren Teildateien bleiben erhalten.
        }  // ↳ Ende der Prozessfreigabe
    }  // ↳ Ende von Launch

    static void Clean(string folder,string session){  // ↳ Löscht ausschließlich das bestätigte Entpackverzeichnis der eigenen Sitzung.
        var path=Path.Combine(folder,"cpu-"+session);  // ↳ Der zufällige Name stammt aus diesem Prozess.
        try{  // ↳ Beim normalen Ende entfernt der Starter die Dateien bereits selbst.
            if(Directory.Exists(path)&&!File.GetAttributes(folder).HasFlag(FileAttributes.ReparsePoint)&&  // ↳ Vermeidet die Bereinigung über einen umgeleiteten Modellordner.
               !File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint))Directory.Delete(path,true);  // ↳ .NET folgt beim rekursiven Löschen keinen untergeordneten Verzeichnisverknüpfungen.
        }catch(Exception e) when(e is IOException or UnauthorizedAccessException){ }  // ↳ Bei belegten Dateien bleibt das Verzeichnis erhalten.
    }  // ↳ Ende von Clean

    [StructLayout(LayoutKind.Explicit,Size=144)]  // ↳ Windows x64 erwartet die vollständige Größe von JOBOBJECT_EXTENDED_LIMIT_INFORMATION.
    struct JobLimits { [FieldOffset(16)] public uint Flags; }  // ↳ Setzt ausschließlich BasicLimitInformation.LimitFlags und lässt alle übrigen Grenzen unverändert.
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32),DllImport("kernel32.dll",ExactSpelling=true)] static extern SafeFileHandle CreateJobObjectW(IntPtr attributes,IntPtr name);  // ↳ Erstellt eine namenlose Gruppe ohne vererbbares Handle.
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32),DllImport("kernel32.dll")] static extern bool SetInformationJobObject(SafeFileHandle job,int kind,ref JobLimits limits,int length);  // ↳ Aktiviert die automatische Beendigung beim letzten Schließen.
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32),DllImport("kernel32.dll")] static extern bool AssignProcessToJobObject(SafeFileHandle job,SafeProcessHandle process);  // ↳ Bindet genau den gestarteten Prozess.
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32),DllImport("kernel32.dll")] static extern bool IsProcessInJob(SafeProcessHandle process,SafeFileHandle job,out bool belongs);  // ↳ Prüft die Mitgliedschaft ohne Änderung oder Stoppen fremder Programme.
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32),DllImport("iphlpapi.dll")] static extern int GetExtendedTcpTable([Out] byte[]? data,ref int length,bool sort,int family,int type,int reserved);  // ↳ Ermittelt den Besitzer einer lokalen IPv4-Lauschadresse.

    static SafeFileHandle OwnGroup(){  // ↳ Verhindert zurückbleibende Server auch beim unerwarteten Ende des Spiels.
        var job=CreateJobObjectW(IntPtr.Zero,IntPtr.Zero);  // ↳ Die Gruppe kann nicht über einen fremden Namen geöffnet werden.
        var options=new JobLimits{Flags=0x2000};  // ↳ JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE gilt für alle Nachkommen.
        if(!job.IsInvalid&&SetInformationJobObject(job,9,ref options,Marshal.SizeOf<JobLimits>()))return job;  // ↳ Erst eine geschützte Gruppe darf Prozesse aufnehmen.
        job.Dispose();throw new InvalidOperationException("Prozessgruppe nicht verfügbar.");  // ↳ Verzichtet auf einen ungeschützten Start.
    }  // ↳ Ende von OwnGroup

    static bool OwnsPort(SafeFileHandle group,int port){  // ↳ Prüft nur den tatsächlich antwortenden Listener auf 127.0.0.1.
        int length=0;GetExtendedTcpTable(null,ref length,false,2,3,0);  // ↳ AF_INET und TCP_TABLE_OWNER_PID_LISTENER liefern nur lauschende IPv4-Sockets.
        if(length is <4 or >4194304)return false;  // ↳ Begrenzt die Größe der temporären Tabelle.
        byte[] data=new byte[length];  // ↳ Die Einträge werden weder protokolliert noch gespeichert.
        if(GetExtendedTcpTable(data,ref length,false,2,3,0)!=0)return false;  // ↳ Bei unsicherer Zuordnung keine Freigabe.
        int rows=BitConverter.ToInt32(data,0);  // ↳ Vor den Datensätzen steht die Zeilenzahl.
        for(int i=4;rows-->0&&i<=data.Length-24;i+=24){  // ↳ Eine MIB_TCPROW_OWNER_PID enthält sechs 32-Bit-Werte.
            if(BitConverter.ToUInt32(data,i+4)!=0x0100007f||data[i+8]*256+data[i+9]!=port)continue;  // ↳ Die Portnummer wird in Netzwerkreihenfolge geliefert.
            using var server=Process.GetProcessById(BitConverter.ToInt32(data,i+20));  // ↳ Öffnet nur den passenden lokalen Dienst zur Kontrolle.
            return IsProcessInJob(server.SafeHandle,group,out bool member)&&member;  // ↳ Ein gleicher Modellname allein reicht nicht aus.
        }  // ↳ Ende der Adressprüfung
        return false;  // ↳ Der Dienst ist beendet oder fremd.
    }  // ↳ Ende von OwnsPort

    internal static void CheckCommands(){  // ↳ Prüft Befehlsauswahl, Freigabe und Fehler ohne Prozess, Netz oder Modellgewichte.
        if(!PlatformReady(true,System.Runtime.InteropServices.Architecture.X64)||PlatformReady(false,System.Runtime.InteropServices.Architecture.X64)||  // ↳ Unterscheidet das Betriebssystem von der Architektur.
            PlatformReady(true,System.Runtime.InteropServices.Architecture.Arm64)||PlatformReady(true,System.Runtime.InteropServices.Architecture.X86))throw new InvalidOperationException("Falsche Plattformfreigabe.");  // ↳ Kein Prozessstart für diese Gegenprobe.
        if(ModelFolder("%LOCALAPPDATA%").Replace('/','\\')!=FolderHint||!MissingFiles.Contains(FolderHint)||!MissingFiles.Contains("Offline starten"))  // ↳ Der auf Windows sichtbare Zielordner muss dem tatsächlichen Startparameter entsprechen.
            throw new InvalidOperationException("Unvollständige Hilfe zum Offline-Start.");  // ↳ Der Ausweg darf keinen erneuten Download voraussetzen.
        foreach(var name in files){  // ↳ Für das Archiv und jede einzelne Modelldatei beide Zustände unterscheiden.
            string whole=PackageProblem("BP-DATEI "+name)??"",part=PackageProblem("BP-DATEI "+name+".part")??"";  // ↳ Nur künstliche Statuszeilen einspeisen.
            const string folder=@"%LOCALAPPDATA%\Bloom-Prosper\Lokale-Modelle";  // ↳ Entspricht dem lokalen Startverzeichnis ohne persönlichen Pfad.
            if(!whole.Contains(folder)||!whole.Contains(name+" um")||!part.Contains(folder)||!part.Contains(name+".part um")||whole==part||  // ↳ Der Rat muss den genauen Namen nennen.
                PackageProblem("BP-DATEI ../"+name)!=null||PackageProblem("BP-DATEI "+name+".exe")!=null||PackageProblem("BP-DATEI Fremd.zip")!=null)throw new InvalidOperationException("Unsicherer Dateihinweis.");  // ↳ Kein fremder Name erscheint im Spiel.
        }  // ↳ Ende der reinen Textprüfung.
        if(!Interrupted.Contains("behalten")||!Interrupted.Contains("bestätigen"))throw new InvalidOperationException("Fortsetzung ohne ausdrückliche Wahl.");  // ↳ Eine beschädigte Datei und eine unterbrochene Übertragung brauchen verschiedene Hinweise.
        var device=new ModelEndpoint(Enabled:true);  // ↳ Verwendet das gültige Standardprofil der lokalen Inferenz.
        foreach(var (name,profile) in new[]{("gemma-4-e2b-it","Klein"),("gemma-4-12b-it","Gemma4"),("qwen4-35b-a3b","Qwen4")}){  // ↳ Testet alle fest zugesagten CPU-Varianten.
            foreach(bool online in new[]{false,true}){  // ↳ Die Downloadzustimmung darf nur beim jeweiligen Aufruf gelten.
                string script="Ort mit Platz/Start-Modell.ps1",folder=ModelFolder("Name & Platz"),session="0123456789abcdef0123456789abcdef";  // ↳ Pfade bleiben auch bei Leerzeichen und Sonderzeichen jeweils ein Wert.
                var info=Command(device with{Name=name,Port=8091},online,script,folder,session);  // ↳ Erzeugt nur die Argumente.
                string[] expected=["-NoLogo","-NoProfile","-NonInteractive","-File",script,"-Profil",profile,"-Betrieb","CPU","-Port","8091","-Ordner",folder,"-Sitzung",session];  // ↳ Schließt zusätzliche Freigaben, erzwungenen Start und fremde Server aus.
                if(info.UseShellExecute||!info.RedirectStandardOutput||!info.RedirectStandardError||!info.ArgumentList.SequenceEqual(online?expected.Append("-Herunterladen"):expected))  // ↳ Vergleicht die gesamte Folge einschließlich der einzigen erlaubten Netzoption.
                    throw new InvalidOperationException("Fehlerhafte CPU-Startargumente.");  // ↳ Stoppt die Probe vor einem unsicheren Start.
            }  // ↳ Ende der Freigabeprüfung
        }  // ↳ Ende der drei Profile
        using var setup=new ModelSetup();  // ↳ Kein ungültiger Versuch darf einen Hintergrundauftrag erzeugen.
        foreach(var bad in new[]{device with{Enabled=false},device with{Port=0},device with{Name="eigenes"},device with{Profile=InferenceProfile.Hybrid},device with{Profile=InferenceProfile.Gpu}})  // ↳ Prüft Widerruf, Port und unzulässige Betriebsarten.
            if(setup.Start(bad,true)||setup.Busy||setup.Ready||setup.Owned||setup.Endpoint!=null)throw new InvalidOperationException("Ungültiges Profil zum Start zugelassen.");  // ↳ Auch eine Downloadfreigabe ersetzt keine Gerätefreigabe.
    }  // ↳ Ende von CheckCommands
}  // ↳ Ende von ModelSetup
