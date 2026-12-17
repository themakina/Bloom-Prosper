using System.Diagnostics;
using Bloom;
using Godot;
namespace Tal;

public partial class Main
{
    // `--tal-modell=<Port>:<Modellname>` names a llama.cpp server on 127.0.0.1 that the tester has started.
    static (int Port,string Name)? LiveModel(){
        const string key="--tal-modell=";
        if(OS.GetCmdlineUserArgs().FirstOrDefault(a=>a.StartsWith(key,StringComparison.Ordinal)) is not {} arg)return null;
        var parts=arg[key.Length..].Split(':',2);
        if(parts.Length!=2||!int.TryParse(parts[0],out int port))throw new InvalidOperationException("--tal-modell=<Port>:<Modellname>");
        return (port,parts[1]);
    }

    // The game's own windows against a real local language model: the device profile is entered and
    // saved in the window, every request leaves through the game's HTTP client and its queue.
    // No answer is scripted. Every valid choice and every fallback to the kernel rule passes,
    // as long as the kernel's books, the protocol and the save agree with what was chosen.
    IEnumerable<int> MindLiveChecks(int port,string name){
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");
        phase="KI-Echtmodell";
        Open("");LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand");
        int stall=V.S.Sites.Single(x=>x.Kind=="stand").Id;
        foreach(int x in new[]{0,2,4})Must(V.Order("hoe",new(x,0)).Ok,"Beet");
        Drain();
        foreach(var bed in V.F.Tiles)Must(V.Order("sow",V.By(bed.Id)!.At,"radish").Ok,"Aussaat");
        Drain();
        Stock("apple",4);Stock("radish",3);

        // The device profile through the window. It is a file of this device, never part of a save.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Lokales Modell");yield return 0;
        Must(!Ui.Endpoint.Enabled&&!Ui.Widget<CheckButton>("model.enabled").ButtonPressed,"Lokal nur auf Wunsch");
        string[] known=["qwen4-35b-a3b","gemma-4-12b-it","gemma-4-e2b-it"];
        int profile=Array.IndexOf(known,name);
        Choose("model.profile",profile<0?known.Length:profile);yield return 0;
        if(profile<0){
            var edit=Ui.Widget<LineEdit>("model.name");
            edit.Text=name;edit.EmitSignal(LineEdit.SignalName.TextChanged,name);yield return 0;
        }
        Ui.Widget<SpinBox>("model.port.number").Value=port;yield return 0;
        Ui.Widget<CheckButton>("model.enabled").ButtonPressed=true;yield return 0;
        Must(!Ui.Endpoint.Enabled,"Ohne Speichern bleibt das Modell aus");
        Hit("Geräteprofil speichern");yield return 0;
        string file=System.IO.Path.Combine(QaDir,"KI.json");
        Must(Ui.Endpoint is {Enabled:true,Seconds:60} saved&&saved.Port==port&&saved.Name==name&&System.IO.File.Exists(file),"Geräteprofil gespeichert");
        // What the load guard of the game measures on this machine while the model is loaded.
        yield return 0;
        string gate=Ui.GateText;
        Must(gate.StartsWith("Jetzt möglich",StringComparison.Ordinal)||gate.StartsWith("Jetzt gesperrt",StringComparison.Ordinal),"Lastprüfung im Gerätefenster · "+gate);

        // Modes: the valley decides every day by itself, the farm's comparisons and the household let the model choose.
        Hit("Bereiche");yield return 0;
        foreach(string id in new[]{"economy","world"}){
            foreach(int frame in Module(BloomDirectory.Modules[id].Name,id))yield return frame;
            Choose("mind.mode",2);yield return 0;
            Must(V.Policy(id).Mode==Assistance.Autonomous,"Täglich automatisch "+id);
        }
        foreach(string id in new[]{"relations","logistics","climate","botany","advisor","dynamics"}){
            foreach(int frame in Module(BloomDirectory.Modules[id].Name,id))yield return frame;
            Choose("mind.mode",3);yield return 0;
            Must(V.Policy(id) is {Mode:Assistance.Decision,Permission:Authority.Dispatch},"Entscheidung "+id);
        }
        Hit("Zum Spielmenü");yield return 0;Open("");yield return 0;

        List<double> seconds=[];
        int asked=0,local=0,changed=0;
        List<string> fallen=[];
        // Frames keep running while the model computes. The wait is bounded by the wall clock,
        // well beyond the 60 s after which the game falls back by itself.
        IEnumerable<int> Await(Func<bool> pending,string what){
            var watch=Stopwatch.StartNew();
            while(pending()){
                Must(watch.Elapsed.TotalSeconds<90,what+" · keine Antwort nach 90 s");
                OS.DelayMsec(16);yield return 0;
            }
            seconds.Add(watch.Elapsed.TotalSeconds);asked++;
            yield return 0;
        }
        void Count(Decision line,bool model,string what,string why=""){
            Must(model==(line.Source==ReplyKind.Local),what+" · Quelle im Protokoll "+line.Source);
            if(!model){fallen.Add(why==""?what:what+": "+why);return;}
            local++;
            if(line.Changed)changed++;
        }

        // Daybreak: the kernel decides at once, the model may revise each decision once while the game goes on.
        Must(V.DemandToday==null&&V.Neighbours.Count==0,"Am ersten Tag ruht die Welt");
        Must(V.Finish().Ok,"Tageswechsel");
        Must(V.DemandToday!=null&&V.Neighbours.Count==3&&V.Neighbours.Count(f=>f.Plan!=null)==1&&V.Brain.Trail.Count==2,"Kern entscheidet am Morgen");
        var dawn=Stopwatch.StartNew();
        int daily=0,calm=0;
        bool was=false;
        while(calm<4){
            Must(dawn.Elapsed.TotalSeconds<200,"Tagesentscheide ohne Ende · "+Ui.DailyNote);
            bool now=Ui.DailyPending;
            if(now&&!was)daily++;
            was=now;calm=now?0:calm+1;
            if(now)OS.DelayMsec(16);
            yield return 0;
        }
        double dawnSeconds=dawn.Elapsed.TotalSeconds;
        Must(daily==2,"Zwei Rückfragen am Morgen · "+daily+" · "+Ui.DailyNote);
        asked+=2;
        var revised=V.Brain.Trail.Skip(2).ToArray();
        foreach(var line in revised){
            Count(line,true,line.Action);
            if(line.Action==DemandPulse.Key)Must(V.S.Intelligence!.Demand is {Final:true} focus&&focus.Item==line.Choice&&
                (V.DemandToday?.Item??DemandFocus.None)==line.Choice,"Tagesnachfrage folgt der Antwort");
            else Must(line.Action==NeighbourSeason.Key&&(line.Choice==NeighbourSeason.Fallow?
                V.Neighbours.Count(f=>f.Plan==null&&f.Rest==V.F.Day)==1:V.Neighbours.Count(f=>f.Plan is {Final:true} plan&&plan.Crop==line.Choice)==1),
                "Nachbarbetrieb folgt der Antwort");
        }
        Must(revised.Select(d=>d.Action).Distinct().Count()==revised.Length,"Je Entscheidung höchstens eine Revision");
        for(int i=revised.Length;i<2;i++)fallen.Add("Tagesentscheid: "+Ui.DailyNote.Split("   ·   ")[^1]);
        for(int i=0;i<30;i++)yield return 0;
        Must(!Ui.DailyPending&&V.Brain.Trail.Count==2+revised.Length,"Nur eine Rückfrage je Entscheidung und Tag");

        int dry=3;
        foreach(var bed in V.F.Tiles){bed.Soil.Moisture=dry;dry+=10;}
        // A broken promise for the conversation later on.
        int who=V.Bids(stall,"apple",1,1,0).First(b=>b.Accepts).Person;
        var deal=V.Brain.Prepare(new(NeighbourBid.Key,who,stall,"apple",1,1,199m))!;
        Must(V.Brain.Commit(deal,deal.Selected).Ok,"Zusage");
        V.Advance(.2);V.Cancel();Settle();
        Must(V.BondWith(who) is {Strained:true},"Abbruch belastet das Verhältnis");

        // A comparison of the farm: the model selects among the verified alternatives, the player confirms.
        BloomTicket? ticket=null;
        string picked="";
        // The window stays open after some decisions and closes when somebody sets off.
        IEnumerable<int> Desk(string tab){
            if(!Ui.HasAction(tab)){Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;}
            Hit(tab);yield return 0;
        }
        IEnumerable<int> Decide(string label,string key,bool habit=true){
            foreach(int frame in Desk("Tagesplanung"))yield return frame;
            var cash=V.F.Money;int stock=V.Stock,lines=V.Brain.Trail.Count;
            Hit(label);yield return 0;
            foreach(int frame in Await(()=>Ui.PlanPending,label))yield return frame;
            Must(Ui.Proposal is {Available:true} offer&&offer.Spec.Id==key&&offer.State.Options.Count(o=>o.Id==offer.Selected)==1,
                label+" · "+Ui.Proposal?.State.Block+" · "+Ui.PlanNote);
            ticket=Ui.Proposal!;picked=ticket.Selected;
            string note=Ui.PlanNote;
            bool model=note.StartsWith("Lokales Modell wählt",StringComparison.Ordinal);
            Must(model||picked==ticket.State.Native,label+" · ohne Modell bleibt der Kernvorschlag · "+Ui.PlanNote);
            Must(V.F.Money==cash&&V.Stock==stock&&V.Brain.Trail.Count==lines,label+" · Vergleich bucht nichts");
            string go=Ui.ConfirmText;
            Must(go!=""&&Ui.HasAction(go),label+" · Bestätigung fehlt");
            Hit(go);yield return 0;
            Must(V.Brain.Trail.Count==lines+1&&V.Brain.Trail[^1] is {} line&&line.Action==key&&line.Choice==picked,label+" · Protokoll");
            Count(V.Brain.Trail[^1],model,label,note.Split(" · ")[0]);
            if(habit)Must(V.Habit(key) is {Total:1,Followed:1},label+" · Gewohnheit");
        }
        foreach(int frame in Decide("Pflanzensprechstunde",PlantTriage.Key))yield return frame;
        if(V.Busy){Must(Panel=="","Behandlung läuft im Hof");Settle();}
        foreach(int frame in Decide("Beetprognose prüfen",SiteOutlook.Key))yield return frame;
        string care=picked;
        if(V.Busy)Settle();
        Must(care!="water"||V.Outlook().All(b=>!b.Stalls),"Nach der Gießrunde bleibt kein Beet stehen");

        var before=V.F.Money;int goods=V.Stock;
        foreach(int frame in Decide("Verkaufstour planen",DispatchPlanner.Key))yield return frame;
        decimal quoted=ticket!.Pick!.Total;
        Must(V.Busy&&V.F.Money==before,"Tour unterwegs, noch nichts gebucht");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();
        Must(V.F.Money==before+quoted&&V.Stock<goods,"Erlös wie zugesagt nach dem Laden");
        Must(Ui.Endpoint is {Enabled:true} kept&&kept.Port==port&&kept.Name==name,"Geräteprofil unabhängig vom Spielstand");
        for(int i=0;i<30;i++)yield return 0;
        Must(!Ui.DailyPending,"Nach dem Laden keine zweite Rückfrage am selben Tag");

        before=V.F.Money;
        foreach(int frame in Decide("Hofrat fragen",SituationAdvice.Key))yield return frame;
        Must(V.F.Money==before&&!V.Busy,"Hinweis bucht nichts");
        foreach(int frame in Decide("Dorfleben planen","dynamics.outing",false))yield return frame;
        Must(V.DayPlan!=null&&V.F.Money==before,"Dorfleben übernommen");

        // The household answers through the model. Whatever it says, nothing is booked.
        foreach(int frame in Desk("Gespräche"))yield return frame;
        Choose("memory.actor",who-2);yield return 0;
        Must(Ui.HasAction("Um Aussprache bitten"),"Aussprache möglich");
        int entries=V.Brain.Trail.Count;
        Hit("Um Aussprache bitten");yield return 0;
        foreach(int frame in Await(()=>Ui.AmendsPending,"Aussprache"))yield return frame;
        Must(V.Brain.Trail.Count==entries+1&&V.Brain.Trail[^1] is {Action:Reconciliation.Key} talk&&V.Experience(who) is {} memory&&
            memory.Talked==V.F.Day&&V.F.Money==before,"Aussprache vermerkt, nichts gebucht");
        var answer=V.Brain.Trail[^1];
        Count(answer,answer.Source==ReplyKind.Local,"Aussprache");
        Must(!Ui.HasAction("Um Aussprache bitten"),"Ein Gespräch je Tag");

        // The player withdraws the release in the same window. The file of the device follows.
        Hit("Lokales Modell");yield return 0;
        Ui.Widget<CheckButton>("model.enabled").ButtonPressed=false;yield return 0;
        Hit("Geräteprofil speichern");yield return 0;
        Must(!Ui.Endpoint.Enabled&&System.IO.File.ReadAllText(file).Contains("\"Enabled\":false",StringComparison.Ordinal),"Freigabe zurückgenommen");
        Hit("Zum Spielmenü");yield return 0;Open("");
        var world=ValleyStore.Decode(ValleyStore.Encode(V));
        Must(world.F.Money==V.F.Money&&world.Brain.Trail.SequenceEqual(V.Brain.Trail)&&world.Brain.Trail[^1]==answer&&world.Habits.Count==V.Habits.Count,
            "Spielstand gültig, Protokoll mit dem Hof gespeichert");
        Ui.EndProbe();
        Must(local+fallen.Count==asked,$"Zählung · {local} + {fallen.Count} von {asked}");
        Must(local>=1,$"Keine der {asked} Anfragen hat das Modell beantwortet · {gate} · {string.Join(" | ",fallen.Distinct())}");
        var sorted=seconds.Order().ToArray();
        string F(double s)=>s.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture);
        GD.Print($"OK ECHTMODELL 3D · {name} · Port {port} · Geräteprofil im Fenster gespeichert und zurückgenommen · {gate.Replace("   ·   "," · ")} · {asked} Anfragen aus den Spielfenstern, "+
            $"{local} vom Modell beantwortet, {changed} anders als die Kernregel, {fallen.Count} Rückfall{(fallen.Count>0?" ("+string.Join(", ",fallen)+")":"")} · "+
            $"zwei Tagesentscheide in {F(dawnSeconds)} s neben dem laufenden Spiel · Vergleiche und Gespräch Median {F(sorted[sorted.Length/2])} s, Maximum {F(sorted[^1])} s · "+
            $"Beetprognose {care}, Verkaufstour {Euro.Show(quoted)} nach Laden, Aussprache {answer.Choice} · Kasse, Lager, Protokoll und Spielstand stimmen");
    }
}
