using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    MindService? probeService;
    MachineLoad? probeLoad;
    internal void UseProbe(ILocalInference service,bool exhausted=false){
        if(!App.Testing)throw new InvalidOperationException();
        device=new(true,Seconds:5);
        probeService=new(service);
        probeLoad=exhausted?new MachineLoad(0,0):null;
    }
    internal Vector2 ButtonCentre(string name)=>hits.Last(x=>x.label==name).rect.GetCenter();
    internal bool WaitingForOpinion=>opinionJob!=null;
    internal string Response=>opinionText;
    internal string ProposedCare=>careFocus;
}

public partial class Main
{
    // A controlled local answer, deliberately released *after* input frames.
    // No HTTP request, model file, credentials, pixels or audio are involved.
    sealed class AnswerProbe(int mainThread):ILocalInference
    {
        public readonly TaskCompletionSource<string> Answer=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public volatile bool Started;
        public volatile bool Stopped;
        public async Task<string> Complete(ModelQuery q,CancellationToken cancel){
            if(System.Environment.CurrentManagedThreadId==mainThread)throw new InvalidOperationException("Renderthread");
            Started=true;
            try{return await Answer.Task.WaitAsync(cancel).ConfigureAwait(false);}
            finally{Stopped=true;}
        }
        public void Choose(string key)=>Answer.TrySetResult("{\"choice\":\""+key+"\",\"tone\":\"careful\"}");
    }

    IEnumerable<int> ResponseChecks(){
        Must(Testing&&profiling&&DisplayServer.GetName()!="headless","Aktive Grafik erforderlich");
        LoadWorld(Example());
        V.ConfigureMind("botany",new(Assistance.Analysis,Permission:Authority.Propose));
        World.MorningView(V);
        for(int i=0;i<8;i++)yield return 0;
        var ledger=ValleyStore.Encode(V);
        var samples=new List<double>();
        var handlers=new List<double>();
        int frames=0;
        ulong begin=0;
        void Drawn(){
            frames++;
            if(begin==0)return;
            samples.Add((Time.GetTicksUsec()-begin)*.001);begin=0;
        }
        void Press(string label){
            phase=label;
            Must(Ui.HasAction(label)&&begin==0,"Eingabe nicht bereit");
            var point=Ui.ButtonCentre(label);
            QaInput=true;
            try{
                begin=Time.GetTicksUsec();
                foreach(bool down in new[]{true,false}){
                    using var click=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=down};
                    GetViewport().PushInput(click,true);
                }
                handlers.Add((Time.GetTicksUsec()-begin)*.001);
            }finally{QaInput=false;}
        }
        AnswerProbe Ask(){
            var service=new AnswerProbe(System.Environment.CurrentManagedThreadId);
            Ui.UseProbe(service);
            Press("Lokalen Rat fragen");
            return service;
        }
        RenderingServer.FramePostDraw+=Drawn;
        try{
            Press("Feuchte am Beet");yield return 0;
            Must(Panel=="nature"&&Ui.HasAction("Gießen bestätigen")&&Frozen,"Beetrat in der Eingabeschleife");
            var blocked=new AnswerProbe(System.Environment.CurrentManagedThreadId);
            Ui.UseProbe(blocked,true);
            Hit("Lokalen Rat fragen");yield return 0;
            Must(!blocked.Started&&!Ui.WaitingForOpinion&&Ui.Response.Contains("Rechenbudget")&&
                Ui.HasAction("Gießen bestätigen")&&!V.Busy,"Manuelle Wahl ohne Speicherreserve");
            GD.Print("OK RESERVE · Kein Modellaufruf ohne freien Speicher, Gießen bleibt manuell verfügbar");
            var late=Ask();yield return 0;
            for(int i=0;i<45&&!late.Started;i++)yield return 0;
            Must(late.Started&&Ui.WaitingForOpinion&&Ui.HasAction("Gießen bestätigen"),"Manueller Weg während der Anfrage · "+Ui.Response);
            Press("Wasser");yield return 0;
            late.Choose("history");
            for(int i=0;i<3;i++)yield return 0;
            Must(!Ui.WaitingForOpinion&&Ui.ProposedCare==""&&Ui.HasAction("Gießen bestätigen"),"Überholte Antwort");
            var bad=Ask();yield return 0;
            bad.Choose("kaufen");
            for(int i=0;i<80&&Ui.WaitingForOpinion;i++)yield return 0;
            Must(bad.Started&&Ui.Response.Contains("unzulässig")&&Ui.HasAction("Gießen bestätigen"),"Fremde Aktion abweisen");
            Press("Blätter");yield return 0;
            var good=Ask();yield return 0;good.Choose("site");
            for(int i=0;i<80&&Ui.WaitingForOpinion;i++)yield return 0;
            Must(good.Started&&Ui.ProposedCare=="site"&&Ui.HasAction("Gießen bestätigen"),"Geprüfte Auswahl ohne Aktion");
            Press("Zuletzt");yield return 0;
            var silent=Ask();yield return 0;
            int first=frames;
            while(Ui.WaitingForOpinion){
                Must(Ui.HasAction("Gießen bestätigen")&&!V.Busy,"Bedienung bei ausbleibender Antwort");
                yield return 0;
            }
            int rendered=frames-first;
            Must(silent.Started&&Ui.Response.Contains("Zeitlimit")&&rendered>1,"Zeitlimit während der Darstellung");
            Press("bed.dose.minus");yield return 0;
            Must(Ui.Widget<LineEdit>("bed.dose.number").Text=="3,4","Manuelle Dosis nach Zeitlimit");
            Press("Beetrat schließen");yield return 0;
            Must(Panel==""&&silent.Stopped&&!V.Busy&&ledger.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne Buchung");
            GD.Print($"OK BEDIENUNG · {rendered} dargestellte Bilder während der Zeitgrenze, lokale Prüfantwort, Abbruch, ungültige und verspätete Auswahl");
        }finally{RenderingServer.FramePostDraw-=Drawn;}
        Must(samples.Count==handlers.Count&&samples.Count>=10&&samples.All(double.IsFinite),"Messpunkte bis Zeichenschluss");
        samples.Sort();handlers.Sort();
        GD.Print($"OK EINGABE · {samples.Count} synthetische Klicks, Median bis Rückkehr {handlers[handlers.Count/2]:0.00} ms, bis FramePostDraw {samples[samples.Count/2]:0.00} ms, Maximum {samples[^1]:0.00} ms");
    }
}
