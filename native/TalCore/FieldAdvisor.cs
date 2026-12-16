using Bloom;
namespace Tal;

// Read adapters never create a farm command. Only the farm owner can inspect operational data.
internal sealed class FieldAdvisor : IBloomAdapter
{
    public ActionSpec Spec {get;}
    readonly Func<Valley,string> read;
    FieldAdvisor(string module,Pulse pulse,Func<Valley,string> query,string[] depends){
        var m=BloomDirectory.Modules[module];
        Spec=new(module+".inspect",module,pulse,Authority.Read,m.Inputs,"Keine Buchung",m.Purpose,m.Boundary,"Hofansicht, nur lesen",depends);
        read=query;
    }
    public Snapshot Read(Valley v,Intention i){
        if(i.Actor!=0)return Snapshot.Refuse("Nur für die Hofleitung.","Eigenes Wissen verwenden.");
        var report=read(v);
        return new(report,"",report,[new("inspect",Spec.Benefit)],"inspect",Spec.Risk,BloomDirectory.Modules[Spec.Module].Decision);
    }
    public Result Check(Valley v,Intention i,OptionNote note)=>i.Actor==0&&note.Id=="inspect"?Result.Yes("Auskunft."):Result.No("Keine Einsicht.");
    public Result Execute(Valley v,Intention i,OptionNote note)=>Result.No("Keine Aktion für eine Auskunft.");

    internal static void Register(ActionDirectory registry){
        void Add(string module,Pulse trigger,Func<Valley,string> query,params string[] deps)
            =>registry.Register(new FieldAdvisor(module,trigger,query,deps));
        Add("engine",Pulse.NewDay,v=>$"Tag {v.F.Day} · {(int)v.F.Minutes/60:00}:{(int)v.F.Minutes%60:00} Uhr");
        Add("objects",Pulse.Open,v=>$"{v.S.Sites.Count(s=>s.Owner==0)} eigene Objekte · {v.S.Sites.Count(s=>s.Owner==0&&s.Kind=="stand")} Hofstände.");
        Add("botany",Pulse.Condition,v=>v.PlantAdvice() is {} p?p.Title+". "+p.Action:"Der Pflanzenrat meldet derzeit keinen dringenden Pflegefall.","climate");
        Add("health",Pulse.NewDay,v=>v.PlantAdvice()?.Cause??"Kein akuter Befall im Pflanzenrat.","botany");
        Add("lifecycle",Pulse.NewDay,v=>$"{v.F.Tiles.Count(t=>t.Crop!=""&&t.Ready)} Beete erntereif. Vor der Ernte Transport und Lager prüfen.","trace");
        Add("resources",Pulse.NewDay,v=>$"{v.S.Water.Well:0.##} l im Brunnen · {v.S.Water.Can:0.##} l in der Kanne.");
        Add("production",Pulse.Stock,v=>$"{v.S.Workshops.Count} Werkstätten. Für Rezepte nur freie Zutaten verwenden.","trace");
        Add("quality",Pulse.Stock,v=>$"{v.S.Lots.Where(l=>l.HeldSince!=0).Sum(l=>l.N)} Stück gesperrt. Chargenprüfung vor der Freigabe.");
        Add("trace",Pulse.Delivered,v=>$"{v.S.Lots.Count} Chargen. {v.S.Lots.Where(l=>l.Until==v.F.Day).Sum(l=>l.N)} Stück laufen heute ab.","quality");
        Add("finance",Pulse.Delivered,v=>v.CreditWarning(true)??$"Kasse {Euro.Show(v.F.Money)} · nächste Rate {Euro.Show(v.RequiredCash)}.","market");
        Add("analytics",Pulse.NewDay,v=>$"{v.F.Reports.Count} Tagesberichte vorhanden · {v.Stock} von {v.Capacity} Lagerplätzen belegt.");
        Add("workforce",Pulse.Accepted,v=>v.Shift?$"Mira ist im Dienst. {v.S.Trips} Touren heute.":"Mira hat heute keine Schicht.");
        Add("priority",Pulse.Open,v=>$"Aufträge am Hof · {v.Player.Jobs.Count} eigene, {v.Helper.Jobs.Count} bei Mira.");
        Add("logistics",Pulse.Accepted,v=>v.S.Intelligence?.Pending is {} e?$"{e.Count} Stück für {v.S.People[e.Actor].Name} unterwegs. Zahlung erst bei Übergabe.":
            $"Traglast {v.LoadLimit} Stück · {v.Capacity-v.Stock} freie Plätze.","trace","workforce");
        Add("climate",Pulse.NewDay,v=>$"Heute {Valley.Content.Weather[v.F.Weather]} · morgen voraussichtlich {Valley.Content.Weather[v.F.Forecast]}.");
        Add("population",Pulse.NewDay,v=>$"{v.S.Flocks.Sum(f=>f.Birds.Count)} Tiere. {v.S.Flocks.Count(f=>f.Feed<f.Need||f.Water<f.Need)} Ställe mit knappen Rationen.");
        Add("machines",Pulse.Open,v=>$"Du kannst {v.TransportLimit(false)} Stück tragen. Mira schafft {v.TransportLimit(true)} pro Weg.");
        Add("memory",Pulse.Delivered,v=>$"{v.S.Intelligence?.Actors.Values.Sum(m=>m.Recent.Count)??0} Gespräche im Kurzzeitverlauf. Auswertung je Haushalt.");
        Add("risk",Pulse.NewDay,v=>v.Counsel().FirstOrDefault() is {} a?a.Title+" · "+a.Action:"Zurzeit keine aktiven Warnungen im Hofrat.","finance","trace","botany");
        Add("validation",Pulse.Open,v=>$"Version {BloomDirectory.Protocol} · {ActionDirectory.Standard.Count} registrierte Funktionen. Jede Zusage wird erneut geprüft.");
        Add("dynamics",Pulse.Open,v=>$"{v.Brain.Events.Count} Ereignisse im laufenden Hofbesuch.");
        Add("recycling",Pulse.NewDay,v=>$"{v.S.Spoiled} verdorbene Stücke bisher. Freie Reste am Komposter prüfen.");
        Add("chains",Pulse.Delivered,v=>$"{v.Stock} von {v.Capacity} Lagerplätzen belegt. Kasse {Euro.Show(v.F.Money)}. Offene Zusagen sind kein Erlös.","market","logistics","finance");
        registry.Register(new NurseAction());
        registry.Register(new PlantConsult());
        registry.Register(new CreativeSeat());
        registry.Register(new PriorityAdvice());
    }
    internal static void React(Valley v,WorldEvent e){
        if(v.S.Intelligence==null)return;
        foreach(var (module,policy) in v.S.Intelligence.Policies){
            if(policy.Mode<Assistance.Analysis)continue;
            foreach(var spec in ActionDirectory.Standard.Select(module,e.Kind,policy.Strength)){
                if(spec.Right==Authority.Read)v.Brain.Schedule(spec,e,policy);
            }
        }
    }
}
public sealed partial class BloomHub
{
    readonly Dictionary<string,(ActionSpec Spec,int Minute)> queue=[];
    readonly Dictionary<string,(int At,string Text)> notices=[];
    internal void ClearAdvice(){queue.Clear();notices.Clear();}
    public int Queued=>queue.Count;
    int Minute=>unchecked(world.F.Day*1440+(int)world.F.Minutes);
    internal void Schedule(ActionSpec s,WorldEvent e,ModulePolicy p){
        if(!notices.TryGetValue(s.Id,out var n)||Minute-n.At>=p.Interval)queue[s.Id]=(s,Minute);
    }
    public string? Notice(string module)=>notices.TryGetValue(module+".inspect",out var last)?last.Text:null;
    public int ProcessNotices(int limit=2){
        int count=0;
        foreach(var slot in queue.Values.OrderByDescending(q=>q.Spec.Priority).ThenBy(q=>q.Minute)
            .ThenBy(q=>q.Spec.Id,StringComparer.Ordinal).Take(Math.Clamp(limit,0,8)).ToArray()){
            var spec=slot.Spec;queue.Remove(spec.Id);
            if(world.Policy(spec.Module).Mode<Assistance.Analysis)continue;
            var report=catalog.Find(spec.Id)?.Read(world,new(spec.Id,0));
            if(report is {Block:""}){notices[spec.Id]=(Minute,report.Condition);count++;}
        }
        return count;
    }
}
internal sealed class NurseAction:IBloomAdapter
{
    public ActionSpec Spec {get;}=new("botany.nurse","botany",Pulse.Condition,Authority.Dispatch,
        "Eigenes Beet mit Befall, Hände frei","Fußweg und Pflegezeit","Befall mindern","Narben bleiben","CanTend und Order",["health","workforce"],Priority:7);
    static Result Ready(Valley v,Intention i){
        if(i.Actor!=0||v.By(i.Site) is not {Owner:0} target||v.Player.Jobs.Count>0)
            return Result.No("Eigenes Beet wählen und laufenden Auftrag beenden.");
        return v.CanTend("nurse",Valley.CentreOf(target));
    }
    public Snapshot Read(Valley v,Intention i){
        var status=Ready(v,i);
        if(!status.Ok)return Snapshot.Refuse(status.Message,"Vegetation und Pflanzenverlauf prüfen.");
        return new(status.Message,"",i.Site.ToString(),[new("nurse","Pflanzen pflegen")],"nurse",Spec.Benefit,Spec.Cost);
    }
    public Result Check(Valley v,Intention i,OptionNote choice)=>Ready(v,i);
    public Result Execute(Valley v,Intention i,OptionNote choice)=>v.Order("nurse",Valley.CentreOf(v.By(i.Site)!));
}
