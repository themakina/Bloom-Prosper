using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Bloom Memory. Long-term memory of the player's own decisions: counts per kind of
// alternative, never amounts, people or places. Kept per farm and forgotten per decision.
public sealed class HabitMemory  // ↳ Definiert die Klasse HabitMemory
{  // ↳ Beginn von HabitMemory
    public Dictionary<string,int> Picks=[];  // ↳ Initialisiert Picks mit []
    public int Followed,Changed,Last;  // ↳ Legt Followed, Changed, Last vom Typ int an
    [JsonIgnore] public int Total=>Followed+Changed;  // ↳ Total liefert Followed+Changed
    // A habit needs three decisions and a clear majority.
    [JsonIgnore] public string? Preferred{get{  // ↳ Definiert die Eigenschaft Preferred vom Typ string?
        if(Total<3)return null;  // ↳ Liefert null, falls Total<3
        var top=Picks.MaxBy(x=>x.Value);  // ↳ Initialisiert top mit Picks.MaxBy(x=>x.Value)
        return top.Value*2>Total?top.Key:null;  // ↳ Liefert je nach top.Value*2>Total entweder top.Key oder null
    }}  // ↳ Ende von get
    internal bool Valid(int day)=>Picks is {Count:>0 and <=8}&&Picks.All(x=>BloomDirectory.Key(x.Key)&&x.Value is >=1 and <=1_000_000)&&  // ↳ Valid liefert Picks is {Count:>0 and <=8}&&Picks.All(x…
        Followed>=0&&Changed>=0&&Followed+(long)Changed==Picks.Values.Sum(n=>(long)n)&&Last>=1&&Last<=day;  // ↳ Verknüpft die Teilausdrücke mit >=
}  // ↳ Ende von HabitMemory

// One line of the decision log. Source names who made the committed proposal, Changed marks
// an alternative the player picked instead. The latest lines are kept with the farm.
public sealed record Decision(int Day,int Minute,string Action,string Native,string Choice,string Label,ReplyKind Source,bool Changed)  // ↳ Definiert den Datensatz Decision
{  // ↳ Beginn von Decision
    public const int Kept=24,LabelLength=160;  // ↳ Legt Kept, LabelLength vom Typ int an
    // A line names only identifiers and a bounded label, never an amount that loading could apply.
    internal static bool Valid(List<Decision> log,int day)=>log is {Count:>0 and <=Kept}&&log.All(d=>d!=null&&  // ↳ Valid liefert log is {Count:>0 and <=Kept}&&log.All(d…
        d.Day>=1&&d.Day<=day&&d.Minute is >=0 and <1440&&BloomDirectory.Key(d.Action)&&BloomDirectory.Key(d.Native)&&  // ↳ Verknüpft die Teilausdrücke mit >=
        BloomDirectory.Key(d.Choice)&&d.Label is {Length:>0 and <=LabelLength}&&!d.Label.Any(char.IsControl)&&  // ↳ Begrenzt gespeicherte Kennungen und sichtbare Bezeichnungen
        Enum.IsDefined(d.Source)&&d.Source!=ReplyKind.Cancelled);  // ↳ Ein Widerruf ist kein Ursprung einer ausgeführten Entscheidung
    // The shown text of an alternative, made fit for the save: one line, never empty, never longer than the limit.
    internal static string Fit(string label,string id){  // ↳ Definiert Fit mit Rückgabetyp string
        string text=string.Concat(label.Select(c=>char.IsControl(c)?' ':c)).Trim();  // ↳ Initialisiert text mit string.Concat(label.Select(c=>char…
        if(text=="")return id;  // ↳ Liefert id, falls text==""
        if(text.Length<=LabelLength)return text;  // ↳ Liefert text, falls text.Length<=LabelLength
        int cut=LabelLength-1;  // ↳ Initialisiert cut mit LabelLength-1
        if(char.IsHighSurrogate(text[cut-1]))cut--;  // ↳ Verringert cut um eins, falls char.IsHighSurrogate(text[cut-1])
        return text[..cut].TrimEnd()+"…";  // ↳ Liefert text[..cut].TrimEnd()+"…"
    }  // ↳ Ende von Fit
}  // ↳ Ende von Decision

// The words a window shows for a decision and for the kinds of its alternatives.
public static class DecisionNames  // ↳ Definiert die Klasse DecisionNames
{  // ↳ Beginn von DecisionNames
    public static string Title(string action)=>action switch{  // ↳ Title liefert den passenden Fall für action
        DemandPulse.Key=>"Tagesnachfrage",MarketPulse.Key=>"Marktmeldung",NeighbourSeason.Key=>"Nachbarbetrieb",DispatchPlanner.Key=>"Verkaufstour",  // ↳ Die Marktmeldung der Börse steht neben der Tagesnachfrage.
        SiteOutlook.Key=>"Beetprognose",Reconciliation.Key=>"Aussprache",PlantTriage.Key=>"Pflanzensprechstunde",  // ↳ Für SiteOutlook.Key gilt "Beetprognose"
        SituationAdvice.Key=>"Hofrat",NeighbourBid.Key=>"Verhandlung","dynamics.outing"=>"Dorfleben","botany.route"=>"Pflegeweg",  // ↳ Für SituationAdvice.Key gilt "Hofrat"
        DirectorPulse.Key=>"Spielleitung",  // ↳ Markttage und Händler der Spielleitung (BP-088.03).
        "botany.nurse"=>"Beetpflege",FriendChat.Key=>"Plaudern",_=>BloomDirectory.Modules.GetValueOrDefault(action.Split('.')[0])?.Name??action};  // ↳ Für "botany.nurse" gilt "Beetpflege", für die Gesprächszeile „Plaudern“
    public static string Kind(string action,string kind)=>action switch{  // ↳ Kind liefert den passenden Fall für action
        DispatchPlanner.Key=>DispatchPlanner.GoalName(kind),SiteOutlook.Key=>SiteOutlook.Name(kind),MarketPulse.Key=>MarketPulse.Name(kind),  // ↳ Arten der Marktmeldung mit Namen.
        DirectorPulse.Key=>DirectorPulse.Name(kind),  // ↳ Markttag, Wanderhändler oder kein neuer Termin.
        PlantTriage.Key=>PlantTriage.Name(kind),SituationAdvice.Key=>SituationAdvice.Name(kind),_=>kind};  // ↳ Für PlantTriage.Key gilt PlantTriage.Name(kind)
    public static string Source(Decision d)=>d.Changed?"Eigene Wahl":d.Source is ReplyKind.Local or ReplyKind.Cached?"Lokales Modell":"Kernregel";  // ↳ Source liefert je nach d.Changed entweder "Eigene Wahl" oder d.Source is…
}  // ↳ Ende von DecisionNames

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static readonly IReadOnlyDictionary<string,HabitMemory> NoHabits=new Dictionary<string,HabitMemory>();  // ↳ Initialisiert NoHabits mit ein neues Objekt vom Typ Dictionary<string,HabitMemory>
    public IReadOnlyDictionary<string,HabitMemory> Habits=>Policy("memory").CanRead&&S.Intelligence?.Habits is {} all?all:NoHabits;  // ↳ Habits liefert je nach Policy("memory")… entweder all oder NoHabits
    public HabitMemory? Habit(string action)=>Habits.GetValueOrDefault(action);  // ↳ Habit liefert Habits.GetValueOrDefault(action)
    // Text for a window and for the model. Only kinds of this very decision are named.
    public string HabitNote(string action,Func<string,string> name)=>Habit(action) is {Preferred:{} kind} m?  // ↳ HabitNote liefert je nach Habit(action) is… entweder $"Gewohnt · {name… oder ""
        $"Gewohnt · {name(kind)} ({m.Picks[kind]} von {m.Total})":"";  // ↳ Ergänzt die Deklaration von HabitNote
    public Result ForgetHabit(string action){  // ↳ Definiert ForgetHabit mit Rückgabetyp Result
        if(S.Intelligence?.Habits is not {} all||!all.Remove(action))return No("Zu dieser Entscheidung ist nichts gemerkt.");  // ↳ Meldet die Ablehnung „Zu dieser Entscheidung ist nichts gemerkt.“, falls S.Intelligence?.Habits is not {}…
        if(all.Count==0)S.Intelligence.Habits=null;  // ↳ Setzt S.Intelligence.Habits auf null, falls all.Count==0
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes("Gewohnheit vergessen. Aufträge und Belege bleiben erhalten.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von ForgetHabit
    internal void RememberChoice(string action,string kind,bool followed){  // ↳ Definiert die Aktion RememberChoice
        if(!Policy("memory").CanRead||!BloomDirectory.Key(action)||!BloomDirectory.Key(kind))return;  // ↳ Beendet den Aufruf, falls !Policy("memory").CanRead||!BloomDirecto…
        var all=(S.Intelligence??=new()).Habits??=[];  // ↳ Initialisiert all mit (S.Intelligence??=new()).Habits??=[]
        if(!all.TryGetValue(action,out var m)){  // ↳ Führt den Zweig aus, wenn !all.TryGetValue(action,out var m)
            if(all.Count>=32)return;  // ↳ Beendet den Aufruf, falls all.Count>=32
            all[action]=m=new();  // ↳ Setzt all[action] auf m=new()
        }  // ↳ Ende von Bedingung !all.TryGetValue(action,out var…
        if(m.Total>=1_000_000||!m.Picks.ContainsKey(kind)&&m.Picks.Count>=8)return;  // ↳ Beendet den Aufruf, falls m.Total>=1_000_000||!m.Picks.ContainsKey…
        m.Picks[kind]=m.Picks.GetValueOrDefault(kind)+1;  // ↳ Setzt m.Picks[kind] auf m.Picks.GetValueOrDefault(kind)+1
        if(followed)m.Followed++;else m.Changed++;  // ↳ Erhöht m.Followed um eins, falls followed
        m.Last=F.Day;  // ↳ Setzt m.Last auf F.Day
    }  // ↳ Ende von RememberChoice
    internal bool FinalizeDaily(string action,string choice){  // ↳ Schließt den vorhandenen Kernentscheid ohne zweite Ausführung oder neue Buchung ab
        if(action==DemandPulse.Key&&S.Intelligence?.Demand is {Final:false} demand&&demand.Day==F.Day&&demand.Item==choice)  // ↳ Nur die heutige unveränderte Nachfrage kommt infrage
            S.Intelligence.Demand=demand with{Final=true};  // ↳ Behält Ware und Begründung der Kernregel bei
        else if(action==NeighbourSeason.Key&&Planner is {Plan:{Final:false} plan} farm&&plan.Sown==F.Day&&plan.Crop==choice)  // ↳ Prüft die noch offene Aussaat des heutigen Betriebs
            farm.Plan=plan with{Final=true};  // ↳ Behält Kultur, Menge und Liefertermin der Kernregel bei
        else if(action==MarketPulse.Key&&FinalizeMarket(choice)){}  // ↳ Die Marktmeldung der Kernregel bleibt für morgen bestehen
        else if(action==DirectorPulse.Key&&FinalizeDirector(choice)){}  // ↳ Die Wahl der Spielleitung bleibt für morgen früh bestehen (BP-088.03)
        else return false;  // ↳ Andere oder bereits abgeschlossene Entscheidungen bleiben unangetastet
        Revision++;  // ↳ Kennzeichnet die geänderte Abschlussmarkierung für den Spielstand
        return true;  // ↳ Der Tagesentscheid bleibt auch nach dem Laden abgeschlossen
    }  // ↳ Ende des Tagesabschlusses
}  // ↳ Ende von Valley

public sealed partial class BloomHub  // ↳ Definiert die Klasse BloomHub
{  // ↳ Beginn von BloomHub
    static readonly IReadOnlyList<Decision> NoTrail=Array.Empty<Decision>();  // ↳ Initialisiert NoTrail mit Array.Empty<Decision>()
    readonly HashSet<(int Day,string Action)> consulted=[];  // ↳ Initialisiert consulted mit []
    // The log belongs to the farm: a loaded farm shows who decided before the save.
    public IReadOnlyList<Decision> Trail=>world.S.Intelligence?.Trail is {} log?log.AsReadOnly():NoTrail;  // ↳ Trail liefert je nach world.S.Intelligence?… entweder log.AsReadOnly() oder NoTrail
    void Record(BloomTicket ticket,OptionNote choice){  // ↳ Definiert die Aktion Record
        bool changed=choice.Id!=ticket.Proposal;  // ↳ Initialisiert changed mit choice.Id!=ticket.Proposal
        var log=(world.S.Intelligence??=new()).Trail??=[];  // ↳ Initialisiert log mit (world.S.Intelligence??=new()).Trail??=[]
        log.Add(new(world.F.Day,Math.Clamp((int)world.F.Minutes,0,1439),ticket.Spec.Id,ticket.State.Native,choice.Id,  // ↳ Ergänzt new(world.F.Day,Math.Clamp((int… in log
            Decision.Fit(choice.Label,choice.Id),ticket.Source,changed));  // ↳ Übergibt Decision.Fit(choice.Label,choice.Id)
        if(log.Count>Decision.Kept)log.RemoveAt(0);  // ↳ Ruft log.RemoveAt mit 0 auf, falls log.Count>Decision.Kept
        // An autonomous run is no decision of the player and teaches no habit.
        if(ticket.Spec.Own&&ticket.Ask.Actor==0&&world.Policy(ticket.Spec.Module).Mode!=Assistance.Autonomous)  // ↳ Ruft world.RememberChoice auf, falls ticket.Spec.Own&&ticket.Ask.Actor=…
            world.RememberChoice(ticket.Spec.Id,choice.Kind==""?choice.Id:choice.Kind,!changed);  // ↳ Ruft world.RememberChoice auf
    }  // ↳ Ende von Record

    // The world decides at daybreak with its native rules. Nothing waits for a model.
    internal void Dawn(){  // ↳ Definiert die Aktion Dawn
        consulted.RemoveWhere(x=>x.Day<world.F.Day);  // ↳ Ruft consulted.RemoveWhere mit x=>x.Day<world.F.Day auf
        foreach(var spec in catalog.Daily){  // ↳ Verarbeitet jedes spec aus catalog.Daily
            if(world.Policy(spec.Module) is not {Mode:Assistance.Autonomous,CanOrder:true})continue;  // ↳ Wechselt zum nächsten Durchlauf, falls world.Policy(spec.Module) is not…
            var ticket=Prepare(new(spec.Id,0));  // ↳ Initialisiert ticket mit Prepare(new(spec.Id,0))
            if(ticket is not {Available:true,State.Settled:false}||!Commit(ticket,ticket.Selected).Ok)continue;  // ↳ Nur einen tatsächlich übernommenen Morgenplan nachprüfen.
            if(spec.Id==VillageDay.Key&&ticket.State.Options.Count>1)world.OfferVillageReview();  // ↳ Nur die automatische Dorfwahl mit Alternativen bleibt für eine Rückfrage offen.
        }  // ↳ Ende von Schleife über catalog.Daily
    }  // ↳ Ende von Dawn
    // Later the client may ask a local model once per decision and day, while the game goes on.
    public BloomTicket? NextDaily(){  // ↳ Definiert NextDaily mit Rückgabetyp BloomTicket?
        foreach(var spec in catalog.Daily){  // ↳ Verarbeitet jedes spec aus catalog.Daily
            if(world.Policy(spec.Module) is not {Mode:Assistance.Autonomous,CanOrder:true,Permission:Authority.Dispatch}||  // ↳ Wechselt zum nächsten Durchlauf, falls world.Policy(spec.Module) is not…
                consulted.Contains((world.F.Day,spec.Id)))continue;  // ↳ Sucht (world.F.Day,spec.Id) in consulted
            if(spec.Id==VillageDay.Key&&!world.VillagePending)continue;  // ↳ Manuelle, ältere und bereits angefragte Dorfpläne auch nach dem Laden schützen.
            consulted.Add((world.F.Day,spec.Id));  // ↳ Ergänzt (world.F.Day,spec.Id) in consulted
            var ticket=Prepare(new(spec.Id,0));  // ↳ Initialisiert ticket mit Prepare(new(spec.Id,0))
            if(ticket is not {Available:true,State.Settled:true,State.Options.Count:>1})continue;  // ↳ Fragt nur bei bestehender Entscheidung mit Alternativen nach
            ticket.DailyReview=true;  // ↳ Unterscheidet die einmalige Rückfrage von einer gewöhnlichen Vorschau
            return ticket;  // ↳ Gibt die Rückfrage an den lokalen Dienst weiter
        }  // ↳ Ende von Schleife über catalog.Daily
        return null;  // ↳ Liefert null
    }  // ↳ Ende von NextDaily
    // Only a verified answer of the model replaces the native decision, through the same command.
    public Result Revise(BloomTicket ticket,MindAnswer answer){  // ↳ Definiert Revise mit Rückgabetyp Result
        if(!ticket.DailyReview)return Result.No("Nur für die aktuelle Tagesrückfrage.");  // ↳ Vorschauen dürfen keine Entscheidung abschließen
        var status=ApplyAnswer(ticket,answer);  // ↳ Prüft Sitzung, Auftrag, Berechtigung und unveränderte Tageslage
        if(!status.Ok)return status;  // ↳ Fremde und veraltete Antworten bleiben wirkungslos
        if(answer.FromModel)return Commit(ticket,ticket.Selected);  // ↳ Nur eine geprüfte Modellwahl durchläuft erneut den Fachbefehl
        if(answer.Kind is not (ReplyKind.TimedOut or ReplyKind.Error or ReplyKind.Invalid)||  // ↳ Ein ausgeschaltetes oder gar nicht angefragtes Modell schließt nichts ab
            ticket.Spec.Id is not (DemandPulse.Key or NeighbourSeason.Key or MarketPulse.Key or DirectorPulse.Key))return status;  // ↳ Der Dorfplan hat keine dauerhafte Abschlussmarkierung
        if(!world.FinalizeDaily(ticket.Spec.Id,ticket.State.Native))return Result.No("Die Tagesentscheidung hat sich geändert.");  // ↳ Markiert nur den bereits bestehenden Kernentscheid
        ticket.Consumed=true;  // ↳ Sperrt den abgeschlossenen Auftrag gegen Wiederholung
        valid.Remove(ticket.Code);  // ↳ Entfernt den Auftrag aus den gültigen Anfragen
        return status;  // ↳ Bewahrt die ursprüngliche Fehlermeldung ohne zusätzlichen Protokolleintrag
    }  // ↳ Ende von Revise
}  // ↳ Ende von BloomHub
