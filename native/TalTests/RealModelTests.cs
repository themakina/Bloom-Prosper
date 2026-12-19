using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text;  // ↳ Importiert System.Text
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using static IntelligenceTests;  // ↳ Importiert IntelligenceTests
using static WorldDecisionTests;  // ↳ Importiert WorldDecisionTests

// A real local language model behind the game's own HTTP client. Never part of the default
// run, because it needs a separately started server:
//   Tal.Tests.dll --real-model <name> <port> [days]
// Every answer passes the same ticket, validation and world command as in the game.
internal static class RealModelTests  // ↳ Definiert die Klasse RealModelTests
{  // ↳ Beginn von RealModelTests
    sealed record Call(string Action,string Context,string Brief,double Seconds,string Raw,string Fault);  // ↳ Definiert den Datensatz Call
    sealed class Recorder(ILocalInference inner):ILocalInference  // ↳ Definiert die Klasse Recorder mit ILocalInference
    {  // ↳ Beginn von Recorder
        readonly List<Call> calls=[];  // ↳ Initialisiert calls mit []
        int active,peak;  // ↳ Legt active, peak vom Typ int an
        internal IReadOnlyList<Call> Calls{get{lock(calls)return calls.ToArray();}}  // ↳ Definiert die Eigenschaft Calls vom Typ IReadOnlyList<Call>
        internal int Peak=>Volatile.Read(ref peak);  // ↳ Peak liefert Volatile.Read(ref peak)
        public async Task<string> Complete(ModelQuery q,CancellationToken token){  // ↳ Definiert Complete mit Rückgabetyp Task<string>
            int now=Interlocked.Increment(ref active),seen;  // ↳ Legt now, seen vom Typ int an
            do seen=Volatile.Read(ref peak);while(now>seen&&Interlocked.CompareExchange(ref peak,now,seen)!=seen);  // ↳ Durchläuft den Block mindestens einmal
            var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
            string raw="",fault="";  // ↳ Legt raw, fault vom Typ string an
            try{raw=await inner.Complete(q,token).ConfigureAwait(false);return raw;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            catch(Exception e){fault=e.GetType().Name;throw;}  // ↳ Behandelt Exception
            finally{  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
                Interlocked.Decrement(ref active);  // ↳ Ruft Interlocked.Decrement mit active auf
                lock(calls)calls.Add(new(q.Action,q.Context,q.Brief,timer.Elapsed.TotalSeconds,raw,fault));  // ↳ Schützt den Zugriff über calls
            }  // ↳ Ende von Aufräumarbeiten
        }  // ↳ Ende von Complete
    }  // ↳ Ende von Recorder
    static readonly MachineLoad Free=new(.11,4096,512,.1);  // ↳ Initialisiert Free mit eine neue Instanz mit (.11,4096,512,.1)

    // Sensible beschreibt plausible Alternativen. Nur ein fachlich eindeutiges Ziel erhält eine verbindliche Vorgabe.
    sealed record Scene(string Action,string Name,Func<Valley> Make,Func<Valley,Intention>? Ask=null,  // ↳ Definiert den Datensatz Scene
        Func<Valley,BloomTicket,string[]?>? Sensible=null,string? Required=null);  // ↳ Übernimmt Sensible vom Typ Func<Valley,BloomTicket,string[]?>?

    static Valley Daily(string module,Func<Valley,bool>? until=null){  // ↳ Definiert Daily mit Rückgabetyp Valley
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.ConfigureMind(module,new(Assistance.Autonomous));  // ↳ Ruft v.ConfigureMind auf
        for(int day=0;day<40;day++){  // ↳ Wiederholt den Schritt, solange day<40
            Require(v.Finish().Ok,"Tageswechsel");  // ↳ Prüft „Tageswechsel“
            if(until==null||until(v))break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls until==null||until(v)
        }  // ↳ Ende von Zählschleife
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Daily
    static Valley Garden(string forecast){  // ↳ Definiert Garden mit Rückgabetyp Valley
        var v=WorldDecisionTests.Garden();  // ↳ Initialisiert v mit WorldDecisionTests.Garden()
        if(forecast!="")v.F.Forecast=forecast;  // ↳ Setzt v.F.Forecast auf forecast, falls forecast!=""
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Garden
    static Valley Habit(){  // ↳ Definiert Habit mit Rückgabetyp Valley
        var v=Yard();  // ↳ Initialisiert v mit Yard()
        for(int n=0;n<3;n++)v.RememberChoice(DispatchPlanner.Key,"deadline",false);  // ↳ Wiederholt den Schritt, solange n<3
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Habit
    // A household with a history: delivered handovers first, then cancelled ways.
    static (Valley world,int actor) History(int delivered,int cancelled){  // ↳ Definiert History mit Rückgabetyp (Valley world,int actor)
        var (v,deal)=Context();  // ↳ Setzt var (v,deal) auf Context()
        Stock(v,"apple",delivered+cancelled);  // ↳ Ruft Stock auf
        for(int n=0;n<delivered+cancelled;n++){  // ↳ Wiederholt den Schritt, solange n<delivered+cancelled
            var t=v.Brain.Prepare(deal)!;  // ↳ Initialisiert t mit v.Brain.Prepare(deal)!
            if(!t.Available)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !t.Available
            Require(v.Brain.Commit(t,t.Selected).Ok,"Zusage");  // ↳ Prüft „Zusage“
            if(n>=delivered){v.Advance(.2);v.Cancel();}  // ↳ Führt den Zweig aus, wenn n>=delivered
            Drain(v);  // ↳ Ruft Drain mit v auf
        }  // ↳ Ende von Zählschleife
        return (v,deal.Actor);  // ↳ Liefert (v,deal.Actor)
    }  // ↳ Ende von History
    static int talker;  // ↳ Legt talker vom Typ int an
    static Valley Talk(int delivered,int cancelled){  // ↳ Definiert Talk mit Rückgabetyp Valley
        var (v,actor)=History(delivered,cancelled);  // ↳ Setzt var (v,actor) auf History(delivered,cancelled)
        talker=actor;  // ↳ Setzt talker auf actor
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Talk
    // The kernel itself may grow the same crop again, so every crop counts as sensible, resting does not.
    static string[]? Crops(BloomTicket t)=>t.State.Options.Where(o=>o.Id!=NeighbourSeason.Fallow).Select(o=>o.Id).ToArray();  // ↳ Crops liefert ein Array aus t.State.Options.Where(o=>o.Id!…

    static Valley ExpiringSix(){  // ↳ Zwei fällige Beeren schaffen beide Wege, sechs nur die lange Tour.
        var v=Expiring();  // ↳ Beginnt mit den zwei Beeren der bisherigen Vergleichsszene.
        Stock(v,"berry",4,1);  // ↳ Ergänzt vier weitere am selben Tag fällige Stücke.
        return v;  // ↳ Übergibt den Hof vor jeder Buchung.
    }  // ↳ Ende der Vorbereitung für die eindeutige Verkaufsentscheidung.

    static readonly Scene[] Scenes=[  // ↳ Initialisiert Scenes mit [ new(DemandPulse.Key,"Gewöhnlicher…
        new(DemandPulse.Key,"Gewöhnlicher Morgen",()=>Daily("economy")),  // ↳ Ergänzt das Feld Scenes
        new(DemandPulse.Key,"Regentag",()=>Daily("economy",v=>v.F.Weather=="rain"),  // ↳ Ergänzt das Feld Scenes
            Sensible:(v,t)=>v.F.Weather!="rain"?null:t.State.Options.Where(o=>o.Label.Contains("Regen")).Select(o=>o.Id).ToArray() is {Length:>0} wet?wet:null),  // ↳ Übergibt (v,t)=>v.F.Weather!="rain"?null:t.State…
        new(NeighbourSeason.Key,"Erste Kultur",()=>Daily("world"),Sensible:(v,t)=>Crops(t)),  // ↳ Ergänzt das Feld Scenes
        new(NeighbourSeason.Key,"Nach einer Lieferung",()=>Daily("world",v=>v.Planner is {Plan:not null,Last:not ""}),Sensible:(v,t)=>Crops(t)),  // ↳ Ergänzt das Feld Scenes
        new(DispatchPlanner.Key,"Hofstand und Dorf",Yard),  // ↳ Ergänzt das Feld Scenes
        new(DispatchPlanner.Key,"Sechs Beeren laufen heute ab",ExpiringSix,Required:"expiry"),  // ↳ Nur die erste Tour liefert alle sechs fälligen Beeren.
        // A habit is a preference, no duty: more revenue against the habit is a fair choice as well.
        new(DispatchPlanner.Key,"Gewohnheit schnelle Rückkehr",Habit),  // ↳ Ergänzt das Feld Scenes
        new(SiteOutlook.Key,"Drei trockene Beete",()=>Garden("sun"),Required:"water"),  // ↳ Nur Gießen vermeidet den Wachstumsstillstand ohne Regen.
        new(SiteOutlook.Key,"Trocken, morgen Regen",()=>Garden("rain"),Sensible:(v,t)=>["water","save"]),  // ↳ Ergänzt das Feld Scenes
        new(Reconciliation.Key,"Ein abgebrochener Weg",()=>Talk(0,1),v=>new(Reconciliation.Key,talker),(v,t)=>["prove"]),  // ↳ Ergänzt das Feld Scenes
        new(Reconciliation.Key,"Eine Übergabe, ein Abbruch",()=>Talk(1,1),v=>new(Reconciliation.Key,talker),(v,t)=>["forgive","prove"]),  // ↳ Ergänzt das Feld Scenes
        new(Reconciliation.Key,"Drei abgebrochene Wege",()=>Talk(0,3),v=>new(Reconciliation.Key,talker),(v,t)=>["later","prove"]),  // ↳ Ergänzt das Feld Scenes
        new(PlantTriage.Key,"Drei Beete mit Trockenstress",()=>Garden("")),  // ↳ Ergänzt das Feld Scenes
        new(SituationAdvice.Key,"Morgen mit trockenen Beeten",()=>Garden(""),Sensible:(v,t)=>t.State.Options.Any(o=>o.Id=="water")?["water"]:null)];  // ↳ Ergänzt das Feld Scenes

    sealed record Outcome(Scene Scene,ReplyKind Kind,string Native,string Choice,string Label,double Seconds,int Bytes,bool? Fits,Call? Call);  // ↳ Definiert den Datensatz Outcome

    static bool? Reference(Scene scene,ReplyKind kind,string choice){  // ↳ Bewertet ausschließlich echte Antworten mit zwingendem Fachziel.
        if(scene.Required==null||kind!=ReplyKind.Local)return null;  // ↳ Stilfragen und die Kernwahl nach Zeitlimit sind kein fachlicher Treffer.
        return choice==scene.Required;  // ↳ Vergleicht die Wahl mit dem Fachziel unabhängig vom Kernvorschlag.
    }  // ↳ Ende der fachlichen Bewertung.
    static bool Pass(bool? result,bool brief,ReplyKind kind)=>result==true||brief&&result==null&&kind==ReplyKind.TimedOut;  // ↳ Nur der Kurzlauf darf eine wegen Zeitlimit offene Referenz ausweisen.
    public static void CheckReferences(){  // ↳ Prüft die Fachziele ohne Sprachmodell mit allen angebotenen Alternativen.
        var cases=Scenes.Where(s=>s.Required!=null).ToArray();  // ↳ Erkennt versehentlich entfernte Pflichtfälle.
        Require(cases.Length==2&&cases.Any(s=>s.Required=="water")&&cases.Any(s=>s.Required=="expiry"),"Beide Referenzfälle vorhanden");  // ↳ Verlangt Pflege und Verkauf.
        foreach(var scene in cases){  // ↳ Prüft die Fachwirkung an unabhängigen Höfen.
            var options=scene.Make().Brain.Prepare(new(scene.Action,0))!.State.Options;  // ↳ Liest die realen Wahlmöglichkeiten vor jeder Handlung.
            Require(options.Count>=2&&options.Any(o=>o.Id==scene.Required),"Referenz und Gegenwahl · "+scene.Name);  // ↳ Verhindert einen Erfolg ohne Gegenbeispiel.
            foreach(var option in options){  // ↳ Führt auch die schlechtere, formal gültige Wahl aus.
                var v=scene.Make();  // ↳ Verwendet je Alternative denselben Anfangszustand.
                var t=v.Brain.Prepare(new(scene.Action,0))!;  // ↳ Fordert einen neuen, nur hier gültigen Auftrag an.
                Require(v.Brain.Choose(t,option.Id).Ok&&v.Brain.Commit(t,option.Id).Ok,"Referenzauftrag · "+option.Id);  // ↳ Wendet den normalen Spielbefehl an.
                Drain(v);  // ↳ Wartet auf Übergabe oder Ende der Pflege.
                bool effect=scene.Action==DispatchPlanner.Key?!v.S.Lots.Any(l=>l.K=="berry"&&l.Until==v.F.Day):v.Outlook().Count==3&&v.Outlook().All(b=>!b.Stalls);  // ↳ Prüft den Restbestand oder das Wachstum unabhängig von der Auswahlkennung.
                var result=Reference(scene,ReplyKind.Local,option.Id);  // ↳ Bewertet eine vorgegebene Antwort ohne eine Inferenz zu behaupten.
                Require(result==effect&&Pass(result,false,ReplyKind.Local)==effect&&Pass(result,true,ReplyKind.Local)==effect,"Fachwirkung · "+option.Id);  // ↳ Eine fachlich falsche Wahl muss beide Läufe scheitern lassen.
            }  // ↳ Ende der einzelnen Wirkungsproben.
            var missing=Reference(scene,ReplyKind.TimedOut,scene.Required!);  // ↳ Simuliert einen richtigen Kernvorschlag nach einem Zeitlimit.
            Require(missing==null&&!Pass(missing,false,ReplyKind.TimedOut)&&Pass(missing,true,ReplyKind.TimedOut)&&!Pass(missing,true,ReplyKind.Error),"Rückfall ist keine Modellleistung");  // ↳ Trennt offene Kurzprobe, Fehler und vollständige Abnahme.
        }  // ↳ Ende der fachlichen Referenzfälle.
        Require(Reference(Scenes.First(s=>s.Action==Reconciliation.Key),ReplyKind.Local,"later")==null,"Gespräch bleibt eine Stilfrage");  // ↳ Ein anderer Gesprächsstil ist kein fachlicher Ausfall.
        Console.WriteLine("OK MODELLREFERENZEN · vorgegebene Wahl und Gegenwahl für sechs fällige Beeren und drei trockene Beete, Stil frei, Zeitlimit getrennt");  // ↳ Meldet ausschließlich den Test der Prüflogik.
    }  // ↳ Ende der dienstfreien Referenzprüfung.

    // One scenario from the request to the booked effect and a reloaded save.
    static async Task<Outcome> Play(Scene s,ModelEndpoint device,Recorder tape,MindService service,ModelTier tier){  // ↳ Definiert Play mit Rückgabetyp Task<Outcome>
        var v=s.Make();  // ↳ Initialisiert v mit s.Make()
        string module=s.Action.Split('.')[0];  // ↳ Initialisiert module mit s.Action.Split('.')[0]
        bool daily=ActionDirectory.Standard.Daily.Any(d=>d.Id==s.Action);  // ↳ Initialisiert daily mit ob es einen Treffer in ActionDirectory.Standard… gibt
        v.ConfigureMind(module,new(daily?Assistance.Autonomous:Assistance.Decision,Tier:tier));  // ↳ Ruft v.ConfigureMind auf
        var farm=s.Action==NeighbourSeason.Key?v.Planner:null;  // ↳ Initialisiert farm mit je nach s.Action==NeighbourSeason… entweder v.Planner oder null
        var t=daily?v.Brain.NextDaily():v.Brain.Prepare(s.Ask?.Invoke(v)??new(s.Action,0));  // ↳ Initialisiert t mit je nach daily entweder v.Brain.NextDaily… oder v.Brain.Prepare(s…
        Require(t is {Available:true},$"Szenario {s.Action} · {s.Name} · {t?.State.Block}");  // ↳ Prüft t is {Available:true}
        var fits=s.Sensible?.Invoke(v,t!);  // ↳ Initialisiert fits mit s.Sensible?.Invoke(v,t!)
        int seen=tape.Calls.Count;  // ↳ Initialisiert seen mit tape.Calls.Count
        var cash=v.F.Money;int stock=v.Stock;  // ↳ Initialisiert cash mit v.F.Money
        var before=s.Action==Reconciliation.Key?v.Experience(t!.Ask.Actor)!.Goodwill:0;  // ↳ Initialisiert before mit je nach s.Action==Reconciliation… entweder v.Experience(t!… oder 0
        var elapsed=Stopwatch.StartNew();  // ↳ Misst die Wartezeit auch bei noch nicht abgeschlossenem Dienstprotokoll.
        var answer=await v.Brain.AskLocal(t!,device,Free,service:service);  // ↳ Initialisiert answer mit await v.Brain.AskLocal(t!,device,Free…
        elapsed.Stop();  // ↳ Beendet die Messung mit der Antwort des Dienstes oder der Rückfallentscheidung.
        var call=tape.Calls.Skip(seen).LastOrDefault(c=>c.Action==s.Action);  // ↳ Initialisiert call mit tape.Calls.Skip(seen).LastOrDefault()
        // The game has gone on meanwhile. A daily decision stays valid, any other one is re-read.
        if(daily)v.Advance(1.5);  // ↳ Rückt die Simulation um 1.5 vor, falls daily
        var status=daily?v.Brain.Revise(t!,answer):v.Brain.ApplyAnswer(t!,answer);  // ↳ Initialisiert status mit je nach daily entweder v.Brain.Revise(t!… oder v.Brain.ApplyAnsw…
        Require(status.Ok&&(!answer.FromModel||t!.Selected==answer.Choice),$"Antwort {s.Action} · {s.Name} · {answer.Kind} · {status.Message}");  // ↳ Prüft status.Ok&&(!answer…
        string choice=t!.Selected;  // ↳ Initialisiert choice mit t!.Selected
        var pick=t.Pick!;  // ↳ Initialisiert pick mit t.Pick!
        decimal wet=s.Action==PlantTriage.Key?v.Game.ExactMoisture(v.F.Find(int.Parse(choice[1..]))!):0;  // ↳ Initialisiert wet mit je nach s.Action==PlantTriage.Key entweder v.Game.ExactMoist… oder 0
        if(!daily){  // ↳ Führt den Zweig aus, wenn !daily
            var done=v.Brain.Commit(t,choice);  // ↳ Initialisiert done mit v.Brain.Commit(t,choice)
            Require(done.Ok&&!v.Brain.Commit(t,choice).Ok,$"Buchung {s.Action} · {s.Name} · {done.Message}");  // ↳ Prüft done.Ok&&!v.Brain.Commit(t…
        }  // ↳ Ende von Bedingung !daily
        switch(s.Action){  // ↳ Wählt den Fall für s.Action
            case DemandPulse.Key:  // ↳ Behandelt den Wert DemandPulse.Key
                Require(v.S.Intelligence!.Demand is {} d&&d.Item==choice&&(answer.FromModel==d.Final)&&  // ↳ Prüft „Tagesnachfrage wirkt“
                    (choice==DemandFocus.None?v.DemandToday==null:v.DemandToday?.Item==choice),"Tagesnachfrage wirkt");break;  // ↳ Ergänzt die Argumente von Require
            case NeighbourSeason.Key:  // ↳ Behandelt den Wert NeighbourSeason.Key
                Require(choice==NeighbourSeason.Fallow?farm!.Plan==null:farm!.Plan is {} plan&&plan.Crop==choice&&plan.Final==answer.FromModel,"Nachbarbetrieb baut an");break;  // ↳ Prüft „Nachbarbetrieb baut an“
            case DispatchPlanner.Key:  // ↳ Behandelt den Wert DispatchPlanner.Key
                Require(v.Busy&&v.F.Money==cash,"Tour unterwegs");  // ↳ Prüft „Tour unterwegs“
                v=Reload(v);Drain(v);  // ↳ Setzt v auf Reload(v)
                Require(v.F.Money==cash+pick.Total&&v.Stock<stock,"Erlös wie zugesagt");break;  // ↳ Prüft „Erlös wie zugesagt“
            case SiteOutlook.Key:  // ↳ Behandelt den Wert SiteOutlook.Key
                if(choice is "water" or "harvest"){  // ↳ Führt den Zweig aus, wenn choice is "water" or "harvest"
                    Require(v.Busy,"Runde läuft");  // ↳ Prüft „Runde läuft“
                    v=Reload(v);Drain(v);  // ↳ Setzt v auf Reload(v)
                    Require(choice!="water"||v.Outlook().All(b=>!b.Stalls),"Beete versorgt");  // ↳ Prüft „Beete versorgt“
                }else Require(!v.Busy&&v.F.Money==cash&&v.Stock==stock,"Vorsorge ohne Buchung");  // ↳ Ende von Bedingung choice is "water" or "harvest"
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case Reconciliation.Key:  // ↳ Behandelt den Wert Reconciliation.Key
                var m=v.Experience(t.Ask.Actor)!;  // ↳ Initialisiert m mit v.Experience(t.Ask.Actor)!
                Require(m.Talked==v.F.Day&&v.F.Money==cash&&v.Stock==stock&&(choice switch{  // ↳ Prüft „Aussprache vermerkt“
                    "forgive"=>m.Goodwill==Math.Min(3,before+2)&&!m.Promise,"prove"=>m.Promise&&m.Goodwill==before,  // ↳ Für "forgive" gilt m.Goodwill==Math.Min(3,before+2)&&!m…
                    _=>!m.Promise&&m.Goodwill==before}),"Aussprache vermerkt");break;  // ↳ Für _ gilt !m.Promise&&m.Goodwill==before
            case PlantTriage.Key:  // ↳ Behandelt den Wert PlantTriage.Key
                if(pick.Kind=="water"){  // ↳ Führt den Zweig aus, wenn pick.Kind=="water"
                    Require(v.Busy,"Behandlung läuft");  // ↳ Prüft „Behandlung läuft“
                    v=Reload(v);Drain(v);  // ↳ Setzt v auf Reload(v)
                    Require(v.Game.ExactMoisture(v.F.Find(int.Parse(choice[1..]))!)>wet,"Beet gegossen");  // ↳ Prüft „Beet gegossen“
                }  // ↳ Ende von Bedingung pick.Kind=="water"
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case SituationAdvice.Key:  // ↳ Behandelt den Wert SituationAdvice.Key
                Require(!v.Busy&&v.F.Money==cash&&v.Stock==stock,"Hinweis bucht nichts");break;  // ↳ Prüft „Hinweis bucht nichts“
        }  // ↳ Ende von Fallunterscheidung für s.Action
        Require(Reload(v).F.Day==v.F.Day,"Spielstand gültig");  // ↳ Prüft „Spielstand gültig“
        if(call!=null){  // ↳ Führt den Zweig aus, wenn call!=null
            Require(v.S.People.Skip(1).All(p=>!call.Context.Contains(p.Name))&&!call.Context.Contains("Wallet")&&  // ↳ Prüft v.S.People.Skip(1).All(p=>!call…
                call.Brief.Length>40&&call.Context.Contains(s.Action),"Anonymer Auftrag "+s.Action);  // ↳ Verknüpft die Teilausdrücke mit >
        }  // ↳ Ende von Bedingung call!=null
        return new(s,answer.Kind,t.State.Native,choice,pick.Label,elapsed.Elapsed.TotalSeconds,  // ↳ Liefert eine neue Instanz mit (s,answer.Kind,t.State.Native,choice,pick…
            call==null?0:Encoding.UTF8.GetByteCount(call.Context),fits==null||answer.Kind!=ReplyKind.Local?null:fits.Contains(choice),call);  // ↳ Übergibt call==null?0:Encoding.UTF8.GetByteCount…
    }  // ↳ Ende von Play

    static string Short(string label)=>label.Split(" · ")[0];  // ↳ Short liefert label.Split(" · ")[0]
    static double Median(IEnumerable<double> values){  // ↳ Definiert Median mit Rückgabetyp double
        var list=values.OrderBy(x=>x).ToArray();  // ↳ Initialisiert list mit ein Array aus values.OrderBy(x=>x)
        return list.Length==0?0:list.Length%2==1?list[list.Length/2]:(list[list.Length/2-1]+list[list.Length/2])/2;  // ↳ Liefert je nach list.Length==0 entweder 0 oder list.Length%2=…
    }  // ↳ Ende von Median

    static async Task Matrix(ModelEndpoint device,bool brief){  // ↳ Definiert Matrix mit Rückgabetyp Task
        var tape=new Recorder(new LoopbackChat());  // ↳ Initialisiert tape mit ein neues Objekt vom Typ Recorder
        var service=new MindService(tape);  // ↳ Initialisiert service mit ein neues Objekt vom Typ MindService
        var first=new List<Outcome>();  // ↳ Initialisiert first mit ein neues Objekt vom Typ List<Outcome>
        var shown=new HashSet<string>();  // ↳ Initialisiert shown mit ein neues Objekt vom Typ HashSet<string>
        foreach(var scene in Scenes){  // ↳ Verarbeitet jedes scene aus Scenes
            var o=await Play(scene,device,tape,service,ModelTier.Balanced);  // ↳ Initialisiert o mit await Play(scene,device,tape,service…
            first.Add(o);  // ↳ Ergänzt o in first
            string verdict=o.Kind!=ReplyKind.Local?"Rückfall auf die Kernregel":scene.Required!=null?Reference(scene,o.Kind,o.Choice)==true?"Fachziel erreicht":"Fachziel verfehlt":o.Fits==null?"frei wählbar":o.Fits.Value?"plausibel":"abweichende Präferenz";  // ↳ Trennt die fachliche Wirkung von der Stilbewertung.
            Console.WriteLine($"ECHTMODELL · {device.Name} · {scene.Action} · {scene.Name} · Kern {o.Native} · Auswahl {o.Choice} ({Short(o.Label)}) · {o.Kind} · {o.Seconds:0.0} s · {o.Bytes} Byte · {verdict}");  // ↳ Meldet einen Rückfall nicht als erfolgreiche Modellantwort.
            // The whole request of one scenario per decision, as the model received it.
            if(o.Call!=null&&(shown.Add(scene.Action)||Environment.GetEnvironmentVariable("BLOOM_KI_TRACE")=="1")){  // ↳ Führt den Zweig aus, wenn o.Call!=null&&(shown.Add(scene.Action…
                Console.WriteLine("   Auftrag · "+o.Call.Brief);  // ↳ Gibt " Auftrag · "+o.Call.Brief aus
                Console.WriteLine("   Kontext · "+o.Call.Context);  // ↳ Gibt " Kontext · "+o.Call.Context aus
                Console.WriteLine("   Antwort · "+o.Call.Raw);  // ↳ Gibt " Antwort · "+o.Call.Raw aus
            }  // ↳ Ende von Bedingung o.Call!=null&&(shown.Add(scene…
        }  // ↳ Ende von Schleife über Scenes
        // The same scenarios again on fresh farms and with the smallest budget. A slow model may skip this pass.
        int stable=0,compared=0,small=0;  // ↳ Legt stable, compared, small vom Typ int an
        var second=new List<Outcome>();  // ↳ Initialisiert second mit ein neues Objekt vom Typ List<Outcome>
        foreach(var scene in brief?[]:Scenes){  // ↳ Verarbeitet jedes scene aus brief?[]:Scenes
            var o=await Play(scene,device,tape,service,ModelTier.Small);  // ↳ Initialisiert o mit await Play(scene,device,tape,service…
            second.Add(o);  // ↳ Ergänzt o in second
            var prior=first[second.Count-1];  // ↳ Initialisiert prior mit first[second.Count-1]
            if(o.Kind==ReplyKind.Local&&prior.Kind==ReplyKind.Local){compared++;if(o.Choice==prior.Choice)stable++;}  // ↳ Führt den Zweig aus, wenn o.Kind==ReplyKind.Local&&prior.Kind=…
            small=Math.Max(small,o.Bytes);  // ↳ Setzt small auf den größeren Wert aus (small,o.Bytes)
        }  // ↳ Ende von Schleife über brief?[]:Scenes
        var all=first.Concat(second).ToArray();  // ↳ Initialisiert all mit ein Array aus first.Concat(second)
        var local=all.Where(o=>o.Kind==ReplyKind.Local).ToArray();  // ↳ Initialisiert local mit ein Array aus all.Where(o=>o.Kind==ReplyKind.Local)
        var judged=all.Where(o=>o.Fits!=null).ToArray();  // ↳ Initialisiert judged mit ein Array aus all.Where(o=>o.Fits!=null)
        var required=all.Where(o=>o.Scene.Required!=null).ToArray();  // ↳ Zählt die Pflichtfälle bei beiden Kontextgrößen.
        var missed=required.Where(o=>!Pass(Reference(o.Scene,o.Kind,o.Choice),brief,o.Kind)).ToArray();  // ↳ Eine erlaubte, aber fachlich falsche Antwort scheitert auch im Kurzlauf.
        int hits=required.Count(o=>Reference(o.Scene,o.Kind,o.Choice)==true);  // ↳ Zählt ausschließlich korrekte lokale Modellantworten.
        Console.WriteLine($"ECHTMODELL REFERENZEN · {(brief?"Kurzlauf":"Volllauf")} · {hits} von {required.Length} fachlich richtig · {required.Count(o=>o.Kind==ReplyKind.TimedOut)} wegen Zeitlimit offen · {all.Count(o=>o.Kind==ReplyKind.TimedOut)} Zeitlimits insgesamt");  // ↳ Gibt auch vor einem Abbruch die tatsächlich erreichte Abdeckung aus.
        Require(required.Length==(brief?2:4)&&missed.Length==0,"Fachziel nicht belegt · "+string.Join(", ",missed.Select(o=>$"{o.Scene.Name} erwartet {o.Scene.Required}, {o.Kind} Auswahl {o.Choice}")));  // ↳ Nennt auch Abweichungen bei kleinem Kontext.
        Require(local.Length>0&&all.All(o=>o.Kind==ReplyKind.Local||brief&&o.Kind==ReplyKind.TimedOut)&&tape.Calls.All(c=>c.Fault is "" or "TaskCanceledException" or "OperationCanceledException"),  // ↳ Prüft local.Length>0&&all.All(o=>o…
            "Nur gültige Antworten, Zeitlimit nur im Kurzlauf · "+string.Join(",",all.Where(o=>o.Kind!=ReplyKind.Local).Select(o=>o.Scene.Action+" "+o.Kind)));  // ↳ Übergibt "Nur gültige Antworten, Zeitlimit nur im Kurzlauf · "…
        Require(small<=640&&all.Max(o=>o.Bytes)<=1024&&tape.Peak==1,"Kontextgrenzen und ein Aufruf zur selben Zeit");  // ↳ Prüft „Kontextgrenzen und ein Aufruf zur selben Zeit“
        string passes=brief?"einmal im Kurzlauf":"je zweimal im Volllauf",budget=brief?"":$" · {stable} von {compared} bei kleinstem Budget gleich",least=brief?"":$", im kleinsten Budget {small} Byte";  // ↳ Legt passes, budget, least vom Typ string an
        int changed=local.Count(o=>o.Choice!=o.Native);  // ↳ Initialisiert changed mit local.Count(o=>o.Choice!=o.Native)
        // Each further line of an answer costs generated tokens, the instruction asks for a single line.
        var raw=tape.Calls.Where(c=>c.Raw!="").ToArray();  // ↳ Initialisiert raw mit ein Array aus tape.Calls.Where(c=>c.Raw!="")
        string lines=$"{raw.Count(c=>!c.Raw.Contains('\n'))} von {raw.Length} einzeilig, höchstens {(raw.Length==0?0:raw.Max(c=>c.Raw.Length))} Zeichen";  // ↳ Initialisiert lines mit $"{raw.Count(c=>!c.Raw.Contains('\n'))}…
        Console.WriteLine($"OK ECHTMODELL MATRIX · {device.Name} · {Scenes.Length} Szenarien {passes} · {local.Length} von {all.Length} Antworten gültig, {all.Length-local.Length} Zeitlimit, {lines} · "+  // ↳ Gibt $"OK ECHTMODELL MATRIX · {device… aus
            $"{changed} weichen von der Kernregel ab · {judged.Count(o=>o.Fits==true)} von {judged.Length} Präferenzen plausibel, {judged.Count(o=>o.Fits==false)} abweichend{budget} · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $"Median {Median(local.Select(o=>o.Seconds)):0.0} s, Maximum {local.Max(o=>o.Seconds):0.0} s · Kontext höchstens {all.Max(o=>o.Bytes)} Byte{least} · jede Wahl geprüft, gebucht und geladen");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Matrix

    // Faults of a real server never reach the world: the kernel's proposal stays and nothing is booked.
    static async Task Fallbacks(ModelEndpoint device,bool brief){  // ↳ Definiert Fallbacks mit Rückgabetyp Task
        var tape=new Recorder(new LoopbackChat());  // ↳ Initialisiert tape mit ein neues Objekt vom Typ Recorder
        var service=new MindService(tape);  // ↳ Initialisiert service mit ein neues Objekt vom Typ MindService
        Valley Fresh(){var v=Yard();v.ConfigureMind("logistics",new(Assistance.Decision));return v;}  // ↳ Definiert die lokale Funktion Fresh
        async Task<ReplyKind> Probe(ModelEndpoint ep,MachineLoad load,int cancelAfter=0){  // ↳ Definiert die lokale Funktion Probe
            var v=Fresh();  // ↳ Initialisiert v mit Fresh()
            var save=ValleyStore.Encode(v);  // ↳ Initialisiert save mit ValleyStore.Encode(v)
            var t=v.Brain.Prepare(new(DispatchPlanner.Key,0))!;  // ↳ Initialisiert t mit v.Brain.Prepare(new(DispatchPlanner.Key,0)…
            using var stop=new CancellationTokenSource();  // ↳ Initialisiert stop mit ein neues Objekt vom Typ CancellationTokenSource
            if(cancelAfter>0)stop.CancelAfter(cancelAfter);  // ↳ Ruft stop.CancelAfter mit cancelAfter auf, falls cancelAfter>0
            var answer=await v.Brain.AskLocal(t,ep,load,stop.Token,service);  // ↳ Initialisiert answer mit await v.Brain.AskLocal(t,ep,load,stop…
            Require(!answer.FromModel&&v.Brain.ApplyAnswer(t,answer).Ok&&t.Selected==t.State.Native&&save.SequenceEqual(ValleyStore.Encode(v)),"Rückfall ohne Änderung "+answer.Kind);  // ↳ Prüft !answer.FromModel&&v.Brain…
            return answer.Kind;  // ↳ Liefert answer.Kind
        }  // ↳ Ende von Probe
        int before=tape.Calls.Count;  // ↳ Initialisiert before mit tape.Calls.Count
        Require(await Probe(device with{Enabled=false},Free)==ReplyKind.Inactive&&await Probe(device,Free with{Cpu=.99})==ReplyKind.Budget&&  // ↳ Prüft „Abgeschaltet und Überlast ohne Anfrage“
            await Probe(device,Free with{SpareMb=1})==ReplyKind.Budget&&tape.Calls.Count==before,"Abgeschaltet und Überlast ohne Anfrage");  // ↳ Verknüpft die Teilausdrücke mit ==
        using(var probe=new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback,0)){  // ↳ Begrenzt die Lebensdauer von var probe=new System.Net.Sockets…
            probe.Start();int unused=((System.Net.IPEndPoint)probe.LocalEndpoint).Port;probe.Stop();  // ↳ Ruft probe.Start auf
            Require(await Probe(device with{Port=unused},Free)==ReplyKind.Error,"Kein Dienst am Port");  // ↳ Prüft „Kein Dienst am Port“
        }  // ↳ Ende von Ressourcenblock
        var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
        Require(await Probe(device with{Seconds=1},Free)==ReplyKind.TimedOut&&timer.Elapsed.TotalSeconds<6,"Zeitlimit eine Sekunde");  // ↳ Prüft „Zeitlimit eine Sekunde“
        timer.Restart();  // ↳ Ruft timer.Restart auf
        Require(await Probe(device,Free,300)==ReplyKind.Cancelled&&timer.Elapsed.TotalSeconds<6,"Abbruch durch das Spiel");  // ↳ Nur der bewusst abgebrochene Modellversuch erhält diesen Ausgang
        // After an aborted request the server answers the next one. Three farms ask at once, one request runs at a time.
        var farms=Enumerable.Range(0,3).Select(_=>Fresh()).ToArray();  // ↳ Initialisiert farms mit ein Array aus Enumerable.Range(0,3).Select(_=>Fresh())
        var tickets=farms.Select(v=>v.Brain.Prepare(new(DispatchPlanner.Key,0))!).ToArray();  // ↳ Initialisiert tickets mit ein Array aus farms.Select(v=>v.Brain.Prepare(new…
        timer.Restart();  // ↳ Ruft timer.Restart auf
        var answers=await Task.WhenAll(farms.Select((v,n)=>v.Brain.AskLocal(tickets[n],device,Free,service:service)));  // ↳ Initialisiert answers mit await Task.WhenAll(farms.Select((v,n)=>v…
        // The time limit runs from the request, also for those that wait. A slow model may answer none of the three.
        Require(answers.All(a=>a.Kind is ReplyKind.Local or ReplyKind.TimedOut)&&(brief||answers.Any(a=>a.Kind==ReplyKind.Local))&&tape.Peak==1&&service.Waiting==0,  // ↳ Prüft answers.All(a=>a.Kind is…
            "Parallele Anfragen "+string.Join(",",answers.Select(a=>a.Kind)));  // ↳ Übergibt "Parallele Anfragen "+string.Join(","…
        for(int n=0;n<3;n++)Require(farms[n].Brain.ApplyAnswer(tickets[n],answers[n]).Ok,"Antwort gehört zum eigenen Hof");  // ↳ Wiederholt den Schritt, solange n<3
        Require(!farms[0].Brain.ApplyAnswer(tickets[0],answers[1]).Ok,"Antwort eines anderen Hofes abgewiesen");  // ↳ Prüft „Antwort eines anderen Hofes abgewiesen“
        Console.WriteLine($"OK ECHTMODELL RÜCKFALL · {device.Name} · abgeschaltet, CPU- und RAM-Grenze, kein Dienst am Port, Zeitlimit 1 s, Abbruch nach 0,3 s · Kernvorschlag bleibt, Spielstand bytegleich · "+  // ↳ Gibt $"OK ECHTMODELL RÜCKFALL ·… aus
            $"danach 3 Höfe gleichzeitig, {answers.Count(a=>a.Kind==ReplyKind.Local)} Antworten in {timer.Elapsed.TotalSeconds:0.0} s, nie mehr als ein Aufruf");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Fallbacks

    // The valley runs for days. Every morning the kernel decides, then the model may revise once
    // while the clock goes on. Every evening the farm is saved and loaded.
    static async Task Days(ModelEndpoint device,int days){  // ↳ Definiert Days mit Rückgabetyp Task
        var tape=new Recorder(new LoopbackChat());  // ↳ Initialisiert tape mit ein neues Objekt vom Typ Recorder
        var service=new MindService(tape);  // ↳ Initialisiert service mit ein neues Objekt vom Typ MindService
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Initialisiert v mit Valley.Create(263)
        Require(v.Build("stand",new(0,5)).Ok,"Stand");  // ↳ Prüft „Stand“
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert stand mit v.S.Sites.Single(x=>x.Kind=="stand").Id
        foreach(string module in new[]{"economy","world","dynamics"})v.ConfigureMind(module,new(Assistance.Autonomous));  // ↳ Verarbeitet jedes module aus new[]{"economy","world","dynamics"}
        int asked=0,kept=0,changed=0,late=0,sold=0;  // ↳ Legt asked, kept, changed, late, sold vom Typ int an
        decimal earned=0;  // ↳ Initialisiert earned mit 0
        var story=new List<string>();  // ↳ Initialisiert story mit ein neues Objekt vom Typ List<string>
        for(int day=0;day<days;day++){  // ↳ Wiederholt den Schritt, solange day<days
            Require(v.Finish().Ok,"Tageswechsel");  // ↳ Prüft „Tageswechsel“
            while(v.Brain.NextDaily() is {} t){  // ↳ Wiederholt den Block, solange v.Brain.NextDaily() is {} t
                string native=t.Selected;  // ↳ Initialisiert native mit t.Selected
                var answer=await v.Brain.AskLocal(t,device,Free,service:service);  // ↳ Initialisiert answer mit await v.Brain.AskLocal(t,device,Free…
                v.Advance(2);  // ↳ Rückt die Simulation um 2 vor
                var status=v.Brain.Revise(t,answer);  // ↳ Initialisiert status mit v.Brain.Revise(t,answer)
                Require(status.Ok,"Revision "+t.Spec.Id+" · "+status.Message);  // ↳ Prüft status.Ok
                asked++;  // ↳ Erhöht asked um eins
                if(!answer.FromModel)late++;else if(answer.Choice==native)kept++;else changed++;  // ↳ Erhöht late um eins, falls !answer.FromModel
                if(answer.FromModel)story.Add($"Tag {v.F.Day} {DecisionNames.Title(t.Spec.Id)} {native}→{answer.Choice}");  // ↳ Ergänzt $"Tag {v.F.Day} {DecisionNames… in story, falls answer.FromModel
            }  // ↳ Ende von while-Schleife
            // The farm trades under the decisions of the day, at the households' own bids.
            if(v.DemandToday is {} focus){  // ↳ Führt den Zweig aus, wenn v.DemandToday is {} focus
                Stock(v,focus.Item,1);  // ↳ Ruft Stock auf
                if(v.Bids(stand,focus.Item,1,1,0).FirstOrDefault(b=>b.Accepts) is {} bid&&v.PersonalOffer(stand,focus.Item,1,1,false,bid.Limit,bid.Person) is {} offer){  // ↳ Führt den Zweig aus, wenn v.Bids(stand,focus.Item,1,1,0)…
                    var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
                    Require(v.Ship(offer).Ok,"Verkauf zur Tagesnachfrage");  // ↳ Prüft „Verkauf zur Tagesnachfrage“
                    Drain(v);  // ↳ Ruft Drain mit v auf
                    Require(v.F.Money==cash+bid.Limit,"Erlös zum Gebot");  // ↳ Prüft „Erlös zum Gebot“
                    sold++;earned+=bid.Limit;  // ↳ Erhöht sold um eins
                }  // ↳ Ende von Bedingung v.Bids(stand,focus.Item,1,1,0)…
            }  // ↳ Ende von Bedingung v.DemandToday is {} focus
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            while(v.Brain.NextDaily() is {} again)Require(again.Spec.Id=="dynamics.outing","Nach dem Laden keine zweite Rückfrage zu "+again.Spec.Id);  // ↳ Wiederholt den Block, solange v.Brain.NextDaily() is {} again
            Require(v.S.Intelligence!.Demand is null or {Final:true}||late>0,"Tagesnachfrage steht fest");  // ↳ Prüft „Tagesnachfrage steht fest“
        }  // ↳ Ende von Zählschleife
        Require(asked>=days&&tape.Peak==1&&v.Neighbours.Count==3,"Tageslauf");  // ↳ Prüft „Tageslauf“
        Console.WriteLine($"OK ECHTMODELL TAGESLAUF · {device.Name} · {days} Tage · {asked} Rückfragen, {kept} bestätigt, {changed} geändert, {late} Rückfall · "+  // ↳ Gibt $"OK ECHTMODELL TAGESLAUF ·… aus
            $"Lieferungen der Nachbarbetriebe {v.Neighbours.Sum(f=>f.Deliveries)} · Verkäufe zur Tagesnachfrage {sold} für {Euro.Show(earned)} · jeden Abend gespeichert und geladen · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $"{tape.Calls.Sum(c=>c.Seconds):0} s Modellzeit, Median {Median(tape.Calls.Select(c=>c.Seconds)):0.0} s");  // ↳ Ergänzt die Argumente von Console.WriteLine
        Console.WriteLine("   "+string.Join(" · ",story.Take(12)));  // ↳ Gibt " "+string.Join(" · ",story.Take… aus
    }  // ↳ Ende von Days

    // `kurz` asks every scenario once. That is meant for models that need most of the time limit for one answer.
    public static async Task Run(string model,int port,int days,bool brief=false){  // ↳ Definiert Run mit Rückgabetyp Task
        var device=new ModelEndpoint(true,port,model,Seconds:60);  // ↳ Initialisiert device mit ein neues Objekt vom Typ ModelEndpoint
        // The earlier check of trade and planning insists on an answer within the time limit.
        if(!brief)await ReasoningTests.External(model,port);  // ↳ Führt den Zweig aus, wenn !brief
        else try{await ReasoningTests.External(model,port);}  // ↳ Führt den Alternativzweig aus
            catch(Exception e) when(e.Message.StartsWith("Bloom Intelligence · ",StringComparison.Ordinal)&&e.Message.EndsWith(" TimedOut",StringComparison.Ordinal)){  // ↳ Behandelt Exception
                Console.WriteLine($"HINWEIS ECHTMODELL · {model} · frühere Prüfung von Handel und Planung ohne Antwort im Zeitlimit · {e.Message}");  // ↳ Gibt $"HINWEIS ECHTMODELL · {model} ·… aus
            }  // ↳ Ende von Fehlerbehandlung
        await Matrix(device,brief);  // ↳ Setzt Run fort
        await Fallbacks(device,brief);  // ↳ Setzt Run fort
        await Days(device,days);  // ↳ Setzt Run fort
    }  // ↳ Ende von Run
}  // ↳ Ende von RealModelTests
