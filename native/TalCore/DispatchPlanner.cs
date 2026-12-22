using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Bloom Logistics. One comparison of all executable sales paths from the farm store, reduced
// to the best path per goal. Every alternative is an ordinary quote that TakeSale checks again.
public sealed record TourLimits(int Units=0,int Minutes=0,decimal Minimum=0,int Excluded=0){  // ↳ Gesonderte Freigaben nur für den Tourenvergleich in Bloom Logistics.
    internal bool Valid()=>Units is >=0 and <=Valley.BarrowLimit&&Minutes is >=0 and <=1440&&Minimum<=99999&&Euro.Valid(Minimum)&&Excluded is >=0 and <=15;  // ↳ Unbekannte Haushalte und Bruchteile eines Cents ausschließen.
    public bool Allows(int actor)=>actor is >=2 and <=5&&(Excluded&(1<<(actor-2)))==0;  // ↳ Nur die vier wählbaren Haushalte.
    public TourLimits WithBuyer(int actor,bool enable){  // ↳ Keine Orts- oder Personennamen speichern.
        if(actor is <2 or >5)throw new ArgumentOutOfRangeException(nameof(actor));  // ↳ Keine anderen Empfänger freigeben.
        int bit=1<<(actor-2);return this with{Excluded=enable?Excluded&~bit:Excluded|bit};  // ↳ Alle anderen Haushalte unverändert lassen.
    }  // ↳ Entwürfe werden erst über die Moduleinstellung übernommen.
    internal bool Permits(SalePath path)=>path.Value>=Minimum&&(Minutes==0||path.Required<=Minutes)&&(Units==0||path.Count<=Units)&&  // ↳ Die vollständige Tour einschließlich Zeitreserve beurteilen.
        path.Buyers.All(actor=>actor is <2 or >5||Allows(actor));  // ↳ Der Regionalmarkt ist kein persönlicher Käufer.
}  // ↳ Direkte Handaufträge bleiben getrennt.
public sealed class DispatchPlanner:IBloomAdapter  // ↳ Definiert die Klasse DispatchPlanner mit IBloomAdapter
{  // ↳ Beginn von DispatchPlanner
    public const string Key="logistics.dispatch";  // ↳ Initialisiert Key mit "logistics.dispatch"
    static readonly (PathPriority Goal,string Id,string Name)[] Goals=[  // ↳ Initialisiert Goals mit [ (PathPriority.Expiry,"expiry"…
        (PathPriority.Expiry,"expiry","Ablaufende Ware zuerst"),(PathPriority.Revenue,"revenue","Höchster Erlös"),  // ↳ Ergänzt das Feld Goals
        (PathPriority.Deadline,"deadline","Schnellste Rückkehr"),(PathPriority.Distance,"distance","Kürzester Weg")];  // ↳ Ergänzt das Feld Goals
    public static string GoalName(string kind)=>Goals.FirstOrDefault(g=>g.Id==kind).Name??kind;  // ↳ GoalName liefert Goals.FirstOrDefault… oder ersatzweise kind
    public ActionSpec Spec {get;}=new(Key,"logistics",Pulse.Stock,Authority.Dispatch,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Freie Ware im Hoflager, freie Person und Zeit bis Mitternacht","Weg und Arbeitszeit vor Zahlung",  // ↳ Übergibt "Freie Ware im Hoflager, freie Person und…
        "Verkaufstour nach Erlös, Zeit, Weg oder Haltbarkeit planen","Zusagen gelten bis Mitternacht",  // ↳ Übergibt "Verkaufstour nach Erlös, Zeit, Weg oder…
        "CompareSales, Wegeprüfung und TakeSale",["market","households","trace","workforce","memory"],Priority:7){Own=true,  // ↳ Übergibt "CompareSales, Wegeprüfung und TakeSale"
        Brief="Plane die Verkaufstour des Hofes. Läuft Ware heute ab, geht sie vor. Sonst wäge Erlös gegen Zeit und Weg ab und beachte die Gewohnheit des Hofes."};  // ↳ Setzt Brief auf "Plane die Verkaufstour des Hofes. Läuft…
    static SalesStudy Routes(Valley v,bool staff){  // ↳ Für Anzeige und Auftragsausführung genau dieselbe Ladungsgrenze verwenden.
        var limits=v.Policy("logistics").Tour;int load=v.TransportLimit(staff);  // ↳ Hand, Korb oder Schubkarre sowie Schicht berücksichtigen.
        if(limits is {Units:>0})load=Math.Min(load,limits.Units);  // ↳ Bereits passende kleinere Ladungen planen.
        var study=v.CompareSales(new(0,Valley.Village,load,staff));  // ↳ Vorhandene Wege mit aktuellen Preisen und tatsächlichem Bestand.
        if(limits==null||study.Options.Count==0)return study;  // ↳ Vorhandene Sperrgründe haben Vorrang.
        var options=study.Options.Where(limits.Permits).ToArray();  // ↳ Vor der Rangfolge und der Modellanfrage filtern.
        return new(options,options.Length==0?"Keine Tour innerhalb der Tourgrenzen.":study.Note);  // ↳ Erklärung auch bei ausgeschlossener Auswahl.
    }  // ↳ Keine Beschränkung der manuellen Verkaufswege.
    static IEnumerable<(OptionNote note,SalePath path)> Choices(Valley v,SalesStudy study){  // ↳ Nur bereits zugelassene Angebote weiterreichen.
        int minutes=Math.Clamp((int)(1440-v.F.Minutes)-1,1,1440);  // ↳ Initialisiert minutes mit den begrenzten Wert aus ((int)(1440-v.F.Minutes)-1,1,1440)
        var seen=new List<SalePath>();  // ↳ Initialisiert seen mit ein neues Objekt vom Typ List<SalePath>
        foreach(var (goal,id,name) in Goals){  // ↳ Setzt Choices fort
            var path=study.Select(goal,minutes,1).FirstOrDefault();  // ↳ Initialisiert path mit den ersten Treffer oder den Standardwert aus study.Select(goal…
            // Without ware that expires today the expiry goal would only repeat another path.
            if(path==null||goal==PathPriority.Expiry&&path.Due==0||seen.Contains(path))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls path==null||goal==PathPriority…
            seen.Add(path);  // ↳ Ergänzt path in seen
            string where=path.Delivery!=null?(path.Buyers.Length==1?"Dorfrunde zu 1 Haushalt":$"Dorfrunde zu {path.Buyers.Length} Haushalten"):  // ↳ Initialisiert where mit je nach path.Delivery!=null entweder (path.Buyers… oder path.CounterSale!…
                path.CounterSale!.Stall==v.Market.Id?"Regionalmarkt":"Eigener Hofstand";  // ↳ Verknüpft die Teilausdrücke mit ==
            string due=path.Due>0?$" · {path.Due} laufen heute ab":"";  // ↳ Initialisiert due mit je nach path.Due>0 entweder $" · {path.Due}… oder ""
            yield return (new(id,$"{name} · {where} · {path.Count} Stück · {Euro.Show(path.Value)} · {path.Metres:0} m · {path.Minutes:0} Min.{due}",  // ↳ Gibt (new(id,$"{name} · {where} · {path.Count}… als nächsten Wert aus
                Total:path.Value,Minutes:path.Minutes,Metres:path.Metres),path);  // ↳ Übergibt path.Value
        }  // ↳ Ende von Choices
    }  // ↳ Ende von Choices
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff auf die Lieferplanung.","Hofleitung erforderlich.");  // ↳ Liefert Snapshot.Refuse("Kein Zugriff auf die…, falls i.Actor!=0
        if(!v.Policy("market").CanRead||!v.Policy("households").CanRead)  // ↳ Liefert Snapshot.Refuse("Markt oder Haushalte sind…, falls !v.Policy("market").CanRead||!v.Policy…
            return Snapshot.Refuse("Markt oder Haushalte sind ausgeschaltet.","Unter Bloom Intelligence einschalten.");  // ↳ Liefert Snapshot.Refuse("Markt oder Haushalte sind…
        if(i.Helper&&!v.Shift)return Snapshot.Refuse("Mira hat heute keine Schicht.","Schicht buchen oder selbst liefern.");  // ↳ Liefert Snapshot.Refuse("Mira hat heute keine…, falls i.Helper&&!v.Shift
        var study=Routes(v,i.Helper);  // ↳ Gemeinsame Berechnung für Sperrgrund und Optionen.
        var options=Choices(v,study).ToList();  // ↳ Keine zweite Routenberechnung für dieselbe Ansicht.
        if(options.Count==0)return Snapshot.Refuse(study.Options.Count==0?study.Note:"Keine Tour ist vor Mitternacht zu schaffen.","Lager, Zeit und Tourgrenzen unter Bloom Logistics prüfen.");  // ↳ Nur zulässige Touren sind ausführbar.
        int free=v.S.Lots.Where(l=>l.Store==0).Sum(v.Uncommitted),due=v.S.Lots.Where(l=>l.Store==0&&l.Until==v.F.Day).Sum(v.Uncommitted);  // ↳ Legt free, due vom Typ int an
        string habit=v.HabitNote(Key,GoalName);  // ↳ Initialisiert habit mit v.HabitNote(Key,GoalName)
        string facts=$"{free} Stück frei im Hoflager · {due} laufen heute ab · {1440-v.F.Minutes:0} Min. bis Mitternacht · {(i.Helper?"Mira liefert":"Du lieferst selbst")}"+  // ↳ Initialisiert facts mit $"{free} Stück frei im Hoflager · {due}…
            (habit==""?"":" · "+habit);  // ↳ Ergänzt den Wert für facts
        string native=options.Any(o=>o.note.Id=="expiry")?"expiry":  // ↳ Initialisiert native mit je nach options.Any(o=>o.note.Id=… entweder "expiry" oder v.Habit(Key)?…
            v.Habit(Key)?.Preferred is {} liked&&options.Any(o=>o.note.Id==liked)?liked:options[0].note.Id;  // ↳ Verknüpft die Teilausdrücke mit &&
        string seal=facts+"/"+string.Join("|",options.Select(o=>o.note+"/"+string.Join(",",o.path.Stock)+"/"+string.Join(",",o.path.Buyers)));  // ↳ Auch Käufer und Chargen je Tour an die Freigabe binden.
        return new(facts,"",seal,options.Select(o=>o.note).ToList(),native,study.Note,"Tour prüfen und bestätigen."){GardenFacts=facts};  // ↳ Liefert eine neue Instanz mit (facts,"",seal,options.Select(o=>o.note)…
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor==0?Yes("Tour geprüft."):No("Hofleitung erforderlich.");  // ↳ Check liefert je nach i.Actor==0 entweder Yes("Tour geprüft… oder No("Hofleitung…
    public Result Execute(Valley v,Intention i,OptionNote o){  // ↳ Definiert Execute mit Rückgabetyp Result
        var path=Choices(v,Routes(v,i.Helper)).FirstOrDefault(x=>x.note==o).path;  // ↳ Spätere Grenzen und aktuelle Lieferfähigkeit beachten.
        return path==null?No("Die Auswahl hat sich geändert. Bitte neu vergleichen."):v.TakeSale(path);  // ↳ Liefert je nach path==null entweder No("Die Auswahl… oder v.TakeSale(path)
    }  // ↳ Ende von Execute
}  // ↳ Ende von DispatchPlanner
