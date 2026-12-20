using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Reuse the player's own morning-round rules. Rank only fully routable, bounded alternatives.
// Candidate ids never contain user-supplied text, coordinates or object keys.
internal sealed class CarePlanner:IBloomAdapter  // ↳ Definiert die Klasse CarePlanner mit IBloomAdapter
{  // ↳ Beginn von CarePlanner
    public ActionSpec Spec {get;}=new("botany.route","botany",Pulse.Condition,Authority.Dispatch,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Eigene Kulturen, freie Hände, Vorräte und erreichbare Beete","Wasser, Wege und Arbeitszeit",  // ↳ Übergibt "Eigene Kulturen, freie Hände, Vorräte und…
        "Trockenstress verringern, bei Zeitmangel einen kurzen Weg wählen","Übrige Beete bleiben offen",  // ↳ Übergibt "Trockenstress verringern, bei Zeitmangel…
        "PlanMorning, Wegeprüfung und StartMorning",["climate","logistics","resources","health","workforce","memory"],Priority:6){Own=true};  // ↳ Nur die Hofleitung entscheidet über den eigenen Fußweg.
    static HashSet<Cell> Remaining(Agent person,IEnumerable<Cell> path){  // ↳ Den bereits angetretenen Abschnitt bis zum nächsten Ziel zählen.
        HashSet<Cell> result=[];if(person.Jobs.Count==0)return result;  // ↳ Bei Abbruch zählt ein letzter Schritt nicht mehr als Lieferung.
        if(person.Next is {} step)result.Add(step);  // ↳ Das laufende Feld wurde bereits aus der Warteschlange genommen.
        result.UnionWith(path);return result;  // ↳ Keine hypothetischen Folgewege und keine doppelt gezählten Felder.
    }  // ↳ Ende der Prüfung des angetretenen Wegs.
    static IEnumerable<(OptionNote note,MorningRound plan)> Choices(Valley v){  // ↳ Definiert Choices mit Rückgabetyp IEnumerable<(OptionNote note,MorningRound…
        var settings=v.MorningSettings with{Compost=CareCompost.Aus,Harvest=CareHarvest.Stehenlassen};  // ↳ Initialisiert settings mit eine Kopie von v.MorningSettings mit angepassten Werten
        var all=v.PlanMorning(settings);  // ↳ Initialisiert all mit v.PlanMorning(settings)
        if(all.Block!="")yield break;  // ↳ Beendet die Folge, falls all.Block!=""
        var beds=all.Beds.Where(x=>x.Active).ToList();  // ↳ Initialisiert beds mit eine Liste aus all.Beds.Where(x=>x.Active)
        var urgent=beds.OrderByDescending(x=>v.History(v.F.Find(x.Id)!)?.Stress??0)  // ↳ Initialisiert urgent mit beds.OrderByDescending(x=>v.History(v.F…
            .ThenByDescending(x=>x.Need).ThenBy(x=>x.Moisture).First();  // ↳ Ergänzt die Argumente von beds.OrderByDescending(x=>v…
        var plots=beds.GroupBy(x=>v.By(x.Id)!.Door).ToDictionary(g=>g.Key,g=>g.First());  // ↳ Initialisiert plots mit beds.GroupBy(x=>v.By(x.Id)!.Door)…
        var nearest=v.Map.Nearest(v.Player.At,plots.Keys.ToHashSet());  // ↳ Initialisiert nearest mit v.Map.Nearest(v.Player.At,plots.Keys…
        var goods=Remaining(v.Helper,v.Helper.Road);  // ↳ Miras tatsächlicher Lieferabschnitt umfasst auch die Rückfahrt.
        HashSet<Cell> pending=[],assigned=[];  // ↳ Noch nicht begonnene Wege getrennt von den laufenden zählen.
        var start=v.Helper.At;  // ↳ Beim Verladen steht Mira noch an der Rampe.
        for(int i=0;i<v.Helper.Jobs.Count;i++){  // ↳ Nur Aufträge berücksichtigen, deren Ziel bereits feststeht.
            var job=v.Helper.Jobs[i];  // ↳ Die Reihenfolge der bestätigten Fracht beibehalten.
            if((i>0||goods.Count==0)&&v.Map.Find(start,job.Goal) is {} path)pending.UnionWith(path);  // ↳ Den laufenden ersten Weg nicht ein zweites Mal zählen.
            start=job.Goal;  // ↳ Der nächste Abschnitt beginnt am bisherigen Ziel.
        }  // ↳ Ungesicherte spätere Fahrten bleiben offen.
        HashSet<Cell> team=[],busy=[];  // ↳ Ein Feld kann bereits auf mehreren Wegen liegen.
        bool workforce=v.Policy("workforce").CanRead;  // ↳ Bei abgeschaltetem Personalbereich bleiben die Wege der Schichten privat.
        if(workforce)foreach(var worker in v.Crew.Where(w=>w.OnDuty)){  // ↳ Bestätigte und laufende Wege jeder aktiven Schicht unterscheiden.
            v.FollowingWork(worker,assigned);  // ↳ Die persönliche Reihenfolge erst nach ausdrücklicher Lesefreigabe einbeziehen.
            foreach(var c in Remaining(worker.Body,worker.Way))if(!team.Add(c)||goods.Contains(c))busy.Add(c);  // ↳ Erst zwei andere Wege ergeben eine Mehrfachbelegung.
        }  // ↳ Die drei Mengen bleiben für alle Alternativen gleich.
        (OptionNote,MorningRound) Option(string key,string text,MorningRound p){  // ↳ Bei jeder Alternative auch die tatsächlichen Brunnenwege einbeziehen.
            string label=$"{text} · {p.Water:0.##} l · {p.Metres:0.#} m · ca. {p.Minutes:0.#} Min.";  // ↳ Die Wegzeit bleibt die reale Bewegungszeit.
            string? reason=null;  // ↳ Ohne Verkehr bleibt der gewohnte Hinweis stehen.
            if(goods.Count+team.Count+pending.Count+assigned.Count>0){  // ↳ Auch die bestätigte Zustellung während des Beladens zeigen.
                var fields=p.Stops.SelectMany(s=>s.Steps).ToHashSet();  // ↳ Pro Weg jedes gemeinsame Feld einmal zählen.
                label+=$" · Fracht {fields.Count(goods.Contains)} · "+(workforce?$"Team {fields.Count(team.Contains)} · mehrfach {fields.Count(busy.Contains)}":"Team aus");  // ↳ Mehrfach ist eine Teilmenge der gemeinsamen Felder.
                reason=workforce?"Gemeinsame Felder mit laufenden Wegen. Mehrfach bedeutet mindestens zwei fremde Wege. Kein Zeitaufschlag.":"Gemeinsame Felder mit der laufenden Fracht. Teamwege ausgeblendet. Kein Zeitaufschlag.";  // ↳ Überschneidungen sind keine garantierten Begegnungen.
                if(pending.Count+assigned.Count>0){  // ↳ Die beiden Zeitabschnitte unabhängig vergleichen.
                    reason=$"Spätere Felder · Fracht {fields.Count(pending.Contains)}"+(workforce?$" · Team {fields.Count(assigned.Contains)}":"")+(busy.Count>0?". Mehrfach = mehrere fremde Wege.":".")+" Kein Zeitaufschlag.";  // ↳ Überlappung ist keine belegte Wartezeit.
                }  // ↳ Mehrere Personen können denselben Weg ohne Verzögerung teilen.
            }  // ↳ Keine erfundene Verzögerung.
            return (new(key,label,Minutes:p.Minutes,Metres:p.Metres){Reason=reason},p);  // ↳ Anzeige und Freigabe prüfen dieselben Daten.
        }  // ↳ Ende des Wegvergleichs.
        if(beds.Count>1){  // ↳ Führt den Zweig aus, wenn beds.Count>1
            var dry=v.PlanMorning(settings,[urgent.Id]);  // ↳ Initialisiert dry mit v.PlanMorning(settings,[urgent.Id])
            if(dry.Block=="")yield return Option("urgent",$"Dringend · Beet {urgent.Id}",dry);  // ↳ Gibt Option("urgent",$"Dringend · Beet {urgent… als nächsten Wert aus, falls dry.Block==""
            if(nearest is {} at&&plots[at].Id!=urgent.Id){  // ↳ Führt den Zweig aus, wenn nearest is {} at&&plots[at].Id!=urgent…
                int id=plots[at].Id;  // ↳ Initialisiert id mit plots[at].Id
                var quick=v.PlanMorning(settings,[id]);  // ↳ Initialisiert quick mit v.PlanMorning(settings,[id])
                if(quick.Block=="")yield return Option("near",$"Nah · Beet {id}",quick);  // ↳ Gibt Option("near",$"Nah · Beet {id}",quick) als nächsten Wert aus, falls quick.Block==""
            }  // ↳ Ende von Bedingung nearest is {} at&&plots[at].Id!…
        }  // ↳ Ende von Bedingung beds.Count>1
        yield return Option("all",$"Runde · {beds.Count} Beete",all);  // ↳ Gibt Option("all",$"Runde · {beds.Count} Beete"… als nächsten Wert aus
    }  // ↳ Ende von Choices
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor!=0||!v.Policy("logistics").CanRead)return Snapshot.Refuse("Kein Zugriff auf die Wege.","Logistik und Hofleitung prüfen.");  // ↳ Liefert Snapshot.Refuse("Kein Zugriff auf die Wege…, falls i.Actor!=0||!v.Policy("logistics")…
        var options=Choices(v).ToList();  // ↳ Initialisiert options mit eine Liste aus Choices(v)
        if(options.Count==0)return Snapshot.Refuse(v.PlanMorning(v.MorningSettings with{Compost=CareCompost.Aus,Harvest=CareHarvest.Stehenlassen}).Block,"Beete und Morgenrunde prüfen.");  // ↳ Liefert Snapshot.Refuse(v.PlanMorning(v…, falls options.Count==0
        var whole=options[^1].plan;  // ↳ Initialisiert whole mit options[^1].plan
        var best=whole.Overnight?options.MinBy(x=>x.note.Minutes):options[^1];  // ↳ Initialisiert best mit je nach whole.Overnight entweder options.MinBy(x… oder options[^1]
        string facts=$"{v.PublicWeather} · {whole.Supply:0.##} l verfügbar · Rücklage {whole.Settings.Keep:0.##} l · {1440-v.F.Minutes:0} Min. bis Mitternacht";  // ↳ Initialisiert facts mit $"{v.PublicWeather} · {whole.Supply:0.##}…
        string seal=facts+string.Join("|",whole.Beds)+string.Join("/",options.Select(x=>x.note));  // ↳ Initialisiert seal mit facts+string.Join("|",whole.Beds)+string…
        return new(facts,"",seal,options.Select(x=>x.note).ToList(),best.note.Id,"Gießen und Jäten gemäß Morgenrunde.","Arbeitsweg prüfen und bestätigen.");  // ↳ Liefert eine neue Instanz mit (facts,"",seal,options.Select(x=>x.note)…
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor==0?Result.Yes("Pflege geprüft."):Result.No("Hofleitung erforderlich.");  // ↳ Check liefert je nach i.Actor==0 entweder Result.Yes… oder Result.No…
    public Result Execute(Valley v,Intention i,OptionNote o){  // ↳ Definiert Execute mit Rückgabetyp Result
        if(!v.Policy("logistics").CanOrder)return Result.No("Logistik lässt keine Aufträge zu.");  // ↳ Liefert Result.No("Logistik lässt keine Aufträge…, falls !v.Policy("logistics").CanOrder
        var plan=Choices(v).FirstOrDefault(x=>x.note==o).plan;  // ↳ Initialisiert plan mit Choices(v).FirstOrDefault(x=>x.note==o)…
        return plan==null?Result.No("Weg neu prüfen."):v.StartMorning(plan);  // ↳ Liefert je nach plan==null entweder Result.No("Weg… oder v.StartMorning…
    }  // ↳ Ende von Execute
}  // ↳ Ende von CarePlanner
