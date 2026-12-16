using Tal;
using static IntelligenceTests;
using System.Diagnostics;
using System.Text.Json;
internal static class ReasoningTests
{
    internal sealed class Echo:ILocalInference
    {
        internal string Last="";
        internal int Runs,Active,Peak;
        internal int Pause=20;
        internal bool Wrong;
        internal TaskCompletionSource? Hold;
        public async Task<string> Complete(ModelQuery q,CancellationToken token){
            int parallel=Interlocked.Increment(ref Active);
            Peak=Math.Max(Peak,parallel);
            Interlocked.Increment(ref Runs);Last=q.Context;
            try{
                if(Hold!=null)await Hold.Task.WaitAsync(token);
                await Task.Delay(Pause,token);
                return Wrong?"{\"choice\":\"other\",\"tone\":\"direct\",\"money\":10000}":
                    JsonSerializer.Serialize(new {choice=q.Ids.Last(),tone="warm"});
            }finally{Interlocked.Decrement(ref Active);}
        }
    }
    static readonly MachineLoad Free=new(.11,4096,512,.1);
    public static async Task External(string model,int port){
        var (v,a)=Context();v.ConfigureMind("market",new(Assistance.Decision,Tier:ModelTier.Detailed));
        var ep=new ModelEndpoint(true,port,model,Seconds:60);
        var t=v.Brain.Prepare(a)!;
        var timer=Stopwatch.StartNew();
        var answer=await v.Brain.AskLocal(t,ep,Free);
        double elapsed=timer.Elapsed.TotalSeconds;
        Require(answer.Kind==ReplyKind.Local&&v.Brain.ApplyAnswer(t,answer).Ok,"Antwort "+answer.Kind);
        var cash=v.F.Money;
        Require(v.Brain.Commit(t,t.Selected).Ok&&v.F.Money==cash,"Keine vorzeitige Zahlung");
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        for(int i=0;i<6000&&v.Busy;i++)v.Advance(.1);
        Require(v.Experience(a.Actor)?.Sales==1&&v.F.Money==cash+t.Pick!.Total&&v.Stock==2,"Realer Modellweg");
        Console.WriteLine($"OK LOKALES MODELL · {model} · {t.Selected} · {answer.Tone} · {elapsed:0.00} s · {t.Pick!.Total:0.00} EUR nach Wiederaufnahme und tatsächlicher Übergabe");
        await WorldMindTests.Model(ep);
    }
    public static async Task Run(){
        var (v,a)=Context();
        var client=new Echo();
        var service=new MindService(client);
        var ep=new ModelEndpoint(true);
        var first=v.Brain.Prepare(a)!;
        var reply=await v.Brain.AskLocal(first,ep,Free,service:service);
        Require(!reply.FromModel&&client.Runs==0,"kein Modell ohne Freigabe");
        v.ConfigureMind("market",new(Assistance.Decision));
        var t=v.Brain.Prepare(a)!;
        var job=v.Brain.AskLocal(t,ep,Free,service:service);
        Require(!job.IsCompleted&&!v.Busy,"asynchron");
        reply=await job;
        Require(reply.Kind==ReplyKind.Local&&v.Brain.ApplyAnswer(t,reply).Ok&&t.Selected==t.State.Options.Last().Id,"gültiger Modellvorschlag");
        Require(!v.Brain.ApplyAnswer(t,reply with{Choice="match"}).Ok,"Manipulation");
        Require(!client.Last.Contains("Wallet")&&!client.Last.Contains(v.S.People[3].Name)&&!client.Last.Contains("Journal")&&client.Last.Length<800,"Kontext");
        Require((await v.Brain.AskLocal(t,ep,Free,service:service)).Kind==ReplyKind.Cached&&client.Runs==1,"Cache");
        var other=ValleyStore.Decode(ValleyStore.Encode(v));var clone=other.Brain.Prepare(a)!;
        Require(!other.Brain.ApplyAnswer(clone,reply).Ok,"kein Kontextwechsel");
        client.Wrong=true;
        var bad=await other.Brain.AskLocal(clone,ep,Free,service:service);
        Require(bad.Kind==ReplyKind.Invalid&&client.Runs==2&&other.Brain.ApplyAnswer(clone,bad).Ok&&clone.Selected==clone.State.Native,"sicherer Rückfall");
        // A refused request names the limit of the device that held it back.
        async Task Held(ModelEndpoint device,MachineLoad load,string reason){
            var held=await v.Brain.AskLocal(t,device,load,service:service);
            Require(held.Kind==ReplyKind.Budget&&held.Status==reason+" · klassische Auswertung"&&load.Limit(device)==reason,"Grenze "+reason+" / "+held.Status);
        }
        await Held(ep,Free with{Cpu=.99},"Prozessor ausgelastet");
        await Held(ep with{Profile=InferenceProfile.Gpu},Free with{VideoMb=6000},"Grafikspeicher des Spiels über 4096 MiB");
        await Held(ep with{Profile=InferenceProfile.Hybrid},Free with{Graphics=.95},"Grafikkarte ausgelastet");
        await Held(ep,Free with{SpareMb=1},"Arbeitsspeicher knapp · 1 MiB frei, Reserve 512 MiB");
        Require(Free.Limit(ep)==""&&(Free with{VideoMb=6000,Graphics=.99}).Limit(ep)==""&&Free.Limit(ep with{Port=80})=="Geräteprofil ungültig","Freie Last und CPU-Profil ohne Grafikgrenze");
        client.Wrong=false;client.Pause=1300;
        Require((await other.Brain.AskLocal(clone,ep with{Seconds=1},Free,service:service)).Kind==ReplyKind.TimedOut,"Zeitlimit");
        client.Pause=8;client.Hold=new(TaskCreationOptions.RunContinuationsAsynchronously);
        var jobs=Enumerable.Range(0,32).Select(n=>other.Brain.AskLocal(clone,ep with{Port=8000+n},Free,service:service)).ToArray();
        client.Hold.SetResult();
        var answers=await Task.WhenAll(jobs);
        Require(answers.Any(r=>r.Kind==ReplyKind.Busy)&&client.Peak==1&&service.Waiting==0,"Parallelitätslimit");
        other.Advance(.1);
        Require(!other.Brain.ApplyAnswer(clone,answers[0]).Ok,"verspätete Antwort");
        Require(!MindService.TryDecode("{\"choice\":\"limit\",\"tone\":\"direct\",\"tone\":\"warm\"}",["limit"],out _,out _),"doppelter Schlüssel");
        Console.WriteLine("OK MODELLDIENST · isolierte Anfragen, erlaubte Auswahl, Cache, fehlerhafte Antwort, CPU/RAM/VRAM mit benannter Grenze, Zeitlimit, 32 Anfragen und ein aktiver Aufruf");
    }
}
