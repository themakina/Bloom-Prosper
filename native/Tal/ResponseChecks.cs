using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    MindService? probeService;  // ↳ Legt probeService vom Typ MindService? an
    MachineLoad? probeLoad;  // ↳ Legt probeLoad vom Typ MachineLoad? an
    internal void UseProbe(ILocalInference service,bool exhausted=false){  // ↳ Definiert die Aktion UseProbe
        if(!App.Testing)throw new InvalidOperationException();  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !App.Testing
        device=new(true,Seconds:5);  // ↳ Setzt device auf eine neue Instanz mit (true,Seconds:5)
        probeService=new(service);  // ↳ Setzt probeService auf eine neue Instanz mit (service)
        probeLoad=exhausted?new MachineLoad(0,0):null;  // ↳ Setzt probeLoad auf je nach exhausted entweder new MachineLoad(0… oder null
    }  // ↳ Ende von UseProbe
    internal Vector2 ButtonCentre(string name)=>hits.Last(x=>x.label==name).rect.GetCenter();  // ↳ ButtonCentre liefert hits.Last(x=>x.label==name).rect.GetCenter…
    internal bool WaitingForOpinion=>opinionJob!=null;  // ↳ WaitingForOpinion liefert opinionJob!=null
    internal string Response=>opinionText;  // ↳ Response liefert opinionText
    internal string ProposedCare=>careFocus;  // ↳ ProposedCare liefert careFocus
}  // ↳ Ende von Hud

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // A controlled local answer, deliberately released *after* input frames.
    // No HTTP request, model file, credentials, pixels or audio are involved.
    sealed class AnswerProbe(int mainThread):ILocalInference  // ↳ Definiert die Klasse AnswerProbe mit ILocalInference
    {  // ↳ Beginn von AnswerProbe
        public readonly TaskCompletionSource<string> Answer=new(TaskCreationOptions.RunContinuationsAsynchronously);  // ↳ Initialisiert Answer mit eine neue Instanz mit (TaskCreationOptions.RunContinuationsAsync…
        public volatile bool Started;  // ↳ Legt Started vom Typ bool an
        public volatile bool Stopped;  // ↳ Legt Stopped vom Typ bool an
        public async Task<string> Complete(ModelQuery q,CancellationToken cancel){  // ↳ Definiert Complete mit Rückgabetyp Task<string>
            if(System.Environment.CurrentManagedThreadId==mainThread)throw new InvalidOperationException("Renderthread");  // ↳ Bricht mit new InvalidOperationException… ab, falls System.Environment.CurrentManagedThreadI…
            Started=true;  // ↳ Setzt Started auf true
            try{return await Answer.Task.WaitAsync(cancel).ConfigureAwait(false);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            finally{Stopped=true;}  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
        }  // ↳ Ende von Complete
        public void Choose(string key)=>Answer.TrySetResult("{\"choice\":\""+key+"\",\"tone\":\"careful\"}");  // ↳ Choose liefert Answer.TrySetResult("{\"choice\":\""+key…
    }  // ↳ Ende von AnswerProbe

    IEnumerable<int> ResponseChecks(){  // ↳ Definiert ResponseChecks mit Rückgabetyp IEnumerable<int>
        Must(Testing&&profiling&&DisplayServer.GetName()!="headless","Aktive Grafik erforderlich");  // ↳ Prüft „Aktive Grafik erforderlich“
        LoadWorld(Example());  // ↳ Ruft LoadWorld mit Example() auf
        Must(V.ConfigureMind("botany",new(Assistance.Analysis,Permission:Authority.Propose)).Ok,"Analyse für die Eingabeprobe freigegeben");  // ↳ Aktiviert die Beratung ausdrücklich vor dem ersten Klick.
        Ui.UseProbe(new AnswerProbe(System.Environment.CurrentManagedThreadId),new MachineLoad(.1,4096,512,.1));  // ↳ Öffnet den Beratungsweg nur mit einem verfügbaren lokalen Prüfmodell.
        World.MorningView(V);  // ↳ Ruft World.MorningView mit V auf
        for(int i=0;i<8;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<8
        var ledger=ValleyStore.Encode(V);  // ↳ Initialisiert ledger mit ValleyStore.Encode(V)
        var samples=new List<double>();  // ↳ Initialisiert samples mit ein neues Objekt vom Typ List<double>
        var handlers=new List<double>();  // ↳ Initialisiert handlers mit ein neues Objekt vom Typ List<double>
        int frames=0;  // ↳ Initialisiert frames mit 0
        ulong begin=0;  // ↳ Initialisiert begin mit 0
        void Drawn(){  // ↳ Definiert die lokale Funktion Drawn
            frames++;  // ↳ Erhöht frames um eins
            if(begin==0)return;  // ↳ Beendet den Aufruf, falls begin==0
            samples.Add((Time.GetTicksUsec()-begin)*.001);begin=0;  // ↳ Ergänzt (Time.GetTicksUsec()-begin)*.001 in samples
        }  // ↳ Ende von Drawn
        void Press(string label){  // ↳ Definiert die lokale Funktion Press
            phase=label;  // ↳ Setzt phase auf label
            Must(Ui.HasAction(label)&&begin==0,"Eingabe nicht bereit");  // ↳ Prüft „Eingabe nicht bereit“
            var point=Ui.ButtonCentre(label);  // ↳ Initialisiert point mit Ui.ButtonCentre(label)
            QaInput=true;  // ↳ Setzt QaInput auf true
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                begin=Time.GetTicksUsec();  // ↳ Setzt begin auf Time.GetTicksUsec()
                foreach(bool down in new[]{true,false}){  // ↳ Verarbeitet jedes down aus new[]{true,false}
                    using var click=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=down};  // ↳ Initialisiert click mit ein neues Objekt vom Typ InputEventMouseButton
                    GetViewport().PushInput(click,true);  // ↳ Ruft GetViewport().PushInput auf
                }  // ↳ Ende von Schleife über new[]{true,false}
                handlers.Add((Time.GetTicksUsec()-begin)*.001);  // ↳ Ergänzt (Time.GetTicksUsec()-begin)*.001 in handlers
            }finally{QaInput=false;}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Press
        AnswerProbe Ask(){  // ↳ Definiert die lokale Funktion Ask
            var service=new AnswerProbe(System.Environment.CurrentManagedThreadId);  // ↳ Initialisiert service mit ein neues Objekt vom Typ AnswerProbe
            Ui.UseProbe(service,new MachineLoad(.1,4096,512,.1));  // ↳ Hält die Last der erlaubten Prüfanfragen unabhängig vom Testrechner konstant.
            Press("Lokalen Rat fragen");  // ↳ Ruft Press mit "Lokalen Rat fragen" auf
            return service;  // ↳ Liefert service
        }  // ↳ Ende von Ask
        RenderingServer.FramePostDraw+=Drawn;  // ↳ Ergänzt RenderingServer.FramePostDraw um Drawn
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            Press("Feuchte am Beet");yield return 0;  // ↳ Ruft Press mit "Feuchte am Beet" auf
            Must(Panel=="nature"&&Ui.HasAction("Gießen bestätigen")&&Frozen,"Beetrat in der Eingabeschleife");  // ↳ Prüft „Beetrat in der Eingabeschleife“
            var blocked=new AnswerProbe(System.Environment.CurrentManagedThreadId);  // ↳ Initialisiert blocked mit ein neues Objekt vom Typ AnswerProbe
            Ui.UseProbe(blocked,true);  // ↳ Ruft Ui.UseProbe auf
            Hit("Lokalen Rat fragen");yield return 0;  // ↳ Löst „Lokalen Rat fragen“ im Test aus
            Must(!blocked.Started&&!Ui.WaitingForOpinion&&Ui.Response=="Arbeitsspeicher knapp · 0 MiB frei, Reserve 512 MiB · klassische Auswertung"&&  // ↳ Prüft Sperrgrund, verfügbare Menge, Reserve und Rückfall.
                Ui.HasAction("Gießen bestätigen")&&!V.Busy,"Manuelle Wahl ohne Speicherreserve · "+Ui.Response);  // ↳ Gießen bleibt möglich, die Sperre löst keine Arbeit aus.
            GD.Print("OK RESERVE · Kein Modellaufruf ohne freien Speicher, Gießen bleibt manuell verfügbar");  // ↳ Gibt "OK RESERVE · Kein Modellaufruf… aus
            var late=Ask();yield return 0;  // ↳ Initialisiert late mit Ask()
            for(int i=0;i<45&&!late.Started;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<45&&!late.Started
            Must(late.Started&&Ui.WaitingForOpinion&&Ui.HasAction("Gießen bestätigen"),"Manueller Weg während der Anfrage · "+Ui.Response);  // ↳ Prüft late.Started&&Ui…
            Press("Wasser");yield return 0;  // ↳ Ruft Press mit "Wasser" auf
            late.Choose("history");  // ↳ Ruft late.Choose mit "history" auf
            for(int i=0;i<3;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<3
            Must(!Ui.WaitingForOpinion&&Ui.ProposedCare==""&&Ui.HasAction("Gießen bestätigen"),"Überholte Antwort");  // ↳ Prüft „Überholte Antwort“
            var bad=Ask();yield return 0;  // ↳ Initialisiert bad mit Ask()
            bad.Choose("kaufen");  // ↳ Ruft bad.Choose mit "kaufen" auf
            for(int i=0;i<80&&Ui.WaitingForOpinion;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<80&&Ui.WaitingForOpinion
            Must(bad.Started&&Ui.Response.Contains("unzulässig")&&Ui.HasAction("Gießen bestätigen"),"Fremde Aktion abweisen");  // ↳ Prüft „Fremde Aktion abweisen“
            Press("Blätter");yield return 0;  // ↳ Ruft Press mit "Blätter" auf
            if(!Ui.HasAction("Lokalen Rat fragen"))yield return 0;  // ↳ Lässt die Belegtanzeige aus dem letzten Bild auslaufen, bevor der nächste Klick die Freigabe prüft.
            var good=Ask();yield return 0;good.Choose("site");  // ↳ Initialisiert good mit Ask()
            for(int i=0;i<80&&Ui.WaitingForOpinion;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<80&&Ui.WaitingForOpinion
            Must(good.Started&&Ui.ProposedCare=="site"&&Ui.HasAction("Gießen bestätigen"),"Geprüfte Auswahl ohne Aktion");  // ↳ Prüft „Geprüfte Auswahl ohne Aktion“
            Press("Zuletzt");yield return 0;  // ↳ Ruft Press mit "Zuletzt" auf
            if(!Ui.HasAction("Lokalen Rat fragen"))yield return 0;  // ↳ Wartet auch nach der gültigen Antwort höchstens ein zusätzliches Bild auf die Freigabe.
            var silent=Ask();yield return 0;  // ↳ Initialisiert silent mit Ask()
            int first=frames;  // ↳ Initialisiert first mit frames
            while(Ui.WaitingForOpinion){  // ↳ Wiederholt den Block, solange Ui.WaitingForOpinion
                Must(Ui.HasAction("Gießen bestätigen")&&!V.Busy,"Bedienung bei ausbleibender Antwort");  // ↳ Prüft „Bedienung bei ausbleibender Antwort“
                yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            }  // ↳ Ende von while-Schleife
            int rendered=frames-first;  // ↳ Initialisiert rendered mit frames-first
            Must(silent.Started&&Ui.Response.Contains("Zeitlimit")&&rendered>1,"Zeitlimit während der Darstellung");  // ↳ Prüft „Zeitlimit während der Darstellung“
            Press("bed.dose.minus");yield return 0;  // ↳ Ruft Press mit "bed.dose.minus" auf
            Must(Ui.Widget<LineEdit>("bed.dose.number").Text=="3,4","Manuelle Dosis nach Zeitlimit");  // ↳ Prüft „Manuelle Dosis nach Zeitlimit“
            Press("Beetrat schließen");yield return 0;  // ↳ Ruft Press mit "Beetrat schließen" auf
            Must(Panel==""&&silent.Stopped&&!V.Busy&&ledger.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne Buchung");  // ↳ Prüft „Abbruch ohne Buchung“
            GD.Print($"OK BEDIENUNG · {rendered} dargestellte Bilder während der Zeitgrenze, lokale Prüfantwort, Abbruch, ungültige und verspätete Auswahl");  // ↳ Gibt $"OK BEDIENUNG · {rendered}… aus
        }finally{RenderingServer.FramePostDraw-=Drawn;Ui.EndProbe();}  // ↳ Trennt Messung und Prüfmodell auch bei einem Abbruch.
        Must(samples.Count==handlers.Count&&samples.Count>=10&&samples.All(double.IsFinite),"Messpunkte bis Zeichenschluss");  // ↳ Prüft „Messpunkte bis Zeichenschluss“
        samples.Sort();handlers.Sort();  // ↳ Ruft samples.Sort auf
        GD.Print($"OK EINGABE · {samples.Count} synthetische Klicks, Median bis Rückkehr {Measures.MedianOfSorted(handlers):0.00} ms, bis FramePostDraw {Measures.MedianOfSorted(samples):0.00} ms, Maximum {samples[^1]:0.00} ms");  // ↳ Berechnet beide Mediane aus den jeweils sortierten Zeiten bis Rückkehr und bis Zeichenschluss.
    }  // ↳ Ende von ResponseChecks
}  // ↳ Ende von Main
