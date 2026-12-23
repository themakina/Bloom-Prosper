using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool DeviceHelp=>mindOpen&&mindTab==1&&App.Panel=="options"&&!OperatingSystem.IsBrowser();  // ↳ Begrenzt die Geräteanleitung auf den geöffneten Desktop-Reiter
    DeviceBenchmark? benchmark;  // ↳ Behält nur die aktuelle Probe im Gerätefenster.
    CancellationTokenSource? benchmarkStop;  // ↳ Bricht auch eine laufende lokale Anfrage ab.
    internal string BenchmarkNote=>benchmark?.Summary??"";  // ↳ Zeigt Fortschritt oder Empfehlung für das gespeicherte Profil.
    internal string ProfileAdvice=>draftDevice==Device&&benchmark is {Done:true} run?run.Advice:"";  // ↳ Verwirft den Rat schon bei einer ungespeicherten Profiländerung.
    void StopBenchmark(){  // ↳ Verwirft veraltete Empfehlungen und gibt die Abbruchquelle frei.
        benchmarkStop?.Cancel();  // ↳ Benachrichtigt Dienst und Warteschlange.
        benchmarkStop?.Dispose();  // ↳ Gibt die Quelle nach dem Abbruch frei.
        benchmarkStop=null;benchmark=null;  // ↳ Verspätete Ergebnisse erreichen die Anzeige nicht mehr.
    }  // ↳ Ende von StopBenchmark
    void StartBenchmark(){  // ↳ Nur der bewusste Start mit gespeichertem Profil löst Anfragen aus.
        if(OperatingSystem.IsBrowser()||!Device.Enabled||!Device.Valid()||draftDevice!=Device)return;  // ↳ Verlangt lokale Freigabe und unveränderte Einstellungen.
        StopBenchmark();  // ↳ Entfernt den alten Befund vor einer Wiederholung.
        benchmarkStop=new();  // ↳ Erzeugt ein unabhängiges Abbruchsignal.
        benchmark=new(Device,probeService??MindService.Shared,App.Testing&&probeService!=null?benchmarkClock:null);  // ↳ Verwendet die gemeinsame Warteschlange ohne Hofdaten.
        PollBenchmark();  // ↳ Prüft die Last vor der ersten Anfrage.
    }  // ↳ Ende von StartBenchmark
    void PollBenchmark(){  // ↳ Prüft die Rückgabe ohne auf den Dienst zu warten.
        PollSetup();  // ↳ Der Start darf auch nach Verlassen der Einstellungen zu Ende laufen.
        if(benchmark is not {} run)return;  // ↳ Außerhalb der Probe entstehen keine Lastabfragen.
        if(!mindOpen||mindTab!=1||draftDevice!=Device){StopBenchmark();return;}  // ↳ Ein Profilwechsel entwertet den Befund.
        if(run.Done||benchmarkStop==null)return;  // ↳ Die Empfehlung bleibt bis zum Wechsel sichtbar.
        string prior=run.Summary;  // ↳ Zeichnet Fortschritt nur bei einer Änderung neu.
        run.Poll(run.NeedsLoad?LocalLoad():default,benchmarkStop.Token);  // ↳ Schließt die Wartezeit bis zu diesem Bild ein.
        if(run.Summary!=prior)QueueRedraw();  // ↳ Aktualisiert den Hinweis und die Schaltfläche.
    }  // ↳ Ende von PollBenchmark

    bool devicePerformance;  // ↳ Der Unterreiter gehört nur zum geöffneten Gerätefenster und wird nicht gespeichert.
    void DeviceWindow(){  // ↳ Beide Seiten teilen Entwurf, Freigabestatus und Speichern.
        if(OperatingSystem.IsBrowser()){  // ↳ Die Vorschau zeigt weiterhin nur den Hinweis zum klassischen Spiel.
            T("Auf diesem Rechner",158,273,540,26,Ink,false,true);  // ↳ Benennt den Geltungsbereich der Einstellung.
            Hint("Das lokale Modell ist in der Desktopversion verfügbar. Im Browser gelten die klassischen Regeln.",158,345,754,Ink);  // ↳ Verweist auf die lokale Fassung.
            return;  // ↳ Im Browser gibt es keinen Modellzugriff.
        }  // ↳ Ende der Browseransicht.
        TabButton(158,255,157,46,"Verbindung",()=>{  // ↳ Manuelle Verbindung für eigene Dienste.
            if(benchmark is {Done:false})StopBenchmark();  // ↳ Beendet nur den laufenden Leistungstest.
            CloseSetupPage();devicePerformance=false;  // ↳ Keine ausstehende Bestätigung beim späteren Wiederöffnen.
        },!devicePerformance&&!setupPage,size:16);  // ↳ Der aktive Reiter folgt der sichtbaren Seite.
        TabButton(323,255,150,46,"Einrichtung",()=>{  // ↳ Das Öffnen löst weder Installation noch Modellanfrage aus.
            StopBenchmark();devicePerformance=false;setupPage=true;  // ↳ Der Gerätevorschlag und die Verbindung bleiben getrennt.
        },setupPage,size:16);  // ↳ Zeigt den gewählten Reiter.
        TabButton(481,255,211,46,"Leistung und Test",()=>{CloseSetupPage();devicePerformance=true;},devicePerformance,size:16);  // ↳ Keinen Download beim Wechsel zur Messung bestätigen.
        if(setupPage){SetupPage();return;}  // ↳ Es gibt jeweils nur eine aktive Eingabefläche.
        var e=draftDevice;  // ↳ Auch ungespeicherte Eingaben bleiben beim Wechsel erhalten.
        Box(741,251,699,553,Pine,19);  // ↳ Gemeinsame Fläche für Hinweise, Prüfstand und Speichern.
        if(devicePerformance)DevicePerformance(e);else DeviceConnection(e);  // ↳ Nur die sichtbare Seite meldet aktive Eingabefelder an.
        if(Device.Enabled&&e==Device&&GateNote() is var gate)T(gate,773,655,611,16,gate.StartsWith("Jetzt gesperrt",StringComparison.Ordinal)?Ochre:Mint);  // ↳ Ruft T auf, falls Device.Enabled&&e==Device&&GateNote() is…
        T(!e.Valid()?"Bitte gültigen Modellnamen und Port eingeben.":e!=Device?"Änderungen noch nicht gespeichert":deviceStatus,773,686,611,17,Ochre);  // ↳ Ruft T auf
        Button(773,724,devicePerformance?322:629,52,"Geräteprofil speichern",SaveDevice,blocked:e.Valid()?null:"Modellname mit Buchstaben, Ziffern und - _ . / : eingeben.",primary:true);  // ↳ Beide Unterreiter speichern denselben Entwurf erst auf ausdrückliche Bestätigung.
        if(!devicePerformance)return;  // ↳ Auf der Verbindungsseite bleibt der Prüfauftrag vollständig ausgeblendet.
        if(benchmark is {Done:false})Button(1109,724,293,52,"Test abbrechen",StopBenchmark,dark:true);  // ↳ Erlaubt einen Abbruch während jeder Anfrage.
        else Button(1109,724,293,52,"Benchmark starten",StartBenchmark,dark:true,  // ↳ Misst nur den tatsächlich eingestellten Dienst.
            blocked:e!=Device||!Device.Enabled||!Device.Valid()?"Lokale Anfragen zulassen und das Geräteprofil speichern.":null,  // ↳ Erklärt die notwendige Gerätefreigabe.
            advice:"Prüft Tempo und gültige Auswahl, keine fachliche Bewertung. Der Dienst muss laufen.");  // ↳ Grenzt die Aussage der Probe ein.
    }  // ↳ Ende des Gerätefensters.
    void EditDevice(ModelEndpoint next){  // ↳ Jede tatsächliche Bearbeitung zählt bereits vor dem Speichern.
        if(next==draftDevice)return;  // ↳ Unveränderte Feldsignale stören keinen laufenden Start.
        DropSetupChoice();draftDevice=next;  // ↳ Auch eine Rückkehr zu alten Werten erneuert keine Freigabe.
    }  // ↳ Dienst und gespeichertes Profil laufen unabhängig weiter.
    void DeviceConnection(ModelEndpoint e){  // ↳ Trennt die Verbindung zum Dienst von dessen Leistungsgrenzen.
        Toggle("model.enabled",158,336,534,"Lokale Anfragen zulassen",e.Enabled,on=>EditDevice(draftDevice with{Enabled=on}),"Nur an 127.0.0.1. Diese Freigabe gehört zum Gerät und folgt keinem Spielstand.");  // ↳ Geänderte Eingabe sofort gegen eine ausstehende CPU-Übernahme absichern.
        // The names the start script gives its three profiles. Any other name is a model of the player's own.
        string[] names=["qwen4-35b-a3b","gemma-4-12b-it","gemma-4-e2b-it"];  // ↳ Initialisiert names mit ["qwen4-35b-a3b","gemma-4-12b-it"…
        int known=Array.IndexOf(names,e.Name);  // ↳ Initialisiert known mit Array.IndexOf(names,e.Name)
        T("Modellprofil",158,410,534,18,Ink);  // ↳ Kennzeichnet die Liste der vom Startskript angebotenen Profile.
        Choice("model.profile",158,441,534,["Qwen4-35B-A3B","Gemma 4 12B IT","Gemma 4 E2B IT","Anderes lokales Modell"],known<0?names.Length:known,  // ↳ Ruft Choice auf
            i=>EditDevice(draftDevice with{Name=i<names.Length?names[i]:""}),"Serverkennung übernehmen oder eigenen Namen eingeben.");  // ↳ Geänderte Eingabe sofort gegen eine ausstehende CPU-Übernahme absichern.
        T("Modellname beim Dienst",158,507,534,18,Ink);  // ↳ Die Serverkennung bleibt auch bei gefülltem Freitextfeld beschriftet.
        SearchField("model.name",158,537,534,e.Name,s=>EditDevice(draftDevice with{Name=s}),"Modellname des lokalen Servers");  // ↳ Geänderte Eingabe sofort gegen eine ausstehende CPU-Übernahme absichern.
        RangeField("model.port","Port",158,618,534,e.Port,1024,65535,n=>EditDevice(draftDevice with{Port=n}));  // ↳ Geänderte Eingabe sofort gegen eine ausstehende CPU-Übernahme absichern.
        Hint("Das Profil gilt für diesen Rechner und alle Höfe. Anfragen gehen nur an 127.0.0.1.",158,710,534,Fade,18,25);  // ↳ Stellt den lokalen Umfang vor dem Speichern klar.
        T("Lokales Modell einrichten",773,302,614,26,Milk,false,true);  // ↳ Erklärt den sicheren Weg von der Einrichtung zur Beratung.
        T("1   Dienst starten",773,363,614,20,Mint);  // ↳ Der Dienst läuft außerhalb des Spiels.
        Hint("Unter „Einrichtung“ kannst du das Modell installieren. Der erste Download braucht Internet.",773,401,614,Sub,18,24);  // ↳ Die Einrichtung installiert kein Modell.
        T("2   Verbindung speichern",773,464,614,20,Mint);  // ↳ Trennt die Freigabe des Geräts von derjenigen des Hofs.
        Hint("Prüfe Modellname und Port. Erlaube lokale Anfragen und speichere das Geräteprofil.",773,501,614,Sub,18,24);  // ↳ Beschreibt die Eingaben auf der linken Seite.
        T("3   Bereiche freigeben",773,565,614,20,Mint);  // ↳ Die Module bleiben in der Hand des Spielers.
        Hint("Wähle unter „Bereiche“ Modus und Freigabe. Unter „Leistung und Test“ kannst du die Antwortzeit prüfen.",773,599,614,Sub,18,24);  // ↳ Verweist auf die getrennten Wege zur Hofentscheidung und zum freiwilligen Test.
    }  // ↳ Ende der Verbindungseinstellungen.
    readonly ModelSetup setup=new();  // ↳ Ein eigener Dienst je laufendem Spiel, unabhängig vom geladenen Hof.
    static readonly string[] setupNames=["gemma-4-e2b-it","gemma-4-12b-it","qwen4-35b-a3b"];  // ↳ Nur die festgelegten Paketkennungen gelangen an die Einrichtung.
    static readonly string[] setupTitles=["Gemma 4 E2B IT","Gemma 4 12B IT","Qwen4-35B-A3B"];  // ↳ Lesbare Bezeichnungen passend zur Profilauswahl.
    static readonly string[] setupSizes=["ca. 3 GiB","ca. 7 GiB","ca. 32,8 GiB"];  // ↳ Modellgewichte ohne Serverarchiv und Arbeitsordner.
    bool setupPage;  // ↳ Die Einrichtung ersetzt weder die manuelle Verbindung noch den Leistungstest.
    int setupChoice=-1;  // ↳ Die erste Anzeige übernimmt ein gespeichertes Paket oder das kleine Einstiegsprofil.
    ModelEndpoint? setupConfirm,setupRequest;  // ↳ Bestätigung und laufender Start sind an eine konkrete Profilkopie gebunden.
    string setupNote="",lastSetup="";  // ↳ Nur Zustandswechsel erfordern eine neue Anzeige.
    void CloseSetupPage(){setupPage=false;setupConfirm=null;setupChoice=-1;}  // ↳ Ein nicht bestätigter Download verfällt beim Verlassen.
    public override void _ExitTree(){setup.Dispose();}  // ↳ Beendet beim Spielende ausschließlich den selbst gestarteten Rechnerdienst.
    internal void DropSetupChoice(){  // ↳ Nur den offenen Übernahmewunsch lösen, nicht den laufenden Dienst beenden.
        setupConfirm=null;  // ↳ Eine unbestätigte Downloadwahl gilt ebenfalls nicht weiter.
        if(setupRequest!=null||setupNote!=""&&(setup.Busy||setup.Ready||setup.Owned)){  // ↳ Die Einrichtung darf keine inzwischen unzutreffende Profilzusage anzeigen.
            setupRequest=null;  // ↳ Der laufende Vorgang erhält kein Schreibrecht mehr.
            setupNote="Keine automatische Übernahme. Es gilt das gespeicherte Geräteprofil unter „Verbindung“.";  // ↳ Der Dienst und die Gerätefreigabe sind unabhängig.
        }  // ↳ Ende der aufgehobenen Übernahme.
    }  // ↳ Ende der Freigaberücknahme.
    void PollSetup(){  // ↳ Die Einrichtung darf im Hintergrund weiterarbeiten.
        if(setupRequest!=null&&setup.Completion is {Busy:false} result)FinishSetup(result.Ready,result.Owned);  // ↳ Ein vorhandener Dienst beweist keine bestimmte Hardware.
        if(setupPage&&lastSetup!=setup.Status){lastSetup=setup.Status;QueueRedraw();}  // ↳ Eine Statusänderung auch nach Widerruf anzeigen.
    }  // ↳ Ende der laufenden Prüfung.
    void FinishSetup(ModelEndpoint? ready,bool owned){  // ↳ Nur der eigene Starter kennt den angeforderten CPU-Betrieb.
        if(setupRequest is not {} requested)return;  // ↳ Eine manuelle Wahl oder ein Hofwechsel hat Vorrang.
        if(draftDevice!=Device){DropSetupChoice();QueueRedraw();return;}  // ↳ Auch bei einem inzwischen abweichenden Entwurf keine neue Gerätefreigabe speichern.
        setupRequest=null;  // ↳ Jede Rückmeldung höchstens einmal übernehmen.
        if(ready==requested&&!owned)setupNote="Dienst schon aktiv. Prüfe „Verbindung“ und die Hardware unter „Leistung und Test“. Das Profil bleibt erhalten.";  // ↳ Eine Kennung allein darf die Grafiksperre nicht aufheben.
        else if(ready==requested){  // ↳ Nur ein geprüfter Start durch das Spiel darf die Freigabe übernehmen.
            draftDevice=requested;WriteDevice();  // ↳ Nur die unveränderte Entscheidung des Spielers übernehmen.
            setupNote=Device==requested?"Verbindung gespeichert. Wähle die Freigabe unter „Bereiche“.":deviceStatus;  // ↳ Die erfolgreiche Übernahme von einem Schreibfehler unterscheiden.
        }  // ↳ Ende der Profilübernahme.
        QueueRedraw();  // ↳ Den abgeschlossenen Auftrag aus der Ansicht entfernen.
    }  // ↳ Ende der einmaligen Ergebnisprüfung.
    void SetupDraft(ModelEndpoint saved,ModelEndpoint draft){  // ↳ Einen ungespeicherten Port oder eine geänderte Lastgrenze vor dem Start klären.
        bool limits=draft.Enabled==saved.Enabled&&draft.Name==saved.Name&&draft.Port==saved.Port;  // ↳ Bei reinen Leistungseinstellungen direkt zur richtigen Seite führen.
        bool Current()=>DeviceHelp&&setupPage&&saved==Device&&draft==draftDevice&&setupRequest==null&&!setup.Busy&&!setup.Owned&&!setup.Ready;  // ↳ Alte Schaltflächen dürfen keine neuere Auswahl verwerfen.
        T("Geräteprofil geändert",158,350,534,24,Ink,false,true);  // ↳ Die noch offene Entscheidung vom Startfehler abgrenzen.
        T($"Gespeichert   ·   Port {saved.Port}",158,414,534,19,Green);  // ↳ Der bisherige Dienst bleibt bis zur Bestätigung maßgeblich.
        T($"Entwurf   ·   Port {draft.Port}",158,456,534,19,Ink);  // ↳ Den gewählten Anschluss auch ohne Speichern prüfen können.
        Hint(limits?"Du hast die Leistungseinstellungen geändert.":"Du hast die Verbindung geändert. Prüfe auch die Einstellungen unter „Leistung und Test“.",158,520,521,Ink,18,26);  // ↳ Keine privaten Modellnamen aus dem Entwurf ausgeben.
        Box(741,251,699,553,Pine,19);  // ↳ Den bisherigen Platz für den Startdialog verwenden.
        T("Vor dem Start",773,310,614,25,Milk,false,true);  // ↳ Auch der Offlineweg verwendet ein Geräteprofil.
        Hint("Prüfe deine Änderungen und speichere das Geräteprofil. Oder verwirf den Entwurf, um mit den gespeicherten Werten fortzufahren.",773,374,608,Sub,18,26);  // ↳ Keine automatische Auswahl eines anderen Ports.
        Hint("Beides startet noch keinen Dienst und lädt keine Dateien herunter.",773,526,608,Mint,18,26);  // ↳ Ein Start erfordert eine gesonderte Entscheidung.
        Button(773,645,629,52,limits?"Leistung prüfen":"Verbindung prüfen",()=>{if(Current()){CloseSetupPage();devicePerformance=limits;}},primary:true);  // ↳ Das Bearbeiten ohne Profilwechsel fortsetzen.
        Button(773,722,629,52,"Geräteentwurf verwerfen",()=>{if(Current())EditDevice(saved);},dark:true);  // ↳ Nur den angezeigten Entwurf zurücknehmen.
    }  // ↳ Ende der Entscheidung über ungesicherte Felder.
    // Ohne das Windows-Paket für x64 nennen beide Startknöpfe denselben Grund wie die Statuszeile. Bisher blieben sie dort
    // ohne Hinweis matt (BP-136.01).
    internal const string SetupUnsupported="Die Einrichtung erfordert das Windows-Paket für x64. Deinen eigenen Dienst kannst du unter „Verbindung“ eintragen.";  // ↳ Statuszeile und Sperrgrund.
    internal static bool SetupSupported=>ModelSetup.Supported&&!OS.HasFeature("editor");  // ↳ Nur ein unterstütztes Windows-Paket darf einen Dienst starten, auch die Probe fragt das.
    void SetupPage(){  // ↳ Startet ausschließlich eine lokale CPU-Installation nach Wahl des Spielers.
        if(setupChoice<0)setupChoice=Math.Max(0,Array.IndexOf(setupNames,setup.Endpoint?.Name??(Device.Enabled?Device.Name:"")));  // ↳ Bei der ersten Einrichtung das kleinste Modell vorauswählen.
        var saved=Device;int choice=setupChoice;  // ↳ Profil und Paketauswahl an die tatsächlich angezeigte Entscheidung binden.
        var next=saved with{Enabled=true,Name=setupNames[choice],Profile=InferenceProfile.Cpu};  // ↳ Die bestätigte Einrichtung startet grundsätzlich ein CPU-Profil.
        bool Active()=>setup.Busy||setup.Ready||setup.Owned||setupRequest!=null;  // ↳ Auch während einer späteren Bearbeitung den Abbruch zugänglich halten.
        bool pending=setupConfirm==next,active=Active();  // ↳ Der Download benötigt die Zustimmung für genau dieses Paket.
        if(!active&&draftDevice!=saved&&(App.Testing||SetupSupported)){SetupDraft(saved,draftDevice);return;}  // ↳ Weder offline noch mit Download still den alten Port verwenden.
        bool supported=SetupSupported;  // ↳ Nur ein unterstütztes Windows-Paket darf einen Dienst starten.
        bool Current()=>DeviceHelp&&setupPage&&!Active()&&Device==saved&&draftDevice==saved&&setupChoice==choice;  // ↳ Bei einem schnellen Wechsel keine veraltete Schaltfläche anwenden.
        void Start(bool download){  // ↳ Die endgültige Entscheidung unmittelbar vor dem Start prüfen.
            if(!supported||App.Testing||!Current()||(download?setupConfirm!=next:setupConfirm!=null))return;  // ↳ Kein Teststart und keine unbestätigte oder überholte Auswahl.
            setupConfirm=null;setupNote="";  // ↳ Bei einem Fehler muss ein neuer Download wieder bewusst gewählt werden.
            if(setup.Start(next,download))setupRequest=next;  // ↳ Erst nach lokaler Bestätigung als Geräteprofil speichern.
            QueueRedraw();  // ↳ Status sofort statt eines weiteren Startknopfes anzeigen.
        }  // ↳ Ende der lokalen Startanforderung.
        T("Modell für die CPU",158,349,534,22,Ink,false,true);  // ↳ Für GPU und Hybrid bleibt die manuelle Verbindung erhalten.
        if(active)T(setup.Endpoint?.Name??next.Name,158,410,534,20,Green);  // ↳ Keine irreführende Profilwahl während des Starts.
        else Choice("model.setup",158,381,534,setupTitles,setupChoice,i=>{setupChoice=i;setupConfirm=null;setupNote="";},"Paket auswählen. Bei einer Änderung erneut bestätigen.");  // ↳ Keine stillschweigende Größenänderung nach Zustimmung.
        T($"Modellgröße   ·   {setupSizes[setupChoice]}",158,474,534,20,Green,false,true);  // ↳ Downloadgröße vor dem Start sichtbar machen.
        string memory=next.Name switch{  // ↳ Angaben zur CPU-Prüfung des Startskripts getrennt von der Größe der Modelldateien anzeigen.
            "gemma-4-12b-it"=>"Ab 12 GiB erkanntem Arbeitsspeicher. Empfohlen sind 16 GB.",  // ↳ Unterhalb der gemeldeten Grenze stoppt das Startskript.
            "qwen4-35b-a3b"=>"Ab 44 GiB erkanntem Arbeitsspeicher. Empfohlen sind 48 GB.",  // ↳ Die Größe der beiden Dateien ist keine Speicherzusage.
            _=>"Kleinstes Paket. Keine feste RAM-Grenze im Starter."};  // ↳ Auch hier sind ausreichende Reserven erforderlich.
        Hint(memory+" Plane auch Platz für den Dienst und das Entpacken ein.",158,516,527,Ink,18,25);  // ↳ Bis zu vier Zeilen vor der gesonderten Erklärung zur Freigabe.
        string activeProfile=Device.Enabled?$"Lokale Anfragen erlaubt für {Device.Name} auf Port {Device.Port}.":"Lokale Anfragen sind ausgeschaltet.";  // ↳ Die gültige Geräteeinstellung stammt stets aus dem gespeicherten Profil.
        Hint(active&&setupRequest==null?activeProfile:$"Startet das Spiel den Dienst, speichert es das CPU-Profil mit Port {next.Port} und erlaubt lokale Anfragen. Läuft schon ein Dienst, bleibt dein Profil erhalten.",158,625,531,Ink,18,25);  // ↳ Vor der Zustimmung beide Fälle verständlich unterscheiden.
        Box(741,251,699,553,Pine,19);  // ↳ Status und Bestätigung neben den Paketdaten.
        T(active?"Lokaler Dienst":pending?"Download bestätigen":"Automatische Einrichtung",773,307,617,25,Milk,false,true);  // ↳ Der erste Klick dient nur der Übersicht.
        T("Für den Download ist eine Internetverbindung nötig.",773,366,631,18,Ochre,false,true);  // ↳ Auch vor dem ersten Klick sichtbar.
        Hint("Fehlende Dateien kommen von GitHub und Hugging Face. Das Spiel prüft die Dateien und startet den Dienst auf diesem Rechner. Vorhandene Pakete kannst du offline starten.",773,407,616,Sub,18,25);  // ↳ Keine Hofdaten an den Downloadanbieter übermitteln.
        string status=setup.Status;  // ↳ Der Dienst liefert ausschließlich festgelegte Rückmeldungen.
        if(pending)status=$"{setupTitles[setupChoice]}   ·   {setupSizes[setupChoice]} plus Dienst";  // ↳ Direkt vor dem Download dieselbe Wahl wiederholen.
        else if(!supported)status=SetupUnsupported;  // ↳ Andere Laufzeitumgebungen behalten den manuellen Zugang.
        Hint(status,773,544,614,Milk,18,24);  // ↳ Zeigt Fehler auch bei abgebrochener oder fehlender Verbindung.
        if(active&&setupNote!="")Hint(setupNote,773,635,614,Mint,17,23);  // ↳ Bei einem Startfehler bleibt der gesamte Raum für die konkrete Abhilfe frei.
        if(active){  // ↳ Ein laufender Start kann abgebrochen werden.
            Button(773,722,629,52,setup.Busy?"Abbrechen":setup.Owned?"Dienst beenden":"Verbindungsprüfung beenden",()=>{setupRequest=null;setupNote="";setup.Stop();},dark:true,control:"Einrichtung beenden");  // ↳ Beendet niemals fremde Dienste.
        }else if(pending){  // ↳ Der Download bleibt von der netzfreien Wahl klar getrennt.
            Button(773,722,393,52,"Herunterladen und starten",()=>Start(true),primary:true,advice:"Für fehlende Dateien ist Internet nötig. "+memory);  // ↳ Auch die letzte Bestätigung nennt Internetbedarf und das gewählte Profil.
            Button(1182,722,220,52,"Zurück",()=>setupConfirm=null,dark:true,control:"Download verwerfen");  // ↳ Ohne Verbindung oder Dateiänderung zurückkehren.
        }else{  // ↳ Offline-Start kann keine fehlenden Pakete nachladen.
            Button(773,722,340,52,"Einrichten und starten",()=>{if(Current()){setupConfirm=next;setupNote="";}},blocked:supported||App.Testing?null:SetupUnsupported,primary:true);  // ↳ Nur zur zweiten Entscheidung wechseln, ohne Windows-Paket mit Grund gesperrt.
            Button(1128,722,274,52,"Offline starten",()=>Start(false),blocked:supported?null:SetupUnsupported,dark:true);  // ↳ Vorhandene Dateien prüfen, Netzwerkabrufe gesperrt lassen, ohne Windows-Paket mit Grund gesperrt.
        }  // ↳ Ende der Startauswahl.
    }  // ↳ Ende der Einrichtungsseite.
    void DevicePerformance(ModelEndpoint e){  // ↳ Zeigt Lastgrenzen, Gartenfrist und freiwillige Messung auf derselben Seite.
        T("Hardware des Dienstes",158,345,534,18,Ink);  // ↳ Das Profil bezeichnet die Betriebsart des bereits gestarteten Dienstes.
        Choice("model.hardware",158,377,534,["CPU","Hybrid","GPU"],(int)e.Profile,i=>EditDevice(draftDevice with{Profile=(InferenceProfile)i}),"Passend zum Start des Modelldienstes einstellen. Hier wird nur die Lastgrenze angewendet.");  // ↳ Geänderte Eingabe sofort gegen eine ausstehende CPU-Übernahme absichern.
        RangeField("model.deadline","Dienstlimit",158,462,534,e.Seconds,1,60,n=>EditDevice(draftDevice with{Seconds=n}),"s");  // ↳ Geänderte Eingabe sofort gegen eine ausstehende CPU-Übernahme absichern.
        RangeField("model.ram","RAM frei",158,536,534,e.ReserveMb,128,16384,n=>EditDevice(draftDevice with{ReserveMb=n}),"MiB",128);  // ↳ Geänderte Eingabe sofort gegen eine ausstehende CPU-Übernahme absichern.
        if(e.Profile!=InferenceProfile.Cpu)RangeField("model.video","Spiel-VRAM",158,610,534,e.VideoLimitMb,128,65536,n=>EditDevice(draftDevice with{VideoLimitMb=n}),"MiB",128);  // ↳ Geänderte Eingabe sofort gegen eine ausstehende CPU-Übernahme absichern.
        Hint("Die Auswahl prüft die Last des Spiels. CPU, GPU oder Hybrid stellst du beim Start des Dienstes ein.",158,e.Profile==InferenceProfile.Cpu?636:705,534,Fade,18,25);  // ↳ Erklärt die getrennte Hardwarewahl mit Platz für die zusätzliche Grafikspeichergrenze.
        T("Wartezeit und Benchmark",773,302,614,26,Milk,false,true);  // ↳ Ordnet die beiden unterschiedlichen Grenzen im Spiel ein.
        Hint("Das Dienstlimit schließt die Warteschlange ein. Für die Gartenhilfe gilt immer die kürzere Frist.",773,357,614,Sub,18,24);  // ↳ Eine längere Gartenfrist verlängert nie das Dienstlimit.
        if(e==Device&&LateGardenActions is {Length:>0} names){  // ↳ Nur der gespeicherten Konfiguration den tatsächlich beobachteten Verzug zuordnen.
            T(names,773,421,614,18,Ochre);  // ↳ Alle drei Hilfen passen auch bei großer Schrift oberhalb der Auswahlliste.
            T(GardenNext,773,447,614,18,Sub);  // ↳ Die empfohlene Handlung behält eine eigene Zeile.
        }else Hint("Du kannst beim Pflanzenrat, beim Sitzplatz und in der Morgenrunde jederzeit selbst wählen.",773,421,614,Sub,18,24);  // ↳ Auch einen Profilentwurf ohne fremden Messwert erläutern.
        Choice("model.garden",773,487,614,["Gartenhilfe · 1,4 s (Standard)","Gartenhilfe · 3 s"],e.LongerGardenAdvice?1:0,i=>{  // ↳ Bietet ausschließlich die zwei festgelegten Wartezeiten an
            StopBenchmark();EditDevice(draftDevice with{LongerGardenAdvice=i==1});  // ↳ Geänderte Eingabe sofort gegen eine ausstehende CPU-Übernahme absichern.
        },"Für Pflanzenrat, Sitzplatz und Morgenrunde. Ein kürzeres Dienstlimit gilt weiter. Du kannst sofort selbst wählen.");  // ↳ Gilt weder für automatische Entscheidungen noch als neue Freigabe
        if(App.Testing)GardenSlot=ScreenRect(new(765,475,632,61));  // ↳ Misst den verfügbaren Platz vor dem Ende der Fensterzeichnung
        string active="Gespeicherte Wartezeit für Gartenhilfe · "+DeviceBenchmark.GardenTime(Device);  // ↳ Zeigt auch während einer Änderung die weiterhin gültige Wartezeit
        T(ProfileAdvice==""?active:active+"   ·   F1 zum Ergebnis",773,552,614,17,Mint);  // ↳ Zeigt bei einem erklärungsbedürftigen Befund den direkten Weg zur Hilfe.
        Hint(benchmark==null||e!=Device?"Sechs Testfragen ohne Hofdaten. Du kannst sofort selbst wählen. F1 erklärt Hardware und Zeitgrenzen.":BenchmarkNote,773,586,614,Sub,17,22);  // ↳ Zeigt eine Messung ausschließlich unter dem dazugehörigen Profil
    }  // ↳ Ende der Leistungsseite.
    // Bloom Social. The household answers a request to talk things over, natively or through the local model.
    BloomTicket? amends;  // ↳ Legt amends vom Typ BloomTicket? an
    Task<MindAnswer>? amendsJob;  // ↳ Legt amendsJob vom Typ Task<MindAnswer>? an
    CancellationTokenSource? amendsStop;  // ↳ Legt amendsStop vom Typ CancellationTokenSource? an
    string amendsText="";  // ↳ Initialisiert amendsText mit ""
    int amendsActor;  // ↳ Legt amendsActor vom Typ int an
    void ForgetAmends(){  // ↳ Definiert die Aktion ForgetAmends
        amendsStop?.Cancel();amendsStop?.Dispose();amendsStop=null;amends=null;amendsJob=null;  // ↳ Setzt ForgetAmends fort
    }  // ↳ Ende von ForgetAmends
    void AskAmends(int actor){  // ↳ Definiert die Aktion AskAmends
        ForgetAmends();amendsActor=actor;amendsText="";forgetPrompt=false;  // ↳ Ruft ForgetAmends auf
        if(V.Brain.Prepare(new(Reconciliation.Key,actor)) is not {} ticket)return;  // ↳ Beendet den Aufruf, falls V.Brain.Prepare(new(Reconciliation.Key…
        if(!ticket.Available){amendsText=ticket.State.Block+" "+ticket.State.Next;return;}  // ↳ Führt den Zweig aus, wenn !ticket.Available
        amends=ticket;  // ↳ Setzt amends auf ticket
        if(V.Policy("relations").Mode<Assistance.Decision){SettleAmends();return;}  // ↳ Führt den Zweig aus, wenn V.Policy("relations").Mode<Assistance…
        amendsStop=new();  // ↳ Setzt amendsStop auf eine neue Instanz mit ()
        amendsJob=AskForWindow(ticket,amendsStop.Token);  // ↳ Begrenzt die Entscheidung auf die freigegebene Aussprache
        PollAmends();  // ↳ Ruft PollAmends auf
    }  // ↳ Ende von AskAmends
    void PollAmends(){  // ↳ Definiert die Aktion PollAmends
        if(amendsJob is not {IsCompleted:true} job||amends is not {} ticket)return;  // ↳ Beendet den Aufruf, falls amendsJob is not {IsCompleted:true}…
        amendsJob=null;  // ↳ Setzt amendsJob auf null
        if(job.IsCompletedSuccessfully)V.Brain.ApplyAnswer(ticket,job.Result);  // ↳ Ruft V.Brain.ApplyAnswer auf, falls job.IsCompletedSuccessfully
        SettleAmends();  // ↳ Ruft SettleAmends auf
        QueueRedraw();  // ↳ Ruft QueueRedraw auf
    }  // ↳ Ende von PollAmends
    void SettleAmends(){  // ↳ Definiert die Aktion SettleAmends
        if(amends is not {} ticket)return;  // ↳ Beendet den Aufruf, falls amends is not {} ticket
        var result=V.Brain.Commit(ticket,ticket.Selected);  // ↳ Initialisiert result mit V.Brain.Commit(ticket,ticket.Selected)
        ForgetAmends();  // ↳ Ruft ForgetAmends auf
        amendsText=result.Message;  // ↳ Setzt amendsText auf result.Message
        App.Act(result);  // ↳ Ruft App.Act mit result auf
    }  // ↳ Ende von SettleAmends
    internal static string PaidComparison(Exchange e)=>e.PaidDifference is decimal change?  // ↳ Erst nach erfolgter Zahlung vergleichen.
        $"Vorheriges Gebot {Euro.Show(e.Total-change)} · Unterschied zum Erlös {Cash(change)}":"";  // ↳ Die Differenz ist keine zusätzliche Einnahme.
    internal static (string Price,string Result) MemoryReceipt(Exchange e){  // ↳ Vergleicht ausschließlich die Preise des abgeschlossenen Gesprächs.
        string wish=e.Requested>0?$"Wunsch {Euro.Show(e.Requested)}":"Kein Preiswunsch";  // ↳ Null steht für eine freie Anfrage und keinen kostenlosen Verkauf.
        string outcome=e.Outcome switch{  // ↳ Nur die Übergabe führt zu einer Einnahme.
            ConversationEnd.Delivered=>"Bezahlt",ConversationEnd.Cancelled=>"Abgebrochen",  // ↳ Ein abgebrochener Weg ist keine eigene Absage.
            ConversationEnd.Declined=>"Von dir abgelehnt",_=>"Unterwegs"};  // ↳ Eine noch offene Zusage ist kein Erlös.
        return ($"Je Stück   ·   {wish}   ·   Gebot {Euro.Show(e.Unit)}   ·   Gesamtgebot {Euro.Show(e.Total)}",  // ↳ Zeigt das tatsächlich ausgewählte Gebot unabhängig von heutigen Preisen.
            $"{outcome}   ·   Erlös {Euro.Show(e.Outcome==ConversationEnd.Delivered?e.Total:0)}");  // ↳ Trennt den gebotenen Stückpreis vom gesamten Zahlungseingang.
    }  // ↳ Ende des Preisvergleichs.
    string memoryBuyer="",contractQuery="";  // ↳ Nur die offene Ansicht kennt die aktuelle Suche.
    static readonly string[] memoryBuyers=Valley.Content.Buyers.Keys.Order(StringComparer.Ordinal).ToArray();  // ↳ Dieselbe Reihenfolge gilt vor und nach dem Laden.
    void SelectMemory(int index){  // ↳ Bei jedem Wechsel die alte Bestätigung verwerfen.
        memoryBuyer=index<4?"":memoryBuyers[index-4];  // ↳ Die vier bisherigen Haushalte behalten ihre Auswahlplätze.
        if(index<4)relative=index+2;  // ↳ Ein Betrieb darf kein Gespräch im Namen des Haushalts beginnen.
        forgetPrompt=false;historyPage=0;ForgetAmends();amendsText="";contractQuery="";  // ↳ Keine Suchbegriffe zwischen Beteiligten übernehmen.
    }  // ↳ Die Auswahl ist keine Änderung der Hofdaten.
    internal IReadOnlyList<ContractMemory> VisibleContracts {get;private set;}=[];  // ↳ Nur Treffer der aktuell dargestellten Seite für die Bedienprobe.
    void BusinessPage(string buyer){  // ↳ Die Auskunft betrifft ausschließlich abgewickelte Termine dieses Betriebs.
        var farm=V;var all=V.RecallContracts(buyer);  // ↳ Ein alter Knopf darf nicht auf einen neuen Hof zugreifen.
        SearchField("memory.search",158,423,385,contractQuery,q=>{contractQuery=q;historyPage=0;forgetPrompt=false;},"Ware, Fehlmenge oder Bonus");  // ↳ Die Suche bleibt im lokalen Fenster.
        Hint("Je Ware und Ausgang siehst du den letzten Termin und wie oft er vorkam. Beträge gelten nur für diesen Termin.",158,503,382,Ink,17,24);  // ↳ Keine Summe über verschiedene Abholungen vortäuschen.
        Hint("Suche etwa „bezahlt ohne Strafe“ oder „Tag 4“. Vergessen löscht alle Erinnerungen des Betriebs. Verträge und Belege bleiben.",158,617,382,Fade,16,22);  // ↳ Auch einen gezielten Ausschluss und ein Datum veranschaulichen.
        bool remembers=V.FirmRemembers(buyer);  // ↳ Ärger und Dank des Betriebs löscht derselbe Knopf (BP-083.05).
        if(all.Count>0||remembers)RiskButton(158,742,381,51,forgetPrompt?"Betrieb endgültig vergessen":"Betrieb vergessen",()=>{  // ↳ Vor der Löschung einen zweiten Klick verlangen.
            if(V!=farm||memoryBuyer!=buyer||!mindOpen||mindTab!=2||!all.SequenceEqual(V.RecallContracts(buyer))||remembers!=V.FirmRemembers(buyer)){forgetPrompt=false;return;}  // ↳ Änderungen der Abholungen, der Erinnerungen oder der Freigabe erfordern eine neue Wahl.
            if(!forgetPrompt){forgetPrompt=true;return;}  // ↳ Den ersten Klick niemals als Bestätigung werten.
            if(App.Act(V.ForgetContracts(buyer))){forgetPrompt=false;historyPage=0;contractQuery="";}  // ↳ Nur diese Firma entfernen.
        },forgetPrompt,advice:remembers?"Alle Abholerinnerungen dieses Betriebs vergessen, auch ausgeblendete Treffer, dazu Ärger und Dank aus früheren Lieferungen. Eine Vertragssperre endet.":  // ↳ Nennt die Erinnerungen mit.
            "Alle Abholerinnerungen dieses Betriebs vergessen, auch ausgeblendete Treffer.");  // ↳ Die Auswahl ändert keine Zahlungen.
        Box(590,270,846,529,Pine,17);  // ↳ Dieselbe Fläche wie für die Haushaltsgespräche.
        var matches=contractQuery==""?all:V.RecallContracts(buyer,contractQuery);  // ↳ Die Suche ist auf den angezeigten Betrieb begrenzt.
        const int size=4;int pages=Math.Max(1,(matches.Count+size-1)/size);historyPage=Math.Clamp(historyPage,0,pages-1);  // ↳ Auch nach Vergessen auf einer gültigen Seite bleiben.
        T("Lieferverträge",620,317,472,24,Milk,false,true);  // ↳ Deutlich von privaten Gesprächen unterscheiden.
        T($"Seite {historyPage+1} von {pages}",1116,318,290,17,Ochre,false,false,true);  // ↳ Den Umfang des Suchergebnisses zeigen.
        VisibleContracts=matches.Skip(historyPage*size).Take(size).ToArray();  // ↳ Vier Abholungen mit Mengen und Geldbeträgen.
        if(matches.Count==0)T(all.Count==0?"Noch keine gemerkte Abholung.":"Keine passende Abholung.",620,395,776,19,Sub);  // ↳ Zwischen leerem Gedächtnis und leerer Suche unterscheiden.
        int y=365;  // ↳ Die Beträge und das Ergebnis stehen in getrennten Zeilen.
        foreach(var entry in VisibleContracts){  // ↳ Ausnahmslos tatsächlich abgeschlossene Termine.
            T($"Tag {entry.Day} · {Product(entry.K)} · ab {Valley.Content.Quality[entry.Grade]}",620,y,445,18,Milk);  // ↳ Die vertragliche Mindestgüte ist keine Messung der gelieferten Güte.
            T($"{entry.Result} · {entry.Times}×",1072,y,334,17,Ochre,false,false,true);  // ↳ Die Zahl der gleichartigen Abholungen zeigen.
            T($"Vertrag von Tag {entry.Signed} · {entry.Units} von {entry.Required} Stück abgeholt",620,y+26,786,16,Sub);  // ↳ Den Anlass samt vereinbarter Stückzahl festhalten.
            T($"Bezahlt {Euro.Show(entry.Paid)} · Strafe {Euro.Show(entry.Fee)} · Bonus {Euro.Show(entry.Bonus)}",620,y+51,786,16,Milk);  // ↳ Die drei Beträge getrennt ausweisen.
            y+=89;  // ↳ Auch bei vergrößerter Schrift bleibt die letzte Zeile oberhalb der Navigation.
        }  // ↳ Keine Buchung aus der Rückschau.
        if(pages>1)Button(623,731,775,44,"Weitere Abholungen",()=>historyPage=(historyPage+1)%pages,dark:true);  // ↳ Nach der letzten Seite wieder zur ersten springen.
    }  // ↳ Ende der Abholansicht.
    internal IReadOnlyList<Exchange> VisibleTalks {get;private set;}=[];  // ↳ Nur die aktuell sichtbaren Gesprächstreffer zur Bedienprüfung offenlegen.
    void MemoryWindow(){  // ↳ Definiert die Aktion MemoryWindow
        VisibleContracts=[];VisibleTalks=[];  // ↳ Bei Wechsel oder Entzug keine früheren Treffer ausweisen.
        T("Haushalt oder Betrieb",158,294,420,24,Ink,false,true);  // ↳ Auch der Zugang zu Verträgen ist direkt sichtbar.
        var options=S.People.Skip(2).Take(4).Select(x=>x.Name).Concat(memoryBuyers.Select(k=>"Betrieb · "+Valley.Occupation(V.Courier(new(){Buyer=k}).Id))).ToArray();  // ↳ Auftraggebende Betriebe von einzelnen Haushalten trennen.
        Choice("memory.actor",158,349,385,options,memoryBuyer==""?relative-2:4+Array.IndexOf(memoryBuyers,memoryBuyer),SelectMemory,"Haushalte erinnern Gespräche, Betriebe die Abholungen ihrer Lieferverträge.");  // ↳ Die ersten vier Optionen bleiben unverändert erreichbar.
        if(!V.Policy("memory").CanRead){Hint("Unter Bereiche → Bloom Memory einschalten. Vorhandene Erinnerungen bleiben erhalten.",160,437,384,Ink);return;}  // ↳ Führt den Zweig aus, wenn !V.Policy("memory").CanRead
        if(memoryBuyer!=""){BusinessPage(memoryBuyer);return;}  // ↳ Das Leserecht gilt für Personen und Betriebe gleichermaßen.
        var m=V.Experience(relative);  // ↳ Initialisiert m mit V.Experience(relative)
        T($"{m?.Sales??0} Übergaben   ·   {m?.Refusals??0} Absagen",158,443,402,19,Ink);  // ↳ Ruft T auf
        T($"{m?.Interrupted??0} abgebrochene Wege",158,486,402,19,Ink);  // ↳ Ruft T auf
        T(Euro.Show(m?.Paid??0)+" bezahlt",158,540,402,25,Green,false,true);  // ↳ Ruft T auf
        var bond=V.BondWith(relative);  // ↳ Initialisiert bond mit V.BondWith(relative)
        bool asking=amendsJob!=null&&amendsActor==relative;  // ↳ Initialisiert asking mit amendsJob!=null&&amendsActor==relative
        if(bond!=null)T("Vertrauen   ·   "+bond.Mood,158,588,402,19,bond.Confidence>0?Green:bond.Strained?Rust:Ink,false,true);  // ↳ Ruft T auf, falls bond!=null
        Hint(asking?"Der Haushalt überlegt …":amendsText!=""&&amendsActor==relative?amendsText:  // ↳ Ruft Hint auf
            bond is {Promise:true}?"Der Haushalt wartet auf eine verlässliche Lieferung. Die nächste Übergabe zählt doppelt.":  // ↳ Ergänzt die Argumente von Hint
            bond is {Strained:true}?"Nach Abbrüchen, Absagen oder Ärger kannst du um eine Aussprache bitten. Der Haushalt entscheidet selbst.":  // ↳ Auch eine verärgerte Erinnerung belastet das Verhältnis (BP-083.05).
            "Suche etwa „Äpfel ohne Zahlung“. Je Ware und Ergebnis bleibt der letzte Beleg auffindbar.",158,624,382,Fade,16,22);  // ↳ Den Unterschied zum kurzen Verlauf erklären.
        if(asking)Button(158,690,381,44,"Nicht länger warten",SettleAmends,advice:"Der Haushalt antwortet sofort nach den festen Regeln.");  // ↳ Bietet „Nicht länger warten“ als Aktion an, falls asking
        else if(bond is {Strained:true} or {Promise:true}){  // ↳ Sonst gilt die Bedingung bond is {Strained:true} or {Promise:true}
            var social=V.Policy("relations");  // ↳ Initialisiert social mit V.Policy("relations")
            Button(158,690,381,44,"Um Aussprache bitten",()=>AskAmends(relative),  // ↳ Bietet „Um Aussprache bitten“ als Aktion an
                blocked:!social.CanOrder?"Unter Bereiche → Bloom Social die Auftragsfreigabe und den Modus Klassisch oder Entscheidung prüfen.":  // ↳ Auch die Freigabe kann eine Aussprache sperren.
                    bond.Promise?"Der Haushalt wartet auf die zugesagte verlässliche Lieferung.":  // ↳ Ergänzt die Argumente von Button
                    bond.Talked==F.Day?"Heute habt ihr bereits gesprochen. Morgen ist ein neues Gespräch möglich.":null,  // ↳ Verknüpft die Teilausdrücke mit ==
                advice:"Ein Gespräch je Tag. Es kostet nichts und bucht nichts. Der Ausgang wird in der Erinnerung dieses Haushalts vermerkt.");  // ↳ Übergibt "Ein Gespräch je Tag. Es kostet nichts und…
        }  // ↳ Ende von Bedingung bond is {Strained:true} or…
        bool remembers=V.Remembers(relative);  // ↳ Erinnerungen an Geschäfte mit dem Hof löscht derselbe Knopf (BP-083.05).
        if(m!=null||remembers)RiskButton(158,742,381,51,forgetPrompt?"Endgültig vergessen":"Gespräche vergessen",()=>{  // ↳ Mit Gesprächen oder Erinnerungen des Haushalts.
            if(!forgetPrompt){forgetPrompt=true;return;}  // ↳ Führt den Zweig aus, wenn !forgetPrompt
            if(App.Act(V.ForgetTalks(relative))){forgetPrompt=false;historyPage=0;contractQuery="";}  // ↳ Auch die Suchzeile beim Vergessen leeren.
        },forgetPrompt,advice:remembers?"Löscht auch die Erfahrungsbilanz, das Wohlwollen und die Erinnerungen dieses Haushalts an Geschäfte mit dem Hof. Buchungen und laufende Wege bleiben bestehen.":  // ↳ Nennt die Erinnerungen mit.
            "Löscht auch die Erfahrungsbilanz und das Wohlwollen dieses Haushalts. Buchungen und laufende Wege bleiben bestehen.");  // ↳ Ende von anonyme Funktion
        Box(590,270,846,529,Pine,17);  // ↳ Ruft Box auf
        T("Vereinbarungen",620,317,303,24,Milk,false,true);  // ↳ Raum für die private Belegsuche lassen.
        SearchField("memory.talks",936,285,468,contractQuery,q=>{contractQuery=q;historyPage=0;forgetPrompt=false;},"Was wurde bezahlt?");  // ↳ Bei neuer Suche zur ersten Seite zurückkehren.
        bool reserved=S.Intelligence?.Pending?.Actor==relative;  // ↳ Zusagen sind keine abgeschlossenen Belege.
        if(reserved)T($"Unterwegs   ·   {Euro.Show(S.Intelligence!.Pending!.Total)}",620,362,776,17,Ochre);  // ↳ Für laufende Wege eine eigene Zeile lassen.
        if(m==null){T("Noch kein abgeschlossenes Gespräch.",620,405,758,19,Sub);return;}  // ↳ Führt den Zweig aus, wenn m==null
        var receipts=V.RecallTalks(relative,contractQuery);  // ↳ Die Suche bleibt auf diesen Haushalt beschränkt.
        bool compare=receipts.Any(e=>e.PaidDifference!=null);  // ↳ Bei einem Verkauf mit Vergleich eine dritte Zeile freihalten.
        int size=compare?(reserved?3:4):reserved?5:6,pages=Math.Max(1,(receipts.Count+size-1)/size);  // ↳ Auch neben laufenden Wegen bleiben alle Belege erreichbar.
        historyPage=Math.Clamp(historyPage,0,pages-1);  // ↳ Nach einer neuen Auswahl nur erreichbare Seiten anzeigen.
        VisibleTalks=receipts.Skip(historyPage*size).Take(size).ToArray();  // ↳ Liste und dargestellte Treffer verwenden dieselben Daten.
        if(receipts.Count==0)T("Kein passendes Gespräch.",620,405,758,19,Sub);  // ↳ Keine alten Ergebnisse unter einer leeren Suche anzeigen.
        int y=reserved?409:358;  // ↳ Den ersten Treffer bei einem laufenden Transport nach unten rücken.
        foreach(var e in VisibleTalks){  // ↳ Angezeigte Beträge nur aus den passenden Belegen berechnen.
            var receipt=MemoryReceipt(e);  // ↳ Nutzt den Gesprächsbeleg dieses Haushalts.
            T($"Tag {e.Day}   ·   {e.Count} × {Product(e.Item)}   ·   {Valley.Content.Quality[e.Grade]}",620,y,411,17,Milk);  // ↳ Macht Warengüte und Menge vergleichbar.
            T(receipt.Result,1036,y,370,16,e.Outcome==ConversationEnd.Delivered?Ochre:Milk,false,false,true);  // ↳ Hält Ablehnung und Abbruch vom Umsatz getrennt.
            T(receipt.Price,620,y+25,786,16,Sub);  // ↳ Unveränderte Stückbeträge und Gesamtpreis.
            if(e.PaidDifference!=null)T(PaidComparison(e),620,y+50,786,16,Ochre);  // ↳ Nur echte Zahlungen erhalten einen Vergleich.
            y+=compare?88:62;  // ↳ Den gesamten Text vor dem nächsten Eintrag sichtbar halten.
        }  // ↳ Ende der Gesprächsliste.
        if(pages>1)Button(623,731,775,44,historyPage+1<pages?"Ältere Gespräche":"Neuere Gespräche",()=>historyPage=(historyPage+1)%pages,dark:true);  // ↳ Auch umfangreichere Trefferlisten vollständig durchblättern.
    }  // ↳ Ende von MemoryWindow
}  // ↳ Ende von Hud
