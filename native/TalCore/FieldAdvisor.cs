using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Read adapters never create a farm command. Only the farm owner can inspect operational data.
internal sealed class FieldAdvisor : IBloomAdapter  // ↳ Definiert die Klasse FieldAdvisor mit IBloomAdapter
{  // ↳ Beginn von FieldAdvisor
    public ActionSpec Spec {get;}  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
    readonly Func<Valley,string> read;  // ↳ Legt read vom Typ Func<Valley,string> an
    FieldAdvisor(string module,Pulse pulse,Func<Valley,string> query,string[] depends){  // ↳ Initialisiert eine Instanz von FieldAdvisor
        var m=BloomDirectory.Modules[module];  // ↳ Initialisiert m mit BloomDirectory.Modules[module]
        Spec=new(module+".inspect",module,pulse,Authority.Read,m.Inputs,"Keine Buchung",m.Purpose,m.Boundary,"Hofansicht, nur lesen",depends);  // ↳ Setzt Spec auf eine neue Instanz mit (module+".inspect",module,pulse,Authority…
        read=query;  // ↳ Setzt read auf query
    }  // ↳ Ende von FieldAdvisor
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor!=0)return Snapshot.Refuse("Nur für die Hofleitung.","Eigenes Wissen verwenden.");  // ↳ Liefert Snapshot.Refuse("Nur für die Hofleitung."…, falls i.Actor!=0
        var report=read(v);  // ↳ Initialisiert report mit read(v)
        return new(report,"",report,[new("inspect",Spec.Benefit)],"inspect",Spec.Risk,BloomDirectory.Modules[Spec.Module].Decision);  // ↳ Liefert eine neue Instanz mit (report,"",report,[new("inspect",Spec…
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote note)=>i.Actor==0&&note.Id=="inspect"?Result.Yes("Auskunft."):Result.No("Keine Einsicht.");  // ↳ Check liefert je nach i.Actor==0&&note.Id=… entweder Result.Yes… oder Result.No("Keine…
    public Result Execute(Valley v,Intention i,OptionNote note)=>Result.No("Keine Aktion für eine Auskunft.");  // ↳ Execute liefert Result.No("Keine Aktion für eine Auskunft…

    internal static void Register(ActionDirectory registry){  // ↳ Definiert die Aktion Register
        void Add(string module,Pulse trigger,Func<Valley,string> query,params string[] deps)  // ↳ Definiert die lokale Funktion Add
            =>registry.Register(new FieldAdvisor(module,trigger,query,deps));  // ↳ Bestimmt das Ergebnis aus registry.Register(new FieldAdvisor(module…
        Add("engine",Pulse.NewDay,v=>$"Tag {v.F.Day} · {(int)v.F.Minutes/60:00}:{(int)v.F.Minutes%60:00} Uhr");  // ↳ Ruft Add auf
        Add("objects",Pulse.Open,v=>$"{Measures.Count(v.S.Sites.Count(s=>s.Owner==0),"eigenes Objekt","eigene Objekte")} · {Measures.Count(v.S.Sites.Count(s=>s.Owner==0&&s.Kind=="stand"),"Hofstand","Hofstände")}.");  // ↳ Eigene Objekte und Hofstände, eins in der Einzahl.
        Add("botany",Pulse.Condition,v=>!v.Policy("health").CanRead?"Pflanzengesundheit ist aus. Schalte sie unter Bereiche ein oder pflege das Beet von Hand.":  // ↳ Die Vorschau darf den abgeschalteten Befund nicht ausgeben.
            v.PlantAdvice() is {} p?p.Title+". "+p.Action:"Der Pflanzenrat meldet derzeit keinen dringenden Pflegefall.","climate");  // ↳ Eigene Handpflege bleibt unabhängig.
        Add("health",Pulse.NewDay,v=>v.PlantAdvice()?.Cause??"Kein akuter Befall im Pflanzenrat.","botany");  // ↳ Ruft Add auf
        Add("lifecycle",Pulse.NewDay,v=>$"{Measures.Count(v.F.Tiles.Count(t=>t.Crop!=""&&t.Ready),"Beet","Beete")} erntereif. Vor der Ernte Transport und Lager prüfen.","trace");  // ↳ Erntereife Beete, eins in der Einzahl.
        Add("resources",Pulse.NewDay,v=>$"{v.S.Water.Well:0.##} l im Brunnen · {v.S.Water.Can:0.##} l in der Kanne.");  // ↳ Ruft Add auf
        Add("production",Pulse.Stock,v=>$"{Measures.Count(v.S.Workshops.Count,"Werkstatt","Werkstätten")}. Für Rezepte nur freie Zutaten verwenden.","trace");  // ↳ Werkstätten, eine in der Einzahl.
        Add("quality",Pulse.Stock,v=>$"{v.S.Lots.Where(l=>l.HeldSince!=0).Sum(l=>l.N)} Stück gesperrt. Chargenprüfung vor der Freigabe.");  // ↳ Ruft Add auf
        Add("trace",Pulse.Delivered,Trace,"quality");  // ↳ Chargen und heute ablaufende Stücke aus Trace.
        Add("finance",Pulse.Delivered,v=>v.CreditWarning(true)??$"Kasse {Euro.Show(v.F.Money)} · nächste Rate {Euro.Show(v.RequiredCash)}.","market");  // ↳ Ruft Add auf
        Add("analytics",Pulse.NewDay,v=>$"{Measures.Count(v.F.Reports.Count,"Tagesbericht","Tagesberichte")} vorhanden · {v.Stock} von {v.Capacity} Lagerplätzen belegt.");  // ↳ Tagesberichte, einer in der Einzahl.
        Add("workforce",Pulse.Accepted,v=>v.Shift?$"Mira ist im Dienst. {Measures.Count(v.S.Trips,"Tour","Touren")} heute.":"Mira hat heute keine Schicht.");  // ↳ Touren des Tages, eine in der Einzahl.
        Add("priority",Pulse.Open,v=>$"Aufträge am Hof · {v.Player.Jobs.Count} eigene, {v.Helper.Jobs.Count} bei Mira.");  // ↳ Ruft Add auf
        Add("logistics",Pulse.Accepted,v=>v.S.Intelligence?.Pending is {} e?$"{e.Count} Stück für {v.S.People[e.Actor].Name} unterwegs. Zahlung erst bei Übergabe.":  // ↳ Ruft Add auf
            $"Traglast {v.LoadLimit} Stück · {Measures.Count(v.Capacity-v.Stock,"freier Platz","freie Plätze")}.","trace","workforce");  // ↳ Freie Lagerplätze, einer in der Einzahl.
        Add("climate",Pulse.NewDay,v=>$"Heute {Valley.Content.Weather[v.F.Weather]} · morgen voraussichtlich {Valley.Content.Weather[v.F.Forecast]}.");  // ↳ Ruft Add auf
        Add("population",Pulse.NewDay,v=>$"{Measures.Count(v.S.Flocks.Sum(f=>f.Birds.Count),"Tier","Tiere")}. {Measures.Count(v.S.Flocks.Count(f=>f.Feed<f.Need||f.Water<f.Need),"Stall","Ställe")} mit knappen Rationen.");  // ↳ Tiere und Ställe, eins in der Einzahl.
        Add("machines",Pulse.Open,v=>$"Du kannst {v.TransportLimit(false)} Stück tragen. Mira schafft {v.TransportLimit(true)} pro Weg.");  // ↳ Ruft Add auf
        Add("memory",Pulse.Delivered,v=>$"{Measures.Count(v.S.Intelligence?.Actors.Values.Sum(m=>m.Recent.Count)??0,"Gespräch","Gespräche")} im Kurzzeitverlauf. Auswertung je Haushalt.");  // ↳ Gespräche, eins in der Einzahl.
        Add("risk",Pulse.NewDay,v=>v.Counsel().FirstOrDefault() is {} a?a.Title+" · "+a.Action:"Zurzeit keine aktiven Warnungen im Hofrat.","finance","trace","botany");  // ↳ Ruft Add auf
        Add("validation",Pulse.Open,v=>$"Version {BloomDirectory.Protocol} · {ActionDirectory.Standard.Count} registrierte Funktionen. Jede Zusage wird erneut geprüft.");  // ↳ Ruft Add auf
        Add("dynamics",Pulse.Open,v=>$"{Measures.Count(v.Brain.Events.Count,"Ereignis","Ereignisse")} im laufenden Hofbesuch.");  // ↳ Ereignisse, eins in der Einzahl.
        Add("recycling",Pulse.NewDay,v=>$"{Measures.Count(v.S.Spoiled,"verdorbenes Stück","verdorbene Stücke")} bisher. Freie Reste am Komposter prüfen.");  // ↳ Verdorbene Stücke, eins in der Einzahl.
        Add("chains",Pulse.Delivered,v=>$"{v.Stock} von {v.Capacity} Lagerplätzen belegt. Kasse {Euro.Show(v.F.Money)}. Offene Zusagen sind kein Erlös.","market","logistics","finance");  // ↳ Ruft Add auf
        registry.Register(new NurseAction());  // ↳ Ruft registry.Register mit new NurseAction() auf
        registry.Register(new PlantConsult());  // ↳ Ruft registry.Register mit new PlantConsult() auf
        registry.Register(new CreativeSeat());  // ↳ Ruft registry.Register mit new CreativeSeat() auf
        registry.Register(new PriorityAdvice());  // ↳ Ruft registry.Register mit new PriorityAdvice() auf
    }  // ↳ Ende von Register
    // Chargen und die Stücke, deren Haltbarkeit heute endet. Eine Charge und ein Stück stehen in der Einzahl (BP-105.06).
    static string Trace(Valley v){  // ↳ Auskunft der Rückverfolgung.
        int due=v.S.Lots.Where(l=>l.Until==v.F.Day).Sum(l=>l.N);  // ↳ Stücke aller Chargen, die heute ablaufen.
        return $"{Measures.Count(v.S.Lots.Count,"Charge","Chargen")}. {due} Stück {Measures.Verb(due,"läuft","laufen")} heute ab.";  // ↳ Etwa „1 Charge. 1 Stück läuft heute ab.“
    }  // ↳ Ende von Trace
    internal static void React(Valley v,WorldEvent e){  // ↳ Definiert die Aktion React
        if(v.S.Intelligence==null)return;  // ↳ Beendet den Aufruf, falls v.S.Intelligence==null
        foreach(var (module,policy) in v.S.Intelligence.Policies){  // ↳ Setzt React fort
            if(policy.Mode<Assistance.Analysis)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls policy.Mode<Assistance.Analysis
            foreach(var spec in ActionDirectory.Standard.Select(module,e.Kind,policy.Strength)){  // ↳ Verarbeitet jedes spec aus ActionDirectory.Standard.Select(module,e…
                if(spec.Right==Authority.Read)v.Brain.Schedule(spec,e,policy);  // ↳ Ruft v.Brain.Schedule auf, falls spec.Right==Authority.Read
            }  // ↳ Ende von Schleife über ActionDirectory.Standard…
        }  // ↳ Ende von React
    }  // ↳ Ende von React
}  // ↳ Ende von FieldAdvisor
public sealed partial class BloomHub  // ↳ Definiert die Klasse BloomHub
{  // ↳ Beginn von BloomHub
    readonly Dictionary<string,(ActionSpec Spec,int Minute)> queue=[];  // ↳ Initialisiert queue mit []
    readonly Dictionary<string,(int At,string Text)> notices=[];  // ↳ Initialisiert notices mit []
    CancellationTokenSource? adviceRights;  // ↳ Alle lokalen Anfragen dieses Hofs teilen die Freigabe der aktuellen Einstellungsrevision.
    internal void ClearAdvice(){  // ↳ Eine geänderte Moduleinstellung entwertet die bisherigen Tickets des Hofs.
        queue.Clear();notices.Clear();  // ↳ Entfernt die ausstehenden Hinweise der bisherigen Einstellung.
        using var previous=adviceRights;  // ↳ Gibt die alte Quelle nach der Benachrichtigung wieder frei.
        adviceRights=null;  // ↳ Nur eine neue Anfrage kann eine frische Freigabe erhalten.
        previous?.Cancel();  // ↳ Stoppt laufende Anfragen und nimmt wartende Fragen vor dem Versand zurück.
    }  // ↳ Ende des Widerrufs.
    public int Queued=>queue.Count;  // ↳ Queued liefert queue.Count
    int Minute=>unchecked(world.F.Day*1440+(int)world.F.Minutes);  // ↳ Minute liefert unchecked(world.F.Day*1440+(int)world.F…
    internal void Schedule(ActionSpec s,WorldEvent e,ModulePolicy p){  // ↳ Definiert die Aktion Schedule
        if(!notices.TryGetValue(s.Id,out var n)||Minute-n.At>=p.Interval)queue[s.Id]=(s,Minute);  // ↳ Setzt queue[s.Id] auf (s,Minute), falls !notices.TryGetValue(s.Id,out var n…
    }  // ↳ Ende von Schedule
    public string? Notice(string module)=>notices.TryGetValue(module+".inspect",out var last)?last.Text:null;  // ↳ Notice liefert je nach notices.TryGetValue… entweder last.Text oder null
    public int ProcessNotices(int limit=2){  // ↳ Definiert ProcessNotices mit Rückgabetyp int
        int count=0;  // ↳ Initialisiert count mit 0
        foreach(var slot in queue.Values.OrderByDescending(q=>q.Spec.Priority).ThenBy(q=>q.Minute)  // ↳ Verarbeitet jedes slot aus queue.Values.OrderByDescending(q=>q.Spec…
            .ThenBy(q=>q.Spec.Id,StringComparer.Ordinal).Take(Math.Clamp(limit,0,8)).ToArray()){  // ↳ Ergänzt die Argumente von queue.Values.OrderByDescendi…
            var spec=slot.Spec;queue.Remove(spec.Id);  // ↳ Initialisiert spec mit slot.Spec
            if(world.Policy(spec.Module).Mode<Assistance.Analysis)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls world.Policy(spec.Module)…
            var report=catalog.Find(spec.Id)?.Read(world,new(spec.Id,0));  // ↳ Initialisiert report mit catalog.Find(spec.Id)?.Read(world,new(spec…
            if(report is {Block:""}){notices[spec.Id]=(Minute,report.Condition);count++;}  // ↳ Führt den Zweig aus, wenn report is {Block:""}
        }  // ↳ Ende von Schleife über queue.Values.OrderByDescendi…
        return count;  // ↳ Liefert count
    }  // ↳ Ende von ProcessNotices
}  // ↳ Ende von BloomHub
internal sealed class NurseAction:IBloomAdapter  // ↳ Definiert die Klasse NurseAction mit IBloomAdapter
{  // ↳ Beginn von NurseAction
    public ActionSpec Spec {get;}=new("botany.nurse","botany",Pulse.Condition,Authority.Dispatch,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Eigenes Beet mit Befall, Hände frei","Fußweg und Pflegezeit","Befall mindern","Narben bleiben","CanTend und Order",["health","workforce","logistics"],Priority:7);  // ↳ Derselbe Auftragsweg wie im Pflegeplan.
    static Result Ready(Valley v,Intention i){  // ↳ Definiert Ready mit Rückgabetyp Result
        if(!v.Policy("health").CanRead)return Result.No("Pflanzengesundheit ist ausgeschaltet.");  // ↳ Auch der Kurzweg braucht denselben Befund wie die Pflanzensprechstunde.
        if(!v.Policy("logistics").CanOrder)return Result.No("Bloom Logistics erlaubt keine Aufträge.");  // ↳ Der Schnellzugriff darf die gesperrte Pflegeplanung nicht umgehen.
        if(i.Actor!=0||v.By(i.Site) is not {Owner:0} target||v.Player.Jobs.Count>0)  // ↳ Liefert Result.No("Eigenes Beet wählen und…, falls i.Actor!=0||v.By(i.Site) is not…
            return Result.No("Eigenes Beet wählen und laufenden Auftrag beenden.");  // ↳ Liefert Result.No("Eigenes Beet wählen und…
        return v.CanTend("nurse",Valley.CentreOf(target));  // ↳ Liefert v.CanTend("nurse",Valley.CentreOf(target))
    }  // ↳ Ende von Ready
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        var status=Ready(v,i);  // ↳ Initialisiert status mit Ready(v,i)
        if(!status.Ok)return Snapshot.Refuse(status.Message,"Vegetation und Pflanzenverlauf prüfen.");  // ↳ Liefert Snapshot.Refuse(status.Message,"Vegetation…, falls !status.Ok
        return new(status.Message,"",i.Site.ToString(),[new("nurse","Pflanzen pflegen")],"nurse",Spec.Benefit,Spec.Cost);  // ↳ Liefert eine neue Instanz mit (status.Message,"",i.Site.ToString(),[new…
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote choice)=>Ready(v,i);  // ↳ Check liefert Ready(v,i)
    public Result Execute(Valley v,Intention i,OptionNote choice)=>v.Order("nurse",Valley.CentreOf(v.By(i.Site)!));  // ↳ Execute liefert v.Order("nurse",Valley.CentreOf(v.By(i…
}  // ↳ Ende von NurseAction
