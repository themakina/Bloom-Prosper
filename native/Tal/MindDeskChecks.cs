using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    internal void UseProbe(ILocalInference service,MachineLoad load){
        UseProbe(service);probeLoad=load;
    }
    // Later checks run without a model again.
    internal void EndProbe(){
        ForgetOpinion();ForgetAmends();ClearPlanner();
        probeService=null;probeLoad=null;device=null;dailyWorld=null;
    }
    internal bool PlanPending=>suggestion!=null;
    internal bool AmendsPending=>amendsJob!=null;
    internal BloomTicket? Proposal=>dayProposal;
    internal string PlanNote=>planInfo;
    internal ModelEndpoint Endpoint=>Device;
    internal string GateText=>GateNote(true);
    internal void UseLoad(MachineLoad load)=>probeLoad=load;
    internal string ConfirmText=>dayProposal is {Available:true} ticket?ConfirmLabel(ticket):"";
}

public partial class Main
{
    // A local answer without HTTP, weights or credentials. It picks one alternative per decision.
    sealed class ScriptedMind(Func<ModelQuery,string?> pick):ILocalInference
    {
        int calls;
        public int Calls=>Volatile.Read(ref calls);
        public Task<string> Complete(ModelQuery q,CancellationToken cancel){
            Interlocked.Increment(ref calls);
            string id=pick(q) is {} wish&&q.Ids.Contains(wish)?wish:q.Ids[0];
            return Task.FromResult("{\"choice\":\""+id+"\",\"tone\":\"direct\"}");
        }
    }

    // A cancelled way ends when the person is back, not when the order list is empty.
    void Settle(){
        Drain();
        for(int i=0;i<5000&&(V.Player.Next!=null||V.Helper.Next!=null);i++)V.Advance(.1);
        Must(V.Player.Next==null&&V.Helper.Next==null,"Rückweg hängt");
    }
    void Stock(string key,int units){
        V.F.Bag[key][1]+=units;
        for(int n=0;n<units;n++)V.S.Lots.Add(new(V.F.Next++,key,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(key)-1));
    }
    // Under "Bereiche" the search narrows the list to one module.
    IEnumerable<int> Module(string name,string id){
        var query=Ui.Widget<LineEdit>("mind.query");
        query.Text=name;query.EmitSignal(LineEdit.SignalName.TextChanged,name);yield return 0;yield return 0;
        Must(Ui.Widget<OptionButton>("mind.module").ItemCount==1&&BloomDirectory.Modules[id].Name==name,"Bereich "+name);
    }

    // The eight modules through the game's own windows: settings, the day's decisions of the
    // valley, the comparisons of the farm, a conversation after a broken promise and the memory.
    IEnumerable<int> MindDeskChecks(){
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");
        phase="KI-Module";
        Open("");LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand");
        int stall=V.S.Sites.Single(x=>x.Kind=="stand").Id;
        foreach(int x in new[]{0,2,4})Must(V.Order("hoe",new(x,0)).Ok,"Beet");
        Drain();
        foreach(var bed in V.F.Tiles)Must(V.Order("sow",V.By(bed.Id)!.At,"radish").Ok,"Aussaat");
        Drain();
        Stock("apple",4);Stock("radish",3);
        var mind=new ScriptedMind(q=>q.Context.Contains(DemandPulse.Key)?DemandFocus.None:
            q.Context.Contains(Reconciliation.Key)?"later":q.Context.Contains(DispatchPlanner.Key)?"deadline":null);
        Ui.UseProbe(mind,new MachineLoad(.1,4096,512,.1));

        // Settings: a world module offers Aus, Klassisch and Täglich automatisch only.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;
        // The device tab says whether a request would leave now.
        Hit("Lokales Modell");yield return 0;
        Must(Ui.GateText.StartsWith("Jetzt möglich   ·   4096 MiB Arbeitsspeicher frei",StringComparison.Ordinal),"Lastprüfung frei · "+Ui.GateText);
        Hit("Bereiche");yield return 0;
        foreach(string id in new[]{"economy","world"}){
            foreach(int frame in Module(BloomDirectory.Modules[id].Name,id))yield return frame;
            Must(Ui.Widget<OptionButton>("mind.mode").ItemCount==3&&V.Policy(id).Mode==Assistance.Classic,"Drei Modi "+id);
            Choose("mind.mode",2);yield return 0;
            Must(V.Policy(id).Mode==Assistance.Autonomous&&Ui.HasAction("Zum Talgeschehen"),"Täglich automatisch "+id);
        }
        foreach(int frame in Module("Bloom Social","relations"))yield return frame;
        Must(Ui.Widget<OptionButton>("mind.mode").ItemCount==4,"Bloom Social mit Entscheidung");
        Choose("mind.mode",3);yield return 0;
        Must(V.Policy("relations").Mode==Assistance.Decision&&Ui.HasAction("Zu den Gesprächen"),"Haushalt darf über das Modell antworten");
        foreach(int frame in Module("Bloom Advisor","advisor"))yield return frame;
        Must(Ui.HasAction("Zur Tagesplanung"),"Hofrat erreichbar");
        Hit("Zum Spielmenü");yield return 0;Open("");yield return 0;

        // Daybreak: the kernel decides, then the local model revises once while the game goes on.
        Must(V.DemandToday==null&&V.Neighbours.Count==0&&mind.Calls==0,"Am ersten Tag ruht die Welt");
        Must(V.Finish().Ok,"Tageswechsel");
        string wanted=V.DemandToday?.Item??"";
        Must(wanted!=""&&V.Neighbours.Count==3&&V.Neighbours.Count(f=>f.Plan!=null)==1&&V.Brain.Trail.Count==2,"Kern entscheidet am Morgen");
        for(int i=0;i<600&&(Ui.DailyPending||mind.Calls<2);i++)yield return 0;
        for(int i=0;i<4;i++)yield return 0;
        Must(mind.Calls==2&&!Ui.DailyPending,"Zwei Rückfragen an das Modell");
        Must(V.DemandToday==null&&V.S.Intelligence!.Demand is {Final:true,Item:DemandFocus.None},"Modell nimmt die Tagesnachfrage zurück");
        Must(V.Neighbours.Single(f=>f.Plan!=null).Plan is {Final:true}&&V.Brain.Trail.Count==4&&
            V.Brain.Trail.Count(d=>d.Source==ReplyKind.Local)==2,"Modell bestätigt den Nachbarbetrieb, Protokoll");
        for(int i=0;i<30;i++)yield return 0;
        Must(mind.Calls==2,"Nur eine Rückfrage je Entscheidung und Tag");

        int dry=3;
        foreach(var bed in V.F.Tiles){bed.Soil.Moisture=dry;dry+=10;}
        // A broken promise for the conversation later on.
        int who=V.Bids(stall,"apple",1,1,0).First(b=>b.Accepts).Person;
        var deal=V.Brain.Prepare(new(NeighbourBid.Key,who,stall,"apple",1,1,199m))!;
        Must(V.Brain.Commit(deal,deal.Selected).Ok,"Zusage");
        V.Advance(.2);V.Cancel();Settle();
        Must(V.BondWith(who) is {Strained:true},"Abbruch belastet das Verhältnis");

        // The comparisons of the farm.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;
        IEnumerable<int> Plan(string label){
            Hit(label);yield return 0;
            for(int i=0;i<600&&Ui.PlanPending;i++)yield return 0;
            yield return 0;
            Must(Ui.Proposal is {Available:true},label+" · "+Ui.Proposal?.State.Block);
        }
        foreach(int frame in Plan("Pflanzensprechstunde"))yield return frame;
        var cases=V.PlantCases();
        Must(Ui.Proposal!.State.Options.Count==3&&Ui.Proposal.Selected=="b"+cases[0].Id&&Ui.HasAction("Wählen b"+cases[1].Id)&&
            !Ui.HasAction("Wählen b"+cases[0].Id),"Befunde mit eigener Wahl");
        Hit("Wählen b"+cases[1].Id);yield return 0;
        Must(Ui.Proposal.Selected=="b"+cases[1].Id&&Ui.HasAction("Behandlung starten"),"Zweites Beet gewählt · "+Ui.PlanNote);
        decimal wet=V.Game.ExactMoisture(V.F.Find(cases[1].Id)!);
        Hit("Behandlung starten");yield return 0;
        Must(V.Busy&&Panel=="","Behandlung läuft im Hof");
        Settle();
        Must(V.Game.ExactMoisture(V.F.Find(cases[1].Id)!)>wet&&V.Habit(PlantTriage.Key) is {Changed:1},"Beet gegossen und gemerkt");

        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;
        foreach(int frame in Plan("Beetprognose prüfen"))yield return frame;
        Must(Ui.Proposal!.Selected=="water"&&Ui.HasAction("Gießrunde starten")&&Ui.HasAction("Wählen calm"),"Vorsorge vorgeschlagen");
        Hit("Gießrunde starten");yield return 0;
        Must(V.Busy,"Gießrunde läuft");
        Settle();
        Must(V.Outlook().All(b=>!b.Stalls)&&V.Habit(SiteOutlook.Key) is {Followed:1},"Alle Beete versorgt");

        // In the mode Entscheidung the model selects among the verified tours. The player confirms.
        Must(V.ConfigureMind("logistics",new(Assistance.Decision)).Ok,"Logistik mit Modellwahl");
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;
        // Too little free memory: the request stays on the machine, the kernel's proposal remains and the window names the limit.
        Ui.UseLoad(new MachineLoad(.1,300));
        foreach(int frame in Plan("Verkaufstour planen"))yield return frame;
        Must(mind.Calls==2&&Ui.Proposal!.Selected==Ui.Proposal.State.Native&&
            Ui.PlanNote=="Arbeitsspeicher knapp · 300 MiB frei, Reserve 512 MiB · klassische Auswertung","Gesperrte Anfrage nennt die Grenze · "+Ui.PlanNote);
        Hit("Lokales Modell");yield return 0;
        Must(Ui.GateText=="Jetzt gesperrt   ·   Arbeitsspeicher knapp · 300 MiB frei, Reserve 512 MiB","Lastprüfung gesperrt · "+Ui.GateText);
        Ui.UseLoad(new MachineLoad(.1,4096,512,.1));
        Hit("Tagesplanung");yield return 0;
        var cash=V.F.Money;int stock=V.Stock;
        foreach(int frame in Plan("Verkaufstour planen"))yield return frame;
        var tour=Ui.Proposal!;
        string wish=tour.State.Options.Any(o=>o.Id=="deadline")?"deadline":tour.State.Options[0].Id;
        Must(mind.Calls==3&&tour.State.Options.Count>=2&&tour.Selected==wish&&Ui.HasAction("Tour starten")&&
            tour.State.Options.Where(o=>o.Id!=wish).All(o=>Ui.HasAction("Wählen "+o.Id))&&!Ui.HasAction("Tour Person"),
            "Modell wählt unter den geprüften Touren, Mira ohne Schicht gesperrt");
        decimal quoted=tour.Pick!.Total;
        Must(V.F.Money==cash&&V.Stock==stock,"Vergleich bucht nichts");
        Hit("Tour starten");yield return 0;
        Must(V.Busy&&V.Brain.Trail[^1] is {Action:DispatchPlanner.Key,Source:ReplyKind.Local,Changed:false} line&&line.Choice==wish,"Tour unterwegs, Protokoll nennt das Modell");
        var trail=V.Brain.Trail.ToArray();
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();
        Must(V.F.Money==cash+quoted&&V.Stock<stock,"Erlös wie zugesagt nach dem Laden");
        Must(V.Habit(DispatchPlanner.Key) is {Followed:1}&&V.Neighbours.Count==3&&V.S.Intelligence!.Demand is {Final:true}&&V.Brain.Trail.SequenceEqual(trail),
            "Gedächtnis, Tagesentscheide und Protokoll im Spielstand");
        for(int i=0;i<30;i++)yield return 0;
        Must(mind.Calls==3,"Nach dem Laden keine zweite Rückfrage");

        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;
        foreach(int frame in Plan("Hofrat fragen"))yield return frame;
        string topic=Ui.Proposal!.Selected;
        cash=V.F.Money;
        Hit("Hinweis öffnen");yield return 0;
        Must(V.F.Money==cash&&!V.Busy&&V.Brain.Trail[^1] is {Action:SituationAdvice.Key} advice&&advice.Choice==topic,"Hinweis bucht nichts und führt weiter");

        // The household answers through the model: not today.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Gespräche");yield return 0;
        Choose("memory.actor",who-2);yield return 0;
        Must(Ui.HasAction("Um Aussprache bitten"),"Aussprache möglich");
        cash=V.F.Money;
        Hit("Um Aussprache bitten");yield return 0;
        for(int i=0;i<600&&Ui.AmendsPending;i++)yield return 0;
        yield return 0;
        Must(mind.Calls==4&&V.Experience(who) is {Promise:false,Goodwill:0} memory&&memory.Talked==V.F.Day&&V.F.Money==cash&&
            V.Brain.Trail[^1] is {Action:Reconciliation.Key,Choice:"later",Source:ReplyKind.Local},"Haushalt vertagt über das Modell");
        Must(!Ui.HasAction("Um Aussprache bitten"),"Ein Gespräch je Tag");

        // Memory: one habit can be forgotten, everything else stays.
        Hit("Talgeschehen");yield return 0;
        Must(Ui.HasAction("Gewohnheit vergessen "+PlantTriage.Key)&&Ui.HasAction("Gewohnheiten blättern")&&V.Habits.Count==4,"Gewohnheiten sichtbar");
        Hit("Gewohnheit vergessen "+PlantTriage.Key);yield return 0;
        Must(V.Habit(PlantTriage.Key)!=null,"Erst nach Bestätigung");
        Hit("Gewohnheit vergessen "+PlantTriage.Key);yield return 0;
        Must(V.Habit(PlantTriage.Key)==null&&V.Habits.Count==3&&!Ui.HasAction("Gewohnheiten blättern")&&
            Ui.HasAction("Gewohnheit vergessen "+DispatchPlanner.Key),"Eine Gewohnheit vergessen");
        Hit("Zum Spielmenü");yield return 0;Open("");Ui.EndProbe();
        GD.Print($"OK KI-MODULE 3D · Einstellungen für Economy, World, Social und Advisor, Lastprüfung im Gerätefenster mit Sperrgrund, Kernentscheid am Morgen, {mind.Calls} Modellantworten, Tagesnachfrage zurückgenommen, Pflanzensprechstunde, Beetprognose, Verkaufstour {Euro.Show(quoted)} nach Laden, Protokoll nach dem Laden erhalten, Hofrat, Aussprache vertagt, Gewohnheit vergessen");
    }
}
