using Bloom;
using static Bloom.Result;
namespace Tal;

// Bloom Logistics. One comparison of all executable sales paths from the farm store, reduced
// to the best path per goal. Every alternative is an ordinary quote that TakeSale checks again.
public sealed class DispatchPlanner:IBloomAdapter
{
    public const string Key="logistics.dispatch";
    static readonly (PathPriority Goal,string Id,string Name)[] Goals=[
        (PathPriority.Expiry,"expiry","Ablaufende Ware zuerst"),(PathPriority.Revenue,"revenue","Höchster Erlös"),
        (PathPriority.Deadline,"deadline","Schnellste Rückkehr"),(PathPriority.Distance,"distance","Kürzester Weg")];
    public static string GoalName(string kind)=>Goals.FirstOrDefault(g=>g.Id==kind).Name??kind;
    public ActionSpec Spec {get;}=new(Key,"logistics",Pulse.Stock,Authority.Dispatch,
        "Freie Ware im Hoflager, freie Person und Zeit bis Mitternacht","Weg und Arbeitszeit vor Zahlung",
        "Verkaufstour nach Erlös, Zeit, Weg oder Haltbarkeit planen","Zusagen gelten bis Mitternacht",
        "CompareSales, Wegeprüfung und TakeSale",["market","households","trace","workforce","memory"],Priority:7){Own=true,
        Brief="Plane die Verkaufstour des Hofes. Läuft Ware heute ab, geht sie vor. Sonst wäge Erlös gegen Zeit und Weg ab und beachte die Gewohnheit des Hofes."};
    static IEnumerable<(OptionNote note,SalePath path)> Choices(Valley v,bool staff){
        var study=v.CompareSales(new(0,Valley.Village,v.TransportLimit(staff),staff));
        int minutes=Math.Clamp((int)(1440-v.F.Minutes)-1,1,1440);
        var seen=new List<SalePath>();
        foreach(var (goal,id,name) in Goals){
            var path=study.Select(goal,minutes,1).FirstOrDefault();
            // Without ware that expires today the expiry goal would only repeat another path.
            if(path==null||goal==PathPriority.Expiry&&path.Due==0||seen.Contains(path))continue;
            seen.Add(path);
            string where=path.Delivery!=null?(path.Buyers.Length==1?"Dorfrunde zu 1 Haushalt":$"Dorfrunde zu {path.Buyers.Length} Haushalten"):
                path.CounterSale!.Stall==v.Market.Id?"Regionalmarkt":"Eigener Hofstand";
            string due=path.Due>0?$" · {path.Due} laufen heute ab":"";
            yield return (new(id,$"{name} · {where} · {path.Count} Stück · {Euro.Show(path.Value)} · {path.Metres:0} m · {path.Minutes:0} Min.{due}",
                Total:path.Value,Minutes:path.Minutes,Metres:path.Metres),path);
        }
    }
    public Snapshot Read(Valley v,Intention i){
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff auf die Lieferplanung.","Hofleitung erforderlich.");
        if(!v.Policy("market").CanRead||!v.Policy("households").CanRead)
            return Snapshot.Refuse("Markt oder Haushalte sind ausgeschaltet.","Unter Bloom Intelligence einschalten.");
        if(i.Helper&&!v.Shift)return Snapshot.Refuse("Mira hat heute keine Schicht.","Schicht buchen oder selbst liefern.");
        var study=v.CompareSales(new(0,Valley.Village,v.TransportLimit(i.Helper),i.Helper));
        var options=Choices(v,i.Helper).ToList();
        if(options.Count==0)return Snapshot.Refuse(study.Options.Count==0?study.Note:"Keine Tour ist vor Mitternacht zu schaffen.","Lager, Person und Uhrzeit prüfen.");
        int free=v.S.Lots.Where(l=>l.Store==0).Sum(v.Uncommitted),due=v.S.Lots.Where(l=>l.Store==0&&l.Until==v.F.Day).Sum(v.Uncommitted);
        string habit=v.HabitNote(Key,GoalName);
        string facts=$"{free} Stück frei im Hoflager · {due} laufen heute ab · {1440-v.F.Minutes:0} Min. bis Mitternacht · {(i.Helper?"Mira liefert":"Du lieferst selbst")}"+
            (habit==""?"":" · "+habit);
        string native=options.Any(o=>o.note.Id=="expiry")?"expiry":
            v.Habit(Key)?.Preferred is {} liked&&options.Any(o=>o.note.Id==liked)?liked:options[0].note.Id;
        string seal=facts+"/"+string.Join("|",options.Select(o=>o.note))+"/"+string.Join(",",options.SelectMany(o=>o.path.Stock));
        return new(facts,"",seal,options.Select(o=>o.note).ToList(),native,study.Note,"Tour prüfen und bestätigen."){GardenFacts=facts};
    }
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor==0?Yes("Tour geprüft."):No("Hofleitung erforderlich.");
    public Result Execute(Valley v,Intention i,OptionNote o){
        var path=Choices(v,i.Helper).FirstOrDefault(x=>x.note==o).path;
        return path==null?No("Die Auswahl hat sich geändert. Bitte neu vergleichen."):v.TakeSale(path);
    }
}
