using Tal;  // ↳ Importiert Tal
using static IntelligenceTests;  // ↳ Importiert IntelligenceTests
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json
internal static class ReasoningTests  // ↳ Definiert die Klasse ReasoningTests
{  // ↳ Beginn von ReasoningTests
    internal sealed class Echo:ILocalInference  // ↳ Definiert die Klasse Echo mit ILocalInference
    {  // ↳ Beginn von Echo
        internal string Last="";  // ↳ Initialisiert Last mit ""
        internal int Runs,Active,Peak;  // ↳ Legt Runs, Active, Peak vom Typ int an
        internal int CleanupMs;  // ↳ Simuliert eine verzögerte Freigabe nach Abbruch.
        internal int Pause=20;  // ↳ Initialisiert Pause mit 20
        internal bool Wrong;  // ↳ Legt Wrong vom Typ bool an
        internal TaskCompletionSource? Hold;  // ↳ Legt Hold vom Typ TaskCompletionSource? an
        public async Task<string> Complete(ModelQuery q,CancellationToken token){  // ↳ Definiert Complete mit Rückgabetyp Task<string>
            int parallel=Interlocked.Increment(ref Active);  // ↳ Initialisiert parallel mit Interlocked.Increment(ref Active)
            Peak=Math.Max(Peak,parallel);  // ↳ Setzt Peak auf den größeren Wert aus (Peak,parallel)
            Interlocked.Increment(ref Runs);Last=q.Context;  // ↳ Ruft Interlocked.Increment mit Runs auf
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                if(Hold!=null)await Hold.Task.WaitAsync(token);  // ↳ Führt den Zweig aus, wenn Hold!=null
                await Task.Delay(Pause,token);  // ↳ Setzt Complete fort
                return Wrong?"{\"choice\":\"other\",\"tone\":\"direct\",\"money\":10000}":  // ↳ Liefert je nach Wrong entweder "{\"choice\":\"ot… oder JsonSerializer…
                    JsonSerializer.Serialize(new {choice=q.Ids.Last(),tone="warm"});  // ↳ Ruft JsonSerializer.Serialize auf
            }finally{  // ↳ Hält den Aufruf während der Aufräumzeit absichtlich aktiv.
                if(token.IsCancellationRequested&&CleanupMs>0)await Task.Delay(CleanupMs);  // ↳ Prüft die Abgrenzung zur nächsten Anfrage.
                Interlocked.Decrement(ref Active);  // ↳ Gibt den simulierten Dienstplatz frei.
            }  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Complete
    }  // ↳ Ende von Echo
    static readonly MachineLoad Free=new(.11,4096,512,.1);  // ↳ Initialisiert Free mit eine neue Instanz mit (.11,4096,512,.1)
    public static async Task External(string model,int port){  // ↳ Definiert External mit Rückgabetyp Task
        var (v,a)=Context();v.ConfigureMind("market",new(Assistance.Decision,Tier:ModelTier.Detailed));  // ↳ Setzt var (v,a) auf Context()
        var ep=new ModelEndpoint(true,port,model,Seconds:60);  // ↳ Initialisiert ep mit ein neues Objekt vom Typ ModelEndpoint
        var t=v.Brain.Prepare(a)!;  // ↳ Initialisiert t mit v.Brain.Prepare(a)!
        var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
        var answer=await v.Brain.AskLocal(t,ep,Free);  // ↳ Initialisiert answer mit await v.Brain.AskLocal(t,ep,Free)
        double elapsed=timer.Elapsed.TotalSeconds;  // ↳ Initialisiert elapsed mit timer.Elapsed.TotalSeconds
        Require(answer.Kind==ReplyKind.Local&&v.Brain.ApplyAnswer(t,answer).Ok,"Antwort "+answer.Kind);  // ↳ Prüft answer.Kind==ReplyKind.Local&&v…
        var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Require(v.Brain.Commit(t,t.Selected).Ok&&v.F.Money==cash,"Keine vorzeitige Zahlung");  // ↳ Prüft „Keine vorzeitige Zahlung“
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        for(int i=0;i<6000&&v.Busy;i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<6000&&v.Busy
        Require(v.Experience(a.Actor)?.Sales==1&&v.F.Money==cash+t.Pick!.Total&&v.Stock==2,"Realer Modellweg");  // ↳ Prüft „Realer Modellweg“
        Console.WriteLine($"OK LOKALES MODELL · {model} · {t.Selected} · {answer.Tone} · {elapsed:0.00} s · {t.Pick!.Total:0.00} EUR nach Wiederaufnahme und tatsächlicher Übergabe");  // ↳ Gibt $"OK LOKALES MODELL · {model} ·… aus
        await WorldMindTests.Model(ep);  // ↳ Setzt External fort
    }  // ↳ Ende von External
    public static async Task Run(){  // ↳ Definiert Run mit Rückgabetyp Task
        var (v,a)=Context();  // ↳ Setzt var (v,a) auf Context()
        var client=new Echo();  // ↳ Initialisiert client mit ein neues Objekt vom Typ Echo
        var service=new MindService(client);  // ↳ Initialisiert service mit ein neues Objekt vom Typ MindService
        var ep=new ModelEndpoint(true);  // ↳ Initialisiert ep mit ein neues Objekt vom Typ ModelEndpoint
        var first=v.Brain.Prepare(a)!;  // ↳ Initialisiert first mit v.Brain.Prepare(a)!
        var reply=await v.Brain.AskLocal(first,ep,Free,service:service);  // ↳ Initialisiert reply mit await v.Brain.AskLocal(first,ep,Free…
        Require(!reply.FromModel&&client.Runs==0,"kein Modell ohne Freigabe");  // ↳ Prüft „kein Modell ohne Freigabe“
        v.ConfigureMind("market",new(Assistance.Decision));  // ↳ Ruft v.ConfigureMind auf
        var t=v.Brain.Prepare(a)!;  // ↳ Initialisiert t mit v.Brain.Prepare(a)!
        var job=v.Brain.AskLocal(t,ep,Free,service:service);  // ↳ Initialisiert job mit v.Brain.AskLocal(t,ep,Free,service:service…
        Require(!job.IsCompleted&&!v.Busy,"asynchron");  // ↳ Prüft „asynchron“
        reply=await job;  // ↳ Setzt reply auf await job
        Require(reply.Kind==ReplyKind.Local&&v.Brain.ApplyAnswer(t,reply).Ok&&t.Selected==t.State.Options.Last().Id,"gültiger Modellvorschlag");  // ↳ Prüft „gültiger Modellvorschlag“
        Require(!v.Brain.ApplyAnswer(t,reply with{Choice="match"}).Ok,"Manipulation");  // ↳ Prüft „Manipulation“
        Require(!client.Last.Contains("Wallet")&&!client.Last.Contains(v.S.People[3].Name)&&!client.Last.Contains("Journal")&&client.Last.Length<800,"Kontext");  // ↳ Prüft „Kontext“
        Require((await v.Brain.AskLocal(t,ep,Free,service:service)).Kind==ReplyKind.Cached&&client.Runs==1,"Cache");  // ↳ Prüft „Cache“
        var other=ValleyStore.Decode(ValleyStore.Encode(v));var clone=other.Brain.Prepare(a)!;  // ↳ Initialisiert other mit ValleyStore.Decode(ValleyStore.Encode(v))
        Require(!other.Brain.ApplyAnswer(clone,reply).Ok,"kein Kontextwechsel");  // ↳ Prüft „kein Kontextwechsel“
        client.Wrong=true;  // ↳ Setzt client.Wrong auf true
        var bad=await other.Brain.AskLocal(clone,ep,Free,service:service);  // ↳ Initialisiert bad mit await other.Brain.AskLocal(clone,ep,Free…
        Require(bad.Kind==ReplyKind.Invalid&&client.Runs==2&&other.Brain.ApplyAnswer(clone,bad).Ok&&clone.Selected==clone.State.Native,"sicherer Rückfall");  // ↳ Prüft „sicherer Rückfall“
        // A refused request names the limit of the device that held it back.
        async Task Held(ModelEndpoint device,MachineLoad load,string reason){  // ↳ Definiert die lokale Funktion Held
            var held=await v.Brain.AskLocal(t,device,load,service:service);  // ↳ Initialisiert held mit await v.Brain.AskLocal(t,device,load…
            Require(held.Kind==ReplyKind.Budget&&held.Status==reason+" · klassische Auswertung"&&load.Limit(device)==reason,"Grenze "+reason+" / "+held.Status);  // ↳ Prüft held.Kind==ReplyKind…
        }  // ↳ Ende von Held
        await Held(ep,Free with{Cpu=.99},"Prozessor ausgelastet");  // ↳ Setzt Run fort
        await Held(ep with{Profile=InferenceProfile.Gpu},Free with{VideoMb=6000},"Grafikspeicher des Spiels über 4096 MiB");  // ↳ Setzt Run fort
        await Held(ep with{Profile=InferenceProfile.Hybrid},Free with{Graphics=.95},"Grafikkarte ausgelastet");  // ↳ Setzt Run fort
        await Held(ep,Free with{SpareMb=1},"Arbeitsspeicher knapp · 1 MiB frei, Reserve 512 MiB");  // ↳ Setzt Run fort
        Require(Free.Limit(ep)==""&&(Free with{VideoMb=6000,Graphics=.99}).Limit(ep)==""&&Free.Limit(ep with{Port=80})=="Geräteprofil ungültig","Freie Last und CPU-Profil ohne Grafikgrenze");  // ↳ Prüft „Freie Last und CPU-Profil ohne Grafikgrenze“
        client.Wrong=false;client.Pause=1300;client.CleanupMs=150;  // ↳ Setzt client.Wrong auf false
        Require((await other.Brain.AskLocal(clone,ep with{Seconds=1},Free,service:service)).Kind==ReplyKind.TimedOut,"Zeitlimit");  // ↳ Prüft „Zeitlimit“
        client.Pause=8;client.Hold=new(TaskCreationOptions.RunContinuationsAsynchronously);  // ↳ Setzt client.Pause auf 8
        var jobs=Enumerable.Range(0,32).Select(n=>other.Brain.AskLocal(clone,ep with{Port=8000+n},Free,service:service)).ToArray();  // ↳ Initialisiert jobs mit ein Array aus Enumerable.Range(0,32).Select(n=>other…
        client.Hold.SetResult();  // ↳ Ruft client.Hold.SetResult auf
        var answers=await Task.WhenAll(jobs);  // ↳ Initialisiert answers mit await Task.WhenAll(jobs)
        Require(answers.Any(r=>r.Kind==ReplyKind.Busy)&&answers.Any(r=>r.Kind==ReplyKind.Local)&&client.Peak==1&&service.Waiting==0,"Parallelitätslimit");  // ↳ Prüft „Parallelitätslimit“
        other.Advance(.1);  // ↳ Rückt die Simulation um .1 vor
        Require(!other.Brain.ApplyAnswer(clone,answers[0]).Ok,"verspätete Antwort");  // ↳ Prüft „verspätete Antwort“
        Require(!MindService.TryDecode("{\"choice\":\"limit\",\"tone\":\"direct\",\"tone\":\"warm\"}",["limit"],out _,out _),"doppelter Schlüssel");  // ↳ Prüft „doppelter Schlüssel“
        Console.WriteLine("OK MODELLDIENST · isolierte Anfragen, erlaubte Auswahl, Cache, fehlerhafte Antwort, CPU/RAM/VRAM mit benannter Grenze, Zeitlimit, 32 Anfragen und ein aktiver Aufruf");  // ↳ Gibt "OK MODELLDIENST · isolierte… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von ReasoningTests
