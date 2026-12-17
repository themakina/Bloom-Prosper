using System.Diagnostics;
using System.Text;
using Bloom;
using Tal;
using static IntelligenceTests;
using static WorldDecisionTests;

// A real local language model behind the game's own HTTP client. Never part of the default
// run, because it needs a separately started server:
//   Tal.Tests.dll --real-model <name> <port> [days]
// Every answer passes the same ticket, validation and world command as in the game.
internal static class RealModelTests
{
    sealed record Call(string Action,string Context,string Brief,double Seconds,string Raw,string Fault);
    sealed class Recorder(ILocalInference inner):ILocalInference
    {
        readonly List<Call> calls=[];
        int active,peak;
        internal IReadOnlyList<Call> Calls{get{lock(calls)return calls.ToArray();}}
        internal int Peak=>Volatile.Read(ref peak);
        public async Task<string> Complete(ModelQuery q,CancellationToken token){
            int now=Interlocked.Increment(ref active),seen;
            do seen=Volatile.Read(ref peak);while(now>seen&&Interlocked.CompareExchange(ref peak,now,seen)!=seen);
            var timer=Stopwatch.StartNew();
            string raw="",fault="";
            try{raw=await inner.Complete(q,token).ConfigureAwait(false);return raw;}
            catch(Exception e){fault=e.GetType().Name;throw;}
            finally{
                Interlocked.Decrement(ref active);
                lock(calls)calls.Add(new(q.Action,q.Context,q.Brief,timer.Elapsed.TotalSeconds,raw,fault));
            }
        }
    }
    static readonly MachineLoad Free=new(.11,4096,512,.1);

    // Sensible lists the alternatives a careful person would accept. It is reported, never enforced.
    sealed record Scene(string Action,string Name,Func<Valley> Make,Func<Valley,Intention>? Ask=null,
        Func<Valley,BloomTicket,string[]?>? Sensible=null);

    static Valley Daily(string module,Func<Valley,bool>? until=null){
        var v=Valley.Create(263);
        v.ConfigureMind(module,new(Assistance.Autonomous));
        for(int day=0;day<40;day++){
            Require(v.Finish().Ok,"Tageswechsel");
            if(until==null||until(v))break;
        }
        return v;
    }
    static Valley Garden(string forecast){
        var v=WorldDecisionTests.Garden();
        if(forecast!="")v.F.Forecast=forecast;
        return v;
    }
    static Valley Habit(){
        var v=Yard();
        for(int n=0;n<3;n++)v.RememberChoice(DispatchPlanner.Key,"deadline",false);
        return v;
    }
    // A household with a history: delivered handovers first, then cancelled ways.
    static (Valley world,int actor) History(int delivered,int cancelled){
        var (v,deal)=Context();
        Stock(v,"apple",delivered+cancelled);
        for(int n=0;n<delivered+cancelled;n++){
            var t=v.Brain.Prepare(deal)!;
            if(!t.Available)break;
            Require(v.Brain.Commit(t,t.Selected).Ok,"Zusage");
            if(n>=delivered){v.Advance(.2);v.Cancel();}
            Drain(v);
        }
        return (v,deal.Actor);
    }
    static int talker;
    static Valley Talk(int delivered,int cancelled){
        var (v,actor)=History(delivered,cancelled);
        talker=actor;
        return v;
    }
    // The kernel itself may grow the same crop again, so every crop counts as sensible, resting does not.
    static string[]? Crops(BloomTicket t)=>t.State.Options.Where(o=>o.Id!=NeighbourSeason.Fallow).Select(o=>o.Id).ToArray();

    static readonly Scene[] Scenes=[
        new(DemandPulse.Key,"Gewöhnlicher Morgen",()=>Daily("economy")),
        new(DemandPulse.Key,"Regentag",()=>Daily("economy",v=>v.F.Weather=="rain"),
            Sensible:(v,t)=>v.F.Weather!="rain"?null:t.State.Options.Where(o=>o.Label.Contains("Regen")).Select(o=>o.Id).ToArray() is {Length:>0} wet?wet:null),
        new(NeighbourSeason.Key,"Erste Kultur",()=>Daily("world"),Sensible:(v,t)=>Crops(t)),
        new(NeighbourSeason.Key,"Nach einer Lieferung",()=>Daily("world",v=>v.Planner is {Plan:not null,Last:not ""}),Sensible:(v,t)=>Crops(t)),
        new(DispatchPlanner.Key,"Hofstand und Dorf",Yard),
        new(DispatchPlanner.Key,"Ware läuft heute ab",Expiring,Sensible:(v,t)=>["expiry"]),
        // A habit is a preference, no duty: more revenue against the habit is a fair choice as well.
        new(DispatchPlanner.Key,"Gewohnheit schnelle Rückkehr",Habit),
        new(SiteOutlook.Key,"Drei trockene Beete",()=>Garden(""),Sensible:(v,t)=>["water"]),
        new(SiteOutlook.Key,"Trocken, morgen Regen",()=>Garden("rain"),Sensible:(v,t)=>["water","save"]),
        new(Reconciliation.Key,"Ein abgebrochener Weg",()=>Talk(0,1),v=>new(Reconciliation.Key,talker),(v,t)=>["prove"]),
        new(Reconciliation.Key,"Eine Übergabe, ein Abbruch",()=>Talk(1,1),v=>new(Reconciliation.Key,talker),(v,t)=>["forgive","prove"]),
        new(Reconciliation.Key,"Drei abgebrochene Wege",()=>Talk(0,3),v=>new(Reconciliation.Key,talker),(v,t)=>["later","prove"]),
        new(PlantTriage.Key,"Drei Beete mit Trockenstress",()=>Garden("")),
        new(SituationAdvice.Key,"Morgen mit trockenen Beeten",()=>Garden(""),Sensible:(v,t)=>t.State.Options.Any(o=>o.Id=="water")?["water"]:null)];

    sealed record Outcome(Scene Scene,ReplyKind Kind,string Native,string Choice,string Label,double Seconds,int Bytes,bool? Fits,Call? Call);

    // One scenario from the request to the booked effect and a reloaded save.
    static async Task<Outcome> Play(Scene s,ModelEndpoint device,Recorder tape,MindService service,ModelTier tier){
        var v=s.Make();
        string module=s.Action.Split('.')[0];
        bool daily=ActionDirectory.Standard.Daily.Any(d=>d.Id==s.Action);
        v.ConfigureMind(module,new(daily?Assistance.Autonomous:Assistance.Decision,Tier:tier));
        var farm=s.Action==NeighbourSeason.Key?v.Planner:null;
        var t=daily?v.Brain.NextDaily():v.Brain.Prepare(s.Ask?.Invoke(v)??new(s.Action,0));
        Require(t is {Available:true},$"Szenario {s.Action} · {s.Name} · {t?.State.Block}");
        var fits=s.Sensible?.Invoke(v,t!);
        int seen=tape.Calls.Count;
        var cash=v.F.Money;int stock=v.Stock;
        var before=s.Action==Reconciliation.Key?v.Experience(t!.Ask.Actor)!.Goodwill:0;
        var answer=await v.Brain.AskLocal(t!,device,Free,service:service);
        var call=tape.Calls.Skip(seen).LastOrDefault();
        // The game has gone on meanwhile. A daily decision stays valid, any other one is re-read.
        if(daily)v.Advance(1.5);
        var status=daily?v.Brain.Revise(t!,answer):v.Brain.ApplyAnswer(t!,answer);
        Require(status.Ok&&(!answer.FromModel||t!.Selected==answer.Choice),$"Antwort {s.Action} · {s.Name} · {answer.Kind} · {status.Message}");
        string choice=t!.Selected;
        var pick=t.Pick!;
        decimal wet=s.Action==PlantTriage.Key?v.Game.ExactMoisture(v.F.Find(int.Parse(choice[1..]))!):0;
        if(!daily){
            var done=v.Brain.Commit(t,choice);
            Require(done.Ok&&!v.Brain.Commit(t,choice).Ok,$"Buchung {s.Action} · {s.Name} · {done.Message}");
        }
        switch(s.Action){
            case DemandPulse.Key:
                Require(v.S.Intelligence!.Demand is {} d&&d.Item==choice&&(answer.FromModel==d.Final)&&
                    (choice==DemandFocus.None?v.DemandToday==null:v.DemandToday?.Item==choice),"Tagesnachfrage wirkt");break;
            case NeighbourSeason.Key:
                Require(choice==NeighbourSeason.Fallow?farm!.Plan==null:farm!.Plan is {} plan&&plan.Crop==choice&&plan.Final==answer.FromModel,"Nachbarbetrieb baut an");break;
            case DispatchPlanner.Key:
                Require(v.Busy&&v.F.Money==cash,"Tour unterwegs");
                v=Reload(v);Drain(v);
                Require(v.F.Money==cash+pick.Total&&v.Stock<stock,"Erlös wie zugesagt");break;
            case SiteOutlook.Key:
                if(choice is "water" or "harvest"){
                    Require(v.Busy,"Runde läuft");
                    v=Reload(v);Drain(v);
                    Require(choice!="water"||v.Outlook().All(b=>!b.Stalls),"Beete versorgt");
                }else Require(!v.Busy&&v.F.Money==cash&&v.Stock==stock,"Vorsorge ohne Buchung");
                break;
            case Reconciliation.Key:
                var m=v.Experience(t.Ask.Actor)!;
                Require(m.Talked==v.F.Day&&v.F.Money==cash&&v.Stock==stock&&(choice switch{
                    "forgive"=>m.Goodwill==Math.Min(3,before+2)&&!m.Promise,"prove"=>m.Promise&&m.Goodwill==before,
                    _=>!m.Promise&&m.Goodwill==before}),"Aussprache vermerkt");break;
            case PlantTriage.Key:
                if(pick.Kind=="water"){
                    Require(v.Busy,"Behandlung läuft");
                    v=Reload(v);Drain(v);
                    Require(v.Game.ExactMoisture(v.F.Find(int.Parse(choice[1..]))!)>wet,"Beet gegossen");
                }
                break;
            case SituationAdvice.Key:
                Require(!v.Busy&&v.F.Money==cash&&v.Stock==stock,"Hinweis bucht nichts");break;
        }
        Require(Reload(v).F.Day==v.F.Day,"Spielstand gültig");
        if(call!=null){
            Require(v.S.People.Skip(1).All(p=>!call.Context.Contains(p.Name))&&!call.Context.Contains("Wallet")&&
                call.Brief.Length>40&&call.Context.Contains(s.Action),"Anonymer Auftrag "+s.Action);
        }
        return new(s,answer.Kind,t.State.Native,choice,pick.Label,call?.Seconds??0,
            call==null?0:Encoding.UTF8.GetByteCount(call.Context),fits==null||!answer.FromModel?null:fits.Contains(choice),call);
    }

    static string Short(string label)=>label.Split(" · ")[0];
    static double Median(IEnumerable<double> values){
        var list=values.OrderBy(x=>x).ToArray();
        return list.Length==0?0:list.Length%2==1?list[list.Length/2]:(list[list.Length/2-1]+list[list.Length/2])/2;
    }

    static async Task Matrix(ModelEndpoint device,bool brief){
        var tape=new Recorder(new LoopbackChat());
        var service=new MindService(tape);
        var first=new List<Outcome>();
        var shown=new HashSet<string>();
        foreach(var scene in Scenes){
            var o=await Play(scene,device,tape,service,ModelTier.Balanced);
            first.Add(o);
            string verdict=o.Kind!=ReplyKind.Local?"Rückfall auf die Kernregel":o.Fits==null?"frei wählbar":o.Fits.Value?"plausibel":"fragwürdig";
            Console.WriteLine($"OK ECHTMODELL · {device.Name} · {scene.Action} · {scene.Name} · Kern {o.Native} · Antwort {o.Choice} ({Short(o.Label)}) · {o.Kind} · {o.Seconds:0.0} s · {o.Bytes} Byte · {verdict}");
            // The whole request of one scenario per decision, as the model received it.
            if(o.Call!=null&&(shown.Add(scene.Action)||Environment.GetEnvironmentVariable("BLOOM_KI_TRACE")=="1")){
                Console.WriteLine("   Auftrag · "+o.Call.Brief);
                Console.WriteLine("   Kontext · "+o.Call.Context);
                Console.WriteLine("   Antwort · "+o.Call.Raw);
            }
        }
        // The same scenarios again on fresh farms and with the smallest budget. A slow model may skip this pass.
        int stable=0,compared=0,small=0;
        var second=new List<Outcome>();
        foreach(var scene in brief?[]:Scenes){
            var o=await Play(scene,device,tape,service,ModelTier.Small);
            second.Add(o);
            var prior=first[second.Count-1];
            if(o.Kind==ReplyKind.Local&&prior.Kind==ReplyKind.Local){compared++;if(o.Choice==prior.Choice)stable++;}
            small=Math.Max(small,o.Bytes);
        }
        var all=first.Concat(second).ToArray();
        var local=all.Where(o=>o.Kind==ReplyKind.Local).ToArray();
        var judged=all.Where(o=>o.Fits!=null).ToArray();
        Require(local.Length>0&&all.All(o=>o.Kind is ReplyKind.Local or ReplyKind.TimedOut)&&tape.Calls.All(c=>c.Fault is "" or "TaskCanceledException" or "OperationCanceledException"),
            "Nur gültige Antworten oder Zeitlimit · "+string.Join(",",all.Where(o=>o.Kind!=ReplyKind.Local).Select(o=>o.Scene.Action+" "+o.Kind)));
        Require(small<=640&&all.Max(o=>o.Bytes)<=1024&&tape.Peak==1,"Kontextgrenzen und ein Aufruf zur selben Zeit");
        string passes=brief?"einmal":"je zweimal",budget=brief?"":$" · {stable} von {compared} bei kleinstem Budget gleich",least=brief?"":$", im kleinsten Budget {small} Byte";
        int changed=local.Count(o=>o.Choice!=o.Native);
        // Each further line of an answer costs generated tokens, the instruction asks for a single line.
        var raw=tape.Calls.Where(c=>c.Raw!="").ToArray();
        string lines=$"{raw.Count(c=>!c.Raw.Contains('\n'))} von {raw.Length} einzeilig, höchstens {(raw.Length==0?0:raw.Max(c=>c.Raw.Length))} Zeichen";
        Console.WriteLine($"OK ECHTMODELL MATRIX · {device.Name} · {Scenes.Length} Szenarien {passes} · {local.Length} von {all.Length} Antworten gültig, {all.Length-local.Length} Zeitlimit, {lines} · "+
            $"{changed} weichen von der Kernregel ab · {judged.Count(o=>o.Fits==true)} von {judged.Length} bewerteten plausibel, {judged.Count(o=>o.Fits==false)} fragwürdig{budget} · "+
            $"Median {Median(local.Select(o=>o.Seconds)):0.0} s, Maximum {local.Max(o=>o.Seconds):0.0} s · Kontext höchstens {all.Max(o=>o.Bytes)} Byte{least} · jede Wahl geprüft, gebucht und geladen");
    }

    // Faults of a real server never reach the world: the kernel's proposal stays and nothing is booked.
    static async Task Fallbacks(ModelEndpoint device,bool brief){
        var tape=new Recorder(new LoopbackChat());
        var service=new MindService(tape);
        Valley Fresh(){var v=Yard();v.ConfigureMind("logistics",new(Assistance.Decision));return v;}
        async Task<ReplyKind> Probe(ModelEndpoint ep,MachineLoad load,int cancelAfter=0){
            var v=Fresh();
            var save=ValleyStore.Encode(v);
            var t=v.Brain.Prepare(new(DispatchPlanner.Key,0))!;
            using var stop=new CancellationTokenSource();
            if(cancelAfter>0)stop.CancelAfter(cancelAfter);
            var answer=await v.Brain.AskLocal(t,ep,load,stop.Token,service);
            Require(!answer.FromModel&&v.Brain.ApplyAnswer(t,answer).Ok&&t.Selected==t.State.Native&&save.SequenceEqual(ValleyStore.Encode(v)),"Rückfall ohne Änderung "+answer.Kind);
            return answer.Kind;
        }
        int before=tape.Calls.Count;
        Require(await Probe(device with{Enabled=false},Free)==ReplyKind.Inactive&&await Probe(device,Free with{Cpu=.99})==ReplyKind.Budget&&
            await Probe(device,Free with{SpareMb=1})==ReplyKind.Budget&&tape.Calls.Count==before,"Abgeschaltet und Überlast ohne Anfrage");
        using(var probe=new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback,0)){
            probe.Start();int unused=((System.Net.IPEndPoint)probe.LocalEndpoint).Port;probe.Stop();
            Require(await Probe(device with{Port=unused},Free)==ReplyKind.Error,"Kein Dienst am Port");
        }
        var timer=Stopwatch.StartNew();
        Require(await Probe(device with{Seconds=1},Free)==ReplyKind.TimedOut&&timer.Elapsed.TotalSeconds<6,"Zeitlimit eine Sekunde");
        timer.Restart();
        Require(await Probe(device,Free,300)==ReplyKind.TimedOut&&timer.Elapsed.TotalSeconds<6,"Abbruch durch das Spiel");
        // After an aborted request the server answers the next one. Three farms ask at once, one request runs at a time.
        var farms=Enumerable.Range(0,3).Select(_=>Fresh()).ToArray();
        var tickets=farms.Select(v=>v.Brain.Prepare(new(DispatchPlanner.Key,0))!).ToArray();
        timer.Restart();
        var answers=await Task.WhenAll(farms.Select((v,n)=>v.Brain.AskLocal(tickets[n],device,Free,service:service)));
        // The time limit runs from the request, also for those that wait. A slow model may answer none of the three.
        Require(answers.All(a=>a.Kind is ReplyKind.Local or ReplyKind.TimedOut)&&(brief||answers.Any(a=>a.Kind==ReplyKind.Local))&&tape.Peak==1&&service.Waiting==0,
            "Parallele Anfragen "+string.Join(",",answers.Select(a=>a.Kind)));
        for(int n=0;n<3;n++)Require(farms[n].Brain.ApplyAnswer(tickets[n],answers[n]).Ok,"Antwort gehört zum eigenen Hof");
        Require(!farms[0].Brain.ApplyAnswer(tickets[0],answers[1]).Ok,"Antwort eines anderen Hofes abgewiesen");
        Console.WriteLine($"OK ECHTMODELL RÜCKFALL · {device.Name} · abgeschaltet, CPU- und RAM-Grenze, kein Dienst am Port, Zeitlimit 1 s, Abbruch nach 0,3 s · Kernvorschlag bleibt, Spielstand bytegleich · "+
            $"danach 3 Höfe gleichzeitig, {answers.Count(a=>a.Kind==ReplyKind.Local)} Antworten in {timer.Elapsed.TotalSeconds:0.0} s, nie mehr als ein Aufruf");
    }

    // The valley runs for days. Every morning the kernel decides, then the model may revise once
    // while the clock goes on. Every evening the farm is saved and loaded.
    static async Task Days(ModelEndpoint device,int days){
        var tape=new Recorder(new LoopbackChat());
        var service=new MindService(tape);
        var v=Valley.Create(263);v.F.Money=200;
        Require(v.Build("stand",new(0,5)).Ok,"Stand");
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;
        foreach(string module in new[]{"economy","world","dynamics"})v.ConfigureMind(module,new(Assistance.Autonomous));
        int asked=0,kept=0,changed=0,late=0,sold=0;
        decimal earned=0;
        var story=new List<string>();
        for(int day=0;day<days;day++){
            Require(v.Finish().Ok,"Tageswechsel");
            while(v.Brain.NextDaily() is {} t){
                string native=t.Selected;
                var answer=await v.Brain.AskLocal(t,device,Free,service:service);
                v.Advance(2);
                var status=v.Brain.Revise(t,answer);
                Require(status.Ok,"Revision "+t.Spec.Id+" · "+status.Message);
                asked++;
                if(!answer.FromModel)late++;else if(answer.Choice==native)kept++;else changed++;
                if(answer.FromModel)story.Add($"Tag {v.F.Day} {DecisionNames.Title(t.Spec.Id)} {native}→{answer.Choice}");
            }
            // The farm trades under the decisions of the day, at the households' own bids.
            if(v.DemandToday is {} focus){
                Stock(v,focus.Item,1);
                if(v.Bids(stand,focus.Item,1,1,0).FirstOrDefault(b=>b.Accepts) is {} bid&&v.PersonalOffer(stand,focus.Item,1,1,false,bid.Limit,bid.Person) is {} offer){
                    var cash=v.F.Money;
                    Require(v.Ship(offer).Ok,"Verkauf zur Tagesnachfrage");
                    Drain(v);
                    Require(v.F.Money==cash+bid.Limit,"Erlös zum Gebot");
                    sold++;earned+=bid.Limit;
                }
            }
            v=Reload(v);
            while(v.Brain.NextDaily() is {} again)Require(again.Spec.Id=="dynamics.outing","Nach dem Laden keine zweite Rückfrage zu "+again.Spec.Id);
            Require(v.S.Intelligence!.Demand is null or {Final:true}||late>0,"Tagesnachfrage steht fest");
        }
        Require(asked>=days&&tape.Peak==1&&v.Neighbours.Count==3,"Tageslauf");
        Console.WriteLine($"OK ECHTMODELL TAGESLAUF · {device.Name} · {days} Tage · {asked} Rückfragen, {kept} bestätigt, {changed} geändert, {late} Rückfall · "+
            $"Lieferungen der Nachbarbetriebe {v.Neighbours.Sum(f=>f.Deliveries)} · Verkäufe zur Tagesnachfrage {sold} für {Euro.Show(earned)} · jeden Abend gespeichert und geladen · "+
            $"{tape.Calls.Sum(c=>c.Seconds):0} s Modellzeit, Median {Median(tape.Calls.Select(c=>c.Seconds)):0.0} s");
        Console.WriteLine("   "+string.Join(" · ",story.Take(12)));
    }

    // `kurz` asks every scenario once. That is meant for models that need most of the time limit for one answer.
    public static async Task Run(string model,int port,int days,bool brief=false){
        var device=new ModelEndpoint(true,port,model,Seconds:60);
        // The earlier check of trade and planning insists on an answer within the time limit.
        if(!brief)await ReasoningTests.External(model,port);
        else try{await ReasoningTests.External(model,port);}
            catch(Exception e) when(e.Message.StartsWith("Bloom Intelligence",StringComparison.Ordinal)){
                Console.WriteLine($"HINWEIS ECHTMODELL · {model} · frühere Prüfung von Handel und Planung ohne Antwort im Zeitlimit · {e.Message}");
            }
        await Matrix(device,brief);
        await Fallbacks(device,brief);
        await Days(device,days);
    }
}
